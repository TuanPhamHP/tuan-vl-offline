// Boss sư môn (门派boss) theo script server JX2 script/task/faction_boss/ và settings/npcs.txt dòng 1269-1276 (docs/thiet-ke/boss-su-mon.md;
// chủ dự án chốt 25/12/2026). Bảy cao thủ tiền bối của bảy phái cùng ra ở đất môn phái mỗi ngày hai lần, 10 giờ và 22 giờ theo giờ thật
// GMT+7 (server: relay gọi call_faction_bt_boss lúc 21 giờ thứ Sáu tới Chủ nhật), sống 30 phút. Chỉ số giữ đúng npcs.txt; kỹ năng 636, 630
// của server thay bằng bộ chiêu của đúng phái boss, nhánh theo binh khí của model, đánh bằng bộ não PK của người chơi ảo (chủ dự án: "Boss sư
// môn phải xuất bộ chiêu của môn phái đó, làm boss PK thông minh"). Boss gục rơi Túi tùy thân của boss (2,1,958-964) và 10 Túi cao thủ quanh
// xác sống 5 phút; Túi cao thủ mở được khi đã báo danh hôm nay ở Đặc sứ Võ Lâm (Dương Châu), mỗi người một túi mỗi ngày. Luật chạy ở
// Sim/Game.BossSuMon.cs.
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    /// <summary>
    /// Một boss sư môn: id, tên, phái và nhánh võ công (Skills), map và chỗ ra (ô sim, đổi từ tọa độ server bằng jx2world.cell_sim), sinh lực,
    /// tốc chạy server, nội công tối đa, phòng ngoại %, phòng nội điểm và %, Túi tùy thân, tên rương quanh xác, mật tịch trung cấp của phái
    /// (tGaojiMiji), trọng số lưu phái của sách tàn quyển, quần, ngọc bội (RouteW) và của mũ (HeadW), mẫu quái
    /// </summary>
    public sealed class BsmBoss
    {
        public string Id, Name, Title, Sect, Branch, Map, MapName;
        public double X, Y, Hp, Spd, MatkMax, PdefP, Mdef, MdefP;
        public string Bag, ChestName; public double[] Books;
        public double[] RouteW, HeadW;
        public MobDef Mob;
    }

    /// <summary>Một dòng thưởng của Túi cao thủ, Túi tùy thân: loại (BossSuMon.R_…), phần nghìn (khoảng random(1,1000) hay random(1,100) × 10), kinh nghiệm JX2 kèm theo</summary>
    public sealed class BsmRoll { public string Kind; public double W, Xp; }

    public static class BossSuMon
    {
        /* ---------- Lịch ---------- */
        /// <summary>Giờ ra mỗi ngày (phút tính từ 0 giờ GMT+7): 10 giờ và 22 giờ (chủ dự án chốt 25/12/2026; server 21 giờ thứ Sáu tới Chủ nhật)</summary>
        public static readonly int[] SLOT_MIN = { 10 * 60, 22 * 60 };
        /// <summary>Boss sống 30 phút (call_faction_bt_boss: SetNpcLifeTime(nNpcIndex, 1800)), hết giờ thì biến mất</summary>
        public const double LIFE = 1800;

        const double DAY_MS = 86400e3, TZ_MS = Economy.TZ_OFFSET_H * 3600e3;
        /// <summary>Mốc bắt đầu (ms UTC) của đợt i trong ngày day (Economy.DayOf)</summary>
        public static double SlotStart(double day, int i) => day * DAY_MS - TZ_MS + SLOT_MIN[i] * 60e3;
        /// <summary>Đợt đang chạy ở mốc epochMs: chỉ số đợt (0, 1) và mốc bắt đầu; -1 khi ngoài khung</summary>
        public static int SlotAt(double epochMs, out double start)
        {
            double day = Economy.DayOf(epochMs);
            for (int i = 0; i < SLOT_MIN.Length; i++)
            {
                double s = SlotStart(day, i);
                if (epochMs >= s && epochMs < s + LIFE * 1000) { start = s; return i; }
            }
            start = double.NaN; return -1;
        }
        /// <summary>Phút trong ngày theo GMT+7 ở mốc epochMs</summary>
        public static double DayMin(double epochMs) => ((epochMs + TZ_MS) % DAY_MS + DAY_MS) % DAY_MS / 60e3;
        /// <summary>Khóa duy nhất của một đợt (ngày × 2 + đợt), lưu ở c.Mats để biết boss của đợt đã xong</summary>
        public static double SlotKey(double day, int slot) => day * SLOT_MIN.Length + slot;
        /// <summary>Mốc bắt đầu của đợt kế tiếp chưa hết giờ tính từ epochMs (để báo giờ trên bảng)</summary>
        public static double NextStart(double epochMs)
        {
            double day = Economy.DayOf(epochMs);
            for (int k = 0; k < 2; k++)
                for (int i = 0; i < SLOT_MIN.Length; i++) { double s = SlotStart(day + k, i); if (s + LIFE * 1000 > epochMs) return s; }
            return SlotStart(day + 2, 0);
        }

        /* ---------- Chỉ số (npcs.txt dòng 1269-1275) ---------- */
        /// <summary>Cấp 1 như npcs.txt (CreateNpc không truyền cấp); chiêu của bộ chiêu phái lấy ở cấp KIT_LVL [Đ]</summary>
        public const double LVL = 1, KIT_LVL = 90;
        /// <summary>Chính xác 2923, né 80, ngoại công 1500-2000, nội công 1500 tới MatkMax của boss (cột Tăng tấn công vật lý, Tăng nội công)</summary>
        public const double ACC = 2923, DODGE = 80, PATK_MIN = 1500, PATK_MAX = 2000, MATK_MIN = 1500;
        /// <summary>Kinh nghiệm của mẫu (Trị kinh nghiệm 1) cho đội hạ boss, theo số JX2 (quy đổi bằng WorldBoss.Xp)</summary>
        public const double KILL_XP = 1000000;
        /// <summary>Boss thấy người chơi trong chừng này ô thì đánh (cột Phạm vi 300 đơn vị thế giới, một ô sim 96 đơn vị); đuổi xa quá chừng này ô thì thôi</summary>
        public const double AGGRO = 3.2, DROP = 25;
        /// <summary>Tay nghề PK của boss (0..1, như Game.PcKnack của người chơi ảo): phản xạ nhanh nhất, né nhiều nhất, đón đầu trúng nhất</summary>
        public const double KNACK = 1;

        /* ---------- Báo danh (wulinmeng_teshi.lua get_boss_task_now) ---------- */
        /// <summary>Đặc sứ Võ Lâm ở Dương Châu (autoexec.lua: mẫu Võ Lâm Minh Chủ1, 150 (1705, 3173))</summary>
        public const string NPC = "jx150_dsvl";
        /// <summary>Báo danh từ cấp 75; trước 20 giờ (server chỉ thứ Sáu tới Chủ nhật; game báo danh mọi ngày cho khớp lịch boss mỗi ngày [Đ])</summary>
        public const double SIGN_LVL = 75, SIGN_END_MIN = 20 * 60;
        /// <summary>
        /// Kỹ năng cấp 55 của lưu phái phải đủ cấp 7 (get_full_skill_level): lưu phái JX2 → id kỹ năng. Nhánh mới (route 23 trở lên) và người
        /// chưa vào lưu phái không báo danh được
        /// </summary>
        public static readonly Dictionary<int, string> SKILL55 = new Dictionary<int, string>
        {
            [2] = "jx31", [3] = "jx56", [4] = "jx43", [6] = "jx73", [8] = "jx88", [9] = "jx101", [11] = "jx112", [12] = "jx123",
            [14] = "jx145", [15] = "jx158", [17] = "jx731", [18] = "jx744", [20] = "jx377", [21] = "jx363",
        };
        public const double SKILL55_LV = 7;
        /// <summary>Khóa c.Mats: ngày đã báo danh (task 88), ngày đã mở Túi cao thủ (task 89 về 0)</summary>
        public const string K_SIGN = "bsm_baodanh", K_CHEST = "bsm_tui";
        /// <summary>Khóa c.Mats của boss id: khóa đợt gần nhất boss đó đã gục hay hết giờ (mở lại game giữa đợt thì không ra lại)</summary>
        public static string KDone(string id) => "bsm_xong_" + id;

        /// <summary>Số lưu phái JX2 (route) của nhánh game: votong 4, daogia 14, "jx&lt;n&gt;" là n; 0 khi chưa vào lưu phái</summary>
        public static int Route(string branch)
        {
            if (branch == "votong") return 4; if (branch == "daogia") return 14;
            return branch != null && branch.StartsWith("jx") && int.TryParse(branch.Substring(2), out int n) ? n : 0;
        }
        /// <summary>Mười bốn lưu phái cổ điển theo thứ tự khoảng ngẫu nhiên của get_suit_*, get_faction_misbook</summary>
        public static readonly int[] ROUTES = { 2, 3, 4, 6, 8, 9, 11, 12, 14, 15, 17, 18, 20, 21 };

        /* ---------- Rương quanh xác, túi (faction_boss/<boss>.lua, boss_baoxiang_*.lua, *_baoguo.lua) ---------- */
        /// <summary>10 Túi cao thủ lệch random(-15, 15) ô thế giới mỗi trục (một ô thế giới chừng một phần ba ô sim), sống 300 giây</summary>
        public const int CHEST_N = 10;
        public const double CHEST_SPREAD = 15.0 / 3, CHEST_LIFE = 300, OPEN_R = 2.5;
        /// <summary>Túi cao thủ là quái làm vật (đứng yên, không đánh) dùng model 高手的包裹 (Jx2Npcs.BSM_TUI); tên hiện theo boss</summary>
        public static MobDef ChestMob(BsmBoss b) => new MobDef { Id = "bsm_tui_" + b.Id, Name = b.ChestName, Look = new Look { Body = "beast", Model = Jx2Npcs.BSM_TUI, Scale = 0.8 }, Hp = 1, Atk = 0, Spd = 0, Range = 1, AtkCd = 99, Xp = 0, Aggro = 0, Elem = "vo" };

        /// <summary>Loại dòng thưởng</summary>
        public const string R_BOOK = "sach", R_XP = "kn", R_WEAPON = "vukhi", R_TAN0 = "tan0", R_TAN1 = "tan1", R_TAN2 = "tan2", R_PANTS = "quan", R_HEAD = "mu", R_DECO = "ngocboi", R_SOTAY = "sotay";
        /// <summary>
        /// Túi cao thủ: 20 phần nghìn mật tịch trung cấp của phái boss; còn lại gieo random(1,1000): 478 một triệu kinh nghiệm, 478 vũ khí cấp
        /// 76 theo lưu phái người mở cộng 500 nghìn kinh nghiệm, 10/5/2 tàn quyển trấn phái thượng, trung, hạ, 16 quần sư môn bộ 2 cộng 500 nghìn
        /// kinh nghiệm, 3 mũ bộ 3, 5 ngọc bội bộ 3, 3 Sổ tay chế tạo vũ khí
        /// </summary>
        public const double CHEST_BOOK = 20;
        public static readonly BsmRoll[] CHEST =
        {
            new BsmRoll { Kind = R_XP, W = 478, Xp = 1000000 }, new BsmRoll { Kind = R_WEAPON, W = 478, Xp = 500000 },
            new BsmRoll { Kind = R_TAN0, W = 10 }, new BsmRoll { Kind = R_TAN1, W = 5 }, new BsmRoll { Kind = R_TAN2, W = 2 },
            new BsmRoll { Kind = R_PANTS, W = 16, Xp = 500000 }, new BsmRoll { Kind = R_HEAD, W = 3 }, new BsmRoll { Kind = R_DECO, W = 5 }, new BsmRoll { Kind = R_SOTAY, W = 3 },
        };
        /// <summary>Túi tùy thân: 300 phần nghìn mật tịch; còn lại theo random(1,100) gieo trước: 37 vũ khí cộng 3 triệu kinh nghiệm, 15/9/3 tàn quyển, 24 quần cộng 3 triệu, 3 mũ, 6 ngọc bội, 3 Sổ tay</summary>
        public const double BAG_BOOK = 300;
        public static readonly BsmRoll[] BAG =
        {
            new BsmRoll { Kind = R_WEAPON, W = 37, Xp = 3000000 }, new BsmRoll { Kind = R_TAN0, W = 15 }, new BsmRoll { Kind = R_TAN1, W = 9 }, new BsmRoll { Kind = R_TAN2, W = 3 },
            new BsmRoll { Kind = R_PANTS, W = 24, Xp = 3000000 }, new BsmRoll { Kind = R_HEAD, W = 3 }, new BsmRoll { Kind = R_DECO, W = 6 }, new BsmRoll { Kind = R_SOTAY, W = 3 },
        };
        /// <summary>
        /// Tàn quyển trấn phái của lưu phái route, n = 0 thượng, 1 trung, 2 hạ (get_faction_misbook: AddItem(2,1,gốc + n)); khóa món hàng
        /// "tan_quyen_&lt;916-957&gt;". Ghép đủ ba ở sư phụ lưu phái thành sách trấn phái 0,112 (chưa làm: sách 0,112 chưa có trong game)
        /// </summary>
        public static string TanKey(int route, int n) => TAN_BASE.TryGetValue(route, out int b) ? "tan_quyen_" + (b + n) : null;
        static readonly Dictionary<int, int> TAN_BASE = new Dictionary<int, int>
        {
            [2] = 916, [4] = 919, [3] = 922, [6] = 925, [8] = 928, [9] = 931, [11] = 934, [12] = 937, [14] = 940, [15] = 943, [17] = 946, [18] = 949, [21] = 952, [20] = 955,
        };
        /// <summary>Sổ tay chế tạo vũ khí 2,0,397 (quest.txt 379): nguyên liệu Kích hoạt cao cấp vũ khí cấp 76 (weapon_kaifeng_head.lua)</summary>
        public const string SO_TAY = "so_tay_che_tao_vu_khi";
        /// <summary>Dòng của bảng theo số gieo u trong [0, 1)</summary>
        public static BsmRoll Roll(BsmRoll[] t, double u)
        {
            double sum = 0; foreach (var r in t) sum += r.W;
            double x = u * sum; foreach (var r in t) { if (x < r.W) return r; x -= r.W; }
            return t[t.Length - 1];
        }
        /// <summary>Lưu phái theo trọng số w (thứ tự ROUTES) và số gieo u trong [0, 1)</summary>
        public static int RouteRoll(double[] w, double u)
        {
            double sum = 0; foreach (var v in w) sum += v;
            double x = u * sum; for (int i = 0; i < w.Length; i++) { if (x < w[i]) return ROUTES[i]; x -= w[i]; }
            return ROUTES[ROUTES.Length - 1];
        }
        /// <summary>
        /// Vũ khí cấp 76 theo lưu phái người mở (get_76_weapon); người mở nhận hộp chưa giám định của vũ khí đó (WeaponKf.BoxOf), kích hoạt ra
        /// vũ khí 0,d,p. Thiếu Lâm tục gia gieo một nửa Liệt Diệm, một nửa Cổ Đính. Nhánh mới không có vũ khí. Trả mã món game (chi tiết_đặc thù)
        /// </summary>
        public static string Weapon76(int route, double u)
        {
            switch (route)
            {
                case 2: return u < 0.5 ? "5_40" : "3_64";
                case 3: return "8_97"; case 4: return "0_14"; case 6: return "1_53"; case 8: return "2_36"; case 9: return "10_75";
                case 11: return "0_14"; case 12: return "5_40"; case 14: return "2_36"; case 15: return "9_86"; case 17: return "6_108";
                case 18: return "4_119"; case 20: return "7_12"; case 21: return "11_12";
            }
            return null;
        }
        /// <summary>
        /// Mã món đồ sư môn của lưu phái route: quần bộ 2 (101_&lt;route&gt;1&lt;dáng&gt;), mũ bộ 3 (103_…2…), ngọc bội bộ 3 (102_…2…). Thiếu Lâm chỉ
        /// có đồ nam, Nga My chỉ có đồ nữ (thể hình 2, 4 game không có, lấy dáng 1); phái khác theo giới tính người mở (nam dáng 1, nữ dáng 3)
        /// </summary>
        public static string SuitId(string kind, int route, bool female)
        {
            string pre = kind == R_PANTS ? "101" : kind == R_HEAD ? "103" : "102"; int set = kind == R_PANTS ? 1 : 2;
            int body = route <= 4 || route == 8 || route == 9 ? 1 : female ? 3 : 1;
            return pre + "_" + route + set + body;
        }

        /* ---------- Bảy boss ---------- */
        /// <summary>
        /// Mẫu quái của boss: tốc chạy server s đổi 2,2 + 0,08 × s như gen_npcs.py; khung đòn thường 18 đổi 0,75 giây; kinh nghiệm cho riêng
        /// (KILL_XP) nên Xp 0; Hp, Atk là hệ số của MkMob, bị thay bằng số tuyệt đối lúc dựng (Game.BsmSpawn)
        /// </summary>
        static MobDef Mob(string id, string name, string model, double spd) => new MobDef
        {
            Id = id, Name = name, Look = new Look { Body = "human", Model = model, Scale = 1.3 }, Hp = 1, Atk = 1, Spd = 2.2 + 0.08 * spd, Range = 1.3,
            AtkCd = 0.75, Xp = 0, Aggro = 0, Elem = "vo", Boss = true,
        };
        static double[] W(params double[] w) => w;
        /// <summary>
        /// Bảy boss (gmscript.lua call_faction_bt_boss, npcs.txt 1269-1275, bảng rơi npcdroprate*.ini). Nhánh võ công theo binh khí model
        /// (普通npc资源.txt): Thanh Thư bút (Võ Đang tục gia), Huyền Chân tay không (Thiếu Lâm võ tăng), Dương Diên Đức thương (thương kỵ), Tuệ Minh
        /// trường kiếm (Nga My phật gia), Đường Hỷ ám khí, Hoàng Chính Nhất côn (Cái Bang ô y), Cổ Mặc song đao (Ngũ Độc tà hiệp) [Đ]. Trọng số
        /// mũ của Thanh Thư, Hoàng Chính Nhất giữ ngưỡng cũ của server (Dương Môn thương kỵ 2, cung kỵ 6)
        /// Chỗ ra là ô đi được gần tọa độ server nhất (jx2link.free_spot sau jx2world.cell_sim); ô server của Huyền Chân (204 (1378, 3241))
        /// bị lưới đi lại của game chặn nên lùi về ô đi được gần nhất, cách chừng 9 ô
        /// </summary>
        public static readonly BsmBoss[] BOSSES =
        {
            new BsmBoss { Id = "thanhthu", Name = "Thanh Thư", Title = "Đại hiệp Võ Đang", Sect = "vodang", Branch = "jx15", Map = "jx312", MapName = "Võ Đang", X = 179.5, Y = 288.5,
                Hp = 6000000, Spd = 8, MatkMax = 2001, PdefP = 0, Mdef = 0, MdefP = 0.4, Bag = "tui_thanh_thu", ChestName = "Túi thư tình", Books = new double[] { 174, 175 },
                RouteW = W(4, 4, 4, 4, 4, 4, 4, 4, 26, 26, 4, 4, 4, 4), HeadW = W(4, 4, 4, 4, 4, 4, 4, 4, 26, 26, 2, 6, 4, 4),
                Mob = Mob("bsm_thanhthu", "Thanh Thư", Jx2Npcs.BSM_THANHTHU, 8) },
            new BsmBoss { Id = "huyenchan", Name = "Huyền Chân", Title = "Trưởng lão Thiếu Lâm", Sect = "thieulam", Branch = "votong", Map = "jx204", MapName = "Thiếu Lâm", X = 149.5, Y = 262.5,
                Hp = 6000000, Spd = 8, MatkMax = 2001, PdefP = 0.25, Mdef = 0, MdefP = 0.4, Bag = "tui_huyen_chan", ChestName = "Túi Huyền Chân", Books = new double[] { 166, 168, 167 },
                RouteW = W(19, 19, 19, 3, 4, 4, 4, 4, 4, 4, 2, 6, 4, 4), HeadW = W(19, 19, 19, 3, 4, 4, 4, 4, 4, 4, 2, 6, 4, 4),
                Mob = Mob("bsm_huyenchan", "Huyền Chân", Jx2Npcs.BSM_HUYENCHAN, 8) },
            new BsmBoss { Id = "duongdienduc", Name = "Dương Diên Đức", Title = "Tướng quân Thiên Ba Dương Phủ", Sect = "duonggia", Branch = "jx17", Map = "jx219", MapName = "Thiên Ba Dương phủ", X = 435.5, Y = 320.5,
                Hp = 3000000, Spd = 12, MatkMax = 2001, PdefP = 0, Mdef = 99000, MdefP = 1, Bag = "tui_duong_dien_duc", ChestName = "Túi của Dương Diên Đức", Books = new double[] { 176, 177 },
                RouteW = W(4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 26, 26, 4, 4), HeadW = W(4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 26, 26, 4, 4),
                Mob = Mob("bsm_duongdienduc", "Dương Diên Đức", Jx2Npcs.BSM_DUONGDIENDUC, 12) },
            new BsmBoss { Id = "tueminh", Name = "Tuệ Minh", Title = "Sư thái Nga My", Sect = "ngami", Branch = "jx8", Map = "jx303", MapName = "Nga My", X = 232.5, Y = 252.5,
                Hp = 4000000, Spd = 8, MatkMax = 3001, PdefP = 0, Mdef = 0, MdefP = 0, Bag = "tui_tue_minh", ChestName = "Túi thông minh", Books = new double[] { 170, 171 },
                RouteW = W(4, 4, 4, 4, 26, 26, 4, 4, 4, 4, 2, 6, 4, 4), HeadW = W(4, 4, 4, 4, 26, 26, 4, 4, 4, 4, 2, 6, 4, 4),
                Mob = Mob("bsm_tueminh", "Tuệ Minh", Jx2Npcs.BSM_TUEMINH, 8) },
            new BsmBoss { Id = "duonghy", Name = "Đường Hỷ", Title = "Nghi trượng Đường Môn", Sect = "duongmon", Branch = "jx6", Map = "jx305", MapName = "Đường Môn", X = 177.5, Y = 186.5,
                Hp = 1200000, Spd = 8, MatkMax = 3001, PdefP = 0.2, Mdef = 99000, MdefP = 1, Bag = "tui_duong_hy", ChestName = "Túi hạnh phúc", Books = new double[] { 169 },
                RouteW = W(4, 4, 4, 48, 4, 4, 4, 4, 4, 4, 2, 6, 4, 4), HeadW = W(4, 4, 4, 48, 4, 4, 4, 4, 4, 4, 2, 6, 4, 4),
                Mob = Mob("bsm_duonghy", "Đường Hỷ", Jx2Npcs.BSM_DUONGHY, 8) },
            new BsmBoss { Id = "hoangchinhnhat", Name = "Hoàng Chính Nhất", Title = "Đà chủ Cái Bang", Sect = "caibang", Branch = "jx12", Map = "jx209", MapName = "Cái Bang", X = 110.5, Y = 172.5,
                Hp = 4000000, Spd = 8, MatkMax = 2001, PdefP = 0, Mdef = 99000, MdefP = 1, Bag = "tui_hoang_chinh_nhat", ChestName = "Hoàng bao", Books = new double[] { 172, 173 },
                RouteW = W(4, 4, 4, 4, 4, 4, 26, 26, 4, 4, 4, 4, 4, 4), HeadW = W(4, 4, 4, 4, 4, 4, 26, 26, 4, 4, 2, 6, 4, 4),
                Mob = Mob("bsm_hoangchinhnhat", "Hoàng Chính Nhất", Jx2Npcs.BSM_HOANGCHINHNHAT, 8) },
            new BsmBoss { Id = "comac", Name = "Cổ Mặc", Title = "Tà hiệp Ngũ Độc", Sect = "ngudoc", Branch = "jx20", Map = "jx407", MapName = "Ngũ Độc Giáo", X = 185.5, Y = 117.5,
                Hp = 800000, Spd = 8, MatkMax = 2001, PdefP = 0.2, Mdef = 99000, MdefP = 1, Bag = "tui_co_mac", ChestName = "Túi Cổ Mặc", Books = new double[] { 178, 179 },
                RouteW = W(4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 26, 26), HeadW = W(4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 26, 26),
                Mob = Mob("bsm_comac", "Cổ Mặc", Jx2Npcs.BSM_COMAC, 8) },
        };
        public static BsmBoss Of(string id) => Array.Find(BOSSES, b => b.Id == id);
        /// <summary>Boss của Túi tùy thân (món hàng) id; null khi không phải</summary>
        public static BsmBoss OfBag(string goods) => Array.Find(BOSSES, b => b.Bag == goods);

        /* ---------- Lời (gmscript.lua, wulinmeng_teshi.lua, boss_baoxiang_*.lua, *_baoguo.lua) ---------- */
        public const string SAY_APPEAR = "Cao thủ của các đại phái hiện đang tập trung bên ngoài, vị bằng hữu nào đã báo danh mau nhanh chóng đến đó!";
        public static string SayKilled(string who, BsmBoss b) => "Người chơi " + who + " đánh bại " + b.Name + ", nhận được Túi tùy thân.";
        public const string SAY_GONE = "Các vị cao thủ võ lâm đã rời khỏi các môn phái.";
        public const string SAY_INTRO = "Võ lâm giang hồ đại loạn, các đại môn phái đang chọn trong bổn môn một cao thủ có tố chất phi phàm để truyền thụ tuyệt học và thần binh của bổn môn. Các đại môn phái nhờ ta tiến cử người ưu tú nhất của các môn phái, thiếu hiệp muốn tìm hiểu không?";
        public const string SAY_INFO = "Giang hồ đại loạn kể từ khi Bộ Phi Yên đoạt Sinh Thần Cương. Các đại môn phái đang chiêu mộ anh hào kiệt xuất để truyền thụ tuyệt thế võ công và chế tạo thần khí.";
        public const string SAY_PRIZE = "Mỗi ngày lúc 10:00 và 22:00 các vị cao thủ sẽ xuất hiện bên ngoài các môn phái. Trước tiên hãy đến chỗ ta báo danh để ta xem năng lực của ngươi thế nào. Nếu như đánh bại các vị cao thủ chứng minh được năng lực của mình, thì các ngươi sẽ nhận được túi bảo bối, trong đó có mật tịch võ học và vật phẩm bí truyền của sư môn.";
        public const string SAY_SIGNED = "Ngươi chuẩn bị khiêu chiến với các bậc cao thủ chứng minh thực lực của mình. Mỗi ngày lúc 10:00 và 22:00 các vị cao thủ sẽ xuất hiện bên ngoài các môn phái. Cố lên!";
        public const string WHY_LVL = "Xem ngươi tư chất cũng không tệ, nhưng kinh nghiệm giang hồ còn non quá, đến cấp 75 quay lại tìm ta!";
        public const string WHY_SKILL = "Võ học của bổn môn ngươi hãy luyện cho tinh thông rồi hãy đến tìm ta.";
        public const string WHY_LATE = "Mỗi ngày từ 0:00 tới 20:00 có thể đến đây báo danh. Hiện đã quá thời gian, nếu ngươi vẫn chưa báo danh thì lần sau quay lại nhé!";
        public const string WHY_NO_SIGN = "Bạn vẫn chưa báo danh tham gia cao thủ thử luyện, túi quà này không thể nhận.";
        public const string WHY_NO_ROUTE = "Bạn vẫn chưa bái sư học võ, túi quà này không thể nhận!";
        public const string WHY_TODAY = "Xin lỗi, hôm nay bạn đã nhận quà rồi không thể nhận thêm.";
        public const string WHY_BAG_ROUTE = "Bạn vẫn chưa bái sư học võ, túi quà này không thể mở!";
    }
}
