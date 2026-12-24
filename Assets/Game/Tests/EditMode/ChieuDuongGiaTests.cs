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
            Assert.AreEqual(1.875, sd.Radius, 0.01, "bán kính gấp 1,5 của 1,25 ô (chủ dự án 23/12/2026 lần hai)"); Assert.AreEqual(2, sd.Push.Value, 1e-9);
            Assert.AreEqual(2.53 * 2.5, Skills.SKILL["jx730"].Radius, 0.01, "Ngự Mã Thuật phạm vi gấp 2,5");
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
            // Tầm 5 ô (300 điểm JX2; đề xuất chủ dự án duyệt 24/12/2026, thay bản 4 ô chốt 23/12)
            var sd = Skills.SKILL["jx722"]; Assert.AreEqual(5, sd.Range, 1e-9);
            var g = Test(); var p = g.Player; double a = Open(g, 6, 0); var ms = Place(g, a, 4.4);
            double hp0 = ms[0].Hp;
            // Nhắm điểm trống phía sau lưng: vẫn tự nhắm con trong tầm 5 ô
            Assert.AreEqual("ok", g.CastAt("jx722", p.X - Math.Cos(a) * 2, p.Y - Math.Sin(a) * 2));
            Run(g, sd.Cast + 0.2);
            Assert.Less(ms[0].Hp, hp0, "phải tự nhắm kẻ địch gần nhất trong tầm");
            // Ngoài tầm 5 ô thì không tự nhắm, đánh hụt theo hướng nhắm
            g = Test(); p = g.Player; a = Open(g, 7, 0); ms = Place(g, a, 6.2); hp0 = ms[0].Hp;
            Assert.AreEqual("ok", g.CastAt("jx722", p.X - Math.Cos(a) * 2, p.Y - Math.Sin(a) * 2));
            Run(g, sd.Cast + 0.2);
            Assert.AreEqual(hp0, ms[0].Hp, "ngoài tầm 5 ô không trúng");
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
            // JX2: lực đánh và đòn xung kích kế tiếp tăng; né là phần bù cũ, JX2 không có (bỏ ở vòng 4 lô 14)
            Assert.Greater(b.AtkP ?? 0, 0); Assert.Greater(b.ChargeP ?? 0, 0); Assert.IsNull(b.Dodge);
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
            var st = p.Buffs.Find(b => b.Id == "jx731"); Assert.IsNotNull(st); Assert.AreEqual(0.25, st.Speed ?? 0, 1e-9, "bão kích chạy nhanh thêm 25% ở cấp cao nhất");
            Assert.AreEqual(0.05, Skills.At(sd, 1).Buff.Speed ?? 0, 1e-9, "cấp 1 chỉ thêm 5%");
            Assert.AreEqual(hp1, ms[1].Hp, "con ở xa chưa bị đánh trong lúc bão kích");
            // Trong lúc bão kích không tung được chiêu nào khác (SkillDef.Hold)
            Assert.IsTrue(g.Holding); Assert.AreEqual("busy", g.CanCast("jx722")); Assert.AreEqual("busy", g.CanCast(g.BasicId));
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
