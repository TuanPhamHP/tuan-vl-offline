using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Cửa sổ dựng theo tranh và tọa độ ini gốc của JX2 (Rương chứa đồ ui/d869935d, Hành trang update_c/4b7593bb, Mở rộng hành trang
    /// update_c/0fd2045a; chủ dự án 23/12/2026: "làm đúng thiết kế source offline, bao gồm hình ảnh cũng như số lượng"). Tọa độ truyền vào
    /// là điểm ảnh gốc của ini, nhân K khi dựng. Tranh ở Resources/Ui/Jx2/ do Tools/Jx2Gen/gen_ui.py giải từ .spr (nút có khung _1 nhấn,
    /// _2 rê chuột); thiếu tranh (máy chưa có dữ liệu JX2) thì nền tối thay.
    /// </summary>
    public sealed class Jx2Win
    {
        /// <summary>Màu chữ theo ini: tiêu đề, nhãn tiền, vàng, bạc, đồng, dòng phụ (Tiền Xu, Kim Phiếu…), sức chứa</summary>
        public const string TITLE = "#a6ffca", LABEL = "#82ca9c", GOLD = "#ffbc00", SILVER = "#ffffff", COPPER = "#a7cb8c", LINE = "#28f5e6", WEIGHT = "#bebebe";
        /// <summary>Bước ô của lưới vật phẩm: ItemBox rộng 205 cho 5 ô, cao 41 mỗi hàng (UnitBorder 3)</summary>
        public const float PITCH = 41;

        public readonly VisualElement Root;
        public readonly float K;

        public static Texture2D Tex(string name) => ItemArt.UiPiece("Jx2/" + name);

        /// <summary>
        /// Tranh khung JX2 bán trong suốt (gần nửa điểm ảnh của khung Hành trang có alpha dưới 1): quái, tên quái hiện xuyên qua lưới ô
        /// (chủ dự án 23/12/2026 báo lỗi). Lót một lớp nền tối đặc phía sau tranh (bản web trộn màu tuyến tính nên nền gần đặc vẫn lộ),
        /// thụt BACK_IN mỗi mép để không lộ ra ngoài góc bo.
        /// </summary>
        const float BACK_IN = 3;
        static readonly Color BACK = new Color(0.02f, 0.05f, 0.055f, 1);

        public Jx2Win(string frame, float w, float h, float k) : this(frame, w, h, k, 0, 0, 0) { }

        /// <summary>
        /// Cửa sổ rộng w mà tranh khung chỉ phủ artW đầu (Hành trang có cột tab túi đặt sát mép phải khung, chủ dự án chốt 29/12/2026);
        /// phần còn lại trong suốt
        /// </summary>
        public Jx2Win(string frame, float w, float h, float k, float artW) : this(frame, w, h, k, 0, 0, 0, artW) { }

        /// <summary>
        /// Khung kéo cao (Hành trang thêm hàng ô cho cao bằng bảng Nhân vật, chủ dự án 25/12/2026): tranh cắt ở splitY, dải
        /// [splitY, splitY + stripH) lặp thêm extra lần rồi tới phần còn lại của tranh, nên khung cao h + extra × stripH (điểm ảnh gốc)
        /// mà mép, góc, ô không méo. extra 0 là khung nguyên tranh. artW dương thì tranh chỉ phủ artW đầu của bề rộng w
        /// </summary>
        public Jx2Win(string frame, float w, float h, float k, float splitY, float stripH, int extra, float artW = 0)
        {
            K = k; float th = h + Math.Max(0, extra) * stripH, aw = artW > 0 ? Math.Min(artW, w) : w;
            Root = new VisualElement { pickingMode = PickingMode.Position };
            Root.style.width = w * k; Root.style.height = th * k; Root.style.flexShrink = 0; Root.style.position = Position.Relative;
            var t = Tex(frame);
            if (t == null)
            {
                var plain = new VisualElement { pickingMode = PickingMode.Ignore }; plain.style.backgroundColor = new Color(0.07f, 0.13f, 0.14f, 0.96f);
                Place(plain, 0, 0, aw, th); return;
            }
            var back = new VisualElement { pickingMode = PickingMode.Ignore };
            back.style.backgroundColor = BACK; Ui.Radius(back, 4 * k);
            Place(back, BACK_IN, BACK_IN, aw - BACK_IN * 2, th - BACK_IN * 2);
            if (extra <= 0) { Piece(t, aw, h, 0, 0, h); return; }
            Piece(t, aw, h, 0, 0, splitY);
            for (int i = 0; i < extra; i++) Piece(t, aw, h, splitY, splitY + i * stripH, stripH);
            Piece(t, aw, h, splitY, splitY + extra * stripH, h - splitY);
        }

        /// <summary>Một dải cao dh của tranh khung (tranh trải đủ w × h như khung gốc) lấy từ dòng srcY, đặt ở dòng dstY; ngoài dải thì cắt</summary>
        void Piece(Texture2D t, float w, float h, float srcY, float dstY, float dh)
        {
            var clip = new VisualElement { pickingMode = PickingMode.Ignore }; clip.style.overflow = Overflow.Hidden;
            Place(clip, 0, dstY, w, dh);
            var art = new VisualElement { pickingMode = PickingMode.Ignore };
            art.style.backgroundImage = new StyleBackground(t); art.style.unityBackgroundScaleMode = ScaleMode.StretchToFill;
            art.style.position = Position.Absolute; art.style.left = 0; art.style.top = -srcY * K; art.style.width = w * K; art.style.height = h * K;
            clip.Add(art);
        }

        VisualElement Place(VisualElement e, float x, float y, float w, float h)
        {
            e.style.position = Position.Absolute; e.style.left = x * K; e.style.top = y * K;
            if (w > 0) e.style.width = w * K; if (h > 0) e.style.height = h * K;
            Root.Add(e); return e;
        }

        /// <summary>Tranh tĩnh tại (x, y); w, h âm thì lấy cỡ tranh</summary>
        public VisualElement Img(string name, float x, float y, float w = -1, float h = -1)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore };
            var t = Tex(name);
            if (t != null) { e.style.backgroundImage = new StyleBackground(t); e.style.unityBackgroundScaleMode = ScaleMode.StretchToFill; if (w < 0) w = t.width; if (h < 0) h = t.height; }
            return Place(e, x, y, w, h);
        }

        /// <summary>Khối chứa đặt tuyệt đối (lưới ô, lớp chọn số tiền)</summary>
        public VisualElement Box(float x, float y, float w, float h, bool pick = false)
        {
            var e = new VisualElement { pickingMode = pick ? PickingMode.Position : PickingMode.Ignore };
            return Place(e, x, y, w, h);
        }

        /// <summary>Nút tranh ba khung (thường, nhấn _1, rê chuột _2), cỡ theo tranh; on false thì mờ và không bấm được</summary>
        public Button Btn(string name, float x, float y, string tip, Action fn, bool on = true)
        {
            var b = Art(name, tip, fn, on, out var up);
            return (Button)Place(b, x, y, up != null ? up.width : 23, up != null ? up.height : 26);
        }

        /// <summary>Nút tranh JX2 đứng riêng, không đặt vào cửa sổ, cỡ tranh nhân k (nút đóng của thẻ đồ dạng modal)</summary>
        public static Button ArtBtn(string name, string tip, Action fn, float k, bool on = true)
        {
            var b = Art(name, tip, fn, on, out var up);
            b.style.width = (up != null ? up.width : 23) * k; b.style.height = (up != null ? up.height : 26) * k; b.style.flexShrink = 0;
            return b;
        }

        /// <summary>Nút tranh: tranh thường, _1 khi nhấn, _2 khi rê chuột; on false thì mờ và không bấm được</summary>
        static Button Art(string name, string tip, Action fn, bool on, out Texture2D up)
        {
            up = Tex(name); Texture2D up0 = up, down = Tex(name + "_1") ?? up, over = Tex(name + "_2") ?? up;
            var b = new Button(fn) { text = "", tooltip = tip };
            b.style.backgroundColor = Color.clear;
            b.style.borderLeftWidth = b.style.borderRightWidth = b.style.borderTopWidth = b.style.borderBottomWidth = 0;
            b.style.paddingLeft = b.style.paddingRight = b.style.paddingTop = b.style.paddingBottom = 0;
            b.style.marginLeft = b.style.marginRight = b.style.marginTop = b.style.marginBottom = 0;
            void Show(Texture2D t) { if (t != null) b.style.backgroundImage = new StyleBackground(t); }
            Show(up0); b.style.unityBackgroundScaleMode = ScaleMode.StretchToFill;
            b.RegisterCallback<PointerEnterEvent>(_ => { if (b.enabledSelf) Show(over); });
            b.RegisterCallback<PointerLeaveEvent>(_ => Show(up0));
            b.RegisterCallback<PointerDownEvent>(_ => { if (b.enabledSelf) Show(down); }, TrickleDown.TrickleDown);
            b.RegisterCallback<PointerUpEvent>(_ => Show(over), TrickleDown.TrickleDown);
            b.SetEnabled(on); if (!on) b.style.opacity = 0.4f;
            return b;
        }

        /// <summary>
        /// Nút ấn tiên hiệp (UiIcons) cỡ size đặt tại (x, y), cho chức năng JX2 không có (Bán hàng loạt, Phân giải hàng loạt): tranh JX2
        /// gốc của ô đó (Tách, Bày bán) không gợi được việc nút làm. Rê chuột phóng nhẹ ấn; on false thì mờ và không bấm được.
        /// </summary>
        public Button IconBtn(string icon, float x, float y, float size, string tip, Action fn, bool on = true)
        {
            var b = new Button(fn) { text = "", tooltip = tip };
            b.style.backgroundColor = Color.clear;
            b.style.borderLeftWidth = b.style.borderRightWidth = b.style.borderTopWidth = b.style.borderBottomWidth = 0;
            b.style.paddingLeft = b.style.paddingRight = b.style.paddingTop = b.style.paddingBottom = 0;
            b.style.marginLeft = b.style.marginRight = b.style.marginTop = b.style.marginBottom = 0;
            b.style.alignItems = Align.Center; b.style.justifyContent = Justify.Center;
            var s = UiIcons.Seal(icon, size * K); b.Add(s);
            b.RegisterCallback<PointerEnterEvent>(_ => { if (b.enabledSelf) s.style.scale = new Scale(new Vector2(1.12f, 1.12f)); });
            b.RegisterCallback<PointerLeaveEvent>(_ => s.style.scale = new Scale(Vector2.one));
            b.SetEnabled(on); if (!on) b.style.opacity = 0.4f;
            return (Button)Place(b, x, y, size, size);
        }

        /// <summary>
        /// Tab túi dọc của Hành trang (chủ dự án chốt 29/12/2026 theo hành trang JX2 bản điện thoại; client JX2 offline không có tranh tab
        /// túi nên dựng khối bo góc tô màu, đặt tranh túi art của nút Mở rộng hành trang và số túi): đang chọn nền xanh lá viền sáng, túi
        /// khác nền xám; túi còn khóa thêm ổ khóa (tranh khóa rương) dưới số
        /// </summary>
        public Button Tab(float x, float y, float w, float h, bool on, bool locked, string art, string num, string tip, Action fn)
        {
            var b = new Button(fn) { text = "", tooltip = tip };
            b.style.paddingLeft = b.style.paddingRight = b.style.paddingTop = b.style.paddingBottom = 0;
            b.style.marginLeft = b.style.marginRight = b.style.marginTop = b.style.marginBottom = 0;
            Color bg = on ? new Color(0.22f, 0.50f, 0.32f, 0.97f) : new Color(0.19f, 0.24f, 0.23f, 0.97f), line = Ui.C(on ? "#a9f0b8" : "#6f7f7b");
            b.style.backgroundColor = bg;
            b.style.borderLeftWidth = b.style.borderRightWidth = b.style.borderTopWidth = b.style.borderBottomWidth = 1.5f * K;
            b.style.borderLeftColor = b.style.borderRightColor = b.style.borderTopColor = b.style.borderBottomColor = line;
            Ui.Radius(b, 3 * K);
            b.style.flexDirection = FlexDirection.Column; b.style.alignItems = Align.Center; b.style.justifyContent = Justify.Center;
            var ic = new VisualElement { pickingMode = PickingMode.Ignore }; var t = Tex(art);
            if (t != null) { ic.style.backgroundImage = new StyleBackground(t); ic.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit; }
            ic.style.width = 23 * K; ic.style.height = 26 * K; ic.style.flexShrink = 0; if (locked) ic.style.opacity = 0.55f;
            b.Add(ic);
            var l = Ui.UseBold(new Label(num) { pickingMode = PickingMode.Ignore });
            l.style.fontSize = Mathf.Max(11, 17 * K); l.style.color = Ui.C(on ? "#ffffff" : "#c8d2cf"); l.style.unityTextAlign = TextAnchor.MiddleCenter;
            l.style.unityTextOutlineColor = Color.black; l.style.unityTextOutlineWidth = 0.18f;
            l.style.paddingLeft = l.style.paddingRight = l.style.paddingTop = l.style.paddingBottom = 0;
            l.style.marginLeft = l.style.marginRight = l.style.marginBottom = 0; l.style.marginTop = 2 * K;
            b.Add(l);
            if (locked)
            {
                var lk = new VisualElement { pickingMode = PickingMode.Ignore }; var lt = Tex("btn_lock_box");
                if (lt != null) { lk.style.backgroundImage = new StyleBackground(lt); lk.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit; }
                lk.style.width = 14 * K; lk.style.height = 16 * K; lk.style.marginTop = 2 * K; lk.style.flexShrink = 0;
                b.Add(lk);
            }
            // Rê chuột: tab khác sáng viền lên
            if (!on)
            {
                var hi = Ui.C("#b9d8c4");
                b.RegisterCallback<PointerEnterEvent>(_ => b.style.borderLeftColor = b.style.borderRightColor = b.style.borderTopColor = b.style.borderBottomColor = hi);
                b.RegisterCallback<PointerLeaveEvent>(_ => b.style.borderLeftColor = b.style.borderRightColor = b.style.borderTopColor = b.style.borderBottomColor = line);
            }
            return (Button)Place(b, x, y, w, h);
        }

        /// <summary>Chữ viền đen như ini (BorderColor 0,0,0); font là cỡ ini, nhân K</summary>
        public Label Text(string t, float x, float y, float w, float h, int font, string col, TextAnchor align = TextAnchor.MiddleLeft)
        {
            var l = Ui.UseBold(new Label(t ?? "") { pickingMode = PickingMode.Ignore });
            l.style.fontSize = Mathf.Max(9, font * K); l.style.color = Ui.C(col); l.style.unityTextAlign = align;
            l.style.unityTextOutlineColor = Color.black; l.style.unityTextOutlineWidth = 0.18f;
            l.style.whiteSpace = WhiteSpace.NoWrap; l.style.overflow = Overflow.Visible;
            l.style.paddingLeft = l.style.paddingRight = l.style.paddingTop = l.style.paddingBottom = 0;
            l.style.marginLeft = l.style.marginRight = l.style.marginTop = l.style.marginBottom = 0;
            Place(l, x, y, w, h);
            return l;
        }

        /// <summary>Đặt phần tử e vào ô thứ i của lưới (x0, y0) cols cột, bước PITCH, thụt lề 2 mỗi bên (ô 37)</summary>
        public void Cell(VisualElement e, int i, float x0, float y0, int cols)
        {
            float x = x0 + (i % cols) * PITCH + 2, y = y0 + (i / cols) * PITCH + 2;
            e.style.marginLeft = e.style.marginRight = e.style.marginTop = e.style.marginBottom = 0;
            Place(e, x, y, -1, -1);
        }

        /// <summary>Cỡ ô vật phẩm trong lưới (điểm ảnh sau khi nhân K)</summary>
        public float CellSize => (PITCH - 4) * K;
    }
}
