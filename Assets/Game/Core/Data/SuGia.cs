// Nhiệm vụ hằng ngày Võ Lâm Sứ Giả (日常任务, docs/thiet-ke/su-gia-thuong-hoi.md mục 2): theo script server task/richangrenwu/head.lua,
// init_task.lua, online_activites/shimen_tier4/tier4.lua. Luật ở Sim/Game.SuGia.cs; tiến độ nằm trong c.Mats (không đổi hình dạng save).
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    /// <summary>
    /// Việc cá nhân của một ngày: tên việc (server ghi thêm "tại Thái Hư ảo cảnh", game ghi Thái Hư Huyễn Cảnh và map của bãi ngoài qua
    /// Game.SgTaskName), tỉ trọng, tên quái ngoài bãi của game được tính (khớp không phân biệt hoa thường), khóa mẫu quái Thái Hư được tính
    /// (ThaiHuGen.MOBS, khớp theo mã MobDef Game.ThuMobId)
    /// </summary>
    public sealed class SgPersonal { public string Name, Beast; public double W; public string[] Mobs, ThuMobs; }
    /// <summary>Việc tổ đội của một ngày: tên việc, tỉ trọng, vật phải tìm, MobDef của trùm Tàng Kiếm rơi vật đó (null là game chưa có trùm này)</summary>
    public sealed class SgTeam { public string Name, Item, Boss; public double W; }
    /// <summary>Một dòng thưởng ngẫu nhiên khi trả việc: tỉ trọng trên 1.000, món hàng (khóa) và số lượng, hay điểm danh vọng</summary>
    public sealed class SgAward { public double W, N, Fame; public string Id, Name; }

    public static class SuGia
    {
        /// <summary>Vai NPC (NpcDef.Role) của Võ Lâm Sứ Giả</summary>
        public const string ROLE = "vlsg";
        public const string NPC_NAME = "Võ Lâm Sứ Giả";
        /// <summary>
        /// Bảy Võ Lâm Sứ Giả theo autoexec.lua dòng 1728–1740 (mẫu Võ Lâm Minh Chủ1, model 职能武林盟主1 = Jx2Npcs.BSM_DACSU). Tọa độ quy từ ô
        /// 32 đơn vị của server bằng jx2world.cell_sim: Biện Kinh (1433, 2857), Thành Đô (1747, 3490), Tương Dương (1358, 2907), Dương Châu
        /// (1668, 3133), Tuyền Châu (1464, 2987), Phượng Tường (1729, 3161), Đại Lý (1523, 2974)
        /// </summary>
        public static readonly List<NpcDef> NPCS = new List<NpcDef>
        {
            Npc("jx200_vlsg", "jx200", 252.5, 219.5), Npc("jx300_vlsg", "jx300", 189.5, 230.5), Npc("jx350_vlsg", "jx350", 105.5, 181.5),
            Npc("jx150_vlsg", "jx150", 119.5, 121.5), Npc("jx100_vlsg", "jx100", 173.5, 167.5), Npc("jx500_vlsg", "jx500", 159.5, 179.5),
            Npc("jx400_vlsg", "jx400", 135.5, 116.5),
        };
        static NpcDef Npc(string id, string map, double x, double y) =>
            new NpcDef { Id = id, Name = NPC_NAME, Role = ROLE, Map = map, X = x, Y = y, Look = new Look { Body = "human", Model = Jx2Npcs.BSM_DACSU, Scale = 1 }, Hint = "Nhiệm vụ hằng ngày" };
        public static bool IsNpc(string id) => id != null && id.EndsWith("_vlsg", StringComparison.Ordinal) && NPCS.Exists(n => n.Id == id);

        /// <summary>Từ cấp 70, đã vào phái (get_daliy_personal_task, check_can_get_team_task)</summary>
        public const double LVL = 70;
        /// <summary>Mỗi ngày 5 lần việc cá nhân, 3 lần việc tổ đội (DAILY_CONST_0912_*_MAX_COUNT); lần đếm lúc nhận, bỏ việc không trả lại lần</summary>
        public const double PERSONAL_MAX = 5, TEAM_MAX = 3;
        /// <summary>
        /// Số con đúng loài phải hạ để xong việc cá nhân. Server cho mỗi con 17/1000 cơ hội xong (is_he_finish_the_personal_task) mà không có tiến
        /// độ nào hiện ra; chủ dự án chốt 28/12/2026 đổi thành hạ đủ số con cố định bằng trung bình của server [Đ: 1 / 0,017 ≈ 59, làm tròn 60]
        /// </summary>
        public const double PERSONAL_N = 60;
        /// <summary>Kinh nghiệm JX2 mỗi lần trả (DALIY_TASK_0912_*_AWARD_EXP), quy theo cấp như Boss thế giới (WorldBoss.Xp)</summary>
        public const double XP_JX2 = 1000000;
        /// <summary>Trả bằng 2 Xu (finish_daliy_*_task(1)): kinh nghiệm nhân 1,3, Võ Lâm Hoàng Kim Lệnh nhân 2</summary>
        public const double BONUS_XU = 2, BONUS_XP = 1.3, BONUS_HKL = 2;
        /// <summary>Mỗi lần trả được 1 Võ Lâm Hoàng Kim Lệnh 2/1/30284 (VET_Tier4DailyPersonalTaskAward, VET_Tier4DailyTeamTaskAward)</summary>
        public const string HKL = "vl_hoang_kim_lenh";
        public const string THAN_NONG = "than_nong_don", BAT_NHA = "bat_nha_chung_thu", BACH_NGOC = "ngu_dung_bach_ngoc";
        /// <summary>Thần Nông Đơn dùng ở Túi đồ: mỗi viên cộng chừng này nguyên khí vào ví Tiểu Thế Giới (TlState.Lt; chủ dự án chốt 31/12/2026)</summary>
        public const double THAN_NONG_NK = 700;

        /// <summary>
        /// Sáu việc cá nhân của DALIY_TASK_0912_PERSONAL_TASK_LIST (task/richangrenwu/init_task.lua), tỉ trọng 10, 20, 20, 10, 20, 20
        /// (gf_GetRandItemByTable trên 100). Server ghi tên việc "Thu phục X tại Thái Hư ảo cảnh" và chỉ đếm quái Thái Hư của loài đó: "Kinh nghiệm X",
        /// "Luyện X", "Trang bị X". Chủ dự án chốt 28/12/2026 đếm cả hai nơi: quái Thái Hư của loài (game theo bản VNG chỉ có mẫu "Kinh nghiệm X"
        /// trong ThaiHuGen.MOBS, hai mẫu kia chưa có nên không ghi) và quái cùng loài ở bãi ngoài [Đ]; tên việc ghi cả hai chỗ. Phượng Hoàng không có
        /// bãi ngoài nhưng có quái Thái Hư nên vẫn là việc của ngày như server; việc không có chỗ đếm nào thì PersonalOf lấy việc kế tiếp
        /// </summary>
        public static readonly SgPersonal[] PERSONAL =
        {
            new SgPersonal { Name = "Thu phục Phượng Hoàng", Beast = "Phượng Hoàng", W = 10, Mobs = new string[0], ThuMobs = new[] { "Kinh nghiệm Phụng hoàng" } },
            new SgPersonal { Name = "Thu phục Thực Nhân Thảo", Beast = "Thực Nhân Thảo", W = 20, Mobs = new[] { "Thực Nhân Thảo" }, ThuMobs = new[] { "Kinh nghiệm Thực nhân thảo" } },
            new SgPersonal { Name = "Thu phục Thỏ", Beast = "Thỏ", W = 20, Mobs = new[] { "Thỏ đen", "Thỏ xám", "Thỏ trắng", "Thỏ" }, ThuMobs = new[] { "Kinh nghiệm Thỏ" } },
            new SgPersonal { Name = "Thu phục Hỏa Kỳ Lân", Beast = "Hỏa Kỳ Lân", W = 10, Mobs = new[] { "Hỏa kỳ lân" }, ThuMobs = new[] { "Kinh nghiệm Hỏa Kỳ Lân" } },
            new SgPersonal { Name = "Thu phục Bò Tây Tạng", Beast = "Bò Tây Tạng", W = 20, Mobs = new[] { "Mao Ngưu", "Mao ngưu cao nguyên" }, ThuMobs = new[] { "Kinh nghiệm Bò Tây Tạng" } },
            new SgPersonal { Name = "Thu phục Cầm Tiên Tử", Beast = "Cầm Tiên Tử", W = 20, Mobs = new[] { "Nữ cầm tiên" }, ThuMobs = new[] { "Kinh nghiệm Cầm Tiên Tử" } },
        };
        /// <summary>
        /// Tám việc tổ đội của DALIY_TASK_0912_TEAM_TASK_LIST, tỉ trọng trên 100. Vật rơi khi trùm chết (taskitem.lua, boss_ondeath.lua,
        /// 藏剑山庄/task_script/task_head.lua): ba món đầu của boss thế giới cũ Bắc Lục Lâm Minh Chủ, Thương Thần Doanh Thiên, Lãnh Hương Lăng mà game
        /// không có, nên ngày rơi vào ba việc đó thì lấy việc kế tiếp [Đ]; năm món sau của trùm ải Tàng Kiếm Sơn Trang. Hạ trùm là xong việc, không
        /// phải nhặt vật [Đ]
        /// </summary>
        public static readonly SgTeam[] TEAM =
        {
            new SgTeam { Name = "Truy tìm Bắc Lục Lâm Lệnh", W = 10, Item = "Bắc Lục Lâm Lệnh", Boss = null },
            new SgTeam { Name = "Truy tìm Trục Ảnh Thương", W = 20, Item = "Trục Ảnh Thương", Boss = null },
            new SgTeam { Name = "Truy tìm Tuyệt Tình Thạch", W = 20, Item = "Tuyệt Tình Thạch", Boss = null },
            new SgTeam { Name = "Truy tìm Lệnh Bài Tổng Quản ngoại viện", W = 5, Item = "Lệnh bài tổng quản ngoại viện", Boss = "tk_tongquan" },
            new SgTeam { Name = "Truy tìm Lệnh Bài Tổng quản nội viện", W = 5, Item = "Lệnh bài tổng quản nội viện", Boss = "tk_noiquan" },
            new SgTeam { Name = "Truy tìm Việt Nữ Kiếm", W = 5, Item = "Việt Nữ kiếm", Boss = "tk_tieuthu" },
            new SgTeam { Name = "Truy tìm Trang Chủ Kim Ấn", W = 15, Item = "Trang chủ kim ấn", Boss = "tk_trangchu" },
            new SgTeam { Name = "Truy tìm Trưởng Lão Chỉ Hoàn", W = 20, Item = "Trưởng Lão Chỉ Hoàn", Boss = "tk_truonglao" },
        };
        /// <summary>
        /// Một dòng ngẫu nhiên khi trả việc (DALIY_TASK_0912_*_AWARD_LIST, gf_EventGiveRandAward trên 1.000, hai bảng như nhau): Đấu hồn 250,
        /// Tiêu Kiếp tán 500, Thần Nông Đơn 90, Bát Nhã Chứng Thư 115, Ngự dụng bạch ngọc thạch 5, 5 điểm danh vọng 40. Món của server có hạn 15
        /// ngày, game không tính hạn và giao món khóa [Đ]
        /// </summary>
        public static readonly SgAward[] AWARDS =
        {
            new SgAward { W = 250, Id = SatKhi.DAU_HON, N = 1, Name = "Đấu hồn" },
            new SgAward { W = 500, Id = "tieu_kiep_tan", N = 1, Name = "Tiêu Kiếp tán" },
            new SgAward { W = 90, Id = THAN_NONG, N = 1, Name = "Thần Nông Đơn" },
            new SgAward { W = 115, Id = BAT_NHA, N = 1, Name = "Bát Nhã Chứng Thư" },
            new SgAward { W = 5, Id = BACH_NGOC, N = 1, Name = "Ngự dụng bạch ngọc thạch" },
            new SgAward { W = 40, Fame = 5, Name = "5 điểm danh vọng" },
        };

        /// <summary>
        /// Khóa c.Mats: ngày của bộ đếm; số lần đã nhận hôm nay; trạng thái việc (0 chưa nhận, 1 đang làm, 2 xong chờ trả) của cá nhân, tổ đội; số con
        /// đúng loài đã hạ của việc cá nhân đang làm (save cũ không có khóa này thì đếm từ 0)
        /// </summary>
        public const string K_DAY = "sg_ngay", K_PN = "sg_cn_lan", K_TN = "sg_td_lan", K_P = "sg_cn", K_T = "sg_td", K_PK = "sg_cn_ha";

        /// <summary>Số ngẫu nhiên trong [0, 1) cố định theo ngày và muối: việc của ngày là biến toàn server (SetGlbValue lúc 0 giờ), game tính lại từ ngày</summary>
        static double DayRoll(double day, uint salt)
        {
            uint x = unchecked((uint)(long)day * 2654435761u ^ salt);
            x ^= x >> 16; x = unchecked(x * 0x7feb352du); x ^= x >> 15; x = unchecked(x * 0x846ca68bu); x ^= x >> 16;
            return x / 4294967296.0;
        }
        static int Pick(double r, double[] w)
        {
            double sum = 0; foreach (var v in w) sum += v; double x = r * sum;
            for (int i = 0; i < w.Length; i++) { if (x < w[i]) return i; x -= w[i]; }
            return w.Length - 1;
        }
        /// <summary>Việc cá nhân của ngày `day`: gieo theo tỉ trọng, việc không có chỗ đếm nào (has trả false) thì lấy việc kế tiếp có chỗ (vòng lại đầu)</summary>
        public static int PersonalOf(double day, Func<SgPersonal, bool> has)
        {
            var w = new double[PERSONAL.Length]; for (int i = 0; i < w.Length; i++) w[i] = PERSONAL[i].W;
            int k = Pick(DayRoll(day, 0x51a7e5u), w);
            for (int j = 0; j < PERSONAL.Length; j++) { int i = (k + j) % PERSONAL.Length; if (has(PERSONAL[i])) return i; }
            return -1;
        }
        /// <summary>Việc tổ đội của ngày `day`: gieo theo tỉ trọng, việc mà game chưa có trùm thì lấy việc kế tiếp có trùm</summary>
        public static int TeamOf(double day)
        {
            var w = new double[TEAM.Length]; for (int i = 0; i < w.Length; i++) w[i] = TEAM[i].W;
            int k = Pick(DayRoll(day, 0x7ea3c1u), w);
            for (int j = 0; j < TEAM.Length; j++) { int i = (k + j) % TEAM.Length; if (TEAM[i].Boss != null) return i; }
            return -1;
        }
        /// <summary>Rút một dòng thưởng theo tỉ trọng</summary>
        public static SgAward RollAward(Rng rng)
        {
            double sum = 0; foreach (var a in AWARDS) sum += a.W; double x = rng.Next() * sum;
            foreach (var a in AWARDS) { if (x < a.W) return a; x -= a.W; }
            return AWARDS[AWARDS.Length - 1];
        }

        /// <summary>Ô atlas goods-icons đầu tiên của khối (Tools/Jx2Gen/gen_goods.py SG_FIRST_CELL, ô 460 tới 463)</summary>
        public const int FIRST_CELL = 460;
        /// <summary>Tên, lời dẫn theo other.txt của server (2/1/30284, 343, 30114, 1024), icon tranh lớn a0 của client</summary>
        public static readonly Dictionary<string, GoodsLook> LOOKS = new Dictionary<string, GoodsLook>
        {
            [HKL] = new GoodsLook { Name = "Võ Lâm Hoàng Kim Lệnh", Kind = "Thần bí", Desc = "Phần thưởng do Võ Lâm Minh Chủ ban phát cho các vị anh hùng hào kiệt có cống hiến kiệt xuất. Có thể đến tìm Trưởng Lão Thần Binh Các để đổi trang bị Sư Môn Hoàng Kim.", Art = "jx2goods:" + (FIRST_CELL + 0), Quality = 3 },
            // Lời dẫn chủ dự án đặt 31/12/2026 khi Thần Nông Đơn đổi công dụng sang nguyên khí Tiểu Thế Giới (giữ nguyên chữ, kể cả mặt cười cuối câu)
            [THAN_NONG] = new GoodsLook { Name = "Thần Nông Đơn", Kind = "Thần bí", Desc = "Mở tiểu thế giới thì là Thần Nông, chưa mở thì là Thần Đằng :3", Art = "jx2goods:" + (FIRST_CELL + 1), Quality = 2 },
            [BAT_NHA] = new GoodsLook { Name = "Bát Nhã Chứng Thư", Kind = "Thần bí", Desc = "Chứng thư đã trồng cây thành công, nộp ở Võ Lâm Sứ Giả.", Art = "jx2goods:" + (FIRST_CELL + 2), Quality = 2 },
            [BACH_NGOC] = new GoodsLook { Name = "Ngự dụng bạch ngọc thạch", Kind = "Thần bí", Desc = "Ngọc thạch ngự dụng, tiêu hao kèm Sinh Thần Cang để gọi Bộ Phi Yên.", Art = "jx2goods:" + (FIRST_CELL + 3), Quality = 3 },
        };

        /// <summary>Món của khối này (tên, lời dẫn giữ nguyên của server)</summary>
        public static bool IsGoods(string id) => id != null && LOOKS.ContainsKey(id);

        /// <summary>Lời Võ Lâm Sứ Giả (DaliyTask0912About, các Talk của head.lua)</summary>
        public const string SAY = "Hiện tại chỗ của ta có vài việc cần thiếu hiệp giúp đỡ, chẳng hay thiếu hiệp có sẵn lòng hay không?";
        public const string SAY_BONUS = "Lệnh từ Minh Chủ, nay hoàn thành nhiệm vụ võ lâm hằng ngày đều được nhận thêm Võ Lâm Hoàng Kim Lệnh, với lệnh bài này có thể đến tìm Thần Binh Các Trưởng Lão đổi lấy trang bị Sư Môn Hoàng Kim bộ 4. Nếu dùng 2 Xu để nhận thưởng thì Võ Lâm Hoàng Kim Lệnh được gấp 2 lần, kinh nghiệm tăng thêm 30%.";
    }
}
