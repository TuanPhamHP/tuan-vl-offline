using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Dược sư (p_doctor của panels.ts; duoc-pham-cua-hang.md mục 3): quầy thuốc trong tấm hội thoại NPC (npc.md mục 3.7). Hai kệ thuốc
    /// sinh lực, nội lực, mỗi kệ sáu bình theo phẩm cấp đứng trên ván kệ có giá; chạm bình thì thẻ chi tiết (dòng số liệu của thẻ dược phẩm)
    /// hiện bên phải (cầm dọc: dưới quầy), chọn số 1, 5, 10 rồi Mua. Số đã chọn giữ nguyên khi đổi bình.
    /// </summary>
    public sealed class DoctorPanel : SheetShop
    {
        public override string Id => "shop-doctor";
        public override string Role => "doctor";
        public override string Title(Game g, NpcDef n) => n?.Name ?? "Dược sư Tố Vân";
        public override ShopTalk Talk(Game g) => NpcTalk.DUOC_PHAM;

        static readonly int[] NS = { 1, 5, 10 };
        int buyN = 1;
        /// <summary>Bình đang chọn: "hp" hay "mp" cộng phẩm cấp (mở quầy là chọn sẵn bình đầu)</summary>
        string psel;

        public override void Open(Game g) { base.Open(g); psel = "hp0"; }

        public override void Render(Game g, NpcSheet s)
        {
            var c = g.C;
            Far(s, g.Near("doctor"), "Đang đứng xa Dược sư, lại gần mới giao dịch được.", () => g.GoNpc("duocsu"));
            foreach (var k in new[] { "hp", "mp" })
            {
                var cells = new List<(UnityEngine.Texture2D, int, string, bool, System.Action)>();
                for (int t = 0; t < Economy.POT_TIERS; t++)
                {
                    string id = k + t; var d = Economy.POTS[k][t];
                    cells.Add((ItemArt.Pot(k, t, false) ?? ItemArt.Pot(k, t, true), t, Fmt.Money(d.Price), psel == id, () => Pick(() => psel = id)));
                }
                s.Shelf(k == "hp" ? "Thuốc sinh lực" : "Thuốc nội lực", cells);
            }
            var tip = Ui.Lbl("Phím 1, 2 tự chọn bình nhỏ nhất đủ bù lượng đã mất. Auto mua phẩm cấp hợp với lượng sinh lực, nội lực hiện tại.", 12, GearUi.DIM);
            tip.style.marginTop = 4; tip.style.paddingLeft = 4; s.ShopList.Add(tip);

            // Thẻ chi tiết của bình đang chọn: dòng số liệu của thẻ dược phẩm, chọn số, nút Mua (thiếu tiền thì mờ, chạm vẫn báo)
            if (psel == null) { Msgs(s); return; }
            string pk = psel.Substring(0, 2); int pt = psel[2] - '0'; var pd = Economy.POTS[pk][pt];
            s.CardHead(ItemArt.Pot(pk, pt, false) ?? ItemArt.Pot(pk, pt, true), pt, pd.Name, Economy.POT_GRADE[pt]);
            GearUi.PotBody(g, pk, pt, s.CardLines, true);
            s.CardQty("Mỗi lần mua", NS, buyN, n => { buyN = n; Refresh?.Invoke(); });
            bool can = c.Money >= pd.Price;
            if (!can && Msg != "Không đủ tiền.") s.CardText("Không đủ tiền.", "#ff8a7a", 13, true);
            s.CardGold($"Mua {Fmt.Num(buyN)}", Act(() => Buy(g, pk, pt)), can, "mua");
            Msgs(s);
        }

        void Buy(Game g, string k, int t)
        {
            var d = Economy.POTS[k][t];
            double n = g.BuyPot(k, buyN, t);
            if (n <= 0)
            {
                bool far = !g.Near("doctor");
                Fail(far ? "Phải đứng gần Dược sư mới mua được." : "Không đủ tiền.");
                if (!far) Say?.Invoke(NpcTalk.DUOC_PHAM.NoMoney);
            }
            else
            {
                Note = $"Đã mua {Fmt.Num(n)} bình {d.Name}, hết {Fmt.Money(n * d.Price)}." + (n < buyN ? " Hết tiền nên không mua đủ." : "");
                Say?.Invoke(NpcTalk.DUOC_PHAM.Done);
            }
        }
    }
}
