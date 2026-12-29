namespace WindowsFormsApp1
{
    partial class FrmHastaPortali
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblPortalBaslik;
        private System.Windows.Forms.Label lblHastaKimlik;
        private System.Windows.Forms.Button btnCikisYap;
        private System.Windows.Forms.TableLayoutPanel tblGovde;
        private System.Windows.Forms.TableLayoutPanel tblKpi;
        private System.Windows.Forms.Panel pnlKpiToplam;
        private System.Windows.Forms.Label lblKpiToplamBaslik;
        private System.Windows.Forms.Label lblKpiToplam;
        private System.Windows.Forms.Panel pnlKpiNormal;
        private System.Windows.Forms.Label lblKpiNormalBaslik;
        private System.Windows.Forms.Label lblKpiNormal;
        private System.Windows.Forms.Panel pnlKpiDikkat;
        private System.Windows.Forms.Label lblKpiDikkatBaslik;
        private System.Windows.Forms.Label lblKpiDikkat;
        private System.Windows.Forms.Panel pnlKpiOnayli;
        private System.Windows.Forms.Label lblKpiOnayliBaslik;
        private System.Windows.Forms.Label lblKpiOnayli;
        private System.Windows.Forms.FlowLayoutPanel flpFiltre;
        private System.Windows.Forms.Label lblKategori;
        private System.Windows.Forms.ComboBox cmbKategori;
        private System.Windows.Forms.Label lblAra;
        private System.Windows.Forms.TextBox txtTahlilAra;
        private System.Windows.Forms.CheckBox chkSadeceAnormal;
        private System.Windows.Forms.Button btnYenile;
        private System.Windows.Forms.Button btnKarsilastir;
        private System.Windows.Forms.Button btnPdfRapor;
        private System.Windows.Forms.Button btnAiOzet;
        private System.Windows.Forms.TabControl tabHasta;
        private System.Windows.Forms.TabPage tabSonuclarim;
        private System.Windows.Forms.DataGridView dgvSonuclarim;
        private System.Windows.Forms.TabPage tabDegisimim;
        private System.Windows.Forms.DataGridView dgvDegisimim;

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
            this.pnlUst = new System.Windows.Forms.Panel();
            this.btnCikisYap = new System.Windows.Forms.Button();
            this.lblHastaKimlik = new System.Windows.Forms.Label();
            this.lblPortalBaslik = new System.Windows.Forms.Label();
            this.tblGovde = new System.Windows.Forms.TableLayoutPanel();
            this.tblKpi = new System.Windows.Forms.TableLayoutPanel();
            this.pnlKpiToplam = new System.Windows.Forms.Panel();
            this.lblKpiToplam = new System.Windows.Forms.Label();
            this.lblKpiToplamBaslik = new System.Windows.Forms.Label();
            this.pnlKpiNormal = new System.Windows.Forms.Panel();
            this.lblKpiNormal = new System.Windows.Forms.Label();
            this.lblKpiNormalBaslik = new System.Windows.Forms.Label();
            this.pnlKpiDikkat = new System.Windows.Forms.Panel();
            this.lblKpiDikkat = new System.Windows.Forms.Label();
            this.lblKpiDikkatBaslik = new System.Windows.Forms.Label();
            this.pnlKpiOnayli = new System.Windows.Forms.Panel();
            this.lblKpiOnayli = new System.Windows.Forms.Label();
            this.lblKpiOnayliBaslik = new System.Windows.Forms.Label();
            this.flpFiltre = new System.Windows.Forms.FlowLayoutPanel();
            this.lblKategori = new System.Windows.Forms.Label();
            this.cmbKategori = new System.Windows.Forms.ComboBox();
            this.lblAra = new System.Windows.Forms.Label();
            this.txtTahlilAra = new System.Windows.Forms.TextBox();
            this.chkSadeceAnormal = new System.Windows.Forms.CheckBox();
            this.btnYenile = new System.Windows.Forms.Button();
            this.btnKarsilastir = new System.Windows.Forms.Button();
            this.btnPdfRapor = new System.Windows.Forms.Button();
            this.btnAiOzet = new System.Windows.Forms.Button();
            this.tabHasta = new System.Windows.Forms.TabControl();
            this.tabSonuclarim = new System.Windows.Forms.TabPage();
            this.dgvSonuclarim = new System.Windows.Forms.DataGridView();
            this.tabDegisimim = new System.Windows.Forms.TabPage();
            this.dgvDegisimim = new System.Windows.Forms.DataGridView();
            this.pnlUst.SuspendLayout();
            this.tblGovde.SuspendLayout();
            this.tblKpi.SuspendLayout();
            this.pnlKpiToplam.SuspendLayout();
            this.pnlKpiNormal.SuspendLayout();
            this.pnlKpiDikkat.SuspendLayout();
            this.pnlKpiOnayli.SuspendLayout();
            this.flpFiltre.SuspendLayout();
            this.tabHasta.SuspendLayout();
            this.tabSonuclarim.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSonuclarim)).BeginInit();
            this.tabDegisimim.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDegisimim)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlUst
            // 
            this.pnlUst.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.pnlUst.Controls.Add(this.btnCikisYap);
            this.pnlUst.Controls.Add(this.lblHastaKimlik);
            this.pnlUst.Controls.Add(this.lblPortalBaslik);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Padding = new System.Windows.Forms.Padding(20, 14, 20, 12);
            this.pnlUst.Size = new System.Drawing.Size(980, 84);
            this.pnlUst.TabIndex = 0;
            // 
            // lblPortalBaslik
            // 
            this.lblPortalBaslik.AutoSize = true;
            this.lblPortalBaslik.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblPortalBaslik.ForeColor = System.Drawing.Color.White;
            this.lblPortalBaslik.Location = new System.Drawing.Point(20, 12);
            this.lblPortalBaslik.Name = "lblPortalBaslik";
            this.lblPortalBaslik.Size = new System.Drawing.Size(268, 28);
            this.lblPortalBaslik.TabIndex = 0;
            this.lblPortalBaslik.Text = "Hasta Kişisel Sağlık Portalı";
            // 
            // lblHastaKimlik
            // 
            this.lblHastaKimlik.AutoSize = true;
            this.lblHastaKimlik.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblHastaKimlik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.lblHastaKimlik.Location = new System.Drawing.Point(22, 46);
            this.lblHastaKimlik.Name = "lblHastaKimlik";
            this.lblHastaKimlik.Size = new System.Drawing.Size(180, 17);
            this.lblHastaKimlik.TabIndex = 1;
            this.lblHastaKimlik.Text = "Hoş geldiniz · TC: -";
            // 
            // btnCikisYap
            // 
            this.btnCikisYap.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCikisYap.BackColor = System.Drawing.Color.White;
            this.btnCikisYap.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCikisYap.FlatAppearance.BorderSize = 0;
            this.btnCikisYap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCikisYap.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCikisYap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnCikisYap.Location = new System.Drawing.Point(776, 22);
            this.btnCikisYap.Name = "btnCikisYap";
            this.btnCikisYap.Size = new System.Drawing.Size(182, 38);
            this.btnCikisYap.TabIndex = 2;
            this.btnCikisYap.Text = "Hesap Değiştir / Çıkış";
            this.btnCikisYap.UseVisualStyleBackColor = false;
            this.btnCikisYap.Click += new System.EventHandler(this.btnCikisYap_Click);
            // 
            // tblGovde
            // 
            this.tblGovde.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(248)))), ((int)(((byte)(248)))));
            this.tblGovde.ColumnCount = 1;
            this.tblGovde.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblGovde.Controls.Add(this.tblKpi, 0, 0);
            this.tblGovde.Controls.Add(this.flpFiltre, 0, 1);
            this.tblGovde.Controls.Add(this.tabHasta, 0, 2);
            this.tblGovde.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblGovde.Location = new System.Drawing.Point(0, 84);
            this.tblGovde.Name = "tblGovde";
            this.tblGovde.Padding = new System.Windows.Forms.Padding(18, 14, 18, 14);
            this.tblGovde.RowCount = 3;
            this.tblGovde.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 88F));
            this.tblGovde.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tblGovde.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblGovde.Size = new System.Drawing.Size(980, 516);
            this.tblGovde.TabIndex = 1;
            // 
            // tblKpi
            // 
            this.tblKpi.ColumnCount = 4;
            this.tblKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tblKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tblKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tblKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tblKpi.Controls.Add(this.pnlKpiToplam, 0, 0);
            this.tblKpi.Controls.Add(this.pnlKpiNormal, 1, 0);
            this.tblKpi.Controls.Add(this.pnlKpiDikkat, 2, 0);
            this.tblKpi.Controls.Add(this.pnlKpiOnayli, 3, 0);
            this.tblKpi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblKpi.Location = new System.Drawing.Point(18, 14);
            this.tblKpi.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.tblKpi.Name = "tblKpi";
            this.tblKpi.RowCount = 1;
            this.tblKpi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblKpi.Size = new System.Drawing.Size(944, 78);
            this.tblKpi.TabIndex = 0;
            // 
            // pnlKpiToplam
            // 
            this.pnlKpiToplam.BackColor = System.Drawing.Color.White;
            this.pnlKpiToplam.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpiToplam.Controls.Add(this.lblKpiToplam);
            this.pnlKpiToplam.Controls.Add(this.lblKpiToplamBaslik);
            this.pnlKpiToplam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKpiToplam.Location = new System.Drawing.Point(0, 0);
            this.pnlKpiToplam.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.pnlKpiToplam.Name = "pnlKpiToplam";
            this.pnlKpiToplam.Size = new System.Drawing.Size(230, 78);
            this.pnlKpiToplam.TabIndex = 0;
            // 
            // lblKpiToplamBaslik
            // 
            this.lblKpiToplamBaslik.AutoSize = true;
            this.lblKpiToplamBaslik.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKpiToplamBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblKpiToplamBaslik.Location = new System.Drawing.Point(12, 10);
            this.lblKpiToplamBaslik.Name = "lblKpiToplamBaslik";
            this.lblKpiToplamBaslik.Size = new System.Drawing.Size(102, 15);
            this.lblKpiToplamBaslik.TabIndex = 0;
            this.lblKpiToplamBaslik.Text = "TOPLAM SONUÇ";
            // 
            // lblKpiToplam
            // 
            this.lblKpiToplam.AutoSize = true;
            this.lblKpiToplam.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblKpiToplam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.lblKpiToplam.Location = new System.Drawing.Point(10, 32);
            this.lblKpiToplam.Name = "lblKpiToplam";
            this.lblKpiToplam.Size = new System.Drawing.Size(24, 31);
            this.lblKpiToplam.TabIndex = 1;
            this.lblKpiToplam.Text = "0";
            // 
            // pnlKpiNormal
            // 
            this.pnlKpiNormal.BackColor = System.Drawing.Color.White;
            this.pnlKpiNormal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpiNormal.Controls.Add(this.lblKpiNormal);
            this.pnlKpiNormal.Controls.Add(this.lblKpiNormalBaslik);
            this.pnlKpiNormal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKpiNormal.Location = new System.Drawing.Point(242, 0);
            this.pnlKpiNormal.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.pnlKpiNormal.Name = "pnlKpiNormal";
            this.pnlKpiNormal.Size = new System.Drawing.Size(224, 78);
            this.pnlKpiNormal.TabIndex = 1;
            // 
            // lblKpiNormalBaslik
            // 
            this.lblKpiNormalBaslik.AutoSize = true;
            this.lblKpiNormalBaslik.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKpiNormalBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblKpiNormalBaslik.Location = new System.Drawing.Point(12, 10);
            this.lblKpiNormalBaslik.Name = "lblKpiNormalBaslik";
            this.lblKpiNormalBaslik.Size = new System.Drawing.Size(112, 15);
            this.lblKpiNormalBaslik.TabIndex = 0;
            this.lblKpiNormalBaslik.Text = "NORMAL SONUÇ";
            // 
            // lblKpiNormal
            // 
            this.lblKpiNormal.AutoSize = true;
            this.lblKpiNormal.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblKpiNormal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.lblKpiNormal.Location = new System.Drawing.Point(10, 32);
            this.lblKpiNormal.Name = "lblKpiNormal";
            this.lblKpiNormal.Size = new System.Drawing.Size(24, 31);
            this.lblKpiNormal.TabIndex = 1;
            this.lblKpiNormal.Text = "0";
            // 
            // pnlKpiDikkat
            // 
            this.pnlKpiDikkat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.pnlKpiDikkat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpiDikkat.Controls.Add(this.lblKpiDikkat);
            this.pnlKpiDikkat.Controls.Add(this.lblKpiDikkatBaslik);
            this.pnlKpiDikkat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKpiDikkat.Location = new System.Drawing.Point(478, 0);
            this.pnlKpiDikkat.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.pnlKpiDikkat.Name = "pnlKpiDikkat";
            this.pnlKpiDikkat.Size = new System.Drawing.Size(224, 78);
            this.pnlKpiDikkat.TabIndex = 2;
            // 
            // lblKpiDikkatBaslik
            // 
            this.lblKpiDikkatBaslik.AutoSize = true;
            this.lblKpiDikkatBaslik.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKpiDikkatBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.lblKpiDikkatBaslik.Location = new System.Drawing.Point(12, 10);
            this.lblKpiDikkatBaslik.Name = "lblKpiDikkatBaslik";
            this.lblKpiDikkatBaslik.Size = new System.Drawing.Size(108, 15);
            this.lblKpiDikkatBaslik.TabIndex = 0;
            this.lblKpiDikkatBaslik.Text = "REFERANS DIŞI";
            // 
            // lblKpiDikkat
            // 
            this.lblKpiDikkat.AutoSize = true;
            this.lblKpiDikkat.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblKpiDikkat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblKpiDikkat.Location = new System.Drawing.Point(10, 32);
            this.lblKpiDikkat.Name = "lblKpiDikkat";
            this.lblKpiDikkat.Size = new System.Drawing.Size(24, 31);
            this.lblKpiDikkat.TabIndex = 1;
            this.lblKpiDikkat.Text = "0";
            // 
            // pnlKpiOnayli
            // 
            this.pnlKpiOnayli.BackColor = System.Drawing.Color.White;
            this.pnlKpiOnayli.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpiOnayli.Controls.Add(this.lblKpiOnayli);
            this.pnlKpiOnayli.Controls.Add(this.lblKpiOnayliBaslik);
            this.pnlKpiOnayli.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKpiOnayli.Location = new System.Drawing.Point(714, 0);
            this.pnlKpiOnayli.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.pnlKpiOnayli.Name = "pnlKpiOnayli";
            this.pnlKpiOnayli.Size = new System.Drawing.Size(230, 78);
            this.pnlKpiOnayli.TabIndex = 3;
            // 
            // lblKpiOnayliBaslik
            // 
            this.lblKpiOnayliBaslik.AutoSize = true;
            this.lblKpiOnayliBaslik.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKpiOnayliBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblKpiOnayliBaslik.Location = new System.Drawing.Point(12, 10);
            this.lblKpiOnayliBaslik.Name = "lblKpiOnayliBaslik";
            this.lblKpiOnayliBaslik.Size = new System.Drawing.Size(112, 15);
            this.lblKpiOnayliBaslik.TabIndex = 0;
            this.lblKpiOnayliBaslik.Text = "DOKTOR ONAYLI";
            // 
            // lblKpiOnayli
            // 
            this.lblKpiOnayli.AutoSize = true;
            this.lblKpiOnayli.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblKpiOnayli.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.lblKpiOnayli.Location = new System.Drawing.Point(10, 32);
            this.lblKpiOnayli.Name = "lblKpiOnayli";
            this.lblKpiOnayli.Size = new System.Drawing.Size(24, 31);
            this.lblKpiOnayli.TabIndex = 1;
            this.lblKpiOnayli.Text = "0";
            // 
            // flpFiltre
            // 
            this.flpFiltre.AutoSize = true;
            this.flpFiltre.BackColor = System.Drawing.Color.White;
            this.flpFiltre.Controls.Add(this.lblKategori);
            this.flpFiltre.Controls.Add(this.cmbKategori);
            this.flpFiltre.Controls.Add(this.lblAra);
            this.flpFiltre.Controls.Add(this.txtTahlilAra);
            this.flpFiltre.Controls.Add(this.chkSadeceAnormal);
            this.flpFiltre.Controls.Add(this.btnYenile);
            this.flpFiltre.Controls.Add(this.btnKarsilastir);
            this.flpFiltre.Controls.Add(this.btnPdfRapor);
            this.flpFiltre.Controls.Add(this.btnAiOzet);
            this.flpFiltre.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpFiltre.Location = new System.Drawing.Point(18, 102);
            this.flpFiltre.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.flpFiltre.Name = "flpFiltre";
            this.flpFiltre.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.flpFiltre.Size = new System.Drawing.Size(944, 46);
            this.flpFiltre.TabIndex = 1;
            // 
            // lblKategori
            // 
            this.lblKategori.AutoSize = true;
            this.lblKategori.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKategori.Margin = new System.Windows.Forms.Padding(3, 6, 4, 0);
            this.lblKategori.Name = "lblKategori";
            this.lblKategori.Size = new System.Drawing.Size(60, 15);
            this.lblKategori.TabIndex = 0;
            this.lblKategori.Text = "Kategori:";
            // 
            // cmbKategori
            // 
            this.cmbKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKategori.FormattingEnabled = true;
            this.cmbKategori.Items.AddRange(new object[] { "Tümü", "Kan", "Idrar", "Hormon" });
            this.cmbKategori.Location = new System.Drawing.Point(77, 11);
            this.cmbKategori.Name = "cmbKategori";
            this.cmbKategori.Size = new System.Drawing.Size(120, 23);
            this.cmbKategori.TabIndex = 1;
            this.cmbKategori.SelectedIndexChanged += new System.EventHandler(this.FiltreDegisti);
            // 
            // lblAra
            // 
            this.lblAra.AutoSize = true;
            this.lblAra.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAra.Margin = new System.Windows.Forms.Padding(12, 6, 4, 0);
            this.lblAra.Name = "lblAra";
            this.lblAra.Size = new System.Drawing.Size(68, 15);
            this.lblAra.TabIndex = 2;
            this.lblAra.Text = "Tahlil Ara:";
            // 
            // txtTahlilAra
            // 
            this.txtTahlilAra.Location = new System.Drawing.Point(284, 11);
            this.txtTahlilAra.Name = "txtTahlilAra";
            this.txtTahlilAra.Size = new System.Drawing.Size(170, 23);
            this.txtTahlilAra.TabIndex = 3;
            this.txtTahlilAra.TextChanged += new System.EventHandler(this.FiltreDegisti);
            // 
            // chkSadeceAnormal
            // 
            this.chkSadeceAnormal.AutoSize = true;
            this.chkSadeceAnormal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.chkSadeceAnormal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.chkSadeceAnormal.Location = new System.Drawing.Point(470, 12);
            this.chkSadeceAnormal.Margin = new System.Windows.Forms.Padding(14, 5, 10, 3);
            this.chkSadeceAnormal.Name = "chkSadeceAnormal";
            this.chkSadeceAnormal.Size = new System.Drawing.Size(166, 19);
            this.chkSadeceAnormal.TabIndex = 4;
            this.chkSadeceAnormal.Text = "Sadece Referans Dışı";
            this.chkSadeceAnormal.UseVisualStyleBackColor = true;
            this.chkSadeceAnormal.CheckedChanged += new System.EventHandler(this.FiltreDegisti);
            // 
            // btnYenile
            // 
            this.btnYenile.BackColor = System.Drawing.Color.White;
            this.btnYenile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnYenile.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnYenile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYenile.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnYenile.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnYenile.Location = new System.Drawing.Point(648, 9);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(90, 28);
            this.btnYenile.TabIndex = 5;
            this.btnYenile.Text = "Yenile";
            this.btnYenile.UseVisualStyleBackColor = false;
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);
            // 
            // btnKarsilastir
            // 
            this.btnKarsilastir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnKarsilastir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKarsilastir.FlatAppearance.BorderSize = 0;
            this.btnKarsilastir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKarsilastir.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnKarsilastir.ForeColor = System.Drawing.Color.White;
            this.btnKarsilastir.Location = new System.Drawing.Point(746, 9);
            this.btnKarsilastir.Name = "btnKarsilastir";
            this.btnKarsilastir.Size = new System.Drawing.Size(175, 28);
            this.btnKarsilastir.TabIndex = 6;
            this.btnKarsilastir.Text = "2 Sonucu Karşılaştır (-)";
            this.btnKarsilastir.UseVisualStyleBackColor = false;
            this.btnKarsilastir.Click += new System.EventHandler(this.btnKarsilastir_Click);
            // 
            // btnPdfRapor
            // 
            this.btnPdfRapor.BackColor = System.Drawing.Color.White;
            this.btnPdfRapor.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPdfRapor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPdfRapor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnPdfRapor.Location = new System.Drawing.Point(928, 9);
            this.btnPdfRapor.Name = "btnPdfRapor";
            this.btnPdfRapor.Size = new System.Drawing.Size(120, 28);
            this.btnPdfRapor.TabIndex = 7;
            this.btnPdfRapor.Text = "PDF Rapor Al";
            this.btnPdfRapor.UseVisualStyleBackColor = false;
            this.btnPdfRapor.Click += new System.EventHandler(this.btnPdfRapor_Click);
            // 
            // btnAiOzet
            // 
            this.btnAiOzet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(29)))), ((int)(((byte)(29)))));
            this.btnAiOzet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAiOzet.FlatAppearance.BorderSize = 0;
            this.btnAiOzet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAiOzet.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAiOzet.ForeColor = System.Drawing.Color.White;
            this.btnAiOzet.Location = new System.Drawing.Point(1056, 9);
            this.btnAiOzet.Name = "btnAiOzet";
            this.btnAiOzet.Size = new System.Drawing.Size(135, 28);
            this.btnAiOzet.TabIndex = 8;
            this.btnAiOzet.Text = "AI Sonuç Özeti";
            this.btnAiOzet.UseVisualStyleBackColor = false;
            this.btnAiOzet.Click += new System.EventHandler(this.btnAiOzet_Click);
            // 
            // tabHasta
            // 
            this.tabHasta.Controls.Add(this.tabSonuclarim);
            this.tabHasta.Controls.Add(this.tabDegisimim);
            this.tabHasta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabHasta.Location = new System.Drawing.Point(18, 158);
            this.tabHasta.Margin = new System.Windows.Forms.Padding(0);
            this.tabHasta.Name = "tabHasta";
            this.tabHasta.SelectedIndex = 0;
            this.tabHasta.Size = new System.Drawing.Size(944, 344);
            this.tabHasta.TabIndex = 2;
            // 
            // tabSonuclarim
            // 
            this.tabSonuclarim.Controls.Add(this.dgvSonuclarim);
            this.tabSonuclarim.Location = new System.Drawing.Point(4, 24);
            this.tabSonuclarim.Name = "tabSonuclarim";
            this.tabSonuclarim.Padding = new System.Windows.Forms.Padding(6);
            this.tabSonuclarim.Size = new System.Drawing.Size(936, 316);
            this.tabSonuclarim.TabIndex = 0;
            this.tabSonuclarim.Text = "Tahlil Sonuçlarım";
            // 
            // dgvSonuclarim
            // 
            this.dgvSonuclarim.AllowUserToAddRows = false;
            this.dgvSonuclarim.AllowUserToDeleteRows = false;
            this.dgvSonuclarim.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSonuclarim.Location = new System.Drawing.Point(6, 6);
            this.dgvSonuclarim.Name = "dgvSonuclarim";
            this.dgvSonuclarim.ReadOnly = true;
            this.dgvSonuclarim.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSonuclarim.Size = new System.Drawing.Size(924, 304);
            this.dgvSonuclarim.TabIndex = 0;
            this.dgvSonuclarim.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvSonuclarim_CellFormatting);
            // 
            // tabDegisimim
            // 
            this.tabDegisimim.Controls.Add(this.dgvDegisimim);
            this.tabDegisimim.Location = new System.Drawing.Point(4, 24);
            this.tabDegisimim.Name = "tabDegisimim";
            this.tabDegisimim.Padding = new System.Windows.Forms.Padding(6);
            this.tabDegisimim.Size = new System.Drawing.Size(936, 316);
            this.tabDegisimim.TabIndex = 1;
            this.tabDegisimim.Text = "Sağlık Değişim Takibim (Önceki vs Son)";
            // 
            // dgvDegisimim
            // 
            this.dgvDegisimim.AllowUserToAddRows = false;
            this.dgvDegisimim.AllowUserToDeleteRows = false;
            this.dgvDegisimim.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDegisimim.Location = new System.Drawing.Point(6, 6);
            this.dgvDegisimim.Name = "dgvDegisimim";
            this.dgvDegisimim.ReadOnly = true;
            this.dgvDegisimim.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDegisimim.Size = new System.Drawing.Size(924, 304);
            this.dgvDegisimim.TabIndex = 0;
            // 
            // FrmHastaPortali
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(980, 600);
            this.Controls.Add(this.tblGovde);
            this.Controls.Add(this.pnlUst);
            this.MinimumSize = new System.Drawing.Size(740, 480);
            this.Name = "FrmHastaPortali";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hasta Kişisel Sağlık Portalı - Laboratuvar Tahlil Sonuç Sistemi";
            this.Load += new System.EventHandler(this.FrmHastaPortali_Load);
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.tblGovde.ResumeLayout(false);
            this.tblGovde.PerformLayout();
            this.tblKpi.ResumeLayout(false);
            this.pnlKpiToplam.ResumeLayout(false);
            this.pnlKpiToplam.PerformLayout();
            this.pnlKpiNormal.ResumeLayout(false);
            this.pnlKpiNormal.PerformLayout();
            this.pnlKpiDikkat.ResumeLayout(false);
            this.pnlKpiDikkat.PerformLayout();
            this.pnlKpiOnayli.ResumeLayout(false);
            this.pnlKpiOnayli.PerformLayout();
            this.flpFiltre.ResumeLayout(false);
            this.flpFiltre.PerformLayout();
            this.tabHasta.ResumeLayout(false);
            this.tabSonuclarim.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSonuclarim)).EndInit();
            this.tabDegisimim.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDegisimim)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion
    }
}
