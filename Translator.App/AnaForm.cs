using Translator.Core.Models;
using Translator.Core.Services;

namespace Translator.App;

/// <summary>Çeviri uygulamasının ana penceresi. Yalnızca arayüz işlerini yapar; çeviri <see cref="CeviriServisi"/>'ndedir.</summary>
public partial class AnaForm : Form
{
    private readonly CeviriServisi _ceviriServisi;
    private CancellationTokenSource? _iptalKaynagi;

    /// <summary>Formu oluşturur ve dil listelerini doldurur.</summary>
    public AnaForm()
    {
        InitializeComponent();
        _ceviriServisi = new CeviriServisi();
        DilleriDoldur();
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
