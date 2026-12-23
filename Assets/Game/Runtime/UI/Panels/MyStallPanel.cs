using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Sạp của người chơi (docs/thiet-ke/giang-ho.md, vòng 5): mở sạp tại chỗ trong thành với bảng hiệu tự đặt, bày đồ trong túi theo giá
    /// thị trường (90, 100, 130%), thu về, dọn sạp. Bot ghé mua khi giá không quá 1,5 lần giá thị trường. Mở từ nút nhanh dưới ô chat.
    /// </summary>
    public sealed class MyStallPanel : GearPanelBase
    {
        public override string Id => "mystall";
        public override string Title => "Sạp của tôi";
        public override bool InMenu => false;
        public override float Width => 760;
        string sign;

        public override void Render(Game g)
        {
            var c = g.C;
            if (!g.MyStallOn)
            {
                string why = g.MyStallWhy();
                Body.Add(GearUi.Say("Bày sạp ngay chỗ đang đứng trong thành. Đi khỏi chỗ là sạp tự dọn; người chơi khác ghé mua khi giá hợp lý (không quá 1,5 lần giá thị trường)."));
                var f = new TextField { maxLength = 40, value = sign ?? "Sạp của " + c.Name }; f.style.fontSize = 14;
                f.RegisterValueChangedCallback(e => sign = e.newValue);
                Body.Add(UiArt.Field(f, "Bảng hiệu", 34));
                var r = Row(true); r.style.marginTop = 6;
                r.Add(GearUi.Disable(Btn("Mở sạp", Act(() => { if (!g.MyStallOpen(sign ?? f.value)) Fail(g.MyStallWhy() ?? "Không mở được sạp."); }), "#5a3a18", 14), why == null));
                if (why != null) r.Add(Lbl("  " + why, 13, GearUi.WARN));
                Body.Add(r); AddMsg(); return;
            }
            Body.Add(Lbl("Đang bày: " + g.MyStallSign, 16, "#ffd36b", true));
            Body.Add(GearUi.Say($"Lần này đã bán {Fmt.Num(g.MyStallSold)} món, được {Fmt.Money(g.MyStallEarned)}."));
            var top = Row(true); top.Add(Btn("Dọn sạp", Act(() => g.MyStallClose()), "#4a2a1a", 13)); Body.Add(top);
            Body.Add(GearUi.Purse(g, false, false));

            Body.Add(Head($"Đang bày {Fmt.Num(g.MyWares.Count)}/{Fmt.Num(GiangHo.MY_MAX_WARES)} món"));
            if (g.MyWares.Count == 0) Body.Add(GearUi.Dim("Chưa bày món nào. Chọn món trong túi bên dưới.", 13));
            foreach (var w in g.MyWares)
            {
                var it = c.Bag.Find(x => x.Id == w.ItemId); if (it == null) continue;
                var r = Row(); r.style.justifyContent = Justify.SpaceBetween; r.style.marginBottom = 2;
                var info = Row(); info.style.flexGrow = 1; info.style.flexShrink = 1;
                info.Add(GearUi.Lq(GearUi.NameOf(it), it.Q, 13, true));
                info.Add(Lbl($"  giá thị trường {Fmt.Money(Game.MarketPrice(it))}", 12, GearUi.DIM));
                r.Add(info);
                r.Add(Lbl(Fmt.Money(w.Price) + "  ", 13, "#ffe6a8"));
                var id = w.ItemId; r.Add(Btn("Thu về", Act(() => g.MyStallRemove(id)), "#3a2a1a", 12));
                Body.Add(r);
            }

            Body.Add(Head("Túi đồ"));
            var list = GearUi.ScrollMax(300);
            int n = 0;
            foreach (var it in c.Bag)
            {
                if (g.MyWares.Exists(w => w.ItemId == it.Id)) continue;
                n++; double v = Game.MarketPrice(it);
                var r = Row(); r.style.justifyContent = Justify.SpaceBetween; r.style.marginBottom = 2;
                var info = Row(); info.style.flexGrow = 1; info.style.flexShrink = 1;
                info.Add(GearUi.Lq(GearUi.NameOf(it), it.Q, 13, true));
                info.Add(Lbl($"  {GearUi.TypeName(it)}, cấp {Fmt.Num(it.Lvl)}, giá thị trường {Fmt.Money(v)}", 12, GearUi.DIM));
                r.Add(info);
                var x = it;
                foreach (var (k, t) in new[] { (0.9, "90%"), (1.0, "100%"), (1.3, "130%") })
                {
                    var b = Btn("Bày " + t, Act(() => { if (!g.MyStallAdd(x, v * k)) Fail(g.MyStallAddWhy(x, v * k) ?? "Không bày được."); }), "#2d3a22", 12);
                    r.Add(GearUi.Disable(b, g.MyStallAddWhy(x, v * k) == null));
                }
                list.Add(r);
            }
            if (n == 0) list.Add(GearUi.Dim("Túi không còn món nào để bày.", 13));
            Body.Add(list);
            AddMsg();
        }
    }
}
