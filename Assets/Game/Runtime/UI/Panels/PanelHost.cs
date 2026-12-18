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
    /// Thanh menu dưới phải và khung bảng giữa màn hình. Mỗi lúc một bảng chính; bảng nào khai Companion thì khi màn hình rộng
    /// từ WIDE đơn vị panel, bảng kèm hiện cạnh bên trong khung thứ hai (Túi đồ cạnh Nhân vật, giao-dien/trang-bi.md mục 2).
    /// Bảng không khai Companion chạy như cũ: một khung, đóng bằng Esc hoặc nút Đóng.
    /// </summary>
    public sealed class PanelHost
    {
        /// <summary>Bề rộng màn hình (đơn vị panel) từ đó mở hai bảng cạnh nhau</summary>
        public const float WIDE = 1100;

        sealed class Slot
        {
            public VisualElement Frame, Body, Corners;
            public Label Title;
            public Button Close;
            public GamePanel P;
            public double Rev = -1;
            /// <summary>Bảng và phái lúc tô khung lần trước: chỉ tô lại khi đổi</summary>
            public string Painted;
        }

        readonly App app;
        readonly VisualElement layer, menu, deck;
        readonly Slot main, side;
        readonly Slot[] slots;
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

            main = MakeSlot(Close, "Đóng [Esc]"); side = MakeSlot(CloseSide, "Đóng"); slots = new[] { main, side };
            deck.Add(main.Frame);
        }

        Slot MakeSlot(Action close, string closeText)
        {
            var s = new Slot();
            var f = Box(14, "#120d0a", 0.96f); f.pickingMode = PickingMode.Position;
            f.style.maxHeight = Length.Percent(100); f.style.flexShrink = 0; f.style.marginLeft = f.style.marginRight = 6;
            f.style.display = DisplayStyle.None;
            s.Corners = new VisualElement { pickingMode = PickingMode.Ignore }; Abs(s.Corners, 0, 0, 0, 0);
            f.Add(s.Corners);
            var bar = Row(); bar.style.justifyContent = Justify.SpaceBetween; bar.style.marginBottom = 8;
            s.Title = Lbl("", 20, "#ffe6a8", true); bar.Add(s.Title);
            s.Close = Btn(closeText, close, "#2a1a14", 13); bar.Add(s.Close);
            f.Add(bar);
            // Thân bảng là vùng cuộn: nội dung dài cuộn được thay vì bị ép co và đè lên nhau (phần tử con của UI Toolkit mặc định được co)
            var sv = new ScrollView(ScrollViewMode.Vertical) { horizontalScrollerVisibility = ScrollerVisibility.Hidden };
            sv.style.flexGrow = 1; sv.style.flexShrink = 1; FixScroll(sv);
            s.Body = sv;
            f.Add(s.Body);
            s.Frame = f;
            return s;
        }

        public bool IsOpen => main.P != null;
        public string OpenId => main.P?.Id;

        public void Add(GamePanel p)
        {
            panels.Add(p);
            if (!p.InMenu) return;
            var label = p.Hotkey != null ? $"{p.Title} [{KeyName(p.Hotkey.Value)}]" : p.Title;
            var b = Btn(label, () => Toggle(p.Id), "#24201a", 13);
            menuBtn[p.Id] = b; menu.Add(b);
        }

        /// <summary>Bấm nút hoặc phím của bảng đang hiện (chính hay kèm) thì đóng cả hai</summary>
        public void Toggle(string id) { if (main.P?.Id == id || side.P?.Id == id) Close(); else Open(id); }

        public void Open(string id)
        {
            var p = panels.Find(x => x.Id == id);
            if (p == null || app.G == null) return;
            Hide(side);
            if (main.P != null && main.P != p) Hide(main);
            sideOff = false;
            bool again = main.P == p;
            Show(main, p);
            if (again) { p.OnOpen(app.G); main.Body.Clear(); p.Render(app.G); }
            SyncSide();
            Highlight();
        }

        public void Close()
        {
            if (main.P == null) return;
            Hide(side); Hide(main);
            Highlight();
        }

        void CloseSide() { Hide(side); sideOff = true; Highlight(); }

        void Show(Slot s, GamePanel p)
        {
            var g = app.G;
            if (s.P != p) { s.P?.OnClose(); s.P = p; s.Body.Clear(); p.Attach(app, this, s.Body); p.OnOpen(g); }
            s.Title.text = p.Title; s.Frame.style.width = p.Width;
            s.Frame.style.flexShrink = p.MinWidth > 0 ? 1 : 0;
            if (p.MinWidth > 0) s.Frame.style.minWidth = p.MinWidth; else s.Frame.style.minWidth = StyleKeyword.Auto;
            s.Frame.style.display = DisplayStyle.Flex;
            Paint(s, p, g);
            s.Body.Clear(); p.Render(g); s.Rev = g.Rev;
        }

        void Hide(Slot s)
        {
            if (s.P == null) return;
            s.P.OnClose(); s.P = null; s.Painted = null; s.Body.Clear(); s.Frame.style.display = DisplayStyle.None;
        }

        /// <summary>Khung theo token (nền --bg0, viền và tiêu đề --ac của phái, bốn góc) hoặc khung nâu cũ</summary>
        void Paint(Slot s, GamePanel p, Game g)
        {
            string key = p.Id + "|" + (p.Themed && g != null ? g.C.Sect : "");
            if (s.Painted == key) return;
            s.Painted = key;
            var f = s.Frame; s.Corners.Clear();
            if (p.Themed && g != null)
            {
                var t = Theme.Of(g.C.Sect);
                f.style.backgroundColor = Theme.Col(Theme.BG0, 0.97f); Border(f, t.Ac, 0.5f); Radius(f, 3);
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
                f.style.backgroundColor = C("#120d0a", 0.96f); Border(f, "#c9a24a", 0.45f); Radius(f, 6);
                s.Title.style.color = C("#ffe6a8"); s.Title.style.letterSpacing = 0;
                s.Close.style.backgroundColor = C("#2a1a14", 0.92f); s.Close.style.color = C("#f6ead0");
                Border(s.Close, "#c9a24a", 0.7f); Radius(s.Close, 5);
            }
        }

        /// <summary>Mở hay ẩn bảng kèm theo bề rộng màn hình</summary>
        void SyncSide()
        {
            var p = main.P;
            float w = layer.resolvedStyle.width;
            bool wide = float.IsNaN(w) || w <= 0 || w >= WIDE;
            string want = p != null && wide && !sideOff ? p.Companion : null;
            if (want == side.P?.Id) return;
            Hide(side);
            if (want == null) { Highlight(); return; }
            var cp = panels.Find(x => x.Id == want);
            if (cp == null || cp == p) return;
            side.Frame.RemoveFromHierarchy();
            if (p.CompanionFirst) deck.Insert(0, side.Frame); else deck.Add(side.Frame);
            Show(side, cp);
            Highlight();
        }

        void Highlight()
        {
            foreach (var kv in menuBtn)
                kv.Value.style.backgroundColor = C(kv.Key == main.P?.Id || kv.Key == side.P?.Id ? "#5a4020" : "#24201a", 0.92f);
        }

        /// <summary>Vẽ lại các bảng đang hiện ngay (sau một lệnh không đổi g.Rev, hoặc lệnh đổi đồ giữa túi và người).</summary>
        public void Refresh()
        {
            var g = app.G; if (g == null) return;
            foreach (var s in slots)
                if (s.P != null) { Paint(s, s.P, g); s.Body.Clear(); s.P.Render(g); s.Rev = g.Rev; }
        }

        /// <summary>Gọi mỗi khung: phím tắt, bảng kèm theo bề rộng màn hình, vẽ lại khi g.Rev đổi.</summary>
        public void Frame(Game g, bool typing)
        {
            var kb = Keyboard.current;
            if (kb != null && !typing)
                foreach (var p in panels)
                    if (p.Hotkey != null && kb[p.Hotkey.Value].wasPressedThisFrame) { Toggle(p.Id); break; }
            if (main.P == null || g == null) return;
            SyncSide();
            foreach (var s in slots)
            {
                if (s.P == null) continue;
                if (s.P.RenderOnRev && g.Rev != s.Rev) { Paint(s, s.P, g); s.Body.Clear(); s.P.Render(g); s.Rev = g.Rev; }
                s.P.Frame(g);
            }
        }

        static string KeyName(Key k) => k.ToString().Replace("Digit", "");
    }
}
