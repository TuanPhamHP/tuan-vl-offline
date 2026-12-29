// Kinh mạch JX2 (bản tra cứu ~/personal/jx2-combat-formula/research/kinh-mach/kinh-mach.md; chủ dự án duyệt vòng 1 ngày 26/12/2026): sáu cảnh
// giới, 66 huyệt trên bốn mạch, chân khí (Khí Hải là phần chưa dùng, Đan Điền là phần đã đổ vào huyệt, tổng hai thứ không vượt trần cảnh giới).
// Dữ liệu huyệt ở KinhMachData.cs (sinh); luật chạy ở Sim/Game.KinhMach.cs. Mọi trạng thái lưu ở c.Mats nên không đổi hình dạng save.
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Sim;

namespace LacKiem.Data
{
    /// <summary>Một thuộc tính của huyệt: loại hiệu ứng JX2, chữ server (%d là trị), kỹ năng (huyệt cuối mạch), trị tầng 1..6 (đúng số hiển thị)</summary>
    public sealed class KmAttr { public string Magic, Desc; public int Skill; public double[] V; }
    /// <summary>Một huyệt: mạch, tên, ô trên bảng, huyệt trước nối vào, chân khí mỗi tầng, thuộc tính</summary>
    public sealed class KmNode { public int Id, Mach, X, Y; public string Name, Desc; public int[] Pre; public double[] Qi; public KmAttr[] Attrs; }
    /// <summary>Một đường nối vẽ trên bảng: huyệt trước, huyệt sau, kiểu khúc vuông góc (T, ND, DN, NDN, DND), mốc chỗ rẽ theo ô của bảng</summary>
    public sealed class KmConn { public int From, To, Mark; public string Kind; }

    public static partial class KinhMach
    {
        public const string NPC = "jx502_nbq", ROLE = "kinhmach";
        public static readonly string[] MACH = { "Nhậm Mạch", "Đốc Mạch", "Đới Mạch", "Xung Mạch" };
        /// <summary>Huyệt gốc và huyệt cuối (cho kỹ năng) của từng mạch; huyệt gốc tầng L cần huyệt cuối đạt tầng L − 1 (node_update_1..4.lua)</summary>
        public static readonly int[] ROOT = { 1, 2, 3, 4 }, LAST = { 13, 36, 51, 65 };
        /// <summary>Ba huyệt tương xung: mở một huyệt thì không mở được hai huyệt kia (node_update_19_23_27.lua)</summary>
        public static readonly int[] CLASH = { 19, 23, 27 };
        public const int MAX_LEVEL = 6;

        /* ---------- Cảnh giới (meridian_level.txt, meridian_level_update_condition.lua) ---------- */
        public static readonly string[] REALM = { "", "Võ Hiền", "Võ Tướng", "Võ Vương", "Võ Tôn", "Võ Hoàng", "Võ Thánh" };
        /// <summary>Trần chân khí (Khí Hải cộng Đan Điền) theo cảnh giới; cảnh giới 0 là 0 nên chưa có cảnh giới thì không nhận chân khí</summary>
        public static readonly double[] MAX_QI = { 0, 150000, 300000, 450000, 600000, 750000, 900000 };
        /// <summary>
        /// Trần mỗi tiềm năng theo cảnh giới (engine cộng AddAttrMaxLimit 201 rồi 200 mỗi cấp vào trần gốc 999; chủ dự án chọn mở như server
        /// 26/12/2026); cảnh giới L cũng mở tầng huyệt L
        /// </summary>
        public static readonly double[] ATTR_CAP = { 999, 1200, 1400, 1600, 1800, 2000, 2200 };
        /// <summary>
        /// Điều kiện lên cảnh giới ở Nhạc Bất Quần: cấp; số lần trùng sinh ("6 chuyển" của server là trùng sinh đủ 6 lần, chủ dự án chốt 26/12/2026;
        /// ba cảnh giới đầu đã trùng sinh thì luôn đủ cấp); kinh nghiệm JX2 (quy sang thang game như Sự kiện tháng: chia 5 triệu, nhân
        /// TuiQua.XP_PER_LVL × cấp [Đ]); vật phẩm. Võ Tôn, Võ Hoàng theo bảng tiêu hao gốc (server khóa menu này, chủ dự án chọn mở); Võ Thánh server
        /// không có, chủ dự án chốt gấp đôi Võ Hoàng và cần đủ bốn huyệt cuối mạch tầng 5 (SAINT_LAST). Lên Võ Hoàng, Võ Thánh báo toàn server
        /// </summary>
        public static readonly double[] UP_LVL = { 0, 80, 90, 90, 90, 90, 90 };
        public static readonly double[] UP_REBIRTH = { 0, 0, 0, 0, 6, 6, 6 };
        public static readonly double[] UP_EXP = { 0, 1e6, 1e9, 1.5e9, 1.5e9, 0, 0 };
        public static readonly (string Id, double N)[][] UP_ITEMS =
        {
            new (string, double)[0],
            new[] { (Economy.PILL, 1.0) },
            new[] { (Jx2Books.K_SAM_DAI, 5.0), (MonPhoBan.BACH_CAU_TIEN, 5.0) },
            new[] { (DONG_NHAN, 10.0), (Economy.PILL, 10.0), ("manh_mat_tich", 10.0) },
            new[] { (DONG_NHAN, 20.0), (BOI_NGUYEN, 10.0), (TU_LINH_HOAN, 10.0) },
            new[] { (TrangBiBo.CANG, 20.0), (TrangBiBo.KIM, 20.0) },
            new[] { (TrangBiBo.CANG, 40.0), (TrangBiBo.KIM, 40.0) },
        };
        public static bool UpNews(int r) => r >= 5;
        public const int SAINT_LAST = 5;

        /* ---------- Đả thông tầng 4..6 (meridian_node.txt Rate4..6, Consume4..6; KMeridian::NodeLevelUp) ---------- */
        /// <summary>Tỉ lệ thành công phần vạn theo tầng (tầng 1..3 luôn thành công), vật liệu mỗi lần thử; thất bại mất cả chân khí lẫn vật liệu (chủ dự án giữ đúng engine)</summary>
        public static readonly double[] RATE = { 0, 10000, 10000, 10000, 2000, 2000, 1000 };
        public static readonly (string Id, double N)[] MAT = { (null, 0), (null, 0), (null, 0), (null, 0), (DONG_NHAN, 3), (NGAN_NHAN, 3), (NGAN_NHAN, 6) };

        /* ---------- Ghép Ngân Nhân, tẩy mạch, Tụ Linh Hoàn ---------- */
        /// <summary>Ghép ở Nhạc Bất Quần: 3 Đồng Nhân + 100 vàng thành 1 Ngân Nhân chắc chắn (server cần thêm Ngân Đĩnh game chưa có; chủ dự án chốt thay bằng vàng)</summary>
        public const double CRAFT_DONG = 3, CRAFT_VANG = 100;
        /// <summary>Tụ Linh Hoàn: mỗi viên 480 phút; khi ủy thác rời mạng mỗi phút được 1 chân khí (item_julingwan.lua)</summary>
        public const double TU_LINH_MIN = 480, TU_LINH_QI_MIN = 1;
        /// <summary>
        /// Đại Tụ Linh Hoàn 2,1,30459 và Tụ Linh Tiên Đơn 2,1,30460 (settings/static_script/meridian/item_julingwan.lua t_ItemInfo, t_ZhenQiWanPara):
        /// mỗi viên cũng 480 phút nhưng ở quỹ riêng, chân khí mỗi phút gấp 2 và gấp 3 Tụ Linh Hoàn. Server cho người chơi chọn quỹ khi đổi ở NPC;
        /// game tự tiêu quỹ Tiên Đơn trước, rồi Đại, rồi thường, như ba quỹ Bạch Câu [Đ]
        /// </summary>
        public const string TU_LINH_DAI = "dai_tu_linh_hoan", TU_LINH_TIEN = "tu_linh_tien_don";
        public const double TU_LINH_DAI_K = 2, TU_LINH_TIEN_K = 3;
        /// <summary>Ba loại Tụ Linh theo thứ tự tiêu: món, khóa giây còn lại ở c.Mats, hệ số chân khí</summary>
        public static readonly (string Id, string Key, double K)[] TU_LINH_POOLS =
        {
            (TU_LINH_TIEN, "km_tu_linh_tien_s", TU_LINH_TIEN_K), (TU_LINH_DAI, "km_tu_linh_dai_s", TU_LINH_DAI_K), (TU_LINH_HOAN, K_TU_LINH_S, 1),
        };
        /// <summary>Khóa giây còn lại của loại Tụ Linh id; null khi không phải món Tụ Linh</summary>
        public static string TuLinhKey(string id) { foreach (var p in TU_LINH_POOLS) if (p.Id == id) return p.Key; return null; }
        public static double TuLinhK(string id) { foreach (var p in TU_LINH_POOLS) if (p.Id == id) return p.K; return 0; }
        /// <summary>Cảnh giới cao nhất lên được ở vòng này</summary>
        public static int UpMax => UP_LVL.Length - 1;
        /// <summary>Kinh nghiệm game phải nộp để lên cảnh giới r ở cấp lvl</summary>
        public static double UpXp(int r, double lvl) => Js.Round(UP_EXP[r] / 5e6 * TuiQua.XP_PER_LVL * lvl);

        /* ---------- Món hàng (other.txt 2,1,30351, 30352, 30730) ---------- */
        public const string BOI_NGUYEN = "boi_nguyen_don", TU_LINH = "tu_linh_quy_nguyen_don", DONG_NHAN = "kinh_mach_dong_nhan";
        /// <summary>Kinh Mạch Ngân Nhân 2,1,30731; Tụ Linh Hoàn 2,1,30458; Dịch Cân Đan 2,1,30549</summary>
        public const string NGAN_NHAN = "kinh_mach_ngan_nhan", TU_LINH_HOAN = "tu_linh_hoan", DICH_CAN = "dich_can_don";
        /// <summary>
        /// Tẩy Trần Đan 2,1,30613 (vòng 3c, item_xichendan_imp.lua): mỗi viên 400 chân khí, chỉ dùng khi Khí Hải + Đan Điền dưới 150.000; rơi ở rương
        /// boss Lương Sơn nhóm 4 (4%) và nhóm 5 (5%) theo box.lua tClause4, tClause5
        /// </summary>
        public const string TAY_TRAN = "tay_tran_don";
        public const double QI_TAY_TRAN = 400, TAY_TRAN_LIMIT = 150000;
        public static double LsTayTranP(int grp) => grp == 4 ? 0.04 : grp == 5 ? 0.05 : 0;
        /// <summary>Chân khí nhận thưởng sau trận chính Nhạn Môn Quan: thua (hay hòa) 10, thắng 30 (meridian_award_zhenqi.lua t_award_zhanchang)</summary>
        public const double QI_CT_LOSE = 10, QI_CT_WIN = 30;
        /// <summary>Chân khí khi dùng Bồi Nguyên Đơn, Tứ Linh Quy Nguyên Đơn (item script)</summary>
        public const double QI_BOI = 6, QI_TU_LINH = 12;
        /// <summary>Chân khí mỗi việc ngày Lương Sơn, Địa Huyền Cung theo mức việc 1, 2, 3</summary>
        public static readonly double[] QI_DAILY = { 0, 100, 200, 300 };

        /// <summary>Tên server (other.txt; chủ dự án chốt 27/12/2026 giữ tên server), lời dẫn của agent thiết kế (giao-dien/kinh-mach.md mục 1.1), ô atlas jx2goods 282 tới 287</summary>
        public static Dictionary<string, GoodsLook> LOOKS => looks ??= new Dictionary<string, GoodsLook>
        {
            [BOI_NGUYEN] = new GoodsLook { Name = "Bồi Nguyên Đơn", Kind = "Đan dược", Desc = "Uống vào thấy lòng bồi hồi. Một phần là chân khí, chín phần là tiếc tiền.", Art = "jx2goods:282", Quality = 2 },
            [TU_LINH] = new GoodsLook { Name = "Tứ Linh Quy Nguyên Đơn", Kind = "Đan dược", Desc = "Long, lân, quy, phụng góp lại một viên. Long bận, lân bận, phụng bận, nên toàn là quy.", Art = "jx2goods:283", Quality = 3 },
            [DONG_NHAN] = new GoodsLook { Name = "Kinh Mạch Đồng Nhân", Kind = "Vật liệu", Desc = "Người đồng đầy lỗ châm. Nhìn ngươi đả thông hụt, nó hiểu hết.", Art = "jx2goods:284", Quality = 3 },
            [NGAN_NHAN] = new GoodsLook { Name = "Kinh Mạch Ngân Nhân", Kind = "Vật liệu", Desc = "Người bạc, phận cũng bạc: sinh ra từ ba người đồng, chết vì một cái huyệt.", Art = "jx2goods:285", Quality = 4 },
            [TU_LINH_HOAN] = new GoodsLook { Name = "Tụ Linh Hoàn", Kind = "Đan dược", Desc = "Uống xong cứ nghỉ hoàn toàn, chân khí tự tới. Siêng quá là mất tác dụng.", Art = "jx2goods:286", Quality = 3 },
            // Đại Tụ Linh Hoàn, Tụ Linh Tiên Đơn: tên, lời dẫn của other.txt dòng 1819, 1820 (bỏ mã màu), icon client ở ô 552, 553 (gen_goods.py MON_FIRST_CELL)
            [TU_LINH_DAI] = new GoodsLook { Name = "Đại Tụ Linh Hoàn", Kind = "Đan dược", Desc = "Dược viên được tinh chế từ Tụ Linh hoàn, giúp các hạ tích tụ chân khí đạt hiệu quả cao hơn trong lúc nghỉ ngơi. Rời mạng ủy thác 8 giờ và nhận được điểm chân khí nhiều gấp 2 lần Tụ Linh Hoàn.", Art = "jx2goods:552", Quality = 3 },
            [TU_LINH_TIEN] = new GoodsLook { Name = "Tụ Linh Tiên Đơn", Kind = "Đan dược", Desc = "Đơn dược quy tụ tinh hoa của Tụ Linh Đỉnh, hiệu quả cực mạnh. Rời mạng ủy thác 8 giờ và nhận được điểm chân khí nhiều gấp 3 lần Tụ Linh Hoàn.", Art = "jx2goods:553", Quality = 4 },
            [TAY_TRAN] = new GoodsLook { Name = "Tẩy Trần Đan", Kind = "Đan dược", Desc = "Tẩy Trần Đan bổ sung chân khí, chân khí không đủ 150000 mới có thể sử dụng.", Art = "jx2goods:309", Quality = 3 },
            [DICH_CAN] = new GoodsLook { Name = "Dịch Cân Đan", Kind = "Đan dược", Desc = "Lẽ ra phải cân nhắc trước khi mở huyệt. Thôi, nuốt viên này rồi cân nhắc lại.", Art = "jx2goods:287", Quality = 4 },
        };
        static Dictionary<string, GoodsLook> looks;
        public static bool IsGoods(string id) => id == BOI_NGUYEN || id == TU_LINH || id == DONG_NHAN || id == NGAN_NHAN || id == TU_LINH_HOAN || id == DICH_CAN || id == TAY_TRAN || id == TU_LINH_DAI || id == TU_LINH_TIEN;
        /// <summary>Chân khí khi dùng món id (0 là món không dùng được)</summary>
        public static double QiOf(string id) => id == BOI_NGUYEN ? QI_BOI : id == TU_LINH ? QI_TU_LINH : id == TAY_TRAN ? QI_TAY_TRAN : 0;
        /// <summary>Dòng công dụng ở thẻ món (Shops.UseLine); null khi không phải món kinh mạch</summary>
        public static string UseLine(string id)
        {
            string N(string k) => ItemLooks.Goods(k)?.Name ?? k;
            if (id == TAY_TRAN) return $"Dùng: nhận {Js.Grp(QI_TAY_TRAN)} chân khí vào Khí Hải, chỉ khi Khí Hải cộng Đan Điền dưới {Js.Grp(TAY_TRAN_LIMIT)}. Cần có cảnh giới Kinh mạch.";
            if (QiOf(id) > 0) return $"Dùng: nhận {Js.Grp(QiOf(id))} chân khí vào Khí Hải. Cần có cảnh giới Kinh mạch.";
            if (id == DONG_NHAN) return $"Đột phá Võ Vương, Võ Tôn và đả thông huyệt tầng 4. {Js.Grp(CRAFT_DONG)} cái ghép được 1 {N(NGAN_NHAN)} ở Nhạc Bất Quần, Hoa Sơn.";
            if (id == NGAN_NHAN) return $"Đả thông huyệt tầng 5 ({Js.Grp(MAT[5].N)} cái mỗi lần thử) và tầng 6 ({Js.Grp(MAT[6].N)} cái).";
            if (id == TU_LINH_HOAN) return $"Dùng: thêm {Js.Grp(TU_LINH_MIN)} phút Tụ Linh. Ủy thác rời mạng thì mỗi phút được {Js.Grp(TU_LINH_QI_MIN)} chân khí.";
            if (id == TU_LINH_DAI || id == TU_LINH_TIEN) return $"Dùng: thêm {Js.Grp(TU_LINH_MIN)} phút {N(id)}. Ủy thác rời mạng thì mỗi phút được {Js.Grp(TU_LINH_QI_MIN * TuLinhK(id))} chân khí, dùng trước quỹ Tụ Linh Hoàn.";
            if (id == DICH_CAN) return "Tẩy một mạch ở bảng Kinh mạch: mọi huyệt về tầng 0, chân khí trả về Khí Hải.";
            return null;
        }
        /// <summary>Giá Ngự Các mục Kỳ Trân Các (ib.txt dòng 82, 83): Bồi Nguyên Đơn 10 xu, Tứ Linh Quy Nguyên Đơn 20 xu</summary>
        public const double XU_BOI = 10, XU_TU_LINH = 20;
        /// <summary>Tụ Linh Hoàn 30 xu (server không bán, chủ dự án chốt 26/12/2026), Dịch Cân Đan 600 xu (ib.txt dòng 78)</summary>
        public const double XU_TU_LINH_HOAN = 30, XU_DICH_CAN = 600;

        /* ---------- Bốn kỹ năng huyệt cuối mạch (vòng 3a; skills.txt 2206-2209, script 经脉凌波, 经脉闪现, 经脉少冲, 经脉气冲) ---------- */
        /// <summary>Huyệt cuối mỗi mạch cho kỹ năng cấp bằng tầng huyệt: Bách Li Cấp Tốc, Tinh Minh Thiểm Hiển, Thiếu Xung Phá Phủ, Khí Xung Nội Hỏa</summary>
        public const int SK_CAP_TOC = 13, SK_THIEM_HIEN = 36, SK_PHA_PHU = 51, SK_NOI_HOA = 65;
        public static bool IsSkillNode(int id) => id == SK_CAP_TOC || id == SK_THIEM_HIEN || id == SK_PHA_PHU || id == SK_NOI_HOA;
        public static string SkillName(int id) => id == SK_CAP_TOC ? "Cấp Tốc" : id == SK_THIEM_HIEN ? "Thiểm Hiển" : id == SK_PHA_PHU ? "Phá Phủ" : id == SK_NOI_HOA ? "Nội Hỏa" : null;
        /// <summary>Thiểm Hiển, Phá Phủ tốn 5% nội lực tối đa (cost_mana_percent)</summary>
        public const double SK_MANA_P = 0.05;
        /// <summary>Cấp Tốc tầng 1..6: nấc tăng tốc (state_accelerate), trần tăng tốc (state_accelerate_limit), né tránh (state_dodge_point_increase)</summary>
        public static readonly double[] CAP_TOC_STEP = { 15, 15, 15, 15, 20, 20 }, CAP_TOC_CAP = { 37, 37, 40, 40, 43, 43 }, CAP_TOC_DODGE = { 20, 40, 40, 60, 60, 80 };
        /// <summary>Thể lực mỗi giây (state_lost_stamina_per18), giây giữa hai nấc khi di chuyển (state_accelerate_interval 36 khung)</summary>
        public const double CAP_TOC_STAMINA = 2, CAP_TOC_EVERY = 2;
        public static int CapTocMaxN(int l) => (int)System.Math.Ceiling(CAP_TOC_CAP[l - 1] / CAP_TOC_STEP[l - 1]);
        public static double CapTocPct(int l, double n) => System.Math.Min(CAP_TOC_CAP[l - 1], n * CAP_TOC_STEP[l - 1]);
        /// <summary>Thiểm Hiển: hồi chiêu tầng 1..6 (5400 tới 540 khung), tầm 600 đơn vị engine = 10 ô (60 đơn vị một ô như gen_skills.UNIT)</summary>
        public static readonly double[] THIEM_CD = { 300, 240, 180, 120, 60, 30 };
        public const double THIEM_RANGE = 10;
        /// <summary>Phá Phủ: sinh lực tối đa, phòng nội và ngoại tầng 1..6; 10 giây; hồi chiêu 300 giây</summary>
        public static readonly double[] PHA_PHU_HP = { 3000, 4000, 5000, 6000, 7000, 8000 }, PHA_PHU_DEF = { 200, 240, 280, 320, 360, 400 };
        public const double PHA_PHU_DUR = 10, PHA_PHU_CD = 300;
        /// <summary>Nội Hỏa: Nội công (state_add_energy), đánh chí mạng % (state_critical_hit_rate; chữ client ghi nhầm "chính xác") tầng 1..6</summary>
        public static readonly double[] NOI_HOA_ENE = { 25, 30, 35, 40, 45, 50 }, NOI_HOA_CRIT = { 5, 8, 11, 14, 17, 20 };
        /// <summary>
        /// Bốn kỹ năng dạng chiêu để hiện ở bảng Võ công và đặt lên thanh phím (id theo skills.txt 30122–30125, icon client 疾风-大, 灵动-大, 王霸-大,
        /// 慧眼-大 qua gen_skill_icons.py). Không thuộc phái nào (Branch null), cấp đồng bộ từ tầng huyệt (Game.KmSyncSkills); CanCast, Use chuyển sang
        /// KmSkillWhy, KmSkillUse nên các trường đánh của chiêu không dùng tới
        /// </summary>
        public static readonly SkillDef[] SKILL_DEFS =
        {
            new SkillDef { Id = "jx30122", Max = 6, Elem = "vo", Name = "Cấp Tốc", Kind = "buff", Km = true, Toggle = true, Cd = 0, Mp = 0, Cast = 0, Coef = 0, Color = "#8fe39b", Icon = "vonga", Desc = "Kỹ năng kinh mạch chủ động ở huyệt Bách Li: bật tắt, tốn thể lực, di chuyển càng lâu càng nhanh, tăng né tránh." },
            new SkillDef { Id = "jx30123", Max = 6, Elem = "vo", Name = "Thiểm Hiển", Kind = "buff", Km = true, Cd = 30, Mp = 0, Cast = 0, Coef = 0, Color = "#f0d264", Icon = "vonga", Desc = "Kỹ năng kinh mạch chủ động ở huyệt Tinh Minh: pháp công thần bí, chớp mắt chuyển đến địa điểm chỉ định." },
            new SkillDef { Id = "jx30124", Max = 6, Elem = "vo", Name = "Phá Phủ", Kind = "buff", Km = true, Cd = 300, Mp = 0, Cast = 0, Coef = 0, Color = "#ff8f86", Icon = "vonga", Desc = "Kỹ năng kinh mạch chủ động ở huyệt Thiếu Xung: pháp công thần bí, nâng cao điểm sinh lực." },
            new SkillDef { Id = "jx30125", Max = 6, Elem = "vo", Name = "Nội Hỏa", Kind = "passive", Km = true, Cd = 0, Mp = 0, Cast = 0, Coef = 0, Color = "#7db8ff", Icon = "vonga", Desc = "Kỹ năng kinh mạch bị động ở huyệt Khí Xung: tăng Nội công và đánh chí mạng." },
        };
        /// <summary>Huyệt của kỹ năng id (0 khi không phải kỹ năng huyệt)</summary>
        public static int SkillNodeOf(string id) => id == "jx30122" ? SK_CAP_TOC : id == "jx30123" ? SK_THIEM_HIEN : id == "jx30124" ? SK_PHA_PHU : id == "jx30125" ? SK_NOI_HOA : 0;
        public static string SkillIdOf(int node) => node == SK_CAP_TOC ? "jx30122" : node == SK_THIEM_HIEN ? "jx30123" : node == SK_PHA_PHU ? "jx30124" : node == SK_NOI_HOA ? "jx30125" : null;
        /// <summary>Chiêu mượn hiệu ứng (skill_res.txt 1159, 1160): Thiểm Hiển dùng Ngự Kiếm Quyết của Võ Đang, Phá Phủ dùng Kim Cang Bất Hoại của Thiếu Lâm</summary>
        public const string FX_THIEM_HIEN = "jx138", FX_PHA_PHU = "jx50";
        public static double SkillCd(int node, int l) => node == SK_THIEM_HIEN ? THIEM_CD[System.Math.Max(0, System.Math.Min(5, l - 1))] : node == SK_PHA_PHU ? PHA_PHU_CD : 0;
        public const string K_CAP_TOC = "km_ct_on", K_CAP_TOC_N = "km_ct_n", K_PHA_PHU_END = "km_pp_end";
        static readonly Dictionary<int, string> cdKeys = new Dictionary<int, string>();
        public static string CdKey(int node) { if (!cdKeys.TryGetValue(node, out var k)) cdKeys[node] = k = "km_cd_" + node; return k; }
        /// <summary>Chữ kỹ năng của huyệt node ở cấp l cho thẻ huyệt</summary>
        public static string SkillText(int node, int l)
        {
            int i = System.Math.Max(0, System.Math.Min(5, l - 1)); string n = SkillName(node) + " cấp " + Js.Grp(System.Math.Max(1, l));
            switch (node)
            {
                case SK_CAP_TOC: return $"{n}: bật tắt, mỗi giây tốn {Js.Grp(CAP_TOC_STAMINA)} thể lực; khi di chuyển mỗi {Js.Grp(CAP_TOC_EVERY)} giây tăng tốc {Js.Grp(CAP_TOC_STEP[i])}%, tối đa {Js.Grp(CAP_TOC_CAP[i])}%; né tránh +{Js.Grp(CAP_TOC_DODGE[i])}. Không dùng khi cưỡi ngựa.";
                case SK_THIEM_HIEN: return $"{n}: tốn 5% nội lực, chớp mắt dịch chuyển tới {Js.Grp(THIEM_RANGE)} ô theo hướng đang nhìn. Hồi chiêu {Js.Grp(THIEM_CD[i])} giây.";
                case SK_PHA_PHU: return $"{n}: tốn 5% nội lực, {Js.Grp(PHA_PHU_DUR)} giây sinh lực tối đa +{Js.Grp(PHA_PHU_HP[i])}, phòng nội và ngoại +{Js.Grp(PHA_PHU_DEF[i])}. Hồi chiêu {Js.Grp(PHA_PHU_CD)} giây.";
                case SK_NOI_HOA: return $"{n} (bị động): Nội công +{Js.Grp(NOI_HOA_ENE[i])}, đánh chí mạng +{Js.Grp(NOI_HOA_CRIT[i])}%.";
            }
            return null;
        }
        static readonly Dictionary<int, List<Affix>> skCache = new Dictionary<int, List<Affix>>();
        static List<Affix> SkCached(int k, System.Func<List<Affix>> mk) { if (!skCache.TryGetValue(k, out var r)) skCache[k] = r = mk(); return r; }
        /// <summary>Chỉ số của Nội Hỏa tầng l (bị động), Phá Phủ tầng l (đang hiệu lực), Cấp Tốc tầng l với n nấc (đang bật); dựng một lần</summary>
        public static List<Affix> NoiHoaLive(int l) => SkCached(100 + l, () => { var r = ThuongHai.GemVal("state_add_energy", NOI_HOA_ENE[l - 1] * ThuongHai.RAW_DIV, "km65"); r.AddRange(ThuongHai.GemVal("state_critical_hit_rate", NOI_HOA_CRIT[l - 1] * ThuongHai.RAW_DIV, "km65")); return r; });
        public static List<Affix> PhaPhuLive(int l) => SkCached(200 + l, () =>
        {
            var r = ThuongHai.GemVal("state_life_max_point_add", PHA_PHU_HP[l - 1] * ThuongHai.RAW_DIV, "km51");
            r.AddRange(ThuongHai.GemVal("state_o_defence_point_add", PHA_PHU_DEF[l - 1] * ThuongHai.RAW_DIV, "km51"));
            r.AddRange(ThuongHai.GemVal("state_i_defence_point_add", PHA_PHU_DEF[l - 1] * ThuongHai.RAW_DIV, "km51")); return r;
        });
        public static List<Affix> CapTocLive(int l, int n) => SkCached(1000 + l * 10 + n, () =>
        {
            var r = ThuongHai.GemVal("state_dodge_point_increase", CAP_TOC_DODGE[l - 1] * ThuongHai.RAW_DIV, "km13");
            if (n > 0) r.AddRange(ThuongHai.GemVal("state_move_speed_percent_add", CapTocPct(l, n) * ThuongHai.RAW_DIV, "km13")); return r;
        });

        /* ---------- Thuộc tính huyệt có cơ chế riêng ngoài bảng chỉ số ---------- */
        /// <summary>
        /// Loại thuộc tính game xử lý riêng: giảm cấp yêu cầu trang bị (Kiến Li, Chars.EquipWhy), kinh nghiệm nhận được tăng % (Quan Nguyên,
        /// Game.GainXp), hồi độ bền nón, áo, quần, vũ khí mỗi 600 giây (Tuyền Ky, Tử Cung, Thiên Đột, Liêm Tuyền, Game.KmSkillTick)
        /// </summary>
        public const string M_EQUIP_NEED = "state_dec_equip_need", M_EXP = "state_inc_exp_gain";
        /// <summary>Thần Quyết: tốc lên ngựa cộng thêm (Game.MountSpeedAdd, như tâm pháp Dương Gia); Mục Song: tránh đẩy lùi (Live quy về ccKnock)</summary>
        public const string M_MOUNT = "state_mounting_speed_add", M_KNOCK = "state_knockback_immune";
        public static readonly Dictionary<string, string> RESTORE_SLOT = new Dictionary<string, string>
        {
            ["state_hat_restore_time"] = "helm", ["state_clothes_restore_time"] = "armor", ["state_trousers_restore_time"] = "pants", ["state_weapon_restore_600s"] = "weapon",
        };
        public const double RESTORE_EVERY = 600;
        /// <summary>Kiên Tĩnh, Chính Doanh, Âm Đô: Gân cốt ảnh hưởng sinh lực, Sức mạnh ảnh hưởng ngoại công, Nội công ảnh hưởng nội công +% (Chars.CalcStats)</summary>
        public const string M_VIT_LIFE = "state_vitality_life_per_add", M_STR_ATK = "state_strength_attack_per_add", M_ENE_ATK = "state_energy_i_attack_per_add";
        public static bool SpecialLive(string magic) => magic == M_EQUIP_NEED || magic == M_EXP || RESTORE_SLOT.ContainsKey(magic) || magic == M_VIT_LIFE || magic == M_STR_ATK || magic == M_ENE_ATK || magic == M_MOUNT;
        /// <summary>Ba hệ số "tiềm năng ảnh hưởng chỉ số" (phần, 0,05 là 5%) của c trong một lượt duyệt huyệt; chưa có cảnh giới thì 0</summary>
        public static void PerOf(Char c, out double vitLife, out double strAtk, out double eneAtk)
        {
            vitLife = strAtk = eneAtk = 0;
            if (c?.Mats == null || c.Mats[K_REALM] <= 0) return;
            foreach (var n in NODES)
            {
                int l = (int)System.Math.Max(0, System.Math.Min(MAX_LEVEL, c.Mats[NodeKey(n.Id)])); if (l <= 0) continue;
                foreach (var a in n.Attrs)
                {
                    if (a.Magic == M_VIT_LIFE) vitLife += a.V[l - 1] / 100; else if (a.Magic == M_STR_ATK) strAtk += a.V[l - 1] / 100; else if (a.Magic == M_ENE_ATK) eneAtk += a.V[l - 1] / 100;
                }
            }
        }
        /// <summary>Tổng trị của loại thuộc tính magic ở các huyệt đã thông của c (0 khi chưa có cảnh giới)</summary>
        public static double SumOf(Char c, string magic)
        {
            if (c?.Mats == null || c.Mats[K_REALM] <= 0) return 0;
            double s = 0;
            foreach (var n in NODES)
            {
                int l = (int)System.Math.Max(0, System.Math.Min(MAX_LEVEL, c.Mats[NodeKey(n.Id)])); if (l <= 0) continue;
                foreach (var a in n.Attrs) if (a.Magic == magic) s += a.V[l - 1];
            }
            return s;
        }

        /* ---------- Hiệu ứng "tấn công có tỷ lệ" (vòng 3b, special_state_config.txt dòng 37–44) ---------- */
        public const string TRIG_DMG = "dmg", TRIG_GU = "gu", TRIG_GU_LAYER = "gu_lop", TRIG_PATK = "patkP", TRIG_MATK = "matkP";
        /// <summary>Thời gian trạng thái (180 khung), giãn cách gieo lại (imme_effect_interval 36 khung) theo giây</summary>
        public const double TRIG_DUR = 10, TRIG_CD = 2;
        public const int PHONG_PHU = 28;
        /// <summary>
        /// Huyệt có hiệu ứng khi đánh trúng: Bách Hội sát thương tăng thêm, Thân Trụ cổ độc lên mục tiêu mỗi đòn, Phong Phủ lớp đòn kèm cổ độc,
        /// Thiên Tông ngoại công %, Thương Khúc nội công %; trị là số hiển thị của huyệt ở tầng đang có. Hậu Đỉnh "kèm độc sát" chưa có cơ chế
        /// </summary>
        public static readonly (int Node, string Kind, double Chance, double Dur, double Cd)[] TRIGS =
        {
            (24, TRIG_DMG, 0.1, TRIG_DUR, TRIG_CD), (27, TRIG_GU, 1, TRIG_DUR, 0), (PHONG_PHU, TRIG_GU_LAYER, 0.1, TRIG_DUR, TRIG_CD),
            (38, TRIG_PATK, 0.1, TRIG_DUR, TRIG_CD), (53, TRIG_MATK, 0.1, TRIG_DUR, TRIG_CD),
        };
        /// <summary>Huyệt id có hiệu ứng khi đánh trúng đã có tác dụng trong game</summary>
        public static bool TrigLive(int id) { foreach (var t in TRIGS) if (t.Node == id) return true; return false; }

        /* ---------- Lưu ở c.Mats ---------- */
        /// <summary>Cảnh giới, Khí Hải; tầng huyệt n ở khóa K_NODE + n</summary>
        public const string K_REALM = "km_canh_gioi", K_QI = "km_khi_hai", K_NODE = "km_h";
        /// <summary>Giây Tụ Linh còn lại, phần lẻ chân khí chưa cộng khi ủy thác rời mạng</summary>
        public const string K_TU_LINH_S = "km_tu_linh_s", K_TU_LINH_DU = "km_tu_linh_du";

        static Dictionary<int, KmNode> byId;
        public static KmNode Node(int id)
        {
            if (byId == null) { byId = new Dictionary<int, KmNode>(); foreach (var n in NODES) byId[n.Id] = n; }
            return byId.TryGetValue(id, out var r) ? r : null;
        }
        public static bool IsRoot(int id) => System.Array.IndexOf(ROOT, id) >= 0;

        /// <summary>Chữ một thuộc tính ở tầng l (thay %d bằng trị, %% thành %)</summary>
        public static string Text(KmAttr a, int l)
        {
            double v = l >= 1 && l <= MAX_LEVEL ? a.V[l - 1] : 0;
            if (a.Skill > 0) return $"Kỹ năng {a.Desc} cấp {Js.Grp(l)}";
            return a.Desc.Replace("%d", Js.Num(v)).Replace("%%", "%");
        }
        /// <summary>
        /// Hiệu ứng của thuộc tính a ở tầng l theo khóa chỉ số game: cùng cách quy của châu Thương Hải (ThuongHai.GemVal nhận trị bảng gấp 10 lần
        /// số hiển thị); hiệu ứng "tấn công có tỷ lệ", kỹ năng và loại game chưa có thì rỗng (thẻ vẫn in, ghi chưa có tác dụng)
        /// </summary>
        public static List<Affix> Live(KmAttr a, int l, int nodeId)
        {
            if (a == null || a.Skill > 0 || l < 1 || l > MAX_LEVEL || a.V[l - 1] == 0) return EMPTY;
            // Mục Song: tránh hiệu quả bị đẩy lùi +n% quy về kháng đánh lui (khóa ccKnock của Chars.AddAffix, Game.Knock)
            if (a.Magic == M_KNOCK) return new List<Affix> { new Affix { K = "ccKnock", V = a.V[l - 1] / 100, J = "km" + nodeId } };
            return ThuongHai.GemVal(a.Magic, a.V[l - 1] * ThuongHai.RAW_DIV, "km" + nodeId);
        }
        static readonly List<Affix> EMPTY = new List<Affix>();
        static readonly Dictionary<int, List<Affix>> liveCache = new Dictionary<int, List<Affix>>();
        /// <summary>Live của thuộc tính thứ ai của huyệt n ở tầng l, dựng một lần (CalcStats gọi rất nhiều)</summary>
        public static List<Affix> LiveAt(KmNode n, int ai, int l)
        {
            int k = n.Id * 100 + ai * 10 + l;
            if (!liveCache.TryGetValue(k, out var r)) liveCache[k] = r = Live(n.Attrs[ai], l, n.Id);
            return r;
        }
        static readonly string[] nodeKeys = new string[100];
        /// <summary>Khóa c.Mats của tầng huyệt id, dựng một lần</summary>
        public static string NodeKey(int id) => nodeKeys[id] ??= K_NODE + id;
        /// <summary>Trần mỗi tiềm năng của cảnh giới Kinh mạch nhân vật đang ở (c.Mats), chưa cộng phần trùng sinh</summary>
        public static double RealmCap(Char c) { int r = c?.Mats == null ? 0 : (int)System.Math.Max(0, System.Math.Min(ATTR_CAP.Length - 1, c.Mats[K_REALM])); return ATTR_CAP[r]; }
        /// <summary>
        /// Trần tổng mỗi tiềm năng của nhân vật: mức cảnh giới (RealmCap) cộng 50 mỗi lần trùng sinh từ lần thứ 6 (Attrs.TotalCap, chủ dự án chốt
        /// 29/12/2026); CalcStats và mọi chỗ hiện trần đọc hàm này
        /// </summary>
        public static double AttrCap(Char c) => Attrs.TotalCap(RealmCap(c), c?.Rebirth ?? 0);
    }
}
