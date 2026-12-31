// Buff Nga Mi cho bot chiến trường hai phe (Sim/Game.ChienTruong.NgaMi.cs, chủ dự án chốt 31/12/2026, docs/thiet-ke/buff-nga-mi.md mục 9): bot có
// bộ não nhận các chiêu tăng sức của nút Nga Mi Phật gia lúc vào trận và mỗi lần hồi sinh, theo cấp, hạng đồ của bot; hết thì tự làm mới.
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class ChienTruongNgaMiTests
    {
        const double DT = 0.05;
        [SetUp] public void Jx2World() => World.JX2_ONLY = true;
        [TearDown] public void Legacy() => World.JX2_ONLY = false;
        static void Run(Game g, double sec) { for (int i = 0; i < sec / DT; i++) { g.Tick(DT); g.Events.Clear(); } }

        static Game Fight()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Lvl = 80; c.Sect = "vodang"; c.Branch = "daogia"; c.Side = Points.SIDE_TONG;
            c.Skills = new JsMap<double> { [Skills.Basic("vodang", "daogia").Id] = 1 };
            var g = new Game(c, 13); g.Enter(World.HubOf(ChienTruong.MAP)); g.Refresh();
            Assert.IsTrue(g.EnterBattle(), g.BattleWhy());
            return g;
        }

        static int NmCount(Actor a) => a.Buffs.Count(b => b.Src == NgaMi.BOT_SRC && NgaMi.BUFFS.Contains(b.Id));

        [Test]
        public void BotHaiPheCoBuffNgaMi()
        {
            var g = Fight();
            var bots = g.Allies.Concat(g.Mobs.Where(m => m.Kind == "bf")).Where(a => g.PkMindOf(a) != null).ToList();
            Assert.Greater(bots.Count, 10);
            Assert.IsTrue(bots.Any(a => a.Kind == "ally") && bots.Any(a => a.Kind == "bf"));
            foreach (var a in bots) Assert.Greater(NmCount(a), 1, a.Name + " chưa có buff Nga Mi lúc vào trận");
            // Bất Diệt Tâm Pháp tăng giới hạn sinh lực: vào trận vẫn đầy máu theo giới hạn mới
            var bd = bots.FirstOrDefault(a => a.Buffs.Any(b => b.Src == NgaMi.BOT_SRC && b.HpMaxP > 0));
            if (bd != null) { Assert.Greater(bd.HpBuffK, 1); Assert.AreEqual(bd.St.HpMax, bd.Hp, 1e-6); }
        }

        [Test]
        public void HangCaoBuffManhHon()
        {
            var g = Fight();
            var lo = g.BfNmPreview(80, 0); var hi = g.BfNmPreview(80, 2);
            Assert.Greater(lo.Buffs.Count, 1); Assert.GreaterOrEqual(hi.Buffs.Count, lo.Buffs.Count);
            Assert.Greater(hi.Pow, lo.Pow, "hạng đồ cao thì Nga Mi buff mạnh hơn");
            Assert.IsTrue(lo.Buffs.All(b => b.Src == NgaMi.BOT_SRC && b.Good));
        }

        /// <summary>
        /// Chủ dự án chốt 31/12/2026: nhiều bot hạng cao hơn (DoSat.ProfileTier theo chăm cày, hiếu chiến; quỹ giang hồ nâng cao hơn thì theo quỹ) và
        /// bot chiến trường trùng sinh bằng người chơi
        /// </summary>
        [Test]
        public void HangTheoHoSoVaTrungSinhBangNguoiChoi()
        {
            var ds = GiangHo.ALL.Where(d => !string.IsNullOrEmpty(d.Branch)).ToList();
            int t2 = ds.Count(d => DoSat.ProfileTier(d) == 2), t1 = ds.Count(d => DoSat.ProfileTier(d) == 1), t0 = ds.Count - t1 - t2;
            Assert.That(t2, Is.InRange(ds.Count / 6, ds.Count / 3)); Assert.That(t1, Is.InRange(ds.Count / 4, ds.Count / 2)); Assert.Less(t0, ds.Count / 2);
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Lvl = 80; c.Rebirth = 1; c.Sect = "vodang"; c.Branch = "daogia"; c.Side = Points.SIDE_TONG;
            c.Skills = new JsMap<double> { [Skills.Basic("vodang", "daogia").Id] = 1 };
            var g = new Game(c, 13); g.Enter(World.HubOf(ChienTruong.MAP)); g.Refresh();
            Assert.IsTrue(g.EnterBattle(), g.BattleWhy());
            var bots = g.Allies.Concat(g.Mobs.Where(m => m.Kind == "bf")).Select(a => g.PkMindOf(a)).Where(k => k != null).ToList();
            Assert.Greater(bots.Count, 10); Assert.IsTrue(bots.All(k => k.Char.Rebirth == 1));
        }

        [Test]
        public void HetBuffThiTuLamMoi()
        {
            var g = Fight(); Run(g, ChienTruong.READY + 0.2);
            var a = g.Mobs.First(m => m.Kind == "bf" && g.PkMindOf(m) != null && m.Hp > 0);
            int n0 = NmCount(a); Assert.Greater(n0, 1);
            a.Buffs.RemoveAll(b => b.Src == NgaMi.BOT_SRC);
            Run(g, NgaMi.AUTO_EVERY + 1);
            if (a.Hp > 0) Assert.GreaterOrEqual(NmCount(a), n0 - 1, "thiếu buff thì bot tự đặt lại trong vòng một giây");
        }
    }
}
