using System.Drawing.Imaging;
using System.Text;

namespace Translator.App;

/// <summary>
/// README için otomatik ekran görüntüsü alır. Yalnızca <c>--ekran-goruntusu &lt;klasör&gt;</c> veya
/// <c>--ekran-goruntusu-hata &lt;klasör&gt;</c> argümanıyla başlatıldığında devreye girer;
/// normal kullanımda hiç çalışmaz. Gerçek çeviri istekleri yapar, formu PNG olarak kaydeder ve uygulamayı kapatır.
/// </summary>
internal sealed class EkranGoruntusuModu
{
    private const string NormalArgumani = "--ekran-goruntusu";
    private const string HataArgumani = "--ekran-goruntusu-hata";
    private const string AnaCumle = "Merhaba, bugün nesne tabanlı programlama ödevimi bitiriyorum.";

    // Geçmişte görünmesi için önce iki farklı dil çifti, en son ana cümle çevrilir.
    private static readonly (string Kaynak, string Hedef, string Metin)[] NormalSenaryo =
    {
        ("en", "de", "Object-oriented programming makes code easier to maintain."),
        ("tr", "fr", "Bu uygulama ücretsiz MyMemory çeviri servisini kullanıyor."),
        ("tr", "en", AnaCumle),
    };

    private readonly AnaForm _form;
    private readonly string _klasor;
    private readonly bool _hataModu;
    private readonly StringBuilder _gunluk = new();

    private EkranGoruntusuModu(AnaForm form, string klasor, bool hataModu)
    {
        _form = form;
        _klasor = klasor;
        _hataModu = hataModu;
    }

    /// <summary>Argümanlar ekran görüntüsü modunu istiyorsa modu forma bağlar ve true döner.</summary>
    public static bool Baglan(string[] argumanlar, AnaForm form)
    {
        if (argumanlar.Length < 2) return false;
        bool hataModu;
        if (argumanlar[0] == NormalArgumani) hataModu = false;
        else if (argumanlar[0] == HataArgumani) hataModu = true;
        else return false;

        var mod = new EkranGoruntusuModu(form, Path.GetFullPath(argumanlar[1]), hataModu);
        form.Shown += async (_, _) => await mod.CalistirAsync();
        return true;
    }

    /// <summary>Senaryoyu çalıştırır, görüntüyü kaydeder ve formu kapatır. Çıkış kodu: 0 başarılı, 1 beklenmeyen sonuç, 2 hata.</summary>
    private async Task CalistirAsync()
    {
        int cikisKodu = 0;
        string dosyaAdi = _hataModu ? "02.png" : "01.png";
        try
        {
            Directory.CreateDirectory(_klasor);

            if (_hataModu)
            {
                _form.SenaryoHazirla("tr", "en", AnaCumle);
                bool basarili = await _form.CeviriYapAsync();
                Gunlukle($"[hata modu] tr→en başarılı={basarili} | durum: {_form.DurumMetni}");
                if (basarili) cikisKodu = 1; // Hata bekleniyordu ama çeviri başarılı oldu.
            }
            else
            {
                foreach (var (kaynak, hedef, metin) in NormalSenaryo)
                {
                    _form.SenaryoHazirla(kaynak, hedef, metin);
                    bool basarili = await _form.CeviriYapAsync();
                    Gunlukle($"{kaynak}→{hedef} başarılı={basarili} | {metin} => {_form.SonucMetni} | durum: {_form.DurumMetni}");
                    if (!basarili) cikisKodu = 1;
                }
            }

            // Arayüzün son hâli çizilsin diye kısa bir bekleme.
            await Task.Delay(500);
            _form.Refresh();

            using var resim = new Bitmap(_form.Width, _form.Height);
            _form.DrawToBitmap(resim, new Rectangle(Point.Empty, resim.Size));
            string yol = Path.Combine(_klasor, dosyaAdi);
            resim.Save(yol, ImageFormat.Png);
            Gunlukle($"Kaydedildi: {yol} ({resim.Width}x{resim.Height})");
        }
        catch (Exception ex)
        {
            cikisKodu = 2;
            Gunlukle("HATA: " + ex);
        }
        finally
        {
            try
            {
                File.AppendAllText(Path.Combine(_klasor, "ekran-goruntusu-gunlugu.txt"), _gunluk.ToString());
            }
            catch (IOException) { /* Günlük yazılamazsa görüntü yine de geçerlidir. */ }
            catch (UnauthorizedAccessException) { }

            Environment.ExitCode = cikisKodu;
            _form.Close();
        }
    }

    private void Gunlukle(string satir) => _gunluk.AppendLine($"{DateTime.Now:HH:mm:ss} {satir}");
}
