using System.Collections.Generic;
using LacKiem.Sim;
using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Cây cỏ 2D kiểu tả thực cho map ngoài (chủ dự án 18/12/2026: cây khối thô và bụi hoa đỏ 3D quá xấu). Tranh sinh bằng
    /// scripts/cay-2d.py vào Resources/Nature2D; mỗi vật là một SpriteRenderer xếp theo x + y như mọi sprite khác, cây có thêm một sprite
    /// bóng nằm trên nền đất. Chỉ là hình: ô chặn vẫn theo MapGen, sim không đổi. Năm kiểu map ngoài đều có tranh (THEMES); kind không có
    /// trong bảng vẫn rơi về model 3D của NatureView. Vật cao của map chỉ giữ một phần thành cây, còn lại thành bụi, cỏ, đá, gốc cây.
    /// </summary>
    public sealed class Flora2D
    {
        const float PPU = 128;
        /// <summary>Thứ tự vẽ của bóng cây: trên nền đất, dưới vòng chọn mục tiêu và mọi vật</summary>
        const int SHADOW_ORDER = -19996;

        /// <summary>Tranh, điểm gốc (chân vật, chuẩn hóa, y từ đáy) chép từ scripts/cay-2d.py; Shadow là tranh bóng dùng chung theo dáng cây</summary>
        sealed class Def { public string Tex, Shadow; public Vector2 Piv; }
        static readonly Vector2 P_TREE = new Vector2(0.5f, 40f / 512), P_PINE = new Vector2(0.5f, 72f / 512), P_LOW = new Vector2(0.5f, 60f / 256);
        /// <summary>Điểm gốc của tranh bóng (256 × 128, lưu nhỏ một nửa nên vẽ với PPU 64)</summary>
        static readonly Vector2 P_SHADOW = new Vector2(240f / 512, 138f / 256);
        static Def D(string tex, Vector2 piv, string shadow = null) => new Def { Tex = tex, Piv = piv, Shadow = shadow };
        static readonly Dictionary<string, Def> DEFS = new Dictionary<string, Def>
        {
            ["cay_a"] = D("cay_a", P_TREE, "bong_tan"), ["cay_b"] = D("cay_b", P_TREE, "bong_tan"),
            ["phong_a"] = D("phong_a", P_TREE, "bong_tan"), ["phong_b"] = D("phong_b", P_TREE, "bong_tan"),
            ["kho_a"] = D("kho_a", P_TREE, "bong_kho"),
            ["thong_a"] = D("thong_a", P_PINE, "bong_thong"), ["thong_b"] = D("thong_b", P_PINE, "bong_thong"),
            ["thong_tuyet_a"] = D("thong_tuyet_a", P_PINE, "bong_thong"), ["thong_tuyet_b"] = D("thong_tuyet_b", P_PINE, "bong_thong"),
            ["goc"] = D("goc", P_LOW), ["bia"] = D("bia", P_LOW),
            ["da"] = D("da", new Vector2(0.5f, 66f / 256)), ["da_bang"] = D("da_bang", new Vector2(0.5f, 66f / 256)),
            ["bui"] = D("bui", new Vector2(0.5f, 56f / 256)), ["bui_kho"] = D("bui_kho", new Vector2(0.5f, 56f / 256)), ["bui_tuyet"] = D("bui_tuyet", new Vector2(0.5f, 56f / 256)),
            ["co"] = D("co", new Vector2(0.5f, 20f / 128)), ["co_kho"] = D("co_kho", new Vector2(0.5f, 20f / 128)),
        };

        /// <summary>
        /// Một kiểu map: Tall là vật cao theo Prop.Kind (các dáng cây và phần giữ lại thành cây, phần còn lại vẽ bằng Low); Low là vật
        /// thấp thay thế (tên lặp lại là trọng số); Other là kind khác (bụi, đá, bia); Decor là khóm cỏ rắc trên ô trống (null là không rắc)
        /// </summary>
        sealed class ThemeDef
        {
            public Dictionary<string, (string[] picks, float keep)> Tall; public string[] Low; public Dictionary<string, string[]> Other; public string Decor;
        }
        static string[] A(params string[] xs) => xs;
        /// <summary>
        /// Phần giữ lại thành cây: tán cây lá rộng rộng hơn bụi trúc nhiều nên giữ ít (0,15) để không che map; thông hẹp hơn (0,22);
        /// cây khô trụi lá không che gì nên giữ nhiều (0,35)
        /// </summary>
        static readonly Dictionary<string, ThemeDef> THEMES = new Dictionary<string, ThemeDef>
        {
            // Thanh Trúc Lâm: cây lá rộng, bụi xanh, cỏ, đá, gốc cây
            ["bamboo"] = new ThemeDef
            {
                Tall = new Dictionary<string, (string[], float)> { ["bamboo"] = (A("cay_a", "cay_b"), 0.15f) },
                Low = A("bui", "bui", "bui", "co", "co", "co", "da", "goc"),
                Other = new Dictionary<string, string[]> { ["bush"] = A("bui", "bui", "co"), ["rock"] = A("da", "da", "da", "goc") }, Decor = "co",
            },
            // Hắc Phong Lĩnh: thông, cây khô, bụi và cỏ úa, đá
            ["ridge"] = new ThemeDef
            {
                Tall = new Dictionary<string, (string[], float)> { ["pine"] = (A("thong_a", "thong_b"), 0.22f), ["deadtree"] = (A("kho_a"), 0.35f) },
                Low = A("bui_kho", "bui_kho", "co_kho", "co_kho", "da", "da", "goc"),
                Other = new Dictionary<string, string[]> { ["bush"] = A("bui_kho", "co_kho"), ["rock"] = A("da") }, Decor = "co_kho",
            },
            // Cổ Mộ Hoang: cây khô, bia mộ, đá, cỏ úa
            ["grave"] = new ThemeDef
            {
                Tall = new Dictionary<string, (string[], float)> { ["deadtree"] = (A("kho_a"), 0.35f) },
                Low = A("co_kho", "co_kho", "da", "goc", "bia"),
                Other = new Dictionary<string, string[]> { ["grave"] = A("bia", "bia", "da"), ["rock"] = A("da") }, Decor = "co_kho",
            },
            // Hàn Băng Cốc: thông phủ tuyết, bụi phủ tuyết, đá băng
            ["snow"] = new ThemeDef
            {
                Tall = new Dictionary<string, (string[], float)> { ["snowpine"] = (A("thong_tuyet_a", "thong_tuyet_b"), 0.22f) },
                Low = A("bui_tuyet", "bui_tuyet", "da_bang"),
                Other = new Dictionary<string, string[]> { ["icerock"] = A("da_bang") },
            },
            // Huyết Liên Đàn: phong lá đỏ, bụi và cỏ úa, đá
            ["blood"] = new ThemeDef
            {
                Tall = new Dictionary<string, (string[], float)> { ["maple"] = (A("phong_a", "phong_b"), 0.15f) },
                Low = A("bui_kho", "co_kho", "co_kho", "da", "goc"),
                Other = new Dictionary<string, string[]> { ["rock"] = A("da", "da", "bia") }, Decor = "co_kho",
            },
        };
        public static bool Handles(string theme) => theme != null && THEMES.ContainsKey(theme);

        static readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();
        Transform root; bool on; ThemeDef th;
        /// <summary>Cây cao (có bóng riêng): tổng x + y của gốc, hộp bao trên màn hình, đang mờ hay không; để làm mờ khi che người chơi</summary>
        sealed class Tall { public SpriteRenderer R; public float Sum; public Bounds Box; public bool Faded; }
        readonly List<Tall> talls = new List<Tall>();
        /// <summary>Độ đặc của cây đang che người chơi</summary>
        const float FADE_A = 0.32f;

        /// <summary>
        /// Người chơi đứng sau tán cây thì cây đó mờ đi để vẫn thấy nhân vật và hiệu ứng chiêu (như nhà trong trấn). foot là chỗ ngang
        /// ngực người chơi trên màn hình, sum là x + y của người chơi; cây "ở trước" khi gốc nó có x + y lớn hơn.
        /// </summary>
        public void Fade(Vector3 foot, double sum)
        {
            for (int i = 0; i < talls.Count; i++)
            {
                var t = talls[i]; var b = t.Box;
                bool f = sum < t.Sum - 0.4f && foot.x > b.min.x + 0.25f && foot.x < b.max.x - 0.25f && foot.y > b.min.y + 0.5f && foot.y < b.max.y + 0.2f;
                if (f == t.Faded) continue; t.Faded = f;
                t.R.color = new Color(1, 1, 1, f ? FADE_A : 1);
            }
        }
        public int Count { get; private set; }

        static Sprite Spr(string name, Vector2 piv, float ppu = PPU)
        {
            if (sprites.TryGetValue(name, out var s) && s) return s;
            var t = Resources.Load<Texture2D>("Nature2D/" + name);
            if (t == null) { sprites[name] = null; return null; }
            s = Sprite.Create(t, new Rect(0, 0, t.width, t.height), piv, ppu, 0, t.isReadable ? SpriteMeshType.Tight : SpriteMeshType.FullRect);
            s.name = "flora " + name; return sprites[name] = s;
        }

        /// <summary>Bắt đầu một map: vật mới gắn dưới mapRoot (WorldView hủy mapRoot khi dựng lại map)</summary>
        public void Begin(Transform mapRoot, string theme)
        {
            root = new GameObject("Flora2D").transform; root.SetParent(mapRoot, false);
            th = theme != null && THEMES.TryGetValue(theme, out var t) ? t : null;
            on = th != null && Spr("cay_a", DEFS["cay_a"].Piv) != null; Count = 0; talls.Clear();
        }

        static uint Mix(uint h) { h ^= h >> 16; h *= 0x7feb352du; h ^= h >> 15; h *= 0x846ca68bu; h ^= h >> 16; return h; }
        static uint Hash(double x, double y) => Mix((uint)(int)(x * 37.0) * 73856093u ^ (uint)(int)(y * 37.0) * 19349663u ^ 0x2545f491u);
        static float Unit(uint h) => (h & 0xffffff) / 16777216f;

        /// <summary>Thêm vật theo Prop.Kind của map; false khi kind này không có tranh 2D (bên gọi vẽ kiểu cũ)</summary>
        public bool Add(string kind, double x, double y, double v, double s)
        {
            if (!on || kind == null) return false;
            uint h = Hash(x, y); float u = Unit(h), u2 = Unit(Mix(h + 11)), k = 0.88f + 0.3f * Unit(Mix(h + 23)); bool flip = (Mix(h + 5) & 1) == 0;
            string pick;
            if (th.Tall.TryGetValue(kind, out var tall))
                pick = u < tall.keep ? tall.picks[(int)(u2 * tall.picks.Length) % tall.picks.Length] : th.Low[(int)(u2 * th.Low.Length) % th.Low.Length];
            else if (th.Other != null && th.Other.TryGetValue(kind, out var os)) pick = os[(int)(u2 * os.Length) % os.Length];
            else return false;
            float sc = (float)s * k * (pick.StartsWith("co") ? 1.5f : pick.StartsWith("da") || pick == "goc" || pick == "bia" ? 1.15f : 1f);
            Place(DEFS[pick], x, y, sc, flip);
            return true;
        }

        /// <summary>Khóm cỏ cao lác đác trên ô trống (không chặn, không nước, xa đường mòn); mức Thấp thưa một nửa</summary>
        public void Decor(MapRt m)
        {
            if (!on || th.Decor == null) return;
            int n = (int)m.N; var dd = DEFS[th.Decor]; float dens = Quality.Low ? 0.018f : 0.035f;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    int i = y * n + x;
                    if (m.Block[i] != 0 || m.Water[i] != 0 || m.Road[i] < 1.4f) continue;
                    uint h = Hash(x + 0.41, y + 0.77);
                    if (Unit(h) >= dens) continue;
                    uint h2 = Mix(h ^ 0x9e3779b9u);
                    Place(dd, x + 0.2 + 0.6 * Unit(h2), y + 0.2 + 0.6 * Unit(Mix(h2)), 0.9f + 0.6f * Unit(Mix(h2 + 3)), (h2 & 1) == 0);
                }
        }

        void Place(Def d, double x, double y, float scale, bool flip)
        {
            var spr = Spr(d.Tex, d.Piv); if (spr == null) return;
            var go = new GameObject(d.Tex); var t = go.transform; t.SetParent(root, false);
            t.position = Iso.W(x, y); t.localScale = new Vector3(flip ? -scale : scale, scale, 1);
            var r = go.AddComponent<SpriteRenderer>(); r.sprite = spr; r.sortingOrder = Iso.Order(x, y);
            if (Shapes.SpriteMat) r.sharedMaterial = Shapes.SpriteMat;
            if (d.Shadow != null)
            {
                var ss = Spr(d.Shadow, P_SHADOW, PPU / 2);
                if (ss != null)
                {
                    var sg = new GameObject("bong"); sg.transform.SetParent(t, false);
                    var sr = sg.AddComponent<SpriteRenderer>(); sr.sprite = ss; sr.sortingOrder = SHADOW_ORDER;
                    if (Shapes.SpriteMat) sr.sharedMaterial = Shapes.SpriteMat;
                }
                talls.Add(new Tall { R = r, Sum = (float)(x + y), Box = r.bounds });
            }
            Count++;
        }
    }
}
