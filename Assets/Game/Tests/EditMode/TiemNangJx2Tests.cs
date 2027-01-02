// Điểm tiềm năng theo JX2 (docs/thiet-ke/van-suc.md mục 7, 25/12/2026): bảng uplevel.txt, chỉ năm tiềm năng JX2 nhận điểm tự phân, save cũ
// được trả lại điểm một lần.
using System.Linq;
using LacKiem.Bot;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class TiemNangJx2Tests
    {
        [Test]
        public void BangDiemMoiCap()
        {
            // Cột chưa chuyển sinh: 3 + ⌊cấp/10⌋ ở cấp 2–99
            for (int l = 2; l <= 99; l++) Assert.AreEqual(3 + l / 10, Attrs.PotAt(l, 0), "cấp " + l);
            // Luật trùng sinh vô hạn (chủ dự án chốt 02/01/2027): cấp trên 99 bằng cấp 99 (12), mỗi lần trùng sinh mỗi cấp thêm ⌊0,5 × số lần⌋
            Assert.AreEqual(0, Attrs.PotAt(1, 0)); Assert.AreEqual(0, Attrs.PotAt(1, 8)); Assert.AreEqual(12, Attrs.PotAt(100, 0)); Assert.AreEqual(12, Attrs.PotAt(125, 0));
            double[] add = { 0, 0, 1, 1, 2, 2, 3, 3, 4, 4, 5 };
            for (int r = 0; r < add.Length; r++) { Assert.AreEqual(3 + add[r], Attrs.PotAt(2, r), "cấp 2, trùng sinh " + r); Assert.AreEqual(12 + add[r], Attrs.PotAt(120, r), "cấp 120, trùng sinh " + r); }
            Assert.AreEqual(12 + 50, Attrs.PotAt(99, 100), "trùng sinh vô hạn, không dừng ở cột 5");
            // Tổng tới cấp 99: 744 cộng 98 cấp × ⌊0,5 × số lần⌋; thưởng trùng sinh 10 điểm mỗi lần tính riêng (Attrs.RebirthPts)
            Assert.AreEqual(744, Chars.TotalPotential(99, 1)); Assert.AreEqual(744 + 98, Chars.TotalPotential(99, 2)); Assert.AreEqual(744 + 98 * 5, Chars.TotalPotential(99, 10));
            Assert.AreEqual(0, Attrs.RebirthPts(0)); Assert.AreEqual(10, Attrs.RebirthPts(1)); Assert.AreEqual(100, Attrs.RebirthPts(10));
            Assert.AreEqual(44, Chars.TotalPotential(14, 0)); Assert.AreEqual(333, Chars.TotalPotential(60, 0));
        }

        [Test]
        public void ChinTiemNangNhanDiem()
        {
            // Năm tiềm năng JX2 và bốn tiềm năng mới (Khí Hải, Ý Chí, Linh Thức, Thân Ảnh) nhận điểm tự phân từ 29/12/2026; May Mắn thì không
            CollectionAssert.AreEquivalent(new[] { "coluc", "noinang", "thechat", "phanxa", "cambien", "khihai", "ychi", "linhthuc", "thananh" }, Attrs.ATTR_IDS.Where(Attrs.Allocatable));
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Lvl = 20; c.AttrPts = Chars.TotalPotential(20, 0);
            var g = new Game(c, 1); double pts = c.AttrPts;
            g.AddAttr("mayman", 5); Assert.AreEqual(pts, c.AttrPts, "May Mắn không nhận điểm tự phân");
            g.AddAttr("khihai", 5); g.AddAttr("ychi", 5); Assert.AreEqual(pts - 10, c.AttrPts);
            g.AddAttr("coluc", 5); Assert.AreEqual(5, c.Attr["coluc"]); Assert.AreEqual(pts - 15, c.AttrPts);
            // Tỉ lệ tự phân kiểu cũ có Khí Hải (Nga Mi không nhánh): vẫn chia đủ 40 điểm
            var add = Skills.AttrSplit(null, "ngami", null, 40);
            Assert.AreEqual(40, Attrs.ATTR_IDS.Sum(k => add[k]), 1e-9);
        }

        [Test]
        public void TranDiemTuPhan()
        {
            // JX2: tối đa 350 điểm tự phân mỗi tiềm năng, sau Phục Sinh 1–5 là 450, 500, 550, 600, 650; từ trùng sinh 6 mỗi lần +50 (chủ dự án chốt 29/12/2026)
            Assert.AreEqual(350, Attrs.AllocCap(0)); Assert.AreEqual(450, Attrs.AllocCap(1)); Assert.AreEqual(650, Attrs.AllocCap(5)); Assert.AreEqual(800, Attrs.AllocCap(8));
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Lvl = 99; c.AttrPts = Chars.TotalPotential(99, 0);
            var g = new Game(c, 1); c.AttrPts = 744; c.Attr = Chars.EmptyAttr();
            g.AddAttr("coluc", 400); Assert.AreEqual(345, c.Attr["coluc"], "gốc gồm 5 điểm khởi đầu không vượt 350"); Assert.AreEqual(744 - 345, c.AttrPts);
            var add = Skills.AttrSplit(c.Attr, "thieulam", null, c.AttrPts, 0, Jx2Combat.START[0]);
            Assert.AreEqual(0, add["coluc"], "auto không cộng thêm vào tiềm năng đã chạm trần");
        }

        [Test]
        public void SaveCuDuocTraDiemMotLan()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Lvl = 40;
            c.Attr["coluc"] = 100; c.Attr["khihai"] = 60; c.Attr["mayman"] = 35; c.AttrPts = 0; c.Mats.Delete(Chars.K_POT_JX2);
            var g = new Game(c, 1);
            Assert.IsTrue(Attrs.ATTR_IDS.All(k => c.Attr[k] == 0), "trả lại mọi điểm đã phân");
            Assert.AreEqual(Chars.TotalPotential(40, 0) + g.TlAttrBonus(), c.AttrPts, "điểm chưa phân bằng tổng theo bảng JX2");
            Assert.AreEqual(1, c.Mats[Chars.K_POT_JX2]);
            // Lần dựng sau không trả lại nữa
            g.AddAttr("coluc", 10); var g2 = new Game(c, 1);
            Assert.AreEqual(10, c.Attr["coluc"], "chỉ trả điểm một lần");
        }
    }
}
