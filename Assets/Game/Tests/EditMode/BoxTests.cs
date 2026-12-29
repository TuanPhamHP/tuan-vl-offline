// Rương ở Thủ khố (Data/BoxRules, Sim/Game.Box.cs; save bản 18, 27): gửi, rút đồ, vật phẩm xếp chồng (giữ khóa), bình thuốc và tiền,
// rương đầy thì từ chối, trần tiền theo cấp, mở trang bằng lệnh bài, lưu và nạp lại, migrate từ bản 17 và bản 26.
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Save;
using LacKiem.Sim;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class BoxTests
    {
        const double NOW = 1767229200000;

        /// <summary>Nhân vật cấp 30 đứng cạnh Thủ khố phía bắc Tuyền Châu (NPC jx100_08)</summary>
        static Game CanhThuKho()
        {
            var c = Chars.SimChar("Rương", BotConfig.DefaultBot()); var g = new Game(c, 3); Assert.IsTrue(g.TestBoost("vodang", "daogia"));
            var n = World.Npc("jx100_08"); Assert.AreEqual("box", n.Role, "Thủ khố phải có vai box");
            g.Enter(n.Map, new Pt(n.X, n.Y)); g.Player.X = n.X; g.Player.Y = n.Y + 1; g.Events.Clear();
            return g;
        }

        [Test]
        public void GuiRutDoVaTien()
        {
            var g = CanhThuKho(); var c = g.C;
            Assert.AreEqual(BoxRules.PAGES0, c.BoxPages); Assert.AreEqual(70, g.BoxCap);
            Assert.IsNull(g.BoxWhy());
            var it = c.Bag.First(); int bag = c.Bag.Count;
            Assert.IsTrue(g.BoxPut(it)); Assert.AreEqual(bag - 1, c.Bag.Count); Assert.AreSame(it, c.Box.Single());
            Assert.IsTrue(g.BoxTake(it)); Assert.AreEqual(0, c.Box.Count); Assert.IsTrue(c.Bag.Contains(it));
            // Tiền: trần 100 lượng ở cấp 1 cộng 50 lượng mỗi cấp (1 lượng = 1 Bạc)
            double cap = (100 + 50 * (c.Lvl - 1)) * Economy.DONG_PER_BAC; Assert.AreEqual(cap, BoxRules.MoneyCap(c.Lvl));
            c.Money = cap + 5000;
            Assert.AreEqual(cap, g.BoxPutMoney(double.MaxValue), "gửi quá trần thì chỉ gửi tới trần");
            Assert.AreEqual(5000, c.Money); Assert.AreEqual(0, g.BoxPutMoney(10));
            Assert.AreEqual(1000, g.BoxTakeMoney(1000)); Assert.AreEqual(6000, c.Money); Assert.AreEqual(cap - 1000, c.BoxMoney);
            // Đứng xa Thủ khố thì không gửi, rút được
            g.Player.X += 30; Assert.IsNotNull(g.BoxWhy()); Assert.IsFalse(g.BoxPut(c.Bag.First())); Assert.AreEqual(0, g.BoxTakeMoney(1));
        }

        [Test]
        public void MoTrangBangLenhBai()
        {
            var g = CanhThuKho(); var c = g.C;
            Assert.IsNotNull(g.BoxExpandWhy(), "chưa có lệnh bài mà mở được trang");
            c.Mats[Shops.MatKey(BoxRules.KEY, true)] = 2; c.Mats[Shops.MatKey(BoxRules.KEY, false)] = 100;
            for (int n = 3; n <= 10; n++)
            {
                double before = g.BoxKeys, need = BoxRules.PageCost(n);
                Assert.IsTrue(g.BoxExpand(), "trang " + n); Assert.AreEqual(n, c.BoxPages); Assert.AreEqual(before - need, g.BoxKeys);
            }
            Assert.AreEqual(1 + 1 + 1 + 1 + 3 + 10 + 20 + 50, 102 - g.BoxKeys, "trang 3–5 mỗi trang 1, trang 6–10 là 1, 3, 10, 20, 50");
            Assert.AreEqual(0, c.Mats[Shops.MatKey(BoxRules.KEY, true)], "tiêu lệnh bài khóa trước");
            Assert.AreEqual(350, g.BoxCap); Assert.IsFalse(g.BoxExpand(), "quá 10 trang");
        }

        [Test]
        public void LuuNapVaMigrate()
        {
            var g = CanhThuKho(); var c = g.C;
            var it = c.Bag.First(); Assert.IsTrue(g.BoxPut(it)); c.BoxMoney = 12345; c.BoxPages = 4;
            var r = SaveFile.Parse(Json.Stringify(c), NOW);
            Assert.IsNotNull(r); Assert.AreEqual(1, r.Box.Count); Assert.AreEqual(it.Id, r.Box[0].Id); Assert.AreEqual(12345, r.BoxMoney); Assert.AreEqual(4, r.BoxPages);
            // Save bản 17 chưa có rương: rương rỗng, 2 trang, chưa gửi tiền
            var j = JObject.Parse(Json.Stringify(c)); j["v"] = 17.0; j.Remove("box"); j.Remove("boxPages"); j.Remove("boxMoney");
            var m = SaveFile.Parse(j.ToString(), NOW);
            Assert.IsNotNull(m); Assert.AreEqual(Chars.SAVE_V, m.V); Assert.AreEqual(0, m.Box.Count); Assert.AreEqual(BoxRules.PAGES0, m.BoxPages); Assert.AreEqual(0, m.BoxMoney);
            // Dữ liệu dị dạng: số trang ngoài khoảng kẹp lại, tiền âm về 0
            j["v"] = 18.0; j["box"] = "x"; j["boxPages"] = 99; j["boxMoney"] = -5;
            var d = SaveFile.Parse(j.ToString(), NOW);
            Assert.IsNotNull(d); Assert.AreEqual(0, d.Box.Count); Assert.AreEqual(BoxRules.PAGES_MAX, d.BoxPages); Assert.AreEqual(0, d.BoxMoney);
        }

        [Test]
        public void GuiRutVatPhamXepChongGiuKhoa()
        {
            var g = CanhThuKho(); var c = g.C; string id = BoxRules.KEY;
            string lk = Shops.MatKey(id, true), fk = Shops.MatKey(id, false);
            c.Mats[lk] = 3; c.Mats[fk] = 5;
            Assert.IsTrue(Chars.BagGoods(c).Contains(id), "món phải hiện ở hành trang");
            int used = g.BoxUsed;
            Assert.AreEqual(2, g.BoxPutGoods(id, true, 2), "gửi 2 món phần khóa");
            Assert.AreEqual(1, c.Mats[lk]); Assert.AreEqual(5, c.Mats[fk], "phần tự do không đổi");
            Assert.AreEqual(2, c.BoxMats[lk], "rương giữ đúng khóa c.Mats của phần khóa"); Assert.AreEqual(0, c.BoxMats[fk]);
            Assert.AreEqual(used + 1, g.BoxUsed, "một khóa vật phẩm là một ô");
            Assert.AreEqual(5, g.BoxPutGoods(id, false, double.MaxValue), "cả chồng phần tự do");
            Assert.AreEqual(0, c.Mats[fk]); Assert.AreEqual(5, c.BoxMats[fk]); Assert.AreEqual(used + 2, g.BoxUsed, "phần khóa và phần tự do là hai ô");
            var cells = g.BoxCells().Where(s => s.Key != null).ToList();
            Assert.AreEqual(2, cells.Count);
            Assert.IsTrue(cells.Any(s => s.Goods == id && s.Locked && s.N == 2 && s.Key == lk));
            Assert.IsTrue(cells.Any(s => s.Goods == id && !s.Locked && s.N == 5 && s.Key == fk));
            // Rút một phần rồi rút hết: về đúng phần khóa, ô rương biến mất khi hết
            Assert.AreEqual(1, g.BoxTakeGoods(lk, 1)); Assert.AreEqual(2, c.Mats[lk]); Assert.AreEqual(1, c.BoxMats[lk]);
            Assert.AreEqual(1, g.BoxTakeGoods(lk, 99)); Assert.AreEqual(3, c.Mats[lk]); Assert.IsFalse(c.BoxMats.Has(lk));
            Assert.AreEqual(5, g.BoxTakeGoods(fk, double.MaxValue)); Assert.AreEqual(5, c.Mats[fk]); Assert.AreEqual(used, g.BoxUsed);
            // Khóa cũ ở MAT_ALIAS: rương giữ khóa cũ, đọc ngược ra id món
            c.Mats["loiLuanHoi"] = 2;
            Assert.AreEqual(2, g.BoxPutGoods("loi_luan_hoi", false, 2)); Assert.AreEqual(2, c.BoxMats["loiLuanHoi"]);
            Assert.AreEqual("loi_luan_hoi", Shops.GoodsOfKey("loiLuanHoi", out bool al)); Assert.IsFalse(al);
            // Cờ lưu trong Mats không phải món hành trang: không gửi được
            c.Mats[Chars.K_BAG_EXT] = 1; Assert.AreEqual(0, g.BoxPutGoods(Chars.K_BAG_EXT, false, 1)); Assert.AreEqual(1, c.Mats[Chars.K_BAG_EXT]);
            // Đứng xa Thủ khố thì không gửi, rút được
            g.Player.X += 30; Assert.AreEqual(0, g.BoxPutGoods(id, true, 1)); Assert.AreEqual(0, g.BoxTakeGoods("loiLuanHoi", 1));
        }

        [Test]
        public void GuiRutBinhThuocTheoChong()
        {
            var g = CanhThuKho(); var c = g.C;
            c.Pots["hp"][0] = 1500; c.Pots["mp"][2] = 0; int used = g.BoxUsed;
            Assert.AreEqual(1500, g.BoxPutPot("hp", 0, double.MaxValue));
            Assert.AreEqual(0, c.Pots["hp"][0]); Assert.AreEqual(1500, c.BoxPots["hp"][0]);
            Assert.AreEqual(used + 2, g.BoxUsed, "1.500 bình là hai chồng 999 và 501");
            var pots = g.BoxCells().Where(s => s.PotK == "hp" && s.PotT == 0).Select(s => s.N).ToList();
            CollectionAssert.AreEqual(new[] { 999.0, 501.0 }, pots);
            Assert.AreEqual(600, g.BoxTakePot("hp", 0, 600)); Assert.AreEqual(600, c.Pots["hp"][0]); Assert.AreEqual(900, c.BoxPots["hp"][0]);
            Assert.AreEqual(used + 1, g.BoxUsed);
            Assert.AreEqual(0, g.BoxPutPot("mp", 2, 5), "không có bình thì không gửi"); Assert.AreEqual(0, g.BoxPutPot("xx", 0, 5));
            Assert.AreEqual(900, g.BoxTakePot("hp", 0, double.MaxValue)); Assert.AreEqual(1500, c.Pots["hp"][0]); Assert.AreEqual(used, g.BoxUsed);
        }

        [Test]
        public void DayRuongThiTuChoi()
        {
            var g = CanhThuKho(); var c = g.C; string id = BoxRules.KEY, fk = Shops.MatKey(id, false);
            c.Mats[fk] = 10; c.Pots["hp"][1] = 2000; var it = c.Bag.First();
            // Còn đúng một ô: gửi 5 bình (một chồng mới) rồi rương đầy
            for (int i = 0; g.BoxUsed < g.BoxCap - 1; i++) c.BoxMats["gia_" + i] = 1;
            Assert.AreEqual(5, g.BoxPutPot("hp", 1, 5)); Assert.AreEqual(g.BoxCap, g.BoxUsed);
            Assert.IsFalse(g.BoxPut(it), "rương đầy thì không gửi trang bị");
            Assert.AreEqual(0, g.BoxPutGoods(id, false, 1), "rương đầy thì không gửi món chưa có trong rương");
            Assert.AreEqual(994, g.BoxPutPot("hp", 1, double.MaxValue), "rương đầy chỉ xếp thêm vào chồng đang dở");
            Assert.AreEqual(999, c.BoxPots["hp"][1]); Assert.AreEqual(2000 - 999, c.Pots["hp"][1]);
            Assert.AreEqual(0, g.BoxPutPot("hp", 1, 1));
            // Món đã có ô trong rương thì vẫn gửi thêm được
            c.BoxMats.Delete("gia_0"); Assert.AreEqual(3, g.BoxPutGoods(id, false, 3)); Assert.AreEqual(g.BoxCap, g.BoxUsed);
            Assert.AreEqual(2, g.BoxPutGoods(id, false, 2), "cùng khóa thì chồng vào ô cũ"); Assert.AreEqual(5, c.BoxMats[fk]);
            // Hành trang đầy: rút món chưa có trong hành trang bị từ chối, món đang có thì rút được
            while (!Chars.BagFull(c)) c.Bag.Add(Json.DeepClone(it));
            Assert.AreEqual(2, g.BoxTakeGoods(fk, 2), "món còn trong hành trang không cần ô mới"); Assert.AreEqual(3, c.BoxMats[fk]);
            // Bỏ món và bình khỏi hành trang rồi lấp đầy lại: rút món, bình chưa có trong hành trang bị từ chối
            c.Mats.Delete(fk); c.Pots["hp"][1] = 0;
            while (!Chars.BagFull(c)) c.Bag.Add(Json.DeepClone(it));
            Assert.AreEqual(0, g.BoxTakeGoods(fk, 1), "hành trang đầy, món chưa có thì không rút được"); Assert.AreEqual(3, c.BoxMats[fk]);
            Assert.AreEqual(0, g.BoxTakePot("hp", 1, 1), "hành trang đầy, bình chưa có thì không rút được"); Assert.AreEqual(999, c.BoxPots["hp"][1]);
        }

        [Test]
        public void LuuNapRuongBan27VaSaveCu()
        {
            var g = CanhThuKho(); var c = g.C; string lk = Shops.MatKey(BoxRules.KEY, true);
            c.Mats[lk] = 4; c.Pots["mp"][3] = 7;
            var it = c.Bag.First(); Assert.IsTrue(g.BoxPut(it));
            Assert.AreEqual(4, g.BoxPutGoods(BoxRules.KEY, true, 4)); Assert.AreEqual(7, g.BoxPutPot("mp", 3, 7)); c.BoxMoney = 999;
            var r = SaveFile.Parse(Json.Stringify(c), NOW);
            Assert.IsNotNull(r); Assert.AreEqual(1, r.Box.Count); Assert.AreEqual(4, r.BoxMats[lk]); Assert.AreEqual(7, r.BoxPots["mp"][3]); Assert.AreEqual(0, r.Mats[lk]);
            // Save bản 26: rương chỉ có trang bị; nạp lên bản 27 giữ nguyên trang bị, tiền gửi, số trang, hai phần mới rỗng
            var j = JObject.Parse(Json.Stringify(c)); j["v"] = 26.0; j.Remove("boxMats"); j.Remove("boxPots"); j["boxPages"] = 3.0;
            var m = SaveFile.Parse(j.ToString(), NOW);
            Assert.IsNotNull(m); Assert.AreEqual(Chars.SAVE_V, m.V); Assert.AreEqual(1, m.Box.Count); Assert.AreEqual(it.Id, m.Box[0].Id);
            Assert.AreEqual(3, m.BoxPages); Assert.AreEqual(999, m.BoxMoney); Assert.AreEqual(0, m.BoxMats.Count);
            Assert.AreEqual(Economy.POT_TIERS, m.BoxPots["hp"].Count); Assert.IsTrue(m.BoxPots["hp"].All(x => x == 0) && m.BoxPots["mp"].All(x => x == 0));
            var g2 = new Game(m, 3); Assert.AreEqual(1, g2.BoxUsed);
            // Dữ liệu dị dạng: dòng không phải số, âm hay NaN bị bỏ; hàng bình thiếu thì đủ phẩm cấp, số âm về 0
            j["v"] = 27.0; j["boxMats"] = JObject.Parse("{\"a\":2,\"b\":\"x\",\"c\":-1}"); j["boxPots"] = JObject.Parse("{\"hp\":[3,-2],\"mp\":\"y\"}");
            var d = SaveFile.Parse(j.ToString(), NOW);
            Assert.IsNotNull(d); Assert.AreEqual(1, d.BoxMats.Count); Assert.AreEqual(2, d.BoxMats["a"]);
            Assert.AreEqual(3, d.BoxPots["hp"][0]); Assert.AreEqual(0, d.BoxPots["hp"][1]); Assert.AreEqual(Economy.POT_TIERS, d.BoxPots["mp"].Count);
        }
    }
}
