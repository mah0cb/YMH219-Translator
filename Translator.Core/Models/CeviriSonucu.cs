namespace Translator.Core.Models;

/// <summary>Başarılı bir çeviri isteğinin sonucunu tutar.</summary>
public sealed class CeviriSonucu
{
    private readonly string _kaynakMetin;
    private readonly string _cevrilmisMetin;
    private readonly Dil _kaynakDil;
    private readonly Dil _hedefDil;
    private readonly double _eslesmeOrani;

    /// <summary>Yeni bir çeviri sonucu oluşturur.</summary>
    public CeviriSonucu(string kaynakMetin, string cevrilmisMetin, Dil kaynakDil, Dil hedefDil, double eslesmeOrani)
    {
        _kaynakMetin = kaynakMetin;
        _cevrilmisMetin = cevrilmisMetin;
        _kaynakDil = kaynakDil;
        _hedefDil = hedefDil;
        _eslesmeOrani = eslesmeOrani;
    }

    /// <summary>Çevrilen özgün metin.</summary>
    public string KaynakMetin => _kaynakMetin;

    /// <summary>API'den dönen çeviri.</summary>
    public string CevrilmisMetin => _cevrilmisMetin;

    /// <summary>Kaynak dil.</summary>
    public Dil KaynakDil => _kaynakDil;

    /// <summary>Hedef dil.</summary>
    public Dil HedefDil => _hedefDil;

    /// <summary>MyMemory'nin bildirdiği eşleşme oranı (0–1).</summary>
    public double EslesmeOrani => _eslesmeOrani;
}
