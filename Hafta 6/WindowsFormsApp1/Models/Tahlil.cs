using System;

namespace LabSistemi.Models
{
    public abstract class Tahlil
    {
        public int TahlilTurID { get; set; }
        public string TahlilAdi { get; set; }
        public Olcum SonucOlcum { get; set; }
        public ReferansAraligi Referans { get; set; }
        public DateTime OlcumTarihi { get; set; }

        protected Tahlil(int tahlilTurID, string tahlilAdi, Olcum sonucOlcum, ReferansAraligi referans)
        {
            if (tahlilTurID <= 0)
                throw new ArgumentException("Geçerli bir tahlil türü seçilmelidir.");
            if (string.IsNullOrWhiteSpace(tahlilAdi))
                throw new ArgumentException("Tahlil adı boş olamaz.");
            if (sonucOlcum is null || referans is null)
                throw new ArgumentException("Ölçüm ve referans aralığı zorunludur.");
            if (sonucOlcum.Deger < 0)
                throw new ArgumentException("Tahlil ölçüm sonucu negatif olamaz.");
            if (!string.Equals(sonucOlcum.Birim, referans.AltSinir.Birim, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException($"Birim uyuşmazlığı: Sonuç ({sonucOlcum.Birim}), Referans ({referans.AltSinir.Birim}).");

            TahlilTurID = tahlilTurID;
            TahlilAdi = tahlilAdi.Trim();
            SonucOlcum = sonucOlcum;
            Referans = referans;
            OlcumTarihi = DateTime.Now;
        }

        // Virtual Metot 1: Olcum sınıfının < ve > operatörlerini kullanarak değerlendirme
        public virtual string SonucDegerlendir()
        {
            if (SonucOlcum < Referans.AltSinir) return "Düşük";
            if (SonucOlcum > Referans.UstSinir) return "Yüksek";
            return "Normal";
        }

        // Virtual Metot 2: Rapor formatı
        public virtual string RaporSatiriOlustur()
        {
            return $"{TahlilAdi}: {SonucOlcum} (Ref: {Referans.AltSinir.Deger} - {Referans.UstSinir.Deger} {SonucOlcum.Birim}) -> [{SonucDegerlendir()}]";
        }
    }

    // Türetilmiş Sınıf 1: Kan Tahlili
    public class KanTahlili : Tahlil
    {
        public string KanBileseni { get; set; } // Eritrosit, Lökosit, Biyokimya vb.

        public KanTahlili(int id, string ad, Olcum olcum, ReferansAraligi refAralik, string kanBileseni)
            : base(id, ad, olcum, refAralik)
        {
            if (string.IsNullOrWhiteSpace(kanBileseni))
                throw new ArgumentException("Kan bileşeni belirtilmelidir.");
            KanBileseni = kanBileseni.Trim();
        }

        public KanTahlili(int id, string ad, Olcum olcum, ReferansAraligi refAralik)
            : this(id, ad, olcum, refAralik, "Tam Kan / Biyokimya")
        {
        }

        public override string SonucDegerlendir()
        {
            // Kan tahlillerinde kritik sınır kontrolü
            string temelDurum = base.SonucDegerlendir();
            if (temelDurum == "Yüksek" && Referans.UstSinir.Deger > 0 && SonucOlcum.Deger > Referans.UstSinir.Deger * 1.5)
                return "Yüksek (Kritik)";
            if (temelDurum == "Düşük" && Referans.AltSinir.Deger > 0 && SonucOlcum.Deger < Referans.AltSinir.Deger * 0.5)
                return "Düşük (Kritik)";
            return temelDurum;
        }

        public override string RaporSatiriOlustur() => $"[KAN - {KanBileseni}] " + base.RaporSatiriOlustur();
    }

    // Türetilmiş Sınıf 2: İdrar Tahlili
    public class IdrarTahlili : Tahlil
    {
        public string ParametreTipi { get; set; } // Fiziksel, Kimyasal, Mikroskobik

        public IdrarTahlili(int id, string ad, Olcum olcum, ReferansAraligi refAralik, string parametreTipi)
            : base(id, ad, olcum, refAralik)
        {
            if (string.IsNullOrWhiteSpace(parametreTipi))
                throw new ArgumentException("İdrar parametre tipi belirtilmelidir.");
            ParametreTipi = parametreTipi.Trim();
        }

        public IdrarTahlili(int id, string ad, Olcum olcum, ReferansAraligi refAralik)
            : this(id, ad, olcum, refAralik, "Kimyasal / Mikroskobik")
        {
        }

        public override string SonucDegerlendir()
        {
            // İdrarda protein/glukoz gibi 0 tabanlı testlerde pozitiflik yorumu
            if (Referans.AltSinir.Deger == 0 && SonucOlcum > Referans.UstSinir)
                return "Yüksek (Pozitif)";
            return base.SonucDegerlendir();
        }

        public override string RaporSatiriOlustur() => $"[İDRAR - {ParametreTipi}] " + base.RaporSatiriOlustur();
    }

    // Türetilmiş Sınıf 3: Hormon Tahlili
    public class HormonTahlili : Tahlil
    {
        public string HormonAdi { get; set; }
        public string HormonBirimi { get; set; }
        public string HormonGrubu { get; set; } // Tiroid, Vitamin, Steroid

        public HormonTahlili(int id, string ad, Olcum olcum, ReferansAraligi refAralik, string hormonAdi, string hormonBirimi, string hormonGrubu = "Endokrin")
            : base(id, ad, olcum, refAralik)
        {
            if (string.IsNullOrWhiteSpace(hormonAdi))
                throw new ArgumentException("Hormon adı belirtilmelidir.");
            if (string.IsNullOrWhiteSpace(hormonBirimi))
                throw new ArgumentException("Hormon birimi belirtilmelidir.");
            if (!string.Equals(olcum.Birim, hormonBirimi.Trim(), StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException($"Hormon birimi ({hormonBirimi}) ile ölçüm birimi ({olcum.Birim}) uyuşmuyor.");

            HormonAdi = hormonAdi.Trim();
            HormonBirimi = hormonBirimi.Trim();
            HormonGrubu = string.IsNullOrWhiteSpace(hormonGrubu) ? "Endokrin" : hormonGrubu.Trim();
        }

        public HormonTahlili(int id, string ad, Olcum olcum, ReferansAraligi refAralik, string hormonGrubu)
            : this(id, ad, olcum, refAralik, ad, olcum != null ? olcum.Birim : "", hormonGrubu)
        {
        }

        public override string SonucDegerlendir()
        {
            if (SonucOlcum < Referans.AltSinir)
                return "Düşük (Hormonal Eksiklik)";
            if (SonucOlcum > Referans.UstSinir)
                return "Yüksek (Hormonal Artış)";
            return "Normal";
        }

        public override string RaporSatiriOlustur() => $"[HORMON - {HormonGrubu} ({HormonAdi} / {HormonBirimi})] " + base.RaporSatiriOlustur();
    }
}