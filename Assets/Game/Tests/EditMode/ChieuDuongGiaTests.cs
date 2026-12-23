// Chỉnh chiêu Dương Gia Thương Kỵ theo chủ dự án 23/12/2026: Thiên Hành Thương (vòng 2,5 ô quanh người, nhát cuối đẩy 2 ô), Phá Phong
// Thương (tầm 4 ô, tự nhắm), Xảo Chiến Quyết (giật lùi 3 ô), Bích Nguyệt Phi Tinh Thương (bão kích 3 giây rồi ném thương). Dữ liệu ở
// Tools/Jx2Gen/ovr_duonggia_conlon.py, lõi ở Sim/Game.Combat.cs (SingleAim, Hop, ThrowEnd)
using System;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class ChieuDuongGiaTests
    {
        const double DT = 0.05;
        static Game Test()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
            g.StartTest("duonggia", "jx17"); g.Events.Clear(); return g;
        }
        static double Dist(double ax, double ay, double bx, double by) => Math.Sqrt((ax - bx) * (ax - bx) + (ay - by) * (ay - by));
        static bool Free(Game g, double x, double y) { int n = (int)g.Map.N, i = (int)Math.Floor(x), j = (int)Math.Floor(y); return i >= 0 && j >= 0 && i < n && j < n && g.Map.Block[j * n + i] == 0; }
        /// <summary>Hướng thông thoáng quanh người chơi: đi được len ô theo hướng a và back ô theo hướng ngược lại</summary>
        static double Open(Game g, double len, double back)
        {
            var p = g.Player;
            for (int k = 0; k < 16; k++)
            {
                double a = k * Math.PI / 8; bool ok = true;
                for (double s = 0; s <= len && ok; s += 0.25) ok = Free(g, p.X + Math.Cos(a) * s, p.Y + Math.Sin(a) * s);
                for (double s = 0; s <= back && ok; s += 0.25) ok = Free(g, p.X - Math.Cos(a) * s, p.Y - Math.Sin(a) * s);
                if (ok) return a;
            }
            Assert.Fail("không có hướng thông thoáng"); return 0;
        }
        /// <summary>Giữ count hình nhân, đặt con thứ i cách người chơi ds[i] ô theo hướng a</summary>
        static Actor[] Place(Game g, double a, params double[] ds)
        {
            var p = g.Player; var keep = g.Mobs.FindAll(m => m.Def.Id == "honhan"); Assert.GreaterOrEqual(keep.Count, ds.Length);
            keep = keep.GetRange(0, ds.Length); g.Mobs.RemoveAll(m => !keep.Contains(m));
            for (int i = 0; i < ds.Length; i++) { keep[i].X = p.X + Math.Cos(a) * ds[i]; keep[i].Y = p.Y + Math.Sin(a) * ds[i]; keep[i].Path.Clear(); }
            return keep.ToArray();
        }
        static void Run(Game g, double sec) { for (int i = 0; i < sec / DT; i++) { g.Tick(DT); g.Events.Clear(); } }

        [Test]
        public void ThienHanhVongQuanhNguoiDayLuiHaiO()
        {
            var sd = Skills.SKILL["jx727"];
            Assert.AreEqual(1.25, sd.Radius, 1e-9, "đường kính 2,5 ô"); Assert.AreEqual(2, sd.Push.Value, 1e-9);
            Assert.AreEqual(5, sd.Beats.Length, "đòn 1 bốn nhát, đòn 2 một nhát");
            var g = Test(); var p = g.Player; double a = Open(g, 6, 0); var ms = Place(g, a, 0.8, 3.2);
            double near0 = ms[0].Hp, far0 = ms[1].Hp, x0 = ms[0].X, y0 = ms[0].Y;
            Assert.AreEqual("ok", g.Cast("jx727"));
            Run(g, sd.Cast * 0.5);
            Assert.Less(ms[0].Hp, near0, "con trong vòng phải trúng các nhát đầu");
            Assert.AreEqual(Dist(x0, y0, ms[0].X, ms[0].Y), 0, 0.05, "các nhát đầu chưa đẩy");
            Run(g, sd.Cast);
            Assert.AreEqual(far0, ms[1].Hp, "con ngoài vòng 1,25 ô không trúng");
            Assert.AreEqual(2, Dist(x0, y0, ms[0].X, ms[0].Y), 0.3, "nhát cuối đẩy lùi 2 ô");
        }

        [Test]
        public void PhaPhongTamBonOTuNham()
        {
            var sd = Skills.SKILL["jx722"]; Assert.AreEqual(4, sd.Range, 1e-9);
            var g = Test(); var p = g.Player; double a = Open(g, 5, 0); var ms = Place(g, a, 3.4);
            double hp0 = ms[0].Hp;
            // Nhắm điểm trống phía sau lưng: vẫn tự nhắm con trong tầm 4 ô
            Assert.AreEqual("ok", g.CastAt("jx722", p.X - Math.Cos(a) * 2, p.Y - Math.Sin(a) * 2));
            Run(g, sd.Cast + 0.2);
            Assert.Less(ms[0].Hp, hp0, "phải tự nhắm kẻ địch gần nhất trong tầm");
            // Ngoài tầm 4 ô thì không tự nhắm, đánh hụt theo hướng nhắm
            g = Test(); p = g.Player; a = Open(g, 6, 0); ms = Place(g, a, 5.2); hp0 = ms[0].Hp;
            Assert.AreEqual("ok", g.CastAt("jx722", p.X - Math.Cos(a) * 2, p.Y - Math.Sin(a) * 2));
            Run(g, sd.Cast + 0.2);
            Assert.AreEqual(hp0, ms[0].Hp, "ngoài tầm 4 ô không trúng");
        }

        [Test]
        public void XaoChienGiatLuiBaO()
        {
            var sd = Skills.SKILL["jx726"]; Assert.AreEqual(3, sd.Hop);
            var g = Test(); var p = g.Player; double a = Open(g, 1, 4); Place(g, a, 1.2);
            p.Dir = a; double x0 = p.X, y0 = p.Y;
            Assert.AreEqual("ok", g.Cast("jx726"));
            Run(g, sd.Cast + 0.1);
            Assert.AreEqual(3, Dist(x0, y0, p.X, p.Y), 0.15, "lùi 3 ô");
            Assert.Less((p.X - x0) * Math.Cos(a) + (p.Y - y0) * Math.Sin(a), -2.5, "lùi về phía sau lưng");
            Assert.AreEqual(a, p.Dir, 1e-9, "vẫn quay mặt về phía trước");
            var b = p.Buffs.Find(x => x.Id == "jx726"); Assert.IsNotNull(b);
            Assert.Greater(b.AtkP ?? 0, 0); Assert.Greater(b.Dodge ?? 0, 0);
        }

        [Test]
        public void BichNguyetBaoKichRoiNemThuong()
        {
            var sd = Skills.SKILL["jx731"];
            Assert.AreEqual("nova", sd.Kind); Assert.AreEqual(3, sd.Ticks); Assert.AreEqual(1, sd.Every); Assert.IsNotNull(sd.Throw); Assert.IsFalse(sd.Rush);
            var g = Test(); var p = g.Player; double a = Open(g, 7, 0); var ms = Place(g, a, 0.8, 5);
            double hp1 = ms[1].Hp;
            Assert.AreEqual("ok", g.Cast("jx731"));
            Run(g, 1);
            var st = p.Buffs.Find(b => b.Id == "jx731"); Assert.IsNotNull(st); Assert.AreEqual(1.2, st.Speed ?? 0, 1e-9, "bão kích chạy nhanh gấp 2,2");
            Assert.AreEqual(hp1, ms[1].Hp, "con ở xa chưa bị đánh trong lúc bão kích");
            // Hết 3 giây bão kích thì ném thương vào kẻ địch gần nhất trong tầm (con gần đã ăn đủ nhịp)
            ms[0].Hp = 0;
            bool thrown = false;
            for (int i = 0; i < 100 && !thrown; i++) { g.Tick(DT); g.Events.Clear(); thrown = g.Projs.Exists(q => q.Skill?.Id == "jx731"); }
            Assert.IsTrue(thrown, "hết bão kích phải ném thương");
            Run(g, 1.5);
            Assert.Less(ms[1].Hp, hp1, "thương ném trúng kẻ địch gần nhất");
        }
    }
}
