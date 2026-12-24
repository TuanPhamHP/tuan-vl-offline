// Chiêu mọi phái theo đúng số từng cấp và mô tả của JX2 (chủ dự án 24/12/2026: "các phái khác cũng sai về chiêu thức", các chiêu còn
// ảnh hưởng bởi tiềm năng). Bảng SkillDef.LvTab và mô tả SkillDescJx2 sinh bởi Tools/Jx2Gen/gen_skills.py.
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using LacKiem.Core;
using LacKiem.Bot;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class ChieuJx2TheoCapTests
    {
        [Test]
        public void MoiKhoaLvTabDeuDatDuoc()
        {
            int n = 0;
            foreach (var s in Skills.SKILLS)
            {
                if (s.LvTab == null) continue;
                var r = Skills.At(s, 1).CloneDef();
                foreach (var kv in s.LvTab)
                {
                    Assert.IsTrue(kv.Value != null && kv.Value.Length == (int)s.Max.Value, $"{s.Id} {kv.Key}: đủ {s.Max} cấp");
                    Assert.IsTrue(Skills.SetLv(r, kv.Key, kv.Value[0]), $"{s.Id}: khóa {kv.Key} chưa hỗ trợ");
                    n++;
                }
            }
            Assert.Greater(n, 100, "có bảng theo cấp");
        }

        [Test]
        public void SkillAtLayDungSoTungCap()
        {
            // Thất Tinh Quyết: phần theo Thân pháp, Linh hoạt đúng số script server từng cấp (0,33 → 0,66; bản client là 0,33 → 0,72)
            var s = Skills.SKILL["jx152"];
            double[] k = { 0.33, 0.38, 0.44, 0.49, 0.55, 0.6, 0.66 };
            for (int l = 1; l <= 7; l++) Assert.AreEqual(k[l - 1], Skills.At(s, l).AttrK["cambien"], 1e-9, "Linh hoạt cấp " + l);
            Assert.AreEqual(0.778, Skills.At(s, 2).Cast, 1e-9, "cấp 2 còn động tác ngắn"); Assert.AreEqual(1.333, Skills.At(s, 3).Cast, 1e-9);
            // Bắc Đẩu Thất Tinh trận: tốc xuất chiêu 10% tới cấp 6, cấp 7 mới 15% (trước nội suy thẳng 10 → 15%)
            var b = Skills.SKILL["jx155"];
            Assert.AreEqual(0.1, Skills.At(b, 6).Buff.Haste.Value, 1e-9); Assert.AreEqual(0.15, Skills.At(b, 7).Buff.Haste.Value, 1e-9);
        }

        static Func<string, double> Pts(double linhHoat) => k => k == "cambien" ? linhHoat : 0;

        [Test]
        public void ButPhapTheoLinhHoatNhuJx2()
        {
            // Ảnh JX2 của chủ dự án: Linh hoạt 160 + 39 ra 89 điểm, 375 + 39 ra 132 điểm (50 + 20% Linh hoạt, bỏ phần lẻ)
            var d = SkillText.Jx2Desc("jx148"); Assert.NotNull(d);
            var lo = SkillText.Jx2Lines(d, 10, Pts(199)); var hi = SkillText.Jx2Lines(d, 10, Pts(414));
            Assert.AreEqual("Tỷ lệ lĩnh hội ảnh hưởng Linh hoạt 80%", lo[0]);
            Assert.AreEqual("Tăng sát thương bút 89 điểm", lo[1]); Assert.AreEqual("Tăng sát thương bút 132 điểm", hi[1]);
            Assert.AreEqual("(Hiệu quả liên quan Linh hoạt)", lo[2]);
            Assert.AreEqual("Tỷ lệ lĩnh hội ảnh hưởng Linh hoạt 70%", SkillText.Jx2Lines(d, 9, Pts(0))[0], "cấp 9 theo mốc gãy 70 → 80");
            // Lõi cộng đúng số đó vào lực đánh: 50 điểm và 0,2 mỗi điểm Linh hoạt
            var p = Skills.At(Skills.SKILL["jx148"], 10);
            Assert.AreEqual(50, p.Passive["dmg"], 1e-9); Assert.AreEqual(0.2, p.PassiveK["dmg.cambien"], 1e-9);
        }

        [Test]
        public void KhangKhongCheTheoChieuJx2()
        {
            // Thiên Cân Hạp (Cái Bang Tĩnh Y): "bản thân bị đánh lui giảm 10% → 28%" thành kháng đánh lui của tâm pháp
            var c = Chars.SimChar("Kháng", BotConfig.DefaultBot()); c.Sect = "caibang"; c.Branch = "jx11"; c.Lvl = 60;
            c.Skills = new JsMap<double> { ["jxb11"] = 1 };
            Assert.AreEqual(0, Chars.CalcStats(c).CcKnock, 1e-9);
            c.Skills["jx106"] = 7;
            Assert.AreEqual(0.28, Chars.CalcStats(c).CcKnock, 1e-9, "Thiên Cân Hạp cấp 7");
            // Thái Ất Tiêu Diêu Công: kháng đánh lui và định thân 2% → 10% theo JX2 (không nâng sàn cấp 1)
            var t = Skills.SKILL["jx149"];
            Assert.AreEqual(0.02, Skills.At(t, 1).Buff.CcRoot.Value, 1e-9); Assert.AreEqual(0.1, Skills.At(t, 5).Buff.CcKnock.Value, 1e-9);
            // Khí Hóa Du Long (tâm pháp) có kháng choáng 5% → 35%; trường tăng sức có chữ ở bảng Võ công
            var kh = Skills.SKILL["jx1063"];
            Assert.AreEqual(0.35, Skills.At(kh, Skills.MaxLv(kh)).Passive["ccStun"], 1e-9);
            Assert.IsTrue(SkillText.BuffLines(new Buff { CcStun = 0.1 }).Exists(x => x.StartsWith("kháng choáng")));
        }

        [Test]
        public void DoiDonThuongTheoTangSuc()
        {
            // Long Trảo Thủ (JX2 state_convert_common_attack = 192 × 65536 + cấp): đang có tăng sức thì đòn thường thành chiêu 192 ở cấp của
            // Long Trảo Thủ, trảo nội công 75% → 135% lực đánh; hết tăng sức thì về đòn thường
            var c = Chars.SimChar("Long Trảo", BotConfig.DefaultBot()); c.Sect = "thieulam"; c.Branch = "votong"; c.Lvl = 60;
            c.Skills = new JsMap<double> { ["jxb4"] = 1, ["jx43"] = 7 };
            var g = new Game(c, 5); g.Refresh();
            Assert.AreEqual("jx192", Skills.SKILL["jx43"].Buff.Basic);
            Assert.AreEqual(g.BasicId, g.SkillAt(g.BasicId).Id, "chưa bật: đòn thường gốc");
            g.Player.Buffs.Add(new Buff { Id = "jx43", Name = "Long Trảo Thủ", Basic = "jx192", T = 15, Dur = 15, Good = true });
            var sd = g.SkillAt(g.BasicId);
            Assert.AreEqual("jx192", sd.Id); Assert.AreEqual("noi", sd.Dmg);
            Assert.AreEqual(Skills.At(Skills.SKILL["jx192"], 7).Coef, sd.Coef, 1e-9, "cấp theo Long Trảo Thủ");
            Assert.IsTrue(Skills.SKILL["jx192"].BasicSub && !Skills.Of("thieulam", "votong").Contains(Skills.SKILL["jx192"]), "ẩn khỏi bộ chiêu");
        }

        [Test]
        public void CoCheLoiVong4Lo1()
        {
            // Sát thương theo % sinh lực tối đa khi đánh người (imme_life_percent_damage): Càn Khôn Đại Na Di 16% → 35%
            var ck = Skills.SKILL["jx1066"];
            Assert.AreEqual(0.16, Skills.At(ck, 1).HpPct.Value, 1e-9); Assert.AreEqual(0.35, Skills.At(ck, Skills.MaxLv(ck)).HpPct.Value, 1e-9);
            // Miễn dịch người tung lúc vận chiêu (chiêu con Miễn dịch Đả Cẩu côn trận nối theo): 20% → 100%
            var dc = Skills.SKILL["jx124"];
            Assert.AreEqual(0.2, Skills.At(dc, 1).Buff.Immune.Value, 1e-9); Assert.AreEqual(1, Skills.At(dc, Skills.MaxLv(dc)).Buff.Immune.Value, 1e-9);
            Assert.AreEqual(1, Skills.SKILL["jx1879"].Buff.Immune.Value, 1e-9, "Hỗn Độn Đấu Phách miễn dịch 100%");
            // Số mục tiêu tối đa mỗi nhịp (missle_damage_num), tầng cộng thẳng, trảo không chịu tốc đánh
            Assert.AreEqual(5, Skills.SKILL["jx1883"].MaxHit.Value, 1e-9);
            Assert.AreEqual(3000, Skills.SKILL["jx136"].Ups[0].Flat, 1e-9, "Tích Dương Kiếm Khí tầng +3000");
            Assert.IsTrue(Skills.SKILL["jx192"].NoHaste);
            // Tâm pháp: nội lực gánh sát thương (Tu Tâm Pháp 35%, 12 sát thương mỗi điểm), tốc thi triển theo Thân pháp có trần (Thiền Viên Công 10%)
            var c = Chars.SimChar("Tu Tâm", BotConfig.DefaultBot()); c.Sect = "thieulam"; c.Branch = "jx3"; c.Lvl = 60;
            c.Skills = new JsMap<double> { ["jxb3"] = 1, ["jx47"] = 6 };
            var st = Chars.CalcStats(c); Assert.AreEqual(0.35, st.MpGuard, 1e-9); Assert.AreEqual(12, st.MpGuardK, 1e-9);
            double HasteK(double dex)
            {
                c.Attr["phanxa"] = dex; c.Skills.Delete("jx45"); double a = Chars.CalcStats(c).Haste;
                c.Skills["jx45"] = 10; return Chars.CalcStats(c).Haste - a;
            }
            double totalDex = Chars.CalcStats(c).Pts[Array.IndexOf(Attrs.ATTR_IDS, "phanxa")];
            Assert.Less(HasteK(0), 0.1, "ít Thân pháp: chưa tới trần"); Assert.Greater(HasteK(0), 0);
            Assert.AreEqual(0.1, HasteK(300), 1e-9, "300 điểm thêm: 0,05% mỗi điểm vượt trần 10% của Thiền Viên Công");
        }

        [Test]
        public void MoTaDuChoTrongVaDongSatThuong()
        {
            var ph = new Regex(@"\{(\d+)\}");
            int n = 0;
            foreach (var kv in SkillDescJx2.ALL)
            {
                Assert.IsTrue(Skills.SKILL.Has(kv.Key), kv.Key + " là chiêu của game");
                foreach (var ln in kv.Value.Lines)
                    foreach (Match m in ph.Matches(ln)) Assert.Less(int.Parse(m.Groups[1].Value), kv.Value.Toks.Length, kv.Key + ": " + ln);
                foreach (var t in kv.Value.Toks) Assert.IsTrue((t.T != null && t.T.Length > 0) || (t.Z != null && t.Z.Length > 0), kv.Key);
                n++;
            }
            Assert.Greater(n, 300, "mọi chiêu JX2 có mô tả");
            // Thất Tinh Quyết cấp 7 theo script server: thức 1 88% lực đánh cộng 0,66 mỗi điểm Thân pháp, Linh hoạt
            var d = SkillText.Jx2Desc("jx152");
            var l7 = SkillText.Jx2Lines(d, 7, k => k == "phanxa" || k == "cambien" ? 100 : 0);
            Assert.AreEqual("Xuất chiêu 1 88% lực đánh + 132 điểm, tấn công 5 lần", l7[2]);
            Assert.AreEqual("Nội lực tiêu hao 15 điểm", l7[0]);
        }
    }
}
