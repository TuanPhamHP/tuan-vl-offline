// Chiến trường Tống Liêu vòng 1 (docs/thiet-ke/chien-truong.md): điều kiện vào, vào trận với 19 bot phe mình và 25 bot phe địch, lúc
// chuẩn bị không ai đánh được ai, giao chiến đủ 14 phút rồi về chỗ cũ, ba trận mỗi ngày, thoát game giữa trận thì lần sau đứng ở thành.
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Save;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class ChienTruongTests
    {
        const double DT = 0.05;
        // Chiến trường nằm trên bản đồ JX2 và đưa về thành JX2 (Biện Kinh): chạy ở chế độ thế giới JX2 như game thật (WorldMode để thế giới cũ)
        [SetUp] public void Jx2World() => World.JX2_ONLY = true;
        [TearDown] public void Legacy() => World.JX2_ONLY = false;
        static void Run(Game g, double sec) { for (int i = 0; i < sec / DT; i++) { g.Tick(DT); g.Events.Clear(); } }

        /// <summary>Nhân vật cấp 45 Võ Đang Đạo Gia phe Tống, đứng ở Biện Kinh</summary>
        static Game Ready()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Lvl = 45; c.Sect = "vodang"; c.Branch = "daogia"; c.Side = Points.SIDE_TONG;
            c.Skills = new JsMap<double> { [Skills.Basic("vodang", "daogia").Id] = 1 };
            var g = new Game(c, 11); g.Enter(World.HubOf(ChienTruong.MAP)); g.Refresh(); return g;
        }

        [Test]
        public void DieuKienVaoTran()
        {
            var g = Ready(); var c = g.C;
            Assert.IsNull(g.BattleWhy(), "đủ điều kiện mà không vào được");
            c.Lvl = 39; StringAssert.Contains("cấp 40", g.BattleWhy()); c.Lvl = 45;
            c.Side = null; StringAssert.Contains("phe", g.BattleWhy()); c.Side = Points.SIDE_LIEU;
            c.Sect = "tanthu"; StringAssert.Contains("bái sư", g.BattleWhy()); c.Sect = "vodang";
            Assert.IsNull(g.BattleWhy());
        }

        [Test]
        public void VaoTranDuQuanSo()
        {
            var g = Ready(); string back = g.Map.Def.Id;
            Assert.IsTrue(g.EnterBattle());
            Assert.AreEqual(ChienTruong.FIELD, g.Map.Def.Id);
            Assert.AreEqual(ChienTruong.ALLY_N, g.Allies.Count, "phe mình phải có 19 bot");
            Assert.AreEqual(ChienTruong.FOE_N, g.Mobs.Count(m => m.Kind == "bf"), "phe địch phải có 25 bot");
            Assert.AreEqual(ChienTruong.DAILY - 1, g.BattleTurns(), "vào trận phải mất một lượt");
            var cp = ChienTruong.CampOf(Points.SIDE_TONG);
            Assert.Less(System.Math.Sqrt((g.Player.X - cp.X) * (g.Player.X - cp.X) + (g.Player.Y - cp.Y) * (g.Player.Y - cp.Y)), ChienTruong.PEACE_R, "người chơi phải đứng ở hậu doanh phe mình");
            // Bot phe địch là nhân vật thật của người chơi ảo giang hồ, cấp từ cấp người chơi −1 tới +3
            foreach (var m in g.Mobs.Where(m => m.Kind == "bf"))
            {
                Assert.IsNotNull(g.AllyChar(m), m.Name + ": thiếu nhân vật để vẽ model");
                Assert.IsTrue(m.Lvl >= 44 && m.Lvl <= 48, m.Name + ": cấp ngoài dải " + m.Lvl);
            }
            // Lúc chuẩn bị chưa ai đánh được ai, ai cũng đứng yên ở hậu doanh
            Run(g, ChienTruong.READY - 1);
            Assert.AreEqual("ready", g.Bf.Phase);
            Assert.IsTrue(g.Allies.All(a => a.Hp >= a.St.HpMax) && g.Mobs.Where(m => m.Kind == "bf").All(m => m.Hp >= m.St.HpMax), "chưa khai chiến mà đã có người mất máu");
            Assert.AreEqual(back, g.Bf.BackMap);
        }

        [Test]
        public void DanhHetTranRoiVe()
        {
            var g = Ready(); var c = g.C; string back = g.Map.Def.Id;
            Assert.IsTrue(g.EnterBattle());
            // Người chơi đứng ở hậu doanh suốt trận: hai phe bot tự đánh nhau
            int seenDead = 0; bool fight = false, ended = false;
            for (int i = 0; i < (ChienTruong.READY + ChienTruong.FIGHT + 2) / DT && g.Bf != null; i++)
            {
                g.Tick(DT);
                foreach (var e in g.Events) if (e is LogEvent l && l.Text.StartsWith("Chiến trường kết thúc", System.StringComparison.Ordinal)) ended = true;
                g.Events.Clear();
                if (g.Bf == null) break;
                fight |= g.Bf.Phase == "fight";
                if (i % 200 == 0) seenDead += g.Allies.Count(a => a.Hp <= 0) + g.Mobs.Count(m => m.Kind == "bf" && m.Hp <= 0);
            }
            Assert.IsTrue(fight, "trận không sang giai đoạn giao chiến");
            Assert.IsNull(g.Bf, "hết giờ mà trận chưa kết thúc");
            Assert.AreEqual(back, g.Map.Def.Id, "hết trận phải về chỗ cũ");
            Assert.AreEqual(0, g.Allies.Count, "bot phe mình phải rời đi khi hết trận");
            Assert.IsFalse(g.Mobs.Any(m => m.Kind == "bf"), "bot phe địch phải rời đi khi hết trận");
            Assert.Greater(seenDead, 0, "hai phe bot không đánh gục được ai trong 14 phút");
            Assert.IsTrue(ended, "thiếu dòng kết quả trận");
        }

        [Test]
        public void BaTranMoiNgayVaRoiGiuaTran()
        {
            var g = Ready();
            for (int i = 0; i < ChienTruong.DAILY; i++)
            {
                Assert.IsTrue(g.EnterBattle(), "trận thứ " + (i + 1));
                g.LeaveBattle(); Assert.IsNull(g.Bf); Assert.AreNotEqual(ChienTruong.FIELD, g.Map.Def.Id);
            }
            StringAssert.Contains("đủ 3 trận", g.BattleWhy());
            // Sang ngày mới (giờ Việt Nam) thì đủ lại lượt
            g.C.Epoch += 24 * 3600e3; Assert.AreEqual(ChienTruong.DAILY, g.BattleTurns());
        }

        [Test]
        public void ThoatGameGiuaTranVeThanh()
        {
            var g = Ready(); Assert.IsTrue(g.EnterBattle());
            var c2 = SaveFile.Parse(SaveFile.Serialize(g.C), g.C.Epoch); Assert.IsNotNull(c2);
            var g2 = new Game(c2, 3);
            Assert.AreEqual(World.HubOf(ChienTruong.MAP), g2.Map.Def.Id, "nạp save đang ở chiến trường phải về thành");
            Assert.IsNull(g2.Bf);
            Assert.AreEqual(ChienTruong.DAILY - 1, g2.BattleTurns(), "thoát giữa trận vẫn mất lượt");
        }

        [Test]
        public void GucThiDayOHauDoanhKhongMatGi()
        {
            var g = Ready(); Assert.IsTrue(g.EnterBattle()); Run(g, ChienTruong.READY + 0.5);
            var p = g.Player; double xp = g.C.Xp = 1000;
            // Đưa người chơi ra giữa trận rồi cho gục
            var mid = ChienTruong.MID; p.X = p.Px = mid.X; p.Y = p.Py = mid.Y;
            p.Hp = 0; p.State = "dead"; g.Bf.Down = ChienTruong.REVIVE;
            Run(g, ChienTruong.REVIVE + 0.5);
            Assert.IsFalse(g.Dead, "chưa dậy sau thời gian chờ");
            var cp = ChienTruong.CampOf(g.Bf.Side);
            Assert.Less(System.Math.Sqrt((p.X - cp.X) * (p.X - cp.X) + (p.Y - cp.Y) * (p.Y - cp.Y)), ChienTruong.PEACE_R, "phải dậy ở hậu doanh");
            Assert.AreEqual(xp, g.C.Xp, "chết ở chiến trường không mất kinh nghiệm");
        }

        [Test]
        public void LinhThachTheoHangHaiTranDau()
        {
            // Chủ dự án chốt 29/12/2026: hạng 1 được 50, hạng 2–5 được 30, hạng 6–10 được 15 linh thạch; chỉ hai lượt đầu trong ngày
            Assert.AreEqual(50, ChienTruong.RankLsT(1)); Assert.AreEqual(30, ChienTruong.RankLsT(2)); Assert.AreEqual(30, ChienTruong.RankLsT(5));
            Assert.AreEqual(15, ChienTruong.RankLsT(6)); Assert.AreEqual(15, ChienTruong.RankLsT(10)); Assert.AreEqual(0, ChienTruong.RankLsT(11));
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Lvl = 45; c.Sect = "vodang"; c.Branch = "daogia"; c.Side = Points.SIDE_TONG;
            c.Skills = new JsMap<double> { [Skills.Basic("vodang", "daogia").Id] = 1 };
            var g = new Game(c, 11); g.Enter(World.HubOf(ChienTruong.MAP)); g.Refresh();
            // pts: điểm cá nhân người chơi; bots: số bot có điểm cao hơn người chơi (hạng = bots + 1)
            double Fight(double pts, int above)
            {
                Assert.IsTrue(g.EnterBattle()); var b = g.Bf;
                b.BotPts.Clear(); int k = 0; foreach (var a in g.Allies) if (k < above) { b.BotPts[a.Id] = pts + 100; k++; }
                Assert.AreEqual(above, k, "đủ bot phe ta để xếp trên người chơi");
                b.Pts = pts; b.Phase = "fight"; b.T = ChienTruong.FIGHT; b.PubMine = 500; b.PubTheirs = 100; b.Act = 100;
                double l0 = g.C.LsT; g.Tick(DT); Assert.IsNull(g.Bf, "hết giờ phải kết thúc trận"); g.Events.Clear();
                return g.C.LsT - l0;
            }
            Assert.AreEqual(50, Fight(300, 0), "lượt 1, hạng 1");
            Assert.AreEqual(30, Fight(300, 3), "lượt 2, hạng 4");
            // Chủ dự án 01/01/2027: cả ba lượt đầu đủ thưởng ngang nhau
            Assert.AreEqual(50, Fight(300, 0), "lượt 3 vẫn có thưởng theo hạng");
        }

        [Test]
        public void TuiQuaBaTranDau()
        {
            // Chủ dự án chốt 30/12/2026: Túi Quà Võ Lâm ở ba lượt đầu trong ngày, thắng thua như nhau; rời giữa trận thì không có. Từ 01/01/2027
            // ba lượt bằng nhau 15 (trước 15, 15, 10)
            CollectionAssert.AreEqual(new double[] { 15, 15, 15 }, TuiQua.CT_N);
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Lvl = 45; c.Sect = "vodang"; c.Branch = "daogia"; c.Side = Points.SIDE_TONG;
            c.Skills = new JsMap<double> { [Skills.Basic("vodang", "daogia").Id] = 1 };
            var g = new Game(c, 11); g.Enter(World.HubOf(ChienTruong.MAP)); g.Refresh();
            double Fight(bool win)
            {
                Assert.IsTrue(g.EnterBattle()); var b = g.Bf;
                b.Phase = "fight"; b.T = ChienTruong.FIGHT; b.PubMine = win ? 500 : 100; b.PubTheirs = win ? 100 : 500; b.Act = 100;
                double t0 = g.TqHave(); g.Tick(DT); Assert.IsNull(g.Bf, "hết giờ phải kết thúc trận"); g.Events.Clear();
                return g.TqHave() - t0;
            }
            Assert.AreEqual(15, Fight(true), "lượt 1");
            Assert.AreEqual(15, Fight(false), "lượt 2, thua vẫn có");
            Assert.AreEqual(15, Fight(true), "lượt 3 ngang lượt đầu");
            // Qua ngày: lượt đầu rời giữa trận thì mất túi của lượt đó, lượt sau tính là lượt 2
            g.C.Epoch += 24 * 3600e3;
            Assert.IsTrue(g.EnterBattle()); double t1 = g.TqHave(); g.LeaveBattle(); Assert.AreEqual(t1, g.TqHave(), "rời giữa trận");
            Assert.AreEqual(15, Fight(true), "lượt 2 của ngày mới");
        }
    }
}
