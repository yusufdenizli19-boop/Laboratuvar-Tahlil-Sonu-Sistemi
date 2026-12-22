using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using LabSistemi.DataAccess;
using LabSistemi.Models;
using WindowsFormsApp1.Services;

namespace WindowsFormsApp1
{
    public partial class FrmGiris : Form
    {
        private QrGirisSunucusu _qrSunucusu;
        private string _aktifQrUrl;

        public string KullaniciRolu { get; private set; }
        public string KullaniciAdi { get; private set; }
        public Hasta GirisYapanHasta { get; private set; }
        public event EventHandler GirisTamamlandi;

        public FrmGiris()
        {
            InitializeComponent();
            Disposed += (s, ev) =>
            {
                if (_qrSunucusu != null)
                {
                    _qrSunucusu.Dispose();
                    _qrSunucusu = null;
                }
            };
        }

        private void FrmGiris_Load(object sender, EventArgs e)
        {
            TemaYardimcisi.EkranaSigdir(this, 880, 520);
            KayitliHastaIpuclariniYukle();
        }

        private void KayitliHastaIpuclariniYukle()
        {
            try
            {
                using (var db = new VeriTabani())
                {
                    DataTable dt = db.HastalariGetir();
                    if (dt.Rows.Count == 0)
                    {
                        lblHastaIpucu.Text = "Sistemde henüz kayıtlı hasta bulunmuyor.";
                        return;
                    }

                    var sb = new StringBuilder("Veritabanındaki kayıtlı örnek TC numaraları:");
                    int adet = Math.Min(3, dt.Rows.Count);
                    for (int i = 0; i < adet; i++)
                    {
                        DataRow r = dt.Rows[i];
                        sb.Append($"\r\n• {r["TCKimlikNo"]} ({r["AdSoyad"]})");
                    }
                    lblHastaIpucu.Text = sb.ToString();
                }
            }
            catch
            {
                lblHastaIpucu.Text = "Veritabanına bağlanılamadı; kayıtlı TC listesi alınamadı.";
            }
        }

        private void tabGirisTuru_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabGirisTuru.SelectedIndex == 0)
            {
                AcceptButton = btnDoktorGiris;
            }
            else if (tabGirisTuru.SelectedIndex == 1)
            {
                AcceptButton = btnHastaGiris;
            }
            else
            {
                AcceptButton = null;
                QrSunucusunuBaslatVeyaGuncelle();
            }
        }

        private void QrSunucusunuBaslatVeyaGuncelle()
        {
            try
            {
                if (_qrSunucusu == null)
                {
                    _qrSunucusu = new QrGirisSunucusu();
                    _qrSunucusu.TelefonBaglandi += QrSunucusu_TelefonBaglandi;
                    _qrSunucusu.GirisOnaylandi += QrSunucusu_GirisOnaylandi;
                    _qrSunucusu.Baslat();

                    List<string> ipler = QrGirisSunucusu.YerelIpAdresleriniGetir();
                    cmbAgIp.DataSource = ipler;
                }

                QrKoduCiz();
            }
            catch (Exception ex)
            {
                lblQrDurum.Text = "QR sunucusu başlatılamadı:\n" + ex.Message;
            }
        }

        private void QrKoduCiz()
        {
            if (_qrSunucusu == null || cmbAgIp.SelectedItem == null) return;

            string ip = cmbAgIp.SelectedItem.ToString();
            _aktifQrUrl = _qrSunucusu.UrlOlustur(ip);

            Image eski = picQr.Image;
            picQr.Image = QrKodUretici.Olustur(_aktifQrUrl, 240);
            if (eski != null) eski.Dispose();

            lblQrDurum.ForeColor = TemaYardimcisi.KirmiziAna;
            lblQrDurum.Text = "Telefon kameranızla QR kodu okutun ve açılan sayfadan girişi onaylayın.";
            lblQrUrl.Text = $"Adres: {_aktifQrUrl}\r\nNot: Telefon ve bilgisayar aynı Wi-Fi ağında olmalıdır (Windows Güvenlik Duvarı izin isterse onaylayın).";
        }

        private void QrSunucusu_TelefonBaglandi(object sender, EventArgs e)
        {
            if (IsDisposed || !IsHandleCreated) return;
            try
            {
                BeginInvoke(new Action(() =>
                {
                    if (IsDisposed) return;
                    lblQrDurum.ForeColor = Color.FromArgb(180, 83, 9);
                    lblQrDurum.Text = "Telefon bağlandı! Telefondan giriş onayı bekleniyor...";
                }));
            }
            catch (ObjectDisposedException) { }
            catch (InvalidOperationException) { }
        }

        private void OturumuTamamla(string rol, string ad, Hasta hasta)
        {
            KullaniciRolu = rol;
            KullaniciAdi = ad;
            GirisYapanHasta = hasta;

            if (_qrSunucusu != null)
            {
                _qrSunucusu.Dispose();
                _qrSunucusu = null;
            }

            if (TopLevel)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                GirisTamamlandi?.Invoke(this, EventArgs.Empty);
            }
        }

        private void QrSunucusu_GirisOnaylandi(object sender, QrGirisSonucu e)
        {
            if (IsDisposed || !IsHandleCreated) return;
            try
            {
                BeginInvoke(new Action(() =>
                {
                    if (IsDisposed) return;
                    OturumuTamamla(e.Rol, e.KullaniciAdi, e.Hasta);
                }));
            }
            catch (ObjectDisposedException) { }
            catch (InvalidOperationException) { }
        }

        private void cmbAgIp_SelectedIndexChanged(object sender, EventArgs e)
        {
            QrKoduCiz();
        }

        private void btnQrYenile_Click(object sender, EventArgs e)
        {
            if (_qrSunucusu == null)
            {
                QrSunucusunuBaslatVeyaGuncelle();
                return;
            }
            _qrSunucusu.TokenYenile();
            QrKoduCiz();
        }

        private void btnQrTarayiciTest_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_aktifQrUrl))
                QrSunucusunuBaslatVeyaGuncelle();

            if (!string.IsNullOrEmpty(_aktifQrUrl))
            {
                try
                {
                    Process.Start(new ProcessStartInfo(_aktifQrUrl) { UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Tarayıcı açılamadı:\n" + ex.Message, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnDoktorGiris_Click(object sender, EventArgs e)
        {
            string kadi = (txtKullaniciAdi.Text ?? string.Empty).Trim().ToLowerInvariant();
            string sifre = (txtSifre.Text ?? string.Empty).Trim();

            if ((kadi == "doktor" || kadi == "laborant") && sifre == "1234")
            {
                OturumuTamamla(
                    kadi == "doktor" ? "Doktor" : "Laborant",
                    kadi == "doktor" ? "Dr. Yetkili" : "Laborant",
                    null);
                return;
            }

            MessageBox.Show("Kullanıcı adı veya şifre hatalı.\nDemo: doktor / 1234 veya laborant / 1234",
                "Giriş Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnHastaGiris_Click(object sender, EventArgs e)
        {
            try
            {
                using (var db = new VeriTabani())
                {
                    Hasta hasta = db.HastaTCileGetir(txtHastaTC.Text);
                    if (hasta == null)
                    {
                        MessageBox.Show("Bu TC Kimlik Numarasına kayıtlı hasta bulunamadı.",
                            "Hasta Bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    OturumuTamamla("Hasta", hasta.AdSoyad, hasta);
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı bağlantısı kurulamadı:\n" + ex.Message,
                    "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmGiris_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_qrSunucusu != null)
            {
                _qrSunucusu.Dispose();
                _qrSunucusu = null;
            }
        }
    }
}
