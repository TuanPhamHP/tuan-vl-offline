using System.Collections.Generic;
using System.Runtime.CompilerServices;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Túi đồ (p_bag của panels.ts, giao-dien/trang-bi.md mục 2): hàng tiền tệ, dược phẩm, tab lọc theo ô, lưới ô tranh 48 chỗ
    /// (ô trống mờ), bấm ô thì cột phải hiện hai thẻ cạnh nhau (đang mặc | đồ mới) kèm nút Mặc, Bán, Phân giải.
    /// Màn hình rộng thì bảng Nhân vật mở kèm bên trái (PanelHost). Dạng tờ (điện thoại) là tab cạnh Nhân vật: cửa sổ gọn chỉ có
    /// lưới ô, chạm một món thì rộng thêm cột thẻ đồ với nút Mặc, Bán, Phân giải ghim ở đáy (RenderSheet).
    /// Món hàng cửa hàng linh thạch đang có (c.Mats) hiện thành một dải ô cạnh dải dược phẩm; chạm thì xem thẻ, món dùng được có nút "Dùng".
    /// </summary>
    public sealed class BagPanel : GearPanelBase
    {
        public override string Id => "bag";
        public override string Title => "Túi đồ";
        public override Key? Hotkey => Key.B;
        public override float Width => 1080;
        public override float MinWidth => 760;
        public override string Companion => "char";
        public override bool CompanionFirst => true;
        public override bool Themed => true;
        public override bool SheetFill => true;
        public override bool Dense => true;
        /// <summary>
        /// Dạng tờ là cửa sổ gọn giữa màn như túi đồ của game kiếm hiệp trên điện thoại (chủ dự án 19/12/2026): chỉ lưới ô khi chưa chọn
        /// món nào, chọn một món thì rộng thêm cột thẻ đồ. Màn dọc thì rộng theo màn, thẻ đồ nằm dưới lưới.
        /// </summary>
        public override UnityEngine.Vector2 SheetBox => Tall ? new UnityEngine.Vector2(0, Viewing ? S_TH : S_H) : new UnityEngine.Vector2(Viewing ? S_W + 8 + S_CARD : S_W, S_H);
        /// <summary>Đang xem thẻ của một món đồ, một bình thuốc hoặc một món hàng: cửa sổ tờ rộng thêm cột thẻ</summary>
        bool Viewing => sel != null || potSel != null || goodsSel != null;

        const float CELL = 64, CMP_W = 476, CUR_W = 196, NEW_W = 250;
        /// <summary>
        /// Dạng tờ (đơn vị tờ, PanelHost.SHEET_PX px CSS mỗi đơn vị): ô 46 (khoảng 37 px), S_COLS ô mỗi hàng, cột thẻ đồ, nút hành
        /// động cao 36; S_W, S_H là cỡ khung khi chỉ có lưới, S_TH là chiều cao màn dọc khi có thẻ đồ bên dưới.
        /// </summary>
        const float S_CELL = 46, S_CARD = 250, S_ACT = 36, S_GRID = S_COLS * (S_CELL + 4) + 18, S_W = S_GRID + 24, S_H = 420, S_TH = 660;
        const int S_COLS = 6;
        static readonly string[] S_TABS = { "Tất cả", "Vũ khí", "Mão", "Áo", "Hạ y", "Trang sức" };

        /// <summary>Chỉ cho công cụ chụp (DevShot): tự chọn món đầu túi để soi cột thẻ đồ</summary>
        public static bool DevPickFirst;
        /// <summary>Chỉ cho công cụ chụp: tự chọn món hàng này trong dải món hàng để soi thẻ và nút Dùng</summary>
        public static string DevGoods;
        Item sel;
        /// <summary>Dược phẩm đang xem thẻ ("hp3"); chọn món đồ thì bỏ chọn dược phẩm và ngược lại</summary>
        string potSel;
        /// <summary>Món hàng cửa hàng linh thạch đang xem thẻ (id trong Shops.HELD); mỗi lúc chỉ xem một trong ba loại</summary>
        string goodsSel;
        int tab;
        static readonly string[] TABS = { "Tất cả", "Vũ khí", "Mão", "Áo", "Hạ y", "Trang sức" };
        /// <summary>Loại món của từng tab (đồ JX2, 22/12/2026): hai ô trang sức nhận cùng loại món Slot "ring"</summary>
        static readonly string[] TAB_SLOT = { null, "weapon", "helm", "armor", "pants", "ring" };

        /* Dấu ▲ (mạnh hơn đồ đang mặc) cần PowerWith, mỗi lần một lượt CalcStats. g.Rev đổi rất thường khi auto chạy,
           nên giữ kết quả theo từng món và chỉ tính lại khi thứ ảnh hưởng tới lực chiến đổi (cấp, phái, tiềm năng, võ công, đồ đang mặc). */
        readonly Dictionary<Item, bool> better = new Dictionary<Item, bool>();
        long betterSig;
        double powerNow;

        static long Sig(LacKiem.Sim.Char c)
        {
            unchecked
            {
                long h = (long)c.Lvl * 1000003 + (long)c.Rebirth * 7919 + (c.Sect?.GetHashCode() ?? 0);
                foreach (var kv in c.Attr) h = h * 31 + (long)kv.Value;
                if (c.Skills != null) foreach (var kv in c.Skills) h = h * 31 + kv.Key.GetHashCode() * 17 + (long)kv.Value;
                foreach (var k in Items.SLOTS)
                {
                    var it = c.Equip[k];
                    h = h * 31 + (it == null ? 0 : RuntimeHelpers.GetHashCode(it) * 13 + (long)it.Plus * 3 + (it.Dur > 0 ? 1 : 0));
                }
                return h;
            }
        }

        bool IsBetter(LacKiem.Sim.Char c, Item it)
        {
            if (better.TryGetValue(it, out var b)) return b;
            b = Chars.PowerWith(c, it) > powerNow; better[it] = b; return b;
        }

        void SyncBetter(LacKiem.Sim.Char c)
        {
            long s = Sig(c);
            if (s != betterSig || better.Count > c.Bag.Count + 16) { better.Clear(); betterSig = s; powerNow = Chars.CharPower(c); }
        }

        void PickPot(string k, int t)
        {
            string id = k + t; potSel = potSel == id ? null : id; sel = null; goodsSel = null; Msg = null; Note = null; Host.Refresh();
        }

        /// <summary>Chuột phải lên ô yếu quyết: khảm ngay vào cuốn đang mang như JX2 (điện thoại dùng nút Khảm trên thẻ)</summary>
        void JueRight(Game g, string id)
        {
            int j = Jx2Books.JueOfKey(id); if (j <= 0) return;
            string why = g.JueWhy(j);
            if (why != null || !g.JueInsert(j)) Fail(why ?? "Chưa khảm được lúc này.");
            else Note = $"Đã khảm {Jx2Books.Jue(j).Name}. Xem ở tab Mật tịch của bảng Võ công.";
            Host.Refresh();
        }

        void PickGoods(string id)
        {
            goodsSel = goodsSel == id ? null : id; sel = null; potSel = null; Msg = null; Note = null; Host.Refresh();
        }

        /// <summary>
        /// Thẻ của món hàng đang chọn. Món dùng được (hai món đan ủy thác) có nút "Dùng" gọi Game.UseGoods: mỗi viên cộng 8 giờ vào
        /// quỹ thời gian ủy thác. Món khác chỉ có dòng công dụng trên thẻ.
        /// </summary>
        VisualElement GoodsCard(Game g, float w)
        {
            string id = goodsSel; Button use = null;
            // Túi: "Dùng" mở một túi, "Mở hết" khi có từ hai túi cùng loại; kết quả hiện ở màn mở túi (PouchOpen)
            if (Pouches.IsPouch(id))
            {
                void Open(bool all)
                {
                    string why = g.OpenPouchWhy(id); if (why != null) { Fail(why); Host.Refresh(); return; }
                    PouchOpen.Show(Body, g, id, all);
                }
                var one = Btn("Dùng", () => Open(false), "#2d3a22", 14);
                return g.C.Mats[id] >= 2 ? GearUi.GoodsCard(g, id, w, one, Btn("Mở hết", () => Open(true), "#3a3222", 14)) : GearUi.GoodsCard(g, id, w, one);
            }
            // Hạt giống: "Trồng" ở chỗ đang đứng (Game.Plant); kèm số cây còn trồng được hôm nay
            if (Plants.IsSeed(id))
            {
                var pd = Plants.OfSeed(id);
                var plant = Btn($"Trồng (còn {Fmt.Num(g.PlantLeft(pd.Id))}/{Fmt.Num(pd.DayCap)} hôm nay)", Act(() =>
                {
                    string why = g.PlantWhy(pd.Id);
                    if (why != null || !g.Plant(pd.Id)) { Fail(why ?? "Chưa trồng được lúc này."); return; }
                    Note = $"Đã gieo {ItemLooks.Goods(id).Name}. Đóng bảng để xem cây; chín thì lại gần và bấm Thu hoạch.";
                }), "#2d3a22", 14);
                return GearUi.GoodsCard(g, id, w, plant);
            }
            // Yếu quyết JX2: "Khảm" vào trang trống đầu tiên của cuốn đang mang (Game.JueInsert); chuột phải ở tab Mật tịch cũng khảm
            int jue = Jx2Books.JueOfKey(id);
            if (jue > 0)
                return GearUi.GoodsCard(g, id, w, Btn("Khảm", Act(() =>
                {
                    string why = g.JueWhy(jue);
                    if (why != null || !g.JueInsert(jue)) { Fail(why ?? "Chưa khảm được lúc này."); return; }
                    Note = $"Đã khảm {Jx2Books.Jue(jue).Name}. Xem ở tab Mật tịch của bảng Võ công.";
                }), "#5a3a18", 14));
            if (Shops.Usable(id))
                use = Btn("Dùng", Act(() =>
                {
                    string why = g.UseGoodsWhy(id);
                    if (why != null || !g.UseGoods(id)) { Fail(why ?? "Chưa dùng được lúc này."); return; }
                    if (Jx2Books.Usable(id)) { Note = id == Jx2Books.K_TU_CHAN ? $"Tu vi {Fmt.Num(g.C.TuVi)} / {Fmt.Num(g.TuViMax)}." : "Tọa thiền ở tab Mật tịch của bảng Võ công để hưởng Nhân sâm."; return; }
                    double left = g.OfflineLeft(out double dai);
                    Note = $"Đã dùng {ItemLooks.Goods(id).Name}. Thời gian ủy thác còn {Fmt.Dur(left)}" + (dai >= 1 ? $", trong đó Đại Bạch Câu Hoàn {Fmt.Dur(dai)}." : ".");
                }), "#2d3a22", 14);
            return GearUi.GoodsCard(g, id, w, use);
        }

        /// <summary>Thẻ của dược phẩm đang chọn, nút Uống dùng đúng phẩm cấp đó (Game.UsePot)</summary>
        VisualElement PotCard(Game g, float w)
        {
            string k = potSel.Substring(0, 2); int t = potSel[2] - '0';
            var have = g.C.Pots[k]; bool any = have != null && t < have.Count && have[t] > 0;
            var drink = any ? Btn("Uống", Act(() => { if (!g.UsePot(k, t)) Fail("Chưa uống được lúc này: đang chờ uống lại hoặc đã đầy."); }), "#2d3a22", 14) : null;
            return GearUi.PotCard(g, k, t, w, drink);
        }

        public override void Render(Game g)
        {
            var c = g.C; Theme.Use(c.Sect); var tone = Theme.Cur;
            if (sel != null && !c.Bag.Contains(sel)) sel = null;
            // Dùng hết viên cuối thì bỏ chọn món hàng đó
            if (goodsSel != null && g.GoodsHave(goodsSel, false) < 1 && g.GoodsHave(goodsSel, true) < 1 && !(g.C.Mats[goodsSel] >= 1)) goodsSel = null;
            if (DevPickFirst && sel == null && c.Bag.Count > 0) sel = c.Bag[0];
            if (DevGoods != null && sel == null && potSel == null) goodsSel = DevGoods;
            SyncBetter(c);
            if (Sheet) { RenderSheet(g); return; }

            /* ---- Tiền tệ, dược phẩm ---- */
            var top = Row(true); top.style.justifyContent = Justify.SpaceBetween; top.style.alignItems = Align.FlexStart;
            top.Add(GearUi.Wallet(g));
            var pots = GearUi.PotStrip(g, 30, potSel, PickPot); pots.style.justifyContent = Justify.FlexEnd; top.Add(pots);
            Body.Add(top);
            // Món hàng cửa hàng linh thạch đang có (đan ủy thác, vật phẩm mật tịch…): một dải ô như dải dược phẩm
            var goods = GearUi.GoodsStrip(g, 34, goodsSel, PickGoods, id => JueRight(g, id));
            if (goods != null) { goods.style.marginTop = 4; Body.Add(goods); }

            // Nút thử giao diện: lấy mọi món đã có tranh (lệnh Game.TestKit)
            var test = Row(); test.style.justifyContent = Justify.FlexEnd;
            test.Add(Btn("Lấy đồ (thử)", () => { g.TestKit(); g.TestPouches(); }, "#2a3a2a", 13));
            Body.Add(test);

            /* ---- Tab lọc và sức chứa ---- */
            var tabs = Row(); tabs.style.marginTop = 6; tabs.style.marginBottom = 8; tabs.style.borderBottomWidth = 1; tabs.style.borderBottomColor = Theme.Col(Theme.LINE);
            for (int i = 0; i < TABS.Length; i++) { int k = i; tabs.Add(GearUi.Tab(TABS[i], tab == i, () => { tab = k; Host.Refresh(); })); }
            var fill = GearUi.El(); fill.style.flexGrow = 1; tabs.Add(fill);
            tabs.Add(Lbl($"{Fmt.Num(c.Bag.Count)}/{Fmt.Num(Chars.BAG_MAX)} ô", 12, c.Bag.Count >= Chars.BAG_MAX ? Theme.NG : Theme.TX3, true));
            Body.Add(tabs);

            /* ---- Lưới ô | thẻ đồ ---- */
            var cols = GearUi.Cols(); cols.style.flexGrow = 1;
            var left = GearUi.ScrollMax(500); left.style.flexGrow = 1; left.style.flexShrink = 1; left.style.minWidth = CELL * 4 + 20; left.style.marginRight = 10;
            var grid = Row(true); grid.style.alignItems = Align.FlexStart;
            string slot = TAB_SLOT[System.Math.Min(tab, TAB_SLOT.Length - 1)]; int shown = 0;
            foreach (var it in c.Bag)
            {
                if (slot != null && it.Slot != slot) continue;
                var x = it; shown++;
                grid.Add(GearUi.Cell(g, it, it == sel, IsBetter(c, it), () => { sel = sel == x ? null : x; potSel = null; goodsSel = null; Msg = null; Note = null; Host.Refresh(); }, CELL));
            }
            // Ô trống: số chỗ còn lại trong túi
            int free = Chars.BAG_MAX - c.Bag.Count;
            for (int i = 0; i < free; i++) grid.Add(GearUi.EmptyCell(CELL));
            left.Add(grid);
            if (shown == 0 && slot != null) { var l = Lbl("Không có món nào thuộc loại này.", 12, Theme.TX3); l.style.marginTop = 4; left.Insert(0, l); }
            cols.Add(left);

            var right = GearUi.ScrollMax(540); right.style.width = CMP_W; right.style.flexShrink = 0;
            if (sel != null) Detail(g, right, sel);
            else if (potSel != null) right.Add(PotCard(g, 300));
            else if (goodsSel != null) right.Add(GoodsCard(g, 300));
            else Hint(right, c.Bag.Count == 0 ? "Túi trống. Đánh quái để nhặt đồ." : "Chọn một món trong túi để xem thẻ đồ và so với món cùng ô đang mặc.");
            cols.Add(right);
            Body.Add(cols);

            /* ---- Chú thích dấu ---- */
            var leg = Row(true); leg.style.marginTop = 6;
            leg.Add(Lbl("▲ mạnh hơn đồ đang mặc     ", 11, Theme.OK));
            leg.Add(Lbl("⚠ chưa có hiệu lực     ", 11, Theme.BON));
            leg.Add(Lbl("+n cường hóa     ", 11, Theme.TX2));
            if (!g.Near("merchant")) leg.Add(Lbl("Bán đồ: đứng gần Thương nhân.", 11, Theme.TX4));
            Body.Add(leg);
            AddMsg();
        }

        /* =================== Dạng tờ (điện thoại) =================== */

        /// <summary>
        /// Cửa sổ gọn: hàng lọc ngang, lưới ô cuộn, đáy là sức chứa, tiền tệ, dược phẩm; chọn một món (hoặc một bình thuốc) thì thêm
        /// cột thẻ đồ bên phải (màn dọc: bên dưới) với nút Mặc, Bán, Phân giải ghim ở đáy.
        /// </summary>
        void RenderSheet(Game g)
        {
            var c = g.C; bool tall = Tall, detail = Viewing;
            var root = GearUi.El(); root.style.flexDirection = tall ? FlexDirection.Column : FlexDirection.Row;
            root.style.flexGrow = 1; root.style.flexShrink = 1; root.style.minHeight = 0; root.style.alignItems = Align.Stretch;

            /* ---- Cột lưới ---- */
            var mid = GearUi.El(); mid.style.flexShrink = tall ? 1 : 0; mid.style.minHeight = 0;
            if (tall) mid.style.flexGrow = 1; else mid.style.width = S_GRID;
            var tabs = Row(true); tabs.style.marginBottom = 4; tabs.style.flexShrink = 0;
            for (int i = 0; i < S_TABS.Length; i++) { int k = i; tabs.Add(SheetTab(S_TABS[i], tab == i, () => { tab = k; Host.Refresh(); })); }
            mid.Add(tabs);
            var gsc = Scroll(); gsc.verticalScroller.style.width = 6; gsc.style.flexGrow = 1; gsc.style.flexShrink = 1; gsc.style.minHeight = 0;
            var grid = Row(true); grid.style.alignItems = Align.FlexStart;
            string slot = TAB_SLOT[System.Math.Min(tab, TAB_SLOT.Length - 1)]; int shown = 0;
            foreach (var it in c.Bag)
            {
                if (slot != null && it.Slot != slot) continue;
                var x = it; shown++;
                grid.Add(GearUi.Cell(g, it, it == sel, IsBetter(c, it), () => { sel = sel == x ? null : x; potSel = null; goodsSel = null; Msg = null; Note = null; Host.Refresh(); }, S_CELL));
            }
            int free = Chars.BAG_MAX - c.Bag.Count;
            for (int i = 0; i < free; i++) grid.Add(GearUi.EmptyCell(S_CELL));
            if (shown == 0 && slot != null) { var l = Lbl("Không có món nào thuộc loại này.", 12, Theme.TX3); l.style.marginBottom = 4; gsc.Add(l); }
            gsc.Add(grid);
            mid.Add(gsc);
            // Đáy: sức chứa và nút thử, tiền tệ, dược phẩm
            var foot = Row(); foot.style.flexShrink = 0; foot.style.marginTop = 4; foot.style.justifyContent = Justify.SpaceBetween; foot.style.alignItems = Align.Center;
            foot.Add(Lbl($"{Fmt.Num(c.Bag.Count)}/{Fmt.Num(Chars.BAG_MAX)} ô", 12, c.Bag.Count >= Chars.BAG_MAX ? Theme.NG : Theme.TX3, true));
            var test = Btn("Lấy đồ (thử)", () => { g.TestKit(); g.TestPouches(); }, "#2a3a2a", 11);
            test.style.height = 24; test.style.marginLeft = test.style.marginRight = 0; test.style.marginTop = test.style.marginBottom = 0; test.style.paddingLeft = test.style.paddingRight = 6; test.style.paddingTop = test.style.paddingBottom = 0; test.style.opacity = 0.8f;
            foot.Add(test);
            mid.Add(foot);
            // Tiền tệ gọn một dòng (chip to của bản máy tính chiếm mất hai hàng ô)
            var wal = Row(true); wal.style.flexShrink = 0; wal.style.marginTop = 3;
            wal.Add(Lbl(Fmt.Money(c.Money), 12, Theme.BON, true));
            var rest = Lbl($"Tinh thiết {Fmt.Num(c.Iron)}  ·  Linh thạch {Fmt.Num(c.LsT)}  ·  Khóa {Fmt.Num(c.LsK)}", 12, Theme.TX3); rest.style.marginLeft = 10; wal.Add(rest);
            mid.Add(wal);
            var pots = GearUi.PotStrip(g, 28, potSel, PickPot); pots.style.flexShrink = 0; pots.style.marginTop = 3; mid.Add(pots);
            var goods = GearUi.GoodsStrip(g, 28, goodsSel, PickGoods, id => JueRight(g, id));
            if (goods != null) { goods.style.flexShrink = 0; goods.style.marginTop = 1; mid.Add(goods); }
            root.Add(mid);

            /* ---- Cột thẻ đồ (chỉ khi đang xem một món hoặc một bình thuốc) ---- */
            if (detail)
            {
                var right = GearUi.El(); right.style.flexShrink = 0; right.style.minHeight = 0;
                if (tall) { right.style.height = 300; right.style.marginTop = 6; } else { right.style.width = S_CARD; right.style.marginLeft = 8; }
                var rsc = Scroll(); rsc.verticalScroller.style.width = 6; rsc.style.flexGrow = 1; rsc.style.flexShrink = 1; rsc.style.minHeight = 0;
                right.Add(rsc);
                float cw = S_CARD - 12;
                if (sel != null) SheetDetail(g, right, rsc, sel, cw);
                else if (potSel != null) rsc.Add(PotCard(g, cw));
                else
                {
                    // Thẻ món hàng: hạ tranh như thẻ đồ của tờ để dòng công dụng và nút Dùng lên màn đầu
                    GearUi.ArtScale = 0.6f;
                    try { rsc.Add(GoodsCard(g, cw)); } finally { GearUi.ArtScale = 1; }
                }
                root.Add(right);
            }
            Body.Add(root);
            AddMsg();
        }

        /// <summary>Nút lọc nhỏ nằm ngang: nút đang chọn nền và viền dưới màu nhấn</summary>
        static Button SheetTab(string text, bool on, System.Action fn)
        {
            var b = GearUi.Tab(text, on, fn);
            // Tám nút trên một hàng rộng S_GRID (318): chữ khoảng 200 cộng 8 × (lề trong 8 + lề phải 2) = 280, nên lề trong 4, lề phải 2
            b.style.height = 26; b.style.fontSize = 11; b.style.marginRight = 2; b.style.marginBottom = 3;
            b.style.paddingLeft = b.style.paddingRight = 4; b.style.paddingTop = b.style.paddingBottom = 0;
            b.style.borderBottomWidth = 2; b.style.borderBottomColor = on ? Theme.Col(Theme.Cur.Ac) : UnityEngine.Color.clear;
            b.style.backgroundColor = on ? Theme.Col(Theme.Cur.Ac, 0.12f) : Theme.Col(Theme.BG2, 0.6f);
            Radius(b, 3);
            return b;
        }

        /// <summary>Thẻ "Đồ mới" (chênh lệch so với đồ đang mặc) rồi thẻ "Đang mặc" thu gọn, cuộn chung; nút to ghim ở đáy cột</summary>
        void SheetDetail(Game g, VisualElement col, ScrollView sc, Item it, float cw)
        {
            var c = g.C; var cur = c.Equip[Items.EquipSlot(c.Equip, it)];
            double power = Chars.PowerWith(c, it) - powerNow;
            GearUi.ArtScale = 0.5f;
            try
            {
                sc.Add(GearUi.Card(g, it, cur != null ? "Đồ mới" : "Ô đang trống", false, true, cur, power, cw));
                if (cur != null) { var gap = GearUi.El(); gap.style.height = 8; sc.Add(gap); sc.Add(GearUi.Card(g, cur, "Đang mặc", true, false, null, null, cw)); }
            }
            finally { GearUi.ArtScale = 1; }
            var info = Lbl($"Phân giải được {Fmt.Num(Items.IronYield(it))} tinh thiết." + (g.Near("merchant") ? "" : " Muốn bán thì đứng gần Thương nhân."), 12, Theme.TX4);
            info.style.marginTop = 6; sc.Add(info);

            var acts = Row(); acts.style.flexShrink = 0; acts.style.marginTop = 6;
            void Add(Button b) { b.style.height = S_ACT; b.style.flexGrow = 1; b.style.flexBasis = 0; b.style.fontSize = 13; acts.Add(b); }
            Add(GearUi.BtnMain(cur != null ? "Mặc thay" : "Mặc", Act(() =>
            {
                g.Equip(it);
                if (c.Bag.Contains(it)) Fail("Không mặc được món này. " + (Chars.EquipWhy(c, it) ?? "")); else { sel = null; Note = "Đã mặc " + Items.ItemName(it) + "."; }
            })));
            if (g.Near("merchant"))
                Add(GearUi.BtnSub("Bán", Act(() =>
                {
                    double p = Items.SellPrice(it);
                    if (g.Sell(it)) { sel = null; Note = $"Đã bán, được {Fmt.Money(p)}."; } else Fail("Không bán được. Phải đứng gần Thương nhân.");
                })));
            Add(GearUi.BtnDanger("Phân giải", Act(() =>
            {
                double n = Items.IronYield(it);
                if (g.Dismantle(it)) { sel = null; Note = $"Phân giải xong, được {Fmt.Num(n)} tinh thiết."; } else Fail("Không phân giải được món này.");
            })));
            col.Add(acts);
        }

        static void Hint(VisualElement col, string t)
        {
            var box = GearUi.El(); GearUi.Bg(box, Theme.BG1, 0.8f); GearUi.Bd(box, Theme.Col(Theme.LINE)); Radius(box, 3);
            box.style.height = 220; box.style.justifyContent = Justify.Center; box.style.paddingLeft = box.style.paddingRight = 24;
            var l = Lbl(t, 13, Theme.TX3); l.style.unityTextAlign = UnityEngine.TextAnchor.MiddleCenter; box.Add(l);
            col.Add(box);
        }

        /// <summary>Hai thẻ cạnh nhau: trái "Đang mặc" thu gọn, mũi tên, phải "Đồ mới" đầy đủ kèm nút</summary>
        void Detail(Game g, VisualElement col, Item it)
        {
            var c = g.C; var cur = c.Equip[Items.EquipSlot(c.Equip, it)];
            var row = GearUi.Cols(); row.style.justifyContent = Justify.Center;

            if (cur != null) row.Add(GearUi.Card(g, cur, "Đang mặc", true, false, null, null, CUR_W));
            else
            {
                var e = GearUi.El(); e.style.width = CUR_W; e.style.height = 160; GearUi.Bg(e, Theme.BG1, 0.8f); GearUi.Bd(e, Theme.Col(Theme.LINE)); Radius(e, 3);
                e.style.justifyContent = Justify.Center;
                var h = GearUi.Cap("Đang mặc", Theme.TX3, 10); h.style.marginBottom = 6; e.Add(h);
                var l = Lbl("Ô " + Items.SLOT_NAME[it.Slot].ToLowerInvariant() + " đang trống", 12, Theme.TX4); l.style.unityTextAlign = UnityEngine.TextAnchor.MiddleCenter; e.Add(l);
                row.Add(e);
            }

            var mid = GearUi.El(); mid.style.width = 26; mid.style.alignItems = Align.Center; mid.style.marginTop = 120;
            mid.Add(Lbl("→", 20, Theme.TX3, true)); var sv = Lbl("so với", 9, Theme.TX4); sv.style.unityTextAlign = UnityEngine.TextAnchor.MiddleCenter; mid.Add(sv);
            row.Add(mid);

            var acts = new List<VisualElement>();
            acts.Add(GearUi.BtnMain(cur != null ? "Mặc thay" : "Mặc", Act(() =>
            {
                g.Equip(it);
                if (c.Bag.Contains(it)) Fail("Không mặc được món này. " + (Chars.EquipWhy(c, it) ?? "")); else { sel = null; Note = "Đã mặc " + Items.ItemName(it) + "."; }
            })));
            if (g.Near("merchant"))
                acts.Add(GearUi.BtnSub("Bán", Act(() =>
                {
                    double p = Items.SellPrice(it);
                    if (g.Sell(it)) { sel = null; Note = $"Đã bán, được {Fmt.Money(p)}."; } else Fail("Không bán được. Phải đứng gần Thương nhân.");
                })));
            acts.Add(GearUi.BtnDanger("Phân giải", Act(() =>
            {
                double n = Items.IronYield(it);
                if (g.Dismantle(it)) { sel = null; Note = $"Phân giải xong, được {Fmt.Num(n)} tinh thiết."; } else Fail("Không phân giải được món này.");
            })));
            double power = Chars.PowerWith(c, it) - powerNow;
            row.Add(GearUi.Card(g, it, cur != null ? "Đồ mới" : "Ô đang trống", false, true, cur, power, NEW_W, acts.ToArray()));
            col.Add(row);

            var info = Lbl($"Phân giải được {Fmt.Num(Items.IronYield(it))} tinh thiết." + (g.Near("merchant") ? "" : " Muốn bán thì đứng gần Thương nhân."), 11, Theme.TX4);
            info.style.marginTop = 6; info.style.unityTextAlign = UnityEngine.TextAnchor.MiddleRight; col.Add(info);
        }
    }
}
