using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    internal static class Program
    {
        /// <summary>
        /// Uygulamanın ana girdi noktası.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            while (true)
            {
                using (var giris = new FrmGiris())
                {
                    if (giris.ShowDialog() != DialogResult.OK)
                        break;

                    if (giris.KullaniciRolu == "Hasta" && giris.GirisYapanHasta != null)
                    {
                        using (var hastaPortali = new FrmHastaPortali(giris.GirisYapanHasta))
                        {
                            Application.Run(hastaPortali);
                            if (!hastaPortali.CikisYapildi)
                                break;
                        }
                    }
                    else
                    {
                        using (var anaMenu = new FrmAnaMenu(giris.KullaniciRolu, giris.KullaniciAdi, null))
                        {
                            Application.Run(anaMenu);
                            if (!anaMenu.CikisYapildi)
                                break;
                        }
                    }
                }
            }
        }
    }
}
