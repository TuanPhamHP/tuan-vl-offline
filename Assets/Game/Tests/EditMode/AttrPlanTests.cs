// Tiềm năng theo hệ phái (chủ dự án 24/12/2026, chien-dau-jx2.md mục Tiềm năng theo hệ phái): tiềm năng chính và phụ của 22 nhánh theo
// lời sư phụ JX2, auto chia điểm theo tỉ lệ với trần mềm, tâm pháp cộng điểm sát thương theo thuộc tính (PassiveK), hai khúc đàn Nga My
// theo Thân pháp, dòng mô tả riêng của nhánh trên bảng Nhân vật; tăng sức có điểm phòng, chính xác, lực đánh theo thuộc tính của người
// tung (SkillDef.BuffK: Kim Chung Tráo 70% Gân cốt).
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class AttrPlanTests
    {
        [Test]
        public void ChinhPhuTheoSuPhu()
        {
            // Mỗi nhánh có tiềm năng chính và ít nhất một tiềm năng phụ, đều là thuộc tính JX2 và nằm trong tỉ lệ cộng điểm
            foreach (var b in Skills.BRANCHES)
            {
                Assert.IsTrue(Jx2Combat.ATTR5.Contains(b.Main), b.Id + ": tiềm năng chính không phải thuộc tính JX2");
                Assert.IsTrue(b.Sub != null && b.Sub.Count > 0 && b.Sub.All(k => Jx2Combat.ATTR5.Contains(k) && k != b.Main), b.Id + ": tiềm năng phụ sai");
                Assert.IsTrue(b.Ratio[b.Main] > 0 && b.Sub.All(k => b.Ratio[k] > 0 && b.Ratio[k] <= b.Ratio[b.Main]), b.Id + ": tỉ lệ không khớp chính, phụ");
            }
            // Vài nhánh đối chiếu bảng: không còn nhánh nào mặc định Sức mạnh hay Nội công chỉ vì loại đòn
            Assert.AreEqual("thechat", Skills.MainOf("thieulam", "jx2"), "Thiếu Lâm Tục Gia: Gân cốt");
            Assert.AreEqual("phanxa", Skills.MainOf("duongmon", "jx6"), "Đường Môn ám khí: Thân pháp");
            Assert.AreEqual("cambien", Skills.MainOf("vodang", "jx15"), "Võ Đang Tục Gia: Linh hoạt");
            Assert.AreEqual("cambien", Skills.MainOf("thuyyen", "jx30"), "Thúy Yên Linh Nữ: Linh hoạt");
            Assert.AreEqual(2, Skills.AttrRole("vodang", "daogia", "noinang"));
            Assert.AreEqual(1, Skills.AttrRole("vodang", "daogia", "cambien"));
            Assert.AreEqual(0, Skills.AttrRole("vodang", "daogia", "coluc"));
        }

        [Test]
        public void ChiaDiemTheoTiLeVaTranMem()
        {
            // Đường Môn ám khí: Thân pháp 3, Sức mạnh 2, Nội công 1
            var a = Skills.AttrSplit(null, "duongmon", "jx6", 60);
            Assert.AreEqual(30, a["phanxa"]); Assert.AreEqual(20, a["coluc"]); Assert.AreEqual(10, a["noinang"]);
            // Tính cả điểm đã cộng: lệch tỉ lệ thì điểm mới bù vào chỗ thiếu
            var have = Chars.EmptyAttr(); have["phanxa"] = 30;
            var b = Skills.AttrSplit(have, "duongmon", "jx6", 30);
            Assert.AreEqual(0, b["phanxa"]); Assert.AreEqual(20, b["coluc"]); Assert.AreEqual(10, b["noinang"]);
            // Trần mềm: chính chạm ATTR_SOFT thì dồn sang phụ cho tới khi phụ cũng chạm
            var big = Skills.AttrSplit(null, "thieulam", "jx2", 900);
            Assert.AreEqual(900, big.Values().Sum(), 1e-9);
            // Dẻo Dai 3, Sức Mạnh 2: Dẻo Dai tới 350 trước; từ đó Sức Mạnh và bốn tiềm năng tự phân mới (29/12/2026, Skills.CombatRatio) cùng nhận
            // điểm theo trọng số, không tiềm năng nào quá trần điểm tự phân 350 (Attrs.AllocCap)
            Assert.AreEqual(350, big["thechat"], 1e-9); Assert.Greater(big["coluc"], 233); Assert.LessOrEqual(big["coluc"], 350);
            Assert.IsTrue(Attrs.COMBAT4.All(k => big[k] > 0), "bốn tiềm năng mới có điểm"); Assert.IsTrue(big.Values().All(v => v <= 350 + 1e-9));
            var mid = Skills.AttrSplit(null, "thieulam", "jx2", 650);
            Assert.AreEqual(Skills.ATTR_SOFT, mid["thechat"], 1e-9, "chính chạm trần mềm thì dừng, điểm dồn sang phụ");
            // Phần lẻ vào tiềm năng chính
            Assert.AreEqual(0.5, Skills.AttrSplit(null, "thieulam", "jx2", 0.5)["thechat"], 1e-9);
        }

        [Test]
        public void AutoCongTheoChinhPhu()
        {
            var c = Chars.SimChar("Auto", BotConfig.DefaultBot()); var g = new Game(c, 1);
            c.Sect = "duonggia"; c.Branch = "jx18"; c.Lvl = 40; c.Attr = Chars.EmptyAttr(); c.AttrPts = 120;
            var bot = new LacKiem.Bot.Bot(g); bot.Start(); bot.Tick(0.2);
            Assert.AreEqual(0, c.AttrPts, 1e-9, "auto chưa cộng hết điểm");
            Assert.AreEqual(60, c.Attr["phanxa"]); Assert.AreEqual(40, c.Attr["coluc"]); Assert.AreEqual(20, c.Attr["noinang"]);
        }

        [Test]
        public void TamPhapCongSatThuongTheoThuocTinh()
        {
            // Dương Môn Cung Kỵ: Cung Pháp Tổng quyết cộng điểm sát thương cố định và 20% Thân pháp
            var c = Chars.SimChar("Cung", BotConfig.DefaultBot()); c.Sect = "duonggia"; c.Branch = "jx18"; c.Lvl = 60;
            c.Skills = new JsMap<double> { ["jxb18"] = 1 }; c.Attr = Chars.EmptyAttr(); c.Attr["phanxa"] = 200;
            var sk = Skills.SKILL["jx734"]; Assert.IsNotNull(sk.PassiveK, "Cung Pháp Tổng quyết thiếu hệ số theo Thân pháp");
            double p0 = Chars.CalcStats(c).PatkMin;
            c.Skills["jx734"] = Skills.MaxLv(sk); double p1 = Chars.CalcStats(c).PatkMin;
            c.Attr["phanxa"] = 300; double p2 = Chars.CalcStats(c).PatkMin;
            Assert.Greater(p1, p0, "tâm pháp không cộng công");
            // 100 Thân pháp thêm: tâm pháp nền Cung Kỵ cộng 1 mỗi điểm (ATK_EXTRA) cộng 0,2 của Cung Pháp, rồi nhân phần trăm công
            double d = p2 - p1, k = sk.Hi.PassiveK["dmg.phanxa"];
            Assert.AreEqual(0.2, k, 1e-9);
            Assert.IsTrue(d >= 100 * (1 + k) - 2, $"Thân pháp phải cộng {1 + k} công mỗi điểm, đo được {d / 100}");
            // Kiếm Tôn: Nhân Kiếm Hợp Nhất theo cả Sức mạnh và Gân cốt
            var kt = Skills.SKILL["jx1887"].Hi?.PassiveK ?? Skills.SKILL["jx1887"].PassiveK;
            Assert.AreEqual(0.5, kt["dmg.coluc"], 1e-9); Assert.AreEqual(0.5, kt["dmg.thechat"], 1e-9);
        }

        [Test]
        public void KhucDanNgaMyTheoThanPhap()
        {
            // Catalog thiếu hệ số Thân pháp của hai khúc đàn, lấy bù từ timeline server (Tùy ý Khúc c = 200, Mê Tâm Phiêu Hương Khúc c = 250)
            Assert.AreEqual(2.0, Skills.SKILL["jx91"].AttrK["phanxa"], 1e-9);
            Assert.AreEqual(2.5, Skills.SKILL["jx101"].AttrK["phanxa"], 1e-9);
        }

        [Test]
        public void MoTaRiengTheoNhanh()
        {
            // Võ Đang Tục Gia: Linh hoạt cộng công nhờ tâm pháp, Bút pháp cộng sát thương, nhiều chiêu theo Linh hoạt
            string n = Skills.AttrNote("vodang", "jx15", "cambien");
            StringAssert.Contains("cộng 1 ngoại công nhờ tâm pháp", n);
            StringAssert.Contains("Võ Đang Bút pháp cộng thêm 0,2 sát thương", n);
            StringAssert.Contains("Thất Tinh Quyết", n);
            // Nội công không cộng vào công của nhánh ngoại công
            Assert.IsFalse(Skills.AttrNote("vodang", "jx15", "noinang").Contains("ngoại công"));
            // Thúy Yên Linh Nữ: Sức mạnh chỉ còn nửa phần công (tâm pháp trừ 50%)
            StringAssert.Contains("cộng 0,5 ngoại công", Skills.AttrNote("thuyyen", "jx30", "coluc"));
            // Tăng sức theo thuộc tính: Kim Chung Tráo khi vận cộng ngoại phòng theo Gân cốt
            StringAssert.Contains("Kim Chung Tráo khi vận cộng thêm 0,7 ngoại phòng mỗi điểm", Skills.AttrNote("thieulam", "jx2", "thechat"));
        }

        [Test]
        public void MoTaMoiNhanhKhongLoi()
        {
            // Mọi nhánh, mọi tiềm năng: tâm pháp có khóa ngoài năm chỉ số đầu của K_STATS (maxdmg, atkp, mpregen, burst) từng làm AttrNote ném
            // IndexOutOfRange, bảng Nhân vật dựng dở (Văn Sức vòng D, 25/12/2026)
            foreach (var b in Skills.BRANCHES)
                foreach (var k in Attrs.ATTR_IDS)
                    Assert.DoesNotThrow(() => Skills.AttrNote(b.Sect, b.Id, k), b.Id + " " + k);
        }

        /// <summary>Game dựng sẵn ở bãi đầu với nhân vật đã vào nhánh, cấp 60, chiêu cho trước ở cấp cao nhất; tiềm năng cho trước</summary>
        static Game Ready(string sect, string branch, string attr, double pts, params string[] skills)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Sect = sect; c.Branch = branch; c.Lvl = 60;
            c.Skills = new JsMap<double> { [Skills.Basic(sect, branch).Id] = 1 };
            foreach (var id in skills) c.Skills[id] = Skills.MaxLv(Skills.SKILL[id]);
            c.Attr = Chars.EmptyAttr(); c.Attr[attr] = pts; c.AttrPts = 0;
            var g = new Game(c, 3); g.Refresh(); return g;
        }

        [Test]
        public void TangSucTheoThuocTinh()
        {
            // Kim Chung Tráo cấp cao nhất: điểm phòng ngự ngoại công bằng 70% Gân cốt (tổng thuộc tính) của người tung, làm tròn xuống
            var g = Ready("thieulam", "jx2", "thechat", 300, "jx26");
            double vit = g.Player.St.Pts[System.Array.IndexOf(Attrs.ATTR_IDS, "thechat")];
            g.Use("jx26");
            for (int i = 0; i < 200 && !g.Player.Buffs.Exists(b => b.Id == "jx26"); i++) { g.Tick(0.05); g.Events.Clear(); }
            var kb = g.Player.Buffs.Find(b => b.Id == "jx26"); Assert.IsNotNull(kb, "chưa có Kim Chung Tráo trên người");
            Assert.AreEqual(System.Math.Floor(0.7 * vit), kb.Pdef ?? 0, 1e-9, "ngoại phòng của Kim Chung Tráo phải là 70% Gân cốt");
            Assert.IsNull(kb.DefP, "không còn mức 15% gán cứng");
            // Tâm pháp bị động: Ngọc Nữ Tâm Kinh cộng điểm ngoại phòng thẳng vào chỉ số
            var c = Chars.SimChar("Nga", BotConfig.DefaultBot()); c.Sect = "ngami"; c.Branch = "jx8"; c.Lvl = 60; c.Skills = new JsMap<double> { ["jxb8"] = 1 };
            double p0 = Chars.CalcStats(c).Pdef; c.Skills["jx75"] = Skills.MaxLv(Skills.SKILL["jx75"]);
            Assert.AreEqual(p0 + Skills.SKILL["jx75"].Hi.Passive["pdef"], Chars.CalcStats(c).Pdef, 1, "Ngọc Nữ Tâm Kinh phải cộng điểm ngoại phòng");
            // Bảng Võ công ghi được phần theo thuộc tính
            CollectionAssert.Contains(SkillText.KLines(Skills.At(Skills.SKILL["jx26"], 10).BuffK), "ngoại phòng cộng thêm 70% Dẻo Dai");
        }
    }
}
