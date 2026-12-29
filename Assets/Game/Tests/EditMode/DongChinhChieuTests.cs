// Dòng bộ, dòng cố định loại chỉnh chiêu (docs/thiet-ke/trang-bi-su-mon-chien-truong.md mục 10.2; Data/SkillMods.cs giải, Sim/Game.GearMods.cs
// đổ vào bảng chỉnh chiêu của yếu quyết): giải mã như ThuongHai.SkillLine và bảng skill_adjust.txt, người chơi mặc bộ Chiến Cuồng, trang sức
// Uy Hổ (cùng loại dòng của Hỏa Phụng), người chơi ảo trên lôi đài mặc bộ sư môn có dòng chỉnh chiêu.
using System;
using System.Collections.Generic;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class DongChinhChieuTests
    {
        static Game Ready(string sect, string branch)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 7); g.StartTest(sect, branch);
            g.C.Lvl = 100; g.Refresh(); g.Events.Clear(); return g;
        }
        static Item Wear(Game g, string slot, string tpl)
        {
            var t = Jx2Items.Get(tpl); Assert.IsNotNull(t, tpl);
            var it = Items.FromTpl(t, g.C.NextId++, g.C.Sect); g.C.Equip[slot] = it; Assert.IsTrue(Chars.IsActive(g.C, it), tpl); return it;
        }
        static List<SkillMod> Mods(string row) { var r = Jx2Attrs.Get(row); Assert.IsNotNull(r, row); return SkillMods.Of(r, 1); }
        static SkillMod One(List<SkillMod> l, string skill, string kind) { var x = l.Where(m => m.Skill == skill && m.Kind == kind).ToList(); Assert.AreEqual(1, x.Count, skill + " " + kind + ": " + string.Join("; ", l)); return x[0]; }

        [Test]
        public void GiaiMaDongSpec()
        {
            // 529 "Nhiên Mục Đao Pháp, Vô Thường Côn Pháp lực công kích tăng 10%": 17694820 / 10 = 27 · 65536 + 10, hai hiệu ứng hai chiêu
            var m529 = Mods("529"); Assert.AreEqual(10, One(m529, "jx27", SkillMods.DMG).V); Assert.AreEqual(10, One(m529, "jx28", SkillMods.DMG).V);
            Assert.IsTrue(m529.All(SkillMods.Live));
            // 498 "Kim Chung Tráo duy trì lâu dài": 65535% thời gian
            Assert.AreEqual(SkillMods.FOREVER, One(Mods("498"), "jx26", SkillMods.PERSIST).V);
            // 530 giãn cách giảm 5 giây = 90 khung cho ba chiêu (spec_1, spec_2, spec_3 là ba ô trạng thái)
            var m530 = Mods("530"); foreach (var id in new[] { "jx401", "jx975", "jx1426" }) Assert.AreEqual(90, One(m530, id, SkillMods.CD).V, id);
            // 536 tốc độ xuất chiêu +30%; 532 lời ghi "kéo dài 20%" nhưng số gói là 30, game theo số gói như engine; 538 nội lực −30% của Tỏa
            // Nguyên Công (game chưa có chiêu)
            Assert.AreEqual(30, One(Mods("536"), "jx404", SkillMods.CAST).V);
            Assert.AreEqual(30, One(Mods("532"), "jx403", SkillMods.PERSIST).V);
            var m538 = Mods("538"); Assert.IsTrue(m538.All(m => m.Skill == null)); Assert.IsFalse(SkillMods.RowLive(Jx2Attrs.Get("538"), 1));
            // Phúc Thủy Tâm Pháp là tâm pháp bị động, game không có hồi chiêu: chưa có tác dụng
            Assert.IsFalse(SkillMods.RowLive(Jx2Attrs.Get("503"), 1));
            // Dòng cố định 852 (Liên Kiếm Diệu Dương): giãn cách Liên Hoa Tâm Kinh 270 khung (về 0) cùng cơ chế
            Assert.AreEqual(270, One(Mods("852"), "jx81", SkillMods.CD).V); Assert.IsTrue(SkillMods.RowLive(Jx2Attrs.Get("852"), 1));
            // Dòng thường không phải dòng chỉnh chiêu
            Assert.IsFalse(SkillMods.Is(Jx2Attrs.Get("110"))); Assert.AreEqual(0, SkillMods.Of(Jx2Attrs.Get("110"), 1).Count);
        }

        [Test]
        public void GiaiMaSkillAdjust()
        {
            // 13626 (Uy Hổ, Hỏa Phụng Vô Thường): hàng 1 của skill_adjust.txt, chiêu con 172–174 của Đạt Ma Võ Kinh gộp về jx31, cộng 3 giây choáng
            var a = Mods("13626"); Assert.AreEqual(3, One(a, "jx31", SkillMods.DUR).V); Assert.IsTrue(SkillMods.Live(a[0]));
            // 13629: ba hàng 4, 5, 6 cho Truy Tâm Tiễn, Bạo Vũ Lê Hoa Châm, Mãn Thiên Hoa Vũ +30%
            var b = Mods("13629"); foreach (var id in new[] { "jx65", "jx70", "jx73" }) Assert.AreEqual(30, One(b, id, SkillMods.DMG).V, id);
            // 13633: giảm ngoại công và nội công 25% của Bá Vương Tạ Giáp gộp làm một giảm công
            Assert.AreEqual(25, One(Mods("13633"), "jx121", SkillMods.DEB_ATK).V);
            // 13628: Vô Ảnh Cước bớt 1 ô tụ khí; 13636 giãn cách −30% ba chiêu thương; 13640 Ngũ Lôi +30%, chiêu phụ +20%
            Assert.AreEqual(-1, One(Mods("13628"), "jx42", SkillMods.QI).V);
            foreach (var id in new[] { "jx724", "jx729", "jx731" }) Assert.AreEqual(-30, One(Mods("13636"), id, SkillMods.CD_P).V, id);
            var n = Mods("13640"); Assert.AreEqual(30, One(n, "jx1029", SkillMods.DMG).V); Assert.AreEqual(20, One(n, "jx1029", SkillMods.UP2).V);
            Assert.AreEqual(20, One(n, "jx1029", SkillMods.UP3).V);
            // 13632 Tỏa Hầu Cầm Nã Thủ: tỷ lệ ngoại phòng mục tiêu −100%
            Assert.AreEqual(100, One(Mods("13632"), "jx108", SkillMods.DEB_DEF).V);
            // Loại game chưa có cơ chế (Dư Âm Nhiễu Lương x2) hay chiêu bị động thì chưa có tác dụng
            Assert.IsFalse(SkillMods.RowLive(Jx2Attrs.Get("14958"), 1));
            Assert.IsFalse(SkillMods.RowLive(Jx2Attrs.Get("13635"), 1), "Võ Đang Kỳ Kinh bị động");
        }

        [Test]
        public void ChienCuongTucGiaNguoiChoi()
        {
            var g = Ready("thieulam", "jx2");
            // Kim Cang Phục Ma Khuyên là chiêu mật tịch: coi như đang mang cuốn dạy nó (Thử võ công không đồng bộ chiêu mật tịch theo cuốn)
            g.C.Skills["jx401"] = 10; g.Refresh();
            double coef = g.SkillAt("jx27").Coef, coef28 = g.SkillAt("jx28").Coef, cd = g.SkillAt("jx401").Cd, dur = g.SkillAt("jx26").Buff.Dur;
            Assert.Greater(cd, 5); Assert.Greater(dur, 0);
            // Ba món: bật 2 trên 3 dòng (Kim Chung Tráo duy trì lâu dài, Nhiên Mộc, Vô Thường +10%), chưa giảm giãn cách
            Wear(g, "armor", "100_30143"); Wear(g, "helm", "103_30143"); Wear(g, "pants", "101_30143"); g.Refresh();
            var suit = Jx2Attrs.SuitOf(Jx2Items.Get("100_30143")); Assert.AreEqual(2, Jx2Attrs.SuitOn(suit, 3));
            for (int k = 0; k < 3; k++) Assert.IsTrue(Jx2Attrs.SuitLineLive(suit, k), "dòng " + k + " có tác dụng, thẻ đồ bỏ chữ chưa có tác dụng");
            Assert.AreEqual(coef * 1.1, g.SkillAt("jx27").Coef, 1e-9); Assert.AreEqual(coef28 * 1.1, g.SkillAt("jx28").Coef, 1e-9);
            Assert.AreEqual(dur * (1 + SkillMods.FOREVER / 100.0), g.SkillAt("jx26").Buff.Dur, 1e-6, "duy trì lâu dài");
            Assert.AreEqual(cd, g.SkillAt("jx401").Cd, 1e-9);
            StringAssert.Contains("sát thương +10%", g.JueNote("jx27")); StringAssert.Contains("duy trì lâu dài", g.JueNote("jx26"));
            // Đủ bốn món: Kim Cang Phục Ma Khuyên giảm 5 giây (90 khung)
            Wear(g, "weapon", "3_30143"); g.Refresh();
            Assert.AreEqual(Math.Max(Math.Min(cd, 0.5), cd - 5), g.SkillAt("jx401").Cd, 1e-9);
            // Cùng đường với người chơi ảo (GearSkillAt dùng cho PkJue): cùng số
            Assert.AreEqual(g.SkillAt("jx27").Coef, Game.GearSkillAt(g.C, "jx27").Coef, 1e-9);
            Assert.AreEqual(g.SkillAt("jx401").Cd, Game.GearSkillAt(g.C, "jx401").Cd, 1e-9);
            // Chiêu chưa học thì không chỉnh (dòng thứ ba chỉ có tác dụng khi mang mật tịch Kim Cang Phục Ma Khuyên)
            g.C.Skills.Delete("jx401"); Assert.IsNull(Game.GearSkillAt(g.C, "jx401")); g.C.Skills["jx401"] = 10;
            // Tháo đồ thì về như cũ
            foreach (var s in new[] { "armor", "helm", "pants", "weapon" }) g.C.Equip[s] = null;
            g.Refresh(); Assert.AreEqual(coef, g.SkillAt("jx27").Coef, 1e-9); Assert.AreEqual(cd, g.SkillAt("jx401").Cd, 1e-9);
        }

        [Test]
        public void UyHoVoThuongChoangDatMaVoKinh()
        {
            // Trang sức Uy Hổ Nguyên Soái Vô Thường (bộ hai ô, dòng 13626 cùng loại với bộ Hỏa Phụng Tướng Quân): choáng Đạt Ma Võ Kinh 2 lên 5 giây
            var g = Ready("thieulam", "jx2");
            var d0 = g.SkillAt("jx31").Debuff; Assert.IsNotNull(d0); double dur = d0.Dur;
            Wear(g, "ring", "102_31762"); Wear(g, "pendant", "102_31784"); g.Refresh();
            var suit = Jx2Attrs.SuitOf(Jx2Items.Get("102_31762")); Assert.AreEqual(suit.Lines.Count, Jx2Attrs.SuitOn(suit, 2));
            Assert.AreEqual(dur + 3, g.SkillAt("jx31").Debuff.Dur, 1e-9);
            Assert.AreEqual(2, dur, 1e-9, "gốc 2 giây như lời dòng");
        }

        [Test]
        public void HoaPhungVoTongBotTuKhi()
        {
            // Bộ Tống Hỏa Phụng Tướng Quân của Võ Tông (31560, sáu ô): dòng 13628 (state_skill_adjust hàng 3) cho Vô Ảnh Cước bớt 1 ô tụ khí khi đủ bộ
            var g = Ready("thieulam", "votong");
            double qi0 = g.SkillAt("jx42").Qi ?? 0; Assert.Greater(qi0, 1);
            Wear(g, "armor", "100_30315"); Wear(g, "helm", "103_30315"); Wear(g, "pants", "101_30315"); Wear(g, "ring", "102_30232"); Wear(g, "weapon", "0_30332");
            g.Refresh(); Assert.AreEqual(qi0, g.SkillAt("jx42").Qi ?? 0, 1e-9, "năm món chưa bật dòng thứ năm");
            Wear(g, "pendant", "102_30296"); g.Refresh();
            var suit = Jx2Attrs.SuitOf(Jx2Items.Get("100_30315")); Assert.AreEqual(suit.Lines.Count, Jx2Attrs.SuitOn(suit, 6));
            Assert.AreEqual(qi0 - 1, g.SkillAt("jx42").Qi ?? 0, 1e-9);
            Assert.AreEqual(qi0 - 1, Game.GearSkillAt(g.C, "jx42").Qi ?? 0, 1e-9, "người chơi ảo mặc cùng bộ cũng bớt");
            Assert.IsTrue(Jx2Attrs.SuitLineLive(suit, suit.Lines.FindIndex(l => l.Row.Id == "13628")));
        }

        [Test]
        public void XacSuatXuatChieuCongVaoLenTang()
        {
            // 491 "Xác suất xuất chiêu" (state_cast_technique_rate) trên Cầm Diệu Dương cộng thẳng vào xác suất lên tầng 2, tầng 3 như Khởi Vũ
            // (chủ dự án chốt 29/12/2026); dòng 13326 của Cầm Chiến Cuồng có cùng hiệu ứng ở vị trí thứ hai
            var t = Jx2Items.Get("10_8997"); var f = Jx2Attrs.FixedOf(t).First(x => x.Row.Id == "491");
            Assert.AreEqual("tierP", f.Live[0].K); Assert.IsTrue(Jx2Attrs.FixedLineLive(f));
            Assert.That(f.Live[0].V, Is.InRange(0.01, 0.1), "phần trăm ghi dạng phần");
            Assert.IsTrue(Jx2Attrs.FixedOf(Jx2Items.Get("10_30155")).First(x => x.Row.Id == "13326").Live.Any(a => a.K == "tierP"));
            var g = Ready("ngami", "jx9"); g.C.Equip["weapon"] = null; g.Refresh();
            var st0 = Chars.CalcStats(g.C);
            Wear(g, "weapon", "10_8997"); var st = Chars.CalcStats(g.C);
            Assert.AreEqual(Math.Min(Attrs.CAPS.Tier2, st0.Tier2 + f.Live[0].V), st.Tier2, 1e-9);
            Assert.AreEqual(Math.Min(Attrs.CAPS.Tier3, st0.Tier3 + f.Live[0].V), st.Tier3, 1e-9);
            Assert.Greater(st.Tier2, st0.Tier2);
            // Đồng đội AI và đối thủ PK gieo lên tầng chung một hàm (Game.RollUp): Tier3 đầy thì luôn lên tầng 3, cả hai bằng 0 mà cấp chiêu
            // chưa có xác suất thì giữ tầng 1
            var sd = Skills.SKILL["jx31"]; Assert.IsNotNull(sd.Ups); Assert.Greater(sd.Ups.Length, 1);
            var full = new Stats { Tier2 = 1, Tier3 = 1 }; Assert.AreSame(sd.Ups[1], Game.RollUp(sd, 1, full, new Rng(3)));
            var only2 = new Stats { Tier2 = 1, Tier3 = -1 }; Assert.AreSame(sd.Ups[0], Game.RollUp(sd, 1, only2, new Rng(3)));
        }

        [Test]
        public void NguoiChoiAoTrenLoiDaiCungChinhChieu()
        {
            // Đấu thủ lôi đài hạng đầu (không mang sách, bộ sư môn 3 Đạt Ma Kim Cang: Trảm Ma Đao Pháp, Phong Ma Côn Pháp +15%) dựng bộ chiêu PK
            // qua PkNew, PkJue rồi PkKit: số liệu chiêu phải đúng như GearSkillAt của nhân vật đấu thủ, và có chiêu được chỉnh
            var c = Chars.SimChar("Đấu sĩ", BotConfig.DefaultBot(), "tho"); c.Lvl = 90; c.Fame = 300; c.Side = Points.SIDE_TONG;
            var g = new Game(c, 11); g.Refresh(); Assert.IsTrue(g.TestBoost("vodang", "daogia")); g.Refresh();
            Assert.IsTrue(g.StartDuel(0, "thieulam", "jx2"), g.DuelWhy());
            var dc = g.Duel.Char; Assert.IsNotNull(g.Duel.Kit);
            int changed = 0;
            foreach (var sd in g.Duel.Kit)
            {
                var want = Game.GearSkillAt(dc, sd.Id); Assert.IsNotNull(want, sd.Id);
                Assert.AreEqual(want.Coef, sd.Coef, 1e-9, sd.Id); Assert.AreEqual(want.Cd, sd.Cd, 1e-9, sd.Id); Assert.AreEqual(want.Cast, sd.Cast, 1e-9, sd.Id);
                Assert.AreEqual(want.Buff?.Dur ?? 0, sd.Buff?.Dur ?? 0, 1e-9, sd.Id); Assert.AreEqual(want.Debuff?.Dur ?? 0, sd.Debuff?.Dur ?? 0, 1e-9, sd.Id);
                var b = Skills.At(Skills.SKILL[sd.Id], dc.Skills[sd.Id]);
                if (Math.Abs(b.Coef - sd.Coef) > 1e-9 || Math.Abs(b.Cd - sd.Cd) > 1e-9 || Math.Abs((b.Buff?.Dur ?? 0) - (sd.Buff?.Dur ?? 0)) > 1e-9) changed++;
            }
            Assert.Greater(changed, 0, "đấu thủ mặc bộ sư môn có dòng chỉnh chiêu: " + string.Join(", ", dc.Equip.Where(kv => kv.Value?.T != null).Select(kv => kv.Value.T)));
            // Đánh vài giây không lỗi
            for (int i = 0; i < Arena.READY * 20 + 200; i++) { g.Tick(0.05); g.Events.Clear(); }
        }
    }
}
