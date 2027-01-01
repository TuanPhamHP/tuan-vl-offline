// Thời trang (ngoại trang JX2, detail 108 nón, 109 áo, 110 quần), docs/thiet-ke/thoi-trang.md. Mẫu món ở Jx2Data/items.tsv (ô tt_mu, tt_ao,
// tt_quan, sinh bởi Tools/Jx2Gen/gen_items.py); tệp này là ô, luật và cách tạo món. Món ngoại trang không có chỉ số (trừ uẩn linh gắn
// thêm), không bán, không phân giải, không mòn, không rơi, auto không mặc; đè hình nón, áo, quần trong Chars.LookOf.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using Char = LacKiem.Sim.Char;

namespace LacKiem.Data
{
    /// <summary>Một món của tủ áo Thiên Biến Tiếu (collect/coat.txt): idx tủ, dáng, nhóm, mã mẫu ngoại trang, giá Điểm Tiếu Y ba hạn (−1 không bán), giá lấy ra (vàng JX2), Charm</summary>
    public sealed class CoatDef
    {
        public readonly int Idx, Body; public readonly string Group, T; public readonly double[] Sell; public readonly double Pop, Charm;
        public CoatDef(int idx, int body, string group, string t, double s0, double s1, double s2, double pop, double charm)
        {
            Idx = idx; Body = body; Group = group; T = t; Sell = new[] { s0, s1, s2 }; Pop = pop; Charm = charm;
        }
        /// <summary>Bán ở ít nhất một hạn</summary>
        public bool ForSale => Sell[0] > 0 || Sell[1] > 0 || Sell[2] > 0;
    }

    /// <summary>
    /// Một phối phương uẩn linh (collect/coat_enchants.txt): idx, nhóm, mã món uẩn linh (148/149/150), tên món, cấp món, ô ngoại trang gắn
    /// được, dòng item_attribute và cấp dòng, tiền (đồng JX2) và món đính kèm mỗi lần lấy ngoại trang ra khỏi tủ (mã g,d,p của JX2, số)
    /// </summary>
    public sealed class UlDef
    {
        public readonly int Idx, Lvl, ALv; public readonly string Group, T, Name, Slot, Attr; public readonly double Money; public readonly (string Id, int N)[] Items;
        public UlDef(int idx, string group, string t, string name, int lvl, string slot, string attr, int alv, double money, (string, int)[] items)
        {
            Idx = idx; Group = group; T = t; Name = name; Lvl = lvl; Slot = slot; Attr = attr; ALv = alv; Money = money; Items = items;
        }
    }

    /// <summary>
    /// Một tiệm đổi của server có hàng uẩn linh hay vật liệu uẩn linh (equip_shop.txt, sinh ở ThoiTrangData.UL_SHOPS): id equip_shop, loại (tb Tụ
    /// Bảo cấp 1–3, th Thiên Huyễn, tinh Tinh Hoa cấp 4–6, dv tiệm danh vọng, vl vật liệu), tên, mã hàng (uẩn linh "148_1", vật liệu mã JX2
    /// "2,1,30373") và mã đổi equip_shop_exchange của từng hàng
    /// </summary>
    public sealed class UlShopDef
    {
        public readonly int Id; public readonly string Kind, Name; public readonly string[] Wares; public readonly int[] Ex;
        public UlShopDef(int id, string kind, string name, string[] wares, int[] ex) { Id = id; Kind = kind; Name = name; Wares = wares; Ex = ex; }
    }

    /// <summary>
    /// Một mã đổi (equip_shop_exchange.txt): món trả (mã JX2 g,d,p và số), tiền (đồng JX2), danh vọng cần (task danh vọng, mốc; 0 là không
    /// cần), món nhận bị khóa (BangdingFlag), số đổi tối đa một lần (BatchNum)
    /// </summary>
    public sealed class UlExDef
    {
        public readonly int Id, Batch; public readonly (string Jx, int N)[] Items; public readonly double Money, Pop, PopMin; public readonly bool Bind;
        public UlExDef(int id, (string, int)[] items, double money, double pop, double popMin, bool bind, int batch)
        {
            Id = id; Items = items; Money = money; Pop = pop; PopMin = popMin; Bind = bind; Batch = batch;
        }
    }

    public static partial class ThoiTrang
    {
        /// <summary>Ba ô ngoại trang (JX2 ô 6, 7, 8): nón, áo, quần. Ngoài Items.SLOTS để đồ rơi, quà, auto không sinh ra ngoại trang</summary>
        public const string MU = "tt_mu", AO = "tt_ao", QUAN = "tt_quan";
        public static readonly string[] SLOTS = { MU, AO, QUAN };
        /// <summary>Tên phần của ô (thẻ đồ "Ngoại trang · Nón")</summary>
        public static string PartName(string slot) => slot == MU ? "Nón" : slot == AO ? "Áo" : slot == QUAN ? "Quần" : TrangSuc.PartName(slot);
        /// <summary>
        /// Khóa c.Mats: K_HIDE 1 là đang tắt "Hiển thị ngoại trang" (mặc định bật, tài liệu mục 3); K_NID là bộ đếm id món ngoại trang (mục 2:
        /// không lấy c.NextId để quà bái sư không làm lệch hạt giống dòng của đồ rơi sau đó)
        /// </summary>
        public const string K_HIDE = "tt_an", K_NID = "tt_nid";
        /// <summary>Id món ngoại trang bắt đầu từ đây (c.NextId của đồ thường không bao giờ tới)</summary>
        public const double ID0 = 1e9;
        /// <summary>Mẫu yêu cầu "Tân thủ không thể dùng" (cột rsect của bảng mẫu)</summary>
        public const string NOT_TANTHU = "notanthu";

        /// <summary>Ô ngoại trang, kể cả ba ô trang sức đeo hông (TrangSuc.SLOTS, đợt 2 vòng T9) theo cùng luật: không chỉ số, không bán, khóa, có hạn</summary>
        public static bool IsSlot(string s) => s == MU || s == AO || s == QUAN || TrangSuc.IsSlot(s);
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

        /// <summary>Món mẫu để xem trước ở cửa hàng, tủ áo (không tăng bộ đếm id, không vào túi)</summary>
        public static Item Preview(ItemTpl t, double? exp = null)
        {
            double dur = t.Dur > 0 ? t.Dur : 10;
            return new Item { Id = 0, Slot = t.Slot, T = t.Id, Lvl = Math.Max(1, t.Lvl), Q = 0, Name = t.Name, Affix = new List<Affix>(), Dur = dur, DurMax = dur, Bind = true, Exp = exp };
        }

        /* ---------- Hạn dùng (tài liệu mục 4) ---------- */
        public const double DAY_MS = 86400e3;
        /// <summary>Ba hạn mua ở tủ áo (nút txtSellType_0..2 của client): 1 Tuần, 1 Tháng, Vĩnh cửu (−1); mua Vĩnh cửu nhận bản 30 ngày và lưu vào tủ (cẩm nang VNG 05/05/2016)</summary>
        public static readonly double[] SELL_DAYS = { 7, 30, -1 };
        public static readonly string[] SELL_NAME = { "1 Tuần", "1 Tháng", "Vĩnh cửu" };
        /// <summary>Món lấy ra khỏi tủ áo có hạn 30 ngày, khóa (item_yunling_box.lua _about)</summary>
        public const double POP_DAYS = 30;
        /// <summary>Giây game giữa hai lần xét hết hạn (Game.TtTick)</summary>
        public const double EXP_CHECK_S = 5;

        /* ---------- Tủ áo Thiên Biến Tiếu (tài liệu mục 6) ---------- */
        /// <summary>Bảng giao diện Tủ áo</summary>
        public const string PANEL = "tuao";
        /// <summary>Món Tủ áo Thiên Biến Tiếu 2/1/30494 (dùng là mở bảng), Vé Tiếu Y Vàng, Bạc, Đồng 2/1/30491–30493</summary>
        public const string BOX = "tu_ao_tbt", VE_VANG = "ve_tieu_y_vang", VE_BAC = "ve_tieu_y_bac", VE_DONG = "ve_tieu_y_dong";
        /// <summary>Điểm Tiếu Y của mỗi vé (item_yunling_qianbianquan.lua)</summary>
        public static double VePts(string id) => id == VE_VANG ? 1000 : id == VE_BAC ? 100 : id == VE_DONG ? 10 : 0;
        /// <summary>Khóa c.Mats: đã nhận tủ lần đầu (show_yunling_box_login_message), Điểm Tiếu Y, món idx đã lưu trong tủ, phối phương uẩn linh đã lưu</summary>
        public const string K_BOX = "tt_box", K_PTS = "tieu_y";
        public static string KeyCoat(int idx) => "ta_" + idx;
        public static string KeyUl(int idx) => "ul_" + idx;
        /// <summary>Số món uẩn linh idx đang giữ trong ngăn Uẩn Linh của tủ áo (mua ở tiệm uẩn linh, chưa gắn, chưa lưu phối phương)</summary>
        public static string KeyUlN(int idx) => "uln_" + idx;
        /// <summary>
        /// Nguồn Vé Tiếu Y [Đ] (server phát qua thẻ VIP, hộp đền bù, sự kiện, Tỷ võ mà game chưa có): Rương Vàng Boss thế giới mỗi ngày và Túi cao
        /// thủ Boss sư môn, mỗi lần gieo một lần: (xác suất Đồng, Bạc, Vàng). Vé Vàng chỉ ở Túi cao thủ, bằng xác suất Bạc nhân 245/1000 theo
        /// "Sư môn phong thưởng bảo rương" của Đại Hội Tỷ Võ (biwudahui/tournament/item/item_box.lua tFactionBox_Free: Vàng 245, Bạc 1000)
        /// </summary>
        public static readonly (double Dong, double Bac, double Vang) VE_WB = (0.30, 0.05, 0), VE_BSM = (0.20, 0.03, 0.03 * 245 / 1000);
        /// <summary>Ba phối phương Sơ chiến tự học khi nhận tủ (get_qianbian_box: SetPlayerCollectionData(2, 1..3, 1))</summary>
        public static readonly int[] UL_FREE = { 1, 2, 3 };

        /* ---------- Ngự Các (tài liệu mục 5): gói ngoại trang ---------- */
        /// <summary>
        /// Ba gói VIP 2/1/30557–30559 (Âm Hồn Kim, Tương Kiến Hoan, Thiếu Niên Du): dùng thì lưu thẳng ba món vào tủ áo, vĩnh viễn
        /// (item_collection_coat.lua: idx 145–147, 148–150, 151–153); 600 xu ở Kỳ Trân Các
        /// </summary>
        public const string VIP_AH = "tt_vip_am_hon_kim", VIP_TKH = "tt_vip_tuong_kien_hoan", VIP_TND = "tt_vip_thieu_nien_du";
        public const double VIP_XU = 600;
        public static int[] VipIdx(string id) => id == VIP_AH ? new[] { 145, 146, 147 } : id == VIP_TKH ? new[] { 148, 149, 150 } : id == VIP_TND ? new[] { 151, 152, 153 } : null;
        /// <summary>Khiêm Vũ Ngoại Trang Bao 2/1/3384 (xianyuwaizhuang.lua): dáng 1 một áo 109/505, dáng 3 nón 108/485, áo 109/503 (quần 110/225 client thiếu mảnh); 200 xu, hạn 30 ngày</summary>
        public const string KHIEM_VU = "tt_khiem_vu_bao";
        public const double KHIEM_VU_XU = 200, KHIEM_VU_DAYS = 30;
        public static string[] KhiemVu(int body) => body == 3 ? new[] { "108_485", "109_503" } : new[] { "109_505" };
        /// <summary>
        /// Rương y phục, rương trang sức hôn lễ 2/1/552, 551 (Ngự Các mục Tình Duyên, 100 xu). Theo script của server (item_billing/
        /// xinhunlifubao.lua, xinhuntoushibao.lua, đợt 2 vòng T4): phải đã vào phái; rương y phục ra áo 109/(cột 4 + dáng − 1), rương trang sức ra
        /// mũ 108/(cột 3 + dáng − 1) theo bảng tCloth_Faction của bảy phái 1–7 (tân lang dáng 1, tân nương dáng 3); không đặt hạn nên món vĩnh
        /// viễn. Côn Lôn, Minh Giáo, Thúy Yên (phái 8–10) không có dòng trong bảng: rương trang sức từ chối, rương y phục server lỗi, game từ chối
        /// cả hai [Đ]
        /// </summary>
        public const string HL_Y = "ruong_y_phuc_hon_le", HL_TS = "ruong_trang_suc_hon_le";
        /// <summary>Rương lễ phục chủ hôn 2/1/553 (zhuhunlifubao.lua, đợt 2 vòng T4): không cần phái, ra 109/(241 + dáng − 1) Chủ hôn lễ phục, vĩnh viễn</summary>
        public const string HL_CH = "ruong_le_phuc_chu_hon";
        public const double HL_XU = 100;
        /// <summary>tCloth_Faction: phái → (cột 3 mũ, cột 4 áo) của dáng 1</summary>
        static readonly Dictionary<string, (int Mu, int Ao)> HL_SECT = new Dictionary<string, (int, int)>
        {
            ["thieulam"] = (167, 213), ["vodang"] = (171, 217), ["ngami"] = (175, 221), ["caibang"] = (179, 225), ["duongmon"] = (183, 229),
            ["duonggia"] = (187, 233), ["ngudoc"] = (191, 237),
        };
        /// <summary>Mẫu món mở ra từ rương hôn lễ id theo dáng, phái; null là phái không có (Tân Thủ, phái 8–10)</summary>
        public static string HonLe(string id, int body, string sect)
        {
            if (id == HL_CH) return "109_" + (241 + (body == 3 ? 2 : 0));
            if (sect == null || !HL_SECT.TryGetValue(sect, out var p)) return null;
            int b = body == 3 ? 2 : 0;
            return id == HL_Y ? "109_" + (p.Ao + b) : id == HL_TS ? "108_" + (p.Mu + b) : null;
        }
        /// <summary>Món hàng của tính năng (Túi đồ, Ngự Các); BOX và vé không bán ở Ngự Các (server không bán)</summary>
        public static readonly string[] GOODS = { BOX, VE_VANG, VE_BAC, VE_DONG, VIP_AH, VIP_TKH, VIP_TND, KHIEM_VU, HL_Y, HL_TS, HL_CH };
        public static bool IsGoods(string id) => id != null && Array.IndexOf(GOODS, id) >= 0;
        /// <summary>
        /// Tên, loại, lời dẫn (other.txt của server) và icon (atlas goods-icons, Tools/Jx2Gen/gen_goods.py: ô 94 tủ áo, 95–97 ba vé, 98–100 ba
        /// gói VIP, 101 Khiêm Vũ; hai rương hôn lễ dùng chung ô 6 như Hoàng Kim bảo rương vì cùng tranh secr_001a0) của món hàng thời trang
        /// </summary>
        public static readonly Dictionary<string, GoodsLook> LOOKS = new Dictionary<string, GoodsLook>
        {
            [BOX] = new GoodsLook { Name = "Tủ áo Thiên Biến Tiếu", Kind = "Tủ áo", Desc = "Dùng điểm thưởng để đổi lấy các loại ngoại trang; nơi lưu ngoại trang vĩnh viễn và quản lý điểm quyến rũ.", Art = "jx2goods:94", Quality = 3 },
            [VE_VANG] = new GoodsLook { Name = "Vé Tiếu Y Vàng", Kind = "Vé", Desc = "Vé Tiếu Y Vàng có thể đổi 1000 điểm thưởng (sử dụng trong Tủ áo Thiên Biến Tiếu).", Art = "jx2goods:95", Quality = 3 },
            [VE_BAC] = new GoodsLook { Name = "Vé Tiếu Y Bạc", Kind = "Vé", Desc = "Vé Tiếu Y Bạc có thể đổi 100 điểm thưởng (sử dụng trong Tủ áo Thiên Biến Tiếu).", Art = "jx2goods:96", Quality = 2 },
            [VE_DONG] = new GoodsLook { Name = "Vé Tiếu Y Đồng", Kind = "Vé", Desc = "Vé Tiếu Y Đồng có thể đổi 10 điểm thưởng (sử dụng trong Tủ áo Thiên Biến Tiếu).", Art = "jx2goods:97", Quality = 1 },
            [VIP_AH] = new GoodsLook { Name = "Ngoại trang VIP Ảm Hồn Kim", Kind = "Gói ngoại trang", Desc = "Dùng là thêm vào tủ áo bộ ngoại trang Ảm Hồn Kim đúng với dáng người, hiệu quả vĩnh viễn.", Art = "jx2goods:98", Quality = 3 },
            [VIP_TKH] = new GoodsLook { Name = "Ngoại trang VIP Tương Kiến Hoan", Kind = "Gói ngoại trang", Desc = "Dùng là thêm vào tủ áo bộ ngoại trang Tương Kiến Hoan đúng với dáng người, hiệu quả vĩnh viễn.", Art = "jx2goods:99", Quality = 3 },
            [VIP_TND] = new GoodsLook { Name = "Ngoại trang VIP Thiếu Niên Du", Kind = "Gói ngoại trang", Desc = "Dùng là thêm vào tủ áo bộ ngoại trang Thiếu Niên Du đúng với dáng người, hiệu quả vĩnh viễn.", Art = "jx2goods:100", Quality = 3 },
            [KHIEM_VU] = new GoodsLook { Name = "Khiêm Vũ Ngoại Trang Bao", Kind = "Gói ngoại trang", Desc = "Dùng là nhận được bộ ngoại trang Khiêm Vũ (hạn 30 ngày).", Art = "jx2goods:101", Quality = 2 },
            [HL_Y] = new GoodsLook { Name = "Rương y phục (hôn lễ)", Kind = "Rương", Desc = "Rương của Thẩm Điện Điện, chứa lễ phục tân hôn theo môn phái.", Art = "jx2goods:6", Quality = 2 },
            [HL_TS] = new GoodsLook { Name = "Rương trang sức (hôn lễ)", Kind = "Rương", Desc = "Rương của Thẩm Điện Điện, chứa nón tân hôn theo môn phái.", Art = "jx2goods:6", Quality = 2 },
            [HL_CH] = new GoodsLook { Name = "Rương lễ phục chủ hôn", Kind = "Rương", Desc = "Lễ bao chủ hôn, bên trong chứa lễ phục chủ hôn.", Art = "jx2goods:6", Quality = 2 },
        };
        public static GoodsLook Look(string id) => id != null && LOOKS.TryGetValue(id, out var l) ? l : null;

        /* ---------- Vật liệu uẩn linh (tài liệu mục 8) ---------- */
        /// <summary>
        /// Cổ Linh Ngọc 2/1/30369, Khắc bản 2/1/30373, Thiên Huyễn Khắc Bản cấp 1–3 2/1/30406–30408, Tinh Hoa Uẩn Linh cấp 4–6 2/1/30666–30668
        /// (other.txt): món hàng xếp chồng trong c.Mats, không bán ở Ngự Các; nút Mở ở Túi đồ mở thẻ Uẩn Linh của Tủ áo (server: dùng Cổ Linh
        /// Ngọc, Thiên Huyễn Khắc Bản, Tinh Hoa thì mở tiệm đổi tương ứng)
        /// </summary>
        public const string CO_LINH_NGOC = "co_linh_ngoc", KHAC_BAN = "khac_ban", TH_KB1 = "thien_huyen_kb1", TH_KB2 = "thien_huyen_kb2", TH_KB3 = "thien_huyen_kb3",
            TINH_HOA4 = "tinh_hoa_ul4", TINH_HOA5 = "tinh_hoa_ul5", TINH_HOA6 = "tinh_hoa_ul6";
        public static readonly string[] UL_MATS = { CO_LINH_NGOC, KHAC_BAN, TH_KB1, TH_KB2, TH_KB3, TINH_HOA4, TINH_HOA5, TINH_HOA6 };
        public static bool IsUlMat(string id) => id != null && Array.IndexOf(UL_MATS, id) >= 0;
        /// <summary>
        /// Túi Uẩn Linh tự chọn cấp 6, 7 (quà Tiêu Linh Thạch tháng 30 vạn, 90 vạn; chủ dự án chốt 02/01/2027, server không có [Đ]): mở ở thẻ túi
        /// trong Túi đồ, chọn nón, áo hay quần rồi một uẩn linh có tác dụng đúng cấp túi; uẩn linh vào ngăn Uẩn Linh của Tủ áo như đổi ở tiệm
        /// (Game.TtUlTcOpen). Cấp 6 vốn đổi bằng 16 Tinh Hoa, cấp 7 chỉ có ở tiệm danh vọng nên cần túi này
        /// </summary>
        public static readonly string[] UL_TC = { "tui_uan_linh_tc6", "tui_uan_linh_tc7" };
        static readonly int[] UL_TC_LV = { 6, 7 };
        /// <summary>Cấp của Túi Uẩn Linh tự chọn id; 0 khi không phải</summary>
        public static int UlTcLv(string id) { int i = id == null ? -1 : Array.IndexOf(UL_TC, id); return i < 0 ? 0 : UL_TC_LV[i]; }
        /// <summary>Túi Uẩn Linh tự chọn cấp lv; cấp không có túi thì null</summary>
        public static string UlTc(int lv) { int i = Array.IndexOf(UL_TC_LV, lv); return i < 0 ? null : UL_TC[i]; }
        /// <summary>
        /// Uẩn linh chọn được ở túi tự chọn cấp lv, ô slot: phối phương đúng cấp, đúng ô, có tác dụng; mỗi mã món một dòng (dòng đầu của mã như
        /// UlOfT, đúng dòng tiệm trao khi đổi)
        /// </summary>
        public static List<UlDef> UlTcRows(int lv, string slot)
        {
            var r = new List<UlDef>();
            foreach (var u in ULS) if (u.Lvl == lv && u.Slot == slot && UlOfT(u.T) == u && UlLive(u)) r.Add(u);
            return r;
        }
        /// <summary>Tên, loại, lời dẫn (other.txt của server) và icon (atlas goods-icons ô 107–114, Tools/Jx2Gen/gen_goods.py) của vật liệu uẩn linh</summary>
        static readonly bool MatLooks = AddMatLooks();
        static bool AddMatLooks()
        {
            LOOKS[CO_LINH_NGOC] = new GoodsLook { Name = "Cổ Linh Ngọc", Kind = "Thần bí", Desc = "Có thể đổi nhiều loại đạo cụ hiếm.", Art = "jx2goods:107", Quality = 3 };
            LOOKS[KHAC_BAN] = new GoodsLook { Name = "Khắc bản", Kind = "Nguyên liệu", Desc = "Nguyên liệu chế tạo đạo cụ Uẩn Linh cao cấp.", Art = "jx2goods:108", Quality = 2 };
            for (int i = 1; i <= 3; i++)
                LOOKS[i == 1 ? TH_KB1 : i == 2 ? TH_KB2 : TH_KB3] = new GoodsLook { Name = "Thiên Huyễn Khắc Bản cấp " + i, Kind = "Khắc bản", Desc = "Đổi bộ vị thuộc tính Uẩn Linh cấp " + i + ".", Art = "jx2goods:" + (108 + i), Quality = i < 3 ? 2 : 3 };
            for (int i = 4; i <= 6; i++)
                LOOKS[TinhHoa(i)] = new GoodsLook { Name = "Tinh Hoa Uẩn Linh Cấp " + i, Kind = "Nguyên liệu", Desc = "Thu thập đủ 16 cái, sẽ đổi được 1 Uẩn Linh Cấp " + i + ".", Art = "jx2goods:" + (108 + i), Quality = 3 };
            // Túi Uẩn Linh tự chọn: tên, lời dẫn tạm của agent code, icon mượn ô Tinh Hoa Uẩn Linh cấp 6 (giao-dien/thoi-trang.md mục Chưa chốt)
            for (int i = 0; i < UL_TC.Length; i++)
                LOOKS[UL_TC[i]] = new GoodsLook { Name = "Túi Uẩn Linh tự chọn cấp " + UL_TC_LV[i], Kind = "Thần bí", Desc = $"Túi chứa 1 Uẩn Linh cấp {UL_TC_LV[i]}, mở ra tự chọn nón, áo hay quần và thuộc tính.", Art = "jx2goods:114", Quality = UL_TC_LV[i] >= 7 ? 4 : 3 };
            return true;
        }
        /// <summary>Tinh Hoa Uẩn Linh cấp lvl (4–6); cấp khác null</summary>
        public static string TinhHoa(int lvl) => lvl == 4 ? TINH_HOA4 : lvl == 5 ? TINH_HOA5 : lvl == 6 ? TINH_HOA6 : null;
        /// <summary>Món hàng của game ứng với mã JX2 "g,d,p" của bảng đổi, bảng phối phương; null là game chưa có món đó</summary>
        public static string GoodsOfJx(string jx)
        {
            switch (jx)
            {
                case "2,1,30368": return TrangBiBo.CO_LINH;
                case "2,1,30369": return CO_LINH_NGOC;
                case "2,1,30373": return KHAC_BAN;
                case "2,1,30406": return TH_KB1;
                case "2,1,30407": return TH_KB2;
                case "2,1,30408": return TH_KB3;
                case "2,1,30666": return TINH_HOA4;
                case "2,1,30667": return TINH_HOA5;
                case "2,1,30668": return TINH_HOA6;
                case "2,1,30499": return VanSuc.HUAN_CHUONG;
                case "2,1,30497": return TrangBiBo.MA_TINH;
                case "2,95,2084": return VanSuc.HAO_HIEP;
            }
            return null;
        }
        /// <summary>
        /// Tên ba danh vọng của tiệm 3074–3076 (task 3327–3329, settings/pop/pop_data.txt) và khóa c.Mats của chúng. Danh vọng ghi ở khóa này
        /// do Game.DanhVong.cs (docs/thiet-ke/danh-vong.md), nên hàng của ba tiệm mở theo danh vọng phe
        /// </summary>
        public static string PopName(double task) => task == 3327 ? "Thiên Hành Tiêu Cục" : task == 3328 ? "Lục Phiến Môn" : task == 3329 ? "Tụ Bảo Trai" : "danh vọng";
        public static string KeyPop(double task) => "dv_" + Js.Num(task);
        /// <summary>Dòng công dụng ở thẻ món hàng (Shops.UseLine)</summary>
        public static string UseLine(string id)
        {
            if (id == BOX) return "Mở: xem, mua, lưu ngoại trang bằng Điểm Tiếu Y; món vĩnh viễn lưu trong tủ lấy ra không giới hạn lần (mỗi lần hạn 30 ngày).";
            if (VePts(id) > 0) return "Dùng: cộng " + Js.Grp(VePts(id)) + " Điểm Tiếu Y để mua ngoại trang ở Tủ áo.";
            if (VipIdx(id) != null) return "Dùng: lưu ba món nón, áo, quần của bộ vào Tủ áo, vĩnh viễn.";
            if (id == KHIEM_VU) return "Dùng: nhận bộ ngoại trang Khiêm Vũ theo dáng người, hạn " + Js.Grp(KHIEM_VU_DAYS) + " ngày.";
            if (id == HL_CH) return "Dùng: nhận lễ phục chủ hôn theo dáng người, vĩnh viễn.";
            if (id == HL_Y || id == HL_TS) return "Dùng (đã vào phái, trừ Côn Lôn, Minh Giáo, Thúy Yên): nhận " + (id == HL_Y ? "lễ phục" : "mão") + " tân hôn của môn phái theo dáng người, vĩnh viễn.";
            if (id == CO_LINH_NGOC) return "Đổi uẩn linh cấp 2 (10 viên), cấp 3 (50 viên) cùng Khắc bản ở thẻ Uẩn Linh của Tủ áo.";
            if (id == KHAC_BAN) return "Lưu uẩn linh cấp 2 trở lên thành phối phương; cùng Cổ Linh Ngọc đổi uẩn linh cấp 2, 3.";
            int th = id == TH_KB1 ? 1 : id == TH_KB2 ? 2 : id == TH_KB3 ? 3 : 0;
            if (th > 0) return "Đổi 1 uẩn linh cấp " + th + " (nón, áo hay quần) ở thẻ Uẩn Linh của Tủ áo.";
            int lv = id == TINH_HOA4 ? 4 : id == TINH_HOA5 ? 5 : id == TINH_HOA6 ? 6 : 0;
            if (lv > 0) return "16 viên đổi 1 uẩn linh cấp " + lv + "; đính kèm phối phương cấp " + lv + " khi lấy ngoại trang ra khỏi tủ.";
            int tc = UlTcLv(id);
            if (tc > 0) return "Mở ở thẻ túi trong Túi đồ: chọn nón, áo hay quần rồi một uẩn linh cấp " + tc + ", uẩn linh vào ngăn Uẩn Linh của Tủ áo.";
            return null;
        }
        /// <summary>Giá xu ở Ngự Các (ib.txt); 0 là không bán</summary>
        public static double Xu(string id) => id == VIP_AH || id == VIP_TKH || id == VIP_TND ? VIP_XU : id == KHIEM_VU ? KHIEM_VU_XU : id == HL_Y || id == HL_TS || id == HL_CH ? HL_XU : 0;

        /* ---------- Bái sư, NPC phái mới (tài liệu mục 5) ---------- */
        /// <summary>
        /// Quà bái sư (script/task/faction/faction_main_*.lua): phái → (áo, nón) dáng 1 và dáng 3; null là phái không có bản dáng đó. Côn Lôn,
        /// Minh Giáo, Thúy Yên không có quà trong script
        /// </summary>
        public static (string Ao, string Mu)? SectGift(string sect, int body)
        {
            switch (sect)
            {
                case "thieulam": return body == 1 ? ("109_73", "108_73") : ((string, string)?)null;
                case "vodang": return body == 1 ? ("109_74", "108_74") : ("109_82", "108_82");
                case "caibang": return body == 1 ? ("109_75", "108_75") : ("109_83", "108_83");
                case "duongmon": return body == 1 ? ("109_76", "108_76") : ("109_84", "108_84");
                case "ngami": return body == 3 ? ("109_81", "108_81") : ((string, string)?)null;
                case "duonggia": return body == 1 ? ("109_105", "108_105") : ("109_107", "108_107");
                case "ngudoc": return body == 1 ? ("109_125", "108_123") : ("109_127", "108_125");
            }
            return null;
        }
        /// <summary>
        /// NPC phái mới bán nón, áo phái theo settings/buysell.txt của server (đợt 2 vòng T4): Mai Bất Dung (Côn Lôn, buysell 112) 530–531 (dáng
        /// 1, 2: game chỉ có dáng 1), Phương Thất Phật (Minh Giáo, buysell 116) 534–537, Hà Hài (Thúy Yên, buysell 120) 532–533 "Lâm Lang Sức",
        /// "Loan Thái Y" (dáng 3, 4: game chỉ có dáng 3); giá 10.000 đồng JX2 (1 vàng). Dáng không có hàng thì null
        /// </summary>
        public static string[] SectWares(string npcId, int body)
        {
            if (npcId == "jx509_yq") return body == 1 ? new[] { "108_530", "109_530" } : null;
            if (npcId == "jx404_yq") return body == 3 ? new[] { "108_532", "109_532" } : null;
            if (npcId == "jx152_yq") return body == 3 ? new[] { "108_536", "109_536" } : new[] { "108_534", "109_534" };
            return null;
        }
        public const double SECT_WARE_VANG = 1;

        /* ---------- Tra bảng tủ áo, uẩn linh ---------- */
        static Dictionary<string, CoatDef> coatByT; static Dictionary<long, CoatDef> coatByIdx; static Dictionary<int, UlDef> ulByIdx; static Dictionary<string, UlDef> ulByT;
        static Dictionary<int, UlShopDef> shopById; static Dictionary<int, UlExDef> exById;
        static void Index()
        {
            if (coatByT != null) return;
            var a = new Dictionary<string, CoatDef>(); var b = new Dictionary<long, CoatDef>(); var u = new Dictionary<int, UlDef>(); var ut = new Dictionary<string, UlDef>();
            var sh = new Dictionary<int, UlShopDef>(); var ex = new Dictionary<int, UlExDef>();
            foreach (var x in COATS) { a[x.T] = x; b[x.Idx * 10L + x.Body] = x; }
            foreach (var x in ULS) { u[x.Idx] = x; if (!ut.ContainsKey(x.T)) ut[x.T] = x; }
            foreach (var x in UL_SHOPS) sh[x.Id] = x;
            foreach (var x in UL_EX) ex[x.Id] = x;
            ulByIdx = u; ulByT = ut; shopById = sh; exById = ex; coatByIdx = b; coatByT = a;
        }
        /// <summary>Dòng tủ áo của mẫu ngoại trang t; null là món không thu vào tủ được</summary>
        public static CoatDef CoatOfT(string t) { Index(); return t != null && coatByT.TryGetValue(t, out var x) ? x : null; }
        /// <summary>Dòng tủ áo idx của dáng body (1, 3)</summary>
        public static CoatDef Coat(int idx, int body) { Index(); return coatByIdx.TryGetValue(idx * 10L + body, out var x) ? x : null; }
        public static UlDef Ul(int idx) { Index(); return ulByIdx.TryGetValue(idx, out var x) ? x : null; }
        public static UlShopDef UlShop(int id) { Index(); return shopById.TryGetValue(id, out var x) ? x : null; }
        public static UlExDef UlEx(int id) { Index(); return exById.TryGetValue(id, out var x) ? x : null; }
        /// <summary>Dáng người của nhân vật (JX2 GetBody): nam tiêu chuẩn 1, nữ gợi cảm 3</summary>
        public static int BodyOf(Char c) => c?.Gender == "nu" ? 3 : 1;

        /* ---------- Uẩn Linh (tài liệu mục 8, 9) ---------- */
        /// <summary>
        /// Hiệu ứng của phối phương u theo khóa chỉ số của game: dòng item_attribute u.Attr cấp u.ALv qua Jx2Attrs.Line (khóa theo MAGIC, loại theo
        /// CURVE), trị bảng chia 10 như đồ JX2 khác rồi nhân FIXED_K như dòng cố định của đồ thường (tài liệu mục 9: bản gốc quá mạnh với thang
        /// tiềm năng của game). Hiệu ứng game chưa có (dòng kích hoạt khi đánh, bị đánh) thì bỏ; rỗng là uẩn linh chưa có tác dụng
        /// </summary>
        public static List<Affix> UlEffect(UlDef u)
        {
            if (u == null || !Jx2Attrs.Loaded) return new List<Affix>();
            // Uẩn linh chuyển sinh tầng 9, 10 (idx từ 1000, thoi-trang.md mục 15 vòng T7): nhiều dòng "mã:cấp" của item_inhesion_attr
            if (u.Attr != null && u.Attr.IndexOf(':') > 0) return ChuyenSinhTrang.Effect(u.Attr);
            return Jx2Attrs.Line(Jx2Attrs.Get(u.Attr), u.ALv, 0.5, 1, Jx2Attrs.FIXED_K, true);
        }
        /// <summary>Phối phương có tác dụng trong game (bày ở tiệm, cho gắn)</summary>
        public static bool UlLive(UlDef u) => UlEffect(u).Count > 0;
        /// <summary>Tên ngắn của nhóm (phần trước dấu hai chấm của GroupName: "Liệt nham")</summary>
        public static string UlShort(UlDef u) { var g = u?.Group ?? ""; int i = g.IndexOf(':'); var s = (i > 0 ? g.Substring(0, i) : g).Trim(); return s.Length > 0 ? char.ToUpperInvariant(s[0]) + s.Substring(1) : s; }
        /// <summary>
        /// Tiệm đổi uẩn linh theo bảng server (ThoiTrangData.UL_SHOPS, tài liệu mục 8): Tụ Bảo 3004–3012 (cấp 1 40 Cổ Linh Thạch; cấp 2 10 Cổ
        /// Linh Ngọc + 10 Khắc bản; cấp 3 50 + 50; menu equip_shop_talk.lua của Hắc Tổng Quản, Nhậm Doanh Doanh ở Phượng Tường), Thiên Huyễn
        /// 3013–3021 (1 Thiên Huyễn Khắc Bản cùng cấp), Tinh Hoa 3040–3042 (16 Tinh Hoa cùng cấp, cấp 4–6), tiệm danh vọng 3074–3076 (cấp 7,
        /// Tinh Hoa; khóa vì game chưa có ba danh vọng đó), tiệm vật liệu 3001, 3029, 3026 (Khắc bản bằng Cổ Linh Thạch hay Huân chương anh hùng,
        /// Thiên Huyễn Khắc Bản bằng Ma Tinh). Hạn 720 giờ của món uẩn linh bỏ vì uẩn linh nằm trong ngăn tủ áo [Đ]. Đặt ở thẻ Uẩn Linh của
        /// Tủ áo, không cần đứng gần NPC [Đ] (server mở bằng menu NPC hay bằng cách dùng vật liệu ở bất cứ đâu)
        /// </summary>
        public static readonly string[] UL_KINDS = { "tb", "th", "tinh", "dv", "vl" };
        /// <summary>Phối phương của hàng t của tiệm (null là hàng vật liệu "g,d,p")</summary>
        public static UlDef UlOfWare(string t) => t == null || t.IndexOf(',') >= 0 ? null : UlOfT(t);
        /// <summary>Cấp của tiệm (cấp uẩn linh đầu tiên của tiệm; tiệm chỉ có vật liệu là 0)</summary>
        public static int UlShopLvl(UlShopDef s) { if (s != null) foreach (var t in s.Wares) { var u = UlOfWare(t); if (u != null) return u.Lvl; } return 0; }
        /// <summary>Ô ngoại trang của tiệm (mọi hàng uẩn linh cùng phần); tiệm lẫn phần hay chỉ vật liệu là null</summary>
        public static string UlShopSlot(UlShopDef s)
        {
            string r = null; if (s == null) return null;
            foreach (var t in s.Wares) { var u = UlOfWare(t); if (u == null) continue; if (r == null) r = u.Slot; else if (r != u.Slot) return null; }
            return r;
        }
        /// <summary>Giá cũ của tiệm cấp 1 (đổi 30026: 40 Cổ Linh Thạch), giữ cho chữ và test</summary>
        public const double UL1_CL = 40;
        /// <summary>Phối phương có mã món t (148/149/150_particular)</summary>
        public static UlDef UlOfT(string t) { Index(); return t != null && ulByT.TryGetValue(t, out var u) ? u : null; }
        /// <summary>
        /// Giá lưu uẩn linh thành phối phương trong tủ (cixiuwenshi.lua t_collect_consume) theo cấp món: vàng JX2 và số Khắc bản 2/1/30373
        /// (cấp 1 10 vàng; cấp 2 20 vàng 2 Khắc bản; cấp 3 40, 4; cấp 4 5, 10; cấp 5 100, 20; cấp 6 900, 40; cấp 7 1.000, 50). Cấp 8 không có
        /// trong bảng: lấy như cấp 7 [Đ]
        /// </summary>
        public static (double Vang, int KhacBan) UlLearnCost(int lvl) => lvl <= 1 ? (10, 0) : lvl == 2 ? (20, 2) : lvl == 3 ? (40, 4) : lvl == 4 ? (5, 10) : lvl == 5 ? (100, 20) : lvl == 6 ? (900, 40) : (1000, 50);
        /// <summary>Uẩn linh cấp 7 trở lên khảm thẳng lên ngoại trang hạn trên 60 ngày (hay vĩnh viễn) thì hạn còn 60 ngày</summary>
        public const int UL_LONG_LVL = 7; public const double UL_LONG_DAYS = 60;
        /// <summary>Mã món đính kèm của bảng coat_enchants sang món hàng của game (Huân chương anh hùng, Tinh Hoa Uẩn Linh); món chưa có thì null</summary>
        public static string UlCostGoods(string jx) => GoodsOfJx(jx);
        /// <summary>
        /// Tách uẩn linh (equip_recycle.txt dòng 27–35, giao diện EquipRecycle ở mục "Trang bị tách" của Chủ tiệm vũ khí): uẩn linh cấp 4, 5, 6
        /// ra 1 Tinh Hoa Uẩn Linh cùng cấp, không khóa, không tốn tiền; cấp khác không tách được (null). Bảng xét theo particular: cấp 4 nón,
        /// quần 53–68, áo 53–69; cấp 5 nón, quần 69–84, áo 70–86; cấp 6 nón, quần 85–100, áo 87–103, đúng các phối phương cấp 4–6
        /// </summary>
        public static string SplitGoods(UlDef u) => u == null ? null : TinhHoa(u.Lvl);
        /// <summary>Server không có cách gỡ uẩn linh khỏi ngoại trang: thêu uẩn linh mới thì đè uẩn linh cũ (common_enhance_embroidery, engine)</summary>
        public const bool UL_REMOVE = false;

        /* ---------- Mị lực (tài liệu mục 7) ---------- */
        /// <summary>Chín cấp điểm quyến rũ (ui/9a1382f9.txt, cẩm nang VNG 15/07/2016): điểm, tên nam, tên nữ</summary>
        public static readonly (double Pts, string Nam, string Nu)[] CHARM_LV =
        {
            (0, "Tổng Giác Thiếu Niên", "Đậu Khấu Niên Hoa"), (5000, "Phiên Phiên Quân Tử", "Yểu Điệu Thục Nữ"), (15000, "Hạc Lập Kê Quần", "Doanh Doanh Thu Thủy"),
            (30000, "Ngọc Thụ Lâm Phong", "Lưu Phong Hồi Tuyết"), (55000, "Mạo Thắng Phan An", "Trầm Ngư Lạc Nhạn"), (95000, "Tuyệt Thế Phong Lưu", "Khuynh Quốc Khuynh Thành"),
            (150000, "Túy Ngọc Đồi Sơn", "Quốc Sắc Thiên Hương"), (220000, "Di Thế Độc Lập", "Di Thế Độc Lập"), (305000, "Duy Ngã Độc Tôn", "Duy Ngã Độc Tôn"),
        };
        /// <summary>Cấp mị lực (0..8) của tổng điểm pts</summary>
        public static int CharmLevel(double pts) { int k = 0; for (int i = 0; i < CHARM_LV.Length; i++) if (pts >= CHARM_LV[i].Pts) k = i; return k; }
        public static string CharmName(int lv, bool nu) => nu ? CHARM_LV[lv].Nu : CHARM_LV[lv].Nam;
        /// <summary>Mị lực của một thú cưỡi đã có (bảng collect/horse.txt, MountDef.Charm của phần Thú cưỡi, docs/thiet-ke/thu-cuoi.md)</summary>
        public static double MountCharm(string id) => Mounts.Get(id)?.Charm ?? 0;
        /// <summary>
        /// Tổng mị lực: món ngoại trang đã lưu trong tủ (Charm theo dáng người chơi) cộng thú cưỡi vĩnh viễn đang có (như client: chỉ món vĩnh
        /// viễn cất vào Chuồng ngựa mới tính; ngựa có hạn như ngựa chuyển sinh, Chiến Tượng 90 ngày không cộng; docs/thiet-ke/thu-cuoi.md mục 12.3)
        /// </summary>
        public static double Charm(Char c)
        {
            if (c?.Mats == null) return 0;
            Index(); int body = BodyOf(c); double s = 0;
            foreach (var x in COATS) if (x.Body == body && x.Charm > 0 && c.Mats[KeyCoat(x.Idx)] >= 1) s += x.Charm;
            if (c.Mounts != null) foreach (var id in c.Mounts) if (c.MountInfo?[id]?.Exp == null) s += MountCharm(id);
            s += TrangSuc.Charm(c, body);   // ngăn trang sức đeo hông (đợt 2 vòng T9)
            return s;
        }

        /// <summary>Hạn dùng còn lại của món theo đồng hồ giờ thật now (ms): "vĩnh viễn", "còn N ngày", "còn N giờ", "đã hết hạn"</summary>
        public static string ExpText(Item it, double now)
        {
            if (it?.Exp == null) return "vĩnh viễn";
            double ms = it.Exp.Value - now; if (ms <= 0) return "đã hết hạn";
            double d = Math.Floor(ms / 86400e3);
            return d >= 1 ? "còn " + Js.Grp(d) + " ngày" : "còn " + Js.Grp(Math.Max(1, Math.Ceiling(ms / 3600e3))) + " giờ";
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
                Id = ID0 + n, Slot = t.Slot, T = t.Id, Lvl = Math.Max(1, t.Lvl), Q = 0, Name = t.Name, Affix = new List<Affix>(),
                Dur = dur, DurMax = dur, Bind = true, Exp = exp,
            };
        }
    }
}
