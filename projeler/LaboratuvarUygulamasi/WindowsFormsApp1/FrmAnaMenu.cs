using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LabSistemi.DataAccess;
using LabSistemi.Models;

namespace WindowsFormsApp1
{
    public partial class FrmAnaMenu : Form
    {
        private readonly string _rol;
        private readonly string _kullaniciAdi;

        public bool CikisYapildi { get; private set; }
        public event EventHandler<string> ModulSecildi;
        public event EventHandler CikisIstendi;

        public void SidebarGizle()
        {
            pnlSidebar.Visible = false;
        }

        public FrmAnaMenu() : this("Doktor", "Dr. Yetkili", null)
        {
        }

        public FrmAnaMenu(string rol, string kullaniciAdi, Hasta girisYapanHasta)
        {
            _rol = string.IsNullOrWhiteSpace(rol) ? "Doktor" : rol;
            _kullaniciAdi = string.IsNullOrWhiteSpace(kullaniciAdi) ? "Yetkili" : kullaniciAdi;
            InitializeComponent();
        }

        private void FrmAnaMenu_Load(object sender, EventArgs e)
        {
            TemaYardimcisi.EkranaSigdir(this, 1020, 620);

            lblRolRozet.Text = _rol.ToUpperInvariant();
            lblKullaniciBilgi.Text = $"Yetkili: {_kullaniciAdi}\r\nOturum: Aktif";
            lblHosgeldin.Text = _rol == "Doktor" ? "Doktor Kontrol Paneli" : "Laborant Kontrol Paneli";

            if (_rol == "Laborant")
            {
                lblYetkiAciklama.Text = "• Hasta kaydı & güncelleme\r\n• Tahlil ve referans yönetimi\r\n• Cihaz / ölçüm sonuç girişi\r\n• Ön değerlendirme ve liste";
            }

            BaglantiVeOzetGuncelle();
        }

        private void BaglantiVeOzetGuncelle()
        {
            using (var db = new VeriTabani())
            {
                string hata;
                if (db.BaglantiTestEt(out hata))
                {
                    lblDbDurum.ForeColor = Color.FromArgb(22, 101, 52);
                    lblDbDurum.Text = "SQL Server bağlantısı hazır (LaboratuvarDB).";

                    try
                    {
                        DataTable dtHasta = db.HastalariGetir();
                        DataTable dtTahliller = db.TahlilleriListele();
                        DataTable dtAnormal = db.SonuclariFiltrele("", "Tümü", null, null, true);

                        int bekleyen = dtTahliller.AsEnumerable()
                            .Count(r => !Convert.ToBoolean(r["OnayDurumu"]));

                        lblKpiHasta.Text = dtHasta.Rows.Count.ToString();
                        lblKpiBekleyen.Text = bekleyen.ToString();
                        lblKpiAnormal.Text = dtAnormal.Rows.Count.ToString();
                    }
                    catch
                    {
                        lblKpiHasta.Text = "0";
                        lblKpiBekleyen.Text = "0";
                        lblKpiAnormal.Text = "0";
                    }
                }
                else
                {
                    lblDbDurum.ForeColor = TemaYardimcisi.KirmiziAna;
                    lblDbDurum.Text = "SQL Server bağlantısı kurulamadı (Database\\LaboratuvarDB.sql çalıştırın).";
                    lblKpiHasta.Text = "-";
                    lblKpiBekleyen.Text = "-";
                    lblKpiAnormal.Text = "-";
                }
            }
        }

        private void btnHastaYonetimi_Click(object sender, EventArgs e)
        {
            if (!TopLevel) { ModulSecildi?.Invoke(this, "Hasta"); return; }
            using (var frm = new FrmHastaYonetimi()) { frm.ShowDialog(this); }
            BaglantiVeOzetGuncelle();
        }

        private void btnReferansTanim_Click(object sender, EventArgs e)
        {
            if (!TopLevel) { ModulSecildi?.Invoke(this, "Referans"); return; }
            using (var frm = new FrmReferansTanim()) { frm.ShowDialog(this); }
            BaglantiVeOzetGuncelle();
        }

        private void btnSonucGiris_Click(object sender, EventArgs e)
        {
            if (!TopLevel) { ModulSecildi?.Invoke(this, "Sonuc"); return; }
            using (var frm = new FrmSonucGiris()) { frm.ShowDialog(this); }
            BaglantiVeOzetGuncelle();
        }

        private void btnRaporlar_Click(object sender, EventArgs e)
        {
            if (!TopLevel) { ModulSecildi?.Invoke(this, "Rapor"); return; }
            using (var frm = new FrmRaporVeKarsilastirma()) { frm.ShowDialog(this); }
            BaglantiVeOzetGuncelle();
        }

        private void btnDbTest_Click(object sender, EventArgs e)
        {
            BaglantiVeOzetGuncelle();
            using (var db = new VeriTabani())
            {
                string hata;
                if (db.BaglantiTestEt(out hata))
                {
                    MessageBox.Show("LaboratuvarDB veritabanına bağlantı başarılı.", "Bağlantı Testi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Veritabanı bağlantısı kurulamadı:\n" + hata +
                        "\n\nNot: App.config içindeki 'LabDB' bağlantı dizesini kontrol edin ve Database\\LaboratuvarDB.sql dosyasını çalıştırın.",
                        "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnCikisYap_Click(object sender, EventArgs e)
        {
            CikisYapildi = true;
            if (!TopLevel)
            {
                CikisIstendi?.Invoke(this, EventArgs.Empty);
                return;
            }
            Close();
        }
    }
}
