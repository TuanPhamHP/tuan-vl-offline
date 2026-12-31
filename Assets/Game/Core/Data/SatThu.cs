// Sát thủ theo server JX2 (docs/thiet-ke/mat-that-sat-thu.md; chủ dự án chốt 27/12/2026):
//  - Truy nã sát thủ (通缉, script/task/killer/killer_head.lua, 中原二区/成都/npc/捕头.lua): Bộ đầu ở năm thành giao từ thứ Hai tới thứ Năm, 20 giờ
//    tới 24 giờ (GMT+7), từ cấp 20; một sát thủ mang tên ngẫu nhiên đứng ở một điểm của killer_pos.txt, 30 phút phải hạ, xong về Bộ đầu nhận
//    thưởng; mỗi lần nhận cách nhau 5 phút. Hạ sát thủ đôi khi gặp đồng hành báo thù hay nhặt được Sát Thủ Lệnh.
//  - Sát Thủ Lệnh đem tới Trác Thiên Hành (Tương Dương): 67% ra Tàng Bảo Đồ chỉ một chỗ chôn (cangbaotu_pos.txt), 33% ra Pháo hoa đưa tin gọi
//    Sát thủ đầu mục (中原二区/襄阳/npc/卓天行.lua Task_Confirm, server đã ẩn dòng menu, chủ dự án chốt mở lại [Đ]).
//  - Tàng Bảo Đồ (item/cangbaotu.lua): tới đúng chỗ thì đào; 15% 5 vàng, 60% yêu quái kho báu (rơi trang bị chưa giám định), 10% độc khí,
//    14% đồ thần bí, 1% mũ lễ lao động.
//  - Sát Thủ Đường (杀手堂, script/task/killer_hall/): vào ở Nam nhân thần bí (Trúc Ty động 2) lúc 12:30 tới 13:30 và 21:00 tới 22:00 (lời Đặc
//    sứ Võ Lâm), cấp 79, đã luyện chiêu cao cấp của hệ phái tới cấp 7, 8 vàng mỗi lần vào; Hương chủ, Phó Đường chủ mỗi 5 phút, Lý Đại Chủy mỗi
//    15 phút; hạ thì rơi bảo rương và gọi một bầy Kim bài sát thủ. Đường Minh Đức giao nhiệm vụ mở rương, trả bằng Mặt nạ Sát Thủ Đường.
// Tọa độ, mẫu NPC ở MatThatGen.cs. Luật chạy ở Sim/Game.SatThu.cs (truy nã, Tàng Bảo Đồ) và Sim/Game.SatThuDuong.cs.
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public static class SatThu
    {
        /* ---------- Món hàng ---------- */
        /// <summary>Mặt nạ Sát Thủ Đường 2/1/1087, Sát Thủ Lệnh 2/1/195, Pháo hoa đưa tin 2/1/203, Mảnh mật tịch thất lạc 2/1/1088</summary>
        public const string MAT_NA = "mat_na_sat_thu_duong", LENH = "sat_thu_lenh", PHAO_HOA = "phao_hoa_dua_tin", MANH = "manh_mat_tich_that_lac";
        /// <summary>Tàng Bảo Đồ 2/14/&lt;mã chỗ chôn&gt;: mỗi tấm chỉ một chỗ (cangbaotu_pos.txt), khóa "tang_bao_do_&lt;mã&gt;"</summary>
        public const string TBD = "tang_bao_do_";
        /// <summary>Ô atlas jx2goods (gen_goods.py ST_FIRST_CELL): Mặt nạ, Sát Thủ Lệnh, Tàng Bảo Đồ, Pháo hoa; mảnh mật tịch dùng tranh Mảnh Mật Tịch Siêu Cấp 90</summary>
        public const int CELL = 541;
        public static readonly Dictionary<string, GoodsLook> LOOKS = Looks();
        static Dictionary<string, GoodsLook> Looks()
        {
            var r = new Dictionary<string, GoodsLook>
            {
                [MAT_NA] = new GoodsLook { Name = "Mặt nạ Sát Thủ Đường", Kind = "Thần bí", Desc = "Đeo vào thì người Sát Thủ Đường không nhận ra. Đường Minh Đức nhận mặt nạ cùng các loại bảo rương để đổi quà.", Art = "jx2goods:" + CELL, Quality = 2 },
                [LENH] = new GoodsLook { Name = "Sát Thủ Lệnh", Kind = "Thần bí", Desc = "Lệnh bài sát thủ của Tây Hạ Nhất Phẩm Đường, trong đó ẩn chứa huyền cơ. Đem tới Trác Thiên Hành ở Tương Dương để giải.", Art = "jx2goods:" + (CELL + 1), Quality = 3 },
                [PHAO_HOA] = new GoodsLook { Name = "Pháo hoa đưa tin", Kind = "Thần bí", Desc = "Vật Nhất Phẩm Đường hay dùng: ra ngoài thành đốt lên thì Sát thủ đầu mục tới tiếp ứng, phải hạ hắn trong 60 phút. Mỗi 15 phút dùng một lần.", Art = "jx2goods:" + (CELL + 3), Quality = 3 },
                [MANH] = new GoodsLook { Name = "Mảnh mật tịch thất lạc", Kind = "Thần bí", Desc = "Mảnh giấy ghi lại tuyệt học các đại môn phái Sát Thủ Đường thu thập được, nếu thu thập đầy đủ 10 mảnh có thể chỉnh lý thành một quyển bí kíp.", Art = "jx2goods:289", Quality = 3 },
            };
            foreach (var p in MatThatGen.TREASURE_POS)
                r[TBD + p.Id] = new GoodsLook { Name = $"Tàng Bảo Đồ ({p.MapName} {p.Mx}/{p.My})", Kind = "Thần bí", Desc = $"Bản đồ kho báu: chỗ chôn ở {p.MapName} ({p.Mx}/{p.My}). Tới đúng chỗ rồi dùng để đào.", Art = "jx2goods:" + (CELL + 2), Quality = 2 };
            return r;
        }
        public static bool IsGoods(string id) => id != null && LOOKS.ContainsKey(id);
        /// <summary>Món dùng được ở Túi đồ: Tàng Bảo Đồ (đào), Pháo hoa đưa tin (gọi sát thủ đầu mục), Mảnh mật tịch thất lạc (ghép 10 mảnh)</summary>
        public static bool Usable(string id) => IsTbd(id) || id == PHAO_HOA || id == MANH;
        public static bool IsTbd(string id) => id != null && id.StartsWith(TBD, StringComparison.Ordinal);
        public static StPos TbdPos(string id)
        {
            if (!IsTbd(id) || !int.TryParse(id.Substring(TBD.Length), out int k)) return null;
            foreach (var p in MatThatGen.TREASURE_POS) if (p.Id == k) return p;
            return null;
        }

        /* ---------- Truy nã sát thủ (killer_head.lua, 捕头.lua) ---------- */
        /// <summary>Khóa c.Mats: trạng thái (0 chưa nhận, 1 đang truy, 2 đã hạ chờ trả), mã điểm (killer_pos.txt), khu cấp, chỉ số mẫu trong khu, họ, tên, lúc nhận (ms), cấp lúc nhận, số lần xong</summary>
        public const string K_ST = "stk_tt", K_POS = "stk_diem", K_AREA = "stk_khu", K_MODE = "stk_mau", K_SUR = "stk_ho", K_FIR = "stk_ten", K_AT = "stk_luc", K_LVL = "stk_cap", K_DONE = "stk_xong";
        /// <summary>Cấp nhận việc; giờ phải hạ (giây, sát thủ sống 1800 giây tính từ lúc nhận); cách nhau giữa hai lần nhận (giây)</summary>
        public const double LVL_MIN = 20, LIMIT = 1800, COOLDOWN = 300;
        /// <summary>Khu cấp của việc (selectLevelArea): dưới 10 là 10, trên 70 là 70, còn lại làm tròn xuống hàng chục</summary>
        public static int Area(double lvl) => lvl < 10 ? 10 : lvl > 70 ? 70 : (int)Math.Floor(lvl / 10) * 10;
        /// <summary>Phút trong ngày và thứ (0 Chủ nhật) theo GMT+7 ở mốc epochMs</summary>
        public static double DayMin(double epochMs) => ((epochMs + Economy.TZ_OFFSET_H * 3600e3) % 86400e3 + 86400e3) % 86400e3 / 60e3;
        public static int WeekDay(double epochMs) => (int)(((long)Economy.DayOf(epochMs) + 4) % 7);
        /// <summary>Bộ đầu công bố danh sách truy nã từ thứ Hai tới thứ Năm, 20:01 tới 23:59 (CheckTime)</summary>
        public static bool KillerOpen(double epochMs) { int w = WeekDay(epochMs); double m = DayMin(epochMs); return w >= 1 && w <= 4 && m >= 20 * 60 + 1 && m <= 23 * 60 + 59; }
        /// <summary>Kinh nghiệm JX2 khi hạ sát thủ (cấp² × 12) và khi trả ở Bộ đầu (cấp lúc nhận² × 1,5); tiền trả (√cấp × 400 đồng JX2); danh vọng 3 tới 5</summary>
        public static double KillXp(double lvl) => lvl * lvl * 12;
        public static double PayXp(double lvl) => lvl * lvl * 1.5;
        public static double PayMoney(double lvl) => Math.Sqrt(lvl) * 400;
        public const double FAME_MIN = 3, FAME_MAX = 5;
        /// <summary>Hạ sát thủ: 30% có chuyện, trong đó 80% gọi 3 tới 5 đồng hành báo thù (sống 600 giây), 20% rơi Sát Thủ Lệnh; đồng hành gục 4% rơi Sát Thủ Lệnh</summary>
        public const double EVENT_P = 0.3, PAR_P = 0.8, PAR_LIFE = 600, PAR_LENH_P = 0.04;
        /// <summary>Hạ sát thủ 10%, hạ sát thủ đầu mục 50% được một lượt Linh thạch (Khảm) vào Tụ Linh Đỉnh (lspf_AddLingShiInBottle), cấp theo cấp người chơi (LsRange)</summary>
        public const double STONE_P = 0.1, TOP_STONE_P = 0.5;
        /// <summary>Khoảng cấp Linh thạch (Khảm) theo cấp người chơi (killer_fight.lua): tới 30 cấp 1, tới 40 cấp 1–2, tới 50 cấp 1–3, tới 60 cấp 1–4, tới 80 cấp 1–5, tới 100 cấp 2–5, trên 100 không có</summary>
        public static (int Lo, int Hi) LsRange(double lvl) => lvl <= 30 ? (1, 1) : lvl <= 40 ? (1, 2) : lvl <= 50 ? (1, 3) : lvl <= 60 ? (1, 4) : lvl <= 80 ? (1, 5) : lvl <= 100 ? (2, 5) : (0, 0);
        public const int PAR_MIN = 3, PAR_MAX = 5;
        /// <summary>Tên hiện: "Sát thủ " + họ + tên; đồng hành thêm " đồng hành"</summary>
        public static string KillerName(int sur, int fir) => "Sát thủ " + (sur >= 0 && sur < MatThatGen.SURNAME.Length ? MatThatGen.SURNAME[sur] : "") + (fir >= 0 && fir < MatThatGen.FIRSTNAME.Length ? MatThatGen.FIRSTNAME[fir] : "");
        public static StPos KillerPos(int id) { foreach (var p in MatThatGen.KILLER_POS) if (p.Id == id) return p; return null; }
        /// <summary>Lời Bộ đầu (捕头.lua)</summary>
        public const string SAY_OFFER = "Gần đây tội phạm các nơi ngày một nhiều, người nha môn thì bận bịu, không biết các hạ có thể giúp một tay không?";
        public const string SAY_CLOSED = "Từ thứ Hai đến thứ Năm, từ 20 giờ đến 24 giờ Bộ đầu mới công bố danh sách truy nã sát thủ.";
        public const string SAY_STORY = "Tây Hạ tín ngưỡng võ học, lập ra Nhất Phẩm Đường với các kỳ nhân dị sĩ, từng phái sát thủ đến Trung Nguyên phá hoại và giết không ít trung thần. Là con cháu Đại Tống, sao có thể khoanh tay đứng nhìn.";

        /* ---------- Trác Thiên Hành (卓天行.lua Task_Confirm) ---------- */
        /// <summary>Giải Sát Thủ Lệnh: 67% Tàng Bảo Đồ (một chỗ chôn ngẫu nhiên), còn lại Pháo hoa đưa tin</summary>
        public const double TBD_P = 0.67;
        public const string SAY_TTH = "Đây là Lệnh Bài Sát Thủ của Tây Hạ Nhất Phẩm Đường, trong đó ẩn chứa huyền cơ. Hãy giao nó cho ta, ta có thể giải huyền cơ của lệnh bài này.";

        /* ---------- Tàng Bảo Đồ (cangbaotu.lua, cangbaotu_head.lua) ---------- */
        /// <summary>Đứng trong ±20 ô thế giới quanh chỗ chôn (nZone), một ô thế giới chừng một phần ba ô sim</summary>
        public const double DIG_R = 20.0 / 3;
        /// <summary>Kết quả theo random(1,100): ≤15 được 5 vàng, ≤75 yêu quái (3 tới 5 con, sống 600 giây), ≤85 độc khí (mất nửa sinh lực, trúng độc 60 giây), ≤99 đồ thần bí, còn lại mũ lễ lao động</summary>
        public const double DIG_GOLD = 0.15, DIG_MOB = 0.75, DIG_GAS = 0.85, DIG_SECRET = 0.99, DIG_VANG = 5, MOB_LIFE = 600, GAS_T = 60;
        public const int MOB_MIN = 3, MOB_MAX = 5;
        /// <summary>Pháo hoa đưa tin: ngoài thành, mỗi 15 phút một lần, Sát thủ đầu mục sống 3600 giây (chuanxinyanhuo.lua)</summary>
        public const double PHAO_CD = 900, TOP_LIFE = 3600;
        public const string K_PHAO = "stk_phao";
        /// <summary>Mảnh mật tịch thất lạc (book_frag_item.lua): 10 mảnh ghép một cuốn, 99% một trong sáu cuốn phổ thông, 1% một trong 28 cuốn sư môn</summary>
        public const double MANH_NEED = 10, MANH_SPECIAL = 0.01;
        public static readonly int[] BOOK_NORMAL = { 63, 64, 65, 60, 66, 59 };
        public static readonly int[] BOOK_SPECIAL = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28 };

        /* ---------- Sát Thủ Đường (killer_hall_head.lua, mission_head.lua, entrance_npc.lua) ---------- */
        public const string STD_ID = "satthuduong", STD_NAME = "Sát Thủ Đường";
        /// <summary>Vai NPC: Nam nhân thần bí ở Trúc Ty động 2 (vào), Đường Minh Đức trong đường</summary>
        public const string ROLE_STD = "satthuduong", ROLE_DMD = "duongminhduc";
        public const string NPC_STD = "jx318_std", NPC_DMD = "jx885_dmd";
        /// <summary>Hai đợt mỗi ngày (phút GMT+7, lời Đặc sứ Võ Lâm 12:30 tới 13:30 và 21:00 tới 22:00): chuẩn bị 10 phút trước đó (vào được, chưa có sát thủ), đánh 60 phút, chờ rời 3 phút</summary>
        public static readonly int[] STD_START = { 12 * 60 + 30, 21 * 60 };
        public const double STD_READY = 10, STD_PLAY = 60, STD_END = 3;
        /// <summary>Đợt đang mở ở phút m trong ngày: chỉ số đợt và pha ("ready", "play", "end"); -1 khi đóng</summary>
        public static int StdSlot(double m, out string phase)
        {
            for (int i = 0; i < STD_START.Length; i++)
            {
                double s = STD_START[i];
                if (m >= s - STD_READY && m < s) { phase = "ready"; return i; }
                if (m >= s && m < s + STD_PLAY) { phase = "play"; return i; }
                if (m >= s + STD_PLAY && m < s + STD_PLAY + STD_END) { phase = "end"; return i; }
            }
            phase = null; return -1;
        }
        /// <summary>Cấp vào (check_player_state), tiền vào 8 vàng (Pay(80000)); chiêu cao cấp của hệ phái phải cấp 7 (tRouteInfo)</summary>
        public const double STD_LVL = 79, STD_VANG = 8;
        static readonly Dictionary<int, (int Skill, int Lv)> TOP_SKILL = new Dictionary<int, (int, int)>
        {
            [2] = (31, 7), [3] = (56, 7), [4] = (43, 7), [6] = (73, 7), [8] = (88, 7), [9] = (101, 7), [11] = (112, 7), [12] = (123, 7), [14] = (145, 7),
            [15] = (158, 7), [17] = (731, 7), [18] = (744, 7), [20] = (377, 7), [21] = (363, 7), [23] = (1030, 8), [25] = (1053, 8), [26] = (1083, 8),
            [27] = (1031, 8), [29] = (1176, 7), [30] = (1229, 7),
        };
        /// <summary>Chiêu cao cấp phải luyện của hệ phái JX2 route ("jx&lt;id&gt;") và cấp cần; (null, 0) khi hệ phái không có trong bảng (bỏ qua điều kiện [Đ])</summary>
        public static (string Skill, int Lv) TopSkill(int route) => TOP_SKILL.TryGetValue(route, out var v) ? ("jx" + v.Skill, v.Lv) : (null, 0);
        /// <summary>Loại boss: 1 Hương chủ, 2 Phó Đường chủ, 3 Lý Đại Chủy, 4 Kim bài sát thủ (tNpcInfo)</summary>
        public const int HC = 1, PDC = 2, LDC = 3, KB = 4;
        public static readonly string[] BOSS_KEY = { null, "Hương chủ Sát Thủ Đường", "Phó Đường chủ Sát Thủ Đường", "Nhân đồ phủ -Quỷ Ngược", "Kim bài sát thủ" };
        public static readonly string[] BOSS_NAME = { null, "Hương chủ Sát Thủ Đường", "Phó Đường chủ Sát Thủ Đường", "Nhân đồ phủ - Lý Đại Chủy", "Kim bài sát thủ" };
        /// <summary>Giây sống của từng loại (5×60−30, 15×60−30), chu kỳ ra (phút): Hương chủ, Phó Đường chủ mỗi 5 phút, Lý Đại Chủy mỗi 15 phút</summary>
        public static readonly double[] BOSS_LIFE = { 0, 270, 270, 870, 270 };
        public static readonly double[] BOSS_GAP = { 0, 5, 5, 15, 0 };
        /// <summary>Số kẻ ra mỗi đợt tính như có một đội 8 người trong đường (MS_GetBossCount: 1 Hương chủ, 1 Phó Đường chủ, 1 Lý Đại Chủy) [Đ: server tính theo người thật trong map]</summary>
        public const int STD_TEAM = 8;
        /// <summary>Hạ boss gọi bầy Kim bài sát thủ: Hương chủ 10, Phó Đường chủ 20, Lý Đại Chủy 40 [Đ: chia 4 cho một đội nhỏ của game, tối thiểu 3]</summary>
        public static readonly int[] KILLERS = { 0, 10, 20, 40, 0 };
        public static int KillersOf(int type) => Math.Max(3, KILLERS[type] / 4);
        /// <summary>
        /// Kinh nghiệm JX2 của bảo rương theo loại, giảm theo số rương đã mở trước đó trong đợt (KH_Exp_Award đọc số lần trước khi KH_Normal_Award cộng
        /// thêm): đã mở 7 tới 11 còn 2/3, 12 tới 17 còn 1/2, từ 18 còn 1/4, tức từ rương thứ 8, 13, 19
        /// </summary>
        public static readonly double[] BOX_XP = { 0, 500000, 1000000, 2000000 };
        public static double BoxDecay(double opened) => opened >= 18 ? 0.25 : opened >= 12 ? 0.5 : opened >= 7 ? 2.0 / 3 : 1;
        /// <summary>Bảo rương Lý Đại Chủy: 20% một Mảnh mật tịch thất lạc, 1% mười mảnh (KH_Special_Award); Kim bài sát thủ gục: 10.000 kinh nghiệm, 0,6% một mảnh</summary>
        public const double LDC_MANH_P = 0.2, LDC_MANH10_P = 0.01, KB_XP = 10000, KB_MANH_P = 0.006;
        /// <summary>Mở rương mất 3 giây (DoWait); chết thì về Đường Môn như server (SetTempRevPos 305)</summary>
        public const double OPEN_T = 3;
        public const string DEATH_MAP = "jx305";
        /// <summary>Nhiệm vụ mở rương của Đường Minh Đức (quest_npc.lua): cấp 75, tối đa 4 lần mỗi đợt; trả bằng 1 Mặt nạ (kinh nghiệm 5, 7,5, 10 triệu theo loại rương đã mở) hoặc 3 Mặt nạ cùng 99 Vật phẩm Xu (gấp đôi)</summary>
        public const double DMD_LVL = 75, DMD_MAX = 4, DMD_XU = 99;
        public static readonly double[] DMD_XP = { 0, 5000000, 7500000, 10000000 };
        /// <summary>Khóa c.Mats: đợt (ngày × 2 + đợt), số rương đã mở trong đợt, việc của Đường Minh Đức (0 chưa nhận, 1 đã nhận, 2 đã mở rương), loại rương đã mở (bit 1, 2, 4), số lần trả trong đợt</summary>
        public const string K_STD_SLOT = "std_dot", K_STD_OPEN = "std_mo", K_DMD = "std_vc", K_DMD_BOX = "std_ruong", K_DMD_N = "std_tra";
        /// <summary>Mặt nạ ở Đặc sứ Võ Lâm (wulinmeng_teshi.lua): 2 lệnh bài sư môn đổi 1 mặt nạ mỗi ngày (khóa ngày ở K_MASK_DAY), hoặc mua 60 vàng</summary>
        public const double MASK_CARDS = 2, MASK_VANG = 60;
        public const string K_MASK_DAY = "std_matna";
        public const string SAY_DSVL = "Tại Trúc Ty Động tầng 2, Sát Thủ Đường do tứ đại ác nhân Nhân đồ phủ Lý Đại Chủy trấn thủ, lúc 12:30 tới 13:30 và 21:00 tới 22:00 mỗi ngày sẽ triệu hồi sát thủ từ bên ngoài. Có 2 lệnh bài sư môn thì ta tặng ngươi 1 mặt nạ Sát Thủ Đường, nhưng ngươi cần luyện thành võ công cao cấp bổn môn.";
        public const string SAY_STD = "Ngươi là ai? Sát Thủ Đường không phải chỗ cho người ngoài dạo chơi.";
        public const string SAY_DMD = "Ta nghe nói Sát Thủ Đường có rất nhiều kỳ trân dị bảo do bọn Lý Đại Chủy cướp được. Ngươi mở các loại bảo rương trong đó rồi đem cho ta một Mặt nạ Sát Thủ Đường, ta sẽ hậu tạ.";

        /// <summary>
        /// Hai NPC: Nam nhân thần bí ở Trúc Ty động 2 (autoexec.lua AddKillerHall, mẫu Giang hồ tuấn kiệt) và Đường Minh Đức trong Sát Thủ Đường
        /// (mission_head.lua, mẫu Chân Tử Đơn). Chưa có mẫu riêng, mượn dáng NPC thành chung [Đ]
        /// </summary>
        public static readonly List<NpcDef> NPCS = new List<NpcDef>
        {
            new NpcDef { Id = NPC_STD, Name = "Nam nhân thần bí", Role = ROLE_STD, Map = MatThatGen.STD_ENTRY_MAP, X = MatThatGen.STD_ENTRY_NPC[0], Y = MatThatGen.STD_ENTRY_NPC[1], Look = new Look { Body = "human", Model = "jx2:passby_034_040b_040b:60", Scale = 1 }, Hint = "Vào " + STD_NAME },
            new NpcDef { Id = NPC_DMD, Name = "Đường Minh Đức", Role = ROLE_DMD, Map = MatThatGen.STD_MAP, X = MatThatGen.STD_QUEST[0], Y = MatThatGen.STD_QUEST[1], Look = new Look { Body = "human", Model = "jx2:passby_076_076_076a:60", Scale = 1 }, Hint = "Nhiệm vụ mở rương" },
        };
    }
}
