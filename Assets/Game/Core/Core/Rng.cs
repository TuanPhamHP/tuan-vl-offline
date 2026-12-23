// Port của src/core/rng.ts. Phép bit đi bằng int/uint trong unchecked, Math.imul qua Js.Imul, đúng từng bit như bản web.
using System;
using System.Collections.Generic;

namespace LacKiem.Core
{
    /// <summary>RNG có seed (mulberry32): cùng seed thì cùng map, cùng kết quả giả lập.</summary>
    public sealed class Rng
    {
        uint s;

        public Rng(double seed) { s = Js.ToUint32(seed); }

        /// <summary>Trạng thái hiện tại; new Rng(State) đi tiếp đúng chuỗi này (để lưu RNG vào save)</summary>
        public double State => s;

        public double Next()
        {
            unchecked
            {
                s = s + 0x6d2b79f5u;
                int t = (int)s;
                t = Js.Imul(t ^ (int)((uint)t >> 15), t | 1);
                t ^= t + Js.Imul(t ^ (int)((uint)t >> 7), t | 61);
                return (uint)(t ^ (int)((uint)t >> 14)) / 4294967296.0;
            }
        }

        public double Range(double a, double b) => a + (b - a) * Next();

        public double Int(double a, double b) => Math.Floor(Range(a, b + 1));

        public bool Chance(double p) => Next() < p;

        /// <summary>Mảng rỗng thì trả default, như a[0] là undefined ở JS.</summary>
        public T Pick<T>(IReadOnlyList<T> a)
        {
            double i = Math.Floor(Next() * a.Count);
            return i < a.Count ? a[(int)i] : default;
        }

        /// <summary>Value noise 2D mượt, trả về 0..1</summary>
        public static Func<double, double, double> MakeNoise(double seed)
        {
            int sd = Js.ToInt32(seed);
            double h(double x, double y)
            {
                unchecked
                {
                    // Tổng ba số int32 là số thực (chưa quấn), như ở JS; phép bit sau đó mới quấn về 32 bit
                    double n0 = (double)Js.Imul(Js.ToInt32(x), 374761393) + Js.Imul(Js.ToInt32(y), 668265263) + Js.Imul(sd, 1274126177);
                    int n = Js.Imul(Js.ToInt32(n0) ^ (int)(Js.ToUint32(n0) >> 13), 1274126177);
                    return (uint)(n ^ (int)((uint)n >> 16)) / 4294967296.0;
                }
            }
            double one(double x, double y)
            {
                double xi = Math.Floor(x), yi = Math.Floor(y);
                double fx = x - xi, fy = y - yi;
                fx = fx * fx * (3 - 2 * fx); fy = fy * fy * (3 - 2 * fy);
                double a = h(xi, yi), b = h(xi + 1, yi), c = h(xi, yi + 1), d = h(xi + 1, yi + 1);
                return a + (b - a) * fx + (c - a) * fy + (a - b - c + d) * fx * fy;
            }
            return (x, y) => one(x, y) * 0.62 + one(x * 2.1 + 17, y * 2.1 + 5) * 0.26 + one(x * 4.3 + 31, y * 4.3 + 11) * 0.12;
        }
    }
}
