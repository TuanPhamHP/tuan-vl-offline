// Lớp chiến thuật chiến trường của bộ não PK chung (Sim/Game.ChienTruong.Brain.cs, docs/thiet-ke/pk-ai.md mục 5): bot hai phe dựng như người
// chơi cùng cấp, có bộ não chung; đòn vùng của phe địch trúng đồng đội; chọn mục tiêu dồn người yếu, che đồng đội máu thấp; máu thấp thì rút
// về hậu doanh; chưa thấy địch thì giữ thôn giữa thay vì kéo một mình lên hậu doanh địch.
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
    public class ChienTruongAiTests
    {
        const double DT = 0.05;
        [SetUp] public void Jx2World() => World.JX2_ONLY = true;
        [TearDown] public void Legacy() => World.JX2_ONLY = false;
        static void Run(Game g, double sec) { for (int i = 0; i < sec / DT; i++) { g.Tick(DT); g.Events.Clear(); } }
        static double Dist(Actor a, double x, double y) => Math.Sqrt((a.X - x) * (a.X - x) + (a.Y - y) * (a.Y - y));

        /// <summary>Người chơi cấp 60 Võ Đang Đạo Gia phe Tống đã vào trận, qua giai đoạn chuẩn bị</summary>
        static Game Fight()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Lvl = 60; c.Sect = "vodang"; c.Branch = "daogia"; c.Side = Points.SIDE_TONG;
            c.Skills = new JsMap<double> { [Skills.Basic("vodang", "daogia").Id] = 1 };
            var g = new Game(c, 13); g.Enter(World.HubOf(ChienTruong.MAP)); g.Refresh();
            Assert.IsTrue(g.EnterBattle(), g.BattleWhy());
            Run(g, ChienTruong.READY + 0.2); Assert.AreEqual("fight", g.Bf.Phase);
            return g;
        }

        static List<Actor> Foes(Game g) => g.Mobs.Where(m => m.Kind == "bf").ToList();
        /// <summary>
        /// Đồng đội vai thủ (Data/BfAi.cs R_GUARD, chủ dự án chốt vai 28/12/2026): vai này không cộng điểm khi nhắm người, giữ thôn giữa khi chưa
        /// thấy địch, nên các test chấm mục tiêu, giữ thôn giữa của lớp chiến thuật đội dùng vai này cho khỏi lẫn phần theo vai
        /// </summary>
        static Actor Guard(Game g, int skip = 0) => g.Allies.Where(a => g.BfRoleOf(a) == BfAi.R_GUARD).Skip(skip).First();

        /// <summary>Dồn mọi người khác về hậu doanh của phe mình (vùng hòa bình), để dựng thế trận nhỏ ở thôn giữa</summary>
        static void Clear(Game g, params Actor[] keep)
        {
            foreach (var a in g.Allies.Concat(Foes(g)).Concat(new[] { g.Player }))
            {
                if (keep.Contains(a)) continue;
                var cp = ChienTruong.CampOf(a.Kind == "bf" ? g.Bf.Foe : g.Bf.Side); a.X = a.Px = cp.X; a.Y = a.Py = cp.Y; a.Path = new List<Pt>();
            }
        }

        static void Put(Game g, Actor a, double dx, double dy)
        {
            var mid = ChienTruong.MID; var at = PathFind.NearestFree(g.Map, new Pt(mid.X + dx, mid.Y + dy)) ?? new Pt(mid.X + dx, mid.Y + dy);
            a.X = a.Px = at.X; a.Y = a.Py = at.Y; a.Path = new List<Pt>();
        }

        static bool Sees(Game g, Actor a, Actor b) => PathFind.ClearLine(g.Map, new Pt(a.X, a.Y), new Pt(b.X, b.Y), 0.05);

        /// <summary>Đặt b, c cách đều a (lệch dx, ±dy quanh thôn giữa) ở chỗ cả hai có đường nhìn tới a; thôn giữa có nhà che nên thử vài chỗ</summary>
        static void PutPair(Game g, Actor a, Actor b, Actor c)
        {
            foreach (var (dx, dy) in new[] { (4.0, 2.0), (-4.0, 2.0), (2.0, 4.0), (2.0, -4.0), (3.0, 1.5), (-3.0, 1.5), (5.0, 2.5), (-5.0, 2.5) })
            {
                Put(g, a, 0, 0); Put(g, b, dx, dy); Put(g, c, dx, -dy);
                if (Sees(g, a, b) && Sees(g, a, c)) return;
                Put(g, b, dy, dx); Put(g, c, -dy, dx);
                if (Sees(g, a, b) && Sees(g, a, c)) return;
            }
            Assert.Fail("không tìm được chỗ đứng có đường nhìn quanh thôn giữa");
        }

        [Test]
        public void BotHaiPheDungNhuNguoiChoi()
        {
            // Bot hai phe là nhân vật đầy đủ (Chars.BuildFighter) có bộ não chung; đồng đội đứng về phe người chơi
            var g = Fight();
            bool HasBranch(Actor a) => !string.IsNullOrEmpty(g.AllyDef(a)?.Branch);
            Assert.Greater(g.Allies.Count(HasBranch), 15);
            Assert.IsTrue(g.Allies.Where(HasBranch).All(a => g.PkMindOf(a)?.Char != null && g.PkMindOf(a).Ally), "đồng đội có bộ não, đứng phe người chơi");
            Assert.IsTrue(Foes(g).Where(HasBranch).All(a => g.PkMindOf(a)?.Char != null && !g.PkMindOf(a).Ally), "bot phe địch có bộ não");
            if (Jx2Items.Loaded) Assert.IsTrue(Foes(g).Exists(a => g.PkMindOf(a).Char.Equip.Values().Exists(it => it?.T != null && Jx2Items.Get(it.T)?.Line == "sm")), "mặc đồ bộ sư môn");
        }

        [Test]
        public void VungCuaDichTrungDongDoi()
        {
            // Vùng chiêu của bot phe địch (Friendly = false) trúng cả đồng đội của người chơi, không chỉ người chơi
            var g = Fight(); var al = g.Allies[0]; var f = Foes(g)[0]; Clear(g, al, f); Put(g, al, 0, 0); Put(g, f, 12, 0);
            double hp0 = al.Hp; var sd = Skills.At(Skills.SKILL[Skills.Basic(g.PkMindOf(f).Char.Sect, g.PkMindOf(f).Char.Branch).Id], 1);
            g.Zones.Add(new Zone { Id = 9e8, X = al.X, Y = al.Y, R = 2, T = 0, Dur = 1.5, Every = 0.25, Next = 0, Owner = f.Id, Skill = sd, Coef = 1, Friendly = false });
            // Giữ đồng đội đứng yên trong vùng (không cho né ra), chỉ xét vùng có trúng hay không
            // Chiêu cấp 1 vào người cấp 60 chỉ ăn 1 máu và hồi lại ngay trong nhịp sau, nên xét máu thấp nhất trong lúc đứng trong vùng
            double x0 = al.X, y0 = al.Y, lo = hp0;
            for (int i = 0; i < 20; i++) { al.X = al.Px = x0; al.Y = al.Py = y0; al.Path = new List<Pt>(); g.Tick(DT); g.Events.Clear(); lo = Math.Min(lo, al.Hp); }
            Assert.Less(lo, hp0, "đồng đội trong vùng của địch phải mất máu");
        }

        [Test]
        public void ToaiKimCuaDichNoTrungCaDongDoi()
        {
            // Chủ dự án 28/12/2026: cơ chế chiêu không phân biệt người chơi thật hay ảo. Toái Kim Tiễn của bot phe địch trúng người chơi thì nổ,
            // đồng đội đứng 1,2 ô cạnh người chơi cũng ăn đòn (SkillDef.Blast, Game.ProjBlast)
            var g = Fight(); var p = g.Player; var al = g.Allies[0]; var f = Foes(g)[0]; Clear(g, p, al, f); Put(g, p, 0, 0); Put(g, f, 10, 0);
            al.X = al.Px = p.X; al.Y = al.Py = p.Y + 1.2; al.Path = new List<Pt>();
            var sd = Skills.At(Skills.SKILL["jx741"], 8); Assert.AreEqual(2, sd.Blast.Value, 1e-9);
            double x0 = al.X, y0 = al.Y;
            var q = new Projectile { Id = 9e8, X = p.X + 1.5, Y = p.Y, Vx = -Skills.ProjV(sd), Vy = 0, Left = 4, Owner = f.Id, Skill = sd, Coef = sd.Coef, R = 0.6,
                Push = sd.Push ?? 0, Hit = new List<double>(), Friendly = false, Color = sd.Color };
            g.Projs.Add(q);
            // Giữ đồng đội đứng yên tới lúc nổ (bộ não chiến trường có lúc né đạn), chỉ xét vụ nổ có trúng hay không
            for (int i = 0; i < 10 && g.Projs.Contains(q); i++) { al.X = al.Px = x0; al.Y = al.Py = y0; al.Path = new List<Pt>(); g.Tick(DT); g.Events.Clear(); }
            Assert.IsTrue(q.Hit.Contains(p.Id), "đạn của địch trúng người chơi"); Assert.IsTrue(q.Hit.Contains(al.Id), "đồng đội trong 2 ô quanh chỗ nổ cũng ăn đòn");
            Assert.Greater(Dist(al, x0, y0), 0.5, "đồng đội bị đẩy lùi ra xa tâm nổ");
        }

        [Test]
        public void DonNguoiYeuVaCheDongDoiMauThap()
        {
            // Một đồng đội ở thôn giữa, hai bot địch cách đều: dồn kẻ máu thấp. Rồi một đồng đội khác máu thấp bị kẻ thứ ba đánh: quay sang che
            // Thế trận dựng ở thôn giữa, xa người chơi đứng ở hậu doanh: tắt tính giản lược của bot ở xa (C5) để xét đúng lớp chọn mục tiêu
            var g = Fight(); g.BfFarOn = false; var al = Guard(g); var fs = Foes(g); var f1 = fs[0]; var f2 = fs[1];
            Clear(g, al, f1, f2); PutPair(g, al, f1, f2); f1.Hp = f1.St.HpMax * 0.2;
            // Mục tiêu chọn trước khi dựng thế (lúc còn ở hậu doanh) bỏ đi, cân nhắc lại ngay
            var k = g.PkMindOf(al); k.Target = 0; k.PickAt = 0;
            for (int i = 0; i < 3; i++) { f1.Hp = f1.St.HpMax * 0.2; g.Tick(DT); g.Events.Clear(); }
            Assert.AreEqual(f1.Id, k.Target, "dồn kẻ địch máu thấp");

            var g2 = Fight(); g2.BfFarOn = false; var a1 = Guard(g2); var a2 = g2.Allies.First(x => x != a1); var fs2 = Foes(g2); var near = fs2[0]; var hunter = fs2[1];
            Clear(g2, a1, a2, near, hunter); Put(g2, a1, 0, 0); Put(g2, near, 3, 0); Put(g2, a2, -5, 3); Put(g2, hunter, -6, 4);
            a2.Hp = a2.St.HpMax * 0.25; var kh = g2.PkMindOf(hunter); var k1 = g2.PkMindOf(a1); k1.Target = 0; k1.PickAt = 0;
            bool peel = false;
            for (int i = 0; i < 40 && !peel; i++)
            {
                kh.Target = a2.Id; hunter.Target = a2.Id; a2.Hp = a2.St.HpMax * 0.25;
                g2.Tick(DT); g2.Events.Clear(); peel = k1.Target == hunter.Id;
            }
            Assert.IsTrue(peel, "che đồng đội máu thấp: đánh kẻ đang đánh người đó dù kẻ khác đứng gần hơn");
            Assert.Greater(k1.Peels, 0);
        }

        [Test]
        public void DaDuNguoiDonThiChiaLua()
        {
            // Mười đồng đội đang nhắm kẻ địch máu thấp (đủ người dồn là 4): bot thứ mười một chọn kẻ địch còn lại đứng cách đều, không dồn thêm.
            // Chỉ còn một kẻ địch trong tầm thì vẫn dồn kẻ đó
            var g = Fight(); g.BfFarOn = false; var al = Guard(g); var mates = g.Allies.Where(x => x != al).Take(10).ToArray(); var fs = Foes(g); var f1 = fs[0]; var f2 = fs[1];
            Clear(g, mates.Concat(new[] { al, f1, f2 }).ToArray()); PutPair(g, al, f1, f2);
            for (int i = 0; i < mates.Length; i++)
            {
                var m = mates[i]; m.X = m.Px = al.X; m.Y = m.Py = al.Y; m.Path = new List<Pt>();
                var km = g.PkMindOf(m); km.Target = f1.Id; km.PickAt = 1e9;
            }
            var k = g.PkMindOf(al); k.Target = 0; k.PickAt = 0;
            f1.Hp = f1.St.HpMax * 0.2; g.Tick(DT); g.Events.Clear();
            Assert.AreEqual(10, mates.Count(m => g.BfAimOf(m) == f1.Id), "mười đồng đội vẫn nhắm kẻ máu thấp");
            Assert.AreEqual(f2.Id, k.Target, "đã đủ người dồn thì chọn kẻ khác");

            // Kẻ còn lại về hậu doanh của nó: không còn chọn khác, dồn kẻ máu thấp
            var cp = ChienTruong.CampOf(g.Bf.Foe); f2.X = f2.Px = cp.X; f2.Y = f2.Py = cp.Y; f2.Path = new List<Pt>(); k.PickAt = 0;
            f1.Hp = f1.St.HpMax * 0.2; g.Tick(DT); g.Events.Clear();
            Assert.AreEqual(f1.Id, k.Target, "chỉ còn một kẻ trong tầm thì vẫn dồn");
        }

        [Test]
        public void AutoNguoiChoiRaTranNhuBotPheTa()
        {
            // Auto của người chơi (chủ dự án chốt 27/12/2026): khai chiến thì rời hậu doanh tới thôn giữa, thấy địch thì đánh, máu thấp hết bình
            // thì rút về hậu doanh
            var g = Fight(); var p = g.Player; var bot = new Bot.Bot(g); bot.Start();
            var mid = ChienTruong.MID; var cp = ChienTruong.CampOf(g.Bf.Side);
            var keep = new List<Actor> { p }; keep.AddRange(g.Allies);
            double d0 = Dist(p, mid.X, mid.Y);
            for (int i = 0; i < 6 / DT; i++) { Clear(g, keep.ToArray()); bot.Tick(DT); g.Tick(DT); g.Events.Clear(); }
            Assert.Less(Dist(p, mid.X, mid.Y), d0 - 10, "rời hậu doanh đi tới thôn giữa");

            var f = Foes(g)[0]; Clear(g, p, f); PutPair(g, p, f, Foes(g)[1]); var f2 = Foes(g)[1]; var fc = ChienTruong.CampOf(g.Bf.Foe); f2.X = f2.Px = fc.X; f2.Y = f2.Py = fc.Y;
            bool hit = false;
            for (int i = 0; i < 40 && !hit; i++) { bot.Tick(DT); g.Tick(DT); g.Events.Clear(); hit = g.Order?.Target == f.Id || f.Hp < f.St.HpMax; }
            Assert.IsTrue(hit, "thấy địch thì đánh");

            Clear(g, p); Put(g, p, 0, 0);
            for (int t = 0; t < g.C.Pots["hp"].Count; t++) g.C.Pots["hp"][t] = 0;
            p.Hp = p.St.HpMax * 0.15; double dc = Dist(p, cp.X, cp.Y);
            for (int i = 0; i < 4 / DT; i++) { Clear(g, p); bot.Tick(DT); g.Tick(DT); g.Events.Clear(); }
            Assert.Less(Dist(p, cp.X, cp.Y), dc - 3, "máu thấp hết bình thì rút về hậu doanh");
        }

        [Test]
        public void NguoiChoiGucThiBotDichVanNhanDuSatThuong()
        {
            // Người chơi gục khi bot phe địch đang nhắm mình: bot không bị gắn Returning như quái về chỗ (trước 27/12/2026 nó chỉ nhận 20% sát thương
            // tới hết trận, nên người chơi ra trận là phe ta thua)
            var g = Fight(); var p = g.Player; var f = Foes(g)[0]; Clear(g, p, f); Put(g, p, 0, 0); Put(g, f, 2, 0);
            g.PkMindOf(f).Target = p.Id; f.Target = p.Id; p.Hp = 1;
            var sd = Skills.At(Skills.SKILL[Skills.Basic(g.PkMindOf(f).Char.Sect, g.PkMindOf(f).Char.Branch).Id], 1);
            g.Zones.Add(new Zone { Id = 9e8, X = p.X, Y = p.Y, R = 2, T = 0, Dur = 1.5, Every = 0.25, Next = 0, Owner = f.Id, Skill = sd, Coef = 1, Friendly = false });
            for (int i = 0; i < 20 && !g.Dead; i++) { g.Tick(DT); g.Events.Clear(); }
            Assert.IsTrue(g.Dead, "người chơi gục");
            Assert.AreNotEqual(true, f.Returning, "bot chiến trường không bị gắn về chỗ");
        }

        [Test]
        public void ChiaNhomTheoMucTieuKhongDungChong()
        {
            // Chủ dự án giao 27/12/2026: chưa thấy địch thì phe ta chia nhóm (giữ thôn giữa, chặn đường, đánh vòng), không dồn một cục
            var g = Fight(); var keep = g.Allies.ToArray();
            for (int i = 0; i < 90 / DT; i++) { foreach (var f in Foes(g)) { var cp = ChienTruong.CampOf(g.Bf.Foe); f.X = f.Px = cp.X; f.Y = f.Py = cp.Y; f.Path = new List<Pt>(); } g.Tick(DT); g.Events.Clear(); }
            var mid = ChienTruong.MID; var live = g.Allies.Where(a => a.Hp > 0).ToList();
            int far = live.Count(a => Dist(a, mid.X, mid.Y) > BfAi.HOLD_R + 3);
            Assert.GreaterOrEqual(far, 4, "có nhóm chặn đường, đánh vòng ngoài thôn giữa");
            double near = live.Average(a => live.Count(o => o != a && Dist(a, o.X, o.Y) < 2));
            Assert.Less(near, 2.0, "không dồn một cục: trung bình dưới 2 người cùng phe trong 2 ô");
            // Chỉ xét người đang đứng: người đang đi lướt qua người đứng yên trong một nhịp không phải đứng chồng
            var stand = live.Where(a => a.State != "move").ToList();
            double minD = double.MaxValue; foreach (var a in stand) foreach (var o in stand) if (a != o) minD = Math.Min(minD, Dist(a, o.X, o.Y));
            Assert.Greater(minD, 0.5, "không đứng chồng lên nhau");
        }

        [Test]
        public void ToDoiChienTruongNgaMiChiBuff()
        {
            // Chủ dự án chốt 27/12/2026: vào trận cùng một Nga Mi (Bots.BUFFER) đi theo buff, không đánh, không theo chiến thuật đội
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Lvl = 60; c.Sect = "vodang"; c.Branch = "daogia"; c.Side = Points.SIDE_TONG;
            c.Skills = new JsMap<double> { [Skills.Basic("vodang", "daogia").Id] = 1 };
            var g = new Game(c, 13); g.Enter(World.HubOf(ChienTruong.MAP)); g.Refresh();
            Assert.IsTrue(g.EnterBattle(true), g.BattleWhy());
            var party = g.BfParty(); Assert.AreEqual(1, party.Count, "tổ đội chiến trường có một Nga Mi");
            var nm = party[0]; Assert.AreEqual(Bots.BUFFER, g.AllyDef(nm).Branch);
            Assert.IsNull(g.PkMindOf(nm), "không có bộ não chiến thuật");
            var p = g.Player; bool buffed = false, attacked = false; int b0 = p.Buffs.Count(b => b.Good);
            Run(g, ChienTruong.READY + 0.2);
            var to = PathFind.NearestFree(g.Map, new Pt(ChienTruong.MID.X, ChienTruong.MID.Y)); g.MoveTo(to.X, to.Y);
            for (int i = 0; i < 30 / DT; i++)
            {
                g.Tick(DT); g.Events.Clear();
                if (p.Buffs.Count(b => b.Good) > b0) buffed = true;
                if (nm.State == "cast") { var sd = Skills.SKILL[nm.CastId ?? ""]; if (sd != null && sd.Kind != "buff" && sd.Kind != "heal" && sd.Kind != "passive") attacked = true; }
            }
            Assert.IsTrue(buffed, "người chơi được buff");
            Assert.IsFalse(attacked, "Nga Mi đi theo không ra đòn đánh");
            Assert.Less(Dist(nm, p.X, p.Y), Bots.FOLLOW_FAR + 2, "đi theo người chơi");
        }

        [Test]
        public void BangTheoDoiDocDungSo()
        {
            // Số cho bảng theo dõi chiến trường: giờ còn lại giảm dần, ai giữ thôn giữa, hạng điểm cá nhân
            var g = Fight(); double l0 = g.BfLeft(); Run(g, 1); Assert.Less(g.BfLeft(), l0);
            var al = g.Allies[0]; Clear(g, al); Put(g, al, 0, 0);
            Assert.AreEqual(1, g.BfMidState(out int ours, out int theirs), "chỉ phe ta trong thôn giữa"); Assert.AreEqual(1, ours); Assert.AreEqual(0, theirs);
            var f = Foes(g)[0]; Put(g, f, 1, 1); Assert.AreEqual(3, g.BfMidState(out _, out _), "hai phe cùng đứng là tranh chấp");
            int r = g.BfRank(out int n); Assert.AreEqual(1 + ChienTruong.ALLY_N + ChienTruong.FOE_N, n); Assert.AreEqual(1, r, "chưa ai có điểm thì đứng đầu");
            g.Bf.BotPts[f.Id] = g.Bf.Pts + 5; Assert.AreEqual(2, g.BfRank(out _));
        }

        [Test]
        public void MauThapThiRutVeHauDoanh()
        {
            var g = Fight(); var al = g.Allies[0]; var f = Foes(g)[0]; Clear(g, al, f); Put(g, al, 0, 0); Put(g, f, 5, 0);
            var k = g.PkMindOf(al); k.Body.FoePots = k.Body.PotMax; al.Hp = al.St.HpMax * 0.15;
            var cp = ChienTruong.CampOf(g.Bf.Side); double d0 = Dist(al, cp.X, cp.Y);
            for (int i = 0; i < 20 * 4; i++) { g.Tick(DT); g.Events.Clear(); if (al.Hp > 0) al.Hp = Math.Min(al.Hp, al.St.HpMax * 0.15); }
            Assert.Greater(k.Retreats, 0, "máu thấp, hết bình thì rút");
            Assert.Less(Dist(al, cp.X, cp.Y), d0 - 3, "đang về hậu doanh");
        }

        [Test]
        public void ChuaThayDichThiGiuThonGiua()
        {
            // Chưa thấy địch, phe mình không đông hơn rõ ở thôn giữa: đồng đội đứng giữ quanh thôn giữa, không kéo một mình lên hậu doanh địch
            var g = Fight(); var al = Guard(g); Clear(g, al); Put(g, al, 0, 0);
            var foeCamp = ChienTruong.CampOf(g.Bf.Foe); double d0 = Dist(al, foeCamp.X, foeCamp.Y);
            // Giữ mọi người khác ở hậu doanh suốt lúc đo, để đồng đội này thật sự không thấy địch
            for (int i = 0; i < 8 / DT; i++) { Clear(g, al); g.Tick(DT); g.Events.Clear(); }
            var mid = ChienTruong.MID;
            Assert.Less(Dist(al, mid.X, mid.Y), BfAi.HOLD_R, "giữ quanh thôn giữa");
            Assert.Greater(Dist(al, foeCamp.X, foeCamp.Y), d0 - 6, "không kéo lên hậu doanh địch");
        }

        /// <summary>Người chơi cấp 60 phe Tống ở Biện Kinh, giang hồ bật và đã dựng dàn 100 bot</summary>
        static Game GhReady()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Lvl = 60; c.Sect = "vodang"; c.Branch = "daogia"; c.Side = Points.SIDE_TONG;
            c.Skills = new JsMap<double> { [Skills.Basic("vodang", "daogia").Id] = 1 };
            var g = new Game(c, 13) { GhOn = true }; g.Enter(World.HubOf(ChienTruong.MAP)); g.Refresh();
            g.Tick(DT); g.Events.Clear(); Assert.Greater(g.Gh.Count, 0, "giang hồ chưa dựng");
            return g;
        }

        [Test]
        public void NgaMiTheoVaoTranKhiKhongAiOnline()
        {
            // Chủ dự án báo 28/12/2026 "không tìm được Nga Mi để buff": giang hồ bật mà không Nga Mi nào online thì một Nga Mi đang offline vào game
            // rồi theo vào trận
            var g = GhReady();
            var nms = g.Gh.Where(x => x.Def.Branch == Bots.BUFFER).ToList(); Assert.Greater(nms.Count, 0, "dàn bot không có Nga Mi buff");
            foreach (var x in nms) { x.On = false; x.S.Quit = 0; }
            Assert.IsTrue(g.EnterBattle(true), g.BattleWhy());
            var party = g.BfParty(); Assert.AreEqual(1, party.Count, "phải có một Nga Mi theo vào trận");
            Assert.AreEqual(Bots.BUFFER, g.AllyDef(party[0]).Branch);
            Assert.IsTrue(nms.Any(x => x.On && x.Def.Name == party[0].Name), "Nga Mi theo vào trận phải đã vào game");
            // Mọi Nga Mi của giang hồ đều đang bỏ game: lấy Nga Mi của dàn tổ đội, vẫn có người theo vào trận
            var h = GhReady();
            foreach (var x in h.Gh.Where(x => x.Def.Branch == Bots.BUFFER)) { x.On = false; x.S.Quit = h.C.Epoch + 864e5; }
            Assert.IsTrue(h.EnterBattle(true), h.BattleWhy());
            Assert.AreEqual(1, h.BfParty().Count, "bỏ game hết vẫn phải có Nga Mi của dàn tổ đội");
        }

        [Test]
        public void KhongThayDichThiKhongDungChet()
        {
            // Chủ dự án báo 28/12/2026 bot hai phe đứng AFK giữa bản đồ khi không thấy địch: bot ngoài hậu doanh không có mục tiêu thì không đứng
            // yên quá khoảng 10 giây (đi tuần quanh chỗ, phe yên lâu thì đẩy lên tìm địch)
            // Nạp bảng đồ JX2 như game thật (bot mặc đồ theo bảng); thứ tự test khác nhau thì bảng có hay chưa nạp làm trận khác đi
            Jx2Items.LoadDefault();
            var g = Fight();
            var bots = g.Allies.Concat(Foes(g)).Where(a => g.PkMindOf(a) != null).ToList();
            var anchor = new Dictionary<double, (double x, double y, double t)>(); double worst = 0; string who = null, how = null;
            for (int i = 0; i < 240 / DT; i++)
            {
                g.Tick(DT); g.Events.Clear(); double t = i * DT;
                if (i % 10 != 0) continue;
                foreach (var a in bots)
                {
                    var cp = ChienTruong.CampOf(a.Kind == "bf" ? g.Bf.Foe : g.Bf.Side);
                    bool idle = a.Hp > 0 && Dist(a, cp.X, cp.Y) >= ChienTruong.PEACE_R && g.BfAimOf(a) == 0 && a.State != "cast";
                    if (!idle || !anchor.TryGetValue(a.Id, out var an) || Dist(a, an.x, an.y) > 0.3) { anchor[a.Id] = (a.X, a.Y, t); continue; }
                    if (t - an.t > worst) { worst = t - an.t; who = a.Name; how = $"vai {g.BfRoleOf(a)}, {a.State}, đường {a.Path.Count} bước, ({a.X:0.0}, {a.Y:0.0}), lệnh {g.BfCmdOf(a.Kind == "ally")?.Kind}"; }
                }
            }
            TestContext.WriteLine($"đứng yên lâu nhất khi không có địch: {worst:0.0} giây ({who}: {how})");
            Assert.Less(worst, 12, $"{who} đứng yên {worst:0.0} giây khi không có địch");
        }
    }
}
