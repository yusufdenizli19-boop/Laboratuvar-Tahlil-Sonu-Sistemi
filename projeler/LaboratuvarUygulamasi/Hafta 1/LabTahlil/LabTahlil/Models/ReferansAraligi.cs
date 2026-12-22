namespace LabTahlil.Models;

public class ReferansAraligi
{
    public int ReferansId { get; set; }
    public int TurId { get; set; }
    public char Cinsiyet { get; set; }    // 'T', 'E', 'K'
    public decimal AltSinir { get; set; }
    public decimal UstSinir { get; set; }
}
