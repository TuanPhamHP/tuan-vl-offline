// Boss Lan Hoa, Anh Tử (Data/LanHoa.cs, Sim/Game.LanHoa.cs, Bot/Bot.LanHoa.cs; docs/thiet-ke/boss-lan-hoa.md; chủ dự án chốt 27/12/2026)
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
            double day = Economy.DayOf(At(2026, 12, 27, 12, 0)); var none = new JsMap<double>();
            Assert.AreEqual("wait,wait", S(LanHoa.Today(At(2026, 12, 27, 9, 0), none)));
            Assert.AreEqual("on,wait", S(LanHoa.Today(At(2026, 12, 27, 9, 45), none)));
            var one = new JsMap<double> { [LanHoa.K_DONE] = LanHoa.SlotKey(day, 0) };
            Assert.AreEqual("on,wait", S(LanHoa.Today(At(2026, 12, 27, 9, 45), one)), "mới hạ Lan Hoa, Anh Tử còn đứng");
            var both = new JsMap<double> { [LanHoa.K_DONE] = LanHoa.SlotKey(day, 0), [LanHoa.K_DONE_AT] = LanHoa.SlotKey(day, 0) };
            Assert.AreEqual("done,wait", S(LanHoa.Today(At(2026, 12, 27, 9, 45), both)), "hạ cả hai trong khung");
            Assert.AreEqual("done,wait", S(LanHoa.Today(At(2026, 12, 27, 12, 0), none)));
            Assert.AreEqual("done,on", S(LanHoa.Today(At(2026, 12, 27, 14, 30), both)), "khung sau khóa khác nên vẫn ra");
            Assert.AreEqual("done,done", S(LanHoa.Today(At(2026, 12, 27, 16, 0), none)));
            Assert.AreEqual(At(2026, 12, 27, 15, 30), LanHoa.Today(At(2026, 12, 27, 8, 0), none)[1].End);
        }

        [Test]
        public void HaiConCungRaHetGioThiDi()
        {
            var off = NewGame(At(2026, 12, 27, 9, 40), false); Step(off); Assert.IsNull(off.Lh, "tắt (sim, test) thì không có");
            var g = NewGame(At(2026, 12, 27, 9, 29, 0)); Step(g); Assert.IsNull(g.Lh, "9:29 chưa có");
            g.C.Epoch = At(2026, 12, 27, 9, 30); var news = Step(g);
            Assert.IsNotNull(g.Lh); Assert.IsTrue(g.Lh.Live); CollectionAssert.Contains(news, LanHoa.SayAppear());
            Assert.AreEqual("Có người nhìn thấy Lan Hoa và Anh Tử xuất hiện tại Thiên Môn trận nội.", LanHoa.SayAppear(), "câu Msg2Global của server");
            Assert.AreEqual(2, g.Lh.Bosses.Count); Assert.AreEqual("live", g.Lh.Of(LanHoa.ID).Status); Assert.AreEqual("live", g.Lh.Of(LanHoa.AT_ID).Status);
            foreach (var l in g.Lh.Bosses) Assert.AreEqual(0, l.ActorId, "người chơi không ở map boss thì boss không có thân");
            g.C.Epoch = At(2026, 12, 27, 10, 29, 59); Step(g); Assert.IsTrue(g.Lh.Live);
            g.C.Epoch = At(2026, 12, 27, 10, 30); news = Step(g);
            Assert.IsNull(g.Lh, "10:30 hết khung"); CollectionAssert.Contains(news, LanHoa.SayGone(new[] { LanHoa.NAME, LanHoa.AT_NAME }));
            double k0 = LanHoa.SlotKey(Economy.DayOf(g.C.Epoch), 0);
            Assert.AreEqual(k0, g.C.Mats[LanHoa.K_DONE]); Assert.AreEqual(k0, g.C.Mats[LanHoa.K_DONE_AT]);
            g.C.Epoch = At(2026, 12, 27, 14, 30); Step(g); Assert.IsTrue(g.Lh.Live, "14:30 ra lại"); Assert.AreEqual(2, g.Lh.Bosses.Count);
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
            var g = OnMap(At(2026, 12, 27, 9, 30)); var m = g.LhBody(); var a = g.LhBody(LanHoa.AT_ID);
            Assert.IsNotNull(m, "đứng ở map boss thì Lan Hoa có thân"); Assert.IsNotNull(a, "Anh Tử cũng có thân"); Assert.IsTrue(g.IsLh(m) && g.IsLh(a));
            Assert.Less(Math.Abs(a.X - m.X) + Math.Abs(a.Y - m.Y), 4, "hai con đứng cùng chỗ ra");
            foreach (var b in new[] { m, a })
            {
                Assert.AreEqual(LanHoa.HP, b.St.HpMax); Assert.AreEqual(LanHoa.HP, b.Hp); Assert.AreEqual(95, b.Lvl);
                Assert.IsTrue(b.St.PatkMin == 3200 && b.St.PatkMax == 3500 && b.St.MatkMax == 3500 && b.St.AccR == 3200 && b.St.DodgeR == 80, b.Name);
                Assert.IsTrue(b.St.PdefP == 0.36 && b.St.Mdef == 99000 && b.St.MdefP == 0.36, b.Name);
            }
            Assert.AreEqual(Jx2Npcs.LH_LANHOA, m.Def.Look.Model); Assert.AreEqual("Lan Hoa", m.Name); Assert.AreEqual("arrow", m.Def.Proj);
            Assert.AreEqual(Jx2Npcs.BSM_DUONGDIENDUC, a.Def.Look.Model, "Anh Tử mang model 杨延德"); Assert.AreEqual("Anh Tử", a.Name);
            Assert.AreEqual("slam", a.Def.Special); Assert.IsNull(a.Def.Proj);
            Assert.AreEqual(8000, LanHoa.LAN_HOA.KillXp); Assert.AreEqual(2000, LanHoa.ANH_TU.KillXp);
            // Rời map thì mất thân, giữ máu; quay lại dựng lại
            m.Hp = 7000000; a.Hp = 6000000; Step(g); g.Stop(); g.Enter("jx100"); Step(g);
            Assert.AreEqual(0, g.Lh.Of(LanHoa.ID).ActorId); Assert.AreEqual(7000000, g.Lh.Of(LanHoa.ID).Hp, 1); Assert.AreEqual(6000000, g.Lh.Of(LanHoa.AT_ID).Hp, 1);
            g.Enter(LanHoaGen.MAP); Step(g); Assert.AreEqual(7000000, g.LhBody().Hp, 1); Assert.AreEqual(6000000, g.LhBody(LanHoa.AT_ID).Hp, 1);
            // Dưới 5% sinh lực thì tung chiêu của BossCfg một lần, mỗi con một chiêu
            g.LhBody(LanHoa.AT_ID).Hp = LanHoa.HP * 0.04; var log = new List<string>();
            g.Tick(DT); foreach (var e in g.Events) if (e is LogEvent le) log.Add(le.Text); g.Events.Clear();
            Assert.IsTrue(g.Lh.Of(LanHoa.AT_ID).Sprung); Assert.IsFalse(g.Lh.Of(LanHoa.ID).Sprung);
            CollectionAssert.Contains(log, "Anh Tử tung Hậu Phương Thủy.");
        }

        /// <summary>Đứng sát thân b, để b còn 1 sinh lực rồi đánh tới khi gục; trả số món nhận và tin hệ thống</summary>
        static int Kill(Game g, Actor b, List<string> news)
        {
            var p = g.Player; p.X = p.Px = b.X + 1.2; p.Y = p.Py = b.Y; p.Path.Clear();
            b.Hp = 1; g.Attack(b.Id); int loot = 0; var l = g.LhOf(b.Id);
            for (int i = 0; i < 400 && l.Status == "live"; i++)
            {
                g.Tick(DT);
                foreach (var e in g.Events) { if (e is LogEvent le && le.Tone == "ht") news.Add(le.Text); if (e is LootEvent lt && lt.Kind == "item") loot++; }
                g.Events.Clear();
            }
            return loot;
        }

        [Test]
        public void HaXongKhongRaLaiTrongKhung()
        {
            if (!Jx2Items.LoadDefault() || !Jx2Books.LoadDefault()) Assert.Ignore("chưa có Jx2Data/items.tsv, books.tsv");
            var g = OnMap(At(2026, 12, 27, 9, 30)); var c = g.C; var news = new List<string>();
            var lan = g.Lh.Of(LanHoa.ID); var anh = g.Lh.Of(LanHoa.AT_ID);
            int loot = Kill(g, g.LhBody(), news);
            Assert.AreEqual("dead", lan.Status); Assert.AreEqual(c.Name, lan.Killer);
            CollectionAssert.Contains(news, LanHoa.SayKilled(LanHoa.NAME, c.Name));
            double key = g.Lh.Key; Assert.AreEqual(key, c.Mats[LanHoa.K_DONE]);
            Assert.That(loot, Is.InRange(1, LanHoa.ROLLS), "đội ra đòn cuối được lục túi Lan Hoa: 10 lượt, mỗi lượt tối đa một món (có lượt trống)");
            // Hai con độc lập (OnDeath của server chỉ xóa xác): Anh Tử vẫn đứng, chưa ghi đợt xong
            Assert.AreEqual("live", anh.Status); Assert.IsTrue(g.Lh.Live); Assert.AreNotEqual(key, c.Mats[LanHoa.K_DONE_AT]);
            Assert.IsNotNull(g.LhBody(LanHoa.AT_ID)); Assert.Greater(g.LhBody(LanHoa.AT_ID).Hp, 0, "hạ Lan Hoa không kéo Anh Tử gục theo");
            // Bảng rơi của Anh Tử: cùng tệp npcdropratelanhua_viet.ini, 10 lượt
            int loot2 = Kill(g, g.LhBody(LanHoa.AT_ID), news);
            Assert.AreEqual("dead", anh.Status); CollectionAssert.Contains(news, LanHoa.SayKilled(LanHoa.AT_NAME, c.Name));
            Assert.That(loot2, Is.InRange(1, LanHoa.ROLLS), "lục túi Anh Tử: 10 lượt");
            Assert.AreEqual(key, c.Mats[LanHoa.K_DONE_AT]); Assert.IsFalse(g.Lh.Live);
            // Cùng khung: không dựng lại thân, mở lại game cũng không ra lại
            for (int i = 0; i < 100; i++) Step(g);
            foreach (var l in g.Lh.Bosses) { Assert.AreEqual("dead", l.Status); var body = g.LhBody(l); Assert.IsTrue(body == null || body.Hp <= 0, "không dựng lại thân"); }
            var h = new Game(c, 9) { LhOn = true }; h.Events.Clear(); h.Enter(LanHoaGen.MAP); h.Tick(DT);
            foreach (var l in h.Lh.Bosses) { Assert.AreEqual("gone", l.Status, l.Def.Name + ": đợt đã xong thì không ra lại"); Assert.IsNull(h.LhBody(l)); }
            // Khung sau ra bình thường
            c.Epoch = At(2026, 12, 27, 14, 30); h.Tick(DT); h.Tick(DT); Assert.IsTrue(h.Lh.Live); Assert.IsNotNull(h.LhBody()); Assert.IsNotNull(h.LhBody(LanHoa.AT_ID));
            // Mở lại game giữa khung sau khi chỉ hạ Lan Hoa: chỉ Anh Tử ra
            c.Mats[LanHoa.K_DONE] = h.Lh.Key; var k = new Game(c, 9) { LhOn = true }; k.Events.Clear(); k.Tick(DT);
            Assert.AreEqual("gone", k.Lh.Of(LanHoa.ID).Status); Assert.AreEqual("live", k.Lh.Of(LanHoa.AT_ID).Status);
        }

        /// <summary>
        /// Màu, dòng thuộc tính đồ rơi (chủ dự án 27/12/2026 báo sai): đồ mặc có phẩm từ Tốt trở lên và dòng ma pháp theo phẩm; ba nhẫn Túi Hành
        /// Trang theo màu bộ của client (Đông Phương Long Châu vàng, Như ý, Cát Tường tím), giữ dòng cố định của mẫu
        /// </summary>
        [Test]
        public void MauDoRoiTheoServer()
        {
            if (!Jx2Items.LoadDefault()) Assert.Ignore("chưa có Jx2Data/items.tsv");
            var g = NewGame(At(2026, 12, 27, 9, 30)); var c = g.C;
            var give = typeof(Game).GetMethod("LhGive", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var rng = new Rng(3);
            foreach (var d in LanHoa.DROP)
            {
                if (d.Tpl == null) continue;
                int n0 = c.Bag.Count; give.Invoke(g, new object[] { LanHoa.LAN_HOA, d, rng });
                var it = c.Bag[c.Bag.Count - 1]; Assert.AreEqual(n0 + 1, c.Bag.Count);
                Assert.GreaterOrEqual(it.Q, 1, d.Name + ": đồ rơi có dòng ma pháp, phẩm từ Tốt");
                if (Jx2Attrs.Loaded) Assert.Greater(it.Affix?.Count ?? 0, 0, d.Name + ": có dòng thuộc tính");
            }
            foreach (var (t, _) in LanHoa.BAG)
            {
                // Từ 28/12/2026 mẫu theo bộ mang sẵn màu của bảng bộ server (TrangBiBo.SetQ, dòng bo), trùng màu Túi Hành Trang đặt
                var it = Items.FromTpl(Jx2Items.Get(t), 999, c.Sect); Assert.AreEqual(LanHoa.BAG_Q[t], it.Q, 1e-9, t + " màu theo bảng bộ");
                Assert.AreEqual(t == "102_24" ? 4 : 3, LanHoa.BAG_Q[t], t);
            }
            var bagRow = Array.Find(LanHoa.DROP, x => x.Bag);
            for (int i = 0; i < 20; i++) give.Invoke(g, new object[] { LanHoa.LAN_HOA, bagRow, rng });
            foreach (var it in c.Bag) if (LanHoa.BAG_Q.ContainsKey(it.T ?? "")) Assert.AreEqual(LanHoa.BAG_Q[it.T], it.Q, it.Name + ": màu theo bộ của client");
        }

        [Test]
        public void BangRoiDungServer()
        {
            // 55 dòng của npcdropratelanhua_viet.ini bỏ ba dòng thức ăn Cổ Mẫu (chủ dự án chốt 27/12/2026); trọng số còn lại không chia lại
            Assert.AreEqual(52, LanHoa.DROP.Length, "52 trong 55 dòng của npcdropratelanhua_viet.ini");
            Assert.AreEqual(99995 - 3990 - 2660 - 15000, LanHoa.SumW(), 1e-9);
            foreach (var f in LanHoa.GU_FEED) Assert.IsFalse(Array.Exists(LanHoa.DROP, d => d.Goods == f.Id), f.Id + ": chưa có Cổ Mẫu nên không rơi");
            Assert.AreEqual(11000, Array.Find(LanHoa.DROP, d => d.Goods == MonPhoBan.NHAN_SAM_VN).W, "dòng khác giữ trọng số server");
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
            foreach (var kv in LanHoa.GOODS)
            {
                Assert.GreaterOrEqual(Jx2Goods.Cell(kv.Value.Art), LanHoa.LH_CELL);
                Assert.IsNotNull(LanHoa.UseLine(kv.Key), kv.Key + ": thẻ món ghi công dụng theo server");
                // Bồng Lai dùng được, không bán (server giá 0); ba món thức ăn Cổ Mẫu chưa có hệ thống nên bán được
                if (LanHoa.IsXcl(kv.Key)) { Assert.IsTrue(Shops.Usable(kv.Key)); Assert.AreEqual(0, LanHoa.SELL[kv.Key]); }
                else { Assert.IsFalse(Shops.Usable(kv.Key)); Assert.Greater(LanHoa.SELL[kv.Key], 0, kv.Key + " có giá bán"); }
            }
            Assert.AreEqual(3, LanHoa.GU_FEED.Length, "Chân thỏ, Mảnh Băng thạch, Băng thạch là thức ăn Cổ Mẫu (gu_matrix_feed.txt)");
            // Thống kê: 2 triệu lượt gieo, mỗi dòng ra gần đúng trọng số
            var rng = new Rng(12345); const int N = 2000000; var n = new Dictionary<LhDrop, int>(); int none = 0;
            for (int i = 0; i < N; i++) { var d = LanHoa.Roll(rng.Next()); if (d == null) none++; else n[d] = (n.TryGetValue(d, out int k) ? k : 0) + 1; }
            foreach (var d in LanHoa.DROP)
            {
                double want = d.W / LanHoa.RAND * N, sd = Math.Sqrt(want * (1 - d.W / LanHoa.RAND));
                n.TryGetValue(d, out int got);
                Assert.That(got, Is.InRange(want - 5 * sd - 1, want + 5 * sd + 1), d.Name + $": {got} lần, mong {want:0}");
            }
            // Lượt trống: 100.000 trừ tổng trọng số còn lại (21.655%)
            double pn = 1 - LanHoa.SumW() / LanHoa.RAND, wn = pn * N, sn = Math.Sqrt(wn * (1 - pn));
            Assert.That(none, Is.InRange(wn - 5 * sn, wn + 5 * sn), $"lượt trống {none}, mong {wn:0}");
            // Túi Hành Trang: Đông Phương Long Châu 50%, Như ý 25%, Cát Tường 25%
            var bag = new Dictionary<string, int>(); for (int i = 0; i < 100000; i++) { var t = LanHoa.BagRoll(rng.Next()); bag[t] = (bag.TryGetValue(t, out int k) ? k : 0) + 1; }
            Assert.AreEqual(50000, bag["102_24"], 800); Assert.AreEqual(25000, bag["102_23"], 700); Assert.AreEqual(25000, bag["102_22"], 700);
            // Mẫu đồ, mật tịch có trong bảng của game
            if (Jx2Items.LoadDefault()) foreach (var d in LanHoa.DROP) if (d.Tpl != null) Assert.IsNotNull(Jx2Items.Get(d.Tpl), d.Name + " → " + d.Tpl);
            if (Jx2Items.LoadDefault()) foreach (var (t, _) in LanHoa.BAG) Assert.IsNotNull(Jx2Items.Get(t), t);
            if (Jx2Books.LoadDefault()) foreach (var d in LanHoa.DROP) if (d.Book > 0) Assert.IsNotNull(Jx2Books.Book(d.Book), d.Name);
        }

        [Test]
        public void BongLaiNhanKinhNghiemDanhQuai()
        {
            // xiancao.lua: Tiên Thủy 150, Lộ Thủy 120, 7200 giây
            Assert.AreEqual(150, LanHoa.XclSpeed(LanHoa.BL_TIEN)); Assert.AreEqual(120, LanHoa.XclSpeed(LanHoa.BL_LO)); Assert.AreEqual(7200, LanHoa.XclSec(LanHoa.BL_LO));
            var g = NewGame(At(2026, 12, 27, 8, 0), false); var c = g.C; Assert.AreEqual(1, g.XclK);
            c.Mats[LanHoa.BL_LO] = 2; c.Mats[LanHoa.BL_TIEN] = 1;
            Assert.IsNull(g.UseGoodsWhy(LanHoa.BL_LO)); Assert.IsTrue(g.UseGoods(LanHoa.BL_LO));
            Assert.AreEqual(1.2, g.XclK, 1e-12); Assert.AreEqual(7200, g.XclLeft, 1e-6); Assert.AreEqual(1, c.Mats[LanHoa.BL_LO]);
            // Cùng loại: cộng thêm thời gian
            Assert.IsTrue(g.UseGoods(LanHoa.BL_LO)); Assert.AreEqual(14400, g.XclLeft, 1e-6);
            // Mạnh hơn: thay, thời gian về 0 rồi tính 2 giờ
            Assert.IsTrue(g.UseGoods(LanHoa.BL_TIEN)); Assert.AreEqual(1.5, g.XclK, 1e-12); Assert.AreEqual(7200, g.XclLeft, 1e-6);
            // Yếu hơn khi đang có bình mạnh: không dùng được, không mất món
            c.Mats[LanHoa.BL_LO] = 1; StringAssert.Contains("mạnh hơn", g.UseGoodsWhy(LanHoa.BL_LO)); Assert.IsFalse(g.UseGoods(LanHoa.BL_LO)); Assert.AreEqual(1, c.Mats[LanHoa.BL_LO]);
            // Hết 2 giờ thì về 1
            c.Epoch += 7200 * 1000 + 1; Assert.AreEqual(1, g.XclK); Assert.IsNull(g.UseGoodsWhy(LanHoa.BL_LO));
            // Hạ quái: kinh nghiệm nhân 1,5 so với cùng trận không có bình
            double Gain(bool on)
            {
                var h = NewGame(At(2026, 12, 27, 8, 0), false); Assert.IsTrue(h.TestBoost("vodang")); h.Refresh();
                h.Player.Buffs.Add(new Buff { Id = "thu_vo_dich", Name = "Thử", T = 1e6, Dur = 1e6, Inv = true, Good = true });
                if (on) { h.C.Mats[LanHoa.K_XCL_SPEED] = 150; h.C.Mats[LanHoa.K_XCL_END] = h.C.Epoch + 3600e3; }
                // Map dã ngoại đầu tiên có bãi quái cấp thấp
                MapDef fm = null; foreach (var md in World.MAPS) if (md.Camps != null && md.Camps.Count > 0 && World.Open(md.Id) && md.Min <= 20) { fm = md; break; }
                Assert.IsNotNull(fm); h.Enter(fm.Id); for (int i = 0; i < 5; i++) h.Tick(DT); h.Events.Clear();
                Actor m = null; foreach (var o in h.Mobs) if (o.Kind == "mob" && o.Hp > 0 && o.Def?.Boss != true) { m = o; break; }
                Assert.IsNotNull(m, fm.Id + " có quái");
                var p = h.Player; p.X = p.Px = m.X + 1; p.Y = p.Py = m.Y; p.Path.Clear(); m.Hp = 1; h.Attack(m.Id);
                for (int i = 0; i < 200; i++)
                {
                    h.Tick(DT);
                    foreach (var e in h.Events) if (e is KillEvent k && k.Mob == m.Def.Id) return k.Xp;
                    h.Events.Clear();
                }
                Assert.Fail("không hạ được quái"); return 0;
            }
            double a = Gain(false), b = Gain(true);
            Assert.Greater(a, 0); Assert.AreEqual(Math.Round(a * 1.5), b, 1, "kinh nghiệm đánh quái nhân 1,5");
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
            // Auto đánh con gần nhất, gục rồi thì sang con kia; cả hai gục thì quay về
            for (int n = 0; n < 2; n++)
            {
                Actor b = null;
                for (int i = 0; i < 6000 && ((b = g.LhNearest()) == null || b.Hp >= LanHoa.HP); i++) Tick(0.05);
                Assert.IsNotNull(b, "auto tìm thấy boss thứ " + (n + 1)); Assert.Less(b.Hp, LanHoa.HP, "auto tới đánh " + b.Name + ": " + bot.Status);
                b.Hp = 1; var l = g.LhOf(b.Id);
                for (int i = 0; i < 600 && l.Status == "live"; i++) Tick(0.05);
                Assert.AreEqual("dead", l.Status, b.Name);
            }
            Assert.IsFalse(g.Lh.Live);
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
