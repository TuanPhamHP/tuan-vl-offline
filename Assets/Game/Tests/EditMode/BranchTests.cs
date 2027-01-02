// Nhánh và cấp chiêu kiểu mới (vo-cong.md mục 6, 7, 10): nội suy số liệu theo cấp chiêu, cấp nhân vật cần (cấp học sư phụ JX2),
// bái sư chọn nhánh, học và lên cấp chiêu bằng kinh nghiệm và tiền, migrate save bản 8 lên 9, thử võ công theo nhánh. Võ Đang Đạo Gia
// dùng chiêu sinh từ JX2 (route 14) từ save bản 17; các test cơ chế riêng của bộ làm tay cũ (tường kiếm, kiếm tỏa, kiếm triệu hồi) đã bỏ.
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Save;
using LacKiem.Sim;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class BranchTests
    {
        static SkillDef S(string id) => Skills.SKILL[id];

        [Test]
        public void NoiSuyTheoCapChieu()
        {
            // Đòn thường của nhánh: 100% lực đánh ở mọi cấp như JX2 (nền chiến đấu JX2), 1,5 giây mỗi đòn
            var kp = S("jxb14");
            Assert.AreEqual(1.0, Skills.At(kp, 1).Coef, 1e-3, "đòn thường cấp 1");
            Assert.AreEqual(1.0, Skills.At(kp, 20).Coef, 1e-3, "đòn thường cấp 20");
            Assert.AreEqual(1.5, Skills.At(kp, 1).Cast, 1e-3, "đòn thường 27 khung như JX2");
            Assert.AreEqual(Skills.At(kp, 20).Coef, Skills.At(kp, 99).Coef, 1e-9, "quá cấp tối đa phải kẹp ở cấp 20");
            // Chiêu JX2 cấp tối đa 7: nội lực, hệ số nội suy tuyến tính giữa cấp 1 và cấp 7; không nhân CHANT_DMG (không phải niệm ấn)
            var td = S("jx136"); Assert.AreEqual(7, Skills.MaxLv(td));
            Assert.AreEqual(td.Mp, Skills.At(td, 1).Mp); Assert.AreEqual(td.Hi.Mp.Value, Skills.At(td, 7).Mp);
            Assert.AreEqual(td.Coef + (td.Hi.Coef.Value - td.Coef) * 3 / 6, Skills.At(td, 4).Coef, 1e-9, "hệ số cấp 4");
            Assert.AreEqual(Skills.At(td, 7).Coef, Skills.At(td, 99).Coef, 1e-9);
            // Trấn phái: tối đa 20 cấp
            var tc = S("jx146"); Assert.AreEqual(20, Skills.MaxLv(tc)); Assert.IsTrue(tc.Ult); Assert.AreEqual("Vô Thượng Thái Cực Kiếm", tc.Name);
            // Hiệu ứng xấu và tâm pháp cũng nội suy
            var tm = S("jx134");
            Assert.AreEqual(tm.Debuff.Slow.Value, Skills.At(tm, 1).Debuff.Slow.Value, 1e-9); Assert.AreEqual(tm.Hi.Debuff.Slow.Value, Skills.At(tm, 6).Debuff.Slow.Value, 1e-9, "làm chậm cấp cao nhất");
            Assert.AreEqual(tm.Hi.Debuff.Dur, Skills.At(tm, 6).Debuff.Dur, 1e-9, "thời gian làm chậm cấp cao nhất");
            Assert.AreEqual(S("jx125").Hi.Passive["mpP"], Skills.At(S("jx125"), 10).Passive["mpP"], 1e-9, "nội lực tối đa cấp 10");
            // Chiêu kiểu cũ (Tân Thủ) trả chính nó
            Assert.AreSame(S("tt2"), Skills.At(S("tt2"), 5));
        }

        [Test]
        public void CapNhanVatCan()
        {
            // Cấp học theo script sư phụ JX2 (Võ Đang đạo gia): Kiếm Kinh 1@10, 2@11, 10@27; trấn phái 1@80 … đủ 20 cấp ở cấp 125
            Assert.AreEqual(10, Skills.NeedLvl(S("jx125"), 1)); Assert.AreEqual(11, Skills.NeedLvl(S("jx125"), 2)); Assert.AreEqual(27, Skills.NeedLvl(S("jx125"), 10));
            Assert.AreEqual(80, Skills.NeedLvl(S("jx146"), 1)); Assert.AreEqual(125, Skills.NeedLvl(S("jx146"), 20), "trấn phái lên đủ 20 cấp ở cấp 125");
            // Chiêu kiểu cũ giữ luật mỗi tầng thêm 2 cấp
            Assert.AreEqual(S("tt2").Unlock + 3, Skills.NeedLvl(S("tt2"), 3));
        }

        /// <summary>Nhân vật Tân Thủ đứng cạnh Sứ giả Tịch Phong</summary>
        static Game AtEnvoy(out Char c)
        {
            c = Chars.SimChar("Đạo Sĩ", BotConfig.DefaultBot()); var g = new Game(c, 5);
            // Đủ danh vọng cho mọi chiêu thường: các test ở đây xét cấp, kinh nghiệm, tiền; điều kiện danh vọng có test riêng (PointsTests)
            c.Fame = Points.FAME_SKILL_MAX;
            g.GoNpc("sugia");
            for (int i = 0; i < 400 && !g.Near("sect"); i++) { g.Tick(0.05); g.Events.Clear(); }
            Assert.IsTrue(g.Near("sect"), "không đi tới được Sứ giả Tịch Phong");
            return g;
        }

        [Test]
        public void BaiSuChonNhanh()
        {
            var g = AtEnvoy(out var c); c.Lvl = Skills.SECT_JOIN_LVL;
            Assert.IsFalse(g.JoinSect("vodang", "khongco"), "nhận nhánh không có");
            Assert.IsTrue(g.JoinSect("vodang", "daogia"), "không bái sư được Võ Đang Đạo Gia");
            Assert.AreEqual("daogia", c.Branch);
            Assert.AreEqual("jxb14", string.Join(",", c.Skills.Keys()), "chỉ học đòn thường");
            Assert.AreEqual("jxb14", g.BasicId);
            Assert.AreEqual(23, g.MySkills.Count, "Đạo Gia: đòn thường và 22 chiêu sư phụ dạy (route 14)");
            Assert.AreEqual(Skills.Branch("vodang", "daogia").Dmg, Skills.DmgOf(c.Sect, c.Branch));
            Assert.IsFalse(Skills.NeedBranch(c.Sect, c.Branch));
            // Phái chưa làm tay cũng đã có hệ phái sinh từ JX2 (SkillsJx2): bái sư không nêu nhánh thì vào hệ đầu, đòn thường của hệ đó
            var g2 = AtEnvoy(out var c2); c2.Lvl = Skills.SECT_JOIN_LVL;
            Assert.IsTrue(g2.JoinSect("ngami") && c2.Branch == "jx8" && g2.BasicId == "jxb8", "Nga Mi hệ JX2 hỏng");
            // Mười phái đều bái sư được và phái nào cũng có ít nhất một hệ
            Assert.AreEqual(10, Skills.JOINABLE.Length);
            foreach (var id in Skills.JOINABLE) Assert.IsTrue(Skills.BranchesOf(id).Count > 0 && Skills.Basic(id, Skills.BranchesOf(id)[0].Id) != null, id + ": thiếu hệ phái hoặc đòn thường");
        }

        [Test]
        public void BoChieu()
        {
            var g = AtEnvoy(out var c); c.Lvl = 30; g.JoinSect("vodang", "daogia");
            // Học chiêu mới thì tự vào ô trống đầu tiên của bộ đầu; đòn thường, tâm pháp không vào bộ chiêu
            g.Learn("jxb14"); g.Learn("jx125"); g.Learn("jx126"); c.Skills["jx126"] = 3; g.Learn("jx131");
            Assert.AreEqual("jx126", g.BarSkill(0)); Assert.AreEqual("jx131", g.BarSkill(1)); Assert.IsNull(g.BarSkill(2));
            Assert.AreEqual(Chars.BAR_SETS, c.Hotbar.Sets.Count); Assert.AreEqual(Chars.BAR_SLOTS, c.Hotbar.Sets[0].Count);
            // Xếp tay: trong một bộ mỗi chiêu một ô; bộ khác xếp riêng
            g.SetBarSlot(0, 5, "jx126"); Assert.IsNull(g.BarSkill(0)); Assert.AreEqual("jx126", g.BarSkill(5));
            g.SetBarSlot(2, 0, "jx126"); Assert.AreEqual("jx126", g.BarSkill(0, 2)); Assert.AreEqual("jx126", g.BarSkill(5, 0));
            g.SetBarSlot(0, 1, null); Assert.IsNull(g.BarSkill(1));
            g.SetBarSlot(0, 2, "jxb14"); Assert.IsNull(g.BarSkill(2), "đòn thường không đặt vào bộ chiêu");
            g.SetBarSlot(0, 2, "jx135"); Assert.IsNull(g.BarSkill(2), "chiêu chưa học không đặt được");
            // Đổi bộ
            Assert.AreEqual(0, g.BarSet); g.SetBar(2); Assert.AreEqual(2, g.BarSet); Assert.AreEqual("jx126", g.BarSkill(0));
            g.SetBar(9); Assert.AreEqual(2, g.BarSet, "bộ ngoài phạm vi thì bỏ qua");
            // Lưu rồi nạp lại giữ nguyên bộ chiêu
            var back = SaveFile.Parse(SaveFile.Serialize(c), 0);
            Assert.AreEqual("jx126", back.Hotbar.Sets[2][0]); Assert.AreEqual(2, back.Hotbar.Set);
        }

        [Test]
        public void NhamDiemVaNgatNiem()
        {
            // Tích Dương Kiếm Khí: một nhát, thi triển 3,06 giây, phát ở 82% (khoảng 2,5 giây)
            var g = AtEnvoy(out var c); c.Lvl = 30; g.JoinSect("vodang", "daogia"); c.Skills["jx136"] = 1; g.Refresh();
            var p = g.Player; p.Mp = p.St.MpMax; double mp0 = p.Mp, x0 = p.X, y0 = p.Y;
            // Nhắm một điểm xa hơn tầm: vẫn tung, nhân vật quay mặt về điểm đó, vào trạng thái niệm
            Assert.AreEqual("ok", g.CastAt("jx136", x0 + 50, y0));
            Assert.AreEqual("jx136", g.Chanting); Assert.AreEqual(0, p.Dir, 1e-9); Assert.Less(p.Mp, mp0);
            Assert.AreEqual("cd", g.CanCast("jx136"));
            // Ngắt lúc chưa phát: về đứng yên, không ra đòn, nhưng vẫn tính như đã tung (mất nội lực, có hồi chiêu)
            for (int i = 0; i < 10; i++) g.Tick(0.05);
            Assert.AreEqual("jx136", g.Chanting, "0,5 giây chưa tới mốc phát");
            Assert.IsTrue(g.CancelCast()); Assert.IsNull(g.Chanting); Assert.AreEqual("idle", p.State);
            Assert.AreEqual("cd", g.CanCast("jx136"), "ngắt vẫn có hồi chiêu"); Assert.Less(p.Mp, mp0, "ngắt vẫn mất nội lực");
            Assert.AreEqual(0, g.Projs.Count, "ngắt thì không ra đòn");
            Assert.IsFalse(g.CancelCast(), "không còn gì để ngắt");
            // Niệm đủ thì phát (đạn bay ra), sau mốc phát không ngắt được nữa
            g.Cds = new JsMap<double>(); p.Mp = p.St.MpMax;
            Assert.AreEqual("ok", g.CastAt("jx136", x0, y0 + 3));
            for (int i = 0; i < 52; i++) g.Tick(0.05);
            Assert.IsNull(g.Chanting, "2,6 giây đã qua mốc phát"); Assert.IsFalse(g.CancelCast());
            // Đòn thường không ngắt được
            for (int i = 0; i < 20; i++) g.Tick(0.05);
            Assert.AreEqual("ok", g.CastAt(g.BasicId, x0 + 1, y0)); Assert.IsFalse(g.CancelCast());
        }

        [Test]
        public void HocVaLenCapChieu()
        {
            var g = AtEnvoy(out var c); c.Lvl = Skills.SECT_JOIN_LVL; g.JoinSect("vodang", "daogia");
            double xp0 = c.Xp, money0 = c.Money;
            // Chiêu phải học trước (script sư phụ JX2): Võ Đang Kiếm Pháp cần Võ Đang Kiếm Kinh
            Assert.AreEqual("req", g.LearnWhy("jx126")); Assert.IsFalse(g.Learn("jx126"));
            // Học miễn phí khi đủ cấp mở
            Assert.IsNull(g.LearnWhy("jx125"));
            Assert.IsTrue(g.Learn("jx125")); Assert.AreEqual(1, c.Skills["jx125"]);
            Assert.IsTrue(c.Xp == xp0 && c.Money == money0, "học tốn tiền hoặc kinh nghiệm");
            Assert.IsNull(g.LearnWhy("jx126"), "đã có Kiếm Kinh mà vẫn khóa Kiếm Pháp");
            Assert.AreEqual("lvl", g.LearnWhy("jx131"), "chiêu cấp 16 học được ở cấp 10");
            // Lên cấp 2 cần cấp 11, đủ kinh nghiệm và tiền
            Assert.AreEqual("lvl", g.LearnWhy("jx125"));
            c.Lvl = 11; Assert.AreEqual("xp", g.LearnWhy("jx125"));
            var k = g.LearnCost("jx125"); Assert.IsTrue(k.Xp > 0 && k.Money > 0, "lên cấp phải tốn");
            // Số cố định theo cấp chiêu (chủ dự án 02/01/2027): không đổi theo cấp hay số lần trùng sinh của nhân vật, tính theo cấp nhân vật
            // mà cấp chiêu đó yêu cầu
            double need2 = Skills.NeedLvl(Skills.SKILL["jx125"], 2);
            Assert.AreEqual(Js.Round(World.XpNeed(need2) * (Economy.SKILL_UP_XP_BASE + Economy.SKILL_UP_XP_STEP * 2)), k.Xp, 1e-9);
            c.Lvl = 94; c.Rebirth = 3; Assert.AreEqual(k, g.LearnCost("jx125"), "cấp 94, trùng sinh 3 lần vẫn tốn như cấp 11");
            c.Lvl = World.LEVEL_MAX; Assert.AreEqual(0, g.LearnCost("jx125").Xp, "cấp tối đa không tích được kinh nghiệm nên chỉ tốn tiền");
            c.Lvl = 11; c.Rebirth = 0;
            c.Xp = k.Xp + 5; c.Money = k.Money - 1; Assert.AreEqual("money", g.LearnWhy("jx125"));
            c.Money = k.Money + 7;
            Assert.IsTrue(g.Learn("jx125"), "không lên cấp được");
            Assert.AreEqual(2, c.Skills["jx125"]); Assert.AreEqual(5, c.Xp); Assert.AreEqual(7, c.Money);
            Assert.AreEqual(11, c.Lvl, "lên cấp chiêu không được làm tụt cấp nhân vật");
            // Chiêu nhánh khác không học được
            Assert.AreEqual("branch", g.LearnWhy("jx35"));
        }

        [Test]
        public void TamPhapTheoCap()
        {
            var c = Chars.SimChar("Tâm Pháp", BotConfig.DefaultBot()); c.Sect = "vodang"; c.Branch = "daogia"; c.Lvl = 60;
            c.Skills = new JsMap<double> { ["jxb14"] = 1 };
            // Kiếm Kinh cấp 10 theo script server JX2: nội lực tối đa +2.500 điểm và +12% (MpMax = (gốc + điểm) × (1 + phần trăm))
            double mp0 = Chars.CalcStats(c).MpMax; var kk = Skills.At(Skills.SKILL["jx125"], 10).Passive;
            c.Skills["jx125"] = 10;
            Assert.AreEqual(System.Math.Round((mp0 + kk["mp"]) * (1 + kk["mpP"])), Chars.CalcStats(c).MpMax, 1, "Kiếm Kinh cấp 10 phải cộng nội lực tối đa theo bảng");
            // Nhánh khác (hoặc chưa chọn nhánh) thì tâm pháp không có tác dụng (nội lực gốc đổi theo nhóm của nhánh, nên so cùng nhánh rỗng)
            c.Branch = ""; double with = Chars.CalcStats(c).MpMax; c.Skills.Delete("jx125");
            Assert.AreEqual(Chars.CalcStats(c).MpMax, with, 1e-9, "tâm pháp của nhánh không theo vẫn có tác dụng");
        }

        [Test]
        public void MigrateBan8VoDang()
        {
            // Save bản 8 của Võ Đang cũ: bỏ bộ chiêu cũ, nhánh trống, vào game chọn nhánh miễn phí
            var c0 = Chars.SimChar("Cũ", BotConfig.DefaultBot()); c0.Sect = "vodang"; c0.Lvl = 30;
            var o = JObject.Parse(SaveFile.Serialize(c0)); o["v"] = 8.0; o.Remove("branch"); o["skills"] = new JObject { ["vd1"] = 5.0, ["vd3"] = 2.0 };
            var c = SaveFile.Parse(o.ToString(), 0);
            Assert.IsNotNull(c, "parse trả null");
            Assert.AreEqual(Chars.SAVE_V, c.V);
            Assert.AreEqual("", c.Branch);
            Assert.AreEqual(0, c.Skills.Keys().Count, "còn chiêu cũ của Võ Đang");
            Assert.IsTrue(Skills.NeedBranch(c.Sect, c.Branch));
            var g = new Game(c, 1);
            Assert.IsNull(g.BasicId, "chưa chọn nhánh mà có đòn thường");
            Assert.IsTrue(g.ChooseBranch("daogia"), "không chọn được nhánh");
            Assert.IsTrue(c.Branch == "daogia" && c.Skills["jxb14"] == 1);
            Assert.IsFalse(g.ChooseBranch("daogia"), "chọn nhánh miễn phí được hai lần");
            // Nga Mi bản 8 còn bộ kiểu cũ: Nga Mi đã có nhánh nên bước lên bản 9 bỏ luôn chiêu lạ; chọn nhánh JX2 miễn phí khi vào game
            var t0 = Chars.SimChar("Cũ", BotConfig.DefaultBot()); t0.Sect = "ngami";
            var t = JObject.Parse(SaveFile.Serialize(t0)); t["v"] = 8.0; t.Remove("branch"); t["skills"] = new JObject { ["nm1"] = 5.0 };
            var tc = SaveFile.Parse(t.ToString(), 0);
            Assert.IsTrue(tc.Branch == "" && !tc.Skills.Has("nm1") && Skills.NeedBranch(tc.Sect, tc.Branch), "Nga Mi cũ phải bỏ bộ kiểu cũ");
        }

        [Test]
        public void HaiOChuotVaPhimTat()
        {
            var c = Chars.SimChar("Phím", BotConfig.DefaultBot()); var g = new Game(c, 2);
            g.StartTest("vodang");
            // Ô trái trống là đòn thường, ô phải trống là trống; tâm pháp và chiêu chưa học không đặt được
            Assert.AreEqual("jxb14", g.SlotSkill("L")); Assert.IsNull(g.SlotSkill("R"));
            g.SetSlot("R", "jx125"); Assert.IsNull(g.SlotSkill("R"), "đặt được tâm pháp vào ô chuột");
            g.SetSlot("R", "jx136"); Assert.AreEqual("jx136", g.SlotSkill("R"));
            // Mỗi chiêu một phím, mỗi phím một chiêu
            g.BindKey("Q", "jx134", "R"); g.BindKey("W", "jx134", "L");
            Assert.IsNull(g.HotKeyOf("Q"), "một chiêu giữ hai phím");
            Assert.AreEqual("W", g.KeyFor("jx134")); Assert.AreEqual("L", g.HotKeyOf("W").M);
            g.BindKey("W", "jx135", "R"); Assert.IsNull(g.KeyFor("jx134"), "phím giữ hai chiêu");
            g.BindKey("P", "jx135", "R"); Assert.IsNull(g.HotKeyOf("P"), "gán được phím ngoài danh sách");
            g.UnbindKey("W"); Assert.IsNull(g.HotKeyOf("W"));
            // Thoát thử thì về bản chụp: hai ô và phím của nhân vật như cũ
            g.EndTest(); Assert.AreEqual("", c.Hotbar.R); Assert.AreEqual(0, c.Hotbar.Keys.Keys().Count);
        }

        [Test]
        public void DanhLapBangChieuOTrai()
        {
            // Ô trái là chiêu có hồi chiêu (Thái Thanh Kiếm Khí): tung chiêu đó, lúc chờ hồi chiêu thì đánh đòn thường, hồi xong lại tung
            var c = Chars.SimChar("Lặp", BotConfig.DefaultBot()); var g = new Game(c, 4);
            g.StartTest("vodang"); g.Testing = null; // giữ hình nhân nhưng có hồi chiêu như thường
            var dummy = g.Mobs.Find(m => m.Def?.Id == "honhan");
            Assert.IsNotNull(dummy, "không có hình nhân");
            g.Attack(dummy.Id, "jx133", true, "jx133");
            int td = 0, kp = 0;
            for (int i = 0; i < 700; i++)
            {
                g.Player.Mp = g.Player.St.MpMax; g.Tick(0.05);
                foreach (var e in g.Events) if (e is CastEvent ce) { if (ce.Skill == "jx133") td++; else if (ce.Skill == "jxb14") kp++; }
                g.Events.Clear();
            }
            Assert.IsTrue(td >= 2 && kp >= 1, $"Thái Thanh {td} lần, đòn thường {kp} lần");
            Assert.IsNotNull(g.Order, "dừng đánh sau một chiêu");
        }

        [Test]
        public void MigrateBan9()
        {
            var c0 = Chars.SimChar("Chín", BotConfig.DefaultBot());
            var o = JObject.Parse(SaveFile.Serialize(c0)); o["v"] = 9.0; o.Remove("hotbar");
            var c = SaveFile.Parse(o.ToString(), 0);
            Assert.IsNotNull(c?.Hotbar, "thiếu hai ô chuột");
            Assert.IsTrue(c.Hotbar.L == "" && c.Hotbar.R == "" && c.Hotbar.Keys.Keys().Count == 0);
        }

        [Test]
        public void ThuVoCongTheoNhanh()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 2);
            g.StartTest("vodang");
            Assert.AreEqual("daogia", c.Branch, "thử Võ Đang phải vào nhánh đầu");
            Assert.AreEqual(20, c.Skills["jx146"]); Assert.AreEqual(7, c.Skills["jx145"]);
            foreach (var s in g.MySkills) if (s.Kind != "passive") Assert.AreEqual("ok", g.CanCast(s.Id), s.Name);
            g.EndTest();
            Assert.IsTrue(c.Sect == "tanthu" && c.Branch == "", "thoát thử không trả nhân vật về như cũ");
        }
    }
}
