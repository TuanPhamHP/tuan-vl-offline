// Hàng ô phím tắt vật phẩm trên HUD bản máy tính (chủ dự án giao 29/12/2026, docs/thiet-ke/giao-dien/hud.md mục 8): 8 ô ngay dưới khung chat
// như JX2, mỗi ô giữ khóa của một món dùng được (bình thuốc theo dòng và cấp, thuốc nhanh tự chọn bình, hay món hàng có nút Dùng ở Túi đồ). Ô
// chỉ giữ khóa, không giữ món: hết món thì ô mờ mà vẫn giữ gán. Phím 1 tới 8 hàng số trên bàn phím (chủ dự án chốt 29/12/2026); ô 1, ô 2 mặc
// định là thuốc nhanh sinh lực, nội lực như hai nút thuốc cũ. Lệnh gán, gỡ, dùng ở Sim/Game.OVatPham.cs; lưu ở Char.ItemBar (save bản 30).
// Từ save bản 33 (chủ dự án chốt 29/12/2026) ô còn giữ được trang bị theo id món ("tb:<id>") và thú cưỡi theo id ngựa ("ngua:<id>"): bấm ô
// là mặc, tháo (Game.ObWear) hay đổi ngựa, lên xuống ngựa (Game.ObHorse). Cùng các khóa đó, 8 ô của mỗi bộ chiêu (Hotbar.Sets) giữ được vật
// phẩm, trang bị dưới dạng "o:<khóa>" (BarKey, Sim/Game.OBoChieu.cs). Từ 31/12/2026 (chủ dự án chốt) hàng ô bản máy tính giữ được cả chiêu
// ("chieu:<id chiêu>", như F1 tới F8 của JX2): kéo chiêu từ bảng Võ công hay bảng Bộ chiêu thả vào ô, bấm ô hay phím là ra chiêu (App.UseSkillId).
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

        const string POT = "pot:", QUICK = "nhanh:", EQUIP = "tb:", HORSE = "ngua:", SKILL = "chieu:";
        /// <summary>Tiền tố của ô bộ chiêu đang giữ vật phẩm, trang bị thay cho chiêu: "o:" rồi khóa ô (BarKey, IsBar)</summary>
        public const string BAR = "o:";

        /// <summary>Khóa ô của trang bị có id món là id (Item.Id): ô nhận diện món theo id, món bán, phân giải hay mất thì ô mờ mà vẫn giữ gán</summary>
        public static string EquipKey(double id) => EQUIP + (id == Math.Floor(id) && Math.Abs(id) < 1e15
            ? ((long)id).ToString(System.Globalization.CultureInfo.InvariantCulture) : id.ToString("R", System.Globalization.CultureInfo.InvariantCulture));

        /// <summary>Khóa là trang bị thì trả id món</summary>
        public static bool IsEquip(string key, out double id)
        {
            id = 0;
            return key != null && key.StartsWith(EQUIP, StringComparison.Ordinal) && key.Length > EQUIP.Length
                && double.TryParse(key.Substring(EQUIP.Length), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out id)
                && !double.IsNaN(id) && !double.IsInfinity(id);
        }

        /// <summary>Khóa ô của thú cưỡi id (Data/Mounts)</summary>
        public static string HorseKey(string id) => HORSE + id;

        /// <summary>Khóa là thú cưỡi có trong bảng ngựa thì trả id ngựa</summary>
        public static bool IsHorse(string key, out string id)
        {
            id = key != null && key.StartsWith(HORSE, StringComparison.Ordinal) ? key.Substring(HORSE.Length) : null;
            if (id != null && Mounts.Get(id) == null) id = null;
            return id != null;
        }

        /// <summary>Khóa ô của chiêu id (Data/Skills)</summary>
        public static string SkillKey(string id) => SKILL + id;

        /// <summary>Khóa là chiêu có trong bảng chiêu thì trả id chiêu (học chưa, dùng được không thì Game.Slottable xét)</summary>
        public static bool IsSkill(string key, out string id)
        {
            id = key != null && key.StartsWith(SKILL, StringComparison.Ordinal) ? key.Substring(SKILL.Length) : null;
            if (id != null && Skills.SKILL[id] == null) id = null;
            return id != null;
        }

        /// <summary>Chuỗi lưu ở ô bộ chiêu cho khóa ô vật phẩm key</summary>
        public static string BarKey(string key) => BAR + key;

        /// <summary>Chuỗi ở ô bộ chiêu là vật phẩm, trang bị thì trả khóa ô (không xét món còn hay mất); chuỗi khác (id chiêu, ô trống) thì false</summary>
        public static bool IsBar(string raw, out string key)
        {
            key = raw != null && raw.StartsWith(BAR, StringComparison.Ordinal) ? raw.Substring(BAR.Length) : null;
            return key != null;
        }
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
        /// thêm ở thẻ món (đá Linh thạch (Khảm), khắc bản chọn dòng, hộp vũ khí chưa giám định, Tẩy Tủy, đá mài, đá nâng Văn Sức, Võ Lâm Bảo Điển) và món
        /// mở bảng hay chỉ dùng một lần (Tụ Linh Đỉnh, tủ áo, vật liệu uẩn linh, sách mở rộng hành trang)
        /// </summary>
        public static bool GoodsBindable(string id)
        {
            if (string.IsNullOrEmpty(id) || Prefixed(id) || ItemLooks.Goods(id) == null) return false;
            if (Pouches.IsPouch(id)) return true;
            if (!Shops.Usable(id)) return false;
            if (BatQuai.IsStone(id) || id == BatQuai.DINH || id == BatQuai.BAO_DIEN || id == ThoiTrang.BOX || id == PhongHoa.PHIEU || ThoiTrang.IsUlMat(id)) return false;
            if (VanSuc.Choosable(VanSuc.PlateOf(id)) || WeaponKf.Box(id) != null || id == WeaponKf.TAY_TUY || id == MonPhoBan.TAY_TUY_LINH) return false;
            if (MonPhoBan.MdtLv(id) > 0 || MonDe.AdvanceTo(id) > 0 || id == MonDe.BAO_DIEN || id == Shops.BAG_EXT_ITEM) return false;
            return true;
        }

        static bool Prefixed(string id) => id.StartsWith(POT, StringComparison.Ordinal) || id.StartsWith(QUICK, StringComparison.Ordinal)
            || id.StartsWith(EQUIP, StringComparison.Ordinal) || id.StartsWith(HORSE, StringComparison.Ordinal) || id.StartsWith(BAR, StringComparison.Ordinal)
            || id.StartsWith(SKILL, StringComparison.Ordinal);

        /// <summary>
        /// Khóa gán được vào ô: thuốc nhanh, bình thuốc có trong bảng thuốc, món hàng gán được, trang bị (theo id món), thú cưỡi có trong bảng, chiêu
        /// có trong bảng chiêu (chỉ hàng ô bản máy tính, Game.ObBindWhy xét đã học)
        /// </summary>
        public static bool Bindable(string key) => IsQuick(key, out _) || IsPot(key, out _, out _) || GoodsBindable(key) || IsEquip(key, out _) || IsHorse(key, out _)
            || IsSkill(key, out _);

        /// <summary>
        /// Khóa còn đọc được (thuốc nhanh, bình có trong bảng, món có thẻ, trang bị theo id, ngựa có trong bảng): save giữ lại, ô vẽ được; khóa lạ thì
        /// bỏ khi nạp save. Trang bị đã mất vẫn giữ (ô mờ)
        /// </summary>
        public static bool Known(string key) => IsQuick(key, out _) || IsPot(key, out _, out _) || IsEquip(key, out _) || IsHorse(key, out _) || IsSkill(key, out _)
            || (!string.IsNullOrEmpty(key) && !Prefixed(key) && ItemLooks.Goods(key) != null);

        /// <summary>
        /// Tên món của khóa (tên bình theo bảng thuốc, tên món hàng, tên ngựa); khóa trống hay lạ thì null. Trang bị cần đọc hành trang nên tên ở
        /// Game.ObName
        /// </summary>
        public static string Name(string key)
        {
            if (IsQuick(key, out var need)) return need == "hp" ? "Thuốc nhanh sinh lực" : "Thuốc nhanh nội lực";
            if (IsPot(key, out var k, out var t)) return Economy.Pot(k, t).Name;
            if (IsHorse(key, out var h)) return Mounts.Get(h).Name;
            if (IsSkill(key, out var sk)) return Skills.SKILL[sk].Name;
            if (string.IsNullOrEmpty(key) || Prefixed(key)) return null;
            return ItemLooks.Goods(key)?.Name;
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
