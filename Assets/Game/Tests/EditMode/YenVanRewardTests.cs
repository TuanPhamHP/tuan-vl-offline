// Kiếm Đãng Yến Vân vòng A11, A12: thưởng qua ải (kinh nghiệm theo phần trăm cấp, danh vọng Chiết Xung Xã riêng, tin ải 5) và lật bài (lá
// miễn phí JD_free1 / YXJD_free1, 10 lá Anh Hùng mỗi boss mỗi ngày, lá trả phí chung PearlCardPaid); docs/thiet-ke/kiem-dang-yen-van.md mục 5
using System;
using System.Collections.Generic;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class YenVanRewardTests
    {
        bool jx2Was;
        [SetUp] public void Jx2() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;

        const double DT = 0.05;
        static List<string> logs = new List<string>();
        static void Step(Game g, int n = 1)
        {
            for (int i = 0; i < n; i++)
            {
                g.Player.Hp = g.Player.St.HpMax; foreach (var a in g.Allies) if (a.Hp > 0) a.Hp = a.St.HpMax;
                g.Tick(DT); foreach (var e in g.Events) if (e is LogEvent le) logs.Add(le.Text); g.Events.Clear();
            }
        }

        /// <summary>Đội 4 người đã mở ải st (bản Thường cấp 95, Anh Hùng cấp 100)</summary>
        static Game Open(int st, int mode = YenVan.NORMAL)
        {
            logs.Clear();
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 3);
            Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = mode == YenVan.HERO ? 100 : 95; c.Stat.Time = 3600 * 1000; g.Refresh();
            g.Enter(YenVanGen.TOWN, new Pt(YenVanGen.LAC_PHI[0] + 1, YenVanGen.LAC_PHI[1])); g.FormParty(3, YenVan.ROLE, mode == YenVan.HERO ? 100 : 0);
            Assert.IsTrue(g.EnterYenVan(mode), g.YenVanWhy(mode)); g.Events.Clear();
            var y = g.Dungeon.Yv;
            if (st > 1) { g.Dungeon.Stage = st - 1; y.Phase = "flip"; y.PhaseLeft = 0.05; Step(g, 2); }
            var gd = g.Mobs.Find(m => m.Id == y.GuideId); g.Player.X = g.Player.Px = gd.X + 1; g.Player.Y = g.Player.Py = gd.Y; g.Player.Path.Clear();
            Assert.IsTrue(g.YvOpen()); g.Events.Clear(); return g;
        }
        /// <summary>Hạ hết boss của ải (ải 3 qua bốn pha) cho tới lúc qua ải</summary>
        static void Clear(Game g)
        {
            var y = g.Dungeon.Yv;
            for (int k = 0; k < 6 && y.Phase == "fight"; k++) { foreach (var id in y.Bosses) { var b = g.Mobs.Find(m => m.Id == id); if (b != null) b.Hp = 0; } Step(g, 2); }
            Assert.AreEqual("flip", y.Phase);
        }

        [Test]
        public void QuaAiNhanKinhNghiemVaDanhVong()
        {
            var g = Open(1); var c = g.C; var y = g.Dungeon.Yv;
            double fame0 = c.Mats[YenVan.K_FAME]; c.Fame = 2500; double xp0 = c.Xp, lv0 = c.Lvl;
            Clear(g);
            double want = YenVan.Xp(YenVan.XP_NORMAL[1] * YenVan.RouteK(y.Routes), lv0, c.Rebirth);
            Assert.Greater(want, 0);
            if (c.Lvl == lv0) Assert.AreEqual(xp0 + want, c.Xp, 1e-6, "kinh nghiệm tExp × hệ số lưu phái, quy theo phần trăm cấp");
            // Danh vọng Chiết Xung Xã cộng 4 vào khóa riêng; danh vọng chung đổi không ảnh hưởng
            Assert.AreEqual(fame0 + YenVan.FAME_STAGE, c.Mats[YenVan.K_FAME], 1e-9);
            Assert.IsTrue(logs.Exists(l => l.Contains("Danh vọng Chiết Xung Xã +4")));
            // Ải kế: cộng thêm 4, không chép lại danh vọng chung
            c.Fame = 9000; y.PhaseLeft = 0.05; Step(g, 2); Assert.AreEqual(2, g.Dungeon.Stage);
            var gd = g.Mobs.Find(m => m.Id == y.GuideId); g.Player.X = g.Player.Px = gd.X + 1; g.Player.Y = g.Player.Py = gd.Y; Assert.IsTrue(g.YvOpen());
            Clear(g); Assert.AreEqual(fame0 + 2 * YenVan.FAME_STAGE, c.Mats[YenVan.K_FAME], 1e-9);
        }

        [Test]
        public void QuaAiNamBaoThienHa()
        {
            var g = Open(5); Clear(g);
            Assert.IsTrue(logs.Exists(l => l.StartsWith("Chúc mừng") && l.Contains(YenVan.NAME)), "tin qua ải 5");
        }

        [Test]
        public void LaMienPhiMoiNguoiMotLa()
        {
            var g = Open(1); Clear(g); var f = g.Dungeon.Yv.Flip;
            Assert.IsNotNull(f); Assert.IsTrue(f.FreeOk); Assert.IsNull(g.YvFreeWhy(3));
            Assert.IsTrue(g.YvFreeCard(3)); Assert.AreEqual(3, f.FreeSlot); Assert.IsFalse(string.IsNullOrEmpty(f.Free[3]));
            int shown = 0; for (int i = 0; i < YenVan.CARDS; i++) if (f.Free[i] != null) shown++;
            Assert.AreEqual(1 + g.Allies.Count, shown, "đồng đội lật các ô còn lại");
            StringAssert.Contains("đã lật", g.YvFreeWhy(0)); Assert.IsFalse(g.YvFreeCard(0));
            // Lá của đồng đội ghi tên người lật
            for (int i = 0; i < YenVan.CARDS; i++) if (i != 3 && f.Free[i] != null) Assert.IsTrue(g.Allies.Exists(a => a.Name == f.FreeWho[i]));
        }

        [Test]
        public void AnhHungMuoiLaMoiBossMoiNgay()
        {
            var g = Open(1, YenVan.HERO); var c = g.C;
            c.Mats[YenVan.K_HERO_DAY] = Economy.DayOf(c.Epoch); c.Mats[YenVan.K_HERO_FLIP + 1] = YenVan.HERO_FREE_DAY - 1;
            Assert.AreEqual(1, g.YvHeroFreeLeft(1));
            Clear(g); var f = g.Dungeon.Yv.Flip; Assert.IsTrue(f.Hero); Assert.IsTrue(f.FreeOk);
            Assert.IsTrue(g.YvFreeCard(0)); Assert.AreEqual(0, g.YvHeroFreeLeft(1), "lá thứ 10 của boss hôm nay");
            Assert.AreEqual(YenVan.HERO_FREE_DAY, g.YvHeroFreeLeft(2), "mỗi boss đếm riêng");
            // Ngày đã lật đủ 10 lá của boss ải 1: qua ải không còn lá miễn phí, vẫn có lá trả phí
            var g2 = Open(1, YenVan.HERO); var c2 = g2.C;
            c2.Mats[YenVan.K_HERO_DAY] = Economy.DayOf(c2.Epoch); c2.Mats[YenVan.K_HERO_FLIP + 1] = YenVan.HERO_FREE_DAY; c2.Mats[ThuongHai.TKL] = 2;
            Clear(g2); var f2 = g2.Dungeon.Yv.Flip;
            Assert.IsFalse(f2.FreeOk); StringAssert.Contains("lật hết", g2.YvFreeWhy(0)); Assert.IsFalse(g2.YvFreeCard(0));
            Assert.IsNull(g2.YvPaidWhy(0)); Assert.IsTrue(g2.YvPaidCard(0)); Assert.AreEqual(0, c2.Mats[ThuongHai.TKL], 1e-9);
            // Ngày mới (GMT+7) thì lại đủ 10 lá
            c.Epoch += 86400e3; Assert.AreEqual(YenVan.HERO_FREE_DAY, g.YvHeroFreeLeft(1));
        }

        [Test]
        public void LaTraPhiDungChungLenhThuongHaiChau()
        {
            var g = Open(1); var c = g.C; Assert.IsFalse(ThuongHai.Open(c), "cấp 95 chưa mở Thương Hải Châu");
            Clear(g); var f = g.Dungeon.Yv.Flip;
            StringAssert.Contains("Thiên Kiêu Lệnh", g.YvPaidWhy(0), "chưa có lệnh");
            c.Mats[Shops.LOCK + ThuongHai.TKL] = 4;
            Assert.IsTrue(g.YvPaidCard(5)); Assert.IsFalse(string.IsNullOrEmpty(f.Paid[5])); Assert.AreEqual(2, c.Mats[Shops.LOCK + ThuongHai.TKL], 1e-9);
            Assert.AreEqual(ThuongHai.PAID_MAX - 1, g.PaidLeft); StringAssert.Contains("đã lật", g.YvPaidWhy(5));
            // Bảng YXJD_IB1 của bản Anh Hùng: Túi Đá Quý Cấp 3 đổi thành Đá quý cấp 4, phần trăm giữ nguyên
            var hero = YenVan.PaidGoodsHero(); double a = 0, b = 0;
            foreach (var x in hero) a += x.Pct; foreach (var x in ThuongHai.CARD_PAID_GOODS) b += x.Pct;
            Assert.AreEqual(b, a, 1e-9); Assert.IsTrue(Array.Exists(hero, x => x.Name == YenVan.HERO_PAID_SWAP)); Assert.IsFalse(Array.Exists(hero, x => x.Name == "Túi Đá Quý Cấp 3"));
            // Hai quyển dùng id của vòng A14
            Assert.IsTrue(Array.Exists(ThuongHai.CARD_FREE_GOODS, x => x.Id == "thai_nhat_dong_quyen"));
            Assert.IsTrue(Array.Exists(ThuongHai.CARD_PAID_GOODS, x => x.Id == "thai_nhat_thiet_quyen"));
            Assert.IsTrue(Array.Exists(YenVan.CARD_FREE_HERO_GOODS, x => x.Id == "thai_nhat_dong_quyen"));
        }

        [Test]
        public void LaRaMonCoTheMonThiNhanDuoc()
        {
            // Món của boss thế giới (Đồng Tế Chi Nguyện, Cổ Kim Thạch) có thẻ món ở WorldBoss.GOODS chứ không ở ItemLooks.GOODS_LOOKS: lá vẫn cho nhận
            Assert.IsTrue(Game.CardHasGoods("dong_te_chi_nguyen")); Assert.IsTrue(Game.CardHasGoods("co_kim_thach")); Assert.IsFalse(Game.CardHasGoods(null));
            foreach (var t in new[] { ThuongHai.CARD_FREE_GOODS, ThuongHai.CARD_PAID_GOODS, YenVan.CARD_FREE_HERO_GOODS })
                foreach (var x in t) if (x.Id != null) Assert.IsTrue(Game.CardHasGoods(x.Id), x.Name + " có id mà không có thẻ món");
            // Lật nhiều lá trả phí: lá báo "game chưa có" chỉ là món chưa có id; món có id thì vào hành trang
            var g = Open(1); var c = g.C; Clear(g); c.Mats[ThuongHai.TKL] = 2 * 600; logs.Clear();
            var named = new HashSet<string>(); foreach (var x in ThuongHai.CARD_PAID_GOODS) if (x.Id == null) named.Add(x.Name);
            for (int i = 0; i < 600; i++)
            {
                if (g.PaidLeft <= 0) { g.Dungeon.Stage = g.Dungeon.Stage % YenVan.LAST + 1; if (g.PaidLeft <= 0) g.Dungeon.Stage++; }
                Assert.IsTrue(g.PearlCardPaid(), g.PearlCardPaidWhy());
                foreach (var e in g.Events) if (e is LogEvent le) logs.Add(le.Text); g.Events.Clear();
            }
            foreach (var l in logs)
                if (l.Contains("game chưa có món này")) { string nm = l.Substring("Lật bài: ra ".Length).Replace(" (game chưa có món này).", ""); Assert.IsTrue(named.Contains(nm), nm); }
            Assert.IsTrue(logs.Exists(l => l.StartsWith("Lật bài: nhận")), "có lá ra món nhận được");
        }

        [Test]
        public void HetGioQuaAiThiMatLaChuaLat()
        {
            var g = Open(1); Clear(g); var y = g.Dungeon.Yv;
            y.PhaseLeft = 0.05; Step(g, 2);
            Assert.AreEqual("prep", y.Phase); Assert.AreEqual(2, g.Dungeon.Stage); Assert.IsNull(y.Flip);
            StringAssert.Contains("sau khi qua ải", g.YvFreeWhy(0));
        }

        [Test]
        public void AutoLatLaMienPhi()
        {
            var g = Open(1); var bot = new LacKiem.Bot.Bot(g); bot.Start(); g.Events.Clear();
            Clear(g); var f = g.Dungeon.Yv.Flip;
            for (int i = 0; i < 120 && f.FreeSlot < 0; i++) { g.Player.Hp = g.Player.St.HpMax; g.Tick(DT); bot.Tick(DT); g.Events.Clear(); }
            Assert.GreaterOrEqual(f.FreeSlot, 0, "auto lật lá miễn phí");
            int paid = 0; for (int i = 0; i < YenVan.CARDS; i++) if (f.Paid[i] != null) paid++;
            Assert.AreEqual(0, paid, "auto không lật lá trả phí");
        }
    }
}
