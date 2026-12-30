using System;
using System.Collections.Generic;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Thanh menu dưới phải và khung bảng. Hai kiểu:
    /// - Máy tính (chuột, màn đủ rộng): khung giữa màn hình như cũ. Mỗi lúc một bảng chính; bảng nào khai Companion thì khi
    ///   màn hình rộng từ WIDE đơn vị panel, bảng kèm hiện cạnh bên trong khung thứ hai (Túi đồ cạnh Nhân vật, giao-dien/trang-bi.md mục 2).
    /// - Tờ (cảm ứng, hoặc màn hẹp, thấp dưới NARROW_W × NARROW_H điểm ảnh CSS): một tờ phủ gần kín lớp HUD (lớp HUD đã chừa
    ///   safeArea), thanh trên có tiêu đề hoặc tab và nút đóng tròn to. Mỗi lúc một bảng; bảng chính và bảng kèm gộp thành tab
    ///   (Nhân vật | Túi đồ). Tờ dựng theo đơn vị tờ rồi phóng bằng style.scale, 1 đơn vị tờ = SHEET_PX điểm ảnh CSS, nên các bảng
    ///   cũ giữ nguyên số đo mà chữ, nút vẫn đủ to trên điện thoại; sau mỗi lần dựng nâng cỡ chữ tối thiểu và chiều cao nút (Touchify).
    /// </summary>
    public sealed class PanelHost
    {
        /// <summary>Bề rộng màn hình (đơn vị panel) từ đó mở hai bảng cạnh nhau</summary>
        public const float WIDE = 1100;
        /// <summary>Phần cộng thêm vào tổng bề rộng hai bảng khi xét bảng kèm: lề deck 16 mỗi bên, lề khung 6 mỗi bên của hai khung</summary>
        const float SIDE_PAD = 16 * 2 + 6 * 4;
        /// <summary>
        /// 1 đơn vị tờ bằng bao nhiêu điểm ảnh CSS (bản web) hoặc dp (bản cài). Chủ dự án 19/12/2026: bảng trên điện thoại to quá cỡ so
        /// với game kiếm hiệp cùng cỡ màn (chữ thân bảng ở đó khoảng 11 px, ô đồ khoảng 36 px), nên hạ từ 1,1 xuống 0,8: chữ 14 thành
        /// khoảng 11 px, nút cao TOUCH_BTN thành khoảng 32 px.
        /// </summary>
        public const float SHEET_PX = 0.8f;
        /// <summary>Lề cộng vào bề rộng bảng (GamePanel.Width) khi bảng mở dạng tờ: tờ là cửa sổ gọn giữa màn, không phủ kín màn hình</summary>
        const float SHEET_PAD = 28;
        /// <summary>Màn (điểm ảnh CSS) hẹp hoặc thấp hơn mức này thì mở dạng tờ cả khi dùng chuột</summary>
        const float NARROW_W = 960, NARROW_H = 560;
        /// <summary>Tờ không lớn quá mức này (đơn vị tờ); máy tính bảng thì căn giữa</summary>
        const float SHEET_MAX_W = 1180, SHEET_MAX_H = 820;
        /// <summary>Lề phải của khung tờ sát mép phải (GamePanel.SheetRight)</summary>
        const float SHEET_EDGE = 10;
        /// <summary>Trong tờ: nút cao tối thiểu (đơn vị tờ, khoảng 44 px CSS), cỡ chữ tối thiểu, cỡ nút đóng</summary>
        public const float TOUCH_BTN = 40; const int MIN_FONT = 13; const float CLOSE = 40;
        /// <summary>Cỡ nút đóng và chiều cao tab của bảng dày đặc (GamePanel.Dense)</summary>
        const float CLOSE_DENSE = 32;
        /// <summary>Lề deck khi bảng đặt sát lề (GamePanel.Edges): khung gần sát mép màn, đè lên HUD</summary>
        public const float EDGE_PAD = 8;
        VisualElement sheetBar;

        sealed class Slot
        {
            public VisualElement Frame, Body, Corners, Bar;
            /// <summary>Lớp nổi ngoài mép khung (GamePanel.Aside)</summary>
            public VisualElement Aside;
            public Label Title;
            public Button Close;
            public GamePanel P;
            public double Rev = -1;
            /// <summary>Bảng và phái lúc tô khung lần trước: chỉ tô lại khi đổi</summary>
            public string Painted;
        }

        readonly App app;
        readonly VisualElement layer, menu, deck;
        readonly Slot main, side, sheet;
        readonly Slot[] slots;
        /// <summary>Tờ: lớp phóng (style.scale), hàng tab, hai kiểu thân (cuộn chung, hoặc bảng tự chia cột cuộn riêng)</summary>
        readonly VisualElement sheetRoot, sheetTabs, sheetFill;
        readonly ScrollView sheetScroll;
        /// <summary>
        /// Các bảng trong tờ gộp tab theo thứ tự hiện: bảng chính và bảng kèm (Companion), hoặc cả nhóm GamePanel.SheetGroup (Nhân vật, Túi đồ,
        /// Nga Mi); một phần tử là tờ một bảng
        /// </summary>
        readonly List<GamePanel> tabs = new List<GamePanel>();
        float zoom = -1, fitW, fitH;

        /// <summary>Đang mở bảng dạng tờ (điện thoại, màn hẹp); bảng đọc để chọn bố cục</summary>
        public bool Sheet { get; private set; }
        /// <summary>
        /// Bề ngang dành cho một bảng (đơn vị của khung đang dùng: lớp bảng, hay lớp tờ khi Sheet), trừ lề hai bên; 0 khi chưa đo được.
        /// Bảng ghép hai cửa sổ (Thủ khố, sạp) lấy cỡ này để đẩy hai cửa sổ ra sát hai lề, chừa giữa màn trống (chủ dự án 24/12/2026)
        /// </summary>
        public float RoomW
        {
            get
            {
                float w = Sheet ? (zoom > 0 ? fitW / zoom : 0) : layer.resolvedStyle.width;
                return float.IsNaN(w) || w <= 0 ? 0 : w - (Sheet ? SHEET_PAD : SIDE_PAD);
            }
        }
        /// <summary>Chiều cao dành cho khung bảng sát lề (máy tính: lớp bảng trừ lề EDGE_PAD hai đầu); 0 khi chưa đo được hay đang ở tờ</summary>
        public float RoomH
        {
            get
            {
                if (Sheet) return 0; float h = layer.resolvedStyle.height;
                return float.IsNaN(h) || h <= 0 ? 0 : h - EDGE_PAD * 2;
            }
        }
        /// <summary>Chiều cao lớp tờ (đơn vị tờ, gồm cả thanh tiêu đề của khung); 0 khi chưa đo được hay không ở tờ</summary>
        public float SheetH => Sheet && zoom > 0 && fitH > 0 ? fitH / zoom : 0;
        /// <summary>Màn đang dọc (cao hơn rộng rõ rệt): bảng dạng tờ xếp các khối theo chiều đứng. Đổi hướng lúc đang mở thì dựng lại bảng</summary>
        public bool Tall { get; private set; }
        readonly List<GamePanel> panels = new List<GamePanel>();
        readonly Dictionary<string, Button> menuBtn = new Dictionary<string, Button>();
        /// <summary>Người chơi đã đóng bảng kèm: không tự mở lại tới lần mở bảng chính sau</summary>
        bool sideOff;

        public PanelHost(App app, VisualElement layer)
        {
            this.app = app; this.layer = layer;
            menu = Row(true); Abs(menu, null, null, 12, 12); menu.style.justifyContent = Justify.FlexEnd; menu.style.maxWidth = 420;
            layer.Add(menu);

            // Sàn đặt khung: phủ màn hình, không bắt chuột; khung căn giữa, hai khung xếp ngang và co lại khi thiếu chỗ
            deck = new VisualElement { pickingMode = PickingMode.Ignore };
            Abs(deck, 0, 0, 0, 0);
            deck.style.flexDirection = FlexDirection.Row; deck.style.justifyContent = Justify.Center; deck.style.alignItems = Align.Center;
            deck.style.paddingLeft = deck.style.paddingRight = 16; // Chừa khung máu, bảng nhiệm vụ ở trên và thanh chiêu, menu ở dưới
            deck.style.paddingTop = 110; deck.style.paddingBottom = 150;
            layer.Add(deck);

            main = MakeSlot(Close, "Đóng [Esc]"); side = MakeSlot(CloseSide, "Đóng");
            deck.Add(main.Frame);

            // Tờ phủ lớp HUD: nền tối mờ phía sau, khung căn giữa (chỉ chạm tới trần SHEET_MAX trên máy tính bảng)
            sheetRoot = new VisualElement { pickingMode = PickingMode.Position }; Abs(sheetRoot, 0, 0);
            sheetRoot.style.transformOrigin = new TransformOrigin(0, 0, 0);
            sheetRoot.style.backgroundColor = C("#000000", 0.55f);
            sheetRoot.style.alignItems = Align.Center; sheetRoot.style.justifyContent = Justify.Center;
            sheetRoot.style.display = DisplayStyle.None;
            layer.Add(sheetRoot);
            sheet = MakeSheet(out sheetTabs, out sheetScroll, out sheetFill);
            sheetRoot.Add(sheet.Frame);
            slots = new[] { main, side, sheet };
            Sheet = Quality.Touch;
        }

        /// <summary>Khung tờ: thanh trên (tiêu đề hoặc tab, nút đóng tròn), thân cuộn chung hoặc thân lấp đầy</summary>
        Slot MakeSheet(out VisualElement tabs, out ScrollView scroll, out VisualElement fill)
        {
            var s = new Slot();
            var f = Box(10, "#120d0a", 1); f.pickingMode = PickingMode.Position;
            f.style.width = Length.Percent(100); f.style.height = Length.Percent(100);
            f.style.maxWidth = SHEET_MAX_W; f.style.maxHeight = SHEET_MAX_H;
            f.style.paddingTop = 6; f.style.paddingBottom = 8;
            s.Corners = new VisualElement { pickingMode = PickingMode.Ignore }; Abs(s.Corners, 0, 0, 0, 0);
            f.Add(s.Corners);
            var bar = Row(); bar.style.height = CLOSE + 4; bar.style.flexShrink = 0; bar.style.marginBottom = 6;
            bar.style.borderBottomWidth = 1; bar.style.borderBottomColor = C("#ffffff", 0.08f); sheetBar = bar;
            s.Title = Lbl("", 20, "#ffe6a8", true); s.Title.style.marginRight = 14; s.Title.style.flexShrink = 0; bar.Add(s.Title);
            tabs = Row(); tabs.style.flexGrow = 1; tabs.style.flexShrink = 1; tabs.style.alignSelf = Align.Stretch; tabs.style.alignItems = Align.FlexEnd;
            bar.Add(tabs);
            s.Close = Btn("×", Close, "#2a1a14", 28);
            s.Close.style.width = s.Close.style.height = CLOSE; s.Close.style.flexShrink = 0;
            s.Close.style.paddingLeft = s.Close.style.paddingRight = s.Close.style.paddingTop = s.Close.style.paddingBottom = 0;
            s.Close.style.marginLeft = 8; s.Close.style.marginRight = 0;
            bar.Add(s.Close);
            f.Add(bar); s.Bar = bar;
            scroll = new ScrollView(ScrollViewMode.Vertical) { horizontalScrollerVisibility = ScrollerVisibility.Hidden };
            scroll.style.flexGrow = 1; scroll.style.flexShrink = 1; FixScroll(scroll);
            scroll.verticalScroller.style.width = 8;
            f.Add(scroll);
            // Thân lấp đầy: bảng tự chia cột, mỗi cột cuộn riêng (Túi đồ, Nhân vật); minHeight 0 để co theo tờ
            fill = new VisualElement { pickingMode = PickingMode.Ignore };
            fill.style.flexGrow = 1; fill.style.flexShrink = 1; fill.style.minHeight = 0; fill.style.overflow = Overflow.Hidden;
            fill.style.display = DisplayStyle.None;
            f.Add(fill);
            s.Body = scroll;
            s.Frame = f;
            return s;
        }

        Slot MakeSlot(Action close, string closeText)
        {
            var s = new Slot();
            var f = Box(14, "#120d0a", 1); f.pickingMode = PickingMode.Position;
            f.style.maxHeight = Length.Percent(100); f.style.flexShrink = 0; f.style.marginLeft = f.style.marginRight = 6;
            f.style.display = DisplayStyle.None;
            s.Corners = new VisualElement { pickingMode = PickingMode.Ignore }; Abs(s.Corners, 0, 0, 0, 0);
            f.Add(s.Corners);
            var bar = Row(); bar.style.justifyContent = Justify.SpaceBetween; bar.style.marginBottom = 8;
            s.Title = Lbl("", 20, "#ffe6a8", true); bar.Add(s.Title);
            s.Close = Btn(closeText, close, "#2a1a14", 13); bar.Add(s.Close);
            f.Add(bar); s.Bar = bar;
            // Thân bảng là vùng cuộn: nội dung dài cuộn được thay vì bị ép co và đè lên nhau (phần tử con của UI Toolkit mặc định được co)
            var sv = new ScrollView(ScrollViewMode.Vertical) { horizontalScrollerVisibility = ScrollerVisibility.Hidden };
            sv.style.flexGrow = 1; sv.style.flexShrink = 1; FixScroll(sv);
            s.Body = sv;
            f.Add(s.Body);
            // Lớp nổi ngoài mép khung: không bắt chuột, chỉ nội dung bảng đặt vào mới bắt
            s.Aside = new VisualElement { pickingMode = PickingMode.Ignore };
            s.Aside.style.position = Position.Absolute; s.Aside.style.top = 0; s.Aside.style.bottom = 0;
            f.Add(s.Aside);
            s.Frame = f;
            return s;
        }

        public bool IsOpen => main.P != null || sheet.P != null;

        /// <summary>Ẩn, hiện thanh menu chữ (HUD mới dùng hàng icon tròn ở góc trên phải; phím tắt vẫn chạy)</summary>
        public void ShowMenu(bool on) => menu.style.display = on ? DisplayStyle.Flex : DisplayStyle.None;
        /// <summary>Bảng id đang hiện (chính, kèm hoặc trong tờ), để HUD sáng icon tương ứng</summary>
        public bool Shown(string id) => main.P?.Id == id || side.P?.Id == id || sheet.P?.Id == id;
        /// <summary>Tên phím tắt của bảng; null nếu không có</summary>
        public string KeyOf(string id) { var p = panels.Find(x => x.Id == id); return p?.Hotkey != null ? KeyName(p.Hotkey.Value) : null; }
        /// <summary>Đã đăng ký bảng id chưa (nút mở bảng của bản sau hỏi trước, chưa có thì báo thay vì im lặng)</summary>
        public bool Has(string id) => panels.Exists(x => x.Id == id);
        public string OpenId => (sheet.P ?? main.P)?.Id;

        public void Add(GamePanel p)
        {
            panels.Add(p);
            if (!p.InMenu) return;
            var label = p.Hotkey != null ? $"{p.Title} [{KeyName(p.Hotkey.Value)}]" : p.Title;
            var b = Btn(label, () => Toggle(p.Id), "#24201a", 13);
            menuBtn[p.Id] = b; menu.Add(b);
        }

        /// <summary>Bấm nút hoặc phím của bảng đang hiện (chính hay kèm) thì đóng cả hai; trong tờ, bảng ở tab khác thì chuyển tab</summary>
        public void Toggle(string id)
        {
            if (Redirect != null && Redirect(id, true)) return;
            if (Sheet ? sheet.P?.Id == id : main.P?.Id == id || side.P?.Id == id) Close(); else Open(id);
        }

        /// <summary>
        /// Chuyển lời mở bảng sang nơi khác: trả true là đã lo (bảng id không mở ở đây). Hud dùng cho ba cửa hàng mở thành quầy hàng trong tấm
        /// hội thoại NPC (shop-npc, shop-doctor, shop-merchant; npc.md mục 3.7); toggle là lời mở từ Toggle (bấm lần nữa thì đóng)
        /// </summary>
        public Func<string, bool, bool> Redirect;

        public void Open(string id)
        {
            if (Redirect != null && Redirect(id, false)) return;
            var p = panels.Find(x => x.Id == id);
            if (p == null || app.G == null) return;
            Fit();
            if (Sheet) { OpenSheet(p); return; }
            Hide(sheet);
            Hide(side);
            if (main.P != null && main.P != p) Hide(main);
            sideOff = false;
            bool again = main.P == p;
            Show(main, p);
            if (again) { p.OnOpen(app.G); Draw(main, app.G); }
            SyncSide();
            Layout();
            Highlight();
        }

        public void Close()
        {
            if (!IsOpen) return;
            Hide(side); Hide(main); Hide(sheet);
            Layout();
            Highlight();
        }

        /// <summary>
        /// Xếp deck: bảng sát lề (GamePanel.Edges) thì lề nhỏ, hai bảng đẩy ra hai mép (một bảng thì về mép của nó: bảng có bảng kèm
        /// đứng trước là bảng bên phải), deck lên trên cùng lớp HUD để khung đè lên HUD; bảng thường căn giữa, chừa HUD trên dưới như cũ
        /// </summary>
        void Layout()
        {
            var p = main.P;
            if (p != null && p.Edges)
            {
                deck.style.paddingLeft = deck.style.paddingRight = deck.style.paddingTop = deck.style.paddingBottom = EDGE_PAD;
                deck.style.justifyContent = side.P != null ? Justify.SpaceBetween : p.CompanionFirst ? Justify.FlexEnd : Justify.FlexStart;
                deck.BringToFront();
                return;
            }
            deck.style.paddingLeft = deck.style.paddingRight = 16;
            deck.style.paddingTop = 110; deck.style.paddingBottom = 150;
            deck.style.justifyContent = Justify.Center;
        }

        /* ---------- Tờ ---------- */

        /// <summary>Mở bảng trong tờ. Bảng đang thuộc nhóm tab thì chỉ chuyển tab; bảng có Companion thì gộp hai bảng thành tab.</summary>
        void OpenSheet(GamePanel p)
        {
            Hide(side); Hide(main);
            if (!tabs.Contains(p) || !GroupOk())
            {
                tabs.Clear();
                var grp = p.SheetGroup;
                if (grp != null) { foreach (var id in grp) { var gp = panels.Find(x => x.Id == id); if (gp != null && (gp == p || gp.InGroup(app.G))) tabs.Add(gp); } }
                else
                {
                    var cp = p.Companion != null ? panels.Find(x => x.Id == p.Companion) : null;
                    if (cp == p) cp = null;
                    if (cp == null) tabs.Add(p);
                    else if (p.CompanionFirst) { tabs.Add(cp); tabs.Add(p); }
                    else { tabs.Add(p); tabs.Add(cp); }
                }
            }
            bool again = sheet.P == p;
            sheetRoot.style.display = DisplayStyle.Flex;
            Show(sheet, p);
            if (again) { p.OnOpen(app.G); Draw(sheet, app.G); }
            SheetTabs();
            Highlight();
        }

        /// <summary>Nhóm tab đang dựng còn đúng (bảng nào của nhóm vừa hiện thêm, như tab Nga Mi sau khi bái sư, thì dựng lại)</summary>
        bool GroupOk()
        {
            var grp = tabs.Count > 0 ? tabs[0].SheetGroup : null; if (grp == null) return true;
            int n = 0; foreach (var id in grp) { var gp = panels.Find(x => x.Id == id); if (gp != null && (tabs.Contains(gp) || gp.InGroup(app.G))) n++; }
            return n == tabs.Count;
        }

        /// <summary>Hàng tab trên thanh tờ (chỉ khi gộp từ hai bảng); tab đang mở màu nhấn, gạch dưới</summary>
        void SheetTabs()
        {
            sheetTabs.Clear();
            bool two = tabs.Count > 1;
            sheet.Title.style.display = two ? DisplayStyle.None : DisplayStyle.Flex;
            if (!two) return;
            var g = app.G; var ac = Theme.Of(g?.C.Sect).Ac; bool dense = sheet.P != null && sheet.P.Dense;
            foreach (var t in tabs)
            {
                var tp = t; bool on = sheet.P == t;
                var b = new Button(() => { if (sheet.P != tp) { Show(sheet, tp); SheetTabs(); Highlight(); } }) { text = t.Title };
                b.style.fontSize = dense ? 14 : 18; b.style.color = on ? Theme.Col(ac) : C("#a89c88");
                UseDisp(b);
                b.style.backgroundColor = on ? Theme.Col(ac, 0.10f) : Color.clear;
                b.style.height = dense ? CLOSE_DENSE : CLOSE; b.style.minWidth = dense ? 84 : 120; b.style.paddingLeft = b.style.paddingRight = dense ? 12 : 18;
                b.style.marginLeft = 0; b.style.marginRight = 4; b.style.marginTop = b.style.marginBottom = 0;
                b.style.borderLeftWidth = b.style.borderRightWidth = b.style.borderTopWidth = 0;
                b.style.borderBottomWidth = dense ? 2 : 3; b.style.borderBottomColor = on ? Theme.Col(ac) : Color.clear;
                Radius(b, 0); b.style.borderTopLeftRadius = b.style.borderTopRightRadius = 4;
                sheetTabs.Add(b);
            }
        }

        /// <summary>
        /// Chọn kiểu khung theo màn và đặt cỡ lớp tờ: đơn vị panel cho 1 px CSS = Dpr × (đơn vị panel / điểm ảnh màn hình),
        /// như cỡ nút chạm của Hud. Gọi lúc mở bảng và mỗi khung khi đang mở; chỉ ghi style khi đổi, không cấp phát.
        /// </summary>
        void Fit()
        {
            var pnl = layer.panel; if (pnl == null) return;
            float lw = layer.resolvedStyle.width, lh = layer.resolvedStyle.height;
            if (float.IsNaN(lw) || float.IsNaN(lh) || lw <= 0 || lh <= 0) return;
            var a = RuntimePanelUtils.ScreenToPanel(pnl, Vector2.zero);
            var b = RuntimePanelUtils.ScreenToPanel(pnl, new Vector2(Screen.width, Screen.height));
            float ky = Mathf.Abs(b.y - a.y) / Mathf.Max(1, Screen.height);
            float css = Mathf.Max(0.05f, Quality.Dpr * ky);
            bool want = Quality.Touch || lw / css < NARROW_W || lh / css < NARROW_H;
            float z = css * SHEET_PX;
            if (Mathf.Abs(z - zoom) > 1e-4f || Mathf.Abs(lw - fitW) > 0.5f || Mathf.Abs(lh - fitH) > 0.5f)
            {
                zoom = z; fitW = lw; fitH = lh;
                sheetRoot.style.width = lw / z; sheetRoot.style.height = lh / z;
                sheetRoot.style.scale = new Scale(new Vector3(z, z, 1));
            }
            bool tall = lh > lw * 1.15f;
            if (tall != Tall)
            {
                Tall = tall;
                if (want == Sheet && sheet.P != null) { Show(sheet, sheet.P); Draw(sheet, app.G); SheetTabs(); }
            }
            if (want == Sheet) return;
            // Đổi kiểu khung khi đang mở (xoay máy, bật cảm ứng): đóng rồi mở lại đúng bảng đó theo kiểu mới
            var cur = sheet.P ?? main.P;
            Sheet = want;
            if (cur == null) return;
            Hide(side); Hide(main); Hide(sheet);
            Open(cur.Id);
        }

        /// <summary>
        /// Sau mỗi lần dựng bảng trong tờ: chữ nhỏ hơn MIN_FONT nâng lên MIN_FONT, nút không đặt cỡ cố định thì cao tối thiểu TOUCH_BTN.
        /// Duyệt cây bằng chỉ số, không cấp phát.
        /// </summary>
        static void Touchify(VisualElement e)
        {
            if (e is TextElement t)
            {
                var fs = t.style.fontSize;
                if (fs.keyword == StyleKeyword.Undefined && fs.value.unit == LengthUnit.Pixel && fs.value.value < MIN_FONT) t.style.fontSize = MIN_FONT;
            }
            if (e is Button bt && bt.style.height.keyword == StyleKeyword.Null && bt.style.minHeight.keyword == StyleKeyword.Null)
                bt.style.minHeight = TOUCH_BTN;
            var h = e.hierarchy;
            for (int i = 0; i < h.childCount; i++) Touchify(h[i]);
        }

        /// <summary>Đóng bảng kèm: xếp lại deck để bảng còn lại về đúng mép của nó (Hành trang sát mép phải), không đứng lại theo kiểu dàn hai mép</summary>
        void CloseSide() { Hide(side); sideOff = true; Layout(); Highlight(); }

        void Show(Slot s, GamePanel p)
        {
            var g = app.G;
            if (s.P != p)
            {
                s.P?.OnClose(); s.Body.Clear(); s.P = p;
                if (s == sheet)
                {
                    // Bảng tự chia cột cuộn riêng thì dùng thân lấp đầy, còn lại thân cuộn chung
                    s.Body = p.SheetFill ? sheetFill : (VisualElement)sheetScroll;
                    sheetFill.style.display = p.SheetFill ? DisplayStyle.Flex : DisplayStyle.None;
                    sheetScroll.style.display = p.SheetFill ? DisplayStyle.None : DisplayStyle.Flex;
                    sheetScroll.scrollOffset = Vector2.zero;
                }
                // Mở bảng (hay chuyển tab tờ) thì các vùng cuộn giữ chỗ của bảng (Ui.Keep, khóa "<id>.…") về đầu như lần mở đầu tiên
                Ui.ForgetScroll(p.Id + ".");
                s.Body.Clear(); p.Attach(app, this, s.Body); p.OnOpen(g);
            }
            s.Title.text = p.Title;
            if (s == sheet) SheetSize(s);
            if (s != sheet)
            {
                s.Frame.style.width = p.Width;
                s.Frame.style.flexShrink = p.MinWidth > 0 ? 1 : 0;
                if (p.MinWidth > 0) s.Frame.style.minWidth = p.MinWidth; else s.Frame.style.minWidth = StyleKeyword.Auto;
                // Lớp nổi bên phải khung, hay bên trái khi bảng đứng sát lề phải
                s.Aside.style.left = p.AsideLeft ? StyleKeyword.Auto : Length.Percent(100);
                s.Aside.style.right = p.AsideLeft ? Length.Percent(100) : StyleKeyword.Auto;
                s.Aside.style.marginLeft = p.AsideLeft ? 0 : 6; s.Aside.style.marginRight = p.AsideLeft ? 6 : 0;
                s.Aside.style.alignItems = p.AsideLeft ? Align.FlexEnd : Align.FlexStart;
            }
            s.Frame.style.display = DisplayStyle.Flex;
            Draw(s, g);
        }

        /// <summary>
        /// Cỡ khung tờ theo bảng đang mở. Gọi lúc mở và sau mỗi lần dựng lại, vì bảng có thể đổi SheetBox theo trạng thái
        /// (Túi đồ rộng ra khi đang xem thẻ một món).
        /// </summary>
        void SheetSize(Slot s)
        {
            var p = s.P; if (p == null) return;
                // Bảng gọn: khung nhỏ căn giữa màn, thanh trên và nút đóng thấp lại; bảng thường lấp đầy như cũ
            var box = p.SheetBox; float bh = p.Dense ? CLOSE_DENSE : CLOSE;
            // Bảng sát mép phải (GamePanel.SheetRight, Hành trang) hay căn giữa màn
            sheetRoot.style.alignItems = p.SheetRight ? Align.FlexEnd : Align.Center; sheetRoot.style.paddingRight = p.SheetRight ? SHEET_EDGE : 0;
            // Bề rộng theo bảng (cửa sổ gọn giữa màn như game kiếm hiệp trên điện thoại); màn hẹp hơn thì co theo màn
            s.Frame.style.maxWidth = box.x > 0 ? box.x : Mathf.Min(SHEET_MAX_W, p.Width + SHEET_PAD);
            // Chừa mép trên dưới: bảng dài không dán sát mép màn hình
            if (box.y > 0) s.Frame.style.maxHeight = box.y; else s.Frame.style.maxHeight = Length.Percent(95);
            // Bảng cuộn chung cao theo nội dung (tới trần thì cuộn); bảng tự chia cột cần chiều cao xác định nên lấp đầy
            s.Frame.style.height = p.SheetFill || box.y > 0 ? Length.Percent(100) : new StyleLength(StyleKeyword.Auto);
            sheetScroll.style.flexGrow = p.SheetFill ? 1 : 0;
            sheetBar.style.height = bh + 4; sheetBar.style.marginBottom = p.Dense ? 4 : 6;
            s.Close.style.width = s.Close.style.height = bh; s.Close.style.fontSize = p.Dense ? 20 : 28;
        }

        /// <summary>Tô khung, dựng lại thân bảng; trong tờ thì nâng cỡ chữ, nút cho màn chạm</summary>
        void Draw(Slot s, Game g)
        {
            Paint(s, s.P, g);
            s.Aside?.Clear(); s.P.AttachAside(s == sheet ? null : s.Aside);
            s.Body.Clear(); s.P.Render(g); s.Rev = g.Rev;
            if (s == sheet) { SheetSize(s); if (!s.P.Dense) Touchify(s.Body); }
            else
            {
                // Bề rộng bảng đổi theo trạng thái (Túi đồ mở cửa sổ Mở rộng): khung theo kịp, không thì nội dung tràn khỏi khung và mép màn
                if (s.Frame.style.width.value.value != s.P.Width) s.Frame.style.width = s.P.Width;
                // Chiều cao cố định của bảng sát lề đổi theo chiều cao màn
                float fh = s.P.FrameH;
                if (fh > 0) { if (s.Frame.style.height.value.value != fh) s.Frame.style.height = fh; }
                else if (s.Frame.style.height.keyword != StyleKeyword.Auto) s.Frame.style.height = StyleKeyword.Auto;
            }
        }

        void Hide(Slot s)
        {
            if (s.P == null) return;
            s.P.OnClose(); s.P = null; s.Painted = null; s.Body.Clear(); s.Aside?.Clear(); s.Frame.style.display = DisplayStyle.None;
            if (s == sheet) { sheetRoot.style.display = DisplayStyle.None; tabs.Clear(); sheetTabs.Clear(); }
        }

        /// <summary>
        /// Khung theo token (nền --bg0, viền và tiêu đề --ac của phái, bốn góc) hoặc khung nâu cũ. Nền khung đặc hẳn: bản web trộn màu
        /// trong không gian tuyến tính, nền tối độ đục 0,97 trên cỏ sáng vẫn lộ chữ bảng nhiệm vụ và quái phía sau (chủ dự án 23/12/2026)
        /// </summary>
        void Paint(Slot s, GamePanel p, Game g)
        {
            // Bảng đổi Bare theo hướng màn (Trò Chuyện màn dọc tự vẽ khung) thì tô lại khi đổi
            string key = p.Id + "|" + (p.Themed && g != null ? g.C.Sect : "") + (p.Bare ? "|bare" : "");
            if (s.Painted == key) return;
            s.Painted = key;
            var f = s.Frame; s.Corners.Clear();
            // Bảng tự vẽ khung (GamePanel.Bare): không nền, viền, lề, thanh tiêu đề
            s.Bar.style.display = p.Bare ? DisplayStyle.None : DisplayStyle.Flex;
            if (p.Bare)
            {
                f.style.backgroundColor = Color.clear; Border(f, "#000000", 0, 0); Radius(f, 0);
                f.style.paddingLeft = f.style.paddingRight = f.style.paddingTop = f.style.paddingBottom = 0;
                return;
            }
            if (s == sheet) { f.style.paddingLeft = f.style.paddingRight = 10; f.style.paddingTop = 6; f.style.paddingBottom = 8; }
            else { f.style.paddingLeft = f.style.paddingRight = 14; f.style.paddingTop = f.style.paddingBottom = 14 * 0.7f; }
            if (p.Themed && g != null)
            {
                var t = Theme.Of(g.C.Sect);
                f.style.backgroundColor = Theme.Col(Theme.BG0); Border(f, t.Ac, 0.5f); Radius(f, 3);
                s.Title.style.color = Theme.Col(t.Ac); s.Title.style.letterSpacing = 1.5f;
                s.Close.style.backgroundColor = Theme.Col(Theme.BG2); s.Close.style.color = Theme.Col(Theme.TX2);
                s.Close.style.borderLeftColor = s.Close.style.borderRightColor = s.Close.style.borderTopColor = s.Close.style.borderBottomColor = Theme.Col(Theme.TX4, 0.8f);
                Radius(s.Close, 2);
                // Bốn góc ngoặc vuông màu nhấn, quầng mờ theo --aura (thay khung 9-slice khi chưa có tranh khung)
                GearUi.Corners(s.Corners, Theme.Col(t.Ac, 0.9f), 18, 2, 4);
                var glow = new VisualElement { pickingMode = PickingMode.Ignore }; Abs(glow, -4, -4, -4, -4);
                Border(glow, t.Ac2, 0.06f + t.Aura * 0.25f, 3); Radius(glow, 6);
                s.Corners.Add(glow);
            }
            else
            {
                f.style.backgroundColor = C("#120d0a"); Border(f, "#c9a24a", 0.45f); Radius(f, 6);
                s.Title.style.color = C("#ffe6a8"); s.Title.style.letterSpacing = 0;
                s.Close.style.backgroundColor = C("#2a1a14", 0.92f); s.Close.style.color = C("#f6ead0");
                Border(s.Close, "#c9a24a", 0.7f); Radius(s.Close, 5);
            }
            if (s == sheet) { Radius(s.Close, CLOSE / 2); s.Title.style.fontSize = 20; }
        }

        /// <summary>
        /// Mở hay ẩn bảng kèm theo bề rộng màn hình: màn từ WIDE và hai bảng cộng lề deck, lề khung vừa bề ngang lớp. Bảng chính rộng ra
        /// (Túi đồ mở cửa sổ Mở rộng) thì bảng kèm ẩn, hẹp lại thì hiện lại (chủ dự án 23/12/2026: cột thẻ Túi đồ từng tràn khỏi mép phải)
        /// </summary>
        void SyncSide()
        {
            var p = main.P;
            float w = layer.resolvedStyle.width;
            bool known = !float.IsNaN(w) && w > 0;
            string want = p != null && (!known || w >= WIDE) && !sideOff ? p.Companion : null;
            var cp = Find(want);
            if (cp != null && known && p.Width + cp.Width + SIDE_PAD > w) { want = null; cp = null; }
            if (want == side.P?.Id) return;
            Hide(side);
            if (want == null) { Layout(); Highlight(); return; }
            if (cp == null || cp == p) return;
            side.Frame.RemoveFromHierarchy();
            if (p.CompanionFirst) deck.Insert(0, side.Frame); else deck.Add(side.Frame);
            Show(side, cp);
            Layout();
            Highlight();
        }

        /// <summary>Bảng theo id (null nếu không có); duyệt bằng chỉ số vì SyncSide gọi mỗi khung</summary>
        GamePanel Find(string id)
        {
            if (id == null) return null;
            for (int i = 0; i < panels.Count; i++) if (panels[i].Id == id) return panels[i];
            return null;
        }

        void Highlight()
        {
            foreach (var kv in menuBtn)
                kv.Value.style.backgroundColor = C(kv.Key == main.P?.Id || kv.Key == side.P?.Id || kv.Key == sheet.P?.Id ? "#5a4020" : "#24201a", 0.92f);
        }

        /// <summary>Vẽ lại các bảng đang hiện ngay (sau một lệnh không đổi g.Rev, hoặc lệnh đổi đồ giữa túi và người).</summary>
        public void Refresh()
        {
            var g = app.G; if (g == null) return;
            foreach (var s in slots)
                if (s.P != null) Draw(s, g);
        }

        /// <summary>Gọi mỗi khung: phím tắt, bảng kèm theo bề rộng màn hình, vẽ lại khi g.Rev đổi.</summary>
        public void Frame(Game g, bool typing)
        {
            var kb = Keyboard.current;
            if (kb != null && !typing)
                foreach (var p in panels)
                    if (p.Hotkey != null && kb[p.Hotkey.Value].wasPressedThisFrame) { Toggle(p.Id); break; }
            // Ngón tay đang đè trên giao diện (đang vuốt thẻ chi tiết, danh sách): hoãn mọi lần dựng lại tự động tới lúc nhấc tay. Dựng lại
            // giữa lúc vuốt thay vùng cuộn mới, cử chỉ vuốt mất và thẻ đứng im (chủ dự án 30/12/2026: vuốt trên điện thoại không đọc được
            // phần dưới thẻ); g.Rev đổi liên tục khi đang đánh quái, nhặt đồ, hiệu ứng hết hạn
            bool hold = Ui.TouchHeld;
            // Tranh lớn của đồ JX2 vừa tải xong trên bản web (ItemArt.Jx2Best): vẽ lại các bảng đang mở một lần cho cả loạt
            if (!hold && ItemArt.TakeBigNew() && IsOpen && g != null) Refresh();
            if (!IsOpen || g == null) return;
            Fit();
            if (!Sheet) SyncSide();
            foreach (var s in slots)
            {
                if (s.P == null) continue;
                if (s.P.RenderOnRev && g.Rev != s.Rev && !hold) Draw(s, g);
                s.P.Frame(g);
            }
        }

        static string KeyName(Key k) => k.ToString().Replace("Digit", "");
    }
}
