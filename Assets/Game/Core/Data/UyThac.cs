// Tam Thanh Hoàn, Lục Thần Hoàn (docs/thiet-ke/mon-chua-co.md mục 4, lô 3): đan ủy thác rời mạng đổi thời gian vắng mặt ra điểm cống hiến sư môn
// (Tam Thanh) hay danh vọng (Lục Thần) theo server JX2. Dùng viên là nạp phút vào quỹ của loại đó (item_billing/sanqingwan.lua, shengwangwan.lua,
// tItemInfo cột 4 là 480 phút; Tiểu Tam Thanh, Tiểu Lục Thần 20 phút theo item_use_add.ini tItemInfo5, 6); lúc nạp lại game hay chạy bù khoảng game
// không chạy, thời gian rời mạng tiêu các quỹ và đổi ra điểm theo tỷ lệ của global/get_offline_point.lua, không vượt trần của cấp
// (settings/player/reputationlevellimit.txt). Luật chạy ở Sim/Game.UyThac.cs.
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public static class UyThac
    {
        /* ---------- Khóa món hàng (c.Mats) ---------- */
        /// <summary>Tam Thanh Hoàn 2/1/1097, Cường Tam Thanh Hoàn 1098, Tam Thanh Tiên Đơn 1099, Tiểu Tam Thanh Hoàn 30308</summary>
        public const string TT = "tam_thanh_hoan", TT2 = "cuong_tam_thanh_hoan", TT3 = "tam_thanh_tien_don", TT_TIEU = "tieu_tam_thanh_hoan";
        /// <summary>Lục Thần Hoàn 2/1/1064, Cường Lục Thần Hoàn 1065, Lục Thần Tiên Đơn 1066, Tiểu Lục Thần Hoàn 30309</summary>
        public const string LT = "luc_than_hoan", LT2 = "cuong_luc_than_hoan", LT3 = "luc_than_tien_don", LT_TIEU = "tieu_luc_than_hoan";

        /// <summary>Phút ủy thác mỗi viên (tItemInfo cột 4) và của viên Tiểu (item_use_add.ini, loại thưởng 9 và 12 là phút Lục Thần, Tam Thanh thường)</summary>
        public const double PILL_MIN = 480, TIEU_MIN = 20;
        /// <summary>
        /// Điểm mỗi phút ủy thác theo loại thường, Cường, Tiên Đơn (get_offline_point.lua): Tam Thanh 1 điểm mỗi 20 phút, mỗi 10 phút, 3 điểm mỗi
        /// 20 phút; Lục Thần 1 danh vọng mỗi 6, 3, 2 phút
        /// </summary>
        public static readonly double[] TT_RATE = { 1.0 / 20, 1.0 / 10, 3.0 / 20 }, LT_RATE = { 1.0 / 6, 1.0 / 3, 1.0 / 2 };
        /// <summary>Khóa c.Mats của quỹ giây theo loại thường, Cường, Tiên Đơn (không đổi SAVE_V); phần điểm lẻ cộng dồn tới khi đủ một điểm</summary>
        public static readonly string[] K_TT = { "ut_tt_s", "ut_tt2_s", "ut_tt3_s" }, K_LT = { "ut_lt_s", "ut_lt2_s", "ut_lt3_s" };
        public const string K_TT_DU = "ut_tt_du", K_LT_DU = "ut_lt_du";
        /// <summary>Lục Thần chỉ dùng khi đủ 3.000 danh vọng (shengwangwan.lua OnUse)</summary>
        public const double LT_FAME_MIN = 3000;
        /// <summary>Giá Ngự Các (ib.txt mục 2 Bảo Đường): Cường Tam Thanh 16 xu, Cường Lục Thần 12, Tam Thanh Tiên Đơn 32, Lục Thần Tiên Đơn 24; viên thường, Tiểu server không bán</summary>
        public const double XU_TT2 = 16, XU_LT2 = 12, XU_TT3 = 32, XU_LT3 = 24;

        /// <summary>
        /// Trần danh vọng theo cấp (GetReputationLimit, cột "danh vọng cao nhất" của reputationlevellimit.txt): cấp 1–10 là 500, 11–30 là 1.000,
        /// 31–50 là 9.000, 51–70 là 22.500, 71–80 là 45.000; từ cấp 81 ô để trống nên không có trần [Đ]
        /// </summary>
        public static double FameCap(double lvl) => lvl <= 10 ? 500 : lvl <= 30 ? 1000 : lvl <= 50 ? 9000 : lvl <= 70 ? 22500 : lvl <= 80 ? 45000 : double.PositiveInfinity;
        /// <summary>Trần điểm cống hiến sư môn (GetFactionRepuLimit, cột "Danh vọng môn phái cao nhất"): 20.000 tới cấp 75, từ cấp 76 ô trống nên không có trần [Đ]</summary>
        public static double SumonCap(double lvl) => lvl <= 75 ? 20000 : double.PositiveInfinity;

        /// <summary>Họ của món: 0 Tam Thanh, 1 Lục Thần, −1 không phải</summary>
        public static int Fam(string id) => id == TT || id == TT2 || id == TT3 || id == TT_TIEU ? 0 : id == LT || id == LT2 || id == LT3 || id == LT_TIEU ? 1 : -1;
        /// <summary>Loại quỹ của món: 0 thường (cả viên Tiểu), 1 Cường, 2 Tiên Đơn</summary>
        public static int Tier(string id) => id == TT2 || id == LT2 ? 1 : id == TT3 || id == LT3 ? 2 : 0;
        /// <summary>Phút một viên nạp vào quỹ</summary>
        public static double Minutes(string id) => id == TT_TIEU || id == LT_TIEU ? TIEU_MIN : PILL_MIN;
        public static string[] Keys(int fam) => fam == 0 ? K_TT : K_LT;
        public static double[] Rates(int fam) => fam == 0 ? TT_RATE : LT_RATE;
        /// <summary>Tên quỹ theo họ và loại, để ghi nhật ký</summary>
        public static readonly string[][] POOL_NAME = { new[] { "Tam Thanh Hoàn", "Cường Tam Thanh Hoàn", "Tam Thanh Tiên Đơn" }, new[] { "Lục Thần Hoàn", "Cường Lục Thần Hoàn", "Lục Thần Tiên Đơn" } };

        public static bool IsGoods(string id) => Fam(id) >= 0;
        /// <summary>Ô atlas jx2goods (gen_goods.py MC2_FIRST_CELL, dải 565 tới 584): Tiểu dùng chung tranh của viên thường như server</summary>
        public const int CELL = 565;
        /// <summary>Tên theo other.txt, lời dẫn rút gọn từ cột "Thuyết minh" của server (bỏ thẻ màu, ngoặc)</summary>
        public static readonly Dictionary<string, GoodsLook> LOOKS = new Dictionary<string, GoodsLook>
        {
            [TT] = new GoodsLook { Name = "Tam Thanh Hoàn", Kind = "Dược phẩm", Desc = "Linh dược tăng điểm cống hiến sư môn. Ủy thác rời mạng 8 giờ nhận điểm sư môn, không vượt giới hạn của cấp.", Art = "jx2goods:" + CELL, Quality = 2 },
            [TT2] = new GoodsLook { Name = "Cường Tam Thanh Hoàn", Kind = "Dược phẩm", Desc = "Ủy thác rời mạng 8 giờ nhận điểm sư môn, gấp 2 lần Tam Thanh Hoàn, không vượt giới hạn của cấp.", Art = "jx2goods:" + (CELL + 1), Quality = 3 },
            [TT3] = new GoodsLook { Name = "Tam Thanh Tiên Đơn", Kind = "Dược phẩm", Desc = "Ủy thác rời mạng 8 giờ nhận điểm sư môn, gấp 3 lần Tam Thanh Hoàn, không vượt giới hạn của cấp.", Art = "jx2goods:" + (CELL + 2), Quality = 3 },
            [TT_TIEU] = new GoodsLook { Name = "Tiểu Tam Thanh Hoàn", Kind = "Dược phẩm", Desc = "Linh dược trong truyền thuyết. Ủy thác rời mạng 20 phút nhận điểm cống hiến sư môn, không vượt giới hạn của cấp.", Art = "jx2goods:" + CELL, Quality = 1 },
            [LT] = new GoodsLook { Name = "Lục Thần Hoàn", Kind = "Dược phẩm", Desc = "Linh dược trong truyền thuyết. Ủy thác rời mạng 8 giờ nhận điểm danh vọng, cần đủ 3000 danh vọng.", Art = "jx2goods:" + (CELL + 3), Quality = 2 },
            [LT2] = new GoodsLook { Name = "Cường Lục Thần Hoàn", Kind = "Dược phẩm", Desc = "Ủy thác rời mạng 8 giờ nhận danh vọng, gấp 2 lần Lục Thần Hoàn, cần đủ 3000 danh vọng.", Art = "jx2goods:" + (CELL + 4), Quality = 3 },
            [LT3] = new GoodsLook { Name = "Lục Thần Tiên Đơn", Kind = "Dược phẩm", Desc = "Ủy thác rời mạng 8 giờ nhận danh vọng, gấp 3 lần Lục Thần Hoàn, cần đủ 3000 danh vọng.", Art = "jx2goods:" + (CELL + 5), Quality = 3 },
            [LT_TIEU] = new GoodsLook { Name = "Tiểu Lục Thần Hoàn", Kind = "Dược phẩm", Desc = "Linh dược khôi phục khí chất nhân vật. Ủy thác rời mạng 20 phút nhận danh vọng, cần đủ 3000 danh vọng.", Art = "jx2goods:" + (CELL + 3), Quality = 1 },
        };

        /// <summary>Dòng công dụng ở thẻ món (Shops.UseLine); null khi không phải món của nhóm này</summary>
        public static string UseLine(string id)
        {
            int f = Fam(id); if (f < 0) return null;
            int t = Tier(id); double r = Rates(f)[t], min = Minutes(id);
            string per = f == 0 ? (t == 2 ? "3 điểm sư môn mỗi 20 phút" : "1 điểm sư môn mỗi " + Js.Grp(1 / r) + " phút") : "1 danh vọng mỗi " + Js.Grp(1 / r) + " phút";
            return $"Dùng: thêm {Js.Grp(min)} phút ủy thác. Rời game thì thời gian vắng mặt đổi ra {per}, không vượt trần của cấp"
                + (f == 1 ? $"; cần đủ {Js.Grp(LT_FAME_MIN)} danh vọng mới dùng được." : "; phải vào môn phái.");
        }
    }
}
