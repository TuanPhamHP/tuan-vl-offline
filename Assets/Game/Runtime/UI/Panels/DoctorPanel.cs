using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Dược sư (duoc-pham-cua-hang.md mục 3): quầy thuốc trong tấm hội thoại NPC (npc.md mục 3.7), hàng theo tiệm 30 của JX2 (Chủ tiệm
    /// thuốc). Ba kệ thuốc sinh lực, nội lực, cả hai, mỗi kệ năm bình theo cấp đứng trên ván kệ có giá; chạm bình thì thẻ chi tiết (dòng
    /// số liệu của thẻ dược phẩm) hiện bên phải (cầm dọc: dưới quầy), chọn số 1, 10, 100 rồi Mua. Số đã chọn giữ nguyên khi đổi bình.
    /// </summary>
    public sealed class DoctorPanel : SheetShop
    {
        public override string Id => "shop-doctor";
        public override string Role => "doctor";
        public override string Title(Game g, NpcDef n) => n?.Name ?? "Dược sư Tố Vân";
        public override ShopTalk Talk(Game g) => NpcTalk.DUOC_PHAM;

        static readonly int[] NS = { 1, 10, 100 };
        /// <summary>Ba kệ theo thứ tự dòng thuốc của tiệm 30: sinh lực, nội lực, cả hai (Cửu Chuyển không bán ở Dược sư)</summary>
        static readonly string[] SHELVES = { "hp", "mp", "hm" };
        int buyN = 1;
        /// <summary>Bình đang chọn: "hp" hay "mp" cộng phẩm cấp (mở quầy là chọn sẵn bình đầu)</summary>
        string psel;

        public override string CardKey => psel;
        public override void Open(Game g) { base.Open(g); psel = "hp0"; }

        public override void Render(Game g, NpcSheet s)
        {
            var c = g.C;
            Far(s, g.Near("doctor"), "Đang đứng xa Dược sư, lại gần mới giao dịch được.", () => g.GoNpc("duocsu"));
            foreach (var k in SHELVES)
            {
                var cells = new List<(UnityEngine.Texture2D, int, string, bool, System.Action)>();
                for (int t = 0; t < Economy.PotTiers(k); t++)
                {
                    string id = k + t; var d = Economy.POTS[k][t];
                    cells.Add((ItemArt.Pot(k, t, false) ?? ItemArt.Pot(k, t, true), Economy.PotQ(k, t), Fmt.Money(d.Price), psel == id, () => Pick(() => psel = id)));
                }
                s.Shelf(Economy.POT_KIND_NAME[k], cells);
            }
            var tip = Ui.Lbl("Thuốc hồi dần theo thời gian. Phím 1, 2 uống bình đủ bù lượng đã thiếu, dòng cả hai uống chồng lên dòng đơn được. Khi PK thuốc cấp 3 trở lên hồi theo phần trăm và phải chờ giãn cách.", 12, GearUi.DIM);
            tip.style.marginTop = 4; tip.style.paddingLeft = 4; s.ShopList.Add(tip);

            // Thẻ chi tiết của bình đang chọn: dòng số liệu của thẻ dược phẩm, chọn số, nút Mua (thiếu tiền thì mờ, chạm vẫn báo)
            if (psel == null) { Msgs(s); return; }
            string pk = psel.Substring(0, 2); int pt = psel[2] - '0'; var pd = Economy.POTS[pk][pt];
            s.CardHead(ItemArt.Pot(pk, pt, false) ?? ItemArt.Pot(pk, pt, true), Economy.PotQ(pk, pt), pd.Name, Economy.PotGrade(pk, pt));
            GearUi.PotBody(g, pk, pt, s.CardLines, true);
            s.CardQty("Mỗi lần mua", NS, buyN, n => { buyN = n; Refresh?.Invoke(); });
            var prow = c.Pots[pk]; bool rich = c.Money >= pd.Price, room = prow != null && pt < prow.Count && prow[pt] > 0 || !Chars.BagFull(c), can = rich && room;
            if (!rich && Msg != "Không đủ tiền.") s.CardText("Không đủ tiền.", "#ff8a7a", 13, true);
            else if (!room && Msg != "Hành trang đã đầy.") s.CardText("Hành trang đã đầy, chừa một ô cho loại thuốc mới.", "#ff8a7a", 13, true);
            s.CardGold($"Mua {Fmt.Num(buyN)}", Act(() => Buy(g, pk, pt)), can, "mua");
            Msgs(s);
        }

        void Buy(Game g, string k, int t)
        {
            var d = Economy.POTS[k][t];
            double n = g.BuyPot(k, buyN, t);
            if (n <= 0)
            {
                bool far = !g.Near("doctor"), full = g.C.Money >= d.Price && Chars.BagFull(g.C);
                Fail(far ? "Phải đứng gần Dược sư mới mua được." : full ? "Hành trang đã đầy." : "Không đủ tiền.");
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
