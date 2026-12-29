// Đưa thư hằng ngày (chủ dự án chốt 23/12/2026, docs/thiet-ke/nhiem-vu-jx2.md mục 5): Dã Tẩu ở Tuyền Châu, Biện Kinh, Thành Đô nhờ đưa
// thư cho một người ngẫu nhiên trong các thành, mỗi ngày (GMT+7) tối đa PER_DAY lần. Mỗi lần: XP_K kinh nghiệm một cấp và MONEY_K lần tiền
// truy nã; trên cấp HIGH_LVL thì XP_K_HIGH và LST_HIGH linh thạch thay tiền truy nã. Cấp nào cũng thêm BAC_LVL bạc × cấp (chủ dự án
// 25/12/2026). Chủ dự án 28/12/2026: tiền mỗi lần nhân MONEY_MUL, PER_DAY từ 10 lên 20, lần thứ BONUS_AT thêm BONUS_LST linh thạch và một
// Hộp Mù Ngự Các (NangDong.RUONG_NC). Lần thứ PER_DAY tặng Rương đưa thư, mở ra một dòng của CHEST_TABLE.
// Luật ở Sim/Game.DuaThu.cs; tiến độ nằm trong c.Mats (không đổi hình dạng save).
using LacKiem.Core;

namespace LacKiem.Data
{
    /// <summary>Một dòng của Rương đưa thư: trọng số; linh thạch thường; món hàng (khóa) và số lượng; phần kinh nghiệm của một cấp</summary>
    public sealed class DuaThuPrize
    {
        public double W, LsT, N, XpK;
        public string Goods;
    }

    public static class DuaThu
    {
        public const double PER_DAY = 20, XP_K = 0.02, MONEY_K = 3, HIGH_LVL = 60, XP_K_HIGH = 0.01, LST_HIGH = 1, BAC_LVL = 1, MONEY_MUL = 30;
        /// <summary>Lần thứ mấy trong ngày được thêm BONUS_LST linh thạch và một Hộp Mù Ngự Các (vào hành trang bản khóa)</summary>
        public static readonly double[] BONUS_AT = { 10, 20 };
        public const double BONUS_LST = 5;
        /// <summary>Danh vọng mỗi lá thư đưa xong, cấp nào cũng như nhau (chủ dự án chốt 29/12/2026)</summary>
        public const double FAME = 2;
        public static bool IsBonus(double n) => System.Array.IndexOf(BONUS_AT, n) >= 0;
        /// <summary>Mở sau việc Đưa thư của chuỗi Tân thủ (cấp 10)</summary>
        public const string AFTER = "tt7";
        /// <summary>Dã Tẩu ở Tuyền Châu, Biện Kinh, Thành Đô</summary>
        public static readonly string[] GIVERS = { "jx100_00", "jx200_00", "jx300_00" };
        /// <summary>Thư gửi người cùng thành với Dã Tẩu với xác suất SAME_TOWN, còn lại gửi sang thành khác (đi xa phu)</summary>
        public const double SAME_TOWN = 0.5;
        /// <summary>
        /// Người nhận thư: NPC có tên ở Tuyền Châu, Biện Kinh, Thành Đô, Dương Châu (không phải chủ tiệm, xa phu, thủ khố). c.Mats giữ số thứ tự
        /// trong danh sách này, nên chỉ thêm người mới ở cuối, đừng đổi chỗ hay xóa
        /// </summary>
        public static readonly string[] TO =
        {
            "jx100_33", "jx100_37", "jx100_38", "jx100_41", "jx100_39", "jx100_34", "jx100_40",
            "jx200_27", "jx200_36", "jx200_51", "jx200_31", "jx200_33", "jx200_53", "jx200_54", "jx200_19", "jx200_18",
            "jx300_39", "jx300_36", "jx300_21", "jx300_47", "jx300_18", "jx300_38", "jx300_37",
            "jx150_22", "jx150_21", "jx150_23", "jx150_24", "jx150_26", "jx150_28",
        };
        /// <summary>Rương đưa thư: món hàng trong c.Mats (luôn khóa), dùng ở Túi đồ</summary>
        public const string CHEST = "ruong_dua_thu";
        /// <summary>Bảng của rương (chủ dự án chốt 23/12/2026): 10 linh thạch, 1 Bạch Câu Hoàn, 1 hạt Bồ Đề Bình Dân, 10% kinh nghiệm một cấp, hiếm 100 linh thạch</summary>
        public static readonly DuaThuPrize[] CHEST_TABLE =
        {
            new DuaThuPrize { W = 40, LsT = 10 },
            new DuaThuPrize { W = 25, Goods = Economy.PILL, N = 1 },
            new DuaThuPrize { W = 20, Goods = "hat_bo_de_binh_dan", N = 1 },
            new DuaThuPrize { W = 14, XpK = 0.1 },
            new DuaThuPrize { W = 1, LsT = 100 },
        };
        /// <summary>Khóa trong c.Mats: ngày của bộ đếm, số lần đã đưa hôm đó, người nhận thư đang cầm (số thứ tự trong TO cộng 1, 0 là không cầm)</summary>
        public const string K_DAY = "dua_thu_ngay", K_N = "dua_thu_lan", K_TO = "dua_thu_toi";

        public static bool IsGiver(string npc) => System.Array.IndexOf(GIVERS, npc) >= 0;
        /// <summary>
        /// Tiền mỗi lần đưa thư (đồng): MONEY_K lần tiền truy nã cùng cấp (40 + 26 × cấp), trên cấp HIGH_LVL thì không có; cộng BAC_LVL bạc × cấp; cả
        /// tổng nhân MONEY_MUL
        /// </summary>
        public static double Money(double lvl) => ((lvl > HIGH_LVL ? 0 : MONEY_K * (40 + lvl * 26)) + Economy.Bac(BAC_LVL * lvl)) * MONEY_MUL;
        /// <summary>Gieo một dòng của rương theo trọng số</summary>
        public static int Roll(Rng rng)
        {
            double sum = 0; foreach (var p in CHEST_TABLE) sum += p.W; double x = rng.Next() * sum;
            for (int i = 0; i < CHEST_TABLE.Length; i++) { x -= CHEST_TABLE[i].W; if (x < 0) return i; }
            return CHEST_TABLE.Length - 1;
        }
    }
}
