// Kiếm Đãng Yến Vân vòng A1 (dữ liệu, tọa độ sinh từ server) và A2 (khung phó bản chung, Tàng Kiếm giữ nguyên); docs/thiet-ke/kiem-dang-yen-van.md
using System;
using System.Collections.Generic;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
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
            Assert.AreEqual(790, YenVan.TransLevel(7, 90));
            // Lá miễn phí Anh Hùng: châu cộng món khác đủ 100%
            double sum = 0; foreach (var x in ThuongHai.CARD_FREE_HERO) sum += x; foreach (var x in YenVan.CARD_FREE_HERO_GOODS) sum += x.Pct;
            Assert.AreEqual(100, sum, 1e-6);
        }

        [Test]
        public void TuanBatDauThuHai()
        {
            // 28/12/2026 là thứ Hai: 23 giờ 59 Chủ nhật 27/12 thuộc tuần trước, 0 giờ thứ Hai sang tuần mới, cả tuần tới Chủ nhật 3/1 cùng tuần
            double sun = YenVan.WeekOf(At(2026, 12, 27, 23, 59)), mon = YenVan.WeekOf(At(2026, 12, 28, 0, 0)), nextSun = YenVan.WeekOf(At(2027, 1, 3, 23, 59));
            Assert.AreEqual(sun + 1, mon); Assert.AreEqual(mon, nextSun); Assert.AreEqual(mon + 1, YenVan.WeekOf(At(2027, 1, 4, 0, 0)));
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
            Assert.IsFalse(g.TkAuto()); Assert.IsNull(g.DungeonGoal());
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
    }
}
