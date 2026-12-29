// Nguồn nhận bộ Diệu Dương, Thiên Cung, Chiến Cuồng (docs/thiet-ke/trang-bi-su-mon-chien-truong.md mục 10.3): ba cửa hàng equip_shop của server.
// Bảng giá, cặp món ở TrangBiBoDdGen.cs (sinh từ equip_shop bằng Tools/Jx2Gen/gen_ddcc.py); đọc qua khung nâng đồ TrangBiBoCt (PairsOf, CostOf).
// Luật đổi, nâng ở Sim/Game.TrangBiBo.Dd.cs và Sim/Game.TrangBiBo.Ct.cs.
using System;
using System.Collections.Generic;

namespace LacKiem.Data
{
    public static class TrangBiBoDd
    {
        /* ---------- Nơi đổi ---------- */
        /// <summary>
        /// Mã "NPC" của tiệm 13 "Đổi trang bị Thông Thiên Diệu Dương": dùng Thiên Môn Kim Lệnh trong hành trang là mở, không mất lệnh
        /// (other.txt cột tệp gốc \script\item\tianmenjinling.lua, equip_shop_talk.lua OnOpenShops_TianMenJinLing dòng 84 tới 97)
        /// </summary>
        public const string DD_SHOP = "dd_doi";
        /// <summary>Mã "NPC" của tiệm 3027 "Cửa hàng Ma Tinh Giới Chỉ cấp 3": dùng Ma Tinh là mở (function/zq_battles/item/item_mojing.lua dòng 6)</summary>
        public const string TC_SHOP = "tc_doi";
        /// <summary>Hai tiệm mở bằng món trong hành trang, không có NPC đứng bán (không xét đứng gần)</summary>
        public static bool ItemShop(string id) => id == DD_SHOP || id == TC_SHOP;

        /* ---------- Công thức (mã trong TrangBiBoDdGen) ---------- */
        /// <summary>
        /// Tiệm 13: dd0 đổi thẳng bằng Thiên Môn Kim Lệnh; dd_ld1, dd_ld2 nâng từ Long Đằng Tứ Hải; dd_pv1, dd_pv2 từ Phụng Vũ Cửu Thiên; dd_hn từ Hạo
        /// Nguyệt; dd_cc1, dd_cc2 từ vũ khí, trang sức Cửu Châu; dd_th trang sức Diệu Dương lên Toái Hoàng. Tiệm 3027: tc Toái Hoàng lên Thiên Cung.
        /// Tiệm 3034: cc0 đổi thẳng Chiến Cuồng, cc_dd nâng Diệu Dương +13 lên Chiến Cuồng
        /// </summary>
        public const string DD0 = "dd0", CC0 = "cc0", TC = "tc", CC_DD = "cc_dd";
        /// <summary>Công thức của bộ này (tiệm 13, 3027, 3034)</summary>
        public static bool Is(string recipe) => recipe != null && (recipe.StartsWith("dd", StringComparison.Ordinal) || recipe == TC || recipe.StartsWith("cc", StringComparison.Ordinal));
        /// <summary>Đổi thẳng (không có món gốc): dd0, cc0</summary>
        public static bool IsBuy(string recipe) => recipe == DD0 || recipe == CC0;
        /// <summary>Công thức làm ở tiệm npcId: tiệm 13 mọi công thức dd, tiệm 3027 công thức tc, Đới Tông (vai LuongSon.ROLE) công thức cc</summary>
        public static bool At(string recipe, string npcId, string npcRole)
        {
            if (!Is(recipe)) return false;
            if (npcId == DD_SHOP) return recipe.StartsWith("dd", StringComparison.Ordinal);
            if (npcId == TC_SHOP) return recipe == TC;
            return npcRole == LuongSon.ROLE && recipe.StartsWith("cc", StringComparison.Ordinal);
        }

        /* ---------- Luật cường hóa (equip_shop.lua dòng 611 tới 680) ---------- */
        static Dictionary<string, string> rules;
        /// <summary>Luật cường hóa của công thức và nhóm ô: "giu" (save_enhance), "giam" (reduce_enhance) hay trống</summary>
        public static string Rule(string recipe, string group)
        {
            if (rules == null)
            {
                rules = new Dictionary<string, string>();
                foreach (var s in TrangBiBoDdGen.RULES) { var f = s.Split('|'); rules[f[0] + "|" + f[1]] = f[2]; }
            }
            return rules.TryGetValue(recipe + "|" + group, out var r) ? r : "";
        }
        /// <summary>
        /// Cường hóa của món ra theo cường hóa món gốc: save_enhance giữ nguyên; reduce_enhance (_specialop_attrrestore_reduce_enhance) +1 tới +13
        /// về 0, +14, +15 còn +7, từ +16 tính như +15 [Đ]; không có luật thì món ra +0. Định hồn game chưa có nên không giữ
        /// </summary>
        public static double PlusAfter(string recipe, string group, double plus)
        {
            var r = Rule(recipe, group);
            return r == "giu" ? plus : r == "giam" ? (plus >= 14 ? 7 : 0) : 0;
        }
        /// <summary>Lời ghi luật cường hóa cho thẻ (trống nếu không có)</summary>
        public static string RuleText(string recipe, string group)
        {
            var r = Rule(recipe, group);
            return r == "giu" ? "giữ cấp cường hóa" : r == "giam" ? "món +13 ra +0, +14, +15 ra +7" : "";
        }

        /* ---------- Nhậm Hiệp, Kiếm Tôn [Đ] ---------- */
        /// <summary>
        /// Server không bày hai nhánh Nhậm Hiệp (lưu phái 31), Kiếm Tôn (32) ở tiệm 13 và tiệm 3034 (cột NeedRoute của hai tiệm chỉ có 2 tới 30); chủ dự
        /// án chốt 29/12/2026 bày cùng giá các nhánh khác [Đ]: Diệu Dương 32117 (Nhậm Hiệp nam), 32119 (Nhậm Hiệp nữ), 32121 (Kiếm Tôn), vũ khí 14_32118,
        /// 2_32117; Chiến Cuồng "Bàn Vân" 32169, "Trảm Ma" 32170, vũ khí Bàn Vân Chủy 14_32217, Trảm Ma Kiếm 2_32218 (dùng mọi dáng). Cặp nào chưa
        /// có mẫu trong Jx2Data/items.tsv thì bị bỏ qua lúc dựng tiệm. Giá và luật cường hóa dùng chung dòng của nhánh khác (TrangBiBoDdGen.COSTS, RULES)
        /// </summary>
        public static readonly string[] NHKT_PAIRS =
        {
            "dd0|nón||103_32117||31|1|1", "dd0|nón||103_32119||31|2|3", "dd0|nón||103_32121||32|1|1",
            "dd0|áo||100_32117||31|1|1", "dd0|áo||100_32119||31|2|3", "dd0|áo||100_32121||32|1|1",
            "dd0|quần||101_32117||31|1|1", "dd0|quần||101_32119||31|2|3", "dd0|quần||101_32121||32|1|1",
            "dd0|vũ khí||14_32118||31|0|0", "dd0|vũ khí||2_32117||32|0|0",
            "cc0|nón||103_32169||31|0|0", "cc0|áo||100_32169||31|0|0", "cc0|quần||101_32169||31|0|0", "cc0|vũ khí||14_32217||31|0|0",
            "cc0|nón||103_32170||32|0|0", "cc0|áo||100_32170||32|0|0", "cc0|quần||101_32170||32|0|0", "cc0|vũ khí||2_32218||32|0|0",
            "cc_dd|nón|103_32117|103_32169||31|0|0", "cc_dd|nón|103_32119|103_32169||31|0|0", "cc_dd|nón|103_32121|103_32170||32|0|0",
            "cc_dd|áo|100_32117|100_32169||31|0|0", "cc_dd|áo|100_32119|100_32169||31|0|0", "cc_dd|áo|100_32121|100_32170||32|0|0",
            "cc_dd|quần|101_32117|101_32169||31|0|0", "cc_dd|quần|101_32119|101_32169||31|0|0", "cc_dd|quần|101_32121|101_32170||32|0|0",
            "cc_dd|vũ khí|14_32118|14_32217||31|0|0", "cc_dd|vũ khí|2_32117|2_32218||32|0|0",
        };

        /* ---------- Thứ tự bày ---------- */
        /// <summary>Thứ tự nhóm ô trên quầy: nón, áo, quần, vũ khí, trang sức</summary>
        public static int GroupOrder(string group) => group == "nón" ? 0 : group == "áo" ? 1 : group == "quần" ? 2 : group == "vũ khí" ? 3 : 4;
        /// <summary>Tên nguồn của công thức cho dòng "Nâng từ …" ở thẻ (món gốc lấy theo mẫu)</summary>
        public static string WayName(string recipe) => recipe == DD0 || recipe == CC0 ? "Đổi thẳng"
            : recipe == "dd_ld1" || recipe == "dd_pv1" || recipe == "dd_cc1" ? "Nâng cấp, cách 1" : recipe == "dd_ld2" || recipe == "dd_pv2" || recipe == "dd_cc2" ? "Nâng cấp, cách 2"
            : "Nâng cấp";
    }
}
