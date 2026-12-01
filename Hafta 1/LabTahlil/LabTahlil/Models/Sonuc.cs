namespace LabTahlil.Models;

// Hafta 4'te IDisposable ile onay logu eklenecek.
public class Sonuc
{
    public int SonucId { get; set; }
    public int TahlilId { get; set; }
    public decimal Deger { get; set; }
    public DateTime GirisTarihi { get; set; }
    public string Degerlendirme { get; set; }
    public bool Onayli { get; set; }
}
