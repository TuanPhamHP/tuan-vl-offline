// Chiến trường Tống Liêu, trận chính Nhạn Môn Quan (docs/thiet-ke/chien-truong.md, chủ dự án duyệt 24/12/2026). Số gốc lấy từ script
// server JX2 (script/newbattles/mainbattle, bản đồ 884 "Nhạn Môn Rực Lửa"), thu về trận 20 phút, phe người chơi 20 người (người chơi và
// 19 bot), phe địch 25 bot, 3 trận mỗi ngày tự mở.
using LacKiem.Core;

namespace LacKiem.Data
{
    public static class ChienTruong
    {
        /// <summary>Bản đồ Chiến trường chính gốc JX2 (bản đồ 884, cạnh 418 ô)</summary>
        public const string MAP = "jx884";
        /// <summary>Cấp vào trận và phải đã vào phái (JX2 mở menu chiến trường từ cấp 40)</summary>
        public const double LVL = 40;
        /// <summary>Số trận mỗi ngày (giờ Việt Nam), đếm trong Char.Mats bằng K_DAY, K_N</summary>
        public const int DAILY = 3;
        public const string K_DAY = "ct_ngay", K_N = "ct_luot";
        /// <summary>Chuẩn bị và giao chiến (giây): JX2 15 phút và 45 phút, ở đây 1 phút và 19 phút</summary>
        public const double READY = 60, FIGHT = 19 * 60;
        /// <summary>Số bot phe người chơi (cộng người chơi là 20) và phe địch</summary>
        public const int ALLY_N = 19, FOE_N = 25;
        /// <summary>Cấp bot so với người chơi: phe ta trừ 3 tới cộng 1, phe địch trừ 1 tới cộng 3 (phe địch vừa đông vừa nhỉnh cấp)</summary>
        public const double ALLY_LV_LO = -3, ALLY_LV_HI = 1, FOE_LV_LO = -1, FOE_LV_HI = 3;
        /// <summary>Giây chờ hồi sinh ở hậu doanh (script JX2 không ghi, engine quyết định; số tự chọn đã duyệt)</summary>
        public const double REVIVE = 10;
        /// <summary>Bán kính vùng hòa bình quanh chỗ đứng của mỗi phe (hậu doanh JX2 là vùng SetFightState(0)): trong vùng không ai đánh được ai</summary>
        public const double PEACE_R = 6;
        /// <summary>Tầm bot thấy địch để lao vào (ô); ngoài tầm thì tiến về phía hậu doanh địch</summary>
        public const double SEE = 16;
        /// <summary>Bot dưới mức máu này (phần) thì rút về hậu doanh hồi máu, đầy thì ra trận lại</summary>
        public const double RETREAT_AT = 0.25, BACK_AT = 0.95;
        /// <summary>Hồi máu, nội lực mỗi giây (phần) khi đứng trong vùng hòa bình</summary>
        public const double CAMP_REGEN = 0.12;
        /// <summary>
        /// Đòn và độc giữa người với người trong trận (người chơi, đồng đội, bot địch) nhân hệ số này. Chủ dự án 24/12/2026: đúng 1 như PK
        /// giang hồ, đánh thật vì phòng thủ hai bên đã giảm (bản duyệt đầu là 10%, dùng chung hệ số PK cũ)
        /// </summary>
        public const double PVP_DMG = 1;

        /// <summary>
        /// Chỗ đứng của mỗi phe: lối ra hậu doanh trong script JX2 (Tống (1593, 3668), Liêu (1893, 3687)), quy sang ô của bản đồ jx884.
        /// Hậu doanh Tống gốc là vùng tách riêng chỉ nối bằng trap nên lưới đi được của game đã bỏ; vòng sau dựng lại hậu doanh, ngự đạo
        /// </summary>
        public static readonly Pt CAMP_TONG = new Pt(219.5, 319.5), CAMP_LIEU = new Pt(325.5, 225.5);
        /// <summary>Thôn giữa (Thủ lĩnh thổ dân (1756, 3519) trong script): bot không thấy địch thì tiến qua đây</summary>
        public static readonly Pt MID = new Pt(223.5, 215.5);

        public static Pt CampOf(string side) => side == Points.SIDE_LIEU ? CAMP_LIEU : CAMP_TONG;
        public static string Other(string side) => side == Points.SIDE_LIEU ? Points.SIDE_TONG : Points.SIDE_LIEU;
    }
}
