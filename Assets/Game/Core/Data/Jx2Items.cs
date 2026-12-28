// Mẫu trang bị JX2 (đợt 1 của phần đồ, trang duyệt "Duyệt đồ JX2" 22/12/2026): vũ khí, mão, áo, hạ y, trang sức mặc được bằng hai dáng
// người game đã dựng. Bảng sinh bởi Tools/Jx2Gen/gen_items.py ra Jx2Data/items.tsv (không lên git). Không nằm trong mã vì tệp data chính
// của bản web sát trần: bản web tải bảng từ StreamingAssets rồi gọi Load trước khi dựng game; Editor, sim, test đọc tệp bằng LoadFile.
// Chưa nạp thì Loaded = false và mọi chỗ dùng đồ đi theo đồ lớp nền cũ.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using LacKiem.Core;

namespace LacKiem.Data
{
    /// <summary>Một mẫu món JX2: mã detail_particular, ô của game, loại vũ khí, yêu cầu và hệ số mạnh yếu so với món cùng ô, cùng cấp</summary>
    public sealed class ItemTpl
    {
        public string Id, Slot, WType, Name, Branch, Show, Drop, Desc;
        /// <summary>Cấp yêu cầu, giới tính (0 không yêu cầu, 1 nam, 2 nữ), dáng người (0, 1 nam tiêu chuẩn, 3 nữ gợi cảm), bậc 1..14</summary>
        public double Lvl, Sex, Body, Tier, Dur, Price;
        /// <summary>Sát thương (vũ khí) hoặc phòng thủ (giáp) gốc chia trung vị món cùng ô có cấp yêu cầu trong ±5, kẹp 0,7..1,6</summary>
        public double K;
        /// <summary>Số ô icon trong atlas Jx2Data/item-icons.png (ICON_COLS ô mỗi hàng, mỗi ô ICON điểm ảnh)</summary>
        public int Icon;
        public double Set;
        /// <summary>
        /// Mảnh hình hiện trên người khi mặc (tên bộ phận JX2 như "标准男躯干001", hay tên lưới vũ khí như "长剑7b"): mảnh của chính món,
        /// client thiếu tệp thì mảnh của món cùng ô, cùng dáng có cấp gần nhất (Tools/Jx2Gen/gen_items.py); rỗng là không có hình
        /// (Bao Tay, ám khí). Hand: vũ khí cầm tay phải 0, tay trái 1 (cung, đàn), hai tay 2.
        /// </summary>
        public string Look;
        public double Hand;
        /// <summary>
        /// Chỉ số gốc JX2 (chủ dự án 23/12/2026: đồ mang đúng chỉ số JX2): vũ khí có sát thương ngoại công PMin–PMax và nội công MMin–MMax
        /// (phys_damage, magic_damage), mão, áo, hạ y có ngoại phòng PDef và nội phòng MDef (defence_phys_magic); trang sức không có
        /// </summary>
        public double PMin, PMax, MMin, MMax, PDef, MDef;
        /// <summary>Dòng thuộc tính cố định của mẫu dạng "mã:cấp,mã:cấp" (item_inhesion_attr); quy đổi ở Jx2Attrs.FixedOf</summary>
        public string Fixed;
        /// <summary>Dòng cố định đã quy đổi và phần có tác dụng (Jx2Attrs tính lần đầu cần, giữ lại)</summary>
        internal List<FixedLine> FixedLines; internal Affix[] FixedLive;
        /// <summary>
        /// Trang bị theo bộ (docs/thiet-ke/trang-bi-su-mon-chien-truong.md): dòng "sm" sư môn, "ct" chiến trường, "cc" Cửu Châu, "th" Thái
        /// Hư, "bo" món theo bộ khác (null là món thường), bậc (sư môn bộ 1–5, chiến trường theo thứ tự nâng của server, Thái Hư 1, 2, món
        /// theo bộ khác là phẩm chất theo màu tên server), nhánh chiến trường (Tướng, Soái, Đô Thống…), phe (tong, lieu), yêu cầu mặc của
        /// script: điểm sư môn tích lũy, quân hàm (số của server: 3 Đô thống … 6 Nguyên soái, 7 Nguyên soái vĩnh viễn), công trạng (có cả
        /// hai thì một trong hai). Đồ theo bộ không rơi ngẫu nhiên, dòng lấy trị đúng bảng server
        /// </summary>
        public string Line, LBranch, Side;
        public double LTier, ReqSumon, ReqRank, ReqMerit;
        /// <summary>Ngoại trang (docs/thiet-ke/thoi-trang.md mục 2): id phái game yêu cầu, ThoiTrang.NOT_TANTHU là "Tân thủ không thể dùng"; null là không yêu cầu</summary>
        public string RSect;
        /// <summary>
        /// Cột giao dịch của bảng đồ server: 0 giao dịch được, 1 không, 2 bán thương nhân được nhưng không giao dịch, 3 giao dịch được nhưng
        /// không bán thương nhân, 4, 5 khóa khi mặc; −1 là bảng không ghi (TrangBiBo.Locked, BindOnEquip)
        /// </summary>
        public double Trade = -1;
    }

    public static class Jx2Items
    {
        public const int ICON = 36, ICON_COLS = 56;
        /// <summary>Tên tệp bảng và atlas trong Jx2Data (Editor, sim, test) và trong StreamingAssets (bản web, Editor/BuildWeb chép sang)</summary>
        public const string TSV = "jx2-items.tsv", ATLAS = "jx2-item-icons.png", SRC_TSV = "items.tsv", SRC_ATLAS = "item-icons.png";

        public static readonly List<ItemTpl> ALL = new List<ItemTpl>();
        public static readonly Dictionary<string, ItemTpl> BY_ID = new Dictionary<string, ItemTpl>();
        static readonly Dictionary<string, List<ItemTpl>> bySlot = new Dictionary<string, List<ItemTpl>>();
        public static bool Loaded => ALL.Count > 0;

        public static ItemTpl Get(string id) => id != null && BY_ID.TryGetValue(id, out var t) ? t : null;

        /// <summary>
        /// Tên món bỏ ký tự điều khiển và gộp dấu cách thừa: client JX2 có tên hỏng sẵn (bộ Khất Xảo Như ý ghi "Xảo \u0016 Y", font vẽ ra ô vuông),
        /// đọc thành "Xảo Y"
        /// </summary>
        static string CleanName(string s)
        {
            bool bad = false; foreach (char ch in s) if (char.IsControl(ch)) { bad = true; break; }
            if (!bad) return s;
            var b = new System.Text.StringBuilder(s.Length);
            foreach (char ch in s) { if (char.IsControl(ch)) continue; if (ch == ' ' && b.Length > 0 && b[b.Length - 1] == ' ') continue; b.Append(ch); }
            return b.ToString().Trim();
        }

        /// <summary>Nạp bảng từ nội dung tệp items.tsv; nạp lại thì thay bảng cũ</summary>
        public static void Load(string tsv)
        {
            Unload();
            if (string.IsNullOrEmpty(tsv)) return;
            var ci = CultureInfo.InvariantCulture;
            foreach (var raw in tsv.Split('\n'))
            {
                var line = raw.TrimEnd('\r');
                if (line.Length == 0 || line[0] == '#') continue;
                var f = line.Split('\t'); if (f.Length < 17) continue;
                double N(int i) => double.TryParse(f[i], NumberStyles.Float, ci, out var v) ? v : 0;
                var t = new ItemTpl
                {
                    Id = f[0], Slot = f[1], WType = f[2].Length > 0 ? f[2] : null, Name = CleanName(f[3]), Lvl = N(4), Sex = N(5), Body = N(6),
                    Branch = f[7].Length > 0 ? f[7] : null, Tier = N(8), Dur = N(9), Price = N(10), K = N(11), Icon = (int)N(12),
                    Show = f[13], Set = N(14), Drop = f[15], Desc = f[16],
                    Look = f.Length > 17 && f[17].Length > 0 ? f[17] : null, Hand = f.Length > 18 ? N(18) : 0, Fixed = f.Length > 19 ? f[19] : null,
                };
                if (f.Length > 25) { t.PMin = N(20); t.PMax = N(21); t.MMin = N(22); t.MMax = N(23); t.PDef = N(24); t.MDef = N(25); }
                if (f.Length > 32 && f[26].Length > 0)
                {
                    t.Line = f[26]; t.LTier = N(27); t.LBranch = f[28].Length > 0 ? f[28] : null; t.Side = f[29].Length > 0 ? f[29] : null;
                    t.ReqSumon = N(30); t.ReqRank = N(31); t.ReqMerit = N(32);
                }
                if (f.Length > 33 && f[33].Length > 0) t.RSect = f[33];
                if (f.Length > 34 && f[34].Length > 0) t.Trade = N(34);
                ALL.Add(t); BY_ID[t.Id] = t;
                if (!bySlot.TryGetValue(t.Slot, out var l)) bySlot[t.Slot] = l = new List<ItemTpl>();
                l.Add(t);
            }
        }
        public static void Unload() { ALL.Clear(); BY_ID.Clear(); bySlot.Clear(); Jx2Attrs.Reset(); }

        /// <summary>Đọc bảng từ tệp (Editor, sim, test); không có tệp thì trả false, bảng giữ nguyên</summary>
        public static bool LoadFile(string path)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return false;
            // Bảng dòng thuộc tính nằm cạnh bảng mẫu (Jx2Attrs.SRC_TSV)
            Jx2Attrs.LoadFile(Path.Combine(Path.GetDirectoryName(path) ?? "", Jx2Attrs.SRC_TSV));
            Jx2Attrs.LoadSuitsFile(Path.Combine(Path.GetDirectoryName(path) ?? "", Jx2Attrs.SRC_SUITS));
            Load(File.ReadAllText(path)); return Loaded;
        }

        /// <summary>Tìm Jx2Data/items.tsv từ thư mục đang chạy đi ngược lên (sim, test chạy trong Tools/…)</summary>
        public static bool LoadDefault()
        {
            var d = new DirectoryInfo(Directory.GetCurrentDirectory());
            for (int i = 0; i < 8 && d != null; i++, d = d.Parent)
            {
                var p = Path.Combine(d.FullName, "Jx2Data", SRC_TSV);
                if (File.Exists(p)) return LoadFile(p);
            }
            return false;
        }

        /// <summary>
        /// Mẫu hợp nhất cho một món: cùng ô (và cùng loại vũ khí), cấp yêu cầu không quá lvl, ưu tiên mẫu cấp cao nhất trong vòng
        /// WINDOW cấp; giới tính và nhánh: mẫu không yêu cầu hoặc khớp. Trong nhóm hợp lệ chọn theo seed (id món) nên không tốn RNG
        /// chiến đấu, cùng món luôn ra cùng mẫu. Không có mẫu thì null
        /// </summary>
        public static ItemTpl Pick(string slot, double lvl, string wtype, string sex, string branch, double seed)
        {
            var c = Candidates(slot, lvl, wtype, sex, branch);
            return c.Count == 0 ? null : c[(int)(Math.Abs(seed) % c.Count)];
        }

        /// <summary>
        /// Mọi mẫu Pick có thể trả với ô, cấp, loại vũ khí, giới tính, nhánh này (theo thứ tự Pick chọn theo seed); rỗng nếu không có. Khí Phường
        /// hiện danh sách này trước khi chế (giao-dien/tieu-the-gioi.md mục 5)
        /// </summary>
        public static List<ItemTpl> Candidates(string slot, double lvl, string wtype, string sex, string branch)
        {
            var c = new List<ItemTpl>();
            if (slot == null || !bySlot.TryGetValue(slot, out var l)) return c;
            int s = sex == "nu" ? 2 : 1;
            // Nền chiến đấu JX2: món mang đúng chỉ số của mẫu, nên bỏ các mẫu đặc biệt cấp yêu cầu thấp mà chỉ số cao bất thường (vũ khí sư
            // môn, hoạt động: K vượt K_DROP so với trung vị cùng ô, cùng cấp); không còn mẫu nào thì lấy cả các mẫu đó. Trang bị theo bộ (sư
            // môn, chiến trường) và đồ Tàng Kiếm (TangKiem.IsTkTpl) không bao giờ rơi ngẫu nhiên, chỉ có qua nguồn riêng (server)
            for (int pass = 0; pass < 2; pass++)
            {
                double kmax = pass == 0 ? K_DROP : double.MaxValue, top = -1;
                foreach (var t in l) if (t.K <= kmax && Fits(t, lvl, wtype, s, branch) && t.Lvl > top) top = t.Lvl;
                if (top < 0) continue;
                foreach (var t in l) if (t.K <= kmax && Fits(t, lvl, wtype, s, branch) && t.Lvl >= top - WINDOW) c.Add(t);
                return c;
            }
            return c;
        }
        /// <summary>Trần độ mạnh (ItemTpl.K) của mẫu được chọn cho món sinh ngẫu nhiên</summary>
        public const double K_DROP = 1.25;
        /// <summary>Độ rộng nhóm cấp khi chọn mẫu: món ra là mẫu có cấp yêu cầu trong khoảng [cao nhất − WINDOW, cao nhất]</summary>
        public const double WINDOW = 5;
        static bool Fits(ItemTpl t, double lvl, string wtype, int sex, string branch) =>
            t.Line == null && !TangKiem.IsTkTpl(t) && t.Lvl <= Math.Max(1, lvl) && (wtype == null || t.WType == wtype) && (t.Sex == 0 || t.Sex == sex) && (t.Branch == null || t.Branch == branch);
    }
}
