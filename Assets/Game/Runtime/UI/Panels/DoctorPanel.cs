using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>Dược sư (p_doctor của panels.ts): hai hàng thuốc sinh lực, nội lực, sáu phẩm cấp, mua theo số lượng 1/5/10.</summary>
    public sealed class DoctorPanel : GearPanelBase
    {
        public override string Id => "shop-doctor";
        public override string Title => "Dược sư Tố Vân";
        public override bool InMenu => false;
        public override float Width => 820;

        int buyN = 1;
        string psel;

        public override void Render(Game g)
        {
            var c = g.C;
            Body.Add(GearUi.Say("Đi xa nhớ mang đủ thuốc. Ta không muốn khâu cùng một vết thương hai lần."));
            NearOr(g, "doctor", "duocsu", "Dược sư");
            Body.Add(GearUi.Purse(g, false, false));
            Body.Add(GearUi.PotLines(g));

            var nr = Row(true); nr.style.marginTop = 6;
            nr.Add(Lbl("Mỗi lần mua  ", 13, GearUi.DIM));
            foreach (var n in new[] { 1, 5, 10 }) { int k = n; nr.Add(GearUi.Toggle(Fmt.Num(n), buyN == n, () => { buyN = k; Host.Refresh(); })); }
            Body.Add(nr);

            var scroll = GearUi.ScrollMax(520);
            foreach (var k in new[] { "hp", "mp" })
            {
                scroll.Add(Head(k == "hp" ? "Thuốc sinh lực" : "Thuốc nội lực"));
                var row = Row(true); row.style.alignItems = Align.FlexStart;
                for (int t = 0; t < Economy.POT_TIERS; t++) row.Add(PotBox(g, k, t));
                scroll.Add(row);
            }
            if (psel != null)
            {
                string k = psel.Substring(0, 2); int t = psel[2] - '0'; var d = Economy.POTS[k][t];
                var box = Box(10, "#1b1410", 0.96f); box.style.marginTop = 8;
                box.Add(Lbl($"{d.Name}  ({Economy.POT_GRADE[t]})", 15, Items.POT_COLOR[t], true));
                box.Add(Lbl(Effect(k, d), 13, GearUi.TX));
                var lore = Lbl(d.Desc ?? "", 12, "#cbbd9c"); lore.style.unityFontStyleAndWeight = UnityEngine.FontStyle.Italic; lore.style.marginTop = 4; box.Add(lore);
                scroll.Add(box);
            }
            scroll.Add(GearUi.Dim("Phím 1, 2 tự chọn bình nhỏ nhất đủ bù lượng đã mất. Auto mua phẩm cấp hợp với lượng sinh lực, nội lực hiện tại."));
            Body.Add(scroll);
            AddMsg();
        }

        VisualElement PotBox(Game g, string k, int t)
        {
            var c = g.C; var d = Economy.POTS[k][t]; string id = k + t; var have = c.Pots[k];
            double n = have != null && t < have.Count ? have[t] : 0;
            var col = new VisualElement { pickingMode = PickingMode.Ignore }; col.style.width = 124; col.style.marginRight = 4; col.style.marginBottom = 4;
            var card = Btn("", () => { psel = psel == id ? null : id; Host.Refresh(); }, psel == id ? "#4a3418" : "#1d1612", 12);
            card.style.flexDirection = FlexDirection.Column; card.style.alignItems = Align.FlexStart; card.style.height = 104; card.style.marginLeft = card.style.marginRight = 0;
            card.style.borderLeftColor = card.style.borderRightColor = card.style.borderTopColor = card.style.borderBottomColor = C(Items.POT_COLOR[t], 0.8f);
            card.Add(Lbl(Economy.POT_GRADE[t], 11, Items.POT_COLOR[t]));
            card.Add(Lbl(d.Name, 12, Items.POT_COLOR[t], true));
            card.Add(Lbl(Short(k, d), 11, GearUi.TX));
            card.Add(Lbl($"Đang có {Fmt.Num(n)}", 11, GearUi.DIM));
            col.Add(card);
            bool can = c.Money >= d.Price;
            var price = Lbl(Fmt.Money(d.Price), 12, can ? "#ffe6a8" : GearUi.RED, true); price.style.unityTextAlign = UnityEngine.TextAnchor.MiddleCenter; col.Add(price);
            col.Add(GearUi.Disable(Btn(can ? $"Mua {Fmt.Num(buyN)}" : "Thiếu tiền", Act(() => Buy(g, k, t)), "#2d3a22", 12), can));
            return col;
        }

        void Buy(Game g, string k, int t)
        {
            var d = Economy.POTS[k][t];
            double n = g.BuyPot(k, buyN, t);
            if (n <= 0) Fail(!g.Near("doctor") ? "Phải đứng gần Dược sư mới mua được." : "Không đủ tiền.");
            else Note = $"Đã mua {Fmt.Num(n)} bình {d.Name}, hết {Fmt.Money(n * d.Price)}." + (n < buyN ? " Hết tiền nên không mua đủ." : "");
        }

        static string Pc(double v) => Fmt.Num(v * 100) + "%";

        /// <summary>Tác dụng ngắn ghi trên ô</summary>
        static string Short(string k, PotDef d) => d.Pct == true ? $"Hồi {Pc(d.Now)}" + (d.Hot > 0 ? $" +{Pc(d.Hot)}" : "") : $"Hồi {Fmt.Num(d.Now)}";

        /// <summary>Tác dụng đầy đủ trên thẻ</summary>
        static string Effect(string k, PotDef d)
        {
            string what = k == "hp" ? "sinh lực" : "nội lực";
            string s = d.Pct == true ? $"Hồi ngay {Pc(d.Now)} {what} tối đa" : $"Hồi ngay {Fmt.Num(d.Now)} {what}";
            if (d.Hot > 0) s += d.Pct == true ? $", thêm {Pc(d.Hot)} trong {Fmt.Num(Economy.POT_HOT)} giây" : $", thêm {Fmt.Num(d.Hot)} trong {Fmt.Num(Economy.POT_HOT)} giây";
            if (d.Cleanse == true) s += ", giải mọi trạng thái xấu";
            if (d.Dr != null && d.Dr > 0) s += $", giảm {Pc(d.Dr.Value)} sát thương nhận trong {Fmt.Num(Economy.POT_HOT)} giây";
            if (d.Haste != null && d.Haste > 0) s += $", tăng {Pc(d.Haste.Value)} tốc đánh trong {Fmt.Num(Economy.POT_HOT)} giây";
            return s + $". Chờ {Fmt.Num(d.Cd)} giây mới uống tiếp.";
        }
    }
}
