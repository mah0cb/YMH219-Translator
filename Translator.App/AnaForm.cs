using Translator.App.Services;
using Translator.Core.Models;
using Translator.Core.Services;

namespace Translator.App;

/// <summary>Çeviri uygulamasının ana penceresi. Yalnızca arayüz işlerini yapar; çeviri <see cref="CeviriServisi"/>'ndedir.</summary>
public partial class AnaForm : Form
{
    private readonly CeviriServisi _ceviriServisi;
    private readonly GecmisServisi _gecmisServisi;
    private readonly SesliOkumaServisi _sesliOkumaServisi;
    private CancellationTokenSource? _iptalKaynagi;

    /// <summary>Formu oluşturur ve dil listelerini doldurur.</summary>
    public AnaForm()
    {
        InitializeComponent();
        _ceviriServisi = new CeviriServisi();
        _gecmisServisi = new GecmisServisi();
        _sesliOkumaServisi = new SesliOkumaServisi();
        DilleriDoldur();
        GecmisButonlariniGuncelle();
        SonucButonlariniGuncelle();
        BaytSayaciniGuncelle();
    }

    /// <summary>Şu anda bir çeviri isteğinin sürüp sürmediği.</summary>
    public bool IstekSuruyor => _iptalKaynagi != null;

    /// <summary>Sonuç kutusu değişince ilgili butonları günceller.</summary>
    private void txtSonuc_TextChanged(object? sender, EventArgs e) => SonucButonlariniGuncelle();

    /// <summary>Durum çubuğundaki metin.</summary>
    public string DurumMetni => lblDurum.Text ?? string.Empty;

    /// <summary>Sonuç kutusundaki çeviri.</summary>
    public string SonucMetni => txtSonuc.Text;

    /// <summary>Dilleri ve kaynak metni programatik olarak ayarlar (ekran görüntüsü modu için).</summary>
    public void SenaryoHazirla(string kaynakDilKodu, string hedefDilKodu, string metin)
    {
        cmbKaynakDil.SelectedItem = Dil.KoddanBul(kaynakDilKodu);
        cmbHedefDil.SelectedItem = Dil.KoddanBul(hedefDilKodu);
        txtKaynakMetin.Text = metin;
    }

    /// <summary>Hazır dil listesini iki ComboBox'a yükler (varsayılan: Türkçe → İngilizce).</summary>
    private void DilleriDoldur()
    {
        cmbKaynakDil.Items.AddRange(Dil.HazirDiller.ToArray<object>());
        cmbHedefDil.Items.AddRange(Dil.HazirDiller.ToArray<object>());
        cmbKaynakDil.SelectedItem = Dil.KoddanBul("tr");
        cmbHedefDil.SelectedItem = Dil.KoddanBul("en");
    }

    private async void btnCevir_Click(object? sender, EventArgs e)
    {
        await CeviriYapAsync();
    }

    /// <summary>
    /// Seçili dillerle kaynak metni asenkron çevirir. İstek sürerken arayüz donmaz;
    /// buton devre dışı kalır ve ilerleme çubuğu döner. Başarılıysa true döner.
    /// </summary>
    public async Task<bool> CeviriYapAsync()
    {
        if (IstekSuruyor) return false;

        var kaynak = cmbKaynakDil.SelectedItem as Dil;
        var hedef = cmbHedefDil.SelectedItem as Dil;

        HatayiTemizle();
        _iptalKaynagi = new CancellationTokenSource();
        IstekDurumunuAyarla(true);
        try
        {
            CeviriSonucu sonuc = await _ceviriServisi.CevirAsync(txtKaynakMetin.Text, kaynak!, hedef!, _iptalKaynagi.Token);
            txtSonuc.Text = sonuc.CevrilmisMetin;
            GecmiseEkle(GecmisKaydi.SonuctanOlustur(sonuc));
            lblDurum.Text = $"Çeviri tamamlandı ({sonuc.KaynakDil.Ad} → {sonuc.HedefDil.Ad}).";
            return true;
        }
        catch (CeviriException ex)
        {
            txtSonuc.Clear();
            HataGoster(ex.Message);
            return false;
        }
        catch (OperationCanceledException)
        {
            lblDurum.Text = "Çeviri iptal edildi.";
            return false;
        }
        catch (Exception ex)
        {
            // Beklenmeyen bir hatada bile uygulama kapanmaz.
            txtSonuc.Clear();
            HataGoster("Beklenmeyen bir hata oluştu: " + ex.Message);
            return false;
        }
        finally
        {
            _iptalKaynagi.Dispose();
            _iptalKaynagi = null;
            if (!IsDisposed) IstekDurumunuAyarla(false);
        }
    }

    /// <summary>Kaydı geçmiş servisine ve listenin en üstüne ekler.</summary>
    private void GecmiseEkle(GecmisKaydi kayit)
    {
        _gecmisServisi.Ekle(kayit);
        var oge = new ListViewItem(kayit.Zaman.ToString("HH:mm:ss")) { Tag = kayit };
        oge.SubItems.Add(kayit.DilYonu);
        oge.SubItems.Add(kayit.KaynakMetin);
        oge.SubItems.Add(kayit.CevrilmisMetin);
        lvGecmis.Items.Insert(0, oge);
        GecmisButonlariniGuncelle();
    }

    /// <summary>Geçmiş boşken Kaydet/Temizle butonlarını devre dışı bırakır.</summary>
    private void GecmisButonlariniGuncelle()
    {
        bool dolu = _gecmisServisi.KayitSayisi > 0;
        btnGecmisiKaydet.Enabled = dolu;
        btnGecmisiTemizle.Enabled = dolu;
    }

    /// <summary>Çift tıklanan geçmiş kaydını dilleri ve metinleriyle forma geri yükler.</summary>
    private void lvGecmis_DoubleClick(object? sender, EventArgs e)
    {
        if (lvGecmis.SelectedItems.Count == 0 || lvGecmis.SelectedItems[0].Tag is not GecmisKaydi kayit) return;
        HatayiTemizle();
        cmbKaynakDil.SelectedItem = Dil.KoddanBul(kayit.KaynakDilKodu);
        cmbHedefDil.SelectedItem = Dil.KoddanBul(kayit.HedefDilKodu);
        txtKaynakMetin.Text = kayit.KaynakMetin;
        txtSonuc.Text = kayit.CevrilmisMetin;
        lblDurum.Text = "Geçmişteki çeviri yüklendi.";
    }

    private void btnGecmisiKaydet_Click(object? sender, EventArgs e)
    {
        if (dlgGecmisKaydet.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            _gecmisServisi.DosyayaKaydet(dlgGecmisKaydet.FileName);
            HatayiTemizle();
            lblDurum.Text = $"Geçmiş kaydedildi: {dlgGecmisKaydet.FileName}";
        }
        catch (GecmisException ex)
        {
            HataGoster(ex.Message);
        }
    }

    private void btnGecmisiTemizle_Click(object? sender, EventArgs e)
    {
        _gecmisServisi.Temizle();
        lvGecmis.Items.Clear();
        GecmisButonlariniGuncelle();
        lblDurum.Text = "Geçmiş temizlendi.";
    }

    /// <summary>Kaynak ve hedef dili (varsa metinleri de) yer değiştirir.</summary>
    private void btnDilDegistir_Click(object? sender, EventArgs e)
    {
        object? eskiKaynak = cmbKaynakDil.SelectedItem;
        cmbKaynakDil.SelectedItem = cmbHedefDil.SelectedItem;
        cmbHedefDil.SelectedItem = eskiKaynak;

        if (txtSonuc.TextLength > 0)
        {
            (txtKaynakMetin.Text, txtSonuc.Text) = (txtSonuc.Text, txtKaynakMetin.Text);
        }
        lblDurum.Text = "Diller değiştirildi.";
    }

    /// <summary>Çeviriyi panoya kopyalar.</summary>
    private void btnKopyala_Click(object? sender, EventArgs e)
    {
        if (txtSonuc.TextLength == 0)
        {
            lblDurum.Text = "Kopyalanacak bir çeviri yok.";
            return;
        }
        try
        {
            Clipboard.SetText(txtSonuc.Text);
            HatayiTemizle();
            lblDurum.Text = "Çeviri panoya kopyalandı.";
        }
        catch (System.Runtime.InteropServices.ExternalException)
        {
            HataGoster("Pano şu anda kullanılamıyor, lütfen tekrar deneyin.");
        }
    }

    /// <summary>Çeviriyi hedef dile uygun sesle okur; okuma sürüyorsa durdurur.</summary>
    private void btnSesliOku_Click(object? sender, EventArgs e)
    {
        if (_sesliOkumaServisi.OkuyorMu)
        {
            _sesliOkumaServisi.Durdur();
            lblDurum.Text = "Sesli okuma durduruldu.";
            return;
        }
        string dilKodu = (cmbHedefDil.SelectedItem as Dil)?.Kod ?? "en";
        try
        {
            lblDurum.Text = _sesliOkumaServisi.Oku(txtSonuc.Text, dilKodu);
        }
        catch (InvalidOperationException ex)
        {
            HataGoster(ex.Message);
        }
    }

    /// <summary>Hata mesajını formdaki kırmızı etikette ve durum çubuğunda gösterir (MessageBox kullanılmaz).</summary>
    private void HataGoster(string mesaj)
    {
        lblHata.Text = "⚠ " + mesaj;
        lblHata.Visible = true;
        lblDurum.Text = "Hata: " + mesaj;
        lblDurum.ForeColor = Color.FromArgb(192, 0, 0);
    }

    /// <summary>Kırmızı hata etiketini gizler.</summary>
    private void HatayiTemizle()
    {
        lblHata.Visible = false;
        lblHata.Text = string.Empty;
        lblDurum.ForeColor = SystemColors.ControlText;
    }

    /// <summary>Sonuç boşken Kopyala ve Sesli Oku butonlarını devre dışı bırakır.</summary>
    private void SonucButonlariniGuncelle()
    {
        bool dolu = txtSonuc.TextLength > 0;
        btnKopyala.Enabled = dolu;
        btnSesliOku.Enabled = dolu;
    }

    /// <summary>Kaynak metnin UTF-8 bayt sayısını gösterir; sınır aşılırsa kırmızıya döner.</summary>
    private void BaytSayaciniGuncelle()
    {
        int bayt = System.Text.Encoding.UTF8.GetByteCount(txtKaynakMetin.Text.Trim());
        lblKarakterSayaci.Text = $"{bayt} / {CeviriServisi.MaksimumBayt} bayt";
        lblKarakterSayaci.ForeColor = bayt > CeviriServisi.MaksimumBayt ? Color.FromArgb(192, 0, 0) : SystemColors.GrayText;
    }

    private void txtKaynakMetin_TextChanged(object? sender, EventArgs e) => BaytSayaciniGuncelle();

    /// <summary>Ctrl+Enter kısayolu ile çeviri başlatır.</summary>
    private async void txtKaynakMetin_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Control && e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            await CeviriYapAsync();
        }
    }

    /// <summary>İstek sürerken butonu kilitler ve ilerleme çubuğunu gösterir.</summary>
    private void IstekDurumunuAyarla(bool suruyor)
    {
        btnCevir.Enabled = !suruyor;
        btnCevir.Text = suruyor ? "Çevriliyor..." : "Çevir";
        prgIstek.Visible = suruyor;
        if (suruyor) lblDurum.Text = "Çeviri isteniyor...";
    }

    /// <summary>Form kapanırken süren isteği iptal eder.</summary>
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _iptalKaynagi?.Cancel();
        base.OnFormClosing(e);
    }

    /// <summary>Form kapandıktan sonra konuşma motorunu serbest bırakır.</summary>
    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _sesliOkumaServisi.Dispose();
        base.OnFormClosed(e);
    }
}
