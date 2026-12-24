// Tiềm năng theo hệ phái (chủ dự án 24/12/2026, chien-dau-jx2.md mục Tiềm năng theo hệ phái): tiềm năng chính và phụ của 22 nhánh theo
// lời sư phụ JX2, auto chia điểm theo tỉ lệ với trần mềm, tâm pháp cộng điểm sát thương theo thuộc tính (PassiveK), hai khúc đàn Nga My
// theo Thân pháp, dòng mô tả riêng của nhánh trên bảng Nhân vật.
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
            // Gân cốt 3, Sức mạnh 2: Gân cốt tới 350 trước, Sức mạnh đuổi tới 350, rồi tổng lại về tỉ lệ 3:2 (540 và 360)
            Assert.AreEqual(540, big["thechat"], 1e-9); Assert.AreEqual(360, big["coluc"], 1e-9);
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
            double d = p2 - p1, k = sk.Hi.PassiveK["phanxa"];
            Assert.AreEqual(0.2, k, 1e-9);
            Assert.IsTrue(d >= 100 * (1 + k) - 2, $"Thân pháp phải cộng {1 + k} công mỗi điểm, đo được {d / 100}");
            // Kiếm Tôn: Nhân Kiếm Hợp Nhất theo cả Sức mạnh và Gân cốt
            var kt = Skills.SKILL["jx1887"].Hi?.PassiveK ?? Skills.SKILL["jx1887"].PassiveK;
            Assert.AreEqual(0.5, kt["coluc"], 1e-9); Assert.AreEqual(0.5, kt["thechat"], 1e-9);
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
        }
    }
}
