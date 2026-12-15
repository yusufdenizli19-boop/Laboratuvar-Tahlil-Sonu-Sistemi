using System;
using System.Drawing;
using System.Windows.Forms;
using LabSistemi.DataAccess;

namespace WindowsFormsApp1
{
    public partial class FrmAnaMenu : Form
    {
        public FrmAnaMenu()
        {
            InitializeComponent();
        }

        private void FrmAnaMenu_Load(object sender, EventArgs e)
        {
            BaglantiDurumunuGuncelle();
        }

        private void BaglantiDurumunuGuncelle()
        {
            using (var db = new VeriTabani())
            {
                string hata;
                if (db.BaglantiTestEt(out hata))
                {
                    lblDbDurum.ForeColor = Color.DarkGreen;
                    lblDbDurum.Text = "SQL Server bağlantısı hazır (LaboratuvarDB).";
                }
                else
                {
                    lblDbDurum.ForeColor = Color.DarkRed;
                    lblDbDurum.Text = "SQL Server bağlantısı kurulamadı (Database\\LaboratuvarDB.sql çalıştırın).";
                }
            }
        }

        private void btnHastaYonetimi_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmHastaYonetimi())
            {
                frm.ShowDialog(this);
            }
        }

        private void btnReferansTanim_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmReferansTanim())
            {
                frm.ShowDialog(this);
            }
        }

        private void btnSonucGiris_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmSonucGiris())
            {
                frm.ShowDialog(this);
            }
        }

        private void btnRaporlar_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmRaporVeKarsilastirma())
            {
                frm.ShowDialog(this);
            }
        }

        private void btnDbTest_Click(object sender, EventArgs e)
        {
            using (var db = new VeriTabani())
            {
                string hata;
                if (db.BaglantiTestEt(out hata))
                {
                    lblDbDurum.ForeColor = Color.DarkGreen;
                    lblDbDurum.Text = "SQL Server bağlantısı başarılı (LaboratuvarDB).";
                    MessageBox.Show("LaboratuvarDB veritabanına bağlantı başarılı.", "Bağlantı Testi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    lblDbDurum.ForeColor = Color.DarkRed;
                    lblDbDurum.Text = "SQL Server bağlantısı başarısız.";
                    MessageBox.Show("Veritabanı bağlantısı kurulamadı:\n" + hata +
                        "\n\nNot: App.config içindeki 'LabDB' bağlantı dizesini kontrol edin ve Database\\LaboratuvarDB.sql dosyasını çalıştırın.",
                        "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}
