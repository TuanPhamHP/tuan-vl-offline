// Hàng ô phím tắt vật phẩm trên HUD bản máy tính (chủ dự án giao 29/12/2026, docs/thiet-ke/giao-dien/hud.md mục 8): 8 ô ngay dưới khung chat
// như JX2, mỗi ô giữ khóa của một món dùng được (bình thuốc theo dòng và cấp, hay món hàng có nút Dùng ở Túi đồ). Ô chỉ giữ khóa, không giữ món:
// hết món thì ô mờ mà vẫn giữ gán. Lệnh gán, gỡ, dùng ở Sim/Game.OVatPham.cs; lưu ở Char.ItemBar (save bản 30).
using System;
using System.Collections.Generic;

namespace LacKiem.Data
{
    public static class OVatPham
    {
        /// <summary>Số ô của hàng</summary>
        public const int N = 8;

        /// <summary>
        /// Phím của từng ô trên bàn phím máy tính [Đ]: hàng số từ 3 tới 0. Phím 1, 2 đã là hai ô thuốc nhanh, F1 tới F4 đổi bộ chiêu, chữ cái là
        /// phím tắt chiêu và phím mở bảng; trình duyệt không dùng phím số đơn (chỉ Ctrl cộng số), nên một phím là dùng được ngay, không phải giữ Shift
        /// </summary>
        public static readonly string[] KEYS = { "3", "4", "5", "6", "7", "8", "9", "0" };

        const string POT = "pot:";

        /// <summary>Khóa ô của bình dòng k ("hp", "mp", "hm", "cc") cấp t + 1</summary>
        public static string PotKey(string k, int t) => POT + k + ":" + t;

        /// <summary>Khóa là bình thuốc thì trả dòng và chỉ số cấp</summary>
        public static bool IsPot(string key, out string k, out int t)
        {
            k = null; t = -1;
            if (key == null || !key.StartsWith(POT, StringComparison.Ordinal)) return false;
            int c = key.IndexOf(':', POT.Length); if (c < 0) return false;
            if (!int.TryParse(key.Substring(c + 1), System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out t)) { t = -1; return false; }
            k = key.Substring(POT.Length, c - POT.Length);
            return Economy.Pot(k, t) != null;
        }

        /// <summary>
        /// Món hàng gán được: món có nút Dùng ở Túi đồ (Shops.Usable, dùng bằng Game.UseGoods) hay túi mở ra món (Pouches). Bỏ các món phải chọn
        /// thêm ở thẻ món (đá Hào Thạch, khắc bản chọn dòng, hộp vũ khí chưa giám định, Tẩy Tủy, đá mài, đá nâng Văn Sức, Võ Lâm Bảo Điển) và món
        /// mở bảng hay chỉ dùng một lần (Tụ Linh Đỉnh, tủ áo, vật liệu uẩn linh, sách mở rộng hành trang)
        /// </summary>
        public static bool GoodsBindable(string id)
        {
            if (string.IsNullOrEmpty(id) || id.StartsWith(POT, StringComparison.Ordinal) || ItemLooks.Goods(id) == null) return false;
            if (Pouches.IsPouch(id)) return true;
            if (!Shops.Usable(id)) return false;
            if (BatQuai.IsStone(id) || id == BatQuai.DINH || id == BatQuai.BAO_DIEN || id == ThoiTrang.BOX || id == PhongHoa.PHIEU || ThoiTrang.IsUlMat(id)) return false;
            if (VanSuc.Choosable(VanSuc.PlateOf(id)) || WeaponKf.Box(id) != null || id == WeaponKf.TAY_TUY || id == MonPhoBan.TAY_TUY_LINH) return false;
            if (MonPhoBan.MdtLv(id) > 0 || MonDe.AdvanceTo(id) > 0 || id == MonDe.BAO_DIEN || id == Shops.BAG_EXT_ITEM) return false;
            return true;
        }

        /// <summary>Khóa gán được vào ô: bình thuốc có trong bảng thuốc, hay món hàng gán được</summary>
        public static bool Bindable(string key) => IsPot(key, out _, out _) || GoodsBindable(key);

        /// <summary>Khóa còn đọc được (bình có trong bảng, món có thẻ): save giữ lại, ô vẽ được; khóa lạ thì bỏ khi nạp save</summary>
        public static bool Known(string key) => IsPot(key, out _, out _) || (!string.IsNullOrEmpty(key) && !key.StartsWith(POT, StringComparison.Ordinal) && ItemLooks.Goods(key) != null);

        /// <summary>Tên món của khóa (tên bình theo bảng thuốc, tên món hàng); khóa trống hay lạ thì null</summary>
        public static string Name(string key)
        {
            if (IsPot(key, out var k, out var t)) return Economy.Pot(k, t).Name;
            return string.IsNullOrEmpty(key) ? null : ItemLooks.Goods(key)?.Name;
        }

        /// <summary>Hàng ô trống</summary>
        public static List<string> New() { var r = new List<string>(N); for (int i = 0; i < N; i++) r.Add(""); return r; }
    }
}
