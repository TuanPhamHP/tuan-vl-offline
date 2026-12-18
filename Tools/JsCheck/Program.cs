using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using LacKiem.Core;

namespace LacKiem.Tools.JsCheck
{
    /// <summary>
    /// Đối chiếu Js, JsMath, JsMap với kết quả Node 24 do gen.mjs sinh ra.
    /// Chạy: node Tools/JsCheck/gen.mjs &lt;dir&gt; [hệ số]; dotnet run -c Release --project Tools/JsCheck -- &lt;dir&gt;
    /// </summary>
    static class Program
    {
        static string dir;
        static readonly List<(string name, long n, long bad, double ms)> report = new List<(string, long, long, double)>();
        const int ShowMax = 8;

        static int Main(string[] args)
        {
            dir = args.Length > 0 ? args[0] : "data";
            CheckBin("sin", 1, a => JsMath.Sin(a[0]));
            CheckBin("cos", 1, a => JsMath.Cos(a[0]));
            CheckBin("atan2", 2, a => JsMath.Atan2(a[0], a[1]));
            CheckBin("exp", 1, a => JsMath.Exp(a[0]));
            CheckBin("pow", 2, a => JsMath.Pow(a[0], a[1]));
            CheckBin("hypot2", 2, a => JsMath.Hypot(a[0], a[1]));
            CheckHypotN();
            CheckBin("round", 1, a => Js.Round(a[0]));
            CheckBin("toint32", 1, a => Js.ToInt32(a[0]));
            CheckBin("touint32", 1, a => Js.ToUint32(a[0]));
            CheckBin("imul", 2, a => Js.Imul((int)a[0], (int)a[1]));
            CheckNum();
            CheckFixed();
            CheckParse();
            CheckSort();
            CheckJsMap();
            CheckFma();

            Console.WriteLine();
            Console.WriteLine($"{"hàm",-22}{"số ca",12}{"lệch",8}{"ms",10}");
            long totalBad = 0;
            foreach (var (name, n, bad, ms) in report)
            {
                Console.WriteLine($"{name,-22}{n,12}{bad,8}{ms,10:F0}");
                totalBad += bad;
            }
            Console.WriteLine(totalBad == 0 ? "KHỚP HẾT" : $"CÓ LỆCH: {totalBad}");
            return totalBad == 0 ? 0 : 1;
        }

        static string Hex(double x) => BitConverter.DoubleToInt64Bits(x).ToString("x16");

        static bool Same(double a, double b) =>
            (double.IsNaN(a) && double.IsNaN(b)) || BitConverter.DoubleToInt64Bits(a) == BitConverter.DoubleToInt64Bits(b);

        static double[] ReadDoubles(string name)
        {
            var bytes = File.ReadAllBytes(Path.Combine(dir, name));
            var d = new double[bytes.Length / 8];
            Buffer.BlockCopy(bytes, 0, d, 0, bytes.Length);
            return d;
        }

        static void CheckBin(string name, int arity, Func<double[], double> f)
        {
            var d = ReadDoubles(name + ".bin");
            int w = arity + 1;
            long n = d.Length / w, bad = 0;
            var a = new double[arity];
            var sw = Stopwatch.StartNew();
            for (long i = 0; i < n; i++)
            {
                for (int j = 0; j < arity; j++) a[j] = d[i * w + j];
                double want = d[i * w + arity];
                double got = f(a);
                if (!Same(got, want))
                {
                    if (bad < ShowMax)
                        Console.WriteLine($"  {name}({string.Join(", ", a.Select(v => Hex(v) + " " + v.ToString("R", CultureInfo.InvariantCulture)))}) = {Hex(got)} {got:R}, Node {Hex(want)} {want:R}");
                    bad++;
                }
            }
            report.Add((name, n, bad, sw.Elapsed.TotalMilliseconds));
        }

        static void CheckHypotN()
        {
            var d = ReadDoubles("hypotn.bin");
            long n = d.Length / 8, bad = 0;
            var sw = Stopwatch.StartNew();
            for (long i = 0; i < n; i++)
            {
                int c = (int)d[i * 8];
                var a = new double[c];
                for (int j = 0; j < c; j++) a[j] = d[i * 8 + 1 + j];
                double want = d[i * 8 + 7], got = JsMath.Hypot(a);
                if (!Same(got, want))
                {
                    if (bad < ShowMax) Console.WriteLine($"  hypot({string.Join(", ", a.Select(Hex))}) = {Hex(got)}, Node {Hex(want)}");
                    bad++;
                }
            }
            report.Add(("hypot(...xs)", n, bad, sw.Elapsed.TotalMilliseconds));
        }

        static double FromHex(string h) => BitConverter.Int64BitsToDouble(unchecked((long)ulong.Parse(h, NumberStyles.HexNumber)));

        static void CheckNum()
        {
            long n = 0, bad = 0;
            var sw = Stopwatch.StartNew();
            foreach (var line in File.ReadLines(Path.Combine(dir, "num.txt")))
            {
                if (line.Length == 0) continue;
                var p = line.Split('\t');
                double x = FromHex(p[0]);
                string got = Js.Num(x);
                n++;
                if (got != p[1])
                {
                    if (bad < ShowMax) Console.WriteLine($"  Num({p[0]}) = {got}, Node {p[1]}");
                    bad++;
                }
            }
            report.Add(("Num", n, bad, sw.Elapsed.TotalMilliseconds));
        }

        static void CheckFixed()
        {
            long n = 0, bad = 0;
            var sw = Stopwatch.StartNew();
            foreach (var line in File.ReadLines(Path.Combine(dir, "fixed.txt")))
            {
                if (line.Length == 0) continue;
                var p = line.Split('\t');
                double x = FromHex(p[0]);
                int dd = int.Parse(p[1], CultureInfo.InvariantCulture);
                string got = Js.Fixed(x, dd);
                n++;
                if (got != p[2])
                {
                    if (bad < ShowMax) Console.WriteLine($"  Fixed({p[0]} {x:R}, {dd}) = {got}, Node {p[2]}");
                    bad++;
                }
            }
            report.Add(("Fixed (d 0..100)", n, bad, sw.Elapsed.TotalMilliseconds));
        }

        static void CheckParse()
        {
            long n = 0, badF = 0, badI = 0;
            var sw = Stopwatch.StartNew();
            foreach (var line in File.ReadLines(Path.Combine(dir, "parse.txt")))
            {
                if (line.Length == 0) continue;
                using var doc = JsonDocument.Parse(line);
                var r = doc.RootElement;
                string s = r[0].GetString();
                double wf = FromHex(r[1].GetString()), wi = FromHex(r[2].GetString());
                double gf = Js.ParseFloat(s), gi = Js.ParseInt(s);
                n++;
                if (!Same(gf, wf)) { if (badF < ShowMax) Console.WriteLine($"  ParseFloat({JsonSerializer.Serialize(s)}) = {gf:R}, Node {wf:R}"); badF++; }
                if (!Same(gi, wi)) { if (badI < ShowMax) Console.WriteLine($"  ParseInt({JsonSerializer.Serialize(s)}) = {gi:R}, Node {wi:R}"); badI++; }
            }
            report.Add(("ParseFloat", n, badF, sw.Elapsed.TotalMilliseconds));
            report.Add(("ParseInt", n, badI, 0));
        }

        /// <summary>Comparator như (a, b) => a.k - b.k; (a, b) => b.k - a.k || a.v - b.v; (a, b) => a.v - b.v.</summary>
        static void CheckSort()
        {
            long n = 0, bad = 0, nNaN = 0, badNaN = 0;
            var sw = Stopwatch.StartNew();
            foreach (var line in File.ReadLines(Path.Combine(dir, "sort.txt")))
            {
                if (line.Length == 0) continue;
                using var doc = JsonDocument.Parse(line);
                var r = doc.RootElement;
                int mode = r[0].GetInt32();
                var items = new List<(int i, double k, double v)>();
                int idx = 0;
                bool hasNaN = false;
                foreach (var e in r[1].EnumerateArray())
                {
                    double v = e[1].ValueKind == JsonValueKind.String ? double.NaN : e[1].GetDouble();
                    if (double.IsNaN(v)) hasNaN = true;
                    items.Add((idx++, e[0].GetDouble(), v));
                }
                var want = r[2].EnumerateArray().Select(e => e.GetInt32()).ToList();
                Func<(int i, double k, double v), (int i, double k, double v), double> cmp;
                if (mode == 0) cmp = (a, b) => a.k - b.k;
                else if (mode == 1) cmp = (a, b) => { double t = b.k - a.k; return t != 0 && !double.IsNaN(t) ? t : a.v - b.v; };
                else cmp = (a, b) => a.v - b.v;
                Js.Sort(items, cmp);
                bool ok = items.Select(t => t.i).SequenceEqual(want);
                // comparator gặp NaN là không nhất quán: thứ tự phụ thuộc thuật toán sort, đếm riêng
                bool inconsistent = hasNaN && mode != 0;
                if (inconsistent) { nNaN++; if (!ok) badNaN++; continue; }
                n++;
                if (!ok)
                {
                    if (bad < ShowMax) Console.WriteLine($"  Sort mode {mode}: {line.Substring(0, Math.Min(200, line.Length))}");
                    bad++;
                }
            }
            report.Add(("Sort (nhất quán)", n, bad, sw.Elapsed.TotalMilliseconds));
            Console.WriteLine($"  Sort với comparator không nhất quán (có NaN): {badNaN}/{nNaN} ca khác V8, không tính là lỗi");
        }

        static void CheckJsMap()
        {
            long n = 0, bad = 0;
            var sw = Stopwatch.StartNew();
            foreach (var line in File.ReadLines(Path.Combine(dir, "jsmap.txt")))
            {
                if (line.Length == 0) continue;
                using var doc = JsonDocument.Parse(line);
                var r = doc.RootElement;
                var m = new JsMap<int>();
                foreach (var op in r[0].EnumerateArray())
                {
                    string k = op[1].GetString();
                    if (op[0].GetString() == "d") m.Delete(k);
                    else m[k] = op[2].GetInt32();
                }
                var wantK = r[1].EnumerateArray().Select(e => e.GetString()).ToList();
                var wantV = r[2].EnumerateArray().Select(e => e.GetInt32()).ToList();
                n++;
                if (!m.Keys().SequenceEqual(wantK) || !m.Values().SequenceEqual(wantV) || m.Count != wantK.Count)
                {
                    if (bad < ShowMax) Console.WriteLine($"  JsMap: {string.Join(",", m.Keys())} | Node {string.Join(",", wantK)}");
                    bad++;
                }
            }
            report.Add(("JsMap keys/values", n, bad, sw.Elapsed.TotalMilliseconds));
        }

        /// <summary>FMA phần mềm (JsMath.Fma, FmaExact) so với lệnh FMA phần cứng của .NET 10.</summary>
        static void CheckFma()
        {
            var t = typeof(JsMath);
            var fma = (Func<double, double, double, double>)Delegate.CreateDelegate(typeof(Func<double, double, double, double>),
                t.GetMethod("Fma", BindingFlags.NonPublic | BindingFlags.Static));
            var fmaExact = (Func<double, double, double, double>)Delegate.CreateDelegate(typeof(Func<double, double, double, double>),
                t.GetMethod("FmaExact", BindingFlags.NonPublic | BindingFlags.Static));
            var rng = new Random(12345);
            double Bits() => BitConverter.Int64BitsToDouble(rng.NextInt64());
            double Uni(double a, double b) => a + (b - a) * rng.NextDouble();
            double LogUni(double lo, double hi) => Math.Exp(Uni(Math.Log(lo), Math.Log(hi))) * (rng.Next(2) == 0 ? -1 : 1);
            // mantissa ít bit: dễ ra ca hòa đúng nửa
            double Short() => (rng.Next(1, 1 << 20) * Math.Pow(2, rng.Next(-30, 30))) * (rng.Next(2) == 0 ? -1 : 1);
            long n = 0, bad = 0, nExact = 0, badExact = 0;
            var sw = Stopwatch.StartNew();
            for (int i = 0; i < 6_000_000; i++)
            {
                double a, b, c;
                switch (i % 6)
                {
                    case 0: a = Bits(); b = Bits(); c = Bits(); break;
                    case 1: a = Uni(-10, 10); b = Uni(-10, 10); c = Uni(-10, 10); break;
                    case 2: a = LogUni(1e-200, 1e200); b = LogUni(1e-200, 1e200); c = -(a * b) * (1 + Uni(-1e-15, 1e-15)); break;
                    case 3: a = Short(); b = Short(); c = Short() * Math.Pow(2, rng.Next(-80, 80)); break;
                    case 4: a = LogUni(1e-300, 1e300); b = LogUni(1e-300, 1e300); c = LogUni(1e-320, 1e300); break;
                    default: a = Uni(1, 2); b = Uni(1, 2); c = -(a * b); c = BitConverter.Int64BitsToDouble(BitConverter.DoubleToInt64Bits(c) + rng.Next(-2, 3)); break;
                }
                double want = Math.FusedMultiplyAdd(a, b, c);
                double got = fma(a, b, c);
                n++;
                if (!Same(got, want))
                {
                    if (bad < ShowMax) Console.WriteLine($"  Fma({Hex(a)}, {Hex(b)}, {Hex(c)}) = {Hex(got)}, phần cứng {Hex(want)}");
                    bad++;
                }
                if (i % 3 == 0)
                {
                    nExact++;
                    double ge = fmaExact(a, b, c);
                    if (!Same(ge, want))
                    {
                        if (badExact < ShowMax) Console.WriteLine($"  FmaExact({Hex(a)}, {Hex(b)}, {Hex(c)}) = {Hex(ge)}, phần cứng {Hex(want)}");
                        badExact++;
                    }
                }
            }
            report.Add(("Fma (so phần cứng)", n, bad, sw.Elapsed.TotalMilliseconds));
            report.Add(("FmaExact (so phần cứng)", nExact, badExact, 0));
        }
    }
}
