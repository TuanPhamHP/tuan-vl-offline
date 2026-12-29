// Giang hồ 100 bot, vòng 5 (docs/thiet-ke/giang-ho.md): người chơi bày sạp trong thành, bot ghé mua món hợp cấp với giá không quá
// GiangHo.MY_MAX lần giá thị trường; bot nhắn riêng hỏi mua đồ trong túi người chơi (lời mời giao dịch), người chơi đồng ý, từ chối hay
// mặc cả. Tiền đi qua ví của bot, không có trần mỗi ngày (chủ dự án chọn). Sạp và lời mời chỉ có trong phiên, không lưu.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Một món người chơi bày: id món trong túi, giá (đồng)</summary>
        public sealed class MyWare { public double ItemId, Price; }
        /// <summary>
        /// Lời bot hỏi mua một món trong túi người chơi: bot, id món, giá bot trả, hết hạn (đồng hồ giang hồ), số lần đã mặc cả; Agreed là người
        /// chơi đã nhận lời qua chat ("ok"), giao diện mở bảng Giao dịch có sẵn món để chốt
        /// </summary>
        public sealed class TradeOffer { public string Bot; public double ItemId, Price, Until; public int Haggle; public bool Agreed; }

        /// <summary>Sạp của người chơi: đang bày, bảng hiệu, các món; đã bán bao nhiêu món, được bao nhiêu tiền trong lần bày này</summary>
        public bool MyStallOn; public string MyStallSign; public readonly List<MyWare> MyWares = new List<MyWare>();
        public double MyStallSold, MyStallEarned;
        double myStallX, myStallY;
        /// <summary>Lời hỏi mua đang chờ người chơi trả lời; null khi không có</summary>
        public TradeOffer Offer;
        double offerCd;

        /// <summary>
        /// Giá thị trường của một món (bot định giá khi mua, gợi ý giá khi bày, giá lô đấu giá): như giá sạp của bot buôn bán trung bình, nhân
        /// hệ số cường hóa GiaCho.PlusK (docs/thiet-ke/gia-cho-cuong-hoa.md)
        /// </summary>
        public static double MarketPrice(Item it) => NicePrice(MarketBase(it) * GiaCho.PlusK(it.Plus));
        /// <summary>
        /// Giá thị trường chưa tính cường hóa (đồng): Tàng Kiếm Hoàng Kim, bộ Lương Sơn, Thái Hư Huyễn, Cửu Thiên Huyền theo giá chủ dự án đặt
        /// (GiaCho.GameVangOf); đồ Tàng Kiếm 5x, 7x, đồ quý boss Tàng Kiếm, Thần binh theo giá chợ VNG chia 10 (GiaCho.VangOf, FromVng); Kim Xà theo
        /// giá túi Ngự Các (GiaCho.KxVang); mọi món theo bộ khác theo GiaCho.SetGameOf (trang sức dưỡng thành Hào Hiệp Giới, Bội cũng vậy, không
        /// theo giá túi Kim Xà); đồ ngẫu nhiên phẩm 3 trở xuống giữ công thức cũ: giá thương nhân × PRICE_K × 1,2, Cực phẩm × RARE_K. Đồ ngẫu
        /// nhiên (kể cả Thần binh ngẫu nhiên) nhân thêm hệ số theo độ hợp dòng của nhánh hưởng lợi nhất (GearBrain.PriceK, chủ dự án chốt
        /// 29/12/2026: ×0,3 lệch hệ, ×1 dùng tạm, ×3 đúng hệ); đồ quý boss Tàng Kiếm giữ giá đặt theo ô
        /// </summary>
        public static double MarketBase(Item it)
        {
            if (KimXa.Is(it) && !KimXa.IsHaoHiep(KimXa.Piece(it.T))) return GiaCho.Vang(GiaCho.KxVang());
            var t = it?.T != null ? Jx2Items.Get(it.T) : null;
            double gv = GiaCho.GameVangOf(it, t); if (gv > 0) return GiaCho.Vang(gv);
            double v = GiaCho.VangOf(it, t), k = t != null && GiaCho.IsGood(t.Id) ? 1 : GearBrain.PriceK(it);
            return (v > 0 ? GiaCho.FromVng(v) : Items.SellPrice(it) * GiangHo.PRICE_K * 1.2 * (it.Q >= 3 ? GiangHo.RARE_K : 1)) * k;
        }

        /// <summary>
        /// Hệ số muốn mua món it của bot g theo bộ não đồ (GearBrain): đồ có dòng ngẫu nhiên thì theo hạng tốt hơn trong hai chế độ của món với
        /// nhánh của bot (dưới cấp bái sư là Tân Thủ), GiangHo.GEAR_WANT; món lệch hệ, không mặc được (loại vũ khí, hệ phái, giới tính) thì chỉ
        /// bot máu buôn bán từ GEAR_RESELL mua để bán lại, bot khác 0. Món khác (đồ trắng, đồ theo bộ, món hàng) là 1
        /// </summary>
        public double GhGearWant(GhLive g, Item it)
        {
            if (!GearBrain.HasLines(it)) return 1;
            var t = Jx2Items.Get(it.T); string br = g.S.Lvl < Skills.SECT_JOIN_LVL ? "" : g.Def.Branch;
            int grade = GearBrain.RAC;
            if (GearBrain.Wears(it, t, br) && (t.Sex == 0 || t.Sex == (g.Def.Female ? 2 : 1)))
                grade = Math.Max(GearBrain.Rate(it, br, GearBrain.PVE).Grade, GearBrain.Rate(it, br, GearBrain.PVP).Grade);
            if (grade > GearBrain.RAC) return GiangHo.GEAR_WANT[grade];
            return g.Def.Trade >= GiangHo.GEAR_RESELL ? GiangHo.GEAR_WANT[GearBrain.RAC] : 0;
        }

        /// <summary>Món trong túi có id này; null nếu không có (đã bán, đã mặc…)</summary>
        Item BagItem(double id) { foreach (var it in C.Bag) if (it.Id == id) return it; return null; }

        /// <summary>Lý do không mở sạp được; null là mở được</summary>
        public string MyStallWhy()
        {
            if (!GhOn || Gh.Count == 0) return "Giang hồ chưa mở.";
            if (Dead) return "Đang gục.";
            if (!Town || Duel != null || Dungeon != null || Testing != null) return "Chỉ bày sạp được trong thành.";
            return null;
        }

        /// <summary>Mở sạp tại chỗ đang đứng (đứng yên; đi khỏi chỗ thì sạp tự dọn)</summary>
        public bool MyStallOpen(string sign)
        {
            if (MyStallWhy() != null) return false;
            Stop(); MyStallOn = true; MyStallSign = string.IsNullOrWhiteSpace(sign) ? "Sạp của " + C.Name : sign.Trim();
            if (MyStallSign.Length > 40) MyStallSign = MyStallSign.Substring(0, 40);
            myStallX = Player.X; myStallY = Player.Y; MyStallSold = 0; MyStallEarned = 0;
            Log("Đã mở sạp: " + MyStallSign + ".", "info"); Rev++; return true;
        }

        /// <summary>Dọn sạp (món vẫn trong túi)</summary>
        public void MyStallClose(string why = null)
        {
            if (!MyStallOn) return;
            MyStallOn = false; MyWares.Clear();
            Log(why ?? $"Đã dọn sạp. Lần này bán được {Js.Grp(MyStallSold)} món.", "info"); Rev++;
        }

        /// <summary>Lý do không bày được món này với giá này; null là bày được</summary>
        public string MyStallAddWhy(Item it, double price)
        {
            if (!MyStallOn) return "Mở sạp trước đã.";
            if (it == null || !C.Bag.Contains(it)) return "Món này không còn trong túi.";
            if (MyWares.Exists(w => w.ItemId == it.Id)) return "Món này đang bày rồi.";
            if (it.Bind == true) return "Món đã khóa, không bày bán được.";
            if (MyWares.Count >= GiangHo.MY_MAX_WARES) return $"Sạp bày tối đa {GiangHo.MY_MAX_WARES} món.";
            if (price < Economy.DONG_PER_BAC) return "Giá ít nhất " + Economy.Money(Economy.DONG_PER_BAC) + ".";
            return null;
        }

        public bool MyStallAdd(Item it, double price)
        {
            if (MyStallAddWhy(it, price) != null) return false;
            MyWares.Add(new MyWare { ItemId = it.Id, Price = Math.Floor(price) }); Rev++; return true;
        }

        public void MyStallRemove(double itemId) { if (MyWares.RemoveAll(w => w.ItemId == itemId) > 0) Rev++; }

        /// <summary>
        /// Mỗi lần tầng thế giới cập nhật: đi khỏi chỗ hay rời thành thì sạp tự dọn; món không còn trong túi thì bỏ khỏi sạp; mỗi món có bot
        /// hợp cấp, đủ tiền đang ở thành này thì có lúc mua (giá càng sát giá thị trường càng nhanh, quá MY_MAX lần thì không ai mua); đồ có dòng
        /// ngẫu nhiên thì bot thấy món hợp nhánh mình (GhGearWant) mới mua, món đúng hệ dễ có người mua hơn
        /// </summary>
        void MyStallTick(double dt)
        {
            if (!MyStallOn) return;
            if (MyStallWhy() != null || Dist(Player.X, Player.Y, myStallX, myStallY) > 1.2) { MyStallClose("Đã dọn sạp vì rời chỗ bày."); return; }
            for (int i = MyWares.Count - 1; i >= 0; i--)
            {
                var w = MyWares[i]; var it = BagItem(w.ItemId);
                if (it == null) { MyWares.RemoveAt(i); Rev++; continue; }
                double v = MarketPrice(it), k = (GiangHo.MY_MAX * v - w.Price) / ((GiangHo.MY_MAX - 1) * v);
                if (k <= 0 || GhNext() >= GiangHo.MY_BUY_P * Math.Min(2, k) * dt / GiangHo.TICK) continue;
                var by = GhPick(b => b.S.Map == Map.Def.Id && b.S.Money >= w.Price && Math.Abs(b.S.Lvl - it.Lvl) <= GiangHo.MY_LVL_GAP ? (0.2 + b.Def.Trade) * GhGearWant(b, it) : 0);
                if (by == null) continue;
                C.Bag.Remove(it); MyWares.RemoveAt(i); C.Money += w.Price; by.S.Money -= w.Price; MyStallSold++; MyStallEarned += w.Price;
                Log($"{by.Def.Name} đã mua {Items.ItemName(it)}{(it.Plus > 0 ? " +" + Js.Grp(it.Plus) : "")} ở sạp của bạn.", "good"); Rev++;
                GhFr(by, GiangHo.FR_STALL); GhMet(by, "mua ở sạp của bạn");
                if (GhChatK > 0 && GhNext() < 0.6) GhSay(by, PcOfBot(by) != null ? "ln" : "mat", "mua_sap", 0.8, null, true);
            }
        }

        /// <summary>Bot hiện thân của một bot giang hồ trên map này; null nếu không hiện</summary>
        Actor PcOfBot(GhLive g) { foreach (var a in Pcs) if (pcs[a.Id].G == g) return a; return null; }

        /// <summary>
        /// Lời hỏi mua: thỉnh thoảng (cách nhau OFFER_CD giây) một bot hợp cấp, đủ tiền nhắn riêng hỏi mua một món trong túi người chơi, trả
        /// 70 tới 100% giá thị trường; lời mời hết hạn sau OFFER_S giây. Đồ có dòng ngẫu nhiên thì chỉ bot thấy món hợp nhánh mình hỏi (bot buôn
        /// bán hỏi mua món lệch hệ để bán lại thì trả thấp hơn theo GhGearWant)
        /// </summary>
        void GhOfferTick(double dt)
        {
            if (Offer != null)
            {
                if (ghClock > Offer.Until) { var g0 = GhById(Offer.Bot); Offer = null; Rev++; if (g0 != null && g0.On && GhChatK > 0) GhSay(g0, "mat", "het_han", 0.3, null, true); }
                return;
            }
            offerCd -= dt;
            if (offerCd > 0 || GhChatK <= 0 || Dead || Duel != null || Testing != null || C.Bag.Count == 0) return;
            if (GhNext() >= dt / GiangHo.OFFER_EVERY) return;
            offerCd = GiangHo.OFFER_CD;
            var it = C.Bag[(int)(GhNext() * C.Bag.Count)];
            if (it.Q < 1 || it.Bind == true) return;
            double v = MarketPrice(it);
            var by = GhPick(b => b.S.Money >= v && Math.Abs(b.S.Lvl - it.Lvl) <= GiangHo.MY_LVL_GAP ? (b.Def.Trade + 0.1) * GhGearWant(b, it) : 0); if (by == null) return;
            double price = NicePrice(v * (0.7 + GhNext() * 0.15 + by.Def.Trade * 0.15) * Math.Min(1, GhGearWant(by, it)));
            Offer = new TradeOffer { Bot = by.Def.Id, ItemId = it.Id, Price = price, Until = ghClock + GiangHo.OFFER_S };
            ghWare = new StallWare { It = it, Price = price }; GhSay(by, "mat", "hoi_mua", 0.5, null, true); ghWare = null;
            Rev++;
        }

        /// <summary>Món đang được hỏi mua; null nếu không có lời mời hay món không còn trong túi</summary>
        public Item OfferItem() => Offer == null ? null : BagItem(Offer.ItemId);
        /// <summary>Giây còn lại của lời hỏi mua (0 khi không có)</summary>
        public double OfferLeft() => Offer == null ? 0 : Math.Max(0, Offer.Until - ghClock);
        /// <summary>Tên bot đang hỏi mua</summary>
        public string OfferBotName() => GhById(Offer?.Bot)?.Def.Name;

        /// <summary>Lý do không chốt được lời mời; null là chốt được</summary>
        public string TradeWhy()
        {
            if (Offer == null) return "Không có ai hỏi mua.";
            var g = GhById(Offer.Bot); if (g == null || !g.On) return "Người mua đã thoát game.";
            if (OfferItem() == null) return "Món đó không còn trong túi.";
            if (g.S.Money < Offer.Price) return g.Def.Name + " không đủ tiền.";
            return null;
        }

        /// <summary>Đồng ý bán: món rời túi, tiền từ ví bot vào túi người chơi</summary>
        public bool TradeAccept()
        {
            if (TradeWhy() != null) return false;
            var g = GhById(Offer.Bot); var it = OfferItem(); double price = Offer.Price;
            C.Bag.Remove(it); MyWares.RemoveAll(w => w.ItemId == it.Id); C.Money += price; g.S.Money -= price; Offer = null; offerCd = GiangHo.OFFER_CD;
            Log($"Đã bán {Items.ItemName(it)}{(it.Plus > 0 ? " +" + Js.Grp(it.Plus) : "")} cho {g.Def.Name}.", "good"); Rev++;
            GhFr(g, GiangHo.FR_TRADE); GhMet(g, "giao dịch");
            if (GhChatK > 0) GhSay(g, "mat", "cam_on_ban", 0.6, null, true);
            return true;
        }

        /// <summary>Từ chối: bot có lúc nói một câu</summary>
        public void TradeDecline()
        {
            if (Offer == null) return;
            var g = GhById(Offer.Bot); Offer = null; offerCd = GiangHo.OFFER_CD; Rev++;
            if (g != null && g.On && GhChatK > 0 && GhNext() < 0.6) GhSay(g, "mat", "thoi_khoi", 0.6, null, true);
        }

        /// <summary>
        /// Người chơi nhắn Mật cho bot đang hỏi mua (chủ dự án 23/12/2026: trả lời "ok" mà bot hỏi "ai đấy"): đồng ý (hay nói giá không cao hơn
        /// giá bot trả) thì nhận lời (Agreed, bot chốt giá, giao diện mở bảng Giao dịch có sẵn món như bấm Bán), không thì từ chối, nói giá cao
        /// hơn (8b, 1v200) thì mặc cả theo giá đó, đòi thêm mà không nói giá thì đòi thêm 20%; câu không rõ thì bot hỏi lại và chờ thêm
        /// </summary>
        void GhTradeReply(GhLive g, string msg)
        {
            var a = GiangHoTalk.TradeAnswer(msg, out double price);
            if (a == "price" && price <= Offer.Price) a = "yes";
            if (a == "yes")
            {
                var why = TradeWhy();
                if (why != null) { Log(why, "info"); Offer = null; offerCd = GiangHo.OFFER_CD; Rev++; return; }
                Offer.Agreed = true; Offer.Until = Math.Max(Offer.Until, ghClock + GiangHo.OFFER_S); Rev++;
                ghWare = new StallWare { It = OfferItem(), Price = Offer.Price }; GhSay(g, "mat", "chot", 0.6, null, true); ghWare = null;
                return;
            }
            if (a == "no") { TradeDecline(); return; }
            if (a == "price" || a == "more")
            {
                var res = TradeHaggle(a == "price" ? price : Offer.Price * 1.2);
                if (res != "ok" && res != "counter" && res != "quit") { Log(res, "info"); Offer = null; offerCd = GiangHo.OFFER_CD; Rev++; }
                return;
            }
            Offer.Until = Math.Max(Offer.Until, ghClock + GiangHo.OFFER_S / 2);
            var it = OfferItem();
            if (it == null) return;
            ghWare = new StallWare { It = it, Price = Offer.Price }; GhSay(g, "mat", "hoi_lai", 1 + GhNext() * 2, null, true); ghWare = null;
        }

        /// <summary>
        /// Mặc cả: người chơi đòi giá price. Không cao hơn giá bot trả thì chốt luôn; cao hơn thì bot nhận với xác suất giảm dần theo độ đòi
        /// (bot cay cú khó tính hơn), không nhận thì trả giá giữa hai bên, đòi quá 1,4 lần hay mặc cả quá MAX_HAGGLE lần thì bot bỏ.
        /// Trả "ok" (bot nhận giá mới), "counter" (bot trả giá khác), "quit" (bot bỏ), hoặc lý do không mặc cả được
        /// </summary>
        public string TradeHaggle(double price)
        {
            var why = TradeWhy(); if (why != null) return why;
            var g = GhById(Offer.Bot); double ratio = price / Offer.Price;
            if (ratio <= 1) { Offer.Price = Math.Floor(price); return TradeAccept() ? "ok" : TradeWhy(); }
            Offer.Haggle++; Offer.Until = ghClock + GiangHo.OFFER_S;
            if (ratio > 1.4 || Offer.Haggle > GiangHo.MAX_HAGGLE || g.S.Money < price && g.S.Money < Offer.Price * 1.05)
            {
                Offer = null; offerCd = GiangHo.OFFER_CD; Rev++;
                if (GhChatK > 0) GhSay(g, "mat", "thoi_khoi", 0.6, null, true);
                return "quit";
            }
            double p = Math.Max(0, 1.3 - ratio) * (0.6 + (1 - g.Def.Salty) * 0.4);
            var it = OfferItem();
            if (GhNext() < p && g.S.Money >= price)
            {
                Offer.Price = NicePrice(price); Rev++;
                ghWare = new StallWare { It = it, Price = Offer.Price }; if (GhChatK > 0) GhSay(g, "mat", "chot", 0.6, null, true); ghWare = null;
                return "ok";
            }
            Offer.Price = Math.Min(g.S.Money, NicePrice((Offer.Price + price) / 2)); Rev++;
            ghWare = new StallWare { It = it, Price = Offer.Price }; if (GhChatK > 0) GhSay(g, "mat", "tra_gia", 0.6, null, true); ghWare = null;
            return "counter";
        }
    }
}
