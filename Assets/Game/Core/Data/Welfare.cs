// Phúc Lợi (docs/thiet-ke/phuc-loi.md): quà tặng người chơi không qua chiến đấu. Hiện có một mục là Quà Online: ở trong game đủ số
// phút trong ngày thì bấm nhận quà của mốc đó. Chỉ là dữ liệu: mốc, tên bậc, phần thưởng. Lệnh và trạng thái ở Sim/Game.Welfare.cs.
// Kinh nghiệm (hệ số nhân với cấp) chủ dự án chốt 19/12/2026, nhân thêm theo bậc cấp từ cấp 60 (28/12/2026); linh thạch khóa, linh thạch và hạt giống
// chủ dự án chốt 29/12/2026 (linh thạch khóa và linh thạch nhân 3, hạt giống nhân 2 so với bản trước).
// Đổi số thì sửa ở đây và ở phuc-loi.md, WelfareTests kiểm đúng từng số.

namespace LacKiem.Data
{
    /// <summary>Một mốc của Quà Online</summary>
    public sealed class OnlineGift
    {
        /// <summary>Số phút online trong ngày để mở mốc</summary>
        public double Minutes;
        /// <summary>Tên bậc ghi trên dải ở góc thẻ</summary>
        public string Tier;
        /// <summary>Kinh nghiệm bằng hệ số này nhân với cấp nhân vật lúc nhận</summary>
        public double XpPerLvl;
        /// <summary>Linh thạch khóa và linh thạch thường</summary>
        public double LsK, LsT;
        /// <summary>Hạt giống tặng kèm (id món hàng, vào hành trang bản khóa) và số hạt; null là không có</summary>
        public string Seed;
        public double SeedN;
        /// <summary>Hộp nguyên liệu sự kiện (Hộp Quà Sự Kiện của Sự kiện tháng, đúng số này, không khóa)</summary>
        public double Boxes;
    }

    public static class Welfare
    {
        /// <summary>Khóa trong c.Mats (bảng khóa tự do, không đổi hình dạng save): ngày GMT+7 của bộ đếm, số giây online trong ngày, các mốc đã nhận dạng bit</summary>
        public const string K_DAY = "pl_ngay", K_ONLINE = "pl_online_s", K_CLAIMED = "pl_nhan";
        /// <summary>
        /// Khóa c.Mats ghi giờ đã nhận từng mốc trong ngày (bảng hiện "Đã nhận lúc hh:mm"): mỗi mốc AT_BITS bit, giá trị là số phút
        /// trong ngày theo GMT+7 cộng 1 (0 là chưa có). Bốn mốc dùng 44 bit, nằm gọn trong phần nguyên chính xác của số thực.
        /// </summary>
        public const string K_AT = "pl_luc";
        public const int AT_BITS = 11;
        /// <summary>Trạng thái một mốc: chưa đủ giờ, đủ giờ chờ nhận, đã nhận</summary>
        public const int LOCKED = 0, READY = 1, CLAIMED = 2;
        /// <summary>Trần số giây online đếm trong một ngày (một ngày có 86.400 giây)</summary>
        public const double ONLINE_MAX = 86400;

        public const double M1 = 10, M2 = 30, M3 = 45, M4 = 60;
        /// <summary>Kinh nghiệm mỗi mốc bằng hệ số nhân với cấp lúc nhận, cả ngày 3.000 × cấp (chủ dự án chốt 19/12/2026)</summary>
        public const double XP1 = 300, XP2 = 600, XP3 = 900, XP4 = 1200;
        /// <summary>Linh thạch khóa mỗi mốc, cả ngày 330 (chủ dự án chốt 29/12/2026: nhân 3, trước là 10, 20, 30, 50)</summary>
        public const double LSK1 = 30, LSK2 = 60, LSK3 = 90, LSK4 = 150;
        /// <summary>Linh thạch mỗi mốc, cả ngày 27 (chủ dự án 27/12/2026 thêm 1 mỗi mốc thành 1, 2, 2, 4; ngày 29/12/2026 nhân 3)</summary>
        public const double LST1 = 3, LST2 = 6, LST3 = 6, LST4 = 12;
        /// <summary>Hộp nguyên liệu sự kiện mỗi mốc, cả ngày 100 hộp (chủ dự án 27/12/2026)</summary>
        public const double BOX1 = 10, BOX2 = 20, BOX3 = 30, BOX4 = 40;
        /// <summary>
        /// Hạt giống tặng kèm (chủ dự án 24/12/2026): mốc 1, 2 cây nhỏ (Bồ Đề Bình Dân), mốc 3, 4 cây hạng trung (Hồ Lô Hên Xui, lớn 2,5
        /// phút, giữa Bồ Đề Bình Dân và Bồ Đề Rụng Vàng; Data/Plants). Mỗi mốc 2 hạt (chủ dự án chốt 29/12/2026: nhân 2, trước là 1 hạt)
        /// </summary>
        public const string SEED_NHO = "hat_bo_de_binh_dan", SEED_TRUNG = "hat_ho_lo";
        public const double SEED_N = 2;

        /// <summary>Các mốc Quà Online theo thứ tự tăng dần; chỉ số trong mảng là bit trong K_CLAIMED</summary>
        public static readonly OnlineGift[] ONLINE =
        {
            new OnlineGift { Minutes = M1, Tier = "Sơ Cấp", XpPerLvl = XP1, LsK = LSK1, LsT = LST1, Seed = SEED_NHO, SeedN = SEED_N, Boxes = BOX1 },
            new OnlineGift { Minutes = M2, Tier = "Trung Cấp", XpPerLvl = XP2, LsK = LSK2, LsT = LST2, Seed = SEED_NHO, SeedN = SEED_N, Boxes = BOX2 },
            new OnlineGift { Minutes = M3, Tier = "Cao Cấp", XpPerLvl = XP3, LsK = LSK3, LsT = LST3, Seed = SEED_TRUNG, SeedN = SEED_N, Boxes = BOX3 },
            new OnlineGift { Minutes = M4, Tier = "Siêu Cấp", XpPerLvl = XP4, LsK = LSK4, LsT = LST4, Seed = SEED_TRUNG, SeedN = SEED_N, Boxes = BOX4 },
        };

        /// <summary>
        /// Hệ số nhân kinh nghiệm theo cấp lúc nhận của Quà Online và các mốc Năng động ngày, tuần (chủ dự án 28/12/2026): cấp 1–59 giữ
        /// nguyên, 60–79 nhân 3, 80–99 nhân 5, 100–125 nhân 7. Xếp từ cấp cao xuống, lấy dòng đầu tiên có cấp không thấp hơn From
        /// </summary>
        public static readonly (double From, double Mul)[] XP_LVL_MUL = { (100, 7), (80, 5), (60, 3) };
        /// <summary>Hệ số kinh nghiệm theo cấp lvl (XP_LVL_MUL); dưới mọi mốc thì 1</summary>
        public static double XpLvlMul(double lvl)
        {
            foreach (var (from, mul) in XP_LVL_MUL) if (lvl >= from) return mul;
            return 1;
        }

        /// <summary>Kinh nghiệm của mốc i cho nhân vật cấp lvl: hệ số của mốc nhân với cấp, rồi nhân hệ số theo cấp XpLvlMul; cấp tối đa thì không có</summary>
        public static double OnlineXp(int i, double lvl)
        {
            if (i < 0 || i >= ONLINE.Length || lvl >= World.LEVEL_MAX || !(lvl > 0)) return 0;
            return ONLINE[i].XpPerLvl * lvl * XpLvlMul(lvl);
        }
    }
}
