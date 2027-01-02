// Lôi đài nhiều người (docs/thiet-ke/nhiem-vu-quan-hung-viec-nho.md mục 1, Data/QuanHung.cs, Sim/Game.QuanHung.cs): giờ mở theo lịch đã comment của
// server, điều kiện báo danh (JoinConditionCheck, HaveTemaGameTitle), vào đài với người chơi ảo, gục là bị loại, người chơi ảo đánh nhau, hết giờ
// người (đội) hạ nhiều nhất thắng, thưởng PayAward lần đầu mỗi ngày, trận 2 nộp phí, 1 vàng mỗi người hạ, chia tổng phí, đội tạm rời và về lại.
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class QuanHungTests
    {
        const double DT = 0.05;
        [SetUp] public void Jx2World() => World.JX2_ONLY = true;
        [TearDown] public void Legacy() => World.JX2_ONLY = false;

        /// <summary>Mốc giờ h:m (giờ Việt Nam) cùng ngày với base</summary>
        static double EpochAt(double b, int h, int m) => b - ThienMonTran.MinuteOf(b) * 60e3 + (h * 60 + m) * 60e3;
        static Game Ready(int h, int m, double lvl = 60)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Lvl = lvl; c.Sect = "vodang"; c.Branch = "daogia";
            c.Skills = new JsMap<double> { [Skills.Basic("vodang", "daogia").Id] = 1 };
            c.Epoch = EpochAt(c.Epoch, h, m); c.Money = TrangBiBo.Money(100);
            var g = new Game(c, 11); At(g, QuanHung.SIGNUP[0]); g.Refresh(); return g;
        }
        static void At(Game g, string npc)
        {
            var n = World.Npc(npc); if (g.Map.Def.Id != n.Map) g.Enter(n.Map);
            g.Stop(); g.Player.X = g.Player.Px = n.X; g.Player.Y = g.Player.Py = n.Y + 1; g.Player.Path.Clear();
        }
        static System.Collections.Generic.List<Actor> Bots(Game g) => g.Mobs.Where(m => m.Kind == "bf").ToList();
        static void Run(Game g, double sec) { for (int i = 0; i < sec / DT && g.Bf != null; i++) { g.Tick(DT); g.Events.Clear(); } }
        /// <summary>Chạy sec giây, mỗi nhịp ai cũng đầy máu trừ keep (giữ 1 máu, mọi người chơi ảo khác bị giữ ở góc đài cho khỏi đánh nó): không ai gục ngoài keep</summary>
        static void Calm(Game g, double sec, Actor keep = null)
        {
            double cx = Arena.RIM + 1.5;
            for (int i = 0; i < sec / DT && g.Bf != null; i++)
            {
                // Lúc hạ một người (keep): người khác dồn vào góc và choáng, vì cả đám đứng chung một chỗ thì đòn lan của nhau trong một nhịp có thể
                // vượt máu tối đa dù được hồi đầy mỗi nhịp
                foreach (var a in Bots(g)) if (a.Hp > 0)
                {
                    a.Hp = a == keep ? 1 : a.St.HpMax; if (keep == null) continue;
                    // Người bị hạ không giữ tăng sức tự buff (Bất Diệt Tâm Pháp, hồi máu theo thời gian của Nga Mi) để một đòn là gục
                    if (a == keep) { a.Buffs.Clear(); continue; }
                    a.X = a.Px = cx; a.Y = a.Py = cx; a.Path.Clear();
                    if (!a.Buffs.Exists(b => b.Id == "t_calm")) a.Buffs.Add(new Buff { Id = "t_calm", Name = "Choáng", Stun = true, T = 1, Dur = 1 });
                }
                foreach (var a in g.Allies) if (a.Hp > 0) a.Hp = a.St.HpMax;
                if (!g.Dead) g.Player.Hp = g.Player.St.HpMax;
                g.Tick(DT); g.Events.Clear();
            }
        }
        /// <summary>Vào trận đang mở và qua giai đoạn chuẩn bị</summary>
        static Game Fight(int h, int m, bool team = false, double lvl = 60)
        {
            var g = Ready(h, m, lvl); if (team) Party(g);
            Assert.IsTrue(g.QhcSignUp(QuanHung.SIGNUP[0], team), g.QhcSignUpWhy(QuanHung.SIGNUP[0], team));
            Calm(g, QuanHung.READY + 0.2); Assert.AreEqual("fight", g.Bf.Phase); return g;
        }
        /// <summary>Một đồng đội cấp 60 đã vào phái</summary>
        static void Party(Game g)
        {
            Assert.AreEqual(1, g.FormParty(1)); var a = g.Allies[0]; var ac = g.AllyChar(a);
            a.Lvl = 60; ac.Lvl = 60; if (ac.Sect == "tanthu") ac.Sect = "thieulam";
        }
        /// <summary>Người chơi hạ người chơi ảo f (đứng cạnh, f còn 1 máu), những người khác không ai gục</summary>
        static void Kill(Game g, Actor f)
        {
            var p = g.Player; var at = PathFind.NearestFree(g.Map, new Pt(f.X + 1, f.Y)) ?? new Pt(f.X, f.Y);
            g.Stop(); p.X = p.Px = at.X; p.Y = p.Py = at.Y; p.Path.Clear(); f.Buffs.Clear(); int k0 = g.Bf.MyKills;
            g.Attack(f.Id);
            for (int i = 0; i < 8 / DT && g.Bf != null && g.Bf.MyKills == k0; i++) Calm(g, DT, f);
            Assert.AreEqual(k0 + 1, g.Bf.MyKills, $"người chơi hạ được {f.Name}: hp {f.Hp}, cách {System.Math.Sqrt((f.X - p.X) * (f.X - p.X) + (f.Y - p.Y) * (f.Y - p.Y)):0.0}, ta {p.State}, lệnh {g.Order?.Target}/{f.Id}, f {f.State}, trong Mobs {g.Mobs.Contains(f)}, bf {g.Bf?.Phase}, out {g.Bf?.Qhc.Out.Contains(f.Id)}, ta máu {p.Hp}");
        }

        [Test]
        public void GioMoTheoLichServer()
        {
            double e = Economy.SIM_EPOCH;
            Assert.AreEqual(1, QuanHung.RoundAt(EpochAt(e, 11, 0), false)); Assert.AreEqual(1, QuanHung.RoundAt(EpochAt(e, 17, 29), false));
            Assert.AreEqual(2, QuanHung.RoundAt(EpochAt(e, 21, 30), false)); Assert.AreEqual(2, QuanHung.RoundAt(EpochAt(e, 11, 59), false));
            Assert.AreEqual(0, QuanHung.RoundAt(EpochAt(e, 12, 0), false)); Assert.AreEqual(0, QuanHung.RoundAt(EpochAt(e, 10, 59), false));
            Assert.AreEqual(1, QuanHung.RoundAt(EpochAt(e, 12, 0), true)); Assert.AreEqual(2, QuanHung.RoundAt(EpochAt(e, 23, 45), true));
            Assert.AreEqual(0, QuanHung.RoundAt(EpochAt(e, 11, 0), true));
            Assert.AreEqual(3600, QuanHung.SecToOpen(EpochAt(e, 10, 0), false), 1);
        }

        [Test]
        public void DieuKienBaoDanh()
        {
            var g = Ready(11, 1); var c = g.C;
            Assert.IsNull(g.QhcSignUpWhy(QuanHung.SIGNUP[0], false));
            Assert.IsNotNull(g.QhcSignUpWhy("jx350_14", false), "Chủ lôi đài Tương Dương không tổ chức");
            c.Lvl = 59; StringAssert.Contains("cấp 60", g.QhcWhy(false)); c.Lvl = 60;
            c.Sect = "tanthu"; StringAssert.Contains("môn phái", g.QhcWhy(false)); c.Sect = "vodang";
            double e = c.Epoch; c.Epoch = EpochAt(e, 12, 5); StringAssert.Contains("chưa mở", g.QhcWhy(false));
            StringAssert.Contains("không đủ", g.QhcWhy(true), "Đội chiến cần đội từ 2 người");
            c.Epoch = EpochAt(e, 11, 35); c.Lvl = 10; Assert.IsNull(g.QhcWhy(false), "trận 2 từ cấp 10");
            c.Money = TrangBiBo.Money(QuanHung.FEE_2) - 1; StringAssert.Contains("vàng", g.QhcWhy(false));
        }

        /// <summary>Chủ dự án chốt 31/12/2026: vào và rời Quần hùng chiến thì thời gian chờ mọi chiêu (cả khinh công) và mọi loại thuốc về 0</summary>
        [Test]
        public void VaoVaRoiDaiXoaThoiGianCho()
        {
            var g = Ready(11, 1);
            DuelTests.DirtyCds(g); Assert.IsTrue(g.QhcSignUp(QuanHung.SIGNUP[0], false)); DuelTests.AssertCdsClear(g, "vào đài");
            DuelTests.DirtyCds(g); g.LeaveQhc(); Assert.IsNull(g.Bf, "rời đài"); DuelTests.AssertCdsClear(g, "rời đài");
        }

        [Test]
        public void VaoDaiVaChuanBi()
        {
            var g = Ready(11, 1); Assert.IsTrue(g.QhcSignUp(QuanHung.SIGNUP[0], false));
            var q = g.Bf.Qhc; Assert.IsNotNull(q); Assert.IsFalse(q.Team); Assert.AreEqual(1, q.Round); Assert.IsTrue(g.InArena);
            Assert.AreEqual(QuanHung.BOTS, Bots(g).Count); Assert.AreEqual(QuanHung.BOTS + 1, q.Total);
            Assert.IsFalse(g.LeaveArena(), "đang trong trận không rời đài bằng nút lôi đài 1 chọi 1");
            // Chuẩn bị: chưa ai đánh được ai
            var f = Bots(g)[0]; f.Hp = 1; var p = g.Player; var at = PathFind.NearestFree(g.Map, new Pt(f.X + 1, f.Y)); p.X = p.Px = at.X; p.Y = p.Py = at.Y; g.Attack(f.Id);
            for (int i = 0; i < 3 / DT; i++) { g.Tick(DT); g.Events.Clear(); }
            Assert.Greater(f.Hp, 0, "chưa khai chiến thì đòn không trúng"); Assert.AreEqual(0, g.Bf.MyKills); Assert.AreEqual(0, g.Bf.Qhc.Out.Count); Assert.AreEqual("ready", g.Bf.Phase);
            Calm(g, QuanHung.READY); Assert.AreEqual("fight", g.Bf.Phase);
        }

        [Test]
        public void HetGioNguoiHaNhieuNhatThangVaThuongMotLanMoiNgay()
        {
            var g = Fight(11, 1); var c = g.C; double f0 = c.Fame, m0 = c.Money;
            Kill(g, Bots(g)[0]); Assert.AreEqual(QuanHung.BOTS, g.QhcLeft(out _), "còn 29 người chơi ảo và người chơi");
            g.Bf.T = QuanHung.FIGHT - 0.01; Calm(g, 0.3);
            Assert.IsNull(g.Bf, "hết giờ thì ra khỏi đài"); Assert.AreNotEqual(Arena.MAP, g.Map.Def.Id);
            Assert.AreEqual(QuanHung.FAME, c.Fame - f0, "PayAward(2): 10 danh vọng"); Assert.AreEqual(TrangBiBo.Money(QuanHung.VANG), c.Money - m0, 1, "5 vàng");
            Assert.IsTrue(g.QhcPaidToday(false)); Assert.IsFalse(g.QhcPaidToday(true), "Đội chiến nhận riêng");
            // Trận thứ hai cùng ngày: không còn thưởng
            At(g, QuanHung.SIGNUP[0]); double f1 = c.Fame;
            Assert.IsTrue(g.QhcSignUp(QuanHung.SIGNUP[0], false)); Calm(g, QuanHung.READY + 0.2); g.Bf.T = QuanHung.FIGHT - 0.01; Calm(g, 0.3);
            Assert.IsNull(g.Bf); Assert.AreEqual(f1, c.Fame, "mỗi ngày chỉ nhận lần đầu");
        }

        [Test]
        public void NguoiChoiAoDanhNhauVaBiLoai()
        {
            var g = Fight(11, 1); var q = g.Bf.Qhc;
            // Người chơi đứng góc đài, luôn đầy máu: người chơi ảo tự đánh nhau, gục là bị loại, không hồi sinh
            for (int i = 0; i < 60 / DT && g.Bf != null && q.Out.Count < 3; i++) { g.Player.Hp = g.Player.St.HpMax; g.Tick(DT); g.Events.Clear(); }
            Assert.That(q.Out.Count, Is.GreaterThanOrEqualTo(3), "người chơi ảo hạ được nhau");
            Assert.That(q.Kills.Values.Sum(), Is.GreaterThan(0), "người hạ được đếm số người hạ");
            foreach (var id in q.Out) { var a = g.Mobs.Find(m => m.Id == id); if (a != null) Assert.LessOrEqual(a.Hp, 0, "bị loại thì không dậy"); }
            Run(g, 5); foreach (var id in q.Out) { var a = g.Mobs.Find(m => m.Id == id); if (a != null) Assert.LessOrEqual(a.Hp, 0); }
        }

        [Test]
        public void NguoiChoiGucLaBiLoaiNhanThuongThua()
        {
            var g = Fight(11, 1); var c = g.C; double f0 = c.Fame;
            var f = Bots(g)[0]; var p = g.Player; var at = PathFind.NearestFree(g.Map, new Pt(f.X + 1, f.Y)); p.X = p.Px = at.X; p.Y = p.Py = at.Y;
            for (int i = 0; i < 120 / DT && g.Bf != null; i++) { if (p.Hp > 1) p.Hp = 1; foreach (var a in Bots(g)) if (a.Hp > 0) a.Hp = a.St.HpMax; g.Tick(DT); g.Events.Clear(); }
            Assert.IsNull(g.Bf, "gục thì xuống đài"); Assert.IsFalse(g.Dead, "về thành thì đứng dậy");
            Assert.AreEqual(QuanHung.FAME, c.Fame - f0, "PayAward(1) cho người gục");
        }

        [Test]
        public void Tran2NopPhiHaNguoiDuocVangNguoiThangChiaPhi()
        {
            var g = Ready(11, 31, 30); var c = g.C; double m0 = c.Money, f0 = c.Fame;
            Assert.IsTrue(g.QhcSignUp(QuanHung.SIGNUP[0], false)); Assert.AreEqual(2, g.Bf.Qhc.Round);
            Assert.AreEqual(TrangBiBo.Money(QuanHung.FEE_2), m0 - c.Money, 1, "nộp 2 vàng");
            Calm(g, QuanHung.READY + 0.2); double pool = g.Bf.Qhc.Pool; Assert.AreEqual(QuanHung.FEE_2 * (QuanHung.BOTS + 1), pool);
            Kill(g, Bots(g)[0]); Assert.AreEqual(TrangBiBo.Money(QuanHung.KILL_VANG_2 - QuanHung.FEE_2), c.Money - m0, 1, "hạ một người được 1 vàng");
            // Bot mạnh (danh hiệu, chí mạng) có thể hạ gọn một bot khác trong một nhịp dù Calm hồi máu đầu nhịp, thành đồng hạng nhất: phần thưởng chia đều
            var q = g.Bf.Qhc; g.Bf.T = QuanHung.FIGHT - 0.01; Calm(g, 0.3); Assert.IsNull(g.Bf); Assert.AreEqual("win", q.Over);
            Assert.AreEqual(TrangBiBo.Money(QuanHung.KILL_VANG_2 - QuanHung.FEE_2 + System.Math.Floor(pool * QuanHung.BONUS_RATE / q.Winners * 100) / 100), c.Money - m0, 1, "thắng nhận 40% tổng phí, chia đều người cùng thắng");
            Assert.AreEqual(f0, c.Fame, "trận 2 không có PayAward");
        }

        [Test]
        public void QuanHungDongDoiTamRoiRoiVeLai()
        {
            var g = Ready(11, 1); Party(g); var a0 = g.Allies[0];
            Assert.IsTrue(g.QhcSignUp(QuanHung.SIGNUP[0], false)); Assert.AreEqual(0, g.Allies.Count, "mỗi người tự làm chủ");
            g.LeaveBattle(); Assert.IsNull(g.Bf); Assert.AreEqual(1, g.Allies.Count); Assert.AreSame(a0, g.Allies[0], "đồng đội về lại sau trận");
            Assert.IsFalse(g.QhcPaidToday(false), "rời giữa trận không có thưởng");
        }

        [Test]
        public void DoiChienHetGioDoiHaNhieuNhatThang()
        {
            var g = Fight(12, 1, true); var c = g.C; var q = g.Bf.Qhc; double f0 = c.Fame;
            Assert.IsTrue(q.Team); Assert.AreEqual(1, g.Allies.Count, "đồng đội vào trận cùng"); Assert.AreEqual(QuanHung.DC_BOT_TEAMS * 2, Bots(g).Count);
            Assert.AreEqual(QuanHung.DC_BOT_TEAMS + 1, q.Teams);
            Kill(g, Bots(g)[0]); Assert.AreEqual(1, g.QhcTeamKills);
            g.Bf.T = QuanHung.FIGHT - 0.01; Calm(g, 0.3); Assert.IsNull(g.Bf);
            Assert.AreEqual(QuanHung.FAME, c.Fame - f0, "PayAward(4)"); Assert.IsTrue(g.QhcPaidToday(true));
            Assert.AreEqual(1, g.Allies.Count, "đồng đội về lại đội"); Assert.AreEqual(g.Allies[0].St.HpMax, g.Allies[0].Hp);
        }

        [Test]
        public void DoiChienCaDoiGucKhongCoThuong()
        {
            var g = Fight(12, 1, true); var c = g.C; double f0 = c.Fame; var al = g.Allies[0];
            for (int i = 0; i < 180 / DT && g.Bf != null; i++)
            {
                if (g.Player.Hp > 1) g.Player.Hp = 1; if (al.Hp > 1) al.Hp = 1;
                foreach (var a in Bots(g)) if (a.Hp > 0) a.Hp = a.St.HpMax;
                g.Tick(DT); g.Events.Clear();
            }
            Assert.IsNull(g.Bf, "cả đội gục thì xuống đài"); Assert.AreEqual(f0, c.Fame, "đội bị loại không có thưởng (server)");
            Assert.AreEqual(1, g.Allies.Count);
        }
    }
}
