// Tụ Bảo Trai (聚宝斋, quay số theo tháng ở Chủ thương hội) theo script server VNG script/ksgvn/event/tubaotrai (tubaotrai_head.lua, tubaotrai.lua,
// tubaotrai_callback.lua, tubaotrai_main.lua, award.txt; docs/thiet-ke/tu-bao-trai.md). Chủ dự án chốt 29/12/2026: bảng thưởng theo server, mỗi
// tháng GMT+7 là một kỳ; quay bằng Thiên Kiêu Lệnh tốn 1 lệnh một lượt như VNG; thêm hai vật phẩm danh vọng Tụ Bảo Trai vào bảng và mỗi lượt cộng
// thẳng danh vọng Tụ Bảo Trai khi đã mở. Chỉ dữ liệu; luật ở Sim/Game.TuBaoTrai.cs. Tiến độ nằm trong c.Mats (khóa tbt_*), không đổi hình dạng save.
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    /// <summary>
    /// Một dòng bảng quay (award.txt): tên server, mã g/d/p, số lượng; theo bảng miễn phí (Huyền Thạch, cột free*) và bảng trả phí (Thiên Kiêu Lệnh):
    /// trọng số, hạn dùng server (ngày; game không có hạn dùng cho món hàng nên bỏ [Đ]), khóa (server 4 khóa, 1 không khóa), báo toàn server, giới
    /// hạn số lần ra mỗi kỳ (server: mỗi GS), ngưỡng xuất hiện (chỉ ra khi đã quay đủ số lượt kể từ lần một món có ngưỡng ra gần nhất). Trao: Id món
    /// hàng của game (c.Mats), hay Pot bình thuốc (khóa MonPhoBan.POTS); Note ghi chỗ thay món [Đ]; Extra là dòng game thêm, không có trong award.txt
    /// </summary>
    public sealed class TbtAward
    {
        public string Name, Jx2, Id, Pot, Note; public double N = 1;
        public double FreeW, FreeExpire, FreeLimit, FreeTiming, PaidW, PaidExpire, PaidLimit, PaidTiming;
        public bool FreeBind, PaidBind, FreeNews, PaidNews, Extra;
        public double W(bool ib) => ib ? PaidW : FreeW;
        public double Limit(bool ib) => ib ? PaidLimit : FreeLimit;
        public double Timing(bool ib) => ib ? PaidTiming : FreeTiming;
        public bool Bind(bool ib) => ib ? PaidBind : FreeBind;
        public bool News(bool ib) => ib ? PaidNews : FreeNews;
    }

    /// <summary>
    /// Một mốc tích lũy (g_tbTuBaoTrai_AccumulateAward): số lượt trả phí cần, tên server, món hàng Id × N, hay viên Thương Hải Châu chưa giám định
    /// cấp Pearl, hay một món Kim Xà bốc đều trong danh sách Kx; báo toàn server (szRareMsg). Mọi mốc nStatus 1 nên không khóa
    /// </summary>
    public sealed class TbtMilestone
    {
        public double At, N = 1; public string Name, Jx2, Id, Note; public int Pearl; public string[] Kx; public bool News;
    }

    public static class TuBaoTrai
    {
        public const string NAME = "Tụ Bảo Trai";
        /// <summary>Huyền Thạch 2/1/30997 (other.txt dòng 2389): quay một lượt bảng miễn phí</summary>
        public const string HUYEN_THACH = "huyen_thach";
        /// <summary>Ô atlas goods-icons của Huyền Thạch (Tools/Jx2Gen/gen_goods.py TBT_FIRST_CELL, tranh 2级紫虚石a0.spr; dải 745 tới 749)</summary>
        public const int CELL = 745;

        /// <summary>Trần lượt tích lũy (EVENT_TUBAOTRAI_MAX_LOTTERY_NUM): đủ thì không quay được nữa, nhận mốc cuối để đặt lại</summary>
        public const double MAX = 10000;
        /// <summary>Giá một lượt: 1 Huyền Thạch [S]; 1 Thiên Kiêu Lệnh như VNG (server g_tbTuBaoTrai_ItemCost là 3 lệnh {2,97,236}, chủ dự án chốt 1) [V]</summary>
        public const double COST_FREE = 1, COST_IB = 1;
        /// <summary>Server quay 10 lượt liền bằng StartJbzBox(type, count); game có nút 1 lượt và 10 lượt</summary>
        public const int MULTI = 10;
        /// <summary>Ô hành trang trống cần có (KsgLib:HasEnoughBagRoom): 2 khi quay (tubaotrai_CheckCondition), 3 khi nhận mốc</summary>
        public const int ROOM_SPIN = 2, ROOM_CLAIM = 3;
        /// <summary>Chỉ số phe Tụ Bảo Trai trong DanhVong.FACTIONS (pop 5, task 3329)</summary>
        public const int DV = 2;
        /// <summary>
        /// Danh vọng Tụ Bảo Trai cộng mỗi lượt quay khi danh vọng đã mở: Huyền Thạch 5, Thiên Kiêu Lệnh 10 [Đ] (server không có luật này; chủ dự án
        /// chốt 29/12/2026). Không tính vào lượng danh vọng của việc ngày, tuần; trần chung DanhVong.CAP vẫn giữ
        /// </summary>
        public const double FAME_FREE = 5, FAME_IB = 10;

        /* ---------- Khóa c.Mats ---------- */
        /// <summary>Kỳ đã ghi (Năm × 12 + tháng GMT+7, như EVENT_TUBAOTRAI_VERSION), số lượt trả phí tích lũy, bit mốc đã nhận (bit i là mốc i)</summary>
        public const string K_VER = "tbt_ky", K_N = "tbt_luot", K_GOT = "tbt_moc";
        /// <summary>
        /// Bộ đếm lượt cho ngưỡng xuất hiện của bảng miễn phí (ib false) hay trả phí (GLV_JBZ_AWARD_USABLE_FREE + type − 1 của server, bộ đếm toàn
        /// GS); game chơi một mình nên đếm theo nhân vật, mỗi kỳ [Đ]
        /// </summary>
        public static string KCnt(bool ib) => ib ? "tbt_dem_ib" : "tbt_dem_free";
        /// <summary>Số lần dòng i đã ra trong kỳ ở bảng đó (GLV_JBZ_AWARD_LIMIT_START + 28 × (type − 1) + i của server, đếm toàn GS); theo nhân vật, mỗi kỳ [Đ]</summary>
        public static string KLim(bool ib, int i) => (ib ? "tbt_gh_ib_" : "tbt_gh_free_") + i;

        /// <summary>Kỳ ứng với một số Năm × 12 + tháng, in "12/2026" [Đ] (server in số phiên bản sự kiện)</summary>
        public static string PeriodName(double ym)
        {
            int v = (int)ym, y = (v - 1) / 12, m = v - y * 12;
            return m + "/" + y;
        }

        /* ---------- Chữ (server, trừ chỗ ghi [Đ]) ---------- */
        /// <summary>Lời Chủ thương hội (tubaotrai_OnNpcTalk)</summary>
        public const string SAY = "Gần đây các Chủ Thương Hội nhận được lời mời của một người thần bí đến Tuyền Châu, không lâu sau trong giang hồ có tin đồn: Chủ Thương Hội ở khắp nơi đã lập một tổ chức có tên 'Tụ Bảo Trai', đồng thời thu thập một lượng lớn vật phẩm trong Vạn Kiếm Trũng, Địa Huyền Cung và Lương Sơn có tên là 'Huyền Thạch', tiếc là bản tính của thương nhân cũng keo kiệt, các đại hiệp nhận được vật phẩm gì trong Tụ Bảo Trai thì phải xem cơ duyên của mình.";
        public const string BTN_OPEN = "Mở Tụ Bảo Trai (Kỳ {0})", BTN_CLAIM = "Nhận thưởng tích lũy Tụ Bảo Trai";
        /// <summary>Lời bảng mốc (tubaotrai_GetAccumulateAward) và dòng số lượt</summary>
        public const string SAY_ACCUM = "Rút thưởng may mắn đạt số lần nhất định thì đại hiệp sẽ nhận được phần thưởng thêm",
            SAY_SPIN_NUM = "Số lần rút thưởng may mắn của đại hiệp hiện tại là {0} lần";
        public const string SAY_MAX = "Số lần rút thưởng Tụ Bảo Trai đã đạt tối đa. Hãy nhận thưởng tích lũy để đặt lại số lần rút thưởng.",
            SAY_RESET = "Số lần rút thưởng Tụ Bảo Trai đã được đặt lại. Đại hiệp có thể tiếp tục tích lũy rút thưởng.",
            SAY_GOT = "Đã nhận phần thưởng này rồi.",
            SAY_NOT_YET = "Chưa đạt đủ {0} lần tích lũy rút thưởng, không thể nhận phần thưởng mốc này.",
            SAY_WRONG = "Hình như chọn sai rồi, phần thưởng này hiện không có ở chỗ ta.",
            // KsgLib:HasEnoughBagRoom (bỏ vế sức lực vì game không có sức nặng hành trang [Đ])
            SAY_ROOM = "Hành trang của đại hiệp không đủ {0} chỗ trống, xin hãy sắp xếp lại hành trang!",
            // Lời thiếu Thiên Kiêu Lệnh của client (như lật bài Kiếm Đãng, Game.PearlCardPaidWhy)
            SAY_TKL = "Thiên Kiêu Lệnh mang theo trên người không đủ!",
            // KsgLib:CheckMaterial: đầu câu server, vế sau game ghi [Đ]
            SAY_HT = "Đại hiệp chưa đạt điều kiện yêu cầu: cần 1 Huyền Thạch.",
            // [Đ] câu game tự viết, ghi ở Chưa chốt của giao-dien/the-gioi.md
            SAY_FAR = "Lại gần Chủ thương hội để mở Tụ Bảo Trai.",
            SAY_DV_LOCKED = "Danh vọng Tụ Bảo Trai chưa mở nên lượt quay chưa được cộng danh vọng. Làm chuỗi dẫn nhập ở Lâm Gia Thành-người giàu (Đại Lý phủ) để mở.";
        /// <summary>Tin toàn server (nQuality của tubaotrai_GiveAward, szRareMsg của mốc)</summary>
        public const string NEWS = "Chúc mừng {0} trong Tụ Bảo Trai rút được phần thưởng {1} {2}", NEWS_MILE = "Chúc mừng {0} nhận thưởng mốc Tụ Bảo Trai thu được {1} {2}";

        /* ---------- Bảng quay ---------- */
        /// <summary>Một dòng theo đúng thứ tự cột của award.txt: Num, freePbby, freeExpire, freeBind, freeNotice, freeLimit, FreeTimingAppears, Pbby, Expire, Bind, Notice, Limit, TimingAppears</summary>
        static TbtAward A(string name, string jx2, string id, double n, double fw, double fexp, int fbind, int fnews, double flim, double ftim,
            double pw, double pexp, int pbind, int pnews, double plim, double ptim, string note = null) => new TbtAward
        {
            Name = name, Jx2 = jx2, Id = id, N = n, Note = note,
            FreeW = fw, FreeExpire = fexp, FreeBind = fbind == 4, FreeNews = fnews == 1, FreeLimit = flim, FreeTiming = ftim,
            PaidW = pw, PaidExpire = pexp, PaidBind = pbind == 4, PaidNews = pnews == 1, PaidLimit = plim, PaidTiming = ptim,
        };
        /// <summary>Dòng trao bình thuốc: ba đan 1/0/30009–30011 quy về bình của game như MonPhoBan.POTS</summary>
        static TbtAward P(TbtAward a, string potKey) { a.Id = null; a.Pot = MonPhoBan.POTS[potKey]; return a; }
        static TbtAward X(TbtAward a) { a.Extra = true; return a; }

        /// <summary>
        /// Bảng server (award.txt, 28 dòng, tổng trọng số mỗi cột 100.000) cộng hai vật phẩm danh vọng Tụ Bảo Trai [Đ]. Món game chưa có thì thay món
        /// gần nhất (Note). Tín Vật Tụ Bảo Trai (+100) hiếm: miễn phí 100 như các dòng hiếm nhất của cột (Thiết tinh, Kinh Mạch Ngân Nhân), trả phí
        /// 500 như Túi Đá Quý Cấp 4; Hàng hóa bị mất (+10) phổ biến hơn: miễn phí 3.000, trả phí 4.000 (ngang Kinh Mạch Đồng Nhân, Tụ Linh Hoàn)
        /// </summary>
        public static readonly TbtAward[] AWARDS =
        {
            A("Túi Đá Quý Cấp 5", "2/1/31024", Gem.Pouch(5), 1, 0, 0, 4, 0, 0, 0, 100, 0, 1, 0, 15, 0),
            A("Đồng Tế Chi Nguyện", "2/1/30913", "dong_te_chi_nguyen", 2, 500, 0, 4, 0, 0, 0, 3000, 0, 1, 0, 0, 0),
            A("Thiết tinh cấp 4", "2/1/30612", VanKiemTrungCards.TT3, 1, 100, 0, 4, 0, 0, 0, 6000, 0, 1, 0, 0, 0,
                "Thiết tinh cấp 4 chưa có trong game (thức ăn dưỡng thành Kim Xà mới tới cấp 3): trao Thiết Tinh cấp 3"),
            A("Mảnh Kim xà cấp 7 (giày)", "2/1/31397", MonPhoBan.MANH_GIAY7, 10, 10, 0, 1, 1, 5, 70, 200, 0, 1, 1, 15, 18),
            A("Túi Đá Quý Cấp 1", "2/1/30998", Gem.Pouch(1), 1, 5000, 0, 4, 0, 0, 0, 8000, 0, 1, 0, 0, 0),
            A("Túi Đá Quý Cấp 2", "2/1/30999", Gem.Pouch(2), 1, 1000, 0, 4, 0, 0, 0, 4000, 0, 1, 0, 0, 0),
            A("Túi Đá Quý Cấp 3", "2/1/31000", Gem.Pouch(3), 1, 500, 0, 4, 0, 0, 0, 2500, 0, 1, 0, 0, 0),
            A("Hiệp Nghĩa Chi Chứng", "2/1/30912", VanSuc.HIEP_NGHIA, 20, 56690, 0, 4, 0, 0, 0, 29570, 0, 1, 0, 0, 0),
            A("Mảnh Kim xà cấp 7 (phi phong)", "2/1/31399", MonPhoBan.MANH_PP7, 10, 0, 0, 1, 1, 0, 0, 200, 0, 1, 1, 20, 0),
            A("Lệnh bài độ cống hiến", "2/1/30914", BaPhe.BIEU_DUONG, 1, 100, 7, 4, 0, 0, 0, 1000, 7, 1, 0, 30, 0,
                "Game không có bang hội nên không có điểm cống hiến bang hội: trao Võ Lâm Minh Thư Biểu Dương, vật cống hiến của Võ Lâm Minh"),
            A("Bạch Câu Hoàn", "2/1/270", Economy.PILL, 1, 6000, 7, 4, 0, 0, 0, 4000, 7, 1, 0, 0, 0),
            A("Tẩy Tâm Thạch cấp 5", "2/1/30525", MonPhoBan.Ttt(5), 1, 0, 0, 4, 0, 0, 0, 1200, 0, 1, 0, 100, 0),
            A("Luyện Lô Thiết cấp 5", "2/1/30531", MonPhoBan.Llt(5), 1, 0, 0, 4, 0, 0, 0, 1200, 0, 1, 0, 100, 0),
            P(A("Dao Trì Đại Hoàn Đơn", "1/0/30010", null, 3, 8000, 7, 4, 0, 0, 0, 5000, 0, 1, 0, 0, 0), "1,0,30010"),
            A("Bao đá Quý cấp 6", "2/1/31123", Gem.Pouch(6), 1, 0, 0, 4, 0, 0, 0, 80, 0, 1, 1, 5, 100),
            A("Hoàng Kim Đại Hồng Bao (trống)", "2/1/538", TrangBiBo.HB_TRONG, 1, 1000, 7, 4, 0, 0, 0, 1000, 15, 1, 0, 30, 0),
            A("Tinh Hoa Uẩn Linh Cấp 6", "2/1/30668", ThoiTrang.TINH_HOA6, 1, 0, 0, 4, 0, 0, 0, 3000, 0, 1, 0, 0, 0),
            A("Mảnh Kim xà cấp 7 (huy chương)", "2/1/31398", MonPhoBan.MANH_HC7, 10, 0, 0, 1, 1, 5, 70, 200, 0, 1, 1, 15, 18),
            A("Kinh Mạch Đồng Nhân", "2/1/30730", KinhMach.DONG_NHAN, 1, 1000, 0, 4, 0, 0, 0, 3000, 0, 1, 0, 0, 0),
            A("Tụ Linh Hoàn", "2/1/30458", KinhMach.TU_LINH_HOAN, 1, 1000, 7, 4, 0, 0, 0, 4000, 7, 1, 0, 0, 0),
            A("Đại Bạch Câu hoàn", "2/1/1007", Economy.PILL_DAI, 1, 1000, 7, 4, 0, 0, 0, 2000, 7, 1, 0, 0, 0),
            A("Túi Đá Quý Cấp 4", "2/1/31001", Gem.Pouch(4), 1, 0, 7, 4, 0, 0, 0, 500, 0, 1, 0, 0, 0),
            A("Kinh Mạch Ngân Nhân", "2/1/30731", KinhMach.NGAN_NHAN, 1, 100, 0, 4, 0, 0, 0, 3000, 0, 1, 0, 0, 0),
            A("Túi Hỏa Phụng", "2/1/50020", TrangBiBo.HPL, 1, 0, 0, 4, 0, 0, 0, 50, 0, 1, 1, 5, 350,
                "Túi Hỏa Phụng mở ra 1 Hỏa Phụng Linh: trao thẳng Hỏa Phụng Linh như bảng bánh C của Sự kiện tháng"),
            P(A("Linh Chi Tục Mệnh Hoàn", "1/0/30009", null, 3, 9000, 7, 4, 0, 0, 0, 8000, 0, 1, 0, 0, 0), "1,0,30009"),
            P(A("Tuyết Sâm Phản Khí Hoàn", "1/0/30011", null, 3, 9000, 7, 4, 0, 0, 0, 8000, 0, 1, 0, 0, 0), "1,0,30011"),
            A("Tẩy Tâm Thạch cấp 6", "2/1/30526", MonPhoBan.Ttt(6), 1, 0, 0, 4, 0, 0, 0, 600, 0, 1, 0, 80, 0),
            A("Luyện Lô Thiết cấp 6", "2/1/30532", MonPhoBan.Llt(6), 1, 0, 0, 4, 0, 0, 0, 600, 0, 1, 0, 80, 0),
            // Hai vật phẩm danh vọng Tụ Bảo Trai (DanhVong.LOOKS, other.txt 2/1/31054, 31057), chủ dự án chốt thêm vào bảng 29/12/2026 [Đ]
            X(A("Tín Vật Tụ Bảo Trai", "2/1/31054", DanhVong.TIN_VAT, 1, 100, 0, 4, 0, 0, 0, 500, 0, 1, 0, 0, 0)),
            X(A("Hàng hóa bị mất", "2/1/31057", DanhVong.HANG_HOA, 1, 3000, 0, 4, 0, 0, 0, 4000, 0, 1, 0, 0, 0)),
        };
        /// <summary>Số dòng của award.txt (tubaotrai_GiveAward báo lỗi khi bảng khác 28 dòng)</summary>
        public const int SERVER_ROWS = 28;

        /// <summary>
        /// Bảng riêng theo kỳ (Năm × 12 + tháng → bảng), để sau này thêm bảng VNG từng tháng mà không đổi luật; kỳ không có bảng riêng dùng AWARDS.
        /// Vòng này trống: mọi tháng dùng bảng server
        /// </summary>
        public static readonly Dictionary<int, TbtAward[]> BY_PERIOD = new Dictionary<int, TbtAward[]>();
        public static TbtAward[] Table(double period) => BY_PERIOD.TryGetValue((int)period, out var t) ? t : AWARDS;

        /// <summary>Tám mốc tích lũy (g_tbTuBaoTrai_AccumulateAward); hạn 7 ngày của Quân Công Huy Hoàng bỏ như Sự kiện tháng [Đ]</summary>
        public static readonly TbtMilestone[] MILESTONES =
        {
            new TbtMilestone { At = 100, Name = "2 Quân Công Huy Hoàng", Jx2 = "2/1/9977", Id = LatVat.QC_HH, N = 2 },
            new TbtMilestone { At = 500, Name = "1 Túi Đá Quý cấp 5", Jx2 = "2/1/31024", Id = Gem.Pouch(5) },
            new TbtMilestone { At = 1000, Name = "4 Quân Công Huy Hoàng", Jx2 = "2/1/9977", Id = LatVat.QC_HH, N = 4 },
            new TbtMilestone { At = 2000, Name = "1 Túi Đá Quý cấp 6", Jx2 = "2/1/31123", Id = Gem.Pouch(6) },
            new TbtMilestone { At = 3000, Name = "2 Túi Đá Quý cấp 6", Jx2 = "2/1/31123", Id = Gem.Pouch(6), N = 2 },
            new TbtMilestone { At = 5000, Name = "1 Túi Đá Quý cấp 7", Jx2 = "2/1/31505", Id = Gem.Pouch(7) },
            new TbtMilestone { At = 8000, Name = "1 Thương Hải Châu cấp 7 (chưa giám định)", Jx2 = "2/102/224", Pearl = 7, News = true },
            // 2/1/31400 "Túi Trang Bị Dành Riêng": chọn nhận 1 trang bị Kim Xà Cấp 7 thuộc tính ngẫu nhiên (script golden_snake_equip_box_all.lua không
            // có trong bản server này); game trao thẳng một món Kim Xà 7 sao bốc đều trong chín mẫu áo choàng, huy chương, giày [Đ]
            new TbtMilestone { At = MAX, Name = "1 Túi Trang Bị Kim Xà Cấp 7", Jx2 = "2/1/31400", Kx = KX7,
                Note = "Trao thẳng một món Kim Xà 7 sao bốc đều trong chín mẫu (MonPhoBan.PP7, HC7, GIAY7)" },
        };
        static string[] KX7 => kx7 ??= Concat(MonPhoBan.PP7, MonPhoBan.HC7, MonPhoBan.GIAY7);
        static string[] kx7;
        static string[] Concat(params string[][] a) { var r = new List<string>(); foreach (var x in a) r.AddRange(x); return r.ToArray(); }

        /* ---------- Nguồn Huyền Thạch (t_isolate_user_batch_watch_list của tubaotrai_main.lua) ---------- */
        /// <summary>
        /// Mỗi lần trả một việc ngày dưới đây được 1 Huyền Thạch khóa (g_tbTuBaoTrai_TaskAward, nStatus 4): Lương Sơn khiêu chiến sơ diễn (1chuyan),
        /// trung dũng (2zhongyong), Vạn Kiếm Trũng thông quan ngày (1daily_pass), lật bài thu phí ngày (2daily_fanpai), Địa Huyền Cung đại phá
        /// (2dapo). Quà 10 Huyền Thạch mỗi kỳ cho danh phận Đại Hiệp bỏ vì game không có tài khoản VIP [Đ]
        /// </summary>
        public const double STONE_PER_TASK = 1;
        /// <summary>Tên nguồn hiện ở thẻ Tụ Bảo Trai của bảng Thế Giới</summary>
        public static readonly string[] SOURCES = { "Lương Sơn: khiêu chiến sơ diễn", "Lương Sơn: khiêu chiến trung dũng", "Vạn Kiếm Trũng: thông quan ngày", "Vạn Kiếm Trũng: lật bài thu phí ngày", "Địa Huyền Cung: đại phá" };
        /// <summary>Việc ngày Lương Sơn (LuongSon.TASK_NAME 0, 1), Vạn Kiếm Trũng (VanKiemTrungCards.TASKS 0, 1), Địa Huyền Cung (DiaHuyenCung.TASK_NAME 1) cho Huyền Thạch</summary>
        public static bool LsStone(int i) => i == 0 || i == 1;
        public static bool VktStone(int i) => i == 0 || i == 1;
        public static bool DhcStone(int i) => i == 1;

        /* ---------- Món hàng ---------- */
        public static readonly Dictionary<string, GoodsLook> LOOKS = new Dictionary<string, GoodsLook>
        {
            // Tên, lời dẫn của other.txt dòng 2389 (thêm dấu chấm cuối câu), icon client 2级紫虚石a0.spr
            [HUYEN_THACH] = new GoodsLook { Name = "Huyền Thạch", Kind = "Thần bí", Desc = "Kỳ thạch vừa xuất hiện ở võ lâm, có thể lơ lửng giữa không trung, nghe nói Chủ Thương Hội đang thu mua số lượng lớn (Có thể tham gia rút thưởng để nhận phần thưởng ngẫu nhiên).", Art = "jx2goods:" + CELL, Quality = 2 },
        };
        public static bool IsGoods(string id) => id != null && LOOKS.ContainsKey(id);
    }
}
