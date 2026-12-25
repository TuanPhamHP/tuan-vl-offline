// Sách trấn phái 0,112 ở ô mật tịch phụ, chiêu trấn phái trần cấp 10, ghép tàn quyển ở sư phụ lưu phái (Data/TranPhai.cs, Sim/Game.TranPhai.cs)
using System;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class TranPhaiTests
    {
        bool jx2Was;
        [SetUp]
        public void Nap()
        {
            jx2Was = World.JX2_ONLY; World.JX2_ONLY = true;
            if (!Jx2Items.LoadDefault() || !Jx2Books.LoadDefault()) Assert.Ignore("chưa có Jx2Data/items.tsv, books.tsv");
        }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;

        [Test]
        public void SachVaSuPhu()
        {
            Assert.AreEqual(14, TranPhai.MASTERS.Length);
            foreach (var m in TranPhai.MASTERS)
            {
                var d = Jx2Books.Book(m.Book); Assert.IsNotNull(d, m.Name + ": sách " + m.Book);
                Assert.AreEqual(TranPhai.GRP, d.Grp); Assert.AreEqual(m.Route, d.Route); Assert.AreEqual(85, d.Lvl); Assert.AreEqual(1, d.Skills.Length);
                var sk = Skills.SKILL["jx" + d.Skills[0]]; Assert.IsNotNull(sk, d.Name + ": chiêu trấn phái có trong game"); Assert.AreEqual(m.Skill, sk.Id, d.Name + ": chiêu của sách"); Assert.IsTrue(TranPhai.IsTranSkill(sk.Id)); Assert.AreEqual(20, Skills.MaxLv(sk), sk.Name);
                Assert.AreEqual(m.Route, BossSuMon.Route(sk.Branch), d.Name + ": chiêu đúng lưu phái");
                var n = World.Npc(m.Npc); Assert.IsNotNull(n, m.Name + ": NPC có trong game");
                Assert.AreEqual(m.Map, n.Map); Assert.AreEqual(TranPhai.ROLE, n.Role); Assert.AreEqual(m.Name, n.Name);
                StringAssert.StartsWith(Jx2Npcs.MODEL + "passby_", n.Look.Model, m.Name + ": model của client");
                for (int i = 0; i < 3; i++) Assert.IsNotNull(ItemLooks.Goods(BossSuMon.TanKey(m.Route, i)), m.Name + ": tàn quyển " + i);
            }
            Assert.AreEqual(100, TranPhai.Chance(true, true, true)); Assert.AreEqual(5, TranPhai.Chance(true, true, false)); Assert.AreEqual(50, TranPhai.Chance(true, false, true));
            Assert.AreEqual(60, TranPhai.Chance(false, true, true)); Assert.AreEqual(1, TranPhai.Chance(true, false, false)); Assert.AreEqual(3, TranPhai.Chance(false, true, false));
            Assert.AreEqual(40, TranPhai.Chance(false, false, true)); Assert.AreEqual(0, TranPhai.Chance(false, false, false));
        }

        /// <summary>Thiếu Lâm tục gia (lưu phái 2, sách 101 Dịch Cân Kinh, chiêu jx32) cấp 90</summary>
        static Game NewGame()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 3); g.Events.Clear();
            Assert.IsTrue(g.TestBoost("thieulam", "jx2")); c.Lvl = 90; g.Refresh(); return g;
        }

        [Test]
        public void OPhuVaCapChieu()
        {
            var g = NewGame(); var c = g.C;
            c.Skills["jx32"] = 10; g.Refresh();
            Assert.AreEqual("tran", g.LearnWhy("jx32"), "từ cấp 10 không học thêm ở sư phụ");
            var b = g.GainBook(101, false); Assert.IsNotNull(b);
            Assert.IsTrue(g.BookEquip(b.Id)); Assert.AreEqual(b.Id, c.BookPhu, "sách trấn phái vào ô phụ"); Assert.AreEqual(0, c.BookOn);
            Assert.AreEqual(10, g.SkillLv("jx32"), "chưa lĩnh hội thành nào");
            b.Thanh = 4; Assert.AreEqual(14, g.SkillLv("jx32")); Assert.AreEqual(4, g.TranBonus("jx32"));
            b.Thanh = 10; Assert.AreEqual(20, g.SkillLv("jx32"), "tối đa cấp 20");
            Assert.AreEqual(0, g.TranBonus("jx31"), "chiêu khác không được cộng");
            c.Skills["jx32"] = 0; Assert.AreEqual(0, g.SkillLv("jx32"), "chưa học thì sách không dạy chiêu");
            // Sách thường vẫn mang ở ô chính, hai ô cùng lúc
            var so = g.GainBook(Jx2Books.BOOKS.Find(d => d.Grp == "so" && d.Route == 2).Id, false);
            Assert.IsTrue(g.BookEquip(so.Id)); Assert.AreEqual(so.Id, c.BookOn); Assert.AreEqual(b.Id, c.BookPhu);
            Assert.AreEqual(so, g.BookTrain, "tọa thiền luyện ô chính trước");
            g.BookOff(); Assert.AreEqual(b, g.BookTrain, "ô chính trống thì luyện ô phụ");
            g.BookPhuOff(); Assert.AreEqual(0, c.BookPhu); Assert.IsNull(g.BookTrain);
            // Lưu phái khác không mang được
            var other = g.GainBook(109, false); Assert.IsNotNull(g.BookWhy(other)); Assert.IsFalse(g.BookEquip(other.Id));
        }

        [Test]
        public void SaveCuHaCapChieu()
        {
            var g = NewGame(); var c = g.C; c.Skills["jx32"] = 15; double money = c.Money;
            var g2 = new Game(c, 5);
            Assert.AreEqual(10, g2.C.Skills["jx32"], "nạp lại thì về cấp 10");
            Assert.Greater(g2.C.Money, money, "trả lại tiền của các cấp vượt");
            var g3 = new Game(g2.C, 6); Assert.AreEqual(10, g3.C.Skills["jx32"]);
        }

        [Test]
        public void GhepTanQuyen()
        {
            var g = NewGame(); var c = g.C; var m = TranPhai.Master("jx204_sp2"); var n = World.Npc(m.Npc);
            g.Enter(m.Map); var p = g.Player; p.X = p.Px = n.X + 0.8; p.Y = p.Py = n.Y; p.Path.Clear();
            Assert.AreEqual(TranPhai.SAY_NO_PAGE, g.TranGhepWhy(m.Npc));
            // Sư phụ khác lưu phái không nhận
            Assert.AreEqual(TranPhai.SAY_NOT_MINE, g.TranGhepWhy("jx204_sp4"));
            // Đủ ba trang: chắc ra sách, mỗi loại mất một tờ (thừa giữ lại)
            c.Mats[BossSuMon.TanKey(2, 0)] = 2; c.Mats[BossSuMon.TanKey(2, 1)] = 1; c.Mats[BossSuMon.TanKey(2, 2)] = 1;
            Assert.AreEqual(100, g.TranGhepChance(m.Npc)); int books = c.Books.Count;
            Assert.IsTrue(g.TranGhep(m.Npc)); Assert.AreEqual(books + 1, c.Books.Count); Assert.AreEqual(101, c.Books[c.Books.Count - 1].N);
            Assert.AreEqual(1, c.Mats[BossSuMon.TanKey(2, 0)]); Assert.AreEqual(0, c.Mats[BossSuMon.TanKey(2, 1)]); Assert.AreEqual(0, c.Mats[BossSuMon.TanKey(2, 2)]);
            // Chỉ trang thượng: 1%, thất bại vẫn mất trang
            Assert.AreEqual(1, g.TranGhepChance(m.Npc));
            int okN = 0; for (int i = 0; i < 300; i++) { c.Mats[BossSuMon.TanKey(2, 2)] = 1; if (g.TranGhep(m.Npc)) okN++; }
            Assert.That(okN, Is.InRange(80, 160), "chỉ trang hạ: 40% của 300 lần, ra " + okN);
            Assert.AreEqual(0, c.Mats[BossSuMon.TanKey(2, 2)]);
        }
    }
}
