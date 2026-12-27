// Kinh mạch vòng 3a (docs/thiet-ke/kinh-mach.md mục 5.1): bốn kỹ năng huyệt cuối mạch, cấp bằng tầng huyệt. Nội Hỏa bị động; Phá Phủ 10 giây sinh
// lực, phòng; Thiểm Hiển dịch chuyển không xuyên ô chặn; Cấp Tốc bật tắt, tốn thể lực, dồn tốc chạy khi di chuyển, về 0 khi đứng yên.
using System.Linq;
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

        [Test]
        public void ThuocTinhCoCoCheRieng()
        {
            var g = NewGame(); var c = g.C;
            // Quan Nguyên (inc_exp_gain): kinh nghiệm nhận được tăng %; Kiến Li (dec_equip_need): giảm cấp yêu cầu trang bị
            int qn = KinhMach.NODES.First(n => n.Attrs.Any(a => a.Magic == KinhMach.M_EXP)).Id, kl = KinhMach.NODES.First(n => n.Attrs.Any(a => a.Magic == KinhMach.M_EQUIP_NEED)).Id;
            c.Lvl = 50; c.Xp = 0; g.GainXp(1000); double base0 = c.Xp;
            c.Mats[KinhMach.NodeKey(qn)] = 6; c.Xp = 0; g.GainXp(1000);
            Assert.AreEqual(System.Math.Round(base0 * 1.3), c.Xp, 1, "tầng 6: kinh nghiệm +30%");
            Assert.IsTrue(KinhMach.SpecialLive(KinhMach.M_EXP) && KinhMach.SpecialLive("state_weapon_restore_600s"));
            // Cấp quy đổi: vũ khí Hào Hiệp cấp 590 cần trùng sinh 5 cấp 90; Kiến Li tầng 6 giảm 8 cấp
            var hh = Jx2Items.Get("2_30732"); Assume.That(hh != null, "items.tsv có Hào Hiệp Kiếm của Võ Đang Đạo Gia");
            var w = Items.FromTpl(hh, c.NextId++, c.Sect); c.Lvl = 85; c.Rebirth = 5;
            StringAssert.Contains("trùng sinh 5", Chars.EquipWhy(c, w) ?? "");
            c.Mats[KinhMach.NodeKey(kl)] = 6; Assert.IsFalse((Chars.EquipWhy(c, w) ?? "").Contains("trùng sinh"), "Kiến Li tầng 6: 582 thì cấp 85 trùng sinh 5 đủ");
        }

        [Test]
        public void HoiDoBenMoi600Giay()
        {
            var g = NewGame(); var c = g.C; int lt = KinhMach.NODES.First(n => n.Attrs.Any(a => a.Magic == "state_weapon_restore_600s")).Id;
            c.Mats[KinhMach.NodeKey(lt)] = 6; var w = c.Equip["weapon"]; Assume.That(w != null && w.DurMax > 10, "đang cầm vũ khí có độ bền");
            w.Dur = w.DurMax - 10; c.Clock = 1200.5; Tick(g, 0.05);
            Tick(g, 600); Assert.AreEqual(w.DurMax - 6, w.Dur, 1e-9, "tầng 6: mỗi 600 giây hồi 4 độ bền vũ khí");
        }

        [Test]
        public void TiemNangAnhHuongChiSo()
        {
            var g = NewGame(); var c = g.C; int kt = KinhMach.NODES.First(n => n.Attrs.Any(a => a.Magic == KinhMach.M_VIT_LIFE)).Id;
            var s0 = Chars.CalcStats(c); c.Mats[KinhMach.NodeKey(kt)] = 6; var s6 = Chars.CalcStats(c);
            double vit = s0.Pot[System.Array.IndexOf(Attrs.ATTR_IDS, "thechat")];
            Assert.Greater(s6.HpMax, s0.HpMax, "Kiên Tĩnh tầng 6: phần sinh lực do Gân cốt +20%");
            Assert.IsTrue(KinhMach.SpecialLive(KinhMach.M_STR_ATK) && KinhMach.SpecialLive(KinhMach.M_ENE_ATK));
        }

        [Test]
        public void LenNguaVaTranhDayLui()
        {
            var g = NewGame(); var c = g.C;
            int tq = KinhMach.NODES.First(n => n.Attrs.Any(a => a.Magic == KinhMach.M_MOUNT)).Id, ms = KinhMach.NODES.First(n => n.Attrs.Any(a => a.Magic == KinhMach.M_KNOCK)).Id;
            double t0 = g.MountTime(); c.Mats[KinhMach.NodeKey(tq)] = 6;
            Assert.Less(g.MountTime(), t0, "Thần Quyết tầng 6: tốc lên ngựa +200");
            double k0 = Chars.CalcStats(c).CcKnock; c.Mats[KinhMach.NodeKey(ms)] = 6;
            Assert.AreEqual(0.10, Chars.CalcStats(c).CcKnock - k0, 1e-9, "Mục Song tầng 6: tránh đẩy lùi +10%");
        }

        [Test]
        public void KyNangHuyetTrenThanhPhim()
        {
            var g = NewGame(); var c = g.C;
            Assert.IsFalse(g.Slottable("jx30124"), "chưa thông Thiếu Xung thì không có Phá Phủ");
            c.Mats[KinhMach.NodeKey(KinhMach.SK_PHA_PHU)] = 2; g.Refresh();
            Assert.AreEqual(2, c.Skills["jx30124"], "cấp kỹ năng đồng bộ theo tầng huyệt");
            Assert.IsTrue(g.Slottable("jx30124")); Assert.AreEqual("ok", g.CanCast("jx30124"));
            Assert.IsTrue(g.KmSkills.Exists(x => x.Id == "jx30124")); Assert.AreEqual("km", g.LearnWhy("jx30124"), "không học ở sư phụ");
            g.BindKey("Q", "jx30124", "R"); Assert.AreEqual("jx30124", g.HotKeyOf("Q")?.S);
            double hp0 = g.Player.St.HpMax; g.Use("jx30124");
            Assert.Greater(g.Player.St.HpMax, hp0, "bấm phím là dùng Phá Phủ");
            Assert.AreEqual("cd", g.CanCast("jx30124")); Assert.Greater(g.Cds["jx30124"], 0, "ô thanh phím hiện hồi chiêu");
            c.Mats[KinhMach.NodeKey(KinhMach.SK_PHA_PHU)] = 0; g.Refresh();
            Assert.IsFalse(c.Skills.Has("jx30124"), "tẩy mạch thì mất kỹ năng"); Assert.IsFalse(g.Slottable("jx30124"));
        }

        [Test]
        public void ThiemHienNhamDiem()
        {
            var g = NewGame(); var c = g.C; c.Mats[KinhMach.NodeKey(KinhMach.SK_THIEM_HIEN)] = 6; g.Refresh(); var p = g.Player;
            double x0 = p.X, y0 = p.Y;
            // Nhắm một điểm gần trong tầm: tới đúng điểm hay ô đi được cuối cùng trước điểm, không vượt quá điểm
            Assert.AreEqual("ok", g.CastAt("jx30123", x0 + 2, y0));
            double d = System.Math.Sqrt((p.X - x0) * (p.X - x0) + (p.Y - y0) * (p.Y - y0));
            Assert.LessOrEqual(d, 2 + 1e-6); Assert.IsFalse(PathFind.Blocked(g.Map, p.X, p.Y));
        }
    }
}
