// Hàng ô phím tắt vật phẩm trên HUD bản máy tính (chủ dự án giao 29/12/2026, docs/thiet-ke/giao-dien/hud.md mục 8): 8 ô ngay dưới khung chat
// như JX2, mỗi ô giữ khóa của một món dùng được (bình thuốc theo dòng và cấp, thuốc nhanh tự chọn bình, hay món hàng có nút Dùng ở Túi đồ). Ô
// chỉ giữ khóa, không giữ món: hết món thì ô mờ mà vẫn giữ gán. Phím 1 tới 8 hàng số trên bàn phím (chủ dự án chốt 29/12/2026); ô 1, ô 2 mặc
// định là thuốc nhanh sinh lực, nội lực như hai nút thuốc cũ. Lệnh gán, gỡ, dùng ở Sim/Game.OVatPham.cs; lưu ở Char.ItemBar (save bản 30).
using System;
using System.Collections.Generic;

namespace LacKiem.Data
{
    public static class OVatPham
    {
        /// <summary>Số ô của hàng</summary>
        public const int N = 8;

        /// <summary>
        /// Phím của từng ô: 1 tới 8 ở hàng số trên bàn phím, không tính bàn phím số (chủ dự án chốt 29/12/2026). Phím 1, 2 trước đây là hai nút
        /// thuốc nhanh, nay chỉ còn dùng cho hàng ô; ô 1, ô 2 mặc định giữ thuốc nhanh nên bấm 1, 2 vẫn uống thuốc như trước
        /// </summary>
        public static readonly string[] KEYS = { "1", "2", "3", "4", "5", "6", "7", "8" };

        const string POT = "pot:", QUICK = "nhanh:";
        /// <summary>
        /// Thuốc nhanh sinh lực, nội lực: ô tự chọn bình như nút thuốc nhanh cũ (Game.UsePot không chỉ định cấp: dòng đúng nhu cầu rồi dòng cả hai,
        /// bình nhỏ nhất đủ 80% lượng thiếu; hết bình nội lực thì Hồi Khí Đan), số lượng là Chars.PotQuick
        /// </summary>
        public static readonly string QUICK_HP = QUICK + "hp", QUICK_MP = QUICK + "mp";

        /// <summary>Khóa là thuốc nhanh thì trả nhu cầu "hp" hay "mp"</summary>
        public static bool IsQuick(string key, out string need)
        {
            need = key == QUICK_HP ? "hp" : key == QUICK_MP ? "mp" : null;
            return need != null;
        }

        /// <summary>Ô mặc định của thuốc nhanh: sinh lực ở ô 1, nội lực ở ô 2 (chỗ của hai phím thuốc cũ)</summary>
        public static readonly string[] DEFAULTS = { QUICK_HP, QUICK_MP };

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
            if (string.IsNullOrEmpty(id) || id.StartsWith(POT, StringComparison.Ordinal) || id.StartsWith(QUICK, StringComparison.Ordinal) || ItemLooks.Goods(id) == null) return false;
            if (Pouches.IsPouch(id)) return true;
            if (!Shops.Usable(id)) return false;
            if (BatQuai.IsStone(id) || id == BatQuai.DINH || id == BatQuai.BAO_DIEN || id == ThoiTrang.BOX || id == PhongHoa.PHIEU || ThoiTrang.IsUlMat(id)) return false;
            if (VanSuc.Choosable(VanSuc.PlateOf(id)) || WeaponKf.Box(id) != null || id == WeaponKf.TAY_TUY || id == MonPhoBan.TAY_TUY_LINH) return false;
            if (MonPhoBan.MdtLv(id) > 0 || MonDe.AdvanceTo(id) > 0 || id == MonDe.BAO_DIEN || id == Shops.BAG_EXT_ITEM) return false;
            return true;
        }

        /// <summary>Khóa gán được vào ô: thuốc nhanh, bình thuốc có trong bảng thuốc, hay món hàng gán được</summary>
        public static bool Bindable(string key) => IsQuick(key, out _) || IsPot(key, out _, out _) || GoodsBindable(key);

        /// <summary>Khóa còn đọc được (thuốc nhanh, bình có trong bảng, món có thẻ): save giữ lại, ô vẽ được; khóa lạ thì bỏ khi nạp save</summary>
        public static bool Known(string key) => IsQuick(key, out _) || IsPot(key, out _, out _)
            || (!string.IsNullOrEmpty(key) && !key.StartsWith(POT, StringComparison.Ordinal) && !key.StartsWith(QUICK, StringComparison.Ordinal) && ItemLooks.Goods(key) != null);

        /// <summary>Tên món của khóa (tên bình theo bảng thuốc, tên món hàng); khóa trống hay lạ thì null</summary>
        public static string Name(string key)
        {
            if (IsQuick(key, out var need)) return need == "hp" ? "Thuốc nhanh sinh lực" : "Thuốc nhanh nội lực";
            if (IsPot(key, out var k, out var t)) return Economy.Pot(k, t).Name;
            return string.IsNullOrEmpty(key) ? null : ItemLooks.Goods(key)?.Name;
        }

        /// <summary>Hàng ô của nhân vật mới: thuốc nhanh sinh lực, nội lực ở ô 1, ô 2, còn lại trống</summary>
        public static List<string> New() { var r = new List<string>(N); for (int i = 0; i < N; i++) r.Add(i < DEFAULTS.Length ? DEFAULTS[i] : ""); return r; }

        /// <summary>
        /// Đặt thuốc nhanh vào ô mặc định cho hàng ô chưa có gán đó (save cũ, nhân vật dựng tay): khóa nào chưa có ở ô nào và ô mặc định của nó còn
        /// trống thì đặt vào; người chơi đã gỡ hay đặt món khác vào ô đó thì để nguyên
        /// </summary>
        public static void AddDefaults(List<string> bar)
        {
            if (bar == null) return;
            for (int i = 0; i < DEFAULTS.Length && i < bar.Count; i++)
                if (string.IsNullOrEmpty(bar[i]) && !bar.Contains(DEFAULTS[i])) bar[i] = DEFAULTS[i];
        }
    }
}
