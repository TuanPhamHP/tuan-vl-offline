// Kim Xà vòng 1 (docs/thiet-ke/kim-xa.md): bảng món, trị số dòng theo bảng JX2 chia 10, rút dòng không trùng nhóm xung đột, Túi Kim Xà ở
// Ngự Các mở ra món 1 sao, cấp 70 mới mặc, khóa khi mặc, dòng ẩn không cộng chỉ số, không phân giải, không bày sạp, lưu và nạp lại.
using System;
using System.Collections.Generic;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Save;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class KimXaTests
    {
        static Game NewGame(double lvl = 70)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot());
            var g = new Game(c, 1); Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = lvl; g.Refresh(); return g;
        }

        [Test]
        public void BangMonVaTriSo()
        {
            var ps = KimXa.PIECES.Where(p => p.Star == 1).ToList();
            CollectionAssert.AreEquivalent(new[] { "cape", "badge", "foot" }, ps.Select(p => p.Slot));
            CollectionAssert.AreEquivalent(new[] { "Áo Choàng Tạo Bố", "Huy Chương Đồng Chế", "Giày Vải Thô" }, ps.Select(p => p.Name));
            foreach (var p in ps)
            {
                Assert.AreEqual(20, p.PDef); Assert.AreEqual(20, p.MDef); Assert.AreEqual(100, p.Dur); Assert.AreEqual(70, p.Lvl, "cấp 70 như VNG (KX-3)");
                Assert.IsFalse(Items.SLOTS.Contains(p.Slot), "ô Kim Xà nằm ngoài Items.SLOTS để đồ rơi không ra Kim Xà");
                Assert.IsNotNull(Items.SLOT_NAME[p.Slot]);
            }
            // Trị số hiện = (a + (n − 1)·b) / 10, khớp tooltip VNG: Sinh lực 13088 "2500;200" +250, Thân pháp 13082 "50;10" +5
            var hp = KimXa.LineOf("13088"); var a1 = KimXa.Effect(hp, 1); var a2 = KimXa.Effect(hp, 2);
            Assert.AreEqual("hp", a1.K); Assert.AreEqual(250, a1.V); Assert.AreEqual(270, a2.V);
            Assert.AreEqual(5, KimXa.Effect(KimXa.LineOf("13082"), 1).V);
            // Khóa phần trăm ghi dạng phần: Nội lực % 13087 "50;10" là 5%
            var mp = KimXa.Effect(KimXa.LineOf("13087"), 1); Assert.AreEqual("mpP", mp.K); Assert.AreEqual(0.05, mp.V, 1e-9);
            // Dòng game chưa có cơ chế không được rút (KX-5): hao mòn vũ khí, giới hạn trọng lượng
            Assert.IsFalse(KimXa.Live(KimXa.LineOf("13141"))); Assert.IsFalse(KimXa.Live(KimXa.LineOf("13143")));
            Assert.IsNull(KimXa.Effect(KimXa.LineOf("13141"), 1));
            // Điểm tổng lực công kích ngoại công 13112 "50;20" quy sang Sát thương (chủ dự án 25/12/2026): +5 ở cấp 1
            Assert.IsTrue(KimXa.Live(KimXa.LineOf("13112"))); var pa = KimXa.Effect(KimXa.LineOf("13112"), 1); Assert.AreEqual("dmg", pa.K); Assert.AreEqual(5, pa.V);
            // Mỗi nhóm dòng mà món dùng còn dòng để rút
            foreach (var g in new[] { 1, 2, 9 }) Assert.IsTrue(KimXa.LINES.Any(l => l.Group == g && KimXa.Live(l)), "nhóm " + g);
        }

        [Test]
        public void SinhMonHaiDongHienHaiDongAn()
        {
            var seen = new HashSet<string>();
            // Món 1 sao: hai dòng hiện, hai dòng ẩn mở ở cấp dưỡng thành 4 và 8
            for (int s = 0; s < 200; s++)
                foreach (var p in KimXa.PIECES.Where(q => q.Star == 1))
                {
                    var it = KimXa.Make(p, s + 1, new Rng(s * 31 + 7));
                    Assert.AreEqual(p.Slot, it.Slot); Assert.AreEqual(p.Id, it.T); Assert.AreEqual(1, it.Q); Assert.AreEqual(100, it.DurMax);
                    Assert.AreEqual(2, it.Affix.Count, "hai dòng hiện"); Assert.AreEqual(2, it.Hide.Count, "hai dòng ẩn");
                    var conf = it.Affix.Concat(it.Hide).Select(a => KimXa.LineOf(a.J).Conflict).ToList();
                    Assert.AreEqual(conf.Count, conf.Distinct().Count(), "không trùng nhóm xung đột");
                    foreach (var a in it.Affix) seen.Add(a.K);
                    Assert.AreEqual(4, KimXa.UnlockLv(it, 0)); Assert.AreEqual(8, KimXa.UnlockLv(it, 1));
                }
            Assert.IsTrue(seen.Count >= 8, "dòng hiện đủ đa dạng: " + string.Join(",", seen));
            // Cùng seed thì cùng món
            var x = KimXa.Make(KimXa.PIECES[0], 9, new Rng(5)); var y = KimXa.Make(KimXa.PIECES[0], 9, new Rng(5));
            Assert.AreEqual(string.Join(";", x.Affix.Concat(x.Hide).Select(a => a.J + "=" + a.V)), string.Join(";", y.Affix.Concat(y.Hide).Select(a => a.J + "=" + a.V)));
        }

        [Test]
        public void TuiNguCacMoRaMonVaMac()
        {
            var g = NewGame(60); var c = g.C;
            var good = Shops.Good(Shops.Of(Shops.NGU_CAC), KimXa.BAG); Assert.IsNotNull(good, "Ngự Các bán Túi Kim Xà"); Assert.AreEqual(300, good.Price);
            Assert.IsTrue(Shops.Usable(KimXa.BAG));
            c.Mats[Shops.MatKey(KimXa.BAG, true)] = 1;
            int n0 = c.Bag.Count;
            Assert.IsNull(g.UseGoodsWhy(KimXa.BAG)); Assert.IsTrue(g.UseGoods(KimXa.BAG));
            Assert.AreEqual(n0 + 1, c.Bag.Count); var it = c.Bag[c.Bag.Count - 1];
            Assert.IsTrue(KimXa.Is(it)); Assert.AreEqual(true, it.Bind, "túi khóa ra món khóa"); Assert.AreEqual(0, g.GoodsHave(KimXa.BAG, true));
            // Túi ra 1 tới 3 sao (cấp 70 tới 90): cấp 60 chưa mặc được
            var kp = KimXa.Piece(it.T); Assert.LessOrEqual(kp.Star, 3); Assert.AreEqual(KimXa.LvlWhy(kp.Lvl), Chars.EquipWhy(c, it)); g.Equip(it); Assert.IsTrue(c.Bag.Contains(it));
            // Đủ cấp: mặc vào đúng ô, phòng thủ cộng, dòng hiện có tác dụng, dòng ẩn chưa
            c.Lvl = kp.Lvl; g.Refresh();
            var st0 = Chars.CalcStats(c); double pdef0 = g.Player.St.Pdef;
            g.Equip(it); Assert.AreSame(it, c.Equip[it.Slot]); Assert.AreEqual(true, it.Bind);
            Assert.IsTrue(g.Player.St.Pdef > pdef0, "mặc vào tăng ngoại phòng");
            var withHide = Chars.CalcStats(c); var hide = it.Hide; it.Hide = null;
            var noHide = Chars.CalcStats(c); it.Hide = hide;
            Assert.AreEqual(noHide.HpMax, withHide.HpMax, 1e-9, "dòng ẩn chưa mở không cộng chỉ số"); Assert.AreEqual(noHide.Pdef, withHide.Pdef, 1e-9);
            Assert.IsTrue(withHide.Pdef > st0.Pdef);
            // Tháo ra: vẫn khóa, không phân giải, không bày sạp, bán thương nhân vẫn được
            g.Unequip(it.Slot); Assert.IsTrue(c.Bag.Contains(it)); Assert.AreEqual(true, it.Bind);
            Assert.IsFalse(Items.CanDismantle(it)); Assert.IsFalse(g.Dismantle(it)); Assert.IsTrue(c.Bag.Contains(it));
            Assert.IsTrue(g.Sell(it)); Assert.IsFalse(c.Bag.Contains(it));
        }

        [Test]
        public void NhieuSao()
        {
            // 21 bậc mỗi ô: 1, 2, 3 sao, sáu 3 sao ngũ hành, ba 4 sao, ba mỗi bậc 5 tới 7 sao (chủ dự án chốt 26/12/2026)
            Assert.AreEqual(63, KimXa.PIECES.Length);
            foreach (var slot in KimXa.SLOTS) Assert.AreEqual(21, KimXa.PIECES.Count(p => p.Slot == slot), slot);
            var stars = KimXa.PIECES.GroupBy(p => p.Star).ToDictionary(x => x.Key, x => x.Count());
            CollectionAssert.AreEquivalent(new double[] { 1, 2, 3, 4, 5, 6, 7 }, stars.Keys.ToArray());
            Assert.AreEqual(3, stars[1]); Assert.AreEqual(3, stars[2]); Assert.AreEqual(21, stars[3]); Assert.AreEqual(9, stars[4]);
            Assert.AreEqual("Áo Choàng Cẩm Đoạn", KimXa.Piece("152_2").Name); Assert.AreEqual(25, KimXa.Piece("152_2").PDef); Assert.AreEqual(80, KimXa.Piece("152_2").Lvl);
            Assert.AreEqual(590, KimXa.Piece("153_35").Lvl); Assert.AreEqual(7, KimXa.Piece("153_35").Star);
            // Mọi món sinh được, dòng hiện theo bảng phát triển, dòng ẩn theo bảng mở khóa (cấp mở tăng dần), không trùng nhóm xung đột
            foreach (var p in KimXa.PIECES)
            {
                var it = KimXa.Make(p, 1, new Rng(7)); Assert.IsTrue(KimXa.GROW.ContainsKey(p.Grow) && KimXa.UNLOCK.ContainsKey(p.Unlock), p.Id);
                Assert.Greater(it.Affix.Count, 0, p.Id); Assert.LessOrEqual(it.Affix.Count, KimXa.GROW[p.Grow].Length, p.Id); Assert.LessOrEqual(it.Hide.Count, KimXa.UNLOCK[p.Unlock].Length, p.Id);
                for (int i = 1; i < KimXa.UNLOCK[p.Unlock].Length; i++) Assert.GreaterOrEqual(KimXa.UnlockLv(it, i), KimXa.UnlockLv(it, i - 1), p.Id);
                var conf = it.Affix.Concat(it.Hide).Select(a => KimXa.LineOf(a.J).Conflict).ToList(); Assert.AreEqual(conf.Count, conf.Distinct().Count(), p.Id);
                Assert.IsNotNull(Jx2Items.Get(p.Id), p.Id + ": mẫu trong items.tsv");
            }
            // Cấp yêu cầu 590: trùng sinh 5 cấp 90
            var g = NewGame(125); var c = g.C; var hc = KimXa.Make(KimXa.Piece("153_35"), c.NextId++, new Rng(3));
            c.Rebirth = 4; Assert.AreEqual("Cần trùng sinh 5 cấp 90.", Chars.EquipWhy(c, hc));
            c.Rebirth = 5; c.Lvl = 90; Assert.IsNull(Chars.EquipWhy(c, hc));
            // Túi Kim Xà theo tỉ lệ rương JX2: 1, 2, 3 sao mỗi bậc khoảng 30%, 3 sao ngũ hành hiếm
            var g2 = NewGame(90); var c2 = g2.C; var cnt = new Dictionary<string, int>();
            for (int i = 0; i < 600; i++)
            {
                c2.Mats[Shops.MatKey(KimXa.BAG, true)] = 1; Assert.IsTrue(g2.UseGoods(KimXa.BAG)); var it = c2.Bag[c2.Bag.Count - 1]; c2.Bag.Remove(it);
                string par = it.T.Split('_')[1]; string k = par == "1" || par == "2" || par == "3" ? par : "nh"; cnt[k] = cnt.TryGetValue(k, out var v) ? v + 1 : 1;
                c2.Clock += 1.234;
            }
            foreach (var k in new[] { "1", "2", "3" }) Assert.IsTrue(cnt.TryGetValue(k, out var v) && v > 120 && v < 240, k + ": " + (cnt.TryGetValue(k, out var v2) ? v2 : 0));
            Assert.IsTrue(cnt.TryGetValue("nh", out var nh) && nh > 20 && nh < 110, "3 sao ngũ hành: " + nh);
            // Bảng thưởng phó bản trỏ tới Kim Xà nhiều sao: áo choàng Địa Huyền Cung, huy chương Lương Sơn, giày Vạn Kiếm Trũng
            Assert.IsTrue(DiaHuyenCungCardsGen.TABLES.Values.SelectMany(t => t).Any(x => x.Kx == "152_2"));
            Assert.IsTrue(LuongSonCardsGen.TABLES.Values.SelectMany(t => t).Any(x => x.Kx == "153_35"));
            Assert.IsTrue(VanKiemTrungCards.FREE.Concat(VanKiemTrungCards.PAID).Any(x => x.Kx == "154_26"));
            // Mảnh Huy Chương Kim Xà cấp 6: 1.000 mảnh ghép một huy chương 6 sao
            c2.Mats[Shops.MatKey(MonPhoBan.MANH_HC6, true)] = 999; Assert.IsNotNull(g2.GhepManhWhy(MonPhoBan.MANH_HC6));
            c2.Mats[Shops.MatKey(MonPhoBan.MANH_HC6, true)] = 1000; Assert.IsTrue(g2.UseGoods(MonPhoBan.MANH_HC6));
            var hc6 = c2.Bag[c2.Bag.Count - 1]; Assert.AreEqual(6, KimXa.Piece(hc6.T).Star); Assert.AreEqual(true, hc6.Bind);
        }

        [Test]
        public void DuongThanh()
        {
            // Ngũ Hành Tôn Giả ở Thành Đô; 1 sao 8 cấp, kinh nghiệm từng cấp 200, 600, 1.000, 1.200, 1.800, 2.400, 2.800 (equip_feed_exp)
            var n = World.Npc(Game.KX_NPC); Assert.IsNotNull(n); Assert.AreEqual("jx300", n.Map); Assert.AreEqual("Ngũ Hành Tôn Giả", n.Name);
            var p1 = KimXa.Piece("152_1"); Assert.AreEqual(8, KimXa.MaxLv(p1)); Assert.AreEqual(200, KimXa.NeedExp(p1, 1)); Assert.AreEqual(2800, KimXa.NeedExp(p1, 7));
            Assert.AreEqual(200, KimXa.FoodExp(VanKiemTrungCards.TT1)); Assert.AreEqual(400, KimXa.FoodExp(VanSuc.THIET_TINH_2)); Assert.AreEqual(1000, KimXa.FoodExp(VanKiemTrungCards.TT3));
            var g = NewGame(); var c = g.C; g.Enter(n.Map, new Pt(n.X + 1, n.Y)); g.Player.X = g.Player.Px = n.X + 1; g.Player.Y = g.Player.Py = n.Y;
            var it = KimXa.Make(p1, c.NextId++, new Rng(4)); c.Bag.Add(it); g.Equip(it); Assert.AreSame(it, c.Equip[it.Slot]);
            double hp0 = Chars.CalcStats(c).HpMax; var v0 = it.Affix.Select(a => a.V).ToArray();
            // Không có Thiết Tinh, không đủ tiền
            StringAssert.Contains("Không đủ", g.KxFeedWhy(it, VanKiemTrungCards.TT1, null));
            c.Mats[Shops.MatKey(VanKiemTrungCards.TT3, true)] = 10; c.Money = 0; StringAssert.Contains("phí", g.KxFeedWhy(it, VanKiemTrungCards.TT3, null));
            // 1.000 kinh nghiệm: lên cấp 3 (200 + 600), dư 200; phí 1.000 × 0,25 đồng JX2
            c.Money = TrangBiBo.Money(100); double m0 = c.Money;
            Assert.AreEqual(2, g.KxFeed(it, VanKiemTrungCards.TT3, null)); Assert.AreEqual(3, KimXa.FeedLv(it)); Assert.AreEqual(200, it.Fx ?? 0, 1e-9);
            Assert.AreEqual(m0 - TrangBiBo.Money(1000 * 0.25 / 10000), c.Money, 1e-6); Assert.AreEqual(9, g.GoodsHave(VanKiemTrungCards.TT3, true), 1e-9);
            Assert.IsFalse(KimXa.Unlocked(it, 0), "dòng ẩn 1 mở ở cấp 4");
            // Thêm 9 viên: tối đa cấp 8, dòng ẩn mở và cộng chỉ số, dòng hiện tính lại theo cấp
            Assert.Greater(g.KxFeed(it, VanKiemTrungCards.TT3, null, 9), 0); Assert.AreEqual(8, KimXa.FeedLv(it)); Assert.IsTrue(KimXa.Unlocked(it, 0) && KimXa.Unlocked(it, 1));
            StringAssert.Contains("tối đa", g.KxFeedWhy(it, VanKiemTrungCards.TT3, null));
            var noHide = it.Hide; it.Hide = null; var st0 = Chars.CalcStats(c); it.Hide = noHide; var st1 = Chars.CalcStats(c);
            Assert.IsTrue(st1.Pot.Sum() + st1.HpMax + st1.Pdef + st1.Mdef + st1.Patk + st1.Matk > st0.Pot.Sum() + st0.HpMax + st0.Pdef + st0.Mdef + st0.Patk + st0.Matk || it.Hide.All(a => a.V == 0), "dòng ẩn đã mở cộng chỉ số");
            Assert.IsTrue(it.Affix.Select(a => a.V).Zip(v0, (x, y) => x >= y).All(b => b), "dòng hiện không giảm khi lên cấp");
            // Món Kim Xà khác làm thức ăn: kinh nghiệm theo cấp dưỡng thành của nó, món bị dùng mất
            var it2 = KimXa.Make(KimXa.Piece("153_1"), c.NextId++, new Rng(5)); c.Bag.Add(it2); var food = KimXa.Make(KimXa.Piece("154_1"), c.NextId++, new Rng(6)); c.Bag.Add(food);
            Assert.AreEqual(300, KimXa.ItemFoodExp(food)); Assert.AreEqual(1, g.KxFeed(it2, null, food)); Assert.IsFalse(c.Bag.Contains(food)); Assert.AreEqual(100, it2.Fx ?? 0, 1e-9);
            // Lưu, nạp lại giữ cấp dưỡng thành
            var d = SaveFile.Parse(SaveFile.Serialize(c), c.Epoch); Assert.AreEqual(8, d.Equip[it.Slot].Fl ?? 0, 1e-9);
        }

        [Test]
        public void TuiThuongRaMonChuaKhoaVaTuiDay()
        {
            var g = NewGame(); var c = g.C;
            c.Mats[Shops.MatKey(KimXa.BAG, false)] = 2;
            Assert.IsTrue(g.UseGoods(KimXa.BAG)); var it = c.Bag[c.Bag.Count - 1];
            Assert.IsTrue(KimXa.Is(it)); Assert.IsNull(it.Bind, "túi thường ra món chưa khóa");
            g.Equip(it); Assert.AreEqual(true, it.Bind, "khóa khi mặc");
            // Túi đầy thì không mở
            while (!Chars.BagFull(c)) c.Bag.Add(Items.MakeItem(new Rng(c.Bag.Count), c.NextId++, c.Sect, 10, 0, "helm"));
            StringAssert.Contains("Hành trang đã đầy", g.UseGoodsWhy(KimXa.BAG)); Assert.IsFalse(g.UseGoods(KimXa.BAG));
            Assert.AreEqual(1, g.GoodsHave(KimXa.BAG, false), "không mở thì không mất túi");
        }

        [Test]
        public void TiemNangTuDoVaoStatsPot()
        {
            // Bảng Nhân vật hiện phần tiềm năng cộng thêm từ đồ bằng Stats.Pot trừ điểm tự phân (chủ dự án báo mặc đồ không thấy tăng)
            var g = NewGame(); var c = g.C; int i = System.Array.IndexOf(Attrs.ATTR_IDS, "coluc");
            // Đồ thử của TestBoost có thể đã cộng Sức Mạnh: tiềm năng cuối không nhỏ hơn điểm tự phân
            double before = Chars.CalcStats(c).Pot[i];
            Assert.IsTrue(before >= c.Attr["coluc"], "tiềm năng cuối gồm điểm tự phân");
            var it = KimXa.Make(KimXa.PIECES[0], c.NextId++, new Rng(1)); it.Affix = new List<Affix> { new Affix { K = "coluc", V = 10 } }; it.Hide = new List<Affix> { new Affix { K = "coluc", V = 99 } };
            c.Bag.Add(it); g.Equip(it);
            Assert.AreEqual(before + 10, Chars.CalcStats(c).Pot[i], 1e-9, "dòng hiện cộng vào tiềm năng, dòng ẩn chưa mở thì không");
            Assert.AreEqual(before + 10, g.Player.St.Pot[i], 1e-9);
        }

        [Test]
        public void LuuVaNapLai()
        {
            var g = NewGame(); var c = g.C;
            var it = KimXa.Make(KimXa.Piece("153_1"), c.NextId++, new Rng(11)); c.Bag.Add(it); g.Equip(it);
            var js = SaveFile.Serialize(c); var d = SaveFile.Parse(js, c.Epoch);
            var p = d?.Equip[it.Slot]; Assert.IsNotNull(p, "nạp lại mất món Kim Xà");
            Assert.AreEqual(it.T, p.T); Assert.AreEqual(true, p.Bind); Assert.AreEqual(20, p.PDef);
            Assert.AreEqual(string.Join(";", it.Affix.Select(a => a.J + "=" + a.V)), string.Join(";", p.Affix.Select(a => a.J + "=" + a.V)));
            Assert.AreEqual(string.Join(";", it.Hide.Select(a => a.J + "=" + a.V)), string.Join(";", p.Hide.Select(a => a.J + "=" + a.V)));
            Assert.AreEqual(js, SaveFile.Serialize(d), "ghi lại lần hai khác lần đầu");
            Assert.AreEqual(Chars.CalcStats(c).Pdef, Chars.CalcStats(d).Pdef, 1e-9);
        }

        static double Have(Game g, string id) => g.GoodsHave(id, true) + g.GoodsHave(id, false);

        /// <summary>Vòng 3: tinh luyện (rút lại dòng ẩn, xem rồi giữ hay hủy), mở khoáng, ghép bằng Băng Tinh Thạch, đổi Bí Ngân bằng Huân chương</summary>
        [Test]
        public void TinhLuyenMoKhoangBangTinh()
        {
            // Mỗi món có tinh luyện; 1 sao Luyện Lô Thiết cấp 1 cộng 20.000 đồng, 7 sao cấp 7 cộng 100.000 (equip_evolution); phí dưỡng thành bản tệp rời
            foreach (var p in KimXa.PIECES) Assert.IsNotNull(KimXa.Refine(p), p.Id);
            Assert.AreEqual(MonPhoBan.Llt(1), KimXa.Refine(KimXa.Piece("152_1")).Mat); Assert.AreEqual(20000, KimXa.Refine(KimXa.Piece("152_1")).Money);
            Assert.AreEqual(MonPhoBan.Llt(7), KimXa.Refine(KimXa.Piece("154_37")).Mat); Assert.AreEqual(100000, KimXa.Refine(KimXa.Piece("154_37")).Money);
            Assert.AreEqual(0.86, KimXa.FEED_FEE[6], 1e-9); Assert.AreEqual(1.32, KimXa.FEED_FEE[7], 1e-9);
            var n = World.Npc(Game.KX_NPC); var g = NewGame(); var c = g.C;
            var it = KimXa.Make(KimXa.Piece("152_3"), c.NextId++, new Rng(9)); c.Bag.Add(it); Assert.Greater(it.Hide.Count, 0);
            c.Money = TrangBiBo.Money(100);
            StringAssert.Contains("Ngũ Hành Tôn Giả", g.KxRefineWhy(it));
            g.Enter(n.Map, new Pt(n.X + 1, n.Y)); g.Player.X = g.Player.Px = n.X + 1; g.Player.Y = g.Player.Py = n.Y;
            StringAssert.Contains("Luyện Lô Thiết cấp 3", g.KxRefineWhy(it));
            c.Mats[Shops.MatKey(MonPhoBan.Llt(3), true)] = 3; double m0 = c.Money;
            // Hủy bỏ: giữ dòng cũ, vật liệu và phí vẫn mất
            var old = it.Hide.Select(a => a.J).ToArray();
            Assert.IsTrue(g.KxRefine(it), g.KxRefineWhy(it)); Assert.AreSame(it, g.KxPendItem); Assert.AreEqual(old.Length, g.KxPendHide.Count);
            StringAssert.Contains("Thu hoạch", g.KxRefineWhy(it));
            Assert.AreEqual(2, Have(g, MonPhoBan.Llt(3)), 1e-9); Assert.AreEqual(m0 - TrangBiBo.Money(6), c.Money, 1e-6);
            Assert.IsTrue(g.KxRefineTake(false)); CollectionAssert.AreEqual(old, it.Hide.Select(a => a.J).ToArray()); Assert.IsNull(g.KxPendItem);
            // Thu hoạch: món nhận đúng dòng vừa rút; nhóm xung đột của dòng hiện không ra lại ở dòng ẩn
            Assert.IsTrue(g.KxRefine(it)); var pend = g.KxPendHide; Assert.IsTrue(g.KxRefineTake(true)); Assert.AreSame(pend, it.Hide);
            var cf = new HashSet<int>(it.Affix.Select(a => KimXa.LineOf(a.J).Conflict));
            foreach (var a in it.Hide) Assert.IsFalse(cf.Contains(KimXa.LineOf(a.J).Conflict), a.J);

            // Mở khoáng: cần Bí Ngân Chùy; ra một viên Luyện Lô Thiết cấp 1 tới 4 không khóa; tỉ lệ 50, 30, 15, 5
            Assert.AreEqual(MonPhoBan.Llt(1), KimXa.OreRoll(1, 0)); Assert.AreEqual(MonPhoBan.Llt(2), KimXa.OreRoll(1, 0.5));
            Assert.AreEqual(MonPhoBan.Llt(3), KimXa.OreRoll(1, 0.8)); Assert.AreEqual(MonPhoBan.Llt(4), KimXa.OreRoll(1, 0.96)); Assert.AreEqual(MonPhoBan.Ttt(1), KimXa.OreRoll(0, 0.1));
            c.Mats[Shops.MatKey(MonPhoBan.KHOANG_LLT, false)] = 1; StringAssert.Contains("Bí Ngân Chùy", g.UseGoodsWhy(MonPhoBan.KHOANG_LLT));
            c.Mats[Shops.MatKey(MonPhoBan.BI_NGAN_CHUY, true)] = 1; double free0 = 0; for (int k = 1; k <= 4; k++) free0 += g.GoodsHave(MonPhoBan.Llt(k), false);
            Assert.IsTrue(g.UseGoods(MonPhoBan.KHOANG_LLT)); double free1 = 0; for (int k = 1; k <= 4; k++) free1 += g.GoodsHave(MonPhoBan.Llt(k), false);
            Assert.AreEqual(free0 + 1, free1, 1e-9); Assert.AreEqual(0, Have(g, MonPhoBan.KHOANG_LLT), 1e-9); Assert.AreEqual(0, Have(g, MonPhoBan.BI_NGAN_CHUY), 1e-9);
            // Đá, Băng Tinh Thạch dùng ở Ngũ Hành Tôn Giả; Tẩy Tâm Thạch: trùng luyện tạm đóng như server
            c.Mats[Shops.MatKey(MonPhoBan.Llt(2), false)] = 1; StringAssert.Contains("Ngũ Hành Tôn Giả", g.UseGoodsWhy(MonPhoBan.Llt(2))); c.Mats[Shops.MatKey(MonPhoBan.Ttt(1), false)] = 1;
            StringAssert.Contains("tạm đóng", g.UseGoodsWhy(MonPhoBan.Ttt(1)));

            // Băng Tinh Thạch: 4 Luyện Lô Thiết cấp 1 cộng 2 viên ra 1 cấp 2 (khóa); ghép nhiều lần một lượt
            foreach (var k in new[] { MonPhoBan.Llt(1), MonPhoBan.Llt(2) }) { c.Mats[Shops.MatKey(k, true)] = 0; c.Mats[Shops.MatKey(k, false)] = 0; }
            c.Mats[Shops.MatKey(MonPhoBan.Llt(1), false)] = 9; c.Mats[Shops.MatKey(MonPhoBan.BANG_TINH, true)] = 5;
            int li = Array.FindIndex(KimXa.COMBINE, r => r.Out == MonPhoBan.Llt(2)); Assert.AreEqual(2, g.KxCombineMax(li), 1e-9);
            StringAssert.Contains("Cần 12 Luyện Lô Thiết cấp 1", g.KxCombineWhy(li, 3));
            Assert.IsTrue(g.KxCombine(li, 2)); Assert.AreEqual(2, g.GoodsHave(MonPhoBan.Llt(2), true), 1e-9);
            Assert.AreEqual(1, Have(g, MonPhoBan.Llt(1)), 1e-9); Assert.AreEqual(1, Have(g, MonPhoBan.BANG_TINH), 1e-9);

            // Bí Ngân Toản đổi 4 Huân chương anh hùng, món không khóa
            c.Mats[Shops.MatKey(VanSuc.HUAN_CHUONG, false)] = 7;
            Assert.IsTrue(g.KxTool(MonPhoBan.BI_NGAN_TOAN)); Assert.AreEqual(3, Have(g, VanSuc.HUAN_CHUONG), 1e-9); Assert.AreEqual(1, g.GoodsHave(MonPhoBan.BI_NGAN_TOAN, false), 1e-9);
            StringAssert.Contains("Huân chương", g.KxToolWhy(MonPhoBan.BI_NGAN_TOAN));
            // Ngự Các bán Bí Ngân, Luyện Lô Thiết cấp 3, Băng Tinh Thạch theo giá xu VNG
            Assert.AreEqual(240, Shops.LsTOf(MonPhoBan.BI_NGAN_TOAN)); Assert.AreEqual(3600, Shops.LsTOf(MonPhoBan.Llt(3))); Assert.AreEqual(180, Shops.LsTOf(MonPhoBan.BANG_TINH));
        }

        /// <summary>Vòng 4: cường hóa Kim Xà ở Thợ rèn Lưu theo bảng cape_enhance (tối đa +15), thất bại về +0 hay về +7, +10 khi đã định hồn</summary>
        [Test]
        public void CuongHoa()
        {
            // Bảng: 15 cấp, phòng cộng dồn 83 như Items.PlusSum, vật liệu theo ba khúc, phí NeedFee × (cấp + 1)
            Assert.AreEqual(15, KimXa.EnhMax); Assert.AreEqual(83, KimXa.ENH.Sum(r => r.Def), 1e-9); Assert.AreEqual(Items.PlusSum(15, false), KimXa.ENH.Sum(r => r.Def), 1e-9);
            Assert.AreEqual(MonPhoBan.MANH_TT, KimXa.ENH[3].Mat); Assert.AreEqual(WeaponKf.THIEN_THACH, KimXa.ENH[4].Mat); Assert.AreEqual(TrangBiBoCt.TTTT, KimXa.ENH[14].Mat);
            Assert.AreEqual(1, KimXa.ENH[14].Odd); Assert.AreEqual(80, KimXa.EnhFee(0), 1e-9); Assert.AreEqual(1500, KimXa.EnhFee(14), 1e-9);
            // Thất bại: về +0; định hồn +7 giữ +7 khi từ +7; định hồn +10 giữ +10 khi từ +10
            var t = new Item { Plus = 9 }; Assert.AreEqual(0, KimXa.EnhFailTo(t, 9));
            t.Dh = KimXa.DH7; Assert.AreEqual(7, KimXa.EnhFailTo(t, 9)); Assert.AreEqual(0, KimXa.EnhFailTo(t, 6));
            t.Dh = KimXa.DH10; Assert.AreEqual(0, KimXa.EnhFailTo(t, 9)); Assert.AreEqual(10, KimXa.EnhFailTo(t, 12));
            t.Dh = KimXa.DH7 + KimXa.DH10; Assert.AreEqual(7, KimXa.EnhFailTo(t, 9)); Assert.AreEqual(10, KimXa.EnhFailTo(t, 14));

            var g = NewGame(); var c = g.C; var it = KimXa.Make(KimXa.Piece("152_1"), c.NextId++, new Rng(3)); c.Bag.Add(it);
            StringAssert.Contains("Thợ rèn Lưu", g.KxEnhWhy(it));
            var n = World.Npc(Game.SMITH_LUU); g.Enter(n.Map, new Pt(n.X + 1, n.Y)); g.Player.X = g.Player.Px = n.X + 1; g.Player.Y = g.Player.Py = n.Y;
            StringAssert.Contains("Mảnh Thiên thạch", g.KxEnhWhy(it));
            // Hộp Mảnh Thiên Thạch (Nhỏ) ra 10 mảnh; +1 chắc chắn thành công, trừ một mảnh và phí
            c.Mats[Shops.MatKey(MonPhoBan.HOP_MANH_TT, true)] = 1; Assert.IsTrue(g.UseGoods(MonPhoBan.HOP_MANH_TT)); Assert.AreEqual(10, Have(g, MonPhoBan.MANH_TT), 1e-9);
            c.Money = TrangBiBo.Money(1000); double m0 = c.Money, d0 = Items.Jx2Of(it).PDef;
            Assert.AreEqual("ok", g.KxEnhance(it)); Assert.AreEqual(1, it.Plus); Assert.AreEqual(9, Have(g, MonPhoBan.MANH_TT), 1e-9);
            Assert.AreEqual(m0 - TrangBiBo.Money(80 / 10000.0), c.Money, 1e-6); Assert.AreEqual(d0 + 2, Items.Jx2Of(it).PDef, 1e-9);
            // Định hồn +10 rồi thử +14 lên +15 tới khi có kết quả: chỉ ra +15 hay về +10, không mất món
            StringAssert.Contains("Đại Định Hồn", g.KxSoulWhy(it, true));
            c.Mats[Shops.MatKey(MonPhoBan.DAI_DINH_HON, false)] = 1; c.Mats[Shops.MatKey(TrangBiBoCt.DINH_HON, false)] = 1;
            Assert.IsTrue(g.KxSoul(it, true)); Assert.IsTrue(KimXa.HasDh(it, KimXa.DH10)); StringAssert.Contains("đã định hồn", g.KxSoulWhy(it, true));
            Assert.IsTrue(g.KxSoul(it, false)); Assert.IsTrue(KimXa.HasDh(it, KimXa.DH7) && KimXa.HasDh(it, KimXa.DH10));
            it.Plus = 14; c.Mats[Shops.MatKey(TrangBiBoCt.TTTT, false)] = 500;
            for (int i = 0; i < 500 && it.Plus == 14; i++) g.KxEnhance(it);
            Assert.IsTrue(it.Plus == 10 || it.Plus == 15, "+" + it.Plus); Assert.IsTrue(c.Bag.Contains(it));
            it.Plus = 15; StringAssert.Contains("+15", g.KxEnhWhy(it));
            // Lưu, nạp lại giữ cấp cường hóa và cờ định hồn
            var d = SaveFile.Parse(SaveFile.Serialize(c), c.Epoch); var it2 = d.Bag.First(x => x.Id == it.Id);
            Assert.AreEqual(15, it2.Plus); Assert.AreEqual(KimXa.DH7 + KimXa.DH10, it2.Dh ?? 0, 1e-9);
            // Ngự Các: Bao mảnh Thiên Thạch 1.000 xu, Đại Định Hồn 5.000 xu
            Assert.AreEqual(2000, Shops.LsTOf(MonPhoBan.BAO_MANH_TT)); Assert.AreEqual(10000, Shops.LsTOf(MonPhoBan.DAI_DINH_HON));
        }
    }
}
