// Bộ icon thay hình code tự vẽ (docs/thiet-ke/giao-dien/icon-code.md): mọi tên ấn trong mã giao diện có tệp Ui/Icons/<tên>.png (ấn
// phai_<id> dựng từ client nằm ngoài git, nên chỉ đòi id là phái bái sư được); luật RULES của UiIcons không che nhau; tên mười phái ra
// đúng ấn phái; mọi tệp của IconArt.HUD có trong Icons/Hud. Runtime không biên dịch được ngoài Unity, nên test đọc mã nguồn như
// TtgPack2Tests.MoiKhoaTranhTrongMaCoTep.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using LacKiem.Data;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class UiIconsTests
    {
        static string UiDir => Path.Combine(TestUtil.RepoRoot(), "Assets", "Game", "Runtime", "UI");
        static string IconDir => Path.Combine(TestUtil.RepoRoot(), "Assets", "Game", "Art", "Ui", "Resources", "Ui", "Icons");
        static string HudDir => Path.Combine(TestUtil.RepoRoot(), "Assets", "Game", "Art", "Icons", "Resources", "Icons", "Hud");

        /// <summary>Phái bái sư được, trừ Tân Thủ: mỗi phái một ấn phai_&lt;id&gt;</summary>
        static IEnumerable<string> Sects => Skills.JOINABLE.Where(s => s != "tanthu");

        /// <summary>Bảng RULES và FALLBACK đọc từ UiIcons.cs (bỏ chú thích dòng trong bảng)</summary>
        static List<(string Key, string Icon)> Rules(out string fallback)
        {
            var src = File.ReadAllText(Path.Combine(UiDir, "UiIcons.cs"));
            int a = src.IndexOf("RULES =", StringComparison.Ordinal), b = src.IndexOf("};", a, StringComparison.Ordinal);
            var blk = Regex.Replace(src.Substring(a, b - a), @"//[^\n]*", "");
            var rules = Regex.Matches(blk, @"\(""((?:[^""\\]|\\.)+)"",\s*""([a-z0-9_]+)""\)").Cast<Match>()
                .Select(m => (m.Groups[1].Value, m.Groups[2].Value)).ToList();
            fallback = Regex.Match(src, @"FALLBACK = ""(\w+)""").Groups[1].Value;
            Assert.Greater(rules.Count, 100, "đọc được bảng RULES");
            return rules;
        }

        /// <summary>Bản sao UiIcons.For: sửa một bên thì sửa cả hai</summary>
        static string For(List<(string Key, string Icon)> rules, string fallback, string text)
        {
            string t = text.Trim().ToLowerInvariant();
            foreach (var (k, ic) in rules)
                if (k[0] == '=' ? t == k.Substring(1) : t.StartsWith(k, StringComparison.Ordinal)) return ic;
            return fallback;
        }

        static bool HasIcon(string name) => File.Exists(Path.Combine(IconDir, name + ".png"));

        [Test]
        public void MoiTenAnTrongMaCoTep()
        {
            var used = new List<(string Where, string Name)>();
            used.AddRange(Rules(out var fb).Select(r => ("RULES " + r.Key, r.Icon)));
            used.Add(("FALLBACK", fb));
            used.AddRange(Scan());
            Assert.Greater(used.Count, 180, "quét được tên ấn trong mã");
            var bad = new SortedSet<string>(StringComparer.Ordinal);
            foreach (var (w, n) in used)
            {
                if (n.StartsWith("phai_", StringComparison.Ordinal)) { if (!Sects.Contains(n.Substring(5))) bad.Add(w + ": " + n + " (không phải phái bái sư được)"); }
                else if (!HasIcon(n)) bad.Add(w + ": " + n);
            }
            CollectionAssert.IsEmpty(bad, "tên ấn không có tệp Ui/Icons: " + string.Join("; ", bad));
        }

        [Test]
        public void LuatKhongCheNhau()
        {
            // Luật i che luật j (i đứng trước j) khi mọi chữ khớp j cũng khớp i: luật dài phải đứng trước luật ngắn cùng phần đầu
            var rules = Rules(out _);
            var bad = new List<string>();
            for (int j = 0; j < rules.Count; j++)
            {
                string kj = rules[j].Key, tj = kj[0] == '=' ? kj.Substring(1) : kj;
                for (int i = 0; i < j; i++)
                {
                    string ki = rules[i].Key;
                    bool hit = ki[0] == '=' ? kj[0] == '=' && tj == ki.Substring(1) : tj.StartsWith(ki, StringComparison.Ordinal);
                    if (hit) { bad.Add($"\"{ki}\" che \"{kj}\""); break; }
                }
            }
            CollectionAssert.IsEmpty(bad, string.Join("; ", bad));
        }

        [Test]
        public void LuatTenPhai()
        {
            var rules = Rules(out var fb);
            Assert.AreEqual(10, Sects.Count(), "mười phái bái sư được");
            foreach (var s in Sects)
            {
                var name = Skills.SECTS[s]?.Name;
                Assert.IsFalse(string.IsNullOrEmpty(name), "tên phái " + s);
                Assert.AreEqual("phai_" + s, For(rules, fb, name), "nút " + name);
            }
        }

        [Test]
        public void IconHudCoTep()
        {
            var src = File.ReadAllText(Path.Combine(UiDir, "IconArt.cs"));
            int a = src.IndexOf("HUD = new", StringComparison.Ordinal), b = src.IndexOf("};", a, StringComparison.Ordinal);
            var hud = Regex.Matches(src.Substring(a, b - a), @"\[""(\w+)""\]\s*=\s*""(\w+)""").Cast<Match>().ToList();
            Assert.Greater(hud.Count, 20, "đọc được bảng HUD");
            var miss = hud.Where(m => !File.Exists(Path.Combine(HudDir, m.Groups[2].Value + ".png"))).Select(m => m.Groups[1].Value + " → " + m.Groups[2].Value).ToList();
            CollectionAssert.IsEmpty(miss, "icon HUD thiếu tệp: " + string.Join(", ", miss));
            // Ấn phái nằm ngoài git: máy chưa chạy ghep-client.py thì không có tệp nào (UiIcons.Get lùi về bai_su); đã có một tệp thì phải đủ mười,
            // để bắt lượt chạy bị dở
            if (Directory.GetFiles(IconDir, "phai_*.png").Length > 0)
            {
                var lack = Sects.Where(s => !HasIcon("phai_" + s)).ToList();
                CollectionAssert.IsEmpty(lack, "thiếu ấn phái: " + string.Join(", ", lack));
            }
        }

        /* ---------- Quét tên ấn truyền thẳng trong Runtime/UI ---------- */

        /// <summary>Hàm có tham số tên ấn: vị trí các tham số string icon (hay act), số đối số ít nhất và nhiều nhất</summary>
        sealed class Sig { public HashSet<int> Pos = new HashSet<int>(); public int Min, Max; }

        static readonly Regex SIMPLE = new Regex(@"^""[a-z][a-z0-9_]*""$");
        static readonly Regex DECL = new Regex(@"\b(\w+)\s*\(([^()]*\bstring\s+(?:icon|act)\b[^()]*)\)\s*(?:=>|\{|\n)");
        static readonly Regex CALL = new Regex(@"(?<![\w.])(?:[\w.]+\.)?(\w+)\s*\(");
        static readonly Regex LIT = new Regex(@"^(?:(icon|act)\s*:\s*)?""([a-z][a-z0-9_]*)""$");

        /// <summary>
        /// Gom tên ấn: đối số là chuỗi trọn vẹn ở đúng vị trí tham số string icon (hay act) của hàm khai báo trong Runtime/UI, đối số đặt tên
        /// icon:, act: của các hàm ấy, và bộ S_TABS. Bỏ TheLucView*, TtgUi* (tranh riêng của Tiểu Thế Giới). Hàm không public chỉ tính lời gọi
        /// trong cùng tệp; cùng tên thì chọn theo số đối số (ChanVoPanel có hai hàm cục bộ tên S).
        /// </summary>
        static List<(string Where, string Name)> Scan()
        {
            var files = Directory.GetFiles(UiDir, "*.cs", SearchOption.AllDirectories)
                .Where(f => !Regex.IsMatch(Path.GetFileName(f), @"^(TheLucView|TtgUi|TtgIsland|TtgArt)")).ToList();
            var texts = files.ToDictionary(f => f, f => Strip(File.ReadAllText(f)));
            // khóa phạm vi: "" là public (gọi được từ mọi tệp), còn lại là đường dẫn tệp
            var funcs = new Dictionary<string, Dictionary<string, List<Sig>>>();
            foreach (var kv in texts)
                foreach (Match m in DECL.Matches(kv.Value))
                {
                    string f = kv.Key, s = kv.Value;
                    var ps = Split(m.Groups[2].Value);
                    var sig = new Sig { Max = ps.Count };
                    for (int i = 0; i < ps.Count; i++)
                    {
                        if (Regex.IsMatch(ps[i], @"\bstring\s+(icon|act)\b")) sig.Pos.Add(i);
                        if (ps[i].StartsWith("params ", StringComparison.Ordinal)) sig.Max = int.MaxValue;
                        else if (!ps[i].Contains("=")) sig.Min++;
                    }
                    int ls = s.LastIndexOf('\n', Math.Max(0, m.Index - 1)) + 1;
                    bool pub = Regex.IsMatch(s.Substring(ls, m.Index - ls), @"\b(public|internal)\b");
                    string name = m.Groups[1].Value, scope = pub ? "" : f;
                    if (!funcs.TryGetValue(name, out var byScope)) funcs[name] = byScope = new Dictionary<string, List<Sig>>();
                    if (!byScope.TryGetValue(scope, out var list)) byScope[scope] = list = new List<Sig>();
                    list.Add(sig);
                }
            var used = new List<(string, string)>();
            foreach (var kv in texts)
            {
                string f = kv.Key, s = kv.Value, where0 = Path.GetFileName(f);
                foreach (Match m in CALL.Matches(s))
                {
                    if (!funcs.TryGetValue(m.Groups[1].Value, out var byScope)) continue;
                    var args = Args(s, m.Index + m.Length - 1);
                    int n = args.Count;
                    var fit = (byScope.TryGetValue(f, out var own) ? own : new List<Sig>()).Where(g => n >= g.Min && n <= g.Max).ToList();
                    if (fit.Count == 0 && byScope.TryGetValue("", out var pub)) fit = pub.Where(g => n >= g.Min && n <= g.Max).ToList();
                    if (fit.Count == 0) continue;
                    string where = where0 + ":" + (Count(s, m.Index) + 1) + " " + m.Groups[1].Value;
                    for (int i = 0; i < n; i++)
                    {
                        var lm = LIT.Match(args[i]);
                        if (!lm.Success) continue;
                        if (lm.Groups[1].Success || fit.Any(g => g.Pos.Contains(i))) used.Add((where, lm.Groups[2].Value));
                    }
                }
                foreach (Match m in Regex.Matches(s, @"S_TABS\s*=\s*\{(.*?)\};", RegexOptions.Singleline))
                    foreach (Match t in Regex.Matches(m.Groups[1].Value, @"\(""\w+"",\s*""([a-z][a-z0-9_]*)"""))
                        used.Add((where0 + " S_TABS", t.Groups[1].Value));
            }
            return used;
        }

        static int Count(string s, int end) { int c = 0; for (int i = 0; i < end; i++) if (s[i] == '\n') c++; return c; }

        /// <summary>Tách danh sách tham số theo dấu phẩy cấp ngoài cùng (bỏ qua dấu phẩy trong &lt;&gt;, (), [])</summary>
        static List<string> Split(string ps)
        {
            var res = new List<string>(); int depth = 0; var cur = new StringBuilder();
            foreach (char c in ps)
            {
                if (c == '<' || c == '(' || c == '[') depth++;
                else if (c == '>' || c == ')' || c == ']') depth--;
                if (c == ',' && depth == 0) { res.Add(cur.ToString().Trim()); cur.Clear(); continue; }
                cur.Append(c);
            }
            if (cur.ToString().Trim().Length > 0) res.Add(cur.ToString().Trim());
            return res;
        }

        /// <summary>Đối số cấp đầu của lời gọi có dấu mở ngoặc ở vị trí k</summary>
        static List<string> Args(string s, int k)
        {
            var res = new List<string>(); int depth = 0; var cur = new StringBuilder();
            for (int i = k; i < s.Length; i++)
            {
                char c = s[i];
                if (c == '(' || c == '[' || c == '{') { if (++depth == 1) continue; }
                else if (c == ')' || c == ']' || c == '}')
                {
                    if (--depth == 0) { var last = cur.ToString().Trim(); if (last.Length > 0 || res.Count > 0) res.Add(last); return res; }
                }
                else if (c == ',' && depth == 1) { res.Add(cur.ToString().Trim()); cur.Clear(); continue; }
                cur.Append(c);
            }
            return res;
        }

        /// <summary>
        /// Thay chú thích, ký tự và chuỗi bằng khoảng trắng (giữ xuống dòng để đếm dòng); chỉ giữ chuỗi gọn dạng "ten_an". Chuỗi có lỗ $"…{…}…"
        /// thì bỏ qua cả phần trong lỗ.
        /// </summary>
        static string Strip(string src)
        {
            var o = new StringBuilder(src.Length); int i = 0, n = src.Length;
            void Blank(int from, int to) { for (int k = from; k < to; k++) o.Append(src[k] == '\n' ? '\n' : ' '); }
            while (i < n)
            {
                char c = src[i];
                if (c == '/' && i + 1 < n && (src[i + 1] == '/' || src[i + 1] == '*'))
                {
                    int j = src[i + 1] == '/' ? src.IndexOf('\n', i) : src.IndexOf("*/", i + 2, StringComparison.Ordinal);
                    j = j < 0 ? n : src[i + 1] == '/' ? j : j + 2;
                    Blank(i, j); i = j; continue;
                }
                if (c == '\'')
                {
                    int j = i + 1; while (j < n && src[j] != '\'') j += src[j] == '\\' ? 2 : 1;
                    j = Math.Min(n, j + 1); Blank(i, j); i = j; continue;
                }
                int pre = -1;
                if (c == '"') pre = 0;
                else if ((c == '@' || c == '$') && i + 1 < n && src[i + 1] == '"') pre = 1;
                else if ((c == '@' || c == '$') && i + 2 < n && (src[i + 1] == '@' || src[i + 1] == '$') && src[i + 1] != c && src[i + 2] == '"') pre = 2;
                if (pre < 0) { o.Append(c); i++; continue; }
                string p = src.Substring(i, pre);
                bool verb = p.Contains("@"), interp = p.Contains("$");
                int e = i + pre + 1, depth = 0;
                while (e < n)
                {
                    char ch = src[e];
                    if (interp && depth == 0 && ch == '{')
                    {
                        if (e + 1 < n && src[e + 1] == '{') { e += 2; continue; }
                        depth = 1; e++; continue;
                    }
                    if (depth > 0)
                    {
                        if (ch == '{') depth++;
                        else if (ch == '}') depth--;
                        else if (ch == '"') { int k = e + 1; while (k < n && src[k] != '"') k += src[k] == '\\' ? 2 : 1; e = k; }
                        e++; continue;
                    }
                    if (!verb && ch == '\\') { e += 2; continue; }
                    if (ch == '"')
                    {
                        if (verb && e + 1 < n && src[e + 1] == '"') { e += 2; continue; }
                        break;
                    }
                    e++;
                }
                int end = Math.Min(n, e + 1);
                string lit = src.Substring(i, end - i);
                if (SIMPLE.IsMatch(lit)) o.Append(lit);
                else { o.Append('"'); Blank(i + 1, end - 1); o.Append('"'); }
                i = end;
            }
            return o.ToString();
        }
    }
}
