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
            // Bắc Đẩu Thất Tinh trận: tốc xuất chiêu (tốc thi triển, Buff.Burst) 10% tới cấp 6, cấp 7 mới 15% (trước nội suy thẳng 10 → 15%)
            var b = Skills.SKILL["jx155"];
            Assert.AreEqual(0.1, Skills.At(b, 6).Buff.Burst.Value, 1e-9); Assert.AreEqual(0.15, Skills.At(b, 7).Buff.Burst.Value, 1e-9);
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
                // Thiền Viên Công là tốc thi triển (state_burst_enhance_rate), không phải tốc đánh
                c.Attr["phanxa"] = dex; c.Skills.Delete("jx45"); double a = Chars.CalcStats(c).Burst;
                c.Skills["jx45"] = 10; return Chars.CalcStats(c).Burst - a;
            }
            double totalDex = Chars.CalcStats(c).Pts[Array.IndexOf(Attrs.ATTR_IDS, "phanxa")];
            Assert.Less(HasteK(0), 0.1, "ít Thân pháp: chưa tới trần"); Assert.Greater(HasteK(0), 0);
            Assert.AreEqual(0.1, HasteK(300), 1e-9, "300 điểm thêm: 0,05% mỗi điểm vượt trần 10% của Thiền Viên Công");
        }

        const double DT = 0.05;
        static void Run(Game g, double sec) { for (int i = 0; i < sec / DT; i++) { g.Tick(DT); g.Events.Clear(); } }
        /// <summary>Thử võ công một nhánh (cấp chiêu tối đa, không tốn nội lực, không hồi chiêu), chỉ giữ một hình nhân đứng cạnh người chơi</summary>
        static (Game, Actor) Dummy(string sect, string branch)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5); g.StartTest(sect, branch); g.Events.Clear();
            var p = g.Player; var t = g.Mobs.Find(m => m.Def.Id == "honhan"); g.Mobs.RemoveAll(m => m != t);
            // Luật trúng trượt mới (chủ dự án chốt 29/12/2026): người chơi cũng trượt theo né; thử cơ chế chiêu nên đặt né của hình nhân bằng 0
            t.St.DodgeR = 0;
            t.X = p.X + 1; t.Y = p.Y; t.Path.Clear(); p.Dir = 0; return (g, t);
        }
        /// <summary>Tổng sát thương độc (DmgEvent.Dot) lên t trong sec giây</summary>
        static double DotOn(Game g, Actor t, double sec)
        {
            double s = 0;
            for (int i = 0; i < sec / DT; i++) { g.Tick(DT); foreach (var e in g.Events) if (e is DmgEvent d && d.Id == t.Id && d.Dot == true) s += d.V; g.Events.Clear(); }
            return s;
        }
        static Buff Bad(string id, double dur) => new Buff { Id = id, Name = id, T = dur, Dur = dur, Good = false, Src = 0 };

        [Test]
        public void DuLieuVong4Lo2()
        {
            // Hiệu ứng xấu thứ hai có xác suất riêng (Tĩnh Dạ Tư: giảm công luôn dính, ngủ 0% cấp 1–3, 6/8/10% cấp 4–6), phần theo Thân pháp
            var td = Skills.SKILL["jx95"];
            Assert.AreEqual(0, Skills.At(td, 1).Debuff2.Chance.Value, 1e-9); Assert.AreEqual(0.1, Skills.At(td, 6).Debuff2.Chance.Value, 1e-9);
            Assert.IsTrue(td.Debuff2.Sleep == true && td.Debuff2.Stun == true); Assert.IsNull(td.Debuff.Chance, "giảm công luôn dính");
            Assert.AreEqual(-0.0005, Skills.At(td, 4).DebuffK["AtkP.phanxa"], 1e-9); Assert.AreEqual(0.6, td.DebuffK["AtkP.cap"], 1e-9);
            Assert.AreEqual(4, Skills.At(td, 1).Drain.Value, 1e-9); Assert.AreEqual(8, Skills.At(td, 4).Drain.Value, 1e-9, "nội lực mỗi giây theo cấp như JX2");
            Assert.AreEqual(0.05, Skills.At(Skills.SKILL["jx732"], 11).Debuff2.Chance.Value, 1e-9); Assert.AreEqual(0, Skills.At(Skills.SKILL["jx732"], 10).Debuff2.Chance.Value, 1e-9);
            // Chảy máu, độc cổ, ấn
            Assert.IsTrue(Skills.SKILL["jx351"].Debuff2.Bleed == true); Assert.AreEqual(0.7, Skills.SKILL["jx351"].Debuff2.Chance.Value, 1e-9);
            Assert.IsTrue(Skills.SKILL["jx354"].Debuff.NoKill == true);
            Assert.IsTrue(Skills.SKILL["jx356"].Debuff.NoKill == true && Skills.SKILL["jx356"].Debuff.NeedBleed == true);
            Assert.IsTrue(Skills.SKILL["jx1140"].Debuff.Bleed == true); Assert.AreEqual(0.3, Skills.SKILL["jx1140"].Debuff2.Chance.Value, 1e-9);
            var ht = Skills.SKILL["jx1133"];
            Assert.AreEqual(15, ht.Debuff.Dur, 1e-9); Assert.AreEqual(50, Skills.At(ht, 1).Debuff.Wound.DpsFlat.Value, 1e-9); Assert.AreEqual(250, Skills.At(ht, 7).Debuff.Wound.DpsFlat.Value, 1e-9);
            Assert.AreEqual(1200, Skills.At(Skills.SKILL["jx1222"], 7).Debuff.DpsFlat.Value, 1e-9);
            Assert.AreEqual(0.03, Skills.At(Skills.SKILL["jx774"], 20).Debuff.DpsHpP.Value, 1e-9);
            Assert.IsTrue(Skills.SKILL["jx1139"].Debuff.MoveOnly == true); Assert.AreEqual(0.1, Skills.At(Skills.SKILL["jx1139"], 7).Debuff.DpsHpP.Value, 1e-9);
            // Theo tiềm năng của người tung: Bạo Sát Kình 0,1% phòng mỗi điểm Linh hoạt, Linh Miêu Vận 0,15 → 0,45 điểm chính xác mỗi điểm Thân pháp
            Assert.AreEqual(-0.001, Skills.SKILL["jx1065"].DebuffK["PdefP.cambien"], 1e-9); Assert.AreEqual(-0.001, Skills.SKILL["jx1065"].DebuffK["MdefP.cambien"], 1e-9);
            Assert.AreEqual(-0.45, Skills.At(Skills.SKILL["jx1167"], 7).DebuffK["Acc.phanxa"], 1e-9);
            // Tan khi đi, khi ra chiêu; giải trừ; nội lực theo phần trăm; kích hoạt theo cấp
            Assert.IsTrue(Skills.SKILL["jx57"].MoveStop && Skills.SKILL["jx57"].Buff.MoveDel == true);
            Assert.IsTrue(Skills.SKILL["jx739"].Buff.CastDel == true);
            Assert.IsTrue(Skills.SKILL["jx79"].Buff.AtkDel == true && Skills.SKILL["jx79"].Buff.MoveDel == true); Assert.AreEqual(-1, Skills.SKILL["jx79"].Buff.PdefR.Value, 1e-9); Assert.AreEqual(-1, Skills.SKILL["jx79"].Buff.MdefR.Value, 1e-9); Assert.IsNull(Skills.SKILL["jx79"].Buff.DefP);
            Assert.IsTrue(Skills.SKILL["jx1879"].Cleanse); Assert.AreEqual(0.04, Skills.SKILL["jx1882"].MpP.Value, 1e-9);
            Assert.AreEqual(0.03, Skills.SKILL["jx1138"].Procs[0].VLv[0], 1e-9); Assert.AreEqual(0.5, Skills.SKILL["jx365"].Procs[0].KLv["phanxa"][9], 1e-9);
        }

        [Test]
        public void CoCheLoiVong4Lo2()
        {
            // Ngủ: bị đánh trúng thì tỉnh; độc không đánh thức
            var (g, t) = Dummy("minhgiao", "jx27"); var p = g.Player;
            var sl = Bad("ngu", 10); sl.Stun = true; sl.Sleep = true; t.Buffs.Add(sl);
            var dot = Bad("doc", 10); dot.Dps = 1; dot.Tick = 0.5; t.Buffs.Add(dot);
            Run(g, 1); Assert.IsTrue(t.Buffs.Exists(b => b.Sleep == true), "độc không đánh thức");
            g.Attack(t.Id, null, false); Run(g, 2);
            Assert.IsFalse(t.Buffs.Exists(b => b.Sleep == true), "bị đánh trúng thì tỉnh");
            // Độc cổ không gây tử vong; Huyết Cổ chỉ hút máu khi đang chảy máu
            t.Buffs.Clear(); t.Hp = 10; var gu = Bad("co", 10); gu.Dps = t.St.HpMax * 10; gu.Tick = 0.5; gu.NoKill = true; t.Buffs.Add(gu);
            g.Tick(0.6); g.Events.Clear(); Assert.GreaterOrEqual(t.Hp, 1, "độc cổ không hạ dưới 1 sinh lực");
            t.Buffs.Clear(); t.Hp = t.St.HpMax; var hc = Bad("huyetco", 10); hc.Dps = 100; hc.Tick = 0.5; hc.NeedBleed = true; t.Buffs.Add(hc);
            Assert.AreEqual(0, DotOn(g, t, 1), 1e-9, "chưa chảy máu thì Huyết Cổ không trừ máu");
            var bl = Bad("chaymau", 10); bl.Bleed = true; t.Buffs.Add(bl); Assert.AreEqual(100, DotOn(g, t, 1), 1e-9, "đang chảy máu thì Huyết Cổ trừ máu");
            // Ấn chờ (Hủ Thương ấn): đặt ấn rồi Thí Cảnh Trảo gây chảy máu thì ấn tan, phát độc 5 giây
            t.Buffs.Clear(); t.Hp = t.St.HpMax;
            g.Attack(t.Id, "jx1133", false); Run(g, 2);
            var seal = t.Buffs.Find(b => b.Id == "jx1133"); Assert.IsNotNull(seal, "ấn nằm trên mục tiêu"); Assert.IsNotNull(seal.Wound);
            Assert.Greater(seal.Wound.Dps.Value, 250, "độc của ấn tính sẵn theo người tung: 250 điểm cộng phần tiềm năng");
            Assert.AreEqual(0, DotOn(g, t, 1), 1e-9, "ấn chờ chưa gây sát thương");
            // Thí Cảnh Trảo lao tới gây chảy máu
            t.X = p.X + 4; g.Attack(t.Id, "jx1140", false); Run(g, 1.5);
            Assert.IsFalse(t.Buffs.Exists(b => b.Id == "jx1133"), "bị chảy máu thì ấn tan");
            Assert.IsTrue(t.Buffs.Exists(b => b.Id == "jx1133:thuong" && b.Dps > 250), "ấn phát độc");
            // Hiệu ứng xấu theo tiềm năng (Bạo Sát Kình): phòng thủ ngoại, nội giảm thêm 0,1% mỗi điểm Linh hoạt của người tung
            var (g2, t2) = Dummy("minhgiao", "jx25");
            var bs = Skills.At(Skills.SKILL["jx1065"], g2.SkillLv("jx1065")); double lh = g2.Player.St.Pts[Array.IndexOf(Attrs.ATTR_IDS, "cambien")];
            g2.Attack(t2.Id, "jx1065", false); Run(g2, 2);
            var db = t2.Buffs.Find(b => b.Id == "jx1065"); Assert.IsNotNull(db);
            Assert.AreEqual(bs.Debuff.PdefP.Value - 0.001 * lh, db.PdefP.Value, 1e-9); Assert.AreEqual(bs.Debuff.MdefP.Value - 0.001 * lh, db.MdefP.Value, 1e-9);
            // Tăng sức tan khi bước đi (MoveDel), khi tung chiêu khác (CastDel, đòn thường không tính), khi ra đòn bất kỳ (AtkDel)
            var gp = g2.Player;
            var mv = new Buff { Id = "mv", Name = "mv", T = 30, Dur = 30, Good = true, MoveDel = true }; gp.Buffs.Add(mv);
            var cd = new Buff { Id = "cd", Name = "cd", T = 30, Dur = 30, Good = true, CastDel = true }; gp.Buffs.Add(cd);
            g2.Attack(t2.Id, null, false); Run(g2, 1.5);
            Assert.IsTrue(gp.Buffs.Exists(b => b.Id == "cd"), "đòn thường không làm tan thế đứng CastDel");
            g2.Attack(t2.Id, "jx1065", false); Run(g2, 1.5);
            Assert.IsFalse(gp.Buffs.Exists(b => b.Id == "cd"), "tung chiêu khác thì thế đứng tan");
            var ad = new Buff { Id = "ad", Name = "ad", T = 30, Dur = 30, Good = true, AtkDel = true }; gp.Buffs.Add(ad);
            g2.Attack(t2.Id, null, false); Run(g2, 1.5);
            Assert.IsFalse(gp.Buffs.Exists(b => b.Id == "ad"), "ra đòn thì tăng sức AtkDel mất");
            Assert.IsTrue(gp.Buffs.Exists(b => b.Id == "mv"), "đứng đánh không làm tan MoveDel");
            g2.Nudge(-1, 0); Run(g2, 0.5);
            Assert.IsFalse(gp.Buffs.Exists(b => b.Id == "mv"), "bước đi thì tăng sức MoveDel mất");
            // Giải trừ trạng thái xấu lúc tung (Hỗn Độn Đấu Phách)
            var (g3, _) = Dummy("duongmon", "jx31"); var p3 = g3.Player;
            var sl3 = Bad("cham", 30); sl3.Slow = 0.5; p3.Buffs.Add(sl3);
            g3.Use("jx1879"); Run(g3, 1);
            Assert.IsFalse(p3.Buffs.Exists(b => b.Id == "cham"), "tung Hỗn Độn Đấu Phách thì giải trừ trạng thái xấu");
        }

        [Test]
        public void DuLieuVong4Lo3()
        {
            // Tầng chiêu: lực đánh tối đa (Nhập Ma Cầu Phật, La Hán Phục Hổ), phá phòng thêm, cộng phần tiềm năng, đánh lan, hiệu ứng riêng của tầng
            Assert.IsTrue(Skills.SKILL["jx25"].Ups[0].MaxAtk); Assert.IsTrue(Skills.SKILL["jx46"].Ups[0].MaxAtk);
            Assert.AreEqual("vo", Skills.SKILL["jx46"].Elem); Assert.AreEqual("vo", Skills.SKILL["jx52"].Elem);
            var tu = Skills.SKILL["jx41"];
            Assert.AreEqual(0.01, Skills.At(tu, 1).DefAdd.Value, 1e-9); Assert.AreEqual(0.02, Skills.At(tu, 2).DefAdd.Value, 1e-9); Assert.AreEqual(0.04, Skills.At(tu, 7).DefAdd.Value, 1e-9);
            Assert.AreEqual(0.01, tu.Ups[0].DefAdd, 1e-9); Assert.AreEqual(0.02, tu.Ups[1].DefAdd, 1e-9);
            Assert.AreEqual(2, Skills.SKILL["jx154"].Ups[0].AttrK["phanxa"], 1e-9); Assert.AreEqual(1, Skills.SKILL["jx154"].Pen.Value, 1e-9);
            var ks = Skills.SKILL["jx52"].Ups[0]; Assert.IsTrue(ks.All); Assert.AreEqual(2.2, ks.SplashK, 1e-9); Assert.AreEqual(4, ks.Push, 1e-9);
            var pm = Skills.SKILL["jx49"].Ups[0].Extra; Assert.IsTrue(pm.Root == true); Assert.AreEqual(10, pm.Dur, 1e-9);
            // Tầng theo cấp (Bá Vương Tạ Giáp tầng 2 −16% → −36%): bản dựng theo cấp không sửa tầng của chiêu gốc
            var bv = Skills.SKILL["jx121"];
            Assert.AreEqual(-0.16, Skills.At(bv, 1).Ups[0].Debuff.PdefP.Value, 1e-9); Assert.AreEqual(-0.36, bv.Ups[0].Debuff.PdefP.Value, 1e-9);
            Assert.AreEqual(-0.36, bv.Ups[0].Debuff.MdefP.Value, 1e-9); Assert.AreEqual(-0.21, Skills.At(bv, 1).Ups[1].Debuff.PdefP.Value, 1e-9);
            // Tầng của tăng sức: Vô Sắc Vô Không triệt tiêu 4000 → 15000, Quang Minh Bút Pháp tầng 2 kéo dài 300 giây
            var vt = Skills.SKILL["jx53"];
            Assert.AreEqual(4000, Skills.At(vt, 1).Ups[0].Buff.PShield.Value, 1e-9); Assert.AreEqual(6, Skills.At(vt, 1).Buff.PShieldK.Value, 1e-9); Assert.AreEqual(10, Skills.At(vt, 6).Buff.PShieldK.Value, 1e-9);
            Assert.AreEqual(300, Skills.SKILL["jx1084"].Ups[0].Buff.Dur, 1e-9);
            // Luồng tỏa Bát Quái Kiếm Khí 55% → 57% vụ nổ, ở khung 99 trên 108
            Assert.AreEqual(0.571, Skills.At(Skills.SKILL["jx144"], 7).RayK.Value, 1e-9); Assert.AreEqual(0.917, Skills.SKILL["jx144"].RayAt.Value, 1e-9);
            // Mất máu khi tự ra đòn (Nguyệt Thực Khúc 7% → 11,8%, trần 15%), từ cấp 4 kẻ địch ra đòn nhanh hơn 50%; Thi Cổ 1% → 3%
            var nt = Skills.SKILL["jx93"];
            Assert.AreEqual(0.118, Skills.At(nt, 8).Debuff.CastHurt.Value, 1e-9); Assert.AreEqual(-0.5, Skills.At(nt, 4).Debuff.AtkSlow.Value, 1e-9);
            Assert.AreEqual(0.15, nt.DebuffK["CastHurt.cap"], 1e-9); Assert.AreEqual(0.03, Skills.At(Skills.SKILL["jx358"], 7).Debuff.CastHurt.Value, 1e-9);
            // Tốn sinh lực, hệ số riêng với quái, xác suất đánh lui, tấu mỗi mũi một kẻ địch, độc % sinh lực của Thi Vương đao
            Assert.AreEqual(0.05, Skills.SKILL["jx1058"].HpCost.Value, 1e-9); Assert.AreEqual(0.1, Skills.At(Skills.SKILL["jx1143"], 7).HpCost.Value, 1e-9);
            Assert.AreEqual(1.5, Skills.At(Skills.SKILL["jx1167"], 7).CoefNpc.Value, 1e-9);
            Assert.AreEqual(0.4, Skills.SKILL["jx1169"].PushP.Value, 1e-9);
            Assert.AreEqual(2, Skills.At(Skills.SKILL["jx91"], 1).MaxHit.Value, 1e-9);
            Assert.AreEqual(0.03, Skills.At(Skills.SKILL["jx775"], 11).Debuff.DpsHpP.Value, 1e-9); Assert.AreEqual(10, Skills.At(Skills.SKILL["jx775"], 20).Debuff.Dur, 1e-9);
            Assert.AreEqual(0.2, Skills.At(Skills.SKILL["jx1253"], Skills.MaxLv(Skills.SKILL["jx1253"])).Buff.HurtAtkSlow.Value, 1e-9);
        }

        [Test]
        public void CoCheLoiVong4Lo3()
        {
            // Người múa đi được nhưng không đánh thường, không ra chiêu khác; điệu khác vẫn múa được (Thúy Yên Vũ Tiên)
            var (g, t) = Dummy("thuyyen", "jx29");
            g.Use("jx1167"); Run(g, 1);
            Assert.AreEqual("jx1167", g.Dancing);
            Assert.AreEqual("busy", g.CanCast(g.BasicId), "đang múa không đánh thường");
            Assert.AreEqual("ok", g.CanCast("jx1169"), "múa điệu khác được");
            // Khởi Vũ cộng xác suất lên tầng 1% → 5% vào cả tầng 2, tầng 3
            var c = Chars.SimChar("Khởi Vũ", BotConfig.DefaultBot()); c.Sect = "thuyyen"; c.Branch = "jx29"; c.Lvl = 60;
            c.Skills = new JsMap<double> { ["jxb29"] = 1 }; double t2 = Chars.CalcStats(c).Tier2, t3 = Chars.CalcStats(c).Tier3;
            c.Skills["jx1166"] = Skills.MaxLv(Skills.SKILL["jx1166"]); var st = Chars.CalcStats(c);
            Assert.AreEqual(0.05, st.Tier2 - t2, 1e-9); Assert.AreEqual(0.05, st.Tier3 - t3, 1e-9);
        }

        [Test]
        public void Vong4Lo4()
        {
            // Tâm Cổ: cổ 90 giây (cấp 6–7: 60), mỗi giây 1,8% → 4% rơi vào trạng thái ngẫu nhiên 2 giây (cấp 6: 3 giây)
            var tc = Skills.SKILL["jx360"];
            Assert.AreEqual(0.018, Skills.At(tc, 1).Debuff.Curse.Value, 1e-9); Assert.AreEqual(90, Skills.At(tc, 1).Debuff.Dur, 1e-9);
            Assert.AreEqual(0.04, Skills.At(tc, 6).Debuff.Curse.Value, 1e-9); Assert.AreEqual(3, Skills.At(tc, 6).Debuff.CurseDur.Value, 1e-9); Assert.AreEqual(60, Skills.At(tc, 6).Debuff.Dur, 1e-9);
            Assert.IsNull(tc.Debuff.Stun, "bỏ choáng 30% quy đổi cũ");
            // Huyễn Thần quyết: mỗi cấp một hiệu quả, kích hoạt gắn theo tăng sức; tầng thêm đánh lui, định thân
            var ht = Skills.SKILL["jx742"];
            Assert.AreEqual(0.2, Skills.At(ht, 5).Buff.Procs[0].Chance, 1e-9); Assert.AreEqual(0, Skills.At(ht, 5).Buff.Procs[1].Chance, 1e-9);
            Assert.AreEqual(1, Skills.At(ht, 6).Buff.Procs[1].Chance, 1e-9); Assert.AreEqual(0, Skills.At(ht, 6).Buff.Procs[0].Chance, 1e-9);
            Assert.AreEqual(0.2, ht.Buff.Procs[0].Chance, 1e-9, "bảng theo cấp không sửa kích hoạt của chiêu gốc");
            Assert.AreEqual("push", ht.Ups[0].Buff.Procs[0].Kind); Assert.AreEqual("root", ht.Ups[1].Buff.Procs[0].Kind);
            Assert.IsFalse(string.IsNullOrEmpty(Skills.SKILL["jx739"].Note)); Assert.IsFalse(string.IsNullOrEmpty(Skills.SKILL["jx730"].Note));
            // Lời nguyền rơi vào trạng thái ngẫu nhiên; kích hoạt theo tăng sức kích khi đánh trúng
            var (g, t) = Dummy("duonggia", "jx18"); var p = g.Player;
            var cu = Bad("nguyen", 10); cu.Curse = 1; cu.CurseDur = 2; t.Buffs.Add(cu); Run(g, 1.2);
            Assert.IsTrue(t.Buffs.Exists(b => b.Id == "nguyen:nguyen"), "lời nguyền phát tác");
            t.Buffs.Clear();
            p.Buffs.Add(new Buff { Id = "kich", Name = "kich", T = 60, Dur = 60, Good = true, Procs = new[] { new ProcLine { Kind = "slow", Id = "thu", V = 0.5, Chance = 1, Dur = 3 } } });
            g.Attack(t.Id, null, false); Run(g, 2);
            Assert.IsTrue(t.Buffs.Exists(b => b.Id == "gear:thu" && b.Slow > 0), "tăng sức có kích hoạt: đánh trúng thì làm chậm");
        }

        [Test]
        public void Vong4Lo5()
        {
            // Độc đúng số JX2: X% lực đánh mỗi giây cộng Z điểm, độc cổ chia 3; Phong Cổ với quái gấp ba (DpsNpcK 2)
            var pc = Skills.SKILL["jx351"];
            Assert.AreEqual(0.3, Skills.At(pc, 1).Debuff.Dps.Value, 1e-9); Assert.AreEqual(60, Skills.At(pc, 1).Debuff.DpsFlat.Value, 1e-9);
            Assert.AreEqual(240, Skills.At(pc, 7).Debuff.DpsFlat.Value, 1e-9); Assert.AreEqual(2, pc.Debuff.DpsNpcK.Value, 1e-9);
            Assert.AreEqual(20, Skills.At(Skills.SKILL["jx354"], 1).Debuff.DpsFlat.Value, 1e-9, "Độc Cổ 60 điểm mỗi 3 giây");
            Assert.AreEqual(5, Skills.At(Skills.SKILL["jx1194"], 1).Buff.HurtStunDur.Value, 1e-9, "Túy Mộng Ngâm ngủ 5 giây");
            // Linh Điêu không bị đánh (bản 2009)
            var (g, _) = Dummy("thuyyen", "jx30"); Run(g, 0.5);
            var d = g.LinhDieu; Assert.IsNotNull(d, "Linh Nữ có Linh Điêu"); double hp = d.Hp;
            typeof(Game).GetMethod("ApplyDamage", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .Invoke(g, new object[] { d, 1e9, false, 0.0, false });
            Assert.AreEqual(hp, d.Hp, 1e-9, "Linh Điêu bất tử");
        }

        [Test]
        public void Vong4Lo6SatKhi()
        {
            // Dữ liệu: chiêu con dựng ẩn, không có phần lực đánh như JX2
            var vk = Skills.SKILL["jx1897"]; Assert.AreEqual("jx1900", vk.EndSkill); Assert.AreEqual(0, vk.Coef, 1e-9);
            var lk = Skills.SKILL["jx1900"]; Assert.AreEqual(0, lk.Coef, 1e-9); Assert.AreEqual(100000, Skills.At(lk, 20).FlatNpc.Value, 1e-9); Assert.AreEqual(0.4, Skills.At(lk, 20).HpPct.Value, 1e-9);
            var bv = Skills.SKILL["jx745"]; Assert.AreEqual("jx556", bv.SubSkill); Assert.AreEqual(0, Skills.At(bv, 5).SubCount.Value, 1e-9); Assert.AreEqual(16, Skills.At(bv, 20).SubCount.Value, 1e-9);
            Assert.AreEqual(1000, Skills.At(Skills.SKILL["jx556"], 6).FlatNpc.Value, 1e-9);
            var th = Skills.SKILL["jx102"]; Assert.AreEqual("jx525", th.Stream); Assert.AreEqual(11, th.StreamFrom.Value, 1e-9);
            Assert.IsTrue(th.Debuff.Silence == true); Assert.AreEqual(0.3, Skills.At(th, 20).Debuff.Chance.Value, 1e-9);
            Assert.AreEqual(0, Skills.At(Skills.SKILL["jx525"], 10).FlatNpc.Value, 1e-9); Assert.AreEqual(5000, Skills.At(Skills.SKILL["jx525"], 20).FlatNpc.Value, 1e-9);
            var vt = Skills.At(Skills.SKILL["jx89"], 20).Buff; Assert.AreEqual(5000, vt.MShield.Value, 1e-9); Assert.AreEqual(5, vt.InvEvery.Value, 1e-9); Assert.AreEqual(3, vt.InvDur.Value, 1e-9);
            Assert.AreEqual("jx523", vt.Aura); Assert.AreEqual(0.25, Skills.At(Skills.SKILL["jx523"], 20).HpPct.Value, 1e-9);
            // Linh Kiếm giáng khi vùng mưa kiếm hết hạn
            var (g, t) = Dummy("conlon", "jx32"); var p = g.Player; t.X = p.X + 3;
            int big = 0; g.Attack(t.Id, "jx1897", false);
            for (int i = 0; i < 200; i++) { g.Tick(DT); foreach (var e in g.Events) if (e is DmgEvent d && d.Id == t.Id && d.V >= 10000) big++; g.Events.Clear(); }
            Assert.Greater(big, 0, "Linh Kiếm đánh hình nhân với NPC 100000 điểm");
            // Vạn Tướng Thần Công: vô địch theo nhịp, vùng quanh thân đánh quái, khiên nội công
            var (g2, t2) = Dummy("ngami", "jx8"); var p2 = g2.Player; t2.X = p2.X + 1;
            g2.Use("jx89"); bool inv = false; int aura = 0;
            for (int i = 0; i < 160; i++) { g2.Tick(DT); inv |= p2.Buffs.Exists(b => b.Inv == true); foreach (var e in g2.Events) if (e is DmgEvent d && d.Id == t2.Id) aura++; g2.Events.Clear(); }
            Assert.IsTrue(inv, "cứ vài giây vô địch"); Assert.Greater(aura, 0, "vùng quanh thân đánh hình nhân");
            Assert.IsTrue(p2.Buffs.Exists(b => b.MShield > 0), "có khiên nội công");
            // Phong chiêu: chỉ đánh thường được
            p2.Buffs.Add(new Buff { Id = "phong", Name = "phong", T = 5, Dur = 5, Good = false, Silence = true });
            Assert.AreEqual("silence", g2.CanCast("jx85")); Assert.AreEqual("ok", g2.CanCast(g2.BasicId));
        }

        [Test]
        public void Vong4Lo7()
        {
            // Nhịp có phần tiềm năng, phần cộng thẳng riêng: Thượng Thanh Vô Cực Công thức 2 gấp 1,5 phần tiềm năng; Lạc Hoa Quyết tiếng tiêu
            // không có phần cộng, hai nhát Điêu mạnh 0,72 × Linh hoạt và 0 → 262 điểm
            var tt = Skills.At(Skills.SKILL["jx158"], 7); Assert.AreEqual(1.5, tt.Beats[4].KA, 1e-9); Assert.IsTrue(tt.Ups[0].All && tt.DebuffLast);
            var lh = Skills.At(Skills.SKILL["jx1219"], 7); Assert.AreEqual(0, lh.Beats[0].KA, 1e-9); Assert.AreEqual(2, lh.Beats[5].KA, 1e-9);
            Assert.AreEqual(2.5686, lh.Beats[6].KF, 1e-9); Assert.AreEqual(0, Skills.At(Skills.SKILL["jx1219"], 1).Beats[5].KF, 1e-9);
            Assert.AreEqual(1, Skills.SKILL["jx1219"].Beats[5].KF == 0 ? 0 : 1, "bảng theo cấp không sửa nhịp của chiêu gốc");
            Assert.AreEqual(120, Skills.At(Skills.SKILL["jx156"], 6).Stealth.Value, 1e-9);
            // Tàn Ảnh Quyết: bấm lần đầu tàng hình, vô địch, quái mất dấu; bấm lần nữa thì ra đòn, mất tàng hình
            var (g, t) = Dummy("vodang", "jx15"); var p = g.Player; t.X = p.X + 2;
            g.Attack(t.Id, "jx156", false); g.Tick(DT); g.Events.Clear();
            Assert.IsTrue(p.Buffs.Exists(b => b.Stealth == true), "bấm lần đầu thì tàng hình");
            Assert.IsTrue(p.Buffs.Exists(b => b.Inv == true), "vô địch lúc đầu");
            int hit = 0; for (int i = 0; i < 80; i++) { g.Tick(DT); foreach (var e in g.Events) if (e is DmgEvent d && d.Id == t.Id) hit++; g.Events.Clear(); }
            Assert.Greater(hit, 0, "lần sau hiện ra ra đòn"); Assert.IsFalse(p.Buffs.Exists(b => b.Stealth == true), "ra đòn thì mất tàng hình");
        }

        [Test]
        public void TanAnhHoiChieuTuLanTangHinh()
        {
            // Chủ dự án 26/12/2026: hồi chiêu của Tàn Ảnh Quyết tính từ lần tàng hình (JX2: chiêu 156 có giãn cách 25 giây, đòn Tàn Ảnh Thích 330
            // không có). Chế độ thử võ công xóa hồi chiêu mỗi nhịp nên chỉ xét ngay sau lệnh, chưa qua nhịp nào
            var (g, t) = Dummy("vodang", "jx15"); var p = g.Player; t.X = p.X + 2;
            Assert.AreEqual("hide", g.Cast("jx156", t));
            double cd0 = g.Cds["jx156"]; Assert.Greater(cd0, 20, "tàng hình là vào hồi chiêu");
            // Bước hai khi đang tàng hình: không xét hồi chiêu, ra đòn mà không đặt lại hồi chiêu
            Assert.AreEqual("ok", g.CanCast("jx156"), "đang tàng hình thì Tàn Ảnh Thích tung được dù hồi chiêu đang chạy");
            Assert.AreEqual("ok", g.Cast("jx156", t)); Assert.AreEqual(cd0, g.Cds["jx156"], 1e-9, "ra đòn không đặt lại hồi chiêu");
            Assert.IsFalse(p.Buffs.Exists(b => b.Stealth == true), "ra đòn thì hiện ra");
            // Lỗ cũ: tàng hình rồi ra đòn chiêu khác để hiện ra, rồi tàng hình lại ngay
            var (g2, t2) = Dummy("vodang", "jx15"); var p2 = g2.Player; t2.X = p2.X + 1;
            Assert.AreEqual("hide", g2.Cast("jx156", t2));
            Assert.AreEqual("ok", g2.Cast(g2.BasicId, t2)); Assert.IsFalse(p2.Buffs.Exists(b => b.Stealth == true), "đòn thường làm hiện ra");
            Assert.AreEqual("cd", g2.CanCast("jx156"), "hiện ra bằng chiêu khác thì chưa tàng hình lại được tới khi hết hồi chiêu");
        }

        [Test]
        public void Vong4Lo8()
        {
            // Vẫn Thương ấn: ấn chờ 10 giây, bị chảy máu thì mất 4% → 10% sinh lực tối đa và giảm tốc ra đòn
            var vt = Skills.SKILL["jx1143"]; Assert.AreEqual(0, vt.Coef, 1e-9); Assert.AreEqual(0.1, Skills.At(vt, 7).Debuff.Wound.HitHpPct.Value, 1e-9);
            var (g, t) = Dummy("minhgiao", "jx27"); var p = g.Player;
            g.Attack(t.Id, "jx1143", false); Run(g, 3);
            var seal = t.Buffs.Find(b => b.Id == "jx1143"); Assert.IsNotNull(seal); Assert.IsNull(seal.AtkSlow, "ấn đang chờ không tự làm chậm");
            double hp = t.Hp; var bl = Bad("chaymau", 2); bl.Bleed = true;
            typeof(Game).GetMethod("AddBuff", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(g, new object[] { t, bl });
            Assert.IsFalse(t.Buffs.Exists(b => b.Id == "jx1143"), "chảy máu thì ấn phát");
            Assert.Less(t.Hp, hp - t.St.HpMax * 0.09, "mất khoảng 10% sinh lực tối đa"); Assert.IsTrue(t.Buffs.Exists(b => b.Id == "jx1143:thuong" && b.AtkSlow > 0.25));
            // Thiên Hỏa Diễm Dương: điệu cổ vũ 5 giây, khóa người múa, tăng sức 60 giây có tỉ lệ sát thương tối đa
            var (g2, _) = Dummy("thuyyen", "jx29"); var p2 = g2.Player;
            g2.Use("jx1174"); Run(g2, 1.5);
            Assert.AreEqual("jx1174", g2.Dancing); Assert.AreEqual("busy", g2.CanCast(g2.BasicId), "đang múa cổ vũ không đánh thường");
            var bf = p2.Buffs.Find(b => b.Id == "jx1174"); Assert.IsNotNull(bf); Assert.Greater(bf.MaxDmgP.Value, 0.08 - 1e-9); Assert.AreEqual(60, bf.T.Value, 1.5);
            Run(g2, 5); Assert.IsNull(g2.Dancing, "múa 5 giây");
            // Huyễn Thần quyết cấp 1 ngũ hành ngẫu nhiên, cấp 3 chuyển 50% sang nội công
            var hx = Skills.SKILL["jx742"]; Assert.AreEqual(1, Skills.At(hx, 1).Buff.RandElem.Value, 1e-9); Assert.AreEqual(0.5, Skills.At(hx, 3).Buff.AtkTrans.Value, 1e-9);
            Assert.AreEqual(0, Skills.At(hx, 4).Buff.AtkTrans.Value, 1e-9);
        }

        [Test]
        public void Vong4Lo9TuyChon()
        {
            Assert.AreEqual(1, Skills.At(Skills.SKILL["jx29"], 6).ThornsIgnore.Value, 1e-9, "Xả Thân Quyết bỏ qua 100% phản đòn ở cấp 6");
            Assert.AreEqual(0.4, Skills.SKILL["jx727"].PushP.Value, 1e-9, "Thiên Hành Thương đánh lui 40% ở cấp 1");
            Assert.AreEqual(0.75, Skills.At(Skills.SKILL["jx742"], 2).Buff.YinP.Value, 1e-9);
            Assert.IsTrue(Skills.SKILL["jx1137"].Debuff.Silence == true, "Hàn Huyết ấn khóa võ công");
            var sy = Skills.At(Skills.SKILL["jx1875"], 7); Assert.AreEqual(0.001, sy.BuffK["atkp.cambien"], 1e-9); Assert.AreEqual(0.25, sy.BuffK["atkp.cap"], 1e-9);
            Assert.AreEqual(4e-05, Skills.At(Skills.SKILL["jx79"], 6).BuffK["mpregen.noinang"], 1e-12);
            // Sát ý: lực đánh theo Linh hoạt kẹp trần
            var (g, _) = Dummy("duongmon", "jx31"); var p = g.Player;
            g.Use("jx1875"); Run(g, 1); var b = p.Buffs.Find(x => x.Id == "jx1875"); Assert.IsNotNull(b);
            double lh = p.St.Pts[Array.IndexOf(Attrs.ATTR_IDS, "cambien")];
            // bỏ phần lẻ dưới 1% như mô tả chiêu JX2 ("Ngoại kích + 3 %" với 35 Linh hoạt; chủ dự án báo 31/12/2026 buff khác mô tả)
            Assert.AreEqual(Math.Floor(Math.Min(0.25, 0.001 * lh) * 100 + 1e-6) / 100, b.AtkP ?? 0, 1e-9);
        }

        [Test]
        public void Vong4Lo10TranKy()
        {
            // Phụ Kỳ Lệnh: tung là đeo trận kỳ; cờ đổi theo trận vừa lập, cứ 2 giây tỏa hào quang cấp bằng cấp trận
            var pk = Skills.SKILL["jx1203"]; Assert.AreEqual("jx1119", pk.Flags["jx1085"]); Assert.AreEqual("jx1123", pk.Flags["jx1093"]);
            Assert.AreEqual(0.07, Skills.At(Skills.SKILL["jx1119"], 7).Buff.AtkP.Value, 1e-9); Assert.AreEqual(0.09, Skills.At(Skills.SKILL["jx1123"], 7).Buff.HalfDmg.Value, 1e-9);
            var (g, t) = Dummy("minhgiao", "jx26"); var p = g.Player; g.C.Skills["jx1203"] = 10; g.Refresh();
            Assert.IsNull(g.FlagWorn);
            g.Use("jx1203"); Run(g, 1.5); Assert.IsNull(g.FlagWorn, "chưa lập trận thì chưa có cờ");
            g.Attack(t.Id, "jx1085", false); Run(g, 4);
            Assert.AreEqual("jx1119", g.FlagWorn, "lập Kim Tỏa Trận thì đeo cờ Kim Tỏa");
            var fb = p.Buffs.Find(b => b.Id == "tranky"); Assert.IsNotNull(fb); Assert.Greater(fb.AtkP.Value, 0.06);
            g.Attack(t.Id, "jx1093", false); Run(g, 4);
            Assert.AreEqual("jx1123", g.FlagWorn, "lập Thổ Lao Trận thì cờ đổi sang Thổ Lao");
            Assert.IsTrue(p.Buffs.Exists(b => b.Id == "tranky" && b.HalfDmg > 0));
        }

        [Test]
        public void Vong4Lo11()
        {
            // Chiêu JX2 không giãn cách: hồi chiêu 0,05 giây, không phải đòn thường; Bích Nguyệt ném theo hệ số từng cấp; Độ Nguyên Quyết lên đồng đội
            Assert.AreEqual(0.05, Skills.SKILL["jx38"].Cd, 1e-9); Assert.AreEqual(0.05, Skills.SKILL["jx46"].Cd, 1e-9); Assert.IsFalse(Skills.SKILL["jx38"].BasicSub);
            Assert.AreEqual(2.0833, Skills.At(Skills.SKILL["jx731"], 1).Throw.Value, 1e-9); Assert.AreEqual(2.2222, Skills.At(Skills.SKILL["jx731"], 7).Throw.Value, 1e-9);
            Assert.AreEqual(7.5, Skills.SKILL["jx79"].AllyR.Value, 1e-9);
            // Phồn Hoa Mậu: phần Linh hoạt của làm chậm kẻ đánh, có trần
            var (g, _) = Dummy("thuyyen", "jx30"); var p = g.Player; g.C.Skills["jx1253"] = 10; g.Refresh();
            Assert.AreEqual("ok", g.Cast("jx1253")); Run(g, 1.5); var b = p.Buffs.Find(x => x.Id == "jx1253"); Assert.IsNotNull(b);
            double lh = p.St.Pts[Array.IndexOf(Attrs.ATTR_IDS, "cambien")]; Assert.Greater(lh, 0); var sd = Skills.At(Skills.SKILL["jx1253"], 10);
            Assert.AreEqual(Math.Min(0.8, sd.Buff.HurtSlow.Value + 0.0006 * lh), b.HurtSlow.Value, 1e-9);
            Assert.AreEqual(Math.Min(0.6, sd.Buff.HurtAtkSlow.Value + 0.0004 * lh), b.HurtAtkSlow.Value, 1e-9);
        }

        static object Call(Game g, string m, params object[] a) =>
            typeof(Game).GetMethod(m, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(g, a);

        [Test]
        public void Vong4Lo12()
        {
            // Kim Cang Bất Hoại: nội phòng cộng 70% → 250% phần nội phòng do Nội công tạo ra; tầng Khu Ma Tráo thêm 5% tỉ lệ nội phòng
            var (g, _) = Dummy("thieulam", "jx3"); var p = g.Player; g.C.Skills["jx50"] = 10; g.Refresh();
            Assert.AreEqual("ok", g.Cast("jx50")); Run(g, 2.5); var b = p.Buffs.Find(x => x.Id == "jx50"); Assert.IsNotNull(b);
            double ene = p.St.Pts[Array.IndexOf(Attrs.ATTR_IDS, "noinang")]; Assert.Greater(Jx2Combat.DefOf(ene), 0);
            Assert.AreEqual(Math.Floor(2.5 * Jx2Combat.DefOf(ene)), b.Mdef.Value, 1e-9); Assert.AreEqual(180, b.Dur, 1e-9); Assert.IsNull(b.DefP);
            Assert.AreEqual(0.05, Skills.SKILL["jx50"].Ups[0].Buff.MdefR.Value, 1e-9);
            Assert.AreEqual(0.7, Skills.At(Skills.SKILL["jx50"], 1).BuffK["mdefof.noinang"], 1e-9);

            // Thiên La Địa Võng: lưới bán kính 5 ô (cấp 1–5) rồi 3,33 ô, độ bền 12500 + 45 × Sức mạnh người đặt ở cấp 1
            var (g2, t) = Dummy("duongmon", "jx6"); var p2 = g2.Player; var net = Skills.At(Skills.SKILL["jx404"], 1);
            Assert.AreEqual(3.333, Skills.At(Skills.SKILL["jx404"], 6).Debuff.Cage.Value, 1e-9); Assert.AreEqual(50000, Skills.At(Skills.SKILL["jx404"], 10).Debuff.CageHp.Value, 1e-9);
            Call(g2, "PutDebuff", p2, t, net, net.Debuff, "jx404", 1.0); var nb = t.Buffs.Find(x => x.Id == "jx404"); Assert.IsNotNull(nb);
            double str = p2.St.Pts[Array.IndexOf(Attrs.ATTR_IDS, "coluc")];
            Assert.AreEqual(5, nb.Cage.Value, 1e-9); Assert.AreEqual(12500 + 45 * str, nb.CageHp.Value, 1e-9); Assert.AreEqual(t.X, nb.CageX.Value, 1e-9);
            // người trong lưới đi lại bên trong được, cố ra ngoài thì đánh vào lưới; lưới rách thì đi tiếp
            var cage = new Buff { Id = "luoi", Name = "luoi", Good = false, Root = true, Cage = 2, CageX = p2.X, CageY = p2.Y, CageHp = 1e9, T = 12, Dur = 12 };
            p2.Buffs.Add(cage); double x0 = p2.X, y0 = p2.Y;
            for (int i = 0; i < 80; i++) Call(g2, "Step", p2, x0 + 6, y0, DT);
            Assert.LessOrEqual(Math.Sqrt((p2.X - x0) * (p2.X - x0) + (p2.Y - y0) * (p2.Y - y0)), 2 + 1e-9, "không ra khỏi lưới");
            Assert.Greater(Math.Sqrt((p2.X - x0) * (p2.X - x0) + (p2.Y - y0) * (p2.Y - y0)), 1, "đi lại trong lưới được");
            Assert.Less(cage.CageHp.Value, 1e9, "cố ra ngoài là đánh vào lưới");
            cage.CageHp = 1; for (int i = 0; i < 40; i++) Call(g2, "Step", p2, x0 + 6, y0, DT);
            Assert.IsFalse(cage.Root == true, "hết độ bền thì lưới rách"); Assert.Greater(p2.X - x0, 2, "lưới rách thì đi tiếp");

            // Thi Cổ: mỗi lần mục tiêu ra đòn mất phần sinh lực tối đa cộng 30% → 110% lực đánh người thả cổ (script server)
            var (g3, m) = Dummy("ngudoc", "jx21"); var p3 = g3.Player; var gu = Skills.At(Skills.SKILL["jx358"], 7);
            Assert.AreEqual(0.3, Skills.At(Skills.SKILL["jx358"], 1).Debuff.CastHurtAtk.Value, 1e-9); Assert.AreEqual(1.1, gu.Debuff.CastHurtAtk.Value, 1e-9);
            Call(g3, "PutDebuff", p3, m, gu, gu.Debuff, "jx358", 1.0); var gb = m.Buffs.Find(x => x.Id == "jx358"); Assert.IsNotNull(gb);
            Assert.AreEqual(Math.Floor(1.1 * p3.St.Matk), gb.CastHurtFlat.Value, 1e-9);
            double hp = m.Hp; Call(g3, "CastHurtOn", m);
            Assert.AreEqual(Math.Min(m.St.HpMax * gb.CastHurt.Value + gb.CastHurtFlat.Value, hp - 1), hp - m.Hp, 1e-6);
        }

        /// <summary>Đồng đội bot thật (Game.AddAlly) đặt ở (x, y), máu đầy</summary>
        static Actor Ally(Game g, double x, double y)
        {
            Call(g, "AddAlly", Bots.ALL[g.Allies.Count]); var a = g.Allies[g.Allies.Count - 1];
            a.X = a.Px = x; a.Y = a.Py = y; a.Path.Clear(); a.Hp = a.St.HpMax; return a;
        }

        [Test]
        public void Vong4Lo13()
        {
            // Đả Cẩu Côn Trận: từ cấp 6 liên kết sinh lực 20% → 70%, 5 ô, 10 giây
            var dc = Skills.SKILL["jx124"]; Assert.IsFalse(Skills.At(dc, 5).LinkP > 0); Assert.AreEqual(0.2, Skills.At(dc, 6).LinkP.Value, 1e-9);
            Assert.AreEqual(0.7, Skills.At(dc, 20).LinkP.Value, 1e-9); Assert.AreEqual(5, dc.LinkR.Value, 1e-9); Assert.AreEqual(10, dc.LinkDur.Value, 1e-9);
            var (g, t) = Dummy("caibang", "jx12"); var p = g.Player; var a1 = Ally(g, p.X + 1, p.Y); var a2 = Ally(g, p.X, p.Y + 1);
            p.Buffs.Add(new Buff { Id = "jx124:lienket", Name = "Liên kết sinh lực", T = 10, Dur = 10, Good = true, LinkP = 0.7, LinkR = 5 });
            double h0 = p.Hp, h1 = a1.Hp, h2 = a2.Hp;
            Call(g, "ApplyDamage", p, 1000.0, false, t.Id, false);
            Assert.AreEqual(350, h1 - a1.Hp, 1e-6); Assert.AreEqual(350, h2 - a2.Hp, 1e-6); Assert.AreEqual(300, h0 - p.Hp, 1e-6, "người bị đánh nhận phần còn lại");
            // đồng đội mang liên kết bị đánh thì người chơi và đồng đội kia gánh; đồng đội xa quá 5 ô thì không
            a1.Buffs.Add(new Buff { Id = "jx124:lienket", Name = "Liên kết sinh lực", T = 10, Dur = 10, Good = true, LinkP = 0.5, LinkR = 5 });
            a2.X = p.X + 8; h0 = p.Hp; h1 = a1.Hp; h2 = a2.Hp;
            Call(g, "ApplyDamage", a1, 1000.0, false, t.Id, false);
            Assert.AreEqual(500, h0 - p.Hp, 1e-6); Assert.AreEqual(500, h1 - a1.Hp, 1e-6); Assert.AreEqual(h2, a2.Hp, 1e-9);

            // Kiếm Thủ Không Minh: giảm sát thương nhận 0,1% mỗi điểm Gân cốt (cấp 7), trần 50%, lên cả đồng đội trong 4 ô; kẻ địch quanh người giảm lực đánh
            var (g2, m) = Dummy("conlon", "jx32"); var p2 = g2.Player; var near = Ally(g2, p2.X + 1, p2.Y); var far = Ally(g2, p2.X + 9, p2.Y);
            g2.C.Skills["jx1896"] = 7; g2.Refresh(); Assert.AreEqual("ok", g2.Cast("jx1896")); Run(g2, 1.5);
            double vit = p2.St.Pts[Array.IndexOf(Attrs.ATTR_IDS, "thechat")]; Assert.Greater(vit, 0);
            var kb = p2.Buffs.Find(x => x.Id == "jx1896"); Assert.IsNotNull(kb); Assert.AreEqual(Math.Min(0.5, 0.001 * vit), kb.Dr.Value, 1e-9);
            Assert.IsNotNull(near.Buffs.Find(x => x.Id == "jx1896")); Assert.IsNull(far.Buffs.Find(x => x.Id == "jx1896"));
            Assert.AreEqual(0.1, Skills.At(Skills.SKILL["jx1896"], 1).LvTab["BuffK.dr.cap"][0], 1e-9);
            // đồng đội bot rời nhóm để chúng không đánh hình nhân trong lúc đo hào quang
            Call(g2, "RemoveAlly", near); Call(g2, "RemoveAlly", far); m.Hp = m.St.HpMax; double mh = m.Hp; Run(g2, 2.5);
            var weak = m.Buffs.Find(x => x.Id.StartsWith("jx1861")); Assert.IsNotNull(weak, "kẻ địch trong vùng giảm lực đánh");
            Assert.AreEqual(-Math.Min(0.3, 0.001 * vit), weak.AtkP.Value, 1e-9); Assert.AreEqual(mh, m.Hp, 1e-9, "vùng bảo hộ không gây sát thương");
        }

        [Test]
        public void Vong4Lo14XungKich()
        {
            // Xảo Chiến Quyết: đòn xung kích kế tiếp +10% → 50% (chỉ một đòn), lực đánh +10% → 50%, không có né; tầng 2 tỉ lệ phòng +100%
            var xc = Skills.SKILL["jx726"]; var x1 = Skills.At(xc, 1); var x5 = Skills.At(xc, 5);
            Assert.AreEqual(0.1, x1.Buff.ChargeP.Value, 1e-9); Assert.AreEqual(0.5, x5.Buff.ChargeP.Value, 1e-9); Assert.AreEqual(0.5, x5.Buff.AtkP.Value, 1e-9);
            Assert.IsNull(x5.Buff.Dodge); Assert.AreEqual(1, xc.Ups[0].Buff.PdefR.Value, 1e-9); Assert.AreEqual(0.15, xc.Ups[0].P[4], 1e-9);
            foreach (var id in new[] { "jx724", "jx729", "jx731", "jx732" }) Assert.IsTrue(Skills.SKILL[id].Charge, id);
            Assert.IsFalse(Skills.SKILL["jx727"].Charge);
            var (g, m) = Dummy("duonggia", "jx17"); var p = g.Player;
            var cb = new Buff { Id = "jx726", Name = "Xảo Chiến Quyết", T = 3, Dur = 3, Good = true, ChargeP = 0.5, AtkP = 0.5 }; p.Buffs.Add(cb);
            Call(g, "Hit", p, m, 1.0, Skills.At(Skills.SKILL["jx727"], 1)); Assert.AreEqual(0.5, cb.ChargeP.Value, 1e-9, "chiêu không phải xung kích không dùng mất");
            Call(g, "Hit", p, m, 1.0, Skills.At(Skills.SKILL["jx724"], 1)); Assert.IsNull(cb.ChargeP, "đòn xung kích đầu tiên dùng mất");
            Assert.AreEqual(0.5, cb.AtkP.Value, 1e-9, "lực đánh vẫn giữ đủ 3 giây");
            // tỉ lệ phòng cộng thêm của tăng sức: đòn quái lên người chơi giảm theo trần 95%
            double Dmg(Buff b)
            {
                p.Buffs.RemoveAll(x => x.Id == "thu"); if (b != null) p.Buffs.Add(b); double s0 = 0;
                for (int i = 0; i < 40; i++) { p.Hp = p.St.HpMax; double h = p.Hp; Call(g, "Hit", m, p, 1.0, null); s0 += h - p.Hp; }
                return s0;
            }
            m.St.Patk = m.St.PatkMin = m.St.PatkMax = m.St.Matk = m.St.MatkMin = m.St.MatkMax = 20000;
            double plain = Dmg(null), guarded = Dmg(new Buff { Id = "thu", Name = "thu", T = 99, Dur = 99, Good = true, PdefR = 1, MdefR = 1 });
            Assert.Greater(plain, 0); Assert.Less(guarded, plain * 0.2);
        }

        [Test]
        public void Vong4Lo14CongVuKhi()
        {
            // vũ khí JX2 lấy từ Jx2Data/items.tsv (dữ liệu sinh, không có trong repo sạch)
            if (!Jx2Items.LoadDefault()) Assert.Ignore("chưa có Jx2Data/items.tsv (chạy Tools/Jx2Gen/gen_items.py)");
            var (g, m) = Dummy("caibang", "jx12"); var p = g.Player; Assert.Greater(p.St.WpnPMax, 0, "có vũ khí");
            var ks = Skills.At(Skills.SKILL["jx116"], 1); var bare = ks.CloneDef(); bare.WpnK = null;
            double w = (double)Call(g, "HitFlat", p, m, ks) - (double)Call(g, "HitFlat", p, m, bare);
            Assert.AreEqual((p.St.WpnPMin + p.St.WpnPMax) / 2, w, 1e-6, "cộng 100% trung bình ngoại công vũ khí");
        }

        [Test]
        public void Vong4Lo14VuKhiHoGiap()
        {
            // Phần công vũ khí (JX2 F): Phần Cầm chỉ có phần này 550% → 1000%, Khu Xà 100% (tầng 2 gấp 1,25), Đả Cẩu Bổng Pháp 40% → 100%
            var pc = Skills.SKILL["jx99"]; Assert.AreEqual(0, pc.Coef, 1e-9); Assert.AreEqual(5.5, Skills.At(pc, 1).WpnK.Value, 1e-9); Assert.AreEqual(10, Skills.At(pc, pc.Max.Value).WpnK.Value, 1e-9);
            Assert.AreEqual(1, Skills.At(Skills.SKILL["jx116"], 1).WpnK.Value, 1e-9); Assert.AreEqual(1.25, Skills.SKILL["jx116"].Ups[0].WpnMul, 1e-9);
            Assert.AreEqual(0.4, Skills.At(Skills.SKILL["jx123"], 1).WpnK.Value, 1e-9);

            // Hộ giáp: tâm pháp nền cho điểm (Võ Đang Kiếm Kinh nội 80), trừ thẳng ở đòn giữa người với người, sau phần xuyên giáp
            Assert.AreEqual(80, Skills.At(Skills.SKILL["jx125"], 1).Passive["marmor"], 1e-9); Assert.AreEqual(80, Skills.At(Skills.SKILL["jx21"], 1).Passive["parmor"], 1e-9);
            var bv = Skills.At(Skills.SKILL["jx121"], 7); Assert.AreEqual(85, bv.Debuff.ArmorDec.Value, 1e-9); Assert.AreEqual(5, Skills.At(Skills.SKILL["jx121"], 1).Debuff.ArmorDec.Value, 1e-9);
            Assert.AreEqual(-0.05, Skills.SKILL["jx121"].Ups[1].Debuff.PdefR.Value, 1e-9);
            int landed = 0;
            double Duel(double armor, double dec)
            {
                landed = 0;
                var c = Chars.SimChar("Đấu sĩ", BotConfig.DefaultBot(), "tho"); c.Lvl = 30; c.Fame = 300; c.Side = Points.SIDE_TONG;
                var gd = new Game(c, 11); gd.Refresh(); Assert.IsTrue(gd.StartDuel(1)); gd.Duel.Wait = 0; var op = gd.Mobs.Find(x => x.Id == gd.Duel.MobId);
                op.St.Patk = op.St.PatkMin = op.St.PatkMax = op.St.Matk = op.St.MatkMin = op.St.MatkMax = 50000;
                var pl = gd.Player; pl.St.PArmor = pl.St.MArmor = armor; if (dec > 0) pl.Buffs.Add(new Buff { Id = "xuyen", Name = "xuyen", T = 99, Dur = 99, Good = false, ArmorDec = dec });
                pl.St.HpMax = 1e9; double sum = 0; for (int i = 0; i < 30; i++) { pl.Hp = pl.St.HpMax; pl.Mp = 0; double h = pl.Hp; Call(gd, "Hit", op, pl, 1.0, null); sum += h - pl.Hp; if (h > pl.Hp) landed++; }
                return sum;
            }
            // cùng hạt giống nên cùng các đòn trúng, đòn né (sát thương 0) như nhau ở ba trận
            double none = Duel(0, 0); int n = landed; double armored = Duel(200, 0), pierced = Duel(200, 150);
            Assert.Greater(n, 5); Assert.Greater(none, n * 400.0, "đòn đấu thủ đủ lớn để thấy phần trừ");
            Assert.AreEqual(n * 200, none - armored, 1e-6, "hộ giáp 200 trừ đúng 200 mỗi đòn trúng");
            Assert.AreEqual(n * 50, none - pierced, 1e-6, "xuyên 150 thì còn trừ 50");
        }

        [Test]
        public void Vong4Lo15ChenhCap()
        {
            // Mục tiêu cao hơn 50 cấp: phần sát thương của chiêu chỉ có hiệu lực 100 − 0,2 × 50 = 90% (đòn vẫn trúng); bằng cấp thì 100%
            int Fails(int up)
            {
                var (g, m) = Dummy("caibang", "jx12"); var p = g.Player; var sd = Skills.At(Skills.SKILL["jx116"], 1);
                m.Lvl = p.Lvl + up; m.St.HpMax = 1e12; int f = 0;
                for (int i = 0; i < 600; i++)
                {
                    m.Hp = m.St.HpMax; g.Events.Clear(); Call(g, "Hit", p, m, 1.0, sd);
                    bool miss = g.Events.Exists(e => e is MissEvent); if (!miss && m.Hp >= m.St.HpMax) f++;
                }
                return f;
            }
            Assert.AreEqual(0, Fails(0), "bằng cấp thì đòn trúng luôn trừ máu");
            int f50 = Fails(50); Assert.Greater(f50, 600 * 0.04); Assert.Less(f50, 600 * 0.16);
        }

        [Test]
        public void Vong4Lo15DuLieu()
        {
            // Chánh Khí Tiễn: độc đúng JX2 22% → 66% lực đánh mỗi giây (bỏ bảng quy đổi cũ 1,32 → 1,5 đè lên)
            var ck = Skills.SKILL["jx740"]; Assert.AreEqual(0.22, Skills.At(ck, 1).Debuff.Dps.Value, 1e-9); Assert.AreEqual(0.66, Skills.At(ck, 9).Debuff.Dps.Value, 1e-9);
            Assert.IsFalse(ck.LvTab != null && ck.LvTab.Has("Debuff.Dps"));
            // tầng: Vô Thường côn pháp đánh lui 0,8 ô, Vô Tướng Thần Công +5% tỉ lệ ngoại phòng, Khu Xà mọi thức +25% và đánh lui 0,5 ô
            Assert.AreEqual(0.8, Skills.SKILL["jx28"].Ups[0].Push, 1e-9); Assert.AreEqual(0.05, Skills.SKILL["jx53"].Ups[0].Buff.PdefR.Value, 1e-9);
            var kx = Skills.SKILL["jx116"].Ups[0]; Assert.IsTrue(kx.All); Assert.AreEqual(0.5, kx.Push, 1e-9);
            // Lục Hợp Quyền Pháp choáng 2 giây theo script server
            Assert.AreEqual(2, Skills.At(Skills.SKILL["jx110"], 1).Debuff.Dur, 1e-9);
            // Túy Điệp: kháng làm chậm 0 tới cấp 4, 10%, 20%; tầng lực đánh +5%, tầng 3 thêm tốc chạy 10%
            var td = Skills.SKILL["jx111"]; Assert.IsFalse(Skills.At(td, 4).Buff.CcSlow > 0); Assert.AreEqual(0.1, Skills.At(td, 5).Buff.CcSlow.Value, 1e-9); Assert.AreEqual(0.2, Skills.At(td, 8).Buff.CcSlow.Value, 1e-9);
            Assert.AreEqual(0.35, Skills.At(td, 8).Ups[0].Buff.AtkP.Value, 1e-9); Assert.AreEqual(0.1, td.Ups[1].Buff.Speed.Value, 1e-9);
            // Võ Đang Kiếm Pháp không được tốc đánh rút ngắn; Thế Vân Tung tầm 5,33, 6,4, 7, 7 ô
            Assert.IsTrue(Skills.SKILL["jx126"].NoHaste == true); Assert.AreEqual(6.4, Skills.At(Skills.SKILL["jx151"], 2).Range, 1e-9);
            // Ngự Phong Quyết tầng 2 né +30%; Yên Vũ Mê Li 5 mục tiêu mỗi nhịp; Vô Thiên Ma Công 1 mục tiêu mỗi nhịp
            Assert.AreEqual(0.3, Skills.SKILL["jx1022"].Ups[0].Buff.Dodge.Value, 1e-9);
            Assert.AreEqual(5, Skills.SKILL["jx1882"].MaxHit.Value, 1e-9); Assert.AreEqual(1, Skills.SKILL["jx775"].MaxHit.Value, 1e-9);
            // Ngự Kiếm Quyết: không còn thế đứng theo cấp; lên tầng thì tới nơi tỉ lệ phòng +100%, tốc chạy +50% trong 3 giây (tăng sức tốt)
            Assert.IsNull(Skills.SKILL["jx138"].Buff);
            var (g, t) = Dummy("vodang", "daogia"); var p = g.Player; g.C.Skills["jx138"] = 5; g.Refresh(); t.X = p.X + 4;
            p.St.Tier2 = 1; Assert.AreEqual("ok", g.Cast("jx138", t)); Run(g, 1.5);
            var nk = p.Buffs.Find(x => x.Id == "jx138"); Assert.IsNotNull(nk, "lên tầng thì có tăng sức");
            Assert.AreEqual(1, nk.PdefR.Value, 1e-9); Assert.AreEqual(0.5, nk.Speed.Value, 1e-9); Assert.IsTrue(nk.Good);
        }

        [Test]
        public void Vong4Lo16TocDanhTocThiTrien()
        {
            // Chủ dự án chốt 24/12/2026: tốc đánh (tiềm năng Thân pháp, Linh hoạt, state_attack_speed_add) chỉ rút ngắn đòn thường; chiêu chỉ theo
            // tốc thi triển (state_burst_enhance_rate)
            var (g, _) = Dummy("duonggia", "jx18"); var p = g.Player;
            var basic = Skills.SKILL[g.BasicId]; var skill = Skills.At(Skills.SKILL["jx735"], 1); Assert.IsFalse(basic.Cd > 0); Assert.Greater(skill.Cd, 0);
            p.St.Haste = 0.5; p.St.Burst = 0;
            Assert.AreEqual(basic.Cast / 1.5, (double)Call(g, "CastDur", p, basic), 1e-9, "đòn thường theo tốc đánh");
            Assert.AreEqual(skill.Cast, (double)Call(g, "CastDur", p, skill), 1e-9, "tốc đánh không rút ngắn chiêu");
            p.St.Burst = 0.2; Assert.AreEqual(skill.Cast / 1.2, (double)Call(g, "CastDur", p, skill), 1e-9, "chiêu theo tốc thi triển");
            // tiềm năng chỉ cho tốc đánh: dồn Thân pháp, Linh hoạt không sinh tốc thi triển; Dương Gia Cung Tâm Pháp 15% → 35% là tốc đánh
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Attr["phanxa"] = 300; c.Attr["cambien"] = 300; var st = Chars.CalcStats(c);
            Assert.Greater(st.Haste, 0); Assert.AreEqual(0, st.Burst, 1e-9);
            Assert.AreEqual(0.35, Skills.At(Skills.SKILL["jx733"], 10).Passive["haste"], 1e-9); Assert.IsFalse(Skills.SKILL["jx733"].Passive.Has("burst"));
            Assert.IsTrue(Skills.SKILL["jx45"].PassiveK.Has("burst.phanxa"), "Thiền Viên Công là tốc thi triển");
        }

        [Test]
        public void Vong4Lo16LienXaThuat()
        {
            // Liên Xạ Thuật (chủ dự án chốt 26/12/2026 theo server): 3 → 9 mũi theo cấp như mô tả JX2, mỗi mũi 77% → 99% đủ hệ số JX2; quạt 9 hướng chia đều
            // trong 20 độ, mỗi mũi một hướng chưa dùng, thứ tự ngẫu nhiên (MisslesForm 2, MissleGenerateOrder 3)
            var lx = Skills.SKILL["jx735"]; int[] n = { 3, 4, 5, 6, 7, 8, 9 };
            for (int l = 1; l <= 7; l++) Assert.AreEqual(n[l - 1], Skills.At(lx, l).Beats.Length, "số mũi cấp " + l);
            Assert.AreEqual(0.77, Skills.At(lx, 1).Coef, 1e-9); Assert.AreEqual(0.99, Skills.At(lx, 7).Coef, 1e-9);
            Assert.AreEqual(20, lx.Fan.Value, 1e-9); Assert.AreEqual(9, lx.FanN); Assert.IsNull(lx.Wobble);
            var (g, t) = Dummy("duonggia", "jx18"); var p = g.Player; g.C.Skills["jx735"] = 7; g.Refresh(); t.X = p.X + 5; t.Y = p.Y;
            int casts = 0, seenWide = 0;
            for (int round = 0; round < 12; round++)
            {
                g.Projs.Clear(); var ang = new List<double>();
                Assert.AreEqual("ok", g.Cast("jx735", t)); casts++;
                for (int i = 0; i < 60 && ang.Count < 9; i++)
                {
                    foreach (var pr in g.Projs) if (pr.Skill?.Id == "jx735" && !pr.Hit.Contains(-1)) { ang.Add(Math.Atan2(pr.Vy, pr.Vx) * 180 / Math.PI); pr.Hit.Add(-1); }
                    g.Tick(DT); g.Events.Clear();
                }
                Assert.AreEqual(9, ang.Count, "cấp 7 bắn 9 mũi");
                double aim = Math.Atan2(t.Y - p.Y, t.X - p.X) * 180 / Math.PI; var slots = new HashSet<long>();
                foreach (var a in ang) { double d = a - aim; Assert.LessOrEqual(Math.Abs(d), 10 + 1e-6, "trong quạt 20 độ"); slots.Add((long)Math.Round((d + 10) / 2.5)); if (Math.Abs(d) > 7) seenWide++; }
                Assert.AreEqual(9, slots.Count, "mỗi mũi một hướng của quạt 9 hướng");
                for (int i = 0; i < 80 && p.State == "cast"; i++) { g.Tick(DT); g.Events.Clear(); }
                Run(g, 1.2); t.X = p.X + 5; t.Y = p.Y; t.Hp = t.St.HpMax;
            }
            Assert.Greater(seenWide, 0, "có mũi ở mép quạt");
            // Cấp 1 bắn đúng 3 mũi: vòng phát nhịp đọc bản chiêu theo cấp (trước đọc bản gốc 7 nhịp nên cấp nào cũng bắn 7 mũi)
            for (int l = 1; l <= 3; l++)
            {
                g.C.Skills["jx735"] = l; g.Refresh(); Run(g, 2); g.Projs.Clear(); t.X = p.X + 5; t.Y = p.Y; t.Hp = t.St.HpMax; int shot = 0;
                Assert.AreEqual("ok", g.Cast("jx735", t));
                for (int i = 0; i < 80; i++)
                {
                    foreach (var pr in g.Projs) if (pr.Skill?.Id == "jx735" && !pr.Hit.Contains(-1)) { shot++; pr.Hit.Add(-1); }
                    g.Tick(DT); g.Events.Clear();
                }
                Assert.AreEqual(n[l - 1], shot, "cấp " + l + " bắn đúng số mũi");
            }
            // Mô tả ghi số mũi theo BeatN (client ghi 3 → 9) và sát thương tính sẵn cạnh phần trăm lực đánh, bỏ chữ "điểm" thừa
            var ds = SkillText.Jx2Desc("jx735");
            Assert.AreEqual("Liên tiếp bắn 3 tiễn, lực tấn công mỗi tiễn 77% lực đánh", SkillText.Jx2Lines(ds, 1, null)[2]);
            Assert.AreEqual("Liên tiếp bắn 5 tiễn, lực tấn công mỗi tiễn 84% (168–193) lực đánh",
                SkillText.Jx2Lines(ds, 3, null, (x, z) => Math.Floor(200 * x + z) + "–" + Math.Floor(230 * x + z))[2]);
            Assert.AreEqual("Liên tiếp bắn 9 tiễn, lực tấn công mỗi tiễn 99% lực đánh", SkillText.Jx2Lines(ds, 7, null)[2]);
        }

        /// <summary>Một lần đo ở bảng tốc Tích Dương Kiếm Khí: niệm tới lúc phóng, cả động tác, chu kỳ tung lặp; đòn thường; giây</summary>
        struct TocDo { public double Burst, Haste, Niem, DongTac, ChuKy, DonThuong; }
        static TocDo DoTichDuong(double burstAdd, double hasteAdd)
        {
            var (g, t) = Dummy("vodang", "daogia"); var p = g.Player; t.X = p.X + 4; t.Y = p.Y;
            if (burstAdd > 0) p.Buffs.Add(new Buff { Id = "thu_burst", Name = "Thử tốc xuất chiêu", T = 999, Dur = 999, Good = true, Burst = burstAdd });
            if (hasteAdd > 0) p.Buffs.Add(new Buff { Id = "thu_haste", Name = "Thử tốc đánh", T = 999, Dur = 999, Good = true, Haste = hasteAdd });
            var r = new TocDo { Burst = p.St.Burst + burstAdd, Haste = p.St.Haste + hasteAdd };
            // Tích Dương: đếm nhịp tới khi luồng kiếm khí bay ra (hết niệm) và tới khi dứt động tác
            g.Projs.Clear(); Assert.AreEqual("ok", g.Cast("jx136", t)); int n = 0, fired = -1;
            while (p.State == "cast" && n < 400) { g.Tick(DT); g.Events.Clear(); n++; if (fired < 0 && g.Projs.Exists(x => x.Skill?.Id == "jx136")) fired = n; }
            r.Niem = fired * DT; r.DongTac = n * DT;
            // Đòn thường của nhánh (còn ở chế độ thử: hình nhân không đánh trả, không có thọ thương cắt đòn)
            Run(g, 1); t.X = p.X + 1; t.Y = p.Y; p.Dir = 0; Assert.AreEqual("ok", g.Cast(g.BasicId, t)); n = 0;
            while (p.State == "cast" && n < 400) { g.Tick(DT); g.Events.Clear(); n++; }
            r.DonThuong = n * DT;
            // Chu kỳ tung lặp với hồi chiêu thật (bỏ chế độ thử để hồi chiêu không bị xóa mỗi nhịp; hình nhân đứng ngoài tầm đánh của nó):
            // lần tung sau sớm nhất cách lần trước bao lâu
            g.Testing = null; Run(g, 2); t.X = p.X + 4; t.Y = p.Y; p.Mp = p.St.MpMax; t.Hp = t.St.HpMax; Assert.AreEqual("ok", g.Cast("jx136", t)); n = 0;
            while (n < 400) { g.Tick(DT); g.Events.Clear(); n++; p.Mp = p.St.MpMax; if (p.State != "cast" && g.Cast("jx136", t) == "ok") break; }
            r.ChuKy = n * DT;
            return r;
        }

        [Test]
        public void TocXuatChieuVaTocDanhTichDuongKiemKhi()
        {
            // Chủ dự án 25/12/2026: tốc xuất chiêu tăng thì động tác chiêu nhanh hơn, niệm ngắn hơn; tốc đánh tăng thì chỉ đòn thường nhanh hơn.
            // Renderer nén clip vào đúng Actor.CastDur và mốc niệm (Hero3D, HudCast), nên đo CastDur của sim là đo tốc động tác
            var sd = Skills.SKILL["jx136"]; double cast = sd.Cast, imp = sd.Impact.Value, cd = sd.Cd;
            var goc = DoTichDuong(0, 0); var xc = DoTichDuong(0.3, 0); var dt = DoTichDuong(0, 0.5); var ca = DoTichDuong(0.3, 0.5);
            TestContext.Out.WriteLine($"Tích Dương Kiếm Khí: ra chiêu {cast} giây, phóng ở {imp * 100:0.#}%, hồi {cd} giây");
            TestContext.Out.WriteLine("| Mức | Tốc xuất chiêu | Tốc đánh | Niệm tới lúc phóng | Cả động tác | Chu kỳ tung lặp | Đòn thường |");
            foreach (var (nm, x) in new[] { ("Gốc", goc), ("+30% tốc xuất chiêu", xc), ("+50% tốc đánh", dt), ("Cả hai", ca) })
                TestContext.Out.WriteLine($"| {nm} | {x.Burst * 100:0.#}% | {x.Haste * 100:0.#}% | {x.Niem:0.00} | {x.DongTac:0.00} | {x.ChuKy:0.00} | {x.DonThuong:0.00} |");
            double k(TocDo x) => 1 + Math.Min(Attrs.CAPS.Haste, x.Burst);
            double h(TocDo x) => 1 + Math.Min(Attrs.CAPS.Haste, x.Haste);
            foreach (var x in new[] { goc, xc, dt, ca })
            {
                // một nhịp sai số vì sim đi từng 0,05 giây
                Assert.AreEqual(cast / k(x), x.DongTac, DT + 1e-9, "động tác chiêu = ra chiêu / (1 + tốc xuất chiêu)");
                Assert.AreEqual(cast * imp / k(x), x.Niem, DT + 1e-9, "niệm tới lúc phóng theo tốc xuất chiêu");
                Assert.AreEqual(cast / k(x) + cd, x.ChuKy, 2 * DT + 1e-9, "tung lặp = động tác + giãn cách xuất chiêu");
                Assert.AreEqual(Skills.Basic("vodang", "daogia").Cast / h(x), x.DonThuong, DT + 1e-9, "đòn thường = thời gian đòn / (1 + tốc đánh)");
            }
            Assert.Less(xc.DongTac, goc.DongTac - 0.3, "tốc xuất chiêu rút ngắn chiêu"); Assert.AreEqual(goc.DonThuong, xc.DonThuong, 1e-9, "tốc xuất chiêu không đổi đòn thường");
            Assert.Less(dt.DonThuong, goc.DonThuong - 0.2, "tốc đánh rút ngắn đòn thường"); Assert.AreEqual(goc.DongTac, dt.DongTac, 1e-9, "tốc đánh không đổi chiêu");
            Assert.AreEqual(goc.Niem, dt.Niem, 1e-9, "tốc đánh không rút ngắn niệm");
        }

        [Test]
        public void GianCachXuatChieuTinhTuLucDutDongTac()
        {
            // Chủ dự án 25/12/2026: giãn cách xuất chiêu tính từ lúc dứt động tác hoặc bị ngắt, hủy, không tính từ lúc bắt đầu ra chiêu
            var (g, t) = Dummy("duonggia", "jx18"); var p = g.Player; g.Testing = null; g.C.Skills["jx735"] = 1; g.Refresh();
            p.Mp = p.St.MpMax; t.X = p.X + 5; t.Y = p.Y;
            Assert.AreEqual("ok", g.Cast("jx735", t)); double cd = g.Cds["jx735"], dur = p.CastDur;
            Assert.AreEqual(1, cd, 1e-9); Assert.Greater(dur, 0.5, "Liên Xạ Thuật cấp 1 ra đòn 0,78 giây");
            for (int i = 0; i < 100 && p.State == "cast"; i++) { g.Tick(DT); g.Events.Clear(); Assert.AreEqual(cd, g.Cds["jx735"], 1e-9, "đang ra đòn thì hồi chiêu đứng yên"); }
            Assert.AreEqual("idle", p.State);
            Run(g, 0.9); Assert.AreEqual("cd", g.CanCast("jx735"), "0,9 giây sau khi dứt động tác vẫn còn hồi chiêu");
            Run(g, 0.15); Assert.AreEqual("ok", g.CanCast("jx735"), "đủ 1 giây sau khi dứt động tác thì tung lại được");
            // Bị ngắt giữa chừng (bị kéo, đẩy lúc đang ra đòn đặt người chơi về idle): hồi chiêu trôi từ lúc ngắt
            Assert.AreEqual("ok", g.Cast("jx735", t)); g.Tick(DT); g.Events.Clear();
            p.State = "idle"; p.StateT = 0;
            Run(g, 1.05); Assert.AreEqual("ok", g.CanCast("jx735"), "bị ngắt thì hồi chiêu tính từ lúc ngắt");
        }

        [Test]
        public void Vong4Lo17()
        {
            // Tiêu Dao Du bỏ kẹp: tốc đánh 35% → 75% đúng JX2 (chủ dự án chốt 25/12/2026)
            var td = Skills.SKILL["jx109"]; Assert.AreEqual(0.35, Skills.At(td, 1).Passive["haste"], 1e-9); Assert.AreEqual(0.75, Skills.At(td, 5).Passive["haste"], 1e-9);
            // Yếu quyết Võ Đang theo chữ JX2 (jue.tsv)
            StringAssert.Contains("60%", Skills.SKILL["jx132"].Yq); StringAssert.Contains("12%", Skills.SKILL["jx132"].Yq);
            StringAssert.Contains("36 giây", Skills.SKILL["jx137"].Yq); StringAssert.Contains("500", Skills.SKILL["jx139"].Yq);
        }

        [Test]
        public void Vong4Lo18()
        {
            // Tẩy Tủy Kinh: không có hệ số lực đánh; giảm phòng 20% → 40% rồi giữ, trừ 0 → 100 điểm phòng, làm chậm chỉ từ cấp 16
            var tt = Skills.SKILL["jx57"]; Assert.AreEqual(0, tt.Coef, 1e-9);
            Assert.AreEqual(-0.4, Skills.At(tt, 20).Debuff.PdefP.Value, 1e-9); Assert.AreEqual(-0.4, Skills.At(tt, 5).Debuff.MdefP.Value, 1e-9);
            Assert.IsFalse(Skills.At(tt, 15).Debuff.Slow > 0); Assert.AreEqual(0.05, Skills.At(tt, 16).Debuff.Slow.Value, 1e-9); Assert.AreEqual(-100, Skills.At(tt, 20).Debuff.Pdef.Value, 1e-9);
            Assert.AreEqual(0, Skills.SKILL["jx32"].Coef, 1e-9, "Phật tượng Dịch Cân Kinh không có phần lực đánh");
            // Vô Ngã Tâm Pháp tầng Thiên Địa Vô Ngã: gánh thêm 5%, chặn thêm; Bất Diệt Tâm Pháp phủ đồng đội 7,5 ô
            var vn = Skills.SKILL["jx132"]; Assert.AreEqual(0.3, Skills.At(vn, 1).Ups[0].Buff.MpGuard.Value, 1e-9); Assert.AreEqual(11, Skills.At(vn, 9).Ups[0].Buff.MpGuardK.Value, 1e-9);
            Assert.AreEqual(7.5, Skills.SKILL["jx85"].AllyR.Value, 1e-9);
            // Cửu Vỹ Hoa Tiên Quyết: người bị đánh mất 28% → 85% sinh lực tối đa; Linh Miêu Vận tầng giảm thêm 5% chính xác
            Assert.AreEqual(0.28, Skills.At(Skills.SKILL["jx1230"], 1).HpPct.Value, 1e-9); Assert.AreEqual(0.85, Skills.At(Skills.SKILL["jx1230"], 20).HpPct.Value, 1e-9);
            Assert.AreEqual(-0.05, Skills.SKILL["jx1167"].Ups[0].Debuff.AccP.Value, 1e-9); Assert.AreEqual(-90, Skills.At(Skills.SKILL["jx1167"], 4).Ups[0].Debuff.Acc.Value, 1e-9);
            // Thái Ất Tiêu Diêu Công: không tốc đánh; kháng định thân, đánh lui 10% cộng 0,03% mỗi điểm Thân pháp (trần 30%, 100%)
            var (g, _) = Dummy("vodang", "jx15"); var p = g.Player; g.C.Skills["jx149"] = 5; g.Refresh();
            Assert.AreEqual("ok", g.Cast("jx149")); Run(g, 2); var b = p.Buffs.Find(x => x.Id == "jx149"); Assert.IsNotNull(b); Assert.IsNull(b.Haste);
            double dex = p.St.Pts[Array.IndexOf(Attrs.ATTR_IDS, "phanxa")];
            Assert.AreEqual(Math.Min(0.3, 0.1 + 0.0003 * dex), b.CcRoot.Value, 1e-9); Assert.AreEqual(Math.Min(1, 0.1 + 0.0003 * dex), b.CcKnock.Value, 1e-9);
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
