using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using LabSistemi.Models;

namespace LabSistemi.DataAccess
{
    public class VeriTabani : IDisposable
    {
        private readonly string _connStr = @"Server=.\SQLEXPRESS;Database=LaboratuvarDB;Trusted_Connection=True;TrustServerCertificate=True;";
        private SqlConnection _conn;
        private bool _disposed = false;
        private static bool _semaKontrolEdildi = false;

        public VeriTabani()
        {
            var cfg = ConfigurationManager.ConnectionStrings["LabDB"];
            _connStr = (cfg != null && !string.IsNullOrWhiteSpace(cfg.ConnectionString))
                ? cfg.ConnectionString
                : @"Server=.\SQLEXPRESS;Database=LaboratuvarDB;Trusted_Connection=True;TrustServerCertificate=True;";

            _conn = new SqlConnection(_connStr);
        }

        private SqlConnection BaglantiAc()
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(VeriTabani));
            if (_conn.State == ConnectionState.Broken)
                _conn.Close();
            if (_conn.State != ConnectionState.Open)
                _conn.Open();

            if (!_semaKontrolEdildi)
            {
                _semaKontrolEdildi = true;
                EksikKolonlariTamamla();
            }

            return _conn;
        }

        private void EksikKolonlariTamamla()
        {
            try
            {
                const string sql = @"
                    IF OBJECT_ID('dbo.TahlilTurleri', 'U') IS NOT NULL AND COL_LENGTH('dbo.TahlilTurleri', 'AltParametre') IS NULL
                        ALTER TABLE dbo.TahlilTurleri ADD AltParametre NVARCHAR(60) NULL;
                    IF OBJECT_ID('dbo.Tahliller', 'U') IS NOT NULL AND COL_LENGTH('dbo.Tahliller', 'DoktorNotu') IS NULL
                        ALTER TABLE dbo.Tahliller ADD DoktorNotu NVARCHAR(250) NULL;";
                using (var cmd = new SqlCommand(sql, _conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
            catch
            {
                // Şema güncelleme yetkisi yoksa sorguların normal akışını kesme
            }
        }

        public bool BaglantiTestEt(out string hataMesaji)
        {
            try
            {
                BaglantiAc();
                hataMesaji = string.Empty;
                return true;
            }
            catch (Exception ex)
            {
                hataMesaji = ex.Message;
                return false;
            }
        }

        // ===================== HASTA CRUD =====================
        public void HastaEkle(Hasta h)
        {
            if (h is null) throw new ArgumentNullException(nameof(h));
            const string sql = "INSERT INTO Hastalar (TCKimlikNo, AdSoyad, DogumTarihi, Cinsiyet) VALUES (@tc, @ad, @dt, @cins)";
            try
            {
                using (var cmd = new SqlCommand(sql, BaglantiAc()))
                {
                    cmd.Parameters.AddWithValue("@tc", h.TCKimlikNo);
                    cmd.Parameters.AddWithValue("@ad", h.AdSoyad);
                    cmd.Parameters.AddWithValue("@dt", (object)h.DogumTarihi ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@cins", h.Cinsiyet ?? "Genel");
                    cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                throw new InvalidOperationException("Bu TC Kimlik Numarası ile kayıtlı bir hasta zaten mevcut.", ex);
            }
        }

        public void HastaGuncelle(Hasta h)
        {
            if (h is null) throw new ArgumentNullException(nameof(h));
            if (h.HastaID <= 0) throw new ArgumentException("Güncellenecek hasta ID geçersiz.");

            const string sql = @"UPDATE Hastalar 
                                 SET TCKimlikNo = @tc, AdSoyad = @ad, DogumTarihi = @dt, Cinsiyet = @cins
                                 WHERE HastaID = @id";
            try
            {
                using (var cmd = new SqlCommand(sql, BaglantiAc()))
                {
                    cmd.Parameters.AddWithValue("@id", h.HastaID);
                    cmd.Parameters.AddWithValue("@tc", h.TCKimlikNo);
                    cmd.Parameters.AddWithValue("@ad", h.AdSoyad);
                    cmd.Parameters.AddWithValue("@dt", (object)h.DogumTarihi ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@cins", h.Cinsiyet ?? "Genel");
                    cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                throw new InvalidOperationException("Bu TC Kimlik Numarası başka bir hastada zaten kayıtlı.", ex);
            }
        }

        public void HastaSil(int hastaId)
        {
            using (var cmd = new SqlCommand("DELETE FROM Hastalar WHERE HastaID = @id", BaglantiAc()))
            {
                cmd.Parameters.AddWithValue("@id", hastaId);
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable HastalariGetir(string arama = "")
        {
            const string sql = @"SELECT HastaID, TCKimlikNo, AdSoyad, DogumTarihi, Cinsiyet 
                                 FROM Hastalar 
                                 WHERE AdSoyad LIKE @ara OR TCKimlikNo LIKE @ara 
                                 ORDER BY HastaID DESC";
            using (var da = new SqlDataAdapter(sql, BaglantiAc()))
            {
                da.SelectCommand.Parameters.AddWithValue("@ara", $"%{(arama ?? string.Empty).Trim()}%");
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        /// <summary>
        /// TC Kimlik No ile hasta girişi için hasta kaydını getirir.
        /// </summary>
        public Hasta HastaTCileGetir(string tcKimlikNo)
        {
            string temizTc = (tcKimlikNo ?? string.Empty).Trim();
            if (temizTc.Length != 11 || !temizTc.All(char.IsDigit))
                throw new ArgumentException("TC Kimlik No 11 haneli rakamlardan oluşmalıdır.");

            const string sql = "SELECT TOP 1 HastaID, TCKimlikNo, AdSoyad, DogumTarihi, Cinsiyet FROM Hastalar WHERE TCKimlikNo = @tc";
            using (var cmd = new SqlCommand(sql, BaglantiAc()))
            {
                cmd.Parameters.AddWithValue("@tc", temizTc);
                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        DateTime? dt = dr["DogumTarihi"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["DogumTarihi"]);
                        string cinsiyet = Convert.ToString(dr["Cinsiyet"]);
                        Hasta h = dt.HasValue
                            ? new Hasta(Convert.ToString(dr["AdSoyad"]), Convert.ToString(dr["TCKimlikNo"]), dt.Value, cinsiyet)
                            : new Hasta(Convert.ToString(dr["AdSoyad"]), Convert.ToString(dr["TCKimlikNo"]));
                        h.HastaID = Convert.ToInt32(dr["HastaID"]);
                        return h;
                    }
                }
            }
            return null;
        }

        // ===================== TAHLİL TÜRLERİ CRUD =====================
        public DataTable TahlilTurleriGetir(string arama = "", string kategori = "Tümü")
        {
            const string sql = @"SELECT TahlilTurID, TahlilAdi, Kategori, Birim, ISNULL(AltParametre, '') AS AltParametre
                                 FROM TahlilTurleri
                                 WHERE (@ara = '' OR TahlilAdi LIKE '%' + @ara + '%' OR Birim LIKE '%' + @ara + '%')
                                   AND (@kat = 'Tümü' OR Kategori = @kat)
                                 ORDER BY Kategori, TahlilAdi";
            using (var da = new SqlDataAdapter(sql, BaglantiAc()))
            {
                da.SelectCommand.Parameters.AddWithValue("@ara", (arama ?? string.Empty).Trim());
                da.SelectCommand.Parameters.AddWithValue("@kat", string.IsNullOrWhiteSpace(kategori) ? "Tümü" : kategori);
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public void TahlilTuruEkle(string tahlilAdi, string kategori, string birim, string altParametre)
        {
            DogrulaTahlilTuru(tahlilAdi, kategori, birim);
            const string sql = @"INSERT INTO TahlilTurleri (TahlilAdi, Kategori, Birim, AltParametre)
                                 VALUES (@ad, @kat, @birim, @alt)";
            try
            {
                using (var cmd = new SqlCommand(sql, BaglantiAc()))
                {
                    cmd.Parameters.AddWithValue("@ad", tahlilAdi.Trim());
                    cmd.Parameters.AddWithValue("@kat", kategori.Trim());
                    cmd.Parameters.AddWithValue("@birim", birim.Trim());
                    cmd.Parameters.AddWithValue("@alt", string.IsNullOrWhiteSpace(altParametre) ? (object)DBNull.Value : altParametre.Trim());
                    cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                throw new InvalidOperationException("Bu tahlil adı zaten tanımlı.", ex);
            }
        }

        public void TahlilTuruGuncelle(int tahlilTurId, string tahlilAdi, string kategori, string birim, string altParametre)
        {
            if (tahlilTurId <= 0) throw new ArgumentException("Geçersiz Tahlil Türü ID.");
            DogrulaTahlilTuru(tahlilAdi, kategori, birim);

            const string sql = @"UPDATE TahlilTurleri
                                 SET TahlilAdi = @ad, Kategori = @kat, Birim = @birim, AltParametre = @alt
                                 WHERE TahlilTurID = @id";
            try
            {
                using (var cmd = new SqlCommand(sql, BaglantiAc()))
                {
                    cmd.Parameters.AddWithValue("@id", tahlilTurId);
                    cmd.Parameters.AddWithValue("@ad", tahlilAdi.Trim());
                    cmd.Parameters.AddWithValue("@kat", kategori.Trim());
                    cmd.Parameters.AddWithValue("@birim", birim.Trim());
                    cmd.Parameters.AddWithValue("@alt", string.IsNullOrWhiteSpace(altParametre) ? (object)DBNull.Value : altParametre.Trim());
                    cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                throw new InvalidOperationException("Bu tahlil adı başka bir tanımda zaten kullanılıyor.", ex);
            }
        }

        public void TahlilTuruSil(int tahlilTurId)
        {
            using (var cmd = new SqlCommand("DELETE FROM TahlilTurleri WHERE TahlilTurID = @id", BaglantiAc()))
            {
                cmd.Parameters.AddWithValue("@id", tahlilTurId);
                cmd.ExecuteNonQuery();
            }
        }

        private static void DogrulaTahlilTuru(string tahlilAdi, string kategori, string birim)
        {
            if (string.IsNullOrWhiteSpace(tahlilAdi))
                throw new ArgumentException("Tahlil adı boş olamaz.");
            if (kategori != "Kan" && kategori != "Idrar" && kategori != "Hormon")
                throw new ArgumentException("Kategori 'Kan', 'Idrar' veya 'Hormon' olmalıdır.");
            if (string.IsNullOrWhiteSpace(birim))
                throw new ArgumentException("Ölçüm birimi boş olamaz.");
        }

        // ===================== REFERANS ARALIKLARI CRUD =====================
        public DataTable ReferanslariGetir(string arama = "")
        {
            const string sql = @"SELECT r.ReferansID, r.TahlilTurID, tt.TahlilAdi, tt.Kategori, tt.Birim,
                                        r.Cinsiyet, r.AltSinir, r.UstSinir
                                 FROM ReferansAraliklari r
                                 INNER JOIN TahlilTurleri tt ON r.TahlilTurID = tt.TahlilTurID
                                 WHERE (@ara = '' OR tt.TahlilAdi LIKE '%' + @ara + '%' OR r.Cinsiyet LIKE '%' + @ara + '%')
                                 ORDER BY tt.Kategori, tt.TahlilAdi, r.Cinsiyet";
            using (var da = new SqlDataAdapter(sql, BaglantiAc()))
            {
                da.SelectCommand.Parameters.AddWithValue("@ara", (arama ?? string.Empty).Trim());
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public void ReferansEkle(ReferansAraligi r)
        {
            if (r is null) throw new ArgumentNullException(nameof(r));
            const string sql = @"INSERT INTO ReferansAraliklari (TahlilTurID, Cinsiyet, AltSinir, UstSinir)
                                 VALUES (@tid, @cins, @alt, @ust)";
            using (var cmd = new SqlCommand(sql, BaglantiAc()))
            {
                cmd.Parameters.AddWithValue("@tid", r.TahlilTurID);
                cmd.Parameters.AddWithValue("@cins", r.Cinsiyet);
                cmd.Parameters.AddWithValue("@alt", r.AltSinir.Deger);
                cmd.Parameters.AddWithValue("@ust", r.UstSinir.Deger);
                cmd.ExecuteNonQuery();
            }
        }

        public void ReferansGuncelle(ReferansAraligi r)
        {
            if (r is null) throw new ArgumentNullException(nameof(r));
            if (r.ReferansID <= 0) throw new ArgumentException("Geçersiz Referans ID.");

            const string sql = @"UPDATE ReferansAraliklari
                                 SET TahlilTurID = @tid, Cinsiyet = @cins, AltSinir = @alt, UstSinir = @ust
                                 WHERE ReferansID = @id";
            using (var cmd = new SqlCommand(sql, BaglantiAc()))
            {
                cmd.Parameters.AddWithValue("@id", r.ReferansID);
                cmd.Parameters.AddWithValue("@tid", r.TahlilTurID);
                cmd.Parameters.AddWithValue("@cins", r.Cinsiyet);
                cmd.Parameters.AddWithValue("@alt", r.AltSinir.Deger);
                cmd.Parameters.AddWithValue("@ust", r.UstSinir.Deger);
                cmd.ExecuteNonQuery();
            }
        }

        public void ReferansSil(int referansId)
        {
            using (var cmd = new SqlCommand("DELETE FROM ReferansAraliklari WHERE ReferansID = @id", BaglantiAc()))
            {
                cmd.Parameters.AddWithValue("@id", referansId);
                cmd.ExecuteNonQuery();
            }
        }

        public ReferansAraligi ReferansGetir(int tahlilTurId, string cinsiyet, string birim)
        {
            const string sql = @"SELECT TOP 1 * FROM ReferansAraliklari 
                                 WHERE TahlilTurID = @tid AND (Cinsiyet = @cins OR Cinsiyet = 'Genel')
                                 ORDER BY CASE WHEN Cinsiyet = @cins THEN 0 ELSE 1 END";
            using (var cmd = new SqlCommand(sql, BaglantiAc()))
            {
                cmd.Parameters.AddWithValue("@tid", tahlilTurId);
                cmd.Parameters.AddWithValue("@cins", string.IsNullOrWhiteSpace(cinsiyet) ? "Genel" : cinsiyet);

                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        var alt = new Olcum(Convert.ToDouble(dr["AltSinir"]), birim);
                        var ust = new Olcum(Convert.ToDouble(dr["UstSinir"]), birim);
                        return new ReferansAraligi(
                            Convert.ToInt32(dr["ReferansID"]),
                            tahlilTurId,
                            dr["Cinsiyet"].ToString(),
                            alt,
                            ust);
                    }
                }
            }
            throw new InvalidOperationException("Bu tahlil için referans aralığı tanımlanmamış!");
        }

        // ===================== TAHLİL & POLİMORFİK SONUÇ KAYDI =====================
        public DataTable TahlilleriListele(int? hastaId = null)
        {
            const string sql = @"SELECT t.TahlilID, t.HastaID, h.AdSoyad, h.TCKimlikNo, t.TahlilTarihi,
                                        t.OnayDurumu, ISNULL(t.DoktorNotu, '') AS DoktorNotu,
                                        COUNT(s.SonucID) AS SonucSayisi
                                 FROM Tahliller t
                                 INNER JOIN Hastalar h ON t.HastaID = h.HastaID
                                 LEFT JOIN Sonuclar s ON t.TahlilID = s.TahlilID
                                 WHERE (@hid IS NULL OR t.HastaID = @hid)
                                 GROUP BY t.TahlilID, t.HastaID, h.AdSoyad, h.TCKimlikNo, t.TahlilTarihi, t.OnayDurumu, t.DoktorNotu
                                 ORDER BY t.TahlilTarihi DESC";
            using (var da = new SqlDataAdapter(sql, BaglantiAc()))
            {
                da.SelectCommand.Parameters.AddWithValue("@hid", (object)hastaId ?? DBNull.Value);
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public void TahlilSil(int tahlilId)
        {
            using (var cmd = new SqlCommand("DELETE FROM Tahliller WHERE TahlilID = @id", BaglantiAc()))
            {
                cmd.Parameters.AddWithValue("@id", tahlilId);
                cmd.ExecuteNonQuery();
            }
        }

        public int TahlilVeSonuclariKaydet(int hastaId, List<Tahlil> tahlilListesi)
        {
            return TahlilVeSonuclariKaydet(hastaId, tahlilListesi, DateTime.Now);
        }

        public int TahlilVeSonuclariKaydet(int hastaId, List<Tahlil> tahlilListesi, DateTime tahlilTarihi)
        {
            if (hastaId <= 0) throw new ArgumentException("Geçerli bir hasta seçilmelidir.");
            if (tahlilListesi == null || tahlilListesi.Count == 0)
                throw new ArgumentException("Kaydedilecek en az bir tahlil sonucu bulunmalıdır.");

            using (var trans = BaglantiAc().BeginTransaction())
            {
                try
                {
                    const string sqlTahlil = @"INSERT INTO Tahliller (HastaID, TahlilTarihi, OnayDurumu)
                                               OUTPUT INSERTED.TahlilID VALUES (@hid, @tarih, 0)";
                    int yeniTahlilId;
                    using (var cmdT = new SqlCommand(sqlTahlil, _conn, trans))
                    {
                        cmdT.Parameters.AddWithValue("@hid", hastaId);
                        cmdT.Parameters.AddWithValue("@tarih", tahlilTarihi);
                        yeniTahlilId = (int)cmdT.ExecuteScalar();
                    }

                    foreach (var t in tahlilListesi)
                    {
                        // Çok şekilli (polymorphic) değerlendirme burada çağrılır
                        string durum = t.SonucDegerlendir();

                        const string sqlSonuc = @"INSERT INTO Sonuclar (TahlilID, TahlilTurID, Deger, Durum)
                                                  VALUES (@tid, @turId, @deg, @durum)";
                        using (var cmdS = new SqlCommand(sqlSonuc, _conn, trans))
                        {
                            cmdS.Parameters.AddWithValue("@tid", yeniTahlilId);
                            cmdS.Parameters.AddWithValue("@turId", t.TahlilTurID);
                            cmdS.Parameters.AddWithValue("@deg", t.SonucOlcum.Deger);
                            cmdS.Parameters.AddWithValue("@durum", durum);
                            cmdS.ExecuteNonQuery();
                        }
                    }

                    trans.Commit();
                    return yeniTahlilId;
                }
                catch
                {
                    trans.Rollback();
                    throw;
                }
            }
        }

        // Tahlil Onaylama + IDisposable Log
        public void TahlilOnayla(int tahlilId, string doktorNotu)
        {
            const string sql = "UPDATE Tahliller SET OnayDurumu = 1, DoktorNotu = @not WHERE TahlilID = @id";
            using (var cmd = new SqlCommand(sql, BaglantiAc()))
            {
                cmd.Parameters.AddWithValue("@id", tahlilId);
                cmd.Parameters.AddWithValue("@not", doktorNotu ?? string.Empty);
                cmd.ExecuteNonQuery();
            }

            using (var logger = new OnayLoglayici())
            {
                logger.LogYaz(tahlilId, doktorNotu);
            } // Dispose otomatik tetiklenir ve log kapatılır
        }

        // ===================== 5. HAFTA: FİLTRELEME VE RAPORLAR =====================
        public DataTable SonuclariFiltrele(string hastaAdi, string kategori, DateTime? tarih, bool sadeceAnormal)
        {
            return SonuclariFiltrele(hastaAdi, kategori, null, tarih, sadeceAnormal, null);
        }

        public DataTable SonuclariFiltrele(string hastaArama, string kategori, int? tahlilTurId, DateTime? tarih, bool sadeceAnormal, int? hastaId = null)
        {
            const string sql = @"SELECT s.SonucID, t.TahlilID, h.HastaID, h.AdSoyad, h.TCKimlikNo, t.TahlilTarihi,
                                        tt.TahlilTurID, tt.Kategori, tt.TahlilAdi, s.Deger, tt.Birim, s.Durum,
                                        t.OnayDurumu, ISNULL(t.DoktorNotu, '') AS DoktorNotu
                                 FROM Sonuclar s
                                 INNER JOIN Tahliller t ON s.TahlilID = t.TahlilID
                                 INNER JOIN Hastalar h ON t.HastaID = h.HastaID
                                 INNER JOIN TahlilTurleri tt ON s.TahlilTurID = tt.TahlilTurID
                                 WHERE (@hasta = '' OR h.AdSoyad LIKE '%' + @hasta + '%' OR h.TCKimlikNo LIKE '%' + @hasta + '%')
                                   AND (@hid IS NULL OR h.HastaID = @hid)
                                   AND (@kat = 'Tümü' OR tt.Kategori = @kat)
                                   AND (@turId IS NULL OR tt.TahlilTurID = @turId)
                                   AND (@tarih IS NULL OR CAST(t.TahlilTarihi AS DATE) = CAST(@tarih AS DATE))
                                   AND (@anormal = 0 OR s.Durum <> N'Normal')
                                 ORDER BY t.TahlilTarihi DESC, tt.TahlilAdi";

            using (var da = new SqlDataAdapter(sql, BaglantiAc()))
            {
                da.SelectCommand.Parameters.AddWithValue("@hasta", (hastaArama ?? string.Empty).Trim());
                da.SelectCommand.Parameters.AddWithValue("@hid", (object)hastaId ?? DBNull.Value);
                da.SelectCommand.Parameters.AddWithValue("@kat", string.IsNullOrWhiteSpace(kategori) ? "Tümü" : kategori);
                da.SelectCommand.Parameters.AddWithValue("@turId", (object)tahlilTurId ?? DBNull.Value);
                da.SelectCommand.Parameters.AddWithValue("@tarih", (object)tarih ?? DBNull.Value);
                da.SelectCommand.Parameters.AddWithValue("@anormal", sadeceAnormal ? 1 : 0);

                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable GunlukTahlilSayisiRaporu()
        {
            const string sql = @"SELECT CAST(t.TahlilTarihi AS DATE) AS Tarih,
                                        COUNT(DISTINCT t.TahlilID) AS ToplamTahlil,
                                        COUNT(DISTINCT CASE WHEN t.OnayDurumu = 1 THEN t.TahlilID END) AS Onaylanan,
                                        COUNT(DISTINCT CASE WHEN t.OnayDurumu = 0 THEN t.TahlilID END) AS Bekleyen,
                                        COUNT(s.SonucID) AS ToplamParametre,
                                        SUM(CASE WHEN s.Durum <> N'Normal' THEN 1 ELSE 0 END) AS AnormalSayisi
                                 FROM Tahliller t
                                 LEFT JOIN Sonuclar s ON t.TahlilID = s.TahlilID
                                 GROUP BY CAST(t.TahlilTarihi AS DATE)
                                 ORDER BY Tarih DESC";
            using (var da = new SqlDataAdapter(sql, BaglantiAc()))
            {
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable TahlilRaporDetayiGetir(int tahlilId)
        {
            const string sql = @"SELECT t.TahlilID, t.TahlilTarihi, t.OnayDurumu, ISNULL(t.DoktorNotu, '') AS DoktorNotu,
                                        h.AdSoyad, h.TCKimlikNo, h.DogumTarihi, h.Cinsiyet,
                                        tt.Kategori, tt.TahlilAdi, s.Deger, tt.Birim, s.Durum,
                                        refMatch.AltSinir, refMatch.UstSinir
                                 FROM Sonuclar s
                                 INNER JOIN Tahliller t ON s.TahlilID = t.TahlilID
                                 INNER JOIN Hastalar h ON t.HastaID = h.HastaID
                                 INNER JOIN TahlilTurleri tt ON s.TahlilTurID = tt.TahlilTurID
                                 OUTER APPLY (
                                     SELECT TOP 1 r.AltSinir, r.UstSinir
                                     FROM ReferansAraliklari r
                                     WHERE r.TahlilTurID = tt.TahlilTurID AND (r.Cinsiyet = h.Cinsiyet OR r.Cinsiyet = 'Genel')
                                     ORDER BY CASE WHEN r.Cinsiyet = h.Cinsiyet THEN 0 ELSE 1 END
                                 ) refMatch
                                 WHERE t.TahlilID = @tid
                                 ORDER BY tt.Kategori, tt.TahlilAdi";
            using (var da = new SqlDataAdapter(sql, BaglantiAc()))
            {
                da.SelectCommand.Parameters.AddWithValue("@tid", tahlilId);
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable TabloGetir(string sql)
        {
            using (var da = new SqlDataAdapter(sql, BaglantiAc()))
            {
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing && _conn != null)
                {
                    if (_conn.State == ConnectionState.Open) _conn.Close();
                    _conn.Dispose();
                    _conn = null;
                }
                _disposed = true;
            }
        }

        ~VeriTabani()
        {
            Dispose(false);
        }
    }
}