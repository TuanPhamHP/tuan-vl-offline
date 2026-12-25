// Truy nã (chủ dự án 25/12/2026, Economy.BOUNTY_*): mỗi ngày trả tối đa 50 lần, lần bội của 5 phải hạ 20 × số lần con và thêm
// 22 bạc × số lần, kinh nghiệm bằng số con phải hạ nhân kinh nghiệm một con quái cùng cấp; auto tự làm truy nã (Bot.Hunt), dừng khi
// người chơi tự đi hay đã đủ lượt trong ngày.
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
        public void NamMuoiLanMoiNgayVaLenhLon()
        {
            var g = NewGame(); var c = g.C;
            Assert.AreEqual(Economy.Vang(1) + Economy.Bac(76), Economy.Bac(22 * 50), "lần 50 thêm 1.100 bạc, tức 1 vàng 76 bạc");
            for (int a = 1; a <= Economy.BOUNTY_DAY; a++)
            {
                AtBounty(g); Assert.IsTrue(g.AcceptBounty(), "lần " + a); Assert.AreEqual(a, g.BountyNth());
                var b = c.Bounty;
                if (a % 5 == 0) Assert.AreEqual(20 * a, b.Need, "lần lớn " + a + " hạ 20 × số lần");
                else Assert.That(b.Need, Is.InRange(20, 30), "lần " + a);
                b.N = b.Need; var r = g.BountyReward();
                Assert.AreEqual(Js.Round(World.MobXp(c.Lvl) * b.Need), r.Xp, "kinh nghiệm lần " + a);
                Assert.AreEqual(40 + 26 * c.Lvl + (a % 5 == 0 ? Economy.Bac(22 * a) : 0), r.Money, "tiền lần " + a);
                double m0 = c.Money; Assert.IsTrue(g.TurnInBounty()); Assert.AreEqual(m0 + r.Money, c.Money);
                Assert.AreEqual(a, g.BountyToday()); Assert.AreEqual(0, g.BountyNth(), "trả xong thì xóa thứ tự");
            }
            AtBounty(g); Assert.IsFalse(g.AcceptBounty(), "lần thứ 51 trong ngày");
            StringAssert.Contains("đủ 50", g.BountyWhy());
            // Qua 00:00 giờ Việt Nam: đếm lại từ lần 1
            double mid = NextMidnight(g);
            c.Epoch = mid - 1000; Assert.AreEqual(50, g.BountyToday(), "23:59:59 vẫn là hôm nay");
            c.Epoch = mid + 1000; Assert.AreEqual(0, g.BountyToday()); Assert.IsNull(g.BountyWhy());
            Assert.IsTrue(g.AcceptBounty()); Assert.AreEqual(1, g.BountyNth());
        }

        [Test]
        public void LenhNhanTuBanCuKhongTinhLaLenhLon()
        {
            var g = NewGame(); var c = g.C;
            AtBounty(g); Assert.IsTrue(g.AcceptBounty());
            // Save cũ: lệnh nhận trước khi có giới hạn ngày không có thứ tự, thưởng như lệnh thường và vẫn tính một lần hôm nay
            c.Mats.Delete(Economy.K_BOUNTY_NTH); c.Bounty.N = c.Bounty.Need;
            Assert.AreEqual(40 + 26 * c.Lvl, g.BountyReward().Money);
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
            // Đã đủ 50 lần hôm nay thì không bắt đầu được
            c.Bounty.On = false; c.Mats[Economy.K_BOUNTY_DAY] = Economy.DayOf(c.Epoch); c.Mats[Economy.K_BOUNTY_N] = Economy.BOUNTY_DAY;
            StringAssert.Contains("đủ 50", b.StartHunt()); Assert.IsFalse(b.On);
        }
    }
}
