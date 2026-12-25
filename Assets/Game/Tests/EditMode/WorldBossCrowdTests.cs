// Boss thế giới vòng B6 (đám đông ảo), B7 (auto), B8 (thời gian hạ theo số người), thọ thương của boss; docs/thiet-ke/boss-the-gioi.md
using System;
using System.Collections.Generic;
using System.Reflection;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class WorldBossCrowdTests
    {
        // Thế giới JX2 như game thật (test mặc định chạy thế giới cũ, WorldMode): map boss mở để thần hành tới
        bool jx2Was;
        [SetUp] public void Jx2() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;

        const double DT = 0.05;
        static double At(int y, int mo, int d, int h, int mi, int s = 0) => new DateTimeOffset(y, mo, d, h, mi, s, TimeSpan.FromHours(7)).ToUnixTimeMilliseconds();
        static void Step(Game g) { g.Tick(DT); g.Events.Clear(); }
        static void Run(Game g, double sec) { for (int i = 0; i < sec / DT; i++) Step(g); }
        /// <summary>Mỗi nhịp đồng hồ giờ thật tiến một giây (đám đông chạy theo giây đồng hồ, không theo cỡ nhịp), tới khi pred đúng hay quá n giây</summary>
        static void Fast(Game g, double n, Func<bool> pred = null)
        {
            for (int i = 0; i < n && (pred == null || !pred()); i++) { g.C.Epoch += 1000 - DT * 1000; Step(g); }
        }

        /// <summary>Nhân vật ở thành, một giây trước đợt bắt đầu lúc start; force là số người của đám đông (0 theo hạt giống)</summary>
        static Game Town(double start, int force = 0, double lvl = 40, bool gh = false)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Lvl = lvl; c.Epoch = start - 1000;
            var g = new Game(c, 5) { WbOn = true, GhOn = gh, WbCrowdForce = force, GhChatK = 0 }; g.Events.Clear();
            Step(g); return g;
        }

        /// <summary>Hết đợt không có người chơi: giây boss gục, hay −1 khi chạy thoát</summary>
        static double KillTime(double start, int force)
        {
            var g = Town(start, force); WbState last = null;
            Fast(g, WorldBoss.LIFE + 30, () => { if (g.Wb != null) last = g.Wb; return last != null && last.Status != "live"; });
            Assert.IsNotNull(last, "có đợt");
            return last.Status == "dead" ? last.DeadT : -1;
        }

        static double Start(int d, int slot) => WorldBoss.SlotStart(Economy.DayOf(At(2027, 1, 1, 0, 0) + d * 86400e3), slot);

        /// <summary>Nhân vật cấp 90 (Cái Bang) vô địch đứng cạnh boss đợt start, giang hồ bật, trần hiện thân cap</summary>
        static Game AtBoss(double start, int cap, int force = 0)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
            c.Lvl = 90; Assert.IsTrue(g.TestBoost("caibang")); c.Lvl = 90; g.Refresh();
            c.Epoch = start - 1000; g.WbOn = true; g.GhOn = true; g.GhChatK = 0; g.GhViewCap = cap; g.WbCrowdForce = force;
            g.Player.Buffs.Add(new Buff { Id = "thu_vo_dich", Name = "Thử", T = 1e6, Dur = 1e6, Inv = true, Good = true });
            g.Enter(WorldBoss.BOSSES[WorldBoss.Pick(WorldBoss.Seed(start)).Boss].Map); g.Events.Clear();
            for (int i = 0; i < 60 && g.WbBody() == null; i++) Step(g);
            var m = g.WbBody(); Assert.IsNotNull(m, "boss có thân");
            var p = g.Player; p.X = p.Px = m.X + 3; p.Y = p.Py = m.Y; p.Path.Clear();
            return g;
        }

        /* ---------------- B6: đám đông ---------------- */

        [Test]
        public void SoNguoiTheoHatGiong()
        {
            var seen = new HashSet<int>();
            for (int d = 1; d <= 28; d++)
                for (int h = 14; h <= 21; h += 7)
                {
                    double seed = 20270200 + d * 100 + h; int n = WorldBoss.CrowdN(seed);
                    Assert.That(n, Is.InRange(WorldBoss.CROWD_MIN, WorldBoss.CROWD_MAX));
                    Assert.AreEqual(n, WorldBoss.CrowdN(seed), "tất định");
                    seen.Add(n);
                }
            Assert.GreaterOrEqual(seen.Count, 10, "số người đổi theo đợt");
        }

        [Test]
        public void HaoKietGieoThemKhongTrungTen()
        {
            var used = new HashSet<string>(); var names = new HashSet<string>();
            for (int i = 0; i < WorldBoss.CROWD_MAX; i++)
            {
                var d = WorldBoss.FanDef(2027010214, i, used, out double lv);
                Assert.IsTrue(names.Add(d.Name), "tên " + d.Name + " trùng");
                Assert.That(lv, Is.InRange(WorldBoss.FAN_LVL_MIN, WorldBoss.FAN_LVL_MIN + WorldBoss.FAN_LVL_SPAN - 1));
                Assert.Contains(d.Sect, Skills.JOINABLE);
                var gd = Skills.SECTS[d.Sect].Gender; if (gd == "nu") Assert.IsTrue(d.Female); if (gd == "nam") Assert.IsFalse(d.Female);
            }
            // Cùng hạt giống thì cùng tên
            var a = WorldBoss.FanDef(2027010214, 5, new HashSet<string>(), out _); var b = WorldBoss.FanDef(2027010214, 5, new HashSet<string>(), out _);
            Assert.AreEqual(a.Name, b.Name);
        }

        [Test]
        public void DamDongGomGiangHoVaHaoKiet()
        {
            double start = Start(0, 1); var g = Town(start, 0, 90, true);
            Fast(g, 3);
            var w = g.Wb; Assert.IsNotNull(w);
            Assert.AreEqual(WorldBoss.CrowdN(w.Seed), w.Fans.Count, "đủ số người theo hạt giống");
            var names = new HashSet<string>(); int roster = 0;
            foreach (var f in w.Fans)
            {
                Assert.IsTrue(names.Add(f.Name), "tên trùng " + f.Name);
                Assert.GreaterOrEqual(f.Lvl, WorldBoss.OPEN_LVL);
                if (!f.Roster) continue;
                roster++; Assert.IsTrue(f.G.On, "người chơi ảo giang hồ đang online"); Assert.IsFalse(f.G.Stall, "không ngồi sạp");
                Assert.AreEqual(w.Boss.Map, f.G.S.Map, "rủ nhau lên map boss");
            }
            Assert.Greater(roster, 0, "21 giờ 30 có người chơi ảo giang hồ cấp từ 79 online");
            Assert.IsFalse(names.Contains(g.C.Name));
        }

        /* ---------------- B8: thời gian hạ theo số người ---------------- */

        [Test]
        public void ThoiGianHaTheoSoNguoi()
        {
            var med = new Dictionary<int, double>(); var esc = new Dictionary<int, int>();
            foreach (int n in new[] { 60, 70, 80 })
            {
                var ts = new List<double>(); int gone = 0;
                for (int d = 0; d < 6; d++) for (int s = 0; s < 2; s++) { double t = KillTime(Start(d, s), n); if (t < 0) gone++; else ts.Add(t); }
                ts.Sort(); med[n] = ts.Count == 0 ? 1e9 : ts[ts.Count / 2]; esc[n] = gone;
            }
            // Đông hơn thì hạ nhanh hơn; 80 người luôn hạ được trước 20 phút, 60 người phần lớn để boss chạy thoát
            Assert.Less(med[80], med[70]); Assert.Less(med[70], med[60]);
            Assert.AreEqual(0, esc[80], "80 người không để boss chạy"); Assert.Less(med[80], WorldBoss.LIFE * 0.95);
            Assert.GreaterOrEqual(esc[60], 8, "60 người hầu như không hạ nổi");
        }

        [Test]
        public void ThuongChetSatHaiMuoiPhutCoDotThoat()
        {
            var ts = new List<double>(); int gone = 0, total = 0;
            for (int d = 0; d < 20; d++) for (int s = 0; s < 2; s++) { total++; double t = KillTime(Start(d, s), 0); if (t < 0) gone++; else ts.Add(t); }
            ts.Sort(); double m = ts[ts.Count / 2];
            Assert.That(m, Is.InRange(15 * 60, 20 * 60), "trung vị thời gian hạ");
            Assert.Greater(gone, 0, "có đợt chạy thoát");
            Assert.Less(gone, total / 2, "phần lớn đợt boss bị hạ");
        }

        [Test]
        public void NguoiChoiDungXemKhongDoiNhieu()
        {
            // Cùng đợt: người chơi đứng cạnh boss (không đánh) với 10 người hiện thân, so với lúc không ai xem
            double start = Start(2, 1); double alone = KillTime(start, 0);
            var g = AtBoss(start, 10); WbState last = g.Wb; int maxPcs = 0; bool fanTargets = false;
            for (int i = 0; i < (WorldBoss.LIFE + 20) / DT && g.Wb != null && g.Wb.Status == "live"; i++)
            {
                Step(g); last = g.Wb ?? last; maxPcs = Math.Max(maxPcs, g.Pcs.Count);
                var body = g.WbBody();
                if (!fanTargets && body != null) foreach (var a in g.Pcs) if (a.Target == body.Id) { fanTargets = true; break; }
            }
            Assert.That(maxPcs, Is.InRange(5, 10), "hiện thân tới trần điện thoại");
            Assert.IsTrue(fanTargets, "người hiện thân đánh boss");
            Assert.AreEqual(alone < 0, last.Status != "dead", "cùng kết cục");
            if (alone >= 0) Assert.AreEqual(alone, last.DeadT, 150, "thời gian hạ gần như nhau");
        }

        /* ---------------- Hộp, rương, vắng mặt ---------------- */

        [Test]
        public void DamDongTranhHopRuong()
        {
            double start = Start(1, 0); var g = Town(start, 80);
            Fast(g, WorldBoss.LIFE + 5, () => g.Wb != null && g.Wb.Status == "dead");
            var w = g.Wb; Assert.AreEqual("dead", w.Status, "80 người hạ được boss");
            Assert.AreNotEqual(Game.WB_TEAM, w.KillerTeam, "người của đám đông ra đòn cuối");
            Assert.AreEqual(WorldBoss.BOX_N + 1, w.Boxes.Count, "hộp rải ngay khi đám đông hạ");
            Fast(g, 120);
            int left = g.WbBoxesLeft(out bool big);
            Assert.LessOrEqual(left, 5, "đám đông lấy gần hết hộp trong hai phút"); Assert.IsFalse(big, "rương vàng có người mở");
            Assert.IsTrue(w.Spread, "lấy xong thì tản đi");
            Assert.AreEqual(0, g.C.Mats[Shops.MatKey(VanSuc.THIEN_VAN, false)], "người chơi không có thưởng");
        }

        [Test]
        public void VangMatChiCoTin()
        {
            double start = Start(3, 1); var g = Town(start, 80); double xp0 = g.C.Xp;
            g.Away = true;
            Fast(g, WorldBoss.LIFE + 120);
            Assert.AreEqual(xp0, g.C.Xp, "vắng mặt không có thưởng");
            g.Away = false; var news = new List<string>();
            g.Tick(DT); foreach (var e in g.Events) if (e is LogEvent le && le.Text.StartsWith("Lúc bạn vắng mặt")) news.Add(le.Text); g.Events.Clear();
            Assert.IsTrue(news.Exists(s => s.Contains("xuất hiện")), "tin boss ra");
            Assert.IsTrue(news.Exists(s => s.Contains("tiêu diệt")), "tin boss bị hạ");
        }

        [Test]
        public void MoLaiGiuaDotThiDamDongDaDanhTruoc()
        {
            // Mở game lúc đợt đã chạy 10 phút: đám đông chạy bù từ đầu đợt, boss đã mất máu
            double start = Start(4, 0); var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Epoch = start + 600e3;
            var g = new Game(c, 5) { WbOn = true }; g.Events.Clear(); Step(g); Step(g);
            Assert.IsNotNull(g.Wb); Assert.AreEqual(600, g.Wb.FanT, 1);
            Assert.Less(g.Wb.Hp, WorldBoss.HP * 0.75, "mười phút đám đông đánh");
        }

        /* ---------------- B7: auto ---------------- */

        [Test]
        public void AutoToiDanhMoHopRoiQuayLai()
        {
            double start = At(2026, 12, 25, 14, 30); var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
            Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = 90; g.Refresh();
            c.Epoch = start - 2000; g.WbOn = true; g.WbCrowdForce = -1;
            g.Player.Buffs.Add(new Buff { Id = "thu_vo_dich", Name = "Thử", T = 1e6, Dur = 1e6, Inv = true, Good = true });
            string home = g.Map.Def.Id;
            c.Bot.AutoQuest = false; c.BotOn = true; var bot = new LacKiem.Bot.Bot(g); bot.Start(); g.Events.Clear();
            void Tick(double sec) { for (int i = 0; i < sec / DT; i++) { g.Tick(DT); bot.Tick(DT); foreach (var e in g.Events) bot.OnEvent(e); g.Events.Clear(); } }
            var boss = WorldBoss.BOSSES[WorldBoss.Pick(WorldBoss.Seed(start)).Boss];
            for (int i = 0; i < 400 && g.Map.Def.Id != boss.Map; i++) Tick(0.05);
            Assert.AreEqual(boss.Map, g.Map.Def.Id, "auto thần hành tới map boss: " + g.WbAutoWhy() + " / " + bot.Status + " / " + (g.Wb?.Status ?? "không có đợt"));
            for (int i = 0; i < 4000 && !g.WbJoined; i++) Tick(0.05);
            Assert.IsTrue(g.WbJoined, "auto tới đánh boss");
            // Boss gần chết: đòn của auto hạ boss, rồi auto mở hộp nhỏ, kênh rương vàng
            g.WbBody().Hp = 1;
            for (int i = 0; i < 600 && g.Wb.Status == "live"; i++) Tick(0.05);
            Assert.AreEqual("dead", g.Wb.Status);
            double key = g.Wb.Key;
            for (int i = 0; i < 2400 && (g.C.Mats[WorldBoss.K_BOX] != key || g.C.Mats[WorldBoss.K_BIG] != Economy.DayOf(c.Epoch)); i++) Tick(0.05);
            Assert.AreEqual(key, g.C.Mats[WorldBoss.K_BOX], "auto mở hộp nhỏ");
            Assert.AreEqual(Economy.DayOf(c.Epoch), g.C.Mats[WorldBoss.K_BIG], "auto mở rương vàng");
            for (int i = 0; i < 400 && g.Map.Def.Id != home; i++) Tick(0.05);
            Assert.AreEqual(home, g.Map.Def.Id, "xong việc thì quay lại chỗ bật auto");
        }

        [Test]
        public void AutoKhongDiKhiChuaDuCap()
        {
            double start = At(2026, 12, 25, 14, 30); var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Lvl = 40; c.Epoch = start - 2000;
            var g = new Game(c, 5) { WbOn = true, WbCrowdForce = -1 }; string home = g.Map.Def.Id;
            c.Bot.AutoQuest = false; c.BotOn = true; var bot = new LacKiem.Bot.Bot(g); bot.Start(); g.Events.Clear();
            for (int i = 0; i < 200; i++) { g.Tick(DT); bot.Tick(DT); g.Events.Clear(); }
            Assert.IsNotNull(g.Wb); Assert.IsNotNull(g.WbAutoWhy());
            Assert.AreEqual(home, g.Map.Def.Id, "cấp 40 thì auto không đi");
        }

        /* ---------------- Thọ thương ---------------- */

        [Test]
        public void BossMienThoThuong()
        {
            // npcs.txt: bốn mẫu WorldBoss_* đều có recover_time 17 và skill3 635 "BOSS Bị động miễn dịch" cấp 20 (giảm thời gian trúng thương 100%)
            foreach (var b in WorldBoss.BOSSES) { Assert.AreEqual(17, b.Mob.Recover, b.Id); Assert.AreEqual(100, b.Mob.FastRec, b.Id); }
            var g = AtBoss(At(2026, 12, 25, 14, 30), 0, -1); var m = g.WbBody();
            Assert.AreEqual(1, m.St.FastRec, 1e-9);
            var hurt = typeof(Game).GetMethod("Hurt", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(hurt);
            var sd = Skills.SKILL["tt1"]; Assert.IsTrue(Jx2Combat.Retrusive(sd.Id));
            for (int i = 0; i < 200; i++) hurt.Invoke(g, new object[] { g.Player, m, sd });
            Assert.IsFalse(m.Buffs.Exists(b => b.Id == Game.HURT_ID), "đòn thường không làm boss thế giới khựng");
            // Quái thường cùng đòn thì có lúc khựng (25% mỗi đòn)
            var mob = g.Mobs.Find(o => o.Kind == "mob" && !g.IsWb(o) && !g.IsProp(o) && o.Def?.Boss != true && o.St.FastRec == 0);
            if (mob == null) return;
            for (int i = 0; i < 200 && !mob.Buffs.Exists(b => b.Id == Game.HURT_ID); i++) hurt.Invoke(g, new object[] { g.Player, mob, sd });
            Assert.IsTrue(mob.Buffs.Exists(b => b.Id == Game.HURT_ID), "quái thường có lúc khựng");
        }
    }
}
