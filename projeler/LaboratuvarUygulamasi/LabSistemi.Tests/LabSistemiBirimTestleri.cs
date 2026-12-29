using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Drawing;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using LabSistemi.DataAccess;
using LabSistemi.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using WindowsFormsApp1.Services;

namespace LabSistemi.Tests
{
    [TestClass]
    public class LabSistemiBirimTestleri
    {
        [TestMethod]
        public void Test01_Hasta_HizliKayitKurucusu_VarsayilanGenelAtar()
        {
            var hasta = new Hasta("Ali Veli", "12345678901");
            Assert.AreEqual("Ali Veli", hasta.AdSoyad);
            Assert.AreEqual("12345678901", hasta.TCKimlikNo);
            Assert.AreEqual("Genel", hasta.Cinsiyet);
            Assert.IsNull(hasta.DogumTarihi);
        }

        [TestMethod]
        public void Test02_Hasta_DetayliKayitKurucusu_TumAlanlariAyarlar()
        {
            var dogum = new DateTime(1992, 9, 23);
            var hasta = new Hasta("Ayşe Demir", "10000000002", dogum, "Kadın");
            Assert.AreEqual("Ayşe Demir", hasta.AdSoyad);
            Assert.AreEqual("Kadın", hasta.Cinsiyet);
            Assert.AreEqual(dogum, hasta.DogumTarihi);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Test03_Hasta_GecersizTC_ArgumentExceptionFirlatir()
        {
            new Hasta("Mehmet Kaya", "12345ABC901");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Test04_Hasta_IleriDogumTarihi_ArgumentExceptionFirlatir()
        {
            new Hasta("Mehmet Kaya", "10000000003", DateTime.Now.AddDays(5), "Erkek");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Test05_ReferansAraligi_AltSinirUsttenBuyukse_HataVerir()
        {
            var alt = new Olcum(20, "mg/dL");
            var ust = new Olcum(10, "mg/dL");
            new ReferansAraligi(1, "Genel", alt, ust);
        }

        [TestMethod]
        public void Test06_Olcum_StringOverload_VirgulVeNoktaDestekler()
        {
            var o1 = new Olcum("15,2", "g/dL");
            var o2 = new Olcum("15.2", "g/dL");
            Assert.IsTrue(o1 == o2);
            Assert.AreEqual(15.2, o1.Deger, 0.001);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Test07_Olcum_BosMetin_ArgumentExceptionFirlatir()
        {
            new Olcum("   ", "mg/dL");
        }

        [TestMethod]
        public void Test08_Olcum_Operatorler_ArtiEksiKarsilastirmaCalisir()
        {
            var eski = new Olcum(14.8, "g/dL");
            var yeni = new Olcum(15.2, "g/dL");

            Olcum fark = yeni - eski;
            Olcum toplam = yeni + eski;

            Assert.AreEqual(0.4, fark.Deger, 0.001);
            Assert.AreEqual(30.0, toplam.Deger, 0.001);
            Assert.IsTrue(yeni > eski);
            Assert.IsTrue(eski < yeni);
            Assert.IsTrue(yeni != eski);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Test09_Olcum_FarkliBirimCikarma_ArgumentExceptionFirlatir()
        {
            var a = new Olcum(15.0, "g/dL");
            var b = new Olcum(100.0, "mg/dL");
            var _ = a - b;
        }

        [TestMethod]
        public void Test10_KanTahlili_NormalVeSinirDegerleri()
        {
            var refKan = new ReferansAraligi(1, "Erkek", new Olcum(13.5, "g/dL"), new Olcum(17.5, "g/dL"));
            var normal = new KanTahlili(1, "Hemoglobin", new Olcum(14.5, "g/dL"), refKan, "Eritrosit");
            var altSinir = new KanTahlili(1, "Hemoglobin", new Olcum(13.5, "g/dL"), refKan, "Eritrosit");
            var ustSinir = new KanTahlili(1, "Hemoglobin", new Olcum(17.5, "g/dL"), refKan, "Eritrosit");

            Assert.AreEqual("Normal", normal.SonucDegerlendir());
            Assert.AreEqual("Normal", altSinir.SonucDegerlendir());
            Assert.AreEqual("Normal", ustSinir.SonucDegerlendir());
        }

        [TestMethod]
        public void Test11_KanTahlili_DusukVeKritikYuksekKontrolu()
        {
            var refGlukoz = new ReferansAraligi(4, "Genel", new Olcum(70, "mg/dL"), new Olcum(100, "mg/dL"));
            var kritikYuksek = new KanTahlili(4, "Açlık Glukoz", new Olcum(165, "mg/dL"), refGlukoz, "Biyokimya");
            var dusuk = new KanTahlili(4, "Açlık Glukoz", new Olcum(60, "mg/dL"), refGlukoz, "Biyokimya");

            Assert.AreEqual("Yüksek (Kritik)", kritikYuksek.SonucDegerlendir());
            Assert.AreEqual("Düşük", dusuk.SonucDegerlendir());
        }

        [TestMethod]
        public void Test12_IdrarTahlili_SifirTabanliPozitiflik()
        {
            var refIdrar = new ReferansAraligi(9, "Genel", new Olcum(0, "mg/dL"), new Olcum(15, "mg/dL"));
            var pozitif = new IdrarTahlili(9, "İdrar Proteini", new Olcum(35, "mg/dL"), refIdrar, "Kimyasal");
            Assert.AreEqual("Yüksek (Pozitif)", pozitif.SonucDegerlendir());
        }

        [TestMethod]
        public void Test13_HormonTahlili_YuksekVeDusukYorumu()
        {
            var refTsh = new ReferansAraligi(12, "Genel", new Olcum(0.4, "mIU/L"), new Olcum(4.0, "mIU/L"));
            var yuksek = new HormonTahlili(12, "TSH", new Olcum(6.8, "mIU/L"), refTsh, "TSH", "mIU/L", "Tiroid");
            var dusuk = new HormonTahlili(12, "TSH", new Olcum(0.2, "mIU/L"), refTsh, "TSH", "mIU/L", "Tiroid");

            Assert.AreEqual("Yüksek (Hormonal Artış)", yuksek.SonucDegerlendir());
            Assert.AreEqual("Düşük (Hormonal Eksiklik)", dusuk.SonucDegerlendir());
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Test14_Tahlil_BirimUyusmazligi_ArgumentExceptionFirlatir()
        {
            var refHgb = new ReferansAraligi(1, "Genel", new Olcum(12, "g/dL"), new Olcum(17.5, "g/dL"));
            new KanTahlili(1, "Hemoglobin", new Olcum(14, "mg/dL"), refHgb);
        }

        [TestMethod]
        public void Test15_PolimorfikListe_HerSinifKendiOverrideMetodunuCagirir()
        {
            var liste = new List<Tahlil>
            {
                new KanTahlili(1, "Glukoz", new Olcum(165, "mg/dL"), new ReferansAraligi(4, "Genel", new Olcum(70, "mg/dL"), new Olcum(100, "mg/dL")), "Biyokimya"),
                new IdrarTahlili(9, "Protein", new Olcum(35, "mg/dL"), new ReferansAraligi(9, "Genel", new Olcum(0, "mg/dL"), new Olcum(15, "mg/dL")), "Kimyasal"),
                new HormonTahlili(12, "TSH", new Olcum(2.0, "mIU/L"), new ReferansAraligi(12, "Genel", new Olcum(0.4, "mIU/L"), new Olcum(4.0, "mIU/L")), "TSH", "mIU/L", "Tiroid")
            };

            Assert.IsTrue(liste[0].RaporSatiriOlustur().StartsWith("[KAN - Biyokimya]"));
            Assert.IsTrue(liste[1].RaporSatiriOlustur().StartsWith("[İDRAR - Kimyasal]"));
            Assert.IsTrue(liste[2].RaporSatiriOlustur().StartsWith("[HORMON - Tiroid"));
        }

        [TestMethod]
        public void Test16_SonucSinifi_OverloadKurucularVeDoğrulama()
        {
            var s1 = new Sonuc(1, new Olcum(14.2, "g/dL"));
            Assert.AreEqual("Beklemede", s1.Durum);

            var s2 = new Sonuc(5, 2, 1, new Olcum(14.2, "g/dL"), "Normal", DateTime.Today);
            Assert.AreEqual(5, s2.SonucID);
            Assert.AreEqual("Normal", s2.Durum);
        }

        [TestMethod]
        public void Test17_OnayLoglayici_IDisposableVeYikiciLogYazar()
        {
            string tempLog = Path.Combine(Path.GetTempPath(), $"lab_test_{Guid.NewGuid():N}.txt");
            try
            {
                using (var logger = new OnayLoglayici(tempLog))
                {
                    logger.LogYaz(42, "Test doktor onayı");
                }

                string icerik = File.ReadAllText(tempLog);
                Assert.IsTrue(icerik.Contains("TahlilID: 42 ONAYLANDI"));
                Assert.IsTrue(icerik.Contains("Log akışı güvenli şekilde kapatıldı."));
            }
            finally
            {
                if (File.Exists(tempLog)) File.Delete(tempLog);
            }
        }

        [TestMethod]
        [ExpectedException(typeof(ObjectDisposedException))]
        public void Test18_OnayLoglayici_DisposeSonrasiKullanim_HataVerir()
        {
            string tempLog = Path.Combine(Path.GetTempPath(), $"lab_disp_{Guid.NewGuid():N}.txt");
            try
            {
                var logger = new OnayLoglayici(tempLog);
                logger.Dispose();
                logger.LogYaz(1, "Sonradan yazma denemesi");
            }
            finally
            {
                if (File.Exists(tempLog)) File.Delete(tempLog);
            }
        }

        [TestMethod]
        public void Test19_QrKodUretici_GecerliBitmapUretir()
        {
            using (Bitmap bmp = QrKodUretici.Olustur("http://192.168.1.20:51234/qr?t=ABCD123456", 240))
            {
                Assert.IsNotNull(bmp);
                Assert.IsTrue(bmp.Width >= 150);
                Assert.AreEqual(bmp.Width, bmp.Height);
            }
        }

        [TestMethod]
        public void Test20_QrGirisSunucusu_DoktorGirisiniOnaylar()
        {
            using (var srv = new QrGirisSunucusu())
            {
                srv.Baslat();
                string url = srv.UrlOlustur("127.0.0.1");
                string token = srv.Token;

                QrGirisSonucu yakalanan = null;
                var sinyal = new ManualResetEventSlim(false);
                srv.GirisOnaylandi += (s, e) =>
                {
                    yakalanan = e;
                    sinyal.Set();
                };

                using (var wc = new WebClient { Encoding = Encoding.UTF8 })
                {
                    string html = wc.DownloadString(url);
                    Assert.IsTrue(html.Contains("LabTahlil QR Giriş"));

                    var form = new NameValueCollection
                    {
                        { "token", token },
                        { "tur", "doktor" },
                        { "kadi", "doktor" },
                        { "sifre", "1234" }
                    };
                    byte[] resp = wc.UploadValues($"http://127.0.0.1:{srv.Port}/onayla", "POST", form);
                    string respHtml = Encoding.UTF8.GetString(resp);
                    Assert.IsTrue(respHtml.Contains("giriş onaylandı"));
                }

                Assert.IsTrue(sinyal.Wait(2000));
                Assert.IsNotNull(yakalanan);
                Assert.AreEqual("Doktor", yakalanan.Rol);
            }
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void Test21_RaporYazdirici_BosTabloIlePdfIstendiginde_HataVerir()
        {
            RaporYazdirici.PdfOlarakKaydet(new DataTable());
        }

        [TestMethod]
        public void Test22_YerelAiYorumlayici_DoktorModu_TaslakNotVeDetayUretir()
        {
            DataTable dt = OrnekAiDetayTablosuOlustur();
            IYapayZekaYorumlayici ai = new YerelAkilliYorumlayici();
            AiYorumSonucu sonuc = ai.YorumlaAsync(YorumRolModu.Doktor, dt, null).GetAwaiter().GetResult();

            Assert.IsFalse(sonuc.GeminiKullanildi);
            Assert.IsFalse(string.IsNullOrWhiteSpace(sonuc.OzetBaslik));
            Assert.IsTrue(sonuc.DetayliYorum.Contains("KRİTİK BULGULAR"));
            Assert.IsFalse(string.IsNullOrWhiteSpace(sonuc.TaslakDoktorNotu));
            Assert.IsTrue(sonuc.TaslakDoktorNotu.Length <= 240);
        }

        [TestMethod]
        public void Test23_YerelAiYorumlayici_HastaModu_SadeOzetVeUyariUretir()
        {
            DataTable dt = OrnekAiDetayTablosuOlustur();
            IYapayZekaYorumlayici ai = new YerelAkilliYorumlayici();
            AiYorumSonucu sonuc = ai.YorumlaAsync(YorumRolModu.Hasta, dt, null).GetAwaiter().GetResult();

            Assert.IsTrue(sonuc.DetayliYorum.Contains("doktorunuza danışınız"));
            Assert.AreEqual(string.Empty, sonuc.TaslakDoktorNotu);
        }

        private static DataTable OrnekAiDetayTablosuOlustur()
        {
            var dt = new DataTable();
            dt.Columns.Add("TahlilID", typeof(int));
            dt.Columns.Add("TahlilTarihi", typeof(DateTime));
            dt.Columns.Add("OnayDurumu", typeof(bool));
            dt.Columns.Add("DoktorNotu", typeof(string));
            dt.Columns.Add("AdSoyad", typeof(string));
            dt.Columns.Add("TCKimlikNo", typeof(string));
            dt.Columns.Add("DogumTarihi", typeof(DateTime));
            dt.Columns.Add("Cinsiyet", typeof(string));
            dt.Columns.Add("Kategori", typeof(string));
            dt.Columns.Add("TahlilAdi", typeof(string));
            dt.Columns.Add("Deger", typeof(double));
            dt.Columns.Add("Birim", typeof(string));
            dt.Columns.Add("Durum", typeof(string));
            dt.Columns.Add("AltSinir", typeof(double));
            dt.Columns.Add("UstSinir", typeof(double));

            dt.Rows.Add(5, new DateTime(2026, 12, 12), true, "", "Mehmet Kaya", "10000000382",
                new DateTime(1978, 1, 30), "Erkek", "Kan", "Açlık Glukoz", 165.0, "mg/dL", "Yüksek (Kritik)", 70.0, 100.0);
            dt.Rows.Add(5, new DateTime(2026, 12, 12), true, "", "Mehmet Kaya", "10000000382",
                new DateTime(1978, 1, 30), "Erkek", "Hormon", "TSH", 2.1, "mIU/L", "Normal", 0.4, 4.0);
            return dt;
        }
    }
}
