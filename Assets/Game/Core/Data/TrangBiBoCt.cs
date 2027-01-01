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
        public static readonly HashSet<string> AT_HTL = new HashSet<string> { "17", "18", "19", "25", "26", "27", "28", "29", "30", "45", "46", "47", "48", "49", "50", HH };
        /// <summary>Công thức làm ở Hỏa Phụng Tử (equip_shop: món gốc phải đang mặc, món ra khóa)</summary>
        public static readonly HashSet<string> AT_HPT = new HashSet<string> { "37", "38" };
        /// <summary>Công thức làm ở Hỏa Long Đỉnh (cửa hàng 3052) và Hỏa Phụng Tử Vạn Linh Đài (3054, 3053); equip_shop như AT_HPT</summary>
        public static readonly HashSet<string> AT_HLD = new HashSet<string> { "39b" }, AT_VLD = new HashSet<string> { "39", "40" };
        /// <summary>
        /// Nâng Thương Ưng +14 lên Lôi Hổ (35, 36) ở cửa hàng 3038, server mở qua Người Phát Thưởng Liên Server (chiến trường liên server game không có);
        /// ở đây làm ở NPC báo danh phe mình [Đ]. Món gốc phải đang mặc, món ra khóa
        /// </summary>
        public static readonly HashSet<string> AT_BAODANH = new HashSet<string> { "35", "36" };
        /// <summary>
        /// Công thức của cửa hàng equip_shop: món gốc phải đang mặc, món ra khóa (equip_shop.lua dòng 220 tới 229, 365, 393); gồm cả tiệm Diệu Dương,
        /// Thiên Cung, Chiến Cuồng (TrangBiBoDd)
        /// </summary>
        public static bool Worn(string recipe) => AT_HPT.Contains(recipe) || AT_HLD.Contains(recipe) || AT_VLD.Contains(recipe) || AT_BAODANH.Contains(recipe) || TrangBiBoDd.Is(recipe);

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
        public static (string id, double p) FailLoss(string recipe) => recipe == "25" ? (PHI_YEN, 0.3) : recipe == "26" ? (THIEN_QUAI, 0.9) : IsThienChi(recipe) ? (TrangBiBo.HB_DAY, 0.7) : (BKHB, 0.5);

        /* ---------- Thiên Chi Tàng Kiếm (công thức 45–50) ---------- */
        /// <summary>
        /// Học trò Thợ rèn Lưu nâng Tàng Kiếm vàng lên Thiên Chi Tàng Kiếm (upgrade_npc.lua UN:1075-1095, 1473-1492; giá UH:106-111): 1 Hoàng Kim Đại
        /// Hồng Bao (đã nạp vàng) + 1 Nữ Oa + 100 vàng; mão, áo, hạ y phải cường hóa từ +7; món không khóa. Tỉ lệ mão 2%, áo, hạ y, trang sức 6%, cộng
        /// theo cường hóa (TcPlusBonus). Thành món Thiên Chi +6 (trang sức +0), trang sức theo dáng người làm (TcTo). Trượt mất 1 Hồng Bao (70%) hay
        /// 1 Nữ Oa (30%) và vàng, món giữ nguyên. Server đã tắt mục này (UN:45-48), chủ dự án mở lại 26/12/2026. Dữ liệu viết tay vì gen_ctup.py chỉ
        /// đọc bảng công thức chiến trường
        /// </summary>
        public static bool IsThienChi(string recipe) => recipe == "45" || recipe == "46" || recipe == "47" || recipe == "48" || recipe == "49" || recipe == "50";
        /// <summary>Cộng tỉ lệ theo cường hóa món gốc: +8, 9 thêm 3; +10, 11 thêm 5; +12, 13 thêm 7; +14, 15 thêm 9</summary>
        public static double TcPlusBonus(double plus) => plus >= 14 ? 9 : plus >= 12 ? 7 : plus >= 10 ? 5 : plus >= 8 ? 3 : 0;
        static readonly string[] TC_PAIRS =
        {
            "45|mão|103_95|103_30001||", "45|mão|103_97|103_30003||", "46|áo|100_95|100_30001||", "46|áo|100_97|100_30003||",
            "47|hạ y|101_95|101_30001||", "47|hạ y|101_97|101_30003||",
            "48|trang sức|102_38|102_30001||", "49|trang sức|102_39|102_30002||", "50|trang sức|102_40|102_30003||",
        };
        static readonly CtUpCost[] TC_COSTS =
        {
            new CtUpCost { Recipe = "45", Group = "mão", NeedPlus = 7, Mats = TrangBiBo.HB_DAY + ":1;" + Jx2Books.K_NU_OA + ":1", Vang = 100, Rate = 2, ResultPlus = 6 },
            new CtUpCost { Recipe = "46", Group = "áo", NeedPlus = 7, Mats = TrangBiBo.HB_DAY + ":1;" + Jx2Books.K_NU_OA + ":1", Vang = 100, Rate = 6, ResultPlus = 6 },
            new CtUpCost { Recipe = "47", Group = "hạ y", NeedPlus = 7, Mats = TrangBiBo.HB_DAY + ":1;" + Jx2Books.K_NU_OA + ":1", Vang = 100, Rate = 6, ResultPlus = 6 },
            new CtUpCost { Recipe = "48", Group = "trang sức", NeedPlus = 0, Mats = TrangBiBo.HB_DAY + ":1;" + Jx2Books.K_NU_OA + ":1", Vang = 100, Rate = 6, ResultPlus = 0 },
            new CtUpCost { Recipe = "49", Group = "trang sức", NeedPlus = 0, Mats = TrangBiBo.HB_DAY + ":1;" + Jx2Books.K_NU_OA + ":1", Vang = 100, Rate = 6, ResultPlus = 0 },
            new CtUpCost { Recipe = "50", Group = "trang sức", NeedPlus = 0, Mats = TrangBiBo.HB_DAY + ":1;" + Jx2Books.K_NU_OA + ":1", Vang = 100, Rate = 6, ResultPlus = 0 },
        };
        /// <summary>Mẫu món ra của cặp p cho người làm giới gender: trang sức Thiên Chi dáng nữ là 102_30007..30009</summary>
        public static string TcTo(CtUpPair p, string gender)
        {
            if (!IsThienChi(p.Recipe) || gender != "nu" || !p.To.StartsWith("102_", StringComparison.Ordinal)) return p.To;
            return "102_" + (int.Parse(p.To.Substring(4)) + 6);
        }

        /* ---------- Chiến Cuồng lên Hào Hiệp (công thức hh; docs/thiet-ke/dung-luyen.md mục 2) ---------- */
        /// <summary>
        /// Shop Huyền Tinh của Thợ rèn Lưu (equip_shop_exchange.txt 32403–32454, 32519–32530; zk_main.lua): 1 vũ khí Chiến Cuồng, 25 Dung Luyện Thạch,
        /// 1 Vẩy Kỳ Lân, 3 Thiên Môn Kim Lệnh, 2 Thiên Cang Lệnh ra 1 vũ khí Hào Hiệp cùng loại, khóa; cường hóa từ +12 còn +7, dưới +12 về 0
        /// (enhance_reduce_s). Cần cấp quy đổi 590 (trùng sinh 5, cấp 90); gtask 380 bỏ vì game chưa có. Game đặt ở Học trò Thợ rèn Lưu cùng các
        /// công thức nâng đồ khác [Đ]
        /// </summary>
        public const string HH = "hh";
        public static bool IsHaoHiep(string recipe) => recipe == HH;
        public static double HhPlus(double plus) => plus >= 12 ? 7 : 0;
        public const double HH_REBIRTH = 5, HH_LVL = 90;
        static readonly string[] HH_PAIRS =
        {
            "hh|vũ khí|3_30143|3_30724||", "hh|vũ khí|3_30144|3_30724||", "hh|vũ khí|8_30147|8_30725||", "hh|vũ khí|8_30148|8_30725||", "hh|vũ khí|0_30145|0_30726||", "hh|vũ khí|0_30146|0_30726||",
            "hh|vũ khí|1_30149|1_30727||", "hh|vũ khí|1_30150|1_30727||", "hh|vũ khí|1_30151|1_30727||", "hh|vũ khí|1_30152|1_30727||", "hh|vũ khí|2_30153|2_30728||", "hh|vũ khí|2_30154|2_30728||",
            "hh|vũ khí|10_30155|10_30729||", "hh|vũ khí|10_30156|10_30729||", "hh|vũ khí|0_30157|0_30730||", "hh|vũ khí|0_30158|0_30730||", "hh|vũ khí|0_30159|0_30730||", "hh|vũ khí|0_30160|0_30730||",
            "hh|vũ khí|5_30161|5_30731||", "hh|vũ khí|5_30162|5_30731||", "hh|vũ khí|5_30163|5_30731||", "hh|vũ khí|5_30164|5_30731||", "hh|vũ khí|2_30165|2_30732||", "hh|vũ khí|2_30166|2_30732||",
            "hh|vũ khí|2_30167|2_30732||", "hh|vũ khí|2_30168|2_30732||", "hh|vũ khí|9_30169|9_30733||", "hh|vũ khí|9_30170|9_30733||", "hh|vũ khí|9_30171|9_30733||", "hh|vũ khí|9_30172|9_30733||",
            "hh|vũ khí|6_30173|6_30734||", "hh|vũ khí|6_30174|6_30734||", "hh|vũ khí|6_30175|6_30734||", "hh|vũ khí|6_30176|6_30734||", "hh|vũ khí|4_30177|4_30735||", "hh|vũ khí|4_30178|4_30735||",
            "hh|vũ khí|4_30179|4_30735||", "hh|vũ khí|4_30180|4_30735||", "hh|vũ khí|7_30181|7_30736||", "hh|vũ khí|7_30182|7_30736||", "hh|vũ khí|7_30183|7_30736||", "hh|vũ khí|7_30184|7_30736||",
            "hh|vũ khí|11_30185|11_30737||", "hh|vũ khí|11_30186|11_30737||", "hh|vũ khí|11_30187|11_30737||", "hh|vũ khí|11_30188|11_30737||", "hh|vũ khí|2_30189|2_30738||", "hh|vũ khí|2_30190|2_30738||",
            "hh|vũ khí|13_30203|13_30742||", "hh|vũ khí|13_30204|13_30742||", "hh|vũ khí|12_30205|12_30743||", "hh|vũ khí|12_30206|12_30743||", "hh|vũ khí|3_30191|3_30739||", "hh|vũ khí|3_30192|3_30739||",
            "hh|vũ khí|3_30193|3_30739||", "hh|vũ khí|3_30194|3_30739||", "hh|vũ khí|9_30195|9_30740||", "hh|vũ khí|9_30196|9_30740||", "hh|vũ khí|9_30197|9_30740||", "hh|vũ khí|9_30198|9_30740||",
            "hh|vũ khí|11_30199|11_30741||", "hh|vũ khí|11_30200|11_30741||", "hh|vũ khí|11_30201|11_30741||", "hh|vũ khí|11_30202|11_30741||",
        };
        static readonly CtUpCost HH_COST = new CtUpCost { Recipe = HH, Group = "vũ khí", NeedPlus = 0, Mats = DungLuyen.DUNG_LUYEN_THACH + ":25;" + DungLuyen.VAY_KY_LAN + ":1;thien_mon_kim_lenh:3;thien_cang_lenh:2", Vang = 0, Rate = 100, ResultPlus = 0 };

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
                // Cặp của tiệm Diệu Dương, Thiên Cung, Chiến Cuồng (TrangBiBoDd) có thêm giới tính, dáng của món ra
                foreach (var s in Concat(Concat(Concat(Concat(Concat(TrangBiBoCtGen.PAIRS, TC_PAIRS), HH_PAIRS), TrangBiBoDdGen.PAIRS), TrangBiBoDd.NHKT_PAIRS), TrangBiBoDd.TMT_PAIRS))
                {
                    var f = s.Split('|');
                    var pr = new CtUpPair { Recipe = f[0], Group = f[1], From = f[2], To = f[3], Side = f[4], Route = f[5] };
                    if (f.Length >= 8) { pr.Sex = int.Parse(f[6]); pr.Body = int.Parse(f[7]); }
                    string k = pr.From == "" ? "#" + pr.Recipe : pr.From;
                    if (!pairs.TryGetValue(k, out var l)) pairs[k] = l = new List<CtUpPair>();
                    l.Add(pr);
                }
            }
            return t != null && pairs.TryGetValue(t, out var r) ? r : EMPTY;
        }
        static readonly List<CtUpPair> EMPTY = new List<CtUpPair>();
        public static CtUpCost CostOf(CtUpPair p) => p.Recipe == HH ? HH_COST : TrangBiBoDd.IsTmt(p.Recipe) ? Array.Find(TrangBiBoDd.TMT_COSTS, c => c.Recipe == p.Recipe && c.Group == p.Group)
            : TrangBiBoDd.Is(p.Recipe) ? Array.Find(TrangBiBoDdGen.COSTS, c => c.Recipe == p.Recipe && c.Group == p.Group)
            : Array.Find(TrangBiBoCtGen.COSTS, c => c.Recipe == p.Recipe && c.Group == p.Group) ?? Array.Find(TC_COSTS, c => c.Recipe == p.Recipe && c.Group == p.Group);
        static IEnumerable<string> Concat(IEnumerable<string> a, string[] b) { foreach (var x in a) yield return x; foreach (var x in b) yield return x; }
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

    /// <summary>
    /// Một cặp nâng: công thức, nhóm ô (khớp CtUpCost.Group), món gốc (trống là đổi bằng nguyên liệu), món ra, phe và lưu phái của món ra; giới tính
    /// (1 nam, 2 nữ), dáng (1, 3) người đổi theo cột NeedSex, NeedBody của equip_shop, 0 là mọi người
    /// </summary>
    public sealed class CtUpPair { public string Recipe, Group, From, To, Side, Route; public int Sex, Body; }
}
