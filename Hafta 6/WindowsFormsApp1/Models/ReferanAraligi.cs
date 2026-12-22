using System;

namespace LabSistemi.Models
{
    public class ReferansAraligi
    {
        public int ReferansID { get; set; }
        public int TahlilTurID { get; set; }
        public string Cinsiyet { get; set; }
        public Olcum AltSinir { get; set; }
        public Olcum UstSinir { get; set; }

        public ReferansAraligi(int tahlilTurID, string cinsiyet, Olcum altSinir, Olcum ustSinir)
        {
            if (tahlilTurID <= 0)
                throw new ArgumentException("Geçerli bir tahlil türü seçilmelidir.");
            if (string.IsNullOrWhiteSpace(cinsiyet))
                throw new ArgumentException("Cinsiyet bilgisi boş olamaz.");
            if (altSinir is null || ustSinir is null)
                throw new ArgumentException("Alt sınır ve üst sınır ölçümleri zorunludur.");
            if (altSinir.Deger < 0 || ustSinir.Deger < 0)
                throw new ArgumentException("Referans sınırları negatif olamaz.");
            if (altSinir > ustSinir)
                throw new ArgumentException("Alt sınır üst sınırdan büyük olamaz.");

            TahlilTurID = tahlilTurID;
            Cinsiyet = cinsiyet.Trim();
            AltSinir = altSinir;
            UstSinir = ustSinir;
        }

        public ReferansAraligi(int referansID, int tahlilTurID, string cinsiyet, Olcum altSinir, Olcum ustSinir)
            : this(tahlilTurID, cinsiyet, altSinir, ustSinir)
        {
            if (referansID <= 0)
                throw new ArgumentException("Referans ID sıfırdan büyük olmalıdır.");
            ReferansID = referansID;
        }

        public bool AralikIcindeMi(Olcum olcum)
        {
            return olcum >= AltSinir && olcum <= UstSinir;
        }

        public override string ToString()
        {
            return $"{AltSinir.Deger} - {UstSinir.Deger} {AltSinir.Birim} ({Cinsiyet})";
        }
    }
}