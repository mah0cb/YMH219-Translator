using Translator.Core.Models;
using Translator.Core.Services;

namespace Translator.App;

/// <summary>Çeviri uygulamasının ana penceresi. Yalnızca arayüz işlerini yapar; çeviri <see cref="CeviriServisi"/>'ndedir.</summary>
public partial class AnaForm : Form
{
    private readonly CeviriServisi _ceviriServisi;
    private readonly GecmisServisi _gecmisServisi;
    private CancellationTokenSource? _iptalKaynagi;

    /// <summary>Formu oluşturur ve dil listelerini doldurur.</summary>
    public AnaForm()
    {
        InitializeComponent();
        _ceviriServisi = new CeviriServisi();
        _gecmisServisi = new GecmisServisi();
        DilleriDoldur();
        GecmisButonlariniGuncelle();
    }

    /// <summary>Şu anda bir çeviri isteğinin sürüp sürmediği.</summary>
    public bool IstekSuruyor => _iptalKaynagi != null;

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
            lblDurum.Text = "Hata: " + ex.Message;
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
            lblDurum.Text = "Beklenmeyen hata: " + ex.Message;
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
            lblDurum.Text = $"Geçmiş kaydedildi: {dlgGecmisKaydet.FileName}";
        }
        catch (GecmisException ex)
        {
            lblDurum.Text = "Hata: " + ex.Message;
        }
    }

    private void btnGecmisiTemizle_Click(object? sender, EventArgs e)
    {
        _gecmisServisi.Temizle();
        lvGecmis.Items.Clear();
        GecmisButonlariniGuncelle();
        lblDurum.Text = "Geçmiş temizlendi.";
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
}
