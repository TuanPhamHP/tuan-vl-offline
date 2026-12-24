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
    /// Khu sơn môn Tiểu Thế Giới (docs/thiet-ke/the-luc.md; chủ dự án 24/12/2026 gửi ảnh mẫu game quản lý tông môn: nhìn isometric, nhà cửa, lò đan,
    /// ruộng ô, linh dân đi lại, thú nuôi; kho và linh dân cũng thành cảnh). Lớp phủ toàn màn hình nằm dưới các bảng, năm cảnh: sơn môn (ruộng chạm
    /// được, Linh thú viên có linh thú đi lại trong rào và máng ăn, bảng ủy thác, linh dân đi theo việc đang làm, chó nuôi đi lang thang, khói
    /// đan phòng khi đang luyện), đan phòng (lò), kho (đồ bày trên kệ, hạt ở quầy), linh dân cư (linh dân đứng ở sân, đài hóa sinh), Điện Lõi
    /// (cấp, bản nguyên, nhật ký). Thao tác ở tờ giấy dưới đáy, gọi lệnh Tl* của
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
            ("dien", "Điện Lõi", "sm_chinh_dien", 2.2f, 2.2f, 460, 400),
            ("dan", "Đan phòng", "sm_dan_phong", 12.0f, 2.2f, 380, 320),
            ("kho", "Kho", "sm_kho", 1.8f, 11.0f, 340, 290),
            ("detu", "Linh dân cư", "sm_de_tu_vien", 8.0f, 13.0f, 380, 300),
            ("cong", "Thông đạo", "sm_cong", 13.4f, 13.4f, 300, 300),
        };
        /// <summary>
        /// Ruộng giữa sân: tới 12 ô thì mỗi hàng 4 ô theo trục a từ FIELD_A, các hàng theo trục b canh giữa quanh FIELD_MID, cách nhau
        /// FIELD_STEP ô lưới; nhiều hơn (Lõi từ cảnh Động Thiên) thì mỗi hàng 6 ô, ô thu nhỏ còn FIELD_SMALL (tạm, chờ tranh đảo nổi rộng hơn)
        /// </summary>
        const float FIELD_A = 3.6f, FIELD_MID = 6.05f, FIELD_STEP = 1.7f, FIELD_SMALL = 0.62f;
        int fieldCols = 4, fieldRows = 1; float fieldK = 1;
        Vector2 PlotAt(int i)
        {
            int c = i % fieldCols, r = i / fieldCols; float st = FIELD_STEP * fieldK, ca = FIELD_A + 1.5f * FIELD_STEP;
            return Iso(ca - (fieldCols - 1) * st / 2 + c * st, FIELD_MID - (fieldRows - 1) * st / 2 + r * st);
        }
        /// <summary>Chỗ đứng quanh linh dân cư, trước đan phòng, ở cổng, ngoài cổng (ô lưới)</summary>
        static readonly Vector2 HOME = new Vector2(9.4f, 11.8f), HELP = new Vector2(11.0f, 3.8f), GUARD = new Vector2(12.9f, 12.4f), GATE = new Vector2(12.9f, 12.9f), AWAY = new Vector2(14.6f, 14.6f);
        /// <summary>Linh thú viên (a0, b0 tới a1, b1, khớp PEN của gen_son_mon.py), máng ăn, bảng ủy thác, đống Linh Phì (ô lưới)</summary>
        static readonly Rect PEN = Rect.MinMaxRect(10.4f, 4.6f, 13.5f, 9.6f);
        static readonly Vector2 TROUGH = new Vector2(11.3f, 6.5f), BOARD = new Vector2(1.2f, 6.6f), DUNG = new Vector2(12.3f, 5.3f), MERCHANT = new Vector2(10.0f, 11.2f);
        /// <summary>
        /// Chỗ cư dân dạo (ô lưới), theo khu: 0 bãi cỏ giữa Điện Lõi và Đan phòng, 1 dải bên trái cạnh bảng ủy thác, 2 trước Đan phòng. Góc trước Kho
        /// hẹp tới hàng rào, đứng đó thì biển tên Kho che đầu nên bỏ.
        /// Không đứng sau mái nhà, trong ruộng (cả khi đủ 24 ô), trong Linh thú viên, sát mép dưới hồ (thân che hồ trông như đứng dưới nước) hay dưới
        /// biển tên Đan phòng; đi thì chỉ sang khu kề (AMB_NEXT)
        /// </summary>
        static readonly Vector2[][] AMB_SPOTS =
        {
            new[] { new Vector2(4.0f, 2.5f), new Vector2(5.5f, 2.6f), new Vector2(6.0f, 3.0f), new Vector2(3.5f, 3.0f), new Vector2(4.6f, 3.1f), new Vector2(6.6f, 3.2f), new Vector2(8.8f, 3.2f), new Vector2(9.0f, 3.0f) },
            new[] { new Vector2(2.0f, 4.5f), new Vector2(2.5f, 5.5f), new Vector2(2.0f, 7.5f), new Vector2(2.5f, 7.0f) },
            new[] { new Vector2(10.0f, 4.0f), new Vector2(9.6f, 3.4f), new Vector2(10.2f, 4.4f) },
        };
        /// <summary>Khu ban đầu của người lớn thứ i (bãi cỏ rộng nhất nhận nhiều người nhất)</summary>
        static readonly int[] AMB_ZONE = { 0, 1, 0, 2, 0, 0, 1 };
        static readonly int[][] AMB_NEXT = { new[] { 1, 2 }, new[] { 0 }, new[] { 0 } };
        /// <summary>Cư dân dùng tranh linh dân nhuộm nhẹ cho khác nhau (tạm, chờ tranh cư dân của agent thiết kế); id từ AMB_ID trở xuống</summary>
        static readonly Color[] AMB_TINT = { Color.white, new Color(0.88f, 0.95f, 1f), new Color(1f, 0.92f, 0.82f), new Color(0.9f, 1f, 0.88f), new Color(1f, 0.88f, 0.93f), new Color(0.94f, 0.9f, 1f) };
        const double AMB_ID = -100;
        /// <summary>Mỏ linh khoáng (ô lưới, góc sau bãi cỏ giữa Điện Lõi và hồ); vẽ tạm bằng khối màu, chờ tranh của agent thiết kế</summary>
        static readonly Vector2 MINE = new Vector2(4.4f, 1.3f);
        /// <summary>Màu tạm của từng loại khoáng (viên tròn ở Kho, đá ở mỏ)</summary>
        static readonly Dictionary<string, string> ORE_COL = new Dictionary<string, string> { ["thanh_dong"] = "#5f9e8a", ["huyen_thiet"] = "#4a5266", ["tu_kim"] = "#9a5ab8", ["thien_than"] = "#e8c46a" };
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
        double selPlot = -1, selDisc = -1, selBeast = -1; string selKey, selZone, confirm;
        string recipe = "hoi_khi_dan", fire = "van", extra; int grade;
        /// <summary>Khí Phường: món, lò đang chọn, các món cống hiến (id trong túi)</summary>
        string forgeSlot = "armor"; int forgeTier; readonly List<double> gifts = new List<double>();
        bool showCandidates;

        // Cảnh đang dựng: các hình cần sắp theo độ sâu, người đi lại, lửa, khói
        VisualElement scene, labels, fireEl, smokeEl, fogEl;
        readonly List<VisualElement> rain = new List<VisualElement>();
        Label dayLbl; VisualElement dayBar;
        float animT, sortT;
        sealed class Walker
        {
            public double Id; public VisualElement El, Sprite; public Vector2 Pos, Target; public float Wait, Step, W, H; public bool Female, Dog, Hidden; public int Frame;
            /// <summary>Việc của linh dân; Beast là loại linh thú (tranh sm_ga_, sm_huou_), null là người hay chó</summary>
            public string Job, Beast;
            /// <summary>Cư dân (Amb, trẻ con Kid): khu đang dạo, người cùng tán gẫu (Lead là người rủ, giữ nhịp thay phiên nói), câu đang nói</summary>
            public bool Amb, Kid, Lead, Speak; public int Zone; public Walker Mate; public float TalkT, TurnT, SayT; public string Line; public Label Bubble;
        }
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

        /// <summary>Mở khu sơn môn (hay thẳng một cảnh: dan, kho, detu, dien); recruit là mở bảng hóa sinh ở linh dân cư</summary>
        public void Show(string r = "son_mon", bool recruit = false)
        {
            root.style.display = DisplayStyle.Flex; room = r; shownRev = -1; Unselect(); showCandidates = recruit;
        }
        public void Hide() { root.style.display = DisplayStyle.None; }
        /// <summary>Chọn sẵn một ô ruộng, một linh dân, một linh thú, một món trong kho hay một khu (pen Linh thú viên, board bảng ủy thác) (công cụ chụp)</summary>
        public void Select(double plot = -1, double disc = -1, string key = null, double beast = -1, string zone = null) { Unselect(); selPlot = plot; selDisc = disc; selKey = key; selBeast = beast; selZone = zone; shownRev = -1; }
        void Unselect() { selPlot = -1; selDisc = -1; selBeast = -1; selKey = null; selZone = null; confirm = null; }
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
            // Mưa rơi lặp theo chiều dọc (hai tấm nối nhau), sương trôi ngang
            if (rain.Count > 0) { float y = Mathf.Repeat(Time.unscaledTime * (t.Weather == "linh_vu" ? 160 : 420), WH); for (int i = 0; i < rain.Count; i++) rain[i].style.translate = new Translate(0, y + (i - 1) * WH); }
            if (fogEl != null) fogEl.style.translate = new Translate(Mathf.Sin(Time.unscaledTime * 0.08f) * 120, 0);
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
            scene = null; labels = null; fireEl = null; smokeEl = null; dayLbl = null; dayBar = null; fogEl = null; rain.Clear();
            foreach (var w in walkers.Values) { w.El = null; w.Sprite = null; w.Bubble = null; }
            var t = g.TL;
            TopBar(g, t);
            if (t == null)
            {
                world.Add(Pic("sm_nen", 0, 0, WW, WH));
                sheetBody.Add(Txt(g.TlWhy(), 16, INK, true));
                sheetBody.Add(Txt("Đạt cấp 10 sẽ nhận 100 nguyên khí, 5 hạt Thanh Linh Thảo, 4 ô Linh Điền và lò đan cấp 1.", 14, INKD));
                Fit(); return;
            }
            switch (room)
            {
                case "dan": RoomDan(g, t); break;
                case "kho": RoomKho(g, t); break;
                case "detu": RoomDetu(g, t); break;
                case "dien": RoomDien(g, t); break;
                case "khi": RoomKhi(g, t); break;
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
            string title = room switch { "dan" => "Đan phòng", "kho" => "Kho", "detu" => "Linh dân cư", "dien" => "Điện Lõi", "khi" => "Khí Phường", _ => "Tiểu Thế Giới" };
            top.Add(UseBold(Lbl(title, 18 + FS, INK)));
            if (t != null)
            {
                dayLbl = UseBold(Lbl($"Ngày {Fmt.Num(t.Day)}", 14 + FS, JADE)); dayLbl.style.marginLeft = 14; top.Add(dayLbl);
                var bg = new VisualElement(); bg.style.width = 70; bg.style.height = 7; bg.style.marginLeft = 6; bg.style.backgroundColor = C("#000000", 0.15f); Radius(bg, 4);
                dayBar = new VisualElement(); dayBar.style.height = 7; dayBar.style.backgroundColor = C(JADE); Radius(dayBar, 4); bg.Add(dayBar); top.Add(bg);
                var wd = TL.Weather(t.Weather);
                foreach (var (txt, col) in new[] { (wd.Name, WeatherCol(wd.Id)), ($"Nguyên khí {Fmt.Num(t.Lt)}", "#8a5a10"), ($"Bản nguyên {Fmt.Num(Math.Floor(t.Uy))}", "#6a3a9a"), ($"Lõi {TL.CoreName(t.Lvl)}", INK) })
                { var l = UseBold(Lbl(txt, 14 + FS, col)); l.style.marginLeft = 14; top.Add(l); }
            }
            var sp = new VisualElement(); sp.style.flexGrow = 1; top.Add(sp);
            if (t != null && room == "son_mon") top.Add(Btn("Thu tất cả", () => Do(() => { int n = g.TlHarvestAll(); bool got = g.TlCollect() == null; return n > 0 || got ? null : "Chưa có ô nào chín, linh thú chưa có gì để nhặt."; }), "#2d3a22", 13));
            if (room != "son_mon") top.Add(Btn("Về đảo", () => { room = "son_mon"; Unselect(); }, "#3a2a1a", 13));
            top.Add(Btn("Đóng", Hide, "#4a2a1a", 13));
        }

        static string WeatherCol(string id) => id switch { "mua" => "#2f5a7a", "han" => "#a0461a", "suong" => "#5a5a6a", "linh_vu" => "#1f7a6a", _ => "#6a6a2a" };

        /// <summary>Lớp thời tiết phủ lên sân (dưới các nhãn): mưa, linh vũ (mưa xanh ngọc chậm), sương mù, nắng hạn (ửng cam)</summary>
        void WeatherLayer(TlState t)
        {
            string w = t.Weather;
            // Phủ rộng ra ba lần bề ngang cảnh: màn ngang của điện thoại rộng hơn tranh, phần lề hai bên cũng phải mưa, tối
            VisualElement Layer(string col, float a)
            {
                var e = new VisualElement { pickingMode = PickingMode.Ignore }; e.style.position = Position.Absolute; e.style.left = -WW; e.style.top = -WH / 4; e.style.width = WW * 3; e.style.height = WH * 1.5f;
                if (col != null) e.style.backgroundColor = C(col, a); world.Add(e); return e;
            }
            VisualElement Strip(Color tint)
            {
                var row = new VisualElement { pickingMode = PickingMode.Ignore }; row.style.position = Position.Absolute; row.style.left = 0; row.style.top = 0; row.style.width = WW * 3; row.style.height = WH;
                for (int i = 0; i < 3; i++) { var p = Pic("sm_mua", i * WW, 0, WW, WH); p.style.unityBackgroundImageTintColor = tint; row.Add(p); }
                return row;
            }
            if (w == "mua" || w == "linh_vu")
            {
                var clip = Layer(w == "mua" ? "#30404a" : null, 0.12f); clip.style.overflow = Overflow.Hidden;
                var tint = w == "linh_vu" ? new Color(0.55f, 1f, 0.9f, 0.9f) : new Color(1, 1, 1, 0.75f);
                for (int i = 0; i < 3; i++) { var st = Strip(tint); rain.Add(st); clip.Add(st); }
            }
            else if (w == "suong") { var f = Layer("#f4f2ea", 0.12f); fogEl = Pic("sm_suong", -160, WH / 4, WW * 3 + 320, WH); fogEl.style.opacity = 0.95f; f.Add(fogEl); }
            else if (w == "han") Layer("#e8a040", 0.13f);
        }

        /* ---------------- Sơn môn ---------------- */

        void RoomSonMon(Game g, TlState t)
        {
            world.Add(Pic("sm_nen", 0, 0, WW, WH));
            scene = new VisualElement { pickingMode = PickingMode.Ignore }; scene.style.position = Position.Absolute; scene.style.width = WW; scene.style.height = WH; world.Add(scene);
            WeatherLayer(t);
            labels = new VisualElement { pickingMode = PickingMode.Ignore }; labels.style.position = Position.Absolute; labels.style.width = WW; labels.style.height = WH; world.Add(labels);
            foreach (var bd in BUILDINGS)
            {
                var p = Iso(bd.a, bd.b); var r = bd.room;
                var el = Pic(bd.art, p.x - bd.w / 2, p.y - bd.h + 20, bd.w, bd.h, true);
                el.AddManipulator(new Clickable(() => Pick(() => { Unselect(); if (r == "cong") Say("Thông đạo dẫn về thế giới thực. Bấm Đóng để rời Tiểu Thế Giới."); else room = r; })));
                SortY(el, p.y); scene.Add(el);
                string status = r switch
                {
                    "dan" => t.Brew != null ? $"Đang luyện · còn {Fmt.Num(t.Brew.Days)} ngày" : "Lò trống",
                    "kho" => $"{t.Store.Count} loại đồ",
                    "detu" => $"{t.Disciples.Count}/{TL.Realm(t.Lvl).Disciples} linh dân",
                    "dien" => TL.CoreName(t.Lvl),
                    _ => null,
                };
                labels.Add(Plate(status != null ? $"{bd.name} · {status}" : bd.name, p.x, p.y + 6, 22, r == "dan" && t.Brew != null ? "#8a3a10" : INK));
                if (r == "dan" && t.Brew != null) { smokeEl = Pic("khoi", p.x + 50, p.y - bd.h - 40, 200, 150); labels.Add(smokeEl); }
            }
            fieldCols = t.Plots.Count > 12 ? 6 : 4; fieldK = fieldCols == 6 ? FIELD_SMALL : 1; fieldRows = (t.Plots.Count + fieldCols - 1) / fieldCols;
            for (int i = 0; i < t.Plots.Count; i++) PlotSprite(t, t.Plots[i], i);
            PenSprites(g, t); BoardSprite(t); MerchantSprite(t); MineSprite(t);
            // Linh dân, linh thú trong Linh thú viên, chó nuôi (chó chỉ để cảnh sinh động)
            var live = new HashSet<double>();
            foreach (var d in t.Disciples) { live.Add(d.Id); AddWalker(d.Id, d.Female, false, d.Name, d); }
            foreach (var b in t.Beasts) { live.Add(b.Id); AddBeast(b); }
            AddWalker(-1, false, true, null, null); AddWalker(-2, false, true, null, null); live.Add(-1); live.Add(-2);
            // Cư dân, trẻ con cho đảo đông vui: mưa thì một nửa ở trong nhà, linh vũ thì thêm hai người ra hứng
            int amb = TL.Ambient(t.Lvl); if (t.Weather == "mua") amb /= 2; else if (t.Weather == "linh_vu") amb += 2;
            for (int i = 0; i < amb; i++) { double aid = AMB_ID - i; live.Add(aid); AddAmbient(aid, i); }
            var gone = new List<double>(); foreach (var k in walkers.Keys) if (!live.Contains(k)) gone.Add(k); foreach (var k in gone) walkers.Remove(k);
            SortScene();
            SheetSonMon(g, t);
        }

        void PlotSprite(TlState t, TlPlot p, int i)
        {
            var o = PlotAt(i); float k = fieldK;
            bool sel = p.Id == selPlot;
            var box = new VisualElement { pickingMode = PickingMode.Position }; box.style.position = Position.Absolute; box.style.left = o.x - 95 * k; box.style.top = o.y - 120 * k; box.style.width = 190 * k; box.style.height = 170 * k;
            var soil = Pic("sm_o_ruong", 0, 70 * k, 190 * k, 112 * k); if (sel) soil.style.unityBackgroundImageTintColor = new Color(1f, 0.92f, 0.6f); box.Add(soil);
            var cd = TL.Crop(p.Crop);
            if (cd != null)
            {
                int st = p.State == "ripe" ? 2 : p.Age < cd.Ripe / 3.0 ? 0 : 1;
                var crop = new VisualElement { pickingMode = PickingMode.Ignore }; crop.style.position = Position.Absolute; crop.style.left = 47 * k; crop.style.top = 8 * k; crop.style.width = 96 * k; crop.style.height = 120 * k;
                crop.style.backgroundImage = new StyleBackground(TheLucArt.Crop(cd.Id, st)); crop.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit; box.Add(crop);
                if (p.State == "sick") { var bug = Pic("sau_benh", 47 * k, 8 * k, 96 * k, 120 * k); box.Add(bug); }
            }
            if (p.Fert > 0) box.Add(Pic("sv_linh_phi", 140 * k, 96 * k, 40 * k, 40 * k));
            var id = p.Id; box.AddManipulator(new Clickable(() => Pick(() => { Unselect(); selPlot = id; })));
            SortY(box, o.y); scene.Add(box);
            string tag = cd == null ? "Trống" : p.State == "sick" ? "Sâu bệnh!" : p.State == "ripe" ? "Chín" : $"{Fmt.Num(Math.Max(0, cd.Ripe - p.Age))} ngày";
            if (cd != null || sel) labels.Add(Plate($"{i + 1}. {tag}", o.x, o.y + 34 * k, k < 1 ? 16 : 20, p.State == "sick" ? RED : p.State == "ripe" ? "#8a5a10" : INK, sel ? "#d8f0e4" : "#f4efe2", sel ? 0.95f : 0.8f));
        }

        void AddWalker(double id, bool female, bool dog, string name, TlDisciple d)
        {
            if (!walkers.TryGetValue(id, out var w)) { w = new Walker { Id = id, Female = female, Dog = dog }; w.Pos = w.Target = dog ? Iso(4f + (float)rnd.NextDouble() * 5, 9.2f + (float)rnd.NextDouble() * 0.8f) : Iso(HOME.x, HOME.y); walkers[id] = w; }
            w.Job = d == null ? null : d.Hurt > 0 || d.Rest > 0 ? "nghi" : d.Job;
            float sw = dog ? 80 : 72, sh = dog ? 64 : 96;
            var el = new VisualElement { pickingMode = dog ? PickingMode.Ignore : PickingMode.Position }; el.style.position = Position.Absolute; el.style.width = sw; el.style.height = sh + 30;
            var spr = Pic(dog ? "sm_cho_0" : (female ? "sm_de_tu_nu_0" : "sm_de_tu_nam_0"), 0, 30, sw, sh); el.Add(spr);
            if (name != null)
            {
                bool selD = id == selDisc;
                var nl = UseBold(Lbl(name, 18, d != null && d.Loyal < TL.LOYAL_WARN ? RED : INK)); nl.pickingMode = PickingMode.Ignore; nl.style.position = Position.Absolute; nl.style.top = 0;
                nl.style.left = sw / 2; nl.style.translate = new Translate(Length.Percent(-50), 0); nl.style.whiteSpace = WhiteSpace.NoWrap; nl.style.backgroundColor = C(selD ? "#d8f0e4" : "#f4efe2", 0.85f); Radius(nl, 6);
                nl.style.paddingLeft = nl.style.paddingRight = 6; el.Add(nl);
                // Tâm nguyện: dấu chấm than vàng trên đầu
                if (d != null && d.Wish != null) { var wl = Plate("!", sw / 2, -30, 22, "#8a3a10", "#ffd860", 1f); wl.style.paddingLeft = wl.style.paddingRight = 9; el.Add(wl); }
                el.AddManipulator(new Clickable(() => Pick(() => { Unselect(); selDisc = id; })));
            }
            w.W = sw; w.H = sh; w.El = el; w.Sprite = spr; scene.Add(el); PlaceWalker(w);
        }

        /// <summary>Cư dân thứ i: cứ TL.AMBIENT_KID người thì một trẻ con (vẽ nhỏ, chạy nhanh); không chạm được để khỏi che ruộng; lời nói ở lớp nhãn</summary>
        void AddAmbient(double id, int i)
        {
            if (!walkers.TryGetValue(id, out var w))
            {
                bool kid = i % TL.AMBIENT_KID == TL.AMBIENT_KID - 1;
                w = new Walker { Id = id, Amb = true, Kid = kid, Female = i % 2 == 1, Zone = kid ? (i / TL.AMBIENT_KID % 2 == 0 ? 0 : 1) : AMB_ZONE[i % AMB_ZONE.Length] };
                w.Pos = w.Target = Stroll(w, false); w.Wait = (float)rnd.NextDouble() * 3; walkers[id] = w;
            }
            float k = w.Kid ? 0.66f : 1f, sw = 72 * k, sh = 96 * k;
            var el = new VisualElement { pickingMode = PickingMode.Ignore }; el.style.position = Position.Absolute; el.style.width = sw; el.style.height = sh + 30;
            var spr = Pic((w.Female ? "sm_de_tu_nu_" : "sm_de_tu_nam_") + w.Frame, 0, 30, sw, sh); spr.style.unityBackgroundImageTintColor = AMB_TINT[i % AMB_TINT.Length]; el.Add(spr);
            w.Bubble = Plate(w.Line ?? "", 0, 0, 18, INK, "#ffffff", 0.95f); w.Bubble.style.display = w.SayT > 0 ? DisplayStyle.Flex : DisplayStyle.None; labels.Add(w.Bubble);
            w.W = sw; w.H = sh; w.El = el; w.Sprite = spr; scene.Add(el); PlaceWalker(w);
        }

        /// <summary>Chỗ dạo kế tiếp: thường ở lại khu cũ, có lúc (move) sang một khu kề</summary>
        Vector2 Stroll(Walker w, bool move = true)
        {
            if (move && rnd.NextDouble() < 0.2) { var nb = AMB_NEXT[w.Zone]; w.Zone = nb[rnd.Next(nb.Length)]; }
            var arr = AMB_SPOTS[w.Zone]; var p = arr[rnd.Next(arr.Length)];
            return Iso(p.x + (float)(rnd.NextDouble() - 0.5) * 0.4f, p.y + (float)(rnd.NextDouble() - 0.5) * 0.4f);
        }

        void Speak(Walker w, string line, float secs)
        {
            w.Line = line; w.SayT = secs;
            if (w.Bubble != null) { w.Bubble.text = line; w.Bubble.style.display = DisplayStyle.Flex; }
        }
        void Hush(Walker w) { w.SayT = 0; if (w.Bubble != null) w.Bubble.style.display = DisplayStyle.None; }

        void EndTalk(Walker w)
        {
            var m = w.Mate; w.Mate = null; w.Lead = false; Hush(w); w.Target = Stroll(w); w.Wait = 0.5f;
            if (m != null && m.Mate == w) { m.Mate = null; Hush(m); m.Target = Stroll(m); m.Wait = 1f; }
        }

        /// <summary>
        /// Cư dân dạo từ chỗ này sang chỗ khác, đứng 1,5 tới 5 giây; người lớn có lúc rủ một người cùng khu đứng tán gẫu 5 tới 9 giây (người rủ nói,
        /// người kia đáp, thay phiên); trẻ con đuổi nhau trong khu, có lúc hét một câu
        /// </summary>
        void AmbStep(Walker w, float dt)
        {
            w.Hidden = false;
            if (w.SayT > 0 && (w.SayT -= dt) <= 0) Hush(w);
            var m = w.Mate;
            if (m != null && (m.Mate != w || !walkers.TryGetValue(m.Id, out var mm) || mm != m)) { w.Mate = m = null; w.Lead = false; Hush(w); }
            if (m != null)
            {
                if (!w.Lead) return;
                bool met = Vector2.Distance(w.Pos, w.Target) < 2 && Vector2.Distance(m.Pos, m.Target) < 2;
                // Người kia chưa tới thì vẫn trừ dần, để không đứng chờ mãi
                if ((w.TalkT -= met ? dt : dt * 0.3f) <= 0) { EndTalk(w); return; }
                if (met && (w.TurnT -= dt) <= 0)
                {
                    w.TurnT = 1.8f + (float)rnd.NextDouble() * 0.8f; w.Speak = !w.Speak;
                    if (w.Speak) { Speak(w, TL.AMBIENT_TALK[rnd.Next(TL.AMBIENT_TALK.Length)], w.TurnT - 0.2f); Hush(m); }
                    else { Speak(m, TL.AMBIENT_REPLY[rnd.Next(TL.AMBIENT_REPLY.Length)], w.TurnT - 0.2f); Hush(w); }
                }
                return;
            }
            if (Vector2.Distance(w.Pos, w.Target) >= 2 || (w.Wait -= dt) > 0) return;
            w.Wait = w.Kid ? 0.3f + (float)rnd.NextDouble() * 1.2f : 1.5f + (float)rnd.NextDouble() * 3.5f;
            Walker o = null; int seen = 0;
            foreach (var x in walkers.Values)
            {
                if (x == w || !x.Amb || x.El == null || x.Kid != w.Kid || x.Zone != w.Zone || x.Mate != null) continue;
                if (!w.Kid && Vector2.Distance(x.Pos, w.Pos) > 360) continue;
                if (rnd.Next(++seen) == 0) o = x;
            }
            if (o != null && w.Kid && rnd.NextDouble() < 0.6)
            {
                w.Target = o.Pos + new Vector2((float)(rnd.NextDouble() - 0.5) * 80, (float)(rnd.NextDouble() - 0.5) * 30);
                if (rnd.NextDouble() < 0.3) Speak(w, TL.AMBIENT_KID_TALK[rnd.Next(TL.AMBIENT_KID_TALK.Length)], 1.6f);
                return;
            }
            if (o != null && !w.Kid && rnd.NextDouble() < 0.4)
            {
                w.Mate = o; o.Mate = w; w.Lead = true; o.Lead = false; w.Speak = false; w.TurnT = 0.6f; w.TalkT = 5 + (float)rnd.NextDouble() * 4;
                w.Target = w.Pos; o.Target = w.Pos + new Vector2(o.Pos.x < w.Pos.x ? -56 : 56, 4);
                return;
            }
            w.Target = Stroll(w);
        }

        /// <summary>Linh thú đi trong rào: con non vẽ nhỏ hơn; trên đầu hiện sản vật chờ nhặt, chữ Đói khi máng cạn; chạm để xem, bán</summary>
        void AddBeast(TlBeast b)
        {
            var bd = TL.Beast(b.Kind); bool ga = b.Kind == "linh_ke", young = b.Age < bd.Grow;
            if (!walkers.TryGetValue(b.Id, out var w)) { w = new Walker { Id = b.Id, Beast = b.Kind }; w.Pos = w.Target = BeastSpot(); walkers[b.Id] = w; }
            float k = young ? 0.8f : 1.25f, sw = (ga ? 64 : 96) * k, sh = (ga ? 56 : 92) * k;
            var el = new VisualElement { pickingMode = PickingMode.Position }; el.style.position = Position.Absolute; el.style.width = sw; el.style.height = sh + 30;
            var spr = Pic((ga ? "sm_ga_" : "sm_huou_") + w.Frame, 0, 30, sw, sh); el.Add(spr);
            if (b.Ready > 0)
            {
                var ic = Pic("sv_" + bd.Good, sw / 2 - 26, -14, 52, 52); el.Add(ic);
                if (b.Ready > 1) { var n = UseBold(Lbl("×" + Fmt.Num(b.Ready), 22, "#fff3d6")); n.pickingMode = PickingMode.Ignore; n.style.position = Position.Absolute; n.style.left = sw / 2 + 20; n.style.top = 0; n.style.unityTextOutlineColor = Color.black; n.style.unityTextOutlineWidth = 0.25f; el.Add(n); }
            }
            else if (b.Hungry > 0) { var hl = Plate("Đói", sw / 2, 0, 16, RED); el.Add(hl); }
            if (b.Id == selBeast)
            {
                var ring = new VisualElement { pickingMode = PickingMode.Ignore }; ring.style.position = Position.Absolute; ring.style.left = -6; ring.style.width = sw + 12; ring.style.top = sh + 30 - 16; ring.style.height = 22;
                Radius(ring, 12); ring.style.borderLeftWidth = ring.style.borderRightWidth = ring.style.borderTopWidth = ring.style.borderBottomWidth = 3;
                ring.style.borderLeftColor = ring.style.borderRightColor = ring.style.borderTopColor = ring.style.borderBottomColor = C(JADE); el.Insert(0, ring);
            }
            var id = b.Id; el.AddManipulator(new Clickable(() => Pick(() => { Unselect(); selBeast = id; })));
            w.W = sw; w.H = sh; w.El = el; w.Sprite = spr; scene.Add(el); PlaceWalker(w);
        }

        /// <summary>Chỗ đứng ngẫu nhiên trong Linh thú viên, lùi khỏi rào nửa ô</summary>
        Vector2 BeastSpot() => Iso(PEN.xMin + 0.7f + (float)rnd.NextDouble() * (PEN.width - 1.2f), PEN.yMin + 0.9f + (float)rnd.NextDouble() * (PEN.height - 1.4f));

        /// <summary>Linh thú viên: vùng chạm hình thoi theo rào, máng ăn (có cỏ hay trống), đống Linh Phì chờ nhặt, nhãn số con và máng</summary>
        void PenSprites(Game g, TlState t)
        {
            var zone = new IsoZone(Iso(PEN.xMin, PEN.yMin), Iso(PEN.xMax, PEN.yMin), Iso(PEN.xMax, PEN.yMax), Iso(PEN.xMin, PEN.yMax));
            zone.AddManipulator(new Clickable(() => Pick(() => { Unselect(); selZone = "pen"; }))); SortY(zone, -1); scene.Add(zone);
            var tp = Iso(TROUGH.x, TROUGH.y);
            var tr = Pic(t.Trough > 0 ? "sm_mang_1" : "sm_mang_0", tp.x - 70, tp.y - 80, 140, 90, true);
            tr.AddManipulator(new Clickable(() => Pick(() => { Unselect(); selZone = "pen"; }))); SortY(tr, tp.y); scene.Add(tr);
            if (t.Dung > 0)
            {
                var dp = Iso(DUNG.x, DUNG.y); var dg = Pic("sv_linh_phi", dp.x - 28, dp.y - 50, 56, 56); SortY(dg, dp.y); scene.Add(dg);
                labels.Add(Plate("×" + Fmt.Num(t.Dung), dp.x + 26, dp.y - 50, 16));
            }
            var lv = TL.Realm(t.Lvl); double eat = g.TlEatPerDay();
            bool warn = t.Beasts.Exists(b => b.Hungry > 0) || t.Beasts.Count > 0 && t.Trough < eat;
            var lp = Iso(PEN.xMax, PEN.yMax);
            labels.Add(Plate($"Linh thú viên · {t.Beasts.Count}/{lv.Beasts} con · máng {Fmt.Num(t.Trough)}/{Fmt.Num(TL.TROUGH_MAX)}", lp.x + 70, lp.y + 6, 20, warn ? RED : INK, selZone == "pen" ? "#d8f0e4" : "#f4efe2"));
        }

        /// <summary>Bảng ủy thác ở góc sân bên trái: chạm để xem đơn</summary>
        void BoardSprite(TlState t)
        {
            var p = Iso(BOARD.x, BOARD.y);
            var el = Pic("sm_bang", p.x - 85, p.y - 176, 170, 190, true);
            el.AddManipulator(new Clickable(() => Pick(() => { Unselect(); selZone = "board"; }))); SortY(el, p.y); scene.Add(el);
            labels.Add(Plate($"Bảng ủy thác · {t.Orders.Count} đơn", p.x, p.y + 10, 20, INK, selZone == "board" ? "#d8f0e4" : "#f4efe2"));
        }

        /// <summary>Mỏ linh khoáng: đống đá màu theo loại khoáng đã mở (chưa mở thì xám); chạm để xem mỏ, vào Khí Phường</summary>
        void MineSprite(TlState t)
        {
            var p = Iso(MINE.x, MINE.y); bool open = t.Lvl >= TL.MINE_LVL;
            var el = new VisualElement { pickingMode = PickingMode.Position }; el.style.position = Position.Absolute; el.style.left = p.x - 90; el.style.top = p.y - 80; el.style.width = 180; el.style.height = 96;
            float[,] rocks = { { 20, 40, 70, 50 }, { 70, 20, 80, 70 }, { 120, 46, 50, 44 }, { 40, 60, 60, 34 } };
            var cols = new List<string>(); foreach (var o in TL.ORES) if (o.MinLvl <= t.Lvl) cols.Add(ORE_COL[o.Id]);
            for (int i = 0; i < rocks.GetLength(0); i++)
            {
                var r = new VisualElement { pickingMode = PickingMode.Ignore }; r.style.position = Position.Absolute;
                r.style.left = rocks[i, 0]; r.style.top = rocks[i, 1]; r.style.width = rocks[i, 2]; r.style.height = rocks[i, 3]; Radius(r, 18);
                r.style.backgroundColor = C(!open ? "#8a8578" : i == 1 || cols.Count == 0 ? "#6b6355" : cols[i % cols.Count], open ? 1f : 0.7f);
                r.style.borderBottomWidth = 4; r.style.borderBottomColor = C("#3a352c", 0.6f); el.Add(r);
            }
            el.AddManipulator(new Clickable(() => Pick(() => { Unselect(); selZone = "mine"; }))); SortY(el, p.y); scene.Add(el);
            int miners = t.Disciples.FindAll(d => d.Job == "khai").Count;
            labels.Add(Plate(open ? $"Mỏ linh khoáng · {miners} người" : $"Mỏ linh khoáng · mở ở {TL.REALMS[TL.RealmIdx(TL.MINE_LVL)].Name}", p.x, p.y + 14, 20, open ? INK : INKD, selZone == "mine" ? "#d8f0e4" : "#f4efe2"));
        }

        void MineSheet(Game g, TlState t)
        {
            if (t.Lvl < TL.MINE_LVL) { sheetBody.Add(Txt($"Mỏ linh khoáng và Khí Phường mở khi Lõi tới {TL.CoreName(TL.MINE_LVL)}.", 15, INK, true)); return; }
            int miners = t.Disciples.FindAll(d => d.Job == "khai").Count;
            sheetBody.Add(Txt($"Mỏ linh khoáng · {miners} linh dân khai khoáng", 15, INK, true));
            var parts = new List<string>(); foreach (var o in TL.ORES) parts.Add(o.MinLvl <= t.Lvl ? $"{o.Name} {Fmt.Num(t.Store[TL.OreKey(o.Id)])}" : $"{o.Name} mở ở {TL.REALMS[TL.RealmIdx(o.MinLvl)].Name}");
            sheetBody.Add(Txt("Trong kho: " + string.Join(" · ", parts) + $" · da lông {Fmt.Num(t.Store[TL.GoodKey("linh_vu")] + t.Store[TL.GoodKey("loc_bi")])}", 14, INK));
            sheetBody.Add(Txt($"Giao việc Khai khoáng cho linh dân: mỗi {TL.MINE_DAYS} ngày đào {TL.MINE_MIN} tới {TL.MINE_MAX} khoáng, thể lực càng cao càng nhiều, có lúc bị thương. Linh thú ra sản vật có lúc kèm da lông.", 13, INKD));
            var r = Row(true); r.Add(UiArt.Gold("Vào Khí Phường", () => Pick(() => { room = "khi"; Unselect(); }), 36, 13 + FS)); sheetBody.Add(r);
        }

        /// <summary>Khách hư không đứng bày hàng gần cổng khi đang ghé: chạm để mua bán</summary>
        void MerchantSprite(TlState t)
        {
            if (t.Merchant == null) return;
            var p = Iso(MERCHANT.x, MERCHANT.y);
            var el = Pic("sm_thuong_nhan", p.x - 70, p.y - 136, 170, 150, true);
            el.AddManipulator(new Clickable(() => Pick(() => { Unselect(); selZone = "merchant"; }))); SortY(el, p.y); scene.Add(el);
            labels.Add(Plate($"Khách hư không · {Fmt.Num(Math.Max(1, t.Merchant.Until - t.Day))} ngày", p.x + 16, p.y + 12, 20, "#6a3a10", selZone == "merchant" ? "#d8f0e4" : "#fff1d0"));
        }

        void PlaceWalker(Walker w)
        {
            if (w.El == null) return;
            w.El.style.left = w.Pos.x - w.W / 2; w.El.style.top = w.Pos.y - w.H - 30 + 6; SortY(w.El, w.Pos.y);
            w.El.style.display = w.Hidden ? DisplayStyle.None : DisplayStyle.Flex;
            if (w.Bubble != null && w.SayT > 0) { w.Bubble.style.left = w.Pos.x; w.Bubble.style.top = w.Pos.y - w.H - 30; }
        }

        /// <summary>Chỗ đứng theo việc: trồng trọt ở ô mình chăm, phụ luyện trước đan phòng, canh gác ở cổng, nghỉ hay bị thương quanh linh dân cư; chó quanh ruộng</summary>
        Vector2 Spot(TlState t, Walker w)
        {
            float j() => (float)(rnd.NextDouble() - 0.5);
            if (w.Dog) return rnd.NextDouble() < 0.5 ? Iso(3.5f + (float)rnd.NextDouble() * 6, 9.0f + (float)rnd.NextDouble() * 1.2f) : Iso(3.5f + (float)rnd.NextDouble() * 2.5f, 10.6f + (float)rnd.NextDouble() * 1.2f);
            if (w.Beast != null) return BeastSpot();
            switch (w.Job)
            {
                case "trong":
                    {
                        int k = 0; foreach (var x in t.Disciples) { if (x.Id == w.Id) break; if (x.Job == "trong" && x.Hurt <= 0 && x.Rest <= 0) k++; }
                        int from = k * TL.FARM_PLOTS, n = Math.Max(0, Math.Min(TL.FARM_PLOTS, t.Plots.Count - from));
                        if (n == 0) return Iso(6f + j(), 9.4f + j() * 0.4f);
                        var o = PlotAt(from + rnd.Next(n)); return new Vector2(o.x + j() * 40, o.y + 36);
                    }
                case "phu": return Iso(HELP.x + j() * 0.6f, HELP.y + j() * 0.6f);
                case "nuoi": return rnd.NextDouble() < 0.5 ? Iso(TROUGH.x + 0.5f + j() * 0.6f, TROUGH.y + 0.6f + j() * 0.6f) : BeastSpot();
                case "gac": return Iso(GUARD.x + j() * 0.4f, GUARD.y + j() * 0.4f);
                case "khai": return Iso(MINE.x + 0.6f + j() * 0.6f, MINE.y + 0.9f + j() * 0.3f);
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
                else if (w.Amb) AmbStep(w, dt);
                else
                {
                    w.Hidden = false;
                    if (Vector2.Distance(w.Pos, w.Target) < 2) { if ((w.Wait -= dt) <= 0) { w.Target = Spot(t, w); w.Wait = 1 + (float)rnd.NextDouble() * 3; } }
                }
                var to = w.Target - w.Pos; float dist = to.magnitude, sp = w.Dog ? 110 : w.Beast == "linh_ke" ? 45 : w.Beast != null ? 55 : w.Amb ? (w.Kid ? 125 : 55) : 80;
                bool moving = dist > 2;
                if (moving) w.Pos += to / dist * Mathf.Min(dist, sp * dt);
                if (moving && (w.Step += dt) > 0.22f)
                {
                    w.Step = 0; w.Frame ^= 1;
                    string art = w.Dog ? "sm_cho_" : w.Beast == "linh_ke" ? "sm_ga_" : w.Beast != null ? "sm_huou_" : w.Female ? "sm_de_tu_nu_" : "sm_de_tu_nam_";
                    w.Sprite.style.backgroundImage = new StyleBackground(TheLucArt.Tex(art + w.Frame));
                }
                if ((w.Dog || w.Beast != null) && moving) w.Sprite.style.scale = new Scale(new Vector3(to.x < 0 ? -1 : 1, 1, 1));
                PlaceWalker(w);
            }
            if ((sortT += dt) > 0.25f) { sortT = 0; SortScene(); }
        }

        void SheetSonMon(Game g, TlState t)
        {
            var p = t.Plots.Find(x => x.Id == selPlot);
            var d = t.Disciples.Find(x => x.Id == selDisc);
            var b = t.Beasts.Find(x => x.Id == selBeast);
            if (p != null) PlotSheet(g, t, p);
            else if (d != null) DiscSheet(g, t, d);
            else if (b != null) BeastSheet(g, t, b);
            else if (selZone == "pen") PenSheet(g, t);
            else if (selZone == "board") BoardSheet(g, t);
            else if (selZone == "merchant" && t.Merchant != null) MerchantSheet(g, t);
            else if (selZone == "mine") MineSheet(g, t);
            else
            {
                var wd = TL.Weather(t.Weather);
                sheetBody.Add(Txt($"Hôm nay {wd.Name.ToLowerInvariant()}: {wd.Desc.ToLowerInvariant()}." + (t.Merchant != null ? " Khách hư không đang ghé gần cổng." : ""), 14, WeatherCol(wd.Id), true));
                sheetBody.Add(Txt("Chạm ô ruộng để gieo, chữa, bón phì, thu hoạch; chạm Linh thú viên để nuôi linh thú; chạm bảng ủy thác để nhận đơn; chạm mỏ linh khoáng để vào Khí Phường; chạm linh dân để giao việc; chạm Đan phòng, Kho, Linh dân cư, Điện Lõi để vào trong.", 14, INKD));
            }
        }

        void PlotSheet(Game g, TlState t, TlPlot p)
        {
            int idx = t.Plots.IndexOf(p); var c = TL.Crop(p.Crop); var id = p.Id;
            string head = c == null ? $"Ô {idx + 1} · trống" : $"Ô {idx + 1} · {c.Name} · tuổi {Fmt.Num(p.Age)} ngày (chín ở {c.Ripe}) · bậc {TL.GRADES[TL.GradeOf(p.Age, c.Ripe)].Name}"
                + (p.State == "sick" ? $" · sâu bệnh {Fmt.Num(p.Sick)}/{TL.PEST_DIE} ngày, quá thì cây chết" : "") + (p.Stolen ? " · đã bị trộm" : "") + (p.Fert > 0 ? $" · Linh Phì còn {Fmt.Num(p.Fert)} ngày" : "");
            sheetBody.Add(Txt(head, 15, INK, true));
            var r = Row(true);
            if (p.State == "empty")
                foreach (var cd in TL.CROPS)
                {
                    if (cd.MinLvl > t.Lvl) continue;
                    var cid = cd.Id; double seeds = g.TlCount(TL.SeedKey(cid));
                    r.Add(Btn(seeds >= 1 ? $"Gieo {cd.Name} (còn {Fmt.Num(seeds)} hạt)" : $"Gieo {cd.Name} ({Fmt.Num(cd.Seed)} nguyên khí)", () => Do(() => g.TlSow(id, cid)), "#2d3a22", 13));
                }
            if (p.State == "sick") r.Add(Btn("Chữa sâu bệnh", () => Do(() => g.TlCure(id)), "#2d3a22", 13));
            if (p.State == "ripe") r.Add(Btn($"Thu hoạch ({Fmt.Num(p.Stolen ? TL.AfterTheft(c.Yield) : c.Yield)} {c.Name})", () => Do(() => g.TlHarvest(id)), "#2d3a22", 13));
            if ((p.State == "grow" || p.State == "ripe") && p.Fert <= 0) r.Add(Btn($"Bón Linh Phì (kho còn {Fmt.Num(g.TlCount(TL.GoodKey(TL.FERT)))})", () => Do(() => g.TlFertilize(id), $"Đã bón: {TL.FERT_DAYS} ngày tới cây lớn gấp đôi."), "#3a3014", 13));
            if (p.State == "grow" || p.State == "sick") r.Add(Confirm("nho" + id, "Nhổ bỏ", "Bấm lần nữa: nhổ cây, không nhận gì", () => g.TlHarvest(id, true)));
            sheetBody.Add(r);
            var o = Row(true); o.Add(Txt("Linh dân gieo lại:", 13, INKD));
            o.Add(Btn("Không", () => Do(() => g.TlSetOrder(id, null, (int)p.OrderGrade)), p.OrderCrop == null ? JADE : "#2a221a", 12));
            foreach (var cd in TL.CROPS) { if (cd.MinLvl > t.Lvl) continue; var cid = cd.Id; o.Add(Btn(cd.Name, () => Do(() => g.TlSetOrder(id, cid, (int)p.OrderGrade)), p.OrderCrop == cid ? JADE : "#2a221a", 12)); }
            sheetBody.Add(o);
            var q = Row(true); q.Add(Txt("Thu khi đạt bậc:", 13, INKD));
            for (int k = 0; k < TL.GRADES.Length; k++) { int kk = k; q.Add(Btn(TL.GRADES[k].Name, () => Do(() => g.TlSetOrder(id, p.OrderCrop, kk)), p.OrderGrade == k ? JADE : "#2a221a", 12)); }
            q.Add(Txt("· tự bón Linh Phì:", 13, INKD));
            q.Add(Btn(p.OrderFert ? "Bật" : "Tắt", () => Do(() => g.TlSetOrderFert(id, !p.OrderFert)), p.OrderFert ? JADE : "#2a221a", 12));
            sheetBody.Add(q);
        }

        void PenSheet(Game g, TlState t)
        {
            var lv = TL.Realm(t.Lvl); double eat = g.TlEatPerDay(), food = 0;
            for (int k = 0; k < TL.GRADES.Length; k++) food += g.TlCount(TL.HerbKey(TL.FOOD, k));
            string left = eat > 0 ? $", đủ {Fmt.Num(Math.Floor(t.Trough / eat))} ngày" : "";
            sheetBody.Add(Txt($"Linh thú viên · {t.Beasts.Count}/{lv.Beasts} con · máng {Fmt.Num(t.Trough)}/{Fmt.Num(TL.TROUGH_MAX)} khẩu phần (ăn {Fmt.Num(eat)} mỗi ngày{left}) · Linh Phì chờ nhặt {Fmt.Num(t.Dung)}", 15, INK, true));
            var r = Row(true);
            r.Add(Btn($"Đổ đầy máng (kho có {Fmt.Num(food)} {TL.Crop(TL.FOOD).Name})", () => Do(() => g.TlFillTrough(), "Đã đổ máng."), "#2d3a22", 13));
            double ready = t.Dung; foreach (var b in t.Beasts) ready += b.Ready;
            r.Add(Btn($"Nhặt sản vật ({Fmt.Num(ready)})", () => Do(() => g.TlCollect(), "Đã nhặt về kho."), "#2d3a22", 13));
            sheetBody.Add(r);
            foreach (var bd in TL.BEASTS)
            {
                int n = t.Beasts.FindAll(x => x.Kind == bd.Id).Count; var gd = TL.Good(bd.Good); var bid = bd.Id;
                var br = Row(true);
                var why = g.TlBuyBeastWhy(bd.Id);
                var b = Btn($"Mua {bd.Name} non ({Fmt.Num(bd.Price)} nguyên khí)", () => Do(() => g.TlBuyBeast(bid), $"Đã mua một con {bd.Name} non."), "#3a2a1a", 13);
                if (why != null) b.style.opacity = 0.55f; br.Add(b);
                br.Add(Txt($"đang nuôi {n} · lớn sau {bd.Grow} ngày, ăn {bd.Eat} {TL.Crop(TL.FOOD).Name} mỗi ngày, {bd.Every} ngày một {gd.Name}, {bd.Dung} ngày một Linh Phì", 13, INKD));
                sheetBody.Add(br);
            }
            sheetBody.Add(Txt($"Không ai chăn nuôi thì tự đổ máng; đói {TL.HUNGER_LEAVE + 1} ngày liền thì linh thú bỏ chuồng. Mỗi con giữ tối đa {TL.READY_MAX} sản vật chưa nhặt. Giao việc Chăn nuôi cho một linh dân để đổ máng, nhặt hằng ngày.", 12, INKD));
        }

        void BeastSheet(Game g, TlState t, TlBeast b)
        {
            var bd = TL.Beast(b.Kind); var gd = TL.Good(bd.Good); bool young = b.Age < bd.Grow;
            string st = young ? $"non, {Fmt.Num(b.Age)}/{bd.Grow} ngày ăn no nữa thì trưởng thành" : b.Ready >= TL.READY_MAX ? $"đầy {TL.READY_MAX} {gd.Name}, nhặt mới ra tiếp" : $"trưởng thành, {Fmt.Num(Math.Max(1, bd.Every - b.Prog))} ngày ăn no nữa ra một {gd.Name}";
            sheetBody.Add(Txt($"{bd.Name} · {st}" + (b.Ready > 0 ? $" · chờ nhặt {Fmt.Num(b.Ready)}" : "") + (b.Hungry > 0 ? $" · đói {Fmt.Num(b.Hungry)} ngày, quá {TL.HUNGER_LEAVE} ngày thì bỏ chuồng" : ""), 15, b.Hungry > 0 ? RED : INK, true));
            var r = Row(true);
            if (b.Ready > 0 || t.Dung > 0) r.Add(Btn("Nhặt sản vật", () => Do(() => g.TlCollect(), "Đã nhặt về kho."), "#2d3a22", 13));
            r.Add(Btn("Đổ đầy máng", () => Do(() => g.TlFillTrough(), "Đã đổ máng."), "#2d3a22", 13));
            double price = g.TlBeastPrice(b); var id = b.Id;
            r.Add(Confirm("ban" + id, price > 0 ? $"Bán ({Fmt.Num(price)} nguyên khí)" : "Thả đi", price > 0 ? $"Bấm lần nữa: bán {bd.Name}" : $"Bấm lần nữa: thả {bd.Name} non đi", () => g.TlSellBeast(id)));
            sheetBody.Add(r);
            sheetBody.Add(Txt(gd.Rate > 0 || gd.Pts > 0 ? $"{gd.Name} làm dẫn dược khi khai lò: " + (gd.Rate > 0 ? $"+{Fmt.Num(gd.Rate)}% tỷ lệ thành, " : "") + $"+{Fmt.Num(gd.Pts)} điểm phẩm; hoặc bán {Fmt.Num(gd.Price)} nguyên khí, giao ủy thác." : "", 12, INKD));
        }

        void BoardSheet(Game g, TlState t)
        {
            sheetBody.Add(Txt($"Bảng ủy thác · {t.Orders.Count}/{TL.ORDER_SLOTS} đơn" + (t.Orders.Count < TL.ORDER_SLOTS ? $" · đơn mới sau {Fmt.Num(Math.Max(1, t.OrderNext - t.Day))} ngày" : ""), 15, INK, true));
            if (t.Orders.Count == 0) sheetBody.Add(Txt("Chưa có đơn nào.", 14, INKD));
            foreach (var o in t.Orders)
            {
                var parts = new List<string>();
                foreach (var l in o.Lines) parts.Add($"{TL.OrderItemName(l.Kind, l.Item, (int)l.Min)} ×{Fmt.Num(l.N)} (có {Fmt.Num(g.TlLineHave(l))})");
                double days = o.Due - t.Day;
                sheetBody.Add(Txt($"{o.From} · còn {Fmt.Num(days)} ngày", 14, days <= 2 ? RED : "#8a5a10", true));
                var r = Row(true);
                r.Add(Txt(string.Join(", ", parts) + $" · thưởng {Fmt.Num(o.Lt)} nguyên khí, bản nguyên +{Fmt.Num(o.Uy)}", 13, INK));
                var id = o.Id; var why = g.TlOrderWhy(id);
                var give = Btn("Giao hàng", () => Do(() => g.TlOrderDo(id), $"Đã giao: +{Fmt.Num(o.Lt)} nguyên khí, +{Fmt.Num(o.Uy)} bản nguyên."), why == null ? JADE : "#2a221a", 13);
                if (why != null) give.style.opacity = 0.5f; r.Add(give);
                r.Add(Confirm("tu" + id, "Từ chối", "Bấm lần nữa: bỏ đơn", () => g.TlOrderDecline(id)));
                sheetBody.Add(r);
            }
            sheetBody.Add(Txt($"Còn chỗ thì {TL.ORDER_GAP} ngày có một đơn mới (giao xong hay từ chối cũng chờ). Đơn chỉ đòi thứ Tiểu Thế Giới làm ra được; bậc, phẩm cao hơn mức đòi vẫn nhận, lấy bậc thấp trước.", 12, INKD));
        }

        void MerchantSheet(Game g, TlState t)
        {
            var m = t.Merchant;
            sheetBody.Add(Txt($"Khách hư không · còn ở {Fmt.Num(Math.Max(1, m.Until - t.Day))} ngày · hàng rẻ hơn giá thường, thu mua giá cao", 15, INK, true));
            for (int i = 0; i < m.Offers.Count; i++)
            {
                var o = m.Offers[i]; int ii = i; var r = Row(true);
                string name = Game.TlOfferName(o);
                if (o.Kind == "buy")
                {
                    var key = o.Item; double have = 0;
                    var line = new TlOrderLine { Kind = TL.Crop(o.Item) != null ? "herb" : "pill", Item = o.Item, Min = o.Min, N = 1 }; have = g.TlLineHave(line);
                    r.Add(Txt($"{name} · {Fmt.Num(o.Price)} nguyên khí một · còn thu {Fmt.Num(o.N)} · kho có {Fmt.Num(have)}", 14, INK));
                    var b1 = Btn($"Bán 1", () => Do(() => g.TlMerchantDeal(ii, 1)), "#3a2a1a", 13); if (g.TlMerchantWhy(ii, 1) != null) b1.style.opacity = 0.5f; r.Add(b1);
                    double all = Math.Min(o.N, have);
                    if (all > 1) r.Add(Btn($"Bán {Fmt.Num(all)} ({Fmt.Num(all * o.Price)})", () => Do(() => g.TlMerchantDeal(ii, all)), "#3a2a1a", 13));
                }
                else
                {
                    r.Add(Txt($"{name} · {Fmt.Num(o.Price)} nguyên khí" + (o.Kind == "seed" ? " một hạt" : "") + $" · còn {Fmt.Num(o.N)}", 14, o.N > 0 ? INK : INKD));
                    var b1 = Btn("Mua", () => Do(() => g.TlMerchantDeal(ii, 1), $"Đã mua {name}."), "#2d3a22", 13); if (g.TlMerchantWhy(ii, 1) != null) b1.style.opacity = 0.5f; r.Add(b1);
                    if (o.Kind == "seed" && o.N > 1) { double n = o.N; r.Add(Btn($"Mua hết ({Fmt.Num(n * o.Price)})", () => Do(() => g.TlMerchantDeal(ii, n)), "#2d3a22", 13)); }
                }
                sheetBody.Add(r);
            }
            sheetBody.Add(Txt($"Khách hư không ghé {TL.MERCHANT_STAY} ngày rồi đi, khoảng {TL.MERCHANT_GAP_MIN} tới {TL.MERCHANT_GAP_MAX} ngày sau mới quay lại.", 12, INKD));
        }

        Button Confirm(string key, string text, string again, Func<string> fn, string bg = "#5a2a1a")
        {
            bool armed = confirm == key;
            return Btn(armed ? again : text, armed ? (Action)(() => { confirm = null; Do(fn); }) : () => { confirm = key; shownRev = -1; }, armed ? "#8a2a1a" : bg, 13);
        }

        void DiscSheet(Game g, TlState t, TlDisciple d)
        {
            var job = TL.Job(d.Job);
            string st = d.Hurt > 0 ? $"bị thương, nghỉ thêm {Fmt.Num(d.Hurt)} ngày" : d.Rest > 0 ? $"nghỉ phép thêm {Fmt.Num(d.Rest)} ngày" : $"đang {job.Name.ToLowerInvariant()}";
            if (d.Job == "trong" && d.Hurt <= 0 && d.Rest <= 0)
            {
                int k = 0; foreach (var x in t.Disciples) { if (x == d) break; if (x.Job == "trong" && x.Hurt <= 0 && x.Rest <= 0) k++; }
                int a = k * TL.FARM_PLOTS + 1, b = Math.Min(t.Plots.Count, (k + 1) * TL.FARM_PLOTS);
                st += a <= b ? $" ô {a} tới {b}" : " (không còn ô để chăm)";
            }
            if (d.NextJob != null) st += $"; từ ngày sau {TL.Job(d.NextJob).Name.ToLowerInvariant()}";
            sheetBody.Add(Txt($"{d.Name} · linh căn {Fmt.Num(d.Root)} · ngộ tính {Fmt.Num(d.Wit)} · thể lực {Fmt.Num(d.Body)} · tiềm năng {Fmt.Num(d.Pot)} · trung thành {Fmt.Num(d.Loyal)}/{Fmt.Num(TL.LOYAL_MAX)}" + (d.Loyal < TL.LOYAL_WARN ? " (sắp bỏ đi!)" : ""), 15, d.Loyal < TL.LOYAL_WARN ? RED : INK, true));
            var stat = TL.JobStat(d.Job);
            if (stat != null)
            {
                double v = Game.TlStat(d, stat);
                st += v >= d.Pot ? $"; {TL.StatName(stat)} đã chạm tiềm năng" : $"; tay nghề {TL.StatName(stat)} {Fmt.Num(d.Exp)}/{Fmt.Num(TL.PracticeNeed(v))} điểm luyện" + (stat == "wit" ? " (chỉ ngày lò đang luyện)" : "");
            }
            sheetBody.Add(Txt("Hiện " + st + ". Đổi việc thì điểm luyện về 0.", 13, INKD));
            if (d.Wish != null)
            {
                var wr = Row(true); var id0 = d.Id;
                wr.Add(Txt($"Tâm nguyện: {Game.TlWishText(d)} (còn {Fmt.Num(Math.Max(0, d.WishDue - t.Day))} ngày)", 14, "#8a3a10", true));
                var ok = Btn($"Đáp ứng (+{Fmt.Num(TL.WISH_LOYAL)} trung thành)", () => Do(() => g.TlWishDo(id0), $"{d.Name} toại nguyện."), JADE, 13);
                if (g.TlWishWhy(id0) != null) ok.style.opacity = 0.5f; wr.Add(ok);
                wr.Add(Btn($"Từ chối (−{Fmt.Num(TL.WISH_DECLINE)})", () => Do(() => g.TlWishDecline(id0)), "#5a2a1a", 13));
                sheetBody.Add(wr);
            }
            var jr = Row(true);
            foreach (var j in TL.JOBS) { var jid = j.Id; bool cur = (d.NextJob ?? d.Job) == jid; jr.Add(Btn(j.Name, () => Do(() => g.TlSetJob(d.Id, jid)), cur ? JADE : "#2a221a", 12)); }
            sheetBody.Add(jr);
            sheetBody.Add(Txt(TL.Job(d.NextJob ?? d.Job).Desc + ".", 12, INKD));
            var gr = Row(true);
            foreach (var r in TL.RECIPES)
            {
                string key = null; for (int q = 0; q < TL.QUALS.Length && key == null; q++) if (g.TlCount(TL.PillKey(r.Id, q)) >= 1) key = TL.PillKey(r.Id, q);
                if (key == null) continue;
                var k2 = key; var more = g.TlGiftMore(d, r.Id, TL.Split(key).lvl, false);
                gr.Add(Btn($"Thưởng {r.Name} (+{Fmt.Num(r.Gift)} trung thành{more})", () => Do(() => g.TlGift(d.Id, k2)), "#3a3014", 12));
            }
            gr.Add(Confirm("roi" + d.Id, "Cho rời đi", $"Bấm lần nữa: {d.Name} rời Tiểu Thế Giới", () => g.TlDismiss(d.Id)));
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
            // Linh dân phụ luyện đứng cạnh lò
            var helper = t.Disciples.Find(d => d.Job == "phu" && d.Hurt <= 0 && d.Rest <= 0);
            if (helper != null) { world.Add(Pic(helper.Female ? "sm_de_tu_nu_0" : "sm_de_tu_nam_0", fx - 260, WH - 480, 216, 288)); world.Add(Plate(helper.Name, fx - 152, WH - 520, 30)); }
            world.Add(Plate(on ? $"Đang luyện {TL.Recipe(t.Brew.Recipe).Name} · {TL.Fire(t.Brew.Fire).Name}" + (t.Brew.Extra != null ? $" · dẫn dược {TL.Good(t.Brew.Extra).Name}" : "") + $" · còn {Fmt.Num(t.Brew.Days)} ngày" : "Lò đang trống", WW / 2, 40, 40, on ? "#8a3a10" : INK));
            world.Add(Plate($"Nghề luyện đan cấp {Fmt.Num(t.Craft)} ({Fmt.Num(t.CraftExp)}/{Fmt.Num(TL.EXP_NEED * t.Craft)}) · lò cấp {Fmt.Num(t.Furnace)} (+{Fmt.Num(TL.FURNACES[(int)t.Furnace - 1].Bonus)}%)", WW / 2, 120, 30));
            if (on)
            {
                sheetBody.Add(Txt($"Kết quả đã định lúc khai lò; xong sau {Fmt.Num(t.Brew.Days)} ngày. Hủy mẻ thì mất nguyên liệu, không có kinh nghiệm.", 14, INKD));
                var hr = Row(true); hr.Add(Confirm("huy_me", $"Hủy mẻ {TL.Recipe(t.Brew.Recipe).Name}", "Bấm lần nữa: hủy mẻ, mất nguyên liệu", () => g.TlBrewCancel())); sheetBody.Add(hr);
                return;
            }
            var rr = Row(true); rr.Add(Txt("Đan phương:", 13, INKD));
            double soon = double.MaxValue; foreach (var r in TL.RECIPES) if (r.MinLvl > t.Lvl) soon = Math.Min(soon, r.MinLvl);
            var later = new List<string>();
            foreach (var r in TL.RECIPES)
            {
                var rid = r.Id;
                if (r.MinLvl > t.Lvl) { if (r.MinLvl == soon) later.Add(r.Name); continue; }
                if (t.Recipes.Contains(rid)) rr.Add(Btn($"{r.Name} (cấp {r.Tier})", () => Pick(() => recipe = rid), recipe == rid ? JADE : "#2a221a", 13));
                else rr.Add(Btn($"Học {r.Name} ({Fmt.Num(r.Buy)} nguyên khí)", () => Do(() => g.TlBuyRecipe(rid), $"Đã học đan phương {r.Name}."), "#3a2a1a", 13));
            }
            sheetBody.Add(rr);
            if (later.Count > 0) sheetBody.Add(Txt($"Mở khi Lõi tới {TL.CoreName(soon)}: {string.Join(", ", later)}.", 13, INKD));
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
            var xr = Row(true); xr.Add(Txt("Dẫn dược:", 13, INKD));
            xr.Add(Btn("Không", () => Pick(() => extra = null), extra == null ? JADE : "#2a221a", 12));
            foreach (var gd in TL.GOODS)
            {
                if (gd.Rate <= 0 && gd.Pts <= 0) continue;
                var gid = gd.Id; double have = g.TlCount(TL.GoodKey(gid));
                xr.Add(Btn($"{gd.Name} (" + (gd.Rate > 0 ? $"+{Fmt.Num(gd.Rate)}%, " : "") + $"+{Fmt.Num(gd.Pts)} điểm phẩm, có {Fmt.Num(have)})", () => Pick(() => extra = gid), extra == gid ? JADE : "#2a221a", 12));
            }
            sheetBody.Add(xr);
            var (rate, qs) = g.TlOdds(recipe, grade, fire, extra);
            var odds = new List<string>(); for (int k = 0; k < qs.Length; k++) odds.Add($"{TL.QUALS[k].Name} {Math.Round(qs[k] * 100)}%");
            if (rd.Rare > 0) sheetBody.Add(Txt($"{rd.Name} chỉ thành khi mẻ đạt Cực phẩm, rồi còn {TL.Pct(rd.Rare)} nữa. Tỷ lệ thành lúc này {TL.Pct(rate / 100)}.", 14, "#8a5a10", true));
            else sheetBody.Add(Txt($"Tỷ lệ thành {Fmt.Num(rate)}% · {string.Join(" · ", odds)}" + (rd.CucLvl > t.Lvl ? $" · Cực phẩm mở khi Lõi tới {TL.CoreName(rd.CucLvl)}" : ""), 14, "#8a5a10", true));
            if (rd.Use != null) sheetBody.Add(Txt(TL.RecipeUse(rd), 13, INKD));
            var go = Row(true); var why = g.TlBrewWhy(recipe, grade, fire, extra);
            var open = UiArt.Gold($"Khai lò ({rd.Days} ngày, {rd.Out} viên)", () => Do(() => g.TlBrewStart(recipe, grade, fire, extra), "Đã khai lò."), 40, 14 + FS);
            open.SetEnabled(why == null); if (why != null) open.style.opacity = 0.45f; go.Add(open);
            if (t.Furnace < TL.FURNACES.Length && !TL.FURNACES[(int)t.Furnace].Locked)
            { var nf = TL.FURNACES[(int)t.Furnace]; go.Add(Btn($"Nâng lò cấp {nf.Lvl} ({Fmt.Num(nf.Price)} nguyên khí, +{Fmt.Num(nf.Bonus)}%)", () => Do(() => g.TlUpgradeFurnace()), "#3a2a1a", 12)); }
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
                if (key.StartsWith("kh_") && ORE_COL.TryGetValue(key.Substring(3), out var oc)) { ic.style.left = 22; ic.style.top = 22; ic.style.width = 80; ic.style.height = 70; Radius(ic, 30); ic.style.backgroundColor = C(oc); ic.style.borderBottomWidth = 6; ic.style.borderBottomColor = C("#2a2620", 0.5f); }
                var cnt = UseBold(Lbl("×" + Fmt.Num(t.Store[key]), 30, "#fff3d6")); cnt.style.position = Position.Absolute; cnt.style.right = 0; cnt.style.top = 0; cnt.pickingMode = PickingMode.Ignore;
                cnt.style.unityTextOutlineColor = Color.black; cnt.style.unityTextOutlineWidth = 0.25f; cell.Add(cnt);
                var k2 = key; cell.AddManipulator(new Clickable(() => Pick(() => selKey = k2))); world.Add(cell);
            }
            if (keys.Count == 0) world.Add(Plate("Kệ còn trống: thu hoạch, hái thuốc, luyện đan rồi đồ sẽ bày ở đây", WW / 2, 400, 34));
            // Quầy hạt giống: chỉ cây đã mở theo cấp Lõi; nhiều loại thì ô nhỏ, khít lại
            var open = Array.FindAll(TL.CROPS, cd => cd.MinLvl <= t.Lvl); float step = open.Length <= 4 ? 130 : 100, cs = open.Length <= 4 ? 110 : 90;
            for (int i = 0; i < open.Length; i++)
            {
                var cd = open[i]; var key = TL.SeedKey(cd.Id); float x = 1595 - (open.Length - 1) * step / 2 + i * step;
                var cell = Pic(null, x - cs / 2, 750 + (110 - cs), cs, cs, true); cell.style.backgroundImage = new StyleBackground(TheLucArt.Seed(cd.Id));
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
                    sheetBody.Add(Txt($"Hạt {cd.Name}: còn {Fmt.Num(t.Store[key])} hạt · giá {Fmt.Num(cd.Seed)} nguyên khí một hạt · chín sau {cd.Ripe} ngày, mỗi lứa {cd.Yield}", 15, INK, true));
                    var r = Row(true);
                    r.Add(Btn($"Mua 1 ({Fmt.Num(cd.Seed)})", () => Do(() => g.TlBuySeed(cd.Id, 1)), "#2a221a", 13));
                    r.Add(Btn($"Mua 5 ({Fmt.Num(cd.Seed * 5)})", () => Do(() => g.TlBuySeed(cd.Id, 5)), "#2a221a", 13));
                    sheetBody.Add(r);
                }
                else
                {
                    double have = t.Store[key], price = TL.SellPrice(key);
                    sheetBody.Add(Txt($"{TL.ItemName(key)} ×{Fmt.Num(have)}" + (price > 0 ? $" · bán {Fmt.Num(price)} nguyên khí một" : ""), 15, INK, true));
                    var r = Row(true);
                    if (price > 0)
                    {
                        r.Add(Btn($"Bán 1 ({Fmt.Num(price)})", () => Do(() => g.TlSell(key, 1)), "#3a2a1a", 13));
                        if (have > 1) r.Add(Btn($"Bán hết ({Fmt.Num(price * have)})", () => Do(() => g.TlSell(key, have)), "#3a2a1a", 13));
                    }
                    var (rid, _) = TL.Split(key);
                    if (Array.IndexOf(TL.BAG_RECIPES, rid) >= 0)
                    {
                        r.Add(Btn("Lấy 1 ra túi", () => Do(() => g.TlTakeOut(key, 1), "Đã cất vào túi đồ."), "#2d3a22", 13));
                        if (have > 1) r.Add(Btn($"Lấy hết ra túi ({Fmt.Num(have)})", () => Do(() => g.TlTakeOut(key, have), "Đã cất vào túi đồ."), "#2d3a22", 13));
                    }
                    double rv = Game.TlRefineStoreValue(key);
                    if (rv > 0)
                    {
                        r.Add(Btn($"Luyện hóa 1 (+{Fmt.Num(rv)} bản nguyên)", () => Do(() => g.TlRefineStore(key, 1)), "#3a3014", 13));
                        if (have > 1) r.Add(Btn($"Luyện hóa hết (+{Fmt.Num(rv * have)})", () => Do(() => g.TlRefineStore(key, have)), "#3a3014", 13));
                    }
                    sheetBody.Add(r);
                    if (key == TL.GoodKey(TL.FERT)) sheetBody.Add(Txt($"Chạm một ô ruộng đang lớn rồi bấm Bón Linh Phì: {TL.FERT_DAYS} ngày tới cây lớn gấp đôi.", 13, INKD));
                    else if (key.StartsWith("sv_")) sheetBody.Add(Txt("Chọn làm dẫn dược ở Đan phòng khi khai lò, hay giao cho đơn ủy thác.", 13, INKD));
                }
            }
            else sheetBody.Add(Txt("Chạm một món trên kệ để bán hay lấy ra túi; chạm bao hạt ở quầy để mua hạt.", 14, INKD));
            var ab = Row(true); ab.Add(Txt("Linh dân tự mua hạt khi hết:", 13, INKD));
            ab.Add(Btn(t.AutoBuy ? "Đang bật" : "Đang tắt", () => Do(() => { g.TlSetAutoBuy(!t.AutoBuy); return null; }), t.AutoBuy ? JADE : "#4a2a1a", 12));
            sheetBody.Add(ab);
        }

        /* ---------------- Linh dân cư ---------------- */

        void RoomDetu(Game g, TlState t)
        {
            world.Add(Pic("sm_san_de_tu", 0, 0, WW, WH));
            var lv = TL.Realm(t.Lvl);
            int n = t.Disciples.Count; float step = Math.Min(280, 1200f / Math.Max(1, n));
            for (int i = 0; i < n; i++)
            {
                var d = t.Disciples[i]; float x = 760 - (n - 1) * step / 2 + i * step; bool sel = d.Id == selDisc;
                var el = Pic(d.Female ? "sm_de_tu_nu_0" : "sm_de_tu_nam_0", x - 108, 640, 216, 288, true);
                if (sel) el.style.unityBackgroundImageTintColor = new Color(1f, 0.97f, 0.85f);
                var id = d.Id; el.AddManipulator(new Clickable(() => Pick(() => { Unselect(); selDisc = id; showCandidates = false; })));
                world.Add(el);
                string tag = d.Hurt > 0 ? $"bị thương {Fmt.Num(d.Hurt)} ngày" : d.Rest > 0 ? $"nghỉ phép {Fmt.Num(d.Rest)} ngày" : TL.Job(d.NextJob ?? d.Job).Name;
                if (d.Wish != null) tag += " · có tâm nguyện";
                world.Add(Plate(d.Name, x, 590, 30, d.Loyal < TL.LOYAL_WARN ? RED : INK, sel ? "#d8f0e4" : "#f4efe2"));
                world.Add(Plate(tag + (d.Loyal < TL.LOYAL_WARN ? " · sắp bỏ đi" : ""), x, 940, 26, d.Hurt > 0 || d.Loyal < TL.LOYAL_WARN ? RED : INKD));
            }
            if (n == 0) world.Add(Plate("Chưa có linh dân. Chạm đài hóa sinh để xem người đang chờ.", 760, 760, 34));
            var board = new VisualElement { pickingMode = PickingMode.Position }; board.style.position = Position.Absolute; board.style.left = 1480; board.style.top = 300; board.style.width = 360; board.style.height = 340;
            board.AddManipulator(new Clickable(() => Pick(() => { showCandidates = true; selDisc = -1; }))); world.Add(board);
            world.Add(Plate("Hóa sinh", 1660, 320, 40, "#8a3a10", "#f4efe2", 0f));
            for (int i = 0; i < t.Candidates.Count; i++) { var cd = t.Candidates[i]; var l = UseBold(Lbl($"{cd.Name}", 30, INK)); l.pickingMode = PickingMode.Ignore; l.style.position = Position.Absolute; l.style.left = 1510; l.style.top = 400 + i * 70; world.Add(l); }
            world.Add(Plate($"Linh dân {n}/{lv.Disciples} · lương {Fmt.Num(TL.WAGE)} nguyên khí mỗi ngày mỗi người", 760, 50, 34));
            var sd = t.Disciples.Find(x => x.Id == selDisc);
            if (sd != null) DiscSheet(g, t, sd);
            else if (showCandidates) CandidateSheet(g, t);
            else sheetBody.Add(Txt("Chạm một linh dân để giao việc, thưởng đan; chạm đài hóa sinh để xem người đang chờ.", 14, INKD));
        }

        void CandidateSheet(Game g, TlState t)
        {
            var lv = TL.Realm(t.Lvl); bool full = t.Disciples.Count >= lv.Disciples;
            sheetBody.Add(Txt($"Linh dân chờ hóa sinh · lượt mới tự ra sau {Fmt.Num(Math.Max(0, t.Refresh - t.Day))} ngày · chỉ số cảnh {lv.Name} từ {Fmt.Num(TL.StatMin(t.Lvl))} tới {Fmt.Num(TL.StatMax(t.Lvl))}", 15, INK, true));
            if (full) sheetBody.Add(Txt($"Cảnh {lv.Name} có tối đa {lv.Disciples} linh dân; nâng Lõi lên cảnh sau hay cho một người rời đi mới hóa sinh thêm được.", 14, RED));
            if (t.Candidates.Count == 0) sheetBody.Add(Txt("Lượt này không còn ai chờ.", 14, INKD));
            foreach (var d in t.Candidates)
            {
                var r = Row(true);
                r.Add(Txt($"{d.Name} · linh căn {Fmt.Num(d.Root)} · ngộ tính {Fmt.Num(d.Wit)} · thể lực {Fmt.Num(d.Body)} · tiềm năng {Fmt.Num(d.Pot)} · phí {Fmt.Num(TL.RecruitFee(d.Root, d.Wit, d.Body))} nguyên khí", 14, INK));
                var id = d.Id; var nm = d.Name; var b = Btn("Hóa sinh", () => Do(() => g.TlRecruit(id), $"{nm} đã thành hình."), "#2d3a22", 13); if (full) b.style.opacity = 0.5f;
                r.Add(b); sheetBody.Add(r);
            }
            var rr = Row(true); bool can = g.TlRerollWhy() == null;
            var rb = Btn($"Hóa sinh lượt mới ({Fmt.Num(TL.RerollFee(t.Lvl))} nguyên khí)", () => Do(() => g.TlReroll(), "Ba linh dân mới đang thành hình."), "#3a3014", 13); if (!can) rb.style.opacity = 0.5f;
            rr.Add(rb); rr.Add(Txt("Bỏ những người đang chờ, ra ba người khác; cảnh càng cao càng tốn.", 13, INKD)); sheetBody.Add(rr);
        }

        /* ---------------- Khí Phường ---------------- */

        void RoomKhi(Game g, TlState t)
        {
            world.Add(Pic("sm_dan_trong", 0, 0, WW, WH));
            bool on = t.Forge != null;
            float fx = WW / 2 - 330, fy = WH - 760;
            if (on) { fireEl = Pic("lua_0", fx, fy, 660, 660); world.Add(fireEl); }
            // Lò rèn tạm: lò đan nhuộm màu sắt, chờ tranh Khí Phường của agent thiết kế
            var lo = Pic("lo", fx, fy, 660, 660); lo.style.unityBackgroundImageTintColor = new Color(0.55f, 0.6f, 0.68f); world.Add(lo);
            if (on) { smokeEl = Pic("khoi", fx + 30, fy - 300, 600, 450); world.Add(smokeEl); }
            world.Add(Plate(on ? $"Đang chế {TL.ForgeSlotName(t.Forge.Slot)} cấp {Fmt.Num(t.Forge.Lvl)} ở {TL.FORGES[(int)t.Forge.Tier].Name} · còn {Fmt.Num(t.Forge.Days)} ngày" : "Lò đang nguội", WW / 2, 40, 40, on ? "#8a3a10" : INK));
            if (t.Lvl < TL.MINE_LVL) { sheetBody.Add(Txt($"Khí Phường mở khi Lõi tới {TL.CoreName(TL.MINE_LVL)}.", 15, INK, true)); return; }
            if (t.Made.Count > 0)
            {
                var mr = Row(true); mr.Add(Txt($"Khí Phường đang giữ {t.Made.Count} món đã chế (túi đầy lúc xong).", 14, "#8a5a10", true));
                mr.Add(Btn("Lấy vào túi", () => Do(() => g.TlTakeMade(), "Đã cất vào túi đồ."), "#2d3a22", 13)); sheetBody.Add(mr);
            }
            if (on)
            {
                sheetBody.Add(Txt($"Kết quả đã định lúc nhóm lò; xong sau {Fmt.Num(t.Forge.Days)} ngày thì món vào túi. Hủy thì mất nguyên liệu và món cống hiến.", 14, INKD));
                var hr = Row(true); hr.Add(Confirm("huy_che", "Hủy lượt chế", "Bấm lần nữa: hủy, mất nguyên liệu", () => g.TlForgeCancel())); sheetBody.Add(hr);
                return;
            }
            var sr = Row(true); sr.Add(Txt("Món:", 13, INKD));
            foreach (var (k, n) in TL.FORGE_SLOTS) { var kk = k; sr.Add(Btn(n, () => Pick(() => forgeSlot = kk), forgeSlot == k ? JADE : "#2a221a", 13)); }
            sheetBody.Add(sr);
            var tr = Row(true); tr.Add(Txt("Lò:", 13, INKD)); string later = null;
            for (int i = 0; i < TL.FORGES.Length; i++)
            {
                var f = TL.FORGES[i]; int ii = i;
                if (f.MinLvl > t.Lvl) { later ??= $"{f.Name} mở khi Lõi tới {TL.CoreName(f.MinLvl)}."; continue; }
                tr.Add(Btn($"{f.Name} (tới {Items.Q_NAME[f.Q.Length - 1]})", () => Pick(() => forgeTier = ii), forgeTier == i ? JADE : "#2a221a", 13));
            }
            sheetBody.Add(tr);
            if (later != null) sheetBody.Add(Txt(later, 13, INKD));
            if (forgeTier >= TL.FORGES.Length || TL.FORGES[forgeTier].MinLvl > t.Lvl) forgeTier = 0;
            var fd = TL.FORGES[forgeTier]; var od = TL.Ore(fd.Ore); double lv = g.C.Lvl;
            int oreN = TL.ForgeOreN(forgeTier, forgeSlot), hideN = TL.ForgeHideN(forgeTier, forgeSlot);
            double hides = t.Store[TL.GoodKey("linh_vu")] + t.Store[TL.GoodKey("loc_bi")];
            sheetBody.Add(Txt($"Cần {oreN} {od.Name} (có {Fmt.Num(t.Store[TL.OreKey(od.Id)])})" + (hideN > 0 ? $" · {hideN} da lông (có {Fmt.Num(hides)})" : "")
                + $" · {Fmt.Num(TL.ForgeIron(forgeTier, lv))} tinh thiết (có {Fmt.Num(g.C.Iron)}) · {Fmt.Num(TL.ForgeLt(forgeTier, lv))} nguyên khí · {fd.Days} ngày", 14, INK));
            // Cống hiến: tối đa FORGE_GIFTS món trong túi, giá trị cao trước
            gifts.RemoveAll(id => g.C.Bag.Find(x => x.Id == id) == null);
            var bag = g.C.Bag.FindAll(it => it != null); bag.Sort((x, y) => TL.RefineValue(y).CompareTo(TL.RefineValue(x)));
            double pts = g.TlGiftPts(gifts);
            sheetBody.Add(Txt($"Cống hiến {gifts.Count}/{TL.FORGE_GIFTS} món · {Fmt.Num(pts)} điểm (mỗi {Fmt.Num(TL.FORGE_PTS)} điểm +1% tỷ lệ thành, đủ 100% thì dời phẩm chất lên, tối đa {Fmt.Num(TL.FORGE_SHIFT_MAX)}%)", 14, "#8a5a10", true));
            var gr = Row(true);
            for (int i = 0; i < bag.Count && i < 12; i++)
            {
                var it = bag[i]; double id = it.Id; bool sel = gifts.Contains(id);
                gr.Add(Btn($"{Items.ItemName(it)} · {Items.Q_NAME[(int)Math.Min(Items.Q_NAME.Length - 1, it.Q)]} cấp {Fmt.Num(it.Lvl)}" + (it.Plus > 0 ? $" +{Fmt.Num(it.Plus)}" : "") + $" ({Fmt.Num(TL.RefineValue(it))})",
                    () => Pick(() => { if (gifts.Contains(id)) gifts.Remove(id); else if (gifts.Count < TL.FORGE_GIFTS) gifts.Add(id); }), sel ? JADE : "#2a221a", 12));
            }
            if (bag.Count == 0) gr.Add(Txt("Túi không có trang bị để cống hiến.", 13, INKD));
            sheetBody.Add(gr);
            var (rate, qs) = TL.ForgeOdds(forgeTier, pts);
            var odds = new List<string>(); for (int k = 0; k < qs.Length; k++) odds.Add($"{Items.Q_NAME[k]} {Fmt.Num(Math.Round(qs[k] * 1000) / 10)}%");
            sheetBody.Add(Txt($"Tỷ lệ thành {Fmt.Num(rate)}% · {string.Join(" · ", odds)}", 14, "#8a5a10", true));
            var go = Row(true); var why = g.TlForgeWhy(forgeSlot, forgeTier, gifts);
            var start = UiArt.Gold($"Chế {TL.ForgeSlotName(forgeSlot)} cấp {Fmt.Num(lv)} ({fd.Days} ngày)", () => Do(() => { var r = g.TlForgeStart(forgeSlot, forgeTier, new List<double>(gifts)); if (r == null) gifts.Clear(); return r; }, "Đã nhóm lò."), 40, 14 + FS);
            start.SetEnabled(why == null); if (why != null) start.style.opacity = 0.45f; go.Add(start); sheetBody.Add(go);
            if (why != null) sheetBody.Add(Txt(why, 13, RED));
            sheetBody.Add(Txt("Đồ chế ra không khóa: bán, bày sạp, giao dịch được. Hỏng thì mất nguyên liệu và món cống hiến. Món cấp bằng cấp nhân vật lúc nhóm lò.", 12, INKD));
        }

        /* ---------------- Điện Lõi ---------------- */

        void RoomDien(Game g, TlState t)
        {
            world.Add(Pic("sm_dien_trong", 0, 0, WW, WH));
            var plaque = UseBold(Lbl("Lõi Thế Giới", 72, "#e8c46a")); plaque.pickingMode = PickingMode.Ignore; plaque.style.position = Position.Absolute; plaque.style.left = 660; plaque.style.top = 86; plaque.style.width = 600; plaque.style.unityTextAlign = TextAnchor.MiddleCenter;
            world.Add(plaque);
            var rl = TL.Realm(t.Lvl); double n = t.Lvl, wage = TL.WAGE * t.Disciples.Count;
            string[] lines =
            {
                $"{TL.CoreName(n)} · cấp {Fmt.Num(n)}/{TL.CORE_MAX}",
                n < TL.CORE_MAX ? $"Bản nguyên {Fmt.Num(Math.Floor(t.Uy))}/{Fmt.Num(TL.CoreBn(n))} · nguyên khí {Fmt.Num(t.Lt)}/{Fmt.Num(TL.CoreNk(n))}" : $"Bản nguyên {Fmt.Num(Math.Floor(t.Uy))} · nguyên khí {Fmt.Num(t.Lt)}",
                $"{rl.Plots} ô Linh Điền · {rl.Disciples} linh dân · {rl.Beasts} linh thú",
                $"Điểm tiềm năng Lõi đã nhận {Fmt.Num(t.Pts)} · lương {Fmt.Num(wage)} nguyên khí mỗi ngày",
            };
            for (int i = 0; i < lines.Length; i++) { var l = UseBold(Lbl(lines[i], 44, INK)); l.pickingMode = PickingMode.Ignore; l.style.position = Position.Absolute; l.style.left = 380; l.style.top = 580 + i * 84; world.Add(l); }
            // Nâng Lõi, vật phẩm mốc khi lên cảnh mới
            if (n < TL.CORE_MAX)
            {
                var mile = g.TlCoreMile();
                if (mile.Length > 0)
                {
                    sheetBody.Add(Txt($"Lên cảnh {TL.REALMS[TL.RealmIdx(n + 1)].Name} cần luyện hóa thêm (mất hẳn):", 14, "#8a3a10", true));
                    foreach (var m in mile) { double have = g.TlMileHave(m); sheetBody.Add(Txt($"· {Game.TlMileName(m)}: đang có {Fmt.Num(have)}", 13, have >= m.N ? JADE : RED)); }
                }
                var why = g.TlCoreUpWhy();
                var b = UiArt.Gold($"Nâng Lõi lên {TL.CoreName(n + 1)}: {Fmt.Num(TL.CoreBn(n))} bản nguyên, {Fmt.Num(TL.CoreNk(n))} nguyên khí", () => Do(() => g.TlCoreUp(), "Lõi thế giới đã lên cấp, nhận 1 điểm tiềm năng."), 40, 13 + FS);
                b.style.alignSelf = Align.FlexStart; b.SetEnabled(why == null); if (why != null) b.style.opacity = 0.45f; sheetBody.Add(b);
                if (why != null) sheetBody.Add(Txt(why, 13, RED));
            }
            else sheetBody.Add(Txt("Lõi thế giới đã tới cấp cao nhất.", 14, JADE, true));
            // Luyện hóa trang bị trong túi
            sheetBody.Add(Txt("Luyện hóa trang bị trong túi ra bản nguyên (đồ đang mặc thì tháo ra trước):", 15, "#8a5a10", true));
            var bag = g.C.Bag.FindAll(it => it != null); bag.Sort((x, y) => TL.RefineValue(y).CompareTo(TL.RefineValue(x)));
            var br = Row(true);
            for (int q = 0; q <= 2; q++)
            {
                int qq = q; double cnt = 0, sum = 0; foreach (var it in bag) if (it.Q <= q) { cnt++; sum += TL.RefineValue(it); }
                if (cnt == 0) continue;
                string label = $"Hết đồ {Items.Q_NAME[q]} trở xuống ({Fmt.Num(cnt)} món, +{Fmt.Num(sum)})";
                br.Add(Confirm("lh" + q, label, $"Bấm lần nữa: luyện hóa {Fmt.Num(cnt)} món", () => { var (k2, bn) = g.TlRefineBag(qq); return k2 > 0 ? null : "Không có món nào."; }, "#3a3014"));
            }
            sheetBody.Add(br);
            if (bag.Count == 0) sheetBody.Add(Txt("Túi không có trang bị nào.", 13, INKD));
            for (int i = 0; i < bag.Count && i < 12; i++)
            {
                var it = bag[i]; var r = Row(true); double id = it.Id, v = TL.RefineValue(it);
                r.Add(Txt($"{Items.ItemName(it)} · cấp {Fmt.Num(it.Lvl)} · {Items.Q_NAME[(int)Math.Min(Items.Q_NAME.Length - 1, it.Q)]}" + (it.Plus > 0 ? $" +{Fmt.Num(it.Plus)}" : "") + $" → +{Fmt.Num(v)} bản nguyên", 13, INK));
                if (it.Q >= 3) r.Add(Confirm("lh_" + id, "Luyện hóa", "Bấm lần nữa: luyện hóa món quý này", () => g.TlRefine(id), "#3a3014"));
                else r.Add(Btn("Luyện hóa", () => Do(() => g.TlRefine(id)), "#3a3014", 12));
                sheetBody.Add(r);
            }
            if (bag.Count > 12) sheetBody.Add(Txt($"Còn {Fmt.Num(bag.Count - 12)} món giá trị thấp hơn.", 12, INKD));
            sheetBody.Add(Txt($"Bản nguyên của một trang bị = cấp × hệ số bậc (Thường 1, Tốt 3, Hiếm 10, Cực phẩm 40, Thần binh 200) × (1 + 0,1 × cường hóa). Dược liệu, đan, sản vật luyện hóa ở Kho (nửa giá bán). Giao đơn ủy thác, luyện thành mẻ đan cũng cho bản nguyên.", 12, INKD));
            sheetBody.Add(Txt("Nhật ký 30 ngày", 15, "#8a5a10", true));
            if (t.Log.Count == 0) sheetBody.Add(Txt("Chưa có gì.", 13, INKD));
            for (int i = t.Log.Count - 1, k = 0; i >= 0 && k < 80; i--, k++)
            {
                var e = t.Log[i];
                sheetBody.Add(Txt($"Ngày {Fmt.Num(e.Day)} · {e.Text}", 13, e.Kind == "dan" ? "#8a3a10" : e.Kind == "detu" ? "#24406a" : e.Kind == "kho" ? "#6a5010" : e.Kind == "nuoi" ? "#4a6a2a" : INK));
            }
        }

        /// <summary>Vùng chạm hình thoi (bốn đỉnh theo tọa độ thế giới): chỉ nhận chạm bên trong hình thoi, không cả khung chữ nhật bao ngoài</summary>
        sealed class IsoZone : VisualElement
        {
            readonly Vector2[] pts;
            public IsoZone(params Vector2[] p)
            {
                float x0 = Mathf.Min(p[0].x, p[1].x, p[2].x, p[3].x), y0 = Mathf.Min(p[0].y, p[1].y, p[2].y, p[3].y);
                float x1 = Mathf.Max(p[0].x, p[1].x, p[2].x, p[3].x), y1 = Mathf.Max(p[0].y, p[1].y, p[2].y, p[3].y);
                pts = new Vector2[4]; for (int i = 0; i < 4; i++) pts[i] = p[i] - new Vector2(x0, y0);
                pickingMode = PickingMode.Position; style.position = Position.Absolute; style.left = x0; style.top = y0; style.width = x1 - x0; style.height = y1 - y0;
            }
            public override bool ContainsPoint(Vector2 lp)
            {
                bool inside = false;
                for (int i = 0, j = 3; i < 4; j = i++)
                    if ((pts[i].y > lp.y) != (pts[j].y > lp.y) && lp.x < (pts[j].x - pts[i].x) * (lp.y - pts[i].y) / (pts[j].y - pts[i].y) + pts[i].x) inside = !inside;
                return inside;
            }
        }
    }
}
