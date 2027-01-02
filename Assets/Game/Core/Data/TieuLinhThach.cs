// Phúc Lợi, mục Tiêu Linh Thạch (docs/thiet-ke/phuc-loi.md mục 8; chủ dự án chốt 29/12/2026): linh thạch thường tiêu ở Ngự Các cộng vào
// bộ đếm ngày và bộ đếm tháng, đủ mốc thì bấm nhận thưởng. Chỉ là dữ liệu: mốc, thưởng, hai nhóm thú cưỡi hiếm. Lệnh và bộ đếm ở
// Sim/Game.TieuLinhThach.cs, trạng thái ở Char.Tlt (save bản 29). Đổi số thì sửa ở đây và ở phuc-loi.md, TieuLinhThachTests kiểm từng số.
using LacKiem.Core;

namespace LacKiem.Data
{
    /// <summary>
    /// Thưởng một mốc tiêu: số linh thạch cần, kinh nghiệm theo cấp và kinh nghiệm tối thiểu, linh thạch khóa, các món hàng (id, số lượng,
    /// mọi món là bản khóa), và nhóm thú cưỡi hiếm chọn một con (null là mốc không có thú)
    /// </summary>
    public sealed class TltGift
    {
        public double At, XpPerLvl, XpMin, LsK;
        /// <summary>Hệ số nhân cả phần kinh nghiệm của mốc (chủ dự án 01/01/2027: mốc ngày từ 500, mốc tháng từ 1.000 nhân 2)</summary>
        public double XpK = 1;
        /// <summary>Hộp nguyên liệu sự kiện (Hộp Hên Xui, không khóa, nhận đúng số như Năng động; chủ dự án chốt 01/01/2027)</summary>
        public double Boxes;
        /// <summary>Điểm Phong Hoa của Tủ áo (c.Mats[TrangSuc.K_PTS], chủ dự án gọi "điểm hào hoa"; mốc tháng 150, 300 vạn, 02/01/2027)</summary>
        public double Ph;
        /// <summary>Tinh thiết cộng thẳng vào c.Iron (mốc tháng 15, 30, 90 vạn; chủ dự án 02/01/2027)</summary>
        public double Iron;
        public (string Id, double N)[] Goods;
        public string[] Mounts;
        /// <summary>Tên nhóm thú hiện trên bảng ("Kỳ Thú", "Thần Thú")</summary>
        public string Group;
    }

    public static class TieuLinhThach
    {
        /// <summary>Mở từ cấp này, cùng Năng động (hạt giống trồng từ cấp 10) [Đ]; dưới cấp này không đếm</summary>
        public const double OPEN_LVL = 10;
        /// <summary>Trạng thái một mốc: chưa đủ, đủ chờ nhận, đã nhận (cùng số với NangDong)</summary>
        public const int LOCKED = 0, READY = 1, CLAIMED = 2;
        /// <summary>
        /// Kinh nghiệm tối thiểu mỗi mốc ngày, mỗi mốc tháng; hệ số × cấp thấp hơn thì lấy số này, rồi nhân Welfare.XpLvlMul. Chủ dự án chốt
        /// 29/12/2026 (khoảng 12:55): kinh nghiệm thiết kế thấp quá, mốc ngày nhân 15 (50.000 thành 750.000), mốc tháng nhân 10 (100.000 thành
        /// 1.000.000), cả hệ số theo cấp lẫn mức tối thiểu
        /// </summary>
        public const double DAY_XP_MIN = 750000, MONTH_XP_MIN = 1000000;
        /// <summary>Có đủ mọi con của nhóm thì mốc thú trao bấy nhiêu Mảnh Thú Cưỡi (bản khóa) thay cho thú</summary>
        public const double SHARDS = 1000;

        /// <summary>Tên món dùng trong bảng thưởng</summary>
        const string BD = Welfare.SEED_NHO, HL = Welfare.SEED_TRUNG, BV = NangDong.SEED_LON, TC = Jx2Books.K_TU_CHAN, TKL = ThuongHai.TKL,
            TTL = ThongThien.TTL, QCD = LatVat.QC_DAI, QCH = LatVat.QC_HH, KIM = TrangBiBo.KIM, CANG = TrangBiBo.CANG, NSV = MonPhoBan.NHAN_SAM_VO;
        static (string, double)[] G(params (string, double)[] a) => a;

        /// <summary>
        /// Kỳ Thú, mốc tháng 20.000: tám con mèo mị lực 1.000 và ba đài sen màu mị lực 2.500 (thiết kế mục 3.4). Mèo 10 (ma232) thiếu texture,
        /// bốn con mèo mang tên tạm không đưa vào
        /// </summary>
        public static readonly string[] KY_THU = { "ma223", "ma224", "ma225", "ma226", "ma227", "ma230", "ma231", "ma234", "ma30057", "ma30058", "ma30059" };
        /// <summary>
        /// Thần Thú, mốc tháng 50.000: Hoa sen, Long Mã, Huyền Lân, Tơ Vàng Ánh Bạc, Kim Ngọc Tường Nhuệ Tiên Hạc, Cửu Vĩ Tuyết Hồ. Huyền Lân,
        /// Tơ Vàng Ánh Bạc và Cửu Vĩ Tuyết Hồ cưỡi thì không ra chiêu (MountDef.NoSkill)
        /// </summary>
        public static readonly string[] THAN_THU = { "ma30051", "ma30056", "ma215", "ma210", "ma195", "ma163" };

        /// <summary>
        /// Tiểu Ngộ Đạo Đan, Đại Ngộ Đạo Đan ở mốc tháng 20.000, 50.000 (chủ dự án chốt khoảng 14:15 ngày 29/12/2026): đan Tiểu Thế Giới lấy ra túi,
        /// khóa túi TheLuc.BagId ở phẩm Cực phẩm vì lò chỉ ra Ngộ Đạo Đan ở phẩm này. Dùng theo luật và trần sẵn có của Ngộ Đạo Đan (Game.TlUse)
        /// </summary>
        public static readonly string TNDD = TheLuc.BagId("tieu_ngo_dao_dan", TheLuc.QUALS.Length - 1), DNDD = TheLuc.BagId("dai_ngo_dao_dan", TheLuc.QUALS.Length - 1);
        /// <summary>Thiên Ngộ Đạo Đan (đan 3 tiềm năng) ở mốc tháng 15 vạn, 30 vạn, 90 vạn (chủ dự án chốt 02/01/2027): cùng khóa túi Cực phẩm như TNDD</summary>
        public static readonly string TGDD = TheLuc.BagId(TheLuc.NGO_THIEN, TheLuc.QUALS.Length - 1);

        /// <summary>
        /// Tám mốc ngày, làm mới 00:00 GMT+7. Bảng của thiết kế nhân số món và linh thạch khóa lên khoảng 1,5 lần (chủ dự án chốt hoàn lại cao),
        /// món một chiếc làm tròn xen kẽ lên, xuống để cả thang giữ khoảng 1,5 lần; kinh nghiệm nhân 15 so với bảng. Chủ dự án chốt lại món của
        /// mốc 1.000, 2.000, 5.000 khoảng 14:15 ngày 29/12/2026, linh thạch khóa và kinh nghiệm giữ nguyên. Ngày 01/01/2027: kinh nghiệm các mốc
        /// từ 500 nhân 2 (XpK), mốc 5.000 thêm 50 Thái Dịch Hỗn Nguyên Công Đồ; cùng ngày thêm hộp sự kiện 10, 20, 100, 200, 300, 500. Ngày
        /// 02/01/2027 thêm mốc 1 vạn (kinh nghiệm gấp đôi mốc 5.000) và 3 vạn (gấp đôi mốc 1 vạn), nối cuối bảng để bit đã nhận trong save giữ nghĩa
        /// </summary>
        public static readonly TltGift[] DAY =
        {
            new TltGift { At = 50, XpPerLvl = 4500, XpMin = DAY_XP_MIN, LsK = 75, Boxes = 10, Goods = G((BD, 3)) },
            new TltGift { At = 100, XpPerLvl = 7500, XpMin = DAY_XP_MIN, LsK = 75, Boxes = 20, Goods = G((HL, 3)) },
            new TltGift { At = 500, XpPerLvl = 15000, XpMin = DAY_XP_MIN, XpK = 2, LsK = 300, Boxes = 100, Goods = G((TKL, 2), (TC, 1)) },
            new TltGift { At = 1000, XpPerLvl = 22500, XpMin = DAY_XP_MIN, XpK = 2, LsK = 300, Boxes = 200, Goods = G((TKL, 5), (TTL, 5), (BV, 2)) },
            new TltGift { At = 2000, XpPerLvl = 37500, XpMin = DAY_XP_MIN, XpK = 2, LsK = 300, Boxes = 300, Goods = G((QCD, 2), (TKL, 5), (TTL, 5)) },
            new TltGift { At = 5000, XpPerLvl = 60000, XpMin = DAY_XP_MIN, XpK = 2, LsK = 450, Boxes = 500, Goods = G((QCH, 2), (ThaiDich.DO, 50)) },
            // Chủ dự án 03/01/2027 bổ sung bốn mốc vạn: 1 vạn thêm 1 Nhân Sâm (Vô); 3 vạn thêm 1 Nhân Sâm (Vô), 1 Tiểu Ngộ Đạo Đan; 5 vạn thêm 1 Nhân
            // Sâm (Vô), 1 Đại Ngộ Đạo Đan; 10 vạn thêm 2 Nhân Sâm (Vô), 1 Túi Uẩn Linh tự chọn cấp 7
            new TltGift { At = 10000, XpPerLvl = 60000, XpMin = DAY_XP_MIN, XpK = 4, Boxes = 500, Goods = G((ThaiDich.DO, 100), (NSV, 1)) },
            new TltGift { At = 30000, XpPerLvl = 60000, XpMin = DAY_XP_MIN, XpK = 8, Boxes = 500, Goods = G((ThaiDich.DO, 200), (NSV, 2), (TNDD, 1)) },
            // Chủ dự án 02/01/2027: 5 vạn, 10 vạn chỉ có hộp và món (Nhân Sâm (Vô) mỗi viên 1 tỉ kinh nghiệm), không kèm kinh nghiệm theo cấp
            new TltGift { At = 50000, Boxes = 500, Goods = G((NSV, 2), (DNDD, 1)) },
            new TltGift { At = 100000, Boxes = 500, Goods = G((NSV, 4), (ThoiTrang.UlTc(7), 1)) },
        };

        /// <summary>
        /// Mười một mốc tháng, làm mới 00:00 ngày 1 GMT+7. Năm mốc đầu nhân 1,5 như mốc ngày; kinh nghiệm nhân 10 so với bảng. Ba mốc 10.000, 20.000,
        /// 50.000 theo bảng chủ dự án chốt khoảng 14:15 ngày 29/12/2026: thêm linh thạch khóa, Thiên Cang Lệnh, Ngộ Đạo Đan, thú cưỡi giữ một con.
        /// Ngày 01/01/2027: kinh nghiệm các mốc từ 1.000 nhân 2 (XpK); cùng ngày thêm hộp sự kiện 20, 40, 50, 200, 500, 700 từ mốc 1.000. Ngày
        /// 02/01/2027 thêm mốc 15 vạn, 30 vạn, 90 vạn chỉ có món (Nhân Sâm (Vô), Thiên Ngộ Đạo Đan, Túi Uẩn Linh tự chọn), nối cuối bảng như mốc ngày
        /// </summary>
        public static readonly TltGift[] MONTH =
        {
            new TltGift { At = 100, XpPerLvl = 10000, XpMin = MONTH_XP_MIN, LsK = 150, Goods = G((BD, 5)) },
            new TltGift { At = 500, XpPerLvl = 20000, XpMin = MONTH_XP_MIN, LsK = 450, Goods = G((TC, 1), (HL, 5)) },
            new TltGift { At = 1000, XpPerLvl = 30000, XpMin = MONTH_XP_MIN, XpK = 2, LsK = 450, Boxes = 20, Goods = G((TKL, 2)) },
            new TltGift { At = 2000, XpPerLvl = 50000, XpMin = MONTH_XP_MIN, XpK = 2, Boxes = 40, Goods = G((TC, 3), (TTL, 1), (BV, 3)) },
            new TltGift { At = 5000, XpPerLvl = 80000, XpMin = MONTH_XP_MIN, XpK = 2, LsK = 750, Boxes = 50, Goods = G((QCD, 3), (TKL, 3), (TTL, 3)) },
            new TltGift { At = 10000, XpPerLvl = 120000, XpMin = MONTH_XP_MIN, XpK = 2, LsK = 1000, Boxes = 200, Goods = G((KIM, 1), (QCD, 2), (TKL, 5), (TTL, 5)) },
            new TltGift { At = 20000, XpPerLvl = 200000, XpMin = MONTH_XP_MIN, XpK = 2, LsK = 2000, Boxes = 500, Goods = G((CANG, 1), (QCH, 1), (QCD, 2), (TNDD, 1)), Mounts = KY_THU, Group = "Kỳ Thú" },
            new TltGift { At = 50000, XpPerLvl = 300000, XpMin = MONTH_XP_MIN, XpK = 2, LsK = 5000, Boxes = 700, Goods = G((CANG, 1), (QCH, 1), (QCD, 2), (DNDD, 1)), Mounts = THAN_THU, Group = "Thần Thú" },
            // Chủ dự án 02/01/2027 bổ sung cho năm mốc từ 15 vạn: thêm Nhân Sâm (Vô) 2, 3, 3, 4, 5 và 50 Phiếu Đổi Ngoại Trang mỗi mốc; 15 vạn thêm
            // Túi Uẩn Linh tự chọn cấp 6 ("Uẩn Linh 6"), 500 hộp, 15.000 tinh thiết; 30 vạn thêm 500 hộp, 30.000 tinh thiết; 90 vạn thêm 90.000 tinh thiết
            new TltGift { At = 150000, Boxes = 500, Iron = 15000, Goods = G((NSV, 7), (KIM, 1), (CANG, 1), (TGDD, 1), (ThoiTrang.UlTc(6), 1), (PhongHoa.PHIEU, 50)) },
            new TltGift { At = 300000, Boxes = 500, Iron = 30000, Goods = G((NSV, 13), (TGDD, 2), (ThoiTrang.UlTc(6), 1), (PhongHoa.PHIEU, 50)) },
            new TltGift { At = 900000, Iron = 90000, Goods = G((NSV, 18), (TGDD, 3), (ThoiTrang.UlTc(7), 1), (PhongHoa.PHIEU, 50)) },
            // Chủ dự án 02/01/2027: 150 vạn, 300 vạn; "điểm hào hoa" là điểm Phong Hoa, "bao Linh thạch 8" là Túi Linh thạch tự chọn cấp 8
            new TltGift { At = 1500000, Boxes = 500, Ph = 500, Goods = G((NSV, 19), (CANG, 1), (KIM, 1), (PhongHoa.PHIEU, 100), (TGDD, 1)) },
            new TltGift { At = 3000000, Boxes = 500, Ph = 500, Goods = G((NSV, 20), (CANG, 1), (KIM, 1), (PhongHoa.PHIEU, 130), (TGDD, 2), (BatQuai.TC8, 1)) },
        };

        /// <summary>Danh sách mốc tháng hay mốc ngày</summary>
        public static TltGift[] Of(bool month) => month ? MONTH : DAY;
        /// <summary>Số mốc dạng ngắn cho huy hiệu: từ 10.000 viết "1 vạn", "2 vạn", "5 vạn" cho vừa huy hiệu</summary>
        public static string Short(double at) => at >= 10000 && at % 10000 == 0 ? Js.Num(at / 10000) + " vạn" : Js.Grp(at);
    }
}
