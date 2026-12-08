# YMH219-Translator

[![Derleme ve ekran görüntüleri](https://github.com/mah0cb/YMH219-Translator/actions/workflows/build.yml/badge.svg)](https://github.com/mah0cb/YMH219-Translator/actions/workflows/build.yml)

## 1. Proje adı ve kısa açıklama

**YMH219-Translator**, C# Windows Forms ile yazılmış bir çeviri uygulamasıdır. Kullanıcı kaynak ve hedef dili seçip metin girer. Uygulama ücretsiz **MyMemory** çeviri API'sine **asenkron** istek atar ve sonucu gösterir. İstek sürerken arayüz donmaz. Ağ veya servis hatalarında uygulama kapanmaz, formun içinde kırmızı bir Türkçe hata mesajı gösterir.

**Neden MyMemory?** Ücretsizdir, **API anahtarı gerektirmez** ve basit bir REST/JSON arayüzü vardır (`https://api.mymemory.translated.net/get?q=...&langpair=tr|en`). Bu nedenle projede hiçbir gizli anahtar, kayıt ya da yapılandırma dosyası yoktur. Depoyu klonlayan herkes doğrudan çalıştırabilir.

Proje iki katmandan oluşur:

| Proje | Hedef | İçerik |
|---|---|---|
| `Translator.Core` | `net10.0` (platformdan bağımsız sınıf kütüphanesi) | `Models/` (`Dil`, `CeviriSonucu`, `GecmisKaydi`) ve `Services/` (`CeviriServisi`, `GecmisServisi`, `CeviriException`, `GecmisException`, `CeviriHataTuru`) |
| `Translator.App` | `net10.0-windows` (WinForms) | `AnaForm` (yalnızca arayüz), `Services/SesliOkumaServisi`, `EkranGoruntusuModu`, `Program` |

Çeviri mantığı Form'da değil, `CeviriServisi` sınıfındadır. Form yalnızca servisleri çağırıp sonucu gösterir.

## 2. Kullanılan teknolojiler / NuGet paketleri

- **C# / .NET 10** (SDK `10.0.404`, `global.json` ile sabitlenmiş, `rollForward: latestFeature`)
- **Windows Forms**: TextBox, ComboBox, Button, ListView, ProgressBar (marquee), StatusStrip, SaveFileDialog, ToolTip
- **HttpClient** (tek, paylaşılan örnek) + **async/await** + `CancellationToken` (10 sn zaman aşımı)
- **System.Text.Json**: MyMemory yanıtını çözümleme ve geçmişi JSON olarak kaydetme (.NET'in içinde, ayrı paket yok)
- **NuGet:** `System.Speech` **10.0.15**: çeviriyi sesli okuma (yalnızca `Translator.App`)
- **GitHub Actions** (`windows-latest`, `actions/setup-dotnet` ile .NET `10.0.x`): temiz derleme ve otomatik ekran görüntüsü

## 3. Kurulum ve çalıştırma

Gereksinimler: Windows 10/11, [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) ve internet bağlantısı. **API anahtarı gerekmez.**

```bash
git clone https://github.com/mah0cb/YMH219-Translator.git
cd YMH219-Translator
dotnet build
dotnet run --project Translator.App
```

Visual Studio 2026 ile `YMH219-Translator.sln` dosyasını açıp **Translator.App**'i başlangıç projesi yaparak da çalıştırabilirsiniz.

> Not: Projeler macOS/Linux'ta da derlenir (`EnableWindowsTargeting`), ancak WinForms arayüzü yalnızca Windows'ta çalışır. `Translator.Core` her platformda çalışır.

### Ekran görüntüsü modu (yalnızca otomasyon için)

`Program.cs` iki özel argümanı tanır. **Normal kullanımda (argümansız açılışta) bu mod hiç devreye girmez.**

| Argüman | Ne yapar |
|---|---|
| `--ekran-goruntusu <klasör>` | Formu açar, MyMemory'ye **gerçek** çeviri istekleri gönderir (en→de, tr→fr, ardından "Merhaba, bugün nesne tabanlı programlama ödevimi bitiriyorum." tr→en). Formu `DrawToBitmap` ile `01.png` olarak kaydeder ve kapanır. |
| `--ekran-goruntusu-hata <klasör>` | Aynı çeviriyi ister ve oluşan hata ekranını `02.png` olarak kaydeder. |

GitHub Actions iş akışı (`.github/workflows/build.yml`) önce çözümü derler, sonra uygulamayı bu iki modla çalıştırır. Hata ekranı için `HTTPS_PROXY=http://127.0.0.1:9` ortam değişkeni verilir. Bu adreste bir proxy olmadığından **gerçek bir bağlantı hatası** oluşur. Görüntüler iş akışının `ekran-goruntuleri` artifact'ı olarak yüklenir.

## 4. Temel özellikler

- Hazır dil listesi (ComboBox): Türkçe, İngilizce, Almanca, Fransızca, İspanyolca, İtalyanca, Rusça, Arapça
- **⇄** butonu: kaynak ve hedef dili değiştirir (varsa metinleri de yer değiştirir)
- Asenkron çeviri: istek sürerken **Çevir** butonu devre dışı kalır, ilerleme çubuğu (marquee) döner, arayüz donmaz. **Ctrl+Enter** kısayolu da çeviri yapar.
- Salt okunur sonuç kutusu, **Kopyala** (panoya) ve **Sesli Oku** (System.Speech; hedef dile uygun Windows sesi varsa onu seçer, ikinci tıklama okumayı durdurur)
- **Çeviri geçmişi** (ListView): zaman, dil yönü, metin ve çeviri. Bir kayda çift tıklayınca forma geri yüklenir.
- **Geçmişi Kaydet**: JSON (`.json`) veya okunabilir metin (`.txt`) dosyası, UTF-8. **Temizle** ile geçmiş silinir.
- Anlık **bayt sayacı** (`64 / 500 bayt`): MyMemory'nin 500 baytlık sınırı aşılınca kırmızıya döner.
- **Hata yönetimi**: hatalar MessageBox ile değil, formdaki kırmızı etikette ve durum çubuğunda Türkçe gösterilir. Uygulama kapanmaz. `CeviriException` şu türleri ayırt eder:
  - boş metin
  - çok uzun metin (> 500 bayt)
  - aynı kaynak/hedef dil
  - ağ hatası (çevrimdışı, DNS, proxy)
  - 10 sn zaman aşımı
  - servis hatası (`responseStatus` ≠ 200, ör. 403)
  - günlük kota dolması (429 / `quotaFinished`)
  - geçersiz JSON yanıtı

## 5. Ekran görüntüleri

Görüntüler GitHub Actions'ın Windows makinesinde, yukarıdaki ekran görüntüsü moduyla, gerçek API istekleriyle alınmıştır.

**01: Başarılı çeviri ve geçmiş** (tr→en; geçmişte en→de ve tr→fr çevirileri de var)

![Başarılı çeviri](docs/screenshots/01.png)

**02: Çevrimdışı / bağlantı hatası** (formun içinde kırmızı hata mesajı ve durum çubuğu; uygulama açık kalır)

![Bağlantı hatası](docs/screenshots/02.png)

## 6. Bilinen sınırlamalar

- MyMemory'nin anahtarsız kullanımı **günlük ücretsiz kotayla** sınırlıdır (IP başına yaklaşık 5000 karakter/gün). Kota dolunca uygulama "Ücretsiz günlük çeviri kotası doldu" mesajı gösterir.
- Tek istekte en fazla **500 bayt** metin çevrilebilir. Türkçe karakterler 2 bayt olduğundan bu yaklaşık 250–500 karaktere denk gelir.
- MyMemory bir çeviri belleğidir. Çeviri kalitesi her zaman profesyonel düzeyde değildir ve otomatik dil algılama desteklenmez, kaynak dili kullanıcı seçer.
- Sesli okuma, Windows'ta o dil için yüklü bir ses yoksa varsayılan sesi (genellikle İngilizce) kullanır.
- Çeviri geçmişi yalnızca bellekte tutulur. Uygulama kapanınca kaybolur, kalıcı olması için **Geçmişi Kaydet** kullanılmalıdır. Kaydedilen dosyayı geri yükleme özelliği yoktur.
- Arayüz yalnızca Windows'ta çalışır.

## 7. Öğrenci

Mahmut Başcı, 205542016
