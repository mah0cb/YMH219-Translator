using System.Globalization;
using System.Speech.Synthesis;

namespace Translator.App.Services;

/// <summary>Windows'un konuşma motoru (System.Speech) ile metni sesli okur.</summary>
public sealed class SesliOkumaServisi : IDisposable
{
    private SpeechSynthesizer? _sentezleyici;

    /// <summary>Şu anda okuma yapılıp yapılmadığı.</summary>
    public bool OkuyorMu => _sentezleyici?.State == SynthesizerState.Speaking;

    /// <summary>
    /// Metni asenkron (arayüzü dondurmadan) okumaya başlar. Dile uygun ses yüklüyse onu seçer.
    /// Dönen mesaj durum çubuğunda gösterilir.
    /// </summary>
    /// <exception cref="InvalidOperationException">Konuşma motoru kullanılamıyorsa (Türkçe mesajlı).</exception>
    public string Oku(string metin, string dilKodu)
    {
        if (string.IsNullOrWhiteSpace(metin))
            throw new InvalidOperationException("Okunacak bir çeviri yok.");

        try
        {
            _sentezleyici ??= new SpeechSynthesizer();
            _sentezleyici.SetOutputToDefaultAudioDevice();
            _sentezleyici.SpeakAsyncCancelAll();

            string sesAdi = DileUygunSesiSec(dilKodu);
            _sentezleyici.SpeakAsync(metin);
            return sesAdi.Length > 0
                ? $"Sesli okunuyor ({sesAdi})."
                : "Bu dil için yüklü ses bulunamadı; varsayılan sesle okunuyor.";
        }
        catch (Exception ex) when (ex is PlatformNotSupportedException or InvalidOperationException
                                       or System.ComponentModel.Win32Exception or UnauthorizedAccessException
                                       or ArgumentException)
        {
            throw new InvalidOperationException("Sesli okuma başlatılamadı (ses aygıtı veya konuşma motoru yok).", ex);
        }
    }

    /// <summary>Süren okumayı durdurur.</summary>
    public void Durdur() => _sentezleyici?.SpeakAsyncCancelAll();

    /// <summary>Dil koduna uyan yüklü bir ses varsa seçer ve adını döndürür; yoksa boş döner.</summary>
    private string DileUygunSesiSec(string dilKodu)
    {
        var kultur = new CultureInfo(dilKodu);
        InstalledVoice? ses = _sentezleyici!.GetInstalledVoices()
            .FirstOrDefault(v => v.Enabled &&
                v.VoiceInfo.Culture.TwoLetterISOLanguageName.Equals(kultur.TwoLetterISOLanguageName, StringComparison.OrdinalIgnoreCase));
        if (ses == null) return string.Empty;
        _sentezleyici.SelectVoice(ses.VoiceInfo.Name);
        return ses.VoiceInfo.Name;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _sentezleyici?.Dispose();
        _sentezleyici = null;
    }
}
