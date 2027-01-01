// Nguồn nhận bộ Diệu Dương, Thiên Cung, Chiến Cuồng (docs/thiet-ke/trang-bi-su-mon-chien-truong.md mục 10.3): ba cửa hàng equip_shop của server;
// cùng khuôn là Cửa hàng Huân Chương Anh Hùng 3029 (mục 10.4) và bàn đổi điểm Thiên Môn Trận lấy Tinh Khắc, Thiên Nghĩa ở Quách Quân Bằng (mục 12,
// bảng viết tay TMT_COSTS, TMT_PAIRS). Bảng giá, cặp món, hàng không phải trang bị ở TrangBiBoDdGen.cs (sinh từ equip_shop
// bằng Tools/Jx2Gen/gen_ddcc.py); đọc qua khung nâng đồ TrangBiBoCt (PairsOf, CostOf). Luật đổi, nâng ở Sim/Game.TrangBiBo.Dd.cs và
// Sim/Game.TrangBiBo.Ct.cs.
using System;
using System.Collections.Generic;
using LacKiem.Core;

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
        /// <summary>
        /// Mã "NPC" của tiệm 3029 "Cửa hàng Huân Chương Anh Hùng": dùng Huân chương anh hùng là mở, không mất món (other.txt cột tệp gốc
        /// \script\missions\kuafu_battle\item\item_yx_shop.lua: OnUse gọi show_equip_shop(3029))
        /// </summary>
        public const string HC_SHOP = "hc_doi";
        /// <summary>Ba tiệm mở bằng món trong hành trang, không có NPC đứng bán (không xét đứng gần)</summary>
        public static bool ItemShop(string id) => id == DD_SHOP || id == TC_SHOP || id == HC_SHOP;

        /* ---------- Công thức (mã trong TrangBiBoDdGen) ---------- */
        /// <summary>
        /// Tiệm 13: dd0 đổi thẳng bằng Thiên Môn Kim Lệnh; dd_ld1, dd_ld2 nâng từ Long Đằng Tứ Hải; dd_pv1, dd_pv2 từ Phụng Vũ Cửu Thiên; dd_hn từ Hạo
        /// Nguyệt; dd_cc1, dd_cc2 từ vũ khí, trang sức Cửu Châu; dd_th trang sức Diệu Dương lên Toái Hoàng. Tiệm 3027: tc Toái Hoàng lên Thiên Cung.
        /// Tiệm 3034: cc0 đổi thẳng Chiến Cuồng, cc_dd nâng Diệu Dương +13 lên Chiến Cuồng. Tiệm 3029: hc0 đổi thẳng Lôi Hổ Dũng Sĩ bằng Huân
        /// chương anh hùng và vàng
        /// </summary>
        public const string DD0 = "dd0", CC0 = "cc0", TC = "tc", CC_DD = "cc_dd", HC0 = "hc0";
        /// <summary>Công thức của các tiệm này (tiệm 13, 3027, 3034, 3029, bàn đổi điểm Thiên Môn Trận)</summary>
        public static bool Is(string recipe) => recipe != null && (recipe.StartsWith("dd", StringComparison.Ordinal) || recipe == TC || recipe.StartsWith("cc", StringComparison.Ordinal) || recipe == HC0 || IsTmt(recipe));
        /// <summary>Đổi thẳng (không có món gốc): dd0, cc0, hc0, tk0, tn0</summary>
        public static bool IsBuy(string recipe) => recipe == DD0 || recipe == CC0 || recipe == HC0 || IsTmt(recipe);
        /// <summary>
        /// Công thức làm ở tiệm npcId: tiệm 13 mọi công thức dd, tiệm 3027 công thức tc, tiệm 3029 công thức hc0, Quách Quân Bằng (ThienMonTran.SIGNUP)
        /// công thức tk0, tn0, Đới Tông (vai LuongSon.ROLE) công thức cc
        /// </summary>
        public static bool At(string recipe, string npcId, string npcRole)
        {
            if (!Is(recipe)) return false;
            if (npcId == DD_SHOP) return recipe.StartsWith("dd", StringComparison.Ordinal);
            if (npcId == TC_SHOP) return recipe == TC;
            if (npcId == HC_SHOP) return recipe == HC0;
            if (npcId == ThienMonTran.SIGNUP) return IsTmt(recipe);
            return npcRole == LuongSon.ROLE && recipe.StartsWith("cc", StringComparison.Ordinal);
        }

        /* ---------- Bàn đổi điểm Thiên Môn Trận ở Quách Quân Bằng (chủ dự án chốt 01/01/2027) ---------- */
        /// <summary>
        /// Đổi thẳng Tinh Khắc (星刻, cấp 80) bằng tk0 và Thiên Nghĩa (天仪, cấp 85) bằng tn0, trả bằng điểm tích lũy Thiên Môn Trận (ThienMonTran.K_MARK).
        /// Server tắt đường đổi điểm (menu bị chú thích ở tmz_npc.lua dòng 763 tới 766) và chỉ cho nâng bậc Thiên Môn → Tinh Khắc → Thiên Nghĩa khi
        /// đang mặc món bậc trước; chủ dự án chọn đổi thẳng, không cần món bậc trước, món ra +0, khóa, vũ khí Minh Giáo đổi như phái khác [Đ]
        /// </summary>
        public const string TK0 = "tk0", TN0 = "tn0";
        public static bool IsTmt(string recipe) => recipe == TK0 || recipe == TN0;
        /// <summary>Tên quầy và nút ở bảng NPC (agent code đặt, ghi ở mục Chưa chốt của giao-dien/the-gioi.md)</summary>
        public const string TMT_NAME = "Đổi trang bị Thiên Môn Trận";
        /// <summary>
        /// Giá theo bảng tAwardCloth, tAwardWeapon của tmz_head.lua dòng 636 tới 683: Tinh Khắc nón, áo, quần 1.600 điểm, vũ khí 2.600 (cột nâng bậc);
        /// Thiên Nghĩa nón, áo, quần 3.200, vũ khí 5.200 (cột 6 "đổi Long Phụng", không có code đọc). Trang sức server không có giá nên lấy như nón,
        /// áo, quần của bậc [Đ]. Không tốn vàng
        /// </summary>
        public static readonly CtUpCost[] TMT_COSTS =
        {
            TmtCost(TK0, "nón", 1600), TmtCost(TK0, "áo", 1600), TmtCost(TK0, "quần", 1600), TmtCost(TK0, "vũ khí", 2600), TmtCost(TK0, "trang sức", 1600),
            TmtCost(TN0, "nón", 3200), TmtCost(TN0, "áo", 3200), TmtCost(TN0, "quần", 3200), TmtCost(TN0, "vũ khí", 5200), TmtCost(TN0, "trang sức", 3200),
        };
        static CtUpCost TmtCost(string recipe, string group, double pts) =>
            new CtUpCost { Recipe = recipe, Group = group, NeedPlus = 0, Mats = ThienMonTran.K_MARK + ":" + pts.ToString(System.Globalization.CultureInfo.InvariantCulture), Vang = 0, Rate = 100, ResultPlus = 0 };
        /// <summary>
        /// Cặp món ra (tmt_items.tsv của research/thien-mon-tran-trang-bi): nón, áo, quần Cửu Dương, Cửu Âm chỉ dáng 1 nam, 3 nữ game đã dựng (server
        /// có thêm dáng 2, 4), năm trang sức ngũ hành cho mọi người, 20 vũ khí theo lưu phái (cả Minh Giáo 25, 26, 27). Nhậm Hiệp (31), Kiếm Tôn (32)
        /// không có vũ khí hai bộ này trong bảng đồ server
        /// </summary>
        public static readonly string[] TMT_PAIRS =
        {
            "tk0|nón||103_3033|||1|1", "tk0|nón||103_3036|||1|1", "tk0|nón||103_3045|||2|3", "tk0|nón||103_3048|||2|3", "tk0|áo||100_3033|||1|1",
            "tk0|áo||100_3036|||1|1", "tk0|áo||100_3045|||2|3", "tk0|áo||100_3048|||2|3", "tk0|quần||101_3033|||1|1", "tk0|quần||101_3036|||1|1",
            "tk0|quần||101_3045|||2|3", "tk0|quần||101_3048|||2|3", "tk0|trang sức||102_3121|||0|0", "tk0|trang sức||102_3124|||0|0", "tk0|trang sức||102_3127|||0|0",
            "tk0|trang sức||102_3130|||0|0", "tk0|trang sức||102_3133|||0|0", "tk0|vũ khí||3_8892||2|0|0", "tk0|vũ khí||8_8909||3|0|0", "tk0|vũ khí||0_8874||4|0|0",
            "tk0|vũ khí||1_8879||6|0|0", "tk0|vũ khí||2_8884||8|0|0", "tk0|vũ khí||10_8918||9|0|0", "tk0|vũ khí||0_8875||11|0|0", "tk0|vũ khí||5_8900||12|0|0",
            "tk0|vũ khí||2_8885||14|0|0", "tk0|vũ khí||9_8913||15|0|0", "tk0|vũ khí||6_8903||17|0|0", "tk0|vũ khí||4_8897||18|0|0", "tk0|vũ khí||7_8906||20|0|0",
            "tk0|vũ khí||11_8922||21|0|0", "tk0|vũ khí||2_8886||23|0|0", "tk0|vũ khí||3_8893||25|0|0", "tk0|vũ khí||9_8914||26|0|0", "tk0|vũ khí||11_8923||27|0|0",
            "tk0|vũ khí||13_8930||29|0|0", "tk0|vũ khí||12_8927||30|0|0",
            "tn0|nón||103_3034|||1|1", "tn0|nón||103_3037|||1|1", "tn0|nón||103_3046|||2|3", "tn0|nón||103_3049|||2|3", "tn0|áo||100_3034|||1|1",
            "tn0|áo||100_3037|||1|1", "tn0|áo||100_3046|||2|3", "tn0|áo||100_3049|||2|3", "tn0|quần||101_3034|||1|1", "tn0|quần||101_3037|||1|1",
            "tn0|quần||101_3046|||2|3", "tn0|quần||101_3049|||2|3", "tn0|trang sức||102_3122|||0|0", "tn0|trang sức||102_3125|||0|0", "tn0|trang sức||102_3128|||0|0",
            "tn0|trang sức||102_3131|||0|0", "tn0|trang sức||102_3134|||0|0", "tn0|vũ khí||3_8894||2|0|0", "tn0|vũ khí||8_8910||3|0|0", "tn0|vũ khí||0_8876||4|0|0",
            "tn0|vũ khí||1_8880||6|0|0", "tn0|vũ khí||2_8887||8|0|0", "tn0|vũ khí||10_8919||9|0|0", "tn0|vũ khí||0_8877||11|0|0", "tn0|vũ khí||5_8901||12|0|0",
            "tn0|vũ khí||2_8888||14|0|0", "tn0|vũ khí||9_8915||15|0|0", "tn0|vũ khí||6_8904||17|0|0", "tn0|vũ khí||4_8898||18|0|0", "tn0|vũ khí||7_8907||20|0|0",
            "tn0|vũ khí||11_8924||21|0|0", "tn0|vũ khí||2_8889||23|0|0", "tn0|vũ khí||3_8895||25|0|0", "tn0|vũ khí||9_8916||26|0|0", "tn0|vũ khí||11_8925||27|0|0",
            "tn0|vũ khí||13_8931||29|0|0", "tn0|vũ khí||12_8928||30|0|0",
        };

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

        /* ---------- Hàng không phải trang bị (tiệm 3029) ---------- */
        /// <summary>
        /// Một hàng không phải trang bị của tiệm equip_shop (TrangBiBoDdGen.GOODS): số tiệm, món hàng của game, số nhận mỗi lần đổi, giá (nguyên liệu,
        /// vàng JX2 theo khuôn CtUpCost), món ra khóa (cột BangdingFlag), số lần đổi tối đa một lượt (cột BatchNum)
        /// </summary>
        public sealed class DdGood { public string Shop, Id; public double N, Batch; public bool Bind; public CtUpCost Cost; }
        static List<DdGood> goods;
        /// <summary>Mọi hàng không phải trang bị, theo thứ tự bày của server</summary>
        public static List<DdGood> Goods()
        {
            if (goods != null) return goods;
            var r = new List<DdGood>();
            foreach (var s in TrangBiBoDdGen.GOODS)
            {
                var f = s.Split('|');
                r.Add(new DdGood
                {
                    Shop = f[0], Id = f[1], N = int.Parse(f[2]), Bind = f[5] == "1", Batch = int.Parse(f[6]),
                    Cost = new CtUpCost { Recipe = "", Group = "", Mats = f[3], Vang = double.Parse(f[4], System.Globalization.CultureInfo.InvariantCulture), Rate = 100 },
                });
            }
            return goods = r;
        }
        /// <summary>Hàng không phải trang bị bày ở tiệm npcId (chỉ tiệm 3029 có); rỗng nếu không có</summary>
        public static List<DdGood> GoodsAt(string npcId)
        {
            var r = new List<DdGood>(); string no = npcId == HC_SHOP ? "3029" : null; if (no == null) return r;
            foreach (var x in Goods()) if (x.Shop == no) r.Add(x);
            return r;
        }
        /// <summary>Hàng id của tiệm npcId; null nếu tiệm không bày</summary>
        public static DdGood GoodAt(string npcId, string id) => GoodsAt(npcId).Find(x => x.Id == id);

        /* ---------- Huân chương anh hùng ---------- */
        /// <summary>Số Huân chương anh hùng của dòng giá c (0 nếu không cần)</summary>
        static double HcOf(CtUpCost c)
        {
            if (c != null) foreach (var (id, n) in TrangBiBoCt.Mats(c)) if (id == VanSuc.HUAN_CHUONG) return n;
            return 0;
        }
        /// <summary>Số Huân chương anh hùng của công thức nâng đồ chiến trường recipe (dòng giá đầu có Huân chương, TrangBiBoCtGen)</summary>
        static double CtHc(string recipe) { foreach (var c in TrangBiBoCtGen.COSTS) if (c.Recipe == recipe && HcOf(c) > 0) return HcOf(c); return 0; }
        /// <summary>
        /// Dòng công dụng của Huân chương anh hùng (Shops.UseLine): dùng là mở tiệm 3029, rồi mọi chỗ đổi khác đang có trong game, số lấy từ bảng
        /// giá của từng nơi; câu cuối là nguồn nhận
        /// </summary>
        public static string HcUseLine()
        {
            var lh = Array.Find(TrangBiBoDdGen.COSTS, c => c.Recipe == HC0);
            var wares = new List<string> { "Lôi Hổ Dũng Sĩ (" + Js.Grp(HcOf(lh)) + " cái, " + Js.Grp(lh?.Vang ?? 0) + " vàng một món)" };
            foreach (var x in GoodsAt(HC_SHOP)) wares.Add((ItemLooks.Goods(x.Id)?.Name ?? x.Id) + " (" + Js.Grp(HcOf(x.Cost)) + " cái)");
            var bp = BaPhe.Wares(0);
            return "Dùng: mở Cửa hàng Huân Chương Anh Hùng, đổi " + string.Join(", ", wares) + ". Còn dùng ở: bàn đổi thưởng chiến trường (Lôi Hổ Dũng Sĩ cùng giá); "
                + "Ngũ Hành Tôn Giả đổi Bí Ngân Toản, Bí Ngân Chùy (" + Js.Grp(KimXa.HC_TOOLS[0].Hc) + " cái); Rương May Mắn Đá Quý ở Hoàn Nhan Hy Y ("
                + Js.Grp(Gem.LUCKY_FREE_COST) + " hay " + Js.Grp(Gem.LUCKY_IB_COST) + " cái một lượt); phụ liệu đổi khắc bản Văn Sức ở tiệm Chiết Xung Xã của Lưu Thi Anh; "
                + "thẻ Uẩn Linh của Tủ áo (đổi Khắc bản, đính kèm phối phương uẩn linh cấp 4 tới 7 khi lấy ngoại trang ra); nâng Thương Ưng +14 lên Lôi Hổ Tướng, Soái ở NPC báo danh ("
                + Js.Grp(CtHc("35")) + ", " + Js.Grp(CtHc("36")) + " cái); nâng Đại Nguyên Soái +13 lên Lôi Hổ Nguyên Soái ở Học trò Thợ rèn Lưu (" + Js.Grp(CtHc("30")) + " cái); "
                + "đổi Linh Ngọc (" + Js.Grp(bp[0].Cost[0].N) + " cái), Phối Phương Trang Sức Hào Hiệp (" + Js.Grp(bp[1].Cost[0].N) + " cái) ở Tiệm Danh Vọng thế lực. "
                + "Nhận ở chiến trường, Thiên Môn Trận, lật bài Kiếm Đãng Yến Vân, Vạn Kiếm Trũng, Lương Sơn, Địa Huyền Cung.";
        }

        /* ---------- Thứ tự bày ---------- */
        /// <summary>Thứ tự nhóm ô trên quầy: nón, áo, quần, vũ khí, trang sức</summary>
        public static int GroupOrder(string group) => group == "nón" ? 0 : group == "áo" ? 1 : group == "quần" ? 2 : group == "vũ khí" ? 3 : 4;
        /// <summary>Tên nguồn của công thức cho dòng "Nâng từ …" ở thẻ (món gốc lấy theo mẫu)</summary>
        public static string WayName(string recipe) => IsBuy(recipe) ? "Đổi thẳng"
            : recipe == "dd_ld1" || recipe == "dd_pv1" || recipe == "dd_cc1" ? "Nâng cấp, cách 1" : recipe == "dd_ld2" || recipe == "dd_pv2" || recipe == "dd_cc2" ? "Nâng cấp, cách 2"
            : "Nâng cấp";
    }
}
