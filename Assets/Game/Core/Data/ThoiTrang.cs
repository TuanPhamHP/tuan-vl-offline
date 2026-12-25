// Thời trang (ngoại trang JX2, detail 108 nón, 109 áo, 110 quần), docs/thiet-ke/thoi-trang.md. Mẫu món ở Jx2Data/items.tsv (ô tt_mu, tt_ao,
// tt_quan, sinh bởi Tools/Jx2Gen/gen_items.py); tệp này là ô, luật và cách tạo món. Món ngoại trang không có chỉ số (trừ uẩn linh gắn
// thêm), không bán, không phân giải, không mòn, không rơi, auto không mặc; đè hình nón, áo, quần trong Chars.LookOf.
using System;
using LacKiem.Core;
using Char = LacKiem.Sim.Char;

namespace LacKiem.Data
{
    public static partial class ThoiTrang
    {
        /// <summary>Ba ô ngoại trang (JX2 ô 6, 7, 8): nón, áo, quần. Ngoài Items.SLOTS để đồ rơi, quà, auto không sinh ra ngoại trang</summary>
        public const string MU = "tt_mu", AO = "tt_ao", QUAN = "tt_quan";
        public static readonly string[] SLOTS = { MU, AO, QUAN };
        /// <summary>Tên phần của ô (thẻ đồ "Ngoại trang · Nón")</summary>
        public static string PartName(string slot) => slot == MU ? "Nón" : slot == AO ? "Áo" : slot == QUAN ? "Quần" : "";
        /// <summary>
        /// Khóa c.Mats: K_HIDE 1 là đang tắt "Hiển thị ngoại trang" (mặc định bật, tài liệu mục 3); K_NID là bộ đếm id món ngoại trang (mục 2:
        /// không lấy c.NextId để quà bái sư không làm lệch hạt giống dòng của đồ rơi sau đó)
        /// </summary>
        public const string K_HIDE = "tt_an", K_NID = "tt_nid";
        /// <summary>Id món ngoại trang bắt đầu từ đây (c.NextId của đồ thường không bao giờ tới)</summary>
        public const double ID0 = 1e9;
        /// <summary>Mẫu yêu cầu "Tân thủ không thể dùng" (cột rsect của bảng mẫu)</summary>
        public const string NOT_TANTHU = "notanthu";

        public static bool IsSlot(string s) => s == MU || s == AO || s == QUAN;
        /// <summary>Món là ngoại trang (theo ô của món, không cấp phát)</summary>
        public static bool Is(Item it) => it != null && IsSlot(it.Slot);
        /// <summary>Đang tắt hiển thị ngoại trang</summary>
        public static bool Hidden(Char c) => c?.Mats != null && c.Mats[K_HIDE] >= 1;

        /// <summary>Vì sao chưa mặc được ngoại trang mẫu t theo môn phái (cột rsect); null là được. Cấp, giới tính xét chung ở Chars.EquipWhy</summary>
        public static string SectWhy(Char c, ItemTpl t)
        {
            if (string.IsNullOrEmpty(t?.RSect)) return null;
            if (t.RSect == NOT_TANTHU) return c.Sect == "tanthu" ? "Tân thủ không thể dùng." : null;
            return c.Sect == t.RSect ? null : "Chỉ đệ tử " + (Skills.SECTS[t.RSect]?.Name ?? "phái khác") + " mặc được.";
        }

        /// <summary>Hạn dùng còn lại của món theo đồng hồ giờ thật now (ms): "vĩnh viễn", "còn N ngày", "còn N giờ", "đã hết hạn"</summary>
        public static string ExpText(Item it, double now)
        {
            if (it?.Exp == null) return "vĩnh viễn";
            double ms = it.Exp.Value - now; if (ms <= 0) return "đã hết hạn";
            double d = Math.Floor(ms / 86400e3);
            return d >= 1 ? "còn " + Js.Num(d) + " ngày" : "còn " + Js.Num(Math.Max(1, Math.Ceiling(ms / 3600e3))) + " giờ";
        }

        /// <summary>
        /// Món ngoại trang mới theo mẫu t: id riêng (ID0 + bộ đếm K_NID), cấp bằng cấp yêu cầu, độ bền theo mẫu (không mòn), không dòng, khóa.
        /// exp là mốc hết hạn theo c.Epoch (ms), null là vĩnh viễn
        /// </summary>
        public static Item Make(Char c, ItemTpl t, double? exp = null)
        {
            if (c.Mats == null) c.Mats = new JsMap<double>();
            double n = Math.Max(0, c.Mats[K_NID]); c.Mats[K_NID] = n + 1;
            double dur = t.Dur > 0 ? t.Dur : 10;
            return new Item
            {
                Id = ID0 + n, Slot = t.Slot, T = t.Id, Lvl = Math.Max(1, t.Lvl), Q = 0, Name = t.Name, Affix = new System.Collections.Generic.List<Affix>(),
                Dur = dur, DurMax = dur, Bind = true, Exp = exp,
            };
        }
    }
}
