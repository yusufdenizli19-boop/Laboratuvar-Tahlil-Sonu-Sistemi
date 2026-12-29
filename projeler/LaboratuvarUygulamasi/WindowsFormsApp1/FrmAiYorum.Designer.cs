namespace WindowsFormsApp1
{
    partial class FrmAiYorum
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblKaynak;
        private System.Windows.Forms.Panel pnlApi;
        private System.Windows.Forms.Label lblApi;
        private System.Windows.Forms.TextBox txtApiKey;
        private System.Windows.Forms.Button btnApiKaydet;
        private System.Windows.Forms.TextBox txtYorum;
        private System.Windows.Forms.GroupBox grpTaslakNot;
        private System.Windows.Forms.TextBox txtTaslakNot;
        private System.Windows.Forms.Panel pnlAlt;
        private System.Windows.Forms.Button btnNotuAktar;
        private System.Windows.Forms.Button btnApiAyar;
        private System.Windows.Forms.Button btnKapat;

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
            this.lblKaynak = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.pnlApi = new System.Windows.Forms.Panel();
            this.btnApiKaydet = new System.Windows.Forms.Button();
            this.txtApiKey = new System.Windows.Forms.TextBox();
            this.lblApi = new System.Windows.Forms.Label();
            this.txtYorum = new System.Windows.Forms.TextBox();
            this.grpTaslakNot = new System.Windows.Forms.GroupBox();
            this.txtTaslakNot = new System.Windows.Forms.TextBox();
            this.pnlAlt = new System.Windows.Forms.Panel();
            this.btnKapat = new System.Windows.Forms.Button();
            this.btnApiAyar = new System.Windows.Forms.Button();
            this.btnNotuAktar = new System.Windows.Forms.Button();
            this.pnlUst.SuspendLayout();
            this.pnlApi.SuspendLayout();
            this.grpTaslakNot.SuspendLayout();
            this.pnlAlt.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlUst
            // 
            this.pnlUst.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.pnlUst.Controls.Add(this.lblKaynak);
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Padding = new System.Windows.Forms.Padding(16, 12, 16, 10);
            this.pnlUst.Size = new System.Drawing.Size(780, 74);
            this.pnlUst.TabIndex = 0;
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(16, 10);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(260, 25);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Yapay Zekâ Tahlil Değerlendirmesi";
            // 
            // lblKaynak
            // 
            this.lblKaynak.AutoSize = true;
            this.lblKaynak.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKaynak.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.lblKaynak.Location = new System.Drawing.Point(18, 42);
            this.lblKaynak.Name = "lblKaynak";
            this.lblKaynak.Size = new System.Drawing.Size(120, 15);
            this.lblKaynak.TabIndex = 1;
            this.lblKaynak.Text = "Analiz hazırlanıyor...";
            // 
            // pnlApi
            // 
            this.pnlApi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.pnlApi.Controls.Add(this.btnApiKaydet);
            this.pnlApi.Controls.Add(this.txtApiKey);
            this.pnlApi.Controls.Add(this.lblApi);
            this.pnlApi.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlApi.Location = new System.Drawing.Point(0, 74);
            this.pnlApi.Name = "pnlApi";
            this.pnlApi.Padding = new System.Windows.Forms.Padding(16, 8, 16, 8);
            this.pnlApi.Size = new System.Drawing.Size(780, 46);
            this.pnlApi.TabIndex = 1;
            this.pnlApi.Visible = false;
            // 
            // lblApi
            // 
            this.lblApi.AutoSize = true;
            this.lblApi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblApi.Location = new System.Drawing.Point(16, 14);
            this.lblApi.Name = "lblApi";
            this.lblApi.Size = new System.Drawing.Size(122, 15);
            this.lblApi.TabIndex = 0;
            this.lblApi.Text = "Gemini API Anahtarı:";
            // 
            // txtApiKey
            // 
            this.txtApiKey.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtApiKey.Location = new System.Drawing.Point(148, 11);
            this.txtApiKey.Name = "txtApiKey";
            this.txtApiKey.PasswordChar = '●';
            this.txtApiKey.Size = new System.Drawing.Size(442, 23);
            this.txtApiKey.TabIndex = 1;
            // 
            // btnApiKaydet
            // 
            this.btnApiKaydet.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnApiKaydet.Location = new System.Drawing.Point(600, 9);
            this.btnApiKaydet.Name = "btnApiKaydet";
            this.btnApiKaydet.Size = new System.Drawing.Size(162, 28);
            this.btnApiKaydet.TabIndex = 2;
            this.btnApiKaydet.Text = "Kaydet ve Yeniden Yorumla";
            this.btnApiKaydet.UseVisualStyleBackColor = true;
            this.btnApiKaydet.Click += new System.EventHandler(this.btnApiKaydet_Click);
            // 
            // txtYorum
            // 
            this.txtYorum.BackColor = System.Drawing.Color.White;
            this.txtYorum.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtYorum.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtYorum.Location = new System.Drawing.Point(16, 134);
            this.txtYorum.Multiline = true;
            this.txtYorum.Name = "txtYorum";
            this.txtYorum.ReadOnly = true;
            this.txtYorum.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtYorum.Size = new System.Drawing.Size(748, 280);
            this.txtYorum.TabIndex = 2;
            // 
            // grpTaslakNot
            // 
            this.grpTaslakNot.Controls.Add(this.txtTaslakNot);
            this.grpTaslakNot.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.grpTaslakNot.Location = new System.Drawing.Point(16, 424);
            this.grpTaslakNot.Name = "grpTaslakNot";
            this.grpTaslakNot.Padding = new System.Windows.Forms.Padding(10);
            this.grpTaslakNot.Size = new System.Drawing.Size(748, 78);
            this.grpTaslakNot.TabIndex = 3;
            this.grpTaslakNot.TabStop = false;
            this.grpTaslakNot.Text = "Önerilen Taslak Doktor Onay Notu (Düzenlenebilir)";
            // 
            // txtTaslakNot
            // 
            this.txtTaslakNot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTaslakNot.Location = new System.Drawing.Point(10, 22);
            this.txtTaslakNot.MaxLength = 240;
            this.txtTaslakNot.Multiline = true;
            this.txtTaslakNot.Name = "txtTaslakNot";
            this.txtTaslakNot.Size = new System.Drawing.Size(728, 46);
            this.txtTaslakNot.TabIndex = 0;
            // 
            // pnlAlt
            // 
            this.pnlAlt.BackColor = System.Drawing.Color.White;
            this.pnlAlt.Controls.Add(this.btnKapat);
            this.pnlAlt.Controls.Add(this.btnApiAyar);
            this.pnlAlt.Controls.Add(this.btnNotuAktar);
            this.pnlAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAlt.Location = new System.Drawing.Point(16, 502);
            this.pnlAlt.Name = "pnlAlt";
            this.pnlAlt.Size = new System.Drawing.Size(748, 52);
            this.pnlAlt.TabIndex = 4;
            // 
            // btnNotuAktar
            // 
            this.btnNotuAktar.Location = new System.Drawing.Point(0, 10);
            this.btnNotuAktar.Name = "btnNotuAktar";
            this.btnNotuAktar.Size = new System.Drawing.Size(195, 34);
            this.btnNotuAktar.TabIndex = 0;
            this.btnNotuAktar.Text = "Doktor Notuna Aktar";
            this.btnNotuAktar.UseVisualStyleBackColor = true;
            this.btnNotuAktar.Click += new System.EventHandler(this.btnNotuAktar_Click);
            // 
            // btnApiAyar
            // 
            this.btnApiAyar.Location = new System.Drawing.Point(205, 10);
            this.btnApiAyar.Name = "btnApiAyar";
            this.btnApiAyar.Size = new System.Drawing.Size(165, 34);
            this.btnApiAyar.TabIndex = 1;
            this.btnApiAyar.Text = "Gemini API Anahtarı";
            this.btnApiAyar.UseVisualStyleBackColor = true;
            this.btnApiAyar.Click += new System.EventHandler(this.btnApiAyar_Click);
            // 
            // btnKapat
            // 
            this.btnKapat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnKapat.Location = new System.Drawing.Point(638, 10);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(110, 34);
            this.btnKapat.TabIndex = 2;
            this.btnKapat.Text = "Kapat";
            this.btnKapat.UseVisualStyleBackColor = true;
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);
            // 
            // FrmAiYorum
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(780, 566);
            this.Controls.Add(this.txtYorum);
            this.Controls.Add(this.grpTaslakNot);
            this.Controls.Add(this.pnlAlt);
            this.Controls.Add(this.pnlApi);
            this.Controls.Add(this.pnlUst);
            this.MinimumSize = new System.Drawing.Size(620, 440);
            this.Name = "FrmAiYorum";
            this.Padding = new System.Windows.Forms.Padding(16, 0, 16, 12);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "AI Tahlil Asistanı";
            this.Load += new System.EventHandler(this.FrmAiYorum_Load);
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.pnlApi.ResumeLayout(false);
            this.pnlApi.PerformLayout();
            this.grpTaslakNot.ResumeLayout(false);
            this.grpTaslakNot.PerformLayout();
            this.pnlAlt.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}
