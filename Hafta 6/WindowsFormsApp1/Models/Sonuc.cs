using System;

namespace LabSistemi.Models
{
    public class Sonuc
    {
        public int SonucID { get; set; }
        public int TahlilID { get; set; }
        public int TahlilTurID { get; set; }
        public Olcum OlcumDegeri { get; set; }
        public string Durum { get; set; }
        public DateTime KayitTarihi { get; set; }

        public Sonuc(int tahlilTurId, Olcum olcumDegeri)
        {
            if (tahlilTurId <= 0)
                throw new ArgumentException("Geçerli bir tahlil türü ID girilmelidir.");
            if (olcumDegeri is null)
                throw new ArgumentException("Ölçüm değeri boş olamaz.");
            if (olcumDegeri.Deger < 0)
                throw new ArgumentException("Ölçüm değeri negatif olamaz.");

            TahlilTurID = tahlilTurId;
            OlcumDegeri = olcumDegeri;
            Durum = "Beklemede";
            KayitTarihi = DateTime.Now;
        }

        public Sonuc(int sonucId, int tahlilId, int tahlilTurId, Olcum olcumDegeri, string durum, DateTime kayitTarihi)
            : this(tahlilTurId, olcumDegeri)
        {
            if (sonucId <= 0 || tahlilId <= 0)
                throw new ArgumentException("Sonuç ve tahlil ID değerleri sıfırdan büyük olmalıdır.");
            if (string.IsNullOrWhiteSpace(durum))
                throw new ArgumentException("Sonuç durumu boş olamaz.");

            SonucID = sonucId;
            TahlilID = tahlilId;
            Durum = durum.Trim();
            KayitTarihi = kayitTarihi;
        }

        public override string ToString()
        {
            return $"{OlcumDegeri} -> {Durum}";
        }
    }
}

