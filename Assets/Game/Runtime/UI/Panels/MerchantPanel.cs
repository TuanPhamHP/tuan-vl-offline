using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>Thương nhân (p_merchant của panels.ts): bán từng món, bán hết đồ phẩm chất ≤ X không mạnh hơn đồ đang mặc, đổi linh thạch khóa. Ngựa thường bán ở Ngự Các.</summary>
    public sealed class MerchantPanel : GearPanelBase
    {
        public override string Id => "shop-merchant";
        public override string Title => "Thương nhân Chu Phúc";
        public override bool InMenu => false;
        public override float Width => 820;

        int maxQ = 0;

        public override void Render(Game g)
        {
            var c = g.C; double now = Chars.CharPower(c);
            Body.Add(GearUi.Say("Đồ cũ, đồ mẻ, đồ không biết của ai, ta mua tất."));
            NearOr(g, "merchant", "thuongnhan", "Thương nhân");
            Body.Add(GearUi.Purse(g, true, false));
            bool canStone = c.Money >= Economy.LSK_PRICE;
            var sr = Row(true);
            sr.Add(GearUi.Disable(Btn($"Đổi 1 linh thạch khóa, {Fmt.Money(Economy.LSK_PRICE)}", Act(() =>
            {
                if (g.BuyStone(1) > 0) Note = "Đã đổi 1 linh thạch khóa."; else Fail(!g.Near("merchant") ? "Phải đứng gần Thương nhân." : "Không đủ tiền.");
            }), "#1a2a3a", 13), canStone));
            Body.Add(sr);

            /* Bán hàng loạt */
            var br = Row(true); br.style.marginTop = 6;
            br.Add(Lbl("Bán hết đồ từ phẩm  ", 13, GearUi.DIM));
            for (int q = 0; q < 4; q++) { int k = q; br.Add(GearUi.Toggle(Items.Q_NAME[q] + " trở xuống", maxQ == q, () => { maxQ = k; Host.Refresh(); })); }
            Body.Add(br);
            var junk = GearUi.Junk(c, maxQ); double sum = 0; foreach (var it in junk) sum += Items.SellPrice(it);
            var bb = GearUi.Disable(Btn(junk.Count > 0 ? $"Bán {Fmt.Num(junk.Count)} món, được {Fmt.Money(sum)}" : "Không có món nào để bán", Act(() =>
            {
                int n = 0; double got = 0;
                foreach (var it in GearUi.Junk(c, maxQ)) { double p = Items.SellPrice(it); if (g.Sell(it)) { n++; got += p; } }
                if (n == 0) Fail(!g.Near("merchant") ? "Phải đứng gần Thương nhân." : "Không bán được món nào.");
                else Note = $"Đã bán {Fmt.Num(n)} món, được {Fmt.Money(got)}.";
            }), "#3a2a1a", 13), junk.Count > 0);
            Body.Add(bb);
            Body.Add(GearUi.Dim("Bán hết giữ lại đồ mạnh hơn đồ đang mặc (dấu tam giác xanh)."));

            Body.Add(Head($"Túi đồ {Fmt.Num(Chars.BagUsed(c))}/{Fmt.Num(Chars.BagCap(c))}"));
            var list = GearUi.ScrollMax(360);
            if (c.Bag.Count == 0) list.Add(GearUi.Dim("Túi trống.", 13));
            foreach (var it in c.Bag) list.Add(ItemRow(g, it, now));
            Body.Add(list);
            AddMsg();
        }

        VisualElement ItemRow(Game g, Item it, double now)
        {
            var c = g.C; var r = Row(); r.style.justifyContent = Justify.SpaceBetween; r.style.marginBottom = 2;
            var info = Row(); info.style.flexGrow = 1; info.style.flexShrink = 1;
            info.Add(GearUi.Lq(GearUi.NameOf(it), it.Q, 13, true));
            info.Add(Lbl($"  {GearUi.TypeName(it)}, cấp {Fmt.Num(it.Lvl)}", 12, GearUi.DIM));
            if (GearUi.Better(c, it, now)) { var t = GearUi.Tri(true, 10, Theme.Col(Theme.OK)); t.style.alignSelf = Align.Center; t.style.marginLeft = 6; info.Add(t); }
            r.Add(info);
            r.Add(Lbl(Fmt.Money(Items.SellPrice(it)) + "  ", 13, "#ffe6a8"));
            var x = it;
            r.Add(Btn("Bán", Act(() =>
            {
                double p = Items.SellPrice(x);
                if (g.Sell(x)) Note = $"Đã bán {Items.ItemName(x)}, được {Fmt.Money(p)}."; else Fail("Phải đứng gần Thương nhân mới bán được.");
            }), "#3a2a1a", 12));
            return r;
        }
    }
}
