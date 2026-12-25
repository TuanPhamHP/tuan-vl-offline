// Văn Sức vòng F2 (docs/thiet-ke/van-suc.md mục 4, 11): tách Văn Sức cấp 1, 2 theo bảng tách trang bị của server (equip_recycle.txt nhóm
// "Hoa văn", equip_recycle_enhance.txt), ở Chủ tiệm vũ khí như mục "Trang bị tách" của server; món mất, nhận Lưu Kim, Thiên Văn Thạch khóa.
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class VanSucRecycleTests
    {
        static Game NewGame()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot());
            var g = new Game(c, 1); Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = 90; c.Bag.Clear(); g.Refresh(); return g;
        }
        /// <summary>Đứng cạnh Chủ tiệm vũ khí (vai thợ rèn) của Đại Lý phủ</summary>
        static void Stand(Game g)
        {
            var n = World.NpcOfRole(VanSuc.NPC_MAP, VanSuc.RECYCLE_ROLE); Assert.IsNotNull(n, "Đại Lý phủ có thợ rèn");
            g.Enter(n.Map, new Pt(n.X, n.Y)); g.Player.X = n.X; g.Player.Y = n.Y + 1; g.Events.Clear();
            Assert.IsTrue(g.Near(VanSuc.RECYCLE_ROLE));
        }
        static Item Add(Char c, string id, double q = 0, double plus = 0)
        {
            var p = VanSuc.Piece(id); Assert.IsNotNull(p, id);
            var it = VanSuc.MakeWith(p, q, c.NextId++, 1, 1, 1); it.Plus = plus; c.Bag.Add(it); return it;
        }
        static double Have(Game g, string id, bool locked) => g.GoodsHave(id, locked);

        [Test]
        public void BangTachTheoServer()
        {
            // equip_recycle.txt nhóm 11 "Hoa văn": detail 113;117, particular 11;20, không tiền, không tiêu hao, NeedCfm 1, EnhanceType 2
            Assert.AreEqual(113, VanSuc.RECYCLE.DetailLo); Assert.AreEqual(117, VanSuc.RECYCLE.DetailHi);
            Assert.AreEqual(11, VanSuc.RECYCLE.PLo); Assert.AreEqual(20, VanSuc.RECYCLE.PHi); Assert.IsTrue(VanSuc.RECYCLE.Confirm);
            // equip_recycle_enhance.txt EnhanceType 2: Lưu Kim và Thiên Văn Thạch theo +0…+15
            CollectionAssert.AreEqual(new[] { 0, 1, 1, 1, 2, 3, 4, 6, 9, 10, 20, 30, 40, 50, 65, 95 }, VanSuc.RECYCLE_BACK.Select(b => b.LuuKim));
            CollectionAssert.AreEqual(new[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 10, 20, 50 }, VanSuc.RECYCLE_BACK.Select(b => b.ThienVan));
            for (int i = 0; i < 16; i++) Assert.AreEqual(i, VanSuc.RECYCLE_BACK[i].Plus);
            Assert.AreEqual(95, VanSuc.RecycleBack(20).LuuKim, "kẹp ở +15"); Assert.AreEqual(0, VanSuc.RecycleBack(-3).LuuKim);
            // Cấp món 1, 2 mọi phẩm chất, mọi ô; cấp 3 trở lên không tách được
            var c = NewGame().C;
            foreach (var p in VanSuc.PIECES)
                for (int q = 0; q < 4; q++)
                {
                    var it = VanSuc.MakeWith(p, q, c.NextId++, 1, 1, 1);
                    Assert.AreEqual(p.Lvl <= 2, VanSuc.RecycleOk(it), p.Id + " phẩm " + q);
                }
            Assert.IsFalse(VanSuc.RecycleOk(null)); Assert.IsFalse(VanSuc.RecycleOk(Items.MakeItem(new Rng(1), c.NextId++, c.Sect, 10, 0, "helm")));
        }

        [Test]
        public void TachMatMonNhanNguyenLieuKhoa()
        {
            var g = NewGame(); var c = g.C;
            var a = Add(c, "113_17", 2, 13); var b = Add(c, "116_12", 0, 4); var z = Add(c, "115_19", 3, 0);
            StringAssert.Contains("Chủ tiệm vũ khí", g.VsRecycleWhy(a)); Assert.IsFalse(g.VsRecycle(a)); Assert.IsTrue(c.Bag.Contains(a), "đứng xa không tách");
            Stand(g);
            // +13: 50 Lưu Kim và 10 Thiên Văn Thạch, đều khóa; món mất
            double rev = g.Rev; Assert.IsNull(g.VsRecycleWhy(a)); Assert.IsTrue(g.VsRecycle(a));
            Assert.IsFalse(c.Bag.Contains(a)); Assert.AreEqual(50, Have(g, VanSuc.LUU_KIM, true)); Assert.AreEqual(10, Have(g, VanSuc.THIEN_VAN, true));
            Assert.AreEqual(0, Have(g, VanSuc.LUU_KIM, false)); Assert.Greater(g.Rev, rev);
            Assert.IsTrue(g.Events.Exists(e => e is LogEvent l && l.Text.Contains("đã bị tách") && l.Text.Contains("50")));
            // +4: 2 Lưu Kim cộng dồn
            Assert.IsTrue(g.VsRecycle(b)); Assert.AreEqual(52, Have(g, VanSuc.LUU_KIM, true)); Assert.AreEqual(10, Have(g, VanSuc.THIEN_VAN, true));
            // +0: tách được nhưng không nhận gì
            Assert.IsNull(g.VsRecycleWhy(z)); Assert.IsTrue(g.VsRecycle(z)); Assert.IsFalse(c.Bag.Contains(z));
            Assert.AreEqual(52, Have(g, VanSuc.LUU_KIM, true)); Assert.AreEqual(10, Have(g, VanSuc.THIEN_VAN, true));
            Assert.IsTrue(g.Events.Exists(e => e is LogEvent l && l.Text.Contains("không nhận được gì")));
        }

        [Test]
        public void KhongTachMonDangMacHayCap3()
        {
            var g = NewGame(); var c = g.C; Stand(g);
            var worn = Add(c, "113_16", 3, 5); g.Equip(worn); Assert.AreSame(worn, c.Equip[VanSuc.AO]);
            StringAssert.Contains("đang mặc", g.VsRecycleWhy(worn)); Assert.IsFalse(g.VsRecycle(worn)); Assert.AreSame(worn, c.Equip[VanSuc.AO]);
            var hi = Add(c, "113_21", 3, 10);
            StringAssert.Contains("không thể bị tách", g.VsRecycleWhy(hi)); Assert.IsFalse(g.VsRecycle(hi)); Assert.IsTrue(c.Bag.Contains(hi));
            var helm = Items.MakeItem(new Rng(1), c.NextId++, c.Sect, 10, 0, "helm"); c.Bag.Add(helm);
            StringAssert.Contains("Chỉ tách được Văn Sức", g.VsRecycleWhy(helm));
            var gone = VanSuc.MakeWith(VanSuc.Piece("113_11"), 0, c.NextId++, 1, 1, 1);
            StringAssert.Contains("không ở trong hành trang", g.VsRecycleWhy(gone));
            Assert.AreEqual(0, g.VsHave(VanSuc.LUU_KIM), "không tách thì không nhận gì");
        }

        [Test]
        public void TuiDayThieuOChoNguyenLieu()
        {
            var g = NewGame(); var c = g.C; Stand(g);
            var it = Add(c, "114_17", 1, 15);
            // Lấp túi bằng đồ thường tới khi chỉ còn ô của chính món: tách ra hai loại món hàng mới cần 2 ô, chỉ có 1
            while (Chars.BagFree(c) > 0) c.Bag.Add(Items.MakeItem(new Rng(c.Bag.Count + 3), c.NextId++, c.Sect, 10, 0, "helm"));
            StringAssert.Contains("cần 2 ô trống", g.VsRecycleWhy(it));
            // Đã có Lưu Kim thì chỉ cần thêm một ô cho Thiên Văn Thạch, đủ nhờ ô của món
            var k = Shops.MatKey(VanSuc.LUU_KIM, false); c.Bag.RemoveAt(c.Bag.Count - 1); c.Mats[k] = c.Mats[k] + 1;
            Assert.AreEqual(0, Chars.BagFree(c));
            Assert.IsNull(g.VsRecycleWhy(it)); Assert.IsTrue(g.VsRecycle(it));
            Assert.AreEqual(95, g.GoodsHave(VanSuc.LUU_KIM, true)); Assert.AreEqual(50, g.GoodsHave(VanSuc.THIEN_VAN, true));
        }
    }
}
