using LacKiem.Runtime.UI;
using System;
using System.Collections.Generic;
using System.Text;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;

namespace LacKiem.Runtime
{
    /// <summary>
    /// HUD tạm cho demo bằng UI Toolkit: một UIDocument, PanelSettings tạo lúc chạy. Lớp phủ chữ trên thế giới (tên, thanh máu,
    /// chữ nổi) nằm dưới HUD trong cùng cây. Chỉ đọc state và nghe sự kiện; nút bấm gọi lệnh của Game qua App.
    /// </summary>
    public sealed class Hud : MonoBehaviour
    {
        App app;
        /// <summary>Thanh menu và các bảng (túi đồ, nhân vật…); đăng ký bảng ở PanelRegistry.</summary>
        public PanelHost Panels { get; private set; }
        UIDocument doc;
        VisualElement root, overlay, hud;
        FontAsset font, fontBold;
        float hudT;

        /// <summary>Đang gõ chữ trong ô nhập (chưa có ô nào ở bản demo)</summary>
        public bool Typing => false;

        /* ---------- Dựng cây giao diện ---------- */
        void Awake()
        {
            var ps = ScriptableObject.CreateInstance<PanelSettings>();
            ps.name = "lk-panel";
            ps.themeStyleSheet = ScriptableObject.CreateInstance<ThemeStyleSheet>();
            ps.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            ps.referenceResolution = new Vector2Int(1600, 900);
            ps.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            ps.match = 0.5f;
            var go = new GameObject("UIDocument"); go.SetActive(false); go.transform.SetParent(transform, false);
            doc = go.AddComponent<UIDocument>(); doc.panelSettings = ps;
            go.SetActive(true);
            root = doc.rootVisualElement;
            root.pickingMode = PickingMode.Ignore;
            root.style.position = Position.Absolute; root.style.left = 0; root.style.top = 0; root.style.right = 0; root.style.bottom = 0;
            LoadFonts();
            overlay = Layer("overlay"); hud = Layer("hud");
            BuildHud();
        }

        void LoadFonts()
        {
            // Font có đủ dấu tiếng Việt, Font Asset chế độ Dynamic
            var reg = Resources.Load<Font>("NotoSans-Regular"); var bold = Resources.Load<Font>("NotoSans-Bold");
            if (reg != null) { font = FontAsset.CreateFontAsset(reg); root.style.unityFontDefinition = FontDefinition.FromSDFFont(font); }
            else Debug.LogWarning("[LacKiem] Không thấy font NotoSans-Regular trong Resources.");
            fontBold = bold != null ? FontAsset.CreateFontAsset(bold) : font;
            Ui.Bold = fontBold;
            root.style.color = C("#efe6d4"); root.style.fontSize = 15;
        }

        VisualElement Layer(string name)
        {
            var e = new VisualElement { name = name, pickingMode = PickingMode.Ignore };
            e.style.position = Position.Absolute; e.style.left = 0; e.style.top = 0; e.style.right = 0; e.style.bottom = 0;
            root.Add(e); return e;
        }

        static Color C(string h, float a = 1) => Iso.Hex(h, a);

        Label Lbl(string t = "", int size = 15, string col = null, bool bold = false)
        {
            var l = new Label(t) { pickingMode = PickingMode.Ignore };
            l.style.fontSize = size; if (col != null) l.style.color = C(col);
            l.style.marginLeft = l.style.marginRight = l.style.marginTop = l.style.marginBottom = 0;
            l.style.paddingLeft = l.style.paddingRight = l.style.paddingTop = l.style.paddingBottom = 0;
            if (bold && fontBold != null) l.style.unityFontDefinition = FontDefinition.FromSDFFont(fontBold);
            l.style.whiteSpace = WhiteSpace.Normal;
            return l;
        }

        static VisualElement Box(float pad = 10, string bg = "#140f0c", float a = 0.78f)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore };
            e.style.backgroundColor = C(bg, a);
            e.style.paddingLeft = e.style.paddingRight = pad; e.style.paddingTop = e.style.paddingBottom = pad * 0.7f;
            e.style.borderTopLeftRadius = e.style.borderTopRightRadius = e.style.borderBottomLeftRadius = e.style.borderBottomRightRadius = 6;
            Border(e, "#c9a24a", 0.45f);
            return e;
        }

        static void Border(VisualElement e, string col, float a)
        {
            e.style.borderLeftWidth = e.style.borderRightWidth = e.style.borderTopWidth = e.style.borderBottomWidth = 1;
            e.style.borderLeftColor = e.style.borderRightColor = e.style.borderTopColor = e.style.borderBottomColor = C(col, a);
        }

        static void Abs(VisualElement e, float? left = null, float? top = null, float? right = null, float? bottom = null)
        {
            e.style.position = Position.Absolute;
            if (left != null) e.style.left = left.Value; if (top != null) e.style.top = top.Value;
            if (right != null) e.style.right = right.Value; if (bottom != null) e.style.bottom = bottom.Value;
        }

        Button Btn(string text, Action fn, string bg = "#3a2a1a", int size = 14)
        {
            var b = new Button(fn) { text = text };
            b.style.fontSize = size; b.style.color = C("#f6ead0");
            b.style.backgroundColor = C(bg, 0.92f);
            b.style.paddingLeft = b.style.paddingRight = 10; b.style.paddingTop = b.style.paddingBottom = 5;
            b.style.marginLeft = b.style.marginRight = 3; b.style.marginTop = b.style.marginBottom = 3;
            b.style.borderTopLeftRadius = b.style.borderTopRightRadius = b.style.borderBottomLeftRadius = b.style.borderBottomRightRadius = 5;
            Border(b, "#c9a24a", 0.7f);
            b.style.unityTextAlign = TextAnchor.MiddleCenter; b.style.whiteSpace = WhiteSpace.Normal;
            return b;
        }

        sealed class Bar { public VisualElement El, Fill; public Label Txt; string last; public void Set(double v, double m) { float k = m > 0 ? Mathf.Clamp01((float)(v / m)) : 0; Fill.style.width = Length.Percent(k * 100); var s = $"{Fmt.Num(Math.Max(0, v))} / {Fmt.Num(m)}"; if (s != last) { Txt.text = s; last = s; } } }

        Bar MkBar(string col, float w = 260, float h = 16)
        {
            var b = new Bar { El = new VisualElement { pickingMode = PickingMode.Ignore }, Fill = new VisualElement { pickingMode = PickingMode.Ignore } };
            b.El.style.width = w; b.El.style.height = h; b.El.style.backgroundColor = C("#000000", 0.55f); b.El.style.marginTop = 3;
            b.El.style.borderTopLeftRadius = b.El.style.borderTopRightRadius = b.El.style.borderBottomLeftRadius = b.El.style.borderBottomRightRadius = 3;
            b.Fill.style.height = Length.Percent(100); b.Fill.style.backgroundColor = C(col); b.Fill.style.width = 0;
            b.Fill.style.borderTopLeftRadius = b.Fill.style.borderBottomLeftRadius = 3;
            b.Txt = Lbl("", 11, "#ffffff"); Abs(b.Txt, 0, 0, 0, 0); b.Txt.style.unityTextAlign = TextAnchor.MiddleCenter;
            b.El.Add(b.Fill); b.El.Add(b.Txt); return b;
        }

        // Các phần của HUD
        Label meName, buffs, mapName, coin, botTxt, banner, bannerSub, toast, tgtName;
        Bar hp, mp, xp, tgtBar;
        VisualElement track, logBox, skillBar, tgtBox, deathBox, npcBox, bannerBox, branchBox;
        Button autoBtn;
        readonly List<(Button b, Label cd, string id)> slots = new List<(Button, Label, string)>();
        Label potHp, potMp;
        float bannerT, toastT;

        void BuildHud()
        {
            // Góc trên trái: tên, cấp, máu, nội lực, kinh nghiệm
            var me = Box(); Abs(me, 12, 12); me.style.width = 290;
            meName = Lbl("", 17, "#ffe6a8", true); me.Add(meName);
            hp = MkBar("#c8443a"); mp = MkBar("#3a74c8"); xp = MkBar("#c9a24a", 260, 10);
            me.Add(hp.El); me.Add(mp.El); me.Add(xp.El);
            buffs = Lbl("", 12, "#d8cfbe"); buffs.style.marginTop = 4; me.Add(buffs);
            hud.Add(me);

            // Mục tiêu đang đánh
            tgtBox = Box(8); Abs(tgtBox, null, 12); tgtBox.style.left = Length.Percent(50); tgtBox.style.translate = new Translate(Length.Percent(-50), 0); tgtBox.style.alignItems = Align.Center;
            tgtName = Lbl("", 14, "#ffcfb8", true); tgtBar = MkBar("#c8443a", 240, 12); tgtBox.Add(tgtName); tgtBox.Add(tgtBar.El); tgtBox.style.display = DisplayStyle.None;
            hud.Add(tgtBox);

            // Góc trên phải: tên map, tiền, bảng theo dõi nhiệm vụ
            var tr = Box(); Abs(tr, null, 12, 12); tr.style.width = 320;
            mapName = Lbl("", 17, "#ffe6a8", true); coin = Lbl("", 13, "#ffd75a");
            tr.Add(mapName); tr.Add(coin);
            track = new VisualElement { pickingMode = PickingMode.Ignore }; track.style.marginTop = 6; tr.Add(track);
            hud.Add(tr);

            // Nhật ký: 6 dòng cuối
            logBox = Box(8, "#0c0908", 0.6f); Abs(logBox, 12, null, null, 150); logBox.style.width = 460;
            hud.Add(logBox);

            // Dưới giữa: auto và thanh kỹ năng
            var dock = new VisualElement { pickingMode = PickingMode.Ignore }; Abs(dock, 0, null, 0, 12); dock.style.alignItems = Align.Center;
            var autoRow = Box(6); autoRow.style.flexDirection = FlexDirection.Row; autoRow.style.alignItems = Align.Center; autoRow.style.marginBottom = 6;
            autoBtn = Btn("Auto [Space]", () => app.ToggleBot(), "#2a3a2a", 15); autoBtn.style.width = 140;
            botTxt = Lbl("", 13, "#cfe8c8"); botTxt.style.width = 360; botTxt.style.marginLeft = 8;
            autoRow.Add(autoBtn); autoRow.Add(botTxt); dock.Add(autoRow);
            skillBar = new VisualElement { pickingMode = PickingMode.Ignore }; skillBar.style.flexDirection = FlexDirection.Row;
            dock.Add(skillBar);
            hud.Add(dock);

            // Băng chữ giữa màn hình (vào map, lên cấp) và lời nhắc
            bannerBox = new VisualElement { pickingMode = PickingMode.Ignore }; Abs(bannerBox, 0, 130, 0); bannerBox.style.alignItems = Align.Center;
            banner = Lbl("", 34, "#ffe6a8", true); bannerSub = Lbl("", 15, "#e8dcc8");
            bannerBox.Add(banner); bannerBox.Add(bannerSub); bannerBox.style.display = DisplayStyle.None; hud.Add(bannerBox);
            toast = Lbl("", 15, "#fff2d8"); Abs(toast, 0, null, 0, 250); toast.style.unityTextAlign = TextAnchor.MiddleCenter; toast.style.display = DisplayStyle.None;
            hud.Add(toast);

            // Bảng trọng thương và bảng NPC (giữa màn hình)
            deathBox = Box(18, "#1a0c0a", 0.92f); Center(deathBox, 420); deathBox.style.display = DisplayStyle.None; deathBox.pickingMode = PickingMode.Position; hud.Add(deathBox);
            npcBox = Box(16, "#140f0c", 0.94f); Center(npcBox, 520); npcBox.style.display = DisplayStyle.None; npcBox.pickingMode = PickingMode.Position; hud.Add(npcBox);
            // Chọn nhánh miễn phí (save cũ của phái đã chia nhánh)
            branchBox = Box(18, "#0c1418", 0.94f); Center(branchBox, 560); branchBox.style.display = DisplayStyle.None; branchBox.pickingMode = PickingMode.Position; hud.Add(branchBox);
            // Joystick ảo cho màn cảm ứng (ẩn khi không phải .touch)
            BuildStick(); root.EnableInClassList("touch", Quality.Touch);
        }

        static void Center(VisualElement e, float w)
        {
            Abs(e, null, null); e.style.left = Length.Percent(50); e.style.top = Length.Percent(42);
            e.style.width = w; e.style.translate = new Translate(Length.Percent(-50), Length.Percent(-50));
            e.style.maxHeight = Length.Percent(80); e.style.overflow = Overflow.Hidden;
        }

        /// <summary>Con trỏ đang nằm trên phần giao diện bấm được (để không coi là lệnh đi, đánh)</summary>
        public bool OverUi(Vector2 screen)
        {
            if (root?.panel == null) return false;
            var p = RuntimePanelUtils.ScreenToPanel(root.panel, new Vector2(screen.x, Screen.height - screen.y));
            return root.panel.Pick(p) != null;
        }

        /* ---------- Gắn với App ---------- */
        string sect, branch;
        public void Bind(App a)
        {
            app = a; sect = null; branch = null; branchKey = null; logBox.Clear(); lastTrack = null;
            Panels = new PanelHost(a, hud); PanelRegistry.Register(Panels);
        }

        Vector2 rootSize;

        /// <summary>Đặt lớp gốc bằng đúng màn hình quy ra đơn vị panel. Để tự co giãn thì lớp gốc cao 0,
        /// mọi thứ neo cạnh dưới bị đẩy lên trên mép màn hình và bảng giữa màn hình bị cắt nửa trên.</summary>
        void FitRoot()
        {
            if (root?.panel == null) return;
            var a = RuntimePanelUtils.ScreenToPanel(root.panel, Vector2.zero);
            var b = RuntimePanelUtils.ScreenToPanel(root.panel, new Vector2(Screen.width, Screen.height));
            var size = new Vector2(Mathf.Abs(b.x - a.x), Mathf.Abs(b.y - a.y));
            if ((size - rootSize).sqrMagnitude < 0.25f && Screen.safeArea == safe) return;
            rootSize = size;
            root.style.right = StyleKeyword.Auto; root.style.bottom = StyleKeyword.Auto;
            root.style.width = size.x; root.style.height = size.y;
            // Lề an toàn (tai thỏ, thanh điều hướng) cho lớp HUD; lớp chữ trên thế giới vẫn phủ cả màn
            safe = Screen.safeArea;
            float kx = size.x / Mathf.Max(1, Screen.width), ky = size.y / Mathf.Max(1, Screen.height);
            hud.style.left = safe.xMin * kx; hud.style.right = (Screen.width - safe.xMax) * kx;
            hud.style.top = (Screen.height - safe.yMax) * ky; hud.style.bottom = safe.yMin * ky;
            // Nút chạm tối thiểu 56 điểm ảnh CSS (bản web) hoặc 56 dp (bản cài), quy ra đơn vị panel
            touchSize = Mathf.Max(58, TOUCH_MIN * Quality.Dpr * ky);
            TouchLayout();
        }

        /* ---------- Màn cảm ứng ---------- */
        const float TOUCH_MIN = 56;
        Rect safe;
        /// <summary>Hướng joystick ảo, mỗi trục từ −1 tới 1 (x sang phải, y lên trên); (0, 0) khi không chạm</summary>
        public Vector2 Stick { get; private set; }
        VisualElement stickBase, stickKnob;
        int stickPtr = -1;
        /// <summary>Cỡ nút chạm tối thiểu quy ra đơn vị panel (FitRoot tính lại khi đổi cỡ màn hình)</summary>
        float touchSize = 117;

        /// <summary>Bật, tắt chế độ cảm ứng: lớp .touch trên gốc, joystick, nút chiêu và thuốc to hơn</summary>
        public void SetTouch(bool on)
        {
            Quality.Touch = on;
            root.EnableInClassList("touch", on);
            if (!on) StickUp();
            TouchLayout();
        }

        void TouchLayout()
        {
            bool on = Quality.Touch;
            if (stickBase == null) return;
            stickBase.style.display = on ? DisplayStyle.Flex : DisplayStyle.None;
            float d = 2.2f * touchSize, k = 0.9f * touchSize;
            stickBase.style.width = d; stickBase.style.height = d; Round(stickBase, d * 0.5f);
            stickKnob.style.width = k; stickKnob.style.height = k; Round(stickKnob, k * 0.5f);
            StickKnob(Stick);
            // Nhật ký nhích lên trên joystick; thanh chiêu dồn sang phải để chừa góc trái cho ngón cái
            logBox.style.bottom = on ? 24 + d + 12 : 150; logBox.style.width = on ? 380 : 460;
            var dock = skillBar.parent;
            if (dock != null) { dock.style.alignItems = on ? Align.FlexEnd : Align.Center; dock.style.paddingRight = on ? 16 : 0; }
            foreach (var c in skillBar.Children()) SizeSlot(c);
        }

        /// <summary>Ô chiêu, thuốc: 104 × 58 khi dùng chuột, vuông tối thiểu touchSize khi cảm ứng</summary>
        void SizeSlot(VisualElement b)
        {
            bool on = Quality.Touch;
            b.style.width = on ? Mathf.Max(104, touchSize) : 104;
            b.style.height = on ? Mathf.Max(58, touchSize) : 58;
        }

        static void Round(VisualElement e, float r) => e.style.borderTopLeftRadius = e.style.borderTopRightRadius = e.style.borderBottomLeftRadius = e.style.borderBottomRightRadius = r;

        void BuildStick()
        {
            stickBase = new VisualElement { name = "joystick", pickingMode = PickingMode.Position };
            Abs(stickBase, 24, null, null, 24);
            stickBase.style.backgroundColor = C("#140f0c", 0.35f); Border(stickBase, "#c9a24a", 0.5f);
            stickKnob = new VisualElement { pickingMode = PickingMode.Ignore };
            stickKnob.style.position = Position.Absolute; stickKnob.style.backgroundColor = C("#c9a24a", 0.55f);
            stickBase.Add(stickKnob); hud.Add(stickBase);
            stickBase.RegisterCallback<PointerDownEvent>(e =>
            {
                if (stickPtr >= 0) return;
                stickPtr = e.pointerId; stickBase.CapturePointer(e.pointerId); StickAt(e.localPosition); e.StopPropagation();
            });
            stickBase.RegisterCallback<PointerMoveEvent>(e => { if (e.pointerId == stickPtr) StickAt(e.localPosition); });
            stickBase.RegisterCallback<PointerUpEvent>(e => { if (e.pointerId == stickPtr) { stickBase.ReleasePointer(e.pointerId); StickUp(); } });
            stickBase.RegisterCallback<PointerCaptureOutEvent>(e => StickUp());
            stickBase.style.display = DisplayStyle.None;
        }

        void StickAt(Vector3 local)
        {
            float r = stickBase.resolvedStyle.width * 0.5f; if (r <= 1) return;
            var v = new Vector2(local.x - r, r - local.y) / r;
            if (v.sqrMagnitude > 1) v.Normalize();
            Stick = v; StickKnob(v);
        }

        void StickUp() { stickPtr = -1; Stick = Vector2.zero; StickKnob(Vector2.zero); }

        void StickKnob(Vector2 v)
        {
            if (stickKnob == null) return;
            float d = 2.2f * touchSize, k = 0.9f * touchSize, r = d * 0.5f, m = r - k * 0.5f;
            stickKnob.style.left = r + v.x * m - k * 0.5f; stickKnob.style.top = r - v.y * m - k * 0.5f;
        }

        public void Frame(Game g, float dt, float al)
        {
            FitRoot();
            Panels?.Frame(g, Typing);
            if (bannerT > 0 && (bannerT -= dt) <= 0) bannerBox.style.display = DisplayStyle.None;
            if (toastT > 0 && (toastT -= dt) <= 0) toast.style.display = DisplayStyle.None;
            Overlay(g, dt, al);
            hudT += dt; if (hudT < 0.1f) return; hudT = 0;
            UpdateHud(g);
        }

        void UpdateHud(Game g)
        {
            var c = g.C; var p = g.Player; var bot = app.B;
            if (sect != c.Sect || branch != c.Branch) BuildSkills(g);
            meName.text = $"{c.Name}  ·  Cấp {Fmt.Num(c.Lvl)}  ·  {Skills.SECTS[c.Sect]?.Name}";
            hp.Set(p.Hp, p.St.HpMax); mp.Set(p.Mp, p.St.MpMax);
            if (c.Lvl >= World.LEVEL_MAX) xp.Set(1, 1); else xp.Set(c.Xp, World.XpNeed(c.Lvl, c.Rebirth));
            var sb = new StringBuilder();
            foreach (var b in p.Buffs) sb.Append(b.Name).Append(' ').Append(Math.Ceiling(b.T ?? 0)).Append("s   ");
            buffs.text = sb.ToString();
            mapName.text = g.Map.Def.Name; coin.text = Fmt.Money(c.Money);
            autoBtn.text = bot.On ? "Auto: bật" : "Auto [Space]";
            autoBtn.style.backgroundColor = C(bot.On ? "#3d7a3a" : "#2a3a2a", 0.95f);
            botTxt.text = bot.On ? bot.Status : "Auto đang tắt. Bấm Space để nhân vật tự đánh.";
            // Thanh kỹ năng: hồi chiêu dạng số
            foreach (var s in slots)
            {
                if (s.id == "hp" || s.id == "mp") continue;
                var d = Skills.SKILL[s.id]; double left = g.Cds[s.id]; var st = g.CanCast(s.id);
                s.cd.text = st == "lock" ? $"cấp {d.Unlock}" : left > 0 ? Math.Ceiling(left).ToString() : "";
                s.b.style.opacity = st == "lock" ? 0.45f : st == "mp" ? 0.65f : 1;
            }
            potHp.text = $"Q  Sinh lực {Fmt.Num(Chars.PotTotal(c, "hp"))}";
            potMp.text = $"E  Nội lực {Fmt.Num(Chars.PotTotal(c, "mp"))}";
            // Mục tiêu
            Actor t = null;
            if (g.Order != null) foreach (var m in g.Mobs) if (m.Id == g.Order.Target) { t = m; break; }
            tgtBox.style.display = t != null ? DisplayStyle.Flex : DisplayStyle.None;
            if (t != null) { tgtName.text = $"{t.Name}, cấp {Fmt.Num(t.Lvl)}"; tgtBar.Set(t.Hp, t.St.HpMax); }
            Tracker(g);
            Death(g);
            BranchPrompt(g);
            if (npcId != null && npcRev != g.Rev) RenderNpc();
        }

        void BuildSkills(Game g)
        {
            sect = g.C.Sect; branch = g.C.Branch; slots.Clear(); skillBar.Clear();
            var list = Skills.Bar(sect, branch);
            for (int i = 0; i < list.Count && i < 6; i++)
            {
                int k = i; var s = list[i];
                var b = Btn("", () => app.UseSkill(k), "#2a2030", 13); SizeSlot(b); b.text = "";
                b.style.flexDirection = FlexDirection.Column; b.style.justifyContent = Justify.Center;
                var key = Lbl($"{k + 1}", 11, "#c9a24a", true); var nm = Lbl(s.Name, 12, "#f6ead0"); nm.style.unityTextAlign = TextAnchor.MiddleCenter;
                var cd = Lbl("", 13, "#ff9a7a", true); cd.style.unityTextAlign = TextAnchor.MiddleCenter;
                b.Add(key); b.Add(nm); b.Add(cd); skillBar.Add(b); slots.Add((b, cd, s.Id));
            }
            var ph = Btn("", () => app.Pot("hp"), "#3a1a1a", 13); potHp = Lbl("", 12, "#ffd0c8"); ph.Add(potHp); SizeSlot(ph); ph.style.marginLeft = 14;
            var pm = Btn("", () => app.Pot("mp"), "#1a243a", 13); potMp = Lbl("", 12, "#c8dcff"); pm.Add(potMp); SizeSlot(pm);
            potHp.style.unityTextAlign = potMp.style.unityTextAlign = TextAnchor.MiddleCenter;
            skillBar.Add(ph); skillBar.Add(pm);
        }

        /* ---------- Bảng theo dõi nhiệm vụ (port tracker của hud.ts) ---------- */
        string lastTrack;
        readonly List<(string a, string t, bool ok, Action fn)> rows = new List<(string, string, bool, Action)>();

        void Tracker(Game g)
        {
            var c = g.C; rows.Clear();
            var nx = g.NextMain();
            if (nx == null) rows.Add(("Sen tàn", "Đã xong cốt truyện chính", true, null));
            else if (!c.Quests.Has(nx.Id)) { var id = nx.Id; rows.Add((nx.Name, c.Lvl >= nx.Lvl ? $"Gặp {Quests.NpcName(nx.Giver)} để nhận" : $"Cần cấp {Fmt.Num(nx.Lvl)}", false, () => app.GoQuest(id))); }
            var ids = c.Quests.Keys();
            for (int pass = 0; pass < 2; pass++)
                foreach (var id in ids)
                {
                    var q = Quests.QUEST[id]; if (q == null || (q.Line == "main") != (pass == 0)) continue;
                    var s = g.Qstep(id); double n = c.Quests[id].N; bool ok = g.QuestReady(id);
                    var txt = ok || s == null ? $"Về gặp {Quests.NpcName(q.Giver)}" : s.Need > 1 ? $"{Quests.StepLabel(s)}: {Fmt.Num(n)}/{Fmt.Num(s.Need)}" : Quests.StepLabel(s);
                    rows.Add((q.Name, txt, ok, () => app.GoQuest(id)));
                }
            var key = new StringBuilder();
            foreach (var r in rows) key.Append(r.a).Append('|').Append(r.t).Append('|').Append(r.ok).Append(';');
            var k = key.ToString(); if (k == lastTrack) return; lastTrack = k;
            track.Clear();
            foreach (var r in rows)
            {
                var fn = r.fn;
                var b = Btn("", () => fn?.Invoke(), r.ok ? "#2d3a22" : "#241a14", 13);
                b.style.flexDirection = FlexDirection.Column; b.style.alignItems = Align.FlexStart; b.style.marginLeft = b.style.marginRight = 0;
                var a = Lbl(r.a, 14, r.ok ? "#c8f0a8" : "#ffe6a8", true); var t = Lbl(r.t, 12, "#e8dcc8");
                b.Add(a); b.Add(t); track.Add(b);
            }
        }

        /* ---------- Trọng thương ---------- */
        bool deathShown;
        void Death(Game g)
        {
            if (g.Dead == deathShown) return; deathShown = g.Dead;
            deathBox.style.display = g.Dead ? DisplayStyle.Flex : DisplayStyle.None;
            if (!g.Dead) return;
            deathBox.Clear(); double cost = g.ReviveCost();
            deathBox.Add(Lbl("Trọng thương", 24, "#ff9a7a", true));
            deathBox.Add(Lbl($"Bại dưới tay {g.DeadBy}. Mất 3% kinh nghiệm đang có.", 14));
            var row = new VisualElement(); row.style.flexDirection = FlexDirection.Row; row.style.marginTop = 10; row.style.flexWrap = Wrap.Wrap;
            row.Add(Btn("Về Lạc Hà Trấn", () => g.Revive(false), "#3a2a1a"));
            var here = Btn($"Hồi sinh tại chỗ, {Fmt.Money(cost)}", () => g.Revive(true), "#3a1a1a"); here.SetEnabled(g.C.Money >= cost); row.Add(here);
            deathBox.Add(row);
            if (app.B.On) deathBox.Add(Lbl("Auto sẽ tự hồi sinh sau giây lát.", 13, "#bfb4a0"));
        }

        /* ---------- Chọn nhánh ---------- */
        string branchKey;
        /// <summary>Phái đã chia nhánh mà nhân vật chưa có nhánh (save cũ): bảng giữa màn hình chọn nhánh miễn phí</summary>
        void BranchPrompt(Game g)
        {
            var c = g.C; bool need = Skills.NeedBranch(c.Sect, c.Branch) && !g.Dead;
            string key = need ? c.Sect : "";
            if (key == branchKey) return; branchKey = key;
            branchBox.style.display = need ? DisplayStyle.Flex : DisplayStyle.None;
            if (!need) return;
            branchBox.Clear(); var sn = Skills.SECTS[c.Sect].Name;
            branchBox.Add(Lbl($"Chọn nhánh {sn}", 24, "#bfe8ff", true));
            branchBox.Add(Lbl($"{sn} đã chia nhánh, bộ võ công cũ không còn. Chọn một nhánh để học lại từ đầu, lần này miễn phí.", 14));
            foreach (var b in Skills.BranchesOf(c.Sect))
            {
                var bid = b.Id; var card = UiB.Card(); card.style.marginTop = 8;
                card.Add(Lbl($"{b.Name}  ·  {b.Weapon}  ·  {b.Role}", 16, "#ffe6a8", true));
                card.Add(Lbl(b.Desc, 13, "#e6dccb"));
                var r = new VisualElement(); r.style.flexDirection = FlexDirection.Row; r.style.marginTop = 6;
                r.Add(Btn($"Theo {b.Name}", () => { if (g.ChooseBranch(bid)) branchKey = null; }, "#1f3a4a")); card.Add(r);
                branchBox.Add(card);
            }
        }

        /* ---------- Bảng NPC tối giản ---------- */
        string npcId, npcSay; double npcRev = -1;

        /// <summary>Bảng NPC đang mở (nhân vật chính 3D chuyển sang động tác nói chuyện)</summary>
        public bool NpcOpen => npcId != null;
        /// <summary>Id NPC đang mở bảng (null là không có), để NPC 3D đổi sang động tác nói chuyện</summary>
        public string NpcId => npcId;
        public void OpenNpc(string id) { npcId = id; npcSay = null; npcRev = -1; npcBox.style.display = DisplayStyle.Flex; RenderNpc(); }
        public void CloseNpc() { npcId = null; npcBox.style.display = DisplayStyle.None; }

        void RenderNpc()
        {
            var g = app.G; var c = g.C; var n = World.NPCS.Find(q => q.Id == npcId); if (n == null) { CloseNpc(); return; }
            npcRev = g.Rev; npcBox.Clear();
            npcBox.Add(Lbl(n.Name, 20, "#ffe6a8", true));
            npcBox.Add(Lbl(n.Hint ?? "", 13, "#bfb4a0"));
            var body = new VisualElement(); body.style.marginTop = 8; npcBox.Add(body);
            void Say(string t) { if (string.IsNullOrEmpty(t)) return; var l = Lbl(t, 14, "#efe6d4"); l.style.marginTop = 6; l.style.marginBottom = 4; body.Add(l); }
            if (!g.NearNpc(npcId))
            {
                Say("Đứng xa quá, lại gần để nói chuyện.");
                var id = npcId; body.Add(Btn("Đi tới", () => g.GoNpc(id)));
            }
            else
            {
                Say(npcSay);
                // Bước "gặp người" đang chờ NPC này
                bool talk = false;
                foreach (var qid in c.Quests.Keys()) { var s = g.Qstep(qid); if (s != null && s.Kind == "talk" && s.Npc == npcId) talk = true; }
                if (talk) body.Add(Btn("Kể lại sự việc", () => { npcSay = g.Talk(npcId); npcRev = -1; }, "#3a3014"));
                foreach (var q in Quests.QUESTS)
                {
                    if (q.Giver != npcId) continue; var qid = q.Id;
                    if (g.CanAccept(qid)) { Say(q.Text); body.Add(Btn($"Nhận việc: {q.Name}", () => g.AcceptQuest(qid), "#2d3a22")); }
                    else if (c.Quests.Has(qid) && g.QuestReady(qid)) { Say(q.Done); body.Add(Btn($"Trả việc: {q.Name}", () => g.TurnIn(qid), "#2d3a22")); }
                    else if (c.Quests.Has(qid)) Say($"Đang làm: {q.Name}.");
                }
                switch (n.Role)
                {
                    case "sect":
                        if (c.Sect != "tanthu") Say($"Đã là đệ tử {Skills.SECTS[c.Sect]?.Name}.");
                        else if (c.Lvl < Skills.SECT_JOIN_LVL) Say($"Tới cấp {Fmt.Num(Skills.SECT_JOIN_LVL)} mới bái sư được.");
                        foreach (var s in Skills.JOINABLE)
                        {
                            var sid = s; if (!g.CanJoin(sid)) continue; var bs = Skills.BranchesOf(sid);
                            if (bs.Count == 0) { body.Add(Btn($"Bái sư {Skills.SECTS[sid].Name}", () => g.JoinSect(sid), "#3a2a3a")); continue; }
                            foreach (var b in bs) { var bid = b.Id; body.Add(Btn($"Bái sư {Skills.SECTS[sid].Name}, nhánh {b.Name} ({b.Weapon}, {b.Role.ToLowerInvariant()})", () => g.JoinSect(sid, bid), "#3a2a3a")); }
                        }
                        break;
                    case "doctor":
                        Say($"Đang có {Fmt.Num(Chars.PotTotal(c, "hp"))} bình sinh lực, {Fmt.Num(Chars.PotTotal(c, "mp"))} bình nội lực.");
                        body.Add(Btn("Mua thuốc", () => { CloseNpc(); Panels?.Open("shop-doctor"); }, "#2d3a22"));
                        break;
                    case "merchant":
                        body.Add(Btn("Bán đồ", () => { CloseNpc(); Panels?.Open("shop-merchant"); }, "#3a2a1a"));
                        break;
                    case "smith":
                        body.Add(Btn("Sửa, cường hóa, phân giải", () => { CloseNpc(); Panels?.Open("shop-smith"); }, "#3a2a3a"));
                        body.Add(Btn("Sửa hết đồ đang mặc", () => g.RepairAll(), "#3a2a1a"));
                        break;
                    case "bounty":
                        if (!c.Bounty.On) body.Add(Btn("Nhận truy nã", () => g.AcceptBounty(), "#3a2a1a"));
                        else if (c.Bounty.N >= c.Bounty.Need) body.Add(Btn("Trả truy nã", () => g.TurnInBounty(), "#2d3a22"));
                        else Say($"Đang truy nã {World.MOBS[c.Bounty.Mob]?.Name}: {Fmt.Num(c.Bounty.N)}/{Fmt.Num(c.Bounty.Need)}.");
                        break;
                }
            }
            var close = Btn("Đóng [Esc]", CloseNpc, "#241a14"); close.style.marginTop = 10; close.style.alignSelf = Align.FlexEnd; npcBox.Add(close);
        }

        /* ---------- Sự kiện ---------- */
        public void OnEvent(GameEvent e)
        {
            switch (e)
            {
                case LogEvent l: Line(l.Text, l.Tone ?? "info"); break;
                case LootEvent l when l.Kind == "item": Line($"Nhặt được {l.Text}.", "loot", Fmt.QColor(l.Q)); break;
                case MapEvent m: { var d = World.MAP[m.Id]; if (d != null) Show(d.Name, d.Town == true ? "" : $"Cấp {Fmt.Num(d.Min)} đến {Fmt.Num(d.Max)}"); CloseNpc(); break; }
                case LevelEvent l: Show($"Cấp {Fmt.Num(l.Lvl)}", "Thăng cấp"); break;
                case RebirthEvent r: Show($"Trùng sinh lần {Fmt.Num(r.N)}", "Đi lại con đường cũ bằng đôi chân mới"); break;
                case BossEvent b: Line($"{b.Name} đã xuất hiện.", "bad"); break;
                case DmgEvent d: Float(d.X, d.Y, Fmt.Dmg(d.V), d.ToPlayer ? "#ff7a66" : d.Dot == true ? "#b9e86e" : d.Crit ? "#ffd24a" : "#fff6e2", d.Dot == true ? 13 : d.Crit ? 24 : 17); break;
                case HealEvent h: Float(h.X, h.Y, "+" + Fmt.Dmg(h.V), "#8fe89a", 17); break;
                case MissEvent m: Float(m.X, m.Y, "Né", "#c9d6dc", 15); break;
            }
        }

        void Show(string a, string b) { banner.text = a; bannerSub.text = b; bannerBox.style.display = DisplayStyle.Flex; bannerT = 2.2f; }

        public void Toast(string t) { toast.text = t; toast.style.display = DisplayStyle.Flex; toastT = 2.2f; }

        static readonly Dictionary<string, string> TONE = new Dictionary<string, string>
        { ["good"] = "#8fe89a", ["bad"] = "#ff8a7a", ["info"] = "#e8dcc8", ["bot"] = "#9fd0ff", ["quest"] = "#ffd977" };

        public void Line(string t, string tone, Color? col = null)
        {
            var l = Lbl(t, 13); l.style.color = col ?? C(TONE.TryGetValue(tone, out var h) ? h : "#e8dcc8");
            logBox.Add(l); while (logBox.childCount > 6) logBox.RemoveAt(0);
        }

        /* ---------- Lớp phủ chữ trên thế giới ---------- */
        sealed class Tag { public VisualElement El; public Label Name; public VisualElement Bar, Fill; public string LastName; }
        readonly List<Tag> tags = new List<Tag>(); int tagN;

        sealed class Floater { public Label L; public Vector3 W; public float T; }
        readonly List<Floater> floats = new List<Floater>(); readonly Stack<Floater> spare = new Stack<Floater>();

        void Float(double x, double y, string text, string col, int size)
        {
            if (floats.Count > 80) return;
            var f = spare.Count > 0 ? spare.Pop() : new Floater { L = NewFloatLabel() };
            f.L.text = text; f.L.style.color = C(col); f.L.style.fontSize = size; f.L.style.display = DisplayStyle.Flex;
            f.W = Iso.W(x, y, 0.9f) + new Vector3(UnityEngine.Random.Range(-0.15f, 0.15f), 0, 0); f.T = 0;
            floats.Add(f);
        }

        Label NewFloatLabel()
        {
            var l = Lbl("", 16, null, true); Abs(l, 0, 0); l.style.width = 120; l.style.unityTextAlign = TextAnchor.MiddleCenter;
            l.style.unityTextOutlineColor = Color.black; l.style.unityTextOutlineWidth = 0.15f; l.style.whiteSpace = WhiteSpace.NoWrap;
            overlay.Add(l); return l;
        }

        Tag GetTag()
        {
            if (tagN == tags.Count)
            {
                var t = new Tag { El = new VisualElement { pickingMode = PickingMode.Ignore } };
                Abs(t.El, 0, 0); t.El.style.width = 160; t.El.style.alignItems = Align.Center;
                t.Name = Lbl("", 12, "#f0e6d0"); t.Name.style.unityTextAlign = TextAnchor.MiddleCenter; t.Name.style.whiteSpace = WhiteSpace.NoWrap;
                t.Name.style.unityTextOutlineColor = Color.black; t.Name.style.unityTextOutlineWidth = 0.12f;
                t.Bar = new VisualElement { pickingMode = PickingMode.Ignore }; t.Bar.style.width = 54; t.Bar.style.height = 5; t.Bar.style.backgroundColor = C("#000000", 0.6f); t.Bar.style.marginTop = 1;
                t.Fill = new VisualElement { pickingMode = PickingMode.Ignore }; t.Fill.style.height = Length.Percent(100); t.Fill.style.backgroundColor = C("#d8443a");
                t.Bar.Add(t.Fill); t.El.Add(t.Name); t.El.Add(t.Bar); overlay.Add(t.El); tags.Add(t);
            }
            var r = tags[tagN++]; r.El.style.display = DisplayStyle.Flex; return r;
        }

        void Place(VisualElement e, Vector3 world, float halfW)
        {
            var p = RuntimePanelUtils.CameraTransformWorldToPanel(root.panel, world, app.View.Cam);
            e.style.left = p.x - halfW; e.style.top = p.y;
        }

        void PutTag(Vector3 world, string name, string col, double hp, double max, bool bar)
        {
            var t = GetTag();
            if (t.LastName != name) { t.Name.text = name; t.LastName = name; }
            t.Name.style.color = C(col);
            t.Bar.style.display = bar ? DisplayStyle.Flex : DisplayStyle.None;
            if (bar) t.Fill.style.width = Length.Percent(Mathf.Clamp01((float)(hp / Math.Max(1, max))) * 100);
            Place(t.El, world, 80);
            t.El.style.translate = new Translate(0, Length.Percent(-100));
        }

        void Overlay(Game g, float dt, float al)
        {
            if (root.panel == null || app.View.Cam == null) return;
            tagN = 0;
            var p = g.Player; var pp = WorldView.PosOf(p, al);
            // Model 3D cao Hero3D.HEIGHT_UP đơn vị đứng; chấm tròn cũ thấp hơn nhiều
            float headZ = app.View != null && app.View.HeroIs3D ? Crowd3D.Head(1f) : 0.9f * WorldView.SizeOf(p) + 0.08f;
            PutTag(Iso.W(pp.x, pp.y, headZ), p.Name, "#9ff0d0", p.Hp, p.St.HpMax, false);
            var cam = app.View.Cam; float half = cam.orthographicSize * cam.aspect + 1, halfH = cam.orthographicSize + 1; var cp = cam.transform.position;
            foreach (var m in g.Mobs)
            {
                if (m.Hp <= 0) continue;
                var mp = WorldView.PosOf(m, al); var w = Iso.W(mp.x, mp.y, app.View.MobHeadZ(m));
                if (Mathf.Abs(w.x - cp.x) > half || Mathf.Abs(w.y - cp.y) > halfH) continue;
                bool boss = m.Def?.Boss == true, focus = g.Order != null && g.Order.Target == m.Id || app.View.Hover == m.Id;
                PutTag(w, $"{m.Name} {Fmt.Num(m.Lvl)}", boss ? "#ffcf3d" : m.Elite == true ? "#ffb070" : focus ? "#ffe6a8" : "#e8c8b8", m.Hp, m.St.HpMax, focus || boss || m.Hp < m.St.HpMax);
            }
            if (g.Town)
                foreach (var q in World.NPCS)
                {
                    var mark = g.NpcMark(q.Id);
                    PutTag(Iso.W(q.X, q.Y, app.View.NpcHeadZ(q)), string.IsNullOrEmpty(mark) ? q.Name : $"{mark}  {q.Name}", string.IsNullOrEmpty(mark) ? "#ffd977" : "#fff27a", 0, 1, false);
                }
            foreach (var o in g.Qobjs) PutTag(Iso.W(o.X, o.Y, 0.75f), o.Name, "#ffe49a", 0, 1, false);
            for (int i = tagN; i < tags.Count; i++) if (tags[i].El.style.display != DisplayStyle.None) tags[i].El.style.display = DisplayStyle.None;

            // Chữ nổi: bay lên, mờ dần
            for (int i = floats.Count - 1; i >= 0; i--)
            {
                var f = floats[i]; f.T += dt;
                if (f.T > 0.95f) { f.L.style.display = DisplayStyle.None; floats.RemoveAt(i); spare.Push(f); continue; }
                Place(f.L, f.W + new Vector3(0, f.T * 0.55f, 0), 60);
                f.L.style.opacity = f.T < 0.6f ? 1 : 1 - (f.T - 0.6f) / 0.35f;
            }
        }
    }
}
