// Thẻ Phong Hoa của Tủ áo (docs/thiet-ke/thoi-trang.md mục 15.8, chủ dự án chốt 27/12/2026): Phiếu Đổi Ngoại Trang 2/1/31233 là món hàng,
// bảng hàng trả phiếu của equip_shop 3071, 3128 theo server (giá phiếu kèm điểm Phong Hoa), thiếu phiếu hay điểm thì từ chối, phiếu khóa nộp
// trước, nhận đúng món vĩnh viễn và khóa, túi ngoại trang mở ngay ra cả bộ đúng dáng, bốn túi máy chủ không mở được mở ra bộ cùng tên của tủ
// áo đúng dáng [Đ: lệch server, chủ dự án chốt 27/12/2026], Xe Tuần Lộc vĩnh viễn; bảng thưởng Lương Sơn trỏ đúng món.
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class PhongHoaTests
    {
        static (int Id, int Shop, string Name, string Jx, int Sex, int Body, double Phieu, double Diem) W(int id) => PhongHoa.WARES.Single(w => w.Id == id);

        [Test]
        public void BangTheoServer()
        {
            Assert.AreEqual(193, PhongHoa.WARES.Length, "125 hàng trả phiếu của 3071 (bỏ Quà Đại Sứ Phong Hoa chỉ trả điểm), 68 hàng trả phiếu của 3128");
            Assert.AreEqual(125, PhongHoa.WARES.Count(w => w.Shop == 3071)); Assert.AreEqual(68, PhongHoa.WARES.Count(w => w.Shop == 3128));
            Assert.IsFalse(PhongHoa.WARES.Any(w => w.Id == 42386), "Quà Đại Sứ Phong Hoa chỉ trả 100 điểm, không thuộc thẻ phiếu");
            // Tiệm Phong Hoa 3071: ngoại trang thường 5 + 50, chiến trường 10 + 100, Thiên Hạ Vô Song 40 + 400, túi 408 + 816, Xe Tuần Lộc 2000 + 15.000
            Assert.AreEqual(("0,108,668", 1, 1, 5.0, 50.0), (W(37348).Jx, W(37348).Sex, W(37348).Body, W(37348).Phieu, W(37348).Diem), "Chính Dương đầu");
            Assert.AreEqual(("0,108,10001", 10.0, 100.0), (W(37396).Jx, W(37396).Phieu, W(37396).Diem), "Lôi Hổ chiến khôi");
            Assert.AreEqual(("0,108,578", 40.0, 400.0), (W(37444).Jx, W(37444).Phieu, W(37444).Diem), "Chích Vân đầu");
            Assert.AreEqual(("2,1,31299", 408.0, 816.0), (W(40886).Jx, W(40886).Phieu, W(40886).Diem), "Túi Ngoại Trang Xảo");
            Assert.AreEqual("Túi Ngoại Trang Khất Xảo Như ý", W(40886).Name, "tên túi theo other.txt");
            Assert.AreEqual(("0,105,30041", 2000.0, 15000.0), (W(37647).Jx, W(37647).Phieu, W(37647).Diem), "Xe Tuần Lộc màu đỏ");
            Assert.AreEqual("ma30041", PhongHoa.MountOf(W(37647).Jx)); Assert.AreEqual(PhongHoa.K_MOUNT, PhongHoa.Kind(W(37648).Jx));
            // Tiệm Trang Sức Phong Hoa 3128, phần trả phiếu: đầu vai, lưng, chân
            Assert.AreEqual(("0,119,307", 576.0, 4320.0), (W(40863).Jx, W(40863).Phieu, W(40863).Diem), "Thanh Bình Nhạc đầu vai");
            Assert.AreEqual((1440.0, 10800.0), (W(40867).Phieu, W(40867).Diem)); Assert.AreEqual((384.0, 2880.0), (W(40871).Phieu, W(40871).Diem));
            Assert.AreEqual(("0,120,299", 2880.0, 21600.0), (W(37787).Jx, W(37787).Phieu, W(37787).Diem), "Đường Hàn Nhạn lưng");
            Assert.AreEqual((600.0, 3000.0), (W(37638).Phieu, W(37638).Diem), "Hộc Châu");
            Assert.AreEqual((1000.0, 5000.0), (W(37634).Phieu, W(37634).Diem), "Mai Tiêu Tuyết");
            Assert.AreEqual((400.0, 2000.0), (W(37642).Phieu, W(37642).Diem), "Túy Phách");
            Assert.AreEqual((500.0, 0.0), (W(37795).Phieu, W(37795).Diem), "Xúc Xắc Ma Thần nhỏ: chỉ phiếu");
            Assert.AreEqual((1000.0, 0.0), (W(37799).Phieu, W(37799).Diem), "Xúc Xắc Ma Thần lớn: chỉ phiếu");
            Assert.AreEqual("119_307", PhongHoa.TOf("0,119,307")); Assert.AreEqual("108_668", PhongHoa.TOf("0,108,668")); Assert.IsNull(PhongHoa.TOf("2,1,31299"));
            // Túi: 11 túi mở được theo tBoxes, 4 túi máy chủ không mở được thì mở ra bộ cùng tên của tủ áo [Đ: lệch server, chủ dự án chốt 27/12/2026]
            var bags = PhongHoa.WARES.Where(w => w.Jx.StartsWith("2,1,")).ToList();
            Assert.AreEqual(15, bags.Count);
            Assert.IsEmpty(bags.Where(w => PhongHoa.Kind(w.Jx) == PhongHoa.K_LOCK).Select(w => w.Name), "cả bốn túi đều tìm được bộ cùng tên");
            Assert.IsTrue(bags.All(w => PhongHoa.Kind(w.Jx) == PhongHoa.K_BOX));
            Assert.AreEqual(PhongHoa.K_LOCK, PhongHoa.Kind("2,1,99999"), "túi không có dòng tBoxes, không có bộ cùng tên thì vẫn khóa");
            Assert.IsEmpty(PhongHoa.Contents("2,1,99999", 1));
            CollectionAssert.AreEquivalent(new[] { "2,1,31379", "2,1,31362", "2,1,31537", "2,1,31538" }, PhongHoa.SAME_NAME.Select(x => x.Box));
            Assert.AreEqual(66, PhongHoa.BOXES.Length, "11 túi × 2 dáng × 3 món");
            CollectionAssert.AreEqual(new[] { "108_1053", "109_1053", "110_1053" }, PhongHoa.Contents("2,1,31299", 1));
            CollectionAssert.AreEqual(new[] { "108_1055", "109_1055", "110_1055" }, PhongHoa.Contents("2,1,31299", 3));
            foreach (var b in bags) Assert.IsNotNull(PhongHoa.LoreOf(b.Jx), b.Name + ": lời dẫn other.txt");
            // Mọi hàng hợp dáng 1, 3 có mẫu trong game: ngoại trang ở tủ áo, trang sức ở ngăn trang sức
            foreach (var w in PhongHoa.WARES)
            {
                if (w.Body >= 0 && w.Body != 1 && w.Body != 3) continue;
                string k = PhongHoa.Kind(w.Jx), t = PhongHoa.TOf(w.Jx);
                if (k == PhongHoa.K_TT) Assert.IsNotNull(ThoiTrang.CoatOfT(t), w.Name + " " + t);
                if (k == PhongHoa.K_ORN) { Assert.IsNotNull(TrangSuc.OrnOfT(t), w.Name + " " + t); Assert.IsNotNull(TrangSuc.HinhOf(t), t + ": có hình gắn xương"); }
                if (k == PhongHoa.K_MOUNT) Assert.IsNotNull(Mounts.Get(PhongHoa.MountOf(w.Jx)), w.Name);
            }
            foreach (var b in PhongHoa.BOXES) Assert.IsNotNull(ThoiTrang.CoatOfT(b.T), b.Box + " " + b.T);
        }

        /// <summary>Bốn túi máy chủ không mở được mở ra bộ cùng tên: tên bộ theo lời dẫn other.txt, mũ, áo, quần của tủ áo đúng dáng</summary>
        [TestCase("2,1,31379", "Thủ Tuế Trang", "Thủ Tuế", 905, 907)]
        [TestCase("2,1,31362", "Vũ Châu", "Vũ Châu", 1033, 1035)]
        [TestCase("2,1,31537", "Sương Khinh", "Sương Khinh", 1109, 1111)]
        [TestCase("2,1,31538", "Yên Minh", "Yên Minh", 1113, 1115)]
        public void TuiCungTen(string jx, string group, string name, int p1, int p3)
        {
            StringAssert.Contains("1 bộ " + group + " ", PhongHoa.LoreOf(jx), "tên bộ lấy theo lời dẫn của túi");
            StringAssert.EndsWith(name, PhongHoa.WARES.Single(w => w.Jx == jx).Name, "tên hàng của túi");
            CollectionAssert.AreEqual(new[] { "108_" + p1, "109_" + p1, "110_" + p1 }, PhongHoa.Contents(jx, 1), "dáng 1");
            CollectionAssert.AreEqual(new[] { "108_" + p3, "109_" + p3, "110_" + p3 }, PhongHoa.Contents(jx, 3), "dáng 3");
            Assert.IsEmpty(PhongHoa.Contents(jx, 2), "dáng người chơi chỉ có 1, 3");
            foreach (var body in new[] { 1, 3 })
                foreach (var t in PhongHoa.Contents(jx, body))
                {
                    var x = ThoiTrang.CoatOfT(t); Assert.IsNotNull(x, t); Assert.AreEqual(group, x.Group, t); Assert.AreEqual(body, x.Body, t);
                }
            if (!Jx2Items.LoadDefault() || Jx2Items.Get("108_" + p1) == null) Assert.Ignore("chưa có Jx2Data");
            foreach (var (body, sex) in new[] { (1, 1), (3, 2) })
            {
                var tpl = PhongHoa.Contents(jx, body).Select(t => Jx2Items.Get(t)).ToList();
                CollectionAssert.AreEqual(new[] { "tt_mu", "tt_ao", "tt_quan" }, tpl.Select(t => t.Slot), "mũ, áo, quần");
                foreach (var t in tpl) { Assert.AreEqual((double)body, t.Body, t.Name); Assert.AreEqual((double)sex, t.Sex, t.Name); StringAssert.StartsWith(name, t.Name); }
            }
        }

        [Test]
        public void PhieuLaMonHang()
        {
            var l = ItemLooks.Goods(PhongHoa.PHIEU); Assert.IsNotNull(l);
            Assert.AreEqual("Phiếu Đổi Ngoại Trang", l.Name); Assert.AreEqual("jx2goods:" + PhongHoa.CELL, l.Art); Assert.AreEqual(360, PhongHoa.CELL);
            StringAssert.StartsWith("Dùng để đổi ngoại trang", l.Desc);
            Assert.IsTrue(Shops.HELD.Contains(PhongHoa.PHIEU), "Túi đồ bày phiếu");
            StringAssert.Contains("thẻ Phong Hoa của Tủ áo", Shops.UseLine(PhongHoa.PHIEU, false));
            // Bảng thưởng Lương Sơn: bảy dòng 2/1/31233 trỏ tới món (trước đây nhật ký báo "game chưa có")
            var rows = LuongSonCardsGen.TABLES.Values.SelectMany(x => x).Where(x => x.G == 2 && x.D == 1 && x.P == 31233).ToList();
            Assert.AreEqual(7, rows.Count);
            foreach (var r in rows) Assert.AreEqual(PhongHoa.PHIEU, r.Id, r.Name);
            // Sự kiện tháng ghi "Vé Đổi Trang Sức Ngoại Trang" là món khác (2/1/31320 ở monthly_head.lua:301), không trỏ tới phiếu này
            Assert.IsTrue(SuKienThang.DROP2.Any(d => d.Name == "Vé Đổi Trang Sức Ngoại Trang"));
        }

        static Game NewGame(out Char c, string gender = null)
        {
            c = Chars.SimChar("Thử", BotConfig.DefaultBot()); if (gender != null) c.Gender = gender;
            var g = new Game(c, 1); c.Lvl = 20; g.Refresh(); return g;
        }
        static void Phieu(Char c, double free, double locked) { c.Mats[Shops.MatKey(PhongHoa.PHIEU, false)] = free; c.Mats[Shops.MatKey(PhongHoa.PHIEU, true)] = locked; }

        [Test]
        public void DoiNgoaiTrangTrangSuc()
        {
            if (!Jx2Items.LoadDefault() || Jx2Items.Get("108_668") == null || Jx2Items.Get("119_307") == null) Assert.Ignore("chưa có Jx2Data");
            var g = NewGame(out var c);
            int i = PhongHoa.IndexOf(37348);
            StringAssert.Contains("Phiếu Đổi Ngoại Trang", g.PhWhy(i), "chưa có phiếu");
            Phieu(c, 5, 3); c.Mats[TrangSuc.K_PTS] = 40;
            Assert.AreEqual(8, g.PhPhieu);
            StringAssert.Contains("điểm Phong Hoa", g.PhWhy(i), "thiếu điểm");
            Assert.IsFalse(g.PhBuy(i)); Assert.AreEqual(8, g.PhPhieu); Assert.AreEqual(40, g.TsPoints, "từ chối thì không trừ gì");
            c.Mats[TrangSuc.K_PTS] = 60;
            Assert.IsNull(g.PhWhy(i)); Assert.IsTrue(g.PhBuy(i));
            Assert.AreEqual(0, c.Mats[Shops.MatKey(PhongHoa.PHIEU, true)], "phiếu khóa nộp trước"); Assert.AreEqual(3, c.Mats[Shops.MatKey(PhongHoa.PHIEU, false)]);
            Assert.AreEqual(10, g.TsPoints, 1e-9);
            var it = c.Bag.Last(); Assert.AreEqual("108_668", it.T); Assert.IsNull(it.Exp, "vĩnh viễn"); Assert.AreEqual(true, it.Bind, "khóa");
            // Thu vào tủ áo như món mua ở thẻ Bán: lưu và cộng Mị lực theo bảng tủ áo
            double m0 = g.TtCharm; Assert.IsNull(g.TtStoreWhy(it)); Assert.IsTrue(g.TtStore(it));
            Assert.AreEqual(m0 + ThoiTrang.CoatOfT("108_668").Charm, g.TtCharm, 1e-9);
            // Hàng của dáng nữ không bày cho nhân vật nam
            StringAssert.Contains("dáng", g.PhWhy(PhongHoa.IndexOf(37350)));
            // Trang sức Thanh Bình Nhạc đầu vai: 576 phiếu, 4.320 điểm; thiếu một điểm thì từ chối
            int t = PhongHoa.IndexOf(40863);
            Phieu(c, 576, 0); c.Mats[TrangSuc.K_PTS] = 4319;
            Assert.IsNotNull(g.PhWhy(t)); Assert.IsFalse(g.PhBuy(t));
            c.Mats[TrangSuc.K_PTS] = 4320;
            Assert.IsTrue(g.PhBuy(t), g.PhWhy(t));
            Assert.AreEqual(0, g.PhPhieu); Assert.AreEqual(0, g.TsPoints, 1e-9);
            var orn = c.Bag.Last(); Assert.AreEqual("119_307", orn.T); Assert.IsNull(orn.Exp); Assert.IsTrue(TrangSuc.IsSlot(orn.Slot));
            Assert.IsTrue(g.TsStore(orn)); Assert.IsTrue(g.TsOwned(TrangSuc.OrnOfT("119_307").Idx), "thu vào ngăn trang sức");
            // Xúc Xắc Ma Thần chỉ trả phiếu
            int x = PhongHoa.IndexOf(37795); Phieu(c, 499, 0);
            StringAssert.Contains("500", g.PhWhy(x)); Phieu(c, 500, 0); Assert.IsTrue(g.PhBuy(x), g.PhWhy(x)); Assert.AreEqual("120_112", c.Bag.Last().T);
        }

        [Test]
        public void TuiThuCuoiVaHanhTrang()
        {
            if (!Jx2Items.LoadDefault() || Jx2Items.Get("108_1053") == null) Assert.Ignore("chưa có Jx2Data");
            // Túi Ngoại Trang Khất Xảo Như ý: mở ngay ra ba món đúng dáng nữ
            var g = NewGame(out var c, "nu");
            int b = PhongHoa.IndexOf(40886);
            Phieu(c, 408, 0); c.Mats[TrangSuc.K_PTS] = 816;
            int n0 = c.Bag.Count(ThoiTrang.Is);
            Assert.IsTrue(g.PhBuy(b), g.PhWhy(b));
            Assert.AreEqual(n0 + 3, c.Bag.Count(ThoiTrang.Is));
            CollectionAssert.AreEqual(new[] { "108_1055", "109_1055", "110_1055" }, c.Bag.Skip(c.Bag.Count - 3).Select(it => it.T));
            Assert.IsTrue(c.Bag.Skip(c.Bag.Count - 3).All(it => it.Exp == null && it.Bind == true));
            // Túi máy chủ không mở được (Vũ Châu 31362): mở ra bộ Vũ Châu dáng nữ, vĩnh viễn, khóa [Đ: lệch server, chủ dự án chốt 27/12/2026]
            int vc = PhongHoa.IndexOf(PhongHoa.WARES.First(w => w.Jx == "2,1,31362").Id);
            Phieu(c, 408, 0); c.Mats[TrangSuc.K_PTS] = 816;
            Assert.IsNull(g.PhWhy(vc)); Assert.IsTrue(g.PhBuy(vc));
            CollectionAssert.AreEqual(new[] { "108_1035", "109_1035", "110_1035" }, c.Bag.Skip(c.Bag.Count - 3).Select(it => it.T));
            Assert.IsTrue(c.Bag.Skip(c.Bag.Count - 3).All(it => it.Exp == null && it.Bind == true));
            Assert.AreEqual(0, g.PhPhieu); Assert.AreEqual(0, g.TsPoints, 1e-9);
            // Xe Tuần Lộc: thú cưỡi vĩnh viễn, có rồi thì không đổi nữa
            int xe = PhongHoa.IndexOf(37647);
            Phieu(c, 4000, 0); c.Mats[TrangSuc.K_PTS] = 30000;
            Assert.IsTrue(g.PhBuy(xe), g.PhWhy(xe));
            Assert.IsTrue(g.HasMount("ma30041")); Assert.IsNull(g.MountExpire("ma30041"));
            Assert.AreEqual(2000, g.PhPhieu); Assert.AreEqual(15000, g.TsPoints, 1e-9);
            StringAssert.StartsWith("Đã có", g.PhWhy(xe));
            // Hành trang đầy: còn dư phiếu thì từ chối; nộp hết phiếu thì ô của chồng phiếu trống ra nên vẫn nhận được
            int i = PhongHoa.IndexOf(37350);   // Chính Dương đầu dáng 3
            c.Mats[TrangSuc.K_PTS] = 1000; Phieu(c, 6, 0);
            for (int k = 0; Chars.BagFree(c) > 0; k++) c.Bag.Add(new Item { Id = 990000 + k, T = "100_1", Slot = "armor", Name = "Đá" });
            Assert.AreEqual("Hành trang đã đầy.", g.PhWhy(i)); Assert.IsFalse(g.PhBuy(i));
            Phieu(c, 5, 0);
            Assert.IsNull(g.PhWhy(i)); Assert.IsTrue(g.PhBuy(i)); Assert.AreEqual("108_670", c.Bag.Last().T); Assert.AreEqual(0, g.PhPhieu);
            // Túi cần ba ô: hành trang đầy thì báo số ô
            Phieu(c, 500, 0); c.Mats[TrangSuc.K_PTS] = 900;
            StringAssert.Contains("3 ô", g.PhWhy(b));
        }
    }
}
