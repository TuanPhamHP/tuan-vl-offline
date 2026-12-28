// Cổng danh vọng khi học võ công (docs/thiet-ke/danh-vong.md mục 10, chủ dự án bật ngày 28/12/2026): thế giới JX2 như server, võ công cấp 55
// cần 3.000, cấp 80 cần 10.000 danh vọng chung, chỉ so không trừ; save cũ đã học thì giữ chiêu, chỉ lên cấp tiếp mới cần đủ.
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Save;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class CongDanhVongChieuTests
    {
        const double DT = 0.05, NOW = 1797000000000;
        bool jx2Was;
        [SetUp] public void Jx2() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;

        [Test]
        public void CongDanhVongVoCong55Va80()
        {
            // Mốc server: mọi võ công cấp 55 đòi 3.000, cấp 80 đòi 10.000; chiêu thường theo bảng sư phụ server (SkillFameJx2), chiêu mật tịch không đòi
            Assert.AreEqual(3000, Points.FameNeed(Skills.SKILL["jx145"]), "Chân Võ Thất Tiệt Kiếm (cấp 55)");
            Assert.AreEqual(10000, Points.FameNeed(Skills.SKILL["jx146"]), "Vô Thượng Thái Cực Kiếm (cấp 80)");
            Assert.AreEqual(10000, Points.FameNeed(Skills.SKILL["jx89"]), "Vạn Tướng Thần Công (cấp 80, không phải chiêu sát khí)");
            Assert.AreEqual(SkillFameJx2.ON ? 1000 : 0, Points.FameNeed(Skills.SKILL["jx144"]), "Bát Quái Kiếm Khí (cấp 48): server đòi 1.000 (vòng A11, theo cờ)");
            Assert.AreEqual(0, Points.FameNeed(Skills.SKILL["jx978"]), "chiêu mật tịch không học ở sư phụ");
            int n55 = 0, n80 = 0;
            foreach (var kv in Skills.SKILL)
            {
                var sd = kv.Value; if (sd.Book || sd.Km || !SkillsJx2.IsJx(sd.Branch)) continue;
                double f = Points.FameNeed(sd);
                if (sd.Unlock == 55) { n55++; Assert.AreEqual(3000, f, sd.Id); } else if (sd.Unlock == 80) { n80++; Assert.AreEqual(10000, f, sd.Id); }
                else Assert.AreEqual(SkillFameJx2.ON && SkillFameJx2.FAME.TryGetValue(sd.Id, out var sf) ? sf : 0, f, sd.Id);
            }
            Assert.AreEqual(14, n55, "14 võ công cấp 55 như bảng sư phụ server"); Assert.AreEqual(22, n80, "21 võ công cấp 80 của server cộng Thiên Ảnh Tuyệt Sát (Nhậm Hiệp)");

            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Lvl = 80; c.Sect = "vodang"; c.Branch = "daogia"; c.Xp = 1e12; c.Money = 1e12;
            c.Skills = new JsMap<double> { [Skills.Basic("vodang", "daogia").Id] = 1, ["jx139"] = 5 };
            var g = new Game(c, 3); g.Refresh();
            c.Fame = 2999; Assert.AreEqual("fame", g.LearnWhy("jx145")); Assert.IsFalse(g.Learn("jx145"));
            Assert.AreEqual("Cần 3.000 danh vọng, đang có 2.999.", g.FameWhy(Skills.SKILL["jx145"]));
            c.Fame = 3000; Assert.IsNull(g.LearnWhy("jx145")); Assert.IsNull(g.FameWhy(Skills.SKILL["jx145"]));
            Assert.IsTrue(g.Learn("jx145")); Assert.AreEqual(1, c.Skills["jx145"]); Assert.AreEqual(3000, c.Fame, "danh vọng chỉ so, không trừ");
            var ult = Skills.SKILL["jx146"]; foreach (var kv in ult.Req) c.Skills[kv.Key] = kv.Value;
            c.Fame = 9999; Assert.AreEqual("fame", g.LearnWhy("jx146")); c.Fame = 10000; Assert.IsNull(g.LearnWhy("jx146"));
        }

        [Test]
        public void CongDanhVongChieuThuongKhiBat()
        {
            // Vòng A11: chiêu thường đòi đúng cột danh vọng của bảng sư phụ server khi bật SkillFameJx2.ON
            bool was = SkillFameJx2.ON; SkillFameJx2.ON = true;
            try
            {
                Assert.AreEqual(1000, Points.FameNeed(Skills.SKILL["jx144"]), "Bát Quái Kiếm Khí (cấp 48)");
                Assert.AreEqual(60, Points.FameNeed(Skills.SKILL["jx127"]), "Lưu Quang Kiếm Pháp (cấp 15)");
                Assert.AreEqual(0, Points.FameNeed(Skills.SKILL["jx125"]), "Võ Đang Kiếm Kinh (cấp 10): server không đòi");
                Assert.AreEqual(3000, Points.FameNeed(Skills.SKILL["jx145"]), "võ công cấp 55 giữ 3.000");
                Assert.AreEqual(0, Points.FameNeed(Skills.SKILL["jx978"]), "chiêu mật tịch không đòi");
                var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Lvl = 30; c.Sect = "vodang"; c.Branch = "daogia"; c.Xp = 1e12; c.Money = 1e12;
                c.Skills = new JsMap<double> { [Skills.Basic("vodang", "daogia").Id] = 1, ["jx125"] = 1, ["jx126"] = 3 };
                var g = new Game(c, 3); g.Refresh();
                c.Fame = 59; Assert.AreEqual("fame", g.LearnWhy("jx127")); Assert.AreEqual("Cần 60 danh vọng, đang có 59.", g.FameWhy(Skills.SKILL["jx127"]));
                c.Fame = 60; Assert.IsNull(g.LearnWhy("jx127")); Assert.IsTrue(g.Learn("jx127")); Assert.AreEqual(60, c.Fame, "danh vọng chỉ so, không trừ");
            }
            finally { SkillFameJx2.ON = was; }
        }

        [Test]
        public void SaveCuDaHocChieuGiuNguyen()
        {
            // Save cũ học chiêu cấp 55, 80 lúc chưa có cổng: nạp lại vẫn còn nguyên cấp chiêu; chỉ lên cấp tiếp mới cần đủ danh vọng
            var c = Chars.SimChar("Cũ", BotConfig.DefaultBot()); c.Lvl = 80; c.Sect = "vodang"; c.Branch = "daogia"; c.Xp = 1e12; c.Money = 1e12; c.Fame = 510;
            c.Skills = new JsMap<double> { [Skills.Basic("vodang", "daogia").Id] = 1, ["jx139"] = 5, ["jx145"] = 3, ["jx146"] = 2 };
            var m = SaveFile.Parse(SaveFile.Serialize(c), NOW); Assert.IsNotNull(m);
            var g = new Game(m, 3); g.Refresh();
            for (int i = 0; i < 200; i++) { g.Tick(DT); g.Events.Clear(); }
            Assert.AreEqual(3, m.Skills["jx145"]); Assert.AreEqual(2, m.Skills["jx146"]);
            Assert.AreEqual("fame", g.LearnWhy("jx145"), "lên cấp tiếp cần 3.000 danh vọng"); Assert.IsFalse(g.Learn("jx145")); Assert.AreEqual(3, m.Skills["jx145"]);
            Assert.IsTrue(g.MySkills.Exists(s => s.Id == "jx145"), "chiêu vẫn dùng được");
        }
    }
}
