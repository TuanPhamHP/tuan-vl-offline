// Mục tiêu trận, vai, lệnh chỉ huy, nhịp trận, bot ở xa của trận Nhạn Môn Quan (docs/thiet-ke/chien-truong-bot.md, chủ dự án chốt 28/12/2026):
// khai chiến có lính, sĩ quan, tiễn tháp, ba hỏa pháo; người chơi hạ NPC được điểm như bot; hạ hết sĩ quan thì Tiên phong ra; ngưỡng điểm bức
// tướng; hạ Nguyên soái là thắng ngay; pháo đổi chủ rồi bắn; ngự đạo mở khi Tướng quân ra; vai theo hồ sơ; chỉ huy ra lệnh và bot làm theo;
// gom quân khi hồi sinh; bot ở xa đánh giản lược mà vẫn ra mạng.
using System;
using System.Collections.Generic;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class ChienTruongMucTests
    {
        const double DT = 0.05;
        [SetUp] public void Jx2World() => World.JX2_ONLY = true;
        [TearDown] public void Legacy() => World.JX2_ONLY = false;
        static void Run(Game g, double sec) { for (int i = 0; i < sec / DT && g.Bf != null; i++) { g.Tick(DT); g.Events.Clear(); } }
        static double Dist(Actor a, double x, double y) => Math.Sqrt((a.X - x) * (a.X - x) + (a.Y - y) * (a.Y - y));

        /// <summary>Người chơi cấp 60 Võ Đang Đạo Gia phe Tống đã vào trận, vừa khai chiến</summary>
        static Game Fight(int seed = 13)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Lvl = 60; c.Sect = "vodang"; c.Branch = "daogia"; c.Side = Points.SIDE_TONG;
            c.Skills = new JsMap<double> { [Skills.Basic("vodang", "daogia").Id] = 1 };
            var g = new Game(c, seed); g.Enter(World.HubOf(ChienTruong.MAP)); g.Refresh();
            Assert.IsTrue(g.EnterBattle(), g.BattleWhy());
            Run(g, ChienTruong.READY + 0.2); Assert.AreEqual("fight", g.Bf.Phase);
            return g;
        }

        static List<Game.BfNpc> Npcs(Game g, string side, int type) => g.BfNpcs.Where(n => n.Side == side && n.K.Type == type).ToList();

        /// <summary>
        /// Người chơi hạ actor t bằng đòn thường như bot đánh NPC: người chơi tới sát t (NPC đứng nguyên chỗ, không bị kéo ra khỏi dây buộc), t còn 1
        /// máu, người chơi tạm bất tử để NPC không hạ ngược; hỏa pháo gục là sinh lại ngay cho phe mới nên xét đổi chủ
        /// </summary>
        static void PlayerKill(Game g, Actor t)
        {
            var p = g.Player; var n = g.BfNpcs.FirstOrDefault(x => x.A == t); bool cannon = n?.K.Type == ChienTruongMuc.CANNON; string side0 = n?.Side;
            t.Hp = 1;
            // Luật trúng trượt mới (chủ dự án chốt 29/12/2026): người chơi cũng trượt theo né; thử đánh hạ nên đặt né của mục tiêu bằng 0
            t.St.DodgeR = 0;
            var at = PathFind.NearestFree(g.Map, new Pt(t.X + 0.9, t.Y)) ?? new Pt(t.X, t.Y); p.X = p.Px = at.X; p.Y = p.Py = at.Y; p.Path = new List<Pt>();
            if (!p.Buffs.Exists(b => b.Id == "test_inv")) p.Buffs.Add(new Buff { Id = "test_inv", Name = "Thử", T = 1e6, Dur = 1e6, Good = true, Inv = true });
            g.Attack(t.Id);
            bool done = false;
            for (int i = 0; i < 6 / DT && !done && g.Bf != null; i++)
            {
                if (g.Order == null) g.Attack(t.Id);
                t.Hp = Math.Min(t.Hp, 1); g.Tick(DT); g.Events.Clear();
                done = cannon ? n.Side != side0 : t.Hp <= 0;
            }
            Assert.IsTrue(done, t.Name + " chưa gục");
        }

        /// <summary>Đưa người chơi ra khỏi hậu doanh tới một chỗ trống gần thôn giữa</summary>
        static void Out(Game g)
        {
            var p = g.Player; var at = PathFind.NearestFree(g.Map, new Pt(ChienTruong.MID.X - 10, ChienTruong.MID.Y + 10)) ?? ChienTruong.MID;
            p.X = p.Px = at.X; p.Y = p.Py = at.Y; p.Path = new List<Pt>();
            // Tạm bất tử để không gục rồi dậy ở hậu doanh giữa lúc đo
            if (!p.Buffs.Exists(b => b.Id == "test_inv")) p.Buffs.Add(new Buff { Id = "test_inv", Name = "Thử", T = 1e6, Dur = 1e6, Good = true, Inv = true });
        }

        [Test]
        public void KhaiChienCoLinhTuongPhao()
        {
            var g = Fight(); var b = g.Bf;
            foreach (var side in new[] { Points.SIDE_TONG, Points.SIDE_LIEU })
            {
                Assert.AreEqual(ChienTruongMuc.SOLDIER_N, Npcs(g, side, ChienTruongMuc.SOLDIER).Count, side + ": lính");
                Assert.AreEqual(ChienTruongMuc.LOOEY_N, Npcs(g, side, ChienTruongMuc.LOOEY).Count, side + ": Hiệu úy");
                Assert.AreEqual(ChienTruongMuc.CAPTAIN_N, Npcs(g, side, ChienTruongMuc.CAPTAIN).Count, side + ": Đô thống");
                Assert.AreEqual(2, Npcs(g, side, ChienTruongMuc.TOWER).Count, side + ": tiễn tháp");
                Assert.AreEqual(0, Npcs(g, side, ChienTruongMuc.PIONEER).Count, side + ": chưa có Tiên phong");
                Assert.IsFalse(g.BfRoadOpen(side), side + ": ngự đạo còn chặn");
            }
            Assert.IsNull(g.BfCannonSide(0), "pháo giữa chưa ai chiếm"); Assert.AreEqual(Points.SIDE_TONG, g.BfCannonSide(1)); Assert.AreEqual(Points.SIDE_LIEU, g.BfCannonSide(2));
            // NPC phe địch nằm trong Mobs (người chơi đánh được), NPC phe ta không; pháo giữa đánh được
            Assert.IsTrue(g.BfNpcs.Where(n => n.Side == b.Foe).All(n => g.Mobs.Contains(n.A)));
            Assert.IsTrue(g.BfNpcs.Where(n => n.Side == b.Side).All(n => !g.Mobs.Contains(n.A) && g.BfNpcMine.Contains(n.A)));
            Assert.IsTrue(g.Mobs.Contains(g.BfNpcs.First(n => n.K.Type == ChienTruongMuc.CANNON && n.Slot == 0).A));
            // Máu theo bảng mẫu server chia 10
            Assert.AreEqual(5000, Npcs(g, b.Foe, ChienTruongMuc.SOLDIER)[0].A.St.HpMax, 1e-6);
            Assert.AreEqual(200000, Npcs(g, b.Foe, ChienTruongMuc.CAPTAIN)[0].A.St.HpMax, 1e-6);
            // Ngự đạo chặn: đường đi qua dải trap dài hơn hẳn (hay không có) so với lúc mở
            var seg = ChienTruongMuc.RoadOf(Points.SIDE_TONG); double mx = (seg[0].X + seg[1].X) / 2, my = (seg[0].Y + seg[1].Y) / 2;
            Assert.IsTrue(g.Map.Block[(int)Math.Floor(my) * g.Map.N + (int)Math.Floor(mx)] == 1, "giữa dải ngự đạo phải là ô chặn");
        }

        [Test]
        public void NguoiChoiHaNpcDuocDiemNhuBot()
        {
            var g = Fight(); var b = g.Bf; Out(g);
            double pts = b.Pts, pub = b.PubMine;
            PlayerKill(g, Npcs(g, b.Foe, ChienTruongMuc.SOLDIER)[0].A);
            Assert.AreEqual(pts + 1, b.Pts, 1e-9, "hạ lính được 1 điểm cá nhân (tKillNpcPoint)");
            Assert.AreEqual(pub + 1, b.PubMine, 1e-9, "phe được 1 điểm công cộng");
            PlayerKill(g, Npcs(g, b.Foe, ChienTruongMuc.CAPTAIN)[0].A);
            Assert.AreEqual(pts + 4, b.Pts, 1e-9, "hạ Đô thống được 3 điểm");
            // Lính gục sinh lại ở mốc 3 phút giao chiến
            var s0 = Npcs(g, b.Foe, ChienTruongMuc.SOLDIER)[0];
            Run(g, ChienTruongMuc.SOLDIER_RESPAWN - b.T + 1);
            Assert.Greater(s0.A.Hp, 0, "lính phải sinh lại ở mốc 3 phút");
        }

        [Test]
        public void HaHetSiQuanThiTienPhongRa()
        {
            var g = Fight(); var b = g.Bf; Out(g);
            foreach (var n in Npcs(g, b.Foe, ChienTruongMuc.LOOEY).Concat(Npcs(g, b.Foe, ChienTruongMuc.CAPTAIN))) PlayerKill(g, n.A);
            Run(g, 0.2);
            Assert.AreEqual(1, b.Stage[b.Foe == Points.SIDE_LIEU ? 1 : 0], "hết Hiệu úy, Đô thống thì Tiên phong phe đó ra");
            Assert.AreEqual(1, Npcs(g, b.Foe, ChienTruongMuc.PIONEER).Count(n => n.A.Hp > 0));
            Assert.IsTrue(Npcs(g, b.Foe, ChienTruongMuc.LOOEY).All(n => n.A.Hp > 0), "Tiên phong ra thì Hiệu úy đã gục sống lại");
            Assert.IsNotNull(g.BfGeneralOf(b.Foe));
        }

        [Test]
        public void NguongDiemBucTuongVaHaNguyenSoaiThangNgay()
        {
            var g = Fight(); var b = g.Bf; Out(g); int fi = b.Foe == Points.SIDE_LIEU ? 1 : 0;
            // Điểm công cộng phe ta vượt 400 lần số người phe địch: mỗi lần hạ NPC xét ngưỡng một bậc (Judge_State_By_Point)
            b.PubMine = ChienTruong.FOE_N * 400 + 10;
            for (int i = 0; i < 3; i++) { PlayerKill(g, Npcs(g, b.Foe, ChienTruongMuc.SOLDIER).First(n => n.A.Hp > 0).A); Run(g, 0.2); }
            Assert.AreEqual(3, b.Stage[fi], "ba lần ghi điểm vượt ngưỡng thì Nguyên soái phe địch ra");
            var ms = Npcs(g, b.Foe, ChienTruongMuc.MARSHAL).Single();
            Assert.AreEqual(150000000, ms.A.St.HpMax, 1e-6);
            Assert.IsTrue(g.BfRoadOpen(b.Foe), "Tướng quân ra thì ngự đạo phe đó mở");
            // Người chơi hạ Nguyên soái (tới sát, còn 1 máu, người chơi tạm bất tử); trận hết ngay trong nhịp hạ hay nhịp sau
            // Né của Nguyên soái bằng 0 như PlayerKill (luật trúng trượt 29/12/2026): hậu doanh địch ngay cạnh, trượt vài đòn là bị khống chế hết giờ
            bool won = false; var p = g.Player; ms.A.Hp = 1; ms.A.St.DodgeR = 0;
            var at = PathFind.NearestFree(g.Map, new Pt(ms.A.X + 0.9, ms.A.Y)) ?? new Pt(ms.A.X, ms.A.Y); p.X = p.Px = at.X; p.Y = p.Py = at.Y; p.Path = new List<Pt>();
            g.Attack(ms.A.Id);
            for (int i = 0; i < 6 / DT && g.Bf != null; i++)
            {
                if (g.Order == null) g.Attack(ms.A.Id);
                // Bot phe địch đứng trong hậu doanh của chúng (vùng hòa bình, không đánh được): Nguyên soái chỉ cách hậu doanh địch 10 ô đường đi,
                // bot vừa dậy khống chế người chơi liên tục thì không xét được luật hạ Nguyên soái thắng ngay
                foreach (var f in g.Mobs.Where(m => m.Kind == "bf").ToList()) { var cp = ChienTruong.CampOf(b.Foe); f.X = f.Px = cp.X; f.Y = f.Py = cp.Y; f.Path = new List<Pt>(); }
                ms.A.Hp = Math.Min(ms.A.Hp, 1); g.Tick(DT);
                foreach (var e in g.Events) if (e is LogEvent l && l.Text.StartsWith("Chiến trường kết thúc", StringComparison.Ordinal)) won = l.Text.Contains("thắng");
                g.Events.Clear();
            }
            Assert.IsNull(g.Bf, "hạ Nguyên soái là hết trận ngay");
            Assert.IsTrue(won, "phe hạ Nguyên soái thắng");
        }

        [Test]
        public void PhaoDoiChuRoiBanNguoiPheKhac()
        {
            var g = Fight(); var b = g.Bf;
            var mid = g.BfNpcs.First(n => n.K.Type == ChienTruongMuc.CANNON && n.Slot == 0);
            PlayerKill(g, mid.A); Run(g, 0.2);
            Assert.AreEqual(b.Side, g.BfCannonSide(0), "người chơi hạ pháo giữa thì pháo về phe ta");
            Assert.Greater(mid.A.Hp, 0, "pháo sinh lại đầy máu cho phe mới");
            Assert.IsTrue(g.BfNpcMine.Contains(mid.A) && !g.Mobs.Contains(mid.A), "pháo phe ta không nằm trong Mobs");
            // Một bot phe địch nhánh trúng 100% đứng trong tầm, ngoài hậu doanh: mỗi 10 giây mất thẳng 1.000 hay 600 máu
            var f = g.Mobs.First(m => m.Kind == "bf" && m.Hp > 0);
            void Pin() { var at = PathFind.NearestFree(g.Map, new Pt(mid.A.X + 3, mid.A.Y + 3)); f.X = f.Px = at.X; f.Y = f.Py = at.Y; f.Path = new List<Pt>(); f.Hp = f.St.HpMax; }
            Pin(); double hp0 = f.Hp; bool hit = false;
            for (int i = 0; i < 11 / DT && !hit; i++) { Pin(); double before = f.Hp; g.Tick(DT); g.Events.Clear(); if (f.Hp < before - 500 && f.Hp > 0) hit = true; }
            var h = ChienTruongMuc.RouteHurt(g.AllyChar(f)?.Branch);
            if (h.p >= 1) Assert.IsTrue(hit, "pháo phải bắn bot phe địch trong tầm");
        }

        [Test]
        public void VaiTheoHoSoKhongCoTreoMay()
        {
            var g = Fight();
            foreach (var side in new[] { g.Allies.Where(a => g.PkMindOf(a) != null).ToList(), g.Mobs.Where(m => m.Kind == "bf").ToList() })
            {
                var roles = side.Select(a => g.BfRoleOf(a)).ToList();
                Assert.IsTrue(roles.All(r => r >= BfAi.R_VANGUARD && r <= BfAi.R_FARM), "mọi bot có một trong 5 vai");
                for (int r = 0; r < 5; r++) TestContext.WriteLine($"{BfAi.ROLE_NAME[r]}: {roles.Count(x => x == r)}");
                Assert.GreaterOrEqual(roles.Count(r => r == BfAi.R_VANGUARD), (int)Math.Round(side.Count * 0.28) - 1);
                Assert.GreaterOrEqual(roles.Count(r => r == BfAi.R_FARM), 2);
                // Hỗ trợ chỉ là nhánh hỗ trợ
                Assert.IsTrue(side.Where(a => g.BfRoleOf(a) == BfAi.R_SUPPORT).All(a => Bots.SUPPORT.Contains(g.AllyDef(a).Branch)));
            }
        }

        [Test]
        public void ChiHuyRaLenhDanhTuongBotKeoToi()
        {
            var g = Fight(); var b = g.Bf; Out(g);
            foreach (var n in Npcs(g, b.Foe, ChienTruongMuc.LOOEY).Concat(Npcs(g, b.Foe, ChienTruongMuc.CAPTAIN))) PlayerKill(g, n.A);
            Run(g, 0.2); var gen = g.BfGeneralOf(b.Foe); Assert.IsNotNull(gen);
            // Tiên phong 2 triệu máu: cả phe dồn kịp nên chỉ huy ra lệnh dồn đánh tướng; bot (trừ hỗ trợ) kéo về phía tướng
            var bots = g.Allies.Where(a => g.PkMindOf(a) != null && g.BfRoleOf(a) != BfAi.R_SUPPORT && a.Hp > 0).ToList();
            double d0 = bots.Average(a => Dist(a, gen.X, gen.Y));
            Run(g, 2);
            var cmd = g.BfCmdOf(true); Assert.AreEqual("danh_tuong", cmd.Kind, "tướng địch ra thì chỉ huy phe ta ra lệnh dồn đánh tướng");
            Assert.AreEqual(gen.Id, cmd.Target);
            // Đo lúc gần nhất trong 25 giây: đường tới tướng có thể qua chỗ phe địch đông hơn đang giữ, bot gục rồi dậy ở hậu doanh nên đo cuối
            // cửa sổ thì không còn thấy đã kéo tới
            double best = double.MaxValue;
            for (int i = 0; i < 25 && gen.Hp > 0; i++)
            {
                Run(g, 1); var alive = bots.Where(a => a.Hp > 0).ToList();
                if (alive.Count > 0) best = Math.Min(best, alive.Average(a => Dist(a, gen.X, gen.Y)));
            }
            if (gen.Hp > 0) Assert.Less(best, d0 - 5, "bot phải kéo về phía tướng địch");
        }

        [Test]
        public void GomQuanKhiHoiSinh()
        {
            // Người chơi ra khỏi hậu doanh để hậu doanh vắng: bot vừa dậy phải chờ, chưa đủ người thì không ra ngay
            var g = Fight(); var al = g.Allies.First(a => g.PkMindOf(a) != null);
            Run(g, 30); Out(g);
            al.Hp = 0; g.Tick(DT); g.Events.Clear();
            // Xét ngay nhịp vừa dậy: người rút về hồi đầy rồi đi ra làm số người trong hậu doanh đổi liên tục, đo trễ thì không còn khớp lúc bot quyết
            for (int i = 0; i < (ChienTruong.REVIVE + 1) / DT && al.Hp <= 0; i++) Run(g, DT);
            Assert.Greater(al.Hp, 0, "đã hồi sinh");
            var cp = ChienTruong.CampOf(g.Bf.Side);
            // Người đã hồi đầy trong hậu doanh, kể cả người chơi đứng ở đó (BfGather đếm như vậy)
            int inCamp = g.Allies.Count(a => a != al && a.Hp >= a.St.HpMax * ChienTruong.BACK_AT && Dist(a, cp.X, cp.Y) < ChienTruong.PEACE_R)
                + (g.Dead || Dist(g.Player, cp.X, cp.Y) >= ChienTruong.PEACE_R ? 0 : 1);
            if (inCamp < BfAi.GATHER_N - 1)
            {
                Assert.IsTrue(g.BfGathering(al), "vừa dậy mà chưa đủ người thì chờ gom quân");
                // Còn chờ gom quân thì đứng trong hậu doanh; đồng đội rút về đủ số (thuốc PK giãn cách 180 giây nên bot hết bình rút sớm hơn) thì
                // thôi chờ, ra trận cùng lúc
                for (int i = 0; i < (int)(5 / DT) && g.BfGathering(al); i++) { Run(g, DT); Assert.Less(Dist(al, cp.X, cp.Y), ChienTruong.PEACE_R, "đang chờ gom quân thì đứng trong hậu doanh"); }
                Run(g, BfAi.GATHER_RALLY + 1); Assert.IsFalse(g.BfGathering(al), "chờ quá lâu thì ra trận");
            }
        }

        [Test]
        public void BotXaDanhGianLuocVanRaMang()
        {
            // Người chơi đứng ở hậu doanh: giao tranh ở thôn giữa cách xa người chơi, bot đánh giản lược mà hai phe vẫn hạ được người
            var g = Fight(); Run(g, 150);
            Assert.Greater(g.BfFarHits, 0, "có lượt đánh giản lược");
            Assert.Greater(g.Bf.Mine + g.Bf.Theirs, 5, "giao tranh ở xa vẫn ra mạng");
        }

        [Test]
        public void BotDuongGiaThuongKyTungChieuLuot()
        {
            // Phiên chính giao 28/12/2026 (Game.BotDash.cs): bot chiến trường Dương Gia Thương Kỵ (jx17) tung được Bôn Lang Thương jx724, Đảo Hải
            // Thương jx729 khi đánh. Tìm một trận có bot nhánh đó, tắt giản lược để mọi bot đánh bằng đòn thật
            Game g = null; List<Actor> ky = null;
            for (int seed = 13; seed < 40 && (ky == null || ky.Count == 0); seed++)
            {
                g = Fight(seed); g.BfFarOn = false;
                ky = g.Allies.Concat(g.Mobs.Where(m => m.Kind == "bf")).Where(a => g.AllyChar(a)?.Branch == "jx17").ToList();
            }
            Assert.Greater(ky.Count, 0, "không trận nào có bot Dương Gia Thương Kỵ");
            var seen = new HashSet<string>(); var last = new Dictionary<double, int>();
            for (int i = 0; i < 240 / DT && g.Bf != null && !(seen.Contains("jx724") || seen.Contains("jx729")); i++)
            {
                g.Tick(DT); g.Events.Clear();
                foreach (var a in ky)
                {
                    int n = g.AllyCastN(a, out var sk); if (last.TryGetValue(a.Id, out var n0) && n != n0 && sk != null) seen.Add(sk);
                    last[a.Id] = n;
                }
            }
            TestContext.WriteLine("chiêu đã tung: " + string.Join(", ", seen));
            Assert.IsTrue(seen.Contains("jx724") || seen.Contains("jx729"), "bot Thương Kỵ phải tung Bôn Lang Thương hay Đảo Hải Thương");
        }

        /// <summary>Bộ đo thời gian xử lý trận mỗi nhịp (chủ dự án giao 28/12/2026): bật, tắt tính giản lược cho bot ở xa, cùng hạt giống</summary>
        [Test, Explicit]
        public void DoThoiGianMoiNhip()
        {
            foreach (var far in new[] { false, true, false, true })
            {
                var g = Fight(); g.BfFarOn = far; var sw = new System.Diagnostics.Stopwatch(); int n = 0;
                for (int i = 0; i < 180 / DT && g.Bf != null; i++) { sw.Start(); g.Tick(DT); sw.Stop(); g.Events.Clear(); n++; }
                TestContext.WriteLine($"giản lược {(far ? "bật" : "tắt")}: {sw.Elapsed.TotalMilliseconds / n:0.000} ms mỗi nhịp, {n} nhịp, hạ {g.Bf?.Mine}:{g.Bf?.Theirs}, đánh giản lược {g.BfFarHits}");
            }
        }
    }
}
