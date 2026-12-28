using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using TL = LacKiem.Data.TheLuc;
using static LacKiem.Runtime.UI.TtgUi;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Tiểu Thế Giới (docs/thiet-ke/giao-dien/tieu-the-gioi.md): hóa thân vào đảo nổi chạy được (World/TtgIsland), thân thật ở lại map
    /// ngoài, auto vẫn đánh. Lớp này điều khiển vào, rời đảo, màn chờ tải gói tranh, HUD trong đảo, hóa thân và người trên đảo
    /// (TheLucView.People.cs), các bảng bên phải (TheLucView.Panels.cs). Giữ tên lớp cũ để HUD, App, DevShot gọi như trước.
    /// </summary>
    public sealed partial class TheLucView
    {
        readonly App app;
        readonly VisualElement hud, layer, labels, panelHost, picHost, manHost, loadBox, sayBox, notices, mini, miniMe, actBtn, warnBox, deadBox, money;
        readonly Label sayLbl, loadLbl, dayLbl, actLbl, nkLbl, bnLbl;
        readonly VisualElement actIcon;
        float sayT;
        TtgIsland island;
        /// <summary>Đang ở trên đảo (hóa thân); App chuyển phím, joystick, chạm sang đảo</summary>
        public bool On { get; private set; }
        public bool IsOpen => On || loading;
        bool loading;
        /// <summary>Cảnh của bảng đang mở (null là chỉ có đảo): dien, dan, kho, detu, khi, plot, mine, pen, board, merchant, mocanh</summary>
        string room;
        int shownRev = -1; string shownRoom;

        public TheLucView(App app, VisualElement hud)
        {
            this.app = app; this.hud = hud;
            layer = new VisualElement { pickingMode = PickingMode.Ignore }; Ui.Abs(layer, 0, 0, 0, 0); layer.style.display = DisplayStyle.None;
            labels = new VisualElement { pickingMode = PickingMode.Ignore }; Ui.Abs(labels, 0, 0, 0, 0); layer.Add(labels);
            // Tiền của tiểu thế giới dưới khung người chơi
            money = Row(); money.pickingMode = PickingMode.Ignore; Ui.Abs(money, 24, 150);
            money.Add(Pic("tien_nguyen_khi", 44, 44)); nkLbl = Txt("", 24, TEXT, true); nkLbl.style.marginRight = 18; money.Add(nkLbl);
            money.Add(Pic("tien_ban_nguyen", 44, 44)); bnLbl = Txt("", 24, TEXT, true); money.Add(bnLbl);
            layer.Add(money);
            notices = new VisualElement { pickingMode = PickingMode.Ignore }; Ui.Abs(notices, 24, 210); layer.Add(notices);
            // Góc phải trên: bản đồ nhỏ, ngày, thiên tượng, ba nút Kho, Linh dân, Về
            mini = new VisualElement { pickingMode = PickingMode.Position }; Ui.Abs(mini, null, 14, 14); mini.style.width = 270; mini.style.height = 180;
            mini.style.backgroundColor = C("#0d0b24", 0.92f); Ui.Border(mini, EDGE, 1, 2); Ui.Radius(mini, 12); mini.style.overflow = Overflow.Hidden;
            mini.generateVisualContent += DrawMini; mini.RegisterCallback<ClickEvent>(e => MiniTap(e.localPosition));
            miniMe = new VisualElement { pickingMode = PickingMode.Ignore }; miniMe.style.position = Position.Absolute; miniMe.style.width = 12; miniMe.style.height = 12;
            miniMe.style.backgroundColor = C("#ffffff"); Ui.Radius(miniMe, 6); Ui.Border(miniMe, "#1f6fff", 1, 2); mini.Add(miniMe);
            layer.Add(mini);
            dayLbl = Txt("", 20, TEXT, true); Ui.Abs(dayLbl, null, 198, 20); dayLbl.style.unityTextOutlineColor = Color.black; dayLbl.style.unityTextOutlineWidth = 0.25f; layer.Add(dayLbl);
            topBtns = Row(); Ui.Abs(topBtns, null, 14, 300); topBtns.pickingMode = PickingMode.Ignore; layer.Add(topBtns);
            // Góc phải dưới: Thu hết, Tự chạy, nút việc
            botBtns = Row(); Ui.Abs(botBtns, null, null, 200, 26); botBtns.pickingMode = PickingMode.Ignore; botBtns.style.alignItems = Align.FlexEnd; layer.Add(botBtns);
            actBtn = new VisualElement { pickingMode = PickingMode.Position }; Ui.Abs(actBtn, null, null, 22, 34); actBtn.style.width = 164; actBtn.style.height = 164;
            actBtn.style.backgroundColor = C("#3a2a10", 0.95f); Ui.Border(actBtn, MAIN_EDGE, 1, 4); Ui.Radius(actBtn, 82); actBtn.style.alignItems = Align.Center; actBtn.style.justifyContent = Justify.Center;
            actIcon = Pic((Texture2D)null, 110, 110); actBtn.Add(actIcon);
            actLbl = Txt("", 22, TEXT, true); Ui.Abs(actLbl, null, null, null, -30); actLbl.style.unityTextAlign = TextAnchor.MiddleCenter; actLbl.style.whiteSpace = WhiteSpace.NoWrap;
            actLbl.style.unityTextOutlineColor = Color.black; actLbl.style.unityTextOutlineWidth = 0.3f; actBtn.Add(actLbl);
            actBtn.RegisterCallback<ClickEvent>(_ => Act());
            layer.Add(actBtn);
            // Báo từ thân thật
            warnBox = Txt("Thân ngoài sắp gục", 22, BAD, true); Ui.Abs(warnBox, 24, 116); warnBox.style.display = DisplayStyle.None;
            warnBox.style.unityTextOutlineColor = Color.black; warnBox.style.unityTextOutlineWidth = 0.3f; layer.Add(warnBox);
            deadBox = Block(22); deadBox.pickingMode = PickingMode.Position; deadBox.style.position = Position.Absolute; deadBox.style.left = Length.Percent(50); deadBox.style.top = Length.Percent(38);
            deadBox.style.translate = new Translate(Length.Percent(-50), 0); deadBox.style.width = 520; deadBox.style.display = DisplayStyle.None; deadBox.style.backgroundColor = C(BG, 0.97f);
            deadBox.Add(Title("Thân ngoài đã trọng thương")); deadBox.Add(Txt("Hóa thân vẫn ở trên đảo. Về ngay để hồi sinh, hay kệ nó cho auto lo.", 19));
            var dr = Row(); dr.style.marginTop = 12;
            dr.Add(IconBtn("nut_cong", "Về ngay", () => { deadBox.style.display = DisplayStyle.None; Exit(); }, Say, main: true));
            dr.Add(IconBtn("nut_nho", "Kệ nó", () => { deadBox.style.display = DisplayStyle.None; deadMuted = true; }, Say));
            deadBox.Add(dr); layer.Add(deadBox);
            // Tầng 3, màn tính năng (TheLucView.Man.cs): phủ kín màn, nằm dưới bảng cũ để bản tạm vẫn hiện bảng cũ lên trên
            manHost = new VisualElement { pickingMode = PickingMode.Position }; Ui.Abs(manHost, 0, 0, 0, 0); manHost.style.display = DisplayStyle.None;
            manHost.style.backgroundColor = C("#fbf1d9"); layer.Add(manHost);
            // Tranh cảnh trong (bảng rộng) và bảng bên phải
            picHost = new VisualElement { pickingMode = PickingMode.Position }; Ui.Abs(picHost, 0, 0, WIDE, 0); picHost.style.display = DisplayStyle.None; picHost.style.overflow = Overflow.Hidden; layer.Add(picHost);
            panelHost = new VisualElement { pickingMode = PickingMode.Ignore }; Ui.Abs(panelHost, 0, 0, 0, 0); layer.Add(panelHost);
            // Màn chờ tải gói tranh
            loadBox = Block(28); loadBox.pickingMode = PickingMode.Position; loadBox.style.position = Position.Absolute; loadBox.style.left = Length.Percent(50); loadBox.style.top = Length.Percent(40);
            loadBox.style.translate = new Translate(Length.Percent(-50), 0); loadBox.style.width = 560; loadBox.style.backgroundColor = C(BG, 0.97f); loadBox.style.display = DisplayStyle.None;
            loadLbl = Txt("", 21, TEXT, true); loadBox.Add(loadLbl); retryRow = Row(); retryRow.style.marginTop = 12; loadBox.Add(retryRow);
            hud.Add(layer); hud.Add(loadBox);
            sayBox = new VisualElement { pickingMode = PickingMode.Ignore }; sayBox.style.position = Position.Absolute; sayBox.style.top = 90; sayBox.style.left = Length.Percent(50); sayBox.style.translate = new Translate(Length.Percent(-50), 0);
            sayBox.style.backgroundColor = C("#0d0b24", 0.92f); Ui.Border(sayBox, EDGE, 0.8f, 1.5f); Ui.Radius(sayBox, 10); sayBox.style.paddingLeft = sayBox.style.paddingRight = 18; sayBox.style.paddingTop = sayBox.style.paddingBottom = 8;
            sayBox.style.display = DisplayStyle.None; sayLbl = Txt("", 21, TITLE, true); sayBox.Add(sayLbl); hud.Add(sayBox);
        }
        readonly VisualElement topBtns, botBtns, retryRow;
        bool deadMuted;

        void Say(string t) { sayLbl.text = t; sayBox.style.display = DisplayStyle.Flex; sayT = 2.6f; sayBox.BringToFront(); }

        /// <summary>Chạy lệnh Tl*: không làm được thì báo lý do, làm được thì báo ok (nếu có); dựng lại bảng</summary>
        void Do(Func<string> fn, string ok = null) { var why = fn(); if (why != null) Say(why); else if (ok != null) Say(ok); shownRev = -1; }
        void Pick(Action fn) { fn(); shownRev = -1; }

        /* ---------------- Vào, rời đảo ---------------- */

        /// <summary>Vào đảo (rồi mở thẳng bảng của cảnh r nếu khác son_mon); recruit là mở bảng hóa sinh ở Linh dân cư</summary>
        public void Show(string r = "son_mon", bool recruit = false)
        {
            var g = app.G; if (g == null) return;
            if (g.TL == null) { app.Hud.Toast(g.TlWhy()); return; }
            pending = r == "son_mon" ? null : r; pendingThe = recruit ? "hoa" : null;
            if (!On) Enter(g);
            else if (pending != null) { OpenRoom(pending); pending = null; }
        }
        string pending, pendingThe;
        public void Hide() => Exit();
        public void Toggle() { if (On || loading) Exit(); else Show(); }
        /// <summary>Phím Esc: màn tính năng về khu, đóng bảng cũ, rồi mới rời đảo</summary>
        public void Back() { if (manKhu != null) ManBack(); else if (room != null) Close(); else Exit(); }

        /* ---------------- Tầng 3: màn tính năng (dựng ở TheLucView.Man.cs) ---------------- */

        /// <summary>Khu của màn tính năng đang mở (id khu trong bo-tri.json: loi, dan, ruong, to, suc, mo, kho, ben, khi), null là chưa mở</summary>
        string manKhu;
        /// <summary>Thẻ mở sẵn khi vào màn (null là thẻ đầu); màn tự giữ thẻ đang chọn sau đó</summary>
        string manThe;
        public bool ManOn => manKhu != null;

        /// <summary>Mở màn tính năng của khu, thẻ the; đang mở màn khác thì đóng màn đó trước. Màn dựng trong manHost (ManOpen, ManFrame, ManClose)</summary>
        public void OpenMan(string khu, string the = null)
        {
            var g = app.G; if (g?.TL == null || khu == null) return;
            if (manKhu != null) { ManClose(); manHost.Clear(); }
            manKhu = khu; manThe = the; manHost.style.display = DisplayStyle.Flex;
            ManOpen(g);
        }

        /// <summary>Rời màn tính năng về màn khu của nó (nút "‹ Tên khu" ở thanh trên, phím Esc)</summary>
        public void ManBack()
        {
            if (manKhu == null) return;
            ManClose(); manHost.Clear(); manHost.style.display = DisplayStyle.None; manKhu = null; manThe = null;
        }

        void Enter(Game g)
        {
            TtgArt.Fetch();
            if (!TtgArt.Ready) { loading = true; loadBox.style.display = DisplayStyle.Flex; layer.style.display = DisplayStyle.None; return; }
            loading = false; loadBox.style.display = DisplayStyle.None;
            island ??= new TtgIsland(app.transform);
            island.Ensure(g.TL); island.SetVisible(true); island.Sync(g);
            On = true; layer.style.display = DisplayStyle.Flex; deadMuted = false;
            app.Hud.IslandMode(true);
            SpawnHero(g);
            BuildButtons();
            g.TlVisit();
            if (!g.TL.Seen) { g.TlSeen(); Open("mocanh"); }
            if (pending != null) { OpenRoom(pending); pending = null; }
        }

        /// <summary>Tên cảnh cũ (dien, dan, kho, detu, khi, plot, pen, mine, board, merchant) ra khu và thẻ của màn tính năng; mocanh vẫn là bảng cũ</summary>
        static (string khu, string the) KhuOfRoom(string r) => r switch
        {
            "dien" => ("loi", null), "dan" => ("dan", null), "kho" => ("kho", null), "detu" => ("to", null), "khi" => ("khi", null),
            "plot" => ("ruong", null), "pen" => ("suc", null), "mine" => ("mo", null), "board" => ("ben", null), "merchant" => ("ben", "khach"), _ => (null, null),
        };
        void OpenRoom(string r)
        {
            var (k, th) = KhuOfRoom(r);
            if (k == null) { Open(r); return; }
            if (pendingThe != null) { th = pendingThe; pendingThe = null; }
            OpenMan(k, th);
        }

        void Exit()
        {
            loading = false; loadBox.style.display = DisplayStyle.None;
            if (!On) return;
            On = false; ManBack(); Close(); layer.style.display = DisplayStyle.None;
            island?.SetVisible(false); HideHero(); HidePeople();
            app.View.Focus = null; app.View.SnapCam();
            app.Hud.IslandMode(false);
        }

        /// <summary>Hủy cảnh đảo (Hud dựng lại bảng khi đổi nhân vật)</summary>
        public void Dispose()
        {
            Exit(); DisposeHero(); DisposePeople(); island?.Destroy();
            layer.RemoveFromHierarchy(); loadBox.RemoveFromHierarchy(); sayBox.RemoveFromHierarchy();
        }

        /// <summary>Đặt hóa thân ở ô (a, b) của đảo (công cụ chụp DevShot)</summary>
        public void DevGo(float a, float b) { if (island?.Grid == null) return; me = island.FreeNear(a, b); path.Clear(); app.View.Focus = TtgIsland.S(me.x, me.y); app.View.SnapCam(); }

        /* ---------------- Mỗi khung ---------------- */

        float uiT;
        public void Frame(Game g, float dt)
        {
            if (sayT > 0 && (sayT -= dt) <= 0) sayBox.style.display = DisplayStyle.None;
            if (loading) { LoadFrame(g); return; }
            if (!On) return;
            if (g.TL == null) { Exit(); return; }
            island.Ensure(g.TL); island.Sync(g);
            HeroFrame(g, dt);
            PeopleFrame(g, dt);
            island.Frame(app.View.Cam, dt);
            labels.style.display = room != null && wide || manKhu != null ? DisplayStyle.None : DisplayStyle.Flex;
            if (labels.style.display == DisplayStyle.Flex) Labels(g);
            if ((uiT += dt) > 0.25f) { uiT = 0; HudFrame(g); }
            if (manKhu != null) ManFrame(g, dt);
            else if (room != null && (g.TlRev != shownRev || room != shownRoom)) BuildPanel(g);
            PanelFrame(g, dt);
        }

        void LoadFrame(Game g)
        {
            if (TtgArt.Ready) { Enter(g); return; }
            if (TtgArt.Status == TtgArt.State.Failed)
            {
                string s = "Không tải được tranh Tiểu Thế Giới (" + (TtgArt.Error ?? "mất mạng") + "). Kiểm tra mạng rồi thử lại.";
                if (loadLbl.text != s)
                {
                    loadLbl.text = s; retryRow.Clear();
                    retryRow.Add(IconBtn("nut_cong", "Thử lại", () => { TtgArt.Fetch(); retryRow.Clear(); }, Say, main: true));
                    retryRow.Add(IconBtn("nut_nho", "Đóng", Exit, Say));
                }
            }
            else { loadLbl.text = $"Đang mở lối vào Tiểu Thế Giới… {Mathf.RoundToInt(TtgArt.Progress * 100)}%"; if (retryRow.childCount > 0) retryRow.Clear(); }
        }

        /* ---------------- HUD trong đảo ---------------- */

        void BuildButtons()
        {
            topBtns.Clear(); botBtns.Clear();
            topBtns.Add(IconBtn("nut_kho", "Kho", () => GoRoom("kho"), Say));
            topBtns.Add(IconBtn("linhthu_cao", "Linh thú", () => Open("detu"), Say));
            topBtns.Add(IconBtn("nut_cong", "Về", Exit, Say, full: "Về thân ngoài"));
            harvestBtn = IconBtn("nut_thu", "Thu hết", HarvestAll, Say); botBtns.Add(harvestBtn); harvestN = -1;
            botBtns.Add(IconBtn("nut_nho", "Tự chạy", AutoRun, Say, full: "Tự chạy tới việc kế tiếp"));
        }
        VisualElement harvestBtn; int harvestN = -1;

        void HarvestAll()
        {
            var g = app.G; int n = g.TlHarvestAll(); bool got = g.TlCollect() == null;
            Say(n > 0 || got ? $"Đã thu {n} ô" + (got ? ", nhặt sản vật linh súc." : ".") : "Chưa có ô nào chín, linh súc chưa có gì để nhặt.");
            shownRev = -1;
        }

        /// <summary>Thông báo có hình bên trái (tối đa ba), chạm để tự chạy tới: ô chín, sản vật chờ nhặt, lò đan, Khí Phường, ô sâu</summary>
        readonly List<(string icon, string text, Action go)> notes = new List<(string, string, Action)>();
        void HudFrame(Game g)
        {
            var t = g.TL;
            nkLbl.text = Fmt.Num(t.Lt); bnLbl.text = Fmt.Num(t.Uy);
            var wd = TL.Weather(t.Weather);
            dayLbl.text = $"Ngày {Fmt.Num(t.Day)} · {(wd.Id == "nang" ? "Trời quang" : wd.Name)}";
            var mr = app.Hud.MeRect;
            if (mr.height > 0) { money.style.top = mr.yMax + 8; notices.style.top = mr.yMax + 64; warnBox.style.top = mr.yMax - 30; }
            notes.Clear();
            int ripe = 0, firstRipe = -1; string ripeArt = null;
            for (int i = 0; i < t.Plots.Count; i++) if (t.Plots[i].State == "ripe") { ripe++; if (firstRipe < 0) { firstRipe = i; ripeArt = $"cay_{t.Plots[i].Crop}_2"; } }
            if (ripe > 0) { int fi = firstRipe; notes.Add((ripeArt, $"{ripe} ô chín", () => GoPlot(fi))); }
            double goods = t.Dung; foreach (var b in t.Beasts) goods += b.Ready;
            if (goods > 0) notes.Add(("sv_ke_noan", "+" + Fmt.Num(goods), () => GoZone("pen")));
            if (t.Brew != null) notes.Add(("nut_lo", $"{Fmt.Num(t.Brew.Days)} ngày", () => GoRoom("dan")));
            else if (t.Forge != null) notes.Add(("nut_ren", $"{Fmt.Num(t.Forge.Days)} ngày", () => GoRoom("khi")));
            int sick = 0; foreach (var p in t.Plots) if (p.State == "sick") sick++;
            if (sick > 0) { int si = t.Plots.FindIndex(p => p.State == "sick"); notes.Insert(0, ("sau_benh", $"{sick} ô sâu", () => GoPlot(si))); }
            notices.Clear();
            for (int i = 0; i < notes.Count && i < 3; i++)
            {
                var (ic, tx, go) = notes[i];
                var n = Row(); n.pickingMode = PickingMode.Position; n.style.backgroundColor = C("#0d0b24", 0.82f); Ui.Radius(n, 28); n.style.paddingRight = 18; n.style.marginBottom = 10; n.style.alignSelf = Align.FlexStart;
                n.Add(Pic(ic, 56, 56)); var l = Txt(tx, 22, TEXT, true); l.style.marginLeft = 6; n.Add(l);
                n.RegisterCallback<ClickEvent>(_ => go()); notices.Add(n);
            }
            int hn = ripe + (int)goods;
            if (hn != harvestN && harvestBtn != null && harvestBtn.parent == botBtns)
            {
                harvestN = hn; var old = harvestBtn; harvestBtn = IconBtn("nut_thu", "Thu hết", HarvestAll, Say, badge: hn);
                botBtns.Insert(botBtns.IndexOf(old), harvestBtn); old.RemoveFromHierarchy();
            }
            // Báo từ thân thật: dưới 30% máu hiện chữ, gục thì hiện hộp (tới khi hồi sinh, trừ khi chọn Kệ nó)
            var pl = g.Player;
            warnBox.style.display = !g.Dead && pl.Hp < pl.St.HpMax * 0.3 ? DisplayStyle.Flex : DisplayStyle.None;
            if (g.Dead && !deadMuted) deadBox.style.display = DisplayStyle.Flex;
            if (!g.Dead) { deadMuted = false; deadBox.style.display = DisplayStyle.None; }
            ActFrame(g);
            mini.MarkDirtyRepaint();
        }

        /* ---------------- Bản đồ nhỏ ---------------- */

        const float MK = 1.65f;
        static Vector2 MiniPos(float a, float b) => new Vector2(135 + (a - b) * MK * 0.9f, 8 + (a + b) * MK * 0.5f);
        void DrawMini(MeshGenerationContext mgc)
        {
            var t = app.G?.TL; if (t == null || island == null) return;
            var p = mgc.painter2D; int r = TtgIsland.RingOf(t.Lvl); float lo = new[] { 0, 13, 11, 7, 1 }[r], hi = new[] { 0, 58, 61, 66, 71 }[r];
            p.fillColor = C("#2f6a3a"); p.BeginPath(); p.MoveTo(MiniPos(lo, lo)); p.LineTo(MiniPos(hi, lo)); p.LineTo(MiniPos(hi, hi)); p.LineTo(MiniPos(lo, hi)); p.ClosePath(); p.Fill();
            p.fillColor = C("#8a8478"); p.BeginPath(); p.Arc(MiniPos(36, 36), 9, 0, 360); p.Fill();
            for (int i = 0; i < t.Plots.Count && i < 24; i++) { var q = TtgIsland.PlotAt(i); p.fillColor = C(t.Plots[i].State == "ripe" ? "#e8c46a" : "#6b4a2a"); p.BeginPath(); p.Arc(MiniPos(q.x, q.y), 2.6f, 0, 360); p.Fill(); }
            foreach (var z in TtgIsland.TOA)
            {
                if (t.Lvl < z.Lvl) continue;
                p.fillColor = C(z.Room == "dien" ? HOT : "#c99a3e"); p.BeginPath(); p.Arc(MiniPos(z.A, z.B), z.Room == "dien" ? 5 : 4, 0, 360); p.Fill();
            }
        }
        void MiniTap(Vector2 lp)
        {
            var t = app.G?.TL; if (t == null) return;
            TtgIsland.Toa best = null; float bd = 18;
            foreach (var z in TtgIsland.TOA) { if (t.Lvl < z.Lvl) continue; float d = (MiniPos(z.A, z.B) - lp).magnitude; if (d < bd) { bd = d; best = z; } }
            if (best != null) GoRoom(best.Room);
        }

        /* ---------------- Nhãn trên cảnh ---------------- */

        readonly List<Label> tagPool = new List<Label>(); int tagN;
        Label Tag(string text, Vector3 world, int size, string col, string bg)
        {
            var cam = app.View.Cam; if (cam == null || layer.panel == null) return null;
            var vp = cam.WorldToViewportPoint(world); if (vp.x < -0.1f || vp.x > 1.1f || vp.y < -0.1f || vp.y > 1.1f) return null;
            var pt = RuntimePanelUtils.CameraTransformWorldToPanel(layer.panel, world, cam);
            Label l;
            if (tagN < tagPool.Count) l = tagPool[tagN];
            else
            {
                l = Ui.Lbl("", FS_MIN, TEXT, true); l.style.position = Position.Absolute; l.style.translate = new Translate(Length.Percent(-50), Length.Percent(-100)); l.style.whiteSpace = WhiteSpace.NoWrap;
                Ui.Radius(l, 10); l.style.paddingLeft = l.style.paddingRight = 10; l.style.paddingTop = l.style.paddingBottom = 2; tagPool.Add(l); labels.Add(l);
            }
            tagN++; l.style.display = DisplayStyle.Flex; l.text = text; l.style.fontSize = size; l.style.color = C(col);
            l.style.backgroundImage = StyleKeyword.None; l.style.width = StyleKeyword.Auto; l.style.height = StyleKeyword.Auto;
            l.style.backgroundColor = bg == null ? new StyleColor(Color.clear) : C(bg, 0.86f); l.style.left = pt.x; l.style.top = pt.y;
            l.style.unityTextOutlineColor = Color.black; l.style.unityTextOutlineWidth = bg == null ? 0.3f : 0;
            return l;
        }

        void Labels(Game g)
        {
            tagN = 0; var t = g.TL;
            foreach (var z in TtgIsland.TOA)
            {
                if (t.Lvl < z.Lvl) continue;
                Tag(z.Name, TtgIsland.W(z.A + z.F * 0.5f, z.B + z.F * 0.5f) + new Vector3(0, 0.15f, 0), 19, TITLE, "#0d0b24");
            }
            // Linh súc viên là khu rào gỗ, không phải tòa: nhãn giữa khu rào như tên các tòa (chủ dự án 25/12/2026)
            var pen = TtgIsland.Pen(TtgIsland.RingOf(t.Lvl));
            Tag("Linh súc viên", TtgIsland.W(pen.center.x, pen.center.y) + new Vector3(0, 0.15f, 0), 19, TITLE, "#0d0b24");
            for (int i = 0; i < t.Plots.Count && i < 24; i++)
            {
                var p = t.Plots[i]; if (p.State != "ripe" && p.State != "sick") continue; var at = TtgIsland.PlotAt(i);
                Tag(p.State == "ripe" ? "Chín" : "Sâu bệnh!", TtgIsland.W(at.x, at.y) + new Vector3(0, 0.9f, 0), 18, p.State == "ripe" ? "#ffe3a0" : BAD, "#0d0b24");
            }
            PeopleLabels(g);
            for (int i = tagN; i < tagPool.Count; i++) tagPool[i].style.display = DisplayStyle.None;
        }

        /* ---------------- Nút việc ---------------- */

        TtgIsland.Toa near; int nearPlot = -1; bool nearPen;
        void ActFrame(Game g)
        {
            var t = g.TL; near = null; nearPlot = -1; nearPen = false; float bd = 3.2f;
            foreach (var z in TtgIsland.TOA)
            {
                if (t.Lvl < z.Lvl) continue; float d = (island.Door(z) - me).magnitude; if (d < bd) { bd = d; near = z; }
            }
            if (near == null)
                for (int i = 0; i < t.Plots.Count && i < 24; i++) { var p = TtgIsland.PlotAt(i); if (Mathf.Max(Mathf.Abs(me.x - p.x), Mathf.Abs(me.y - p.y)) < 2.6f) { nearPlot = i; break; } }
            if (near == null && nearPlot < 0) { var pen = TtgIsland.Pen(island.Ring); nearPen = me.x > pen.xMin - 1.5f && me.x < pen.xMax + 1.5f && me.y > pen.yMin - 1.5f && me.y < pen.yMax + 1.5f; }
            string icon, text;
            if (near != null) { icon = near.Icon; text = near.Room == "cong" ? "Về thân ngoài" : near.Room == "board" || near.Room == "mine" ? near.Name : "Vào " + near.Name; }
            else if (nearPlot >= 0) { icon = "nut_gieo"; text = "Ô ruộng " + (nearPlot + 1); }
            else if (nearPen) { icon = "nut_thu"; text = "Linh súc viên"; }
            else { icon = "nut_nang"; text = "Vào Điện Lõi"; }
            actIcon.style.backgroundImage = new StyleBackground(TtgArt.Tex(icon)); actLbl.text = text;
        }

        void Act()
        {
            if (near != null) { if (near.Room == "cong") Exit(); else Open(near.Room); }
            else if (nearPlot >= 0) { selPlot = app.G.TL.Plots[nearPlot].Id; Open("plot"); }
            else if (nearPen) Open("pen");
            else GoRoom("dien");
        }

        /// <summary>Tự chạy tới việc kế tiếp: thông báo đầu tiên, không có thì về Điện Lõi</summary>
        void AutoRun() { if (notes.Count > 0) notes[0].go(); else GoRoom("dien"); }

        /// <summary>Chạy tới cửa tòa của cảnh r rồi mở bảng (tòa chưa hiện thì mở thẳng)</summary>
        void GoRoom(string r)
        {
            var z = TtgIsland.ToaOf(r);
            if (z == null || app.G.TL.Lvl < z.Lvl) { Open(r); return; }
            WalkTo(island.Door(z), r);
        }
        void GoZone(string zone) { var pen = TtgIsland.Pen(island.Ring); WalkTo(island.FreeNear(pen.center.x, pen.yMax + 1.2f), zone); }
        void GoPlot(int i)
        {
            if (i < 0 || i >= app.G.TL.Plots.Count) return; var p = TtgIsland.PlotAt(i);
            selPlot = app.G.TL.Plots[i].Id; WalkTo(island.FreeNear(p.x + 2.2f, p.y + 2.2f), "plot");
        }
    }
}
