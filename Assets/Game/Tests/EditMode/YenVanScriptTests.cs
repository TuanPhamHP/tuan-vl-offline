// Kiếm Đãng Yến Vân vòng A6 tới A10: bộ chạy kịch bản chung (mốc giây, mốc máu, pha), chiêu của năm boss, vật bấm, đồng đội và auto;
// docs/thiet-ke/kiem-dang-yen-van.md mục 6
using System;
using System.Collections.Generic;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class YenVanScriptTests
    {
        bool jx2Was;
        [SetUp] public void Jx2() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;

        const double DT = 0.05;

        /// <summary>Một nhịp; heal giữ cả đội đầy máu (để soi kịch bản mà không ai gục), người chơi không né được đòn boss</summary>
        static void Step(Game g, int n = 1, bool heal = true)
        {
            for (int i = 0; i < n; i++)
            {
                if (heal) { g.Player.Hp = g.Player.St.HpMax; foreach (var a in g.Allies) if (a.Hp > 0) a.Hp = a.St.HpMax; }
                g.Player.St.DodgeR = 0; g.Tick(DT); g.Events.Clear();
            }
        }

        /// <summary>Đội 4 người (người chơi Võ Đang cấp 95 hay 100 và 3 đồng đội) đã mở ải st; solo thì bỏ đồng đội sau khi vào</summary>
        static Game Open(int st, int mode = YenVan.NORMAL, bool solo = false)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 3);
            Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = mode == YenVan.HERO ? 100 : 95; c.Stat.Time = 3600 * 1000; g.Refresh();
            g.Enter(YenVanGen.TOWN, new Pt(YenVanGen.LAC_PHI[0] + 1, YenVanGen.LAC_PHI[1])); g.FormParty(3, YenVan.ROLE);
            Assert.IsTrue(g.EnterYenVan(mode), g.YenVanWhy(mode)); g.Events.Clear();
            var y = g.Dungeon.Yv;
            if (st > 1) { g.Dungeon.Stage = st - 1; y.Phase = "flip"; y.PhaseLeft = 0.05; Step(g, 2); }
            Assert.AreEqual(st, g.Dungeon.Stage);
            if (solo) g.Allies.Clear();
            var gd = g.Mobs.Find(m => m.Id == y.GuideId); g.Player.X = g.Player.Px = gd.X + 1; g.Player.Y = g.Player.Py = gd.Y; g.Player.Path.Clear();
            Assert.IsTrue(g.YvOpen()); g.Events.Clear(); return g;
        }

        /// <summary>Nhảy giây của vòng tới t: các bước trước t coi như đã chạy</summary>
        static void Skip(Game g, double t)
        {
            var run = g.Dungeon.Yv.Run; var ph = YenVanScript.STAGES[g.Dungeon.Stage][run.Phase];
            run.T = t; for (int i = 0; i < ph.Steps.Length; i++) if (ph.Steps[i].At >= 0 && ph.Steps[i].At < t) run.Fired.Add(i);
        }
        static Actor Boss(Game g) => g.Mobs.Find(m => m.Id == g.Dungeon.Yv.Bosses[0]);
        static int ZonesOf(Game g, string act) => g.Zones.FindAll(z => !z.Friendly && z.Skill?.Id == "yv_" + act).Count;
        static bool Has(Actor a, string id) => a.Buffs.Exists(b => b.Id == id);
        static void Near(Game g, Actor m) { g.Player.X = g.Player.Px = m.X + 0.5; g.Player.Y = g.Player.Py = m.Y; g.Player.Path.Clear(); }
        static double Dist(Actor a, Actor b) => Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y));

        [Test]
        public void KichBanDuMocVaSo()
        {
            // Mỗi ải có kịch bản, bước đúng thứ tự giây trong vòng, hành động có số theo hai độ khó, boss của pha có mẫu
            for (int st = 1; st <= YenVan.LAST; st++)
            {
                Assert.IsTrue(YenVanScript.STAGES.ContainsKey(st), "ải " + st);
                foreach (var ph in YenVanScript.STAGES[st])
                {
                    foreach (var b in ph.Bosses) Assert.IsTrue(YenVanGen.MOBS.ContainsKey(YenVan.MobKey(b, YenVan.NORMAL)) && YenVanGen.MOBS.ContainsKey(YenVan.MobKey(b, YenVan.HERO)), b);
                    foreach (var s in ph.Steps) Assert.IsTrue(s.At >= 0 && s.At < ph.Loop || s.Hp > 0, $"ải {st} {s.Act}");
                }
            }
            // Số server: Hỏa Quyền 20000 / 60000, Bất Tri Hỏa 30000 / 400000, Thiên Ma Hàng Phục 600000 / 900000
            Assert.AreEqual((20000.0, 60000.0), YenVanScript.DMG["hoaquyen"]);
            Assert.AreEqual((30000.0, 400000.0), YenVanScript.DMG["batrihoa"]);
            Assert.AreEqual((600000.0, 900000.0), YenVanScript.DMG["thienma"]);
            foreach (var k in new[] { "Hắc Quan", "Bát Vân Kiếm", "Lệnh bài tổng quản ngoại viện", "Kiến Đen", "Quạ Đen Thị Huyết", "Quạ Đen Thị Huyết-Thường", "Hoa Thánh-Hoa Hồng Đỏ", "Hoa Thánh-Hoa Hồng Lam", "Hoa Thánh-Hoa Hồng Vàng" })
                Assert.IsTrue(YenVanGen.MOBS.ContainsKey(k), k);
            foreach (var k in YenVanGen.XM_MOB) Assert.IsTrue(YenVanGen.MOBS.ContainsKey(k), k);
            Assert.AreEqual(YenVanGen.XM_MOB.Length * 2, YenVanGen.POINTS["5:XM"].Length);
        }

        [Test]
        public void ChucDungTheoGiay()
        {
            var g = Open(1); var y = g.Dungeon.Yv; var zr = Boss(g); Assert.AreEqual("Hỏa Thần Chúc Dung", zr.Name);
            Step(g, 101);   // 5,05 giây: Hỏa Quyền nhắm tối đa 4 người
            Assert.AreEqual(4, ZonesOf(g, "hoaquyen"));
            Step(g, 100);   // 10,05 giây: Đại Viêm Giới quanh boss và Bất Tri Hỏa ở 3 điểm
            Assert.AreEqual(1, ZonesOf(g, "daiviem")); Assert.AreEqual(3, ZonesOf(g, "batrihoa"));
            var z = g.Zones.Find(q => q.Skill?.Id == "yv_batrihoa");
            Assert.AreEqual(YenVanScript.DMG["batrihoa"].Normal, z.Coef * zr.St.Patk, 1e-6, "sát thương quy ra hệ số trên lực đánh trung bình");
            // 30 giây: Dục Hỏa Trùng Sinh: về giữa khu, vô địch, 3 Hộ Tống, giữ vòng
            Skip(g, 29.98); Step(g, 2);
            Assert.IsTrue(Has(zr, "yv_duchoa")); var c = YenVanGen.POINTS["1:CENTER"];
            Assert.Less(Math.Sqrt((zr.X - c[0]) * (zr.X - c[0]) + (zr.Y - c[1]) * (zr.Y - c[1])), 1.5);
            var esc = g.Mobs.FindAll(m => m.Hp > 0 && m.Name == "Hộ Tống Hắc Dầu Thiên Âm Giáo"); Assert.AreEqual(3, esc.Count);
            Assert.IsTrue(y.Run.Hold); double t0 = y.Run.T; Step(g, 20); Assert.AreEqual(t0, y.Run.T, 1e-9, "giữ vòng");
            Assert.IsTrue(y.Run.Escorts.ContainsKey(g.Dungeon.BossId), "đội đánh Hộ Tống");
            // Hộ Tống chạm boss: boss hồi 5% sinh lực tối đa
            zr.Hp = zr.St.HpMax * 0.5; var e0 = esc[0]; e0.X = e0.Px = zr.X + 0.5; e0.Y = e0.Py = zr.Y; Step(g, 1);
            Assert.AreEqual(0.55, zr.Hp / zr.St.HpMax, 0.01); Assert.IsFalse(y.Run.Escorts.ContainsKey(e0.Id));
            // Hết Hộ Tống: boss mất vô địch, vòng chạy lại
            foreach (var e in esc) e.Hp = 0; Step(g, 2);
            Assert.IsFalse(Has(zr, "yv_duchoa")); Assert.IsFalse(y.Run.Hold); Assert.Less(y.Run.T, 0.5); Assert.AreEqual(zr.Id, g.Dungeon.BossId);
            // Từ giây 240 của trận thì không ra Dục Hỏa nữa
            y.Run.FightT = 250; Skip(g, 29.98); Step(g, 2);
            Assert.IsFalse(Has(zr, "yv_duchoa")); Assert.AreEqual(0, y.Run.Escorts.Count);
        }

        [Test]
        public void DaOanhLoiHongKhongThien()
        {
            var g = Open(2, solo: true); var y = g.Dungeon.Yv; var yy = Boss(g); var p = g.Player;
            Step(g, 62); Assert.AreEqual(1, ZonesOf(g, "loihong"), "Lôi Hống nhắm người chơi");
            // Trúng Lôi Hống thì mang dấu; đòn kế tiếp của Dạ Oanh mất thêm 25% sinh lực tối đa, dấu mất
            for (int i = 0; i < 40 && !Has(p, "yv_loihong"); i++) Step(g);
            Assert.IsTrue(Has(p, "yv_loihong"), "dấu Lôi Hống");
            double loss = -1;
            for (int i = 0; i < 300; i++) { p.Hp = p.St.HpMax; Step(g, 1, false); if (!Has(p, "yv_loihong")) { loss = (p.St.HpMax - p.Hp) / p.St.HpMax; break; } }
            Assert.GreaterOrEqual(loss, YenVanScript.LOIHONG_N - 1e-6, "dấu cộng phần sinh lực khi bị đánh");
            // Không Thiền (5 giây, đi sau 2 giây, về sau 5 giây): ẩn, vô địch, 9 quạ; hiện lại cạnh người chơi, trói, mất 35%
            foreach (var m in g.Mobs) if (m.Name == "Quạ Đen Thị Huyết") m.Hp = 0;
            Skip(g, 17.98); Step(g, 2 + 40);
            Assert.IsTrue(yy.Buffs.Exists(b => b.Stealth == true && b.Inv == true));
            Assert.AreEqual(9, g.Mobs.FindAll(m => m.Hp > 0 && m.Name == "Quạ Đen Thị Huyết").Count);
            p.X = p.Px = YenVanGen.TRAP_RESET[2][0] + 3; p.Y = p.Py = YenVanGen.TRAP_RESET[2][1]; p.Path.Clear();
            for (int i = 0; i < 100 && yy.Buffs.Exists(b => b.Stealth == true); i++) { p.Hp = p.St.HpMax; Step(g, 1, false); }
            Assert.IsFalse(yy.Buffs.Exists(b => b.Stealth == true)); Assert.Less(Dist(yy, p), 4, "hiện cạnh người chơi"); Assert.AreEqual(p.Id, yy.Target, "nhắm người chơi");
            Assert.IsTrue(Has(p, "yv_khongthien_troi")); Assert.LessOrEqual(p.Hp / p.St.HpMax, 1 - YenVanScript.KHONGTHIEN_N + 1e-6);
            // Quạ hết 20 giây thì biến mất
            var crows = g.Mobs.FindAll(m => m.Hp > 0 && m.Name == "Quạ Đen Thị Huyết").ConvertAll(m => m.Id);
            Step(g, 20 * 20); Assert.IsFalse(g.Mobs.Exists(m => m.Hp > 0 && crows.Contains(m.Id)));
        }

        [Test]
        public void HacQuanGoThuongHoa()
        {
            var g = Open(2); var y = g.Dungeon.Yv; var p = g.Player;
            Step(g, 300);   // đồng đội từ khu chuẩn bị tới chỗ đánh boss
            Skip(g, 47.98); Step(g, 2);
            var coffins = g.Mobs.FindAll(m => g.YvPropKind(m.Id) == "hacquan"); Assert.AreEqual(4, coffins.Count, "một Hắc Quan mỗi người");
            Assert.IsTrue(Has(p, "yv_phong") && p.Buffs.Exists(b => b.Silence == true), "Thương Hỏa phong chiêu");
            foreach (var a in g.Allies) Assert.IsTrue(Has(a, "yv_phong"));
            Assert.IsNotNull(g.YvUseWhy(coffins[0].Id), "đứng xa thì không bấm được");
            Near(g, coffins[0]); Assert.IsNull(g.YvUseWhy(coffins[0].Id)); Assert.IsTrue(g.YvUse(coffins[0].Id));
            Assert.IsTrue(g.YvChanneling); Assert.IsTrue(Has(p, "yv_kenh"));
            Step(g, 32);
            Assert.IsFalse(g.YvChanneling); Assert.IsFalse(Has(p, "yv_phong"), "nối xong thì gỡ Thương Hỏa");
            Assert.IsNull(g.Mobs.Find(m => m.Id == coffins[0].Id), "Hắc Quan đã dùng biến mất");
            // Đồng đội tự tới Hắc Quan còn trống
            // Đồng đội tự nhận mỗi người một Hắc Quan còn trống, tới nối và gỡ Thương Hỏa (đồng đội đứng rải rác đánh quạ thì có người không kịp)
            for (int i = 0; i < 300 && g.Allies.TrueForAll(a => Has(a, "yv_phong")); i++) Step(g);
            Assert.IsTrue(g.Allies.Exists(a => !Has(a, "yv_phong")), "đồng đội tự gỡ Thương Hỏa");
        }

        [Test]
        public void ThienThuBonPhaVaTieuDiet()
        {
            var g = Open(3); var y = g.Dungeon.Yv; var p = g.Player;
            var shx = Boss(g); Assert.IsTrue(shx.Buffs.Exists(b => b.Root == true), "Tô Tuệ Nhàn định thân");
            for (int k = 0; k < 3; k++) { foreach (var id in y.Bosses) g.Mobs.Find(m => m.Id == id).Hp = 0; Step(g, 2); }
            Assert.AreEqual("Niết Bàn Tôn Giả Tô Y Y", Boss(g).Name);
            var td = p.Buffs.Find(b => b.Id == "yv_tieudiet"); Assert.IsNotNull(td); Assert.AreEqual(YenVanScript.TIEUDIET_N, td.DpsHpP.Value, 1e-9);
            foreach (var a in g.Allies) Assert.IsTrue(Has(a, "yv_tieudiet"));
            Step(g, 100); Assert.AreEqual(0.03, p.Buffs.Find(b => b.Id == "yv_tieudiet").DpsHpP.Value, 1e-9, "5 giây sau tăng 1%");
            Step(g, 300); Assert.AreEqual(0.04, p.Buffs.Find(b => b.Id == "yv_tieudiet").DpsHpP.Value, 1e-9, "cứ 15 giây tăng 1%");
            // Không heal thì Tiêu Diệt làm mất máu theo phần trăm
            p.Hp = p.St.HpMax; foreach (var a in g.Allies) a.Hp = a.St.HpMax; Step(g, 40, false);
            Assert.Less(p.Hp, p.St.HpMax * 0.97);
            // Qua ải thì Tiêu Diệt mất
            Boss(g).Hp = 0; Step(g, 2); Assert.AreEqual("flip", y.Phase); Assert.IsFalse(Has(p, "yv_tieudiet"));
        }

        [Test]
        public void SaLaBaoLuanVaBatVanKiem()
        {
            var g = Open(4); var y = g.Dungeon.Yv; var p = g.Player;
            Skip(g, 4.98); Step(g, 2); Assert.AreEqual(4, y.Run.LucDao.Count, "Lục Đạo đánh dấu tối đa 5 người");
            Skip(g, 34.98); Step(g, 2);
            Assert.IsTrue(Has(p, "yv_baoluan")); Assert.AreEqual(-YenVanScript.BAOLUAN_N, p.Buffs.Find(b => b.Id == "yv_baoluan").AtkP.Value, 1e-9);
            var swords = g.Mobs.FindAll(m => g.YvPropKind(m.Id) == "kiem"); Assert.AreEqual(4, swords.Count);
            Near(g, swords[0]); Assert.IsTrue(g.YvUse(swords[0].Id)); Assert.IsFalse(Has(p, "yv_baoluan"));
            Assert.IsNotNull(g.Mobs.Find(m => m.Id == swords[0].Id), "kiếm bấm được nhiều lần");
            for (int i = 0; i < 200 && g.Allies.Exists(a => Has(a, "yv_baoluan")); i++) Step(g);
            foreach (var a in g.Allies) Assert.IsFalse(Has(a, "yv_baoluan"), a.Name + " tự tới kiếm");
            // 45 giây: Thiên Ma Hàng Phục quanh boss, báo trước
            Skip(g, 44.98); Step(g, 2); Assert.AreEqual(1, ZonesOf(g, "thienma"));
            Assert.Less(g.Zones.Find(z => z.Skill?.Id == "yv_thienma").T, 0, "đang báo trước");
        }

        [Test]
        public void MocMauChayMotLan()
        {
            // Bộ chạy chung có bước theo mốc máu: thêm tạm một bước Thiên Ma khi Sa La dưới 50%
            var ph = YenVanScript.STAGES[4][0]; var old = ph.Steps;
            try
            {
                var l = new List<YvStep>(old) { new YvStep { Hp = 0.5, Who = "sl", Act = "thienma" } }; ph.Steps = l.ToArray();
                var g = Open(4); var sl = Boss(g);
                Step(g, 2); Assert.AreEqual(0, ZonesOf(g, "thienma"));
                sl.Hp = sl.St.HpMax * 0.49; Step(g, 1); Assert.AreEqual(1, ZonesOf(g, "thienma"), "dưới mốc máu thì chạy");
                Step(g, 5); Assert.AreEqual(1, ZonesOf(g, "thienma"), "mỗi trận chạy một lần");
            }
            finally { ph.Steps = old; }
        }

        [Test]
        public void HongAnXuQuyetKimBaiHoa()
        {
            var g = Open(5); var y = g.Dungeon.Yv; var p = g.Player; var hy = Boss(g);
            Skip(g, 4.98); Step(g, 2);
            Assert.IsTrue(Has(p, "yv_tuvong")); Assert.AreEqual(YenVanScript.TUVONG_N, p.Buffs.Find(b => b.Id == "yv_tuvong").DpsHpP.Value, 1e-9);
            Step(g, 120);   // 6 giây sau: Xử Quyết chuẩn bị, Kim Bài cho mỗi người
            var cards = g.Mobs.FindAll(m => g.YvPropKind(m.Id) == "kimbai"); Assert.AreEqual(4, cards.Count);
            Assert.AreEqual("Kim Bài", cards[0].Name); Assert.GreaterOrEqual(y.Run.XuQuyetAt, 0);
            foreach (var a in g.Allies) Assert.IsTrue(y.Run.AllyGoal.TryGetValue(a.Id, out var goal) && g.YvPropKind(goal.Prop) == "kimbai", a.Name + " đi lấy Kim Bài");
            var mine = cards.Find(c => y.Run.Props[c.Id].Taken == 0);
            Near(g, mine); Assert.IsTrue(g.YvUse(mine.Id)); Assert.IsTrue(p.Buffs.Exists(b => b.Inv == true));
            // Người chơi đứng sát boss: Xử Quyết trúng người gần nhất, có Kim Bài nên không mất máu
            p.X = p.Px = hy.X + 0.6; p.Y = p.Py = hy.Y; p.Path.Clear(); foreach (var a in g.Allies) { a.X = a.Px = hy.X + 4; a.Y = a.Py = hy.Y + 4; }
            for (int i = 0; i < 80 && y.Run.XuQuyetAt >= 0; i++) Step(g, 1, false);
            Assert.AreEqual(-1, y.Run.XuQuyetAt); Assert.IsFalse(g.Dead, "Kim Bài vô địch");
            // 5 giây sau: 6 hoa hồng, bấm thì tăng sát thương 10 giây
            Step(g, 100); var roses = g.Mobs.FindAll(m => g.YvPropKind(m.Id)?.StartsWith("hoa") == true); Assert.AreEqual(6, roses.Count);
            Near(g, roses[0]); Assert.IsTrue(g.YvUse(roses[0].Id)); Assert.Greater(p.Buffs.Find(b => b.Id == "yv_hoa").AtkP.Value, 0);
        }

        [Test]
        public void XuQuyetKhongKimBaiThiGuc()
        {
            var g = Open(5, solo: true); var y = g.Dungeon.Yv; var p = g.Player; var hy = Boss(g);
            Skip(g, 4.98); Step(g, 2 + 120);
            p.X = p.Px = hy.X + 0.6; p.Y = p.Py = hy.Y; p.Path.Clear();
            for (int i = 0; i < 80 && y.Run != null && y.Run.XuQuyetAt >= 0; i++) { p.X = p.Px = hy.X + 0.6; p.Y = p.Py = hy.Y; Step(g, 1); }
            Step(g, 1, false);
            // Một mình gục là cả đội gục: thua, về bước chuẩn bị
            Assert.AreEqual(1, y.Fails, "Xử Quyết 150% sinh lực"); Assert.AreEqual("prep", y.Phase);
        }

        [Test]
        public void AutoCamKimBai()
        {
            var g = Open(5, solo: true); var y = g.Dungeon.Yv; var p = g.Player; var hy = Boss(g);
            var bot = new LacKiem.Bot.Bot(g); bot.Start(); g.Events.Clear();
            Skip(g, 4.98); for (int i = 0; i < 200 && y.Run.XuQuyetAt < 0; i++) Step(g);
            Assert.GreaterOrEqual(y.Run.XuQuyetAt, 0);
            bool got = false;
            for (int i = 0; i < 160 && !got; i++) { p.Hp = p.St.HpMax; p.St.DodgeR = 0; g.Tick(DT); bot.Tick(DT); g.Events.Clear(); got = Has(p, "yv_kimbai"); }
            Assert.IsTrue(got, "auto tới cầm Kim Bài khi Xử Quyết sắp đánh");
        }

        [Test]
        public void ThuaThiDonTrangThai()
        {
            var g = Open(2); var y = g.Dungeon.Yv; var p = g.Player;
            Skip(g, 47.98); Step(g, 2); Assert.IsTrue(Has(p, "yv_phong")); Assert.Greater(g.Zones.Count, 0);
            y.PhaseLeft = 0.05; Step(g, 2);
            Assert.AreEqual("prep", y.Phase); Assert.IsNull(y.Run);
            Assert.IsFalse(p.Buffs.Exists(b => b.Id.StartsWith("yv_"))); foreach (var a in g.Allies) Assert.IsFalse(a.Buffs.Exists(b => b.Id.StartsWith("yv_")));
            Assert.AreEqual(0, g.Zones.FindAll(z => !z.Friendly).Count, "vùng chiêu boss bị dọn");
            Assert.AreEqual(0, g.Mobs.FindAll(m => m.Hp > 0 && m.Name == "Hắc Quan").Count, "Hắc Quan bị dọn");
        }
    }
}
