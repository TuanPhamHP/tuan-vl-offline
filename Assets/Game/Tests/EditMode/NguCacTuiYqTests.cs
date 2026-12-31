// Túi Yếu Quyết ở Ngự Các (chủ dự án chốt 31/12/2026, Shops.NGU_CAC_YQ): mỗi hệ phái một ô, chỉ bậc Thường, 5 linh thạch hoặc 30 linh thạch
// khóa một túi; túi mua bằng linh thạch khóa là túi khóa, mở ra yếu quyết khóa.
using System.Linq;
using LacKiem.Bot;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class NguCacTuiYqTests
    {
        static ShopGood Good(string shop, string id) => Shops.Of(shop).Goods.FirstOrDefault(x => x.Id == id);
        /// <summary>Tổng số yếu quyết JX2 trong hành trang, phần khóa (k_jue_…) hay phần thường</summary>
        static double JueCount(Char c, bool locked)
        {
            double n = 0;
            foreach (var k in c.Mats.Keys())
            {
                bool lk = k.StartsWith(Shops.LOCK); if (lk != locked) continue;
                if (Jx2Books.JueOfKey(lk ? k.Substring(Shops.LOCK.Length) : k) > 0) n += c.Mats[k];
            }
            return n;
        }

        [Test]
        public void MoiHePhaiMotOTuiThuong()
        {
            int n = 0;
            foreach (var sect in Skills.JOINABLE)
                foreach (var br in Skills.BranchesOf(sect))
                {
                    n++; string id = Pouches.LockedId(Pouches.YQ, br.Id, 0);
                    Assert.AreEqual(5, Good(Shops.NGU_CAC, id)?.Price, id + ": giá Ngự Các");
                    Assert.AreEqual(30, Good(Shops.NGU_CAC_KHOA, id)?.Price, id + ": giá Ngự Các khóa");
                    Assert.AreEqual("Cửu Huyền", Shops.NguCacTab(id), id);
                    StringAssert.Contains(Skills.SECTS[sect].Name + " " + br.Name, ItemLooks.Goods(id).Kind, id + ": ô ghi hệ phái");
                    // Chỉ bán bậc Thường, không bán túi Mật Tịch
                    for (int q = 1; q < 5; q++) Assert.IsNull(Good(Shops.NGU_CAC, Pouches.LockedId(Pouches.YQ, br.Id, q)), id + " bậc " + q);
                    Assert.IsNull(Good(Shops.NGU_CAC, Pouches.LockedId(Pouches.MT, br.Id, 0)), id + ": túi Mật Tịch");
                }
            Assert.AreEqual(n, Shops.NGU_CAC_YQ.Length, "mỗi hệ phái đúng một ô");
            Assert.Greater(n, 5);
        }

        [Test]
        public void MuaBangLinhThachKhoaMoRaYeuQuyetKhoa()
        {
            if (!Jx2Books.LoadDefault()) Assert.Ignore("chưa có Jx2Data/books.tsv, jue.tsv (chạy Tools/Jx2Gen/gen_books.py)");
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot(), "tho"); var g = new Game(c, 9);
            var br = Skills.BranchesOf("vodang")[0]; string id = Pouches.LockedId(Pouches.YQ, br.Id, 0);
            c.LsT = 100; c.LsK = 100;
            Assert.IsTrue(g.BuyGoods(Shops.NGU_CAC_KHOA, id, 2)); Assert.AreEqual(40, c.LsK);
            Assert.IsTrue(g.BuyGoods(Shops.NGU_CAC, id, 1)); Assert.AreEqual(95, c.LsT);
            Assert.AreEqual(2, g.GoodsHave(id, true)); Assert.AreEqual(1, g.GoodsHave(id, false)); Assert.AreEqual(3, g.PouchHave(id));
            // Một ô hành trang, không đếm hai lần (Shops.HELD và Pouches.Owned)
            Assert.AreEqual(1, Chars.BagGoods(c).Count(x => x == id)); Assert.AreEqual(1, Chars.BagGoods(c).Count(Pouches.IsPouch));
            // Túi khóa mở trước, ra yếu quyết khóa của hệ phái ghi trên túi; hết túi khóa thì túi thường ra yếu quyết thường
            for (int i = 0; i < 3; i++)
            {
                double lk0 = JueCount(c, true), fr0 = JueCount(c, false);
                string got = g.OpenPouch(id); Assert.IsNotNull(got, "lần " + i);
                var j = Jx2Books.Jue(Jx2Books.JueOfKey(got)); Assert.IsTrue(j != null && j.Branch == br.Id, got);
                Assert.AreEqual(i < 2 ? 1 : 0, JueCount(c, true) - lk0, "lần " + i + ": yếu quyết khóa");
                Assert.AreEqual(i < 2 ? 0 : 1, JueCount(c, false) - fr0, "lần " + i + ": yếu quyết thường");
                Assert.AreEqual(i < 2 ? 1 - i : 0, g.GoodsHave(id, true), "lần " + i + ": túi khóa mở trước");
            }
            Assert.AreEqual(0, g.PouchHave(id)); Assert.IsNotNull(g.OpenPouchWhy(id));
        }
    }
}
