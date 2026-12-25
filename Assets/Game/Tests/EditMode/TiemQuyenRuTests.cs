// Tiệm quyến rũ (equip_shop 3080, docs/thiet-ke/thoi-trang.md mục 15, vòng T5): bảng theo server, điểm dùng được cộng theo phần Mị lực tăng
// thêm và không cộng hai lần, mốc tổng Mị lực, hộp ngoại trang mở ra món vĩnh viễn theo dáng, thú cưỡi vĩnh viễn, trang sức còn khóa.
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class TiemQuyenRuTests
    {
        [Test]
        public void BangTheoServer()
        {
            Assert.AreEqual(38, TiemQuyenRu.WARES.Length);
            var hh = TiemQuyenRu.WARES.First(w => w.Id == 35029);
            Assert.AreEqual(("2,1,31127", 0.0, 500.0), (hh.Jx, hh.Limit, hh.Cost), "Hộp Nón Hoán Hùng: không mốc, 500 điểm");
            var ld = TiemQuyenRu.WARES.First(w => w.Id == 35045);
            Assert.AreEqual((95000.0, 40000.0), (ld.Limit, ld.Cost), "Lạc Đà Trắng: mốc 95.000, 40.000 điểm");
            Assert.AreEqual(TiemQuyenRu.K_MOUNT, TiemQuyenRu.Kind(ld.Jx)); Assert.AreEqual("ma148", TiemQuyenRu.MountOf(ld.Jx));
            Assert.AreEqual(TiemQuyenRu.K_ORN, TiemQuyenRu.Kind("0,119,17")); Assert.AreEqual(TiemQuyenRu.K_ORN, TiemQuyenRu.Kind("2,1,31545"));
            Assert.AreEqual(14, TiemQuyenRu.BOXES.Length, "ba hộp, dáng 1 và 3");
        }

        [Test]
        public void DiemDungDuocVaDoiHang()
        {
            if (!Jx2Items.LoadDefault() || Jx2Items.Get("108_622") == null) Assert.Ignore("chưa có Jx2Data sinh từ đợt 2");
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 1); c.Lvl = 20; g.Refresh();
            int hh = System.Array.FindIndex(TiemQuyenRu.WARES, w => w.Id == 35029), td = System.Array.FindIndex(TiemQuyenRu.WARES, w => w.Id == 35030);
            Assert.AreEqual(0, g.TqrUsable); Assert.IsNotNull(g.TqrWhy(hh), "chưa có điểm");
            // Lưu đủ món vào tủ cho tổng Mị lực 6.000 trở lên: điểm dùng được bằng tổng
            double s = 0; foreach (var x in ThoiTrang.COATS) if (x.Body == 1 && x.Charm > 0 && s < 6000) { c.Mats[ThoiTrang.KeyCoat(x.Idx)] = 1; s += x.Charm; }
            double total = ThoiTrang.Charm(c); Assert.GreaterOrEqual(total, 6000); Assert.AreEqual(total, g.TqrUsable);
            Assert.IsTrue(g.TqrBuy(hh), g.TqrWhy(hh));
            Assert.AreEqual(total - 500, g.TqrUsable, 1e-6, "trừ 500, không trừ Mị lực");
            Assert.AreEqual(total, ThoiTrang.Charm(c));
            var mu = c.Bag.Last(ThoiTrang.Is); Assert.AreEqual("108_622", mu.T); Assert.IsNull(mu.Exp, "món trong hộp vĩnh viễn");
            // Hộp Tử Dạ Trang: mốc 5.000, 4.500 điểm, ra ba món dáng 1
            int n0 = c.Bag.Count(ThoiTrang.Is);
            Assert.IsTrue(g.TqrBuy(td), g.TqrWhy(td));
            Assert.AreEqual(n0 + 3, c.Bag.Count(ThoiTrang.Is));
            // Mị lực tăng thêm mới thành điểm, phần đã cộng không cộng lại
            double u = g.TqrUsable; var y = ThoiTrang.COATS.First(x => x.Body == 1 && x.Charm > 0 && c.Mats[ThoiTrang.KeyCoat(x.Idx)] < 1);
            c.Mats[ThoiTrang.KeyCoat(y.Idx)] = 1;
            Assert.AreEqual(u + y.Charm, g.TqrUsable, 1e-6);
            // Trang sức chưa có: khóa
            int ts = System.Array.FindIndex(TiemQuyenRu.WARES, w => TiemQuyenRu.Kind(w.Jx) == TiemQuyenRu.K_ORN && TiemQuyenRu.Fits(w, c));
            StringAssert.Contains("Trang sức", g.TqrWhy(ts));
        }
    }
}
