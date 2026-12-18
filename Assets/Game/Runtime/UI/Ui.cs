using System;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;

namespace LacKiem.Runtime.UI
{
    /// <summary>Bộ dựng giao diện dùng chung cho HUD và các bảng (khung, chữ, nút, hàng, lưới, thanh).</summary>
    public static class Ui
    {
        /// <summary>Font đậm, Hud gán lúc nạp font.</summary>
        public static FontAsset Bold;

        public static Color C(string h, float a = 1) => Iso.Hex(h, a);

        public static Label Lbl(string t = "", int size = 15, string col = null, bool bold = false)
        {
            var l = new Label(t) { pickingMode = PickingMode.Ignore };
            l.style.fontSize = size; if (col != null) l.style.color = C(col);
            l.style.marginLeft = l.style.marginRight = l.style.marginTop = l.style.marginBottom = 0;
            l.style.paddingLeft = l.style.paddingRight = l.style.paddingTop = l.style.paddingBottom = 0;
            if (bold && Bold != null) l.style.unityFontDefinition = FontDefinition.FromSDFFont(Bold);
            l.style.whiteSpace = WhiteSpace.Normal;
            return l;
        }

        public static VisualElement Box(float pad = 10, string bg = "#140f0c", float a = 0.78f)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore };
            e.style.backgroundColor = C(bg, a);
            e.style.paddingLeft = e.style.paddingRight = pad; e.style.paddingTop = e.style.paddingBottom = pad * 0.7f;
            Radius(e, 6); Border(e, "#c9a24a", 0.45f);
            return e;
        }

        public static void Radius(VisualElement e, float r) =>
            e.style.borderTopLeftRadius = e.style.borderTopRightRadius = e.style.borderBottomLeftRadius = e.style.borderBottomRightRadius = r;

        public static void Border(VisualElement e, string col, float a, float w = 1)
        {
            e.style.borderLeftWidth = e.style.borderRightWidth = e.style.borderTopWidth = e.style.borderBottomWidth = w;
            e.style.borderLeftColor = e.style.borderRightColor = e.style.borderTopColor = e.style.borderBottomColor = C(col, a);
        }

        public static void Abs(VisualElement e, float? left = null, float? top = null, float? right = null, float? bottom = null)
        {
            e.style.position = Position.Absolute;
            if (left != null) e.style.left = left.Value; if (top != null) e.style.top = top.Value;
            if (right != null) e.style.right = right.Value; if (bottom != null) e.style.bottom = bottom.Value;
        }

        public static Button Btn(string text, Action fn, string bg = "#3a2a1a", int size = 14)
        {
            var b = new Button(fn) { text = text };
            b.style.fontSize = size; b.style.color = C("#f6ead0");
            b.style.backgroundColor = C(bg, 0.92f);
            b.style.paddingLeft = b.style.paddingRight = 10; b.style.paddingTop = b.style.paddingBottom = 5;
            b.style.marginLeft = b.style.marginRight = 3; b.style.marginTop = b.style.marginBottom = 3;
            Radius(b, 5); Border(b, "#c9a24a", 0.7f);
            b.style.unityTextAlign = TextAnchor.MiddleCenter; b.style.whiteSpace = WhiteSpace.Normal;
            return b;
        }

        /// <summary>Hàng ngang, xuống dòng khi hết chỗ nếu wrap.</summary>
        public static VisualElement Row(bool wrap = false)
        {
            var r = new VisualElement { pickingMode = PickingMode.Ignore };
            r.style.flexDirection = FlexDirection.Row; r.style.alignItems = Align.Center;
            if (wrap) r.style.flexWrap = Wrap.Wrap;
            return r;
        }

        /// <summary>Cột cuộn được, dùng cho nội dung dài trong bảng.</summary>
        public static ScrollView Scroll()
        {
            var s = new ScrollView(ScrollViewMode.Vertical);
            s.style.flexGrow = 1; s.style.flexShrink = 1;
            return FixScroll(s);
        }

        /// <summary>
        /// PanelSettings dùng theme rỗng, nên ScrollView thiếu style nền của Unity: phần chứa nội dung bị ép bằng khung nhìn
        /// và mọi khối con co lại đè lên nhau. Đặt lại các style đó bằng tay, kèm thanh cuộn mảnh màu vàng.
        /// </summary>
        public static ScrollView FixScroll(ScrollView s)
        {
            s.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            s.style.overflow = Overflow.Hidden;
            var vp = s.contentViewport;
            vp.style.flexGrow = 1; vp.style.flexShrink = 1; vp.style.overflow = Overflow.Hidden;
            var row = vp.parent; // vùng nội dung cộng thanh cuộn dọc
            if (row != null) { row.style.flexDirection = FlexDirection.Row; row.style.flexGrow = 1; row.style.flexShrink = 1; }
            var cc = s.contentContainer;
            cc.style.flexShrink = 0; cc.style.flexGrow = 0;
            // Thanh cuộn dọc: bỏ hai nút mũi tên, rãnh tối, con trượt vàng
            var sc = s.verticalScroller;
            sc.style.width = 6; sc.style.marginLeft = 4; sc.style.flexShrink = 0;
            sc.lowButton.style.display = DisplayStyle.None; sc.highButton.style.display = DisplayStyle.None;
            var sl = sc.slider; sl.style.flexGrow = 1; sl.style.marginLeft = sl.style.marginRight = sl.style.marginTop = sl.style.marginBottom = 0;
            var drag = sl.Q("unity-drag-container"); if (drag != null) drag.style.flexGrow = 1;
            var track = sl.Q("unity-tracker");
            if (track != null) { Abs(track, 0, 0, 0, 0); track.style.backgroundColor = C("#000000", 0.35f); Radius(track, 3); }
            var dr = sl.Q("unity-dragger");
            if (dr != null) { dr.style.position = Position.Absolute; dr.style.left = 0; dr.style.right = 0; dr.style.width = Length.Percent(100); dr.style.backgroundColor = C("#c9a24a", 0.7f); Radius(dr, 3); }
            return s;
        }

        /// <summary>Dòng "nhãn: giá trị".</summary>
        public static VisualElement KV(string k, string v, string vcol = "#f6ead0")
        {
            var r = Row(); r.style.justifyContent = Justify.SpaceBetween; r.style.marginBottom = 2;
            r.Add(Lbl(k, 14, "#bfb4a0")); r.Add(Lbl(v, 14, vcol));
            return r;
        }

        /// <summary>Thanh tiến độ đơn giản, k từ 0 tới 1.</summary>
        public static VisualElement Meter(float k, string col, float w = 160, float h = 8)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore };
            e.style.width = w; e.style.height = h; e.style.backgroundColor = C("#000000", 0.55f); Radius(e, 3);
            var f = new VisualElement { pickingMode = PickingMode.Ignore };
            f.style.height = Length.Percent(100); f.style.width = Length.Percent(Mathf.Clamp01(k) * 100); f.style.backgroundColor = C(col); Radius(f, 3);
            e.Add(f); return e;
        }

        /// <summary>Tiêu đề nhóm trong bảng.</summary>
        public static Label Head(string t) { var l = Lbl(t, 16, "#e8c46a", true); l.style.marginTop = 8; l.style.marginBottom = 4; return l; }
    }
}
