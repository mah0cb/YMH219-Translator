#nullable enable

namespace Translator.App;

partial class AnaForm
{
    private System.ComponentModel.IContainer? components = null;

    private Label lblKaynakDil = null!;
    private ComboBox cmbKaynakDil = null!;
    private Button btnDilDegistir = null!;
    private Label lblHedefDil = null!;
    private ComboBox cmbHedefDil = null!;
    private Label lblKaynakMetin = null!;
    private TextBox txtKaynakMetin = null!;
    private Label lblKarakterSayaci = null!;
    private Label lblSonuc = null!;
    private TextBox txtSonuc = null!;
    private Button btnCevir = null!;
    private ProgressBar prgIstek = null!;
    private Button btnKopyala = null!;
    private Button btnSesliOku = null!;
    private ToolTip ttIpucu = null!;
    private Label lblHata = null!;
    private Label lblGecmis = null!;
    private ListView lvGecmis = null!;
    private ColumnHeader colZaman = null!;
    private ColumnHeader colYon = null!;
    private ColumnHeader colMetin = null!;
    private ColumnHeader colCeviri = null!;
    private Button btnGecmisiKaydet = null!;
    private Button btnGecmisiTemizle = null!;
    private SaveFileDialog dlgGecmisKaydet = null!;
    private StatusStrip stsDurum = null!;
    private ToolStripStatusLabel lblDurum = null!;

    /// <summary>Kullanılan kaynakları serbest bırakır.</summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    /// <summary>Form kontrollerini oluşturur ve yerleştirir.</summary>
    private void InitializeComponent()
    {
        lblKaynakDil = new Label();
        cmbKaynakDil = new ComboBox();
        components = new System.ComponentModel.Container();
        btnDilDegistir = new Button();
        lblHedefDil = new Label();
        cmbHedefDil = new ComboBox();
        lblKaynakMetin = new Label();
        txtKaynakMetin = new TextBox();
        lblKarakterSayaci = new Label();
        lblSonuc = new Label();
        txtSonuc = new TextBox();
        btnCevir = new Button();
        prgIstek = new ProgressBar();
        btnKopyala = new Button();
        btnSesliOku = new Button();
        ttIpucu = new ToolTip(components);
        lblHata = new Label();
        lblGecmis = new Label();
        lvGecmis = new ListView();
        colZaman = new ColumnHeader();
        colYon = new ColumnHeader();
        colMetin = new ColumnHeader();
        colCeviri = new ColumnHeader();
        btnGecmisiKaydet = new Button();
        btnGecmisiTemizle = new Button();
        dlgGecmisKaydet = new SaveFileDialog();
        stsDurum = new StatusStrip();
        lblDurum = new ToolStripStatusLabel();
        stsDurum.SuspendLayout();
        SuspendLayout();

        // lblKaynakDil
        lblKaynakDil.AutoSize = true;
        lblKaynakDil.Location = new Point(12, 14);
        lblKaynakDil.Name = "lblKaynakDil";
        lblKaynakDil.Text = "Kaynak dil:";

        // cmbKaynakDil
        cmbKaynakDil.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbKaynakDil.Location = new Point(12, 36);
        cmbKaynakDil.Name = "cmbKaynakDil";
        cmbKaynakDil.Size = new Size(420, 25);
        cmbKaynakDil.TabIndex = 0;

        // btnDilDegistir
        btnDilDegistir.Font = new Font("Segoe UI Symbol", 12F, FontStyle.Bold);
        btnDilDegistir.Location = new Point(436, 33);
        btnDilDegistir.Name = "btnDilDegistir";
        btnDilDegistir.Size = new Size(28, 30);
        btnDilDegistir.TabIndex = 1;
        btnDilDegistir.Text = "⇄";
        btnDilDegistir.UseVisualStyleBackColor = true;
        btnDilDegistir.Click += btnDilDegistir_Click;
        ttIpucu.SetToolTip(btnDilDegistir, "Dilleri değiştir");

        // lblHedefDil
        lblHedefDil.AutoSize = true;
        lblHedefDil.Location = new Point(468, 14);
        lblHedefDil.Name = "lblHedefDil";
        lblHedefDil.Text = "Hedef dil:";

        // cmbHedefDil
        cmbHedefDil.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbHedefDil.Location = new Point(468, 36);
        cmbHedefDil.Name = "cmbHedefDil";
        cmbHedefDil.Size = new Size(420, 25);
        cmbHedefDil.TabIndex = 2;

        // lblKaynakMetin
        lblKaynakMetin.AutoSize = true;
        lblKaynakMetin.Location = new Point(12, 74);
        lblKaynakMetin.Name = "lblKaynakMetin";
        lblKaynakMetin.Text = "Çevrilecek metin:";

        // txtKaynakMetin
        txtKaynakMetin.Location = new Point(12, 96);
        txtKaynakMetin.Multiline = true;
        txtKaynakMetin.Name = "txtKaynakMetin";
        txtKaynakMetin.ScrollBars = ScrollBars.Vertical;
        txtKaynakMetin.Size = new Size(420, 150);
        txtKaynakMetin.TabIndex = 3;
        txtKaynakMetin.TextChanged += txtKaynakMetin_TextChanged;
        txtKaynakMetin.KeyDown += txtKaynakMetin_KeyDown;
        ttIpucu.SetToolTip(txtKaynakMetin, "Ctrl+Enter ile çevirebilirsiniz.");

        // lblKarakterSayaci
        lblKarakterSayaci.ForeColor = SystemColors.GrayText;
        lblKarakterSayaci.Location = new Point(232, 250);
        lblKarakterSayaci.Name = "lblKarakterSayaci";
        lblKarakterSayaci.Size = new Size(200, 20);
        lblKarakterSayaci.Text = "0 / 500 bayt";
        lblKarakterSayaci.TextAlign = ContentAlignment.MiddleRight;

        // lblSonuc
        lblSonuc.AutoSize = true;
        lblSonuc.Location = new Point(468, 74);
        lblSonuc.Name = "lblSonuc";
        lblSonuc.Text = "Çeviri:";

        // txtSonuc
        txtSonuc.BackColor = SystemColors.Window;
        txtSonuc.Location = new Point(468, 96);
        txtSonuc.Multiline = true;
        txtSonuc.Name = "txtSonuc";
        txtSonuc.ReadOnly = true;
        txtSonuc.ScrollBars = ScrollBars.Vertical;
        txtSonuc.Size = new Size(420, 150);
        txtSonuc.TabIndex = 6;
        txtSonuc.TextChanged += txtSonuc_TextChanged;

        // btnCevir
        btnCevir.Location = new Point(12, 276);
        btnCevir.Name = "btnCevir";
        btnCevir.Size = new Size(120, 34);
        btnCevir.TabIndex = 4;
        btnCevir.Text = "Çevir";
        btnCevir.UseVisualStyleBackColor = true;
        btnCevir.Click += btnCevir_Click;

        // prgIstek
        prgIstek.Location = new Point(144, 284);
        prgIstek.MarqueeAnimationSpeed = 30;
        prgIstek.Name = "prgIstek";
        prgIstek.Size = new Size(200, 18);
        prgIstek.Style = ProgressBarStyle.Marquee;
        prgIstek.Visible = false;

        // lblHata
        lblHata.BackColor = Color.FromArgb(255, 235, 235);
        lblHata.BorderStyle = BorderStyle.FixedSingle;
        lblHata.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        lblHata.ForeColor = Color.FromArgb(192, 0, 0);
        lblHata.Location = new Point(12, 320);
        lblHata.Name = "lblHata";
        lblHata.Padding = new Padding(6, 0, 6, 0);
        lblHata.Size = new Size(876, 44);
        lblHata.TextAlign = ContentAlignment.MiddleLeft;
        lblHata.Visible = false;

        // lblGecmis
        lblGecmis.AutoSize = true;
        lblGecmis.Location = new Point(12, 372);
        lblGecmis.Name = "lblGecmis";
        lblGecmis.Text = "Çeviri geçmişi (yüklemek için çift tıklayın):";

        // lvGecmis
        colZaman.Text = "Zaman";
        colZaman.Width = 80;
        colYon.Text = "Yön";
        colYon.Width = 70;
        colMetin.Text = "Metin";
        colMetin.Width = 355;
        colCeviri.Text = "Çeviri";
        colCeviri.Width = 365;
        lvGecmis.Columns.AddRange(new ColumnHeader[] { colZaman, colYon, colMetin, colCeviri });
        lvGecmis.FullRowSelect = true;
        lvGecmis.GridLines = true;
        lvGecmis.HeaderStyle = ColumnHeaderStyle.Nonclickable;
        lvGecmis.Location = new Point(12, 394);
        lvGecmis.MultiSelect = false;
        lvGecmis.Name = "lvGecmis";
        lvGecmis.Size = new Size(876, 190);
        lvGecmis.TabIndex = 10;
        lvGecmis.UseCompatibleStateImageBehavior = false;
        lvGecmis.View = View.Details;
        lvGecmis.DoubleClick += lvGecmis_DoubleClick;

        // btnGecmisiKaydet
        btnGecmisiKaydet.Location = new Point(628, 592);
        btnGecmisiKaydet.Name = "btnGecmisiKaydet";
        btnGecmisiKaydet.Size = new Size(140, 32);
        btnGecmisiKaydet.TabIndex = 11;
        btnGecmisiKaydet.Text = "Geçmişi Kaydet";
        btnGecmisiKaydet.UseVisualStyleBackColor = true;
        btnGecmisiKaydet.Click += btnGecmisiKaydet_Click;

        // btnGecmisiTemizle
        btnGecmisiTemizle.Location = new Point(778, 592);
        btnGecmisiTemizle.Name = "btnGecmisiTemizle";
        btnGecmisiTemizle.Size = new Size(110, 32);
        btnGecmisiTemizle.TabIndex = 12;
        btnGecmisiTemizle.Text = "Temizle";
        btnGecmisiTemizle.UseVisualStyleBackColor = true;
        btnGecmisiTemizle.Click += btnGecmisiTemizle_Click;

        // dlgGecmisKaydet
        dlgGecmisKaydet.DefaultExt = "json";
        dlgGecmisKaydet.FileName = "ceviri-gecmisi";
        dlgGecmisKaydet.Filter = "JSON dosyası (*.json)|*.json|Metin dosyası (*.txt)|*.txt";
        dlgGecmisKaydet.Title = "Çeviri geçmişini kaydet";

        // btnKopyala
        btnKopyala.Location = new Point(668, 276);
        btnKopyala.Name = "btnKopyala";
        btnKopyala.Size = new Size(105, 34);
        btnKopyala.TabIndex = 7;
        btnKopyala.Text = "Kopyala";
        btnKopyala.UseVisualStyleBackColor = true;
        btnKopyala.Click += btnKopyala_Click;

        // btnSesliOku
        btnSesliOku.Location = new Point(783, 276);
        btnSesliOku.Name = "btnSesliOku";
        btnSesliOku.Size = new Size(105, 34);
        btnSesliOku.TabIndex = 8;
        btnSesliOku.Text = "Sesli Oku";
        btnSesliOku.UseVisualStyleBackColor = true;
        btnSesliOku.Click += btnSesliOku_Click;

        // stsDurum
        stsDurum.Items.AddRange(new ToolStripItem[] { lblDurum });
        stsDurum.Name = "stsDurum";
        stsDurum.SizingGrip = false;

        // lblDurum
        lblDurum.Name = "lblDurum";
        lblDurum.Spring = true;
        lblDurum.TextAlign = ContentAlignment.MiddleLeft;
        lblDurum.Text = "Hazır.";

        // AnaForm
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 660);
        Controls.Add(lblKaynakDil);
        Controls.Add(cmbKaynakDil);
        Controls.Add(btnDilDegistir);
        Controls.Add(lblHedefDil);
        Controls.Add(cmbHedefDil);
        Controls.Add(lblKaynakMetin);
        Controls.Add(txtKaynakMetin);
        Controls.Add(lblKarakterSayaci);
        Controls.Add(lblSonuc);
        Controls.Add(txtSonuc);
        Controls.Add(btnCevir);
        Controls.Add(prgIstek);
        Controls.Add(btnKopyala);
        Controls.Add(btnSesliOku);
        Controls.Add(lblHata);
        Controls.Add(lblGecmis);
        Controls.Add(lvGecmis);
        Controls.Add(btnGecmisiKaydet);
        Controls.Add(btnGecmisiTemizle);
        Controls.Add(stsDurum);
        Font = new Font("Segoe UI", 9.75F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "AnaForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 Çevirmen — MyMemory";
        stsDurum.ResumeLayout(false);
        stsDurum.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
