using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Sạp hàng của người chơi ảo (docs/thiet-ke/giang-ho.md, vòng 4): bảng hiệu, đồ (chạm tên xem thẻ so với đồ đang mặc), món hàng, đơn
    /// thu mua. Mở bằng nút ngữ cảnh khi đứng gần sạp hoặc từ bảng Giang hồ (đứng xa thì có nút đi tới sạp). Chỉ gọi lệnh công khai của Game.
    /// </summary>
    public sealed class StallPanel : GearPanelBase
    {
        public override string Id => "stall";
        public override string Title => "Sạp hàng";
        public override bool InMenu => false;
        public override float Width => 760;
        /// <summary>Bot giang hồ của sạp đang xem (đặt trước khi mở bảng)</summary>
        public static string BotId;
        int pick = -1; string pickBot;

        public override void OnOpen(Game g) { base.OnOpen(g); if (pickBot != BotId) { pick = -1; pickBot = BotId; } }

        public override void Render(Game g)
        {
            var bot = g.Gh.Find(x => x.Def.Id == BotId);
            if (bot == null || !g.StallOpen(BotId)) { Body.Add(GearUi.Say(bot == null ? "Không tìm thấy sạp." : $"{bot.Def.Name} đã dọn sạp.")); return; }
            var a = g.StallActor(BotId); bool near = a != null && Vector2.Distance(new Vector2((float)a.X, (float)a.Y), new Vector2((float)g.Player.X, (float)g.Player.Y)) <= GiangHo.STALL_R + 0.5f;
            Body.Add(Lbl($"Sạp của {bot.Def.Name}", 17, "#ffd36b", true));
            Body.Add(GearUi.Say($"“{g.StallSign(BotId)}”  {Skills.SECTS[bot.Def.Sect]?.Name}, cấp {Fmt.Num(System.Math.Floor(bot.S.Lvl))}"));
            double disc = g.StallDiscount(BotId);
            if (disc > 0) Body.Add(Lbl($"Đã mặc cả được: bớt {Fmt.Num(System.Math.Round(disc * 100))}% cho bạn trong một lúc.", 13, "#9ff0c4"));
            else Body.Add(GearUi.Dim("Muốn bớt giá thì nhắn riêng: @" + bot.Def.Name + " bớt đi"));
            if (!near)
            {
                var r0 = Row(true); r0.style.marginTop = 4;
                r0.Add(Lbl("Đứng xa sạp, lại gần mới mua bán được.  ", 13, GearUi.WARN));
                if (a != null) r0.Add(Btn("Đi tới sạp", Act(() => { g.MoveTo(a.X, a.Y); Host.Close(); }), "#2d3a22", 13));
                Body.Add(r0);
            }
            Body.Add(GearUi.Purse(g, false, true));

            var wares = g.StallWares(BotId);
            Body.Add(Head("Bày bán"));
            var list = GearUi.ScrollMax(300); double now = Chars.CharPower(g.C);
            for (int i = 0; i < wares.Count; i++) list.Add(WareRow(g, wares[i], i, now));
            Body.Add(list);
            if (pick >= 0 && pick < wares.Count && wares[pick].It != null && wares[pick].Left > 0)
            {
                var it = wares[pick].It; var cur = g.C.Equip[Items.EquipSlot(g.C.Equip, it)];
                GearUi.ArtScale = 0.5f;
                try { Body.Add(GearUi.Card(g, it, cur != null ? "Hàng trên sạp" : "Ô đang trống", true, true, cur, Chars.PowerWith(g.C, it) - now, 360)); }
                finally { GearUi.ArtScale = 1f; }
            }

            var buys = g.StallBuys(BotId);
            if (buys.Count > 0)
            {
                Body.Add(Head("Thu mua"));
                for (int i = 0; i < buys.Count; i++) Body.Add(BuyRow(g, buys[i], i));
            }
            AddMsg();
        }

        VisualElement WareRow(Game g, Game.StallWare w, int i, double now)
        {
            var r = Row(); r.style.justifyContent = Justify.SpaceBetween; r.style.marginBottom = 3;
            var info = Row(); info.style.flexGrow = 1; info.style.flexShrink = 1;
            if (w.It != null)
            {
                var name = GearUi.Lq(GearUi.NameOf(w.It), w.It.Q, 13, true); int k = i;
                name.RegisterCallback<PointerDownEvent>(e => { pick = pick == k ? -1 : k; Host.Refresh(); });
                info.Add(name);
                info.Add(Lbl($"  {GearUi.TypeName(w.It)}, cấp {Fmt.Num(w.It.Lvl)}", 12, GearUi.DIM));
                if (!Chars.CanEquip(g.C, w.It)) info.Add(Lbl("  không mặc được", 12, GearUi.RED));
                else if (GearUi.Better(g.C, w.It, now)) info.Add(Lbl("  ▲", 13, GearUi.UP, true));
            }
            else
            {
                info.Add(Lbl(ItemLooks.Goods(w.Goods)?.Name ?? w.Goods, 13, "#f6ead0", true));
                info.Add(Lbl($"  còn {Fmt.Num(w.Left)}", 12, GearUi.DIM));
            }
            r.Add(info);
            if (w.Left <= 0) { r.Add(Lbl("Đã bán", 13, GearUi.DIM)); return r; }
            r.Add(Lbl(Fmt.Money(g.StallPriceNow(BotId, w)) + "  ", 13, "#ffe6a8"));
            string why = g.StallBuyWhy(BotId, i); int idx = i;
            var b = Btn("Mua", Act(() => { if (!g.StallBuy(BotId, idx)) Fail(g.StallBuyWhy(BotId, idx) ?? "Không mua được."); else { Note = "Đã mua."; pick = -1; } }), "#3a2a1a", 12);
            if (why != null) b.tooltip = why;
            r.Add(GearUi.Disable(b, why == null));
            return r;
        }

        VisualElement BuyRow(Game g, Game.StallOrder b, int i)
        {
            var r = Row(); r.style.justifyContent = Justify.SpaceBetween; r.style.marginBottom = 3;
            string name = b.Goods == "iron" ? "Tinh thiết" : ItemLooks.Goods(b.Goods)?.Name ?? b.Goods;
            var info = Row(); info.style.flexGrow = 1; info.style.flexShrink = 1;
            info.Add(Lbl(name, 13, "#f6ead0", true));
            info.Add(Lbl($"  {Fmt.Money(b.Price)} mỗi cái, cần {Fmt.Num(b.Left)}, bạn có {Fmt.Num(g.StallOwned(b.Goods))}", 12, GearUi.DIM));
            r.Add(info);
            string why = g.StallSellWhy(BotId, i); int idx = i;
            var one = Btn("Bán 1", Act(() => { if (g.StallSell(BotId, idx, 1) < 1) Fail(g.StallSellWhy(BotId, idx) ?? "Không bán được."); }), "#2d3a22", 12);
            var all = Btn("Bán hết", Act(() => { double n = g.StallSell(BotId, idx, double.MaxValue); if (n < 1) Fail(g.StallSellWhy(BotId, idx) ?? "Không bán được."); else Note = $"Đã bán {Fmt.Num(n)} cái."; }), "#2d3a22", 12);
            if (why != null) { one.tooltip = why; all.tooltip = why; }
            r.Add(GearUi.Disable(one, why == null)); r.Add(GearUi.Disable(all, why == null));
            return r;
        }
    }
}
