using System;
using System.Drawing;
using System.Windows.Forms;
using LabSistemi.Models;

namespace WindowsFormsApp1
{
    /// <summary>
    /// Tüm giriş, doktor, laborant ve hasta ekranlarını tek pencerede barındıran 1920x1080 ana uygulama kabuğu.
    /// </summary>
    public partial class FrmKabuk : Form
    {
        private string _aktifRol;
        private string _aktifKullanici;

        public FrmKabuk()
        {
            InitializeComponent();
        }

        private void FrmKabuk_Load(object sender, EventArgs e)
        {
            Rectangle alan = Screen.FromControl(this).WorkingArea;
            if (alan.Width >= 1920 && alan.Height >= 1040)
            {
                Size = new Size(1920, 1080);
            }
            WindowState = FormWindowState.Maximized;

            GirisEkraniniGoster();
        }

        private void GirisEkraniniGoster()
        {
            pnlSidebar.Visible = false;
            Text = "Giriş - Laboratuvar Tahlil Sonuç Sistemi";

            var frmGiris = new FrmGiris();
            frmGiris.GirisTamamlandi += (s, e) =>
            {
                if (frmGiris.KullaniciRolu == "Hasta" && frmGiris.GirisYapanHasta != null)
                {
                    HastaPortaliAc(frmGiris.GirisYapanHasta);
                }
                else
                {
                    DoktorPaneliAc(frmGiris.KullaniciRolu, frmGiris.KullaniciAdi);
                }
            };

            TemaYardimcisi.FormuPaneleGom(pnlIcerik, frmGiris);
        }

        private void HastaPortaliAc(Hasta hasta)
        {
            pnlSidebar.Visible = false;
            Text = $"Hasta Kişisel Sağlık Portalı - {hasta.AdSoyad}";

            var frmPortal = new FrmHastaPortali(hasta);
            frmPortal.CikisIstendi += (s, e) => GirisEkraniniGoster();
            TemaYardimcisi.FormuPaneleGom(pnlIcerik, frmPortal);
        }

        private void DoktorPaneliAc(string rol, string kullaniciAdi)
        {
            _aktifRol = string.IsNullOrWhiteSpace(rol) ? "Doktor" : rol;
            _aktifKullanici = string.IsNullOrWhiteSpace(kullaniciAdi) ? "Yetkili" : kullaniciAdi;

            lblRolRozet.Text = _aktifRol.ToUpperInvariant();
            lblKullanici.Text = $"Yetkili: {_aktifKullanici}\r\nOturum: Aktif";
            pnlSidebar.Visible = true;

            PaneliGoster();
        }

        private void AktifButonVurgula(Button aktif)
        {
            Button[] butonlar = { btnMenuPanel, btnMenuHasta, btnMenuReferans, btnMenuSonuc, btnMenuRapor };
            foreach (Button b in butonlar)
            {
                if (b == aktif)
                {
                    b.BackColor = Color.White;
                    b.ForeColor = TemaYardimcisi.KirmiziAna;
                }
                else
                {
                    b.BackColor = Color.FromArgb(127, 29, 29);
                    b.ForeColor = Color.White;
                }
            }
        }

        private void PaneliGoster()
        {
            AktifButonVurgula(btnMenuPanel);
            Text = $"{_aktifRol} Kontrol Paneli - Laboratuvar Tahlil Sonuç Sistemi";

            var frmPanel = new FrmAnaMenu(_aktifRol, _aktifKullanici, null);
            frmPanel.SidebarGizle();
            frmPanel.ModulSecildi += (s, modul) =>
            {
                switch (modul)
                {
                    case "Hasta": HastalariGoster(); break;
                    case "Referans": ReferanslariGoster(); break;
                    case "Sonuc": SonucGirisiGoster(); break;
                    case "Rapor": RaporlariGoster(); break;
                }
            };
            frmPanel.CikisIstendi += (s, e) => GirisEkraniniGoster();

            TemaYardimcisi.FormuPaneleGom(pnlIcerik, frmPanel);
        }

        private void HastalariGoster()
        {
            AktifButonVurgula(btnMenuHasta);
            Text = "Hasta Yönetimi - Laboratuvar Tahlil Sonuç Sistemi";
            TemaYardimcisi.FormuPaneleGom(pnlIcerik, new FrmHastaYonetimi());
        }

        private void ReferanslariGoster()
        {
            AktifButonVurgula(btnMenuReferans);
            Text = "Referans ve Tahlil Türleri - Laboratuvar Tahlil Sonuç Sistemi";
            TemaYardimcisi.FormuPaneleGom(pnlIcerik, new FrmReferansTanim());
        }

        private void SonucGirisiGoster()
        {
            AktifButonVurgula(btnMenuSonuc);
            Text = "Sonuç Girişi - Laboratuvar Tahlil Sonuç Sistemi";
            TemaYardimcisi.FormuPaneleGom(pnlIcerik, new FrmSonucGiris());
        }

        private void RaporlariGoster()
        {
            AktifButonVurgula(btnMenuRapor);
            Text = "Raporlama, Karşılaştırma ve Onay - Laboratuvar Tahlil Sonuç Sistemi";
            TemaYardimcisi.FormuPaneleGom(pnlIcerik, new FrmRaporVeKarsilastirma());
        }

        private void btnMenuPanel_Click(object sender, EventArgs e) => PaneliGoster();
        private void btnMenuHasta_Click(object sender, EventArgs e) => HastalariGoster();
        private void btnMenuReferans_Click(object sender, EventArgs e) => ReferanslariGoster();
        private void btnMenuSonuc_Click(object sender, EventArgs e) => SonucGirisiGoster();
        private void btnMenuRapor_Click(object sender, EventArgs e) => RaporlariGoster();
        private void btnCikis_Click(object sender, EventArgs e) => GirisEkraniniGoster();
    }
}
