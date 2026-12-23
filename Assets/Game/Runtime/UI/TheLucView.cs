using System;
using System.Collections.Generic;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;
using TL = LacKiem.Data.TheLuc;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Khu sơn môn Thế Lực (docs/thiet-ke/the-luc.md; chủ dự án 24/12/2026 gửi ảnh mẫu game quản lý tông môn: nhìn isometric, nhà cửa, lò đan,
    /// ruộng ô, đệ tử đi lại, thú nuôi; kho và đệ tử cũng thành cảnh). Lớp phủ toàn màn hình nằm dưới các bảng, năm cảnh: sơn môn (ruộng chạm
    /// được, đệ tử đi theo việc đang làm, chó nuôi đi lang thang, khói đan phòng khi đang luyện), đan phòng (lò), kho (đồ bày trên kệ, hạt ở
    /// quầy), đệ tử viện (đệ tử đứng ở sân, bảng chiêu mộ), chính điện (cấp, uy vọng, nhật ký). Thao tác ở tờ giấy dưới đáy, gọi lệnh Tl* của
    /// Game, lý do không làm được hiện ở dòng báo trên cùng. Tranh tạm vẽ bằng Tools/TheLuc/gen_son_mon.py; tọa độ lưới khớp script đó.
    /// </summary>
    public sealed class TheLucView
    {
        /* ---------- Lưới isometric của tranh sơn môn (khớp gen_son_mon.py) ---------- */
        const float WW = 1920, WH = 1080, TW = 120, TH = 60;
        static readonly Vector2 ORIGIN = new Vector2(960, 150);
        static Vector2 Iso(float a, float b) => new Vector2(ORIGIN.x + (a - b) * TW / 2, ORIGIN.y + (a + b) * TH / 2);
        /// <summary>Công trình: tên cảnh mở ra, tranh, ô lưới đặt tâm đáy, cỡ tranh, khoảng cách từ đáy tranh tới điểm neo</summary>
        static readonly (string room, string name, string art, float a, float b, float w, float h)[] BUILDINGS =
        {
            ("dien", "Chính điện", "sm_chinh_dien", 2.2f, 2.2f, 460, 400),
            ("dan", "Đan phòng", "sm_dan_phong", 12.0f, 2.2f, 380, 320),
            ("kho", "Kho", "sm_kho", 1.8f, 11.0f, 340, 290),
            ("detu", "Đệ tử viện", "sm_de_tu_vien", 8.0f, 13.0f, 380, 300),
            ("cong", "Sơn môn", "sm_cong", 13.4f, 13.4f, 300, 300),
        };
        /// <summary>Ruộng giữa sân: mỗi hàng 4 ô theo trục a từ FIELD_A, các hàng theo trục b canh giữa quanh FIELD_MID, cách nhau FIELD_STEP ô lưới</summary>
        const float FIELD_A = 3.6f, FIELD_MID = 6.05f, FIELD_STEP = 1.7f;
        const int FIELD_COLS = 4;
        int fieldRows = 1;
        Vector2 PlotAt(int i) { int c = i % FIELD_COLS, r = i / FIELD_COLS; return Iso(FIELD_A + c * FIELD_STEP, FIELD_MID - (fieldRows - 1) * FIELD_STEP / 2 + r * FIELD_STEP); }
        /// <summary>Chỗ đứng quanh đệ tử viện, trước đan phòng, ở cổng, ngoài cổng (ô lưới)</summary>
        static readonly Vector2 HOME = new Vector2(9.4f, 11.8f), HELP = new Vector2(11.0f, 3.8f), GUARD = new Vector2(12.9f, 12.4f), GATE = new Vector2(12.9f, 12.9f), AWAY = new Vector2(14.6f, 14.6f);
        /// <summary>Kho: mặt ba tầng kệ (khớp room_kho), ô đồ đầu ở SHELF_X, cách SHELF_DX</summary>
        static readonly float[] SHELF_Y = { 330, 520, 710 };
        const float SHELF_X = 220, SHELF_DX = 150;
        const int SHELF_N = 11;

        const string PAPER = "#ece6d6", INK = "#3a3a34", INKD = "#6b665a", RED = "#b3452e", JADE = "#2f6b5a";
        /// <summary>Chữ ở thanh trên và tờ thao tác cộng thêm FS cho dễ đọc trên điện thoại ngang (ảnh chụp 24/12: cỡ 13 nhỏ hơn chữ khung chat)</summary>
        const int FS = 4, TOP_H = 56;

        readonly App app;
        readonly VisualElement root, viewport, world, top, sheet, sheetBody, sayBox;
        readonly Label sayLbl;
        float sayT;
        string room = "son_mon", shownRoom; int shownRev = -1;
        double selPlot = -1, selDisc = -1; string selKey, confirm;
        string recipe = "hoi_khi_dan", fire = "van"; int grade;
        bool showCandidates;

        // Cảnh đang dựng: các hình cần sắp theo độ sâu, người đi lại, lửa, khói
        VisualElement scene, labels, fireEl, smokeEl;
        Label dayLbl; VisualElement dayBar;
        float animT, sortT;
        sealed class Walker { public double Id; public VisualElement El, Sprite; public Vector2 Pos, Target; public float Wait, Step; public bool Female, Dog, Hidden; public int Frame; public string Job; }
        readonly Dictionary<double, Walker> walkers = new Dictionary<double, Walker>();
        readonly System.Random rnd = new System.Random(7);

        public bool IsOpen => root.style.display == DisplayStyle.Flex;

        public TheLucView(App app, VisualElement hud)
        {
            this.app = app;
            root = new VisualElement { pickingMode = PickingMode.Position }; root.style.position = Position.Absolute;
            root.style.left = root.style.right = root.style.top = root.style.bottom = 0; root.style.backgroundColor = C(PAPER); root.style.display = DisplayStyle.None;
            viewport = new VisualElement(); viewport.style.position = Position.Absolute; viewport.style.left = viewport.style.right = viewport.style.bottom = 0; viewport.style.top = TOP_H;
            viewport.style.overflow = Overflow.Hidden;
            world = new VisualElement { pickingMode = PickingMode.Ignore }; world.style.position = Position.Absolute; world.style.width = WW; world.style.height = WH;
            world.style.transformOrigin = new TransformOrigin(Length.Percent(0), Length.Percent(0), 0);
            viewport.Add(world); root.Add(viewport);
            top = Row(); top.style.position = Position.Absolute; top.style.left = top.style.right = top.style.top = 0; top.style.height = TOP_H;
            top.style.paddingLeft = top.style.paddingRight = 10; top.style.backgroundColor = C("#d9d0b8", 0.95f); top.style.borderBottomWidth = 1; top.style.borderBottomColor = C("#8a7a60");
            root.Add(top);
            sheet = new VisualElement(); sheet.style.position = Position.Absolute; sheet.style.left = sheet.style.right = sheet.style.bottom = 0; sheet.style.maxHeight = Length.Percent(46);
            sheet.style.backgroundColor = C("#f4efe2", 0.96f); sheet.style.borderTopWidth = 2; sheet.style.borderTopColor = C("#8a7a60");
            sheet.style.paddingLeft = sheet.style.paddingRight = 12; sheet.style.paddingTop = 6; sheet.style.paddingBottom = 8;
            var sc = Scroll(); sc.style.flexGrow = 1; sc.style.flexShrink = 1; sheetBody = sc.contentContainer; sheet.Add(sc);
            root.Add(sheet);
            sayBox = new VisualElement { pickingMode = PickingMode.Ignore }; sayBox.style.position = Position.Absolute; sayBox.style.top = TOP_H + 8; sayBox.style.left = Length.Percent(50);
            sayBox.style.translate = new Translate(Length.Percent(-50), 0); sayBox.style.backgroundColor = C("#2a2620", 0.88f); Radius(sayBox, 8);
            sayBox.style.paddingLeft = sayBox.style.paddingRight = 14; sayBox.style.paddingTop = sayBox.style.paddingBottom = 6; sayBox.style.display = DisplayStyle.None;
            sayLbl = UseBold(Lbl("", 15 + FS, "#fff3d6")); sayBox.Add(sayLbl); root.Add(sayBox);
            viewport.RegisterCallback<GeometryChangedEvent>(_ => Fit());
            // Khung cảnh chừa chỗ cho tờ thao tác dưới đáy để không che cổng, ruộng
            sheet.RegisterCallback<GeometryChangedEvent>(_ => { float h = sheet.resolvedStyle.height; if (h > 0 && Mathf.Abs(viewport.resolvedStyle.bottom - h) > 1) viewport.style.bottom = h; });
            hud.Add(root);
        }

        /// <summary>Mở khu sơn môn (hay thẳng một cảnh: dan, kho, detu, dien); recruit là mở bảng ứng viên ở đệ tử viện</summary>
        public void Show(string r = "son_mon", bool recruit = false)
        {
            root.style.display = DisplayStyle.Flex; room = r; shownRev = -1; selPlot = -1; selDisc = -1; selKey = null; confirm = null; showCandidates = recruit;
        }
        public void Hide() { root.style.display = DisplayStyle.None; }
        /// <summary>Chọn sẵn một ô ruộng, một đệ tử hay một món trong kho (công cụ chụp)</summary>
        public void Select(double plot = -1, double disc = -1, string key = null) { selPlot = plot; selDisc = disc; selKey = key; shownRev = -1; }
        public void Toggle() { if (IsOpen) Hide(); else Show(); }

        void Say(string t) { sayLbl.text = t; sayBox.style.display = DisplayStyle.Flex; sayT = 2.6f; }
        /// <summary>Chạy lệnh Tl*: không làm được thì báo lý do, làm được thì báo ok (nếu có); dựng lại cảnh</summary>
        void Do(Func<string> fn, string ok = null) { var why = fn(); if (why != null) Say(why); else if (ok != null) Say(ok); shownRev = -1; }
        void Pick(Action fn) { fn(); shownRev = -1; }

        /* ---------------- Khung hình ---------------- */

        public void Frame(Game g, float dt)
        {
            if (!IsOpen || g == null) return;
            if (sayT > 0 && (sayT -= dt) <= 0) sayBox.style.display = DisplayStyle.None;
            if (g.TlRev != shownRev || room != shownRoom) Build(g);
            var t = g.TL; if (t == null) return;
            if (dayLbl != null) dayLbl.text = $"Ngày {Fmt.Num(t.Day)}";
            if (dayBar != null) dayBar.style.width = Length.Percent((float)(t.Secs / TL.SECONDS_PER_DAY * 100));
            animT += dt;
            if (fireEl != null && animT > 0.22f) { animT = 0; fireF ^= 1; fireEl.style.backgroundImage = new StyleBackground(TheLucArt.Tex("lua_" + fireF)); }
            if (smokeEl != null) { float k = Mathf.Repeat(Time.unscaledTime * 0.35f, 1f); smokeEl.style.opacity = 0.75f * (1 - k); smokeEl.style.translate = new Translate(0, -60 * k); }
            if (room == "son_mon") MoveWalkers(g, t, dt);
        }
        int fireF;

        /// <summary>Thu cảnh vào khung: sơn môn cắt lề trống quanh sân, cảnh trong lấy trọn tranh</summary>
        void Fit()
        {
            float vw = viewport.resolvedStyle.width, vh = viewport.resolvedStyle.height; if (!(vw > 0) || !(vh > 0)) return;
            // Cảnh trong cắt bớt mép trên dưới cho màn ngang của điện thoại đỡ viền hai bên
            var crop = room == "son_mon" ? new Rect(70, 20, 1780, 990) : new Rect(0, 30, WW, 960);
            float s = Mathf.Min(vw / crop.width, vh / crop.height);
            world.style.scale = new Scale(new Vector3(s, s, 1));
            world.style.left = (vw - crop.width * s) / 2 - crop.x * s; world.style.top = (vh - crop.height * s) / 2 - crop.y * s;
        }

        void Build(Game g)
        {
            shownRev = g.TlRev; shownRoom = room; world.Clear(); top.Clear(); sheetBody.Clear();
            scene = null; labels = null; fireEl = null; smokeEl = null; dayLbl = null; dayBar = null;
            foreach (var w in walkers.Values) { w.El = null; w.Sprite = null; }
            var t = g.TL;
            TopBar(g, t);
            if (t == null)
            {
                world.Add(Pic("sm_nen", 0, 0, WW, WH));
                sheetBody.Add(Txt(g.TlWhy(), 16, INK, true));
                sheetBody.Add(Txt("Đạt cấp 10 sẽ nhận 100 linh thạch Thế Lực, 5 hạt Thanh Linh Thảo, 4 ô Linh Điền và lò đan cấp 1.", 14, INKD));
                Fit(); return;
            }
            switch (room)
            {
                case "dan": RoomDan(g, t); break;
                case "kho": RoomKho(g, t); break;
                case "detu": RoomDetu(g, t); break;
                case "dien": RoomDien(g, t); break;
                default: RoomSonMon(g, t); break;
            }
            Fit();
        }

        /* ---------------- Dựng hình ---------------- */

        static VisualElement Pic(string art, float x, float y, float w, float h, bool pick = false)
        {
            var e = new VisualElement { pickingMode = pick ? PickingMode.Position : PickingMode.Ignore };
            e.style.position = Position.Absolute; e.style.left = x; e.style.top = y; e.style.width = w; e.style.height = h;
            var tex = TheLucArt.Tex(art); if (tex != null) e.style.backgroundImage = new StyleBackground(tex);
            e.style.unityBackgroundScaleMode = ScaleMode.StretchToFill; return e;
        }
        static Label Txt(string t, int size, string col, bool bold = false)
        {
            var l = Lbl(t, size + FS, col); if (bold) UseBold(l); l.style.whiteSpace = WhiteSpace.Normal; return l;
        }
        static Button Btn(string text, Action fn, string bg, int size) => Ui.Btn(text, fn, bg, size + FS);
        /// <summary>Nhãn trên cảnh (tọa độ thế giới, cỡ chữ to vì cảnh bị thu nhỏ): nền giấy, viền mực</summary>
        static Label Plate(string t, float cx, float y, int size, string col = INK, string bg = "#f4efe2", float a = 0.9f)
        {
            var l = UseBold(Lbl(t, size, col)); l.pickingMode = PickingMode.Ignore; l.style.position = Position.Absolute;
            l.style.left = cx; l.style.top = y; l.style.translate = new Translate(Length.Percent(-50), 0);
            l.style.backgroundColor = C(bg, a); Radius(l, 10); l.style.paddingLeft = l.style.paddingRight = 14; l.style.paddingTop = l.style.paddingBottom = 2;
            l.style.borderLeftWidth = l.style.borderRightWidth = l.style.borderTopWidth = l.style.borderBottomWidth = 2;
            l.style.borderLeftColor = l.style.borderRightColor = l.style.borderTopColor = l.style.borderBottomColor = C("#8a7a60"); l.style.whiteSpace = WhiteSpace.NoWrap;
            return l;
        }
        static void SortY(VisualElement e, float y) => e.userData = y;
        void SortScene() { scene?.Sort((x, y) => ((float)(x.userData ?? 0f)).CompareTo((float)(y.userData ?? 0f))); }

        void TopBar(Game g, TlState t)
        {
            string title = room switch { "dan" => "Đan phòng", "kho" => "Kho", "detu" => "Đệ tử viện", "dien" => "Chính điện", _ => "Sơn môn" };
            top.Add(UseBold(Lbl(title, 18 + FS, INK)));
            if (t != null)
            {
                dayLbl = UseBold(Lbl($"Ngày {Fmt.Num(t.Day)}", 14 + FS, JADE)); dayLbl.style.marginLeft = 14; top.Add(dayLbl);
                var bg = new VisualElement(); bg.style.width = 70; bg.style.height = 7; bg.style.marginLeft = 6; bg.style.backgroundColor = C("#000000", 0.15f); Radius(bg, 4);
                dayBar = new VisualElement(); dayBar.style.height = 7; dayBar.style.backgroundColor = C(JADE); Radius(dayBar, 4); bg.Add(dayBar); top.Add(bg);
                foreach (var (txt, col) in new[] { ($"Linh thạch {Fmt.Num(t.Lt)}", "#8a5a10"), ($"Uy vọng {Fmt.Num(t.Uy)}", "#6a3a9a"), ($"Cấp {Fmt.Num(t.Lvl)}", INK) })
                { var l = UseBold(Lbl(txt, 14 + FS, col)); l.style.marginLeft = 14; top.Add(l); }
            }
            var sp = new VisualElement(); sp.style.flexGrow = 1; top.Add(sp);
            if (t != null && room == "son_mon") top.Add(Btn("Thu tất cả", () => Do(() => g.TlHarvestAll() > 0 ? null : "Chưa có ô nào chín."), "#2d3a22", 13));
            if (room != "son_mon") top.Add(Btn("Về sơn môn", () => { room = "son_mon"; selDisc = -1; selKey = null; confirm = null; }, "#3a2a1a", 13));
            top.Add(Btn("Đóng", Hide, "#4a2a1a", 13));
        }

        /* ---------------- Sơn môn ---------------- */

        void RoomSonMon(Game g, TlState t)
        {
            world.Add(Pic("sm_nen", 0, 0, WW, WH));
            scene = new VisualElement { pickingMode = PickingMode.Ignore }; scene.style.position = Position.Absolute; scene.style.width = WW; scene.style.height = WH; world.Add(scene);
            labels = new VisualElement { pickingMode = PickingMode.Ignore }; labels.style.position = Position.Absolute; labels.style.width = WW; labels.style.height = WH; world.Add(labels);
            foreach (var bd in BUILDINGS)
            {
                var p = Iso(bd.a, bd.b); var r = bd.room;
                var el = Pic(bd.art, p.x - bd.w / 2, p.y - bd.h + 20, bd.w, bd.h, true);
                el.AddManipulator(new Clickable(() => Pick(() => { if (r == "cong") { selPlot = -1; selDisc = -1; Say("Chiêu mộ đệ tử ở Người giới thiệu bang phái tại Tuyền Châu, Biện Kinh, Thành Đô."); } else { room = r; selDisc = -1; selKey = null; } })));
                SortY(el, p.y); scene.Add(el);
                string status = r switch
                {
                    "dan" => t.Brew != null ? $"Đang luyện · còn {Fmt.Num(t.Brew.Days)} ngày" : "Lò trống",
                    "kho" => $"{t.Store.Count} loại đồ",
                    "detu" => $"{t.Disciples.Count}/{TL.Level(t.Lvl).Disciples} đệ tử",
                    "dien" => $"Thế Lực cấp {Fmt.Num(t.Lvl)}",
                    _ => null,
                };
                labels.Add(Plate(status != null ? $"{bd.name} · {status}" : bd.name, p.x, p.y + 6, 22, r == "dan" && t.Brew != null ? "#8a3a10" : INK));
                if (r == "dan" && t.Brew != null) { smokeEl = Pic("khoi", p.x + 50, p.y - bd.h - 40, 200, 150); labels.Add(smokeEl); }
            }
            fieldRows = (t.Plots.Count + FIELD_COLS - 1) / FIELD_COLS;
            for (int i = 0; i < t.Plots.Count; i++) PlotSprite(t, t.Plots[i], i);
            // Đệ tử và chó nuôi (chó chỉ để cảnh sinh động, chưa có luật nuôi con vật)
            var live = new HashSet<double>();
            foreach (var d in t.Disciples) { live.Add(d.Id); AddWalker(d.Id, d.Female, false, d.Name, d); }
            AddWalker(-1, false, true, null, null); AddWalker(-2, false, true, null, null); live.Add(-1); live.Add(-2);
            var gone = new List<double>(); foreach (var k in walkers.Keys) if (!live.Contains(k)) gone.Add(k); foreach (var k in gone) walkers.Remove(k);
            SortScene();
            SheetSonMon(g, t);
        }

        void PlotSprite(TlState t, TlPlot p, int i)
        {
            var o = PlotAt(i);
            bool sel = p.Id == selPlot;
            var box = new VisualElement { pickingMode = PickingMode.Position }; box.style.position = Position.Absolute; box.style.left = o.x - 95; box.style.top = o.y - 120; box.style.width = 190; box.style.height = 170;
            var soil = Pic("sm_o_ruong", 0, 70, 190, 112); if (sel) soil.style.unityBackgroundImageTintColor = new Color(1f, 0.92f, 0.6f); box.Add(soil);
            var cd = TL.Crop(p.Crop);
            if (cd != null)
            {
                int st = p.State == "ripe" ? 2 : p.Age < cd.Ripe / 3.0 ? 0 : 1;
                var crop = new VisualElement { pickingMode = PickingMode.Ignore }; crop.style.position = Position.Absolute; crop.style.left = 47; crop.style.top = 8; crop.style.width = 96; crop.style.height = 120;
                crop.style.backgroundImage = new StyleBackground(TheLucArt.Crop(cd.Id, st)); crop.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit; box.Add(crop);
                if (p.State == "sick") { var bug = Pic("sau_benh", 47, 8, 96, 120); box.Add(bug); }
            }
            var id = p.Id; box.AddManipulator(new Clickable(() => Pick(() => { selPlot = id; selDisc = -1; confirm = null; })));
            SortY(box, o.y); scene.Add(box);
            string tag = cd == null ? "Trống" : p.State == "sick" ? "Sâu bệnh!" : p.State == "ripe" ? "Chín" : $"{Fmt.Num(cd.Ripe - p.Age)} ngày";
            if (cd != null || sel) labels.Add(Plate($"{i + 1}. {tag}", o.x, o.y + 34, 20, p.State == "sick" ? RED : p.State == "ripe" ? "#8a5a10" : INK, sel ? "#d8f0e4" : "#f4efe2", sel ? 0.95f : 0.8f));
        }

        void AddWalker(double id, bool female, bool dog, string name, TlDisciple d)
        {
            if (!walkers.TryGetValue(id, out var w)) { w = new Walker { Id = id, Female = female, Dog = dog }; w.Pos = w.Target = dog ? Iso(4f + (float)rnd.NextDouble() * 5, 9.2f + (float)rnd.NextDouble() * 0.8f) : Iso(HOME.x, HOME.y); walkers[id] = w; }
            w.Job = d == null ? null : d.Hurt > 0 ? "nghi" : d.Job;
            float sw = dog ? 80 : 72, sh = dog ? 64 : 96;
            var el = new VisualElement { pickingMode = dog ? PickingMode.Ignore : PickingMode.Position }; el.style.position = Position.Absolute; el.style.width = sw; el.style.height = sh + 30;
            var spr = Pic(dog ? "sm_cho_0" : (female ? "sm_de_tu_nu_0" : "sm_de_tu_nam_0"), 0, 30, sw, sh); el.Add(spr);
            if (name != null)
            {
                bool selD = id == selDisc;
                var nl = UseBold(Lbl(name, 18, d != null && d.Loyal < TL.LOYAL_WARN ? RED : INK)); nl.pickingMode = PickingMode.Ignore; nl.style.position = Position.Absolute; nl.style.top = 0;
                nl.style.left = sw / 2; nl.style.translate = new Translate(Length.Percent(-50), 0); nl.style.whiteSpace = WhiteSpace.NoWrap; nl.style.backgroundColor = C(selD ? "#d8f0e4" : "#f4efe2", 0.85f); Radius(nl, 6);
                nl.style.paddingLeft = nl.style.paddingRight = 6; el.Add(nl);
                el.AddManipulator(new Clickable(() => Pick(() => { selDisc = id; selPlot = -1; confirm = null; })));
            }
            w.El = el; w.Sprite = spr; scene.Add(el); PlaceWalker(w);
        }

        void PlaceWalker(Walker w)
        {
            if (w.El == null) return;
            float sw = w.Dog ? 80 : 72, sh = w.Dog ? 64 : 96;
            w.El.style.left = w.Pos.x - sw / 2; w.El.style.top = w.Pos.y - sh - 30 + 6; SortY(w.El, w.Pos.y);
            w.El.style.display = w.Hidden ? DisplayStyle.None : DisplayStyle.Flex;
        }

        /// <summary>Chỗ đứng theo việc: trồng trọt ở ô mình chăm, phụ luyện trước đan phòng, canh gác ở cổng, nghỉ hay bị thương quanh đệ tử viện; chó quanh ruộng</summary>
        Vector2 Spot(TlState t, Walker w)
        {
            float j() => (float)(rnd.NextDouble() - 0.5);
            if (w.Dog) return rnd.NextDouble() < 0.5 ? Iso(3.5f + (float)rnd.NextDouble() * 6, 9.0f + (float)rnd.NextDouble() * 1.2f) : Iso(10.6f + (float)rnd.NextDouble() * 2, 5f + (float)rnd.NextDouble() * 3);
            switch (w.Job)
            {
                case "trong":
                    {
                        int k = 0; foreach (var x in t.Disciples) { if (x.Id == w.Id) break; if (x.Job == "trong" && x.Hurt <= 0) k++; }
                        int from = k * TL.FARM_PLOTS, n = Math.Max(0, Math.Min(TL.FARM_PLOTS, t.Plots.Count - from));
                        if (n == 0) return Iso(6f + j(), 9.4f + j() * 0.4f);
                        var o = PlotAt(from + rnd.Next(n)); return new Vector2(o.x + j() * 40, o.y + 36);
                    }
                case "phu": return Iso(HELP.x + j() * 0.6f, HELP.y + j() * 0.6f);
                case "gac": return Iso(GUARD.x + j() * 0.4f, GUARD.y + j() * 0.4f);
                default: return Iso(HOME.x + j() * 1.2f, HOME.y + j() * 0.8f);
            }
        }

        /// <summary>Đi tới chỗ đứng 80 điểm ảnh mỗi giây, tới nơi đứng 1 tới 4 giây rồi chọn chỗ khác; hái thuốc thì ra cổng, ở ngoài, rồi về theo tiến độ chuyến</summary>
        void MoveWalkers(Game g, TlState t, float dt)
        {
            foreach (var w in walkers.Values)
            {
                if (w.El == null) continue;
                if (w.Job == "hai")
                {
                    var dd = t.Disciples.Find(x => x.Id == w.Id);
                    float ph = dd == null ? 0 : (float)((dd.Trip + t.Secs / TL.SECONDS_PER_DAY) / TL.HERB_DAYS);
                    Vector2 home = Iso(HOME.x, HOME.y), gate = Iso(GATE.x, GATE.y), outside = Iso(AWAY.x, AWAY.y);
                    w.Hidden = ph > 0.16f && ph < 0.84f;
                    w.Target = ph <= 0.08f ? Vector2.Lerp(home, gate, ph / 0.08f) : ph <= 0.16f ? Vector2.Lerp(gate, outside, (ph - 0.08f) / 0.08f)
                        : ph >= 0.92f ? Vector2.Lerp(gate, home, (ph - 0.92f) / 0.08f) : ph >= 0.84f ? Vector2.Lerp(outside, gate, (ph - 0.84f) / 0.08f) : outside;
                }
                else
                {
                    w.Hidden = false;
                    if (Vector2.Distance(w.Pos, w.Target) < 2) { if ((w.Wait -= dt) <= 0) { w.Target = Spot(t, w); w.Wait = 1 + (float)rnd.NextDouble() * 3; } }
                }
                var to = w.Target - w.Pos; float dist = to.magnitude, sp = w.Dog ? 110 : 80;
                bool moving = dist > 2;
                if (moving) w.Pos += to / dist * Mathf.Min(dist, sp * dt);
                if (moving && (w.Step += dt) > 0.22f)
                {
                    w.Step = 0; w.Frame ^= 1;
                    w.Sprite.style.backgroundImage = new StyleBackground(TheLucArt.Tex(w.Dog ? "sm_cho_" + w.Frame : (w.Female ? "sm_de_tu_nu_" : "sm_de_tu_nam_") + w.Frame));
                }
                if (w.Dog && moving) w.Sprite.style.scale = new Scale(new Vector3(to.x < 0 ? -1 : 1, 1, 1));
                PlaceWalker(w);
            }
            if ((sortT += dt) > 0.25f) { sortT = 0; SortScene(); }
        }

        void SheetSonMon(Game g, TlState t)
        {
            var p = t.Plots.Find(x => x.Id == selPlot);
            var d = t.Disciples.Find(x => x.Id == selDisc);
            if (p != null) PlotSheet(g, t, p);
            else if (d != null) DiscSheet(g, t, d);
            else sheetBody.Add(Txt("Chạm ô ruộng để gieo, chữa, thu hoạch; chạm đệ tử để giao việc; chạm Đan phòng, Kho, Đệ tử viện, Chính điện để vào trong.", 14, INKD));
        }

        void PlotSheet(Game g, TlState t, TlPlot p)
        {
            int idx = t.Plots.IndexOf(p); var c = TL.Crop(p.Crop); var id = p.Id;
            string head = c == null ? $"Ô {idx + 1} · trống" : $"Ô {idx + 1} · {c.Name} · tuổi {Fmt.Num(p.Age)} ngày (chín ở {c.Ripe}) · bậc {TL.GRADES[TL.GradeOf(p.Age, c.Ripe)].Name}"
                + (p.State == "sick" ? $" · sâu bệnh {Fmt.Num(p.Sick)}/{TL.PEST_DIE} ngày, quá thì cây chết" : "") + (p.Stolen ? " · đã bị trộm" : "");
            sheetBody.Add(Txt(head, 15, INK, true));
            var r = Row(true);
            if (p.State == "empty")
                foreach (var cd in TL.CROPS)
                {
                    var cid = cd.Id; double seeds = g.TlCount(TL.SeedKey(cid));
                    r.Add(Btn(seeds >= 1 ? $"Gieo {cd.Name} (còn {Fmt.Num(seeds)} hạt)" : $"Gieo {cd.Name} ({Fmt.Num(cd.Seed)} linh thạch)", () => Do(() => g.TlSow(id, cid)), "#2d3a22", 13));
                }
            if (p.State == "sick") r.Add(Btn("Chữa sâu bệnh", () => Do(() => g.TlCure(id)), "#2d3a22", 13));
            if (p.State == "ripe") r.Add(Btn($"Thu hoạch ({Fmt.Num(p.Stolen ? TL.AfterTheft(c.Yield) : c.Yield)} {c.Name})", () => Do(() => g.TlHarvest(id)), "#2d3a22", 13));
            if (p.State == "grow" || p.State == "sick") r.Add(Confirm("nho" + id, "Nhổ bỏ", "Bấm lần nữa: nhổ cây, không nhận gì", () => g.TlHarvest(id, true)));
            sheetBody.Add(r);
            var o = Row(true); o.Add(Txt("Đệ tử gieo lại:", 13, INKD));
            o.Add(Btn("Không", () => Do(() => g.TlSetOrder(id, null, (int)p.OrderGrade)), p.OrderCrop == null ? JADE : "#2a221a", 12));
            foreach (var cd in TL.CROPS) { var cid = cd.Id; o.Add(Btn(cd.Name, () => Do(() => g.TlSetOrder(id, cid, (int)p.OrderGrade)), p.OrderCrop == cid ? JADE : "#2a221a", 12)); }
            sheetBody.Add(o);
            var q = Row(true); q.Add(Txt("Thu khi đạt bậc:", 13, INKD));
            for (int k = 0; k < TL.GRADES.Length; k++) { int kk = k; q.Add(Btn(TL.GRADES[k].Name, () => Do(() => g.TlSetOrder(id, p.OrderCrop, kk)), p.OrderGrade == k ? JADE : "#2a221a", 12)); }
            sheetBody.Add(q);
        }

        Button Confirm(string key, string text, string again, Func<string> fn, string bg = "#5a2a1a")
        {
            bool armed = confirm == key;
            return Btn(armed ? again : text, armed ? (Action)(() => { confirm = null; Do(fn); }) : () => { confirm = key; shownRev = -1; }, armed ? "#8a2a1a" : bg, 13);
        }

        void DiscSheet(Game g, TlState t, TlDisciple d)
        {
            var job = TL.Job(d.Job);
            string st = d.Hurt > 0 ? $"bị thương, nghỉ thêm {Fmt.Num(d.Hurt)} ngày" : $"đang {job.Name.ToLowerInvariant()}";
            if (d.Job == "trong" && d.Hurt <= 0)
            {
                int k = 0; foreach (var x in t.Disciples) { if (x == d) break; if (x.Job == "trong" && x.Hurt <= 0) k++; }
                int a = k * TL.FARM_PLOTS + 1, b = Math.Min(t.Plots.Count, (k + 1) * TL.FARM_PLOTS);
                st += a <= b ? $" ô {a} tới {b}" : " (không còn ô để chăm)";
            }
            if (d.NextJob != null) st += $"; từ ngày sau {TL.Job(d.NextJob).Name.ToLowerInvariant()}";
            sheetBody.Add(Txt($"{d.Name} · linh căn {Fmt.Num(d.Root)} · ngộ tính {Fmt.Num(d.Wit)} · thể lực {Fmt.Num(d.Body)} · trung thành {Fmt.Num(d.Loyal)}/{Fmt.Num(TL.LOYAL_MAX)}" + (d.Loyal < TL.LOYAL_WARN ? " (sắp bỏ đi!)" : ""), 15, d.Loyal < TL.LOYAL_WARN ? RED : INK, true));
            sheetBody.Add(Txt("Hiện " + st + ".", 13, INKD));
            var jr = Row(true);
            foreach (var j in TL.JOBS) { var jid = j.Id; bool cur = (d.NextJob ?? d.Job) == jid; jr.Add(Btn(j.Name, () => Do(() => g.TlSetJob(d.Id, jid)), cur ? JADE : "#2a221a", 12)); }
            sheetBody.Add(jr);
            sheetBody.Add(Txt(TL.Job(d.NextJob ?? d.Job).Desc + ".", 12, INKD));
            var gr = Row(true);
            foreach (var r in TL.RECIPES)
            {
                string key = null; for (int q = 0; q < TL.QUALS.Length && key == null; q++) if (g.TlCount(TL.PillKey(r.Id, q)) >= 1) key = TL.PillKey(r.Id, q);
                if (key == null) continue;
                var k2 = key; gr.Add(Btn($"Thưởng {r.Name} (+{Fmt.Num(r.Gift)} trung thành)", () => Do(() => g.TlGift(d.Id, k2)), "#3a3014", 12));
            }
            gr.Add(Confirm("roi" + d.Id, "Cho rời đi", $"Bấm lần nữa: {d.Name} rời Thế Lực", () => g.TlDismiss(d.Id)));
            sheetBody.Add(gr);
        }

        /* ---------------- Đan phòng ---------------- */

        void RoomDan(Game g, TlState t)
        {
            world.Add(Pic("sm_dan_trong", 0, 0, WW, WH));
            bool on = t.Brew != null;
            float fx = WW / 2 - 330, fy = WH - 760;
            if (on) { fireEl = Pic("lua_0", fx, fy, 660, 660); world.Add(fireEl); }
            world.Add(Pic("lo", fx, fy, 660, 660));
            if (on) { smokeEl = Pic("khoi", fx + 30, fy - 300, 600, 450); world.Add(smokeEl); }
            // Đệ tử phụ luyện đứng cạnh lò
            var helper = t.Disciples.Find(d => d.Job == "phu" && d.Hurt <= 0);
            if (helper != null) { world.Add(Pic(helper.Female ? "sm_de_tu_nu_0" : "sm_de_tu_nam_0", fx - 260, WH - 480, 216, 288)); world.Add(Plate(helper.Name, fx - 152, WH - 520, 30)); }
            world.Add(Plate(on ? $"Đang luyện {TL.Recipe(t.Brew.Recipe).Name} · {TL.Fire(t.Brew.Fire).Name} · còn {Fmt.Num(t.Brew.Days)} ngày" : "Lò đang trống", WW / 2, 40, 40, on ? "#8a3a10" : INK));
            world.Add(Plate($"Nghề luyện đan cấp {Fmt.Num(t.Craft)} ({Fmt.Num(t.CraftExp)}/{Fmt.Num(TL.EXP_NEED * t.Craft)}) · lò cấp {Fmt.Num(t.Furnace)} (+{Fmt.Num(TL.FURNACES[(int)t.Furnace - 1].Bonus)}%)", WW / 2, 120, 30));
            if (on)
            {
                sheetBody.Add(Txt($"Kết quả đã định lúc khai lò; xong sau {Fmt.Num(t.Brew.Days)} ngày. Hủy mẻ thì mất nguyên liệu, không có kinh nghiệm.", 14, INKD));
                var hr = Row(true); hr.Add(Confirm("huy_me", $"Hủy mẻ {TL.Recipe(t.Brew.Recipe).Name}", "Bấm lần nữa: hủy mẻ, mất nguyên liệu", () => g.TlBrewCancel())); sheetBody.Add(hr);
                return;
            }
            var rr = Row(true); rr.Add(Txt("Đan phương:", 13, INKD));
            foreach (var r in TL.RECIPES)
            {
                var rid = r.Id;
                if (t.Recipes.Contains(rid)) rr.Add(Btn($"{r.Name} (cấp {r.Tier})", () => Pick(() => recipe = rid), recipe == rid ? JADE : "#2a221a", 13));
                else rr.Add(Btn($"Học {r.Name} ({Fmt.Num(r.Buy)} linh thạch)", () => Do(() => g.TlBuyRecipe(rid), $"Đã học đan phương {r.Name}."), "#3a2a1a", 13));
            }
            sheetBody.Add(rr);
            if (!t.Recipes.Contains(recipe)) recipe = "hoi_khi_dan";
            var rd = TL.Recipe(recipe); var mc = TL.Crop(rd.Main.Crop);
            var gr = Row(true); gr.Add(Txt($"Chủ dược {mc.Name} ×{rd.Main.N}:", 13, INKD));
            for (int k = 0; k < TL.GRADES.Length; k++) { int kk = k; double have = g.TlCount(TL.HerbKey(mc.Id, k)); gr.Add(Btn($"{TL.GRADES[k].Name} ({Fmt.Num(have)})", () => Pick(() => grade = kk), grade == k ? JADE : "#2a221a", 12)); }
            sheetBody.Add(gr);
            if (rd.Others.Length > 0)
            {
                var parts = new List<string>(); foreach (var o in rd.Others) { var oc = TL.Crop(o.Crop); double hv = 0; for (int k = 0; k < TL.GRADES.Length; k++) hv += g.TlCount(TL.HerbKey(oc.Id, k)); parts.Add($"{oc.Name} ×{o.N} (có {Fmt.Num(hv)})"); }
                sheetBody.Add(Txt("Nguyên liệu phụ, lấy bậc thấp trước: " + string.Join(", ", parts), 13, INKD));
            }
            var fr = Row(true); fr.Add(Txt("Hỏa hầu:", 13, INKD));
            foreach (var f in TL.FIRES) { var fid = f.Id; fr.Add(Btn($"{f.Name} ({(f.Rate >= 0 ? "+" : "")}{Fmt.Num(f.Rate)}% tỷ lệ, +{Fmt.Num(f.Pts)} điểm phẩm)", () => Pick(() => fire = fid), fire == fid ? JADE : "#2a221a", 12)); }
            sheetBody.Add(fr);
            var (rate, qs) = g.TlOdds(recipe, grade, fire);
            var odds = new List<string>(); for (int k = 0; k < qs.Length; k++) odds.Add($"{TL.QUALS[k].Name} {Math.Round(qs[k] * 100)}%");
            sheetBody.Add(Txt($"Tỷ lệ thành {Fmt.Num(rate)}% · {string.Join(" · ", odds)}", 14, "#8a5a10", true));
            var go = Row(true); var why = g.TlBrewWhy(recipe, grade, fire);
            var open = UiArt.Gold($"Khai lò ({rd.Days} ngày, {rd.Out} viên)", () => Do(() => g.TlBrewStart(recipe, grade, fire), "Đã khai lò."), 40, 14 + FS);
            open.SetEnabled(why == null); if (why != null) open.style.opacity = 0.45f; go.Add(open);
            if (t.Furnace < TL.FURNACES.Length && !TL.FURNACES[(int)t.Furnace].Locked)
            { var nf = TL.FURNACES[(int)t.Furnace]; go.Add(Btn($"Nâng lò cấp {nf.Lvl} ({Fmt.Num(nf.Price)} linh thạch, +{Fmt.Num(nf.Bonus)}%)", () => Do(() => g.TlUpgradeFurnace()), "#3a2a1a", 12)); }
            sheetBody.Add(go);
            if (why != null) sheetBody.Add(Txt(why, 13, RED));
        }

        /* ---------------- Kho ---------------- */

        void RoomKho(Game g, TlState t)
        {
            world.Add(Pic("sm_kho_trong", 0, 0, WW, WH));
            var keys = t.Store.Keys(); keys.RemoveAll(k => k.StartsWith("hat_")); keys.Sort(string.CompareOrdinal);
            for (int i = 0; i < keys.Count && i < SHELF_Y.Length * SHELF_N; i++)
            {
                var key = keys[i]; float x = SHELF_X + (i % SHELF_N) * SHELF_DX, y = SHELF_Y[i / SHELF_N];
                var cell = new VisualElement { pickingMode = PickingMode.Position }; cell.style.position = Position.Absolute; cell.style.left = x - 62; cell.style.top = y - 128; cell.style.width = 124; cell.style.height = 128;
                if (key == selKey) { cell.style.backgroundColor = C("#ffffff", 0.35f); Radius(cell, 14); }
                var ic = new VisualElement { pickingMode = PickingMode.Ignore }; ic.style.position = Position.Absolute; ic.style.left = 12; ic.style.top = 8; ic.style.width = 100; ic.style.height = 100;
                ic.style.backgroundImage = new StyleBackground(TheLucArt.Item(key)); ic.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit; cell.Add(ic);
                var cnt = UseBold(Lbl("×" + Fmt.Num(t.Store[key]), 30, "#fff3d6")); cnt.style.position = Position.Absolute; cnt.style.right = 0; cnt.style.top = 0; cnt.pickingMode = PickingMode.Ignore;
                cnt.style.unityTextOutlineColor = Color.black; cnt.style.unityTextOutlineWidth = 0.25f; cell.Add(cnt);
                var k2 = key; cell.AddManipulator(new Clickable(() => Pick(() => selKey = k2))); world.Add(cell);
            }
            if (keys.Count == 0) world.Add(Plate("Kệ còn trống: thu hoạch, hái thuốc, luyện đan rồi đồ sẽ bày ở đây", WW / 2, 400, 34));
            // Quầy hạt giống
            for (int i = 0; i < TL.CROPS.Length; i++)
            {
                var cd = TL.CROPS[i]; var key = TL.SeedKey(cd.Id); float x = 1460 + i * 130;
                var cell = Pic("hat_" + cd.Id, x - 55, 750, 110, 110, true);
                if (key == selKey) { cell.style.backgroundColor = C("#ffffff", 0.35f); Radius(cell, 14); }
                var cnt = UseBold(Lbl("×" + Fmt.Num(t.Store[key]), 28, "#fff3d6")); cnt.style.position = Position.Absolute; cnt.style.right = -6; cnt.style.top = -8; cnt.pickingMode = PickingMode.Ignore;
                cnt.style.unityTextOutlineColor = Color.black; cnt.style.unityTextOutlineWidth = 0.25f; cell.Add(cnt);
                cell.AddManipulator(new Clickable(() => Pick(() => selKey = key))); world.Add(cell);
            }
            world.Add(Plate("Quầy hạt giống", 1595, 880, 30));
            if (selKey != null && (selKey.StartsWith("hat_") || t.Store[selKey] >= 1))
            {
                var key = selKey;
                if (key.StartsWith("hat_"))
                {
                    var cd = TL.Crop(key.Substring(4));
                    sheetBody.Add(Txt($"Hạt {cd.Name}: còn {Fmt.Num(t.Store[key])} hạt · giá {Fmt.Num(cd.Seed)} linh thạch một hạt · chín sau {cd.Ripe} ngày, mỗi lứa {cd.Yield}", 15, INK, true));
                    var r = Row(true);
                    r.Add(Btn($"Mua 1 ({Fmt.Num(cd.Seed)})", () => Do(() => g.TlBuySeed(cd.Id, 1)), "#2a221a", 13));
                    r.Add(Btn($"Mua 5 ({Fmt.Num(cd.Seed * 5)})", () => Do(() => g.TlBuySeed(cd.Id, 5)), "#2a221a", 13));
                    sheetBody.Add(r);
                }
                else
                {
                    double have = t.Store[key], price = TL.SellPrice(key);
                    sheetBody.Add(Txt($"{TL.ItemName(key)} ×{Fmt.Num(have)}" + (price > 0 ? $" · bán {Fmt.Num(price)} linh thạch một" : ""), 15, INK, true));
                    var r = Row(true);
                    if (price > 0)
                    {
                        r.Add(Btn($"Bán 1 ({Fmt.Num(price)})", () => Do(() => g.TlSell(key, 1)), "#3a2a1a", 13));
                        if (have > 1) r.Add(Btn($"Bán hết ({Fmt.Num(price * have)})", () => Do(() => g.TlSell(key, have)), "#3a2a1a", 13));
                    }
                    var (rid, _) = TL.Split(key);
                    if (Array.IndexOf(TL.BAG_RECIPES, rid) >= 0) r.Add(Btn("Lấy 1 ra túi", () => Do(() => g.TlTakeOut(key, 1), "Đã cất vào túi đồ."), "#2d3a22", 13));
                    sheetBody.Add(r);
                }
            }
            else sheetBody.Add(Txt("Chạm một món trên kệ để bán hay lấy ra túi; chạm bao hạt ở quầy để mua hạt.", 14, INKD));
            var ab = Row(true); ab.Add(Txt("Đệ tử tự mua hạt khi hết:", 13, INKD));
            ab.Add(Btn(t.AutoBuy ? "Đang bật" : "Đang tắt", () => Do(() => { g.TlSetAutoBuy(!t.AutoBuy); return null; }), t.AutoBuy ? JADE : "#4a2a1a", 12));
            sheetBody.Add(ab);
        }

        /* ---------------- Đệ tử viện ---------------- */

        void RoomDetu(Game g, TlState t)
        {
            world.Add(Pic("sm_san_de_tu", 0, 0, WW, WH));
            var lv = TL.Level(t.Lvl);
            int n = t.Disciples.Count; float step = Math.Min(280, 1200f / Math.Max(1, n));
            for (int i = 0; i < n; i++)
            {
                var d = t.Disciples[i]; float x = 760 - (n - 1) * step / 2 + i * step; bool sel = d.Id == selDisc;
                var el = Pic(d.Female ? "sm_de_tu_nu_0" : "sm_de_tu_nam_0", x - 108, 640, 216, 288, true);
                if (sel) el.style.unityBackgroundImageTintColor = new Color(1f, 0.97f, 0.85f);
                var id = d.Id; el.AddManipulator(new Clickable(() => Pick(() => { selDisc = id; showCandidates = false; confirm = null; })));
                world.Add(el);
                string tag = d.Hurt > 0 ? $"bị thương {Fmt.Num(d.Hurt)} ngày" : TL.Job(d.NextJob ?? d.Job).Name;
                world.Add(Plate(d.Name, x, 590, 30, d.Loyal < TL.LOYAL_WARN ? RED : INK, sel ? "#d8f0e4" : "#f4efe2"));
                world.Add(Plate(tag + (d.Loyal < TL.LOYAL_WARN ? " · sắp bỏ đi" : ""), x, 940, 26, d.Hurt > 0 || d.Loyal < TL.LOYAL_WARN ? RED : INKD));
            }
            if (n == 0) world.Add(Plate("Chưa có đệ tử. Chạm bảng chiêu mộ để xem ứng viên.", 760, 760, 34));
            var board = new VisualElement { pickingMode = PickingMode.Position }; board.style.position = Position.Absolute; board.style.left = 1480; board.style.top = 300; board.style.width = 360; board.style.height = 340;
            board.AddManipulator(new Clickable(() => Pick(() => { showCandidates = true; selDisc = -1; }))); world.Add(board);
            world.Add(Plate("Chiêu mộ", 1660, 320, 40, "#8a3a10", "#f4efe2", 0f));
            for (int i = 0; i < t.Candidates.Count; i++) { var cd = t.Candidates[i]; var l = UseBold(Lbl($"{cd.Name}", 30, INK)); l.pickingMode = PickingMode.Ignore; l.style.position = Position.Absolute; l.style.left = 1510; l.style.top = 400 + i * 70; world.Add(l); }
            world.Add(Plate($"Đệ tử {n}/{lv.Disciples} · lương {Fmt.Num(TL.WAGE)} linh thạch mỗi ngày mỗi người", 760, 50, 34));
            var sd = t.Disciples.Find(x => x.Id == selDisc);
            if (sd != null) DiscSheet(g, t, sd);
            else if (showCandidates) CandidateSheet(g, t);
            else sheetBody.Add(Txt("Chạm một đệ tử để giao việc, thưởng đan; chạm bảng chiêu mộ để xem ứng viên.", 14, INKD));
        }

        void CandidateSheet(Game g, TlState t)
        {
            bool near = g.TlNearRecruiter(); var rec = g.TlRecruiterHere();
            sheetBody.Add(Txt($"Ứng viên · làm mới sau {Fmt.Num(Math.Max(0, t.Refresh - t.Day))} ngày" + (near ? "" : rec != null ? $" · lại gần {rec.Name} mới chiêu mộ được" : " · chiêu mộ ở Người giới thiệu bang phái tại Tuyền Châu, Biện Kinh, Thành Đô"), 15, near ? INK : RED, true));
            if (!near && rec != null) { var nid = rec.Id; var gr = Row(true); gr.Add(Btn("Đi tới", () => { g.GoNpc(nid); Hide(); }, "#3a2a1a", 13)); sheetBody.Add(gr); }
            if (t.Candidates.Count == 0) sheetBody.Add(Txt("Hết ứng viên đợt này.", 14, INKD));
            foreach (var d in t.Candidates)
            {
                var r = Row(true);
                r.Add(Txt($"{d.Name} · linh căn {Fmt.Num(d.Root)} · ngộ tính {Fmt.Num(d.Wit)} · thể lực {Fmt.Num(d.Body)} · phí {Fmt.Num(TL.RecruitFee(d.Root, d.Wit, d.Body))}", 14, INK));
                var id = d.Id; var b = Btn("Chiêu mộ", () => Do(() => g.TlRecruit(id), $"Đã chiêu mộ {d.Name}."), "#2d3a22", 13); b.SetEnabled(near); if (!near) b.style.opacity = 0.5f;
                r.Add(b); sheetBody.Add(r);
            }
        }

        /* ---------------- Chính điện ---------------- */

        void RoomDien(Game g, TlState t)
        {
            world.Add(Pic("sm_dien_trong", 0, 0, WW, WH));
            var plaque = UseBold(Lbl("Thế Lực", 80, "#e8c46a")); plaque.pickingMode = PickingMode.Ignore; plaque.style.position = Position.Absolute; plaque.style.left = 760; plaque.style.top = 80; plaque.style.width = 400; plaque.style.unityTextAlign = TextAnchor.MiddleCenter;
            world.Add(plaque);
            var lv = TL.Level(t.Lvl); double wage = TL.WAGE * t.Disciples.Count;
            string[] lines =
            {
                $"Cấp {Fmt.Num(t.Lvl)} · uy vọng {Fmt.Num(t.Uy)}",
                $"{lv.Plots} ô Linh Điền · tối đa {lv.Disciples} đệ tử",
                $"Chi lương {Fmt.Num(wage)} linh thạch mỗi ngày",
                $"Nghề luyện đan cấp {Fmt.Num(t.Craft)} · lò cấp {Fmt.Num(t.Furnace)}",
            };
            for (int i = 0; i < lines.Length; i++) { var l = UseBold(Lbl(lines[i], 52, INK)); l.pickingMode = PickingMode.Ignore; l.style.position = Position.Absolute; l.style.left = 430; l.style.top = 600 + i * 92; world.Add(l); }
            if (t.Lvl < TL.LEVELS.Length)
            {
                var n = TL.LEVELS[(int)t.Lvl];
                if (n.Locked) sheetBody.Add(Txt($"Cấp {n.Lvl} chưa mở ở bản này.", 14, INKD));
                else
                {
                    var why = g.TlLevelUpWhy();
                    var b = UiArt.Gold($"Lên cấp {n.Lvl}: {Fmt.Num(n.Fee)} linh thạch, cần {Fmt.Num(n.Uy)} uy vọng", () => Do(() => g.TlLevelUp(), $"Thế Lực đã lên cấp {n.Lvl}."), 40, 13 + FS);
                    b.style.alignSelf = Align.FlexStart; b.SetEnabled(why == null); if (why != null) b.style.opacity = 0.45f; sheetBody.Add(b);
                    if (why != null) sheetBody.Add(Txt(why, 13, RED));
                }
            }
            sheetBody.Add(Txt("Uy vọng: luyện thành một mẻ +1, Thượng phẩm thêm +3, Cực phẩm thêm +10, chiêu mộ một đệ tử +5.", 12, INKD));
            sheetBody.Add(Txt("Nhật ký 30 ngày", 15, "#8a5a10", true));
            if (t.Log.Count == 0) sheetBody.Add(Txt("Chưa có gì.", 13, INKD));
            for (int i = t.Log.Count - 1, k = 0; i >= 0 && k < 80; i--, k++)
            {
                var e = t.Log[i];
                sheetBody.Add(Txt($"Ngày {Fmt.Num(e.Day)} · {e.Text}", 13, e.Kind == "dan" ? "#8a3a10" : e.Kind == "detu" ? "#24406a" : e.Kind == "kho" ? "#6a5010" : INK));
            }
        }
    }
}
