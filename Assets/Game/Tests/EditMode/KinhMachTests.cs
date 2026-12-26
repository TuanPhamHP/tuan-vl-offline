// Kinh mạch (Data/KinhMach.cs, Sim/Game.KinhMach.cs; research/kinh-mach/kinh-mach.md; chủ dự án duyệt vòng 1 ngày 26/12/2026)
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class KinhMachTests
    {
        bool jx2Was;
        [SetUp] public void Jx2() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;

        static Game Hero()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 3);
            Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = 85; g.Refresh(); return g;
        }
        static void Give(Game g, string id, double n) => g.C.Mats[Shops.MatKey(id, false)] = n;
        static void AtNpc(Game g)
        {
            var n = World.Npc(KinhMach.NPC); Assert.IsNotNull(n, "Nhạc Bất Quần ở Hoa Sơn"); Assert.AreEqual("jx502", n.Map); Assert.AreEqual(KinhMach.ROLE, n.Role);
            g.Enter(n.Map, new Pt(n.X + 1, n.Y)); g.Player.X = g.Player.Px = n.X + 1; g.Player.Y = g.Player.Py = n.Y;
        }

        [Test]
        public void DuLieu()
        {
            // 66 huyệt: Nhậm 16, Đốc 19, Đới 16, Xung 15; huyệt gốc không tốn chân khí; một tầng cả 66 huyệt tốn 424.000 chân khí
            Assert.AreEqual(66, KinhMach.NODES.Length);
            CollectionAssert.AreEqual(new[] { 16, 19, 16, 15 }, Enumerable.Range(0, 4).Select(m => KinhMach.NODES.Count(n => n.Mach == m)).ToArray());
            Assert.AreEqual(424000, KinhMach.NODES.Sum(n => n.Qi[0]), 1e-9);
            foreach (var n in KinhMach.NODES)
            {
                Assert.AreEqual(6, n.Qi.Length, n.Name);
                if (KinhMach.IsRoot(n.Id)) { Assert.AreEqual(0, n.Pre.Length); Assert.AreEqual(0, n.Qi.Sum(), 1e-9); }
                else { Assert.Greater(n.Pre.Length, 0, n.Name); foreach (var p in n.Pre) Assert.AreEqual(n.Mach, KinhMach.Node(p).Mach, n.Name); }
                foreach (var a in n.Attrs) { Assert.AreEqual(6, a.V.Length, n.Name); Assert.IsFalse(string.IsNullOrWhiteSpace(a.Desc), n.Name); }
            }
            Assert.AreEqual("Bách Li", KinhMach.Node(13).Name); Assert.AreEqual(30122, KinhMach.Node(13).Attrs[0].Skill);
            CollectionAssert.AreEqual(new double[] { 999, 1200, 1400, 1600, 1800, 2000, 2200 }, KinhMach.ATTR_CAP);
            Assert.AreEqual(150000, KinhMach.MAX_QI[1], 1e-9); Assert.AreEqual("Võ Thánh", KinhMach.REALM[6]);
            // Tốc độ công kích của Tích Trung có tác dụng: trị đúng số hiển thị (10 ở tầng 1)
            var tt = KinhMach.NODES.First(n => n.Attrs.Any(a => a.Magic == "state_attack_speed_add")); StringAssert.Contains("10%", KinhMach.Text(tt.Attrs.First(a => a.Magic == "state_attack_speed_add"), 1));
            // Ba món: tên server, có công dụng, dùng được (đan dược), lá bài phó bản đã ra đúng món
            foreach (var id in new[] { KinhMach.BOI_NGUYEN, KinhMach.TU_LINH, KinhMach.DONG_NHAN }) { Assert.IsNotNull(ItemLooks.Goods(id), id); Assert.IsNotNull(Shops.UseLine(id, false), id); }
            Assert.IsTrue(Shops.Usable(KinhMach.BOI_NGUYEN)); Assert.IsFalse(Shops.Usable(KinhMach.DONG_NHAN));
            Assert.IsTrue(DiaHuyenCungCardsGen.TABLES.Values.SelectMany(x => x).Any(x => x.Id == KinhMach.BOI_NGUYEN), "rương Địa Huyền Cung ra Bồi Nguyên Đơn");
        }

        [Test]
        public void CanhGioiHuyetVaChanKhi()
        {
            var g = Hero(); var c = g.C;
            Assert.AreEqual(0, g.KmGainQi(1000, null), 1e-9, "chưa có cảnh giới thì không nhận chân khí");
            StringAssert.Contains("Nhạc Bất Quần", g.KmUpWhy());
            AtNpc(g);
            StringAssert.Contains("kinh nghiệm", g.KmUpWhy());
            c.Xp = KinhMach.UpXp(1, c.Lvl); StringAssert.Contains(ItemLooks.Goods(Economy.PILL).Name, g.KmUpWhy());
            Give(g, Economy.PILL, 1); Assert.IsNull(g.KmUpWhy(), g.KmUpWhy());
            Assert.IsTrue(g.KmUp()); Assert.AreEqual(1, g.KmRealm); Assert.AreEqual(0, c.Xp, 1e-9); Assert.AreEqual(1200, KinhMach.AttrCap(c), 1e-9);
            // Võ Tướng cần cấp 90 (đã trùng sinh thì luôn đạt)
            StringAssert.Contains("cấp 90", g.KmUpWhy());
            // Chân khí kẹp ở trần cảnh giới
            Assert.AreEqual(150000, g.KmGainQi(200000, null), 1e-9); Assert.AreEqual(150000, g.KmQi, 1e-9); Assert.AreEqual(0, g.KmGainQi(10, null), 1e-9);
            // Huyệt: Khúc Cốt cần Nhậm Mạch tầng 1; huyệt gốc không tốn chân khí; tầng 2 cần cảnh giới Võ Tướng
            StringAssert.Contains("Nhậm Mạch", g.KmNodeWhy(5));
            Assert.IsTrue(g.KmNodeUp(1)); Assert.AreEqual(150000, g.KmQi, 1e-9);
            Assert.IsTrue(g.KmNodeUp(5), g.KmNodeWhy(5)); Assert.AreEqual(150000 - KinhMach.Node(5).Qi[0], g.KmQi, 1e-9);
            Assert.AreEqual(KinhMach.Node(5).Qi[0], g.KmDanTian(), 1e-9);
            StringAssert.Contains("Võ Tướng", g.KmNodeWhy(5));
            // Huyền Khu, Chí Dương, Thân Trụ tương xung
            Assert.IsTrue(g.KmNodeUp(2)); Assert.IsTrue(g.KmNodeUp(19), g.KmNodeWhy(19)); StringAssert.Contains("tương xung", g.KmNodeWhy(23));
            // Đan Điền cộng Khí Hải không vượt trần: đã đổ vào huyệt thì sức chứa giảm đúng phần đó
            Assert.AreEqual(KinhMach.MAX_QI[1] - g.KmDanTian() - g.KmQi, g.KmRoom, 1e-9); Assert.AreEqual(0, g.KmRoom, 1e-9);
            // Đan dược: dùng được khi còn sức chứa
            Give(g, KinhMach.BOI_NGUYEN, 1); StringAssert.Contains("đầy", g.UseGoodsWhy(KinhMach.BOI_NGUYEN));
            c.Mats[KinhMach.K_QI] = 0; Give(g, KinhMach.TU_LINH, 2);
            Assert.IsTrue(g.UseGoods(KinhMach.TU_LINH)); Assert.AreEqual(KinhMach.QI_TU_LINH, g.KmQi, 1e-9);
        }

        [Test]
        public void ThuocTinhHuyetVaoChiSo()
        {
            var g = Hero(); var c = g.C; c.Mats[KinhMach.K_REALM] = 3;
            // Mọi thuộc tính có tác dụng quy được khóa chỉ số; tốc độ công kích của Tích Trung cộng đúng vào chỉ số
            var tt = KinhMach.NODES.First(n => n.Attrs.Any(a => a.Magic == "state_attack_speed_add")); int ai = System.Array.FindIndex(tt.Attrs, a => a.Magic == "state_attack_speed_add");
            Assert.Greater(KinhMach.LiveAt(tt, ai, 1).Count, 0);
            double before = Chars.CalcStats(c).Haste; c.Mats[KinhMach.NodeKey(tt.Id)] = 3; double after = Chars.CalcStats(c).Haste;
            Assert.Greater(after, before, "tốc độ công kích tăng khi đả thông Tích Trung");
            // Trần tiềm năng mở theo cảnh giới
            Assert.AreEqual(1600, KinhMach.AttrCap(c), 1e-9); c.Mats[KinhMach.K_REALM] = 0; Assert.AreEqual(999, KinhMach.AttrCap(c), 1e-9);
        }
    }
}
