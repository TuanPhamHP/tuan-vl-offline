using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Khung giao diện chung của Tiểu Thế Giới. Phần đầu là khuôn mới của bản 2 (docs/thiet-ke/giao-dien/tieu-the-gioi-2.md mục 8, số đo
    /// chép từ style-moi/cong-cu/man.html, base.css và man-khu/index.html): giấy, gỗ, viền nâu, Oswald 600; nút hình 116, thẻ cột 116, ô 88,
    /// hộp, thanh 28, nhãn tròn 46, viên chọn 50, bong bóng, nhãn khu, nút chữ. Mọi cỡ tính theo khung thiết kế 1710 × 842 đơn vị.
    /// Phần sau (đánh dấu "Khuôn cũ") là bảng tối màu của bản 1, giữ tới khi không còn chỗ dùng.
    /// </summary>
    public static class TtgUi
    {
        /* ================= Khuôn mới (bản 2) ================= */

        /// <summary>Màu khuôn mới: giấy, giấy đậm, gỗ, gỗ đậm, viền, chữ, chọn, báo (mục 8) và các màu phụ của man.html</summary>
        public const string GIAY = "#fbf1d9", GIAY_DAM = "#f3e2bd", GO = "#c98d54", GO_DAM = "#a56a38", VIEN = "#5a3820", CHU = "#4a2c17", CHON = "#f3c14c", BAO = "#d8432f",
            COT = "#ecd3a4", VIEN_THE = "#a57a48", VIEN_O = "#b48a56", NEN_CHON = "#ffe9a6", VANH = "#f0b93a", CHU_H = "#7a4a22", CHU_LD = "#7d5733", CHU_X = "#5d3d22",
            XANH = "#4d7f2a", DO = "#b92d1b", NEN_THANH = "#e2c998", NEN_BONG = "#fffaf0", NEN_CANH = "#a9cf7a", NEN_THIEU = "#f7c7b8";
        /// <summary>Khung thiết kế 1710 × 842, thanh trên 76 (viền dưới 5), cột thẻ 148, cảnh trong 660 × 766, nút hình 116, ô 88</summary>
        public const float MAN_W = 1710, MAN_H = 842, TOP_H = 76, TAB_W = 148, PIC_W = 660, PIC_H = 766, NUT = 116, O_SZ = 88;

        /// <summary>Đặt phần tử tuyệt đối ở (x, y) trong cha, w, h âm là để tự co</summary>
        public static T At<T>(T e, float x, float y, float w = -1, float h = -1) where T : VisualElement
        {
            e.style.position = Position.Absolute; e.style.left = x; e.style.top = y;
            if (w >= 0) e.style.width = w; if (h >= 0) e.style.height = h;
            return e;
        }

        /// <summary>Chữ Oswald 600 (không nhỏ hơn FS_MIN); wrap là cho xuống dòng, không thì giữ một dòng</summary>
        public static Label Chu(string t, int size = 22, string col = CHU, bool wrap = false)
        {
            var l = Ui.Lbl(t, Math.Max(FS_MIN, size), col); l.style.whiteSpace = wrap ? WhiteSpace.Normal : WhiteSpace.NoWrap;
            l.style.paddingLeft = l.style.paddingRight = l.style.paddingTop = l.style.paddingBottom = 0; l.style.marginLeft = l.style.marginRight = l.style.marginTop = l.style.marginBottom = 0;
            return l;
        }
        /// <summary>Tên lớn 38 (class ten)</summary>
        public static Label Ten(string t) => Chu(t, 38);
        /// <summary>Đề mục 24 màu #7a4a22 (class h)</summary>
        public static Label H(string t) => Chu(t, 24, CHU_H);
        /// <summary>Lời dẫn 22 màu #7d5733, xuống dòng (class ld)</summary>
        public static Label Ld(string t) => Chu(t, 22, CHU_LD, true);
        /// <summary>Dòng phụ 22 màu #5d3d22 (class x)</summary>
        public static Label X(string t, string col = CHU_X, bool wrap = false) => Chu(t, 22, col, wrap);

        /// <summary>Tranh trong gói Tiểu Thế Giới vẽ vừa ô (giữ tỷ lệ), không nhận chạm</summary>
        public static VisualElement Hinh(string name, float w, float h) => Pic(TtgArt.Tex(name), w, h);

        /// <summary>Nền giấy viền nâu, bo r (dùng cho viên, hộp, nút chữ)</summary>
        static void Khung(VisualElement e, string bg, string edge, float w, float r)
        {
            e.style.backgroundColor = C(bg); Ui.Border(e, edge, 1, w); Ui.Radius(e, r);
        }

        /// <summary>Nhãn tròn cao 46 (class pill): hình 32 rồi chữ 23; icon null là chỉ chữ. Chạm được nếu có fn</summary>
        public static VisualElement Pill(string icon, string text, Action fn = null)
        {
            var p = new VisualElement { pickingMode = fn != null ? PickingMode.Position : PickingMode.Ignore };
            p.style.flexDirection = FlexDirection.Row; p.style.alignItems = Align.Center; p.style.height = 46; p.style.flexShrink = 0;
            Khung(p, GIAY, VIEN, 3, 23); p.style.paddingLeft = icon != null ? 10 : 18; p.style.paddingRight = 18; p.style.paddingBottom = 1;
            if (icon != null) { var i = Hinh(icon, 32, 32); i.style.marginRight = 8; p.Add(i); }
            p.Add(Chu(text, 23));
            if (fn != null) p.RegisterCallback<ClickEvent>(_ => fn());
            return p;
        }

        /// <summary>
        /// Nút hình 116 × 116 (class nut): nền khung_nut, nút chính khung_nut_chinh; hình 68 × 52 ở (24, 15), chữ 20 cách đáy 21. khoa khác null
        /// thì nút mờ (class mo), chạm chỉ báo lý do qua say. tex thay cho tranh theo tên icon; nho là nút 90 × 112 (class n4, bốn nút ở Kho)
        /// </summary>
        public static VisualElement Nut(string icon, string label, Action fn, Action<string> say = null, bool chinh = false, string khoa = null, Texture2D tex = null, bool nho = false)
        {
            var b = new VisualElement { pickingMode = PickingMode.Position }; b.style.width = nho ? 90 : NUT; b.style.height = nho ? 112 : NUT; b.style.flexShrink = 0;
            b.style.backgroundImage = new StyleBackground(TtgArt.Tex(chinh && khoa == null ? "khung_nut_chinh" : "khung_nut")); b.style.unityBackgroundScaleMode = ScaleMode.StretchToFill;
            var ic = Pic(tex ?? TtgArt.Tex(icon), nho ? 58 : 68, 52); At(ic, nho ? 16 : 24, 15); b.Add(ic);
            var l = Chu(label, 20); l.style.position = Position.Absolute; l.style.left = 0; l.style.right = 0; l.style.bottom = 19; l.style.unityTextAlign = TextAnchor.MiddleCenter; b.Add(l);
            if (khoa != null) { b.style.opacity = 0.6f; ic.style.unityBackgroundImageTintColor = new Color(0.7f, 0.7f, 0.7f); }
            b.RegisterCallback<ClickEvent>(_ => { if (khoa != null) say?.Invoke(khoa); else fn?.Invoke(); });
            return b;
        }

        /// <summary>Thẻ ở cột trái 116 × 116 (class th): hình 70 × 62, chữ 20; on là nền vàng viền nâu; khoa thì mờ, chạm báo lý do</summary>
        public static VisualElement The(string icon, string label, bool on, Action fn, Action<string> say = null, string khoa = null)
        {
            var t = new VisualElement { pickingMode = PickingMode.Position }; t.style.width = NUT; t.style.height = NUT; t.style.alignItems = Align.Center; t.style.paddingTop = 3;
            Khung(t, on ? CHON : GIAY, on ? VIEN : VIEN_THE, 4, 18);
            t.Add(Hinh(icon, 70, 62));
            var l = Chu(label, 20); l.style.unityTextAlign = TextAnchor.MiddleCenter; t.Add(l);
            if (khoa != null) t.style.opacity = 0.5f;
            t.RegisterCallback<ClickEvent>(_ => { if (khoa != null) say?.Invoke(khoa); else fn?.Invoke(); });
            return t;
        }

        /// <summary>
        /// Ô vật phẩm (class o): nền giấy đậm, viền 3 #b48a56, bo 16, hình 64 giữa ô; em là số góc phải dưới; chon là nền vàng viền nâu 4 kèm
        /// vành vàng ngoài; khoa mờ 45%; thieu viền đỏ, số đỏ
        /// </summary>
        public static VisualElement O(Texture2D tex, string em = null, bool chon = false, bool khoa = false, bool thieu = false, float w = O_SZ, float h = O_SZ, float img = 64)
        {
            var o = new VisualElement { pickingMode = PickingMode.Position }; o.style.width = w; o.style.height = h; o.style.flexShrink = 0; o.style.alignItems = Align.Center; o.style.justifyContent = Justify.Center;
            Khung(o, chon ? NEN_CHON : GIAY_DAM, chon ? VIEN : thieu ? BAO : VIEN_O, chon ? 4 : 3, 16);
            if (chon) { var v = new VisualElement { pickingMode = PickingMode.Ignore }; Ui.Abs(v, -8, -8, -8, -8); Ui.Border(v, VANH, 1, 4); Ui.Radius(v, 22); o.Add(v); }
            if (tex != null) o.Add(Pic(tex, img, img));
            if (em != null)
            {
                var n = Chu(em, 20, thieu ? DO : CHU); n.style.position = Position.Absolute; n.style.right = 5; n.style.bottom = -1;
                n.style.unityTextOutlineColor = C(GIAY); n.style.unityTextOutlineWidth = 0.28f; o.Add(n);
            }
            if (khoa) o.style.opacity = 0.45f;
            return o;
        }

        /// <summary>Ô có hình và chữ dưới (ô việc, món chế): hình img, chữ 20</summary>
        public static VisualElement OChu(Texture2D tex, string text, float w, float h, float img = 58, bool chon = false, bool khoa = false)
        {
            var o = O(null, null, chon, khoa, false, w, h); o.style.justifyContent = Justify.Center;
            o.Add(Pic(tex, img, img)); var l = Chu(text, 20); l.style.unityTextAlign = TextAnchor.MiddleCenter; o.Add(l);
            return o;
        }

        /// <summary>Hộp (class box): nền giấy đậm, viền 3 #b48a56, bo 18; chon là nền vàng nhạt viền nâu 4; thieu viền đỏ</summary>
        public static VisualElement Hop(bool chon = false, bool thieu = false)
        {
            var b = new VisualElement { pickingMode = PickingMode.Ignore };
            Khung(b, chon ? NEN_CHON : GIAY_DAM, chon ? VIEN : thieu ? BAO : VIEN_O, chon ? 4 : 3, 18);
            return b;
        }

        /// <summary>Thanh cao h (class bar, mặc định 28): viền nâu 3, nền #e2c998, phần đầy màu col theo k (0..1), chữ 18 giữa thanh</summary>
        public static VisualElement Thanh(double k, string col, string text = null, float h = 28)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore }; e.style.height = h; e.style.overflow = Overflow.Hidden;
            Khung(e, NEN_THANH, VIEN, 3, h / 2);
            var f = new VisualElement { pickingMode = PickingMode.Ignore }; Ui.Abs(f, 0, 0, null, 0); f.style.width = Length.Percent(Mathf.Clamp01((float)k) * 100); f.style.backgroundColor = C(col); e.Add(f);
            if (text != null) { var l = Chu(text, 18); Ui.Abs(l, 0, 0, 0, 0); l.style.unityTextAlign = TextAnchor.MiddleCenter; e.Add(l); }
            return e;
        }

        /// <summary>Thanh chia phần (tỷ lệ phẩm): cao 44, viền nâu 3 bo 14, mỗi phần (tỷ lệ, màu, chữ 20); phần dưới 6% thì bỏ chữ</summary>
        public static VisualElement Phan(params (double k, string col, string text)[] ps)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore }; e.style.height = 44; e.style.flexDirection = FlexDirection.Row; e.style.overflow = Overflow.Hidden;
            Khung(e, NEN_THANH, VIEN, 3, 14);
            foreach (var (k, col, text) in ps)
            {
                if (k <= 0) continue;
                var p = new VisualElement { pickingMode = PickingMode.Ignore }; p.style.width = Length.Percent((float)k * 100); p.style.backgroundColor = C(col); p.style.justifyContent = Justify.Center; p.style.overflow = Overflow.Hidden;
                if (k >= 0.06) { var l = Chu(text, 20); l.style.unityTextAlign = TextAnchor.MiddleCenter; p.Add(l); }
                e.Add(p);
            }
            return e;
        }

        /// <summary>Viên chọn cao 50 (class loc): hình 34 rồi chữ 22; on nền vàng viền nâu; bg đổi nền (viên đếm của Linh điền); chạm được nếu có fn</summary>
        public static VisualElement Loc(string icon, string text, bool on = false, Action fn = null, string bg = null, float h = 50)
        {
            var p = new VisualElement { pickingMode = fn != null ? PickingMode.Position : PickingMode.Ignore };
            p.style.flexDirection = FlexDirection.Row; p.style.alignItems = Align.Center; p.style.height = h; p.style.flexShrink = 0; p.style.paddingLeft = p.style.paddingRight = 20;
            Khung(p, bg ?? (on ? CHON : GIAY), on ? VIEN : VIEN_THE, 3, h / 2);
            if (icon != null) { var i = Hinh(icon, 34, 34); i.style.marginRight = 8; p.Add(i); }
            p.Add(Chu(text, 22));
            if (fn != null) p.RegisterCallback<ClickEvent>(_ => fn());
            return p;
        }

        /// <summary>Nút cộng, trừ 60 × 60 (class pm): chạm gọi tap, giữ quá 0,5 giây gọi hold (nếu có) thay cho tap</summary>
        public static VisualElement Pm(string glyph, Action tap, Action hold = null)
        {
            var b = new VisualElement { pickingMode = PickingMode.Position }; b.style.width = 60; b.style.height = 60; b.style.alignItems = Align.Center; b.style.justifyContent = Justify.Center;
            Khung(b, GIAY, VIEN, 4, 16);
            var l = Chu(glyph, 40); l.style.marginTop = -6; b.Add(l);
            float down = -1;
            b.RegisterCallback<PointerDownEvent>(_ => down = Time.unscaledTime);
            b.RegisterCallback<PointerLeaveEvent>(_ => down = -1);
            b.RegisterCallback<PointerUpEvent>(_ => { bool held = down >= 0 && Time.unscaledTime - down > 0.5f; bool was = down >= 0; down = -1; if (!was) return; if (held && hold != null) hold(); else tap?.Invoke(); });
            return b;
        }

        /// <summary>
        /// Bong bóng thoại (class bong): nền #fffaf0, viền nâu 4, bo 22, chữ 24 giữa; đuôi vuông xoay 45° ở giữa đáy. Đặt bằng At rồi đặt
        /// maxWidth hay width. Dùng cho màn tính năng, màn khu (người nói, biển quảng cáo)
        /// </summary>
        public static VisualElement Bong(string text, float size = 24)
        {
            var b = new VisualElement { pickingMode = PickingMode.Ignore };
            Khung(b, NEN_BONG, VIEN, 4, 22); b.style.paddingLeft = b.style.paddingRight = 20; b.style.paddingTop = b.style.paddingBottom = 10;
            var tail = new VisualElement { pickingMode = PickingMode.Ignore }; tail.style.position = Position.Absolute; tail.style.width = 22; tail.style.height = 22;
            tail.style.left = Length.Percent(50); tail.style.bottom = -15; tail.style.translate = new Translate(-11, 0); tail.style.rotate = new Rotate(45);
            tail.style.backgroundColor = C(NEN_BONG); tail.style.borderRightWidth = tail.style.borderBottomWidth = 4; tail.style.borderRightColor = tail.style.borderBottomColor = C(VIEN);
            b.Add(tail);
            var l = Chu(text, (int)size, CHU, true); l.style.unityTextAlign = TextAnchor.MiddleCenter; b.Add(l);
            return b;
        }

        /// <summary>Nhãn khu trên map (class l): viền nâu 3, bo 14, chữ 23, cao ít nhất 44; toi là khu có nút (nền nâu chữ giấy, viền giấy)</summary>
        public static Label Nhan(string text, bool toi = false)
        {
            var l = Chu(text, 23, toi ? GIAY : CHU); l.style.minHeight = 44; l.style.unityTextAlign = TextAnchor.MiddleCenter;
            Khung(l, toi ? VIEN : GIAY, toi ? GIAY : VIEN, 3, 14); l.style.paddingLeft = l.style.paddingRight = 14; l.style.paddingTop = 3; l.style.paddingBottom = 5;
            return l;
        }

        /// <summary>
        /// Nút chữ của màn khu, map (class nut của man-khu): viền nâu 4, bo 20, chữ 26, cao ít nhất 64, bóng gỗ đậm 4 dưới đáy; vang là nền
        /// vàng; icon (nếu có) cao 44 đặt trước chữ. Trả phần tử ngoài (gồm bóng) để đặt vị trí
        /// </summary>
        public static VisualElement NutChu(string icon, string text, Action fn, bool vang = false, int size = 26)
        {
            var o = new VisualElement { pickingMode = PickingMode.Position }; o.style.backgroundColor = C(GO_DAM); Ui.Radius(o, 20); o.style.paddingBottom = 4; o.style.flexShrink = 0;
            var b = new VisualElement { pickingMode = PickingMode.Ignore }; b.style.flexDirection = FlexDirection.Row; b.style.alignItems = Align.Center; b.style.minHeight = size >= 26 ? 64 : 54;
            Khung(b, vang ? CHON : GIAY, VIEN, 4, 20); b.style.paddingLeft = b.style.paddingRight = size >= 26 ? 22 : 16; b.style.paddingTop = 3; b.style.paddingBottom = 5;
            if (icon != null) { var i = Hinh(icon, 44, 44); i.style.marginRight = 12; b.Add(i); }
            b.Add(Chu(text, size)); o.Add(b);
            o.RegisterCallback<PointerDownEvent>(_ => { o.style.paddingBottom = 1; o.style.marginTop = 3; });
            o.RegisterCallback<PointerUpEvent>(_ => { o.style.paddingBottom = 4; o.style.marginTop = 0; });
            o.RegisterCallback<PointerLeaveEvent>(_ => { o.style.paddingBottom = 4; o.style.marginTop = 0; });
            o.RegisterCallback<ClickEvent>(_ => fn?.Invoke());
            return o;
        }

        /// <summary>Hàng ngang có khoảng cách gap giữa các con (flex gap của CSS: lề phải mỗi con trừ con cuối do người gọi bỏ qua), wrap thì xuống dòng</summary>
        public static VisualElement Hang(float gap = 12, bool wrap = false, params VisualElement[] cs)
        {
            var r = new VisualElement { pickingMode = PickingMode.Ignore }; r.style.flexDirection = FlexDirection.Row; r.style.alignItems = Align.Center;
            if (wrap) r.style.flexWrap = Wrap.Wrap;
            foreach (var c in cs) HangAdd(r, c, gap);
            return r;
        }
        /// <summary>Thêm con vào hàng của Hang với lề phải gap (và lề dưới gap nếu hàng xuống dòng)</summary>
        public static void HangAdd(VisualElement r, VisualElement c, float gap = 12)
        {
            if (c == null) return; c.style.marginRight = gap; if (r.style.flexWrap.value == Wrap.Wrap) c.style.marginBottom = gap; r.Add(c);
        }

        /* ================= Khuôn cũ (bản 1) ================= */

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
