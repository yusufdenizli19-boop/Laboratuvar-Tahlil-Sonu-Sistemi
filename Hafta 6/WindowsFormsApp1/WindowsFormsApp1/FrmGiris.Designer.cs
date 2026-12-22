namespace WindowsFormsApp1
{
    partial class FrmGiris
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel tblKok;
        private System.Windows.Forms.Panel pnlSol;
        private System.Windows.Forms.Label lblRozet;
        private System.Windows.Forms.Label lblMarka;
        private System.Windows.Forms.Label lblAciklama;
        private System.Windows.Forms.Label lblOgrenci;
        private System.Windows.Forms.Panel pnlSag;
        private System.Windows.Forms.Label lblGirisBaslik;
        private System.Windows.Forms.Label lblGirisAlt;
        private System.Windows.Forms.TabControl tabGirisTuru;
        private System.Windows.Forms.TabPage tabDoktor;
        private System.Windows.Forms.Label lblKullaniciAdi;
        private System.Windows.Forms.TextBox txtKullaniciAdi;
        private System.Windows.Forms.Label lblSifre;
        private System.Windows.Forms.TextBox txtSifre;
        private System.Windows.Forms.Button btnDoktorGiris;
        private System.Windows.Forms.Label lblDoktorIpucu;
        private System.Windows.Forms.TabPage tabHasta;
        private System.Windows.Forms.Label lblHastaTC;
        private System.Windows.Forms.TextBox txtHastaTC;
        private System.Windows.Forms.Button btnHastaGiris;
        private System.Windows.Forms.Label lblHastaIpucu;
        private System.Windows.Forms.TabPage tabQr;
        private System.Windows.Forms.PictureBox picQr;
        private System.Windows.Forms.Label lblAgIp;
        private System.Windows.Forms.ComboBox cmbAgIp;
        private System.Windows.Forms.Label lblQrDurum;
        private System.Windows.Forms.Label lblQrUrl;
        private System.Windows.Forms.Button btnQrYenile;
        private System.Windows.Forms.Button btnQrTarayiciTest;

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
            this.tblKok = new System.Windows.Forms.TableLayoutPanel();
            this.pnlSol = new System.Windows.Forms.Panel();
            this.lblOgrenci = new System.Windows.Forms.Label();
            this.lblAciklama = new System.Windows.Forms.Label();
            this.lblMarka = new System.Windows.Forms.Label();
            this.lblRozet = new System.Windows.Forms.Label();
            this.pnlSag = new System.Windows.Forms.Panel();
            this.tabGirisTuru = new System.Windows.Forms.TabControl();
            this.tabDoktor = new System.Windows.Forms.TabPage();
            this.lblDoktorIpucu = new System.Windows.Forms.Label();
            this.btnDoktorGiris = new System.Windows.Forms.Button();
            this.txtSifre = new System.Windows.Forms.TextBox();
            this.lblSifre = new System.Windows.Forms.Label();
            this.txtKullaniciAdi = new System.Windows.Forms.TextBox();
            this.lblKullaniciAdi = new System.Windows.Forms.Label();
            this.tabHasta = new System.Windows.Forms.TabPage();
            this.lblHastaIpucu = new System.Windows.Forms.Label();
            this.btnHastaGiris = new System.Windows.Forms.Button();
            this.txtHastaTC = new System.Windows.Forms.TextBox();
            this.lblHastaTC = new System.Windows.Forms.Label();
            this.tabQr = new System.Windows.Forms.TabPage();
            this.btnQrTarayiciTest = new System.Windows.Forms.Button();
            this.btnQrYenile = new System.Windows.Forms.Button();
            this.lblQrUrl = new System.Windows.Forms.Label();
            this.lblQrDurum = new System.Windows.Forms.Label();
            this.cmbAgIp = new System.Windows.Forms.ComboBox();
            this.lblAgIp = new System.Windows.Forms.Label();
            this.picQr = new System.Windows.Forms.PictureBox();
            this.lblGirisAlt = new System.Windows.Forms.Label();
            this.lblGirisBaslik = new System.Windows.Forms.Label();
            this.tblKok.SuspendLayout();
            this.pnlSol.SuspendLayout();
            this.pnlSag.SuspendLayout();
            this.tabGirisTuru.SuspendLayout();
            this.tabDoktor.SuspendLayout();
            this.tabHasta.SuspendLayout();
            this.tabQr.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picQr)).BeginInit();
            this.SuspendLayout();
            // 
            // tblKok
            // 
            this.tblKok.ColumnCount = 2;
            this.tblKok.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 36F));
            this.tblKok.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 64F));
            this.tblKok.Controls.Add(this.pnlSol, 0, 0);
            this.tblKok.Controls.Add(this.pnlSag, 1, 0);
            this.tblKok.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblKok.Location = new System.Drawing.Point(0, 0);
            this.tblKok.Name = "tblKok";
            this.tblKok.RowCount = 1;
            this.tblKok.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblKok.Size = new System.Drawing.Size(840, 500);
            this.tblKok.TabIndex = 0;
            // 
            // pnlSol
            // 
            this.pnlSol.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.pnlSol.Controls.Add(this.lblOgrenci);
            this.pnlSol.Controls.Add(this.lblAciklama);
            this.pnlSol.Controls.Add(this.lblMarka);
            this.pnlSol.Controls.Add(this.lblRozet);
            this.pnlSol.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSol.Location = new System.Drawing.Point(0, 0);
            this.pnlSol.Margin = new System.Windows.Forms.Padding(0);
            this.pnlSol.Name = "pnlSol";
            this.pnlSol.Padding = new System.Windows.Forms.Padding(24);
            this.pnlSol.Size = new System.Drawing.Size(302, 500);
            this.pnlSol.TabIndex = 0;
            // 
            // lblRozet
            // 
            this.lblRozet.AutoSize = true;
            this.lblRozet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(29)))), ((int)(((byte)(29)))));
            this.lblRozet.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblRozet.ForeColor = System.Drawing.Color.White;
            this.lblRozet.Location = new System.Drawing.Point(24, 28);
            this.lblRozet.Name = "lblRozet";
            this.lblRozet.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.lblRozet.Size = new System.Drawing.Size(134, 23);
            this.lblRozet.TabIndex = 0;
            this.lblRozet.Text = "MEDİKAL LAB SİSTEMİ";
            // 
            // lblMarka
            // 
            this.lblMarka.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMarka.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblMarka.ForeColor = System.Drawing.Color.White;
            this.lblMarka.Location = new System.Drawing.Point(24, 72);
            this.lblMarka.Name = "lblMarka";
            this.lblMarka.Size = new System.Drawing.Size(254, 96);
            this.lblMarka.TabIndex = 1;
            this.lblMarka.Text = "Laboratuvar\r\nTahlil Sonuç\r\nSistemi";
            // 
            // lblAciklama
            // 
            this.lblAciklama.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAciklama.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblAciklama.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.lblAciklama.Location = new System.Drawing.Point(24, 182);
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Size = new System.Drawing.Size(254, 130);
            this.lblAciklama.TabIndex = 2;
            this.lblAciklama.Text = "Doktorlar için klinik analiz ve onay paneli, hastalar için kişisel sağlık portalı. Aynı Wi-Fi üzerinden telefonla QR okutarak da giriş yapabilirsiniz.";
            // 
            // lblOgrenci
            // 
            this.lblOgrenci.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblOgrenci.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblOgrenci.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(202)))), ((int)(((byte)(202)))));
            this.lblOgrenci.Location = new System.Drawing.Point(24, 436);
            this.lblOgrenci.Name = "lblOgrenci";
            this.lblOgrenci.Size = new System.Drawing.Size(254, 40);
            this.lblOgrenci.TabIndex = 3;
            this.lblOgrenci.Text = "MUSTAFA YUSUF DENİZLİ\r\nÖğrenci No: 363425026";
            // 
            // pnlSag
            // 
            this.pnlSag.BackColor = System.Drawing.Color.White;
            this.pnlSag.Controls.Add(this.tabGirisTuru);
            this.pnlSag.Controls.Add(this.lblGirisAlt);
            this.pnlSag.Controls.Add(this.lblGirisBaslik);
            this.pnlSag.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSag.Location = new System.Drawing.Point(302, 0);
            this.pnlSag.Margin = new System.Windows.Forms.Padding(0);
            this.pnlSag.Name = "pnlSag";
            this.pnlSag.Padding = new System.Windows.Forms.Padding(24);
            this.pnlSag.Size = new System.Drawing.Size(538, 500);
            this.pnlSag.TabIndex = 1;
            // 
            // lblGirisBaslik
            // 
            this.lblGirisBaslik.AutoSize = true;
            this.lblGirisBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblGirisBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.lblGirisBaslik.Location = new System.Drawing.Point(24, 22);
            this.lblGirisBaslik.Name = "lblGirisBaslik";
            this.lblGirisBaslik.Size = new System.Drawing.Size(134, 30);
            this.lblGirisBaslik.TabIndex = 0;
            this.lblGirisBaslik.Text = "Portal Girişi";
            // 
            // lblGirisAlt
            // 
            this.lblGirisAlt.AutoSize = true;
            this.lblGirisAlt.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGirisAlt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblGirisAlt.Location = new System.Drawing.Point(26, 56);
            this.lblGirisAlt.Name = "lblGirisAlt";
            this.lblGirisAlt.Size = new System.Drawing.Size(344, 15);
            this.lblGirisAlt.TabIndex = 1;
            this.lblGirisAlt.Text = "Hesap bilgilerinizi girin veya telefonunuzla QR kod okutun.";
            // 
            // tabGirisTuru
            // 
            this.tabGirisTuru.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabGirisTuru.Controls.Add(this.tabDoktor);
            this.tabGirisTuru.Controls.Add(this.tabHasta);
            this.tabGirisTuru.Controls.Add(this.tabQr);
            this.tabGirisTuru.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.tabGirisTuru.Location = new System.Drawing.Point(26, 84);
            this.tabGirisTuru.Name = "tabGirisTuru";
            this.tabGirisTuru.SelectedIndex = 0;
            this.tabGirisTuru.Size = new System.Drawing.Size(486, 390);
            this.tabGirisTuru.TabIndex = 2;
            this.tabGirisTuru.SelectedIndexChanged += new System.EventHandler(this.tabGirisTuru_SelectedIndexChanged);
            // 
            // tabDoktor
            // 
            this.tabDoktor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.tabDoktor.Controls.Add(this.lblDoktorIpucu);
            this.tabDoktor.Controls.Add(this.btnDoktorGiris);
            this.tabDoktor.Controls.Add(this.txtSifre);
            this.tabDoktor.Controls.Add(this.lblSifre);
            this.tabDoktor.Controls.Add(this.txtKullaniciAdi);
            this.tabDoktor.Controls.Add(this.lblKullaniciAdi);
            this.tabDoktor.Location = new System.Drawing.Point(4, 25);
            this.tabDoktor.Name = "tabDoktor";
            this.tabDoktor.Padding = new System.Windows.Forms.Padding(18);
            this.tabDoktor.Size = new System.Drawing.Size(478, 361);
            this.tabDoktor.TabIndex = 0;
            this.tabDoktor.Text = "Doktor / Laborant";
            // 
            // lblKullaniciAdi
            // 
            this.lblKullaniciAdi.AutoSize = true;
            this.lblKullaniciAdi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblKullaniciAdi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(29)))), ((int)(((byte)(29)))));
            this.lblKullaniciAdi.Location = new System.Drawing.Point(24, 24);
            this.lblKullaniciAdi.Name = "lblKullaniciAdi";
            this.lblKullaniciAdi.Size = new System.Drawing.Size(89, 17);
            this.lblKullaniciAdi.TabIndex = 0;
            this.lblKullaniciAdi.Text = "Kullanıcı Adı:";
            // 
            // txtKullaniciAdi
            // 
            this.txtKullaniciAdi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtKullaniciAdi.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtKullaniciAdi.Location = new System.Drawing.Point(27, 46);
            this.txtKullaniciAdi.Name = "txtKullaniciAdi";
            this.txtKullaniciAdi.Size = new System.Drawing.Size(424, 26);
            this.txtKullaniciAdi.TabIndex = 1;
            this.txtKullaniciAdi.Text = "doktor";
            // 
            // lblSifre
            // 
            this.lblSifre.AutoSize = true;
            this.lblSifre.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSifre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(29)))), ((int)(((byte)(29)))));
            this.lblSifre.Location = new System.Drawing.Point(24, 90);
            this.lblSifre.Name = "lblSifre";
            this.lblSifre.Size = new System.Drawing.Size(40, 17);
            this.lblSifre.TabIndex = 2;
            this.lblSifre.Text = "Şifre:";
            // 
            // txtSifre
            // 
            this.txtSifre.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSifre.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtSifre.Location = new System.Drawing.Point(27, 112);
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.PasswordChar = '●';
            this.txtSifre.Size = new System.Drawing.Size(424, 26);
            this.txtSifre.TabIndex = 3;
            this.txtSifre.Text = "1234";
            // 
            // btnDoktorGiris
            // 
            this.btnDoktorGiris.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDoktorGiris.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnDoktorGiris.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDoktorGiris.FlatAppearance.BorderSize = 0;
            this.btnDoktorGiris.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDoktorGiris.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnDoktorGiris.ForeColor = System.Drawing.Color.White;
            this.btnDoktorGiris.Location = new System.Drawing.Point(27, 160);
            this.btnDoktorGiris.Name = "btnDoktorGiris";
            this.btnDoktorGiris.Size = new System.Drawing.Size(424, 42);
            this.btnDoktorGiris.TabIndex = 4;
            this.btnDoktorGiris.Text = "Doktor / Laborant Girişi";
            this.btnDoktorGiris.UseVisualStyleBackColor = false;
            this.btnDoktorGiris.Click += new System.EventHandler(this.btnDoktorGiris_Click);
            // 
            // lblDoktorIpucu
            // 
            this.lblDoktorIpucu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDoktorIpucu.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblDoktorIpucu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(29)))), ((int)(((byte)(29)))));
            this.lblDoktorIpucu.Location = new System.Drawing.Point(27, 218);
            this.lblDoktorIpucu.Name = "lblDoktorIpucu";
            this.lblDoktorIpucu.Size = new System.Drawing.Size(424, 48);
            this.lblDoktorIpucu.TabIndex = 5;
            this.lblDoktorIpucu.Text = "Demo hesaplar:\r\n• doktor / 1234    • laborant / 1234";
            // 
            // tabHasta
            // 
            this.tabHasta.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.tabHasta.Controls.Add(this.lblHastaIpucu);
            this.tabHasta.Controls.Add(this.btnHastaGiris);
            this.tabHasta.Controls.Add(this.txtHastaTC);
            this.tabHasta.Controls.Add(this.lblHastaTC);
            this.tabHasta.Location = new System.Drawing.Point(4, 25);
            this.tabHasta.Name = "tabHasta";
            this.tabHasta.Padding = new System.Windows.Forms.Padding(18);
            this.tabHasta.Size = new System.Drawing.Size(478, 361);
            this.tabHasta.TabIndex = 1;
            this.tabHasta.Text = "Hasta Portalı (TC)";
            // 
            // lblHastaTC
            // 
            this.lblHastaTC.AutoSize = true;
            this.lblHastaTC.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblHastaTC.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(29)))), ((int)(((byte)(29)))));
            this.lblHastaTC.Location = new System.Drawing.Point(24, 32);
            this.lblHastaTC.Name = "lblHastaTC";
            this.lblHastaTC.Size = new System.Drawing.Size(94, 17);
            this.lblHastaTC.TabIndex = 0;
            this.lblHastaTC.Text = "TC Kimlik No:";
            // 
            // txtHastaTC
            // 
            this.txtHastaTC.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtHastaTC.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtHastaTC.Location = new System.Drawing.Point(27, 56);
            this.txtHastaTC.MaxLength = 11;
            this.txtHastaTC.Name = "txtHastaTC";
            this.txtHastaTC.Size = new System.Drawing.Size(424, 27);
            this.txtHastaTC.TabIndex = 1;
            this.txtHastaTC.Text = "10000000001";
            // 
            // btnHastaGiris
            // 
            this.btnHastaGiris.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHastaGiris.BackColor = System.Drawing.Color.White;
            this.btnHastaGiris.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHastaGiris.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnHastaGiris.FlatAppearance.BorderSize = 2;
            this.btnHastaGiris.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHastaGiris.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnHastaGiris.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnHastaGiris.Location = new System.Drawing.Point(27, 108);
            this.btnHastaGiris.Name = "btnHastaGiris";
            this.btnHastaGiris.Size = new System.Drawing.Size(424, 42);
            this.btnHastaGiris.TabIndex = 2;
            this.btnHastaGiris.Text = "Hasta Portalına Giriş Yap";
            this.btnHastaGiris.UseVisualStyleBackColor = false;
            this.btnHastaGiris.Click += new System.EventHandler(this.btnHastaGiris_Click);
            // 
            // lblHastaIpucu
            // 
            this.lblHastaIpucu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblHastaIpucu.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblHastaIpucu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(29)))), ((int)(((byte)(29)))));
            this.lblHastaIpucu.Location = new System.Drawing.Point(27, 170);
            this.lblHastaIpucu.Name = "lblHastaIpucu";
            this.lblHastaIpucu.Size = new System.Drawing.Size(424, 62);
            this.lblHastaIpucu.TabIndex = 3;
            this.lblHastaIpucu.Text = "Kayıtlı örnek TC numaraları:\r\n• 10000000001 (Ahmet Yılmaz)\r\n• 10000000002 (Ayşe Demir)";
            // 
            // tabQr
            // 
            this.tabQr.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.tabQr.Controls.Add(this.btnQrTarayiciTest);
            this.tabQr.Controls.Add(this.btnQrYenile);
            this.tabQr.Controls.Add(this.lblQrUrl);
            this.tabQr.Controls.Add(this.lblQrDurum);
            this.tabQr.Controls.Add(this.cmbAgIp);
            this.tabQr.Controls.Add(this.lblAgIp);
            this.tabQr.Controls.Add(this.picQr);
            this.tabQr.Location = new System.Drawing.Point(4, 25);
            this.tabQr.Name = "tabQr";
            this.tabQr.Padding = new System.Windows.Forms.Padding(12);
            this.tabQr.Size = new System.Drawing.Size(478, 361);
            this.tabQr.TabIndex = 2;
            this.tabQr.Text = "Telefon ile QR Giriş";
            // 
            // picQr
            // 
            this.picQr.BackColor = System.Drawing.Color.White;
            this.picQr.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picQr.Location = new System.Drawing.Point(16, 16);
            this.picQr.Name = "picQr";
            this.picQr.Size = new System.Drawing.Size(220, 220);
            this.picQr.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picQr.TabIndex = 0;
            this.picQr.TabStop = false;
            // 
            // lblAgIp
            // 
            this.lblAgIp.AutoSize = true;
            this.lblAgIp.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblAgIp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(29)))), ((int)(((byte)(29)))));
            this.lblAgIp.Location = new System.Drawing.Point(250, 18);
            this.lblAgIp.Name = "lblAgIp";
            this.lblAgIp.Size = new System.Drawing.Size(130, 15);
            this.lblAgIp.TabIndex = 1;
            this.lblAgIp.Text = "Yerel Ağ IP (Wi-Fi):";
            // 
            // cmbAgIp
            // 
            this.cmbAgIp.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbAgIp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAgIp.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbAgIp.FormattingEnabled = true;
            this.cmbAgIp.Location = new System.Drawing.Point(253, 38);
            this.cmbAgIp.Name = "cmbAgIp";
            this.cmbAgIp.Size = new System.Drawing.Size(208, 23);
            this.cmbAgIp.TabIndex = 2;
            this.cmbAgIp.SelectedIndexChanged += new System.EventHandler(this.cmbAgIp_SelectedIndexChanged);
            // 
            // lblQrDurum
            // 
            this.lblQrDurum.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblQrDurum.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblQrDurum.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.lblQrDurum.Location = new System.Drawing.Point(250, 74);
            this.lblQrDurum.Name = "lblQrDurum";
            this.lblQrDurum.Size = new System.Drawing.Size(212, 86);
            this.lblQrDurum.TabIndex = 3;
            this.lblQrDurum.Text = "Telefon kameranızla QR kodu okutun ve açılan sayfadan girişi onaylayın.";
            // 
            // btnQrYenile
            // 
            this.btnQrYenile.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnQrYenile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnQrYenile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQrYenile.FlatAppearance.BorderSize = 0;
            this.btnQrYenile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQrYenile.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnQrYenile.ForeColor = System.Drawing.Color.White;
            this.btnQrYenile.Location = new System.Drawing.Point(253, 166);
            this.btnQrYenile.Name = "btnQrYenile";
            this.btnQrYenile.Size = new System.Drawing.Size(208, 32);
            this.btnQrYenile.TabIndex = 4;
            this.btnQrYenile.Text = "QR Kodu Yenile";
            this.btnQrYenile.UseVisualStyleBackColor = false;
            this.btnQrYenile.Click += new System.EventHandler(this.btnQrYenile_Click);
            // 
            // btnQrTarayiciTest
            // 
            this.btnQrTarayiciTest.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnQrTarayiciTest.BackColor = System.Drawing.Color.White;
            this.btnQrTarayiciTest.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQrTarayiciTest.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnQrTarayiciTest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQrTarayiciTest.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnQrTarayiciTest.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnQrTarayiciTest.Location = new System.Drawing.Point(253, 204);
            this.btnQrTarayiciTest.Name = "btnQrTarayiciTest";
            this.btnQrTarayiciTest.Size = new System.Drawing.Size(208, 32);
            this.btnQrTarayiciTest.TabIndex = 5;
            this.btnQrTarayiciTest.Text = "Tarayıcıda Aç (Test)";
            this.btnQrTarayiciTest.UseVisualStyleBackColor = false;
            this.btnQrTarayiciTest.Click += new System.EventHandler(this.btnQrTarayiciTest_Click);
            // 
            // lblQrUrl
            // 
            this.lblQrUrl.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblQrUrl.Font = new System.Drawing.Font("Consolas", 8.5F);
            this.lblQrUrl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblQrUrl.Location = new System.Drawing.Point(16, 250);
            this.lblQrUrl.Name = "lblQrUrl";
            this.lblQrUrl.Size = new System.Drawing.Size(446, 90);
            this.lblQrUrl.TabIndex = 6;
            this.lblQrUrl.Text = "Bağlantı adresi hazırlanıyor...";
            // 
            // FrmGiris
            // 
            this.AcceptButton = this.btnDoktorGiris;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(840, 500);
            this.Controls.Add(this.tblKok);
            this.MinimumSize = new System.Drawing.Size(700, 440);
            this.Name = "FrmGiris";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Giriş - Laboratuvar Tahlil Sonuç Sistemi";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmGiris_FormClosing);
            this.Load += new System.EventHandler(this.FrmGiris_Load);
            this.tblKok.ResumeLayout(false);
            this.pnlSol.ResumeLayout(false);
            this.pnlSol.PerformLayout();
            this.pnlSag.ResumeLayout(false);
            this.pnlSag.PerformLayout();
            this.tabGirisTuru.ResumeLayout(false);
            this.tabDoktor.ResumeLayout(false);
            this.tabDoktor.PerformLayout();
            this.tabHasta.ResumeLayout(false);
            this.tabHasta.PerformLayout();
            this.tabQr.ResumeLayout(false);
            this.tabQr.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picQr)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion
    }
}
