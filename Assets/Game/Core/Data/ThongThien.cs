// Hồn Đoạn Thông Thiên Đỉnh (魂断通天顶, mission 58, map 6019 Thông Thiên Huyễn Cảnh) theo server JX2 (docs/thiet-ke/thong-thien-thai-hu.md).
// Nguồn: settings/static_script/missions/hunduantongtianding/ (head.lua: NPC, tọa độ, Thiên thần hạ phàm, rương; mission.lua: các pha;
// ttd_award.lua: thưởng; qrs_npc.lua: điều kiện vào, nhiệm vụ ngày và tuần; wrd_npc.lua: Ngô Nhân Đạo), mission_task/ttd_wjz_task.lua và
// gtask_main.txt (nhiệm vụ 83, 84). Tọa độ và mẫu NPC ở ThongThienGen.cs, bảng lật bài ở ThongThienCardsGen.cs.
namespace LacKiem.Data
{
    public static class ThongThien
    {
        public const string ID = "ttd", NAME = "Hồn Đoạn Thông Thiên Đỉnh", ROLE = "ttd", NPC_ID = "jx500_ttd";
        /// <summary>Vào (qrs_check): đội trưởng mở, đội từ 5 người thuộc 5 lưu phái, ai cũng cấp 80 và đã vào lưu phái. Không vé, không giới hạn lượt</summary>
        public const double ENTER_LVL = 80; public const int PARTY_MIN = 5, ROUTES = 5;
        /// <summary>
        /// Nhịp (firePhases, stageFight*): cả phó bản 150 phút; bước chuẩn bị 15 phút (trước ải 7 là 25 phút), quá giờ thì đóng; mỗi ải đánh 5 phút,
        /// hết giờ hay cả đội gục là thua và về bước chuẩn bị của ải đó; kết cục sau ải 7, ải ẩn 10 phút
        /// </summary>
        public const double MISSION = 150 * 60, PREP = 15 * 60, PREP7 = 25 * 60, FIGHT = 5 * 60, END = 10 * 60;
        /// <summary>Đứng trong chừng này ô mới nói với NPC, mở rương được</summary>
        public const double NEAR = 3;
        /// <summary>Ải cuối thường và ải ẩn (stageFight8, kết cục hài kịch)</summary>
        public const int LAST = 7, HIDDEN = 8;
        public static readonly string[] STAGE_NAME = { "", "Huyết Chiến Sơn Môn", "Hiệp Lộ Tương Phùng", "Như Mộng Nhược Tiên", "Huyết Nhục Khổi Lỗi", "Thần Lư Luyện Ma", "Sinh Tử Tương Y", "Thông Thiên Lão Tổ", "Thông Thiên Lão Tổ, ải ẩn" };
        /// <summary>Kinh nghiệm JX2 qua ải (_t_fix_award_stage), quy theo cấp như Boss thế giới (WorldBoss.Xp); ải 7, 8 trao ở kết cục</summary>
        public static readonly double[] STAGE_XP = { 0, 500000, 600000, 700000, 800000, 900000, 1000000, 1100000, 1200000 };

        /* ---------- Thông Thiên Lệnh (2/1/30409) ---------- */
        public const string TTL = "thong_thien_lenh";
        /// <summary>Giá Ngự Các: server không ghi giá, cùng giá Thiên Kiêu Lệnh 20 xu một lệnh [Đ]</summary>
        public const double TTL_XU = 20;
        /// <summary>Mở ải bằng hình thức gian lận 2 lệnh (tRealGod.nNeedNum), mỗi lá trả phí 2 lệnh (t_cost), quay lại trận ở Ngô Nhân Đạo 1 lệnh</summary>
        public const double GOD_TTL = 2, PAID_TTL = 2, BACK_TTL = 1;
        /// <summary>Lật bài (MA_Mission_OpenUI): mỗi người một lá miễn phí, thêm tối đa 8 lá trả phí</summary>
        public const int PAID_MAX = 8;
        /// <summary>Thiên thần hạ phàm 5 phút (tRealGod): sinh lực tối đa +400% (quy ra giảm 80% sát thương nhận như Lương Sơn [Đ]), miễn trạng thái, công +300%, phòng +1500</summary>
        public const double GOD_T = 5 * 60, GOD_HP = 4, GOD_ATK = 3, GOD_DEF = 1500;

        /* ---------- Bộ đếm chắc ra (task 3080 word 2, _t_special_award) ---------- */
        /// <summary>
        /// Mỗi lá trả phí +2, mở ải gian lận +2, quay lại trận +1. Lá trả phí làm bộ đếm chạm 600 thì ra Thiên Môn Kim Lệnh và bộ đếm về 0; bộ đếm
        /// chạm 600 bằng cách khác thì giữ, và ở bước chuẩn bị ải 7 chỉ còn lối mở ải ẩn (ttd_checkConsume), vượt ải ẩn thì bộ đếm về 0
        /// </summary>
        public const double SPECIAL_MAX = 600, SPECIAL_CARD = 2; public const string K_SPECIAL = "ttd_dem";

        /* ---------- Lá miễn phí (_t_free_award_stage, _MissionAward_FreeRandAward) ---------- */
        /// <summary>Nhóm đồ 1000/10000 mọi ải; nhóm Cổ Linh Thạch 3000 ở ải 1, 4000 ở ải khác (trần 30 viên mỗi ngày chung với Vạn Kiếm Trũng); còn lại tạp vật</summary>
        public const double EQ_RATE = 1000;
        public static double DaibiRate(int st) => st <= 1 ? 3000 : 4000;
        /// <summary>Lần không ra đồ thứ 3 và thứ 5 trong phiên chơi thì lá kế tiếp chắc ra đồ, mỗi mốc một lần (t_equip_round)</summary>
        public static readonly int[] EQ_ROUND = { 3, 5 };

        /* ---------- Ải 1: Huyết Chiến Sơn Môn ---------- */
        /// <summary>Giây 60 Huyết Hầu Tiêu Dương ra đánh, Tử Vệ còn sống hóa Ma Vệ; từ giây 75 mỗi 15 giây "điểm danh" một người trong 40 ô thế giới</summary>
        public const double ST1_BOSS = 60, ST1_SKILL = 75, ST1_EVERY = 15, ST1_PICK_R = 13;
        /// <summary>Huyết Hầu Lang Quyền cấp 4 (chiêu 1566): 5 đạn, mỗi đạn 200% công của boss, bay tới chỗ người bị điểm danh sau 2 giây; vùng 2,5 ô [Đ]</summary>
        public const double ST1_DMG = 2.0 * 5, ST1_R = 2.5, ST1_DELAY = 2;
        /// <summary>Người chơi hay Thần Giáo Tinh Anh gục thì Tiêu Dương hồi 10% sinh lực tối đa (bossRestore)</summary>
        public const double ST1_HEAL = 0.1;

        /* ---------- Ải 2: Hiệp Lộ Tương Phùng ---------- */
        /// <summary>Phá Quân mỗi lần mất 10% sinh lực tối đa thì vô địch 6 giây (chiêu 673 cấp 2)</summary>
        public const double ST2_PQ_STEP = 0.1, ST2_PQ_INV = 6;
        /// <summary>Tham Lang dưới 50% sinh lực mỗi giây đánh hút máu (chiêu 614 cấp 20: 100% công, hồi bằng sát thương gây ra)</summary>
        public const double ST2_TL_AT = 0.5;
        /// <summary>Thất Sát nhảy tới một trong bốn chỗ mỗi 30 giây từ giây 10</summary>
        public const double ST2_JUMP = 30, ST2_JUMP0 = 10;
        /// <summary>Một trong ba xuống 20% sinh lực thì ba người hợp thành Sát Phá Lang, sinh lực theo trung bình phần trăm của ba (kẹp 10% tới 100%)</summary>
        public const double ST2_MERGE = 0.2;
        /// <summary>Sát Phá Lang la hét mỗi 10 giây (chiêu 1571, cấp tăng mỗi lần, tối đa 20): mất x% sinh lực mỗi giây trong 10 giây</summary>
        public const double ST2_SCREAM = 10, ST2_SCREAM_T = 10, ST2_SCREAM_R = 12;
        public static double ScreamPct(int lv) => lv >= 20 ? 0.30 : (2 + (lv - 1) * 1.0) / 100;

        /* ---------- Ải 3: Như Mộng Nhược Tiên ---------- */
        /// <summary>Mỗi 30 giây từ giây 31 Phục Mộng gọi 10 Ngạc Mộng Chi Hoa và kéo các Mộng về cạnh mình; mỗi 10 giây từ giây 30 hoa còn lại hóa Mộng</summary>
        public const double ST3_CALL = 30, ST3_CALL0 = 31, ST3_CHANGE = 10, ST3_CHANGE0 = 30;
        public static readonly string[] DREAMS = { "Tham Lam Chi Mộng", "Phẫn Nộ Chi Mộng", "Si Mê Chi Mộng" };

        /* ---------- Ải 4: Huyết Nhục Khổi Lỗi ---------- */
        /// <summary>Mỗi 35 giây từ giây 10 năm Huyết Nhục Khổi Lỗi đi về tế đàn; từ giây 35 mỗi 2 giây con nào trong 15 ô thế giới quanh tế đàn hóa Huyết Ma Khổi Lỗi</summary>
        public const double ST4_CALL = 35, ST4_CALL0 = 10, ST4_CHANGE = 2, ST4_CHANGE0 = 35, ST4_ALTAR_R = 5;
        /// <summary>Mỗi 30 giây từ giây 45 Tất Yển về tế đàn tung chiêu 1635 cấp 1: vùng sống 10 giây, mỗi giây mất 3% sinh lực tối đa; bán kính 4 ô [Đ]</summary>
        public const double ST4_AOE = 30, ST4_AOE0 = 45, ST4_AOE_T = 10, ST4_AOE_PCT = 0.03, ST4_AOE_R = 4;

        /* ---------- Ải 5: Thần Lư Luyện Ma ---------- */
        public static readonly string[] SWORDS = { "Bàn Xà", "Tử Điện", "Đoạn thủy", "Triều Dương kiếm", "Thạch Duyện kiếm", "Độ Hồn kiếm", "Hiên Viên kiếm", "Truy Tình kiếm", "Tàng Sát" };
        /// <summary>Thứ tự kích hoạt ngẫu nhiên (floyd_rm4n): giây 2 một thanh, giây 45 hai thanh, giây 90 ba thanh, giây 150 ba thanh</summary>
        public static readonly double[] ST5_WAKE_T = { 2, 45, 90, 150 }; public static readonly int[] ST5_WAKE_N = { 1, 2, 3, 3 };
        /// <summary>Nhậm Doanh Doanh bị trói, mất 610.000 sinh lực mỗi giây (sinh lực mẫu 200 triệu); chết là thua</summary>
        public const double ST5_NDD_LOSS = 610000, NDD_HP = 200000000;
        /// <summary>
        /// Mỗi 15 giây (từ giây 15) chiêu Trạng thái Ma Kiếm 1585 cấp 9 lên mọi người trong 50 ô thế giới quanh lò: công +180%, sát thương +180% trong
        /// 15 giây (lời Ngô Nhân Đạo: tăng sức công kích cho Ma Kiếm và người chơi) [suy luận]; bán kính 17 ô
        /// </summary>
        public const double ST5_BUFF = 15, ST5_BUFF0 = 15, ST5_BUFF_ATK = 1.8, ST5_BUFF_R = 17;

        /* ---------- Ải 6: Sinh Tử Tương Y ---------- */
        /// <summary>Một trưởng lão gục thì người kia phải gục trong 20 giây, không thì người gục sống lại; mỗi 15 giây từ giây 10 hai Cổ Trùng chạy chéo</summary>
        public const double ST6_REVIVE = 20, ST6_GU = 15, ST6_GU0 = 10;
        /// <summary>Cổ Trùng (50 triệu sinh lực) không nên giết: game cho không giết được, đi ngang ai trong 1,5 ô thì người đó mất 3 lần công của nó mỗi giây [Đ]</summary>
        public const double ST6_GU_R = 1.5, ST6_GU_K = 3;

        /* ---------- Ải 7 (bi kịch) và ải ẩn 8 (hài kịch) ---------- */
        /// <summary>Ải 7: Nhậm Doanh Doanh mất 2 triệu sinh lực mỗi giây; mỗi 20 giây từ giây 10 năm hoa hồng (đỏ hay hồng ngẫu nhiên) chạy về đỉnh</summary>
        public const double ST7_NDD_LOSS = 2000000, ST7_ROSE = 20, ST7_ROSE0 = 10;
        /// <summary>Hoa tới sát Nhậm Doanh Doanh (3 ô thế giới) hay tới đỉnh (2 ô thế giới): Huyết Tường Vi trừ 10 triệu, Phấn Mai Khôi hồi 10 triệu</summary>
        public const double ST7_ROSE_HIT = 10000000, ST7_ROSE_R = 1.2;
        public const string ROSE_RED = "Ác Độc Chi Huyết Tường Vi", ROSE_PINK = "Ái Hộ Chi Phấn Mai Khôi";
        /// <summary>Ải ẩn: Thông Thiên Lão Tổ xuống 10% sinh lực là thắng</summary>
        public const double ST8_WIN = 0.1;

        /* ---------- Nhiệm vụ ngày, tuần của Nhậm Doanh Doanh (gtask 83, 84) ---------- */
        /// <summary>
        /// (việc, số lần, kinh nghiệm JX2, Cổ Linh Thạch, Cổ Linh Ngọc, theo tuần): 83 "Vượt Thông Thiên Huyễn Cảnh 1 lần" (30139, 30143), 84 "4 lần"
        /// (30141, 30145). Hai việc lật bài thu phí 87, 88 dùng chung bộ đếm với Vạn Kiếm Trũng (ttd_DailyWeeklyTask(2)), nhận ở Hắc Tổng Quản
        /// </summary>
        public static readonly (string Task, int Times, double Xp, double CoLinh, double Ngoc, bool Weekly)[] TASKS =
        {
            ("Vượt Thông Thiên Huyễn Cảnh 1 lần (ngày)", 1, 4000000, 4, 0, false),
            ("Vượt Thông Thiên Huyễn Cảnh 4 lần (tuần)", 4, 12000000, 0, 2, true),
        };
        /// <summary>Cấp nhận việc (gtask_condition 30138)</summary>
        public const double TASK_LVL = 80;

        /* ---------- Lời thoại (chữ server) ---------- */
        public const string SAY_NPC = "Thánh Nữ Nhật Nguyệt Thần Giáo Nhậm Doanh Doanh, ái nữ Nhậm Ngã Hành. Hôm nay tụ tập các vị đồng đạo võ lâm cùng xông lên Thông Thiên Huyễn Cảnh. Bảo vật Cổ Luyện Thể Sĩ để lại trên đỉnh tại hạ không lấy một xu, chỉ mong tìm được cha.";
        public const string SAY_COND = "Chuyến đi Thông Thiên Đỉnh thập tử nhất sinh, các vị nhớ cẩn thận: phải tổ đội 5 tới 8 người, đủ 5 hệ phái, ai cũng từ cấp 80.";
        public const string SAY_CHEST = "Mở Bảo Rương Thông Thiên mới có thể vào ải tiếp theo.";
        public const string SAY_WRD = "Vượt ải thất bại có thể khiêu chiến lại, không cần thoát ra đăng nhập lại.";
        /// <summary>Lời Ngô Nhân Đạo theo ải (tAllDialog), hiện ở khu hồi sinh</summary>
        public static readonly string[] HINT =
        {
            "Mang đầy đủ vật phẩm đến đây, nếu không các hạ phải tìm tại hạ lần nữa.",
            "Trước khi Tiêu Dương xuất hiện hãy giết Thông Thiên Tử Vệ để giảm bớt áp lực. Mục tiêu Tiêu Dương giết sẽ giúp hắn hồi 10% sinh lực.",
            "Mỗi lần Phá Quân mất 10% sinh lực sẽ vô địch một lúc. Tham Lang hung dữ nhưng chậm. Tiếng la hét của Sát Phá Lang mạnh dần theo thời gian.",
            "Ngạc Mộng Chi Hoa do Phục Mộng gọi luôn mọc ở chỗ cố định, hãy phá trước khi chúng hóa Mộng.",
            "Khổi Lỗi đi tới Tế Đàn sẽ hóa mạnh khác thường. Tránh xa vùng Tất Yển phóng thích.",
            "Đánh bại tất cả Ma Kiếm trước lúc Nhậm Doanh Doanh không trụ nổi.",
            "Hắc Trưởng Lão ngoại phòng thấp, Bạch Trưởng Lão nội phòng thấp. Giết một người thì người còn lại phải gục trong 20 giây. Đừng đứng gần Cổ Trùng.",
            "Đừng bỏ qua Huyết Tường Vi nhưng phải giữ Phấn Mai Khôi. Không có Phấn Mai Khôi chữa trị thì phải đánh bại Tà Nhậm Ngã Hành trong 100 giây.",
            "Các hạ có 3 cao thủ xuất chúng hỗ trợ mà còn thất bại thì thật đáng tiếc.",
        };
    }
}
