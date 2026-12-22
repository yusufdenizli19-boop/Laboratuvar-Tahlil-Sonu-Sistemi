namespace WindowsFormsApp1
{
    partial class FrmKabuk
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblMarka;
        private System.Windows.Forms.Label lblRolRozet;
        private System.Windows.Forms.Label lblKullanici;
        private System.Windows.Forms.FlowLayoutPanel flpMenu;
        private System.Windows.Forms.Button btnMenuPanel;
        private System.Windows.Forms.Button btnMenuHasta;
        private System.Windows.Forms.Button btnMenuReferans;
        private System.Windows.Forms.Button btnMenuSonuc;
        private System.Windows.Forms.Button btnMenuRapor;
        private System.Windows.Forms.Button btnCikis;
        private System.Windows.Forms.Panel pnlIcerik;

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
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnCikis = new System.Windows.Forms.Button();
            this.flpMenu = new System.Windows.Forms.FlowLayoutPanel();
            this.btnMenuPanel = new System.Windows.Forms.Button();
            this.btnMenuHasta = new System.Windows.Forms.Button();
            this.btnMenuReferans = new System.Windows.Forms.Button();
            this.btnMenuSonuc = new System.Windows.Forms.Button();
            this.btnMenuRapor = new System.Windows.Forms.Button();
            this.lblKullanici = new System.Windows.Forms.Label();
            this.lblRolRozet = new System.Windows.Forms.Label();
            this.lblMarka = new System.Windows.Forms.Label();
            this.pnlIcerik = new System.Windows.Forms.Panel();
            this.pnlSidebar.SuspendLayout();
            this.flpMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.pnlSidebar.Controls.Add(this.btnCikis);
            this.pnlSidebar.Controls.Add(this.flpMenu);
            this.pnlSidebar.Controls.Add(this.lblKullanici);
            this.pnlSidebar.Controls.Add(this.lblRolRozet);
            this.pnlSidebar.Controls.Add(this.lblMarka);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Padding = new System.Windows.Forms.Padding(16);
            this.pnlSidebar.Size = new System.Drawing.Size(260, 1041);
            this.pnlSidebar.TabIndex = 0;
            this.pnlSidebar.Visible = false;
            // 
            // lblMarka
            // 
            this.lblMarka.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblMarka.ForeColor = System.Drawing.Color.White;
            this.lblMarka.Location = new System.Drawing.Point(16, 20);
            this.lblMarka.Name = "lblMarka";
            this.lblMarka.Size = new System.Drawing.Size(228, 64);
            this.lblMarka.TabIndex = 0;
            this.lblMarka.Text = "LabTahlil\r\nKlinik Sistemi";
            // 
            // lblRolRozet
            // 
            this.lblRolRozet.AutoSize = true;
            this.lblRolRozet.BackColor = System.Drawing.Color.White;
            this.lblRolRozet.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblRolRozet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.lblRolRozet.Location = new System.Drawing.Point(18, 94);
            this.lblRolRozet.Name = "lblRolRozet";
            this.lblRolRozet.Padding = new System.Windows.Forms.Padding(8, 3, 8, 3);
            this.lblRolRozet.Size = new System.Drawing.Size(70, 21);
            this.lblRolRozet.TabIndex = 1;
            this.lblRolRozet.Text = "DOKTOR";
            // 
            // lblKullanici
            // 
            this.lblKullanici.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(29)))), ((int)(((byte)(29)))));
            this.lblKullanici.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblKullanici.ForeColor = System.Drawing.Color.White;
            this.lblKullanici.Location = new System.Drawing.Point(16, 126);
            this.lblKullanici.Name = "lblKullanici";
            this.lblKullanici.Padding = new System.Windows.Forms.Padding(10);
            this.lblKullanici.Size = new System.Drawing.Size(228, 56);
            this.lblKullanici.TabIndex = 2;
            this.lblKullanici.Text = "Dr. Yetkili";
            // 
            // flpMenu
            // 
            this.flpMenu.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flpMenu.Controls.Add(this.btnMenuPanel);
            this.flpMenu.Controls.Add(this.btnMenuHasta);
            this.flpMenu.Controls.Add(this.btnMenuReferans);
            this.flpMenu.Controls.Add(this.btnMenuSonuc);
            this.flpMenu.Controls.Add(this.btnMenuRapor);
            this.flpMenu.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpMenu.Location = new System.Drawing.Point(16, 200);
            this.flpMenu.Name = "flpMenu";
            this.flpMenu.Size = new System.Drawing.Size(228, 760);
            this.flpMenu.TabIndex = 3;
            this.flpMenu.WrapContents = false;
            // 
            // btnMenuPanel
            // 
            this.btnMenuPanel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuPanel.FlatAppearance.BorderSize = 0;
            this.btnMenuPanel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuPanel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnMenuPanel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnMenuPanel.Name = "btnMenuPanel";
            this.btnMenuPanel.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnMenuPanel.Size = new System.Drawing.Size(226, 44);
            this.btnMenuPanel.TabIndex = 0;
            this.btnMenuPanel.Text = "Kontrol Paneli";
            this.btnMenuPanel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMenuPanel.UseVisualStyleBackColor = false;
            this.btnMenuPanel.Click += new System.EventHandler(this.btnMenuPanel_Click);
            // 
            // btnMenuHasta
            // 
            this.btnMenuHasta.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuHasta.FlatAppearance.BorderSize = 0;
            this.btnMenuHasta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuHasta.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnMenuHasta.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnMenuHasta.Name = "btnMenuHasta";
            this.btnMenuHasta.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnMenuHasta.Size = new System.Drawing.Size(226, 44);
            this.btnMenuHasta.TabIndex = 1;
            this.btnMenuHasta.Text = "1. Hasta Yönetimi";
            this.btnMenuHasta.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMenuHasta.UseVisualStyleBackColor = false;
            this.btnMenuHasta.Click += new System.EventHandler(this.btnMenuHasta_Click);
            // 
            // btnMenuReferans
            // 
            this.btnMenuReferans.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuReferans.FlatAppearance.BorderSize = 0;
            this.btnMenuReferans.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuReferans.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnMenuReferans.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnMenuReferans.Name = "btnMenuReferans";
            this.btnMenuReferans.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnMenuReferans.Size = new System.Drawing.Size(226, 44);
            this.btnMenuReferans.TabIndex = 2;
            this.btnMenuReferans.Text = "2. Referans & Tahliller";
            this.btnMenuReferans.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMenuReferans.UseVisualStyleBackColor = false;
            this.btnMenuReferans.Click += new System.EventHandler(this.btnMenuReferans_Click);
            // 
            // btnMenuSonuc
            // 
            this.btnMenuSonuc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuSonuc.FlatAppearance.BorderSize = 0;
            this.btnMenuSonuc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuSonuc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnMenuSonuc.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnMenuSonuc.Name = "btnMenuSonuc";
            this.btnMenuSonuc.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnMenuSonuc.Size = new System.Drawing.Size(226, 44);
            this.btnMenuSonuc.TabIndex = 3;
            this.btnMenuSonuc.Text = "3. Sonuç Girişi";
            this.btnMenuSonuc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMenuSonuc.UseVisualStyleBackColor = false;
            this.btnMenuSonuc.Click += new System.EventHandler(this.btnMenuSonuc_Click);
            // 
            // btnMenuRapor
            // 
            this.btnMenuRapor.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMenuRapor.FlatAppearance.BorderSize = 0;
            this.btnMenuRapor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenuRapor.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnMenuRapor.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnMenuRapor.Name = "btnMenuRapor";
            this.btnMenuRapor.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnMenuRapor.Size = new System.Drawing.Size(226, 44);
            this.btnMenuRapor.TabIndex = 4;
            this.btnMenuRapor.Text = "4. Rapor & Onay";
            this.btnMenuRapor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMenuRapor.UseVisualStyleBackColor = false;
            this.btnMenuRapor.Click += new System.EventHandler(this.btnMenuRapor_Click);
            // 
            // btnCikis
            // 
            this.btnCikis.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCikis.BackColor = System.Drawing.Color.White;
            this.btnCikis.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCikis.FlatAppearance.BorderSize = 0;
            this.btnCikis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCikis.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCikis.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnCikis.Location = new System.Drawing.Point(16, 982);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(228, 40);
            this.btnCikis.TabIndex = 4;
            this.btnCikis.Text = "Hesap Değiştir / Çıkış";
            this.btnCikis.UseVisualStyleBackColor = false;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            // 
            // pnlIcerik
            // 
            this.pnlIcerik.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(248)))), ((int)(((byte)(248)))));
            this.pnlIcerik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlIcerik.Location = new System.Drawing.Point(260, 0);
            this.pnlIcerik.Name = "pnlIcerik";
            this.pnlIcerik.Size = new System.Drawing.Size(1644, 1041);
            this.pnlIcerik.TabIndex = 1;
            // 
            // FrmKabuk
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1904, 1041);
            this.Controls.Add(this.pnlIcerik);
            this.Controls.Add(this.pnlSidebar);
            this.MinimumSize = new System.Drawing.Size(960, 640);
            this.Name = "FrmKabuk";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Laboratuvar Tahlil Sonuç Sistemi";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmKabuk_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.flpMenu.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion
    }
}
