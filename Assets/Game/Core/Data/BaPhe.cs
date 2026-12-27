// Thế Lực Ba Phe theo JX2 server (docs/thiet-ke/the-luc-ba-phe.md): gia nhập một trong ba thế lực Đại Lý, Thổ Phồn, Tây Hạ (missions/yp/dhx_npc.lua,
// task 3286), danh vọng thế lực pop 0, 1, 2 (task 3324–3326, settings/pop/pop_data.txt), ba Tiệm Danh Vọng 3064–3066 (equip_shop*.txt), phần thưởng
// mốc danh vọng (missions/yp/vn/shengwang_award.lua), vật phẩm cộng danh vọng (missions/yp/item/wlm_xinwu.lua, wlm_biaozhang.lua) và chuỗi gtask
// 313–317 (gtask_main.txt dòng 315 tới 319) có Bích Ngọc Linh Lung. Chỉ dữ liệu; luật ở Sim/Game.BaPhe.cs, trang sức Hào Hiệp ở Data/HaoHiep.cs.
// Tên lớp BaPhe để khỏi trùng TheLuc (Tiểu Thế Giới).
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    /// <summary>Một thế lực: số phe của server (1 Đại Lý, 2 Thổ Phồn, 3 Tây Hạ), task danh vọng, tiệm danh vọng, NPC gia nhập, thú cưỡi ở tiệm</summary>
    public sealed class BpCamp
    {
        public int Camp, Shop; public double Task; public string Name, PopName, Land, ShopName, Npc, NpcName, Say, Mount;
    }

    /// <summary>
    /// Một hàng của Tiệm Danh Vọng: món nhận (món hàng Id hay thú cưỡi Mount), số món mỗi lần đổi, món trả (khóa món hàng, số), danh vọng cần, món nhận
    /// bị khóa, số hàng equip_shop_goods và mã đổi equip_shop_exchange (để tra nguồn)
    /// </summary>
    public sealed class BpWare
    {
        public string Id, Mount; public double N = 1, Pop; public (string Id, double N)[] Cost; public bool Bind; public int Goods, Ex;
    }

    public static class BaPhe
    {
        /* ---------- Thế lực ---------- */
        /// <summary>Vai NPC gia nhập thế lực (Đoạn Hòa Huyền, Cát Khâm Xích Ba, Lý Kế Tinh) và vai ba NPC của chuỗi 313–317</summary>
        public const string ROLE = "baphe", R_TPKB = "bp_tpkb", R_LDD = "bp_ldd", R_LNT = "bp_lnt";
        /// <summary>Trưởng lão Bách Hiểu Sinh của gtask là Võ Lâm Minh trưởng lão Bách Hiểu Sinh đã có ở Đại Lý phủ</summary>
        public static string R_BHS => VanSuc.GUIDE_ROLE;
        /// <summary>
        /// Thành NPC đứng [Đ]: Đại Lý phủ như mọi NPC Võ Lâm Minh và danh vọng của game (VanSuc.NPC_MAP, DanhVong.NPC_MAP). Server đặt ba NPC gia nhập ở
        /// Võ Lâm Minh (map 425, dhx_npc.lua), ba NPC chuỗi ở Quỳnh Kết (6100), Hưng Khánh (6200); ba map đó của game có bãi quái, không có NPC
        /// </summary>
        public static string NPC_MAP => VanSuc.NPC_MAP;
        public const string NPC_DHH = "jx425_dhh", NPC_CKXB = "jx425_ckxb", NPC_LKT = "jx425_lkt", NPC_TPKB = "jx6100_tpkb", NPC_LDD = "jx6200_ldd", NPC_LNT = "jx6100_lnt";

        /// <summary>Ba thế lực theo số phe của server (TASK_FIELD_PVP_CAMP), danh vọng AddPop(phe − 1)</summary>
        public static readonly BpCamp[] CAMPS =
        {
            new BpCamp { Camp = 1, Task = 3324, Shop = 3064, Name = "Đại Lý", PopName = "Đại Lý Hoàng Tộc", Land = "Đại Lý Thiên Long Tự", ShopName = "Tiệm Danh Vọng Đại Lý Hoàng Tộc",
                Npc = NPC_DHH, NpcName = "Đoạn Hòa Huyền", Mount = "ma109", Say = "Ha ha, hiệp sĩ có thể đi xung quanh tham quan cảnh đẹp của hoàng tộc." },
            new BpCamp { Camp = 2, Task = 3325, Shop = 3066, Name = "Thổ Phồn", PopName = "Thổ Phồn Hóa Sinh Tự", Land = "Thổ Phồn Quỳnh Kết", ShopName = "Tiệm Danh Vọng Hóa Sinh Tự-Thổ Phồn",
                Npc = NPC_CKXB, NpcName = "Cát Khâm Xích Ba", Mount = "ma108", Say = "Đa tạ thiếu hiệp giúp đỡ, không biết có thích hợp không?" },
            new BpCamp { Camp = 3, Task = 3326, Shop = 3065, Name = "Tây Hạ", PopName = "Tây Hạ Minh Môn", Land = "Tây Hạ Hưng Khánh", ShopName = "Tiệm Danh Vọng Minh Môn-Tây Hạ",
                Npc = NPC_LKT, NpcName = "Lý Kế Tinh", Mount = "ma107", Say = "Vùng Tây Hạ rộng lớn, sản vật phong phú. Giúp đỡ chúng tôi sẽ không bị lỗ vốn đâu!" },
        };
        /// <summary>Thế lực của NPC gia nhập; −1 khi không phải</summary>
        public static int CampOfNpc(string id) { for (int i = 0; i < CAMPS.Length; i++) if (CAMPS[i].Npc == id) return i; return -1; }

        /// <summary>Khóa c.Mats: thế lực đang ở (1 tới 3, 0 là chưa vào), ngày vào (Economy.DayOf), cờ bit các mốc thưởng danh vọng đã nhận</summary>
        public const string K_CAMP = "bp_phe", K_JOIN = "bp_vao", K_AWARD = "bp_thuong";
        /// <summary>Khóa danh vọng thế lực f (0 Đại Lý, 1 Thổ Phồn, 2 Tây Hạ), cùng dạng khóa danh vọng tiệm 3074–3076 (ThoiTrang.KeyPop)</summary>
        public static string Key(int f) => ThoiTrang.KeyPop(CAMPS[f].Task);
        /// <summary>Gia nhập: trùng sinh 5 cấp 90 và đã vào lưu phái (gf_CheckLevel(5, 90), gf_CheckPlayerRoute); cấp quy đổi 590 như KimXa.LvlOk</summary>
        public const double JOIN_LVL = 590;
        /// <summary>Rời thế lực: phải ở đủ 7 ngày kể từ lúc vào (dhx_talk_2_confirm: 7 × 24 × 3600 giây)</summary>
        public const double LEAVE_DAYS = 7;

        /// <summary>
        /// Mốc danh vọng thế lực (cộng dồn) và tên mức: mốc mở hàng của ba tiệm (LimitTaskValue 2.000, 8.000, 20.000, 40.000, 80.000, tên theo
        /// LimitDesc) trùng mốc thưởng của shengwang_award.lua; bảng chung pop_level.txt (2.000, 6.000, 12.000, 20.000, 40.000) là từng mức cộng lại
        /// ra đúng các mốc này. Trần 80.000 [Đ: VNG ghi mỗi lần lên mức thì điểm về 0; game giữ số cộng dồn để so với điều kiện tiệm]
        /// </summary>
        public static readonly double[] TIERS = { 0, 2000, 8000, 20000, 40000, 80000 };
        public const double CAP = 80000;
        public static readonly string[] TIER_NAMES = { "Sơ xuất mao lư", "Bộc lộ tài năng", "Danh tiếng thước khởi", "Công danh lớn lao", "Cựu phụ thịnh danh", "Vạn người ngưỡng mộ" };
        public static int TierOf(double v) { int k = 0; for (int i = 1; i < TIERS.Length; i++) if (v >= TIERS[i]) k = i; return k; }
        public static string TierName(double v) => TIER_NAMES[TierOf(v)];
        public static double NextTier(double v) { foreach (var t in TIERS) if (v < t) return t; return double.NaN; }

        /* ---------- Vật phẩm ---------- */
        /// <summary>Món hàng mới (other.txt): Lưu Li Kim 2/1/30684, Linh Thiết 30681, Linh Ngọc 30682, Lôi Viêm Thạch 30683, Phối Phương Trang Sức Hào Hiệp
        /// 30878, Bích Ngọc Linh Lung 30848, Tiên Ngọc Linh Hoàn 30849, Võ Lâm Minh Tín Vật 2/95/935, Võ Lâm Minh Thư Biểu Dương 2/95/936</summary>
        public const string LUU_LI_KIM = "luu_li_kim", LINH_THIET = "linh_thiet", LINH_NGOC = "linh_ngoc", LOI_VIEM = "loi_viem_thach", PHOI_PHUONG = "phoi_phuong_hao_hiep",
            BICH_NGOC = "bich_ngoc_linh_lung", TIEN_NGOC = "tien_ngoc_linh_hoan", TIN_VAT = "vo_lam_minh_tin_vat", BIEU_DUONG = "vo_lam_minh_thu_bieu_duong";
        /// <summary>Danh vọng thế lực của vật phẩm: Tín Vật +5, Thư Biểu Dương +10 (yp_setValue(5, n), cộng vào thế lực đang ở)</summary>
        public static double ItemGain(string id) => id == TIN_VAT ? 5 : id == BIEU_DUONG ? 10 : 0;
        public static readonly string[] GOODS = { LUU_LI_KIM, LINH_THIET, PHOI_PHUONG, LINH_NGOC, LOI_VIEM, BICH_NGOC, TIEN_NGOC, TIN_VAT, BIEU_DUONG };
        public static bool IsGoods(string id) => id != null && Array.IndexOf(GOODS, id) >= 0;
        /// <summary>Món dùng được ở Túi đồ: hai vật phẩm danh vọng (phối phương ghép ở thẻ món, nút riêng)</summary>
        public static bool Usable(string id) => ItemGain(id) > 0;
        /// <summary>Ô atlas goods-icons đầu tiên của khối (Tools/Jx2Gen/gen_goods.py BP_FIRST_CELL, ô 370 tới 378)</summary>
        public const int FIRST_CELL = 370;
        /// <summary>Tên, lời dẫn, loại theo other.txt của server (thêm dấu chấm cuối câu, bỏ lời nhắc chuột phải); icon tranh lớn a0 của client</summary>
        public static readonly Dictionary<string, GoodsLook> LOOKS = new Dictionary<string, GoodsLook>
        {
            [LUU_LI_KIM] = new GoodsLook { Name = "Lưu Li Kim", Kind = "Thần bí", Desc = "Kim thạch ưu tú, có thể dùng để chế tạo trang sức Hào Hiệp.", Art = "jx2goods:" + (FIRST_CELL + 0), Quality = 3 },
            [LINH_THIET] = new GoodsLook { Name = "Linh Thiết", Kind = "Thần bí", Desc = "Nguyên liệu dùng để tách trang bị Linh Đồ, có thể chế tạo trang bị Hào Hiệp.", Art = "jx2goods:" + (FIRST_CELL + 1), Quality = 2 },
            [PHOI_PHUONG] = new GoodsLook { Name = "Phối Phương Trang Sức Hào Hiệp", Kind = "Thần bí", Desc = "Phối phương ghi chép công nghệ chế tạo Nhẫn Hào Hiệp.", Art = "jx2goods:" + (FIRST_CELL + 2), Quality = 3 },
            [LINH_NGOC] = new GoodsLook { Name = "Linh Ngọc", Kind = "Thần bí", Desc = "Linh thạch chứa đầy linh khí, có thể dùng Huân Chương Anh Hùng để đổi.", Art = "jx2goods:" + (FIRST_CELL + 3), Quality = 2 },
            [LOI_VIEM] = new GoodsLook { Name = "Lôi Viêm Thạch", Kind = "Thần bí", Desc = "Khoáng thạch ưu tú, có thể dùng để chế tạo trang sức Linh Đồ.", Art = "jx2goods:" + (FIRST_CELL + 4), Quality = 2 },
            [BICH_NGOC] = new GoodsLook { Name = "Bích Ngọc Linh Lung", Kind = "Thần bí", Desc = "Trân bảo hiếm có của nước Thổ Phồn.", Art = "jx2goods:" + (FIRST_CELL + 5), Quality = 3 },
            [TIEN_NGOC] = new GoodsLook { Name = "Tiên Ngọc Linh Hoàn", Kind = "Thần bí", Desc = "Linh dược giúp thân thể khỏe mạnh.", Art = "jx2goods:" + (FIRST_CELL + 6), Quality = 3 },
            [TIN_VAT] = new GoodsLook { Name = "Võ Lâm Minh Tín Vật", Kind = "Thần bí", Desc = "Tín vật của Võ Lâm Minh cho Thương nhân, có thể đổi Lòng tin Thương nhân.", Art = "jx2goods:" + (FIRST_CELL + 7), Quality = 2 },
            [BIEU_DUONG] = new GoodsLook { Name = "Võ Lâm Minh Thư Biểu Dương", Kind = "Thần bí", Desc = "Dùng để biểu dương hiệp khách có cống hiến vượt trội cho Võ Lâm Minh.", Art = "jx2goods:" + (FIRST_CELL + 8), Quality = 3 },
        };

        /* ---------- Tiệm Danh Vọng 3064–3066 ---------- */
        /// <summary>
        /// Hàng của ba tiệm mà game có món tương ứng (equip_shop_goods.txt, equip_shop_exchange.txt; mỗi tiệm cùng giá, chỉ khác task danh vọng). Hàng
        /// chưa bày (món game chưa có: Đổi Tiêu Lệnh, Kim Lăng Tửu, Xẻng Kho Báu, Hồi Tiên Đơn, Địa Long Giáp, Ma Lang Giáp, Viêm Linh Bố, Huyền Viêm
        /// Cương, phối phương Vô Hạ và vũ khí Hào Hiệp, túi quà ngoại trang, Thần Đàn Triệu Hồi Lệnh; mật tịch cao cấp, siêu cấp đã đổi ở MatTichNguon)
        /// ghi ở tài liệu mục 3.3. Linh Thiết không có ở tiệm nào của server [Đ: chờ chủ dự án chốt nguồn]
        /// </summary>
        public static BpWare[] Wares(int f)
        {
            var c = CAMPS[f];
            int k = f == 0 ? 0 : f == 1 ? 2 : 1;   // thứ tự hàng trong bảng server: Đại Lý, Tây Hạ, Thổ Phồn
            return new[]
            {
                new BpWare { Id = LINH_NGOC, Pop = TIERS[1], Cost = new[] { (VanSuc.HUAN_CHUONG, 20.0) }, Goods = 34002 + k, Ex = 31860 + k },
                new BpWare { Id = PHOI_PHUONG, Pop = TIERS[4], Cost = new[] { (VanSuc.HUAN_CHUONG, 100.0), (VanSuc.HAO_HIEP, 100.0) }, Bind = true, Goods = 33885 + k, Ex = 31743 + k },
                new BpWare { Id = LUU_LI_KIM, Pop = TIERS[4], Cost = new[] { (TIEN_AM, 200.0), (LOI_VIEM, 200.0), (LINH_NGOC, 20.0), (TrangBiBo.THAI_NHAT, 15.0) }, Goods = 34017 + k, Ex = 31875 + k },
                new BpWare { Mount = c.Mount, Pop = TIERS[4], Cost = new[] { (VanSuc.HAO_HIEP, 100.0) }, Bind = true, Goods = f == 0 ? 33862 : f == 1 ? 33861 : 33860, Ex = f == 0 ? 31715 : f == 1 ? 31716 : 31717 },
            };
        }
        /// <summary>Tiên Âm Thạch 2/1/30674 (món thưởng boss thế giới, WorldBoss.GOODS)</summary>
        public const string TIEN_AM = "tien_am_thach";
        /// <summary>Số món đổi tối đa một lần (BatchNum 1000 của món hàng; thú cưỡi một)</summary>
        public const double BATCH = 1000;

        /* ---------- Phần thưởng mốc danh vọng (shengwang_award.lua, custom award 165–169) ---------- */
        /// <summary>
        /// Mỗi mốc nhận một lần mỗi nhân vật, đổi thế lực cũng không nhận lại; xét danh vọng của thế lực đang ở. Món game chưa có vẫn ghi để nhật ký báo
        /// "game chưa có" như bảng thưởng phó bản
        /// </summary>
        public static readonly DunCard[][] AWARDS =
        {
            new[] { new DunCard { Name = "Kim Lăng Tửu", G = 2, D = 95, P = 822, N = 1, Bind = true }, new DunCard { Name = "Sinh Sinh Hóa Tán", G = 1, D = 0, P = 16, N = 99, Pot = "hp:3,mp:3", Bind = true },
                new DunCard { Name = "Hắc Ngọc Đoạn Tục Cao", G = 1, D = 0, P = 6, N = 99, Pot = "hp:3", Bind = true }, new DunCard { Name = "Vạn Vật Quy Nguyên Đơn", G = 1, D = 0, P = 11, N = 99, Pot = "mp:3", Bind = true } },
            new[] { new DunCard { Name = "Vô Hoa Tử_Loại 1", G = 2, D = 95, P = 908, N = 1 }, new DunCard { Name = "Tiêu Kiếp tán", G = 2, D = 0, P = 141, N = 3, Id = "tieu_kiep_tan", Bind = true } },
            new[] { new DunCard { Name = "Bồ Đề Tử_Loại 1", G = 2, D = 95, P = 909, N = 1 }, new DunCard { Name = "Xẻng Kho Báu", G = 2, D = 95, P = 927, N = 3 },
                new DunCard { Name = "Hào Hiệp Lệnh", G = 2, D = 95, P = 2084, N = 10, Id = VanSuc.HAO_HIEP } },
            new[] { new DunCard { Name = "Linh Thiết", G = 2, D = 1, P = 30681, N = 10, Id = LINH_THIET, Bind = true }, new DunCard { Name = "Thái Hư Hóa Hình Đơn", G = 2, D = 95, P = 914, N = 2 },
                new DunCard { Name = "Hào Hiệp Lệnh", G = 2, D = 95, P = 2084, N = 20, Id = VanSuc.HAO_HIEP } },
            new[] { new DunCard { Name = "Thái Nhất Lệnh", G = 2, D = 1, P = 30687, N = 10, Id = TrangBiBo.THAI_NHAT, Bind = true }, new DunCard { Name = "Hào Hiệp Lệnh", G = 2, D = 95, P = 2084, N = 30, Id = VanSuc.HAO_HIEP },
                new DunCard { Name = "Phiếu Đổi Mật Tịch Siêu Cấp", G = 2, D = 1, P = 30879, N = 1, Id = MatTichNguon.PHIEU } },
        };

        /* ---------- Chuỗi gtask 313–317 ---------- */
        /// <summary>Nhận gtask 313: trùng sinh 7 cấp 90 (gtask_condition 30386 "Lv 90, 7"), so cấp quy đổi 790 như KimXa.LvlOk</summary>
        public const double CHAIN_LVL = 790;
        /// <summary>Trạng thái chuỗi ở c.Mats: bước đang làm (0 là không), bước cuối đã trả, bộ đếm hạ quái</summary>
        public const string K_HELD = "bp_nv", K_DONE = "bp_xong", K_N = "bp_n";
        public const int FIRST = 313, LAST = 317;
        /// <summary>Quái Bộ tộc phản loạn (叛乱部族) ở Quỳnh Kết, Nhân Kiếm Diệp Mộng ở ải 3 Vạn Kiếm Trũng (VanKiemTrungGen dòng 2351)</summary>
        public const string MOB_PHAN_LOAN = "jxm_2440", MOB_DIEP_MONG = "vkt_2351";
        /// <summary>
        /// Năm bước theo gtask_main, gtask_condition, gtask_prize, gtask_dialog (dòng 415 tới 424, &lt;sex&gt; thay bằng {sex}); Skip là số Thiên Môn
        /// Kim Lệnh (Skip_Task 2;1;30370;n). Bước 315: Bích Ngọc Linh Lung rơi 50% mỗi lần hạ Nhân Kiếm Diệp Mộng khi đang làm bước (gtask_tsdl.txt dòng
        /// 49, trigger.lua DoTSDLTask), trả việc thì thu 10 viên. Bước 316: server lấy Tiên Ngọc Linh Hoàn khi trồng Thái Hư Cổ Thụ của Thế Lực Ba Phe
        /// (gtask_event.lua Reborn3PlantTree) mà game chưa có, nên chỉ xong được bằng 4 Thiên Môn Kim Lệnh [Đ: chờ chủ dự án chốt nguồn]
        /// </summary>
        public static readonly HpStep[] STEPS =
        {
            new HpStep { Id = 313, Name = "Tìm Tán Phổ Kham Bố Quốc Vương", Giver = VanSuc.GUIDE_ROLE, To = R_TPKB, Kind = "talk", Xp = 2000000,
                Hint = "Gặp Tán Phổ Kham Bố Quốc Vương",
                Get = new[] { "{Sex}, ngươi đã đến rồi, Võ Lâm Minh luôn có mối giao hảo với 3 nước Thổ Phồn, Đại Lý, Tây Hạ, luôn xem nhau như đồng minh. Nhưng hiện nay giữa ba nước lại xảy ra mâu thuẫn, có thể dẫn đến chiến tranh, gần đây Quốc Vương Thổ Phồn-Tán Phổ Kham Bố sức cùng lực kiệt, nên cầu viện sự giúp đỡ của Võ Lâm Minh, {sex} võ công cao cường, thông minh hơn người, ngươi hãy đại diện cho Võ Lâm Minh đến Quỳnh Kết xem thử.",
                    "Ta: Được, tại hạ sẽ cố gắng hết sức." },
                Done = new[] { "Ta: Bái kiến Tán Phổ Kham Bố Quốc Vương, tại hạ nhận sự ủy thác của Võ Lâm Minh Trưởng Lão đến Quỳnh Kết để giúp đỡ quốc vương giải quyết phiền muộn, không biết quốc vương có chỉ thị gì không?" } },
            new HpStep { Id = 314, Name = "Tiêu diệt Bộ Tộc Phản Loạn", Giver = R_TPKB, To = R_TPKB, Kind = "kill", Mob = MOB_PHAN_LOAN, Need = 100, Xp = 4500000, Skip = 1,
                Hint = "Đánh bại Bộ Tộc Phản Loạn ở Quỳnh Kết",
                Get = new[] { "{Sex} đã đến rồi à, gần đây nước Thổ Phồn đã xảy ra rất nhiều chuyện, thật khiến ta đau đầu, trước mắt có một bọn Bộ Tộc Phản Loạn thừa cơ ta đang lo chuyện của con trai nên đã tạo phản, nhờ {sex} hãy giúp ta tiêu diệt 100 Bộ Tộc Phản Loạn.",
                    "Ta: Bọn người ngày thật quá ngang ngược, ta sẽ dạy dỗ bọn chúng!" },
                Done = new[] { "Ta: Quốc vương, ta đã giải quyết chúng rồi." } },
            new HpStep { Id = 315, Name = "Thu thập Bích Ngọc Linh Lung", Giver = R_TPKB, To = R_LDD, Kind = "item", Item = BICH_NGOC, Src = MOB_DIEP_MONG, Need = 10, Rate = 0.5, Xp = 7000000, Skip = 2,
                Hint = "Thu thập Bích Ngọc Linh Lung của Nhân Kiếm Diệp Mộng ở Vạn Kiếm Trũng",
                Get = new[] { "Đa tạ {sex} đã giúp ta giải quyết mối phiền phức này.",
                    "Ta: Đây là việc ta nên làm, chẳng hay quốc vương còn việc muộn phiền gì không?",
                    "Hừm, {sex} biết chuyện đứa con ngỗ ngược Sa Ca Ninh Bố của ta đã rước họa vào thân không. Dạo trước Quốc Vương Tây Hạ tiến hành tỷ võ chiêu thân cho con gái Lý Nguyên Trân, con trai của ta đã lén đi tham gia tỷ võ, nhưng bại dưới tay của Cửu Hoàng Tử của Đại Lý, đáng lẽ Cửu Hoàng Tử có thể lấy được Lý Nguyên Trân làm vợ, nhưng con trai của ta và Lý Nguyên Trân vì thật lòng yêu nhau, nên hai người đã cùng nhau bỏ trốn đến Quỳnh Kết.",
                    "Hiện tại Quốc Vương Tây Hạ-Lý Đức Dực rất tức giận về con trai của ta, hạ lệnh nếu Lý Nguyên Trân không quay về nước thì sẽ tấn công nước Thổ Phồn, nếu chỉ có rắc rối với nước Tây Hạ thì ta còn có thể giải quyết, nhưng Quốc Vương Đại Lý biết chuyện cũng cho rằng việc làm của con trai của ta là bất kính với nước Đại Lý. Nước Đại Lý cũng gửi thông cáo rằng nếu con trai ta và Lý Nguyên Trân bỏ trốn thì cả nước Thổ Phồn sẽ không được yên ổn.",
                    "Ta: Thì ra là thế, thật đúng là phiền phức!",
                    "Tuy rằng sức mạnh của nước ta cũng không yếu, nhưng nếu cả hai nước cùng tấn công thì áp lực sẽ rất lớn.",
                    "Ta: Đúng thế, tốt nhất đừng để xảy ra chiến tranh, sẽ khiến cho người dân chịu khổ, chẳng hay quốc vương có khuyên can Sa Ca Ninh Bố Vương Tử chưa?",
                    "Nhắc đến thằng con trai đó thì ta tức chết. Đường đường là một vương tử muốn lấy mỹ nữ nào cũng được, nhưng lại phải lòng Công Chúa Tây Hạ, mấy hôm nay ta đã nói nhiều lần rồi nhưng nó vẫn không nghe, thà chết cũng phải cưới được Lý Nguyên Trân làm vợ!",
                    "Ta: ừm, đúng là một người con trai si tình. Vậy quốc vương còn có cách khác không?",
                    "Ta nghĩ ra rồi, {sex} là người của Võ Lâm Minh, ta muốn nhờ ngươi đại diện cho Võ Lâm Minh đến Hưng Khánh, giúp ta gửi lời xin lỗi đến Tán Phổ Kham Bố, hy vọng tạm dừng chiến tranh. Trước khi đi, nhờ ngươi đến Vạn Kiếm Trũng lấy về 10 Bích Ngọc Linh Lung lúc trước ta đã cất ở trong đó, để tặng cho Quốc Vương Tây Hạ-Lý Đức Dực.",
                    "Ta: Được rồi, ta sẽ xuất phát ngay." },
                Done = new[] { "Ta: Bái kiến Quốc Vương Tây Hạ, đây là món quà của Quốc Vương Thổ Phồn-Tán Phổ Kham Bố nhờ ta gửi cho ngài, mong ngài hãy nhận lấy." } },
            new HpStep { Id = 316, Name = "Thu thập Tiên Ngọc Linh Hoàn", Giver = R_LDD, To = R_LNT, Kind = "item", Item = TIEN_NGOC, Need = 10, Xp = 9500000, Skip = 4,
                Hint = "Thu thập Tiên Ngọc Linh Hoàn ở Thái Hư Cổ Thụ",
                Get = new[] { "Hừm, Quốc Vương Thổ Phồn phái ngươi đến để hòa giải sao? Ta chỉ cần đứa con gái trở về thôi, Sa Ca Ninh Bố thật chẳng ra gì, lại dẫn đứa con gái của ta đi mất, thuộc ha của ta thăm dò được Nguyên Trận đang ở Thổ Phồn ăn uống không quên nên gầy đi rất nhiều, nhờ {sex} đi tìm Thái Hư Cổ Thụ, lấy 10 Tiên Ngọc Linh Hoàn để cho Nguyên Trân dùng.",
                    "Ta: Được, Lý Nguyên Trân Công Chúa quả thật là gầy đi rất nhiều, quốc vương có thể tác hợp cho hai người đó không, đừng gây phiền phức cho nước Thổ Phồn nữa?",
                    "{Sex} có điều không biết rồi, nước ta tổ chức tỷ võ chiêu thân là hướng về hai nước Đại Lý, Thổ Phồn, đây không phải là chuyện riêng của hai nước. Nếu ta tác hợp cho chúng nghĩa là thất tín với nước Đại Lý, quan hệ thương mại tốt đẹp trước đó với nước Đại Lý sẽ hoàn toàn biến mất, việc này sẽ gây tổn thất lớn cho nước của ta.",
                    "Nhờ {sex} báo với Nguyên Trân, phụ vương luôn rất nhớ con gái, chỉ cần bình an quay trở về nước là được, bằng không ta và nước Thổ Phồn thề không đội trời chung.",
                    "Ta: ồ, thì ra phức tạp như thế, ta quay về xem thử tình hình của Lý Nguyên Trân Công Chúa." },
                Done = new[] { "Ta: Chào Nguyên Trân Công Chúa, đây là Tiên Ngọc Linh Hoàn mà phụ vương nhờ ta giao cho cô." } },
            new HpStep { Id = 317, Name = "Hồi báo Tán Phổ Kham Bố Quốc Vương", Giver = R_LNT, To = R_TPKB, Kind = "talk", Xp = 12000000,
                Hint = "Về gặp Tán Phổ Kham Bố Quốc Vương",
                Get = new[] { "Ta: Quốc Vương Tây Hạ lo cho sức khỏe của cô, hy vọng cô nhanh chóng quay về Tây Hạ, chỉ cần cô bình an về đến Tây Hạ thì những chuyện khác đều không truy cứu.",
                    "Hu hu, xin lỗi phụ vương, đã phải để cho cha lo lắng. Nhưng nữ nhi thật lòng yêu Sa Ca Ninh Bố, nữ nhi muốn sống chung với huynh ấy, hu hu, xin lỗi phụ vương.",
                    "Ta: Công chúa đừng quá đau lòng, không tốt cho sức khỏe. Cô hãy tịnh dưỡng đi, nhất định sẽ có cách giải quyết. Ta hỏi thăm Tán Phổ Kham Bố Quốc Vương." },
                Done = new[] { "{Sex}, công việc xử lý như thế nào rồi?",
                    "Ta: Ôi, Lý Đức Dực Quốc Vương vô cùng giận dữ, đồng thời bảo ta chuyển lời cho ngài, nếu như Lý Nguyên Trân không quay về nước thì Tây Hạ và Thổ Phồn thề không đội trời chung." } },
        };
        public static HpStep Step(double id) { foreach (var s in STEPS) if (s.Id == id) return s; return null; }
        /// <summary>Tên NPC của vai trong chuỗi</summary>
        public static string RoleName(string role) => role == R_TPKB ? "Tán Phổ Kham Bố Quốc Vương" : role == R_LDD ? "Lý Đức Dực Quốc Vương" : role == R_LNT ? "Lý Nguyên Trân Công Chúa" : "Võ Lâm Minh trưởng lão Bách Hiểu Sinh";
        public static string NpcOfRole(string role) => role == R_TPKB ? NPC_TPKB : role == R_LDD ? NPC_LDD : role == R_LNT ? NPC_LNT : VanSuc.GUIDE_NPC;

        /* ---------- NPC ---------- */
        /// <summary>
        /// Sáu NPC ở Đại Lý phủ [Đ], quanh Võ Lâm Minh trưởng lão Bách Hiểu Sinh. Model theo kiểu hiển thị của mẫu server (npcs.json): Cát Khâm Xích Ba
        /// 陀罗尼僧 (enemy 168b), Lý Kế Tinh 李元旭 (enemy 327), Tán Phổ Kham Bố Quốc Vương 双鞭呼延灼 (enemy 072) đã nhập; Đoạn Hòa Huyền 张择端, Lý Đức
        /// Dực Quốc Vương 大理二皇子, Lý Nguyên Trân Công Chúa 西洋贵妇 chưa nhập model nên tạm theo bảng NPC hiện có (Jx2Npcs) [Đ: chờ nhập model]
        /// </summary>
        public static readonly List<NpcDef> NPCS = new List<NpcDef>
        {
            new NpcDef { Id = NPC_DHH, Name = "Đoạn Hòa Huyền", Role = ROLE, Map = VanSuc.NPC_MAP, X = 150.5, Y = 94.5, Look = new Look { Body = "human", Model = "jx2:passby_037_037_037a:55", Scale = 1 }, Hint = "Thế lực Đại Lý" }, // 段和玄
            new NpcDef { Id = NPC_CKXB, Name = "Cát Khâm Xích Ba", Role = ROLE, Map = VanSuc.NPC_MAP, X = 156.5, Y = 94.5, Look = new Look { Body = "human", Model = "jx2:enemy_168_168_168b:60", Scale = 1 }, Hint = "Thế lực Thổ Phồn" }, // 噶钦赤巴
            new NpcDef { Id = NPC_LKT, Name = "Lý Kế Tinh", Role = ROLE, Map = VanSuc.NPC_MAP, X = 162.5, Y = 94.5, Look = new Look { Body = "human", Model = "jx2:enemy_327_327_327_327:60", Scale = 1 }, Hint = "Thế lực Tây Hạ" }, // 李继星
            new NpcDef { Id = NPC_TPKB, Name = "Tán Phổ Kham Bố Quốc Vương", Role = R_TPKB, Map = VanSuc.NPC_MAP, X = 146.5, Y = 114.5, Look = new Look { Body = "human", Model = "jx2:enemy_072_072_072_072:60", Scale = 1 }, Hint = "Quốc Vương Thổ Phồn" }, // 赞普堪布
            new NpcDef { Id = NPC_LDD, Name = "Lý Đức Dực Quốc Vương", Role = R_LDD, Map = VanSuc.NPC_MAP, X = 152.5, Y = 114.5, Look = new Look { Body = "human", Model = "jx2:passby_037_037_037a:55", Scale = 1 }, Hint = "Quốc Vương Tây Hạ" }, // 李德翊
            new NpcDef { Id = NPC_LNT, Name = "Lý Nguyên Trân Công Chúa", Role = R_LNT, Map = VanSuc.NPC_MAP, X = 158.5, Y = 114.5, Look = new Look { Body = "human", Model = "jx2:passby_074_074_074a:60", Scale = 1, Female = true }, Hint = "Công Chúa Tây Hạ" }, // 李元珍
        };
        /// <summary>NPC của tính năng này (việc sư môn không chọn làm người nhận thư, để chuỗi ngẫu nhiên của sim không đổi)</summary>
        public static bool IsNpc(string id) { foreach (var n in NPCS) if (n.Id == id) return true; return false; }

        /* ---------- Lời NPC (dhx_npc.lua, shengwang_award.lua) ---------- */
        public const string SAY_OTHER = "Ngươi đã gia nhập thế lực khác, vậy còn đến đây làm gì? Chẳng lẽ có ý đồ gì?";
        public const string SAY_LVL = "Đạt chuyển sinh 5 cấp 90 và gia nhập lưu phái sẽ có thể gia nhập thế lực!";
        public const string SAY_LEAVE = "Rời khỏi thế lực sẽ xóa bỏ độ cống hiến thế lực, quyết định rời khỏi?";
        public const string SAY_AWARD = "Mỗi mốc phần thưởng của danh vọng chỉ được nhận 1 lần, sau khi đổi thế lực cũng không thể nhận lại";
        public const string SAY_NO_CAMP = "Chưa gia nhập thế lực bất kỳ";

        /// <summary>Dòng công dụng ở thẻ món hàng (Shops.UseLine)</summary>
        public static string UseLine(string id)
        {
            double n = ItemGain(id);
            if (n > 0) return "Dùng: cộng " + Js.Grp(n) + " danh vọng thế lực của thế lực đang gia nhập.";
            if (id == PHOI_PHUONG) return "Ghép Hào Hiệp Giới hay Hào Hiệp Bội: 1 phối phương, " + Js.Grp(HaoHiep.LUU_LI_KIM_N) + " Lưu Li Kim, " + Js.Grp(HaoHiep.LINH_THIET_N) + " Linh Thiết, "
                + Js.Grp(HaoHiep.HAO_HIEP_N) + " Hào Hiệp Lệnh và " + Js.Grp(HaoHiep.VANG) + " vàng.";
            if (id == LUU_LI_KIM || id == LINH_THIET) return "Nguyên liệu ghép trang sức Hào Hiệp (Phối Phương Trang Sức Hào Hiệp).";
            if (id == LINH_NGOC || id == LOI_VIEM) return "Nguyên liệu đổi Lưu Li Kim ở Tiệm Danh Vọng thế lực.";
            if (id == BICH_NGOC) return "Vật nhiệm vụ Thu thập Bích Ngọc Linh Lung, trả ở Lý Đức Dực Quốc Vương.";
            if (id == TIEN_NGOC) return "Vật nhiệm vụ Thu thập Tiên Ngọc Linh Hoàn, trả ở Lý Nguyên Trân Công Chúa.";
            return null;
        }
    }
}
