// Nguồn yếu quyết theo JX2 (đợt MT4, trang duyệt "Duyệt Mật Tịch JX2" mục ng-yq): Hành Cước Thương Nhân đổi Lệnh bài sư môn lấy yếu
// quyết (script 中原一区/汴京/npc/行脚商人.lua và bản ở 襄阳, 成都), Lệnh bài sư môn phát theo điểm cống hiến sư môn
// (task/tasklink/factiontasklink_temp.lua: other_faction_prize, send_a_faction_card), cửa hàng yếu quyết của bốn hệ phái mới ở map phái
// (buysell 48, 112, 116, 120; giá goods.txt 2.000.000 đồng).
using System.Collections.Generic;

namespace LacKiem.Data
{
    public static class HanhCuoc
    {
        /// <summary>Vai NPC: Hành Cước Thương Nhân (行脚商人) và chủ quầy yếu quyết của hệ phái mới</summary>
        public const string ROLE = "hanhcuoc", SHOP_ROLE = "yqshop";
        /// <summary>Tiền JX2 sang Đồng của game như cửa hàng NPC (gen_shops.py): 1 lượng JX2 = 1 Bạc, nên đồng JX2 × 10,24</summary>
        public const double JX = 10.24;
        /// <summary>
        /// Chỉ buôn bán từ HOUR giờ (giờ theo GMT+7 của đồng hồ game); trước giờ đó chỉ nói chuyện. JX2 mở từ 18 giờ; chủ dự án chốt mở cả ngày
        /// (29/12/2026), nên HOUR = 0
        /// </summary>
        public const double HOUR = 0;
        /// <summary>
        /// Số lần đổi tối đa mỗi ngày (gộp cả hai cách đổi), 0 là không giới hạn; cấp tối thiểu (và phải đã vào phái). JX2 20 lần mỗi ngày,
        /// chủ dự án bỏ giới hạn ngày 30/12/2026
        /// </summary>
        public const double DAILY = 0, LVL = 11;
        /// <summary>Đổi lệnh bài: mỗi yếu quyết cần CARDS lệnh bài sư môn của phái mình và COST Đồng (2 vàng JX2); đổi theo gói 1, 5, 10</summary>
        public const double CARDS = 2, COST = 20000 * JX;
        public static readonly int[] PACKS = { 1, 5, 10 };
        /// <summary>Nộp SWAP_N yếu quyết bất kỳ và SWAP_COST Đồng (35 vàng JX2) lấy một yếu quyết của hệ phái tự chọn</summary>
        public const int SWAP_N = 5;
        public const double SWAP_COST = 350000 * JX;
        /// <summary>
        /// Yếu quyết hiếm: mỗi lần đổi gieo random(1, số cuốn phổ thông × RARE_K + số cuốn hiếm), vượt số cuốn phổ thông × RARE_K là ra cuốn
        /// hiếm (khoảng 0,02%). Đã ra một cuốn hiếm thì phải đổi thêm RARE_GAP lần và qua RARE_DAYS ngày mới có lại cơ hội
        /// </summary>
        public const double RARE_K = 1000, RARE_GAP = 30, RARE_DAYS = 30;
        /// <summary>Thành có Hành Cước Thương Nhân buôn bán (JX2 chỉ có script ở Biện Kinh, Tương Dương, Thành Đô)</summary>
        public static readonly HashSet<string> MAPS = new HashSet<string> { "jx200", "jx350", "jx300" };
        /// <summary>Hệ phái cổ điển đổi được ở "5 yếu quyết lấy 1" (bảng tRouteYue của script: 14 hệ phái, không có hệ phái mới)</summary>
        public static readonly int[] SWAP_ROUTES = { 2, 3, 4, 6, 8, 9, 11, 12, 14, 15, 17, 18, 20, 21 };

        /// <summary>Lệnh bài sư môn: cứ CARD_PTS điểm cống hiến sư môn được một tấm của phái mình</summary>
        public const double CARD_PTS = 50;
        /// <summary>
        /// Lệnh bài sư môn theo phái (vật phẩm 2/0/205–209, 350, 390), khóa c.Mats → tên JX2; Côn Lôn, Minh Giáo, Thúy Yên không có lệnh bài
        /// (dòng phát đã bị comment trong script)
        /// </summary>
        public static readonly Dictionary<string, (string Key, string Name)> CARD = new Dictionary<string, (string, string)>
        {
            ["thieulam"] = ("lenh_bai_thieulam", "Thiếu Lâm lệnh bài"), ["vodang"] = ("lenh_bai_vodang", "Võ Đang lệnh bài"),
            ["ngami"] = ("lenh_bai_ngami", "Nga My lệnh bài"), ["caibang"] = ("lenh_bai_caibang", "Cái Bang lệnh bài"),
            ["duongmon"] = ("lenh_bai_duongmon", "Đường Môn lệnh bài"), ["duonggia"] = ("lenh_bai_duonggia", "Lệnh bài sư môn Dương Môn"),
            ["ngudoc"] = ("lenh_bai_ngudoc", "Lệnh bài sư môn Ngũ Độc"),
        };
        /// <summary>Lời dẫn gốc JX2 của từng lệnh bài (bảng quest.json)</summary>
        static readonly Dictionary<string, string> DESC = new Dictionary<string, string>
        {
            ["thieulam"] = "Lệnh bài ra vào mật thất Thiếu Lâm.", ["vodang"] = "Lệnh bài ra vào mật thất Võ Đang.", ["ngami"] = "Lệnh bài ra vào mật thất Nga My.",
            ["caibang"] = "Lệnh bài ra vào mật thất Cái Bang.", ["duongmon"] = "Lệnh bài ra vào mật thất Đường Môn.", ["duonggia"] = "Dùng để ra vào mật thất Dương Môn.",
            ["ngudoc"] = "Lệnh bài để ra vào mật thất Ngũ Độc.",
        };
        /// <summary>Thẻ hiển thị của lệnh bài: tên, lời dẫn của JX2, chung một tranh (icon skius_008 của JX2)</summary>
        static readonly Dictionary<string, GoodsLook> LOOKS = Looks();
        static Dictionary<string, GoodsLook> Looks()
        {
            var r = new Dictionary<string, GoodsLook>();
            foreach (var kv in CARD)
                r[kv.Value.Key] = new GoodsLook { Name = kv.Value.Name, Kind = "Lệnh bài sư môn", Desc = DESC[kv.Key], Art = "lenh_bai_su_mon", Quality = 1 };
            return r;
        }
        /// <summary>Thẻ của một lệnh bài sư môn theo khóa c.Mats; khóa khác trả null</summary>
        public static GoodsLook Look(string id) => id != null && LOOKS.TryGetValue(id, out var l) ? l : null;
        /// <summary>Khóa c.Mats của mọi lệnh bài, theo thứ tự phái</summary>
        public static IEnumerable<string> CardKeys { get { foreach (var kv in CARD) yield return kv.Value.Key; } }

        /// <summary>Khóa c.Mats của bộ đếm (không đổi hình dạng save): điểm sư môn lúc phát lệnh bài gần nhất; ngày và số lần đổi; ngày ra cuốn hiếm gần nhất và số lần đổi từ đó</summary>
        public const string K_CARD_PTS = "hc_card_pts", K_DAY = "hc_day", K_N = "hc_n", K_RARE_DAY = "hc_rare_day", K_RARE_N = "hc_rare_n";

        /// <summary>
        /// Cửa hàng yếu quyết của hệ phái mới: id NPC chủ quầy → các hệ phái bán; giá mỗi cuốn (2.000.000 đồng JX2). Id theo map phái JX2;
        /// đất Đường Môn (305), Thúy Yên (404) là map có quái nên hai chủ quầy đó đứng ở Thành Đô, Đại Lý (Tools/Jx2Gen/jx2link.py, YQ_SHOP)
        /// </summary>
        public static readonly Dictionary<string, int[]> SHOP = new Dictionary<string, int[]>
        {
            ["jx305_yq"] = new[] { 31 }, ["jx509_yq"] = new[] { 23, 32 }, ["jx152_yq"] = new[] { 25, 26, 27 }, ["jx404_yq"] = new[] { 29, 30 },
        };
        public const double SHOP_PRICE = 2000000 * JX;
    }
}
