// Hiểu lệnh chat của người chơi với tổ đội bot (chủ dự án 22/12/2026: "pt đi tàng kiếm"…): theo từ khóa, không dấu, không phân biệt hoa
// thường, chấp nhận viết tắt. Hàm thuần, chạy được ngoài Unity (test bằng dotnet). Sim/Game.Party.cs thực thi ý định trả về.
using System;
using System.Collections.Generic;
using System.Text;

namespace LacKiem.Data
{
    /// <summary>
    /// Ý định của một câu chat. Kind: party (lập đội, N bot, có thể kèm Dest), invite (mời theo phái Sect hoặc tên Name), kick, disband,
    /// list, follow, hold, go (đi tới Dest), help, none (không hiểu)
    /// </summary>
    /// <summary>Ý của câu chat; N là số người khi lập đội, Tier là mức Tàng Kiếm nhắc trong câu (30, 40, 50, 60; 0 là không nói)</summary>
    public sealed class ChatIntent { public string Kind, Sect, Name, Dest; public int N, Tier; }

    public static class ChatCmd
    {
        /// <summary>Nơi đến gọi được bằng chat: id → các cách gọi (đã bỏ dấu)</summary>
        public static readonly Dictionary<string, string[]> DEST = new Dictionary<string, string[]>
        {
            ["tangkiem"] = new[] { "tang kiem son trang", "tang kiem", "tangkiem", "tk", "tkst" },
            ["yenvan"] = new[] { "kiem dang yen van", "kiem dang", "yen van", "yenvan", "kdyv" },
        };
        public static readonly Dictionary<string, string> DEST_NAME = new Dictionary<string, string> { ["tangkiem"] = "Tàng Kiếm Sơn Trang", ["yenvan"] = "Kiếm Đãng Yến Vân" };

        /// <summary>Cách gọi thêm của phái (ngoài tên phái đã bỏ dấu)</summary>
        static readonly Dictionary<string, string[]> SECT_ALIAS = new Dictionary<string, string[]>
        {
            ["thieulam"] = new[] { "tl", "su", "hoa thuong" }, ["vodang"] = new[] { "vd", "dao si" }, ["ngami"] = new[] { "nga my", "nm", "ni co" },
            ["duongmon"] = new[] { "dm" }, ["ngudoc"] = new[] { "nd" }, ["caibang"] = new[] { "cb", "an may" }, ["duonggia"] = new[] { "dg" },
            ["conlon"] = new[] { "cl" }, ["minhgiao"] = new[] { "mg" }, ["thuyyen"] = new[] { "ty" },
        };

        static readonly Dictionary<char, char> F = new Dictionary<char, char>();
        static ChatCmd()
        {
            void Add(string from, char to) { foreach (var c in from) { F[c] = to; F[char.ToUpperInvariant(c)] = to; } }
            Add("àáạảãâầấậẩẫăằắặẳẵ", 'a'); Add("èéẹẻẽêềếệểễ", 'e'); Add("ìíịỉĩ", 'i'); Add("òóọỏõôồốộổỗơờớợởỡ", 'o');
            Add("ùúụủũưừứựửữ", 'u'); Add("ỳýỵỷỹ", 'y'); Add("đ", 'd');
        }

        /// <summary>Bỏ dấu tiếng Việt, đ thành d, chữ thường, gộp khoảng trắng, bỏ dấu câu</summary>
        public static string Fold(string s)
        {
            var b = new StringBuilder();
            foreach (var c0 in s ?? "")
            {
                char c = F.TryGetValue(c0, out var f) ? f : char.ToLowerInvariant(c0);
                if (char.IsLetterOrDigit(c)) b.Append(c); else if (b.Length > 0 && b[b.Length - 1] != ' ') b.Append(' ');
            }
            return b.ToString().Trim();
        }

        /// <summary>Bỏ dấu tiếng Việt, đ thành d, giữ chữ hoa, dấu câu, khoảng trắng (kiểu gõ không dấu của bot giang hồ)</summary>
        public static string NoMarks(string s)
        {
            var b = new StringBuilder((s ?? "").Length);
            foreach (var c in s ?? "") b.Append(F.TryGetValue(c, out var f) ? (char.IsUpper(c) ? char.ToUpperInvariant(f) : f) : c);
            return b.ToString();
        }

        static bool Has(string t, string w) => (" " + t + " ").Contains(" " + w + " ");
        static bool Starts(string t, params string[] ws) { foreach (var w in ws) if (t == w || t.StartsWith(w + " ")) return true; return false; }

        /// <summary>Nơi đến nhắc trong câu (id trong DEST), null nếu không có</summary>
        public static string DestOf(string t)
        {
            foreach (var kv in DEST) foreach (var w in kv.Value) if (Has(t, w)) return kv.Key;
            return null;
        }

        /// <summary>Phái nhắc trong câu (id phái), null nếu không có. names: id → tên phái (Skills.SECTS)</summary>
        public static string SectOf(string t, IDictionary<string, string> names)
        {
            foreach (var kv in names) if (Has(t, Fold(kv.Value)) || Has(t, kv.Key)) return kv.Key;
            foreach (var kv in SECT_ALIAS) if (names.ContainsKey(kv.Key)) foreach (var w in kv.Value) if (Has(t, w)) return kv.Key;
            return null;
        }

        /// <summary>Hiểu một câu chat. sects: id phái → tên phái, để nhận "mời nga mi"</summary>
        public static ChatIntent Parse(string text, IDictionary<string, string> sects)
        {
            var t = Fold(text); var r = new ChatIntent { Kind = "none" };
            if (t.Length == 0) return r;
            int n = 0, tier = 0;
            foreach (var w in t.Split(' '))
                if (int.TryParse(w, out var v)) { if (v > 0 && v < 20 && n == 0) n = v; else if (TangKiem.IsTier(v) && tier == 0) tier = v; }
            r.N = n; r.Tier = tier; r.Dest = DestOf(t);
            if (t == "giup" || t == "help" || t == "lenh" || Starts(t, "giup", "huong dan")) r.Kind = "help";
            else if (t == "ra" || Starts(t, "roi pb", "roi pho ban", "thoat pb", "thoat pho ban", "ra khoi", "roi khoi", "roi chien truong", "roi ct")) r.Kind = "leave";
            // Bàn đổi thưởng chiến trường tạm (chưa có NPC báo danh ở Biện Kinh): đổi trang bị Đô Thống … Nguyên Soái bằng điểm tích lũy
            else if (t == "ctdoi" || Starts(t, "doi thuong chien truong", "doi do chien truong", "doi trang bi chien truong")) r.Kind = "bfaward";
            else if (t == "cttl" || Starts(t, "chien truong", "vao chien truong", "tong lieu")) r.Kind = "battle";
            // Trong phó bản: sang ải kế; ải 2 chọn lời đáp Tổng quản nội viện (đánh ngay hoặc đi tìm kiếm)
            else if (t == "tiep" || Starts(t, "sang ai", "ai tiep", "qua ai", "vao ai tiep")) r.Kind = "next";
            else if (t == "danh" || Starts(t, "danh ngay", "danh luon")) r.Kind = "fight";
            else if (t == "tim" || Starts(t, "tim kiem", "nghe loi")) r.Kind = "search";
            else if (Starts(t, "giai tan", "huy doi", "giaitan")) r.Kind = "disband";
            else if (Starts(t, "kick", "duoi", "cut", "loai")) { r.Kind = "kick"; r.Name = t.Substring(t.IndexOf(' ') + 1 > 0 ? t.IndexOf(' ') + 1 : t.Length); r.Sect = SectOf(t, sects); }
            else if (t == "online" || t == "on" || Starts(t, "ds online", "ai online", "dang online", "who")) r.Kind = "online";
            else if (t == "doi" || Starts(t, "xem doi", "ds doi", "thanh vien", "dsd")) r.Kind = "list";
            else if (Starts(t, "theo toi", "theo ta", "di theo") || t == "theo") r.Kind = "follow";
            else if (Starts(t, "dung yen", "dung lai", "dung im", "cho day") || t == "dung") r.Kind = "hold";
            else if (Starts(t, "pt", "lap doi", "lap pt", "to doi", "tim doi", "moi doi", "lap nhom", "party")) r.Kind = "party";
            else if (Starts(t, "moi", "keo", "goi"))
            {
                r.Kind = "invite"; r.Sect = SectOf(t, sects);
                if (r.Sect == null) r.Name = t.Substring(t.IndexOf(' ') + 1 > 0 ? t.IndexOf(' ') + 1 : t.Length);
            }
            else if (r.Dest != null && Starts(t, "di", "vao", "toi", "den")) r.Kind = "go";
            return r;
        }

        /// <summary>Dòng hướng dẫn lệnh (lệnh "giup")</summary>
        public static readonly string[] HELP =
        {
            "pt [số người] [đi tàng kiếm]: lập đội bot đủ hệ phái gần cấp bạn",
            "mời <phái hoặc tên>: mời thêm một người (ví dụ: mời nga mi)",
            "kick <tên>, giải tán: cho một người rời đội, hoặc giải tán cả đội",
            "theo tôi, đứng yên: bot đi theo hoặc đứng canh tại chỗ",
            "đội: xem thành viên; đi tàng kiếm [30|40|50|60]: vào phó bản Tàng Kiếm mức đó (5 người, 5 hệ phái, ai cũng đủ cấp của mức); ra: rời phó bản",
            "trong Tàng Kiếm: tiếp (sang ải kế), đánh hoặc tìm (đáp Tổng quản nội viện ở ải 2)",
            "online: xem ai đang online trong giang hồ, cấp, phái, đang ở đâu",
            "chiến trường (cttl): vào chiến trường Tống Liêu, 3 trận mỗi ngày từ cấp 40; ra: rời trận (tính thua)",
            "đổi thưởng chiến trường (ctdoi): đổi trang bị Đô Thống, Tiên Phong, Tướng Quân, Nguyên Soái bằng điểm tích lũy, vàng, Nữ Oa Tinh Thạch",
        };
    }
}
