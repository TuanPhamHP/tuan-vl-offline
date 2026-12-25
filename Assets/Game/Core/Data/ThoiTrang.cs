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
        /// thủ Boss sư môn, mỗi lần gieo một lần: (xác suất Đồng, xác suất Bạc); Vé Vàng chưa có nguồn
        /// </summary>
        public static readonly (double Dong, double Bac) VE_WB = (0.30, 0.05), VE_BSM = (0.20, 0.03);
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
        /// Rương y phục, rương trang sức hôn lễ 2/1/552, 551 (Ngự Các mục Tình Duyên, 100 xu, hạn 7 ngày): lễ phục, mão tân lang (dáng 1) hay
        /// tân nương (dáng 3) đầu bảng ([Đ]: script mở rương không có trong bản server bung)
        /// </summary>
        public const string HL_Y = "ruong_y_phuc_hon_le", HL_TS = "ruong_trang_suc_hon_le";
        public const double HL_XU = 100, HL_DAYS = 7;
        public static string HonLe(string id, int body) => id == HL_Y ? (body == 3 ? "109_540" : "109_538") : id == HL_TS ? (body == 3 ? "108_540" : "108_538") : null;
        /// <summary>Món hàng của tính năng (Túi đồ, Ngự Các); BOX và vé không bán ở Ngự Các (server không bán)</summary>
        public static readonly string[] GOODS = { BOX, VE_VANG, VE_BAC, VE_DONG, VIP_AH, VIP_TKH, VIP_TND, KHIEM_VU, HL_Y, HL_TS };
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
            [HL_Y] = new GoodsLook { Name = "Rương y phục (hôn lễ)", Kind = "Rương", Desc = "Rương của Thẩm Điện Điện, chứa lễ phục tân hôn (hạn 7 ngày).", Art = "jx2goods:6", Quality = 2 },
            [HL_TS] = new GoodsLook { Name = "Rương trang sức (hôn lễ)", Kind = "Rương", Desc = "Rương của Thẩm Điện Điện, chứa nón tân hôn (hạn 7 ngày).", Art = "jx2goods:6", Quality = 2 },
        };
        public static GoodsLook Look(string id) => id != null && LOOKS.TryGetValue(id, out var l) ? l : null;
        /// <summary>Dòng công dụng ở thẻ món hàng (Shops.UseLine)</summary>
        public static string UseLine(string id)
        {
            if (id == BOX) return "Mở: xem, mua, lưu ngoại trang bằng Điểm Tiếu Y; món vĩnh viễn lưu trong tủ lấy ra không giới hạn lần (mỗi lần hạn 30 ngày).";
            if (VePts(id) > 0) return "Dùng: cộng " + Js.Num(VePts(id)) + " Điểm Tiếu Y để mua ngoại trang ở Tủ áo.";
            if (VipIdx(id) != null) return "Dùng: lưu ba món nón, áo, quần của bộ vào Tủ áo, vĩnh viễn.";
            if (id == KHIEM_VU) return "Dùng: nhận bộ ngoại trang Khiêm Vũ theo dáng người, hạn " + Js.Num(KHIEM_VU_DAYS) + " ngày.";
            if (id == HL_Y || id == HL_TS) return "Dùng: nhận " + (id == HL_Y ? "lễ phục" : "mão") + " tân hôn theo dáng người, hạn " + Js.Num(HL_DAYS) + " ngày.";
            return null;
        }
        /// <summary>Giá xu ở Ngự Các (ib.txt); 0 là không bán</summary>
        public static double Xu(string id) => id == VIP_AH || id == VIP_TKH || id == VIP_TND ? VIP_XU : id == KHIEM_VU ? KHIEM_VU_XU : id == HL_Y || id == HL_TS ? HL_XU : 0;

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
        /// NPC phái mới bán nón, áo phái (buysell 112, 116): Mai Bất Dung (Côn Lôn) 530–533, Phương Thất Phật (Minh Giáo) 534–537; giá 10.000
        /// đồng JX2 (1 vàng). Hà Hài (Thúy Yên, buysell 120) chưa thấy hàng ngoại trang trong bảng client [Đ]
        /// </summary>
        public static string[] SectWares(string npcId, int body)
        {
            if (npcId == "jx509_yq") return body == 3 ? new[] { "108_532", "109_532" } : new[] { "108_530", "109_530" };
            if (npcId == "jx152_yq") return body == 3 ? new[] { "108_536", "109_536" } : new[] { "108_534", "109_534" };
            return null;
        }
        public const double SECT_WARE_VANG = 1;

        /* ---------- Tra bảng tủ áo, uẩn linh ---------- */
        static Dictionary<string, CoatDef> coatByT; static Dictionary<long, CoatDef> coatByIdx; static Dictionary<int, UlDef> ulByIdx;
        static void Index()
        {
            if (coatByT != null) return;
            var a = new Dictionary<string, CoatDef>(); var b = new Dictionary<long, CoatDef>(); var u = new Dictionary<int, UlDef>();
            foreach (var x in COATS) { a[x.T] = x; b[x.Idx * 10L + x.Body] = x; }
            foreach (var x in ULS) u[x.Idx] = x;
            coatByT = a; coatByIdx = b; ulByIdx = u;
        }
        /// <summary>Dòng tủ áo của mẫu ngoại trang t; null là món không thu vào tủ được</summary>
        public static CoatDef CoatOfT(string t) { Index(); return t != null && coatByT.TryGetValue(t, out var x) ? x : null; }
        /// <summary>Dòng tủ áo idx của dáng body (1, 3)</summary>
        public static CoatDef Coat(int idx, int body) { Index(); return coatByIdx.TryGetValue(idx * 10L + body, out var x) ? x : null; }
        public static UlDef Ul(int idx) { Index(); return ulByIdx.TryGetValue(idx, out var x) ? x : null; }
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
            return Jx2Attrs.Line(Jx2Attrs.Get(u.Attr), u.ALv, 0.5, 1, Jx2Attrs.FIXED_K, true);
        }
        /// <summary>Phối phương có tác dụng trong game (bày ở tiệm, cho gắn)</summary>
        public static bool UlLive(UlDef u) => UlEffect(u).Count > 0;
        /// <summary>Tên ngắn của nhóm (phần trước dấu hai chấm của GroupName: "Liệt nham")</summary>
        public static string UlShort(UlDef u) { var g = u?.Group ?? ""; int i = g.IndexOf(':'); var s = (i > 0 ? g.Substring(0, i) : g).Trim(); return s.Length > 0 ? char.ToUpperInvariant(s[0]) + s.Substring(1) : s; }
        /// <summary>
        /// Tiệm "Đổi Uẩn Linh ngoại trang cấp 1" (equip_shop 3006, mở khi dùng Cổ Linh Thạch như tiệm 3001 [Đ]): 17 uẩn linh quần cấp 1, mỗi món
        /// UL1_CL Cổ Linh Thạch (đổi 30026), hạn 720 giờ của bảng bỏ vì uẩn linh nằm trong ngăn tủ áo. Tiệm cấp 2, 3 (3009, 3012: 10 và 50 Cổ
        /// Linh Ngọc cộng Khắc bản) chờ nguồn hai món đó
        /// </summary>
        public static readonly string[] UL_SHOP1 = { "150_1", "150_2", "150_3", "150_4", "150_5", "150_6", "150_7", "150_8", "150_9", "150_10", "150_11", "150_12", "150_13", "150_14", "150_15", "150_16", "150_17" };
        public const double UL1_CL = 40;
        /// <summary>Phối phương có mã món t (148/149/150_particular)</summary>
        public static UlDef UlOfT(string t) { foreach (var u in ULS) if (u.T == t) return u; return null; }
        /// <summary>
        /// Giá lưu uẩn linh thành phối phương trong tủ (cixiuwenshi.lua t_collect_consume) theo cấp món: vàng JX2 và số Khắc bản 2/1/30373.
        /// Cấp 8 không có trong bảng: lấy như cấp 7 [Đ]
        /// </summary>
        public static (double Vang, int KhacBan) UlLearnCost(int lvl) => lvl <= 1 ? (10, 0) : lvl == 2 ? (20, 2) : lvl == 3 ? (40, 4) : lvl == 4 ? (5, 10) : lvl == 5 ? (100, 20) : lvl == 6 ? (900, 40) : (1000, 50);
        /// <summary>Uẩn linh cấp 7 trở lên khảm thẳng lên ngoại trang hạn trên 60 ngày (hay vĩnh viễn) thì hạn còn 60 ngày</summary>
        public const int UL_LONG_LVL = 7; public const double UL_LONG_DAYS = 60;
        /// <summary>Mã món đính kèm của bảng coat_enchants sang món hàng của game (Huân chương anh hùng đã có); món chưa có thì null</summary>
        public static string UlCostGoods(string jx) => jx == "2,1,30499" ? VanSuc.HUAN_CHUONG : null;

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
        /// <summary>Tổng mị lực: món ngoại trang đã lưu trong tủ (Charm theo dáng người chơi) cộng thú cưỡi đang có</summary>
        public static double Charm(Char c)
        {
            if (c?.Mats == null) return 0;
            Index(); int body = BodyOf(c); double s = 0;
            foreach (var x in COATS) if (x.Body == body && x.Charm > 0 && c.Mats[KeyCoat(x.Idx)] >= 1) s += x.Charm;
            if (c.Mounts != null) foreach (var id in c.Mounts) s += MountCharm(id);
            return s;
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
                Id = ID0 + n, Slot = t.Slot, T = t.Id, Lvl = Math.Max(1, t.Lvl), Q = 0, Name = t.Name, Affix = new List<Affix>(),
                Dur = dur, DurMax = dur, Bind = true, Exp = exp,
            };
        }
    }
}
