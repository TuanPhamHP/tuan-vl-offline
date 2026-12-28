// Boss Hoàng Kim và Thần Tài Bảo Rương (Data/HoangKim.cs, HoangKimGen.cs, Sim/Game.HoangKim.cs, Game.ThanTai.cs, Bot/Bot.HoangKim.cs;
// docs/thiet-ke/boss-hoang-kim.md; chủ dự án giao 27/12/2026)
using System;
using System.Collections.Generic;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class HoangKimTests
    {
        static double At(int y, int mo, int d, int h, int mi, int s = 0) => new DateTimeOffset(y, mo, d, h, mi, s, TimeSpan.FromHours(7)).ToUnixTimeMilliseconds();
        const double DT = 0.05;

        bool jx2Was;
        [SetUp] public void Nap() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;

        static Game NewGame(double epoch, bool on = true)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 7) { HkOn = on }; g.Events.Clear();
            c.Epoch = epoch; return g;
        }
        static List<string> Step(Game g)
        {
            g.Tick(DT); var r = new List<string>();
            foreach (var e in g.Events) if (e is LogEvent le && le.Tone == "ht") r.Add(le.Text);
            g.Events.Clear(); return r;
        }
        /// <summary>Người thử Võ Đang cấp 90 vô địch đứng ở map của đợt bắt đầu lúc epoch</summary>
        static Game OnMap(double epoch)
        {
            var g = NewGame(epoch);
            Assert.IsTrue(g.TestBoost("vodang")); g.C.Lvl = 90; g.Refresh();
            g.Player.Buffs.Add(new Buff { Id = "thu_vo_dich", Name = "Thử", T = 1e6, Dur = 1e6, Inv = true, Good = true });
            Step(g); g.Enter(g.Hk.Map); g.Events.Clear();
            for (int i = 0; i < 10; i++) Step(g);
            return g;
        }

        [Test]
        public void LichBonDotMoiNgay()
        {
            Assert.AreEqual(-1, HoangKim.SlotAt(At(2026, 12, 27, 12, 29, 59), out _));
            Assert.AreEqual(0, HoangKim.SlotAt(At(2026, 12, 27, 12, 30), out double s0)); Assert.AreEqual(At(2026, 12, 27, 12, 30), s0);
            Assert.AreEqual(0, HoangKim.SlotAt(At(2026, 12, 27, 12, 59, 59), out _));
            Assert.AreEqual(-1, HoangKim.SlotAt(At(2026, 12, 27, 13, 0), out _), "sống 30 phút");
            Assert.AreEqual(1, HoangKim.SlotAt(At(2026, 12, 27, 15, 30), out _));
            Assert.AreEqual(2, HoangKim.SlotAt(At(2026, 12, 27, 19, 45), out _));
            Assert.AreEqual(3, HoangKim.SlotAt(At(2026, 12, 27, 22, 30), out _));
            Assert.AreEqual(At(2026, 12, 28, 12, 30), HoangKim.NextStart(At(2026, 12, 27, 23, 0)));
            // Không trùng Lan Hoa (9:30, 14:30 một giờ) và boss thế giới (14:30, 21:30 hai mươi phút)
            foreach (int m in HoangKim.SLOT_MIN)
            {
                double t = At(2026, 12, 27, 0, 0) + m * 60e3 + 60e3;
                Assert.AreEqual(-1, LanHoa.SlotAt(t, out _), "trùng Lan Hoa lúc " + m);
                Assert.AreEqual(-1, WorldBoss.SlotAt(t, out _), "trùng boss thế giới lúc " + m);
            }
            // Chỗ, hào kiệt rút theo đợt, tất định, trong bảng server; đủ sáu hào kiệt qua nhiều ngày
            var seen = new HashSet<int>(); var spots = new HashSet<int>();
            for (int d = 0; d < 200; d++)
                for (int i = 0; i < 4; i++)
                {
                    double s = HoangKim.SlotStart(Economy.DayOf(At(2026, 12, 27, 12, 0)) + d, i); var p = HoangKim.Pick(s);
                    Assert.AreEqual(p, HoangKim.Pick(s)); seen.Add(p.Boss); spots.Add(p.Spot);
                }
            Assert.AreEqual(6, seen.Count); Assert.AreEqual(3, spots.Count);
            Assert.AreEqual(1000, SumW(), "trọng số LSB_NPC_GOLD_BOSS cộng 1000");
            for (int i = 0; i < 3; i++)
            {
                Assert.IsTrue(World.MAP.Has(HoangKimGen.MAP[i]), HoangKimGen.MAP[i]); var m = Game.GetMap(HoangKimGen.MAP[i]);
                var at = PathFind.NearestFree(m, new Pt(HoangKimGen.POS[i * 2], HoangKimGen.POS[i * 2 + 1])); Assert.IsNotNull(at);
                Assert.Greater(PathFind.FindPath(m, m.Entry, at).Count, 0, HoangKimGen.MAP[i] + ": chỗ ra đi tới được");
            }
        }
        static double SumW() { double s = 0; foreach (var b in HoangKim.BOSSES) s += b.W; return s; }

        [Test]
        public void RaTheoGioHetGioThiDi()
        {
            var off = NewGame(At(2026, 12, 27, 12, 40), false); Step(off); Assert.IsNull(off.Hk, "tắt (sim, test) thì không có");
            var g = NewGame(At(2026, 12, 27, 12, 29)); Step(g); Assert.IsNull(g.Hk);
            g.C.Epoch = At(2026, 12, 27, 12, 30); var news = Step(g);
            Assert.IsNotNull(g.Hk); Assert.IsTrue(g.Hk.Live); CollectionAssert.Contains(news, HoangKim.SayAppear(g.Hk.Spot, g.Hk.Boss));
            Assert.AreEqual(0, g.Hk.ActorId, "không ở map boss thì không có thân");
            var gone = HoangKim.SayGone(g.Hk.Spot, g.Hk.Boss);
            g.C.Epoch = At(2026, 12, 27, 13, 0); news = Step(g);
            CollectionAssert.Contains(news, gone);
            Assert.IsNull(g.Hk, "hết 30 phút, không còn rương thì xóa đợt");
            Assert.AreEqual(HoangKim.SlotKey(Economy.DayOf(g.C.Epoch), 0), g.C.Mats[HoangKim.K_DONE]);
            g.C.Epoch = At(2026, 12, 27, 15, 30); Step(g); Assert.IsTrue(g.Hk.Live, "15:30 ra đợt mới");
        }

        [Test]
        public void ChiSoMocMauRaRuong()
        {
            var g = OnMap(At(2026, 12, 27, 19, 30)); var b = g.HkBody(); var w = g.Hk;
            Assert.IsNotNull(b); Assert.IsTrue(g.IsHk(b)); Assert.AreEqual(w.Boss.Name, b.Name);
            Assert.AreEqual(HoangKim.HP, b.St.HpMax); Assert.AreEqual(85, b.Lvl);
            Assert.AreEqual(w.Boss.AtkMin, b.St.PatkMin); Assert.AreEqual(w.Boss.AtkMax, b.St.MatkMax);
            Assert.IsTrue(b.St.Pdef == 150 && b.St.PdefP == 0.3 && b.St.Mdef == 150 && b.St.AccR == 2000 && b.St.DodgeR == 30);
            // Tụt qua 80% thì rải 40 Bảo rương; qua một lúc nhiều mốc thì rải đủ mỗi mốc
            b.Hp = HoangKim.HP * 0.79; Step(g); Assert.AreEqual(1, w.Sprung); Assert.AreEqual(40, g.HkBoxesLeft(false));
            b.Hp = HoangKim.HP * 0.39; Step(g); Assert.AreEqual(3, w.Sprung); Assert.AreEqual(120, g.HkBoxesLeft(false));
            int props = 0; foreach (var o in g.Mobs) if (g.HkIsBox(o)) { props++; Assert.IsTrue(g.IsProp(o)); }
            Assert.AreEqual(120, props, "rương có thân khi đứng ở map");
            foreach (var x in w.Boxes) Assert.Less(Math.Sqrt((x.X - w.X) * (x.X - w.X) + (x.Y - w.Y) * (x.Y - w.Y)), HoangKim.BOX_R + 2, "rải quanh chỗ ra");
            // Mở: đủ gần, cấp 80 đã vào phái; mở xong phải chờ 60 giây mới mở Bảo rương tiếp
            var box = w.Boxes[0]; var p = g.Player; p.X = p.Px = box.X; p.Y = p.Py = box.Y;
            double mbr0 = g.GoodsHave(HoangKim.MBR, false);
            Assert.IsNull(g.HkOpenWhy(box.ActorId)); Assert.IsTrue(g.HkOpen(box.ActorId));
            Assert.AreEqual(mbr0 + HoangKim.MBR_A, g.GoodsHave(HoangKim.MBR, false), "Bảo rương cho 10 Lương Sơn Mật Bảo Rương");
            var nb = w.Boxes.Find(x => !x.Taken && x.ActorId != 0); p.X = p.Px = nb.X; p.Y = p.Py = nb.Y;
            StringAssert.StartsWith("Thời gian CD", g.HkOpenWhy(nb.ActorId));
            g.C.Epoch += 61000; Step(g); nb = w.Boxes.Find(x => !x.Taken && x.ActorId != 0); p.X = p.Px = nb.X; p.Y = p.Py = nb.Y;
            Assert.IsNull(g.HkOpenWhy(nb.ActorId), "hết 60 giây mở tiếp được");
            // Rương sống 3 phút
            g.C.Epoch += 181000; Step(g); Step(g); Assert.AreEqual(0, g.HkBoxesLeft(false));
            // Chưa đủ cấp 80 thì không mở được
            g.C.Lvl = 70; b.Hp = HoangKim.HP * 0.1; Step(g); nb = w.Boxes.Find(x => !x.Taken && x.ActorId != 0); p.X = p.Px = nb.X; p.Y = p.Py = nb.Y;
            StringAssert.Contains("cấp độ 80", g.HkOpenWhy(nb.ActorId));
        }

        [Test]
        public void HaBossThuongCVaDaiBaoRuong()
        {
            var g = OnMap(At(2026, 12, 27, 22, 30)); var c = g.C; var w = g.Hk; var b = g.HkBody(); var news = new List<string>();
            var p = g.Player; p.X = p.Px = b.X + 1.2; p.Y = p.Py = b.Y; p.Path.Clear();
            b.Hp = 1; w.Sprung = 4; g.Attack(b.Id);
            double mbr0 = g.GoodsHave(HoangKim.MBR, false);
            for (int i = 0; i < 400 && w.Live; i++) news.AddRange(Step(g));
            Assert.AreEqual("dead", w.Status); Assert.AreEqual(c.Name, w.Killer);
            CollectionAssert.Contains(news, HoangKim.SayKilled(c.Name, w.Boss));
            Assert.AreEqual(w.Key, c.Mats[HoangKim.K_DONE]);
            Assert.GreaterOrEqual(g.GoodsHave(HoangKim.MBR, false), mbr0 + HoangKim.MBR_C, "thưởng C: 40 Mật Bảo Rương");
            Step(g); Assert.AreEqual(40, g.HkBoxesLeft(true), "gục thì rải 40 Đại Bảo Rương");
            Assert.IsNotNull(g.HkWant()); Assert.IsTrue(g.HkWant().Big);
            // Mở lại game cùng khung: boss không ra lại
            var h = new Game(c, 9) { HkOn = true }; h.Events.Clear(); h.Tick(DT); Assert.AreEqual("gone", h.Hk.Status);
            Assert.AreEqual(HoangKim.TITLE + " chưa ra.", h.HkAutoWhy());
        }

        [Test]
        public void ThienCangHienVienMoiNgayMotLan()
        {
            var g = NewGame(At(2026, 12, 27, 12, 30)); g.C.Lvl = 90; g.C.Sect = "vodang";
            var roll = typeof(Game).GetMethod("HkRollC", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            double tcl0 = g.GoodsHave("thien_cang_lenh", false);
            for (int i = 0; i < 400; i++) roll.Invoke(g, null);
            Assert.LessOrEqual(g.GoodsHave("thien_cang_lenh", false) - tcl0, 1, "Thiên Cang Lệnh mỗi ngày một lần");
            int xv = 0; foreach (var it in g.C.Bag) if ((it.Name ?? "").StartsWith("Hiên Viên")) xv++;
            Assert.LessOrEqual(xv, 1, "Hiên Viên mỗi ngày một lần");
        }

        [Test]
        public void BangThuongDungServer()
        {
            Assert.AreEqual(100, HoangKim.SumW(HoangKimGen.A)); Assert.AreEqual(100, HoangKim.SumW(HoangKimGen.B)); Assert.AreEqual(100, HoangKim.SumW(HoangKimGen.C));
            Assert.AreEqual(100, HoangKim.SumW(HoangKimGen.XINGKE)); Assert.AreEqual(100, HoangKim.SumW(HoangKimGen.TIANYI)); Assert.AreEqual(100, HoangKim.SumW(HoangKimGen.XUANYUAN));
            Assert.AreEqual(100000, HoangKim.SumW(HoangKimGen.MBR), "Mật Bảo Rương luôn ra một dòng (RandRange 100.000)");
            foreach (var t in new[] { HoangKimGen.TANG, HoangKimGen.KIM, HoangKimGen.BACH_KIM, HoangKimGen.THAN_TAI }) Assert.AreEqual(HoangKim.CHEST_RAND, HoangKim.SumW(t));
            Assert.AreEqual("Thiên Cang Lệnh", HoangKimGen.C[0].Name); Assert.IsTrue(HoangKimGen.C[0].News); Assert.AreEqual("xuanyuan", HoangKimGen.C[6].Sub);
            Assert.AreEqual(5000000, HoangKimGen.TANG[0].Xp); Assert.AreEqual(5050, HoangKimGen.TANG[0].W);
            Assert.AreEqual(HoangKim.THAN_TAI, HoangKimGen.TANG[4].Item.Id); Assert.AreEqual(50, HoangKimGen.TANG[4].W, "Tàng Rương 0,5% ra Thần Tài Bảo Rương");
            foreach (var t in new[] { HoangKimGen.A, HoangKimGen.B, HoangKimGen.C, HoangKimGen.MBR, HoangKimGen.TANG, HoangKimGen.KIM, HoangKimGen.BACH_KIM, HoangKimGen.THAN_TAI })
                foreach (var d in t)
                {
                    if (d.Item?.Id != null) Assert.IsNotNull(ItemLooks.Goods(d.Item.Id), d.Name + ": món hàng có thẻ");
                    if (d.Sub != null) Assert.IsNotNull(HoangKimGen.Sub(d.Sub));
                }
            if (Jx2Items.LoadDefault())
                foreach (var t in new[] { HoangKimGen.XINGKE, HoangKimGen.TIANYI, HoangKimGen.XUANYUAN }) foreach (var d in t) Assert.IsNotNull(Jx2Items.Get(d.Item.Tpl), d.Name);
            // Gieo: dòng cuối nhận số lớn nhất, vượt tổng thì không có
            Assert.AreEqual(HoangKimGen.TANG[0], HoangKim.Roll(HoangKimGen.TANG, 0, HoangKim.CHEST_RAND));
            Assert.AreEqual(HoangKimGen.TANG[4], HoangKim.Roll(HoangKimGen.TANG, 0.99999, HoangKim.CHEST_RAND));
            foreach (var kv in HoangKim.LOOKS) { Assert.That(Jx2Goods.Cell(kv.Value.Art), Is.InRange(520, 539)); Assert.IsNotNull(HoangKim.UseLine(kv.Key)); }
            Assert.IsTrue(Shops.Usable(HoangKim.MOC) && Shops.Usable(HoangKim.MBR) && !Shops.Usable(HoangKim.KEY));
        }

        [Test]
        public void MatBaoRuongCanChiaKhoa()
        {
            var g = NewGame(At(2026, 12, 27, 10, 0)); var c = g.C; c.Lvl = 90; c.Sect = "vodang";
            c.Mats[Shops.MatKey(HoangKim.MBR, false)] = 150;
            StringAssert.Contains("chìa khóa", g.UseGoodsWhy(HoangKim.MBR));
            c.Money = 0; StringAssert.StartsWith("Cần", g.HkKeyWhy(), "đổi chìa cần 50 vàng");
            c.Money = TrangBiBo.Money(60); Assert.IsTrue(g.HkKeyBuy());
            Assert.AreEqual(50, g.GoodsHave(HoangKim.MBR, false)); Assert.AreEqual(1, g.GoodsHave(HoangKim.KEY, false));
            double tc0 = g.GoodsHave(MonPhoBan.MANH_THIEN_CANG, false) + g.GoodsHave(MonPhoBan.MANH_THIEN_CANG, true);
            Assert.AreEqual(1, g.UseGoodsN(HoangKim.MBR, 5), "một chìa mở một rương");
            Assert.AreEqual(49, g.GoodsHave(HoangKim.MBR, false)); Assert.AreEqual(0, g.GoodsHave(HoangKim.KEY, false));
            Assert.GreaterOrEqual(g.GoodsHave(MonPhoBan.MANH_THIEN_CANG, false) + g.GoodsHave(MonPhoBan.MANH_THIEN_CANG, true), tc0 + 1, "mỗi rương 1 Mảnh Thiên Cang");
            c.Lvl = 70; c.Mats[Shops.MatKey(HoangKim.KEY, false)] = 1; StringAssert.Contains("cấp độ 80", g.UseGoodsWhy(HoangKim.MBR));
        }

        [Test]
        public void ThanTaiMocRuongOnlineGhepMo()
        {
            var g = NewGame(At(2026, 12, 27, 8, 0), false); var c = g.C;
            g.AddOnline(3599); Assert.AreEqual(0, g.GoodsHave(HoangKim.MOC, false));
            g.AddOnline(1); Assert.AreEqual(1, g.GoodsHave(HoangKim.MOC, false), "đủ một giờ online được 1 Mộc Rương");
            g.AddOnline(7200); Assert.AreEqual(3, g.GoodsHave(HoangKim.MOC, false)); Assert.AreEqual(3, g.TtbOnlineToday());
            c.Epoch = At(2026, 12, 28, 8, 0); Assert.AreEqual(0, g.TtbOnlineToday(), "sang ngày tính lại");
            // Ghép: 25 Mộc Rương cộng 20 Xu vật phẩm
            c.Mats[Shops.MatKey(HoangKim.MOC, false)] = 30;
            StringAssert.Contains("Xu vật phẩm", g.UseGoodsWhy(HoangKim.MOC));
            c.Mats[TrangBiBoCt.XU] = 25; Assert.AreEqual(1, g.UseGoodsN(HoangKim.MOC, 3), "đủ ghép một lần");
            Assert.AreEqual(5, g.GoodsHave(HoangKim.MOC, false)); Assert.AreEqual(5, c.Mats[TrangBiBoCt.XU]);
            Assert.AreEqual(1, g.GoodsHave(HoangKim.TANG, true) + g.GoodsHave(HoangKim.TANG, false));
            // Mở chuỗi rương: mỗi lần trừ một rương, luôn ra một dòng
            c.Lvl = 90; double xp0 = c.Xp, m0 = c.Money;
            c.Mats[Shops.MatKey(HoangKim.TANG, false)] = 20; c.Mats[Shops.MatKey(HoangKim.KIM, false)] = 5; c.Mats[Shops.MatKey(HoangKim.BACH_KIM, false)] = 5; c.Mats[Shops.MatKey(HoangKim.THAN_TAI, false)] = 5;
            foreach (var id in new[] { HoangKim.TANG, HoangKim.KIM, HoangKim.BACH_KIM, HoangKim.THAN_TAI })
            {
                double before = g.GoodsHave(id, false) + g.GoodsHave(id, true);
                Assert.AreEqual(3, g.UseGoodsN(id, 3), id);
                Assert.LessOrEqual(g.GoodsHave(id, false) + g.GoodsHave(id, true), before - 2, id + ": mở là trừ rương (có thể ra thêm rương cùng loại)");
            }
            Assert.IsTrue(c.Xp > xp0 || c.Money > m0 || c.Lvl > 90, "mở rương ra kinh nghiệm hay tiền");
        }

        [Test]
        public void AutoDiDanhVaMoRuong()
        {
            double start = At(2026, 12, 27, 12, 30); var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
            Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = 90; g.Refresh();
            c.Epoch = start - 2000; g.HkOn = true;
            g.Player.Buffs.Add(new Buff { Id = "thu_vo_dich", Name = "Thử", T = 1e6, Dur = 1e6, Inv = true, Good = true });
            string home = g.Map.Def.Id;
            c.Bot.AutoQuest = false; c.BotOn = true; var bot = new LacKiem.Bot.Bot(g); bot.Start(); g.Events.Clear();
            void Tick(double sec) { for (int i = 0; i < sec / DT; i++) { g.Tick(DT); bot.Tick(DT); foreach (var e in g.Events) bot.OnEvent(e); g.Events.Clear(); } }
            for (int i = 0; i < 400 && (g.Hk == null || g.Map.Def.Id != g.Hk.Map); i++) Tick(0.05);
            Assert.AreEqual(g.Hk.Map, g.Map.Def.Id, "auto thần hành tới map boss: " + g.HkAutoWhy() + " / " + bot.Status);
            Actor b = null;
            for (int i = 0; i < 6000 && ((b = g.HkBody()) == null || b.Hp >= HoangKim.HP); i++) Tick(0.05);
            Assert.IsNotNull(b); Assert.Less(b.Hp, HoangKim.HP, "auto tới đánh: " + bot.Status);
            // Tụt qua 80% thì auto ghé mở Bảo rương. Auto chỉ ghé rương cách mình dưới 6 ô, rương rải quanh chỗ ra của boss; trận đánh kéo boss và
            // người chơi đi xa chỗ ra tùy sức đánh (dòng đồ đổi theo server 28/12/2026 làm lệch chỗ đứng), nên đặt người chơi cạnh chỗ ra trước khi tụt máu
            g.Player.X = g.Player.Px = g.Hk.X + 1; g.Player.Y = g.Player.Py = g.Hk.Y; g.Player.Path.Clear();
            b.Hp = HoangKim.HP * 0.79; double mbr0 = g.GoodsHave(HoangKim.MBR, false);
            for (int i = 0; i < 1200 && g.GoodsHave(HoangKim.MBR, false) == mbr0; i++) Tick(0.05);
            Assert.Greater(g.GoodsHave(HoangKim.MBR, false), mbr0, "auto mở Bảo rương: " + bot.Status);
            // Hạ boss, mở Đại Bảo Rương rồi quay về khi hết rương mở được
            b = g.HkBody(); if (b != null) b.Hp = 1;
            for (int i = 0; i < 600 && g.Hk.Live; i++) Tick(0.05);
            Assert.AreEqual("dead", g.Hk.Status);
            double big0 = g.HkBoxesLeft(true);
            for (int i = 0; i < 1200 && g.HkBoxesLeft(true) == big0; i++) Tick(0.05);
            Assert.Less(g.HkBoxesLeft(true), big0, "auto mở Đại Bảo Rương: " + bot.Status);
            // Chưa đủ cấp thì auto không đi
            var c2 = Chars.SimChar("Thử", BotConfig.DefaultBot()); c2.Lvl = 40; c2.Epoch = start + 1000;
            var g2 = new Game(c2, 5) { HkOn = true }; string home2 = g2.Map.Def.Id;
            c2.Bot.AutoQuest = false; c2.BotOn = true; var bot2 = new LacKiem.Bot.Bot(g2); bot2.Start(); g2.Events.Clear();
            for (int i = 0; i < 200; i++) { g2.Tick(DT); bot2.Tick(DT); g2.Events.Clear(); }
            Assert.IsNotNull(g2.Hk); Assert.IsNotNull(g2.HkAutoWhy()); Assert.AreEqual(home2, g2.Map.Def.Id, "cấp 40 thì auto không đi");
        }
    }
}
