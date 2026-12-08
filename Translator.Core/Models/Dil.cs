namespace Translator.Core.Models;

/// <summary>Çeviride kullanılabilen bir dili (ISO kodu ve Türkçe adı) temsil eder.</summary>
public sealed class Dil
{
    private readonly string _kod;
    private readonly string _ad;

    /// <summary>Yeni bir dil oluşturur.</summary>
    public Dil(string kod, string ad)
    {
        if (string.IsNullOrWhiteSpace(kod)) throw new ArgumentException("Dil kodu boş olamaz.", nameof(kod));
        if (string.IsNullOrWhiteSpace(ad)) throw new ArgumentException("Dil adı boş olamaz.", nameof(ad));
        _kod = kod.Trim().ToLowerInvariant();
        _ad = ad.Trim();
    }

    /// <summary>ISO 639-1 dil kodu (ör. "tr").</summary>
    public string Kod => _kod;

    /// <summary>Dilin Türkçe adı (ör. "Türkçe").</summary>
    public string Ad => _ad;

    /// <summary>Uygulamanın desteklediği hazır dil listesi.</summary>
    public static IReadOnlyList<Dil> HazirDiller { get; } = new List<Dil>
    {
        new("tr", "Türkçe"),
        new("en", "İngilizce"),
        new("de", "Almanca"),
        new("fr", "Fransızca"),
        new("es", "İspanyolca"),
        new("it", "İtalyanca"),
        new("ru", "Rusça"),
        new("ar", "Arapça"),
    }.AsReadOnly();

    /// <summary>Koda göre hazır dili bulur; bulunamazsa null döner.</summary>
    public static Dil? KoddanBul(string kod) =>
        HazirDiller.FirstOrDefault(d => string.Equals(d.Kod, kod, StringComparison.OrdinalIgnoreCase));

    /// <summary>ComboBox gibi kontrollerde görünen metin.</summary>
    public override string ToString() => $"{_ad} ({_kod})";

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is Dil diger && diger._kod == _kod;

    /// <inheritdoc />
    public override int GetHashCode() => _kod.GetHashCode();
}
