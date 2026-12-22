using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using LabSistemi.DataAccess;
using LabSistemi.Models;

namespace WindowsFormsApp1
{
    public partial class FrmSonucGiris : Form
    {
        private readonly List<Tahlil> _sepetTahliller = new List<Tahlil>();
        private bool _yukleniyor = false;

        public FrmSonucGiris()
        {
            InitializeComponent();
        }

        private void FrmSonucGiris_Load(object sender, EventArgs e)
        {
            TemaYardimcisi.FormuTemala(this);
            TemaYardimcisi.EkranaSigdir(this, 980, 620);
            TemaYardimcisi.ButonBirincil(btnListeyeEkle);
            TemaYardimcisi.ButonBirincil(btnKaydet);
            TemaYardimcisi.ButonIkincil(btnSepettenCikar);
            TemaYardimcisi.ButonIkincil(btnSepetiTemizle);
            TemaYardimcisi.ButonKoyu(btnTahlilSil);
            TemaYardimcisi.ButonIkincil(btnYenile);

            _yukleniyor = true;
            cmbKategoriFiltre.SelectedIndex = 0;
            HastalariYukle();
            TahlilTurleriniYukle();
            _yukleniyor = false;
            KayitliTahlilleriYukle();
        }

        private void HastalariYukle()
        {
            try
            {
                using (var db = new VeriTabani())
                {
                    DataTable dt = db.HastalariGetir();
                    cmbHasta.DataSource = dt;
                    cmbHasta.DisplayMember = "AdSoyad";
                    cmbHasta.ValueMember = "HastaID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hastalar yüklenemedi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TahlilTurleriniYukle()
        {
            try
            {
                string kat = cmbKategoriFiltre.SelectedItem != null ? cmbKategoriFiltre.SelectedItem.ToString() : "Tümü";
                using (var db = new VeriTabani())
                {
                    DataTable dt = db.TahlilTurleriGetir("", kat);
                    cmbTahlilTuru.DataSource = dt;
                    cmbTahlilTuru.DisplayMember = "TahlilAdi";
                    cmbTahlilTuru.ValueMember = "TahlilTurID";
                }
                SeciliTahlilBilgileriniGuncelle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Tahlil türleri yüklenemedi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SeciliTahlilBilgileriniGuncelle()
        {
            var drv = cmbTahlilTuru.SelectedItem as DataRowView;
            if (drv == null)
            {
                txtBirim.Clear();
                txtAltParametre.Clear();
                return;
            }

            txtBirim.Text = Convert.ToString(drv["Birim"]);
            txtAltParametre.Text = Convert.ToString(drv["AltParametre"]);
        }

        private void KayitliTahlilleriYukle()
        {
            try
            {
                int? hastaId = cmbHasta.SelectedValue != null && !(cmbHasta.SelectedValue is DataRowView)
                    ? Convert.ToInt32(cmbHasta.SelectedValue)
                    : (int?)null;

                using (var db = new VeriTabani())
                {
                    dgvTahliller.DataSource = db.TahlilleriListele(hastaId);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Tahliller listelenemedi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbKategoriFiltre_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_yukleniyor) return;
            TahlilTurleriniYukle();
        }

        private void cmbTahlilTuru_SelectedIndexChanged(object sender, EventArgs e)
        {
            SeciliTahlilBilgileriniGuncelle();
        }

        private void cmbHasta_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_yukleniyor) return;
            KayitliTahlilleriYukle();
        }

        private void btnListeyeEkle_Click(object sender, EventArgs e)
        {
            try
            {
                DataRowView seciliHasta = cmbHasta.SelectedItem as DataRowView;
                if (seciliHasta == null)
                    throw new ArgumentException("Lütfen önce bir hasta seçiniz.");

                DataRowView seciliTur = cmbTahlilTuru.SelectedItem as DataRowView;
                if (seciliTur == null)
                    throw new ArgumentException("Lütfen bir tahlil türü seçiniz.");

                // 5. Hafta Doğrulama: Boş sonuç ve değer birimi kontrolü
                if (string.IsNullOrWhiteSpace(txtDeger.Text))
                    throw new ArgumentException("Sonuç değeri boş bırakılamaz.");
                if (string.IsNullOrWhiteSpace(txtBirim.Text))
                    throw new ArgumentException("Ölçüm birimi boş bırakılamaz.");

                int turId = Convert.ToInt32(seciliTur["TahlilTurID"]);
                if (_sepetTahliller.Exists(t => t.TahlilTurID == turId))
                    throw new ArgumentException("Bu tahlil türü zaten sepette mevcut. Farklı bir tahlil seçin veya mevcut satırı çıkarın.");
                string kategori = Convert.ToString(seciliTur["Kategori"]);
                string ad = Convert.ToString(seciliTur["TahlilAdi"]);
                string beklenenBirim = Convert.ToString(seciliTur["Birim"]);
                string girilenBirim = txtBirim.Text.Trim();
                string altParametre = string.IsNullOrWhiteSpace(txtAltParametre.Text)
                    ? Convert.ToString(seciliTur["AltParametre"])
                    : txtAltParametre.Text.Trim();

                if (!string.Equals(girilenBirim, beklenenBirim, StringComparison.OrdinalIgnoreCase))
                    throw new ArgumentException($"Birim doğrulama hatası! '{ad}' için beklenen birim '{beklenenBirim}', girilen '{girilenBirim}'.");

                string cinsiyet = Convert.ToString(seciliHasta["Cinsiyet"]);

                ReferansAraligi refAralik;
                using (var db = new VeriTabani())
                {
                    refAralik = db.ReferansGetir(turId, cinsiyet, beklenenBirim);
                }

                // Olcum kurucu overload'u ile string->double doğrulaması
                var olcum = new Olcum(txtDeger.Text, girilenBirim);

                // Kategoriye göre türetilmiş nesne üretimi (Polimorfizm)
                Tahlil tahlil;
                switch (kategori)
                {
                    case "Kan":
                        tahlil = new KanTahlili(turId, ad, olcum, refAralik,
                            string.IsNullOrWhiteSpace(altParametre) ? "Tam Kan / Biyokimya" : altParametre);
                        break;
                    case "Idrar":
                        tahlil = new IdrarTahlili(turId, ad, olcum, refAralik,
                            string.IsNullOrWhiteSpace(altParametre) ? "Kimyasal / Mikroskobik" : altParametre);
                        break;
                    case "Hormon":
                        tahlil = new HormonTahlili(turId, ad, olcum, refAralik,
                            ad, girilenBirim,
                            string.IsNullOrWhiteSpace(altParametre) ? "Endokrin" : altParametre);
                        break;
                    default:
                        throw new ArgumentException("Tanımsız tahlil kategorisi: " + kategori);
                }

                _sepetTahliller.Add(tahlil);
                lstOnizleme.Items.Add(tahlil.RaporSatiriOlustur()); // Override edilmiş metot çalışır
                txtDeger.Clear();
                txtDeger.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSepettenCikar_Click(object sender, EventArgs e)
        {
            int idx = lstOnizleme.SelectedIndex;
            if (idx < 0 || idx >= _sepetTahliller.Count) return;

            _sepetTahliller.RemoveAt(idx);
            lstOnizleme.Items.RemoveAt(idx);
        }

        private void btnSepetiTemizle_Click(object sender, EventArgs e)
        {
            _sepetTahliller.Clear();
            lstOnizleme.Items.Clear();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                var seciliHasta = cmbHasta.SelectedItem as DataRowView;
                if (seciliHasta == null)
                    throw new ArgumentException("Lütfen bir hasta seçiniz.");
                if (_sepetTahliller.Count == 0)
                    throw new ArgumentException("Kaydedilecek tahlil sonucu bulunmuyor. Önce sepete sonuç ekleyin.");

                int hastaId = Convert.ToInt32(seciliHasta["HastaID"]);
                int yeniTahlilId;
                using (var db = new VeriTabani())
                {
                    yeniTahlilId = db.TahlilVeSonuclariKaydet(hastaId, _sepetTahliller, dtpTahlilTarihi.Value);
                }

                MessageBox.Show($"Tahlil kaydedildi (Tahlil ID: {yeniTahlilId}).\nDoktor onayı için Rapor & Karşılaştırma ekranını kullanabilirsiniz.",
                    "Kayıt Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                _sepetTahliller.Clear();
                lstOnizleme.Items.Clear();
                KayitliTahlilleriYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt hatası:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTahlilSil_Click(object sender, EventArgs e)
        {
            if (dgvTahliller.SelectedRows.Count == 0 || dgvTahliller.SelectedRows[0].Cells["TahlilID"].Value == DBNull.Value)
            {
                MessageBox.Show("Lütfen silinecek tahlil satırını seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int tahlilId = Convert.ToInt32(dgvTahliller.SelectedRows[0].Cells["TahlilID"].Value);
            if (MessageBox.Show($"Tahlil ID {tahlilId} ve bağlı tüm sonuçları silinsin mi?",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (var db = new VeriTabani())
                {
                    db.TahlilSil(tahlilId);
                }
                KayitliTahlilleriYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme hatası:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            KayitliTahlilleriYukle();
        }
    }
}