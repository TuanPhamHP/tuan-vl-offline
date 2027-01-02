// Điểm tiềm năng chỉnh theo server JX2 ngày 27/12/2026 (docs/thiet-ke/tiem-nang.md): không điểm trên cấp 99, gốc 1 và 15 điểm tự do sau
// bái sư hay tẩy điểm, trần phân điểm so với gốc, hệ phái ngoài trần, chính xác và né theo trùng sinh, save cũ trả điểm một lần.
using System.Linq;
using LacKiem.Bot;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class TiemNangServerTests
    {
        static Game Make(int lvl, string sect = null, string branch = "")
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Lvl = lvl; c.AttrPts = Chars.TotalPotential(lvl, 0);
            if (sect != null) { c.Sect = sect; c.Branch = branch; }
            return new Game(c, 1);
        }

        [Test]
        public void TrenCap99MoiCapBangCap99()
        {
            // Chủ dự án chốt 02/01/2027: mỗi cấp trên 99 nhận bằng cấp 99 (12) cộng ⌊0,5 × số lần trùng sinh⌋
            Assert.AreEqual(744 + 26 * 12, Chars.TotalPotential(125, 0));
            Assert.AreEqual(744 + 11 * 12, Chars.TotalPotential(110, 1));
            Assert.AreEqual(744 + 26 * 12 + 124 * 2, Chars.TotalPotential(125, 5));
        }

        [Test]
        public void BaiSuGocVeMot()
        {
            var g = Make(10); var c = g.C;
            Assert.IsFalse(Chars.Goc1(c), "Tân Thủ giữ điểm khởi đầu 5/4/4/5/2");
            g.TestBoost("thieulam", null);
            Assert.IsTrue(Chars.Goc1(c), "bái sư tẩy gốc về 1");
            Assert.AreEqual(15, Chars.FreeStart(c));
            Assert.AreEqual(Chars.TotalPotential(c.Lvl, 0) + g.TlAttrBonus() + 15, c.AttrPts + g.AttrSpent(), 1e-9, "15 điểm khởi đầu thành điểm tự do");
        }

        [Test]
        public void TranPhanDiemSoVoiGoc()
        {
            var g = Make(99, "thieulam", Skills.BranchesOf("thieulam").FirstOrDefault()?.Id ?? ""); var c = g.C;
            c.Mats[Chars.K_GOC1] = 1; c.Attr = Chars.EmptyAttr(); c.AttrPts = g.PotTotal();
            g.AddAttr("coluc", 400);
            Assert.AreEqual(349, c.Attr["coluc"], "gốc 1 + 349 = trần 350");
            Assert.AreEqual(0, g.AllocRoom("coluc"));
        }

        [Test]
        public void TayDiemLanDauCongMuoiLam()
        {
            var g = Make(20); var c = g.C; g.AddAttr("coluc", 10); double pts = c.AttrPts;
            Assert.IsTrue(g.ResetAttrs());
            Assert.AreEqual(pts + 10 + 15, c.AttrPts, "tẩy như ResetProperty: trả điểm đã phân và 15 điểm khởi đầu");
            g.AddAttr("coluc", 1); Assert.IsTrue(g.ResetAttrs());
            Assert.AreEqual(pts + 25, c.AttrPts, "lần tẩy sau không cộng thêm");
        }

        [Test]
        public void HePhaiNgoaiTran()
        {
            // Nhánh đầu tiên có hệ phái cộng Sức mạnh ở cấp 99 (Thiếu Lâm Tục Gia 20/10/0/50/0 ở faction_bounce.txt)
            var pick = Skills.JOINABLE.SelectMany(s => Skills.BranchesOf(s).Select(b0 => (s, b0.Id))).First(x => Jx2Combat.Bounce(x.Id, 99, 0) > 0);
            var g = Make(99, pick.s, pick.Id); var c = g.C;
            double b = Jx2Combat.Bounce(c.Branch, c.Lvl, 0);
            c.Mats[Chars.K_GOC1] = 1; c.Attr = Chars.EmptyAttr(); c.AttrPts = 0; double cap = KinhMach.AttrCap(c);
            // Chính xác tăng ACC_PT mỗi điểm thuộc tính tổng: đo một điểm bằng chênh 10 điểm dưới trần, rồi so gốc đúng trần (cộng b) với gốc vượt trần
            double Acc(double coluc) { c.Attr["coluc"] = coluc; return Chars.CalcStats(c).AccR; }
            double x1 = cap - 1 - b, per = (Acc(x1) - Acc(x1 - 10)) / 10;
            Assert.Greater(per, 0);
            Assert.AreEqual(b * per, Acc(5000) - Acc(x1), 1e-6, "gốc chạm trần rồi mới cộng hệ phái: tổng tới trần + hệ phái");
        }

        [Test]
        public void ChinhXacNeTheoTrungSinh()
        {
            var g = Make(60); var c = g.C;
            var s0 = Chars.CalcStats(c); c.Rebirth = 2; var s2 = Chars.CalcStats(c); c.Rebirth = 9; var s9 = Chars.CalcStats(c);
            c.Rebirth = 12; var s12 = Chars.CalcStats(c);
            // Cột điểm, trần phân điểm đổi theo trùng sinh nhưng điểm đã phân giữ nguyên nên chênh lệch chỉ là phần chuyển sinh
            Assert.AreEqual(2 * Jx2Combat.ACC_TL, s2.AccR - s0.AccR, 1e-6);
            Assert.AreEqual(2 * Jx2Combat.DODGE_TL, s2.DodgeR - s0.DodgeR, 1e-6);
            // Trùng sinh vô hạn (chủ dự án chốt 30/12/2026 bỏ trần 5 lần): lần thứ 9, thứ 12 vẫn cộng đủ +85 chính xác, +100 né mỗi lần
            Assert.AreEqual(9 * Jx2Combat.DODGE_TL, s9.DodgeR - s0.DodgeR, 1e-6, "lần trùng sinh thứ 6–9 vẫn cộng né");
            Assert.AreEqual(12 * Jx2Combat.ACC_TL, s12.AccR - s0.AccR, 1e-6, "trùng sinh 12 lần vẫn cộng chính xác");
            Assert.AreEqual(12 * Jx2Combat.DODGE_TL, s12.DodgeR - s0.DodgeR, 1e-6, "trùng sinh 12 lần vẫn cộng né");
        }

        [Test]
        public void SaveCuTraDiemMotLan()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Lvl = 110; c.Sect = "thieulam"; c.Branch = Skills.BranchesOf("thieulam").FirstOrDefault()?.Id ?? "";
            c.Mats[Chars.K_POT_JX2] = 1; c.Attr["coluc"] = 300; c.Attr["thechat"] = 200; c.AttrPts = 0;
            var g = new Game(c, 1);
            Assert.IsTrue(Chars.Goc1(c), "đã bái sư thì gốc về 1");
            Assert.IsTrue(Attrs.ATTR_IDS.All(k => c.Attr[k] == 0), "trả lại mọi điểm đã phân");
            Assert.AreEqual(744 + 11 * 12 + 15 + g.TlAttrBonus(), c.AttrPts, "tổng theo bảng tới cấp 110 cộng 15 điểm khởi đầu");
            Assert.AreEqual(1, c.Mats[Chars.K_POT_C], "tổng đã theo luật trùng sinh vô hạn, không chỉnh thêm");
            g.AddAttr("coluc", 10); new Game(c, 1);
            Assert.AreEqual(10, c.Attr["coluc"], "chỉ trả một lần");
        }

        [Test]
        public void SaveCuDoiLuatTrungSinhMotLan()
        {
            // Save đã qua luật 27/12/2026. Chưa trùng sinh, cấp 105, đủ 744 điểm theo luật cũ: nhận thêm 6 cấp × 12, điểm đã phân giữ nguyên
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Lvl = 105;
            c.Mats[Chars.K_POT_JX2] = 1; c.Mats[Chars.K_POT_B] = 1; c.Attr["coluc"] = 300; c.AttrPts = 444;
            new Game(c, 1);
            Assert.AreEqual(444 + 6 * 12, c.AttrPts); Assert.AreEqual(300, c.Attr["coluc"], "điểm đã phân giữ nguyên");
            new Game(c, 1);
            Assert.AreEqual(444 + 6 * 12, c.AttrPts, "chỉ chỉnh một lần");
            // Trùng sinh 5, cấp 99, đủ 1.285 điểm theo cột Phục Sinh 5 cũ: tổng mới 744 + 98 × 2 + 50 = 990 thấp hơn nên tẩy lại
            var e = Chars.SimChar("Cũ", BotConfig.DefaultBot()); e.Lvl = 99; e.Rebirth = 5;
            e.Mats[Chars.K_POT_JX2] = 1; e.Mats[Chars.K_POT_B] = 1; e.Attr["coluc"] = 600; e.AttrPts = 685;
            new Game(e, 1);
            Assert.AreEqual(0, e.Attr["coluc"], "tẩy lại"); Assert.AreEqual(744 + 98 * 2 + 50, e.AttrPts);
            // Nhân vật mới qua bước chỉnh lúc nạp đầu thì không chỉnh thêm khi lên quá 99 sau đó
            var d = Chars.SimChar("Mới", BotConfig.DefaultBot()); var g = new Game(d, 1); d.Lvl = 105; double pts = d.AttrPts; new Game(d, 1);
            Assert.AreEqual(pts, d.AttrPts, "nhân vật mới không bị chỉnh");
        }

        [Test]
        public void BatBaoTayTuy()
        {
            var g = Make(20); var c = g.C; g.AddAttr("coluc", 10); g.AddAttr("thechat", 5); double pts = c.AttrPts;
            c.Mats[Shops.MatKey(MonPhoBan.BAT_BAO_TAY_TUY, true)] = 2;
            Assert.IsNull(g.UseGoodsWhy(MonPhoBan.BAT_BAO_TAY_TUY)); Assert.IsTrue(g.UseGoods(MonPhoBan.BAT_BAO_TAY_TUY));
            Assert.AreEqual(pts + 15 + 15, c.AttrPts, "trả 15 điểm đã phân và 15 điểm khởi đầu khi gốc về 1");
            Assert.IsTrue(Chars.Goc1(c) && Attrs.ATTR_IDS.All(k => c.Attr[k] == 0));
            Assert.IsNotNull(g.UseGoodsWhy(MonPhoBan.BAT_BAO_TAY_TUY), "chưa phân lại thì không cần dùng");
            Assert.IsTrue(SuKienThang.AWARD2.Any(a => a.Id == MonPhoBan.BAT_BAO_TAY_TUY), "thưởng bảng 2 Sự kiện tháng");
        }
    }
}
