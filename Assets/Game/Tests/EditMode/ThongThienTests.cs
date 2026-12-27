// Hồn Đoạn Thông Thiên Đỉnh và Thái Hư Huyễn Cảnh (Data/ThongThien.cs, ThaiHu.cs; Sim/Game.ThongThien*.cs, Game.ThaiHu.cs; docs/thiet-ke/thong-thien-thai-hu.md)
using System;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Save;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class ThongThienTests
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
        static Actor Mob(Game g, double id) => g.Mobs.Find(m => m.Id == id && m.Hp > 0);
        static void Near(Game g, Actor m) { var p = g.Player; p.X = p.Px = m.X + 0.8; p.Y = p.Py = m.Y; p.Path.Clear(); }
        static void NearNpc(Game g, string id) { var n = World.Npc(id); var p = g.Player; p.X = p.Px = n.X + 1; p.Y = p.Py = n.Y; p.Path.Clear(); }

        /// <summary>Võ Đang cấp lvl đứng cạnh Nhậm Doanh Doanh ở Phượng Tường, allies đồng đội bot</summary>
        static Game AtNdd(double lvl = 80, int allies = 4)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 3);
            Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = lvl; c.Stat.Time = 3600 * 1000; g.Refresh();
            var n = World.Npc(ThongThien.NPC_ID); g.Enter(n.Map, new Pt(n.X + 1, n.Y));
            if (allies > 0) g.FormParty(allies, ThongThien.ROLE);
            g.Tick(DT); g.Events.Clear(); return g;
        }
        static Game Entered() { var g = AtNdd(); Assert.IsTrue(g.EnterTtd(), g.TtdWhy()); g.Events.Clear(); return g; }
        /// <summary>Hạ mọi quái giết được của ải</summary>
        static void KillAll(Game g) { foreach (var m in g.Mobs) if (m.Hp > 0 && !g.IsProp(m)) m.Hp = 0; }
        static void Open(Game g, bool god = false)
        {
            var v = g.Dungeon.Ttd; var gd = Mob(g, v.GuideId); Near(g, gd);
            var ch = Mob(g, v.ChestId); if (ch != null) { Near(g, ch); Assert.IsTrue(g.TtdChest()); Near(g, gd); }
            Assert.IsNull(g.TtdOpenWhy(god)); Assert.IsTrue(g.TtdOpen(god)); Assert.AreEqual("fight", v.Phase);
        }

        [Test]
        public void NhamDoanhDoanhVaDieuKien()
        {
            var n = World.Npc(ThongThien.NPC_ID); Assert.IsNotNull(n); Assert.AreEqual(ThongThienGen.TOWN, n.Map); Assert.AreEqual(ThongThien.ROLE, n.Role);
            Assert.AreEqual("phu", World.MAP[ThongThienGen.MAP].Kind, "map 6019 là phó bản");
            foreach (var t in ThongThienGen.MOBS.Values) Assert.IsNotNull(t.Model, t.Key);
            var g = AtNdd(80, 0); StringAssert.Contains("5 thành viên", g.TtdWhy());
            g.FormParty(4, ThongThien.ROLE); Assert.IsNull(g.TtdWhy());
            g.Allies[0].Lvl = 70; StringAssert.Contains("cấp độ 80", g.TtdWhy());
        }

        [Test]
        public void BayAiRuongVaLatBai()
        {
            var g = Entered(); var d = g.Dungeon; var v = d.Ttd;
            Assert.IsTrue(g.InTtd); Assert.AreEqual(ThongThienGen.MAP, g.Map.Def.Id); Assert.AreEqual("prep", v.Phase); Assert.AreEqual(1, d.Stage);
            Assert.IsNotNull(Mob(g, v.WrdId), "Ngô Nhân Đạo ở khu hồi sinh");
            for (int st = 1; st <= ThongThien.LAST; st++)
            {
                Assert.AreEqual(st, d.Stage); Open(g);
                // Ải 1: boss ra ở giây 60; ải 5: kiếm thức tỉnh dần
                if (st == 1) { v.T = ThongThien.ST1_BOSS; Step(g); Assert.IsNotNull(Mob(g, v.BossId), "Tiêu Dương ra đánh"); }
                if (st == 5) { v.T = 151; Step(g); Assert.AreEqual(9, v.Woke); }
                for (int k = 0; k < 6 && d.Ttd.Phase == "fight"; k++) { KillAll(g); Step(g, 2); }
                if (st < ThongThien.LAST)
                {
                    Assert.AreEqual("prep", v.Phase, "qua ải " + st); Assert.AreEqual(st + 1, d.Stage);
                    StringAssert.Contains("Bảo Rương", g.TtdOpenWhy(false), "phải mở rương trước");
                    var ch = Mob(g, v.ChestId); Near(g, ch); Assert.IsTrue(g.TtdChest()); Assert.IsTrue(v.CardsOpen);
                    int bag = g.C.Bag.Count; Assert.IsTrue(g.TtdFlip(false)); Assert.AreEqual(0, v.FreeLeft);
                    StringAssert.Contains("Thông Thiên Lệnh", g.TtdFlipWhy(true));
                }
            }
            Assert.AreEqual("end", v.Phase, "qua ải 7 sang kết cục"); Assert.IsNotNull(Mob(g, v.ChestId));
            StringAssert.Contains("Bảo Rương", g.TtdLeaveWhy());
            Near(g, Mob(g, v.ChestId)); Assert.IsTrue(g.TtdChest()); Near(g, Mob(g, v.GuideId)); Assert.IsNull(g.TtdLeaveWhy());
            Assert.IsTrue(g.TtdLeave()); Assert.IsFalse(g.InTtd); Assert.AreEqual(ThongThienGen.TOWN, g.Map.Def.Id);
        }

        [Test]
        public void ThuaVaKhuHoiSinh()
        {
            var g = Entered(); var v = g.Dungeon.Ttd; Open(g);
            g.Player.Hp = 0; g.Player.State = "dead"; g.Revive(true);
            Assert.IsTrue(v.InDeath); Assert.IsTrue(g.TtdAtDeath); StringAssert.Contains("Thông Thiên Lệnh", g.TtdBackWhy());
            g.C.Mats[ThongThien.TTL] = 1; Near(g, Mob(g, v.WrdId)); Assert.IsTrue(g.TtdBack()); Assert.IsFalse(v.InDeath);
            Assert.AreEqual(ThongThien.BACK_TTL, g.TtdSpecial, "quay lại trận làm bộ đếm +1");
            v.PhaseLeft = 0; Step(g); Assert.AreEqual("prep", v.Phase); Assert.AreEqual(1, v.Fails); Assert.AreEqual(1, g.Dungeon.Stage);
        }

        [Test]
        public void GianLanBoDemVaAiAn()
        {
            var g = Entered(); var d = g.Dungeon; var v = d.Ttd;
            g.C.Mats[ThongThien.TTL] = 30;
            Open(g, true); Assert.AreEqual(28, g.TtlHave()); Assert.AreEqual(ThongThien.GOD_TTL, g.TtdSpecial);
            Assert.IsTrue(g.Player.Buffs.Exists(b => b.Id == "ttd_than"), "Thiên thần hạ phàm");
            v.T = ThongThien.ST1_BOSS; Step(g); KillAll(g); Step(g, 3); Assert.AreEqual(2, d.Stage);
            Near(g, Mob(g, v.ChestId)); Assert.IsTrue(g.TtdChest());
            // Lá trả phí: 2 lệnh, bộ đếm +2; bộ đếm chạm 600 thì ra Thiên Môn Kim Lệnh và về 0
            g.C.Mats[ThongThien.K_SPECIAL] = ThongThien.SPECIAL_MAX - 2; double kim = g.C.Mats[TrangBiBo.KIM];
            Assert.IsTrue(g.TtdFlip(true)); Assert.AreEqual(0, g.TtdSpecial); Assert.Greater(g.C.Mats[TrangBiBo.KIM], kim);
            // Bước chuẩn bị ải 7 với bộ đếm đủ (do quay lại trận, gian lận): ải ẩn
            d.Stage = ThongThien.LAST; g.C.Mats[ThongThien.K_SPECIAL] = ThongThien.SPECIAL_MAX; Assert.IsTrue(g.TtdHiddenNext);
            Near(g, Mob(g, v.GuideId)); Assert.IsTrue(g.TtdOpen(false)); Assert.AreEqual(ThongThien.HIDDEN, d.Stage);
            var b = Mob(g, v.BossId); b.Hp = b.St.HpMax * 0.05; Step(g); Assert.AreEqual("end", v.Phase); Assert.AreEqual(0, g.TtdSpecial, "vượt ải ẩn thì bộ đếm về 0");
        }

        [Test]
        public void ThaiHuVaoCanhVaThuong()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 3);
            Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = 80; c.Stat.Time = 3600 * 1000; g.Refresh();
            var n = World.Npc(ThaiHu.NPC_IN); Assert.IsNotNull(n); Assert.AreEqual(ThaiHu.ROLE_TD, n.Role);
            g.Enter(n.Map, new Pt(n.X + 1, n.Y)); g.Tick(DT);
            c.Money = TrangBiBo.Money(100); c.LsT = 1000;
            Assert.IsNull(g.ThuWhy()); Assert.IsTrue(g.EnterThu()); var v = g.Dungeon.Thu;
            Assert.AreEqual(ThaiHuGen.MAP, g.Map.Def.Id); Assert.AreEqual(1, g.ThuToday); Assert.AreEqual(1, v.Rings, "một mình một lưu phái");
            for (int i = 0; i < Math.Ceiling(ThaiHu.STEP * 2 / DT) + 2; i++) Step(g);
            Assert.IsTrue(v.Up); Assert.AreEqual(ThaiHu.PER_RING, v.Ids.Count);
            double xp = c.Xp + c.Lvl * 0; foreach (var id in v.Ids) { var m = Mob(g, id); if (m != null) m.Hp = 0; }
            Step(g, 2); Assert.IsTrue(v.Done); Assert.IsFalse(v.Up);
            Assert.IsTrue(g.ThuLeave()); Assert.IsFalse(g.InThu);
            // Lượt sau tốn 40 linh thạch; đủ 6 lượt thì có thưởng hoàn thành
            NearNpc(g, ThaiHu.NPC_IN); Assert.IsNull(g.ThuWhy()); Assert.IsTrue(g.EnterThu()); Assert.AreEqual(1000 - ThaiHu.NEXT_LST, c.LsT);
            g.ThuLeave(); c.Mats[ThaiHu.K_N] = ThaiHu.DAY_MAX; NearNpc(g, ThaiHu.NPC_IN);
            StringAssert.Contains("6 lần", g.ThuWhy()); Assert.IsNull(g.ThuMaxWhy()); Assert.IsTrue(g.ThuMax()); Assert.IsNotNull(g.ThuMaxWhy());
        }

        [Test]
        public void BatQuaiBaiVaTrangSucThaiHu()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 3);
            Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = 80; g.Refresh(); NearNpc(g, ThaiHu.NPC_IN); g.Tick(DT);
            // Đổi bài Khôn: 5 danh vọng, tối đa 20 lần mỗi ngày
            c.Mats[ThaiHu.VongOfP(470)] = 2; double fame = c.Fame;
            Assert.IsTrue(g.ThuPai(470)); Assert.AreEqual(fame + ThaiHu.PAI_FAME, c.Fame); Assert.AreEqual(1, g.ThuPaiUsed(470));
            // Đủ bộ tám bài đổi Thái Hư Huyễn Ngọc
            foreach (var p in BatQuai.VONG_P) c.Mats[ThaiHu.VongOfP(p)] = Math.Max(1, c.Mats[ThaiHu.VongOfP(p)]);
            Assert.IsTrue(g.ThuHasSet()); Assert.IsTrue(g.ThuSetJewel(0)); Assert.IsNotNull(c.Bag.Find(it => it.T == ThaiHu.JWL[0]));
            StringAssert.Contains("hôm nay", g.ThuSetWhy(true).ToLower());
            // Nâng trang sức: Thần Du giao việc, Mạc Tam luyện tinh kim một lần, Kỳ kim từ Thợ rèn Lưu
            Assert.IsTrue(g.ThuJwlStart()); Assert.AreEqual(1, g.ThuTsk);
            var mt = World.NpcsOf(ThaiHu.MO_TAM_TOWN).Find(x => x.Name == ThaiHu.MO_TAM_NAME); Assert.IsNotNull(mt);
            g.Enter(ThaiHu.MO_TAM_TOWN, new Pt(mt.X + 1, mt.Y)); g.Player.X = g.Player.Px = mt.X + 1; g.Player.Y = g.Player.Py = mt.Y;
            Assert.IsTrue(g.ThuMoTalk()); Assert.AreEqual(2, g.ThuTsk);
            c.Mats[TrangBiBo.CO_LINH] = ThaiHu.BANG_CL; Assert.IsTrue(g.ThuBang());
            c.Mats[WeaponKf.THIEN_THACH] = ThaiHu.ONE_TT; Assert.IsTrue(g.ThuNop()); c.Money = TrangBiBo.Money(ThaiHu.ONE_VANG + 10);
            Assert.IsNull(g.ThuRefineWhy(0)); Assert.IsTrue(g.ThuRefine(0)); Assert.AreEqual(3, g.ThuTsk);
            Assert.IsTrue(g.ThuChuy()); StringAssert.Contains("Linh Bảo Sơn", g.ThuHammerWhy());
            c.Mats[Shops.MatKey(ThaiHu.KY_KIM, true)] = 1;
            Assert.IsNull(g.ThuUpWhy(0)); Assert.IsTrue(g.ThuUp(0)); Assert.IsNotNull(c.Bag.Find(it => it.T == ThaiHu.JWL_UP[0])); Assert.AreEqual(0, g.ThuTsk);
        }
    }
}
