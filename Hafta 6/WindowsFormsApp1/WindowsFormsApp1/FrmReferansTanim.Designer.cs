namespace WindowsFormsApp1
{
    partial class FrmReferansTanim
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabReferanslar;
        private System.Windows.Forms.TabPage tabTahlilTurleri;

        // Referanslar sekmesi
        private System.Windows.Forms.GroupBox grpReferans;
        private System.Windows.Forms.Label lblTahlilTuru;
        private System.Windows.Forms.ComboBox cmbTahlilTuru;
        private System.Windows.Forms.Label lblRefCinsiyet;
        private System.Windows.Forms.ComboBox cmbRefCinsiyet;
        private System.Windows.Forms.Label lblAltSinir;
        private System.Windows.Forms.TextBox txtAltSinir;
        private System.Windows.Forms.Label lblUstSinir;
        private System.Windows.Forms.TextBox txtUstSinir;
        private System.Windows.Forms.Label lblRefBirim;
        private System.Windows.Forms.Button btnRefEkle;
        private System.Windows.Forms.Button btnRefGuncelle;
        private System.Windows.Forms.Button btnRefSil;
        private System.Windows.Forms.Button btnRefTemizle;
        private System.Windows.Forms.Label lblRefAra;
        private System.Windows.Forms.TextBox txtRefAra;
        private System.Windows.Forms.DataGridView dgvReferanslar;

        // Tahlil Turleri sekmesi
        private System.Windows.Forms.GroupBox grpTahlilTuru;
        private System.Windows.Forms.Label lblTurAdi;
        private System.Windows.Forms.TextBox txtTurAdi;
        private System.Windows.Forms.Label lblTurKategori;
        private System.Windows.Forms.ComboBox cmbTurKategori;
        private System.Windows.Forms.Label lblTurBirim;
        private System.Windows.Forms.TextBox txtTurBirim;
        private System.Windows.Forms.Label lblAltParametre;
        private System.Windows.Forms.TextBox txtAltParametre;
        private System.Windows.Forms.Button btnTurEkle;
        private System.Windows.Forms.Button btnTurGuncelle;
        private System.Windows.Forms.Button btnTurSil;
        private System.Windows.Forms.Button btnTurTemizle;
        private System.Windows.Forms.Label lblTurAra;
        private System.Windows.Forms.TextBox txtTurAra;
        private System.Windows.Forms.ComboBox cmbTurFiltreKat;
        private System.Windows.Forms.DataGridView dgvTahlilTurleri;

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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabReferanslar = new System.Windows.Forms.TabPage();
            this.dgvReferanslar = new System.Windows.Forms.DataGridView();
            this.txtRefAra = new System.Windows.Forms.TextBox();
            this.lblRefAra = new System.Windows.Forms.Label();
            this.grpReferans = new System.Windows.Forms.GroupBox();
            this.btnRefTemizle = new System.Windows.Forms.Button();
            this.btnRefSil = new System.Windows.Forms.Button();
            this.btnRefGuncelle = new System.Windows.Forms.Button();
            this.btnRefEkle = new System.Windows.Forms.Button();
            this.lblRefBirim = new System.Windows.Forms.Label();
            this.txtUstSinir = new System.Windows.Forms.TextBox();
            this.lblUstSinir = new System.Windows.Forms.Label();
            this.txtAltSinir = new System.Windows.Forms.TextBox();
            this.lblAltSinir = new System.Windows.Forms.Label();
            this.cmbRefCinsiyet = new System.Windows.Forms.ComboBox();
            this.lblRefCinsiyet = new System.Windows.Forms.Label();
            this.cmbTahlilTuru = new System.Windows.Forms.ComboBox();
            this.lblTahlilTuru = new System.Windows.Forms.Label();
            this.tabTahlilTurleri = new System.Windows.Forms.TabPage();
            this.dgvTahlilTurleri = new System.Windows.Forms.DataGridView();
            this.cmbTurFiltreKat = new System.Windows.Forms.ComboBox();
            this.txtTurAra = new System.Windows.Forms.TextBox();
            this.lblTurAra = new System.Windows.Forms.Label();
            this.grpTahlilTuru = new System.Windows.Forms.GroupBox();
            this.btnTurTemizle = new System.Windows.Forms.Button();
            this.btnTurSil = new System.Windows.Forms.Button();
            this.btnTurGuncelle = new System.Windows.Forms.Button();
            this.btnTurEkle = new System.Windows.Forms.Button();
            this.txtAltParametre = new System.Windows.Forms.TextBox();
            this.lblAltParametre = new System.Windows.Forms.Label();
            this.txtTurBirim = new System.Windows.Forms.TextBox();
            this.lblTurBirim = new System.Windows.Forms.Label();
            this.cmbTurKategori = new System.Windows.Forms.ComboBox();
            this.lblTurKategori = new System.Windows.Forms.Label();
            this.txtTurAdi = new System.Windows.Forms.TextBox();
            this.lblTurAdi = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabReferanslar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReferanslar)).BeginInit();
            this.grpReferans.SuspendLayout();
            this.tabTahlilTurleri.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTahlilTurleri)).BeginInit();
            this.grpTahlilTuru.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabReferanslar);
            this.tabControl1.Controls.Add(this.tabTahlilTurleri);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(920, 560);
            this.tabControl1.TabIndex = 0;
            // 
            // tabReferanslar
            // 
            this.tabReferanslar.Controls.Add(this.dgvReferanslar);
            this.tabReferanslar.Controls.Add(this.txtRefAra);
            this.tabReferanslar.Controls.Add(this.lblRefAra);
            this.tabReferanslar.Controls.Add(this.grpReferans);
            this.tabReferanslar.Location = new System.Drawing.Point(4, 24);
            this.tabReferanslar.Name = "tabReferanslar";
            this.tabReferanslar.Padding = new System.Windows.Forms.Padding(10);
            this.tabReferanslar.Size = new System.Drawing.Size(912, 532);
            this.tabReferanslar.TabIndex = 0;
            this.tabReferanslar.Text = "Referans Aralıkları";
            this.tabReferanslar.UseVisualStyleBackColor = true;
            // 
            // grpReferans
            // 
            this.grpReferans.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpReferans.Controls.Add(this.btnRefTemizle);
            this.grpReferans.Controls.Add(this.btnRefSil);
            this.grpReferans.Controls.Add(this.btnRefGuncelle);
            this.grpReferans.Controls.Add(this.btnRefEkle);
            this.grpReferans.Controls.Add(this.lblRefBirim);
            this.grpReferans.Controls.Add(this.txtUstSinir);
            this.grpReferans.Controls.Add(this.lblUstSinir);
            this.grpReferans.Controls.Add(this.txtAltSinir);
            this.grpReferans.Controls.Add(this.lblAltSinir);
            this.grpReferans.Controls.Add(this.cmbRefCinsiyet);
            this.grpReferans.Controls.Add(this.lblRefCinsiyet);
            this.grpReferans.Controls.Add(this.cmbTahlilTuru);
            this.grpReferans.Controls.Add(this.lblTahlilTuru);
            this.grpReferans.Location = new System.Drawing.Point(12, 10);
            this.grpReferans.Name = "grpReferans";
            this.grpReferans.Size = new System.Drawing.Size(886, 145);
            this.grpReferans.TabIndex = 0;
            this.grpReferans.TabStop = false;
            this.grpReferans.Text = "Referans Aralığı Tanımlama";
            // 
            // lblTahlilTuru
            // 
            this.lblTahlilTuru.AutoSize = true;
            this.lblTahlilTuru.Location = new System.Drawing.Point(16, 30);
            this.lblTahlilTuru.Name = "lblTahlilTuru";
            this.lblTahlilTuru.Size = new System.Drawing.Size(76, 17);
            this.lblTahlilTuru.TabIndex = 0;
            this.lblTahlilTuru.Text = "Tahlil Türü:";
            // 
            // cmbTahlilTuru
            // 
            this.cmbTahlilTuru.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTahlilTuru.FormattingEnabled = true;
            this.cmbTahlilTuru.Location = new System.Drawing.Point(100, 27);
            this.cmbTahlilTuru.Name = "cmbTahlilTuru";
            this.cmbTahlilTuru.Size = new System.Drawing.Size(260, 24);
            this.cmbTahlilTuru.TabIndex = 1;
            this.cmbTahlilTuru.SelectedIndexChanged += new System.EventHandler(this.cmbTahlilTuru_SelectedIndexChanged);
            // 
            // lblRefCinsiyet
            // 
            this.lblRefCinsiyet.AutoSize = true;
            this.lblRefCinsiyet.Location = new System.Drawing.Point(385, 30);
            this.lblRefCinsiyet.Name = "lblRefCinsiyet";
            this.lblRefCinsiyet.Size = new System.Drawing.Size(58, 17);
            this.lblRefCinsiyet.TabIndex = 2;
            this.lblRefCinsiyet.Text = "Cinsiyet:";
            // 
            // cmbRefCinsiyet
            // 
            this.cmbRefCinsiyet.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRefCinsiyet.FormattingEnabled = true;
            this.cmbRefCinsiyet.Items.AddRange(new object[] { "Genel", "Erkek", "Kadın" });
            this.cmbRefCinsiyet.Location = new System.Drawing.Point(455, 27);
            this.cmbRefCinsiyet.Name = "cmbRefCinsiyet";
            this.cmbRefCinsiyet.Size = new System.Drawing.Size(140, 24);
            this.cmbRefCinsiyet.TabIndex = 3;
            // 
            // lblRefBirim
            // 
            this.lblRefBirim.AutoSize = true;
            this.lblRefBirim.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRefBirim.Location = new System.Drawing.Point(615, 30);
            this.lblRefBirim.Name = "lblRefBirim";
            this.lblRefBirim.Size = new System.Drawing.Size(55, 17);
            this.lblRefBirim.TabIndex = 4;
            this.lblRefBirim.Text = "Birim: -";
            // 
            // lblAltSinir
            // 
            this.lblAltSinir.AutoSize = true;
            this.lblAltSinir.Location = new System.Drawing.Point(16, 68);
            this.lblAltSinir.Name = "lblAltSinir";
            this.lblAltSinir.Size = new System.Drawing.Size(60, 17);
            this.lblAltSinir.TabIndex = 5;
            this.lblAltSinir.Text = "Alt Sınır:";
            // 
            // txtAltSinir
            // 
            this.txtAltSinir.Location = new System.Drawing.Point(100, 65);
            this.txtAltSinir.Name = "txtAltSinir";
            this.txtAltSinir.Size = new System.Drawing.Size(130, 23);
            this.txtAltSinir.TabIndex = 6;
            // 
            // lblUstSinir
            // 
            this.lblUstSinir.AutoSize = true;
            this.lblUstSinir.Location = new System.Drawing.Point(255, 68);
            this.lblUstSinir.Name = "lblUstSinir";
            this.lblUstSinir.Size = new System.Drawing.Size(64, 17);
            this.lblUstSinir.TabIndex = 7;
            this.lblUstSinir.Text = "Üst Sınır:";
            // 
            // txtUstSinir
            // 
            this.txtUstSinir.Location = new System.Drawing.Point(330, 65);
            this.txtUstSinir.Name = "txtUstSinir";
            this.txtUstSinir.Size = new System.Drawing.Size(130, 23);
            this.txtUstSinir.TabIndex = 8;
            // 
            // btnRefEkle
            // 
            this.btnRefEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.btnRefEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefEkle.ForeColor = System.Drawing.Color.White;
            this.btnRefEkle.Location = new System.Drawing.Point(100, 102);
            this.btnRefEkle.Name = "btnRefEkle";
            this.btnRefEkle.Size = new System.Drawing.Size(120, 30);
            this.btnRefEkle.TabIndex = 9;
            this.btnRefEkle.Text = "Referans Ekle";
            this.btnRefEkle.UseVisualStyleBackColor = false;
            this.btnRefEkle.Click += new System.EventHandler(this.btnRefEkle_Click);
            // 
            // btnRefGuncelle
            // 
            this.btnRefGuncelle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnRefGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnRefGuncelle.Location = new System.Drawing.Point(230, 102);
            this.btnRefGuncelle.Name = "btnRefGuncelle";
            this.btnRefGuncelle.Size = new System.Drawing.Size(110, 30);
            this.btnRefGuncelle.TabIndex = 10;
            this.btnRefGuncelle.Text = "Güncelle";
            this.btnRefGuncelle.UseVisualStyleBackColor = false;
            this.btnRefGuncelle.Click += new System.EventHandler(this.btnRefGuncelle_Click);
            // 
            // btnRefSil
            // 
            this.btnRefSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.btnRefSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefSil.ForeColor = System.Drawing.Color.White;
            this.btnRefSil.Location = new System.Drawing.Point(350, 102);
            this.btnRefSil.Name = "btnRefSil";
            this.btnRefSil.Size = new System.Drawing.Size(100, 30);
            this.btnRefSil.TabIndex = 11;
            this.btnRefSil.Text = "Sil";
            this.btnRefSil.UseVisualStyleBackColor = false;
            this.btnRefSil.Click += new System.EventHandler(this.btnRefSil_Click);
            // 
            // btnRefTemizle
            // 
            this.btnRefTemizle.Location = new System.Drawing.Point(460, 102);
            this.btnRefTemizle.Name = "btnRefTemizle";
            this.btnRefTemizle.Size = new System.Drawing.Size(100, 30);
            this.btnRefTemizle.TabIndex = 12;
            this.btnRefTemizle.Text = "Temizle";
            this.btnRefTemizle.UseVisualStyleBackColor = true;
            this.btnRefTemizle.Click += new System.EventHandler(this.btnRefTemizle_Click);
            // 
            // lblRefAra
            // 
            this.lblRefAra.AutoSize = true;
            this.lblRefAra.Location = new System.Drawing.Point(12, 168);
            this.lblRefAra.Name = "lblRefAra";
            this.lblRefAra.Size = new System.Drawing.Size(120, 17);
            this.lblRefAra.TabIndex = 1;
            this.lblRefAra.Text = "Tahlil Adına Göre Ara:";
            // 
            // txtRefAra
            // 
            this.txtRefAra.Location = new System.Drawing.Point(145, 165);
            this.txtRefAra.Name = "txtRefAra";
            this.txtRefAra.Size = new System.Drawing.Size(260, 23);
            this.txtRefAra.TabIndex = 2;
            this.txtRefAra.TextChanged += new System.EventHandler(this.txtRefAra_TextChanged);
            // 
            // dgvReferanslar
            // 
            this.dgvReferanslar.AllowUserToAddRows = false;
            this.dgvReferanslar.AllowUserToDeleteRows = false;
            this.dgvReferanslar.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvReferanslar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReferanslar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReferanslar.Location = new System.Drawing.Point(12, 198);
            this.dgvReferanslar.MultiSelect = false;
            this.dgvReferanslar.Name = "dgvReferanslar";
            this.dgvReferanslar.ReadOnly = true;
            this.dgvReferanslar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReferanslar.Size = new System.Drawing.Size(886, 320);
            this.dgvReferanslar.TabIndex = 3;
            this.dgvReferanslar.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvReferanslar_CellClick);
            // 
            // tabTahlilTurleri
            // 
            this.tabTahlilTurleri.Controls.Add(this.dgvTahlilTurleri);
            this.tabTahlilTurleri.Controls.Add(this.cmbTurFiltreKat);
            this.tabTahlilTurleri.Controls.Add(this.txtTurAra);
            this.tabTahlilTurleri.Controls.Add(this.lblTurAra);
            this.tabTahlilTurleri.Controls.Add(this.grpTahlilTuru);
            this.tabTahlilTurleri.Location = new System.Drawing.Point(4, 24);
            this.tabTahlilTurleri.Name = "tabTahlilTurleri";
            this.tabTahlilTurleri.Padding = new System.Windows.Forms.Padding(10);
            this.tabTahlilTurleri.Size = new System.Drawing.Size(912, 532);
            this.tabTahlilTurleri.TabIndex = 1;
            this.tabTahlilTurleri.Text = "Tahlil Türleri (Tanım & Listeleme)";
            this.tabTahlilTurleri.UseVisualStyleBackColor = true;
            // 
            // grpTahlilTuru
            // 
            this.grpTahlilTuru.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpTahlilTuru.Controls.Add(this.btnTurTemizle);
            this.grpTahlilTuru.Controls.Add(this.btnTurSil);
            this.grpTahlilTuru.Controls.Add(this.btnTurGuncelle);
            this.grpTahlilTuru.Controls.Add(this.btnTurEkle);
            this.grpTahlilTuru.Controls.Add(this.txtAltParametre);
            this.grpTahlilTuru.Controls.Add(this.lblAltParametre);
            this.grpTahlilTuru.Controls.Add(this.txtTurBirim);
            this.grpTahlilTuru.Controls.Add(this.lblTurBirim);
            this.grpTahlilTuru.Controls.Add(this.cmbTurKategori);
            this.grpTahlilTuru.Controls.Add(this.lblTurKategori);
            this.grpTahlilTuru.Controls.Add(this.txtTurAdi);
            this.grpTahlilTuru.Controls.Add(this.lblTurAdi);
            this.grpTahlilTuru.Location = new System.Drawing.Point(12, 10);
            this.grpTahlilTuru.Name = "grpTahlilTuru";
            this.grpTahlilTuru.Size = new System.Drawing.Size(886, 145);
            this.grpTahlilTuru.TabIndex = 0;
            this.grpTahlilTuru.TabStop = false;
            this.grpTahlilTuru.Text = "Tahlil Türü Ekle / Güncelle / Sil";
            // 
            // lblTurAdi
            // 
            this.lblTurAdi.AutoSize = true;
            this.lblTurAdi.Location = new System.Drawing.Point(16, 30);
            this.lblTurAdi.Name = "lblTurAdi";
            this.lblTurAdi.Size = new System.Drawing.Size(70, 17);
            this.lblTurAdi.TabIndex = 0;
            this.lblTurAdi.Text = "Tahlil Adı:";
            // 
            // txtTurAdi
            // 
            this.txtTurAdi.Location = new System.Drawing.Point(105, 27);
            this.txtTurAdi.Name = "txtTurAdi";
            this.txtTurAdi.Size = new System.Drawing.Size(230, 23);
            this.txtTurAdi.TabIndex = 1;
            // 
            // lblTurKategori
            // 
            this.lblTurKategori.AutoSize = true;
            this.lblTurKategori.Location = new System.Drawing.Point(360, 30);
            this.lblTurKategori.Name = "lblTurKategori";
            this.lblTurKategori.Size = new System.Drawing.Size(60, 17);
            this.lblTurKategori.TabIndex = 2;
            this.lblTurKategori.Text = "Kategori:";
            // 
            // cmbTurKategori
            // 
            this.cmbTurKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTurKategori.FormattingEnabled = true;
            this.cmbTurKategori.Items.AddRange(new object[] { "Kan", "Idrar", "Hormon" });
            this.cmbTurKategori.Location = new System.Drawing.Point(435, 27);
            this.cmbTurKategori.Name = "cmbTurKategori";
            this.cmbTurKategori.Size = new System.Drawing.Size(150, 24);
            this.cmbTurKategori.TabIndex = 3;
            // 
            // lblTurBirim
            // 
            this.lblTurBirim.AutoSize = true;
            this.lblTurBirim.Location = new System.Drawing.Point(16, 68);
            this.lblTurBirim.Name = "lblTurBirim";
            this.lblTurBirim.Size = new System.Drawing.Size(42, 17);
            this.lblTurBirim.TabIndex = 4;
            this.lblTurBirim.Text = "Birim:";
            // 
            // txtTurBirim
            // 
            this.txtTurBirim.Location = new System.Drawing.Point(105, 65);
            this.txtTurBirim.Name = "txtTurBirim";
            this.txtTurBirim.Size = new System.Drawing.Size(140, 23);
            this.txtTurBirim.TabIndex = 5;
            // 
            // lblAltParametre
            // 
            this.lblAltParametre.AutoSize = true;
            this.lblAltParametre.Location = new System.Drawing.Point(270, 68);
            this.lblAltParametre.Name = "lblAltParametre";
            this.lblAltParametre.Size = new System.Drawing.Size(155, 17);
            this.lblAltParametre.TabIndex = 6;
            this.lblAltParametre.Text = "Bileşen / Grup / Tip:";
            // 
            // txtAltParametre
            // 
            this.txtAltParametre.Location = new System.Drawing.Point(435, 65);
            this.txtAltParametre.Name = "txtAltParametre";
            this.txtAltParametre.Size = new System.Drawing.Size(220, 23);
            this.txtAltParametre.TabIndex = 7;
            // 
            // btnTurEkle
            // 
            this.btnTurEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.btnTurEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTurEkle.ForeColor = System.Drawing.Color.White;
            this.btnTurEkle.Location = new System.Drawing.Point(105, 102);
            this.btnTurEkle.Name = "btnTurEkle";
            this.btnTurEkle.Size = new System.Drawing.Size(120, 30);
            this.btnTurEkle.TabIndex = 8;
            this.btnTurEkle.Text = "Tahlil Türü Ekle";
            this.btnTurEkle.UseVisualStyleBackColor = false;
            this.btnTurEkle.Click += new System.EventHandler(this.btnTurEkle_Click);
            // 
            // btnTurGuncelle
            // 
            this.btnTurGuncelle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnTurGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTurGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnTurGuncelle.Location = new System.Drawing.Point(235, 102);
            this.btnTurGuncelle.Name = "btnTurGuncelle";
            this.btnTurGuncelle.Size = new System.Drawing.Size(110, 30);
            this.btnTurGuncelle.TabIndex = 9;
            this.btnTurGuncelle.Text = "Güncelle";
            this.btnTurGuncelle.UseVisualStyleBackColor = false;
            this.btnTurGuncelle.Click += new System.EventHandler(this.btnTurGuncelle_Click);
            // 
            // btnTurSil
            // 
            this.btnTurSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.btnTurSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTurSil.ForeColor = System.Drawing.Color.White;
            this.btnTurSil.Location = new System.Drawing.Point(355, 102);
            this.btnTurSil.Name = "btnTurSil";
            this.btnTurSil.Size = new System.Drawing.Size(100, 30);
            this.btnTurSil.TabIndex = 10;
            this.btnTurSil.Text = "Sil";
            this.btnTurSil.UseVisualStyleBackColor = false;
            this.btnTurSil.Click += new System.EventHandler(this.btnTurSil_Click);
            // 
            // btnTurTemizle
            // 
            this.btnTurTemizle.Location = new System.Drawing.Point(465, 102);
            this.btnTurTemizle.Name = "btnTurTemizle";
            this.btnTurTemizle.Size = new System.Drawing.Size(100, 30);
            this.btnTurTemizle.TabIndex = 11;
            this.btnTurTemizle.Text = "Temizle";
            this.btnTurTemizle.UseVisualStyleBackColor = true;
            this.btnTurTemizle.Click += new System.EventHandler(this.btnTurTemizle_Click);
            // 
            // lblTurAra
            // 
            this.lblTurAra.AutoSize = true;
            this.lblTurAra.Location = new System.Drawing.Point(12, 168);
            this.lblTurAra.Name = "lblTurAra";
            this.lblTurAra.Size = new System.Drawing.Size(95, 17);
            this.lblTurAra.TabIndex = 1;
            this.lblTurAra.Text = "Tahlil Türü Ara:";
            // 
            // txtTurAra
            // 
            this.txtTurAra.Location = new System.Drawing.Point(115, 165);
            this.txtTurAra.Name = "txtTurAra";
            this.txtTurAra.Size = new System.Drawing.Size(230, 23);
            this.txtTurAra.TabIndex = 2;
            this.txtTurAra.TextChanged += new System.EventHandler(this.txtTurAra_TextChanged);
            // 
            // cmbTurFiltreKat
            // 
            this.cmbTurFiltreKat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTurFiltreKat.FormattingEnabled = true;
            this.cmbTurFiltreKat.Items.AddRange(new object[] { "Tümü", "Kan", "Idrar", "Hormon" });
            this.cmbTurFiltreKat.Location = new System.Drawing.Point(360, 165);
            this.cmbTurFiltreKat.Name = "cmbTurFiltreKat";
            this.cmbTurFiltreKat.Size = new System.Drawing.Size(140, 24);
            this.cmbTurFiltreKat.TabIndex = 3;
            this.cmbTurFiltreKat.SelectedIndexChanged += new System.EventHandler(this.cmbTurFiltreKat_SelectedIndexChanged);
            // 
            // dgvTahlilTurleri
            // 
            this.dgvTahlilTurleri.AllowUserToAddRows = false;
            this.dgvTahlilTurleri.AllowUserToDeleteRows = false;
            this.dgvTahlilTurleri.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTahlilTurleri.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTahlilTurleri.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTahlilTurleri.Location = new System.Drawing.Point(12, 198);
            this.dgvTahlilTurleri.MultiSelect = false;
            this.dgvTahlilTurleri.Name = "dgvTahlilTurleri";
            this.dgvTahlilTurleri.ReadOnly = true;
            this.dgvTahlilTurleri.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTahlilTurleri.Size = new System.Drawing.Size(886, 320);
            this.dgvTahlilTurleri.TabIndex = 4;
            this.dgvTahlilTurleri.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTahlilTurleri_CellClick);
            // 
            // FrmReferansTanim
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(920, 560);
            this.Controls.Add(this.tabControl1);
            this.MinimumSize = new System.Drawing.Size(800, 480);
            this.Name = "FrmReferansTanim";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Tahlil Türleri ve Referans Aralıkları Yönetimi";
            this.Load += new System.EventHandler(this.FrmReferansTanim_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabReferanslar.ResumeLayout(false);
            this.tabReferanslar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReferanslar)).EndInit();
            this.grpReferans.ResumeLayout(false);
            this.grpReferans.PerformLayout();
            this.tabTahlilTurleri.ResumeLayout(false);
            this.tabTahlilTurleri.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTahlilTurleri)).EndInit();
            this.grpTahlilTuru.ResumeLayout(false);
            this.grpTahlilTuru.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion
    }
}