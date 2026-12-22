namespace WindowsFormsApp1
{
    partial class FrmHastaYonetimi
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox grpHastaBilgi;
        private System.Windows.Forms.Label lblTC;
        private System.Windows.Forms.TextBox txtTC;
        private System.Windows.Forms.Label lblAdSoyad;
        private System.Windows.Forms.TextBox txtAdSoyad;
        private System.Windows.Forms.Label lblDogumTarihi;
        private System.Windows.Forms.DateTimePicker dtpDogumTarihi;
        private System.Windows.Forms.Label lblCinsiyet;
        private System.Windows.Forms.ComboBox cmbCinsiyet;
        private System.Windows.Forms.CheckBox chkHizliKayit;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Label lblArama;
        private System.Windows.Forms.TextBox txtArama;
        private System.Windows.Forms.Button btnYenile;
        private System.Windows.Forms.DataGridView dgvHastalar;
        private System.Windows.Forms.Label lblDurum;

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
            this.grpHastaBilgi = new System.Windows.Forms.GroupBox();
            this.chkHizliKayit = new System.Windows.Forms.CheckBox();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnEkle = new System.Windows.Forms.Button();
            this.cmbCinsiyet = new System.Windows.Forms.ComboBox();
            this.lblCinsiyet = new System.Windows.Forms.Label();
            this.dtpDogumTarihi = new System.Windows.Forms.DateTimePicker();
            this.lblDogumTarihi = new System.Windows.Forms.Label();
            this.txtAdSoyad = new System.Windows.Forms.TextBox();
            this.lblAdSoyad = new System.Windows.Forms.Label();
            this.txtTC = new System.Windows.Forms.TextBox();
            this.lblTC = new System.Windows.Forms.Label();
            this.lblArama = new System.Windows.Forms.Label();
            this.txtArama = new System.Windows.Forms.TextBox();
            this.btnYenile = new System.Windows.Forms.Button();
            this.dgvHastalar = new System.Windows.Forms.DataGridView();
            this.lblDurum = new System.Windows.Forms.Label();
            this.grpHastaBilgi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHastalar)).BeginInit();
            this.SuspendLayout();
            // 
            // grpHastaBilgi
            // 
            this.grpHastaBilgi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpHastaBilgi.Controls.Add(this.chkHizliKayit);
            this.grpHastaBilgi.Controls.Add(this.btnTemizle);
            this.grpHastaBilgi.Controls.Add(this.btnSil);
            this.grpHastaBilgi.Controls.Add(this.btnGuncelle);
            this.grpHastaBilgi.Controls.Add(this.btnEkle);
            this.grpHastaBilgi.Controls.Add(this.cmbCinsiyet);
            this.grpHastaBilgi.Controls.Add(this.lblCinsiyet);
            this.grpHastaBilgi.Controls.Add(this.dtpDogumTarihi);
            this.grpHastaBilgi.Controls.Add(this.lblDogumTarihi);
            this.grpHastaBilgi.Controls.Add(this.txtAdSoyad);
            this.grpHastaBilgi.Controls.Add(this.lblAdSoyad);
            this.grpHastaBilgi.Controls.Add(this.txtTC);
            this.grpHastaBilgi.Controls.Add(this.lblTC);
            this.grpHastaBilgi.Location = new System.Drawing.Point(16, 14);
            this.grpHastaBilgi.Name = "grpHastaBilgi";
            this.grpHastaBilgi.Size = new System.Drawing.Size(868, 152);
            this.grpHastaBilgi.TabIndex = 0;
            this.grpHastaBilgi.TabStop = false;
            this.grpHastaBilgi.Text = "Hasta Kayıt ve Güncelleme";
            // 
            // lblTC
            // 
            this.lblTC.AutoSize = true;
            this.lblTC.Location = new System.Drawing.Point(18, 30);
            this.lblTC.Name = "lblTC";
            this.lblTC.Size = new System.Drawing.Size(90, 17);
            this.lblTC.TabIndex = 0;
            this.lblTC.Text = "TC Kimlik No:";
            // 
            // txtTC
            // 
            this.txtTC.Location = new System.Drawing.Point(125, 27);
            this.txtTC.MaxLength = 11;
            this.txtTC.Name = "txtTC";
            this.txtTC.Size = new System.Drawing.Size(170, 23);
            this.txtTC.TabIndex = 1;
            // 
            // lblAdSoyad
            // 
            this.lblAdSoyad.AutoSize = true;
            this.lblAdSoyad.Location = new System.Drawing.Point(320, 30);
            this.lblAdSoyad.Name = "lblAdSoyad";
            this.lblAdSoyad.Size = new System.Drawing.Size(68, 17);
            this.lblAdSoyad.TabIndex = 2;
            this.lblAdSoyad.Text = "Ad Soyad:";
            // 
            // txtAdSoyad
            // 
            this.txtAdSoyad.Location = new System.Drawing.Point(405, 27);
            this.txtAdSoyad.Name = "txtAdSoyad";
            this.txtAdSoyad.Size = new System.Drawing.Size(230, 23);
            this.txtAdSoyad.TabIndex = 3;
            // 
            // lblDogumTarihi
            // 
            this.lblDogumTarihi.AutoSize = true;
            this.lblDogumTarihi.Location = new System.Drawing.Point(18, 68);
            this.lblDogumTarihi.Name = "lblDogumTarihi";
            this.lblDogumTarihi.Size = new System.Drawing.Size(96, 17);
            this.lblDogumTarihi.TabIndex = 4;
            this.lblDogumTarihi.Text = "Doğum Tarihi:";
            // 
            // dtpDogumTarihi
            // 
            this.dtpDogumTarihi.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDogumTarihi.Location = new System.Drawing.Point(125, 64);
            this.dtpDogumTarihi.Name = "dtpDogumTarihi";
            this.dtpDogumTarihi.Size = new System.Drawing.Size(170, 23);
            this.dtpDogumTarihi.TabIndex = 5;
            this.dtpDogumTarihi.Value = new System.DateTime(1995, 1, 1, 0, 0, 0, 0);
            // 
            // lblCinsiyet
            // 
            this.lblCinsiyet.AutoSize = true;
            this.lblCinsiyet.Location = new System.Drawing.Point(320, 68);
            this.lblCinsiyet.Name = "lblCinsiyet";
            this.lblCinsiyet.Size = new System.Drawing.Size(58, 17);
            this.lblCinsiyet.TabIndex = 6;
            this.lblCinsiyet.Text = "Cinsiyet:";
            // 
            // cmbCinsiyet
            // 
            this.cmbCinsiyet.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCinsiyet.FormattingEnabled = true;
            this.cmbCinsiyet.Items.AddRange(new object[] { "Erkek", "Kadın", "Genel" });
            this.cmbCinsiyet.Location = new System.Drawing.Point(405, 64);
            this.cmbCinsiyet.Name = "cmbCinsiyet";
            this.cmbCinsiyet.Size = new System.Drawing.Size(140, 24);
            this.cmbCinsiyet.TabIndex = 7;
            // 
            // chkHizliKayit
            // 
            this.chkHizliKayit.AutoSize = true;
            this.chkHizliKayit.Location = new System.Drawing.Point(565, 67);
            this.chkHizliKayit.Name = "chkHizliKayit";
            this.chkHizliKayit.Size = new System.Drawing.Size(215, 21);
            this.chkHizliKayit.TabIndex = 8;
            this.chkHizliKayit.Text = "Hızlı Kayıt (Sadece Ad + TC)";
            this.chkHizliKayit.UseVisualStyleBackColor = true;
            this.chkHizliKayit.CheckedChanged += new System.EventHandler(this.chkHizliKayit_CheckedChanged);
            // 
            // btnEkle
            // 
            this.btnEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.btnEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEkle.ForeColor = System.Drawing.Color.White;
            this.btnEkle.Location = new System.Drawing.Point(125, 104);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(120, 32);
            this.btnEkle.TabIndex = 9;
            this.btnEkle.Text = "Hasta Ekle";
            this.btnEkle.UseVisualStyleBackColor = false;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnGuncelle.Location = new System.Drawing.Point(255, 104);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(120, 32);
            this.btnGuncelle.TabIndex = 10;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnSil
            // 
            this.btnSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.Location = new System.Drawing.Point(385, 104);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(110, 32);
            this.btnSil.TabIndex = 11;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnTemizle
            // 
            this.btnTemizle.Location = new System.Drawing.Point(505, 104);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(110, 32);
            this.btnTemizle.TabIndex = 12;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.UseVisualStyleBackColor = true;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            // 
            // lblArama
            // 
            this.lblArama.AutoSize = true;
            this.lblArama.Location = new System.Drawing.Point(16, 180);
            this.lblArama.Name = "lblArama";
            this.lblArama.Size = new System.Drawing.Size(134, 17);
            this.lblArama.TabIndex = 1;
            this.lblArama.Text = "Hasta Ara (Ad / TC):";
            // 
            // txtArama
            // 
            this.txtArama.Location = new System.Drawing.Point(158, 177);
            this.txtArama.Name = "txtArama";
            this.txtArama.Size = new System.Drawing.Size(260, 23);
            this.txtArama.TabIndex = 2;
            this.txtArama.TextChanged += new System.EventHandler(this.txtArama_TextChanged);
            // 
            // btnYenile
            // 
            this.btnYenile.Location = new System.Drawing.Point(430, 175);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(100, 27);
            this.btnYenile.TabIndex = 3;
            this.btnYenile.Text = "Listeyi Yenile";
            this.btnYenile.UseVisualStyleBackColor = true;
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);
            // 
            // dgvHastalar
            // 
            this.dgvHastalar.AllowUserToAddRows = false;
            this.dgvHastalar.AllowUserToDeleteRows = false;
            this.dgvHastalar.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvHastalar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHastalar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHastalar.Location = new System.Drawing.Point(16, 212);
            this.dgvHastalar.MultiSelect = false;
            this.dgvHastalar.Name = "dgvHastalar";
            this.dgvHastalar.ReadOnly = true;
            this.dgvHastalar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHastalar.Size = new System.Drawing.Size(868, 280);
            this.dgvHastalar.TabIndex = 4;
            this.dgvHastalar.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHastalar_CellClick);
            // 
            // lblDurum
            // 
            this.lblDurum.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblDurum.AutoSize = true;
            this.lblDurum.Location = new System.Drawing.Point(16, 502);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(90, 17);
            this.lblDurum.TabIndex = 5;
            this.lblDurum.Text = "Kayıt sayısı: 0";
            // 
            // FrmHastaYonetimi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(900, 530);
            this.Controls.Add(this.lblDurum);
            this.Controls.Add(this.dgvHastalar);
            this.Controls.Add(this.btnYenile);
            this.Controls.Add(this.txtArama);
            this.Controls.Add(this.lblArama);
            this.Controls.Add(this.grpHastaBilgi);
            this.MinimumSize = new System.Drawing.Size(780, 450);
            this.Name = "FrmHastaYonetimi";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Hasta Yönetimi (CRUD & Listeleme)";
            this.Load += new System.EventHandler(this.FrmHastaYonetimi_Load);
            this.grpHastaBilgi.ResumeLayout(false);
            this.grpHastaBilgi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHastalar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}