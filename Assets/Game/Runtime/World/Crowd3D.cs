using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>
    /// NPC trong trấn và quái hình người dựng 3D bằng <see cref="Humanoid3D"/> (thân Quaternius, tóc, áo hanfu màu theo Look).
    /// Chỉ dựng cho actor trong vùng máy quay cộng lề; ra khỏi vùng, actor biến mất hay đổi map thì trả model về pool theo biến thể
    /// (giới tính, tóc) để dùng lại; mỗi khung dựng mới tối đa BUILD_PER_FRAME model, còn lại tạm là chấm tròn.
    /// Quái hình người: Look.Body == "human" (gồm cả Hình nhân gỗ). Hồn ma (Body "ghost") cũng dựng hình người: áo dài bậc 5 màu nhạt,
    /// da tái, dải tối và viền sáng màu lạnh, lơ lửng trên mặt đất (shader không trộn alpha nên không làm trong suốt).
    /// Mũ, râu, binh khí cầm tay theo Look.Hat, Beard, Weapon do <see cref="CrowdProps"/> dựng; da theo Look.Skin (xác sống xám lục).
    /// Quái thú dựng bằng <see cref="Beast3D"/> từ BeastKit, pool theo id quái: id có trong <see cref="BEAST_MODEL"/> thì theo bảng, còn lại
    /// chọn model theo Look (<see cref="BeastModel"/>), nên không loài nào rơi về chấm tròn trừ khi BeastKit thiếu model.
    /// Kiểu dáng của mỗi loại quái, mỗi NPC tính một lần rồi giữ trong <see cref="Style"/> (không cấp phát mỗi khung).
    /// Boss lấp lánh (LacKiemToon _Shimmer = 1), tinh anh lấp lánh nhẹ (ELITE_SHIMMER).
    /// Chỉ đọc state của Game (quy tắc 3); WorldView gọi Begin, Npc/Mob cho từng actor, End mỗi khung.
    /// </summary>
    public sealed class Crowd3D
    {
        /// <summary>Bộ tài nguyên NPC, quái (CharacterImport dựng); thiếu thì dùng HeroKit của người chơi (thân nam, tóc dài)</summary>
        public const string KIT_NAM = "Characters/ActorKit_Nam", KIT_NU = "Characters/ActorKit_Nu";
        /// <summary>Số model dựng mới tối đa mỗi khung (lấy từ pool không tính)</summary>
        const int BUILD_PER_FRAME = 2;
        /// <summary>Số model rảnh giữ lại cho mỗi biến thể</summary>
        const int POOL_MAX = 10;
        /// <summary>Tổng số model rảnh giữ lại qua các lần đổi map (Trim)</summary>
        const int POOL_TOTAL = 40, BEAST_POOL_TOTAL = 30;
        /// <summary>Lề quanh khung máy quay (đơn vị Unity): vào trong lề nhỏ thì dựng, ra ngoài lề lớn thì trả pool</summary>
        const float MARGIN_IN = 1.2f, MARGIN_OUT = 3f;
        /// <summary>NPC quay mặt về người chơi khi người chơi trong bán kính này (ô sim)</summary>
        const float NEAR = 4.5f;
        /// <summary>Hướng nghỉ của NPC: nhìn về phía máy quay (+x, +y của sim)</summary>
        const double REST_DIR = Math.PI / 4;
        const string HAIR_DEFAULT = "#2e2724";

        /// <summary>
        /// NPC → (nữ, kiểu tóc). Dữ liệu NPCS chưa có Look.Female nên giới tính ghi ở đây (Dược sư Tố Vân là nữ); Look.Female có thì theo Look.
        /// NPC không có trong bảng: nam, Hair_SimpleParted. Màu tóc theo Look.Hair, không có thì nâu đen.
        /// </summary>
        static readonly Dictionary<string, (bool Female, string Hair)> NPC_LOOK = new Dictionary<string, (bool, string)>
        {
            ["truongtran"] = (false, "Hair_SimpleParted"),
            ["thoren"] = (false, "Hair_SimpleParted"),
            ["duocsu"] = (true, "Hair_Buns"),
            ["thuongnhan"] = (false, "Hair_SimpleParted"),
            ["sugia"] = (false, "Hair_Long"),
            ["huyenco"] = (false, "Hair_SimpleParted"),
            ["bangtruyna"] = (false, "Hair_Long"),
        };
        /// <summary>Kiểu tóc theo Look.HairStyle (0 đến 2)</summary>
        static readonly string[] HAIRS = { "Hair_SimpleParted", "Hair_Long", "Hair_Buns" };
        /// <summary>Quái mặc áo ngắn bậc 0 (sơn tặc, thổ phỉ); quái hình người khác mặc giao lĩnh bậc 1</summary>
        static readonly HashSet<string> MOB_TIER0 = new HashSet<string> { "honhan", "sontac", "thophi", "cungthu" };
        /// <summary>Look.Weapon đánh bằng đòn chém (Sword_Attack); loại khác (vuốt, tay không) đánh quyền; quái có đạn (Proj) tung chiêu</summary>
        static readonly HashSet<string> SWING = new HashSet<string> { "blade", "sword", "axe", "staff", "hammer", "spear", "saber", "pole", "club", "dagger" };
        /// <summary>Binh khí chiến trận: người đội mũ quan mà cầm một trong các món này thì dựng thành lính (MakeStyle)</summary>
        static readonly HashSet<string> SOLDIER_WEAPON = new HashSet<string> { "blade", "saber", "sword", "axe", "staff", "spear", "bow", "hammer" };
        static readonly Color BOSS = Iso.Hex("#ffcf3d"), ELITE = Iso.Hex("#ff9a3d");
        /// <summary>Cường độ lấp lánh của tinh anh (boss là 1)</summary>
        const float ELITE_SHIMMER = 0.35f;

        /// <summary>Id quái → model trong BeastKit (tên tệp FBX ở Quaternius/Animals); quái không có ở đây chọn theo Look (BeastModel)</summary>
        static readonly Dictionary<string, string> BEAST_MODEL = new Dictionary<string, string>
        {
            ["heo"] = "Pig", ["soi"] = "Wolf", ["langvuong"] = "Wolf", ["ran"] = "Snake", ["nhen"] = "Spider",
        };

        /// <summary>
        /// Model thú cho quái không có trong BEAST_MODEL: rắn và trùng (thú cưng) dùng Snake, nhện và bọ cạp dùng Spider (bọ cạp thêm đuôi,
        /// càng ở Beast3D), thú bốn chân có nanh (Look.Tusk) dùng Pig, mọi thú khác dùng Wolf (gấu, hổ đổi dáng theo Look.Bear, Stripes).
        /// </summary>
        public static string BeastModel(string id, Look l)
        {
            if (id != null && BEAST_MODEL.TryGetValue(id, out var m)) return m;
            switch (l?.Body)
            {
                case "snake": case "worm": return "Snake";
                case "spider": case "scorpion": return "Spider";
                default: return l?.Tusk == true ? "Pig" : "Wolf";
            }
        }

        /// <summary>Thân dựng hình người: người và hồn ma</summary>
        public static bool HumanBody(Look l) => l != null && (l.Body == "human" || l.Body == "ghost" || l.Body == null);

        /// <summary>Tông da trung bình của texture thân Quaternius (sRGB), để đổi Look.Skin thành màu nhân</summary>
        static readonly Color SKIN_BASE = Iso.Hex("#a07050");
        /// <summary>Dải tối màu lạnh của hồn ma</summary>
        static readonly Color GHOST_SHADE = new Color(0.42f, 0.62f, 0.74f, 1);
        /// <summary>Hồn ma lơ lửng: độ cao trung bình và biên độ dập dềnh (phần chiều cao người), tần số (rad mỗi giây)</summary>
        const float HOVER = 0.11f, HOVER_AMP = 0.04f, HOVER_W = 2.1f;

        /// <summary>Kiểu dáng của một loại quái hay một NPC, suy từ Look một lần</summary>
        public sealed class Style
        {
            /// <summary>Dựng hình người (Humanoid3D); false là thú (Beast3D)</summary>
            public bool Human, Ghost, Fem, Beard;
            /// <summary>Tóc (Humanoid3D.NO_HAIR là không tóc), khóa pool, mũ, binh khí, khóa lưới mũ cộng râu, khóa lưới binh khí (null: không có)</summary>
            public string Hair, PoolKey, Hat, Weapon, HeadKey, WpnKey;
            /// <summary>Bậc áo Hanfu: 0 áo ngắn, 1 giao lĩnh, 4 áo dài quan, 5 trường bào</summary>
            public int Tier;
            public Color Robe, Trim, C3, HairCol, Skin = Color.white, Shade = Humanoid3D.SHADE;
            /// <summary>Thú: model trong BeastKit, khóa pool, hệ số cỡ thêm (trùng nhỏ)</summary>
            public string Model, BeastKey;
            public float SizeK = 1;
        }

        static readonly Dictionary<string, Style> mobStyles = new Dictionary<string, Style>(), npcStyles = new Dictionary<string, Style>(),
            bodyStyles = new Dictionary<string, Style>();

        /// <summary>Kiểu dáng của quái theo id (Look của tinh anh chỉ khác Scale nên dùng chung); actor không có Def thì theo Look.Body</summary>
        public static Style StyleOf(Actor a)
        {
            // Đồng đội bot không có Def: mỗi người một kiểu dáng theo màu phái, khóa theo tên
            string id = a.Def?.Id ?? (a.Kind == "ally" ? "ally:" + a.Name : null);
            if (id != null)
            {
                if (!mobStyles.TryGetValue(id, out var st)) mobStyles[id] = st = MakeStyle(a.Def?.Look ?? a.Look, id, true);
                return st;
            }
            string body = a.Look?.Body ?? "human";
            if (!bodyStyles.TryGetValue(body, out var sb)) bodyStyles[body] = sb = MakeStyle(a.Look, "than-" + body, true);
            return sb;
        }

        public static Style StyleOf(NpcDef q)
        {
            if (!npcStyles.TryGetValue(q.Id, out var st)) npcStyles[q.Id] = st = MakeStyle(q.Look, q.Id, false);
            return st;
        }

        /// <summary>Suy kiểu dáng từ Look. mob: quái (false là NPC trong thành). Hàm thuần, không đụng tài nguyên, nên soi được ngoài game</summary>
        public static Style MakeStyle(Look l, string id, bool mob)
        {
            var st = new Style();
            if (mob && !HumanBody(l) && l != null)
            {
                st.Model = BeastModel(id, l); st.BeastKey = id;
                if (l.Body == "worm") st.SizeK = 0.6f;
                return st;
            }
            st.Human = true; st.Ghost = l?.Body == "ghost";
            string hat = st.Ghost ? null : l?.Hat, w = st.Ghost ? null : l?.Weapon;
            // Mũ quan đi với binh khí chiến trận là lính, vệ binh, võ quan: đội mũ trụ, mặc áo ngắn thay cho mũ cánh chuồn và áo dài
            if (hat == "official" && w != null && SOLDIER_WEAPON.Contains(w)) hat = "helmet";
            // Look.Weapon "staff" là binh khí cán dài nói chung: lính, thợ săn (mũ trụ, mũ trùm) cầm thương; kẻ đội khăn, nón lá cầm gậy trơn;
            // còn lại (đạo sĩ, pháp sư, người già) cầm trượng có ngọc
            if (w == "staff") w = hat == "helmet" || hat == "hood" ? "spear" : hat == "band" || hat == "straw" ? "pole" : "staff";
            // Hồn ma mặc định thân nữ (tóc xõa, trường bào), trừ khi Look ghi rõ Female = false
            bool fem = st.Ghost ? l.Female != false : l?.Female == true; string hair = null;
            if (!mob && NPC_LOOK.TryGetValue(id, out var nl)) { fem = l?.Female != null ? l.Female == true : nl.Female; hair = nl.Hair; }
            // Tóc: Look.HairStyle ghi rõ thì theo; mũ che kín đầu thì không gắn tóc (khỏi đâm xuyên mũ); rồi tới bảng NPC, rồi theo mũ
            if (l?.HairStyle != null) hair = HAIRS[Mathf.Clamp((int)l.HairStyle.Value, 0, HAIRS.Length - 1)];
            else if (CrowdProps.HidesHair(hat)) hair = Humanoid3D.NO_HAIR;
            else if (hair == null)
                hair = st.Ghost || hat == "long" || hat == "crown" ? "Hair_Long" : fem ? (hat == null ? "Hair_Buns" : "Hair_Long") : "Hair_SimpleParted";
            st.Fem = fem; st.Hair = hair; st.Hat = hat; st.Beard = l?.Beard == true && !fem && !st.Ghost;
            st.Weapon = w != null && CrowdProps.WEAPONS.Contains(w) ? w : null;
            // Bậc áo theo vai: hồn ma và vua chúa trường bào, quan lại và nhà sư áo dài, kẻ đội khăn, nón lá, mũ trụ đi đánh nhau áo ngắn
            st.Tier = st.Ghost ? 5 : mob && MOB_TIER0.Contains(id) ? 0 : hat == "official" || hat == "monk" ? 4 : hat == "crown" ? 5
                : hat == "band" || hat == "helmet" || (mob && hat == "straw") ? 0 : 1;
            string c1 = l?.C1 ?? (mob ? "#7c5a3a" : "#8a7a62"), c2 = l?.C2 ?? (mob ? "#40291d" : "#4a3e30"), c3 = l?.C3 ?? (mob ? "#c9a24a" : "#e8c46a");
            string hc = l?.Hair ?? (st.Ghost ? "#e6eeee" : HAIR_DEFAULT);
            st.Robe = Iso.Hex(c1); st.Trim = Iso.Hex(c2); st.C3 = Iso.Hex(c3); st.HairCol = Iso.Hex(hc);
            if (st.Ghost) { st.Skin = SkinTint(Color.Lerp(st.Robe, Color.white, 0.55f)); st.Shade = GHOST_SHADE; }
            else if (l?.Skin != null) st.Skin = SkinTint(Iso.Hex(l.Skin));
            st.PoolKey = (fem ? "nu/" : "nam/") + (hair.Length == 0 ? "troc" : hair) + "/" + st.Tier;
            bool hasHat = hat != null && hat != "monk" && CrowdProps.HATS.Contains(hat);
            if (hasHat || st.Beard) st.HeadKey = (hasHat ? hat : "-") + (st.Beard ? "|rau|" : "|") + c1 + c2 + c3 + hc;
            if (!hasHat) st.Hat = null;
            if (st.Weapon != null) st.WpnKey = st.Weapon + "|" + c2 + c3;
            return st;
        }

        /// <summary>Màu nhân để da (texture tông SKIN_BASE) ra gần màu target: chia trong không gian tuyến tính, pha 85%, chặn 0,3 đến 10 (texture da gần như không có xanh lam)</summary>
        static Color SkinTint(Color target)
        {
            Color t = target.linear, b = SKIN_BASE.linear;
            float K(float x, float y) => Mathf.Clamp(Mathf.Lerp(1, x / Mathf.Max(0.02f, y), 0.85f), 0.3f, 10f);
            return new Color(K(t.r, b.r), K(t.g, b.g), K(t.b, b.b), 1).gamma;
        }

        sealed class Slot
        {
            public Humanoid3D H; public Beast3D B; public Jx2Actor J; public HeroMotion M;
            /// <summary>Thú: giây từ lúc chết (ngã nghiêng khi thiếu clip chết), pha nhún khi thiếu clip đi</summary>
            public float DeadT, Phase;
            public bool Seen, Snap;
            public float Yaw, Spd, Size;
            public int CastSerial, HitSerial;
            public string LastState; public double LastStateT, LastFlash;
            public int Tier; public Color Robe, Trim, Glow; public float GlowK;
            public Style St;
        }

        readonly Transform root;
        readonly HeroKit male, female;
        readonly Dictionary<string, Slot> npcs = new Dictionary<string, Slot>();
        readonly Dictionary<double, Slot> mobs = new Dictionary<double, Slot>();
        readonly Dictionary<string, Stack<Humanoid3D>> pool = new Dictionary<string, Stack<Humanoid3D>>();
        /// <summary>Bộ thú (null thì quái thú giữ chấm tròn) và pool thú theo id quái</summary>
        readonly BeastKit beasts;
        readonly Dictionary<string, Stack<Beast3D>> beastPool = new Dictionary<string, Stack<Beast3D>>();
        /// <summary>Model gốc JX2 (Look.Model "jx2:…", Jx2Actor): pool theo khóa model, khóa dựng lỗi thì không thử lại</summary>
        readonly Dictionary<string, Stack<Jx2Actor>> jxPool = new Dictionary<string, Stack<Jx2Actor>>();
        readonly HashSet<string> jxBroken = new HashSet<string>();
        /// <summary>Loài có model lỗi khi dựng: không thử lại mỗi khung</summary>
        readonly HashSet<string> beastBroken = new HashSet<string>();
        /// <summary>Mũ, râu, binh khí của từng model người (null: model không gắn được); shader toon cho đồ gắn ngoài</summary>
        readonly Dictionary<Humanoid3D, CrowdProps> propsOf = new Dictionary<Humanoid3D, CrowdProps>();
        readonly Shader toon;
        readonly List<string> goneN = new List<string>();
        readonly List<double> goneM = new List<double>();
        Vector3 camPos; float halfW, halfH, dt;
        int budget;
        bool broken;

        Crowd3D(Transform parent, HeroKit m, HeroKit f, BeastKit b)
        {
            male = m; female = f; beasts = b;
            toon = Resources.Load<Shader>("LacKiemToon") ?? Shader.Find("LacKiem/Toon");
            root = new GameObject("Crowd3D").transform; root.SetParent(parent, false);
        }

        /// <summary>Nạp bộ tài nguyên; không có thì trả null và WorldView giữ chấm tròn</summary>
        public static Crowd3D Create(Transform parent)
        {
            var m = Resources.Load<HeroKit>(KIT_NAM);
            if (m == null || m.Body == null) m = Resources.Load<HeroKit>(HeroKit.PATH);
            if (m == null || m.Body == null) return null;
            var f = Resources.Load<HeroKit>(KIT_NU);
            if (f == null || f.Body == null) f = m;
            return new Crowd3D(parent, m, f, Resources.Load<BeastKit>(BeastKit.PATH));
        }

        /// <summary>Quái dựng 3D: hình người theo Look.Body</summary>
        public static bool IsHuman(Actor a) => a.Kind == "mob" && a.Look != null && a.Look.Body == "human";

        /* ---------- Mỗi khung ---------- */

        public void Begin(Camera cam, float dt)
        {
            this.dt = dt; budget = BUILD_PER_FRAME;
            camPos = cam.transform.position; halfH = cam.orthographicSize; halfW = halfH * cam.aspect;
            foreach (var s in npcs.Values) s.Seen = false;
            foreach (var s in mobs.Values) s.Seen = false;
        }

        /// <summary>Trả về pool những model không được vẽ trong khung này</summary>
        public void End()
        {
            goneN.Clear(); goneM.Clear();
            foreach (var kv in npcs) if (!kv.Value.Seen) goneN.Add(kv.Key);
            foreach (var kv in mobs) if (!kv.Value.Seen) goneM.Add(kv.Key);
            foreach (var id in goneN) { Release(npcs[id]); npcs.Remove(id); }
            foreach (var id in goneM) { Release(mobs[id]); mobs.Remove(id); }
        }

        /// <summary>Đổi map: trả mọi model về pool</summary>
        public void ReleaseAll()
        {
            foreach (var s in npcs.Values) Release(s);
            foreach (var s in mobs.Values) Release(s);
            npcs.Clear(); mobs.Clear();
            Trim();
        }

        /// <summary>
        /// Đổi map: pool giờ chia theo nhiều biến thể hơn (giới tính, tóc, bậc áo; thú theo id quái), nên đi qua nhiều map thì model rảnh
        /// dồn lại. Giữ tổng số model rảnh dưới POOL_TOTAL (người) và BEAST_POOL_TOTAL (thú), hủy bớt ở các ngăn đông nhất trước.
        /// </summary>
        void Trim()
        {
            int total = 0;
            foreach (var st in pool.Values) total += st.Count;
            for (int keep = POOL_MAX - 1; total > POOL_TOTAL && keep >= 0; keep--)
                foreach (var st in pool.Values)
                    while (st.Count > keep && total > POOL_TOTAL) { var h = st.Pop(); propsOf.Remove(h); UnityEngine.Object.Destroy(h.gameObject); total--; }
            total = 0;
            foreach (var st in beastPool.Values) total += st.Count;
            for (int keep = POOL_MAX - 1; total > BEAST_POOL_TOTAL && keep >= 0; keep--)
                foreach (var st in beastPool.Values)
                    while (st.Count > keep && total > BEAST_POOL_TOTAL) { UnityEngine.Object.Destroy(st.Pop().gameObject); total--; }
            total = 0;
            foreach (var st in jxPool.Values) total += st.Count;
            for (int keep = POOL_MAX - 1; total > BEAST_POOL_TOTAL && keep >= 0; keep--)
                foreach (var st in jxPool.Values)
                    while (st.Count > keep && total > BEAST_POOL_TOTAL) { UnityEngine.Object.Destroy(st.Pop().gameObject); total--; }
        }

        /// <summary>Độ cao đỉnh đầu (đơn vị Unity trên mặt đất) của NPC đang hiện 3D, cộng khe cho nhãn</summary>
        public bool NpcHead(string id, out float z)
        {
            if (npcs.TryGetValue(id, out var s)) { z = s.J != null ? s.J.HeadZ(s.Size) : Head(s.Size); return true; }
            z = 0; return false;
        }

        public bool MobHead(double id, out float z)
        {
            if (mobs.TryGetValue(id, out var s))
            {
                z = s.J != null ? s.J.HeadZ(s.Size) : s.B != null ? s.B.HeadZ(s.Size) : Head(s.Size) + (s.St != null && s.St.Ghost ? HOVER * Hero3D.HEIGHT_UP * Iso.UP * s.Size : 0);
                return true;
            }
            z = 0; return false;
        }

        /// <summary>Độ cao đặt nhãn tên trên đầu model cỡ size (người chơi dùng size 1)</summary>
        public static float Head(float size) => Hero3D.HEIGHT_UP * Iso.UP * size + 0.1f;

        /// <summary>Cỡ model 3D: boss tối đa 1,6 lần người chơi như thiết kế (chấm tròn cũ nhân thêm nên boss tới 2,3 lần)</summary>
        public const float SIZE_MAX = 1.6f;

        /// <summary>Đủ số model 3D cùng lúc theo Quality.MaxCrowd3D (mức Thấp): con mới vẽ chấm tròn tới khi có chỗ</summary>
        bool Full => npcs.Count + mobs.Count >= Quality.MaxCrowd3D;

        bool InView(Vector3 foot, float size, bool have)
        {
            float m = have ? MARGIN_OUT : MARGIN_IN, h = Hero3D.HEIGHT_UP * Iso.UP * size;
            return Mathf.Abs(foot.x - camPos.x) < halfW + m && foot.y < camPos.y + halfH + m && foot.y + h > camPos.y - halfH - m;
        }

        /// <summary>Vẽ NPC bằng model 3D; trả false khi chưa có model (ngoài vùng máy quay, chưa tới lượt dựng) để WorldView vẽ chấm tròn</summary>
        public bool Npc(NpcDef q, Vector2 player, bool talking)
        {
            if (broken) return false;
            var l = q.Look; float size = (float)(l?.Scale ?? 1);
            npcs.TryGetValue(q.Id, out var s);
            // Model gốc JX2: có thì vẽ bằng nó, đang tải gói thì chấm tròn, máy chưa nhập thì về thân NPC chung bên dưới
            if ((s == null || s.J != null) && Jx2Actor.Parse(l?.Model, out var jk, out var jp))
            {
                int r = JxNpc(q, jk, jp, s, player, talking);
                if (r != 0) return r > 0;
            }
            if (!InView(Iso.W(q.X, q.Y), size, s != null)) return false;
            if (s == null)
            {
                if (Full) return false;
                var st = StyleOf(q);
                s = Take(st, size, st.C3, 0.35f, st.C3, 0.2f);
                if (s == null) return false;
                npcs[q.Id] = s;
            }
            s.Seen = true;

            // Người chơi lại gần thì quay mặt về phía người chơi, đi xa thì về hướng nghỉ
            double dx = player.x - q.X, dy = player.y - q.Y;
            double dir = dx * dx + dy * dy < NEAR * NEAR && dx * dx + dy * dy > 1e-4 ? Math.Atan2(dy, dx) : REST_DIR;
            float target = Iso.Yaw(dir);
            s.Yaw = s.Snap ? target : Mathf.LerpAngle(s.Yaw, target, 1 - Mathf.Exp(-dt * 5));
            s.H.Place(new Vector2((float)q.X, (float)q.Y), s.Yaw);
            s.M.Step(new HeroMotion.In { Talking = talking }, dt);
            s.H.Animate(dt, s.M.Clip, s.M.Rate, s.M.Restart);
            // Model lấy lại từ pool có thể đang giương cung dở (quái cung thủ dùng trước): NPC không bắn, trả cung về tay
            if (propsOf.TryGetValue(s.H, out var bp) && bp != null) bp.AimBow(false, dt);
            s.H.Hanfu?.SyncTint(s.Tier, s.Robe, s.Trim, s.Glow, s.GlowK);
            s.H.Gear?.Sync(l); // NPC chưa có Look.Gear thì ẩn; model lấy lại từ pool cũng tự xóa món cũ
            s.Snap = false;
            return true;
        }

        /// <summary>
        /// Vẽ một người chạy trên map không phải NPC đứng yên hay quái (kẻ hôi trái của Game.Plant): thân NPC chung theo Look, đặt ở
        /// vị trí đã nội suy, quay theo hướng chạy, đứng yên thì cúi như đang nói chuyện. Dùng chung bảng npcs nên End() tự thu hồi.
        /// </summary>
        public bool Runner(string id, Look look, Vector2 pos, double dir, bool moving, float tilesPerSec)
        {
            if (broken) return false;
            float size = (float)(look?.Scale ?? 1);
            npcs.TryGetValue(id, out var s);
            if (!InView(Iso.W(pos.x, pos.y), size, s != null)) return false;
            if (s == null)
            {
                if (Full) return false;
                if (!npcStyles.TryGetValue(id, out var st)) npcStyles[id] = st = MakeStyle(look, id, false);
                s = Take(st, size, st.C3, 0.35f, st.C3, 0.2f);
                if (s == null) return false;
                npcs[id] = s;
            }
            s.Seen = true;
            float target = Iso.Yaw(dir);
            s.Yaw = s.Snap ? target : Mathf.LerpAngle(s.Yaw, target, 1 - Mathf.Exp(-dt * 12));
            s.H.Place(pos, s.Yaw);
            float v = moving ? tilesPerSec * Iso.GROUND / (s.H.Height3 * s.Size) : 0;
            s.Spd = s.Snap ? v : Mathf.Lerp(s.Spd, v, 1 - Mathf.Exp(-dt * 10));
            s.M.Step(new HeroMotion.In { Moving = moving, Talking = !moving, Speed = s.Spd }, dt);
            s.H.Animate(dt, s.M.Clip, s.M.Rate, s.M.Restart);
            s.H.Hanfu?.SyncTint(s.Tier, s.Robe, s.Trim, s.Glow, s.GlowK);
            s.H.Gear?.Sync(look);
            s.Snap = false;
            return true;
        }

        /// <summary>Vẽ quái hình người bằng model 3D (pos: vị trí sim đã nội suy); false thì WorldView vẽ chấm tròn</summary>
        public bool Mob(Actor a, Vector2 pos)
        {
            if (broken || a.Look == null) return false;
            mobs.TryGetValue(a.Id, out var s);
            if ((s == null || s.J != null) && Jx2Actor.Parse(a.Def?.Look?.Model ?? a.Look.Model, out var jk, out var jp))
            {
                int r = JxMob(a, pos, jk, jp, s);
                if (r != 0) return r > 0;
            }
            var st = s?.St ?? StyleOf(a);
            if (!st.Human) return Beast(a, pos, s, st);
            float size = Mathf.Min(WorldView.SizeOf(a), SIZE_MAX);
            if (!InView(Iso.W(pos.x, pos.y), size, s != null)) return false;
            if (s == null)
            {
                if (Full) return false;
                bool boss = a.Def?.Boss == true, elite = a.Elite == true;
                var c3 = st.C3;
                // Hồn ma: viền sáng lạnh mạnh và linh mạch sáng rõ thay cho độ trong suốt
                Color rim = boss ? BOSS : elite ? ELITE : c3; float rimK = boss ? 0.75f : elite ? 0.55f : st.Ghost ? 0.85f : 0.2f;
                s = Take(st, size, boss ? BOSS : c3, boss || st.Ghost ? 1f : elite ? 0.7f : 0.3f, rim, rimK);
                if (s == null) return false;
                s.H.SetShimmer(boss ? 1 : elite ? ELITE_SHIMMER : 0);
                mobs[a.Id] = s;
                s.LastState = a.State; s.LastStateT = a.StateT; s.LastFlash = a.Flash ?? 0;
            }
            s.Seen = true;

            float target = Iso.Yaw(a.Dir);
            s.Yaw = s.Snap ? target : Mathf.LerpAngle(s.Yaw, target, 1 - Mathf.Exp(-dt * 12));
            s.H.Place(pos, s.Yaw);
            if (st.Ghost)
            {
                // Lơ lửng: nâng model theo trục đứng của chính nó (đã nghiêng theo Iso.Tilt), dập dềnh chậm; chết thì hạ xuống đất
                bool down = a.State == "dead" || a.Hp <= 0;
                s.Phase += dt; s.DeadT = Mathf.MoveTowards(s.DeadT, down ? 1 : 0, dt * 3);
                var tr = s.H.transform;
                tr.position += tr.up * ((HOVER + HOVER_AMP * Mathf.Sin(s.Phase * HOVER_W + (float)a.Id)) * (1 - s.DeadT) * s.H.Height3 * s.Size);
            }

            // Tốc độ của nhịp sim vừa qua, đổi ra chiều cao người mỗi giây (như Hero3D)
            double vx = (a.X - a.Px) / App.DT, vy = (a.Y - a.Py) / App.DT;
            float v = (float)Math.Sqrt(vx * vx + vy * vy) * Iso.GROUND / (s.H.Height3 * s.Size);
            s.Spd = s.Snap ? v : Mathf.Lerp(s.Spd, v, 1 - Mathf.Exp(-dt * 10));

            // Đòn mới: vào trạng thái cast, hoặc stateT lùi lại (đòn nối liền đòn)
            bool cast = a.State == "cast";
            if (cast && (s.LastState != "cast" || a.StateT < s.LastStateT - 1e-9)) s.CastSerial++;
            s.LastState = a.State; s.LastStateT = a.StateT;
            double fl = a.Flash ?? 0;
            if (fl > s.LastFlash + 1e-6) s.HitSerial++;
            s.LastFlash = fl;
            s.H.SetFlash(fl > 0 ? 0.55f * Mathf.Clamp01((float)(fl / 0.12)) : 0);

            var w = st.Weapon;
            s.M.Step(new HeroMotion.In
            {
                Dead = a.State == "dead" || a.Hp <= 0, Casting = cast, Moving = a.State == "move",
                Attack = a.Def?.Proj == null, Armed = w != null && SWING.Contains(w),
                CastSerial = s.CastSerial, HitSerial = s.HitSerial, CastDur = a.CastDur, ImpactAt = MobImpact(a.CastDur), Speed = s.Spd,
            }, dt);
            s.H.Animate(dt, s.M.Clip, s.M.Rate, s.M.Restart);
            // Quái cầm cung (Phỉ cung thủ…) giương cung dựng đứng lúc bắn như người chơi (CrowdProps.AimBow)
            if (w == "bow" && propsOf.TryGetValue(s.H, out var bp) && bp != null) bp.AimBow(cast && a.Hp > 0, dt);
            s.H.Hanfu?.SyncTint(s.Tier, s.Robe, s.Trim, s.Glow, s.GlowK);
            s.H.Gear?.Sync(a.Look);
            s.Snap = false;
            return true;
        }

        /// <summary>Mốc trúng của quái: nhịp đầu tiên stateT ≥ 50% castDur (Director, timing.ts), cộng dồn DT như sim</summary>
        static double MobImpact(double castDur)
        {
            double t = 0, goal = castDur * 0.5; int n = 0;
            while (t < goal && n < 400) { t += App.DT; n++; }
            return n * App.DT;
        }

        /* ---------- Quái thú ---------- */

        /// <summary>Vẽ quái thú bằng model 3D (model theo Style); false thì WorldView vẽ chấm tròn</summary>
        bool Beast(Actor a, Vector2 pos, Slot s, Style st)
        {
            string id = st.BeastKey, modelName = st.Model;
            if (beasts == null || id == null || modelName == null || beastBroken.Contains(id)) return false;
            float size = Mathf.Min(WorldView.SizeOf(a) * st.SizeK, SIZE_MAX);
            if (!InView(Iso.W(pos.x, pos.y), size, s != null)) return false;
            bool boss = a.Def?.Boss == true, elite = a.Elite == true;
            if (s == null)
            {
                if (Full) return false;
                Beast3D b = null;
                if (beastPool.TryGetValue(id, out var bst) && bst.Count > 0) { b = bst.Pop(); b.gameObject.SetActive(true); b.ResetMotion(); }
                else
                {
                    if (budget <= 0) return false;
                    budget--;
                    var go = new GameObject("thu " + id);
                    go.transform.SetParent(root, false);
                    b = Beast3D.Build(go, beasts.Find(modelName), a.Def?.Look ?? a.Look, "quái " + id);
                    if (b == null)
                    {
                        UnityEngine.Object.Destroy(go); beastBroken.Add(id);
                        Debug.LogWarning($"[LacKiem] BeastKit thiếu model {modelName} hoặc model lỗi: quái {id} giữ chấm tròn.");
                        return false;
                    }
                    b.Key = id;
                }
                var l = a.Look;
                b.SetSize(size); b.SetFlash(0);
                b.SetRim(boss ? BOSS : elite ? ELITE : Iso.Hex(l.C3 ?? "#e8dcc0"), boss ? 0.75f : elite ? 0.55f : 0.2f);
                b.SetShimmer(boss ? 1 : elite ? ELITE_SHIMMER : 0);
                s = new Slot { B = b, M = new HeroMotion(b.RoleLen), Snap = true, Size = size, St = st };
                mobs[a.Id] = s;
                s.LastState = a.State; s.LastStateT = a.StateT; s.LastFlash = a.Flash ?? 0;
            }
            s.Seen = true;
            var B = s.B;

            float target = Iso.Yaw(a.Dir);
            s.Yaw = s.Snap ? target : Mathf.LerpAngle(s.Yaw, target, 1 - Mathf.Exp(-dt * 12));
            B.Place(pos, s.Yaw);

            // Tốc độ đổi ra chiều dài thân mỗi giây (HeroMotion so với ngưỡng đi, chạy)
            double vx = (a.X - a.Px) / App.DT, vy = (a.Y - a.Py) / App.DT;
            float v = (float)Math.Sqrt(vx * vx + vy * vy) * Iso.GROUND / (B.Len3 * s.Size);
            s.Spd = s.Snap ? v : Mathf.Lerp(s.Spd, v, 1 - Mathf.Exp(-dt * 10));

            bool cast = a.State == "cast", dead = a.State == "dead" || a.Hp <= 0, moving = a.State == "move";
            if (cast && (s.LastState != "cast" || a.StateT < s.LastStateT - 1e-9)) s.CastSerial++;
            s.LastState = a.State; s.LastStateT = a.StateT;
            double fl = a.Flash ?? 0;
            if (fl > s.LastFlash + 1e-6) s.HitSerial++;
            s.LastFlash = fl;
            B.SetFlash(fl > 0 ? 0.55f * Mathf.Clamp01((float)(fl / 0.12)) : 0);

            s.M.Step(new HeroMotion.In
            {
                Dead = dead, Casting = cast, Moving = moving, Attack = a.Def?.Proj == null, Armed = true,
                CastSerial = s.CastSerial, HitSerial = s.HitSerial, CastDur = a.CastDur, ImpactAt = MobImpact(a.CastDur), Speed = s.Spd,
            }, dt);
            // Chết mà không có clip chết: dừng clip, ngã nghiêng bằng code
            B.Animate(dt, s.M.Clip, dead && !B.HasDeath ? 0 : s.M.Rate, s.M.Restart);

            // Bù bằng code: nhún khi đi mà thiếu clip đi, lao tới khi đánh (mạnh hơn khi thiếu clip đánh), ngã khi thiếu clip chết
            float bob = 0, lunge = 0, fall = 0;
            if (dead) { s.DeadT += dt; if (!B.HasDeath) fall = Mathf.SmoothStep(0, 1, s.DeadT / 0.45f); }
            else
            {
                s.DeadT = 0;
                if (moving && !B.HasWalk) { s.Phase += dt * Mathf.Clamp(s.Spd, 0.5f, 3f) * 9; bob = 0.06f * Mathf.Abs(Mathf.Sin(s.Phase)); }
                if (cast && a.CastDur > 0) lunge = (B.HasAttack ? 0.1f : 0.25f) * Lunge((float)(a.StateT / a.CastDur));
            }
            B.Pose(bob, lunge, fall);
            s.Snap = false;
            return true;
        }

        /// <summary>Đường lao của đòn theo phần thời gian ra đòn u: lùi lấy đà, lao tới đỉnh ở 50% (mốc trúng của quái), rồi thu về</summary>
        static float Lunge(float u)
        {
            if (u < 0.3f) return -0.25f * Mathf.Sin(u / 0.3f * Mathf.PI * 0.5f);
            if (u < 0.5f) return Mathf.Lerp(-0.25f, 1, Mathf.SmoothStep(0, 1, (u - 0.3f) / 0.2f));
            return 1 - Mathf.SmoothStep(0, 1, Mathf.Clamp01((u - 0.5f) / 0.5f));
        }

        /* ---------- Model gốc JX2 ---------- */

        /// <summary>Lấy model JX2 từ pool hoặc dựng mới (tính vào BUILD_PER_FRAME); null khi hết lượt dựng, đang tải gói, khóa lỗi.
        /// missing: máy không có model này (chưa nhập, gói thiếu), bên gọi về hình cũ</summary>
        Jx2Actor TakeJx(string key, float pct, string who, out bool missing)
        {
            missing = false;
            if (jxBroken.Contains(key)) { missing = true; return null; }
            Jx2Actor j = null;
            if (jxPool.TryGetValue(key, out var st) && st.Count > 0) { j = st.Pop(); j.gameObject.SetActive(true); j.ResetMotion(); }
            else
            {
                var data = Jx2NpcKit.Get(key, out var state);
                if (state == Jx2NpcKit.State.Missing) { missing = true; return null; }
                if (state == Jx2NpcKit.State.Loading || budget <= 0) return null;
                budget--;
                var go = new GameObject("jx2 " + key);
                go.transform.SetParent(root, false);
                j = Jx2Actor.Build(go, data, pct, who);
                if (j == null)
                {
                    UnityEngine.Object.Destroy(go); jxBroken.Add(key); missing = true;
                    Debug.LogWarning($"[LacKiem] Model JX2 {key} dựng lỗi: {who} dùng hình cũ.");
                    return null;
                }
                j.Key = key;
            }
            j.SetPct(pct); j.SetFlash(0); j.SetShimmer(0);
            return j;
        }

        /// <summary>NPC bằng model JX2: 1 đã vẽ, -1 chưa vẽ được (ngoài vùng, đang tải, hết lượt dựng), 0 không có model (về hình cũ)</summary>
        int JxNpc(NpcDef q, string key, float pct, Slot s, Vector2 player, bool talking)
        {
            if (!InView(Iso.W(q.X, q.Y), 1, s != null)) return -1;
            if (s == null)
            {
                if (Full) return -1;
                var j = TakeJx(key, pct, "NPC " + q.Id, out bool missing);
                if (j == null) return missing ? 0 : -1;
                j.SetRim(Iso.Hex(q.Look?.C3 ?? "#e8c46a"), 0.15f);
                npcs[q.Id] = s = new Slot { J = j, M = new HeroMotion(j.RoleLen), Snap = true, Size = 1 };
            }
            s.Seen = true;
            double dx = player.x - q.X, dy = player.y - q.Y;
            double dir = dx * dx + dy * dy < NEAR * NEAR && dx * dx + dy * dy > 1e-4 ? Math.Atan2(dy, dx) : REST_DIR;
            float target = Iso.Yaw(dir);
            s.Yaw = s.Snap ? target : Mathf.LerpAngle(s.Yaw, target, 1 - Mathf.Exp(-dt * 5));
            s.J.Place(new Vector2((float)q.X, (float)q.Y), s.Yaw);
            s.M.Step(new HeroMotion.In { Talking = talking }, dt);
            s.J.Animate(dt, s.M.Clip, s.M.Rate, s.M.Restart);
            s.Snap = false;
            return 1;
        }

        /// <summary>Quái bằng model JX2 (đánh, trúng đòn, chết theo state sim như quái thú); mã trả như JxNpc</summary>
        int JxMob(Actor a, Vector2 pos, string key, float pct, Slot s)
        {
            bool boss = a.Def?.Boss == true, elite = a.Elite == true;
            // Tinh anh, thủ lĩnh nhiệm vụ: Game phóng Look.Scale so với mẫu; boss to thêm một chút cho dễ nhận
            double defScale = a.Def?.Look?.Scale ?? 1, cur = a.Look?.Scale ?? defScale;
            float size = (float)(defScale > 0 ? cur / defScale : 1) * (boss ? 1.2f : 1f);
            if (!InView(Iso.W(pos.x, pos.y), size, s != null)) return -1;
            if (s == null)
            {
                if (Full) return -1;
                var j = TakeJx(key, pct, "quái " + (a.Def?.Id ?? a.Name), out bool missing);
                if (j == null) return missing ? 0 : -1;
                j.SetSize(size);
                j.SetRim(boss ? BOSS : elite ? ELITE : Iso.Hex(a.Look.C3 ?? "#e8dcc0"), boss ? 0.75f : elite ? 0.55f : 0.15f);
                j.SetShimmer(boss ? 1 : elite ? ELITE_SHIMMER : 0);
                mobs[a.Id] = s = new Slot { J = j, M = new HeroMotion(j.RoleLen), Snap = true, Size = size };
                s.LastState = a.State; s.LastStateT = a.StateT; s.LastFlash = a.Flash ?? 0;
            }
            s.Seen = true;
            var J = s.J;
            float target = Iso.Yaw(a.Dir);
            s.Yaw = s.Snap ? target : Mathf.LerpAngle(s.Yaw, target, 1 - Mathf.Exp(-dt * 12));
            J.Place(pos, s.Yaw);
            double vx = (a.X - a.Px) / App.DT, vy = (a.Y - a.Py) / App.DT;
            float v = (float)Math.Sqrt(vx * vx + vy * vy) * Iso.GROUND / (Mathf.Max(J.Height3, 0.3f * Hero3D.HEIGHT_UP) * s.Size);
            s.Spd = s.Snap ? v : Mathf.Lerp(s.Spd, v, 1 - Mathf.Exp(-dt * 10));
            bool cast = a.State == "cast", dead = a.State == "dead" || a.Hp <= 0;
            if (cast && (s.LastState != "cast" || a.StateT < s.LastStateT - 1e-9)) s.CastSerial++;
            s.LastState = a.State; s.LastStateT = a.StateT;
            double fl = a.Flash ?? 0;
            if (fl > s.LastFlash + 1e-6) s.HitSerial++;
            s.LastFlash = fl;
            J.SetFlash(fl > 0 ? 0.55f * Mathf.Clamp01((float)(fl / 0.12)) : 0);
            s.M.Step(new HeroMotion.In
            {
                Dead = dead, Casting = cast, Moving = a.State == "move", Attack = a.Def?.Proj == null, Armed = true,
                CastSerial = s.CastSerial, HitSerial = s.HitSerial, CastDur = a.CastDur, ImpactAt = MobImpact(a.CastDur), Speed = s.Spd,
            }, dt);
            J.Animate(dt, s.M.Clip, dead && !J.HasDeath ? 0 : s.M.Rate, s.M.Restart);
            if (dead) { s.DeadT += dt; if (!J.HasDeath) J.Fall(Mathf.SmoothStep(0, 1, s.DeadT / 0.45f)); } else if (s.DeadT > 0) { s.DeadT = 0; J.Fall(0); }
            s.Snap = false;
            return 1;
        }

        /* ---------- Pool ---------- */

        Slot Take(Style st, float size, Color glow, float glowK, Color rim, float rimK)
        {
            string key = st.PoolKey;
            Humanoid3D h = null;
            if (pool.TryGetValue(key, out var stack) && stack.Count > 0) { h = stack.Pop(); h.gameObject.SetActive(true); h.ResetMotion(); }
            else
            {
                if (budget <= 0) return null;
                budget--;
                var go = new GameObject("nguoi " + key);
                go.transform.SetParent(root, false);
                h = Humanoid3D.Build(go, st.Fem ? female : male, st.Hair, Hero3D.HEIGHT_UP, "NPC, quái");
                if (h == null) { UnityEngine.Object.Destroy(go); broken = true; return null; }
                h.Key = key;
                // Mũ, râu, binh khí: đo đầu và bàn tay lúc model còn ở tư thế gốc (chưa Animate lần nào)
                propsOf[h] = CrowdProps.Create(h, toon, st.Fem ? "nu" : "nam");
            }
            h.SetSize(size); h.SetHair(st.HairCol); h.SetRim(rim, rimK); h.SetFlash(0); h.SetShimmer(0);
            h.SetSkin(st.Skin); h.SetShade(st.Shade);
            if (propsOf.TryGetValue(h, out var props) && props != null)
                props.Apply(st.HeadKey, st.Hat, st.Beard, st.WpnKey, st.Weapon, st.Robe, st.Trim, st.C3, st.HairCol);
            var s = new Slot
            {
                H = h, M = new HeroMotion(h.RoleLen), Snap = true, Size = size, St = st,
                Tier = st.Tier, Robe = st.Robe, Trim = st.Trim, Glow = glow, GlowK = glowK,
            };
            return s;
        }

        void Release(Slot s)
        {
            if (s.J != null)
            {
                if (!jxPool.TryGetValue(s.J.Key, out var js)) jxPool[s.J.Key] = js = new Stack<Jx2Actor>();
                if (js.Count >= POOL_MAX) UnityEngine.Object.Destroy(s.J.gameObject);
                else { s.J.gameObject.SetActive(false); js.Push(s.J); }
                s.J = null;
                return;
            }
            if (s.B != null)
            {
                if (!beastPool.TryGetValue(s.B.Key, out var bs)) beastPool[s.B.Key] = bs = new Stack<Beast3D>();
                if (bs.Count >= POOL_MAX) UnityEngine.Object.Destroy(s.B.gameObject);
                else { s.B.gameObject.SetActive(false); bs.Push(s.B); }
                s.B = null;
                return;
            }
            if (s.H == null) return;
            if (!pool.TryGetValue(s.H.Key, out var st)) pool[s.H.Key] = st = new Stack<Humanoid3D>();
            if (st.Count >= POOL_MAX) { propsOf.Remove(s.H); UnityEngine.Object.Destroy(s.H.gameObject); s.H = null; return; }
            s.H.gameObject.SetActive(false);
            st.Push(s.H); s.H = null;
        }
    }
}
