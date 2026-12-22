using System.Collections.Generic;
using LacKiem.Core;
using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Nguyên liệu hiệu ứng chiêu (docs/thiet-ke/giao-dien/hieu-ung-vo-dang.md mục 2): texture trắng xám của agent thiết kế ở
    /// Resources/Fx/VoDang, sprite cắt từ texture (cả ô trong lưới), vật liệu LacKiemFx (thân có viền tối, thân mềm, cộng sáng).
    /// Thiếu texture thì dùng chấm tròn của Shapes để game vẫn chạy.
    /// </summary>
    public static class FxKit
    {
        /// <summary>Đơn vị thế giới cho 1 ô theo chiều đứng (người cao 1,7 ô = Hero3D.HEIGHT_UP × 0,6875)</summary>
        public const float U = 0.6875f;
        /// <summary>Đơn vị thế giới cho 1 ô nằm trên đất, trước khi nén trục dọc 0,5 (Iso.W: một ô theo đường chéo dài 0,707)</summary>
        public const float G = 0.7071f;

        static Shader shader;
        static Material body, soft, glow, hot;
        static readonly Dictionary<string, Texture2D> tex = new Dictionary<string, Texture2D>();
        static readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();
        static readonly Dictionary<string, Material> pmats = new Dictionary<string, Material>();

        static Shader Sh => shader ? shader : shader = Resources.Load<Shader>("LacKiemFx") ?? Shader.Find("LacKiem/Fx");

        static Material Make(string name, bool add, bool edge, float boost = 1)
        {
            var m = new Material(Sh) { name = name };
            m.SetFloat("_Add", add ? 1 : 0); m.SetFloat("_Edge", edge ? 1 : 0); m.SetFloat("_Boost", boost);
            m.SetFloat("_SrcBlend", (float)(add ? UnityEngine.Rendering.BlendMode.One : UnityEngine.Rendering.BlendMode.SrcAlpha));
            m.SetFloat("_DstBlend", (float)(add ? UnityEngine.Rendering.BlendMode.One : UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha));
            return m;
        }
        /// <summary>Thân hiệu ứng: trộn thường, viền tối</summary>
        public static Material Body => body ? body : body = Make("lk-fx-body", false, true);
        /// <summary>Thân mềm không viền (khói, lớp tô mờ trong vùng)</summary>
        public static Material Soft => soft ? soft : soft = Make("lk-fx-soft", false, false);
        /// <summary>Quầng, tia lửa: cộng sáng</summary>
        public static Material Glow => glow ? glow : glow = Make("lk-fx-glow", true, false, 1.3f);
        /// <summary>Lõi nóng cộng sáng mạnh (gần trắng trên nền cỏ): luồng lửa, đĩa nổ, tia gai</summary>
        public static Material Hot => hot ? hot : hot = Make("lk-fx-hot", true, false, 2.4f);

        /// <summary>
        /// Texture theo tên: tên bắt đầu bằng "_" là texture mềm dựng bằng code (Gen), còn lại là tranh của agent thiết kế ở
        /// Resources/Fx/VoDang. Tranh nét mảnh hợp với dấu trên đất cỡ lớn (vòng bùa, bát quái); luồng khí, quầng, vệt chém cần
        /// độ chuyển mềm nên dùng texture dựng bằng code.
        /// </summary>
        public static Texture2D Tex(string name)
        {
            if (tex.TryGetValue(name, out var t)) return t;
            t = name.StartsWith("_") ? Gen(name) : Resources.Load<Texture2D>("Fx/VoDang/" + name) ?? Resources.Load<Texture2D>("Fx/VoTong/" + name);
            if (t == null) t = Shapes.Dot.texture;
            return tex[name] = t;
        }

        static float Smooth(float a, float b, float x) { float t = Mathf.Clamp01((x - a) / (b - a)); return t * t * (3 - 2 * t); }
        /// <summary>Nhiễu giá trị trơn, tất định theo tọa độ (cho búi lửa, khói)</summary>
        static float Noise(float x, float y)
        {
            int xi = Mathf.FloorToInt(x), yi = Mathf.FloorToInt(y); float fx = x - xi, fy = y - yi;
            float h(int i, int j) { uint n = (uint)(i * 374761393 + j * 668265263); n = (n ^ (n >> 13)) * 1274126177u; return (n & 0xffff) / 65535f; }
            float sx = fx * fx * (3 - 2 * fx), sy = fy * fy * (3 - 2 * fy);
            return Mathf.Lerp(Mathf.Lerp(h(xi, yi), h(xi + 1, yi), sx), Mathf.Lerp(h(xi, yi + 1), h(xi + 1, yi + 1), sx), sy);
        }

        /// <summary>Khoảng cách tới cạnh ô lục giác gần nhất của lưới lục giác cạnh 1 (0 ở cạnh, 0,5 ở tâm ô)</summary>
        static float HexEdge(float x, float y)
        {
            const float RY = 1.7320508f;
            float ax = Mod(x, 1) - 0.5f, ay = Mod(y, RY) - RY / 2, bx = Mod(x - 0.5f, 1) - 0.5f, by = Mod(y - RY / 2, RY) - RY / 2;
            float gx, gy; if (ax * ax + ay * ay < bx * bx + by * by) { gx = ax; gy = ay; } else { gx = bx; gy = by; }
            gx = Mathf.Abs(gx); gy = Mathf.Abs(gy);
            return 0.5f - Mathf.Max(gx * 0.5f + gy * 0.8660254f, gx);
        }
        static float Mod(float a, float b) => a - b * Mathf.Floor(a / b);

        /// <summary>
        /// Texture mềm trắng, alpha chuyển dần: _soft quầng tròn; _ring vòng mềm; _comet luồng sao chổi nằm ngang, đầu tròn ở bên
        /// phải, đuôi thon về trái; _puff búi lửa khói có nhiễu; _arc vệt chém trăng khuyết dày giữa, thon hai đầu, mặt cong hướng +X;
        /// _sword thanh kiếm bản to mũi sang phải; _shell khiên bầu dục vảy lục giác; _pillar cột sáng; _hex mảnh lục giác; _thin vòng
        /// mảnh (vòng cảnh báo của vùng rất rộng, _ring ở cỡ đó thành dải dày)
        /// </summary>
        static Texture2D Gen(string name)
        {
            int w = 128, h = 128;
            if (name == "_comet" || name == "_flame" || name == "_sword" || name == "_blade") { w = 256; h = 64; } else if (name == "_spike") { w = 64; h = 256; } else if (name == "_arc" || name == "_ring" || name == "_disc" || name == "_shell") { w = h = 256; }
            else if (name == "_bolt") { w = 64; h = 256; }
            else if (name == "_pillar") { w = 64; h = 128; } else if (name == "_hex") { w = h = 32; } else if (name == "_thin") { w = h = 512; }
            var px = new Color32[w * h];
            for (int j = 0; j < h; j++)
                for (int i = 0; i < w; i++)
                {
                    float x = (i + 0.5f) / w * 2 - 1, y = (j + 0.5f) / h * 2 - 1, d = Mathf.Sqrt(x * x + y * y), a = 0, lum = 1;
                    switch (name)
                    {
                        case "_soft": a = Mathf.Exp(-d * d * 5) * (1 - Smooth(0.85f, 1, d)); break;
                        case "_bolt":
                            {
                                // Tia sét dựng đứng, gốc ở đáy: đường gấp khúc 9 đốt lệch ngẫu nhiên (tất định), lõi sáng, quầng mảnh, thon về ngọn
                                float v = (y + 1) / 2, seg = v * 9; int k0 = Mathf.FloorToInt(seg); float f0 = seg - k0;
                                float P(int k) => k <= 0 ? 0 : (Noise(k * 3.17f + 0.5f, 7.3f) - 0.5f) * 1.1f;
                                float xc = Mathf.Lerp(P(k0), P(k0 + 1), f0), dx = (x - xc) / (0.07f + 0.05f * (1 - v));
                                a = (Mathf.Exp(-dx * dx) + 0.35f * Mathf.Exp(-dx * dx * 0.12f)) * Smooth(0, 0.04f, v) * Smooth(1, 0.85f, v); lum = 1; break;
                            }
                        case "_shadow": { a = (1 - Smooth(0.35f, 1, d)) * (0.75f + 0.25f * (1 - Smooth(0, 0.6f, d))); lum = 0; break; }
                        case "_thin": { float r = (d - 0.95f) / 0.012f; a = Mathf.Exp(-r * r) * (1 - Smooth(0.985f, 1, d)); break; }
                        case "_ring": { float r = (d - 0.84f) / 0.07f; a = Mathf.Exp(-r * r) + 0.25f * Mathf.Exp(-(d - 0.8f) * (d - 0.8f) / 0.02f); a = Mathf.Min(1, a) * (1 - Smooth(0.97f, 1, d)); break; }
                        case "_comet":
                            {
                                float u = (x + 1) / 2, wd = Mathf.Lerp(0.12f, 0.9f, Mathf.Pow(u, 0.6f)), v = y / wd;
                                float head = u > 0.86f ? Mathf.Exp(-Mathf.Pow((u - 0.86f) / 0.1f, 2) * 1.5f) : 1;
                                a = Mathf.Exp(-v * v * 2.5f) * Mathf.Pow(u, 1.3f) * head; lum = 0.75f + 0.25f * Mathf.Exp(-v * v * 8); break;
                            }
                        case "_puff":
                            {
                                float n = Noise(x * 3 + 7, y * 3 + 3) * 0.6f + Noise(x * 7 + 1, y * 7 + 9) * 0.4f;
                                a = Mathf.Exp(-d * d * 3.2f) * Mathf.Clamp01(0.35f + n * 0.9f) * (1 - Smooth(0.8f, 1, d)); lum = 0.8f + 0.2f * n; break;
                            }
                        case "_flame":
                            {
                                // Luồng lửa dẹt nằm ngang, đầu tròn sáng bên phải, đuôi thon lửa liếm (nhiễu) về trái
                                float u = (x + 1) / 2, wd = 0.12f + 0.88f * Smooth(0, 0.8f, u), v = y / wd;
                                float cap = u > 0.82f ? Mathf.Sqrt(Mathf.Max(0, 1 - Mathf.Pow((u - 0.82f) / 0.18f, 2))) : 1;
                                float n = Noise(u * 9 + 3, y * 2.5f + 5) * 0.65f + Noise(u * 23, y * 6 + 1) * 0.35f;
                                a = Mathf.Exp(-v * v * 2.2f) * Smooth(0, 0.4f, u) * cap * Mathf.Lerp(0.45f, 1, n * (1 - u) + u * 0.9f);
                                lum = 0.55f + 0.45f * Mathf.Exp(-v * v * 7) * u; break;
                            }
                        case "_sword":
                            {
                                // Thanh kiếm bản to mũi sang phải (đọc rõ ở cỡ nhỏ): núm tròn, chuôi, đốc cong, lưỡi rộng có sống sáng giữa,
                                // thon nhọn ở 22% cuối; mép mềm 1 điểm ảnh. Sống lưỡi sáng, hai bên lưỡi tối dần để thấy khối
                                float u = (x + 1) / 2, ay = Mathf.Abs(y), d2 = 1;
                                if (u > 0.27f) { float hw = 0.42f * (u < 0.76f ? 1 - 0.15f * (u - 0.27f) / 0.49f : Mathf.Max(0, (0.99f - u) / 0.23f) * 0.85f); d2 = ay - hw; }
                                else if (u > 0.21f) d2 = ay - (0.95f - 0.25f * Mathf.Abs(u - 0.24f) / 0.03f);
                                else if (u > 0.07f) d2 = ay - 0.17f;
                                else { float px0 = (u - 0.045f) / 0.04f; d2 = (Mathf.Sqrt(px0 * px0 + y * y / 0.09f) - 1) * 0.2f; }
                                if (u < 0.005f || u > 0.995f) d2 = 1;
                                a = 1 - Smooth(-0.04f, 0.04f, d2);
                                lum = u > 0.27f ? 0.62f + 0.38f * Mathf.Exp(-y * y / 0.012f) : u > 0.21f ? 0.85f : 0.55f; break;
                            }
                        case "_blade":
                            {
                                // Lưỡi kiếm trần mũi sang phải (vệt kiếm lửa Tích Dương): không núm, không chuôi, không đốc ngang; lưỡi
                                // nở dần từ đuôi, thon nhọn ở 22% cuối như _sword
                                float u = (x + 1) / 2, ay = Mathf.Abs(y);
                                float hw = 0.42f * (u < 0.76f ? Smooth(0, 0.3f, u) * (1 - 0.15f * Mathf.Clamp01((u - 0.27f) / 0.49f)) : Mathf.Max(0, (0.99f - u) / 0.23f) * 0.85f);
                                float d2 = u < 0.005f || u > 0.995f ? 1 : ay - hw;
                                a = (1 - Smooth(-0.04f, 0.04f, d2)) * Smooth(0, 0.12f, u);
                                lum = 0.62f + 0.38f * Mathf.Exp(-y * y / 0.012f); break;
                            }
                        case "_shell":
                            {
                                // Khiên nội lực: vỏ cầu trong suốt, viền sáng (fresnel), vảy lục giác rõ dần ra mép, vệt bóng ở trên trái
                                float rim = (d - 0.9f) / 0.06f, hex = Mathf.Exp(-Mathf.Pow(HexEdge(x * 5.5f + 0.25f, y * 5.5f) / 0.045f, 2));
                                float body0 = d < 0.92f ? 0.1f + 0.35f * Mathf.Pow(d, 3) : 0;
                                float shine = Mathf.Exp(-((x + 0.38f) * (x + 0.38f) * 9 + (y - 0.5f) * (y - 0.5f) * 30));
                                a = Mathf.Max(Mathf.Exp(-rim * rim), body0 + hex * (0.25f + 0.55f * Smooth(0.2f, 0.9f, d)) * (d < 0.93f ? 1 : 0)) + 0.5f * shine;
                                a *= 1 - Smooth(0.96f, 1, d); lum = 0.75f + 0.25f * Mathf.Max(Mathf.Exp(-rim * rim), hex); break;
                            }
                        case "_pillar":
                            {
                                // Cột sáng trùm người, gốc ở đáy: hai mép sáng như vỏ trụ, giữa mờ hơn, vệt dọc, tắt dần lên đỉnh
                                float v = (y + 1) / 2, ax = Mathf.Abs(x);
                                float prof = (0.4f + 0.6f * Mathf.Pow(Mathf.Min(1, ax / 0.86f), 4)) * (1 - Smooth(0.86f, 1, ax));
                                float streak = 0.6f + 0.4f * Noise(x * 10 + 3, v * 1.6f);
                                a = prof * streak * Smooth(0, 0.08f, v) * (1 - Smooth(0.4f, 1, v)); lum = 0.8f + 0.2f * (1 - ax); break;
                            }
                        case "_hex":
                            {
                                // Mảnh khiên vỡ: một ô lục giác đặc, viền sáng
                                float e = 0.5f - Mathf.Max(Mathf.Abs(x) * 0.5f + Mathf.Abs(y) * 0.8660254f, Mathf.Abs(x)) * 0.62f;
                                a = Smooth(0, 0.06f, e); lum = 0.7f + 0.3f * Smooth(0.12f, 0, e); break;
                            }
                        case "_spike":
                            {
                                // Tia gai dựng đứng: gốc ở đáy, thon nhọn lên đỉnh, lõi sáng
                                float v = (y + 1) / 2, wd = 0.55f * Mathf.Pow(1 - v, 0.8f) + 0.02f, ux = x / wd;
                                a = Mathf.Exp(-ux * ux * 2.4f) * Smooth(0, 0.12f, v) * Smooth(1, 0.8f, v); lum = 0.6f + 0.4f * Mathf.Exp(-ux * ux * 8); break;
                            }
                        case "_disc":
                            {
                                // Đĩa sáng nằm trên đất: lõi chói, vành sáng, mép mềm
                                float rim = (d - 0.8f) / 0.13f; a = Mathf.Max(Mathf.Exp(-d * d * 2.8f), 0.85f * Mathf.Exp(-rim * rim)) * (1 - Smooth(0.94f, 1, d));
                                lum = 0.7f + 0.3f * Mathf.Exp(-d * d * 6); break;
                            }
                        case "_arc":
                            {
                                float th = Mathf.Atan2(y, x) * Mathf.Rad2Deg, span = 75, k = Mathf.Clamp01(1 - Mathf.Abs(th) / span);
                                float taper = Mathf.Sin(k * Mathf.PI * 0.5f), thick = 0.03f + 0.11f * taper, r = (d - 0.78f) / Mathf.Max(0.01f, thick);
                                a = Mathf.Exp(-r * r * 1.6f) * taper * (d > 0.78f ? 1 : 0.85f); lum = 0.8f + 0.2f * Mathf.Exp(-r * r * 6); break;
                            }
                    }
                    byte l = (byte)(Mathf.Clamp01(lum) * 255);
                    px[j * w + i] = new Color32(l, l, l, (byte)(Mathf.Clamp01(a) * 255));
                }
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, name = "lk-fx" + name };
            t.SetPixels32(px); t.Apply(false, true);
            return t;
        }

        /// <summary>Sprite cả tệp, rộng 1 đơn vị thế giới, tâm ở giữa</summary>
        public static Sprite Spr(string name) => Tile(name, 1, 0);
        /// <summary>Sprite cả tệp với tâm quay ở đáy giữa (tia gai mọc từ một điểm)</summary>
        public static Sprite SprBase(string name)
        {
            string key = name + "#base";
            if (sprites.TryGetValue(key, out var s)) return s;
            var t = Tex(name);
            s = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0), t.width, 0, SpriteMeshType.FullRect); s.name = key;
            return sprites[key] = s;
        }
        /// <summary>Sprite một ô của lưới cols × cols, đánh số từ trái sang phải, trên xuống dưới; rộng 1 đơn vị thế giới</summary>
        public static Sprite Tile(string name, int cols, int i)
        {
            string key = name + "#" + cols + "#" + i;
            if (sprites.TryGetValue(key, out var s)) return s;
            var t = Tex(name);
            float w = t.width / (float)cols, h = t.height / (float)cols; int col = i % cols, row = i / cols;
            var r = t == Shapes.Dot.texture ? new Rect(0, 0, t.width, t.height) : new Rect(col * w, t.height - (row + 1) * h, w, h);
            s = Sprite.Create(t, r, new Vector2(0.5f, 0.5f), r.width, 0, SpriteMeshType.FullRect);
            s.name = key; return sprites[key] = s;
        }

        /// <summary>Vật liệu Particle System cho một ô của lưới (chọn ô bằng _MainTex_ST)</summary>
        public static Material Particle(string name, int cols, int i, bool add)
        {
            string key = name + "#" + cols + "#" + i + (add ? "+" : "");
            if (pmats.TryGetValue(key, out var m)) return m;
            m = Make("lk-fx-p " + key, add, !add, add ? 1.8f : 1);
            var t = Tex(name); m.mainTexture = t;
            if (t != Shapes.Dot.texture && cols > 1)
            {
                int col = i % cols, row = i / cols; float k = 1f / cols;
                m.mainTextureScale = new Vector2(k, k); m.mainTextureOffset = new Vector2(col * k, 1 - (row + 1) * k);
            }
            return pmats[key] = m;
        }

        /// <summary>Hướng trong sim (radian) sang góc quay trên mặt đất chưa nén (độ), cho sprite nằm trên đất</summary>
        public static float GroundAngle(double dir) => -(float)(dir * Mathf.Rad2Deg) - 45;
        /// <summary>Hướng trong sim sang góc trên màn hình (độ), cho sprite đứng hướng theo chiều bay</summary>
        public static float ScreenAngle(double dx, double dy) { var d = Iso.W(dx, dy) - Iso.W(0, 0); return Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg; }
        /// <summary>Độ dài trên màn hình của một ô đi theo hướng (dx, dy) trong sim</summary>
        public static float ScreenLen(double dx, double dy) { double l = System.Math.Sqrt(dx * dx + dy * dy); if (l < 1e-9) return 0.6f; var d = Iso.W(dx / l, dy / l) - Iso.W(0, 0); return new Vector2(d.x, d.y).magnitude; }
    }

    /// <summary>
    /// Mức hiệu ứng chiêu: Thấp đủ bốn pha nhưng ít lớp, ít hạt; Trung bình bớt hạt và chi tiết phụ; Cao đủ. Chủ dự án thử trên điện thoại
    /// 18/12/2026 thấy mức Thấp gần như không có tụ khí, nên tụ khí có ở mọi mức và điện thoại mặc định Trung bình.
    /// </summary>
    public static class FxLevel
    {
        public const int THAP = 0, TB = 1, CAO = 2;
        const string KEY = "lk.fxLevel";
        /// <summary>-1 là tự động: điện thoại (Quality.Low) Trung bình, máy tính Cao. Lưu trong PlayerPrefs, không đụng save</summary>
        public static int Pref { get => PlayerPrefs.GetInt(KEY, -1); set { PlayerPrefs.SetInt(KEY, value); PlayerPrefs.Save(); } }
        /// <summary>Ép mức (công cụ chụp hiệu ứng); âm là không ép</summary>
        public static int Force = -1;
        public static int Cur { get { if (Force >= THAP && Force <= CAO) return Force; int p = Pref; return p >= THAP && p <= CAO ? p : Quality.Low ? TB : CAO; } }
        /// <summary>Hệ số số hạt</summary>
        public static float Parts => Cur == CAO ? 1 : Cur == TB ? 0.55f : 0.25f;
    }

    /// <summary>Ba màu của một hệ (mục 2.1): thân (= SkillDef.Color), viền tối, quầng; và các ô hạt riêng trong hat.png</summary>
    public sealed class FxStyle
    {
        public Color Body, Edge, Glow;
        /// <summary>Ô hạt trong hat.png, cộng sáng hay không, trọng lực (âm là bay lên)</summary>
        public (int tile, bool add, float grav)[] Parts;
        /// <summary>
        /// Hạt bao quanh thân kiếm bay (lửa, sương, lá, tia, bụi, mảnh bùa): texture (tên FxKit.Tex), ô, cộng sáng, trọng lực,
        /// cỡ (ô), độ đặc, màu (0 thân, 1 quầng, 2 trắng)
        /// </summary>
        public (string tex, int tile, bool add, float grav, float size, float alpha, int col)[] Wrap;

        static readonly Dictionary<string, FxStyle> ELEM = new Dictionary<string, FxStyle>
        {
            ["kim"] = new FxStyle { Body = Iso.Hex("#e8eef5"), Edge = Iso.Hex("#46505e"), Glow = Iso.Hex("#fff3c4"), Parts = new[] { (1, true, 0f), (8, true, 0f) },
                Wrap = new[] { ("hat", 1, true, 0f, 0.22f, 1f, 1), ("_soft", 0, true, 0f, 0.3f, 0.7f, 2), ("hat", 8, true, 0f, 0.16f, 1f, 1) } },
            ["moc"] = new FxStyle { Body = Iso.Hex("#7fe08a"), Edge = Iso.Hex("#1e5a2a"), Glow = Iso.Hex("#d4ffb8"), Parts = new[] { (2, false, 0.25f), (0, true, -0.1f) },
                Wrap = new[] { ("hat", 2, false, 0.15f, 0.2f, 1f, 0), ("hat", 2, false, 0.15f, 0.16f, 1f, 1), ("_soft", 0, true, -0.05f, 0.25f, 0.6f, 1) } },
            ["thuy"] = new FxStyle { Body = Iso.Hex("#6cc4ff"), Edge = Iso.Hex("#173f6e"), Glow = Iso.Hex("#dff4ff"), Parts = new[] { (3, false, 0.6f), (7, false, 0.8f) },
                Wrap = new[] { ("_puff", 0, false, -0.05f, 0.42f, 0.45f, 1), ("hat", 3, false, 0.5f, 0.16f, 1f, 0), ("_soft", 0, true, 0f, 0.25f, 0.6f, 2) } },
            ["hoa"] = new FxStyle { Body = Iso.Hex("#ff8a4a"), Edge = Iso.Hex("#6e1f0c"), Glow = Iso.Hex("#ffd480"), Parts = new[] { (4, true, -0.25f), (10, false, -0.1f) },
                Wrap = new[] { ("_puff", 0, false, -0.2f, 0.45f, 0.85f, 0), ("_puff", 0, true, -0.2f, 0.32f, 0.9f, 1), ("hat", 4, true, -0.3f, 0.12f, 1f, 1) } },
            ["tho"] = new FxStyle { Body = Iso.Hex("#e0b85a"), Edge = Iso.Hex("#563a12"), Glow = Iso.Hex("#fff0c0"), Parts = new[] { (5, false, 1.2f), (0, true, 0f) },
                Wrap = new[] { ("_puff", 0, false, 0.05f, 0.4f, 0.5f, 0), ("hat", 5, false, 1f, 0.13f, 1f, 0), ("_soft", 0, true, 0f, 0.22f, 0.6f, 1) } },
            ["vo"] = new FxStyle { Body = Iso.Hex("#a9dbe8"), Edge = Iso.Hex("#2a4a58"), Glow = Iso.Hex("#ffffff"), Parts = new[] { (0, true, 0f), (6, true, 0.15f) },
                Wrap = new[] { ("hat", 6, true, 0.05f, 0.18f, 1f, 1), ("_soft", 0, true, 0f, 0.28f, 0.7f, 0), ("hat", 0, true, 0f, 0.1f, 1f, 2) } },
        };
        static readonly Dictionary<string, FxStyle> bySkill = new Dictionary<string, FxStyle>();

        public static FxStyle Elem(string e) => e != null && ELEM.TryGetValue(e, out var s) ? s : ELEM["vo"];
        /// <summary>Kiểu của một chiêu: thân lấy màu chiêu (SkillDef.Color), viền, quầng, hạt theo hệ</summary>
        public static FxStyle Of(SkillDef sd)
        {
            if (sd == null) return ELEM["vo"];
            if (bySkill.TryGetValue(sd.Id, out var s)) return s;
            var e = Elem(sd.Elem); var body = string.IsNullOrEmpty(sd.Color) ? e.Body : Iso.Hex(sd.Color);
            return bySkill[sd.Id] = new FxStyle { Body = body, Edge = e.Edge, Glow = e.Glow, Parts = e.Parts, Wrap = e.Wrap };
        }
        /// <summary>Kiểu theo một màu bất kỳ (đòn của quái, vùng của địch)</summary>
        public static FxStyle Tint(Color c) => new FxStyle { Body = c, Edge = c * 0.3f, Glow = Color.Lerp(c, Color.white, 0.5f), Parts = new[] { (1, true, 0f) }, Wrap = ELEM["vo"].Wrap };
    }
}
