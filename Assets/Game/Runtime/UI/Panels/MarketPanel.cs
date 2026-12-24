using System;
using System.Collections.Generic;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Bảng Chợ (icon Chợ trên hàng icon HUD; chủ dự án 24/12/2026 tách phần Thu mua khỏi bảng Sạp hàng để còn làm đấu giá): tab Thu mua
    /// gom đơn thu mua của mọi sạp bot đang bày (docs/thiet-ke/giang-ho.md, vòng 4). Bán vẫn phải đứng gần sạp như luật cũ; đứng xa thì nút
    /// Đi tới đưa người chơi lại sạp rồi mở lại bảng này. Tab Đấu giá (mục 11c): phiên 15 phút đang chạy với bốn lô, lượt trả giá của
    /// người chơi, hòm đấu giá. Chỉ gọi lệnh công khai của Game.
    /// </summary>
    public sealed class MarketPanel : GearPanelBase
    {
        public override string Id => "market";
        public override string Title => "Chợ";
        public override bool InMenu => false;
        public override float Width => 660;
        static readonly string[] TABS = { "Thu mua", "Đấu giá" };
        static readonly string[] FILTERS = { "Quanh đây", "Món bạn có", "Mọi nơi" };
        static readonly string[] AUC_TABS = { "Đang đấu", "Tôi trả giá", "Hòm" };
        /// <summary>Tab đang mở (0 Thu mua, 1 Đấu giá); bảng khác đặt trước khi mở</summary>
        public static int Tab;
        /// <summary>Sạp được đưa lên đầu danh sách (mở từ bảng Sạp hàng hay đi tới sạp xong); null là không có</summary>
        public static string Focus;
        int filter;
        float next; int sig;
        /// <summary>Đấu giá: mục con đang mở, lô đang chọn, phiên lúc dựng bảng, đồng hồ đếm ngược</summary>
        int aucTab, lotPick = -1; double aucSlot = -1; int aucSec = -1; Label clock;
        Vector2 scrollAt;
        ScrollView list;

        /// <summary>Một dòng của tab Thu mua: đơn thứ I của sạp bot BotId</summary>
        struct Order { public Game.GhLive Bot; public Game.StallOrder O; public int I; public bool Here, Near; public double Dist, Owned; }

        public override void OnOpen(Game g) { base.OnOpen(g); scrollAt = Vector2.zero; next = Time.unscaledTime + 1; sig = Sig(g); }
        public override void OnClose() { Focus = null; }

        /// <summary>
        /// Sạp mở, dọn và người chơi tới gần hay rời xa sạp đều không tăng g.Rev, nên mỗi giây so một mã gọn của các sạp đang bày,
        /// đổi thì dựng lại
        /// </summary>
        public override void Frame(Game g)
        {
            if (Tab == 1) { AucFrame(g); return; }
            if (Time.unscaledTime < next) return;
            next = Time.unscaledTime + 1;
            int k = Sig(g); if (k != sig) { sig = k; Host.Refresh(); }
        }

        int Sig(Game g)
        {
            int h = 17;
            for (int i = 0; i < g.Gh.Count; i++)
            {
                var x = g.Gh[i]; if (!x.On || !x.Stall) continue;
                h = h * 31 + i * 3 + (x.S.Map != g.Map.Def.Id ? 0 : NearStall(g, x.Def.Id, out _) ? 1 : 2);
            }
            return h;
        }

        /// <summary>Đứng trong tầm mua bán của sạp không (như StallWhere của Game); d là khoảng cách tới chủ sạp, âm khi sạp không ở map này</summary>
        static bool NearStall(Game g, string botId, out double d)
        {
            var a = g.StallActor(botId); d = -1; if (a == null) return false;
            d = Vector2.Distance(new Vector2((float)a.X, (float)a.Y), new Vector2((float)g.Player.X, (float)g.Player.Y));
            return d <= GiangHo.STALL_R + 0.5f;
        }

        public override void Render(Game g)
        {
            if (list != null) scrollAt = list.scrollOffset;
            list = null;
            Body.Add(UiB.Tabs(TABS, Tab, k => { Tab = k; Msg = null; Note = null; scrollAt = Vector2.zero; Host.Refresh(); }));
            if (Tab == 1) { Auction(g); return; }
            Buys(g);
        }

        /* ---------------- Đấu giá ---------------- */

        /// <summary>Đồng hồ đếm ngược đổi mỗi giây mà không dựng lại bảng; sang phiên mới thì dựng lại</summary>
        void AucFrame(Game g)
        {
            if (!g.AucOn) return;
            if (g.AucSlot != aucSlot) { lotPick = -1; Host.Refresh(); return; }
            int sec = (int)Math.Ceiling(g.AucLeft); if (sec == aucSec || clock == null) return;
            aucSec = sec; clock.text = Clock(sec); clock.style.color = C(sec < 300 ? "#ff9c86" : "#9ff0c4");
        }

        static string Clock(int sec) => $"{sec / 60:00}:{sec % 60:00}";

        /// <summary>Giờ phút theo GMT+7 của một thời điểm (ms)</summary>
        static string HourMin(double ms)
        {
            double m = Math.Floor((ms + Economy.TZ_OFFSET_H * 3600e3) / 60000) % 1440;
            return $"{(int)(m / 60):00}:{(int)(m % 60):00}";
        }

        /// <summary>Làm tròn lên bạc</summary>
        static double UpBac(double d) => Math.Ceiling(d / Economy.DONG_PER_BAC) * Economy.DONG_PER_BAC;

        void Auction(Game g)
        {
            clock = null;
            if (!g.AucOn) { Body.Add(GearUi.Dim("Đấu giá cần giang hồ đang mở.", 13)); return; }
            aucSlot = g.AucSlot; aucSec = -1;
            g.AucSeen();
            var box = g.AucBoxList;
            string[] names = { AUC_TABS[0], AUC_TABS[1], box.Count > 0 ? $"{AUC_TABS[2]} ({box.Count})" : AUC_TABS[2] };
            var sub = Row(true); sub.style.marginBottom = 4;
            for (int i = 0; i < names.Length; i++) { int k = i; sub.Add(GearUi.Toggle(names[i], aucTab == i, () => { aucTab = k; Msg = null; Note = null; scrollAt = Vector2.zero; Host.Refresh(); })); }
            Body.Add(sub);
            var purse = GearUi.Purse(g, false, false); Body.Add(purse);
            AddMsg();
            list = GearUi.ScrollMax(440);
            if (aucTab == 0) AucNow(g); else if (aucTab == 1) AucMine(g); else AucBox(g);
            Body.Add(list);
            UiB.Restore(list, scrollAt);
        }

        /// <summary>Phiên đang chạy: giờ phiên, đồng hồ, bốn lô; lô đang chọn có thẻ món và các nút trả giá</summary>
        void AucNow(Game g)
        {
            double s = aucSlot;
            var head = Row(); head.style.justifyContent = Justify.SpaceBetween; head.style.marginBottom = 4;
            head.Add(LblB($"Phiên {HourMin(Game.AucStartMs(s))} tới {HourMin(Game.AucStartMs(s + 1))}", 14, "#f3d27a"));
            var right = Row(); right.Add(Lbl("Còn ", 13, GearUi.DIM));
            clock = LblB(Clock((int)Math.Ceiling(g.AucLeft)), 15, "#9ff0c4"); right.Add(clock); head.Add(right);
            list.Add(head);
            list.Add(GearUi.Dim("Mỗi 15 phút một phiên, bốn món đấu cùng lúc và chốt đúng giờ. Trả giá thì tiền bị giữ; có người trả cao hơn thì tiền về lại ngay.", 12));
            var lots = g.AucLots();
            if (lotPick >= lots.Length) lotPick = -1;
            for (int i = 0; i < lots.Length; i++) list.Add(LotRow(g, lots[i], i));
            if (lotPick >= 0) list.Add(LotDetail(g, lots[lotPick], lotPick));
            else list.Add(GearUi.Dim("Chạm một món để xem chi tiết và trả giá.", 12));
        }

        string LeadText(Game g, Game.AucLot l) =>
            l.Closed ? (l.Lead == Game.AUC_ME ? "Bạn đã mua đứt" : "Đã có người mua đứt")
            : l.Lead == null ? "Chưa ai trả giá" : l.Lead == Game.AUC_ME ? "Bạn đang dẫn" : (g.GhById(l.Lead)?.Def.Name ?? "Có người") + " đang dẫn";

        VisualElement LotRow(Game g, Game.AucLot l, int i)
        {
            bool sel = lotPick == i; int k = i;
            Action click = () => { lotPick = lotPick == k ? -1 : k; Msg = null; Note = null; Host.Refresh(); };
            var box = Row(); box.style.alignItems = Align.Center; box.style.marginTop = 4; box.style.paddingLeft = box.style.paddingRight = 6;
            box.style.paddingTop = box.style.paddingBottom = 4; Radius(box, 4);
            box.style.backgroundColor = new Color(0.08f, 0.06f, 0.045f, sel ? 0.95f : 0.6f);
            if (sel) Border(box, "#c9a24a", 0.6f);
            // Chạm cả dòng là chọn; ô món bên trong không tự bắt chạm để khỏi chọn hai lần
            box.RegisterCallback<ClickEvent>(_ => click());
            if (l.It != null) box.Add(GearUi.Cell(g, l.It, sel, GearUi.Better(g.C, l.It, Chars.CharPower(g.C)), () => { }, 48));
            else box.Add(GearUi.GoodsCell(g, l.Goods, sel, () => { }, 48, l.N));
            var mid = new VisualElement(); mid.style.flexGrow = 1; mid.style.flexShrink = 1; mid.style.marginLeft = 6;
            mid.Add(LblB(Game.AucName(l), 14, l.It != null ? Theme.QHex(l.It.Q) : "#f6ead0"));
            string kind = l.It != null ? $"Cấp {Fmt.Num(l.It.Lvl)}, {Items.Q_NAME[(int)l.It.Q]}" : "Ngự Các";
            mid.Add(Lbl($"{kind}, {g.GhById(l.Seller)?.Def.Name ?? "giang hồ"} treo", 12, GearUi.DIM));
            bool me = l.Lead == Game.AUC_ME;
            mid.Add(Lbl($"{LeadText(g, l)}, {Fmt.Num(l.Bids)} lượt", 12, me ? "#9ff0c4" : l.Lead == null ? GearUi.DIM : "#ffb27a"));
            box.Add(mid);
            var pr = new VisualElement(); pr.style.alignItems = Align.FlexEnd; pr.style.flexShrink = 0; pr.style.marginLeft = 6;
            pr.Add(LblB(Fmt.Money(l.Price), 14, "#ffe6a8"));
            pr.Add(Lbl(l.Lead == null ? "khởi điểm" : "giá hiện tại", 11, GearUi.DIM));
            box.Add(pr);
            return box;
        }

        VisualElement LotDetail(Game g, Game.AucLot l, int i)
        {
            var col = new VisualElement(); col.style.marginTop = 8;
            float cw = Mathf.Min(Width - 40, 420);
            GearUi.ArtScale = 0.5f;
            try
            {
                if (l.It != null)
                {
                    var it = l.It; var cur = g.C.Equip[Items.EquipSlot(g.C.Equip, it)]; double now = Chars.CharPower(g.C);
                    col.Add(GearUi.Card(g, it, cur != null ? "Món đấu giá" : "Ô đang trống", true, true, cur, Chars.PowerWith(g.C, it) - now, cw));
                    if (!Chars.CanEquip(g.C, it)) col.Add(Lbl("Bạn chưa mặc được món này.", 12, GearUi.RED));
                }
                else col.Add(GearUi.GoodsCard(g, l.Goods, cw));
            }
            finally { GearUi.ArtScale = 1f; }
            var info = Row(true); info.style.marginTop = 4;
            info.Add(Lbl($"Khởi điểm {Fmt.Money(l.Start)}", 12, GearUi.DIM));
            var bo = Lbl($"Mua đứt {Fmt.Money(l.Buyout)}", 12, GearUi.DIM); bo.style.marginLeft = 12; info.Add(bo);
            col.Add(info);
            // Nút trả giá: mức thấp nhất, cao hơn 10%, 25%; mua đứt
            double min = g.AucMin(i), basis = l.Lead == null ? l.Start : l.Price;
            var r = Row(true); r.style.marginTop = 6;
            void Bid(string label, double amt)
            {
                string why = g.AucBidWhy(i, amt);
                var b = Btn($"{label} {Fmt.Money(amt)}", Act(() => { if (!g.AucBid(i, amt)) Fail(g.AucBidWhy(i, amt) ?? "Không trả giá được."); else Note = "Đã trả giá, tiền được giữ tới khi chốt."; }), "#2d3a22", 12);
                b.style.marginRight = 6; b.style.marginBottom = 4; if (why != null) b.tooltip = why;
                r.Add(GearUi.Disable(b, why == null));
            }
            Bid("Trả", min);
            double up10 = Math.Max(min, UpBac(basis * 1.1)), up25 = Math.Max(min, UpBac(basis * 1.25));
            if (up10 > min) Bid("Trả", up10);
            if (up25 > up10) Bid("Trả", up25);
            string bw = g.AucBuyWhy(i);
            var buy = Btn($"Mua đứt {Fmt.Money(l.Buyout)}", Act(() => { if (!g.AucBuy(i)) Fail(g.AucBuyWhy(i) ?? "Không mua đứt được."); else Note = "Đã mua đứt."; }), "#5a4020", 12);
            buy.style.marginBottom = 4; if (bw != null) buy.tooltip = bw;
            r.Add(GearUi.Disable(buy, bw == null));
            col.Add(r);
            string why0 = g.AucBidWhy(i, min); if (why0 != null) col.Add(Lbl(why0, 12, GearUi.WARN));
            return col;
        }

        /// <summary>Lượt trả giá gần đây, mỗi lô một dòng theo lượt mới nhất</summary>
        void AucMine(Game g)
        {
            var seen = new HashSet<string>(); int n = 0;
            foreach (var b in g.AucMine())
            {
                if (!seen.Add(b.S + ":" + b.I)) continue;
                var l = g.AucLotOf(b); if (l == null) continue; n++;
                string st = b.Done ? (b.Back ? "Thua, tiền đã về lại" : b.Buy ? "Đã mua đứt" : "Đã thắng")
                          : b.Back ? "Bị vượt giá, tiền đã về lại" : "Đang dẫn";
                var row = Row(); row.style.justifyContent = Justify.SpaceBetween; row.style.marginBottom = 4;
                var left = new VisualElement(); left.style.flexShrink = 1;
                left.Add(LblB(Game.AucName(l), 13, l.It != null ? Theme.QHex(l.It.Q) : "#f6ead0"));
                left.Add(Lbl($"Phiên {HourMin(Game.AucStartMs(b.S))}, bạn trả {Fmt.Money(b.Amt)}", 12, GearUi.DIM));
                row.Add(left);
                row.Add(Lbl(st, 12, b.Back ? "#ffb27a" : "#9ff0c4"));
                list.Add(row);
            }
            if (n == 0) list.Add(GearUi.Dim("Bạn chưa trả giá món nào.", 12));
        }

        /// <summary>Hòm đấu giá: món đã thắng lúc túi đầy, nút Lấy vào túi</summary>
        void AucBox(Game g)
        {
            var box = g.AucBoxList;
            if (box.Count == 0) { list.Add(GearUi.Dim("Hòm trống. Món thắng đấu giá lúc túi đầy sẽ nằm ở đây, giữ mãi không mất.", 12)); return; }
            for (int i = 0; i < box.Count; i++)
            {
                var e = box[i]; int k = i;
                var row = Row(); row.style.alignItems = Align.Center; row.style.marginBottom = 4;
                if (e.It != null) row.Add(GearUi.Cell(g, e.It, false, false, () => { }, 44));
                else row.Add(GearUi.GoodsCell(g, e.Goods, false, () => { }, 44, e.N));
                string name = e.It != null ? Items.ItemName(e.It) + (e.It.Plus > 0 ? " +" + Fmt.Num(e.It.Plus) : "") : (ItemLooks.Goods(e.Goods)?.Name ?? e.Goods) + (e.N > 1 ? " × " + Fmt.Num(e.N) : "");
                var nl = LblB(name, 13, e.It != null ? Theme.QHex(e.It.Q) : "#f6ead0"); nl.style.flexGrow = 1; nl.style.marginLeft = 6; row.Add(nl);
                string why = g.AucTakeWhy(k);
                var take = Btn("Lấy", Act(() => { if (!g.AucTake(k)) Fail(g.AucTakeWhy(k) ?? "Không lấy được."); }), "#2d3a22", 12);
                if (why != null) take.tooltip = why;
                row.Add(GearUi.Disable(take, why == null));
                list.Add(row);
            }
        }

        void Buys(Game g)
        {
            Body.Add(GearUi.Dim("Đơn thu mua của các sạp đang bày. Muốn bán thì phải đứng cạnh sạp; bot hết tiền trong ví thì thôi thu.", 13));
            var fr = Row(true); fr.style.marginTop = 4; fr.style.marginBottom = 4;
            for (int i = 0; i < FILTERS.Length; i++) { int k = i; fr.Add(GearUi.Toggle(FILTERS[i], filter == i, () => { filter = k; scrollAt = Vector2.zero; Host.Refresh(); })); }
            Body.Add(fr);
            var purse = GearUi.Purse(g, false, true); Body.Add(purse);
            AddMsg();

            string map = g.Map.Def.Id; var rows = new List<Order>();
            foreach (var x in g.Gh)
            {
                if (!x.On || !x.Stall) continue;
                bool here = x.S.Map == map; if (filter == 0 && !here) continue;
                var bs = g.StallBuys(x.Def.Id); if (bs == null) continue;
                double d = -1; bool near = here && NearStall(g, x.Def.Id, out d);
                for (int i = 0; i < bs.Count; i++)
                {
                    var o = bs[i]; if (o.Left <= 0) continue;
                    double owned = g.StallOwned(o.Goods); if (filter == 1 && owned < 1) continue;
                    rows.Add(new Order { Bot = x, O = o, I = i, Here = here, Near = near, Dist = d, Owned = owned });
                }
            }
            // Sạp được chỉ tới lên đầu, rồi sạp ở map này (gần trước), món bạn có, giá cao
            rows.Sort((a, b) =>
            {
                int c = (b.Bot.Def.Id == Focus).CompareTo(a.Bot.Def.Id == Focus); if (c != 0) return c;
                c = b.Here.CompareTo(a.Here); if (c != 0) return c;
                c = (b.Owned >= 1).CompareTo(a.Owned >= 1); if (c != 0) return c;
                if (a.Here && a.Dist != b.Dist) return a.Dist.CompareTo(b.Dist);
                c = b.O.Price.CompareTo(a.O.Price); if (c != 0) return c;
                return string.CompareOrdinal(a.Bot.Def.Id, b.Bot.Def.Id);
            });

            list = GearUi.ScrollMax(420);
            if (rows.Count == 0)
                list.Add(GearUi.Dim(filter == 0 ? "Quanh đây không sạp nào đang thu mua. Chọn \"Mọi nơi\" để xem sạp ở thành khác." :
                                    filter == 1 ? "Không sạp nào đang thu món bạn có." : "Giang hồ chưa ai bày sạp thu mua.", 13));
            foreach (var r in rows) list.Add(RowOf(g, r));
            Body.Add(list);
            UiB.Restore(list, scrollAt);
        }

        VisualElement RowOf(Game g, Order r)
        {
            var o = r.O; string botId = r.Bot.Def.Id; int idx = r.I;
            var box = Row(); box.style.alignItems = Align.Center; box.style.marginBottom = 4; box.style.paddingLeft = box.style.paddingRight = 6;
            box.style.paddingTop = box.style.paddingBottom = 4; Radius(box, 4);
            box.style.backgroundColor = new Color(0.08f, 0.06f, 0.045f, botId == Focus ? 0.95f : 0.6f);
            if (botId == Focus) Border(box, "#c9a24a", 0.6f);

            // Ô món: tranh món hàng (số góc dưới là số bạn đang có); tinh thiết chưa có tranh nên ghi chữ
            if (o.Goods != "iron" && ItemLooks.Goods(o.Goods) != null) box.Add(GearUi.GoodsCell(g, o.Goods, false, () => { }, 48, r.Owned));
            else
            {
                var cell = new VisualElement(); cell.style.width = cell.style.height = 48; cell.style.marginRight = 4; Radius(cell, 3);
                cell.style.backgroundColor = C("#2a2722"); Border(cell, "#8a8478", 0.7f);
                var l = Lbl("Tinh thiết", 10, "#d8d2c6", true); l.style.unityTextAlign = TextAnchor.MiddleCenter; Abs(l, 0, 0, 0, 0); cell.Add(l);
                box.Add(cell);
            }

            var mid = new VisualElement(); mid.style.flexGrow = 1; mid.style.flexShrink = 1; mid.style.marginLeft = 6;
            string name = o.Goods == "iron" ? "Tinh thiết" : ItemLooks.Goods(o.Goods)?.Name ?? o.Goods;
            mid.Add(LblB(name, 14, "#f6ead0"));
            mid.Add(Lbl($"{Fmt.Money(o.Price)} mỗi cái, cần {Fmt.Num(o.Left)}, bạn có {Fmt.Num(r.Owned)}", 12, GearUi.DIM));
            string where = !r.Here ? (World.MAP.Has(r.Bot.S.Map ?? "") ? "ở " + World.MAP[r.Bot.S.Map].Name : "ở thành khác")
                         : r.Near ? "ngay cạnh bạn" : r.Dist >= 0 ? $"cách {Fmt.Num(Math.Round(r.Dist))} ô" : "quanh đây";
            mid.Add(Lbl($"Sạp {r.Bot.Def.Name}, {where}", 12, r.Near ? "#9ff0c4" : r.Here ? "#e8dcc8" : GearUi.DIM));
            box.Add(mid);

            var btns = Row(); btns.style.flexShrink = 0; btns.style.marginLeft = 6;
            if (r.Near)
            {
                string why = g.StallSellWhy(botId, idx);
                var one = Btn("Bán 1", Act(() => { if (g.StallSell(botId, idx, 1) < 1) Fail(g.StallSellWhy(botId, idx) ?? "Không bán được."); else Note = "Đã bán 1 cái."; }), "#2d3a22", 12);
                var all = Btn("Bán hết", Act(() => { double n = g.StallSell(botId, idx, double.MaxValue); if (n < 1) Fail(g.StallSellWhy(botId, idx) ?? "Không bán được."); else Note = $"Đã bán {Fmt.Num(n)} cái."; }), "#2d3a22", 12);
                all.style.marginLeft = 6;
                if (why != null) { one.tooltip = why; all.tooltip = why; }
                btns.Add(GearUi.Disable(one, why == null)); btns.Add(GearUi.Disable(all, why == null));
            }
            else if (r.Here)
                btns.Add(Btn("Đi tới", () => { App.GoStall(botId, Id); Host.Close(); }, "#3a2a1a", 12));
            box.Add(btns);
            return box;
        }
    }
}
