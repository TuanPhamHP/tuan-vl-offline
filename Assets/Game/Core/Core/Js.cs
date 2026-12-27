using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using System.Text;

namespace LacKiem.Core
{
    /// <summary>Các phép có ngữ nghĩa riêng của JS, để lõi C# ra đúng từng bit như bản web (docs/port/quy-uoc-port.md mục 5).</summary>
    public static class Js
    {
        /// <summary>Math.round: lẻ đúng 0,5 thì làm tròn lên phía +∞.</summary>
        public static double Round(double x)
        {
            if (double.IsNaN(x) || double.IsInfinity(x)) return x;
            double r = Math.Floor(x);
            if (x - r >= 0.5) r += 1;
            // x trong [-0,5; -0] cho -0 như JS
            if (r == 0 && (x < 0 || (x == 0 && BitConverter.DoubleToInt64Bits(x) < 0))) return -0.0;
            return r;
        }

        /// <summary>x | 0: cắt phần lẻ rồi quấn theo 2^32 như ToInt32 của JS.</summary>
        public static int ToInt32(double x) => unchecked((int)ToUint32(x));

        /// <summary>x &gt;&gt;&gt; 0: ToUint32 của JS.</summary>
        public static uint ToUint32(double x)
        {
            if (double.IsNaN(x) || double.IsInfinity(x)) return 0;
            double t = Math.Truncate(x);
            double m = t % 4294967296.0;
            if (m < 0) m += 4294967296.0;
            return (uint)m;
        }

        /// <summary>Math.imul.</summary>
        public static int Imul(int a, int b) => unchecked(a * b);

        /// <summary>
        /// Số nguyên hiển thị cho người chơi có dấu chấm ngăn hàng nghìn như Fmt.Num của giao diện (95.000, −1.200); số lẻ, số mũ thì như Num.
        /// Dùng cho chữ trong lời nhắn, lý do, nhật ký; khóa lưu, id vẫn dùng Num (chủ dự án 27/12/2026: "95000" phải là "95.000")
        /// </summary>
        public static string Grp(double x)
        {
            string s = Num(x); if (s.IndexOf('.') >= 0 || s.IndexOf('e') >= 0 || s.IndexOf('N') >= 0 || s.IndexOf('I') >= 0) return s;
            int neg = s.StartsWith("-", StringComparison.Ordinal) ? 1 : 0;
            for (int i = s.Length - 3; i > neg; i -= 3) s = s.Substring(0, i) + "." + s.Substring(i);
            return s;
        }

        /// <summary>
        /// String(x): số sang chuỗi như JS (DoubleToStringView của V8): chữ số ngắn nhất đọc lại ra đúng x,
        /// nhiều cách cùng ngắn thì lấy cách gần x nhất (port GenerateShortestDigits trong bignum-dtoa.cc).
        /// Không dựa vào định dạng số của runtime.
        /// </summary>
        public static string Num(double x)
        {
            if (double.IsNaN(x)) return "NaN";
            if (double.IsPositiveInfinity(x)) return "Infinity";
            if (double.IsNegativeInfinity(x)) return "-Infinity";
            if (x == 0) return "0";
            // Số nguyên dưới 2^53: chữ số ngắn nhất chính là số nguyên đó
            if (Math.Abs(x) < 9007199254740992.0 && Math.Floor(x) == x)
                return ((long)x).ToString(CultureInfo.InvariantCulture);

            ShortestDigits(Math.Abs(x), out string digits, out int point);
            int length = digits.Length;
            var sb = new StringBuilder(32);
            if (x < 0) sb.Append('-');
            if (length <= point && point <= 21)
            {
                sb.Append(digits);
                sb.Append('0', point - length);
            }
            else if (0 < point && point <= 21)
            {
                sb.Append(digits, 0, point);
                sb.Append('.');
                sb.Append(digits, point, length - point);
            }
            else if (point <= 0 && point > -6)
            {
                sb.Append("0.");
                sb.Append('0', -point);
                sb.Append(digits);
            }
            else
            {
                sb.Append(digits[0]);
                if (length != 1)
                {
                    sb.Append('.');
                    sb.Append(digits, 1, length - 1);
                }
                sb.Append('e');
                sb.Append(point >= 0 ? '+' : '-');
                int exponent = point - 1;
                if (exponent < 0) exponent = -exponent;
                sb.Append(exponent.ToString(CultureInfo.InvariantCulture));
            }
            return sb.ToString();
        }

        /// <summary>Chữ số ngắn nhất của v &gt; 0 hữu hạn; v = 0.digits * 10^point.</summary>
        static void ShortestDigits(double v, out string digits, out int point)
        {
            long bits = BitConverter.DoubleToInt64Bits(v);
            int be = (int)((bits >> 52) & 0x7FF);
            long frac = bits & 0xFFFFFFFFFFFFFL;
            long f;
            int e;
            if (be == 0) { f = frac; e = -1074; }
            else { f = frac | (1L << 52); e = be - 1075; }
            bool isEven = (f & 1) == 0;
            // Biên dưới gần hơn khi phần định trị vật lý bằng 0 và không phải số nhỏ nhất của dải chuẩn
            bool lowerCloser = frac == 0 && be > 1;

            // v = r / s; biên trên (r + mp) / s, biên dưới (r - mm) / s
            BigInteger r, s, mp, mm;
            if (e >= 0)
            {
                BigInteger p2 = BigInteger.One << e;
                if (!lowerCloser) { r = (BigInteger)f * p2 * 2; s = 2; mp = p2; mm = p2; }
                else { r = (BigInteger)f * p2 * 4; s = 4; mp = p2 * 2; mm = p2; }
            }
            else
            {
                if (!lowerCloser) { r = (BigInteger)f * 2; s = BigInteger.One << (1 - e); mp = 1; mm = 1; }
                else { r = (BigInteger)f * 4; s = BigInteger.One << (2 - e); mp = 2; mm = 1; }
            }

            // point: số nhỏ nhất để biên trên < 10^point (chẵn) hoặc ≤ 10^point (lẻ), như FixupMultiply10
            int k = (int)Math.Ceiling(Math.Log10(v));
            while (true)
            {
                if (UpperBelowPow10(r + mp, s, k, isEven)) { if (!UpperBelowPow10(r + mp, s, k - 1, isEven)) break; k--; }
                else k++;
            }
            point = k;
            // Chuẩn hóa để chữ số đầu là phần nguyên của r / s: v = (r / s) * 10^(point - 1)
            int sc = point - 1;
            if (sc >= 0) s *= BigInteger.Pow(10, sc);
            else
            {
                BigInteger t = BigInteger.Pow(10, -sc);
                r *= t; mp *= t; mm *= t;
            }

            var buf = new StringBuilder(20);
            while (true)
            {
                BigInteger digit = BigInteger.DivRem(r, s, out r);
                buf.Append((char)('0' + (int)digit));
                bool inMinus = isEven ? r <= mm : r < mm;
                int cp = (r + mp).CompareTo(s);
                bool inPlus = isEven ? cp >= 0 : cp > 0;
                if (!inMinus && !inPlus)
                {
                    r *= 10; mm *= 10; mp *= 10;
                    continue;
                }
                if (inMinus && inPlus)
                {
                    // hai cách đều được: lấy cách gần v hơn, hòa thì chữ số chẵn
                    int c2 = (r * 2).CompareTo(s);
                    if (c2 > 0 || (c2 == 0 && ((buf[buf.Length - 1] - '0') & 1) == 1)) buf[buf.Length - 1]++;
                }
                else if (inPlus) buf[buf.Length - 1]++;
                break;
            }
            digits = buf.ToString();
        }

        /// <summary>u / s &lt; 10^k (chẵn) hoặc ≤ 10^k (lẻ).</summary>
        static bool UpperBelowPow10(BigInteger u, BigInteger s, int k, bool isEven)
        {
            int c = k >= 0 ? u.CompareTo(s * BigInteger.Pow(10, k)) : (u * BigInteger.Pow(10, -k)).CompareTo(s);
            return isEven ? c < 0 : c <= 0;
        }

        /// <summary>
        /// x.toFixed(d), d từ 0 đến 100: lấy giá trị nhị phân chính xác của |x| nhân 10^d, phần dư đúng nửa thì làm tròn lên
        /// (n lớn hơn), x &lt; 0 thì in dấu trừ (kể cả khi tròn về 0), |x| ≥ 1e21 thì như String(x).
        /// </summary>
        public static string Fixed(double x, int d)
        {
            if (d < 0 || d > 100) throw new ArgumentOutOfRangeException(nameof(d), "toFixed() digits argument must be between 0 and 100");
            if (double.IsNaN(x)) return "NaN";
            bool neg = x < 0;
            double a = Math.Abs(x);
            if (a >= 1e21) return Num(x);

            long bits = BitConverter.DoubleToInt64Bits(a);
            int be = (int)((bits >> 52) & 0x7FF);
            long frac = bits & 0xFFFFFFFFFFFFFL;
            long f;
            int e;
            if (be == 0) { f = frac; e = -1074; }
            else { f = frac | (1L << 52); e = be - 1075; }

            BigInteger n = (BigInteger)f * BigInteger.Pow(10, d);
            if (e >= 0) n <<= e;
            else
            {
                BigInteger q = n >> -e;
                BigInteger rem = n - (q << -e);
                if (rem * 2 >= (BigInteger.One << -e)) q += 1;
                n = q;
            }

            string s = n.ToString(CultureInfo.InvariantCulture);
            var sb = new StringBuilder(s.Length + d + 3);
            if (neg) sb.Append('-');
            if (d == 0) { sb.Append(s); return sb.ToString(); }
            if (s.Length <= d) s = new string('0', d + 1 - s.Length) + s;
            sb.Append(s, 0, s.Length - d);
            sb.Append('.');
            sb.Append(s, s.Length - d, d);
            return sb.ToString();
        }

        /// <summary>Array.prototype.sort với comparator: ổn định (merge sort), cmp trả số âm, 0, dương; NaN coi là 0.</summary>
        public static void Sort<T>(List<T> a, Func<T, T, double> cmp)
        {
            int n = a.Count;
            if (n < 2) return;
            var src = a.ToArray();
            var tmp = new T[n];
            for (int w = 1; w < n; w *= 2)
            {
                for (int lo = 0; lo < n; lo += 2 * w)
                {
                    int mid = Math.Min(lo + w, n), hi = Math.Min(lo + 2 * w, n), i = lo, j = mid, k = lo;
                    while (i < mid && j < hi) tmp[k++] = cmp(src[j], src[i]) < 0 ? src[j++] : src[i++];
                    while (i < mid) tmp[k++] = src[i++];
                    while (j < hi) tmp[k++] = src[j++];
                }
                var s = src; src = tmp; tmp = s;
            }
            for (int i = 0; i < n; i++) a[i] = src[i];
        }

        /// <summary>Khoảng trắng mà JS bỏ ở đầu chuỗi (WhiteSpace và LineTerminator).</summary>
        static bool IsJsSpace(char c)
        {
            int u = c;
            if (u == 0x09 || u == 0x0A || u == 0x0B || u == 0x0C || u == 0x0D || u == 0x20) return true;
            if (u == 0xA0 || u == 0x1680 || u == 0x2028 || u == 0x2029 || u == 0x202F || u == 0x205F || u == 0x3000 || u == 0xFEFF) return true;
            return u >= 0x2000 && u <= 0x200A;
        }

        /// <summary>parseFloat: bỏ khoảng trắng đầu, đọc tiền tố dài nhất là số thập phân (hoặc Infinity), không đọc được thì NaN.</summary>
        public static double ParseFloat(string s)
        {
            if (s == null) return double.NaN;
            int i = 0, n = s.Length;
            while (i < n && IsJsSpace(s[i])) i++;
            bool neg = false;
            if (i < n && (s[i] == '+' || s[i] == '-')) { neg = s[i] == '-'; i++; }
            if (string.CompareOrdinal(s, i, "Infinity", 0, 8) == 0)
                return neg ? double.NegativeInfinity : double.PositiveInfinity;
            int start = i, digits = 0;
            while (i < n && s[i] >= '0' && s[i] <= '9') { i++; digits++; }
            if (i < n && s[i] == '.')
            {
                i++;
                while (i < n && s[i] >= '0' && s[i] <= '9') { i++; digits++; }
            }
            if (digits == 0) return double.NaN;
            int end = i;
            if (i < n && (s[i] == 'e' || s[i] == 'E'))
            {
                int j = i + 1;
                if (j < n && (s[j] == '+' || s[j] == '-')) j++;
                int ed = j;
                while (j < n && s[j] >= '0' && s[j] <= '9') j++;
                if (j > ed) end = j;
            }
            double v = double.Parse(s.Substring(start, end - start), NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent, CultureInfo.InvariantCulture);
            return neg ? -v : v;
        }

        /// <summary>parseInt(s, 10): bỏ khoảng trắng đầu, dấu, rồi dãy chữ số thập phân dài nhất; không có chữ số thì NaN.</summary>
        public static double ParseInt(string s)
        {
            if (s == null) return double.NaN;
            int i = 0, n = s.Length;
            while (i < n && IsJsSpace(s[i])) i++;
            bool neg = false;
            if (i < n && (s[i] == '+' || s[i] == '-')) { neg = s[i] == '-'; i++; }
            int start = i;
            while (i < n && s[i] >= '0' && s[i] <= '9') i++;
            if (i == start) return double.NaN;
            double v = double.Parse(s.Substring(start, i - start), NumberStyles.None, CultureInfo.InvariantCulture);
            return neg ? -v : v;
        }
    }
}
