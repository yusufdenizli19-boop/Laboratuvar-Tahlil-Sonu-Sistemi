namespace WindowsFormsApp1
{
    partial class FrmRaporVeKarsilastirma
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TabControl tabRaporlar;
        private System.Windows.Forms.TabPage tabFiltreVeOnay;
        private System.Windows.Forms.TabPage tabHastaRaporu;
        private System.Windows.Forms.TabPage tabGunlukVeAnormal;

        // Tab 1: Filtre, Onay & Değişim Takibi
        private System.Windows.Forms.GroupBox grpFiltre;
        private System.Windows.Forms.Label lblHastaAra;
        private System.Windows.Forms.TextBox txtHastaAra;
        private System.Windows.Forms.Label lblKat;
        private System.Windows.Forms.ComboBox cmbKategori;
        private System.Windows.Forms.Label lblTur;
        private System.Windows.Forms.ComboBox cmbTahlilTuru;
        private System.Windows.Forms.CheckBox chkTarih;
        private System.Windows.Forms.DateTimePicker dtpTarih;
        private System.Windows.Forms.CheckBox chkSadeceAnormal;
        private System.Windows.Forms.Button btnFiltrele;
        private System.Windows.Forms.Button btnFiltreTemizle;
        private System.Windows.Forms.DataGridView dgvSonuclar;
        private System.Windows.Forms.GroupBox grpAksiyon;
        private System.Windows.Forms.Button btnFarkHesapla;
        private System.Windows.Forms.Button btnPdfRapor;
        private System.Windows.Forms.Button btnAiYorum;
        private System.Windows.Forms.Label lblDoktorNotu;
        private System.Windows.Forms.TextBox txtDoktorNotu;
        private System.Windows.Forms.Button btnOnayla;
        private System.Windows.Forms.Button btnLogGoruntule;

        // Tab 2: Hasta Bazlı Rapor & Geçmiş Karşılaştırma
        private System.Windows.Forms.Panel pnlHastaSecim;
        private System.Windows.Forms.Label lblRaporHasta;
        private System.Windows.Forms.ComboBox cmbRaporHasta;
        private System.Windows.Forms.Button btnHastaRaporGetir;
        private System.Windows.Forms.Label lblHastaOzeti;
        private System.Windows.Forms.SplitContainer splitHasta;
        private System.Windows.Forms.GroupBox grpHastaGecmisi;
        private System.Windows.Forms.DataGridView dgvHastaGecmisi;
        private System.Windows.Forms.GroupBox grpHastaDegisim;
        private System.Windows.Forms.DataGridView dgvHastaDegisim;

        // Tab 3: Günlük Sayı Raporu & Anormal Listesi
        private System.Windows.Forms.SplitContainer splitOzet;
        private System.Windows.Forms.GroupBox grpGunluk;
        private System.Windows.Forms.DataGridView dgvGunlukRapor;
        private System.Windows.Forms.GroupBox grpAnormal;
        private System.Windows.Forms.DataGridView dgvAnormalListe;
        private System.Windows.Forms.Button btnOzetYenile;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tabRaporlar = new System.Windows.Forms.TabControl();
            this.tabFiltreVeOnay = new System.Windows.Forms.TabPage();
            this.grpAksiyon = new System.Windows.Forms.GroupBox();
            this.btnLogGoruntule = new System.Windows.Forms.Button();
            this.btnOnayla = new System.Windows.Forms.Button();
            this.txtDoktorNotu = new System.Windows.Forms.TextBox();
            this.lblDoktorNotu = new System.Windows.Forms.Label();
            this.btnFarkHesapla = new System.Windows.Forms.Button();
            this.btnPdfRapor = new System.Windows.Forms.Button();
            this.btnAiYorum = new System.Windows.Forms.Button();
            this.dgvSonuclar = new System.Windows.Forms.DataGridView();
            this.grpFiltre = new System.Windows.Forms.GroupBox();
            this.btnFiltreTemizle = new System.Windows.Forms.Button();
            this.btnFiltrele = new System.Windows.Forms.Button();
            this.chkSadeceAnormal = new System.Windows.Forms.CheckBox();
            this.dtpTarih = new System.Windows.Forms.DateTimePicker();
            this.chkTarih = new System.Windows.Forms.CheckBox();
            this.cmbTahlilTuru = new System.Windows.Forms.ComboBox();
            this.lblTur = new System.Windows.Forms.Label();
            this.cmbKategori = new System.Windows.Forms.ComboBox();
            this.lblKat = new System.Windows.Forms.Label();
            this.txtHastaAra = new System.Windows.Forms.TextBox();
            this.lblHastaAra = new System.Windows.Forms.Label();
            this.tabHastaRaporu = new System.Windows.Forms.TabPage();
            this.splitHasta = new System.Windows.Forms.SplitContainer();
            this.grpHastaGecmisi = new System.Windows.Forms.GroupBox();
            this.dgvHastaGecmisi = new System.Windows.Forms.DataGridView();
            this.grpHastaDegisim = new System.Windows.Forms.GroupBox();
            this.dgvHastaDegisim = new System.Windows.Forms.DataGridView();
            this.pnlHastaSecim = new System.Windows.Forms.Panel();
            this.lblHastaOzeti = new System.Windows.Forms.Label();
            this.btnHastaRaporGetir = new System.Windows.Forms.Button();
            this.cmbRaporHasta = new System.Windows.Forms.ComboBox();
            this.lblRaporHasta = new System.Windows.Forms.Label();
            this.tabGunlukVeAnormal = new System.Windows.Forms.TabPage();
            this.splitOzet = new System.Windows.Forms.SplitContainer();
            this.grpGunluk = new System.Windows.Forms.GroupBox();
            this.btnOzetYenile = new System.Windows.Forms.Button();
            this.dgvGunlukRapor = new System.Windows.Forms.DataGridView();
            this.grpAnormal = new System.Windows.Forms.GroupBox();
            this.dgvAnormalListe = new System.Windows.Forms.DataGridView();
            this.tabRaporlar.SuspendLayout();
            this.tabFiltreVeOnay.SuspendLayout();
            this.grpAksiyon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSonuclar)).BeginInit();
            this.grpFiltre.SuspendLayout();
            this.tabHastaRaporu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitHasta)).BeginInit();
            this.splitHasta.Panel1.SuspendLayout();
            this.splitHasta.Panel2.SuspendLayout();
            this.splitHasta.SuspendLayout();
            this.grpHastaGecmisi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHastaGecmisi)).BeginInit();
            this.grpHastaDegisim.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHastaDegisim)).BeginInit();
            this.pnlHastaSecim.SuspendLayout();
            this.tabGunlukVeAnormal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitOzet)).BeginInit();
            this.splitOzet.Panel1.SuspendLayout();
            this.splitOzet.Panel2.SuspendLayout();
            this.splitOzet.SuspendLayout();
            this.grpGunluk.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGunlukRapor)).BeginInit();
            this.grpAnormal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAnormalListe)).BeginInit();
            this.SuspendLayout();
            // 
            // tabRaporlar
            // 
            this.tabRaporlar.Controls.Add(this.tabFiltreVeOnay);
            this.tabRaporlar.Controls.Add(this.tabHastaRaporu);
            this.tabRaporlar.Controls.Add(this.tabGunlukVeAnormal);
            this.tabRaporlar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabRaporlar.Location = new System.Drawing.Point(0, 0);
            this.tabRaporlar.Name = "tabRaporlar";
            this.tabRaporlar.SelectedIndex = 0;
            this.tabRaporlar.Size = new System.Drawing.Size(1020, 620);
            this.tabRaporlar.TabIndex = 0;
            // 
            // tabFiltreVeOnay
            // 
            this.tabFiltreVeOnay.Controls.Add(this.grpAksiyon);
            this.tabFiltreVeOnay.Controls.Add(this.dgvSonuclar);
            this.tabFiltreVeOnay.Controls.Add(this.grpFiltre);
            this.tabFiltreVeOnay.Location = new System.Drawing.Point(4, 24);
            this.tabFiltreVeOnay.Name = "tabFiltreVeOnay";
            this.tabFiltreVeOnay.Padding = new System.Windows.Forms.Padding(10);
            this.tabFiltreVeOnay.Size = new System.Drawing.Size(1012, 592);
            this.tabFiltreVeOnay.TabIndex = 0;
            this.tabFiltreVeOnay.Text = "Sonuç Filtreleme, Karşılaştırma ve Onay";
            this.tabFiltreVeOnay.UseVisualStyleBackColor = true;
            // 
            // grpFiltre
            // 
            this.grpFiltre.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpFiltre.Controls.Add(this.btnFiltreTemizle);
            this.grpFiltre.Controls.Add(this.btnFiltrele);
            this.grpFiltre.Controls.Add(this.chkSadeceAnormal);
            this.grpFiltre.Controls.Add(this.dtpTarih);
            this.grpFiltre.Controls.Add(this.chkTarih);
            this.grpFiltre.Controls.Add(this.cmbTahlilTuru);
            this.grpFiltre.Controls.Add(this.lblTur);
            this.grpFiltre.Controls.Add(this.cmbKategori);
            this.grpFiltre.Controls.Add(this.lblKat);
            this.grpFiltre.Controls.Add(this.txtHastaAra);
            this.grpFiltre.Controls.Add(this.lblHastaAra);
            this.grpFiltre.Location = new System.Drawing.Point(12, 10);
            this.grpFiltre.Name = "grpFiltre";
            this.grpFiltre.Size = new System.Drawing.Size(988, 100);
            this.grpFiltre.TabIndex = 0;
            this.grpFiltre.TabStop = false;
            this.grpFiltre.Text = "Arama ve Filtreleme (Hasta / Kategori / Tahlil Türü / Tarih / Anormal)";
            // 
            // lblHastaAra
            // 
            this.lblHastaAra.AutoSize = true;
            this.lblHastaAra.Location = new System.Drawing.Point(14, 28);
            this.lblHastaAra.Name = "lblHastaAra";
            this.lblHastaAra.Size = new System.Drawing.Size(96, 17);
            this.lblHastaAra.TabIndex = 0;
            this.lblHastaAra.Text = "Hasta (Ad/TC):";
            // 
            // txtHastaAra
            // 
            this.txtHastaAra.Location = new System.Drawing.Point(115, 25);
            this.txtHastaAra.Name = "txtHastaAra";
            this.txtHastaAra.Size = new System.Drawing.Size(180, 23);
            this.txtHastaAra.TabIndex = 1;
            // 
            // lblKat
            // 
            this.lblKat.AutoSize = true;
            this.lblKat.Location = new System.Drawing.Point(312, 28);
            this.lblKat.Name = "lblKat";
            this.lblKat.Size = new System.Drawing.Size(60, 17);
            this.lblKat.TabIndex = 2;
            this.lblKat.Text = "Kategori:";
            // 
            // cmbKategori
            // 
            this.cmbKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKategori.FormattingEnabled = true;
            this.cmbKategori.Items.AddRange(new object[] { "Tümü", "Kan", "Idrar", "Hormon" });
            this.cmbKategori.Location = new System.Drawing.Point(380, 25);
            this.cmbKategori.Name = "cmbKategori";
            this.cmbKategori.Size = new System.Drawing.Size(120, 24);
            this.cmbKategori.TabIndex = 3;
            // 
            // lblTur
            // 
            this.lblTur.AutoSize = true;
            this.lblTur.Location = new System.Drawing.Point(520, 28);
            this.lblTur.Name = "lblTur";
            this.lblTur.Size = new System.Drawing.Size(76, 17);
            this.lblTur.TabIndex = 4;
            this.lblTur.Text = "Tahlil Türü:";
            // 
            // cmbTahlilTuru
            // 
            this.cmbTahlilTuru.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTahlilTuru.FormattingEnabled = true;
            this.cmbTahlilTuru.Location = new System.Drawing.Point(605, 25);
            this.cmbTahlilTuru.Name = "cmbTahlilTuru";
            this.cmbTahlilTuru.Size = new System.Drawing.Size(230, 24);
            this.cmbTahlilTuru.TabIndex = 5;
            // 
            // chkTarih
            // 
            this.chkTarih.AutoSize = true;
            this.chkTarih.Location = new System.Drawing.Point(14, 64);
            this.chkTarih.Name = "chkTarih";
            this.chkTarih.Size = new System.Drawing.Size(112, 21);
            this.chkTarih.TabIndex = 6;
            this.chkTarih.Text = "Tarihe Göre:";
            this.chkTarih.UseVisualStyleBackColor = true;
            this.chkTarih.CheckedChanged += new System.EventHandler(this.chkTarih_CheckedChanged);
            // 
            // dtpTarih
            // 
            this.dtpTarih.Enabled = false;
            this.dtpTarih.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTarih.Location = new System.Drawing.Point(132, 62);
            this.dtpTarih.Name = "dtpTarih";
            this.dtpTarih.Size = new System.Drawing.Size(140, 23);
            this.dtpTarih.TabIndex = 7;
            // 
            // chkSadeceAnormal
            // 
            this.chkSadeceAnormal.AutoSize = true;
            this.chkSadeceAnormal.Location = new System.Drawing.Point(312, 64);
            this.chkSadeceAnormal.Name = "chkSadeceAnormal";
            this.chkSadeceAnormal.Size = new System.Drawing.Size(185, 21);
            this.chkSadeceAnormal.TabIndex = 8;
            this.chkSadeceAnormal.Text = "Sadece Anormal Sonuçlar";
            this.chkSadeceAnormal.UseVisualStyleBackColor = true;
            // 
            // btnFiltrele
            // 
            this.btnFiltrele.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.btnFiltrele.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFiltrele.ForeColor = System.Drawing.Color.White;
            this.btnFiltrele.Location = new System.Drawing.Point(605, 60);
            this.btnFiltrele.Name = "btnFiltrele";
            this.btnFiltrele.Size = new System.Drawing.Size(115, 28);
            this.btnFiltrele.TabIndex = 9;
            this.btnFiltrele.Text = "Filtrele / Ara";
            this.btnFiltrele.UseVisualStyleBackColor = false;
            this.btnFiltrele.Click += new System.EventHandler(this.btnFiltrele_Click);
            // 
            // btnFiltreTemizle
            // 
            this.btnFiltreTemizle.Location = new System.Drawing.Point(730, 60);
            this.btnFiltreTemizle.Name = "btnFiltreTemizle";
            this.btnFiltreTemizle.Size = new System.Drawing.Size(105, 28);
            this.btnFiltreTemizle.TabIndex = 10;
            this.btnFiltreTemizle.Text = "Temizle";
            this.btnFiltreTemizle.UseVisualStyleBackColor = true;
            this.btnFiltreTemizle.Click += new System.EventHandler(this.btnFiltreTemizle_Click);
            // 
            // dgvSonuclar
            // 
            this.dgvSonuclar.AllowUserToAddRows = false;
            this.dgvSonuclar.AllowUserToDeleteRows = false;
            this.dgvSonuclar.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSonuclar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSonuclar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSonuclar.Location = new System.Drawing.Point(12, 118);
            this.dgvSonuclar.Name = "dgvSonuclar";
            this.dgvSonuclar.ReadOnly = true;
            this.dgvSonuclar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSonuclar.Size = new System.Drawing.Size(988, 378);
            this.dgvSonuclar.TabIndex = 1;
            this.dgvSonuclar.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvSonuclar_CellFormatting);
            // 
            // grpAksiyon
            // 
            this.grpAksiyon.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpAksiyon.Controls.Add(this.btnLogGoruntule);
            this.grpAksiyon.Controls.Add(this.btnOnayla);
            this.grpAksiyon.Controls.Add(this.txtDoktorNotu);
            this.grpAksiyon.Controls.Add(this.lblDoktorNotu);
            this.grpAksiyon.Controls.Add(this.btnAiYorum);
            this.grpAksiyon.Controls.Add(this.btnPdfRapor);
            this.grpAksiyon.Controls.Add(this.btnFarkHesapla);
            this.grpAksiyon.Location = new System.Drawing.Point(12, 504);
            this.grpAksiyon.Name = "grpAksiyon";
            this.grpAksiyon.Size = new System.Drawing.Size(988, 76);
            this.grpAksiyon.TabIndex = 2;
            this.grpAksiyon.TabStop = false;
            this.grpAksiyon.Text = "Operatör Karşılaştırma (-) ve Doktor Onayı (IDisposable Loglama)";
            // 
            // btnFarkHesapla
            // 
            this.btnFarkHesapla.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(81)))), ((int)(((byte)(0)))));
            this.btnFarkHesapla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFarkHesapla.ForeColor = System.Drawing.Color.White;
            this.btnFarkHesapla.Location = new System.Drawing.Point(12, 28);
            this.btnFarkHesapla.Name = "btnFarkHesapla";
            this.btnFarkHesapla.Size = new System.Drawing.Size(155, 34);
            this.btnFarkHesapla.TabIndex = 0;
            this.btnFarkHesapla.Text = "2 Satır Seç & Fark (-)";
            this.btnFarkHesapla.UseVisualStyleBackColor = false;
            this.btnFarkHesapla.Click += new System.EventHandler(this.btnFarkHesapla_Click);
            // 
            // btnPdfRapor
            // 
            this.btnPdfRapor.Location = new System.Drawing.Point(173, 28);
            this.btnPdfRapor.Name = "btnPdfRapor";
            this.btnPdfRapor.Size = new System.Drawing.Size(102, 34);
            this.btnPdfRapor.TabIndex = 5;
            this.btnPdfRapor.Text = "PDF Rapor";
            this.btnPdfRapor.UseVisualStyleBackColor = true;
            this.btnPdfRapor.Click += new System.EventHandler(this.btnPdfRapor_Click);
            // 
            // btnAiYorum
            // 
            this.btnAiYorum.Location = new System.Drawing.Point(281, 28);
            this.btnAiYorum.Name = "btnAiYorum";
            this.btnAiYorum.Size = new System.Drawing.Size(136, 34);
            this.btnAiYorum.TabIndex = 6;
            this.btnAiYorum.Text = "AI Yorum & Not";
            this.btnAiYorum.UseVisualStyleBackColor = true;
            this.btnAiYorum.Click += new System.EventHandler(this.btnAiYorum_Click);
            // 
            // lblDoktorNotu
            // 
            this.lblDoktorNotu.AutoSize = true;
            this.lblDoktorNotu.Location = new System.Drawing.Point(425, 36);
            this.lblDoktorNotu.Name = "lblDoktorNotu";
            this.lblDoktorNotu.Size = new System.Drawing.Size(80, 17);
            this.lblDoktorNotu.TabIndex = 1;
            this.lblDoktorNotu.Text = "Doktor Notu:";
            // 
            // txtDoktorNotu
            // 
            this.txtDoktorNotu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDoktorNotu.Location = new System.Drawing.Point(508, 33);
            this.txtDoktorNotu.Name = "txtDoktorNotu";
            this.txtDoktorNotu.Size = new System.Drawing.Size(140, 23);
            this.txtDoktorNotu.TabIndex = 2;
            // 
            // btnOnayla
            // 
            this.btnOnayla.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOnayla.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnOnayla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOnayla.ForeColor = System.Drawing.Color.White;
            this.btnOnayla.Location = new System.Drawing.Point(660, 28);
            this.btnOnayla.Name = "btnOnayla";
            this.btnOnayla.Size = new System.Drawing.Size(175, 34);
            this.btnOnayla.TabIndex = 3;
            this.btnOnayla.Text = "Tahlili Onayla (Log Yaz)";
            this.btnOnayla.UseVisualStyleBackColor = false;
            this.btnOnayla.Click += new System.EventHandler(this.btnOnayla_Click);
            // 
            // btnLogGoruntule
            // 
            this.btnLogGoruntule.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLogGoruntule.Location = new System.Drawing.Point(845, 28);
            this.btnLogGoruntule.Name = "btnLogGoruntule";
            this.btnLogGoruntule.Size = new System.Drawing.Size(130, 34);
            this.btnLogGoruntule.TabIndex = 4;
            this.btnLogGoruntule.Text = "Onay Logunu Gör";
            this.btnLogGoruntule.UseVisualStyleBackColor = true;
            this.btnLogGoruntule.Click += new System.EventHandler(this.btnLogGoruntule_Click);
            // 
            // tabHastaRaporu
            // 
            this.tabHastaRaporu.Controls.Add(this.splitHasta);
            this.tabHastaRaporu.Controls.Add(this.pnlHastaSecim);
            this.tabHastaRaporu.Location = new System.Drawing.Point(4, 24);
            this.tabHastaRaporu.Name = "tabHastaRaporu";
            this.tabHastaRaporu.Padding = new System.Windows.Forms.Padding(10);
            this.tabHastaRaporu.Size = new System.Drawing.Size(1012, 592);
            this.tabHastaRaporu.TabIndex = 1;
            this.tabHastaRaporu.Text = "Hasta Bazlı Rapor & Geçmiş Karşılaştırması";
            this.tabHastaRaporu.UseVisualStyleBackColor = true;
            // 
            // pnlHastaSecim
            // 
            this.pnlHastaSecim.Controls.Add(this.lblHastaOzeti);
            this.pnlHastaSecim.Controls.Add(this.btnHastaRaporGetir);
            this.pnlHastaSecim.Controls.Add(this.cmbRaporHasta);
            this.pnlHastaSecim.Controls.Add(this.lblRaporHasta);
            this.pnlHastaSecim.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHastaSecim.Location = new System.Drawing.Point(10, 10);
            this.pnlHastaSecim.Name = "pnlHastaSecim";
            this.pnlHastaSecim.Size = new System.Drawing.Size(992, 56);
            this.pnlHastaSecim.TabIndex = 0;
            // 
            // lblRaporHasta
            // 
            this.lblRaporHasta.AutoSize = true;
            this.lblRaporHasta.Location = new System.Drawing.Point(6, 18);
            this.lblRaporHasta.Name = "lblRaporHasta";
            this.lblRaporHasta.Size = new System.Drawing.Size(72, 17);
            this.lblRaporHasta.TabIndex = 0;
            this.lblRaporHasta.Text = "Hasta Seç:";
            // 
            // cmbRaporHasta
            // 
            this.cmbRaporHasta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRaporHasta.FormattingEnabled = true;
            this.cmbRaporHasta.Location = new System.Drawing.Point(86, 15);
            this.cmbRaporHasta.Name = "cmbRaporHasta";
            this.cmbRaporHasta.Size = new System.Drawing.Size(260, 24);
            this.cmbRaporHasta.TabIndex = 1;
            // 
            // btnHastaRaporGetir
            // 
            this.btnHastaRaporGetir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.btnHastaRaporGetir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHastaRaporGetir.ForeColor = System.Drawing.Color.White;
            this.btnHastaRaporGetir.Location = new System.Drawing.Point(360, 13);
            this.btnHastaRaporGetir.Name = "btnHastaRaporGetir";
            this.btnHastaRaporGetir.Size = new System.Drawing.Size(170, 28);
            this.btnHastaRaporGetir.TabIndex = 2;
            this.btnHastaRaporGetir.Text = "Raporu & Değişimi Getir";
            this.btnHastaRaporGetir.UseVisualStyleBackColor = false;
            this.btnHastaRaporGetir.Click += new System.EventHandler(this.btnHastaRaporGetir_Click);
            // 
            // lblHastaOzeti
            // 
            this.lblHastaOzeti.AutoSize = true;
            this.lblHastaOzeti.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblHastaOzeti.Location = new System.Drawing.Point(550, 18);
            this.lblHastaOzeti.Name = "lblHastaOzeti";
            this.lblHastaOzeti.Size = new System.Drawing.Size(120, 17);
            this.lblHastaOzeti.TabIndex = 3;
            this.lblHastaOzeti.Text = "Özet: Bekleniyor...";
            // 
            // splitHasta
            // 
            this.splitHasta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitHasta.Location = new System.Drawing.Point(10, 66);
            this.splitHasta.Name = "splitHasta";
            this.splitHasta.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitHasta.Panel1
            // 
            this.splitHasta.Panel1.Controls.Add(this.grpHastaGecmisi);
            // 
            // splitHasta.Panel2
            // 
            this.splitHasta.Panel2.Controls.Add(this.grpHastaDegisim);
            this.splitHasta.Size = new System.Drawing.Size(992, 516);
            this.splitHasta.SplitterDistance = 270;
            this.splitHasta.TabIndex = 1;
            // 
            // grpHastaGecmisi
            // 
            this.grpHastaGecmisi.Controls.Add(this.dgvHastaGecmisi);
            this.grpHastaGecmisi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpHastaGecmisi.Location = new System.Drawing.Point(0, 0);
            this.grpHastaGecmisi.Name = "grpHastaGecmisi";
            this.grpHastaGecmisi.Size = new System.Drawing.Size(992, 270);
            this.grpHastaGecmisi.TabIndex = 0;
            this.grpHastaGecmisi.TabStop = false;
            this.grpHastaGecmisi.Text = "Hastanın Tüm Tahlil Sonuçları";
            // 
            // dgvHastaGecmisi
            // 
            this.dgvHastaGecmisi.AllowUserToAddRows = false;
            this.dgvHastaGecmisi.AllowUserToDeleteRows = false;
            this.dgvHastaGecmisi.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHastaGecmisi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHastaGecmisi.Location = new System.Drawing.Point(3, 18);
            this.dgvHastaGecmisi.Name = "dgvHastaGecmisi";
            this.dgvHastaGecmisi.ReadOnly = true;
            this.dgvHastaGecmisi.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHastaGecmisi.Size = new System.Drawing.Size(986, 249);
            this.dgvHastaGecmisi.TabIndex = 0;
            this.dgvHastaGecmisi.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvHastaGecmisi_CellFormatting);
            // 
            // grpHastaDegisim
            // 
            this.grpHastaDegisim.Controls.Add(this.dgvHastaDegisim);
            this.grpHastaDegisim.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpHastaDegisim.Location = new System.Drawing.Point(0, 0);
            this.grpHastaDegisim.Name = "grpHastaDegisim";
            this.grpHastaDegisim.Size = new System.Drawing.Size(992, 242);
            this.grpHastaDegisim.TabIndex = 0;
            this.grpHastaDegisim.TabStop = false;
            this.grpHastaDegisim.Text = "Otomatik Geçmiş Karşılaştırma (Son Ölçüm - Önceki Ölçüm | Olcum Operatörü)";
            // 
            // dgvHastaDegisim
            // 
            this.dgvHastaDegisim.AllowUserToAddRows = false;
            this.dgvHastaDegisim.AllowUserToDeleteRows = false;
            this.dgvHastaDegisim.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHastaDegisim.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHastaDegisim.Location = new System.Drawing.Point(3, 18);
            this.dgvHastaDegisim.Name = "dgvHastaDegisim";
            this.dgvHastaDegisim.ReadOnly = true;
            this.dgvHastaDegisim.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHastaDegisim.Size = new System.Drawing.Size(986, 221);
            this.dgvHastaDegisim.TabIndex = 0;
            // 
            // tabGunlukVeAnormal
            // 
            this.tabGunlukVeAnormal.Controls.Add(this.splitOzet);
            this.tabGunlukVeAnormal.Location = new System.Drawing.Point(4, 24);
            this.tabGunlukVeAnormal.Name = "tabGunlukVeAnormal";
            this.tabGunlukVeAnormal.Padding = new System.Windows.Forms.Padding(10);
            this.tabGunlukVeAnormal.Size = new System.Drawing.Size(1012, 592);
            this.tabGunlukVeAnormal.TabIndex = 2;
            this.tabGunlukVeAnormal.Text = "Günlük Tahlil Sayısı ve Anormal Liste";
            this.tabGunlukVeAnormal.UseVisualStyleBackColor = true;
            // 
            // splitOzet
            // 
            this.splitOzet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitOzet.Location = new System.Drawing.Point(10, 10);
            this.splitOzet.Name = "splitOzet";
            this.splitOzet.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitOzet.Panel1
            // 
            this.splitOzet.Panel1.Controls.Add(this.grpGunluk);
            // 
            // splitOzet.Panel2
            // 
            this.splitOzet.Panel2.Controls.Add(this.grpAnormal);
            this.splitOzet.Size = new System.Drawing.Size(992, 572);
            this.splitOzet.SplitterDistance = 240;
            this.splitOzet.TabIndex = 0;
            // 
            // grpGunluk
            // 
            this.grpGunluk.Controls.Add(this.dgvGunlukRapor);
            this.grpGunluk.Controls.Add(this.btnOzetYenile);
            this.grpGunluk.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpGunluk.Location = new System.Drawing.Point(0, 0);
            this.grpGunluk.Name = "grpGunluk";
            this.grpGunluk.Size = new System.Drawing.Size(992, 240);
            this.grpGunluk.TabIndex = 0;
            this.grpGunluk.TabStop = false;
            this.grpGunluk.Text = "Günlük Tahlil Sayısı Raporu";
            // 
            // btnOzetYenile
            // 
            this.btnOzetYenile.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnOzetYenile.Location = new System.Drawing.Point(3, 18);
            this.btnOzetYenile.Name = "btnOzetYenile";
            this.btnOzetYenile.Size = new System.Drawing.Size(986, 28);
            this.btnOzetYenile.TabIndex = 0;
            this.btnOzetYenile.Text = "Günlük Raporu ve Anormal Sonuçları Yenile";
            this.btnOzetYenile.UseVisualStyleBackColor = true;
            this.btnOzetYenile.Click += new System.EventHandler(this.btnOzetYenile_Click);
            // 
            // dgvGunlukRapor
            // 
            this.dgvGunlukRapor.AllowUserToAddRows = false;
            this.dgvGunlukRapor.AllowUserToDeleteRows = false;
            this.dgvGunlukRapor.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGunlukRapor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvGunlukRapor.Location = new System.Drawing.Point(3, 46);
            this.dgvGunlukRapor.Name = "dgvGunlukRapor";
            this.dgvGunlukRapor.ReadOnly = true;
            this.dgvGunlukRapor.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGunlukRapor.Size = new System.Drawing.Size(986, 191);
            this.dgvGunlukRapor.TabIndex = 1;
            // 
            // grpAnormal
            // 
            this.grpAnormal.Controls.Add(this.dgvAnormalListe);
            this.grpAnormal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpAnormal.Location = new System.Drawing.Point(0, 0);
            this.grpAnormal.Name = "grpAnormal";
            this.grpAnormal.Size = new System.Drawing.Size(992, 328);
            this.grpAnormal.TabIndex = 0;
            this.grpAnormal.TabStop = false;
            this.grpAnormal.Text = "Tüm Anormal Sonuçlar Listesi (Düşük / Yüksek / Kritik)";
            // 
            // dgvAnormalListe
            // 
            this.dgvAnormalListe.AllowUserToAddRows = false;
            this.dgvAnormalListe.AllowUserToDeleteRows = false;
            this.dgvAnormalListe.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAnormalListe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAnormalListe.Location = new System.Drawing.Point(3, 18);
            this.dgvAnormalListe.Name = "dgvAnormalListe";
            this.dgvAnormalListe.ReadOnly = true;
            this.dgvAnormalListe.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAnormalListe.Size = new System.Drawing.Size(986, 307);
            this.dgvAnormalListe.TabIndex = 0;
            this.dgvAnormalListe.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvAnormalListe_CellFormatting);
            // 
            // FrmRaporVeKarsilastirma
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1020, 620);
            this.Controls.Add(this.tabRaporlar);
            this.MinimumSize = new System.Drawing.Size(900, 560);
            this.Name = "FrmRaporVeKarsilastirma";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Raporlama, Karşılaştırma ve Doktor Onayı";
            this.Load += new System.EventHandler(this.FrmRaporVeKarsilastirma_Load);
            this.tabRaporlar.ResumeLayout(false);
            this.tabFiltreVeOnay.ResumeLayout(false);
            this.grpAksiyon.ResumeLayout(false);
            this.grpAksiyon.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSonuclar)).EndInit();
            this.grpFiltre.ResumeLayout(false);
            this.grpFiltre.PerformLayout();
            this.tabHastaRaporu.ResumeLayout(false);
            this.splitHasta.Panel1.ResumeLayout(false);
            this.splitHasta.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitHasta)).EndInit();
            this.splitHasta.ResumeLayout(false);
            this.grpHastaGecmisi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHastaGecmisi)).EndInit();
            this.grpHastaDegisim.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHastaDegisim)).EndInit();
            this.pnlHastaSecim.ResumeLayout(false);
            this.pnlHastaSecim.PerformLayout();
            this.tabGunlukVeAnormal.ResumeLayout(false);
            this.splitOzet.Panel1.ResumeLayout(false);
            this.splitOzet.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitOzet)).EndInit();
            this.splitOzet.ResumeLayout(false);
            this.grpGunluk.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvGunlukRapor)).EndInit();
            this.grpAnormal.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAnormalListe)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion
    }
}