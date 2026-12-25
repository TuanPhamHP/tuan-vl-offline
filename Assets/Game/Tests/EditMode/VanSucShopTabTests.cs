// Văn Sức vòng F1 (docs/thiet-ke/van-suc.md mục 5, 6): thẻ Chiết Xung Xã của bảng Văn Sức đọc mức danh vọng Chiết Xung Xã như lời Hoa Thánh
// Lạc Phi (luofei_npc.lua Talk_5, mốc settings/pop/pop_level.txt) và cùng một luật khóa hàng theo danh vọng với lệnh mua (Game.BuyGoods).
// Từ vòng A14 của Kiếm Đãng Yến Vân danh vọng là danh vọng Chiết Xung Xã riêng (Game.CxxFame) và giá có Thái Nhất quyển.
using System.Collections.Generic;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class VanSucShopTabTests
    {
        [Test]
        public void MucDanhVongTheoLoiLacPhi()
        {
            // Talk_5: dưới 2000 Sơ xuất mao lư, dưới 6000 Bộc lộ tài năng, dưới 12000 Danh tiếng thước khởi, dưới 20000 Công danh hiển hách,
            // dưới 40000 Cựu phụ thịnh danh, còn lại Vạn người ngưỡng mộ (pop_level.txt: 2000, 6000, 12000, 20000, 40000)
            CollectionAssert.AreEqual(new double[] { 0, 2000, 6000, 12000, 20000, 40000 }, VanSuc.FAME_TIERS);
            var want = new (double fame, string name, double next)[]
            {
                (0, "Sơ xuất mao lư", 2000), (1999, "Sơ xuất mao lư", 2000), (2000, "Bộc lộ tài năng", 6000), (6500, "Danh tiếng thước khởi", 12000),
                (12000, "Công danh hiển hách", 20000), (39999, "Cựu phụ thịnh danh", 40000), (40000, "Vạn người ngưỡng mộ", double.NaN),
                (-5, "Sơ xuất mao lư", 2000), (double.NaN, "Sơ xuất mao lư", 2000),
            };
            foreach (var w in want)
            {
                Assert.AreEqual(w.name, VanSuc.FameTierName(w.fame), w.fame.ToString());
                if (double.IsNaN(w.next)) Assert.IsTrue(double.IsNaN(VanSuc.FameNext(w.fame))); else Assert.AreEqual(w.next, VanSuc.FameNext(w.fame), w.fame.ToString());
            }
            // Tên mức của mốc mở hàng dùng cùng bảng tên
            Assert.AreEqual("Công danh hiển hách", VanSuc.FameName(12000)); Assert.IsNull(VanSuc.FameName(40000), "40000 không phải mốc mở khắc bản");
        }

        [Test]
        public void KhoaHangTheoDanhVongMotLuat()
        {
            var s = Shops.Of(VanSuc.SHOP);
            foreach (var d in s.Goods)
            {
                Assert.IsTrue(VanSuc.FameLocked(d.Fame - 1, d) == d.Fame > 0, d.Id + " dưới mốc");
                Assert.IsFalse(VanSuc.FameLocked(d.Fame, d), d.Id + " đúng mốc");
                Assert.AreEqual(d.Fame > 0, VanSuc.FameLocked(double.NaN, d), d.Id + " danh vọng hỏng coi là chưa tới");
            }
            Assert.IsFalse(VanSuc.FameLocked(0, null));
            // Lệnh mua dùng đúng luật đó: mỗi món chưa mở bán đều bị chặn, món đã mở bán thì mua được
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot());
            var g = new Game(c, 1); Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = 90; c.Bag.Clear(); g.Refresh();
            var n = World.Npc(VanSuc.NPC); g.Enter(n.Map, new Pt(n.X, n.Y)); g.Player.X = n.X; g.Player.Y = n.Y + 1;
            c.LsK = 1e7; c.Mats[VanSuc.DONG_QUYEN] = 10; c.Mats[VanSuc.THIET_QUYEN] = 1000;
            foreach (var sd in VanSuc.SIDE_GOODS) c.Mats[sd] = 1000; c.Mats[VanSuc.PHONG_HOA] = 1000;
            foreach (double fame in new double[] { 0, 2000, 6500, 12000, 20000 })
            {
                c.Mats[YenVan.K_FAME] = fame; Assert.AreEqual(fame, g.CxxFame);
                foreach (var d in s.Goods)
                {
                    var why = g.BuyGoodsWhy(VanSuc.SHOP, new List<KeyValuePair<string, double>> { new KeyValuePair<string, double>(d.Id, 1) });
                    if (VanSuc.FameLocked(fame, d)) StringAssert.Contains("(" + VanSuc.FameTierName(d.Fame) + ")", why, d.Id);
                    else Assert.IsNull(why, d.Id + " ở danh vọng " + fame);
                }
            }
            // Mua ở thẻ Chiết Xung Xã như ở quầy: nộp Thái Nhất quyển và phụ liệu, không tốn linh thạch khóa, món mua ra bị khóa
            c.Mats[YenVan.K_FAME] = 2000; double ls = c.LsK;
            Assert.IsTrue(g.BuyGoods(VanSuc.SHOP, "kb_lh2_ao", 2)); Assert.AreEqual(2, g.GoodsHave("kb_lh2_ao", true)); Assert.AreEqual(ls, c.LsK);
            Assert.AreEqual(1000 - 240, g.GoodsHave(VanSuc.THIET_QUYEN, false)); Assert.AreEqual(1000 - 120, g.GoodsHave(VanSuc.DH_HUYEN_THIET, false));
        }
    }
}
