// Cửa hàng Chìa Khóa Vàng, Cường Hóa Quyển 12–15, Thần Binh Các trưởng lão, gọi hào kiệt Lương Sơn (docs/thiet-ke/chia-khoa-vang.md,
// docs/thiet-ke/boss-hoang-kim.md mục 10): số theo server, cường hóa an toàn giữ cấp, đổi bộ 4 trừ đủ giá, gọi hào kiệt ra rương của người gọi.
using System;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class ChiaVangTests
    {
        bool jx2Was;
        [SetUp] public void Jx2() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;

        static double Ms(int y, int mo, int d, int h = 12) => new DateTimeOffset(y, mo, d, h, 0, 0, TimeSpan.FromHours(7)).ToUnixTimeMilliseconds();
        static Game Hero(double lvl = 90)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 3);
            Assert.IsTrue(g.TestBoost("vodang", "daogia")); c.Lvl = lvl; c.Epoch = Ms(2026, 12, 15); g.Refresh();
            return g;
        }
        static double Have(Game g, string id) => g.GoodsHave(id, true) + g.GoodsHave(id, false);
        static void Give(Game g, string id, double n) => g.C.Mats[Shops.MatKey(id, false)] = n;
        static void At(Game g, string npcId)
        {
            var n = World.Npc(npcId); Assert.IsNotNull(n, npcId);
            g.Enter(n.Map, new Pt(n.X + 1, n.Y)); g.Player.X = g.Player.Px = n.X + 1; g.Player.Y = g.Player.Py = n.Y;
        }
        static void Run(Game g, double secs) { for (int i = 0; i < Math.Round(secs / 0.05); i++) { g.Tick(0.05); g.Events.Clear(); } }

        [Test]
        public void DuLieuTheoServer()
        {
            // gold_key_shop: quyển 12–15 giá 3, 6, 5, 6 chìa; tbAwardSet tổng 100, Mảnh Bạch Kim 33
            Assert.AreEqual(new[] { 3.0, 6, 5, 6 }, ChiaVang.SHOP.Select(s => s.Keys).ToArray());
            Assert.AreEqual(100, ChiaVang.DRAW.Sum(d => d.W)); Assert.AreEqual(33, ChiaVang.DRAW.First(d => d.Id == MonThuong.MANH_BACH_KIM).W);
            Assert.AreEqual(5e6, ChiaVang.DRAW_XP);
            Assert.AreEqual(ChiaVang.Q12, ChiaVang.QuyenFor(12)); Assert.AreEqual(ChiaVang.Q15, ChiaVang.QuyenFor(15)); Assert.IsNull(ChiaVang.QuyenFor(11)); Assert.IsNull(ChiaVang.QuyenFor(16));
            // Chìa Khóa Vàng của cửa hàng là món 2/1/30133 game đã có (NgoiSao.KEY_VANG)
            Assert.AreEqual("Chìa Khóa Vàng", ItemLooks.Goods(NgoiSao.KEY_VANG).Name);
            // Ô atlas trong dải 585 tới 599 (Xuyên Vân Tiễn dùng chung tranh Pháo hoa đưa tin)
            foreach (var kv in ChiaVang.LOOKS.Concat(HoangKimGoi.LOOKS))
            {
                Assert.AreSame(kv.Value, ItemLooks.Goods(kv.Key), kv.Key);
                if (kv.Key != HoangKimGoi.XVT) Assert.That(Jx2Goods.Cell(kv.Value.Art), Is.InRange(585, 599), kv.Key);
            }
            // Hào kiệt: Boss Trung tổng 1000, Tiểu Boss tổng 10000; chọn 6, 60, 934 trên 1000
            Assert.AreEqual(12, HoangKimGoi.MID.Length); Assert.AreEqual(1000, HoangKimGoi.MID.Sum(b => b.W));
            Assert.AreEqual(22, HoangKimGoi.SMA.Length); Assert.AreEqual(10000, HoangKimGoi.SMA.Sum(b => b.W));
            Assert.AreEqual(1000, HoangKimGoi.W_GOLD + HoangKimGoi.W_MID + HoangKimGoi.W_SMA);
            // Ngự Các bày Xuyên Vân Tiễn, túi chìa khóa; Thần Binh Các trưởng lão ở Tương Dương
            foreach (var id in new[] { HoangKimGoi.XVT_NHO, HoangKimGoi.XVT_LON, HoangKimGoi.KEY_BAO_10, HoangKimGoi.KEY_BAO_50 }) { CollectionAssert.Contains(Shops.NGU_CAC_GOODS, id); Assert.Greater(Shops.LsTOf(id), 0, id); }
            var npc = World.Npc(ThanBinhCac.NPC); Assert.AreEqual(ThanBinhCac.ROLE, npc.Role); Assert.AreEqual("jx350", npc.Map);
        }

        [Test]
        public void CuaHangChiaKhoaVang()
        {
            var g = Hero(); Give(g, NgoiSao.KEY_VANG, 20);
            Assert.IsNotNull(g.CkvShopWhy(0), "phải đứng gần Lễ quan");
            At(g, NgoiSao.NPC);
            Assert.IsTrue(g.CkvShop(0)); Assert.AreEqual(17, Have(g, NgoiSao.KEY_VANG)); Assert.AreEqual(1, Have(g, ChiaVang.Q12));
            Assert.IsTrue(g.CkvShop(3)); Assert.AreEqual(11, Have(g, NgoiSao.KEY_VANG)); Assert.AreEqual(1, Have(g, ChiaVang.Q15));
            double before = ChiaVang.DRAW.Sum(d => Have(g, d.Id)), lv = g.C.Lvl, xp = g.C.Xp;
            Assert.AreEqual(10, g.CkvDraw(20), "mỗi lần bấm tối đa 10 chìa");
            Assert.AreEqual(1, Have(g, NgoiSao.KEY_VANG)); Assert.AreEqual(before + 10, ChiaVang.DRAW.Sum(d => Have(g, d.Id)));
            Assert.IsTrue(g.C.Lvl > lv || g.C.Xp > xp, "có kinh nghiệm");
            Give(g, NgoiSao.KEY_VANG, 2); Assert.IsNotNull(g.CkvShopWhy(1), "quyển 13 cần 6 chìa");
        }

        [Test]
        public void CuongHoaAnToanGiuCap()
        {
            var g = Hero(); var c = g.C; At(g, "jx100_38");
            var it = Items.MakeItem(new Rng(5), c.NextId++, c.Sect, 80, 2, "helm"); c.Bag.Add(it);
            c.Money = 1e12; c.Iron = 1e9; Give(g, ChiaVang.Q12, 200);
            it.Plus = 10; Assert.IsNotNull(g.SafeWhy(it), "+11 không có quyển"); Assert.AreEqual("no", g.Enhance(it, true));
            int fails = 0, oks = 0;
            for (int i = 0; i < 150 && fails < 5; i++)
            {
                it.Plus = 11; double q = Have(g, ChiaVang.Q12); var r = g.Enhance(it, true);
                Assert.AreEqual(q - 1, Have(g, ChiaVang.Q12), "mỗi lần thử tốn 1 quyển");
                if (r == "fail") { fails++; Assert.AreEqual(11, it.Plus, "thất bại giữ nguyên cấp"); } else { oks++; Assert.AreEqual(12, it.Plus); }
            }
            Assert.AreEqual(5, fails);
            // Cường hóa thường lên +12 thất bại thì về +0 (luật VNG), đã Đại Định Hồn thì về +10
            Give(g, ChiaVang.Q12, 0); bool dropped = false;
            for (int i = 0; i < 150 && !dropped; i++) { it.Plus = 11; if (g.Enhance(it) == "fail") { dropped = true; Assert.AreEqual(0, it.Plus); } }
            Assert.IsTrue(dropped);
            it.Dh = KimXa.DH10; dropped = false;
            for (int i = 0; i < 150 && !dropped; i++) { it.Plus = 11; if (g.Enhance(it) == "fail") { dropped = true; Assert.AreEqual(10, it.Plus); } }
            Assert.IsTrue(dropped);
        }

        [Test]
        public void ThanBinhCacDoiBo4()
        {
            if (!Jx2Items.LoadDefault()) Assert.Ignore("chưa có Jx2Data/items.tsv");
            var g = Hero(); var c = g.C; At(g, ThanBinhCac.NPC);
            var shop = g.ShopOf(ThanBinhCac.NPC); Assert.IsNotNull(shop);
            Assert.IsTrue(shop.Wares.Length >= 6 && shop.Wares.All(w => { var t = Jx2Items.Get(w.T); return t.Line == "sm" && t.LTier == 4 && t.Branch == c.Branch; }), "bộ 4 của lưu phái");
            var t0 = shop.Wares[0].T;
            Assert.IsNotNull(g.BuyWareWhy(ThanBinhCac.NPC, t0), "thiếu lệnh");
            Give(g, SuGia.HKL, 1000); Give(g, Jx2Books.K_NU_OA, 3); c.Money = TrangBiBo.Money(2500); c.Sumon.Spend = 2500; c.Sumon.Pts = 12000;
            Assert.IsNull(g.BuyWareWhy(ThanBinhCac.NPC, t0));
            var it = g.BuyWare(ThanBinhCac.NPC, t0); Assert.IsNotNull(it); Assert.IsTrue(it.Bind == true, "món đổi được khóa");
            Assert.AreEqual(1, Have(g, SuGia.HKL)); Assert.AreEqual(1, Have(g, Jx2Books.K_NU_OA)); Assert.AreEqual(500, c.Sumon.Spend); Assert.AreEqual(12000, c.Sumon.Pts);
            Assert.AreEqual(TrangBiBo.Money(500), c.Money, 1e-6);
        }

        [Test]
        public void GoiHaoKiet()
        {
            var g = Hero(); var c = g.C; g.Enter("jx507", new Pt(HoangKimGen.POS[0], HoangKimGen.POS[1]));
            Give(g, HoangKimGoi.TIN_VAT, 18);
            Assert.IsNull(g.HgSummonWhy(HoangKimGoi.TIN_VAT));
            Assert.IsTrue(g.UseGoods(HoangKimGoi.TIN_VAT)); Assert.AreEqual(9, Have(g, HoangKimGoi.TIN_VAT)); Assert.AreEqual(1, g.HgTinUsed);
            // HkOn tắt nên không ra Boss Đại Hoàng Kim: một hào kiệt Boss Trung hay Tiểu Boss đứng ngay chỗ gọi
            Assert.AreEqual(1, g.Hgs.Count); var s = g.Hgs[0]; Assert.IsNotNull(s.Boss);
            Assert.IsTrue(g.HgCd > 0); c.Mats[HoangKimGoi.K_CD] = c.Epoch - 121e3; Assert.AreEqual(HoangKimGoi.WHY_BUSY, g.HgSummonWhy(HoangKimGoi.TIN_VAT));
            Run(g, 0.2); var body = g.HgBody(s); Assert.IsNotNull(body); Assert.AreEqual(s.Mid ? 300000 : 200000, body.St.HpMax);
            // Hạ hào kiệt: rương của người gọi rơi ngay chỗ đứng, mở ra 10 hay 20 Mật Bảo Rương
            body.Hp = 0; Run(g, 0.2);
            Assert.AreEqual(1, g.Hgs.Count); var box = g.Hgs[0]; Assert.IsNull(box.Boss);
            Run(g, 0.2); var near = g.HgNearBox(); Assert.IsNotNull(near); Assert.IsNull(g.HgOpenWhy(near.Id));
            double mbr = Have(g, HoangKim.MBR); Assert.IsTrue(g.HgOpen(near.Id));
            Assert.AreEqual(mbr + (s.Mid ? HoangKim.MBR_B : HoangKim.MBR_A), Have(g, HoangKim.MBR)); Assert.AreEqual(0, g.Hgs.Count);
            // Chờ 120 giây mới gọi tiếp; mỗi ngày 5 lần tín vật; chỉ dùng ở ba map quanh Phượng Tường
            Assert.IsNull(g.HgSummonWhy(HoangKimGoi.TIN_VAT));
            c.Mats[HoangKimGoi.K_TIN_N] = 5; Assert.IsNotNull(g.HgSummonWhy(HoangKimGoi.TIN_VAT));
            Give(g, HoangKimGoi.XVT_LON, 1); Assert.IsTrue(g.UseGoods(HoangKimGoi.XVT_LON)); Assert.AreEqual(10, Have(g, HoangKimGoi.XVT));
            Assert.IsNull(g.HgSummonWhy(HoangKimGoi.XVT), "Xuyên Vân Tiễn không giới hạn lần");
            Give(g, HoangKimGoi.KEY_BAO_50, 1); Assert.IsTrue(g.UseGoods(HoangKimGoi.KEY_BAO_50)); Assert.AreEqual(50, Have(g, HoangKim.KEY));
            g.Enter("jx100", null); Assert.AreEqual(HoangKimGoi.WHY_MAP, g.HgSummonWhy(HoangKimGoi.XVT));
        }

        [Test]
        public void GoiRaBossDaiHoangKim()
        {
            // HkOn bật, 12 giờ: dò hạt giống cho tới khi một lần gọi trúng Boss Đại Hoàng Kim (6/1000), boss ra ở chỗ ra của map, rương Hoàng Kim ở chỗ gọi
            for (int k = 0; k < 1500; k++)
            {
                var g = Hero(); var c = g.C; g.HkOn = true; c.Clock = k * 7.3; g.Enter("jx504", new Pt(HoangKimGen.POS[2], HoangKimGen.POS[3]));
                Give(g, HoangKimGoi.XVT, 1); Assert.IsTrue(g.HgSummonUse(HoangKimGoi.XVT));
                if (g.Hk == null || !g.Hk.Live) continue;
                Assert.AreEqual("jx504", g.Hk.Map); Assert.IsTrue(g.Hk.Key < 0);
                Assert.IsTrue(g.Hgs.Exists(s => s.Box == HoangKimGoi.BOX_E));
                return;
            }
            Assert.Inconclusive("1.500 hạt giống không trúng Boss Đại Hoàng Kim");
        }
    }
}
