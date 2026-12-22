// Trò chơi dân gian (Data/Folk.cs, Sim/Game.Folk.cs): luật oẳn tù xì, cược Linh Thạch thường và khóa (chủ dự án 22/12/2026)
using LacKiem.Bot;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class FolkTests
    {
        [Test]
        public void LuatOanTuXi()
        {
            Assert.AreEqual(1, Folk.Judge("bua", "keo")); Assert.AreEqual(1, Folk.Judge("keo", "bao")); Assert.AreEqual(1, Folk.Judge("bao", "bua"));
            Assert.AreEqual(-1, Folk.Judge("keo", "bua")); Assert.AreEqual(-1, Folk.Judge("bao", "keo")); Assert.AreEqual(-1, Folk.Judge("bua", "bao"));
            foreach (var x in Folk.RPS) Assert.AreEqual(0, Folk.Judge(x, x));
        }

        [Test]
        public void CuocLinhThachThangThuaHoa()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
            Assert.IsTrue(g.Town, "nhân vật mới đứng trong thành");
            c.LsT = 100; c.LsK = 50;
            Assert.IsNotNull(g.RpsWhy(0, false), "cược tối thiểu 1"); Assert.IsNotNull(g.RpsWhy(1.5, false), "cược số nguyên");
            Assert.IsNotNull(g.RpsWhy(101, false), "không đủ Linh Thạch"); Assert.IsNull(g.RpsWhy(100, false), "không có trần cược");
            Assert.IsNotNull(g.RpsWhy(51, true)); Assert.IsNull(g.RpsWhy(50, true));
            int win = 0, lose = 0, draw = 0; var seen = new System.Collections.Generic.HashSet<string>();
            for (int i = 0; i < 300; i++)
            {
                double t0 = c.LsT, k0 = c.LsK; bool lk = i % 2 == 1;
                var r = g.Rps(i % 5 == 0 ? null : Folk.RPS[i % 3], 3, lk);
                Assert.IsNotNull(r); seen.Add(r.Foe);
                Assert.AreEqual(Folk.Judge(r.Me, r.Foe), r.Win);
                // Thắng cộng, thua trừ đúng số cược vào đúng loại; loại kia giữ nguyên
                Assert.AreEqual(lk ? k0 + 3 * r.Win : k0, c.LsK); Assert.AreEqual(lk ? t0 : t0 + 3 * r.Win, c.LsT);
                if (r.Win > 0) win++; else if (r.Win < 0) lose++; else draw++;
                c.LsT = 100; c.LsK = 50;
            }
            Assert.AreEqual(3, seen.Count, "NPC ra đủ cả ba");
            Assert.Greater(win, 60); Assert.Greater(lose, 60); Assert.Greater(draw, 60);
        }
    }
}
