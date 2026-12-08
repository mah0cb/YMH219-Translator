using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Translator.Core.Models;

namespace Translator.Core.Services;

/// <summary>
/// MyMemory (https://mymemory.translated.net) ücretsiz ve anahtarsız çeviri API'si ile çeviri yapar.
/// Tüm hatalar Türkçe mesajlı <see cref="CeviriException"/> olarak fırlatılır.
/// </summary>
public sealed class CeviriServisi
{
    /// <summary>MyMemory'nin tek istekte kabul ettiği en fazla UTF-8 bayt sayısı.</summary>
    public const int MaksimumBayt = 500;

    /// <summary>Varsayılan istek zaman aşımı.</summary>
    public static readonly TimeSpan VarsayilanZamanAsimi = TimeSpan.FromSeconds(10);

    private const string ApiAdresi = "https://api.mymemory.translated.net/get";

    // Uygulama boyunca tek bir HttpClient kullanılır (soket tükenmesini önlemek için).
    private static readonly HttpClient PaylasilanIstemci = new() { Timeout = Timeout.InfiniteTimeSpan };

    private static readonly JsonSerializerOptions JsonAyarlari = new()
    {
        PropertyNameCaseInsensitive = true,
        NumberHandling = JsonNumberHandling.AllowReadingFromString,
    };

    private readonly HttpClient _istemci;
    private readonly TimeSpan _zamanAsimi;

    /// <summary>Paylaşılan HttpClient ve 10 saniyelik zaman aşımıyla servisi oluşturur.</summary>
    public CeviriServisi() : this(PaylasilanIstemci, VarsayilanZamanAsimi) { }

    /// <summary>Verilen HttpClient ve zaman aşımıyla servisi oluşturur (test için).</summary>
    public CeviriServisi(HttpClient istemci, TimeSpan zamanAsimi)
    {
        _istemci = istemci ?? throw new ArgumentNullException(nameof(istemci));
        _zamanAsimi = zamanAsimi;
    }

    /// <summary>İstek zaman aşımı süresi.</summary>
    public TimeSpan ZamanAsimi => _zamanAsimi;

    /// <summary>Metni kaynak dilden hedef dile asenkron olarak çevirir.</summary>
    /// <exception cref="CeviriException">Girdi, ağ veya servis hatasında.</exception>
    /// <exception cref="OperationCanceledException">Kullanıcı isteği iptal ettiğinde.</exception>
    public async Task<CeviriSonucu> CevirAsync(string metin, Dil kaynak, Dil hedef, CancellationToken iptal = default)
    {
        string temizMetin = GirdiyiDogrula(metin, kaynak, hedef);

        string adres = $"{ApiAdresi}?q={Uri.EscapeDataString(temizMetin)}&langpair={kaynak.Kod}|{hedef.Kod}";

        using var zamanAsimiKaynagi = CancellationTokenSource.CreateLinkedTokenSource(iptal);
        zamanAsimiKaynagi.CancelAfter(_zamanAsimi);

        string govde;
        HttpStatusCode durumKodu;
        try
        {
            using HttpResponseMessage yanit = await _istemci.GetAsync(adres, zamanAsimiKaynagi.Token).ConfigureAwait(false);
            durumKodu = yanit.StatusCode;
            govde = await yanit.Content.ReadAsStringAsync(zamanAsimiKaynagi.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (iptal.IsCancellationRequested)
        {
            throw; // Kullanıcı iptal etti: hata değil.
        }
        catch (OperationCanceledException ex)
        {
            throw new CeviriException(CeviriHataTuru.ZamanAsimi,
                $"Çeviri servisi {_zamanAsimi.TotalSeconds:0} saniye içinde yanıt vermedi. Lütfen daha sonra tekrar deneyin.", ex);
        }
        catch (HttpRequestException ex)
        {
            throw new CeviriException(CeviriHataTuru.AgHatasi,
                "Çeviri servisine bağlanılamadı. İnternet bağlantınızı kontrol edip tekrar deneyin.", ex);
        }

        return YanitiCozumle(govde, durumKodu, temizMetin, kaynak, hedef);
    }

    /// <summary>Girdiyi denetler; geçerliyse kırpılmış metni döndürür.</summary>
    private static string GirdiyiDogrula(string metin, Dil kaynak, Dil hedef)
    {
        if (kaynak is null || hedef is null)
            throw new CeviriException(CeviriHataTuru.GecersizDil, "Lütfen kaynak ve hedef dili seçin.");
        if (kaynak.Equals(hedef))
            throw new CeviriException(CeviriHataTuru.GecersizDil, "Kaynak ve hedef dil aynı olamaz.");

        string temiz = (metin ?? string.Empty).Trim();
        if (temiz.Length == 0)
            throw new CeviriException(CeviriHataTuru.BosMetin, "Lütfen çevrilecek bir metin girin.");

        int bayt = Encoding.UTF8.GetByteCount(temiz);
        if (bayt > MaksimumBayt)
            throw new CeviriException(CeviriHataTuru.CokUzunMetin,
                $"Metin çok uzun ({bayt} bayt). Ücretsiz servis en fazla {MaksimumBayt} bayt (yaklaşık {MaksimumBayt / 2}–{MaksimumBayt} karakter) kabul ediyor.");

        return temiz;
    }

    /// <summary>MyMemory JSON yanıtını çözümler ve hata durumlarını işler.</summary>
    private static CeviriSonucu YanitiCozumle(string govde, HttpStatusCode durumKodu, string metin, Dil kaynak, Dil hedef)
    {
        MyMemoryYaniti? yanit;
        try
        {
            yanit = JsonSerializer.Deserialize<MyMemoryYaniti>(govde, JsonAyarlari);
        }
        catch (JsonException ex)
        {
            if ((int)durumKodu >= 400)
                throw new CeviriException(CeviriHataTuru.ServisHatasi,
                    $"Çeviri servisi hata döndürdü (HTTP {(int)durumKodu}). Lütfen daha sonra tekrar deneyin.", ex);
            throw new CeviriException(CeviriHataTuru.GecersizYanit, "Çeviri servisinden anlaşılamayan bir yanıt geldi.", ex);
        }

        if (yanit is null)
            throw new CeviriException(CeviriHataTuru.GecersizYanit, "Çeviri servisinden boş yanıt geldi.");

        int servisDurumu = yanit.ResponseStatus ?? (int)durumKodu;
        string ayrinti = yanit.ResponseDetails ?? string.Empty;

        if (yanit.QuotaFinished == true || servisDurumu == 429 ||
            ayrinti.Contains("USED ALL AVAILABLE FREE TRANSLATIONS", StringComparison.OrdinalIgnoreCase))
        {
            throw new CeviriException(CeviriHataTuru.KotaAsildi,
                "Ücretsiz günlük çeviri kotası doldu. Lütfen yarın tekrar deneyin.");
        }

        if (servisDurumu != 200 || (int)durumKodu >= 400)
        {
            string ek = string.IsNullOrWhiteSpace(ayrinti) ? string.Empty : $" Ayrıntı: {ayrinti}";
            throw new CeviriException(CeviriHataTuru.ServisHatasi,
                $"Çeviri servisi isteği reddetti (kod {servisDurumu}).{ek}");
        }

        string? ceviri = yanit.ResponseData?.TranslatedText;
        if (string.IsNullOrWhiteSpace(ceviri))
            throw new CeviriException(CeviriHataTuru.GecersizYanit, "Çeviri servisi boş bir çeviri döndürdü.");

        // MyMemory bazı karakterleri HTML varlığı olarak (&#39; gibi) döndürür.
        ceviri = WebUtility.HtmlDecode(ceviri).Trim();

        return new CeviriSonucu(metin, ceviri, kaynak, hedef, yanit.ResponseData?.Match ?? 0);
    }

    // ---- MyMemory JSON yanıtının System.Text.Json ile eşlenen sınıfları ----

    private sealed class MyMemoryYaniti
    {
        [JsonPropertyName("responseData")] public YanitVerisi? ResponseData { get; set; }
        [JsonPropertyName("responseStatus")] public int? ResponseStatus { get; set; }
        [JsonPropertyName("responseDetails")] public string? ResponseDetails { get; set; }
        [JsonPropertyName("quotaFinished")] public bool? QuotaFinished { get; set; }
    }

    private sealed class YanitVerisi
    {
        [JsonPropertyName("translatedText")] public string? TranslatedText { get; set; }
        [JsonPropertyName("match")] public double? Match { get; set; }
    }
}
