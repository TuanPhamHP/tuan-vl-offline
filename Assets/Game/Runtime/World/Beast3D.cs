using System;
using System.Collections.Generic;
using LacKiem.Core;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using UnityEngine.Rendering;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Một quái thú 3D dựng từ <see cref="BeastKit"/> (Quaternius Pig, Wolf, Snake, Spider; rig Generic), dùng cho <see cref="Crowd3D"/>.
    /// Vật liệu LacKiemToon: màu gốc của từng vật liệu FBX thay bằng màu Look theo bảng <see cref="MODELS"/>; model một vật liệu thì tô
    /// màu đỉnh loang (lưng sẫm C2, giữa C1, bụng nhạt C3). Một model làm nhiều loài nhờ Look (<see cref="ShapeOf"/>): Look.Bear thân to
    /// ngang, cao, đuôi cụt; Look.Stripes thân dài, vằn C2 tô bằng màu đỉnh; Body "scorpion" thêm đuôi cong có ngòi và hai càng dựng bằng
    /// code lên model nhện. Clip chọn theo từ khóa trong tên (idle, walk, run, attack, death, hit, jump),
    /// thiếu clip thì bên gọi bù bằng <see cref="Pose"/> (nhún khi đi, lao tới khi đánh, ngã nghiêng khi chết).
    /// Không đọc state của Game: bên gọi chọn động tác, hướng, màu. Gốc xoay <see cref="Iso.Tilt"/>, z theo <see cref="Iso.Depth"/>.
    /// </summary>
    public sealed class Beast3D : MonoBehaviour
    {
        const float FADE = 0.15f;

        /// <summary>Thông số model: chiều dài thân ở cỡ 1 (ô sim); tô màu theo tên vật liệu (1: C1, 2: C2, 3: C3, 4: giữa C1 và C3, 0: giữ màu gốc)</summary>
        public sealed class Spec
        {
            public float Length = 1.4f;
            public readonly Dictionary<string, int> Paint = new Dictionary<string, int>();
        }

        /// <summary>Tên vật liệu đọc từ FBX (Quaternius); vật liệu không có trong bảng: vật liệu lớn nhất lấy C1, còn lại giữ màu gốc</summary>
        public static readonly Dictionary<string, Spec> MODELS = new Dictionary<string, Spec>
        {
            ["Pig"] = new Spec { Length = 1.35f, Paint = { ["Material.003"] = 1, ["Material"] = 2 } },
            ["Wolf"] = new Spec { Length = 1.6f, Paint = { ["Wolf"] = 1 } },
            ["Snake"] = new Spec { Length = 1.6f, Paint = { ["DarkGreen"] = 1, ["LightGreen"] = 4, ["Yellow"] = 3 } },
            ["Spider"] = new Spec { Length = 1.3f, Paint = { ["Material"] = 1, ["Material.001"] = 3 } },
        };

        /// <summary>Vai động tác (cùng tên vai của HeroMotion) → từ khóa trong tên clip; clip tên ngắn nhất khớp thì thắng</summary>
        static readonly (string Role, string[] Keys, string[] Skip)[] ROLES =
        {
            ("dung", new[] { "idle" }, new[] { "hit", "eat", "jump" }),
            ("di", new[] { "walk" }, new string[0]),
            ("chay", new[] { "run", "gallop", "jog", "trot" }, new[] { "jump" }),
            ("chem", new[] { "attack", "bite", "strike", "headbutt" }, new string[0]),
            ("chet", new[] { "death", "die", "dead" }, new string[0]),
            ("trung_1", new[] { "hitreact", "hit", "damage" }, new string[0]),
            ("nhay", new[] { "jump" }, new string[0]),
        };

        Transform pivot, model;
        Animator animator;
        SortingGroup sorting;
        PlayableGraph graph;
        AnimationMixerPlayable mixer;
        readonly List<AnimationClipPlayable> inputs = new List<AnimationClipPlayable>();
        readonly Dictionary<string, int> roleIndex = new Dictionary<string, int>();
        readonly Dictionary<string, float> roleLen = new Dictionary<string, float>();
        float[] weights = new float[0];
        int cur = -1;
        readonly List<Material> mats = new List<Material>();
        readonly List<UnityEngine.Object> owned = new List<UnityEngine.Object>();
        float flashShown = -1, shimmerShown = -1, baseScale = 1, sizeNow = -1;
        /// <summary>Kích thước ở tư thế gốc trong không gian pivot (đơn vị model)</summary>
        float h, len, halfW;

        /// <summary>Dáng loài suy từ Look: 0 thường, 1 gấu (Look.Bear), 2 hổ, báo (Look.Stripes), 3 bọ cạp (Body "scorpion")</summary>
        public static int ShapeOf(Look l) => l == null ? 0 : l.Body == "scorpion" ? 3 : l.Bear == true ? 1 : l.Stripes == true ? 2 : 0;
        const int SHAPE_BEAR = 1, SHAPE_TIGER = 2, SHAPE_SCORPION = 3;
        /// <summary>Tỉ lệ thân (ngang, cao, dài) và hệ số chiều dài theo dáng loài</summary>
        static readonly Vector3[] BULK = { Vector3.one, new Vector3(1.38f, 1.24f, 1f), new Vector3(1.14f, 1.02f, 1f), new Vector3(1f, 0.85f, 1f) };
        static readonly float[] LENGTH_K = { 1f, 0.95f, 1.12f, 1f };

        /// <summary>Khóa pool (id quái)</summary>
        public string Key { get; set; }
        /// <summary>Chiều dài thân 3D ở cỡ 1 (đơn vị Unity, trước khi nghiêng)</summary>
        public float Len3 { get; private set; }
        /// <summary>Chiều cao 3D ở cỡ 1</summary>
        public float Height3 { get; private set; }
        public bool HasWalk => roleIndex.ContainsKey("di");
        public bool HasAttack => roleIndex.ContainsKey("chem");
        public bool HasDeath => roleIndex.ContainsKey("chet");
        public float RoleLen(string r) => roleLen.TryGetValue(r, out var l) ? l : 0;

        /// <summary>Độ cao đặt nhãn tên trên đầu (đơn vị Unity trên mặt đất): chiều cao cộng nửa phần thân chạy theo chiều sâu</summary>
        public float HeadZ(float size) => (Height3 * Iso.UPRIGHT + 0.25f * Len3) * size + 0.12f;

        /// <summary>Dựng thú lên go; lỗi thì trả null (bên gọi hủy go)</summary>
        public static Beast3D Build(GameObject go, BeastKit.Entry e, Look look, string who)
        {
            if (e == null || e.Model == null) return null;
            var b = go.AddComponent<Beast3D>();
            if (b.Init(e, look, who)) return b;
            Destroy(b);
            return null;
        }

        bool Init(BeastKit.Entry e, Look look, string who)
        {
            var shader = Resources.Load<Shader>("LacKiemToon") ?? Shader.Find("LacKiem/Toon");
            if (shader == null) { Debug.LogWarning($"[LacKiem] Thiếu shader LacKiemToon, {who} giữ chấm tròn."); return false; }
            if (!MODELS.TryGetValue(e.Name, out var spec)) spec = new Spec();

            pivot = new GameObject("pivot").transform; pivot.SetParent(transform, false);
            model = Instantiate(e.Model, pivot, false).transform;
            model.name = "body";
            model.localPosition = Vector3.zero; model.localRotation = Quaternion.identity; model.localScale = Vector3.one;
            animator = model.GetComponentInChildren<Animator>();

            // Hướng mặt: từ chân sau tới chân trước (hoặc đuôi tới đầu), quy về trục gần nhất rồi xoay cho mặt nhìn +Z
            if (!Measure(out var b)) { Debug.LogWarning($"[LacKiem] Model của {who} không có lưới."); return false; }
            model.localRotation = Quaternion.Euler(0, FacingYaw(b.center), 0);
            Measure(out b);
            model.localPosition = new Vector3(-b.center.x, -b.min.y, -b.center.z);
            h = Mathf.Max(0.01f, b.size.y); len = Mathf.Max(0.01f, b.size.z); halfW = b.size.x * 0.5f;

            int shape = ShapeOf(look);
            var c1 = Iso.Hex(look?.C1 ?? "#7a6a5a"); var c2 = Iso.Hex(look?.C2 ?? "#3a3028"); var c3 = Iso.Hex(look?.C3 ?? "#e8dcc0");
            Paint(shader, spec, c1, c2, c3, shape);
            if (look?.Tusk == true) Tusks(shader, c3);
            if (shape == SHAPE_SCORPION) Scorpion(shader, c1, c2, c3);

            // Dáng loài: phóng thân theo bề ngang, bề cao (pivot), chiều dài giữ theo bảng nên gấu ra dáng lùn to, hổ dài thân
            var bulk = BULK[shape];
            Len3 = spec.Length * LENGTH_K[shape] * Iso.GROUND;
            baseScale = Len3 / Mathf.Max(len, b.size.x * 0.8f);
            pivot.localScale = bulk; h *= bulk.y; halfW *= bulk.x;
            Height3 = h * baseScale;
            transform.localScale = Vector3.one * baseScale; sizeNow = 1;

            sorting = gameObject.AddComponent<SortingGroup>();
            if (animator == null && e.Clips.Length > 0) animator = model.gameObject.AddComponent<Animator>();
            if (animator != null) BuildGraph(e.Clips);
            return true;
        }

        /// <summary>Hộp bao của các lưới trong không gian pivot</summary>
        bool Measure(out Bounds b)
        {
            bool any = false; b = new Bounds();
            foreach (var r in model.GetComponentsInChildren<Renderer>(false))
            {
                Mesh m = r is SkinnedMeshRenderer s ? s.sharedMesh : r.TryGetComponent<MeshFilter>(out var mf) ? mf.sharedMesh : null;
                if (m == null) continue;
                var mb = m.bounds; var to = pivot.worldToLocalMatrix * r.transform.localToWorldMatrix;
                for (int i = 0; i < 8; i++)
                {
                    var c = mb.center + Vector3.Scale(mb.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                    var p = to.MultiplyPoint3x4(c);
                    if (!any) { b = new Bounds(p, Vector3.zero); any = true; } else b.Encapsulate(p);
                }
            }
            return any;
        }

        /// <summary>Góc xoay quanh trục đứng để mặt thú nhìn +Z: theo xương tên front/back (chân), không có thì head/tail, không có nữa thì giữ nguyên</summary>
        float FacingYaw(Vector3 center)
        {
            Vector3 fr = Vector3.zero, bk = Vector3.zero, hd = Vector3.zero, tl = Vector3.zero; int nf = 0, nb = 0, nh = 0, nt = 0;
            foreach (var t in model.GetComponentsInChildren<Transform>(true))
            {
                var n = t.name.ToLowerInvariant(); var p = pivot.InverseTransformPoint(t.position);
                if (n.Contains("front")) { fr += p; nf++; }
                else if (n.Contains("back") && (n.Contains("leg") || n.Contains("foot") || n.Contains("left") || n.Contains("right"))) { bk += p; nb++; }
                if (n.Contains("head") && !n.EndsWith("_end", StringComparison.Ordinal)) { hd += p; nh++; }
                if (n.Contains("tail")) { tl += p; nt++; }
            }
            Vector3 d;
            if (nf > 0 && nb > 0) d = fr / nf - bk / nb;
            else if (nh > 0) d = hd / nh - (nt > 0 ? tl / nt : center);
            else return 0;
            d.y = 0;
            if (d.sqrMagnitude < 1e-8f) return 0;
            if (Mathf.Abs(d.x) > Mathf.Abs(d.z)) return d.x > 0 ? -90 : 90;
            return d.z > 0 ? 0 : 180;
        }

        static string Clean(string n)
        {
            if (n == null) return "";
            int k = n.IndexOf(" (Instance)", StringComparison.Ordinal);
            return k >= 0 ? n.Substring(0, k) : n;
        }

        static Color Orig(Material src, out Texture tex)
        {
            tex = null;
            if (src == null) return Color.white;
            foreach (var p in new[] { "_BaseMap", "_MainTex" })
                if (src.HasProperty(p) && src.GetTexture(p) != null) { tex = src.GetTexture(p); break; }
            foreach (var p in new[] { "_BaseColor", "_Color" })
                if (src.HasProperty(p)) return src.GetColor(p);
            return Color.white;
        }

        /// <summary>Vật liệu toon cho mọi renderer, màu theo bảng tô của model</summary>
        void Paint(Shader shader, Spec spec, Color c1, Color c2, Color c3, int shape)
        {
            // Vật liệu lớn nhất (nhiều chỉ số tam giác nhất) để tô C1 khi tên vật liệu không có trong bảng
            var area = new Dictionary<string, int>(); int distinct = 0;
            foreach (var r in model.GetComponentsInChildren<Renderer>(false))
            {
                var mesh = r is SkinnedMeshRenderer s ? s.sharedMesh : r.TryGetComponent<MeshFilter>(out var mf) ? mf.sharedMesh : null;
                var src = r.sharedMaterials;
                for (int k = 0; k < src.Length; k++)
                {
                    var n = Clean(src[k] != null ? src[k].name : "");
                    int cnt = mesh != null && k < mesh.subMeshCount ? (int)mesh.GetIndexCount(k) : 0;
                    if (!area.ContainsKey(n)) { area[n] = 0; distinct++; }
                    area[n] += cnt;
                }
            }
            string big = null; int bigN = -1;
            foreach (var kv in area) if (kv.Value > bigN) { bigN = kv.Value; big = kv.Key; }

            foreach (var r in model.GetComponentsInChildren<Renderer>(false))
            {
                var src = r.sharedMaterials; var dst = new Material[src.Length];
                for (int k = 0; k < src.Length; k++)
                {
                    var n = Clean(src[k] != null ? src[k].name : "");
                    var orig = Orig(src[k], out var tex);
                    int role = spec.Paint.TryGetValue(n, out var pr) ? pr : n == big ? 1 : 0;
                    Color col = role switch { 1 => c1, 2 => c2, 3 => c3, 4 => Color.Lerp(c1, c3, 0.45f), _ => orig };
                    col.a = 1;
                    var m = new Material(shader) { name = "toon " + n }; Quality.Toon(m);
                    if (tex != null && role == 0) m.SetTexture("_BaseMap", tex);
                    m.SetColor("_BaseColor", col);
                    mats.Add(m); owned.Add(m);
                    dst[k] = m;
                }
                r.sharedMaterials = dst;
                r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false;
                r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off;
                // Model một vật liệu tô C1: loang màu đỉnh lưng sẫm, bụng nhạt cho đỡ phẳng
                if (distinct == 1 && r is SkinnedMeshRenderer smr && src.Length == 1 && (spec.Paint.TryGetValue(Clean(src[0]?.name), out var r1) ? r1 : 1) == 1
                    && Gradient(smr, c1, c2, c3, shape))
                    dst[0].SetFloat("_Outfit", 1);
            }
        }

        /// <summary>Lưới đã tô màu đỉnh, dùng chung giữa các con cùng lưới, cùng màu</summary>
        static readonly Dictionary<(Mesh, string), Mesh> painted = new Dictionary<(Mesh, string), Mesh>();

        /// <summary>
        /// Tô màu đỉnh loang theo độ cao. Dáng hổ (shape 2): thêm vằn C2 chạy ngang thân ở nửa trên, không tô sẫm lưng. Dáng gấu (shape 1):
        /// ép phần lưới nằm sau bàn chân sau (đuôi sói) lại thành đuôi cụt. Lưới kết quả dùng chung theo (lưới gốc, màu, dáng).
        /// </summary>
        bool Gradient(SkinnedMeshRenderer smr, Color c1, Color c2, Color c3, int shape)
        {
            var src = smr.sharedMesh;
            if (src == null || !src.isReadable) return false;
            var key = (src, ColorUtility.ToHtmlStringRGB(c1) + ColorUtility.ToHtmlStringRGB(c2) + ColorUtility.ToHtmlStringRGB(c3) + shape);
            if (!painted.TryGetValue(key, out var mesh))
            {
                var v = src.vertices; var to = pivot.worldToLocalMatrix * smr.transform.localToWorldMatrix;
                float lo = float.MaxValue, hi = float.MinValue, z0 = float.MaxValue, z1 = float.MinValue;
                var ps = new Vector3[v.Length];
                for (int i = 0; i < v.Length; i++)
                {
                    ps[i] = to.MultiplyPoint3x4(v[i]);
                    lo = Mathf.Min(lo, ps[i].y); hi = Mathf.Max(hi, ps[i].y); z0 = Mathf.Min(z0, ps[i].z); z1 = Mathf.Max(z1, ps[i].z);
                }
                float span = Mathf.Max(1e-4f, hi - lo), zl = Mathf.Max(1e-4f, z1 - z0);
                Color32 C(Color c) { var l = c.linear; return new Color32((byte)(l.r * 255 + 0.5f), (byte)(l.g * 255 + 0.5f), (byte)(l.b * 255 + 0.5f), 255); }
                var col = new Color32[v.Length];
                for (int i = 0; i < v.Length; i++)
                {
                    float t = (ps[i].y - lo) / span; Color c;
                    if (shape == SHAPE_TIGER)
                    {
                        // Vằn: dải sẫm cách đều dọc thân, lệch pha theo bề ngang cho đỡ thẳng hàng, mờ dần xuống bụng và chân
                        float s = Mathf.Sin((ps[i].z - z0) / zl * Mathf.PI * 2 * 6.5f + Mathf.Abs(ps[i].x) / zl * 9f);
                        float band = Mathf.SmoothStep(0, 1, (s - 0.25f) / 0.35f) * Mathf.SmoothStep(0, 1, (t - 0.3f) / 0.2f);
                        c = Color.Lerp(c1, c2, 0.92f * band);
                    }
                    else c = Color.Lerp(c1, c2, 0.65f * Mathf.SmoothStep(0, 1, (t - 0.55f) / 0.4f));
                    c = Color.Lerp(c, c3, 0.4f * (1 - Mathf.SmoothStep(0, 1, (t - 0.12f) / 0.3f)));
                    col[i] = C(c);
                }
                mesh = Instantiate(src); mesh.name = src.name + " loang"; mesh.colors32 = col;
                if (shape == SHAPE_BEAR)
                {
                    // Đuôi: mọi đỉnh nằm sau điểm lùi nhất của bàn chân sau (đỉnh thấp sát đất); kéo về sát mông còn một mẩu
                    float feet = float.MaxValue;
                    for (int i = 0; i < v.Length; i++) if (ps[i].y < lo + 0.12f * span) feet = Mathf.Min(feet, ps[i].z);
                    float cut = feet - 0.05f * zl;
                    if (feet < float.MaxValue && cut - z0 > 0.04f * zl)
                    {
                        var back = to.inverse;
                        for (int i = 0; i < v.Length; i++)
                            if (ps[i].z < cut) { var q = ps[i]; q.z = cut + (q.z - cut) * 0.18f; v[i] = back.MultiplyPoint3x4(q); }
                        mesh.vertices = v; mesh.RecalculateBounds();
                    }
                }
                painted[key] = mesh;
            }
            smr.sharedMesh = mesh;
            return true;
        }

        /* ---------- Đuôi và càng bọ cạp ---------- */

        /// <summary>
        /// Bọ cạp dựng trên model nhện: đuôi năm đốt cong vòng lên lưng, ngòi nhọn màu C3 chĩa ra trước, hai càng to trước đầu.
        /// Một lưới cứng tô màu đỉnh trong không gian pivot (đo theo chiều dài thân), gắn vào xương bụng (không có thì gắn vào model).
        /// </summary>
        void Scorpion(Shader shader, Color c1, Color c2, Color c3)
        {
            var k = new MeshKit(); k.Frame(Vector3.zero, len, len, len);
            var dark = Color.Lerp(c1, c2, 0.45f);
            Vector3[] tail = { new Vector3(0, 0.2f, -0.3f), new Vector3(0, 0.36f, -0.47f), new Vector3(0, 0.58f, -0.52f), new Vector3(0, 0.8f, -0.44f), new Vector3(0, 0.92f, -0.27f) };
            for (int i = 0; i + 1 < tail.Length; i++) k.Rod(tail[i], tail[i + 1], 0.075f - 0.008f * i, 6, i % 2 == 0 ? c1 : dark);
            k.Cone(tail[tail.Length - 1], new Vector3(0, 0.74f, -0.04f), 0.06f, 6, c3);
            for (int s = -1; s <= 1; s += 2)
            {
                var a = new Vector3(s * 0.13f, 0.14f, 0.3f); var e = new Vector3(s * 0.3f, 0.16f, 0.52f); var tip = new Vector3(s * 0.2f, 0.15f, 0.82f);
                k.Rod(a, e, 0.04f, 5, dark);
                k.Cone(e, tip, 0.085f, 6, c1);
                k.Cone(e + new Vector3(-s * 0.05f, 0, 0.04f), tip + new Vector3(-s * 0.1f, 0, -0.04f), 0.045f, 5, c3);
            }
            var mesh = k.Build("bo-cap"); if (mesh == null) return;
            owned.Add(mesh);
            var mat = new Material(shader) { name = "toon bo-cap" }; Quality.Toon(mat);
            mat.SetFloat("_Outfit", 1); mat.SetFloat("_Cull", 0); mat.SetColor("_BaseColor", Color.white);
            mats.Add(mat); owned.Add(mat);
            Transform bone = null;
            foreach (var t in model.GetComponentsInChildren<Transform>(true))
            {
                var n = t.name.ToLowerInvariant();
                if (n == "abdomen" || n == "body" || n == "thorax") { bone = t; if (n == "abdomen") break; }
            }
            var go = new GameObject("bo-cap");
            go.transform.SetParent(pivot, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = mat;
            mr.shadowCastingMode = ShadowCastingMode.Off; mr.receiveShadows = false;
            mr.lightProbeUsage = LightProbeUsage.Off; mr.reflectionProbeUsage = ReflectionProbeUsage.Off;
            go.transform.SetParent(bone != null ? bone : model, true);
        }

        /* ---------- Nanh heo rừng ---------- */

        static Mesh cone;

        /// <summary>Nón tròn 8 cạnh, đáy tâm ở gốc, đỉnh ở +Y (cao 1, bán kính đáy 0,5)</summary>
        static Mesh Cone()
        {
            if (cone != null) return cone;
            const int N = 8;
            var v = new Vector3[N * 2 + 1]; var nm = new Vector3[v.Length]; var tri = new int[N * 3];
            for (int i = 0; i < N; i++)
            {
                float a = i * Mathf.PI * 2 / N; var d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
                v[i] = d * 0.5f; nm[i] = (d + Vector3.up * 0.5f).normalized;
                v[N + i] = Vector3.up; nm[N + i] = nm[i];
            }
            for (int i = 0; i < N; i++) { int j = (i + 1) % N; tri[i * 3] = i; tri[i * 3 + 1] = N + i; tri[i * 3 + 2] = j; }
            v[N * 2] = Vector3.zero; nm[N * 2] = Vector3.down;
            cone = new Mesh { name = "nanh", vertices = v, normals = nm, triangles = tri };
            cone.RecalculateBounds();
            return cone;
        }

        /// <summary>
        /// Hai nanh trắng ở hai bên mõm, chĩa lên và ra trước, gắn vào xương đầu: đo hộp bao các đỉnh thuộc xương đầu ở tư thế gốc
        /// (lưới bật Read/Write) để đặt theo mõm thật; thiếu xương đầu hay lưới không đọc được thì bỏ qua.
        /// </summary>
        void Tusks(Shader shader, Color ivory)
        {
            Transform head = null;
            foreach (var t in model.GetComponentsInChildren<Transform>(true))
            {
                var n = t.name.ToLowerInvariant();
                if (n.Contains("head") && !n.EndsWith("_end", StringComparison.Ordinal)) { head = t; break; }
            }
            if (head == null) return;
            bool any = false; var hb = new Bounds();
            foreach (var smr in model.GetComponentsInChildren<SkinnedMeshRenderer>(false))
            {
                var m = smr.sharedMesh; if (m == null || !m.isReadable) continue;
                var bones = smr.bones; var bp = m.bindposes; var bw = m.boneWeights; var v = m.vertices;
                if (bw.Length != v.Length || bp.Length != bones.Length) continue;
                for (int i = 0; i < v.Length; i++)
                {
                    var w = bw[i]; int bi = w.boneIndex0; float wm = w.weight0;
                    if (w.weight1 > wm) { bi = w.boneIndex1; wm = w.weight1; }
                    if (w.weight2 > wm) { bi = w.boneIndex2; wm = w.weight2; }
                    if (w.weight3 > wm) bi = w.boneIndex3;
                    if (bi < 0 || bi >= bones.Length || bones[bi] == null || !bones[bi].IsChildOf(head)) continue;
                    var p = pivot.InverseTransformPoint((bones[bi].localToWorldMatrix * bp[bi]).MultiplyPoint3x4(v[i]));
                    if (!any) { hb = new Bounds(p, Vector3.zero); any = true; } else hb.Encapsulate(p);
                }
            }
            if (!any) return;
            var mat = new Material(shader) { name = "toon nanh" }; Quality.Toon(mat);
            mat.SetColor("_BaseColor", ivory); mats.Add(mat); owned.Add(mat);
            float hh = hb.size.y, sz = Mathf.Max(hb.size.x, hb.size.y);
            for (int s = -1; s <= 1; s += 2)
            {
                var go = new GameObject("nanh");
                go.transform.SetParent(pivot, false);
                go.AddComponent<MeshFilter>().sharedMesh = Cone();
                var mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = mat;
                mr.shadowCastingMode = ShadowCastingMode.Off; mr.receiveShadows = false;
                var basePos = new Vector3(hb.center.x + s * 0.28f * hb.size.x, hb.min.y + 0.32f * hh, hb.max.z - 0.14f * hb.size.z);
                var dir = new Vector3(s * 0.3f, 0.85f, 0.45f).normalized;
                go.transform.localPosition = basePos;
                go.transform.localRotation = Quaternion.FromToRotation(Vector3.up, dir);
                go.transform.localScale = new Vector3(0.12f * sz, 0.42f * sz, 0.12f * sz);
                go.transform.SetParent(head, true);
            }
        }

        /* ---------- Động tác ---------- */

        static string Short(string n) { int k = n.LastIndexOf('|'); return k >= 0 ? n.Substring(k + 1) : n; }

        void BuildGraph(AnimationClip[] clips)
        {
            var pick = new Dictionary<string, AnimationClip>();
            foreach (var (role, keys, skip) in ROLES)
            {
                AnimationClip best = null; int bestLen = int.MaxValue;
                foreach (var c in clips)
                {
                    if (c == null) continue;
                    var n = Short(c.name).ToLowerInvariant(); bool ok = false;
                    foreach (var k in keys) if (n.Contains(k)) { ok = true; break; }
                    foreach (var k in skip) if (n.Contains(k)) { ok = false; break; }
                    if (ok && n.Length < bestLen) { best = c; bestLen = n.Length; }
                }
                if (best != null) pick[role] = best;
            }
            // Thiếu clip thì mượn: chạy ↔ đi, đánh ← nhảy; tung chiêu dùng clip đánh, trúng đòn hai kiểu cùng một clip
            if (!pick.ContainsKey("chay") && pick.TryGetValue("di", out var w)) pick["chay"] = w;
            if (!pick.ContainsKey("di") && pick.TryGetValue("chay", out var r)) pick["di"] = r;
            if (!pick.ContainsKey("chem") && pick.TryGetValue("nhay", out var j)) pick["chem"] = j;
            if (pick.TryGetValue("chem", out var a)) pick["phong"] = a;
            if (pick.TryGetValue("trung_1", out var hr)) pick["trung_2"] = hr;
            pick.Remove("nhay");
            if (pick.Count == 0) return;

            animator.runtimeAnimatorController = null;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            graph = PlayableGraph.Create(name);
            graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
            var output = AnimationPlayableOutput.Create(graph, name, animator);
            mixer = AnimationMixerPlayable.Create(graph, pick.Count);
            int i = 0;
            foreach (var kv in pick)
            {
                var p = AnimationClipPlayable.Create(graph, kv.Value);
                graph.Connect(p, 0, mixer, i);
                mixer.SetInputWeight(i, 0);
                inputs.Add(p); roleIndex[kv.Key] = i; roleLen[kv.Key] = kv.Value.length;
                i++;
            }
            weights = new float[pick.Count];
            output.SetSourcePlayable(mixer);
            graph.Play();
        }

        /// <summary>Đưa clip của vai lên, hòa trộn FADE giây; vai không có clip thì về đứng</summary>
        public void Animate(float dt, string role, float rate, bool restart)
        {
            if (!graph.IsValid() || inputs.Count == 0) return;
            if (role == null || !roleIndex.TryGetValue(role, out int k)) k = roleIndex.TryGetValue("dung", out int d) ? d : 0;
            if (restart || (k != cur && weights[k] < 0.01f)) { inputs[k].SetTime(0); inputs[k].SetDone(false); }
            cur = k;
            inputs[k].SetSpeed(rate);
            float step = dt / FADE, sum = 0;
            for (int i = 0; i < weights.Length; i++) { weights[i] = Mathf.MoveTowards(weights[i], i == k ? 1 : 0, step); sum += weights[i]; }
            if (sum < 1e-4f) { weights[k] = 1; sum = 1; }
            for (int i = 0; i < weights.Length; i++) mixer.SetInputWeight(i, weights[i] / sum);
            graph.Evaluate(dt);
        }

        public void ResetMotion()
        {
            Pose(0, 0, 0);
            if (!graph.IsValid()) return;
            for (int i = 0; i < weights.Length; i++) { weights[i] = 0; mixer.SetInputWeight(i, 0); }
            cur = -1;
        }

        /// <summary>
        /// Động tác dựng bằng code chồng lên clip: bob (phần chiều cao) nhún lên, lunge (phần chiều dài) lao tới trước và chúi mõm,
        /// fall (0 đến 1) ngã nghiêng sang bên, nâng lên cho thân không chìm dưới đất.
        /// </summary>
        public void Pose(float bob, float lunge, float fall)
        {
            float roll = fall * 90;
            pivot.localPosition = new Vector3(0, bob * h + halfW * Mathf.Sin(roll * Mathf.Deg2Rad), lunge * len);
            pivot.localRotation = Quaternion.AngleAxis(roll, Vector3.forward) * Quaternion.AngleAxis(10 * lunge, Vector3.right);
        }

        /* ---------- Đặt, màu ---------- */

        public void Place(Vector2 pos, float yaw)
        {
            var w = Iso.W(pos.x, pos.y); w.z = Iso.Depth(pos.x, pos.y);
            transform.position = w;
            transform.rotation = Iso.Tilt * Quaternion.AngleAxis(yaw, Vector3.up);
            sorting.sortingOrder = Iso.Order(pos.x, pos.y, 1);
        }

        public void SetSize(float k)
        {
            if (Mathf.Abs(k - sizeNow) < 1e-4f) return;
            sizeNow = k; transform.localScale = Vector3.one * (baseScale * k);
        }

        public void SetRim(Color c, float k)
        {
            foreach (var m in mats) { m.SetColor("_RimColor", c); m.SetFloat("_RimStrength", k); }
        }

        public void SetFlash(float v)
        {
            if (v == flashShown) return;
            flashShown = v; foreach (var m in mats) m.SetFloat("_Flash", v);
        }

        /// <summary>Lấp lánh của boss, tinh anh (LacKiemToon _Shimmer; 0 tắt)</summary>
        public void SetShimmer(float v)
        {
            if (v == shimmerShown) return;
            shimmerShown = v; foreach (var m in mats) m.SetFloat("_Shimmer", v);
        }

        void OnDestroy()
        {
            if (graph.IsValid()) graph.Destroy();
            foreach (var o in owned) if (o != null) Destroy(o);
        }
    }
}
