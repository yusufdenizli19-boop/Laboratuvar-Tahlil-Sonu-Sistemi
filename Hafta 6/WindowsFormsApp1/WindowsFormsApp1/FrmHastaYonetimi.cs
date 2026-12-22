using System;
using System.Data;
using System.Windows.Forms;
using LabSistemi.DataAccess;
using LabSistemi.Models;

namespace WindowsFormsApp1
{
    public partial class FrmHastaYonetimi : Form
    {
        private int? _seciliHastaId;

        public FrmHastaYonetimi()
        {
            InitializeComponent();
        }

        private void FrmHastaYonetimi_Load(object sender, EventArgs e)
        {
            TemaYardimcisi.FormuTemala(this);
            TemaYardimcisi.EkranaSigdir(this, 960, 560);
            TemaYardimcisi.ButonBirincil(btnEkle);
            TemaYardimcisi.ButonIkincil(btnGuncelle);
            TemaYardimcisi.ButonKoyu(btnSil);
            TemaYardimcisi.ButonIkincil(btnTemizle);
            TemaYardimcisi.ButonIkincil(btnYenile);

            cmbCinsiyet.SelectedIndex = 0;
            ListeyiYukle();
        }

        private void ListeyiYukle()
        {
            try
            {
                using (var db = new VeriTabani())
                {
                    DataTable dt = db.HastalariGetir(txtArama.Text);
                    dgvHastalar.DataSource = dt;
                    lblDurum.Text = $"Toplam hasta: {dt.Rows.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hastalar yüklenirken hata oluştu:\n" + ex.Message,
                    "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Hasta FormdanHastaOlustur()
        {
            if (chkHizliKayit.Checked)
            {
                // Kurucu 1 (2 parametreli overload)
                return new Hasta(txtAdSoyad.Text, txtTC.Text);
            }

            // Kurucu 2 (4 parametreli overload)
            string cinsiyet = cmbCinsiyet.SelectedItem != null ? cmbCinsiyet.SelectedItem.ToString() : "Genel";
            return new Hasta(txtAdSoyad.Text, txtTC.Text, dtpDogumTarihi.Value, cinsiyet);
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                Hasta yeniHasta = FormdanHastaOlustur();
                using (var db = new VeriTabani())
                {
                    db.HastaEkle(yeniHasta);
                }

                MessageBox.Show("Hasta kaydı başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                FormuTemizle();
                ListeyiYukle();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hasta eklenemedi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (!_seciliHastaId.HasValue)
            {
                MessageBox.Show("Lütfen listeden güncellenecek hastayı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Hasta guncelHasta = FormdanHastaOlustur();
                guncelHasta.HastaID = _seciliHastaId.Value;

                using (var db = new VeriTabani())
                {
                    db.HastaGuncelle(guncelHasta);
                }

                MessageBox.Show("Hasta bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                FormuTemizle();
                ListeyiYukle();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (!_seciliHastaId.HasValue)
            {
                MessageBox.Show("Lütfen listeden silinecek hastayı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var onay = MessageBox.Show(
                "Seçili hasta ve bu hastaya ait tüm tahlil kayıtları silinecek. Onaylıyor musunuz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes) return;

            try
            {
                using (var db = new VeriTabani())
                {
                    db.HastaSil(_seciliHastaId.Value);
                }

                FormuTemizle();
                ListeyiYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme hatası:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }

        private void FormuTemizle()
        {
            _seciliHastaId = null;
            txtTC.Clear();
            txtAdSoyad.Clear();
            dtpDogumTarihi.Value = new DateTime(1995, 1, 1);
            cmbCinsiyet.SelectedIndex = 0;
            chkHizliKayit.Checked = false;
            dgvHastalar.ClearSelection();
        }

        private void dgvHastalar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvHastalar.Rows[e.RowIndex];
            _seciliHastaId = Convert.ToInt32(row.Cells["HastaID"].Value);
            txtTC.Text = Convert.ToString(row.Cells["TCKimlikNo"].Value);
            txtAdSoyad.Text = Convert.ToString(row.Cells["AdSoyad"].Value);

            if (row.Cells["DogumTarihi"].Value != DBNull.Value && row.Cells["DogumTarihi"].Value != null)
            {
                dtpDogumTarihi.Value = Convert.ToDateTime(row.Cells["DogumTarihi"].Value);
                chkHizliKayit.Checked = false;
            }
            else
            {
                chkHizliKayit.Checked = true;
            }

            string cins = Convert.ToString(row.Cells["Cinsiyet"].Value);
            int idx = cmbCinsiyet.Items.IndexOf(cins);
            cmbCinsiyet.SelectedIndex = idx >= 0 ? idx : 2;
        }

        private void chkHizliKayit_CheckedChanged(object sender, EventArgs e)
        {
            bool detayAktif = !chkHizliKayit.Checked;
            dtpDogumTarihi.Enabled = detayAktif;
            cmbCinsiyet.Enabled = detayAktif;
        }

        private void txtArama_TextChanged(object sender, EventArgs e)
        {
            ListeyiYukle();
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            ListeyiYukle();
        }
    }
}
