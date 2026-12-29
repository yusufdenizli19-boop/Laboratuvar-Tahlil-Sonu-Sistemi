using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LabSistemi.DataAccess;
using LabSistemi.Models;
using WindowsFormsApp1.Services;

namespace WindowsFormsApp1
{
    public partial class FrmHastaPortali : Form
    {
        private readonly Hasta _hasta;
        private DataTable _tumSonuclar;
        private bool _yukleniyor = false;

        public bool CikisYapildi { get; private set; }
        public event EventHandler CikisIstendi;

        public FrmHastaPortali(Hasta hasta)
        {
            if (hasta == null) throw new ArgumentNullException(nameof(hasta));
            _hasta = hasta;
            InitializeComponent();
        }

        private void FrmHastaPortali_Load(object sender, EventArgs e)
        {
            _yukleniyor = true;
            TemaYardimcisi.FormuTemala(this);
            TemaYardimcisi.EkranaSigdir(this, 1020, 640);
            TemaYardimcisi.ButonBirincil(btnKarsilastir);
            TemaYardimcisi.ButonIkincil(btnPdfRapor);
            TemaYardimcisi.ButonKoyu(btnAiOzet);
            TemaYardimcisi.ButonIkincil(btnYenile);
            TemaYardimcisi.ButonIkincil(btnCikisYap);

            string dogum = _hasta.DogumTarihi.HasValue ? _hasta.DogumTarihi.Value.ToString("dd.MM.yyyy") : "-";
            lblHastaKimlik.Text = $"Hoş geldiniz, {_hasta.AdSoyad}  ·  TC: {_hasta.TCKimlikNo}  ·  Doğum: {dogum}  ·  Cinsiyet: {_hasta.Cinsiyet}";
            cmbKategori.SelectedIndex = 0;
            _yukleniyor = false;

            VerileriYukle();
        }

        private void VerileriYukle()
        {
            try
            {
                using (var db = new VeriTabani())
                {
                    _tumSonuclar = db.SonuclariFiltrele("", "Tümü", null, null, false, _hasta.HastaID);
                }

                KpiGuncelle();
                FiltreUygula();
                DegisimTablosuOlustur();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sonuçlarınız yüklenirken hata oluştu:\n" + ex.Message,
                    "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KpiGuncelle()
        {
            if (_tumSonuclar == null) return;

            int toplam = _tumSonuclar.Rows.Count;
            int normal = _tumSonuclar.AsEnumerable().Count(r => Convert.ToString(r["Durum"]) == "Normal");
            int dikkat = toplam - normal;
            int onayli = _tumSonuclar.AsEnumerable()
                .Where(r => Convert.ToBoolean(r["OnayDurumu"]))
                .Select(r => Convert.ToInt32(r["TahlilID"]))
                .Distinct()
                .Count();

            lblKpiToplam.Text = toplam.ToString();
            lblKpiNormal.Text = normal.ToString();
            lblKpiDikkat.Text = dikkat.ToString();
            lblKpiOnayli.Text = onayli.ToString();
        }

        private void FiltreUygula()
        {
            if (_tumSonuclar == null) return;

            string kat = cmbKategori.SelectedItem != null ? cmbKategori.SelectedItem.ToString() : "Tümü";
            string ara = (txtTahlilAra.Text ?? string.Empty).Trim().ToLowerInvariant();
            bool sadeceAnormal = chkSadeceAnormal.Checked;

            var satirlar = _tumSonuclar.AsEnumerable().Where(r =>
            {
                if (kat != "Tümü" && Convert.ToString(r["Kategori"]) != kat)
                    return false;
                if (!string.IsNullOrEmpty(ara) && !Convert.ToString(r["TahlilAdi"]).ToLowerInvariant().Contains(ara))
                    return false;
                if (sadeceAnormal && Convert.ToString(r["Durum"]) == "Normal")
                    return false;
                return true;
            });

            DataTable gorunum = satirlar.Any() ? satirlar.CopyToDataTable() : _tumSonuclar.Clone();
            dgvSonuclarim.DataSource = gorunum;

            // Hasta portalında teknik ID kolonlarını gizle
            string[] gizliKolonlar = { "SonucID", "TahlilID", "HastaID", "TahlilTurID", "AdSoyad", "TCKimlikNo" };
            foreach (string col in gizliKolonlar)
            {
                if (dgvSonuclarim.Columns.Contains(col))
                    dgvSonuclarim.Columns[col].Visible = false;
            }
        }

        private void DegisimTablosuOlustur()
        {
            DataTable degisim = new DataTable();
            degisim.Columns.Add("TahlilAdi", typeof(string));
            degisim.Columns.Add("OncekiTarih", typeof(string));
            degisim.Columns.Add("OncekiDeger", typeof(string));
            degisim.Columns.Add("SonTarih", typeof(string));
            degisim.Columns.Add("SonDeger", typeof(string));
            degisim.Columns.Add("DegisimFarki", typeof(string));
            degisim.Columns.Add("SonDurum", typeof(string));

            if (_tumSonuclar != null)
            {
                var gruplar = _tumSonuclar.AsEnumerable().GroupBy(r => Convert.ToString(r["TahlilAdi"]));
                foreach (var g in gruplar)
                {
                    var sirali = g.OrderByDescending(r => Convert.ToDateTime(r["TahlilTarihi"])).ToList();
                    if (sirali.Count < 2) continue;

                    var son = sirali[0];
                    var onceki = sirali[1];
                    string birim = Convert.ToString(son["Birim"]);

                    var oSon = new Olcum(Convert.ToDouble(son["Deger"]), birim);
                    var oOnceki = new Olcum(Convert.ToDouble(onceki["Deger"]), birim);
                    Olcum fark = oSon - oOnceki;
                    string isaret = fark.Deger > 0 ? "+" : "";

                    degisim.Rows.Add(
                        g.Key,
                        Convert.ToDateTime(onceki["TahlilTarihi"]).ToString("dd.MM.yyyy HH:mm"),
                        oOnceki.ToString(),
                        Convert.ToDateTime(son["TahlilTarihi"]).ToString("dd.MM.yyyy HH:mm"),
                        oSon.ToString(),
                        $"{isaret}{fark}",
                        Convert.ToString(son["Durum"])
                    );
                }
            }

            dgvDegisimim.DataSource = degisim;
        }

        private void dgvSonuclarim_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgvSonuclarim.Columns[e.ColumnIndex].Name == "Durum" && e.Value != null)
            {
                string durum = e.Value.ToString();
                if (durum.Contains("Yüksek"))
                {
                    dgvSonuclarim.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.MistyRose;
                    dgvSonuclarim.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.DarkRed;
                }
                else if (durum.Contains("Düşük"))
                {
                    dgvSonuclarim.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightYellow;
                    dgvSonuclarim.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.DarkGoldenrod;
                }
                else if (durum == "Normal")
                {
                    dgvSonuclarim.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Honeydew;
                    dgvSonuclarim.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.DarkGreen;
                }
            }
        }

        private void FiltreDegisti(object sender, EventArgs e)
        {
            if (_yukleniyor) return;
            FiltreUygula();
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            VerileriYukle();
        }

        private void btnKarsilastir_Click(object sender, EventArgs e)
        {
            if (dgvSonuclarim.SelectedRows.Count != 2)
            {
                MessageBox.Show("Karşılaştırmak için aynı tahlile ait 2 sonuç satırı seçin (Ctrl + Tık).",
                    "Seçim Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                var rA = dgvSonuclarim.SelectedRows[0];
                var rB = dgvSonuclarim.SelectedRows[1];
                string adA = Convert.ToString(rA.Cells["TahlilAdi"].Value);
                string adB = Convert.ToString(rB.Cells["TahlilAdi"].Value);
                if (!string.Equals(adA, adB, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show($"Farklı tahlil türleri karşılaştırılamaz: '{adA}' ve '{adB}'.",
                        "Tahlil Uyuşmazlığı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DateTime tA = Convert.ToDateTime(rA.Cells["TahlilTarihi"].Value);
                DateTime tB = Convert.ToDateTime(rB.Cells["TahlilTarihi"].Value);

                var yeni = tA >= tB ? rA : rB;
                var eski = tA >= tB ? rB : rA;

                var oYeni = new Olcum(Convert.ToDouble(yeni.Cells["Deger"].Value), Convert.ToString(yeni.Cells["Birim"].Value));
                var oEski = new Olcum(Convert.ToDouble(eski.Cells["Deger"].Value), Convert.ToString(eski.Cells["Birim"].Value));
                Olcum fark = oYeni - oEski;
                string isaret = fark.Deger > 0 ? "+" : "";

                MessageBox.Show(
                    $"Tahlil: {yeni.Cells["TahlilAdi"].Value}\n" +
                    $"Önceki ({Convert.ToDateTime(eski.Cells["TahlilTarihi"].Value):dd.MM.yyyy}): {oEski}\n" +
                    $"Güncel ({Convert.ToDateTime(yeni.Cells["TahlilTarihi"].Value):dd.MM.yyyy}): {oYeni}\n\n" +
                    $"Değişim Farkı: {isaret}{fark}",
                    "Kişisel Değişim Özeti", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Birim Uyuşmazlığı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnPdfRapor_Click(object sender, EventArgs e)
        {
            if (dgvSonuclarim.SelectedRows.Count == 0 || dgvSonuclarim.SelectedRows[0].Cells["TahlilID"].Value == DBNull.Value)
            {
                MessageBox.Show("PDF raporu almak için listeden bir sonuç satırı seçin.",
                    "Seçim Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int tahlilId = Convert.ToInt32(dgvSonuclarim.SelectedRows[0].Cells["TahlilID"].Value);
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

        private void btnAiOzet_Click(object sender, EventArgs e)
        {
            if (_tumSonuclar == null || _tumSonuclar.Rows.Count == 0)
            {
                MessageBox.Show("Özetlenecek tahlil sonucunuz henüz bulunmuyor.",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int tahlilId;
                if (dgvSonuclarim.SelectedRows.Count > 0 && dgvSonuclarim.SelectedRows[0].Cells["TahlilID"].Value != DBNull.Value)
                {
                    tahlilId = Convert.ToInt32(dgvSonuclarim.SelectedRows[0].Cells["TahlilID"].Value);
                }
                else
                {
                    tahlilId = Convert.ToInt32(_tumSonuclar.Rows[0]["TahlilID"]);
                }

                DataTable detay;
                using (var db = new VeriTabani())
                {
                    detay = db.TahlilRaporDetayiGetir(tahlilId);
                }

                using (var frm = new FrmAiYorum(YorumRolModu.Hasta, detay, _tumSonuclar))
                {
                    frm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("AI sonuç özeti oluşturulamadı:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
