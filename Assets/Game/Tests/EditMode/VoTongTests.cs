// Thiếu Lâm Võ Tông và Võ Đang Đạo Gia sau khi bỏ bộ chiêu làm tay (chủ dự án chốt 21/12/2026): hai nhánh dùng chiêu sinh từ JX2,
// không còn tụ khí, chuỗi liên chiêu; save bản 15 (Thiếu Lâm chia nhánh) và bản 17 (đổi id vt_*, dg_* sang jx, bỏ chiêu kiểu cũ).
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Save;
using LacKiem.Sim;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class VoTongTests
    {
        const double NOW = 1797000000000;

        [Test]
        public void NhanhVaBoChieu()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
            g.StartTest("thieulam", "votong");
            Assert.AreEqual("votong", c.Branch); Assert.AreEqual(13, g.MySkills.Count, "Võ Tông: đòn thường và 12 chiêu sư phụ dạy (route 4)");
            Assert.AreEqual("jxb4", g.BasicId); Assert.IsTrue(SkillsJx2.IsJx("votong") && SkillsJx2.IsJx("daogia"));
            Assert.AreEqual("gauntlet", c.Equip["weapon"].WeaponType, "thử Võ Tông phải cầm Bao Tay");
            // Bỏ tụ khí, chuỗi liên chiêu: không chiêu nào vận khí, tiêu ô hay nằm trong chuỗi; HUD tụ khí không hiện (UsesQi)
            Assert.IsFalse(g.UsesQi); Assert.IsNull(Skills.GatherOf("thieulam", "votong"));
            foreach (var s in g.MySkills) Assert.IsTrue(!s.Gather && !s.Qi.HasValue && !s.Chain.HasValue, s.Id);
            // Chiêu làm tay đã bỏ khỏi bảng chiêu, kể cả bộ kiểu cũ của Nga Mi, Đường Môn, Ngũ Độc
            foreach (var id in new[] { "vt_lahanquyen", "vt_thatbao", "dg_tichduong", "dg_thaicuc", "nm1", "dm4", "nd6" }) Assert.IsNull(Skills.SKILL[id], id);
            // Chiêu con và biến thể Mật Tịch bậc trên không vào bảng chiêu (Bá Vương Tường Phụng Tiễn Vũ Mao, Vô Song...); chiêu mật tịch
            // sơ cấp có trong bảng (đợt MT3) nhưng là chiêu mật tịch, không nằm trong bộ chiêu sư phụ dạy
            foreach (var id in new[] { "jx556", "jx978", "jx1428" }) Assert.IsNull(Skills.SKILL[id], id);
            foreach (var id in new[] { "jx402", "jx426", "jx1884", "jx1898" }) { Assert.IsTrue(Skills.SKILL[id].Book, id); Assert.IsFalse(g.MySkills.Exists(x => x.Id == id), id); }
            // Bái sư thật: chỉ học đòn thường, vũ khí tặng là Bao Tay
            var c2 = Chars.SimChar("Mới", BotConfig.DefaultBot()); var g2 = new Game(c2, 3);
            Assert.IsTrue(g2.TestBoost("thieulam", "votong"));
            Assert.IsTrue(c2.Skills["jxb4"] > 0 && c2.Skills["jx35"] > 0);
            Assert.IsTrue(c2.Bag.Concat(new[] { c2.Equip["weapon"] }).Any(it => it != null && it.WeaponType == "gauntlet"), "không nhận Bao Tay");
        }

        [Test]
        public void CapHocTheoSuPhu()
        {
            // Cấp học theo script sư phụ JX2 (Huyền Khổ dạy Võ Tông): La Hán Công 1@10, 2@11, 10@27; La Hán Quyền 1@12, 2@15, 7@30
            var lhc = Skills.SKILL["jx33"]; var lhq = Skills.SKILL["jx35"]; var nl = Skills.SKILL["jx44"];
            Assert.AreEqual(10, lhc.Unlock); Assert.AreEqual(11, Skills.NeedLvl(lhc, 2)); Assert.AreEqual(27, Skills.NeedLvl(lhc, 10));
            Assert.AreEqual(12, lhq.Unlock); Assert.AreEqual(15, Skills.NeedLvl(lhq, 2)); Assert.AreEqual(30, Skills.NeedLvl(lhq, 7));
            // Trấn phái Như Lai Thần Chưởng: 1@80 … 5@84, quá mốc sư phụ thì mỗi cấp chiêu thêm tới 3 cấp, đủ 20 ở cấp 125
            Assert.AreEqual(80, nl.Unlock); Assert.AreEqual(84, Skills.NeedLvl(nl, 5)); Assert.AreEqual(125, Skills.NeedLvl(nl, 20));
            // Chiêu phải học trước: La Hán Quyền cần Thất Bảo Chiếu Pháp; Như Lai cần đủ ba chiêu (Đại Tu Di 7, Vô Ảnh Cước 9, Long Trảo 7)
            Assert.AreEqual(1, lhq.Req["jx34"]); Assert.IsFalse(lhq.ReqAny);
            Assert.IsTrue(nl.Req["jx41"] == 7 && nl.Req["jx42"] == 9 && nl.Req["jx43"] == 7 && !nl.ReqAny);
            // Đạt Ma Võ Kinh (Tục Gia) cần Nhiên Mộc đao pháp hoặc Vô Thường côn pháp cấp 5
            var dm = Skills.SKILL["jx31"]; Assert.IsTrue(dm.ReqAny && dm.Req["jx27"] == 5 && dm.Req["jx28"] == 5);
            // Cấp học tăng dần theo cấp chiêu, không vượt 125
            foreach (var s in Skills.SKILLS.Where(k => k.Lv != null))
            {
                Assert.AreEqual(Skills.MaxLv(s), s.Lv.Length, s.Id); Assert.AreEqual(s.Unlock, s.Lv[0], s.Id);
                for (int i = 1; i < s.Lv.Length; i++) Assert.IsTrue(s.Lv[i] >= s.Lv[i - 1] && s.Lv[i] <= World.LEVEL_MAX, s.Id);
                if (s.Req != null) foreach (var kv in s.Req) Assert.IsNotNull(Skills.SKILL[kv.Key], s.Id + " cần chiêu lạ " + kv.Key);
            }
            // Học: thiếu chiêu trước thì 'req'; đủ thì học được (Lục Hợp: một trong số đó là đủ)
            var c = Chars.SimChar("Học", BotConfig.DefaultBot()); var g = new Game(c, 2);
            c.Sect = "thieulam"; c.Branch = "votong"; c.Lvl = 20; c.Fame = 1e6; c.Skills = new JsMap<double> { ["jxb4"] = 1 }; g.Refresh();
            Assert.AreEqual("req", g.LearnWhy("jx35")); Assert.IsFalse(g.Learn("jx35"));
            Assert.IsTrue(g.Learn("jx33") && g.Learn("jx34")); Assert.IsNull(g.LearnWhy("jx35")); Assert.IsTrue(g.Learn("jx35"));
            c.Branch = "jx2"; c.Lvl = 60; c.Skills = new JsMap<double> { ["jxb2"] = 1, ["jx27"] = 5 }; g.Refresh();
            Assert.AreNotEqual("req", g.LearnWhy("jx31"), "Đạt Ma Võ Kinh: có Nhiên Mộc cấp 5 là đủ");
        }

        [Test]
        public void SaveBan14LenBan15()
        {
            var c0 = Chars.SimChar("Cũ", BotConfig.DefaultBot()); c0.Sect = "thieulam"; c0.SkillPts = 2;
            var o = JObject.Parse(SaveFile.Serialize(c0)); o["v"] = 14.0; o["skills"] = new JObject { ["tl1"] = 5.0, ["tl2"] = 3.0 };
            var c = SaveFile.Parse(o.ToString(Newtonsoft.Json.Formatting.None), NOW);
            Assert.IsNotNull(c); Assert.AreEqual(Chars.SAVE_V, c.V); Assert.AreEqual("", c.Branch);
            Assert.AreEqual(0, c.Skills.Keys().Count, "chiêu côn cũ phải bỏ"); Assert.AreEqual(2 + 7, c.SkillPts, "trả điểm võ công (trừ tầng 1 miễn phí)");
            // Vào game: chưa có đòn thường tới khi chọn nhánh, chọn xong học sẵn đòn thường của nhánh
            var g = new Game(c, 4); Assert.IsNull(g.BasicId); Assert.IsTrue(Skills.NeedBranch(c.Sect, c.Branch));
            Assert.IsTrue(g.ChooseBranch("votong")); Assert.AreEqual(1, c.Skills["jxb4"]);
            // Nga Mi bản 14 còn bộ kiểu cũ: lên bản 17 thì bỏ, trả điểm võ công; save dị dạng không ném lỗi
            var n = JObject.Parse(SaveFile.Serialize(c0)); n["v"] = 14.0; n["sect"] = "ngami"; n["skills"] = new JObject { ["nm1"] = 4.0 };
            var nc = SaveFile.Parse(n.ToString(Newtonsoft.Json.Formatting.None), NOW);
            Assert.IsTrue(nc != null && !nc.Skills.Has("nm1") && nc.SkillPts == 2 + 3 && nc.Branch == "");
            o["skills"] = new JObject { ["tl1"] = "rác", ["tl3"] = -2.0 }; o["skillPts"] = "x";
            Assert.IsNotNull(SaveFile.Parse(o.ToString(Newtonsoft.Json.Formatting.None), NOW));
        }

        [Test]
        public void SaveBan16LenBan17()
        {
            // Võ Tông: chiêu vt_* đổi sang jx, giữ cấp (kẹp ở cấp tối đa của chiêu JX2); Long Hổ không có trong JX2 nên bỏ; đòn thường
            // của nhánh được thêm; ô chuột, phím tắt, bộ chiêu và bật tắt chiêu của auto đổi id cùng
            var c0 = Chars.SimChar("Võ Tông", BotConfig.DefaultBot()); c0.Sect = "thieulam"; c0.Branch = "votong"; c0.Lvl = 40;
            var o = JObject.Parse(SaveFile.Serialize(c0)); o["v"] = 16.0;
            o["skills"] = new JObject { ["vt_lahanquyen"] = 12.0, ["vt_thatbao"] = 5.0, ["vt_longho"] = 3.0, ["vt_nhulai"] = 25.0 };
            o["hotbar"] = new JObject
            {
                ["l"] = "vt_lahanquyen", ["r"] = "vt_longho", ["keys"] = new JObject { ["Q"] = new JObject { ["s"] = "vt_vida", ["m"] = "R" }, ["W"] = new JObject { ["s"] = "vt_longho", ["m"] = "L" } },
                ["sets"] = new JArray { new JArray { "vt_cadiep", "", "vt_longho", "jx1442" } }, ["set"] = 0.0,
            };
            ((JObject)o["bot"])["skills"] = new JObject { ["vt_daitudi"] = false, ["vt_longho"] = true };
            var c = SaveFile.Parse(o.ToString(Newtonsoft.Json.Formatting.None), NOW);
            Assert.IsNotNull(c); Assert.AreEqual(Chars.SAVE_V, c.V); Assert.AreEqual("votong", c.Branch);
            Assert.AreEqual(7, c.Skills["jx35"], "La Hán Quyền cấp 12 kẹp ở cấp 7 của JX2"); Assert.AreEqual(5, c.Skills["jx34"]); Assert.AreEqual(20, c.Skills["jx44"]);
            Assert.AreEqual(1, c.Skills["jxb4"], "thiếu đòn thường của nhánh");
            Assert.IsFalse(c.Skills.Keys().Any(k => k.StartsWith("vt_")), "còn chiêu làm tay");
            Assert.AreEqual("jx35", c.Hotbar.L); Assert.AreEqual("", c.Hotbar.R);
            Assert.AreEqual("jx38", c.Hotbar.Keys["Q"].S); Assert.IsFalse(c.Hotbar.Keys.Has("W"));
            CollectionAssert.AreEqual(new[] { "jx36", "", "", "" }, c.Hotbar.Sets[0].Take(4).ToArray());
            Assert.IsTrue(c.Bot.Skills.Has("jx41") && !c.Bot.Skills["jx41"] && !c.Bot.Skills.Has("vt_daitudi") && c.Bot.Skills.Keys().Count == 1);
            var g = new Game(c, 1); Assert.AreEqual("jxb4", g.BasicId); Assert.IsFalse(g.UsesQi);
            // Đạo Gia: chiêu dg_* đổi id, ba chiêu không có trong JX2 bỏ; Yếu Quyết trong túi đổi id, của chiêu đã bỏ thì mất
            var d0 = Chars.SimChar("Đạo Gia", BotConfig.DefaultBot()); d0.Sect = "vodang"; d0.Branch = "daogia"; d0.Lvl = 50;
            var d = JObject.Parse(SaveFile.Serialize(d0)); d["v"] = 16.0;
            d["skills"] = new JObject { ["dg_kiemphap"] = 9.0, ["dg_tichduong"] = 4.0, ["dg_thaihu"] = 6.0, ["dg_thaicuc"] = 30.0, ["jx1442"] = 2.0 };
            d["mats"] = new JObject { ["yq_dg_tichduong_2"] = 3.0, ["yq_dg_nguhanh_1"] = 2.0, ["tui_yq_daogia_0"] = 4.0 };
            var dc = SaveFile.Parse(d.ToString(Newtonsoft.Json.Formatting.None), NOW);
            Assert.IsNotNull(dc);
            Assert.IsTrue(dc.Skills["jx126"] == 8 && dc.Skills["jx136"] == 4 && dc.Skills["jx146"] == 20 && dc.Skills["jxb14"] == 1);
            Assert.IsFalse(dc.Skills.Has("dg_thaihu") || dc.Skills.Has("jx1442"), "chiêu không có trong JX2, biến thể Mật Tịch phải bỏ");
            Assert.AreEqual(3, dc.Mats["yq_jx136_2"]); Assert.IsFalse(dc.Mats.Has("yq_dg_tichduong_2") || dc.Mats.Has("yq_dg_nguhanh_1")); Assert.AreEqual(4, dc.Mats["tui_yq_daogia_0"]);
            Assert.IsTrue(Pouches.TryYq("yq_jx136_2", out var ys, out int yq) && ys.Id == "jx136" && yq == 2, "Yếu Quyết đổi id phải dùng được");
            // Đường Môn còn bộ kiểu cũ: bỏ, trả điểm võ công (trừ tầng 1 đòn thường), chọn nhánh miễn phí khi vào game
            var t0 = Chars.SimChar("Đường Môn", BotConfig.DefaultBot()); t0.Sect = "duongmon"; t0.SkillPts = 1;
            var t = JObject.Parse(SaveFile.Serialize(t0)); t["v"] = 16.0; t["skills"] = new JObject { ["dm1"] = 6.0, ["dm2"] = 4.0, ["dm6"] = "rác" };
            var tc = SaveFile.Parse(t.ToString(Newtonsoft.Json.Formatting.None), NOW);
            Assert.IsTrue(tc != null && tc.Skills.Keys().Count == 0 && tc.SkillPts == 1 + 9 && Skills.NeedBranch(tc.Sect, tc.Branch));
            Assert.IsTrue(new Game(tc, 2).ChooseBranch("jx6") && tc.Skills["jxb6"] == 1);
        }
    }
}
