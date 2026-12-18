using System;
using System.Collections.Generic;
using LacKiem.Sim;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>Thanh menu dưới phải và khung bảng giữa màn hình; mỗi lúc mở một bảng.</summary>
    public sealed class PanelHost
    {
        readonly App app;
        readonly VisualElement menu, frame, body;
        readonly Label title;
        readonly List<GamePanel> panels = new List<GamePanel>();
        readonly Dictionary<string, Button> menuBtn = new Dictionary<string, Button>();
        GamePanel open;
        double rev = -1;

        public PanelHost(App app, VisualElement layer)
        {
            this.app = app;
            menu = Row(true); Abs(menu, null, null, 12, 12); menu.style.justifyContent = Justify.FlexEnd; menu.style.maxWidth = 420;
            layer.Add(menu);

            frame = Box(14, "#120d0a", 0.96f); frame.pickingMode = PickingMode.Position;
            Abs(frame, null, null); frame.style.left = Length.Percent(50); frame.style.top = Length.Percent(46);
            frame.style.translate = new Translate(Length.Percent(-50), Length.Percent(-50));
            frame.style.maxHeight = Length.Percent(84); frame.style.display = DisplayStyle.None;
            var bar = Row(); bar.style.justifyContent = Justify.SpaceBetween; bar.style.marginBottom = 8;
            title = Lbl("", 20, "#ffe6a8", true); bar.Add(title);
            bar.Add(Btn("Đóng [Esc]", Close, "#2a1a14", 13));
            frame.Add(bar);
            body = new VisualElement(); body.style.flexGrow = 1; body.style.flexShrink = 1; body.style.overflow = Overflow.Hidden;
            frame.Add(body);
            layer.Add(frame);
        }

        public bool IsOpen => open != null;
        public string OpenId => open?.Id;

        public void Add(GamePanel p)
        {
            panels.Add(p);
            if (!p.InMenu) return;
            var label = p.Hotkey != null ? $"{p.Title} [{KeyName(p.Hotkey.Value)}]" : p.Title;
            var b = Btn(label, () => Toggle(p.Id), "#24201a", 13);
            menuBtn[p.Id] = b; menu.Add(b);
        }

        public void Toggle(string id) { if (open?.Id == id) Close(); else Open(id); }

        public void Open(string id)
        {
            var p = panels.Find(x => x.Id == id);
            if (p == null || app.G == null) return;
            if (open != null && open != p) open.OnClose();
            open = p; body.Clear();
            p.Attach(app, this, body);
            title.text = p.Title; frame.style.width = p.Width; frame.style.display = DisplayStyle.Flex;
            foreach (var kv in menuBtn) kv.Value.style.backgroundColor = C(kv.Key == id ? "#5a4020" : "#24201a", 0.92f);
            p.OnOpen(app.G); p.Render(app.G); rev = app.G.Rev;
        }

        public void Close()
        {
            if (open == null) return;
            open.OnClose(); open = null; body.Clear(); frame.style.display = DisplayStyle.None;
            foreach (var kv in menuBtn) kv.Value.style.backgroundColor = C("#24201a", 0.92f);
        }

        /// <summary>Vẽ lại bảng đang mở ngay (sau một lệnh không đổi g.Rev).</summary>
        public void Refresh() { if (open != null && app.G != null) { body.Clear(); open.Render(app.G); rev = app.G.Rev; } }

        /// <summary>Gọi mỗi khung: phím tắt, vẽ lại khi g.Rev đổi.</summary>
        public void Frame(Game g, bool typing)
        {
            var kb = Keyboard.current;
            if (kb != null && !typing)
                foreach (var p in panels)
                    if (p.Hotkey != null && kb[p.Hotkey.Value].wasPressedThisFrame) { Toggle(p.Id); break; }
            if (open == null || g == null) return;
            if (open.RenderOnRev && g.Rev != rev) { body.Clear(); open.Render(g); rev = g.Rev; }
            open.Frame(g);
        }

        static string KeyName(Key k) => k.ToString().Replace("Digit", "");
    }
}
