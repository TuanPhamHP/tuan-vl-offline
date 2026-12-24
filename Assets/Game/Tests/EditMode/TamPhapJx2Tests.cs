// Tâm pháp theo đúng mô tả và trị số từng cấp của JX2 (SkillDef.PassiveLv, Lines; chủ dự án 24/12/2026 báo Dương Gia Cung Tâm Pháp,
// Cung Pháp Tổng quyết sai mô tả và hiệu quả từng tầng). Số lấy từ timeline server JX2 (route-18.json).
using LacKiem.Data;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class TamPhapJx2Tests
    {
        [Test]
        public void DuongGiaCungTamPhapDungTungCap()
        {
            var s = Skills.SKILL["jx733"];
            double[] haste = { 0.15, 0.17, 0.19, 0.21, 0.23, 0.26, 0.28, 0.30, 0.32, 0.35 }, crit = { 0.01, 0.02, 0.04, 0.05, 0.07, 0.08, 0.10, 0.11, 0.13, 0.15 };
            for (int l = 1; l <= 10; l++)
            {
                var p = Skills.At(s, l).Passive;
                Assert.AreEqual(haste[l - 1], p["haste"], 1e-9, "tốc đánh cấp " + l); Assert.AreEqual(crit[l - 1], p["crit"], 1e-9, "chí mạng cấp " + l);
                Assert.IsFalse(p.Has("hpRegenP") || p.Has("mpRegen"), "bỏ hồi phục giả");
            }
            Assert.AreEqual(10, s.Lines.Length); Assert.AreEqual(s.Lines.Length, s.LineVals.Length); Assert.AreEqual(s.Lines.Length, s.LineOn.Length);
            Assert.AreEqual(80, s.LineVals[1][9], "ngồi thiền hồi 80 sinh lực ở cấp 10"); Assert.IsFalse(s.LineOn[1], "ngồi thiền chưa có cơ chế");
            Assert.IsTrue(s.LineOn[3] && s.LineOn[4], "tốc đánh, chí mạng có tác dụng");
        }

        [Test]
        public void CungPhapTongQuyetDungTungCap()
        {
            var s = Skills.SKILL["jx734"];
            double[] dmg = { 10, 13, 16, 20, 23, 26, 30, 33, 36, 40 };
            for (int l = 1; l <= 10; l++) { var p = Skills.At(s, l).Passive; Assert.AreEqual(dmg[l - 1], p["dmg"], 1e-9, "sát thương cung cấp " + l); Assert.AreEqual(0.05, p["dodgeP"], 1e-9); }
            Assert.AreEqual(3, s.Lines.Length); StringAssert.Contains("{0}", s.Lines[1]);
            Assert.AreEqual(0.2, Skills.At(s, 1).PassiveK["dmg.phanxa"], 1e-9, "phần theo Thân pháp giữ nguyên");
        }
    }
}
