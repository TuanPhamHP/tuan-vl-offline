// Phó bản Lương Sơn Quần Hùng Hội (梁山, mission 55, map 6007) theo server JX2 script/missions/liangshan/ (research/luong-son/ls_rules.md;
// docs/thiet-ke/luong-son.md; ải thứ ba của chuỗi Hỏa Phụng, nguồn Hàn Tinh Thiết). Vào ở Thần Hành Thái Bảo Đới Tông (Tuyền Châu, Biện Kinh,
// Thành Đô): đội từ 2 người, ai cũng cấp 90 và đã vào lưu phái, tính cả bot; vé thường 20 tinh lực của người chơi, vé Thiên Kiêu 4 Thiên Kiêu Lệnh
// (bỏ ải 1 tới 4, sang ải 5); 32 lượt mỗi ngày. Mỗi ải chờ tối đa 10 phút, đánh tối đa 30 phút, qua ải tối đa 10 phút; quá trần hay cả đội gục là
// đóng phó bản. Tọa độ, chỉ số mẫu ở LuongSonGen.cs, thưởng ở LuongSonCardsGen.cs. Luật chạy ở Sim/Game.LuongSon*.cs.
namespace LacKiem.Data
{
    public static class LuongSon
    {
        public const string ID = "ls", NAME = "Lương Sơn";
        /// <summary>Vai của Đới Tông ở ba thành (Tools/Jx2Gen/jx2link.py, id "jx&lt;map&gt;_ls")</summary>
        public const string ROLE = "ls";
        public const int NORMAL = 1, THIEN_KIEU = 2;
        public static string ModeName(int mode) => mode == THIEN_KIEU ? "Thiên Kiêu" : "Thường";

        /* ---------- Vào (entrynpc_.lua dòng 190 tới 345, liangshan.ini) ---------- */
        public const double ENTER_LVL = 90, ENERGY = 20, TKL = 4, DAY_MAX = 32;
        public const int PARTY_MIN = 2;
        public const string K_DAY = "ls_ngay", K_N = "ls_n";
        /// <summary>Bộ đếm Thiên Kiêu Lệnh đã tiêu ở Lương Sơn (task 2689 VET_MS_TASKID_JUYILING): vào Thiên Kiêu +4, mỗi boss Tụ Nghĩa +1, mỗi Rương Bạc +2</summary>
        public const string K_JUYI = "ls_tu_nghia";
        public const double JUYI_ENTER = 4, JUYI_BOSS = 1, JUYI_YIN = 2, JUYI_HIGH = 100;

        /* ---------- Nhịp (stagebase.lua) ---------- */
        public const double WAIT_MAX = 600, FIGHT_MAX = 1800, PASS_MAX = 600, WAVE_GAP = 30, WAVE_LIFE = 60;
        public static readonly string[] STAGE_NAME = { "", "Thủy Bách Đình", "Khoái Hoạt Lâm", "Khoái Mã Đạo", "Hắc Phong Trại", "Hắc Phong Trại", "Tụ Nghĩa Đường", "Oẳn tù tì", "Khiêu chiến hiệp sĩ" };
        public const int HIDE_RPS = 7, HIDE_KNIGHT = 8;
        /// <summary>Khi chuyển sang ải 2, 3, 4: random(100) &lt; 10 (9%) thì thay bằng một trong hai ải ẩn</summary>
        public const double HIDE_P = 0.09;
        /// <summary>Chỉ số điểm trong LuongSonGen.POS của ải (theo tRulePoses, đếm từ 0)</summary>
        public const int P_BOSS = 9, P_WAIT1 = 10, P_WAIT2 = 11, P_PASS = 12;
        /// <summary>Đợt quái mỗi 30 giây: các điểm POS (đếm từ 1) và số con mỗi điểm theo ải; ải 3 không có</summary>
        public static readonly int[][] WAVE_POS = { null, new[] { 2, 4, 6, 8 }, new[] { 7, 8, 9 }, null, new[] { 1, 3, 7, 9 } };
        public static readonly int[] WAVE_N = { 0, 5, 8, 0, 6 };
        /// <summary>Hộ vệ lệch ±3 ô thế giới quanh boss (ô sim chừng một phần ba)</summary>
        public const double GUARD_OFF = 1;

        /* ---------- Chọn boss (tmission.lua dòng 54 tới 98; BossRate, BossStep của liangshan.ini) ---------- */
        /// <summary>Trọng số năm nhóm: BossRate[1] ải 1 tới 5; [2] Tụ Nghĩa khi bộ đếm từ 100; [3] Tụ Nghĩa khi dưới 100</summary>
        public static readonly double[][] BOSS_RATE = { null, new double[] { 0, 0, 0, 15, 85 }, new double[] { 3, 15, 100, 600, 282 }, new double[] { 0, 15, 100, 600, 285 } };

        /* ---------- Ải 1: Thủy Bách Đình ---------- */
        /// <summary>Rương hiệu ứng ở POS 1, 3, 5, 7, 9, mỗi 30 giây, sống 30 giây; đánh vỡ thì người trong 10 ô thế giới nhận trạng thái 15 giây</summary>
        public static readonly int[] BUFF_POS = { 1, 3, 5, 7, 9 };
        public const double BUFF_LIFE = 30, BUFF_R = 10.0 / 3, BUFF_T = 15;
        /// <summary>Vàng tăng công 200%; bạc tăng phòng ngoại, nội 50%; đồng hồi nội lực; thiết hồi sinh lực</summary>
        public static readonly string[] BUFF_NAME = { "Rương vàng", "Rương bạc", "Rương đồng", "Rương thiết" };
        public const double BUFF_ATK = 2, BUFF_DEF = 0.5;

        /* ---------- Ải 2: Khoái Hoạt Lâm ---------- */
        /// <summary>Trợ thủ Lỗ Tuần Nghĩa gọi (đứng ở POS 5): Hổ Vương, Thạch Ma, Tiên Nữ, Thi Vương; sống 30 giây, hồi 30 giây; vòng sáng bán kính 13 ô thế giới</summary>
        public static readonly string[] HELPER_NAME = { "Hổ Vương", "Thạch Ma", "Tiên Nữ", "Thi Vương" };
        public static readonly string[] HELPER_SAY = { "tăng công ngoại, nội 200%", "làm chậm kẻ địch 99%", "hồi sinh lực, nội lực", "giảm 75% công của kẻ địch" };
        public const double HELPER_LIFE = 30, HELPER_CD = 30, HELPER_R = 13.0 / 3, HELPER_ATK = 2, HELPER_SLOW = 0.99, HELPER_WEAK = 0.75, HELPER_HEAL = 0.05;
        public const int HELPER_POS = 5;

        /* ---------- Ải 3: Khoái Mã Đạo ---------- */
        /// <summary>Săn 180 giây: mỗi 30 giây 9 điểm × 5 thú, sống 60 giây; mỗi con +1 điểm đội; đối thủ mỗi 15 giây + random(17, 22)</summary>
        public const double HUNT_T = 180, HUNT_GAP = 30, HUNT_LIFE = 60, RIVAL_GAP = 15; public const int HUNT_N = 5, RIVAL_MIN = 17, RIVAL_MAX = 22;
        /// <summary>Đội từ bằng trở lên thì học tạm Khí Ngưng Thần Công (1424): 20.000 sát thương, tầm 600 điểm bản đồ, nhịp 18 khung</summary>
        public const double QI_DMG = 20000, QI_R = 600.0 / 32 / 3, QI_CD = 1;

        /* ---------- Ải 4: Hắc Phong Trại ---------- */
        /// <summary>Bốn công tắc (điểm 13 tới 16 của ải 4), dựng lại mỗi 30 giây, sống 60 giây; bật thì bốn cơ quan cùng loại hiện ở POS 2, 4, 6, 8 tới lần làm mới</summary>
        public static readonly int[] MACHINE_POS = { 2, 4, 6, 8 };
        public static readonly string[] MACHINE_NAME = { "Quân lôi", "Diệm dương", "Lãnh sương", "Tật phong" };
        /// <summary>Chiêu cơ quan lên kẻ địch (1423, 1421, 1420, 1422): phần sinh lực tối đa mất mỗi đòn (boss nhận Skills.BOSS_HPP), mỗi 2 giây, tầm 8 ô</summary>
        public static readonly double[] MACHINE_HPP = { 0.10, 0.25, 0.30, 0.35 };
        public const double MACHINE_GAP = 2, MACHINE_R = 8, SWITCH_LIFE = 60, SWITCH_R = 2.5;

        /* ---------- Ải 5 (Thiên Kiêu) ---------- */
        /// <summary>Thiên thần hạ phàm 60 phút: công +700%, sinh lực tối đa +300%, miễn trạng thái; mỗi 30 giây hồi sinh, hồi đầy, vô địch 10 giây</summary>
        public const double GOD_T = 3600, GOD_ATK = 7, GOD_HP = 3, GOD_REVIVE = 30, GOD_INV = 10;

        /* ---------- Ải 6: Tụ Nghĩa Đường ---------- */
        /// <summary>Mỗi lần tiếp nhận khiêu chiến tốn 1 Thiên Kiêu Lệnh, tối đa 4 boss</summary>
        public const double ST6_TKL = 1; public const int ST6_MAX = 4;

        /* ---------- Ải ẩn ---------- */
        /// <summary>Oẳn tù tì: 5 phút, mỗi người tới 2 thắng hay 2 thua; đội 1-4 người cần 1 người thắng, 5-8 cần 2</summary>
        public const double RPS_T = 300; public const int RPS_WIN = 2;
        public static readonly string[] RPS_NAME = { "Búa", "Kéo", "Bao" };
        /// <summary>Khiêu chiến hiệp sĩ: 4 hiệp sĩ ở POS 2, 4, 6, 8, Bang chúng 15 con mỗi điểm ở POS 1, 3, 5, 7 mỗi 30 giây; sống sót 3 phút</summary>
        public const double KNIGHT_T = 180; public const int KNIGHT_WAVE = 15;
        public static readonly int[] KNIGHT_POS = { 2, 4, 6, 8 }, KNIGHT_WAVE_POS = { 1, 3, 5, 7 };

        /* ---------- Thưởng ---------- */
        /// <summary>Kinh nghiệm JX2 qua ải 1 tới 4 (cũng là boss 1 tới 4 ải 5); boss 1 tới 3 Tụ Nghĩa 4.000.000, boss 4 4.500.000 (T_LS_AWARD_EXP_STAGE)</summary>
        public static readonly double[] XP = { 0, 2000000, 2500000, 3000000, 3500000 };
        public const double XP_TN = 4000000, XP_TN_LAST = 4500000;
        /// <summary>Rương Bạc tốn 2 Thiên Kiêu Lệnh (OPEN_BOX_NEED); lá trả phí Kim Rương 1 Thiên Kiêu Lệnh (csm_1_tianjiaoling)</summary>
        public const double YIN_TKL = 2, PAID_TKL = 1; public const int YIN_N = 4, CARDS = 8;
        public static readonly string[] HAOHAN = { null, "LS_haohanA", "LS_haohanB", "LS_haohanC", "LS_haohanD", "LS_haohanE" };

        /* ---------- Nhiệm vụ ngày (daily_tasks.lua) ---------- */
        public static readonly string[] TASK_NAME = { "Khiêu chiến sơ diễn", "Khiêu chiến trung dũng", "Khiêu chiến đoạt quân" };
        public static readonly string[] TASK_SAY = { "Vượt qua ải Hắc Phong Trại.", "Hạ boss thứ tư ở Tụ Nghĩa Đường.", "Hạ vị hảo hán được chỉ định." };
        /// <summary>Thưởng cố định: 3, 4, 6 triệu kinh nghiệm JX2 và 1 Huân chương anh hùng; thêm một món rút ở bảng tự do LS_daily1..3</summary>
        public static readonly double[] TASK_XP = { 3000000, 4000000, 6000000 };
        public const string K_TASK = "ls_nv";

        /* ---------- Lời (string_liangshan.lua) ---------- */
        public const string SAY_DT = "Lương Sơn hảo hán tụ nghĩa, các vị anh hùng muốn khiêu chiến thì cứ tới. Số lưu phái trong tổ đội càng nhiều giải thưởng càng tốt.";
        public const string SAY_ACCEPT = "Ta chấp nhận khiêu chiến";
        public const string SAY_NEXT = "Tiến vào cửa ải tiếp theo";
    }
}
