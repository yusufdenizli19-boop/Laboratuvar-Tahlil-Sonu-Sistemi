using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LabSistemi.Models;

namespace WindowsFormsApp1
{
    /// <summary>
    /// Uygulama genelinde Kırmızı-Beyaz tema ve çözünürlük uyumlu düzen yardımcıları.
    /// </summary>
    internal static class TemaYardimcisi
    {
        public static readonly Color KirmiziAna = Color.FromArgb(185, 28, 28);       // #B91C1C
        public static readonly Color KirmiziCanli = Color.FromArgb(220, 38, 38);     // #DC2626
        public static readonly Color KirmiziKoyu = Color.FromArgb(127, 29, 29);      // #7F1D1D
        public static readonly Color KirmiziAcik = Color.FromArgb(254, 242, 242);    // #FEF2F2
        public static readonly Color KirmiziCerceve = Color.FromArgb(248, 113, 113); // #F87171
        public static readonly Color Beyaz = Color.White;
        public static readonly Color ZeminAcik = Color.FromArgb(252, 248, 248);
        public static readonly Color YaziKoyu = Color.FromArgb(30, 41, 59);

        public static void FormuTemala(Form frm)
        {
            if (frm == null) return;

            frm.BackColor = ZeminAcik;
            frm.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            KontrolleriTemala(frm);
        }

        public static void EkranaSigdir(Form frm, int idealGenislik, int idealYukseklik)
        {
            if (frm == null || !frm.TopLevel) return;
            Rectangle alan = Screen.FromControl(frm).WorkingArea;

            int minW = Math.Min(frm.MinimumSize.Width > 0 ? frm.MinimumSize.Width : 640, alan.Width - 20);
            int minH = Math.Min(frm.MinimumSize.Height > 0 ? frm.MinimumSize.Height : 420, alan.Height - 20);
            frm.MinimumSize = new Size(minW, minH);

            int hedefW = Math.Min(idealGenislik, (int)(alan.Width * 0.92));
            int hedefH = Math.Min(idealYukseklik, (int)(alan.Height * 0.92));
            frm.Size = new Size(Math.Max(minW, hedefW), Math.Max(minH, hedefH));
        }

        public static void FormuPaneleGom(Panel hedefPanel, Form yeniForm)
        {
            if (hedefPanel == null || yeniForm == null) return;

            hedefPanel.SuspendLayout();
            try
            {
                while (hedefPanel.Controls.Count > 0)
                {
                    Control eski = hedefPanel.Controls[0];
                    hedefPanel.Controls.RemoveAt(0);
                    eski.Dispose();
                }

                yeniForm.TopLevel = false;
                yeniForm.FormBorderStyle = FormBorderStyle.None;
                yeniForm.Dock = DockStyle.Fill;
                hedefPanel.Controls.Add(yeniForm);
                yeniForm.Show();
            }
            finally
            {
                hedefPanel.ResumeLayout(true);
            }
        }

        private static void KontrolleriTemala(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is DataGridView dgv)
                {
                    GridStiliUygula(dgv);
                }
                else if (c is GroupBox grp)
                {
                    grp.BackColor = Beyaz;
                    grp.ForeColor = KirmiziAna;
                    grp.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                }
                else if (c is Button btn)
                {
                    btn.Cursor = Cursors.Hand;
                    btn.FlatStyle = FlatStyle.Flat;
                    if (btn.BackColor == SystemColors.Control || btn.BackColor == Color.Transparent)
                    {
                        btn.BackColor = Beyaz;
                        btn.ForeColor = KirmiziAna;
                        btn.FlatAppearance.BorderColor = KirmiziCerceve;
                        btn.FlatAppearance.BorderSize = 1;
                    }
                    else
                    {
                        btn.FlatAppearance.BorderSize = 0;
                    }
                }
                else if (c is TabControl tc)
                {
                    tc.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                }
                else if (c is TabPage tp)
                {
                    tp.BackColor = ZeminAcik;
                }

                if (c.HasChildren)
                {
                    KontrolleriTemala(c);
                }
            }
        }

        public static void GridStiliUygula(DataGridView dgv)
        {
            dgv.BackgroundColor = Beyaz;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(254, 226, 226);
            dgv.EnableHeadersVisualStyles = false;
            dgv.RowHeadersVisible = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowTemplate.Height = 30;
            dgv.ColumnHeadersHeight = 34;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = KirmiziAna;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Beyaz;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = KirmiziAna;
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Beyaz;

            dgv.DefaultCellStyle.BackColor = Beyaz;
            dgv.DefaultCellStyle.ForeColor = YaziKoyu;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(254, 202, 202);
            dgv.DefaultCellStyle.SelectionForeColor = KirmiziKoyu;

            dgv.AlternatingRowsDefaultCellStyle.BackColor = KirmiziAcik;
        }

        public static void ButonBirincil(Button btn)
        {
            btn.BackColor = KirmiziCanli;
            btn.ForeColor = Beyaz;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
        }

        public static void ButonIkincil(Button btn)
        {
            btn.BackColor = Beyaz;
            btn.ForeColor = KirmiziAna;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = KirmiziAna;
            btn.FlatAppearance.BorderSize = 1;
            btn.Cursor = Cursors.Hand;
        }

        public static void ButonKoyu(Button btn)
        {
            btn.BackColor = KirmiziKoyu;
            btn.ForeColor = Beyaz;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
        }

        public static void DurumSatiriRenklendir(DataGridView dgv, DataGridViewCellFormattingEventArgs e)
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

        public static DataTable DegisimTablosuOlustur(DataTable gecmis)
        {
            var degisim = new DataTable();
            degisim.Columns.Add("TahlilAdi", typeof(string));
            degisim.Columns.Add("OncekiTarih", typeof(string));
            degisim.Columns.Add("OncekiDeger", typeof(string));
            degisim.Columns.Add("SonTarih", typeof(string));
            degisim.Columns.Add("SonDeger", typeof(string));
            degisim.Columns.Add("DegisimFarki", typeof(string));
            degisim.Columns.Add("SonDurum", typeof(string));

            if (gecmis == null || gecmis.Rows.Count == 0)
                return degisim;

            var gruplar = gecmis.AsEnumerable().GroupBy(r => Convert.ToString(r["TahlilAdi"]));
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
                string isaret = fark.Deger > 0 ? "+" : string.Empty;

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

            return degisim;
        }
    }
}
