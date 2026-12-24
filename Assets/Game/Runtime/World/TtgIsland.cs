using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Runtime.UI;
using LacKiem.Sim;
using UnityEngine;
using TL = LacKiem.Data.TheLuc;
using Grid = LacKiem.Sim.Grid;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Đảo Tiểu Thế Giới là một cảnh thế giới riêng phía Runtime (docs/thiet-ke/giao-dien/tieu-the-gioi.md mục 2): 72 × 72 ô, ô 64 × 32 px như
    /// thành. Sim không biết tới đảo: thân thật vẫn đánh ở map ngoài, đảo chỉ đọc TlState. Đảo đặt lệch chéo (x + D, y − D) so với tọa độ sim nên
    /// thứ tự vẽ (x + y) và độ sâu model giữ nguyên, cảnh chỉ trượt ngang D đơn vị, không đè lên map ngoài.
    /// Bố cục khớp bản dựng thử Art/_Example/tieu-the-gioi/cong-cu/dao.py; nhà, sạp, đèn, cây mượn tranh thành (TownView).
    /// </summary>
    public sealed class TtgIsland
    {
        public const float D = 400;
        public const int N = 72;
        /// <summary>Ô (a, b) của đảo ra tọa độ sim (đã lệch), ra điểm thế giới; ngược lại từ sim ra ô đảo</summary>
        public static Vector2 S(double a, double b) => new Vector2((float)a + D, (float)b - D);
        public static Vector3 W(double a, double b, float z = 0) => Iso.W(a + D, b - D, z);
        public static Vector2 FromSim(Vector2 s) => new Vector2(s.x - D, s.y + D);

        /* ---------------- Bố cục ---------------- */

        /// <summary>Một tòa: cảnh mở ra khi vào, tranh, tên, tâm vùng chiếm, cạnh vùng chiếm (ô), cấp Lõi bắt đầu hiện</summary>
        public sealed class Toa { public string Room, Art, Name, Icon; public float A, B, F; public double Lvl; }
        public static readonly Toa[] TOA =
        {
            new Toa { Room = "dien", Art = "toa_dien_loi", Name = "Điện Lõi", Icon = "nut_nang", A = 36, B = 36, F = 10.5f },
            new Toa { Room = "dan", Art = "toa_dan_phong", Name = "Đan phòng", Icon = "nut_lo", A = 21.5f, B = 35.5f, F = 6.6f },
            new Toa { Room = "detu", Art = "toa_linh_dan_cu", Name = "Linh dân cư", Icon = "nut_hoa", A = 20.5f, B = 49.8f, F = 8 },
            new Toa { Room = "kho", Art = "toa_kho", Name = "Kho", Icon = "nut_kho", A = 50, B = 19.5f, F = 7 },
            new Toa { Room = "board", Art = "toa_uy_thac", Name = "Bảng ủy thác", Icon = "nut_tui", A = 50.3f, B = 27.8f, F = 4.4f },
            new Toa { Room = "cong", Art = "toa_cong", Name = "Hư Không Môn", Icon = "nut_cong", A = 9.5f, B = 65, F = 7 },
            new Toa { Room = "mine", Art = "toa_mo", Name = "Mỏ linh khoáng", Icon = "nut_dao", A = 21.5f, B = 20, F = 8, Lvl = TL.MINE_LVL },
            new Toa { Room = "khi", Art = "toa_khi_phuong", Name = "Khí Phường", Icon = "nut_ren", A = 36, B = 19.5f, F = 7, Lvl = TL.MINE_LVL },
        };
        public static Toa ToaOf(string room) { foreach (var t in TOA) if (t.Room == room) return t; return null; }

        /// <summary>Cỡ đất theo cảnh: 1 Hỗn Độn, Sơ Khai; 2 Linh Vực, Động Thiên; 3 Phúc Địa tới Đại Thiên; 4 từ Huyền Hoàng</summary>
        public static int RingOf(double lvl) { int r = TL.RealmIdx(lvl); return r < 2 ? 1 : r < 4 ? 2 : r < 8 ? 3 : 4; }
        static readonly int[] LO = { 0, 13, 11, 7, 1 }, HI = { 0, 58, 61, 66, 71 };

        /// <summary>Tâm ô ruộng thứ i (mở dần từ góc gần Điện Lõi): 6 cột × 4 hàng từ (31,5, 47,8), bước 4 × 3,9, lối đi sau cột 3 và hàng 2</summary>
        static readonly int[] PLOT_ORDER = { 0, 1, 6, 7, 2, 8, 3, 9, 12, 13, 14, 15, 4, 10, 5, 11, 16, 17, 18, 19, 20, 21, 22, 23 };
        public static Vector2 PlotAt(int i)
        {
            int k = PLOT_ORDER[Mathf.Clamp(i, 0, PLOT_ORDER.Length - 1)], c = k % 6, r = k / 6;
            return new Vector2(31.5f + c * 4 + (c > 2 ? 1.2f : 0), 47.8f + r * 3.9f + (r > 1 ? 0.8f : 0));
        }
        public static Rect Pen(int ring) => Rect.MinMaxRect(48.3f, 31.3f, ring < 3 ? 55.5f : 64.5f, 42.6f);
        public static readonly Vector2 TROUGH = new Vector2(49.6f, 33f), GATE_IN = new Vector2(12.6f, 60.2f), BOAT = new Vector2(5.5f, 75.5f);

        /// <summary>Đường lát theo cỡ đất: đoạn (a0, b0, a1, b1, nửa bề rộng)</summary>
        static List<float[]> Roads(int ring)
        {
            var r = new List<float[]>
            {
                new float[] { 36, 36, 36, 24, 1.6f }, new float[] { 36, 36, 25, 36, 1.6f }, new float[] { 36, 36, 46, 36, 1.6f }, new float[] { 36, 36, 36, 44.5f, 1.8f },
                new float[] { 14, 44.5f, 57, 44.5f, 1.4f }, new float[] { 28, 36, 28, 44.5f, 1.2f }, new float[] { 22, 24, 52, 24.6f, 1.4f }, new float[] { 28, 24, 28, 36, 1.2f },
                new float[] { 46, 24, 46, 44, 1.3f }, new float[] { 14, 44.5f, 12, 64, 1.6f },
            };
            if (ring > 1) r.Add(new float[] { 29, 44.5f, 29, ring > 2 ? 60 : 56, 1 });
            if (ring > 2) { r.Add(new float[] { 57, 24, 57, 62, 1.3f }); r.Add(new float[] { 28, 62.5f, 57, 62.5f, 1.2f }); r.Add(new float[] { 46, 24, 60, 16, 1.2f }); r.Add(new float[] { 46, 10, 46, 24, 1.2f }); }
            if (ring > 3) { r.Add(new float[] { 5, 24, 22, 24, 1.3f }); r.Add(new float[] { 5, 24, 5, 60, 1.2f }); r.Add(new float[] { 57, 30, 69, 30, 1.2f }); r.Add(new float[] { 28, 66.5f, 67, 66.5f, 1.2f }); r.Add(new float[] { 46, 4, 46, 12, 1.2f }); }
            return r;
        }

        /// <summary>Nhà dân, sạp, đình, tháp, tửu lâu theo cỡ đất (mảnh tranh thành, tâm ô)</summary>
        static List<(string k, float a, float b)> Houses(int ring)
        {
            var h = new List<(string, float, float)>();
            if (ring > 1) h.Add(("nha_a", 17, 57.5f));
            h.Add(("sap_a", 25.5f, 53.3f)); h.Add(("sap_b", 25.7f, 56.3f));
            if (ring > 1) { h.Add(("gieng", 24.6f, 46.8f)); h.Add(("nha_c", 22, 58)); }
            if (ring > 2) { h.Add(("dinh", 61.5f, 21)); h.Add(("nha_b", 12, 38)); h.Add(("nha_a", 12, 30)); h.Add(("thap", 61, 12.5f)); h.Add(("sap_a", 52.5f, 14.5f)); h.Add(("nha_c", 14, 50.5f)); }
            if (ring > 3)
            {
                h.Add(("tuulau", 10, 17)); h.Add(("day_a", 29, 9.5f)); h.Add(("day_b", 38.5f, 9)); h.Add(("nha_b", 5.5f, 52)); h.Add(("nha_a", 6, 44)); h.Add(("nha_c", 6, 36));
                h.Add(("dinh", 63.5f, 60)); h.Add(("nha_a", 55, 7.5f)); h.Add(("nha_b", 66, 26)); h.Add(("nha_c", 66, 18)); h.Add(("dinh", 33, 69)); h.Add(("sap_b", 43, 14)); h.Add(("sap_a", 49.5f, 12.8f));
            }
            return h;
        }

        /* ---------------- Nhiễu và hình đất (như dao.py) ---------------- */

        sealed class VN
        {
            readonly float[] r = new float[256 * 256];
            public VN(int seed) { var g = new System.Random(seed); for (int i = 0; i < r.Length; i++) r[i] = (float)g.NextDouble(); }
            float G(int p, int q) => r[((p % 256 + 256) % 256) * 256 + (q % 256 + 256) % 256];
            public float At(float a, float b, float f)
            {
                float u = a * f + 900, v = b * f + 900; int i = Mathf.FloorToInt(u), j = Mathf.FloorToInt(v);
                float s = u - i, t = v - j; s = s * s * (3 - 2 * s); t = t * t * (3 - 2 * t);
                return (G(i, j) * (1 - s) + G(i + 1, j) * s) * (1 - t) + (G(i, j + 1) * (1 - s) + G(i + 1, j + 1) * s) * t;
            }
        }
        static float Sm(float x, float a, float b) { float t = Mathf.Clamp01((x - a) / (b - a)); return t * t * (3 - 2 * t); }

        VN n20, n21, n40, n41, n60;
        int lo, hi;
        /// <summary>Khoảng cách có dấu tới mép đất (âm là trong đất)</summary>
        float Sdf(float a, float b)
        {
            float s = Land(a, b, lo, lo, hi, hi, 8, n20, n21);
            if (ring < 4)
            {
                s = Mathf.Min(s, Land(a, b, 5, 60, 15, 69.5f, 4, n40, n41));
                s = Mathf.Min(s, Mathf.Max(Mathf.Abs(a - 14.5f) - 1.6f, Mathf.Max(52 - b, b - 63)));
            }
            return s;
        }
        static float Land(float a, float b, float a0, float b0, float a1, float b1, float rad, VN v1, VN v2)
        {
            float ca = (a0 + a1) / 2, cb = (b0 + b1) / 2, qx = Mathf.Abs(a - ca) - (a1 - a0) / 2 + rad, qy = Mathf.Abs(b - cb) - (b1 - b0) / 2 + rad;
            return Mathf.Sqrt(Mathf.Max(qx, 0) * Mathf.Max(qx, 0) + Mathf.Max(qy, 0) * Mathf.Max(qy, 0)) + Mathf.Min(Mathf.Max(qx, qy), 0) - rad
                + (v1.At(a, b, 0.16f) - 0.5f) * 4.2f + (v2.At(a, b, 0.6f) - 0.5f) * 1.2f;
        }

        /* ---------------- Trạng thái ---------------- */

        readonly Transform parent;
        Transform root, fieldRoot, penRoot;
        SpriteRenderer sky, core;
        readonly List<SpriteRenderer> clouds = new List<SpriteRenderer>();
        readonly List<Vector3> cloudAt = new List<Vector3>();
        readonly Dictionary<string, SpriteRenderer> toaR = new Dictionary<string, SpriteRenderer>();
        TownView town;
        Material groundMat; Texture2D mask; Mesh groundMesh;
        int ring = -1, coreIdx = -1;
        public Grid Grid { get; private set; }
        public bool Built => root != null;
        public int Ring => ring;

        public TtgIsland(Transform parent) { this.parent = parent; }

        public void SetVisible(bool on) { if (root != null) root.gameObject.SetActive(on); }
        /// <summary>Hủy cả đảo (đổi nhân vật)</summary>
        public void Destroy() { Clear(); ring = -1; }

        /// <summary>Dựng lại cả đảo khi cỡ đất đổi (hay lần đầu); gói tranh phải sẵn sàng</summary>
        public void Ensure(TlState t)
        {
            int r = RingOf(t.Lvl);
            if (root != null && r == ring) return;
            Clear(); ring = r; lo = LO[r]; hi = HI[r];
            n20 = new VN(20); n21 = new VN(21); n40 = new VN(40); n41 = new VN(41); n60 = new VN(60);
            root = new GameObject("TieuTheGioi").transform; root.SetParent(parent, false);
            BuildGround(); BuildSky(); BuildCliffs(); BuildToa(t); BuildDeco(); BuildGrid(t);
            fieldRoot = new GameObject("Ruong").transform; fieldRoot.SetParent(root, false);
            penRoot = new GameObject("Chuong").transform; penRoot.SetParent(root, false);
            coreIdx = -1; syncRev = -1;
        }

        void Clear()
        {
            if (root != null) UnityEngine.Object.Destroy(root.gameObject);
            if (mask != null) UnityEngine.Object.Destroy(mask);
            if (groundMesh != null) UnityEngine.Object.Destroy(groundMesh);
            root = null; mask = null; groundMesh = null; clouds.Clear(); cloudAt.Clear(); toaR.Clear(); beasts.Clear(); pets.Clear(); rain.Clear(); fog.Clear(); weather = null;
        }

        SpriteRenderer Spr(string name, Transform under, Sprite s, Vector3 pos, int order, float scale = 1)
        {
            var go = new GameObject(name); go.transform.SetParent(under, false); go.transform.position = pos; go.transform.localScale = new Vector3(scale, scale, 1);
            var r = go.AddComponent<SpriteRenderer>(); r.sprite = s; r.sortingOrder = order;
            if (Shapes.SpriteMat) r.sharedMaterial = Shapes.SpriteMat;
            return r;
        }

        /* ---------------- Nền ---------------- */

        void BuildGround()
        {
            const int R = 4, M = N * R; var px = new Color32[M * M];
            var roads = Roads(ring); var pen = Pen(ring);
            for (int y = 0; y < M; y++)
                for (int x = 0; x < M; x++)
                {
                    float a = (x + 0.5f) / R, b = (y + 0.5f) / R, s = Sdf(a, b), wob = (n60.At(a, b, 0.9f) - 0.5f) * 1.1f;
                    float land = Sm(s, 0.10f, -0.06f), road = 0;
                    foreach (var q in roads)
                    {
                        float L = (q[2] - q[0]) * (q[2] - q[0]) + (q[3] - q[1]) * (q[3] - q[1]);
                        float t = Mathf.Clamp01(((a - q[0]) * (q[2] - q[0]) + (b - q[1]) * (q[3] - q[1])) / L);
                        float d = Mathf.Sqrt((a - q[0] - t * (q[2] - q[0])) * (a - q[0] - t * (q[2] - q[0])) + (b - q[1] - t * (q[3] - q[1])) * (b - q[1] - t * (q[3] - q[1])));
                        road = Mathf.Max(road, Sm(d + wob, q[4], q[4] - 0.5f));
                    }
                    float plaza = Mathf.Max(Sm(Mathf.Sqrt((a - 36) * (a - 36) + (b - 36) * (b - 36)) + wob * 0.5f, 8.2f, 7.4f),
                        Sm(Mathf.Max(Mathf.Abs(a - 10), Mathf.Abs(b - 65)) + wob * 0.6f, 4.4f, 3.7f));
                    float dirt = Sm(Mathf.Max(Mathf.Max(pen.xMin - a, a - pen.xMax), Mathf.Max(pen.yMin - b, b - pen.yMax)) + wob * 0.7f, 0.2f, -0.7f);
                    px[y * M + x] = new Color32((byte)(land * 255), (byte)(road * 255), (byte)(plaza * 255), (byte)(dirt * 255));
                }
            mask = new Texture2D(M, M, TextureFormat.RGBA32, false, true) { name = "ttg-mask", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            mask.SetPixels32(px); mask.Apply(false, true);
            var sh = Resources.Load<Shader>("LacKiemIsland") ?? Shader.Find("LacKiem/Island");
            if (sh == null) { Debug.LogWarning("[LacKiem] Thiếu shader LacKiemIsland, đảo không có nền."); return; }
            groundMat = new Material(sh) { name = "ttg-ground" };
            groundMat.SetTexture("_Grass", Resources.Load<Texture2D>("Ground/thanh_co"));
            groundMat.SetTexture("_Road", Resources.Load<Texture2D>("Ground/thanh_duong"));
            groundMat.SetTexture("_Stone", Resources.Load<Texture2D>("Ground/thanh_dalat"));
            groundMat.SetTexture("_Soil", Resources.Load<Texture2D>("Ground/thanh_dat"));
            groundMat.SetTexture("_Mask", mask); groundMat.SetFloat("_N", N);
            int n1 = N + 1; var vs = new Vector3[n1 * n1]; var uv = new Vector2[n1 * n1]; var ts = new int[N * N * 6];
            for (int j = 0; j <= N; j++) for (int i = 0; i <= N; i++) { vs[j * n1 + i] = W(i, j); uv[j * n1 + i] = new Vector2(i, j); }
            for (int j = 0, k = 0; j < N; j++)
                for (int i = 0; i < N; i++)
                {
                    int a = j * n1 + i, b = a + 1, c = a + n1 + 1, d = a + n1;
                    ts[k++] = a; ts[k++] = b; ts[k++] = c; ts[k++] = a; ts[k++] = c; ts[k++] = d;
                }
            groundMesh = new Mesh { name = "ttg-ground" }; groundMesh.SetVertices(vs); groundMesh.SetUVs(0, uv); groundMesh.SetTriangles(ts, 0); groundMesh.RecalculateBounds();
            var go = new GameObject("Nen"); go.transform.SetParent(root, false);
            go.AddComponent<MeshFilter>().sharedMesh = groundMesh;
            var mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = groundMat; mr.sortingOrder = -31500;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; mr.receiveShadows = false;
        }

        /// <summary>Đất liền ở tâm ô (để chặn ô ngoài đảo)</summary>
        public bool OnLand(float a, float b) => Sdf(a, b) < -0.3f;

        /* ---------------- Trời, mây, vách ---------------- */

        /// <summary>Điểm px của bản dựng thử (khung 5000 × 3350, gốc ô (0, 0) ở 2500, 430) ra điểm thế giới của đảo</summary>
        static Vector3 Px(float x, float y) => new Vector3((x - 2500) / 64f + D, -(y - 430) / 64f, 0);

        void BuildSky()
        {
            sky = Spr("Troi", root, TtgArt.Sprite("troi"), Vector3.zero, -32700);
            var may = TtgArt.Sprite("may");
            void Cl(float x, float y, float w, float al, int order)
            {
                if (may == null) return;
                var c = Spr("May", root, may, Px(x, y), order, w / 64f / may.bounds.size.x); c.color = new Color(1, 1, 1, al);
                clouds.Add(c); cloudAt.Add(c.transform.position);
            }
            foreach (var c in new[] { (300f, 500f, 900f, .35f), (4500f, 420f, 1000f, .4f), (700f, 2300f, 1100f, .5f), (4300f, 2400f, 1200f, .5f), (2500f, 3150f, 1700f, .5f), (1300f, 2900f, 1300f, .45f), (3700f, 2950f, 1300f, .45f), (150f, 1500f, 800f, .4f) })
                Cl(c.Item1, c.Item2, c.Item3, c.Item4, -32600);
            var front = ring == 4 ? new[] { (500f, 1950f, 700f, .75f), (1500f, 2650f, 900f, .8f), (3500f, 2700f, 900f, .75f), (4550f, 1600f, 600f, .7f), (2550f, 3050f, 900f, .7f) }
                : new[] { (1000f, 2350f, 700f, .75f), (1900f, 2700f, 900f, .8f), (3300f, 2550f, 900f, .75f), (4000f, 1700f, 600f, .6f) };
            foreach (var c in front) Cl(c.Item1, c.Item2, c.Item3, c.Item4, 31000);
            if (ring == 4)
            {
                var vt = TtgArt.Sprite("ve_tinh");
                if (vt != null) foreach (var (x, y, w) in new[] { (4560f, 900f, 620f), (420f, 820f, 480f), (4450f, 1750f, 380f) }) Spr("VeTinh", root, vt, Px(x, y), -32500, w / 64f / vt.bounds.size.x);
            }
        }

        void BuildCliffs()
        {
            void Edge(float a0, float b0, float a1, float b1, float dep, int seed)
            {
                float ca = (a0 + a1) / 2, cb = (b0 + b1) / 2; int n = (int)(26 * (a1 - a0) / 60) + 5;
                var pts = new List<Vector3>();
                for (int i = 0; i < n; i++)
                {
                    float th = Mathf.Lerp(-0.80f, 2.37f, i / (float)(n - 1)), da = Mathf.Cos(th), db = Mathf.Sin(th), ra = 0;
                    for (; ra < 90; ra += 0.15f) if (Sdf(ca + ra * da, cb + ra * db) > 0) break;
                    float px = ca + ra * da, py = cb + ra * db;
                    // Chỉ mép phía trước (về phía máy quay) mới có vách: tia chạy qua cầu sang đảo chính rồi ra mép sau thì bỏ
                    bool front = ra < 89; foreach (var k in new[] { 0.8f, 2f, 4f }) if (Sdf(px + k * 0.7f, py + k * 0.7f) <= 0) front = false;
                    if (front) pts.Add(new Vector3(px, py, th));
                }
                for (int lay = 0; lay < 2; lay++)
                {
                    var P = new List<Vector3>();
                    // Lớp sau ở trung điểm hai điểm mép kề nhau; hai điểm cách xa (đã bỏ điểm mép sau ở giữa) thì trung điểm rơi vào giữa đảo, bỏ
                    if (lay == 1) P.AddRange(pts);
                    else for (int i = 0; i + 1 < pts.Count; i++)
                        {
                            var m = (pts[i] + pts[i + 1]) / 2; float gap = new Vector2(pts[i].x - pts[i + 1].x, pts[i].y - pts[i + 1].y).magnitude;
                            if (gap < 6 && Sdf(m.x + 0.6f, m.y + 0.6f) > -0.5f) P.Add(m);
                        }
                    P.Sort((x, y) => (x.x + x.y).CompareTo(y.x + y.y));
                    for (int i = 0; i < P.Count; i++)
                    {
                        var p = P[i]; float t = p.z - Mathf.PI / 4; bool thac = lay == 1 && i == P.Count / 3 + seed % 2;
                        string kind = thac ? "vach_thac" : Mathf.Abs(t) < 0.22f ? "vach_goc" : t > 0 ? "vach_trai" : "vach_phai";
                        var sp = TtgArt.Sprite(kind); if (sp == null) continue;
                        float k = lay == 1 ? 1 : 1.25f, wd = dep * k * (kind != "vach_goc" ? 1.25f : 1.1f) * (0.85f + 0.3f * Mathf.Abs(Mathf.Sin(p.x * 3.1f + p.y)));
                        wd = Mathf.Round(wd / 20) * 20;
                        var pos = W(p.x, p.y) + new Vector3(0, lay == 1 ? 6 / 64f : -2 / 64f, 0);
                        var r = Spr(kind, root, sp, pos, (lay == 1 ? -31000 : -31400) + (int)((p.x + p.y) * 4), wd / 64f / sp.bounds.size.x);
                        if (lay == 0) r.color = new Color(0.5f, 0.5f, 0.5f, 1);
                    }
                }
            }
            if (ring < 4) Edge(5, 60, 15, 69.5f, 210, 1);
            Edge(lo, lo, hi, hi, 330, 0);
        }

        /* ---------------- Tòa, Lõi, trang trí ---------------- */

        void BuildToa(TlState t)
        {
            foreach (var z in TOA)
            {
                var sp = TtgArt.Sprite(z.Art); if (sp == null) continue;
                var r = Spr(z.Art, root, sp, W(z.A, z.B), Iso.Order(z.A + z.F * 0.42f, z.B));
                toaR[z.Room] = r;
            }
        }

        /// <summary>Nhà, sạp, đèn, cây cảnh bằng tranh thành (TownView): dựng ở tọa độ ô rồi dời cả gốc sang chỗ của đảo</summary>
        void BuildDeco()
        {
            var def = new TownDef { Id = "ttg", Size = N, Style = "tong", Wall = 0 };
            occ.Clear();
            foreach (var z in TOA) occ.Add(new Vector3(z.A, z.B, z.F * 0.6f));
            foreach (var (k, a, b) in Houses(ring))
            {
                var p = Array.Find(TownAtlas.ALL, x => x.Name == k);
                if (p != null && p.Fw > 0)
                {
                    int x0 = Mathf.RoundToInt(a - p.Fw / 2f), y0 = Mathf.RoundToInt(b - p.Fh / 2f);
                    def.Blds.Add(new Bld { Id = "ttg" + def.Blds.Count, Kind = k, R = new double[] { x0, y0, x0 + p.Fw, y0 + p.Fh } });
                    occ.Add(new Vector3(a, b, Mathf.Max(p.Fw, p.Fh) * 0.6f + 0.6f));
                }
                else { def.Props.Add(new TownProp { Kind = k, X = a, Y = b }); occ.Add(new Vector3(a, b, 1.2f)); }
            }
            var pen = Pen(ring); occ.Add(new Vector3(pen.center.x, pen.center.y, 6.5f));
            foreach (var (a, b) in new[] { (30.5f, 30.5f), (41.5f, 30.5f), (30.5f, 41.5f), (41.5f, 41.5f) }) { def.Props.Add(new TownProp { Kind = "den", X = a, Y = b }); occ.Add(new Vector3(a, b, 0.8f)); }
            for (int i = 0; i < 8 && 16 + i * 6 < 56; i++) def.Props.Add(new TownProp { Kind = "den_da", X = 16 + i * 6, Y = 43.2f });
            // Cây cảnh rải tự động: tránh nhà, đường, ruộng, chuồng, mép đất
            var rnd = new System.Random(3); var roads = Roads(ring); var tr = new List<Vector3>();
            string[] kinds = { "hoa_dao", "cay_tron", "truc", "bui", "bon_hoa" }; double[] pk = { .2, .18, .17, .35, .1 };
            for (int i = 0; i < 2600; i++)
            {
                float a = (float)(lo + rnd.NextDouble() * (hi - lo)), b = (float)(lo + rnd.NextDouble() * (hi - lo));
                double u = rnd.NextDouble(); int ki = 0; for (double acc = pk[0]; ki < 4 && u > acc; acc += pk[++ki]) { }
                bool big = ki < 3;
                if (!Free(a, b, big ? 1.2f : 0.2f, roads, pen)) continue;
                bool near = false; foreach (var q in tr) if (Mathf.Sqrt((a - q.x) * (a - q.x) + (b - q.y) * (b - q.y)) < (big && q.z > 0 ? 2.6f : 1.3f)) { near = true; break; }
                if (near || b > 45 && a > 30 && a < 57 && b < 58 && big && ring < 3) continue;
                tr.Add(new Vector3(a, b, big ? 1 : 0)); def.Props.Add(new TownProp { Kind = kinds[ki], X = a, Y = b });
            }
            trees = tr;
            var decoRoot = new GameObject("TrangTri").transform; decoRoot.SetParent(root, false);
            town ??= new TownView();
            town.Build(decoRoot, def, N, new HashSet<int>());
            decoRoot.position = new Vector3(D, 0, 0);
            houses = def.Blds;
        }
        readonly List<Vector3> occ = new List<Vector3>();
        List<Vector3> trees = new List<Vector3>();
        List<Bld> houses = new List<Bld>();

        bool Free(float a, float b, float m, List<float[]> roads, Rect pen)
        {
            if (Sdf(a, b) > -1.6f) return false;
            foreach (var q in occ) if (Mathf.Sqrt((a - q.x) * (a - q.x) + (b - q.y) * (b - q.y)) < q.z + m) return false;
            for (int i = 0; i < 24; i++) { var p = PlotAt(i); if (Mathf.Max(Mathf.Abs(a - p.x), Mathf.Abs(b - p.y)) < 2.2f + m) return false; }
            if (a > pen.xMin - 1 && a < pen.xMax + 1 && b > pen.yMin - 1 && b < pen.yMax + 1) return false;
            foreach (var q in roads)
            {
                float L = (q[2] - q[0]) * (q[2] - q[0]) + (q[3] - q[1]) * (q[3] - q[1]);
                float t = Mathf.Clamp01(((a - q[0]) * (q[2] - q[0]) + (b - q[1]) * (q[3] - q[1])) / L);
                float dx = a - q[0] - t * (q[2] - q[0]), dy = b - q[1] - t * (q[3] - q[1]);
                if (Mathf.Sqrt(dx * dx + dy * dy) < q[4] + m) return false;
            }
            return true;
        }

        /* ---------------- Lưới đi lại ---------------- */

        void BuildGrid(TlState t)
        {
            var g = new Grid { N = N, Block = new byte[N * N] };
            void Blk(int i, int j) { if (i >= 0 && j >= 0 && i < N && j < N) g.Block[j * N + i] = 1; }
            for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) if (!OnLand(i + 0.5f, j + 0.5f)) g.Block[j * N + i] = 1;
            foreach (var z in TOA)
            {
                float h = z.F * 0.4f;
                for (int j = Mathf.FloorToInt(z.B - h); j <= Mathf.CeilToInt(z.B + h); j++)
                    for (int i = Mathf.FloorToInt(z.A - h); i <= Mathf.CeilToInt(z.A + h); i++)
                        if (Mathf.Abs(i + 0.5f - z.A) < h && Mathf.Abs(j + 0.5f - z.B) < h) Blk(i, j);
            }
            foreach (var bl in houses) for (int j = (int)bl.R[1]; j < (int)bl.R[3]; j++) for (int i = (int)bl.R[0]; i < (int)bl.R[2]; i++) Blk(i, j);
            foreach (var q in trees) if (q.z > 0) Blk(Mathf.FloorToInt(q.x), Mathf.FloorToInt(q.y));
            var pen = Pen(ring);
            for (int j = Mathf.FloorToInt(pen.yMin); j <= Mathf.FloorToInt(pen.yMax); j++) for (int i = Mathf.FloorToInt(pen.xMin); i <= Mathf.FloorToInt(pen.xMax); i++) Blk(i, j);
            for (int k = 0; k < TL.REALMS[TL.REALMS.Length - 1].Plots; k++)
            {
                var p = PlotAt(k); if (k >= t.Plots.Count) continue;
                for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++) Blk(Mathf.FloorToInt(p.x + i), Mathf.FloorToInt(p.y + j));
            }
            Grid = g;
        }

        /// <summary>Điểm trống gần nhất (ô đi được) quanh (a, b)</summary>
        public Vector2 FreeNear(float a, float b)
        {
            var p = PathFind.NearestFree(Grid, new Pt { X = a, Y = b });
            return new Vector2((float)p.X, (float)p.Y);
        }

        /// <summary>Chỗ đứng trước cửa một tòa (góc phía máy quay của vùng chiếm)</summary>
        public Vector2 Door(Toa z) => FreeNear(z.A + z.F * 0.5f + 0.7f, z.B + z.F * 0.5f + 0.7f);

        /* ---------------- Đồng bộ theo TlState ---------------- */

        double syncRev = -1; int plotsBuilt = -1;
        sealed class Walker { public SpriteRenderer R; public string Art; public Vector2 Pos, To; public float Wait, Step, Speed; public int Frame; public Rect Box; public double Id; }
        readonly List<Walker> beasts = new List<Walker>(), pets = new List<Walker>();
        readonly System.Random rnd = new System.Random(11);

        /// <summary>Dựng lại ruộng, chuồng, Lõi, tòa theo cấp khi TlRev đổi</summary>
        public void Sync(Game g)
        {
            var t = g.TL; if (t == null || root == null) return;
            SetWeather(t.Weather);
            if (g.TlRev == syncRev) return;
            syncRev = g.TlRev;
            int ci = TL.RealmIdx(t.Lvl);
            if (ci != coreIdx)
            {
                coreIdx = ci; var dien = ToaOf("dien");
                if (core != null) UnityEngine.Object.Destroy(core.gameObject);
                // Lõi đặt giữa tranh Điện Lõi (tâm khung tranh), thấp hơn tâm 26 px; vẽ ngay trên Điện Lõi, dưới người đi phía trước
                var dr = toaR.TryGetValue("dien", out var d0) ? d0 : null; var at = dr != null ? new Vector3(dr.bounds.center.x, dr.bounds.center.y, 0) : W(dien.A, dien.B);
                core = Spr("Loi", root, TtgArt.Sprite($"loi_{ci + 1:00}"), at - new Vector3(0, 26 / 64f, 0), (dr != null ? dr.sortingOrder : Iso.Order(36.25, 36.25)) + 1);
            }
            foreach (var z in TOA) if (toaR.TryGetValue(z.Room, out var r)) r.gameObject.SetActive(t.Lvl >= z.Lvl);
            if (t.Plots.Count != plotsBuilt) { plotsBuilt = t.Plots.Count; BuildGrid(t); }
            // Ruộng: nền ô ruộng, 9 cây mỗi ô (mầm, cây non, chín), sâu bệnh
            for (int i = fieldRoot.childCount - 1; i >= 0; i--) UnityEngine.Object.Destroy(fieldRoot.GetChild(i).gameObject);
            var soil = TtgArt.Sprite("o_ruong");
            for (int i = 0; i < t.Plots.Count && i < 24; i++)
            {
                var p = t.Plots[i]; var at = PlotAt(i);
                Spr("o_ruong", fieldRoot, soil, W(at.x, at.y), Iso.Order(at.x - 1.6f, at.y - 1.6f));
                var cd = TL.Crop(p.Crop); if (cd == null) continue;
                int st = p.State == "ripe" ? 2 : p.Age < cd.Ripe / 3.0 ? 0 : 1;
                var cs = TtgArt.Sprite(st == 0 ? "cay_mam" : $"cay_{cd.Id}_{st}");
                float hpx = st == 0 ? 26 : st == 1 ? 36 : 46;
                if (cs != null)
                    for (int da = -1; da <= 1; da++)
                        for (int db = -1; db <= 1; db++)
                        {
                            float a = at.x + da * 0.95f, b = at.y + db * 0.95f;
                            Spr("cay", fieldRoot, cs, W(a, b) + new Vector3(0, 3 / 64f, 0), Iso.Order(a, b), hpx / 64f / cs.bounds.size.y);
                        }
                if (p.State == "sick") { var sb = TtgArt.Sprite("sau_benh"); if (sb != null) Spr("sau", fieldRoot, sb, W(at.x, at.y) + new Vector3(0, 0.9f, 0), Iso.Order(at.x + 1.6f, at.y + 1.6f), 40 / 64f / sb.bounds.size.y); }
            }
            SyncPen(t);
        }

        void SyncPen(TlState t)
        {
            for (int i = penRoot.childCount - 1; i >= 0; i--) UnityEngine.Object.Destroy(penRoot.GetChild(i).gameObject);
            var pen = Pen(ring);
            var fa = TtgArt.Sprite("hang_rao_a"); var fb = TtgArt.Sprite("hang_rao_b");
            void Fence(float a0, float b0, float a1, float b1, Sprite s)
            {
                if (s == null) return; int n = Mathf.Max(1, Mathf.RoundToInt(Mathf.Sqrt((a1 - a0) * (a1 - a0) + (b1 - b0) * (b1 - b0)) / 2));
                for (int i = 0; i < n; i++) { float k = (i + 0.5f) / n, a = Mathf.Lerp(a0, a1, k), b = Mathf.Lerp(b0, b1, k); Spr("rao", penRoot, s, W(a, b), Iso.Order(a, b)); }
            }
            Fence(pen.xMin, pen.yMin, pen.xMax, pen.yMin, fa); Fence(pen.xMin, pen.yMax, pen.xMax, pen.yMax, fa);
            Fence(pen.xMin, pen.yMin, pen.xMin, pen.yMax, fb); Fence(pen.xMax, pen.yMin, pen.xMax, pen.yMax, fb);
            Spr("mang", penRoot, TtgArt.Sprite(t.Trough > 0 ? "mang_1" : "mang_0"), W(TROUGH.x, TROUGH.y), Iso.Order(TROUGH.x, TROUGH.y));
            // Linh thú: giữ con cũ (vị trí, khung) theo id, thêm con mới, bỏ con đã bán
            var live = new HashSet<double>(); var box = Rect.MinMaxRect(pen.xMin + 0.8f, pen.yMin + 1.2f, pen.xMax - 0.8f, pen.yMax - 0.8f);
            foreach (var b in t.Beasts)
            {
                live.Add(b.Id); var w = beasts.Find(x => x.Id == b.Id);
                string art = b.Kind == "linh_ke" ? "thu_linh_ke_" : "thu_bach_loc_";
                if (w == null) { w = new Walker { Id = b.Id, Art = art, Box = box, Speed = b.Kind == "linh_ke" ? 0.7f : 0.9f }; w.Pos = w.To = RandIn(box); beasts.Add(w); }
                var bd = TL.Beast(b.Kind); float k = b.Age < bd.Grow ? 0.7f : 1;
                w.R = Spr(art, penRoot, TtgArt.Sprite(art + w.Frame), W(w.Pos.x, w.Pos.y), Iso.Order(w.Pos.x, w.Pos.y), k);
            }
            beasts.RemoveAll(x => !live.Contains(x.Id));
            // Thú chạy chơi ngoài đảo: 4 con ở cỡ 1, 7 ở cỡ 2, 12 từ cỡ 3
            if (pets.Count == 0)
            {
                var spots = new[] { ("meo", 32.4f, 42.8f), ("cho", 27f, 51.8f), ("tho", 42.2f, 41.2f), ("hac", 26.8f, 40.4f), ("meo", 46.8f, 23.2f), ("hac", 45.5f, 30.6f), ("tho", 30.5f, 29f), ("cho", 42f, 25.6f), ("cho", 58.5f, 46f), ("hac", 60.5f, 25f), ("tho", 58.4f, 55f), ("meo", 14.5f, 41f) };
                int n = ring == 1 ? 4 : ring == 2 ? 7 : 12;
                for (int i = 0; i < n; i++)
                {
                    var (k, a, b) = spots[i]; var p = FreeNear(a, b);
                    var w = new Walker { Id = -1 - i, Art = "thu_" + k + "_", Box = Rect.MinMaxRect(p.x - 4, p.y - 4, p.x + 4, p.y + 4), Speed = k == "hac" ? 0.6f : 1.4f, Pos = p, To = p };
                    w.R = Spr(w.Art, root, TtgArt.Sprite(w.Art + "0"), W(p.x, p.y), Iso.Order(p.x, p.y)); pets.Add(w);
                }
            }
        }

        Vector2 RandIn(Rect r) => new Vector2(r.xMin + (float)rnd.NextDouble() * r.width, r.yMin + (float)rnd.NextDouble() * r.height);

        /* ---------------- Mỗi khung ---------------- */

        /* ---------------- Thiên tượng ---------------- */

        readonly List<SpriteRenderer> rain = new List<SpriteRenderer>(), fog = new List<SpriteRenderer>();
        string weather;
        /// <summary>
        /// Thiên tượng trên đảo (mục 2): mưa là tranh mua lặp phủ khung nhìn rơi xuống, linh vũ cũng vậy nhưng nhuộm #8fe6ff và rơi chậm,
        /// sương mù là mây phóng to, mờ, trôi ngang; trời khác không thêm gì
        /// </summary>
        public void SetWeather(string id)
        {
            if (root == null || id == weather) return;
            weather = id;
            foreach (var r in rain) UnityEngine.Object.Destroy(r.gameObject); rain.Clear();
            foreach (var r in fog) UnityEngine.Object.Destroy(r.gameObject); fog.Clear();
            if (id == "mua" || id == "linh_vu")
            {
                var sp = TtgArt.Sprite("mua"); if (sp == null) return;
                var col = id == "linh_vu" ? new Color(0.56f, 0.9f, 1f, 0.9f) : new Color(1, 1, 1, 0.75f);
                for (int i = 0; i < 96; i++) { var r = Spr("mua", root, sp, Vector3.zero, 31500); r.color = col; rain.Add(r); }
            }
            else if (id == "suong")
            {
                var sp = TtgArt.Sprite("may"); if (sp == null) return;
                for (int i = 0; i < 4; i++) { var r = Spr("suong", root, sp, Vector3.zero, 31400, 5); r.color = new Color(1, 1, 1, 0.35f); fog.Add(r); }
            }
        }

        void WeatherFrame(Camera cam)
        {
            if (cam == null) return; var cp = cam.transform.position; float h = cam.orthographicSize * 2, w = h * cam.aspect;
            if (rain.Count > 0 && rain[0].sprite != null)
            {
                float sw = rain[0].sprite.bounds.size.x, sh = rain[0].sprite.bounds.size.y; int cols = Mathf.CeilToInt(w / sw) + 1, rows = Mathf.CeilToInt(h / sh) + 2;
                float fall = Mathf.Repeat(clock * (weather == "linh_vu" ? 1.5f : 4.5f), sh), x0 = Mathf.Floor((cp.x - w / 2) / sw) * sw, y0 = Mathf.Floor((cp.y + h / 2) / sh) * sh + sh;
                for (int i = 0; i < rain.Count; i++)
                {
                    int c = i % 12, r = i / 12; bool on = c < cols && r < rows; rain[i].enabled = on;
                    if (on) rain[i].transform.position = new Vector3(x0 + c * sw + sw / 2, y0 - r * sh - fall, 0);
                }
            }
            for (int i = 0; i < fog.Count; i++)
            {
                var b = fog[i].bounds.size; float x = Mathf.Repeat(clock * 0.4f + i * w / 2, w + b.x) - (w + b.x) / 2;
                fog[i].transform.position = new Vector3(cp.x + x, cp.y + (i % 2 == 0 ? h * 0.2f : -h * 0.25f), 0);
            }
        }

        float clock;
        /// <summary>Trời theo máy quay, mây trôi, thiên tượng, thú đi lại</summary>
        public void Frame(Camera cam, float dt)
        {
            if (root == null) return;
            clock += dt;
            WeatherFrame(cam);
            if (sky != null && sky.sprite != null && cam != null)
            {
                var cp = cam.transform.position; sky.transform.position = new Vector3(cp.x, cp.y, 0);
                float h = cam.orthographicSize * 2, w = h * cam.aspect, s = Mathf.Max(w / sky.sprite.bounds.size.x, h / sky.sprite.bounds.size.y) * 1.05f;
                sky.transform.localScale = new Vector3(s, s, 1);
            }
            for (int i = 0; i < clouds.Count; i++) clouds[i].transform.position = cloudAt[i] + new Vector3(Mathf.Sin(clock * 0.05f + i * 1.7f) * 1.5f, 0, 0);
            foreach (var w in beasts) Walk(w, dt, true);
            foreach (var w in pets) Walk(w, dt, false);
        }

        void Walk(Walker w, float dt, bool inPen)
        {
            if (w.R == null) return;
            var d = w.To - w.Pos; float dist = d.magnitude;
            if (dist < 0.05f)
            {
                if ((w.Wait -= dt) <= 0)
                {
                    w.Wait = 1 + (float)rnd.NextDouble() * 3;
                    var to = RandIn(w.Box);
                    if (inPen || Grid != null && !PathFind.Blocked(Grid, to.x, to.y) && PathFind.ClearLine(Grid, new Pt { X = w.Pos.x, Y = w.Pos.y }, new Pt { X = to.x, Y = to.y })) w.To = to;
                }
                return;
            }
            w.Pos += d / dist * Mathf.Min(dist, w.Speed * dt);
            if ((w.Step += dt) > 0.22f) { w.Step = 0; w.Frame ^= 1; var s = TtgArt.Sprite(w.Art + w.Frame); if (s != null) w.R.sprite = s; }
            w.R.flipX = d.x - d.y > 0;
            w.R.transform.position = W(w.Pos.x, w.Pos.y); w.R.sortingOrder = Iso.Order(w.Pos.x, w.Pos.y);
        }

        /// <summary>Tòa ở điểm sim s (chạm trên cảnh): trong vùng chiếm, hay trên phần tranh nhô lên phía trên vùng chiếm</summary>
        public Toa ToaAt(Vector2 sim, TlState t)
        {
            var c = FromSim(sim);
            foreach (var z in TOA)
            {
                if (t != null && t.Lvl < z.Lvl) continue;
                float h = z.F * 0.55f; var top = c + new Vector2(z.F * 0.6f, z.F * 0.6f);
                if (Mathf.Abs(c.x - z.A) < h && Mathf.Abs(c.y - z.B) < h || Mathf.Abs(top.x - z.A) < h * 0.8f && Mathf.Abs(top.y - z.B) < h * 0.8f) return z;
            }
            return null;
        }

        /// <summary>Ô ruộng ở điểm sim s; −1 nếu không trúng</summary>
        public int PlotAtSim(Vector2 sim, TlState t)
        {
            var c = FromSim(sim);
            for (int i = 0; i < t.Plots.Count && i < 24; i++) { var p = PlotAt(i); if (Mathf.Max(Mathf.Abs(c.x - p.x), Mathf.Abs(c.y - p.y)) < 1.7f) return i; }
            return -1;
        }

        public bool InPen(Vector2 sim) { var c = FromSim(sim); var p = Pen(ring); return c.x > p.xMin - 0.5f && c.x < p.xMax + 0.5f && c.y > p.yMin - 0.5f && c.y < p.yMax + 0.5f; }
        public bool AtBoat(Vector2 sim) { var c = FromSim(sim); return (c - BOAT).magnitude < 4; }
    }
}
