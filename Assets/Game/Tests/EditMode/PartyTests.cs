// Tổ đội người chơi ảo (Data/Bots.cs, Data/ChatCmd.cs, Sim/Game.Party.cs; chủ dự án 22/12/2026)
using System.Collections.Generic;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class PartyTests
    {
        static readonly Dictionary<string, string> SECTS = new Dictionary<string, string> { ["ngami"] = "Nga Mi", ["thieulam"] = "Thiếu Lâm", ["duongmon"] = "Đường Môn" };

        [Test]
        public void HieuLenhChat()
        {
            var r = ChatCmd.Parse("pt đi tàng kiếm", SECTS); Assert.AreEqual("party", r.Kind); Assert.AreEqual("tangkiem", r.Dest);
            r = ChatCmd.Parse("PT 6", SECTS); Assert.AreEqual("party", r.Kind); Assert.AreEqual(6, r.N);
            r = ChatCmd.Parse("lập đội", SECTS); Assert.AreEqual("party", r.Kind);
            r = ChatCmd.Parse("mời nga mi", SECTS); Assert.AreEqual("invite", r.Kind); Assert.AreEqual("ngami", r.Sect);
            r = ChatCmd.Parse("moi nm", SECTS); Assert.AreEqual("ngami", r.Sect);
            r = ChatCmd.Parse("mời Kiếm Gãy", SECTS); Assert.AreEqual("invite", r.Kind); Assert.AreEqual("kiem gay", r.Name);
            Assert.AreEqual("kick", ChatCmd.Parse("kick sợ vợ", SECTS).Kind);
            Assert.AreEqual("disband", ChatCmd.Parse("Giải tán!", SECTS).Kind);
            Assert.AreEqual("follow", ChatCmd.Parse("theo tôi", SECTS).Kind);
            Assert.AreEqual("hold", ChatCmd.Parse("đứng yên", SECTS).Kind);
            Assert.AreEqual("list", ChatCmd.Parse("đội", SECTS).Kind);
            Assert.AreEqual("go", ChatCmd.Parse("vào tàng kiếm", SECTS).Kind);
            Assert.AreEqual("help", ChatCmd.Parse("giup", SECTS).Kind);
            Assert.AreEqual("none", ChatCmd.Parse("hôm nay trời đẹp", SECTS).Kind);
        }

        [Test]
        public void LapDoiDuHePhaiMoiKickGiaiTan()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
            c.Stat.Time = 3600 * 30; c.Lvl = 50;
            g.Chat("pt");
            Assert.AreEqual(Bots.PARTY_DEFAULT, g.Allies.Count);
            var sects = new HashSet<string>(); foreach (var a in g.Allies) sects.Add(g.AllyDef(a).Sect);
            Assert.AreEqual(g.Allies.Count, sects.Count, "mỗi bot một phái khác nhau");
            foreach (var a in g.Allies) { Assert.Greater(a.St.HpMax, 100); Assert.AreEqual(g.BotLvl(g.AllyDef(a)), a.Lvl); }
            int n0 = g.Allies.Count; g.Chat("mời nga mi");
            Assert.AreEqual(n0 + 1, g.Allies.Count); Assert.AreEqual("ngami", g.AllyDef(g.Allies[g.Allies.Count - 1]).Sect);
            string victim = g.AllyDef(g.Allies[0]).Name; g.Chat("kick " + victim);
            Assert.AreEqual(n0, g.Allies.Count); Assert.IsFalse(g.Allies.Exists(a => a.Name == victim));
            g.Chat("giải tán"); Assert.AreEqual(0, g.Allies.Count);
            // Bot lên cấp theo giờ chơi
            var b = Bots.ALL[0]; Assert.Greater(Bots.LvlAt(b, 3600 * 40), Bots.LvlAt(b, 0));
        }

        [Test]
        public void BotTuDanhQuai()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
            c.Stat.Time = 3600 * 30; g.StartTest("thieulam"); g.Events.Clear();
            g.Chat("pt");
            var t = g.Mobs.Find(m => m.Def.Id == "honhan"); g.Mobs.RemoveAll(m => m != t);
            t.X = g.Player.X + 3; t.Y = g.Player.Y; t.Path.Clear();
            // Người chơi đứng choáng: mọi sát thương lên hình nhân là của bot
            g.Player.Buffs.Add(new Buff { Id = "test", Name = "test", T = 999, Dur = 999, Stun = true });
            g.Attack(t.Id); double hp0 = t.Hp; bool cast = false;
            for (int i = 0; i < 400; i++) { g.Tick(0.05); g.Events.Clear(); foreach (var a in g.Allies) cast |= a.State == "cast"; }
            Assert.IsTrue(cast, "bot phải ra chiêu"); Assert.Less(t.Hp, hp0, "bot phải gây sát thương");
            foreach (var a in g.Allies) Assert.Less(System.Math.Sqrt((a.X - g.Player.X) * (a.X - g.Player.X) + (a.Y - g.Player.Y) * (a.Y - g.Player.Y)), Bots.ASSIST_R + 3, "bot ở quanh người chơi");
        }
    }
}
