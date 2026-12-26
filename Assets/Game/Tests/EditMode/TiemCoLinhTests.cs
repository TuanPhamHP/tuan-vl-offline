// Tiệm tạp hóa Cổ Linh Thạch 3001, hàng ngoại trang phái (docs/thiet-ke/thoi-trang.md mục 15, vòng T12): 18 hàng dáng 1, 3 theo server, mỗi
// món 10 Cổ Linh Thạch và 30.000 đồng JX2, hạn 720 giờ, Cổ Linh Thạch khóa trừ trước.
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class TiemCoLinhTests
    {
        [Test]
        public void DoiNgoaiTrangPhai()
        {
            Assert.AreEqual(18, TiemCoLinh.WARES.Length);
            Assert.IsTrue(TiemCoLinh.WARES.All(w => w.CoLinh == 10 && w.Money == 30000 && w.Hours == 720));
            if (!Jx2Items.LoadDefault()) Assert.Ignore("chưa có Jx2Data");
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 1); c.Lvl = 20; g.Refresh();
            int i = System.Array.FindIndex(TiemCoLinh.WARES, w => w.Body == 1);
            Assert.IsNotNull(g.TclWhy(i), "chưa có Cổ Linh Thạch");
            c.Mats[Shops.MatKey(TrangBiBo.CO_LINH, true)] = 4; c.Mats[Shops.MatKey(TrangBiBo.CO_LINH, false)] = 10; c.Money = TrangBiBo.Money(5);
            var it = g.TclBuy(i); Assert.IsNotNull(it, g.TclWhy(i));
            Assert.AreEqual(TiemCoLinh.WARES[i].T, it.T); Assert.AreEqual(c.Epoch + 720 * 3600e3, it.Exp.Value, 1);
            Assert.AreEqual(0, c.Mats[Shops.MatKey(TrangBiBo.CO_LINH, true)]); Assert.AreEqual(4, c.Mats[Shops.MatKey(TrangBiBo.CO_LINH, false)]);
            Assert.AreEqual(TrangBiBo.Money(2), c.Money, 1e-6);
        }
    }
}
