// Kiếm Đãng Yến Vân vòng A15 tới A18: hình thức Sao chép (10 Thiên Kiêu Lệnh, năm boss, Chân Thiên Thần hạ phàm, thưởng rương), mở rương,
// bản Anh Hùng, auto vào từ Lạc Phi, vượt đủ năm ải; docs/thiet-ke/kiem-dang-yen-van.md mục 6, 7
using System;
using System.Collections.Generic;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class YenVanCopyTests
    {
        bool jx2Was;
        [SetUp] public void Jx2() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;

        const double DT = 0.05;
        static readonly List<string> logs = new List<string>();
        static void Step(Game g, int n = 1, bool heal = true)
        {
            for (int i = 0; i < n; i++)
            {
                if (heal) { g.Player.Hp = g.Player.St.HpMax; foreach (var a in g.Allies) if (a.Hp > 0) a.Hp = a.St.HpMax; }
                g.Tick(DT); foreach (var e in g.Events) if (e is LogEvent le) logs.Add(le.Text); g.Events.Clear();
            }
        }

        /// <summary>Người chơi Võ Đang đứng cạnh Lạc Phi ở Thành Đô với đội 7 bot đủ cấp (bản Thường cấp 95, Anh Hùng cấp 100)</summary>
        static Game AtLacPhi(int mode = YenVan.NORMAL, int allies = 7)
        {
            logs.Clear();
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 3);
            Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = mode == YenVan.HERO ? 100 : 95; c.Stat.Time = 3600 * 1000; g.Refresh();
            g.Enter(YenVanGen.TOWN, new Pt(YenVanGen.LAC_PHI[0] + 1, YenVanGen.LAC_PHI[1]));
            if (allies > 0) g.FormParty(allies, YenVan.ROLE, mode == YenVan.HERO ? 100 : 0);
            g.Events.Clear(); return g;
        }
        static void NearGuide(Game g) { var gd = g.Mobs.Find(m => m.Id == g.Dungeon.Yv.GuideId); g.Player.X = g.Player.Px = gd.X + 1; g.Player.Y = g.Player.Py = gd.Y; g.Player.Path.Clear(); }
        static void KillBosses(Game g)
        {
            var y = g.Dungeon.Yv;
            for (int k = 0; k < 6 && y.Phase == "fight"; k++) { foreach (var id in y.Bosses) { var b = g.Mobs.Find(m => m.Id == id); if (b != null) b.Hp = 0; } Step(g, 2); }
        }

        /// <summary>Vào bản Thường, bước chuẩn bị ải 1, có tkl Thiên Kiêu Lệnh (lk là phần khóa), đứng cạnh Thanh Diên</summary>
        static Game AtCopyPrep(double tkl = 12, double lk = 3)
        {
            var g = AtLacPhi(); Assert.IsTrue(g.EnterYenVan(YenVan.NORMAL), g.YenVanWhy(YenVan.NORMAL));
            g.C.Mats[ThuongHai.TKL] = tkl - lk; g.C.Mats[Shops.LOCK + ThuongHai.TKL] = lk; NearGuide(g); return g;
        }

        [Test]
        public void SaoChepTraMuoiLenhSangAiSau()
        {
            var g = AtCopyPrep(); var y = g.Dungeon.Yv;
            Assert.IsNull(g.YvCopyWhy());
            Assert.IsTrue(g.YvCopy());
            Assert.IsTrue(y.Copy); Assert.AreEqual(YenVan.COPY_STAGE, g.Dungeon.Stage); Assert.AreEqual("prep", y.Phase);
            Assert.AreEqual(0, g.C.Mats[Shops.LOCK + ThuongHai.TKL], 1e-9, "lệnh khóa dùng trước"); Assert.AreEqual(2, g.C.Mats[ThuongHai.TKL], 1e-9);
            var gd = g.Mobs.Find(m => m.Id == y.GuideId); Assert.AreEqual(YenVan.NPC[YenVan.GUIDE[6]], gd.Name, "Hoa Thánh Lạc Phi dẫn đường");
            Assert.AreEqual(1, g.YenVanToday, "Sao chép dùng chung lượt đã vào");
            // Không mở lại được, không có ở bản Anh Hùng, thiếu lệnh thì báo
            StringAssert.Contains("ải 1", g.YvCopyWhy());
            var g2 = AtCopyPrep(9, 0); StringAssert.Contains("không đủ 10", g2.YvCopyWhy()); Assert.IsFalse(g2.YvCopy()); Assert.AreEqual(9, g2.C.Mats[ThuongHai.TKL], 1e-9);
            var g3 = AtLacPhi(YenVan.HERO); Assert.IsTrue(g3.EnterYenVan(YenVan.HERO), g3.YenVanWhy(YenVan.HERO)); g3.C.Mats[ThuongHai.TKL] = 20; NearGuide(g3);
            StringAssert.Contains("bản Thường", g3.YvCopyWhy());
        }

        [Test]
        public void SaoChepNamBossChanThienThanVaThuong()
        {
            var g = AtCopyPrep(); var y = g.Dungeon.Yv; var c = g.C; Assert.IsTrue(g.YvCopy()); NearGuide(g);
            double hp0 = g.Player.St.HpMax, cd0 = g.Player.St.CritD, cdef0 = g.Player.St.CritDef, fame0 = c.Mats[YenVan.K_FAME], xp0 = c.Xp, lv0 = c.Lvl;
            Assert.IsTrue(g.YvOpen());
            // Năm boss Sao chép cùng ra theo mẫu Sao chép của server
            Assert.AreEqual(5, y.Bosses.Count);
            foreach (var npc in new[] { "zr", "yy", "syy", "sl", "hy" })
            {
                var key = YenVan.MobKey(npc, YenVan.NORMAL, true); Assert.IsTrue(key.EndsWith("-Sao chép"), key);
                Assert.IsTrue(y.Bosses.Exists(id => g.Mobs.Find(m => m.Id == id).St.HpMax == YenVanGen.MOBS[key].Hp), npc);
            }
            // Chân Thiên Thần hạ phàm: sinh lực ×10, sát thương bạo kích +50%, phòng thủ bạo kích +10%, bạo kích, miễn dịch, đầy máu
            var p = g.Player; var god = p.Buffs.Find(b => b.Id == "yv_than"); Assert.IsNotNull(god);
            Assert.AreEqual(hp0 * YenVan.GOD_HP_K, p.St.HpMax, 1e-6); Assert.AreEqual(p.St.HpMax, p.Hp, 1e-6);
            Assert.AreEqual(cd0 + YenVan.GOD_CRITD, p.St.CritD, 1e-9); Assert.AreEqual(cdef0 + YenVan.GOD_CRITDEF, p.St.CritDef, 1e-9);
            Assert.AreEqual(YenVan.GOD_CRIT, god.Crit.Value, 1e-9); Assert.AreEqual(1, god.Immune.Value, 1e-9);
            foreach (var a in g.Allies) Assert.IsTrue(a.Buffs.Exists(b => b.Id == "yv_than"), a.Name);
            // Đổi đồ dựng lại bảng chỉ số thì Chân Thiên Thần chỉnh lại theo bảng mới
            g.Refresh(); Step(g, 1); Assert.AreEqual(hp0 * YenVan.GOD_HP_K, p.St.HpMax, 1e-6);
            // Hạ đủ năm boss: kinh nghiệm 14,1 triệu × hệ số lưu phái, +10 danh vọng, 5 + 5 rương, không lật bài, gỡ Chân Thiên Thần
            KillBosses(g); Assert.AreEqual("flip", y.Phase);
            double want = YenVan.Xp(YenVan.XP_COPY * YenVan.RouteK(y.Routes), lv0, c.Rebirth);
            if (c.Lvl == lv0) Assert.AreEqual(xp0 + want, c.Xp, 1e-6);
            Assert.AreEqual(fame0 + YenVan.FAME_COPY, c.Mats[YenVan.K_FAME], 1e-9);
            Assert.AreEqual(YenVan.COPY_CHEST_IB, c.Mats[YenVan.CHEST_IB], 1e-9); Assert.AreEqual(YenVan.COPY_CHEST, c.Mats[YenVan.CHEST], 1e-9);
            Assert.IsNull(y.Flip, "Sao chép không lật bài");
            Assert.IsFalse(p.Buffs.Exists(b => b.Id == "yv_than")); Assert.AreEqual(hp0, p.St.HpMax, 1e-6);
            Assert.AreEqual(YenVan.FLIP_T_LAST, y.PhaseLeft, 0.2, "ải cuối của Sao chép");
            y.PhaseLeft = 0.05; Step(g, 2); Assert.IsNull(g.Dungeon, "xong Sao chép thì về thành");
        }

        [Test]
        public void SaoChepThuaThiDanhLaiAiSau()
        {
            var g = AtCopyPrep(); var y = g.Dungeon.Yv; Assert.IsTrue(g.YvCopy()); NearGuide(g);
            double hp0 = g.Player.St.HpMax; Assert.IsTrue(g.YvOpen());
            y.PhaseLeft = 0.05; Step(g, 2);
            Assert.AreEqual("prep", y.Phase); Assert.AreEqual(YenVan.COPY_STAGE, g.Dungeon.Stage); Assert.IsTrue(y.Copy);
            Assert.IsFalse(g.Player.Buffs.Exists(b => b.Id == "yv_than")); Assert.AreEqual(hp0, g.Player.St.HpMax, 1e-6, "thua thì gỡ Chân Thiên Thần");
            // Rời phó bản giữa trận cũng gỡ
            NearGuide(g); Assert.IsTrue(g.YvOpen()); Assert.AreEqual(hp0 * YenVan.GOD_HP_K, g.Player.St.HpMax, 1e-6);
            g.LeaveDungeon("rời"); Assert.AreEqual(hp0, g.Player.St.HpMax, 1e-6); Assert.IsFalse(g.Player.Buffs.Exists(b => b.Id.StartsWith("yv_")));
        }

        [Test]
        public void SaoChepAutoVaDongDoiDanhXong()
        {
            // Người chơi tự trả lệnh mở Sao chép; auto đi tới Lạc Phi mở ải 6, cả đội (auto và bot đồng đội) đánh boss gần nhất tới hết năm boss.
            // Máu server (22 triệu cho năm boss) đội cấp 95 chưa hạ kịp trong 5 phút (mục 9 tài liệu), nên test hạ hệ số máu như khi soi kịch bản.
            // Từ 28/12/2026 dòng đồ theo server (trang-bi-su-mon-chien-truong.md mục 8: đồ ngẫu nhiên không còn dòng tiềm năng, đồ vàng không có
            // dòng ngẫu nhiên) nên đội đánh chậm hơn: với 0,3 đội cần khoảng 557 giây, hạ xuống 0,15 để test vẫn soi kịch bản trong một lượt
            double hk = YenVan.HP_K; YenVan.HP_K = 0.15;
            try
            {
                var g = AtCopyPrep(); g.C.Bot.AutoQuest = false; Assert.IsTrue(g.YvCopy()); var y = g.Dungeon.Yv;
                var bot = new LacKiem.Bot.Bot(g); bot.Start(); g.Events.Clear(); int deaths = 0; double t = 0;
                for (; t < 330 && y.Phase != "flip" && g.Dungeon != null; t += DT)
                {
                    g.Tick(DT); bot.Tick(DT);
                    foreach (var e in g.Events) { bot.OnEvent(e); if (e is DeathEvent) deaths++; }
                    g.Events.Clear();
                }
                TestContext.WriteLine($"Sao chép: {t:0.0} giây, {deaths} lần gục");
                Assert.AreEqual("flip", y.Phase, "auto và đồng đội hạ đủ năm boss trong một lượt 5 phút");
                Assert.AreEqual(0, deaths, "Chân Thiên Thần hạ phàm giữ cả đội đứng vững");
                Assert.AreEqual(YenVan.COPY_CHEST_IB, g.C.Mats[YenVan.CHEST_IB], 1e-9);
            }
            finally { YenVan.HP_K = hk; }
        }

        [Test]
        public void MoBaoRuong()
        {
            var g = AtLacPhi(YenVan.NORMAL, 0); var c = g.C;
            Assert.IsTrue(Shops.Usable(YenVan.CHEST_IB)); Assert.IsTrue(Shops.Usable(YenVan.CHEST));
            StringAssert.Contains("JD_IB1", Shops.UseLine(YenVan.CHEST_IB, false));
            c.Mats[Shops.MatKey(YenVan.CHEST_IB, true)] = 1; c.Mats[YenVan.CHEST_IB] = 2; c.Mats[YenVan.CHEST] = 3;
            int n0 = logs.Count; logs.Clear();
            Assert.IsNull(g.UseGoodsWhy(YenVan.CHEST_IB)); Assert.IsTrue(g.UseGoods(YenVan.CHEST_IB));
            Assert.AreEqual(0, c.Mats[Shops.MatKey(YenVan.CHEST_IB, true)], 1e-9, "rương khóa mở trước"); Assert.AreEqual(2, c.Mats[YenVan.CHEST_IB], 1e-9);
            for (int i = 0; i < 3; i++) Assert.IsTrue(g.UseGoods(YenVan.CHEST));
            Assert.AreEqual(0, c.Mats[YenVan.CHEST], 1e-9);
            foreach (var e in g.Events) if (e is LogEvent le) logs.Add(le.Text); g.Events.Clear();
            Assert.AreEqual(4, logs.FindAll(l => l.StartsWith("Mở Bảo rương")).Count, "mỗi rương một lá");
            Assert.IsNotNull(g.UseGoodsWhy(YenVan.CHEST), "hết rương");
        }

        [Test]
        public void AnhHungDungSoChieuCap20()
        {
            var g = AtLacPhi(YenVan.HERO); Assert.IsTrue(g.EnterYenVan(YenVan.HERO), g.YenVanWhy(YenVan.HERO)); NearGuide(g); Assert.IsTrue(g.YvOpen());
            var y = g.Dungeon.Yv; var zr = g.Mobs.Find(m => m.Id == y.Bosses[0]);
            Assert.AreEqual(YenVanGen.MOBS[YenVan.MobKey("zr", YenVan.HERO)].Hp, zr.St.HpMax, 1e-6, "máu boss Anh Hùng");
            Step(g, 101); var z = g.Zones.Find(q => q.Skill?.Id == "yv_hoaquyen"); Assert.IsNotNull(z);
            Assert.AreEqual(YenVanScript.DMG["hoaquyen"].Hero, z.Coef * zr.St.Patk, 1e-6, "Hỏa Quyền cấp 20");
        }

        [Test]
        public void VuotDuNamAiRoiVeThanh()
        {
            var g = AtLacPhi(); Assert.IsTrue(g.EnterYenVan(YenVan.NORMAL)); var y = g.Dungeon.Yv;
            g.CxxFameInit(); double fame0 = g.C.Mats[YenVan.K_FAME];
            for (int st = 1; st <= YenVan.LAST; st++)
            {
                Assert.AreEqual(st, g.Dungeon.Stage); Assert.AreEqual("prep", y.Phase);
                NearGuide(g); Assert.IsTrue(g.YvOpen(), g.YvOpenWhy());
                KillBosses(g); Assert.AreEqual("flip", y.Phase, "qua ải " + st);
                Assert.IsTrue(g.YvFreeCard(g.YvFreeAuto()), "lá miễn phí ải " + st);
                y.PhaseLeft = 0.05; Step(g, 2);
            }
            Assert.IsNull(g.Dungeon, "qua ải 5, hết giờ lật bài thì về thành"); Assert.AreEqual(YenVanGen.TOWN, g.Map.Def.Id);
            Assert.AreEqual(fame0 + YenVan.LAST * YenVan.FAME_STAGE, g.C.Mats[YenVan.K_FAME], 1e-9, "danh vọng Chiết Xung Xã cộng mỗi ải");
        }

        [Test]
        public void AutoVaoTuLacPhiKhongTraLenh()
        {
            // Mặc định trong game auto chỉ đánh và nhặt (AutoQuest tắt): đứng cạnh Lạc Phi thì auto tự vào
            var g = AtLacPhi(); g.C.Bot.AutoQuest = false; var bot = new LacKiem.Bot.Bot(g); bot.Start(); g.Events.Clear();
            g.C.Mats[ThuongHai.TKL] = 50;
            for (int i = 0; i < 200 && g.Dungeon == null; i++) { g.Tick(DT); bot.Tick(DT); g.Events.Clear(); }
            Assert.IsTrue(g.InYenVan, "auto vào bản Thường khi đủ điều kiện"); Assert.AreEqual(YenVan.NORMAL, g.Dungeon.Yv.Mode);
            // Bước chuẩn bị ải 1: auto mở ải thường, không trả lệnh mở Sao chép
            for (int i = 0; i < 1200 && g.Dungeon.Yv.Phase == "prep"; i++) { g.Tick(DT); bot.Tick(DT); g.Events.Clear(); }
            Assert.AreEqual("fight", g.Dungeon.Yv.Phase); Assert.IsFalse(g.Dungeon.Yv.Copy); Assert.AreEqual(50, g.C.Mats[ThuongHai.TKL], 1e-9);
            // Không đủ đội thì auto không vào
            var g2 = AtLacPhi(YenVan.NORMAL, 0); g2.C.Bot.AutoQuest = false; var bot2 = new LacKiem.Bot.Bot(g2); bot2.Start(); g2.Events.Clear();
            for (int i = 0; i < 200; i++) { g2.Tick(DT); bot2.Tick(DT); g2.Events.Clear(); }
            Assert.IsNull(g2.Dungeon);
        }
    }
}
