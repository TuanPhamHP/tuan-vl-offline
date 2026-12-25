using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using LacKiem.Sim;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Cây, đá, bụi, cỏ hoa 3D vẽ instanced (Graphics.RenderMeshInstanced), không tạo GameObject cho từng vật.
    /// Mỗi lô là một (lưới, submesh, vật liệu). Vật trong lô xếp theo dải chéo (x + y, rộng Band ô) rồi theo x − y, nên mỗi khung chỉ
    /// cần tìm nhị phân đoạn nằm trong khung máy quay, không chép, không cấp phát. Mỗi dải vẽ một lệnh với sortingOrder của dải để xếp
    /// với sprite (bóng, chấm); với nhân vật 3D thì độ sâu tự che (z theo Iso.Depth, ZWrite như Humanoid3D).
    /// Chỉ đọc dữ liệu map; ô bị chặn vẫn theo sim. Dữ liệu hình ở NatureTable, model ở NatureKit.
    /// </summary>
    public sealed class NatureView
    {
        /// <summary>Độ rộng dải chéo (ô) của map ngoài: nhỏ thì xếp với sprite chuẩn hơn nhưng nhiều lệnh vẽ hơn. Trấn dùng 1.</summary>
        public static int BAND = 6;
        /// <summary>Trần cứng: số instance vẽ mỗi khung, số vật mỗi map (vượt thì bỏ phần thừa)</summary>
        public static int MAX_DRAW = 30000, MAX_TOTAL = 80000;
        const int CHUNK = 1023;

        /// <summary>Hình đã giải: các lưới (ma trận trong gốc), vật liệu gốc từng submesh, hộp bao</summary>
        sealed class Shape
        {
            public string Name; public Bounds Box;
            public Mesh[] Meshes; public Matrix4x4[] Ms; public NatureKit.Sub[][] Subs; public bool VColor;
        }

        sealed class Batch
        {
            public Mesh Mesh; public int Sub; public RenderParams Rp;
            /// <summary>Lề khi lọc: cao trên màn hình và nửa bề ngang lớn nhất (đơn vị Unity)</summary>
            public float Up, Side;
            public readonly List<(float s, float d, Matrix4x4 m)> Tmp = new List<(float, float, Matrix4x4)>();
            public Matrix4x4[] M; public float[] D; public int[] Start;
        }

        readonly NatureKit kit;
        readonly Shader shader;
        readonly Dictionary<string, Shape> shapes = new Dictionary<string, Shape>();
        readonly Dictionary<string, Material> mats = new Dictionary<string, Material>();
        readonly Dictionary<string, Batch> byKey = new Dictionary<string, Batch>();
        readonly List<Batch> batches = new List<Batch>();
        readonly HashSet<string> missing = new HashSet<string>();
        Dictionary<string, NatureTable.Pick[]> kinds;
        string theme;
        int band = 4, bands; float s0;
        Bounds world;

        /// <summary>Số vật, số lô của map hiện tại; số lệnh vẽ ở khung trước (để soi)</summary>
        public int Count { get; private set; }
        public int Batches => batches.Count;
        public int Calls { get; private set; }

        NatureView(NatureKit k, Shader s) { kit = k; shader = s; }

        /// <summary>Null khi thiếu shader LacKiemNature. Thiếu NatureKit thì chỉ có trúc dựng bằng code.</summary>
        public static NatureView Create()
        {
            var sh = Resources.Load<Shader>("LacKiemNature") ?? Shader.Find("LacKiem/Nature");
            if (sh == null) { Debug.LogWarning("[LacKiem] Thiếu shader LacKiemNature, cây đá giữ chấm tròn."); return null; }
            var k = Resources.Load<NatureKit>(NatureKit.PATH);
#if !UNITY_WEBGL || UNITY_EDITOR
            // Bản web cố ý không mang NatureKit (BuildWeb.WebTam chuyển tạm ra khỏi Resources lúc build; map JX2 không dùng cây cỏ 3D)
            if (k == null) Debug.LogWarning("[LacKiem] Chưa có NatureKit (menu LacKiem/Cây cỏ 3D/Dựng lại NatureKit), chỉ trúc là 3D.");
#endif
            return new NatureView(k, sh);
        }

        /* ---------- Dựng theo map ---------- */

        public void Begin(string th, bool town)
        {
            theme = th ?? "";
            NatureTable.KINDS.TryGetValue(theme, out kinds);
            band = town ? 1 : Mathf.Max(1, BAND);
            foreach (var b in batches) b.Tmp.Clear();
            batches.Clear(); byKey.Clear(); Count = 0;
        }

        /// <summary>Thêm vật theo Prop.Kind; false khi kiểu map không có model cho kind này (bên gọi vẽ kiểu cũ)</summary>
        /// <summary>Bên ngoài nhận vẽ vật này thay cho model 3D (Flora2D: tranh cây cỏ 2D); trả true là đã nhận</summary>
        public System.Func<string, double, double, double, double, bool> Divert;

        public bool Add(string kind, double x, double y, double v, double s)
        {
            if (Divert != null && Divert(kind, x, y, v, s)) return true;
            if (kinds == null || kind == null || !kinds.TryGetValue(kind, out var picks)) return false;
            uint h = Hash(x, y);
            // Thưa cây cao: phần lớn vật cao vẽ thành bụi, đá thấp để không che map (NatureTable.TALL_KEEP)
            if (NatureTable.TALL.Contains(kind) && Unit(Mix(h ^ 0x51ed270bu)) >= NatureTable.TALL_KEEP
                && NatureTable.LOW.TryGetValue(theme, out var low) && kinds.TryGetValue(low, out var lp)) picks = lp;
            float u = Frac(Unit(h) + (float)v * 0.381966f);
            var pk = Choose(picks, u, out var shape);
            if (pk == null) return false;
            Place(shape, pk, x, y, (float)s, h);
            return true;
        }

        /// <summary>Rắc cỏ hoa trên ô trống (không chặn, không nước, xa đường mòn); chỉ là hình</summary>
        public void Decor(MapRt m)
        {
            if (!NatureTable.DECOR.TryGetValue(theme, out var dc) || dc.Picks.Length == 0) return;
            int n = (int)m.N;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    int k = y * n + x;
                    if (m.Block[k] != 0 || m.Water[k] != 0 || m.Road[k] < 1.2f) continue;
                    uint h = Hash(x + 0.37, y + 0.71);
                    if (Unit(h) >= dc.Density) continue;
                    uint h2 = Mix(h ^ 0x9e3779b9u);
                    double px = x + 0.15 + 0.7 * Unit(h2), py = y + 0.15 + 0.7 * Unit(Mix(h2));
                    var pk = Choose(dc.Picks, Unit(Mix(h2 + 7)), out var shape);
                    if (pk != null) Place(shape, pk, px, py, 0.8f + 0.4f * Unit(Mix(h2 + 13)), h2);
                }
        }

        /// <summary>
        /// Cây, bụi, đá thưa trên dải nền ngoài mép map (WorldView.SKIRT), chỉ là hình. Hai mép xa (x &lt; 0, y &lt; 0, sau người chơi):
        /// cây theo kiểu map, dày sát mép rồi thưa dần. Hai mép gần máy quay (x ≥ n hoặc y ≥ n): chỉ bụi, đá thấp để không che người chơi.
        /// Mức Thấp (BACKDROP_STEP lớn) thưa theo tỉ lệ.
        /// </summary>
        public void Skirt(int n, int s)
        {
            if (!NatureTable.SKIRT.TryGetValue(theme, out var sk)) return;
            float q = sk.Density * Mathf.Min(1, 9f / Mathf.Max(1, NatureTable.BACKDROP_STEP)), far = s * 0.45f;
            for (int y = -s; y < n + s; y++)
                for (int x = -s; x < n + s; x++)
                {
                    if (x >= 0 && y >= 0 && x < n && y < n) continue;
                    // số ô ra ngoài mép (1 là ô sát mép)
                    int o = Mathf.Max(Mathf.Max(-x, -y), Mathf.Max(x + 1 - n, y + 1 - n));
                    if (o > far) continue;
                    bool near = x >= n || y >= n;
                    float dens = near ? q * 0.4f * (1 - o / far) : q * (1.2f - o / far);
                    uint h = Hash(x + 0.53, y + 0.29);
                    if (Unit(h) >= dens) continue;
                    uint h2 = Mix(h ^ 0x85ebca6bu);
                    double px = x + 0.2 + 0.6 * Unit(h2), py = y + 0.2 + 0.6 * Unit(Mix(h2));
                    Add(near ? sk.Low : sk.Tall, px, py, (int)(Unit(Mix(h2 + 5)) * 4), 0.9 + 0.35 * Unit(Mix(h2 + 9)));
                }
        }

        /// <summary>Núi làm phông ngoài hai mép xa (x &lt; 0 và y &lt; 0): sau mọi thứ trong map, không chặn đường</summary>
        public void Backdrop(int n)
        {
            if (!NatureTable.BACKDROP.TryGetValue(theme, out var picks) || picks.Length == 0) return;
            float step = Mathf.Max(3, NatureTable.BACKDROP_STEP);
            for (float t = -4; t < n + 4; t += step)
            {
                for (int side = 0; side < 2; side++)
                {
                    uint h = Hash(t * 1.7 + side * 1000, side * 31 + 5);
                    var pk = Choose(picks, Unit(h), out var shape);
                    if (pk == null) continue;
                    float k = 0.8f + 0.4f * Unit(Mix(h));
                    // lùi ra ngoài mép theo bề rộng chân núi để chân không lấn vào ô của map
                    float foot = Foot(shape, pk.H * k) + 1.5f;
                    double along = t + step * 0.5 * (Unit(Mix(h + 3)) - 0.5);
                    if (side == 0) Place(shape, pk, -foot, along, k, h); else Place(shape, pk, along, -foot, k, h);
                }
            }
        }

        /// <summary>Xếp mỗi lô theo (dải, x − y), dựng mảng vẽ</summary>
        public void End()
        {
            float lo = float.MaxValue, hi = float.MinValue;
            foreach (var b in batches) foreach (var it in b.Tmp) { lo = Mathf.Min(lo, it.s); hi = Mathf.Max(hi, it.s); }
            if (batches.Count == 0 || lo > hi) { batches.Clear(); return; }
            s0 = Mathf.Floor(lo); bands = Mathf.Max(1, BandOf(hi) + 1);
            var wmin = new Vector3(float.MaxValue, float.MaxValue, -1); var wmax = new Vector3(float.MinValue, float.MinValue, Iso.DEPTH0 + 20);
            foreach (var b in batches)
            {
                int bw = band; float bs0 = s0;
                b.Tmp.Sort((p, q) =>
                {
                    int bp = (int)((p.s - bs0) / bw), bq = (int)((q.s - bs0) / bw);
                    return bp != bq ? bp.CompareTo(bq) : p.d.CompareTo(q.d);
                });
                int c = b.Tmp.Count;
                b.M = new Matrix4x4[c]; b.D = new float[c]; b.Start = new int[bands + 1];
                int cur = 0;
                for (int i = 0; i < c; i++)
                {
                    var it = b.Tmp[i]; b.M[i] = it.m; b.D[i] = it.d;
                    int bi = BandOf(it.s);
                    while (cur <= bi) b.Start[cur++] = i;
                    var w = Iso.W((it.s + it.d) * 0.5, (it.s - it.d) * 0.5);
                    wmin = Vector3.Min(wmin, new Vector3(w.x - b.Side, w.y - 0.5f, wmin.z)); wmax = Vector3.Max(wmax, new Vector3(w.x + b.Side, w.y + b.Up, wmax.z));
                }
                while (cur <= bands) b.Start[cur++] = c;
                b.Tmp.Clear();
            }
            world = new Bounds(); world.SetMinMax(wmin, wmax);
            foreach (var b in batches) b.Rp.worldBounds = world;
        }

        int BandOf(float s) => Mathf.FloorToInt((s - s0) / band);

        /* ---------- Vẽ mỗi khung ---------- */

        /// <summary>Gọi mỗi khung sau khi đặt máy quay: lọc theo khung nhìn cộng lề, mỗi dải một lệnh (chia lô 1023)</summary>
        public void Draw(Camera cam)
        {
            Calls = 0;
            if (batches.Count == 0 || cam == null) return;
            int left = MAX_DRAW;
            var c = cam.transform.position; float hh = cam.orthographicSize, hw = hh * cam.aspect;
            foreach (var b in batches)
            {
                if (b.M == null || b.M.Length == 0) continue;
                // điểm gốc ở y màn hình trong [đáy − cao vật, đỉnh + lề] và x trong [trái − ngang, phải + ngang]
                float sLo = -4f * (c.y + hh + 0.6f), sHi = -4f * (c.y - hh - b.Up);
                float dLo = 2f * (c.x - hw - b.Side), dHi = 2f * (c.x + hw + b.Side);
                int k0 = Mathf.Max(0, BandOf(sLo)), k1 = Mathf.Min(bands - 1, BandOf(sHi));
                b.Rp.camera = cam;
                for (int k = k0; k <= k1; k++)
                {
                    int lo = b.Start[k], hi = b.Start[k + 1];
                    if (lo >= hi) continue;
                    int i0 = Lower(b.D, lo, hi, dLo), i1 = Lower(b.D, i0, hi, dHi);
                    if (i0 >= i1) continue;
                    float sc = s0 + (k + 0.5f) * band;
                    b.Rp.sortingOrder = Iso.Order(sc * 0.5, sc * 0.5);
                    for (int i = i0; i < i1; i += CHUNK)
                    {
                        int cnt = Mathf.Min(Mathf.Min(CHUNK, i1 - i), left);
                        if (cnt <= 0) return;
                        Graphics.RenderMeshInstanced(b.Rp, b.Mesh, b.Sub, b.M, cnt, i);
                        Calls++; left -= cnt;
                    }
                }
            }
        }

        static int Lower(float[] a, int lo, int hi, float v)
        {
            while (lo < hi) { int mid = (lo + hi) >> 1; if (a[mid] < v) lo = mid + 1; else hi = mid; }
            return lo;
        }

        /* ---------- Đặt một vật ---------- */

        void Place(Shape sh, NatureTable.Pick pk, double x, double y, float s, uint h)
        {
            float size = sh.Box.size.y;
            if (size < 1e-4f || Count >= MAX_TOTAL) return;
            // cao 3D để trên màn hình cao pk.H đơn vị đứng (như Humanoid3D)
            float k = pk.H * s * Iso.UP / Iso.UPRIGHT / size;
            float yaw = Unit(Mix(h + 101)) * 360f;
            var w = Iso.W(x, y); w.z = Iso.Depth(x, y);
            var root = Matrix4x4.TRS(w, Iso.Tilt * Quaternion.AngleAxis(yaw, Vector3.up), Vector3.one * k)
                * Matrix4x4.Translate(new Vector3(0, -sh.Box.min.y, 0));
            float r3 = Mathf.Max(Mathf.Max(Mathf.Abs(sh.Box.min.x), Mathf.Abs(sh.Box.max.x)), Mathf.Max(Mathf.Abs(sh.Box.min.z), Mathf.Abs(sh.Box.max.z))) * 1.42f * k;
            float up = pk.H * s * Iso.UP + 0.5f * r3 + 0.2f, side = r3 + pk.Wind + 0.1f;
            float ss = (float)(x + y), dd = (float)(x - y);
            for (int p = 0; p < sh.Meshes.Length; p++)
            {
                var mesh = sh.Meshes[p];
                if (mesh == null) continue;
                var m = root * sh.Ms[p];
                int subs = mesh.subMeshCount;
                for (int q = 0; q < subs; q++)
                {
                    var src = sh.Subs[p].Length > 0 ? sh.Subs[p][Mathf.Min(q, sh.Subs[p].Length - 1)] : null;
                    var b = BatchFor(sh, p, q, src, pk);
                    b.Up = Mathf.Max(b.Up, up); b.Side = Mathf.Max(b.Side, side);
                    b.Tmp.Add((ss, dd, m));
                }
            }
            Count++;
        }

        Batch BatchFor(Shape sh, int p, int q, NatureKit.Sub src, NatureTable.Pick pk)
        {
            var mesh = sh.Meshes[p];
            string key = sh.Name + "|" + p + "|" + q + "|" + ColorUtility.ToHtmlStringRGB(pk.Tint) + "|" + pk.Wind.ToString("0.###");
            if (byKey.TryGetValue(key, out var b)) return b;
            if (!mats.TryGetValue(key, out var mat))
            {
                mat = new Material(shader) { name = "nature " + sh.Name, enableInstancing = true };
                var col = (src != null ? src.Color : Color.white) * pk.Tint; col.a = 1;
                if (src != null && src.Tex != null) mat.SetTexture("_BaseMap", src.Tex);
                mat.SetColor("_BaseColor", col);
                mat.SetFloat("_VColor", sh.VColor ? 1 : 0);
                bool cut = src != null && src.Cutout && src.Tex != null;
                if (cut) mat.EnableKeyword("_ALPHATEST_ON");
                mat.SetFloat("_Cull", cut || sh.VColor ? (float)CullMode.Off : (float)CullMode.Back);
                mat.SetFloat("_Wind", pk.Wind);
                mat.SetFloat("_WindH", Mathf.Max(1e-3f, mesh.bounds.max.y));
                mats[key] = mat;
            }
            b = new Batch
            {
                Mesh = mesh, Sub = q,
                Rp = new RenderParams(mat)
                {
                    shadowCastingMode = ShadowCastingMode.Off, receiveShadows = false,
                    lightProbeUsage = LightProbeUsage.Off, reflectionProbeUsage = ReflectionProbeUsage.Off,
                },
            };
            byKey[key] = b; batches.Add(b);
            return b;
        }

        /// <summary>Bán kính chân (ô sim) của hình khi cao h đơn vị đứng</summary>
        static float Foot(Shape sh, float h)
        {
            float size = Mathf.Max(1e-4f, sh.Box.size.y), k = h * Iso.UP / Iso.UPRIGHT / size;
            float r = Mathf.Max(Mathf.Max(Mathf.Abs(sh.Box.min.x), Mathf.Abs(sh.Box.max.x)), Mathf.Max(Mathf.Abs(sh.Box.min.z), Mathf.Abs(sh.Box.max.z)));
            return r * 1.42f * k / Iso.GROUND;
        }

        /* ---------- Chọn model ---------- */

        /// <summary>Chọn theo trọng số với u trong [0, 1); bỏ qua model chưa có trong kit</summary>
        NatureTable.Pick Choose(NatureTable.Pick[] picks, float u, out Shape shape)
        {
            float sum = 0;
            foreach (var p in picks) if (Resolve(p.Model) != null) sum += p.W;
            shape = null;
            if (sum <= 0) return null;
            float r = u * sum;
            NatureTable.Pick last = null;
            foreach (var p in picks)
            {
                var s = Resolve(p.Model);
                if (s == null) continue;
                last = p; shape = s;
                r -= p.W;
                if (r < 0) return p;
            }
            return last;
        }

        Shape Resolve(string name)
        {
            if (name == null) return null;
            if (shapes.TryGetValue(name, out var s)) return s;
            if (missing.Contains(name)) return null;
            if (name.StartsWith("@bamboo", System.StringComparison.Ordinal))
            {
                int seed = name.Length > 7 && int.TryParse(name.Substring(7), out var v) ? v : 0;
                var mesh = BambooMesh.Make(seed);
                s = new Shape
                {
                    Name = name, Box = mesh.bounds, Meshes = new[] { mesh }, Ms = new[] { Matrix4x4.identity },
                    Subs = new[] { new[] { new NatureKit.Sub() } }, VColor = true,
                };
            }
            else
            {
                var m = kit != null ? kit.Find(name) : null;
                if (m == null || m.Parts.Length == 0)
                {
                    missing.Add(name);
                    if (kit != null) Debug.LogWarning($"[LacKiem] NatureKit thiếu model {name}.");
                    return null;
                }
                s = new Shape { Name = name, Box = m.Box, Meshes = new Mesh[m.Parts.Length], Ms = new Matrix4x4[m.Parts.Length], Subs = new NatureKit.Sub[m.Parts.Length][] };
                for (int i = 0; i < m.Parts.Length; i++) { s.Meshes[i] = m.Parts[i].Mesh; s.Ms[i] = m.Parts[i].M; s.Subs[i] = m.Parts[i].Subs ?? new NatureKit.Sub[0]; }
            }
            shapes[name] = s;
            return s;
        }

        /* ---------- Băm ổn định theo vị trí ---------- */

        static uint Mix(uint h)
        {
            h ^= h >> 16; h *= 0x7feb352du; h ^= h >> 15; h *= 0x846ca68bu; h ^= h >> 16;
            return h;
        }

        static uint Hash(double x, double y) => Mix((uint)Mathf.RoundToInt((float)(x * 1024)) * 73856093u ^ Mix((uint)Mathf.RoundToInt((float)(y * 1024)) * 19349663u));
        static float Unit(uint h) => (h & 0xffffff) / 16777216f;
        static float Frac(float v) => v - Mathf.Floor(v);
    }
}
