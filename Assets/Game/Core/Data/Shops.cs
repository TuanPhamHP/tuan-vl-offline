// Cửa hàng linh thạch: Linh Phường (linh thạch khóa) và Thiên Khố (linh thạch thường). Hàng theo mục 1 của
// docs/thiet-ke/giao-dien/vat-pham-linh-thach.md, giá theo mục 4 của docs/thiet-ke/kinh-te.md (chốt 19/12/2026). Chỉ là dữ liệu: món nào
// bán ở đâu, giá bao nhiêu. Tên, lời dẫn, tranh của món ở ItemLooks.GOODS_LOOKS; lệnh mua ở Sim/Game.Shop.cs.
using LacKiem.Core;

namespace LacKiem.Data
{
    /// <summary>Một món bày ở cửa hàng; Id là id tranh, cũng là khóa của ItemLooks.Goods</summary>
    public sealed class ShopGood
    {
        public string Id;
        /// <summary>Giá một món theo tiền của cửa hàng; null là chưa bán (giao diện hiện mờ với nhãn "Chưa bán"), hiện không món nào như vậy</summary>
        public double? Price;
        /// <summary>Giá đề xuất theo món cùng tầm, chờ chủ dự án duyệt (kinh-te.md mục 4); false là giá chủ dự án đã chốt theo ảnh mẫu</summary>
        public bool Proposed;
        /// <summary>Món của hệ thống Mật Tịch (mat-tich.md mục 3, 5): mua được trước, công dụng mở cùng hệ thống đó</summary>
        public bool MatTich;
    }

    public sealed class ShopDef
    {
        public string Id, Name;
        /// <summary>Tiền của cửa hàng: "lsK" là linh thạch khóa, "lsT" là linh thạch thường</summary>
        public string Cur;
        /// <summary>Tên tiền để ghi nhật ký và id tranh icon tiền (bản 128 px là &lt;CurArt&gt;_s)</summary>
        public string CurName, CurArt;
        /// <summary>Mọi món mua ra bị khóa: cất ở khóa Mats có tiền tố Shops.LOCK</summary>
        public bool Locks;
        public ShopGood[] Goods;
    }

    public static class Shops
    {
        public const string LINH_PHUONG = "linh_phuong", THIEN_KHO = "thien_kho";
        /// <summary>Tiền tố khóa Mats của món bị khóa (mua bằng linh thạch khóa), để hệ thống giao dịch sau này phân biệt được</summary>
        public const string LOCK = "k_";
        /// <summary>Số món nhiều nhất của một dòng trong một lần mua</summary>
        public const double BUY_MAX = 999;
        /// <summary>Giá linh thạch khóa ở Linh Phường bằng bấy nhiêu lần giá linh thạch của cùng món (tỉ lệ 100/10 chủ dự án đặt 18/12/2026)</summary>
        public const double LSK_RATE = 10;

        /// <summary>LsK: giá linh thạch khóa do chủ dự án đặt riêng, không theo LSK_RATE; null thì theo LSK_RATE</summary>
        sealed class Cost { public double LsT; public double? LsK; public bool Proposed, MatTich; }
        static Cost P(double lsT, bool proposed = false, bool matTich = false) => new Cost { LsT = lsT, Proposed = proposed, MatTich = matTich };

        /// <summary>
        /// Giá một món tính bằng linh thạch thường (chủ dự án chốt 19/12/2026, kinh-te.md mục 4). Giá ở ảnh mẫu tính bằng xu, 1 xu = 2 linh thạch.
        /// Nhóm đầu lấy thẳng từ ảnh mẫu; nhóm sau không có trong ảnh, là giá đề xuất theo món cùng tầm, chờ duyệt (cờ Proposed).
        /// Đổi giá thì sửa ở đây và ở kinh-te.md; ShopTests kiểm đúng từng số.
        /// </summary>
        static readonly JsMap<Cost> PRICE = new JsMap<Cost>
        {
            // Theo ảnh mẫu (xu × 2). Lõi Tái Thiết theo đan tẩy điểm 400 xu, Đá cường hóa bậc cao theo đá tinh luyện 30 xu
            ["tu_chan_yeu_quyet"] = P(12, false, true), ["tieu_nhan_sam"] = P(40, false, true), ["dai_nhan_sam"] = P(120, false, true),
            ["vo_ngan_thuy"] = P(400, false, true), ["nu_oa_tinh_thach"] = P(1600, false, true),
            ["loi_tai_thiet"] = P(800), ["da_cuong_hoa_cao"] = P(60),
            // Giá đề xuất, chờ duyệt
            ["bua_x2_kn"] = P(24, true), ["bua_may_man"] = P(36, true), ["bua_bao_ho"] = P(100, true), ["giay_giam_dinh"] = P(20, true),
            ["manh_mat_tich"] = P(50, true, true), ["mo_rong_tui"] = P(200, true), ["mo_rong_ruong"] = P(200, true),
            ["ngu_hanh_kim"] = P(140, true), ["ngu_hanh_moc"] = P(140, true), ["ngu_hanh_thuy"] = P(140, true),
            ["ngu_hanh_hoa"] = P(140, true), ["ngu_hanh_tho"] = P(140, true),
            ["manh_loi_luan_hoi"] = P(200, true), ["loi_luan_hoi"] = P(2000, true),
            // Đan ủy thác: chủ dự án đặt giá riêng cho từng quầy (19/12/2026), không theo luật nhân LSK_RATE
            [Economy.PILL] = new Cost { LsT = 10, LsK = 500 }, [Economy.PILL_DAI] = new Cost { LsT = 25, LsK = 1250 },
        };

        static ShopGood[] Stock(double rate, params string[] ids)
        {
            var r = new ShopGood[ids.Length];
            for (int i = 0; i < ids.Length; i++)
            {
                var c = PRICE[ids[i]]; bool lsK = rate != 1;
                r[i] = new ShopGood { Id = ids[i], Price = c == null ? (double?)null : lsK ? c.LsK ?? c.LsT * rate : c.LsT, Proposed = c != null && c.Proposed, MatTich = c != null && c.MatTich };
            }
            return r;
        }

        /// <summary>
        /// Linh Phường bán 13 món của mục 1 vat-pham-linh-thach.md, giá linh thạch khóa bằng LSK_RATE lần giá linh thạch. Thiên Khố bán
        /// quầy cố định cộng mảnh Lõi Luân Hồi, Lõi Luân Hồi và năm ngũ hành thạch (bán thẳng, chưa có cơ chế bày theo lượt).
        /// Hai món đan ủy thác (Bạch Câu Hoàn, Đại Bạch Câu Hoàn) bán ở cả hai quầy, đứng đầu vì là món dùng được ngay.
        /// Năm bìa mật tịch mat_tich_0..4 chỉ là tranh theo bậc, không phải món hàng, không bày ở đây.
        /// </summary>
        public static readonly ShopDef[] ALL =
        {
            new ShopDef
            {
                Id = LINH_PHUONG, Name = "Linh Phường", Cur = "lsK", CurName = "linh thạch khóa", CurArt = "linh_thach_khoa", Locks = true,
                Goods = Stock(LSK_RATE, Economy.PILL, Economy.PILL_DAI, "tu_chan_yeu_quyet", "tieu_nhan_sam", "dai_nhan_sam", "vo_ngan_thuy",
                    "bua_x2_kn", "bua_may_man", "da_cuong_hoa_cao", "bua_bao_ho", "giay_giam_dinh", "loi_tai_thiet", "manh_mat_tich", "mo_rong_tui", "mo_rong_ruong"),
            },
            new ShopDef
            {
                Id = THIEN_KHO, Name = "Thiên Khố", Cur = "lsT", CurName = "linh thạch", CurArt = "linh_thach", Locks = false,
                Goods = Stock(1, Economy.PILL, Economy.PILL_DAI, "tu_chan_yeu_quyet", "tieu_nhan_sam", "dai_nhan_sam", "vo_ngan_thuy", "nu_oa_tinh_thach",
                    "manh_loi_luan_hoi", "loi_luan_hoi", "ngu_hanh_kim", "ngu_hanh_moc", "ngu_hanh_thuy", "ngu_hanh_hoa", "ngu_hanh_tho"),
            },
        };

        public static ShopDef Of(string id)
        {
            foreach (var s in ALL) if (s.Id == id) return s;
            return null;
        }

        public static ShopGood Good(ShopDef s, string id)
        {
            if (s == null || id == null) return null;
            foreach (var g in s.Goods) if (g.Id == id) return g;
            return null;
        }

        /// <summary>Món đã là vật phẩm xếp chồng có sẵn trong Economy.MATS thì dùng lại khóa cũ (trùng sinh đọc c.Mats["loiLuanHoi"])</summary>
        static readonly JsMap<string> MAT_ALIAS = new JsMap<string> { ["loi_luan_hoi"] = "loiLuanHoi", ["loi_tai_thiet"] = "loiTaiThiet" };

        /// <summary>
        /// Mọi món đang bày ở ít nhất một quầy, theo thứ tự bày (Linh Phường rồi tới món chỉ có ở Thiên Khố). Túi đồ duyệt danh sách này
        /// để hiện món đang có.
        /// </summary>
        public static readonly string[] GOODS = AllGoods();
        /// <summary>Khóa c.Mats dựng sẵn của từng món trong GOODS (phần tự do, phần khóa), để giao diện đọc mỗi khung không cấp phát</summary>
        static readonly JsMap<string> FREE_KEY = Keys(false), LOCK_KEY = Keys(true);

        static string[] AllGoods()
        {
            var r = new System.Collections.Generic.List<string>();
            foreach (var s in ALL) foreach (var g in s.Goods) if (!r.Contains(g.Id)) r.Add(g.Id);
            return r.ToArray();
        }

        static JsMap<string> Keys(bool locked)
        {
            var m = new JsMap<string>();
            foreach (var id in GOODS) m[id] = (locked ? LOCK : "") + (MAT_ALIAS[id] ?? id);
            return m;
        }

        /// <summary>Khóa của món trong c.Mats: món thường dùng id (hoặc khóa cũ ở MAT_ALIAS), món bị khóa thêm tiền tố LOCK</summary>
        public static string MatKey(string id, bool locked) => (locked ? LOCK_KEY : FREE_KEY)[id] ?? (locked ? LOCK : "") + (MAT_ALIAS[id] ?? id);

        /// <summary>Món dùng được bằng nút "Dùng" trong Túi đồ (Game.UseGoods): hiện chỉ hai món đan ủy thác</summary>
        public static bool Usable(string id) => id == Economy.PILL || id == Economy.PILL_DAI;

        /// <summary>Món của hệ thống Mật Tịch (theo bảng giá)</summary>
        public static bool IsMatTich(string id) { var c = id == null ? null : PRICE[id]; return c != null && c.MatTich; }

        /// <summary>
        /// Dòng công dụng hiện trên thẻ món (cửa hàng và Túi đồ), số lấy từ hằng. inShop: thẻ ở cửa hàng, món chưa có công dụng thì
        /// nói thêm là mua trước được.
        /// </summary>
        public static string UseLine(string id, bool inShop)
        {
            string hours = Js.Num(Economy.OFFLINE_PILL_SECONDS / 3600);
            if (id == Economy.PILL) return "Dùng: cộng " + hours + " giờ treo máy lúc rời game.";
            if (id == Economy.PILL_DAI) return "Dùng: cộng " + hours + " giờ treo máy lúc rời game, kinh nghiệm trong thời gian đó nhân " + Js.Num(Economy.OFFLINE_DAI_XP).Replace('.', ',') + ".";
            if (id == "loi_luan_hoi") return "Dùng khi trùng sinh.";
            string tail = inShop ? "; mua trước thì cất trong hành trang." : ".";
            return (IsMatTich(id) ? "Dùng trong hệ thống Mật Tịch, sẽ mở ở bản sau" : "Công dụng sẽ mở ở bản sau") + tail;
        }
    }
}
