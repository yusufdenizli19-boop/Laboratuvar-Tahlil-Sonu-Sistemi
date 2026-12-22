namespace WindowsFormsApp1
{
    partial class FrmSonucGiris
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox grpGiris;
        private System.Windows.Forms.Label lblHasta;
        private System.Windows.Forms.ComboBox cmbHasta;
        private System.Windows.Forms.Label lblTarih;
        private System.Windows.Forms.DateTimePicker dtpTahlilTarihi;
        private System.Windows.Forms.Label lblKategori;
        private System.Windows.Forms.ComboBox cmbKategoriFiltre;
        private System.Windows.Forms.Label lblTahlilTuru;
        private System.Windows.Forms.ComboBox cmbTahlilTuru;
        private System.Windows.Forms.Label lblDeger;
        private System.Windows.Forms.TextBox txtDeger;
        private System.Windows.Forms.Label lblBirim;
        private System.Windows.Forms.TextBox txtBirim;
        private System.Windows.Forms.Label lblAltParametre;
        private System.Windows.Forms.TextBox txtAltParametre;
        private System.Windows.Forms.Button btnListeyeEkle;
        private System.Windows.Forms.GroupBox grpSepet;
        private System.Windows.Forms.ListBox lstOnizleme;
        private System.Windows.Forms.Button btnSepettenCikar;
        private System.Windows.Forms.Button btnSepetiTemizle;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.GroupBox grpKayitliTahliller;
        private System.Windows.Forms.DataGridView dgvTahliller;
        private System.Windows.Forms.Button btnTahlilSil;
        private System.Windows.Forms.Button btnYenile;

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
            this.grpGiris = new System.Windows.Forms.GroupBox();
            this.btnListeyeEkle = new System.Windows.Forms.Button();
            this.txtAltParametre = new System.Windows.Forms.TextBox();
            this.lblAltParametre = new System.Windows.Forms.Label();
            this.txtBirim = new System.Windows.Forms.TextBox();
            this.lblBirim = new System.Windows.Forms.Label();
            this.txtDeger = new System.Windows.Forms.TextBox();
            this.lblDeger = new System.Windows.Forms.Label();
            this.cmbTahlilTuru = new System.Windows.Forms.ComboBox();
            this.lblTahlilTuru = new System.Windows.Forms.Label();
            this.cmbKategoriFiltre = new System.Windows.Forms.ComboBox();
            this.lblKategori = new System.Windows.Forms.Label();
            this.dtpTahlilTarihi = new System.Windows.Forms.DateTimePicker();
            this.lblTarih = new System.Windows.Forms.Label();
            this.cmbHasta = new System.Windows.Forms.ComboBox();
            this.lblHasta = new System.Windows.Forms.Label();
            this.grpSepet = new System.Windows.Forms.GroupBox();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnSepetiTemizle = new System.Windows.Forms.Button();
            this.btnSepettenCikar = new System.Windows.Forms.Button();
            this.lstOnizleme = new System.Windows.Forms.ListBox();
            this.grpKayitliTahliller = new System.Windows.Forms.GroupBox();
            this.btnYenile = new System.Windows.Forms.Button();
            this.btnTahlilSil = new System.Windows.Forms.Button();
            this.dgvTahliller = new System.Windows.Forms.DataGridView();
            this.grpGiris.SuspendLayout();
            this.grpSepet.SuspendLayout();
            this.grpKayitliTahliller.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTahliller)).BeginInit();
            this.SuspendLayout();
            // 
            // grpGiris
            // 
            this.grpGiris.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpGiris.Controls.Add(this.btnListeyeEkle);
            this.grpGiris.Controls.Add(this.txtAltParametre);
            this.grpGiris.Controls.Add(this.lblAltParametre);
            this.grpGiris.Controls.Add(this.txtBirim);
            this.grpGiris.Controls.Add(this.lblBirim);
            this.grpGiris.Controls.Add(this.txtDeger);
            this.grpGiris.Controls.Add(this.lblDeger);
            this.grpGiris.Controls.Add(this.cmbTahlilTuru);
            this.grpGiris.Controls.Add(this.lblTahlilTuru);
            this.grpGiris.Controls.Add(this.cmbKategoriFiltre);
            this.grpGiris.Controls.Add(this.lblKategori);
            this.grpGiris.Controls.Add(this.dtpTahlilTarihi);
            this.grpGiris.Controls.Add(this.lblTarih);
            this.grpGiris.Controls.Add(this.cmbHasta);
            this.grpGiris.Controls.Add(this.lblHasta);
            this.grpGiris.Location = new System.Drawing.Point(14, 12);
            this.grpGiris.Name = "grpGiris";
            this.grpGiris.Size = new System.Drawing.Size(932, 140);
            this.grpGiris.TabIndex = 0;
            this.grpGiris.TabStop = false;
            this.grpGiris.Text = "Tahlil İsteği ve Sonuç Girişi (Çok Şekilli Değerlendirme)";
            // 
            // lblHasta
            // 
            this.lblHasta.AutoSize = true;
            this.lblHasta.Location = new System.Drawing.Point(16, 28);
            this.lblHasta.Name = "lblHasta";
            this.lblHasta.Size = new System.Drawing.Size(44, 17);
            this.lblHasta.TabIndex = 0;
            this.lblHasta.Text = "Hasta:";
            // 
            // cmbHasta
            // 
            this.cmbHasta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHasta.FormattingEnabled = true;
            this.cmbHasta.Location = new System.Drawing.Point(95, 25);
            this.cmbHasta.Name = "cmbHasta";
            this.cmbHasta.Size = new System.Drawing.Size(270, 24);
            this.cmbHasta.TabIndex = 1;
            this.cmbHasta.SelectedIndexChanged += new System.EventHandler(this.cmbHasta_SelectedIndexChanged);
            // 
            // lblTarih
            // 
            this.lblTarih.AutoSize = true;
            this.lblTarih.Location = new System.Drawing.Point(390, 28);
            this.lblTarih.Name = "lblTarih";
            this.lblTarih.Size = new System.Drawing.Size(80, 17);
            this.lblTarih.TabIndex = 2;
            this.lblTarih.Text = "Tahlil Tarihi:";
            // 
            // dtpTahlilTarihi
            // 
            this.dtpTahlilTarihi.CustomFormat = "dd.MM.yyyy HH:mm";
            this.dtpTahlilTarihi.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTahlilTarihi.Location = new System.Drawing.Point(480, 25);
            this.dtpTahlilTarihi.Name = "dtpTahlilTarihi";
            this.dtpTahlilTarihi.Size = new System.Drawing.Size(170, 23);
            this.dtpTahlilTarihi.TabIndex = 3;
            // 
            // lblKategori
            // 
            this.lblKategori.AutoSize = true;
            this.lblKategori.Location = new System.Drawing.Point(16, 65);
            this.lblKategori.Name = "lblKategori";
            this.lblKategori.Size = new System.Drawing.Size(60, 17);
            this.lblKategori.TabIndex = 4;
            this.lblKategori.Text = "Kategori:";
            // 
            // cmbKategoriFiltre
            // 
            this.cmbKategoriFiltre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKategoriFiltre.FormattingEnabled = true;
            this.cmbKategoriFiltre.Items.AddRange(new object[] { "Tümü", "Kan", "Idrar", "Hormon" });
            this.cmbKategoriFiltre.Location = new System.Drawing.Point(95, 62);
            this.cmbKategoriFiltre.Name = "cmbKategoriFiltre";
            this.cmbKategoriFiltre.Size = new System.Drawing.Size(120, 24);
            this.cmbKategoriFiltre.TabIndex = 5;
            this.cmbKategoriFiltre.SelectedIndexChanged += new System.EventHandler(this.cmbKategoriFiltre_SelectedIndexChanged);
            // 
            // lblTahlilTuru
            // 
            this.lblTahlilTuru.AutoSize = true;
            this.lblTahlilTuru.Location = new System.Drawing.Point(235, 65);
            this.lblTahlilTuru.Name = "lblTahlilTuru";
            this.lblTahlilTuru.Size = new System.Drawing.Size(76, 17);
            this.lblTahlilTuru.TabIndex = 6;
            this.lblTahlilTuru.Text = "Tahlil Türü:";
            // 
            // cmbTahlilTuru
            // 
            this.cmbTahlilTuru.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTahlilTuru.FormattingEnabled = true;
            this.cmbTahlilTuru.Location = new System.Drawing.Point(318, 62);
            this.cmbTahlilTuru.Name = "cmbTahlilTuru";
            this.cmbTahlilTuru.Size = new System.Drawing.Size(250, 24);
            this.cmbTahlilTuru.TabIndex = 7;
            this.cmbTahlilTuru.SelectedIndexChanged += new System.EventHandler(this.cmbTahlilTuru_SelectedIndexChanged);
            // 
            // lblAltParametre
            // 
            this.lblAltParametre.AutoSize = true;
            this.lblAltParametre.Location = new System.Drawing.Point(585, 65);
            this.lblAltParametre.Name = "lblAltParametre";
            this.lblAltParametre.Size = new System.Drawing.Size(95, 17);
            this.lblAltParametre.TabIndex = 8;
            this.lblAltParametre.Text = "Bileşen / Grup:";
            // 
            // txtAltParametre
            // 
            this.txtAltParametre.Location = new System.Drawing.Point(685, 62);
            this.txtAltParametre.Name = "txtAltParametre";
            this.txtAltParametre.Size = new System.Drawing.Size(225, 23);
            this.txtAltParametre.TabIndex = 9;
            // 
            // lblDeger
            // 
            this.lblDeger.AutoSize = true;
            this.lblDeger.Location = new System.Drawing.Point(16, 102);
            this.lblDeger.Name = "lblDeger";
            this.lblDeger.Size = new System.Drawing.Size(48, 17);
            this.lblDeger.TabIndex = 10;
            this.lblDeger.Text = "Sonuç:";
            // 
            // txtDeger
            // 
            this.txtDeger.Location = new System.Drawing.Point(95, 99);
            this.txtDeger.Name = "txtDeger";
            this.txtDeger.Size = new System.Drawing.Size(140, 23);
            this.txtDeger.TabIndex = 11;
            // 
            // lblBirim
            // 
            this.lblBirim.AutoSize = true;
            this.lblBirim.Location = new System.Drawing.Point(255, 102);
            this.lblBirim.Name = "lblBirim";
            this.lblBirim.Size = new System.Drawing.Size(42, 17);
            this.lblBirim.TabIndex = 12;
            this.lblBirim.Text = "Birim:";
            // 
            // txtBirim
            // 
            this.txtBirim.Location = new System.Drawing.Point(318, 99);
            this.txtBirim.Name = "txtBirim";
            this.txtBirim.Size = new System.Drawing.Size(130, 23);
            this.txtBirim.TabIndex = 13;
            // 
            // btnListeyeEkle
            // 
            this.btnListeyeEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.btnListeyeEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnListeyeEkle.ForeColor = System.Drawing.Color.White;
            this.btnListeyeEkle.Location = new System.Drawing.Point(480, 96);
            this.btnListeyeEkle.Name = "btnListeyeEkle";
            this.btnListeyeEkle.Size = new System.Drawing.Size(210, 30);
            this.btnListeyeEkle.TabIndex = 14;
            this.btnListeyeEkle.Text = "Değerlendir ve Sepete Ekle";
            this.btnListeyeEkle.UseVisualStyleBackColor = false;
            this.btnListeyeEkle.Click += new System.EventHandler(this.btnListeyeEkle_Click);
            // 
            // grpSepet
            // 
            this.grpSepet.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpSepet.Controls.Add(this.btnKaydet);
            this.grpSepet.Controls.Add(this.btnSepetiTemizle);
            this.grpSepet.Controls.Add(this.btnSepettenCikar);
            this.grpSepet.Controls.Add(this.lstOnizleme);
            this.grpSepet.Location = new System.Drawing.Point(14, 160);
            this.grpSepet.Name = "grpSepet";
            this.grpSepet.Size = new System.Drawing.Size(932, 175);
            this.grpSepet.TabIndex = 1;
            this.grpSepet.TabStop = false;
            this.grpSepet.Text = "Polimorfik Değerlendirme Sepeti (List<Tahlil>)";
            // 
            // lstOnizleme
            // 
            this.lstOnizleme.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lstOnizleme.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.lstOnizleme.FormattingEnabled = true;
            this.lstOnizleme.ItemHeight = 16;
            this.lstOnizleme.Location = new System.Drawing.Point(16, 24);
            this.lstOnizleme.Name = "lstOnizleme";
            this.lstOnizleme.Size = new System.Drawing.Size(900, 100);
            this.lstOnizleme.TabIndex = 0;
            // 
            // btnSepettenCikar
            // 
            this.btnSepettenCikar.Location = new System.Drawing.Point(16, 132);
            this.btnSepettenCikar.Name = "btnSepettenCikar";
            this.btnSepettenCikar.Size = new System.Drawing.Size(130, 30);
            this.btnSepettenCikar.TabIndex = 1;
            this.btnSepettenCikar.Text = "Seçileni Çıkar";
            this.btnSepettenCikar.UseVisualStyleBackColor = true;
            this.btnSepettenCikar.Click += new System.EventHandler(this.btnSepettenCikar_Click);
            // 
            // btnSepetiTemizle
            // 
            this.btnSepetiTemizle.Location = new System.Drawing.Point(156, 132);
            this.btnSepetiTemizle.Name = "btnSepetiTemizle";
            this.btnSepetiTemizle.Size = new System.Drawing.Size(120, 30);
            this.btnSepetiTemizle.TabIndex = 2;
            this.btnSepetiTemizle.Text = "Sepeti Temizle";
            this.btnSepetiTemizle.UseVisualStyleBackColor = true;
            this.btnSepetiTemizle.Click += new System.EventHandler(this.btnSepetiTemizle_Click);
            // 
            // btnKaydet
            // 
            this.btnKaydet.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnKaydet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKaydet.ForeColor = System.Drawing.Color.White;
            this.btnKaydet.Location = new System.Drawing.Point(686, 132);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(230, 30);
            this.btnKaydet.TabIndex = 3;
            this.btnKaydet.Text = "Tahlili Veritabanına Kaydet";
            this.btnKaydet.UseVisualStyleBackColor = false;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // grpKayitliTahliller
            // 
            this.grpKayitliTahliller.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpKayitliTahliller.Controls.Add(this.btnYenile);
            this.grpKayitliTahliller.Controls.Add(this.btnTahlilSil);
            this.grpKayitliTahliller.Controls.Add(this.dgvTahliller);
            this.grpKayitliTahliller.Location = new System.Drawing.Point(14, 344);
            this.grpKayitliTahliller.Name = "grpKayitliTahliller";
            this.grpKayitliTahliller.Size = new System.Drawing.Size(932, 240);
            this.grpKayitliTahliller.TabIndex = 2;
            this.grpKayitliTahliller.TabStop = false;
            this.grpKayitliTahliller.Text = "Kayıtlı Tahlil Oturumları";
            // 
            // dgvTahliller
            // 
            this.dgvTahliller.AllowUserToAddRows = false;
            this.dgvTahliller.AllowUserToDeleteRows = false;
            this.dgvTahliller.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTahliller.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTahliller.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTahliller.Location = new System.Drawing.Point(16, 24);
            this.dgvTahliller.MultiSelect = false;
            this.dgvTahliller.Name = "dgvTahliller";
            this.dgvTahliller.ReadOnly = true;
            this.dgvTahliller.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTahliller.Size = new System.Drawing.Size(900, 166);
            this.dgvTahliller.TabIndex = 0;
            // 
            // btnTahlilSil
            // 
            this.btnTahlilSil.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnTahlilSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.btnTahlilSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTahlilSil.ForeColor = System.Drawing.Color.White;
            this.btnTahlilSil.Location = new System.Drawing.Point(16, 198);
            this.btnTahlilSil.Name = "btnTahlilSil";
            this.btnTahlilSil.Size = new System.Drawing.Size(150, 30);
            this.btnTahlilSil.TabIndex = 1;
            this.btnTahlilSil.Text = "Seçili Tahlili Sil";
            this.btnTahlilSil.UseVisualStyleBackColor = false;
            this.btnTahlilSil.Click += new System.EventHandler(this.btnTahlilSil_Click);
            // 
            // btnYenile
            // 
            this.btnYenile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnYenile.Location = new System.Drawing.Point(176, 198);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(110, 30);
            this.btnYenile.TabIndex = 2;
            this.btnYenile.Text = "Yenile";
            this.btnYenile.UseVisualStyleBackColor = true;
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);
            // 
            // FrmSonucGiris
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(960, 600);
            this.Controls.Add(this.grpKayitliTahliller);
            this.Controls.Add(this.grpSepet);
            this.Controls.Add(this.grpGiris);
            this.MinimumSize = new System.Drawing.Size(860, 540);
            this.Name = "FrmSonucGiris";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Sonuç Giriş ve Çok Şekilli Değerlendirme";
            this.Load += new System.EventHandler(this.FrmSonucGiris_Load);
            this.grpGiris.ResumeLayout(false);
            this.grpGiris.PerformLayout();
            this.grpSepet.ResumeLayout(false);
            this.grpKayitliTahliller.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTahliller)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion
    }
}