// Lôi đài nhiều người của JX2: Quần hùng chiến (hỗn chiến đơn, 百人英雄大擂) và Đội chiến (hỗn chiến tổ đội), docs/thiet-ke/nhiem-vu-quan-hung-viec-nho.md
// mục 1, chủ dự án giao 28/12/2026. Theo server JX2 offline script/missions/bw/: bwhead.lua (hằng số dòng 119–227, PayAward dòng 1261–1338,
// GetMurderIndexTab, HaveTemaGameTitle), hundred_timer.lua, multi_death.lua, multi_mission.lua (Quần hùng chiến), team_game_timer.lua, team_death.lua
// (Đội chiến), NPC Chủ lôi đài 擂台老板.lua ở Thành Đô, Tuyền Châu (MultiMapTab, TeamMapTab chỉ có hai thành này). Bản server tắt lịch hai hoạt động
// có thưởng (IsHundredBattleState, IsTeamAwardTime đều do return 0 end; lịch và lời quy tắc còn trong comment) nên game mở lại theo đúng lịch,
// luật, thưởng đã comment đó [Đ]. Đấu thủ khác là người chơi ảo giang hồ dựng như chiến trường. Số liệu; luật ở Sim/Game.QuanHung.cs.
using System;
using LacKiem.Core;

namespace LacKiem.Data
{
    public static class QuanHung
    {
        /// <summary>Đánh trên sàn lôi đài của game (Arena.MAP, 48 × 48 ô) thay các map Bách nhân lôi đài 821–828 game chưa có [Đ]</summary>
        public const string MAP = Arena.MAP;
        /// <summary>Chủ lôi đài nhận báo danh: Thành Đô (jx300_40), Tuyền Châu (jx100_17); Dương Châu, Tương Dương server không mở (擂台老板.lua dòng 25–31)</summary>
        public static readonly string[] SIGNUP = { "jx300_40", "jx100_17" };
        public static bool IsSignup(string npcId) => Array.IndexOf(SIGNUP, npcId) >= 0;

        /* ---------- Quần hùng chiến ---------- */
        /// <summary>Trận 1 (GAME_TYPE 1): miễn phí, cấp 60 và đã vào phái (JoinConditionCheck(2)); trận 2 (GAME_TYPE 2) nộp HUNDRED_MONEY 2 vàng, cấp 10 [Đ]</summary>
        public const double LVL_1 = 60, LVL_2 = 10, FEE_2 = 2;
        /// <summary>Trận 2: mỗi lần hạ người được 1 vàng (multi_death.lua Earn(10000)); người thắng chia BONUS_RATE tổng phí vào trận</summary>
        public const double KILL_VANG_2 = 1, BONUS_RATE = 0.4;
        /// <summary>Server tối đa MAX_MULTIMAP_FIGTHER_NUM 100 đấu thủ; game dựng BOTS người chơi ảo cùng vào với người chơi [Đ, giữ nhịp khung hình như chiến trường]</summary>
        public const int MAX = 100, BOTS = 29;
        /// <summary>Cấp người chơi ảo so với người chơi (như phe địch chiến trường); không dưới LVL_2</summary>
        public const double LV_LO = -2, LV_HI = 2;
        /// <summary>Chuẩn bị, giao chiến (giây): server 10 phút báo danh (HUNDRED_READY_TIME 30 nhịp 20 giây), 15 phút đấu (HUNDRED_GAME_TIME); chuẩn bị rút còn 1 phút [Đ]</summary>
        public const double READY = 60, FIGHT = 15 * 60;
        /// <summary>Giờ mở (MapPreparingTalk, comment của IsHundredBattleState): trận 1 báo danh lúc 11:00, 17:00, 21:00, trận 2 lúc 11:30, 17:30, 21:30</summary>
        public static readonly int[] HOURS = { 11, 17, 21 };

        /* ---------- Đội chiến ---------- */
        /// <summary>Đội từ DC_MIN người, mọi người cấp 60 và đã vào phái (HaveTemaGameTitle); trận 2 đội trưởng nộp TEAM_GAME_MONEY 10 vàng</summary>
        public const int DC_MIN = 2; public const double DC_LVL = 60, DC_FEE_2 = 10;
        /// <summary>Đội thắng trận 2: đội trưởng nhận DC_BONUS_RATE tổng phí (TEAM_BONUS_RATE)</summary>
        public const double DC_BONUS_RATE = 0.9;
        /// <summary>Server tối đa MAX_TEAM_NUM 10 đội; game dựng DC_BOT_TEAMS đội người chơi ảo, mỗi đội cùng số người với đội người chơi [Đ]</summary>
        public const int DC_TEAMS = 10, DC_BOT_TEAMS = 5;
        /// <summary>Giờ mở (comment của IsTeamAwardTime, GameRule_1): trận 1 lúc 12:00, 18:00, 23:00, trận 2 lúc 12:30, 18:30, 23:30</summary>
        public static readonly int[] DC_HOURS = { 12, 18, 23 };

        /* ---------- Thưởng PayAward (mỗi loại chỉ lần nhận đầu trong ngày) ---------- */
        /// <summary>Danh vọng, vàng của Quần hùng chiến trận 1 cho cả người thắng và người thua (ModifyReputation(10,0), Earn(50000))</summary>
        public const double FAME = 10, VANG = 5;
        /// <summary>Thua (PayAward 1): 25.000 kinh nghiệm, 5% một Cây Bát Nhã nhỏ; thắng (PayAward 2): 50.000 kinh nghiệm hay 20% là 150.000, 20% một Cây Bát Nhã nhỏ</summary>
        public const double XP_LOSE = 25000, P_BN_LOSE = 0.05, XP_WIN = 50000, XP_WIN_BIG = 150000, P_WIN_BIG = 0.2, P_BN_WIN = 0.2;
        /// <summary>Đội chiến trận 1 thua (PayAward 3): 40.000 kinh nghiệm, 10 danh vọng, 10% một Cây Bát Nhã</summary>
        public const double DC_XP_LOSE = 40000, DC_P_MAM_LOSE = 0.1;
        /// <summary>Đội chiến trận 1 thắng (PayAward 4): 80.000 kinh nghiệm, 10 danh vọng; 30% thêm 300.000; 20% 3 Thiên thạch; 20% một Cây Bát Nhã; 10% thêm 500.000</summary>
        public const double DC_XP_WIN = 80000, DC_P_BIG = 0.3, DC_XP_BIG = 300000, DC_P_TT = 0.2, DC_TT_N = 3, DC_P_MAM_WIN = 0.2, DC_P_HUGE = 0.1, DC_XP_HUGE = 500000;
        /// <summary>Cây Bát Nhã nhỏ 2/0/504, Cây Bát Nhã 2/0/398, Thiên thạch 2/2/8 (hạt trồng cây, đá của game)</summary>
        public const string BAT_NHA_NHO = "hat_bo_de_binh_dan", BAT_NHA = "hat_bo_de_vang", THIEN_THACH = "thien_thach";
        /// <summary>Khóa c.Mats: ngày (Economy.DayOf) đã nhận PayAward Quần hùng chiến (biến 1153), Đội chiến (biến 1154); không đổi hình dạng save</summary>
        public const string K_DAY = "qhc_ngay", K_DC_DAY = "dc_ngay";

        /* ---------- Người chơi ảo trong trận (bot đánh nhau) ---------- */
        /// <summary>Cân nhắc lại mục tiêu mỗi PICK giây; tối đa GANG người chơi ảo cùng nhắm người chơi và đội người chơi, trừ kẻ đứng trong NEAR ô [Đ]</summary>
        public const double PICK = 1.5, NEAR = 3; public const int GANG = 3;

        /// <summary>Phút trong ngày (giờ Việt Nam)</summary>
        static double Min(double epochMs) => ThienMonTran.MinuteOf(epochMs);
        /// <summary>Trận (1 hay 2) đang mở báo danh lúc này của Quần hùng chiến (team false) hay Đội chiến (team true); 0 là chưa tới giờ. Mỗi trận mở nửa giờ từ giờ báo danh [Đ]</summary>
        public static int RoundAt(double epochMs, bool team)
        {
            double m = Min(epochMs);
            foreach (int h in team ? DC_HOURS : HOURS)
            {
                double d = m - h * 60;
                if (d >= 0 && d < 30) return 1;
                if (d >= 30 && d < 60) return 2;
            }
            return 0;
        }
        /// <summary>Giây tới lúc mở trận kế tiếp (0 nếu đang mở)</summary>
        public static double SecToOpen(double epochMs, bool team)
        {
            if (RoundAt(epochMs, team) > 0) return 0; double m = Min(epochMs), best = double.MaxValue;
            foreach (int h in team ? DC_HOURS : HOURS) { double d = h * 60 - m; if (d <= 0) d += 1440; if (d < best) best = d; }
            double sec = (epochMs / 1000) % 60; return best * 60 - (sec < 0 ? sec + 60 : sec);
        }
        /// <summary>Chữ giờ mở cho thẻ, hội thoại</summary>
        public static string HoursText(bool team)
        {
            var hs = team ? DC_HOURS : HOURS; var s = "";
            for (int i = 0; i < hs.Length; i++) s += (i == 0 ? "" : i == hs.Length - 1 ? " và " : ", ") + hs[i].ToString("00") + ":00";
            return s;
        }
        public static string Name(bool team) => team ? "Đội chiến" : "Quần hùng chiến";
    }
}
