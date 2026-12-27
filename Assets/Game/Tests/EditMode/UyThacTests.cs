// Sạp ủy thác offline (docs/thiet-ke/giang-ho.md mục 12; Sim/Game.GiangHo.Offline.cs): 30 tới 50 sạp mỗi thành xếp lưới giữa thành chừa lối
// đủ hai người đi, tên không trùng, hàng hầu hết Hiếm trở lên và món Ngự Các, mua thì tiền vào quỹ giang hồ, quỹ nâng đồ cho bot chăm cày.
using System;
using System.Collections.Generic;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Save;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class UyThacTests
    {
        const double H = 3600e3, AT21 = Economy.SIM_EPOCH + 13 * H;

        static Game NewGame(double epoch = AT21)
        {
            var c = Chars.NewChar("Thiếu hiệp", new NewLook { Gender = "nam" }, BotConfig.DefaultBot(), epoch);
            c.Lvl = 40; var g = new Game(c, 3) { GhOn = true }; return g;
        }
        static void Run(Game g, double secs) { for (int i = 0, n = (int)(secs / 0.05); i < n; i++) { g.Tick(0.05); g.Events.Clear(); } }

        [Test]
        public void MoiThanhBaMuoiToiNamMuoiSapCachDeu()
        {
            foreach (var id in GiangHo.OFF_TOWNS)
            {
                int n = Game.OffCount(id); Assert.That(n, Is.InRange(GiangHo.OFF_MIN, GiangHo.OFF_MAX), id);
                var g = NewGame(); g.Enter(id); Run(g, 0.2);
                Assert.AreEqual(n, g.Offs.Count, id + ": đủ số sạp");
                var names = new HashSet<string>(); var npcs = World.NpcsOf(id);
                for (int i = 0; i < g.Offs.Count; i++)
                {
                    var a = g.Offs[i]; Assert.IsTrue(names.Add(a.Name), id + ": trùng tên " + a.Name); Assert.IsTrue(GiangHoTalk.Clean(a.Name), a.Name);
                    for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++) Assert.IsFalse(PathFind.Blocked(g.Map, a.X + dx, a.Y + dy), id + ": quanh sạp phải trống");
                    for (int j = 0; j < i; j++) Assert.GreaterOrEqual(Math.Max(Math.Abs(a.X - g.Offs[j].X), Math.Abs(a.Y - g.Offs[j].Y)), GiangHo.OFF_STEP - 1e-9, id + ": sạp cách nhau đủ hai người đi qua");
                    foreach (var q in npcs) Assert.GreaterOrEqual(Math.Sqrt((q.X - a.X) * (q.X - a.X) + (q.Y - a.Y) * (q.Y - a.Y)), GiangHo.OFF_NPC_GAP, id + ": không ngồi đè NPC");
                    Assert.IsNotNull(g.PcSign(a), "có bảng hiệu"); Assert.IsTrue(Game.IsOff(g.PcBotId(a)));
                }
            }
            var h = NewGame(); h.Enter(World.HOME); Run(h, 0.2); if (Array.IndexOf(GiangHo.OFF_TOWNS, World.HOME) < 0) Assert.AreEqual(0, h.Offs.Count, "map không phải thành lớn thì không có chợ ủy thác");
        }

        [Test]
        public void HangHiemTroLenVaMonNguCac()
        {
            var g = NewGame(); g.Enter("jx100"); Run(g, 0.2);
            int items = 0, hiem = 0, rare = 0, goods = 0, shops = 0; var kinds = new HashSet<string>();
            foreach (var a in g.Offs)
            {
                var ws = g.StallWares(g.PcBotId(a)); Assert.IsNotNull(ws); Assert.AreEqual(0, g.StallBuys(g.PcBotId(a)).Count, "ủy thác không thu mua");
                bool shop = Game.OffShop(g.PcBotId(a)); if (shop) shops++;
                int ng = ws.FindAll(w => w.Goods != null).Count;
                Assert.That(ng, shop ? Is.InRange(GiangHo.OFF_SHOP_GOODS_MIN, GiangHo.OFF_SHOP_GOODS_MAX) : Is.InRange(GiangHo.OFF_GOODS_MIN, GiangHo.OFF_GOODS_MAX), "số món Ngự Các");
                Assert.AreEqual(shop ? GiangHo.OFF_SHOP_ITEMS : GiangHo.OFF_ITEMS, ws.Count - ng, "số món đồ");
                foreach (var w in ws)
                {
                    if (w.It != null) { items++; if (w.It.Q >= 2) hiem++; if (w.It.Q >= 3) rare++; Assert.GreaterOrEqual(w.It.Lvl, g.C.Lvl + GiangHo.OFF_LVL_MIN, "đồ cấp cao"); }
                    else
                    {
                        goods++; kinds.Add(w.Goods);
                        Assert.Contains(w.Goods, Shops.NGU_CAC_GOODS, "chỉ bày món Ngự Các"); Assert.IsFalse(Array.IndexOf(Shops.NGU_CAC_QUEST, w.Goods) >= 0);
                        Assert.AreEqual(1, ws.FindAll(x => x.Goods == w.Goods).Count, "món Ngự Các không lặp trong một sạp");
                        if (Mounts.Get(w.Goods) != null) Assert.AreEqual(1, w.N, "ngựa bày một con");
                        Assert.GreaterOrEqual(w.Price, Shops.LsTOf(w.Goods) * GiangHo.OFF_LT_BAC * Economy.DONG_PER_BAC * 0.9 - 1, "giá theo linh thạch Ngự Các");
                    }
                    Assert.Greater(w.Price, 0);
                }
            }
            Assert.Greater(hiem, items * 0.8, "hầu hết là đồ Hiếm trở lên"); Assert.AreEqual(GiangHo.OFF_RARE_DAY, rare, "mỗi thành mỗi ngày đúng số món Cực phẩm");
            Assert.GreaterOrEqual(goods, g.Offs.Count * GiangHo.OFF_GOODS_MIN, "sạp nào cũng có vài món mua bằng linh thạch");
            Assert.Greater(shops, 0, "thành có tiệm Ngự Các"); Assert.Less(shops, g.Offs.Count / 2);
            // Chín phần mười trở lên: số món Ngự Các tăng dần theo từng hệ mới (mật thất, ngôi sao…), số trượt tuyệt đối dễ gãy theo hạt giống
            Assert.GreaterOrEqual(kinds.Count, (int)(Game.OffGoodsIds().Count * 0.9), "cả chợ bày gần đủ mọi món Ngự Các");
            Assert.IsTrue(Game.OffGoodsIds().Exists(id => Mounts.Get(id) != null), "có cả ngựa");
        }

        [Test]
        public void MuaThiTienVaoQuyVaNapLaiVanDaBan()
        {
            var g = NewGame(); g.Enter("jx100"); Run(g, 0.2); g.C.Money = Economy.Vang(200);
            var a = g.Offs[0]; var id = g.PcBotId(a); var ws = g.StallWares(id); int i = ws.FindIndex(w => w.It != null && w.Left > 0);
            Assert.IsNotNull(g.StallBuyWhy(id, i), "đứng xa thì không mua được");
            g.Player.X = a.X + 1; g.Player.Y = a.Y; Assert.AreEqual(a, g.StallNear(), "đứng gần thì nút Sạp hiện đúng chủ sạp");
            Assert.IsNull(g.StallBuyWhy(id, i), g.StallBuyWhy(id, i) ?? "");
            double fund = g.GhFund, money = g.C.Money, price = g.StallPriceNow(id, ws[i]); string name = Items.ItemName(ws[i].It);
            Assert.IsTrue(g.StallBuy(id, i));
            Assert.AreEqual(money - price, g.C.Money, 1e-6); Assert.AreEqual(fund + price, g.GhFund, 1e-6, "tiền vào quỹ giang hồ");
            Assert.AreEqual(0, g.StallWares(id)[i].Left); Assert.AreEqual(0, g.StallDiscount(id), "ủy thác không mặc cả");
            var c2 = SaveFile.Parse(SaveFile.Serialize(g.C), AT21); var g2 = new Game(c2, 3) { GhOn = true }; g2.Enter("jx100"); Run(g2, 0.2);
            var w2 = g2.StallWares(id); Assert.AreEqual(0, w2[i].Left, "nạp lại vẫn đã bán"); Assert.AreEqual(name, Items.ItemName(w2[i].It), "hàng cố định theo sạp và ngày");
            Assert.AreEqual(g.GhFund, g2.GhFund, 1e-6, "quỹ lưu trong save");
        }

        [Test]
        public void SapBotOnlineCungGiaNguCac()
        {
            // Chủ dự án 24/12/2026: sạp bot online tính giá món Ngự Các như chợ ủy thác (giá linh thạch × LT_BAC bạc)
            foreach (var (id, bac) in GiangHo.STALL_GOODS_LIST) { Assert.Greater(Shops.LsTOf(id), 0, id); Assert.AreEqual(Shops.LsTOf(id) * GiangHo.LT_BAC, bac, 1e-9, id); }
            var nuOa = Array.Find(GiangHo.STALL_GOODS_LIST, x => x.id == "nu_oa_tinh_thach");
            Assert.AreEqual(Economy.Vang(Shops.LsTOf("nu_oa_tinh_thach")), nuOa.bac * Economy.DONG_PER_BAC, 1e-6, "1 linh thạch = 1 vàng");
            Assert.AreEqual(Economy.Vang(1), GiangHo.LT_BAC * Economy.DONG_PER_BAC, 1e-9);
        }

        [Test]
        public void MuaNguaVaMonNguCacOSapUyThac()
        {
            var g = NewGame(); g.Enter("jx100"); Run(g, 0.2); g.C.Money = Economy.Vang(5000);
            bool horse = false, mat = false;
            foreach (var a in g.Offs)
            {
                var id = g.PcBotId(a); var ws = g.StallWares(id); g.Player.X = a.X + 1; g.Player.Y = a.Y;
                for (int i = 0; i < ws.Count; i++)
                {
                    var w = ws[i]; if (w.Goods == null || w.Left < 1) continue;
                    var md = Mounts.Get(w.Goods);
                    if (md != null && !horse && (md.Sect == null || md.Sect == g.C.Sect) && !g.HasMount(w.Goods))
                    { Assert.IsTrue(g.StallBuy(id, i), g.StallBuyWhy(id, i) ?? ""); Assert.IsTrue(g.HasMount(w.Goods), "ngựa vào ô thú cưỡi"); horse = true; }
                    else if (md == null && !mat)
                    { var key = Shops.MatKey(w.Goods, false); double n0 = g.C.Mats[key]; Assert.IsTrue(g.StallBuy(id, i)); Assert.AreEqual(n0 + 1, g.C.Mats[key], "món Ngự Các vào túi, không khóa"); mat = true; }
                }
                if (horse && mat) break;
            }
            Assert.IsTrue(mat, "mua được món Ngự Các"); Assert.IsTrue(horse, "mua được ngựa");
            // Ngựa đã có thì sạp khác bày cùng con cũng không bán nữa
            foreach (var a in g.Offs)
            {
                var id = g.PcBotId(a); var ws = g.StallWares(id); g.Player.X = a.X + 1; g.Player.Y = a.Y;
                for (int i = 0; i < ws.Count; i++) if (ws[i].Goods != null && ws[i].Left > 0 && g.HasMount(ws[i].Goods)) StringAssert.Contains("Đã có", g.StallBuyWhy(id, i));
            }
        }

        [Test]
        public void NguoiKhacMuaMatDanTrongNgay()
        {
            // Lúc 8 giờ sáng gần như còn đủ hàng, tới 23 giờ đã bị mua mất khoảng OFF_SELL_P
            var morning = NewGame(Economy.SIM_EPOCH - 2 * H); morning.Enter("jx200"); Run(morning, 0.2);
            var night = NewGame(Economy.SIM_EPOCH + 15 * H); night.Enter("jx200"); Run(night, 0.2);
            double a = 0, b = 0, n = 0;
            for (int k = 0; k < morning.Offs.Count; k++)
            {
                var id = morning.PcBotId(morning.Offs[k]);
                foreach (var w in morning.StallWares(id)) { a += w.Left; n += w.N; }
                foreach (var w in night.StallWares(id)) b += w.Left;
            }
            Assert.Greater(a / n, 0.9, "sáng sớm còn gần đủ"); Assert.Less(b / n, 0.85, "tối đã bị người khác mua mất một phần"); Assert.Greater(b / n, 0.5);
        }

        [Test]
        public void QuyNangDoChoBotChamCay()
        {
            var g = NewGame(); g.Enter("jx100"); Run(g, 0.2);
            var top = new List<Game.GhLive>(g.Gh); top.Sort((x, y) => (y.Def.Grind + y.Def.War).CompareTo(x.Def.Grind + x.Def.War));
            var best = top[0]; double pow = g.GhPower(best), plus = best.S.Plus;
            g.C.Gh.Fund = Economy.Vang(400);
            // Sang ngày: cộng tiền bán cho người khác của các thành rồi tiêu quỹ
            g.C.Epoch += 24 * H; Run(g, 6);
            Assert.Greater(best.S.Plus + best.S.Gear, plus, "bot chăm cày nhất được nâng đồ"); Assert.Greater(g.GhPower(best), pow, "lực chiến tăng");
            int upped = 0; foreach (var x in g.Gh) if (x.S.Plus > 0 || x.S.Gear > 0) upped++;
            Assert.LessOrEqual(upped, GiangHo.FUND_TOP, "chỉ nhóm chăm cày được nâng");
            Assert.Less(g.GhFund, Economy.Vang(400), "quỹ đã tiêu");
            foreach (var x in g.Gh) { Assert.LessOrEqual(x.S.Plus, GiangHo.FUND_PLUS_MAX); Assert.LessOrEqual(x.S.Gear, GiangHo.FUND_GEAR_COST.Length); }
            // Đồ bot hiện thân theo phẩm chất, cường hóa đã nâng
            var c = g.AllyChar(g.Offs[0]); Assert.IsNotNull(c, "chủ sạp có nhân vật để dựng model"); Assert.IsNotNull(g.Offs[0].Look);
        }

        [Test]
        public void NhanMatChuSapThiTuTraLoi()
        {
            var g = NewGame(); g.Enter("jx100"); Run(g, 0.2);
            var name = g.Offs[0].Name; var logs = new List<string>();
            g.Chat("@" + name + " bớt chút được không"); foreach (var e in g.Events) if (e is LogEvent l) logs.Add(l.Text); g.Events.Clear();
            Assert.IsTrue(logs.Exists(t => t.Contains("ủy thác")), "chủ sạp ủy thác tự trả lời: " + string.Join(" | ", logs));
        }
    }
}
