using System;
using System.IO;
using System.Text;

namespace LabSistemi.DataAccess
{
    public class OnayLoglayici : IDisposable
    {
        private StreamWriter _writer;
        private bool _disposed = false;

        public string DosyaYolu { get; }

        public OnayLoglayici(string dosyaYolu = null)
        {
            DosyaYolu = string.IsNullOrWhiteSpace(dosyaYolu)
                ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "laboratuvar_onay_log.txt")
                : dosyaYolu;

            _writer = new StreamWriter(DosyaYolu, append: true, encoding: Encoding.UTF8);
        }

        public void LogYaz(int tahlilId, string doktorNotu)
        {
            if (_disposed) throw new ObjectDisposedException(nameof(OnayLoglayici));
            _writer.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] TahlilID: {tahlilId} ONAYLANDI. Doktor Notu: {doktorNotu}");
            _writer.Flush();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing && _writer != null)
                {
                    _writer.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Log akışı güvenli şekilde kapatıldı.");
                    _writer.Dispose();
                    _writer = null;
                }
                _disposed = true;
            }
        }

        // Yıkıcı (Destructor)
        ~OnayLoglayici()
        {
            Dispose(false);
        }
    }
}