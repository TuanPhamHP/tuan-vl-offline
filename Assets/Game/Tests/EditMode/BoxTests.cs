// Rương ở Thủ khố (Data/BoxRules, Sim/Game.Box.cs; save bản 18): gửi, rút đồ và tiền, trần tiền theo cấp, mở trang bằng lệnh bài, lưu
// và nạp lại, migrate từ bản 17.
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
    }
}
