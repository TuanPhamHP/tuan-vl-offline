// Khóa mục tiêu (Sim/Game.Lock.cs; nút Khóa, phím Tab trên HUD; docs/thiet-ke/giao-dien/hud.md mục nút Khóa, chủ dự án chốt 29/12/2026):
// khóa không đi, không đánh; xoay vòng gần tới xa, bỏ khóa khi không còn ai hay bấm lại lúc chỉ còn một con; chiêu cần mục tiêu nhắm mục
// tiêu khóa; auto bám mục tiêu khóa tới khi chết rồi chọn lại như cũ; bỏ khóa khi mục tiêu chết, ra xa quá Game.LOCK_FAR ô hay đổi map
using System;
using System.Reflection;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class KhoaMucTieuTests
    {
        const BindingFlags NP = BindingFlags.NonPublic | BindingFlags.Instance;

        /// <summary>Nhân vật mới (auto chỉ đánh và nhặt như trong game) đứng ở map ngoài thành jx102, dọn hết quái của map</summary>
        static Game NewGame()
        {
            var c = Chars.NewChar("Thiếu hiệp", new NewLook { Species = "cao" }, BotConfig.DefaultBot(), Economy.SIM_EPOCH);
            var g = new Game(c, 7); g.Enter("jx102"); g.Events.Clear();
            Assert.IsFalse(g.Town, "cần map ngoài thành để auto đánh quái");
            g.Mobs.Clear(); g.Stop(); return g;
        }

        /// <summary>Hình nhân gỗ (đứng yên, không đánh) ở ô trống gần điểm cách người chơi (dx, dy)</summary>
        static Actor Dummy(Game g, double dx, double dy)
        {
            var p = g.Player; var at = PathFind.NearestFree(g.Map, new Pt(p.X + dx, p.Y + dy)) ?? new Pt(p.X + dx, p.Y + dy);
            return (Actor)typeof(Game).GetMethod("MkMob", NP).Invoke(g, new object[] { World.MOBS["honhan"], g.C.Lvl, at.X, at.Y, false, true });
        }

        static double D(Game g, Actor m) => Math.Sqrt((m.X - g.Player.X) * (m.X - g.Player.X) + (m.Y - g.Player.Y) * (m.Y - g.Player.Y));
        static void KillMob(Game g, Actor m) => typeof(Game).GetMethod("KillMob", NP).Invoke(g, new object[] { m });
        static void Run(Game g, LacKiem.Bot.Bot b, int ticks)
        {
            for (int i = 0; i < ticks; i++) { g.Player.Hp = g.Player.St.HpMax; g.Tick(0.05); b?.Tick(0.05); if (b != null) foreach (var e in g.Events) b.OnEvent(e); g.Events.Clear(); }
        }

        /// <summary>Hai hình nhân, trả (gần, xa) theo khoảng cách thật sau khi đặt vào ô trống</summary>
        static (Actor near, Actor far) Two(Game g)
        {
            var a = Dummy(g, 1.5, 0.5); var b = Dummy(g, -3.5, 2.5);
            return D(g, a) <= D(g, b) ? (a, b) : (b, a);
        }

        [Test]
        public void KhoaKhongDiKhongDanhVaXoayVong()
        {
            var g = NewGame(); var (a, b) = Two(g); var p = g.Player; double x0 = p.X, y0 = p.Y;
            Assert.AreEqual(a.Id, g.LockNext(), "lần bấm đầu khóa con gần nhất");
            Assert.IsNull(g.Order, "khóa không ra lệnh đánh"); Assert.AreEqual(0, p.Path.Count, "khóa không đi");
            Run(g, null, 40);
            Assert.IsNull(g.Order, "khóa xong không tự đánh"); Assert.AreEqual(x0, p.X, 1e-9); Assert.AreEqual(y0, p.Y, 1e-9);
            Assert.AreEqual(a.Id, g.LockTarget, "đứng yên thì vẫn giữ khóa");
            Assert.AreEqual(b.Id, g.LockNext(), "bấm lần hai sang con xa hơn");
            Assert.AreEqual(a.Id, g.LockNext(), "hết vòng quay về con gần nhất");
            Assert.IsNull(g.Order);
            // Chỉ còn đúng con đang khóa trong tầm: bấm lại là bỏ khóa; không còn ai trong tầm: bỏ khóa
            KillMob(g, b); Run(g, null, 30);
            Assert.AreEqual(a.Id, g.LockTarget);
            Assert.AreEqual(0, g.LockNext(), "chỉ còn một mục tiêu đang khóa thì bấm lại là bỏ khóa");
            Assert.AreEqual(a.Id, g.LockNext(), "bấm tiếp thì khóa lại");
            KillMob(g, a); Run(g, null, 30);
            Assert.AreEqual(0, g.LockTarget, "mục tiêu chết thì bỏ khóa");
            Assert.AreEqual(0, g.LockNext(), "không còn ai trong tầm thì không khóa");
            Assert.IsNull(g.Order);
        }

        [Test]
        public void ChieuCanMucTieuNhamMucTieuKhoa()
        {
            var g = NewGame(); var (a, b) = Two(g);
            // Đang đánh con gần, chuột đang trỏ con gần, nhưng khóa con xa: chiêu cần mục tiêu nhắm con xa
            g.Attack(a.Id); Assert.IsTrue(g.LockOn(b.Id));
            Assert.AreSame(b, g.AimTarget(), "chiêu nhắm mục tiêu khóa trước con đang đánh");
            Assert.AreSame(b, g.AimTarget(a.Id), "chiêu nhắm mục tiêu khóa trước con dưới con trỏ");
            var t = g.AimTarget(); string skill = g.BasicId; Assert.IsNotNull(skill);
            g.Attack(t.Id, skill, false);
            Assert.AreEqual(b.Id, g.Order.Target, "lệnh đánh của chiêu đi vào mục tiêu khóa");
            // Bỏ khóa: chiêu chọn mục tiêu như cũ (con dưới con trỏ, con đang đánh, con gần nhất)
            g.LockOff(); g.Attack(a.Id);
            Assert.AreSame(a, g.AimTarget(), "không khóa thì nhắm con đang đánh");
            Assert.AreSame(b, g.AimTarget(b.Id), "không khóa thì nhắm con dưới con trỏ");
            g.Stop(); Assert.AreSame(a, g.AimTarget(), "không khóa, không đánh thì nhắm con gần nhất");
            // Không khóa được con đã chết hay ở quá xa
            Assert.IsFalse(g.LockOn(12345678), "không có mục tiêu đó");
            b.X = g.Player.X + Game.LOCK_FAR + 2; b.Y = g.Player.Y; Assert.IsFalse(g.LockOn(b.Id), "quá xa thì không khóa");
        }

        [Test]
        public void AutoBamMucTieuKhoaToiKhiChetRoiChonLai()
        {
            var g = NewGame(); var (a, b) = Two(g);
            // Khóa con xa; auto không khóa thì sẽ đánh con gần trước
            Assert.IsTrue(g.LockOn(b.Id));
            var bot = new LacKiem.Bot.Bot(g); bot.Start();
            for (int i = 0; i < 20 * 6; i++)
            {
                Run(g, bot, 1);
                if (g.Order != null) Assert.AreEqual(b.Id, g.Order.Target, "auto đánh con khác trong khi đang khóa (nhịp " + i + ")");
            }
            Assert.IsNotNull(g.Order, "auto không đánh mục tiêu khóa (" + bot.Status + ")");
            Assert.AreEqual(b.Id, g.Order.Target);
            Assert.AreEqual(b.Id, g.LockTarget, "auto không được tự bỏ khóa");
            // Mục tiêu khóa chết: bỏ khóa, auto chọn mục tiêu như cũ (con còn lại)
            KillMob(g, b); Run(g, bot, 20 * 4);
            Assert.AreEqual(0, g.LockTarget, "mục tiêu khóa chết mà chưa bỏ khóa");
            Assert.IsNotNull(g.Order, "mục tiêu khóa chết rồi auto không chọn mục tiêu khác (" + bot.Status + ")");
            Assert.AreEqual(a.Id, g.Order.Target, "auto không chọn lại con còn lại");
        }

        [Test]
        public void BoKhoaKhiChetRaXaDoiMap()
        {
            var g = NewGame(); var (a, b) = Two(g);
            // Chết
            Assert.IsTrue(g.LockOn(a.Id)); a.Hp = 0; Run(g, null, 1); Assert.AreEqual(0, g.LockTarget, "mục tiêu chết");
            // Ra xa quá LOCK_FAR ô (đứng trong ngưỡng thì giữ)
            Assert.IsTrue(g.LockOn(b.Id));
            b.X = b.Px = g.Player.X + Game.LOCK_FAR - 1; b.Y = b.Py = g.Player.Y; Run(g, null, 1);
            Assert.AreEqual(b.Id, g.LockTarget, "trong ngưỡng thì giữ khóa");
            b.X = b.Px = g.Player.X + Game.LOCK_FAR + 1; Run(g, null, 1);
            Assert.AreEqual(0, g.LockTarget, "ra quá xa thì bỏ khóa");
            // Biến mất khỏi Mobs
            var c2 = Dummy(g, 1, 1); Assert.IsTrue(g.LockOn(c2.Id)); g.Mobs.Remove(c2); Run(g, null, 1);
            Assert.AreEqual(0, g.LockTarget, "mục tiêu biến mất");
            // Đổi map
            var d2 = Dummy(g, 1, 1); Assert.IsTrue(g.LockOn(d2.Id)); g.Enter("jx100");
            Assert.AreEqual(0, g.LockTarget, "đổi map thì bỏ khóa");
            Assert.IsNull(g.Locked);
        }
    }
}
