namespace LabTahlil.Models;

public class Hasta
{
    public int HastaId { get; set; }
    public string AdSoyad { get; set; }
    public string TcKimlikNo { get; set; }
    public DateTime? DogumTarihi { get; set; }
    public char? Cinsiyet { get; set; }   // 'E' / 'K'

    // Hafta 2: Hasta(ad, tc) ve Hasta(ad, tc, dogumTarihi, cinsiyet) kuruculari + ArgumentException dogrulamasi
}
