// Thi Bộc Đại Pháp nổ cương thi của chính mình (SkillDef.NeedPet, JX2 imme_npc_corpse_clear; chủ dự án báo 02/01/2027 chiêu nổ không cần xác thi)
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class ThiBocTests
    {
        const double DT = 0.05;
        [SetUp] public void Jx2() => World.JX2_ONLY = true;
        [TearDown] public void Old() => World.JX2_ONLY = false;

        [Test]
        public void CanCuongThiMoiNoDuoc()
        {
            Assert.IsTrue(Skills.SKILL["jx369"].NeedPet, "Thi Bộc Đại Pháp cần cương thi");
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot(), "tho"); var g = new Game(c, 5); Assert.IsTrue(g.TestBoost("ngudoc", "jx20")); g.Refresh();
            // Thử võ công: hình nhân gỗ đứng quanh làm mục tiêu
            g.StartTest("ngudoc", "jx20"); var dummy = g.Mobs.First(m => m.Hp > 0);
            Assert.AreEqual("pet", g.CanCast("jx369"), "chưa gọi cương thi thì không nổ được");
            // Gọi cương thi (Thao Thi Thuật) rồi nổ: vụ nổ đặt ở chỗ con cương thi, con đó mất
            Assert.AreEqual("ok", g.CanCast("jx367"), "Thao Thi Thuật"); string r = g.Cast("jx367"); Assert.AreEqual("ok", r, "gọi cương thi: " + r);
            for (int i = 0; i < 3 / DT; i++) { g.Tick(DT); g.Events.Clear(); }
            int pets = g.Pets.Count(x => x.Hp > 0); Assert.Greater(pets, 0, "có cương thi");
            g.Cds["jx369"] = 0; Assert.AreEqual("ok", g.CanCast("jx369"));
            var pet = g.Pets.First(x => x.Hp > 0); g.Player.Mp = g.Player.St.MpMax;
            dummy.X = g.Player.X + 2; dummy.Y = g.Player.Y; Assert.AreEqual("ok", g.Cast("jx369", dummy));
            for (int i = 0; i < 3 / DT; i++) { g.Tick(DT); g.Events.Clear(); }
            Assert.AreEqual(pets - 1, g.Pets.Count(x => x.Hp > 0), "nổ mất một con cương thi");
        }
    }
}
