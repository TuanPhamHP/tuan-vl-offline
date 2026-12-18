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
    /// Màn hình rộng thì bảng Nhân vật mở kèm bên trái (PanelHost). Dạng tờ (điện thoại) là tab cạnh Nhân vật, ba cột:
    /// tab lọc dọc, lưới ô to, cột thẻ đồ với nút Mặc, Bán, Phân giải to ghim ở đáy (RenderSheet).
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

        const float CELL = 64, CMP_W = 476, CUR_W = 196, NEW_W = 250;
        /// <summary>Dạng tờ (đơn vị tờ, 1,1 px CSS): ô 60 (66 px), cột tab lọc, cột thẻ đồ, nút hành động 48 (53 px)</summary>
        const float S_CELL = 60, S_TABS = 88, S_CARD = 276, S_ACT = 48;

        Item sel;
        /// <summary>Dược phẩm đang xem thẻ ("hp3"); chọn món đồ thì bỏ chọn dược phẩm và ngược lại</summary>
        string potSel;
        int tab;
        static readonly string[] TABS = { "Tất cả", "Vũ khí", "Nón", "Áo", "Giày", "Ngọc bội", "Nhẫn" };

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
            string id = k + t; potSel = potSel == id ? null : id; sel = null; Msg = null; Note = null; Host.Refresh();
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
            SyncBetter(c);
            if (Sheet) { RenderSheet(g); return; }

            /* ---- Tiền tệ, dược phẩm ---- */
            var top = Row(true); top.style.justifyContent = Justify.SpaceBetween; top.style.alignItems = Align.FlexStart;
            top.Add(GearUi.Wallet(g));
            var pots = GearUi.PotStrip(g, 30, potSel, PickPot); pots.style.justifyContent = Justify.FlexEnd; top.Add(pots);
            Body.Add(top);

            // Nút thử giao diện: lấy mọi món đã có tranh (lệnh Game.TestKit)
            var test = Row(); test.style.justifyContent = Justify.FlexEnd;
            test.Add(Btn("Lấy đồ (thử)", () => g.TestKit(), "#2a3a2a", 13));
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
            string slot = tab == 0 ? null : Items.SLOTS[tab - 1]; int shown = 0;
            foreach (var it in c.Bag)
            {
                if (slot != null && it.Slot != slot) continue;
                var x = it; shown++;
                grid.Add(GearUi.Cell(g, it, it == sel, IsBetter(c, it), () => { sel = sel == x ? null : x; potSel = null; Msg = null; Note = null; Host.Refresh(); }, CELL));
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

        /// <summary>Ba cột lấp đầy tờ: tab lọc dọc | lưới ô cuộn | thẻ đồ cuộn, nút ghim ở đáy (khi chưa chọn: tiền tệ, dược phẩm, chú thích)</summary>
        void RenderSheet(Game g)
        {
            var c = g.C;
            var root = GearUi.Cols(); root.style.flexGrow = 1; root.style.flexShrink = 1; root.style.minHeight = 0; root.style.alignItems = Align.Stretch;

            /* ---- Cột tab lọc, nút thử nhỏ ở góc dưới ---- */
            var tcol = GearUi.El(); tcol.style.width = S_TABS; tcol.style.flexShrink = 0; tcol.style.marginRight = 8;
            var tsc = Scroll(); tsc.verticalScroller.style.width = 3;
            for (int i = 0; i < TABS.Length; i++) { int k = i; tsc.Add(SheetTab(TABS[i], tab == i, () => { tab = k; Host.Refresh(); })); }
            tcol.Add(tsc);
            var test = Btn("Lấy đồ (thử)", () => g.TestKit(), "#2a3a2a", 12);
            test.style.height = 32; test.style.marginLeft = test.style.marginRight = 0; test.style.paddingLeft = test.style.paddingRight = 4; test.style.opacity = 0.8f;
            tcol.Add(test);
            root.Add(tcol);

            /* ---- Lưới ô ---- */
            var mid = GearUi.El(); mid.style.flexGrow = 1; mid.style.flexShrink = 1; mid.style.minWidth = S_CELL * 3 + 24;
            var head = Row(); head.style.marginBottom = 6; head.style.justifyContent = Justify.SpaceBetween;
            head.Add(Lbl(TABS[tab], 15, Theme.Cur.Ac, true));
            head.Add(Lbl($"{Fmt.Num(c.Bag.Count)}/{Fmt.Num(Chars.BAG_MAX)} ô", 13, c.Bag.Count >= Chars.BAG_MAX ? Theme.NG : Theme.TX3, true));
            mid.Add(head);
            var gsc = Scroll(); gsc.verticalScroller.style.width = 8;
            var grid = Row(true); grid.style.alignItems = Align.FlexStart;
            string slot = tab == 0 ? null : Items.SLOTS[tab - 1]; int shown = 0;
            foreach (var it in c.Bag)
            {
                if (slot != null && it.Slot != slot) continue;
                var x = it; shown++;
                grid.Add(GearUi.Cell(g, it, it == sel, IsBetter(c, it), () => { sel = sel == x ? null : x; potSel = null; Msg = null; Note = null; Host.Refresh(); }, S_CELL));
            }
            int free = Chars.BAG_MAX - c.Bag.Count;
            for (int i = 0; i < free; i++) grid.Add(GearUi.EmptyCell(S_CELL));
            if (shown == 0 && slot != null) { var l = Lbl("Không có món nào thuộc loại này.", 13, Theme.TX3); l.style.marginBottom = 6; gsc.Add(l); }
            gsc.Add(grid);
            mid.Add(gsc);
            root.Add(mid);

            /* ---- Cột thẻ đồ ---- */
            var right = GearUi.El(); right.style.width = S_CARD; right.style.flexShrink = 0; right.style.marginLeft = 8;
            var rsc = Scroll(); rsc.verticalScroller.style.width = 6;
            right.Add(rsc);
            float cw = S_CARD - 14;
            if (sel != null) SheetDetail(g, right, rsc, sel, cw);
            else if (potSel != null)
            {
                var strip = GearUi.PotStrip(g, 34, potSel, PickPot); strip.style.marginBottom = 8; rsc.Add(strip);
                rsc.Add(PotCard(g, cw));
            }
            else
            {
                rsc.Add(GearUi.Wallet(g));
                var pots = GearUi.PotStrip(g, 34, potSel, PickPot); pots.style.marginTop = 4; pots.style.marginBottom = 8; rsc.Add(pots);
                Hint(rsc, c.Bag.Count == 0 ? "Túi trống. Đánh quái để nhặt đồ." : "Chạm một món trong túi để xem thẻ đồ và so với món cùng ô đang mặc.");
                rsc.Add(Lbl("▲ mạnh hơn đồ đang mặc", 12, Theme.OK));
                rsc.Add(Lbl("⚠ chưa có hiệu lực", 12, Theme.BON));
                rsc.Add(Lbl("+n cường hóa", 12, Theme.TX2));
                if (!g.Near("merchant")) rsc.Add(Lbl("Bán đồ: đứng gần Thương nhân.", 12, Theme.TX4));
            }
            root.Add(right);
            Body.Add(root);
            AddMsg();
        }

        /// <summary>Nút tab lọc dọc: cao 44, chữ to, tab đang chọn nền và vạch trái màu nhấn</summary>
        static Button SheetTab(string text, bool on, System.Action fn)
        {
            var b = GearUi.Tab(text, on, fn);
            b.style.height = 44; b.style.fontSize = 15; b.style.marginRight = 0; b.style.marginBottom = 3;
            b.style.unityTextAlign = UnityEngine.TextAnchor.MiddleLeft; b.style.paddingLeft = 10;
            b.style.borderBottomWidth = 0; b.style.borderLeftWidth = 3; b.style.borderLeftColor = on ? Theme.Col(Theme.Cur.Ac) : UnityEngine.Color.clear;
            b.style.backgroundColor = on ? Theme.Col(Theme.Cur.Ac, 0.12f) : Theme.Col(Theme.BG2, 0.6f);
            Radius(b, 3);
            return b;
        }

        /// <summary>Thẻ "Đồ mới" (chênh lệch so với đồ đang mặc) rồi thẻ "Đang mặc" thu gọn, cuộn chung; nút to ghim ở đáy cột</summary>
        void SheetDetail(Game g, VisualElement col, ScrollView sc, Item it, float cw)
        {
            var c = g.C; var cur = c.Equip[it.Slot];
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
            void Add(Button b) { b.style.height = S_ACT; b.style.flexGrow = 1; b.style.flexBasis = 0; b.style.fontSize = 15; acts.Add(b); }
            Add(GearUi.BtnMain(cur != null ? "Mặc thay" : "Mặc", Act(() =>
            {
                g.Equip(it);
                if (c.Bag.Contains(it)) Fail("Không mặc được món này."); else { sel = null; Note = "Đã mặc " + Items.ItemName(it) + "."; }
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
            var c = g.C; var cur = c.Equip[it.Slot];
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
                if (c.Bag.Contains(it)) Fail("Không mặc được món này."); else { sel = null; Note = "Đã mặc " + Items.ItemName(it) + "."; }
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
