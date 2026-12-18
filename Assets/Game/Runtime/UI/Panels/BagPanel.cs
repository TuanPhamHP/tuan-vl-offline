using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Sim;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>Túi đồ (p_bag của panels.ts): lưới ô đồ, thẻ đồ so với món đang mặc, nút Mặc, Bán, Phân giải.</summary>
    public sealed class BagPanel : GearPanelBase
    {
        public override string Id => "bag";
        public override string Title => "Túi đồ";
        public override Key? Hotkey => Key.B;
        public override float Width => 820;

        Item sel;
        int tab;
        static readonly string[] TABS = { "Tất cả", "Vũ khí", "Nón", "Áo", "Giày", "Ngọc bội", "Nhẫn" };

        public override void Render(Game g)
        {
            var c = g.C; double now = Chars.CharPower(c);
            if (sel != null && !c.Bag.Contains(sel)) sel = null;

            Body.Add(GearUi.Purse(g));
            Body.Add(GearUi.PotLines(g));

            var top = Row(true); top.style.marginTop = 6; top.style.marginBottom = 4;
            top.Add(Lbl($"Túi {Fmt.Num(c.Bag.Count)}/{Fmt.Num(Chars.BAG_MAX)}  ", 14, c.Bag.Count >= Chars.BAG_MAX ? GearUi.RED : GearUi.GOLD, true));
            for (int i = 0; i < TABS.Length; i++) { int k = i; top.Add(GearUi.Toggle(TABS[i], tab == i, () => { tab = k; Host.Refresh(); })); }
            Body.Add(top);

            var cols = GearUi.Cols();
            var left = GearUi.ScrollMax(430); left.style.width = 500; left.style.flexGrow = 0;
            var grid = Row(true); grid.style.alignItems = Align.FlexStart;
            string slot = tab == 0 ? null : Items.SLOTS[tab - 1]; int shown = 0;
            foreach (var it in c.Bag)
            {
                if (slot != null && it.Slot != slot) continue;
                var x = it; shown++;
                grid.Add(GearUi.Cell(g, it, it == sel, GearUi.Better(c, it, now), () => { sel = sel == x ? null : x; Msg = null; Note = null; Host.Refresh(); }));
            }
            left.Add(grid);
            if (shown == 0) left.Add(GearUi.Dim(c.Bag.Count == 0 ? "Túi trống. Đánh quái để nhặt đồ." : "Không có món nào thuộc loại này.", 13));
            cols.Add(left);

            var right = GearUi.ScrollMax(430); right.style.width = 270; right.style.marginLeft = 8;
            if (sel != null) Detail(g, right, sel, now);
            else right.Add(GearUi.Dim("Chọn một món để xem thẻ đồ và so sánh với đồ đang mặc.", 13));
            cols.Add(right);
            Body.Add(cols);

            var leg = Row(true); leg.style.marginTop = 4;
            leg.Add(Lbl("▲ mạnh hơn đồ đang mặc    ", 12, GearUi.UP)); leg.Add(Lbl("⚠ chưa có hiệu lực", 12, GearUi.WARN));
            if (!g.Near("merchant")) leg.Add(Lbl("    Bán đồ: đứng gần Thương nhân.", 12, GearUi.DIM));
            Body.Add(leg);
            AddMsg();
        }

        void Detail(Game g, VisualElement col, Item it, double now)
        {
            var c = g.C; var cur = c.Equip[it.Slot];
            if (cur != null) col.Add(GearUi.Card(g, cur, "Đang mặc", true));
            var acts = new List<VisualElement>();
            acts.Add(Btn(cur != null ? "Mặc thay" : "Mặc", Act(() =>
            {
                g.Equip(it);
                if (c.Bag.Contains(it)) Fail("Không mặc được món này."); else { sel = null; Note = "Đã mặc " + Items.ItemName(it) + "."; }
            }), "#2d3a22", 13));
            if (g.Near("merchant"))
                acts.Add(Btn("Bán " + Fmt.Money(Items.SellPrice(it)), Act(() =>
                {
                    double p = Items.SellPrice(it);
                    if (g.Sell(it)) { sel = null; Note = $"Đã bán, được {Fmt.Money(p)}."; } else Fail("Không bán được. Phải đứng gần Thương nhân.");
                }), "#3a2a1a", 13));
            acts.Add(Btn($"Phân giải (+{Fmt.Num(Items.IronYield(it))} tinh thiết)", Act(() =>
            {
                double n = Items.IronYield(it);
                if (g.Dismantle(it)) { sel = null; Note = $"Phân giải xong, được {Fmt.Num(n)} tinh thiết."; } else Fail("Không phân giải được món này.");
            }), "#3a2020", 13));
            col.Add(GearUi.Card(g, it, cur != null ? "Đồ mới" : "Ô đang trống", false, true, cur, Chars.PowerWith(c, it) - now, acts.ToArray()));
        }
    }
}
