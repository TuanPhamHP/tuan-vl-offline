// Giá Chợ và cường hóa theo VNG (docs/thiet-ke/gia-cho-cuong-hoa.md, chủ dự án giao 28/12/2026): giá Chợ bằng giá VNG chia 10 (đồ Tàng Kiếm
// 300 tới 500 vàng), Thiên Thạch linh thạch cho mọi món có bảng cường hóa, auto không tự cường hóa, đồ bot
// bày bán hiếm khi từ +7, rất hiếm khi từ +10, không mua của bot rồi bán thương nhân có lãi; cường hóa thất bại về +0, định hồn giữ +7, +10,
// +16..+20 giữ cấp và có bảo hiểm số lần thất bại.
using System;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class GiaChoTests
    {
        bool jx2Was;
        [SetUp] public void Jx2() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;

        const double H = 3600e3, AT21 = Economy.SIM_EPOCH + 13 * H;
        static void Run(Game g, double secs) { for (int i = 0, n = (int)Math.Round(secs / 0.05); i < n; i++) { g.Tick(0.05); g.Events.Clear(); } }
        static double Vang(double dong) => dong / Economy.DONG_PER_VANG;

        static Game Smith()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 3);
            Assert.IsTrue(g.TestBoost("vodang", "daogia")); c.Lvl = 90; g.Refresh();
            var n = World.Npc("jx100_38"); Assert.IsNotNull(n);
            g.Enter(n.Map, new Pt(n.X + 1, n.Y)); g.Player.X = g.Player.Px = n.X + 1; g.Player.Y = g.Player.Py = n.Y;
            Assert.IsTrue(g.Near("smith"), "đứng cạnh Thợ rèn");
            c.Money = 1e13; c.Iron = 1e10; return g;
        }

        [Test]
        public void PhanBoCuongHoaDoBotBay()
        {
            var rng = new Rng(20261228); int n = 200000; var cnt = new int[GiaCho.PLUS_P.Length];
            for (int i = 0; i < n; i++) cnt[(int)GiaCho.RollPlus(rng.Next())]++;
            double ge(int p) { double s = 0; for (int k = p; k < cnt.Length; k++) s += cnt[k]; return s / n; }
            Assert.That(cnt[0] / (double)n, Is.InRange(0.68, 0.72), "70% không cường hóa");
            Assert.That(ge(7), Is.InRange(0.04, 0.06), "từ +7 khoảng 5%");
            Assert.That(ge(10), Is.InRange(0.003, 0.007), "từ +10 khoảng 0,5%");
            Assert.AreEqual(0, GiaCho.RollPlus(0)); Assert.AreEqual(13, GiaCho.RollPlus(0.9999999), "cao nhất +13");
        }

        [Test]
        public void DauGiaHiemDoCongCaoKhongLaiKhiBanThuongNhan()
        {
            var c = Chars.NewChar("Thiếu hiệp", new NewLook { Gender = "nam" }, BotConfig.DefaultBot(), AT21);
            c.Lvl = 60; c.Money = 1e10; var g = new Game(c, 3) { GhOn = true }; g.Enter(World.HOME); Run(g, 1);
            double day = Economy.DayOf(AT21), first = day * GiangHo.AUC_PER_DAY; int gear = 0, hi7 = 0, hi10 = 0, bids = 0;
            for (double s = first; s < first + GiangHo.AUC_PER_DAY; s++)
            {
                g.C.Epoch = Game.AucStartMs(s) + (GiangHo.AUC_SLOT_S - 2) * 1000;
                foreach (var l in g.AucLots())
                {
                    if (l.Lead != null) bids++;
                    if (l.It == null) continue;
                    gear++; if (l.It.Plus >= 7) hi7++; if (l.It.Plus >= 10) hi10++;
                    Assert.LessOrEqual(l.It.Plus, 13);
                    // Bán lại cho thương nhân rẻ hơn hẳn giá mua ở chợ
                    Assert.Less(Items.SellPrice(l.It) * 10, l.Start, "giá thương nhân thu mua " + Game.AucName(l));
                }
            }
            Assert.Greater(gear, 500);
            Assert.Less(hi7 / (double)gear, 0.1, "đồ từ +7 hiếm (trước là một nửa số lô ở +7..+10)");
            Assert.Less(hi10 / (double)gear, 0.02, "đồ từ +10 rất hiếm");
            Assert.Greater(bids, 0, "bot vẫn ra giá được với giá VNG (sức mua đấu giá)");
        }

        [Test]
        public void GiaTangKiemTheoVng()
        {
            if (!Jx2Items.LoadDefault()) Assert.Ignore("chưa có Jx2Data/items.tsv");
            // Dương Định Quán (bộ Dương Uy, Tàng Kiếm 5x lưu phái 18) và Tử Kim mão (Tàng Kiếm vàng cấp 80)
            var dd = Jx2Items.Get("103_1851"); var hk = Jx2Items.Get("103_95");
            Assert.IsNotNull(dd); Assert.IsNotNull(hk);
            Assert.AreEqual(5, GiaCho.TkBac(dd.Set)); Assert.IsTrue(GiaCho.IsHk("103_95")); Assert.IsTrue(GiaCho.IsHk("103_97"));
            var a = Items.FromTpl(dd, 1, "vodang", TangKiem.TB_Q); var b = Items.FromTpl(hk, 2, "vodang", TangKiem.HK_Q);
            Assert.That(Vang(Game.MarketPrice(a)), Is.InRange(300, 500), "đồ Tàng Kiếm 3.000 tới 5.000 vàng VNG, chia 10");
            Assert.AreEqual(400, Vang(Game.MarketPrice(a)), 1e-6); Assert.AreEqual(480, Vang(Game.MarketPrice(b)), 1e-6, "Tử Kim mão 4.800 vàng VNG");
            double p0 = Game.MarketPrice(a); a.Plus = 7; Assert.AreEqual(p0 * 1.4, Game.MarketPrice(a), Economy.DONG_PER_VANG, "+7 đắt hơn 40%");
            a.Plus = 10; Assert.AreEqual(p0 * 2.5, Game.MarketPrice(a), Economy.DONG_PER_VANG);
            Assert.Less(Items.SellPrice(a) * 1000, Game.MarketPrice(a), "thương nhân thu mua rẻ hơn hẳn");
            // Bộ Lương Sơn (Cửu Châu, Long Đằng, Phụng Vũ) và trang sức Thái Hư: giá VNG chia 10, không phụ thuộc phẩm cấp
            foreach (var (tpl, vang) in new[] { ("3_8932", 300.0), ("4_8943", 300.0), ("103_3060", 200.0), ("100_3056", 150.0), ("102_30", 50.0) })
                foreach (double q in new[] { 2.0, 4.0 })
                {
                    var t = Jx2Items.Get(tpl); Assert.IsNotNull(t, tpl);
                    var x = Items.FromTpl(t, 9, "vodang", q);
                    Assert.AreEqual(vang, Vang(Game.MarketPrice(x)), 1e-6, t.Name + " phẩm " + q);
                }
            // Đồ ngẫu nhiên phẩm 3 trở xuống giữ công thức cũ (VNG không có bậc này)
            var r = Items.MakeItem(new Rng(3), 3, "vodang", 60, 2, "helm");
            Assert.AreEqual(Items.SellPrice(r) * GiangHo.PRICE_K * 1.2, Game.MarketBase(r), 1e-6);
        }

        [Test]
        public void KimXaTheoGiaTuiAutoKhongCuongHoa()
        {
            // Kim Xà theo giá Túi Trang Bị Kim Xà ở Ngự Các (150 xu = 300 linh thạch = 300 vàng), không chia 10
            if (KimXa.PIECES.Length > 0)
            {
                var kx = KimXa.Make(KimXa.PIECES[0], 1, new Rng(1));
                Assert.AreEqual(Shops.LsTOf(KimXa.BAG), Vang(Game.MarketPrice(kx)), 1e-6);
            }
            Assert.AreEqual(0, BotConfig.DefaultBot().EnhanceTo, "auto không tự cường hóa");
        }

        [Test]
        public void ThienThachLinhThachMoiMon()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 3);
            Assert.IsTrue(g.TestBoost("vodang", "daogia")); c.Lvl = 90; g.Refresh();
            var n = World.Npc(Game.SMITH_LUU); Assert.IsNotNull(n);
            g.Enter(n.Map, new Pt(n.X + 1, n.Y)); g.Player.X = g.Player.Px = n.X + 1; g.Player.Y = g.Player.Py = n.Y;
            c.Mats[Shops.MatKey(MonPhoBan.TT_LINH_THACH, false)] = 3;
            var helm = Items.MakeItem(new Rng(2), c.NextId++, c.Sect, 80, 2, "helm"); c.Bag.Add(helm);
            var ring = Items.MakeItem(new Rng(3), c.NextId++, c.Sect, 80, 2, "ring"); c.Bag.Add(ring);
            Assert.IsNull(g.TtLinhWhy(helm)); Assert.IsTrue(g.TtLinh(helm)); Assert.AreEqual(7, helm.Plus, "nón lên thẳng +7");
            Assert.IsNotNull(g.TtLinhWhy(helm), "đã +7");
            Assert.IsNotNull(g.TtLinhWhy(ring), "trang sức không có bảng cường hóa");
            Assert.AreEqual(2, c.Mats[Shops.MatKey(MonPhoBan.TT_LINH_THACH, false)], "tốn một viên");
        }

        [Test]
        public void CuongHoaThatBaiVeKhongDinhHonGiuCap()
        {
            var g = Smith(); var c = g.C;
            var it = Items.MakeItem(new Rng(5), c.NextId++, c.Sect, 80, 2, "helm"); c.Bag.Add(it);
            // Không định hồn: thất bại từ +1..+15 về +0
            bool f = false; for (int i = 0; i < 300 && !f; i++) { it.Plus = 8; if (g.Enhance(it) == "fail") { f = true; Assert.AreEqual(0, it.Plus); } }
            Assert.IsTrue(f);
            f = false; for (int i = 0; i < 300 && !f; i++) { it.Plus = 3; if (g.Enhance(it) == "fail") { f = true; Assert.AreEqual(0, it.Plus, "cấp thấp cũng về +0 như engine"); } }
            Assert.IsTrue(f);
            // Định hồn +7 ở Thợ rèn: tốn một viên, thất bại từ +7 trở lên về +7, dưới +7 vẫn về +0
            c.Mats[Shops.MatKey(TrangBiBoCt.DINH_HON, false)] = 1;
            Assert.IsNull(g.SoulWhy(it, false)); Assert.IsTrue(g.Soul(it, false)); Assert.IsTrue(KimXa.HasDh(it, KimXa.DH7));
            Assert.AreEqual(0, c.Mats[Shops.MatKey(TrangBiBoCt.DINH_HON, false)]); Assert.IsNotNull(g.SoulWhy(it, false), "đã định hồn");
            f = false; for (int i = 0; i < 300 && !f; i++) { it.Plus = 9; if (g.Enhance(it) == "fail") { f = true; Assert.AreEqual(7, it.Plus); } }
            Assert.IsTrue(f);
            f = false; for (int i = 0; i < 300 && !f; i++) { it.Plus = 5; if (g.Enhance(it) == "fail") { f = true; Assert.AreEqual(0, it.Plus); } }
            Assert.IsTrue(f);
            Assert.AreEqual(0, Items.FailTo(new Item { Slot = "helm", Dh = KimXa.DH10 }, 9), "Đại Định Hồn chỉ giữ từ +10");
            Assert.AreEqual(10, Items.FailTo(new Item { Slot = "helm", Dh = KimXa.DH10 }, 12));
        }

        [Test]
        public void TrenMuoiLamGiuCapVaBaoHiem()
        {
            var g = Smith(); var c = g.C;
            var w = Items.MakeItem(new Rng(7), c.NextId++, c.Sect, 80, 2, "weapon"); c.Bag.Add(w);
            var ring = Items.MakeItem(new Rng(8), c.NextId++, c.Sect, 80, 2, "ring"); c.Bag.Add(ring);
            ring.Plus = 15; Assert.AreEqual("no", g.Enhance(ring), "trang sức dừng ở +15");
            w.Plus = 15; int fails = 0; string r;
            while ((r = g.Enhance(w)) == "fail") { fails++; Assert.AreEqual(15, w.Plus, "thất bại giữ cấp"); Assert.AreEqual(fails, g.EnhPts(w)); }
            Assert.AreEqual("ok", r); Assert.AreEqual(16, w.Plus);
            Assert.LessOrEqual(fails, Items.ENH_PITY[0], "đủ 15 lần thất bại thì lần kế chắc chắn thành công");
            Assert.AreEqual(0, g.EnhPts(w), "lên cấp thì xóa điểm");
            w.Plus = 19; fails = 0; while (g.Enhance(w) == "fail") fails++;
            Assert.AreEqual(20, w.Plus); Assert.LessOrEqual(fails, Items.ENH_PITY[4]);
            Assert.AreEqual("no", g.Enhance(w), "tối đa +20");
        }
    }
}
