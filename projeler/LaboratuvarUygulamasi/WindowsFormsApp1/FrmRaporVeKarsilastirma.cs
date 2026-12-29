using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using LabSistemi.DataAccess;
using LabSistemi.Models;
using WindowsFormsApp1.Services;

namespace WindowsFormsApp1
{
    public partial class FrmRaporVeKarsilastirma : Form
    {
        private readonly Hasta _sadeceHasta;

        public FrmRaporVeKarsilastirma()
        {
            InitializeComponent();
        }

        public FrmRaporVeKarsilastirma(Hasta sadeceHasta) : this()
        {
            _sadeceHasta = sadeceHasta;
        }

        private void FrmRaporVeKarsilastirma_Load(object sender, EventArgs e)
        {
            TemaYardimcisi.FormuTemala(this);
            TemaYardimcisi.EkranaSigdir(this, 1060, 650);
            TemaYardimcisi.ButonBirincil(btnFiltrele);
            TemaYardimcisi.ButonIkincil(btnFiltreTemizle);
            TemaYardimcisi.ButonIkincil(btnFarkHesapla);
            TemaYardimcisi.ButonIkincil(btnPdfRapor);
            TemaYardimcisi.ButonKoyu(btnAiYorum);
            TemaYardimcisi.ButonBirincil(btnOnayla);
            TemaYardimcisi.ButonIkincil(btnLogGoruntule);
            TemaYardimcisi.ButonBirincil(btnHastaRaporGetir);
            TemaYardimcisi.ButonIkincil(btnOzetYenile);

            cmbKategori.SelectedIndex = 0;
            FiltreTahlilTurleriniYukle();
            RaporHastalariYukle();

            if (_sadeceHasta != null)
            {
                Text = $"Hasta Sonuç Portalı - {_sadeceHasta.AdSoyad}";
                txtHastaAra.Text = _sadeceHasta.TCKimlikNo;
                txtHastaAra.ReadOnly = true;
                btnOnayla.Visible = false;
                btnAiYorum.Visible = false;
                txtDoktorNotu.Visible = false;
                lblDoktorNotu.Visible = false;
                btnLogGoruntule.Visible = false;
                tabRaporlar.TabPages.Remove(tabGunlukVeAnormal);

                cmbRaporHasta.SelectedValue = _sadeceHasta.HastaID;
                cmbRaporHasta.Enabled = false;
                btnHastaRaporGetir_Click(this, EventArgs.Empty);
            }
            else
            {
                GunlukVeAnormalRaporlariYukle();
            }

            SonuclariFiltreleVeYukle();
        }

        private void FiltreTahlilTurleriniYukle()
        {
            try
            {
                using (var db = new VeriTabani())
                {
                    DataTable dt = db.TahlilTurleriGetir();
                    DataRow tumRow = dt.NewRow();
                    tumRow["TahlilTurID"] = 0;
                    tumRow["TahlilAdi"] = "Tümü";
                    tumRow["Kategori"] = "Tümü";
                    tumRow["Birim"] = "";
                    tumRow["AltParametre"] = "";
                    dt.Rows.InsertAt(tumRow, 0);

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

        private void RaporHastalariYukle()
        {
            try
            {
                using (var db = new VeriTabani())
                {
                    DataTable dt = db.HastalariGetir();
                    cmbRaporHasta.DataSource = dt;
                    cmbRaporHasta.DisplayMember = "AdSoyad";
                    cmbRaporHasta.ValueMember = "HastaID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hasta listesi yüklenemedi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SonuclariFiltreleVeYukle()
        {
            try
            {
                string kat = cmbKategori.SelectedItem != null ? cmbKategori.SelectedItem.ToString() : "Tümü";
                int? turId = null;
                if (cmbTahlilTuru.SelectedValue != null && !(cmbTahlilTuru.SelectedValue is DataRowView))
                {
                    int secilen = Convert.ToInt32(cmbTahlilTuru.SelectedValue);
                    if (secilen > 0) turId = secilen;
                }

                DateTime? tarih = chkTarih.Checked ? dtpTarih.Value.Date : (DateTime?)null;

                using (var db = new VeriTabani())
                {
                    dgvSonuclar.DataSource = db.SonuclariFiltrele(
                        txtHastaAra.Text,
                        kat,
                        turId,
                        tarih,
                        chkSadeceAnormal.Checked);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sonuçlar yüklenemedi:\n" + ex.Message, "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GunlukVeAnormalRaporlariYukle()
        {
            try
            {
                using (var db = new VeriTabani())
                {
                    dgvGunlukRapor.DataSource = db.GunlukTahlilSayisiRaporu();
                    dgvAnormalListe.DataSource = db.SonuclariFiltrele("", "Tümü", null, null, true);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Raporlar yüklenemedi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void SatirRenklendir(DataGridView dgv, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgv.Columns[e.ColumnIndex].Name == "Durum" && e.Value != null)
            {
                string durum = e.Value.ToString();
                if (durum.Contains("Yüksek"))
                {
                    dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.MistyRose;
                    dgv.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.DarkRed;
                }
                else if (durum.Contains("Düşük"))
                {
                    dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightYellow;
                    dgv.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.DarkGoldenrod;
                }
                else if (durum == "Normal")
                {
                    dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Honeydew;
                    dgv.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.DarkGreen;
                }
            }
        }

        private void dgvSonuclar_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            SatirRenklendir(dgvSonuclar, e);
        }

        private void dgvHastaGecmisi_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            SatirRenklendir(dgvHastaGecmisi, e);
        }

        private void dgvAnormalListe_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            SatirRenklendir(dgvAnormalListe, e);
        }

        private void chkTarih_CheckedChanged(object sender, EventArgs e)
        {
            dtpTarih.Enabled = chkTarih.Checked;
        }

        private void btnFiltrele_Click(object sender, EventArgs e)
        {
            SonuclariFiltreleVeYukle();
        }

        private void btnFiltreTemizle_Click(object sender, EventArgs e)
        {
            txtHastaAra.Clear();
            cmbKategori.SelectedIndex = 0;
            if (cmbTahlilTuru.Items.Count > 0) cmbTahlilTuru.SelectedIndex = 0;
            chkTarih.Checked = false;
            chkSadeceAnormal.Checked = false;
            SonuclariFiltreleVeYukle();
        }

        private void btnFarkHesapla_Click(object sender, EventArgs e)
        {
            if (dgvSonuclar.SelectedRows.Count != 2)
            {
                MessageBox.Show("Karşılaştırmak için aynı tahlile ait 2 satır seçin (Ctrl + Tık).",
                    "Seçim Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                var rA = dgvSonuclar.SelectedRows[0];
                var rB = dgvSonuclar.SelectedRows[1];

                string adA = Convert.ToString(rA.Cells["TahlilAdi"].Value);
                string adB = Convert.ToString(rB.Cells["TahlilAdi"].Value);
                string hastaA = Convert.ToString(rA.Cells["TCKimlikNo"].Value);
                string hastaB = Convert.ToString(rB.Cells["TCKimlikNo"].Value);

                if (!string.Equals(hastaA, hastaB, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Karşılaştırma için aynı hastaya ait iki satır seçmelisiniz.",
                        "Hasta Uyuşmazlığı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!string.Equals(adA, adB, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show($"Farklı tahlil türleri karşılaştırılamaz: '{adA}' ve '{adB}'.",
                        "Tahlil Uyuşmazlığı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DateTime tA = Convert.ToDateTime(rA.Cells["TahlilTarihi"].Value);
                DateTime tB = Convert.ToDateTime(rB.Cells["TahlilTarihi"].Value);

                // Kronolojik olarak yeni - eski sırala
                var yeniRow = tA >= tB ? rA : rB;
                var eskiRow = tA >= tB ? rB : rA;

                var yeniOlcum = new Olcum(Convert.ToDouble(yeniRow.Cells["Deger"].Value), Convert.ToString(yeniRow.Cells["Birim"].Value));
                var eskiOlcum = new Olcum(Convert.ToDouble(eskiRow.Cells["Deger"].Value), Convert.ToString(eskiRow.Cells["Birim"].Value));

                // Olcum sınıfındaki -, +, == operatörleri devreye girer
                Olcum fark = yeniOlcum - eskiOlcum;
                Olcum toplam = yeniOlcum + eskiOlcum;
                string esitlik = (yeniOlcum == eskiOlcum) ? "Değerler eşit (==)" : "Değerler farklı (!=)";

                string isaret = fark.Deger > 0 ? "+" : "";
                MessageBox.Show(
                    $"Tahlil: {yeniRow.Cells["TahlilAdi"].Value}\n" +
                    $"Eski ({Convert.ToDateTime(eskiRow.Cells["TahlilTarihi"].Value):dd.MM.yyyy}): {eskiOlcum}\n" +
                    $"Yeni ({Convert.ToDateTime(yeniRow.Cells["TahlilTarihi"].Value):dd.MM.yyyy}): {yeniOlcum}\n\n" +
                    $"Değişim Farkı (Yeni - Eski): {isaret}{fark}\n" +
                    $"Ölçüm Toplamı (+): {toplam}\n" +
                    $"Karşılaştırma: {esitlik}",
                    "Değişim Takibi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Birim Uyuşmazlığı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnPdfRapor_Click(object sender, EventArgs e)
        {
            if (dgvSonuclar.SelectedRows.Count == 0 || dgvSonuclar.SelectedRows[0].Cells["TahlilID"].Value == DBNull.Value)
            {
                MessageBox.Show("PDF raporu oluşturmak için listeden bir tahlil satırı seçin.",
                    "Seçim Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int tahlilId = Convert.ToInt32(dgvSonuclar.SelectedRows[0].Cells["TahlilID"].Value);
                using (var db = new VeriTabani())
                {
                    DataTable detay = db.TahlilRaporDetayiGetir(tahlilId);
                    RaporYazdirici.PdfOlarakKaydet(detay, this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("PDF raporu oluşturulamadı:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAiYorum_Click(object sender, EventArgs e)
        {
            if (dgvSonuclar.SelectedRows.Count == 0 || dgvSonuclar.SelectedRows[0].Cells["TahlilID"].Value == DBNull.Value)
            {
                MessageBox.Show("AI yorumu almak için listeden bir tahlil satırı seçin.",
                    "Seçim Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                var row = dgvSonuclar.SelectedRows[0];
                int tahlilId = Convert.ToInt32(row.Cells["TahlilID"].Value);
                int hastaId = Convert.ToInt32(row.Cells["HastaID"].Value);

                DataTable detay;
                DataTable gecmis;
                using (var db = new VeriTabani())
                {
                    detay = db.TahlilRaporDetayiGetir(tahlilId);
                    gecmis = db.SonuclariFiltrele("", "Tümü", null, null, false, hastaId);
                }

                using (var frm = new FrmAiYorum(YorumRolModu.Doktor, detay, gecmis))
                {
                    if (frm.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(frm.OnaylananDoktorNotu))
                    {
                        txtDoktorNotu.Text = frm.OnaylananDoktorNotu;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("AI değerlendirme ekranı açılamadı:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnOnayla_Click(object sender, EventArgs e)
        {
            if (dgvSonuclar.SelectedRows.Count == 0 || dgvSonuclar.SelectedRows[0].Cells["TahlilID"].Value == DBNull.Value)
            {
                MessageBox.Show("Lütfen onaylanacak tahlile ait bir satır seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var row = dgvSonuclar.SelectedRows[0];
                int tahlilId = Convert.ToInt32(row.Cells["TahlilID"].Value);
                bool zatenOnayli = row.Cells["OnayDurumu"].Value != DBNull.Value && Convert.ToBoolean(row.Cells["OnayDurumu"].Value);
                if (zatenOnayli && MessageBox.Show($"Tahlil ID {tahlilId} zaten onaylanmış. Doktor notunu güncelleyip tekrar onaylamak istiyor musunuz?",
                    "Yeniden Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }

                using (var db = new VeriTabani())
                {
                    db.TahlilOnayla(tahlilId, txtDoktorNotu.Text.Trim());
                }

                MessageBox.Show($"Tahlil ID {tahlilId} onaylandı ve OnayLoglayici (IDisposable) ile log yazıldı.",
                    "Onay Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtDoktorNotu.Clear();
                SonuclariFiltreleVeYukle();
                GunlukVeAnormalRaporlariYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Onaylama hatası:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLogGoruntule_Click(object sender, EventArgs e)
        {
            string logYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "laboratuvar_onay_log.txt");
            if (!File.Exists(logYolu))
            {
                MessageBox.Show("Henüz bir onay log dosyası oluşturulmamış.", "Log Bilgisi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string icerik = File.ReadAllText(logYolu);
            MessageBox.Show(string.IsNullOrWhiteSpace(icerik) ? "(Log dosyası boş)" : icerik,
                "Onay Log Kayıtları", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnHastaRaporGetir_Click(object sender, EventArgs e)
        {
            if (cmbRaporHasta.SelectedValue == null || cmbRaporHasta.SelectedValue is DataRowView)
                return;

            try
            {
                int hastaId = Convert.ToInt32(cmbRaporHasta.SelectedValue);
                DataTable gecmis;
                using (var db = new VeriTabani())
                {
                    gecmis = db.SonuclariFiltrele("", "Tümü", null, null, false, hastaId);
                }

                dgvHastaGecmisi.DataSource = gecmis;

                int toplam = gecmis.Rows.Count;
                int anormal = gecmis.AsEnumerable().Count(r => Convert.ToString(r["Durum"]) != "Normal");
                lblHastaOzeti.Text = $"Toplam Sonuç: {toplam} | Normal: {toplam - anormal} | Anormal: {anormal}";

                // Aynı tahlil türündeki son iki ölçümü Olcum (-) operatörü ile otomatik karşılaştır
                DataTable degisimTablosu = new DataTable();
                degisimTablosu.Columns.Add("TahlilAdi", typeof(string));
                degisimTablosu.Columns.Add("OncekiTarih", typeof(string));
                degisimTablosu.Columns.Add("OncekiDeger", typeof(string));
                degisimTablosu.Columns.Add("SonTarih", typeof(string));
                degisimTablosu.Columns.Add("SonDeger", typeof(string));
                degisimTablosu.Columns.Add("DegisimFarki", typeof(string));
                degisimTablosu.Columns.Add("SonDurum", typeof(string));

                var gruplar = gecmis.AsEnumerable()
                    .GroupBy(r => Convert.ToString(r["TahlilAdi"]));

                foreach (var g in gruplar)
                {
                    var sirali = g.OrderByDescending(r => Convert.ToDateTime(r["TahlilTarihi"])).ToList();
                    if (sirali.Count < 2) continue;

                    var son = sirali[0];
                    var onceki = sirali[1];
                    string birim = Convert.ToString(son["Birim"]);

                    var olcumSon = new Olcum(Convert.ToDouble(son["Deger"]), birim);
                    var olcumOnceki = new Olcum(Convert.ToDouble(onceki["Deger"]), birim);
                    Olcum fark = olcumSon - olcumOnceki;
                    string isaret = fark.Deger > 0 ? "+" : "";

                    degisimTablosu.Rows.Add(
                        g.Key,
                        Convert.ToDateTime(onceki["TahlilTarihi"]).ToString("dd.MM.yyyy HH:mm"),
                        olcumOnceki.ToString(),
                        Convert.ToDateTime(son["TahlilTarihi"]).ToString("dd.MM.yyyy HH:mm"),
                        olcumSon.ToString(),
                        $"{isaret}{fark}",
                        Convert.ToString(son["Durum"])
                    );
                }

                dgvHastaDegisim.DataSource = degisimTablosu;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hasta raporu oluşturulamadı:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnOzetYenile_Click(object sender, EventArgs e)
        {
            GunlukVeAnormalRaporlariYukle();
        }
    }
}