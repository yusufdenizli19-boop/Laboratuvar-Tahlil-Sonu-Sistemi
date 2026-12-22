using System;
using System.Globalization;

namespace LabSistemi.Models
{
    public class Olcum
    {
        public double Deger { get; set; }
        public string Birim { get; set; }

        // Kurucu 1: Sayısal değer ve birim
        public Olcum(double deger, string birim)
        {
            if (double.IsNaN(deger) || double.IsInfinity(deger))
                throw new ArgumentException("Geçersiz ölçüm değeri.");
            if (string.IsNullOrWhiteSpace(birim))
                throw new ArgumentException("Ölçüm birimi boş bırakılamaz.");

            Deger = Math.Round(deger, 3);
            Birim = birim.Trim();
        }

        // Kurucu 2 (Overload): Metin girişinden doğrulamalı ölçüm üretimi
        public Olcum(string degerMetni, string birim)
            : this(MetniSayiyaCevir(degerMetni), birim)
        {
        }

        private static double MetniSayiyaCevir(string degerMetni)
        {
            if (string.IsNullOrWhiteSpace(degerMetni))
                throw new ArgumentException("Ölçüm değeri boş bırakılamaz.");

            string temiz = degerMetni.Trim();
            double sonuc;
            if (double.TryParse(temiz, NumberStyles.Float, CultureInfo.CurrentCulture, out sonuc))
                return sonuc;
            if (double.TryParse(temiz.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out sonuc))
                return sonuc;

            throw new ArgumentException("Ölçüm değeri geçerli bir sayı olmalıdır.");
        }

        // İki ölçümü toplama
        public static Olcum operator +(Olcum a, Olcum b)
        {
            BirimKontrol(a, b);
            return new Olcum(Math.Round(a.Deger + b.Deger, 3), a.Birim);
        }

        // İki tarih arasındaki değişim farkını hesaplama
        public static Olcum operator -(Olcum yeni, Olcum eski)
        {
            BirimKontrol(yeni, eski);
            return new Olcum(Math.Round(yeni.Deger - eski.Deger, 3), yeni.Birim);
        }

        // Referans aralığı karşılaştırma operatörleri
        public static bool operator <(Olcum a, Olcum b) { BirimKontrol(a, b); return a.Deger < b.Deger; }
        public static bool operator >(Olcum a, Olcum b) { BirimKontrol(a, b); return a.Deger > b.Deger; }
        public static bool operator <=(Olcum a, Olcum b) { BirimKontrol(a, b); return a.Deger <= b.Deger; }
        public static bool operator >=(Olcum a, Olcum b) { BirimKontrol(a, b); return a.Deger >= b.Deger; }

        public static bool operator ==(Olcum a, Olcum b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;
            return string.Equals(a.Birim, b.Birim, StringComparison.OrdinalIgnoreCase)
                && Math.Abs(a.Deger - b.Deger) < 0.0001;
        }

        public static bool operator !=(Olcum a, Olcum b) => !(a == b);

        private static void BirimKontrol(Olcum a, Olcum b)
        {
            if (a is null || b is null)
                throw new ArgumentNullException("Karşılaştırılan ölçümler null olamaz.");
            if (!a.Birim.Equals(b.Birim, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException($"Farklı birimler karşılaştırılamaz: {a.Birim} ve {b.Birim}");
        }

        public override bool Equals(object obj) => obj is Olcum o && this == o;
        public override int GetHashCode() => HashCode.Combine(Math.Round(Deger, 4), Birim.ToUpperInvariant());
        public override string ToString() => $"{Deger} {Birim}";
    }
}