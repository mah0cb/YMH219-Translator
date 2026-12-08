namespace Translator.Core.Services;

/// <summary>Çeviri işlemindeki hataları, kullanıcıya gösterilebilecek Türkçe bir mesajla taşır.</summary>
public sealed class CeviriException : Exception
{
    private readonly CeviriHataTuru _hataTuru;

    /// <summary>Yeni bir çeviri hatası oluşturur.</summary>
    public CeviriException(CeviriHataTuru hataTuru, string mesaj, Exception? icHata = null)
        : base(mesaj, icHata)
    {
        _hataTuru = hataTuru;
    }

    /// <summary>Hatanın türü.</summary>
    public CeviriHataTuru HataTuru => _hataTuru;
}
