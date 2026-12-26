// Tiệm quyến rũ (equip_shop 3080, docs/thiet-ke/thoi-trang.md mục 15, vòng T5): bảng theo server, điểm dùng được cộng theo phần Mị lực tăng
// thêm và không cộng hai lần, mốc tổng Mị lực, hộp ngoại trang mở ra món vĩnh viễn theo dáng, thú cưỡi vĩnh viễn, trang sức đeo hông vĩnh
// viễn (vòng T11), túi trang sức còn khóa.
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
            Assert.AreEqual(TiemQuyenRu.K_ORN, TiemQuyenRu.Kind("0,119,17")); Assert.AreEqual(TiemQuyenRu.K_BAG, TiemQuyenRu.Kind("2,1,31545"));
            Assert.AreEqual("120_235", TiemQuyenRu.OrnOf("0,120,235")); Assert.IsNull(TiemQuyenRu.OrnOf("2,1,31545"));
            Assert.AreEqual(14, TiemQuyenRu.BOXES.Length, "ba hộp, dáng 1 và 3");
        }

        [Test]
        public void MonMoRaDeThuTrenChanDung()
        {
            // Hộp Tử Dạ Trang ra đủ ba món theo dáng; túi trang sức ra bộ trang sức cùng tên, cùng dáng (lời dẫn client other.txt)
            CollectionAssert.AreEqual(new[] { "108_825", "109_825", "110_825" }, TiemQuyenRu.Contents("2,1,31128", "Hộp Tử Dạ Trang", 1));
            CollectionAssert.AreEqual(new[] { "108_827", "109_827", "110_827" }, TiemQuyenRu.Contents("2,1,31128", "Hộp Tử Dạ Trang", 3));
            CollectionAssert.AreEqual(new[] { "119_203", "120_203", "121_203" }, TiemQuyenRu.Contents("2,1,31545", "Hoa Quy Táng", 1));
            foreach (var w in TiemQuyenRu.WARES)
                if (TiemQuyenRu.Kind(w.Jx) == TiemQuyenRu.K_BAG)
                    foreach (int body in new[] { 1, 3 }) Assert.AreEqual(3, TiemQuyenRu.Contents(w.Jx, w.Name, body).Count, w.Name + " dáng " + body + ": đủ ba ô đầu vai, lưng, chân");
            Assert.IsEmpty(TiemQuyenRu.Contents("0,105,148", "Lạc Đà Trắng", 1), "thú cưỡi không mở ra món");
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
            // Túi trang sức: khóa (server không có script mở túi)
            int bag = System.Array.FindIndex(TiemQuyenRu.WARES, w => TiemQuyenRu.Kind(w.Jx) == TiemQuyenRu.K_BAG && TiemQuyenRu.Fits(w, c));
            StringAssert.Contains("Túi trang sức", g.TqrWhy(bag));
            // Trang sức đeo hông (vòng T11): đủ mốc và điểm thì đổi được, nhận món vĩnh viễn đúng dáng vào túi
            int ts = System.Array.FindIndex(TiemQuyenRu.WARES, w => TiemQuyenRu.Kind(w.Jx) == TiemQuyenRu.K_ORN && TiemQuyenRu.Fits(w, c));
            var tw = TiemQuyenRu.WARES[ts];
            if (Jx2Items.Get(TiemQuyenRu.OrnOf(tw.Jx)) == null) Assert.Ignore("Jx2Data chưa có mẫu trang sức");
            StringAssert.Contains("Mị lực", g.TqrWhy(ts), "chưa đủ mốc tổng Mị lực");
            foreach (var x in ThoiTrang.COATS) if (x.Body == 1 && x.Charm > 0) c.Mats[ThoiTrang.KeyCoat(x.Idx)] = 1;
            foreach (var x in TrangSuc.ORNS) if (x.Body == 1 && x.Charm > 0 && ThoiTrang.Charm(c) < tw.Limit) c.Mats[TrangSuc.KeyOrn(x.Idx)] = 1;
            if (ThoiTrang.Charm(c) < tw.Limit) Assert.Ignore("tủ áo chưa đủ Mị lực cho mốc " + tw.Limit);
            c.Mats[TiemQuyenRu.K_DUNG] = tw.Cost; c.Mats[TiemQuyenRu.K_MOC] = ThoiTrang.Charm(c);
            Assert.IsNull(g.TqrWhy(ts)); Assert.IsTrue(g.TqrBuy(ts));
            var orn = c.Bag.Last(); Assert.AreEqual(TiemQuyenRu.OrnOf(tw.Jx), orn.T); Assert.IsNull(orn.Exp, "vĩnh viễn"); Assert.IsTrue(TrangSuc.IsSlot(orn.Slot));
            Assert.IsNotNull(TrangSuc.HinhOf(orn.T), "món của tiệm có hình gắn xương");
        }
    }
}
