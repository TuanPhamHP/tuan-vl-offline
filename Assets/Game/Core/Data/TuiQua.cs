// Túi Quà Võ Lâm 2/1/50016 (docs/thiet-ke/thoi-trang.md mục 15.6; chủ dự án chốt 26/12/2026 bản giữ nhịp). Nguồn server:
// ksgvn/item/item_tuiqua_volam.lua (mở túi), ksgvn/libs/lib_award.lua KsgAward:TuiQua (nhận túi, trần ngày, xóa khi sang tháng),
// ksgvn/define/define_item.lua (TUIQUA_DAILY_MAX, TUIQUA_WEEKEND_LIMIT_RATE), ksgvn/autoexec/ksg_system_listener.lua (số túi mỗi hoạt động).
// Mỗi túi rút MỘT lần trên cả bảng như KsgAward:GiveByRandom (nRate là phần trăm trên 100): 60% điểm Phong Hoa, 21,222% một món, phần
// còn lại không có gì. Món game chưa có bị bỏ, phần trọng số của chúng chia lại cho các món giữ lại theo tỉ lệ để phần "một món" vẫn là
// 21,222% [Đ]. 5 triệu kinh nghiệm mỗi túi của server đổi thành XP_PER_LVL × cấp [Đ]. Luật chạy ở Sim/Game.TuiQua.cs.
namespace LacKiem.Data
{
    /// <summary>Một món của bảng Túi Quà Võ Lâm: id món hàng của game, nRate của server (phần trăm), số lượng, mật tịch ngẫu nhiên, mức báo toàn server</summary>
    public sealed class TqItem
    {
        /// <summary>Id món hàng (c.Mats); null với dòng mật tịch ngẫu nhiên</summary>
        public string Id;
        /// <summary>nRate của server, phần trăm trên 100 (chưa chia lại)</summary>
        public double W;
        /// <summary>nStack của server</summary>
        public double N = 1;
        /// <summary>Dòng mật tịch ngẫu nhiên 0/107/51–66 (Game.GainBook); cần bảng Mật Tịch JX2 đã nạp</summary>
        public bool Book;
        /// <summary>Báo toàn server (nQuality): 0 không, 1 szQuality, 2 szHighQuality, 3 szHighestQuality</summary>
        public int News;
        /// <summary>Mã món JX2 (genre/detail/particular), chỉ để đối chiếu</summary>
        public string Jx2;
    }

    public static class TuiQua
    {
        /// <summary>Id món hàng của túi (không khóa: KsgAward:TuiQua không đặt nStatus)</summary>
        public const string ID = "tui_qua_vo_lam";
        /// <summary>Khóa c.Mats: tháng của túi đang giữ (năm × 12 + tháng, TASKID_TUIQUA_VOLAM_VERSION), ngày GMT+7 và số túi đã nhận hôm nay (TASKID_TUIQUA_VOLAM_NUM)</summary>
        public const string K_THANG = "tq_thang", K_NGAY = "tq_ngay", K_NHAN = "tq_nhan";

        /* ---------- Nhận túi (KsgAward:TuiQua) ---------- */
        /// <summary>
        /// Trần túi nhận qua hoạt động mỗi ngày, thứ Bảy, Chủ nhật nhân WEEKEND_RATE (TUIQUA_WEEKEND_LIMIT_RATE) [S]. Server để 100
        /// (TUIQUA_DAILY_MAX); chủ dự án chốt 30/12/2026 nâng lên 125, cuối tuần 250, cùng lúc thêm các nguồn của game bên dưới
        /// </summary>
        public const double DAILY_MAX = 125, WEEKEND_RATE = 2;
        /// <summary>Số túi theo hoạt động (ksg_system_listener.lua) [S]: online 60 phút trong ngày 5; hạ boss thế giới (người ra đòn cuối) 50; mở Đại Chiến Bảo Hạp 10; mở Rương Vàng Đại Chiến 20</summary>
        public const double ONLINE_MIN = 60, ONLINE_N = 5, WB_KILL_N = 50, WB_SMALL_N = 10, WB_BIG_N = 20;
        /// <summary>
        /// Nguồn riêng của game (chủ dự án chốt 30/12/2026): mỗi lá thư của Dã Tẩu THU_N, mỗi việc sư môn SECT_N, mỗi lệnh truy nã lớn (bội của
        /// Economy.BOUNTY_BIG) BOUNTY_BIG_N; chiến trường Nhạn Môn Quan theo lượt vào trận trong ngày, CT_N[i] ở lượt thứ i + 1 (chủ dự án
        /// 01/01/2027: ba lượt bằng nhau 15, trước 15, 15, 10). Mốc Năng động ngày ở NdGift.Tq (Data/NangDong.cs). Mọi nguồn đều qua trần ngày
        /// </summary>
        public const double THU_N = 1, SECT_N = 1, BOUNTY_BIG_N = 3;
        public static readonly double[] CT_N = { 15, 15, 15 };

        /// <summary>Trần túi của ngày chứa mốc epochMs (GMT+7): DAILY_MAX, cuối tuần gấp WEEKEND_RATE</summary>
        public static double Limit(double epochMs)
        {
            int wd = GiangHo.WeekdayOf(epochMs);
            return wd == 6 || wd == 0 ? DAILY_MAX * WEEKEND_RATE : DAILY_MAX;
        }

        /* ---------- Mở túi (item_tuiqua_volam.lua) ---------- */
        /// <summary>Điểm Phong Hoa và nRate của sáu dòng đầu bảng [S]; trung bình 1,2 điểm mỗi túi</summary>
        public static readonly double[] PH_N = { 1, 2, 3, 4, 5, 10 }, PH_W = { 30, 15, 8, 4, 2, 1 };
        /// <summary>Tổng nRate các dòng món của server (41 dòng thường cộng 6 dòng VIP luôn ghép vào bảng, gf_MergeTable): 21,222</summary>
        public const double ITEM_TOTAL = 21.222;
        /// <summary>Thang nRate: phần trăm trên 100 (KsgAward:GiveByRandom rút trong 1..10.000.000, mỗi dòng floor(nRate × 10^7 / 100))</summary>
        public const double TOTAL = 100;
        /// <summary>Mật tịch ngẫu nhiên 0/107/random(51, 66) [S]</summary>
        public const int BOOK_MIN = 51, BOOK_MAX = 66;

        /// <summary>
        /// Món giữ lại (game đã có), nRate của server. Mảnh Kim Xà cấp 6, 7 của server là random ba ô (giày, huy chương, phi phong) nên mỗi loại mảnh
        /// một dòng một phần ba nRate. Cây Tứ Linh là hạt Hồ Lô Hên Xui như bảng thưởng phó bản (MonPhoBan.SEED_OF). Hạn 7 ngày
        /// của server (Bàn Long bích, Định Hồn, Tu Chân Yếu Quyết, Cây Tứ Linh, Thiên Thạch linh thạch) không giữ vì game không có món có hạn [Đ]
        /// </summary>
        public static readonly TqItem[] ITEMS =
        {
            new TqItem { Id = "mat_tich_tieu_dao", W = 0.005, News = 1, Jx2 = "0/112/224" },
            new TqItem { Id = "lang_ba_vi_bo", W = 0.05, Jx2 = "0/112/78" },
            new TqItem { Id = WeaponKf.BAN_LONG, W = 0.25, Jx2 = "2/1/1000" },
            new TqItem { Id = VanSuc.HAO_HIEP, W = 0.5, Jx2 = "2/95/2084" },
            new TqItem { Id = "dong_te_chi_nguyen", W = 0.05, Jx2 = "2/1/30913" },
            // Mảnh Thú Cưỡi: món thật từ lô lặt vặt nhóm B (LatVat.MANH_NGUA), trước nằm ở DROPPED; server xếp ngay sau Đồng Tế Chi Nguyện
            new TqItem { Id = LatVat.MANH_NGUA, W = 1, Jx2 = "2/1/31386" },
            new TqItem { Id = MonPhoBan.MANH_GIAY6, W = 0.1 / 3, N = 3, Jx2 = "2/1/31383" },
            new TqItem { Id = MonPhoBan.MANH_HC6, W = 0.1 / 3, N = 3, Jx2 = "2/1/31384" },
            new TqItem { Id = MonPhoBan.MANH_PP6, W = 0.1 / 3, N = 3, Jx2 = "2/1/31385" },
            new TqItem { Id = TrangBiBoCt.DINH_HON, W = 0.05, Jx2 = "2/1/1067" },
            new TqItem { Id = Jx2Books.K_TU_CHAN, W = 0.5, Jx2 = "2/0/554" },
            new TqItem { Id = "hat_ho_lo", W = 0.5, Jx2 = "2/1/30269" },
            new TqItem { Id = MonPhoBan.TUI_TIEN, W = 1, Jx2 = "2/1/30367" },
            new TqItem { Id = TrangBiBoCt.TTTT, W = 0.5, Jx2 = "2/1/1009" },
            new TqItem { Id = MonPhoBan.TT_LINH_THACH, W = 0.1, Jx2 = "2/1/1068" },
            // Võ Lâm Bảo Điển (Data/MonDe.cs, mon-chua-co.md mục 15; hạn 30 ngày của server bỏ), trước nằm ở DROPPED
            new TqItem { Id = MonDe.BAO_DIEN, W = 0.01, Jx2 = "2/1/3206" },
            new TqItem { Id = VanSuc.DH_HUYEN_THIET, W = 1, Jx2 = "2/1/31118" },
            new TqItem { Id = VanSuc.DH_HO_PHACH, W = 1, Jx2 = "2/1/31119" },
            new TqItem { Id = VanSuc.DH_HUYEN_TINH, W = 1, Jx2 = "2/1/31120" },
            new TqItem { Id = VanSuc.DH_MA_NAO, W = 1, Jx2 = "2/1/31121" },
            new TqItem { Id = VanKiemTrungCards.TT1, W = 2, Jx2 = "2/1/30533" },
            new TqItem { Id = VanSuc.THIET_TINH_2, W = 0.5, Jx2 = "2/1/30534" },
            new TqItem { Id = VanKiemTrungCards.TT3, W = 0.2, Jx2 = "2/1/30535" },
            // Tẩy Tâm Thạch, Luyện Lô Thiết cấp 1 tới 3: món thật từ Kim Xà vòng 3 (MonPhoBan.Ttt, Llt), trước nằm ở DROPPED
            new TqItem { Id = "tay_tam_thach_1", W = 2, Jx2 = "2/1/30521" }, new TqItem { Id = "tay_tam_thach_2", W = 0.5, Jx2 = "2/1/30522" },
            new TqItem { Id = "tay_tam_thach_3", W = 0.1, Jx2 = "2/1/30523" },
            new TqItem { Id = "luyen_lo_thiet_1", W = 2, Jx2 = "2/1/30527" }, new TqItem { Id = "luyen_lo_thiet_2", W = 0.5, Jx2 = "2/1/30528" },
            new TqItem { Id = "luyen_lo_thiet_3", W = 0.1, Jx2 = "2/1/30529" },
            // Đại Định Hồn: món thật từ Kim Xà vòng 4 (MonPhoBan.DAI_DINH_HON), trước nằm ở DROPPED
            new TqItem { Id = "dai_dinh_hon", W = 0.001, Jx2 = "2/1/1113" },
            // Cường Hóa Quyển 12 tới 15: món thật từ cửa hàng Chìa Khóa Vàng (Data/ChiaVang.cs), trước nằm ở DROPPED; server xếp ngay trước Túi Đá Quý
            new TqItem { Id = ChiaVang.Q12, W = 0.1, Jx2 = "2/1/30424" }, new TqItem { Id = ChiaVang.Q13, W = 0.1, Jx2 = "2/1/30425" },
            new TqItem { Id = ChiaVang.Q14, W = 0.1, Jx2 = "2/1/30426" }, new TqItem { Id = ChiaVang.Q15, W = 0.1, Jx2 = "2/1/30427" },
            // Túi Đá Quý cấp 1 tới 3: món thật từ Đá quý (Data/Gem.cs), trước nằm ở DROPPED
            new TqItem { Id = "tui_da_quy_1", W = 2, Jx2 = "2/1/30998" }, new TqItem { Id = "tui_da_quy_2", W = 0.5, Jx2 = "2/1/30999" },
            new TqItem { Id = "tui_da_quy_3", W = 0.1, Jx2 = "2/1/31000" },
            // Ma Đao Thạch cấp 1 tới 3: món thật từ vòng mài vũ khí (MonPhoBan.MDT), trước nằm ở DROPPED; server xếp ngay sau Túi Đá Quý
            new TqItem { Id = MonPhoBan.MDT_1, W = 1, Jx2 = "2/1/30428" }, new TqItem { Id = MonPhoBan.MDT_2, W = 0.5, Jx2 = "2/1/30429" },
            new TqItem { Id = MonPhoBan.MDT_3, W = 0.05, Jx2 = "2/1/30430" },
            new TqItem { Book = true, W = 0.05, Jx2 = "0/107/51-66" },
            // Món chưa có lô 5 (docs/thiet-ke/mon-chua-co.md): Rương Trấn Phái (szQuality), Túi Đá Quý Cấp 7 (szHighestQuality)
            new TqItem { Id = MonPhoBan.RUONG_TRAN_PHAI, W = 0.005, News = 1, Jx2 = "2/1/50027" },
            new TqItem { Id = "tui_da_quy_7", W = 0.005, News = 3, Jx2 = "2/1/31505" },
            // Ba dòng VIP (tbVipAward) server ghép vào bảng cho mọi người
            new TqItem { Id = TrangBiBo.KIM, W = 0.01, News = 3, Jx2 = "2/1/30370" },
            new TqItem { Id = TrangBiBo.CANG, W = 0.01, News = 3, Jx2 = "2/95/204" },
            new TqItem { Id = MonPhoBan.MANH_GIAY7, W = 0.05 / 3, N = 3, News = 2, Jx2 = "2/1/31397" },
            new TqItem { Id = MonPhoBan.MANH_HC7, W = 0.05 / 3, N = 3, News = 2, Jx2 = "2/1/31398" },
            new TqItem { Id = MonPhoBan.MANH_PP7, W = 0.05 / 3, N = 3, News = 2, Jx2 = "2/1/31399" },
        };

        /// <summary>Món của bảng server game chưa có, bị bỏ (tên theo other.txt, nRate của server); tổng 0,026 (cộng ITEMS ra ITEM_TOTAL)</summary>
        public static readonly (string Name, double W)[] DROPPED =
        {
            ("Hồi Tiên Đơn", 0.02),
            ("Cổ Phổ-Túi Tàn Quyển", 0.001), ("Túi Sách Kỹ Năng Thú Nuôi Cấp 6", 0.005),
        };

        /// <summary>
        /// Kinh nghiệm mỗi túi thay 5.000.000 của server [Đ]: XP_PER_LVL × cấp (chủ dự án chốt 500 ngày 26/12/2026, bản đầu đề xuất 20).
        /// Nguồn thật mỗi ngày 5 túi (online), cấp 79 trở lên thêm tới 30 túi hộp boss thế giới, cộng 50 khi tự tay hạ boss
        /// </summary>
        public const double XP_PER_LVL = 500;
        /// <summary>Không cộng được kinh nghiệm (cấp tối đa): 50% 10 danh vọng, 50% 10 điểm sư môn (tbAdditionAward khi CanModifyExp ≠ 1) [S]</summary>
        public const double FULL_FAME = 10, FULL_SUMON = 10, FULL_FAME_P = 0.5;
        /// <summary>Số túi mở tối đa trong một lần "Mở hết"</summary>
        public const int OPEN_ALL = 100;

        /// <summary>Kinh nghiệm một túi ở cấp lvl; cấp tối đa thì 0</summary>
        public static double Xp(double lvl) => lvl >= World.LEVEL_MAX ? 0 : XP_PER_LVL * lvl;

        /// <summary>Tổng nRate của các món dùng được (books: bảng Mật Tịch JX2 đã nạp, không thì bỏ dòng mật tịch ngẫu nhiên)</summary>
        public static double KeptW(bool books)
        {
            double s = 0; foreach (var e in ITEMS) if (books || !e.Book) s += e.W;
            return s;
        }

        /// <summary>
        /// Rút một túi, r trong [0, 1): trả số điểm Phong Hoa (ph &gt; 0), hay một món (item), hay cả hai rỗng (không có gì). Sáu dòng Phong Hoa
        /// giữ nRate server; món dùng được nhân ITEM_TOTAL / KeptW để phần món vẫn là ITEM_TOTAL phần trăm
        /// </summary>
        public static (double Ph, TqItem Item) Roll(double r, bool books)
        {
            double x = r * TOTAL;
            for (int i = 0; i < PH_W.Length; i++) { x -= PH_W[i]; if (x < 0) return (PH_N[i], null); }
            double k = ITEM_TOTAL / KeptW(books);
            foreach (var e in ITEMS) { if (e.Book && !books) continue; x -= e.W * k; if (x < 0) return (0, e); }
            return (0, null);
        }

        /// <summary>Xác suất một dòng món sau khi chia lại (phần trăm)</summary>
        public static double Pct(TqItem e, bool books) => e.Book && !books ? 0 : e.W * ITEM_TOTAL / KeptW(books);

        /* ---------- Chữ của server ---------- */
        public const string EXPIRED = "Túi quà này đã hết hạn. Không thể sử dụng.";
        /// <summary>Lời báo sau khi nhận túi (KsgAward:TuiQua): {0} còn nhận được, {1} trần hôm nay</summary>
        public const string LEFT = "Hôm nay còn có thể nhận {0}/{1} Túi Quà Võ Lâm";
        /// <summary>Báo toàn server khi mở được món quý (szQuality, szHighQuality, szHighestQuality): {0} tên, {1} số lượng, {2} tên món</summary>
        public static readonly string[] NEWS =
        {
            null,
            "{0} mở Túi Quà Võ Lâm nhận được {1} {2}, thật may mắn",
            "{0} mở Túi Quà Võ Lâm bất ngờ phát hiện ra {1} {2}. Quả là hồng vận đương đầu!",
            "{0} cầm {1} {2} từ Túi Quà Võ Lâm chậm rãi cất vào túi, giang hồ ai nấy đều ghen tị!",
        };

        /// <summary>Thẻ món (other.txt dòng của 2/1/50016): tên, lời dẫn của server bỏ câu thân phận Đại Hiệp (game không có tài khoản VIP) [Đ], tranh 布包3a0 ô 150 của gen_goods.py</summary>
        public static readonly System.Collections.Generic.Dictionary<string, GoodsLook> LOOKS = new System.Collections.Generic.Dictionary<string, GoodsLook>
        {
            [ID] = new GoodsLook
            {
                Name = "Túi Quà Võ Lâm", Kind = "Thần bí", Art = "jx2goods:150", Quality = 2,
                Desc = "Vào ngày cuối cùng của tháng túi quà này sẽ hết hạn, hãy chú ý sử dụng. Túi quà thần bí, bên trong dường như chứa rất nhiều kỳ vật của Võ Lâm. Chuột phải sử dụng, nhận được phần thưởng thần bí.",
            },
        };
    }
}
