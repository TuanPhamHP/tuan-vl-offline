// Boss sư môn (Data/BossSuMon.cs, Sim/Game.BossSuMon.cs; docs/thiet-ke/boss-su-mon.md; chủ dự án chốt 25/12/2026)
using System;
using System.Collections.Generic;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class BossSuMonTests
    {
        static double At(int y, int mo, int d, int h, int mi, int s = 0) => new DateTimeOffset(y, mo, d, h, mi, s, TimeSpan.FromHours(7)).ToUnixTimeMilliseconds();
        const double DT = 0.05;

        bool jx2Was;
        [SetUp]
        public void Nap()
        {
            jx2Was = World.JX2_ONLY; World.JX2_ONLY = true;
            if (!Jx2Items.LoadDefault() || !Jx2Books.LoadDefault()) Assert.Ignore("chưa có Jx2Data/items.tsv, books.tsv");
        }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;

        [Test]
        public void BayBossTheoServer()
        {
            Assert.AreEqual(7, BossSuMon.BOSSES.Length);
            var maps = new HashSet<string>(); var bags = new HashSet<string>();
            foreach (var b in BossSuMon.BOSSES)
            {
                Assert.IsTrue(maps.Add(b.Map) && bags.Add(b.Bag), b.Name + ": mỗi boss một map, một túi");
                Assert.IsTrue(World.MAP.Has(b.Map), b.Name + ": map có trong game");
                Assert.IsNotNull(Skills.Branch(b.Sect, b.Branch), b.Name + ": nhánh võ công có trong game");
                Assert.AreEqual(b.Name, b.Mob.Name); Assert.IsTrue(b.Mob.Boss == true); Assert.AreEqual(0, b.Mob.Xp);
                StringAssert.StartsWith(Jx2Npcs.MODEL + "enemy_", b.Mob.Look.Model, b.Name + ": model boss của client JX2");
                Assert.IsNotNull(ItemLooks.Goods(b.Bag), b.Name + ": túi tùy thân có thẻ");
                Assert.IsTrue(Shops.Usable(b.Bag), b.Name + ": túi mở được");
                foreach (var id in b.Books) Assert.AreEqual("trung", Jx2Books.Book(id)?.Grp, b.Name + ": mật tịch trung cấp " + id);
                Assert.AreEqual(100, Sum(b.RouteW), 1e-9, b.Name + ": trọng số lưu phái"); Assert.AreEqual(100, Sum(b.HeadW), 1e-9, b.Name + ": trọng số mũ");
                // Chỗ ra đi được và đi tới được từ điểm vào của map
                var m = Game.GetMap(b.Map); var at = PathFind.NearestFree(m, new Pt(b.X, b.Y));
                Assert.IsNotNull(at, b.Name + ": không có ô đi được gần chỗ ra"); Assert.Less(Math.Abs(at.X - b.X) + Math.Abs(at.Y - b.Y), 3, b.Name + ": chỗ ra gần ô đi được");
                Assert.Greater(PathFind.FindPath(m, m.Entry, at).Count, 0, b.Name + ": chỗ ra không đi tới được từ điểm vào");
            }
            // Sinh lực, phòng thủ theo npcs.txt 1269-1275
            Assert.AreEqual(new[] { 6000000.0, 6000000, 3000000, 4000000, 1200000, 4000000, 800000 }, Array.ConvertAll(BossSuMon.BOSSES, b => b.Hp));
            Assert.AreEqual(0.25, BossSuMon.Of("huyenchan").PdefP); Assert.AreEqual(99000, BossSuMon.Of("duongdienduc").Mdef);
            // Đặc sứ Võ Lâm đứng ở Dương Châu
            var npc = World.Npc(BossSuMon.NPC);
            Assert.IsNotNull(npc); Assert.AreEqual("Đặc sứ Võ Lâm", npc.Name); Assert.AreEqual("jx150", npc.Map); Assert.AreEqual(Jx2Npcs.BSM_DACSU, npc.Look.Model);
        }

        static double Sum(double[] w) { double s = 0; foreach (var v in w) s += v; return s; }

        [Test]
        public void BangThuongVaMon()
        {
            Assert.AreEqual(1000, SumR(BossSuMon.CHEST), 1e-9, "Túi cao thủ: random(1,1000)");
            Assert.AreEqual(100, SumR(BossSuMon.BAG), 1e-9, "Túi tùy thân: random(1,100)");
            Assert.AreEqual(BossSuMon.CHEST[0], BossSuMon.Roll(BossSuMon.CHEST, 0));
            Assert.AreEqual(BossSuMon.R_SOTAY, BossSuMon.Roll(BossSuMon.CHEST, 0.9999999).Kind);
            Assert.AreEqual(2, BossSuMon.RouteRoll(BossSuMon.Of("huyenchan").RouteW, 0)); Assert.AreEqual(21, BossSuMon.RouteRoll(BossSuMon.Of("comac").RouteW, 0.9999999));
            Assert.IsNotNull(ItemLooks.Goods(BossSuMon.SO_TAY));
            foreach (int r in BossSuMon.ROUTES)
            {
                // Vũ khí cấp 76, đồ sư môn bộ 2, 3 và tàn quyển của từng lưu phái có trong game
                foreach (double u in new[] { 0.1, 0.9 }) Assert.IsNotNull(Jx2Items.Get(BossSuMon.Weapon76(r, u)), "vũ khí 76 của lưu phái " + r);
                Assert.AreEqual(76, Jx2Items.Get(BossSuMon.Weapon76(r, 0.1)).Lvl);
                foreach (bool f in new[] { false, true })
                    foreach (var k in new[] { BossSuMon.R_PANTS, BossSuMon.R_HEAD, BossSuMon.R_DECO })
                    {
                        var t = Jx2Items.Get(BossSuMon.SuitId(k, r, f)); Assert.IsNotNull(t, k + " của lưu phái " + r + (f ? " nữ" : " nam"));
                        Assert.AreEqual("sm", t.Line); Assert.AreEqual(k == BossSuMon.R_PANTS ? 2 : 3, t.LTier, k + " " + r);
                    }
                for (int n = 0; n < 3; n++) Assert.IsNotNull(ItemLooks.Goods(BossSuMon.TanKey(r, n)), "tàn quyển " + r + "/" + n);
            }
            Assert.IsNull(BossSuMon.Weapon76(23, 0.5), "nhánh mới không có vũ khí 76");
            Assert.AreEqual("Vô Thượng Thái Cực Kiếm-thượng", ItemLooks.Goods(BossSuMon.TanKey(14, 0)).Name);
            Assert.AreEqual("Vô Thiên Ma Công-hạ", ItemLooks.Goods(BossSuMon.TanKey(20, 2)).Name);
            Assert.AreEqual(4, BossSuMon.Route("votong")); Assert.AreEqual(14, BossSuMon.Route("daogia")); Assert.AreEqual(15, BossSuMon.Route("jx15")); Assert.AreEqual(0, BossSuMon.Route(""));
        }

        static double SumR(BsmRoll[] t) { double s = 0; foreach (var r in t) s += r.W; return s; }

        [Test]
        public void BoChieuCuaPhai()
        {
            foreach (var b in BossSuMon.BOSSES)
            {
                var kit = Game.BsmKit(b);
                Assert.Greater(kit.Count, 4, b.Name + ": bộ chiêu đủ");
                int cd = 0; bool basic = false;
                foreach (var s in kit)
                {
                    Assert.AreEqual(b.Sect, s.Sect, b.Name + ": " + s.Name); Assert.AreEqual(b.Branch, s.Branch, b.Name + ": " + s.Name);
                    Assert.AreNotEqual("passive", s.Kind); Assert.IsNotNull(s.Dmg, b.Name + ": " + s.Name + " có loại sát thương");
                    if (s.Cd > 0) cd++; else basic = true;
                }
                Assert.IsTrue(basic, b.Name + ": có đòn thường"); Assert.Greater(cd, 2, b.Name + ": có chiêu hồi chiêu");
            }
        }

        [Test]
        public void LichHaiDot()
        {
            Assert.AreEqual(0, BossSuMon.SlotAt(At(2026, 12, 25, 10, 0, 5), out double s0)); Assert.AreEqual(At(2026, 12, 25, 10, 0), s0);
            Assert.AreEqual(1, BossSuMon.SlotAt(At(2026, 12, 25, 22, 29, 59), out _));
            Assert.AreEqual(-1, BossSuMon.SlotAt(At(2026, 12, 25, 9, 59, 59), out _));
            Assert.AreEqual(-1, BossSuMon.SlotAt(At(2026, 12, 25, 10, 30, 0), out _), "sống 30 phút");
            Assert.AreEqual(At(2026, 12, 25, 22, 0), BossSuMon.NextStart(At(2026, 12, 25, 11, 0)));
            Assert.AreEqual(At(2026, 12, 26, 10, 0), BossSuMon.NextStart(At(2026, 12, 25, 22, 30)));
            Assert.AreEqual(19 * 60 + 59, BossSuMon.DayMin(At(2026, 12, 25, 19, 59)), 1e-6);
        }

        static Game NewGame(double epoch)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 7); g.Events.Clear();
            c.Epoch = epoch; g.BsmOn = true; return g;
        }
        static List<string> Step(Game g)
        {
            g.Tick(DT); var r = new List<string>();
            foreach (var e in g.Events) if (e is LogEvent le && le.Tone == "ht") r.Add(le.Text);
            g.Events.Clear(); return r;
        }
        static void Run(Game g, double sec) { for (int i = 0; i < sec / DT; i++) Step(g); }
        static Actor Body(Game g, BsmLive l) { foreach (var m in g.Mobs) if (m.Id == l.ActorId) return m; return null; }
        /// <summary>Người thử Võ Đang Đạo Gia cấp 80, chiêu cấp 55 đủ 7, mang vô địch; đứng ở Võ Đang lúc 10 giờ</summary>
        static Game OnMap(out BsmLive l, bool inv = true)
        {
            var g = NewGame(At(2026, 12, 25, 9, 59, 59));
            Assert.IsTrue(g.TestBoost("vodang", "daogia")); g.C.Lvl = 80; g.C.Skills["jx145"] = 7; g.Refresh();
            if (inv) g.Player.Buffs.Add(new Buff { Id = "thu_vo_dich", Name = "Thử", T = 1e6, Dur = 1e6, Inv = true, Good = true });
            g.Enter("jx312"); g.Events.Clear();
            for (int i = 0; i < 30; i++) Step(g);
            l = g.Bsm?.Bosses.Find(x => x.Boss.Id == "thanhthu");
            return g;
        }

        [Test]
        public void RaDungGioCoThan()
        {
            var off = NewGame(At(2026, 12, 25, 10, 5)); off.BsmOn = false; Step(off); Assert.IsNull(off.Bsm, "tắt thì không có");
            var g = OnMap(out var l);
            Assert.IsNotNull(g.Bsm); Assert.AreEqual(7, g.Bsm.Bosses.Count);
            var m = Body(g, l); Assert.IsNotNull(m, "đứng ở Võ Đang thì Thanh Thư có thân");
            Assert.IsTrue(g.IsBsm(m)); Assert.AreEqual(6000000, m.St.HpMax); Assert.AreEqual(6000000, m.Hp);
            Assert.IsTrue(m.St.PatkMin == 1500 && m.St.PatkMax == 2000 && m.St.MatkMax == 2001 && m.St.MdefP == 0.4 && m.St.AccR == 2923 && m.St.DodgeR == 80);
            // Boss khác không có thân ở map này
            foreach (var x in g.Bsm.Bosses) if (x != l) Assert.AreEqual(0, x.ActorId, x.Boss.Name);
            // Rời map thì mất thân, giữ máu; quay lại dựng lại
            m.Hp = 5000000; Step(g); g.Stop(); g.Enter("jx100"); Step(g);
            Assert.AreEqual(0, l.ActorId); Assert.AreEqual(5000000, l.Hp, 1);
            g.Enter("jx312"); Step(g); Assert.AreEqual(5000000, Body(g, l).Hp, 1);
        }

        [Test]
        public void BossDanhBangChieuPhai()
        {
            var g = OnMap(out var l); var m = Body(g, l); Assert.IsNotNull(m);
            var p = g.Player; p.X = p.Px = m.X + 2; p.Y = p.Py = m.Y; p.Path.Clear();
            var kit = new HashSet<string>(); foreach (var s in Game.BsmKit(l.Boss)) kit.Add(s.Id);
            var seen = new HashSet<string>();
            for (int i = 0; i < 20 / DT; i++) { Step(g); if (m.State == "cast" && m.CastId != null) seen.Add(m.CastId); p.X = p.Px = m.X + 2; p.Y = p.Py = m.Y; }
            Assert.AreEqual(p.Id, m.Target, "thấy người chơi trong tầm thì đánh");
            Assert.Greater(seen.Count, 2, "xoay nhiều chiêu: " + string.Join(", ", seen));
            foreach (var id in seen) Assert.IsTrue(kit.Contains(id), id + " phải là chiêu Võ Đang tục gia");
            // Người chơi ra xa thì thôi đánh, về chỗ ra
            p.X = p.Px = m.Home.X + 40; Run(g, 2); Assert.AreEqual(0, m.Target);
        }

        [Test]
        public void HaBossTuiVaBaoDanh()
        {
            var g = OnMap(out var l); var m = Body(g, l); var c = g.C;
            var p = g.Player; p.X = p.Px = m.X + 1.2; p.Y = p.Py = m.Y; p.Path.Clear();
            m.Hp = 1; g.Attack(m.Id); var news = new List<string>();
            for (int i = 0; i < 400 && l.Status == "live"; i++) news.AddRange(Step(g));
            Assert.AreEqual("dead", l.Status); Assert.AreEqual(c.Name, l.Killer);
            CollectionAssert.Contains(news, BossSuMon.SayKilled(c.Name, l.Boss));
            Assert.AreEqual(1, c.Mats[l.Boss.Bag], "đội hạ boss nhận Túi tùy thân");
            Assert.AreEqual(g.Bsm.Key, c.Mats[BossSuMon.KDone("thanhthu")]);
            Step(g);
            Assert.AreEqual(BossSuMon.CHEST_N, l.Chests.Count, "10 Túi cao thủ quanh xác");
            var t = l.Chests[0]; p.X = p.Px = t.X; p.Y = p.Py = t.Y; p.Path.Clear(); Step(g);
            var near = g.BsmNearChest(); Assert.IsNotNull(near);
            Assert.IsTrue(g.BsmIsChest(near) && g.IsProp(near));
            Assert.AreEqual(BossSuMon.WHY_NO_SIGN, g.BsmOpenWhy(near.Id), "chưa báo danh");
            // Báo danh: cấp, chiêu cấp 55, giờ
            c.Lvl = 70; Assert.AreEqual(BossSuMon.WHY_LVL, g.BsmSignWhy()); c.Lvl = 80;
            c.Skills["jx145"] = 6; Assert.AreEqual(BossSuMon.WHY_SKILL, g.BsmSignWhy()); c.Skills["jx145"] = 7;
            Assert.IsTrue(g.BsmSign()); Assert.IsTrue(g.BsmSigned); Assert.AreEqual(BossSuMon.SAY_SIGNED, g.BsmSignWhy());
            Assert.IsNull(g.BsmOpenWhy(near.Id));
            Assert.IsTrue(g.BsmOpen(near.Id)); Assert.IsTrue(g.BsmChestToday);
            Step(g); var other = g.BsmNearChest() ?? FindChest(g, l);
            Assert.AreEqual(BossSuMon.WHY_TODAY, g.BsmOpenWhy(other.Id), "mỗi ngày một túi");
            // Túi tùy thân: mở ra một dòng (mật tịch, kinh nghiệm kèm đồ, đồ sư môn, tàn quyển, sổ tay)
            int books = c.Books?.Count ?? 0; int bag = c.Bag.Count; double xp = c.Xp, lvl = c.Lvl;
            Assert.IsNull(g.UseGoodsWhy(l.Boss.Bag)); Assert.IsTrue(g.UseGoods(l.Boss.Bag)); Assert.AreEqual(0, c.Mats[l.Boss.Bag]);
            Assert.IsTrue((c.Books?.Count ?? 0) > books || c.Bag.Count > bag || c.Xp != xp || c.Lvl != lvl || HasTan(c), "túi phải ra món");
            // Hết 5 phút thì túi biến mất, đợt hết thì dọn
            c.Epoch += BossSuMon.CHEST_LIFE * 1000 + 1000; Step(g); Assert.AreEqual(0, l.Chests.Count);
        }

        static Actor FindChest(Game g, BsmLive l) { foreach (var t in l.Chests) if (!t.Taken && t.ActorId != 0) foreach (var m in g.Mobs) if (m.Id == t.ActorId) { g.Player.X = g.Player.Px = t.X; g.Player.Y = g.Player.Py = t.Y; return m; } return null; }
        static bool HasTan(LacKiem.Sim.Char c) { foreach (var kv in c.Mats) if (kv.Key.StartsWith("tan_quyen_") || kv.Key == BossSuMon.SO_TAY) return true; return false; }

        [Test]
        public void TuiTheoTyLe()
        {
            var g = OnMap(out var l); var c = g.C; int books = 0, n = 300;
            for (int i = 0; i < n; i++)
            {
                c.Mats[l.Boss.Bag] = 1; c.Bag.Clear(); int b0 = c.Books?.Count ?? 0;
                Assert.IsTrue(g.UseGoods(l.Boss.Bag), g.UseGoodsWhy(l.Boss.Bag));
                if ((c.Books?.Count ?? 0) > b0) books++;
            }
            // 30% mật tịch (Huyễn ảnh Mê Tung, Quân Tử Tiệt Phong): 300 lần thì trong khoảng 60..120
            Assert.That(books, Is.InRange(60, 120), "mật tịch " + books);
            foreach (var bk in c.Books) Assert.IsTrue(bk.N == 174 || bk.N == 175 || Jx2Books.Book(bk.N)?.Grp != "trung", "sách của phái boss");
            // Chưa vào lưu phái thì không mở được
            c.Branch = ""; c.Mats[l.Boss.Bag] = 1; Assert.AreEqual(BossSuMon.WHY_BAG_ROUTE, g.UseGoodsWhy(l.Boss.Bag));
        }

        [Test]
        public void HetGioVaMoLaiKhongRaLai()
        {
            var g = OnMap(out var l); Assert.IsNotNull(Body(g, l));
            g.C.Epoch = At(2026, 12, 25, 10, 30, 1); var news = new List<string>(); news.AddRange(Step(g)); news.AddRange(Step(g));
            Assert.AreEqual("gone", l.Status); Assert.AreEqual(0, l.ActorId);
            CollectionAssert.Contains(news, BossSuMon.SAY_GONE);
            Step(g); Assert.IsNull(g.Bsm, "ngoài khung, hết túi thì dọn đợt");
            // Hạ boss rồi mở lại game giữa đợt: boss đó không ra lại, boss khác vẫn ra
            var h = OnMap(out var hl); h.C.Mats[BossSuMon.KDone("thanhthu")] = h.Bsm.Key;
            var h2 = new Game(h.C, 9); h2.BsmOn = true; h2.Enter("jx312"); Step(h2);
            Assert.AreEqual("gone", h2.Bsm.Bosses.Find(x => x.Boss.Id == "thanhthu").Status);
            Assert.AreEqual("live", h2.Bsm.Bosses.Find(x => x.Boss.Id == "huyenchan").Status);
        }
    }
}
