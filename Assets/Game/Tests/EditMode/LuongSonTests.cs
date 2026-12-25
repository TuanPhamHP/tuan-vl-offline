// Lương Sơn (Data/LuongSon.cs, Sim/Game.LuongSon*.cs; research/luong-son/ls_rules.md; docs/thiet-ke/luong-son.md)
using System;
using System.Collections.Generic;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Save;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class LuongSonTests
    {
        bool jx2Was;
        [SetUp] public void Jx2() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;

        const double DT = 0.05;
        static void Step(Game g, int n = 1)
        {
            for (int i = 0; i < n; i++)
            {
                g.Tick(DT); g.Events.Clear();
                if (!g.Dead) g.Player.Hp = g.Player.St.HpMax;
                foreach (var a in g.Allies) if (a.Hp > 0) a.Hp = a.St.HpMax;
            }
        }
        static Game AtTown(int allies = 1)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 3);
            Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = 95; c.Stat.Time = 3600 * 1000; g.Refresh();
            var n = World.Npc("jx100_ls"); g.Enter(n.Map, new Pt(n.X + 1, n.Y));
            if (allies > 0) g.FormParty(allies, LuongSon.ROLE);
            g.Tick(DT); g.Events.Clear(); return g;
        }
        static Game Entered(bool tkl = false)
        {
            var g = AtTown(); if (tkl) g.C.Mats[ThuongHai.TKL] = LuongSon.TKL;
            Assert.IsTrue(g.EnterLs(tkl), g.LsWhy(tkl)); g.Events.Clear(); return g;
        }
        static Actor Mob(Game g, double id) => g.Mobs.Find(m => m.Id == id && m.Hp > 0);
        static void Near(Game g, Actor m) { var p = g.Player; p.X = p.Px = m.X + 0.8; p.Y = p.Py = m.Y; p.Path.Clear(); }
        static void Start(Game g) { var v = g.Dungeon.Ls; Near(g, Mob(g, v.WaitId) ?? Mob(g, v.Wait2Id)); Assert.IsTrue(g.LsStart(), g.LsStartWhy()); }
        /// <summary>Làm xong ải đang chờ theo cách của từng ải rồi tới pha qua ải</summary>
        static void Clear(Game g)
        {
            var d = g.Dungeon; var v = d.Ls;
            if (d.Stage == 3) { Start(g); v.PhaseLeft = 0.04; Step(g); Assert.IsTrue(v.HuntDone); }
            Start(g);
            if (d.Stage == LuongSon.HIDE_RPS) { Near(g, Mob(g, v.WaitId)); for (int i = 0; i < 40 && !v.RpsDone; i++) g.LsRps(i % 3); Step(g); }
            else if (d.Stage == LuongSon.HIDE_KNIGHT) { v.PhaseLeft = 0.04; Step(g, 2); }
            else { Mob(g, v.Bosses[0]).Hp = 0; Step(g, 2); }
            Assert.AreEqual("pass", v.Phase, "qua ải " + d.Stage);
        }
        static void Next(Game g) { var v = g.Dungeon.Ls; Near(g, Mob(g, v.PassId)); Assert.IsTrue(g.LsNext(), g.LsNextWhy()); }

        [Test]
        public void DuLieu()
        {
            foreach (var t in new[] { "jx100", "jx200", "jx300" })
            {
                var n = World.Npc(t + "_ls"); Assert.IsNotNull(n, t); Assert.AreEqual(LuongSon.ROLE, n.Role); Assert.IsNotNull(n.Look.Model);
                Assert.IsTrue(LuongSonGen.TOWNS.ContainsKey(t));
            }
            for (int i = 1; i <= 18; i++) { Assert.IsTrue(LuongSonGen.MOBS.ContainsKey(LuongSonGen.BOSS[i]), LuongSonGen.BOSS[i]); foreach (var gk in LuongSonGen.GUARD[i]) Assert.IsTrue(LuongSonGen.MOBS.ContainsKey(gk)); }
            Assert.AreEqual(11448000, LuongSonGen.MOBS["Báo Tử Đầu Lâm Xung"].Hp); Assert.AreEqual(4, LuongSonGen.BOSS_GROUP[7]);
            Assert.AreEqual(12, LuongSonGen.MOBS["Báo Tử Đầu Lâm Xung"].Aura, "chiêu thứ tư 1336 cấp 12");
            for (int s = 1; s <= 4; s++) Assert.AreEqual(s == 4 ? 34 : 26, LuongSonGen.POS[s].Length);
            Assert.AreEqual(44, LuongSonGen.TRAPS.Length, "mười bẫy, bẫy 8 có hai cụm");
            foreach (var kv in LuongSonCardsGen.TABLES)
                foreach (var c in kv.Value)
                {
                    if (c.Id != null) Assert.IsNotNull(ItemLooks.Goods(c.Id) ?? (Shops.Usable(c.Id) || Economy.MATS[c.Id] != null ? new GoodsLook() : null), kv.Key + ": " + c.Id);
                    if (c.Tpl != null) Assert.IsNotNull(Jx2Items.Get(c.Tpl), kv.Key + ": " + c.Tpl);
                    if (c.Kx != null) Assert.IsNotNull(KimXa.Piece(c.Kx), kv.Key + ": " + c.Kx);
                    if (c.Mount != null) Assert.IsNotNull(Mounts.Get(c.Mount), kv.Key + ": " + c.Mount);
                }
        }

        [Test]
        public void DieuKienVao()
        {
            var g = AtTown(0);
            StringAssert.Contains("2 người", g.LsWhy(false));
            g.FormParty(1, LuongSon.ROLE); Assert.IsNull(g.LsWhy(false));
            StringAssert.Contains("Thiên Kiêu Lệnh", g.LsWhy(true));
            g.C.Lvl = 89; StringAssert.Contains("cấp 90", g.LsWhy(false)); g.C.Lvl = 95;
            g.C.Mats[LuongSon.K_DAY] = Economy.DayOf(g.C.Epoch); g.C.Mats[LuongSon.K_N] = 32; StringAssert.Contains("32 lượt", g.LsWhy(false));
        }

        [Test]
        public void Ai1DenTuNghiaDuong()
        {
            var g = Entered(); var d = g.Dungeon; var v = d.Ls;
            Assert.AreEqual(1, d.Stage); Assert.AreEqual("wait", v.Phase); Assert.AreEqual(90, g.TinhLucNow, "20 tinh lực");
            Start(g); Assert.AreEqual("fight", v.Phase);
            var b = Mob(g, v.Bosses[0]); Assert.AreEqual(2, v.Guards.Count, "hai hộ vệ");
            Assert.GreaterOrEqual(LuongSonGen.BOSS_GROUP[v.BossOf[b.Id]], 4, "ải 1 bốc nhóm 4, 5");
            Step(g); Assert.AreEqual(20, v.Adds.Count(id => v.Kind.TryGetValue(id, out var k) && k == 1), "đợt 20 Bang chúng");
            var box = v.Adds.First(id => v.Kind.TryGetValue(id, out var k) && k >= 10 && k <= 13); int kind = v.Kind[box] - 10;
            var bm = Mob(g, box); Near(g, bm); bm.Hp = 0; Step(g);
            if (kind == 0) Assert.IsTrue(g.Player.Buffs.Exists(x => x.Id == "ls_ruong_vang"));
            if (kind == 1) Assert.IsTrue(g.Player.Buffs.Exists(x => x.Id == "ls_ruong_bac"));
            double xp = g.C.Xp, lv = g.C.Lvl; b.Hp = 0; Step(g, 2);
            Assert.AreEqual("pass", v.Phase); Assert.IsTrue(g.C.Lvl > lv || g.C.Xp > xp);
            Assert.AreEqual(5, v.Chests.Count, "1 Rương Đồng + 4 Rương Bạc");
            var yin = v.Chests.ConvertAll(id => Mob(g, id)).First(m => m.Name == "Rương Bạc"); Near(g, yin); StringAssert.Contains("2 Thiên Kiêu Lệnh", g.LsChestWhy(yin.Id));
            g.C.Mats[ThuongHai.TKL] = 2; Assert.IsTrue(g.LsChestOpen(yin.Id)); Assert.AreEqual(0, g.TklHave()); Assert.AreEqual(2, g.C.Mats[LuongSon.K_JUYI], 1e-9);
            // Đi hết ải 2, 3, 4 (có thể gặp ải ẩn) rồi Tụ Nghĩa Đường
            for (int i = 0; i < 6 && d.Stage != 6; i++) { Next(g); if (d.Stage == 6) break; Clear(g); }
            Assert.AreEqual(6, d.Stage); Assert.IsNotNull(Mob(g, v.WaitId));
            StringAssert.Contains("Thiên Kiêu Lệnh", g.LsStartWhy(), "Tụ Nghĩa cần lệnh");
        }

        [Test]
        public void Ai2Den4TroThuSanCongTac()
        {
            var g = Entered(); var d = g.Dungeon; var v = d.Ls; Clear(g);
            // Ép không ra ải ẩn: đi lần lượt, gặp ải ẩn thì làm xong
            while (d.Stage != 2 && d.Stage < 6) { Next(g); if (d.Stage == 2) break; Clear(g); }
            if (d.Stage == 2)
            {
                Start(g); Near(g, Mob(g, v.WaitId)); Assert.IsNull(g.LsHelperWhy(0)); Assert.IsTrue(g.LsHelper(0));
                Assert.IsNotNull(g.LsHelperWhy(1), "hồi 30 giây");
                var h = Mob(g, v.HelperId); Near(g, h); Step(g, 25); Assert.IsTrue(g.Player.Buffs.Exists(x => x.Id == "ls_hovuong"), "Hổ Vương tăng công");
                Mob(g, v.Bosses[0]).Hp = 0; Step(g, 2); Assert.AreEqual("pass", v.Phase);
            }
        }

        [Test]
        public void Ai3SanVaKhiNgungThanCong()
        {
            var g = Entered(); var d = g.Dungeon; var v = d.Ls;
            for (int i = 0; i < 6 && d.Stage != 3 && d.Stage < 6; i++) { Clear(g); Next(g); }
            if (d.Stage != 3) return;
            Start(g); Assert.AreEqual("hunt", v.Phase); Step(g);
            Assert.AreEqual(45, v.Adds.Count(id => v.Kind.TryGetValue(id, out var k) && k == 3), "9 điểm × 5 thú");
            foreach (var id in v.Adds.ToList()) { var m = Mob(g, id); if (m != null) m.Hp = 0; }
            Step(g); Assert.AreEqual(45, v.Score);
            v.PhaseLeft = 0.04; Step(g); Assert.IsTrue(v.HuntDone); Assert.IsTrue(v.Qi, "45 điểm thắng đối thủ ở 15 giây đầu");
            Start(g); var b = Mob(g, v.Bosses[0]); Near(g, b); double hp = b.Hp;
            Assert.IsNull(g.LsQiWhy()); Assert.IsTrue(g.LsQi()); Assert.Less(b.Hp, hp, "20.000 sát thương");
        }

        [Test]
        public void ThienKieuBonBossVaTuNghia()
        {
            var g = Entered(true); var d = g.Dungeon; var v = d.Ls;
            Assert.AreEqual(5, d.Stage); Assert.AreEqual(0, g.TklHave()); Assert.AreEqual(4, g.C.Mats[LuongSon.K_JUYI], 1e-9);
            Start(g); Assert.AreEqual(4, v.Bosses.Count, "bốn boss"); Assert.IsTrue(g.Player.Buffs.Exists(x => x.Id == "ls_than"), "Thiên thần hạ phàm");
            Mob(g, v.Bosses[0]).Hp = 0; Step(g); Assert.AreEqual(1, v.Kills); Assert.AreEqual(5, v.Chests.Count, "boss 1: Rương Đồng + 4 Rương Bạc"); Assert.AreEqual("fight", v.Phase);
            foreach (var id in v.Bosses.ToList()) Mob(g, id).Hp = 0;
            Step(g); Assert.AreEqual(4, v.Kills); Assert.AreEqual("pass", v.Phase); Assert.IsNotNull(Mob(g, v.KimId), "Kim Rương 1");
            Near(g, Mob(g, v.KimId)); Assert.IsTrue(g.LsChestOpen(v.KimId)); Assert.IsTrue(g.LsFlip(false));
            Next(g); Assert.AreEqual(6, d.Stage);
            // Tụ Nghĩa Đường: mỗi boss 1 Thiên Kiêu Lệnh, hạ thì cả đội hồi đầy, Rương Hảo Hán; boss thứ 4 Kim Rương 2
            g.C.Mats[ThuongHai.TKL] = 4;
            for (int k = 1; k <= 4; k++)
            {
                Start(g); Assert.AreEqual("fight", v.Phase); Assert.AreEqual(4 - k, g.TklHave());
                Mob(g, v.Bosses[0]).Hp = 0; Step(g, 2); Assert.AreEqual(k, v.Kills);
                Assert.IsTrue(v.Chests.ConvertAll(id => Mob(g, id)?.Name).Contains("Rương Hảo Hán"), "Rương Hảo Hán");
            }
            Assert.AreEqual("pass", v.Phase); Assert.IsNotNull(Mob(g, v.KimId), "Kim Rương 2"); Assert.AreEqual(2, v.KimN);
            Near(g, Mob(g, v.WaitId)); Assert.IsTrue(g.LsLeave()); Assert.IsNull(g.Dungeon);
        }

        [Test]
        public void CaDoiGucVaBay()
        {
            var g = Entered(); var d = g.Dungeon; var v = d.Ls; Start(g);
            // Bẫy: đang đánh thì bị đưa về chỗ boss
            var tr = LuongSonGen.TRAPS; var p = g.Player; p.X = p.Px = tr[1]; p.Y = p.Py = tr[2]; Step(g);
            Assert.Less(Math.Abs(p.X - LuongSonGen.POS[1][18]) + Math.Abs(p.Y - LuongSonGen.POS[1][19]), 4, "về chỗ boss ải 1");
            foreach (var a in g.Allies) a.Hp = 0;
            g.Player.Hp = 0; g.Player.State = "dead"; g.Tick(DT); g.Tick(DT);
            Assert.IsNull(g.Dungeon, "cả đội gục là đóng phó bản");
        }

        [Test]
        public void NhiemVuNgay()
        {
            var g = AtTown(); for (int i = 0; i < 3; i++) Assert.IsTrue(g.LsTaskTake(i), g.LsTaskWhy(i));
            Assert.GreaterOrEqual(g.LsTaskBoss, 7, "boss chỉ định trong nhóm 4, 5");
            g.C.Mats[ThuongHai.TKL] = 4; Assert.IsTrue(g.EnterLs(true)); var d = g.Dungeon; var v = d.Ls;
            Start(g); foreach (var id in v.Bosses.ToList()) Mob(g, id).Hp = 0; Step(g); Assert.AreEqual("pass", v.Phase);
            Assert.IsTrue(g.LsTaskMet(0), "qua ải 5 là xong việc 1");
            Near(g, Mob(g, v.PassId)); g.LsNext(); Near(g, Mob(g, v.WaitId)); g.LsLeave();
            Assert.AreEqual("jx100", g.Map.Def.Id); var n = World.Npc("jx100_ls"); g.Player.X = g.Player.Px = n.X + 1; g.Player.Y = g.Player.Py = n.Y;
            double hc = Math.Max(0, g.C.Mats[VanSuc.HUAN_CHUONG]); Assert.IsTrue(g.LsTaskClaim(0)); Assert.AreEqual(hc + 1, g.C.Mats[VanSuc.HUAN_CHUONG], 1e-9);
            Assert.IsTrue(g.LsTaskDone(0)); StringAssert.Contains("Hôm nay", g.LsTaskWhy(0));
            // Lưu trong phó bản: lần sau đứng ở thành
            g.C.Mats[ThuongHai.TKL] = 4; g.EnterLs(true);
            var c2 = SaveFile.Parse(SaveFile.Serialize(g.C), g.C.Epoch); Assert.AreEqual(World.HubOf(LuongSonGen.MAP), new Game(c2, 4).Map.Def.Id);
        }
    }
}
