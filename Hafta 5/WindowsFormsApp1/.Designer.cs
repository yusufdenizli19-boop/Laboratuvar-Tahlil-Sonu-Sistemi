namespace WindowsFormsApp1
{
    partial class FrmAnaMenu
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Label lblAkisBilgi;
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblAltBaslik = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblAkisBilgi = new System.Windows.Forms.Label();
            this.btnHastaYonetimi = new System.Windows.Forms.Button();
            this.btnReferansTanim = new System.Windows.Forms.Button();
            this.btnSonucGiris = new System.Windows.Forms.Button();
            this.btnRaporlar = new System.Windows.Forms.Button();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnDbTest = new System.Windows.Forms.Button();
            this.lblDbDurum = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.pnlHeader.Controls.Add(this.lblAltBaslik);
            this.pnlHeader.Controls.Add(this.lblBaslik);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(700, 92);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(24, 18);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(375, 30);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Laboratuvar Tahlil Sonuç Sistemi";
            // 
            // lblAltBaslik
            // 
            this.lblAltBaslik.AutoSize = true;
            this.lblAltBaslik.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblAltBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(242)))), ((int)(((byte)(253)))));
            this.lblAltBaslik.Location = new System.Drawing.Point(26, 54);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new System.Drawing.Size(420, 17);
            this.lblAltBaslik.TabIndex = 1;
            this.lblAltBaslik.Text = "Proje 19 · MUSTAFA YUSUF DENİZLİ (363425026) · NYP (Hafta 1-5)";
            // 
            // lblAkisBilgi
            // 
            this.lblAkisBilgi.AutoSize = true;
            this.lblAkisBilgi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblAkisBilgi.ForeColor = System.Drawing.Color.DimGray;
            this.lblAkisBilgi.Location = new System.Drawing.Point(26, 108);
            this.lblAkisBilgi.Name = "lblAkisBilgi";
            this.lblAkisBilgi.Size = new System.Drawing.Size(490, 15);
            this.lblAkisBilgi.TabIndex = 1;
            this.lblAkisBilgi.Text = "Sistem Akışı: 1. Hasta Kaydı  →  2. Referans / Tahlil Tanımı  →  3. Sonuç Girişi  →  4. Rapor & Onay";
            // 
            // btnHastaYonetimi
            // 
            this.btnHastaYonetimi.BackColor = System.Drawing.Color.White;
            this.btnHastaYonetimi.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.btnHastaYonetimi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHastaYonetimi.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnHastaYonetimi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            this.btnHastaYonetimi.Location = new System.Drawing.Point(28, 140);
            this.btnHastaYonetimi.Name = "btnHastaYonetimi";
            this.btnHastaYonetimi.Size = new System.Drawing.Size(305, 95);
            this.btnHastaYonetimi.TabIndex = 2;
            this.btnHastaYonetimi.Text = "1. Hasta Yönetimi\r\n(Ekle / Güncelle / Sil / Ara)";
            this.btnHastaYonetimi.UseVisualStyleBackColor = false;
            this.btnHastaYonetimi.Click += new System.EventHandler(this.btnHastaYonetimi_Click);
            // 
            // btnReferansTanim
            // 
            this.btnReferansTanim.BackColor = System.Drawing.Color.White;
            this.btnReferansTanim.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(121)))), ((int)(((byte)(107)))));
            this.btnReferansTanim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReferansTanim.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnReferansTanim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(105)))), ((int)(((byte)(92)))));
            this.btnReferansTanim.Location = new System.Drawing.Point(362, 140);
            this.btnReferansTanim.Name = "btnReferansTanim";
            this.btnReferansTanim.Size = new System.Drawing.Size(305, 95);
            this.btnReferansTanim.TabIndex = 3;
            this.btnReferansTanim.Text = "2. Referans ve Tahlil Türleri\r\n(Referans Aralıkları & 15+ Tanım)";
            this.btnReferansTanim.UseVisualStyleBackColor = false;
            this.btnReferansTanim.Click += new System.EventHandler(this.btnReferansTanim_Click);
            // 
            // btnSonucGiris
            // 
            this.btnSonucGiris.BackColor = System.Drawing.Color.White;
            this.btnSonucGiris.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(106)))), ((int)(((byte)(27)))), ((int)(((byte)(154)))));
            this.btnSonucGiris.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSonucGiris.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSonucGiris.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(106)))), ((int)(((byte)(27)))), ((int)(((byte)(154)))));
            this.btnSonucGiris.Location = new System.Drawing.Point(28, 255);
            this.btnSonucGiris.Name = "btnSonucGiris";
            this.btnSonucGiris.Size = new System.Drawing.Size(305, 95);
            this.btnSonucGiris.TabIndex = 4;
            this.btnSonucGiris.Text = "3. Sonuç Girişi (Laborant)\r\n(Kan / İdrar / Hormon Polimorfizm)";
            this.btnSonucGiris.UseVisualStyleBackColor = false;
            this.btnSonucGiris.Click += new System.EventHandler(this.btnSonucGiris_Click);
            // 
            // btnRaporlar
            // 
            this.btnRaporlar.BackColor = System.Drawing.Color.White;
            this.btnRaporlar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(81)))), ((int)(((byte)(0)))));
            this.btnRaporlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRaporlar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnRaporlar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(81)))), ((int)(((byte)(0)))));
            this.btnRaporlar.Location = new System.Drawing.Point(362, 255);
            this.btnRaporlar.Name = "btnRaporlar";
            this.btnRaporlar.Size = new System.Drawing.Size(305, 95);
            this.btnRaporlar.TabIndex = 5;
            this.btnRaporlar.Text = "4. Rapor, Karşılaştırma & Onay\r\n(Filtre, Fark -, Günlük, Log)";
            this.btnRaporlar.UseVisualStyleBackColor = false;
            this.btnRaporlar.Click += new System.EventHandler(this.btnRaporlar_Click);
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlFooter.Controls.Add(this.btnDbTest);
            this.pnlFooter.Controls.Add(this.lblDbDurum);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 382);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(700, 48);
            this.pnlFooter.TabIndex = 6;
            // 
            // lblDbDurum
            // 
            this.lblDbDurum.AutoSize = true;
            this.lblDbDurum.Location = new System.Drawing.Point(24, 16);
            this.lblDbDurum.Name = "lblDbDurum";
            this.lblDbDurum.Size = new System.Drawing.Size(170, 15);
            this.lblDbDurum.TabIndex = 0;
            this.lblDbDurum.Text = "Veritabanı durumu kontrol ediliyor...";
            // 
            // btnDbTest
            // 
            this.btnDbTest.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDbTest.Location = new System.Drawing.Point(542, 10);
            this.btnDbTest.Name = "btnDbTest";
            this.btnDbTest.Size = new System.Drawing.Size(134, 28);
            this.btnDbTest.TabIndex = 1;
            this.btnDbTest.Text = "Bağlantıyı Test Et";
            this.btnDbTest.UseVisualStyleBackColor = true;
            this.btnDbTest.Click += new System.EventHandler(this.btnDbTest_Click);
            // 
            // FrmAnaMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(700, 430);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.btnRaporlar);
            this.Controls.Add(this.btnSonucGiris);
            this.Controls.Add(this.btnReferansTanim);
            this.Controls.Add(this.btnHastaYonetimi);
            this.Controls.Add(this.lblAkisBilgi);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmAnaMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Laboratuvar Tahlil Sonuç Sistemi - Ana Menü";
            this.Load += new System.EventHandler(this.FrmAnaMenu_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}
