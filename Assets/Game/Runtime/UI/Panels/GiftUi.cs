using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Mảnh giao diện dùng chung của Phúc Lợi (docs/thiet-ke/giao-dien/phuc-loi.md) và Thế Giới (giao-dien/the-gioi.md): ô quà vuông có
    /// tranh, số lượng góc dưới phải và tên dưới ô; nút vàng vát góc cắt 9 mảnh từ tranh nut_vang; số rút gọn trên ô. Mọi số đo nhân k
    /// (hệ số cỡ của bảng gọi: máy tính hay tờ điện thoại). Tách từ WelfarePanel để hai bảng cùng một hình, không chép code.
    /// </summary>
    public static class GiftUi
    {
        /// <summary>Vàng sáng của nút và tab đang chọn, vàng sẫm của viền</summary>
        public const string GOLD = Theme.BON, GOLD2 = "#c9953a";
        /// <summary>Cỡ gốc của tranh nút vàng và phần giữ nguyên hai đầu (px của tranh gốc): nút giãn ngang</summary>
        public const float BTN_SRC_W = 593, BTN_SRC_H = 231, BTN_SIDE = 80;

        /// <summary>Một ô quà: cột ngoài (ô và chữ dưới ô), khung ô, tranh, số lượng, chữ dưới ô</summary>
        public sealed class CellEl { public VisualElement Root, Frame, Icon; public Label Num, Cap; }
        /// <summary>Nút vàng: quầng đập, nền tranh cắt 9 mảnh, chữ; ô tối "Đã nhận" thay nút khi đã nhận (Phúc Lợi)</summary>
        public sealed class GoldBtn { public VisualElement Foot, Bg, Done; public Image Glow; public Button Btn; public Label Text, DoneText; public bool Art; }

        /// <summary>Mảnh tranh giao diện của Phúc Lợi (Resources/Ui/PhucLoi): nút vàng, huy hiệu, dải lụa, ấn son</summary>
        public static Texture2D Piece(string name) => ItemArt.UiPiece("PhucLoi/" + name);

        /// <summary>Đặt tranh nền cắt 9 mảnh cho một phần tử. Số cắt tính theo cỡ texture đang có (bản web hạ texture, Unity có thể đổi cỡ về lũy thừa 2), viền hiện đúng tỉ lệ với cạnh không giãn</summary>
        public static void Slice(VisualElement e, Texture2D tex, float srcW, float srcH, float top, float bottom, float side, float shownCross)
        {
            e.style.backgroundImage = new StyleBackground(tex);
            if (side > 0)
            {
                // Giãn ngang: cạnh không giãn là chiều cao
                int px = Mathf.Max(1, Mathf.RoundToInt(side / srcW * tex.width));
                e.style.unitySliceLeft = px; e.style.unitySliceRight = px; e.style.unitySliceScale = side * (shownCross / srcH) / px;
            }
            else
            {
                int pt = Mathf.Max(1, Mathf.RoundToInt(top / srcH * tex.height)), pb = Mathf.Max(1, Mathf.RoundToInt(bottom / srcH * tex.height));
                e.style.unitySliceTop = pt; e.style.unitySliceBottom = pb; e.style.unitySliceScale = top * (shownCross / srcW) / pt;
            }
        }

        /// <summary>
        /// Nút vàng cao bh: tranh nút vàng cắt 9 mảnh theo chiều ngang, chữ ở giữa; quầng vàng phía sau (ẩn, bên gọi bật khi cần); ô tối có
        /// dấu tích thay nút khi đã nhận (ẩn). Foot là khung ngoài để đặt vào bảng. Thiếu tranh thì khung viền vàng
        /// </summary>
        public static GoldBtn GoldButton(System.Action click, float bh, int textSize, int doneSize, float k)
        {
            var gb = new GoldBtn();
            var foot = GearUi.El(); foot.style.height = bh; foot.style.flexShrink = 0; gb.Foot = foot;
            gb.Glow = new Image { image = ItemArt.Glow, scaleMode = ScaleMode.StretchToFill, tintColor = Theme.Col(GOLD), pickingMode = PickingMode.Ignore };
            Abs(gb.Glow, -4 * k, -10 * k, -4 * k, -10 * k); gb.Glow.style.display = DisplayStyle.None; foot.Add(gb.Glow);
            var b = new Button(click) { text = "" };
            Abs(b, 0, 0, 0, 0); b.style.flexDirection = FlexDirection.Row; b.style.alignItems = Align.Center; b.style.justifyContent = Justify.Center; b.style.backgroundColor = Color.clear;
            b.style.marginLeft = b.style.marginRight = b.style.marginTop = b.style.marginBottom = 0;
            b.style.paddingLeft = b.style.paddingRight = b.style.paddingTop = b.style.paddingBottom = 0;
            b.style.borderLeftWidth = b.style.borderRightWidth = b.style.borderTopWidth = b.style.borderBottomWidth = 0;
            gb.Bg = GearUi.El(); Abs(gb.Bg, 0, 0, 0, 0);
            var btnTex = Piece("nut_vang");
            gb.Art = btnTex != null;
            if (gb.Art) Slice(gb.Bg, btnTex, BTN_SRC_W, BTN_SRC_H, 0, 0, BTN_SIDE, bh);
            else { Radius(gb.Bg, 3 * k); GearUi.Bd(gb.Bg, Theme.Col(GOLD2)); }
            b.Add(gb.Bg);
            gb.Text = Lbl("", textSize, Theme.TX2, true); gb.Text.style.whiteSpace = WhiteSpace.NoWrap; gb.Text.style.letterSpacing = 0.5f; gb.Text.style.unityTextAlign = TextAnchor.MiddleCenter; b.Add(gb.Text);
            gb.Btn = b; foot.Add(b);
            gb.Done = Row(); Abs(gb.Done, 0, 0, 0, 0); gb.Done.style.justifyContent = Justify.Center; gb.Done.style.backgroundColor = Theme.Col("#0a1215"); GearUi.Bd(gb.Done, Theme.Col("#22343b"));
            var check = new HudIcon("check"); check.style.width = check.style.height = 13 * k; check.style.marginRight = 5 * k; check.Paint(Theme.Col(Theme.OK), Theme.Col(Theme.OK)); gb.Done.Add(check);
            gb.DoneText = Lbl("", doneSize, "#8fa59b"); gb.DoneText.style.whiteSpace = WhiteSpace.NoWrap; gb.Done.Add(gb.DoneText);
            gb.Done.style.display = DisplayStyle.None; foot.Add(gb.Done);
            return gb;
        }

        /// <summary>
        /// Một ô quà cỡ s: ô vuông nền tối viền theo loại (dày bw), quầng mờ bên trong nếu có, tranh ở giữa, số lượng góc dưới phải chữ
        /// Oswald Bold viền đen, tên loại dưới ô. Thiếu tranh thì vẽ hình tạm theo kind hoặc ô màu
        /// </summary>
        public static CellEl MakeCell(Texture2D tex, string kind, string amount, string name, string bd, Color? glow, float bw, float s, int numSize, int capSize, float k)
        {
            var ce = new CellEl();
            var cell = GearUi.El(); cell.style.alignItems = Align.Center; cell.style.marginLeft = cell.style.marginRight = 2 * k; cell.style.flexShrink = 0; cell.style.width = s;
            var frame = GearUi.El(); frame.style.width = frame.style.height = s; GearUi.Bg(frame, "#0d171b"); GearUi.Bd(frame, Theme.Col(bd), bw);
            if (glow != null) { var gl = new Image { image = ItemArt.Glow, scaleMode = ScaleMode.StretchToFill, tintColor = glow.Value, pickingMode = PickingMode.Ignore }; Abs(gl, 0, 0, 0, 0); frame.Add(gl); }
            var inner = GearUi.El(); Abs(inner, 2, 2, 2, 2); GearUi.Bd(inner, new Color(1, 1, 1, 0.05f)); frame.Add(inner);
            VisualElement icon;
            if (tex != null) icon = new Image { image = tex, scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore };
            else if (kind != null) { var h = new HudIcon(kind); h.Paint(Theme.Col(Theme.OK), Theme.Col(Theme.BG0)); icon = h; }
            else { icon = GearUi.El(); icon.style.backgroundColor = Theme.Col(bd); }
            Abs(icon, 3 * k, 3 * k, 3 * k, 3 * k); frame.Add(icon);
            var num = Lbl(amount, numSize, "#ffffff", true); num.style.whiteSpace = WhiteSpace.NoWrap; num.style.unityTextAlign = TextAnchor.LowerRight; Abs(num, null, null, 2 * k, -1 * k);
            num.style.unityTextOutlineWidth = 0.25f; num.style.unityTextOutlineColor = Color.black;
            num.style.textShadow = new TextShadow { offset = new Vector2(0, 1), blurRadius = 1.5f, color = Color.black };
            frame.Add(num);
            cell.Add(frame);
            var cap = Lbl(name, capSize, Theme.TX4); cap.style.unityTextAlign = TextAnchor.UpperCenter; cap.style.marginTop = 1 * k; cap.style.width = s + 4 * k;
            cell.Add(cap);
            ce.Root = cell; ce.Frame = frame; ce.Icon = icon; ce.Num = num; ce.Cap = cap;
            return ce;
        }

        /// <summary>Số lượng trên ô quà: dấu chấm hàng nghìn; từ một triệu trở lên rút gọn kiểu "1,2 tr", từ một tỉ kiểu "2,1 tỉ"</summary>
        public static string Short(double v)
        {
            if (v < 1e6) return Fmt.Num(v);
            if (v >= 1e9)
            {
                double b = System.Math.Floor(v / 1e8) / 10;
                return b.ToString(b >= 100 || b == System.Math.Floor(b) ? "0" : "0.0", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',') + " tỉ";
            }
            double m = System.Math.Floor(v / 1e5) / 10;
            return m.ToString(m >= 100 || m == System.Math.Floor(m) ? "0" : "0.0", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',') + " tr";
        }
    }
}
