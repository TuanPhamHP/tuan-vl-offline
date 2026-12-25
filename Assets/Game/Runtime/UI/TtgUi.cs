using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Khung giao diện chung của Tiểu Thế Giới (docs/thiet-ke/giao-dien/tieu-the-gioi.md mục 4): bảng bên phải hẹp 640 hay rộng 1.010
    /// (rộng thì 700 bên trái là tranh cảnh trong), khối con, nút hình 92, thẻ tab hình, ô viền theo phẩm, thanh tiến độ. Màn chuẩn
    /// 1710 × 842 đơn vị UI; chữ nhỏ nhất 17 đơn vị.
    /// </summary>
    public static class TtgUi
    {
        public const string BG = "#120f28", EDGE = "#c99a3e", BLOCK = "#1b1738", BLOCK_EDGE = "#40356b", TEXT = "#f2ead8", TITLE = "#ffe3a0",
            HOT = "#8fe6ff", GOOD = "#6fe0a0", BAD = "#ff8a7a", DIM = "#a89fc4", BTN_EDGE = "#6c5aa3", MAIN_BG = "#6b4a1c", MAIN_EDGE = "#ffd97a";
        public const float NARROW = 640, WIDE = 1010, PIC = 700, BTN = 92, ICON = 62;
        public const int FS_MIN = 17;

        public static Color C(string h, float a = 1) => Ui.C(h, a);

        /// <summary>Chữ thường (không nhỏ hơn FS_MIN); khoảng trắng đầu chữ thành lề trái, vì WhiteSpace.Normal nuốt mất nó</summary>
        public static Label Txt(string t, int size = 18, string col = TEXT, bool bold = false)
        {
            int sp = 0; while (t != null && sp < t.Length && t[sp] == ' ') sp++;
            size = Math.Max(FS_MIN, size);
            var l = Ui.Lbl(sp > 0 ? t.Substring(sp) : t, size, col, bold); l.style.whiteSpace = WhiteSpace.Normal;
            if (sp > 0) l.style.marginLeft = sp * size * 0.3f;
            return l;
        }
        public static Label Title(string t, int size = 24) => Txt(t, size, TITLE, true);

        /// <summary>Bảng bên phải: nền tối, viền trái vàng 2,5; wide thì rộng 1.010. Trả bảng, nội dung đặt vào Body (cuộn được)</summary>
        public static VisualElement Panel(bool wide, out VisualElement body)
        {
            var p = new VisualElement { pickingMode = PickingMode.Position };
            p.style.position = Position.Absolute; p.style.right = 0; p.style.top = 0; p.style.bottom = 0; p.style.width = wide ? WIDE : NARROW;
            p.style.backgroundColor = C(BG, 0.97f); p.style.borderLeftWidth = 2.5f; p.style.borderLeftColor = C(EDGE);
            p.style.paddingLeft = p.style.paddingRight = 22; p.style.paddingTop = 18; p.style.paddingBottom = 18;
            var sc = Ui.Scroll(); body = sc.contentContainer; p.Add(sc);
            return p;
        }

        /// <summary>Khối con: nền #1b1738, viền #40356b, bo 12</summary>
        public static VisualElement Block(float pad = 16)
        {
            var b = new VisualElement { pickingMode = PickingMode.Ignore };
            b.style.backgroundColor = C(BLOCK); Ui.Border(b, BLOCK_EDGE, 1, 1.5f); Ui.Radius(b, 12);
            b.style.paddingLeft = b.style.paddingRight = pad; b.style.paddingTop = b.style.paddingBottom = pad * 0.8f; b.style.marginBottom = 14;
            return b;
        }

        /// <summary>Tranh vẽ kín một ô (ScaleToFit), không nhận chạm</summary>
        public static VisualElement Pic(Texture2D t, float w, float h, ScaleMode mode = ScaleMode.ScaleToFit)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore };
            e.style.width = w; e.style.height = h; e.style.flexShrink = 0;
            if (t != null) e.style.backgroundImage = new StyleBackground(t);
            e.style.unityBackgroundScaleMode = mode; return e;
        }

        /// <summary>Tranh theo tên trong gói tranh-ttg</summary>
        public static VisualElement Pic(string name, float w, float h, ScaleMode mode = ScaleMode.ScaleToFit) => Pic(TtgArt.Tex(name), w, h, mode);

        /// <summary>
        /// Nút hình 92 × 92: hình nut_* 62 và một tới hai chữ ở dưới; main là nút chính nền vàng nâu; badge là số ở chấm đỏ góc trên phải
        /// (0 thì không hiện); lockWhy khác null thì nút mờ 45%, chạm hiện lý do qua say. Giữ lâu hiện tên đầy đủ (full) qua say
        /// </summary>
        public static VisualElement IconBtn(string icon, string label, Action fn, Action<string> say, bool main = false, int badge = 0, string lockWhy = null, string full = null)
        {
            var b = new VisualElement { pickingMode = PickingMode.Position };
            b.style.width = BTN; b.style.height = BTN; b.style.flexShrink = 0; b.style.marginLeft = b.style.marginRight = 5; b.style.marginTop = b.style.marginBottom = 5;
            b.style.backgroundColor = C(main ? MAIN_BG : BLOCK); Ui.Border(b, main ? MAIN_EDGE : BTN_EDGE, 1, 2); Ui.Radius(b, 14);
            b.style.alignItems = Align.Center; b.style.justifyContent = Justify.FlexStart; b.style.paddingTop = 4;
            var ic = Pic(icon, ICON, ICON); b.Add(ic);
            if (!string.IsNullOrEmpty(label))
            {
                var l = Ui.Lbl(label, FS_MIN, TEXT, true); l.style.unityTextAlign = TextAnchor.MiddleCenter; l.style.whiteSpace = WhiteSpace.NoWrap; l.style.marginTop = -2; b.Add(l);
            }
            if (badge > 0)
            {
                var d = Ui.Lbl(badge > 99 ? "99+" : badge.ToString(), FS_MIN, "#ffffff", true); d.style.position = Position.Absolute; d.style.right = -8; d.style.top = -8;
                d.style.minWidth = 28; d.style.height = 28; d.style.unityTextAlign = TextAnchor.MiddleCenter; d.style.backgroundColor = C("#d8342c"); Ui.Radius(d, 14);
                d.style.paddingLeft = d.style.paddingRight = 5; b.Add(d);
            }
            if (lockWhy != null) b.style.opacity = 0.45f;
            float down = -1;
            b.RegisterCallback<PointerDownEvent>(_ => down = Time.unscaledTime);
            b.RegisterCallback<PointerUpEvent>(_ =>
            {
                bool hold = down >= 0 && Time.unscaledTime - down > 0.6f; down = -1;
                if (hold && (full ?? label) != null) { say?.Invoke(full ?? label); return; }
                if (lockWhy != null) { say?.Invoke(lockWhy); return; }
                fn?.Invoke();
            });
            b.RegisterCallback<PointerLeaveEvent>(_ => down = -1);
            return b;
        }

        /// <summary>Thẻ tab hình: chỉ thẻ đang mở có chữ; thẻ khóa thì xám, chạm hiện lý do</summary>
        public static VisualElement Tab(string icon, string label, bool on, Action fn, Action<string> say, string lockWhy = null)
        {
            var t = new VisualElement { pickingMode = PickingMode.Position };
            t.style.flexDirection = FlexDirection.Row; t.style.alignItems = Align.Center; t.style.justifyContent = Justify.Center;
            t.style.flexGrow = 1; t.style.flexBasis = 0; t.style.height = 84; t.style.marginLeft = t.style.marginRight = 5;
            t.style.backgroundColor = C(on ? "#1f4a5c" : BLOCK); Ui.Border(t, on ? HOT : BLOCK_EDGE, on ? 0.9f : 1, 1.5f); Ui.Radius(t, 10);
            var ic = Pic(icon, 64, 64); t.Add(ic);
            if (on) { var l = Ui.Lbl(label, 22, TEXT, true); l.style.marginLeft = 10; t.Add(l); }
            if (lockWhy != null) { t.style.opacity = 0.45f; ic.style.unityBackgroundImageTintColor = new Color(0.6f, 0.6f, 0.6f); }
            t.RegisterCallback<ClickEvent>(_ => { if (lockWhy != null) say?.Invoke(lockWhy); else if (!on) fn?.Invoke(); else say?.Invoke(label); });
            return t;
        }

        /// <summary>Ô vuông có viền theo phẩm (q &lt; 0 là viền thường), số lượng góc dưới phải (null thì không hiện)</summary>
        public static VisualElement Cell(Texture2D tex, double q, string count = null, float size = 96, bool sel = false)
        {
            var c = new VisualElement { pickingMode = PickingMode.Position };
            c.style.width = size; c.style.height = size; c.style.flexShrink = 0; c.style.marginRight = 8; c.style.marginBottom = 8;
            c.style.backgroundColor = C("#0e0b22"); Ui.Radius(c, 10);
            var col = q >= 0 ? Theme.QCol(q) : C(BTN_EDGE); Ui.Border(c, "#000000", 1, sel ? 3.5f : 2);
            c.style.borderLeftColor = c.style.borderRightColor = c.style.borderTopColor = c.style.borderBottomColor = sel ? C(HOT) : col;
            var ic = Pic(tex, size - 14, size - 14); ic.style.position = Position.Absolute; ic.style.left = 7; ic.style.top = 7; c.Add(ic);
            if (count != null)
            {
                var n = Ui.Lbl(count, FS_MIN, "#ffffff", true); n.style.position = Position.Absolute; n.style.right = 6; n.style.bottom = 2;
                n.style.unityTextOutlineColor = Color.black; n.style.unityTextOutlineWidth = 0.3f; c.Add(n);
            }
            return c;
        }

        /// <summary>Thanh tiến độ: phần đã có (xanh), phần sắp nhận (vàng), chữ giữa thanh</summary>
        public static VisualElement Bar(double have, double need, double gain = 0, string text = null, float h = 30)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore };
            e.style.height = h; e.style.flexGrow = 1; e.style.backgroundColor = C("#07061a"); Ui.Radius(e, h / 2); Ui.Border(e, BLOCK_EDGE, 1, 1.5f);
            float k = need > 0 ? Mathf.Clamp01((float)(have / need)) : 1, kg = need > 0 ? Mathf.Clamp01((float)((have + gain) / need)) : 1;
            if (gain > 0) { var g = Fill(kg, "#e8c46a"); g.style.borderTopLeftRadius = g.style.borderBottomLeftRadius = h / 2; e.Add(g); }
            var f = Fill(k, "#4fb2ff"); f.style.borderTopLeftRadius = f.style.borderBottomLeftRadius = h / 2; e.Add(f);
            if (text != null) { var l = Ui.Lbl(text, FS_MIN, "#ffffff", true); l.style.position = Position.Absolute; l.style.left = 0; l.style.right = 0; l.style.top = 0; l.style.bottom = 0; l.style.unityTextAlign = TextAnchor.MiddleCenter; e.Add(l); }
            return e;
        }
        static VisualElement Fill(float k, string col)
        {
            var f = new VisualElement { pickingMode = PickingMode.Ignore }; f.style.position = Position.Absolute; f.style.left = 0; f.style.top = 0; f.style.bottom = 0;
            f.style.width = Length.Percent(k * 100); f.style.backgroundColor = C(col); return f;
        }

        /// <summary>Hàng ngang</summary>
        public static VisualElement Row(bool wrap = false, float gap = 0)
        {
            var r = Ui.Row(wrap); if (gap > 0) r.style.marginBottom = gap; return r;
        }

        /// <summary>Viên nhãn (chip) bo tròn: "16 ô ruộng"</summary>
        public static Label Chip(string t, string col = TEXT)
        {
            var l = Ui.Lbl(t, 20, col, true); l.style.backgroundColor = C(BLOCK); Ui.Border(l, BLOCK_EDGE, 1, 1.5f); Ui.Radius(l, 20);
            l.style.paddingLeft = l.style.paddingRight = 16; l.style.paddingTop = l.style.paddingBottom = 6; l.style.marginRight = 10; l.style.marginBottom = 8; return l;
        }
    }
}
