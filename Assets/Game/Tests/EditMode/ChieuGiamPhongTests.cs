// Chiêu giảm phòng, bỏ qua phòng, bỏ qua né theo đúng đường của engine như dòng đồ (docs/thiet-ke/co-che-lech-29-12.md vòng V2, chủ dự án
// giao 29/12/2026): tâm pháp Hiệp Ảnh Bộ bỏ qua né tránh (ignDodge), giảm phòng thủ trang bị đúng loại (PdefP, MdefP), giảm tỉ lệ phòng đúng
// loại (PdefR, MdefR), giảm điểm phòng (Pdef, Mdef), tăng tỉ lệ phòng của tăng sức, Hồi Phong Kiếm Canh tầng 2, 3 bỏ qua phòng ngự, Long Trảo
// Thủ bỏ qua phần điểm phòng (PtPen).
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class ChieuGiamPhongTests
    {
        static readonly MethodInfo HIT = typeof(Game).GetMethod("Hit", BindingFlags.NonPublic | BindingFlags.Instance);
        static readonly MethodInfo UP_DEBUFF = typeof(Game).GetMethod("UpDebuff", BindingFlags.NonPublic | BindingFlags.Static);

        /// <summary>Chỉ số khi mang cuốn n với số thành thanh (n = 0: không mang)</summary>
        static Stats With(Game g, int n, int thanh)
        {
            g.BookOff();
            if (n > 0) { var b = g.GainBook(n); Assert.IsTrue(g.BookEquip(b.Id), g.BookWhy(b)); b.Thanh = thanh; }
            g.Refresh(); return Chars.CalcStats(g.C);
        }

        [Test]
        public void HiepAnhBoBoQuaNeTranh()
        {
            // Tâm pháp 1905, 1906, 30266: state_ignore_dodge 1% → 10% theo cấp là xác suất bỏ qua toàn bộ né tránh (engine IgnourAllDodge), không
            // còn quy ra chính xác phần trăm
            foreach (var id in new[] { "jx1905", "jx1906", "jx30266" })
            {
                var s = Skills.SKILL[id];
                Assert.IsFalse(s.Passive.Has("accP"), id + " không còn chính xác phần trăm");
                Assert.AreEqual(0.01, Skills.At(s, 1).Passive["ignDodge"], 1e-9, id + " cấp 1");
                Assert.AreEqual(0.1, Skills.At(s, 10).Passive["ignDodge"], 1e-9, id + " cấp 10");
            }
            if (!Jx2Books.LoadDefault()) Assert.Ignore("chưa có Jx2Data/books.tsv, jue.tsv (chạy Tools/Jx2Gen/gen_books.py)");
            // [Siêu] tâm pháp Mê Tung chép Passive của Bí Điển nên cũng bỏ qua né
            Assert.AreEqual(0.1, Skills.At(Skills.SKILL["jx39221"], 10).Passive["ignDodge"], 1e-9);
            // Mang Mê Tung Hiệp Ảnh Lục (230): 10 thành là tâm pháp cấp 10, Stats.IgnDodge +0,10; 1 thành +0,01; chính xác không đổi
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Sect = "duongmon"; c.Branch = "jx31"; c.Lvl = 99;
            var g = new Game(c, 5); g.Events.Clear();
            var s0 = With(g, 0, 0); var s10 = With(g, 230, 10); var s1 = With(g, 230, 1);
            Assert.AreEqual(0.1, s10.IgnDodge - s0.IgnDodge, 1e-9, "cấp 10");
            Assert.AreEqual(0.01, s1.IgnDodge - s0.IgnDodge, 1e-9, "cấp 1");
            Assert.AreEqual(s0.AccR, s10.AccR, 1e-9, "chính xác không đổi");
        }

        [Test]
        public void GiamPhongDungLopDungLoai()
        {
            // state_*_parmor_per_dec: phần trăm điểm phòng đúng loại. Lưu Tinh Cản Nguyệt (ngoại) chỉ PdefP, Thí Cảnh Trảo tầng 2 (nội) chỉ MdefP
            var lt = Skills.SKILL["jx1881"].Debuff; Assert.AreEqual(-0.2, lt.PdefP.Value, 1e-9); Assert.IsNull(lt.MdefP); Assert.IsNull(lt.DefP);
            var tc = Skills.SKILL["jx1140"].Ups[0].Debuff; Assert.AreEqual(-0.15, tc.MdefP.Value, 1e-9); Assert.IsNull(tc.PdefP); Assert.IsNull(tc.DefP);
            // Bạo Sát Kình cả hai loại 6% → 30% (nội suy theo cấp của lõi, không có bảng từng cấp) và tự giảm 5% → 23%
            var bs = Skills.SKILL["jx1065"];
            Assert.AreEqual(-0.06, Skills.At(bs, 1).Debuff.PdefP.Value, 1e-9); Assert.AreEqual(-0.3, Skills.At(bs, 7).Debuff.MdefP.Value, 1e-9);
            Assert.AreEqual(-0.23, Skills.At(bs, 7).Buff.PdefP.Value, 1e-9); Assert.AreEqual(-0.23, Skills.At(bs, 7).Buff.MdefP.Value, 1e-9);
            // state_*_parmor_poi_dec: tỉ lệ phòng đúng loại. Huyền Thủy Trận 4% → 16%, Phá Phong Thương tầng 2 15%, Ngũ Nhạc Quyền tầng 2 (ngoại) 5%
            var ht = Skills.SKILL["jx1087"];
            Assert.AreEqual(-0.04, Skills.At(ht, 1).Debuff.PdefR.Value, 1e-9); Assert.AreEqual(-0.16, Skills.At(ht, 7).Debuff.MdefR.Value, 1e-9); Assert.IsNull(ht.Debuff.DefP);
            var pp = Skills.SKILL["jx722"].Ups[0].Debuff; Assert.AreEqual(-0.15, pp.PdefR.Value, 1e-9); Assert.AreEqual(-0.15, pp.MdefR.Value, 1e-9);
            var nn = Skills.SKILL["jx428"].Ups[0].Debuff; Assert.AreEqual(-0.05, nn.PdefR.Value, 1e-9); Assert.IsNull(nn.MdefR); Assert.IsNull(nn.DefP);
            // Độ Nguyên Quyết tự giảm tỉ lệ phòng 100% như Tu La Công
            Assert.AreEqual(-1, Skills.SKILL["jx79"].Buff.PdefR.Value, 1e-9);
            // điểm phòng theo trị của chiêu: Kim Tỏa Trận 60 → 360 điểm, Tàn Vân Kiếm Canh tầng 2 100 điểm, Thu Nguyệt Phú tầng 2 thêm 100 điểm
            var kt = Skills.SKILL["jx1085"];
            Assert.AreEqual(-60, Skills.At(kt, 1).Debuff.Pdef.Value, 1e-9); Assert.AreEqual(-360, Skills.At(kt, 7).Debuff.Mdef.Value, 1e-9); Assert.IsNull(kt.Debuff.DefP);
            var tv = Skills.SKILL["jx1886"].Ups[0].Debuff; Assert.AreEqual(-100, tv.Pdef.Value, 1e-9); Assert.AreEqual(-100, tv.Mdef.Value, 1e-9);
            var tn = Skills.SKILL["jx1171"].Ups[0].Debuff; Assert.AreEqual(-100, tn.Pdef.Value, 1e-9); Assert.AreEqual(-0.15, tn.PdefP.Value, 1e-9);
            // Tầng chép điểm phòng và phần trăm điểm ngoại phòng vào hiệu ứng gốc
            var r = (Buff)UP_DEBUFF.Invoke(null, new object[] { Skills.At(Skills.SKILL["jx1171"], 7).Debuff, tn });
            Assert.AreEqual(-100, r.Pdef.Value, 1e-9); Assert.AreEqual(-100, r.Mdef.Value, 1e-9); Assert.AreEqual(-0.15, r.PdefP.Value, 1e-9);
            // Chữ trên bảng Võ công
            var txt = string.Join(" ", SkillText.DebuffLines(lt));
            StringAssert.Contains("phòng thủ ngoại công đối phương", txt);
        }

        [Test]
        public void TangSucTangTiLePhong()
        {
            // state_*_parmor_poi_add của tăng sức là tỉ lệ phòng đúng loại: Vô Trần Thần Công ngoại 15% → 60%, Như ý Tỏa Nguyên Công 1% → 5% cả hai
            var vt = Skills.SKILL["jx403"];
            Assert.AreEqual(0.15, Skills.At(vt, 1).Buff.PdefR.Value, 1e-9); Assert.AreEqual(0.6, Skills.At(vt, 10).Buff.PdefR.Value, 1e-9);
            Assert.IsNull(vt.Buff.MdefR); Assert.IsNull(vt.Buff.DefP);
            var ny = Skills.SKILL["jx405"];
            Assert.AreEqual(0.01, Skills.At(ny, 1).Buff.PdefR.Value, 1e-9); Assert.AreEqual(0.05, Skills.At(ny, 10).Buff.MdefR.Value, 1e-9);
            Assert.AreEqual(0.02, Skills.At(ny, 4).Buff.PdefR.Value, 1e-9, "mốc gãy của JX2 qua bảng từng cấp");
        }

        [Test]
        public void HoiPhongKiemCanhTangBoQuaPhongNgu()
        {
            // Tầng 2, 3 (chiêu con 1854, 1855): người tung bỏ qua phòng ngự 10%, 20% trong 7 giây (script server)
            var sd = Skills.SKILL["jx1893"];
            Assert.AreEqual(0.1, sd.Ups[0].Buff.Pen.Value, 1e-9); Assert.AreEqual(7, sd.Ups[0].Buff.Dur, 1e-9);
            Assert.AreEqual(0.2, sd.Ups[1].Buff.Pen.Value, 1e-9); Assert.AreEqual(7, sd.Ups[1].Buff.Dur, 1e-9);
            // Lên tầng 2 thì người tung có tăng sức Pen 0,1
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5); g.StartTest("conlon", "jx32"); g.Events.Clear();
            var p = g.Player; var t = g.Mobs.Find(m => m.Def.Id == "honhan"); g.Mobs.RemoveAll(m => m != t);
            t.St.DodgeR = 0; t.X = p.X + 3; t.Y = p.Y; t.Path.Clear(); p.Dir = 0;
            p.St.Tier2 = 1; p.St.Tier3 = 0; Assert.AreEqual("ok", g.Cast("jx1893", t));
            for (int i = 0; i < 40; i++) { g.Tick(0.05); g.Events.Clear(); }
            var b = p.Buffs.Find(x => x.Id == "jx1893"); Assert.IsNotNull(b, "lên tầng thì có tăng sức bỏ qua phòng ngự");
            Assert.AreEqual(0.1, b.Pen.Value, 1e-9); Assert.IsTrue(b.Good);
        }

        /// <summary>
        /// Người chơi (Thiếu Lâm Võ Tông, thử võ công) đánh n đòn vào hình nhân có điểm phòng pts, tỉ lệ phòng rate; buff b gắn lên người chơi,
        /// hiệu ứng xấu deb gắn lên hình nhân
        /// </summary>
        static List<double> Danh(double pts, double rate, Buff b, int n, Buff deb = null)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
            g.StartTest("thieulam", "votong"); g.Events.Clear();
            var p = g.Player; var m = g.Mobs.Where(x => x.Kind == "mob" && x.Hp > 0).OrderBy(x => (x.X - p.X) * (x.X - p.X) + (x.Y - p.Y) * (x.Y - p.Y)).First();
            m.St.DodgeR = 0; m.St.PdefP = rate; m.St.MdefP = rate; m.St.Pdef = pts; m.St.Mdef = pts; m.St.HalfDmg = 0; m.St.IgnIgnDef = 0;
            m.St.HpMax = 1e12; m.Hp = 1e12; m.Lvl = p.Lvl; p.St.Pen = 0; p.St.Crit = 0;
            if (b != null) p.Buffs.Add(b);
            if (deb != null) m.Buffs.Add(deb);
            var r = new List<double>();
            for (int i = 0; i < n; i++) { double h0 = m.Hp; HIT.Invoke(g, new object[] { p, m, 1.0, null }); r.Add(h0 - m.Hp); g.Events.Clear(); }
            return r;
        }

        [Test]
        public void LongTraoThuBoQuaPhanDiemPhong()
        {
            // state_ignore_point_defence_per 45% → 75%: Buff.PtPen, không còn Pen (xác suất bỏ qua hết phòng)
            var lt = Skills.SKILL["jx43"];
            Assert.AreEqual(0.45, Skills.At(lt, 1).Buff.PtPen.Value, 1e-9); Assert.AreEqual(0.75, Skills.At(lt, 7).Buff.PtPen.Value, 1e-9);
            Assert.IsNull(lt.Buff.Pen);
            Buff Lt() => new Buff { Id = "jx43", Name = "Long Trảo Thủ", T = 1e9, Dur = 1e9, Good = true, PtPen = 0.75 };
            // Mỗi đòn chắc chắn bớt 75% điểm phòng: cùng hạt giống thì từng đòn hơn đúng 0,75 × điểm phòng (sai số làm tròn)
            double full = Danh(0, 0, null, 50).Average(), pts = System.Math.Floor(full * 0.4);
            var d0 = Danh(pts, 0, null, 100); var d1 = Danh(pts, 0, Lt(), 100);
            for (int i = 0; i < d0.Count; i++) Assert.AreEqual(0.75 * pts, d1[i] - d0[i], 1.01, "đòn " + i);
            // Không đụng tỉ lệ phòng: chỉ có tỉ lệ phòng thì sát thương như không có tăng sức
            CollectionAssert.AreEqual(Danh(0, 0.5, null, 60), Danh(0, 0.5, Lt(), 60));
            StringAssert.Contains("điểm phòng thủ đối phương", string.Join(" ", SkillText.BuffLines(Skills.At(lt, 7).Buff)));
        }

        [Test]
        public void DiemPhongBiTruQuaMucKhongCongSatThuong()
        {
            // Vòng V6: engine kẹp điểm phòng hiệu lực ở 0 (SO2GameSvrD), nên trừ quá mức chỉ đưa phòng về 0. Kim Tỏa Trận −360 điểm lên mục tiêu
            // 0 điểm, lên mục tiêu 100 điểm, điểm gốc âm, phòng thủ chung DefP −150% đều đánh đúng như mục tiêu 0 phòng
            Buff Kt() => new Buff { Id = "jx1085", Name = "Kim Tỏa Trận", T = 1e9, Dur = 1e9, Pdef = -360, Mdef = -360 };
            var zero = Danh(0, 0, null, 60);
            CollectionAssert.AreEqual(zero, Danh(0, 0, null, 60, Kt()), "mục tiêu 0 điểm");
            CollectionAssert.AreEqual(zero, Danh(100, 0, null, 60, Kt()), "mục tiêu 100 điểm");
            CollectionAssert.AreEqual(zero, Danh(-500, 0, null, 60), "điểm gốc âm");
            CollectionAssert.AreEqual(zero, Danh(100, 0, null, 60, new Buff { Id = "dp", Name = "Giảm phòng", T = 1e9, Dur = 1e9, DefP = -1.5 }), "phòng thủ chung âm");
            // Trừ chưa hết điểm thì vẫn trừ như cũ: mục tiêu còn điểm sau khi bị trừ thì mỗi đòn mạnh hơn đúng phần bị trừ (sai số làm tròn)
            double pts = System.Math.Floor(zero.Average() * 0.4), cut = System.Math.Floor(zero.Average() * 0.3);
            var d0 = Danh(pts, 0, null, 60); var d1 = Danh(pts, 0, null, 60, new Buff { Id = "jx1085", Name = "Kim Tỏa Trận", T = 1e9, Dur = 1e9, Pdef = -cut, Mdef = -cut });
            for (int i = 0; i < d0.Count; i++) Assert.AreEqual(cut, d1[i] - d0[i], 1.01, "đòn " + i);
            // Bảng Nhân vật (StNow) hiện điểm phòng 0, không âm
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5); g.Events.Clear();
            var p = g.Player; p.St.Pdef = 100; p.St.Mdef = 50; p.Buffs.Add(Kt());
            var s = g.StNow(p); Assert.AreEqual(0, s.Pdef, 1e-9); Assert.AreEqual(0, s.Mdef, 1e-9);
        }

        static readonly MethodInfo FOE = typeof(Game).GetMethod("FoeResolve", BindingFlags.NonPublic | BindingFlags.Instance);
        static readonly MethodInfo UP_DEF = typeof(Game).GetMethod("UpDef", BindingFlags.NonPublic | BindingFlags.Static);

        [Test]
        public void DauThuLoiDaiHoiPhongKiemCanhTangBoQuaPhongNgu()
        {
            // Vòng V6: đối thủ PK, đấu thủ lôi đài phát chiêu qua FoeResolve cũng nhận tăng sức kèm chiêu đánh như người chơi. Hồi Phong Kiếm
            // Canh lên tầng 2 (FoeRoll, UpDef gắn SkillUp.Buff) thì người tung có tăng sức bỏ qua phòng ngự 10% trong 7 giây
            var c = Chars.SimChar("Đấu sĩ", BotConfig.DefaultBot(), "tho"); c.Lvl = 30; c.Fame = 300; c.Side = Points.SIDE_TONG;
            var g = new Game(c, 11); g.Refresh(); Assert.IsTrue(g.StartDuel(1), g.DuelWhy()); g.Events.Clear();
            var m = g.Mobs.Find(x => x.Id == g.Duel.MobId); var p = g.Player; Assert.IsNotNull(m);
            var sk = Skills.SKILL["jx1893"];
            // Tầng 1 không có tăng sức kèm
            FOE.Invoke(g, new object[] { m, sk, p.X, p.Y, true, null }); g.Events.Clear();
            Assert.IsNull(m.Buffs.Find(x => x.Id == "jx1893"), "tầng 1 không có tăng sức");
            var u = (SkillDef)UP_DEF.Invoke(null, new object[] { sk, sk.Ups[0], false });
            FOE.Invoke(g, new object[] { m, u, p.X, p.Y, true, null }); g.Events.Clear();
            var b = m.Buffs.Find(x => x.Id == "jx1893"); Assert.IsNotNull(b, "lên tầng thì đấu thủ có tăng sức bỏ qua phòng ngự");
            Assert.AreEqual(0.1, b.Pen.Value, 1e-9); Assert.IsTrue(b.Good); Assert.AreEqual(7, b.T.Value, 1e-9);
        }
    }
}
