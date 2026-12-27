// Mật thất sư môn, Sát Thủ Đường, truy nã sát thủ, Tàng Bảo Đồ (Data/MatThat.cs, SatThu.cs, MatThatGen.cs; Sim/Game.MatThat.cs, Game.SatThu.cs,
// Game.SatThuDuong.cs; docs/thiet-ke/mat-that-sat-thu.md; chủ dự án chốt 27/12/2026)
using System;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class MatThatTests
    {
        const double DT = 0.05;
        static double At(int y, int mo, int d, int h, int mi) => new DateTimeOffset(y, mo, d, h, mi, 0, TimeSpan.FromHours(7)).ToUnixTimeMilliseconds();
        bool jx2Was;
        [SetUp] public void Nap() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;

        static void Step(Game g, int n = 1) { for (int i = 0; i < n; i++) { g.Tick(DT); g.Events.Clear(); if (!g.Dead) g.Player.Hp = g.Player.St.HpMax; } }
        /// <summary>Nhân vật Thiếu Lâm cấp lv đứng cạnh Tiếp dẫn sư môn Huyền Không</summary>
        static Game AtRecept(double lv = 60)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
            Assert.IsTrue(g.TestBoost("thieulam")); c.Lvl = lv; g.Refresh();
            var n = World.Npc(MatThat.FACTIONS[0].Npc); Assert.IsNotNull(n, "Tiếp dẫn sư môn Thiếu Lâm có trong World.NPCS");
            g.Enter(n.Map, new Pt(n.X + 1, n.Y)); g.Tick(DT); g.Events.Clear();
            c.Mats[HanhCuoc.CARD["thieulam"].Key] = 5; return g;
        }
        static void KillAll(Game g) { foreach (var m in g.Mobs) if (m.Kind == "mob" && !g.IsProp(m)) m.Hp = 0; }

        [Test]
        public void DuLieuMatThat()
        {
            Assert.AreEqual(7, MatThat.FACTIONS.Length);
            Assert.AreEqual(14, MatThatGen.ROUTES.Length);
            for (int f = 0; f < 7; f++)
            {
                Assert.IsTrue(World.MAP.Has(MatThatGen.ROOM[f]), "mật thất " + MatThatGen.ROOM[f]);
                Assert.AreEqual(MatThat.FACTIONS[f].Sect, MatThatGen.SECT[f]);
                Assert.AreEqual(20, MatThatGen.GUARD[f].Length, "mười chỗ thủ vệ");
                var m = Game.GetMap(MatThatGen.ROOM[f]);
                for (int k = 0; k < 10; k++) Assert.IsNotNull(PathFind.NearestFree(m, new Pt(MatThatGen.GUARD[f][k * 2], MatThatGen.GUARD[f][k * 2 + 1])));
                for (int t = 1; t <= 3; t++) Assert.IsNotNull(ItemLooks.Goods(MatThat.Totem(MatThat.FACTIONS[f].Sect, t)), "tín vật");
            }
            foreach (var r in MatThatGen.ROUTES)
                for (int d = 1; d <= 9; d++) { Assert.IsTrue(MatThatGen.MOBS.ContainsKey(MatThat.GuardKey(r, d))); Assert.IsTrue(MatThatGen.MOBS.ContainsKey(MatThat.BossKey(r, d))); }
            // Bảng ải Thiếu Lâm tục gia (stage_info.lua): độ khó 1 ải 1 có 4 thủ vệ, 600 giây, hạ 12; ải 7 có 6, 420 giây, hạ 30; ải 9 là 600 giây 1 cao thủ
            int ri = MatThat.RouteIdx("jx2");
            Assert.AreEqual(4, MatThat.StageCount(ri, 1, 1)); Assert.AreEqual(600, MatThat.StageTime(ri, 1, 1)); Assert.AreEqual(12, MatThat.StageNeed(ri, 1, 1));
            Assert.AreEqual(6, MatThat.StageCount(ri, 1, 7)); Assert.AreEqual(420, MatThat.StageTime(ri, 1, 7)); Assert.AreEqual(30, MatThat.StageNeed(ri, 1, 7));
            Assert.AreEqual(600, MatThat.StageTime(ri, 1, 9)); Assert.AreEqual(1, MatThat.StageNeed(ri, 1, 9));
            // Rương (TB_DROP_INFO): độ khó 1 ải 4 có 10 tín vật cấp 1; độ khó 8 ải 4 có 72 cấp 3
            CollectionAssert.AreEqual(new[] { 10, 0, 0 }, MatThat.Drop(1, 4)); CollectionAssert.AreEqual(new[] { 0, 0, 72 }, MatThat.Drop(8, 4)); CollectionAssert.AreEqual(new[] { 0, 0, 0 }, MatThat.Drop(1, 3));
            Assert.AreEqual(1, MatThat.StartMax(60)); Assert.AreEqual(2, MatThat.StartMax(75)); Assert.AreEqual(3, MatThat.StartMax(85)); Assert.AreEqual(4, MatThat.StartMax(95));
            Assert.AreEqual(6, MatThat.RouteNo("jx31"), "Đường Môn Nhậm Hiệp dùng bảng Đường Môn");
        }

        [Test]
        public void VaoDanhQuaAiNhanRuong()
        {
            var g = AtRecept(); var c = g.C;
            StringAssert.Contains("độ khó 1 tới 1", g.MtWhy(2));
            Assert.IsNull(g.MtWhy(1), g.MtWhy(1));
            Assert.IsTrue(g.EnterMatThat(1)); Assert.IsTrue(g.InMatThat); Assert.AreEqual(MatThatGen.ROOM[0], g.Map.Def.Id);
            Assert.AreEqual(4, c.Mats[HanhCuoc.CARD["thieulam"].Key], "nộp một lệnh bài");
            Assert.AreEqual(1, g.MtAttend);
            var t = g.Dungeon.Mt; Assert.AreEqual("prep", t.Phase);
            Assert.IsTrue(g.MtStart(), g.MtStartWhy()); Assert.AreEqual("fight", t.Phase); Assert.AreEqual(4, t.Slot.Length); Assert.AreEqual(12, t.Need);
            // Hạ đủ 12 thủ vệ: thủ vệ gục dựng lại sau 5 giây
            int guard = 0;
            while (t.Phase == "fight" && guard++ < 200) { KillAll(g); Step(g, (int)(MatThat.RESPAWN / DT) + 2); }
            Assert.AreEqual("short", t.Phase); Assert.AreEqual(2, t.Stage);
            // Ải 2, 3 rồi ải 4: rương
            double xp0 = c.Xp; string tv = MatThat.Totem("thieulam", 1);
            for (int s = 2; s <= 4; s++)
            {
                Step(g, (int)(MatThat.SHORT / DT) + 2); Assert.AreEqual("fight", t.Phase, "ải " + s);
                guard = 0; while (t.Phase == "fight" && guard++ < 300) { KillAll(g); Step(g, (int)(MatThat.RESPAWN / DT) + 2); }
            }
            Assert.AreEqual("prep", t.Phase, "qua ải 4 thì chuẩn bị 5 phút"); Assert.AreEqual(5, t.Stage);
            Assert.That(c.Mats[tv], Is.InRange(9, 11), "10 tín vật cấp 1 ±1");
            Assert.AreEqual(105, c.Mats[MatThat.K_SAVE], "lưu tiến độ ở độ khó 1 ải 5");
            // Thua (hết giờ) rồi rời: đọc tiến độ vào lại ải 5, không tốn lệnh bài
            Assert.IsTrue(g.MtStart()); t.Left = 0.01; Step(g); Assert.AreEqual("end", t.Phase);
            g.MtLeave(); Assert.IsFalse(g.InMatThat);
            var n = World.Npc(MatThat.FACTIONS[0].Npc); g.Player.X = g.Player.Px = n.X + 1; g.Player.Y = g.Player.Py = n.Y;
            StringAssert.Contains("Đang lưu tiến độ", g.MtWhy(1));
            Assert.IsTrue(g.MtLoad(), g.MtWhy(0, true)); Assert.AreEqual(5, g.Dungeon.Mt.Stage); Assert.AreEqual(4, c.Mats[HanhCuoc.CARD["thieulam"].Key]);
        }

        [Test]
        public void GucThiTiepAiHayThua()
        {
            var g = AtRecept(); var c = g.C; Assert.IsTrue(g.EnterMatThat(1)); Assert.IsTrue(g.MtStart());
            var t = g.Dungeon.Mt; var p = g.Player; p.Hp = 0; p.State = "dead"; g.Tick(DT);
            Assert.AreEqual("dead", t.Phase);
            StringAssert.Contains("Sư môn mật thất lệnh", g.MtContinueWhy());
            c.Mats[MatThat.LENH] = 2; Assert.IsTrue(g.MtContinue()); Assert.AreEqual("prep", t.Phase, "ải 1 tiếp thì chuẩn bị"); Assert.IsFalse(g.Dead); Assert.AreEqual(0, g.MtLenhHave());
            Assert.IsTrue(g.MtStart()); p = g.Player; p.Hp = 0; p.State = "dead"; g.Tick(DT); Assert.AreEqual("dead", t.Phase);
            g.Revive(true); Assert.AreEqual("end", t.Phase, "hồi sinh khi chưa tiếp ải là thua"); Assert.IsFalse(g.Dead);
        }

        [Test]
        public void TuanMoiXoaTienDoVaDoiPhanThuong()
        {
            var g = AtRecept(); var c = g.C;
            c.Mats[MatThat.K_WEEK] = NangDong.WeekOf(Economy.DayOf(c.Epoch)); c.Mats[MatThat.K_SAVE] = 305; c.Mats[MatThat.K_FAIL] = 0;
            Assert.AreEqual(3, g.MtSaved.Diff);
            Assert.IsTrue(g.MtClear()); Assert.AreEqual(0, g.MtSaved.Diff); Assert.AreEqual(1, g.MtFails); Assert.IsFalse(g.MtBoxOk);
            StringAssert.Contains("50", g.MtResetWhy()); c.Mats[MatThat.LENH] = 50; Assert.IsTrue(g.MtReset()); Assert.IsTrue(g.MtBoxOk);
            c.Mats[MatThat.K_SAVE] = 305; c.Epoch += 7 * 86400e3; Assert.AreEqual(0, g.MtSaved.Diff, "tuần mới xóa tiến độ");
            // Đổi: 5 tín vật cấp 1 lấy Ngũ Hoa; tín vật cấp 3 lấy cấp 1 theo 1:2; 110 cấp 2 lấy tàn quyển thượng
            string t1 = MatThat.Totem("thieulam", 1), t2 = MatThat.Totem("thieulam", 2), t3 = MatThat.Totem("thieulam", 3);
            c.Mats[t1] = 5; Assert.IsTrue(g.MtPot(0), g.MtPotWhy(0)); Assert.AreEqual(1, c.Mats[LatVat.TNT[0]]); Assert.AreEqual(0, c.Mats[t1]);
            c.Mats[t3] = 3; Assert.IsTrue(g.MtDown(3, 3)); Assert.AreEqual(6, c.Mats[t1]);
            c.Mats[t2] = 110; Assert.IsTrue(g.MtTan(0), g.MtTanWhy(0)); Assert.AreEqual(1, c.Mats[BossSuMon.TanKey(ChanVoData.RouteOf(c.Branch), 0)]);
            Assert.AreEqual(110, MatThat.EquipNeed(4, "helm")); Assert.AreEqual(720, MatThat.EquipNeed(5, "weapon"));
        }

        [Test]
        public void TruyNaSatThuVaTangBaoDo()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
            Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = 40; g.Refresh();
            var bd = World.NpcOfRole("jx300", "bounty"); g.Enter(bd.Map, new Pt(bd.X + 1, bd.Y)); g.Tick(DT); g.Events.Clear();
            // Thứ Hai 28/12/2026 lúc 19:59 chưa mở; 20:30 mở; thứ Sáu đóng
            c.Epoch = At(2026, 12, 28, 19, 59); StringAssert.Contains("thứ Hai", g.StWhy());
            Assert.IsFalse(SatThu.KillerOpen(At(2027, 1, 1, 21, 0)));
            c.Epoch = At(2026, 12, 28, 20, 30); Assert.IsNull(g.StWhy(), g.StWhy());
            Assert.IsTrue(g.StAccept()); Assert.AreEqual(1, g.StState); var pos = g.StPosNow; Assert.IsNotNull(pos); Assert.LessOrEqual(pos.Lvl, 40);
            Assert.IsTrue(World.MAP.Has(pos.Map));
            // Tới map: sát thủ đứng ở chỗ; hạ thì chờ trả
            g.Enter(pos.Map, new Pt(pos.X, pos.Y)); Step(g, 2);
            var k = g.Mobs.Find(m => m.Name == g.StKillerName && m.Hp > 0); Assert.IsNotNull(k, "sát thủ đứng trên map");
            k.Hp = 0; g.Tick(DT); Assert.AreEqual(2, g.StState);
            g.Enter(bd.Map, new Pt(bd.X + 1, bd.Y)); double m0 = c.Money; Assert.IsTrue(g.StTurnIn()); Assert.Greater(c.Money, m0); Assert.AreEqual(0, g.StState);
            Assert.IsNotNull(g.StWhy(), "5 phút sau mới nhận lại");
            // Quá 30 phút: thất bại
            c.Epoch += 10 * 60e3; Assert.IsTrue(g.StAccept()); c.Epoch += 31 * 60e3; g.Tick(DT); Assert.AreEqual(0, g.StState);
            // Sát Thủ Lệnh ở Trác Thiên Hành ra Tàng Bảo Đồ hay Pháo hoa
            var tth = World.NpcOfRole("jx350", ChanVoData.ROLE); Assert.IsNotNull(tth); g.Enter(tth.Map, new Pt(tth.X + 1, tth.Y));
            c.Mats[SatThu.LENH] = 1; Assert.IsTrue(g.StLenh(), g.StLenhWhy());
            string got = null; foreach (var kv in c.Mats) if (kv.Value > 0 && (SatThu.IsTbd(kv.Key) || kv.Key == SatThu.PHAO_HOA)) got = kv.Key;
            Assert.IsNotNull(got);
            // Đào Tàng Bảo Đồ ở đúng chỗ
            var tp = MatThatGen.TREASURE_POS[0]; string id = SatThu.TBD + tp.Id; c.Mats[id] = 1;
            StringAssert.Contains(tp.MapName, g.UseGoodsWhy(id));
            g.Enter(tp.Map, new Pt(tp.X, tp.Y)); Assert.IsNull(g.UseGoodsWhy(id), g.UseGoodsWhy(id)); Assert.IsTrue(g.UseGoods(id)); Assert.AreEqual(0, c.Mats[id]);
            // Mảnh mật tịch: 10 mảnh ghép một cuốn
            c.Mats[SatThu.MANH] = 9; StringAssert.Contains("10", g.UseGoodsWhy(SatThu.MANH));
        }

        [Test]
        public void SatThuDuongGiamKinhNghiemTuRuongThu8()
        {
            // KH_Exp_Award đọc số rương đã mở trước đó: rương thứ 7 (đã mở 6) đủ kinh nghiệm, rương thứ 8 (đã mở 7) còn 2/3
            Assert.AreEqual(1, SatThu.BoxDecay(6)); Assert.AreEqual(2.0 / 3, SatThu.BoxDecay(7), 1e-9); Assert.AreEqual(0.5, SatThu.BoxDecay(12)); Assert.AreEqual(0.25, SatThu.BoxDecay(18));
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
            Assert.IsTrue(g.TestBoost("vodang", "jx15")); c.Lvl = 85; g.Refresh();
            var (sk, lv) = SatThu.TopSkill(15); c.Skills[sk] = lv; c.Money = 1e9;
            var n = World.Npc(SatThu.NPC_STD); g.Enter(n.Map, new Pt(n.X + 1, n.Y)); g.Tick(DT); g.Events.Clear();
            c.Epoch = At(2026, 12, 28, 12, 25); Assert.IsTrue(g.EnterStd()); c.Epoch = At(2026, 12, 28, 12, 30); Step(g);
            double Open(double before)
            {
                double hc = 0; foreach (var kv in g.Dungeon.Std.Kind) if (kv.Value == SatThu.HC) hc = kv.Key;
                if (hc == 0) { g.Dungeon.Std.Next[SatThu.HC] = 0; Step(g); foreach (var kv in g.Dungeon.Std.Kind) if (kv.Value == SatThu.HC) hc = kv.Key; }
                g.Mobs.Find(x => x.Id == hc).Hp = 0; g.Tick(DT);
                double cid = 0; foreach (var kv in g.Dungeon.Std.Chest) cid = kv.Key; var ch = g.Mobs.Find(x => x.Id == cid);
                g.Player.X = g.Player.Px = ch.X + 0.5; g.Player.Y = g.Player.Py = ch.Y;
                c.Mats[SatThu.K_STD_OPEN] = before; double x0 = c.Xp, l0 = c.Lvl;
                Assert.IsTrue(g.StdOpen(cid), g.StdOpenWhy(cid)); Assert.AreEqual(l0, c.Lvl, "không lên cấp giữa chừng");
                return c.Xp - x0;
            }
            double full = MatThat.Xp(SatThu.BOX_XP[SatThu.HC], c.Lvl, c.Rebirth);
            Assert.AreEqual(full, Open(6), 1, "rương thứ 7 đủ kinh nghiệm");
            Assert.AreEqual(MatThat.Xp(SatThu.BOX_XP[SatThu.HC] * 2.0 / 3, c.Lvl, c.Rebirth), Open(7), 1, "rương thứ 8 còn 2/3");
        }

        [Test]
        public void SatThuDuongVaoMoRuong()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
            Assert.IsTrue(g.TestBoost("vodang", "jx15")); c.Lvl = 85; g.Refresh();
            var (sk, lv) = SatThu.TopSkill(15); Assert.AreEqual("jx158", sk); c.Skills[sk] = lv; c.Money = 1e9;
            var n = World.Npc(SatThu.NPC_STD); Assert.IsNotNull(n); g.Enter(n.Map, new Pt(n.X + 1, n.Y)); g.Tick(DT); g.Events.Clear();
            c.Epoch = At(2026, 12, 28, 11, 0); StringAssert.Contains("Tạm thời", g.StdWhy());
            c.Epoch = At(2026, 12, 28, 12, 25); Assert.IsNull(g.StdWhy(), g.StdWhy());
            Assert.IsTrue(g.EnterStd()); Assert.IsTrue(g.InStd); Assert.AreEqual(MatThatGen.STD_MAP, g.Map.Def.Id); Assert.AreEqual("ready", g.Dungeon.Std.Phase);
            c.Epoch = At(2026, 12, 28, 12, 30); Step(g);
            Assert.AreEqual("play", g.Dungeon.Std.Phase); Assert.AreEqual(3, g.Dungeon.Std.Kind.Count, "Hương chủ, Phó Đường chủ, Lý Đại Chủy");
            // Hạ Hương chủ: rương và bầy Kim bài sát thủ
            double hc = 0; foreach (var kv in g.Dungeon.Std.Kind) if (kv.Value == SatThu.HC) hc = kv.Key;
            var m = g.Mobs.Find(x => x.Id == hc); m.Hp = 0; g.Tick(DT);
            Assert.AreEqual(1, g.Dungeon.Std.Chest.Count);
            int kb = 0; foreach (var kv in g.Dungeon.Std.Kind) if (kv.Value == SatThu.KB) kb++; Assert.AreEqual(SatThu.KillersOf(SatThu.HC), kb);
            double cid = 0; foreach (var kv in g.Dungeon.Std.Chest) cid = kv.Key; var ch = g.Mobs.Find(x => x.Id == cid);
            g.Player.X = g.Player.Px = ch.X + 0.5; g.Player.Y = g.Player.Py = ch.Y;
            // Đường Minh Đức: nhận việc trước khi mở rương
            Assert.IsTrue(g.StdOpen(cid), g.StdOpenWhy(cid)); Assert.AreEqual(1, c.Mats[SatThu.K_STD_OPEN]); Assert.AreEqual(0, g.Dungeon.Std.Chest.Count);
            // Gục: về Đường Môn
            g.Player.Hp = 0; g.Player.State = "dead"; g.Revive(true); Assert.IsFalse(g.InStd); Assert.AreEqual(SatThu.DEATH_MAP, g.Map.Def.Id);
        }
    }
}
