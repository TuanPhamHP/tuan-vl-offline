// Cài đặt "Tự chọn mục tiêu trong tầm chiêu" (App.AutoAim, chủ dự án chốt 02/01/2027): bật thì Game.AimInRange chọn mục tiêu khóa, con dưới
// con trỏ, hay con gần nhất trong tầm chiêu, không chọn con ngoài tầm (khỏi chạy theo); tắt thì chiêu tung theo hướng qua Game.UseAt, đòn đơn
// không tự bắt con lệch hướng. UseAt xếp hàng khi đang dở đòn để bấm liền tay không mất lệnh
using System;
using System.Reflection;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class TuNhamTests
    {
        const BindingFlags NP = BindingFlags.NonPublic | BindingFlags.Instance;

        /// <summary>Nhân vật mới đứng ở map ngoài thành jx102, dọn hết quái, quay mặt về hướng +x</summary>
        static Game NewGame()
        {
            var c = Chars.NewChar("Thiếu hiệp", new NewLook { Species = "cao" }, BotConfig.DefaultBot(), Economy.SIM_EPOCH);
            var g = new Game(c, 7); g.Enter("jx102"); g.Events.Clear();
            g.Mobs.Clear(); g.Stop(); g.Player.Dir = 0; return g;
        }

        /// <summary>Hình nhân gỗ (đứng yên, không đánh) ở ô trống gần điểm cách người chơi (dx, dy)</summary>
        static Actor Dummy(Game g, double dx, double dy)
        {
            var p = g.Player; var at = PathFind.NearestFree(g.Map, new Pt(p.X + dx, p.Y + dy)) ?? new Pt(p.X + dx, p.Y + dy);
            return (Actor)typeof(Game).GetMethod("MkMob", NP).Invoke(g, new object[] { World.MOBS["honhan"], g.C.Lvl, at.X, at.Y, false, true });
        }

        static void Run(Game g, int ticks) { for (int i = 0; i < ticks; i++) { g.Player.Hp = g.Player.St.HpMax; g.Tick(0.05); g.Events.Clear(); } }

        [Test]
        public void ChonMucTieuTrongTamChieu()
        {
            var g = NewGame(); var sd = g.SkillAt(g.BasicId);
            var far = Dummy(g, 5, 0);
            Assert.IsNull(g.AimInRange(sd), "con ngoài tầm chiêu không được chọn, khỏi chạy theo");
            Assert.AreSame(far, g.AimTarget(), "luật cũ (AimTarget) vẫn lấy con gần nhất trong 9 ô");
            var near = Dummy(g, 1, 0);
            Assert.AreSame(near, g.AimInRange(sd), "con trong tầm chiêu");
            Assert.IsTrue(g.LockOn(far.Id));
            Assert.AreSame(far, g.AimInRange(sd), "mục tiêu khóa được chọn dù ngoài tầm");
            g.LockOff();
            Assert.AreSame(far, g.AimInRange(sd, far.Id), "con dưới con trỏ được chọn");
        }

        [Test]
        public void UseAtXepHangKhiDoDon()
        {
            var g = NewGame(); var p = g.Player; string id = g.BasicId;
            Assert.AreEqual("ok", g.UseAt(id, p.X + 1, p.Y, false)); Assert.AreEqual("cast", p.State);
            Assert.AreEqual("busy", g.CastAt(id, p.X - 1, p.Y), "CastAt thẳng lúc dở đòn thì mất lệnh");
            Assert.AreEqual("ok", g.UseAt(id, p.X - 1, p.Y, false), "UseAt lúc dở đòn thì xếp hàng");
            Assert.Greater(Math.Cos(p.Dir), 0.9, "lệnh xếp hàng chưa tung khi đòn đầu chưa xong");
            bool turned = false;
            for (int i = 0; i < 60 && !turned; i++) { Run(g, 1); turned = Math.Cos(p.Dir) < -0.9; }
            Assert.IsTrue(turned, "hết đòn đầu thì tung lệnh đang chờ, quay về hướng -x");
            // Dừng (đi, bấm Dừng) thì bỏ lệnh đang chờ
            var g2 = NewGame(); var p2 = g2.Player;
            g2.UseAt(id, p2.X + 1, p2.Y, false); g2.UseAt(id, p2.X - 1, p2.Y, false); g2.Stop();
            Run(g2, 60);
            Assert.Greater(Math.Cos(p2.Dir), 0.9, "Stop bỏ lệnh đang chờ");
        }

        [Test]
        public void DonDonTheoHuongKhongBatConLechHuong()
        {
            Game Vd() { var g = NewGame(); Assert.IsTrue(g.TestBoost("vodang", "jx15")); g.Mobs.Clear(); g.Stop(); g.Refresh(); g.Player.Dir = 0; return g; }
            const string TTQ = "jx152";   // Thất Tinh Quyết: đòn đơn tầm 1,6
            Assert.IsTrue(Skills.SKILL[TTQ].Single);
            // Bật tự chọn: tung về phía trước vẫn tự bắt con đứng bên hông trong tầm
            var g = Vd(); var side = Dummy(g, 0, 1.2); var p = g.Player;
            Assert.AreEqual("ok", g.CastAt(TTQ, p.X + 1.6, p.Y, true));
            Assert.Greater(Math.Sin(p.Dir), 0.7, "bật: quay về con bên hông");
            // Tắt tự chọn: không bắt con lệch hướng, giữ hướng tung
            var g2 = Vd(); Dummy(g2, 0, 1.2); var p2 = g2.Player;
            Assert.AreEqual("ok", g2.CastAt(TTQ, p2.X + 1.6, p2.Y, false));
            Assert.Greater(Math.Cos(p2.Dir), 0.99, "tắt: giữ hướng mặt, không quay về con bên hông");
            // Tắt tự chọn mà có con đứng trước mặt thì đánh con đó
            var g3 = Vd(); var front = Dummy(g3, 1.1, 0.2); var p3 = g3.Player;
            double want = Math.Atan2(front.Y - p3.Y, front.X - p3.X);
            Assert.AreEqual("ok", g3.CastAt(TTQ, p3.X + 1.6, p3.Y, false));
            Assert.AreEqual(want, p3.Dir, 1e-6, "tắt: đòn đơn trúng con trước mặt");
        }
    }
}
