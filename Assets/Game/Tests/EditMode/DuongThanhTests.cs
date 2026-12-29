// Trang bị dưỡng thành ngoài Kim Xà (docs/thiet-ke/duong-thanh.md, 29/12/2026): Thiên Hạ Vô Song, Linh Đồ, Hào Hiệp, Ẩm Huyết… sinh ra có dòng hiện
// theo bảng phát triển, dòng ẩn theo bảng mở khóa, cấp dưỡng thành theo bảng kinh nghiệm; nuôi, tinh luyện ở Ngũ Hành Tôn Giả; chỉ số vào CalcStats;
// món cũ trong save chưa có dòng được rút bù đúng một lần khi nạp.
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
    public class DuongThanhTests
    {
        [SetUp] public void Nap() { if (!Jx2Items.LoadDefault()) Assert.Ignore("chưa có Jx2Data/items.tsv (chạy Tools/Jx2Gen/gen_items.py)"); }

        static Game NewGame(double lvl = 90)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot());
            var g = new Game(c, 1); Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = lvl; c.Gender = "nam"; g.Refresh(); return g;
        }
        static Item Of(string tpl, double id) { var t = Jx2Items.Get(tpl); Assert.IsNotNull(t, tpl + ": mẫu trong items.tsv"); return Items.FromTpl(t, id, "vodang"); }
        static string Snap(Item it) => string.Join(";", it.Affix.Select(a => a.J + "=" + a.K + ":" + a.V)) + "|" + string.Join(";", (it.Hide ?? new List<Affix>()).Select(a => a.J + "=" + a.K + ":" + a.V));
        /// <summary>Dòng a thuộc nhóm g (mã dòng có trong nhóm của bảng equip_feed_attr_group)</summary>
        static bool InGroup(Affix a, int g) => KimXa.LINES.Any(l => l.Group == g && l.Id == a.J);
        /// <summary>
        /// Nhóm xung đột của các dòng trên món: dòng hiện tra trong nhóm của bảng phát triển, dòng ẩn trong nhóm của bảng mở khóa (cùng mã dòng có thể
        /// nằm ở cả hai với nhóm xung đột khác nhau, như Ngoại công % của vũ khí Hào Hiệp, nên server cho ra hai lần)
        /// </summary>
        static List<int> Confs(KxPiece p, Item it)
        {
            var gs = KimXa.GROW[p.Grow].Select(x => x.Group).ToList(); var us = KimXa.UNLOCK.TryGetValue(p.Unlock, out var u) ? u.Select(x => x.Group).ToList() : new List<int>();
            return it.Affix.Select(a => KimXa.LINES.First(l => l.Id == a.J && gs.Contains(l.Group)).Conflict)
                .Concat(it.Hide.Select(a => KimXa.LINES.First(l => l.Id == a.J && us.Contains(l.Group)).Conflict)).ToList();
        }

        [Test]
        public void ThienHaVoSongGiap()
        {
            // Bảng món: grow 13 (nhóm 25, 27, 28, GrowStep 0), unlock 16 (cấp 10 mở nhóm 29), exp 9 (Nguyên Soái Trang, 10 cấp); tinh luyện bằng
            // Luyện Lô Thiết cấp 3 cộng 60.000 đồng JX2 (equip_evolution 125)
            var p = KimXa.Dt("100_30207"); Assert.IsNotNull(p); Assert.IsTrue(KimXa.IsOther(p)); Assert.IsNull(KimXa.Piece("100_30207"), "không phải Kim Xà");
            Assert.AreEqual(13, p.Grow); Assert.AreEqual(16, p.Unlock); Assert.AreEqual(9, p.Exp); Assert.AreEqual("armor", p.Slot);
            CollectionAssert.AreEqual(new[] { 25, 27, 28 }, KimXa.GROW[13].Select(x => x.Group).ToArray());
            Assert.AreEqual(10, KimXa.MaxLv(p)); Assert.AreEqual(1800, KimXa.NeedExp(p, 1));
            Assert.AreEqual(MonPhoBan.Llt(3), KimXa.Refine(p).Mat); Assert.AreEqual(60000, KimXa.Refine(p).Money);
            for (int s = 0; s < 60; s++)
            {
                var it = Of("100_30207", 1000 + s * 37);
                Assert.AreEqual(3, it.Affix.Count, "ba dòng hiện");
                Assert.IsTrue(InGroup(it.Affix[0], 25) && InGroup(it.Affix[1], 27) && InGroup(it.Affix[2], 28), Snap(it));
                // Nhóm 27 chỉ có Sinh mệnh % cấp dòng 2: (250 + 50) / 10 = 30%
                Assert.AreEqual("hpP", it.Affix[1].K); Assert.AreEqual(0.3, it.Affix[1].V, 1e-9);
                Assert.AreEqual(1, it.Hide.Count, "một dòng ẩn"); Assert.IsTrue(InGroup(it.Hide[0], 29), Snap(it));
                Assert.AreEqual(10, KimXa.UnlockLv(it, 0)); Assert.IsFalse(KimXa.Unlocked(it, 0), "cấp 1 chưa mở");
                it.Fl = 10; Assert.IsTrue(KimXa.Unlocked(it, 0), "cấp 10 mở");
                var conf = Confs(p, it); Assert.AreEqual(conf.Count, conf.Distinct().Count(), "không trùng nhóm xung đột");
            }
            // Cùng id món thì cùng dòng (RNG riêng theo id, không đụng chuỗi ngẫu nhiên chiến đấu)
            Assert.AreEqual(Snap(Of("100_30207", 77)), Snap(Of("100_30207", 77)));
            // Món dưỡng thành không có khoảng gieo của dòng ngẫu nhiên JX2 trên thẻ
            Assert.IsTrue(Jx2Attrs.RangeTexts(Of("100_30207", 78)).All(x => x == null));
        }

        [Test]
        public void CacHoMonCoDong()
        {
            // Linh Đồ (áo, vũ khí), Hào Hiệp (vũ khí, trang sức Giới-Vô Hạ), Ẩm Huyết: dòng hiện theo bảng, bảng "Không kinh nghiệm" nên dừng ở cấp 1
            // và dòng ẩn mở ở cấp 1 có tác dụng ngay, dòng ẩn cấp 6, 10 chưa mở
            foreach (var id in new[] { "100_30235", "2_30211", "2_30728", "102_31128", "102_31272", "102_31414" })
            {
                var p = KimXa.Dt(id); Assert.IsNotNull(p, id); Assert.AreEqual(1, KimXa.MaxLv(p), id);
                var it = Of(id, 5000 + id.Length);
                Assert.Greater(it.Affix.Count, 0, id + ": có dòng hiện"); Assert.IsNotNull(it.Hide, id);
                Assert.IsTrue(it.Affix.All(a => KimXa.GROW[p.Grow].Any(g => InGroup(a, g.Group))), id);
                for (int i = 0; i < it.Hide.Count; i++) Assert.AreEqual(KimXa.UnlockLv(it, i) <= 1, KimXa.Unlocked(it, i), id + " dòng ẩn " + i);
            }
            Assert.AreEqual(3, Of("2_30728", 9).Affix.Count, "vũ khí Hào Hiệp ba dòng hiện (grow 44)");
            // Mọi món dưỡng thành có trong game: có ít nhất một dòng, không quá số dòng của bảng, không trùng nhóm xung đột, không có dòng ngẫu nhiên JX2
            Assert.AreEqual(81, KimXa.DUONG_THANH.Length);
            foreach (var p in KimXa.DUONG_THANH)
            {
                var t = Jx2Items.Get(p.Id); Assert.IsNotNull(t, p.Id); Assert.AreEqual(t.Slot, p.Slot, p.Id);
                var it = Items.FromTpl(t, 7000, "vodang");
                Assert.Greater(it.Affix.Count, 0, p.Id); Assert.LessOrEqual(it.Affix.Count, KimXa.GROW[p.Grow].Length, p.Id);
                Assert.LessOrEqual(it.Hide.Count, KimXa.UNLOCK.TryGetValue(p.Unlock, out var us) ? us.Length : 0, p.Id);
                Assert.IsTrue(it.Affix.Concat(it.Hide).All(a => a.J != null && KimXa.LineOf(p, a.J) != null), p.Id);
                var conf = Confs(p, it); Assert.AreEqual(conf.Count, conf.Distinct().Count(), p.Id);
                Assert.IsFalse(Items.JxGear(it), p.Id + ": dòng dưỡng thành không bị dọn như dòng ngẫu nhiên");
            }
            // Cấp dòng ghi khoảng "1;5" (Nhẫn Hào Hiệp (Phế), nhóm 77): cấp rút nằm trong khoảng
            var phe = Of("102_31124", 11);
            Assert.IsTrue(KimXa.LINES.Any(l => l.Group == 77 && l.LvHi > l.Lv), "nhóm 77 có cấp dòng dạng khoảng");
            foreach (var a in phe.Affix.Concat(phe.Hide)) Assert.IsTrue(KimXa.LINES.Any(l => l.Group == 77 && l.Id == a.J && a.L >= l.Lv && a.L <= l.LvHi), a.J + " cấp " + a.L);
        }

        [Test]
        public void ChiSoVaoCalcStats()
        {
            var g = NewGame(); var c = g.C;
            var it = Of("100_30207", c.NextId++); Assert.IsNull(Chars.InactiveWhy(c, it));
            c.Equip["armor"] = it; g.Refresh();
            var keep = it.Affix; it.Affix = new List<Affix>(); var st0 = Chars.CalcStats(c); it.Affix = keep; var st1 = Chars.CalcStats(c);
            Assert.Greater(st1.HpMax, st0.HpMax, "Sinh mệnh +30% của dòng hiện vào sinh lực tối đa");
            // Dòng ẩn cấp 10 (tiềm năng +70) chỉ cộng khi đã nuôi tới cấp 10
            var h = it.Hide; it.Hide = null; var s0 = Chars.CalcStats(c); it.Hide = h; var s1 = Chars.CalcStats(c);
            Assert.AreEqual(s0.Pot.Sum(), s1.Pot.Sum(), 1e-9, "chưa mở thì không cộng");
            it.Fl = 10; var s2 = Chars.CalcStats(c);
            Assert.AreEqual(s0.Pot.Sum() + 70, s2.Pot.Sum(), 1e-9, "dòng ẩn đã mở cộng 70 điểm tiềm năng (nhóm 29 cấp dòng 3: (500 + 2 × 100) / 10)");
        }

        [Test]
        public void NuoiVaTinhLuyen()
        {
            var n = World.Npc(Game.KX_NPC); var g = NewGame(); var c = g.C;
            g.Enter(n.Map, new Pt(n.X + 1, n.Y)); g.Player.X = g.Player.Px = n.X + 1; g.Player.Y = g.Player.Py = n.Y;
            var it = Of("100_30207", c.NextId++); c.Bag.Add(it);
            // Nuôi bằng Thiết Tinh cấp 3 (1.000 mỗi viên) tới cấp 10 (tổng 230.400 kinh nghiệm); phí theo số sao 3 (hệ số 1)
            c.Mats[Shops.MatKey(VanKiemTrungCards.TT3, true)] = 300; c.Money = TrangBiBo.Money(100000);
            Assert.IsNull(g.KxFeedWhy(it, VanKiemTrungCards.TT3, null, 100));
            double m0 = c.Money; Assert.Greater(g.KxFeed(it, VanKiemTrungCards.TT3, null, 100), 0);
            Assert.AreEqual(m0 - TrangBiBo.Money(100000 * 1.0 / 10000), c.Money, 1e-6);
            Assert.IsFalse(KimXa.Unlocked(it, 0));
            g.KxFeed(it, VanKiemTrungCards.TT3, null, 150); Assert.AreEqual(10, KimXa.FeedLv(it)); Assert.IsTrue(KimXa.Unlocked(it, 0), "cấp 10 mở dòng ẩn");
            StringAssert.Contains("tối đa", g.KxFeedWhy(it, VanKiemTrungCards.TT3, null));
            // Linh Đồ (bảng "Không kinh nghiệm") không nuôi được, làm thức ăn cũng không cho kinh nghiệm
            var ld = Of("100_30235", c.NextId++); c.Bag.Add(ld);
            StringAssert.Contains("tối đa", g.KxFeedWhy(ld, VanKiemTrungCards.TT3, null)); Assert.AreEqual(0, KimXa.ItemFoodExp(ld));
            // Món dưỡng thành khác làm thức ăn: Thiên Hạ Vô Song cấp 1 cho 2.000 kinh nghiệm (bảng 9)
            var food = Of("101_30207", c.NextId++); c.Bag.Add(food); var vs = Of("103_30651", c.NextId++); c.Bag.Add(vs);
            Assert.AreEqual(2000, KimXa.ItemFoodExp(food)); Assert.Greater(g.KxFeed(vs, null, food), 0); Assert.IsFalse(c.Bag.Contains(food));
            // Tinh luyện: Luyện Lô Thiết cấp 3 cộng 60.000 đồng JX2, rút lại dòng ẩn trong nhóm 29, dòng hiện giữ nguyên
            StringAssert.Contains("Luyện Lô Thiết cấp 3", g.KxRefineWhy(it));
            c.Mats[Shops.MatKey(MonPhoBan.Llt(3), true)] = 1; var shown = Snap(it).Split('|')[0];
            Assert.IsTrue(g.KxRefine(it), g.KxRefineWhy(it)); Assert.AreEqual(1, g.KxPendHide.Count); Assert.IsTrue(InGroup(g.KxPendHide[0], 29));
            Assert.IsTrue(g.KxRefineTake(true)); Assert.AreEqual(shown, Snap(it).Split('|')[0]); Assert.IsTrue(InGroup(it.Hide[0], 29));
            // Linh Đồ không có dòng tinh luyện trên server
            Assert.IsNull(KimXa.Refine(KimXa.Dt("100_30235"))); StringAssert.Contains("không có thuộc tính mở khóa", g.KxRefineWhy(ld));
        }

        [Test]
        public void MonCuRutBuMotLan()
        {
            var g = NewGame(); var c = g.C;
            // Món cũ: Thiên Hạ Vô Song Giáp không dòng (trong hành trang, đang mặc, rương Thủ khố), vũ khí Hào Hiệp mang dòng ngẫu nhiên kiểu cũ
            var a = Of("100_30207", c.NextId++); a.Affix = new List<Affix>(); a.Hide = null; c.Bag.Add(a);
            var b = Of("103_30207", c.NextId++); b.Affix = new List<Affix>(); b.Hide = null; c.Equip["helm"] = b;
            var x = Of("101_30207", c.NextId++); x.Affix = new List<Affix>(); x.Hide = null; c.Box = new List<Item> { x };
            var w = Of("2_30728", c.NextId++); w.Affix = new List<Affix> { new Affix { K = "hp", V = 99 } }; w.Hide = null; c.Bag.Add(w);
            // Kim Xà giữ nguyên dù Hide null
            var kx = KimXa.Make(KimXa.Piece("152_1"), c.NextId++, new Rng(3)); kx.Hide = null; var kxs = Snap(kx); c.Bag.Add(kx);
            var d = SaveFile.Parse(SaveFile.Serialize(c), c.Epoch); new Game(d, 2);
            Item In(Char ch, Item o) => ch.Bag.Concat(ch.Box ?? new List<Item>()).Concat(ch.Equip.Keys().Select(k => ch.Equip[k])).First(i => i != null && i.Id == o.Id);
            var a2 = In(d, a); var b2 = In(d, b); var x2 = In(d, x); var w2 = In(d, w);
            Assert.AreEqual(3, a2.Affix.Count); Assert.AreEqual(1, a2.Hide.Count); Assert.AreEqual(3, b2.Affix.Count); Assert.AreEqual(3, x2.Affix.Count);
            Assert.AreEqual(Snap(Of("100_30207", a.Id)), Snap(a2), "rút bù như món mới cùng id");
            Assert.IsFalse(w2.Affix.Any(f => f.K == "hp" && f.V == 99), "dòng ngẫu nhiên cũ bỏ"); Assert.AreEqual(3, w2.Affix.Count);
            Assert.AreEqual(kxs, Snap(In(d, kx)), "Kim Xà không rút bù");
            // Nạp lần hai: không rút lại (dấu Hide đã có), kể cả khi dòng bị xóa bằng tay
            var snapA = Snap(a2); a2.Affix.RemoveAt(0); var s1 = Snap(a2);
            var d2 = SaveFile.Parse(SaveFile.Serialize(d), d.Epoch); new Game(d2, 3);
            Assert.AreEqual(s1, Snap(In(d2, a)), "chỉ rút bù một lần"); Assert.AreNotEqual(snapA, s1);
            Assert.AreEqual(Snap(b2), Snap(In(d2, b)));
        }
    }
}
