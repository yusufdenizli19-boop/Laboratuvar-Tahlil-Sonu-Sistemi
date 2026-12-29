namespace WindowsFormsApp1
{
    partial class FrmAnaMenu
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblAppTitle;
        private System.Windows.Forms.Label lblRolRozet;
        private System.Windows.Forms.Label lblKullaniciBilgi;
        private System.Windows.Forms.Label lblYetkiAciklama;
        private System.Windows.Forms.Button btnCikisYap;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.TableLayoutPanel tblMain;
        private System.Windows.Forms.Panel pnlBaslik;
        private System.Windows.Forms.Label lblHosgeldin;
        private System.Windows.Forms.Label lblAkisBilgi;
        private System.Windows.Forms.TableLayoutPanel tblKpi;
        private System.Windows.Forms.Panel pnlKpiHasta;
        private System.Windows.Forms.Label lblKpiHastaBaslik;
        private System.Windows.Forms.Label lblKpiHasta;
        private System.Windows.Forms.Panel pnlKpiBekleyen;
        private System.Windows.Forms.Label lblKpiBekleyenBaslik;
        private System.Windows.Forms.Label lblKpiBekleyen;
        private System.Windows.Forms.Panel pnlKpiAnormal;
        private System.Windows.Forms.Label lblKpiAnormalBaslik;
        private System.Windows.Forms.Label lblKpiAnormal;
        private System.Windows.Forms.TableLayoutPanel tblKartlar;
        private System.Windows.Forms.Button btnHastaYonetimi;
        private System.Windows.Forms.Button btnReferansTanim;
        private System.Windows.Forms.Button btnSonucGiris;
        private System.Windows.Forms.Button btnRaporlar;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Label lblDbDurum;
        private System.Windows.Forms.Button btnDbTest;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        private void InitializeComponent()
        {
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnCikisYap = new System.Windows.Forms.Button();
            this.lblYetkiAciklama = new System.Windows.Forms.Label();
            this.lblKullaniciBilgi = new System.Windows.Forms.Label();
            this.lblRolRozet = new System.Windows.Forms.Label();
            this.lblAppTitle = new System.Windows.Forms.Label();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.tblMain = new System.Windows.Forms.TableLayoutPanel();
            this.pnlBaslik = new System.Windows.Forms.Panel();
            this.lblAkisBilgi = new System.Windows.Forms.Label();
            this.lblHosgeldin = new System.Windows.Forms.Label();
            this.tblKpi = new System.Windows.Forms.TableLayoutPanel();
            this.pnlKpiHasta = new System.Windows.Forms.Panel();
            this.lblKpiHasta = new System.Windows.Forms.Label();
            this.lblKpiHastaBaslik = new System.Windows.Forms.Label();
            this.pnlKpiBekleyen = new System.Windows.Forms.Panel();
            this.lblKpiBekleyen = new System.Windows.Forms.Label();
            this.lblKpiBekleyenBaslik = new System.Windows.Forms.Label();
            this.pnlKpiAnormal = new System.Windows.Forms.Panel();
            this.lblKpiAnormal = new System.Windows.Forms.Label();
            this.lblKpiAnormalBaslik = new System.Windows.Forms.Label();
            this.tblKartlar = new System.Windows.Forms.TableLayoutPanel();
            this.btnRaporlar = new System.Windows.Forms.Button();
            this.btnSonucGiris = new System.Windows.Forms.Button();
            this.btnReferansTanim = new System.Windows.Forms.Button();
            this.btnHastaYonetimi = new System.Windows.Forms.Button();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnDbTest = new System.Windows.Forms.Button();
            this.lblDbDurum = new System.Windows.Forms.Label();
            this.pnlSidebar.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.tblMain.SuspendLayout();
            this.pnlBaslik.SuspendLayout();
            this.tblKpi.SuspendLayout();
            this.pnlKpiHasta.SuspendLayout();
            this.pnlKpiBekleyen.SuspendLayout();
            this.pnlKpiAnormal.SuspendLayout();
            this.tblKartlar.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.pnlSidebar.Controls.Add(this.btnCikisYap);
            this.pnlSidebar.Controls.Add(this.lblYetkiAciklama);
            this.pnlSidebar.Controls.Add(this.lblKullaniciBilgi);
            this.pnlSidebar.Controls.Add(this.lblRolRozet);
            this.pnlSidebar.Controls.Add(this.lblAppTitle);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Padding = new System.Windows.Forms.Padding(18);
            this.pnlSidebar.Size = new System.Drawing.Size(240, 580);
            this.pnlSidebar.TabIndex = 0;
            // 
            // lblAppTitle
            // 
            this.lblAppTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblAppTitle.ForeColor = System.Drawing.Color.White;
            this.lblAppTitle.Location = new System.Drawing.Point(18, 22);
            this.lblAppTitle.Name = "lblAppTitle";
            this.lblAppTitle.Size = new System.Drawing.Size(204, 62);
            this.lblAppTitle.TabIndex = 0;
            this.lblAppTitle.Text = "LabTahlil\r\nKlinik Paneli";
            // 
            // lblRolRozet
            // 
            this.lblRolRozet.AutoSize = true;
            this.lblRolRozet.BackColor = System.Drawing.Color.White;
            this.lblRolRozet.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblRolRozet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.lblRolRozet.Location = new System.Drawing.Point(20, 96);
            this.lblRolRozet.Name = "lblRolRozet";
            this.lblRolRozet.Padding = new System.Windows.Forms.Padding(8, 3, 8, 3);
            this.lblRolRozet.Size = new System.Drawing.Size(76, 21);
            this.lblRolRozet.TabIndex = 1;
            this.lblRolRozet.Text = "DOKTOR";
            // 
            // lblKullaniciBilgi
            // 
            this.lblKullaniciBilgi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(29)))), ((int)(((byte)(29)))));
            this.lblKullaniciBilgi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblKullaniciBilgi.ForeColor = System.Drawing.Color.White;
            this.lblKullaniciBilgi.Location = new System.Drawing.Point(18, 130);
            this.lblKullaniciBilgi.Name = "lblKullaniciBilgi";
            this.lblKullaniciBilgi.Padding = new System.Windows.Forms.Padding(10);
            this.lblKullaniciBilgi.Size = new System.Drawing.Size(204, 68);
            this.lblKullaniciBilgi.TabIndex = 2;
            this.lblKullaniciBilgi.Text = "Yetkili: Dr. Yetkili\r\nOturum: Aktif";
            // 
            // lblYetkiAciklama
            // 
            this.lblYetkiAciklama.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblYetkiAciklama.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.lblYetkiAciklama.Location = new System.Drawing.Point(18, 216);
            this.lblYetkiAciklama.Name = "lblYetkiAciklama";
            this.lblYetkiAciklama.Size = new System.Drawing.Size(204, 140);
            this.lblYetkiAciklama.TabIndex = 3;
            this.lblYetkiAciklama.Text = "• Hasta kayıt ve arama\r\n• Tahlil ve referans yönetimi\r\n• Çok şekilli sonuç girişi\r\n• Karşılaştırma ve doktor onayı";
            // 
            // btnCikisYap
            // 
            this.btnCikisYap.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCikisYap.BackColor = System.Drawing.Color.White;
            this.btnCikisYap.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCikisYap.FlatAppearance.BorderSize = 0;
            this.btnCikisYap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCikisYap.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCikisYap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnCikisYap.Location = new System.Drawing.Point(18, 522);
            this.btnCikisYap.Name = "btnCikisYap";
            this.btnCikisYap.Size = new System.Drawing.Size(204, 38);
            this.btnCikisYap.TabIndex = 4;
            this.btnCikisYap.Text = "Hesap Değiştir / Çıkış";
            this.btnCikisYap.UseVisualStyleBackColor = false;
            this.btnCikisYap.Click += new System.EventHandler(this.btnCikisYap_Click);
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(248)))), ((int)(((byte)(248)))));
            this.pnlMain.Controls.Add(this.tblMain);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(240, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Padding = new System.Windows.Forms.Padding(20, 16, 20, 12);
            this.pnlMain.Size = new System.Drawing.Size(740, 580);
            this.pnlMain.TabIndex = 1;
            // 
            // tblMain
            // 
            this.tblMain.ColumnCount = 1;
            this.tblMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblMain.Controls.Add(this.pnlBaslik, 0, 0);
            this.tblMain.Controls.Add(this.tblKpi, 0, 1);
            this.tblMain.Controls.Add(this.tblKartlar, 0, 2);
            this.tblMain.Controls.Add(this.pnlFooter, 0, 3);
            this.tblMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblMain.Location = new System.Drawing.Point(20, 16);
            this.tblMain.Name = "tblMain";
            this.tblMain.RowCount = 4;
            this.tblMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 68F));
            this.tblMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            this.tblMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tblMain.Size = new System.Drawing.Size(700, 552);
            this.tblMain.TabIndex = 0;
            // 
            // pnlBaslik
            // 
            this.pnlBaslik.Controls.Add(this.lblAkisBilgi);
            this.pnlBaslik.Controls.Add(this.lblHosgeldin);
            this.pnlBaslik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBaslik.Location = new System.Drawing.Point(0, 0);
            this.pnlBaslik.Margin = new System.Windows.Forms.Padding(0);
            this.pnlBaslik.Name = "pnlBaslik";
            this.pnlBaslik.Size = new System.Drawing.Size(700, 68);
            this.pnlBaslik.TabIndex = 0;
            // 
            // lblHosgeldin
            // 
            this.lblHosgeldin.AutoSize = true;
            this.lblHosgeldin.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHosgeldin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.lblHosgeldin.Location = new System.Drawing.Point(3, 4);
            this.lblHosgeldin.Name = "lblHosgeldin";
            this.lblHosgeldin.Size = new System.Drawing.Size(214, 30);
            this.lblHosgeldin.TabIndex = 0;
            this.lblHosgeldin.Text = "Doktor Kontrol Paneli";
            // 
            // lblAkisBilgi
            // 
            this.lblAkisBilgi.AutoSize = true;
            this.lblAkisBilgi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAkisBilgi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblAkisBilgi.Location = new System.Drawing.Point(5, 38);
            this.lblAkisBilgi.Name = "lblAkisBilgi";
            this.lblAkisBilgi.Size = new System.Drawing.Size(442, 15);
            this.lblAkisBilgi.TabIndex = 1;
            this.lblAkisBilgi.Text = "Akış: 1. Hasta Kaydı  →  2. Referans / Tahlil Tanımı  →  3. Sonuç Girişi  →  4. Rapor & Onay";
            // 
            // tblKpi
            // 
            this.tblKpi.ColumnCount = 3;
            this.tblKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tblKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tblKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tblKpi.Controls.Add(this.pnlKpiHasta, 0, 0);
            this.tblKpi.Controls.Add(this.pnlKpiBekleyen, 1, 0);
            this.tblKpi.Controls.Add(this.pnlKpiAnormal, 2, 0);
            this.tblKpi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblKpi.Location = new System.Drawing.Point(0, 68);
            this.tblKpi.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.tblKpi.Name = "tblKpi";
            this.tblKpi.RowCount = 1;
            this.tblKpi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblKpi.Size = new System.Drawing.Size(700, 86);
            this.tblKpi.TabIndex = 1;
            // 
            // pnlKpiHasta
            // 
            this.pnlKpiHasta.BackColor = System.Drawing.Color.White;
            this.pnlKpiHasta.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpiHasta.Controls.Add(this.lblKpiHasta);
            this.pnlKpiHasta.Controls.Add(this.lblKpiHastaBaslik);
            this.pnlKpiHasta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKpiHasta.Location = new System.Drawing.Point(0, 0);
            this.pnlKpiHasta.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.pnlKpiHasta.Name = "pnlKpiHasta";
            this.pnlKpiHasta.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.pnlKpiHasta.Size = new System.Drawing.Size(225, 86);
            this.pnlKpiHasta.TabIndex = 0;
            // 
            // lblKpiHastaBaslik
            // 
            this.lblKpiHastaBaslik.AutoSize = true;
            this.lblKpiHastaBaslik.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKpiHastaBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblKpiHastaBaslik.Location = new System.Drawing.Point(12, 10);
            this.lblKpiHastaBaslik.Name = "lblKpiHastaBaslik";
            this.lblKpiHastaBaslik.Size = new System.Drawing.Size(96, 15);
            this.lblKpiHastaBaslik.TabIndex = 0;
            this.lblKpiHastaBaslik.Text = "KAYITLI HASTA";
            // 
            // lblKpiHasta
            // 
            this.lblKpiHasta.AutoSize = true;
            this.lblKpiHasta.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblKpiHasta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.lblKpiHasta.Location = new System.Drawing.Point(10, 32);
            this.lblKpiHasta.Name = "lblKpiHasta";
            this.lblKpiHasta.Size = new System.Drawing.Size(28, 32);
            this.lblKpiHasta.TabIndex = 1;
            this.lblKpiHasta.Text = "-";
            // 
            // pnlKpiBekleyen
            // 
            this.pnlKpiBekleyen.BackColor = System.Drawing.Color.White;
            this.pnlKpiBekleyen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpiBekleyen.Controls.Add(this.lblKpiBekleyen);
            this.pnlKpiBekleyen.Controls.Add(this.lblKpiBekleyenBaslik);
            this.pnlKpiBekleyen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKpiBekleyen.Location = new System.Drawing.Point(237, 0);
            this.pnlKpiBekleyen.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.pnlKpiBekleyen.Name = "pnlKpiBekleyen";
            this.pnlKpiBekleyen.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.pnlKpiBekleyen.Size = new System.Drawing.Size(225, 86);
            this.pnlKpiBekleyen.TabIndex = 1;
            // 
            // lblKpiBekleyenBaslik
            // 
            this.lblKpiBekleyenBaslik.AutoSize = true;
            this.lblKpiBekleyenBaslik.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKpiBekleyenBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblKpiBekleyenBaslik.Location = new System.Drawing.Point(12, 10);
            this.lblKpiBekleyenBaslik.Name = "lblKpiBekleyenBaslik";
            this.lblKpiBekleyenBaslik.Size = new System.Drawing.Size(124, 15);
            this.lblKpiBekleyenBaslik.TabIndex = 0;
            this.lblKpiBekleyenBaslik.Text = "ONAY BEKLEYEN";
            // 
            // lblKpiBekleyen
            // 
            this.lblKpiBekleyen.AutoSize = true;
            this.lblKpiBekleyen.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblKpiBekleyen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.lblKpiBekleyen.Location = new System.Drawing.Point(10, 32);
            this.lblKpiBekleyen.Name = "lblKpiBekleyen";
            this.lblKpiBekleyen.Size = new System.Drawing.Size(28, 32);
            this.lblKpiBekleyen.TabIndex = 1;
            this.lblKpiBekleyen.Text = "-";
            // 
            // pnlKpiAnormal
            // 
            this.pnlKpiAnormal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.pnlKpiAnormal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpiAnormal.Controls.Add(this.lblKpiAnormal);
            this.pnlKpiAnormal.Controls.Add(this.lblKpiAnormalBaslik);
            this.pnlKpiAnormal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKpiAnormal.Location = new System.Drawing.Point(474, 0);
            this.pnlKpiAnormal.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.pnlKpiAnormal.Name = "pnlKpiAnormal";
            this.pnlKpiAnormal.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.pnlKpiAnormal.Size = new System.Drawing.Size(226, 86);
            this.pnlKpiAnormal.TabIndex = 2;
            // 
            // lblKpiAnormalBaslik
            // 
            this.lblKpiAnormalBaslik.AutoSize = true;
            this.lblKpiAnormalBaslik.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKpiAnormalBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.lblKpiAnormalBaslik.Location = new System.Drawing.Point(12, 10);
            this.lblKpiAnormalBaslik.Name = "lblKpiAnormalBaslik";
            this.lblKpiAnormalBaslik.Size = new System.Drawing.Size(124, 15);
            this.lblKpiAnormalBaslik.TabIndex = 0;
            this.lblKpiAnormalBaslik.Text = "ANORMAL SONUÇ";
            // 
            // lblKpiAnormal
            // 
            this.lblKpiAnormal.AutoSize = true;
            this.lblKpiAnormal.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblKpiAnormal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblKpiAnormal.Location = new System.Drawing.Point(10, 32);
            this.lblKpiAnormal.Name = "lblKpiAnormal";
            this.lblKpiAnormal.Size = new System.Drawing.Size(28, 32);
            this.lblKpiAnormal.TabIndex = 1;
            this.lblKpiAnormal.Text = "-";
            // 
            // tblKartlar
            // 
            this.tblKartlar.ColumnCount = 2;
            this.tblKartlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblKartlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblKartlar.Controls.Add(this.btnHastaYonetimi, 0, 0);
            this.tblKartlar.Controls.Add(this.btnReferansTanim, 1, 0);
            this.tblKartlar.Controls.Add(this.btnSonucGiris, 0, 1);
            this.tblKartlar.Controls.Add(this.btnRaporlar, 1, 1);
            this.tblKartlar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblKartlar.Location = new System.Drawing.Point(0, 164);
            this.tblKartlar.Margin = new System.Windows.Forms.Padding(0, 4, 0, 10);
            this.tblKartlar.Name = "tblKartlar";
            this.tblKartlar.RowCount = 2;
            this.tblKartlar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblKartlar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblKartlar.Size = new System.Drawing.Size(700, 330);
            this.tblKartlar.TabIndex = 2;
            // 
            // btnHastaYonetimi
            // 
            this.btnHastaYonetimi.BackColor = System.Drawing.Color.White;
            this.btnHastaYonetimi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHastaYonetimi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnHastaYonetimi.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnHastaYonetimi.FlatAppearance.BorderSize = 2;
            this.btnHastaYonetimi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHastaYonetimi.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnHastaYonetimi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.btnHastaYonetimi.Location = new System.Drawing.Point(0, 0);
            this.btnHastaYonetimi.Margin = new System.Windows.Forms.Padding(0, 0, 8, 8);
            this.btnHastaYonetimi.Name = "btnHastaYonetimi";
            this.btnHastaYonetimi.Size = new System.Drawing.Size(342, 157);
            this.btnHastaYonetimi.TabIndex = 0;
            this.btnHastaYonetimi.Text = "1. Hasta Yönetimi\r\n\r\nEkle · Güncelle · Sil · Ara";
            this.btnHastaYonetimi.UseVisualStyleBackColor = false;
            this.btnHastaYonetimi.Click += new System.EventHandler(this.btnHastaYonetimi_Click);
            // 
            // btnReferansTanim
            // 
            this.btnReferansTanim.BackColor = System.Drawing.Color.White;
            this.btnReferansTanim.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReferansTanim.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnReferansTanim.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnReferansTanim.FlatAppearance.BorderSize = 2;
            this.btnReferansTanim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReferansTanim.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnReferansTanim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.btnReferansTanim.Location = new System.Drawing.Point(358, 0);
            this.btnReferansTanim.Margin = new System.Windows.Forms.Padding(8, 0, 0, 8);
            this.btnReferansTanim.Name = "btnReferansTanim";
            this.btnReferansTanim.Size = new System.Drawing.Size(342, 157);
            this.btnReferansTanim.TabIndex = 1;
            this.btnReferansTanim.Text = "2. Referans & Tahlil Türleri\r\n\r\n15+ Tahlil Tanımı & Referanslar";
            this.btnReferansTanim.UseVisualStyleBackColor = false;
            this.btnReferansTanim.Click += new System.EventHandler(this.btnReferansTanim_Click);
            // 
            // btnSonucGiris
            // 
            this.btnSonucGiris.BackColor = System.Drawing.Color.White;
            this.btnSonucGiris.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSonucGiris.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSonucGiris.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnSonucGiris.FlatAppearance.BorderSize = 2;
            this.btnSonucGiris.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSonucGiris.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSonucGiris.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.btnSonucGiris.Location = new System.Drawing.Point(0, 173);
            this.btnSonucGiris.Margin = new System.Windows.Forms.Padding(0, 8, 8, 0);
            this.btnSonucGiris.Name = "btnSonucGiris";
            this.btnSonucGiris.Size = new System.Drawing.Size(342, 157);
            this.btnSonucGiris.TabIndex = 2;
            this.btnSonucGiris.Text = "3. Sonuç Girişi (Laborant)\r\n\r\nKan · İdrar · Hormon Polimorfizm";
            this.btnSonucGiris.UseVisualStyleBackColor = false;
            this.btnSonucGiris.Click += new System.EventHandler(this.btnSonucGiris_Click);
            // 
            // btnRaporlar
            // 
            this.btnRaporlar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnRaporlar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRaporlar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRaporlar.FlatAppearance.BorderSize = 0;
            this.btnRaporlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRaporlar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnRaporlar.ForeColor = System.Drawing.Color.White;
            this.btnRaporlar.Location = new System.Drawing.Point(358, 173);
            this.btnRaporlar.Margin = new System.Windows.Forms.Padding(8, 8, 0, 0);
            this.btnRaporlar.Name = "btnRaporlar";
            this.btnRaporlar.Size = new System.Drawing.Size(342, 157);
            this.btnRaporlar.TabIndex = 3;
            this.btnRaporlar.Text = "4. Rapor, Karşılaştırma & Onay\r\n\r\nFiltre · Fark (-) · Günlük · Log";
            this.btnRaporlar.UseVisualStyleBackColor = false;
            this.btnRaporlar.Click += new System.EventHandler(this.btnRaporlar_Click);
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.White;
            this.pnlFooter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFooter.Controls.Add(this.btnDbTest);
            this.pnlFooter.Controls.Add(this.lblDbDurum);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFooter.Location = new System.Drawing.Point(0, 504);
            this.pnlFooter.Margin = new System.Windows.Forms.Padding(0);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(700, 48);
            this.pnlFooter.TabIndex = 3;
            // 
            // lblDbDurum
            // 
            this.lblDbDurum.AutoSize = true;
            this.lblDbDurum.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDbDurum.Location = new System.Drawing.Point(14, 15);
            this.lblDbDurum.Name = "lblDbDurum";
            this.lblDbDurum.Size = new System.Drawing.Size(170, 15);
            this.lblDbDurum.TabIndex = 0;
            this.lblDbDurum.Text = "Veritabanı durumu kontrol ediliyor...";
            // 
            // btnDbTest
            // 
            this.btnDbTest.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDbTest.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.btnDbTest.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDbTest.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnDbTest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDbTest.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDbTest.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.btnDbTest.Location = new System.Drawing.Point(552, 8);
            this.btnDbTest.Name = "btnDbTest";
            this.btnDbTest.Size = new System.Drawing.Size(134, 30);
            this.btnDbTest.TabIndex = 1;
            this.btnDbTest.Text = "Bağlantıyı Test Et";
            this.btnDbTest.UseVisualStyleBackColor = false;
            this.btnDbTest.Click += new System.EventHandler(this.btnDbTest_Click);
            // 
            // FrmAnaMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(980, 580);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlSidebar);
            this.MinimumSize = new System.Drawing.Size(760, 480);
            this.Name = "FrmAnaMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Doktor & Laborant Paneli - Laboratuvar Tahlil Sonuç Sistemi";
            this.Load += new System.EventHandler(this.FrmAnaMenu_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.tblMain.ResumeLayout(false);
            this.pnlBaslik.ResumeLayout(false);
            this.pnlBaslik.PerformLayout();
            this.tblKpi.ResumeLayout(false);
            this.pnlKpiHasta.ResumeLayout(false);
            this.pnlKpiHasta.PerformLayout();
            this.pnlKpiBekleyen.ResumeLayout(false);
            this.pnlKpiBekleyen.PerformLayout();
            this.pnlKpiAnormal.ResumeLayout(false);
            this.pnlKpiAnormal.PerformLayout();
            this.tblKartlar.ResumeLayout(false);
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion
    }
}
