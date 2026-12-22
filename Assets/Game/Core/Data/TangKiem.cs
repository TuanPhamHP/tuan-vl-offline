// Tàng Kiếm Sơn Trang (藏剑山庄) theo script server JX2 (báo cáo phó bản 22/12/2026; chủ dự án chốt làm từ ải 1). Điểm quái từng ải ở
// TangKiemGen.cs (sinh từ cangjian_spawner.txt); luật chạy ở Sim/Game.Dungeon.cs. Đội 5 người trở lên, 5 hệ phái, cấp 50, mỗi ải 30 phút.
// Đã mở ải 1 Sơn Môn, 2 Đại Viện, 3 Hậu Hoa Viên; 7 lượt mỗi ngày, từ lượt 2 tốn Anh Hùng Thiếp.
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public static class TangKiem
    {
        /// <summary>Vai NPC Sứ giả Tàng Kiếm (5 thành, Tools/Jx2Gen/jx2link.py) và lời giới thiệu</summary>
        public const string ROLE = "tangkiem", NAME = "Tàng Kiếm Sơn Trang";
        public const string NPC_SAY = "Tàng Kiếm Sơn Trang bảy ải, ải nào cũng có cao thủ canh giữ. Đội từ năm người, đủ năm hệ phái thì chọn mức: Tàng Kiếm 30, 40, 50 hay 60, ai trong đội cũng phải đủ cấp của mức.";
        /// <summary>Điều kiện vào (TKH GS_EnterCheck): tối thiểu số người, số hệ phái khác nhau (không tính Tân Thủ)</summary>
        public const int MIN_PARTY = 5, MIN_SECTS = 5;
        /// <summary>
        /// Các mức (chủ dự án chốt 22/12/2026): đội chọn ở Sứ giả, ai cũng phải đủ cấp của mức; quái, boss đúng cấp mức (mẫu "Gia đinh30",
        /// "Gia đinh40"… của JX2), thưởng tính theo cấp mức. Người cấp cao vào mức thấp được. 7 lượt mỗi ngày dùng chung cho mọi mức
        /// </summary>
        public static readonly double[] TIERS = { 30, 40, 50, 60 };
        public const double MIN_LVL = 30;
        /// <summary>Mức mặc định khi chat không nói mức: cấp người chơi làm tròn xuống chục, kẹp trong các mức</summary>
        public static double DefaultTier(double lvl) => System.Math.Max(TIERS[0], System.Math.Min(TIERS[TIERS.Length - 1], System.Math.Floor(lvl / 10) * 10));
        public static bool IsTier(double t) => System.Array.IndexOf(TIERS, t) >= 0;
        /// <summary>Tên mức hiển thị</summary>
        public static string TierName(double t) => "Tàng Kiếm " + (int)t;
        /// <summary>Một chu kỳ timer 14 giây; mỗi ải 128 chu kỳ (khoảng 30 phút), hết giờ là cả đội về thành</summary>
        public const double CYCLE = 14, STAGE_CYCLES = 128;
        /// <summary>Qua ải xong: chờ chừng này giây để chọn sang ải kế hay về thành, hết giờ thì về thành; ải cuối đang mở chỉ chờ DONE_WAIT</summary>
        public const double NEXT_WAIT = 90, DONE_WAIT = 45;
        /// <summary>Ải cuối đang làm (ải 4 trở đi chưa mở)</summary>
        public const int LAST_STAGE = 3;
        /// <summary>Mỗi ngày (GMT+7) vào được chừng này lượt; lượt đầu miễn phí, từ lượt 2 người chơi nộp một Anh Hùng Thiếp (TKH GS_RECORD_CHANCE)</summary>
        public const int DAILY_MAX = 7;
        /// <summary>Tàng Kiếm Anh Hùng Thiếp: món ở c.Mats (bán ở Ngự Các, Shops.cs)</summary>
        public const string TICKET = "anh_hung_thiep";
        /// <summary>Tên ải</summary>
        public static readonly Dictionary<int, string> STAGE_NAME = new Dictionary<int, string> { [1] = "Sơn Môn", [2] = "Đại Viện", [3] = "Hậu Hoa Viên", [4] = "Liên Hoàn Sào", [5] = "Tàng Kiếm Các", [8] = "Tử Trúc Lâm", [9] = "Kiếm Chủng" };
        /// <summary>Ải 1: giết đủ chừng này Gia đinh thì Tổng quản ngoại viện xuất hiện</summary>
        public const int ST1_KILLS = 25;
        /// <summary>Gia đinh phẫn nộ: khi số Chó canh đã giết bằng một số ngẫu nhiên ANGRY_LO..ANGRY_HI, ANGRY_P gọi ra một con (máu, công gấp 6)</summary>
        public const int ANGRY_LO = 5, ANGRY_HI = 10; public const double ANGRY_P = 0.2;
        /// <summary>Tổng quản phẫn nộ: sau khi boss ra, giết thêm BOSS_RAGE_KILLS quái thì BOSS_RAGE_P boss được máu, công gấp 3</summary>
        public const int BOSS_RAGE_KILLS = 120; public const double BOSS_RAGE_P = 0.75;
        /// <summary>
        /// Chiêu của Tổng quản ngoại viện (BOSSINI): mỗi 100 khung (18 khung mỗi giây) hỗn loạn diện rộng; mỗi 5% máu từ 95% xuống 5% đánh lui
        /// diện rộng. Hỗn loạn quy về choáng CHAOS_DUR giây [ước lượng]; bán kính, quãng lùi [ước lượng]
        /// </summary>
        public const double CHAOS_EVERY = 100 / 18.0, CHAOS_R = 4, CHAOS_DUR = 2, KNOCK_R = 4, KNOCK = 2.4;
        /// <summary>
        /// Thưởng qua ải: kinh nghiệm bằng chừng này lần kinh nghiệm một quái cùng cấp [quy đổi; JX2 ải 1 15.000, ải 2 và 3 20.000 ở cấp 50, nên
        /// ải 2, 3 gấp 4/3 ải 1]
        /// </summary>
        public static readonly Dictionary<int, double> STAGE_XP = new Dictionary<int, double> { [1] = 60, [2] = 80, [3] = 80 };
        /// <summary>Đồ quý của boss (tBOSS_GOOD_DROP): tỉ lệ rơi theo cấp quái 50..70, 80, 90</summary>
        public static double BossGoodP(double lvl) => lvl >= 90 ? 0.016 : lvl >= 80 ? 0.012 : 0.01;
        /// <summary>Ô của đồ quý từng ải: Tổng Quản khố (quần), Tổng Quản Ngoại trang (áo), Tiểu Thư Giới Chỉ (nhẫn)</summary>
        public static readonly Dictionary<int, string> BOSS_GOOD_SLOT = new Dictionary<int, string> { [1] = "pants", [2] = "armor", [3] = "ring" };
        /// <summary>
        /// Rương tinh chế khi hạ boss (GT_Drop): một món trang bị đúng phái của người chơi, phẩm RUONG_Q; thêm món thứ hai với xác suất RUONG_P2
        /// [bảng cangjian_gears.txt không có trong dữ liệu offline nên tỉ lệ là ước lượng]
        /// </summary>
        public const double RUONG_Q = 2, RUONG_P2 = 0.5;

        /* ---------- Ải 2 Đại Viện (TKS ACT2) ---------- */
        /// <summary>Lời Tổng quản nội viện khi đội vào ải, và hai lựa chọn của đội trưởng</summary>
        public const string NOIQUAN_SAY = "Các vị đến thật không đúng lúc. Thiên Cương Du Long kiếm của trang chủ vừa biến mất, lại đúng lúc các vị bước vào đại viện...";
        public const string OPT_FIGHT = "Sao lại nói hồ đồ vậy? Hãy xem đây!", OPT_SEARCH = "Nghe lời Tổng quản, đi tìm kiếm";
        /// <summary>Không chọn trong chừng này giây thì coi như nghe lời Tổng quản (đi tìm)</summary>
        public const double ASK_WAIT = 30;
        /// <summary>
        /// Tìm kiếm: sau một số ngẫu nhiên SEARCH_LO..SEARCH_HI Giáo đầu, mỗi con thêm DULONG_P rơi Du Long kiếm, không ra thì BICHTAM_P rơi Bích
        /// Tàm kiếm; giết thêm SURE_LO..SURE_HI con mà chưa thấy thì chắc chắn ra Du Long
        /// </summary>
        public const int SEARCH_LO = 10, SEARCH_HI = 15, SURE_LO = 15, SURE_HI = 20;
        public const double DULONG_P = 0.3, BICHTAM_P = 0.1;

        /* ---------- Ải 3 Hậu Hoa Viên (TKS ACT3) ---------- */
        /// <summary>Cứ LAOBOC_PER Gia đinh (tính tối đa LAOBOC_PER × LAOBOC_N con) gọi một Lão bộc ở một trong 8 chỗ; hạ đủ LAOBOC_N thì Đại tiểu thư ra</summary>
        public const int LAOBOC_PER = 2, LAOBOC_N = 8;
        /// <summary>Giẫm luống hoa từ FLOWER_RAGE lần trở lên thì lúc ra, Đại tiểu thư cộng thêm máu, công bằng gốc × căn bậc hai số lần giẫm</summary>
        public const int FLOWER_RAGE = 3;
        /// <summary>Hậu Hoa Viên nghi trượng: từng có NGHI_ALIVE Lão bộc đứng cùng lúc thì lúc boss ra, NGHI_P xuất hiện thêm nghi trượng (Lão bộc gấp 6)</summary>
        public const int NGHI_ALIVE = 6; public const double NGHI_P = 0.8;

        /* ---------- Chiêu boss theo mốc máu (BOSSINI) ---------- */
        /// <summary>Bán kính các chiêu diện rộng của boss ải 2, 3, số quái mỗi lần gọi, thời gian choáng, trói [ước lượng]</summary>
        public const double AOE_R = 4, SUMMON_N = 3, STUN_DUR = 2, ROOT_DUR = 3, SLEEP_DUR = 4, RAGE_K = 1.5;

        /// <summary>Quái của các ải; cấp lấy theo cấp cao nhất trong đội làm tròn xuống chục, không dưới 50</summary>
        public static readonly Dictionary<string, MobDef> MOBS = new Dictionary<string, MobDef>
        {
            ["tk_cho"] = new MobDef { Id = "tk_cho", Name = "Chó canh", Look = new Look { Body = "beast", Model = Jx2Npcs.TK_CHO, Scale = 0.85 }, Hp = 1, Atk = 1, Spd = 3, Range = 1.2, AtkCd = 1.1, Xp = 1, Aggro = 5, Elem = "vo" },
            ["tk_giadinh"] = new MobDef { Id = "tk_giadinh", Name = "Gia đinh", Look = new Look { Body = "human", Model = Jx2Npcs.TK_GIADINH, Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 5, Elem = "vo" },
            ["tk_giadinh_no"] = new MobDef { Id = "tk_giadinh_no", Name = "Gia đinh phẫn nộ", Look = new Look { Body = "human", Model = Jx2Npcs.TK_GIADINH, Scale = 1.25 }, Hp = 6, Atk = 6, Spd = 2.8, Range = 1.3, AtkCd = 1.1, Xp = 6, Aggro = 6, Elem = "vo" },
            ["tk_tongquan"] = new MobDef { Id = "tk_tongquan", Name = "Tổng quản ngoại viện", Look = new Look { Body = "human", Model = Jx2Npcs.TK_TONGQUAN, Scale = 1.15 }, Hp = 20, Atk = 2.5, Spd = 2.6, Range = 1.5, AtkCd = 1.2, Xp = 25, Aggro = 8, Elem = "vo", Boss = true },
            // Ải 2, 3: máu, công theo tỉ lệ bảng quái JX2 bản cấp 70 so với Gia đinh, Tổng quản ngoại viện
            ["tk_giaodau"] = new MobDef { Id = "tk_giaodau", Name = "Giáo đầu", Look = new Look { Body = "human", Model = Jx2Npcs.TK_GIAODAU, Scale = 1.05 }, Hp = 1.12, Atk = 1.1, Spd = 2.6, Range = 1.4, AtkCd = 1.1, Xp = 1.1, Aggro = 5, Elem = "vo" },
            ["tk_laoboc"] = new MobDef { Id = "tk_laoboc", Name = "Lão bộc", Look = new Look { Body = "human", Model = Jx2Npcs.TK_LAOBOC, Scale = 1 }, Hp = 1.15, Atk = 1.35, Spd = 2.4, Range = 1.3, AtkCd = 1.1, Xp = 1.2, Aggro = 6, Elem = "vo" },
            ["tk_nghitruong"] = new MobDef { Id = "tk_nghitruong", Name = "Hậu Hoa Viên nghi trượng", Look = new Look { Body = "human", Model = Jx2Npcs.TK_LAOBOC, Scale = 1.25 }, Hp = 6.9, Atk = 8.1, Spd = 2.4, Range = 1.3, AtkCd = 1.1, Xp = 7, Aggro = 7, Elem = "vo" },
            ["tk_noiquan"] = new MobDef { Id = "tk_noiquan", Name = "Tổng quản nội viện", Look = new Look { Body = "human", Model = Jx2Npcs.TK_NOIQUAN, Scale = 1.15 }, Hp = 24.5, Atk = 2.6, Spd = 2.6, Range = 1.5, AtkCd = 1.2, Xp = 35, Aggro = 8, Elem = "vo", Boss = true },
            ["tk_tieuthu"] = new MobDef { Id = "tk_tieuthu", Name = "Đại tiểu thư", Look = new Look { Body = "human", Model = Jx2Npcs.TK_TIEUTHU, Scale = 1.1 }, Hp = 28.7, Atk = 2.9, Spd = 2.8, Range = 1.6, AtkCd = 1.1, Xp = 35, Aggro = 8, Elem = "vo", Boss = true },
        };
        /// <summary>Boss từng ải</summary>
        public static readonly Dictionary<int, string> BOSS = new Dictionary<int, string> { [1] = "tk_tongquan", [2] = "tk_noiquan", [3] = "tk_tieuthu" };
        public static readonly Dictionary<string, string> BOSS_SHOUT = new Dictionary<string, string>
        {
            ["tk_tongquan"] = "Kẻ nào dám vào Tàng Kiếm sơn trang náo loạn vậy?",
            ["tk_noiquan"] = "Được, để ta xem các vị có bản lĩnh gì!",
            ["tk_tieuthu"] = "Các ngươi dám làm loạn hậu viện của ta sao?",
        };
        public const string KNOCK_SHOUT = "Hự, cách sơn đả hổ! Lui!";

        /// <summary>Một chiêu boss ra khi máu xuống tới Pct %: "summon" gọi SUMMON_N Gia đinh, "knock" đánh lui, "stun", "root", "sleep" (choáng dài), "rage" (công gấp RAGE_K)</summary>
        public sealed class BossStep { public double Pct; public string Act, Shout; }
        static BossStep S(double pct, string act, string shout = null) => new BossStep { Pct = pct, Act = act, Shout = shout };
        /// <summary>Kịch bản theo mốc máu của boss ải 2, 3 (rút gọn từ BOSSINI bản cấp 80); boss ải 1 dùng hỗn loạn định kỳ và đánh lui mỗi 5% ở Game.Dungeon.cs</summary>
        public static readonly Dictionary<string, BossStep[]> BOSS_STEPS = new Dictionary<string, BossStep[]>
        {
            ["tk_noiquan"] = new[]
            {
                S(80, "summon", "Người đâu, ra đây!"), S(70, "summon"), S(60, "rage", "Đã hết ba chiêu rồi!"), S(58, "summon"), S(48, "summon"),
                S(40, "stun", "Nằm xuống cho ta!"), S(37, "summon"), S(27, "summon"), S(20, "summon"), S(10, "summon", "Người đâu, ra đây!"),
            },
            ["tk_tieuthu"] = new[]
            {
                S(98, "knock", "Cách xa ta ra một chút!"), S(94, "knock"), S(90, "knock"), S(86, "knock"), S(82, "knock"),
                S(78, "summon", "Mẹ ơi! Cứu con!"), S(70, "summon"), S(60, "summon"), S(55, "root", "Đứng yên đó!"), S(53, "summon"), S(48, "summon"),
                S(40, "summon", "Mẹ ơi! Cứu con!"), S(31, "summon"), S(30, "root"), S(20, "summon"), S(10, "summon"), S(9, "sleep", "Ta đánh mệt rồi..."),
            },
        };
    }
}
