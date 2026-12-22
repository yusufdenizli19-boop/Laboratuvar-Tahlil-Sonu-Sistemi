using System;
using System.Linq;

namespace LabSistemi.Models
{
    public class Hasta
    {
        public int HastaID { get; set; }
        public string TCKimlikNo { get; set; }
        public string AdSoyad { get; set; }
        public DateTime? DogumTarihi { get; set; }
        public string Cinsiyet { get; set; }

        // Kurucu 1: Hızlı kayıt
        public Hasta(string adSoyad, string tcKimlikNo)
        {
            if (string.IsNullOrWhiteSpace(adSoyad))
                throw new ArgumentException("Hasta adı soyadı boş olamaz.");

            string temizTc = (tcKimlikNo ?? string.Empty).Trim();
            if (temizTc.Length != 11 || !temizTc.All(char.IsDigit))
                throw new ArgumentException("TC Kimlik No 11 haneli rakamlardan oluşmalıdır.");

            AdSoyad = adSoyad.Trim();
            TCKimlikNo = temizTc;
            Cinsiyet = "Genel";
        }

        // Kurucu 2: Detaylı kayıt (Overload)
        public Hasta(string adSoyad, string tcKimlikNo, DateTime dogumTarihi, string cinsiyet)
            : this(adSoyad, tcKimlikNo)
        {
            if (dogumTarihi > DateTime.Now)
                throw new ArgumentException("Doğum tarihi bugünden ileri olamaz.");
            if (cinsiyet != "Erkek" && cinsiyet != "Kadın" && cinsiyet != "Genel")
                throw new ArgumentException("Cinsiyet 'Erkek', 'Kadın' veya 'Genel' olmalıdır.");

            DogumTarihi = dogumTarihi.Date;
            Cinsiyet = cinsiyet;
        }

        public override string ToString()
        {
            return $"{AdSoyad} ({TCKimlikNo})";
        }
    }
}
