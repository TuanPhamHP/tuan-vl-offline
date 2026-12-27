using System;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Số đo một cỡ màn của bảng Nhà Sưu Tầm Mật Tịch và bảng Chân Võ (docs/thiet-ke/giao-dien/mat-tich.md mục 4), đọc từ CSS của mẫu
    /// Art/_Example/mat-tich/mockup/mat-tich.html; đơn vị của mẫu bằng đơn vị PanelHost
    /// </summary>
    internal sealed class MtDim
    {
        /// <summary>Khung; thanh tiêu đề, nút đóng, icon nút đóng, hàng tab riêng (cầm dọc), tab cao, lề ngang tab</summary>
        public float W, H, Head, Close, CloseIcon, TabRow, TabH, TabPad;
        /// <summary>Lề thân bảng (ngang, trên, dưới) và khoảng cách cột; cột danh sách, dòng cao, icon dòng</summary>
        public float PadX, PadT, PadB, Gap, ListW, Row, RowIcon;
        /// <summary>Lề công thức (ngang, trên); ô nguyên liệu và bề rộng cột của nó; dòng của dấu cộng, mũi tên; cột cuốn nhận, ô cuốn nhận</summary>
        public float BodyX, BodyT, Ov, OvW, Arrow, RaW, Ra, DanTop;
        /// <summary>Ô sách nộp cao, icon, khoảng cách; chân bảng cao; ấn icon, bề rộng nút ấn, cao tối thiểu nút ấn</summary>
        public float Grid, GridIcon, GridGap, Foot, Seal, SealW, SealH;
        /// <summary>Bảng Chân Võ: cột chi tiết (cầm dọc là chiều cao), lề dòng số, ấn của thanh lịch luyện và bề rộng nút; ô thẻ, lề thẻ</summary>
        public float BenW, BenH, SmPad, LlSeal, LlSealW, Card, CardPad, Gap2;
        /// <summary>Cỡ chữ: tiêu đề, ví, tab, tên dòng, chữ nhỏ dòng, chữ dưới ô, số trên ô, dấu cộng, mũi tên, tên cuốn nhận, chữ nhỏ cuốn nhận, lời dẫn, ô sách, chữ nhỏ ô sách, chân bảng, chữ nút ấn</summary>
        public int FTitle, FWallet, FTab, FRow, FRowSmall, FOv, FOvNum, FPlus, FArrow, FRaName, FRaSmall, FDan, FGrid, FGridSmall, FFoot, FSeal;
        /// <summary>Cỡ chữ Chân Võ: tiêu đề cột chi tiết, dòng số, tiêu đề thanh lịch luyện, nhãn dưới ấn, tên thẻ, chữ thẻ</summary>
        public int FH4, FSm, FLl, FRing, FCard, FCardP;
        public bool Port, Desk, Small;
    }

    /// <summary>Phần tử chung của bảng Nhà Sưu Tầm Mật Tịch và bảng Chân Võ: khung, thanh tiêu đề, ô tranh, nút ấn, thanh tiến độ</summary>
    internal static class MtUi
    {
        /// <summary>Điện thoại ngang (1040 × 550 phần dùng)</summary>
        public static readonly MtDim LAND = new MtDim
        {
            W = 1040, H = 550, Head = 44, Close = 44, CloseIcon = 34, TabH = 36, TabPad = 14,
            PadX = 10, PadT = 8, PadB = 10, Gap = 10, ListW = 310, Row = 46, RowIcon = 36,
            BodyX = 16, BodyT = 12, Ov = 60, OvW = 92, Arrow = 60, RaW = 230, Ra = 110, DanTop = 10,
            Grid = 46, GridIcon = 38, GridGap = 5, Foot = 84, Seal = 50, SealW = 84, SealH = 70,
            BenW = 330, SmPad = 5, LlSeal = 38, LlSealW = 62, Card = 64, CardPad = 10, Gap2 = 8,
            FTitle = 20, FWallet = 14, FTab = 15, FRow = 15, FRowSmall = 13, FOv = 13, FOvNum = 14, FPlus = 24, FArrow = 34, FRaName = 17, FRaSmall = 13,
            FDan = 14, FGrid = 14, FGridSmall = 12, FFoot = 14, FSeal = 13, FH4 = 19, FSm = 14, FLl = 15, FRing = 13, FCard = 17, FCardP = 14,
        };
        /// <summary>Màn 16:9 nhỏ (834 × 469)</summary>
        public static readonly MtDim SMALL = new MtDim
        {
            W = 834, H = 469, Head = 38, Close = 38, CloseIcon = 30, TabH = 32, TabPad = 8, Small = true,
            PadX = 8, PadT = 6, PadB = 8, Gap = 8, ListW = 250, Row = 44, RowIcon = 36,
            BodyX = 10, BodyT = 8, Ov = 50, OvW = 78, Arrow = 50, RaW = 180, Ra = 84, DanTop = 6,
            Grid = 46, GridIcon = 38, GridGap = 5, Foot = 72, Seal = 44, SealW = 74, SealH = 62,
            BenW = 276, SmPad = 3, LlSeal = 32, LlSealW = 50, Card = 52, CardPad = 7, Gap2 = 6,
            FTitle = 17, FWallet = 13, FTab = 13, FRow = 14, FRowSmall = 13, FOv = 13, FOvNum = 13, FPlus = 24, FArrow = 24, FRaName = 15, FRaSmall = 13,
            FDan = 13, FGrid = 14, FGridSmall = 12, FFoot = 14, FSeal = 13, FH4 = 16, FSm = 13, FLl = 15, FRing = 13, FCard = 15, FCardP = 13,
        };
        /// <summary>Cầm dọc (534 × 1024 phần dùng): xếp chồng, tab xuống hàng riêng</summary>
        public static readonly MtDim PORT = new MtDim
        {
            W = 534, H = 1024, Head = 44, Close = 44, CloseIcon = 34, TabRow = 40, TabH = 40, TabPad = 4, Port = true,
            PadX = 10, PadT = 8, PadB = 10, Gap = 10, ListW = 0, Row = 54, RowIcon = 36,
            BodyX = 16, BodyT = 12, Ov = 60, OvW = 92, Arrow = 30, RaW = 0, Ra = 110, DanTop = 10,
            Grid = 46, GridIcon = 38, GridGap = 5, Foot = 84, Seal = 50, SealW = 84, SealH = 70,
            BenW = 0, BenH = 346, SmPad = 5, LlSeal = 38, LlSealW = 62, Card = 64, CardPad = 10, Gap2 = 8,
            FTitle = 20, FWallet = 14, FTab = 15, FRow = 14, FRowSmall = 13, FOv = 13, FOvNum = 14, FPlus = 24, FArrow = 34, FRaName = 17, FRaSmall = 13,
            FDan = 14, FGrid = 14, FGridSmall = 12, FFoot = 14, FSeal = 13, FH4 = 19, FSm = 14, FLl = 15, FRing = 13, FCard = 17, FCardP = 14,
        };
        /// <summary>Máy tính (1400 × 760 trong 2000 × 1125)</summary>
        public static readonly MtDim DESK = new MtDim
        {
            W = 1400, H = 760, Head = 52, Close = 52, CloseIcon = 34, TabH = 42, TabPad = 20, Desk = true,
            PadX = 10, PadT = 8, PadB = 10, Gap = 10, ListW = 360, Row = 58, RowIcon = 44,
            BodyX = 26, BodyT = 22, Ov = 78, OvW = 112, Arrow = 78, RaW = 280, Ra = 160, DanTop = 18,
            Grid = 46, GridIcon = 38, GridGap = 8, Foot = 84, Seal = 50, SealW = 84, SealH = 70,
            BenW = 380, SmPad = 8, LlSeal = 38, LlSealW = 62, Card = 64, CardPad = 10, Gap2 = 8,
            FTitle = 24, FWallet = 15, FTab = 16, FRow = 16, FRowSmall = 13, FOv = 14, FOvNum = 14, FPlus = 24, FArrow = 34, FRaName = 20, FRaSmall = 13,
            FDan = 16, FGrid = 14, FGridSmall = 12, FFoot = 16, FSeal = 13, FH4 = 19, FSm = 15, FLl = 15, FRing = 15, FCard = 17, FCardP = 14,
        };

        /// <summary>Màu khung theo mẫu: kẻ thanh tiêu đề, nền, viền khối, kẻ trong khối, chữ phụ, vàng góc khung, đỏ thiếu, xanh đủ, lời dẫn</summary>
        public const string LINE = "#22343b", BG = "#081013", HEAD_BG = "#0c181c", BOX_BD = "#2c4048", BOX_BG = "#0a1418", SUB = "#1d2a30", DIM = "#93a3ab",
            CORNER = "#c9953a", BAD = "#ff8a7a", GOOD = "#8fe07a", LORE = "#d8c08a", CAP = "#a9b7bd", TX = "#f6ead0", CELL_BD = "#3a525b";

        /// <summary>Cỡ màn đang dùng: máy tính, cầm dọc, hay tờ ngang (thấp dưới 500 hoặc hẹp dưới 950 đơn vị tờ thì dùng số đo màn nhỏ)</summary>
        public static MtDim Pick(PanelHost host, bool sheet, bool tall)
        {
            if (!sheet) return DESK;
            if (tall) return PORT;
            float h = host.SheetH, w = host.RoomW;
            return (h > 0 && h < 500) || (w > 0 && w < 950) ? SMALL : LAND;
        }

        public static VisualElement El(bool pick = false) => new VisualElement { pickingMode = pick ? PickingMode.Position : PickingMode.Ignore };

        public static Label Txt(string t, int size, string col, bool bold = false, bool wrap = true)
        {
            var l = Lbl(t, size, col, bold); l.style.whiteSpace = wrap ? WhiteSpace.Normal : WhiteSpace.NoWrap;
            if (!wrap) { l.style.overflow = Overflow.Hidden; l.style.textOverflow = TextOverflow.Ellipsis; }
            return l;
        }

        /// <summary>Khung ngoài: nền tối, viền xanh xám, ba góc ngoặc vàng (góc trên phải để nút đóng); máy tính cao cố định, tờ lấp đầy</summary>
        public static VisualElement Root(MtDim d, bool sheet)
        {
            var root = El(true); root.style.alignItems = Align.Stretch; root.style.overflow = Overflow.Hidden;
            if (sheet) { root.style.flexGrow = 1; root.style.flexShrink = 1; root.style.minHeight = 0; } else root.style.height = d.H;
            root.style.backgroundColor = C(BG); Border(root, "#2b4048", 1); Radius(root, 2);
            return root;
        }
        /// <summary>Ba góc ngoặc vàng đè lên mép khung (thêm sau cùng để nằm trên)</summary>
        public static VisualElement Corners()
        {
            var deco = El(); Abs(deco, 0, 0, 0, 0);
            void K(float? l, float? t, float? r, float? b)
            {
                var k = El(); Abs(k, l, t, r, b); k.style.width = k.style.height = 18; var col = C(CORNER);
                k.style.borderLeftWidth = l != null ? 2 : 0; k.style.borderRightWidth = r != null ? 2 : 0; k.style.borderTopWidth = t != null ? 2 : 0; k.style.borderBottomWidth = b != null ? 2 : 0;
                k.style.borderLeftColor = k.style.borderRightColor = k.style.borderTopColor = k.style.borderBottomColor = col;
                deco.Add(k);
            }
            K(4, 4, null, null); K(4, null, null, 4); K(null, null, 4, 4);
            return deco;
        }

        /// <summary>
        /// Thanh tiêu đề: tên bảng, tab (null là không có; cầm dọc xuống hàng riêng), chữ bên phải (ví), nút đóng là ấn "dong" (máy tính kèm chữ
        /// "Đóng [Esc]")
        /// </summary>
        public static VisualElement Header(MtDim d, string title, VisualElement tabs, string right, Action close)
        {
            var box = El(); box.style.flexShrink = 0; box.style.backgroundColor = C(HEAD_BG); box.style.borderBottomWidth = 1; box.style.borderBottomColor = C(LINE);
            var head = Row(); head.style.height = d.Head; head.style.alignItems = Align.Center; head.style.paddingLeft = d.Small ? 14 : 18; head.style.paddingRight = d.Port ? 4 : 8;
            var t = Txt(title, d.FTitle, "#f6e7bf", true, false); t.style.flexShrink = 0; t.style.letterSpacing = 0.6f; t.style.marginRight = d.Small ? 8 : 16; head.Add(t);
            if (tabs != null && d.TabRow <= 0) { tabs.style.alignSelf = Align.Stretch; head.Add(tabs); }
            var sp = El(); sp.style.flexGrow = 1; head.Add(sp);
            if (!string.IsNullOrEmpty(right)) { var w = Txt(right, d.FWallet, "#ffe6a8", true, false); w.style.flexShrink = 0; w.style.marginRight = 8; head.Add(w); }
            var cb = UseDisp(new Button(close) { text = "", tooltip = "Đóng" });
            cb.style.backgroundColor = Color.clear; cb.style.borderLeftWidth = cb.style.borderRightWidth = cb.style.borderTopWidth = cb.style.borderBottomWidth = 0;
            cb.style.marginLeft = cb.style.marginRight = cb.style.marginTop = cb.style.marginBottom = 0; cb.style.paddingLeft = cb.style.paddingRight = cb.style.paddingTop = cb.style.paddingBottom = 0;
            cb.style.flexDirection = FlexDirection.Row; cb.style.alignItems = Align.Center; cb.style.height = d.Close; cb.style.minWidth = d.Close; cb.style.justifyContent = Justify.Center; cb.style.flexShrink = 0;
            cb.Add(UiIcons.Seal("dong", d.CloseIcon));
            if (d.Desk) { var l = Lbl("Đóng [Esc]", 14, "#e6dccb"); l.pickingMode = PickingMode.Ignore; l.style.marginLeft = 6; l.style.marginRight = 4; cb.Add(l); }
            head.Add(cb);
            box.Add(head);
            if (tabs != null && d.TabRow > 0) { tabs.style.height = d.TabRow; box.Add(tabs); }
            return box;
        }

        /// <summary>Hàng tab: tab đang chọn chữ vàng, vạch vàng dưới đáy, nền vàng mờ; cầm dọc các tab chia đều bề ngang</summary>
        public static VisualElement Tabs(MtDim d, string[] names, int on, Action<int> pick)
        {
            var row = Row(); row.style.alignItems = Align.FlexEnd; row.style.flexShrink = 1;
            for (int i = 0; i < names.Length; i++)
            {
                bool sel = i == on; int k = i;
                var b = El(true); b.style.height = d.TabH; b.style.justifyContent = Justify.Center; b.style.alignItems = Align.Center;
                b.style.paddingLeft = b.style.paddingRight = d.TabPad; b.style.borderBottomWidth = 3; b.style.borderBottomColor = sel ? C("#e0b040") : Color.clear;
                if (sel) b.style.backgroundColor = C("#e0b040", 0.12f);
                if (d.Port) { b.style.flexGrow = 1; b.style.flexBasis = 0; }
                else if (i > 0) b.style.marginLeft = 4;
                var l = Txt(names[i], d.FTab, sel ? "#ffe6a8" : DIM, sel, false); l.pickingMode = PickingMode.Ignore; b.Add(l);
                b.AddManipulator(new Clickable(() => pick(k)));
                row.Add(b);
            }
            return row;
        }

        /// <summary>Khối viền xanh xám nền tối (cột danh sách, cột công thức, cột chi tiết)</summary>
        public static VisualElement Box()
        {
            var e = El(); e.style.borderLeftWidth = e.style.borderRightWidth = e.style.borderTopWidth = e.style.borderBottomWidth = 1;
            e.style.borderLeftColor = e.style.borderRightColor = e.style.borderTopColor = e.style.borderBottomColor = C(BOX_BD);
            e.style.backgroundColor = C(BOX_BG); e.style.minHeight = 0; e.style.minWidth = 0; e.style.overflow = Overflow.Hidden;
            return e;
        }

        /// <summary>Vùng cuộn dọc co theo khối (thanh cuộn mảnh)</summary>
        public static ScrollView Scroller()
        {
            var s = Scroll(); s.style.minHeight = 0; s.style.flexGrow = 1; s.style.flexShrink = 1; s.style.flexBasis = 0;
            return s;
        }

        /// <summary>
        /// Ô tranh: viền màu q, nền tối, tranh chiếm 86% ô; số góc dưới phải (đỏ khi thiếu). Thiếu tranh thì ô trống, không vẽ hình thay
        /// </summary>
        public static VisualElement Cell(Texture2D tex, string q, float size, string num = null, bool bad = false, int fnum = 13, float bw = 1)
        {
            var o = El(); o.style.width = o.style.height = size; o.style.flexShrink = 0; Radius(o, 4);
            o.style.backgroundColor = C("#0b0807"); Border(o, q ?? CELL_BD, 1, bw);
            if (tex != null)
            {
                var im = El(); Abs(im, size * 0.07f, size * 0.07f, size * 0.07f, size * 0.07f);
                im.style.backgroundImage = new StyleBackground(tex); im.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit; o.Add(im);
            }
            if (!string.IsNullOrEmpty(num))
            {
                var n = Lbl(num, fnum, bad ? BAD : "#ffffff", true); Abs(n, null, null, 3, -2); n.style.whiteSpace = WhiteSpace.NoWrap;
                n.style.unityTextOutlineWidth = 1; n.style.unityTextOutlineColor = Color.black; o.Add(n);
            }
            return o;
        }

        /// <summary>Ô nguyên liệu: ô tranh, số có/cần trên ô, tên món dưới ô; thiếu thì số và tên đỏ</summary>
        public static VisualElement Ov(MtDim d, Texture2D tex, string name, string num, bool bad, VisualElement custom = null)
        {
            var e = El(); e.style.width = d.OvW; e.style.alignItems = Align.Center; e.style.flexShrink = 0;
            var c = custom ?? Cell(tex, null, d.Ov, num, bad, d.FOvNum); c.style.marginBottom = 4; e.Add(c);
            var l = Txt(name, d.FOv, bad ? BAD : CAP); l.style.unityTextAlign = TextAnchor.UpperCenter; e.Add(l);
            return e;
        }

        /// <summary>
        /// Nút ấn kiểu kiếm hiệp: ấn icon và chữ nhỏ đậm bên dưới; không được thì mờ nhưng vẫn bấm được để nghe lý do (bảng tự hiện lý do)
        /// </summary>
        public static Button Seal(MtDim d, string icon, string caption, Action fn, bool ok, string col = TX, float size = 0, float w = 0)
        {
            float s = size > 0 ? size : d.Seal;
            var b = UseDisp(new Button(fn) { text = "", tooltip = caption });
            b.style.backgroundColor = Color.clear; b.style.borderLeftWidth = b.style.borderRightWidth = b.style.borderTopWidth = b.style.borderBottomWidth = 0;
            b.style.flexDirection = FlexDirection.Column; b.style.alignItems = Align.Center; b.style.justifyContent = Justify.FlexStart; b.style.flexShrink = 0;
            b.style.width = w > 0 ? w : d.SealW; b.style.minHeight = size > 0 ? s + 18 : d.SealH;
            b.style.paddingLeft = b.style.paddingRight = 0; b.style.paddingTop = b.style.paddingBottom = 0; b.style.marginLeft = b.style.marginRight = 0; b.style.marginTop = b.style.marginBottom = 0;
            b.style.opacity = ok ? 1 : 0.42f;
            var seal = UiIcons.Seal(icon, s); seal.style.marginBottom = 2; b.Add(seal);
            var l = Txt(caption, d.FSeal, col, true); l.pickingMode = PickingMode.Ignore; l.style.unityTextAlign = TextAnchor.UpperCenter; b.Add(l);
            b.RegisterCallback<PointerEnterEvent>(_ => seal.style.scale = new Scale(new Vector2(1.08f, 1.08f)));
            b.RegisterCallback<PointerLeaveEvent>(_ => seal.style.scale = new Scale(Vector2.one));
            return b;
        }

        /// <summary>Thanh tiến độ: khung viền, nền tối, phần đầy màu col theo frac (0..1); trả về phần đầy để cập nhật bề rộng mỗi khung</summary>
        public static VisualElement Bar(VisualElement parent, float frac, string col, float h, out VisualElement fill)
        {
            var bar = El(); bar.style.height = h; bar.style.backgroundColor = C("#071014"); Border(bar, CELL_BD, 1); bar.style.overflow = Overflow.Hidden; bar.style.flexShrink = 0;
            fill = El(); Abs(fill, 0, 0, null, 0); fill.style.width = Length.Percent(Mathf.Clamp01(frac) * 100); fill.style.backgroundColor = C(col); bar.Add(fill);
            parent.Add(bar);
            return bar;
        }

        /// <summary>Màu theo bậc màu của tầng Chân Võ ở vòng ấn, tab Kỷ Yếu: chưa luyện xám xanh, rồi đồng, bạc, vàng, dung nham (ChanVoPanel.GradeColor)</summary>
        public static string Grade(int g) => g <= 0 ? "#6d8a92" : ChanVoPanel.GradeColor(g);
        /// <summary>Bậc màu của tầng i ở cấp v (0 khi chưa luyện)</summary>
        public static int GradeOf(LacKiem.Data.CvApp a, int i, double v) => a == null || v <= 0 ? 0 : LacKiem.Data.ChanVoData.Grade(a.L[i].Lo, a.L[i].Hi, v);

        /// <summary>Hàng tám ấn nhỏ báo cấp tám tầng (tab Kỷ Yếu, khối Chân Võ ở tab Mật tịch): vòng viền màu bậc, số cấp ở giữa</summary>
        public static VisualElement Tam8(LacKiem.Data.CvApp a, System.Collections.Generic.IList<double> lv, float size = 26, int fs = 13)
        {
            var row = Row(true); row.style.marginTop = 6;
            for (int i = 0; i < LacKiem.Data.ChanVoData.LAYERS; i++)
            {
                double v = lv != null && i < lv.Count ? lv[i] : 0; string col = Grade(GradeOf(a, i, v));
                var s = El(); s.style.width = s.style.height = size; Radius(s, size / 2); Border(s, col, 1, 2); s.style.backgroundColor = C("#071014");
                s.style.justifyContent = Justify.Center; s.style.alignItems = Align.Center; s.style.marginRight = 4; s.style.marginBottom = 2;
                var l = Lbl(Fmt.Num(v), fs, col, true); l.style.unityTextAlign = TextAnchor.MiddleCenter; s.Add(l);
                row.Add(s);
            }
            return row;
        }

        /// <summary>Dòng số hai cột: nhãn xám bên trái, giá trị đậm bên phải, kẻ mảnh trên đầu</summary>
        public static VisualElement Sm(MtDim d, string label, string value, string col = "#f2f6f7")
        {
            var r = Row(); r.style.justifyContent = Justify.SpaceBetween; r.style.alignItems = Align.FlexStart; r.style.paddingTop = r.style.paddingBottom = d.SmPad;
            r.style.borderTopWidth = 1; r.style.borderTopColor = C(SUB);
            var a = Txt(label, d.FSm, DIM, false, false); a.style.flexShrink = 0; a.style.marginRight = 10; r.Add(a);
            var b = Txt(value, d.FSm, col, true); b.style.unityTextAlign = TextAnchor.UpperRight; b.style.flexShrink = 1; r.Add(b);
            return r;
        }
    }
}
