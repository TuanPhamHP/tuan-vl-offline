// Phó bản Tàng Kiếm Sơn Trang ải 1 (Data/TangKiem.cs, Sim/Game.Dungeon.cs; chủ dự án 22/12/2026)
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class TangKiemTests
    {
        const double DT = 0.05;
        static void Run(Game g, double sec) { for (int i = 0; i < sec / DT; i++) { g.Tick(DT); g.Events.Clear(); } }

        static Game Hero()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
            Assert.IsTrue(g.TestBoost("vodang")); c.Stat.Time = 3600 * 40; g.Events.Clear();
            return g;
        }

        [Test]
        public void DieuKienVao()
        {
            var g = Hero();
            Assert.IsNotNull(g.TangKiemWhy(), "chưa có đội");
            g.Chat("pt 2"); Assert.IsNotNull(g.TangKiemWhy(), "đội 3 người chưa đủ");
            g.Chat("giải tán"); g.C.Lvl = 40; g.Refresh();
            g.Chat("pt"); Assert.IsNotNull(g.TangKiemWhy(), "người chơi dưới cấp 50");
        }

        [Test]
        public void VuotAi1SonMon()
        {
            var g = Hero(); double xp0 = g.C.Xp; int lvl0 = (int)g.C.Lvl; string town = g.Map.Def.Id;
            g.Chat("pt đi tàng kiếm");
            Assert.IsNotNull(g.Dungeon, "phải vào được phó bản"); Assert.AreEqual(TangKiemGen.MAP[1], g.Map.Def.Id);
            Assert.GreaterOrEqual(g.Allies.Count, 4); Assert.GreaterOrEqual(g.SectCount(), 5);
            var d = g.Dungeon; Assert.Greater(g.Mobs.Count, 15, "ải có quái đặt sẵn và điểm sinh");
            foreach (var m in g.Mobs) Assert.GreaterOrEqual(m.Lvl, TangKiem.MIN_LVL);
            // Hạ Gia đinh cho tới khi đủ 25 (điểm sinh lại mỗi 2 chu kỳ)
            for (int k = 0; k < 40 && !d.BossUp; k++)
            {
                foreach (var m in g.Mobs) if (m.Hp > 0 && m.Def.Id == "tk_giadinh") m.Hp = 0;
                Run(g, TangKiem.CYCLE * 2 + 1);
            }
            Assert.IsTrue(d.BossUp, "đủ 25 Gia đinh thì boss ra"); Assert.GreaterOrEqual(d.GiaDinh, TangKiem.ST1_KILLS);
            var boss = g.Mobs.Find(m => m.Id == d.BossId); Assert.IsNotNull(boss); Assert.IsTrue(boss.Def.Boss);
            // Boss đánh lui ở mốc 95%: người đứng sát bị đẩy ra
            var p = g.Player; p.X = boss.X + 1; p.Y = boss.Y; boss.Target = p.Id; boss.Hp = boss.St.HpMax * 0.94;
            g.Tick(DT); g.Events.Clear();
            Assert.Greater(System.Math.Sqrt((p.X - boss.X) * (p.X - boss.X) + (p.Y - boss.Y) * (p.Y - boss.Y)), 2.5, "đánh lui");
            // Hạ boss: qua ải, có kinh nghiệm, rồi tự về thành
            boss.Hp = 0; g.Tick(DT); g.Events.Clear();
            Assert.IsTrue(d.Done, "hạ boss là qua ải");
            Assert.IsTrue(g.C.Lvl > lvl0 || g.C.Xp > xp0, "có kinh nghiệm qua ải");
            Run(g, TangKiem.DONE_WAIT + 1);
            Assert.IsNull(g.Dungeon); Assert.AreEqual(town, g.Map.Def.Id, "về lại thành cũ");
        }

        [Test]
        public void AutoQuaAi1KhongBoAi()
        {
            var g = Hero(); var bot = new LacKiem.Bot.Bot(g) { On = true }; bot.Cfg.AutoQuest = true;
            g.Chat("pt đi tàng kiếm"); var d = g.Dungeon; Assert.IsNotNull(d);
            // Auto bật làm nhiệm vụ vẫn ở lại ải, tìm Gia đinh, đánh trùm (đội 5 người thường qua trong khoảng 5 phút)
            for (int i = 0; i < 15 * 60 / DT && !d.Done; i++)
            {
                g.Tick(DT); bot.Tick(DT); g.Events.Clear();
                Assert.AreEqual(TangKiemGen.MAP[1], g.Map.Def.Id, "auto không được rời ải giữa chừng");
            }
            Assert.IsTrue(d.Done, "auto cùng đội qua được ải 1 trong 15 phút");
        }

        [Test]
        public void RoiPhoBanBangChat()
        {
            var g = Hero(); string town = g.Map.Def.Id;
            g.Chat("pt đi tàng kiếm"); Assert.IsNotNull(g.Dungeon);
            g.Chat("ra"); Assert.IsNull(g.Dungeon); Assert.AreEqual(town, g.Map.Def.Id);
        }
    }
}
