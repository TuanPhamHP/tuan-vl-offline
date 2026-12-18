// Nhánh và cấp chiêu kiểu mới (vo-cong.md mục 6, 7, 10; mon-phai/vo-dang.md): nội suy số liệu theo cấp chiêu, cấp nhân vật cần,
// bái sư chọn nhánh, học và lên cấp chiêu bằng kinh nghiệm và tiền, migrate save bản 8 lên 9, thử võ công theo nhánh.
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
            // Đòn thường: hệ số 90% → 165%, chia ATK_SPEED như mọi đòn không hồi chiêu
            var kp = S("dg_kiemphap");
            Assert.AreEqual(0.9 / Skills.ATK_SPEED, Skills.At(kp, 1).Coef, 1e-3, "đòn thường cấp 1");
            Assert.AreEqual(1.65 / Skills.ATK_SPEED, Skills.At(kp, 20).Coef, 1e-3, "đòn thường cấp 20");
            Assert.AreEqual(Skills.At(kp, 20).Coef, Skills.At(kp, 99).Coef, 1e-9, "quá cấp tối đa phải kẹp ở cấp 20");
            // Chiêu thường: nội lực, hồi chiêu, hệ số nội suy tuyến tính
            var td = S("dg_tichduong");
            Assert.AreEqual(18, Skills.At(td, 1).Mp); Assert.AreEqual(45, Skills.At(td, 20).Mp);
            // Chiêu niệm ấn nhân CHANT_DMG lúc nạp bảng (bảng ghi 1,5 → 3,0)
            Assert.AreEqual((1.5 + 1.5 * 9 / 19) * Skills.CHANT_DMG, Skills.At(td, 10).Coef, 1e-9, "hệ số cấp 10");
            Assert.AreEqual(3.5, Skills.At(td, 10).Cd, 0.03, "hồi chiêu cấp 10");
            // Trấn phái: cấp 20 là Hi, cấp 30 là Top
            var tc = S("dg_thaicuc");
            Assert.AreEqual(30, Skills.MaxLv(tc));
            Assert.AreEqual(180, Skills.At(tc, 20).Mp); Assert.AreEqual(210, Skills.At(tc, 30).Mp); Assert.AreEqual(195, Skills.At(tc, 25).Mp);
            Assert.AreEqual(7 * Skills.CHANT_DMG, Skills.At(tc, 30).Coef, 1e-9); Assert.AreEqual(6, Skills.At(tc, 30).Radius, 1e-9);
            // Hiệu ứng xấu và tâm pháp cũng nội suy
            Assert.AreEqual(0.7, Skills.At(S("dg_trienmong"), 20).Debuff.Slow.Value, 1e-9, "làm chậm cấp 20");
            Assert.AreEqual(8, Skills.At(S("dg_trienmong"), 20).Debuff.Dur, 1e-9, "thời gian làm chậm giữ nguyên");
            Assert.AreEqual(0.15, Skills.At(S("dg_kiemkinh"), 20).Passive["mpP"], 1e-9, "nội lực tối đa cấp 20");
            // Chiêu kiểu cũ trả chính nó
            Assert.AreSame(S("tl1"), Skills.At(S("tl1"), 5));
        }

        [Test]
        public void CapNhanVatCan()
        {
            Assert.AreEqual(10, Skills.NeedLvl(S("dg_kiemphap"), 1));
            Assert.AreEqual(13, Skills.NeedLvl(S("dg_kiemphap"), 2), "bước 3 cấp");
            Assert.AreEqual(67, Skills.NeedLvl(S("dg_kiemphap"), 20));
            // Chiêu mở muộn: bước nhỏ lại để vẫn lên được cấp tối đa trước cấp 125
            Assert.AreEqual(125, Skills.NeedLvl(S("dg_chanvu"), 20), "chiêu cấp 110 lên đủ 20 cấp ở cấp 125");
            Assert.AreEqual(125, Skills.NeedLvl(S("dg_thaicuc"), 30), "trấn phái lên đủ 30 cấp ở cấp 125");
            // Chiêu kiểu cũ giữ luật mỗi tầng thêm 2 cấp
            Assert.AreEqual(S("tl2").Unlock + 3, Skills.NeedLvl(S("tl2"), 3));
        }

        /// <summary>Nhân vật Tân Thủ đứng cạnh Sứ giả Tịch Phong</summary>
        static Game AtEnvoy(out Char c)
        {
            c = Chars.SimChar("Đạo Sĩ", BotConfig.DefaultBot()); var g = new Game(c, 5);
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
            Assert.AreEqual("dg_kiemphap", string.Join(",", c.Skills.Keys()), "chỉ học đòn thường");
            Assert.AreEqual("dg_kiemphap", g.BasicId);
            Assert.AreEqual(20, g.MySkills.Count, "Đạo Gia có 20 chiêu");
            Assert.AreEqual("noi", Skills.DmgOf(c.Sect, c.Branch));
            Assert.IsFalse(Skills.NeedBranch(c.Sect, c.Branch));
            // Phái chưa làm lại vẫn bái sư không cần nhánh
            var g2 = AtEnvoy(out var c2); c2.Lvl = Skills.SECT_JOIN_LVL;
            Assert.IsTrue(g2.JoinSect("thieulam") && c2.Branch == "" && g2.BasicId == "tl1", "Thiếu Lâm cũ hỏng");
        }

        [Test]
        public void HocVaLenCapChieu()
        {
            var g = AtEnvoy(out var c); c.Lvl = Skills.SECT_JOIN_LVL; g.JoinSect("vodang", "daogia");
            double xp0 = c.Xp, money0 = c.Money;
            // Học miễn phí khi đủ cấp mở
            Assert.IsNull(g.LearnWhy("dg_tichduong"));
            Assert.IsTrue(g.Learn("dg_tichduong")); Assert.AreEqual(1, c.Skills["dg_tichduong"]);
            Assert.IsTrue(c.Xp == xp0 && c.Money == money0, "học tốn tiền hoặc kinh nghiệm");
            Assert.AreEqual("lvl", g.LearnWhy("dg_trienmong"), "chiêu cấp 15 học được ở cấp 10");
            // Lên cấp 2 cần cấp 13, đủ kinh nghiệm và tiền
            Assert.AreEqual("lvl", g.LearnWhy("dg_tichduong"));
            c.Lvl = 13; Assert.AreEqual("xp", g.LearnWhy("dg_tichduong"));
            var k = g.LearnCost("dg_tichduong"); Assert.IsTrue(k.Xp > 0 && k.Money > 0, "lên cấp phải tốn");
            c.Xp = k.Xp + 5; c.Money = k.Money - 1; Assert.AreEqual("money", g.LearnWhy("dg_tichduong"));
            c.Money = k.Money + 7;
            Assert.IsTrue(g.Learn("dg_tichduong"), "không lên cấp được");
            Assert.AreEqual(2, c.Skills["dg_tichduong"]); Assert.AreEqual(5, c.Xp); Assert.AreEqual(7, c.Money);
            Assert.AreEqual(13, c.Lvl, "lên cấp chiêu không được làm tụt cấp nhân vật");
            // Chiêu nhánh khác không học được
            Assert.AreEqual("branch", g.LearnWhy("tl1"));
        }

        [Test]
        public void TamPhapTheoCap()
        {
            var c = Chars.SimChar("Tâm Pháp", BotConfig.DefaultBot()); c.Sect = "vodang"; c.Branch = "daogia"; c.Lvl = 60;
            c.Skills = new JsMap<double> { ["dg_kiemphap"] = 1 };
            double mp0 = Chars.CalcStats(c).MpMax;
            c.Skills["dg_kiemkinh"] = 20;
            Assert.AreEqual(System.Math.Round(mp0 * 1.15), Chars.CalcStats(c).MpMax, 1, "Kiếm Kinh cấp 20 phải +15% nội lực tối đa");
            // Nhánh khác (hoặc chưa chọn nhánh) thì tâm pháp không có tác dụng
            c.Branch = ""; Assert.AreEqual(mp0, Chars.CalcStats(c).MpMax, 1e-9, "tâm pháp của nhánh không theo vẫn có tác dụng");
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
            Assert.IsTrue(c.Branch == "daogia" && c.Skills["dg_kiemphap"] == 1);
            Assert.IsFalse(g.ChooseBranch("daogia"), "chọn nhánh miễn phí được hai lần");
            // Phái chưa làm lại giữ nguyên bộ chiêu cũ
            var t0 = Chars.SimChar("Cũ", BotConfig.DefaultBot()); t0.Sect = "thieulam";
            var t = JObject.Parse(SaveFile.Serialize(t0)); t["v"] = 8.0; t.Remove("branch"); t["skills"] = new JObject { ["tl1"] = 5.0 };
            var tc = SaveFile.Parse(t.ToString(), 0);
            Assert.IsTrue(tc.Branch == "" && tc.Skills["tl1"] == 5, "Thiếu Lâm cũ mất chiêu");
        }

        [Test]
        public void HaiOChuotVaPhimTat()
        {
            var c = Chars.SimChar("Phím", BotConfig.DefaultBot()); var g = new Game(c, 2);
            g.StartTest("vodang");
            // Ô trái trống là đòn thường, ô phải trống là trống; tâm pháp và chiêu chưa học không đặt được
            Assert.AreEqual("dg_kiemphap", g.SlotSkill("L")); Assert.IsNull(g.SlotSkill("R"));
            g.SetSlot("R", "dg_kiemkinh"); Assert.IsNull(g.SlotSkill("R"), "đặt được tâm pháp vào ô chuột");
            g.SetSlot("R", "dg_tichduong"); Assert.AreEqual("dg_tichduong", g.SlotSkill("R"));
            // Mỗi chiêu một phím, mỗi phím một chiêu
            g.BindKey("Q", "dg_trienmong", "R"); g.BindKey("W", "dg_trienmong", "L");
            Assert.IsNull(g.HotKeyOf("Q"), "một chiêu giữ hai phím");
            Assert.AreEqual("W", g.KeyFor("dg_trienmong")); Assert.AreEqual("L", g.HotKeyOf("W").M);
            g.BindKey("W", "dg_lacsuong", "R"); Assert.IsNull(g.KeyFor("dg_trienmong"), "phím giữ hai chiêu");
            g.BindKey("P", "dg_lacsuong", "R"); Assert.IsNull(g.HotKeyOf("P"), "gán được phím ngoài danh sách");
            g.UnbindKey("W"); Assert.IsNull(g.HotKeyOf("W"));
            // Thoát thử thì về bản chụp: hai ô và phím của nhân vật như cũ
            g.EndTest(); Assert.AreEqual("", c.Hotbar.R); Assert.AreEqual(0, c.Hotbar.Keys.Keys().Count);
        }

        [Test]
        public void DanhLapBangChieuOTrai()
        {
            // Ô trái là chiêu có hồi chiêu: tung chiêu đó, lúc chờ hồi chiêu thì đánh đòn thường, hồi xong lại tung
            var c = Chars.SimChar("Lặp", BotConfig.DefaultBot()); var g = new Game(c, 4);
            g.StartTest("vodang"); g.Testing = null; // giữ hình nhân nhưng có hồi chiêu như thường
            var dummy = g.Mobs.Find(m => m.Def?.Id == "honhan");
            Assert.IsNotNull(dummy, "không có hình nhân");
            g.Attack(dummy.Id, "dg_tichduong", true, "dg_tichduong");
            int td = 0, kp = 0;
            for (int i = 0; i < 400; i++)
            {
                g.Tick(0.05);
                foreach (var e in g.Events) if (e is CastEvent ce) { if (ce.Skill == "dg_tichduong") td++; else if (ce.Skill == "dg_kiemphap") kp++; }
                g.Events.Clear();
            }
            Assert.IsTrue(td >= 2 && kp >= 1, $"Tích Dương {td} lần, đòn thường {kp} lần");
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
            Assert.AreEqual(30, c.Skills["dg_thaicuc"]); Assert.AreEqual(20, c.Skills["dg_chanvu"]);
            foreach (var s in g.MySkills) if (s.Kind != "passive") Assert.AreEqual("ok", g.CanCast(s.Id), s.Name);
            g.EndTest();
            Assert.IsTrue(c.Sect == "tanthu" && c.Branch == "", "thoát thử không trả nhân vật về như cũ");
        }
    }
}
