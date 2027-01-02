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
            // Cấp trùng sinh (chủ dự án chốt 02/01/2027): lần đầu 115, mỗi lần sau thêm 1, tối đa 125
            Assert.IsTrue(Economy.RebirthLevel(0) == 115 && Economy.RebirthLevel(1) == 116 && Economy.RebirthLevel(10) == 125 && Economy.RebirthLevel(40) == 125, "cấp trùng sinh sai");
            c.Lvl = 114; c.Money = Economy.Vang(3); c.Mats["loiLuanHoi"] = 1; c.Skills["jx136"] = 4;
            Assert.IsFalse(g.CanRebirth(), "lần 1 cần cấp 115");
            c.Lvl = 115; var k0 = Economy.RebirthCost(0); var tlc = Shops.MatKey(ChuyenPhai.TLC, true);
            Assert.IsTrue(g.Rebirth(), "không trùng sinh được lần 1");
            Assert.AreEqual(1, c.Mats[tlc], "mỗi lần trùng sinh nhận 1 Tu Luyện Châu khóa");
            Assert.IsTrue(c.Rebirth == 1 && c.Lvl == 10 && c.Xp == 0, $"sau lần 1: rebirth {c.Rebirth}, cấp {c.Lvl}");
            Assert.AreEqual(28 + 10 + 15, c.AttrPts, "điểm sau lần 1 (gồm 10 điểm thưởng trùng sinh, 15 điểm khởi đầu khi gốc về 1)");
            Assert.IsTrue(c.Money == Economy.Vang(3) - k0.Money && c.Mats["loiLuanHoi"] == 0, "trừ sai chi phí lần 1");
            Assert.AreEqual(4, c.Skills["jx136"], "mất võ công sau trùng sinh");

            // Lần 2: cấp 2 tới 10 mỗi cấp thêm 1 điểm (37), thưởng 20 điểm; cần 8 vàng, 10 linh thạch thường, 2 Lõi
            var k1 = Economy.RebirthCost(1);
            Assert.IsTrue(k1.Money == Economy.Vang(8) && k1.LsT == 10 && k1.Core == 2, "chi phí lần 2 sai");
            c.Lvl = 115; c.Money = Economy.Vang(8); c.LsT = 10; c.Mats["loiLuanHoi"] = 2;
            Assert.IsFalse(g.CanRebirth(), "lần 2 cần cấp 116");
            c.Lvl = 116;
            Assert.IsTrue(g.Rebirth(), "không trùng sinh được lần 2");
            Assert.AreEqual(2, c.Mats[tlc], "lần 2 nhận thêm 1 Tu Luyện Châu");
            Assert.AreEqual(37 + 20 + 15, c.AttrPts, "điểm sau lần 2");

            // Lên cấp 11 sau trùng sinh lần 2: 4 điểm gốc cộng 1
            double before = c.AttrPts; g.GainXp(World.XpNeed(10, c.Rebirth));
            Assert.IsTrue(c.Lvl == 11 && c.AttrPts - before == 5, $"lên cấp sau lần 2 được {c.AttrPts - before} điểm, mong 5");
        }

        [Test]
        public void DuongCongKinhNghiem()
        {
            // Đường cong kinh nghiệm liền mạch ở cấp 60, tăng dần tới 125
            double r = World.XpNeed(61) / World.XpNeed(60);
            Assert.IsTrue(r > 1 && r < 1.2, $"xpNeed(61) / xpNeed(60) = {Js.Fixed(r, 2)}");
            // Tăng ngặt ở mọi cấp, trừ cấp 97, 98 bằng cấp 96 như uplevel.txt (dòng 97, 98, 99 cùng 1.950.000.000)
            for (int l = 2; l <= 124; l++)
            {
                if (l == 97 || l == 98) Assert.AreEqual(World.XpNeed(96), World.XpNeed(l), $"cấp {l} bằng cấp 96 như server");
                else Assert.IsTrue(World.XpNeed(l) > World.XpNeed(l - 1), $"xpNeed không tăng ở cấp {l}");
            }
            // Chủ dự án chốt 01/01/2027: mỗi lần trùng sinh thêm 0,2 lần số chưa trùng sinh (lần 1 gấp 1,2, lần 2 gấp 1,4, lần 5 gấp 2), không trần
            foreach (double l in new double[] { 10, 50, 80, 90, 124 })
            {
                // XpNeed làm tròn sau khi nhân hệ số, nên lệch số đã làm tròn nhân hệ số tối đa 1
                Assert.AreEqual(World.XpNeed(l) * 1.2, World.XpNeed(l, 1), 1, $"cấp {l} trùng sinh 1");
                Assert.AreEqual(World.XpNeed(l) * 1.4, World.XpNeed(l, 2), 1, $"cấp {l} trùng sinh 2");
                Assert.AreEqual(World.XpNeed(l) * 2, World.XpNeed(l, 5), 1, $"cấp {l} trùng sinh 5");
                for (double n = 1; n <= 20; n++) Assert.Greater(World.XpNeed(l, n), World.XpNeed(l, n - 1), $"cấp {l}: trùng sinh {n} cần nhiều hơn lần trước");
            }
        }

        [Test]
        public void DuongCongJx2Cap70Toi99()
        {
            // Chủ dự án 28/12/2026: cấp 70 tới 99 theo settings/uplevel.txt của server; MatThatGen.JX2_NEED là cột đó (chỉ số 0 là dòng cấp 1),
            // kinh nghiệm để qua cấp L là dòng cấp L + 1 (docs/thiet-ke/kinh-nghiem-cap-jx2.md mục 1)
            Assert.AreEqual(XpJx2.TO - XpJx2.FROM + 1, XpJx2.NEED.Length);
            for (int l = XpJx2.FROM; l <= XpJx2.TO; l++)
            {
                Assert.AreEqual(MatThatGen.JX2_NEED[l], XpJx2.NEED[l - XpJx2.FROM], $"bảng XpJx2 lệch uplevel.txt ở cấp {l}");
                Assert.AreEqual(MatThatGen.JX2_NEED[l], World.XpNeed(l), $"cấp {l}");
                Assert.AreEqual(Js.Round(MatThatGen.JX2_NEED[l] * World.RebirthXpK(1)), World.XpNeed(l, 1), $"cấp {l} sau trùng sinh");
            }
            Assert.AreEqual(12710867, World.XpNeed(70)); Assert.AreEqual(169047146, World.XpNeed(79)); Assert.AreEqual(857601585, World.XpNeed(90));
            Assert.AreEqual(2000000000, World.XpNeed(99));
            // Dưới 70 giữ đường cong cũ từng số
            Assert.AreEqual(1353643, World.XpNeed(60)); Assert.AreEqual(2064994, World.XpNeed(69)); Assert.AreEqual(41265, World.XpNeed(10));
            // Trên 99 giữ dáng cũ, neo ở cấp 99: cấp 100 hơn cấp 99 chừng 4%, cấp 124 gấp khoảng 8,3 lần cấp 99
            Assert.That(World.XpNeed(100) / World.XpNeed(99), Is.EqualTo(1.0408).Within(1e-3));
            Assert.That(World.XpNeed(124) / World.XpNeed(99), Is.EqualTo(8.308).Within(1e-2));
            // Quy đổi mật thất đọc dòng cấp L + 1 như server: cấp 70 tới 99 nhận đúng số JX2, cấp 30 theo phần trăm của dòng cấp 31
            foreach (double lv in new double[] { 70, 85, 99 }) Assert.AreEqual(1000000, MatThat.Xp(1000000, lv, 0), "mật thất cấp " + lv);
            Assert.AreEqual(Js.Round(1000000 / MatThatGen.JX2_NEED[30] * World.XpNeed(30)), MatThat.Xp(1000000, 30, 0));
        }

        [Test]
        public void KinhNghiemQuaiJx2TuCap70()
        {
            // Từ cấp 70 kinh nghiệm hạ quái theo "Trị kinh nghiệm 1" của npcs.txt (docs/thiet-ke/kinh-nghiem-cap-jx2.md mục 7); dưới 70 như cũ
            var d = World.MOBS["jxm_39"]; Assert.IsNotNull(d, "Cá sấu2 (mẫu cấp 92)");
            Assert.AreEqual(World.MobXp(69) * d.Xp, World.MobXpKill(d, 69), "cấp 69 giữ công thức cũ");
            Assert.AreEqual(1830 * d.Xp, World.MobXpKill(d, 92), "quái khớp mẫu lấy đúng số server");
            Assert.AreEqual(1830 * d.Xp, World.MobXpKill(d, 94), "lệch mẫu 2 cấp vẫn lấy số mẫu");
            Assert.AreEqual(XpJx2.MobAt(80) * d.Xp, World.MobXpKill(d, 80), "lệch mẫu nhiều cấp thì theo đường thẳng");
            Assert.AreEqual(XpJx2.MobAt(85), World.MobXpAt(85)); Assert.AreEqual(World.MobXp(50), World.MobXpAt(50));
            Assert.That(XpJx2.MobAt(70), Is.EqualTo(964).Within(1)); Assert.That(XpJx2.MobAt(99), Is.EqualTo(1533).Within(1));
            // Trùm không lấy số mẫu thường
            foreach (var kv in World.MOBS) if (kv.Value.Boss == true) { Assert.AreEqual(XpJx2.MobAt(90) * kv.Value.Xp, World.MobXpKill(kv.Value, 90), kv.Key); break; }
            for (int l = 71; l <= 125; l++) Assert.Greater(XpJx2.MobAt(l), XpJx2.MobAt(l - 1));
        }

        [Test]
        public void ChenhCapKhiHaQuai()
        {
            // Quái dưới 70 giữ ngưỡng 5 cấp như luật cũ; quái từ 70 ngưỡng 10 cấp (docs/thiet-ke/kinh-nghiem-cap-jx2.md mục 7, chủ dự án 28/12/2026)
            Assert.AreEqual(1, XpJx2.GapK(55, 50)); Assert.AreEqual(0.89, XpJx2.GapK(56, 50), 1e-9); Assert.AreEqual(0.08, XpJx2.GapK(69, 50));
            Assert.AreEqual(1, XpJx2.GapK(90, 80)); Assert.AreEqual(0.78, XpJx2.GapK(92, 80), 1e-9); Assert.AreEqual(0.45, XpJx2.GapK(95, 80), 1e-9);
            Assert.AreEqual(0.08, XpJx2.GapK(99, 80));
            // Quái cao hơn người chơi không được cộng thêm
            Assert.AreEqual(1, XpJx2.GapK(70, 80));
        }

        [Test]
        public void TongTiemNang()
        {
            // TotalPotential theo cột chưa chuyển sinh của uplevel.txt cộng ⌊0,5 × số lần trùng sinh⌋ mỗi cấp (chủ dự án chốt 02/01/2027): cấp 30 có 120
            // điểm; cấp 10 có 28 khi trùng sinh 1, 37 khi trùng sinh 2; cấp 80 có 525, trùng sinh 2 thêm 79
            Assert.AreEqual(120, Chars.TotalPotential(30, 0));
            Assert.AreEqual(28, Chars.TotalPotential(10, 1));
            Assert.AreEqual(37, Chars.TotalPotential(10, 2));
            Assert.AreEqual(525, Chars.TotalPotential(80, 0)); Assert.AreEqual(525, Chars.TotalPotential(80, 1)); Assert.AreEqual(604, Chars.TotalPotential(80, 2));
        }
    }
}
