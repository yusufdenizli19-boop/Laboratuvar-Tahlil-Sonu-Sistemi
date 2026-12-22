using Microsoft.Data.SqlClient;

namespace LabTahlil.Data;

// Tum veri erisimi bu sinifta toplanir. Hafta 2'de parametreli sorgular eklenecek.
public class VeriTabani
{
    private readonly string _baglantiCumlesi =
        "Server=.;Database=LabTahlilDB;Trusted_Connection=True;TrustServerCertificate=True;";

    public SqlConnection BaglantiAc()
    {
        var baglanti = new SqlConnection(_baglantiCumlesi);
        baglanti.Open();
        return baglanti;
    }

    // Hafta 2: Sorgu(string sql, params SqlParameter[] p) -> DataTable
    // Hafta 2: Calistir(string sql, params SqlParameter[] p) -> int
}
