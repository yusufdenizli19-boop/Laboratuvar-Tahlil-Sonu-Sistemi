using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using LabSistemi.Models;

namespace WindowsFormsApp1.Services
{
    public enum YorumRolModu
    {
        Doktor,
        Hasta
    }

    public sealed class AiYorumSonucu
    {
        public string Kaynak { get; set; }
        public string OzetBaslik { get; set; }
        public string DetayliYorum { get; set; }
        public string TaslakDoktorNotu { get; set; }
        public bool GeminiKullanildi { get; set; }
    }

    public interface IYapayZekaYorumlayici
    {
        Task<AiYorumSonucu> YorumlaAsync(YorumRolModu rol, DataTable tahlilDetayi, DataTable hastaGecmisi);
    }

    /// <summary>
    /// API anahtarı olmadan veya çevrimdışı ortamda çalışan kural + istatistik destekli yerel klinik analiz motoru.
    /// </summary>
    internal sealed class YerelAkilliYorumlayici : IYapayZekaYorumlayici
    {
        public Task<AiYorumSonucu> YorumlaAsync(YorumRolModu rol, DataTable tahlilDetayi, DataTable hastaGecmisi)
        {
            if (tahlilDetayi == null || tahlilDetayi.Rows.Count == 0)
                throw new InvalidOperationException("Yorumlanacak tahlil sonucu bulunamadı.");

            DataRow ilk = tahlilDetayi.Rows[0];
            string adSoyad = Convert.ToString(ilk["AdSoyad"]);
            string cinsiyet = Convert.ToString(ilk["Cinsiyet"]);
            DateTime tahlilTarihi = Convert.ToDateTime(ilk["TahlilTarihi"]);

            var normaller = new List<string>();
            var yuksekler = new List<string>();
            var dusukler = new List<string>();
            var kritikler = new List<string>();
            var oneriler = new List<string>();

            foreach (DataRow r in tahlilDetayi.Rows)
            {
                string ad = Convert.ToString(r["TahlilAdi"]);
                string deger = Convert.ToString(r["Deger"]);
                string birim = Convert.ToString(r["Birim"]);
                string durum = Convert.ToString(r["Durum"]);
                string refAralik = (r["AltSinir"] == DBNull.Value || r["UstSinir"] == DBNull.Value)
                    ? "-"
                    : $"{r["AltSinir"]} - {r["UstSinir"]} {birim}";

                string ozet = $"{ad}: {deger} {birim} (Ref: {refAralik}) -> {durum}";

                if (durum == "Normal")
                {
                    normaller.Add(ozet);
                }
                else if (durum.Contains("Kritik"))
                {
                    kritikler.Add(ozet);
                }
                else if (durum.Contains("Yüksek"))
                {
                    yuksekler.Add(ozet);
                }
                else if (durum.Contains("Düşük"))
                {
                    dusukler.Add(ozet);
                }

                KlinikOneriEkle(ad, durum, rol, oneriler);
            }

            List<string> degisimNotlari = GecmisKarsilastir(tahlilDetayi, hastaGecmisi);

            var sb = new StringBuilder();
            string baslik;
            string taslakNot;

            if (rol == YorumRolModu.Doktor)
            {
                baslik = kritikler.Count > 0
                    ? $"Öncelikli Klinik İnceleme — {adSoyad} ({tahlilTarihi:dd.MM.yyyy})"
                    : $"Klinik Tahlil Değerlendirmesi — {adSoyad} ({tahlilTarihi:dd.MM.yyyy})";

                sb.AppendLine($"Hasta: {adSoyad} ({cinsiyet}) | Toplam Parametre: {tahlilDetayi.Rows.Count}");
                sb.AppendLine($"Normal: {normaller.Count} | Düşük: {dusukler.Count} | Yüksek: {yuksekler.Count} | Kritik: {kritikler.Count}");
                sb.AppendLine();

                if (kritikler.Count > 0)
                {
                    sb.AppendLine("KRİTİK BULGULAR:");
                    foreach (string k in kritikler) sb.AppendLine("  • " + k);
                    sb.AppendLine();
                }

                if (yuksekler.Count > 0 || dusukler.Count > 0)
                {
                    sb.AppendLine("REFERANS DIŞI PARAMETRELER:");
                    foreach (string y in yuksekler) sb.AppendLine("  • " + y);
                    foreach (string d in dusukler) sb.AppendLine("  • " + d);
                    sb.AppendLine();
                }

                if (normaller.Count > 0)
                {
                    sb.AppendLine("NORMAL PARAMETRELER:");
                    foreach (string n in normaller) sb.AppendLine("  • " + n);
                    sb.AppendLine();
                }

                if (degisimNotlari.Count > 0)
                {
                    sb.AppendLine("GEÇMİŞ DÖNEM DEĞİŞİM ANALİZİ (Olcum - Olcum):");
                    foreach (string dg in degisimNotlari) sb.AppendLine("  • " + dg);
                    sb.AppendLine();
                }

                if (oneriler.Count > 0)
                {
                    sb.AppendLine("KLİNİK TAKİP ÖNERİLERİ:");
                    foreach (string o in oneriler.Distinct()) sb.AppendLine("  • " + o);
                }

                taslakNot = TaslakNotUret(kritikler.Count, yuksekler.Count, dusukler.Count, normaller.Count, oneriler);
            }
            else
            {
                baslik = $"Sayın {adSoyad}, Tahlil Sonuç Özetiniz ({tahlilTarihi:dd.MM.yyyy})";
                sb.AppendLine($"İncelenen {tahlilDetayi.Rows.Count} parametrenin {normaller.Count} tanesi normal referans aralığındadır.");
                sb.AppendLine();

                if (kritikler.Count == 0 && yuksekler.Count == 0 && dusukler.Count == 0)
                {
                    sb.AppendLine("Tüm ölçümleriniz beklenen referans sınırları içerisinde görünüyor.");
                }
                else
                {
                    sb.AppendLine("DİKKAT EDİLMESİ GEREKEN ÖLÇÜMLER:");
                    foreach (string k in kritikler) sb.AppendLine("  • " + k + " (Öncelikli doktor değerlendirmesi önerilir)");
                    foreach (string y in yuksekler) sb.AppendLine("  • " + y);
                    foreach (string d in dusukler) sb.AppendLine("  • " + d);
                    sb.AppendLine();
                }

                if (degisimNotlari.Count > 0)
                {
                    sb.AppendLine("ÖNCEKİ TAHLİLLERİNİZLE KARŞILAŞTIRMA:");
                    foreach (string dg in degisimNotlari) sb.AppendLine("  • " + dg);
                    sb.AppendLine();
                }

                if (oneriler.Count > 0)
                {
                    sb.AppendLine("GENEL BİLGİLENDİRME:");
                    foreach (string o in oneriler.Distinct()) sb.AppendLine("  • " + o);
                    sb.AppendLine();
                }

                sb.AppendLine("Not: Bu özet yapay zekâ destekli ön bilgilendirmedir; kesin tıbbi tanı ve tedavi için doktorunuza danışınız.");
                taslakNot = string.Empty;
            }

            return Task.FromResult(new AiYorumSonucu
            {
                Kaynak = "Yerel Akıllı Analiz Motoru",
                OzetBaslik = baslik,
                DetayliYorum = sb.ToString().Trim(),
                TaslakDoktorNotu = taslakNot,
                GeminiKullanildi = false
            });
        }

        private static void KlinikOneriEkle(string tahlilAdi, string durum, YorumRolModu rol, List<string> oneriler)
        {
            if (durum == "Normal") return;

            string ad = tahlilAdi.ToLowerInvariant();
            if (ad.Contains("glukoz") && durum.Contains("Yüksek"))
            {
                oneriler.Add(rol == YorumRolModu.Doktor
                    ? "Glukoz yüksekliği: Açlık kan şekeri tekrarı ve HbA1c istenmesi değerlendirilebilir."
                    : "Kan şekeri değeriniz referans üstünde; beslenme düzeni ve doktor kontrolü önerilir.");
            }
            else if (ad.Contains("hemoglobin") && durum.Contains("Düşük"))
            {
                oneriler.Add(rol == YorumRolModu.Doktor
                    ? "Hemoglobin düşüklüğü: Ferritin, demir ve B12 parametreleri ile anemi takibi önerilir."
                    : "Hemoglobin değeriniz referansın altında; demir/vitamin değerlendirmesi için hekiminizle görüşün.");
            }
            else if ((ad.Contains("tsh") || ad.Contains("t4")) && durum != "Normal")
            {
                oneriler.Add(rol == YorumRolModu.Doktor
                    ? "Tiroid fonksiyon sapması: Endokrinoloji korelasyonu ve 6-8 hafta kontrolü önerilir."
                    : "Tiroid hormon değeriniz referans dışında; endokrin / dahiliye hekimi görüşü önerilir.");
            }
            else if (ad.Contains("vitamin d") && durum.Contains("Düşük"))
            {
                oneriler.Add(rol == YorumRolModu.Doktor
                    ? "Vitamin D eksikliği: D vitamini replasman dozu planlanması ve 3 ay sonra kontrol önerilir."
                    : "D vitamini seviyeniz düşük; hekiminizin önereceği takviye ve güneş ışığı faydalı olabilir.");
            }
            else if ((ad.Contains("kreatinin") || ad.Contains("üre") || ad.Contains("idrar")) && durum != "Normal")
            {
                oneriler.Add(rol == YorumRolModu.Doktor
                    ? "Renal/idrar bulgusu: Hidrasyon sorgulaması, tam idrar tekrarı ve böbrek fonksiyon takibi önerilir."
                    : "İdrar veya böbrek parametrenizde referans dışı değer var; yeterli su tüketimi ve hekim kontrolü önerilir.");
            }
            else
            {
                oneriler.Add(rol == YorumRolModu.Doktor
                    ? $"{tahlilAdi} ({durum}): Klinik bulgularla birlikte değerlendirilmesi ve kontrol ölçümü önerilir."
                    : $"{tahlilAdi} değeriniz referans aralığı dışında; doktorunuzla sonuçları paylaşmanız önerilir.");
            }
        }

        private static List<string> GecmisKarsilastir(DataTable guncelDetay, DataTable hastaGecmisi)
        {
            var notlar = new List<string>();
            if (hastaGecmisi == null || hastaGecmisi.Rows.Count == 0) return notlar;

            int guncelTahlilId = Convert.ToInt32(guncelDetay.Rows[0]["TahlilID"]);
            DateTime guncelTarih = Convert.ToDateTime(guncelDetay.Rows[0]["TahlilTarihi"]);

            foreach (DataRow r in guncelDetay.Rows)
            {
                string ad = Convert.ToString(r["TahlilAdi"]);
                string birim = Convert.ToString(r["Birim"]);
                double guncelDeger = Convert.ToDouble(r["Deger"]);

                DataRow onceki = hastaGecmisi.AsEnumerable()
                    .Where(x => Convert.ToString(x["TahlilAdi"]) == ad
                             && Convert.ToInt32(x["TahlilID"]) != guncelTahlilId
                             && Convert.ToDateTime(x["TahlilTarihi"]) <= guncelTarih)
                    .OrderByDescending(x => Convert.ToDateTime(x["TahlilTarihi"]))
                    .FirstOrDefault();

                if (onceki == null) continue;

                try
                {
                    var oGuncel = new Olcum(guncelDeger, birim);
                    var oOnceki = new Olcum(Convert.ToDouble(onceki["Deger"]), Convert.ToString(onceki["Birim"]));
                    Olcum fark = oGuncel - oOnceki;
                    string yon = fark.Deger > 0 ? $"+{fark} artış" : (fark.Deger < 0 ? $"{fark} azalış" : "değişim yok");
                    DateTime oncekiTarih = Convert.ToDateTime(onceki["TahlilTarihi"]);
                    notlar.Add($"{ad}: {oncekiTarih:dd.MM.yyyy} ({oOnceki}) → {guncelTarih:dd.MM.yyyy} ({oGuncel}) [{yon}]");
                }
                catch
                {
                    // Birim uyuşmazlığı varsa karşılaştırmayı atla
                }
            }

            return notlar;
        }

        private static string TaslakNotUret(int kritik, int yuksek, int dusuk, int normal, List<string> oneriler)
        {
            string ozet;
            if (kritik == 0 && yuksek == 0 && dusuk == 0)
            {
                ozet = $"Tüm ({normal}) tahlil parametreleri normal referans aralığındadır.";
            }
            else
            {
                var parcalar = new List<string>();
                if (kritik > 0) parcalar.Add($"{kritik} kritik");
                if (yuksek > 0) parcalar.Add($"{yuksek} yüksek");
                if (dusuk > 0) parcalar.Add($"{dusuk} düşük");
                string ilkOneri = oneriler.Count > 0 ? " " + oneriler[0] : string.Empty;
                ozet = $"Sonuçlarda {string.Join(", ", parcalar)} bulgu izlendi.{ilkOneri}";
            }

            return ozet.Length > 240 ? ozet.Substring(0, 237) + "..." : ozet;
        }
    }

    /// <summary>
    /// Google Gemini REST API (generateContent) üzerinden gerçek yapay zekâ tahlil yorumu üreten istemci.
    /// </summary>
    internal sealed class GeminiTahlilYorumlayici : IYapayZekaYorumlayici
    {
        private static readonly HttpClient Http = new HttpClient { Timeout = TimeSpan.FromSeconds(25) };
        private readonly string _apiKey;
        private readonly string _model;

        public GeminiTahlilYorumlayici(string apiKey, string model = "gemini-3.5-flash-lite")
        {
            if (string.IsNullOrWhiteSpace(apiKey))
                throw new ArgumentException("Gemini API anahtarı boş olamaz.");
            _apiKey = apiKey.Trim();
            _model = string.IsNullOrWhiteSpace(model) ? "gemini-3.5-flash-lite" : model.Trim();
        }

        public async Task<AiYorumSonucu> YorumlaAsync(YorumRolModu rol, DataTable tahlilDetayi, DataTable hastaGecmisi)
        {
            if (tahlilDetayi == null || tahlilDetayi.Rows.Count == 0)
                throw new InvalidOperationException("Yorumlanacak tahlil sonucu bulunamadı.");

            string prompt = PromptOlustur(rol, tahlilDetayi, hastaGecmisi);
            string url = $"https://generativelanguage.googleapis.com/v1beta/models/{_model}:generateContent?key={Uri.EscapeDataString(_apiKey)}";

            var payload = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[] { new { text = prompt } }
                    }
                },
                generationConfig = new
                {
                    responseMimeType = "application/json",
                    temperature = 0.3
                }
            };

            string jsonBody = JsonSerializer.Serialize(payload);
            using (var content = new StringContent(jsonBody, Encoding.UTF8, "application/json"))
            using (HttpResponseMessage resp = await Http.PostAsync(url, content).ConfigureAwait(false))
            {
                string respText = await resp.Content.ReadAsStringAsync().ConfigureAwait(false);
                if (!resp.IsSuccessStatusCode)
                    throw new InvalidOperationException($"Gemini API hatası ({(int)resp.StatusCode}): {respText}");

                return YanitiCoze(respText);
            }
        }

        private static string PromptOlustur(YorumRolModu rol, DataTable detay, DataTable gecmis)
        {
            DataRow ilk = detay.Rows[0];
            var sb = new StringBuilder();
            sb.AppendLine(rol == YorumRolModu.Doktor
                ? "Sen deneyimli bir klinik laboratuvar asistanısın. Aşağıdaki tahlil sonuçlarını DOKTOR için profesyonel, kısa ve net Türkçe klinik ön değerlendirme olarak yorumla."
                : "Sen empatik bir sağlık bilgilendirme asistanısın. Aşağıdaki tahlil sonuçlarını HASTA için sade, anlaşılır Türkçe ile özetle. Kesin tanı koyma ve sonuna mutlaka 'Bu özet bilgilendirme amaçlıdır; kesin tanı ve tedavi için doktorunuza danışınız.' cümlesini ekle.");

            sb.AppendLine();
            sb.AppendLine($"Hasta: {ilk["AdSoyad"]}, Cinsiyet: {ilk["Cinsiyet"]}, Tahlil Tarihi: {Convert.ToDateTime(ilk["TahlilTarihi"]):dd.MM.yyyy HH:mm}");
            sb.AppendLine("Güncel Sonuçlar:");
            foreach (DataRow r in detay.Rows)
            {
                sb.AppendLine($"- [{r["Kategori"]}] {r["TahlilAdi"]}: {r["Deger"]} {r["Birim"]} (Ref: {r["AltSinir"]} - {r["UstSinir"]}) => Durum: {r["Durum"]}");
            }

            if (gecmis != null && gecmis.Rows.Count > 0)
            {
                sb.AppendLine("Hastanın Geçmiş Kayıtları (en güncel 10 kayıt):");
                foreach (DataRow r in gecmis.AsEnumerable().Take(10))
                {
                    sb.AppendLine($"- {Convert.ToDateTime(r["TahlilTarihi"]):dd.MM.yyyy}: {r["TahlilAdi"]} = {r["Deger"]} {r["Birim"]} ({r["Durum"]})");
                }
            }

            sb.AppendLine();
            sb.AppendLine("Yanıtı YALNIZCA şu JSON formatında döndür:");
            sb.AppendLine(@"{""OzetBaslik"": ""kısa başlık"", ""DetayliYorum"": ""maddeli detaylı Türkçe analiz"", ""TaslakDoktorNotu"": ""en fazla 200 karakterlik tek cümle doktor onay notu""}");
            return sb.ToString();
        }

        private AiYorumSonucu YanitiCoze(string rawResponse)
        {
            using (JsonDocument outer = JsonDocument.Parse(rawResponse))
            {
                string text = outer.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text")
                    .GetString();

                using (JsonDocument inner = JsonDocument.Parse(text))
                {
                    JsonElement root = inner.RootElement;
                    string baslik = root.TryGetProperty("OzetBaslik", out JsonElement b) ? b.GetString() : "Gemini AI Yorumu";
                    string detay = root.TryGetProperty("DetayliYorum", out JsonElement d) ? d.GetString() : text;
                    string not = root.TryGetProperty("TaslakDoktorNotu", out JsonElement n) ? n.GetString() : string.Empty;

                    if (not != null && not.Length > 240)
                        not = not.Substring(0, 237) + "...";

                    return new AiYorumSonucu
                    {
                        Kaynak = $"Gemini AI ({_model})",
                        OzetBaslik = baslik,
                        DetayliYorum = detay,
                        TaslakDoktorNotu = not ?? string.Empty,
                        GeminiKullanildi = true
                    };
                }
            }
        }
    }

    /// <summary>
    /// Gemini API anahtarı varsa bulut AI, yoksa veya erişilemezse Yerel Akıllı Analiz Motorunu çalıştıran cephe servisi.
    /// </summary>
    internal static class AkilliYorumServisi
    {
        private static readonly string AnahtarDosyaYolu =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "gemini_api_key.txt");

        public static string AnahtarGetir()
        {
            try
            {
                if (File.Exists(AnahtarDosyaYolu))
                {
                    string fileKey = File.ReadAllText(AnahtarDosyaYolu).Trim();
                    if (!string.IsNullOrWhiteSpace(fileKey))
                        return fileKey;
                }
            }
            catch
            {
                // Dosya okunamazsa App.config ve env değişkenine düş
            }

            string cfgKey = ConfigurationManager.AppSettings["GeminiApiKey"];
            if (!string.IsNullOrWhiteSpace(cfgKey))
                return cfgKey.Trim();

            string envKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
            return string.IsNullOrWhiteSpace(envKey) ? string.Empty : envKey.Trim();
        }

        public static void AnahtarKaydet(string apiKey)
        {
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                if (File.Exists(AnahtarDosyaYolu))
                    File.Delete(AnahtarDosyaYolu);
                return;
            }

            File.WriteAllText(AnahtarDosyaYolu, apiKey.Trim(), Encoding.UTF8);
        }

        public static async Task<AiYorumSonucu> YorumlaAsync(YorumRolModu rol, DataTable tahlilDetayi, DataTable hastaGecmisi)
        {
            string apiKey = AnahtarGetir();
            string model = ConfigurationManager.AppSettings["GeminiModel"];

            if (!string.IsNullOrWhiteSpace(apiKey))
            {
                try
                {
                    IYapayZekaYorumlayici gemini = new GeminiTahlilYorumlayici(apiKey, model);
                    return await gemini.YorumlaAsync(rol, tahlilDetayi, hastaGecmisi).ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    IYapayZekaYorumlayici yerel = new YerelAkilliYorumlayici();
                    AiYorumSonucu yedek = await yerel.YorumlaAsync(rol, tahlilDetayi, hastaGecmisi).ConfigureAwait(false);
                    yedek.Kaynak = "Yerel Akıllı Analiz Motoru (Gemini bağlantısı başarısız)";
                    yedek.DetayliYorum = $"[Not: Gemini API çağrısı başarısız olduğu için yerel analiz kullanıldı: {ex.Message}]\r\n\r\n" + yedek.DetayliYorum;
                    return yedek;
                }
            }

            IYapayZekaYorumlayici varsayilan = new YerelAkilliYorumlayici();
            return await varsayilan.YorumlaAsync(rol, tahlilDetayi, hastaGecmisi).ConfigureAwait(false);
        }
    }
}
