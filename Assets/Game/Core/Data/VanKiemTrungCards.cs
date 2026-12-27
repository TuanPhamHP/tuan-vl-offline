// Lật bài và rương của phó bản Vạn Kiếm Trũng (万剑冢) theo server JX2 (vòng TK1; tài liệu docs/thiet-ke/kiem-dang-yen-van.md mục 11).
// Chủ dự án chốt 25/12/2026: Vạn Kiếm Trũng là phó bản riêng, làm sau Kiếm Đãng Yến Vân; Tàng Kiếm Sơn Trang của game giữ như cũ, không
// lật bài. Nguồn: settings/static_script/missions/cangjianshanzhuang/ (mission 57 "Vạn Kiếm Trũng", map 6020): mission_award.lua (lá miễn
// phí t_other_group, lá trả phí t_ib_award, kinh nghiệm qua ải tbNormalAward), npc/box_yin.lua (Rương Bạc), npc/box_tong.lua (Rương
// Đồng), head.lua (ttd_passStage, main của Kim Rương, ttd_CreateTable), jt_npc.lua (vào phó bản, nhiệm vụ ngày và tuần). Chỉ là dữ liệu:
// phó bản, lệnh lật bài, mở rương, giao diện, auto làm ở vòng sau (kế hoạch trong tài liệu). Bản Khiêu chiến (mission_award_hard.lua) chỉ
// ghi trong tài liệu vì game chưa có điểm tích lũy khiêu chiến.
namespace LacKiem.Data
{
    /// <summary>
    /// Một dòng bảng thưởng: tên JX2, vật phẩm g, d, p, số lượng, trọng số, khóa (phần tử thứ năm của vật phẩm là 4), hạn dùng theo ngày (0 là
    /// không hạn), báo toàn server, id món hàng của game (null là game chưa có món, lá chỉ báo tên), mẫu Kim Xà của game cho giày (KimXa.Piece)
    /// </summary>
    public sealed class VktCard
    {
        public string Name; public int G, D, P; public double N, W; public bool Bind; public double Days; public bool Global;
        public string Id, Kx;
    }

    public static class VanKiemTrungCards
    {
        /// <summary>Thiết Tinh cấp 1 (2/1/30533) và cấp 3 (2/1/30535): món hàng, thẻ ở ItemLooks.GOODS_LOOKS, icon ô 54, 55; Thiết Tinh cấp 2 là VanSuc.THIET_TINH_2</summary>
        public const string TT1 = "thiet_tinh_cap_1", TT3 = "thiet_tinh_cap_3";

        /* ---------- Nhịp của server ---------- */
        /// <summary>Phó bản có 4 ải; lật bài chỉ ở ải cuối (Kim Rương, đội trưởng bấm thì mở giao diện), ải 1 tới 3 mỗi ải ra 1 Rương Đồng và 4 Rương Bạc</summary>
        public const int STAGES = 4, CARD_STAGE = 4, BOX_STAGES = 3;
        /// <summary>Giao diện lật bài (MA_Mission_OpenUI) có 8 lá miễn phí (mã 0 tới 7, mỗi người một lá) và 8 lá trả phí (mã 8 tới 15)</summary>
        public const int CARDS = 8;
        /// <summary>Mỗi lá trả phí tốn 1 Thiên Kiêu Lệnh (t_cost của t_ib_award; Kiếm Đãng là 2)</summary>
        public const double PAID_TKL = 1;
        /// <summary>Lá miễn phí rút theo trọng số trên N_MAX_RAND_RATE = 10000 (nhóm tạp vật n_other_group_rate 10000, nhóm đồ và nhóm "đại tệ" tỉ lệ 0)</summary>
        public const double CARD_W = 10000;
        /// <summary>Mỗi ải 1 tới 3 sinh 4 Rương Bạc; mở một rương tốn 1 Thiên Kiêu Lệnh, người mở nhận hay chia món cho một người trong đội; rút trên tổng trọng số 100000</summary>
        public const int YIN_PER_STAGE = 4; public const double YIN_TKL = 1, YIN_W = 100000;
        /// <summary>Rương Đồng: 1 rương mỗi ải 1 tới 3, mở miễn phí, món ra được cả đội gieo xúc xắc (gf_ThrowDice), trọng số mỗi bảng tổng 100</summary>
        public const int TONG_PER_STAGE = 1; public const double TONG_W = 100;
        /// <summary>Kinh nghiệm cố định qua ải bản Thường (tbNormalAward), nhân (1 + hệ số lưu phái) × (1 + WJZ_EXP_ADD_RATE)</summary>
        public static readonly double[] STAGE_XP = { 0, 2000000, 2500000, 3000000, 3500000 };
        /// <summary>Hệ số kinh nghiệm theo số lưu phái trong đội (T_ROUTE_CNT_EXP_ADD_RATE, chỉ số = số lưu phái − 1): 5 lưu phái +0,2 … 8 lưu phái +1</summary>
        public static readonly double[] ROUTE_XP_ADD = { 0, 0, 0, 0, 0.2, 0.4, 0.6, 1 };
        /// <summary>Vào phó bản (jt_npc.lua): cấp 70, đã vào lưu phái, đội từ 5 lưu phái; bản thường mỗi người 15 tinh lực, bản Thiên Kiêu đội trưởng 3 Thiên Kiêu Lệnh</summary>
        public const double ENTER_LVL = 70, ENTER_ROUTES = 5, ENTER_ENERGY = 15, ENTER_TKL = 3;
        /// <summary>
        /// Nhiệm vụ ngày, tuần ở NPC vào phó bản: (việc, số lần, kinh nghiệm, vàng, Huân chương anh hùng, tính theo tuần, đếm lá trả phí thay vì
        /// lần hạ Ma Kiếm Nô, Cổ Linh Ngọc). Bốn dòng đầu là gtask 85 tới 88. Dòng thứ năm [Đ] là gtask 84 "Vượt Thông Thiên Huyễn Cảnh 4 lần"
        /// (nhiệm vụ tuần của Nhậm Doanh Doanh, gtask_prize 30141 và 30145: 12 triệu kinh nghiệm, 2 Cổ Linh Ngọc): Thông Thiên Huyễn Cảnh là phó
        /// bản anh em của Vạn Kiếm Trũng (cùng khung mission, cùng cặp NPC ở Phượng Tường) mà game chưa có, server không còn nguồn Cổ Linh Ngọc
        /// thường trực nào khác, nên nhiệm vụ này đếm lần thông quan Vạn Kiếm Trũng (docs/thiet-ke/thoi-trang.md mục 8a)
        /// </summary>
        public static readonly (string Task, int Times, double Xp, double Gold, double Medal, bool Weekly, bool Flip, double Ngoc)[] TASKS =
        {
            ("Thông quan Vạn Kiếm Trũng (ngày)", 1, 5000000, 0, 2, false, false, 0), ("Lật bài thu phí (ngày)", 1, 8000000, 30, 3, false, true, 0),
            ("Thông quan Vạn Kiếm Trũng (tuần)", 7, 9000000, 0, 4, true, false, 0), ("Lật bài thu phí (tuần)", 15, 50000000, 0, 8, true, true, 0),
            ("Thông quan 4 lần, Cổ Linh Ngọc (tuần)", 4, 12000000, 0, 0, true, false, 2),
        };
        /// <summary>Nhiệm vụ i tính theo tuần hay theo ngày; đếm lá trả phí hay lần hạ Ma Kiếm Nô</summary>
        public static bool TaskWeekly(int i) => TASKS[i].Weekly;
        public static bool TaskFlip(int i) => TASKS[i].Flip;
        /// <summary>Cấp nhận nhiệm vụ (gtask_condition.txt:85)</summary>
        public const double TASK_LVL = 70;

        static VktCard C(string name, int g, int d, int p, double n, double w, bool bind, double days, bool global, string id, string kx)
            => new VktCard { Name = name, G = g, D = d, P = p, N = n, W = w, Bind = bind, Days = days, Global = global, Id = id, Kx = kx };

        /// <summary>Lá miễn phí ải 4 (t_award.t_free_award, nhóm tạp vật _t_free_award_no_stage.t_other_group), tổng trọng số 10000; ải 1 tới 3 bị chú thích</summary>
        public static readonly VktCard[] FREE =
        {
            C("Cây Bát Nhã nhỏ", 2, 0, 504, 1, 600, true, 7, false, "hat_bo_de_binh_dan", null),
            C("Cây Bát Nhã", 2, 0, 398, 1, 600, true, 7, false, "hat_bo_de_vang", null),
            C("Cây Tứ Linh", 2, 1, 30269, 1, 600, true, 7, false, "hat_ho_lo", null),
            C("Tu Chân Yếu Quyết", 2, 0, 554, 1, 600, true, 7, false, Jx2Books.K_TU_CHAN, null),
            C("Thiên Lý Truyền Âm Phù Chỉ", 2, 1, 3508, 1, 300, true, 0, false, LatVat.PHU, null),

            C("Tứ Linh Quy Nguyên Đơn", 2, 1, 30352, 1, 500, true, 7, false, null, null),
            C("Bồi Nguyên Đơn", 2, 1, 30351, 1, 600, true, 7, false, null, null),
            C("Băng Tinh Thạch", 2, 1, 30554, 1, 500, true, 0, false, MonPhoBan.BANG_TINH, null),
            C("Bạch Câu Hoàn", 2, 1, 270, 1, 500, true, 7, false, Economy.PILL, null),
            C("Tẩy Tâm Thạch Khoáng", 2, 1, 30536, 1, 300, false, 0, false, MonPhoBan.KHOANG_TTT, null),
            C("Luyện Lô Thiết Khoáng", 2, 1, 30537, 1, 300, false, 0, false, MonPhoBan.KHOANG_LLT, null),
            C("Túi tiền", 2, 1, 30367, 1, 500, true, 0, false, MonPhoBan.TUI_TIEN, null),
            C("Thiết Tinh cấp 1", 2, 1, 30533, 1, 500, true, 0, false, TT1, null),
            C("Thiết Tinh cấp 2", 2, 1, 30534, 1, 550, true, 0, false, VanSuc.THIET_TINH_2, null),
            C("Thiết Tinh cấp 3", 2, 1, 30535, 1, 947, true, 0, false, TT3, null),
            C("Giày Vải Thô", 0, 154, 1, 1, 600, false, 0, false, null, "154_1"),
            C("Tinh Trí Bố Hài", 0, 154, 2, 1, 600, false, 0, false, null, "154_2"),
            C("Bố Chế Cao Đồng Ngoa", 0, 154, 3, 1, 600, false, 0, false, null, "154_3"),
            C("Chiến Hài Kim Chế ngũ hành", 0, 154, 4, 1, 50, false, 0, false, null, "154_4"),
            C("Chiến Hài Mộc Chế ngũ hành", 0, 154, 5, 1, 50, false, 0, false, null, "154_5"),
            C("Chiến Hài Thủy Chế ngũ hành", 0, 154, 6, 1, 50, false, 0, false, null, "154_6"),
            C("Chiến Hài Hỏa Chế ngũ hành", 0, 154, 7, 1, 50, false, 0, false, null, "154_7"),
            C("Chiến Hài Thổ Chế ngũ hành", 0, 154, 8, 1, 50, false, 0, false, null, "154_8"),
            C("Chiến Hài Âm Chế ngũ hành", 0, 154, 9, 1, 50, false, 0, false, null, "154_9"),
            C("Trường Hài Du Hiệp", 0, 154, 26, 1, 1, false, 0, true, null, "154_26"),
            C("Chiến Hài Thiết Huyết", 0, 154, 27, 1, 1, false, 0, true, null, "154_27"),
            C("Đạo Hài Vân Du", 0, 154, 28, 1, 1, false, 0, true, null, "154_28"),
        };

        /// <summary>Lá trả phí ải 4 (t_award.t_ib_award._t_ib_award_no_stage.t_ib_award), mỗi lá 1 Thiên Kiêu Lệnh, tổng trọng số 10000</summary>
        public static readonly VktCard[] PAID =
        {
            C("Cây Bát Nhã nhỏ", 2, 0, 504, 1, 600, false, 7, false, "hat_bo_de_binh_dan", null),
            C("Cây Bát Nhã", 2, 0, 398, 1, 600, false, 7, false, "hat_bo_de_vang", null),
            C("Cây Tứ Linh", 2, 1, 30269, 1, 600, false, 7, false, "hat_ho_lo", null),
            C("Bạch Câu Hoàn", 2, 1, 270, 1, 600, false, 7, false, Economy.PILL, null),
            C("Đại Bạch Câu hoàn", 2, 1, 1007, 1, 600, false, 7, false, Economy.PILL_DAI, null),
            C("Bạch Câu Tiên đơn", 2, 1, 1008, 1, 600, false, 7, false, MonPhoBan.BACH_CAU_TIEN, null),
            C("Đại Nhân sâm", 2, 0, 553, 1, 500, false, 7, false, Jx2Books.K_SAM_DAI, null),
            C("Huân chương anh hùng", 2, 1, 30499, 1, 1506, true, 0, false, VanSuc.HUAN_CHUONG, null),
            C("Huân chương anh hùng", 2, 1, 30499, 2, 500, true, 0, false, VanSuc.HUAN_CHUONG, null),
            C("Huân chương anh hùng", 2, 1, 30499, 4, 100, true, 0, false, VanSuc.HUAN_CHUONG, null),
            C("Huân chương anh hùng", 2, 1, 30499, 10, 123, true, 0, false, VanSuc.HUAN_CHUONG, null),
            C("Lôi Hổ Tinh Phách", 2, 1, 30614, 1, 300, false, 0, true, TrangBiBoCt.LHTP, null),
            C("Lôi Hổ Tinh Phách", 2, 1, 30614, 2, 200, false, 0, true, TrangBiBoCt.LHTP, null),
            C("Lôi Hổ Tinh Phách", 2, 1, 30614, 4, 50, false, 0, true, TrangBiBoCt.LHTP, null),
            C("Giày Vải Thô", 0, 154, 1, 1, 400, false, 0, false, null, "154_1"),
            C("Tinh Trí Bố Hài", 0, 154, 2, 1, 400, false, 0, false, null, "154_2"),
            C("Bố Chế Cao Đồng Ngoa", 0, 154, 3, 1, 306, false, 0, false, null, "154_3"),
            C("Chiến Hài Kim Chế ngũ hành", 0, 154, 4, 1, 100, false, 0, false, null, "154_4"),
            C("Chiến Hài Mộc Chế ngũ hành", 0, 154, 5, 1, 100, false, 0, false, null, "154_5"),
            C("Chiến Hài Thủy Chế ngũ hành", 0, 154, 6, 1, 100, false, 0, false, null, "154_6"),
            C("Chiến Hài Hỏa Chế ngũ hành", 0, 154, 7, 1, 100, false, 0, false, null, "154_7"),
            C("Chiến Hài Thổ Chế ngũ hành", 0, 154, 8, 1, 100, false, 0, false, null, "154_8"),
            C("Chiến Hài Âm Chế ngũ hành", 0, 154, 9, 1, 100, false, 0, false, null, "154_9"),
            C("Mảnh Thiên Môn", 2, 1, 30410, 2, 500, false, 0, false, MonPhoBan.MANH_THIEN_MON, null),
            C("Mảnh Thiên Môn", 2, 1, 30410, 4, 200, false, 0, false, MonPhoBan.MANH_THIEN_MON, null),
            C("Mảnh Thiên Môn", 2, 1, 30410, 20, 50, false, 0, false, MonPhoBan.MANH_THIEN_MON, null),
            C("Thiên Môn Kim Lệnh", 2, 1, 30370, 1, 10, false, 0, false, TrangBiBo.KIM, null),
            C("Trường Hài Du Hiệp", 0, 154, 26, 1, 30, false, 0, true, null, "154_26"),
            C("Chiến Hài Thiết Huyết", 0, 154, 27, 1, 30, false, 0, true, null, "154_27"),
            C("Đạo Hài Vân Du", 0, 154, 28, 1, 30, false, 0, true, null, "154_28"),
            C("Hoàng Kim Đại Hồng Bao (trống)", 2, 1, 538, 1, 500, false, 0, false, TrangBiBo.HB_TRONG, null),
            C("Bạch Kim Đại Hồng Bao (không)", 2, 1, 30228, 1, 65, false, 0, false, TrangBiBoCt.BKHB_TRONG, null),
        };

        /// <summary>Rương Bạc ải 1 tới 3 bản Thường (npc/box_yin.lua tAward), tổng trọng số 100000</summary>
        public static readonly VktCard[] YIN =
        {
            C("Cây Bát Nhã nhỏ", 2, 0, 504, 1, 6000, false, 7, false, "hat_bo_de_binh_dan", null),
            C("Cây Bát Nhã", 2, 0, 398, 1, 6000, false, 7, false, "hat_bo_de_vang", null),
            C("Cây Tứ Linh", 2, 1, 30269, 1, 6000, false, 7, false, "hat_ho_lo", null),
            C("Bạch Câu Hoàn", 2, 1, 270, 1, 6000, false, 7, false, Economy.PILL, null),
            C("Đại Bạch Câu hoàn", 2, 1, 1007, 1, 6000, false, 7, false, Economy.PILL_DAI, null),
            C("Bạch Câu Tiên đơn", 2, 1, 1008, 1, 6000, false, 7, false, MonPhoBan.BACH_CAU_TIEN, null),
            C("Đại Nhân sâm", 2, 0, 553, 1, 5000, false, 7, false, Jx2Books.K_SAM_DAI, null),
            C("Huân chương anh hùng", 2, 1, 30499, 1, 15060, true, 0, false, VanSuc.HUAN_CHUONG, null),
            C("Huân chương anh hùng", 2, 1, 30499, 2, 5000, true, 0, false, VanSuc.HUAN_CHUONG, null),
            C("Huân chương anh hùng", 2, 1, 30499, 4, 1000, true, 0, false, VanSuc.HUAN_CHUONG, null),
            C("Huân chương anh hùng", 2, 1, 30499, 10, 1230, true, 0, false, VanSuc.HUAN_CHUONG, null),
            C("Lôi Hổ Tinh Phách", 2, 1, 30614, 1, 3000, false, 0, true, TrangBiBoCt.LHTP, null),
            C("Lôi Hổ Tinh Phách", 2, 1, 30614, 2, 2000, false, 0, true, TrangBiBoCt.LHTP, null),
            C("Lôi Hổ Tinh Phách", 2, 1, 30614, 4, 500, false, 0, true, TrangBiBoCt.LHTP, null),
            C("Giày Vải Thô", 0, 154, 1, 1, 4000, false, 0, false, null, "154_1"),
            C("Tinh Trí Bố Hài", 0, 154, 2, 1, 4000, false, 0, false, null, "154_2"),
            C("Bố Chế Cao Đồng Ngoa", 0, 154, 3, 1, 3060, false, 0, false, null, "154_3"),
            C("Chiến Hài Kim Chế ngũ hành", 0, 154, 4, 1, 1000, false, 0, false, null, "154_4"),
            C("Chiến Hài Mộc Chế ngũ hành", 0, 154, 5, 1, 1000, false, 0, false, null, "154_5"),
            C("Chiến Hài Thủy Chế ngũ hành", 0, 154, 6, 1, 1000, false, 0, false, null, "154_6"),
            C("Chiến Hài Hỏa Chế ngũ hành", 0, 154, 7, 1, 1000, false, 0, false, null, "154_7"),
            C("Chiến Hài Thổ Chế ngũ hành", 0, 154, 8, 1, 1000, false, 0, false, null, "154_8"),
            C("Chiến Hài Âm Chế ngũ hành", 0, 154, 9, 1, 1000, false, 0, false, null, "154_9"),
            C("Mảnh Thiên Môn", 2, 1, 30410, 2, 5000, false, 0, false, MonPhoBan.MANH_THIEN_MON, null),
            C("Mảnh Thiên Môn", 2, 1, 30410, 4, 2000, false, 0, false, MonPhoBan.MANH_THIEN_MON, null),
            C("Mảnh Thiên Môn", 2, 1, 30410, 20, 500, false, 0, false, MonPhoBan.MANH_THIEN_MON, null),
            C("Thiên Môn Kim Lệnh", 2, 1, 30370, 1, 100, false, 0, true, TrangBiBo.KIM, null),
            C("Trường Hài Du Hiệp", 0, 154, 26, 1, 300, false, 0, true, null, "154_26"),
            C("Chiến Hài Thiết Huyết", 0, 154, 27, 1, 300, false, 0, true, null, "154_27"),
            C("Đạo Hài Vân Du", 0, 154, 28, 1, 300, false, 0, true, null, "154_28"),
            C("Hoàng Kim Đại Hồng Bao (trống)", 2, 1, 538, 1, 5000, false, 15, false, TrangBiBo.HB_TRONG, null),
            C("Bạch Kim Đại Hồng Bao (không)", 2, 1, 30228, 1, 650, false, 15, false, TrangBiBoCt.BKHB_TRONG, null),
        };

        /// <summary>Rương Đồng theo ải 1, 2, 3 (npc/box_tong.lua tClause1..3), mỗi bảng tổng trọng số 100; TONG[0] để trống cho chỉ số theo ải</summary>
        public static readonly VktCard[][] TONG =
        {
            new VktCard[0],
            new[]
            {
                C("Mảnh Tu Chân Yếu Quyết", 2, 1, 30315, 1, 10, true, 0, false, MonPhoBan.MANH_TU_CHAN, null),
                C("Thiết Tinh cấp 1", 2, 1, 30533, 1, 40, true, 0, false, TT1, null),
                C("Thiết Tinh cấp 2", 2, 1, 30534, 1, 30, true, 0, false, VanSuc.THIET_TINH_2, null),
                C("Thiết Tinh cấp 3", 2, 1, 30535, 1, 20, true, 0, false, TT3, null),
            },
            new[]
            {
                C("Tứ Linh Quy Nguyên Đơn", 2, 1, 30352, 1, 5, true, 0, false, null, null),
                C("Bồi Nguyên Đơn", 2, 1, 30351, 1, 10, true, 0, false, null, null),
                C("Mảnh Tu Chân Yếu Quyết", 2, 1, 30315, 1, 5, true, 0, false, MonPhoBan.MANH_TU_CHAN, null),
                C("Thiết Tinh cấp 1", 2, 1, 30533, 1, 20, true, 0, false, TT1, null),
                C("Thiết Tinh cấp 2", 2, 1, 30534, 1, 20, true, 0, false, VanSuc.THIET_TINH_2, null),
                C("Thiết Tinh cấp 3", 2, 1, 30535, 1, 10, true, 0, false, TT3, null),
                C("Giày Vải Thô", 0, 154, 1, 1, 15, false, 0, false, null, "154_1"),
                C("Tinh Trí Bố Hài", 0, 154, 2, 1, 15, false, 0, false, null, "154_2"),
            },
            new[]
            {
                C("Tứ Linh Quy Nguyên Đơn", 2, 1, 30352, 1, 5, true, 0, false, null, null),
                C("Bồi Nguyên Đơn", 2, 1, 30351, 1, 5, true, 0, false, null, null),
                C("Mảnh Tu Chân Yếu Quyết", 2, 1, 30315, 1, 5, true, 0, false, MonPhoBan.MANH_TU_CHAN, null),
                C("Thiết Tinh cấp 1", 2, 1, 30533, 1, 15, true, 0, false, TT1, null),
                C("Thiết Tinh cấp 2", 2, 1, 30534, 1, 15, true, 0, false, VanSuc.THIET_TINH_2, null),
                C("Thiết Tinh cấp 3", 2, 1, 30535, 1, 10, true, 0, false, TT3, null),
                C("Giày Vải Thô", 0, 154, 1, 1, 15, true, 0, false, null, "154_1"),
                C("Tinh Trí Bố Hài", 0, 154, 2, 1, 15, false, 0, false, null, "154_2"),
                C("Bố Chế Cao Đồng Ngoa", 0, 154, 3, 1, 15, false, 0, false, null, "154_3"),
            },
        };

        /// <summary>Tổng trọng số của một bảng</summary>
        public static double Total(VktCard[] t) { double s = 0; foreach (var x in t) s += x.W; return s; }
    }
}
