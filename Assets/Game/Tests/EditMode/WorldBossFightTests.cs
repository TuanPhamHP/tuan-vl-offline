// Boss thế giới vòng B3b (chiêu một phái), B4 (hộp quanh xác, rương vàng), B5 (thưởng, bán món hàng); docs/thiet-ke/boss-the-gioi.md
using System;
using System.Collections.Generic;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class WorldBossFightTests
    {
        const double DT = 0.05;
        static double At(int y, int mo, int d, int h, int mi, int s = 0) => new DateTimeOffset(y, mo, d, h, mi, s, TimeSpan.FromHours(7)).ToUnixTimeMilliseconds();
        static List<string> Step(Game g)
        {
            g.Tick(DT); var r = new List<string>();
            foreach (var e in g.Events) if (e is LogEvent le && le.Tone == "ht") r.Add(le.Text);
            g.Events.Clear(); return r;
        }
        static void Run(Game g, double sec) { for (int i = 0; i < sec / DT; i++) Step(g); }

        /// <summary>Nhân vật cấp 90 (Võ Đang) đứng ở map boss đợt 14 giờ 30 ngày 25/12/2026; inv: mang vô địch</summary>
        static Game OnBossMap(bool inv = true)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
            c.Epoch = At(2026, 12, 25, 14, 29, 59); g.WbOn = true; g.WbCrowdForce = -1;
            Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = 90; g.Refresh(); g.Events.Clear();
            if (inv) g.Player.Buffs.Add(new Buff { Id = "thu_vo_dich", Name = "Thử", T = 1e6, Dur = 1e6, Inv = true, Good = true });
            g.Enter(WorldBoss.BOSSES[WorldBoss.Pick(2026122514).Boss].Map); g.Events.Clear();
            for (int i = 0; i < 30; i++) Step(g);
            Assert.IsNotNull(g.WbBody());
            return g;
        }
        static void Near(Game g, double x, double y, double d)
        {
            var p = g.Player; p.X = p.Px = x + d; p.Y = p.Py = y; p.Path.Clear();
        }
        /// <summary>Đánh boss tới khi có tên trong sổ, rồi hạ boss bằng một đòn; chạy thêm một nhịp để hộp rải ra</summary>
        static void Kill(Game g)
        {
            var m = g.WbBody(); Near(g, m.X, m.Y, 1.2); g.Attack(m.Id);
            for (int i = 0; i < 400 && !g.WbJoined; i++) Step(g);
            Assert.IsTrue(g.WbJoined);
            m.Hp = 1; for (int i = 0; i < 400 && g.Wb.Status == "live"; i++) Step(g);
            Assert.AreEqual("dead", g.Wb.Status); Step(g); g.Stop();
        }

        /* ---------------- B3b: chiêu một phái ---------------- */

        [Test]
        public void PhaiTheoHatGiong()
        {
            Assert.AreEqual(10, Skills.JOINABLE.Length, "mười phái chơi được");
            var seen = new HashSet<string>();
            for (int d = 1; d <= 28; d++)
                for (int h = 14; h <= 21; h += 7)
                {
                    double seed = 20270200 + d * 100 + h; string s = WorldBoss.SectOf(seed);
                    Assert.AreEqual(s, WorldBoss.SectOf(seed), "tất định"); CollectionAssert.Contains(Skills.JOINABLE, s); seen.Add(s);
                }
            Assert.GreaterOrEqual(seen.Count, 7, "56 đợt phải ra nhiều phái");
            // Tin boss ra ghi phái của đợt
            var g = OnBossMap(); Assert.AreEqual(WorldBoss.SectOf(2026122514), g.Wb.Sect);
            StringAssert.Contains(WorldBoss.SectName(g.Wb.Sect), WorldBoss.SayAppear(g.Wb.Boss, g.Wb.Sect));
        }

        [Test]
        public void ChiChieuTanCong()
        {
            foreach (var sect in Skills.JOINABLE)
            {
                var kit = Game.WbKit(sect);
                Assert.Greater(kit.Count, 2, sect + ": có đủ chiêu tấn công");
                bool basic = false;
                foreach (var k in kit)
                {
                    Assert.AreEqual(sect, k.Sect);
                    CollectionAssert.Contains(new[] { "strike", "nova", "bolt", "blast", "dash" }, k.Kind, k.Name);
                    Assert.IsTrue(k.Buff == null && !k.Heal.HasValue && !k.Gather && !k.Toggle && !k.Trap && !k.Sit && !k.Dance && !k.Wall.HasValue, k.Name + ": bỏ hỗ trợ, tăng sức, hồi máu");
                    Assert.IsTrue(k.Coef > 0 || k.Debuff != null, k.Name);
                    Assert.LessOrEqual(k.Unlock, WorldBoss.LVL, k.Name + ": chiêu mở tới cấp 90");
                    Assert.IsNotNull(k.Dmg, k.Name + ": loại sát thương theo nhánh");
                    // Cấp chiêu cao nhất mà cấp 90 luyện được
                    var bs = Skills.SKILL[k.Id]; double lv = 1, max = Skills.MaxLv(bs);
                    while (lv < max && Skills.NeedLvl(bs, lv + 1) <= WorldBoss.LVL) lv++;
                    Assert.AreEqual(Skills.At(bs, lv).Coef, k.Coef, k.Name + ": cấp chiêu cao nhất ở cấp 90");
                    if (!(k.Cd > 0)) basic = true;
                }
                Assert.IsTrue(basic, sect + ": có đòn thường");
            }
        }

        [Test]
        public void BiDanhThiTungChieu()
        {
            var g = OnBossMap(); var m = g.WbBody(); var w = g.Wb;
            // Khởi đầu bị động: đứng cạnh không đánh thì boss không ra chiêu
            Near(g, m.X, m.Y, 1.5); Run(g, 2);
            Assert.AreEqual(0, m.Target); Assert.AreNotEqual("cast", m.State); Assert.IsEmpty(w.Cds.Keys());
            // Bị đánh: nhắm người đánh, xoay chiêu theo hồi chiêu
            g.Attack(m.Id); bool cast = false; var used = new HashSet<string>();
            for (int i = 0; i < 600; i++)
            {
                Step(g);
                if (m.State == "cast") cast = true;
                if (w.Pend != null) used.Add(w.Pend.Id);
                foreach (var k in w.Cds.Keys()) used.Add(k);
            }
            Assert.IsTrue(cast, "boss ra đòn khi bị đánh");
            Assert.AreEqual(g.Player.Id, m.Target);
            var kitIds = new HashSet<string>(); foreach (var k in w.Kit) kitIds.Add(k.Id);
            Assert.Greater(used.Count, 1, "dùng nhiều chiêu, không chỉ đòn thường");
            foreach (var id in used) CollectionAssert.Contains(kitIds, id, "chỉ chiêu trong bộ chiêu tấn công của phái");
        }

        [Test]
        public void ChieuTrungNguoiThat()
        {
            // Không vô địch: chiêu boss gây sát thương lên người chơi theo đường Hit của game (công boss 2000–4000 nhân hệ số chiêu)
            var g = OnBossMap(false); var m = g.WbBody(); var p = g.Player;
            Near(g, m.X, m.Y, 1.2); g.Attack(m.Id); double hp0 = p.St.HpMax; bool hurt = false;
            for (int i = 0; i < 400 && !hurt; i++) { Step(g); if (g.Dead || g.Player.Hp < hp0) hurt = true; }
            Assert.IsTrue(hurt, "boss đánh trúng người chơi");
        }

        /* ---------------- B4: hộp quanh xác, rương vàng ---------------- */

        [Test]
        public void HopQuanhXac()
        {
            var g = OnBossMap(); var w = g.Wb; double mm = g.C.Mats[WorldBoss.MANH_MAT_TICH], tvt = g.C.Mats[VanSuc.THIEN_VAN];
            Kill(g);
            // Thưởng hạ boss cho đội ra đòn cuối: 1 Thiên Văn Thạch, 20 Mảnh Mật Tịch (không khóa)
            Assert.AreEqual(tvt + 1, g.C.Mats[VanSuc.THIEN_VAN]); Assert.AreEqual(mm + 20, g.C.Mats[WorldBoss.MANH_MAT_TICH]);
            Assert.AreEqual(51, w.Boxes.Count, "một rương vàng, 50 hộp nhỏ");
            Assert.AreEqual(1, w.Boxes.FindAll(b => b.Big).Count);
            int props = 0; foreach (var o in g.Mobs) if (g.WbIsBox(o)) { props++; Assert.IsTrue(g.IsProp(o), "hộp là quái làm vật"); }
            Assert.AreEqual(51, props, "đủ thân hộp trên map");
            foreach (var b in w.Boxes) Assert.LessOrEqual(Math.Abs(b.X - w.DeadX) + Math.Abs(b.Y - w.DeadY), 2 * (WorldBoss.BOX_N * WorldBoss.BOX_SPREAD) + 3, "trong vùng rải");
            // Hộp không nhận đòn
            var box = g.Mobs.Find(o => g.WbIsBox(o)); double hp = box.Hp; g.Attack(box.Id); Run(g, 1); Assert.AreEqual(hp, box.Hp);
            // Hết 30 phút thì hộp biến mất, ra khỏi khung giờ thì bỏ đợt
            g.C.Epoch = w.BoxEnd; Step(g);
            Assert.IsFalse(g.Mobs.Exists(o => g.WbIsBox(o))); Assert.IsNull(g.Wb);
        }

        [Test]
        public void MoHopNho()
        {
            var g = OnBossMap(); var w = g.Wb; Kill(g);
            var small = w.Boxes.FindAll(b => !b.Big);
            Near(g, small[0].X, small[0].Y, 0.5);
            double xp0 = g.C.Xp, lv0 = g.C.Lvl; var before = new JsMap<double>(); foreach (var kv in g.C.Mats) before[kv.Key] = kv.Value;
            // Túi Quà Võ Lâm (Game.TuiQua.cs): người ra đòn cuối 50 túi, hộp nhỏ 10 túi
            Assert.AreEqual(w.Killer == g.C.Name ? TuiQua.WB_KILL_N : 0, g.TqHave()); double tq0 = g.TqHave();
            Assert.IsNull(g.WbOpenWhy(small[0].ActorId));
            Assert.IsTrue(g.WbOpen(small[0].ActorId));
            Assert.IsTrue(small[0].Taken); Assert.AreEqual(w.Key, g.C.Mats[WorldBoss.K_BOX]);
            Assert.IsTrue(g.C.Lvl > lv0 || g.C.Xp > xp0, "có kinh nghiệm");
            int got = 0; foreach (var kv in g.C.Mats) if (kv.Value > before[kv.Key] && kv.Key != WorldBoss.K_BOX && kv.Key != TuiQua.ID && !kv.Key.StartsWith("tq_") && kv.Key != SuKienThang.HOP && !kv.Key.StartsWith("skt_")) got++;
            Assert.AreEqual(1, got, "một món theo bảng");
            Assert.AreEqual(tq0 + TuiQua.WB_SMALL_N, g.TqHave(), "10 Túi Quà Võ Lâm");
            Step(g); Assert.IsFalse(g.Mobs.Exists(o => o.Id == small[0].ActorId), "hộp đã mở biến mất");
            // Mỗi đợt một hộp
            Near(g, small[1].X, small[1].Y, 0.5);
            StringAssert.Contains("không thể nhận lại", g.WbOpenWhy(small[1].ActorId));
            // Đứng xa, chưa tới cấp 79 thì không mở được
            g.C.Mats[WorldBoss.K_BOX] = 0; Near(g, small[1].X, small[1].Y, 6);
            StringAssert.Contains("Đứng gần", g.WbOpenWhy(small[1].ActorId));
            Near(g, small[1].X, small[1].Y, 0.5); g.C.Lvl = 70;
            StringAssert.Contains("cấp 79", g.WbOpenWhy(small[1].ActorId));
        }

        [Test]
        public void ChuaDanhBossKhongMoDuoc()
        {
            // Người chơi chưa gây sát thương (đồng đội bot hạ hộ cũng vậy) thì không mở hộp
            var g = OnBossMap(); var m = g.WbBody(); m.Hp = 0; Step(g); Step(g);
            Assert.AreEqual("dead", g.Wb.Status); var b = g.Wb.Boxes.Find(x => !x.Big);
            Near(g, b.X, b.Y, 0.5);
            StringAssert.Contains("tham gia tiêu diệt", g.WbOpenWhy(b.ActorId));
        }

        [Test]
        public void RuongVangKenh15Giay()
        {
            var g = OnBossMap(); var w = g.Wb; Kill(g);
            var big = w.Boxes.Find(b => b.Big); Near(g, big.X, big.Y, 0.5);
            double mm = g.C.Mats[WorldBoss.MANH_MAT_TICH], tq0 = g.TqHave();
            Assert.IsTrue(g.WbOpen(big.ActorId)); Assert.AreSame(big, w.Chan);
            Assert.IsTrue(g.Player.Buffs.Exists(b => b.Id == "wb_kenh" && b.Root == true), "bị định thân lúc kênh");
            Run(g, 14); Assert.IsFalse(big.Taken, "chưa đủ 15 giây");
            Run(g, 1.2); Assert.IsTrue(big.Taken); Assert.IsNull(w.Chan);
            Assert.GreaterOrEqual(g.C.Mats[WorldBoss.MANH_MAT_TICH], mm + 40, "40 Mảnh Mật Tịch");
            Assert.AreEqual(tq0 + TuiQua.WB_BIG_N, g.TqHave(), "20 Túi Quà Võ Lâm");
            Assert.AreEqual(Economy.DayOf(g.C.Epoch), g.C.Mats[WorldBoss.K_BIG]);
            Assert.IsFalse(g.Player.Buffs.Exists(b => b.Id == "wb_kenh"));
            // Chết giữa lúc kênh thì hủy (đợt khác cùng ngày đã nhận thì không mở lại được)
            var h = OnBossMap(); Kill(h); var hb = h.Wb.Boxes.Find(b => b.Big); Near(h, hb.X, hb.Y, 0.5);
            Assert.IsTrue(h.WbOpen(hb.ActorId)); Run(h, 3);
            h.Player.State = "dead"; Step(h);
            Assert.IsNull(h.Wb.Chan); Assert.IsFalse(hb.Taken, "chết thì hủy, rương vẫn còn");
        }

        /* ---------------- B5: bảng thưởng, kinh nghiệm, bán món ---------------- */

        [Test]
        public void RutThuongDungTrongSo()
        {
            foreach (var t in new[] { WorldBoss.SMALL, WorldBoss.BIG })
            {
                double sum = WorldBoss.SumW(t); var n = new Dictionary<WbAward, double>();
                for (int i = 0; i < sum; i++) { var a = WorldBoss.Roll(t, (i + 0.5) / sum); n[a] = (n.TryGetValue(a, out var v) ? v : 0) + 1; }
                foreach (var a in t) Assert.AreEqual(a.W, n.TryGetValue(a, out var v) ? v : 0, a.Goods);
            }
        }

        [Test]
        public void QuyDoiKinhNghiem()
        {
            Assert.AreEqual(Js.Round(8000000 / WorldBoss.JX2_NEED_90 * World.XpNeed(90, 0)), WorldBoss.Xp(WorldBoss.JX2_KILL_XP, 90, 0));
            Assert.Less(WorldBoss.Xp(WorldBoss.JX2_SMALL_XP, 90, 0), WorldBoss.Xp(WorldBoss.JX2_KILL_XP, 90, 0));
            Assert.Less(WorldBoss.Xp(WorldBoss.JX2_KILL_XP, 90, 0), WorldBoss.Xp(WorldBoss.JX2_BIG_XP, 90, 0));
            // Một hạ boss chừng 0,93% một cấp, không đủ lên cấp
            Assert.Less(WorldBoss.Xp(WorldBoss.JX2_KILL_XP, 90, 0), World.XpNeed(90, 0) * 0.02);
            // Mốc cấp 90 là dòng cấp 91 của uplevel.txt (kinh nghiệm từ 90 lên 91); cấp 70 tới 99 nhận đúng số JX2 như server, trùng sinh theo
            // cùng phần trăm một cấp (docs/thiet-ke/kinh-nghiem-cap-jx2.md mục 6)
            Assert.AreEqual(MatThatGen.JX2_NEED[90], WorldBoss.JX2_NEED_90);
            foreach (double lv in new double[] { 70, 79, 90, 99 }) Assert.AreEqual(WorldBoss.JX2_KILL_XP, WorldBoss.Xp(WorldBoss.JX2_KILL_XP, lv, 0), "cấp " + lv);
            Assert.AreEqual(Js.Round(WorldBoss.JX2_KILL_XP * World.RebirthXpK(1)), WorldBoss.Xp(WorldBoss.JX2_KILL_XP, 85, 1));
            Assert.AreEqual(Js.Round(8000000 / WorldBoss.JX2_NEED_90 * World.XpNeed(60, 0)), WorldBoss.Xp(WorldBoss.JX2_KILL_XP, 60, 0), "dưới 70 theo mốc cấp 90");
        }

        [Test]
        public void BanMonHang()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
            c.Mats["vay_ky_lan"] = 2; c.Mats[Shops.MatKey("vay_ky_lan", true)] = 1; double money = c.Money;
            Assert.IsNull(g.SellGoodsWhy("vay_ky_lan", 2));
            Assert.IsTrue(g.SellGoods("vay_ky_lan", 2));
            Assert.AreEqual(money + 2 * WorldBoss.SELL["vay_ky_lan"], c.Money);
            Assert.AreEqual(0, c.Mats[Shops.MatKey("vay_ky_lan", true)], "món khóa bán trước"); Assert.AreEqual(1, c.Mats["vay_ky_lan"]);
            Assert.IsNotNull(g.SellGoodsWhy("vay_ky_lan", 2), "không đủ");
            Assert.IsNotNull(g.SellGoodsWhy(Jx2Books.K_TU_CHAN, 1), "món Ngự Các, món có công dụng không bán cho tiệm");
            foreach (var kv in WorldBoss.GOODS) Assert.Greater(WorldBoss.SELL[kv.Key], 0, kv.Key);
        }
    }
}
