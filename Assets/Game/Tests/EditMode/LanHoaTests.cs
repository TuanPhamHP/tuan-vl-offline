// Boss Lan Hoa (Data/LanHoa.cs, Sim/Game.LanHoa.cs, Bot/Bot.LanHoa.cs; docs/thiet-ke/boss-lan-hoa.md; chủ dự án chốt 27/12/2026)
using System;
using System.Collections.Generic;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class LanHoaTests
    {
        static double At(int y, int mo, int d, int h, int mi, int s = 0) => new DateTimeOffset(y, mo, d, h, mi, s, TimeSpan.FromHours(7)).ToUnixTimeMilliseconds();
        const double DT = 0.05;

        bool jx2Was;
        [SetUp] public void Nap() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;

        static Game NewGame(double epoch, bool on = true)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 7) { LhOn = on }; g.Events.Clear();
            c.Epoch = epoch; return g;
        }
        static List<string> Step(Game g)
        {
            g.Tick(DT); var r = new List<string>();
            foreach (var e in g.Events) if (e is LogEvent le && le.Tone == "ht") r.Add(le.Text);
            g.Events.Clear(); return r;
        }

        [Test]
        public void KhungGioTheoDongHoGame()
        {
            Assert.AreEqual(-1, LanHoa.SlotAt(At(2026, 12, 27, 9, 29, 59), out _), "9:29:59 chưa có");
            Assert.AreEqual(0, LanHoa.SlotAt(At(2026, 12, 27, 9, 30), out double s0), "9:30 có");
            Assert.AreEqual(At(2026, 12, 27, 9, 30), s0);
            Assert.AreEqual(0, LanHoa.SlotAt(At(2026, 12, 27, 10, 29, 59), out _));
            Assert.AreEqual(-1, LanHoa.SlotAt(At(2026, 12, 27, 10, 30), out _), "10:30 hết");
            Assert.AreEqual(-1, LanHoa.SlotAt(At(2026, 12, 27, 14, 29, 59), out _));
            Assert.AreEqual(1, LanHoa.SlotAt(At(2026, 12, 27, 14, 30), out _), "14:30 có");
            Assert.AreEqual(-1, LanHoa.SlotAt(At(2026, 12, 27, 15, 30), out _), "15:30 hết");
            Assert.AreEqual(At(2026, 12, 27, 14, 30), LanHoa.NextStart(At(2026, 12, 27, 10, 30)));
            Assert.AreEqual(At(2026, 12, 28, 9, 30), LanHoa.NextStart(At(2026, 12, 27, 15, 30)));
            // Chỗ ra cố định theo đợt, trong bốn chỗ của server, đi được
            int p = LanHoa.PosOf(s0); Assert.AreEqual(p, LanHoa.PosOf(s0)); Assert.That(p, Is.InRange(0, 3));
            Assert.AreEqual(4, LanHoa.PosCount); Assert.IsTrue(World.MAP.Has(LanHoaGen.MAP));
            var m = Game.GetMap(LanHoaGen.MAP);
            for (int i = 0; i < LanHoa.PosCount; i++)
            {
                var at = PathFind.NearestFree(m, new Pt(LanHoaGen.POS[i * 2], LanHoaGen.POS[i * 2 + 1])); Assert.IsNotNull(at, "chỗ " + i);
                Assert.Greater(PathFind.FindPath(m, m.Entry, at).Count, 0, "chỗ " + i + " đi tới được từ điểm vào");
            }
        }

        [Test]
        public void TheDocDungTrangThaiHomNay()
        {
            string S(LanHoa.SlotInfo[] t) => t[0].State + "," + t[1].State;
            double day = Economy.DayOf(At(2026, 12, 27, 12, 0));
            Assert.AreEqual("wait,wait", S(LanHoa.Today(At(2026, 12, 27, 9, 0), 0)));
            Assert.AreEqual("on,wait", S(LanHoa.Today(At(2026, 12, 27, 9, 45), 0)));
            Assert.AreEqual("done,wait", S(LanHoa.Today(At(2026, 12, 27, 9, 45), LanHoa.SlotKey(day, 0))), "đã hạ trong khung");
            Assert.AreEqual("done,wait", S(LanHoa.Today(At(2026, 12, 27, 12, 0), 0)));
            Assert.AreEqual("done,on", S(LanHoa.Today(At(2026, 12, 27, 14, 30), 0)));
            Assert.AreEqual("done,done", S(LanHoa.Today(At(2026, 12, 27, 16, 0), 0)));
            Assert.AreEqual(At(2026, 12, 27, 15, 30), LanHoa.Today(At(2026, 12, 27, 8, 0), 0)[1].End);
        }

        [Test]
        public void RaDungGioHetGioThiDi()
        {
            var off = NewGame(At(2026, 12, 27, 9, 40), false); Step(off); Assert.IsNull(off.Lh, "tắt (sim, test) thì không có");
            var g = NewGame(At(2026, 12, 27, 9, 29, 0)); Step(g); Assert.IsNull(g.Lh, "9:29 chưa có");
            g.C.Epoch = At(2026, 12, 27, 9, 30); var news = Step(g);
            Assert.IsNotNull(g.Lh); Assert.AreEqual("live", g.Lh.Status); CollectionAssert.Contains(news, LanHoa.SayAppear());
            Assert.AreEqual(0, g.Lh.ActorId, "người chơi không ở map boss thì boss không có thân");
            g.C.Epoch = At(2026, 12, 27, 10, 29, 59); Step(g); Assert.AreEqual("live", g.Lh.Status);
            g.C.Epoch = At(2026, 12, 27, 10, 30); news = Step(g);
            Assert.IsNull(g.Lh, "10:30 hết khung"); CollectionAssert.Contains(news, LanHoa.SayGone());
            Assert.AreEqual(LanHoa.SlotKey(Economy.DayOf(g.C.Epoch), 0), g.C.Mats[LanHoa.K_DONE]);
            g.C.Epoch = At(2026, 12, 27, 14, 30); Step(g); Assert.AreEqual("live", g.Lh.Status, "14:30 ra lại");
        }

        /// <summary>Người thử Võ Đang cấp 95 mang vô địch, đứng ở Thiên Môn trận nội lúc 9 giờ 30</summary>
        static Game OnMap(double epoch)
        {
            var g = NewGame(epoch);
            Assert.IsTrue(g.TestBoost("vodang")); g.C.Lvl = 95; g.Refresh();
            g.Player.Buffs.Add(new Buff { Id = "thu_vo_dich", Name = "Thử", T = 1e6, Dur = 1e6, Inv = true, Good = true });
            g.Enter(LanHoaGen.MAP); g.Events.Clear();
            for (int i = 0; i < 10; i++) Step(g);
            return g;
        }

        [Test]
        public void ThanTheoChiSoServer()
        {
            var g = OnMap(At(2026, 12, 27, 9, 30)); var m = g.LhBody();
            Assert.IsNotNull(m, "đứng ở map boss thì có thân"); Assert.IsTrue(g.IsLh(m));
            Assert.AreEqual(LanHoa.HP, m.St.HpMax); Assert.AreEqual(LanHoa.HP, m.Hp); Assert.AreEqual(95, m.Lvl);
            Assert.IsTrue(m.St.PatkMin == 3200 && m.St.PatkMax == 3500 && m.St.MatkMax == 3500 && m.St.AccR == 3200 && m.St.DodgeR == 80);
            Assert.IsTrue(m.St.PdefP == 0.36 && m.St.Mdef == 99000 && m.St.MdefP == 0.36);
            Assert.AreEqual(Jx2Npcs.LH_LANHOA, m.Def.Look.Model); Assert.AreEqual("Lan Hoa", m.Name);
            // Rời map thì mất thân, giữ máu; quay lại dựng lại
            m.Hp = 7000000; Step(g); g.Stop(); g.Enter("jx100"); Step(g);
            Assert.AreEqual(0, g.Lh.ActorId); Assert.AreEqual(7000000, g.Lh.Hp, 1);
            g.Enter(LanHoaGen.MAP); Step(g); Assert.AreEqual(7000000, g.LhBody().Hp, 1);
            // Dưới 5% sinh lực thì tung vùng băng một lần
            var b = g.LhBody(); b.Hp = LanHoa.HP * 0.04; Step(g); Assert.IsTrue(g.Lh.Sprung);
        }

        [Test]
        public void HaXongKhongRaLaiTrongKhung()
        {
            if (!Jx2Items.LoadDefault() || !Jx2Books.LoadDefault()) Assert.Ignore("chưa có Jx2Data/items.tsv, books.tsv");
            var g = OnMap(At(2026, 12, 27, 9, 30)); var c = g.C; var m = g.LhBody(); var p = g.Player;
            p.X = p.Px = m.X + 1.2; p.Y = p.Py = m.Y; p.Path.Clear();
            m.Hp = 1; g.Attack(m.Id); var news = new List<string>(); int loot = 0;
            for (int i = 0; i < 400 && g.Lh.Status == "live"; i++)
            {
                g.Tick(DT);
                foreach (var e in g.Events) { if (e is LogEvent le && le.Tone == "ht") news.Add(le.Text); if (e is LootEvent lt && lt.Kind == "item") loot++; }
                g.Events.Clear();
            }
            Assert.AreEqual("dead", g.Lh.Status); Assert.AreEqual(c.Name, g.Lh.Killer);
            CollectionAssert.Contains(news, LanHoa.SayKilled(c.Name));
            double key = g.Lh.Key; Assert.AreEqual(key, c.Mats[LanHoa.K_DONE]);
            Assert.That(loot, Is.InRange(LanHoa.ROLLS - 1, LanHoa.ROLLS), "đội ra đòn cuối được lục túi: 10 lượt, mỗi lượt một món");
            // Cùng khung: không dựng lại thân, mở lại game cũng không ra lại
            for (int i = 0; i < 100; i++) Step(g);
            Assert.AreEqual("dead", g.Lh.Status); var body = g.LhBody(); Assert.IsTrue(body == null || body.Hp <= 0, "không dựng lại thân");
            var h = new Game(c, 9) { LhOn = true }; h.Events.Clear(); h.Enter(LanHoaGen.MAP); h.Tick(DT);
            Assert.AreEqual("gone", h.Lh.Status, "đợt đã xong thì không ra lại"); Assert.IsNull(h.LhBody());
            // Khung sau ra bình thường
            c.Epoch = At(2026, 12, 27, 14, 30); h.Tick(DT); h.Tick(DT); Assert.AreEqual("live", h.Lh.Status); Assert.IsNotNull(h.LhBody());
        }

        [Test]
        public void BangRoiDungServer()
        {
            Assert.AreEqual(55, LanHoa.DROP.Length, "55 dòng của npcdropratelanhua_viet.ini");
            Assert.AreEqual(99995, LanHoa.SumW(), 1e-9);
            Assert.AreEqual(10, LanHoa.ROLLS);
            Assert.AreEqual(0.01, LanHoa.BookP(60), 1e-12); Assert.AreEqual(0.01, LanHoa.BookP(59), 1e-12);
            Assert.AreEqual(0.00075, LanHoa.BookP(66), 1e-12); Assert.AreEqual(0.0001, LanHoa.BookP(155), 1e-12, "Ngũ Hành 10/100.000");
            Assert.IsNull(LanHoa.Roll(0.99996), "vượt tổng trọng số thì lượt đó trống");
            foreach (var d in LanHoa.DROP)
            {
                int kinds = (d.Goods != null ? 1 : 0) + (d.Tpl != null ? 1 : 0) + (d.Book > 0 ? 1 : 0) + (d.Bag ? 1 : 0);
                Assert.AreEqual(1, kinds, d.Name + ": mỗi dòng trao đúng một thứ");
                if (d.Goods != null) Assert.IsNotNull(ItemLooks.Goods(d.Goods), d.Name + ": món hàng có thẻ");
            }
            foreach (var kv in LanHoa.GOODS) { Assert.Greater(LanHoa.SELL[kv.Key], 0, kv.Key + " có giá bán"); Assert.GreaterOrEqual(Jx2Goods.Cell(kv.Value.Art), LanHoa.LH_CELL); }
            // Thống kê: 2 triệu lượt gieo, mỗi dòng ra gần đúng trọng số
            var rng = new Rng(12345); const int N = 2000000; var n = new Dictionary<LhDrop, int>(); int none = 0;
            for (int i = 0; i < N; i++) { var d = LanHoa.Roll(rng.Next()); if (d == null) none++; else n[d] = (n.TryGetValue(d, out int k) ? k : 0) + 1; }
            foreach (var d in LanHoa.DROP)
            {
                double want = d.W / LanHoa.RAND * N, sd = Math.Sqrt(want * (1 - d.W / LanHoa.RAND));
                n.TryGetValue(d, out int got);
                Assert.That(got, Is.InRange(want - 5 * sd - 1, want + 5 * sd + 1), d.Name + $": {got} lần, mong {want:0}");
            }
            Assert.Less(none, 0.0002 * N);
            // Túi Hành Trang: Đông Phương Long Châu 50%, Như ý 25%, Cát Tường 25%
            var bag = new Dictionary<string, int>(); for (int i = 0; i < 100000; i++) { var t = LanHoa.BagRoll(rng.Next()); bag[t] = (bag.TryGetValue(t, out int k) ? k : 0) + 1; }
            Assert.AreEqual(50000, bag["102_24"], 800); Assert.AreEqual(25000, bag["102_23"], 700); Assert.AreEqual(25000, bag["102_22"], 700);
            // Mẫu đồ, mật tịch có trong bảng của game
            if (Jx2Items.LoadDefault()) foreach (var d in LanHoa.DROP) if (d.Tpl != null) Assert.IsNotNull(Jx2Items.Get(d.Tpl), d.Name + " → " + d.Tpl);
            if (Jx2Items.LoadDefault()) foreach (var (t, _) in LanHoa.BAG) Assert.IsNotNull(Jx2Items.Get(t), t);
            if (Jx2Books.LoadDefault()) foreach (var d in LanHoa.DROP) if (d.Book > 0) Assert.IsNotNull(Jx2Books.Book(d.Book), d.Name);
        }

        [Test]
        public void AutoToiDanhRoiQuayLai()
        {
            double start = At(2026, 12, 27, 9, 30); var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
            Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = LanHoa.AUTO_LVL; g.Refresh();
            c.Epoch = start - 2000; g.LhOn = true;
            g.Player.Buffs.Add(new Buff { Id = "thu_vo_dich", Name = "Thử", T = 1e6, Dur = 1e6, Inv = true, Good = true });
            string home = g.Map.Def.Id;
            c.Bot.AutoQuest = false; c.BotOn = true; var bot = new LacKiem.Bot.Bot(g); bot.Start(); g.Events.Clear();
            void Tick(double sec) { for (int i = 0; i < sec / DT; i++) { g.Tick(DT); bot.Tick(DT); foreach (var e in g.Events) bot.OnEvent(e); g.Events.Clear(); } }
            for (int i = 0; i < 400 && g.Map.Def.Id != LanHoaGen.MAP; i++) Tick(0.05);
            Assert.AreEqual(LanHoaGen.MAP, g.Map.Def.Id, "auto thần hành tới map boss: " + g.LhAutoWhy() + " / " + bot.Status);
            for (int i = 0; i < 6000 && (g.LhBody() == null || g.LhBody().Hp >= LanHoa.HP); i++) Tick(0.05);
            Assert.Less(g.LhBody().Hp, LanHoa.HP, "auto tới đánh boss: " + bot.Status);
            g.LhBody().Hp = 1;
            for (int i = 0; i < 600 && g.Lh.Status == "live"; i++) Tick(0.05);
            Assert.AreEqual("dead", g.Lh.Status);
            for (int i = 0; i < 400 && g.Map.Def.Id != home; i++) Tick(0.05);
            Assert.AreEqual(home, g.Map.Def.Id, "xong việc thì quay lại chỗ bật auto");
            // Chưa đủ cấp thì auto không đi
            var c2 = Chars.SimChar("Thử", BotConfig.DefaultBot()); c2.Lvl = 40; c2.Epoch = start + 1000;
            var g2 = new Game(c2, 5) { LhOn = true }; string home2 = g2.Map.Def.Id;
            c2.Bot.AutoQuest = false; c2.BotOn = true; var bot2 = new LacKiem.Bot.Bot(g2); bot2.Start(); g2.Events.Clear();
            for (int i = 0; i < 200; i++) { g2.Tick(DT); bot2.Tick(DT); g2.Events.Clear(); }
            Assert.IsNotNull(g2.Lh); Assert.IsNotNull(g2.LhAutoWhy()); Assert.AreEqual(home2, g2.Map.Def.Id, "cấp 40 thì auto không đi");
        }
    }
}
