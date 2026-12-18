using System.Collections.Generic;
using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Bụi trúc low-poly dựng bằng code cho Thanh Trúc Lâm: vài thân ống sáu cạnh chia đốt (mắt trúc sẫm, thân xanh ngả vàng),
    /// chùm lá thưa ở nửa trên. Màu nằm ở màu đỉnh (vật liệu LacKiemNature bật _VColor), không texture. Gốc ở chân, trục Y lên,
    /// cao khoảng 3,2 đơn vị (NatureView phóng theo bảng). Cùng seed thì cùng hình.
    /// </summary>
    public static class BambooMesh
    {
        static readonly Color CULM_LO = Iso.Hex("#6f9a3c"), CULM_HI = Iso.Hex("#b8bf5a"), NODE = Iso.Hex("#4c6a26");
        static readonly Color LEAF_A = Iso.Hex("#3f7a34"), LEAF_B = Iso.Hex("#79a845");

        public static Mesh Make(int seed)
        {
            var rnd = new System.Random(seed * 7349 + 11);
            float F(float a, float b) => a + (float)rnd.NextDouble() * (b - a);
            var vs = new List<Vector3>(); var ns = new List<Vector3>(); var cs = new List<Color>(); var ts = new List<int>();
            int culms = 4 + rnd.Next(3);
            const int SIDES = 6;
            for (int c = 0; c < culms; c++)
            {
                // gốc rải quanh tâm, thân nghiêng ra ngoài một chút
                float ang = c * Mathf.PI * 2 / culms + F(-0.4f, 0.4f), rad = F(0.05f, 0.22f);
                var root = new Vector3(Mathf.Cos(ang) * rad, 0, Mathf.Sin(ang) * rad);
                float h = F(2.5f, 3.4f), r = F(0.035f, 0.05f), lean = F(0.06f, 0.16f);
                var lean3 = new Vector3(Mathf.Cos(ang) * lean, 1, Mathf.Sin(ang) * lean).normalized;
                int segs = 7 + rnd.Next(3);
                var tint = Color.Lerp(CULM_LO, CULM_HI, F(0, 1));
                int b0 = vs.Count;
                for (int s = 0; s <= segs; s++)
                {
                    float t = (float)s / segs, rr = r * (1 - 0.35f * t);
                    var ctr = root + lean3 * (h * t);
                    // mắt trúc: vòng sẫm ở ranh giới đốt (trừ gốc và ngọn)
                    var col = (s > 0 && s < segs) ? Color.Lerp(tint, NODE, 0.55f) : tint;
                    for (int k = 0; k < SIDES; k++)
                    {
                        float a = k * Mathf.PI * 2 / SIDES;
                        var n = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
                        vs.Add(ctr + n * rr); ns.Add(n); cs.Add(col);
                    }
                    // giữa đốt sáng hơn: thêm một vòng phụ cùng màu thân
                    if (s < segs)
                    {
                        var mid = root + lean3 * (h * (t + 0.5f / segs));
                        for (int k = 0; k < SIDES; k++)
                        {
                            float a = k * Mathf.PI * 2 / SIDES;
                            var n = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
                            vs.Add(mid + n * rr); ns.Add(n); cs.Add(tint);
                        }
                    }
                }
                int rings = segs * 2 + 1;
                for (int q = 0; q < rings - 1; q++)
                    for (int k = 0; k < SIDES; k++)
                    {
                        int a0 = b0 + q * SIDES + k, a1 = b0 + q * SIDES + (k + 1) % SIDES, c0 = a0 + SIDES, c1 = a1 + SIDES;
                        ts.Add(a0); ts.Add(c0); ts.Add(a1); ts.Add(a1); ts.Add(c0); ts.Add(c1);
                    }
                // chùm lá thưa ở nửa trên: phiến lá hình thoi rủ ra ngoài
                int leaves = 9 + rnd.Next(6);
                for (int l = 0; l < leaves; l++)
                {
                    float t = F(0.45f, 1f);
                    var at = root + lean3 * (h * t);
                    float la = F(0, Mathf.PI * 2), len = F(0.28f, 0.45f), wid = F(0.05f, 0.08f), droop = F(0.1f, 0.5f);
                    var dir = new Vector3(Mathf.Cos(la), -droop, Mathf.Sin(la)).normalized;
                    var side = Vector3.Cross(dir, Vector3.up).normalized * wid;
                    var tip = at + dir * len;
                    var mid = at + dir * (len * 0.4f) + Vector3.up * 0.03f;
                    var n = Vector3.Cross(side, dir).normalized; if (n.y < 0) n = -n;
                    n = (n + Vector3.up * 0.6f).normalized;
                    var lc = Color.Lerp(LEAF_A, LEAF_B, F(0, 1));
                    int i = vs.Count;
                    vs.Add(at); vs.Add(mid + side); vs.Add(tip); vs.Add(mid - side);
                    for (int k = 0; k < 4; k++) { ns.Add(n); cs.Add(k == 2 ? Color.Lerp(lc, LEAF_B, 0.4f) : lc); }
                    ts.Add(i); ts.Add(i + 1); ts.Add(i + 2); ts.Add(i); ts.Add(i + 2); ts.Add(i + 3);
                }
            }
            var mesh = new Mesh { name = "bamboo" + seed };
            mesh.SetVertices(vs); mesh.SetNormals(ns); mesh.SetColors(cs); mesh.SetTriangles(ts, 0);
            mesh.RecalculateBounds(); mesh.UploadMeshData(true);
            return mesh;
        }
    }
}
