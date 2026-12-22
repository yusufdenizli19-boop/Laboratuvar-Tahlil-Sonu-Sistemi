using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using LabSistemi.DataAccess;
using LabSistemi.Models;

namespace WindowsFormsApp1.Services
{
    internal sealed class QrGirisSonucu : EventArgs
    {
        public string Rol { get; set; }
        public string KullaniciAdi { get; set; }
        public Hasta Hasta { get; set; }
    }

    /// <summary>
    /// Yönetici izni gerektirmeden yerel ağ üzerinden telefon QR giriş onaylarını karşılayan mini HTTP sunucusu.
    /// </summary>
    internal sealed class QrGirisSunucusu : IDisposable
    {
        private TcpListener _listener;
        private CancellationTokenSource _cts;
        private bool _disposed;

        public int Port { get; private set; }
        public string Token { get; private set; }
        public DateTime SonGecerlilik { get; private set; }

        public event EventHandler TelefonBaglandi;
        public event EventHandler<QrGirisSonucu> GirisOnaylandi;

        public void Baslat()
        {
            Durdur();

            Token = YeniTokenUret();
            SonGecerlilik = DateTime.Now.AddMinutes(3);

            _listener = new TcpListener(IPAddress.Any, 0);
            _listener.Start();
            Port = ((IPEndPoint)_listener.LocalEndpoint).Port;

            _cts = new CancellationTokenSource();
            CancellationToken ct = _cts.Token;
            Task.Run(() => DinlemeDongusuAsync(ct), ct);
        }

        public string TokenYenile()
        {
            Token = YeniTokenUret();
            SonGecerlilik = DateTime.Now.AddMinutes(3);
            return Token;
        }

        public string UrlOlustur(string ip)
        {
            return $"http://{ip}:{Port}/qr?t={Token}";
        }

        public static List<string> YerelIpAdresleriniGetir()
        {
            var sonuc = new List<string>();
            try
            {
                foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (ni.OperationalStatus != OperationalStatus.Up) continue;
                    if (ni.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;
                    string ad = (ni.Name + " " + ni.Description).ToLowerInvariant();
                    if (ad.Contains("virtual") || ad.Contains("vmware") || ad.Contains("vbox") || ad.Contains("hyper-v"))
                        continue;

                    foreach (UnicastIPAddressInformation ua in ni.GetIPProperties().UnicastAddresses)
                    {
                        if (ua.Address.AddressFamily != AddressFamily.InterNetwork) continue;
                        string ip = ua.Address.ToString();
                        if (ip.StartsWith("169.254.") || ip == "127.0.0.1") continue;
                        if (!sonuc.Contains(ip))
                            sonuc.Add(ip);
                    }
                }
            }
            catch
            {
                // Ağ arayüzü sorgulanamazsa aşağıdaki fallback devreye girer
            }

            if (sonuc.Count == 0)
                sonuc.Add("127.0.0.1");

            return sonuc.OrderByDescending(ip => ip.StartsWith("192.168.") || ip.StartsWith("10.")).ToList();
        }

        private static string YeniTokenUret()
        {
            const string alfabe = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            byte[] buf = new byte[10];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(buf);
            }
            var sb = new StringBuilder(10);
            foreach (byte b in buf)
                sb.Append(alfabe[b % alfabe.Length]);
            return sb.ToString();
        }

        private async Task DinlemeDongusuAsync(CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                try
                {
                    TcpClient client = await _listener.AcceptTcpClientAsync().ConfigureAwait(false);
                    _ = Task.Run(() => IstekIsleAsync(client, ct), ct);
                }
                catch (ObjectDisposedException)
                {
                    break;
                }
                catch (SocketException)
                {
                    if (ct.IsCancellationRequested) break;
                }
            }
        }

        private async Task IstekIsleAsync(TcpClient client, CancellationToken ct)
        {
            using (client)
            {
                try
                {
                    client.ReceiveTimeout = 5000;
                    client.SendTimeout = 5000;
                    using (NetworkStream stream = client.GetStream())
                    {
                        string rawRequest = await IstekMetniOkuAsync(stream, ct).ConfigureAwait(false);
                        if (string.IsNullOrEmpty(rawRequest)) return;

                        string[] lines = rawRequest.Split(new[] { "\r\n" }, StringSplitOptions.None);
                        if (lines.Length == 0) return;

                        string[] reqLine = lines[0].Split(' ');
                        if (reqLine.Length < 2) return;

                        string method = reqLine[0].ToUpperInvariant();
                        string pathAndQuery = reqLine[1];
                        int bodyIdx = rawRequest.IndexOf("\r\n\r\n", StringComparison.Ordinal);
                        string body = bodyIdx >= 0 ? rawRequest.Substring(bodyIdx + 4) : string.Empty;

                        if (method == "GET" && (pathAndQuery.StartsWith("/qr") || pathAndQuery == "/"))
                        {
                            string reqToken = QueryParamGetir(pathAndQuery, "t");
                            if (!TokenGecerliMi(reqToken))
                            {
                                await HtmlGonderAsync(stream, 403, MobilSayfaHtml(reqToken, "QR kod süresi dolmuş veya geçersiz. Bilgisayar ekranından QR kodu yenileyin.", false)).ConfigureAwait(false);
                                return;
                            }

                            TelefonBaglandi?.Invoke(this, EventArgs.Empty);
                            await HtmlGonderAsync(stream, 200, MobilSayfaHtml(reqToken, null, false)).ConfigureAwait(false);
                        }
                        else if (method == "POST" && pathAndQuery.StartsWith("/onayla"))
                        {
                            Dictionary<string, string> form = FormParse(body);
                            string reqToken = form.ContainsKey("token") ? form["token"] : string.Empty;

                            if (!TokenGecerliMi(reqToken))
                            {
                                await HtmlGonderAsync(stream, 403, MobilSayfaHtml(reqToken, "Oturum zaman aşımına uğradı. Lütfen bilgisayardaki QR kodu yenileyip tekrar okutun.", false)).ConfigureAwait(false);
                                return;
                            }

                            string tur = form.ContainsKey("tur") ? form["tur"] : "hasta";
                            string hata;
                            QrGirisSonucu sonuc = KimlikDogrula(tur, form, out hata);
                            if (sonuc == null)
                            {
                                await HtmlGonderAsync(stream, 200, MobilSayfaHtml(reqToken, hata, false)).ConfigureAwait(false);
                                return;
                            }

                            // Tek kullanımlık token'ı tüket
                            Token = YeniTokenUret();
                            await HtmlGonderAsync(stream, 200, MobilSayfaHtml(string.Empty, $"{sonuc.KullaniciAdi} olarak giriş onaylandı! Bilgisayar ekranına dönebilirsiniz.", true)).ConfigureAwait(false);
                            GirisOnaylandi?.Invoke(this, sonuc);
                        }
                        else
                        {
                            await HtmlGonderAsync(stream, 404, "<h3>404 - Sayfa bulunamadı</h3>").ConfigureAwait(false);
                        }
                    }
                }
                catch
                {
                    // İstemci bağlantısı erken kapandıysa sessizce sonlandır
                }
            }
        }

        private bool TokenGecerliMi(string token)
        {
            return !string.IsNullOrEmpty(token) &&
                   string.Equals(token, Token, StringComparison.OrdinalIgnoreCase) &&
                   DateTime.Now <= SonGecerlilik;
        }

        private static QrGirisSonucu KimlikDogrula(string tur, Dictionary<string, string> form, out string hata)
        {
            hata = null;
            if (tur == "doktor")
            {
                string kadi = (form.ContainsKey("kadi") ? form["kadi"] : string.Empty).Trim().ToLowerInvariant();
                string sifre = (form.ContainsKey("sifre") ? form["sifre"] : string.Empty).Trim();
                if ((kadi == "doktor" || kadi == "laborant") && sifre == "1234")
                {
                    return new QrGirisSonucu
                    {
                        Rol = kadi == "doktor" ? "Doktor" : "Laborant",
                        KullaniciAdi = kadi == "doktor" ? "Dr. Yetkili" : "Laborant",
                        Hasta = null
                    };
                }
                hata = "Kullanıcı adı veya şifre hatalı (Demo: doktor / 1234 veya laborant / 1234).";
                return null;
            }

            try
            {
                string tc = form.ContainsKey("tc") ? form["tc"] : string.Empty;
                using (var db = new VeriTabani())
                {
                    Hasta hasta = db.HastaTCileGetir(tc);
                    if (hasta == null)
                    {
                        hata = "Bu TC Kimlik Numarasına kayıtlı hasta bulunamadı.";
                        return null;
                    }
                    return new QrGirisSonucu
                    {
                        Rol = "Hasta",
                        KullaniciAdi = hasta.AdSoyad,
                        Hasta = hasta
                    };
                }
            }
            catch (Exception ex)
            {
                hata = ex.Message;
                return null;
            }
        }

        private static async Task<string> IstekMetniOkuAsync(NetworkStream stream, CancellationToken ct)
        {
            using (var ms = new MemoryStream())
            {
                byte[] buffer = new byte[4096];
                int contentLength = 0;
                int headerEndByte = -1;

                while (!ct.IsCancellationRequested)
                {
                    int read = await stream.ReadAsync(buffer, 0, buffer.Length, ct).ConfigureAwait(false);
                    if (read <= 0) break;
                    ms.Write(buffer, 0, read);

                    byte[] bytes = ms.ToArray();
                    if (headerEndByte < 0)
                    {
                        headerEndByte = HeaderSonuIndeksBul(bytes);
                        if (headerEndByte >= 0)
                        {
                            string headerText = Encoding.ASCII.GetString(bytes, 0, headerEndByte);
                            foreach (string line in headerText.Split(new[] { "\r\n" }, StringSplitOptions.None))
                            {
                                if (line.StartsWith("Content-Length:", StringComparison.OrdinalIgnoreCase))
                                {
                                    int.TryParse(line.Substring("Content-Length:".Length).Trim(), out contentLength);
                                }
                            }
                        }
                    }

                    if (headerEndByte >= 0 && bytes.Length >= headerEndByte + 4 + contentLength)
                        break;
                }

                return Encoding.UTF8.GetString(ms.ToArray());
            }
        }

        private static int HeaderSonuIndeksBul(byte[] data)
        {
            for (int i = 0; i <= data.Length - 4; i++)
            {
                if (data[i] == 13 && data[i + 1] == 10 && data[i + 2] == 13 && data[i + 3] == 10)
                    return i;
            }
            return -1;
        }

        private static async Task HtmlGonderAsync(NetworkStream stream, int statusCode, string html)
        {
            byte[] bodyBytes = Encoding.UTF8.GetBytes(html);
            string statusText = statusCode == 200 ? "OK" : (statusCode == 403 ? "Forbidden" : "Not Found");
            string headers =
                $"HTTP/1.1 {statusCode} {statusText}\r\n" +
                "Content-Type: text/html; charset=utf-8\r\n" +
                $"Content-Length: {bodyBytes.Length}\r\n" +
                "Cache-Control: no-store\r\n" +
                "Connection: close\r\n\r\n";
            byte[] headerBytes = Encoding.UTF8.GetBytes(headers);
            await stream.WriteAsync(headerBytes, 0, headerBytes.Length).ConfigureAwait(false);
            await stream.WriteAsync(bodyBytes, 0, bodyBytes.Length).ConfigureAwait(false);
        }

        private static string QueryParamGetir(string url, string key)
        {
            int q = url.IndexOf('?');
            if (q < 0) return string.Empty;
            foreach (string part in url.Substring(q + 1).Split('&'))
            {
                string[] kv = part.Split(new[] { '=' }, 2);
                if (kv.Length == 2 && string.Equals(kv[0], key, StringComparison.OrdinalIgnoreCase))
                    return Uri.UnescapeDataString(kv[1].Replace('+', ' '));
            }
            return string.Empty;
        }

        private static Dictionary<string, string> FormParse(string body)
        {
            var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (string.IsNullOrWhiteSpace(body)) return dict;
            foreach (string part in body.Split('&'))
            {
                string[] kv = part.Split(new[] { '=' }, 2);
                if (kv.Length == 2)
                {
                    string k = Uri.UnescapeDataString(kv[0].Replace('+', ' '));
                    string v = Uri.UnescapeDataString(kv[1].Replace('+', ' '));
                    dict[k] = v;
                }
            }
            return dict;
        }

        private static string OrnekHastaHtmlGetir()
        {
            try
            {
                using (var db = new VeriTabani())
                {
                    DataTable dt = db.HastalariGetir();
                    if (dt.Rows.Count == 0) return string.Empty;

                    var sb = new StringBuilder("<div style='margin-top:8px;font-size:12px;color:#64748B'>Kayıtlı örnekler: ");
                    int adet = Math.Min(2, dt.Rows.Count);
                    for (int i = 0; i < adet; i++)
                    {
                        if (i > 0) sb.Append(" · ");
                        string tc = WebUtility.HtmlEncode(Convert.ToString(dt.Rows[i]["TCKimlikNo"]));
                        string ad = WebUtility.HtmlEncode(Convert.ToString(dt.Rows[i]["AdSoyad"]));
                        sb.Append($"{tc} ({ad})");
                    }
                    sb.Append("</div>");
                    return sb.ToString();
                }
            }
            catch
            {
                return string.Empty;
            }
        }

        private static string MobilSayfaHtml(string token, string mesaj, bool basarili)
        {
            string mesajKutusu = string.IsNullOrEmpty(mesaj)
                ? string.Empty
                : $"<div class='msg {(basarili ? "ok" : "err")}'>{WebUtility.HtmlEncode(mesaj)}</div>";

            string formHtml = basarili
                ? "<p class='done'>Bu sekmeyi güvenle kapatabilirsiniz.</p>"
                : $@"
<div class='tabs'>
  <button type='button' id='bHasta' class='tab active' onclick=""sec('hasta')"">Hasta Girişi</button>
  <button type='button' id='bDoktor' class='tab' onclick=""sec('doktor')"">Doktor / Laborant</button>
</div>
<form method='POST' action='/onayla'>
  <input type='hidden' name='token' value='{WebUtility.HtmlEncode(token)}' />
  <input type='hidden' id='tur' name='tur' value='hasta' />
  <div id='pHasta'>
    <label>TC Kimlik No (11 Hane)</label>
    <input type='tel' name='tc' maxlength='11' value='' placeholder='11 haneli TC Kimlik No' />
    {OrnekHastaHtmlGetir()}
  </div>
  <div id='pDoktor' style='display:none'>
    <label>Kullanıcı Adı</label>
    <input type='text' name='kadi' value='doktor' placeholder='doktor / laborant' />
    <label>Şifre</label>
    <input type='password' name='sifre' value='1234' />
  </div>
  <button type='submit' class='submit'>Bilgisayarda Oturum Aç</button>
</form>
<script>
function sec(t){{
  document.getElementById('tur').value=t;
  document.getElementById('pHasta').style.display=(t==='hasta')?'block':'none';
  document.getElementById('pDoktor').style.display=(t==='doktor')?'block':'none';
  document.getElementById('bHasta').className='tab'+(t==='hasta'?' active':'');
  document.getElementById('bDoktor').className='tab'+(t==='doktor'?' active':'');
}}
</script>";

            return $@"<!doctype html>
<html lang='tr'>
<head>
<meta charset='utf-8'>
<meta name='viewport' content='width=device-width,initial-scale=1'>
<title>LabTahlil Mobil QR Giriş</title>
<style>
  body{{margin:0;font-family:-apple-system,Segoe UI,Roboto,sans-serif;background:#FEF2F2;color:#1E293B;display:flex;justify-content:center;padding:20px}}
  .card{{width:100%;max-width:400px;background:#fff;border-radius:14px;box-shadow:0 8px 24px rgba(185,28,28,.12);overflow:hidden;border:1px solid #FECACA}}
  .hdr{{background:#B91C1C;color:#fff;padding:18px 20px}}
  .hdr h1{{margin:0;font-size:19px}}
  .hdr p{{margin:4px 0 0;font-size:13px;color:#FEE2E2}}
  .body{{padding:18px 20px}}
  .tabs{{display:flex;gap:8px;margin-bottom:14px}}
  .tab{{flex:1;padding:10px;border:1px solid #FCA5A5;background:#fff;color:#B91C1C;border-radius:8px;font-weight:600;cursor:pointer}}
  .tab.active{{background:#B91C1C;color:#fff;border-color:#B91C1C}}
  label{{display:block;font-size:13px;font-weight:600;color:#7F1D1D;margin:10px 0 4px}}
  input{{width:100%;box-sizing:border-box;padding:11px;border:1px solid #CBD5E1;border-radius:8px;font-size:16px}}
  .submit{{width:100%;margin-top:16px;padding:13px;border:0;border-radius:8px;background:#DC2626;color:#fff;font-size:16px;font-weight:700;cursor:pointer}}
  .msg{{padding:12px;border-radius:8px;margin-bottom:12px;font-size:14px;font-weight:600}}
  .msg.ok{{background:#DCFCE7;color:#166534;border:1px solid #86EFAC}}
  .msg.err{{background:#FEE2E2;color:#991B1B;border:1px solid #FCA5A5}}
  .done{{text-align:center;color:#475569;font-size:14px}}
</style>
</head>
<body>
  <div class='card'>
    <div class='hdr'>
      <h1>LabTahlil QR Giriş</h1>
      <p>Telefonunuzdan hızlı ve güvenli oturum açın</p>
    </div>
    <div class='body'>
      {mesajKutusu}
      {formHtml}
    </div>
  </div>
</body>
</html>";
        }

        public void Durdur()
        {
            if (_cts != null)
            {
                _cts.Cancel();
                _cts.Dispose();
                _cts = null;
            }
            if (_listener != null)
            {
                try { _listener.Stop(); } catch { }
                _listener = null;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        private void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                    Durdur();
                _disposed = true;
            }
        }

        ~QrGirisSunucusu()
        {
            Dispose(false);
        }
    }
}
