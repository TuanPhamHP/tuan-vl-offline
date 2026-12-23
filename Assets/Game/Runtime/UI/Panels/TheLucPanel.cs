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
    /// Bảng Thế Lực (docs/thiet-ke/the-luc.md; chủ dự án 24/12/2026: Linh Điền mở ô trồng cây kiểu game nông trại, Luyện Đan mở màn lò đan
    /// riêng, tranh tự vẽ 2D). Năm thẻ: Linh Điền (cảnh vườn, chạm ô để gieo, chữa, thu, đặt lệnh cho đệ tử), Luyện Đan (cảnh lò, chọn đan
    /// phương, bậc chủ dược, hỏa hầu, xem tỷ lệ trước khi khai lò), Đệ tử (việc, thưởng đan, ứng viên chiêu mộ ở NPC), Kho (bán, lấy đan ra
    /// túi, mua hạt), Thế Lực (cấp, uy vọng, thu chi, nhật ký). Mọi thao tác gọi lệnh Tl* của Game, lý do không làm được hiện ở dòng báo.
    /// </summary>
    public sealed class TheLucPanel : GearPanelBase
    {
        public override string Id => "theluc";
        public override string Title => "Thế Lực";
        public override float Width => 940;
        public override bool SheetFill => true;
        /// <summary>Chỉ dựng lại khi dữ liệu Thế Lực đổi (Game.TlRev), không theo mọi lần Rev đổi lúc đánh quái</summary>
        public override bool RenderOnRev => false;
        int shownRev = -1;

        /// <summary>Thẻ đang xem (dien, dan, detu, kho, the_luc); mở từ NPC chiêu mộ thì vào thẳng thẻ Đệ tử</summary>
        public static string Tab = "dien";
        static double selPlot = -1; static string selKey;
        static string recipe = "hoi_khi_dan", fire = "van"; static int grade;
        /// <summary>Nút xác nhận hai bước (nhổ cây, hủy mẻ, cho đệ tử rời đi): khóa của việc đang chờ bấm lần hai</summary>
        static string confirm;

        static readonly (string id, string name)[] TABS = { ("dien", "Linh Điền"), ("dan", "Luyện Đan"), ("detu", "Đệ tử"), ("kho", "Kho"), ("the_luc", "Thế Lực") };
        const string INK = "#f6ead0", DIMC = "#bfb4a0", JADE = "#7fe0c0", WARN = "#ffb04a";

        Label dayLbl; VisualElement dayBar, fireEl, smokeEl; float fireT; int fireF;

        public override void OnOpen(Game g) { base.OnOpen(g); confirm = null; }
        /// <summary>Chọn sẵn một ô đất (công cụ chụp)</summary>
        public static void Select(double plot) { selPlot = plot; }

        public override void Render(Game g)
        {
            dayLbl = null; dayBar = null; fireEl = null; smokeEl = null; shownRev = g.TlRev;
            var t = g.TL;
            if (t == null) { Body.Add(GearUi.Say(g.TlWhy())); Body.Add(GearUi.Dim("Đạt cấp 10 sẽ nhận 100 linh thạch Thế Lực, 5 hạt Thanh Linh Thảo, 4 ô Linh Điền và lò đan cấp 1.", 13)); return; }
            var root = new VisualElement(); root.style.flexGrow = 1; root.style.flexDirection = FlexDirection.Column;
            if (!Sheet) root.style.height = 560;
            root.Add(Header(g, t));
            var scroll = Scroll(); scroll.style.flexGrow = 1; scroll.style.flexShrink = 1; scroll.style.minHeight = 0;
            root.Add(scroll);
            var body = scroll.contentContainer;
            switch (Tab)
            {
                case "dan": Furnace(g, t, body); break;
                case "detu": Disciples(g, t, body); break;
                case "kho": Store(g, t, body); break;
                case "the_luc": Overview(g, t, body); break;
                default: Field(g, t, body); break;
            }
            Body.Add(root);
            AddMsg();
        }

        public override void Frame(Game g)
        {
            if (g.TlRev != shownRev) { Host.Refresh(); return; }
            var t = g.TL; if (t == null) return;
            if (dayLbl != null) dayLbl.text = $"Ngày {Fmt.Num(t.Day)}";
            if (dayBar != null) dayBar.style.width = Length.Percent((float)(t.Secs / TL.SECONDS_PER_DAY * 100));
            if (fireEl != null && (fireT += Time.unscaledDeltaTime) > 0.22f)
            {
                fireT = 0; fireF ^= 1; fireEl.style.backgroundImage = new StyleBackground(TheLucArt.Tex("lua_" + fireF));
                if (smokeEl != null) smokeEl.style.opacity = 0.55f + 0.25f * fireF;
            }
        }

        /* ---------------- Khung chung ---------------- */

        VisualElement Header(Game g, TlState t)
        {
            var box = new VisualElement(); box.style.flexShrink = 0; box.style.marginBottom = 6;
            var tabs = Row(true);
            foreach (var (id, name) in TABS)
            {
                var k = id; var b = Btn(name, Act(() => { Tab = k; confirm = null; }), Tab == id ? "#2f6b5a" : "#2a221a", 14);
                if (Tab == id) Border(b, "#7fe0c0", 1f, 1.5f);
                tabs.Add(b);
            }
            box.Add(tabs);
            var info = Row(true); info.style.marginTop = 4;
            dayLbl = UseBold(Lbl($"Ngày {Fmt.Num(t.Day)}", 14, JADE)); info.Add(dayLbl);
            var barBg = new VisualElement(); barBg.style.width = 90; barBg.style.height = 8; barBg.style.marginLeft = 8; barBg.style.marginRight = 14;
            barBg.style.backgroundColor = C("#ffffff", 0.14f); Radius(barBg, 4); barBg.tooltip = "Tiến độ ngày Thế Lực (60 giây chơi một ngày)";
            dayBar = new VisualElement(); dayBar.style.height = 8; dayBar.style.backgroundColor = C(JADE); Radius(dayBar, 4);
            dayBar.style.width = Length.Percent((float)(t.Secs / TL.SECONDS_PER_DAY * 100)); barBg.Add(dayBar); info.Add(barBg);
            info.Add(Chip($"Linh thạch {Fmt.Num(t.Lt)}", "#e8c46a"));
            info.Add(Chip($"Uy vọng {Fmt.Num(t.Uy)}", "#c8a0ff"));
            info.Add(Chip($"Thế Lực cấp {Fmt.Num(t.Lvl)}", INK));
            box.Add(info);
            return box;
        }

        static Label Chip(string text, string col)
        {
            var l = UseBold(Lbl(text, 13, col)); l.style.marginRight = 12; l.style.paddingLeft = 8; l.style.paddingRight = 8; l.style.paddingTop = 2; l.style.paddingBottom = 2;
            l.style.backgroundColor = C("#000000", 0.35f); Radius(l, 8); return l;
        }

        /// <summary>Chạy lệnh Tl* rồi báo lý do nếu không làm được, hoặc báo thành công bằng note</summary>
        Action Do(Func<string> fn, string note = null) => Act(() => { var why = fn(); if (why != null) Fail(why); else if (note != null) Note = note; });

        /// <summary>Nút xác nhận hai bước: bấm lần đầu đổi chữ, bấm lần hai mới làm</summary>
        Button Confirm(string key, string text, string again, Func<string> fn, string bg = "#5a2a1a")
        {
            bool armed = confirm == key;
            return Btn(armed ? again : text, armed ? Do(() => { confirm = null; return fn(); }) : Act(() => confirm = key), armed ? "#8a2a1a" : bg, 13);
        }

        static VisualElement Scene(string bg, float h)
        {
            var s = new VisualElement(); s.style.height = h; s.style.flexShrink = 0; s.style.overflow = Overflow.Hidden; Radius(s, 8);
            s.style.backgroundImage = new StyleBackground(TheLucArt.Tex(bg)); s.style.unityBackgroundScaleMode = ScaleMode.ScaleAndCrop;
            Border(s, "#c9a24a", 0.6f, 1);
            return s;
        }

        static VisualElement Pic(Texture2D tex, ScaleMode mode = ScaleMode.ScaleToFit)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore };
            if (tex != null) e.style.backgroundImage = new StyleBackground(tex);
            e.style.unityBackgroundScaleMode = mode; e.style.position = Position.Absolute; return e;
        }

        static Label Outline(Label l) { l.style.unityTextOutlineColor = Color.black; l.style.unityTextOutlineWidth = 0.2f; return l; }

        /* ---------------- Linh Điền ---------------- */

        void Field(Game g, TlState t, VisualElement body)
        {
            var scene = Scene("nen_linh_dien", Sheet ? 250 : 300);
            var plots = new List<(int i, VisualElement el)>();
            // Ô xếp thành hàng ngang (cảnh rộng, thấp): tới 4 ô một hàng, nhiều hơn thì hai hàng so le, hàng sau vẽ trước
            int n = t.Plots.Count, rows = n <= 4 ? 1 : n <= 12 ? 2 : 3, cols = (n + rows - 1) / rows;
            var order = new List<int>(); for (int i = 0; i < n; i++) order.Add(i);
            var labels = new List<(int i, VisualElement el)>();
            foreach (var i in order)
            {
                var p = t.Plots[i]; var el = PlotEl(g, t, p, i);
                scene.Add(el); plots.Add((i, el));
            }
            // Nhãn nằm trên mọi ô (ô gần vẽ sau sẽ không che nhãn ô xa)
            for (int i = 0; i < n; i++) { var lb = PlotLabel(t.Plots[i], i); scene.Add(lb); labels.Add((i, lb)); }
            var all = Btn($"Thu tất cả", Do(() => { int k = g.TlHarvestAll(); return k > 0 ? null : "Chưa có ô nào chín."; }), "#2d3a22", 13);
            all.style.position = Position.Absolute; all.style.right = 6; all.style.top = 6; scene.Add(all);
            scene.RegisterCallback<GeometryChangedEvent>(_ => LayoutPlots(scene, plots, labels, cols, rows));
            body.Add(scene);
            body.Add(PlotActions(g, t));
        }

        VisualElement PlotEl(Game g, TlState t, TlPlot p, int idx)
        {
            var el = new VisualElement { pickingMode = PickingMode.Position }; el.style.position = Position.Absolute;
            bool sel = p.Id == selPlot;
            var soil = Pic(TheLucArt.Tex("dat"), ScaleMode.StretchToFill); soil.name = "soil";
            if (sel) soil.style.unityBackgroundImageTintColor = new Color(1.25f, 1.1f, 0.65f);
            el.Add(soil);
            var c = TL.Crop(p.Crop);
            if (c != null)
            {
                int stage = p.State == "ripe" ? 2 : p.Age < c.Ripe / 3.0 ? 0 : 1;
                var crop = Pic(TheLucArt.Crop(c.Id, stage)); crop.name = "crop"; el.Add(crop);
                if (p.State == "sick") { var bug = Pic(TheLucArt.Tex("sau_benh")); bug.name = "crop"; el.Add(bug); }
            }
            var id = p.Id; el.AddManipulator(new Clickable(Act(() => { selPlot = id; confirm = null; })));
            return el;
        }

        /// <summary>Nhãn dưới ô: số ô, cây và số ngày còn lại, hay Chín, Sâu bệnh, Trống; ô đang chọn nền xanh ngọc</summary>
        VisualElement PlotLabel(TlPlot p, int idx)
        {
            var c = TL.Crop(p.Crop); bool sel = p.Id == selPlot;
            string label = c == null ? "Trống" : p.State == "sick" ? "Sâu bệnh!" : p.State == "ripe"
                ? $"Chín · {TL.GRADES[TL.GradeOf(p.Age, c.Ripe)].Name}" + (p.Stolen ? " · bị trộm" : "") : $"{c.Name} · {Fmt.Num(c.Ripe - p.Age)} ngày";
            var lbl = Outline(UseBold(Lbl($"{idx + 1}. {label}", 12, p.State == "sick" ? "#ff8a76" : p.State == "ripe" ? "#ffe08a" : INK)));
            lbl.pickingMode = PickingMode.Ignore; lbl.style.position = Position.Absolute; lbl.style.unityTextAlign = TextAnchor.MiddleCenter; lbl.style.whiteSpace = WhiteSpace.NoWrap;
            lbl.style.backgroundColor = sel ? C("#2f6b5a", 0.92f) : C("#000000", 0.5f); Radius(lbl, 6); lbl.style.paddingLeft = 6; lbl.style.paddingRight = 6;
            if (sel) Border(lbl, "#7fe0c0", 1f, 1.5f);
            return lbl;
        }

        /// <summary>
        /// Xếp ô thành hàng ngang theo cỡ cảnh (tranh đất 240 × 150, tâm thoi ở y 66): mỗi ô cao chừng 1,1 bề rộng kể cả cây chín và nhãn, hàng
        /// sau lùi nửa ô cho so le; nhãn đặt dưới mũi dưới của thoi
        /// </summary>
        static void LayoutPlots(VisualElement scene, List<(int i, VisualElement el)> plots, List<(int i, VisualElement el)> labels, int cols, int rows)
        {
            float W = scene.resolvedStyle.width, H = scene.resolvedStyle.height; if (!(W > 0) || !(H > 0)) return;
            const float STEP = 1.04f, ROW = 0.64f;
            float tw = Mathf.Min(W * 0.92f / (cols * STEP + (rows > 1 ? 0.5f : 0)), (H - 34) / (1.1f + (rows - 1) * ROW)), th = tw * 150f / 240f;
            float rowW = cols * STEP * tw + (rows > 1 ? 0.5f * tw : 0), x0 = (W - rowW) / 2 + tw / 2;
            float y0 = (H - 34 - tw * (1.1f + (rows - 1) * ROW)) / 2 + tw * 0.78f + 6;
            Vector2 Center(int i) { int c = i % cols, r = i / cols; return new Vector2(x0 + c * STEP * tw + (r % 2 == 1 ? 0.5f * tw : 0), y0 + r * ROW * tw); }
            foreach (var (i, el) in plots)
            {
                var o = Center(i);
                el.style.left = o.x - tw / 2; el.style.top = o.y - th * 66f / 150f; el.style.width = tw; el.style.height = th;
                foreach (var ch in el.Children())
                {
                    if (ch.name == "soil") { ch.style.left = 0; ch.style.top = 0; ch.style.width = tw; ch.style.height = th; }
                    else if (ch.name == "crop") { float cw = tw * 0.667f, chh = cw * 1.25f; ch.style.width = cw; ch.style.height = chh; ch.style.left = (tw - cw) / 2; ch.style.top = th * 66f / 150f - chh * 0.93f; }
                }
            }
            foreach (var (i, lb) in labels)
            {
                var o = Center(i); float lw = Mathf.Max(tw * 0.95f, 96);
                lb.style.left = o.x - lw / 2; lb.style.width = lw; lb.style.top = o.y + th * 0.52f; lb.style.fontSize = Mathf.Clamp(tw * 0.075f, 10, 13);
            }
        }

        VisualElement PlotActions(Game g, TlState t)
        {
            var box = new VisualElement(); box.style.marginTop = 6;
            var p = t.Plots.Find(x => x.Id == selPlot);
            if (p == null) { box.Add(GearUi.Dim("Chạm một ô đất để gieo, chữa, thu hoạch hay đặt lệnh cho đệ tử trồng trọt.", 13)); return box; }
            int idx = t.Plots.IndexOf(p); var c = TL.Crop(p.Crop); var id = p.Id;
            string head = c == null ? $"Ô {idx + 1} · trống" : $"Ô {idx + 1} · {c.Name} · tuổi {Fmt.Num(p.Age)} ngày (chín ở {c.Ripe}) · bậc {TL.GRADES[TL.GradeOf(p.Age, c.Ripe)].Name}"
                + (p.State == "sick" ? $" · sâu bệnh {Fmt.Num(p.Sick)}/{TL.PEST_DIE} ngày" : "") + (p.Stolen ? " · đã bị trộm" : "");
            box.Add(UseBold(Lbl(head, 14, INK)));
            var r = Row(true);
            if (p.State == "empty")
                foreach (var cd in TL.CROPS)
                {
                    var cid = cd.Id; double seeds = g.TlCount(TL.SeedKey(cid));
                    r.Add(Btn(seeds >= 1 ? $"Gieo {cd.Name} (còn {Fmt.Num(seeds)} hạt)" : $"Gieo {cd.Name} ({Fmt.Num(cd.Seed)} linh thạch)", Do(() => g.TlSow(id, cid)), "#2d3a22", 13));
                }
            if (p.State == "sick") r.Add(Btn("Chữa sâu bệnh", Do(() => g.TlCure(id)), "#2d3a22", 13));
            if (p.State == "ripe") r.Add(Btn($"Thu hoạch ({Fmt.Num(p.Stolen ? TL.AfterTheft(c.Yield) : c.Yield)} {c.Name})", Do(() => g.TlHarvest(id)), "#2d3a22", 13));
            if (p.State == "grow" || p.State == "sick") r.Add(Confirm("nho" + id, "Nhổ bỏ", "Bấm lần nữa: nhổ cây, không nhận gì", () => g.TlHarvest(id, true)));
            box.Add(r);
            // Lệnh cho đệ tử trồng trọt
            var o = Row(true); o.style.marginTop = 4;
            o.Add(Lbl("Đệ tử gieo lại:", 13, DIMC));
            o.Add(Btn("Không", Do(() => g.TlSetOrder(id, null, (int)p.OrderGrade)), p.OrderCrop == null ? "#2f6b5a" : "#2a221a", 12));
            foreach (var cd in TL.CROPS) { var cid = cd.Id; o.Add(Btn(cd.Name, Do(() => g.TlSetOrder(id, cid, (int)p.OrderGrade)), p.OrderCrop == cid ? "#2f6b5a" : "#2a221a", 12)); }
            box.Add(o);
            var q = Row(true);
            q.Add(Lbl("Thu khi đạt bậc:", 13, DIMC));
            for (int k = 0; k < TL.GRADES.Length; k++) { int kk = k; q.Add(Btn(TL.GRADES[k].Name, Do(() => g.TlSetOrder(id, p.OrderCrop, kk)), p.OrderGrade == k ? "#2f6b5a" : "#2a221a", 12)); }
            box.Add(q);
            return box;
        }

        /* ---------------- Luyện Đan ---------------- */

        void Furnace(Game g, TlState t, VisualElement body)
        {
            var scene = Scene("nen_lo_dan", Sheet ? 230 : 270);
            var stage = new VisualElement { pickingMode = PickingMode.Ignore }; stage.style.position = Position.Absolute;
            stage.style.left = Length.Percent(50); stage.style.top = 0; stage.style.bottom = 0; stage.style.width = Sheet ? 230 : 270; stage.style.marginLeft = Sheet ? -115 : -135;
            bool on = t.Brew != null;
            if (on)
            {
                fireEl = Pic(TheLucArt.Tex("lua_0")); fireEl.style.left = 0; fireEl.style.right = 0; fireEl.style.bottom = 0; fireEl.style.height = Length.Percent(100); stage.Add(fireEl);
            }
            var lo = Pic(TheLucArt.Tex("lo")); lo.style.left = 0; lo.style.right = 0; lo.style.bottom = 0; lo.style.height = Length.Percent(100); stage.Add(lo);
            if (on) { smokeEl = Pic(TheLucArt.Tex("khoi")); smokeEl.style.left = 0; smokeEl.style.right = 0; smokeEl.style.top = -30; smokeEl.style.height = Length.Percent(60); stage.Add(smokeEl); }
            scene.Add(stage);
            var cap = Outline(UseBold(Lbl(on ? $"Đang luyện {TL.Recipe(t.Brew.Recipe).Name} · {TL.Fire(t.Brew.Fire).Name} · còn {Fmt.Num(t.Brew.Days)} ngày" : "Lò đang trống", 15, on ? "#ffd08a" : INK)));
            cap.style.position = Position.Absolute; cap.style.left = 10; cap.style.top = 8; scene.Add(cap);
            var craft = Outline(Lbl($"Nghề luyện đan cấp {Fmt.Num(t.Craft)} ({Fmt.Num(t.CraftExp)}/{Fmt.Num(TL.EXP_NEED * t.Craft)} kinh nghiệm) · lò cấp {Fmt.Num(t.Furnace)} (+{Fmt.Num(TL.FURNACES[(int)t.Furnace - 1].Bonus)}%)", 13, INK));
            craft.style.position = Position.Absolute; craft.style.left = 10; craft.style.bottom = 8; craft.style.right = 10; craft.style.whiteSpace = WhiteSpace.Normal; scene.Add(craft);
            body.Add(scene);

            var box = new VisualElement(); box.style.marginTop = 6; body.Add(box);
            if (on)
            {
                var b = t.Brew; var r0 = TL.Recipe(b.Recipe);
                box.Add(GearUi.Dim($"Kết quả đã định lúc khai lò; xong sau {Fmt.Num(b.Days)} ngày Thế Lực. Hủy mẻ thì mất nguyên liệu, không có kinh nghiệm.", 13));
                box.Add(Confirm("huy_me", $"Hủy mẻ {r0.Name}", "Bấm lần nữa: hủy mẻ, mất nguyên liệu", () => g.TlBrewCancel()));
                return;
            }
            // Đan phương
            var rr = Row(true); rr.Add(Lbl("Đan phương:", 13, DIMC));
            foreach (var r in TL.RECIPES)
            {
                var rid = r.Id;
                if (t.Recipes.Contains(rid)) rr.Add(Btn($"{r.Name} (cấp {r.Tier})", Act(() => recipe = rid), recipe == rid ? "#2f6b5a" : "#2a221a", 13));
                else rr.Add(Btn($"Học {r.Name} ({Fmt.Num(r.Buy)} linh thạch)", Do(() => g.TlBuyRecipe(rid), $"Đã học đan phương {r.Name}."), "#3a2a1a", 13));
            }
            box.Add(rr);
            if (!t.Recipes.Contains(recipe)) recipe = "hoi_khi_dan";
            var rd = TL.Recipe(recipe); var mc = TL.Crop(rd.Main.Crop);
            // Bậc chủ dược
            var gr = Row(true); gr.Add(Lbl($"Chủ dược {mc.Name} ×{rd.Main.N}:", 13, DIMC));
            for (int k = 0; k < TL.GRADES.Length; k++)
            {
                int kk = k; double have = g.TlCount(TL.HerbKey(mc.Id, k));
                gr.Add(Btn($"{TL.GRADES[k].Name} ({Fmt.Num(have)})", Act(() => grade = kk), grade == k ? "#2f6b5a" : have >= rd.Main.N ? "#2a221a" : "#1c1712", 12));
            }
            box.Add(gr);
            if (rd.Others.Length > 0)
            {
                var parts = new List<string>(); foreach (var o in rd.Others) { var oc = TL.Crop(o.Crop); double hv = 0; for (int k = 0; k < TL.GRADES.Length; k++) hv += g.TlCount(TL.HerbKey(oc.Id, k)); parts.Add($"{oc.Name} ×{o.N} (có {Fmt.Num(hv)})"); }
                box.Add(GearUi.Dim("Nguyên liệu phụ, lấy bậc thấp trước: " + string.Join(", ", parts), 13));
            }
            var fr = Row(true); fr.Add(Lbl("Hỏa hầu:", 13, DIMC));
            foreach (var f in TL.FIRES) { var fid = f.Id; fr.Add(Btn($"{f.Name} ({(f.Rate >= 0 ? "+" : "")}{Fmt.Num(f.Rate)}% tỷ lệ, +{Fmt.Num(f.Pts)} điểm phẩm)", Act(() => fire = fid), fire == fid ? "#2f6b5a" : "#2a221a", 12)); }
            box.Add(fr);
            var (rate, qs) = g.TlOdds(recipe, grade, fire);
            var odds = new List<string>(); for (int k = 0; k < qs.Length; k++) odds.Add($"{TL.QUALS[k].Name} {Math.Round(qs[k] * 100)}%");
            box.Add(UseBold(Lbl($"Tỷ lệ thành {Fmt.Num(rate)}% · {string.Join(" · ", odds)}", 14, "#ffe08a")));
            double help = g.TlHelpBonus(); if (help > 0) box.Add(GearUi.Dim($"Đã gồm +{Fmt.Num(help)}% của đệ tử phụ luyện.", 12));
            var go = Row(true);
            var why = g.TlBrewWhy(recipe, grade, fire);
            var open = UiArt.Gold($"Khai lò ({rd.Days} ngày, {rd.Out} viên)", Do(() => g.TlBrewStart(recipe, grade, fire), "Đã khai lò."), 32, 14);
            open.SetEnabled(why == null); if (why != null) open.style.opacity = 0.45f; go.Add(open);
            if (t.Furnace < TL.FURNACES.Length && !TL.FURNACES[(int)t.Furnace].Locked)
                go.Add(Btn($"Nâng lò cấp {TL.FURNACES[(int)t.Furnace].Lvl} ({Fmt.Num(TL.FURNACES[(int)t.Furnace].Price)} linh thạch, +{Fmt.Num(TL.FURNACES[(int)t.Furnace].Bonus)}%)", Do(() => g.TlUpgradeFurnace()), "#3a2a1a", 12));
            box.Add(go);
            if (why != null) box.Add(GearUi.Dim(why, 13));
        }

        /* ---------------- Đệ tử ---------------- */

        void Disciples(Game g, TlState t, VisualElement body)
        {
            var lv = TL.Level(t.Lvl);
            body.Add(UseBold(Lbl($"Đệ tử {t.Disciples.Count}/{lv.Disciples} · lương {Fmt.Num(TL.WAGE)} linh thạch mỗi ngày mỗi người, trả theo thứ tự vào", 14, INK)));
            if (t.Disciples.Count == 0) body.Add(GearUi.Dim("Chưa có đệ tử. Chiêu mộ ở Người giới thiệu bang phái (Tuyền Châu, Biện Kinh, Thành Đô).", 13));
            foreach (var d in t.Disciples) body.Add(DiscCard(g, t, d, false));
            body.Add(Head("Ứng viên"));
            var rec = g.TlRecruiterHere(); bool near = g.TlNearRecruiter();
            if (!near)
            {
                var r = Row(true);
                r.Add(Lbl(rec != null ? $"Lại gần {rec.Name} mới chiêu mộ được." : "Chiêu mộ ở Người giới thiệu bang phái tại Tuyền Châu, Biện Kinh hoặc Thành Đô.", 13, WARN));
                if (rec != null) { var nid = rec.Id; r.Add(Btn("Đi tới", () => { g.GoNpc(nid); Host.Close(); }, "#3a2a1a", 13)); }
                body.Add(r);
            }
            body.Add(GearUi.Dim($"Ứng viên mới sau {Fmt.Num(Math.Max(0, t.Refresh - t.Day))} ngày.", 12));
            if (t.Candidates.Count == 0) body.Add(GearUi.Dim("Hết ứng viên đợt này.", 13));
            foreach (var d in t.Candidates) body.Add(DiscCard(g, t, d, true, near));
        }

        VisualElement DiscCard(Game g, TlState t, TlDisciple d, bool cand, bool near = false)
        {
            var card = Row(); card.style.alignItems = Align.FlexStart; card.style.marginTop = 6; card.style.paddingTop = card.style.paddingBottom = 6;
            card.style.paddingLeft = card.style.paddingRight = 8; card.style.backgroundColor = C("#000000", 0.3f); Radius(card, 8);
            var av = new VisualElement(); av.style.width = 56; av.style.height = 56; av.style.flexShrink = 0; av.style.marginRight = 10;
            av.style.backgroundImage = new StyleBackground(TheLucArt.Tex(d.Female ? "de_tu_nu" : "de_tu_nam")); av.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit;
            card.Add(av);
            var col = new VisualElement(); col.style.flexGrow = 1; col.style.flexShrink = 1; col.style.minWidth = 0; card.Add(col);
            var loyalCol = d.Loyal < TL.LOYAL_WARN ? "#ff8a76" : INK;
            col.Add(UseBold(Lbl(d.Name + (cand ? $" · phí {Fmt.Num(TL.RecruitFee(d.Root, d.Wit, d.Body))} linh thạch" : ""), 15, "#ffe6a8")));
            col.Add(Lbl($"Linh căn {Fmt.Num(d.Root)} · Ngộ tính {Fmt.Num(d.Wit)} · Thể lực {Fmt.Num(d.Body)}", 13, INK));
            if (cand)
            {
                var b = Btn("Chiêu mộ", Do(() => g.TlRecruit(d.Id), $"Đã chiêu mộ {d.Name}."), "#2d3a22", 13); b.SetEnabled(near);
                col.Add(b); return card;
            }
            var job = TL.Job(d.Job);
            string st = d.Hurt > 0 ? $"Bị thương, nghỉ thêm {Fmt.Num(d.Hurt)} ngày" : $"Đang {job.Name.ToLowerInvariant()}";
            // Trồng trọt: người vào trước chăm ô 1 tới 4, người sau ô 5 tới 8 (chỉ tính người không bị thương)
            if (d.Job == "trong" && d.Hurt <= 0)
            {
                int k = 0; foreach (var x in t.Disciples) { if (x == d) break; if (x.Job == "trong" && x.Hurt <= 0) k++; }
                int a = k * TL.FARM_PLOTS + 1, b = Math.Min(t.Plots.Count, (k + 1) * TL.FARM_PLOTS);
                st += a <= b ? $" ô {a} tới {b}" : " (không còn ô để chăm)";
            }
            if (d.NextJob != null) st += $" · từ ngày sau: {TL.Job(d.NextJob).Name.ToLowerInvariant()}";
            col.Add(Lbl($"Trung thành {Fmt.Num(d.Loyal)}/{Fmt.Num(TL.LOYAL_MAX)}" + (d.Loyal < TL.LOYAL_WARN ? " · sắp bỏ đi!" : "") + $" · {st}", 13, loyalCol));
            var jr = Row(true);
            foreach (var j in TL.JOBS) { var jid = j.Id; bool cur = (d.NextJob ?? d.Job) == jid; var jb = Btn(j.Name, Do(() => g.TlSetJob(d.Id, jid)), cur ? "#2f6b5a" : "#2a221a", 12); jb.tooltip = j.Desc; jr.Add(jb); }
            col.Add(jr);
            col.Add(GearUi.Dim(TL.Job(d.NextJob ?? d.Job).Desc + ".", 12));
            var gr = Row(true);
            foreach (var r in TL.RECIPES)
            {
                // Thưởng viên phẩm thấp nhất đang có của mỗi loại đan
                string key = null; for (int q = 0; q < TL.QUALS.Length && key == null; q++) if (g.TlCount(TL.PillKey(r.Id, q)) >= 1) key = TL.PillKey(r.Id, q);
                if (key == null) continue;
                var k2 = key; gr.Add(Btn($"Thưởng {r.Name} (+{Fmt.Num(r.Gift)})", Do(() => g.TlGift(d.Id, k2)), "#3a3014", 12));
            }
            gr.Add(Confirm("roi" + d.Id, "Cho rời đi", $"Bấm lần nữa: {d.Name} rời Thế Lực", () => g.TlDismiss(d.Id)));
            col.Add(gr);
            return card;
        }

        /* ---------------- Kho ---------------- */

        void Store(Game g, TlState t, VisualElement body)
        {
            var keys = t.Store.Keys(); keys.Sort(string.CompareOrdinal);
            if (keys.Count == 0) body.Add(GearUi.Dim("Kho trống.", 13));
            var grid = Row(true);
            foreach (var k in keys)
            {
                var key = k; bool sel = selKey == key;
                var cell = new VisualElement { pickingMode = PickingMode.Position }; cell.style.width = 86; cell.style.height = 104; cell.style.marginRight = 6; cell.style.marginBottom = 6;
                cell.style.backgroundColor = C(sel ? "#2f6b5a" : "#000000", sel ? 0.7f : 0.35f); Radius(cell, 8); cell.style.alignItems = Align.Center;
                var ic = new VisualElement { pickingMode = PickingMode.Ignore }; ic.style.width = 56; ic.style.height = 56; ic.style.marginTop = 4;
                ic.style.backgroundImage = new StyleBackground(TheLucArt.Item(key)); ic.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit; cell.Add(ic);
                var nm = Lbl(TL.ItemName(key), 11, INK); nm.style.whiteSpace = WhiteSpace.Normal; nm.style.unityTextAlign = TextAnchor.UpperCenter; nm.pickingMode = PickingMode.Ignore; cell.Add(nm);
                var cnt = Outline(UseBold(Lbl("×" + Fmt.Num(t.Store[key]), 13, "#ffe08a"))); cnt.style.position = Position.Absolute; cnt.style.right = 4; cnt.style.top = 2; cnt.pickingMode = PickingMode.Ignore; cell.Add(cnt);
                cell.AddManipulator(new Clickable(Act(() => selKey = key)));
                grid.Add(cell);
            }
            body.Add(grid);
            if (selKey != null && t.Store[selKey] >= 1)
            {
                var key = selKey; double have = t.Store[key], price = TL.SellPrice(key);
                var r = Row(true);
                r.Add(UseBold(Lbl($"{TL.ItemName(key)} ×{Fmt.Num(have)}", 14, INK)));
                if (price > 0)
                {
                    r.Add(Btn($"Bán 1 ({Fmt.Num(price)})", Do(() => g.TlSell(key, 1)), "#3a2a1a", 12));
                    if (have > 1) r.Add(Btn($"Bán hết ({Fmt.Num(price * have)})", Do(() => g.TlSell(key, have)), "#3a2a1a", 12));
                }
                var (rid, _) = TL.Split(key);
                if (Array.IndexOf(TL.BAG_RECIPES, rid) >= 0) r.Add(Btn("Lấy 1 ra túi", Do(() => g.TlTakeOut(key, 1), "Đã cất vào túi đồ."), "#2d3a22", 12));
                body.Add(r);
            }
            body.Add(Head("Mua hạt"));
            var sr = Row(true);
            foreach (var c in TL.CROPS)
            {
                var cid = c.Id;
                sr.Add(Btn($"Mua 1 {c.Name} ({Fmt.Num(c.Seed)})", Do(() => g.TlBuySeed(cid, 1)), "#2a221a", 12));
                sr.Add(Btn($"Mua 5 ({Fmt.Num(c.Seed * 5)})", Do(() => g.TlBuySeed(cid, 5)), "#2a221a", 12));
            }
            body.Add(sr);
            var ab = Row(true);
            ab.Add(Lbl("Đệ tử tự mua hạt khi hết:", 13, DIMC));
            ab.Add(Btn(t.AutoBuy ? "Đang bật" : "Đang tắt", Act(() => g.TlSetAutoBuy(!t.AutoBuy)), t.AutoBuy ? "#2f6b5a" : "#4a2a1a", 12));
            body.Add(ab);
        }

        /* ---------------- Thế Lực: tổng quan, nhật ký ---------------- */

        void Overview(Game g, TlState t, VisualElement body)
        {
            var lv = TL.Level(t.Lvl);
            body.Add(UseBold(Lbl($"Thế Lực cấp {Fmt.Num(t.Lvl)} · {lv.Plots} ô Linh Điền · tối đa {lv.Disciples} đệ tử · uy vọng {Fmt.Num(t.Uy)}", 15, "#ffe6a8")));
            double wage = TL.WAGE * t.Disciples.Count;
            body.Add(Lbl($"Chi mỗi ngày: lương {Fmt.Num(wage)} linh thạch ({t.Disciples.Count} đệ tử). Linh thạch hiện có đủ trả {(wage > 0 ? Fmt.Num(Math.Floor(t.Lt / wage)) + " ngày" : "mãi")}.", 13, INK));
            if (t.Lvl < TL.LEVELS.Length)
            {
                var n = TL.LEVELS[(int)t.Lvl];
                if (n.Locked) body.Add(GearUi.Dim($"Cấp {n.Lvl} chưa mở ở bản này.", 13));
                else
                {
                    var why = g.TlLevelUpWhy();
                    var b = UiArt.Gold($"Lên cấp {n.Lvl}: {Fmt.Num(n.Fee)} linh thạch, cần {Fmt.Num(n.Uy)} uy vọng", Do(() => g.TlLevelUp(), $"Thế Lực đã lên cấp {n.Lvl}."), 30, 13);
                    b.SetEnabled(why == null); if (why != null) b.style.opacity = 0.45f; body.Add(b);
                    if (why != null) body.Add(GearUi.Dim(why, 13));
                }
            }
            body.Add(GearUi.Dim("Uy vọng: luyện thành một mẻ +1, Thượng phẩm thêm +3, Cực phẩm thêm +10, chiêu mộ một đệ tử +5.", 12));
            body.Add(Head("Nhật ký 30 ngày"));
            if (t.Log.Count == 0) body.Add(GearUi.Dim("Chưa có gì.", 13));
            for (int i = t.Log.Count - 1, shown = 0; i >= 0 && shown < 80; i--, shown++)
            {
                var l = t.Log[i];
                var row = Lbl($"Ngày {Fmt.Num(l.Day)} · {l.Text}", 13, l.Kind == "dan" ? "#ffd08a" : l.Kind == "detu" ? "#c8e0ff" : l.Kind == "kho" ? "#e8c46a" : INK);
                row.style.whiteSpace = WhiteSpace.Normal; body.Add(row);
            }
        }
    }
}
