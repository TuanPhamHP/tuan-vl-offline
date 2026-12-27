// Nguồn mật tịch theo JX2, vòng M3 của docs/thiet-ke/mat-tich-day-du.md (mục 5, 9). Chỉ dữ liệu và hàm thuần; luật chạy ở
// Sim/Game.MatTichNguon.cs. Bằng chứng server ở ~/personal/lackiem-scratch-backup/mat-tich/nguon.md:
//  - quái rơi phổ thông cao 60–66: settings/droprate/npcdroprate*.ini, cột vật rơi của npcs.txt (mục 1);
//  - việc sư môn: task/random/task_head.lua PayAward (mục 2, 3);
//  - Lương Sơn: missions/liangshan/npc/box.lua tClause4 và item/shimen_book_bag.lua, bảng t_FactionBook (mục 4);
//  - tiệm Chân Quyển 3003, 3039 và tiệm danh vọng 3064–3066: settings/item/equip_shop/*.txt (mục 5, 6, 7);
//  - Nhà Sưu Tầm Mật Tịch và Mật Tịch Siêu Cấp 90 (Bí Điển) theo VNG (web.md phụ lục);
//  - [Siêu] Mật Tịch Siêu Cấp 99 và Mảnh Mật Tịch 99 theo VNG 07/2026 (vòng M7, Data/MatTich99.cs).
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    /// <summary>
    /// Một đường đổi mật tịch: món hàng nộp (khóa c.Mats, số), vàng JX2, sách nộp (nhóm, số cuốn, cùng hệ phái với cuốn nhận), thứ nhận (cuốn
    /// thuộc nhóm OutGrp đúng hệ phái người chơi hay hệ phái ngẫu nhiên, hoặc món hàng OutGoods), danh vọng phe cần (−1 là không cần)
    /// </summary>
    public sealed class MtTrade
    {
        public string Id, Scope, Name, Src;
        public (string Id, double N)[] Mats = new (string, double)[0];
        public double Vang;
        public string InGrp; public int InN; public bool InSame;
        public string OutGrp; public bool Own;
        public string OutGoods; public double OutN;
        public int Faction = -1; public double PopMin;
    }

    public static class MatTichNguon
    {
        /* ---------- Món mới (khóa c.Mats, không đổi cấu trúc save) ---------- */
        /// <summary>Túi mật tịch sư môn cao cấp 2/1/30627, Phiếu Đổi Mật Tịch Siêu Cấp 2/1/30879, Mảnh Mật Tịch Siêu Cấp 90 (VNG, không có id server)</summary>
        public const string TUI = "tui_mat_tich_su_mon_cao_cap", PHIEU = "phieu_doi_mat_tich_sieu_cap", MANH90 = "manh_mat_tich_sc90";
        /// <summary>Mảnh Mật Tịch 99 (VNG 07/2026, không có id server), ghép [Siêu] Mật Tịch Siêu Cấp 99 đúng hệ phái</summary>
        public const string MANH99 = "manh_mat_tich_99";
        public static bool IsGoods(string id) => id == TUI || id == PHIEU || id == MANH90 || id == MANH99;
        /// <summary>Dòng công dụng trên thẻ món (Shops.UseLine); cả Mảnh Mật Tịch của boss thế giới, nay đổi được Chân Quyển</summary>
        public static string UseLine(string id) =>
            id == TUI ? "Dùng: mở ra một trong " + LS_BOOKS.Length + " cuốn mật tịch sư môn trung cấp, chia đều." :
            id == PHIEU ? "Nâng 5 Chân Quyển cao cấp cùng hệ phái lên siêu cấp ở Tiệm Danh Vọng (Đại Lý phủ), cần thêm 1.000 Hào Hiệp Lệnh và danh vọng Vạn người ngưỡng mộ." :
            id == MANH90 ? "Đổi Bí Điển ở Nhà Sưu Tầm Mật Tịch (Phụng Tường phủ): 100 mảnh một cuốn hệ phái ngẫu nhiên, 200 mảnh một cuốn đúng hệ phái." :
            id == MANH99 ? "Đổi [Siêu] Mật Tịch Siêu Cấp 99 ở Nhà Sưu Tầm Mật Tịch (Phụng Tường phủ): 100 mảnh một cuốn đúng hệ phái. Mua ở Tiệm Danh Vọng Tụ Bảo Trai (Đại Lý phủ)." :
            id == WorldBoss.MANH_MAT_TICH ? "Đổi Chân Quyển ở Nhà Sưu Tầm Mật Tịch (Phụng Tường phủ): 50 mảnh cộng 10 vàng một cuốn đúng hệ phái." : null;
        /// <summary>
        /// Tên, lời dẫn theo other.txt của server (túi, phiếu) và theo VNG (mảnh). Icon gốc client (atlas Jx2Goods, Tools/Jx2Gen/gen_goods.py):
        /// túi dùng secr_001a0.spr như server (ô 6 có sẵn), phiếu 礼品包装纸80.spr, mảnh dùng icon Mảnh Mật Tịch 2/1/30669 散落的秘籍碎片a0.spr.
        /// Lời dẫn của phiếu sửa "2 quyển" thành "5 quyển" cho khớp bảng tiệm danh vọng (equip_shop_exchange 31803) [Đ]
        /// </summary>
        public static readonly Dictionary<string, GoodsLook> LOOKS = new Dictionary<string, GoodsLook>
        {
            [TUI] = new GoodsLook { Name = "Túi mật tịch sư môn cao cấp", Kind = "Túi", Desc = "Mở ra có thể ngẫu nhiên nhận được một mật tịch sư môn cao cấp lưu phái.", Art = "jx2goods:6", Quality = 3 },
            [PHIEU] = new GoodsLook { Name = "Phiếu Đổi Mật Tịch Siêu Cấp", Kind = "Thần bí", Desc = "Khi danh vọng thế lực đạt Vạn người ngưỡng mộ, sẽ có thể vào Tiệm Danh Vọng đổi 1 quyển Mật Tịch Siêu Cấp; cần tiêu hao 5 quyển Mật Tịch Cao Cấp tương ứng.", Art = "jx2goods:288", Quality = 4 },
            [MANH90] = new GoodsLook { Name = "Mảnh Mật Tịch Siêu Cấp 90", Kind = "Mảnh mật tịch", Desc = "Đủ 100 mảnh đổi một cuốn Bí Điển ngẫu nhiên ở Nhà Sưu Tầm Mật Tịch, 200 mảnh đổi cuốn đúng hệ phái.", Art = "jx2goods:289", Quality = 4 },
            // Tên, loại, lời dẫn theo ảnh VNG mt-5.jpg ("Loại: Thần bí"); icon dùng lại icon Mảnh Mật Tịch Siêu Cấp 90, không vẽ mới
            [MANH99] = new GoodsLook { Name = "Mảnh Mật Tịch 99", Kind = "Thần bí", Desc = "Thu thập đủ 100 mảnh có thể ghép thành 1 Mật Tịch Siêu Cấp 99 tương ứng với lưu phái ở Nhà Sưu Tầm Mật Tịch.", Art = "jx2goods:289", Quality = 4 },
        };

        /* ---------- Nhà Sưu Tầm Mật Tịch (VNG) ---------- */
        /// <summary>Vai NPC, cũng là id bảng giao diện đổi mật tịch</summary>
        public const string ROLE = "nhasuutam";
        /// <summary>
        /// Phụng Tường phủ (jx500), tọa độ VNG 221/195 quy ra ô sim (221 × 8, 195 × 16 ô 32 đơn vị, jx2world.cell_sim) là (158,7; 153,0), ô đi
        /// được gần nhất (158,5; 153,5). Model tạm của Hành Cước Thương Nhân (lão thương nhân đi khắp nơi) vì VNG không có mẫu trong server [Đ]
        /// </summary>
        public const string NPC_ID = "jx500_nstmt", NPC_MAP = "jx500", NPC_NAME = "Nhà Sưu Tầm Mật Tịch";
        public static readonly List<NpcDef> NPCS = new List<NpcDef>
        {
            new NpcDef { Id = NPC_ID, Name = NPC_NAME, Role = ROLE, Map = NPC_MAP, X = 158.5, Y = 153.5, Look = new Look { Body = "human", Model = "jx2:passby_076_076_076a:60", Scale = 1 }, Hint = "Đổi mật tịch" },
        };
        /// <summary>Lời mở đầu (ảnh hội thoại VNG 2019)</summary>
        public const string SAY = "Khi còn trẻ lão phu từng tung hoành khắp võ lâm để truy tìm những cuốn mật tịch các môn phái. Lão phu có thể đổi cho ngươi một vài cuốn mật tịch quý mà lão phu đã có.";

        /* ---------- 1. Quái rơi phổ thông cao (npcdroprate*.ini, RandRate / RandRange 1.000.000, một lần gieo mỗi con) ---------- */
        /// <summary>
        /// Quái game jxm_&lt;dòng npcs.txt&gt; → cuốn và xác suất mỗi con: Dơi hút máu 60 (017), Âm Hồn 60 (115), Đồng nhân 61 (204), Cá sấu 62 (020),
        /// Thiên Âm Võ Sĩ 62 (402), Cô Lâu đao thủ 63 (089), Oan Hồn 63 (162), Tà Tăng 64 (052), Kiếm Tà 65 (077), Mãng Khấu 66 (033).
        /// Boss Lan Hoa, Anh Tử (npcdropratelanhua_viet.ini: 59–63, 64–66, Ngũ Hành 155) có bảng rơi riêng ở Data/LanHoa.DROP, gieo bằng cùng MtRng
        /// </summary>
        public static readonly Dictionary<string, (int Book, double P)> MOB_DROP = new Dictionary<string, (int, double)>
        {
            ["jxm_35"] = (60, 800e-6), ["jxm_180"] = (60, 500e-6), ["jxm_395"] = (61, 800e-6), ["jxm_38"] = (62, 800e-6), ["jxm_707"] = (62, 800e-6),
            ["jxm_140"] = (63, 800e-6), ["jxm_354"] = (63, 800e-6), ["jxm_85"] = (64, 300e-6), ["jxm_126"] = (65, 300e-6), ["jxm_57"] = (66, 100e-6),
        };
        /// <summary>Cuốn quái mob rơi với số ngẫu nhiên r trong [0, 1); 0 là không rơi</summary>
        public static int MobDrop(string mob, double r) => mob != null && MOB_DROP.TryGetValue(mob, out var d) && r < d.P ? d.Book : 0;

        /* ---------- 2. Việc sư môn (task_head.lua PayAward) ---------- */
        /// <summary>
        /// Mỗi việc xong gieo SM_ROLLS lần; mỗi lần SM_SPE ra thưởng đặc biệt: SM_STONE mảnh Băng thạch (game không có, bỏ trống [Đ]), rồi từ
        /// cấp SM_LVL SM_BOOK cuốn "Mật tịch" sơ cấp của hệ phái, rồi SM_BOOK cuốn "Tâm Pháp", còn lại một cuốn phổ thông theo bảng cấp
        /// </summary>
        public const int SM_ROLLS = 2;
        public const double SM_LVL = 45, SM_SPE = 0.05, SM_STONE = 0.40, SM_BOOK = 0.20;
        /// <summary>
        /// Bảng phổ thông theo cấp: dưới 30 speAward1 (51–58), 30–49 speAward2 (51–63), từ 50 speAward3 (51–66), chia đều. Phạm vi bỏ phổ thông
        /// thấp 51–59 nên trúng cuốn đó thì không nhận gì; trúng 60–66 thì nhận [Đ]
        /// </summary>
        public static readonly int[] SPE1 = Seq(51, 58), SPE2 = Seq(51, 63), SPE3 = Seq(51, 66);
        public const int PHO_MIN = 60;
        static int[] Seq(int a, int b) { var r = new int[b - a + 1]; for (int i = 0; i < r.Length; i++) r[i] = a + i; return r; }

        /// <summary>
        /// Một lần gieo của PayAward theo đúng thứ tự random của server; trả mã cuốn hoặc 0. so là cặp sơ cấp của hệ phái (cuốn "Mật tịch" mã
        /// nhỏ, cuốn "Tâm Pháp" mã lớn; null hay rỗng khi hệ phái không có). Server chỉ có bảng FactionBook cho 14 hệ phái cũ; game cho mọi hệ
        /// phái có cặp sơ cấp [Đ]
        /// </summary>
        public static int SectRoll(double lvl, int[] so, Func<double> r)
        {
            if (!(r() < SM_SPE)) return 0;
            if (r() < SM_STONE) return 0;
            bool has = so != null && so.Length >= 2;
            if (r() < SM_BOOK && lvl >= SM_LVL) return has ? so[0] : 0;
            if (r() < SM_BOOK && lvl >= SM_LVL) return has ? so[1] : 0;
            var t = lvl >= 50 ? SPE3 : lvl >= 30 ? SPE2 : SPE1;
            int b = t[(int)Math.Min(t.Length - 1, Math.Floor(r() * t.Length))];
            return b >= PHO_MIN ? b : 0;
        }

        /* ---------- 3. Boss sư môn ---------- */
        /// <summary>
        /// Túi cao thủ ra mật tịch trung cấp 20 phần nghìn (BossSuMon.CHEST_BOOK, boss_baoxiang_*.lua). Server cho cuốn của phái boss (chỉ 7 phái
        /// cũ, người chơi đánh boss phái mình); game cho cuốn trung cấp đúng hệ phái người mở, đủ 22 hệ phái có cuốn trung cấp [Đ]
        /// </summary>
        public static int BsmBook(string branch) => Of("trung", branch)?.Id ?? 0;

        /* ---------- 4. Lương Sơn ---------- */
        /// <summary>
        /// Boss nhóm LS_GROUP (tBoss[4] của tmission.lua, LuongSonGen.BOSS_GROUP) ở Tụ Nghĩa: LS_BAG_P ra Túi mật tịch sư môn cao cấp. Server
        /// ghi 280/10.000 (box.lua tClause4) nhưng chỉ đặt rương box.lua qua dropBox(npc, 0) đã bị comment, stage_6.lua dùng box_ib.lua mà dòng
        /// túi ở đó cũng comment. Chủ dự án chốt 27/12/2026: giữ nguồn này, gieo riêng khi hạ boss nhóm 4 (không chen vào bảng thẻ) với tỉ lệ
        /// 10%, lệch server
        /// </summary>
        public const int LS_GROUP = 4;
        public const double LS_BAG_P = 0.10;
        /// <summary>17 cuốn trung cấp của t_FactionBook (missionaward_equip_tbl.lua dòng 1192–1211), trọng số đều, không theo hệ phái người mở</summary>
        public static readonly int[] LS_BOOKS = { 166, 167, 168, 169, 170, 171, 172, 173, 174, 175, 176, 177, 178, 179, 198, 202, 203 };
        public static bool LsBag(int group, double r) => group == LS_GROUP && r < LS_BAG_P;

        /* ---------- Phiếu Đổi Mật Tịch Siêu Cấp ---------- */
        /// <summary>
        /// Server không có nguồn phiếu. Shiina có Bách Bảo Rương 1% ra một cuốn siêu cấp; game không có Bách Bảo Rương nên cho Rương Vàng Đại
        /// Chiến của boss thế giới (mỗi ngày một rương) 1% ra một phiếu [Đ]
        /// </summary>
        public const double WB_PHIEU_P = 0.01;

        /* ---------- Đường đổi ---------- */
        /// <summary>Phạm vi của đường đổi: Nhà Sưu Tầm Mật Tịch, hay tiệm danh vọng của phe f ("dv" + f)</summary>
        public const string S_NST = "nst";
        public static string ScopeDv(int f) => "dv" + f;
        /// <summary>Danh vọng cần ở tiệm danh vọng: server 40.000 "Cựu phụ thịnh danh" và 80.000 "Vạn người ngưỡng mộ" của danh vọng thế lực;
        /// game chỉ có ba phe danh vọng trần 40.000, nên lấy mốc cùng tên của game (DanhVong.TIERS) [Đ]</summary>
        public static double PopCao => DanhVong.TIERS[4];
        public static double PopSieu => DanhVong.TIERS[5];

        public static readonly List<MtTrade> TRADES = BuildTrades();
        static List<MtTrade> BuildTrades()
        {
            var l = new List<MtTrade>
            {
                // Tiệm 3003, 3039 server mở bằng cách dùng món (tianmenjinling.lua, mijicanye.lua), không có NPC: đặt ở Nhà Sưu Tầm [Đ]
                new MtTrade { Id = "cq_tmkl", Scope = S_NST, Name = "Đổi Thiên Môn Kim Lệnh lấy Chân Quyển", Src = "Tiệm tạp hóa Thiên Môn Kim Lệnh (3003)",
                    Mats = new[] { (TrangBiBo.KIM, 2.0) }, OutGrp = "chan", Own = true },
                new MtTrade { Id = "cq_manh", Scope = S_NST, Name = "Đổi Mảnh Mật Tịch lấy Chân Quyển", Src = "Tiệm Mảnh Mật Tịch (3039)",
                    Mats = new[] { (WorldBoss.MANH_MAT_TICH, 50.0) }, Vang = 10, OutGrp = "chan", Own = true },
                new MtTrade { Id = "trung_5so", Scope = S_NST, Name = "Đổi mật tịch cấp 45 thành cấp 70", Src = "VNG 2010",
                    InGrp = "so", InN = 5, Vang = 100, OutGrp = "trung" },
                new MtTrade { Id = "bd_lenh5", Scope = S_NST, Name = "Đổi Mật Tịch Siêu Cấp 90 ngẫu nhiên", Src = "VNG 2021",
                    Mats = new[] { (TrangBiBo.CANG, 5.0), (TrangBiBo.KIM, 5.0) }, OutGrp = "bidien" },
                new MtTrade { Id = "bd_lenh10", Scope = S_NST, Name = "Đổi Mật Tịch Siêu Cấp 90 theo hệ phái", Src = "VNG 2021",
                    Mats = new[] { (TrangBiBo.CANG, 10.0), (TrangBiBo.KIM, 10.0) }, OutGrp = "bidien", Own = true },
                new MtTrade { Id = "bd_manh100", Scope = S_NST, Name = "Ghép mảnh lấy Mật Tịch Siêu Cấp 90 ngẫu nhiên", Src = "VNG 2021",
                    Mats = new[] { (MANH90, 100.0) }, OutGrp = "bidien" },
                new MtTrade { Id = "bd_manh200", Scope = S_NST, Name = "Ghép mảnh lấy Mật Tịch Siêu Cấp 90 theo hệ phái", Src = "VNG 2021",
                    Mats = new[] { (MANH90, 200.0) }, OutGrp = "bidien", Own = true },
                // [Siêu] Mật Tịch Siêu Cấp 99 (VNG 07/2026): 10 + 10 lệnh ra cuốn hệ phái ngẫu nhiên, không khóa; 100 Mảnh Mật Tịch 99 ra cuốn đúng
                // hệ phái (VNG ghép bằng chuột phải và phát cuốn khóa; game đặt ở Nhà Sưu Tầm, sách chưa có cờ khóa) [Đ]
                new MtTrade { Id = "s99_lenh10", Scope = S_NST, Name = "Đổi Mật Tịch Siêu Cấp 99 ngẫu nhiên", Src = "VNG 2026",
                    Mats = new[] { (TrangBiBo.CANG, 10.0), (TrangBiBo.KIM, 10.0) }, OutGrp = MatTich99.GRP },
                new MtTrade { Id = "s99_manh100", Scope = S_NST, Name = "Ghép mảnh lấy Mật Tịch Siêu Cấp 99 theo hệ phái", Src = "VNG 2026",
                    Mats = new[] { (MANH99, 100.0) }, OutGrp = MatTich99.GRP, Own = true },
                new MtTrade { Id = "manh90_1", Scope = S_NST, Name = "Mua 1 Mảnh Mật Tịch Siêu Cấp 90", Src = "VNG 2021", Vang = 600, OutGoods = MANH90, OutN = 1 },
                new MtTrade { Id = "manh90_10", Scope = S_NST, Name = "Mua 10 Mảnh Mật Tịch Siêu Cấp 90", Src = "VNG 2021", Vang = 6000, OutGoods = MANH90, OutN = 10 },
            };
            // Tiệm danh vọng 3064–3066 ứng với ba tiệm danh vọng 3074–3076 của game theo thứ tự phe [Đ]
            for (int f = 0; f < DanhVong.FACTIONS.Length; f++)
            {
                l.Add(new MtTrade { Id = "dv_cao_" + f, Scope = ScopeDv(f), Name = "Nâng 5 Chân Quyển lên Chân Quyển cao cấp", Src = "Tiệm danh vọng (3064–3066)",
                    Mats = new[] { (VanSuc.HAO_HIEP, 400.0) }, InGrp = "chan", InN = 5, InSame = true, OutGrp = "cao", Own = true, Faction = f, PopMin = PopCao });
                l.Add(new MtTrade { Id = "dv_sieu_" + f, Scope = ScopeDv(f), Name = "Nâng 5 Chân Quyển cao cấp lên siêu cấp", Src = "Tiệm danh vọng (3064–3066)",
                    Mats = new[] { (VanSuc.HAO_HIEP, 1000.0), (PHIEU, 1.0) }, InGrp = "cao", InN = 5, InSame = true, OutGrp = "sieu", Own = true, Faction = f, PopMin = PopSieu });
            }
            // Mảnh Mật Tịch 99: VNG lấy từ tính năng Tụ Bảo Trai và quà Đua Top, game chưa có hai nguồn đó; game bán ở Tiệm Danh Vọng Tụ Bảo Trai
            // (phe 2, tiệm 3076) bằng Hào Hiệp Lệnh, cần danh vọng Vạn người ngưỡng mộ như đường lên siêu cấp; 100 mảnh tốn 1.000 Hào Hiệp Lệnh,
            // bằng phần Hào Hiệp Lệnh của đường lên Chân Quyển siêu cấp [Đ]
            l.Add(new MtTrade { Id = "manh99_1", Scope = ScopeDv(MANH99_DV), Name = "Mua 1 Mảnh Mật Tịch 99", Src = "Tụ Bảo Trai (VNG 2026)",
                Mats = new[] { (VanSuc.HAO_HIEP, MANH99_HHL) }, OutGoods = MANH99, OutN = 1, Faction = MANH99_DV, PopMin = PopSieu });
            l.Add(new MtTrade { Id = "manh99_10", Scope = ScopeDv(MANH99_DV), Name = "Mua 10 Mảnh Mật Tịch 99", Src = "Tụ Bảo Trai (VNG 2026)",
                Mats = new[] { (VanSuc.HAO_HIEP, MANH99_HHL * 10) }, OutGoods = MANH99, OutN = 10, Faction = MANH99_DV, PopMin = PopSieu });
            return l;
        }
        /// <summary>Phe bán Mảnh Mật Tịch 99 (Tụ Bảo Trai) và giá mỗi mảnh bằng Hào Hiệp Lệnh [Đ]</summary>
        public const int MANH99_DV = 2;
        public const double MANH99_HHL = 10;
        public static MtTrade Trade(string id) => TRADES.Find(t => t.Id == id);
        public static List<MtTrade> TradesOf(string scope) => TRADES.FindAll(t => t.Scope == scope);

        /* ---------- Tra sách ---------- */
        /// <summary>Cuốn nhóm grp của hệ phái branch (mỗi hệ phái một cuốn mỗi nhóm từ trung cấp trở lên); null khi không có</summary>
        public static BookDef Of(string grp, string branch)
        {
            if (branch == null || !Jx2Books.Loaded) return null;
            foreach (var b in Jx2Books.BOOKS) if (b.Grp == grp && b.Branch == branch) return b;
            return null;
        }
        /// <summary>Mọi cuốn nhóm grp (hệ phái ngẫu nhiên chọn đều trong đây)</summary>
        public static List<BookDef> Pool(string grp) => Jx2Books.BOOKS.FindAll(b => b.Grp == grp);
        /// <summary>Cặp sơ cấp của hệ phái, cuốn "Mật tịch" trước; rỗng khi không có</summary>
        public static int[] SoPair(string branch)
        {
            if (branch == null || !Jx2Books.Loaded) return new int[0];
            var l = new List<int>(); foreach (var b in Jx2Books.BOOKS) if (b.Grp == "so" && b.Branch == branch) l.Add(b.Id);
            l.Sort(); return l.ToArray();
        }
    }
}
