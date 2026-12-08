using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using Translator.Core.Models;

namespace Translator.Core.Services;

/// <summary>Bellekteki çeviri geçmişini tutar ve dosyaya (JSON veya metin) kaydeder.</summary>
public sealed class GecmisServisi
{
    private static readonly JsonSerializerOptions JsonAyarlari = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping, // Türkçe karakterler okunur kalsın.
    };

    private readonly List<GecmisKaydi> _kayitlar = new();

    /// <summary>Kayıtlar, en yenisi başta olacak şekilde.</summary>
    public IReadOnlyList<GecmisKaydi> Kayitlar => _kayitlar.AsReadOnly();

    /// <summary>Kayıt sayısı.</summary>
    public int KayitSayisi => _kayitlar.Count;

    /// <summary>Geçmişin başına yeni bir kayıt ekler.</summary>
    public void Ekle(GecmisKaydi kayit)
    {
        ArgumentNullException.ThrowIfNull(kayit);
        _kayitlar.Insert(0, kayit);
    }

    /// <summary>Tüm geçmişi siler.</summary>
    public void Temizle() => _kayitlar.Clear();

    /// <summary>
    /// Geçmişi verilen yola kaydeder. Uzantı ".json" ise JSON, değilse okunabilir metin biçimi kullanılır.
    /// </summary>
    /// <exception cref="GecmisException">Geçmiş boşsa veya dosya yazılamazsa.</exception>
    public void DosyayaKaydet(string dosyaYolu)
    {
        if (string.IsNullOrWhiteSpace(dosyaYolu))
            throw new GecmisException("Geçerli bir dosya yolu seçilmedi.");
        if (_kayitlar.Count == 0)
            throw new GecmisException("Kaydedilecek çeviri geçmişi yok.");

        string icerik = Path.GetExtension(dosyaYolu).Equals(".json", StringComparison.OrdinalIgnoreCase)
            ? JsonOlarakYaz()
            : MetinOlarakYaz();

        try
        {
            File.WriteAllText(dosyaYolu, icerik, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        }
        catch (UnauthorizedAccessException ex)
        {
            throw new GecmisException("Dosyaya yazma izni yok. Başka bir konum seçin.", ex);
        }
        catch (DirectoryNotFoundException ex)
        {
            throw new GecmisException("Seçilen klasör bulunamadı.", ex);
        }
        catch (IOException ex)
        {
            throw new GecmisException("Dosya kaydedilemedi (dosya başka bir programda açık olabilir).", ex);
        }
    }

    /// <summary>Geçmişi JSON metnine dönüştürür.</summary>
    public string JsonOlarakYaz() => JsonSerializer.Serialize(_kayitlar, JsonAyarlari);

    /// <summary>Geçmişi okunabilir düz metne dönüştürür.</summary>
    public string MetinOlarakYaz()
    {
        var sb = new StringBuilder();
        sb.AppendLine("YMH219 Çevirmen — Çeviri Geçmişi");
        sb.AppendLine(new string('=', 40));
        foreach (GecmisKaydi k in _kayitlar)
        {
            sb.AppendLine($"[{k.Zaman:dd.MM.yyyy HH:mm:ss}] {k.DilYonu}");
            sb.AppendLine($"  Metin : {k.KaynakMetin}");
            sb.AppendLine($"  Çeviri: {k.CevrilmisMetin}");
            sb.AppendLine();
        }
        return sb.ToString();
    }
}
