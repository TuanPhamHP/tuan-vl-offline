using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Dược sư (p_doctor của panels.ts; hình theo duoc-pham-cua-hang.md mục 3): lưới hai hàng thuốc sinh lực, nội lực, sáu cột phẩm cấp,
    /// mỗi ô là ô dược phẩm có tranh, giá và nút mua ở dưới; chạm ô thì thẻ dược phẩm hiện bên phải (tờ điện thoại: xuống dưới).
    /// Mua theo số lượng 1/5/10.
    /// </summary>
    public sealed class DoctorPanel : GearPanelBase
    {
        public override string Id => "shop-doctor";
        public override string Title => "Dược sư Tố Vân";
        public override bool InMenu => false;
        public override float Width => 880;

        const float CELL = 72, COL_W = 86, CARD_W = 272;
        int buyN = 1;
        string psel;

        public override void Render(Game g)
        {
            Body.Add(GearUi.Say("Đi xa nhớ mang đủ thuốc. Ta không muốn khâu cùng một vết thương hai lần."));
            NearOr(g, "doctor", "duocsu", "Dược sư");
            Body.Add(GearUi.Purse(g, false, false));

            var nr = Row(true); nr.style.marginTop = 2;
            nr.Add(Lbl("Mỗi lần mua  ", 13, GearUi.DIM));
            foreach (var n in new[] { 1, 5, 10 }) { int k = n; nr.Add(GearUi.Toggle(Fmt.Num(n), buyN == n, () => { buyN = k; Host.Refresh(); })); }
            Body.Add(nr);

            var scroll = GearUi.ScrollMax(560);
            var cols = Row(true); cols.style.alignItems = Align.FlexStart;
            var left = GearUi.El(); left.style.width = COL_W * Economy.POT_TIERS + 4; left.style.marginRight = 12;
            foreach (var k in new[] { "hp", "mp" })
            {
                left.Add(Head(k == "hp" ? "Thuốc sinh lực" : "Thuốc nội lực"));
                var row = Row(); row.style.alignItems = Align.FlexStart;
                for (int t = 0; t < Economy.POT_TIERS; t++) row.Add(PotCol(g, k, t));
                left.Add(row);
            }
            left.Add(GearUi.Dim("Phím 1, 2 tự chọn bình nhỏ nhất đủ bù lượng đã mất. Auto mua phẩm cấp hợp với lượng sinh lực, nội lực hiện tại."));
            cols.Add(left);

            var right = GearUi.El(); right.style.width = CARD_W; right.style.marginTop = 8;
            if (psel != null)
            {
                string k = psel.Substring(0, 2); int t = psel[2] - '0';
                right.Add(GearUi.PotCard(g, k, t, CARD_W, BuyBtn(g, k, t)));
            }
            else { var h = Lbl("Chạm một bình để xem tác dụng và lời dẫn.", 13, Theme.TX3); h.style.marginTop = 30; right.Add(h); }
            cols.Add(right);
            scroll.Add(cols);
            Body.Add(scroll);
            AddMsg();
        }

        /// <summary>Một cột của lưới: ô dược phẩm (chạm để xem thẻ), giá, nút mua</summary>
        VisualElement PotCol(Game g, string k, int t)
        {
            var d = Economy.POTS[k][t]; string id = k + t;
            var col = GearUi.El(); col.style.width = COL_W; col.style.alignItems = Align.Center; col.style.marginBottom = 6;
            var cell = GearUi.PotCell(g, k, t, psel == id, () => { psel = psel == id ? null : id; Msg = null; Note = null; Host.Refresh(); }, CELL);
            cell.style.marginRight = 0;
            col.Add(cell);
            bool can = g.C.Money >= d.Price;
            var price = Lbl(Fmt.Money(d.Price), 12, can ? "#ffe6a8" : GearUi.RED, true); price.style.unityTextAlign = UnityEngine.TextAnchor.MiddleCenter; col.Add(price);
            var b = BuyBtn(g, k, t); b.style.width = COL_W - 6; b.style.marginLeft = b.style.marginRight = 0; b.style.paddingLeft = b.style.paddingRight = 2;
            col.Add(b);
            return col;
        }

        Button BuyBtn(Game g, string k, int t)
        {
            bool can = g.C.Money >= Economy.POTS[k][t].Price;
            return GearUi.Disable(Btn(can ? $"Mua {Fmt.Num(buyN)}" : "Thiếu tiền", Act(() => Buy(g, k, t)), "#2d3a22", 12), can);
        }

        void Buy(Game g, string k, int t)
        {
            var d = Economy.POTS[k][t];
            double n = g.BuyPot(k, buyN, t);
            if (n <= 0) Fail(!g.Near("doctor") ? "Phải đứng gần Dược sư mới mua được." : "Không đủ tiền.");
            else Note = $"Đã mua {Fmt.Num(n)} bình {d.Name}, hết {Fmt.Money(n * d.Price)}." + (n < buyN ? " Hết tiền nên không mua đủ." : "");
        }
    }
}
