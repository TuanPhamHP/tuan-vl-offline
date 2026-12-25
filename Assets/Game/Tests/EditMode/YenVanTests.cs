// Kiếm Đãng Yến Vân vòng A1 (dữ liệu, tọa độ sinh từ server) và A2 (khung phó bản chung, Tàng Kiếm giữ nguyên); docs/thiet-ke/kiem-dang-yen-van.md
using System;
using System.Collections.Generic;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Save;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class YenVanTests
    {
        // Thế giới JX2 như game thật (test mặc định chạy thế giới cũ, WorldMode): map 8013, 300 mở
        bool jx2Was;
        [SetUp] public void Jx2() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;

        const double DT = 0.05;
        static double At(int y, int mo, int d, int h, int mi) => new DateTimeOffset(y, mo, d, h, mi, 0, TimeSpan.FromHours(7)).ToUnixTimeMilliseconds();
        static void Step(Game g, int n = 1) { for (int i = 0; i < n; i++) { g.Tick(DT); g.Events.Clear(); } }

        /* ---------------- A1: dữ liệu ---------------- */

        [Test]
        public void ChoDungDiDuoc()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 3);
            g.Enter(YenVanGen.MAP); Assert.AreEqual(YenVanGen.MAP, g.Map.Def.Id);
            void Free(double[] p, string what) => Assert.IsFalse(PathFind.Blocked(g.Map, p[0], p[1]), what + " phải là ô đi được");
            Free(YenVanGen.ENTRY, "điểm vào"); Free(YenVanGen.DEATH, "khu chết");
            Assert.AreEqual(6, YenVanGen.ZONE.Length, "năm ải và Sao chép");
            for (int i = 0; i < YenVanGen.ZONE.Length; i++) Free(YenVanGen.ZONE[i], "khu ải " + (i + 1));
            foreach (var kv in YenVanGen.NPC) Free(kv.Value, kv.Key);
            // Khu ải lần lượt xa dần điểm vào (năm khu nối nhau dọc thung lũng)
            for (int i = 1; i < YenVan.LAST; i++)
                Assert.Greater(Dist(YenVanGen.ZONE[i], YenVanGen.ENTRY), Dist(YenVanGen.ZONE[i - 1], YenVanGen.ENTRY), "khu " + (i + 1));
            // Mỗi ải có NPC dẫn đường ở bước chuẩn bị
            for (int st = 1; st <= YenVan.LAST; st++) Assert.IsTrue(YenVanGen.NPC.ContainsKey(YenVan.GUIDE[st] + ":0" + st + "_1"), "dẫn đường ải " + st);
            Assert.AreEqual(10, YenVanGen.SMR_PATH.Length);
            foreach (var kv in YenVanGen.TRAP) Assert.AreEqual(0, kv.Value.Length % 4, "bẫy ải " + kv.Key);
            g.Enter(YenVanGen.TOWN); Free(YenVanGen.LAC_PHI, "Lạc Phi"); Free(YenVanGen.EXIT, "chỗ ra");
        }
        static double Dist(double[] a, double[] b) => Math.Sqrt((a[0] - b[0]) * (a[0] - b[0]) + (a[1] - b[1]) * (a[1] - b[1]));

        [Test]
        public void MauBossTheoDoKho()
        {
            foreach (var st in YenVan.BOSSES)
                foreach (var k in st)
                    foreach (int mode in new[] { YenVan.NORMAL, YenVan.HERO })
                        Assert.IsTrue(YenVanGen.MOBS.ContainsKey(YenVan.MobKey(k, mode)), $"{k} {mode}");
            // Sinh lực như server: Chúc Dung Anh Hùng, Thường, Sao chép; Hồng Ấn; ba người ải 3
            Assert.AreEqual(30148800, YenVanGen.MOBS[YenVan.MobKey("zr", YenVan.HERO)].Hp);
            Assert.AreEqual(6000000, YenVanGen.MOBS[YenVan.MobKey("zr", YenVan.NORMAL)].Hp);
            Assert.AreEqual(4000000, YenVanGen.MOBS[YenVan.MobKey("zr", YenVan.NORMAL, true)].Hp);
            Assert.AreEqual(45000000, YenVanGen.MOBS[YenVan.MobKey("hy", YenVan.HERO)].Hp);
            Assert.AreEqual(17000000, YenVanGen.MOBS[YenVan.MobKey("hy", YenVan.NORMAL)].Hp);
            foreach (var k in new[] { "shx", "fj", "syy" }) Assert.AreEqual(2000000, YenVanGen.MOBS[YenVan.MobKey(k, YenVan.NORMAL)].Hp, k);
            // NPC phe ta dùng chung mẫu ở mọi độ khó; boss Anh Hùng có Phá Địch, Vô Cụ của tzwj_boss.lua
            Assert.AreEqual(YenVan.MobKey("qy", YenVan.HERO), YenVan.MobKey("qy", YenVan.NORMAL));
            var zr = YenVanGen.MOBS[YenVan.MobKey("zr", YenVan.HERO)];
            Assert.AreEqual(100, zr.PhaDich); Assert.AreEqual(200, zr.VoCu); Assert.AreEqual(150, zr.CritPt); Assert.AreEqual(3500, zr.AtkMin); Assert.AreEqual(4500, zr.AtkMax);
        }

        [Test]
        public void ThuongVaDanhVong()
        {
            Assert.AreEqual(1, YenVan.RouteK(4)); Assert.AreEqual(1.2, YenVan.RouteK(5)); Assert.AreEqual(1.4, YenVan.RouteK(6));
            Assert.AreEqual(1.6, YenVan.RouteK(7)); Assert.AreEqual(2, YenVan.RouteK(8));
            Assert.AreEqual(3600000, YenVan.XP_NORMAL[5]); Assert.AreEqual(4500000, YenVan.XP_HERO[5]);
            Assert.Greater(YenVan.Xp(YenVan.XP_NORMAL[1], 90, 0), 0);
            Assert.AreEqual("Sơ xuất mao lư", YenVan.FameName(0)); Assert.AreEqual("Bộc lộ tài năng", YenVan.FameName(2000));
            Assert.AreEqual("Vạn người ngưỡng mộ", YenVan.FameName(40000));
            Assert.AreEqual(95, YenVan.LvlOf(YenVan.NORMAL)); Assert.AreEqual(100, YenVan.LvlOf(YenVan.HERO));
            // Lá miễn phí Anh Hùng: châu cộng món khác đủ 100%
            double sum = 0; foreach (var x in ThuongHai.CARD_FREE_HERO) sum += x; foreach (var x in YenVan.CARD_FREE_HERO_GOODS) sum += x.Pct;
            Assert.AreEqual(100, sum, 1e-6);
        }

        [Test]
        public void LaMienPhiAnhHungTheoNgay()
        {
            // Chủ dự án chốt 25/12/2026: Anh Hùng 10 lá miễn phí mỗi boss mỗi người mỗi ngày GMT+7 (Economy.DayOf), không theo tuần
            Assert.AreEqual(10, YenVan.HERO_FREE_DAY);
            Assert.AreEqual(Economy.DayOf(At(2026, 12, 27, 23, 59)) + 1, Economy.DayOf(At(2026, 12, 28, 0, 0)));
        }

        /* ---------------- A2: khung phó bản chung ---------------- */

        /// <summary>Đứng ở khu ải 1 của map 8013 với một phó bản Kiếm Đãng (vòng A3 mới có lệnh vào)</summary>
        static Game InYenVan()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 3);
            string town = g.Map.Def.Id;
            g.Enter(YenVanGen.MAP, new Pt(YenVanGen.ZONE[0][0], YenVanGen.ZONE[0][1]));
            g.Dungeon = new DungeonState { Id = YenVan.ID, Stage = 1, Back = town, BackAt = new Pt(g.Map.Entry.X, g.Map.Entry.Y), Yv = new YvState() };
            g.Events.Clear(); return g;
        }

        [Test]
        public void KhungChungKhongChayLuatTangKiem()
        {
            var g = InYenVan(); Step(g, 40);
            Assert.IsTrue(g.InYenVan, "vẫn ở phó bản");
            Assert.AreEqual(-1, g.TkNear(out var kind)); Assert.IsNull(kind);
            Assert.IsFalse(g.CanNextStage); Assert.IsFalse(g.NextStage());
            // Bước chuẩn bị thiếu NPC dẫn đường thì TickYv dựng lại (vòng A10b), đích của auto là NPC đó chứ không theo luật Tàng Kiếm
            Assert.IsFalse(g.TkAuto()); var gd = g.Mobs.Find(m => m.Id == g.Dungeon.Yv.GuideId); Assert.IsNotNull(gd, "NPC dẫn đường");
            Assert.AreEqual(gd.X, g.DungeonGoal().X, 1e-9);
            Assert.AreEqual(YenVan.MISSION - 40 * DT, g.Dungeon.Yv.MissionLeft, 1e-6, "đếm 60 phút của cả phó bản");
        }

        [Test]
        public void DoiMapLaRoiPhoBan()
        {
            var g = InYenVan(); Step(g);
            g.Enter(YenVanGen.TOWN); Step(g);
            Assert.IsNull(g.Dungeon, "thần hành đi map khác là rời phó bản");
        }

        [Test]
        public void HetSauMuoiPhutVeThanh()
        {
            var g = InYenVan(); string back = g.Dungeon.Back; g.Dungeon.Yv.MissionLeft = 0.08; Step(g, 3);
            Assert.IsNull(g.Dungeon); Assert.AreEqual(back, g.Map.Def.Id, "về chỗ cũ");
        }

        /* ---------------- A3: vào phó bản ---------------- */

        /// <summary>Nhân vật Võ Đang cấp lvl đứng cạnh Lạc Phi ở Thành Đô; allies: số đồng đội bot (chọn khác phái, đủ cấp bản Thường)</summary>
        static Game AtLacPhi(double lvl = 95, int allies = 3)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 3);
            Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = lvl; c.Stat.Time = 3600 * 1000; g.Refresh();
            g.Enter(YenVanGen.TOWN, new Pt(YenVanGen.LAC_PHI[0] + 1, YenVanGen.LAC_PHI[1]));
            if (allies > 0) g.FormParty(allies, YenVan.ROLE);
            g.Events.Clear(); return g;
        }

        [Test]
        public void LacPhiOThanhDo()
        {
            var n = World.Npc(YenVan.NPC_ID); Assert.IsNotNull(n);
            Assert.AreEqual(YenVanGen.TOWN, n.Map); Assert.AreEqual(YenVan.ROLE, n.Role);
            Assert.AreSame(n, World.NpcOfRole(YenVanGen.TOWN, YenVan.ROLE));
        }

        [Test]
        public void DieuKienVao()
        {
            var g = AtLacPhi(95, 0);
            StringAssert.Contains("tổ đội", g.YenVanWhy(YenVan.NORMAL));
            g.FormParty(3, YenVan.ROLE);
            Assert.AreEqual(4, g.Allies.Count + 1); Assert.GreaterOrEqual(g.YvRoutes(), YenVan.ROUTE_MIN, "đồng đội khác phái");
            foreach (var a in g.Allies) Assert.GreaterOrEqual(a.Lvl, YenVan.NORMAL_LVL);
            Assert.IsNull(g.YenVanWhy(YenVan.NORMAL));
            StringAssert.Contains("cấp 100", g.YenVanWhy(YenVan.HERO), "Anh Hùng cần cấp 100");
            // Đứng xa Lạc Phi thì không vào được
            g.Player.X = g.Player.Px = YenVanGen.LAC_PHI[0] + 20; StringAssert.Contains("Lạc Phi", g.YenVanWhy(YenVan.NORMAL));
            g.Player.X = g.Player.Px = YenVanGen.LAC_PHI[0] + 1;
            // Đủ 5 lượt trong ngày thì thôi
            g.C.Mats[YenVan.K_DAY] = Economy.DayOf(g.C.Epoch); g.C.Mats[YenVan.K_N] = YenVan.DAY_MAX;
            StringAssert.Contains("5 lần", g.YenVanWhy(YenVan.NORMAL));
            // Cấp người chơi dưới 95
            g.C.Mats[YenVan.K_N] = 0; g.C.Lvl = 94; StringAssert.Contains("cấp 95", g.YenVanWhy(YenVan.NORMAL));
        }

        [Test]
        public void LuuPhaiTinhTheoNhanh()
        {
            var g = AtLacPhi(95, 0); Assert.AreEqual(1, g.YvRoutes());
            g.FormParty(3, YenVan.ROLE); int r = g.YvRoutes(); Assert.AreEqual(4, r);
            // Bot cùng phái khác nhánh vẫn là lưu phái khác; cùng nhánh thì không
            var keys = new HashSet<string>(); keys.Add(g.C.Sect + "/" + g.C.Branch); foreach (var a in g.Allies) { var b = g.AllyDef(a); keys.Add(b.Sect + "/" + b.Branch); }
            Assert.AreEqual(keys.Count, r);
        }

        /// <summary>Vào bản Thường với đội 4 người, trả game đang ở bước chuẩn bị ải 1</summary>
        static Game Entered(int mode = YenVan.NORMAL)
        {
            var g = AtLacPhi(mode == YenVan.HERO ? 100 : 95); Assert.IsTrue(g.EnterYenVan(mode), g.YenVanWhy(mode)); g.Events.Clear(); return g;
        }

        [Test]
        public void VaoPhoBan()
        {
            var g = Entered();
            Assert.IsTrue(g.InYenVan); Assert.AreEqual(YenVanGen.MAP, g.Map.Def.Id); Assert.AreEqual(1, g.Dungeon.Stage);
            Assert.AreEqual("prep", g.Dungeon.Yv.Phase); Assert.AreEqual(1, g.YenVanToday); Assert.AreEqual(3, g.Allies.Count, "cả đội vào");
            var guide = g.Mobs.Find(m => m.Id == g.Dungeon.Yv.GuideId); Assert.IsNotNull(guide); Assert.AreEqual("Thanh Diên", guide.Name);
            Assert.IsTrue(g.IsProp(guide) && g.YvIsNpc(guide), "NPC dẫn đường là vật, không đánh");
            Assert.IsNotNull(g.Mobs.Find(m => m.Id == g.Dungeon.Yv.JjgId), "Thanh Thanh Cô Nương ở khu chết");
            // Lưu game trong phó bản: lần sau đứng ở Thành Đô
            var c2 = SaveFile.Parse(SaveFile.Serialize(g.C), g.C.Epoch); var g2 = new Game(c2, 4);
            Assert.AreEqual(YenVanGen.TOWN, g2.Map.Def.Id);
        }

        /* ---------------- A4: nhịp ải ---------------- */

        /// <summary>Người chơi gục (như Game.ApplyDamage khi hết máu)</summary>
        static void Die(Game g) { g.Player.Hp = 0; g.Player.State = "dead"; g.Player.StateT = 0; }
        static void NearGuide(Game g) { var gd = g.Mobs.Find(m => m.Id == g.Dungeon.Yv.GuideId); g.Player.X = g.Player.Px = gd.X + 1; g.Player.Y = g.Player.Py = gd.Y; g.Player.Path.Clear(); }

        [Test]
        public void ChuanBiQuaGioThiDongPhoBan()
        {
            var g = Entered(); g.Dungeon.Yv.PhaseLeft = 0.08; Step(g, 3);
            Assert.IsNull(g.Dungeon); Assert.AreEqual(YenVanGen.TOWN, g.Map.Def.Id, "về Thành Đô");
        }

        [Test]
        public void MoAiVaQuaAi()
        {
            var g = Entered(); var p = g.Player;
            p.X = p.Px = p.X + 15; StringAssert.Contains("Đứng gần", g.YvOpenWhy());
            NearGuide(g); Assert.IsNull(g.YvOpenWhy()); Assert.IsTrue(g.YvOpen());
            var y = g.Dungeon.Yv; Assert.AreEqual("fight", y.Phase); Assert.AreEqual(1, y.Bosses.Count);
            var boss = g.Mobs.Find(m => m.Id == y.Bosses[0]);
            Assert.AreEqual("Hỏa Thần Chúc Dung", boss.Name); Assert.AreEqual(6000000, boss.St.HpMax, "máu bản Thường như server");
            boss.Hp = 0; Step(g, 2);
            Assert.AreEqual("flip", y.Phase); Assert.IsTrue(g.Dungeon.Done, "Done cho lá trả phí lúc lật bài");
            y.PhaseLeft = 0.05; Step(g, 2);
            Assert.AreEqual(2, g.Dungeon.Stage); Assert.AreEqual("prep", y.Phase); Assert.IsFalse(g.Dungeon.Done);
            Assert.AreEqual("Đường Lộng Nguyệt", g.Mobs.Find(m => m.Id == y.GuideId).Name);
        }

        [Test]
        public void ThuaThiDanhLaiKhongMatLuot()
        {
            var g = Entered(); NearGuide(g); g.YvOpen(); var y = g.Dungeon.Yv; double boss = y.Bosses[0];
            y.PhaseLeft = 0.05; Step(g, 2);
            Assert.AreEqual("prep", y.Phase); Assert.AreEqual(1, g.Dungeon.Stage); Assert.AreEqual(1, y.Fails);
            Assert.IsNull(g.Mobs.Find(m => m.Id == boss && m.Hp > 0), "boss bị dọn");
            Assert.AreEqual(1, g.YenVanToday, "không mất lượt");
        }

        [Test]
        public void AiBaDanhLanLuot()
        {
            var g = Entered();
            g.Dungeon.Yv.PhaseLeft = 0; g.Dungeon.Stage = 2; // nhảy tới ải 3 qua hai lần qua ải
            Assert.IsNotNull(g.Dungeon);
            var y = g.Dungeon.Yv; y.Phase = "flip"; y.PhaseLeft = 0.05; Step(g, 2);
            Assert.AreEqual(3, g.Dungeon.Stage); NearGuide(g); Assert.IsTrue(g.YvOpen());
            // Vòng A8: Phương Thắng, Tô Y Y đứng làm NPC tới lượt; bốn pha Tô Tuệ Nhàn, Phương Thắng, cả hai sống lại, Tô Y Y
            Assert.IsNotNull(g.Mobs.Find(m => m.Name == "Phương Thắng" && g.YvIsNpc(m)), "Phương Thắng đứng chờ");
            Assert.IsNotNull(g.Mobs.Find(m => m.Name == "Niết Bàn Tôn Giả Tô Y Y" && g.YvIsNpc(m)), "Tô Y Y đứng chờ");
            foreach (var names in new[] { new[] { "Tô Tuệ Nhàn" }, new[] { "Phương Thắng" }, new[] { "Tô Tuệ Nhàn", "Phương Thắng" }, new[] { "Niết Bàn Tôn Giả Tô Y Y" } })
            {
                Assert.AreEqual(names.Length, y.Bosses.Count, string.Join(", ", names));
                var bs = y.Bosses.ConvertAll(id => g.Mobs.Find(m => m.Id == id));
                foreach (var nm in names) Assert.IsNotNull(bs.Find(b => b.Name == nm), nm);
                foreach (var b in bs) b.Hp = 0;
                Step(g, 2);
            }
            Assert.AreEqual("flip", y.Phase);
        }

        [Test]
        public void GucThiVeKhuChetQuayLaiTonLenh()
        {
            var g = Entered(); NearGuide(g); g.YvOpen(); var y = g.Dungeon.Yv;
            Die(g); Step(g, 2); Assert.IsTrue(g.Dead);
            g.Revive(false); Assert.IsFalse(g.Dead); Assert.IsTrue(g.InYenVan, "về thành cũng là hồi sinh ở khu chết");
            Assert.IsTrue(y.InDeath); Assert.IsTrue(g.YvAtDeath);
            var j = g.Mobs.Find(m => m.Id == y.JjgId); g.Player.X = g.Player.Px = j.X + 1; g.Player.Y = g.Player.Py = j.Y;
            StringAssert.Contains("không đủ", g.YvBackWhy());
            g.C.Mats[ThuongHai.TKL] = 3; Assert.IsTrue(g.YvBack());
            Assert.AreEqual(1, g.C.Mats[ThuongHai.TKL]); Assert.IsFalse(y.InDeath); Assert.IsFalse(g.YvAtDeath);
            Assert.AreEqual(g.Player.St.HpMax, g.Player.Hp);
        }

        [Test]
        public void CaDoiGucLaThua()
        {
            var g = Entered(); NearGuide(g); g.YvOpen(); var y = g.Dungeon.Yv;
            foreach (var a in g.Allies) a.Hp = 0;
            Die(g); Step(g, 3);
            Assert.AreEqual("prep", y.Phase); Assert.AreEqual(1, y.Fails);
            Assert.IsFalse(g.Dead, "thua thì cả đội đứng dậy ở khu ải");
            foreach (var a in g.Allies) Assert.Greater(a.Hp, 0);
        }

        [Test]
        public void BayChanKhuDayVeGiua()
        {
            var g = Entered(); NearGuide(g); g.YvOpen();
            var tr = YenVanGen.TRAP[1]; var p = g.Player; p.X = p.Px = (tr[0] + tr[2]) / 2; p.Y = p.Py = (tr[1] + tr[3]) / 2; Step(g, 1);
            var rs = YenVanGen.TRAP_RESET[1]; Assert.Less(Math.Sqrt((p.X - rs[0]) * (p.X - rs[0]) + (p.Y - rs[1]) * (p.Y - rs[1])), 2.5, "bị đẩy về giữa khu");
        }

        [Test]
        public void QuaAiCuoiThiVeThanh()
        {
            var g = Entered(); var y = g.Dungeon.Yv; g.Dungeon.Stage = 5; NearGuide(g);
            y.Phase = "prep"; Assert.IsTrue(g.YvOpen());
            var b = g.Mobs.Find(m => m.Id == y.Bosses[0]); Assert.AreEqual("Hồng Ấn Giáo Chủ", b.Name); Assert.AreEqual(17000000, b.St.HpMax);
            b.Hp = 0; Step(g, 2); Assert.AreEqual("flip", y.Phase); Assert.AreEqual(YenVan.FLIP_T_LAST, y.PhaseLeft, 0.2);
            y.PhaseLeft = 0.05; Step(g, 2); Assert.IsNull(g.Dungeon); Assert.AreEqual(YenVanGen.TOWN, g.Map.Def.Id);
        }

        [Test]
        public void AnhHungMauServer()
        {
            var g = Entered(YenVan.HERO); NearGuide(g); g.YvOpen();
            var b = g.Mobs.Find(m => m.Id == g.Dungeon.Yv.Bosses[0]); Assert.AreEqual(30148800, b.St.HpMax); Assert.AreEqual(3500, b.St.PatkMin);
        }

        [Test]
        public void AutoMoAiKhiDungGanDanDuong()
        {
            var g = Entered(); NearGuide(g); g.C.Bot.AutoQuest = false;
            var bot = new LacKiem.Bot.Bot(g); bot.Start(); g.Events.Clear();
            for (int i = 0; i < 200 && g.Dungeon.Yv.Phase == "prep"; i++) { g.Tick(DT); bot.Tick(DT); g.Events.Clear(); }
            Assert.AreEqual("fight", g.Dungeon.Yv.Phase, "auto mở ải sau vài giây");
        }

        /* ---------------- A5: model ---------------- */

        [Test]
        public void ModelCuaBossVaNpc()
        {
            // Boss mọi độ khó, NPC dẫn đường, Thanh Thanh Cô Nương, Lạc Phi đều có model client (Tools/Jx2Gen/yenvan_models.tsv)
            var keys = new HashSet<string> { "jjg" }; foreach (var st in YenVan.BOSSES) foreach (var k in st) keys.Add(k); foreach (var gd in YenVan.GUIDE) if (gd != "") keys.Add(gd);
            foreach (var k in keys)
                foreach (int mode in new[] { YenVan.NORMAL, YenVan.HERO })
                {
                    var t = YenVanGen.MOBS[YenVan.MobKey(k, mode)];
                    StringAssert.StartsWith("jx2:", t.Model, $"{k} {mode}");
                }
            // Quái gọi, vật bấm của các ải sau cũng có model: hộ tống, quạ, kiến, Hắc Quan, hoa, Kim Bài, Bát Vân Kiếm (dùng kiếm Tàng Kiếm)
            foreach (var k in new[] { "Hộ Tống Hắc Dầu Thiên Âm Giáo", "Quạ Đen Thị Huyết", "Kiến Đen", "Hắc Quan", "Hoa Thánh-Hoa Hồng Đỏ", "Lệnh bài tổng quản ngoại viện", "Bát Vân Kiếm" })
                StringAssert.StartsWith("jx2:", YenVanGen.MOBS[k].Model, k);
            StringAssert.StartsWith("jx2:", World.Npc(YenVan.NPC_ID).Look.Model);
            var g = Entered(); NearGuide(g); g.YvOpen();
            var b = g.Mobs.Find(m => m.Id == g.Dungeon.Yv.Bosses[0]);
            Assert.AreEqual(YenVanGen.MOBS[YenVan.MobKey("zr", YenVan.NORMAL)].Model, b.Look.Model);
            Assert.LessOrEqual(b.Look.Scale ?? 1, 1.8);
        }
    }
}
