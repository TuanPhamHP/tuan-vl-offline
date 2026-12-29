using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Sim;
using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Bộ hiệu ứng Lôi dùng lại được (chủ dự án 28/12/2026, bản yêu cầu "Phóng chiêu, Kích nổ, Lan tỏa AoE"; lượt này chỉ gắn cho Dương Gia
    /// Toái Kim Tiễn jx741, mọi đạn có SkillDef.Blast). Thông số ở LightningFxSettings (Resources/LightningFxSettings.asset, sửa trên Inspector).
    /// - Giai đoạn 1, phóng: sét LineRenderer hai lớp (lõi trắng chuyển vàng mảnh, hào quang xanh tím rộng; cộng sáng) chạy dọc mũi tên đang
    ///   bay, hình gấp khúc dựng bằng chia đôi trung điểm (Midpoint Displacement) và dựng lại mỗi boltRefresh giây nên sét giật liên tục; quầng
    ///   sáng ở đầu mũi tên và vệt sáng hắt xuống đất ngay dưới mũi tên (thấy rõ mũi tên bay cao hơn mặt đất).
    /// - Giai đoạn 2, kích nổ: chớp lóe ở độ cao flashHeight trên chân mục tiêu (tách khỏi mặt đất), quầng xanh tím, vệt sao chớp, tia sét giáng
    ///   từ chỗ chớp xuống đất, tia lửa (Particle System dùng chung, Stretched Billboard, dưới 50 hạt mỗi vụ nổ), rung màn hình 0,12 giây.
    /// - Giai đoạn 3, lan tỏa: vòng xung kích méo viền theo nhiễu (shader LacKiemLightningRing), 3 tới 5 nhánh sét giật trên đất trong bán kính nổ
    ///   (có nhánh phụ), vệt sáng trên đất giảm dần, vết cháy xém mờ hẳn sau scorchLife giây, than hồng trong vết cháy.
    /// Ánh sáng [Đ]: dự án không có shader nào đọc Light 2D (nền LacKiemGround, sprite map JX2 Sprite-Unlit, model LacKiemToon đều không lấy mẫu
    /// đèn 2D), và thêm Light 2D vào Renderer 2D khi không có Global Light làm mọi sprite Lit tối đi, nên "đèn" ở đây là vệt sáng cộng trên đất
    /// (glow decal) cường độ giảm theo vòng đời, có trần maxLights. Bloom [Đ]: không có Volume hậu kỳ, nên lõi đẩy màu quá 1 (_Boost) để vàng
    /// cháy thành trắng, cộng lớp quầng mềm.
    /// Pool [Đ]: game dựng hình bằng code (không prefab); mọi tia (cặp LineRenderer), tấm tứ giác, vụ nổ, mũi tên lấy từ kho và trả về kho,
    /// tia lửa là Emit vào một Particle System luôn chạy; không Instantiate, Destroy theo đòn. Chạy sau Jx2FxView (DefaultExecutionOrder) để
    /// đọc đúng chỗ mũi tên JX2 của khung này. Chỉ đọc state và sự kiện.
    /// </summary>
    [DefaultExecutionOrder(100)]
    public sealed partial class LightningFx : MonoBehaviour
    {
        public static LightningFx Create(Transform parent)
        {
            var go = new GameObject("LightningFx"); go.transform.SetParent(parent, false);
            return go.AddComponent<LightningFx>();
        }

        static LightningFxSettings S => LightningFxSettings.Get();

        /// <summary>
        /// Chiêu có đạn nổ do bộ này vẽ và đã bỏ hình tan gốc JX2 (sao tím) ở chỗ nổ (Jx2FxView hỏi trước khi phát hiệu ứng tan); giữ lại khi
        /// keepJx2Vanish bật
        /// </summary>
        public static bool OwnsVanish(string skill)
        {
            // Lưu Quang Tuyệt Ảnh Tiễn: kim kiếm khí có hình trúng, tan riêng (LightningFx.LuuQuang.cs)
            if (skill == LUUQUANG) return !LQ.keepJx2Fly;
            if (skill == null || S.keepJx2Vanish) return false;
            var sd = LacKiem.Data.Skills.SKILL[skill];
            return sd != null && sd.Blast > 0;
        }

        Game game; float al;
        readonly System.Random rng = new System.Random(741);
        float R01() => (float)rng.NextDouble();
        float Rs(float a) => (R01() * 2 - 1) * a;

        /// <summary>SkillFx.Draw gọi mỗi khung: Game đang vẽ và phần nội suy giữa hai nhịp sim (cho đạn khi không có hình bay JX2)</summary>
        public void Frame(Game g, float alpha) { game = g; al = alpha; }

        /* ---------- Vật liệu, texture, lưới (dựng một lần, dùng chung) ---------- */

        static Material matAdd, matAlpha, matRing, matSpark;
        static Texture2D texCore, texGlow, texDot, texFlare, texStreak, texSpark, texScorch, texEmber;
        static Mesh quad;
        MaterialPropertyBlock mpb;
        static readonly int MAIN = Shader.PropertyToID("_MainTex"), TINT = Shader.PropertyToID("_Tint"), BOOST = Shader.PropertyToID("_Boost"), OCCL = Shader.PropertyToID("_Occl");
        static readonly int RADIUS = Shader.PropertyToID("_Radius"), WIDTH = Shader.PropertyToID("_Width"), NOISE = Shader.PropertyToID("_Noise"),
            FREQ = Shader.PropertyToID("_Freq"), SEED = Shader.PropertyToID("_Seed"), PHASE = Shader.PropertyToID("_Phase"), ALPHA = Shader.PropertyToID("_Alpha"),
            FILL = Shader.PropertyToID("_Fill"), CRACKLE = Shader.PropertyToID("_Crackle"), CIN = Shader.PropertyToID("_ColorIn"), COUT = Shader.PropertyToID("_ColorOut");
        static readonly AnimationCurve TAPER = new AnimationCurve(new Keyframe(0, 1), new Keyframe(1, 0.3f));
        static readonly AnimationCurve TAPER_GLOW = new AnimationCurve(new Keyframe(0, 1), new Keyframe(1, 0.55f));
        readonly Gradient gCore = new Gradient(), gGlow = new Gradient();

        bool Ready()
        {
            if (mpb == null) mpb = new MaterialPropertyBlock();
            if (matAdd != null) return true;
            var sh = Resources.Load<Shader>("LacKiemLightning") ?? Shader.Find("LacKiem/Lightning");
            var shr = Resources.Load<Shader>("LacKiemLightningRing") ?? Shader.Find("LacKiem/LightningRing");
            if (sh == null || shr == null) return false;
            matAdd = new Material(sh) { name = "loi add" };
            // Cộng sáng nhân trước alpha: _Occl = 0 như Blend One One, lớn hơn thì nền dưới quầng tối đi cho quầng giữ màu trên nền sáng
            matAdd.SetFloat("_Add", 1); matAdd.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.One); matAdd.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            matAdd.SetFloat("_ZTest", (float)UnityEngine.Rendering.CompareFunction.LessEqual);
            matAlpha = new Material(sh) { name = "loi alpha" };
            matAlpha.SetFloat("_Add", 0); matAlpha.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha); matAlpha.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            matAlpha.SetFloat("_ZTest", (float)UnityEngine.Rendering.CompareFunction.LessEqual);
            matRing = new Material(shr) { name = "loi vong" };
            MakeTextures();
            matSpark = new Material(matAdd) { name = "loi tia lua" }; matSpark.mainTexture = texSpark; matSpark.SetFloat("_Boost", 1.8f);
            // Mũi kiếm khí (LightningFx.Ki.cs, Liên Xạ Thuật)
            KiTextures();
            return true;
        }

        /// <summary>Tứ giác −1..1 nằm trong mặt XY, màu đỉnh trắng (shader nhân màu đỉnh)</summary>
        static Mesh Quad()
        {
            if (quad != null) return quad;
            quad = new Mesh { name = "loi quad" };
            quad.vertices = new[] { new Vector3(-1, 1, 0), new Vector3(1, 1, 0), new Vector3(-1, -1, 0), new Vector3(1, -1, 0) };
            quad.uv = new[] { new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, 0), new Vector2(1, 0) };
            quad.colors = new[] { Color.white, Color.white, Color.white, Color.white };
            quad.triangles = new[] { 0, 1, 2, 2, 1, 3 };
            quad.bounds = new Bounds(Vector3.zero, Vector3.one * 4);
            return quad;
        }

        static float Smooth(float a, float b, float x) { float t = Mathf.Clamp01((x - a) / (b - a)); return t * t * (3 - 2 * t); }
        /// <summary>Nhiễu giá trị trơn, tất định (texture dựng bằng code)</summary>
        static float VN(float x, float y)
        {
            int xi = Mathf.FloorToInt(x), yi = Mathf.FloorToInt(y); float fx = x - xi, fy = y - yi;
            float h(int i, int j) { uint n = (uint)(i * 374761393 + j * 668265263); n = (n ^ (n >> 13)) * 1274126177u; return (n & 0xffff) / 65535f; }
            float sx = fx * fx * (3 - 2 * fx), sy = fy * fy * (3 - 2 * fy);
            return Mathf.Lerp(Mathf.Lerp(h(xi, yi), h(xi + 1, yi), sx), Mathf.Lerp(h(xi, yi + 1), h(xi + 1, yi + 1), sx), sy);
        }

        delegate void Px(float x, float y, out float a, out float lum);
        static Texture2D Make(string name, int w, int h, Px f)
        {
            var px = new Color32[w * h];
            for (int j = 0; j < h; j++)
                for (int i = 0; i < w; i++)
                {
                    f((i + 0.5f) / w * 2 - 1, (j + 0.5f) / h * 2 - 1, out float a, out float lum);
                    byte l = (byte)(Mathf.Clamp01(lum) * 255);
                    px[j * w + i] = new Color32(l, l, l, (byte)(Mathf.Clamp01(a) * 255));
                }
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false) { name = "loi-" + name, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            t.SetPixels32(px); t.Apply(false, true);
            return t;
        }

        /// <summary>
        /// Texture trắng xám dựng bằng code (màu do màu đỉnh và _Tint): lõi sét (dải hẹp theo bề ngang LineRenderer, v), hào quang (dải rộng mềm),
        /// quầng tròn, chớp (lõi chói, ba tầng quầng), vệt sao, tia lửa, vết cháy (mảng loang mép nhiễu, vệt muội tỏa tia, hạt sần), than hồng
        /// (đường nứt sáng theo nhiễu gờ, tắt dần ra mép)
        /// </summary>
        static void MakeTextures()
        {
            texCore = Make("loi", 4, 64, (float x, float y, out float a, out float l) => { float v = Mathf.Abs(y); a = Mathf.Exp(-(v / 0.3f) * (v / 0.3f)) + 0.22f * Mathf.Exp(-(v / 0.75f) * (v / 0.75f)); l = 1; });
            texGlow = Make("hao-quang", 4, 64, (float x, float y, out float a, out float l) => { float v = Mathf.Abs(y); a = Mathf.Exp(-v * v * 4.2f) * (1 - Smooth(0.85f, 1, v)); l = 1; });
            texDot = Make("quang", 64, 64, (float x, float y, out float a, out float l) => { float d = Mathf.Sqrt(x * x + y * y); a = Mathf.Exp(-d * d * 4.5f) * (1 - Smooth(0.8f, 1, d)); l = 1; });
            texFlare = Make("chop", 128, 128, (float x, float y, out float a, out float l) =>
            {
                float d = Mathf.Sqrt(x * x + y * y);
                a = (Mathf.Exp(-d * d * 60) + 0.55f * Mathf.Exp(-d * d * 12) + 0.2f * Mathf.Exp(-d * d * 3)) * (1 - Smooth(0.85f, 1, d)); l = 1;
            });
            texStreak = Make("vet-sao", 128, 16, (float x, float y, out float a, out float l) => { a = Mathf.Exp(-(y / 0.3f) * (y / 0.3f)) * Mathf.Pow(Mathf.Max(0, 1 - Mathf.Abs(x)), 1.6f); l = 1; });
            texSpark = Make("tia-lua", 32, 32, (float x, float y, out float a, out float l) => { float d = Mathf.Sqrt(x * x + y * y); a = (Mathf.Exp(-d * d * 7) + 0.6f * Mathf.Exp(-d * d * 30)) * (1 - Smooth(0.8f, 1, d)); l = 1; });
            texScorch = Make("chay-xem", 128, 128, (float x, float y, out float a, out float l) =>
            {
                // Mảng cháy đậm ở giữa, mép loang theo nhiễu, vệt muội tỏa tia ra ngoài, hạt sần
                float d = Mathf.Sqrt(x * x + y * y), cx = d > 1e-4f ? x / d : 1, cy = d > 1e-4f ? y / d : 0;
                float n = VN(cx * 2.6f + 5, cy * 2.6f + 5) * 0.6f + VN(cx * 7 + 11, cy * 7 + 3) * 0.4f;
                float edge = 0.42f + 0.3f * n;
                float blot = 1 - Smooth(edge * 0.55f, edge, d);
                float rn = VN(cx * 11 + 31, cy * 11 + 17) * 0.7f + VN(cx * 23 + 5, cy * 23 + 41) * 0.3f;
                float rays = Smooth(0.45f, 0.8f, rn) * (1 - Smooth(0.2f, 0.95f, d));
                float grain = VN(x * 14 + 3, y * 14 + 9) * 0.6f + VN(x * 31, y * 31) * 0.4f;
                a = Mathf.Clamp01(Mathf.Max(blot, rays * 0.85f) * (0.72f + 0.28f * grain)) * (1 - Smooth(0.9f, 1, d)); l = 0.6f + 0.4f * grain;
            });
            texEmber = Make("than-hong", 128, 128, (float x, float y, out float a, out float l) =>
            {
                // Vết nứt nóng đỏ tỏa từ tâm: 9 đường gấp khúc theo bán kính (lệch góc theo nhiễu của bán kính), mảnh dần và tắt ra ngoài; lõi
                // than ở tâm
                float d = Mathf.Sqrt(x * x + y * y), th = Mathf.Atan2(y, x);
                float best = 0;
                for (int k = 0; k < 9; k++)
                {
                    float len = 0.45f + 0.4f * VN(k * 7.3f, 1.7f), a0 = k * Mathf.PI * 2 / 9 + (VN(k * 3.1f, 9.2f) - 0.5f) * 0.6f;
                    float wob = (VN(d * 9 + k * 5.7f, k * 1.3f) - 0.5f) * 0.55f + (VN(d * 23 + k * 2.1f, 4.4f) - 0.5f) * 0.2f;
                    float da = Mathf.DeltaAngle(th * Mathf.Rad2Deg, (a0 + wob) * Mathf.Rad2Deg) * Mathf.Deg2Rad;
                    float perp = Mathf.Abs(da) * d, wdt = 0.012f + 0.02f * (1 - d / len);
                    float v = Mathf.Exp(-(perp / wdt) * (perp / wdt)) * (1 - Smooth(len * 0.6f, len, d)) * Smooth(0.03f, 0.08f, d);
                    if (v > best) best = v;
                }
                a = best * 0.95f + 0.7f * Mathf.Exp(-d * d * 40); l = 1;
            });
        }

        static void Off(Renderer r) { r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; r.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off; r.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off; }

        /// <summary>Đặt texture, màu nhân, độ đẩy sáng, độ làm tối nền (occl, chỉ vật liệu cộng sáng) và thứ tự vẽ; a gần 0 thì tắt hẳn</summary>
        void Tint(Renderer r, Texture tex, Color c, float a, float boost, int order, float occl = 0)
        {
            bool on = a > 0.003f;
            if (r.enabled != on) r.enabled = on;
            if (!on) return;
            c.a *= a; mpb.Clear(); mpb.SetTexture(MAIN, tex); mpb.SetColor(TINT, c); mpb.SetFloat(BOOST, boost); mpb.SetFloat(OCCL, occl);
            r.SetPropertyBlock(mpb); r.sortingOrder = order;
        }

        /* ---------- Kho tia sét (cặp LineRenderer lõi, hào quang) ---------- */

        /// <summary>Một tia: gốc đặt ở chỗ neo, xoay Iso.Tilt (điểm tính trong không gian nghiêng: x theo +x sim, z theo −y sim, y đứng)</summary>
        sealed class Bolt { public Transform T; public LineRenderer Core, Glow; public readonly Vector3[] Local = new Vector3[65]; public int N; public float Flick = 1; public bool Blank; }
        readonly Stack<Bolt> boltFree = new Stack<Bolt>();

        LineRenderer Line(Transform parent, string name)
        {
            var go = new GameObject(name) { layer = gameObject.layer }; go.transform.SetParent(parent, false);
            var lr = go.AddComponent<LineRenderer>();
            lr.useWorldSpace = false; lr.alignment = LineAlignment.View; lr.textureMode = LineTextureMode.Stretch;
            lr.numCornerVertices = 0; lr.numCapVertices = 0; lr.sharedMaterial = matAdd; lr.generateLightingData = false; lr.positionCount = 0;
            Off(lr);
            return lr;
        }

        Bolt TakeBolt(float coreW, float glowW)
        {
            Bolt b;
            if (boltFree.Count > 0) { b = boltFree.Pop(); b.T.gameObject.SetActive(true); }
            else
            {
                var go = new GameObject("set") { layer = gameObject.layer }; go.transform.SetParent(transform, false);
                b = new Bolt { T = go.transform };
                b.Glow = Line(b.T, "hao-quang"); b.Core = Line(b.T, "loi");
                b.Core.widthCurve = TAPER; b.Glow.widthCurve = TAPER_GLOW;
            }
            b.Core.colorGradient = gCore; b.Glow.colorGradient = gGlow;
            b.Core.widthMultiplier = coreW; b.Glow.widthMultiplier = glowW;
            b.N = 0; b.Core.positionCount = 0; b.Glow.positionCount = 0; b.Flick = 1; b.Blank = false;
            return b;
        }
        void FreeBolt(ref Bolt b) { if (b == null) return; b.T.gameObject.SetActive(false); boltFree.Push(b); b = null; }

        /// <summary>Màu dọc tia theo thông số (gọi khi mỗi vụ nổ, mũi tên mới lấy tia, để sửa trên Inspector lúc chạy vẫn ăn)</summary>
        void Grads()
        {
            var s = S;
            gCore.SetKeys(new[] { new GradientColorKey(s.coreColor, 0), new GradientColorKey(Color.Lerp(s.coreColor, s.coreTipColor, 0.55f), 0.3f), new GradientColorKey(s.coreTipColor, 1) },
                          new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(0.9f, 0.6f), new GradientAlphaKey(0.45f, 1) });
            gGlow.SetKeys(new[] { new GradientColorKey(Color.Lerp(s.glowColor, Color.white, 0.15f), 0), new GradientColorKey(s.glowColor, 1) },
                          new[] { new GradientAlphaKey(0.85f, 0), new GradientAlphaKey(0.35f, 1) });
        }

        const int ENV_EVEN = 0, ENV_TIP = 1;
        /// <summary>
        /// Midpoint Displacement: đường sét từ a tới b (không gian nghiêng) ghi vào p, chia đôi depth lần (2^depth + 1 điểm); mỗi lần chia, trung
        /// điểm của từng đoạn lệch ngẫu nhiên theo pA, pB trong biên độ hiện tại, rồi biên độ nhân rough. ENV_TIP: biên độ nhỏ gần a (đầu mũi tên
        /// gọn, đuôi tỏa); ENV_EVEN: đều. Trả số điểm
        /// </summary>
        int Midpoint(Vector3[] p, Vector3 a, Vector3 b, int depth, float amp, float rough, Vector3 pA, Vector3 pB, int env)
        {
            depth = Mathf.Clamp(depth, 1, 6); int last = 1 << depth;
            p[0] = a; p[last] = b;
            float d = amp;
            for (int step = last; step > 1; step >>= 1)
            {
                int half = step >> 1;
                for (int i = half; i < last; i += step)
                {
                    float e = env == ENV_TIP ? Mathf.Lerp(0.12f, 1f, i / (float)last) : 1f;
                    p[i] = (p[i - half] + p[i + half]) * 0.5f + pA * (Rs(d) * e) + pB * (Rs(d) * e);
                }
                d *= rough;
            }
            return last + 1;
        }

        static void Apply(Bolt b)
        {
            // SetPositions bỏ qua các điểm có chỉ số từ positionCount trở lên, nên đưa nguyên mảng 65 điểm
            b.Core.positionCount = b.N; b.Core.SetPositions(b.Local);
            b.Glow.positionCount = b.N; b.Glow.SetPositions(b.Local);
        }

        void ShowBolt(Bolt b, float a, int order)
        {
            var s = S; float k = b.Blank ? 0 : a * b.Flick;
            Tint(b.Glow, texGlow, Color.white, k, s.glowBoost, order, s.glowDarken);
            Tint(b.Core, texCore, Color.white, k, s.coreBoost, order + 1);
        }

        /* ---------- Kho tấm tứ giác (quầng, chớp, vòng, vệt sáng, vết cháy) ---------- */

        sealed class Tile { public Transform T; public MeshRenderer R; }
        readonly Stack<Tile> tileFree = new Stack<Tile>();

        Tile TakeTile(Material m)
        {
            Tile t;
            if (tileFree.Count > 0) { t = tileFree.Pop(); t.T.gameObject.SetActive(true); }
            else
            {
                var go = new GameObject("tam") { layer = gameObject.layer }; go.transform.SetParent(transform, false);
                go.AddComponent<MeshFilter>().sharedMesh = Quad();
                t = new Tile { T = go.transform, R = go.AddComponent<MeshRenderer>() };
                Off(t.R);
            }
            t.R.sharedMaterial = m; t.R.enabled = false;
            return t;
        }
        void FreeTile(ref Tile t) { if (t == null) return; t.T.gameObject.SetActive(false); tileFree.Push(t); t = null; }

        /// <summary>Tấm quay về máy quay (máy quay trực giao nhìn theo +z), cỡ đường kính size, quay ang độ, kéo sx, sy</summary>
        static void Bill(Tile t, Vector3 at, float size, float ang = 0, float sx = 1, float sy = 1)
        {
            t.T.SetPositionAndRotation(at, Quaternion.Euler(0, 0, ang)); t.T.localScale = new Vector3(size * sx * 0.5f, size * sy * 0.5f, 1);
        }
        /// <summary>
        /// Tấm nằm trên đất ở tâm center (thế giới, z theo Iso.Depth), bán kính radius (đơn vị không gian nghiêng), xoay spin độ quanh trục đứng
        /// (0 là trục dài theo +x sim, góc tăng theo hướng sim như Math.Atan2(vy, vx)), kéo sx theo trục đó, sy theo trục ngang
        /// </summary>
        static void Flat(Tile t, Vector3 center, float radius, float spin = 0, float sx = 1, float sy = 1)
        {
            t.T.SetPositionAndRotation(center + Iso.Tilt * (Vector3.up * 0.002f), Iso.Tilt * Quaternion.AngleAxis(spin, Vector3.up) * Quaternion.AngleAxis(90, Vector3.right));
            t.T.localScale = new Vector3(radius * sx, radius * sy, 1);
        }

        /* ---------- Tia lửa: một Particle System dùng chung ---------- */

        ParticleSystem sparks;
        ParticleSystem Sparks()
        {
            var s = S;
            if (sparks == null)
            {
                var go = new GameObject("loi-tia-lua") { layer = gameObject.layer }; go.transform.SetParent(transform, false);
                sparks = go.AddComponent<ParticleSystem>();
                sparks.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                var main = sparks.main;
                main.loop = true; main.playOnAwake = false; main.simulationSpace = ParticleSystemSimulationSpace.World; main.startSpeed = 0; main.startLifetime = 0.4f;
                main.scalingMode = ParticleSystemScalingMode.Shape;
                var em = sparks.emission; em.enabled = false;
                var sh = sparks.shape; sh.enabled = false;
                var col = sparks.colorOverLifetime; col.enabled = true;
                var gr = new Gradient();
                gr.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 0.35f), new GradientColorKey(new Color(1f, 0.5f, 0.18f), 1) },
                           new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(1, 0.5f), new GradientAlphaKey(0, 1) });
                col.color = gr;
                var sz = sparks.sizeOverLifetime; sz.enabled = true; sz.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, 1, 1, 0.3f));
                // Lực cản: tia lửa vọt ra nhanh rồi chậm lại, cong xuống theo trọng lực
                var lv = sparks.limitVelocityOverLifetime; lv.enabled = true; lv.limit = 1000; lv.drag = 1.8f; lv.multiplyDragByParticleSize = false; lv.multiplyDragByParticleVelocity = false;
                var r = go.GetComponent<ParticleSystemRenderer>();
                r.renderMode = ParticleSystemRenderMode.Stretch; r.lengthScale = 1.6f;
                r.sharedMaterial = matSpark; r.sortingOrder = FxParticles.ORDER + 2; Off(r);
                sparks.Play();
            }
            var m2 = sparks.main; m2.maxParticles = 48 * Mathf.Max(1, s.maxBlasts); m2.gravityModifier = s.sparkGravity;
            var rr = sparks.GetComponent<ParticleSystemRenderer>(); rr.velocityScale = s.sparkStretch;
            return sparks;
        }

        /* ---------- Chỗ đặt ---------- */

        static Vector3 GroundW(double x, double y) { var w = Iso.W(x, y); w.z = Iso.Depth(x, y); return w; }

        Hero3D hero; float heroLook;
        /// <summary>Tỉ lệ cm ra đơn vị thế giới theo cỡ nhân vật chính đang hiện (như Jx2FxView: thân JX2 dựng ở 0,01 đơn vị mỗi cm)</summary>
        float Unit()
        {
            if (hero == null && Time.unscaledTime >= heroLook) { hero = FindAnyObjectByType<Hero3D>(); heroLook = Time.unscaledTime + 1; }
            return (hero != null ? hero.transform.lossyScale.y : 0.62f) * 0.01f;
        }

        Camera cam;
        Camera Cam() { if (cam == null) cam = Camera.main; return cam; }
        bool OnScreen(Vector3 w, float margin)
        {
            var c = Cam(); if (c == null) return true;
            var v = c.WorldToViewportPoint(w);
            return v.x > -margin && v.x < 1 + margin && v.y > -margin && v.y < 1 + margin;
        }

        /// <summary>Số nguồn sáng giả đang bật (vệt sáng trên đất của mũi tên, của vụ nổ)</summary>
        int LightsOn()
        {
            int n = 0;
            foreach (var a in arrows.Values) if (a.Light != null) n++;
            foreach (var b in blasts) if (b.Light != null) n++;
            return n + KiLights();
        }

        /* ---------- Giai đoạn 1: sét bám mũi tên ---------- */

        sealed class Arrow
        {
            public readonly Bolt[] Strands = new Bolt[4]; public int NS; public Bolt Arc;
            public Tile Head, Halo, Light; public float Tick, Age; public bool Seen;
        }
        readonly Dictionary<double, Arrow> arrows = new Dictionary<double, Arrow>();
        readonly Stack<Arrow> arrowFree = new Stack<Arrow>();
        readonly List<double> arrowGone = new List<double>();

        Arrow NewArrow()
        {
            var s = S; float unit = Unit(); Grads();
            var a = arrowFree.Count > 0 ? arrowFree.Pop() : new Arrow();
            a.NS = Mathf.Clamp(s.arrowStrands, 1, a.Strands.Length);
            for (int k = 0; k < a.NS; k++) a.Strands[k] = TakeBolt(s.arrowCoreWidth * unit, s.arrowGlowWidth * unit);
            a.Arc = TakeBolt(s.arrowCoreWidth * 0.8f * unit, s.arrowGlowWidth * 0.6f * unit);
            a.Halo = TakeTile(matAdd); a.Head = TakeTile(matAdd);
            a.Light = LightsOn() < s.maxLights ? TakeTile(matAdd) : null;
            a.Tick = 1e3f; a.Age = 0;
            return a;
        }
        void FreeArrow(Arrow a)
        {
            for (int k = 0; k < a.NS; k++) FreeBolt(ref a.Strands[k]);
            FreeBolt(ref a.Arc); FreeTile(ref a.Head); FreeTile(ref a.Halo); FreeTile(ref a.Light);
            arrowFree.Push(a);
        }

        /// <summary>
        /// Chỗ mũi tên: gốc hình bay JX2 của đúng viên đạn (Jx2FxView, đã làm mượt), đầu mũi tên ở arrowFront cm trước gốc theo hướng bay; không
        /// có hình JX2 (tắt hiệu ứng JX2, gói chưa tải) thì theo đạn SkillFx vẽ thay: chỗ đạn nội suy giữa hai nhịp, cao 0,75 ô, mũi ở chỗ đạn
        /// </summary>
        void Anchor(Projectile pr, float unit, out Vector3 root, out Vector3 dir, out float front, out double gx, out double gy)
        {
            dir = new Vector3((float)pr.Vx, 0, -(float)pr.Vy); dir = dir.sqrMagnitude > 1e-8f ? dir.normalized : Vector3.right;
            if (Jx2FxView.FlyAt(pr.Id, out root, out gx, out gy)) { front = S.arrowFront * unit; return; }
            gx = pr.X + pr.Vx * App.DT * al; gy = pr.Y + pr.Vy * App.DT * al;
            root = GroundW(gx, gy) + Iso.Tilt * (Vector3.up * (0.75f * FxKit.U / Iso.UPRIGHT)); front = 0;
        }

        void Arrows(float dt)
        {
            foreach (var kv in arrows) kv.Value.Seen = false;
            var g = game; var s = S;
            if (g != null && g.Projs.Count > 0)
            {
                float unit = Unit();
                foreach (var pr in g.Projs)
                {
                    if (pr.Skill == null || pr.Delay > 0 || !(pr.Skill.Blast > 0)) continue;
                    Anchor(pr, unit, out var root, out var dir, out float front, out double gx, out double gy);
                    if (!arrows.TryGetValue(pr.Id, out var ar))
                    {
                        if (arrows.Count >= s.maxArrows || !OnScreen(root, 0.3f)) continue;
                        arrows[pr.Id] = ar = NewArrow();
                    }
                    ar.Seen = true; ar.Age += dt; ar.Tick += dt;
                    StepArrow(ar, s, unit, root, dir, front, gx, gy, Math.Atan2(pr.Vy, pr.Vx));
                }
            }
            arrowGone.Clear();
            foreach (var kv in arrows) if (!kv.Value.Seen) arrowGone.Add(kv.Key);
            foreach (var id in arrowGone) { FreeArrow(arrows[id]); arrows.Remove(id); }
        }

        void StepArrow(Arrow ar, LightningFxSettings s, float unit, Vector3 root, Vector3 dir, float front, double gx, double gy, double simDir)
        {
            int ord = Iso.Order(gx, gy, 11);
            var tip = dir * front;
            var pA = Vector3.Cross(dir, Vector3.up).normalized; var pB = Vector3.Cross(pA, dir).normalized;
            bool regen = ar.Tick >= Mathf.Max(0.01f, s.boltRefresh);
            if (regen) ar.Tick = 0;
            for (int k = 0; k < ar.NS; k++)
            {
                var b = ar.Strands[k];
                b.T.SetPositionAndRotation(root, Iso.Tilt);
                if (regen)
                {
                    // Tia chạy từ đầu mũi tên về sau, đuôi lệch ngẫu nhiên quanh đường bay; gần mũi gọn, càng về đuôi càng giật mạnh
                    float L = s.arrowTail * unit * Mathf.Lerp(0.55f, 1f, R01());
                    var end = tip - dir * L + pA * Rs(L * 0.14f) + pB * Rs(L * 0.1f);
                    b.N = Midpoint(b.Local, tip, end, s.boltDepth, L * s.arrowJitter, s.boltRoughness, pA, pB, ENV_TIP);
                    Apply(b); b.Flick = Mathf.Lerp(0.6f, 1f, R01());
                }
                ShowBolt(b, 1, ord + 2 * k);
            }
            // Sét nhỏ bò quanh đầu mũi tên
            {
                var b = ar.Arc; b.T.SetPositionAndRotation(root, Iso.Tilt);
                if (regen)
                {
                    float r = 16 * unit, L = s.arrowTail * 0.3f * unit; double t0 = R01() * Math.PI * 2, t1 = t0 + Math.PI * (0.6 + 0.8 * R01());
                    var a0 = tip - dir * (L * 0.15f) + (pA * (float)Math.Cos(t0) + pB * (float)Math.Sin(t0)) * r;
                    var a1 = tip - dir * L + (pA * (float)Math.Cos(t1) + pB * (float)Math.Sin(t1)) * r * 2;
                    b.N = Midpoint(b.Local, a0, a1, Mathf.Max(2, s.boltDepth - 2), L * 0.25f, s.boltRoughness, pA, pB, ENV_EVEN);
                    Apply(b); b.Flick = Mathf.Lerp(0.5f, 1f, R01()); b.Blank = R01() < 0.25f;
                }
                ShowBolt(b, 1, ord + 6);
            }
            // Quầng ở đầu mũi tên: lõi trắng vàng nhỏ, quầng xanh tím lớn, nhấp nháy theo sét
            var head = root + Iso.Tilt * tip + new Vector3(0, 0, -0.05f);
            float fl = ar.Strands[0].Flick;
            Bill(ar.Halo, head, s.arrowHeadGlow * unit * (0.9f + 0.2f * fl));
            Tint(ar.Halo.R, texDot, s.glowColor, 0.7f, s.glowBoost, ord + 8, s.glowDarken);
            Bill(ar.Head, head, s.arrowHeadGlow * 0.42f * unit * (0.85f + 0.3f * fl));
            Tint(ar.Head.R, texFlare, s.flashColor, 0.9f * fl, s.coreBoost, ord + 9);
            // Vệt sáng hắt xuống đất ngay dưới đầu mũi tên (thay Point Light 2D)
            if (ar.Light != null)
            {
                double f = front / Iso.GROUND, hx = gx + Math.Cos(simDir) * f, hy = gy + Math.Sin(simDir) * f;
                // Vệt sáng dài theo đường bay (mũi tên lao nhanh), tâm lùi về sau mũi một chút
                double back = s.arrowGroundLight * 0.5; hx -= Math.Cos(simDir) * back; hy -= Math.Sin(simDir) * back;
                Flat(ar.Light, GroundW(hx, hy), s.arrowGroundLight * Iso.GROUND * (0.9f + 0.15f * fl), (float)(simDir * Mathf.Rad2Deg), 1.7f, 0.85f);
                Tint(ar.Light.R, texDot, Color.Lerp(s.groundLightColor, s.flashColor, 0.55f), s.arrowGroundAlpha * Mathf.Min(1, ar.Age / 0.05f), 1, Iso.Order(hx - 1, hy - 1, 2));
            }
        }

        /* ---------- Giai đoạn 2, 3: vụ nổ ---------- */

        sealed class Boom
        {
            public double X, Y, Dir, R; public float Age, Tick, Seed, Spin, Rad, Life;
            /// <summary>Tâm trên đất, chỗ chớp (thế giới; chỗ chớp đẩy về phía máy quay để không bị thân mục tiêu che)</summary>
            public Vector3 Ground, Flash;
            public int Order, Top;
            public Tile Core, Halo, Ring, Light, Scorch, Ember; public readonly Tile[] Streaks = new Tile[8]; public int NStreak; public float StreakAng;
            public readonly Bolt[] Strikes = new Bolt[4]; public int NStrike;
            public readonly Bolt[] Grounds = new Bolt[8], Forks = new Bolt[8]; public readonly float[] Ang = new float[8], Len = new float[8]; public int NGround;
        }
        readonly List<Boom> blasts = new List<Boom>();
        readonly Stack<Boom> blastFree = new Stack<Boom>();
        /// <summary>Đẩy chỗ chớp về phía máy quay (đơn vị thế giới theo z): thân mục tiêu ghi Z không che chớp</summary>
        const float FLASH_PUSH = 0.5f;

        /// <summary>
        /// Một vụ nổ ở (x, y) bán kính r ô sim (SkillDef.Blast), dir hướng bay của đạn. SkillFx gọi ngay khi nhận FxEvent "toaikim_no"
        /// (Game.ProjBlast), đạn của ai cũng vậy; ngoài khung nhìn xa thì bỏ
        /// </summary>
        public void Blast(double x, double y, double dir, double r, string color)
        {
            if (!Ready()) return;
            var s = S; float unit = Unit();
            var ground = GroundW(x, y);
            if (!OnScreen(ground, 0.35f)) return;
            while (blasts.Count >= Mathf.Max(1, s.maxBlasts)) { FreeBlast(blasts[0]); blasts.RemoveAt(0); }
            Grads();
            var b = blastFree.Count > 0 ? blastFree.Pop() : new Boom();
            b.X = x; b.Y = y; b.Dir = dir; b.R = Math.Max(0.5, r) * Mathf.Max(0.1f, s.aoeScale); b.Rad = (float)b.R * Iso.GROUND;
            b.Age = 0; b.Tick = 1e3f; b.Seed = R01() * 97; b.Spin = R01() * 360; b.StreakAng = R01() * 180;
            b.Ground = ground;
            b.Flash = ground + Iso.Tilt * (Vector3.up * (s.flashHeight * unit)) + new Vector3(0, 0, -FLASH_PUSH);
            b.Order = Iso.Order(x - b.R, y - b.R, 0); b.Top = Iso.Order(x, y, 40);
            b.Life = Mathf.Max(s.scorchLife, s.ringLife, s.groundBoltLife, s.groundLightLife, s.emberLife, s.haloLife, s.flashLife, s.strikeLife);
            // Giai đoạn 2
            b.Halo = TakeTile(matAdd); b.Core = TakeTile(matAdd);
            b.NStreak = Mathf.Clamp(s.streakCount, 0, b.Streaks.Length);
            for (int i = 0; i < b.NStreak; i++) b.Streaks[i] = TakeTile(matAdd);
            b.NStrike = Mathf.Clamp(s.strikeBolts, 0, b.Strikes.Length);
            for (int i = 0; i < b.NStrike; i++) b.Strikes[i] = TakeBolt(s.groundCoreWidth * 1.2f * unit, s.groundGlowWidth * unit);
            // Giai đoạn 3
            b.Scorch = TakeTile(matAlpha); b.Ember = TakeTile(matAdd); b.Ring = TakeTile(matRing);
            b.Light = LightsOn() < s.maxLights ? TakeTile(matAdd) : null;
            int lo = Mathf.Clamp(Mathf.Min(s.groundBoltsMin, s.groundBoltsMax), 0, b.Grounds.Length), hi = Mathf.Clamp(Mathf.Max(s.groundBoltsMin, s.groundBoltsMax), 0, b.Grounds.Length);
            b.NGround = FxLevel.Cur == FxLevel.THAP ? lo : rng.Next(lo, hi + 1);
            for (int i = 0; i < b.NGround; i++)
            {
                b.Ang[i] = (float)(dir + Math.PI * 2 * i / Math.Max(1, b.NGround)) + Rs(Mathf.PI / Mathf.Max(1, b.NGround) * 0.6f);
                b.Len[i] = Mathf.Lerp(0.72f, 1f, R01());
                b.Grounds[i] = TakeBolt(s.groundCoreWidth * unit, s.groundGlowWidth * unit);
                b.Forks[i] = FxLevel.Cur != FxLevel.THAP && R01() < s.groundForkChance ? TakeBolt(s.groundCoreWidth * 0.7f * unit, s.groundGlowWidth * 0.6f * unit) : null;
            }
            EmitSparks(b, s, unit);
            Shake(ground, s);
            blasts.Add(b);
            StepBlast(b, 0);
        }

        void FreeBlast(Boom b)
        {
            FreeTile(ref b.Core); FreeTile(ref b.Halo); FreeTile(ref b.Ring); FreeTile(ref b.Light); FreeTile(ref b.Scorch); FreeTile(ref b.Ember);
            for (int i = 0; i < b.Streaks.Length; i++) FreeTile(ref b.Streaks[i]);
            for (int i = 0; i < b.Strikes.Length; i++) FreeBolt(ref b.Strikes[i]);
            for (int i = 0; i < b.Grounds.Length; i++) { FreeBolt(ref b.Grounds[i]); FreeBolt(ref b.Forks[i]); }
            blastFree.Push(b);
        }

        void EmitSparks(Boom b, LightningFxSettings s, float unit)
        {
            int n = Mathf.Min(48, Mathf.RoundToInt(s.sparkCount * FxLevel.Parts));
            if (n <= 0) return;
            var ps = Sparks(); float sp = s.sparkSpeed * 100 * unit;
            for (int i = 0; i < n; i++)
            {
                // Tỏa mọi hướng quanh chỗ chớp, phần lớn chếch lên rồi rơi xuống theo trọng lực
                float th = R01() * Mathf.PI * 2, el = Mathf.Lerp(-0.35f, 1.15f, R01()), v = sp * Mathf.Lerp(0.4f, 1.15f, R01());
                var d = new Vector3(Mathf.Cos(th) * Mathf.Cos(el), Mathf.Sin(el), Mathf.Sin(th) * Mathf.Cos(el));
                var ep = new ParticleSystem.EmitParams
                {
                    position = b.Flash + Iso.Tilt * (d * (8 * unit)), velocity = Iso.Tilt * (d * v), applyShapeToPosition = false,
                    startSize = s.sparkSize * unit * Mathf.Lerp(0.6f, 1.25f, R01()), startColor = Color.Lerp(s.sparkColor, Color.white, R01() * 0.6f),
                    startLifetime = s.sparkLife * Mathf.Lerp(0.5f, 1.25f, R01()),
                };
                ps.Emit(ep, 1);
            }
        }

        /// <summary>Đặt mọi phần của vụ nổ theo tuổi; false khi đã hết đời</summary>
        bool StepBlast(Boom b, float dt)
        {
            var s = S; float unit = Unit();
            b.Age += dt; b.Tick += dt; float t = b.Age;
            if (t >= b.Life) return false;
            bool regen = b.Tick >= Mathf.Max(0.01f, s.boltRefresh * 0.85f);
            if (regen) b.Tick = 0;
            int top = b.Top, o = b.Order;

            // Chớp lõi: bung trong 0,025 giây rồi co, tắt dần
            if (b.Core != null)
            {
                if (t >= s.flashLife) FreeTile(ref b.Core);
                else
                {
                    float k = t / s.flashLife, grow = Mathf.Min(1, t / 0.025f);
                    Bill(b.Core, b.Flash, s.flashSize * unit * Mathf.Lerp(0.5f, 1f, grow) * (1 - 0.4f * k));
                    Tint(b.Core.R, texFlare, s.flashColor, (1 - k) * (1 - k), s.coreBoost, top + 4);
                }
            }
            // Quầng xanh tím nở ra rồi tan
            if (b.Halo != null)
            {
                if (t >= s.haloLife) FreeTile(ref b.Halo);
                else
                {
                    float k = t / s.haloLife;
                    Bill(b.Halo, b.Flash + new Vector3(0, 0, 0.02f), s.haloSize * unit * Mathf.Lerp(0.55f, 1.15f, 1 - (1 - k) * (1 - k)));
                    Tint(b.Halo.R, texDot, s.glowColor, 0.65f * (1 - k) * Mathf.Min(1, t / 0.02f), s.glowBoost, top + 1, s.glowDarken);
                }
            }
            // Vệt sao chớp: các vệt mảnh xuyên qua chỗ chớp, xoay nhẹ
            for (int i = 0; i < b.NStreak; i++)
            {
                if (b.Streaks[i] == null) continue;
                if (t >= s.streakLife) { FreeTile(ref b.Streaks[i]); continue; }
                float k = t / s.streakLife, len = s.streakLength * unit * (i % 2 == 0 ? 1f : 0.6f) * Mathf.Lerp(0.7f, 1.1f, k);
                Bill(b.Streaks[i], b.Flash + new Vector3(0, 0, -0.01f), len, b.StreakAng + i * 180f / b.NStreak + k * 12, 1, 0.07f);
                Tint(b.Streaks[i].R, texStreak, Color.Lerp(s.flashColor, Color.white, 0.4f), (1 - k), s.coreBoost, top + 3);
            }
            // Sét giáng từ chỗ chớp xuống đất quanh tâm
            for (int i = 0; i < b.NStrike; i++)
            {
                var bo = b.Strikes[i]; if (bo == null) continue;
                if (t >= s.strikeLife) { FreeBolt(ref b.Strikes[i]); continue; }
                bo.T.SetPositionAndRotation(b.Ground, Iso.Tilt);
                if (regen || bo.N == 0)
                {
                    float h = s.flashHeight * unit; double a = R01() * Math.PI * 2; float rr = b.Rad * Mathf.Lerp(0.1f, 0.45f, R01());
                    var a0 = Vector3.up * h; var a1 = new Vector3((float)Math.Cos(a) * rr, 0.01f, -(float)Math.Sin(a) * rr);
                    var axis = (a1 - a0).normalized; var pA = Vector3.Cross(axis, Vector3.forward).normalized; var pB = Vector3.Cross(axis, pA).normalized;
                    bo.N = Midpoint(bo.Local, a0, a1, Mathf.Max(2, s.boltDepth - 1), (a1 - a0).magnitude * 0.22f, s.boltRoughness, pA, pB, ENV_EVEN);
                    Apply(bo); bo.Flick = Mathf.Lerp(0.7f, 1f, R01());
                }
                ShowBolt(bo, 1 - Smooth(0.5f, 1f, t / s.strikeLife), top + 6 + 2 * i);
            }

            // Giai đoạn 3: vết cháy (trộn alpha, dưới cùng), than hồng, vệt sáng, vòng xung kích, sét đất
            if (b.Scorch != null)
            {
                if (t >= s.scorchLife) FreeTile(ref b.Scorch);
                else
                {
                    float a = s.scorchAlpha * Mathf.Min(1, t / 0.06f) * (1 - Smooth(s.scorchHold, s.scorchLife, t));
                    Flat(b.Scorch, b.Ground, b.Rad * s.scorchScale, b.Spin);
                    Tint(b.Scorch.R, texScorch, s.scorchColor, a, 1, o + 1);
                }
            }
            if (b.Ember != null)
            {
                if (t >= s.emberLife) FreeTile(ref b.Ember);
                else
                {
                    float k = t / s.emberLife;
                    Flat(b.Ember, b.Ground, b.Rad * s.scorchScale * 0.95f, b.Spin + 40);
                    Tint(b.Ember.R, texEmber, s.emberColor, Mathf.Min(1, t / 0.05f) * Mathf.Pow(1 - k, 1.6f), 1.6f, o + 2);
                }
            }
            if (b.Light != null)
            {
                if (t >= s.groundLightLife) FreeTile(ref b.Light);
                else
                {
                    float k = t / s.groundLightLife;
                    Flat(b.Light, b.Ground, b.Rad * s.groundLightScale * Mathf.Lerp(0.8f, 1.05f, Mathf.Min(1, t / 0.1f)));
                    Tint(b.Light.R, texDot, Color.Lerp(s.flashColor, s.groundLightColor, Mathf.Clamp01(t / 0.15f)), s.groundLightAlpha * (1 - k) * (1 - k), 1, o + 3);
                }
            }
            if (b.Ring != null)
            {
                if (t >= s.ringLife) FreeTile(ref b.Ring);
                else
                {
                    const float MARGIN = 1.35f;
                    float k = Mathf.Clamp01(t / Mathf.Max(0.01f, s.ringGrow)), ease = 1 - (1 - k) * (1 - k) * (1 - k);
                    float rad = Mathf.Lerp(s.ringStart, 1, ease);
                    float a = Mathf.Min(1, t / 0.03f) * Mathf.Clamp01((s.ringLife - t) / (s.ringLife * 0.45f));
                    Flat(b.Ring, b.Ground, b.Rad * MARGIN, b.Spin);
                    b.Ring.R.enabled = a > 0.003f;
                    mpb.Clear();
                    mpb.SetColor(CIN, s.ringInnerColor); mpb.SetColor(COUT, s.ringOuterColor);
                    mpb.SetFloat(RADIUS, rad / MARGIN); mpb.SetFloat(WIDTH, s.ringWidth); mpb.SetFloat(NOISE, s.ringNoise); mpb.SetFloat(FREQ, s.ringNoiseFreq);
                    mpb.SetFloat(SEED, b.Seed); mpb.SetFloat(PHASE, t * s.ringDrift); mpb.SetFloat(ALPHA, a); mpb.SetFloat(FILL, s.ringFill * (1 - k * 0.5f));
                    mpb.SetFloat(CRACKLE, s.ringCrackle); mpb.SetFloat(BOOST, s.ringBoost); mpb.SetFloat(OCCL, s.ringDarken);
                    b.Ring.R.SetPropertyBlock(mpb); b.Ring.R.sortingOrder = o + 4;
                }
            }
            for (int i = 0; i < b.NGround; i++)
            {
                var bo = b.Grounds[i]; if (bo == null) continue;
                if (t >= s.groundBoltLife) { FreeBolt(ref b.Grounds[i]); FreeBolt(ref b.Forks[i]); continue; }
                float reveal = Mathf.Clamp01(t / Mathf.Max(0.01f, s.groundBoltGrow));
                bool grow = reveal < 1 || bo.N == 0;
                bo.T.SetPositionAndRotation(b.Ground, Iso.Tilt);
                if (regen || grow)
                {
                    // Nhánh nằm trên đất: từ sát tâm ra Len phần bán kính theo hướng Ang (vươn ra trong groundBoltGrow giây), lệch ngang trong mặt đất
                    float a = b.Ang[i] + Rs(0.06f), L = b.Len[i] * b.Rad * reveal;
                    var dir = new Vector3(Mathf.Cos(a), 0, -Mathf.Sin(a)); var pA = new Vector3(-dir.z, 0, dir.x);
                    var a0 = dir * (b.Rad * 0.06f) + Vector3.up * 0.004f; var a1 = dir * Mathf.Max(L, b.Rad * 0.1f) + Vector3.up * 0.004f;
                    bo.N = Midpoint(bo.Local, a0, a1, s.boltDepth, L * s.groundBoltJitter, s.boltRoughness, pA, Vector3.zero, ENV_EVEN);
                    Apply(bo);
                    if (regen) { bo.Flick = Mathf.Lerp(0.65f, 1f, R01()); bo.Blank = t > 0.1f && R01() < 0.18f; }
                    var fk = b.Forks[i];
                    if (fk != null)
                    {
                        // Nhánh phụ rẽ từ đoạn giữa nhánh chính, lệch 25 tới 50 độ, dài 35 tới 55 phần trăm
                        fk.T.SetPositionAndRotation(b.Ground, Iso.Tilt);
                        int at = Mathf.Clamp(Mathf.RoundToInt((bo.N - 1) * Mathf.Lerp(0.3f, 0.6f, R01())), 1, bo.N - 2);
                        float fa = a + (R01() < 0.5f ? -1 : 1) * Mathf.Lerp(0.45f, 0.9f, R01()), fl = L * Mathf.Lerp(0.35f, 0.55f, R01());
                        var fd = new Vector3(Mathf.Cos(fa), 0, -Mathf.Sin(fa)); var f0 = bo.Local[at];
                        fk.N = Midpoint(fk.Local, f0, f0 + fd * fl, Mathf.Max(2, s.boltDepth - 2), fl * s.groundBoltJitter, s.boltRoughness, new Vector3(-fd.z, 0, fd.x), Vector3.zero, ENV_EVEN);
                        Apply(fk); fk.Flick = bo.Flick * Mathf.Lerp(0.6f, 0.9f, R01()); fk.Blank = R01() < 0.3f;
                    }
                }
                float fade = 1 - Smooth(0.55f, 1f, t / s.groundBoltLife);
                ShowBolt(bo, fade, o + 6 + 2 * i);
                if (b.Forks[i] != null) ShowBolt(b.Forks[i], fade, o + 6 + 2 * i);
            }
            return true;
        }

        /* ---------- Rung màn hình ---------- */

        static float shakeLeft, shakeDur = 0.12f, shakeAmp, shakeFreq = 34, shakePh;

        /// <summary>
        /// Phần dời máy quay của khung này (WorldView cộng vào sau khi bám người chơi, khung sau trừ ra trước khi bám): rung tắt dần trong
        /// shakeTime giây; không rung thì 0
        /// </summary>
        public static Vector3 ShakeOffset(float dt)
        {
            if (shakeLeft <= 0) return Vector3.zero;
            shakeLeft = Mathf.Max(0, shakeLeft - dt);
            float k = shakeLeft / Mathf.Max(1e-3f, shakeDur), w = (shakeDur - shakeLeft) * shakeFreq * Mathf.PI * 2, a = shakeAmp * k * k;
            return new Vector3(Mathf.Sin(w + shakePh) * a, Mathf.Cos(w * 1.37f + shakePh * 2) * a * 0.75f, 0);
        }

        /// <summary>Rung nhẹ khi vụ nổ nằm trong khung nhìn: gần giữa khung (thường là người chơi) rung đủ, ra mép nhẹ dần; không chồng biên độ</summary>
        void Shake(Vector3 at, LightningFxSettings s)
        {
            if (!s.shake || s.shakeAmplitude <= 0 || s.shakeTime <= 0) return;
            var c = Cam(); if (c == null) return;
            var v = c.WorldToViewportPoint(at);
            if (v.x < 0 || v.x > 1 || v.y < 0 || v.y > 1) return;
            float off = Mathf.Clamp01(new Vector2(v.x - 0.5f, v.y - 0.5f).magnitude * 2), amp = s.shakeAmplitude * Mathf.Lerp(1f, 0.35f, off);
            float k = shakeLeft / Mathf.Max(1e-3f, shakeDur);
            if (shakeLeft > 0 && amp < shakeAmp * k * k) return;
            shakeAmp = amp; shakeDur = s.shakeTime; shakeLeft = s.shakeTime; shakeFreq = s.shakeFreq; shakePh = R01() * 6.283f;
        }

        /* ---------- Vòng đời ---------- */

        void LateUpdate()
        {
            if (!Ready()) return;
            float dt = Mathf.Min(Time.deltaTime, 0.1f);
            Arrows(dt);
            for (int i = blasts.Count - 1; i >= 0; i--)
                if (!StepBlast(blasts[i], dt)) { FreeBlast(blasts[i]); blasts.RemoveAt(i); }
            // Mũi kiếm khí Liên Xạ Thuật (LightningFx.LienXa.cs)
            KiStep(dt);
        }

        /// <summary>Đổi map: trả mọi mũi tên, vụ nổ về kho, xóa tia lửa</summary>
        public void Clear()
        {
            foreach (var kv in arrows) FreeArrow(kv.Value);
            arrows.Clear();
            foreach (var b in blasts) FreeBlast(b);
            blasts.Clear();
            if (sparks != null) sparks.Clear();
            shakeLeft = 0;
            KiClear();
        }
    }
}
