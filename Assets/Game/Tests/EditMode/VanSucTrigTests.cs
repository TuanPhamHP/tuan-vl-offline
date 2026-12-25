// Văn Sức vòng F3 (docs/thiet-ke/van-suc.md mục 2, 11): dòng 2.23 (bị đánh trúng tăng thủ mọi hệ) và 2.24 (đánh trúng tăng công mọi hệ) của
// áo theo settings/skill/special_state_config.txt của server: xác suất 20% mỗi lần, 5 giây, giãn cách 20 và 25 giây, RNG riêng.
using System.Linq;
using System.Reflection;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class VanSucTrigTests
    {
        static Game NewGame(int seed = 1)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot());
            var g = new Game(c, seed); Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = 90; c.Bag.Clear(); g.Refresh(); return g;
        }
        /// <summary>Mặc áo Văn Sức cấp tier (particular theo cấp) phẩm chất q với dòng 2 là no</summary>
        static Item Wear(Game g, string id, int no, double q = 3)
        {
            var c = g.C; var it = VanSuc.MakeWith(VanSuc.Piece(id), q, c.NextId++, 1, no, 1); c.Bag.Add(it); g.Equip(it);
            Assert.AreSame(it, c.Equip[VanSuc.AO]); return it;
        }
        static Actor Mob(Game g)
        {
            var mk = typeof(Game).GetMethod("MkMob", BindingFlags.NonPublic | BindingFlags.Instance);
            var m = (Actor)mk.Invoke(g, new object[] { World.MOBS["jxm_360"], 80.0, g.Player.X + 1, g.Player.Y, false, true });
            return m;
        }
        static readonly MethodInfo HIT = typeof(Game).GetMethod("Hit", BindingFlags.NonPublic | BindingFlags.Instance);
        static void Hit(Game g, Actor src, Actor dst) => HIT.Invoke(g, new object[] { src, dst, 1.0, null });
        static double[] EleAtk(Game g) => (double[])typeof(Game).GetMethod("VsEleAtk", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(g, new object[] { g.Player });
        static double[] EleDef(Game g) => (double[])typeof(Game).GetMethod("VsEleDef", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(g, new object[] { g.Player });

        [Test]
        public void DongKichHoatTheoServer()
        {
            // 2.23: 14127 (cấp món 1), 14128 (2), 14441 (3), 14888 (4) → trạng thái 35, 69, 72, 120, thủ mọi hệ 36, 39, 42, 57
            // 2.24: 14129, 14130, 14442, 14889 → trạng thái 36, 70, 73, 121, công mọi hệ 48, 52, 65, 80
            Assert.AreEqual(8, VanSuc.TRIGS.Count);
            var want = new (string id, int st, string on, double v, double cd)[]
            {
                ("14127", 35, "hurt", 36, 360), ("14128", 69, "hurt", 39, 360), ("14441", 72, "hurt", 42, 360), ("14888", 120, "hurt", 57, 360),
                ("14129", 36, "hit", 48, 450), ("14130", 70, "hit", 52, 450), ("14442", 73, "hit", 65, 450), ("14889", 121, "hit", 80, 450),
            };
            foreach (var w in want)
            {
                var t = VanSuc.TrigOf(w.id); Assert.IsNotNull(t, w.id);
                Assert.AreEqual(w.st, t.State, w.id); Assert.AreEqual(w.on, t.On, w.id); Assert.AreEqual(w.v, t.V, w.id); Assert.AreEqual(w.on == "hit", t.Atk, w.id);
                Assert.AreEqual(20, t.Prob, w.id); Assert.AreEqual(0.2, t.Chance, 1e-12); Assert.AreEqual(5, t.Dur, 1e-12, "90 khung"); Assert.AreEqual(w.cd / 18, t.CdS, 1e-12);
            }
            CollectionAssert.AreEqual(new[] { "14127", "14128", "14441", "14888" }, VanSuc.LineAt(2, 23).Attr);
            CollectionAssert.AreEqual(new[] { "14129", "14130", "14442", "14889" }, VanSuc.LineAt(2, 24).Attr);
            // Hai dòng có tác dụng ở cấp món 1–4 nên rút được, chọn được ở khắc bản áo
            for (int tier = 1; tier <= 4; tier++) { Assert.IsTrue(VanSuc.Live(VanSuc.LineAt(2, 23), tier)); Assert.IsTrue(VanSuc.Live(VanSuc.LineAt(2, 24), tier)); }
            CollectionAssert.IsSubsetOf(new[] { 23, 24 }, VanSuc.PlateChoices(VanSuc.PlateOf("kb_hm4_ao"), 2).Select(l => l.No));
            // Hai dòng kèm độc sát, cổ độc vẫn chưa có tác dụng (vô cụ, phá địch có từ khi game có điểm Phá Địch, Vô Cụ)
            foreach (var no in new[] { 15, 16 }) Assert.IsFalse(VanSuc.Live(VanSuc.LineAt(2, no), 1), "dòng 2." + no);
        }

        [Test]
        public void DongKhongCongVaoChiSoChiHienChu()
        {
            var g = NewGame(); var it = Wear(g, "113_16", 23, 1);
            var tr = it.Affix.Where(a => a.K == VanSuc.TRIG_KEY).ToList();
            Assert.AreEqual(1, tr.Count); Assert.AreEqual("14128", tr[0].J); Assert.AreEqual(39, tr[0].V, "trị theo dòng trạng thái, không theo cấp dòng");
            // CalcStats bỏ qua khóa kích hoạt: chỉ số như món không có dòng đó
            var st = Chars.CalcStats(g.C);
            var keep = it.Affix; it.Affix = keep.Where(a => a.K != VanSuc.TRIG_KEY).ToList();
            var st0 = Chars.CalcStats(g.C); it.Affix = keep;
            CollectionAssert.AreEqual(st0.EleDef, st.EleDef); CollectionAssert.AreEqual(st0.EleAtk, st.EleAtk); Assert.AreEqual(st0.HpMax, st.HpMax);
            var lines = VanSuc.LineTexts(it.Affix);
            CollectionAssert.Contains(lines, "Bị đánh trúng có 20% tăng thủ ngũ hành +39 trong 5 giây, giãn cách 20 giây");
            Assert.IsFalse(lines.Any(l => l.Contains(VanSuc.TRIG_KEY)), "không lộ khóa");
            var hit = VanSuc.MakeWith(VanSuc.Piece("113_26"), 3, -1, 1, 24, 1);
            CollectionAssert.Contains(VanSuc.LineTexts(hit.Affix), "Đánh trúng có 20% tăng công ngũ hành +80 trong 5 giây, giãn cách 25 giây");
            // Nâng phẩm chất giữ dòng kích hoạt (tính lại từ mã dòng)
            Assert.IsTrue(VanSuc.Effects("14889", 7).Any(a => a.K == VanSuc.TRIG_KEY && a.V == 80));
        }

        [Test]
        public void DanhTrungTangCongNguHanhCoGianCach()
        {
            var g = NewGame(); var c = g.C; Wear(g, "113_26", 24); var m = Mob(g);
            double[] baseAtk = (double[])g.Player.St.EleAtk.Clone();
            CollectionAssert.AreEqual(baseAtk, EleAtk(g), "chưa kích thì không cộng");
            double first = double.NaN; int fires = 0; double lastFire = -1e9;
            for (int i = 0; i < 4000; i++)
            {
                c.Clock += 0.5; m.Hp = 1e12; g.Player.Hp = g.Player.St.HpMax;
                bool had = g.Player.Buffs.Exists(b => b.Id == "vs:121" && b.T > 0);
                Hit(g, g.Player, m);
                var bf = g.Player.Buffs.Find(b => b.Id == "vs:121");
                if (bf != null && bf.T == 5 && !had)
                {
                    fires++; if (double.IsNaN(first)) first = c.Clock;
                    Assert.GreaterOrEqual(c.Clock - lastFire, 25 - 1e-9, "giãn cách 25 giây"); lastFire = c.Clock;
                    StringAssert.Contains("công ngũ hành +80", bf.Name);
                    var atk = EleAtk(g); for (int k = 0; k < 5; k++) Assert.AreEqual(baseAtk[k] + 80, atk[k], 1e-9);
                }
                // Tăng sức hết hay mất khỏi người thì thôi cộng (thời gian tăng sức chỉ giảm khi Tick, test gỡ tay)
                if (bf != null && c.Clock - lastFire >= 5) g.Player.Buffs.Remove(bf);
            }
            Assert.Greater(fires, 10, "20% mỗi đòn trúng, mỗi lần kích xong chờ 25 giây");
            Assert.IsFalse(g.Player.Buffs.Exists(b => b.Id == "vs:35"), "đánh trúng không kích dòng bị đánh");
            g.Player.Buffs.RemoveAll(b => b.Id.StartsWith("vs:")); CollectionAssert.AreEqual(baseAtk, EleAtk(g));
        }

        [Test]
        public void BiDanhTrungTangThuNguHanh()
        {
            var g = NewGame(); var c = g.C; Wear(g, "113_11", 23); var m = Mob(g);
            double[] baseDef = (double[])g.Player.St.EleDef.Clone(); bool fired = false;
            for (int i = 0; i < 400 && !fired; i++)
            {
                c.Clock += 1; m.Hp = 1e12; g.Player.Hp = g.Player.St.HpMax;
                Hit(g, m, g.Player);
                fired = g.Player.Buffs.Exists(b => b.Id == "vs:35");
            }
            Assert.IsTrue(fired, "bị quái đánh trúng kích dòng 2.23");
            var def = EleDef(g); for (int k = 0; k < 5; k++) Assert.AreEqual(baseDef[k] + 36, def[k], 1e-9);
            CollectionAssert.AreEqual(g.Player.St.EleAtk, EleAtk(g), "dòng bị đánh không cộng công");
            // Tháo áo thì trạng thái thôi tác dụng ngay
            g.Unequip(VanSuc.AO); CollectionAssert.AreEqual(g.Player.St.EleDef, EleDef(g));
        }

        [Test]
        public void RngRiengKhongLechChuoiChienDau()
        {
            // Hai ván cùng hạt giống, cùng chuỗi đòn: một ván áo có dòng 2.24, ván kia dòng 2.6 (thủ Kim, không kích hoạt). RNG chiến đấu đi đúng
            // như nhau, vì dòng kích hoạt gieo bằng RNG riêng
            double After(int no)
            {
                var g = NewGame(5); var c = g.C; Wear(g, "113_26", no); var m = Mob(g);
                for (int i = 0; i < 300; i++) { c.Clock += 0.5; m.Hp = 1e12; g.Player.Hp = g.Player.St.HpMax; Hit(g, g.Player, m); Hit(g, m, g.Player); }
                return g.Rng.Next();
            }
            Assert.AreEqual(After(6), After(24));
        }
    }
}
