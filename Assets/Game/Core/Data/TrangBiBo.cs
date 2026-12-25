// Trang bị theo bộ dòng Sư môn: nguồn bộ 4, bộ 5 còn chạy trên server JX2 (docs/thiet-ke/trang-bi-su-mon-chien-truong.md mục 2.3, vòng 4).
// Cổ Linh Thạch (đổi ở Tụ Bảo Thương Nhân) chỉ GM cho được, nâng bộ 3 lên 4 và chế tạo bộ 4 Hoàng Kim bị chú thích trong menu, Sư Môn Mật
// Thất tắt; đường còn lại là Ma Tinh (item_mojing.lua mở cửa hàng đổi equip_shop 3, 6), lấy từ thưởng 7 lượt Tàng Kiếm.
namespace LacKiem.Data
{
    public static class TrangBiBo
    {
        /// <summary>Ma Tinh (2,1,30497, other.txt "Ma Tinh", chồng 1000): món hàng trong c.Mats, thẻ ở ItemLooks (ô 56)</summary>
        public const string MA_TINH = "ma_tinh";
        /// <summary>
        /// Ma Tinh nhận ở Sứ giả Tàng Kiếm khi nhận thưởng tham gia 7 lượt trong ngày (藏剑山庄/task_script/task_head.lua dòng 3549 tới 3570:
        /// 10 Ma Tinh, không khóa, mỗi ngày một lần)
        /// </summary>
        public const double SEVEN_MA_TINH = 10;
        /// <summary>
        /// Giá đổi sư môn bộ 4, bộ 5 bằng Ma Tinh cộng vàng (equip_shop_exchange.txt dòng 343 tới 346): bộ 4 món thường 120 Ma Tinh + 20 vàng,
        /// vũ khí 200 + 30; bộ 5 món thường 180 + 30, vũ khí 300 + 40. Trả 0 nếu món không phải sư môn bộ 4, 5
        /// </summary>
        public static double MaTinhOf(ItemTpl t) => t?.Line != "sm" ? 0 : t.LTier == 4 ? (t.Slot == "weapon" ? 200 : 120) : t.LTier == 5 ? (t.Slot == "weapon" ? 300 : 180) : 0;
        public static double VangOf(ItemTpl t) => t?.Line != "sm" ? 0 : t.LTier == 4 ? (t.Slot == "weapon" ? 30 : 20) : t.LTier == 5 ? (t.Slot == "weapon" ? 40 : 30) : 0;
        /// <summary>Vàng JX2 quy sang Đồng như cửa hàng NPC (vàng × 10.000 đồng JX2, đồng JX2 × HanhCuoc.JX)</summary>
        public static double Money(double vang) => vang * 10000 * HanhCuoc.JX;
    }
}
