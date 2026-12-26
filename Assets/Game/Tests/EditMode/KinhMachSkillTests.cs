// Kinh mạch vòng 3a (docs/thiet-ke/kinh-mach.md mục 5.1): bốn kỹ năng huyệt cuối mạch, cấp bằng tầng huyệt. Nội Hỏa bị động; Phá Phủ 10 giây sinh
// lực, phòng; Thiểm Hiển dịch chuyển không xuyên ô chặn; Cấp Tốc bật tắt, tốn thể lực, dồn tốc chạy khi di chuyển, về 0 khi đứng yên.
using System.Reflection;
using LacKiem.Bot;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class KinhMachSkillTests
    {
        static Game NewGame()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot());
            var g = new Game(c, 1); Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = 90; c.Mats[KinhMach.K_REALM] = 6; g.Refresh();
            g.Player.Mp = g.Player.St.MpMax; return g;
        }
        static readonly MethodInfo TICK = typeof(Game).GetMethod("KmSkillTick", BindingFlags.NonPublic | BindingFlags.Instance);
        static void Tick(Game g, double dt) { g.C.Clock += dt; TICK.Invoke(g, new object[] { dt }); }

        [Test]
        public void NoiHoaBiDong()
        {
            var g = NewGame(); var c = g.C; var s0 = Chars.CalcStats(c);
            c.Mats[KinhMach.NodeKey(KinhMach.SK_NOI_HOA)] = 6; var s6 = Chars.CalcStats(c);
            Assert.AreEqual(0.20, s6.Crit - s0.Crit, 1e-6, "tầng 6: đánh chí mạng +20%");
            Assert.IsNotNull(g.KmSkillWhy(KinhMach.SK_NOI_HOA), "bị động, không bấm dùng");
        }

        [Test]
        public void PhaPhuMuoiGiay()
        {
            var g = NewGame(); var c = g.C; c.Mats[KinhMach.NodeKey(KinhMach.SK_PHA_PHU)] = 1;
            double hp0 = g.Player.St.HpMax, mp0 = g.Player.Mp; g.Player.Hp = hp0 / 2;
            Assert.IsTrue(g.KmSkillUse(KinhMach.SK_PHA_PHU));
            Assert.AreEqual(hp0 / 2, g.Player.Hp, 1e-6, "chỉ cộng giới hạn, không hồi máu");
            Assert.Greater(g.Player.St.HpMax, hp0 + 2000, "tầng 1: sinh lực tối đa +3.000");
            Assert.AreEqual(System.Math.Floor(g.Player.St.MpMax * 0.05), mp0 - g.Player.Mp, 1e-6, "tốn 5% nội lực");
            Assert.IsNotNull(g.KmSkillWhy(KinhMach.SK_PHA_PHU), "đang hồi chiêu");
            Tick(g, 11); Assert.AreEqual(hp0, g.Player.St.HpMax, 1e-6, "hết 10 giây thì về như cũ");
            Assert.AreEqual(KinhMach.PHA_PHU_CD - 11, g.KmSkillCd(KinhMach.SK_PHA_PHU), 1e-6);
        }

        [Test]
        public void ThiemHienKhongXuyenOChan()
        {
            var g = NewGame(); var c = g.C; c.Mats[KinhMach.NodeKey(KinhMach.SK_THIEM_HIEN)] = 6; var p = g.Player;
            double x0 = p.X, y0 = p.Y;
            Assert.IsTrue(g.KmSkillUse(KinhMach.SK_THIEM_HIEN));
            double d = System.Math.Sqrt((p.X - x0) * (p.X - x0) + (p.Y - y0) * (p.Y - y0));
            Assert.LessOrEqual(d, KinhMach.THIEM_RANGE + 1e-6);
            Assert.IsFalse(PathFind.Blocked(g.Map, p.X, p.Y), "không đứng vào ô chặn");
            Assert.AreEqual(30, g.KmSkillCd(KinhMach.SK_THIEM_HIEN), 1e-6, "tầng 6 hồi chiêu 30 giây");
        }

        [Test]
        public void CapTocDonTocVaThe()
        {
            var g = NewGame(); var c = g.C; c.Mats[KinhMach.NodeKey(KinhMach.SK_CAP_TOC)] = 1; var p = g.Player;
            double sp0 = p.St.Speed, st0 = g.StaminaNow;
            Assert.IsTrue(g.KmSkillUse(KinhMach.SK_CAP_TOC)); Assert.IsTrue(g.KmCapTocOn);
            p.State = "move";
            for (int i = 0; i < 80; i++) Tick(g, 0.05);
            Assert.AreEqual(2, c.Mats[KinhMach.K_CAP_TOC_N], "4 giây di chuyển thêm hai nấc");
            Assert.Greater(p.St.Speed, sp0);
            Assert.Less(g.StaminaNow, st0, "tốn thể lực");
            p.State = "idle"; Tick(g, 0.05); Assert.AreEqual(0, c.Mats[KinhMach.K_CAP_TOC_N], "đứng yên thì nấc về 0");
            Assert.AreEqual(37, KinhMach.CapTocPct(1, 3), 1e-9, "tầng 1: 15%, 30%, trần 37%");
            Assert.IsTrue(g.KmSkillUse(KinhMach.SK_CAP_TOC)); Assert.IsFalse(g.KmCapTocOn, "bấm lần nữa thì tắt");
        }
    }
}
