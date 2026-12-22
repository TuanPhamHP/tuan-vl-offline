// Tàng Kiếm Sơn Trang (藏剑山庄) theo script server JX2 (báo cáo phó bản 22/12/2026; chủ dự án chốt làm từ ải 1). Điểm quái từng ải ở
// TangKiemGen.cs (sinh từ cangjian_spawner.txt); luật chạy ở Sim/Game.Dungeon.cs. Đội 5 người trở lên, 5 hệ phái, cấp 50, mỗi ải 30 phút.
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public static class TangKiem
    {
        /// <summary>Vai NPC Sứ giả Tàng Kiếm (5 thành, Tools/Jx2Gen/jx2link.py) và lời giới thiệu</summary>
        public const string ROLE = "tangkiem", NAME = "Tàng Kiếm Sơn Trang";
        public const string NPC_SAY = "Tàng Kiếm Sơn Trang bảy ải, ải nào cũng có cao thủ canh giữ. Đội từ năm người, đủ năm hệ phái, ai cũng từ cấp 50 thì ta đưa vào.";
        /// <summary>Điều kiện vào (TKH GS_EnterCheck): tối thiểu số người, số hệ phái khác nhau (không tính Tân Thủ), cấp mỗi người</summary>
        public const int MIN_PARTY = 5, MIN_SECTS = 5;
        public const double MIN_LVL = 50;
        /// <summary>Một chu kỳ timer 14 giây; mỗi ải 128 chu kỳ (khoảng 30 phút), hết giờ là cả đội về thành</summary>
        public const double CYCLE = 14, STAGE_CYCLES = 128;
        /// <summary>Qua ải xong còn chừng này giây rồi tự đưa cả đội về thành (ải sau chưa mở)</summary>
        public const double DONE_WAIT = 45;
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
        /// <summary>Thưởng qua ải: kinh nghiệm bằng chừng này lần kinh nghiệm một quái cùng cấp [quy đổi, JX2 ghi điểm theo cấp/10]</summary>
        public static readonly Dictionary<int, double> STAGE_XP = new Dictionary<int, double> { [1] = 60 };
        /// <summary>Đồ quý của boss ải 1 (Tổng Quản khố: quần): tỉ lệ rơi theo cấp quái 50..70, 80, 90</summary>
        public static double BossGoodP(double lvl) => lvl >= 90 ? 0.016 : lvl >= 80 ? 0.012 : 0.01;

        /// <summary>Quái của các ải; cấp lấy theo cấp cao nhất trong đội làm tròn xuống chục, không dưới 50</summary>
        public static readonly Dictionary<string, MobDef> MOBS = new Dictionary<string, MobDef>
        {
            ["tk_cho"] = new MobDef { Id = "tk_cho", Name = "Chó canh", Look = new Look { Body = "beast", Model = Jx2Npcs.TK_CHO, Scale = 0.85 }, Hp = 1, Atk = 1, Spd = 3, Range = 1.2, AtkCd = 1.1, Xp = 1, Aggro = 5, Elem = "vo" },
            ["tk_giadinh"] = new MobDef { Id = "tk_giadinh", Name = "Gia đinh", Look = new Look { Body = "human", Model = Jx2Npcs.TK_GIADINH, Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 5, Elem = "vo" },
            ["tk_giadinh_no"] = new MobDef { Id = "tk_giadinh_no", Name = "Gia đinh phẫn nộ", Look = new Look { Body = "human", Model = Jx2Npcs.TK_GIADINH, Scale = 1.25 }, Hp = 6, Atk = 6, Spd = 2.8, Range = 1.3, AtkCd = 1.1, Xp = 6, Aggro = 6, Elem = "vo" },
            ["tk_tongquan"] = new MobDef { Id = "tk_tongquan", Name = "Tổng quản ngoại viện", Look = new Look { Body = "human", Model = Jx2Npcs.TK_TONGQUAN, Scale = 1.15 }, Hp = 20, Atk = 2.5, Spd = 2.6, Range = 1.5, AtkCd = 1.2, Xp = 25, Aggro = 8, Elem = "vo", Boss = true },
        };
        /// <summary>Boss từng ải</summary>
        public static readonly Dictionary<int, string> BOSS = new Dictionary<int, string> { [1] = "tk_tongquan" };
        public static readonly Dictionary<string, string> BOSS_SHOUT = new Dictionary<string, string> { ["tk_tongquan"] = "Kẻ nào dám vào Tàng Kiếm sơn trang náo loạn vậy?" };
        public const string KNOCK_SHOUT = "Hự, cách sơn đả hổ! Lui!";
    }
}
