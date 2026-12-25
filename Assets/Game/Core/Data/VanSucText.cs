// Chữ hiển thị của Văn Sức (vòng D, docs/thiet-ke/van-suc.md mục 6): thẻ đồ và bảng Văn Sức của Lưu Thi Anh đọc ở đây. Mỗi dòng của món in
// theo tên chỉ số của game (Jx2Attrs.CURVE), điểm công, thủ ngũ hành in theo ELE_NAME và cộng ròng theo hệ trước khi in, nên không lộ khóa
// ea_, ed_ và dòng "tăng công một hệ, giảm công hệ khác" đọc ra đúng phần ròng. Dòng thưởng bộ chưa có hiệu ứng trong game in số gốc JX2.
// Dòng kích hoạt (vòng F3) in lúc kích, xác suất, trị, thời gian, giãn cách theo special_state_config.
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public static partial class VanSuc
    {
        /// <summary>Trị số kiểu thẻ đồ: phần trăm một chữ số lẻ, dấu phẩy (như Jx2Attrs), điểm làm tròn</summary>
        static string Num(double v, bool pct) => pct ? Js.Fixed(Math.Abs(v) * 100, 1).Replace('.', ',') : Grp(Js.Round(Math.Abs(v)));
        /// <summary>Số nguyên có dấu chấm ngăn hàng nghìn như Fmt.Num của giao diện (13.000)</summary>
        static string Grp(double v)
        {
            string s = Js.Num(v); if (s.IndexOf('.') >= 0 || s.IndexOf('e') >= 0) return s;
            int neg = s.StartsWith("-", StringComparison.Ordinal) ? 1 : 0;
            for (int i = s.Length - 3; i > neg; i -= 3) s = s.Substring(0, i) + "." + s.Substring(i);
            return s;
        }
        static string Signed(double v, bool pct) => (v < 0 ? "-" : "+") + Num(v, pct) + (pct ? "%" : "");

        /// <summary>Chữ của một hiệu ứng không phải điểm ngũ hành: tên khóa của game, dấu, trị số</summary>
        static string OwnText(Affix a)
        {
            Jx2Attrs.CURVE.TryGetValue(a.K ?? "", out var d);
            return (d?.Name ?? a.K) + " " + Signed(a.V, d?.Pct ?? false);
        }

        /// <summary>
        /// Chữ của dòng kích hoạt (Affix khóa TRIG_KEY, mã dòng J): "Bị đánh trúng có 20% tăng thủ ngũ hành +36 trong 5 giây, giãn cách 20 giây"
        /// </summary>
        public static string TrigText(Affix a)
        {
            var t = TrigOf(a?.J); if (t == null) return "";
            return (t.On == "hurt" ? "Bị đánh trúng" : "Đánh trúng") + " có " + Js.Num(t.Prob) + "% tăng " + (t.Atk ? "công" : "thủ") + " ngũ hành +" + Grp(Js.Round(a.V))
                + " trong " + Js.Num(Js.Round(t.Dur * 10) / 10) + " giây, giãn cách " + Js.Num(Js.Round(t.CdS * 10) / 10) + " giây";
        }

        /// <summary>
        /// Chữ điểm công (atk) hay thủ ngũ hành theo năm hệ đã cộng ròng: năm hệ bằng nhau in một mục "Công ngũ hành +n"; một hệ khác bốn hệ
        /// còn lại thì in hệ đó rồi "công hệ khác"; còn lại in từng hệ khác 0. null khi mọi hệ bằng 0
        /// </summary>
        public static string EleText(double[] v, bool atk)
        {
            if (v == null) return null;
            int n = v.Length, nz = 0; for (int i = 0; i < n; i++) if (Js.Round(v[i]) != 0) nz++;
            if (nz == 0) return null;
            string pre = atk ? "ea_" : "ed_";
            bool same = true; for (int i = 1; i < n; i++) if (v[i] != v[0]) same = false;
            if (same) return ELE_NAME[pre + "all"] + " " + Signed(v[0], false);
            // Một hệ khác, bốn hệ còn lại bằng nhau (dòng tăng công một hệ, giảm công hệ khác)
            for (int k = 0; k < n; k++)
            {
                double rest = double.NaN; bool ok = true;
                for (int i = 0; i < n && ok; i++) { if (i == k) continue; if (double.IsNaN(rest)) rest = v[i]; else if (v[i] != rest) ok = false; }
                if (!ok || v[k] == rest) continue;
                string s = ELE_NAME[pre + Attrs.ELEMS[k]] + " " + Signed(v[k], false);
                if (Js.Round(rest) != 0) s += ", " + (atk ? "công" : "thủ") + " hệ khác " + Signed(rest, false);
                return s;
            }
            var r = "";
            for (int i = 0; i < n; i++) if (Js.Round(v[i]) != 0) r += (r.Length > 0 ? ", " : "") + ELE_NAME[pre + Attrs.ELEMS[i]] + " " + Signed(v[i], false);
            return r;
        }

        /// <summary>
        /// Chữ của các hiệu ứng list[i..j) (một dòng của món hay một dòng thưởng bộ): hiệu ứng thường theo thứ tự, điểm công rồi điểm thủ
        /// ngũ hành gộp ròng theo hệ, đặt ở chỗ hiệu ứng điểm đầu tiên; các phần nối bằng dấu phẩy
        /// </summary>
        public static string GroupText(IList<Affix> list, int i, int j)
        {
            var parts = new List<string>(); double[] atk = null, def = null; int atAtk = -1, atDef = -1;
            for (int k = i; k < j; k++)
            {
                var a = list[k];
                if (EleKey(a.K, out bool isAtk, out _))
                {
                    if (isAtk) { if (atk == null) { atk = new double[Attrs.ELEMS.Length]; atAtk = parts.Count; parts.Add(null); } }
                    else if (def == null) { def = new double[Attrs.ELEMS.Length]; atDef = parts.Count; parts.Add(null); }
                    AddEle(atk, def, a);
                }
                else parts.Add(a.K == TRIG_KEY ? TrigText(a) : OwnText(a));
            }
            if (atAtk >= 0) parts[atAtk] = EleText(atk, true);
            if (atDef >= 0) parts[atDef] = EleText(def, false);
            var s = ""; foreach (var p in parts) if (!string.IsNullOrEmpty(p)) s += (s.Length > 0 ? ", " : "") + p;
            return s;
        }

        /// <summary>Chữ các dòng thuộc tính của món Văn Sức: hiệu ứng liền nhau cùng mã dòng J, cùng cấp L gộp thành một dòng (ba dòng mỗi món)</summary>
        public static List<string> LineTexts(IList<Affix> list)
        {
            var res = new List<string>(); if (list == null) return res;
            for (int i = 0; i < list.Count;)
            {
                var a = list[i]; int j = i + 1;
                if (a.J != null) while (j < list.Count && list[j].J == a.J && list[j].L == a.L) j++;
                var t = GroupText(list, i, j); if (t.Length > 0) res.Add(t);
                i = j;
            }
            return res;
        }

        /// <summary>
        /// Lời gốc của mã dòng id ở cấp n với số gốc JX2 (a + (n − 1)·b chia 10) thay cho /1, /2, /3: dòng game chưa có hiệu ứng (phá địch,
        /// vô cụ của thưởng bộ). Viết hoa chữ đầu, gọn dấu cách
        /// </summary>
        public static string RawText(string id, int n)
        {
            if (id == null || !ATTRS.TryGetValue(id, out var a)) return id ?? "";
            string s = a.Desc ?? "";
            for (int i = 0; i < a.Effs.Length && i < 3; i++)
            {
                string ph = "/" + (i + 1); int at = s.IndexOf(ph, StringComparison.Ordinal); if (at < 0) continue;
                string v = Js.Num(Js.Round((a.Effs[i].A + (n - 1) * a.Effs[i].B) / RAW_DIV));
                if (at > 0 && char.IsLetter(s[at - 1])) v = " " + v;
                s = s.Substring(0, at) + v + s.Substring(at + ph.Length);
            }
            while (s.Contains("  ")) s = s.Replace("  ", " ");
            s = s.Replace(" ,", ",").Trim();
            return s.Length > 0 ? char.ToUpperInvariant(s[0]) + s.Substring(1) : s;
        }

        /// <summary>Các dòng thưởng của bộ s: chữ và có tác dụng trong game không (dòng chưa có tác dụng in lời gốc kèm số JX2)</summary>
        public static List<(string Text, bool Live)> SuitTexts(VsSuit s)
        {
            var res = new List<(string, bool)>(); if (s == null) return res;
            for (int i = 0; i < s.Attr.Length; i++)
            {
                var aff = Effects(s.Attr[i], s.Lv[i]);
                res.Add(aff.Count > 0 ? (GroupText(aff, 0, aff.Count), true) : (RawText(s.Attr[i], s.Lv[i]), false));
            }
            return res;
        }

        /// <summary>Số món còn hiệu lực thuộc bộ suit đang mặc ở năm ô Văn Sức (thẻ đồ ghi "n/5")</summary>
        public static int SuitWorn(JsMap<Item> equip, double suit, Func<Item, bool> active)
        {
            if (equip == null || !(suit > 0)) return 0;
            int n = 0;
            foreach (var s in SLOTS) { var it = equip[s]; var p = Piece(it?.T); if (p != null && p.Suit == suit && (active == null || active(it))) n++; }
            return n;
        }

        /// <summary>Tên hệ của món (Kim, Mộc, Thủy, Hỏa, Thổ)</summary>
        public static string ElemName(VsPiece p) => p == null ? "" : Attrs.ELEM_NAME[p.Elem] ?? p.Elem;
        /// <summary>Tên phẩm chất của món (Vỡ, Phổ Thông, Vô Hạ, Hoàn Mỹ)</summary>
        public static string QName(double q) => Q_NAME[Math.Max(0, Math.Min(Q_NAME.Length - 1, (int)q))];
        /// <summary>Chữ điểm thủ đúng hệ của món ở cấp cường hóa plus, ví dụ "Thủ Kim +64"</summary>
        public static string FastText(VsPiece p, double plus) => p == null ? "" : ELE_NAME["ed_" + p.Elem] + " +" + Grp(Js.Round(Fastness(p, plus)));
    }
}
