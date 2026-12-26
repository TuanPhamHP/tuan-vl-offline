// Tẩy điểm tiềm năng miễn phí dưới cấp 30 (chủ dự án 24/12/2026; trước đó chỉ khi chưa vào phái, chốt 19/12/2026): Game.ResetAttrs,
// Game.ResetAttrsWhy.
using System.Linq;
using LacKiem.Bot;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class AttrResetTests
    {
        /// <summary>Tân Thủ ở cấp cho trước, có đủ điểm tiềm năng của cấp đó và chưa cộng điểm nào</summary>
        static Game Fresh(double lvl)
        {
            var c = Chars.SimChar("Tân Thủ", BotConfig.DefaultBot(), "tho"); c.Lvl = lvl; c.AttrPts = Chars.TotalPotential(lvl, 0);
            var g = new Game(c, 5); g.Refresh(); g.Player.Hp = g.Player.St.HpMax; g.Player.Mp = g.Player.St.MpMax; return g;
        }

        [Test]
        public void TayDiemTraLaiMoiDiem()
        {
            var g0 = Fresh(8); var g = Fresh(8); var c = g.C; double all = c.AttrPts;
            Assert.IsTrue(all > 0, "cấp 8 mà không có điểm tiềm năng");
            Assert.IsTrue(g.ResetAttrsWhy() != null && !g.ResetAttrs(), "chưa cộng điểm nào mà vẫn cho tẩy");
            g.AddAttr(Attrs.ATTR_IDS[0], 5); g.AddAttr(Attrs.ATTR_IDS[1], 3); g.AddAttr(Attrs.ATTR_IDS[2], c.AttrPts);
            Assert.IsTrue(c.AttrPts == 0 && g.AttrSpent() == all, "cộng điểm sai");
            g.Player.Hp = g.Player.St.HpMax; g.Player.Mp = g.Player.St.MpMax;
            Assert.IsNull(g.ResetAttrsWhy(), "Tân Thủ đã cộng điểm mà không cho tẩy");
            double rev = g.Rev; g.Events.Clear();
            Assert.IsTrue(g.ResetAttrs(), "không tẩy được");
            // Lần tẩy đầu như ResetProperty của JX2: gốc về 1, 15 điểm khởi đầu cũng thành điểm tự do (docs/thiet-ke/tiem-nang.md mục 3)
            Assert.AreEqual(all + 15, c.AttrPts, "chưa trả đủ điểm"); Assert.IsTrue(c.Attr.Values().All(v => v == 0), "còn điểm đã cộng");
            Assert.IsTrue(g.Rev > rev, "không tăng Rev"); Assert.IsTrue(g.Events.Any(e => e is LacKiem.Core.LogEvent), "không ghi nhật ký");
            // Chỉ số khớp nhân vật mới cùng cấp có gốc 1 (chưa phân 15 điểm khởi đầu); sinh lực, nội lực không vượt mức tối đa mới
            g0.C.Mats[Chars.K_GOC1] = 1; g0.Refresh();
            var a = g.Player.St; var b = g0.Player.St;
            Assert.IsTrue(a.HpMax == b.HpMax && a.MpMax == b.MpMax && a.Patk == b.Patk && a.Matk == b.Matk && a.Pdef == b.Pdef && a.Mdef == b.Mdef, "chỉ số sau tẩy khác nhân vật mới cùng cấp");
            Assert.AreEqual(Chars.Power(b, 8, "ngoai"), Chars.Power(a, 8, "ngoai"), "lực chiến sau tẩy khác nhân vật mới cùng cấp");
            Assert.IsTrue(g.Player.Hp <= a.HpMax && g.Player.Mp <= a.MpMax && g.Player.Hp > 0, "sinh lực, nội lực vượt mức tối đa mới");
            // Tẩy không giới hạn số lần; lần hai khi chưa cộng lại thì không làm gì
            rev = g.Rev; Assert.IsTrue(!g.ResetAttrs() && g.Rev == rev && c.AttrPts == all + 15, "tẩy lần hai khi chưa cộng mà vẫn đổi state");
            g.AddAttr("phanxa", 4); Assert.IsTrue(g.ResetAttrs() && c.AttrPts == all + 15, "không tẩy được lần nữa");
        }

        [Test]
        public void VaoPhaiDuoiCap30VanTayTuCap30ThiKhong()
        {
            var g = Fresh(Skills.SECT_JOIN_LVL); var c = g.C;
            g.GoNpc("sugia");
            for (int i = 0; i < 400 && !g.Near("sect"); i++) { g.Tick(0.05); g.Events.Clear(); }
            Assert.IsTrue(g.JoinSect("vodang"), "không bái sư được Võ Đang");
            g.AddAttr(Attrs.ATTR_IDS[0], 5);
            Assert.IsNull(g.ResetAttrsWhy(), "đã vào phái mà dưới cấp 30 thì vẫn tẩy miễn phí");
            Assert.IsTrue(g.ResetAttrs() && c.Attr[Attrs.ATTR_IDS[0]] == 0);
            // Cấp 29 còn tẩy, cấp 30 thì thôi
            c.Lvl = Attrs.FREE_RESET_LVL - 1; g.AddAttr(Attrs.ATTR_IDS[0], 5); Assert.IsNull(g.ResetAttrsWhy(), "cấp 29 vẫn tẩy được");
            c.Lvl = Attrs.FREE_RESET_LVL; double pts = c.AttrPts, v = c.Attr[Attrs.ATTR_IDS[0]], rev = g.Rev;
            Assert.IsTrue(g.ResetAttrsWhy() != null && !g.ResetAttrs(), "từ cấp 30 mà vẫn tẩy miễn phí");
            Assert.IsTrue(c.AttrPts == pts && c.Attr[Attrs.ATTR_IDS[0]] == v && v == 5 && g.Rev == rev, "bị từ chối mà state vẫn đổi");
        }

        [Test]
        public void DangThuVoCongThiKhongTay()
        {
            var g = Fresh(8); var c = g.C; g.AddAttr(Attrs.ATTR_IDS[0], 5);
            g.StartTest("vodang");
            Assert.IsTrue(g.ResetAttrsWhy() != null && !g.ResetAttrs(), "đang thử võ công mà vẫn tẩy");
            g.EndTest();
            Assert.IsTrue(c.Sect == "tanthu" && c.Attr[Attrs.ATTR_IDS[0]] == 5, "thoát thử mà nhân vật không như cũ");
            Assert.IsTrue(g.ResetAttrs() && c.Attr[Attrs.ATTR_IDS[0]] == 0, "thoát thử rồi mà không tẩy được");
        }
    }
}
