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
    public sealed class KmNode { public int Id, Mach, X, Y; public string Name; public int[] Pre; public double[] Qi; public KmAttr[] Attrs; }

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
        /// Điều kiện lên cảnh giới ở Nhạc Bất Quần (vòng 1: ba cảnh giới đầu): cấp (đã trùng sinh thì luôn đạt; "chuyển sinh" của server tính là trùng
        /// sinh của game [Đ]), kinh nghiệm JX2 (quy sang thang game như Sự kiện tháng: chia 5 triệu, nhân TuiQua.XP_PER_LVL × cấp [Đ]), vật phẩm
        /// </summary>
        public static readonly double[] UP_LVL = { 0, 80, 90, 90 };
        public static readonly double[] UP_EXP = { 0, 1e6, 1e9, 1.5e9 };
        public static readonly (string Id, double N)[][] UP_ITEMS =
        {
            new (string, double)[0],
            new[] { (Economy.PILL, 1.0) },
            new[] { (Jx2Books.K_SAM_DAI, 5.0), (MonPhoBan.BACH_CAU_TIEN, 5.0) },
            new[] { (DONG_NHAN, 10.0), (Economy.PILL, 10.0), ("manh_mat_tich", 10.0) },
        };
        /// <summary>Cảnh giới cao nhất lên được ở vòng này</summary>
        public static int UpMax => UP_LVL.Length - 1;
        /// <summary>Kinh nghiệm game phải nộp để lên cảnh giới r ở cấp lvl</summary>
        public static double UpXp(int r, double lvl) => Js.Round(UP_EXP[r] / 5e6 * TuiQua.XP_PER_LVL * lvl);

        /* ---------- Món hàng (other.txt 2,1,30351, 30352, 30730) ---------- */
        public const string BOI_NGUYEN = "boi_nguyen_don", TU_LINH = "tu_linh_quy_nguyen_don", DONG_NHAN = "kinh_mach_dong_nhan";
        /// <summary>Chân khí khi dùng Bồi Nguyên Đơn, Tứ Linh Quy Nguyên Đơn (item script)</summary>
        public const double QI_BOI = 6, QI_TU_LINH = 12;
        /// <summary>Chân khí mỗi việc ngày Lương Sơn, Địa Huyền Cung theo mức việc 1, 2, 3</summary>
        public static readonly double[] QI_DAILY = { 0, 100, 200, 300 };

        /// <summary>Tên, lời dẫn server (other.txt), ô atlas jx2goods 282 tới 284 (Tools/Jx2Gen/gen_goods.py)</summary>
        public static Dictionary<string, GoodsLook> LOOKS => looks ??= new Dictionary<string, GoodsLook>
        {
            [BOI_NGUYEN] = new GoodsLook { Name = "Bồi Nguyên Đơn", Kind = "Đan dược", Desc = "Bí dược dùng để tu luyện, trong chứa ít thiên địa linh khí.", Art = "jx2goods:282", Quality = 2 },
            [TU_LINH] = new GoodsLook { Name = "Tứ Linh Quy Nguyên Đơn", Kind = "Đan dược", Desc = "Bí dược dùng để tu luyện, trong chứa thiên địa linh khí.", Art = "jx2goods:283", Quality = 3 },
            [DONG_NHAN] = new GoodsLook { Name = "Kinh Mạch Đồng Nhân", Kind = "Vật liệu", Desc = "Có thể dùng để đả thông huyệt vị cấp 4.", Art = "jx2goods:284", Quality = 3 },
        };
        static Dictionary<string, GoodsLook> looks;
        public static bool IsGoods(string id) => id == BOI_NGUYEN || id == TU_LINH || id == DONG_NHAN;
        /// <summary>Chân khí khi dùng món id (0 là món không dùng được)</summary>
        public static double QiOf(string id) => id == BOI_NGUYEN ? QI_BOI : id == TU_LINH ? QI_TU_LINH : 0;
        /// <summary>Dòng công dụng ở thẻ món (Shops.UseLine); null khi không phải món kinh mạch</summary>
        public static string UseLine(string id)
        {
            if (QiOf(id) > 0) return $"Dùng: nhận {Js.Num(QiOf(id))} chân khí vào Khí Hải (cần đã có cảnh giới Kinh mạch).";
            if (id == DONG_NHAN) return "Lên cảnh giới Võ Vương ở Nhạc Bất Quần (Hoa Sơn) cần 10 cái; đả thông huyệt tầng 4 cần 3 cái mỗi lần thử.";
            return null;
        }
        /// <summary>Giá Ngự Các mục Kỳ Trân Các (ib.txt dòng 82, 83): Bồi Nguyên Đơn 10 xu, Tứ Linh Quy Nguyên Đơn 20 xu</summary>
        public const double XU_BOI = 10, XU_TU_LINH = 20;

        /* ---------- Lưu ở c.Mats ---------- */
        /// <summary>Cảnh giới, Khí Hải; tầng huyệt n ở khóa K_NODE + n</summary>
        public const string K_REALM = "km_canh_gioi", K_QI = "km_khi_hai", K_NODE = "km_h";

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
            if (a.Skill > 0) return $"Kỹ năng {a.Desc} cấp {Js.Num(l)}";
            return a.Desc.Replace("%d", Js.Num(v)).Replace("%%", "%");
        }
        /// <summary>
        /// Hiệu ứng của thuộc tính a ở tầng l theo khóa chỉ số game: cùng cách quy của châu Thương Hải (ThuongHai.GemVal nhận trị bảng gấp 10 lần
        /// số hiển thị); hiệu ứng "tấn công có tỷ lệ", kỹ năng và loại game chưa có thì rỗng (thẻ vẫn in, ghi chưa có tác dụng)
        /// </summary>
        public static List<Affix> Live(KmAttr a, int l, int nodeId)
        {
            if (a == null || a.Skill > 0 || l < 1 || l > MAX_LEVEL || a.V[l - 1] == 0) return EMPTY;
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
        /// <summary>Trần mỗi tiềm năng của nhân vật theo cảnh giới (c.Mats)</summary>
        public static double AttrCap(Char c) { int r = c?.Mats == null ? 0 : (int)System.Math.Max(0, System.Math.Min(ATTR_CAP.Length - 1, c.Mats[K_REALM])); return ATTR_CAP[r]; }
    }
}
