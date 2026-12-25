// Sát thương theo phần trăm sinh lực tối đa chỉ tác dụng lên người chơi và quái thường, không lên boss (chủ dự án chốt 25/12/2026;
// Skills.BOSS_HPP = 0; docs/thiet-ke/boss-the-gioi.md, chien-dau-jx2.md)
using System;
using System.Reflection;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class PhanTramMauTests
    {
        const double DT = 0.05;
        static void Run(Game g, double sec) { for (int i = 0; i < sec / DT; i++) { g.Tick(DT); g.Events.Clear(); } }
        static readonly MethodInfo DOT = typeof(Game).GetMethod("DotTick", BindingFlags.NonPublic | BindingFlags.Static);
        static readonly MethodInfo ADD = typeof(Game).GetMethod("AddBuff", BindingFlags.NonPublic | BindingFlags.Instance);
        static double Dot(Actor a, Buff b) => (double)DOT.Invoke(null, new object[] { a, b });

        /// <summary>Mẫu boss có sẵn (MobDef.Boss) để biến một quái thường thành boss khi thử</summary>
        static MobDef BossDef() { foreach (var kv in World.MOBS) if (kv.Value.Boss == true) return kv.Value; return null; }

        /// <summary>Nhân vật ở map dã ngoại có quái, tàng hình để quái không đánh; trả ba quái thường (một biến thành boss, một tinh anh)</summary>
        static Game Field(out Actor norm, out Actor boss, out Actor elite)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
            g.Enter("jx102"); Run(g, 0.1);
            g.Player.Buffs.Add(new Buff { Id = "thu_an", Name = "Ẩn", T = 1e6, Dur = 1e6, Stealth = true, Good = true });
            var list = g.Mobs.FindAll(m => m.Hp > 0 && m.Def.Boss != true && m.Elite != true);
            Assert.GreaterOrEqual(list.Count, 3, "map có đủ quái thường");
            norm = list[0]; boss = list[1]; elite = list[2];
            boss.Def = BossDef(); Assert.IsNotNull(boss.Def); elite.Elite = true;
            // Đứng gần người chơi: quái ở xa không được duyệt mỗi nhịp
            var p = g.Player; int k = 0;
            foreach (var m in new[] { norm, boss, elite }) { m.X = m.Px = p.X + 1 + k; m.Y = m.Py = p.Y + 1; m.Home = new Pt(m.X, m.Y); m.Path.Clear(); m.Hp = m.St.HpMax; k++; }
            return g;
        }

        [Test]
        public void HeSoBossBang0() => Assert.AreEqual(0, Skills.BOSS_HPP);

        [Test]
        public void DocPhanTramChiNguoiVaQuaiThuong()
        {
            var g = Field(out var norm, out var boss, out var elite); var p = g.Player;
            Buff Doc() => new Buff { Id = "thu_doc", Name = "Độc thử", T = 10, Dur = 10, DpsHpP = 0.05, Good = false };
            foreach (var m in new[] { norm, boss, elite, p }) m.Buffs.Add(Doc());
            double n0 = norm.Hp, b0 = boss.Hp, e0 = elite.Hp, p0 = p.Hp = p.St.HpMax;
            Run(g, 2.01);
            // Bốn nhịp độc nửa giây, mỗi nhịp 2,5% sinh lực tối đa
            Assert.AreEqual(norm.St.HpMax * 0.1, n0 - norm.Hp, norm.St.HpMax * 1e-6, "quái thường mất máu theo phần trăm");
            Assert.AreEqual(elite.St.HpMax * 0.1, e0 - elite.Hp, elite.St.HpMax * 1e-6, "tinh anh tính là quái thường");
            Assert.AreEqual(b0, boss.Hp, "boss không mất máu theo phần trăm");
            Assert.Greater(p0 - p.Hp, p.St.HpMax * 0.05, "người chơi vẫn mất máu theo phần trăm");
            // Phần độc theo lực đánh (Dps) vẫn đánh boss
            var dot = new Buff { Id = "thu_doc2", Name = "Độc lực", T = 10, Dur = 10, Dps = 1000, DpsHpP = 0.05, Good = false };
            Assert.AreEqual(500, Dot(boss, dot), 1e-9); Assert.AreEqual(500 + norm.St.HpMax * 0.025, Dot(norm, dot), 1e-6);
        }

        [Test]
        public void VoThienMaCongNguDoc()
        {
            // Chiêu thật: Vô Thiên Ma Công (jx775, Ngũ Độc Tà Hiệp) gắn độc có phần trăm sinh lực; lên boss thì phần đó bằng 0
            var g = Field(out var norm, out var boss, out _); var c = g.C; var p = g.Player;
            Assert.IsTrue(g.TestBoost("ngudoc", "jx20")); c.Lvl = 90; g.Refresh(); g.Events.Clear();
            p.Buffs.Add(new Buff { Id = "thu_an", Name = "Ẩn", T = 1e6, Dur = 1e6, Stealth = true, Good = true });
            norm.X = p.X + 1; norm.Y = p.Y; boss.X = p.X - 1; boss.Y = p.Y; norm.Path.Clear(); boss.Path.Clear();
            // Chiêu mỗi nhịp chỉ trúng 1 mục tiêu (MaxHit 1): dọn quái khác khỏi vòng 4 ô và cho hai con nhiều máu để cả hai đều kịp dính độc,
            // không phụ thuộc chuỗi ngẫu nhiên (bãi đông hơn từ 25/12/2026 thì quái bãi giành lượt trúng, quái thường chết sau 2 đòn)
            foreach (var m in g.Mobs) if (m != norm && m != boss && Math.Abs(m.X - p.X) < 8 && Math.Abs(m.Y - p.Y) < 8) { m.X = m.Px = p.X + 40; m.Home = new Pt(m.X, m.Y); }
            foreach (var m in new[] { norm, boss }) { m.St.HpMax = 1e9; m.Hp = 1e9; }
            Assert.AreEqual("ok", g.CanCast("jx775"), "tung được Vô Thiên Ma Công"); g.Use("jx775");
            Buff On(Actor m) => m.Buffs.Find(b => b.DpsHpP > 0);
            for (int i = 0; i < 400 && (On(norm) == null || On(boss) == null); i++) Run(g, DT);
            var bn = On(norm); var bb = On(boss);
            string Show(Actor m) => m.Name + " hp " + m.Hp + "/" + m.St.HpMax + " d=" + Math.Round(Math.Sqrt((m.X - p.X) * (m.X - p.X) + (m.Y - p.Y) * (m.Y - p.Y)), 2) + " buffs " + string.Join(",", m.Buffs.ConvertAll(b => b.Id + ":" + b.DpsHpP));
            Assert.IsNotNull(bn, "quái thường dính độc: " + Show(norm) + " zones " + g.Zones.Count); Assert.IsNotNull(bb, "boss dính độc: " + Show(boss));
            Assert.AreEqual((bb.Dps ?? 0) * 0.5, Dot(boss, bb), 1e-9, "boss chỉ mất phần theo lực đánh");
            Assert.AreEqual((bn.Dps ?? 0) * 0.5 + bn.DpsHpP.Value * norm.St.HpMax * 0.5, Dot(norm, bn), 1e-6, "quái thường mất cả phần trăm");
        }

        [Test]
        public void DocPhanTramBossTheGioi()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
            c.Epoch = new DateTimeOffset(2026, 12, 25, 14, 29, 59, TimeSpan.FromHours(7)).ToUnixTimeMilliseconds(); g.WbOn = true; g.WbCrowdForce = -1;
            g.Enter(WorldBoss.BOSSES[WorldBoss.Pick(2026122514).Boss].Map); Run(g, 1.5);
            var m = g.WbBody(); Assert.IsNotNull(m);
            m.Buffs.Add(new Buff { Id = "thu_doc", Name = "Độc thử", T = 10, Dur = 10, DpsHpP = 0.05, Good = false });
            Run(g, 2.01);
            Assert.AreEqual(WorldBoss.HP, m.Hp, "75 triệu sinh lực không suy suyển vì độc phần trăm");
        }

        [Test]
        public void AnPhatVanThuongKhongLenBoss()
        {
            // Vẫn Thương ấn (Buff.Wound có HitHpPct): mục tiêu bị chảy máu thì ấn phát đòn theo phần sinh lực tối đa
            var g = Field(out var norm, out var boss, out _);
            void Seal(Actor m)
            {
                ADD.Invoke(g, new object[] { m, new Buff { Id = "thu_an_cho", Name = "Ấn chờ", T = 10, Dur = 10, Good = false, Wound = new Buff { Id = "thu_an_phat", Name = "Ấn phát", Dur = 3, HitHpPct = 0.1, Good = false } } });
                ADD.Invoke(g, new object[] { m, new Buff { Id = "thu_chay_mau", Name = "Chảy máu", T = 3, Dur = 3, Bleed = true, Good = false } });
            }
            double n0 = norm.Hp, b0 = boss.Hp;
            Seal(norm); Seal(boss);
            Assert.AreEqual(norm.St.HpMax * 0.1, n0 - norm.Hp, norm.St.HpMax * 1e-6, "quái thường mất 10% sinh lực tối đa");
            Assert.AreEqual(b0, boss.Hp, "boss không mất máu theo phần trăm");
        }
    }
}
