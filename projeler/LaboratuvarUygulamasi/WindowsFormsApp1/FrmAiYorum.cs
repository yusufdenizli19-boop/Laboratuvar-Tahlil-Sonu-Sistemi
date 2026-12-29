using System;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.Services;

namespace WindowsFormsApp1
{
    public partial class FrmAiYorum : Form
    {
        private readonly YorumRolModu _rol;
        private readonly DataTable _tahlilDetayi;
        private readonly DataTable _hastaGecmisi;

        public string OnaylananDoktorNotu { get; private set; }

        public FrmAiYorum(YorumRolModu rol, DataTable tahlilDetayi, DataTable hastaGecmisi)
        {
            _rol = rol;
            _tahlilDetayi = tahlilDetayi;
            _hastaGecmisi = hastaGecmisi;
            InitializeComponent();
        }

        private async void FrmAiYorum_Load(object sender, EventArgs e)
        {
            TemaYardimcisi.FormuTemala(this);
            TemaYardimcisi.EkranaSigdir(this, 820, 590);
            TemaYardimcisi.ButonBirincil(btnNotuAktar);
            TemaYardimcisi.ButonIkincil(btnApiAyar);
            TemaYardimcisi.ButonIkincil(btnKapat);
            TemaYardimcisi.ButonBirincil(btnApiKaydet);

            if (_rol == YorumRolModu.Hasta)
            {
                grpTaslakNot.Visible = false;
                btnNotuAktar.Visible = false;
                btnApiAyar.Visible = false;
                Text = "AI Kişisel Tahlil Özeti";
            }
            else
            {
                txtApiKey.Text = AkilliYorumServisi.AnahtarGetir();
            }

            await AnaliziCalistirAsync();
        }

        private async Task AnaliziCalistirAsync()
        {
            lblKaynak.Text = "Yapay zekâ tahlil verilerini analiz ediyor...";
            txtYorum.Text = "Lütfen bekleyin...";
            btnNotuAktar.Enabled = false;
            btnApiKaydet.Enabled = false;

            try
            {
                AiYorumSonucu sonuc = await AkilliYorumServisi.YorumlaAsync(_rol, _tahlilDetayi, _hastaGecmisi);
                if (IsDisposed) return;

                lblBaslik.Text = sonuc.OzetBaslik;
                lblKaynak.Text = $"Kaynak: {sonuc.Kaynak}";
                txtYorum.Text = sonuc.DetayliYorum;
                txtTaslakNot.Text = sonuc.TaslakDoktorNotu ?? string.Empty;
                btnNotuAktar.Enabled = _rol == YorumRolModu.Doktor;
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                {
                    lblKaynak.Text = "Analiz hatası";
                    txtYorum.Text = ex.Message;
                }
            }
            finally
            {
                if (!IsDisposed)
                    btnApiKaydet.Enabled = true;
            }
        }

        private void btnNotuAktar_Click(object sender, EventArgs e)
        {
            OnaylananDoktorNotu = txtTaslakNot.Text.Trim();
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnApiAyar_Click(object sender, EventArgs e)
        {
            pnlApi.Visible = !pnlApi.Visible;
        }

        private async void btnApiKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                AkilliYorumServisi.AnahtarKaydet(txtApiKey.Text);
                pnlApi.Visible = false;
                await AnaliziCalistirAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("API anahtarı kaydedilemedi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
