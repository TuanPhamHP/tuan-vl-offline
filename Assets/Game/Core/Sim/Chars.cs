// Port của src/sim/char.ts: hàm và hằng (kiểu dữ liệu ở Char.cs).
using System;
using System.Collections.Generic;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public static partial class Chars
    {
        /// <summary>Hàng số bình theo cấp của dòng k (Economy.POTS[k], Cửu Chuyển một ô), có n bình ở cấp t + 1</summary>
        public static List<double> PotRow(string k = "hp", int t = 0, double n = 0)
        {
            int len = Math.Max(1, Economy.PotTiers(k)); var r = new List<double>(len);
            for (int i = 0; i < len; i++) r.Add(i == t ? n : 0);
            return r;
        }
        /// <summary>Đủ bốn dòng thuốc (Economy.POT_KINDS), mỗi dòng rỗng</summary>
        public static JsMap<List<double>> PotMap()
        {
            var m = new JsMap<List<double>>(); foreach (var k in Economy.POT_KINDS) m[k] = PotRow(k); return m;
        }
        /// <summary>Hàng bình dòng k trong hành trang, dựng đủ số cấp nếu thiếu (save dị dạng, dòng mới)</summary>
        public static List<double> PotRowOf(Char c, string k)
        {
            if (c.Pots == null) c.Pots = new JsMap<List<double>>();
            var row = c.Pots[k]; if (row == null) c.Pots[k] = row = new List<double>();
            while (row.Count < Economy.PotTiers(k)) row.Add(0);
            return row;
        }
        /// <summary>Tổng số bình một dòng, tính từ cấp `from` + 1 trở lên</summary>
        public static double PotTotal(Char c, string k, int from = 0)
        {
            double n = 0; var row = c.Pots?[k]; if (row == null) return 0;
            for (int i = Math.Max(0, from); i < row.Count && i < Economy.PotTiers(k); i++) n += row[i];
            return n;
        }
        /// <summary>Số bình nút thuốc nhanh need ("hp", "mp") uống được: dòng đó cộng dòng cả hai</summary>
        public static double PotQuick(Char c, string need) => PotTotal(c, need) + PotTotal(c, "hm");
        /// <summary>Thuốc của nhân vật mới: 10 Kim Sáng Tán, 6 Tiểu Hoàn Đơn</summary>
        static JsMap<List<double>> StartPots() { var m = PotMap(); m["hp"][0] = 10; m["mp"][0] = 6; return m; }

        /// <summary>Phiên bản cấu trúc save. Đổi cấu trúc Char thì tăng SAVE_V và thêm bước migrate trong SaveFile.cs.</summary>
        public const double SAVE_V = 34;
        /// <summary>
        /// Hành trang theo JX2 (chủ dự án chốt 23/12/2026): mỗi trang 5 × 6 = BAG_PAGE ô (ini update_c/4b7593bb hành trang, 0fd2045a mở rộng
        /// hành trang). Có sẵn trang chính và trang mở rộng thứ nhất (BAG_BASE ô); trang mở rộng thứ hai (+BAG_EXT) mở bằng món
        /// Shops.BAG_EXT_ITEM, ghi ở Mats[K_BAG_EXT] (không đổi hình dạng save). Dược phẩm (mỗi loại mỗi phẩm cấp một ô) và món hàng (mỗi loại
        /// một ô) chiếm ô như JX2 (StackCells). Hỏi chỗ trống bằng BagFull, BagFree, đừng so c.Bag.Count với hằng.
        /// </summary>
        public const int BAG_PAGE = 30, BAG_BASE = 60, BAG_EXT = 30;
        public const string K_BAG_EXT = "bag_ext";
        [Obsolete("Sức chứa theo từng nhân vật: dùng BagCap, BagFull, BagFree")]
        public const int BAG_MAX = BAG_BASE;
        /// <summary>Số ô hành trang của nhân vật: 60, hoặc 90 khi đã mở trang mở rộng thứ hai</summary>
        public static int BagCap(Char c) => BAG_BASE + (c?.Mats != null && c.Mats[K_BAG_EXT] >= 1 ? BAG_EXT : 0);
        /// <summary>Số ô dược phẩm và món hàng đang chiếm (không cấp phát, gọi được mỗi nhịp)</summary>
        public static int StackCells(Char c)
        {
            if (c == null) return 0;
            int n = 0;
            if (c.Pots != null)
                foreach (var k in Economy.POT_KINDS) { var row = c.Pots[k]; if (row != null) for (int t = 0; t < row.Count; t++) if (row[t] > 0) n++; }
            var m = c.Mats; if (m == null) return n;
            foreach (var id in Shops.HELD) if (m[Shops.MatKey(id, false)] >= 1 || m[Shops.MatKey(id, true)] >= 1) n++;
            return n + Pouches.OwnedCount(m);
        }
        /// <summary>
        /// Id các món hàng đang chiếm ô hành trang, theo thứ tự ô của cửa sổ Hành trang: món Ngự Các và món cũ (Shops.HELD, gộp phần tự do
        /// và phần khóa), túi, mật tịch, Yếu Quyết, đan Tiểu Thế Giới, châu chưa giám định, món boss thế giới, món Lan Hoa, Linh thạch (Khảm), phối
        /// phương. Hành trang (Jx2Bag.Slots) và rương Thủ khố (Game.BoxPutGoods) cùng đọc danh sách này, nên cờ lưu trong Mats không bao giờ
        /// thành món gửi được. Có cấp phát, đừng gọi mỗi nhịp.
        /// </summary>
        public static List<string> BagGoods(Char c)
        {
            var r = new List<string>(); var m = c?.Mats; if (m == null) return r;
            foreach (var id in Shops.HELD) if (m[Shops.MatKey(id, false)] >= 1 || m[Shops.MatKey(id, true)] >= 1) r.Add(id);
            r.AddRange(Pouches.Owned(m));
            r.AddRange(TheLuc.BagOwned(m));
            // Thương Hải Châu chưa giám định, Bột Trân Châu (châu đã giám định nằm ở Tráp của bảng châu)
            r.AddRange(ThuongHai.BagOwned(m));
            // Món thưởng boss thế giới, món rơi của boss Lan Hoa game chưa có công dụng
            r.AddRange(WorldBoss.BagOwned(m));
            r.AddRange(LanHoa.BagOwned(m));
            // Linh thạch (Khảm) (mỗi loại viên một ô) và tấm phối phương Linh thạch (Khảm) (mỗi tấm một ô)
            r.AddRange(BatQuai.BagOwned(m));
            r.AddRange(BatQuai.PfOwned(m));
            return r;
        }
        /// <summary>Số ô đang dùng: trang bị cộng dược phẩm, món hàng</summary>
        public static int BagUsed(Char c) => (c?.Bag?.Count ?? 0) + StackCells(c);
        public static int BagFree(Char c) => Math.Max(0, BagCap(c) - BagUsed(c));
        public static bool BagFull(Char c) => BagUsed(c) >= BagCap(c);
        public static JsMap<double> EmptyAttr()
        {
            var m = new JsMap<double>();
            foreach (var k in Attrs.ATTR_IDS) m[k] = 0;
            return m;
        }

        /// <summary>Màu tóc và tên kiểu tóc cho màn tạo nhân vật</summary>
        public static readonly string[] HAIR_COLORS = { "#1a1412", "#3a2418", "#6b4a2e", "#c9c2b8", "#6e1f2a" };
        public static readonly JsMap<string[]> HAIR_STYLES = new JsMap<string[]> { ["nam"] = new[] { "Búi tó", "Tóc ngắn", "Đuôi ngựa" }, ["nu"] = new[] { "Tóc dài thả", "Búi cao", "Hai bím" } };

        /// <summary>
        /// Nhân vật mới là Tân Thủ, tới cấp 10 mới bái sư nhập môn. Bản web lấy `epoch` và `seen` từ Date.now(); C# bắt buộc truyền
        /// `epoch` (ms UTC), `seen` mặc định bằng epoch.
        /// </summary>
        public static Char NewChar(string name, NewLook look, BotCfg bot, double epoch, double? seen = null)
        {
            return new Char
            {
                V = SAVE_V, Name = name, Sect = "tanthu", Branch = "", HairStyle = 0, HairColor = HAIR_COLORS[0], Species = look.Species, Gender = look.Gender ?? "nam", Lvl = 1, Xp = 0, Money = 60, LsK = 0, LsT = 0, Iron = 0,
                Attr = EmptyAttr(), AttrPts = 0, Skills = new JsMap<double> { [Skills.SectSkills("tanthu")[0].Id] = 1 }, SkillPts = 0, Hotbar = NewHotbar(), Rebirth = 0,
                Equip = new JsMap<Item>(), Bag = new List<Item>(), Pots = StartPots(), Mats = new JsMap<double>(), Box = new List<Item>(), Pearls = new JsMap<Item>(), PearlBag = new List<Item>(), BoxPages = LacKiem.Data.BoxRules.PAGES0, BoxMoney = 0, BoxMats = new JsMap<double>(), BoxPots = PotMap(),
                Map = World.HOME, X = StartAt().X, Y = StartAt().Y, NextId = 1,
                Quests = new JsMap<QState>(), Qdone = new List<string>(), Bounty = new Bounty { On = false, Map = "", Mob = "", Need = 0, N = 0, Done = 0 }, BossAt = new JsMap<double>(),
                Stat = new CharStat { Kills = 0, Deaths = 0, Time = 0, Bosses = 0, BotTime = 0 }, Bot = bot, BotOn = false, Seen = seen ?? epoch, Clock = 0,
                Epoch = epoch, Daily = new Daily { Day = 0, Deaths = 0, Tk = 0 }, Sumon = NewSumon(), Fame = 0, Merit = 0, MeritSpend = 0, Side = "", Plants = new List<PlantT>(),
                Mounts = new List<string>(), Mount = "", Riding = false,
                Books = new List<Book>(), BookOn = 0, BookPhu = 0, TuVi = 0, TuViT = 0, SamTieu = 0, SamDai = 0, LuyenKy = false, LichLuyen = 0, KyYeu = new List<CvNote>(),
                Tlt = new SpendState(),
                ItemBar = LacKiem.Data.OVatPham.New(),
            };
        }
        /// <summary>Chỗ xuất phát của nhân vật mới: điểm vào của thành HOME (map JX2), hoặc điểm tới của Lạc Hà Trấn ở thế giới cũ</summary>
        static Pt StartAt() => Jx2Maps.ALL.TryGetValue(World.HOME, out var j) ? new Pt(j.EntryX, j.EntryY) : new Pt(Town.TOWN_ENTRY.X, Town.TOWN_ENTRY.Y);
        /// <summary>Nhiệm vụ sư môn lúc chưa làm gì: không điểm, không việc, bộ đếm ngày và chuỗi bằng 0</summary>
        public static SectWork NewSumon() => new SectWork { Pts = 0, Spend = 0, Task = NewSectTask(), Day = 0, Today = 0, Streak = 0, Rounds = 0, Done = 0 };
        public static SectTask NewSectTask() => new SectTask { On = false, Kind = "", Map = "", Mob = "", Npc = "", Item = "", Hub = "", Need = 0, N = 0 };
        /// <summary>Hai ô chuột trống (ô trái đánh bằng đòn thường), chưa gán phím</summary>
        /// <summary>Số bộ chiêu và số ô mỗi bộ của cụm chiêu trên màn hình</summary>
        public const int BAR_SETS = 4, BAR_SLOTS = 8;
        public static Hotbar NewHotbar() => new Hotbar { L = "", R = "", Keys = new JsMap<HotKey>(), Sets = NewSets(), Set = 0 };
        public static List<List<string>> NewSets()
        {
            var r = new List<List<string>>();
            for (int i = 0; i < BAR_SETS; i++) { var l = new List<string>(); for (int j = 0; j < BAR_SLOTS; j++) l.Add(""); r.Add(l); }
            return r;
        }
        /// <summary>Nhân vật dùng trong sim: đồng hồ bắt đầu từ mốc cố định để kết quả tất định</summary>
        /// <summary>Nhân vật của sim và test: auto làm mọi việc (BotCfg.AutoQuest bật) để đo nhịp độ cả chương</summary>
        public static Char SimChar(string name, BotCfg bot, string species = "cao") { bot.AutoQuest = true; return NewChar(name, new NewLook { Species = species }, bot, Economy.SIM_EPOCH); }
        public static double GearTier(double lvl) => Items.GearTier(lvl);

        static readonly string[] LOOK_SLOTS = { "weapon", "armor", "pants", "helm", "boots" };
        /// <summary>
        /// Ngoại hình người chơi. Màu áo, mũ, râu theo phái: renderer 2D vẽ như vậy (chủ dự án thích cách cũ).
        /// Renderer 3D thì áo quần theo đồ đang mặc (model = ao&lt;bậc áo&gt;, mặc cùng đồ thì giống nhau), xem look3d trong gfx/puppet.ts.
        /// Giới tính, tóc theo lựa chọn lúc tạo; kiểu vũ khí và màu linh mạch theo phái.
        /// </summary>
        public static Look LookOf(Char c) => LookOf(c.Sect, c.Gender, c.HairStyle, c.HairColor, c.Species, c.Equip, !ThoiTrang.Hidden(c));
        /// <summary>
        /// lookOf với Pick&lt;Char, 'sect' | 'gender' | 'hairStyle' | 'hairColor'&gt; &amp; { species?, equip? }. coat: ngoại trang ở ô tt_mu, tt_ao,
        /// tt_quan đè mảnh hình nón, áo, quần của đồ thật (nút "Hiển thị ngoại trang" đang bật; docs/thiet-ke/thoi-trang.md mục 3)
        /// </summary>
        public static Look LookOf(string sect, string gender, double hairStyle, string hairColor, string species = null, JsMap<Item> e = null, bool coat = true)
        {
            var sd = Skills.SECTS[sect]; bool female = gender == "nu";
            Gear gear = null;
            if (e != null)
            {
                gear = new Gear();
                foreach (var s in LOOK_SLOTS)
                {
                    var it = e[s]; if (it == null) continue;
                    var v = new[] { Items.GearTier(it.Lvl), it.Q };
                    if (s == "weapon") gear.Weapon = v; else if (s == "armor") gear.Armor = v; else if (s == "pants") gear.Pants = v; else if (s == "helm") gear.Helm = v; else gear.Boots = v;
                    // Mảnh hình JX2 theo mẫu món (đợt 6 của phần đồ)
                    var tp = Jx2Items.Get(it.T); if (tp?.Look == null) continue;
                    if (s == "weapon") { gear.WeaponLook = tp.Look; gear.Hand = tp.Hand; }
                    else if (s == "armor") gear.ArmorLook = tp.Look; else if (s == "pants") gear.PantsLook = tp.Look; else if (s == "helm") gear.HelmLook = tp.Look;
                }
                if (e["pendant"] != null) gear.Pendant = e["pendant"].Q; if (e["ring"] != null) gear.Ring = e["ring"].Q;
                // Ngoại trang đè từng ô độc lập; mảnh đồ thật giữ ở *Base để renderer lùi về khi tủ mảnh ngoại trang thiếu mảnh
                if (coat)
                {
                    var tm = Jx2Items.Get(e[ThoiTrang.MU]?.T)?.Look; if (tm != null) { gear.HelmBase = gear.HelmLook ?? ""; gear.HelmLook = tm; }
                    var ta = Jx2Items.Get(e[ThoiTrang.AO]?.T)?.Look; if (ta != null) { gear.ArmorBase = gear.ArmorLook ?? ""; gear.ArmorLook = ta; }
                    var tq = Jx2Items.Get(e[ThoiTrang.QUAN]?.T)?.Look; if (tq != null) { gear.PantsBase = gear.PantsLook ?? ""; gear.PantsLook = tq; }
                    // Trang sức đeo hông: hiệu ứng gắn xương theo mã món (vòng T11), cùng nút "Hiển thị ngoại trang"
                    gear.OrnDau = e[TrangSuc.DAU]?.T; gear.OrnLung = e[TrangSuc.LUNG]?.T; gear.OrnChan = e[TrangSuc.CHAN]?.T;
                }
            }
            double t = gear?.Armor?[0] ?? 0;
            // Binh khí vẽ theo loại của món đang cầm (the-gioi.md mục 9.4); chưa cầm hoặc loại chưa có hình thì theo phái
            string wt = e?["weapon"]?.WeaponType;
            if (wt == "gauntlet" && gear != null) gear.Hands = gear.Weapon;
            string lk = !string.IsNullOrEmpty(wt) ? Equipment.WEAPON_TYPES[wt]?.Look : null;
            string weapon = !string.IsNullOrEmpty(lk) ? lk : sd.Wpn;
            return new Look
            {
                Body = "human", C1 = sd.C1, C2 = sd.C2, C3 = sd.C3, Hat = sd.Hat, Weapon = weapon, Hair = hairColor, Beard = female ? false : sd.Beard, Female = female, HairStyle = hairStyle,
                Gear = gear, Model = "ao" + Js.Num(t), Aura = sd.Aura, Species = species,
            };
        }
        /// <summary>Tổng điểm tiềm năng nhân vật có được ở cấp hiện tại, dùng khi tẩy điểm và migrate</summary>
        /// <summary>Tổng điểm tiềm năng nhận từ cấp 2 tới lvl theo bảng JX2 (Attrs.PotAt), chưa gồm điểm thưởng Tiểu Thế Giới</summary>
        public static double TotalPotential(double lvl, double rebirth)
        {
            double s = 0; for (int l = 2; l <= lvl; l++) s += Attrs.PotAt(l, rebirth);
            return s;
        }
        /// <summary>Khóa c.Mats đánh dấu save đã trả điểm tiềm năng theo luật JX2 (Game.ToJx2Pot, 25/12/2026)</summary>
        public const string K_POT_JX2 = "tn_jx2";
        /// <summary>Khóa c.Mats đánh dấu save đã đổi sang luật tiềm năng 27/12/2026: không điểm trên cấp 99, gốc 1 sau bái sư (Game.ToJx2PotB)</summary>
        public const string K_POT_B = "tn_jx2_b";
        /// <summary>
        /// Khóa c.Mats: đã vào hệ phái hay đã tẩy điểm, gốc năm thuộc tính về 1 và phần chênh của điểm khởi đầu thành điểm tự do, như
        /// ResetProperty của server JX2 (faction_head.lua:494; docs/thiet-ke/tiem-nang.md mục 3)
        /// </summary>
        public const string K_GOC1 = "tn_goc1";
        public static bool Goc1(Char c) => c.Mats[K_GOC1] >= 1;
        /// <summary>Điểm khởi đầu của thuộc tính JX2 thứ k (thứ tự Jx2Combat.ATTR5): START khi chưa tẩy lần nào, 1 sau đó</summary>
        public static double StartOf(Char c, int k) => Goc1(c) ? 1 : Jx2Combat.START[k];
        /// <summary>Điểm khởi đầu đổi thành điểm tự do sau lần tẩy đầu: Σ(START − 1) = 15</summary>
        public static double FreeStart(Char c)
        {
            if (!Goc1(c)) return 0;
            double s = 0; foreach (var v in Jx2Combat.START) s += v - 1;
            return s;
        }
        /// <summary>Đặt cờ gốc 1 (một lần): trả về số điểm tự do vừa có thêm, 15 hay 0</summary>
        public static double SetGoc1(Char c)
        {
            if (Goc1(c)) return 0;
            c.Mats[K_GOC1] = 1; return FreeStart(c);
        }

        /* Bảng tra dựng một lần từ ATTRS: mỗi tiềm năng cộng vào chỉ số tuyến tính nào, đổ điểm vào đường cong nào.
           Khóa LinKey, CurveKey đổi thành chỉ số mảng để calcStats không tạo object trong vòng lặp nóng. */
        static readonly string[] LIN_KEYS = { "patk", "matk", "hp", "pdef", "mdef", "mp", "mpRegen", "dodgeR", "accR" };
        static readonly string[] CURVE_KEYS = { "cdr", "resGain", "haste", "speed", "crit", "ccRes", "dotRed", "eleRes", "healIn", "tier2", "tier3", "drop", "luckGold", "stone", "qual",
            "ccDur", "effHit", "effDur", "resPen", "critDRes", "mpHealIn" };
        const int L_PATK = 0, L_MATK = 1, L_HP = 2, L_PDEF = 3, L_MDEF = 4, L_MP = 5, L_MPREGEN = 6, L_DODGER = 7, L_ACCR = 8;
        const int C_CDR = 0, C_RESGAIN = 1, C_HASTE = 2, C_SPEED = 3, C_CRIT = 4, C_CCRES = 5, C_DOTRED = 6, C_ELERES = 7, C_HEALIN = 8, C_TIER2 = 9, C_TIER3 = 10, C_DROP = 11, C_LUCKGOLD = 12, C_STONE = 13, C_QUAL = 14;
        /// <summary>Đường cong của bốn tiềm năng tự phân mới (29/12/2026): rút ngắn hiệu ứng xấu (Ý Chí); tỉ lệ, kéo dài hiệu ứng, xuyên kháng (Linh Thức); giảm sát thương chí mạng nhận (Thân Ảnh)</summary>
        const int C_CCDUR = 15, C_EFFHIT = 16, C_EFFDUR = 17, C_RESPEN = 18, C_CRITDRES = 19;
        /// <summary>Tăng hồi phục nội lực nhận được của Khí Hải (chủ dự án đổi 29/12/2026 từ healIn)</summary>
        const int C_MPHEALIN = 20;
        static readonly (int, double)[][] LIN;
        static readonly int[][] CUR;
        /// <summary>Chỉ số trong Jx2Combat.ATTR5 của từng tiềm năng (−1 là tiềm năng riêng của game) và ngược lại</summary>
        static readonly int[] JX2_ATTR = new int[Attrs.ATTR_IDS.Length], JX2_IDX = new int[5];
        /// <summary>CAP: Object.fromEntries(CUR.flat()); null là chưa có khóa (cap[k] ?? mặc định)</summary>
        static readonly double?[] CAP = new double?[CURVE_KEYS.Length];

        static Chars()
        {
            for (int i = 0; i < Attrs.ATTR_IDS.Length; i++) JX2_ATTR[i] = Array.IndexOf(Jx2Combat.ATTR5, Attrs.ATTR_IDS[i]);
            for (int k = 0; k < 5; k++) JX2_IDX[k] = Array.IndexOf(Attrs.ATTR_IDS, Jx2Combat.ATTR5[k]);
            LIN = new (int, double)[Attrs.ATTR_IDS.Length][];
            CUR = new int[Attrs.ATTR_IDS.Length][];
            for (int i = 0; i < Attrs.ATTR_IDS.Length; i++)
            {
                var d = Attrs.ATTRS[Attrs.ATTR_IDS[i]];
                var lin = new List<(int, double)>();
                if (d.Linear != null) foreach (var kv in d.Linear) lin.Add((Array.IndexOf(LIN_KEYS, kv.Key), kv.Value));
                LIN[i] = lin.ToArray();
                var cur = new List<int>();
                if (d.Curve != null) foreach (var kv in d.Curve) { int ck = Array.IndexOf(CURVE_KEYS, kv.Key); cur.Add(ck); CAP[ck] = kv.Value; }
                CUR[i] = cur.ToArray();
            }
            // Từ 29/12/2026 không tiềm năng nào đổ điểm vào healIn (Khí Hải chuyển sang mpHealIn), nhưng dòng đồ thương dược vẫn đi đường cong này:
            // thiếu trần thì cv trả 0 và dòng đồ mất tác dụng
            CAP[C_HEALIN] ??= Attrs.CAPS.HealIn;
        }

        /* ---------- Mặc được và có hiệu lực (docs/thiet-ke/trang-bi.md mục 3.2) ---------- */
        /// <summary>Loại vũ khí nhân vật dùng được: theo nhánh nếu đã chọn nhánh, không thì vũ khí nhập môn của phái</summary>
        public static IReadOnlyList<string> WeaponTypesOf(Char c) => Skills.Branch(c.Sect, c.Branch)?.WeaponTypes ?? Skills.SECTS[c.Sect].EntryWeaponTypes;
        /// <summary>
        /// Lệnh equip có nhận món này không. Đồ lớp nền (không có def) mặc được hết; điều kiện của đồ catalog và đồ nhánh
        /// thêm ở giai đoạn B, C. Auto và giao diện hỏi hàm này, không tự xét.
        /// </summary>
        public static bool CanEquip(Char c, Item it) => EquipWhy(c, it) == null;
        /// <summary>
        /// Cấp xét cấp yêu cầu của đồ: cấp quy đổi trùng sinh × 100 + cấp, kể cả món yêu cầu dưới 100 (chủ dự án 01/01/2027: trùng sinh về cấp 10
        /// không khóa lại đồ cũ, món cấp 90 thì trùng sinh 1 cấp 10 vẫn mặc được). Cổng cấp của tính năng vẫn xét cấp hiện tại
        /// </summary>
        public static double EquipLvl(Char c) => c.Rebirth * 100 + c.Lvl;
        /// <summary>Đủ cấp yêu cầu need của đồ (EquipLvl); need từ 100 trở lên là cấp quy đổi JX2 (590 là trùng sinh 5 cấp 90)</summary>
        public static bool EquipLvlOk(Char c, double need) => EquipLvl(c) >= need;
        /// <summary>
        /// Vũ khí hợp phái (chủ dự án 24/12/2026: "mỗi phái chỉ được đeo đúng vũ khí của phái đó"): Tân Thủ dùng mọi loại; đã vào phái thì
        /// chỉ loại của nhánh (WeaponTypesOf), ví dụ Cái Bang Tĩnh Y và Thiếu Lâm Võ Tông chỉ đeo bao tay. Món không phải vũ khí, vũ khí
        /// chưa có loại (đồ cũ) thì coi là hợp. Không tạo object (calcStats gọi qua InactiveWhy)
        /// </summary>
        public static bool WeaponFits(Char c, Item it)
        {
            if (it == null || string.IsNullOrEmpty(it.WeaponType) || c.Sect == "tanthu") return true;
            var ts = WeaponTypesOf(c);
            for (int i = 0; i < ts.Count; i++) if (ts[i] == it.WeaponType) return true;
            return false;
        }
        /// <summary>Đang cầm vũ khí dùng được (có món, hợp phái, chưa hỏng): không có thì không thi triển được chiêu, chỉ đánh thường</summary>
        public static bool Armed(Char c) { var w = c.Equip["weapon"]; return w != null && IsActive(c, w); }
        /// <summary>Tên các loại vũ khí nhánh của nhân vật dùng được, nối "hoặc" (lời báo không đeo được vũ khí)</summary>
        public static string WeaponTypeNames(Char c)
        {
            var ts = WeaponTypesOf(c); var names = new List<string>();
            foreach (var t in ts) names.Add((Equipment.WEAPON_TYPES[t]?.Name ?? t).ToLowerInvariant());
            return string.Join(" hoặc ", names);
        }
        /// <summary>
        /// Vì sao chưa mặc được món (null là mặc được): vũ khí không hợp phái (WeaponFits); món JX2 theo yêu cầu của mẫu (cấp, giới tính,
        /// hệ phái); đồ lớp nền mặc tự do
        /// </summary>
        public static string EquipWhy(Char c, Item it)
        {
            if (!WeaponFits(c, it))
            {
                var b = Skills.Branch(c.Sect, c.Branch);
                return "Không thể đeo vũ khí này: " + Skills.SECTS[c.Sect].Name + (b != null ? " " + b.Name : "") + " chỉ dùng " + WeaponTypeNames(c) + ".";
            }
            // Kim Xà xét cấp theo bảng riêng (Data/KimXa), kể cả khi chưa nạp bảng mẫu JX2
            var kx = KimXa.Piece(it?.T); if (kx != null && !EquipLvlOk(c, kx.Lvl)) return KimXa.LvlWhy(kx.Lvl);
            // Văn Sức mặc từ cấp VanSuc.REQ_LVL (Data/VanSuc), kể cả khi chưa nạp bảng mẫu JX2
            if (VanSuc.Is(it) && !EquipLvlOk(c, VanSuc.REQ_LVL)) return "Cần đạt cấp " + Js.Grp(VanSuc.REQ_LVL) + ".";
            var t = Jx2Items.Get(it?.T); if (t == null) return null;
            // Cấp xét theo cấp quy đổi (EquipLvl; cấp từ 100 trở lên là cấp quy đổi của JX2, 590 là trùng sinh 5 cấp 90); huyệt Kiến Li giảm cấp yêu cầu
            if (kx == null && !EquipLvlOk(c, t.Lvl - KinhMach.SumOf(c, KinhMach.M_EQUIP_NEED))) return KimXa.LvlWhy(t.Lvl);
            bool nu = c.Gender == "nu";
            if (t.Sex == 1 && nu) return "Chỉ nam mặc được.";
            if (t.Sex == 2 && !nu) return "Chỉ nữ mặc được.";
            // Ngoại trang: môn phái yêu cầu của mẫu (docs/thiet-ke/thoi-trang.md mục 2)
            if (ThoiTrang.IsSlot(t.Slot)) return ThoiTrang.SectWhy(c, t);
            if (t.Branch != null && t.Branch != c.Branch)
            {
                var b = Skills.BRANCHES.Find(x => x.Id == t.Branch);
                return "Chỉ " + (b != null ? Skills.SECTS[b.Sect].Name + " " + b.Name : "hệ phái khác") + " dùng được.";
            }
            return LineWhy(c, t);
        }
        /// <summary>Quân hàm của nhân vật theo số của server JX2 (1 Binh sĩ, 2 Hiệu úy, 3 Đô thống, 4 Tiên phong, 5 Tướng quân, 6 Nguyên soái)</summary>
        public static int RankOf(Char c) => 1 + Points.TierAt(Points.RANK_MARKS, c?.Merit ?? 0);
        /// <summary>
        /// Yêu cầu mặc trang bị theo bộ (docs/thiet-ke/trang-bi-su-mon-chien-truong.md; script của món trên server): sư môn cần đủ điểm sư môn
        /// tích lũy; chiến trường cần đúng phe và quân hàm (số 7 "Nguyên soái vĩnh viễn" của server tính như Nguyên soái), hoặc công trạng
        /// (món có cả hai thì một trong hai). Null là đủ
        /// </summary>
        public static string LineWhy(Char c, ItemTpl t)
        {
            if (t?.Line == null) return null;
            if (t.ReqSumon > 0 && (c.Sumon?.Pts ?? 0) < t.ReqSumon) return "Cần " + Js.Grp(t.ReqSumon) + " điểm sư môn.";
            if (t.Line != "ct") return null;
            if (t.Side != null && c.Side != t.Side) return "Chỉ phe " + Points.SideName(t.Side) + " mặc được.";
            int need = (int)Math.Min(6, t.ReqRank);
            bool rankOk = need <= 0 || RankOf(c) >= need, meritOk = t.ReqMerit <= 0 || c.Merit >= t.ReqMerit;
            string rank = need > 0 ? "quân hàm " + Points.RANKS[Math.Min(Points.RANKS.Length, need) - 1] : null, merit = Js.Grp(t.ReqMerit) + " công trạng";
            if (need > 0 && t.ReqMerit > 0) return rankOk || meritOk ? null : "Cần " + rank + " hoặc " + merit + ".";
            if (!rankOk) return "Cần " + rank + ".";
            if (!meritOk) return "Cần " + merit + ".";
            return null;
        }
        /// <summary>Dòng điều kiện của trang bị theo bộ cho thẻ đồ khi đã mặc được: dòng, bộ hoặc phe, điều kiện mặc; null nếu không phải đồ bộ</summary>
        public static string LineReq(ItemTpl t)
        {
            if (t?.Line == null) return null;
            // Bộ Cửu Châu, trang sức Thái Hư: không có điều kiện mặc riêng ngoài cấp, giới tính, lưu phái của mẫu
            if (TrangBiBo.FixedOnly(t)) return "Dòng " + TrangBiBo.LineName(t) + ".";
            if (t.Line != "ct") return "Dòng sư môn, bộ " + Js.Grp(t.LTier) + (t.ReqSumon > 0 ? ", cần " + Js.Grp(t.ReqSumon) + " điểm sư môn tích lũy." : ".");
            int need = (int)Math.Min(6, t.ReqRank);
            string rank = need > 0 ? "quân hàm " + Points.RANKS[Math.Min(Points.RANKS.Length, need) - 1] : null, merit = t.ReqMerit > 0 ? Js.Grp(t.ReqMerit) + " công trạng" : null;
            string req = rank != null && merit != null ? rank + " hoặc " + merit : rank ?? merit;
            return "Dòng chiến trường" + (t.Side != null ? ", phe " + Points.SideName(t.Side) : "") + (req != null ? ", cần " + req + "." : ".");
        }
        /// <summary>Một điều kiện mặc của món cho thẻ đồ: khóa (REQ_*), nhãn, giá trị yêu cầu, nhân vật đã đủ chưa</summary>
        public sealed class EquipReq
        {
            public string Key, Label, Text;
            public bool Ok;
        }
        /// <summary>Khóa điều kiện của EquipReqs: loại vũ khí, cấp (kể cả trùng sinh), giới tính, môn phái (hệ phái), điểm sư môn, phe, quân hàm</summary>
        public const string REQ_WEAPON = "weapon", REQ_LVL = "lvl", REQ_SEX = "sex", REQ_SECT = "sect", REQ_SUMON = "sumon", REQ_SIDE = "side", REQ_RANK = "rank";
        /// <summary>Cấp yêu cầu dạng chữ: dưới 100 là cấp thường, từ 100 là cấp quy đổi của JX2 (590 là trùng sinh 5, cấp 90)</summary>
        public static string LvlText(double need) => need >= 100 ? $"trùng sinh {Js.Grp(Math.Floor(need / 100))}, cấp {Js.Grp(need % 100)}" : Js.Grp(need);
        /// <summary>Tên hệ phái của mẫu, ví dụ "Dương Gia Xạ Thiên"; id lạ thì "hệ phái khác"</summary>
        public static string BranchText(string branch)
        {
            var b = Skills.BRANCHES.Find(x => x.Id == branch);
            return b != null ? Skills.SECTS[b.Sect].Name + " " + b.Name : "hệ phái khác";
        }
        /// <summary>
        /// Mọi điều kiện mặc của món kèm đã đủ hay chưa, để thẻ đồ tô đỏ từng dòng chưa đủ (chủ dự án 28/12/2026). Theo đúng thứ tự và luật của
        /// EquipWhy, nên CanEquip đúng khi mọi dòng đều Ok (EquipReqsTests giữ hai hàm khớp nhau). Hàm có tạo object nên chỉ giao diện gọi; lệnh
        /// Equip, auto và calcStats vẫn hỏi EquipWhy, InactiveWhy
        /// </summary>
        public static List<EquipReq> EquipReqs(Char c, Item it)
        {
            var r = new List<EquipReq>(); if (it == null) return r;
            void Add(string k, string label, string text, bool ok) => r.Add(new EquipReq { Key = k, Label = label, Text = text, Ok = ok });
            if (it.Slot == "weapon" && !string.IsNullOrEmpty(it.WeaponType))
            {
                bool ok = WeaponFits(c, it); string wn = Equipment.WEAPON_TYPES[it.WeaponType]?.Name ?? it.WeaponType;
                var b = Skills.Branch(c.Sect, c.Branch);
                Add(REQ_WEAPON, "Loại vũ khí", ok ? wn : wn + ", " + Skills.SECTS[c.Sect].Name + (b != null ? " " + b.Name : "") + " chỉ dùng " + WeaponTypeNames(c), ok);
            }
            var kx = KimXa.Piece(it.T); var t = Jx2Items.Get(it.T); bool vs = VanSuc.Is(it);
            // Cấp (theo cấp quy đổi EquipLvl): Kim Xà theo bảng riêng; Văn Sức từ VanSuc.REQ_LVL; món JX2 theo mẫu, huyệt Kiến Li của kinh mạch
            // giảm cấp yêu cầu
            if (kx != null) Add(REQ_LVL, "Cấp yêu cầu", LvlText(kx.Lvl), EquipLvlOk(c, kx.Lvl));
            else if (t != null || vs)
            {
                double red = t != null ? KinhMach.SumOf(c, KinhMach.M_EQUIP_NEED) : 0, need = t != null ? t.Lvl - red : 0;
                bool ok = t == null || EquipLvlOk(c, need);
                if (vs) { ok = ok && EquipLvlOk(c, VanSuc.REQ_LVL); if (VanSuc.REQ_LVL > need) { need = VanSuc.REQ_LVL; red = 0; } }
                Add(REQ_LVL, "Cấp yêu cầu", LvlText(need) + (red > 0 ? $" (kinh mạch giảm {Js.Grp(red)})" : ""), ok);
            }
            if (t == null) return r;
            bool nu = c.Gender == "nu";
            if (t.Sex == 1 || t.Sex == 2) Add(REQ_SEX, "Giới tính", t.Sex == 1 ? "Nam" : "Nữ", (t.Sex == 2) == nu);
            // Ngoại trang: môn phái theo cột rsect (EquipWhy dừng ở đây với ngoại trang)
            if (ThoiTrang.IsSlot(t.Slot))
            {
                if (!string.IsNullOrEmpty(t.RSect))
                    Add(REQ_SECT, "Môn phái", t.RSect == ThoiTrang.NOT_TANTHU ? "không nhận Tân Thủ" : Skills.SECTS[t.RSect]?.Name ?? "phái khác", ThoiTrang.SectWhy(c, t) == null);
                return r;
            }
            if (t.Branch != null) Add(REQ_SECT, "Môn phái", BranchText(t.Branch), t.Branch == c.Branch);
            if (t.Line == null) return r;
            if (t.ReqSumon > 0) Add(REQ_SUMON, "Điểm sư môn", Js.Grp(t.ReqSumon) + " tích lũy", (c.Sumon?.Pts ?? 0) >= t.ReqSumon);
            if (t.Line != "ct") return r;
            if (t.Side != null) Add(REQ_SIDE, "Phe", Points.SideName(t.Side), c.Side == t.Side);
            int rk = (int)Math.Min(6, t.ReqRank);
            bool rankOk = rk <= 0 || RankOf(c) >= rk, meritOk = t.ReqMerit <= 0 || c.Merit >= t.ReqMerit;
            string rank = rk > 0 ? Points.RANKS[Math.Min(Points.RANKS.Length, rk) - 1] : null;
            if (rk > 0 && t.ReqMerit > 0) Add(REQ_RANK, "Quân hàm", rank + " hoặc " + Js.Grp(t.ReqMerit) + " công trạng", rankOk || meritOk);
            else if (rk > 0) Add(REQ_RANK, "Quân hàm", rank, rankOk);
            else if (t.ReqMerit > 0) Add(REQ_RANK, "Công trạng", Js.Grp(t.ReqMerit), meritOk);
            return r;
        }

        /// <summary>Lý do món đang mặc không có hiệu lực (InactiveWhy): hỏng (độ bền 0), sai loại vũ khí, mẫu JX2 lệch giới tính, lệch hệ phái</summary>
        public const string WHY_BROKEN = "broken", WHY_WEAPON = "weapon", WHY_SEX = "sex", WHY_SECT = "sect";
        /// <summary>
        /// Vì sao món đang mặc không có hiệu lực ('broken' | 'weapon' | 'sex' | 'sect'), null là có hiệu lực. Món mất hiệu lực vẫn nằm trên người,
        /// chỉ không cộng gì. Luật loại vũ khí theo WeaponFits khi `weaponRule` bật (mặc định theo WEAPON_TYPE_RULE, bật từ 24/12/2026): vũ khí
        /// không hợp phái còn nằm trên người (save cũ, vừa đổi nhánh) thì không cộng gì. Mẫu JX2 lệch giới tính hay hệ phái của nhân vật (cột
        /// giới tính, lưu phái của bảng đồ server) cũng mất hiệu lực mà không bị tháo, không mất đồ [Đ] (chủ dự án 28/12/2026,
        /// docs/thiet-ke/trang-bi.md mục 3.2a). calcStats gọi hàm này cho từng món, nên không tạo object.
        /// </summary>
        public static string InactiveWhy(Char c, Item it, bool weaponRule = Equipment.WEAPON_TYPE_RULE)
        {
            if (it.Dur <= 0) return WHY_BROKEN;
            if (weaponRule && !WeaponFits(c, it)) return WHY_WEAPON;
            return TplWhy(c, it);
        }
        /// <summary>Mẫu JX2 của món lệch giới tính (WHY_SEX) hay lệch hệ phái (WHY_SECT) của nhân vật; null là hợp hoặc món không có mẫu. Không tạo object</summary>
        public static string TplWhy(Char c, Item it)
        {
            var t = it?.T != null ? Jx2Items.Get(it.T) : null; if (t == null) return null;
            if ((t.Sex == 1 || t.Sex == 2) && (t.Sex == 2) != (c.Gender == "nu")) return WHY_SEX;
            if (t.Branch != null && t.Branch != c.Branch) return WHY_SECT;
            return null;
        }
        public static bool IsActive(Char c, Item it) => it != null && InactiveWhy(c, it) == null;

        /// <summary>Phần trăm từ đồ và tâm pháp: { atkP, hpP, defP, crit, critD, haste, leech, mpRegen, speed, xpP, goldP }</summary>
        sealed class Pct
        {
            public double AtkP, HpP, DefP, Crit, CritD, Haste, Leech, MpRegen, Speed, XpP, GoldP, MpP, MatkP, AccP, DodgeP, NpcP;
            // Sinh lực hồi mỗi giây theo điểm (món ăn state_life_per10s_anytime chia 10, Data/LatVat.cs)
            public double HpRegen;
            // Tốc thi triển (state_burst_enhance_rate) từ tâm pháp, đồ; Haste là tốc đánh
            public double Burst;
            // Dòng thuộc tính JX2 (Data/Jx2Attrs, đợt 7a): điểm sinh lực, nội lực, sát thương, phòng thủ; phần trăm tách ngoại, nội;
            // chính xác, né tránh theo điểm; kháng theo hệ; hồi theo % mỗi 10 giây; kháng khống chế, giảm độc, thương dược (phần)
            public double Hp, Mp, Dmg, Pdef, Mdef, PatkP, PdefP, MdefP, AccR, DodgeR, Res, HpRegP, MpRegP, CcRes, DotRed, HealIn, PotDur;
            // Phần trăm phòng thủ trang bị ngoại, nội (JX2 state_*_parmor_per_add, phần): nhân vào điểm phòng của giáp đúng loại, cùng lớp với điều
            // chỉnh phòng ngự hệ phái (Jx2Combat.DEF_ADJ)
            public double PdefEq, MdefEq;
            // Kháng khống chế theo loại của tâm pháp (phần): choáng, định thân, đánh lui, giảm làm chậm
            public double CcStun, CcRoot, CcKnock, CcSlow;
            // Điểm hộ giáp ngoại công, nội công (JX2 state_physical_armor_add, state_magic_armor_add của tâm pháp nền: 50 hoặc 80)
            public double PArmor, MArmor;
            // Nội lực gánh sát thương của tâm pháp (phần sát thương, sát thương mỗi điểm nội lực); tốc thi triển theo tiềm năng có trần
            public double MpGuard, MpGuardK;
            // Xác suất lên tầng chiêu cộng thêm của tâm pháp (JX2 state_cast_technique_rate: Khởi Vũ 1% tới 5%), vào cả tầng 2 lẫn tầng 3
            public double TierP;
            public double ResKim, ResMoc, ResThuy, ResHoa, ResTho;
            // Đợt 7b: phản đòn, bỏ qua phòng ngự, giảm nửa sát thương, giảm tiêu hao nội lực, chuyển sát thương thành nội lực (phần); giết địch hồi (điểm)
            public double Thorns, Pen, HalfDmg, ManaCost, ManaLeech, KillHp, KillMp;
            // Bỏ qua giảm thọ thương của đối phương (phần, Thương Hải Châu)
            public double IgnHalf;
            // Bạo phòng, giảm sát thương bạo kích, Phá Địch, Vô Cụ, kéo dài hỗ trợ, miễn dịch phá phòng, tấn công phạm vi (Thương Hải Châu)
            public double CritDef, CritDRes, PhaDich, VoCu, AtkBuffT, DefBuffT, IgnIgnDef, Spatter, IgnDodge;
            // Giảm thời gian trúng thương (phần, Thương Hải Châu); thể lực tối đa cộng thêm (điểm, phần)
            public double FastRec, StaminaPt, StaminaP, RetrRate;
            // Hỗ trợ mật tịch (điểm cộng vào dòng hỗ trợ, đợt MT2)
            public double BookAdd;
            public double ResOf(string e) => Res + (e == "kim" ? ResKim : e == "moc" ? ResMoc : e == "thuy" ? ResThuy : e == "hoa" ? ResHoa : e == "tho" ? ResTho : 0);
            /// <summary>Sổ nguồn của Chars.Breakdown; null ở mọi lượt tính thường</summary>
            public StatTrace Tr;
            public void Add(string k, double v)
            {
                Tr?.Rec(k, v);
                switch (k)
                {
                    case "hp": Hp += v; break;
                    case "mp": Mp += v; break;
                    case "dmg": Dmg += v; break;
                    case "pdef": Pdef += v; break;
                    case "mdef": Mdef += v; break;
                    case "patkP": PatkP += v; break;
                    case "pdefP": PdefP += v; break;
                    case "mdefP": MdefP += v; break;
                    case "pdefEq": PdefEq += v; break;
                    case "mdefEq": MdefEq += v; break;
                    case "accR": AccR += v; break;
                    case "dodgeR": DodgeR += v; break;
                    case "res": Res += v; break;
                    case "res_kim": ResKim += v; break;
                    case "res_moc": ResMoc += v; break;
                    case "res_thuy": ResThuy += v; break;
                    case "res_hoa": ResHoa += v; break;
                    case "res_tho": ResTho += v; break;
                    case "hpRegP": HpRegP += v; break;
                    case "mpRegP": MpRegP += v; break;
                    case "ccRes": CcRes += v; break;
                    case "ccStun": CcStun += v; break;
                    case "ccRoot": CcRoot += v; break;
                    case "ccKnock": CcKnock += v; break;
                    case "ccSlow": CcSlow += v; break;
                    case "mpGuard": MpGuard += v; break;
                    case "mpGuardK": MpGuardK = Math.Max(MpGuardK, v); break;
                    case "tierP": TierP += v; break;
                    case "dotRed": DotRed += v; break;
                    // Hiệu quả thương dược là kéo dài thời gian thuốc (chủ dự án chốt 29/12/2026); món lưu trước đó mang khóa cũ healIn của cùng dòng
                    // (state_medicine_time_increase là nguồn healIn duy nhất của đồ) nên cũng tính vào PotDur
                    case "healIn": case "potDur": PotDur += v; break;
                    case "thorns": Thorns += v; break;
                    case "pen": Pen += v; break;
                    case "halfDmg": HalfDmg += v; break;
                    case "manaCost": ManaCost += v; break;
                    case "manaLeech": ManaLeech += v; break;
                    case "killHp": KillHp += v; break;
                    case "killMp": KillMp += v; break;
                    case "ignHalf": IgnHalf += v; break;
                    case "critDef": CritDef += v; break;
                    case "critDRes": CritDRes += v; break;
                    case "phaDich": PhaDich += v; break;
                    case "voCu": VoCu += v; break;
                    case "atkBuffT": AtkBuffT += v; break;
                    case "defBuffT": DefBuffT += v; break;
                    case "ignIgnDef": IgnIgnDef += v; break;
                    case "ignDodge": IgnDodge += v; break;
                    case "spatter": Spatter += v; break;
                    case "fastRec": FastRec += v; break;
                    case "staminaPt": StaminaPt += v; break;
                    case "staminaP": StaminaP += v; break;
                    case "retrRate": RetrRate += v; break;
                    case "atkP": AtkP += v; break;
                    case "hpP": HpP += v; break;
                    case "defP": DefP += v; break;
                    case "crit": Crit += v; break;
                    case "critD": CritD += v; break;
                    case "haste": Haste += v; break;
                    case "burst": Burst += v; break;
                    case "leech": Leech += v; break;
                    case "mpRegen": MpRegen += v; break;
                    case "hpRegen": HpRegen += v; break;
                    case "speed": Speed += v; break;
                    case "xpP": XpP += v; break;
                    case "goldP": GoldP += v; break;
                    case "mpP": MpP += v; break;
                    // Chỉ tăng nội công (Thiếu Lâm La Hán Công)
                    case "matkP": MatkP += v; break;
                    // Chính xác, né tránh theo phần trăm (tâm pháp JX2: "Chính xác tăng 5%")
                    case "accP": AccP += v; break;
                    case "dodgeP": DodgeP += v; break;
                    case "npcP": NpcP += v; break;
                    case "bookAdd": BookAdd += v; break;
                    case "parmor": PArmor += v; break;
                    case "marmor": MArmor += v; break;
                    // Khóa lạ: bản web cộng vào p[k] = NaN rồi không ai đọc; bỏ qua
                }
            }
        }

        /// <summary>
        /// Cộng một dòng thuộc tính: khóa tiềm năng vào tiềm năng (khóa ngoài ATTR_IDS thì không ai đọc), Tất cả thuộc tính vào 5 tiềm năng
        /// ghép JX2 (bản Cao vào cả 8), còn lại vào phần trăm và điểm của Pct
        /// </summary>
        static void AddAffix(Char c, double[] a, Pct p, Affix f) => AddKV(c, a, p, f.K, f.V);
        static void AddKV(Char c, double[] a, Pct p, string k, double v)
        {
            if (k == "allPot5" || k == "allPot8")
            {
                for (int i = 0; i < a.Length; i++)
                    // Bản Cao vào tám tiềm năng cũ, không vào hai tiềm năng thêm ngày 29/12/2026 (chỉ có điểm tự phân)
                    if (k == "allPot8" ? i < Attrs.OLD8 : Array.IndexOf(Jx2Attrs.POT5, Attrs.ATTR_IDS[i]) >= 0) a[i] = (double.IsNaN(a[i]) ? 0 : a[i]) + v;
                return;
            }
            if (c.Attr.Has(k)) { int ai = Array.IndexOf(Attrs.ATTR_IDS, k); if (ai >= 0) a[ai] += v; }
            else p.Add(k, v);
        }
        /// <summary>
        /// Một dòng của món dưỡng thành (docs/thiet-ke/co-che-lech-29-12.md mục 2.3 f): dòng phát sinh khi mặc, hồi khi hạ địch cộng như dòng thường,
        /// kèm hiệu ứng 2, 3 khi mặc của cùng dòng (KimXa.WornAt: "Nội ngoại phòng +x%" ra cả hai loại); dòng kích hoạt khi đánh trúng, khi bị đánh và
        /// dòng sự kiện không cộng (Game.CharProcs dựng qua KimXa.Procs), nên món cũ đã rút dòng 13473 thôi cộng né tránh vĩnh viễn. Dòng không thuộc bảng
        /// dưỡng thành cộng như cũ. Không cấp phát
        /// </summary>
        static void AddDt(Char c, double[] a, Pct p, Affix f)
        {
            var l = KimXa.LineOf(f.J);
            if (l == null || !l.Extra) { AddAffix(c, a, p, f); return; }
            if (!KimXa.Worn(l)) return;
            AddAffix(c, a, p, f);
            int n = (int)(f.L ?? 1);
            for (int i = 1; i < 3; i++) if (KimXa.WornAt(l, i, n, out var k, out var v)) AddKV(c, a, p, k, v);
        }

        /// <summary>
        /// Bộ Bát Quái đang có hiệu lực (Item.Bs): bốn ô đầu, áo, vũ khí, quần đều mặc món cùng mã bộ, cùng nhóm và còn hiệu lực; null khi chưa đủ.
        /// Không cấp phát (CalcStats gọi)
        /// </summary>
        public static BqSuit BqSuitWorn(Char c, JsMap<Item> equip = null)
        {
            if (equip == null) equip = c.Equip;
            var h = equip["helm"]; if (h?.Bs == null || !IsActive(c, h)) return null;
            foreach (var s in BatQuai.PART_SLOT) { var it = equip[s]; if (it?.Bs == null || it.Bs.G != h.Bs.G || it.Bs.S != h.Bs.S || !IsActive(c, it)) return null; }
            return h.Bs;
        }

        /// <summary>
        /// Chỉ số của nhân vật từ tiềm năng, đồ đang mặc (equip, mặc định c.Equip), võ công, kinh mạch… tr: sổ nguồn của Breakdown (tab Chỉ số),
        /// mỗi nguồn ghi phần nó cộng và cuối lượt dựng dòng thành phần từng chỉ số; null ở mọi lượt tính thường nên đường nóng không cấp phát thêm
        /// </summary>
        public static Stats CalcStats(Char c, JsMap<Item> equip = null, StatTrace tr = null)
        {
            if (equip == null) equip = c.Equip;
            var sd = Skills.SECTS[c.Sect];
            // a = { ...c.attr }: chỉ số theo thứ tự ATTR_IDS, cộng khóa tiềm năng trên đồ
            var a = new double[Attrs.ATTR_IDS.Length];
            for (int i = 0; i < a.Length; i++) { var k = Attrs.ATTR_IDS[i]; a[i] = c.Attr.TryGet(k, out var v) ? v : double.NaN; }
            var p = new Pct { Tr = tr };
            double iAtk = 0, iDef = 0, iHp = 0, hpReg = 0, dotP = 0;
            // Chỉ số JX2 của đồ (docs/thiet-ke/chien-dau-jx2.md): khoảng sát thương vũ khí, điểm phòng của mão, áo, hạ y
            double wPMin = 0, wPMax = 0, wMMin = 0, wMMax = 0, ePdef = 0, eMdef = 0;
            // Món Bát Quái đã kích hoạt đang mặc (quẻ, cấp quẻ) cho dòng quẻ kép ở dưới; mảng chỉ cấp khi có món như vậy
            int nbq = 0; int[] bqG = null, bqL = null; bool[] bqV = null;
            foreach (var kv in equip)
            {
                var it = kv.Value;
                if (!IsActive(c, it)) continue;
                // Sổ nguồn: chỉ số gốc mang tên món, dòng thuộc tính thêm "(dòng)", đá quý khảm ghi riêng
                string slotN = tr != null ? Items.SLOT_NAME[it.Slot] ?? it.Slot : null, itemN = tr != null ? slotN + ": " + Items.ItemName(it) : null;
                if (tr != null) tr.Src = itemN;
                if (Items.HasJx2Base(it))
                {
                    var j = Items.Jx2Of(it); wPMin += j.PMin; wPMax += j.PMax; wMMin += j.MMin; wMMax += j.MMax; ePdef += j.PDef; eMdef += j.MDef;
                    if (tr != null) { tr.Rec("eq.pmin", j.PMin); tr.Rec("eq.pmax", j.PMax); tr.Rec("eq.mmin", j.MMin); tr.Rec("eq.mmax", j.MMax); tr.Rec("eq.pdef", j.PDef); tr.Rec("eq.mdef", j.MDef); }
                }
                else if (it.T == null)
                {
                    double m = Items.PlusMul(it); iAtk += it.Atk * m; iDef += it.Def * m; iHp += it.Hp * m;
                    if (tr != null) { tr.Rec("eq.atk", it.Atk * m); tr.Rec("eq.def", it.Def * m); tr.Rec("eq.hp", it.Hp * m); }
                }
                if (tr != null) tr.Src = itemN + " (dòng)";
                // Món dưỡng thành (Kim Xà, Hào Hiệp, Thiên Hạ Vô Song…): dòng theo điều kiện phát sinh của bảng (AddDt); món khác cộng dòng như cũ
                bool dt = KimXa.IsDt(it);
                if (dt) foreach (var f in it.Affix) AddDt(c, a, p, f);
                else foreach (var f in it.Affix) AddAffix(c, a, p, f);
                // Dòng ẩn Kim Xà đã mở theo cấp dưỡng thành
                if (it.Hide != null) for (int hi = 0; hi < it.Hide.Count; hi++) if (KimXa.Unlocked(it, hi)) { if (dt) AddDt(c, a, p, it.Hide[hi]); else AddAffix(c, a, p, it.Hide[hi]); }
                // Đá quý đang khảm: hiệu ứng theo ô thuộc tính của món (Data/Gem.cs)
                if (tr != null && it.Gem != null) tr.Src = slotN + ": đá quý khảm";
                if (it.Gem != null) { int part = Gem.PartOf(it.Slot); for (int gi = 0; gi < it.Gem.Count; gi++) if (it.Gem[gi] > Gem.HOLE_EMPTY) foreach (var f in Gem.Live(Gem.DefP(it.Gem[gi]), part)) AddAffix(c, a, p, f); }
                // Dòng cố định của mẫu JX2 (không lưu trên món, đọc từ mẫu)
                if (tr != null) tr.Src = itemN + " (dòng)";
                if (it.T != null) foreach (var f in Jx2Attrs.FixedLive(Jx2Items.Get(it.T))) AddAffix(c, a, p, f);
                // Linh thạch (Khảm) đã khảm nằm ở it.Affix (cộng ở trên); món Bát Quái đã kích hoạt góp quẻ kép (Data/BatQuai.cs)
                if (it.Kh == true && nbq < 4)
                {
                    int bg = BatQuai.Gua(it);
                    if (bg >= 0)
                    {
                        if (bqG == null) { bqG = new int[4]; bqL = new int[4]; bqV = new bool[4]; }
                        bool vo = BatQuai.IsVo(it); bqG[nbq] = bg; bqL[nbq] = BatQuai.GuaLv(it); bqV[nbq] = vo; nbq++;
                        // Đồ [Vô] (chủ dự án chốt 02/01/2027): ba dòng quẻ kép tự chọn ở cấp 8, thay cho quẻ kép tự ghép của chính nó
                        if (vo && it.Vd != null) for (int vi = 0; vi < it.Vd.Count; vi++) foreach (var f in BatQuai.TwinLive8((int)it.Vd[vi])) AddAffix(c, a, p, f);
                    }
                }
            }
            // Quẻ kép (twin_diagram, engine 0x76ac90): mỗi cặp món Bát Quái đã kích hoạt cho món này một dòng tạm theo quẻ của nó và quẻ món kia,
            // cấp trung bình cấp quẻ của cặp; tính lại mỗi lần, không lưu. Món chưa kích hoạt không góp (lời Thần Du Chân Nhân) [Đ]
            if (tr != null) tr.Src = "Bát Quái";
            for (int bi = 0; bi < nbq; bi++)
                for (int bj = 0; bj < nbq; bj++)
                    if (bi != bj && !bqV[bi]) foreach (var f in BatQuai.TwinLive(bqG[bi], bqG[bj], BatQuai.TwinLv(bqL[bi], bqL[bj]))) AddAffix(c, a, p, f);
            // Bộ Bát Quái (ba_gua_suit, docs/thiet-ke/bat-quai.md mục 9): mặc đủ bốn món đầu, áo, vũ khí, quần cùng một nhóm đã hợp, cả bốn còn hiệu
            // lực thì cộng các dòng bộ (lưu trên món lúc hợp)
            var bqs = BqSuitWorn(c, equip); if (bqs?.A != null) foreach (var f in bqs.A) AddAffix(c, a, p, f);
            // Thú cưỡi đang cưỡi (docs/thiet-ke/thu-cuoi.md mục 2.3): dòng gốc khác tốc chạy cộng như dòng đồ; tốc chạy của ngựa cộng ngoài trần ở dưới
            var ride = Mounts.RideOf(c);
            if (tr != null) tr.Src = "Thú cưỡi";
            if (ride != null) foreach (var f in Mounts.LiveBase(ride)) AddAffix(c, a, p, f);
            // Dòng script gắn thêm khi phát ngựa (Char.MountInfo, Mã Bài 3,403…): tốc chạy cộng ngoài trần, dòng khác như dòng đồ
            var rline = ride != null && c.MountInfo != null ? c.MountInfo[ride.Id]?.Lines : null; double rideSpd = ride?.SpeedP ?? 0;
            if (rline != null) { foreach (var f in Mounts.Live(rline)) AddAffix(c, a, p, f); foreach (var l in rline) rideSpd += Mounts.LineSpeed(l); }
            // Kinh mạch (Data/KinhMach.cs): thuộc tính các huyệt đã đả thông theo tầng; chưa có cảnh giới thì bỏ qua cả vòng
            if (tr != null) tr.Src = "Kinh mạch";
            if (c.Mats != null && c.Mats[KinhMach.K_REALM] > 0)
                foreach (var nd in KinhMach.NODES)
                {
                    int kl = (int)Math.Max(0, c.Mats[KinhMach.NodeKey(nd.Id)]); if (kl <= 0) continue;
                    for (int ai = 0; ai < nd.Attrs.Length; ai++) foreach (var f in KinhMach.LiveAt(nd, ai, kl)) AddAffix(c, a, p, f);
                    // Kỹ năng huyệt cuối mạch (Game.KinhMach.Skill.cs): Nội Hỏa bị động, Phá Phủ còn giờ, Cấp Tốc đang bật
                    if (nd.Id == KinhMach.SK_NOI_HOA) foreach (var f in KinhMach.NoiHoaLive(Math.Min(6, kl))) AddAffix(c, a, p, f);
                    else if (nd.Id == KinhMach.SK_PHA_PHU && c.Mats[KinhMach.K_PHA_PHU_END] > c.Clock) foreach (var f in KinhMach.PhaPhuLive(Math.Min(6, kl))) AddAffix(c, a, p, f);
                    else if (nd.Id == KinhMach.SK_CAP_TOC && c.Mats[KinhMach.K_CAP_TOC] > 0) foreach (var f in KinhMach.CapTocLive(Math.Min(6, kl), (int)Math.Max(0, Math.Min(9, c.Mats[KinhMach.K_CAP_TOC_N])))) AddAffix(c, a, p, f);
                }
            // Thuốc, bánh có hạn (Data/LatVat.cs, Sim/Game.LatVat.cs): giờ hết ở c.Mats theo c.Clock; Ngũ Hoa, Thất Hoa nhóm 196 một món, Bánh ít
            // Bát Bảo cả năm tiềm năng, Bánh ít chân gà sinh lực tối đa theo phần trăm. Mảng dòng dựng sẵn, không cấp phát
            if (tr != null) tr.Src = "Thuốc, món ăn";
            if (c.Mats != null)
            {
                int tnt = (int)c.Mats[LatVat.K_TNT];
                if (tnt >= 1 && tnt <= LatVat.TNT.Length && c.Mats[LatVat.K_TNT_END] > c.Clock) foreach (var f in LatVat.TNT_LIVE[tnt - 1]) AddAffix(c, a, p, f);
                if (c.Mats[LatVat.K_BB_END] > c.Clock) foreach (var f in LatVat.BB_LIVE) AddAffix(c, a, p, f);
                if (c.Mats[LatVat.K_GA_END] > c.Clock) foreach (var f in LatVat.GA_LIVE) AddAffix(c, a, p, f);
                // Món ăn cấp 6 (Bánh Bột Vàng, Minh Nguyệt Dạ, Tây Bắc Vọng): mỗi món một mã dược hiệu riêng nên cộng dồn với nhau
                for (int fi = 0; fi < LatVat.FOOD.Length; fi++) if (c.Mats[LatVat.K_FOOD_END[fi]] > c.Clock) foreach (var f in LatVat.FOOD_LIVE[fi]) AddAffix(c, a, p, f);
            }
            // Dung Luyện (Data/DungLuyen.cs): hai thuộc tính theo cấp mỗi vị trí, chỉ khi ô đó đang mặc món còn hiệu lực
            if (tr != null) tr.Src = "Dung Luyện";

            if (c.Mats != null)
                for (int dp = 0; dp < DungLuyen.SLOT.Length; dp++)
                {
                    int dl = DungLuyen.Lvl(c, dp); if (dl <= 0) continue;
                    var dit = equip?[DungLuyen.SLOT[dp]]; if (dit == null || !IsActive(c, dit)) continue;
                    foreach (var f in DungLuyen.Live(dp, dl)) AddAffix(c, a, p, f);
                }
            // Danh hiệu (Data/DanhHieu.cs): dòng khi đeo của danh hiệu đang đeo, dòng khi không đeo của mọi danh hiệu đã có còn lại
            if (tr != null) tr.Src = "Danh hiệu";
            if (c.Mats != null)
            {
                int dhDeo = (int)c.Mats[DanhHieu.K_DEO];
                foreach (var dh in DanhHieu.ALL)
                {
                    int dl = DanhHieu.Lv(c, dh); if (dl <= 0) continue;
                    foreach (var f in dh.Id == dhDeo ? dh.WearLive[dl - 1] : dh.HaveLive[dl - 1]) AddAffix(c, a, p, f);
                }
            }
            // Văn Sức (Chars.VanSuc.cs): điểm công, thủ ngũ hành, điểm thủ theo cường hóa, thưởng bộ năm món
            if (tr != null) tr.Src = "Văn Sức";
            VanSucStats(c, equip, a, p, out var eleAtk, out var eleDef);
            // Thưởng bộ đồ (đợt 8): đếm số ô đang mặc món còn hiệu lực của cùng bộ, bật dòng theo Jx2Attrs.SuitOn
            if (tr != null) tr.Src = "Thưởng bộ đồ";
            if (Jx2Attrs.SUITS.Count > 0)
            {
                var sets = new SuitDef[8]; var cnt = new int[8]; int ns = 0;
                foreach (var kv in equip)
                {
                    var it = kv.Value; if (it?.T == null || !IsActive(c, it)) continue;
                    var d = Jx2Attrs.SuitOf(Jx2Items.Get(it.T)); if (d == null) continue;
                    int at = Array.IndexOf(sets, d, 0, ns); if (at < 0 && ns < sets.Length) { at = ns++; sets[at] = d; }
                    if (at >= 0) cnt[at]++;
                }
                for (int i = 0; i < ns; i++)
                {
                    int on = Jx2Attrs.SuitOn(sets[i], cnt[i]);
                    for (int k = 0; k < on; k++) foreach (var f in Jx2Attrs.SuitLive(sets[i], k)) AddAffix(c, a, p, f);
                }
            }
            // Thương Hải Châu (Data/ThuongHai.cs): dòng của 7 ô châu và bộ châu cộng như dòng đồ; điểm công ngũ hành cộng chung mảng với Văn Sức
            if (tr != null) tr.Src = "Thương Hải Châu";
            foreach (var f in ThuongHai.Affixes(c))
            {
                if (!VanSuc.EleKey(f.K, out _, out _)) { AddAffix(c, a, p, f); continue; }
                if (eleAtk == null) { eleAtk = new double[Attrs.ELEMS.Length]; eleDef = new double[Attrs.ELEMS.Length]; }
                VanSuc.AddEle(eleAtk, eleDef, f);
            }
            // Tâm pháp có trị số theo thuộc tính (SkillDef.PassiveK): hệ số mỗi điểm theo [chỉ số Skills.K_STATS × 5 + thứ tự Jx2Combat.ATTR5]
            double[] pk5 = null;
            // Tốc đánh, tốc thi triển theo tiềm năng của từng tâm pháp (PassiveK "haste.*", "burst.*"), mỗi tâm pháp kẹp trần riêng (Passive
            // "hasteCap", "burstCap")
            List<(double[] k5, double cap)> hk = null, bk = null;
            foreach (var kv in c.Skills)
            {
                // Chiêu kiểu cũ nhân số liệu với tầng; chiêu kiểu mới lấy số đúng cấp (Skills.At). Chiêu của nhánh khác không có tác dụng
                var sk = Skills.SKILL[kv.Key]; if (sk?.Passive == null || !Skills.InUse(sk, c.Sect, c.Branch)) continue;
                // Ngự Mã Thuật (horse_limit 2): chỉ có tác dụng khi đang cưỡi (phần phòng ngự theo bậc ngựa cộng ở dưới)
                if (kv.Key == MountRules.HORSE_SKILL && ride == null) continue;
                // Bị động theo loại vũ khí (đao pháp, côn pháp): chỉ có tác dụng khi đang cầm đúng loại
                if (!string.IsNullOrEmpty(sk.Weapon) && equip["weapon"]?.WeaponType != sk.Weapon) continue;
                bool nw = Skills.IsNew(sk); double lv = nw ? 1 : kv.Value; var at = nw ? Skills.At(sk, kv.Value) : sk; var ps = at.Passive;
                if (tr != null) tr.Src = sk.Name ?? kv.Key;
                foreach (var e in ps)
                {
                    // Tâm pháp mật tịch cộng tiềm năng (docs/thiet-ke/mat-tich-day-du.md mục 4): "Tất cả thuộc tính" vào năm tiềm năng JX2, khóa
                    // tiềm năng riêng vào đúng tiềm năng đó, như dòng đồ (AddAffix): ngoài trần điểm tự phân, vẫn kẹp trần tổng ở T(k)
                    if (e.Key == "allPot5") { for (int i = 0; i < a.Length; i++) if (JX2_ATTR[i] >= 0) a[i] = (double.IsNaN(a[i]) ? 0 : a[i]) + e.Value * lv; continue; }
                    if (e.Key == "coluc" || e.Key == "phanxa" || e.Key == "noinang" || e.Key == "thechat" || e.Key == "cambien")
                    { int ai = Array.IndexOf(Attrs.ATTR_IDS, e.Key); if (ai >= 0) a[ai] = (double.IsNaN(a[ai]) ? 0 : a[ai]) + e.Value * lv; continue; }
                    if (e.Key == "hpRegenP") hpReg += e.Value * lv; else if (e.Key == "dotP") dotP += e.Value * lv; else if (e.Key != "hasteCap" && e.Key != "burstCap") p.Add(e.Key, e.Value * lv);
                }
                if (at.PassiveK != null)
                    foreach (var e in at.PassiveK)
                    {
                        if (!Skills.SplitK(e.Key, out int st, out int ai) || JX2_ATTR[ai] < 0) continue;
                        if (st == Skills.K_HASTE || st == Skills.K_BURST)
                        {
                            bool bu = st == Skills.K_BURST; var l5 = bu ? (bk ??= new List<(double[], double)>()) : (hk ??= new List<(double[], double)>());
                            double cap = ps.TryGet(bu ? "burstCap" : "hasteCap", out var hc) ? hc : 1;
                            int j = l5.FindIndex(x => x.cap == cap); if (j < 0) { l5.Add((new double[5], cap)); j = l5.Count - 1; }
                            l5[j].k5[JX2_ATTR[ai]] += e.Value; continue;
                        }
                        (pk5 ??= new double[Skills.K_STATS.Length * 5])[st * 5 + JX2_ATTR[ai]] += e.Value * lv;
                    }
            }
            // Chân Võ Mật Tịch (Chars.ChanVo.cs): tầng chỉ số của cuốn đang mang đã thăng hoa, chỉ khi đúng hệ phái lúc thăng hoa
            if (tr != null) tr.Src = "Chân Võ Mật Tịch";
            ChanVoStats(c, p);
            if (tr != null) tr.Src = null;
            // Ngự Mã Thuật khi cưỡi (state_horse_armor_add + state_horse_armor_add_lvl_enhance / 100 × bậc ngựa): cộng vào hộ giáp ngoại, nội công
            if (ride != null && c.Skills[MountRules.HORSE_SKILL] > 0 && Skills.SKILL[MountRules.HORSE_SKILL] is SkillDef hsk && Skills.InUse(hsk, c.Sect, c.Branch))
            { double ha = MountRules.HorseArmor(c.Skills[MountRules.HORSE_SKILL], ride.Tier); p.PArmor += ha; p.MArmor += ha; }
            // Trần tổng mỗi tiềm năng: mức cảnh giới Kinh mạch (999 tới 2.200) cộng 50 mỗi lần trùng sinh từ lần thứ 6 (KinhMach.AttrCap, Attrs.TotalCap)
            double attrCap = KinhMach.AttrCap(c);
            // Cộng dồn phần tuyến tính và số điểm vào từng đường tiệm cận theo bảng ATTRS
            var lin = new double[LIN_KEYS.Length];
            var cp = new double[CURVE_KEYS.Length];
            for (int i = 0; i < Attrs.ATTR_IDS.Length; i++)
            {
                double pts = a[i]; if (double.IsNaN(pts)) pts = 0; // a[k] ?? 0 (NaN không bị ?? bắt, nhưng `if (!pts) continue` bỏ qua)
                if (pts == 0) continue;
                // Năm tiềm năng mang tác dụng thuộc tính JX2 (Sức Mạnh, Thân Pháp, Nội Công, Dẻo Dai, Linh Hoạt) tính riêng ở dưới
                if (JX2_ATTR[i] >= 0) continue;
                // Tiềm năng riêng của game (dòng đồ, từ 29/12/2026 cả điểm tự phân) chịu cùng trần tổng
                pts = Math.Min(attrCap, pts);
                foreach (var (lk, v) in LIN[i]) lin[lk] += pts * v;
                foreach (var ck in CUR[i]) cp[ck] = cp[ck] + pts;
                if (tr != null)
                {
                    string an = Attrs.ATTRS[Attrs.ATTR_IDS[i]]?.Name ?? Attrs.ATTR_IDS[i];
                    foreach (var (lk, v) in LIN[i]) tr.Rec("lin." + LIN_KEYS[lk], an, pts * v);
                    foreach (var ck in CUR[i]) tr.Rec("cur." + CURVE_KEYS[ck], an, pts);
                }
            }
            double cv(int k, double extra = 0) => Attrs.Curve(cp[k] + extra, CAP[k] ?? 0);
            // Phần trăm từ đồ và tâm pháp cũ đổi thành điểm, đi chung đường cong để không phá trần
            var CAPS = Attrs.CAPS;
            // Năm thuộc tính JX2 (Sức mạnh, Thân pháp, Nội công, Gân cốt, Linh hoạt): điểm khởi đầu + phần tự cộng theo hệ phái + điểm tự
            // phân và dòng đồ (a), trần 999
            string br = string.IsNullOrEmpty(c.Branch) ? null : c.Branch;
            // Gốc (điểm khởi đầu + điểm tự phân + dòng đồ) chịu trần, phần tự cộng của hệ phái cộng ngoài trần như engine (VA 0x60737e)
            bool g1 = Goc1(c);
            double T(int k) { int ai = JX2_IDX[k]; double v = a[ai]; if (double.IsNaN(v)) v = 0; return Math.Min(attrCap, (g1 ? 1 : Jx2Combat.START[k]) + v) + Jx2Combat.Bounce(br, c.Lvl, k); }
            double str = T(0), dex = T(1), ene = T(2), vit = T(3), obs = T(4), sum5 = str + dex + ene + vit + obs;
            // Thần thông đang vận (Khai ngộ, tieu-the-gioi.md mục 4): không vận gì thì mọi số giữ nguyên
            var tl = c.TheLuc; bool tt = tl?.Slots != null && tl.Slots.Count > 0;
            double Tt(string e) => tt ? TheLuc.ThanBonus(tl, e) : 0;
            double crit = Math.Min(Jx2Combat.CRIT_CAP, Jx2Combat.CRIT_BASE + Jx2Combat.CRIT_OBS * obs + p.Crit) + (tt ? Tt("crit") : 0);
            double hasteK = 0;
            if (hk != null) foreach (var (k5, cap) in hk) hasteK += Math.Min(cap, k5[0] * str + k5[1] * dex + k5[2] * ene + k5[3] * vit + k5[4] * obs);
            double haste = Math.Min(CAPS.Haste, Jx2Combat.HASTE_DEX * dex + Jx2Combat.HASTE_OBS * obs + p.Haste + hasteK);
            // Tốc thi triển không có phần tiềm năng chung, chỉ từ tâm pháp, đồ, tăng sức có state_burst_enhance_rate
            double burstK = 0;
            if (bk != null) foreach (var (k5, cap) in bk) burstK += Math.Min(cap, k5[0] * str + k5[1] * dex + k5[2] * ene + k5[3] * vit + k5[4] * obs);
            double burst = Math.Min(CAPS.Haste, p.Burst + burstK);
            // Tốc chạy của ngựa cộng vào phần trăm tốc chạy như engine (Run × (100 + %tốc)/100), ngoài trần CAPS.Speed của đồ, chiêu
            double speed = Math.Min(CAPS.Speed, p.Speed) + (tt ? Tt("speed") : 0) + rideSpd;
            // Đan Tiểu Thế Giới (tieu-the-gioi.md mục 5): phần trăm vĩnh viễn nhân vào chỉ số cuối, mỗi chỉ số tối đa TheLuc.PILL_CAP
            var pill = c.TheLuc?.Pill;
            double PillK(string k) => pill == null ? 1 : 1 + Math.Min(TheLuc.PILL_CAP, Math.Max(0, pill[k]));
            // Huyệt Kiên Tĩnh, Chính Doanh, Âm Đô (KinhMach.PerOf): phần sinh lực do Gân cốt, phần công do Sức mạnh (ngoại), Nội công (nội) tăng thêm %
            KinhMach.PerOf(c, out double kmVit, out double kmStr, out double kmEne);
            double vitLife = kmVit > 0 ? (Jx2Combat.LifeOf(br, c.Lvl, vit) - Jx2Combat.LifeOf(br, c.Lvl, 0)) * kmVit : 0;
            double hpMax = Jx2Combat.RoundLife((Jx2Combat.LifeOf(br, c.Lvl, vit) + vitLife + lin[L_HP] + iHp + p.Hp) * (1 + p.HpP) * PillK("hp"));
            // Kháng từ đồ đổi thành điểm, đi chung đường cong của Ý Chí để không phá trần
            var res = new JsMap<double>();
            foreach (var e in Attrs.ELEMS) res[e] = Math.Min(CAPS.EleRes, Attrs.BaseRes(c.Lvl) + cv(C_ELERES, Attrs.RatingOf(p.ResOf(e), CAP[C_ELERES] ?? 0.3)));
            res["vo"] = 0;
            // Công: sát thương vũ khí + Sức mạnh (ngoại) hoặc Nội công (nội), mỗi điểm +1 vào cả hai đầu; nhánh có tâm pháp cộng Thân pháp,
            // Linh hoạt vào công kích theo ATK_EXTRA; tâm pháp cộng điểm sát thương theo thuộc tính (pk5). Đồ cũ (chưa có mẫu JX2) và dòng
            // điểm sát thương cộng thẳng
            double[] ex = br != null && Jx2Combat.ATK_EXTRA.TryGetValue(br, out var exv) ? exv : null;
            bool noi = Skills.DmgOf(c.Sect, c.Branch) == "noi";
            double K(int st) { int o = st * 5; return pk5 == null ? 0 : pk5[o] * str + pk5[o + 1] * dex + pk5[o + 2] * ene + pk5[o + 3] * vit + pk5[o + 4] * obs; }
            double kDmg = K(Skills.K_DMG);
            // Thời gian hỗ trợ kéo dài theo tiềm năng (Ngọc Nữ Tâm Kinh 0,2% mỗi điểm Thân pháp): trị trạng thái JX2 là số phần trăm nguyên, bỏ
            // phần lẻ như mô tả chiêu
            double PctFloor(double x) => Math.Floor(x * 100 + 1e-9) / 100;
            double kAtkBuffT = PctFloor(K(Skills.K_ATKBUFFT)), kDefBuffT = PctFloor(K(Skills.K_DEFBUFFT));
            double pAdd = (ex != null && !noi ? ex[0] * str * (1 + kmStr) + ex[1] * dex + ex[2] * obs : str * (1 + kmStr)) + iAtk + p.Dmg + kDmg + lin[L_PATK];
            double mAdd = (ex != null && noi ? ex[0] * ene * (1 + kmEne) + ex[1] * dex + ex[2] * obs : ene * (1 + kmEne)) + iAtk + p.Dmg + kDmg + lin[L_MATK];
            double pk = (1 + p.AtkP + p.PatkP) * PillK("patk"), mk = (1 + p.AtkP + p.MatkP) * PillK("matk");
            if (tt) { double dk = 1 + Tt("dmg"); pk *= dk; mk *= dk; }
            double pMin = Math.Floor((wPMin + pAdd) * pk), pMax = Math.Max(pMin + 1, Math.Floor((wPMax + pAdd) * pk));
            double mMin = Math.Floor((wMMin + mAdd) * mk), mMax = Math.Max(mMin + 1, Math.Floor((wMMax + mAdd) * mk));
            // Phòng: điểm phòng của trang bị (trừ điều chỉnh phòng ngự hệ phái) + phần của Gân cốt cho cả ngoại lẫn nội (chủ dự án chốt
            // 29/12/2026: Gân cốt cho nội phòng bằng ngoại phòng, Nội công thôi cho nội phòng; JX2 gốc là Nội công cho nội phòng) + dòng điểm phòng.
            // Phần trăm phòng thủ trang bị của dòng đồ (PdefEq, MdefEq: state_*_parmor_per_add) cộng vào cùng hệ số với điều chỉnh hệ phái
            // (state_*_parmor_per_dec_no_ignore), vì engine tính hai magic này trên trị phòng thủ của trang bị; hệ số không xuống dưới 0
            double[] adj = br != null && Jx2Combat.DEF_ADJ.TryGetValue(br, out var adjv) ? adjv : null;
            double vitDef = Jx2Combat.DefOf(vit);
            double pdef = (ePdef * Math.Max(0, 1 - (adj?[0] ?? 0) + p.PdefEq) + vitDef + iDef + lin[L_PDEF] + p.Pdef + K(Skills.K_PDEF)) * (1 + p.DefP) * PillK("pdef");
            double mdef = (eMdef * Math.Max(0, 1 - (adj?[1] ?? 0) + p.MdefEq) + vitDef + iDef + lin[L_MDEF] + p.Mdef + K(Skills.K_MDEF)) * (1 + p.DefP) * PillK("mdef");
            double mpMax = Js.Round((Jx2Combat.ManaOf(br, c.Lvl, ene) + lin[L_MP] + p.Mp) * (1 + p.MpP) * PillK("mp"));
            // Mảng tiềm năng giữ làm Stats.Pot (NaN của tiềm năng chưa có thành 0; mọi chỗ đọc ở trên đã coi NaN là 0)
            for (int i = 0; i < a.Length; i++) if (double.IsNaN(a[i])) a[i] = 0;
            var stats = new Stats
            {
                Pot = a,
                Patk = (pMin + pMax) / 2, Matk = (mMin + mMax) / 2, PatkMin = pMin, PatkMax = pMax, MatkMin = mMin, MatkMax = mMax, WpnPMin = wPMin, WpnPMax = wPMax, PArmor = p.PArmor, MArmor = p.MArmor,
                Pdef = Math.Floor(pdef), Mdef = Math.Floor(mdef), PdefP = Math.Min(0.95, p.PdefP), MdefP = Math.Min(0.95, p.MdefP),
                HpMax = hpMax, MpMax = mpMax,
                DodgeR = (Jx2Combat.DODGE_LV * (c.Lvl + Jx2Combat.LV_ADD) + Jx2Combat.DODGE_TL * Jx2Combat.TlTimes(c.Rebirth) + Jx2Combat.DODGE_PT * sum5 + lin[L_DODGER] + p.DodgeR) * (1 + p.DodgeP) * (tt ? 1 + Tt("dodge") : 1),
                AccR = (Jx2Combat.ACC_LV * (c.Lvl + Jx2Combat.LV_ADD) + Jx2Combat.ACC_TL * Jx2Combat.TlTimes(c.Rebirth) + Jx2Combat.ACC_PT * sum5 + lin[L_ACCR] + p.AccR + K(Skills.K_ACC)) * (1 + p.AccP) * (tt ? 1 + Tt("acc") : 1),
                Crit = crit, CritD = Jx2Combat.CRIT_DMG + p.CritD, Haste = haste, Burst = burst, Speed = 4.3 * (1 + speed),
                Cdr = Math.Min(CAPS.Cdr, cv(C_CDR)), ResGain = Math.Min(CAPS.ResGain, cv(C_RESGAIN)),
                CcRes = Math.Min(CAPS.CcRes, cv(C_CCRES, Attrs.RatingOf(p.CcRes, CAP[C_CCRES] ?? 0.7))),
                MpGuard = p.MpGuard, MpGuardK = p.MpGuardK,
                CcStun = Math.Min(CAPS.CcRes, p.CcStun), CcRoot = Math.Min(CAPS.CcRes, p.CcRoot), CcKnock = Math.Min(CAPS.CcRes, p.CcKnock), CcSlow = Math.Min(CAPS.CcRes, p.CcSlow),
                DotRed = Math.Min(CAPS.DotRed, cv(C_DOTRED, Attrs.RatingOf(p.DotRed, CAP[C_DOTRED] ?? 0.5))),
                HealIn = Math.Min(CAPS.HealIn, cv(C_HEALIN, Attrs.RatingOf(p.HealIn, CAP[C_HEALIN] ?? 0.8))), Res = res,
                // Bốn tiềm năng tự phân mới (docs/thiet-ke/tiem-nang.md mục 9): Ý Chí rút ngắn hiệu ứng xấu; Linh Thức tỉ lệ, kéo dài hiệu ứng, xuyên kháng
                // ngũ hành (Game.ProcP, CcResist, DebuffDurK, Hit đọc)
                CcDur = Math.Min(CAPS.CcDur, cv(C_CCDUR)), EffHit = Math.Min(CAPS.EffHit, cv(C_EFFHIT)), EffDur = Math.Min(CAPS.EffDur, cv(C_EFFDUR)), ResPen = Math.Min(CAPS.ResPen, cv(C_RESPEN)),
                // Khí Hải: tăng hồi phục nội lực nhận được (Game.MpIn nhân vào nội lực hồi từ nguồn ngoài)
                MpHealIn = Math.Min(CAPS.MpHealIn, cv(C_MPHEALIN)),
                PotDur = Math.Min(Economy.POT_DUR_MAX, p.PotDur),
                Tier2 = Math.Min(CAPS.Tier2, cv(C_TIER2) + p.TierP), Tier3 = Math.Min(CAPS.Tier3, cv(C_TIER3) + p.TierP), Drop = cv(C_DROP) + (tt ? Tt("luck") : 0), LuckGold = cv(C_LUCKGOLD), Stone = cv(C_STONE), Qual = cv(C_QUAL),
                // Hồi theo % mỗi 10 giây của đồ JX2: một phần mười mỗi giây
                Leech = p.Leech + (tt ? Tt("leech") : 0),
                HpRegen = (1 + c.Lvl * 0.25 + p.HpRegen + hpMax * (hpReg + p.HpRegP / 10)) * PillK("hpReg") + (tt ? hpMax * Tt("hpReg") : 0),
                MpRegen = (2.2 + c.Lvl * 0.09 + lin[L_MPREGEN] + p.MpRegen + mpMax * p.MpRegP / 10) * PillK("mpReg") + (tt ? mpMax * Tt("mpReg") : 0),
                Dr = tt ? Tt("dr") : 0, DotP = dotP, XpP = p.XpP + (tt ? Tt("luck") : 0), GoldP = p.GoldP,
                // Trần riêng của từng dòng (Attrs.CAPS chưa có các chỉ số này)
                Thorns = Math.Min(0.5, p.Thorns + (tt ? Tt("thorns") : 0)), Pen = Math.Min(0.6, p.Pen), HalfDmg = Math.Min(0.5, p.HalfDmg), ManaCost = Math.Min(0.5, p.ManaCost),
                ManaLeech = Math.Min(0.2, p.ManaLeech), KillHp = p.KillHp, KillMp = p.KillMp, NpcP = p.NpcP, IgnHalf = p.IgnHalf, BookAdd = p.BookAdd,
                CritDef = p.CritDef, CritDRes = p.CritDRes + Math.Min(CAPS.CritDRes, cv(C_CRITDRES)), PhaDich = p.PhaDich, VoCu = p.VoCu, AtkBuffT = p.AtkBuffT + kAtkBuffT, DefBuffT = p.DefBuffT + kDefBuffT,
                IgnIgnDef = p.IgnIgnDef, Spatter = p.Spatter, IgnDodge = Math.Min(1, p.IgnDodge), Recover = Jx2Combat.HURT_FRAMES, FastRec = p.FastRec, RetrRate = p.RetrRate,
                StaminaMax = Jx2Combat.STAMINA_BASE * (1 + p.StaminaP) + p.StaminaPt, Pts = PtsOf(a, str, dex, ene, vit, obs, attrCap),
                EleAtk = eleAtk, EleDef = eleDef,
            };
            if (tr != null) { tr.Stats = stats; BreakRows(); }
            return stats;

            // Dòng thành phần từng chỉ số cho tab Chỉ số (chỉ chạy khi có sổ nguồn), đúng công thức ở trên; dòng bằng 0 thì bỏ
            void BreakRows()
            {
                string An(int k5) => Attrs.ATTRS[Jx2Combat.ATTR5[k5]]?.Name ?? Jx2Combat.ATTR5[k5];
                string Nb(double x) => Js.Grp(Math.Floor(x));
                string Pc(double x) => StatTrace.B.P(x);
                double[] av = { str, dex, ene, vit, obs };
                string Al(int k5) => An(k5) + " " + Nb(av[k5]);

                // Ngoại công, nội công: vũ khí, thuộc tính chính (nhánh có tâm pháp cộng thêm Thân pháp, Linh hoạt), đồ cũ, dòng điểm sát thương,
                // võ công theo tiềm năng, tiềm năng riêng; rồi phần trăm công, đan, thần thông nhân vào
                void Atk(string id, bool mg)
                {
                    var rw = tr.Row(id);
                    foreach (var (sv, hiV) in tr.Of(mg ? "eq.mmax" : "eq.pmax")) rw.Range(sv, tr.At(mg ? "eq.mmin" : "eq.pmin", sv), hiV);
                    double km = mg ? kmEne : kmStr, mainV = mg ? ene : str; int mk5 = mg ? 2 : 0;
                    string kmTxt = km > 0 ? " (kinh mạch +" + Pc(km) + ")" : "";
                    if (ex != null && mg == noi) { rw.Pt(Al(mk5) + kmTxt, ex[0] * mainV * (1 + km)); rw.Pt(Al(1), ex[1] * dex); rw.Pt(Al(4), ex[2] * obs); }
                    else rw.Pt(Al(mk5) + kmTxt, mainV * (1 + km));
                    rw.From("eq.atk"); rw.From("dmg");
                    rw.Pt("Võ công theo tiềm năng", kDmg);
                    rw.From(mg ? "lin.matk" : "lin.patk");
                    rw.FromMul("atkP"); rw.FromMul(mg ? "matkP" : "patkP");
                    rw.Mul("Đan Tiểu Thế Giới", PillK(mg ? "matk" : "patk") - 1);
                    rw.Mul("Thần thông Tiểu Thế Giới", Tt("dmg"));
                }
                Atk("patk", false); Atk("matk", true);

                // Ngoại phòng, nội phòng: điểm giáp từng món, phần hệ phái và dòng phần trăm phòng thủ trang bị quy ra điểm giáp, Dẻo Dai, đồ cũ,
                // tiềm năng riêng, dòng điểm phòng, võ công theo tiềm năng; rồi phần trăm phòng thủ chung, đan
                void Def(string id, bool mg)
                {
                    var rw = tr.Row(id); double eqv = mg ? eMdef : ePdef, ad = adj?[mg ? 1 : 0] ?? 0;
                    rw.From(mg ? "eq.mdef" : "eq.pdef");
                    if (ad != 0) rw.Pt("Hệ phái " + (ad > 0 ? "giảm " : "tăng ") + Pc(Math.Abs(ad)) + " điểm giáp", -ad * eqv);
                    foreach (var (sv, pv) in tr.Of(mg ? "mdefEq" : "pdefEq")) rw.Pt(sv + " (" + (pv >= 0 ? "+" : "−") + Pc(Math.Abs(pv)) + " điểm giáp)", pv * eqv);
                    rw.Pt(Al(3), vitDef);
                    rw.From("eq.def"); rw.From(mg ? "lin.mdef" : "lin.pdef"); rw.From(mg ? "mdef" : "pdef");
                    rw.Pt("Võ công theo tiềm năng", K(mg ? Skills.K_MDEF : Skills.K_PDEF));
                    rw.FromMul("defP");
                    rw.Mul("Đan Tiểu Thế Giới", PillK(mg ? "mdef" : "pdef") - 1);
                }
                Def("pdef", false); Def("mdef", true);

                {
                    var rw = tr.Row("hp"); double l0 = Jx2Combat.LifeOf(br, c.Lvl, 0);
                    rw.Pt("Cấp " + Nb(c.Lvl), l0); rw.Pt(Al(3), Jx2Combat.LifeOf(br, c.Lvl, vit) - l0);
                    rw.Pt("Kinh mạch (thêm phần của " + An(3) + ")", vitLife);
                    rw.From("lin.hp"); rw.From("eq.hp"); rw.From("hp");
                    rw.FromMul("hpP"); rw.Mul("Đan Tiểu Thế Giới", PillK("hp") - 1);
                }
                {
                    var rw = tr.Row("mp"); double m0 = Jx2Combat.ManaOf(br, c.Lvl, 0);
                    rw.Pt("Cấp " + Nb(c.Lvl), m0); rw.Pt(Al(2), Jx2Combat.ManaOf(br, c.Lvl, ene) - m0);
                    rw.From("lin.mp"); rw.From("mp");
                    rw.FromMul("mpP"); rw.Mul("Đan Tiểu Thế Giới", PillK("mp") - 1);
                }
                {
                    var rw = tr.Row("crit");
                    rw.Pct("Gốc", Jx2Combat.CRIT_BASE); rw.Pct(Al(4), Jx2Combat.CRIT_OBS * obs); rw.FromPct("crit");
                    rw.Cap(Jx2Combat.CRIT_BASE + Jx2Combat.CRIT_OBS * obs + p.Crit, Jx2Combat.CRIT_CAP);
                    rw.Pct("Thần thông Tiểu Thế Giới", Tt("crit"));
                }
                { var rw = tr.Row("critD"); rw.Pct("Gốc", Jx2Combat.CRIT_DMG); rw.FromPct("critD"); }
                {
                    var rw = tr.Row("dodge");
                    rw.Pt("Cấp " + Nb(c.Lvl), Jx2Combat.DODGE_LV * (c.Lvl + Jx2Combat.LV_ADD));
                    rw.Pt("Trùng sinh " + Nb(c.Rebirth) + " lần", Jx2Combat.DODGE_TL * Jx2Combat.TlTimes(c.Rebirth));
                    rw.Pt("Tổng năm tiềm năng " + Nb(sum5), Jx2Combat.DODGE_PT * sum5);
                    rw.From("lin.dodgeR"); rw.From("dodgeR");
                    rw.FromMul("dodgeP"); rw.Mul("Thần thông Tiểu Thế Giới", Tt("dodge"));
                    rw.Sub("Điểm né tránh, quy ra tỉ lệ né quái cùng cấp", stats.DodgeR);
                }
                {
                    var rw = tr.Row("acc");
                    rw.Pt("Cấp " + Nb(c.Lvl), Jx2Combat.ACC_LV * (c.Lvl + Jx2Combat.LV_ADD));
                    rw.Pt("Trùng sinh " + Nb(c.Rebirth) + " lần", Jx2Combat.ACC_TL * Jx2Combat.TlTimes(c.Rebirth));
                    rw.Pt("Tổng năm tiềm năng " + Nb(sum5), Jx2Combat.ACC_PT * sum5);
                    rw.From("lin.accR"); rw.From("accR"); rw.Pt("Võ công theo tiềm năng", K(Skills.K_ACC));
                    rw.FromMul("accP"); rw.Mul("Thần thông Tiểu Thế Giới", Tt("acc"));
                }
                {
                    var rw = tr.Row("haste");
                    rw.Pct(Al(1), Jx2Combat.HASTE_DEX * dex); rw.Pct(Al(4), Jx2Combat.HASTE_OBS * obs); rw.FromPct("haste"); rw.Pct("Võ công theo tiềm năng", hasteK);
                    rw.Cap(Jx2Combat.HASTE_DEX * dex + Jx2Combat.HASTE_OBS * obs + p.Haste + hasteK, CAPS.Haste);
                }
                { var rw = tr.Row("burst"); rw.FromPct("burst"); rw.Pct("Võ công theo tiềm năng", burstK); rw.Cap(p.Burst + burstK, CAPS.Haste); }
                {
                    var rw = tr.Row("speed"); rw.FromPct("speed"); rw.Cap(p.Speed, CAPS.Speed);
                    rw.Pct("Thú cưỡi", rideSpd); rw.Pct("Thần thông Tiểu Thế Giới", Tt("speed"));
                }

                // Chỉ số theo đường cong: điểm của tiềm năng cộng điểm quy đổi từ phần trăm của đồ, võ công (Attrs.RatingOf), rồi Attrs.Curve; phần
                // trăm của mỗi nguồn chia theo số điểm nó góp, phần vượt trần ghi chú riêng. used: phần trần đã dùng trước đường cong (kháng gốc)
                void Curve(StatTrace.B rw, int ck, double rcap, double top, double used, params string[] keys)
                {
                    double ccap = CAP[ck] ?? 0, tot = 0; var src = new List<(string, double)>();
                    foreach (var (sv, pv) in tr.Of("cur." + CURVE_KEYS[ck])) src.Add((sv + " " + Nb(pv) + " điểm", pv));
                    foreach (var key in keys) foreach (var (sv, pv) in tr.Of(key)) src.Add((sv, Attrs.RatingOf(pv, rcap)));
                    foreach (var (_, pv) in src) tot += pv;
                    double val = Attrs.Curve(tot, ccap);
                    foreach (var (sv, pv) in src) rw.Pct(sv, tot > 0 ? val * pv / tot : 0);
                    rw.Cap(used + val, top);
                    if (src.Count > 0) rw.Note("Điểm các nguồn cộng dồn rồi quy ra phần trăm theo đường cong, càng nhiều điểm thì mỗi điểm thêm càng ít");
                }
                Curve(tr.Row("cdr"), C_CDR, 0, CAPS.Cdr, 0);
                Curve(tr.Row("ccRes"), C_CCRES, CAP[C_CCRES] ?? 0.7, CAPS.CcRes, 0, "ccRes");
                {
                    var rw = tr.Row("res"); double b0 = Attrs.BaseRes(c.Lvl);
                    rw.Pct("Gốc theo cấp", b0); Curve(rw, C_ELERES, CAP[C_ELERES] ?? 0.3, CAPS.EleRes, b0, "res", "res_kim");
                }
                { var rw = tr.Row("potDur"); rw.FromPct("potDur"); rw.Cap(p.PotDur, Economy.POT_DUR_MAX); }
                Curve(tr.Row("mpHealIn"), C_MPHEALIN, 0, CAPS.MpHealIn, 0);
                Curve(tr.Row("dotRed"), C_DOTRED, CAP[C_DOTRED] ?? 0.5, CAPS.DotRed, 0, "dotRed");
                Curve(tr.Row("ccDur"), C_CCDUR, 0, CAPS.CcDur, 0);
                Curve(tr.Row("effHit"), C_EFFHIT, 0, CAPS.EffHit, 0);
                Curve(tr.Row("effDur"), C_EFFDUR, 0, CAPS.EffDur, 0);
                Curve(tr.Row("resPen"), C_RESPEN, 0, CAPS.ResPen, 0);
                { var rw = tr.Row("critDRes"); rw.FromPct("critDRes"); Curve(rw, C_CRITDRES, 0, CAPS.CritDRes, 0); }
                {
                    // Hai số: lên tầng 2, lên tầng 3 (đường cong riêng mỗi tầng, dòng tâm pháp cộng vào cả hai)
                    var rw = tr.Row("tier"); double c2 = 0, c3 = 0;
                    foreach (var (_, pv) in tr.Of("cur." + CURVE_KEYS[C_TIER2])) c2 += pv;
                    foreach (var (_, pv) in tr.Of("cur." + CURVE_KEYS[C_TIER3])) c3 += pv;
                    double v2 = Attrs.Curve(c2, CAP[C_TIER2] ?? 0), v3 = Attrs.Curve(c3, CAP[C_TIER3] ?? 0);
                    foreach (var (sv, pv) in tr.Of("cur." + CURVE_KEYS[C_TIER2])) rw.Pct2(sv + " " + Nb(pv) + " điểm", c2 > 0 ? v2 * pv / c2 : 0, c3 > 0 ? v3 * tr.At("cur." + CURVE_KEYS[C_TIER3], sv) / c3 : 0);
                    foreach (var (sv, pv) in tr.Of("tierP")) rw.Pct2(sv, pv, pv);
                    rw.Cap(v2 + p.TierP, CAPS.Tier2); rw.Cap(v3 + p.TierP, CAPS.Tier3);
                }
                { var rw = tr.Row("drop"); Curve(rw, C_DROP, 0, double.PositiveInfinity, 0); rw.Pct("Thần thông Tiểu Thế Giới", Tt("luck")); }
                { var rw = tr.Row("leech"); rw.FromPct("leech"); rw.Pct("Thần thông Tiểu Thế Giới", Tt("leech")); }
                {
                    var rw = tr.Row("mpRegen");
                    rw.Pt("Gốc theo cấp", 2.2 + c.Lvl * 0.09); rw.From("lin.mpRegen"); rw.From("mpRegen");
                    foreach (var (sv, pv) in tr.Of("mpRegP")) rw.Pt(sv + " (" + Pc(pv) + " nội lực mỗi 10 giây)", mpMax * pv / 10);
                    rw.Mul("Đan Tiểu Thế Giới", PillK("mpReg") - 1); rw.Pt("Thần thông Tiểu Thế Giới", mpMax * Tt("mpReg"));
                }
            }
        }

        /// <summary>Thành phần từng chỉ số của nhân vật cho tab Chỉ số (CalcStats kèm sổ nguồn); chỉ gọi từ giao diện, không gọi trong vòng nóng</summary>
        public static StatTrace Breakdown(Char c) { var tr = new StatTrace(); CalcStats(c, null, tr); return tr; }

        /// <summary>Điểm tiềm năng thật: năm tiềm năng JX2 lấy tổng thuộc tính (khởi đầu, hệ phái, tự phân, đồ), tiềm năng riêng lấy điểm có, kẹp trần tổng cap</summary>
        static double[] PtsOf(double[] a, double str, double dex, double ene, double vit, double obs, double cap)
        {
            var r = Array.ConvertAll(a, x => double.IsNaN(x) ? 0 : Math.Min(cap, x)); var v = new[] { str, dex, ene, vit, obs };
            for (int k = 0; k < 5; k++) r[JX2_IDX[k]] = v[k];
            return r;
        }

        /// <summary>Lực chiến: một con số để so đồ, gần đúng với (sát thương kỳ vọng) và (lượng máu hiệu dụng). dmg: 'ngoai' | 'noi'</summary>
        public static double Power(Stats s, double lvl, string dmg)
        {
            double atk = dmg == "noi" ? s.Matk : s.Patk, def = (s.Pdef + s.Mdef) / 2;
            // Bỏ qua phòng ngự là xác suất bỏ qua hết phòng (29/12/2026): kỳ vọng tăng sát thương x·f/(1 − f) với f là phần sát thương phòng
            // ngự lấy đi; giữ hệ số 0,5 như cũ, ứng với phòng lấy đi khoảng một phần ba [Đ]
            double dps = atk * (1 + s.Crit * (s.CritD - 1)) * (1 + s.Haste * 0.85) * (1 + s.DotP * 0.35) * (1 + s.Pen * 0.5);
            dps *= VanSuc.EleMul(s.EleAtk, null); // điểm công ngũ hành của Văn Sức, đối thủ không có điểm thủ
            // Trúng hay trượt như Game.Hit (chủ dự án chốt 29/12/2026 bỏ luật người chơi đánh luôn trúng): nhân tỉ lệ trúng quái cùng cấp
            // (Jx2Combat.MobAt), sàn Jx2Combat.HIT_MIN (66% từ 30/12/2026), cộng phần bỏ qua né tránh; không tính chiêu không gieo (UseAR)
            double mobDg = Jx2Combat.MobAt(lvl).Dodge, hit = s.AccR + mobDg > 0 ? Math.Max(Jx2Combat.HIT_MIN, Math.Min(1, s.AccR / (s.AccR + mobDg))) : 1;
            dps *= hit + (1 - hit) * Math.Min(1, s.IgnDodge);
            double dodge = Attrs.DodgeChance(s.DodgeR, Attrs.MobAcc(lvl, false));
            double ehp = s.HpMax * (1 + def / (50 + 10 * lvl)) / (1 - dodge) * (1 + s.Leech * 5) / (1 - s.HalfDmg * 0.5) * (1 + s.Thorns * 0.5);
            ehp *= EleDefGain(s.EleDef);
            return Js.Round(dps * 5 + ehp * 0.55 + s.MpRegen * 4 + (s.Speed - 4.3) * 25 + s.XpP * 200 + s.GoldP * 60);
        }
        /// <summary>Lực chiến của điểm thủ ngũ hành (Văn Sức): đòn mang MobScale.ELE_REF điểm công một hệ bị giảm phần cộng bao nhiêu, trung bình năm hệ</summary>
        static double EleDefGain(double[] def)
        {
            if (def == null) return 1;
            double r = MobScale.ELE_REF, full = 1 + VanSuc.ELE_K * r / (r + VanSuc.ELE_C), g = 0;
            for (int e = 0; e < Attrs.ELEMS.Length; e++)
            {
                double z = Math.Max(0, r - (e < def.Length ? def[e] : 0));
                g += full / (1 + VanSuc.ELE_K * z / (z + VanSuc.ELE_C));
            }
            return g / Attrs.ELEMS.Length;
        }
        public static double CharPower(Char c) => Power(CalcStats(c), c.Lvl, Skills.DmgOf(c.Sect, c.Branch));
        public static double PowerWith(Char c, Item it)
        {
            // { ...c.equip, [it.slot]: it }
            var eq = new JsMap<Item>();
            foreach (var kv in c.Equip) eq[kv.Key] = kv.Value;
            eq[Items.EquipSlot(c.Equip, it)] = it;
            return Power(CalcStats(c, eq), c.Lvl, Skills.DmgOf(c.Sect, c.Branch));
        }
    }

    /// <summary>
    /// Một dòng thành phần của một chỉ số (bảng Nhân vật, tab Chỉ số; Chars.Breakdown): nguồn và phần nó góp. Unit: PT điểm cộng (V2 là đầu
    /// trên khi là khoảng), PCT phần trăm cộng thẳng (V2 là số thứ hai khi chỉ số có hai số), MUL phần trăm nhân vào tổng, NOTE ghi chú ở
    /// Label, SUB tổng phụ
    /// </summary>
    public sealed class StatLine
    {
        public const byte PT = 0, PCT = 1, MUL = 2, NOTE = 3, SUB = 4;
        public string Label;
        public double V, V2 = double.NaN;
        public byte Unit;
    }

    /// <summary>
    /// Sổ nguồn chỉ số: Chars.Breakdown chạy CalcStats với sổ này, mỗi nguồn (món đồ, kinh mạch, võ công…) ghi phần nó cộng vào từng khóa,
    /// cuối lượt tính dựng dòng thành phần của từng chỉ số theo đúng công thức. Rows: id chỉ số → các dòng; Stats: chỉ số gốc cùng lượt tính
    /// (chưa có tăng sức đang chạy)
    /// </summary>
    public sealed class StatTrace
    {
        /// <summary>Nguồn đang cộng (ô và tên món, "Kinh mạch", tên võ công…)</summary>
        internal string Src;
        readonly Dictionary<string, List<(string Src, double V)>> parts = new Dictionary<string, List<(string Src, double V)>>();
        public readonly Dictionary<string, List<StatLine>> Rows = new Dictionary<string, List<StatLine>>();
        public Stats Stats;
        static readonly List<(string Src, double V)> NONE = new List<(string Src, double V)>();

        internal void Rec(string k, double v) => Rec(k, Src ?? "Khác", v);
        /// <summary>Ghi v vào khóa k cho nguồn src; cùng nguồn thì cộng dồn, giữ thứ tự nguồn xuất hiện</summary>
        internal void Rec(string k, string src, double v)
        {
            if (v == 0 || double.IsNaN(v)) return;
            if (!parts.TryGetValue(k, out var l)) parts[k] = l = new List<(string Src, double V)>();
            for (int i = 0; i < l.Count; i++) if (l[i].Src == src) { l[i] = (src, l[i].V + v); return; }
            l.Add((src, v));
        }
        internal List<(string Src, double V)> Of(string k) => parts.TryGetValue(k, out var l) ? l : NONE;
        internal double At(string k, string src) { foreach (var (s, v) in Of(k)) if (s == src) return v; return 0; }
        internal B Row(string id) => new B(this, id);

        /// <summary>Bộ dựng dòng của một chỉ số</summary>
        internal sealed class B
        {
            readonly StatTrace tr; readonly List<StatLine> l;
            internal B(StatTrace tr, string id) { this.tr = tr; l = tr.Rows[id] = new List<StatLine>(); }
            void Put(string label, double v, double v2, byte u) => l.Add(new StatLine { Label = label, V = v, V2 = v2, Unit = u });
            static bool Z(double v) => double.IsNaN(v) || Math.Abs(v) < 1e-12;
            internal void Pt(string label, double v) { if (!Z(v)) Put(label, v, double.NaN, StatLine.PT); }
            internal void Range(string label, double a, double b) { if (!Z(a) || !Z(b)) Put(label, a, b, StatLine.PT); }
            internal void Pct(string label, double v) { if (!Z(v)) Put(label, v, double.NaN, StatLine.PCT); }
            internal void Pct2(string label, double a, double b) { if (!Z(a) || !Z(b)) Put(label, a, b, StatLine.PCT); }
            internal void Mul(string label, double v) { if (!Z(v)) Put(label, v, double.NaN, StatLine.MUL); }
            internal void Note(string text) => Put(text, 0, double.NaN, StatLine.NOTE);
            internal void Sub(string label, double v) => Put(label, v, double.NaN, StatLine.SUB);
            internal void From(string key) { foreach (var (s, v) in tr.Of(key)) Pt(s, v); }
            internal void FromPct(string key) { foreach (var (s, v) in tr.Of(key)) Pct(s, v); }
            internal void FromMul(string key) { foreach (var (s, v) in tr.Of(key)) Mul(s, v); }
            /// <summary>Ghi chú khi phần cộng vượt trần</summary>
            internal void Cap(double raw, double cap) { if (raw > cap + 1e-9) Note("Chạm trần " + P(cap) + ", phần vượt " + P(raw - cap) + " không tính"); }
            /// <summary>Phần trăm một chữ số lẻ, dấu phẩy, bỏ ",0"</summary>
            internal static string P(double v) { var s = Js.Fixed(v * 100, 1).Replace('.', ','); if (s.EndsWith(",0")) s = s.Substring(0, s.Length - 2); return s + "%"; }
        }
    }
}
