// Người chơi ảo Dương Gia cưỡi chiến mã như người chơi (chủ dự án báo 28/12/2026: "các bot Dương Gia không cưỡi ngựa nên không thể dùng các
// chiêu khác"): mọi đường dựng nhân vật bot (Chars.BuildFighter, Game.BotChar, Game.PcChar) phát chiến mã Dương Môn và cưỡi; chỉ số ngựa vào
// CalcStats; luật chiêu theo ngựa (Mounts.HorseRule) dùng chung cho người chơi và bot.
using System;
using System.Collections.Generic;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class BotChienMaTests
    {
        const double DT = 0.05, H = 3600e3, AT21 = Economy.SIM_EPOCH + 13 * H;

        static LacKiem.Sim.Char Fighter(string branch, double lvl, int tier) =>
            Chars.BuildFighter(new FighterSpec { Name = "Thử", Gender = "nam", Sect = "duonggia", Branch = branch, Lvl = lvl, Tier = tier, Epoch = AT21, Seed = 11 });

        [Test]
        public void BuildFighterDuongGiaCuoiChienMa()
        {
            foreach (var br in new[] { "jx17", "jx18" })
                for (int tier = 0; tier < 3; tier++)
                {
                    var c = Fighter(br, 60, tier); var ride = Mounts.RideOf(c);
                    Assert.IsNotNull(ride, $"{br} hạng {tier}: đang cưỡi"); Assert.IsTrue(ride.War, "là chiến mã Dương Môn");
                    Assert.AreEqual(Mounts.BOT_WARHORSE[tier], ride.Id);
                }
            Assert.AreEqual("ma24", Mounts.RideOf(Fighter("jx17", 85, 2)).Id, "hạng cao từ cấp 80 cưỡi Nguyên soái chiến mã");
            Assert.IsNull(Mounts.RideOf(Chars.BuildFighter(new FighterSpec { Name = "Thử", Gender = "nam", Sect = "vodang", Branch = "daogia", Lvl = 60, Tier = 1, Epoch = AT21, Seed = 3 })), "phái khác không phát ngựa");
        }

        [Test]
        public void ChiSoNguaVaoCalcStats()
        {
            // Chiến mã cao cấp cộng 20% tốc chạy; Ngự Mã Thuật cộng hộ giáp khi cưỡi, như người chơi
            var c = Fighter("jx17", 60, 1); var on = Chars.CalcStats(c);
            c.Riding = false; var off = Chars.CalcStats(c);
            Assert.Greater(on.Speed, off.Speed, "cưỡi ngựa chạy nhanh hơn");
        }

        [Test]
        public void LuatChieuTheoNguaDungChung()
        {
            var war = Mounts.Get("ma10"); var horse = Mounts.Get("ma1");
            var h2 = Skills.SKILL["jx727"]; var h1 = Skills.SKILL.Values().First(s => s.Horse == 1 && s.Kind != "passive");
            Assert.AreEqual("horse", Mounts.HorseRule(null, h2)); Assert.AreEqual("warhorse", Mounts.HorseRule(horse, h2)); Assert.IsNull(Mounts.HorseRule(war, h2));
            Assert.AreEqual("foot", Mounts.HorseRule(horse, h1)); Assert.IsNull(Mounts.HorseRule(null, h1));
        }

        static Game NewGame(double lvl = 40)
        {
            var c = Chars.NewChar("Thiếu hiệp", new NewLook { Gender = "nam" }, BotConfig.DefaultBot(), AT21);
            c.Lvl = lvl; var g = new Game(c, 3); g.GhOn = true; g.GhChatK = 0; g.Tick(DT); g.Events.Clear(); return g;
        }

        static string FieldFor(double lv)
        {
            foreach (var m in World.MAPS)
                if (World.Open(m.Id) && m.Town != true && m.Camps != null && m.Camps.Count > 0 && m.Min <= lv && lv <= m.Max) return m.Id;
            return null;
        }

        [Test]
        public void BotGiangHoDuongGiaCuoiNguaVaRaChieuNgua()
        {
            // Bot giang hồ Dương Gia hiện thân (Chars.BuildFighter qua GhFighter) cưỡi chiến mã, đánh quái bằng chiêu Horse 2; bot phái khác ra
            // chiêu Horse 1 thì không đang cưỡi ngựa
            var g = NewGame(); g.Enter(FieldFor(40)); g.GhViewCap = 24;
            var dg = g.Gh.First(x => x.Def.Sect == "duonggia" && x.Def.Kind != 3);
            var other = g.Gh.First(x => x.Def.Sect != "duonggia" && x.Def.Sect != "tanthu" && x.Def.Kind != 3);
            foreach (var b in g.Gh) if (b != dg && b != other) { b.On = false; b.S.Quit = g.C.Epoch + 1e12; }
            bool rideOk = false, horse2 = false; var seen = new Dictionary<double, int>();
            for (int i = 0; i < 20 * 120; i++)
            {
                foreach (var b in new[] { dg, other }) { b.On = true; b.S.Quit = 0; b.S.Lvl = 40; b.Act = "luyen"; b.ActT = 1e9; b.S.Map = g.Map.Def.Id; b.Stall = false; }
                g.Tick(DT); g.Events.Clear(); g.Player.Hp = g.Player.St.HpMax;
                foreach (var a in g.Pcs)
                {
                    var bot = g.PcBot(a); int n = g.AllyCastN(a, out var sk);
                    if (bot == dg)
                    {
                        // Cho bot có quái để đánh: mỗi 2 giây, quái gần nhất còn sống ở xa thì đưa bot tới cạnh và cho quái nhắm bot
                        if (i % 40 == 0 && a.Hp > 0)
                        {
                            Actor near = null; double nd = 1e9;
                            foreach (var m in g.Mobs) { if (m.Hp <= 0 || m.Kind == "pc") continue; double d = Math.Abs(m.X - a.X) + Math.Abs(m.Y - a.Y); if (d < nd) { nd = d; near = m; } }
                            if (near != null) { if (nd > 6) { var q = PathFind.NearestFree(g.Map, new Pt(near.X + 1.5, near.Y)); if (q != null) { a.X = a.Px = q.X; a.Y = a.Py = q.Y; a.Path = new List<Pt>(); } } near.Target = a.Id; }
                        }
                        var c = g.AllyChar(a); if (Mounts.RideOf(c)?.War == true && g.PcRide(a) != null) rideOk = true;
                        if (seen.TryGetValue(a.Id, out var n0) && n != n0 && sk != null && Skills.SKILL[sk]?.Horse == 2) horse2 = true;
                    }
                    else if (bot == other && seen.TryGetValue(a.Id, out var m0) && n != m0 && sk != null && Skills.SKILL[sk]?.Horse == 1)
                        Assert.IsNull(g.PcRide(a), "ra chiêu Horse 1 thì không cưỡi ngựa");
                    seen[a.Id] = n;
                }
            }
            Assert.IsTrue(rideOk, "bot Dương Gia cưỡi chiến mã"); Assert.IsTrue(horse2, "bot Dương Gia ra được chiêu chỉ đánh trên ngựa");
        }

        [Test]
        public void DongDoiDuongGiaCuoiNgua()
        {
            // Đồng đội bot (Game.BotChar) Dương Gia cưỡi chiến mã
            var g = NewGame(40); g.GhOn = false;
            var b = Bots.ALL.First(x => x.Sect == "duonggia");
            Assert.IsTrue(g.InviteById(b.Id), g.InviteBlock(b.Id));
            var a = g.Allies.First(x => g.AllyDef(x) == b);
            var c = g.AllyChar(a); Assert.IsNotNull(Mounts.RideOf(c), "đồng đội Dương Gia cưỡi chiến mã"); Assert.IsTrue(Mounts.RideOf(c).War);
        }
    }
}
