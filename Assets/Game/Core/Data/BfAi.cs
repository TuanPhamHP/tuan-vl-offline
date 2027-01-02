// Số liệu lớp chiến thuật chiến trường của bộ não PK chung (docs/thiet-ke/pk-ai.md mục 5, vòng C; chủ dự án 26/12/2026: bot PK "thông minh"
// ở mọi hoạt động, chiến trường thì giữ đội hình, dồn mục tiêu yếu, che người máu thấp, giành giữ mục tiêu trận, rút về hồi máu). Mọi số do
// agent code chọn, chỉnh theo bộ đo Tools/Sim (ChienTruongRun), chờ chủ dự án duyệt.
namespace LacKiem.Data
{
    public static class BfAi
    {
        /// <summary>
        /// Chọn mục tiêu mỗi PICK giây (đang ra đòn thì giữ): điểm = −khoảng cách × DIST_K + máu đã mất × LOW_K (dồn mục tiêu yếu) + số đồng đội
        /// đang nhắm nó (tối đa FOCUS_MAX) × FOCUS_K (dồn cùng một người) + PEEL_K nếu nó đang đánh đồng đội máu dưới PEEL_HP trong PEEL_R ô (che
        /// người máu thấp) + STICK cho mục tiêu đang đánh. Kẻ địch đứng cách hậu doanh của nó dưới CAMP_GAP ô ngoài vùng hòa bình thì bỏ qua (đừng
        /// đuổi vào sát hậu doanh địch), trừ khi máu nó dưới CHASE_HP
        /// </summary>
        public const double PICK = 0.5, DIST_K = 0.12, LOW_K = 1.5, FOCUS_K = 0.35, PEEL_K = 1.0, PEEL_HP = 0.4, PEEL_R = 8, STICK = 0.4, CAMP_GAP = 3, CHASE_HP = 0.25;
        public const int FOCUS_MAX = 3;

        /// <summary>
        /// Chia lửa (chủ dự án chốt 27/12/2026): mỗi kẻ địch chỉ cần một số người dồn, tính theo máu còn lại, đủ = SPREAD_MIN + SPREAD_HP × phần
        /// máu còn (đầy máu 8 người, còn 20% máu 4 người). Bot chưa nhắm kẻ đó mà số đồng đội đang nhắm đã vượt mức đủ thì mỗi người thừa trừ
        /// SPREAD_K điểm, nên bot sau chọn kẻ khác trong tầm; bot đã nhắm thì giữ, để cả nhóm không cùng bỏ đi một lúc. Không còn kẻ nào khác trong
        /// tầm thì vẫn dồn kẻ đó
        /// </summary>
        public const double SPREAD_MIN = 3, SPREAD_HP = 5, SPREAD_K = 0.6;

        /// <summary>
        /// Chia nhóm theo mục tiêu (chủ dự án giao 27/12/2026, [Đ] số và cách chia): chỗ của bot trong đội (AllyState.Slot) lặp theo ROLES,
        /// ROLE_HOLD giữ thôn giữa trên vòng HOLD_RING ô quanh tâm thôn lệch HOLD_BACK ô về phía hậu doanh mình, mỗi người cách nhau một góc
        /// HOLD_ANG (góc vàng, không ai trùng chỗ); ROLE_BLOCK chặn đường từ thôn giữa sang hậu doanh địch, đứng thành hàng ngang cách tâm thôn
        /// BLOCK_D ô, mỗi người cách nhau BLOCK_W ô; ROLE_FLANK đánh vòng, đứng ở hai cánh cách trục thôn giữa, hậu doanh địch FLANK_W ô, lệch
        /// FLANK_F ô về phía địch. Chỗ chặn, chỗ vòng phải cách hậu doanh địch ít nhất PEACE_R + CAMP_GAP + 2 ô, không thì về giữ thôn
        /// </summary>
        public const int ROLE_HOLD = 0, ROLE_BLOCK = 1, ROLE_FLANK = 2;
        public static readonly int[] ROLES = { 0, 1, 0, 2, 0, 0, 1, 2, 0, 2 };
        public const double HOLD_ANG = 2.39996, BLOCK_D = 11, BLOCK_W = 2.5, FLANK_F = 6, FLANK_W = 12;

        /// <summary>
        /// Thiên Môn Trận (Data/ThienMonTran.cs, [Đ] cách chia): chỗ trong đội lặp theo TMT_ROLES, số là trận nhãn bắt đầu xét theo thứ tự gần nhà
        /// của phe (0 trận nhãn sát lối ra, 1 và 2 hai cánh, 3 trận nhãn sát nhà địch); trận nhãn đó đã là của phe mình thì xét cái kế tiếp.
        /// Nhóm TMT_FLAG đi đoạt Đại trận kỳ phe địch khi kỳ đã hiện
        /// </summary>
        public static readonly int[] TMT_ROLES = { 0, 1, 2, 1, 2, 0, 3, 1, 2, 3 };
        public const int TMT_FLAG = 3;

        /// <summary>Đẩy lên hậu doanh địch: dàn PUSH_COLS người một hàng ngang, các hàng và các người cách nhau PUSH_GAP ô, hàng đầu ngay ngoài dải sát hậu doanh</summary>
        public const int PUSH_COLS = 6; public const double PUSH_GAP = 2.4;

        /// <summary>Giãn cách: bot đang đứng (không ra đòn, không chạy) mà có đồng đội trong SEP_R ô thì bước ra xa người đó, không đứng chồng lên nhau</summary>
        public const double SEP_R = 1.1;

        /// <summary>
        /// Giữ thôn giữa (mục tiêu trận): không thấy địch thì cả đội tụ quanh thôn giữa (vòng HOLD_RING ô, mỗi người một chỗ theo Slot, lệch về phía
        /// hậu doanh mình HOLD_BACK ô); đếm người còn sống trong HOLD_R ô quanh thôn giữa, phe mình từ HOLD_MIN người và hơn phe địch từ HOLD_PUSH
        /// người thì đẩy lên hậu doanh địch như cũ. Giữ đội hình: đi tới thôn giữa hay đẩy lên mà đã đi trước tâm đội (những người đã ra khỏi
        /// hậu doanh) quá LEASH ô thì đứng chờ người sau
        /// </summary>
        public const double HOLD_R = 9, HOLD_RING = 4, HOLD_BACK = 2, LEASH = 10;
        public const int HOLD_MIN = 5, HOLD_PUSH = 3;

        /// <summary>
        /// Không đứng chết khi không thấy địch (chủ dự án báo bot hai phe đứng AFK giữa bản đồ 28/12/2026, [Đ] số): cả phe không ai nhắm kẻ địch
        /// QUIET_PUSH giây mà ở thôn giữa trở lên có từ HOLD_MIN người thì đi tìm địch (tới chỗ đám địch ngoài hậu doanh, không còn ai thì đẩy lên sát
        /// hậu doanh địch); mọi chỗ đứng (vòng thôn giữa, hàng chặn, hai cánh, hàng đẩy lên) đi tuần một vòng nhỏ PATROL_W ô, đổi góc mỗi PATROL_T
        /// giây; chờ người sau tối đa WAIT_MAX giây. Tới cách chỗ đứng HOLD_ARRIVE ô thì dừng, nhỏ hơn hẳn PATROL_W để mỗi lần đổi góc thật sự
        /// đi một quãng (02/01/2027: trước dừng cách 0,6 ô nên mỗi lần đi tuần chỉ nhích khoảng 0,3 ô, lúc rút lui bot đứng yên hơn 16 giây)
        /// </summary>
        public const double QUIET_PUSH = 10, PATROL_T = 5, PATROL_W = 0.8, WAIT_MAX = 6, HOLD_ARRIVE = 0.3;

        /// <summary>
        /// Rút về hậu doanh hồi máu: máu dưới RETREAT_HP, hay dưới RETREAT_DRY mà hết bình (bình đã uống đủ, đang hồi); mỗi lần sống mang tối đa
        /// POTS bình như người chơi mua đủ bình đi chiến trường
        /// </summary>
        public const double RETREAT_HP = 0.2, RETREAT_DRY = 0.35;
        public const int POTS = 6;

        /* ---------------- Vai, lệnh chỉ huy, nhịp trận, bot ở xa (docs/thiet-ke/chien-truong-bot.md, chủ dự án chốt 28/12/2026) ---------------- */

        /// <summary>
        /// Vai của bot (C1, chủ dự án chốt 5 vai, bỏ treo máy): tiên phong, thủ, hỗ trợ, du kích, nhặt điểm. ROLE_SHARE là phần mỗi vai trong phe; 10%
        /// của treo máy (bản đề xuất 25, 25, 10, 15, 15, 10) chia lại cho tiên phong, thủ mỗi vai 3, du kích, nhặt điểm mỗi vai 2 [Đ]
        /// </summary>
        public const int R_VANGUARD = 0, R_GUARD = 1, R_SUPPORT = 2, R_ROGUE = 3, R_FARM = 4;
        public static readonly double[] ROLE_SHARE = { 0.28, 0.28, 0.10, 0.17, 0.17 };
        public static readonly string[] ROLE_NAME = { "Tiên phong", "Thủ", "Hỗ trợ", "Du kích", "Nhặt điểm" };
        /// <summary>Ngưỡng máu rút về hậu doanh theo vai (thay RETREAT_HP): tiên phong liều, hỗ trợ cẩn thận [Đ]</summary>
        public static readonly double[] ROLE_RETREAT = { 0.12, 0.2, 0.3, 0.2, 0.2 };
        /// <summary>
        /// Chấm mục tiêu theo vai [Đ]: ROLE_PERSON cộng khi mục tiêu là người phe kia, ROLE_NPC khi là NPC, hỏa pháo; du kích cộng ROGUE_LOW × phần
        /// máu đã mất và ROGUE_LONE khi kẻ đó không có đồng bọn trong LONE_R ô; tướng phe kia cộng GEN_K, pháo cộng CANNON_K; mục tiêu của lệnh
        /// chỉ huy (đánh tướng, dồn kẻ liên trảm, chiếm pháo) cộng ORDER_K. NPC mà cả TTK_TEAM người cùng đánh vẫn cần quá TTK_MAX giây thì không
        /// nhắm (Nguyên soái 150 triệu máu, phòng 70%), trừ khi chỉ huy ra lệnh; chỉ huy chỉ ra lệnh dồn đánh tướng khi TTK_SHARE phần lực đánh
        /// của cả phe hạ được trong TTK_MAX giây
        /// </summary>
        public static readonly double[] ROLE_PERSON = { 0.6, 0, -0.2, 0.3, -0.4 }, ROLE_NPC = { -0.5, 0.3, -0.3, -0.3, 1.2 };
        public const double ROGUE_LOW = 1.0, ROGUE_LONE = 0.6, LONE_R = 5, GEN_K = 1.0, CANNON_K = 0.4, ORDER_K = 2.0, TTK_TEAM = 8, TTK_MAX = 120, TTK_SHARE = 0.5;
        /// <summary>Hỗ trợ đứng sau tâm đội SUPPORT_BACK ô; nhặt điểm tìm NPC trong FARM_R ô, đứng cách nó FARM_GAP ô về phía phe mình [Đ]</summary>
        public const double SUPPORT_BACK = 2, FARM_R = 70, FARM_GAP = 2.5;

        /// <summary>
        /// Lệnh chỉ huy (C3) [Đ]: mỗi loại lệnh cách nhau O_CD giây, hai lệnh cách nhau O_GAP giây (dồn đánh tướng, cuối trận là lệnh gấp); rút khi
        /// phe mình gục từ O_RUT_N người trong O_RECENT giây và nhiều hơn gấp đôi phe kia; ba phút cuối (O_LATE giây) thua thì dồn, thắng thì giữ
        /// </summary>
        public const double O_CD = 120, O_GAP = 30, O_RECENT = 15, O_LATE = 180; public const int O_RUT_N = 4;
        /// <summary>
        /// Hiệu lực của lệnh [Đ]: đợt dồn (dồn lên, dồn đánh tướng) WAVE_T giây, dồn kẻ liên trảm FOCUS_T giây, xong đợt là lúc lặng LULL giây (không
        /// đi tìm địch, đứng giữ chỗ, đi tuần); rút FALL_T giây về chỗ cách thôn giữa FALL_BACK ô phía hậu doanh mình, ai dưới FALL_HP máu thì về
        /// hậu doanh; giữ tướng GUARD_T giây khi có từ 2 kẻ địch trong GUARD_R ô quanh tướng; chiếm pháo OBJ_T giây
        /// </summary>
        public const double WAVE_T = 75, FOCUS_T = 30, LULL = 40, FALL_T = 20, FALL_BACK = 8, FALL_HP = 0.5, GUARD_T = 30, GUARD_R = 12, OBJ_T = 60;
        /// <summary>
        /// Gom quân khi hồi sinh (C3) [Đ]: bot vừa dậy ở hậu doanh chờ tới khi có GATHER_N người cùng phe đã hồi đầy trong hậu doanh, hay chờ quá
        /// GATHER_MAX giây (lệnh gom quân của chỉ huy kéo tới GATHER_RALLY giây trong RALLY_T giây)
        /// </summary>
        public const int GATHER_N = 4; public const double GATHER_MAX = 20, GATHER_RALLY = 30, RALLY_T = 30;

        /// <summary>
        /// Bot ở xa (C5) [Đ]: cách người chơi tới NEAR_R ô là gần (bộ não đủ), tới FAR_R ô là tầm trung (chọn lại mục tiêu mỗi PICK_MID giây), xa hơn
        /// thì giản lược: mỗi FAR_STEP giây đánh kẻ địch gần nhất trong FAR_ENGAGE ô bằng lực tay × hệ số đòn trung bình của bộ chiêu trừ phòng,
        /// nhân FAR_DPS đòn mỗi giây, gieo trong FAR_ROLL. Số chỉnh theo bộ đo cho số mạng mỗi phút ở xa gần bằng ở gần
        /// </summary>
        public const double NEAR_R = 22, FAR_R = 40, PICK_MID = 1, FAR_STEP = 1, FAR_ENGAGE = 6, FAR_DPS = 1.2;
        /// <summary>Kế giữ chỗ tính lại mỗi HOLD_RECALC giây; đi tới chỗ cách hơn GO_NEAR ô thì theo đường đã tìm, tìm lại mỗi GO_REPATH giây [Đ]</summary>
        public const double HOLD_RECALC = 0.5, GO_NEAR = 12, GO_REPATH = 2;
        /// <summary>Bot ở xa chạy việc mỗi nhịp của bộ não (hồi chiêu, máu, bình, khinh công) gộp mỗi FAR_UPKEEP giây [Đ]</summary>
        public const double FAR_UPKEEP = 0.25;
        public static readonly double[] FAR_ROLL = { 0.6, 1.4 };
    }
}
