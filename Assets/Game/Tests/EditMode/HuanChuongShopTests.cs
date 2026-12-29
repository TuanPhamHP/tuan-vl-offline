// Cửa hàng Huân Chương Anh Hùng 3029 (docs/thiet-ke/trang-bi-su-mon-chien-truong.md mục 10.4): dùng Huân chương anh hùng mở tiệm, không mất món;
// Lôi Hổ Dũng Sĩ đổi thẳng (công thức hc0) theo khuôn tiệm Diệu Dương, cả hai phe, đúng giới tính, dáng; hàng không phải trang bị (Khắc bản, Thiết
// Tinh cấp 3, Bí Ngân Chùy, Bí Ngân Toản) đổi theo số lần; Huân chương khóa dùng trước; chỗ đổi cũ (bàn đổi thưởng chiến trường) cùng giá.
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class HuanChuongShopTests
    {
        const string HC = VanSuc.HUAN_CHUONG, SHOP = TrangBiBoDd.HC_SHOP;
        static readonly string[] GOODS = { HC, ThoiTrang.KHAC_BAN, VanKiemTrungCards.TT3, MonPhoBan.BI_NGAN_CHUY, MonPhoBan.BI_NGAN_TOAN };

        static Game Make(string gender = "nam", bool test = true)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Gender = gender; var g = new Game(c, 7);
            if (test) g.StartTest("vodang", "daogia");
            foreach (var id in GOODS) { c.Mats[id] = 0; c.Mats[Shops.MatKey(id, true)] = 0; }
            g.Refresh(); g.Events.Clear(); return g;
        }
        static void Give(Game g, string id, double free, double locked = 0) { g.C.Mats[id] = free; g.C.Mats[Shops.MatKey(id, true)] = locked; }

        /// <summary>Bảng sinh theo server: Lôi Hổ 180 Huân chương và 4.444 vàng (exchange 30881), bốn hàng vật phẩm đúng giá, khóa, số lần; bỏ ba món chưa có công dụng</summary>
        [Test]
        public void BangGiaTheoServer()
        {
            var lh = TrangBiBoDdGen.COSTS.Where(x => x.Recipe == TrangBiBoDd.HC0).ToList();
            CollectionAssert.AreEquivalent(new[] { "nón", "áo", "quần", "trang sức" }, lh.Select(x => x.Group));
            Assert.IsTrue(lh.All(x => x.Mats == "huan_chuong_anh_hung:180" && x.Vang == 4444));
            // 40 Lôi Hổ của server, game chỉ có dáng 1, 3 nên còn 20 cặp
            Assert.AreEqual(20, TrangBiBoDdGen.PAIRS.Count(x => x.StartsWith("hc0|")));
            // Giá vàng quy sang Đồng khớp bàn đổi thưởng chiến trường (ChienTruong.AWARD bậc 11, nhánh DũngSĩ)
            var aw = ChienTruong.AWARD.Single(a => a.Hc > 0);
            Assert.AreEqual(180, aw.Hc, 1e-9); Assert.AreEqual(ChienTruong.AwardMoney(aw), TrangBiBo.Money(lh[0].Vang), 1e-6);

            var gs = TrangBiBoDd.GoodsAt(SHOP);
            CollectionAssert.AreEqual(new[] { ThoiTrang.KHAC_BAN, VanKiemTrungCards.TT3, MonPhoBan.BI_NGAN_CHUY, MonPhoBan.BI_NGAN_TOAN }, gs.Select(x => x.Id));
            CollectionAssert.AreEqual(new[] { "huan_chuong_anh_hung:1", "huan_chuong_anh_hung:6", "huan_chuong_anh_hung:4", "huan_chuong_anh_hung:4" }, gs.Select(x => x.Cost.Mats));
            CollectionAssert.AreEqual(new[] { false, true, false, false }, gs.Select(x => x.Bind), "cột BangdingFlag");
            CollectionAssert.AreEqual(new[] { 100.0, 99, 99, 99 }, gs.Select(x => x.Batch), "cột BatchNum");
            Assert.IsTrue(gs.All(x => x.N == 1 && x.Cost.Vang == 0 && ItemLooks.Goods(x.Id) != null));
            // Linh thạch 2/1/30680, Huân chương dũng sĩ 2/1/30498, Thiết tinh cấp 4 2/1/30612: game chưa có công dụng, không bày
            Assert.IsEmpty(TrangBiBoDd.GoodsAt(TrangBiBoDd.DD_SHOP));
        }

        /// <summary>Dùng Huân chương anh hùng mở tiệm 3029, không mất món; quầy có 4 vật phẩm và 10 Lôi Hổ hợp dáng, cả Tống lẫn Liêu; chưa vào phái vẫn mở được</summary>
        [Test]
        public void DungMoTiem()
        {
            var g = Make(); var c = g.C;
            Assert.IsTrue(Shops.Usable(HC)); Give(g, HC, 5);
            Assert.IsNull(g.UseGoodsWhy(HC)); Assert.IsTrue(g.UseGoods(HC));
            Assert.IsTrue(g.Events.Exists(e => e is NpcEvent n && n.Id == SHOP)); Assert.AreEqual(5, g.HcHave(), 1e-9);
            Assert.IsTrue(Game.DdShopNpc(SHOP)); Assert.IsTrue(TrangBiBoDd.ItemShop(SHOP));
            var s = g.ShopOf(SHOP); Assert.IsNotNull(s); Assert.AreEqual("Cửa hàng Huân Chương Anh Hùng", s.Name);
            CollectionAssert.AreEquivalent(new[] { "103_30211", "103_30223", "100_30211", "100_30223", "101_30211", "101_30223", "102_30149", "102_30153", "102_30185", "102_30189" }, s.Wares.Select(w => w.T));
            Assert.IsTrue(s.Wares.All(w => w.Price == TrangBiBo.Money(4444)));
            Assert.AreEqual(4, TrangBiBoDd.GoodsAt(SHOP).Count);
            // Nữ: dáng 3
            var s2 = Make("nu").ShopOf(SHOP);
            CollectionAssert.AreEquivalent(new[] { "103_30213", "103_30225", "100_30213", "100_30225", "101_30213", "101_30225", "102_30151", "102_30155", "102_30187", "102_30191" }, s2.Wares.Select(w => w.T));
            // Chưa chọn nhánh (Tân Thủ) vẫn mở được tiệm, khác tiệm Diệu Dương
            var g3 = Make(test: false); Assert.IsTrue(string.IsNullOrEmpty(g3.C.Branch));
            Assert.IsNotNull(g3.ShopOf(SHOP)); Assert.IsNull(g3.ShopOf(TrangBiBoDd.DD_SHOP));
            // Không có Huân chương thì không dùng được
            var g4 = Make(); StringAssert.Contains("Không có", g4.UseGoodsWhy(HC)); Assert.IsFalse(g4.UseGoods(HC));
        }

        /// <summary>Đổi vật phẩm: Khắc bản 1 Huân chương mỗi món, Huân chương khóa dùng trước, món ra không khóa; Thiết Tinh cấp 3 6 cái, món ra khóa; quá số lần hay thiếu thì báo</summary>
        [Test]
        public void DoiVatPham()
        {
            var g = Make(); var c = g.C;
            Give(g, HC, 10, 3);
            Assert.IsNull(g.DdGoodWhy(SHOP, ThoiTrang.KHAC_BAN, 10));
            Assert.IsTrue(g.DdGoodBuy(SHOP, ThoiTrang.KHAC_BAN, 10));
            Assert.AreEqual(0, g.GoodsHave(HC, true), 1e-9, "khóa dùng trước"); Assert.AreEqual(3, g.GoodsHave(HC, false), 1e-9);
            Assert.AreEqual(10, g.GoodsHave(ThoiTrang.KHAC_BAN, false), 1e-9); Assert.AreEqual(0, g.GoodsHave(ThoiTrang.KHAC_BAN, true), 1e-9);
            // Thiết Tinh cấp 3: 6 Huân chương, đang có 3
            Assert.AreEqual("Cần 6 Huân chương anh hùng.", g.DdGoodWhy(SHOP, VanKiemTrungCards.TT3, 1)); Assert.IsFalse(g.DdGoodBuy(SHOP, VanKiemTrungCards.TT3, 1));
            Give(g, HC, 12);
            Assert.IsTrue(g.DdGoodBuy(SHOP, VanKiemTrungCards.TT3, 2));
            Assert.AreEqual(0, g.HcHave(), 1e-9); Assert.AreEqual(2, g.GoodsHave(VanKiemTrungCards.TT3, true), 1e-9, "BangdingFlag 1: món ra khóa");
            // Bí Ngân Chùy 4 cái, không khóa
            Give(g, HC, 4); Assert.IsTrue(g.DdGoodBuy(SHOP, MonPhoBan.BI_NGAN_CHUY, 1)); Assert.AreEqual(1, g.GoodsHave(MonPhoBan.BI_NGAN_CHUY, false), 1e-9);
            // Số lần mỗi lượt theo BatchNum; hàng không bày
            Give(g, HC, 1000);
            StringAssert.Contains("100", g.DdGoodWhy(SHOP, ThoiTrang.KHAC_BAN, 101)); StringAssert.Contains("99", g.DdGoodWhy(SHOP, MonPhoBan.BI_NGAN_TOAN, 100));
            Assert.IsNotNull(g.DdGoodWhy(SHOP, ThoiTrang.KHAC_BAN, 0)); Assert.IsNotNull(g.DdGoodWhy(SHOP, ThoiTrang.KHAC_BAN, 1.5));
            Assert.AreEqual("Cửa hàng không bày món này.", g.DdGoodWhy(SHOP, "thiet_tinh_cap_1", 1));
            Assert.AreEqual("Cửa hàng không bày món này.", g.DdGoodWhy(TrangBiBoDd.DD_SHOP, ThoiTrang.KHAC_BAN, 1));
        }

        /// <summary>Đổi Lôi Hổ Dũng Sĩ: thiếu Huân chương, thiếu tiền thì báo; đủ thì trừ 180 (khóa trước) và đúng 4.444 vàng, món khóa đúng dáng</summary>
        [Test]
        public void DoiLoiHo()
        {
            var g = Make(); var c = g.C; double price = TrangBiBo.Money(4444);
            c.Money = price - 1; Give(g, HC, 180);
            Assert.AreEqual("Không đủ tiền.", g.BuyWareWhy(SHOP, "103_30211"));
            c.Money = price + 5; Give(g, HC, 150, 29);
            Assert.AreEqual("Cần 180 Huân chương anh hùng.", g.BuyWareWhy(SHOP, "103_30211"));
            Give(g, HC, 150, 30);
            var p = g.DdWays(SHOP, "103_30211").Single(); Assert.AreEqual(TrangBiBoDd.HC0, p.Recipe); Assert.IsNull(g.DdWhy(SHOP, p));
            var it = g.DdDo(SHOP, p); Assert.IsNotNull(it);
            Assert.AreEqual("103_30211", it.T); Assert.IsTrue(it.Bind); Assert.IsTrue(c.Bag.Contains(it));
            Assert.AreEqual(1, Jx2Items.Get(it.T).Body, 1e-9); Assert.AreEqual("tong", Jx2Items.Get(it.T).Side);
            Assert.AreEqual(0, g.HcHave(), 1e-9); Assert.AreEqual(5, c.Money, 1e-6);
            // Liêu cũng đổi được ở tiệm này; nữ không thấy món dáng 1
            Give(g, HC, 180); c.Money = price;
            var lieu = g.BuyWare(SHOP, "102_30189"); Assert.IsNotNull(lieu); Assert.AreEqual("lieu", Jx2Items.Get(lieu.T).Side); Assert.IsTrue(lieu.Bind);
            var g2 = Make("nu"); g2.C.Money = price; Give(g2, HC, 180);
            Assert.AreEqual("Cửa hàng không bày món này.", g2.BuyWareWhy(SHOP, "103_30211"));
            var nu = g2.BuyWare(SHOP, "103_30213"); Assert.IsNotNull(nu, g2.BuyWareWhy(SHOP, "103_30213")); Assert.AreEqual(3, Jx2Items.Get(nu.T).Body, 1e-9);
        }

        /// <summary>Dòng công dụng: dùng mở tiệm, kèm mọi chỗ đổi khác; bàn đổi thưởng chiến trường vẫn bày Lôi Hổ cùng giá</summary>
        [Test]
        public void CongDungVaChoDoiCu()
        {
            var line = Shops.UseLine(HC, false);
            StringAssert.StartsWith("Dùng: mở Cửa hàng Huân Chương Anh Hùng", line);
            foreach (var k in new[] { "180 cái, 4.444 vàng", "Khắc bản (1 cái)", "Thiết Tinh cấp 3 (6 cái)", "bàn đổi thưởng chiến trường", "Ngũ Hành Tôn Giả", "Rương May Mắn Đá Quý",
                "Chiết Xung Xã", "Uẩn Linh", "NPC báo danh (200, 300 cái)", "Học trò Thợ rèn Lưu (200 cái)", "Linh Ngọc (20 cái)", "Tiệm Danh Vọng" })
                StringAssert.Contains(k, line);
            var g = Make(); g.C.Side = "tong";
            var bf = g.ShopOf(ChienTruong.AWARD_NPC); Assert.IsNotNull(bf);
            var w = bf.Wares.Single(x => x.T == "103_30211"); Assert.AreEqual(g.ShopOf(SHOP).Wares.Single(x => x.T == "103_30211").Price, w.Price, 1e-6);
        }
    }
}
