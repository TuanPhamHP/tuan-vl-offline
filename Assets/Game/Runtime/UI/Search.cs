using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Tìm kiếm thông minh cho các bảng (chủ dự án 22/12/2026, bảng Bản đồ): không dấu, không phân biệt hoa thường. Gõ thường thì mỗi
    /// từ phải khớp một trong ba cách: nằm trong tên (đã bỏ dấu, kể cả viết liền "tuyenchau"), là chữ đầu các tiếng ("btc" ra Bắc Tuyền
    /// Châu), hoặc là số nằm trong dải cấp của mục ("20" ra map cấp 1 đến 20). Gõ có ký tự regex (. * ? + ^ $ | ( ) [ ] { } \) thì chạy
    /// regex trên tên đã bỏ dấu; regex sai thì quay về cách gõ thường.
    /// </summary>
    public static class Search
    {
        static readonly Dictionary<char, char> FOLD = new Dictionary<char, char>();
        static Search()
        {
            void Add(string from, char to) { foreach (var c in from) { FOLD[c] = to; FOLD[char.ToUpperInvariant(c)] = to; } }
            Add("àáạảãâầấậẩẫăằắặẳẵ", 'a'); Add("èéẹẻẽêềếệểễ", 'e'); Add("ìíịỉĩ", 'i'); Add("òóọỏõôồốộổỗơờớợởỡ", 'o');
            Add("ùúụủũưừứựửữ", 'u'); Add("ỳýỵỷỹ", 'y'); Add("đ", 'd');
        }

        /// <summary>Bỏ dấu tiếng Việt, đ thành d, chữ thường</summary>
        public static string Fold(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            var b = new StringBuilder(s.Length);
            foreach (var c in s) b.Append(FOLD.TryGetValue(c, out var f) ? f : char.ToLowerInvariant(c));
            return b.ToString();
        }

        static readonly Regex META = new Regex(@"[.*?+^$|()\[\]{}\\]");
        static readonly Dictionary<string, Regex> rx = new Dictionary<string, Regex>();

        /// <summary>Có khớp truy vấn q không; lo, hi là dải cấp của mục (null là mục không có cấp)</summary>
        public static bool Match(string q, string name, double? lo = null, double? hi = null)
        {
            var fq = Fold(q).Trim(); if (fq.Length == 0) return true;
            var fn = Fold(name);
            if (META.IsMatch(fq))
            {
                if (!rx.TryGetValue(fq, out var r))
                {
                    try { r = new Regex(fq, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant); }
                    catch (System.ArgumentException) { r = null; }
                    rx[fq] = r;
                }
                if (r != null) return r.IsMatch(fn);
            }
            string joined = fn.Replace(" ", ""), init = Initials(fn);
            foreach (var t in fq.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries))
            {
                if (t == "cap") continue; // "cấp 20" như "20"
                if (fn.Contains(t) || joined.Contains(t) || init.StartsWith(t)) continue;
                if (lo.HasValue && hi.HasValue && double.TryParse(t, out var v) && v >= lo.Value && v <= hi.Value) continue;
                return false;
            }
            return true;
        }

        static string Initials(string fn)
        {
            var b = new StringBuilder();
            foreach (var w in fn.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries)) b.Append(w[0]);
            return b.ToString();
        }

        /// <summary>Ô tìm kiếm kiểu kiếm hiệp (khung thẻ phái, UiArt.Field) cho đầu danh sách: chữ gợi ý, gõ tới đâu gọi changed tới đó</summary>
        public static VisualElement Field(string value, string hint, System.Action<string> changed)
        {
            var f = new TextField { value = value ?? "" };
            f.textEdition.placeholder = hint; f.textEdition.hidePlaceholderOnFocus = true;
            f.textSelection.cursorColor = C("#e8c46a"); f.textSelection.selectionColor = C("#c9a24a", 0.45f);
            f.style.fontSize = 13;
            f.RegisterValueChangedCallback(e => changed(e.newValue));
            var box = UiArt.Field(f, "Tìm"); box.style.marginBottom = 6;
            return box;
        }
    }
}
