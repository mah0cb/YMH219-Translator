namespace Translator.Core.Services;

/// <summary>Çeviri sırasında oluşabilecek hata türleri.</summary>
public enum CeviriHataTuru
{
    /// <summary>Çevrilecek metin boş.</summary>
    BosMetin,
    /// <summary>Metin API sınırını aşıyor.</summary>
    CokUzunMetin,
    /// <summary>Dil seçimi eksik veya kaynak ile hedef aynı.</summary>
    GecersizDil,
    /// <summary>Sunucuya bağlanılamadı (internet yok, DNS, proxy vb.).</summary>
    AgHatasi,
    /// <summary>İstek belirlenen sürede yanıtlanmadı.</summary>
    ZamanAsimi,
    /// <summary>Servis hata kodu döndürdü.</summary>
    ServisHatasi,
    /// <summary>Günlük ücretsiz kota doldu.</summary>
    KotaAsildi,
    /// <summary>Yanıt beklenen JSON biçiminde değil.</summary>
    GecersizYanit,
}
