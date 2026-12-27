// Lương Sơn tín vật, Xuyên Vân Tiễn gọi hào kiệt Lương Sơn (Boss Trung, Tiểu Boss, hiếm khi Boss Đại Hoàng Kim) và túi chìa khóa vàng Lương Sơn ở
// Ngự Các (docs/thiet-ke/boss-hoang-kim.md mục 10; chủ dự án chốt 27/12/2026 theo server JX2, Boss Hoàng Kim chạy mỗi ngày). Nguồn:
// script/online/liangshanboss/: lsb_trigger.lua (quái quanh Phượng Tường rơi tín vật 20%), item/lsxinwu.lua (9 tín vật, 5 lần mỗi ngày),
// item/chuanyunjian.lua (1 Xuyên Vân Tiễn), item/xiaohechuanyunjian.lua, xiaobaochuanyunjian.lua, xiaobaolsjys.lua, dabaolsjys.lua (túi), lsb_head.lua
// (LSB_CreateBoss, LSB_Is_Num_Allow, LSB_Allow_GlodBoss, LSB_Create_Mid_Boss, LSB_Create_Sma_Boss, LSB_Check_NpcName), lsb_npc_table.lua
// (LSB_NPC_SELECT, LSB_NPC_MID_BOSS, LSB_NPC_SMA_BOSS), npc/mid_boss_death.lua, sma_boss_death.lua, npc/box/box_c.lua, box_d.lua, box_e.lua,
// lsb_define.lua; settings/npcs.txt dòng 2557 tới 2597 (chỉ số), other.txt dòng 1746 tới 1752 (tên, lời dẫn, tranh). Luật ở Sim/Game.HoangKimGoi.cs.
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    /// <summary>Một hào kiệt gọi được: id mẫu server, tên, trọng số chọn, mẫu quái game</summary>
    public sealed class HgBoss
    {
        public string Id, Name; public double W; public MobDef Mob;
    }

    public static class HoangKimGoi
    {
        /* ---------- Món (khóa c.Mats, không đổi save) ---------- */
        public const string TIN_VAT = "ls_tin_vat", XVT = "xuyen_van_tien", XVT_NHO = "xuyen_van_tien_nho", XVT_LON = "xuyen_van_tien_lon",
            KEY_BAO_10 = "ls_chia_khoa_bao_10", KEY_BAO_50 = "ls_chia_khoa_bao_50";
        /// <summary>Túi mở ra món: Xuyên Vân Tiễn Nhỏ 1, Lớn 10 Xuyên Vân Tiễn; hai túi chìa khóa vàng Lương Sơn 10 và 50 chìa</summary>
        public static (string Out, double N) BagOf(string id) => id == XVT_NHO ? (XVT, 1) : id == XVT_LON ? (XVT, 10) : id == KEY_BAO_10 ? (HoangKim.KEY, 10) : id == KEY_BAO_50 ? (HoangKim.KEY, 50) : (null, 0);
        /// <summary>
        /// Giá Ngự Các (xu). Bản offline không bán các món này (ib.txt không có dòng); quy từ số của server theo tỉ lệ 1 xu khoảng 3,5 vàng của bảng
        /// đổi Võ Lâm Bảo Hạp (Chìa Khóa Vàng 1.200 vàng hay 349 xu) [Đ]: Xuyên Vân Tiễn giá 250.000 đồng (25 vàng, cột giá other.txt) ra 7 xu mỗi
        /// mũi; chìa khóa vàng Lương Sơn đổi 50 vàng (cộng 100 Mật Bảo Rương) ra 15 xu mỗi chìa
        /// </summary>
        public const double XU_XVT_NHO = 7, XU_XVT_LON = 70, XU_KEY_BAO_10 = 150, XU_KEY_BAO_50 = 750;

        /* ---------- Rơi tín vật (lsb_trigger.lua) ---------- */
        /// <summary>Cấp 80 đã vào phái, hạ đúng quái của ba map quanh Phượng Tường thì 20% rơi 1 Lương Sơn tín vật</summary>
        public const double DROP_P = 0.2;
        /// <summary>
        /// Quái rơi tín vật theo map: Long Môn trấn (Nhất Phẩm Đường Mật Sứ, Cao thủ quan ngoại), Bắc Phụng Tường (Yêu cơ Ba Tư, Tây Vực Hãn Phụ, game
        /// dựng bằng mẫu Tả hộ pháp, Hồng bào sứ giả theo npc_replace_name), Nam Phụng Tường (Tây Bắc Tráng Hán, Tây Bắc Yên Hán)
        /// </summary>
        public static readonly Dictionary<string, string[]> DROP_MOBS = new Dictionary<string, string[]>
        {
            ["jx507"] = new[] { "jxm_1421", "jxm_1422" }, ["jx504"] = new[] { "jxm_86", "jxm_89" }, ["jx501"] = new[] { "jxm_1419", "jxm_1420" },
        };

        /* ---------- Gọi hào kiệt ---------- */
        /// <summary>9 tín vật một lần, mỗi ngày 5 lần (MAX_USE_TIMES); Xuyên Vân Tiễn 1 mũi, không giới hạn lần</summary>
        public const double TIN_NEED = 9, TIN_MAX = 5;
        /// <summary>Hai món chung thời gian chờ SetItemUseLapse(18 * 60 * 2): 120 giây</summary>
        public const double CD = 120;
        /// <summary>LSB_NPC_SELECT: Boss Đại Hoàng Kim 6, Boss Trung 60, Tiểu Boss 934 trên 1000</summary>
        public const double W_GOLD = 6, W_MID = 60, W_SMA = 934, SELECT_RAND = 1000;
        /// <summary>
        /// Boss Đại Hoàng Kim chỉ ra khi chưa có Boss Đại Hoàng Kim nào, ngoài 2 giờ tới 10 giờ (LSB_Allow_GlodBoss) và hôm nay mới gọi ra dưới 2
        /// con (LSB_Is_Num_Allow; server đếm chung máy chủ, game đếm cho nhân vật [Đ]); không thì đổi thành random(2, 3), Boss Trung hay Tiểu Boss
        /// </summary>
        public const double GOLD_MAX = 2, GOLD_OFF_FROM = 2, GOLD_OFF_TO = 10;
        /// <summary>Sống 10 phút (Boss Trung), 5 phút (Tiểu Boss); rương sống 3 phút</summary>
        public const double LIFE_MID = 10 * 60, LIFE_SMA = 5 * 60, BOX_LIFE = 3 * 60;
        /// <summary>
        /// Chỉ số npcs.txt (chung mọi mẫu): cấp 85, sinh lực 300.000 (Boss Trung), 200.000 (Tiểu Boss), công ngoại, nội 800–1000, chính xác 2000, né 30,
        /// phòng thủ ngoại, nội 100 điểm 20%, phạm vi 1200. Chiêu 624 (634 ở Chu Vũ, An Đạo Toàn) cấp 2 gộp vào đòn thường đánh gần [Đ]
        /// </summary>
        public const double LVL = 85, HP_MID = 300000, HP_SMA = 200000, ATK_MIN = 800, ATK_MAX = 1000, ACC = 2000, DODGE = 30, DEF = 100, DEF_P = 0.2;
        /// <summary>Khóa c.Mats: ngày và số lần dùng tín vật; mốc (ms) lần gọi gần nhất; ngày và số Boss Đại Hoàng Kim gọi ra hôm nay</summary>
        public const string K_TIN_DAY = "hg_tin_ngay", K_TIN_N = "hg_tin_lan", K_CD = "hg_cd", K_GOLD_DAY = "hg_vang_ngay", K_GOLD_N = "hg_vang_lan";

        /// <summary>Tốc chạy 20 đổi 3,8, khung đòn 18 đổi 1,1 giây như Boss Hoàng Kim; tỉ lệ model như mẫu phó bản Lương Sơn, Boss Trung (Boss? 2) gấp 1,3</summary>
        static HgBoss B(string id, string name, double w, string model, double scale, bool mid) => new HgBoss
        {
            Id = id, Name = name, W = w,
            Mob = new MobDef { Id = "hg_" + id, Name = name, Look = new Look { Body = "human", Model = model, Scale = scale }, Hp = 1, Atk = 1, Spd = 3.8, Range = 1.3, AtkCd = 1.1, Xp = 0, Aggro = HoangKim.AGGRO, Elem = "vo", Boss = mid, Recover = 20 },
        };
        static HgBoss M(string id, string name, double w, string model, double scale) => B(id, name, w, model, scale, true);
        static HgBoss S(string id, string name, double w, string model, double scale) => B(id, name, w, model, scale, false);
        /// <summary>Mười hai Boss Trung (LSB_NPC_MID_BOSS, tổng 1000); tên theo server, sửa lỗi gõ Mao Đàu, TInh, úy [Đ]; model theo NpcResType như mẫu phó bản Lương Sơn</summary>
        public static readonly HgBoss[] MID =
        {
            M("lvfang", "Tiêu Ôn Hầu Lữ Phương", 83, "jx2:enemy_315_315_315_315:60", 1.8),
            M("kongming", "Mao Đầu Tinh Khổng Minh", 83, "jx2:enemy_031_031_031a:60", 1.2),
            M("maxuanzhan", "Xẩu Quân Mã Tuyên Tán", 83, "jx2:enemy_018_018_018b:60", 1.4),
            M("xueyong", "Bệnh Đại Trùng Bích Vĩnh", 83, "jx2:enemy_040_040_040c:60", 1.4),
            M("dantinggui", "Thánh Thủy Tướng Đan Đình Quế", 83, "jx2:enemy_315_315_315_315:60", 1.8),
            M("zhuwu", "Thần Cơ Quân Sư Chu Vũ", 83, "jx2:enemy_030_030_030b:60", 1.4),
            M("guoshen", "Hàn Nhân Quý Quách Thịnh", 83, "jx2:enemy_315_315_315_315:60", 1.8),
            M("kongliang", "Độc Hỏa Tinh Khổng Lượng", 83, "jx2:enemy_031_031_031a:60", 1.2),
            M("haosiwen", "Tĩnh Mộc Cang Xích Tư Văn", 84, "jx2:enemy_018_018_018b:60", 1.4),
            M("sien", "Kim Nhãn Bưu Thi Ân", 84, "jx2:enemy_040_040_040c:60", 1.4),
            M("weidingguo", "Thần Hỏa Tướng Ngụy Định Quốc", 84, "jx2:enemy_315_315_315_315:60", 1.8),
            M("chisunli", "Bệnh Úy Trì Tôn Lập", 84, "jx2:enemy_030_030_030b:60", 1.4),
        };
        /// <summary>Hai mươi hai Tiểu Boss (LSB_NPC_SMA_BOSS, tổng 10000); Cao thủ quan ngoại 关外高手 dùng model mẫu quái Long Môn trấn (Jx2Npcs jxm_1422)</summary>
        public static readonly HgBoss[] SMA =
        {
            S("oupeng", "Ma Vân Kim Sí Âu Bằng", 454, "jx2:enemy_040_040_040c:60", 1.08),
            S("xiezhen", "Lưỡng Đầu Xà Giải Trân", 454, "jx2:enemy_084_084_084b:60", 1.08),
            S("fanlve", "Loạn Thế Ma Vương Phiên Đoan", 454, "jx2:enemy_018_018_018c:60", 1.08),
            S("muchun", "Tiểu Già Lan Mục Xuân", 454, "jx2:enemy_042_042_042b:60", 1.11),
            S("zhourun", "Độc Giác Long Trâu Nhuận", 454, "jx2:enemy_031_031_031b:60", 0.92),
            S("wangyin", "Nụy Cước Hổ Vương Anh", 454, "jx2:enemy_302_302_302_302:60", 1),
            S("chenda", "Khiêu Giản Hổ Trần Đạt", 454, "jx2:enemy_024_024_024a:60", 0.77),
            S("xiangyun", "Bát Tí Na Tra Hạng Xung", 454, "jx2:enemy_024_024_024b:60", 0.77),
            S("yanglin", "Cẩm Báo Tử Dương Lâm", 454, "jx2:enemy_042_042_042c:60", 1.08),
            S("hantao", "Bách Thắng Tướng Hàn Thao", 454, "jx2:enemy_060_060_060a:60", 1.08),
            S("duqian", "Mạc Trứ Thiên Đỗ Thiên", 455, "jx2:enemy_019_019_019b:60", 1.08),
            S("dengfei", "Hỏa Nhãn Toan Nghê Trịnh Phi", 455, "jx2:enemy_040_040_040c:60", 1.08),
            S("xiebao", "Song Vĩ Khiết Giải Bảo", 455, "jx2:enemy_084_084_084b:60", 1.08),
            S("baoxu", "Tang Môn Thần Bao Húc", 455, "jx2:enemy_018_018_018c:60", 1.08),
            S("lizhong", "Đả Hổ Tướng Lý Trung", 455, "jx2:enemy_042_042_042b:60", 1.11),
            S("longwang", "Hoa Hạng Hổ Cung Vượng", 455, "jx2:enemy_031_031_031b:60", 0.92),
            S("andaoquan", "Thần Y An Đạo Toàn", 455, "jx2:enemy_302_302_302_302:60", 1),
            S("yangchun", "Bách Hoa Xà Dương Xuân", 455, "jx2:enemy_024_024_024a:60", 0.77),
            S("ligun", "Phi Thiên Đại Thánh Lý Cổn", 455, "jx2:enemy_024_024_024b:60", 0.77),
            S("zhoutong", "Tiểu Bá Vương Chu Thông", 455, "jx2:enemy_042_042_042c:60", 1.08),
            S("pengji", "Thiên Mục Tướng Bành Nhĩ", 455, "jx2:enemy_060_060_060a:60", 1.08),
            S("zhouyuan", "Xuất Lâm Long Trâu Uyên", 455, "jx2:enemy_019_019_019b:60", 1.08),
        };
        /// <summary>Hào kiệt của bảng t ứng số r trong [0, 1) (gf_GetRandItemByTable trên tổng trọng số)</summary>
        public static HgBoss Pick(HgBoss[] t, double r)
        {
            double sum = 0; foreach (var b in t) sum += b.W;
            double x = Math.Floor(r * sum) + 1, pos = 0;
            foreach (var b in t) { if (x > pos && x <= pos + b.W) return b; pos += b.W; }
            return t[t.Length - 1];
        }

        /// <summary>
        /// Rương của người gọi (quái làm vật, model bảo rương Tàng Kiếm như rương Boss Hoàng Kim [Đ]): Tiểu Boss gục ra "{tên} Bảo Rương" (box_c.lua,
        /// thưởng A), Boss Trung gục ra "Đại Bảo Rương của {tên}" (box_d.lua, thưởng B), gọi trúng Boss Đại Hoàng Kim thì có "Bảo Rương Hoàng Kim của
        /// {tên}" ngay chỗ gọi (box_e.lua: thưởng cố định C và một lượt bảng C)
        /// </summary>
        public static readonly MobDef BOX_C = new MobDef { Id = "hg_ruong_c", Name = "Bảo Rương", Look = new Look { Body = "beast", Model = Jx2Npcs.TK_RUONG, Scale = 0.6 }, Hp = 1, Atk = 0, Spd = 0, Range = 1, AtkCd = 99, Xp = 0, Aggro = 0, Elem = "vo" };
        public static readonly MobDef BOX_D = new MobDef { Id = "hg_ruong_d", Name = "Đại Bảo Rương", Look = new Look { Body = "beast", Model = Jx2Npcs.TK_RUONG, Scale = 0.8 }, Hp = 1, Atk = 0, Spd = 0, Range = 1, AtkCd = 99, Xp = 0, Aggro = 0, Elem = "vo" };
        public static readonly MobDef BOX_E = new MobDef { Id = "hg_ruong_e", Name = "Bảo Rương Hoàng Kim", Look = new Look { Body = "beast", Model = Jx2Npcs.TK_RUONG, Scale = 0.9 }, Hp = 1, Atk = 0, Spd = 0, Range = 1, AtkCd = 99, Xp = 0, Aggro = 0, Elem = "vo" };
        public static bool IsBoxDef(MobDef d) => d != null && (d == BOX_C || d == BOX_D || d == BOX_E);

        /* ---------- Câu của server ---------- */
        public static string SayMid(string name) => $"Các hạ rất may mắn triệu gọi thành công Boss Trung {name}.";
        public static string SaySma(string name) => $"Các hạ đã may mắn triệu gọi thành công Tiểu Boss {name}.";
        public static string SayGold(string who, string boss, string map) => $"{who} rất may mắn gọi được {boss} Boss Đại Hoàng Kim, bất cẩn để nó trốn thoát ra bản đồ {map}, các hạ hãy mau đi tìm để đánh bại nhận thưởng.";
        public const string WHY_BUSY = "Lương Sơn hào kiệt gọi ra trước khi chết hoặc sau khi nhặt Bảo Rương mới có thể sử dụng đạo cụ này.",
            WHY_MAP = "Bản đồ hiện tại không thể sử dụng vật phẩm này.";

        /* ---------- Thẻ món ---------- */
        /// <summary>Ô atlas jx2goods (gen_goods.py CKV_FIRST_CELL + 4..8: ô 589 tới 593); Xuyên Vân Tiễn dùng chung tranh holi_012 của Pháo hoa đưa tin (ô 544)</summary>
        public const int CELL = 589, XVT_CELL = 544;
        /// <summary>
        /// Tên, lời dẫn của other.txt dòng 1746 tới 1752. Hai túi chìa khóa giữ tên server dù tên "Đại Bao" là túi 10 chìa, "Tiểu Bao" là túi 50 chìa
        /// (lời dẫn và script nói rõ số chìa)
        /// </summary>
        public static readonly Dictionary<string, GoodsLook> LOOKS = new Dictionary<string, GoodsLook>
        {
            [TIN_VAT] = new GoodsLook { Name = "Lương Sơn tín vật", Kind = "Thần bí", Desc = "Dùng 9 Lương Sơn tín vật triệu gọi Lương Sơn hảo hán ở bản đồ xung quanh Phượng Tường, mỗi ngày 5 lần.", Art = "jx2goods:" + CELL, Quality = 2 },
            [XVT] = new GoodsLook { Name = "Xuyên Vân Tiễn", Kind = "Thần bí", Desc = "Có thể triệu gọi Lương Sơn hảo hán ở bản đồ xung quanh Phượng Tường.", Art = "jx2goods:" + XVT_CELL, Quality = 3 },
            [XVT_NHO] = new GoodsLook { Name = "Xuyên Vân Tiễn Nhỏ", Kind = "Thần bí", Desc = "Chứa đựng 1 Xuyên Vân Tiễn.", Art = "jx2goods:" + (CELL + 1), Quality = 2 },
            [XVT_LON] = new GoodsLook { Name = "Xuyên Vân Tiễn Lớn", Kind = "Thần bí", Desc = "Chứa đựng 10 Xuyên Vân Tiễn.", Art = "jx2goods:" + (CELL + 2), Quality = 3 },
            [KEY_BAO_10] = new GoodsLook { Name = "Chìa khóa vàng Lương Sơn Đại Bao", Kind = "Thần bí", Desc = "Chứa đựng 10 cái chìa khóa vàng Lương Sơn.", Art = "jx2goods:" + (CELL + 3), Quality = 3 },
            [KEY_BAO_50] = new GoodsLook { Name = "Chìa khóa vàng Lương Sơn Tiểu Bao", Kind = "Thần bí", Desc = "Chứa đựng 50 cái chìa khóa vàng Lương Sơn.", Art = "jx2goods:" + (CELL + 4), Quality = 3 },
        };
        public static bool IsGoods(string id) => id != null && LOOKS.ContainsKey(id);
        /// <summary>Dòng công dụng trên thẻ món (Shops.UseLine)</summary>
        public static string UseLine(string id)
        {
            const string WHERE = "ở Long Môn trấn, Bắc Phụng Tường hay Nam Phụng Tường";
            if (id == TIN_VAT) return $"Dùng {Js.Grp(TIN_NEED)} tín vật {WHERE} gọi một hào kiệt Lương Sơn, mỗi ngày {Js.Grp(TIN_MAX)} lần; cấp {Js.Grp(HoangKim.MIN_LVL)} đã vào phái. Rơi từ quái các map ấy.";
            if (id == XVT) return $"Dùng 1 mũi {WHERE} gọi một hào kiệt Lương Sơn, không giới hạn lần; cấp {Js.Grp(HoangKim.MIN_LVL)} đã vào phái.";
            var (o, n) = BagOf(id); if (o != null) return $"Dùng: mở ra {Js.Grp(n)} {ItemLooks.Goods(o)?.Name}.";
            return null;
        }
    }
}
