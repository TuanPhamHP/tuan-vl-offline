// Kinh mạch vòng 3b, 3c (docs/thiet-ke/kinh-mach.md mục 5.2, 5.3): hiệu ứng huyệt khi đánh trúng (Bách Hội, Thân Trụ, Phong Phủ, Thiên Tông,
// Thương Khúc; RNG riêng, chỉ gieo khi có huyệt), Tẩy Trần Đan, chân khí chiến trường.
using System.Linq;
using System.Reflection;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class KinhMachTrigTests
    {
        static Game NewGame(string sect = "vodang")
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot());
            var g = new Game(c, 1); Assert.IsTrue(g.TestBoost(sect)); c.Lvl = 90; c.Mats[KinhMach.K_REALM] = 6; g.Refresh(); return g;
        }
        static Actor Mob(Game g)
        {
            var mk = typeof(Game).GetMethod("MkMob", BindingFlags.NonPublic | BindingFlags.Instance);
            return (Actor)mk.Invoke(g, new object[] { World.MOBS["jxm_360"], 80.0, g.Player.X + 1, g.Player.Y, false, true });
        }
        static readonly MethodInfo HIT = typeof(Game).GetMethod("Hit", BindingFlags.NonPublic | BindingFlags.Instance);
        static void Hit(Game g, Actor src, Actor dst) => HIT.Invoke(g, new object[] { src, dst, 1.0, null });
        static Buff BuffOf(Actor a, string id) => a.Buffs.FirstOrDefault(b => b.Id == id);

        [Test]
        public void ThanTruGanCoDocMoiDon()
        {
            var g = NewGame(); g.C.Mats[KinhMach.NodeKey(27)] = 3; var m = Mob(g);
            Hit(g, g.Player, m);
            var b = BuffOf(m, "gear:km27"); Assert.IsNotNull(b, "Thân Trụ gắn cổ độc lên mục tiêu");
            Assert.AreEqual(KinhMach.TRIG_DUR, b.Dur, 1e-9); Assert.Greater(b.Dps ?? 0, 0);
            Assert.IsTrue(KinhMach.TrigLive(27) && !KinhMach.TrigLive(20), "Hậu Đỉnh chưa có tác dụng");
        }

        [Test]
        public void BachHoiTyLeVaGianCach()
        {
            var g = NewGame(); g.C.Mats[KinhMach.NodeKey(24)] = 6; var m = Mob(g);
            int got = 0; double last = -99, minGap = 99;
            for (int i = 0; i < 400; i++)
            {
                g.C.Clock += 0.5; m.Hp = m.St.HpMax; g.Player.Buffs.RemoveAll(b => b.Id == "km:24");
                Hit(g, g.Player, m);
                if (BuffOf(g.Player, "km:24") is Buff b) { got++; Assert.AreEqual(384, b.Dmg ?? 0, 1e-9, "tầng 6: sát thương tăng 384"); if (last > 0) minGap = System.Math.Min(minGap, g.C.Clock - last); last = g.C.Clock; }
            }
            Assert.That(got, Is.InRange(5, 60), "10% mỗi đòn, giãn cách 2 giây");
            Assert.GreaterOrEqual(minGap, KinhMach.TRIG_CD - 1e-9);
        }

        [Test]
        public void ThienTongChiChoNgoaiCong()
        {
            var g = NewGame(); string t = Skills.DmgOf(g.C.Sect, g.C.Branch);
            g.C.Mats[KinhMach.NodeKey(38)] = 6; g.C.Mats[KinhMach.NodeKey(53)] = 6; var m = Mob(g);
            for (int i = 0; i < 300; i++) { g.C.Clock += 2.5; m.Hp = m.St.HpMax; Hit(g, g.Player, m); }
            bool ngoai = BuffOf(g.Player, "km:38") != null || g.Player.Buffs.Any(b => b.Id == "km:38");
            bool noi = g.Player.Buffs.Any(b => b.Id == "km:53");
            if (t == "noi") Assert.IsTrue(!ngoai, "nhân vật nội công không nhận Thiên Tông"); else Assert.IsTrue(!noi, "nhân vật ngoại công không nhận Thương Khúc");
        }

        [Test]
        public void KhongHuyetKhongGieo()
        {
            var g = NewGame(); var m = Mob(g);
            for (int i = 0; i < 50; i++) Hit(g, g.Player, m);
            Assert.IsFalse(g.Player.Buffs.Any(b => b.Id != null && b.Id.StartsWith("km:")));
            Assert.IsFalse(m.Buffs.Any(b => b.Id != null && b.Id.StartsWith("gear:km")));
        }

        [Test]
        public void TayTranDan()
        {
            var g = NewGame(); var c = g.C; c.Mats[KinhMach.K_REALM] = 1; c.Mats[KinhMach.K_QI] = 1000;
            c.Mats[Shops.MatKey(KinhMach.TAY_TRAN, true)] = 3;
            Assert.IsNull(g.UseGoodsWhy(KinhMach.TAY_TRAN)); Assert.IsTrue(g.UseGoods(KinhMach.TAY_TRAN));
            Assert.AreEqual(1400, g.KmQi, 1e-9, "mỗi viên 400 chân khí");
            c.Mats[KinhMach.K_REALM] = 2; c.Mats[KinhMach.K_QI] = KinhMach.TAY_TRAN_LIMIT;
            Assert.IsNotNull(g.UseGoodsWhy(KinhMach.TAY_TRAN), "Khí Hải cộng Đan Điền từ 150.000 thì không dùng được");
            Assert.AreEqual(0.04, KinhMach.LsTayTranP(4)); Assert.AreEqual(0.05, KinhMach.LsTayTranP(5)); Assert.AreEqual(0, KinhMach.LsTayTranP(3));
            Assert.AreEqual(10, KinhMach.QI_CT_LOSE); Assert.AreEqual(30, KinhMach.QI_CT_WIN);
        }
    }
}
