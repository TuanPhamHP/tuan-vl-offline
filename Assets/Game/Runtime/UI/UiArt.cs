using System;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Nút và ô nhập kiểu kiếm hiệp bằng tranh khung có sẵn (chủ dự án 22/12/2026: "đừng làm button dạng text-box nữa, dùng kiếm hiệp"):
    /// nút vàng mây cuộn của bảng Phúc lợi (Ui/PhucLoi/nut_vang) và thẻ phái trên HUD (Ui/Hud/the_phai), cắt 9 mảnh giãn ngang.
    /// Thiếu tranh thì về nút thường (Ui.Btn) và ô nhập phẳng.
    /// </summary>
    public static class UiArt
    {
        /// <summary>Cỡ tranh gốc và phần hai đầu giữ nguyên (px của tranh gốc)</summary>
        const float GOLD_W = 593, GOLD_H = 231, GOLD_SIDE = 80;
        const float TAG_W = 545, TAG_H = 190, TAG_LEFT = 178, TAG_RIGHT = 74;

        /// <summary>Tranh nền cắt 9 mảnh giãn ngang: hai đầu left, right (px tranh gốc) giữ tỉ lệ theo chiều cao hiện h</summary>
        static void SliceH(VisualElement e, Texture2D tex, float srcW, float srcH, float left, float right, float h)
        {
            e.style.backgroundImage = new StyleBackground(tex);
            // Số cắt theo cỡ texture đang có (bản web có thể hạ texture); unitySliceScale đưa phần cắt về đúng tỉ lệ cao h
            float k = tex.width / srcW;
            int pl = Mathf.Max(1, Mathf.RoundToInt(left * k)), pr = Mathf.Max(1, Mathf.RoundToInt(right * k));
            e.style.unitySliceLeft = pl; e.style.unitySliceRight = pr;
            e.style.unitySliceScale = h / (srcH * k);
        }

        /// <summary>
        /// Nút vàng mây cuộn, cao h; chữ nâu đậm giữa hai đầu mây. wrap: chữ xuống tối đa hai dòng (nút hàng việc của tấm NPC, npc.md mục
        /// 3.2), vẫn tràn thì hạ cỡ chữ còn 13; chữ nằm trong Label con "txt" để nơi gọi gắn thêm ấn mà Yoga vẫn đo được chữ
        /// </summary>
        public static Button Gold(string text, Action fn, float h = 26, int size = 13, bool wrap = false)
        {
            var tex = ItemArt.UiPiece("PhucLoi/nut_vang");
            if (tex == null) return Btn(text, fn, "#5a3a18", size);
            var b = UseDisp(new Button(fn) { text = wrap ? "" : text });
            float cap = GOLD_SIDE / GOLD_H * h;
            b.style.height = h; b.style.minHeight = h; b.style.minWidth = cap * 2 + 24;
            b.style.paddingLeft = b.style.paddingRight = cap; b.style.paddingTop = b.style.paddingBottom = 0;
            b.style.marginLeft = b.style.marginRight = 2; b.style.marginTop = b.style.marginBottom = 1;
            b.style.backgroundColor = Color.clear;
            b.style.borderLeftWidth = b.style.borderRightWidth = b.style.borderTopWidth = b.style.borderBottomWidth = 0;
            b.style.fontSize = size; b.style.color = C("#4a2a0c");
            b.style.unityTextAlign = TextAnchor.MiddleCenter; b.style.whiteSpace = WhiteSpace.NoWrap;
            SliceH(b, tex, GOLD_W, GOLD_H, GOLD_SIDE, GOLD_SIDE, h);
            if (wrap)
            {
                b.style.flexDirection = FlexDirection.Row; b.style.alignItems = Align.Center; b.style.justifyContent = Justify.Center;
                var l = Lbl(text, size, "#4a2a0c", true); l.name = "txt";
                l.style.flexGrow = 1; l.style.flexShrink = 1; l.style.unityTextAlign = TextAnchor.MiddleCenter; l.style.whiteSpace = WhiteSpace.Normal;
                b.Add(l);
                // Quá hai dòng thì hạ còn 13 (một lần, không lặp lại khi bố cục đổi)
                EventCallback<GeometryChangedEvent> fit = null;
                fit = _ =>
                {
                    float fs = l.resolvedStyle.fontSize; if (fs <= 13 || float.IsNaN(l.layout.height)) return;
                    float line = l.MeasureTextSize("Ậg", 0, VisualElement.MeasureMode.Undefined, 0, VisualElement.MeasureMode.Undefined).y;
                    if (line > 0 && l.layout.height > line * 2.4f) { l.style.fontSize = 13; l.UnregisterCallback(fit); }
                };
                l.RegisterCallback(fit);
            }
            return b;
        }

        /// <summary>Bảng tên trên khung thẻ phái, cao h: chữ nằm trong dải nâu, vòng tròn trái để trống hoặc ghi seal</summary>
        public static VisualElement Plate(string text, float h = 30, string seal = null, string col = "#f2d58a")
        {
            var tex = ItemArt.UiPiece("Hud/the_phai");
            var box = new VisualElement { pickingMode = PickingMode.Ignore }; box.style.height = h; box.style.flexDirection = FlexDirection.Row; box.style.alignItems = Align.Center;
            if (tex != null) SliceH(box, tex, TAG_W, TAG_H, TAG_LEFT, TAG_RIGHT, h);
            var s = Lbl(seal ?? "", Mathf.RoundToInt(h * 0.36f), "#f2d58a", true); s.style.width = h * 0.98f; s.style.unityTextAlign = TextAnchor.MiddleCenter; s.style.flexShrink = 0;
            box.Add(s);
            var t = Lbl(text, Mathf.RoundToInt(h * 0.46f), col, true); t.style.flexGrow = 1; t.style.marginLeft = TAG_LEFT / TAG_H * h - h * 0.98f + 4;
            t.style.marginRight = TAG_RIGHT / TAG_H * h; t.style.unityTextAlign = TextAnchor.MiddleLeft; t.style.whiteSpace = WhiteSpace.NoWrap;
            box.Add(t);
            return box;
        }

        /// <summary>Tranh khung (Ui/&lt;path&gt;) vừa ô size × size, nội dung đặt giữa; thiếu tranh thì ô tròn viền vàng</summary>
        public static VisualElement Framed(string path, float size)
        {
            var e = new VisualElement(); e.style.width = size; e.style.height = size; e.style.flexShrink = 0;
            e.style.alignItems = Align.Center; e.style.justifyContent = Justify.Center;
            var tex = ItemArt.UiPiece(path);
            if (tex != null) { var bg = new Image { image = tex, scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore }; Abs(bg, 0, 0, 0, 0); e.Add(bg); }
            else { Radius(e, size / 2); Border(e, "#c9a24a", 0.8f); }
            return e;
        }

        /// <summary>
        /// Ô gõ đặt trong khung thẻ phái, cao h: vòng tròn bên trái ghi nhãn (Tìm), dải nâu chứa chữ gõ. Trả khung; ô gõ là f (nền trong
        /// suốt, chữ sáng)
        /// </summary>
        public static VisualElement Field(TextField f, string label, float h = 34)
        {
            var tex = ItemArt.UiPiece("Hud/the_phai");
            var input = f.Q(className: TextField.inputUssClassName);
            if (tex == null)
            {
                if (input != null) { input.style.backgroundColor = C(Theme.BG1); input.style.color = C(Theme.TX1); Border(input, "#c9a24a", 0.6f); Radius(input, 5); }
                return f;
            }
            float left = TAG_LEFT / TAG_H * h, right = TAG_RIGHT / TAG_H * h;
            var box = new VisualElement(); box.style.height = h; box.style.flexDirection = FlexDirection.Row; box.style.alignItems = Align.Center;
            SliceH(box, tex, TAG_W, TAG_H, TAG_LEFT, TAG_RIGHT, h);
            // Vòng tròn trái: đường kính khoảng 0,8 chiều cao, tâm ở khoảng 0,5 chiều cao tính từ mép trái
            var seal = Lbl(label, Mathf.RoundToInt(h * 0.34f), "#f2d58a", true); seal.pickingMode = PickingMode.Ignore;
            seal.style.width = h * 0.98f; seal.style.unityTextAlign = TextAnchor.MiddleCenter; seal.style.flexShrink = 0;
            box.Add(seal);
            f.style.flexGrow = 1; f.style.flexShrink = 1; f.style.marginLeft = left - h * 0.98f + 2; f.style.marginRight = right * 0.7f;
            f.style.marginTop = f.style.marginBottom = 0;
            if (input != null)
            {
                input.style.backgroundColor = Color.clear; input.style.color = C("#f6ead0");
                input.style.borderLeftWidth = input.style.borderRightWidth = input.style.borderTopWidth = input.style.borderBottomWidth = 0;
                input.style.paddingLeft = input.style.paddingRight = 4; input.style.paddingTop = input.style.paddingBottom = 0; input.style.minHeight = 0;
            }
            box.Add(f);
            return box;
        }
    }
}
