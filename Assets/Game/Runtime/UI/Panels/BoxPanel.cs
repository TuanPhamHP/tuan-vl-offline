using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Rương ở Thủ khố (Sim/Game.Box.cs, Data/BoxRules): bên trái rương theo trang (35 ô một trang), bên phải túi đồ. Chạm món trong túi
    /// là gửi, chạm món trong rương là rút. Dưới là gửi, rút tiền và nút mở thêm trang bằng món mở rộng rương (BoxRules.KEY, mua ở Ngự Các).
    /// </summary>
    public sealed class BoxPanel : GearPanelBase
    {
        public override string Id => "box";
        public override string Title => "Thủ khố";
        public override bool InMenu => false;
        public override float Width => 980;
        const float CELL = 52;

        int page;

        public override void OnOpen(Game g) { base.OnOpen(g); page = 0; }

        public override void Render(Game g)
        {
            var c = g.C; string why = g.BoxWhy();
            Body.Add(GearUi.Say("Đồ gửi ở đây, Thủ khố ở thành nào cũng trả đúng món cho khách."));
            if (why != null) { var r = Row(true); r.Add(Lbl(why, 14, GearUi.RED)); Body.Add(r); }
            Body.Add(GearUi.Purse(g, false, false));

            var cols = Row(); cols.style.alignItems = Align.FlexStart; cols.style.marginTop = 6;
            /* ---- Rương ---- */
            var left = new VisualElement(); left.style.marginRight = 14; left.style.flexShrink = 0;
            int pages = (int)c.BoxPages; if (page >= pages) page = pages - 1;
            left.Add(Head($"Rương {Fmt.Num(c.Box.Count)}/{Fmt.Num(g.BoxCap)}"));
            var tabs = Row(true); tabs.style.marginBottom = 4;
            for (int i = 0; i < pages; i++) { int k = i; tabs.Add(GearUi.Tab("Trang " + (i + 1), page == i, () => { page = k; Host.Refresh(); })); }
            left.Add(tabs);
            // Mỗi trang 5 hàng × 7 ô như JX2: ô rộng CELL cộng lề phải 4 (GearUi.Cell, EmptyCell)
            var grid = Row(true); grid.style.width = (CELL + 4) * 7 + 2; grid.style.alignItems = Align.FlexStart;
            for (int i = page * BoxRules.PAGE; i < (page + 1) * BoxRules.PAGE; i++)
            {
                if (i < c.Box.Count)
                {
                    var it = c.Box[i];
                    grid.Add(GearUi.Cell(g, it, false, false, Act(() =>
                    {
                        if (g.BoxTake(it)) Note = "Đã rút " + Items.ItemName(it) + " về túi."; else Fail(g.BoxWhy() ?? "Túi đồ đã đầy.");
                    }), CELL));
                }
                else grid.Add(GearUi.EmptyCell(CELL));
            }
            left.Add(grid);
            // Mở thêm trang
            if (c.BoxPages < BoxRules.PAGES_MAX)
            {
                double next = c.BoxPages + 1, need = BoxRules.PageCost(next); string ew = g.BoxExpandWhy(), key = ItemLooks.Goods(BoxRules.KEY).Name;
                var er = Row(true); er.style.marginTop = 6;
                er.Add(GearUi.Disable(Btn($"Mở trang {Fmt.Num(next)}: {Fmt.Num(need)} {key}", Act(() =>
                {
                    if (g.BoxExpand()) Note = $"Đã mở trang {Fmt.Num(next)}."; else Fail(g.BoxExpandWhy() ?? "Không mở được.");
                }), "#3a2a3a", 12), ew == null));
                left.Add(er);
                left.Add(GearUi.Dim($"Đang có {Fmt.Num(g.BoxKeys)} {key}, mua ở Ngự Các.", 12));
            }
            cols.Add(left);

            /* ---- Túi đồ ---- */
            var right = new VisualElement(); right.style.flexGrow = 1; right.style.flexShrink = 1; right.style.minWidth = 0;
            right.Add(Head($"Túi đồ {Fmt.Num(c.Bag.Count)}/{Fmt.Num(Chars.BAG_MAX)}"));
            var sc = GearUi.ScrollMax(420);
            var bag = Row(true); bag.style.alignItems = Align.FlexStart;
            foreach (var it in new List<Item>(c.Bag))
            {
                var x = it;
                bag.Add(GearUi.Cell(g, it, false, false, Act(() =>
                {
                    if (g.BoxPut(x)) Note = "Đã gửi " + Items.ItemName(x) + " vào rương."; else Fail(g.BoxWhy() ?? "Rương đã đầy.");
                }), CELL));
            }
            if (c.Bag.Count == 0) bag.Add(GearUi.Dim("Túi trống.", 13));
            sc.Add(bag); right.Add(sc);
            right.Add(GearUi.Dim("Chạm món trong túi để gửi, chạm món trong rương để rút.", 12));
            cols.Add(right);
            Body.Add(cols);

            /* ---- Tiền ---- */
            double cap = BoxRules.MoneyCap(c.Lvl);
            Body.Add(Head($"Tiền gửi {Fmt.Money(c.BoxMoney)} (tối đa {Fmt.Money(cap)} ở cấp {Fmt.Num(c.Lvl)})"));
            var mr = Row(true);
            foreach (var (label, bac) in new[] { ("1 bạc", 1.0), ("10 bạc", 10.0), ("100 bạc", 100.0) })
            {
                double n = bac * Economy.DONG_PER_BAC;
                mr.Add(GearUi.Disable(Btn("Gửi " + label, Act(() => { double k = g.BoxPutMoney(n); if (k > 0) Note = "Đã gửi " + Fmt.Money(k) + "."; else Fail(g.BoxWhy() ?? "Không gửi được: hết tiền hoặc rương đã tới trần."); }), "#2d3a22", 12), c.Money > 0 && c.BoxMoney < cap));
            }
            mr.Add(GearUi.Disable(Btn("Gửi hết", Act(() => { double k = g.BoxPutMoney(c.Money); if (k > 0) Note = "Đã gửi " + Fmt.Money(k) + "."; else Fail(g.BoxWhy() ?? "Không gửi được."); }), "#2d3a22", 12), c.Money > 0 && c.BoxMoney < cap));
            mr.Add(GearUi.Disable(Btn("Rút hết", Act(() => { double k = g.BoxTakeMoney(c.BoxMoney); if (k > 0) Note = "Đã rút " + Fmt.Money(k) + "."; else Fail(g.BoxWhy() ?? "Không rút được."); }), "#3a2a1a", 12), c.BoxMoney > 0));
            Body.Add(mr);
            AddMsg();
        }
    }
}
