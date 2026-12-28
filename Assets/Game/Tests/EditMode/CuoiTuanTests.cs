using System;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    /// <summary>
    /// Hoạt động cuối tuần An Bang Định Quốc (Data/CuoiTuan.cs, Sim/Game.CuoiTuan.cs; docs/thiet-ke/nhiem-vu-phong-do-cuoi-tuan.md phần B): khung giờ
    /// thứ 6 tới Chủ nhật theo giờ Việt Nam, quái rơi nguyên liệu quân dụng tối thứ 6, thứ 7, nộp lấy điểm công lao, đổi 240 điểm lấy kinh nghiệm và
    /// 7 tới 15 danh vọng mỗi ngày ba lần, điểm mất khi sang tuần, NPC đứng ô đi tới được
    /// </summary>
    public class CuoiTuanTests
    {
        const double DT = 0.05;
        [SetUp] public void Jx2() => World.JX2_ONLY = true;
        [TearDown] public void Legacy() => World.JX2_ONLY = false;

        /// <summary>Giờ Việt Nam ngày d tháng 12/2026 (25 là thứ 6) lúc h giờ m phút, tính bằng mili giây</summary>
        static double At(int d, int h, int m = 0) => new DateTimeOffset(2026, 12, d, h, m, 0, TimeSpan.FromHours(7)).ToUnixTimeMilliseconds();

        static Game NewGame(double lvl)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot());
            var g = new Game(c, 1); Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = lvl; c.Xp = 0; g.Refresh(); return g;
        }
        static void Step(Game g, int n = 1) { for (int i = 0; i < n; i++) { g.Tick(DT); g.Events.Clear(); if (!g.Dead) g.Player.Hp = g.Player.St.HpMax; } }

        [Test]
        public void KhungGioTheoServer()
        {
            Assert.AreEqual(5, CuoiTuan.WeekDay(At(25, 12))); Assert.AreEqual(0, CuoiTuan.WeekDay(At(27, 12))); Assert.AreEqual(1, CuoiTuan.WeekDay(At(28, 0, 30)));
            // Thứ 6, thứ 7 từ 19 giờ tới 24 giờ; Chủ nhật 14 giờ tới 22 giờ; ngày khác không có
            Assert.IsFalse(CuoiTuan.Open(At(25, 18, 59))); Assert.IsTrue(CuoiTuan.Open(At(25, 19))); Assert.IsTrue(CuoiTuan.Open(At(25, 23, 59)));
            Assert.IsTrue(CuoiTuan.Open(At(26, 21))); Assert.IsFalse(CuoiTuan.Open(At(27, 13, 59))); Assert.IsTrue(CuoiTuan.Open(At(27, 14))); Assert.IsTrue(CuoiTuan.Open(At(27, 22)));
            Assert.IsFalse(CuoiTuan.Open(At(27, 22, 1))); Assert.IsFalse(CuoiTuan.Open(At(24, 20))); Assert.IsFalse(CuoiTuan.Open(At(28, 20)));
            // Nguyên liệu chỉ rơi tối thứ 6, thứ 7
            Assert.IsTrue(CuoiTuan.DropOn(At(25, 20))); Assert.IsTrue(CuoiTuan.DropOn(At(26, 20))); Assert.IsFalse(CuoiTuan.DropOn(At(27, 15)));
            // Giờ mở kế tiếp, giờ đóng
            Assert.AreEqual(At(25, 19), CuoiTuan.NextOpen(At(24, 10))); Assert.AreEqual(At(27, 14), CuoiTuan.NextOpen(At(26, 23, 59) + 60e3 + 1));
            Assert.AreEqual(At(25, 19) + 7 * 86400e3, CuoiTuan.NextOpen(At(28, 9)), "thứ 2 thì đợi tới thứ 6 tuần sau");
            Assert.AreEqual(At(27, 22), CuoiTuan.CloseAt(At(27, 15)));
            // Kinh nghiệm calculate_exp: cấp² × hệ số dải cấp, đủ 240 điểm cộng 100.000
            Assert.AreEqual(30 * 30 * 5, CuoiTuan.MaxXp(30)); Assert.AreEqual(55 * 55 * 15, CuoiTuan.MaxXp(55)); Assert.AreEqual(90 * 90 * 90, CuoiTuan.MaxXp(90));
            Assert.AreEqual(55 * 55 * 15 + 100000, CuoiTuan.ExXp(55, 240)); Assert.AreEqual(Math.Floor(55 * 55 * 15 * 120 / 240.0), CuoiTuan.ExXp(55, 120));
            Assert.AreEqual(CuoiTuan.WEEK_MAT, CuoiTuan.PT_EX * CuoiTuan.EX_DAY * 3, "nguyên liệu cả tuần đủ 9 lần đổi");
        }

        [Test]
        public void QuaiRoiNguyenLieuToiThu6()
        {
            var g = NewGame(40); var c = g.C;
            g.Enter("jx306"); g.Events.Clear();
            int Kill(int n)
            {
                int got = 0;
                for (int k = 0; k < n; k++)
                {
                    var mob = g.Mobs.Where(m => m.Hp > 0 && m.Def != null && m.Def.Boss != true).OrderBy(m => Math.Abs(m.X - g.Player.X) + Math.Abs(m.Y - g.Player.Y)).FirstOrDefault();
                    if (mob == null) break;
                    double before = g.CtMats();
                    g.Player.X = g.Player.Px = mob.X + 1; g.Player.Y = g.Player.Py = mob.Y; g.Player.Path.Clear(); mob.Hp = 1; g.Attack(mob.Id);
                    for (int i = 0; i < 200 && mob.Hp > 0; i++) Step(g);
                    if (g.CtMats() > before) got++;
                }
                return got;
            }
            // Thứ 5: không rơi
            c.Epoch = At(24, 20); Assert.AreEqual(0, Kill(15), "thứ 5 không rơi"); Assert.AreEqual(0, g.CtMats());
            // Tối thứ 6: khoảng 20% mỗi con, vào hành trang bản khóa
            c.Epoch = At(25, 20); int n = Kill(40); Assert.That(n, Is.InRange(2, 20), "tối thứ 6 rơi nguyên liệu");
            double locked = 0; foreach (var id in CuoiTuan.QD) locked += g.GoodsHave(id, true); Assert.AreEqual(g.CtMats(), locked, "nguyên liệu là bản khóa");
            // Chủ nhật: không rơi
            double had = g.CtMats(); c.Epoch = At(27, 15); Assert.AreEqual(0, Kill(15), "Chủ nhật không rơi"); Assert.AreEqual(had, g.CtMats());
        }

        [Test]
        public void NopNguyenLieuVaDoiThuong()
        {
            var g = NewGame(55); var c = g.C; double day;
            // Ngoài giờ không nộp, không đổi được
            c.Epoch = At(24, 20); c.Mats[Shops.MatKey(CuoiTuan.QD_GO, true)] = 200; c.Mats[Shops.MatKey(CuoiTuan.QD_KT, false)] = 100;
            Assert.IsNotNull(g.CtSupplyWhy()); Assert.AreEqual(0, g.CtSupply());
            // Tối thứ 6: nộp hết 300 món lấy 300 điểm
            c.Epoch = At(25, 20); day = Economy.DayOf(c.Epoch);
            Assert.IsNull(g.CtSupplyWhy()); Assert.AreEqual(300, g.CtSupply()); Assert.AreEqual(0, g.CtMats()); Assert.AreEqual(300, g.CtPoints);
            // Đổi 240 điểm: MaxXp + 100.000 kinh nghiệm, 7 tới 15 danh vọng
            c.Xp = 0; double f0 = c.Fame, l0 = c.Lvl;
            Assert.IsNull(g.CtExWhy()); double xp = g.CtExXp(); Assert.AreEqual(CuoiTuan.MaxXp(55) + CuoiTuan.EX_BONUS, xp);
            Assert.IsTrue(g.CtExchange()); Assert.AreEqual(60, g.CtPoints); Assert.AreEqual(1, g.CtExToday);
            Assert.That(c.Fame - f0, Is.InRange(CuoiTuan.FAME_MIN, CuoiTuan.FAME_MAX), "danh vọng random(7, 15)");
            if (c.Lvl == l0) Assert.AreEqual(xp, c.Xp, "kinh nghiệm");
            // Chưa đủ 240: đổi hết điểm lấy ít kinh nghiệm, không có danh vọng, vẫn tính một lần
            f0 = c.Fame; Assert.AreEqual(Math.Floor(CuoiTuan.MaxXp(c.Lvl) * 60 / 240), g.CtExXp());
            Assert.IsTrue(g.CtExchange()); Assert.AreEqual(0, g.CtPoints); Assert.AreEqual(f0, c.Fame); Assert.AreEqual(2, g.CtExToday);
            Assert.IsNotNull(g.CtExWhy(), "hết điểm thì không đổi");
            // Mỗi ngày ba lần
            c.Mats[CuoiTuan.K_PT] = 1000; c.Mats[CuoiTuan.K_PT_DAY] = day;
            Assert.IsTrue(g.CtExchange()); Assert.AreEqual(3, g.CtExToday); Assert.IsFalse(g.CtExchange(), "lần thứ tư trong ngày");
            StringAssert.Contains("3 lần", g.CtExWhy());
            // Sang thứ 7 đổi tiếp được; Chủ nhật vẫn còn điểm
            c.Epoch = At(26, 20); Assert.AreEqual(0, g.CtExToday); Assert.AreEqual(760, g.CtPoints); Assert.IsTrue(g.CtExchange());
            c.Epoch = At(27, 15); Assert.AreEqual(520, g.CtPoints, "Chủ nhật điểm còn hiệu lực");
            // Tuần sau: quá 2 ngày không có điểm mới thì điểm về 0
            c.Epoch = At(25, 20) + 7 * 86400e3; Assert.AreEqual(0, g.CtPoints, "sang tuần mất điểm");
            c.Mats[Shops.MatKey(CuoiTuan.QD_LH, true)] = 5; Assert.AreEqual(5, g.CtSupply()); Assert.AreEqual(5, g.CtPoints, "điểm cũ đã xóa, chỉ còn điểm mới");
            // Dưới cấp 20 không tham gia
            var g2 = NewGame(15); g2.C.Epoch = At(25, 20); g2.C.Mats[Shops.MatKey(CuoiTuan.QD_GO, true)] = 3; Assert.IsNotNull(g2.CtSupplyWhy()); Assert.AreEqual(0, g2.CtSupply());
        }

        [Test]
        public void NpcDungODiToiDuoc()
        {
            var g = NewGame(60);
            Assert.AreEqual(3, CuoiTuan.NPCS.Count);
            foreach (var n in CuoiTuan.NPCS)
            {
                Assert.AreSame(n, World.Npc(n.Id), n.Id); Assert.AreEqual(CuoiTuan.ROLE, n.Role); Assert.IsTrue(World.IsTown(n.Map), n.Id + " đứng trong thành");
                var jx = Jx2Maps.ALL[n.Map]; var blk = jx.Block();
                Assert.AreEqual(0, blk[(int)n.Y * jx.N + (int)n.X], n.Id + " đứng trên ô chặn");
                Assert.AreEqual(1, World.NpcsOf(n.Map).Count(o => (int)o.X == (int)n.X && (int)o.Y == (int)n.Y), n.Id + " chung ô");
                g.Enter(n.Map, new Pt(n.X, n.Y)); g.Events.Clear(); g.Player.X = g.Player.Px = n.X; g.Player.Y = g.Player.Py = n.Y + 1; Assert.IsTrue(g.NearNpc(n.Id));
            }
            foreach (var id in CuoiTuan.LE_QUAN) { var n = World.Npc(id); Assert.IsNotNull(n, id); Assert.AreEqual("Lễ quan", n.Name); Assert.IsTrue(World.IsTown(n.Map)); }
            // Bảy nguyên liệu có tên, tranh client
            for (int i = 0; i < CuoiTuan.QD.Length; i++) { var lk = ItemLooks.Goods(CuoiTuan.QD[i]); Assert.IsNotNull(lk, CuoiTuan.QD[i]); Assert.AreEqual("jx2goods:" + (689 + i), lk.Art); }
        }
    }
}
