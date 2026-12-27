// Thái Hư Huyễn Cảnh (太虚幻境) và nâng trang sức Thái Hư theo server JX2 (docs/thiet-ke/thong-thien-thai-hu.md mục 2, 3). Nguồn: script/太虚幻境/
// (head.lua: vào cảnh, đợt quái, thưởng, lượt ngày; trigger.lua: nhịp 14 giây, hết đợt; award.lua: đổi Bát Quái bài; 空空和尚.lua: Thần Du Chân
// Nhân), vng/award/feature_award.lua (ThaiHu_ThuongVuotAi, RandThaiHuRing), settings/太虚幻境/monster.txt (ThaiHuGen.cs), 中原二区/襄阳/npc/莫三.lua
// và task/taixu_jwl_up/ (Mạc Tam, Thiết chùy, Thợ rèn Lưu), gmscript.lua (Thợ rèn Lưu hiện ở Linh Bảo Sơn). Vòng Thái Hư Bát Quái là món của
// hệ Bát Quái (Data/BatQuai.cs): dùng khóa BatQuai.VONG, không tạo khóa riêng.
using System;
using System.Collections.Generic;

namespace LacKiem.Data
{
    public static class ThaiHu
    {
        public const string ID = "thaihu", NAME = "Thái Hư Huyễn Cảnh";
        /// <summary>Thần Du Chân Nhân (vai của hệ Bát Quái, BatQuai.ROLE_TD); chỉ người ở Tuyền Châu mới được đưa vào (EnterTx: map 100)</summary>
        public const string ROLE_TD = BatQuai.ROLE_TD, NPC_IN = "jx100_tdcn", TOWN = "jx100";
        /// <summary>Bốn cảnh (tName); hết cảnh thì cả đội về chỗ cũ ở Tuyền Châu (tPos[3010])</summary>
        public static readonly string[] ZONE = { "Băng Thiên Tuyết Địa", "Giang Nam Xuân Sắc", "Dung Nham Địa Ngục", "Hạn Hải Hoàng Sa" };
        /// <summary>Ai trong đội cũng từ cấp 70 (Chk_Enter)</summary>
        public const double LVL = 70;
        /// <summary>
        /// Lượt ngày (CheckMaxJoinCount, bản VNG): tối đa 6 lượt; lượt đầu mỗi người 29 vàng, lượt 2 tới 6 mỗi người 20 Vật phẩm Xu (2/1/30230). Game
        /// không có Vật phẩm Xu nên quy 20 xu ra 40 linh thạch như Ngự Các (1 xu = 2 linh thạch) [Đ]. Bản offline bỏ lượt và phí; game theo bản VNG
        /// </summary>
        public const int DAY_MAX = 6; public const double FIRST_VANG = 29, NEXT_LST = 40;
        public const string K_DAY = "thu_ngay", K_N = "thu_n", K_MAX = "thu_max";
        /// <summary>Nhịp (TRIGGER_TIMER): mỗi bước 14 giây; đợt đầu ở bước 2; hết đợt thì đợt sau sau 2 bước; bước 129 (khoảng 30 phút) hết cảnh</summary>
        public const double STEP = 14, GAP_STEPS = 2, MAX_STEPS = 129;
        /// <summary>Số đợt bằng số lưu phái trong đội lúc vào, tối đa 8 (InitPlayerStatus)</summary>
        public const int RINGS_MAX = 8;
        /// <summary>Mỗi đợt 80 quái một mẫu (monster.txt), loại thưởng theo đợt: 4 đợt đầu 75% kinh nghiệm, 25% tu vi; từ đợt 5 thêm 25% loại 4 (CreateMonster)</summary>
        public const int PER_RING = 80;
        /// <summary>Chín mẫu quái (tMonsterType, bản VNG cả bốn loại dùng chung danh sách này)</summary>
        public static readonly string[] MOBS = { "Kinh nghiệm Thỏ", "Kinh nghiệm Phụng hoàng", "Kinh nghiệm Hỏa Kỳ Lân", "Kinh nghiệm Thực nhân thảo", "Kinh nghiệm Bò Tây Tạng", "Kinh nghiệm Cầm Tiên Tử", "Phi Thiên3", "Đà La Ni Tăng", "Đọat Bảo Nhân" };
        /// <summary>Tu vi của đợt loại 2 (GiveAward nType 2): 80 quái × 10 × số lưu phái ÷ số người, trần 800. Server tính mà không cộng, game cộng vào tu vi mật tịch [Đ]</summary>
        public const double POPUR = 10, POPUR_MAX = 800;
        /// <summary>Thưởng từng đợt (ThaiHu_ThuongVuotAi): bảng 1 cho lượt đầu ngày, bảng 2 cho lượt sau; (kinh nghiệm JX2, chân khí, danh vọng, sư môn, số Vòng Thái Hư)</summary>
        public static readonly (double Xp, double Qi, double Fame, double Sumon, int Vong)[] RING1 =
        {
            (0, 0, 0, 0, 0), (2000000, 10, 0, 0, 0), (3000000, 20, 0, 0, 0), (3500000, 20, 0, 0, 0), (4000000, 20, 0, 0, 0), (4500000, 20, 0, 0, 0),
            (5000000, 30, 0, 0, 0), (0, 40, 60, 60, 0), (7000000, 40, 0, 0, 8),
        };
        public static readonly (double Xp, double Qi, double Fame, double Sumon, int Vong)[] RING2 =
        {
            (0, 0, 0, 0, 0), (3000000, 15, 0, 0, 0), (4500000, 15, 0, 0, 0), (5250000, 25, 0, 0, 0), (6000000, 30, 0, 0, 0), (6750000, 30, 0, 0, 0),
            (7500000, 40, 0, 0, 0), (0, 45, 90, 90, 0), (10500000, 50, 0, 0, 8),
        };
        /// <summary>Vòng Thái Hư ngẫu nhiên (RandThaiHuRing): mã server 469 tới 476 (Càn, Khôn, Khảm, Đoài, Ly, Chấn, Cấn, Tốn), tỉ lệ 35, 10, 10, 10, 20, 8, 6, 1</summary>
        public static readonly int[] VONG_RATE_P = { 469, 470, 471, 472, 473, 474, 475, 476 };
        public static readonly double[] VONG_RATE = { 35, 10, 10, 10, 20, 8, 6, 1 };
        /// <summary>Khóa món Vòng Thái Hư Bát Quái của mã server 2/1/p (469 tới 476), món của hệ Bát Quái (BatQuai.VONG, BatQuai.VONG_P)</summary>
        public static string VongOfP(int p) { int i = Array.IndexOf(BatQuai.VONG_P, p); return i < 0 ? null : BatQuai.VONG[i]; }
        public static string GuaName(int p) => p == 469 ? "Càn" : p == 470 ? "Khôn" : p == 471 ? "Khảm" : p == 472 ? "Đoài" : p == 473 ? "Ly" : p == 474 ? "Chấn" : p == 475 ? "Cấn" : "Tốn";

        /// <summary>Thưởng hoàn thành 6 lượt trong ngày (Award_Max), mỗi ngày một lần: 24 triệu kinh nghiệm JX2, 60 danh vọng, 60 sư môn, một món ăn ngẫu nhiên</summary>
        public const double MAX_XP = 24000000, MAX_FAME = 60, MAX_SUMON = 60;
        public static readonly (string Name, double W)[] MAX_FOOD = { ("Lạc Mai ×5", 2500), ("Mộc Lan Xuân ×5", 2500), ("Bánh Bột Vàng ×5", 2000), ("Tây Bắc Vọng ×5", 2000), ("Minh Dạ Nguyệt ×5", 999), ("Tàng Rương ×2", 1) };

        /* ---------- Đổi Bát Quái bài ở Thần Du Chân Nhân (award.lua tPai) ---------- */
        /// <summary>Đổi một bài theo mã: (mã server, việc, số lần mỗi ngày). Càn 30 vạn kinh nghiệm, Khôn 5 danh vọng, Khảm 3 Thiên thạch, Đoài nguyên liệu cấp 76, Ly 50 vạn, Chấn ngựa cấp 70, Cấn một bài khác, Tốn 500 vạn</summary>
        public static readonly (int P, string Say, int Max)[] PAI =
        {
            (469, "đổi 30 vạn kinh nghiệm", 20), (470, "đổi 5 điểm danh vọng", 20), (471, "đổi 3 Thiên thạch", 20), (472, "đổi nguyên liệu cấp 76", 30),
            (473, "đổi 50 vạn kinh nghiệm", 10), (474, "đổi ngựa cấp 70", 5), (475, "đổi một Thái Hư Bát Quái bài khác", 10), (476, "đổi 500 vạn kinh nghiệm", 5),
        };
        public const double PAI_XP_CAN = 300000, PAI_XP_LY = 500000, PAI_XP_TON = 5000000, PAI_FAME = 5, PAI_THIEN_THACH = 3;
        /// <summary>Bài Đoài: mỗi món 2/2/66 tới 69 (Hắc Ô tinh thạch, Thiết Tuyến tinh mộc, Da Sư tinh, Xích Ô linh phù) 1 tới 4 cái; game chưa có các món này</summary>
        public static readonly string[] PAI_DOAI = { "Hắc Ô tinh thạch", "Thiết Tuyến tinh mộc", "Da Sư tinh", "Xích Ô linh phù" };
        /// <summary>Bài Chấn: 40% Xích Thố, 40% Trảo Hoàng Phi Điện, 20% Hốt Lôi Bác (0/105/9, 11, 12), không hạn</summary>
        public static readonly (string Mount, double P)[] PAI_HORSE = { ("ma9", 0.4), ("ma11", 0.4), ("ma12", 0.2) };
        /// <summary>Bài Cấn: một bài khác theo phần trăm (469 tới 476): 20, 20, 15, 15, 15, 5, 5, 5</summary>
        public static readonly double[] PAI_CAN = { 20, 20, 15, 15, 15, 5, 5, 5 };
        /// <summary>Đủ một bộ tám bài: đổi một món trang sức Thái Hư (mỗi ngày một lần), hay đổi thưởng (mỗi ngày một lần): 10 triệu kinh nghiệm, 200 chân khí, 20 sư môn, 20 danh vọng, 200 quân công, 2 Tàng Rương (HoangKim.TANG)</summary>
        public const double SET_XP = 10000000, SET_QI = 200, SET_SUMON = 20, SET_FAME = 20, SET_MERIT = 200;
        public const string K_PAI = "thu_pai_", K_PAI_DAY = "thu_pai_ngay", K_SET_TS = "thu_bo_ts", K_SET_TH = "thu_bo_th";

        /* ---------- Trang sức Thái Hư và nâng cấp ở Mạc Tam (莫三.lua, taixu_jwl_up) ---------- */
        /// <summary>Bảy trang sức Thái Hư (0/102/29 tới 35) và bản nâng Cửu Thiên Huyền (0/102/129 tới 135), mẫu items.tsv</summary>
        public static readonly string[] JWL = { "102_29", "102_30", "102_31", "102_32", "102_33", "102_34", "102_35" };
        public static readonly string[] JWL_UP = { "102_129", "102_130", "102_131", "102_132", "102_133", "102_134", "102_135" };
        public static readonly string[] JWL_NOTE = { "sức mạnh", "thân pháp", "gân cốt", "nội công", "linh hoạt", "độc", "sát thương" };
        /// <summary>Nguyên liệu: Tinh luyện Băng Thạch 2/1/533 (40 Cổ Linh Thạch ở Tụ Bảo Thương Nhân, khóa), Cường hóa tinh kim sơ cấp, trung cấp, Cường hóa tinh kim, Kỳ kim của Thợ rèn Lưu, Thiết chùy của Mạc Tam (2/1/560 tới 564)</summary>
        public const string BANG = "tinh_luyen_bang_thach", TK1 = "cuong_hoa_tinh_kim_so", TK2 = "cuong_hoa_tinh_kim_trung", TK3 = "cuong_hoa_tinh_kim", KY_KIM = "ky_kim_tho_ren_luu", CHUY = "thiet_chuy_mac_tam";
        public const double BANG_CL = 40;
        /// <summary>
        /// Luyện tinh kim (taixu_jwl_up_met_table): một lần 100% tốn Băng Thạch, 2.500 vàng và 1.000 Thiên thạch (Thiên thạch nộp dần được); hay ba
        /// bước, mỗi bước 50 vàng, 20 Thiên thạch, tỉ lệ 50%, 30%, 20%: Băng Thạch thành sơ cấp, sơ cấp thành trung cấp, trung cấp thành Cường hóa tinh kim
        /// </summary>
        public const double ONE_VANG = 2500, ONE_TT = 1000, STEP_VANG = 50, STEP_TT = 20;
        public static readonly double[] STEP_P = { 0.5, 0.3, 0.2 };
        public const string K_TSK = "thu_tsk", K_TT_NOP = "thu_tt_nop", K_CHUY_NGAY = "thu_chuy_ngay", K_LUU_CHET = "thu_luu_chet", K_LUU_X = "thu_luu_x", K_LUU_Y = "thu_luu_y";
        /// <summary>Thiết chùy chỉ dùng ở Linh Bảo Sơn (map 218), mỗi ngày một lần, trước 21 giờ; Thợ rèn Lưu tới chỗ dùng chùy lúc 21 giờ và sống 7.200 giây [đơn vị giây: suy luận]; hôm trước bị giết thì hôm nay không tới</summary>
        public const string LUU_MAP = "jx218"; public const int LUU_HOUR = 21; public const double LUU_LIFE = 7200;
        /// <summary>Mạc Tam ở Tương Dương (NPC thành, vai thợ rèn): nhận theo tên trong thành đang đứng</summary>
        public const string MO_TAM_NAME = "Mạc Tam", MO_TAM_TOWN = "jx350";

        /// <summary>Ô atlas jx2goods của các món mới (gen_goods.py TTH_FIRST_CELL, dải 500 tới 519): Thông Thiên Lệnh, Tinh luyện Băng Thạch, ba tinh kim, Kỳ kim, Thiết chùy</summary>
        public const int CELL = 500;
        /// <summary>Món hàng của tệp này (thẻ ở LOOKS); tên, lời dẫn theo server</summary>
        public static bool IsGoods(string id) => id != null && LOOKS.ContainsKey(id);
        /// <summary>Dòng công dụng ở thẻ món, cửa hàng; null là món khác</summary>
        public static string UseLine(string id) =>
            id == ThongThien.TTL ? "Ở Hồn Đoạn Thông Thiên Đỉnh: mở ải bằng hình thức gian lận " + LacKiem.Core.Js.Grp(ThongThien.GOD_TTL) + " lệnh, lật lá trả phí " + LacKiem.Core.Js.Grp(ThongThien.PAID_TTL) + " lệnh, quay về chiến trường " + LacKiem.Core.Js.Grp(ThongThien.BACK_TTL) + " lệnh."
            : id == BANG || id == TK1 || id == TK2 ? "Mang tới Mạc Tam ở Tương Dương luyện Cường hóa tinh kim."
            : id == TK3 || id == KY_KIM ? "Mang tới Mạc Tam ở Tương Dương cùng trang sức Thái Hư để tăng cấp."
            : id == CHUY ? "Dùng ở Linh Bảo Sơn trước 21 giờ, mỗi ngày một lần, Thợ rèn Lưu sẽ tới lúc 21 giờ." : null;
        public static readonly Dictionary<string, GoodsLook> LOOKS = new Dictionary<string, GoodsLook>
        {
            [ThongThien.TTL] = new GoodsLook { Name = "Thông Thiên Lệnh", Kind = "Thần bí", Desc = "Dùng ở Hồn Đoạn Thông Thiên Đỉnh: mở ải bằng hình thức gian lận, lật bài thu phí, quay lại chiến trường.", Art = "jx2goods:" + CELL, Quality = 3 },
            [BANG] = new GoodsLook { Name = "Tinh luyện Băng Thạch", Kind = "Nguyên liệu", Desc = "Mạc Tam dùng để luyện Cường hóa tinh kim, tăng cấp trang sức Thái Hư.", Art = "jx2goods:" + (CELL + 1), Quality = 2 },
            [TK1] = new GoodsLook { Name = "Cường hóa tinh kim sơ cấp", Kind = "Nguyên liệu", Desc = "Luyện tiếp ở Mạc Tam thành Cường hóa tinh kim trung cấp.", Art = "jx2goods:" + (CELL + 2), Quality = 2 },
            [TK2] = new GoodsLook { Name = "Cường hóa tinh kim trung cấp", Kind = "Nguyên liệu", Desc = "Luyện tiếp ở Mạc Tam thành Cường hóa tinh kim.", Art = "jx2goods:" + (CELL + 3), Quality = 2 },
            [TK3] = new GoodsLook { Name = "Cường hóa tinh kim", Kind = "Nguyên liệu", Desc = "Cùng Kỳ kim của Thợ rèn Lưu giúp Mạc Tam tăng cấp trang sức Thái Hư.", Art = "jx2goods:" + (CELL + 4), Quality = 3 },
            [KY_KIM] = new GoodsLook { Name = "Kỳ kim của Thợ rèn Lưu", Kind = "Nguyên liệu", Desc = "Khi luyện trang sức có Kỳ Kim sẽ nhanh chóng tích tụ huyền khí.", Art = "jx2goods:" + (CELL + 5), Quality = 3 },
            [CHUY] = new GoodsLook { Name = "Thiết chùy của Mạc Tam", Kind = "Nhiệm vụ", Desc = "Dùng ở Linh Bảo Sơn trước 21 giờ để dụ Thợ rèn Lưu, mỗi ngày một lần.", Art = "jx2goods:" + (CELL + 6), Quality = 2 },
        };
    }
}
