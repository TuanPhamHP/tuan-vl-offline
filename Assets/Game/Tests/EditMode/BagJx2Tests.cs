// Hành trang theo JX2 (chủ dự án 23/12/2026; thêm hai trang 02/01/2027): 120 ô có sẵn, 150 khi dùng món mở rộng; dược phẩm, món hàng chiếm ô; tự động sắp xếp
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class BagJx2Tests
    {
        static Game New(out Char c)
        {
            c = Chars.SimChar("Thử", BotConfig.DefaultBot());
            foreach (var k in new[] { "hp", "mp" }) for (int t = 0; t < c.Pots[k].Count; t++) c.Pots[k][t] = 0;
            return new Game(c, 5);
        }

        [Test]
        public void SucChua120Va150()
        {
            var g = New(out var c);
            Assert.AreEqual(120, Chars.BagCap(c));
            Assert.AreEqual(0, Chars.StackCells(c));
            c.Mats[Shops.BAG_EXT_ITEM] = 2;
            Assert.IsNull(g.UseGoodsWhy(Shops.BAG_EXT_ITEM));
            Assert.IsTrue(g.UseGoods(Shops.BAG_EXT_ITEM));
            Assert.AreEqual(150, Chars.BagCap(c));
            Assert.IsNotNull(g.UseGoodsWhy(Shops.BAG_EXT_ITEM), "đã mở trang mở rộng thứ hai thì không dùng thêm được");
            Assert.AreEqual(1, c.Mats[Shops.BAG_EXT_ITEM], "dùng một món");
        }

        [Test]
        public void DuocPhamMonHangChiemO()
        {
            var g = New(out var c);
            c.Pots["hp"][0] = 5; c.Pots["hp"][2] = 1; c.Pots["mp"][1] = 3;
            Assert.AreEqual(3, Chars.StackCells(c), "mỗi loại mỗi phẩm cấp một ô");
            c.Mats[Economy.PILL] = 4; c.Mats[Shops.LOCK + Economy.PILL] = 2;
            Assert.AreEqual(4, Chars.StackCells(c), "món tự do và món khóa cùng loại chung một ô");
            int j = 131; c.Mats[Jx2Books.JueKey(j)] = 1; c.Mats[Shops.LOCK + Jx2Books.JueKey(j)] = 1;
            Assert.AreEqual(5, Chars.StackCells(c), "yếu quyết tự do và khóa chung một ô");
            Assert.AreEqual(Pouches.Owned(c.Mats).Count + 4, Chars.StackCells(c), "đếm khớp với danh sách ô của Túi đồ");
            // Đầy ô thì không nhận thêm trang bị
            while (!Chars.BagFull(c)) c.Bag.Add(new Item { Id = c.NextId++, Slot = "ring", Lvl = 1, Q = 0 });
            Assert.AreEqual(115, c.Bag.Count, "120 ô trừ 5 ô dược phẩm, món hàng");
            Assert.AreEqual(0, Chars.BagFree(c));
            var w = c.Equip["weapon"]; if (w != null) { g.Unequip("weapon"); Assert.AreSame(w, c.Equip["weapon"], "túi đầy thì không tháo đồ được"); }
        }

        [Test]
        public void TuDongSapXep()
        {
            var g = New(out var c); c.Bag.Clear();
            c.Bag.Add(new Item { Id = 1, Slot = "ring", Lvl = 10, Q = 1 });
            c.Bag.Add(new Item { Id = 2, Slot = "weapon", Lvl = 5, Q = 0 });
            c.Bag.Add(new Item { Id = 3, Slot = "weapon", Lvl = 5, Q = 2 });
            c.Bag.Add(new Item { Id = 4, Slot = "helm", Lvl = 30, Q = 0 });
            g.SortBag();
            CollectionAssert.AreEqual(new double[] { 3, 2, 4, 1 }, c.Bag.ConvertAll(i => i.Id), "ô trang bị trước, phẩm chất cao trước");
        }
    }
}
