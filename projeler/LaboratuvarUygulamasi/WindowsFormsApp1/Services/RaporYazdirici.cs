using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace WindowsFormsApp1.Services
{
    /// <summary>
    /// Kırmızı-Beyaz kurumsal tasarımda PDF tahlil raporu oluşturma ve yazdırma önizleme servisi.
    /// </summary>
    internal static class RaporYazdirici
    {
        public static void PdfOlarakKaydet(DataTable detayTablosu, IWin32Window owner = null)
        {
            if (detayTablosu == null || detayTablosu.Rows.Count == 0)
                throw new InvalidOperationException("Rapor oluşturulacak tahlil sonucu bulunamadı.");

            DataRow ilk = detayTablosu.Rows[0];
            string hastaAdi = DosyaAdiTemizle(Convert.ToString(ilk["AdSoyad"]));
            string tarih = Convert.ToDateTime(ilk["TahlilTarihi"]).ToString("yyyyMMdd");
            string varsayilanAd = $"TahlilRaporu_{hastaAdi}_{tarih}.pdf";

            using (var sfd = new SaveFileDialog())
            {
                sfd.Title = "PDF Tahlil Raporunu Kaydet";
                sfd.Filter = "PDF Dosyası (*.pdf)|*.pdf";
                sfd.FileName = varsayilanAd;

                if (sfd.ShowDialog(owner) != DialogResult.OK)
                    return;

                bool pdfYaziciVar = PrinterSettings.InstalledPrinters
                    .Cast<string>()
                    .Any(p => p.IndexOf("Microsoft Print to PDF", StringComparison.OrdinalIgnoreCase) >= 0);

                if (pdfYaziciVar)
                {
                    using (PrintDocument doc = BelgeOlustur(detayTablosu))
                    {
                        doc.PrinterSettings.PrinterName = PrinterSettings.InstalledPrinters
                            .Cast<string>()
                            .First(p => p.IndexOf("Microsoft Print to PDF", StringComparison.OrdinalIgnoreCase) >= 0);
                        doc.PrinterSettings.PrintToFile = true;
                        doc.PrinterSettings.PrintFileName = sfd.FileName;
                        doc.PrintController = new StandardPrintController();
                        doc.Print();
                    }

                    MessageBox.Show($"PDF tahlil raporu başarıyla oluşturuldu:\n{sfd.FileName}",
                        "PDF Rapor Hazır", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Sistemde 'Microsoft Print to PDF' yazıcısı bulunamadı; yazdırma önizleme penceresi açılıyor.",
                        "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    OnizleVeYazdir(detayTablosu, owner);
                }
            }
        }

        public static void OnizleVeYazdir(DataTable detayTablosu, IWin32Window owner = null)
        {
            if (detayTablosu == null || detayTablosu.Rows.Count == 0)
                throw new InvalidOperationException("Yazdırılacak tahlil sonucu bulunamadı.");

            using (PrintDocument doc = BelgeOlustur(detayTablosu))
            using (var dlg = new PrintPreviewDialog())
            {
                dlg.Document = doc;
                dlg.Text = "Laboratuvar Tahlil Raporu Önizleme";
                dlg.Width = 960;
                dlg.Height = 720;
                dlg.ShowDialog(owner);
            }
        }

        private static PrintDocument BelgeOlustur(DataTable dt)
        {
            var doc = new PrintDocument();
            doc.DocumentName = "Laboratuvar Tahlil Sonuç Raporu";
            doc.DefaultPageSettings.Margins = new Margins(45, 45, 45, 45);

            int satirIndeks = 0;

            doc.PrintPage += (sender, e) =>
            {
                Graphics g = e.Graphics;
                Rectangle alan = e.MarginBounds;
                int y = alan.Top;

                DataRow ilk = dt.Rows[0];
                string tahlilId = Convert.ToString(ilk["TahlilID"]);
                DateTime tahlilTarihi = Convert.ToDateTime(ilk["TahlilTarihi"]);
                bool onayli = Convert.ToBoolean(ilk["OnayDurumu"]);
                string doktorNotu = Convert.ToString(ilk["DoktorNotu"]);
                string adSoyad = Convert.ToString(ilk["AdSoyad"]);
                string tc = Convert.ToString(ilk["TCKimlikNo"]);
                string cinsiyet = Convert.ToString(ilk["Cinsiyet"]);
                string dogum = ilk["DogumTarihi"] == DBNull.Value
                    ? "-"
                    : Convert.ToDateTime(ilk["DogumTarihi"]).ToString("dd.MM.yyyy");

                using (var fBaslik = new Font("Segoe UI", 15F, FontStyle.Bold))
                using (var fAlt = new Font("Segoe UI", 9.5F, FontStyle.Regular))
                using (var fKalin = new Font("Segoe UI", 9.5F, FontStyle.Bold))
                using (var fHucre = new Font("Segoe UI", 9F, FontStyle.Regular))
                using (var fHucreKalin = new Font("Segoe UI", 9F, FontStyle.Bold))
                using (var fKucuk = new Font("Segoe UI", 8F, FontStyle.Italic))
                using (var brKirmizi = new SolidBrush(Color.FromArgb(185, 28, 28)))
                using (var brAcikKirmizi = new SolidBrush(Color.FromArgb(254, 242, 242)))
                using (var brKoyu = new SolidBrush(Color.FromArgb(30, 41, 59)))
                using (var brYesil = new SolidBrush(Color.FromArgb(22, 101, 52)))
                using (var brSari = new SolidBrush(Color.FromArgb(161, 98, 7)))
                using (var penKirmizi = new Pen(Color.FromArgb(220, 38, 38), 1.2f))
                using (var penCizgi = new Pen(Color.FromArgb(254, 202, 202), 1f))
                {
                    // Kurumsal Kırmızı Başlık
                    var hdrRect = new Rectangle(alan.Left, y, alan.Width, 62);
                    g.FillRectangle(brKirmizi, hdrRect);
                    g.DrawString("LABORATUVAR TAHLİL SONUÇ RAPORU", fBaslik, Brushes.White, alan.Left + 14, y + 10);
                    g.DrawString($"Proje 19 · LabTahlil Sistemi | Rapor No: #{tahlilId}", fAlt, Brushes.MistyRose, alan.Left + 14, y + 38);
                    y += 74;

                    // Hasta Bilgileri Kutusu
                    var bilgiRect = new Rectangle(alan.Left, y, alan.Width, 64);
                    g.FillRectangle(brAcikKirmizi, bilgiRect);
                    g.DrawRectangle(penKirmizi, bilgiRect);

                    g.DrawString($"Hasta Adı Soyadı: {adSoyad}", fKalin, brKoyu, alan.Left + 12, y + 10);
                    g.DrawString($"TC Kimlik No: {tc}", fAlt, brKoyu, alan.Left + 12, y + 34);
                    g.DrawString($"Doğum Tarihi: {dogum}  |  Cinsiyet: {cinsiyet}", fAlt, brKoyu, alan.Left + 300, y + 10);
                    g.DrawString($"Tahlil Tarihi: {tahlilTarihi:dd.MM.yyyy HH:mm}", fAlt, brKoyu, alan.Left + 300, y + 34);

                    string onayMetni = onayli ? "DOKTOR ONAYLI" : "ONAY BEKLİYOR";
                    Brush onayBrush = onayli ? brYesil : brSari;
                    g.DrawString(onayMetni, fKalin, onayBrush, alan.Right - 135, y + 22);
                    y += 78;

                    // Tablo Başlığı
                    int[] w = { 75, 195, 75, 75, 125, alan.Width - 545 };
                    string[] basliklar = { "Kategori", "Tahlil Adı", "Sonuç", "Birim", "Referans Aralığı", "Durum" };

                    var thRect = new Rectangle(alan.Left, y, alan.Width, 28);
                    g.FillRectangle(brKirmizi, thRect);
                    int x = alan.Left;
                    for (int i = 0; i < basliklar.Length; i++)
                    {
                        g.DrawString(basliklar[i], fHucreKalin, Brushes.White, new RectangleF(x + 6, y + 6, w[i] - 8, 20));
                        x += w[i];
                    }
                    y += 28;

                    // Sonuç Satırları
                    int altBosluk = 110;
                    while (satirIndeks < dt.Rows.Count)
                    {
                        if (y + 26 > alan.Bottom - altBosluk)
                        {
                            e.HasMorePages = true;
                            return;
                        }

                        DataRow r = dt.Rows[satirIndeks];
                        var rowRect = new Rectangle(alan.Left, y, alan.Width, 26);
                        if (satirIndeks % 2 == 1)
                            g.FillRectangle(brAcikKirmizi, rowRect);

                        g.DrawLine(penCizgi, alan.Left, y + 26, alan.Right, y + 26);

                        string kat = Convert.ToString(r["Kategori"]);
                        string ad = Convert.ToString(r["TahlilAdi"]);
                        string deger = Convert.ToString(r["Deger"]);
                        string birim = Convert.ToString(r["Birim"]);
                        string refAralik = (r["AltSinir"] == DBNull.Value || r["UstSinir"] == DBNull.Value)
                            ? "-"
                            : $"{r["AltSinir"]} - {r["UstSinir"]}";
                        string durum = Convert.ToString(r["Durum"]);

                        Brush durumBrush = brYesil;
                        if (durum.Contains("Yüksek")) durumBrush = brKirmizi;
                        else if (durum.Contains("Düşük")) durumBrush = brSari;

                        string[] hucreler = { kat, ad, deger, birim, refAralik, durum };
                        x = alan.Left;
                        for (int i = 0; i < hucreler.Length; i++)
                        {
                            Font f = (i == 2 || i == 5) ? fHucreKalin : fHucre;
                            Brush b = (i == 5) ? durumBrush : brKoyu;
                            g.DrawString(hucreler[i], f, b, new RectangleF(x + 6, y + 5, w[i] - 8, 20));
                            x += w[i];
                        }

                        y += 26;
                        satirIndeks++;
                    }

                    // Alt Doktor Notu & İmza Kutusu
                    y += 16;
                    var notRect = new Rectangle(alan.Left, y, alan.Width, 68);
                    g.FillRectangle(Brushes.White, notRect);
                    g.DrawRectangle(penKirmizi, notRect);
                    g.DrawString("Doktor Değerlendirme Notu:", fKalin, brKirmizi, alan.Left + 10, y + 8);
                    g.DrawString(string.IsNullOrWhiteSpace(doktorNotu) ? "Not girilmemiş." : doktorNotu,
                        fAlt, brKoyu, new RectangleF(alan.Left + 10, y + 28, alan.Width - 20, 34));

                    g.DrawString($"Rapor Oluşturma: {DateTime.Now:dd.MM.yyyy HH:mm}  ·  MUSTAFA YUSUF DENİZLİ (363425026)",
                        fKucuk, Brushes.Gray, alan.Left, alan.Bottom - 16);

                    e.HasMorePages = false;
                }
            };

            return doc;
        }

        private static string DosyaAdiTemizle(string ad)
        {
            string temiz = string.IsNullOrWhiteSpace(ad) ? "Hasta" : ad.Trim().Replace(' ', '_');
            foreach (char ch in Path.GetInvalidFileNameChars())
                temiz = temiz.Replace(ch, '_');
            return temiz;
        }
    }
}
