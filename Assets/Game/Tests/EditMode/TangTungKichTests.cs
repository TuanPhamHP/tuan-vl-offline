// Lên tầng chiêu theo từng kích sát thương (chủ dự án báo 31/12/2026): cầm khúc, Bích Hải của Nga My Tục Gia và vũ đạo của Thúy Yên Vũ Tiên
// sinh nhiều kích, kích nào cũng có xác suất lên tầng 2, 3, không còn gieo một lần lúc tung rồi cả khúc cùng lên hay cùng không.
using System.Linq;
using System.Reflection;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class TangTungKichTests
    {
        static readonly MethodInfo ZONE_KICH = typeof(Game).GetMethod("ZoneKich", BindingFlags.NonPublic | BindingFlags.Instance);

        [Test]
        public void ChieuNhieuKichCuaHaiNhanhGieoTungKich()
        {
            // Cầm khúc, Bích Hải (3 nhịp), vũ đạo đánh: gieo từng kích
            foreach (var id in new[] { "jx91", "jx93", "jx95", "jx97", "jx100", "jx101", "jx406", "jx988", "jx1167", "jx1169", "jx1171", "jx1173", "jx1176" })
                Assert.IsTrue(Skills.UpPerHit(Skills.At(Skills.SKILL[id], 7)), id);
            // Phần Cầm Chử Hạc Quyết một kích, điệu cổ vũ Thiên Hỏa Diễm Dương (tăng sức), khúc không có tầng: gieo như cũ hoặc không gieo
            foreach (var id in new[] { "jx99", "jx1174", "jx102", "jx1196" })
                Assert.IsFalse(Skills.UpPerHit(Skills.At(Skills.SKILL[id], 7)), id);
            // Nhánh khác giữ luật cũ (gieo một lần lúc tung, tầng thay thức cuối)
            foreach (var s in Skills.SKILL.Values().Where(s => s.Ups != null && s.Branch != null && !Skills.UP_EACH.Contains(s.Branch)))
                Assert.IsFalse(Skills.UpPerHit(s), s.Id);
            Assert.AreEqual(7, Skills.At(Skills.SKILL["jx91"], 7).AtLv);
        }

        [Test]
        public void MoiNhipKhucGieoTangRieng()
        {
            // Tùy ý Khúc cấp 7: tầng Cao Sơn Lưu Thủy 15% mỗi kích, hệ số gấp 1,154
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5); g.Events.Clear();
            var p = g.Player; var sd = Skills.At(Skills.SKILL["jx91"], 7); double p2 = sd.Ups[0].At(7) + p.St.Tier2;
            var z = new Zone { Id = 999, X = p.X, Y = p.Y, R = sd.Radius, Dur = 15, Every = 0.5, Owner = p.Id, Skill = sd, Coef = 2, Friendly = true, Follow = p.Id };
            int n = 2000, up = 0;
            for (int i = 0; i < n; i++)
            {
                var (ks, kc) = ((SkillDef, double))ZONE_KICH.Invoke(g, new object[] { z, p });
                if (ReferenceEquals(ks, sd)) { Assert.AreEqual(2, kc, 1e-9); continue; }
                up++; Assert.AreEqual(2 * 1.154, kc, 1e-9, "kích lên tầng nhân K của tầng");
                Assert.IsFalse(ks.UseAR, "kích tầng dùng cờ trúng trượt của chiêu con");
            }
            // Số kích lên tầng theo xác suất mỗi kích, không phải 0 hay cả 2000
            Assert.AreEqual(p2 * n, up, 4 * System.Math.Sqrt(n * p2 * (1 - p2)), $"{up}/{n} kích lên tầng, xác suất mỗi kích {p2}");
            // Mỗi kích lên tầng của người chơi hiện tên tầng
            Assert.AreEqual(up, g.Events.OfType<SkillUpEvent>().Count(e => e.Name == "Cao Sơn Lưu Thủy"));
        }

        [Test]
        public void TungChieuNhieuKichKhongGieoTangLucTung()
        {
            // Tung Tùy ý Khúc nhiều lần: không còn sự kiện lên tầng lúc tung (trước đây gieo một lần rồi cả khúc cùng tầng)
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5); g.StartTest("ngami", "jx9"); g.Events.Clear();
            // Thử võ công: mọi chiêu cấp tối đa, không hồi chiêu. Tấu năm khúc (mỗi khúc 30 nhịp, tầng 15% mỗi nhịp)
            int ups = 0;
            for (int k = 0; k < 5; k++)
            {
                Assert.AreEqual("ok", g.Cast("jx91"), "lần tung " + k);
                Assert.AreEqual(0, g.Events.OfType<SkillUpEvent>().Count(), "lúc tung không gieo tầng");
                for (int i = 0; i < 400 && g.Playing != null; i++) g.Tick(0.05);
                ups += g.Events.OfType<SkillUpEvent>().Count(); g.Events.Clear();
            }
            // 150 nhịp × 15% ≈ 22 kích lên tầng; gieo một lần mỗi khúc thì tối đa 5 sự kiện
            Assert.Greater(ups, 8, "mỗi nhịp khúc gieo tầng riêng");
        }
    }
}
