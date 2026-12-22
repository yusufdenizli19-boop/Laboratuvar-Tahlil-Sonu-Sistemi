using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;

namespace WindowsFormsApp1.Services
{
    /// <summary>
    /// Harici paket gerektirmeden ISO/IEC 18004 (Sürüm 1-5, ECC-L) standardında QR kod üreten yardımcı sınıf.
    /// </summary>
    internal static class QrKodUretici
    {
        private static readonly int[] DataCodewords = { 0, 19, 34, 55, 80, 108 };
        private static readonly int[] EccCodewords = { 0, 7, 10, 15, 20, 26 };
        private static readonly int[] ByteCapacities = { 0, 17, 32, 53, 78, 106 };

        private static readonly int[] GfExp = new int[512];
        private static readonly int[] GfLog = new int[256];

        static QrKodUretici()
        {
            int x = 1;
            for (int i = 0; i < 255; i++)
            {
                GfExp[i] = x;
                GfLog[x] = i;
                x <<= 1;
                if ((x & 0x100) != 0)
                    x ^= 0x11D;
            }
            for (int i = 255; i < 512; i++)
                GfExp[i] = GfExp[i - 255];
        }

        public static Bitmap Olustur(string metin, int pikselBoyut = 260)
        {
            if (string.IsNullOrEmpty(metin))
                throw new ArgumentException("QR metni boş olamaz.");

            byte[] rawBytes = Encoding.UTF8.GetBytes(metin);
            int version = 0;
            for (int v = 1; v <= 5; v++)
            {
                if (rawBytes.Length <= ByteCapacities[v])
                {
                    version = v;
                    break;
                }
            }
            if (version == 0)
                throw new ArgumentException("QR metni çok uzun (en fazla 106 bayt desteklenir).");

            byte[] codewords = KodSozcukleriOlustur(rawBytes, version);
            int size = 17 + 4 * version;

            bool[,] isFunction = new bool[size, size];
            bool[,] baseMatrix = SabitDesenleriYerlestir(version, size, isFunction);
            VeriyiYerlestir(baseMatrix, isFunction, size, codewords);

            int bestMask = 0;
            int bestPenalty = int.MaxValue;
            bool[,] bestMatrix = null;

            for (int mask = 0; mask < 8; mask++)
            {
                bool[,] candidate = (bool[,])baseMatrix.Clone();
                MaskeUygula(candidate, isFunction, size, mask);
                FormatBilgisiYaz(candidate, size, mask);
                int penalty = CezaPuaniHesapla(candidate, size);
                if (penalty < bestPenalty)
                {
                    bestPenalty = penalty;
                    bestMask = mask;
                    bestMatrix = candidate;
                }
            }

            const int quietZone = 4;
            int totalModules = size + quietZone * 2;
            int modulePx = Math.Max(4, pikselBoyut / totalModules);
            int imgSize = totalModules * modulePx;

            var bmp = new Bitmap(imgSize, imgSize);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                g.Clear(Color.White);
                using (Brush darkBrush = new SolidBrush(Color.Black))
                {
                    for (int r = 0; r < size; r++)
                    {
                        for (int c = 0; c < size; c++)
                        {
                            if (bestMatrix[r, c])
                            {
                                g.FillRectangle(darkBrush, (c + quietZone) * modulePx, (r + quietZone) * modulePx, modulePx, modulePx);
                            }
                        }
                    }
                }
            }
            return bmp;
        }

        private static byte[] KodSozcukleriOlustur(byte[] rawBytes, int version)
        {
            int dataCount = DataCodewords[version];
            int eccCount = EccCodewords[version];

            var bits = new List<int>(dataCount * 8);
            BitEkle(bits, 0b0100, 4);              // Byte modu
            BitEkle(bits, rawBytes.Length, 8);     // Sürüm 1-9 için 8-bit uzunluk
            foreach (byte b in rawBytes)
                BitEkle(bits, b, 8);

            // Sonlandırıcı (en fazla 4 sıfır)
            int maxBits = dataCount * 8;
            int termLen = Math.Min(4, maxBits - bits.Count);
            for (int i = 0; i < termLen; i++) bits.Add(0);

            // Bayt sınırına hizala
            while (bits.Count % 8 != 0) bits.Add(0);

            var data = new byte[dataCount];
            for (int i = 0; i < bits.Count / 8; i++)
            {
                int val = 0;
                for (int b = 0; b < 8; b++)
                    val = (val << 1) | bits[i * 8 + b];
                data[i] = (byte)val;
            }

            // Dolgu baytları (0xEC, 0x11)
            int pos = bits.Count / 8;
            bool toggle = true;
            while (pos < dataCount)
            {
                data[pos++] = toggle ? (byte)0xEC : (byte)0x11;
                toggle = !toggle;
            }

            byte[] ecc = ReedSolomonHesapla(data, eccCount);
            byte[] all = new byte[dataCount + eccCount];
            Buffer.BlockCopy(data, 0, all, 0, dataCount);
            Buffer.BlockCopy(ecc, 0, all, dataCount, eccCount);
            return all;
        }

        private static void BitEkle(List<int> bits, int value, int length)
        {
            for (int i = length - 1; i >= 0; i--)
                bits.Add((value >> i) & 1);
        }

        private static byte[] ReedSolomonHesapla(byte[] data, int eccCount)
        {
            byte[] gen = new byte[] { 1 };
            for (int i = 0; i < eccCount; i++)
            {
                byte[] factor = new byte[] { 1, (byte)GfExp[i] };
                gen = PolinomCarp(gen, factor);
            }

            byte[] rem = new byte[eccCount];
            foreach (byte b in data)
            {
                byte factor = (byte)(b ^ rem[0]);
                Array.Copy(rem, 1, rem, 0, eccCount - 1);
                rem[eccCount - 1] = 0;
                if (factor != 0)
                {
                    for (int j = 0; j < eccCount; j++)
                        rem[j] ^= GfCarp(gen[j + 1], factor);
                }
            }
            return rem;
        }

        private static byte[] PolinomCarp(byte[] a, byte[] b)
        {
            byte[] res = new byte[a.Length + b.Length - 1];
            for (int i = 0; i < a.Length; i++)
                for (int j = 0; j < b.Length; j++)
                    res[i + j] ^= GfCarp(a[i], b[j]);
            return res;
        }

        private static byte GfCarp(byte a, byte b)
        {
            if (a == 0 || b == 0) return 0;
            return (byte)GfExp[GfLog[a] + GfLog[b]];
        }

        private static bool[,] SabitDesenleriYerlestir(int version, int size, bool[,] isFunction)
        {
            bool[,] m = new bool[size, size];

            FinderEkle(m, isFunction, size, 0, 0);
            FinderEkle(m, isFunction, size, 0, size - 7);
            FinderEkle(m, isFunction, size, size - 7, 0);

            if (version >= 2)
            {
                int center = size - 7;
                AlignmentEkle(m, isFunction, center, center);
            }

            // Timing desenleri
            for (int i = 8; i < size - 8; i++)
            {
                bool koyu = (i % 2 == 0);
                m[6, i] = koyu;
                isFunction[6, i] = true;
                m[i, 6] = koyu;
                isFunction[i, 6] = true;
            }

            // Dark module
            m[size - 8, 8] = true;
            isFunction[size - 8, 8] = true;

            // Format bilgi alanlarını rezerve et
            for (int i = 0; i <= 8; i++)
            {
                if (i != 6)
                {
                    isFunction[8, i] = true;
                    isFunction[i, 8] = true;
                }
            }
            for (int i = size - 8; i < size; i++)
            {
                isFunction[8, i] = true;
                isFunction[i, 8] = true;
            }

            return m;
        }

        private static void FinderEkle(bool[,] m, bool[,] isFunction, int size, int top, int left)
        {
            for (int r = -1; r <= 7; r++)
            {
                for (int c = -1; c <= 7; c++)
                {
                    int rr = top + r;
                    int cc = left + c;
                    if (rr < 0 || rr >= size || cc < 0 || cc >= size) continue;

                    bool koyu = (r >= 0 && r <= 6 && c >= 0 && c <= 6) &&
                                (r == 0 || r == 6 || c == 0 || c == 6 || (r >= 2 && r <= 4 && c >= 2 && c <= 4));
                    m[rr, cc] = koyu;
                    isFunction[rr, cc] = true;
                }
            }
        }

        private static void AlignmentEkle(bool[,] m, bool[,] isFunction, int centerRow, int centerCol)
        {
            for (int r = -2; r <= 2; r++)
            {
                for (int c = -2; c <= 2; c++)
                {
                    bool koyu = Math.Max(Math.Abs(r), Math.Abs(c)) != 1;
                    m[centerRow + r, centerCol + c] = koyu;
                    isFunction[centerRow + r, centerCol + c] = true;
                }
            }
        }

        private static void VeriyiYerlestir(bool[,] m, bool[,] isFunction, int size, byte[] codewords)
        {
            int bitIdx = 0;
            int totalBits = codewords.Length * 8;
            bool yukari = true;

            for (int right = size - 1; right >= 1; right -= 2)
            {
                if (right == 6) right = 5;
                for (int step = 0; step < size; step++)
                {
                    int r = yukari ? (size - 1 - step) : step;
                    for (int dx = 0; dx < 2; dx++)
                    {
                        int c = right - dx;
                        if (isFunction[r, c]) continue;

                        bool bit = false;
                        if (bitIdx < totalBits)
                        {
                            bit = ((codewords[bitIdx >> 3] >> (7 - (bitIdx & 7))) & 1) != 0;
                            bitIdx++;
                        }
                        m[r, c] = bit;
                    }
                }
                yukari = !yukari;
            }
        }

        private static void MaskeUygula(bool[,] m, bool[,] isFunction, int size, int mask)
        {
            for (int r = 0; r < size; r++)
            {
                for (int c = 0; c < size; c++)
                {
                    if (isFunction[r, c]) continue;
                    bool invert;
                    switch (mask)
                    {
                        case 0: invert = (r + c) % 2 == 0; break;
                        case 1: invert = r % 2 == 0; break;
                        case 2: invert = c % 3 == 0; break;
                        case 3: invert = (r + c) % 3 == 0; break;
                        case 4: invert = (r / 2 + c / 3) % 2 == 0; break;
                        case 5: invert = (r * c) % 2 + (r * c) % 3 == 0; break;
                        case 6: invert = ((r * c) % 2 + (r * c) % 3) % 2 == 0; break;
                        default: invert = ((r + c) % 2 + (r * c) % 3) % 2 == 0; break;
                    }
                    if (invert) m[r, c] = !m[r, c];
                }
            }
        }

        private static void FormatBilgisiYaz(bool[,] m, int size, int mask)
        {
            // ECC Level L = 01
            int data = (0b01 << 3) | mask;
            int rem = data;
            for (int i = 0; i < 10; i++)
                rem = (rem << 1) ^ (((rem >> 9) & 1) * 0x537);
            int bits = ((data << 10) | rem) ^ 0x5412;

            for (int i = 0; i <= 5; i++)
                m[8, i] = ((bits >> (14 - i)) & 1) != 0;
            m[8, 7] = ((bits >> 8) & 1) != 0;
            m[8, 8] = ((bits >> 7) & 1) != 0;
            m[7, 8] = ((bits >> 6) & 1) != 0;
            for (int i = 0; i <= 5; i++)
                m[5 - i, 8] = ((bits >> (5 - i)) & 1) != 0;

            for (int i = 0; i < 7; i++)
                m[size - 1 - i, 8] = ((bits >> (14 - i)) & 1) != 0;
            for (int i = 0; i < 8; i++)
                m[8, size - 8 + i] = ((bits >> (7 - i)) & 1) != 0;
        }

        private static int CezaPuaniHesapla(bool[,] m, int size)
        {
            int penalty = 0;

            // Kural 1: Yatay ve dikey ardışık aynı renkler
            for (int r = 0; r < size; r++)
            {
                int runH = 1, runV = 1;
                for (int c = 1; c < size; c++)
                {
                    if (m[r, c] == m[r, c - 1]) runH++;
                    else { if (runH >= 5) penalty += 3 + (runH - 5); runH = 1; }

                    if (m[c, r] == m[c - 1, r]) runV++;
                    else { if (runV >= 5) penalty += 3 + (runV - 5); runV = 1; }
                }
                if (runH >= 5) penalty += 3 + (runH - 5);
                if (runV >= 5) penalty += 3 + (runV - 5);
            }

            // Kural 2: 2x2 aynı renk bloklar
            for (int r = 0; r < size - 1; r++)
            {
                for (int c = 0; c < size - 1; c++)
                {
                    bool color = m[r, c];
                    if (m[r, c + 1] == color && m[r + 1, c] == color && m[r + 1, c + 1] == color)
                        penalty += 3;
                }
            }

            // Kural 4: Koyu modül oranı
            int dark = 0;
            for (int r = 0; r < size; r++)
                for (int c = 0; c < size; c++)
                    if (m[r, c]) dark++;

            int total = size * size;
            int k = Math.Abs(dark * 20 - total * 10) / total;
            penalty += k * 10;

            return penalty;
        }
    }
}
