// Trang bị theo bộ dòng Sư môn: nguồn bộ 4, bộ 5 còn chạy trên server JX2 (docs/thiet-ke/trang-bi-su-mon-chien-truong.md mục 2.3, vòng 4).
// Cổ Linh Thạch (đổi ở Tụ Bảo Thương Nhân) chỉ GM cho được, nâng bộ 3 lên 4 và chế tạo bộ 4 Hoàng Kim bị chú thích trong menu, Sư Môn Mật
// Thất tắt; đường còn lại là Ma Tinh (item_mojing.lua mở cửa hàng đổi equip_shop 3, 6), lấy từ thưởng 7 lượt Tàng Kiếm.
using System.Collections.Generic;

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
        /// <summary>
        /// Phẩm chất (màu) của món theo bộ, chủ dự án chốt 26/12/2026: sư môn bộ 1, 2 xanh dương (Hiếm), bộ 3 tím (Cực phẩm), bộ 4, 5 vàng
        /// (Thần binh); chiến trường nhánh Đô Thống tím, các nhánh khác vàng. Bộ Cửu Châu, Long Đằng Tứ Hải, Phụng Vũ Cửu Thiên và trang sức
        /// Cửu Thiên Huyền vàng, trang sức Thái Hư tím, theo màu tên của bảng bộ server (suit_attribute: Gold, Purple;
        /// trang-bi-su-mon-chien-truong.md mục 6). Món không theo bộ trả 0. Items.FromTpl gán khi sinh món, Game.ToJx2Base sửa món cũ trong
        /// save (trước đây mọi món theo bộ ra phẩm Thường, màu xám)
        /// </summary>
        public static int SetQ(ItemTpl t) => t?.Line == "sm" ? (t.LTier <= 2 ? 2 : t.LTier == 3 ? 3 : 4) : t?.Line == "ct" ? (t.LBranch == "ĐôThống" ? 3 : 4)
            : t?.Line == LINE_CC ? 4 : t?.Line == LINE_TH ? (t.LTier >= 2 ? 4 : 3) : t?.Line == LINE_BO ? (int)System.Math.Max(2, System.Math.Min(4, t.LTier)) : 0;
        /// <summary>
        /// Dòng của bộ Cửu Châu (vũ khí, trang sức Cửu Châu, Long Đằng Tứ Hải, Phụng Vũ Cửu Thiên) và của trang sức Thái Hư (bậc 1 Thái Hư Huyễn,
        /// bậc 2 Cửu Thiên Huyền), cột line của Jx2Data/items.tsv (Tools/Jx2Gen/gen_items.py GOLD_LINE)
        /// </summary>
        public const string LINE_CC = "cc", LINE_TH = "th";
        /// <summary>
        /// Dòng của mọi món theo bộ khác (mục 7 của tài liệu): món vũ khí, mão, áo, hạ y, trang sức có mã bộ mà không thuộc sư môn, chiến trường,
        /// Cửu Châu, Thái Hư, Tàng Kiếm; bậc (LTier) là phẩm chất theo màu tên của bảng bộ server (Gold, Fire 4; Purple 3; Green2, Blue2 2)
        /// </summary>
        public const string LINE_BO = "bo";
        /// <summary>
        /// Món của bộ Cửu Châu, trang sức Thái Hư hay món theo bộ khác: chỉ có dòng cố định của mẫu và dòng bộ, không có dòng ngẫu nhiên theo
        /// phẩm chất (server không có bảng rơi nào cho các món này)
        /// </summary>
        public static bool FixedOnly(ItemTpl t) => t?.Line == LINE_CC || t?.Line == LINE_TH || t?.Line == LINE_BO;
        /// <summary>
        /// Tên dòng của món theo bộ cho thẻ đồ: "sư môn, bộ 3", "chiến trường", "Cửu Châu", "Thái Hư", "Cửu Thiên Huyền", tên bộ của món theo
        /// bộ khác; null nếu không theo bộ
        /// </summary>
        public static string LineName(ItemTpl t) => t?.Line == null ? null : t.Line == "ct" ? "chiến trường" : t.Line == LINE_CC ? "Cửu Châu"
            : t.Line == LINE_TH ? (t.LTier >= 2 ? "Cửu Thiên Huyền" : "Thái Hư") : t.Line == LINE_BO ? "bộ " + (Jx2Attrs.SuitOf(t)?.Name ?? t.Name)
            : "sư môn, bộ " + LacKiem.Core.Js.Grp(t.LTier);
        /// <summary>
        /// Món theo bộ mà server khóa giao dịch (cột giao dịch của bảng đồ là 1 hay 2; chủ dự án 28/12/2026: "đồ nào giao dịch được ở bản offline
        /// thì có"): nhận về là đồ khóa (Items.FromTpl, Game.ToJx2Base), không lên Chợ. Món thường không xét ở đây
        /// </summary>
        public static bool Locked(ItemTpl t) => t?.Line != null && (t.Trade == 1 || t.Trade == 2);
        /// <summary>Mẫu bất kỳ mà bảng đồ server ghi không giao dịch được (cột 1, 2): không lên Chợ, kể cả lô Tàng Kiếm (chủ dự án 18:05 28/12/2026)</summary>
        public static bool NoTrade(ItemTpl t) => t != null && (t.Trade == 1 || t.Trade == 2);
        /// <summary>
        /// Mẫu theo bộ lên Chợ được làm lô hiếm ở đấu giá (chủ dự án 16:40 28/12/2026, Game.AucSpecial): dòng Cửu Châu, Thái Hư hay món theo bộ khác,
        /// bảng đồ ghi giao dịch được (cột 0, 3, 4, 5), cấp yêu cầu dưới 100 (bỏ món cần trùng sinh) [Đ], cấp không quá maxLvl, đúng giới tính
        /// (sex 1 nam, 2 nữ), đúng lưu phái nếu món đòi. Sư môn, chiến trường, Tàng Kiếm có nguồn và lô riêng nên không vào đây
        /// </summary>
        public static List<ItemTpl> MarketPool(double maxLvl, int sex, string branch)
        {
            var r = new List<ItemTpl>();
            foreach (var t in Jx2Items.ALL)
                if (FixedOnly(t) && t.Trade >= 0 && !Locked(t) && t.Lvl < 100 && t.Lvl <= maxLvl && (t.Sex == 0 || t.Sex == sex) && (t.Branch == null || t.Branch == branch))
                    r.Add(t);
            return r;
        }
        /// <summary>Món khóa khi mặc theo cột giao dịch của bảng đồ server (4, 5), như Kim Xà</summary>
        public static bool BindOnEquip(ItemTpl t) => t != null && (t.Trade == 4 || t.Trade == 5);
        /// <summary>Món thuộc dòng Sư môn, Chiến trường, bộ Cửu Châu, trang sức Thái Hư hay món theo bộ khác (auto không bán, không phân giải)</summary>
        public static bool IsSet(LacKiem.Core.Item it) => it?.T != null && Jx2Items.Get(it.T)?.Line != null;

        /* ---------- Cổ Linh Thạch (vòng 5) ---------- */
        /// <summary>
        /// Cổ Linh Thạch (2,1,30368, other.txt: "Có thể đổi nhiều loại đạo cụ"; dùng thì mở cửa hàng đổi, item/gulinshi.lua → equip_shop_talk.lua).
        /// Bản offline không phát (chỉ GM); chủ dự án 25/12/2026 chọn nguồn theo thiết kế gốc của lá miễn phí Vạn Kiếm Trũng
        /// (cangjianshanzhuang/mission_award.lua dòng 46 tới 150, đã chú thích); từ khi có Vạn Kiếm Trũng (chủ dự án chốt 25/12/2026) ra ở lá miễn
        /// phí Kim Rương của phó bản đó, không còn ở Kiếm Đãng Yến Vân
        /// </summary>
        public const string CO_LINH = "co_linh_thach";
        /// <summary>
        /// Phần trăm lá miễn phí vào nhóm Cổ Linh Thạch theo ải: 10% lá vào nhóm đồ của Vạn Kiếm Trũng, phần còn lại ải 1 30%, ải 2 40%, ải 3, 4 50%;
        /// nên tỉ lệ ra Cổ Linh Thạch là 90% của các số đó (lá miễn phí chỉ có ở ải 4: 45%)
        /// </summary>
        public static double ClChance(double stage) => 0.9 * (stage <= 1 ? 0.3 : stage <= 2 ? 0.4 : 0.5);
        /// <summary>Số viên mỗi lần trúng và trọng số trên 10.000 (mission_award.lua; trung bình 6,37 viên); mỗi ngày tối đa CL_DAY_MAX viên (n_max_daibi_perday)</summary>
        public static readonly double[] CL_N = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 15, 20, 30, 40 }, CL_W = { 1000, 1000, 1000, 1000, 1000, 1000, 1000, 1000, 800, 500, 300, 200, 100, 100 };
        public const double CL_DAY_MAX = 30;
        /// <summary>Khóa c.Mats: ngày (Economy.DayOf) và số Cổ Linh Thạch đã nhận hôm đó</summary>
        public const string K_CL_DAY = "cl_ngay", K_CL_N = "cl_n";
        /// <summary>Mã "NPC" của cửa hàng đổi bằng Cổ Linh Thạch (mở khi dùng Cổ Linh Thạch trong hành trang, như server)</summary>
        public const string CL_SHOP = "cl_doi";
        /// <summary>
        /// Giá đổi sư môn bộ 4, 5 bằng Cổ Linh Thạch ở cửa hàng đổi (equip_shop_exchange.txt dòng 175 tới 189): bộ 4 món thường 300, vũ khí 375;
        /// bộ 5 món thường 600, vũ khí 725 (món ra bị khóa). Trả 0 nếu món không phải sư môn bộ 4, 5. Loại kèm Mảnh Tinh Ngấn làm khi có nguồn mảnh
        /// </summary>
        public static double ClOf(ItemTpl t) => t?.Line != "sm" ? 0 : t.LTier == 4 ? (t.Slot == "weapon" ? 375 : 300) : t.LTier == 5 ? (t.Slot == "weapon" ? 725 : 600) : 0;

        /* ---------- Thái Nhất Lệnh (vòng 5) ---------- */
        /// <summary>
        /// Thái Nhất Lệnh (2,1,30687): server phát ở Rương Bạc và lá trả phí Kim Rương của Thái Nhất Tháp (missions/taiyi/box/boxes.lua; nhóm
        /// TY_yin, TY_IB1, TY_IB2: mỗi lá 5% ra 1, 5% ra 2; bản Anh Hùng YXTY: 15% ra 1, Kim Rương ải 6 25%). Từ khi có Thái Nhất Tháp (Sim/
        /// Game.ThaiNhatThap.cs) chỉ ra ở đó; nguồn tạm ở lá trả phí Kiếm Đãng đã bỏ (chủ dự án chốt 25/12/2026). Dùng nâng Lôi Hổ +7 lên Hỏa Phụng
        /// </summary>
        public const string THAI_NHAT = "thai_nhat_lenh";

        /* ---------- Nguyên liệu nâng đồ chiến trường (vòng 5 phần 2) ---------- */
        /// <summary>Thiên Cang Lệnh (2,95,204, chồng 10), Thiên Môn Kim Lệnh (2,1,30370, chồng 10), Hỏa Phụng Linh (2,1,30769, chồng 999)</summary>
        public const string CANG = "thien_cang_lenh", KIM = "thien_mon_kim_lenh", HPL = "hoa_phung_linh";
        /// <summary>
        /// Thiên Cang Lệnh, Thiên Môn Kim Lệnh từ Rương Vàng Boss thế giới (mỗi người một rương mỗi ngày), theo bảng Boss Năm Mới 2015 đánh một mình
        /// (online_activites/201502/year_boss.lua dòng 3 tới 67, đã tắt): một lần rút, 8% ra Thiên Cang Lệnh, 30% ra Thiên Môn Kim Lệnh (phần còn
        /// lại của bảng là túi Thiên Kiêu Lệnh, ngựa, không thêm). Server phát ở Lương Sơn, Địa Huyền Cung mà game chưa có; chủ dự án 25/12/2026 chọn
        /// </summary>
        public const double CANG_P = 0.08, KIM_P = 0.30;
        /// <summary>
        /// Hỏa Phụng Linh mỗi tuần theo hạng phe (chủ dự án 25/12/2026 chọn thay Bang Hội Vinh Danh: hạng 1 được 3, hạng 2 tới 10 được 1, khóa như
        /// Rương Hỏa Phụng). Hạng quy theo chỗ quân hàm của server (battlefield_callback.lua: hạng 1 là Nguyên soái, 2 tới 9 Tướng quân, 10 trở đi
        /// Tiên phong) [Đ]: Nguyên soái 3, Tướng quân 1. Nhận ở NPC báo danh, mỗi tuần (thứ Hai tới Chủ nhật, giờ Việt Nam) một lần
        /// </summary>
        public static double HplOf(int rank) => rank >= 6 ? 3 : rank == 5 ? 1 : 0;
        /// <summary>Khóa c.Mats: tuần (NangDong.WeekOf) đã nhận Hỏa Phụng Linh</summary>
        public const string K_HPL_WEEK = "hpl_tuan";

        /* ---------- Hoàng Kim Đại Hồng Bao (vòng 5) ---------- */
        /// <summary>
        /// Bản trống 2,1,538 (Ngự Các trang Thái Hoa 20 Xu, ib.txt dòng 147) và bản đầy 2,1,539. Dùng bản trống: trả HB_VANG vàng, được một bản
        /// đầy (item_billing/dalijin_empty.lua); dùng bản đầy: nhận lại HB_VANG vàng (dalijin.lua). Bản đầy là vật liệu nâng sư môn bộ 3 lên 4
        /// </summary>
        public const string HB_TRONG = "hk_hong_bao_trong", HB_DAY = "hk_dai_hong_bao";
        public const double HB_VANG = 999;

        /* ---------- Nâng sư môn bộ 3 lên bộ 4 (vòng 5) ---------- */
        /// <summary>
        /// NPC Học trò Thợ rèn Lưu ở Tương Dương (autoexec.lua AddLiuTudi, map 350 (1410, 2925)); script liutiejiangdizi.lua, menu "Chế tạo và
        /// nâng cấp trang bị" → "Nâng cấp trang bị sư môn" (weapon_upgrade/upgrade_npc.lua, do_upgrade loại 83). Dòng menu bị chú thích trên bản
        /// offline, VNG mở (tin 06/2012); chủ dự án 25/12/2026 chọn làm theo hàm còn lại trong script
        /// </summary>
        public const string UP_NPC = "jx350_htl";
        /// <summary>Cường hóa tối thiểu của món bộ 3 (trừ ngọc bội, upgrade_npc.lua dòng 562 tới 565); tiền mỗi lần 1.200 vàng (100 + 1.100, dòng 982, 1057, 1361)</summary>
        public const double UP_PLUS = 7, UP_VANG = 1200;
        /// <summary>Nữ Oa Tinh Thạch, Hoàng Kim Đại Hồng Bao (đầy) theo ô (upgrade_npc.lua dòng 981 tới 1020): nón, áo, quần 4 và 12; ngọc bội 1 và 15; vũ khí 1 và 20</summary>
        public static double UpNuOa(ItemTpl t) => t.Slot == "helm" || t.Slot == "armor" || t.Slot == "pants" ? 4 : 1;
        public static double UpHongBao(ItemTpl t) => t.Slot == "helm" || t.Slot == "armor" || t.Slot == "pants" ? 12 : t.Slot == "weapon" ? 20 : 15;
        public static bool UpNeedPlus(ItemTpl t) => t.Slot != "ring";
        /// <summary>
        /// Cặp món bộ 3 → bộ 4 của tb_sumon (weapon_upgrade/upgrade_head.lua dòng 742 tới 1021, 278 cặp, 14 hệ phái cũ), mã game "chi tiết_đặc thù".
        /// Tám hệ phái mới (Côn Lôn, Minh Giáo, Thúy Yên, Nhậm Hiệp) server không có cặp nên không nâng được; họ đổi bộ 4 bằng Ma Tinh, Cổ Linh Thạch
        /// </summary>
        static readonly string[] UP34_SRC =
        {
            "100_221:100_231 101_221:101_231 103_221:103_231 102_221:102_231 102_223:102_235 3_221:3_231 5_221:5_231 100_222:100_232 101_222:101_232 103_222:103_232",
            "102_222:102_232 102_224:102_236 3_222:3_232 5_222:5_232 100_321:100_331 101_321:101_331 103_321:103_331 102_321:102_331 102_323:102_335 8_321:8_331",
            "100_322:100_332 101_322:101_332 103_322:103_332 102_322:102_332 102_324:102_336 8_322:8_332 100_421:100_431 101_421:101_431 103_421:103_431 102_421:102_431",
            "102_423:102_435 0_421:0_431 100_422:100_432 101_422:101_432 103_422:103_432 102_422:102_432 102_424:102_436 0_422:0_432 100_621:100_631 101_621:101_631",
            "103_621:103_631 102_621:102_631 102_625:102_635 1_621:1_631 100_622:100_632 101_622:101_632 103_622:103_632 102_622:102_632 102_626:102_636 1_622:1_632",
            "100_623:100_633 101_623:101_633 103_623:103_633 102_623:102_633 102_627:102_637 1_623:1_633 100_624:100_634 101_624:101_634 103_624:103_634 102_624:102_634",
            "102_628:102_638 1_624:1_634 100_821:100_831 101_821:101_831 103_821:103_831 102_821:102_831 102_823:102_835 2_821:2_831 100_822:100_832 101_822:101_832",
            "103_822:103_832 102_822:102_832 102_824:102_836 2_822:2_832 100_921:100_931 101_921:101_931 103_921:103_931 102_921:102_931 102_923:102_935 10_921:10_931",
            "100_922:100_932 101_922:101_932 103_922:103_932 102_922:102_932 102_924:102_936 10_922:10_932 100_1121:100_1131 101_1121:101_1131 103_1121:103_1131 102_1121:102_1131",
            "102_1125:102_1135 0_1121:0_1131 100_1122:100_1132 101_1122:101_1132 103_1122:103_1132 102_1122:102_1132 102_1126:102_1136 0_1122:0_1132 100_1123:100_1133 101_1123:101_1133",
            "103_1123:103_1133 102_1123:102_1133 102_1127:102_1137 0_1123:0_1133 100_1124:100_1134 101_1124:101_1134 103_1124:103_1134 102_1124:102_1134 102_1128:102_1138 0_1124:0_1134",
            "100_1221:100_1231 101_1221:101_1231 103_1221:103_1231 102_1221:102_1231 102_1225:102_1235 5_1221:5_1231 100_1222:100_1232 101_1222:101_1232 103_1222:103_1232 102_1222:102_1232",
            "102_1226:102_1236 5_1222:5_1232 100_1223:100_1233 101_1223:101_1233 103_1223:103_1233 102_1223:102_1233 102_1227:102_1237 5_1223:5_1233 100_1224:100_1234 101_1224:101_1234",
            "103_1224:103_1234 102_1224:102_1234 102_1228:102_1238 5_1224:5_1234 100_1421:100_1431 101_1421:101_1431 103_1421:103_1431 102_1421:102_1431 102_1425:102_1435 2_1421:2_1431",
            "100_1422:100_1432 101_1422:101_1432 103_1422:103_1432 102_1422:102_1432 102_1426:102_1436 2_1422:2_1432 100_1423:100_1433 101_1423:101_1433 103_1423:103_1433 102_1423:102_1433",
            "102_1427:102_1437 2_1423:2_1433 100_1424:100_1434 101_1424:101_1434 103_1424:103_1434 102_1424:102_1434 102_1428:102_1438 2_1424:2_1434 100_1521:100_1531 101_1521:101_1531",
            "103_1521:103_1531 102_1521:102_1531 102_1525:102_1535 9_1521:9_1531 100_1522:100_1532 101_1522:101_1532 103_1522:103_1532 102_1522:102_1532 102_1526:102_1536 9_1522:9_1532",
            "100_1523:100_1533 101_1523:101_1533 103_1523:103_1533 102_1523:102_1533 102_1527:102_1537 9_1523:9_1533 100_1524:100_1534 101_1524:101_1534 103_1524:103_1534 102_1524:102_1534",
            "102_1528:102_1538 9_1524:9_1534 100_1721:100_1731 101_1721:101_1731 103_1721:103_1731 102_1721:102_1731 102_1725:102_1735 6_1721:6_1731 100_1722:100_1732 101_1722:101_1732",
            "103_1722:103_1732 102_1722:102_1732 102_1726:102_1736 6_1722:6_1732 100_1723:100_1733 101_1723:101_1733 103_1723:103_1733 102_1723:102_1733 102_1727:102_1737 6_1723:6_1733",
            "100_1724:100_1734 101_1724:101_1734 103_1724:103_1734 102_1724:102_1734 102_1728:102_1738 6_1724:6_1734 100_1821:100_1831 101_1821:101_1831 103_1821:103_1831 102_1821:102_1831",
            "102_1825:102_1835 4_1821:4_1831 100_1822:100_1832 101_1822:101_1832 103_1822:103_1832 102_1822:102_1832 102_1826:102_1836 4_1822:4_1832 100_1823:100_1833 101_1823:101_1833",
            "103_1823:103_1833 102_1823:102_1833 102_1827:102_1837 4_1823:4_1833 100_1824:100_1834 101_1824:101_1834 103_1824:103_1834 102_1824:102_1834 102_1828:102_1838 4_1824:4_1834",
            "100_2021:100_2031 101_2021:101_2031 103_2021:103_2031 102_2021:102_2031 102_2025:102_2035 7_2021:7_2031 100_2022:100_2032 101_2022:101_2032 103_2022:103_2032 102_2022:102_2032",
            "102_2026:102_2036 7_2022:7_2032 100_2023:100_2033 101_2023:101_2033 103_2023:103_2033 102_2023:102_2033 102_2027:102_2037 7_2023:7_2033 100_2024:100_2034 101_2024:101_2034",
            "103_2024:103_2034 102_2024:102_2034 102_2028:102_2038 7_2024:7_2034 100_2121:100_2131 101_2121:101_2131 103_2121:103_2131 102_2121:102_2131 102_2125:102_2135 11_2121:11_2131",
            "100_2122:100_2132 101_2122:101_2132 103_2122:103_2132 102_2122:102_2132 102_2126:102_2136 11_2122:11_2132 100_2123:100_2133 101_2123:101_2133 103_2123:103_2133 102_2123:102_2133",
            "102_2127:102_2137 11_2123:11_2133 100_2124:100_2134 101_2124:101_2134 103_2124:103_2134 102_2124:102_2134 102_2128:102_2138 11_2124:11_2134",
        };
        static System.Collections.Generic.Dictionary<string, string> up34;
        /// <summary>Mã món bộ 4 nhận được khi nâng món bộ 3 t; null nếu món không nâng được</summary>
        public static string Up34(string t)
        {
            if (up34 == null)
            {
                up34 = new System.Collections.Generic.Dictionary<string, string>();
                foreach (var line in UP34_SRC) foreach (var p in line.Split(' ')) { int k = p.IndexOf(':'); up34[p.Substring(0, k)] = p.Substring(k + 1); }
            }
            return t != null && up34.TryGetValue(t, out var r) ? r : null;
        }
    }
}
