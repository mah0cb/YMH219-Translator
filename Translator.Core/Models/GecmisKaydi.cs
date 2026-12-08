using System.Text.Json.Serialization;

namespace Translator.Core.Models;

/// <summary>Çeviri geçmişindeki tek bir kaydı temsil eder.</summary>
public sealed class GecmisKaydi
{
    private readonly DateTime _zaman;
    private readonly string _kaynakDilKodu;
    private readonly string _hedefDilKodu;
    private readonly string _kaynakMetin;
    private readonly string _cevrilmisMetin;

    /// <summary>Yeni bir geçmiş kaydı oluşturur.</summary>
    public GecmisKaydi(DateTime zaman, string kaynakDilKodu, string hedefDilKodu, string kaynakMetin, string cevrilmisMetin)
    {
        _zaman = zaman;
        _kaynakDilKodu = kaynakDilKodu;
        _hedefDilKodu = hedefDilKodu;
        _kaynakMetin = kaynakMetin;
        _cevrilmisMetin = cevrilmisMetin;
    }

    /// <summary>Bir çeviri sonucundan, şimdiki zamanla geçmiş kaydı üretir.</summary>
    public static GecmisKaydi SonuctanOlustur(CeviriSonucu sonuc) =>
        new(DateTime.Now, sonuc.KaynakDil.Kod, sonuc.HedefDil.Kod, sonuc.KaynakMetin, sonuc.CevrilmisMetin);

    /// <summary>Çevirinin yapıldığı zaman.</summary>
    public DateTime Zaman => _zaman;

    /// <summary>Kaynak dil kodu.</summary>
    public string KaynakDilKodu => _kaynakDilKodu;

    /// <summary>Hedef dil kodu.</summary>
    public string HedefDilKodu => _hedefDilKodu;

    /// <summary>Özgün metin.</summary>
    public string KaynakMetin => _kaynakMetin;

    /// <summary>Çeviri.</summary>
    public string CevrilmisMetin => _cevrilmisMetin;

    /// <summary>"tr → en" biçiminde dil yönü.</summary>
    [JsonIgnore]
    public string DilYonu => $"{_kaynakDilKodu} → {_hedefDilKodu}";
}
