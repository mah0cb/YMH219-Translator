namespace Translator.Core.Services;

/// <summary>Geçmiş dosyası işlemlerindeki hataları Türkçe mesajla taşır.</summary>
public sealed class GecmisException : Exception
{
    /// <summary>Yeni bir geçmiş hatası oluşturur.</summary>
    public GecmisException(string mesaj, Exception? icHata = null) : base(mesaj, icHata) { }
}
