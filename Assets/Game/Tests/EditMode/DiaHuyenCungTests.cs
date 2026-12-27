// Địa Huyền Cung (Data/DiaHuyenCung.cs, Sim/Game.DiaHuyenCung.cs; research/dia-huyen-cung/dhc_rules.md; docs/thiet-ke/dia-huyen-cung.md)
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
    public class DiaHuyenCungTests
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
        static Game AtTown(int allies = 3)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 3);
            Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = 85; c.Stat.Time = 40 * 3600; g.Refresh();
            var n = World.Npc(DiaHuyenCung.NPC_ID); g.Enter(n.Map, new Pt(n.X + 1, n.Y));
            if (allies > 0) g.FormParty(allies, DiaHuyenCung.ROLE);
            g.Tick(DT); g.Events.Clear(); return g;
        }
        static Game Entered(bool tkl = false)
        {
            var g = AtTown(); if (tkl) g.C.Mats[ThuongHai.TKL] = DiaHuyenCung.TKL;
            Assert.IsTrue(g.EnterDhc(tkl), g.DhcWhy(tkl)); g.Events.Clear(); return g;
        }
        static Actor Mob(Game g, double id) => g.Mobs.Find(m => m.Id == id && m.Hp > 0);
        static void Near(Game g, Actor m) { var p = g.Player; p.X = p.Px = m.X + 0.8; p.Y = p.Py = m.Y; p.Path.Clear(); }
        static void Talk(Game g, double id) { Near(g, Mob(g, id)); Assert.IsTrue(g.DhcTalk(), g.DhcTalkWhy()); }
        /// <summary>Từ cửa tới Tiền Điện đang đánh</summary>
        static void ToStage1(Game g)
        {
            var v = g.Dungeon.Dhc; Talk(g, v.ScoutId); Assert.AreEqual("run", v.Phase);
            Step(g, (int)(DiaHuyenCung.SCOUT_RUN / DT) + 2); Assert.AreEqual(1, g.Dungeon.Stage); Assert.AreEqual("open", v.Phase);
            Step(g, (int)(DiaHuyenCung.S1_OPEN / DT) + 2); Assert.AreEqual("fight", v.Phase);
        }
        static void KillBoss(Game g) { var v = g.Dungeon.Dhc; Mob(g, v.BossId).Hp = 0; Step(g, 2); }

        [Test]
        public void DuLieu()
        {
            var n = World.Npc(DiaHuyenCung.NPC_ID); Assert.IsNotNull(n); Assert.AreEqual(DiaHuyenCung.ROLE, n.Role); Assert.AreEqual("jx500", n.Map); Assert.IsNotNull(n.Look.Model);
            Assert.AreEqual("jx500", World.HubOf(DiaHuyenCungGen.MAP), "map 427 là phó bản của Phượng Tường");
            Assert.AreEqual(15120000, DiaHuyenCungGen.MOBS["Thiên Âm Pháp Sư Địa"].Hp); Assert.AreEqual(13824000, DiaHuyenCungGen.MOBS["Địa Huyền Cung Cung Chủ Địa"].Hp);
            Assert.AreEqual(17280000, DiaHuyenCungGen.MOBS["Thiên Âm Ngục Tốt Địa"].Hp); Assert.AreEqual(13, DiaHuyenCungGen.MOBS["Tuyền Cứ Địa"].Aura, "Tuyền Cư Sát Thương");
            for (int t = 1; t <= 4; t++) { Assert.AreEqual(DiaHuyenCung.XX_BOSS[t].Length, DiaHuyenCung.XX_W[t].Length); Assert.AreEqual(DiaHuyenCung.XX_BOSS[t].Length, DiaHuyenCung.XX_W2[t].Length); foreach (var k in DiaHuyenCung.XX_BOSS[t]) Assert.IsTrue(DiaHuyenCungGen.MOBS.ContainsKey(k), k); }
            foreach (var k in DiaHuyenCung.TASK_BOSS) Assert.IsTrue(DiaHuyenCungGen.MOBS.ContainsKey(k), k);
            Assert.AreEqual(DiaHuyenCung.TASK_BOSS.Length, DiaHuyenCung.TASK_BOSS_W.Length);
            foreach (var t in new[] { "DHC_tong1", "DHC_tong2", "DHC_tong4", "DHC_tong5", "DHC_tong6", "DHC_yin", "DHC_jin_free1", "DHC_jin_free2", "DHC_jin_IB1", "DHC_jin_IB2", "DHC_mat1", "DHC_mat2", "DHC_mat3", "DHC_mat4", "DHC_daily1", "DHC_daily2", "DHC_daily3" })
                Assert.IsTrue(DiaHuyenCungCardsGen.TABLES.ContainsKey(t), t);
            foreach (var kv in DiaHuyenCungCardsGen.TABLES)
                foreach (var c in kv.Value)
                {
                    if (c.Id != null) Assert.IsNotNull(ItemLooks.Goods(c.Id) ?? (Shops.Usable(c.Id) || Economy.MATS[c.Id] != null ? new GoodsLook() : null), kv.Key + ": " + c.Id);
                    if (c.Tpl != null) Assert.IsNotNull(Jx2Items.Get(c.Tpl), kv.Key + ": " + c.Tpl);
                    if (c.Kx != null) Assert.IsNotNull(KimXa.Piece(c.Kx), kv.Key + ": " + c.Kx);
                    if (c.Mount != null) Assert.IsNotNull(Mounts.Get(c.Mount), kv.Key + ": " + c.Mount);
                }
            // Mọi điểm dựng người đứng được trên lưới map 427
            var g = AtTown(0); g.Enter(DiaHuyenCungGen.MAP, new Pt(DiaHuyenCungGen.ENTRY[0], DiaHuyenCungGen.ENTRY[1]));
            foreach (var a in new[] { DiaHuyenCungGen.ST0_SCOUT, DiaHuyenCungGen.ST1_BOSS, DiaHuyenCungGen.ST2_BOSS, DiaHuyenCungGen.ST2_RUN_FROM, DiaHuyenCungGen.ST2_RUN_TO, DiaHuyenCungGen.ST3_BOSS })
            {
                var p = PathFind.NearestFree(g.Map, new Pt(a[0], a[1])); Assert.IsNotNull(p); Assert.Less(Math.Abs(p.X - a[0]) + Math.Abs(p.Y - a[1]), 3, $"({a[0]}, {a[1]})");
            }
            var from = new Pt(DiaHuyenCungGen.ST2_RUN_FROM[0], DiaHuyenCungGen.ST2_RUN_FROM[1]);
            var path = PathFind.FindPath(g.Map, from, PathFind.NearestFree(g.Map, new Pt(DiaHuyenCungGen.ST2_RUN_TO[0], DiaHuyenCungGen.ST2_RUN_TO[1])));
            Assert.Greater(path.Count, 0, "người chạy có đường ra");
            double len = 0; var q = from; foreach (var w in path) { len += Math.Sqrt((w.X - q.X) * (w.X - q.X) + (w.Y - q.Y) * (w.Y - q.Y)); q = w; }
            Assert.Less(len / DiaHuyenCung.RUN_SPEED, DiaHuyenCung.RUN_LIFE - 1, $"đường dài {len:0.0} ô, người chạy không bị chặn thì tới kịp");
        }

        [Test]
        public void DieuKienVao()
        {
            var g = AtTown(0);
            StringAssert.Contains("4 người", g.DhcWhy(false));
            g.FormParty(3, DiaHuyenCung.ROLE); Assert.IsNull(g.DhcWhy(false), "đội 4 người, FormParty ưu tiên phái khác");
            StringAssert.Contains("Thiên Kiêu Lệnh", g.DhcWhy(true));
            g.C.Lvl = 79; StringAssert.Contains("cấp 80 tới 99", g.DhcWhy(false));
            g.C.Lvl = 100; StringAssert.Contains("cấp 80 tới 99", g.DhcWhy(false)); g.C.Lvl = 85;
            g.Player.X = g.Player.Px = g.Player.X + 10; StringAssert.Contains("Vân Hi Hòa", g.DhcWhy(false));
        }

        [Test]
        public void BaDienBanThuong()
        {
            var g = Entered(); var d = g.Dungeon; var v = d.Dhc;
            Assert.AreEqual(DiaHuyenCungGen.MAP, g.Map.Def.Id); Assert.AreEqual(0, d.Stage); Assert.AreEqual("prep", v.Phase); Assert.AreEqual(g.TinhLucMax - DiaHuyenCung.ENERGY, g.TinhLucNow, 1e-9, "20 tinh lực");
            ToStage1(g);
            Assert.IsNotNull(Mob(g, v.BossId), "Thiên Âm Thầy Mo"); Assert.IsTrue(v.Ev >= 1 && v.Ev <= 3, "bốc sự kiện ở giây 6");
            // Hạ kẻ địch sự kiện (hay giữ Lâm Xung) thì có thưởng thêm cấp² × 30
            foreach (var id in v.Adds.ToList()) { var m = Mob(g, id); if (m != null && !g.IsProp(m)) m.Hp = 0; }
            Step(g, 2); Assert.AreEqual(2, v.Flag % 10, "hai kẻ địch chết hay Lâm Xung còn sống");
            double xp = g.C.Xp, lv = g.C.Lvl; KillBoss(g);
            Assert.AreEqual("after", v.Phase); Assert.IsTrue(g.C.Lvl > lv || g.C.Xp > xp);
            Assert.AreEqual(6, v.Chests.Count, "1 Rương Đồng + 4 Rương Bạc + Bảo Rương Thiên Âm Tinh Lực");
            // Bảo Rương Thiên Âm Tinh Lực (box1.lua): tốn 20 tinh lực, mở một lần, sống 180 giây
            var jl = v.Chests.ConvertAll(id => Mob(g, id)).First(m => m.Name == DiaHuyenCung.JINGLI_NAME); Near(g, jl);
            Assert.AreEqual(DiaHuyenCung.JINGLI_LIFE, v.Life[jl.Id], 0.5);
            g.C.Mats[TinhLuc.K_POINTS] = 10; g.C.Mats[TinhLuc.K_AT] = g.C.Epoch; StringAssert.Contains("Tinh Lực không đủ", g.DhcChestWhy(jl.Id));
            g.C.Mats[TinhLuc.K_POINTS] = 30; Assert.IsTrue(g.DhcChestOpen(jl.Id)); Assert.AreEqual(10, g.TinhLucNow, 1e-9); Assert.IsFalse(v.Chests.Contains(jl.Id));

            var yin = v.Chests.ConvertAll(id => Mob(g, id)).First(m => m.Name == "Rương Bạc"); Near(g, yin); StringAssert.Contains("2 Thiên Kiêu Lệnh", g.DhcChestWhy(yin.Id));
            g.C.Mats[ThuongHai.TKL] = 2; Assert.IsTrue(g.DhcChestOpen(yin.Id)); Assert.AreEqual(0, g.TklHave()); Assert.AreEqual(2, g.C.Mats[DiaHuyenCung.K_SCORE], 1e-9);
            // Trung Điện: Ngục Tốt, bốn Tuyền Cứ, người chạy
            Talk(g, v.LhId); Assert.AreEqual(2, d.Stage); Assert.AreEqual("fight", v.Phase);
            Assert.AreEqual(4, v.Adds.Count(id => v.Kind[id] == 20), "bốn Tuyền Cứ");
            Step(g, 2); var run = v.Adds.First(id => v.Kind[id] == 21); Assert.AreEqual(1, v.Released);
            var r = Mob(g, run); r.X = r.Px = DiaHuyenCungGen.ST2_RUN_TO[0]; r.Y = r.Py = DiaHuyenCungGen.ST2_RUN_TO[1]; Step(g);
            Assert.AreEqual(1, v.Saved, "tới cuối điện là cứu được");
            Step(g, (int)(DiaHuyenCung.RUN_GAP / DT) + 1); Assert.AreEqual(2, v.Released, "8 giây một người");
            var r2 = Mob(g, v.Adds.First(id => v.Kind[id] == 21)); var bs = Mob(g, v.BossId); bs.X = bs.Px = r2.X; bs.Y = bs.Py = r2.Y; Step(g);
            Assert.AreEqual(1, v.Died, "boss đứng sát thì người chạy gục");
            KillBoss(g); Assert.AreEqual("after", v.Phase); Assert.AreEqual(1, v.Adds.Count(id => v.Kind[id] == 30), "một Võ Lâm Tinh Anh mỗi người đã cứu");
            // Bẫy 2 sau Trung Điện đưa sang Hậu Điện
            var tr = DiaHuyenCungGen.TRAP2; var p = g.Player; p.X = p.Px = tr[0]; p.Y = p.Py = tr[1]; Step(g);
            Assert.AreEqual(3, d.Stage); Assert.AreEqual("talk", v.Phase);
            Assert.AreEqual(DiaHuyenCung.HOSTAGE_BASE - 2, v.Adds.Count(id => v.Kind[id] == 31), "19 − chết − đã cứu");
            Assert.AreEqual(1, v.Adds.Count(id => v.Kind[id] == 30), "Tinh Anh theo đội");
            Talk(g, v.BossId); Assert.AreEqual("fight", v.Phase); Assert.IsFalse(g.IsProp(Mob(g, v.BossId)), "Cung Chủ thành địch");
            Step(g, (int)(DiaHuyenCung.HOSTAGE_GAP / DT) + 1); Assert.AreEqual(DiaHuyenCung.HOSTAGE_PER, v.Adds.Count(id => v.Kind[id] == 32), "con tin hóa Cương Thi");
            KillBoss(g);
            Assert.AreEqual(DiaHuyenCung.ST_XX, d.Stage); Assert.AreEqual("wait", v.Phase); Assert.IsNotNull(Mob(g, v.KimId), "Kim Rương 1");
            Near(g, Mob(g, v.KimId)); Assert.IsTrue(g.DhcChestOpen(v.KimId)); Assert.IsTrue(g.DhcFlip(false)); StringAssert.Contains("miễn phí", g.DhcFlipWhy(false));
            StringAssert.Contains("Thiên Kiêu Lệnh", g.DhcFlipWhy(true), "lá trả phí 2 lệnh");
        }

        [Test]
        public void HauTruongMoHauChuSu()
        {
            var g = Entered(true); var d = g.Dungeon; var v = d.Dhc;
            foreach (var id in v.Adds.ToList()) Mob(g, id).Hp = 0;
            Step(g, 2); Assert.AreEqual(DiaHuyenCung.ST_XX, d.Stage); Assert.AreEqual("wait", v.Phase);
            Near(g, Mob(g, v.TtId)); StringAssert.Contains("Thiên Kiêu Lệnh", g.DhcTalkWhy());
            g.C.Mats[ThuongHai.TKL] = 8;
            for (int k = 1; k <= 4; k++)
            {
                double sc = g.C.Mats[DiaHuyenCung.K_SCORE];
                Talk(g, v.TtId); Assert.AreEqual("fight", v.Phase); Assert.AreEqual(8 - 2 * k, g.TklHave());
                var b = Mob(g, v.BossId); Assert.IsTrue(DiaHuyenCung.XX_BOSS[v.Tier].Any(x => DiaHuyenCung.Shown(x) == b.Name), b.Name);
                Assert.AreEqual(v.Tier == 4 ? 0 : sc + 2, g.C.Mats[DiaHuyenCung.K_SCORE], 1e-9, "mỗi boss +2, bậc 4 về 0");
                KillBoss(g); Assert.AreEqual(k, v.Kills);
                var mat = v.Chests.First(id => v.ChestTable[id].StartsWith("DHC_mat"));
                Assert.AreEqual(DiaHuyenCung.XX_CHEST[v.Tier], Mob(g, mat).Name);
                if (k < 4)
                {
                    Near(g, Mob(g, v.TtId)); StringAssert.Contains("Mở", g.DhcTalkWhy(), "phải lấy Mật Rương trước");
                    Near(g, Mob(g, mat)); Assert.IsTrue(g.DhcChestOpen(mat));
                }
            }
            Assert.AreEqual("end", v.Phase); Assert.IsNotNull(Mob(g, v.KimId), "boss 4: Kim Rương 2"); Assert.AreEqual(2, v.KimN);
            v.PhaseLeft = 0.04; Step(g); Assert.IsNull(g.Dungeon); Assert.AreEqual("jx500", g.Map.Def.Id);
        }

        [Test]
        public void ThienKieuNamKeDich()
        {
            var g = Entered(true); var d = g.Dungeon; var v = d.Dhc;
            Assert.AreEqual(DiaHuyenCung.ST_X, d.Stage); Assert.AreEqual(0, g.TklHave()); Assert.AreEqual(8, g.C.Mats[DiaHuyenCung.K_SCORE], 1e-9);
            Assert.AreEqual(5, v.Adds.Count, "năm kẻ địch"); Assert.IsTrue(g.Player.Buffs.Exists(x => x.Id == "dhc_than"), "Thiên thần hạ phàm");
            var order = v.Adds.Where(id => id != v.BossId).ToList();
            Mob(g, order[0]).Hp = 0; Step(g); Assert.AreEqual(1, v.Kills); Assert.AreEqual(5, v.Chests.Count, "con thứ 1: Rương Đồng + 4 Rương Bạc");
            Mob(g, v.BossId).Hp = 0; Step(g); Assert.AreEqual(2, v.Kills); Assert.IsNotNull(Mob(g, v.KimId), "Cung Chủ: Kim Rương 1");
            // Gục thì 15 giây sau hồi sinh kèm vô địch
            g.Player.Hp = 0; g.Player.State = "dead"; for (int i = 0; i < (int)(DiaHuyenCung.GOD_REVIVE / DT) + 2; i++) g.Tick(DT);
            Assert.IsFalse(g.Dead); Assert.IsTrue(g.Player.Buffs.Exists(x => x.Id == "dhc_vodich"));
            foreach (var id in v.Adds.ToList()) { var m = Mob(g, id); if (m != null) m.Hp = 0; }
            Step(g); Assert.AreEqual(DiaHuyenCung.ST_XX, d.Stage); Assert.AreEqual(11, v.Chests.Count, "Cung Chủ thêm Bảo Rương Thiên Âm Tinh Lực, con thứ 3 thêm Rương Đồng + 4 Rương Bạc");

        }

        [Test]
        public void HetHanVaBay()
        {
            var g = Entered(); var d = g.Dungeon; var v = d.Dhc; ToStage1(g);
            // Bẫy 1 lúc đánh: về chỗ đặt lại của Tiền Điện
            var tr = DiaHuyenCungGen.TRAP1; var p = g.Player; p.X = p.Px = tr[0]; p.Y = p.Py = tr[1]; Step(g);
            Assert.Less(Math.Abs(p.X - DiaHuyenCungGen.RESET[2]) + Math.Abs(p.Y - DiaHuyenCungGen.RESET[3]), 4, "về Tiền Điện");
            // Chết không thua; hết hạn pha thì đóng phó bản
            foreach (var a in g.Allies) a.Hp = 0; g.Player.Hp = 0; g.Player.State = "dead"; g.Tick(DT); g.Tick(DT);
            Assert.IsNotNull(g.Dungeon, "cả đội gục chưa thua");
            v.PhaseLeft = 0.04; g.Tick(DT); Assert.IsNull(g.Dungeon); Assert.AreEqual("jx500", g.Map.Def.Id);
            // Cửa: quá 120 giây không nói với Lâu La cũng đóng
            var g2 = Entered(); g2.Dungeon.Dhc.PhaseLeft = 0.04; Step(g2); Assert.IsNull(g2.Dungeon);
        }

        [Test]
        public void NhiemVuNgay()
        {
            var g = AtTown(); for (int i = 0; i < 3; i++) Assert.IsTrue(g.DhcTaskTake(i), g.DhcTaskWhy(i));
            Assert.IsTrue(g.DhcTaskBoss >= 0 && g.DhcTaskBoss < DiaHuyenCung.TASK_BOSS.Length);
            g.C.Mats[ThuongHai.TKL] = 8; Assert.IsTrue(g.EnterDhc(true)); var d = g.Dungeon; var v = d.Dhc;
            Mob(g, v.BossId).Hp = 0; Step(g); Assert.IsTrue(g.DhcTaskMet(0), "hạ Cung Chủ là xong Sơ thám");
            g.LeaveDungeon(); Assert.AreEqual("jx500", g.Map.Def.Id); var n = World.Npc(DiaHuyenCung.NPC_ID); g.Player.X = g.Player.Px = n.X + 1; g.Player.Y = g.Player.Py = n.Y;
            double hc = Math.Max(0, g.C.Mats[VanSuc.HUAN_CHUONG]); Assert.IsTrue(g.DhcTaskClaim(0)); Assert.AreEqual(hc + 1, g.C.Mats[VanSuc.HUAN_CHUONG], 1e-9);
            Assert.IsTrue(g.DhcTaskDone(0)); StringAssert.Contains("Hôm nay", g.DhcTaskWhy(0));
            // Lưu trong phó bản: lần sau đứng ở Phượng Tường
            g.C.Mats[ThuongHai.TKL] = 8; Assert.IsTrue(g.EnterDhc(true));
            var c2 = SaveFile.Parse(SaveFile.Serialize(g.C), g.C.Epoch); Assert.AreEqual("jx500", new Game(c2, 4).Map.Def.Id);
        }
    }
}
