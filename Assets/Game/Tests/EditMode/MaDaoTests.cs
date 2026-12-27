// Ma Đao Thạch: mài vũ khí, gieo lại lực công gốc theo năm dải của engine (Data/MonPhoBan.cs, Sim/Items.KnifeRoll, Sim/Game.MonPhoBan.cs
// KnifeWhy, Knife; docs/thiet-ke/mon-pho-ban.md mục 2)
using System.Collections.Generic;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class MaDaoTests
    {
        bool jx2Was;
        [SetUp]
        public void Nap()
        {
            jx2Was = World.JX2_ONLY; World.JX2_ONLY = true;
            if (!Jx2Items.LoadDefault()) Assert.Ignore("chưa có Jx2Data/items.tsv (chạy Tools/Jx2Gen/gen_items.py)");
        }
        [TearDown] public void Bo() => World.JX2_ONLY = jx2Was;

        /// <summary>Mẫu vũ khí có cả ngoại công lẫn nội công</summary>
        static ItemTpl Tpl() { var t = Jx2Items.ALL.Find(x => x.Slot == "weapon" && x.PMax >= 300 && x.MMax > 0 && x.PMin > 0 && x.MMin > 0); Assert.IsNotNull(t); return t; }
        /// <summary>Nhân vật ngoài trận, nhiều tiền, một vũ khí mẫu JX2 trong hành trang (id cố định) cường hóa +plus</summary>
        static (Game g, Item w) Hero(double plus = 0)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 3);
            c.Money = 1e12; g.CombatT = 99;
            var w = Items.FromTpl(Tpl(), 777001, c.Sect); w.Plus = plus; c.Bag.Add(w);
            return (g, w);
        }
        static void Give(Game g, string id, double n) => g.C.Mats[Shops.MatKey(id, true)] = n;
        static double Have(Game g, string id) => g.GoodsHave(id, true) + g.GoodsHave(id, false);

        [Test]
        public void BangChiPhi()
        {
            // item_knife_stone.txt: +0..+5 đá cấp 1 (1 tới 6 viên), +6..+10 đá cấp 2 (1 tới 5), +11..+15 đá cấp 3 (1 tới 5); vàng = cấp + 1
            double[] n = { 1, 2, 3, 4, 5, 6, 1, 2, 3, 4, 5, 1, 2, 3, 4, 5 };
            for (int p = 0; p <= 15; p++)
            {
                Assert.IsTrue(MonPhoBan.KnifeCost(p, out string s, out double k, out double vang), "+" + p);
                Assert.AreEqual(MonPhoBan.MDT[p <= 5 ? 0 : p <= 10 ? 1 : 2], s, "+" + p); Assert.AreEqual(n[p], k, "+" + p); Assert.AreEqual(p + 1, vang, "+" + p);
            }
            for (int p = 16; p <= 20; p++) Assert.IsFalse(MonPhoBan.KnifeCost(p, out _, out _, out _), "+" + p);
            Assert.IsFalse(MonPhoBan.KnifeCost(-1, out _, out _, out _)); Assert.IsFalse(MonPhoBan.KnifeCost(2.5, out _, out _, out _));
        }

        [Test]
        public void GieoTrongKhoangVaTanSuatNamDai()
        {
            // Bảng 504 (max ngoại Thần Quy) của nghiên cứu: năm dải 454–501, 503–523, 523–538, 538–548, 549–554
            var span = new[] { (454.0, 501.0), (503.0, 523.0), (523.0, 538.0), (538.0, 548.0), (549.0, 554.0) };
            Assert.AreEqual((454.0, 554.0), Items.KnifeSpan(504));
            var r = new Rng(20261227); var cnt = new int[5];
            for (int i = 0; i < 10000; i++)
            {
                double v = Items.KnifeRoll(r, 504, out int b);
                Assert.That(b, Is.InRange(0, 4)); cnt[b]++;
                Assert.That(v, Is.InRange(span[b].Item1, span[b].Item2), "dải " + b); Assert.AreEqual(v, System.Math.Floor(v));
            }
            // 50/35/10/4/1 phần trăm, sai số trong khoảng 4 độ lệch chuẩn của 10.000 lần
            int[] want = { 5000, 3500, 1000, 400, 100 }, tol = { 200, 200, 120, 80, 40 };
            for (int b = 0; b < 5; b++) Assert.That(cnt[b], Is.InRange(want[b] - tol[b], want[b] + tol[b]), "dải " + b);
            // Số khác: luôn trong [thấp nhất, cao nhất] của KnifeSpan và trong [0,9025; 1,1005] × bảng
            foreach (double v in new double[] { 30, 77, 1000, 3210 })
            {
                var (lo, hi) = Items.KnifeSpan(v);
                Assert.GreaterOrEqual(lo, System.Math.Floor(0.9025 * v) - 1); Assert.LessOrEqual(hi, System.Math.Floor(1.1005 * v));
                for (int i = 0; i < 10000; i++) Assert.That(Items.KnifeRoll(r, v, out _), Is.InRange(lo, hi), "bảng " + v);
            }
            // Đầu bằng 0 giữ nguyên, không gieo
            Assert.AreEqual(0, Items.KnifeRoll(r, 0, out int b0)); Assert.AreEqual(-1, b0);
        }

        [Test]
        public void CungHatCungKetQua()
        {
            var t = Tpl(); var a = new List<double>(); var b = new List<double>();
            var ra = new Rng(99); var rb = new Rng(99);
            for (int i = 0; i < 200; i++) { a.Add(Items.KnifeRoll(ra, t.PMax, out _)); b.Add(Items.KnifeRoll(rb, t.PMax, out _)); }
            CollectionAssert.AreEqual(a, b);
            // Hai lần chạy cùng nhân vật, cùng món: cùng số sau mỗi lần mài, đúng hạt id × 7919 + 31 + 104729 × (số lần đã mài + 1)
            var (g1, w1) = Hero(3); var (g2, w2) = Hero(3);
            Give(g1, MonPhoBan.MDT_1, 20); Give(g2, MonPhoBan.MDT_1, 20);
            for (int k = 0; k < 3; k++)
            {
                var exp = new Item { Slot = "weapon", PMin = w1.PMin, PMax = w1.PMax, MMin = w1.MMin, MMax = w1.MMax };
                Items.KnifeReroll(exp, t, new Rng(w1.Id * 7919 + 31 + MonPhoBan.KNIFE_SEED_K * (k + 1)));
                Assert.IsTrue(g1.Knife(w1), g1.KnifeWhy(w1)); Assert.IsTrue(g2.Knife(w2), g2.KnifeWhy(w2));
                Assert.AreEqual(new[] { exp.PMin, exp.PMax, exp.MMin, exp.MMax }, new[] { w1.PMin, w1.PMax, w1.MMin, w1.MMax }, "lần " + k);
                Assert.AreEqual(new[] { w1.PMin, w1.PMax, w1.MMin, w1.MMax }, new[] { w2.PMin, w2.PMax, w2.MMin, w2.MMax }, "lần " + k);
                Assert.AreEqual(k + 1, g1.C.Mats[MonPhoBan.K_KNIFE_N], 1e-9);
            }
        }

        [Test]
        public void MaiGiuCuongHoaDongThuocTinh()
        {
            var (g, w) = Hero(4); var c = g.C; var t = Jx2Items.Get(w.T);
            w.Affix = new List<Affix> { new Affix { K = "crit", V = 0.03 } }; w.Bind = true; w.Gem = new List<double> { 1, 0 };
            var affix = w.Affix; double dur = w.Dur, q = w.Q, id = w.Id; string name = Items.ItemName(w);
            // +4 cần 5 viên Ma Đao Thạch cấp 1 và 5 vàng; viên khóa trừ trước
            Give(g, MonPhoBan.MDT_1, 3); c.Mats[Shops.MatKey(MonPhoBan.MDT_1, false)] = 4; double m0 = c.Money;
            Assert.IsNull(g.KnifeWhy(w)); Assert.IsTrue(g.Knife(w));
            Assert.AreEqual(2, Have(g, MonPhoBan.MDT_1), 1e-9); Assert.AreEqual(0, g.GoodsHave(MonPhoBan.MDT_1, true), 1e-9);
            Assert.AreEqual(m0 - TrangBiBo.Money(5), c.Money, 1e-6);
            Assert.AreEqual(4, w.Plus); Assert.AreSame(affix, w.Affix); Assert.AreEqual(1, w.Affix.Count); Assert.AreEqual(0.03, w.Affix[0].V);
            Assert.AreEqual(true, w.Bind); CollectionAssert.AreEqual(new double[] { 1, 0 }, w.Gem); Assert.AreEqual(dur, w.Dur); Assert.AreEqual(q, w.Q); Assert.AreEqual(id, w.Id);
            Assert.AreEqual(name, Items.ItemName(w)); Assert.IsTrue(c.Bag.Contains(w));
            // Bốn đầu nằm trong khoảng mài của bảng mẫu, min không vượt max
            Assert.That(w.PMin, Is.InRange(Items.KnifeSpan(t.PMin).Lo, Items.KnifeSpan(t.PMin).Hi)); Assert.That(w.PMax, Is.InRange(Items.KnifeSpan(t.PMax).Lo, Items.KnifeSpan(t.PMax).Hi));
            Assert.That(w.MMin, Is.InRange(Items.KnifeSpan(t.MMin).Lo, Items.KnifeSpan(t.MMin).Hi)); Assert.That(w.MMax, Is.InRange(Items.KnifeSpan(t.MMax).Lo, Items.KnifeSpan(t.MMax).Hi));
            Assert.LessOrEqual(w.PMin, w.PMax); Assert.LessOrEqual(w.MMin, w.MMax);
            // Khoảng hiện trên thẻ: lực công đã cường hóa nằm giữa thấp nhất và cao nhất
            var rg = Game.KnifeRange(w).Value; var s = Items.Jx2Of(w);
            Assert.That(s.PMax, Is.InRange(rg.Lo.PMax, rg.Hi.PMax)); Assert.That(s.MMin, Is.InRange(rg.Lo.MMin, rg.Hi.MMin));
            // Vũ khí đang cầm cũng mài được, vẫn ở ô vũ khí
            c.Bag.Remove(w); c.Equip["weapon"] = w; g.Refresh(); double rev = g.Rev;
            Give(g, MonPhoBan.MDT_1, 5); Assert.IsTrue(g.Knife(w), g.KnifeWhy(w));
            Assert.AreSame(w, c.Equip["weapon"]); Assert.Greater(g.Rev, rev); Assert.AreEqual(2, c.Mats[MonPhoBan.K_KNIFE_N], 1e-9);
        }

        [Test]
        public void DieuKienTuChoi()
        {
            var (g, w) = Hero(0); var c = g.C;
            Assert.AreEqual(Game.KNIFE_PUT, g.KnifeWhy(null));
            Assert.AreEqual(Game.KNIFE_PUT, g.KnifeWhy(Items.FromTpl(Tpl(), 777002, c.Sect)), "vũ khí không có trong hành trang");
            var armor = Jx2Items.ALL.Find(x => x.Slot == "armor"); var a = Items.FromTpl(armor, 777003, c.Sect); c.Bag.Add(a);
            StringAssert.Contains("vũ khí", g.KnifeWhy(a));
            // Không có đá, sai loại đá, thiếu tiền
            StringAssert.StartsWith("Cần 1 Ma Đao Thạch cấp 1", g.KnifeWhy(w));
            w.Plus = 6; Give(g, MonPhoBan.MDT_1, 50); StringAssert.StartsWith("Cần 1 Ma Đao Thạch cấp 2", g.KnifeWhy(w));
            Give(g, MonPhoBan.MDT_2, 1); Assert.IsNull(g.KnifeWhy(w));
            c.Money = TrangBiBo.Money(7) - 1; StringAssert.StartsWith("Không đủ tiền", g.KnifeWhy(w)); c.Money = 1e12;
            // Từ +16 trở lên không mài được
            w.Plus = 16; StringAssert.Contains("+16", g.KnifeWhy(w)); w.Plus = 20; Assert.IsNotNull(g.KnifeWhy(w)); w.Plus = 6;
            // Đang trong trận (chưa quá 6 giây từ đòn cuối)
            g.CombatT = 0; Assert.AreEqual("Hiện tại không thể sử dụng đạo cụ này.", g.KnifeWhy(w)); g.CombatT = Jx2Combat.STAMINA_FIGHT_T + 0.05; Assert.IsNull(g.KnifeWhy(w));
            // Bị từ chối thì không mất gì
            g.CombatT = 0; double p = w.PMax, m = c.Money; Assert.IsFalse(g.Knife(w)); Assert.AreEqual(p, w.PMax); Assert.AreEqual(m, c.Money); Assert.AreEqual(1, Have(g, MonPhoBan.MDT_2), 1e-9);
            Assert.AreEqual(0, c.Mats[MonPhoBan.K_KNIFE_N], 1e-9);
            // Nút Dùng của đá không trừ viên nào
            g.CombatT = 99; Assert.AreEqual(Game.KNIFE_PUT, g.UseGoodsWhy(MonPhoBan.MDT_2)); Assert.IsFalse(g.UseGoods(MonPhoBan.MDT_2)); Assert.AreEqual(1, Have(g, MonPhoBan.MDT_2), 1e-9);
        }

        [Test]
        public void NguonDa()
        {
            // Thẻ món: tên VNG (sửa "Ma Đạo"), lời dẫn server, ô atlas 315 tới 317
            for (int k = 1; k <= 3; k++)
            {
                var l = ItemLooks.Goods(MonPhoBan.MDT[k - 1]); Assert.IsNotNull(l);
                Assert.AreEqual("Ma Đao Thạch cấp " + k, l.Name); Assert.AreEqual("jx2goods:" + (314 + k), l.Art); StringAssert.StartsWith("Có thể điều chỉnh sức công kích", l.Desc);
                Assert.AreEqual(k, MonPhoBan.MdtLv(MonPhoBan.MDT[k - 1]));
            }
            // Ngự Các như VNG: 20, 40, 100 xu, tức 40, 80, 200 linh thạch
            Assert.AreEqual(new double[] { 40, 80, 200 }, MonPhoBan.MDT.Select(Shops.LsTOf).ToArray());
            foreach (var id in MonPhoBan.MDT) Assert.IsNotNull(Shops.Good(Shops.Of(Shops.NGU_CAC), id), id);
            // Bảng thưởng Lương Sơn, Địa Huyền Cung trỏ tới món mới, trọng số server 1500, 1000, 500
            foreach (var tb in new[] { LuongSonCardsGen.TABLES, DiaHuyenCungCardsGen.TABLES })
            {
                var rows = tb.Values.SelectMany(x => x).Where(x => x.G == 2 && x.D == 1 && x.P >= 30428 && x.P <= 30430).ToList();
                Assert.AreEqual(3, rows.Count);
                foreach (var row in rows) { Assert.AreEqual(MonPhoBan.MDT[(int)row.P - 30428], row.Id, row.Name); Assert.IsTrue(row.Bind); }
            }
            // Túi Quà Võ Lâm: ba dòng về bảng món với nRate server, không còn ở DROPPED
            double[] w = { 1, 0.5, 0.05 };
            for (int k = 0; k < 3; k++) Assert.AreEqual(w[k], TuiQua.ITEMS.Single(x => x.Id == MonPhoBan.MDT[k]).W, 1e-12);
            Assert.IsFalse(TuiQua.DROPPED.Any(d => d.Name.StartsWith("Ma Đ")));
        }
    }
}
