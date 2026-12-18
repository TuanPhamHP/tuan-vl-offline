using System;
using System.Numerics;

namespace LacKiem.Core
{
    /// <summary>
    /// Hàm toán khớp từng bit với Node 24 (V8 13.6) trên Linux x86-64, đã kiểm bằng Tools/JsCheck.
    /// Hypot: port Torque của V8 (src/builtins/math.tq). Sin, Cos, Atan2, Exp: port fdlibm 5.3 trong
    /// src/base/ieee754.cc của V8 (Node build không bật V8_USE_LIBM_TRIG_FUNCTIONS nên dùng fdlibm).
    /// Pow: V8 mặc định --use-std-math-pow, tức std::pow của glibc (2.43, bản có FMA vì máy có FMA);
    /// port từ thuật toán ARM optimized-routines, giữ đúng các phép FMA mà GCC đã gộp trong libm.
    /// Không có Math.FusedMultiplyAdd trong netstandard2.1 nên FMA tính bằng phần mềm (Fma bên dưới).
    /// </summary>
    public static class JsMath
    {
        // ---- Truy cập từng word của double như fdlibm ----

        static long Bits(double x) => BitConverter.DoubleToInt64Bits(x);
        static double FromBits(long b) => BitConverter.Int64BitsToDouble(b);
        static double FromBits(ulong b) => BitConverter.Int64BitsToDouble(unchecked((long)b));
        static int Hi(double x) => (int)(BitConverter.DoubleToInt64Bits(x) >> 32);
        static uint Lo(double x) => unchecked((uint)BitConverter.DoubleToInt64Bits(x));
        static double Make(int hi, uint lo) => FromBits(((long)hi << 32) | lo);
        static double SetLo(double d, uint lo) => FromBits((Bits(d) & unchecked((long)0xFFFFFFFF00000000UL)) | lo);
        static double SetHi(double d, int hi) => FromBits((Bits(d) & 0xFFFFFFFFL) | ((long)hi << 32));

        /// <summary>scalbn: nhân với 2^n chính xác (đủ cho các chỗ fdlibm dùng, không chạm vùng dưới chuẩn).</summary>
        static double Scalbn(double x, int n)
        {
            while (n > 1023) { x *= 8.98846567431158e307; n -= 1023; }      // 2^1023
            while (n < -1022) { x *= 2.2250738585072014e-308; n += 1022; }  // 2^-1022
            return x * FromBits((long)(n + 1023) << 52);
        }

        // ================= Hypot (V8 math.tq) =================

        /// <summary>Math.hypot(a, b): nhánh nhanh hai đối số của V8, không có bù Kahan.</summary>
        public static double Hypot(double a, double b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);
            if (a == double.PositiveInfinity || b == double.PositiveInfinity) return double.PositiveInfinity;
            double max = Math.Max(a, b);
            if (double.IsNaN(max)) return double.NaN;
            if (max == 0) return 0;
            return Math.Sqrt((a / max) * (a / max) + (b / max) * (b / max)) * max;
        }

        /// <summary>Math.hypot(...xs): 0 đến 3 đối số đi nhánh nhanh, nhiều hơn thì cộng Kahan.</summary>
        public static double Hypot(params double[] xs)
        {
            int n = xs.Length;
            if (n == 0) return 0;
            if (n == 1) return Math.Abs(xs[0]);
            if (n == 2) return Hypot(xs[0], xs[1]);
            if (n == 3)
            {
                double a = Math.Abs(xs[0]), b = Math.Abs(xs[1]), c = Math.Abs(xs[2]);
                if (a == double.PositiveInfinity || b == double.PositiveInfinity || c == double.PositiveInfinity)
                    return double.PositiveInfinity;
                double mx = Math.Max(Math.Max(a, b), c);
                if (double.IsNaN(mx)) return double.NaN;
                if (mx == 0) return 0;
                double pa = (a / mx) * (a / mx);
                double pb = (b / mx) * (b / mx);
                double comp = (pa + pb) - pa - pb;
                double pc = (c / mx) * (c / mx) - comp;
                return Math.Sqrt(pa + pb + pc) * mx;
            }
            var abs = new double[n];
            bool nan = false;
            double max = 0;
            for (int i = 0; i < n; i++)
            {
                double v = xs[i];
                if (double.IsNaN(v)) nan = true;
                else
                {
                    double av = Math.Abs(v);
                    abs[i] = av;
                    if (av > max) max = av;
                }
            }
            if (max == double.PositiveInfinity) return double.PositiveInfinity;
            if (nan) return double.NaN;
            if (max == 0) return 0;
            // Cộng Kahan, chuẩn hóa theo số lớn nhất để khỏi tràn
            double sum = 0, compensation = 0;
            for (int i = 0; i < n; i++)
            {
                double t = abs[i] / max;
                double summand = t * t - compensation;
                double preliminary = sum + summand;
                compensation = (preliminary - sum) - summand;
                sum = preliminary;
            }
            return Math.Sqrt(sum) * max;
        }

        // ================= Sin, Cos (fdlibm) =================

        static readonly int[] TwoOverPi =
        {
            0xA2F983, 0x6E4E44, 0x1529FC, 0x2757D1, 0xF534DD, 0xC0DB62, 0x95993C,
            0x439041, 0xFE5163, 0xABDEBB, 0xC561B7, 0x246E3A, 0x424DD2, 0xE00649,
            0x2EEA09, 0xD1921C, 0xFE1DEB, 0x1CB129, 0xA73EE8, 0x8235F5, 0x2EBB44,
            0x84E99C, 0x7026B4, 0x5F7E41, 0x3991D6, 0x398353, 0x39F49C, 0x845F8B,
            0xBDF928, 0x3B1FF8, 0x97FFDE, 0x05980F, 0xEF2F11, 0x8B5A0A, 0x6D1F6D,
            0x367ECF, 0x27CB09, 0xB74F46, 0x3F669E, 0x5FEA2D, 0x7527BA, 0xC7EBE5,
            0xF17B3D, 0x0739F7, 0x8A5292, 0xEA6BFB, 0x5FB11F, 0x8D5D08, 0x560330,
            0x46FC7B, 0x6BABF0, 0xCFBC20, 0x9AF436, 0x1DA9E3, 0x91615E, 0xE61B08,
            0x659985, 0x5F14A0, 0x68408D, 0xFFD880, 0x4D7327, 0x310606, 0x1556CA,
            0x73A8C9, 0x60E27B, 0xC08C6B,
        };

        static readonly int[] NPio2Hw =
        {
            0x3FF921FB, 0x400921FB, 0x4012D97C, 0x401921FB, 0x401F6A7A, 0x4022D97C,
            0x4025FDBB, 0x402921FB, 0x402C463A, 0x402F6A7A, 0x4031475C, 0x4032D97C,
            0x40346B9C, 0x4035FDBB, 0x40378FDB, 0x403921FB, 0x403AB41B, 0x403C463A,
            0x403DD85A, 0x403F6A7A, 0x40407E4C, 0x4041475C, 0x4042106C, 0x4042D97C,
            0x4043A28C, 0x40446B9C, 0x404534AC, 0x4045FDBB, 0x4046C6CB, 0x40478FDB,
            0x404858EB, 0x404921FB,
        };

        static readonly double[] PIo2 =
        {
            1.57079625129699707031e+00, 7.54978941586159635335e-08, 5.39030252995776476554e-15,
            3.28200341580791294123e-22, 1.27065575308067607349e-29, 1.22933308981111328932e-36,
            2.73370053816464559624e-44, 2.16741683877804819444e-51,
        };

        /// <summary>__ieee754_rem_pio2: trả n, phần dư x - n*π/2 ở y0 + y1.</summary>
        static int RemPio2(double x, out double y0, out double y1)
        {
            const double half = 5.00000000000000000000e-01,
                two24 = 1.67772160000000000000e+07,
                invpio2 = 6.36619772367581382433e-01,
                pio2_1 = 1.57079632673412561417e+00,
                pio2_1t = 6.07710050650619224932e-11,
                pio2_2 = 6.07710050630396597660e-11,
                pio2_2t = 2.02226624879595063154e-21,
                pio2_3 = 2.02226624871116645580e-21,
                pio2_3t = 8.47842766036889956997e-32;

            double z, w, t, r, fn;
            int hx = Hi(x);
            int ix = hx & 0x7FFFFFFF;
            if (ix <= 0x3FE921FB) { y0 = x; y1 = 0; return 0; }
            if (ix < 0x4002D97C)
            {
                // |x| < 3π/4, n = ±1
                if (hx > 0)
                {
                    z = x - pio2_1;
                    if (ix != 0x3FF921FB) { y0 = z - pio2_1t; y1 = (z - y0) - pio2_1t; }
                    else { z -= pio2_2; y0 = z - pio2_2t; y1 = (z - y0) - pio2_2t; }
                    return 1;
                }
                else
                {
                    z = x + pio2_1;
                    if (ix != 0x3FF921FB) { y0 = z + pio2_1t; y1 = (z - y0) + pio2_1t; }
                    else { z += pio2_2; y0 = z + pio2_2t; y1 = (z - y0) + pio2_2t; }
                    return -1;
                }
            }
            if (ix <= 0x413921FB)
            {
                // |x| ~<= 2^19 * π/2, cỡ vừa
                t = Math.Abs(x);
                int n = (int)(t * invpio2 + half);
                fn = n;
                r = t - fn * pio2_1;
                w = fn * pio2_1t;
                if (n < 32 && ix != NPio2Hw[n - 1])
                {
                    y0 = r - w;
                }
                else
                {
                    int j = ix >> 20;
                    y0 = r - w;
                    int i = j - ((int)((uint)Hi(y0) >> 20) & 0x7FF);
                    if (i > 16)
                    {
                        // vòng 2, chính xác tới 118 bit
                        t = r;
                        w = fn * pio2_2;
                        r = t - w;
                        w = fn * pio2_2t - ((t - r) - w);
                        y0 = r - w;
                        i = j - ((int)((uint)Hi(y0) >> 20) & 0x7FF);
                        if (i > 49)
                        {
                            // vòng 3, 151 bit
                            t = r;
                            w = fn * pio2_3;
                            r = t - w;
                            w = fn * pio2_3t - ((t - r) - w);
                            y0 = r - w;
                        }
                    }
                }
                y1 = (r - y0) - w;
                if (hx < 0) { y0 = -y0; y1 = -y1; return -n; }
                return n;
            }
            if (ix >= 0x7FF00000) { y0 = y1 = x - x; return 0; }
            // đối số lớn: z = scalbn(|x|, ilogb(x) - 23)
            z = SetLo(0.0, Lo(x));
            int e0 = (ix >> 20) - 1046;
            z = SetHi(z, ix - (int)((uint)e0 << 20));
            var tx = new double[3];
            for (int i = 0; i < 2; i++)
            {
                tx[i] = (int)z;
                z = (z - tx[i]) * two24;
            }
            tx[2] = z;
            int nx = 3;
            while (tx[nx - 1] == 0.0) nx--;
            var y = new double[2];
            int nn = KernelRemPio2(tx, y, e0, nx, 2);
            if (hx < 0) { y0 = -y[0]; y1 = -y[1]; return -nn; }
            y0 = y[0]; y1 = y[1];
            return nn;
        }

        /// <summary>__kernel_rem_pio2 (bảng 2/π ở TwoOverPi), prec = 2.</summary>
        static int KernelRemPio2(double[] x, double[] y, int e0, int nx, int prec)
        {
            const double two24 = 1.67772160000000000000e+07, twon24 = 5.96046447753906250000e-08;
            int[] initJk = { 2, 3, 4, 6 };
            int jz, jx, jv, jp, jk, carry, n, i, j, k, m, q0, ih;
            double z, fw;
            var iq = new int[20];
            var f = new double[20];
            var fq = new double[20];
            var q = new double[20];

            jk = initJk[prec];
            jp = jk;
            jx = nx - 1;
            jv = (e0 - 3) / 24;
            if (jv < 0) jv = 0;
            q0 = e0 - 24 * (jv + 1);

            j = jv - jx;
            m = jx + jk;
            for (i = 0; i <= m; i++, j++) f[i] = (j < 0) ? 0.0 : (double)TwoOverPi[j];

            for (i = 0; i <= jk; i++)
            {
                for (j = 0, fw = 0.0; j <= jx; j++) fw += x[j] * f[jx + i - j];
                q[i] = fw;
            }

            jz = jk;
        recompute:
            // tách q[] thành iq[] theo chiều ngược
            for (i = 0, j = jz, z = q[jz]; j > 0; i++, j--)
            {
                fw = (int)(twon24 * z);
                iq[i] = (int)(z - two24 * fw);
                z = q[j - 1] + fw;
            }

            z = Scalbn(z, q0);
            z -= 8.0 * Math.Floor(z * 0.125);
            n = (int)z;
            z -= n;
            ih = 0;
            if (q0 > 0)
            {
                i = iq[jz - 1] >> (24 - q0);
                n += i;
                iq[jz - 1] -= i << (24 - q0);
                ih = iq[jz - 1] >> (23 - q0);
            }
            else if (q0 == 0)
            {
                ih = iq[jz - 1] >> 23;
            }
            else if (z >= 0.5)
            {
                ih = 2;
            }

            if (ih > 0)
            {
                n += 1;
                carry = 0;
                for (i = 0; i < jz; i++)
                {
                    j = iq[i];
                    if (carry == 0)
                    {
                        if (j != 0) { carry = 1; iq[i] = 0x1000000 - j; }
                    }
                    else iq[i] = 0xFFFFFF - j;
                }
                if (q0 > 0)
                {
                    switch (q0)
                    {
                        case 1: iq[jz - 1] &= 0x7FFFFF; break;
                        case 2: iq[jz - 1] &= 0x3FFFFF; break;
                    }
                }
                if (ih == 2)
                {
                    z = 1.0 - z;
                    if (carry != 0) z -= Scalbn(1.0, q0);
                }
            }

            if (z == 0.0)
            {
                j = 0;
                for (i = jz - 1; i >= jk; i--) j |= iq[i];
                if (j == 0)
                {
                    // cần tính lại với thêm số hạng
                    for (k = 1; jk >= k && iq[jk - k] == 0; k++) { }
                    for (i = jz + 1; i <= jz + k; i++)
                    {
                        f[jx + i] = TwoOverPi[jv + i];
                        for (j = 0, fw = 0.0; j <= jx; j++) fw += x[j] * f[jx + i - j];
                        q[i] = fw;
                    }
                    jz += k;
                    goto recompute;
                }
            }

            if (z == 0.0)
            {
                jz -= 1;
                q0 -= 24;
                while (iq[jz] == 0) { jz--; q0 -= 24; }
            }
            else
            {
                z = Scalbn(z, -q0);
                if (z >= two24)
                {
                    fw = (int)(twon24 * z);
                    iq[jz] = (int)(z - two24 * fw);
                    jz += 1;
                    q0 += 24;
                    iq[jz] = (int)fw;
                }
                else iq[jz] = (int)z;
            }

            fw = Scalbn(1.0, q0);
            for (i = jz; i >= 0; i--)
            {
                q[i] = fw * iq[i];
                fw *= twon24;
            }

            for (i = jz; i >= 0; i--)
            {
                for (fw = 0.0, k = 0; k <= jp && k <= jz - i; k++) fw += PIo2[k] * q[i + k];
                fq[jz - i] = fw;
            }

            // prec 2: gộp fq[] vào y[0], y[1]
            fw = 0.0;
            for (i = jz; i >= 0; i--) fw += fq[i];
            y[0] = (ih == 0) ? fw : -fw;
            fw = fq[0] - fw;
            for (i = 1; i <= jz; i++) fw += fq[i];
            y[1] = (ih == 0) ? fw : -fw;
            return n & 7;
        }

        static double KernelCos(double x, double y)
        {
            const double C1 = 4.16666666666666019037e-02, C2 = -1.38888888888741095749e-03,
                C3 = 2.48015872894767294178e-05, C4 = -2.75573143513906633035e-07,
                C5 = 2.08757232129817482790e-09, C6 = -1.13596475577881948265e-11;
            int ix = Hi(x) & 0x7FFFFFFF;
            if (ix < 0x3E400000)
            {
                if ((int)x == 0) return 1.0;
            }
            double z = x * x;
            double r = z * (C1 + z * (C2 + z * (C3 + z * (C4 + z * (C5 + z * C6)))));
            if (ix < 0x3FD33333) return 1.0 - (0.5 * z - (z * r - x * y));
            double qx = ix > 0x3FE90000 ? 0.28125 : Make(ix - 0x00200000, 0);
            double iz = 0.5 * z - qx;
            double a = 1.0 - qx;
            return a - (iz - (z * r - x * y));
        }

        static double KernelSin(double x, double y, int iy)
        {
            const double half = 5.00000000000000000000e-01,
                S1 = -1.66666666666666324348e-01, S2 = 8.33333333332248946124e-03,
                S3 = -1.98412698298579493134e-04, S4 = 2.75573137070700676789e-06,
                S5 = -2.50507602534068634195e-08, S6 = 1.58969099521155010221e-10;
            int ix = Hi(x) & 0x7FFFFFFF;
            if (ix < 0x3E400000)
            {
                if ((int)x == 0) return x;
            }
            double z = x * x;
            double v = z * x;
            double r = S2 + z * (S3 + z * (S4 + z * (S5 + z * S6)));
            if (iy == 0) return x + v * (S1 + z * r);
            return x - ((z * (half * y - v * r) - y) - v * S1);
        }

        /// <summary>Math.sin.</summary>
        public static double Sin(double x)
        {
            int ix = Hi(x) & 0x7FFFFFFF;
            if (ix <= 0x3FE921FB) return KernelSin(x, 0.0, 0);
            if (ix >= 0x7FF00000) return x - x;
            int n = RemPio2(x, out double y0, out double y1);
            switch (n & 3)
            {
                case 0: return KernelSin(y0, y1, 1);
                case 1: return KernelCos(y0, y1);
                case 2: return -KernelSin(y0, y1, 1);
                default: return -KernelCos(y0, y1);
            }
        }

        /// <summary>Math.cos.</summary>
        public static double Cos(double x)
        {
            int ix = Hi(x) & 0x7FFFFFFF;
            if (ix <= 0x3FE921FB) return KernelCos(x, 0.0);
            if (ix >= 0x7FF00000) return x - x;
            int n = RemPio2(x, out double y0, out double y1);
            switch (n & 3)
            {
                case 0: return KernelCos(y0, y1);
                case 1: return -KernelSin(y0, y1, 1);
                case 2: return -KernelCos(y0, y1);
                default: return KernelSin(y0, y1, 1);
            }
        }

        // ================= Atan, Atan2 (fdlibm) =================

        static readonly double[] AtanHi =
        {
            4.63647609000806093515e-01, 7.85398163397448278999e-01,
            9.82793723247329054082e-01, 1.57079632679489655800e+00,
        };

        static readonly double[] AtanLo =
        {
            2.26987774529616870924e-17, 3.06161699786838301793e-17,
            1.39033110312309984516e-17, 6.12323399573676603587e-17,
        };

        static readonly double[] AT =
        {
            3.33333333333329318027e-01, -1.99999999998764832476e-01, 1.42857142725034663711e-01,
            -1.11111104054623557880e-01, 9.09088713343650656196e-02, -7.69187620504482999495e-02,
            6.66107313738753120669e-02, -5.83357013379057348645e-02, 4.97687799461593236017e-02,
            -3.65315727442169155270e-02, 1.62858201153657823623e-02,
        };

        static double Atan(double x)
        {
            int hx = Hi(x);
            int ix = hx & 0x7FFFFFFF;
            int id;
            if (ix >= 0x44100000)
            {
                // |x| >= 2^66
                uint low = Lo(x);
                if (ix > 0x7FF00000 || (ix == 0x7FF00000 && low != 0)) return x + x;
                if (hx > 0) return AtanHi[3] + AtanLo[3];
                return -AtanHi[3] - AtanLo[3];
            }
            if (ix < 0x3FDC0000)
            {
                // |x| < 0.4375
                if (ix < 0x3E400000) return x;   // |x| < 2^-27
                id = -1;
            }
            else
            {
                x = Math.Abs(x);
                if (ix < 0x3FF30000)
                {
                    if (ix < 0x3FE60000) { id = 0; x = (2.0 * x - 1.0) / (2.0 + x); }
                    else { id = 1; x = (x - 1.0) / (x + 1.0); }
                }
                else
                {
                    if (ix < 0x40038000) { id = 2; x = (x - 1.5) / (1.0 + 1.5 * x); }
                    else { id = 3; x = -1.0 / x; }
                }
            }
            double z = x * x;
            double w = z * z;
            double s1 = z * (AT[0] + w * (AT[2] + w * (AT[4] + w * (AT[6] + w * (AT[8] + w * AT[10])))));
            double s2 = w * (AT[1] + w * (AT[3] + w * (AT[5] + w * (AT[7] + w * AT[9]))));
            if (id < 0) return x - x * (s1 + s2);
            z = AtanHi[id] - ((x * (s1 + s2) - AtanLo[id]) - x);
            return hx < 0 ? -z : z;
        }

        /// <summary>Math.atan2(y, x).</summary>
        public static double Atan2(double y, double x)
        {
            const double tiny = 1.0e-300,
                pi_o_4 = 7.8539816339744827900E-01,
                pi_o_2 = 1.5707963267948965580E+00,
                pi = 3.1415926535897931160E+00,
                pi_lo = 1.2246467991473531772E-16;

            int hx = Hi(x), hy = Hi(y);
            uint lx = Lo(x), ly = Lo(y);
            int ix = hx & 0x7FFFFFFF, iy = hy & 0x7FFFFFFF;
            if ((ix | (int)((lx | unchecked((uint)(-(int)lx))) >> 31)) > 0x7FF00000 ||
                (iy | (int)((ly | unchecked((uint)(-(int)ly))) >> 31)) > 0x7FF00000)
                return x + y;   // có NaN
            if ((unchecked(hx - 0x3FF00000) | (int)lx) == 0) return Atan(y);   // x = 1.0
            int m = ((hy >> 31) & 1) | ((hx >> 30) & 2);   // 2*dấu(x) + dấu(y)

            if ((iy | (int)ly) == 0)
            {
                switch (m)
                {
                    case 0:
                    case 1: return y;
                    case 2: return pi + tiny;
                    default: return -pi - tiny;
                }
            }
            if ((ix | (int)lx) == 0) return hy < 0 ? -pi_o_2 - tiny : pi_o_2 + tiny;

            if (ix == 0x7FF00000)
            {
                if (iy == 0x7FF00000)
                {
                    switch (m)
                    {
                        case 0: return pi_o_4 + tiny;
                        case 1: return -pi_o_4 - tiny;
                        case 2: return 3.0 * pi_o_4 + tiny;
                        default: return -3.0 * pi_o_4 - tiny;
                    }
                }
                switch (m)
                {
                    case 0: return 0.0;
                    case 1: return -0.0;
                    case 2: return pi + tiny;
                    default: return -pi - tiny;
                }
            }
            if (iy == 0x7FF00000) return hy < 0 ? -pi_o_2 - tiny : pi_o_2 + tiny;

            double z;
            int k = (iy - ix) >> 20;
            if (k > 60) { z = pi_o_2 + 0.5 * pi_lo; m &= 1; }
            else if (hx < 0 && k < -60) z = 0.0;
            else z = Atan(Math.Abs(y / x));
            switch (m)
            {
                case 0: return z;
                case 1: return -z;
                case 2: return pi - (z - pi_lo);
                default: return (z - pi_lo) - pi;
            }
        }

        // ================= Exp (fdlibm) =================

        /// <summary>Math.exp.</summary>
        public static double Exp(double x)
        {
            const double o_threshold = 7.09782712893383973096e+02,
                u_threshold = -7.45133219101941108420e+02,
                ln2HI0 = 6.93147180369123816490e-01,
                ln2LO0 = 1.90821492927058770002e-10,
                invln2 = 1.44269504088896338700e+00,
                P1 = 1.66666666666666019037e-01, P2 = -2.77777777770155933842e-03,
                P3 = 6.61375632143793436117e-05, P4 = -1.65339022054652515390e-06,
                P5 = 4.13813679705723846039e-08,
                E = 2.718281828459045,
                huge = 1.0e+300,
                twom1000 = 9.33263618503218878990e-302,
                two1023 = 8.988465674311579539e307;

            double y, hi = 0.0, lo = 0.0, c, t, twopk;
            int k = 0;
            uint hx = (uint)Hi(x);
            int xsb = (int)((hx >> 31) & 1);
            hx &= 0x7FFFFFFF;

            if (hx >= 0x40862E42)
            {
                // |x| >= 709.78...
                if (hx >= 0x7FF00000)
                {
                    if (((hx & 0xFFFFF) | Lo(x)) != 0) return x + x;   // NaN
                    return xsb == 0 ? x : 0.0;
                }
                if (x > o_threshold) return huge * huge;
                if (x < u_threshold) return twom1000 * twom1000;
            }

            if (hx > 0x3FD62E42)
            {
                // |x| > 0.5 ln2
                if (hx < 0x3FF0A2B2)
                {
                    // và |x| < 1.5 ln2; V8 trả thẳng E cho exp(1)
                    if (x == 1.0) return E;
                    hi = xsb == 0 ? x - ln2HI0 : x + ln2HI0;
                    lo = xsb == 0 ? ln2LO0 : -ln2LO0;
                    k = 1 - xsb - xsb;
                }
                else
                {
                    k = (int)(invln2 * x + (xsb == 0 ? 0.5 : -0.5));
                    t = k;
                    hi = x - t * ln2HI0;
                    lo = t * ln2LO0;
                }
                x = hi - lo;
            }
            else if (hx < 0x3E300000)
            {
                // |x| < 2^-28
                return 1.0 + x;
            }
            else k = 0;

            t = x * x;
            if (k >= -1021) twopk = Make(0x3FF00000 + (int)((uint)k << 20), 0);
            else twopk = Make(0x3FF00000 + (int)((uint)(k + 1000) << 20), 0);
            c = x - t * (P1 + t * (P2 + t * (P3 + t * (P4 + t * P5))));
            if (k == 0) return 1.0 - ((x * c) / (c - 2.0) - x);
            y = 1.0 - ((lo - (x * c) / (2.0 - c)) - hi);
            if (k >= -1021)
            {
                if (k == 1024) return y * 2.0 * two1023;
                return y * twopk;
            }
            return y * twopk * twom1000;
        }

        // ================= Pow =================

        /// <summary>Math.pow và **: v8::internal::math::pow với --use-std-math-pow (mặc định), rồi std::pow của glibc.</summary>
        public static double Pow(double x, double y)
        {
            if (double.IsNaN(y)) return double.NaN;
            if (double.IsInfinity(y) && (x == 1 || x == -1)) return double.NaN;
            // V8 làm như bộ biên dịch tối ưu: x ** 2 là x * x, x ** 0.5 là sqrt
            if (y == 2) return x * x;
            if (y == 0.5)
            {
                if (double.IsInfinity(x)) return double.PositiveInfinity;
                return Math.Sqrt(x + 0);
            }
            return GlibcPow(x, y);
        }

        const ulong PowOff = 0x3fe6955500000000UL;
        const uint SignBias = 0x800 << 7;
        const ulong AsOne = 0x3FF0000000000000UL;
        const ulong AsInf = 0x7FF0000000000000UL;

        static double Oflow(uint sign) => sign != 0 ? double.NegativeInfinity : double.PositiveInfinity;
        static double Uflow(uint sign) => sign != 0 ? -0.0 : 0.0;

        /// <summary>0: không nguyên, 1: nguyên lẻ, 2: nguyên chẵn (iy là bit của số hữu hạn khác 0).</summary>
        static int CheckInt(ulong iy)
        {
            int e = (int)(iy >> 52 & 0x7ff);
            if (e < 0x3ff) return 0;
            if (e > 0x3ff + 52) return 2;
            if ((iy & ((1UL << (0x3ff + 52 - e)) - 1)) != 0) return 0;
            if ((iy & (1UL << (0x3ff + 52 - e))) != 0) return 1;
            return 2;
        }

        static bool ZeroInfNan(ulong i) => 2 * i - 1 >= 2 * AsInf - 1;

        /// <summary>__pow của glibc 2.43, bản __ieee754_pow_fma: mỗi Fma ứng với một lệnh vfmadd trong libm.</summary>
        static double GlibcPow(double x, double y)
        {
            uint signBias = 0;
            ulong ix = (ulong)Bits(x), iy = (ulong)Bits(y);
            uint topx = (uint)(ix >> 52), topy = (uint)(iy >> 52);
            if (topx - 0x001u >= 0x7ffu - 0x001u || (topy & 0x7ffu) - 0x3beu >= 0x43eu - 0x3beu)
            {
                if (ZeroInfNan(iy))
                {
                    if (2 * iy == 0) return 1.0;
                    if (ix == AsOne) return 1.0;
                    if (2 * ix > 2 * AsInf || 2 * iy > 2 * AsInf) return x + y;
                    if (2 * ix == 2 * AsOne) return 1.0;
                    if ((2 * ix < 2 * AsOne) == ((iy >> 63) == 0)) return 0.0;
                    return y * y;
                }
                if (ZeroInfNan(ix))
                {
                    double x2 = x * x;
                    if ((ix >> 63) != 0 && CheckInt(iy) == 1) x2 = -x2;
                    return (iy >> 63) != 0 ? 1 / x2 : x2;
                }
                // x, y hữu hạn khác 0
                if ((ix >> 63) != 0)
                {
                    int yint = CheckInt(iy);
                    if (yint == 0) return double.NaN;
                    if (yint == 1) signBias = SignBias;
                    ix &= 0x7fffffffffffffffUL;
                    topx &= 0x7ff;
                }
                if ((topy & 0x7ffu) - 0x3beu >= 0x43eu - 0x3beu)
                {
                    if (ix == AsOne) return 1.0;
                    if ((topy & 0x7ff) < 0x3be) return ix > AsOne ? 1.0 + y : 1.0 - y;
                    return (ix > AsOne) == (topy < 0x800) ? Oflow(0) : Uflow(0);
                }
                if (topx == 0)
                {
                    // x dưới chuẩn: chuẩn hóa
                    ix = (ulong)Bits(x * 4503599627370496.0);   // 0x1p52
                    ix &= 0x7fffffffffffffffUL;
                    ix -= 52UL << 52;
                }
            }

            double lhi = PowLog(ix, out double llo);
            double ehi = y * lhi;
            uint abstop = (uint)((ulong)Bits(ehi) >> 52) & 0x7ff;
            if (abstop - 0x3c9u >= 0x408u - 0x3c9u)
            {
                if (abstop - 0x3c9u >= 0x80000000u)
                {
                    double one = 1.0 + ehi;
                    return signBias != 0 ? -one : one;
                }
                if (abstop >= 0x409) return ((ulong)Bits(ehi) >> 63) != 0 ? Uflow(signBias) : Oflow(signBias);
                abstop = 0;
            }
            double elo = Fma(y, llo, Fma(lhi, y, -ehi));
            return PowExp(ehi, elo, signBias, abstop);
        }

        /// <summary>log_inline của pow: log(x) = hi + tail, thêm khoảng 15 bit chính xác.</summary>
        static double PowLog(ulong ix, out double tail)
        {
            ulong tmp = ix - PowOff;
            int i = (int)((tmp >> 45) % 128);
            int k = (int)((long)tmp >> 52);
            ulong iz = ix - (tmp & 0xfffUL << 52);
            double z = FromBits(iz);
            double kd = k;
            double invc = FromBits(PowTab[3 * i]), logc = FromBits(PowTab[3 * i + 1]), logctail = FromBits(PowTab[3 * i + 2]);

            double r = Fma(z, invc, -1.0);
            double t1 = Fma(kd, PowLn2hi, logc);
            double t2 = t1 + r;
            double lo1 = Fma(kd, PowLn2lo, logctail);
            double lo2 = t1 - t2 + r;
            double ar = PowA0 * r;
            double ar2 = r * ar;
            double ar3 = r * ar2;
            double hi = t2 + ar2;
            double lo3 = Fma(ar, r, -ar2);
            double lo4 = t2 - hi + ar2;
            // p = ar3 * (A1 + r*A2 + ar2*(A3 + r*A4 + ar2*(A5 + r*A6))), GCC gộp thành chuỗi FMA
            double q56 = Fma(r, PowA6, PowA5);
            double q36 = Fma(q56, ar2, Fma(r, PowA4, PowA3));
            double q16 = Fma(ar2, q36, Fma(r, PowA2, PowA1));
            double lo = Fma(ar3, q16, ((lo1 + lo2) + lo3) + lo4);
            double yy = hi + lo;
            tail = hi - yy + lo;
            return yy;
        }

        /// <summary>exp_inline của pow: dấu * exp(x + xtail).</summary>
        static double PowExp(double x, double xtail, uint signBias, uint abstop)
        {
            double kd = Fma(x, ExpInvLn2N, ExpShift);
            ulong ki = (ulong)Bits(kd);
            kd -= ExpShift;
            double r = Fma(kd, ExpNegLn2loN, Fma(kd, ExpNegLn2hiN, x));
            r = xtail + r;
            int idx = (int)(2 * (ki % 128));
            ulong top = (ki + signBias) << 45;
            double tail = FromBits(ExpTab[idx]);
            ulong sbits = ExpTab[idx + 1] + top;
            double r2 = r * r;
            double tmp = Fma(r2 * r2, Fma(r, ExpC5, ExpC4), Fma(Fma(r, ExpC3, ExpC2), r2, tail + r));
            if (abstop == 0) return PowSpecial(tmp, sbits, ki);
            double scale = FromBits(sbits);
            return Fma(scale, tmp, scale);
        }

        /// <summary>specialcase của pow: kết quả có thể tràn hoặc dưới chuẩn.</summary>
        static double PowSpecial(double tmp, ulong sbits, ulong ki)
        {
            double scale, y;
            if ((ki & 0x80000000) == 0)
            {
                // k > 0: số mũ của scale có thể đã tràn
                sbits -= 1009UL << 52;
                scale = FromBits(sbits);
                y = Fma(scale, tmp, scale);
                return y * FromBits(0x7F00000000000000UL);   // 0x1p1009
            }
            // k < 0: cẩn thận vùng dưới chuẩn
            sbits += 1022UL << 52;
            scale = FromBits(sbits);
            double st = scale * tmp;
            y = scale + st;
            if (Math.Abs(y) < 1.0)
            {
                double one = y < 0.0 ? -1.0 : 1.0;
                double lo = scale - y + st;
                double hi = one + y;
                lo = one - hi + y + lo;
                y = (hi + lo) - one;
                if (y == 0.0) y = FromBits(sbits & 0x8000000000000000UL);
            }
            return 2.2250738585072014e-308 * y;   // 0x1p-1022
        }

        // ---- Hằng của glibc (chép từ bit trong libm.so.6 2.43, khớp e_pow_log_data.c, e_exp_data.c) ----

        static readonly double PowLn2hi = FromBits(0x3FE62E42FEFA3800UL);
        static readonly double PowLn2lo = FromBits(0x3D2EF35793C76730UL);
        static readonly double PowA0 = FromBits(0xBFE0000000000000UL);
        static readonly double PowA1 = FromBits(0xBFE5555555555560UL);
        static readonly double PowA2 = FromBits(0x3FE0000000000006UL);
        static readonly double PowA3 = FromBits(0x3FE999999959554EUL);
        static readonly double PowA4 = FromBits(0xBFE555555529A47AUL);
        static readonly double PowA5 = FromBits(0xBFF2495B9B4845E9UL);
        static readonly double PowA6 = FromBits(0x3FF0002B8B263FC3UL);

        static readonly double ExpInvLn2N = FromBits(0x40671547652B82FEUL);
        static readonly double ExpNegLn2hiN = FromBits(0xBF762E42FEFA0000UL);
        static readonly double ExpNegLn2loN = FromBits(0xBD0CF79ABC9E3B3AUL);
        static readonly double ExpC2 = FromBits(0x3FDFFFFFFFFFFDBDUL);
        static readonly double ExpC3 = FromBits(0x3FC555555555543CUL);
        static readonly double ExpC4 = FromBits(0x3FA55555CF172B91UL);
        static readonly double ExpC5 = FromBits(0x3F81111167A4D017UL);
        static readonly double ExpShift = FromBits(0x4338000000000000UL);

        /// <summary>Bảng log của pow: mỗi dòng invc, logc, logctail (bit).</summary>
        static readonly ulong[] PowTab =
        {
            0x3FF6A00000000000UL, 0xBFD62C82F2B9C800UL, 0x3CFAB42428375680UL,
            0x3FF6800000000000UL, 0xBFD5D1BDBF580800UL, 0xBD1CA508D8E0F720UL,
            0x3FF6600000000000UL, 0xBFD5767717455800UL, 0xBD2362A4D5B6506DUL,
            0x3FF6400000000000UL, 0xBFD51AAD872DF800UL, 0xBCE684E49EB067D5UL,
            0x3FF6200000000000UL, 0xBFD4BE5F95777800UL, 0xBD041B6993293EE0UL,
            0x3FF6000000000000UL, 0xBFD4618BC21C6000UL, 0x3D13D82F484C84CCUL,
            0x3FF5E00000000000UL, 0xBFD404308686A800UL, 0x3CDC42F3ED820B3AUL,
            0x3FF5C00000000000UL, 0xBFD3A64C55694800UL, 0x3D20B1C686519460UL,
            0x3FF5A00000000000UL, 0xBFD347DD9A988000UL, 0x3D25594DD4C58092UL,
            0x3FF5800000000000UL, 0xBFD2E8E2BAE12000UL, 0x3D267B1E99B72BD8UL,
            0x3FF5600000000000UL, 0xBFD2895A13DE8800UL, 0x3D15CA14B6CFB03FUL,
            0x3FF5600000000000UL, 0xBFD2895A13DE8800UL, 0x3D15CA14B6CFB03FUL,
            0x3FF5400000000000UL, 0xBFD22941FBCF7800UL, 0xBD165A242853DA76UL,
            0x3FF5200000000000UL, 0xBFD1C898C1699800UL, 0xBD1FAFBC68E75404UL,
            0x3FF5000000000000UL, 0xBFD1675CABABA800UL, 0x3D1F1FC63382A8F0UL,
            0x3FF4E00000000000UL, 0xBFD1058BF9AE4800UL, 0xBD26A8C4FD055A66UL,
            0x3FF4C00000000000UL, 0xBFD0A324E2739000UL, 0xBD0C6BEE7EF4030EUL,
            0x3FF4A00000000000UL, 0xBFD0402594B4D000UL, 0xBCF036B89EF42D7FUL,
            0x3FF4A00000000000UL, 0xBFD0402594B4D000UL, 0xBCF036B89EF42D7FUL,
            0x3FF4800000000000UL, 0xBFCFB9186D5E4000UL, 0x3D0D572AAB993C87UL,
            0x3FF4600000000000UL, 0xBFCEF0ADCBDC6000UL, 0x3D2B26B79C86AF24UL,
            0x3FF4400000000000UL, 0xBFCE27076E2AF000UL, 0xBD172F4F543FFF10UL,
            0x3FF4200000000000UL, 0xBFCD5C216B4FC000UL, 0x3D21BA91BBCA681BUL,
            0x3FF4000000000000UL, 0xBFCC8FF7C79AA000UL, 0x3D27794F689F8434UL,
            0x3FF4000000000000UL, 0xBFCC8FF7C79AA000UL, 0x3D27794F689F8434UL,
            0x3FF3E00000000000UL, 0xBFCBC286742D9000UL, 0x3D194EB0318BB78FUL,
            0x3FF3C00000000000UL, 0xBFCAF3C94E80C000UL, 0x3CBA4E633FCD9066UL,
            0x3FF3A00000000000UL, 0xBFCA23BC1FE2B000UL, 0xBD258C64DC46C1EAUL,
            0x3FF3A00000000000UL, 0xBFCA23BC1FE2B000UL, 0xBD258C64DC46C1EAUL,
            0x3FF3800000000000UL, 0xBFC9525A9CF45000UL, 0xBD2AD1D904C1D4E3UL,
            0x3FF3600000000000UL, 0xBFC87FA06520D000UL, 0x3D2BBDBF7FDBFA09UL,
            0x3FF3400000000000UL, 0xBFC7AB890210E000UL, 0x3D2BDB9072534A58UL,
            0x3FF3400000000000UL, 0xBFC7AB890210E000UL, 0x3D2BDB9072534A58UL,
            0x3FF3200000000000UL, 0xBFC6D60FE719D000UL, 0xBD10E46AA3B2E266UL,
            0x3FF3000000000000UL, 0xBFC5FF3070A79000UL, 0xBD1E9E439F105039UL,
            0x3FF3000000000000UL, 0xBFC5FF3070A79000UL, 0xBD1E9E439F105039UL,
            0x3FF2E00000000000UL, 0xBFC526E5E3A1B000UL, 0xBD20DE8B90075B8FUL,
            0x3FF2C00000000000UL, 0xBFC44D2B6CCB8000UL, 0x3D170CC16135783CUL,
            0x3FF2C00000000000UL, 0xBFC44D2B6CCB8000UL, 0x3D170CC16135783CUL,
            0x3FF2A00000000000UL, 0xBFC371FC201E9000UL, 0x3CF178864D27543AUL,
            0x3FF2800000000000UL, 0xBFC29552F81FF000UL, 0xBD248D301771C408UL,
            0x3FF2600000000000UL, 0xBFC1B72AD52F6000UL, 0xBD2E80A41811A396UL,
            0x3FF2600000000000UL, 0xBFC1B72AD52F6000UL, 0xBD2E80A41811A396UL,
            0x3FF2400000000000UL, 0xBFC0D77E7CD09000UL, 0x3D0A699688E85BF4UL,
            0x3FF2400000000000UL, 0xBFC0D77E7CD09000UL, 0x3D0A699688E85BF4UL,
            0x3FF2200000000000UL, 0xBFBFEC9131DBE000UL, 0xBD2575545CA333F2UL,
            0x3FF2000000000000UL, 0xBFBE27076E2B0000UL, 0x3D2A342C2AF0003CUL,
            0x3FF2000000000000UL, 0xBFBE27076E2B0000UL, 0x3D2A342C2AF0003CUL,
            0x3FF1E00000000000UL, 0xBFBC5E548F5BC000UL, 0xBD1D0C57585FBE06UL,
            0x3FF1C00000000000UL, 0xBFBA926D3A4AE000UL, 0x3D253935E85BAAC8UL,
            0x3FF1C00000000000UL, 0xBFBA926D3A4AE000UL, 0x3D253935E85BAAC8UL,
            0x3FF1A00000000000UL, 0xBFB8C345D631A000UL, 0x3D137C294D2F5668UL,
            0x3FF1A00000000000UL, 0xBFB8C345D631A000UL, 0x3D137C294D2F5668UL,
            0x3FF1800000000000UL, 0xBFB6F0D28AE56000UL, 0xBD269737C93373DAUL,
            0x3FF1600000000000UL, 0xBFB51B073F062000UL, 0x3D1F025B61C65E57UL,
            0x3FF1600000000000UL, 0xBFB51B073F062000UL, 0x3D1F025B61C65E57UL,
            0x3FF1400000000000UL, 0xBFB341D7961BE000UL, 0x3D2C5EDACCF913DFUL,
            0x3FF1400000000000UL, 0xBFB341D7961BE000UL, 0x3D2C5EDACCF913DFUL,
            0x3FF1200000000000UL, 0xBFB16536EEA38000UL, 0x3D147C5E768FA309UL,
            0x3FF1000000000000UL, 0xBFAF0A30C0118000UL, 0x3D2D599E83368E91UL,
            0x3FF1000000000000UL, 0xBFAF0A30C0118000UL, 0x3D2D599E83368E91UL,
            0x3FF0E00000000000UL, 0xBFAB42DD71198000UL, 0x3D1C827AE5D6704CUL,
            0x3FF0E00000000000UL, 0xBFAB42DD71198000UL, 0x3D1C827AE5D6704CUL,
            0x3FF0C00000000000UL, 0xBFA77458F632C000UL, 0xBD2CFC4634F2A1EEUL,
            0x3FF0C00000000000UL, 0xBFA77458F632C000UL, 0xBD2CFC4634F2A1EEUL,
            0x3FF0A00000000000UL, 0xBFA39E87B9FEC000UL, 0x3CF502B7F526FEAAUL,
            0x3FF0A00000000000UL, 0xBFA39E87B9FEC000UL, 0x3CF502B7F526FEAAUL,
            0x3FF0800000000000UL, 0xBF9F829B0E780000UL, 0xBD2980267C7E09E4UL,
            0x3FF0800000000000UL, 0xBF9F829B0E780000UL, 0xBD2980267C7E09E4UL,
            0x3FF0600000000000UL, 0xBF97B91B07D58000UL, 0xBD288D5493FAA639UL,
            0x3FF0400000000000UL, 0xBF8FC0A8B0FC0000UL, 0xBCDF1E7CF6D3A69CUL,
            0x3FF0400000000000UL, 0xBF8FC0A8B0FC0000UL, 0xBCDF1E7CF6D3A69CUL,
            0x3FF0200000000000UL, 0xBF7FE02A6B100000UL, 0xBD19E23F0DDA40E4UL,
            0x3FF0200000000000UL, 0xBF7FE02A6B100000UL, 0xBD19E23F0DDA40E4UL,
            0x3FF0000000000000UL, 0x0000000000000000UL, 0x0000000000000000UL,
            0x3FF0000000000000UL, 0x0000000000000000UL, 0x0000000000000000UL,
            0x3FEFC00000000000UL, 0x3F80101575890000UL, 0xBD10C76B999D2BE8UL,
            0x3FEF800000000000UL, 0x3F90205658938000UL, 0xBD23DC5B06E2F7D2UL,
            0x3FEF400000000000UL, 0x3F98492528C90000UL, 0xBD2AA0BA325A0C34UL,
            0x3FEF000000000000UL, 0x3FA0415D89E74000UL, 0x3D0111C05CF1D753UL,
            0x3FEEC00000000000UL, 0x3FA466AED42E0000UL, 0xBD2C167375BDFD28UL,
            0x3FEE800000000000UL, 0x3FA894AA149FC000UL, 0xBD197995D05A267DUL,
            0x3FEE400000000000UL, 0x3FACCB73CDDDC000UL, 0xBD1A68F247D82807UL,
            0x3FEE200000000000UL, 0x3FAEEA31C006C000UL, 0xBD0E113E4FC93B7BUL,
            0x3FEDE00000000000UL, 0x3FB1973BD1466000UL, 0xBD25325D560D9E9BUL,
            0x3FEDA00000000000UL, 0x3FB3BDF5A7D1E000UL, 0x3D2CC85EA5DB4ED7UL,
            0x3FED600000000000UL, 0x3FB5E95A4D97A000UL, 0xBD2C69063C5D1D1EUL,
            0x3FED400000000000UL, 0x3FB700D30AEAC000UL, 0x3CEC1E8DA99DED32UL,
            0x3FED000000000000UL, 0x3FB9335E5D594000UL, 0x3D23115C3ABD47DAUL,
            0x3FECC00000000000UL, 0x3FBB6AC88DAD6000UL, 0xBD1390802BF768E5UL,
            0x3FECA00000000000UL, 0x3FBC885801BC4000UL, 0x3D2646D1C65AACD3UL,
            0x3FEC600000000000UL, 0x3FBEC739830A2000UL, 0xBD2DC068AFE645E0UL,
            0x3FEC400000000000UL, 0x3FBFE89139DBE000UL, 0xBD2534D64FA10AFDUL,
            0x3FEC000000000000UL, 0x3FC1178E8227E000UL, 0x3D21EF78CE2D07F2UL,
            0x3FEBE00000000000UL, 0x3FC1AA2B7E23F000UL, 0x3D2CA78E44389934UL,
            0x3FEBA00000000000UL, 0x3FC2D1610C868000UL, 0x3D039D6CCB81B4A1UL,
            0x3FEB800000000000UL, 0x3FC365FCB0159000UL, 0x3CC62FA8234B7289UL,
            0x3FEB400000000000UL, 0x3FC4913D8333B000UL, 0x3D25837954FDB678UL,
            0x3FEB200000000000UL, 0x3FC527E5E4A1B000UL, 0x3D2633E8E5697DC7UL,
            0x3FEAE00000000000UL, 0x3FC6574EBE8C1000UL, 0x3D19CF8B2C3C2E78UL,
            0x3FEAC00000000000UL, 0x3FC6F0128B757000UL, 0xBD25118DE59C21E1UL,
            0x3FEAA00000000000UL, 0x3FC7898D85445000UL, 0xBD1C661070914305UL,
            0x3FEA600000000000UL, 0x3FC8BEAFEB390000UL, 0xBD073D54AAE92CD1UL,
            0x3FEA400000000000UL, 0x3FC95A5ADCF70000UL, 0x3D07F22858A0FF6FUL,
            0x3FEA000000000000UL, 0x3FCA93ED3C8AE000UL, 0xBD28724350562169UL,
            0x3FE9E00000000000UL, 0x3FCB31D8575BD000UL, 0xBD0C358D4EACE1AAUL,
            0x3FE9C00000000000UL, 0x3FCBD087383BE000UL, 0xBD2D4BC4595412B6UL,
            0x3FE9A00000000000UL, 0x3FCC6FFBC6F01000UL, 0xBCF1EC72C5962BD2UL,
            0x3FE9600000000000UL, 0x3FCDB13DB0D49000UL, 0xBD2AFF2AF715B035UL,
            0x3FE9400000000000UL, 0x3FCE530EFFE71000UL, 0x3CC212276041F430UL,
            0x3FE9200000000000UL, 0x3FCEF5ADE4DD0000UL, 0xBCCA211565BB8E11UL,
            0x3FE9000000000000UL, 0x3FCF991C6CB3B000UL, 0x3D1BCBECCA0CDF30UL,
            0x3FE8C00000000000UL, 0x3FD07138604D5800UL, 0x3CF89CDB16ED4E91UL,
            0x3FE8A00000000000UL, 0x3FD0C42D67616000UL, 0x3D27188B163CEAE9UL,
            0x3FE8800000000000UL, 0x3FD1178E8227E800UL, 0xBD2C210E63A5F01CUL,
            0x3FE8600000000000UL, 0x3FD16B5CCBACF800UL, 0x3D2B9ACDF7A51681UL,
            0x3FE8400000000000UL, 0x3FD1BF99635A6800UL, 0x3D2CA6ED5147BDB7UL,
            0x3FE8200000000000UL, 0x3FD214456D0EB800UL, 0x3D0A87DEBA46BAEAUL,
            0x3FE7E00000000000UL, 0x3FD2BEF07CDC9000UL, 0x3D2A9CFA4A5004F4UL,
            0x3FE7C00000000000UL, 0x3FD314F1E1D36000UL, 0xBD28E27AD3213CB8UL,
            0x3FE7A00000000000UL, 0x3FD36B6776BE1000UL, 0x3D116ECDB0F177C8UL,
            0x3FE7800000000000UL, 0x3FD3C25277333000UL, 0x3D183B54B606BD5CUL,
            0x3FE7600000000000UL, 0x3FD419B423D5E800UL, 0x3D08E436EC90E09DUL,
            0x3FE7400000000000UL, 0x3FD4718DC271C800UL, 0xBD2F27CE0967D675UL,
            0x3FE7200000000000UL, 0x3FD4C9E09E173000UL, 0xBD2E20891B0AD8A4UL,
            0x3FE7000000000000UL, 0x3FD522AE0738A000UL, 0x3D2EBE708164C759UL,
            0x3FE6E00000000000UL, 0x3FD57BF753C8D000UL, 0x3D1FADEDEE5D40EFUL,
            0x3FE6C00000000000UL, 0x3FD5D5BDDF596000UL, 0xBD0A0B2A08A465DCUL,
        };

        /// <summary>Bảng 2^(k/128): tab[2k] = bit của phần đuôi, tab[2k+1] = bit của 2^(k/128) trừ (k &lt;&lt; 45).</summary>
        static readonly ulong[] ExpTab =
        {
            0x0000000000000000UL, 0x3FF0000000000000UL, 0x3C9B3B4F1A88BF6EUL, 0x3FEFF63DA9FB3335UL,
            0xBC7160139CD8DC5DUL, 0x3FEFEC9A3E778061UL, 0xBC905E7A108766D1UL, 0x3FEFE315E86E7F85UL,
            0x3C8CD2523567F613UL, 0x3FEFD9B0D3158574UL, 0xBC8BCE8023F98EFAUL, 0x3FEFD06B29DDF6DEUL,
            0x3C60F74E61E6C861UL, 0x3FEFC74518759BC8UL, 0x3C90A3E45B33D399UL, 0x3FEFBE3ECAC6F383UL,
            0x3C979AA65D837B6DUL, 0x3FEFB5586CF9890FUL, 0x3C8EB51A92FDEFFCUL, 0x3FEFAC922B7247F7UL,
            0x3C3EBE3D702F9CD1UL, 0x3FEFA3EC32D3D1A2UL, 0xBC6A033489906E0BUL, 0x3FEF9B66AFFED31BUL,
            0xBC9556522A2FBD0EUL, 0x3FEF9301D0125B51UL, 0xBC5080EF8C4EEA55UL, 0x3FEF8ABDC06C31CCUL,
            0xBC91C923B9D5F416UL, 0x3FEF829AAEA92DE0UL, 0x3C80D3E3E95C55AFUL, 0x3FEF7A98C8A58E51UL,
            0xBC801B15EAA59348UL, 0x3FEF72B83C7D517BUL, 0xBC8F1FF055DE323DUL, 0x3FEF6AF9388C8DEAUL,
            0x3C8B898C3F1353BFUL, 0x3FEF635BEB6FCB75UL, 0xBC96D99C7611EB26UL, 0x3FEF5BE084045CD4UL,
            0x3C9AECF73E3A2F60UL, 0x3FEF54873168B9AAUL, 0xBC8FE782CB86389DUL, 0x3FEF4D5022FCD91DUL,
            0x3C8A6F4144A6C38DUL, 0x3FEF463B88628CD6UL, 0x3C807A05B0E4047DUL, 0x3FEF3F49917DDC96UL,
            0x3C968EFDE3A8A894UL, 0x3FEF387A6E756238UL, 0x3C875E18F274487DUL, 0x3FEF31CE4FB2A63FUL,
            0x3C80472B981FE7F2UL, 0x3FEF2B4565E27CDDUL, 0xBC96B87B3F71085EUL, 0x3FEF24DFE1F56381UL,
            0x3C82F7E16D09AB31UL, 0x3FEF1E9DF51FDEE1UL, 0xBC3D219B1A6FBFFAUL, 0x3FEF187FD0DAD990UL,
            0x3C8B3782720C0AB4UL, 0x3FEF1285A6E4030BUL, 0x3C6E149289CECB8FUL, 0x3FEF0CAFA93E2F56UL,
            0x3C834D754DB0ABB6UL, 0x3FEF06FE0A31B715UL, 0x3C864201E2AC744CUL, 0x3FEF0170FC4CD831UL,
            0x3C8FDD395DD3F84AUL, 0x3FEEFC08B26416FFUL, 0xBC86A3803B8E5B04UL, 0x3FEEF6C55F929FF1UL,
            0xBC924AEDCC4B5068UL, 0x3FEEF1A7373AA9CBUL, 0xBC9907F81B512D8EUL, 0x3FEEECAE6D05D866UL,
            0xBC71D1E83E9436D2UL, 0x3FEEE7DB34E59FF7UL, 0xBC991919B3CE1B15UL, 0x3FEEE32DC313A8E5UL,
            0x3C859F48A72A4C6DUL, 0x3FEEDEA64C123422UL, 0xBC9312607A28698AUL, 0x3FEEDA4504AC801CUL,
            0xBC58A78F4817895BUL, 0x3FEED60A21F72E2AUL, 0xBC7C2C9B67499A1BUL, 0x3FEED1F5D950A897UL,
            0x3C4363ED60C2AC11UL, 0x3FEECE086061892DUL, 0x3C9666093B0664EFUL, 0x3FEECA41ED1D0057UL,
            0x3C6ECCE1DAA10379UL, 0x3FEEC6A2B5C13CD0UL, 0x3C93FF8E3F0F1230UL, 0x3FEEC32AF0D7D3DEUL,
            0x3C7690CEBB7AAFB0UL, 0x3FEEBFDAD5362A27UL, 0x3C931DBDEB54E077UL, 0x3FEEBCB299FDDD0DUL,
            0xBC8F94340071A38EUL, 0x3FEEB9B2769D2CA7UL, 0xBC87DECCDC93A349UL, 0x3FEEB6DAA2CF6642UL,
            0xBC78DEC6BD0F385FUL, 0x3FEEB42B569D4F82UL, 0xBC861246EC7B5CF6UL, 0x3FEEB1A4CA5D920FUL,
            0x3C93350518FDD78EUL, 0x3FEEAF4736B527DAUL, 0x3C7B98B72F8A9B05UL, 0x3FEEAD12D497C7FDUL,
            0x3C9063E1E21C5409UL, 0x3FEEAB07DD485429UL, 0x3C34C7855019C6EAUL, 0x3FEEA9268A5946B7UL,
            0x3C9432E62B64C035UL, 0x3FEEA76F15AD2148UL, 0xBC8CE44A6199769FUL, 0x3FEEA5E1B976DC09UL,
            0xBC8C33C53BEF4DA8UL, 0x3FEEA47EB03A5585UL, 0xBC845378892BE9AEUL, 0x3FEEA34634CCC320UL,
            0xBC93CEDD78565858UL, 0x3FEEA23882552225UL, 0x3C5710AA807E1964UL, 0x3FEEA155D44CA973UL,
            0xBC93B3EFBF5E2228UL, 0x3FEEA09E667F3BCDUL, 0xBC6A12AD8734B982UL, 0x3FEEA012750BDABFUL,
            0xBC6367EFB86DA9EEUL, 0x3FEE9FB23C651A2FUL, 0xBC80DC3D54E08851UL, 0x3FEE9F7DF9519484UL,
            0xBC781F647E5A3ECFUL, 0x3FEE9F75E8EC5F74UL, 0xBC86EE4AC08B7DB0UL, 0x3FEE9F9A48A58174UL,
            0xBC8619321E55E68AUL, 0x3FEE9FEB564267C9UL, 0x3C909CCB5E09D4D3UL, 0x3FEEA0694FDE5D3FUL,
            0xBC7B32DCB94DA51DUL, 0x3FEEA11473EB0187UL, 0x3C94ECFD5467C06BUL, 0x3FEEA1ED0130C132UL,
            0x3C65EBE1ABD66C55UL, 0x3FEEA2F336CF4E62UL, 0xBC88A1C52FB3CF42UL, 0x3FEEA427543E1A12UL,
            0xBC9369B6F13B3734UL, 0x3FEEA589994CCE13UL, 0xBC805E843A19FF1EUL, 0x3FEEA71A4623C7ADUL,
            0xBC94D450D872576EUL, 0x3FEEA8D99B4492EDUL, 0x3C90AD675B0E8A00UL, 0x3FEEAAC7D98A6699UL,
            0x3C8DB72FC1F0EAB4UL, 0x3FEEACE5422AA0DBUL, 0xBC65B6609CC5E7FFUL, 0x3FEEAF3216B5448CUL,
            0x3C7BF68359F35F44UL, 0x3FEEB1AE99157736UL, 0xBC93091FA71E3D83UL, 0x3FEEB45B0B91FFC6UL,
            0xBC5DA9B88B6C1E29UL, 0x3FEEB737B0CDC5E5UL, 0xBC6C23F97C90B959UL, 0x3FEEBA44CBC8520FUL,
            0xBC92434322F4F9AAUL, 0x3FEEBD829FDE4E50UL, 0xBC85CA6CD7668E4BUL, 0x3FEEC0F170CA07BAUL,
            0x3C71AFFC2B91CE27UL, 0x3FEEC49182A3F090UL, 0x3C6DD235E10A73BBUL, 0x3FEEC86319E32323UL,
            0xBC87C50422622263UL, 0x3FEECC667B5DE565UL, 0x3C8B1C86E3E231D5UL, 0x3FEED09BEC4A2D33UL,
            0xBC91BBD1D3BCBB15UL, 0x3FEED503B23E255DUL, 0x3C90CC319CEE31D2UL, 0x3FEED99E1330B358UL,
            0x3C8469846E735AB3UL, 0x3FEEDE6B5579FDBFUL, 0xBC82DFCD978E9DB4UL, 0x3FEEE36BBFD3F37AUL,
            0x3C8C1A7792CB3387UL, 0x3FEEE89F995AD3ADUL, 0xBC907B8F4AD1D9FAUL, 0x3FEEEE07298DB666UL,
            0xBC55C3D956DCAEBAUL, 0x3FEEF3A2B84F15FBUL, 0xBC90A40E3DA6F640UL, 0x3FEEF9728DE5593AUL,
            0xBC68D6F438AD9334UL, 0x3FEEFF76F2FB5E47UL, 0xBC91EEE26B588A35UL, 0x3FEF05B030A1064AUL,
            0x3C74FFD70A5FDDCDUL, 0x3FEF0C1E904BC1D2UL, 0xBC91BDFBFA9298ACUL, 0x3FEF12C25BD71E09UL,
            0x3C736EAE30AF0CB3UL, 0x3FEF199BDD85529CUL, 0x3C8EE3325C9FFD94UL, 0x3FEF20AB5FFFD07AUL,
            0x3C84E08FD10959ACUL, 0x3FEF27F12E57D14BUL, 0x3C63CDAF384E1A67UL, 0x3FEF2F6D9406E7B5UL,
            0x3C676B2C6C921968UL, 0x3FEF3720DCEF9069UL, 0xBC808A1883CCB5D2UL, 0x3FEF3F0B555DC3FAUL,
            0xBC8FAD5D3FFFFA6FUL, 0x3FEF472D4A07897CUL, 0xBC900DAE3875A949UL, 0x3FEF4F87080D89F2UL,
            0x3C74A385A63D07A7UL, 0x3FEF5818DCFBA487UL, 0xBC82919E2040220FUL, 0x3FEF60E316C98398UL,
            0x3C8E5A50D5C192ACUL, 0x3FEF69E603DB3285UL, 0x3C843A59AC016B4BUL, 0x3FEF7321F301B460UL,
            0xBC82D52107B43E1FUL, 0x3FEF7C97337B9B5FUL, 0xBC892AB93B470DC9UL, 0x3FEF864614F5A129UL,
            0x3C74B604603A88D3UL, 0x3FEF902EE78B3FF6UL, 0x3C83C5EC519D7271UL, 0x3FEF9A51FBC74C83UL,
            0xBC8FF7128FD391F0UL, 0x3FEFA4AFA2A490DAUL, 0xBC8DAE98E223747DUL, 0x3FEFAF482D8E67F1UL,
            0x3C8EC3BC41AA2008UL, 0x3FEFBA1BEE615A27UL, 0x3C842B94C3A9EB32UL, 0x3FEFC52B376BBA97UL,
            0x3C8A64A931D185EEUL, 0x3FEFD0765B6E4540UL, 0xBC8E37BAE43BE3EDUL, 0x3FEFDBFDAD9CBE14UL,
            0x3C77893B4D91CD9DUL, 0x3FEFE7C1819E90D8UL, 0x3C5305C14160CC89UL, 0x3FEFF3C22B8F71F1UL,
        };

        // ================= FMA phần mềm =================

        /// <summary>fma(a, b, c) làm tròn một lần (round to nearest even), như lệnh vfmadd.</summary>
        internal static double Fma(double a, double b, double c)
        {
            int ea = (int)((ulong)Bits(a) >> 52) & 0x7ff, eb = (int)((ulong)Bits(b) >> 52) & 0x7ff, ec = (int)((ulong)Bits(c) >> 52) & 0x7ff;
            // Nhánh nhanh: số chuẩn, không tràn, không dưới chuẩn ở tích và phần sai số
            if (ea >= 523 && ea <= 1523 && eb >= 523 && eb <= 1523 && ea + eb - 2046 >= -900 &&
                (c == 0 || (ec >= 123 && ec <= 1923)))
            {
                // Tích chính xác uh + ul (Dekker, tách Veltkamp)
                double uh = a * b;
                const double split = 134217729.0;   // 2^27 + 1
                double ca = split * a, ahi = ca - (ca - a), alo = a - ahi;
                double cb = split * b, bhi = cb - (cb - b), blo = b - bhi;
                double ul = ((ahi * bhi - uh) + ahi * blo + alo * bhi) + alo * blo;
                if (c == 0) return uh + ul;   // RN(a*b + 0): c = ±0 không đổi kết quả khác 0
                // (th, tl) = TwoSum(c, uh); v = RO(tl + ul); kết quả = RN(th + v)  (Boldo, Melquiond 2008)
                double th = c + uh;
                double bv = th - c;
                double tl = (c - (th - bv)) + (uh - bv);
                double s = tl + ul;
                double sv = s - tl;
                double se = (tl - (s - sv)) + (ul - sv);
                if (se != 0 && (Bits(s) & 1) == 0)
                {
                    // làm tròn lẻ: chọn số kề có bit cuối lẻ, về phía phần sai số
                    long bs = Bits(s);
                    bs += ((se > 0) == (s > 0)) ? 1 : -1;
                    s = FromBits(bs);
                }
                return th + s;
            }
            return FmaExact(a, b, c);
        }

        /// <summary>fma bằng số nguyên lớn, cho mọi trường hợp còn lại.</summary>
        internal static double FmaExact(double a, double b, double c)
        {
            if (double.IsNaN(a) || double.IsNaN(b) || double.IsNaN(c)) return a * b + c;
            if (double.IsInfinity(a) || double.IsInfinity(b)) return a * b + c;
            if (double.IsInfinity(c)) return c;
            if (a == 0 || b == 0) return a * b + c;
            Decompose(a, out BigInteger ma, out int xa);
            Decompose(b, out BigInteger mb, out int xb);
            BigInteger mp = ma * mb;
            int xp = xa + xb;
            if (c == 0) return RoundBig(mp, xp);
            Decompose(c, out BigInteger mc, out int xc);
            int e0 = Math.Min(xp, xc);
            BigInteger sum = (mp << (xp - e0)) + (mc << (xc - e0));
            if (sum.IsZero) return 0.0;
            return RoundBig(sum, e0);
        }

        /// <summary>x = m * 2^e, m nguyên có dấu.</summary>
        static void Decompose(double x, out BigInteger m, out int e)
        {
            long bits = Bits(x);
            int be = (int)((bits >> 52) & 0x7ff);
            long frac = bits & 0xFFFFFFFFFFFFFL;
            if (be == 0) e = -1074;
            else { frac |= 1L << 52; e = be - 1075; }
            m = bits < 0 ? -(BigInteger)frac : (BigInteger)frac;
        }

        /// <summary>Làm tròn m * 2^e (m khác 0) về double gần nhất, hòa thì về chẵn.</summary>
        internal static double RoundBig(BigInteger m, int e)
        {
            bool neg = m.Sign < 0;
            if (neg) m = -m;
            int len = BitLength(m);
            int top = len - 1 + e;   // số mũ của bit cao nhất
            int shift = top >= -1022 ? len - 53 : -1074 - e;
            BigInteger q;
            if (shift <= 0) q = m << -shift;
            else
            {
                q = m >> shift;
                BigInteger rem = m - (q << shift);
                BigInteger half = BigInteger.One << (shift - 1);
                int cmp = rem.CompareTo(half);
                if (cmp > 0 || (cmp == 0 && !q.IsEven)) q += 1;
            }
            int qe = e + shift;   // giá trị = q * 2^qe
            long qv = (long)q;
            if (qv == 1L << 53) { qv >>= 1; qe += 1; }
            double r;
            if (qv >= 1L << 52)
            {
                int be = qe + 1075;   // số mũ thật qe + 52, cộng độ lệch 1023
                if (be >= 2047) r = double.PositiveInfinity;
                else r = FromBits(((long)be << 52) | (qv & 0xFFFFFFFFFFFFFL));
            }
            else r = FromBits(qv);   // dưới chuẩn (qe = -1074)
            return neg ? -r : r;
        }

        /// <summary>Số bit của m &gt; 0 (netstandard2.1 chưa có BigInteger.GetBitLength).</summary>
        internal static int BitLength(BigInteger m)
        {
            byte[] b = m.ToByteArray();
            int n = b.Length - 1;
            while (n > 0 && b[n] == 0) n--;
            int bits = n * 8;
            int t = b[n];
            while (t != 0) { bits++; t >>= 1; }
            return bits;
        }
    }
}
