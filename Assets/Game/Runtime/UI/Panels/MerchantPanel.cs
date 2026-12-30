using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Thương nhân (p_merchant của panels.ts): quầy bán đồ của tiệm tạp hóa trong tấm hội thoại NPC (npc.md mục 3.7). Lưới ô túi đồ có giá
    /// bán; chấm đồng xu là món sẽ đi theo nút bán hết (phẩm chất ≤ mức lọc, không mạnh hơn đồ đang mặc), tam giác xanh là món mạnh hơn đồ
    /// đang mặc. Thẻ chi tiết món đang chọn với nút Bán; hàng đáy bốn nút lọc phẩm và nút "Bán {n} món, được {tiền}". Ngoại trang không bán
    /// được; ngựa thường bán ở Ngự Các. Đã bỏ nút đổi tiền lấy linh thạch khóa (chủ dự án 24/12/2026).
    /// </summary>
    public sealed class MerchantPanel : SheetShop
    {
        public override string Id => "shop-merchant";
        public override string Role => "merchant";
        public override string Icon => "ban";
        public override string Title(Game g, NpcDef n) => n?.Name ?? "Thương nhân Chu Phúc";
        public override ShopTalk Talk(Game g) => NpcTalk.TAP_HOA;

        int maxQ = 0;
        /// <summary>Món đang chọn (Item.Id), số thứ tự của nó để bán xong thì chọn món đứng chỗ đó</summary>
        double sel = -1; int selAt;
        public override string CardKey => LacKiem.Core.Js.Num(sel);

        public override void Open(Game g)
        {
            base.Open(g); sel = -1; selAt = 0;
            // Túi không còn gì bán được: lời rao "túi sạch"
            if (!g.C.Bag.Exists(it => !ThoiTrang.Is(it))) Say?.Invoke(NpcTalk.TAP_HOA.Empty);
        }

        public override void Render(Game g, NpcSheet s)
        {
            var c = g.C; double now = Chars.CharPower(c);
            Far(s, g.Near("merchant"), "Đang đứng xa Thương nhân, lại gần mới giao dịch được.", () => g.GoNpc("thuongnhan"));
            s.ShopTop($"Túi đồ {Fmt.Num(Chars.BagUsed(c))}/{Fmt.Num(Chars.BagCap(c))}", null, 14, true);
            // Ngoại trang không bán được (docs/thiet-ke/thoi-trang.md mục 2)
            var items = new List<Item>(); foreach (var it in c.Bag) if (!ThoiTrang.Is(it)) items.Add(it);
            var junk = GearUi.Junk(c, maxQ); var junkSet = new HashSet<Item>(junk); double sum = 0; foreach (var it in junk) sum += Items.SellPrice(it);

            int at = items.FindIndex(x => x.Id == sel);
            if (at < 0 && items.Count > 0) { at = System.Math.Min(selAt, items.Count - 1); sel = items[at].Id; }
            selAt = System.Math.Max(0, at);
            var grid = s.BagGrid();
            foreach (var it in items)
            {
                var x = it; bool better = GearUi.Better(c, it, now);
                s.BagCell(grid, ItemArt.Of(it, true), it.Q, Fmt.Money(Items.SellPrice(it)), better ? 2 : junkSet.Contains(it) ? 1 : 0, it.Id == sel, () => Pick(() =>
                {
                    sel = x.Id;
                    // Chọn món mạnh hơn đồ đang mặc: lời rao nhắc nghĩ kỹ
                    if (better) Say?.Invoke(NpcTalk.TAP_HOA.Better);
                }));
            }
            if (items.Count == 0) s.ShopTop("Túi trống.");
            var tip = Ui.Lbl("Bán hết giữ lại đồ mạnh hơn đồ đang mặc (dấu tam giác xanh).", 12, GearUi.DIM); tip.style.marginTop = 4; tip.style.paddingLeft = 4; s.ShopList.Add(tip);

            /* Bán hàng loạt: lọc phẩm chất ≤ q, chấm đồng xu đổi ngay theo mức lọc */
            if (!s.Narrow && s.Kind != NpcSheet.Mode.Doc) { var bl = Ui.Lbl("Bán hết đồ từ phẩm", 13, "#bfb4a0"); bl.style.marginRight = 8; s.BarAdd(bl); }
            for (int q = 0; q < 4; q++) { int k = q; s.BarAdd(s.FilterBtn(Items.Q_NAME[q], q, maxQ == q, () => { maxQ = k; Refresh?.Invoke(); })); }
            s.BarAdd(s.BarGold(junk.Count > 0 ? $"Bán {Fmt.Num(junk.Count)} món, được {Fmt.Money(sum)}" : "Không có món nào để bán", Act(() =>
            {
                int n = 0; double got = 0;
                foreach (var it in GearUi.Junk(c, maxQ)) { double p = Items.SellPrice(it); if (g.Sell(it)) { n++; got += p; } }
                if (n == 0) Fail(!g.Near("merchant") ? "Phải đứng gần Thương nhân." : "Không bán được món nào.");
                else
                {
                    Note = $"Đã bán {Fmt.Num(n)} món, được {Fmt.Money(got)}.";
                    Say?.Invoke(c.Bag.Exists(it => !ThoiTrang.Is(it)) ? NpcTalk.TAP_HOA.Done : NpcTalk.TAP_HOA.Empty);
                }
            }), junk.Count > 0, "ban_nhanh"));

            // Thẻ chi tiết món đang chọn: dòng số liệu của thẻ đồ (lực chiến so với đồ đang mặc), nút Bán
            var cur = at >= 0 && at < items.Count ? items[at] : null;
            if (cur == null) { Msgs(s); return; }
            s.CardHead(ItemArt.Of(cur, false) ?? ItemArt.Of(cur, true), cur.Q, GearUi.NameOf(cur), $"{Items.Q_NAME[(int)System.Math.Max(0, System.Math.Min(Items.Q_NAME.Length - 1, cur.Q))]}, cấp {Fmt.Num(cur.Lvl)}");
            GearUi.CardBody(g, cur, s.CardLines, false, false, null, Chars.PowerWith(c, cur) - now, true);
            s.CardGold("Bán", Act(() =>
            {
                double p = Items.SellPrice(cur);
                if (g.Sell(cur))
                {
                    Note = $"Đã bán {Items.ItemName(cur)}, được {Fmt.Money(p)}.";
                    Say?.Invoke(c.Bag.Exists(it => !ThoiTrang.Is(it)) ? NpcTalk.TAP_HOA.Done : NpcTalk.TAP_HOA.Empty);
                }
                else Fail("Phải đứng gần Thương nhân mới bán được.");
            }), true, "ban");
            Msgs(s);
        }
    }
}
