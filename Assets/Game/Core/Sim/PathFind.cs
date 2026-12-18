// Port của src/sim/path.ts. Pt ở Core/Types.cs.
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Sim
{
    /// <summary>Lưới ô vuông n × n; block[j * n + i] = 1 là ô chặn. MapRt kế thừa lớp này.</summary>
    public class Grid
    {
        public int N;
        public byte[] Block;
    }

    public static class PathFind
    {
        public static bool Blocked(Grid g, double x, double y)
        {
            double i = Math.Floor(x), j = Math.Floor(y);
            return i < 0 || j < 0 || i >= g.N || j >= g.N || g.Block[(int)(j * g.N + i)] == 1;
        }

        /// <summary>Đường thẳng giữa hai điểm có đi được không (có tính bề rộng thân)</summary>
        public static bool ClearLine(Grid g, Pt a, Pt b, double r = 0.28)
        {
            double d = JsMath.Hypot(b.X - a.X, b.Y - a.Y); if (d < 0.01) return true;
            double nx = -(b.Y - a.Y) / d * r, ny = (b.X - a.X) / d * r, st = Math.Ceiling(d / 0.16);
            for (double i = 0; i <= st; i++)
            {
                double t = i / st, x = a.X + (b.X - a.X) * t, y = a.Y + (b.Y - a.Y) * t;
                if (Blocked(g, x + nx, y + ny) || Blocked(g, x - nx, y - ny)) return false;
            }
            return true;
        }

        public static Pt NearestFree(Grid g, Pt p)
        {
            if (!Blocked(g, p.X, p.Y)) return p;
            for (int r = 1; r < 8; r++)
            {
                Pt best = null; double bd = 1e9;
                for (int j = -r; j <= r; j++) for (int i = -r; i <= r; i++)
                {
                    if (Math.Max(Math.Abs(i), Math.Abs(j)) != r) continue;
                    double x = Math.Floor(p.X) + i + 0.5, y = Math.Floor(p.Y) + j + 0.5;
                    if (Blocked(g, x, y)) continue;
                    double d = JsMath.Hypot(x - p.X, y - p.Y); if (d < bd) { bd = d; best = new Pt(x, y); }
                }
                if (best != null) return best;
            }
            return null;
        }

        /// <summary>A* 8 hướng, không cắt góc, sau đó kéo thẳng đường đi</summary>
        public static List<Pt> FindPath(Grid g, Pt from, Pt to)
        {
            Pt goal = NearestFree(g, to), start = NearestFree(g, from);
            if (goal == null || start == null) return new List<Pt>();
            if (ReferenceEquals(start, from) && ClearLine(g, from, goal)) return new List<Pt> { goal };
            int n = g.N, N = n * n, s = (int)(Math.Floor(start.Y) * n + Math.Floor(start.X)), e = (int)(Math.Floor(goal.Y) * n + Math.Floor(goal.X));
            // Float32Array như bản web: chi phí lưu ở độ chính xác float
            var cost = new float[N]; for (int q = 0; q < N; q++) cost[q] = float.PositiveInfinity;
            var prev = new int[N]; for (int q = 0; q < N; q++) prev[q] = -1;
            var closed = new byte[N];
            int ex = e % n, ey = e / n;
            double h(int k) { int dx = Math.Abs((k % n) - ex), dy = Math.Abs((k / n) - ey); return Math.Max(dx, dy) + 0.414 * Math.Min(dx, dy); }
            var heap = new List<int>(); var pri = new List<double>();
            void push(int k, double p)
            {
                int i = heap.Count; heap.Add(k); pri.Add(p);
                while (i > 0) { int q = (i - 1) >> 1; if (pri[q] <= p) break; heap[i] = heap[q]; pri[i] = pri[q]; i = q; }
                heap[i] = k; pri[i] = p;
            }
            int pop()
            {
                int top = heap[0], k = heap[heap.Count - 1]; double p = pri[pri.Count - 1];
                heap.RemoveAt(heap.Count - 1); pri.RemoveAt(pri.Count - 1);
                int m = heap.Count;
                if (m > 0)
                {
                    int i = 0;
                    for (; ; ) { int c = 2 * i + 1; if (c >= m) break; if (c + 1 < m && pri[c + 1] < pri[c]) c++; if (pri[c] >= p) break; heap[i] = heap[c]; pri[i] = pri[c]; i = c; }
                    heap[i] = k; pri[i] = p;
                }
                return top;
            }
            cost[s] = 0; push(s, h(s));
            while (heap.Count > 0)
            {
                int k = pop(); if (closed[k] != 0) continue; closed[k] = 1; if (k == e) break;
                int x = k % n, y = k / n;
                for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++)
                {
                    if (dx == 0 && dy == 0) continue;
                    int a = x + dx, b = y + dy; if (a < 0 || b < 0 || a >= n || b >= n) continue;
                    int j = b * n + a; if (g.Block[j] != 0 || closed[j] != 0) continue;
                    if (dx != 0 && dy != 0 && (g.Block[y * n + a] != 0 || g.Block[b * n + x] != 0)) continue;
                    double c = cost[k] + (dx != 0 && dy != 0 ? 1.414 : 1);
                    if (c < cost[j]) { cost[j] = (float)c; prev[j] = k; push(j, c + h(j)); }
                }
            }
            if (closed[e] == 0) return new List<Pt>();
            var raw = new List<Pt> { goal }; int kk = prev[e];
            while (kk != -1 && kk != s) { raw.Add(new Pt((kk % n) + 0.5, (kk / n) + 0.5)); kk = prev[kk]; }
            raw.Reverse();
            var outp = new List<Pt>(); Pt cur = new Pt(from.X, from.Y); int ii = 0;
            while (ii < raw.Count)
            {
                int j = Math.Min(raw.Count - 1, ii + 14);
                while (j > ii && !ClearLine(g, cur, raw[j])) j--;
                outp.Add(raw[j]); cur = raw[j]; ii = j + 1;
            }
            return outp;
        }
    }
}
