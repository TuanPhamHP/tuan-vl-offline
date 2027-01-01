// Sự kiện tháng theo hệ script/ksgvn/event/monthly của server JX2 (docs/thiet-ke/su-kien-thang.md; tra cứu ở research/su-kien-thang của
// jx2-combat-formula). Chủ dự án chốt 26/12/2026: đủ 12 tháng theo tháng dương lịch GMT+7; Tiêu Dao Ngọc bán ở Ngự Các 2 linh thạch, không bán
// bằng linh thạch khóa; ngưỡng, mốc giữ số server và số Hộp Quà Sự Kiện phát ra nhân BOX_MUL; thưởng game chưa có thì bỏ rồi chia lại trọng số.
// Bộ áo 12 tháng ở SuKienThangData.cs (sinh bởi Tools/Jx2Gen/gen_sukien.py); luật chạy ở Sim/Game.SuKienThang.cs.
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    /// <summary>Một món của bộ áo tháng: khóa món hàng (skt_ + mã 2/200/x), tên, lời dẫn của server, ô atlas jx2goods</summary>
    public sealed class SktItem
    {
        public readonly string Id, Name, Desc; public readonly int Cell;
        public SktItem(string id, string name, string desc, int cell) { Id = id; Name = name; Desc = desc; Cell = cell; }
    }

    /// <summary>Bộ áo của một tháng: tháng, tên sự kiện, sáu món (nguyên liệu 1, 2, 3, bánh A, B, C)</summary>
    public sealed class SktMonth
    {
        public readonly int Month; public readonly string Name; public readonly SktItem[] Items;
        public SktMonth(int month, string name, SktItem[] items) { Month = month; Name = name; Items = items; }
        public string Mat(int i) => Items[i - 1].Id;
        public string Cake(int i) => Items[2 + i].Id;
    }

    /// <summary>
    /// Một dòng thưởng: trọng số server (W, %), món hàng Id × N, kinh nghiệm JX2 Xp (quy đổi theo SuKienThang.Xp), danh vọng, điểm sư môn, điểm
    /// Phong Hoa, công trạng, bình thuốc Pot ("hp:4": dòng, cấp − 1 của Economy.POTS), báo toàn server News; Jx2 là mã server để đối chiếu
    /// </summary>
    public sealed class SktAward
    {
        public double W, N = 1, Xp, Fame, Sumon, Ph, Merit; public string Id, Pot, Jx2; public bool News;
        /// <summary>Chân khí (nChanKhi, Game.KmGainQi), lịch luyện Chân Võ (nPopur2), một cuốn mật tịch siêu cấp của lưu phái (KsgAward:SuperFactionBook)</summary>
        public double Qi, Ll; public bool Book;
        /// <summary>Kinh nghiệm của game cộng thẳng, không quy đổi theo cấp như Xp; tiền tính bằng Đồng (quà tháng, chủ dự án 28/12/2026)</summary>
        public double Exp, Money;
        /// <summary>Kinh nghiệm của game theo cấp: XpLv × cấp, cấp tối đa thì 0 như Xp (bảng 1, chủ dự án 31/12/2026)</summary>
        public double XpLv;
    }

    public static partial class SuKienThang
    {
        /// <summary>Hộp Quà Sự Kiện 2/1/50263, Tiêu Dao Ngọc 2/1/30603</summary>
        public const string HOP = "hop_qua_su_kien", TDN = "tieu_dao_ngoc";
        /// <summary>
        /// Túi Ngọc Lười (Bao Tiêu Dao Ngọc 2/1/30605 của JX2, ib.txt dòng 3: 1.000 viên giá 1.000 xu): bán ở Ngự Các thường 2.000 linh thạch, dùng nhận
        /// TUI_TDN_N Ngọc Lười (chủ dự án chốt 01/01/2027). Không thu hồi khi sang tháng như Ngọc Lười; tranh ô TUI_TDN_CELL của atlas icon JX2
        /// </summary>
        public const string TUI_TDN = "tui_ngoc_luoi";
        public const double TUI_TDN_N = 1000;
        public const int TUI_TDN_CELL = 772;
        /// <summary>Vai NPC Liên Chi ở Biện Kinh (autoload_npc.lua: map 200 (1332, 2794), mẫu Chủ quản Hỏa Khí phòng)</summary>
        public const string ROLE = "lienchi";
        /// <summary>
        /// Cấp tham gia (GetBigLevel = trùng sinh × 100 + cấp). Server MONTHLY_EVENT_REQUIRE_LEVEL là 80; chủ dự án 26/12/2026 hạ xuống 50 [Đ]
        /// </summary>
        public const double LVL = 50;
        /// <summary>
        /// Trần dùng mỗi tháng: bánh A, B mỗi loại MAX_AB, bánh C MAX_C (MONTHLY_EVENT_MAX_USE của server là 5.000 mỗi loại; chủ dự án 01/01/2027
        /// nâng bánh A, B lên 8.000); bánh C mở khi đã dùng REQ_USE bánh A và REQ_USE bánh B; quà khi đủ GIFT_REQ
        /// </summary>
        public const double MAX_AB = 8000, MAX_C = 5000, REQ_USE = 2000, GIFT_REQ = 2000;
        /// <summary>Trần dùng trong tháng của bánh loại kind (0 A, 1 B, 2 C)</summary>
        public static double MaxUse(int kind) => kind == 2 ? MAX_C : MAX_AB;
        /// <summary>
        /// Đổi bánh thường: 3 nguyên liệu 1, 3 nguyên liệu 2, 1 Tiêu Dao Ngọc ra một bánh A hay B (50%); bánh C: 1 A, 1 B, 6 nguyên liệu 3. Server
        /// cần 10, 10 nguyên liệu và 20 Tiêu Dao Ngọc, bánh C 20 nguyên liệu 3; chủ dự án 28/12/2026 hạ món mua bằng linh thạch xuống 1 mỗi bánh,
        /// 01/01/2027 hạ nguyên liệu mở từ Hộp Hên Xui xuống 1/3 làm tròn xuống (10 thành 3, 20 thành 6), Ngọc Lười giữ 1
        /// </summary>
        public const double EX_M1 = 3, EX_M2 = 3, EX_TDN = 1, EX_M3 = 6, EX_AB_P = 0.5;
        /// <summary>Ba nút đổi của NPC (×1, ×10, ×100)</summary>
        public static readonly double[] EX_TIMES = { 1, 10, 100 };
        /// <summary>
        /// Mở hộp: rút một lần nguyên liệu 1, 2, 3 hay Ngọc Lười (monthlyEvent_DropMaterial). Server là nguyên liệu 1 (40%), 2 (40%), 3 (20%), mỗi
        /// lần random(5, 20) cái; chủ dự án 31/12/2026 đổi thành 39, 39, 19% và 3% ra BOX_TDN_LO tới BOX_TDN_HI Ngọc Lười
        /// </summary>
        public static readonly double[] BOX_P = { 0.39, 0.39, 0.19, 0.03 };
        public const int BOX_LO = 5, BOX_HI = 20, BOX_TDN_LO = 2, BOX_TDN_HI = 6;
        /// <summary>Chủ dự án 26/12/2026: giữ ngưỡng server, bù bằng số hộp mỗi nguồn nhân BOX_MUL</summary>
        public const double BOX_MUL = 3;
        /// <summary>Số hộp mỗi nguồn theo ksg_system_listener.lua (trước khi nhân BOX_MUL)</summary>
        public const double SRC_ONLINE = 5, SRC_DUN = 5, SRC_TNT = 2, SRC_SECT = 5, SRC_WB_KILL = 50, SRC_WB_SMALL = 10, SRC_WB_BIG = 20;
        /// <summary>
        /// Chiến trường: Thôn trang 10, Thảo cốc 10, Thành trì 15, Nhạn Môn Quan 20, nhân hệ số Quân Công (LatVat.KsgRate: 1, 2, 5, 10, 14 theo loại,
        /// cộng 1 khi thắng); game chỉ có trận chính Nhạn Môn Quan
        /// </summary>
        public const double SRC_CT = 20;
        /// <summary>
        /// Trồng cây: thu hoạch cây lớn (Bồ Đề Rụng Vàng) SRC_PLANT_BIG, cây nhỏ SRC_PLANT_SMALL, trước khi nhân BOX_MUL. Server là 5 và 2 (Bát Nhã
        /// lớn, nhỏ); chủ dự án 01/01/2027 tăng gấp đôi thành 10 và 4, tức 30 và 12 hộp mỗi cây
        /// </summary>
        public const double SRC_PLANT_BIG = 10, SRC_PLANT_SMALL = 4;
        /// <summary>
        /// Kinh nghiệm cố định mỗi bánh (chủ dự án chốt 31/12/2026, thay 10 triệu, 20 triệu kinh nghiệm JX2 của MONTHLY_EVENT_AWARD_EXP1, 2 quy đổi
        /// theo Túi Quà): trước cấp CAKE_LV bánh A, B cho CAKE_AB_LO × cấp, bánh C CAKE_C_LO × cấp; từ cấp CAKE_LV bánh A, B cho CAKE_AB_HI × cấp,
        /// bánh C CAKE_C_HI × cấp, nhân thêm (1 + số lần trùng sinh / 100)
        /// </summary>
        public const double CAKE_LV = 100, CAKE_AB_LO = 6000, CAKE_AB_HI = 10000, CAKE_C_LO = 12000, CAKE_C_HI = 20000;
        /// <summary>Kinh nghiệm cố định của một bánh (c: bánh C) ở cấp lvl sau rebirth lần trùng sinh; cấp tối đa thì 0 như Xp</summary>
        public static double CakeXp(bool c, double lvl, double rebirth) => lvl >= World.LEVEL_MAX ? 0
            : lvl < CAKE_LV ? (c ? CAKE_C_LO : CAKE_AB_LO) * lvl : (c ? CAKE_C_HI : CAKE_AB_HI) * lvl * (1 + System.Math.Max(0, rebirth) / 100);
        /// <summary>
        /// Kinh nghiệm JX2 quy về game theo tỉ lệ Túi Quà đã chốt [Đ]: 5.000.000 kinh nghiệm JX2 bằng TuiQua.XP_PER_LVL × cấp; cấp tối đa thì 0 như
        /// Túi Quà
        /// </summary>
        public static double Xp(double jx2, double lvl) => lvl >= World.LEVEL_MAX ? 0 : jx2 / 5e6 * TuiQua.XP_PER_LVL * lvl;

        /// <summary>Bộ áo của tháng m (1..12)</summary>
        public static SktMonth Month(int m) => MONTHS[(m - 1 + 1200) % 12];

        /// <summary>Hệ số đổi phần trăm chủ dự án cho (tổng 36,4%) ra trọng số của bảng 1, giữ đúng phần trọng số 36 của sáu dòng kinh nghiệm cũ</summary>
        const double XP_SWAP = 36 / 36.4;

        /// <summary>
        /// Bảng 1 (bánh A, B; _g_monthlyEvent_AwardType1, tổng 100): chỉ giữ dòng game đã có, rút theo trọng số còn lại (chia lại, như Túi Quà).
        /// Ba thuốc 1/0/6, 11, 16 là bình bậc 4 như MonPhoBan.POTS; Cây Bát Nhã nhỏ, Cây Bát Nhã là hạt cây Bồ Đề (MonPhoBan.SEED_OF). Hạn 7
        /// ngày của server bỏ, như Túi Quà
        /// </summary>
        public static readonly SktAward[] AWARD1 =
        {
            // Chủ dự án 31/12/2026: sáu dòng kinh nghiệm JX2 (5,9 tới 12 triệu, tổng trọng số 36, tức 36,4% bảng) thay bằng 16 dòng dưới, ghi theo
            // phần trăm của cả bảng (tổng 36,4%) nhân XP_SWAP để giữ đúng phần trọng số 36, các dòng khác không đổi tỉ lệ
            new SktAward { W = 3.1 * XP_SWAP, Pot = "mp:4", Jx2 = "1/0/11" }, new SktAward { W = 3.1 * XP_SWAP, Pot = "hp:4", Jx2 = "1/0/6" },
            new SktAward { W = 3.1 * XP_SWAP, Pot = "hm:4", Jx2 = "1/0/16" }, new SktAward { W = 1.1 * XP_SWAP, Id = PotBags.CUU_CHUYEN, Jx2 = "2/1/50255" },
            new SktAward { W = 6 * XP_SWAP, Id = Jx2Books.K_TU_CHAN, Jx2 = "2/0/554" }, new SktAward { W = 3 * XP_SWAP, Id = WeaponKf.BAN_LONG, Jx2 = "2/1/1000" },
            new SktAward { W = 2 * XP_SWAP, Id = TinhLuc.TIEU_HOAN }, new SktAward { W = 0.5 * XP_SWAP, Id = BatQuai.TC_BAG[6] },
            new SktAward { W = 1 * XP_SWAP, Id = ThongThien.TTL }, new SktAward { W = 1 * XP_SWAP, Id = ThuongHai.TKL },
            new SktAward { W = 6 * XP_SWAP, XpLv = 5000 }, new SktAward { W = 3 * XP_SWAP, XpLv = 7000 },
            new SktAward { W = 1.5 * XP_SWAP, XpLv = 10000 }, new SktAward { W = 0.5 * XP_SWAP, XpLv = 20000 },
            new SktAward { W = 0.5 * XP_SWAP, Id = LatVat.QC_VD }, new SktAward { W = 1 * XP_SWAP, Id = LatVat.QC_HH },
            // Chủ dự án 28/12/2026: danh vọng, điểm sư môn mỗi lần 6 (server 50); bỏ ba dòng bình bậc 4 (1/0/6, 11, 16; tổng trọng số 15), phần trọng
            // số đó chia cho Quân Công (+4,5) và nhóm vật phẩm Bạch Câu Hoàn, Tiểu Nhân Sâm, Thần Nông Đơn, Tiêu Kiếp Tán, Đấu hồn, Tàng Rương (+10,5)
            new SktAward { W = 2, Fame = 6 }, new SktAward { W = 2.5, Sumon = 6 },
            new SktAward { W = 7, Id = Economy.PILL, Jx2 = "2/1/270" }, new SktAward { W = 0.5, Id = MonPhoBan.TAY_TUY_LINH, Jx2 = "2/0/137" },
            new SktAward { W = 3.5, Id = GiangHo.PK_PILL, Jx2 = "2/0/141" }, new SktAward { W = 5.5, Id = Jx2Books.K_SAM_TIEU, Jx2 = "2/0/552" },
            new SktAward { W = 6, Id = "hat_bo_de_binh_dan", Jx2 = "2/0/504" }, new SktAward { W = 3, Id = "hat_bo_de_vang", Jx2 = "2/0/398" },
            new SktAward { W = 0.5, Id = MonPhoBan.TT_LINH_THACH, News = true, Jx2 = "2/1/1068" }, new SktAward { W = 0.5, Id = TrangBiBoCt.DINH_HON, News = true, Jx2 = "2/1/1067" },
            // Đấu hồn (Data/SatKhi.cs, monthly_head.lua:280; hạn 7 ngày bỏ như các món khác)
            new SktAward { W = 2, Id = SatKhi.DAU_HON, Jx2 = "2/1/1157" },
            // Quân Công Chương, Đại, Huy Hoàng (Data/LatVat.cs), hạn 7 ngày của server bỏ; trọng số server 3, 2, 1 tăng lên 5, 3,5, 2 (28/12/2026)
            new SktAward { W = 5, Id = LatVat.QC_CHUONG, Jx2 = "2/1/9999" }, new SktAward { W = 3.5, Id = LatVat.QC_DAI, Jx2 = "2/1/9998" }, new SktAward { W = 2, Id = LatVat.QC_HH, Jx2 = "2/1/9977" },
            // Mở lại ngày 27/12/2026 (docs/thiet-ke/mon-chua-co.md mục 3): mật tịch siêu cấp lưu phái (monthly_head.lua:251), 100 chân khí (:260), 50
            // lịch luyện (:277), Tàng Rương (:281, Data/HoangKim.cs)
            new SktAward { W = 0.1, Book = true }, new SktAward { W = 1, Qi = 100 }, new SktAward { W = 2, Ll = 50 },
            new SktAward { W = 1.3, Id = HoangKim.TANG, Jx2 = "2/1/30341" },
            // Tam Thanh Hoàn, Lục Thần Hoàn (Data/UyThac.cs; monthly_head.lua:266, 267; hạn 7 ngày bỏ)
            new SktAward { W = 4, Id = UyThac.TT, Jx2 = "2/1/1097" }, new SktAward { W = 4, Id = UyThac.LT, Jx2 = "2/1/1064" },
            // Thần Nông Đơn (monthly_head.lua:271, khóa, hạn 7 ngày bỏ): món của Võ Lâm Sứ Giả, chưa có công dụng nên chỉ cất và bán (mon-chua-co.md mục 15)
            new SktAward { W = 5, Id = SuGia.THAN_NONG, Jx2 = "2/1/343" },
            // Thái Dịch Hỗn Nguyên Công Đồ (monthly_head.lua:261 "mảnh thái dịch", trọng số 2): mở lại ngày 29/12/2026 cùng Tiên Thiên Thái Dịch Hỗn
            // Nguyên Công (Data/ThaiDich.cs), 1.000 tấm đổi 1 Thái Dịch Hỗn Nguyên Phổ
            new SktAward { W = 2, Id = ThaiDich.DO, Jx2 = "2/0/1082" },
        };
        /// <summary>Dòng của bảng 1 game chưa có, bị bỏ (tên, trọng số server); cộng AWARD1 ra 100</summary>
        public static readonly (string Name, double W)[] DROP1 =
        {
            ("Tinh Hồn", 0.7), ("Nguyệt Phách", 0.3), ("Túi Sách Kỹ Năng Thú Nuôi Cấp 6", 0.1),
        };
        /// <summary>
        /// Bảng 2 (bánh C; _g_monthlyEvent_AwardType2, tổng server 101 nên 1% cuối không bao giờ ra): chỉ giữ dòng game đã có rồi chia lại trọng số,
        /// nên Thiên Cang Lệnh ra đúng trọng số danh nghĩa [Đ]; Túi Hỏa Phụng mở ra 1 Hỏa Phụng Linh nên trao thẳng Hỏa Phụng Linh; công trạng
        /// cộng vào công trạng chiến trường
        /// </summary>
        public static readonly SktAward[] AWARD2 =
        {
            new SktAward { W = 9, Xp = 6e6 }, new SktAward { W = 5, Xp = 12e6 }, new SktAward { W = 4, Xp = 18e6 },
            new SktAward { W = 4, Xp = 24e6 }, new SktAward { W = 3, Xp = 28e6 }, new SktAward { W = 3, Xp = 34e6 },
            new SktAward { W = 3, Merit = 1000 }, new SktAward { W = 1, Ph = 20 },
            new SktAward { W = 1, Id = VanSuc.HIEP_NGHIA, N = 50, Jx2 = "2/1/30912" }, new SktAward { W = 2, Id = MonPhoBan.BACH_CAU_TIEN, Jx2 = "2/1/1008" },
            new SktAward { W = 1, Id = TrangBiBoCt.TTTT, Jx2 = "2/1/1009" }, new SktAward { W = 3, Id = Jx2Books.K_SAM_DAI, Jx2 = "2/0/553" },
            new SktAward { W = 0.5, Id = MonPhoBan.TT_LINH_THACH, News = true, Jx2 = "2/1/1068" }, new SktAward { W = 0.5, Id = TrangBiBoCt.DINH_HON, News = true, Jx2 = "2/1/1067" },
            new SktAward { W = 4.5, Id = Jx2Books.K_TU_CHAN, Jx2 = "2/0/554" }, new SktAward { W = 0.5, Id = Jx2Books.K_NU_OA, Jx2 = "2/1/504" },
            new SktAward { W = 0.1, Id = TrangBiBo.HPL, News = true, Jx2 = "2/1/50020" }, new SktAward { W = 0.5, Id = TrangBiBo.KIM, News = true, Jx2 = "2/1/30370" },
            new SktAward { W = 0.5, Id = TrangBiBo.CANG, News = true, Jx2 = "2/95/204" },
            new SktAward { W = 1, Id = MonPhoBan.BAT_BAO_TAY_TUY, Jx2 = "2/0/138" },
            // Đấu hồn (Data/SatKhi.cs, monthly_head.lua:296)
            new SktAward { W = 1, Id = SatKhi.DAU_HON, Jx2 = "2/1/1157" },
            // Lặt vặt nhóm B (Data/LatVat.cs): Thất Hoa Tụ Nguyên Tán 266, 270, 273, 275 (chú thích server ghi nhầm "thất hoa tụ linh tán"), Quân Công
            // Đại, Huy Hoàng (hạn 7 ngày bỏ), Bánh ít Ngãi hương 2/1/1123 (chú thích server ghi nhầm "Bánh ít bát bảo"), Bánh ít chân gà 2/1/1124
            new SktAward { W = 1, Id = LatVat.TNT[5], Jx2 = "1/0/266" }, new SktAward { W = 1, Id = LatVat.TNT[9], Jx2 = "1/0/270" },
            new SktAward { W = 1, Id = LatVat.TNT[12], Jx2 = "1/0/273" }, new SktAward { W = 1, Id = LatVat.TNT[14], Jx2 = "1/0/275" },
            new SktAward { W = 4, Id = LatVat.QC_DAI, Jx2 = "2/1/9998" }, new SktAward { W = 2, Id = LatVat.QC_HH, Jx2 = "2/1/9977" },
            new SktAward { W = 4, Id = LatVat.BANH_NGAI, Jx2 = "2/1/1123" }, new SktAward { W = 4, Id = LatVat.BANH_GA, Jx2 = "2/1/1124" },
            // Mở lại ngày 27/12/2026 (docs/thiet-ke/mon-chua-co.md mục 3): Tàng Rương (monthly_head.lua:314), Thần Tài Bảo Rương (:321, báo toàn server)
            new SktAward { W = 1, Id = HoangKim.TANG, Jx2 = "2/1/30341" }, new SktAward { W = 0.1, Id = HoangKim.THAN_TAI, News = true, Jx2 = "2/1/30344" },
            // Món chưa có lô 3, 4 (docs/thiet-ke/mon-chua-co.md; monthly_head.lua:298 tới 304, 324 tới 326): ba thuốc cấp 6 quy về bình bậc 6 như
            // MonPhoBan.POTS, Tam Thanh Tiên Đơn, Lục Thần Tiên Đơn (hạn 7 ngày bỏ), mỗi lần 5 món ăn cấp 6
            new SktAward { W = 3, Pot = "hp:4", Jx2 = "1/0/30009" }, new SktAward { W = 3, Pot = "mp:4", Jx2 = "1/0/30010" }, new SktAward { W = 3, Pot = "hm:4", Jx2 = "1/0/30011" },
            new SktAward { W = 3, Id = UyThac.TT3, Jx2 = "2/1/1099" }, new SktAward { W = 2, Id = UyThac.LT3, Jx2 = "2/1/1066" },
            new SktAward { W = 5, N = 5, Id = LatVat.BANH_BOT_VANG, Jx2 = "1/1/15" }, new SktAward { W = 5, N = 5, Id = LatVat.MINH_NGUYET_DA, Jx2 = "1/1/17" },
            new SktAward { W = 4.4, N = 5, Id = LatVat.TAY_BAC_VONG, Jx2 = "1/1/19" },
            // Thái Dịch Hỗn Nguyên Công Đồ (monthly_head.lua:316, trọng số 3): mở lại ngày 29/12/2026 cùng Tiên Thiên Thái Dịch Hỗn Nguyên Công
            new SktAward { W = 3, Id = ThaiDich.DO, Jx2 = "2/0/1082" },
        };
        /// <summary>Dòng của bảng 2 game chưa có, bị bỏ (tên, trọng số server); cộng AWARD2 ra 101</summary>
        public static readonly (string Name, double W)[] DROP2 =
        {
            ("Vé Đổi Trang Sức Ngoại Trang", 2),
            ("Trứng Linh Thú-Cao", 0.3),
            ("Túi Sách Kỹ Năng Thú Nuôi Cấp 6", 0.05), ("Thẻ Tọa Kỵ Truyền Thuyết", 0.05),
        };
        /// <summary>
        /// Mốc dùng bánh C (_g_monthlyEvent_AwardAccumulate): trao khi số đã dùng bằng đúng mốc. Giữ mốc có món game đã có; mốc 100 (Kinh Nghiệm
        /// Đơn-Cao), 1.200 (Cổ Phổ), 2.500 (Thẻ Ngoại Trang Chí Tôn), 3.000 (Khôi Lỗi Cơ Quan Nhân), 5.000 (Nguyệt Phách) bỏ; mốc 1.600 (3 Thần Tài
        /// Bảo Rương) mở lại ngày 27/12/2026. Mốc 10, 50, 300, 600 mỗi mốc 2 Quân Công Chương, Đại, Huy Hoàng, Vinh Dự (Data/LatVat.cs), hạn 7 ngày bỏ.
        /// Một mốc có nhiều dòng thì mỗi dòng một phần tử cùng At. Chủ dự án 31/12/2026: mốc 2.000 thêm 4 tỉ kinh nghiệm, 200 Thái Dịch Hỗn Nguyên
        /// Công Đồ; thêm mốc 5.000 (lần dùng cuối của tháng) 12 tỉ kinh nghiệm, 3 Quân Công Vinh Dự, 1.000 Thái Dịch Hỗn Nguyên Công Đồ. Kinh nghiệm
        /// cộng thẳng như quà ở GIFTS
        /// </summary>
        public static readonly (double At, SktAward A)[] MILESTONES =
        {
            (10, new SktAward { Id = LatVat.QC_CHUONG, N = 2 }), (50, new SktAward { Id = LatVat.QC_DAI, N = 2 }),
            (200, new SktAward { Ph = 2000 }), (300, new SktAward { Id = LatVat.QC_HH, N = 2 }), (400, new SktAward { Id = "manh_mat_tich", N = 300 }), (500, new SktAward { Id = TrangBiBoCt.TTTT, N = 2 }),
            (600, new SktAward { Id = LatVat.QC_VD, N = 2 }), (800, new SktAward { Id = MonPhoBan.DAI_DINH_HON }), (1600, new SktAward { Id = HoangKim.THAN_TAI, N = 3 }),
            (1800, new SktAward { Id = TrangBiBo.HPL, N = 2 }),
            (2000, new SktAward { Id = TrangBiBo.KIM, N = 2, News = true }), (2000, new SktAward { Exp = 4e9 }), (2000, new SktAward { Id = ThaiDich.DO, N = 200 }),
            (2200, new SktAward { Id = TrangBiBo.CANG, N = 2, News = true }),
            (4000, new SktAward { Id = TrangBiBo.HPL, N = 3, News = true }),
            (5000, new SktAward { Exp = 12e9 }), (5000, new SktAward { Id = LatVat.QC_VD, N = 3 }), (5000, new SktAward { Id = ThaiDich.DO, N = 1000 }),
        };
        /// <summary>
        /// Quà theo số bánh A, B đã dùng, mỗi quà mỗi tháng nhận một lần ở Liên Chi: quà i là của bánh GiftKind(i) (0 A, 1 B), nhận khi đã dùng
        /// GIFT_AT[i] cái. Chủ dự án đặt lại ngày 28/12/2026 (thay quà server): đủ 2.000 bánh A cho 500 danh vọng, 500 điểm sư môn, 500 vàng, 3.000
        /// điểm Phong Hoa, 100 triệu kinh nghiệm, 10 Quân Công Huy Hoàng; đủ 2.000 bánh B cho 1 Thiên Môn Kim Lệnh, 1 Thiên Cang Lệnh, 100 triệu kinh
        /// nghiệm. Ngày 31/12/2026 quà 2.000 mỗi loại thêm 2 tỉ kinh nghiệm (gộp vào dòng kinh nghiệm) và 100 Thái Dịch Hỗn Nguyên Công Đồ; thêm quà
        /// 5.000 mỗi loại: 6 tỉ kinh nghiệm, 3 Quân Công Vinh Dự, 500 Thái Dịch Hỗn Nguyên Công Đồ. Ngày 01/01/2027 thêm quà 8.000 mỗi loại (trần mới
        /// của bánh A, B): 1 Lõi Luân Hồi, 15 Nhân Sâm (Vô), 50 Phiếu Đổi Ngoại Trang; cùng ngày thêm quà 1.200 mỗi loại: 1 tỉ kinh nghiệm (đứng đầu
        /// bảng cho đúng thứ tự mốc, bit lưu theo GIFT_BIT)
        /// </summary>
        public static readonly SktAward[][] GIFTS =
        {
            new[] { new SktAward { Exp = 1e9 } },
            new[] { new SktAward { Exp = 1e9 } },
            new[] { new SktAward { Fame = 500 }, new SktAward { Sumon = 500 }, new SktAward { Money = Economy.Vang(500) }, new SktAward { Ph = 3000 },
                new SktAward { Exp = 100e6 + 2e9 }, new SktAward { Id = LatVat.QC_HH, N = 10 }, new SktAward { Id = ThaiDich.DO, N = 100 } },
            new[] { new SktAward { Id = TrangBiBo.KIM }, new SktAward { Id = TrangBiBo.CANG }, new SktAward { Exp = 100e6 + 2e9 }, new SktAward { Id = ThaiDich.DO, N = 100 } },
            new[] { new SktAward { Exp = 6e9 }, new SktAward { Id = LatVat.QC_VD, N = 3 }, new SktAward { Id = ThaiDich.DO, N = 500 } },
            new[] { new SktAward { Exp = 6e9 }, new SktAward { Id = LatVat.QC_VD, N = 3 }, new SktAward { Id = ThaiDich.DO, N = 500 } },
            new[] { new SktAward { Id = "loi_luan_hoi" }, new SktAward { Id = MonPhoBan.NHAN_SAM_VO, N = 15 }, new SktAward { Id = PhongHoa.PHIEU, N = 50 } },
            new[] { new SktAward { Id = "loi_luan_hoi" }, new SktAward { Id = MonPhoBan.NHAN_SAM_VO, N = 15 }, new SktAward { Id = PhongHoa.PHIEU, N = 50 } },
        };
        /// <summary>Mốc số bánh đã dùng của từng quà ở GIFTS (quà 5.000 là trần cũ của server, quà 8.000 là trần mới MAX_AB)</summary>
        public static readonly double[] GIFT_AT = { 1200, 1200, GIFT_REQ, GIFT_REQ, 5000, 5000, MAX_AB, MAX_AB };
        /// <summary>
        /// Bit cờ của quà i ở K_GIFT: quà 1.200 thêm sau dùng bit 6, 7 để cờ đã lưu của quà 2.000, 5.000, 8.000 (bit 0 tới 5) giữ nguyên nghĩa
        /// </summary>
        public static readonly int[] GIFT_BIT = { 6, 7, 0, 1, 2, 3, 4, 5 };
        /// <summary>Loại bánh của quà i ở GIFTS: 0 bánh A, 1 bánh B</summary>
        public static int GiftKind(int i) => i % 2;

        /* ---------- Lưu ở c.Mats ---------- */
        /// <summary>Tháng đang ghi (năm × 12 + tháng), số bánh A, B, C đã dùng, cờ quà (bit 1 &lt;&lt; GIFT_BIT[i] là đã nhận quà i của GIFTS)</summary>
        public const string K_VER = "skt_ver", K_A = "skt_dung_a", K_B = "skt_dung_b", K_C = "skt_dung_c", K_GIFT = "skt_qua";

        /* ---------- Món hàng ---------- */
        static HashSet<string> all;
        /// <summary>Món của sự kiện (hộp, Tiêu Dao Ngọc, Túi Ngọc Lười, 72 món của 12 tháng)</summary>
        public static bool IsGoods(string id) { if (id == null) return false; if (all == null) { var h = new HashSet<string>(LOOKS.Keys); all = h; } return all.Contains(id); }
        /// <summary>
        /// Giá bán một nguyên liệu 1, 2, 3 cho tiệm (Game.SellGoods, cả món khóa): 5 Bạc. Chủ dự án chốt 31/12/2026; sang tháng chưa bán thì vẫn bị
        /// thu hồi như mọi món của tháng (Game.SktExpire), không bù tiền
        /// </summary>
        public const double MAT_SELL = 5 * Economy.DONG_PER_BAC;
        static HashSet<string> mats;
        /// <summary>Nguyên liệu 1, 2, 3 của một tháng (không gồm hộp, Ngọc Lười, bánh)</summary>
        public static bool IsMat(string id)
        {
            if (id == null) return false;
            if (mats == null) { var h = new HashSet<string>(); foreach (var m in MONTHS) for (int i = 1; i <= 3; i++) h.Add(m.Mat(i)); mats = h; }
            return mats.Contains(id);
        }
        /// <summary>Tháng của một món 2/200/x (1..12), 0 khi không phải</summary>
        public static int MonthOfItem(string id)
        {
            foreach (var m in MONTHS) foreach (var it in m.Items) if (it.Id == id) return m.Month;
            return 0;
        }
        /// <summary>Tên, lời dẫn (thiết kế giao-dien/su-kien-thang.md mục 5, chủ dự án duyệt 26/12/2026), tranh riêng ở Items/Pack theo khóa món (thiết kế mục 4.2)</summary>
        /// (dựng lười ở lần dùng đầu: MONTHS ở tệp sinh SuKienThangData.cs, thứ tự khởi tạo giữa hai tệp của partial class không cố định)
        public static Dictionary<string, GoodsLook> LOOKS => looks ??= BuildLooks();
        static Dictionary<string, GoodsLook> looks;
        static Dictionary<string, GoodsLook> BuildLooks()
        {
            var d = new Dictionary<string, GoodsLook>
            {
                [HOP] = new GoodsLook { Name = "Hộp Hên Xui", Kind = "Túi", Desc = "Hên thì cười, xui thì cười méo. Đằng nào cũng mở thêm hộp nữa.", Art = HOP, Quality = 3 },
                [TDN] = new GoodsLook { Name = "Ngọc Lười", Kind = "Nguyên liệu", Desc = "Cầm lên là muốn nằm. Người mài viên ngọc này mài được một nửa thì đi ngủ.", Art = TDN, Quality = 2 },
                // Lời dẫn tạm của agent code, chờ agent thiết kế viết lại (giao-dien/su-kien-thang.md, mục Chưa chốt)
                [TUI_TDN] = new GoodsLook { Name = "Túi Ngọc Lười", Kind = "Túi", Desc = "Một nghìn viên Ngọc Lười gói chung một túi, vì mở từng viên thì lười.", Art = "jx2goods:" + TUI_TDN_CELL, Quality = 3 },
            };
            foreach (var m in MONTHS)
                for (int i = 0; i < m.Items.Length; i++)
                {
                    var it = m.Items[i];
                    d[it.Id] = new GoodsLook { Name = it.Name, Kind = i < 3 ? "Nguyên liệu" : "Bánh sự kiện", Desc = it.Desc, Art = it.Id, Quality = i < 3 ? 2 : i < 5 ? 3 : 4 };
                }
            return d;
        }
        /// <summary>Dòng công dụng ở thẻ món (Shops.UseLine); null khi không phải món của sự kiện</summary>
        public static string UseLine(string id)
        {
            static string Pct(double p) => Js.Num(System.Math.Round(p * 100));
            if (id == HOP)
                return $"Dùng: nhận {BOX_LO} tới {BOX_HI} nguyên liệu 1, 2 ({Pct(BOX_P[0])}% mỗi loại) hay 3 ({Pct(BOX_P[2])}%) của sự kiện tháng đang chạy, "
                    + $"hoặc {BOX_TDN_LO} tới {BOX_TDN_HI} {LOOKS[TDN].Name} ({Pct(BOX_P[3])}%). Hộp của tháng trước bị thu hồi khi sang tháng.";
            if (id == TDN) return $"Đổi bánh sự kiện ở Liên Chi (Biện Kinh): mỗi bánh thường cần {Js.Grp(EX_TDN)} viên.";
            if (id == TUI_TDN) return $"Dùng: nhận {Js.Grp(TUI_TDN_N)} {LOOKS[TDN].Name} để đổi bánh sự kiện ở Liên Chi (Biện Kinh). Túi khóa thì ngọc cũng khóa. Không bị thu hồi khi sang tháng.";
            int mo = MonthOfItem(id); if (mo == 0) return null;
            var m = Month(mo); int i = System.Array.FindIndex(m.Items, x => x.Id == id);
            string when = $"Sự kiện {m.Name} (tháng {mo}). ";
            string sell = $" Bán cho tiệm được {Economy.Money(MAT_SELL)} một cái; sang tháng chưa bán thì bị thu hồi, không bù tiền.";
            if (i < 2) return when + $"Ở Liên Chi (Biện Kinh): {Js.Grp(EX_M1)} {m.Items[0].Name}, {Js.Grp(EX_M2)} {m.Items[1].Name} và {Js.Grp(EX_TDN)} {LOOKS[TDN].Name} đổi một bánh {m.Items[3].Name} hay {m.Items[4].Name}." + sell;
            if (i == 2) return when + $"Ở Liên Chi: 1 {m.Items[3].Name}, 1 {m.Items[4].Name} và {Js.Grp(EX_M3)} {m.Items[2].Name} đổi một {m.Items[5].Name}." + sell;
            if (i < 5) return when + $"Dùng (từ cấp {Js.Grp(LVL)}): nhận kinh nghiệm và một phần thưởng ngẫu nhiên, mỗi tháng tối đa {Js.Grp(MAX_AB)} cái.";
            return when + $"Dùng (từ cấp {Js.Grp(LVL)}, đã dùng {Js.Grp(REQ_USE)} {m.Items[3].Name} và {Js.Grp(REQ_USE)} {m.Items[4].Name}): nhận kinh nghiệm, phần thưởng ngẫu nhiên và quà theo mốc số lần dùng.";
        }
    }
}
