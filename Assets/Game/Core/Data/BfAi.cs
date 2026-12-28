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
        /// giây; chờ người sau tối đa WAIT_MAX giây
        /// </summary>
        public const double QUIET_PUSH = 10, PATROL_T = 5, PATROL_W = 0.8, WAIT_MAX = 6;

        /// <summary>
        /// Rút về hậu doanh hồi máu: máu dưới RETREAT_HP, hay dưới RETREAT_DRY mà hết bình (bình đã uống đủ, đang hồi); mỗi lần sống mang tối đa
        /// POTS bình như người chơi mua đủ bình đi chiến trường
        /// </summary>
        public const double RETREAT_HP = 0.2, RETREAT_DRY = 0.35;
        public const int POTS = 6;
    }
}
