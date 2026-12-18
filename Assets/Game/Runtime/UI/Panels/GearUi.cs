using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>Phần dựng dùng chung của các bảng đồ và cửa hàng: ô đồ, thẻ đồ, túi tiền, dòng báo lỗi (port gọn từ gear.ts, pots.ts).</summary>
    static class GearUi
    {
        public const string RED = "#ff8a76", DIM = "#bfb4a0", TX = "#f6ead0", GOLD = "#e8c46a", UP = "#8fe07a", WARN = "#ffb04a";

        /// <summary>Phần trăm kiểu Việt: 12,5%</summary>
        public static string Pct(double v) => Js.Fixed(v * 100, 1).Replace('.', ',') + "%";

        public static Label Lq(string t, double q, int size = 14, bool bold = false)
        {
            var l = Lbl(t, size, null, bold); l.style.color = Fmt.QColor(q); return l;
        }

        /// <summary>Tên loại: tên loại vũ khí hoặc tên ô</summary>
        public static string TypeName(Item it)
        {
            if (it.Slot == "weapon" && !string.IsNullOrEmpty(it.WeaponType)) { var w = Equipment.WEAPON_TYPES[it.WeaponType]; if (w != null) return w.Name; }
            return Items.SLOT_NAME[it.Slot] ?? it.Slot;
        }

        /// <summary>Chỉ số gốc đã nhân cường hóa (baseOf của gear.ts); k: atk, def, hp</summary>
        public static double BaseOf(Item it, string k)
        {
            if (it == null) return 0;
            double v = k == "atk" ? it.Atk : k == "def" ? it.Def : it.Hp;
            return Js.Round(v * Items.PlusMul(it.Plus));
        }

        public static string NameOf(Item it) => Items.ItemName(it) + (it.Plus > 0 ? " +" + Fmt.Num(it.Plus) : "");

        /// <summary>Dòng ba cột: nhãn, giá trị, chênh lệch</summary>
        public static VisualElement KV3(string k, string v, double? d = null, string vcol = TX)
        {
            var r = Row(); r.style.justifyContent = Justify.SpaceBetween; r.style.marginBottom = 2;
            r.Add(Lbl(k, 13, DIM));
            var right = Row(); right.Add(Lbl(v, 13, vcol));
            if (d != null && d.Value != 0)
            {
                var e = Lbl(d.Value > 0 ? $"  ▲ +{Fmt.Num(d.Value)}" : $"  ▼ {Fmt.Num(d.Value)}", 13, d.Value > 0 ? UP : RED, true);
                right.Add(e);
            }
            r.Add(right); return r;
        }

        /// <summary>
        /// Thẻ đồ theo thứ tự mục 2 của giao-dien/trang-bi.md: tên, phẩm chất, loại, chỉ số gốc, điều kiện, dòng thuộc tính, lời dẫn, độ bền và giá, nút.
        /// cmp: món cùng ô đang mặc để tính chênh lệch (hasCmp = false thì không so). power: chênh lệch lực chiến nếu mặc.
        /// </summary>
        public static VisualElement Card(Game g, Item it, string head = null, bool compact = false, bool hasCmp = false, Item cmp = null, double? power = null, params VisualElement[] acts)
        {
            var c = g.C; string why = Chars.InactiveWhy(c, it); var look = Items.ItemLook(it);
            var box = Box(10, "#1b1410", 0.96f); box.style.marginBottom = 6;
            box.style.borderLeftColor = box.style.borderRightColor = box.style.borderTopColor = box.style.borderBottomColor = Fmt.QColor(it.Q);
            if (head != null) { var h = Lbl(head, 12, GOLD, true); h.style.marginBottom = 3; box.Add(h); }
            box.Add(Lq(NameOf(it), it.Q, compact ? 15 : 17, true));
            var ql = Lq(Items.Q_NAME[(int)it.Q], it.Q, 12); ql.style.marginBottom = 5; box.Add(ql);
            box.Add(KV3("Loại", $"{TypeName(it)}, cấp {Fmt.Num(it.Lvl)}"));
            foreach (var (k, n) in BASE)
            {
                double v = BaseOf(it, k); if (v == 0) continue;
                box.Add(KV3(n, Fmt.Num(v), hasCmp ? v - BaseOf(cmp, k) : (double?)null));
            }
            if (power != null && !compact)
                box.Add(KV3("Lực chiến", power.Value > 0 ? "mạnh hơn" : power.Value < 0 ? "yếu hơn" : "như cũ", power.Value, power.Value > 0 ? UP : power.Value < 0 ? RED : TX));
            if (!compact)
            {
                if (it.Slot == "weapon" && !string.IsNullOrEmpty(it.WeaponType))
                    box.Add(Lbl((why == Chars.WHY_WEAPON ? "✕" : "✓") + " Loại vũ khí: " + TypeName(it).ToLowerInvariant(), 13, why == Chars.WHY_WEAPON ? RED : UP));
                if (why == Chars.WHY_BROKEN) box.Add(Lbl("✕ Đã hỏng, không có tác dụng. Về thợ rèn sửa.", 13, RED));
            }
            if (it.Affix != null && it.Affix.Count > 0)
            {
                var sep = new VisualElement(); sep.style.height = 1; sep.style.marginTop = sep.style.marginBottom = 4; sep.style.backgroundColor = C(GOLD, 0.3f); box.Add(sep);
                foreach (var a in it.Affix) box.Add(Lbl(Items.FmtAffix(a), 13, "#9fd0ff"));
            }
            if (!compact && look != null && !string.IsNullOrEmpty(look.Desc))
            {
                var lore = Lbl(look.Desc, 12, "#cbbd9c"); lore.style.unityFontStyleAndWeight = FontStyle.Italic; lore.style.marginTop = 6; box.Add(lore);
            }
            var foot = Row(); foot.style.marginTop = 6; foot.style.justifyContent = Justify.SpaceBetween;
            var dl = Lbl($"Độ bền {Fmt.Num(it.Dur)}/{Fmt.Num(it.DurMax)}", 12, it.Dur <= 0 ? RED : it.Dur < it.DurMax * 0.2 ? WARN : DIM);
            foot.Add(dl);
            if (!compact) foot.Add(Lbl("Bán " + Fmt.Money(Items.SellPrice(it)), 12, DIM));
            box.Add(foot);
            var bar = Meter((float)(it.DurMax > 0 ? it.Dur / it.DurMax : 0), it.Dur <= 0 ? RED : "#c9a24a", 220, 5); bar.style.marginTop = 2; box.Add(bar);
            if (acts != null && acts.Length > 0)
            {
                var r = Row(true); r.style.marginTop = 6;
                foreach (var a in acts) if (a != null) r.Add(a);
                box.Add(r);
            }
            return box;
        }

        static readonly (string, string)[] BASE = { ("atk", "Công lực"), ("def", "Phòng thủ"), ("hp", "Sinh lực") };

        /// <summary>Ô đồ trong lưới túi: tên màu phẩm chất, cấp, +cường hóa, ▲ mạnh hơn, ⚠ chưa có hiệu lực</summary>
        public static Button Cell(Game g, Item it, bool sel, bool better, Action click)
        {
            string why = Chars.InactiveWhy(g.C, it);
            var b = Btn("", click, sel ? "#4a3418" : "#1d1612", 12);
            b.style.width = 112; b.style.height = 64; b.style.flexDirection = FlexDirection.Column;
            b.style.alignItems = Align.FlexStart; b.style.justifyContent = Justify.SpaceBetween; b.style.overflow = Overflow.Hidden;
            b.style.paddingLeft = b.style.paddingRight = 6; b.style.paddingTop = b.style.paddingBottom = 4;
            var qc = Fmt.QColor(it.Q); qc.a = sel ? 1 : 0.75f;
            b.style.borderLeftColor = b.style.borderRightColor = b.style.borderTopColor = b.style.borderBottomColor = qc;
            if (sel) b.style.borderLeftWidth = b.style.borderRightWidth = b.style.borderTopWidth = b.style.borderBottomWidth = 2;
            var nm = Lq(Items.ItemName(it), it.Q, 12, true); nm.style.unityTextAlign = TextAnchor.UpperLeft; b.Add(nm);
            var r = Row(); r.style.width = Length.Percent(100); r.style.justifyContent = Justify.SpaceBetween;
            r.Add(Lbl($"cấp {Fmt.Num(it.Lvl)}" + (it.Plus > 0 ? $"  +{Fmt.Num(it.Plus)}" : ""), 11, DIM));
            if (better) r.Add(Lbl("▲", 13, UP, true)); else if (why != null) r.Add(Lbl("⚠", 13, WARN, true));
            b.Add(r);
            return b;
        }

        /// <summary>Túi tiền: tiền, linh thạch, tinh thiết</summary>
        public static VisualElement Purse(Game g, bool stones = true, bool iron = true)
        {
            var c = g.C; var r = Row(true); r.style.marginBottom = 6;
            void Add1(string k, string v, string col) { var e = Row(); e.style.marginRight = 16; e.Add(Lbl(k + " ", 13, DIM)); e.Add(Lbl(v, 14, col, true)); r.Add(e); }
            Add1("Tiền", Fmt.Money(c.Money), "#ffe6a8");
            if (iron) Add1("Tinh thiết", Fmt.Num(c.Iron), "#d8d2c6");
            if (stones) { Add1("Linh thạch", Fmt.Num(c.LsT), "#9ff0ff"); Add1("Linh thạch khóa", Fmt.Num(c.LsK), "#7fc8d8"); }
            return r;
        }

        /// <summary>Số bình thuốc theo phẩm cấp, một dòng cho sinh lực, một dòng cho nội lực</summary>
        public static VisualElement PotLines(Game g)
        {
            var c = g.C; var col = new VisualElement { pickingMode = PickingMode.Ignore };
            foreach (var k in new[] { "hp", "mp" })
            {
                var r = Row(true); r.Add(Lbl(k == "hp" ? "Thuốc sinh lực: " : "Thuốc nội lực: ", 13, DIM));
                var row = c.Pots[k]; bool any = false;
                for (int t = 0; t < Economy.POT_TIERS; t++)
                {
                    double n = row != null && t < row.Count ? row[t] : 0; if (n <= 0) continue; any = true;
                    var l = Lbl($"{Economy.POT_GRADE[t]} {Fmt.Num(n)}   ", 13, Items.POT_COLOR[t], true); r.Add(l);
                }
                if (!any) r.Add(Lbl("hết", 13, RED));
                col.Add(r);
            }
            return col;
        }

        /// <summary>Lời NPC, chữ nghiêng</summary>
        public static Label Say(string t) { var l = Lbl(t, 14, "#efe6d4"); l.style.unityFontStyleAndWeight = FontStyle.Italic; l.style.marginBottom = 6; return l; }

        public static Label Dim(string t, int size = 12) { var l = Lbl(t, size, DIM); l.style.marginTop = 4; return l; }

        /// <summary>Nút đổi màu khi đang chọn</summary>
        public static Button Toggle(string text, bool on, Action fn) => Btn(text, fn, on ? "#5a4020" : "#24201a", 13);

        public static Button Disable(Button b, bool on) { b.SetEnabled(on); if (!on) b.style.opacity = 0.5f; return b; }

        /// <summary>Hàng đặt con sát đầu (không căn giữa theo chiều dọc), cho bố cục hai cột</summary>
        public static VisualElement Cols()
        {
            var r = new VisualElement { pickingMode = PickingMode.Ignore };
            r.style.flexDirection = FlexDirection.Row; r.style.alignItems = Align.FlexStart; r.style.flexShrink = 1;
            return r;
        }

        public static ScrollView ScrollMax(float maxH)
        {
            var s = Scroll(); s.style.maxHeight = maxH; return s;
        }

        /// <summary>Món có mạnh hơn đồ đang mặc không (theo lực chiến)</summary>
        public static bool Better(LacKiem.Sim.Char c, Item it, double now) => Chars.PowerWith(c, it) > now;

        /// <summary>Các món trong túi có phẩm chất ≤ q và không mạnh hơn đồ đang mặc (bản sao danh sách, để bán, phân giải trong vòng lặp)</summary>
        public static List<Item> Junk(LacKiem.Sim.Char c, double q)
        {
            double now = Chars.CharPower(c); var r = new List<Item>();
            foreach (var it in c.Bag) if (it.Q <= q && Chars.PowerWith(c, it) <= now) r.Add(it);
            return r;
        }
    }

    /// <summary>Lớp nền cho bảng đồ và cửa hàng: dòng báo lỗi đỏ, gói lệnh rồi vẽ lại</summary>
    public abstract class GearPanelBase : GamePanel
    {
        protected string Msg, Note;

        public override void OnOpen(Game g) { Msg = null; Note = null; }

        /// <summary>Chạy một lệnh của Game rồi vẽ lại bảng ngay</summary>
        protected Action Act(Action fn) => () => { Msg = null; Note = null; fn(); Host.Refresh(); };
        protected void Fail(string why) { Msg = why; }

        protected void AddMsg()
        {
            if (!string.IsNullOrEmpty(Msg)) { var l = Lbl(Msg, 14, GearUi.RED, true); l.style.marginTop = 4; Body.Add(l); }
            if (!string.IsNullOrEmpty(Note)) { var l = Lbl(Note, 14, GearUi.UP); l.style.marginTop = 4; Body.Add(l); }
        }

        /// <summary>Cửa hàng: đứng xa NPC thì nhắc và cho nút đi tới</summary>
        protected void NearOr(Game g, string role, string npcId, string name)
        {
            if (g.Near(role)) return;
            var r = Row(true); r.style.marginBottom = 6;
            r.Add(Lbl($"Đang đứng xa {name}, lại gần mới giao dịch được.", 14, GearUi.RED));
            r.Add(Btn("Đi tới", () => g.GoNpc(npcId), "#3a2a1a", 13));
            Body.Add(r);
        }
    }
}
