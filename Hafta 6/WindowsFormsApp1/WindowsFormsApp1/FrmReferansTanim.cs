using System;
using System.Data;
using System.Windows.Forms;
using LabSistemi.DataAccess;
using LabSistemi.Models;

namespace WindowsFormsApp1
{
    public partial class FrmReferansTanim : Form
    {
        private int? _seciliReferansId;
        private int? _seciliTurId;

        public FrmReferansTanim()
        {
            InitializeComponent();
        }

        private void FrmReferansTanim_Load(object sender, EventArgs e)
        {
            TemaYardimcisi.FormuTemala(this);
            TemaYardimcisi.EkranaSigdir(this, 960, 580);
            TemaYardimcisi.ButonBirincil(btnRefEkle);
            TemaYardimcisi.ButonIkincil(btnRefGuncelle);
            TemaYardimcisi.ButonKoyu(btnRefSil);
            TemaYardimcisi.ButonIkincil(btnRefTemizle);
            TemaYardimcisi.ButonBirincil(btnTurEkle);
            TemaYardimcisi.ButonIkincil(btnTurGuncelle);
            TemaYardimcisi.ButonKoyu(btnTurSil);
            TemaYardimcisi.ButonIkincil(btnTurTemizle);

            cmbRefCinsiyet.SelectedIndex = 0;
            cmbTurKategori.SelectedIndex = 0;
            cmbTurFiltreKat.SelectedIndex = 0;

            TahlilTurleriComboYukle();
            ReferanslariYukle();
            TahlilTurleriniYukle();
        }

        // ===================== REFERANS ARALIKLARI =====================
        private void TahlilTurleriComboYukle()
        {
            try
            {
                using (var db = new VeriTabani())
                {
                    DataTable dt = db.TahlilTurleriGetir();
                    cmbTahlilTuru.DataSource = dt;
                    cmbTahlilTuru.DisplayMember = "TahlilAdi";
                    cmbTahlilTuru.ValueMember = "TahlilTurID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Tahlil türleri yüklenemedi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ReferanslariYukle()
        {
            try
            {
                using (var db = new VeriTabani())
                {
                    dgvReferanslar.DataSource = db.ReferanslariGetir(txtRefAra.Text);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Referans aralıkları yüklenemedi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string SeciliTahlilBirimiGetir()
        {
            var drv = cmbTahlilTuru.SelectedItem as DataRowView;
            return drv != null ? Convert.ToString(drv["Birim"]) : string.Empty;
        }

        private void cmbTahlilTuru_SelectedIndexChanged(object sender, EventArgs e)
        {
            string birim = SeciliTahlilBirimiGetir();
            lblRefBirim.Text = string.IsNullOrEmpty(birim) ? "Birim: -" : $"Birim: {birim}";
        }

        private ReferansAraligi FormdanReferansOlustur(int? referansId = null)
        {
            if (cmbTahlilTuru.SelectedValue == null)
                throw new ArgumentException("Lütfen bir tahlil türü seçin.");

            int turId = Convert.ToInt32(cmbTahlilTuru.SelectedValue);
            string birim = SeciliTahlilBirimiGetir();
            string cinsiyet = cmbRefCinsiyet.SelectedItem != null ? cmbRefCinsiyet.SelectedItem.ToString() : "Genel";

            // Olcum sınıfının string kurucu overload'u ile doğrulama
            var alt = new Olcum(txtAltSinir.Text, birim);
            var ust = new Olcum(txtUstSinir.Text, birim);

            return referansId.HasValue
                ? new ReferansAraligi(referansId.Value, turId, cinsiyet, alt, ust)
                : new ReferansAraligi(turId, cinsiyet, alt, ust);
        }

        private void btnRefEkle_Click(object sender, EventArgs e)
        {
            try
            {
                ReferansAraligi yeni = FormdanReferansOlustur();
                using (var db = new VeriTabani())
                {
                    db.ReferansEkle(yeni);
                }
                MessageBox.Show("Referans aralığı eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefFormuTemizle();
                ReferanslariYukle();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Referans eklenemedi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefGuncelle_Click(object sender, EventArgs e)
        {
            if (!_seciliReferansId.HasValue)
            {
                MessageBox.Show("Lütfen güncellenecek referans satırını seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                ReferansAraligi guncel = FormdanReferansOlustur(_seciliReferansId.Value);
                using (var db = new VeriTabani())
                {
                    db.ReferansGuncelle(guncel);
                }
                MessageBox.Show("Referans aralığı güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefFormuTemizle();
                ReferanslariYukle();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Referans güncellenemedi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefSil_Click(object sender, EventArgs e)
        {
            if (!_seciliReferansId.HasValue)
            {
                MessageBox.Show("Lütfen silinecek referans satırını seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Seçili referans aralığı silinsin mi?", "Silme Onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (var db = new VeriTabani())
                {
                    db.ReferansSil(_seciliReferansId.Value);
                }
                RefFormuTemizle();
                ReferanslariYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Referans silinemedi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefTemizle_Click(object sender, EventArgs e)
        {
            RefFormuTemizle();
        }

        private void RefFormuTemizle()
        {
            _seciliReferansId = null;
            txtAltSinir.Clear();
            txtUstSinir.Clear();
            cmbRefCinsiyet.SelectedIndex = 0;
            dgvReferanslar.ClearSelection();
        }

        private void dgvReferanslar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvReferanslar.Rows[e.RowIndex];
            _seciliReferansId = Convert.ToInt32(row.Cells["ReferansID"].Value);
            cmbTahlilTuru.SelectedValue = Convert.ToInt32(row.Cells["TahlilTurID"].Value);
            string cins = Convert.ToString(row.Cells["Cinsiyet"].Value);
            int idx = cmbRefCinsiyet.Items.IndexOf(cins);
            cmbRefCinsiyet.SelectedIndex = idx >= 0 ? idx : 0;
            txtAltSinir.Text = Convert.ToString(row.Cells["AltSinir"].Value);
            txtUstSinir.Text = Convert.ToString(row.Cells["UstSinir"].Value);
        }

        private void txtRefAra_TextChanged(object sender, EventArgs e)
        {
            ReferanslariYukle();
        }

        // ===================== TAHLİL TÜRLERİ CRUD =====================
        private void TahlilTurleriniYukle()
        {
            try
            {
                string kat = cmbTurFiltreKat.SelectedItem != null ? cmbTurFiltreKat.SelectedItem.ToString() : "Tümü";
                using (var db = new VeriTabani())
                {
                    dgvTahlilTurleri.DataSource = db.TahlilTurleriGetir(txtTurAra.Text, kat);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Tahlil türleri listelenemedi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTurEkle_Click(object sender, EventArgs e)
        {
            try
            {
                string kat = cmbTurKategori.SelectedItem != null ? cmbTurKategori.SelectedItem.ToString() : "";
                using (var db = new VeriTabani())
                {
                    db.TahlilTuruEkle(txtTurAdi.Text, kat, txtTurBirim.Text, txtAltParametre.Text);
                }
                MessageBox.Show("Tahlil türü eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TurFormuTemizle();
                TahlilTurleriniYukle();
                TahlilTurleriComboYukle();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Tahlil türü eklenemedi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTurGuncelle_Click(object sender, EventArgs e)
        {
            if (!_seciliTurId.HasValue)
            {
                MessageBox.Show("Lütfen güncellenecek tahlil türünü seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string kat = cmbTurKategori.SelectedItem != null ? cmbTurKategori.SelectedItem.ToString() : "";
                using (var db = new VeriTabani())
                {
                    db.TahlilTuruGuncelle(_seciliTurId.Value, txtTurAdi.Text, kat, txtTurBirim.Text, txtAltParametre.Text);
                }
                MessageBox.Show("Tahlil türü güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TurFormuTemizle();
                TahlilTurleriniYukle();
                TahlilTurleriComboYukle();
                ReferanslariYukle();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Tahlil türü güncellenemedi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTurSil_Click(object sender, EventArgs e)
        {
            if (!_seciliTurId.HasValue)
            {
                MessageBox.Show("Lütfen silinecek tahlil türünü seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Seçili tahlil türü silinsin mi?", "Silme Onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (var db = new VeriTabani())
                {
                    db.TahlilTuruSil(_seciliTurId.Value);
                }
                TurFormuTemizle();
                TahlilTurleriniYukle();
                TahlilTurleriComboYukle();
                ReferanslariYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bu tahlil türüne bağlı sonuçlar olduğu için silinemiyor olabilir:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTurTemizle_Click(object sender, EventArgs e)
        {
            TurFormuTemizle();
        }

        private void TurFormuTemizle()
        {
            _seciliTurId = null;
            txtTurAdi.Clear();
            txtTurBirim.Clear();
            txtAltParametre.Clear();
            cmbTurKategori.SelectedIndex = 0;
            dgvTahlilTurleri.ClearSelection();
        }

        private void dgvTahlilTurleri_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvTahlilTurleri.Rows[e.RowIndex];
            _seciliTurId = Convert.ToInt32(row.Cells["TahlilTurID"].Value);
            txtTurAdi.Text = Convert.ToString(row.Cells["TahlilAdi"].Value);
            string kat = Convert.ToString(row.Cells["Kategori"].Value);
            int idx = cmbTurKategori.Items.IndexOf(kat);
            cmbTurKategori.SelectedIndex = idx >= 0 ? idx : 0;
            txtTurBirim.Text = Convert.ToString(row.Cells["Birim"].Value);
            txtAltParametre.Text = Convert.ToString(row.Cells["AltParametre"].Value);
        }

        private void txtTurAra_TextChanged(object sender, EventArgs e)
        {
            TahlilTurleriniYukle();
        }

        private void cmbTurFiltreKat_SelectedIndexChanged(object sender, EventArgs e)
        {
            TahlilTurleriniYukle();
        }
    }
}
