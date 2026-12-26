// Port của test/rebirth.ts: trùng sinh (cần Game, để trong #if GAME_READY) và đường cong kinh nghiệm.
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class RebirthTests
    {
        [Test]
        public void TrungSinh()
        {
            var c = Chars.SimChar("Luân Hồi", BotConfig.DefaultBot()); c.Sect = "vodang"; c.Branch = "daogia"; c.Skills = new JsMap<double> { ["jxb14"] = 1 };
            var g = new Game(c, 3);
            // Đi tới NPC Trùng Sinh: phải tới được, không bị nhà hay cây chặn
            g.GoNpc("huyenco");
            for (int i = 0; i < 400 && !g.Near("rebirth"); i++) { g.Tick(0.05); g.Events.Clear(); }
            Assert.IsTrue(g.Near("rebirth"), "không đi tới được Đạo nhân Huyền Cơ");

            // Chưa đủ điều kiện thì không cho
            Assert.IsFalse(g.Rebirth(), "cho trùng sinh khi chưa đủ cấp");

            // Lần 1: về cấp 10, điểm tiềm năng theo bảng JX2 cấp 2 tới 10 (8 × 3 + 4 = 28, docs/thiet-ke/van-suc.md mục 7), trừ đúng chi phí
            c.Lvl = 125; c.Money = Economy.Vang(3); c.Mats["loiLuanHoi"] = 1; c.Skills["jx136"] = 4;
            var k0 = Economy.RebirthCost(0);
            Assert.IsTrue(g.Rebirth(), "không trùng sinh được lần 1");
            Assert.IsTrue(c.Rebirth == 1 && c.Lvl == 10 && c.Xp == 0, $"sau lần 1: rebirth {c.Rebirth}, cấp {c.Lvl}");
            Assert.AreEqual(28 + 15, c.AttrPts, "điểm sau lần 1 (gồm 15 điểm khởi đầu khi gốc về 1)");
            Assert.IsTrue(c.Money == Economy.Vang(3) - k0.Money && c.Mats["loiLuanHoi"] == 0, "trừ sai chi phí lần 1");
            Assert.AreEqual(4, c.Skills["jx136"], "mất võ công sau trùng sinh");

            // Lần 2: vẫn 28 điểm (bảng JX2 chỉ cho nhiều hơn ở cấp cao), cần 8 vàng, 10 linh thạch thường, 2 Lõi
            var k1 = Economy.RebirthCost(1);
            Assert.IsTrue(k1.Money == Economy.Vang(8) && k1.LsT == 10 && k1.Core == 2, "chi phí lần 2 sai");
            c.Lvl = 125; c.Money = Economy.Vang(8); c.LsT = 10; c.Mats["loiLuanHoi"] = 2;
            Assert.IsTrue(g.Rebirth(), "không trùng sinh được lần 2");
            Assert.AreEqual(28 + 15, c.AttrPts, "điểm sau lần 2");

            // Lên cấp 11 sau trùng sinh lần 2: 4 điểm như bảng JX2 cột chuyển sinh 2
            double before = c.AttrPts; g.GainXp(World.XpNeed(10, c.Rebirth));
            Assert.IsTrue(c.Lvl == 11 && c.AttrPts - before == 4, $"lên cấp sau lần 2 được {c.AttrPts - before} điểm, mong 4");
        }

        [Test]
        public void DuongCongKinhNghiem()
        {
            // Đường cong kinh nghiệm liền mạch ở cấp 60, tăng dần tới 125
            double r = World.XpNeed(61) / World.XpNeed(60);
            Assert.IsTrue(r > 1 && r < 1.2, $"xpNeed(61) / xpNeed(60) = {Js.Fixed(r, 2)}");
            for (int l = 2; l <= 124; l++) Assert.IsTrue(World.XpNeed(l) > World.XpNeed(l - 1), $"xpNeed không tăng ở cấp {l}");
            Assert.IsTrue(World.XpNeed(80, 1) < World.XpNeed(80, 0), "sau trùng sinh không cần ít kinh nghiệm hơn");
        }

        [Test]
        public void TongTiemNang()
        {
            // TotalPotential theo bảng uplevel.txt của JX2 (25/12/2026): cấp 30 có 120 điểm; trùng sinh về cấp 10 có 28 ở mọi cột; cột chuyển sinh
            // cho nhiều hơn ở cấp cao (cấp 80: 525 chưa chuyển sinh, 538 chuyển sinh 1)
            Assert.AreEqual(120, Chars.TotalPotential(30, 0));
            Assert.AreEqual(28, Chars.TotalPotential(10, 1));
            Assert.AreEqual(28, Chars.TotalPotential(10, 2));
            Assert.AreEqual(525, Chars.TotalPotential(80, 0)); Assert.AreEqual(538, Chars.TotalPotential(80, 1));
        }
    }
}
