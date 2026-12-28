// Đấu giá giang hồ (docs/thiet-ke/giang-ho.md mục 11c): phiên 15 phút theo giờ thật, lô cố định theo phiên, hạn mức Cực phẩm và Thần binh,
// giữ tiền khi trả giá và trả lại khi bị vượt, mua đứt, chốt phiên sau khi tắt game, lượt trả giá đi theo save.
using System.Collections.Generic;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Save;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class AucTests
    {
        const double H = 3600e3, AT21 = Economy.SIM_EPOCH + 13 * H;

        static Game NewGame(double epoch)
        {
            var c = Chars.NewChar("Thiếu hiệp", new NewLook { Gender = "nam" }, BotConfig.DefaultBot(), epoch);
            c.Lvl = 40; c.Money = 1e10; var g = new Game(c, 3) { GhOn = true }; g.Enter(World.HOME); Run(g, 1); return g;
        }

        static void Run(Game g, double secs) { for (int i = 0, n = (int)(secs / 0.05); i < n; i++) { g.Tick(0.05); g.Events.Clear(); } }

        /// <summary>Đặt đồng hồ vào giây thứ sec của phiên s rồi chạy một nhịp đấu giá</summary>
        static void At(Game g, double s, double sec) { g.C.Epoch = Game.AucStartMs(s) + sec * 1000; Run(g, 1.1); }

        static double Have(Game g) { double n = g.C.Bag.Count; foreach (var kv in g.C.Mats) n += kv.Value; return n; }

        [Test]
        public void PhienMuoiLamPhutTheoGioThat()
        {
            double s = Game.AucSlotOf(AT21);
            Assert.AreEqual(s, Game.AucSlotOf(Game.AucStartMs(s)));
            Assert.AreEqual(GiangHo.AUC_SLOT_S * 1000, Game.AucStartMs(s + 1) - Game.AucStartMs(s), 1e-6);
            // Phiên đầu ngày bắt đầu lúc 0 giờ theo GMT+7
            double day = Economy.DayOf(AT21), first = day * GiangHo.AUC_PER_DAY;
            Assert.AreEqual(day, Economy.DayOf(Game.AucStartMs(first)));
            Assert.AreEqual(day - 1, Economy.DayOf(Game.AucStartMs(first) - 1));
        }

        [Test]
        public void HanMucCucPhamThanBinh()
        {
            double day0 = Economy.DayOf(AT21);
            for (double day = day0; day < day0 + 10; day++)
            {
                int rare = 0; for (int k = 0; k < GiangHo.AUC_PER_DAY; k++) if (Game.AucRare(day * GiangHo.AUC_PER_DAY + k)) rare++;
                Assert.AreEqual(GiangHo.AUC_RARE_DAY, rare, "mỗi ngày đúng AUC_RARE_DAY phiên có Cực phẩm");
            }
            double week0 = System.Math.Floor(day0 / 7) * 7 * GiangHo.AUC_PER_DAY; int god = 0;
            for (double s = week0; s < week0 + 4 * 7 * GiangHo.AUC_PER_DAY; s++) if (Game.AucGod(s)) god++;
            Assert.AreEqual(4 * GiangHo.AUC_GOD_WEEK, god, "mỗi tuần đúng AUC_GOD_WEEK món Thần binh");
        }

        [Test]
        public void LoCoDinhTheoPhienChiCoCucPhamVaNguCac()
        {
            var g = NewGame(AT21); var g2 = NewGame(AT21);
            double day = Economy.DayOf(AT21), first = day * GiangHo.AUC_PER_DAY; int hot = 0;
            for (double s = first; s < first + GiangHo.AUC_PER_DAY; s += 7)
            {
                g.C.Epoch = g2.C.Epoch = Game.AucStartMs(s) + 5000;
                var a = g.AucLots(); var b = g2.AucLots();
                Assert.AreEqual(GiangHo.AUC_LOTS, a.Length, "chủ dự án 28/12/2026: 70 lô mỗi phiên");
                int gear = 0, yq = 0, bk = 0;
                for (int i = 0; i < a.Length; i++)
                {
                    Assert.AreEqual(Game.AucName(a[i]), Game.AucName(b[i]), "lô sinh cố định theo phiên");
                    Assert.AreEqual(a[i].Start, b[i].Start);
                    Assert.GreaterOrEqual(a[i].Buyout, a[i].Start * 1.2 - 1e-6, "mua đứt ít nhất 1,2 lần khởi điểm");
                    // Khởi điểm 70 tới 130% giá thị trường (kẹp theo bạc; món rẻ dưới một bạc thì chừa một bạc)
                    Assert.That(a[i].Start, Is.InRange(a[i].Market * 0.7 - Economy.DONG_PER_BAC, a[i].Market * 1.3 + Economy.DONG_PER_BAC), "khởi điểm lô " + Game.AucName(a[i]));
                    if (a[i].Hot) hot++;
                    if (a[i].It != null) gear++;
                    else
                    {
                        Assert.IsNotNull(ItemLooks.Goods(a[i].Goods)); Assert.IsNull(Mounts.Get(a[i].Goods), "không có ngựa");
                        if (Pouches.POUCH[a[i].Goods] != null) yq++;
                        if (a[i].Goods == MonThuong.MANH_BACH_KIM) bk++;
                    }
                }
                Assert.That(gear, Is.InRange(GiangHo.AUC_GEAR_MIN, GiangHo.AUC_GEAR_MAX), "đồ quý tối đa 15 lô");
                Assert.That(yq, Is.InRange(GiangHo.AUC_YQ_MIN, GiangHo.AUC_YQ_MAX), "Túi Yếu Quyết 5 tới 7 lô");
                Assert.That(bk, Is.InRange(GiangHo.AUC_BK_MIN, GiangHo.AUC_BK_MAX), "Mảnh Bạch Kim");
            }
            Assert.LessOrEqual(hot, GiangHo.AUC_RARE_DAY + GiangHo.AUC_GOD_WEEK, "Cực phẩm, Thần binh tới lượt vẫn hiếm như cũ");
        }

        [Test]
        public void TraGiaGiuTienBiVuotThiTraLai()
        {
            // Trả giá thấp nhất cho món Cực phẩm ở các phiên có Cực phẩm trong mười ngày: thắng thì mất đúng số đã trả và có món, thua thì
            // tiền về đủ; ít nhất một lần bị bot vượt giá
            var g = NewGame(AT21); double day0 = Economy.DayOf(AT21); int lost = 0, won = 0;
            for (double day = day0; day < day0 + 10; day++)
                for (int k = 0; k < GiangHo.AUC_PER_DAY; k++)
                {
                    double s = day * GiangHo.AUC_PER_DAY + k; if (!Game.AucRare(s)) continue;
                    At(g, s, 5);
                    var lots = g.AucLots(); int i = System.Array.FindIndex(lots, l => l.It != null && l.It.Q == 3); Assert.GreaterOrEqual(i, 0);
                    double m0 = g.C.Money, amt = g.AucMin(i), bag = g.C.Bag.Count;
                    Assert.IsNull(g.AucBidWhy(i, amt), g.AucBidWhy(i, amt) ?? "");
                    Assert.IsTrue(g.AucBid(i, amt));
                    Assert.AreEqual(m0 - amt, g.C.Money, 1e-6, "tiền bị giữ");
                    Assert.AreEqual(Game.AUC_ME, g.AucLots()[i].Lead);
                    Assert.IsNotNull(g.AucBidWhy(i, amt * 2), "đang dẫn thì không trả thêm");
                    At(g, s + 1, 2);
                    bool mine = g.C.Bag.Count + g.AucBoxList.Count > bag;
                    if (mine) { won++; Assert.AreEqual(m0 - amt, g.C.Money, 1e-6); }
                    else { lost++; Assert.AreEqual(m0, g.C.Money, 1e-6, "bị vượt giá thì tiền về đủ"); }
                    Assert.IsTrue(g.AucMine().TrueForAll(b => b.Done || b.S > s), "phiên đã qua thì lượt đã chốt");
                    Assert.IsTrue(g.AucAttention, "phiên chốt thì chấm đỏ trên icon Chợ");
                    g.AucSeen(); Assert.AreEqual(g.AucBoxList.Count > 0, g.AucAttention, "mở tab rồi thì chỉ còn chấm khi hòm có món");
                }
            Assert.Greater(lost, 0, "bot có lúc vượt giá người chơi");
            Assert.Greater(won + lost, 0);
        }

        [Test]
        public void MuaDutNhanNgay()
        {
            var g = NewGame(AT21); double s = Game.AucSlotOf(AT21) + 3; At(g, s, 10);
            var lots = g.AucLots(); int i = System.Array.FindIndex(lots, l => g.AucBuyWhy(System.Array.IndexOf(lots, l)) == null);
            Assert.GreaterOrEqual(i, 0, "có lô mua đứt được");
            double m0 = g.C.Money, price = lots[i].Buyout, have = Have(g);
            Assert.IsTrue(g.AucBuy(i));
            Assert.AreEqual(m0 - price, g.C.Money, 1e-6);
            Assert.Greater(Have(g), have, "món vào túi ngay");
            Assert.IsTrue(g.AucLots()[i].Closed);
            Assert.IsNotNull(g.AucBidWhy(i, price * 2));
            // Sang phiên sau không nhận thêm lần nữa
            double after = Have(g); At(g, s + 1, 2); Assert.AreEqual(after, Have(g));
        }

        [Test]
        public void TatGameGiuaPhienMoLaiVanChot()
        {
            var g = NewGame(AT21); double s = Game.AucSlotOf(AT21) + 5; At(g, s, 30);
            var lots = g.AucLots(); int i = 0; double amt = g.AucMin(i), m0 = g.C.Money, have = Have(g);
            Assert.IsTrue(g.AucBid(i, amt));
            var c2 = SaveFile.Parse(SaveFile.Serialize(g.C), g.C.Epoch);
            Assert.AreEqual(1, c2.Gh.Auc.Count); Assert.AreEqual(amt, c2.Gh.Auc[0].Amt);
            // Mở lại sau khi phiên đã hết
            c2.Epoch = Game.AucStartMs(s + 3);
            var g2 = new Game(c2, 3) { GhOn = true }; g2.Enter(World.HOME); Run(g2, 1.1);
            Assert.IsTrue(g2.C.Gh.Auc.TrueForAll(b => b.Done), "phiên đã qua được chốt khi mở lại");
            bool won = Have(g2) + g2.AucBoxList.Count > have;
            Assert.AreEqual(won ? m0 - amt : m0, g2.C.Money, 1e-6);
        }

        [Test]
        public void RaoMonQuyTruocMotPhien()
        {
            // Phiên sau có Cực phẩm: 5 phút trước khi mở có bot rao đúng tên món, đúng giờ mở trên kênh Rao bán
            var g = NewGame(AT21); double s = Game.AucSlotOf(AT21);
            while (!Game.AucRare(s + 1) && !Game.AucGod(s + 1)) s++;
            g.C.Epoch = Game.AucStartMs(s + 1) + 1000; var lot = System.Array.Find(g.AucLots(), l => l.It != null); string name = Game.AucName(lot);
            g.C.Epoch = Game.AucStartMs(s + 1) - (GiangHo.AUC_RAO_S - 5) * 1000;
            var rb = new List<string>();
            for (int i = 0; i < 25 / 0.05; i++) { g.Tick(0.05); foreach (var e in g.Events) if (e is LogEvent l && l.Tone == "rb") rb.Add(l.Text); g.Events.Clear(); }
            Assert.IsTrue(rb.Exists(t => t.Contains(name) || ChatCmd.Fold(t).Contains(ChatCmd.Fold(name))), "có tin rao " + name + ": " + string.Join(" | ", rb));
        }

        [Test]
        public void SaveDiDangBoLuotHong()
        {
            var g = NewGame(AT21); At(g, Game.AucSlotOf(AT21) + 1, 5);
            Assert.IsTrue(g.AucBid(0, g.AucMin(0)));
            var raw = SaveFile.Serialize(g.C);
            var j = (Newtonsoft.Json.Linq.JObject)LacKiem.Save.Json.ParseTree(raw);
            var auc = (Newtonsoft.Json.Linq.JArray)j["gh"]["auc"];
            auc.Add(new Newtonsoft.Json.Linq.JObject { ["s"] = "x" });
            auc.Add(new Newtonsoft.Json.Linq.JObject { ["s"] = 1.0, ["i"] = 0.0, ["amt"] = 5.0, ["t"] = 1.0, ["l"] = 40.0, ["buy"] = 3.0 });
            j["gh"]["aucBoxes"] = new Newtonsoft.Json.Linq.JArray { 5, new Newtonsoft.Json.Linq.JObject { ["goods"] = "bach_cau_hoan", ["n"] = 2.0 } };
            var c2 = SaveFile.Parse(LacKiem.Save.Json.Stringify(j), g.C.Epoch);
            Assert.IsNotNull(c2, "lượt hỏng không làm hỏng cả save");
            Assert.AreEqual(1, c2.Gh.Auc.Count);
            Assert.AreEqual(1, c2.Gh.AucBoxes.Count);
        }

        [Test]
        public void ChiMonGiaoDichDuocLenDauGia()
        {
            // Mẫu server ghi không giao dịch được (cột 1, 2) không lên đấu giá, kể cả lô Tàng Kiếm (chủ dự án 18:05 28/12/2026)
            if (!Jx2Items.Loaded) Assert.Ignore("thiếu Jx2Data/items.tsv");
            var g = NewGame(AT21); g.C.Lvl = 80; double first = Economy.DayOf(AT21) * GiangHo.AUC_PER_DAY; int seen = 0;
            for (double s = first; s < first + 3 * GiangHo.AUC_PER_DAY; s++)
            {
                g.C.Epoch = Game.AucStartMs(s) + 5000;
                foreach (var l in g.AucLots())
                    if (l.It?.T != null && Jx2Items.Get(l.It.T) != null) { seen++; Assert.IsFalse(TrangBiBo.NoTrade(Jx2Items.Get(l.It.T)), Game.AucName(l)); }
            }
            Assert.Greater(seen, 0);
        }
    }
}
