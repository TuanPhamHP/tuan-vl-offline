// Kim Xà vòng 1 (docs/thiet-ke/kim-xa.md): bảng món, trị số dòng theo bảng JX2 chia 10, rút dòng không trùng nhóm xung đột, Túi Kim Xà ở
// Ngự Các mở ra món 1 sao, cấp 70 mới mặc, khóa khi mặc, dòng ẩn không cộng chỉ số, không phân giải, không bày sạp, lưu và nạp lại.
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
            for (int s = 0; s < 200; s++)
                foreach (var p in KimXa.PIECES)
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
            // Cấp 60 chưa mặc được
            Assert.AreEqual("Cần đạt cấp 70.", Chars.EquipWhy(c, it)); g.Equip(it); Assert.IsTrue(c.Bag.Contains(it));
            // Cấp 70: mặc vào đúng ô, phòng thủ cộng 20, dòng hiện có tác dụng, dòng ẩn chưa
            c.Lvl = 70; g.Refresh();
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
            // Đồ thử của TestBoost có thể đã cộng Cơ Lực: tiềm năng cuối không nhỏ hơn điểm tự phân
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
            var it = KimXa.Make(KimXa.PIECES[1], c.NextId++, new Rng(11)); c.Bag.Add(it); g.Equip(it);
            var js = SaveFile.Serialize(c); var d = SaveFile.Parse(js, c.Epoch);
            var p = d?.Equip[it.Slot]; Assert.IsNotNull(p, "nạp lại mất món Kim Xà");
            Assert.AreEqual(it.T, p.T); Assert.AreEqual(true, p.Bind); Assert.AreEqual(20, p.PDef);
            Assert.AreEqual(string.Join(";", it.Affix.Select(a => a.J + "=" + a.V)), string.Join(";", p.Affix.Select(a => a.J + "=" + a.V)));
            Assert.AreEqual(string.Join(";", it.Hide.Select(a => a.J + "=" + a.V)), string.Join(";", p.Hide.Select(a => a.J + "=" + a.V)));
            Assert.AreEqual(js, SaveFile.Serialize(d), "ghi lại lần hai khác lần đầu");
            Assert.AreEqual(Chars.CalcStats(c).Pdef, Chars.CalcStats(d).Pdef, 1e-9);
        }
    }
}
