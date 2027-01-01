// Chiến trường Thiên Môn Trận (mission 54, bản đồ 6006) theo server JX2 gốc: script/missions/tianmenzhen/tmz_head.lua (hằng số, chỗ đứng,
// bảng thưởng), mission/timer.lua (mỗi 15 giây cộng điểm theo trận nhãn, 500 điểm hiện Đại trận kỳ, 1.000 điểm thắng, hết 40 phút hòa),
// npc_death.lua (phá trận nhãn +5, đoạt Đại trận kỳ phe địch +200), tmz_npc.lua (Quách Quân Bằng: điều kiện báo danh, bước 136 tới 138 của
// chuỗi 1401, tmz_confirm_award), tmz_functions.lua (độ tích cực), tmz_trap.lua (ra tiền tuyến từ hậu doanh). Tài liệu:
// docs/thiet-ke/nhiem-vu-thien-mon-tran-chien.md. Trận dựng trên khung chiến trường Nhạn Môn Quan của game (Game.ChienTruong*.cs): phe người
// chơi và bot giang hồ, bộ não PK chung; chỗ nào game làm khác server ghi [Đ] trong tài liệu.
using System;
using LacKiem.Core;

namespace LacKiem.Data
{
    public static class ThienMonTran
    {
        /// <summary>Bản đồ Thiên Môn Trận gốc (MAP_ID = 6006, lưới 306 ô)</summary>
        public const string MAP = "jx6006";
        /// <summary>Cấp vào trận (PLAY_NEED_LV) và phải đã vào phái (gf_CheckPlayerRoute)</summary>
        public const double LVL = 70;
        /// <summary>Số trận mỗi ngày (TMZ_DAILY_JOIN_LIMIT, TMZ_DAILY_AWARD_LIMIT), đếm trong Char.Mats bằng K_DAY, K_N theo giờ Việt Nam</summary>
        public const int DAILY = 4;
        public const string K_DAY = "tmt_ngay", K_N = "tmt_luot";
        /// <summary>Khung giờ báo danh (tmz_check_time): 11:00 tới 13:00 và 16:00 tới 18:00, giờ Việt Nam; mỗi cặp là phút đầu và phút cuối (không gồm)</summary>
        public static readonly int[] OPEN = { 11 * 60, 13 * 60, 16 * 60, 18 * 60 };
        /// <summary>Phí báo danh 3 vàng (Pay(30000), GetCash() &lt; 30000), quy sang Đồng như cửa hàng NPC (TrangBiBo.Money)</summary>
        public const double FEE_VANG = 3;
        /// <summary>Điểm PK phải dưới mức này (GetPKValue() &gt;= 10 thì không nhận)</summary>
        public const double PK_MAX = 10;
        /// <summary>Chuẩn bị 1 phút (READY_TIMER_LOOP), giao chiến 40 phút (FIGHT_TIMER_LOOP); hết 40 phút là hòa bất kể điểm</summary>
        public const double READY = 60, FIGHT = 40 * 60;
        /// <summary>
        /// Mỗi phe tối đa 16 người (PLAYER_MAX_NUM), chia cân hai bên: phe người chơi gồm người chơi và 15 bot, phe kia 16 bot. Server cần đủ 12
        /// người mỗi phe mới mở (PLAYER_NEED_NUM), ở đây bot luôn đủ
        /// </summary>
        public const int ALLY_N = 15, FOE_N = 16;

        /// <summary>Hậu doanh (tPositionCamp[phe][1], chỗ hồi sinh SetTempRevPos) đổi sang ô sim bằng npc_spot.py: Quân Tống (1912, 3377), Quân Liêu (1643, 3675)</summary>
        public static readonly Pt CAMP_TONG = new Pt(143.5, 57.5), CAMP_LIEU = new Pt(148.5, 250.5);
        /// <summary>
        /// Hai lối ra tiền tuyến của mỗi phe (tPositionCamp[phe][2], tmz_trap.lua chọn ngẫu nhiên một): Tống (1855, 3435), (1831, 3335); Liêu
        /// (1703, 3618), (1725, 3737). Hậu doanh gốc là vùng tách riêng, đi bộ ra mất gần 300 ô nên ra bằng lối này như server
        /// </summary>
        public static readonly Pt[] GATE_TONG = { new Pt(143.5, 95.5), new Pt(102.5, 70.5) }, GATE_LIEU = { new Pt(153.5, 207.5), new Pt(200.5, 239.5) };
        /// <summary>Tâm bản đồ (chỗ boss bang hội (1776, 3528)), làm mốc đứng chờ khi mọi trận nhãn đã là của phe mình</summary>
        public static readonly Pt MID = new Pt(148.5, 153.5);

        /// <summary>Bốn trận nhãn (tPositionNpcEye): Sinh Môn (1840, 3622), Tử Môn (1710, 3626), Cảnh Môn (1724, 3447), Diệt Môn (1849, 3431)</summary>
        public static readonly string[] EYE_NAME = { "Sinh Môn", "Tử Môn", "Cảnh Môn", "Diệt Môn" };
        public static readonly Pt[] EYES = { new Pt(200.5, 163.5), new Pt(158.5, 207.5), new Pt(103.5, 143.5), new Pt(140.5, 96.5) };
        /// <summary>Đại trận kỳ của mỗi phe, hiện ở hậu phương phe đó khi một phe đạt FLAG_AT điểm (tPositionNpcFlag): Tống (1820, 3347), Liêu (1737, 3726)</summary>
        public static readonly Pt FLAG_TONG = new Pt(102.5, 78.5), FLAG_LIEU = new Pt(201.5, 232.5);

        /// <summary>Phá trận nhãn được 5 điểm (BROKEN_EYE_POINT); mỗi PT_TICK giây mỗi trận nhãn của phe cộng EYE_TICK điểm (timer.lua nEye × 5)</summary>
        public const double EYE_PT = 5, EYE_TICK = 5, PT_TICK = 15;
        /// <summary>Một phe đạt 500 điểm thì Đại trận kỳ hai phe hiện (APPEAR_FLAG_POINT); đoạt Đại trận kỳ phe địch được 200 điểm (BROKEN_FLAG_POINT)</summary>
        public const double FLAG_AT = 500, FLAG_PT = 200;
        /// <summary>Phe đạt 1.000 điểm thì thắng (OVER_GAME_POINT); hai phe cùng đạt trong một lượt là hòa</summary>
        public const double WIN_PT = 1000;
        /// <summary>
        /// Phá trận nhãn, đoạt kỳ: server là NPC cán cờ đánh gục thì đổi phe. Game chưa có công trình cho hai phe cùng đánh, nên quy thành giữ chỗ
        /// [Đ]: người phe mình đứng trong EYE_R ô quanh trận nhãn, không có người phe kia trong đó, đủ EYE_T giây thì chiếm; Đại trận kỳ cần
        /// FLAG_T giây trong FLAG_R ô. Có người phe kia vào thì dừng đếm, bỏ trống thì đếm lùi về 0
        /// </summary>
        public const double EYE_R = 3, EYE_T = 8, FLAG_R = 3, FLAG_T = 15;

        /// <summary>Ra khỏi hậu doanh được miễn sát thương INVINCIBLE giây (INVINCIBILITY_TIME, state_dispear)</summary>
        public const double INVINCIBLE = 5;

        /* ---------- Độ tích cực (tmz_get_active_point, hằng số TMZ_ACTIVE_* ở tmz_head.lua) ---------- */
        /// <summary>Chết từ 6 lần +1, hạ từ 3 người +2, sát thương từ 200.000 hay hồi từ 100.000 +1, hạ từ 6 quái +1, phá từ 1 trận nhãn +2, đoạt kỳ +4</summary>
        public const double ACT_DEATH_N = 6, ACT_KILL_N = 3, ACT_DMG = 200000, ACT_HEAL = 100000, ACT_PVE_N = 6, ACT_EYE_N = 1, ACT_FLAG_N = 1;
        /// <summary>Mức tích cực 1 tới 6 theo điểm: từ 9 là 6, từ 7 là 5, từ 5 là 4, từ 3 là 3, từ 1 là 2, còn lại 1</summary>
        public static int ActLevel(double pt) => pt >= 9 ? 6 : pt >= 7 ? 5 : pt >= 5 ? 4 : pt >= 3 ? 3 : pt >= 1 ? 2 : 1;
        /// <summary>Tên mức tích cực (tbAcvtiveDesc cột 2)</summary>
        public static readonly string[] ACT_NAME = { "Tầm thường", "Bình thường", "Tương đối tốt", "Dũng mãnh", "Lấy 1 chọi 10", "Lấp lánh sáng ngời" };

        /* ---------- Thưởng (tmz_confirm_award); loại 0 là nhận thẳng, 1 tới 4 là dùng Quân Công Chương, Đại, Huy Hoàng, Vinh Dự (LatVat.QC) ---------- */
        /// <summary>Kinh nghiệm JX2 phần tham gia theo loại (tbNormalAward): 4, 6, 9, 12, 18 triệu</summary>
        public static readonly double[] XP_BASE = { 4000000, 6000000, 9000000, 12000000, 18000000 };
        /// <summary>Kinh nghiệm JX2 phần tích cực theo mức 1 tới 6 (tbAcvtiveWinAward, tbAcvtiveLossAward); hòa nhận như thua (chỉ PLAY_RESULT = 2 là thắng)</summary>
        public static readonly double[] XP_ACT_WIN = { 0, 6000000, 9000000, 12000000, 14400000, 18000000 }, XP_ACT_LOSE = { 0, 2000000, 3000000, 4000000, 4800000, 6000000 };
        /// <summary>Thêm ModifyExp(5.000.000) mỗi lần nhận thưởng (nCheckTMT &lt; 2 thì 1.900.000; cờ 368 chưa rõ, theo mức 5 triệu [Đ])</summary>
        public const double XP_EXTRA = 5000000;
        /// <summary>Khóa c.Mats: ngày (Economy.DayOf) đã nhận thưởng Thiên Môn Trận lần đầu; lần đầu mỗi ngày kinh nghiệm không dưới ChienTruong.XP_DAY_MIN như chiến trường Nhạn Môn (chủ dự án 28/12/2026) [Đ]</summary>
        public const string K_XP = "tmt_kn";
        /// <summary>Quân công (công trạng) theo loại (tbQuanCong_HP): phe thắng 400, 800, 2.000, 4.000, 4.800; phe thua (và hòa) 200, 400, 900, 1.800, 2.400</summary>
        public static readonly double[] MERIT_WIN = { 400, 800, 2000, 4000, 4800 }, MERIT_LOSE = { 200, 400, 900, 1800, 2400 };
        /// <summary>Huân chương anh hùng (2,1,30499) theo loại (g_tWinExtraAward2, g_tLoseExtraAward2): thắng 2 tới 6, thua 0 tới 4</summary>
        public static readonly double[] HC_WIN = { 2, 3, 4, 5, 6 }, HC_LOSE = { 0, 1, 2, 3, 4 };
        /// <summary>Chân khí Kinh mạch chỉ phe thắng nhận, theo mức tích cực 1 tới 6 (meridian_award_zhenqi.lua t_award_tianmenzhen)</summary>
        public static readonly double[] QI_WIN = { 0, 180, 240, 300, 360, 420 };
        /// <summary>
        /// Điểm tích lũy Thiên Môn mỗi trận, giữ ở Char.Mats K_MARK, đổi Tinh Khắc, Thiên Nghĩa ở Quách Quân Bằng (TrangBiBoDd.TK0, TN0). Server chỉ
        /// khai báo GIVE_AWARD_MARK = 20 và MAX_MARK = 6.000 mà không cộng ở đâu; chủ dự án chốt 01/01/2027: loại nhận thẳng thắng 80, thua và hòa 50,
        /// trần 20.000 [Đ]
        /// </summary>
        public const double MARK_WIN = 80, MARK_LOSE = 50, MARK_MAX = 20000;
        /// <summary>
        /// Điểm Thiên Môn của một trận nhận theo loại qc (LatVat.QC): điểm loại 0 nhân tỉ lệ quân công của loại so với loại 0 (MERIT_WIN, MERIT_LOSE),
        /// tức thắng ×1, 2, 5, 10, 12 và thua ×1, 2, 4,5, 9, 12 (chủ dự án chốt 01/01/2027) [Đ]
        /// </summary>
        public static double MarkOf(bool win, int qc) => win ? MARK_WIN * MERIT_WIN[qc] / MERIT_WIN[0] : MARK_LOSE * MERIT_LOSE[qc] / MERIT_LOSE[0];
        public const string K_MARK = "tmt_diem";

        /// <summary>Một món của thưởng thêm phe thắng (g_tWinExtraAward): Goods là mã món của game (khóa như server ghi), Money là đồng JX2; trúng một món theo trọng số</summary>
        public sealed class Extra { public string Name, Goods; public bool Bind; public double Money, W; }
        public static readonly Extra[] WIN_EXTRA =
        {
            new Extra { Name = "Thiết Tinh cấp 1", Goods = "thiet_tinh_cap_1", W = 2400 },
            new Extra { Name = "Thiết Tinh cấp 2", Goods = "thiet_tinh_cap_2", W = 500 },
            new Extra { Name = "Thiết Tinh cấp 3", Goods = "thiet_tinh_cap_3", W = 100 },
            new Extra { Name = "Ma Đao Thạch cấp 1", Goods = MonPhoBan.MDT_1, W = 600 },
            new Extra { Name = "Ma Đao Thạch cấp 2", Goods = MonPhoBan.MDT_2, W = 300 },
            new Extra { Name = "Ma Đao Thạch cấp 3", Goods = MonPhoBan.MDT_3, W = 100 },
            new Extra { Name = "1 vàng", Money = 10000, W = 3000 },
            new Extra { Name = "4 vàng", Money = 40000, W = 2000 },
            new Extra { Name = "10 vàng", Money = 100000, W = 900 },
            new Extra { Name = "100 vàng", Money = 1000000, W = 90 },
            new Extra { Name = "Đôn Hoàng Huyền Thiết", Goods = VanSuc.DH_HUYEN_THIET, Bind = true, W = 10 },
        };

        /// <summary>Người báo danh: Phiêu Kỵ tướng quân Quách Quân Bằng ở Tương Dương của chuỗi 1401 (server dời người báo danh về Thành Đô, Đại Lý; ở đây giữ một người [Đ])</summary>
        public const string SIGNUP = QuestsJx2ThienMonTran.QUACH;

        public static Pt CampOf(string side) => side == Points.SIDE_LIEU ? CAMP_LIEU : CAMP_TONG;
        public static Pt[] GatesOf(string side) => side == Points.SIDE_LIEU ? GATE_LIEU : GATE_TONG;
        public static Pt FlagOf(string side) => side == Points.SIDE_LIEU ? FLAG_LIEU : FLAG_TONG;
        /// <summary>Phút trong ngày giờ Việt Nam của mốc epoch (ms)</summary>
        public static double MinuteOf(double epochMs)
        {
            double m = Math.Floor((epochMs + Economy.TZ_OFFSET_H * 3600e3) / 60e3) % 1440; return m < 0 ? m + 1440 : m;
        }
        /// <summary>Đang trong khung giờ báo danh không</summary>
        public static bool IsOpen(double epochMs)
        {
            double m = MinuteOf(epochMs);
            for (int i = 0; i + 1 < OPEN.Length; i += 2) if (m >= OPEN[i] && m < OPEN[i + 1]) return true;
            return false;
        }
        /// <summary>Giây tới lúc mở khung giờ báo danh kế tiếp (0 nếu đang mở)</summary>
        public static double SecToOpen(double epochMs)
        {
            if (IsOpen(epochMs)) return 0; double m = MinuteOf(epochMs), best = double.MaxValue;
            for (int i = 0; i < OPEN.Length; i += 2) { double d = OPEN[i] - m; if (d <= 0) d += 1440; if (d < best) best = d; }
            double sec = (epochMs / 1000) % 60; return best * 60 - (sec < 0 ? sec + 60 : sec);
        }
    }
}
