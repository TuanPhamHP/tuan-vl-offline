// Phòng thủ khi người đánh người theo engine SO2GameSvrD (docs/thiet-ke/co-che-lech-29-12.md vòng V7, chủ dự án giao 29/12/2026): điểm
// phòng hiệu lực chặn tối đa 85% phần sát thương trước phòng thủ, người đánh cao cấp hơn (từ cấp 80, người bị đánh từ cấp 75) bỏ thêm
// 3 × chênh cấp + 7 phần trăm điểm phòng, tối đa 25%. Chỉ áp khi cả hai bên là người (Game.PvpPerson), quái và thú giữ như cũ.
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
    public class PkPhongThuTests
    {
        static readonly MethodInfo HIT = typeof(Game).GetMethod("Hit", BindingFlags.NonPublic | BindingFlags.Instance);

        /// <summary>
        /// Người chơi (cấp la) đánh n đòn thường vào một mục tiêu kiểu kind (cấp lb) có pts điểm phòng; trả sát thương từng đòn. Mục tiêu là quái
        /// gần nhất đổi kiểu, không có chiến trường, giang hồ, lôi đài nên không nhân hệ số PK, chỉ khác ở phần phòng thủ
        /// </summary>
        static List<double> Danh(double pts, string kind, double la, double lb, int n, Buff b = null)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
            g.StartTest("thieulam", "votong"); g.Events.Clear();
            var p = g.Player; var m = g.Mobs.Where(x => x.Kind == "mob" && x.Hp > 0).OrderBy(x => (x.X - p.X) * (x.X - p.X) + (x.Y - p.Y) * (x.Y - p.Y)).First();
            m.Kind = kind; m.St.DodgeR = 0; m.St.PdefP = 0; m.St.MdefP = 0; m.St.Pdef = pts; m.St.Mdef = pts; m.St.HalfDmg = 0; m.St.IgnIgnDef = 0;
            m.St.PArmor = 0; m.St.MArmor = 0; m.St.Thorns = 0;
            m.St.HpMax = 1e12; m.Hp = 1e12; m.Lvl = lb; p.Lvl = la; p.St.Pen = 0; p.St.Crit = 0;
            if (b != null) p.Buffs.Add(b);
            var r = new List<double>();
            for (int i = 0; i < n; i++) { double h0 = m.Hp; HIT.Invoke(g, new object[] { p, m, 1.0, null }); r.Add(h0 - m.Hp); g.Events.Clear(); }
            return r;
        }

        [Test]
        public void PkPhongThuChanToiDa85PhanTram()
        {
            // Mục tiêu điểm phòng rất lớn: quái chỉ mất 1 mỗi đòn như cũ; người (bot chiến trường, người chơi ảo, đồng đội) vẫn mất 15% phần
            // sát thương trước phòng thủ (sai số làm tròn), vì điểm phòng hiệu lực chặn ở 85%
            var zero = Danh(0, "mob", 60, 60, 60);
            Assert.IsTrue(zero.All(x => x > 100), "đòn đủ lớn để so");
            Assert.IsTrue(Danh(1e7, "mob", 60, 60, 60).All(x => x == 1), "quái giữ chặn ở cả phần sát thương");
            foreach (var kind in new[] { "bf", "pc", "ally" })
            {
                var big = Danh(1e7, kind, 60, 60, 60);
                for (int i = 0; i < zero.Count; i++) Assert.AreEqual(0.15 * zero[i], big[i], 1.01, kind + " đòn " + i);
            }
            // Điểm phòng chưa tới trần thì người cũng trừ như quái
            double pts = System.Math.Floor(zero.Min() * 0.5);
            CollectionAssert.AreEqual(Danh(pts, "mob", 60, 60, 60), Danh(pts, "bf", 60, 60, 60));
            // Thú (pet) không phải người: giữ như quái
            CollectionAssert.AreEqual(Danh(1e7, "mob", 60, 60, 30), Danh(1e7, "pet", 60, 60, 30));
        }

        [Test]
        public void PkChenhCapBoQuaDiemPhong()
        {
            // Hệ số engine: 3 × chênh cấp + 7 phần trăm, tối đa 25%, chỉ khi người đánh cao cấp hơn, từ cấp 80 và người bị đánh từ cấp 75
            Assert.AreEqual(0.10, Jx2Combat.LvlPtPen(81, 80), 1e-9);
            Assert.AreEqual(0.13, Jx2Combat.LvlPtPen(82, 80), 1e-9);
            Assert.AreEqual(0.25, Jx2Combat.LvlPtPen(90, 80), 1e-9);
            Assert.AreEqual(0, Jx2Combat.LvlPtPen(80, 80), 1e-9, "bằng cấp");
            Assert.AreEqual(0, Jx2Combat.LvlPtPen(80, 85), 1e-9, "người đánh thấp cấp hơn");
            Assert.AreEqual(0, Jx2Combat.LvlPtPen(79, 75), 1e-9, "người đánh dưới cấp 80");
            Assert.AreEqual(0, Jx2Combat.LvlPtPen(99, 74), 1e-9, "người bị đánh dưới cấp 75");
            Assert.AreEqual(0.16, Jx2Combat.LvlPtPen(80, 77), 1e-9);
            // Trong đòn: người chơi cấp 90 đánh người cấp 80 có P điểm phòng thì mỗi đòn hơn đúng 0,25 × P so với đánh quái cùng cấp (sai số làm
            // tròn); chênh 2 cấp hơn 0,13 × P; người đánh cấp 79 hay người bị đánh cấp 74 thì như quái
            double pts = System.Math.Floor(Danh(0, "mob", 90, 80, 30).Min() * 0.4);
            void Chenh(double la, double lb, double k)
            {
                var d0 = Danh(pts, "mob", la, lb, 60); var d1 = Danh(pts, "bf", la, lb, 60);
                for (int i = 0; i < d0.Count; i++) Assert.AreEqual(k * pts, d1[i] - d0[i], 1.01, $"cấp {la} đánh {lb}, đòn {i}");
            }
            Chenh(90, 80, 0.25); Chenh(82, 80, 0.13); Chenh(79, 75, 0); Chenh(99, 74, 0);
            // Cộng cùng phần bỏ qua điểm phòng của Long Trảo Thủ như engine: 45% + 25% = 70% điểm phòng
            Buff Lt() => new Buff { Id = "jx43", Name = "Long Trảo Thủ", T = 1e9, Dur = 1e9, Good = true, PtPen = 0.45 };
            var a0 = Danh(pts, "mob", 90, 80, 60); var a1 = Danh(pts, "bf", 90, 80, 60, Lt());
            for (int i = 0; i < a0.Count; i++) Assert.AreEqual(0.7 * pts, a1[i] - a0[i], 1.01, "Long Trảo Thủ đòn " + i);
        }

        /// <summary>Người chơi đánh n đòn thường vào đấu thủ lôi đài (quái kiểu "mob" mang Duel.MobId) có pts điểm phòng</summary>
        static List<double> LoiDai(double pts, int n)
        {
            var c = Chars.SimChar("Đấu sĩ", BotConfig.DefaultBot(), "tho"); c.Lvl = 30; c.Fame = 300; c.Side = Points.SIDE_TONG;
            var g = new Game(c, 11); g.Refresh(); Assert.IsTrue(g.StartDuel(1), g.DuelWhy()); g.Duel.Wait = 0; g.Events.Clear();
            var m = g.Mobs.Find(x => x.Id == g.Duel.MobId); var p = g.Player; Assert.IsNotNull(m);
            m.St.DodgeR = 0; m.St.PdefP = 0; m.St.MdefP = 0; m.St.Pdef = pts; m.St.Mdef = pts; m.St.HalfDmg = 0; m.St.IgnIgnDef = 0;
            m.St.PArmor = 0; m.St.MArmor = 0; m.St.Thorns = 0; m.St.HpMax = 1e12; m.Hp = 1e12; m.Lvl = p.Lvl; p.St.Crit = 0; p.St.Pen = 0;
            var r = new List<double>();
            for (int i = 0; i < n; i++) { double h0 = m.Hp; HIT.Invoke(g, new object[] { p, m, 100.0, null }); r.Add(h0 - m.Hp); g.Events.Clear(); }
            return r;
        }

        [Test]
        public void PkLoiDaiPhongThuChan85()
        {
            // Đường thật: đấu thủ lôi đài có điểm phòng rất lớn vẫn mất 15% phần sát thương trước phòng thủ mỗi đòn (sai số làm tròn). Nhân vật cấp
            // 30 đánh tay không yếu, nên mỗi đòn nhân hệ số 100 cho đủ lớn để so
            var zero = LoiDai(0, 40); var big = LoiDai(1e7, 40);
            Assert.IsTrue(zero.All(x => x > 100), "đòn đủ lớn để so");
            for (int i = 0; i < zero.Count; i++) Assert.AreEqual(0.15 * zero[i], big[i], 1.01, "đòn " + i);
        }
    }
}
