// Nguồn nhận bộ Diệu Dương, Thiên Cung, Chiến Cuồng (docs/thiet-ke/trang-bi-su-mon-chien-truong.md mục 10.3): tiệm 13 mở bằng Thiên Môn Kim Lệnh,
// tiệm 3027 mở bằng Ma Tinh, Tiệm Chiến Cuồng 3034 ở Đới Tông; giá, cặp món của bảng equip_shop server (TrangBiBoDdGen), luật cường hóa
// save_enhance, reduce_enhance; vũ khí Chiến Cuồng vừa đổi đi tiếp công thức hh lên Hào Hiệp.
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class NguonDieuDuongTests
    {
        static Game Make(string sect = "vodang", string branch = "daogia", string gender = "nam")
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Gender = gender; var g = new Game(c, 7); g.StartTest(sect, branch);
            foreach (var id in new[] { TrangBiBo.KIM, TrangBiBo.CANG, TrangBiBo.MA_TINH, ThoiTrang.CO_LINH_NGOC }) { c.Mats[id] = 0; c.Mats[Shops.MatKey(id, true)] = 0; }
            g.Refresh(); g.Events.Clear(); return g;
        }
        static void Give(Game g, string id, double n) => g.C.Mats[id] = n;
        static Item Wear(Game g, string slot, string t, double plus)
        {
            var c = g.C; var it = Items.FromTpl(Jx2Items.Get(t), c.NextId++, c.Sect); it.Plus = plus; c.Equip[slot] = it; return it;
        }
        static void Near(Game g, string id) { var n = World.Npc(id); Assert.IsNotNull(n, id); g.Enter(n.Map, new Pt(n.X, n.Y)); g.Player.X = n.X; g.Player.Y = n.Y + 1; g.Events.Clear(); }
        static CtUpPair Way(Game g, string shop, string to, string recipe) => g.DdWays(shop, to).FirstOrDefault(p => p.Recipe == recipe);

        /// <summary>Bảng sinh: giá đúng server (equip_shop_exchange.txt dòng 268 tới 272, 419, 420, 350), không còn Kim Văn Hổ Phù</summary>
        [Test]
        public void BangGiaTheoServer()
        {
            CtUpCost Cost(string r, string grp) => TrangBiBoDdGen.COSTS.Single(x => x.Recipe == r && x.Group == grp);
            Assert.AreEqual("thien_mon_kim_lenh:9", Cost("dd0", "nón").Mats); Assert.AreEqual("thien_mon_kim_lenh:18", Cost("dd0", "vũ khí").Mats);
            Assert.AreEqual("thien_cang_lenh:14;thien_mon_kim_lenh:7", Cost("cc0", "áo").Mats); Assert.AreEqual(200, Cost("cc0", "áo").Vang, 1e-9);
            Assert.AreEqual(300, Cost("cc0", "vũ khí").Vang, 1e-9); Assert.AreEqual("thien_cang_lenh:11;thien_mon_kim_lenh:11", Cost("cc_dd", "vũ khí").Mats);
            Assert.AreEqual(13, Cost("cc_dd", "nón").NeedPlus, 1e-9); Assert.AreEqual("ma_tinh:1500;thien_cang_lenh:15", Cost("tc", "trang sức").Mats);
            Assert.AreEqual(300, Cost("dd_hn", "nón").Vang, 1e-9); Assert.AreEqual(450, Cost("dd_hn", "vũ khí").Vang, 1e-9);
            Assert.IsFalse(TrangBiBoDdGen.COSTS.Any(x => x.Mats.Contains("30438")));
            Assert.AreEqual(7, TrangBiBoDd.PlusAfter("cc_dd", "nón", 15), 1e-9); Assert.AreEqual(0, TrangBiBoDd.PlusAfter("cc_dd", "nón", 13), 1e-9);
            Assert.AreEqual(11, TrangBiBoDd.PlusAfter("dd_ld1", "áo", 11), 1e-9); Assert.AreEqual(0, TrangBiBoDd.PlusAfter("dd_th", "trang sức", 5), 1e-9);
        }

        /// <summary>Dùng Thiên Môn Kim Lệnh mở tiệm 13 (không mất lệnh); mua nón 9 lệnh ra món khóa đúng dáng, đúng nhánh</summary>
        [Test]
        public void MuaNonBangKimLenh()
        {
            var g = Make(); var c = g.C;
            Assert.IsTrue(Shops.Usable(TrangBiBo.KIM)); Give(g, TrangBiBo.KIM, 8);
            Assert.IsTrue(g.UseGoods(TrangBiBo.KIM)); Assert.IsTrue(g.Events.Exists(e => e is NpcEvent n && n.Id == TrangBiBoDd.DD_SHOP)); Assert.AreEqual(8, c.Mats[TrangBiBo.KIM], 1e-9);
            var s = g.ShopOf(TrangBiBoDd.DD_SHOP); Assert.IsNotNull(s); Assert.AreEqual("Đổi trang bị Thông Thiên Diệu Dương", s.Name);
            // Võ Đang Đạo gia nam: Vô Cực Thiên Tôn Quán dáng 1; không bày dáng nữ hay nhánh khác; có trang sức, Toái Hoàng (chỉ nâng)
            Assert.IsTrue(s.Wares.Any(w => w.T == "103_3150")); Assert.IsFalse(s.Wares.Any(w => w.T == "103_3152")); Assert.IsFalse(s.Wares.Any(w => w.T == "103_3128"));
            Assert.IsTrue(s.Wares.Any(w => w.T == "102_3176")); Assert.IsTrue(s.Wares.Any(w => w.T == "102_3185"));
            StringAssert.Contains("chỉ có khi nâng", g.BuyWareWhy(TrangBiBoDd.DD_SHOP, "102_3185"));
            StringAssert.Contains("9 Thiên Môn Kim Lệnh", g.BuyWareWhy(TrangBiBoDd.DD_SHOP, "103_3150"));
            Give(g, TrangBiBo.KIM, 9);
            var it = g.DdDo(TrangBiBoDd.DD_SHOP, Way(g, TrangBiBoDd.DD_SHOP, "103_3150", "dd0")); Assert.IsNotNull(it, g.BuyWareWhy(TrangBiBoDd.DD_SHOP, "103_3150"));
            Assert.AreEqual("103_3150", it.T); Assert.AreEqual(true, it.Bind); Assert.AreEqual("daogia", Jx2Items.Get(it.T).Branch); Assert.AreEqual(1, Jx2Items.Get(it.T).Body, 1e-9);
            Assert.AreEqual(0, c.Mats[TrangBiBo.KIM], 1e-9); Assert.IsTrue(c.Bag.Contains(it));
            // Nữ cùng nhánh: dáng 3
            var g2 = Make(gender: "nu"); var s2 = g2.ShopOf(TrangBiBoDd.DD_SHOP);
            Assert.IsTrue(s2.Wares.Any(w => w.T == "103_3152")); Assert.IsFalse(s2.Wares.Any(w => w.T == "103_3150"));
        }

        /// <summary>Long Đằng Tứ Hải +9 đang mặc nâng ra Diệu Dương +9 (save_enhance); món trong túi thì không nâng được</summary>
        [Test]
        public void LongDangLenDieuDuong()
        {
            var g = Make(); var c = g.C;
            var ld = Wear(g, "helm", "103_3056", 9);
            var p = Way(g, TrangBiBoDd.DD_SHOP, "103_3150", "dd_ld1"); Assert.IsNotNull(p); Assert.AreEqual("103_3056", p.From);
            Assert.AreSame(ld, g.DdWorn(p)); StringAssert.Contains("4 Thiên Môn Kim Lệnh", g.DdWhy(TrangBiBoDd.DD_SHOP, p));
            Give(g, TrangBiBo.KIM, 4); Assert.IsNull(g.DdWhy(TrangBiBoDd.DD_SHOP, p));
            var dd = g.DdDo(TrangBiBoDd.DD_SHOP, p); Assert.IsNotNull(dd);
            Assert.AreEqual("103_3150", dd.T); Assert.AreEqual(9, dd.Plus, 1e-9); Assert.AreEqual(true, dd.Bind); Assert.AreSame(dd, c.Equip["helm"]); Assert.AreEqual(0, c.Mats[TrangBiBo.KIM], 1e-9);
            // Cách 2: 2 lệnh và 300 Cổ Linh Ngọc; món gốc phải đang mặc
            var bag = Items.FromTpl(Jx2Items.Get("103_3056"), c.NextId++, c.Sect); c.Bag.Add(bag);
            var p2 = Way(g, TrangBiBoDd.DD_SHOP, "103_3150", "dd_ld2"); StringAssert.Contains("Phải đang mặc", g.DdWhy(TrangBiBoDd.DD_SHOP, p2));
            c.Equip["helm"] = bag; c.Bag.Remove(bag); Give(g, TrangBiBo.KIM, 2); Give(g, ThoiTrang.CO_LINH_NGOC, 299);
            StringAssert.Contains("Cổ Linh Ngọc", g.DdWhy(TrangBiBoDd.DD_SHOP, p2)); Give(g, ThoiTrang.CO_LINH_NGOC, 300);
            Assert.IsNotNull(g.DdDo(TrangBiBoDd.DD_SHOP, p2)); Assert.AreEqual(0, c.Mats[ThoiTrang.CO_LINH_NGOC], 1e-9);
        }

        /// <summary>Trang sức Diệu Dương thêm 4 Thiên Cang Lệnh ra Toái Hoàng; Toái Hoàng thêm 1.500 Ma Tinh, 15 Thiên Cang Lệnh ra Thiên Cung ở tiệm Ma Tinh</summary>
        [Test]
        public void TrangSucToaiHoangThienCung()
        {
            var g = Make(); var c = g.C;
            Wear(g, "ring", "102_3176", 0);
            var p = Way(g, TrangBiBoDd.DD_SHOP, "102_3185", "dd_th"); Assert.IsNotNull(p);
            Give(g, TrangBiBo.CANG, 3); StringAssert.Contains("4 Thiên Cang Lệnh", g.DdWhy(TrangBiBoDd.DD_SHOP, p)); Give(g, TrangBiBo.CANG, 4);
            var th = g.DdDo(TrangBiBoDd.DD_SHOP, p); Assert.IsNotNull(th); Assert.AreEqual("102_3185", th.T); Assert.AreSame(th, c.Equip["ring"]); Assert.AreEqual(true, th.Bind);
            // Dùng Ma Tinh mở tiệm 3027 (không mất viên); quầy chỉ có năm món Thiên Cung, đổi bằng nâng
            Give(g, TrangBiBo.MA_TINH, 1500); Give(g, TrangBiBo.CANG, 15);
            Assert.IsTrue(g.UseGoods(TrangBiBo.MA_TINH)); Assert.IsTrue(g.Events.Exists(e => e is NpcEvent n && n.Id == TrangBiBoDd.TC_SHOP)); Assert.AreEqual(1500, c.Mats[TrangBiBo.MA_TINH], 1e-9);
            var s = g.ShopOf(TrangBiBoDd.TC_SHOP); Assert.AreEqual(5, s.Wares.Length);
            Assert.IsNull(Way(g, TrangBiBoDd.DD_SHOP, "102_3190", "tc"), "Thiên Cung không đổi ở tiệm 13");
            var pt = Way(g, TrangBiBoDd.TC_SHOP, "102_3190", "tc"); Assert.IsNull(g.DdWhy(TrangBiBoDd.TC_SHOP, pt));
            var tc = g.DdDo(TrangBiBoDd.TC_SHOP, pt); Assert.IsNotNull(tc); Assert.AreEqual("102_3190", tc.T); Assert.AreSame(tc, c.Equip["ring"]);
            Assert.AreEqual(0, c.Mats[TrangBiBo.MA_TINH], 1e-9); Assert.AreEqual(0, c.Mats[TrangBiBo.CANG], 1e-9);
        }

        /// <summary>Tiệm Chiến Cuồng ở Đới Tông: Diệu Dương +13 ra Chiến Cuồng +0, +14 ra +7, +12 bị từ chối; vũ khí vừa đổi đi tiếp công thức hh lên Hào Hiệp</summary>
        [Test]
        public void DieuDuongLenChienCuong()
        {
            var g = Make(); var c = g.C; const string DT = "jx100_ls";
            var s = g.ShopOf(DT); Assert.IsNotNull(s); StringAssert.StartsWith("cc:", s.Id); Assert.IsTrue(s.Wares.Any(w => w.T == "103_30165"));
            var dd = Wear(g, "helm", "103_3150", 12);
            var p = Way(g, DT, "103_30165", "cc_dd"); Assert.IsNotNull(p);
            Give(g, TrangBiBo.CANG, 16); Give(g, TrangBiBo.KIM, 16); c.Money = TrangBiBo.Money(500);
            StringAssert.Contains("đứng gần", g.DdWhy(DT, p)); Near(g, DT);
            StringAssert.Contains("+13", g.DdWhy(DT, p));
            dd.Plus = 13; var cc = g.DdDo(DT, p); Assert.IsNotNull(cc, g.DdWhy(DT, p));
            Assert.AreEqual("103_30165", cc.T); Assert.AreEqual(0, cc.Plus, 1e-9); Assert.AreEqual(true, cc.Bind); Assert.AreSame(cc, c.Equip["helm"]);
            Assert.AreEqual(8, c.Mats[TrangBiBo.CANG], 1e-9); Assert.AreEqual(TrangBiBo.Money(300), c.Money, 1e-6);
            // Vũ khí +14 ra +7 (11 Thiên Cang Lệnh, 11 Thiên Môn Kim Lệnh, 300 vàng)
            Wear(g, "weapon", "2_9000", 14); Give(g, TrangBiBo.CANG, 11); Give(g, TrangBiBo.KIM, 11);
            var pw = Way(g, DT, "2_30165", "cc_dd"); var cw = g.DdDo(DT, pw); Assert.IsNotNull(cw, g.DdWhy(DT, pw));
            Assert.AreEqual("2_30165", cw.T); Assert.AreEqual(7, cw.Plus, 1e-9); Assert.AreEqual(0, c.Money, 1e-6);
            // Đổi thẳng: 14 Thiên Cang Lệnh, 7 Thiên Môn Kim Lệnh, 200 vàng
            Give(g, TrangBiBo.CANG, 14); Give(g, TrangBiBo.KIM, 7); StringAssert.Contains("tiền", g.BuyWareWhy(DT, "100_30165"));
            c.Money = TrangBiBo.Money(200); var ao = g.BuyWare(DT, "100_30165"); Assert.IsNotNull(ao); Assert.AreEqual(true, ao.Bind); Assert.AreEqual(0, c.Mats[TrangBiBo.CANG], 1e-9);
            // Vũ khí Chiến Cuồng vừa đổi (khóa) cất vào túi, đi tiếp công thức hh ở Học trò Thợ rèn Lưu lên Hào Hiệp
            c.Equip["weapon"] = null; c.Bag.Add(cw); c.Rebirth = 5; c.Lvl = 90; Near(g, TrangBiBo.UP_NPC);
            var ph = g.CtPairOf(cw, TrangBiBo.UP_NPC); Assert.IsNotNull(ph); Assert.AreEqual(TrangBiBoCt.HH, ph.Recipe);
            c.Mats[DungLuyen.DUNG_LUYEN_THACH] = 25; c.Mats[DungLuyen.VAY_KY_LAN] = 1; Give(g, TrangBiBo.KIM, 3); Give(g, TrangBiBo.CANG, 2);
            var hh = g.CtUp(cw, TrangBiBo.UP_NPC); Assert.IsNotNull(hh, g.CtUpWhy(cw, TrangBiBo.UP_NPC)); Assert.AreEqual(ph.To, hh.T); Assert.AreEqual(true, hh.Bind);
        }

        /// <summary>Nhậm Hiệp, Kiếm Tôn [Đ]: server không bày, game bày cùng giá nhánh khác ở tiệm 13 và Tiệm Chiến Cuồng</summary>
        [Test]
        public void NhamHiepKiemTon()
        {
            var g = Make("duongmon", "jx31"); var c = g.C; const string DT = "jx100_ls";
            Assert.IsTrue(g.ShopOf(TrangBiBoDd.DD_SHOP).Wares.Any(w => w.T == "103_32117") && g.ShopOf(TrangBiBoDd.DD_SHOP).Wares.Any(w => w.T == "14_32118"));
            Assume.That(Jx2Items.Get("103_32169") != null && Jx2Items.Get("14_32217") != null, "items.tsv có sáu món Chiến Cuồng Nhậm Hiệp, Kiếm Tôn (gen_items.py)");
            var s = g.ShopOf(DT); foreach (var t in new[] { "103_32169", "100_32169", "101_32169", "14_32217" }) Assert.IsTrue(s.Wares.Any(w => w.T == t), t);
            Assert.IsFalse(s.Wares.Any(w => w.T == "103_32170"), "Kiếm Tôn không bày cho Nhậm Hiệp");
            Near(g, DT); Wear(g, "weapon", "14_32118", 15); Give(g, TrangBiBo.CANG, 11); Give(g, TrangBiBo.KIM, 11); c.Money = TrangBiBo.Money(300);
            var p = Way(g, DT, "14_32217", "cc_dd"); var w2 = g.DdDo(DT, p); Assert.IsNotNull(w2, g.DdWhy(DT, p)); Assert.AreEqual(7, w2.Plus, 1e-9);
            var k = Make("conlon", "jx32"); Assert.IsTrue(k.ShopOf(DT).Wares.Any(w => w.T == "2_32218")); Assert.IsTrue(k.ShopOf(TrangBiBoDd.DD_SHOP).Wares.Any(w => w.T == "103_32121"));
        }
    }
}
