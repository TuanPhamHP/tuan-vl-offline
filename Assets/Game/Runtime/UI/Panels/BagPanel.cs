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
    /// Màn hình rộng thì bảng Nhân vật mở kèm bên trái (PanelHost).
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

        const float CELL = 64, CMP_W = 476, CUR_W = 196, NEW_W = 250;

        Item sel;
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

        public override void Render(Game g)
        {
            var c = g.C; Theme.Use(c.Sect); var tone = Theme.Cur;
            if (sel != null && !c.Bag.Contains(sel)) sel = null;
            SyncBetter(c);

            /* ---- Tiền tệ, dược phẩm ---- */
            var top = Row(true); top.style.justifyContent = Justify.SpaceBetween; top.style.alignItems = Align.FlexStart;
            top.Add(GearUi.Wallet(g));
            var pots = GearUi.PotStrip(g, 30); pots.style.justifyContent = Justify.FlexEnd; top.Add(pots);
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
                grid.Add(GearUi.Cell(g, it, it == sel, IsBetter(c, it), () => { sel = sel == x ? null : x; Msg = null; Note = null; Host.Refresh(); }, CELL));
            }
            // Ô trống: số chỗ còn lại trong túi
            int free = Chars.BAG_MAX - c.Bag.Count;
            for (int i = 0; i < free; i++) grid.Add(GearUi.EmptyCell(CELL));
            left.Add(grid);
            if (shown == 0 && slot != null) { var l = Lbl("Không có món nào thuộc loại này.", 12, Theme.TX3); l.style.marginTop = 4; left.Insert(0, l); }
            cols.Add(left);

            var right = GearUi.ScrollMax(540); right.style.width = CMP_W; right.style.flexShrink = 0;
            if (sel != null) Detail(g, right, sel);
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
