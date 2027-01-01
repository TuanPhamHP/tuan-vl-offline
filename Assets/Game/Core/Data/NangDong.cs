// Phúc Lợi, mục Năng động (docs/thiet-ke/phuc-loi.md mục 4; chủ dự án duyệt ở trang "Duyệt Năng động Phúc Lợi" ngày 24/12/2026): mỗi
// ngày 15 việc cho điểm năng động, mốc ngày và mốc tuần bấm nhận thưởng; điểm tuần cộng dồn điểm ngày. Chỉ là dữ liệu: việc, mốc,
// thưởng, ruột hai rương. Lệnh và bộ đếm ở Sim/Game.NangDong.cs. Đổi số thì sửa ở đây và ở phuc-loi.md, NangDongTests kiểm đúng từng số.
using System;

namespace LacKiem.Data
{
    /// <summary>Một việc năng động: id (khóa bộ đếm), tên hiện trên bảng, mục tiêu, điểm khi xong; NeedSect là phải vào phái mới làm được</summary>
    public sealed class NdTask
    {
        public string Id, Name;
        public double Need, Pts;
        public bool NeedSect;
    }

    /// <summary>
    /// Thưởng một mốc: điểm cần, kinh nghiệm theo cấp và kinh nghiệm tối thiểu, linh thạch khóa, linh thạch, nguyên khí, danh vọng, điểm
    /// sư môn, điểm luyện (tu vi mật tịch), hai loại rương, và các món hàng khác (id, số lượng, bản khóa) vào hành trang
    /// </summary>
    public sealed class NdGift
    {
        public double At, XpPerLvl, XpMin, LsK, LsT, Nk, Fame, Sumon, TuVi, RuongTg, RuongNc;
        /// <summary>Phần trăm kinh nghiệm lên cấp của cấp đang đứng (World.XpNeed), cộng ngoài phần hệ số × cấp (chủ dự án 01/01/2027)</summary>
        public double XpPct;
        /// <summary>Hộp nguyên liệu sự kiện (Hộp Quà Sự Kiện, không khóa) và Điểm Tiếu Y của tủ áo (chủ dự án 27/12/2026)</summary>
        public double Boxes, TieuY;
        /// <summary>Túi Quà Võ Lâm (không khóa, qua trần ngày của túi; chủ dự án chốt 30/12/2026)</summary>
        public double Tq;
        public (string Id, double N, bool Lock)[] Goods;
    }

    public static class NangDong
    {
        /// <summary>Mở từ cấp này (chủ dự án chọn 24/12/2026: cùng lúc bái sư); dưới cấp này việc không tính điểm</summary>
        public const double OPEN_LVL = 10;
        /// <summary>
        /// Khóa trong c.Mats (không đổi hình dạng save): ngày GMT+7 của bộ đếm ngày, tuần (đếm từ thứ Hai), điểm ngày, điểm tuần, các mốc
        /// ngày và mốc tuần đã nhận dạng bit, tiến độ từng việc (K_TASK + id)
        /// </summary>
        public const string K_DAY = "nd_ngay", K_WEEK = "nd_tuan", K_DPTS = "nd_diem", K_WPTS = "nd_diem_tuan", K_DCLAIM = "nd_nhan", K_WCLAIM = "nd_nhan_tuan", K_TASK = "nd_v_";
        /// <summary>Trạng thái một mốc: chưa đủ điểm, đủ điểm chờ nhận, đã nhận</summary>
        public const int LOCKED = 0, READY = 1, CLAIMED = 2;

        public const string ONLINE = "online", KILL = "quai", SUMON = "su_mon", THU = "dua_thu", TRUY_NA = "truy_na", CAY = "thu_hoach",
            TANG_KIEM = "tang_kiem", TTG = "tham_ttg", CHAT = "chat", LOI_DAI = "loi_dai", PHAN_GIAI = "phan_giai", LINH_DIEN = "linh_dien",
            MUA = "mua_sap", BAN = "ban_bot", KILL_ANY = "quai_moi";
        /// <summary>Id việc đã bỏ (chủ dự án 25/12/2026: hạ trùm, xong bước nhiệm vụ, cường hóa): qua ngày thì xóa bộ đếm cũ khỏi c.Mats</summary>
        public static readonly string[] OLD_TASKS = { "trum", "nhiem_vu", "cuong_hoa" };
        /// <summary>Việc hạ quái hợp cấp: quái không thấp hơn cấp nhân vật quá chừng này cấp. Việc diệt quái kia thì cấp nào cũng được</summary>
        public const double KILL_GAP = 10;

        /// <summary>
        /// 15 việc mỗi ngày, tổng 200 điểm (chủ dự án duyệt; bỏ "trả giá ở Đấu giá", thay bằng diệt 500 quái cấp nào cũng được; ngày
        /// 25/12/2026 thay hạ trùm bằng thăm Tiểu Thế Giới, xong bước nhiệm vụ bằng chat một lần, cường hóa bằng phân giải)
        /// </summary>
        public static readonly NdTask[] TASKS =
        {
            new NdTask { Id = ONLINE, Name = "Online trong ngày (phút)", Need = 60, Pts = 15 },
            new NdTask { Id = KILL, Name = "Hạ quái hợp cấp", Need = 300, Pts = 15 },
            new NdTask { Id = SUMON, Name = "Làm xong việc sư môn", Need = 5, Pts = 15, NeedSect = true },
            new NdTask { Id = THU, Name = "Đưa thư cho Dã Tẩu", Need = 5, Pts = 15 },
            new NdTask { Id = TRUY_NA, Name = "Trả truy nã quái ở Bộ đầu", Need = 1, Pts = 15 },
            new NdTask { Id = CAY, Name = "Thu hoạch cây trồng", Need = 4, Pts = 15 },
            new NdTask { Id = TANG_KIEM, Name = "Vào Tàng Kiếm Sơn Trang", Need = 1, Pts = 15 },
            new NdTask { Id = TTG, Name = "Thăm Tiểu Thế Giới", Need = 1, Pts = 15 },
            new NdTask { Id = CHAT, Name = "Chat một lần", Need = 1, Pts = 15 },
            new NdTask { Id = LOI_DAI, Name = "Đánh Lôi đài", Need = 1, Pts = 15 },
            new NdTask { Id = PHAN_GIAI, Name = "Phân giải trang bị", Need = 3, Pts = 10 },
            new NdTask { Id = LINH_DIEN, Name = "Thu hoạch Linh Điền (Tiểu Thế Giới)", Need = 1, Pts = 10 },
            new NdTask { Id = MUA, Name = "Mua ở sạp hay Chợ giang hồ", Need = 1, Pts = 10 },
            new NdTask { Id = BAN, Name = "Bán cho bot thu mua", Need = 1, Pts = 10 },
            new NdTask { Id = KILL_ANY, Name = "Diệt quái (cấp nào cũng được)", Need = 500, Pts = 10 },
        };

        /// <summary>
        /// Kinh nghiệm tối thiểu mỗi mốc có kinh nghiệm (chủ dự án 25/12/2026): mốc ngày, mốc tuần; hệ số × cấp thấp hơn thì lấy số này. Chủ dự
        /// án 01/01/2027 nhân cùng hệ số với kinh nghiệm mốc: 50.000 thành 200.000 (ngày nhân 4), 75.000 thành 225.000 (tuần nhân 3), mốc tuần
        /// 1.400 nhân 5 nên lấy WEEK_XP_MIN_TOP
        /// </summary>
        public const double DAY_XP_MIN = 200000, WEEK_XP_MIN = 225000, WEEK_XP_MIN_TOP = 375000;
        /// <summary>Phần trăm kinh nghiệm lên cấp mỗi mốc ngày, mỗi mốc tuần (NdGift.XpPct; chủ dự án 01/01/2027)</summary>
        public const double DAY_XP_PCT = 2, WEEK_XP_PCT = 8;

        /// <summary>Hạt Bồ Đề Rụng Vàng (cây lớn, Data/Plants); hạt Bồ Đề Bình Dân và Hồ Lô Hên Xui là Welfare.SEED_NHO, SEED_TRUNG</summary>
        public const string SEED_LON = "hat_bo_de_vang";
        static (string, double, bool)[] G(params (string, double, bool)[] a) => a;

        /// <summary>
        /// Năm mốc ngày: bốn mốc đề xuất cộng danh vọng, sư môn chủ dự án thêm, và mốc 200 điểm chủ dự án thêm (không kinh nghiệm, có điểm luyện).
        /// Chủ dự án 26/12/2026 thêm Cổ Linh Thạch 3, 3, 4, 5, 5 và hạt giống bản khóa: Bồ Đề Bình Dân ở mốc 20, 40, Hồ Lô Hên Xui ở mốc 70,
        /// 100, Bồ Đề Rụng Vàng ở mốc 200; mốc 200 thêm 2 linh thạch (3 thành 5). Chủ dự án 27/12/2026: mỗi mốc thêm 1 linh thạch, hộp nguyên liệu
        /// sự kiện 20, 30, 40, 50, 60 (cả ngày 200) và Điểm Tiếu Y 3, 4, 6, 7, 10 (cả ngày 30). Chủ dự án chốt 29/12/2026: linh thạch khóa
        /// và linh thạch nhân 3 (trước là 10, 15, 20, 30, 100 và 1, 1, 2, 3, 6), hạt giống nhân 2 (trước là 1 hạt mỗi mốc); Cổ Linh Thạch giữ nguyên.
        /// Chủ dự án chốt 30/12/2026: Túi Quà Võ Lâm 2, 2, 3, 3, 5 (cả ngày 15); linh thạch khóa và linh thạch nhân 2 lần nữa (trước là 30, 45, 60,
        /// 90, 300 và 3, 3, 6, 9, 18). Chủ dự án chốt 01/01/2027: kinh nghiệm bốn mốc đầu nhân 4 (trước là 300, 500, 800, 1.200 × cấp), mốc 200
        /// thêm 10.000 × cấp, mỗi mốc thêm DAY_XP_PCT% kinh nghiệm lên cấp; hộp nguyên liệu sự kiện nhân 2 (trước là 20, 30, 40, 50, 60)
        /// </summary>
        public static readonly NdGift[] DAY =
        {
            new NdGift { At = 20, XpPerLvl = 1200, XpMin = DAY_XP_MIN, XpPct = DAY_XP_PCT, LsK = 60, LsT = 6, Nk = 20, Fame = 1, Sumon = 1, Boxes = 40, TieuY = 3, Tq = 2, Goods = G((TrangBiBo.CO_LINH, 3, false), (Welfare.SEED_NHO, 2, true)) },
            new NdGift { At = 40, XpPerLvl = 2000, XpMin = DAY_XP_MIN, XpPct = DAY_XP_PCT, LsK = 90, LsT = 6, Nk = 30, Fame = 2, Sumon = 1, Boxes = 60, TieuY = 4, Tq = 2, Goods = G((TrangBiBo.CO_LINH, 3, false), (Welfare.SEED_NHO, 2, true)) },
            new NdGift { At = 70, XpPerLvl = 3200, XpMin = DAY_XP_MIN, XpPct = DAY_XP_PCT, LsK = 120, LsT = 12, Nk = 50, Fame = 2, Sumon = 1, Boxes = 80, TieuY = 6, Tq = 3, Goods = G((TrangBiBo.CO_LINH, 4, false), (Welfare.SEED_TRUNG, 2, true)) },
            new NdGift { At = 100, XpPerLvl = 4800, XpMin = DAY_XP_MIN, XpPct = DAY_XP_PCT, LsK = 180, LsT = 18, Nk = 80, Fame = 3, Sumon = 2, Boxes = 100, TieuY = 7, Tq = 3, Goods = G((TrangBiBo.CO_LINH, 5, false), (Welfare.SEED_TRUNG, 2, true)) },
            new NdGift { At = 200, XpPerLvl = 10000, XpPct = DAY_XP_PCT, LsK = 600, LsT = 36, Nk = 180, Fame = 3, Sumon = 3, TuVi = 300, Boxes = 120, TieuY = 10, Tq = 5, Goods = G((TrangBiBo.CO_LINH, 5, false), (SEED_LON, 2, true)) },
        };

        /// <summary>
        /// Sáu mốc tuần; Rương Thế Giới ở mốc 300 và 700, Rương Ngự Các 1, 1, 3 ở mốc 500, 700, 1.400. Chủ dự án 26/12/2026 thêm Cổ Linh Thạch
        /// 5, 5, 7, 8, 15, 30 và Thiên Kiêu Lệnh bản khóa 1, 2, 3, 4, 4, 6. Chủ dự án chốt 29/12/2026: linh thạch khóa và linh thạch nhân 3 (trước
        /// là 30, 40, 50, 80, 100, 200 và 0, 0, 2, 3, 5, 10), danh vọng và điểm sư môn nhân 2 (trước là 3, 3, 3, 4, 5, 6); ruột hai rương giữ nguyên.
        /// Chủ dự án chốt 30/12/2026: linh thạch khóa và linh thạch nhân 2 lần nữa (trước là 90, 120, 150, 240, 300, 600 và 0, 0, 6, 9, 15, 30).
        /// Chủ dự án chốt 01/01/2027: kinh nghiệm nhân 3, riêng mốc 1.400 nhân 5 (trước là 1.000, 1.500, 2.000, 3.000, 4.000, 6.000 × cấp), mỗi
        /// mốc thêm WEEK_XP_PCT% kinh nghiệm lên cấp; thêm hộp nguyên liệu sự kiện 100 mỗi mốc, mốc 700 là 150, mốc 1.400 là 450
        /// </summary>
        public static readonly NdGift[] WEEK =
        {
            new NdGift { At = 100, XpPerLvl = 3000, XpMin = WEEK_XP_MIN, XpPct = WEEK_XP_PCT, Boxes = 100, LsK = 180, Nk = 50, Fame = 6, Sumon = 6, Goods = G((TrangBiBo.CO_LINH, 5, false), (ThuongHai.TKL, 1, true)) },
            new NdGift { At = 200, XpPerLvl = 4500, XpMin = WEEK_XP_MIN, XpPct = WEEK_XP_PCT, Boxes = 100, LsK = 240, Nk = 80, Fame = 6, Sumon = 6, Goods = G((TrangBiBo.CO_LINH, 5, false), (ThuongHai.TKL, 2, true)) },
            new NdGift { At = 300, XpPerLvl = 6000, XpMin = WEEK_XP_MIN, XpPct = WEEK_XP_PCT, Boxes = 100, LsK = 300, LsT = 12, Nk = 120, Fame = 6, Sumon = 6, RuongTg = 1, Goods = G((TrangBiBo.CO_LINH, 7, false), (ThuongHai.TKL, 3, true)) },
            new NdGift { At = 500, XpPerLvl = 9000, XpMin = WEEK_XP_MIN, XpPct = WEEK_XP_PCT, Boxes = 100, LsK = 480, LsT = 18, Nk = 200, Fame = 8, Sumon = 8, RuongNc = 1, Goods = G((TrangBiBo.CO_LINH, 8, false), (ThuongHai.TKL, 4, true)) },
            new NdGift { At = 700, XpPerLvl = 12000, XpMin = WEEK_XP_MIN, XpPct = WEEK_XP_PCT, Boxes = 150, LsK = 600, LsT = 30, Nk = 300, Fame = 10, Sumon = 10, RuongTg = 1, RuongNc = 1, Goods = G((TrangBiBo.CO_LINH, 15, false), (ThuongHai.TKL, 4, true)) },
            new NdGift { At = 1400, XpPerLvl = 30000, XpMin = WEEK_XP_MIN_TOP, XpPct = WEEK_XP_PCT, Boxes = 450, LsK = 1200, LsT = 60, Nk = 500, Fame = 12, Sumon = 12, RuongNc = 3, Goods = G((TrangBiBo.CO_LINH, 30, false), (ThuongHai.TKL, 6, true)) },
        };

        /// <summary>Id hai rương (món hàng trong c.Mats, bản khóa khi nhận từ mốc)</summary>
        public const string RUONG_TG = "ruong_the_gioi", RUONG_NC = "ruong_ngu_cac";
        /// <summary>Ruột Rương Ngự Các: một trong bốn phần (món, số lượng, trọng số), vào hành trang bản khóa</summary>
        public static readonly (string Id, double N, double W)[] NC_LOOT =
        {
            (Economy.PILL, 1, 25), ("hat_bo_de_binh_dan", 4, 25), ("hat_ho_lo", 3, 25), ("hat_bo_de_vang", 1, 25),
        };
        /// <summary>
        /// Rương Thế Giới: một túi yếu quyết hay túi mật tịch (mỗi loại 50%) của một nhánh ngẫu nhiên (chủ dự án: không theo nhánh người
        /// chơi, để đem bán); phẩm chất Thường, Tốt, Hiếm, Cực phẩm theo trọng số TG_Q
        /// </summary>
        public static readonly double[] TG_Q = { 73, 15, 10, 2 };

        /// <summary>Số tuần (đếm từ thứ Hai) của một ngày theo Economy.DayOf: ngày 0 (1/1/1970) là thứ Năm</summary>
        public static double WeekOf(double day) => Math.Floor((day + 3) / 7);
        /// <summary>Việc theo id; không có thì null</summary>
        public static NdTask Task(string id) { foreach (var t in TASKS) if (t.Id == id) return t; return null; }
    }
}
