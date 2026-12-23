using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Giao dịch (docs/thiet-ke/giang-ho.md, vòng 5): người chơi ảo nhắn hỏi mua một món trong túi; bảng hiện thẻ món, giá bot trả, giá thị
    /// trường; Đồng ý, Từ chối, hoặc đòi thêm 10%, 25% (bot nhận, trả giá giữa, hay bỏ). Mở tự động khi có lời mời mà không có bảng nào
    /// đang mở và đang ngoài trận, hoặc từ nút nhanh dưới ô chat.
    /// </summary>
    public sealed class TradePanel : GearPanelBase
    {
        public override string Id => "trade";
        public override string Title => "Giao dịch";
        public override bool InMenu => false;
        public override float Width => 520;
        Label left; float next;

        // Đồng hồ đếm ngược: chỉ đổi chữ một dòng mỗi giây, không dựng lại cả bảng (dựng lại làm rơi cú chạm vào nút)
        public override void Frame(Game g)
        {
            if (left == null || g.Offer == null || Time.unscaledTime < next) return;
            next = Time.unscaledTime + 1; left.text = LeftText(g);
        }

        static string LeftText(Game g) => $"Chờ trả lời thêm {Fmt.Num(System.Math.Ceiling(g.OfferLeft()))} giây; mặc cả tối đa {GiangHo.MAX_HAGGLE} lần.";

        public override void Render(Game g)
        {
            var it = g.OfferItem();
            left = null;
            if (g.Offer == null || it == null) { Body.Add(GearUi.Say("Không có ai hỏi mua.")); AddMsg(); return; }
            var o = g.Offer; double v = Game.MarketPrice(it);
            Body.Add(Lbl($"{g.OfferBotName()} muốn mua", 16, "#ffd36b", true));
            GearUi.ArtScale = 0.5f;
            try { Body.Add(GearUi.Card(g, it, "Món trong túi", true, false, null, null, 360)); }
            finally { GearUi.ArtScale = 1f; }
            Body.Add(Lbl($"Giá trả: {Fmt.Money(o.Price)}", 15, "#ffe6a8", true));
            Body.Add(GearUi.Dim($"Giá thị trường khoảng {Fmt.Money(v)}.", 13));
            left = GearUi.Dim(LeftText(g), 13); Body.Add(left);
            var r = Row(true); r.style.marginTop = 6;
            r.Add(Btn("Đồng ý", Act(() => { if (!g.TradeAccept()) Fail(g.TradeWhy() ?? "Không bán được."); else Note = "Đã bán."; }), "#2d3a22", 14));
            foreach (var (k, t) in new[] { (1.1, "Đòi thêm 10%"), (1.25, "Đòi thêm 25%") })
                r.Add(Btn(t, Act(() =>
                {
                    var res = g.TradeHaggle(o.Price * k);
                    if (res == "ok") Note = "Người mua nhận giá mới, bấm Đồng ý để chốt.";
                    else if (res == "counter") Note = "Người mua trả giá khác.";
                    else if (res == "quit") Note = "Người mua bỏ đi.";
                    else Fail(res);
                }), "#3a2a1a", 13));
            r.Add(Btn("Từ chối", Act(() => g.TradeDecline()), "#4a2a1a", 13));
            Body.Add(r);
            AddMsg();
        }
    }
}
