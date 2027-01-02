// Mật Tịch và Yếu Quyết theo luật JX2 (docs/thiet-ke/jx2-yeu-quyet-mat-tich.md; trang duyệt "Duyệt Mật Tịch JX2"
// https://claude.ai/artifact/SkpwWFCWKan1Y2ZMcpmMB8, chủ dự án duyệt 22/12/2026). Công thức đọc từ binary server SO2GameSvrD
// (catalog/rules/mat_tich/asm): sinh cuốn, lên cấp, trang phụ lục, thành, hiệu lực yếu quyết. Bảng Jx2Data/books.tsv, jue.tsv sinh
// bởi Tools/Jx2Gen/gen_books.py, không lên git; bản web tải từ StreamingAssets như bảng đồ JX2 (Jx2Items). Chưa nạp thì Loaded = false.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using LacKiem.Core;

namespace LacKiem.Data
{
    /// <summary>Một cuốn mật tịch JX2 (0/107/Id) trong books.tsv</summary>
    public sealed class BookDef
    {
        public int Id;
        public string Name;
        /// <summary>Nhóm: so (sư môn sơ cấp), trung, chan (Chân Quyển), cao, sieu, bidien, sieu99 ([Siêu] Mật Tịch Siêu Cấp 99 của VNG, MatTich99), pho (phổ thông), khac (Ngũ Hành, Tứ Linh)</summary>
        public string Grp;
        /// <summary>Hệ phái JX2 (route), nhánh game theo Jx2Books.BranchOf. 0 là cuốn không thuộc hệ phái nào</summary>
        public int Route;
        public double Lvl;
        /// <summary>Ô "a;b" của bốn dòng hỗ trợ: khởi điểm S (cột 8, 10, 12, 14) và bậc tăng trưởng T (cột 9, 11, 13, 15)</summary>
        public string[] S, T;
        /// <summary>Số trang lúc sinh (cột 16), bậc phụ lục A (cột 17), phẩm chất chiêu Q (cột 25)</summary>
        public string Pg, A, Q;
        /// <summary>Chiêu mật tịch (id chiêu JX2; chiêu game là "jx" + id) và tên chiêu đầu</summary>
        public int[] Skills;
        public string SkillName;
        /// <summary>Số ô trong atlas icon nhỏ (mt-icons) và atlas bìa lớn (mt-big)</summary>
        public int Icon, Big;
        /// <summary>Điểm luyện để lên từng cấp: Pts[i] là điểm từ cấp i + 1 lên cấp i + 2 (98 phần tử, cấp 1 lên 99)</summary>
        public int[] Pts;
        /// <summary>Nhánh game của cuốn; null là cuốn chung</summary>
        public string Branch => Jx2Books.BranchOf(Route);
    }

    /// <summary>Một hiệu ứng của yếu quyết (một dòng của AddendaAttribute.txt)</summary>
    public sealed class JueFx
    {
        /// <summary>Chiêu nhận hiệu ứng và chiêu gốc (khi hiệu ứng gắn vào chiêu con); 0 là không có</summary>
        public int Skill, Src;
        public string Magic, Target;
        /// <summary>Trị số, tỉ lệ kích hoạt (null là trống, engine coi là 100), thời gian (khung, 18 khung một giây; âm là đặc biệt)</summary>
        public long Value;
        public long? Rate;
        public long Time;
        /// <summary>Cờ của ba số: 0 nhân theo dòng hỗ trợ, 1 cố định, 2 (trị số) 16 bit cao cố định, 16 bit thấp nhân</summary>
        public int VFix, RFix, TFix;
        /// <summary>Lúc kích (WhenEffect): 8 bị động thường trực, 1 khi chiêu tác dụng, 0 khi bắt đầu thi triển…</summary>
        public int When;
        public string Req;
    }

    /// <summary>Một yếu quyết JX2 (2/6/Id) trong jue.tsv</summary>
    public sealed class JueDef
    {
        public int Id;
        public string Name;
        public int Route;
        /// <summary>Lớp: pho (cổ điển phổ thông), hiem (cổ điển hiếm), moi (hệ phái mới), at1, at2, at3 (Âm Thế thấp, trung, cao)</summary>
        public string Cls;
        /// <summary>Dòng hỗ trợ của mật tịch mà yếu quyết dùng: 1 ngoại công chủ động, 2 nội công chủ động, 3 hỗ trợ tấn công, 4 hỗ trợ phòng ngự</summary>
        public int Type;
        /// <summary>Id chiêu dùng để loại trừ (cột 9 của jue.txt): hai yếu quyết cùng số này không khảm chung một cuốn</summary>
        public int Excl;
        public int Icon;
        /// <summary>Tác dụng ở mức 100%, số có dấu * là số nhân theo dòng hỗ trợ</summary>
        public string Text;
        public List<JueFx> Fx = new List<JueFx>();
        public string Branch => Jx2Books.BranchOf(Route);
        /// <summary>Khóa trong Char.Mats của yếu quyết chưa khảm</summary>
        public string Key => Jx2Books.JueKey(Id);
    }

    public static class Jx2Books
    {
        /// <summary>Tên tệp trong StreamingAssets (bản web) và trong Jx2Data (Editor, sim, test)</summary>
        public const string TSV = "jx2-books.tsv", JUE_TSV = "jx2-jue.tsv", ICONS = "jx2-mt-icons.png", BIG = "jx2-mt-big.png",
            SRC_TSV = "books.tsv", SRC_JUE = "jue.tsv", SRC_ICONS = "mt-icons.png", SRC_BIG = "mt-big.png";
        public const int ICON = 36, ICON_COLS = 32, BIG_PX = 120, BIG_COLS = 16;
        public const int MAX_LV = 99, PAGES_MAX = 4, THANH_MAX = 10, S_MAX = 255;

        /// <summary>book_quality.txt: xác suất (phần trăm) để mỗi dòng cộng 0, 1, 2, 3 khi lên cấp, theo bậc min(9, T + k)</summary>
        public static readonly int[][] QUALITY =
        {
            new[] { 85, 15, 0, 0 }, new[] { 75, 25, 0, 0 }, new[] { 55, 45, 0, 0 }, new[] { 45, 55, 0, 0 }, new[] { 35, 65, 0, 0 },
            new[] { 30, 65, 5, 0 }, new[] { 20, 75, 5, 0 }, new[] { 10, 80, 10, 0 }, new[] { 0, 80, 20, 0 }, new[] { 0, 60, 30, 10 },
        };
        /// <summary>book_addenda_quality.txt: xác suất phần nghìn mỗi lần lên cấp để thêm một trang phụ lục, theo bậc min(9, A + k)</summary>
        public static readonly int[] ADDENDA = { 0, 5, 10, 15, 25, 30, 30, 30, 30, 30 };
        /// <summary>book_skill_rate.txt: xác suất phần trăm ở mỗi cấp lớn để thành +1, theo min(9, Q)</summary>
        public static readonly int[] SKILL_RATE = { 80, 85, 85, 90, 90, 95, 100, 100, 100, 100 };

        /// <summary>
        /// Bậc tăng trưởng chỉnh theo chủ dự án (trang duyệt vòng 2, mục mt-dong-2): Chân Quyển siêu cấp và Bí Điển gieo T 3 tới 6 thay vì
        /// 3 tới 4 ở các dòng chính, để luyện kỹ tới cấp 99 ra khoảng 71–124% (đúng JX2 chỉ tới khoảng 112%). Ô gốc → ô thay
        /// </summary>
        public static readonly Dictionary<string, (string from, string to)> T_OVER = new Dictionary<string, (string, string)>
        {
            ["sieu"] = ("30;50", "30;70"), ["bidien"] = ("30;50", "30;70"),
        };

        /* ---------- Tu vi và tọa thiền (player_setting.ini mục [Popur], hàm 4dc3a0, 4cddf6, 5bd786 của server) ---------- */
        /// <summary>Tu vi tự cộng mỗi TUVI_STEP giây đang mở game: TUVI_BASE + TUVI_PER5 × (cấp / 5, bỏ lẻ)</summary>
        public const double TUVI_STEP = 600, TUVI_BASE = 6, TUVI_PER5 = 1;
        /// <summary>Trần tu vi: TUVI_LIM + TUVI_LIM_LV × cấp nhân vật</summary>
        public const double TUVI_LIM = 100, TUVI_LIM_LV = 5000;
        /// <summary>Tu Chân Yếu Quyết cộng chừng này tu vi</summary>
        public const double TU_CHAN = 1000;
        /// <summary>
        /// Tọa thiền theo mặc định engine (chủ dự án chọn, vòng 1 mục mt-toa-thien): mỗi điểm luyện cách nhau floor(18 × MEDITATE_T / m) + 2
        /// khung (18 khung một giây), m là hệ số nhân sâm 1, 2, 4. Bản offline đặt 0 nên chạy 18 điểm mỗi giây, game không theo bản đó.
        /// MEDITATE_K nhân thời gian mỗi điểm: chủ dự án 30/12/2026 giảm thời gian luyện mật tịch còn một nửa (cả tọa thiền lẫn ủy thác), rồi
        /// cùng ngày giảm thêm 40% (0,5 × 0,6); 02/01/2027 tăng tốc độ luyện thêm 30% (thời gian mỗi điểm chia 1,3), rồi cùng ngày tăng gấp 3 lần
        /// hai lượt (chia thêm 9). Luyện tầng Chân Võ không theo hệ số này
        /// </summary>
        public const double MEDITATE_T = 10, MEDITATE_K = 0.3 / 1.3 / 9;
        public static double SecPerPoint(double mul) => (Math.Floor(18 * MEDITATE_T / mul) + 2) / 18 * MEDITATE_K;
        /// <summary>Mỗi quả nhân sâm cộng chừng này giây tọa thiền có hệ số (Tiểu ×2, Đại ×4); chỉ trừ khi đang tọa thiền</summary>
        public const double SAM_SEC = 4 * 3600;
        /// <summary>
        /// Ủy thác luyện mật tịch (Sim/Game.UyThacMt.cs): khoảng game không chạy dài hơn chừng này giây lúc đang tọa thiền (tab ẩn, khóa máy, mở lại
        /// game) thì tính là vắng mặt, luyện bù bằng thời gian Bạch Câu Hoàn; ngắn hơn coi như khung chậm [Đ]
        /// </summary>
        public const double AWAY_GAP = 3;
        /// <summary>Khóa vật phẩm trong Char.Mats</summary>
        public const string K_TU_CHAN = "tu_chan_yeu_quyet", K_SAM_TIEU = "tieu_nhan_sam", K_SAM_DAI = "dai_nhan_sam", K_NU_OA = "nu_oa_tinh_thach",
            K_VO_NGAN = "vo_ngan_thuy";
        /// <summary>Món Mật Tịch dùng được bằng nút Dùng: Tu Chân Yếu Quyết, Tiểu Nhân sâm, Đại Nhân sâm</summary>
        public static bool Usable(string id) => id == K_TU_CHAN || id == K_SAM_TIEU || id == K_SAM_DAI;

        public static readonly List<BookDef> BOOKS = new List<BookDef>();
        public static readonly Dictionary<int, BookDef> BOOK = new Dictionary<int, BookDef>();
        public static readonly List<JueDef> JUES = new List<JueDef>();
        /// <summary>
        /// Yếu quyết chủ dự án chỉnh lại, ghi đè dòng của jue.tsv lúc nạp (bảng sinh từ server, không sửa tay): id → lời (cột 7) và hiệu ứng (cột
        /// 8, cùng dạng chiêu|chiêu gốc|thuộc tính|đối tượng|trị số|cờ|tỉ lệ|cờ|khung|cờ|lúc kích|điều kiện)
        /// </summary>
        public static readonly Dictionary<int, (string text, string fx)> JUE_OVER = new Dictionary<int, (string, string)>
        {
            // Toái Tiễn quyết (chủ dự án 02/01/2027): ngoại phòng đối phương giảm 25%* trong 6 giây (108 khung) và Dương Gia Toái Kim Tiễn (741, đạn
            // 762) tăng lực công 15%* (hệ số chiêu), thay cho bản server giảm tỷ lệ ngoại phòng 25%* trong 5 giây, ngoại phòng −100* (lời server
            // ghi nhầm "nội phòng")
            [138] = ("Dương Gia Toái Kim Tiễn: Khiến ngoại phòng đối phương giảm 25%* trong 6 giây, tăng lực công kích của Dương Gia Toái Kim Tiễn thêm 15%*",
                "741||state_physical_parmor_per_dec|mục tiêu|25|||1|108|1|1|;762|741|state_physical_parmor_per_dec|mục tiêu|25|||1|108|1|1|;741||state_p_attack_percent_add|mục tiêu|15|||1|-1|1|1|"),
            // Vô ảnh quyết (chủ dự án 02/01/2027): Vô ảnh Cước đánh trúng mọi kẻ địch trong vòng tròn quanh người thi triển, bán kính 7 ô ở dòng
            // hỗ trợ 100% (lk_self_circle, trị số tính bằng phần trăm ô, nhân theo dòng), thay phạm vi +6* ô của server; ba dòng tăng công của cước
            // con 189, 190, 191 giữ như server nhưng vào K của ba nhịp cuối (SUB_BEAT) thay vì tăng sức 3 khung lúc ra chiêu
            [19] = ("Vô ảnh Cước: Đánh trúng mọi kẻ địch trong vòng tròn bán kính 7,0* ô quanh người thi triển, lực tấn công cước cuối tăng 220%*, hai cước trước đó tăng 140%* và 90%*",
                "189|42|state_m_attack_percent_add|bản thân|220|||1|3|1|0|;190|42|state_m_attack_percent_add|bản thân|140|||1|3|1|0|;191|42|state_m_attack_percent_add|bản thân|90|||1|3|1|0|;42||lk_self_circle|bản thân|700|||1|0|1|0|"),
        };
        /// <summary>
        /// Cước con của JX2 mà game gộp vào chiêu gốc thành các nhịp (SkillDef.Beats): id chiêu con → nhịp tính từ cuối (0 là nhịp cuối). Yếu quyết
        /// tăng công của chiêu con nhân K của đúng nhịp đó (Game.JueOwn; chủ dự án chốt 02/01/2027): Vô ảnh Cước 42, cước cuối 189, hai cước trước 190, 191
        /// </summary>
        public static readonly Dictionary<int, int> SUB_BEAT = new Dictionary<int, int> { [189] = 0, [190] = 1, [191] = 2 };
        public static readonly Dictionary<int, JueDef> JUE = new Dictionary<int, JueDef>();
        public static bool Loaded => BOOKS.Count > 0 && JUES.Count > 0;

        /// <summary>Nhánh game của hệ phái JX2 (route): Võ Tông và Đạo Gia giữ id cũ, các nhánh khác là "jx" + route; 0 là không thuộc hệ phái</summary>
        public static string BranchOf(int route) => route <= 0 ? null : route == 4 ? "votong" : route == 14 ? "daogia" : "jx" + route;

        public static BookDef Book(double id) => BOOK.TryGetValue((int)id, out var d) ? d : null;
        public static JueDef Jue(double id) => JUE.TryGetValue((int)id, out var d) ? d : null;
        public static string JueKey(double id) => "jue_" + (int)id;
        /// <summary>Id yếu quyết từ khóa Mats ("jue_131" → 131), 0 khi không phải khóa yếu quyết</summary>
        public static int JueOfKey(string k) => k != null && k.StartsWith("jue_", StringComparison.Ordinal) && int.TryParse(k.Substring(4), out var n) ? n : 0;

        static readonly CultureInfo CI = CultureInfo.InvariantCulture;
        static int I(string s) => int.TryParse(s, NumberStyles.Integer, CI, out var v) ? v : 0;
        static long L(string s) => long.TryParse(s, NumberStyles.Integer, CI, out var v) ? v : 0;

        public static void Unload() { BOOKS.Clear(); BOOK.Clear(); JUES.Clear(); JUE.Clear(); }

        /// <summary>Nạp books.tsv và jue.tsv (nội dung tệp); nạp lại thì thay bảng cũ</summary>
        public static void Load(string books, string jues)
        {
            Unload();
            foreach (var f in Rows(books, 20))
            {
                var pts = f[19].Split(','); var p = new int[pts.Length]; for (int i = 0; i < pts.Length; i++) p[i] = I(pts[i]);
                var sk = new List<int>(); if (f[16] != "-") foreach (var x in f[16].Split(',')) sk.Add(I(x));
                var d = new BookDef
                {
                    Id = I(f[0]), Name = f[1], Grp = f[2], Route = I(f[3]), Lvl = I(f[4]), S = new[] { f[5], f[6], f[7], f[8] },
                    T = new[] { f[9], f[10], f[11], f[12] }, Pg = f[13], A = f[14], Q = f[15], Skills = sk.ToArray(), Icon = I(f[17]), Big = I(f[18]), Pts = p,
                    SkillName = f.Length > 20 && f[20] != "-" ? f[20] : null,
                };
                if (T_OVER.TryGetValue(d.Grp, out var o)) for (int i = 0; i < 4; i++) if (d.T[i] == o.from) d.T[i] = o.to;
                BOOKS.Add(d); BOOK[d.Id] = d;
            }
            // [Siêu] Mật Tịch Siêu Cấp 99 (VNG, không có trong server): dựng từ cuốn Bí Điển cùng hệ phái, không thêm dòng vào books.tsv
            MatTich99.AddBooks(BOOKS, BOOK);
            foreach (var f in Rows(jues, 9))
            {
                var d = new JueDef { Id = I(f[0]), Name = f[1], Route = I(f[2]), Cls = f[3], Type = I(f[4]), Excl = I(f[5]), Icon = I(f[6]), Text = f[7] == "-" ? "" : f[7] };
                string fxs = f[8];
                if (JUE_OVER.TryGetValue(d.Id, out var jo)) { d.Text = jo.text; fxs = jo.fx; }
                if (fxs != "-")
                    foreach (var e in fxs.Split(';'))
                    {
                        var c = e.Split('|'); if (c.Length < 12) continue;
                        d.Fx.Add(new JueFx
                        {
                            Skill = I(c[0]), Src = I(c[1]), Magic = c[2], Target = c[3], Value = L(c[4]), VFix = I(c[5]), Rate = c[6].Length > 0 ? L(c[6]) : (long?)null,
                            RFix = I(c[7]), Time = L(c[8]), TFix = I(c[9]), When = I(c[10]), Req = c[11].Length > 0 ? c[11] : null,
                        });
                    }
                JUES.Add(d); JUE[d.Id] = d;
            }
        }

        static IEnumerable<string[]> Rows(string tsv, int min)
        {
            if (string.IsNullOrEmpty(tsv)) yield break;
            foreach (var raw in tsv.Split('\n'))
            {
                var line = raw.TrimEnd('\r');
                if (line.Length == 0 || line[0] == '#') continue;
                var f = line.Split('\t'); if (f.Length >= min) yield return f;
            }
        }

        /// <summary>Đọc hai bảng trong thư mục dir (Editor, sim, test); thiếu tệp thì trả false</summary>
        public static bool LoadDir(string dir)
        {
            string b = Path.Combine(dir ?? "", SRC_TSV), j = Path.Combine(dir ?? "", SRC_JUE);
            if (!File.Exists(b) || !File.Exists(j)) return false;
            Load(File.ReadAllText(b), File.ReadAllText(j)); return Loaded;
        }

        /// <summary>Tìm Jx2Data từ thư mục đang chạy đi ngược lên (sim, test chạy trong Tools/…)</summary>
        public static bool LoadDefault()
        {
            var d = new DirectoryInfo(Directory.GetCurrentDirectory());
            for (int i = 0; i < 8 && d != null; i++, d = d.Parent)
                if (File.Exists(Path.Combine(d.FullName, "Jx2Data", SRC_TSV))) return LoadDir(Path.Combine(d.FullName, "Jx2Data"));
            return false;
        }

        /* ---------- Công thức ---------- */

        /// <summary>
        /// Gieo một ô "a;b" (hàm 77c9da): floor((a + rand(b − a)) / 10), rand(n) từ 0 tới n − 1 nên b không bao giờ đạt tới. Ô một số hoặc
        /// a &gt; b thì b = a. raw: ô một số giữ nguyên số đó (cột 25, phẩm chất chiêu)
        /// </summary>
        public static int Cell(string cell, Rng r, bool raw = false)
        {
            cell = (cell ?? "").Trim(); if (cell.Length == 0) return 0;
            int a, b; var k = cell.IndexOf(';');
            if (k < 0) { a = I(cell); if (raw) return a; b = a; }
            else { a = I(cell.Substring(0, k)); b = I(cell.Substring(k + 1)); }
            if (a > b) b = a;
            int n = b - a; return (a + (n > 0 ? (int)Math.Floor(r.Next() * n) : 0)) / 10;
        }

        /// <summary>Sinh một cuốn mới ở cấp 1, thành 0, chưa khảm gì (RNG riêng của mật tịch)</summary>
        public static Book Make(BookDef d, Rng r, double uid)
        {
            var b = new Book { Id = uid, N = d.Id, Lvl = 1, Pts = 0, S = new List<double>(), T = new List<double>(), Thanh = 0, Jue = new List<double>() };
            for (int i = 0; i < 4; i++) { b.S.Add(Math.Min(S_MAX, Cell(d.S[i], r))); b.T.Add(Cell(d.T[i], r)); }
            b.Pg = Math.Min(PAGES_MAX, Math.Max(0, Cell(d.Pg, r))); b.A = Cell(d.A, r); b.Q = Cell(d.Q, r, true);
            return b;
        }

        /// <summary>Mức tăng 0..3 theo một hàng của book_quality</summary>
        static int Gain(int row, Rng r)
        {
            var p = QUALITY[Math.Min(9, Math.Max(0, row))]; double x = r.Next() * 100, acc = 0;
            for (int i = 0; i < 4; i++) { acc += p[i]; if (x < acc) return i; }
            return 0;
        }

        /// <summary>Có phải cấp lớn (10, 20, …, 90 và 99): tốn gấp 10, gieo thành</summary>
        public static bool Big(double lvl) => lvl == MAX_LV || lvl % 10 == 0;

        /// <summary>Điểm luyện để lên từ cấp lvl lên lvl + 1 (đã nhân đôi khi luyện kỹ); 0 khi đã tối đa</summary>
        public static double Need(BookDef d, double lvl, bool ky)
        {
            int i = (int)lvl - 1; if (d == null || lvl >= MAX_LV || i < 0 || i >= d.Pts.Length) return 0;
            return d.Pts[i] * (ky ? 2 : 1);
        }

        /// <summary>
        /// Lên một cấp (hàm 79600c): mỗi dòng cộng mức tăng theo bậc min(9, T + k), kẹp S_MAX; xác suất phần nghìn thêm một trang (tối đa
        /// PAGES_MAX); cấp lớn thì gieo thành theo SKILL_RATE. k = 1 khi luyện kỹ. Trả có thêm trang, có lên thành không để ghi nhật ký
        /// </summary>
        public static (bool page, bool thanh) LevelUp(Book b, Rng r, bool ky)
        {
            int k = ky ? 1 : 0; b.Lvl += 1;
            for (int i = 0; i < 4; i++) b.S[i] = Math.Min(S_MAX, b.S[i] + Gain((int)b.T[i] + k, r));
            bool page = false, thanh = false;
            if (r.Next() * 1000 < ADDENDA[Math.Min(9, (int)b.A + k)] && b.Pg < PAGES_MAX) { b.Pg += 1; page = true; }
            if (Big(b.Lvl) && b.Thanh < THANH_MAX && r.Next() * 100 < SKILL_RATE[Math.Min(9, Math.Max(0, (int)b.Q))]) { b.Thanh += 1; thanh = true; }
            return (page, thanh);
        }

        /// <summary>Trần tu vi theo cấp nhân vật</summary>
        public static double TuViMax(double lvl) => TUVI_LIM + TUVI_LIM_LV * lvl;
        /// <summary>Tu vi cộng mỗi TUVI_STEP giây</summary>
        public static double TuViStep(double lvl) => TUVI_BASE + TUVI_PER5 * Math.Floor(lvl / 5);

        /// <summary>Tên bốn dòng hỗ trợ</summary>
        public static readonly string[] LINE = { "Công kích ngoại công chủ động", "Công kích nội công chủ động", "Hỗ trợ tấn công", "Hỗ trợ phòng ngự" };
        /// <summary>Tên lớp yếu quyết</summary>
        public static string ClsName(string c) => c switch
        {
            "pho" => "Cổ điển", "hiem" => "Cổ điển hiếm", "moi" => "Hệ phái mới", "at1" => "Âm Thế cấp thấp", "at2" => "Âm Thế cấp trung", "at3" => "Âm Thế cấp cao", _ => "",
        };
        /// <summary>Tên nhóm sách</summary>
        public static string GrpName(string g) => g switch
        {
            "so" => "Sư môn sơ cấp", "trung" => "Sư môn trung cấp", "chan" => "Chân Quyển", "cao" => "Chân Quyển cao cấp", "sieu" => "Chân Quyển siêu cấp",
            "bidien" => "Bí Điển", MatTich99.GRP => "Mật Tịch Siêu Cấp 99", "pho" => "Phổ thông", "khac" => "Phổ thông", "tran" => "Trấn phái", _ => "Mật tịch",
        };
        /// <summary>
        /// Tên bậc hiện trên tab Mật tịch: như GrpName, riêng trung cấp kèm tên thường gọi của bản Việt "Mật tịch 70" (mat-tich-day-du.md
        /// mục 2: server đòi cấp 75, giao diện vẫn gọi theo thói quen)
        /// </summary>
        public static string TierName(string g) => g == "trung" ? GrpName(g) + " (Mật tịch 70)" : GrpName(g);
        /// <summary>
        /// Thứ bậc của nhóm sách từ thấp lên cao (auto chọn cuốn để mang, tab Mật tịch xếp sách): phổ thông, rồi Ngũ Hành, Bách Thảo, Tứ
        /// Linh, sư môn sơ cấp, trung cấp, Chân Quyển, cao cấp, siêu cấp, Bí Điển, [Siêu] Mật Tịch Siêu Cấp 99. Sách trấn phái (ô phụ) và nhóm lạ là −1
        /// </summary>
        public static int GrpRank(string g) => g switch
        {
            "pho" => 0, "khac" => 1, "so" => 2, "trung" => 3, "chan" => 4, "cao" => 5, "sieu" => 6, "bidien" => 7, MatTich99.GRP => 8, _ => -1,
        };

        /// <summary>
        /// Tác dụng của yếu quyết khi dòng hỗ trợ là s (phần trăm, đã cộng phần đồ): số có dấu * nhân s / 100 rồi làm tròn xuống như engine
        /// (hàm 8682da), số không dấu giữ nguyên. s &lt; 0 là chưa mang mật tịch: giữ số gốc kèm chữ "× dòng hỗ trợ"
        /// </summary>
        public static string JueText(JueDef j, double s)
        {
            if (j == null) return "";
            var t = j.Text; var sb = new System.Text.StringBuilder(); int i = 0;
            while (i < t.Length)
            {
                if (char.IsDigit(t[i]))
                {
                    int a = i; while (i < t.Length && (char.IsDigit(t[i]) || t[i] == ',' || t[i] == '.')) i++;
                    string num = t.Substring(a, i - a);
                    // Dấu * đứng ngay sau số, hoặc sau dấu % của số
                    bool pc = i + 1 < t.Length && t[i] == '%' && t[i + 1] == '*';
                    if (i < t.Length && (t[i] == '*' || pc))
                    {
                        i += pc ? 2 : 1;
                        if (s < 0) { sb.Append(num); if (pc) sb.Append('%'); continue; }
                        double v = double.TryParse(num.Replace(',', '.'), NumberStyles.Float, CI, out var x) ? x : 0;
                        double y = num.Contains(".") || num.Contains(",") ? Math.Floor(v * s / 10) / 10 : Math.Floor(v * s / 100);
                        sb.Append(y.ToString(CI).Replace('.', ',')); if (pc) sb.Append('%');
                    }
                    else sb.Append(num);
                }
                else sb.Append(t[i++]);
            }
            return sb.ToString();
        }
    }
}
