// Truy nã (chủ dự án 25/12/2026, Economy.BOUNTY_*): không giới hạn số lần mỗi ngày (26/12/2026), bộ đếm về 0 lúc 00:00 và lệnh dở qua
// nửa đêm tính cho ngày mới; lần bội của 5 phải hạ 20 × số lần con và thêm 22 bạc × số lần, kinh nghiệm bằng số con phải hạ nhân kinh
// nghiệm một con quái cùng cấp; auto tự làm truy nã (Bot.Hunt), dừng khi người chơi tự đi.
using System;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class TruyNaTests
    {
        static Game NewGame(double lvl = 30)
        {
            var c = Chars.NewChar("Thử", new NewLook { Species = "cao" }, BotConfig.DefaultBot(), Economy.SIM_EPOCH);
            var g = new Game(c, 3); c.Lvl = lvl; g.Refresh(); return g;
        }
        /// <summary>Đứng cạnh Bổ đầu của thành đang đứng (không có thì của thành đầu)</summary>
        static void AtBounty(Game g)
        {
            var n = World.NpcOfRole(g.Map.Def.Id, "bounty") ?? World.NpcOfRole(World.HOME, "bounty");
            if (g.Map.Def.Id != n.Map) g.Enter(n.Map);
            g.Player.X = n.X; g.Player.Y = n.Y + 1;
        }
        static double NextMidnight(Game g) => (Economy.DayOf(g.C.Epoch) + 1) * 86400e3 - Economy.TZ_OFFSET_H * 3600e3;

        [Test]
        public void KhongGioiHanLanMoiNgayVaLenhLon()
        {
            var g = NewGame(); var c = g.C;
            Assert.AreEqual(Economy.Vang(1) + Economy.Bac(76), Economy.Bac(22 * 50), "lần 50 thêm 1.100 bạc, tức 1 vàng 76 bạc");
            // Không giới hạn số lần mỗi ngày (chủ dự án 26/12/2026): quá lần 50 vẫn nhận được, lần lớn vẫn theo bội của 5
            for (int a = 1; a <= 55; a++)
            {
                AtBounty(g); Assert.IsTrue(g.AcceptBounty(), "lần " + a); Assert.AreEqual(a, g.BountyNth());
                var b = c.Bounty;
                if (a % 5 == 0) Assert.AreEqual(20 * a, b.Need, "lần lớn " + a + " hạ 20 × số lần");
                else Assert.That(b.Need, Is.InRange(20, 30), "lần " + a);
                b.N = b.Need; var r = g.BountyReward();
                // Chủ dự án 28/12/2026: kinh nghiệm nhân 1,15
                Assert.AreEqual(Js.Round(World.MobXpAt(c.Lvl) * b.Need * 1.15), r.Xp, "kinh nghiệm lần " + a);
                // Chủ dự án 27/12/2026: lệnh thường gấp ba tiền, lệnh lớn thêm 30% tiền cùng 5 hộp nguyên liệu, 50 điểm luyện, 3 Điểm Tiếu Y. Chủ dự án
                // 28/12/2026: mỗi lệnh 2 linh thạch, lệnh lớn thứ a được max(floor(1 + a / 20), 4)
                bool big = a % 5 == 0;
                Assert.AreEqual(Js.Round((40 + 26 * c.Lvl + (big ? Economy.Bac(22 * a) : 0)) * (big ? 1.3 : 3)), r.Money, "tiền lần " + a);
                Assert.AreEqual(big ? Math.Max(Math.Floor(1 + a / 20.0), 4) : 2, r.LsT, "linh thạch lần " + a);
                Assert.IsTrue(big ? r.Boxes == 5 && r.TuVi == 50 && r.TieuY == 3 : r.Boxes == 0 && r.TuVi == 0 && r.TieuY == 0, "quà thêm lần " + a);
                double m0 = c.Money, lst0 = c.LsT, tv0 = c.TuVi, ty0 = c.Mats[ThoiTrang.K_PTS], bx0 = g.GoodsHave(SuKienThang.HOP, false);
                Assert.IsTrue(g.TurnInBounty()); Assert.AreEqual(m0 + r.Money, c.Money);
                Assert.AreEqual(lst0 + r.LsT, c.LsT); Assert.AreEqual(Math.Min(g.TuViMax, tv0 + r.TuVi), c.TuVi); Assert.AreEqual(ty0 + r.TieuY, c.Mats[ThoiTrang.K_PTS]);
                Assert.AreEqual(bx0 + r.Boxes, g.GoodsHave(SuKienThang.HOP, false), "hộp đúng số, không nhân ba");
                Assert.AreEqual(a, g.BountyToday()); Assert.AreEqual(0, g.BountyNth(), "trả xong thì xóa thứ tự");
            }
            // Qua 00:00 giờ Việt Nam: đếm lại từ lần 1
            double mid = NextMidnight(g);
            c.Epoch = mid - 1000; Assert.AreEqual(55, g.BountyToday(), "23:59:59 vẫn là hôm nay");
            c.Epoch = mid + 1000; Assert.AreEqual(0, g.BountyToday()); Assert.IsNull(g.BountyWhy());
            AtBounty(g); Assert.IsTrue(g.AcceptBounty()); Assert.AreEqual(1, g.BountyNth());
            // Hai ví dụ chủ dự án đưa: lệnh 10 được 4 linh thạch, lệnh 100 được 6
            Assert.AreEqual(4, Economy.BountyLsT(10, true)); Assert.AreEqual(6, Economy.BountyLsT(100, true)); Assert.AreEqual(2, Economy.BountyLsT(7, false));
        }

        [Test]
        public void LenhDoQuaNuaDemTinhChoNgayMoi()
        {
            // Lệnh lần 37 của ngày n mà 00:02 ngày n+1 mới xong: không bị hủy, trả thì tính là lần 1 của ngày n+1 (chủ dự án 26/12/2026)
            var g = NewGame(); var c = g.C;
            c.Mats[Economy.K_BOUNTY_DAY] = Economy.DayOf(c.Epoch); c.Mats[Economy.K_BOUNTY_N] = 36;
            AtBounty(g); Assert.IsTrue(g.AcceptBounty()); Assert.AreEqual(37, g.BountyNth());
            c.Epoch = NextMidnight(g) + 2 * 60e3;
            for (int i = 0; i < 20; i++) { g.Tick(0.05); g.Events.Clear(); }
            Assert.IsTrue(c.Bounty.On, "qua nửa đêm mà lệnh đang làm bị hủy");
            Assert.AreEqual(0, g.BountyToday(), "qua nửa đêm bộ đếm về 0");
            c.Bounty.N = c.Bounty.Need; AtBounty(g); Assert.IsTrue(g.TurnInBounty());
            Assert.AreEqual(1, g.BountyToday(), "trả sau nửa đêm tính là lần 1 của ngày mới");
            AtBounty(g); Assert.IsTrue(g.AcceptBounty()); Assert.AreEqual(2, g.BountyNth());
        }

        [Test]
        public void LenhNhanTuBanCuKhongTinhLaLenhLon()
        {
            var g = NewGame(); var c = g.C;
            AtBounty(g); Assert.IsTrue(g.AcceptBounty());
            // Save cũ: lệnh nhận trước khi có giới hạn ngày không có thứ tự, thưởng như lệnh thường và vẫn tính một lần hôm nay
            c.Mats.Delete(Economy.K_BOUNTY_NTH); c.Bounty.N = c.Bounty.Need;
            Assert.AreEqual(Js.Round((40 + 26 * c.Lvl) * 3), g.BountyReward().Money); Assert.AreEqual(0, g.BountyReward().Boxes);
            Assert.IsTrue(g.TurnInBounty()); Assert.AreEqual(1, g.BountyToday());
        }

        [Test]
        public void AutoTuLamTruyNaRoiDungKhiTuDi()
        {
            var c = Chars.SimChar("Bổ khoái", BotConfig.DefaultBot(), "tho"); c.Bot.AutoQuest = false; var g = new Game(c, 7);
            c.Lvl = 20; Assert.IsTrue(g.TestBoost("duonggia")); c.Lvl = 20; g.Refresh();
            var b = new LacKiem.Bot.Bot(g);
            Assert.IsNull(b.StartHunt()); Assert.IsTrue(b.On && b.Hunt);
            int stuck = 0;
            for (int i = 0; i < 72000 * 2 && g.BountyToday() < 2; i++)
            {
                g.Tick(0.05); b.Tick(0.05);
                foreach (var e in g.Events) { b.OnEvent(e); if (e is LogEvent l && l.Text.StartsWith("Bị kẹt", StringComparison.Ordinal)) stuck++; }
                g.Events.Clear();
            }
            Assert.GreaterOrEqual(g.BountyToday(), 2, "auto chạy 2 giờ mà chưa trả đủ 2 lệnh truy nã (đang: " + b.Status + ")");
            Assert.IsTrue(b.Hunt, "auto tự dừng truy nã giữa chừng"); Assert.LessOrEqual(stuck, 1, "auto bị kẹt khi làm truy nã");
            // Người chơi tự di chuyển: dừng hẳn, không chỉ nhường tay lái
            b.Moved(); Assert.IsFalse(b.Hunt); Assert.IsFalse(b.On);
            // Không giới hạn số lần mỗi ngày (26/12/2026): đã trả 60 lần hôm nay vẫn bắt đầu được
            c.Bounty.On = false; c.Mats[Economy.K_BOUNTY_DAY] = Economy.DayOf(c.Epoch); c.Mats[Economy.K_BOUNTY_N] = 60;
            Assert.IsNull(b.StartHunt()); Assert.IsTrue(b.On && b.Hunt);
        }
    }
}
