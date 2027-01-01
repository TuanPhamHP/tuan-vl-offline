// Chiến trường Thiên Môn Trận (docs/thiet-ke/nhiem-vu-thien-mon-tran-chien.md, Data/ThienMonTran.cs, Sim/Game.ThienMonTran.cs): điều kiện báo
// danh theo tmz_single_join (cấp 70, đã vào phái, PK dưới 10, 4 trận mỗi ngày, khung giờ 11–13 và 16–18, phí 3 vàng), vào trận 16 đấu 16 trên
// bản đồ jx6006, ra tiền tuyến từ hậu doanh, phá trận nhãn (+5, rồi 5 điểm mỗi 15 giây), Đại trận kỳ ở 500 điểm (+200), 1.000 điểm thắng, hết
// giờ hòa, hạ người không có điểm phe, thưởng theo tmz_confirm_award, bước 137 của chuỗi 1401, bot tự đi phá trận nhãn.
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Save;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class ThienMonTranChienTests
    {
        const double DT = 0.05;
        [SetUp] public void Jx2World() => World.JX2_ONLY = true;
        [TearDown] public void Legacy() => World.JX2_ONLY = false;
        static void Run(Game g, double sec) { for (int i = 0; i < sec / DT && g.Bf != null; i++) { g.Tick(DT); g.Events.Clear(); } }
        static double Dist(Actor a, Pt p) => System.Math.Sqrt((a.X - p.X) * (a.X - p.X) + (a.Y - p.Y) * (a.Y - p.Y));

        /// <summary>Nhân vật cấp 75 Võ Đang Đạo Gia phe side, đứng cạnh Quách Quân Bằng lúc 11:01 giờ Việt Nam, đủ tiền</summary>
        static Game Ready(string side = Points.SIDE_TONG)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Lvl = 75; c.Sect = "vodang"; c.Branch = "daogia"; c.Side = side;
            c.Skills = new JsMap<double> { [Skills.Basic("vodang", "daogia").Id] = 1 };
            c.Epoch += ThienMonTran.SecToOpen(c.Epoch) * 1000 + 60e3; c.Money = TrangBiBo.Money(100);
            var g = new Game(c, 11); At(g, ThienMonTran.SIGNUP); g.Refresh(); return g;
        }
        static void At(Game g, string npc)
        {
            var n = World.Npc(npc); if (g.Map.Def.Id != n.Map) g.Enter(n.Map);
            g.Stop(); g.Player.X = g.Player.Px = n.X; g.Player.Y = g.Player.Py = n.Y + 1; g.Player.Path.Clear();
        }
        /// <summary>Vào trận và qua giai đoạn chuẩn bị</summary>
        static Game Fight(string side = Points.SIDE_TONG)
        {
            var g = Ready(side); Assert.IsTrue(g.TmtSignUp(ThienMonTran.SIGNUP), g.TmtSignUpWhy(ThienMonTran.SIGNUP));
            Run(g, ThienMonTran.READY + 0.2); Assert.AreEqual("fight", g.Bf.Phase); return g;
        }
        /// <summary>Đưa người chơi tới chỗ p (giữ nguyên chỗ đó, đầy máu)</summary>
        static void Alone(Game g, Pt p)
        {
            var pl = g.Player; var at = PathFind.NearestFree(g.Map, p) ?? p; g.Stop(); pl.X = pl.Px = at.X; pl.Y = pl.Py = at.Y; pl.Path.Clear();
        }
        /// <summary>
        /// Chạy sec giây, mỗi nhịp giữ mọi bot hai phe (trừ keep) ở hậu doanh của chúng với nửa máu (dưới mức ra tiền tuyến), người chơi đầy máu,
        /// để chỉ người chơi tác động lên trận nhãn, Đại trận kỳ
        /// </summary>
        static void Pinned(Game g, double sec, Actor keep = null)
        {
            for (int i = 0; i < sec / DT && g.Bf != null; i++)
            {
                var cm = g.BfCamp(g.Bf.Side); var cf = g.BfCamp(g.Bf.Foe);
                foreach (var a in g.Allies) Pin(a, cm);
                foreach (var a in g.Mobs.Where(m => m.Kind == "bf")) if (a != keep) Pin(a, cf);
                if (!g.Dead) g.Player.Hp = g.Player.St.HpMax;
                g.Tick(DT); g.Events.Clear();
            }
            static void Pin(Actor a, Pt cp) { if (a.Hp <= 0) return; a.X = a.Px = cp.X; a.Y = a.Py = cp.Y; a.Path.Clear(); a.Hp = a.St.HpMax * 0.5; }
        }

        [Test]
        public void DieuKienBaoDanh()
        {
            var g = Ready(); var c = g.C;
            Assert.IsNull(g.TmtSignUpWhy(ThienMonTran.SIGNUP), "đủ điều kiện mà không báo danh được");
            Assert.IsNotNull(g.TmtSignUpWhy(ChienTruong.SIGNUP_TONG), "người báo danh Nhạn Môn không nhận Thiên Môn Trận");
            c.Lvl = 69; StringAssert.Contains("cấp 70", g.TmtWhy()); c.Lvl = 75;
            c.Sect = "tanthu"; StringAssert.Contains("môn phái", g.TmtWhy()); c.Sect = "vodang";
            c.Pk = new PkState { Pts = 10 }; StringAssert.Contains("PK", g.TmtWhy()); c.Pk.Pts = 9; Assert.IsNull(g.TmtWhy());
            double m = c.Money; c.Money = TrangBiBo.Money(ThienMonTran.FEE_VANG) - 1; StringAssert.Contains("vàng", g.TmtWhy()); c.Money = m;
            double e = c.Epoch; c.Epoch += 2.5 * 3600e3; StringAssert.Contains("11:00", g.TmtWhy(), "13:31 ngoài khung giờ"); c.Epoch = e;
            Assert.IsTrue(ThienMonTran.IsOpen(e + 5 * 3600e3), "16:01 trong khung giờ chiều");
            c.Side = null; Assert.IsNull(g.TmtWhy(), "server không đòi phe");
        }

        [Test]
        public void VaoTranMuoiSauDauMuoiSau()
        {
            var g = Ready(Points.SIDE_LIEU); var c = g.C; double m0 = c.Money;
            Assert.IsTrue(g.TmtSignUp(ThienMonTran.SIGNUP));
            Assert.AreEqual(ThienMonTran.MAP, g.Map.Def.Id);
            Assert.AreEqual(ThienMonTran.ALLY_N, g.Allies.Count, "phe mình 15 bot");
            Assert.AreEqual(ThienMonTran.FOE_N, g.Mobs.Count(x => x.Kind == "bf"), "phe kia 16 bot");
            Assert.AreEqual(TrangBiBo.Money(ThienMonTran.FEE_VANG), m0 - c.Money, 1e-6, "phí 3 vàng");
            Assert.AreEqual(ThienMonTran.DAILY - 1, g.TmtTurns());
            Assert.AreEqual(Points.SIDE_LIEU, g.Bf.Side, "theo phe đã chọn");
            Assert.Less(Dist(g.Player, ThienMonTran.CAMP_LIEU), ChienTruong.PEACE_R, "đứng ở hậu doanh Quân Liêu");
            Assert.AreEqual(ChienTruong.DAILY, g.BattleTurns(), "không mất lượt Nhạn Môn Quan");
        }

        [Test]
        public void BonTranMoiNgay()
        {
            var g = Ready();
            for (int i = 0; i < ThienMonTran.DAILY; i++) { At(g, ThienMonTran.SIGNUP); Assert.IsTrue(g.TmtSignUp(ThienMonTran.SIGNUP), "trận " + (i + 1)); g.LeaveBattle(); }
            At(g, ThienMonTran.SIGNUP); StringAssert.Contains("4 trận", g.TmtWhy());
            g.C.Epoch += 24 * 3600e3; Assert.AreEqual(ThienMonTran.DAILY, g.TmtTurns());
        }

        [Test]
        public void RaTienTuyenTuHauDoanh()
        {
            var g = Fight(); var p = g.Player;
            Assert.That(ThienMonTran.GATE_TONG.Any(x => Dist(p, x) < 3), "khai chiến thì ra một trong hai lối của Quân Tống");
            Assert.That(p.Buffs.Any(b => b.Inv == true), "ra tiền tuyến được miễn sát thương");
            Assert.That(g.Allies.All(a => g.BfCamp(Points.SIDE_TONG) is var cp && Dist(a, cp) > ChienTruong.PEACE_R), "đồng đội cũng ra tiền tuyến");
        }

        [Test]
        public void PhaTranNhanVaCongDiem()
        {
            var g = Fight(); var t = g.Bf.Tmt; int i = 3; // Diệt Môn, sát lối ra Quân Tống
            Alone(g, ThienMonTran.EYES[i]); t.Tick = 0;
            Pinned(g, ThienMonTran.EYE_T + 0.3);
            Assert.AreEqual(Points.SIDE_TONG, t.Eye[i], "đứng một mình đủ 8 giây thì chiếm trận nhãn");
            Assert.AreEqual(1, t.MyEyes);
            double pts = g.Bf.PubMine; Assert.GreaterOrEqual(pts, ThienMonTran.EYE_PT, "phá trận nhãn được 5 điểm");
            Pinned(g, ThienMonTran.PT_TICK - t.Tick + 0.1);
            Assert.AreEqual(pts + ThienMonTran.EYE_TICK * g.TmtEyes(Points.SIDE_TONG), g.Bf.PubMine, 1e-9, "mỗi 15 giây mỗi trận nhãn thêm 5 điểm");
            Assert.AreEqual(0, g.Bf.PubTheirs, 1e-9);
        }

        [Test]
        public void CoNguoiPheKiaThiKhongPhaDuoc()
        {
            var g = Fight(); var t = g.Bf.Tmt; int i = 3;
            Alone(g, ThienMonTran.EYES[i]);
            var f = g.Mobs.First(m => m.Kind == "bf"); var at = PathFind.NearestFree(g.Map, ThienMonTran.EYES[i]);
            for (int k = 0; k < (ThienMonTran.EYE_T + 1) / DT; k++) { f.X = f.Px = at.X; f.Y = f.Py = at.Y; f.Hp = f.St.HpMax; Pinned(g, DT, f); }
            Assert.IsNull(t.Eye[i], "hai phe cùng đứng thì không ai phá được");
        }

        [Test]
        public void DaiTranKyHienO500VaDoatDuoc200()
        {
            var g = Fight(); var t = g.Bf.Tmt;
            Alone(g, ThienMonTran.FLAG_LIEU); g.Bf.PubMine = ThienMonTran.FLAG_AT; t.Tick = 0;
            Pinned(g, DT); Assert.IsTrue(t.Flags, "đạt 500 điểm thì Đại trận kỳ hiện");
            Pinned(g, ThienMonTran.FLAG_T + 0.3);
            Assert.IsTrue(t.FlagDown[1], "đứng ở kỳ Quân Liêu đủ 15 giây thì đoạt được");
            Assert.AreEqual(ThienMonTran.FLAG_AT + ThienMonTran.FLAG_PT, g.Bf.PubMine, 1e-9);
            Assert.AreEqual(1, t.MyFlags);
        }

        [Test]
        public void HaNguoiKhongCongDiemPhe()
        {
            var g = Fight(); var f = g.Mobs.First(m => m.Kind == "bf");
            Alone(g, ThienMonTran.MID); var at = PathFind.NearestFree(g.Map, ThienMonTran.MID); f.X = f.Px = at.X + 1; f.Y = f.Py = at.Y; f.Hp = 1; f.Buffs.Clear();
            g.Attack(f.Id);
            for (int k = 0; k < 5 / DT && g.Bf.MyKills == 0; k++) { if (f.Hp > 1) f.Hp = 1; Pinned(g, DT, f); }
            Assert.AreEqual(1, g.Bf.MyKills, "người chơi hạ được");
            Assert.AreEqual(0, g.Bf.PubMine, 1e-9, "Thiên Môn Trận không tính điểm theo mạng");
        }

        [Test]
        public void ThangO1000VaNhanThuong()
        {
            var g = Fight(); var c = g.C; var t = g.Bf.Tmt; double merit = c.Merit, xp = c.Xp + c.Lvl * 1e12;
            double hc = c.Mats[VanSuc.HUAN_CHUONG];
            for (int i = 0; i < 4; i++) t.Eye[i] = Points.SIDE_TONG; t.MyEyes = 1;
            g.Bf.PubMine = ThienMonTran.WIN_PT - ThienMonTran.EYE_TICK * 4; t.Tick = ThienMonTran.PT_TICK - DT / 2;
            g.Tick(DT); g.Events.Clear();
            Assert.IsNull(g.Bf, "đạt 1.000 điểm thì thắng ngay");
            Assert.AreNotEqual(ThienMonTran.MAP, g.Map.Def.Id, "về chỗ cũ");
            Assert.AreEqual(ThienMonTran.MERIT_WIN[0], c.Merit - merit, 1e-9, "quân công phe thắng 400");
            Assert.AreEqual(ThienMonTran.HC_WIN[0], c.Mats[VanSuc.HUAN_CHUONG] - hc, 1e-9, "Huân chương anh hùng phe thắng 2");
            Assert.AreEqual(ThienMonTran.MARK_WIN, c.Mats[ThienMonTran.K_MARK], 1e-9, "80 điểm Thiên Môn");
            Assert.Greater(c.Xp + c.Lvl * 1e12, xp, "có kinh nghiệm");
        }

        [Test]
        public void HetGioLaHoaNhanNhuThua()
        {
            var g = Fight(); var c = g.C; double merit = c.Merit, hc = c.Mats[VanSuc.HUAN_CHUONG];
            g.Bf.PubMine = 900; g.Bf.PubTheirs = 100; g.Bf.T = ThienMonTran.FIGHT;
            g.Tick(DT); g.Events.Clear(); Assert.IsNull(g.Bf);
            Assert.AreEqual(ThienMonTran.MERIT_LOSE[0], c.Merit - merit, 1e-9, "hết 40 phút là hòa, nhận như phe thua");
            Assert.AreEqual(ThienMonTran.HC_LOSE[0], c.Mats[VanSuc.HUAN_CHUONG] - hc, 1e-9);
            Assert.AreEqual(ThienMonTran.MARK_LOSE, c.Mats[ThienMonTran.K_MARK], 1e-9, "hòa nhận 50 điểm Thiên Môn như thua");
        }

        /// <summary>Dùng Quân Công Chương Đại thì điểm Thiên Môn nhân như quân công (thắng 80 × 2.000 / 400 = 400); đầy trần 20.000 thì dừng</summary>
        [Test]
        public void DiemThienMonNhanTheoQuanCongVaTran()
        {
            var g = Fight(); var c = g.C; var t = g.Bf.Tmt;
            c.Mats[LatVat.QC[2]] = 1; Assert.IsTrue(g.QcChoose(2)); c.Mats[ThienMonTran.K_MARK] = 100;
            for (int i = 0; i < 4; i++) t.Eye[i] = Points.SIDE_TONG;
            g.Bf.PubMine = ThienMonTran.WIN_PT - ThienMonTran.EYE_TICK * 4; t.Tick = ThienMonTran.PT_TICK - DT / 2;
            g.Tick(DT); g.Events.Clear(); Assert.IsNull(g.Bf);
            Assert.AreEqual(100 + 400, c.Mats[ThienMonTran.K_MARK], 1e-9);
            // Gần trần: chỉ cộng tới 20.000
            var g2 = Fight(); var c2 = g2.C; c2.Mats[ThienMonTran.K_MARK] = ThienMonTran.MARK_MAX - 30;
            g2.Bf.PubMine = 900; g2.Bf.PubTheirs = 100; g2.Bf.T = ThienMonTran.FIGHT;
            g2.Tick(DT); g2.Events.Clear(); Assert.IsNull(g2.Bf);
            Assert.AreEqual(ThienMonTran.MARK_MAX, c2.Mats[ThienMonTran.K_MARK], 1e-9);
        }

        [Test]
        public void ThoatGameGiuaTranVeThanh()
        {
            var g = Ready(); Assert.IsTrue(g.TmtSignUp(ThienMonTran.SIGNUP));
            var c2 = SaveFile.Parse(SaveFile.Serialize(g.C), g.C.Epoch); Assert.IsNotNull(c2);
            var g2 = new Game(c2, 3);
            Assert.AreEqual(World.HubOf(ThienMonTran.MAP), g2.Map.Def.Id, "nạp save đang ở Thiên Môn Trận phải về thành");
            Assert.IsNull(g2.Bf);
            Assert.AreEqual(ThienMonTran.DAILY - 1, g2.TmtTurns(), "thoát giữa trận vẫn mất lượt");
        }

        [Test]
        public void BotTuDiPhaTranNhan()
        {
            var g = Fight(); var t = g.Bf.Tmt;
            // Người chơi đứng ở hậu doanh giả làm người xem (máu dưới mức ra tiền tuyến), để chỉ bot hai phe đánh
            var p = g.Player; var cp = g.BfCamp(g.Bf.Side);
            for (int i = 0; i < 6 * 60 / DT && g.Bf != null; i++) { p.X = p.Px = cp.X; p.Y = p.Py = cp.Y; p.Hp = p.St.HpMax * 0.5; g.Tick(DT); g.Events.Clear(); }
            Assert.IsNotNull(g.Bf, "sáu phút đầu chưa phe nào đủ 1.000 điểm");
            Assert.That(t.Eye.Count(e => e != null) >= 2, "bot hai phe phải chiếm được trận nhãn: " + string.Join(",", t.Eye.Select(e => e ?? "-")));
            Assert.Greater(g.Bf.PubMine + g.Bf.PubTheirs, 50, "điểm phải lên");
            Assert.That(t.Eye.Contains(Points.SIDE_TONG) && t.Eye.Contains(Points.SIDE_LIEU), "mỗi phe giữ được ít nhất một trận nhãn: " + string.Join(",", t.Eye.Select(e => e ?? "-")));
        }
    }
}
