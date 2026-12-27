// Cửa hàng Chìa Khóa Vàng của Võ Lâm Bảo Hạp và Cường Hóa Quyển 12–15 (docs/thiet-ke/chia-khoa-vang.md; chủ dự án chốt 27/12/2026 theo server
// JX2). Nguồn: online/viet_event/volambaohap/head.lua dòng 593 tới 664 (gold_key_shop, gold_key_shop_trade; dòng mở cửa hàng ở Tiếu Ngạo Giang Hồ
// Lục bị chú thích, chủ dự án chọn mở lại), settings/item/other.txt dòng 1784 tới 1787 (Cường hóa quyển 12–15, script item/item_safe_enhance.lua
// gọi EnhanceItem(3): cường hóa an toàn, thất bại giữ nguyên cấp). Chìa Khóa Vàng 2/1/30133 là NgoiSao.KEY_VANG của game. Luật ở Sim/Game.ChiaVang.cs.
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    /// <summary>Một dòng rút thưởng của cửa hàng Chìa Khóa Vàng (tbAwardSet): món, trọng số trên 100</summary>
    public sealed class CkvRow
    {
        public string Id; public double W;
        public CkvRow(string id, double w) { Id = id; W = w; }
    }

    public static class ChiaVang
    {
        /* ---------- Cường Hóa Quyển 12–15 (2/1/30424–30427) ---------- */
        public const string Q12 = "cuong_hoa_quyen_12", Q13 = "cuong_hoa_quyen_13", Q14 = "cuong_hoa_quyen_14", Q15 = "cuong_hoa_quyen_15";
        public static readonly string[] QUYEN = { Q12, Q13, Q14, Q15 };
        /// <summary>
        /// Quyển cần để cường hóa an toàn lên cấp đích target (SafeItem của dòng +12..+15 trong bảng cường hóa); null khi cấp đó không có quyển.
        /// Dòng +1..+11 của engine không đòi bùa (lỗ hổng script "cấp 11 trở lên"), game chỉ cho an toàn ở +12..+15 như kim-xa.md [Đ]
        /// </summary>
        public static string QuyenFor(double target) => target >= 12 && target <= 15 && target == Math.Floor(target) ? QUYEN[(int)target - 12] : null;

        /* ---------- Cửa hàng Chìa Khóa Vàng (gold_key_shop) ---------- */
        /// <summary>Đổi 1 Cường Hóa Quyển 12, 13, 14, 15 lấy 3, 6, 5, 6 Chìa Khóa Vàng (tbShopItem; số của server, kể cả quyển 14 rẻ hơn 13)</summary>
        public static readonly (string Id, double Keys)[] SHOP = { (Q12, 3), (Q13, 6), (Q14, 5), (Q15, 6) };
        /// <summary>Rút thưởng bằng 1 Chìa Khóa Vàng: 5.000.000 kinh nghiệm JX2 (tbExp, quy đổi bằng WorldBoss.Xp) cộng một dòng tbAwardSet trên 100</summary>
        public const double DRAW_XP = 5e6, DRAW_RAND = 100;
        /// <summary>Mỗi lần bấm rút tối đa chừng này chìa (server mỗi lần một chìa, game gộp để đỡ bấm) [Đ]</summary>
        public const double DRAW_MAX = 10;
        /// <summary>tbAwardSet: Thiên Huyễn Khắc Bản 1, 2, 3 (5, 5, 3), Ma Đao Thạch 1, 2, 3 (8, 11, 5), Cường Hóa Quyển 12–15 (7, 6, 7, 10), Mảnh Bạch Kim 33</summary>
        public static readonly CkvRow[] DRAW =
        {
            new CkvRow(ThoiTrang.TH_KB1, 5), new CkvRow(ThoiTrang.TH_KB2, 5), new CkvRow(ThoiTrang.TH_KB3, 3),
            new CkvRow(MonPhoBan.MDT_1, 8), new CkvRow(MonPhoBan.MDT_2, 11), new CkvRow(MonPhoBan.MDT_3, 5),
            new CkvRow(Q12, 7), new CkvRow(Q13, 6), new CkvRow(Q14, 7), new CkvRow(Q15, 10), new CkvRow(MonThuong.MANH_BACH_KIM, 33),
        };
        /// <summary>Dòng của DRAW ứng số r trong [0, 1) (LIB_Award:AwardByRate: random(1, 100) rơi vào khoảng cộng dồn)</summary>
        public static CkvRow Roll(double r)
        {
            double x = Math.Floor(r * DRAW_RAND) + 1, pos = 0;
            foreach (var d in DRAW) { if (x > pos && x <= pos + d.W) return d; pos += d.W; }
            return DRAW[DRAW.Length - 1];
        }

        /* ---------- Thẻ món ---------- */
        /// <summary>Ô atlas jx2goods của Cường Hóa Quyển 12 (gen_goods.py CKV_FIRST_CELL, ô 585 tới 588; dải 585 tới 599 giao cho việc này)</summary>
        public const int CELL = 585;
        /// <summary>Tên, lời dẫn của other.txt dòng 1784 tới 1787 (tranh 保护符1..4), loại Thần bí như server; phẩm theo cấp [Đ]</summary>
        public static readonly Dictionary<string, GoodsLook> LOOKS = new Dictionary<string, GoodsLook>();
        static ChiaVang()
        {
            for (int i = 0; i < QUYEN.Length; i++)
                LOOKS[QUYEN[i]] = new GoodsLook { Name = "Cường hóa quyển " + (12 + i), Kind = "Thần bí", Desc = $"Khi cường hóa đến +{12 + i} thất bại, độ cường hóa trang bị sẽ không thay đổi.", Art = "jx2goods:" + (CELL + i), Quality = i < 2 ? 3 : 4 };
        }
        public static bool IsGoods(string id) => id != null && LOOKS.ContainsKey(id);
        /// <summary>Dòng công dụng trên thẻ món (Shops.UseLine)</summary>
        public static string UseLine(string id)
        {
            int i = Array.IndexOf(QUYEN, id); if (i < 0) return null;
            return $"Cường hóa an toàn lên +{12 + i} ở Thợ rèn (đồ thường) hay Thợ rèn Lưu (Kim Xà): thất bại thì giữ nguyên cấp, mỗi lần thử tốn 1 quyển. Đổi ở Lễ quan Tuyền Châu bằng {Js.Grp(SHOP[i].Keys)} Chìa Khóa Vàng.";
        }
    }
}
