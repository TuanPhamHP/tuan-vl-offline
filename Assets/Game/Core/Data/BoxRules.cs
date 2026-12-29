// Rương ở Thủ khố theo JX2 (docs/thiet-ke/jx2-cua-hang-thu-kho.md mục 3; chủ dự án duyệt ở trang "Duyệt đồ JX2" 22/12/2026).
// Mỗi trang 35 ô (5 × 7), mặc định 2 trang, tối đa 10. Trang 3–5: JX2 mở bằng quà đăng nhập, nhiệm vụ, chìa khóa vàng, chuyển sinh mà game
// chưa có, nên mỗi trang 1 Lệnh Bài Mở Rộng Rương; trang 6–10 như JX2: 1, 3, 10, 20, 50 lệnh bài. Mở rương miễn phí, từ cấp 10. Tiền
// gửi trần 100 lượng ở cấp 1, cộng 50 lượng mỗi cấp (1 lượng = 1 Bạc). Bỏ khóa mật mã rương vì game chơi một mình.
// Gửi được mọi thứ trong hành trang như trợ giúp JX2 ("nhấn chuột phải vào vật phẩm bất kỳ trong hành trang"; chủ dự án 29/12/2026): trang bị
// mỗi món một ô, vật phẩm xếp chồng mỗi khóa c.Mats một ô (game chưa nối món với mã JX2 nên chưa tra được cỡ chồng từng món) [Đ], bình
// thuốc mỗi POT_STACK bình một ô (cỡ chồng của dược phẩm JX2) [Đ]. Mọi ô tính chung vào sức chứa của rương.
namespace LacKiem.Data
{
    public static class BoxRules
    {
        public const int PAGE = 35, PAGES0 = 2, PAGES_MAX = 10;
        public const double LVL = 10;
        /// <summary>
        /// Số bình thuốc một ô rương: dược phẩm JX2 chồng 999 (settings/item/usable.txt cột "Sếp chồng nhiều nhất": 315 trên 342 dòng là
        /// 999); bình của game là bình tự đặt nên lấy số phổ biến này [Đ]
        /// </summary>
        public const int POT_STACK = 999;
        /// <summary>Id vật phẩm Lệnh Bài Mở Rộng Rương trong c.Mats (Ngự Các đang bày dưới id này; phần khóa và phần tự do đều dùng được)</summary>
        public const string KEY = "mo_rong_ruong";
        /// <summary>Số lệnh bài để mở trang thứ n (3..10)</summary>
        public static double PageCost(double n) => n <= 5 ? 1 : n == 6 ? 1 : n == 7 ? 3 : n == 8 ? 10 : n == 9 ? 20 : 50;
        /// <summary>Trần tiền gửi (Đồng) theo cấp nhân vật: 100 lượng ở cấp 1, thêm 50 lượng mỗi cấp</summary>
        public static double MoneyCap(double lvl) => (100 + 50 * (System.Math.Max(1, lvl) - 1)) * Economy.DONG_PER_BAC;
    }
}
