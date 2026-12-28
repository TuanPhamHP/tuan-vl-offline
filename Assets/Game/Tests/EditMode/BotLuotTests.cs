// Chiêu lướt có sát thương của người chơi ảo khi đánh quái (Game.BotDash.cs, chủ dự án báo 28/12/2026): bot Dương Gia Thương Kỵ tung Bôn Lang
// Thương jx724, Đảo Hải Thương jx729 khi đánh quái, lao tới đúng hướng mục tiêu, không xuyên tường.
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
    public class BotLuotTests
    {
        const double DT = 0.05, H = 3600e3, AT21 = Economy.SIM_EPOCH + 13 * H;
        static readonly HashSet<string> LUOT = new HashSet<string> { "jx724", "jx729" };
        static bool Tr(double v) => v != 0;

        static string FieldFor(double lv)
        {
            foreach (var m in World.MAPS)
                if (World.Open(m.Id) && m.Town != true && m.Camps != null && m.Camps.Count > 0 && m.Min <= lv && lv <= m.Max) return m.Id;
            return null;
        }

        /// <summary>Quái gần a nhất còn sống (không tính bot)</summary>
        static Actor Nearest(Game g, Actor a, out double nd)
        {
            Actor near = null; nd = 1e9;
            foreach (var m in g.Mobs) { if (m.Hp <= 0 || m.Kind == "pc") continue; double d = Math.Sqrt((m.X - a.X) * (m.X - a.X) + (m.Y - a.Y) * (m.Y - a.Y)); if (d < nd) { nd = d; near = m; } }
            return near;
        }

        /// <summary>
        /// Theo dõi một bot đánh quái trong secs giây: mỗi 3 giây cho quái xa nhất trong vòng 6 tới 7 ô nhắm bot (để bot có chỗ dùng lướt); ghi
        /// các lần tung chiêu lướt, khoảng cách tới mục tiêu lúc bắt đầu và lúc dứt đòn, và kiểm bot không bao giờ đứng trong ô chặn
        /// </summary>
        static (int casts, int closer) Watch(Game g, Func<Actor> bot, double secs, Action each = null)
        {
            int casts = 0, closer = 0, n0 = -1; Actor tgt = null; double d0 = 0; bool inCast = false;
            for (int i = 0; i < 20 * secs; i++)
            {
                each?.Invoke(); var a = bot();
                if (a != null && a.Hp > 0 && i % 60 == 0 && !inCast)
                {
                    // Quái ở xa vừa tầm lướt nhắm bot: đưa một con tới cách bot khoảng 6 ô nếu chỗ đó thoáng
                    var m = Nearest(g, a, out var nd);
                    if (m != null)
                        for (int k = 0; k < 8; k++)
                        {
                            double an = k * Math.PI / 4; var q = PathFind.NearestFree(g.Map, new Pt(a.X + Math.Cos(an) * 6, a.Y + Math.Sin(an) * 6));
                            if (q == null || Math.Abs(Math.Sqrt((q.X - a.X) * (q.X - a.X) + (q.Y - a.Y) * (q.Y - a.Y)) - 6) > 1) continue;
                            m.X = m.Px = q.X; m.Y = m.Py = q.Y; m.Path = new List<Pt>(); m.Target = a.Id; break;
                        }
                }
                g.Tick(DT); g.Events.Clear(); g.Player.Hp = g.Player.St.HpMax;
                a = bot(); if (a == null) continue;
                Assert.IsFalse(PathFind.Blocked(g.Map, a.X, a.Y), "bot không đứng trong ô chặn");
                int n = g.AllyCastN(a, out var sk);
                if (n0 >= 0 && n != n0 && sk != null && LUOT.Contains(sk))
                {
                    // Đồng đội không ghi mục tiêu vào Actor.Target: lấy con quái gần nhất lúc bắt đầu ra đòn
                    casts++; inCast = true; tgt = Tr(a.Target) ? g.Actor(a.Target) : Nearest(g, a, out _);
                    d0 = tgt == null ? 0 : Math.Sqrt((tgt.X - a.X) * (tgt.X - a.X) + (tgt.Y - a.Y) * (tgt.Y - a.Y));
                }
                else if (inCast && a.State != "cast")
                {
                    inCast = false;
                    if (tgt != null) { double d1 = Math.Sqrt((tgt.X - a.X) * (tgt.X - a.X) + (tgt.Y - a.Y) * (tgt.Y - a.Y)); if (d0 < 2 || d1 < d0 - 0.5) closer++; }
                }
                n0 = n;
            }
            return (casts, closer);
        }

        [Test]
        public void BotGiangHoThuongKyTungChieuLuot()
        {
            var c = Chars.NewChar("Thiếu hiệp", new NewLook { Gender = "nam" }, BotConfig.DefaultBot(), AT21);
            c.Lvl = 50; var g = new Game(c, 3); g.GhOn = true; g.GhChatK = 0; g.Tick(DT); g.Enter(FieldFor(50)); g.GhViewCap = 24;
            var dg = g.Gh.First(x => x.Def.Sect == "duonggia" && x.Def.Branch == "jx17" && x.Def.Kind != 3);
            foreach (var b in g.Gh) if (b != dg) { b.On = false; b.S.Quit = g.C.Epoch + 1e12; }
            void Pin() { dg.On = true; dg.S.Quit = 0; dg.S.Lvl = 50; dg.Act = "luyen"; dg.ActT = 1e9; dg.S.Map = g.Map.Def.Id; dg.Stall = false; }
            for (int i = 0; i < 20 * 12 && !g.Pcs.Exists(a => g.PcBot(a) == dg); i++) { Pin(); g.Tick(DT); g.Events.Clear(); }
            var (casts, closer) = Watch(g, () => g.Pcs.FirstOrDefault(a => g.PcBot(a) == dg), 150, Pin);
            Assert.Greater(casts, 0, "bot Thương Kỵ tung Bôn Lang Thương hay Đảo Hải Thương khi đánh quái");
            Assert.Greater(closer, 0, "lao tới gần mục tiêu");
        }

        [Test]
        public void DongDoiThuongKyTungChieuLuot()
        {
            var c = Chars.NewChar("Thiếu hiệp", new NewLook { Gender = "nam" }, BotConfig.DefaultBot(), AT21);
            c.Lvl = 50; var g = new Game(c, 3); g.Tick(DT); g.Enter(FieldFor(50));
            var b = Bots.ALL.First(x => x.Sect == "duonggia" && x.Branch == "jx17");
            Assert.IsTrue(g.InviteById(b.Id), g.InviteBlock(b.Id));
            var al = g.Allies.First(x => g.AllyDef(x) == b);
            Assert.IsTrue(g.AllyChar(al).Skills["jx724"] > 0, "đồng đội Thương Kỵ có Bôn Lang Thương");
            var (casts, closer) = Watch(g, () => g.Allies.FirstOrDefault(x => g.AllyDef(x) == b), 150);
            Assert.Greater(casts, 0, "đồng đội Thương Kỵ tung chiêu lướt khi đánh quái");
            Assert.Greater(closer, 0, "lao tới gần mục tiêu");
        }

        [Test]
        public void KhongLuotXuyenTuong()
        {
            // Đường thẳng tới mục tiêu bị chặn thì không chọn chiêu lướt
            var c = Chars.NewChar("Thiếu hiệp", new NewLook { Gender = "nam" }, BotConfig.DefaultBot(), AT21);
            c.Lvl = 50; var g = new Game(c, 3); g.Tick(DT); g.Enter(FieldFor(50));
            var sk = Skills.At(Skills.SKILL["jx724"], 5);
            // Tìm hai ô trống cách nhau khoảng 5 ô mà giữa có ô chặn
            Pt from = null, to = null;
            for (int x = 2; x < g.Map.N - 8 && from == null; x++)
                for (int y = 2; y < g.Map.N - 2 && from == null; y++)
                {
                    if (PathFind.Blocked(g.Map, x + 0.5, y + 0.5) || PathFind.Blocked(g.Map, x + 5.5, y + 0.5)) continue;
                    bool wall = false; for (int k = 1; k < 5; k++) if (PathFind.Blocked(g.Map, x + k + 0.5, y + 0.5)) wall = true;
                    if (wall) { from = new Pt(x + 0.5, y + 0.5); to = new Pt(x + 5.5, y + 0.5); }
                }
            Assert.IsNotNull(from, "map có chỗ có tường chắn giữa");
            var a = new Actor { Id = 9e9, Kind = "ally", X = from.X, Y = from.Y, R = 0.3, Buffs = new List<Buff>() };
            var t = new Actor { Id = 9e9 + 1, Kind = "mob", X = to.X, Y = to.Y, R = 0.4, Buffs = new List<Buff>() };
            Assert.IsFalse(g.BotDashOk(a, sk, t, 5), "tường chắn giữa thì không lướt");
            var q = PathFind.NearestFree(g.Map, new Pt(from.X, from.Y + 40)) ?? from;
            t.X = q.X; t.Y = q.Y;
            Assert.IsFalse(g.BotDashOk(a, sk, t, 40), "ngoài tầm thì không lướt");
        }
    }
}
