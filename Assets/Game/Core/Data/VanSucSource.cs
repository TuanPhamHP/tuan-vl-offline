// Văn Sức vòng C (docs/thiet-ke/van-suc.md mục 5, 11): nguồn nhận và NPC. Khắc bản, Lưu Kim, Thiên Văn Thạch là món hàng xếp chồng trong
// c.Mats (thẻ ở ItemLooks.GOODS_LOOKS, icon gốc JX2 ở atlas món hàng do Tools/Jx2Gen/gen_goods.py sinh); tiệm danh vọng Chiết Xung Xã là
// một quầy của Shops.ALL; hai NPC của Võ Lâm Minh đứng ở Đại Lý phủ. Vòng E1: khắc bản Linh Hoạt, Hoàn Mỹ mở có chọn bộ, hệ, từng dòng như
// server (VsPick, PlateChoices, PickWhy, MakePicked); Khắc Bản Vỡ vẫn mở ngẫu nhiên. Vòng E3: chế Khắc Bản Hoàn Mỹ cấp 3 từ bốn Văn Sức
// Hoàn Mỹ cấp 2 cùng ô (CUTS, CutOk, CutRate). Vòng F1: mức danh vọng Chiết Xung Xã (FameTier, FameLocked) cho thẻ Chiết Xung Xã của
// bảng Văn Sức. Vòng F2: tách Văn Sức cấp 1, 2 ở Chủ tiệm vũ khí (RecycleOk, RecycleBack). Lệnh ở Sim/Game.VanSuc.cs.
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    /// <summary>
    /// Lựa chọn khi mở khắc bản Linh Hoạt, Hoàn Mỹ (vòng E1, armory_box_nb.lua, armory_box_nb_lv4.lua): bộ (khắc bản cấp 4: 1 Long Văn,
    /// 2 Phượng Văn; 0 khi khắc bản không có bộ), hệ (id trong Attrs.ELEMS), lựa chọn dòng 1, 2, 3 (thứ tự trong tMagicInfo, 0 là chưa chọn)
    /// </summary>
    public sealed class VsPick
    {
        public int Suit, L1, L2, L3;
        public string Ele;
        public VsPick Clone() => (VsPick)MemberwiseClone();
    }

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
        /// <summary>
        /// Mức danh vọng Chiết Xung Xã (danh vọng số 6 của server; mốc ở settings/pop/pop_level.txt, tên theo lời "Xem danh vọng Chiết Xung Xã"
        /// của Hoa Thánh Lạc Phi, luofei_npc.lua Talk_5): mức i từ FAME_TIERS[i] tới dưới mốc kế. Bảng đổi của tiệm ghi mức 12.000 là "Công
        /// danh lớn lao", game theo lời NPC. Game dùng danh vọng chung c.Fame vì chưa có nguồn danh vọng riêng của Chiết Xung Xã
        /// </summary>
        public static readonly double[] FAME_TIERS = { 0, 2000, 6000, 12000, 20000, 40000 };
        public static readonly string[] FAME_TIER_NAME = { "Sơ xuất mao lư", "Bộc lộ tài năng", "Danh tiếng thước khởi", "Công danh hiển hách", "Cựu phụ thịnh danh", "Vạn người ngưỡng mộ" };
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
        /// Món Văn Sức mở từ Khắc Bản Vỡ pl (armory_box.lua MakeArmory, "Văn Sức khắc bản ngẫu nhiên"): đúng ô (detail) và cấp món của khắc
        /// bản, hệ ngẫu nhiên đều nhau (g_tArmory mỗi hệ tỉ trọng 1), dòng rút theo tỉ trọng của ô (Make), phẩm chất, cấp cường hóa theo khắc
        /// bản. Khắc bản Linh Hoạt, Hoàn Mỹ cho chọn hệ và từng dòng (vòng E1, MakePicked) nên trả null, như khi bảng không có món hợp
        /// </summary>
        public static Item MakeFromPlate(VsPlate pl, double id, Rng rng)
        {
            if (pl == null || rng == null || Choosable(pl)) return null;
            var pool = new List<VsPiece>();
            foreach (var p in PIECES) if (p.Detail == pl.Detail && p.Lvl == pl.Lvl && p.Suit == 0) pool.Add(p);
            if (pool.Count == 0) return null;
            var pick = pool[(int)rng.Int(0, pool.Count - 1)];
            var it = Make(pick, pl.Q, id, rng); it.Plus = pl.Plus;
            return it;
        }

        /* ---------- Mở khắc bản Linh Hoạt, Hoàn Mỹ có chọn (vòng E1, armory_box_nb.lua, armory_box_nb_lv4.lua) ---------- */

        /// <summary>Khắc bản cho chọn hệ và từng dòng (g_tItem_NB: Linh Hoạt cấp 2, Hoàn Mỹ cấp 3, 4); Khắc Bản Vỡ (g_tItem) mở ngẫu nhiên</summary>
        public static bool Choosable(VsPlate pl) => pl != null && pl.Kind != "vo" && pl.Lines != null && pl.Lines.Length >= ZONES;
        /// <summary>Bậc mã dòng của khắc bản: cấp khắc bản (tMagicInfo[nhóm][lựa chọn][5][1 + cấp]), trong 1–LINE_TIERS</summary>
        public static int PlateTier(VsPlate pl) => Math.Max(1, Math.Min(LINE_TIERS, pl?.Lvl ?? 1));
        /// <summary>Số lựa chọn mỗi trang khi chọn bộ, chọn dòng (nLinePerPage của script)</summary>
        public const int PICK_PAGE = 9;
        /// <summary>Lời mời chọn bộ của khắc bản cấp 4 (MakeArmory_Suit)</summary>
        public const string SUIT_HINT = "Đại hiệp hãy chọn bộ mình muốn: Phượng Văn là bộ phòng ngự, Long Văn là bộ tấn công.";
        /// <summary>Tên vị trí của khắc bản theo detail (g_tStringTable.tArmoryEx), hiện ở bảng tóm tắt</summary>
        static readonly Dictionary<int, string> PART_EX = new Dictionary<int, string>
        {
            [113] = "Chiến Văn - Y Phục", [114] = "Huyền Văn - Hạ y", [115] = "Điêu Sức - Trang Sức", [116] = "Thiên Văn - Đầu", [117] = "Phối Sức - Ngọc Bội",
        };
        public static string PlatePart(VsPlate pl) => pl != null && PART_EX.TryGetValue(pl.Detail, out var s) ? s : "";
        static readonly int[] NO_SUIT = new int[0];

        /// <summary>
        /// Các lựa chọn của nhóm dòng zone (1–3) mà khắc bản pl cho, theo đúng thứ tự tItem[8][zone] của script (dòng 2 theo ô: Đầu 1–19,
        /// Áo 1–18, 23, 24, Quần 1–18, 22, Nhẫn và Ngọc Bội 1–18, 20, 21). Bỏ các dòng game chưa có hiệu ứng nào ở bậc của khắc bản (Live):
        /// server cho chọn cả kèm độc sát, cổ độc, vô cụ, phá địch, hai dòng kích hoạt khi bị đánh, game ẩn chúng. Rỗng khi khắc bản không cho chọn
        /// </summary>
        public static List<VsLine> PlateChoices(VsPlate pl, int zone)
        {
            var r = new List<VsLine>();
            if (!Choosable(pl) || zone < 1 || zone > pl.Lines.Length) return r;
            int tier = PlateTier(pl);
            foreach (int no in pl.Lines[zone - 1]) { var l = LineAt(zone, no); if (Live(l, tier)) r.Add(l); }
            return r;
        }
        /// <summary>Số lựa chọn của nhóm zone mà script cho nhưng game ẩn vì chưa có hiệu ứng (bảng chọn ghi chú số này)</summary>
        public static int PlateHidden(VsPlate pl, int zone) => !Choosable(pl) || zone < 1 || zone > pl.Lines.Length ? 0 : pl.Lines[zone - 1].Length - PlateChoices(pl, zone).Count;

        /// <summary>Các lựa chọn bộ của khắc bản (tItem[10]: 1 Long Văn, 2 Phượng Văn, chỉ khắc bản Hoàn Mỹ cấp 4); mảng rỗng khi không có</summary>
        public static int[] PlateSuits(VsPlate pl) => pl?.Suits ?? NO_SUIT;
        /// <summary>
        /// Mã bộ (suit_attribute) của lựa chọn bộ k của khắc bản pl: mã bộ của các món cùng ô, cùng cấp xếp tăng dần (cấp 4: 32340 Long Văn,
        /// particular 26–30, g_tArmory[detail][4][1]; 32341 Phượng Văn, 31–35, [2]); 0 khi k không phải lựa chọn của khắc bản
        /// </summary>
        public static int PlateSuitId(VsPlate pl, int k)
        {
            if (pl == null || Array.IndexOf(PlateSuits(pl), k) < 0) return 0;
            var ids = new List<int>();
            foreach (var p in PIECES) if (p.Detail == pl.Detail && p.Lvl == pl.Lvl && p.Suit != 0 && !ids.Contains(p.Suit)) ids.Add(p.Suit);
            ids.Sort();
            return k >= 1 && k <= ids.Count ? ids[k - 1] : 0;
        }
        /// <summary>
        /// Món mà khắc bản pl ra với hệ ele (Attrs.ELEMS) và lựa chọn bộ suit (g_tArmory[detail][cấp][bộ][hệ]): đúng ô, cấp; khắc bản không
        /// có bộ thì món không thuộc bộ. null khi không có món hợp
        /// </summary>
        public static VsPiece PlatePiece(VsPlate pl, string ele, int suit)
        {
            if (pl == null || ElemIdx(ele) < 0) return null;
            int sid = 0;
            if (PlateSuits(pl).Length > 0) { sid = PlateSuitId(pl, suit); if (sid == 0) return null; }
            foreach (var p in PIECES) if (p.Detail == pl.Detail && p.Lvl == pl.Lvl && p.Elem == ele && p.Suit == sid) return p;
            return null;
        }

        /// <summary>Cấp dòng của lựa chọn l trên món của khắc bản pl: cấp dòng gốc ở bậc của khắc bản cộng AttributeLevelAdd của phẩm chất ra</summary>
        static int PlateLineLv(VsPlate pl, VsLine l) => l.Lv[PlateTier(pl) - 1] + QUALITY_LV[Math.Max(0, Math.Min(QUALITY_LV.Length - 1, pl.Q))];
        /// <summary>Chữ của lựa chọn dòng l trên món mà khắc bản pl ra (trị số đúng cấp dòng, theo tên chỉ số của game như thẻ đồ)</summary>
        public static string ChoiceText(VsPlate pl, VsLine l)
        {
            if (pl == null || l == null) return "";
            var aff = Effects(l.Attr[PlateTier(pl) - 1], PlateLineLv(pl, l));
            return aff.Count > 0 ? GroupText(aff, 0, aff.Count) : l.Desc;
        }

        /// <summary>Lựa chọn thứ z (1–3) của p: dòng 1, 2, 3</summary>
        public static int PickLine(VsPick p, int z) => p == null ? 0 : z == 1 ? p.L1 : z == 2 ? p.L2 : z == 3 ? p.L3 : 0;
        /// <summary>
        /// Vì sao lựa chọn p không hợp với khắc bản pl; null là hợp. Đủ các bước của script: bộ (chỉ khắc bản có bộ), hệ, ba dòng nằm trong
        /// lựa chọn của khắc bản cho ô đó và còn hiệu ứng (PlateChoices), và bảng có món đúng ô, cấp, hệ, bộ
        /// </summary>
        public static string PickWhy(VsPlate pl, VsPick p)
        {
            if (!Choosable(pl)) return "Khắc bản này không cho chọn hệ và dòng.";
            if (p == null) return "Chưa chọn gì.";
            var suits = PlateSuits(pl);
            if (suits.Length > 0)
            {
                if (Array.IndexOf(suits, p.Suit) < 0)
                {
                    string names = ""; foreach (int k in suits) names += (names.Length > 0 ? " hay " : "") + (Suit(PlateSuitId(pl, k))?.Name ?? "bộ " + k);
                    return "Chọn bộ " + names + ".";
                }
            }
            else if (p.Suit != 0) return "Khắc bản này không có bộ để chọn.";
            if (ElemIdx(p.Ele) < 0) return "Chọn ngũ hành của Văn Sức.";
            for (int z = 1; z <= ZONES; z++)
            {
                int no = PickLine(p, z);
                if (no == 0) return "Chọn dòng thuộc tính " + z + ".";
                if (pl.Lines.Length < z || Array.IndexOf(pl.Lines[z - 1], no) < 0) return "Dòng thuộc tính " + z + " này không có ở khắc bản " + PlatePart(pl) + ".";
                if (!Live(LineAt(z, no), PlateTier(pl))) return "Dòng thuộc tính " + z + " này chưa có tác dụng trong game, không chọn được.";
            }
            if (PlatePiece(pl, p.Ele, p.Suit) == null) return "Không có Văn Sức hợp lựa chọn này.";
            return null;
        }
        /// <summary>
        /// Món mở từ khắc bản pl theo lựa chọn p (Award của armory_box_nb.lua): đúng ô, cấp, hệ, bộ; ba dòng đúng lựa chọn (mã dòng
        /// tMagicInfo[nhóm][lựa chọn][5][1 + cấp], cấp dòng gốc cộng AttributeLevelAdd của phẩm chất, như SetArmoryQuality), phẩm chất và
        /// cấp cường hóa theo khắc bản. Không khóa (Game.VsOpenPlate khóa khi dùng khắc bản khóa). null khi lựa chọn không hợp
        /// </summary>
        public static Item MakePicked(VsPlate pl, VsPick p, double id)
        {
            if (PickWhy(pl, p) != null) return null;
            var it = MakeWith(PlatePiece(pl, p.Ele, p.Suit), pl.Q, id, p.L1, p.L2, p.L3); it.Plus = pl.Plus;
            return it;
        }

        /* ---------- Chế khắc bản Hoàn Mỹ cấp 3 (vòng E3, enhance/cut_block_level.txt) ---------- */

        /// <summary>
        /// Món đặt vào chế khắc bản phải là Văn Sức cấp món CUT_LVL, phẩm chất CUT_Q (LOC_IE_CUT_BLOCK_NEED của StringTable: "Cần 4 Hoa Văn
        /// Hoàn Mỹ Cấp 2 cùng vị trí"; bảng cut_block_level chỉ ghi detail)
        /// </summary>
        public const int CUT_LVL = 2, CUT_Q = 3;
        /// <summary>Tên thao tác và lời nhắc của server (LOC_IE2_CUT_BLOCK_MAKE, LOC_IE2_CUT_BLOCK_MSG), bản Việt hóa gọi Văn Sức là "Hoa Văn", game dùng "Văn Sức"</summary>
        public const string CUT_TITLE = "Chế tạo Khắc Bản Cấp 3";
        public const string CUT_MSG = "Đặt vào 4 Văn Sức Hoàn Mỹ Cấp 2 cùng vị trí, sẽ chế tạo được Khắc Bản Hoàn Mỹ Cấp 3.";
        /// <summary>Dòng chế khắc bản của ô detail (CUTS); null nếu không có</summary>
        public static VsCut CutOf(int detail)
        {
            foreach (var x in CUTS) if (x.Detail == detail) return x;
            return null;
        }
        /// <summary>Id món hàng của khắc bản mà dòng chế cut ra (AwardItem 2/1/P, khắc bản Hoàn Mỹ cấp 3 kb_hm3_*); null nếu không có</summary>
        public static string CutPlateId(VsCut cut)
        {
            if (cut == null) return null;
            foreach (var p in PLATES) if (p.P == cut.Award) return PlateId(p);
            return null;
        }
        /// <summary>Số món cùng ô phải đặt vào (món chính cộng nguyên liệu: 1 + 3)</summary>
        public static int CutNeed(VsCut cut) => cut == null ? 0 : cut.Main + cut.Stuff;
        /// <summary>Món đặt được vào chế khắc bản (Văn Sức cấp CUT_LVL, phẩm chất CUT_Q, ô có dòng trong CUTS)</summary>
        public static bool CutOk(Item it)
        {
            var p = Piece(it?.T);
            return p != null && p.Lvl == CUT_LVL && it.Q == CUT_Q && CutOf(p.Detail) != null;
        }
        /// <summary>Tỉ lệ thành công (%) của dòng cut với n nguyên liệu: SuccessProbability + n × ProbabilityAdd, tối đa 100 (ba nguyên liệu 0 + 3 × 34 = 102)</summary>
        public static double CutRate(VsCut cut, int n) => cut == null ? 0 : Math.Max(0, Math.Min(100, cut.Base + Math.Max(0, n) * cut.Add));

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
        /// <summary>Tên mức danh vọng của mốc mở hàng fame (một trong SHOP_FAME); mốc lạ trả null</summary>
        public static string FameName(double fame) => Array.IndexOf(SHOP_FAME, fame) >= 0 ? FameTierName(fame) : null;
        /// <summary>Mức danh vọng Chiết Xung Xã (chỉ số trong FAME_TIERS) của danh vọng fame; dưới 2.000 hay không phải số là mức 0</summary>
        public static int FameTier(double fame)
        {
            int k = 0; for (int i = 1; i < FAME_TIERS.Length; i++) if (fame >= FAME_TIERS[i]) k = i;
            return k;
        }
        /// <summary>Tên mức danh vọng của danh vọng fame</summary>
        public static string FameTierName(double fame) => FAME_TIER_NAME[FameTier(fame)];
        /// <summary>Mốc của mức kế tiếp; NaN khi đã ở mức cao nhất (Vạn người ngưỡng mộ)</summary>
        public static double FameNext(double fame) { int k = FameTier(fame); return k + 1 < FAME_TIERS.Length ? FAME_TIERS[k + 1] : double.NaN; }
        /// <summary>Món d của tiệm chưa mở bán với danh vọng fame (ShopGood.Fame là mốc mở hàng; 0 là không cần)</summary>
        public static bool FameLocked(double fame, ShopGood d) => d != null && d.Fame > 0 && !(fame >= d.Fame);

        /* ---------- Tách Văn Sức (vòng F2, equip_recycle.txt, equip_recycle_enhance.txt) ---------- */

        /// <summary>
        /// Vai NPC mở bảng tách: server mở giao diện EquipRecycle ở mục "Trang bị tách" của Chủ tiệm vũ khí (武器店老板.lua) bảy thành; game gộp
        /// Chủ tiệm vũ khí và thợ rèn vào vai "smith"
        /// </summary>
        public const string RECYCLE_ROLE = "smith";
        /// <summary>Tên thao tác (nút, tiêu đề của giao diện 装备拆解) và lời hỏi lại của server (LOC_EQUIP_RECYCLE_MSG)</summary>
        public const string RECYCLE_TITLE = "Tách trang bị";
        public const string RECYCLE_ASK = "Trang bị này sẽ bị tiêu hủy, đồng ý tách {0} không?";
        /// <summary>Particular của món (phần sau dấu gạch dưới của mã mẫu "116_11"); 0 nếu không đọc được</summary>
        static int Particular(VsPiece p) { int k = p?.Id?.IndexOf('_') ?? -1; return k > 0 && int.TryParse(p.Id.Substring(k + 1), out int x) ? x : 0; }
        /// <summary>Món tách được: Văn Sức có detail, particular trong khoảng của nhóm "Hoa văn" (cấp món 1, 2, mọi phẩm chất)</summary>
        public static bool RecycleOk(Item it)
        {
            var p = Piece(it?.T); if (p == null) return false; int part = Particular(p);
            return p.Detail >= RECYCLE.DetailLo && p.Detail <= RECYCLE.DetailHi && part >= RECYCLE.PLo && part <= RECYCLE.PHi;
        }
        /// <summary>Phần hoàn trả khi tách món ở cấp cường hóa plus (RECYCLE_BACK, kẹp trong +0…+15)</summary>
        public static VsBack RecycleBack(double plus) => RECYCLE_BACK[(int)Math.Max(0, Math.Min(RECYCLE_BACK.Length - 1, Math.Floor(plus)))];

        /// <summary>Dòng công dụng của món hàng Văn Sức (Shops.UseLine); null nếu không phải món của hệ này</summary>
        public static string UseLine(string id)
        {
            if (id == LUU_KIM) return "Nguyên liệu cường hóa Văn Sức ở Thiên Công Xảo Thủ Lưu Thi Anh (Đại Lý phủ): mỗi lần tốn 1 tới 5 viên, viên khóa dùng trước.";
            if (id == THIEN_VAN) return "Thêm khi cường hóa Văn Sức ở Lưu Thi Anh: hỏng thì giữ cấp cường hóa; từ +11 không đủ đá mà hỏng thì mất món.";
            var p = PlateOf(id); if (p == null) return null;
            string part = PART_NAME.TryGetValue(p.Detail, out var s) ? s : "";
            string head = "Dùng: nhận 1 Văn Sức " + Q_NAME[Math.Max(0, Math.Min(Q_NAME.Length - 1, p.Q))] + " cấp " + p.Lvl + " (" + part + ")";
            if (!Choosable(p)) return head + ", hệ và dòng ngẫu nhiên. Khắc bản khóa thì món ra cũng khóa.";
            return head + ", tự chọn " + (PlateSuits(p).Length > 1 ? "bộ Long Văn hoặc Phượng Văn, " : "") + "ngũ hành và từng dòng ở bảng Văn Sức (thẻ Mở khắc bản)."
                + " Khắc bản khóa thì món ra cũng khóa.";
        }
    }
}
