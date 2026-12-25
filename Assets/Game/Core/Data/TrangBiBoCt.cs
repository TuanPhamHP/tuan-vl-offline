// Trang bị theo bộ dòng Chiến trường: nâng đồ chiến trường và nguyên liệu (docs/thiet-ke/trang-bi-su-mon-chien-truong.md vòng 5 phần 3). Bảng giá,
// cặp món ở TrangBiBoCtGen.cs (sinh từ script server); luật riêng từng công thức (tỉ lệ thưởng, thất bại, nơi làm) ở đây.
using System;
using System.Collections.Generic;

namespace LacKiem.Data
{
    public static class TrangBiBoCt
    {
        /* ---------- Nguyên liệu (món hàng trong c.Mats) ---------- */
        /// <summary>
        /// Thiên Thạch Tinh Thạch 2,1,1009 (Túi 2,1,3356 ở Ngự Các 1.800 Xu ra 8 viên), Cửu Thiên Vô Cực Đơn 2,1,1006 (Ngự Các 3.000 Xu), Bạch Kim Hồng
        /// Bao trống 2,1,30228 (Ngự Các 80 Xu, nạp 4.000 vàng thành 2,1,30229), Định Hồn Thiên Thạch Thần Thạch 2,1,1067 (Ngự Các 2.000 Xu), Hoàng Kim
        /// Đại Ngân Phiếu 2,1,30490 (Ngự Các 1.000 Xu, dùng ra 1.000 Vật phẩm Xu 2,1,30230), Phi Yên Thạch 2,1,30130 (tách đồ Tàng Kiếm ở Thợ rèn Lưu),
        /// Thiên Quái Thạch 2,0,1084 (chế từ Phi Yên Thạch ở Học trò Thợ rèn Lưu), Hỏa Phụng Tinh Hoa 2,1,30770 (nâng Hỏa Phụng thất bại)
        /// </summary>
        public const string TTTT = "thien_thach_tinh_thach", TUI_TTTT = "tui_tttt", CUU_THIEN = "cuu_thien_vo_cuc_don", BKHB_TRONG = "bk_hong_bao_trong",
            BKHB = "bk_hong_bao", DINH_HON = "dinh_hon_tttt", NGAN_PHIEU = "hk_ngan_phieu", XU = "vat_pham_xu", PHI_YEN = "phi_yen_thach",
            THIEN_QUAI = "thien_quai_thach", TINH_HOA = "hoa_phung_tinh_hoa";
        /// <summary>Lôi Hổ Tinh Phách 2,1,30614: rơi ở Rương Bạc, lá trả phí Vạn Kiếm Trũng (VanKiemTrungCards), cách trả thứ hai của công thức 35, 36</summary>
        public const string LHTP = "loi_ho_tinh_phach";
        /// <summary>Khóa giả trong bảng giá cho điểm tích lũy chiến trường (Char.MeritSpend, task 707 của server)</summary>
        public const string DIEM = "diem_tich_luy";
        /// <summary>
        /// Cửu Thiên Vô Cực Đơn dùng một lần mỗi nhân vật (item_billing/jiutianwujidan.lua, task 1540): cấp dưới 73 thì lên 73, danh vọng, điểm sư
        /// môn, công trạng (phe đang chọn) nâng lên ít nhất CT_DANH_VONG, CT_SU_MON, CT_CONG_TRANG; đã đủ cả bốn thì không cho dùng
        /// </summary>
        public const double CT_CAP = 73, CT_DANH_VONG = 3000, CT_SU_MON = 4000, CT_CONG_TRANG = 50000;
        public const string K_CT_USED = "cuu_thien_da_dung";
        /// <summary>Túi Thiên Thạch Tinh Thạch mở ra TUI_TTTT_N viên; Bạch Kim Hồng Bao chứa BKHB_VANG vàng; Ngân phiếu đổi NGAN_PHIEU_XU Vật phẩm Xu</summary>
        public const double TUI_TTTT_N = 8, BKHB_VANG = 4000, NGAN_PHIEU_XU = 1000;

        /* ---------- Nơi làm ---------- */
        /// <summary>
        /// Hỏa Phụng Tử ở Tuyền Châu (huofengtask/server_start.lua: mẫu Côn Lôn Tân Phó Chưởng Môn, map 100 (1451, 2821)): nâng Lôi Hổ lên Hỏa Phụng
        /// (37, 38), đổi vũ khí Hỏa Phụng sơ cấp bằng Hỏa Phụng Tinh Hoa (8, 9). Nâng vũ khí Hỏa Phụng sơ lên trung làm ở Hỏa Long Đỉnh (39b, khi làm
        /// bước 264 của chuỗi Hỏa Phụng) hay Hỏa Phụng Tử Vạn Linh Đài (39), trung lên cao ở Hỏa Phụng Tử Vạn Linh Đài (40); hai công thức ở Vạn Linh Đài
        /// cần xong chuỗi (Data/HoaPhung.cs)
        /// </summary>
        public const string HPT_NPC = "jx100_hpt";
        /// <summary>Công thức làm ở Học trò Thợ rèn Lưu (món trong hành trang, món ra không khóa, upgrade_npc.lua)</summary>
        public static readonly HashSet<string> AT_HTL = new HashSet<string> { "17", "18", "19", "25", "26", "27", "28", "29", "30" };
        /// <summary>Công thức làm ở Hỏa Phụng Tử (equip_shop: món gốc phải đang mặc, món ra khóa)</summary>
        public static readonly HashSet<string> AT_HPT = new HashSet<string> { "37", "38" };
        /// <summary>Công thức làm ở Hỏa Long Đỉnh (cửa hàng 3052) và Hỏa Phụng Tử Vạn Linh Đài (3054, 3053); equip_shop như AT_HPT</summary>
        public static readonly HashSet<string> AT_HLD = new HashSet<string> { "39b" }, AT_VLD = new HashSet<string> { "39", "40" };
        /// <summary>
        /// Nâng Thương Ưng +14 lên Lôi Hổ (35, 36) ở cửa hàng 3038, server mở qua Người Phát Thưởng Liên Server (chiến trường liên server game không có);
        /// ở đây làm ở NPC báo danh phe mình [Đ]. Món gốc phải đang mặc, món ra khóa
        /// </summary>
        public static readonly HashSet<string> AT_BAODANH = new HashSet<string> { "35", "36" };
        /// <summary>Công thức của cửa hàng equip_shop: món gốc phải đang mặc, món ra khóa (equip_shop.lua dòng 220 tới 229, 365, 393)</summary>
        public static bool Worn(string recipe) => AT_HPT.Contains(recipe) || AT_HLD.Contains(recipe) || AT_VLD.Contains(recipe) || AT_BAODANH.Contains(recipe);

        /* ---------- Luật riêng ---------- */
        /// <summary>Thưởng tỉ lệ theo cường hóa món gốc ở công thức 25, 26 (tb_percent_plus: +10, 11 thêm 1; +12, 13 thêm 3; +14, 15 thêm 6; từ +16 server lỗi, tính như +15 [Đ])</summary>
        public static double PlusBonus(double plus) => plus >= 14 ? 6 : plus >= 12 ? 3 : plus >= 10 ? 1 : 0;
        /// <summary>Thưởng tỉ lệ theo công trạng ở 25 (từ 500 nghìn 3; 700 nghìn 5; 900 nghìn 7) và 26 (500 nghìn 2; 700 nghìn 4; 900 nghìn 6)</summary>
        public static double MeritBonus(string recipe, double merit)
        {
            bool b25 = recipe == "25";
            if (merit >= 900000) return b25 ? 7 : 6;
            if (merit >= 700000) return b25 ? 5 : 4;
            if (merit >= 500000) return b25 ? 3 : 2;
            return 0;
        }
        /// <summary>Công thức 28 cần công trạng ít nhất 1.500.000 và quân hàm Nguyên Soái (upgrade_npc.lua)</summary>
        public const double R28_MERIT = 1500000;
        /// <summary>
        /// Thất bại: 25 mất 1 Phi Yên Thạch (30%) hay 1 Nữ Oa (70%); 26 mất 1 Thiên Quái Thạch (90%) hay 1 Nữ Oa (10%); 28 mất 1 Nữ Oa hay 1 Bạch Kim
        /// Hồng Bao (mỗi bên một nửa); cả ba luôn mất vàng, món giữ nguyên. 37, 38 mất hết nguyên liệu, món gốc giữ nguyên và được 1 Hỏa Phụng Tinh Hoa
        /// </summary>
        public static (string id, double p) FailLoss(string recipe) => recipe == "25" ? (PHI_YEN, 0.3) : recipe == "26" ? (THIEN_QUAI, 0.9) : (BKHB, 0.5);

        /* ---------- Phi Yên Thạch, Thiên Quái Thạch ---------- */
        /// <summary>
        /// Tách đồ lấy Phi Yên Thạch ở Thợ rèn Lưu (武器强化.lua get_PhiYen): đồ Tàng Kiếm ra 10 viên, Thiên Chi Tàng Kiếm ra 19 (cùng tốn 1 Nữ Oa
        /// và 1 Hoàng Kim Đại Hồng Bao), vũ khí Bộ Phi Yên ra 7 (tốn 1 Nữ Oa). Trả 0 nếu món không tách được
        /// </summary>
        public static double PhiYenOf(string t)
        {
            if (t == null) return 0;
            var p = t.Split('_'); if (p.Length != 2 || !int.TryParse(p[0], out int d) || !int.TryParse(p[1], out int n)) return 0;
            if ((d == 102 && n >= 38 && n <= 40) || ((d == 100 || d == 101 || d == 103) && n >= 95 && n <= 98)) return 10;
            if ((d == 102 && n >= 30001 && n <= 30011) || ((d == 100 || d == 101 || d == 103) && n >= 30001 && n <= 30004)) return 19;
            if (n >= 6001 && n <= 6015 && d <= 11) return 7;
            return 0;
        }
        public static bool PhiYenNeedHb(string t) => PhiYenOf(t) != 7;
        /// <summary>Chế Thiên Quái Thạch (make_tianguashi): 1 Phi Yên + 100 vàng thành công 30% (trượt mất cả hai), 3 Phi Yên + 100 vàng chắc chắn</summary>
        public const double TQ_VANG = 100, TQ_P1 = 0.3;

        /* ---------- Bảng ---------- */
        static Dictionary<string, List<CtUpPair>> pairs;
        /// <summary>Cặp của món gốc t (có thể nhiều cặp: Hỏa Phụng theo lưu phái)</summary>
        public static List<CtUpPair> PairsOf(string t)
        {
            if (pairs == null)
            {
                pairs = new Dictionary<string, List<CtUpPair>>();
                foreach (var s in TrangBiBoCtGen.PAIRS)
                {
                    var f = s.Split('|');
                    var pr = new CtUpPair { Recipe = f[0], Group = f[1], From = f[2], To = f[3], Side = f[4], Route = f[5] };
                    string k = pr.From == "" ? "#" + pr.Recipe : pr.From;
                    if (!pairs.TryGetValue(k, out var l)) pairs[k] = l = new List<CtUpPair>();
                    l.Add(pr);
                }
            }
            return t != null && pairs.TryGetValue(t, out var r) ? r : EMPTY;
        }
        static readonly List<CtUpPair> EMPTY = new List<CtUpPair>();
        public static CtUpCost CostOf(CtUpPair p) => Array.Find(TrangBiBoCtGen.COSTS, c => c.Recipe == p.Recipe && c.Group == p.Group);
        /// <summary>Nguyên liệu của dòng giá: danh sách (khóa, số)</summary>
        public static List<(string id, double n)> Mats(CtUpCost c)
        {
            var r = new List<(string, double)>();
            foreach (var part in c.Mats.Split(';')) { int k = part.LastIndexOf(':'); if (k > 0) r.Add((part.Substring(0, k), double.Parse(part.Substring(k + 1), System.Globalization.CultureInfo.InvariantCulture))); }
            return r;
        }
        /// <summary>Mã nhánh game của lưu phái JX2 (route): Thiếu Lâm võ tăng 4 là votong, Võ Đang đạo gia 14 là daogia, còn lại jx&lt;route&gt;</summary>
        public static string BranchOfRoute(string route) => route == "4" ? "votong" : route == "14" ? "daogia" : string.IsNullOrEmpty(route) ? null : "jx" + route;
    }

    /// <summary>Một cặp nâng: công thức, nhóm ô (khớp CtUpCost.Group), món gốc (trống là đổi bằng nguyên liệu), món ra, phe và lưu phái của món ra</summary>
    public sealed class CtUpPair { public string Recipe, Group, From, To, Side, Route; }
}
