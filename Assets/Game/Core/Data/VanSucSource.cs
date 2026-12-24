// Văn Sức vòng C (docs/thiet-ke/van-suc.md mục 5, 11): nguồn nhận và NPC. Khắc bản, Lưu Kim, Thiên Văn Thạch là món hàng xếp chồng trong
// c.Mats (thẻ ở ItemLooks.GOODS_LOOKS, icon gốc JX2 ở atlas món hàng do Tools/Jx2Gen/gen_goods.py sinh); tiệm danh vọng Chiết Xung Xã là
// một quầy của Shops.ALL; hai NPC của Võ Lâm Minh đứng ở Đại Lý phủ. Lệnh ở Sim/Game.VanSuc.cs.
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public static partial class VanSuc
    {
        /// <summary>
        /// Vai NPC (NpcDef.Role): Thiên Công Xảo Thủ Lưu Thi Anh (cường hóa, nâng phẩm chất, tiệm Chiết Xung Xã) và Võ Lâm Minh trưởng lão
        /// Bách Hiểu Sinh (chỉ dẫn Văn Sức)
        /// </summary>
        public const string ROLE = "vansuc", GUIDE_ROLE = "vs_chidan";
        /// <summary>
        /// Id hai NPC theo map gốc Võ Lâm Minh (425) như chủ quầy yếu quyết (jx305_yq). Võ Lâm Minh của game là map có quái nên NPC không
        /// nạp ở đó; hai người đứng ở thành của vùng là Đại Lý phủ (NPC_MAP)
        /// </summary>
        public const string NPC = "jx425_lta", GUIDE_NPC = "jx425_bhs", NPC_MAP = "jx400";
        /// <summary>Bảng Văn Sức của Lưu Thi Anh (thẻ Cường hóa, Nâng phẩm chất; vòng D làm giao diện)</summary>
        public const string PANEL = "vansuc";
        /// <summary>Tiệm danh vọng Chiết Xung Xã (equip_shop 3079), một quầy trong Shops.ALL</summary>
        public const string SHOP = "chiet_xung_xa";
        /// <summary>Lưu Kim (vật phẩm 2/1/31096) và Thiên Văn Thạch (2/201/13): nguyên liệu cường hóa (armory_level.txt, Stuff_1, Stuff_3)</summary>
        public const string LUU_KIM = "luu_kim", THIEN_VAN = "thien_van_thach";
        /// <summary>Giá ở Ngự Các VNG (tin hỗ trợ nguyên liệu cường hóa Văn Sức 2018): Lưu Kim 80 xu, Thiên Văn Thạch 50 xu</summary>
        public const double LUU_KIM_XU = 80, THIEN_VAN_XU = 50;
        /// <summary>Cờ trong c.Mats: đã nhận chỉ dẫn Văn Sức ở Bách Hiểu Sinh (một lần mỗi nhân vật)</summary>
        public const string K_GUIDE = "vs_chidan";
        /// <summary>Số Lưu Kim khóa của lần nhận chỉ dẫn (cùng năm Khắc Bản Vỡ cấp 1 khóa, mỗi ô một)</summary>
        public const double GUIDE_LUU_KIM = 3;

        /// <summary>Lời Lưu Thi Anh (npc_liushiying.lua, lsy_tIntro[1] "Văn Sức là gì"), chép nguyên chữ Việt của script</summary>
        public const string NPC_SAY = "Nguyên liệu Văn Sức gồm Chỉ Vàng, Ngân Ti, Ngọc Thạch, Mã Não, sử dụng kỹ thuật cũ Đông Phương để rập hình vào trang bị, có sức mạnh ngũ hành, không chỉ tăng thuộc tính chiến đấu của người mang, mà còn tăng phòng ngự ngũ hành.";
        /// <summary>Lời Bách Hiểu Sinh (chữ của game: script chuỗi chỉ dẫn 414–429 của server không có trong bản offline)</summary>
        public const string GUIDE_SAY = "Võ Lâm Minh đang tìm người luyện Văn Sức. Thiếu hiệp đủ cấp 90 thì lão gửi năm khắc bản và ít Lưu Kim, mang tới Thiên Công Xảo Thủ Lưu Thi Anh mà học cách cường hóa.";

        /// <summary>
        /// Hai NPC, model và tên theo Jx2Npcs.NPC_BY_NAME (天工巧手刘诗英, 武林盟长老百晓生); chỗ đứng là ô trống, thoáng, đi tới được từ điểm
        /// vào Đại Lý phủ, gần Sứ giả môn phái và tiệm vũ khí (World.NPCS nối danh sách này sau NPC sinh từ Jx2Maps)
        /// </summary>
        public static readonly List<NpcDef> NPCS = new List<NpcDef>
        {
            new NpcDef { Id = NPC, Name = "Thiên Công Xảo Thủ Lưu Thi Anh", Role = ROLE, Map = NPC_MAP, X = 154.5, Y = 112.5, Look = new Look { Body = "human", Female = true, Model = "jx2:passby_074_074_074a:60", Scale = 1 }, Hint = "Cường hóa, nâng phẩm chất Văn Sức; tiệm Chiết Xung Xã" }, // 天工巧手刘诗英
            new NpcDef { Id = GUIDE_NPC, Name = "Võ Lâm Minh trưởng lão Bách Hiểu Sinh", Role = GUIDE_ROLE, Map = NPC_MAP, X = 149.5, Y = 105.5, Look = new Look { Body = "human", Model = "jx2:passby_037_037_037a:55", Scale = 1 }, Hint = "Chỉ dẫn Văn Sức (từ cấp 90)" }, // 武林盟长老百晓生
        };

        /* ---------- Khắc bản là món hàng ---------- */

        /// <summary>Mã ô trong id món hàng của khắc bản theo detail (tên khắc bản JX2: Đầu, Áo, Quần, Nhẫn, Ngọc Bội)</summary>
        static readonly Dictionary<int, string> PART_CODE = new Dictionary<int, string> { [116] = "dau", [113] = "ao", [114] = "quan", [115] = "nhan", [117] = "boi" };
        /// <summary>Tên phần theo detail cho dòng công dụng</summary>
        static readonly Dictionary<int, string> PART_NAME = new Dictionary<int, string> { [116] = "đầu", [113] = "áo", [114] = "quần", [115] = "nhẫn", [117] = "ngọc bội" };
        /// <summary>Thứ tự ô ở tiệm Chiết Xung Xã và mốc danh vọng mở hàng của từng ô (equip_shop_exchange 32455–32469, LimitTaskValue 3330)</summary>
        public static readonly int[] SHOP_DETAIL = { 116, 113, 114, 115, 117 };
        public static readonly double[] SHOP_FAME = { 0, 2000, 6000, 12000, 20000 };
        /// <summary>Tên mức danh vọng Chiết Xung Xã của từng mốc (cột LimitDesc của server)</summary>
        public static readonly string[] FAME_NAME = { "Sơ xuất mao lư", "Bộc lộ tài năng", "Danh tiếng thước khởi", "Công danh lớn lao", "Cựu phụ thịnh danh" };
        /// <summary>Tab của tiệm theo ô, cùng thứ tự SHOP_DETAIL</summary>
        public static readonly string[] SHOP_TABS = { "Đầu", "Áo", "Quần", "Nhẫn", "Ngọc Bội" };

        /// <summary>Id món hàng của khắc bản: kb_&lt;loại&gt;&lt;cấp&gt;_&lt;ô&gt; (vo Vỡ, lh Linh Hoạt, hm Hoàn Mỹ), ví dụ kb_vo1_dau</summary>
        public static string PlateId(VsPlate p) => p == null ? null
            : "kb_" + (p.Kind == "linhhoat" ? "lh" : p.Kind == "hoanmy" ? "hm" : "vo") + p.Lvl + "_" + (PART_CODE.TryGetValue(p.Detail, out var s) ? s : p.Detail.ToString());
        static Dictionary<string, VsPlate> plateById;
        /// <summary>Khắc bản theo id món hàng; null nếu id không phải khắc bản</summary>
        public static VsPlate PlateOf(string id)
        {
            if (id == null) return null;
            if (plateById == null) { var d = new Dictionary<string, VsPlate>(); foreach (var p in PLATES) d[PlateId(p)] = p; plateById = d; }
            return plateById.TryGetValue(id, out var x) ? x : null;
        }
        /// <summary>Món hàng của hệ Văn Sức: khắc bản, Lưu Kim, Thiên Văn Thạch (thẻ giữ tên, lời dẫn dài của JX2)</summary>
        public static bool IsGoods(string id) => id == LUU_KIM || id == THIEN_VAN || PlateOf(id) != null;

        /// <summary>
        /// Món Văn Sức mở từ khắc bản pl (armory_box.lua MakeArmory, armory_box_nb.lua): đúng ô (detail) và cấp món của khắc bản, hệ ngẫu nhiên
        /// đều nhau (g_tArmory mỗi hệ tỉ trọng 1); khắc bản cấp 4 chọn bộ Long Văn (lựa chọn 1, particular 26–30) hay Phượng Văn (2, 31–35)
        /// ngẫu nhiên; phẩm chất, cấp cường hóa theo khắc bản; dòng rút theo tỉ trọng của ô (Make; khắc bản Linh Hoạt, Hoàn Mỹ của server cho
        /// chọn từng dòng, bản này rút ngẫu nhiên trong đúng các lựa chọn đó). null khi bảng không có món hợp
        /// </summary>
        public static Item MakeFromPlate(VsPlate pl, double id, Rng rng)
        {
            if (pl == null || rng == null) return null;
            var pool = new List<VsPiece>();
            foreach (var p in PIECES) if (p.Detail == pl.Detail && p.Lvl == pl.Lvl) pool.Add(p);
            if (pool.Count == 0) return null;
            if (pl.Suits != null && pl.Suits.Length > 0)
            {
                // Mã bộ tăng dần theo thứ tự lựa chọn của script (32340 Long Văn, 32341 Phượng Văn)
                var ids = new List<int>(); foreach (var p in pool) if (p.Suit != 0 && !ids.Contains(p.Suit)) ids.Add(p.Suit);
                ids.Sort();
                int k = pl.Suits[(int)rng.Int(0, pl.Suits.Length - 1)] - 1;
                if (k >= 0 && k < ids.Count) { int sid = ids[k]; pool.RemoveAll(p => p.Suit != sid); }
            }
            var pick = pool[(int)rng.Int(0, pool.Count - 1)];
            var it = Make(pick, pl.Q, id, rng); it.Plus = pl.Plus;
            return it;
        }

        /// <summary>Hàng của tiệm Chiết Xung Xã: mỗi ô Khắc Bản Vỡ cấp 1, Vỡ cấp 2, Linh Hoạt cấp 2 (thứ tự equip_shop 3079), giá linh thạch khóa, mốc danh vọng theo ô</summary>
        public static ShopGood[] ShopGoods()
        {
            var r = new List<ShopGood>();
            for (int i = 0; i < SHOP_DETAIL.Length; i++)
                foreach (var (kind, lvl, price) in SHOP_LINE)
                {
                    VsPlate pl = null; foreach (var p in PLATES) if (p.Detail == SHOP_DETAIL[i] && p.Kind == kind && p.Lvl == lvl) { pl = p; break; }
                    if (pl != null) r.Add(new ShopGood { Id = PlateId(pl), Price = price, Fame = SHOP_FAME[i] });
                }
            return r.ToArray();
        }
        /// <summary>
        /// Ba loại khắc bản mỗi ô và giá linh thạch khóa (tài liệu mục 5: server đổi bằng 1 Thái Nhất Đồng Quyển, 1 Thiết Quyển, 120 Thiết
        /// Quyển; game chưa có hai loại quyển nên giá theo tỉ lệ đó)
        /// </summary>
        static readonly (string Kind, int Lvl, double Price)[] SHOP_LINE = { ("vo", 1, 300), ("vo", 2, 1500), ("linhhoat", 2, 30000) };
        /// <summary>Tab của món ở tiệm Chiết Xung Xã (theo ô của khắc bản); món lạ trả ""</summary>
        public static string ShopTab(string id)
        {
            var p = PlateOf(id); int i = p == null ? -1 : Array.IndexOf(SHOP_DETAIL, p.Detail);
            return i >= 0 ? SHOP_TABS[i] : "";
        }
        /// <summary>Tên mức danh vọng của mốc fame (FAME_NAME); mốc lạ trả null</summary>
        public static string FameName(double fame) { int i = Array.IndexOf(SHOP_FAME, fame); return i >= 0 ? FAME_NAME[i] : null; }

        /// <summary>Dòng công dụng của món hàng Văn Sức (Shops.UseLine); null nếu không phải món của hệ này</summary>
        public static string UseLine(string id)
        {
            if (id == LUU_KIM) return "Nguyên liệu cường hóa Văn Sức ở Thiên Công Xảo Thủ Lưu Thi Anh (Đại Lý phủ): mỗi lần tốn 1 tới 5 viên, viên khóa dùng trước.";
            if (id == THIEN_VAN) return "Thêm khi cường hóa Văn Sức ở Lưu Thi Anh: hỏng thì giữ cấp cường hóa; từ +11 bắt buộc có đá.";
            var p = PlateOf(id); if (p == null) return null;
            string part = PART_NAME.TryGetValue(p.Detail, out var s) ? s : "";
            return "Dùng: nhận 1 Văn Sức " + Q_NAME[Math.Max(0, Math.Min(Q_NAME.Length - 1, p.Q))] + " cấp " + p.Lvl + " (" + part + "), hệ và dòng ngẫu nhiên"
                + (p.Suits != null && p.Suits.Length > 1 ? ", bộ Long Văn hoặc Phượng Văn" : "") + ". Khắc bản khóa thì món ra cũng khóa.";
        }
    }
}
