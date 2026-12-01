namespace LabTahlil.Models;

// Hafta 4: deger sinifi. +, -, <, >, ==, != operatorleri burada tanimlanacak.
public class Olcum
{
    public decimal Deger { get; }
    public string Birim { get; }

    public Olcum(decimal deger, string birim)
    {
        Deger = deger;
        Birim = birim;
    }
}
