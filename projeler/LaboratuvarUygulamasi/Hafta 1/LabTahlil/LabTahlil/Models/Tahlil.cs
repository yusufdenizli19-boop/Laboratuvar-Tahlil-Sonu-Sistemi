namespace LabTahlil.Models;

// Taban sinif. Hafta 3'te virtual metotlar KanTahlili, IdrarTahlili, HormonTahlili icinde override edilecek.
public class Tahlil
{
    public int TahlilId { get; set; }
    public int HastaId { get; set; }
    public int TurId { get; set; }
    public string Ad { get; set; }
    public string Birim { get; set; }
    public DateTime IstekTarihi { get; set; }
    public string IsteyenDoktor { get; set; }
    public string Durum { get; set; }

    public virtual string SonucDegerlendir(decimal deger, ReferansAraligi referans)
    {
        // Hafta 3'te doldurulacak
        throw new NotImplementedException();
    }

    public virtual string Ozet()
    {
        return $"{Ad} ({Birim}) - {IstekTarihi:dd.MM.yyyy}";
    }
}
