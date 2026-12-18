// Port của src/sim/mapgen.ts.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public class Prop { public double X, Y; public string Kind; public double V, S; }
    public class Camp { public double X, Y; public string Mob; public double Lvl, R; }
    /// <summary>Map đã sinh. Kế thừa Grid (n, block) để đưa thẳng vào PathFind như bản web.</summary>
    public class MapRt : Grid
    {
        public MapDef Def;
        public List<Prop> Props;
        public List<Camp> Camps;
        public byte[] Water;
        public Pt Entry;
        public Pt Boss;
        /// <summary>khoảng cách tới đường mòn, dùng để tô nền (Float32Array của bản web)</summary>
        public float[] Road;
    }

    public static class MapGen
    {
        static readonly JsMap<(string, double)[]> THEME_PROPS = new JsMap<(string, double)[]>
        {
            ["bamboo"] = new[] { ("bamboo", 8.0), ("rock", 1.4), ("bush", 1.4) },
            ["ridge"] = new[] { ("pine", 5.0), ("rock", 3.0), ("deadtree", 1.4), ("bush", 1.0) },
            ["grave"] = new[] { ("deadtree", 3.0), ("grave", 4.0), ("rock", 1.2), ("lanternpost", 0.5) },
            ["snow"] = new[] { ("snowpine", 6.0), ("icerock", 3.0) },
            ["blood"] = new[] { ("maple", 6.0), ("rock", 1.6), ("banner", 0.7) },
        };

        /// <summary>
        /// Mật độ vật chặn đường của map ngoài: tỉ lệ ô có cây, đá ở vùng rậm và vùng thưa (theo nhiễu), và ngưỡng nhiễu thành ô nước.
        /// Chủ dự án 18/12/2026: cây và suối nhiều quá, chạy cứ bị mắc; hạ từ 0,42 / 0,1 / 0,67 xuống còn khoảng một phần ba.
        /// </summary>
        const double DENSE = 0.15, SPARSE = 0.035, WATER_AT = 0.76;

        public static MapRt GenMap(MapDef def) => def.Town == true ? GenTown(def) : GenWild(def);

        static MapRt GenWild(MapDef def)
        {
            int n = (int)def.Size; var rng = new Rng(def.Seed * 7919); var noise = Rng.MakeNoise(def.Seed);
            var block = new byte[n * n]; var water = new byte[n * n]; var road = new float[n * n]; for (int q = 0; q < road.Length; q++) road[q] = 99;
            var entry = new Pt(6.5, n / 2.0);
            // Bãi quái: rải cách nhau, xếp theo khoảng cách từ cửa vào để cấp tăng dần
            int total = def.Camps.Count + 1;
            var pts = new List<Pt>();
            for (double minD = 13; pts.Count < total && minD > 5; minD -= 0.5)
            {
                pts = new List<Pt>();
                for (int i = 0; i < 1500 && pts.Count < total; i++)
                {
                    double px = rng.Range(8, n - 7), py = rng.Range(7, n - 7); var p = new Pt(px, py);
                    if (JsMath.Hypot(p.X - entry.X, p.Y - entry.Y) < 8) continue;
                    if (pts.TrueForAll(q => JsMath.Hypot(p.X - q.X, p.Y - q.Y) > minD)) pts.Add(p);
                }
            }
            Js.Sort(pts, (a, b) => JsMath.Hypot(a.X - entry.X, (a.Y - entry.Y) * 0.55) - JsMath.Hypot(b.X - entry.X, (b.Y - entry.Y) * 0.55));
            Pt bossPt = pts.Count > 0 ? pts[pts.Count - 1] : null;
            var camps = new List<Camp>();
            for (int i = 0; i < def.Camps.Count; i++)
            {
                var c = def.Camps[i]; var p = i < pts.Count ? pts[i] : null;
                camps.Add(new Camp { X = p?.X ?? double.NaN, Y = p?.Y ?? double.NaN, Mob = c.Mob, Lvl = c.Lvl, R = 3.4 });
            }

            // Đường mòn: nối mỗi điểm với điểm gần nhất đã nối
            var linked = new List<Pt> { entry };
            void stamp(double x, double y)
            {
                for (double j = Math.Floor(y - 4); j <= y + 4; j++) for (double i = Math.Floor(x - 4); i <= x + 4; i++)
                {
                    if (i < 0 || j < 0 || i >= n || j >= n) continue;
                    double d = JsMath.Hypot(i + 0.5 - x, j + 0.5 - y); int k = (int)(j * n + i);
                    if (d < road[k]) road[k] = (float)d;
                }
            }
            foreach (var p in pts)
            {
                Pt best = linked[0]; double bd = 1e9;
                foreach (var q in linked) { double d = JsMath.Hypot(p.X - q.X, p.Y - q.Y); if (d < bd) { bd = d; best = q; } }
                double steps = Math.Ceiling(bd * 3), nx = -(p.Y - best.Y) / bd, ny = (p.X - best.X) / bd, amp = rng.Range(-2.2, 2.2);
                for (double i = 0; i <= steps; i++)
                {
                    double t = i / steps, w = JsMath.Sin(t * Math.PI) * amp + JsMath.Sin(t * Math.PI * 3) * 0.5 * JsMath.Sin(t * Math.PI);
                    double x = best.X + (p.X - best.X) * t + nx * w, y = best.Y + (p.Y - best.Y) * t + ny * w;
                    stamp(Math.Min(n - 4, Math.Max(4, x)), Math.Min(n - 4, Math.Max(4, y)));
                }
                linked.Add(p);
            }
            double campD(double x, double y)
            {
                double m = JsMath.Hypot(entry.X - x, entry.Y - y) + 0.5;
                // Math.min(...pts.map(...), d): NaN ở đâu cũng ra NaN
                foreach (var p in pts) { double d = JsMath.Hypot(p.X - x, p.Y - y); if (double.IsNaN(d) || d < m) m = d; if (double.IsNaN(m)) break; }
                return m;
            }

            var props = new List<Prop>();
            var list = THEME_PROPS[def.Theme]; double sum = 0; foreach (var it in list) sum += it.Item2;
            string pickProp() { double r = rng.Next() * sum; foreach (var (k, w) in list) { r -= w; if (r <= 0) return k; } return list[0].Item1; }
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
            {
                int k = y * n + x, edge = Math.Min(Math.Min(x, y), Math.Min(n - 1 - x, n - 1 - y));
                if (edge < 2)
                {
                    block[k] = 1;
                    if (rng.Chance(edge == 1 ? 0.75 : 0.5))
                    {
                        double px = x + rng.Range(0.2, 0.8), py = y + rng.Range(0.2, 0.8); string kind = list[0].Item1; double v = rng.Int(0, 3), s = rng.Range(0.95, 1.3);
                        props.Add(new Prop { X = px, Y = py, Kind = kind, V = v, S = s });
                    }
                    continue;
                }
                double cd = campD(x + 0.5, y + 0.5), rd = road[k], f = noise(x * 0.13, y * 0.13), wv = noise(x * 0.1 + 90, y * 0.1 + 40);
                if (wv > WATER_AT && cd > 4.6 && rd > 1.9 && edge > 3) { water[k] = 1; block[k] = 1; continue; }
                if (cd < 4 || rd < 1.5) continue;
                double dens = f > 0.5 ? DENSE : SPARSE;
                if (rng.Chance(dens))
                {
                    block[k] = 1;
                    double px = x + rng.Range(0.3, 0.7), py = y + rng.Range(0.3, 0.7); string kind = pickProp(); double v = rng.Int(0, 3), s = rng.Range(0.82, 1.2);
                    props.Add(new Prop { X = px, Y = py, Kind = kind, V = v, S = s });
                }
            }
            // Ô nào không đi tới được từ cửa vào thì coi như chặn, tránh bot kẹt
            var seen = Flood(block, n, (int)Math.Floor(entry.X), (int)Math.Floor(entry.Y));
            for (int i = 0; i < n * n; i++) if (seen[i] == 0) block[i] = 1;
            return new MapRt { Def = def, N = n, Block = block, Props = props, Camps = camps, Water = water, Entry = entry, Boss = def.Boss != null ? bossPt : null, Road = road };
        }

        /// <summary>
        /// Lạc Hà Trấn đọc từ dữ liệu ở `src/data/town.ts` (thanh-tri.md mục 6): tường vành đai, vùng chiếm của công trình
        /// (trừ lối đi xuyên), vật trang trí có ô chặn, trụ cầu cạn, ô của NPC. Không có nước, không có cây ngẫu nhiên.
        /// </summary>
        static MapRt GenTown(MapDef def)
        {
            int n = (int)def.Size; var block = new byte[n * n]; var water = new byte[n * n]; var road = new float[n * n]; for (int q = 0; q < road.Length; q++) road[q] = 99;
            void fill(double[] r, byte v)
            {
                double x0 = r[0], y0 = r[1], x1 = r[2], y1 = r[3];
                for (double y = Math.Max(0, y0); y < Math.Min(n, y1); y++) for (double x = Math.Max(0, x0); x < Math.Min(n, x1); x++) block[(int)(y * n + x)] = v;
            }
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++) if (Town.IsWall(x, y, n)) block[y * n + x] = 1;
            foreach (var b in Town.BLDS) { fill(b.R, 1); if (b.Open != null) foreach (var o in b.Open) fill(o, 0); }
            foreach (var p in Town.TPROPS) if (p.B > 0) fill(new[] { Math.Floor(p.X - p.B + 0.01), Math.Floor(p.Y - p.B + 0.01), Math.Ceiling(p.X + p.B - 0.01), Math.Ceiling(p.Y + p.B - 0.01) }, 1);
            foreach (var x in Town.RAIL.Pillars) block[(int)(Math.Floor(Town.RAIL.Y) * n + x)] = 1;
            foreach (var c in World.NPCS) block[(int)(Math.Floor(c.Y) * n + Math.Floor(c.X))] = 1;
            // Khoảng cách tới mặt đường nhựa, để tô nền như đường mòn ở map ngoài
            foreach (var r in Town.ROADS) for (double y = r[1]; y < r[3]; y++) for (double x = r[0]; x < r[2]; x++) road[(int)(y * n + x)] = 0;
            var entry = new Pt(Town.TOWN_ENTRY.X, Town.TOWN_ENTRY.Y); var seen = Flood(block, n, (int)Math.Floor(entry.X), (int)Math.Floor(entry.Y));
            for (int i = 0; i < n * n; i++) if (seen[i] == 0) block[i] = 1;
            return new MapRt { Def = def, N = n, Block = block, Props = new List<Prop>(), Camps = new List<Camp>(), Water = water, Entry = entry, Road = road };
        }

        static readonly int[][] DIRS = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 } };

        static byte[] Flood(byte[] block, int n, int sx, int sy)
        {
            var seen = new byte[n * n]; var q = new List<int> { sy * n + sx }; seen[q[0]] = 1;
            while (q.Count > 0)
            {
                int k = q[q.Count - 1]; q.RemoveAt(q.Count - 1); int x = k % n, y = k / n;
                foreach (var dd in DIRS)
                {
                    int a = x + dd[0], b = y + dd[1]; if (a < 0 || b < 0 || a >= n || b >= n) continue;
                    int j = b * n + a; if (seen[j] == 0 && block[j] == 0) { seen[j] = 1; q.Add(j); }
                }
            }
            return seen;
        }
    }
}
