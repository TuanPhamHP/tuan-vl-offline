// Đo chiến trường tự động (docs/thiet-ke/pk-ai.md mục 5): người chơi cấp 60 bật auto vào trận Nhạn Môn Quan, 19 bot phe ta và 25 bot phe địch
// đánh hết 20 phút. Chủ dự án 26/12/2026: xem thời gian sống, số hạ, số chết, phối hợp đội, không chỉ thắng thua. Số đo đọc từ state của Game
// như người đứng xem; số đếm của bộ não (đổi mục tiêu, che đồng đội, rút, combo) đọc qua Game.PkMindOf bằng reflection nếu bản code có, nên
// cùng tệp chạy được trên bản trước khi làm bộ não chiến trường để so.
//
//   dotnet run -c Release --project Tools/Sim -- ct [số trận] [số trận ghi diễn biến]
//   LK_CT_OUT=<thư mục>  ghi bảng (bang.md) và diễn biến (dien-bien-*.txt)
//   LK_CT_ME=vodang:daogia  nhân vật người chơi; LK_CT_LVL=60
//   LK_CT_SIDE=lieu  người chơi đứng phe Liêu (mặc định phe Tống), để so hai phe trên cùng bản đồ
//   LK_CT_TMT=1  đo Thiên Môn Trận (Game.ThienMonTran.cs: 15 bot phe ta, 16 bot phe kia, tối đa 40 phút, cấp ít nhất 70) thay Nhạn Môn Quan;
//                cột "Hết lúc" là giây giao chiến khi một phe đủ 1.000 điểm, diễn biến ghi chủ bốn trận nhãn
//
// Định nghĩa:
// - Dồn mục tiêu: lúc một người gục, số người phe kia đang nhắm đúng người đó (bộ não: PkMind.Target; bản cũ: Actor.Target).
// - Giữ thôn giữa: giây một phe có nhiều người còn sống trong 9 ô quanh thôn giữa hơn phe kia.
// - Thời gian sống: từ lúc dậy (vào trận, hồi sinh) tới lúc gục, trung bình mỗi lần sống của bot.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;

namespace LacKiem.Tools.SimRun
{
    public static class ChienTruongRun
    {
        const double DT = 0.05, HOLD_R = 9;
        static readonly MethodInfo MIND = typeof(Game).GetMethod("PkMindOf"), AIM = typeof(Game).GetMethod("BfAimOf");
        static T Get<T>(object o, string f) { if (o == null) return default; var fi = o.GetType().GetField(f); return fi == null ? default : (T)fi.GetValue(o); }

        sealed class Side
        {
            public int Kills, Deaths, Leaps, Combos, Picks, Peels, Retreats, Lives; public double LifeSum, Hold, FocusSum; public int FocusN, Focus3;
            /// <summary>Độ tụ: mỗi giây, mỗi người còn sống ngoài hậu doanh đếm số người cùng phe trong 2 ô và đo khoảng cách tới tâm phe (người ngoài hậu doanh)</summary>
            public double NearSum, CenSum; public int NearN;
        }
        sealed class Battle { public string Me, Result; public double End; public double PubMine, PubTheirs; public int MyKills, MyDeaths; public double Pts; public Side Ours = new Side(), Theirs = new Side(); public List<string> Timeline; }

        public static int Run(string[] args)
        {
            int n = args.Length > 1 && int.TryParse(args[1], out var nn) ? nn : 4;
            int tlN = args.Length > 2 && int.TryParse(args[2], out var tn) ? tn : 1;
            string outDir = Environment.GetEnvironmentVariable("LK_CT_OUT");
            double lvl = double.TryParse(Environment.GetEnvironmentVariable("LK_CT_LVL"), NumberStyles.Float, CultureInfo.InvariantCulture, out var lv) ? lv : 60;
            var me = (Environment.GetEnvironmentVariable("LK_CT_ME") ?? "vodang:daogia").Split(':');
            var t0 = DateTime.Now; var all = new List<Battle>();
            for (int i = 0; i < n; i++) { var b = One(me[0], me.Length > 1 ? me[1] : null, lvl, 900 + i * 37, i < tlN); if (b != null) all.Add(b); }
            var sb = new StringBuilder();
            sb.AppendLine($"{(TMT ? "Thiên Môn Trận" : "Chiến trường")} tự động: {all.Count} trận, người chơi {me[0]}/{(me.Length > 1 ? me[1] : "")} cấp {lvl:0}, {(DateTime.Now - t0).TotalSeconds:0} giây chạy thật. Bộ não chiến trường: {(AIM != null ? "có" : "không (bản cũ)")}.");
            sb.AppendLine();
            sb.AppendLine("## Trận");
            sb.AppendLine("| Trận | Kết quả | Hết lúc (giây giao chiến) | Điểm phe ta / địch | Người chơi hạ / gục | Điểm trận người chơi |");
            sb.AppendLine("|---|---|---|---|---|---|");
            int k = 1; foreach (var b in all) sb.AppendLine($"| {k++} | {b.Result} | {b.End:0} | {b.PubMine:0} / {b.PubTheirs:0} | {b.MyKills} / {b.MyDeaths} | {b.Pts:0} |");
            sb.AppendLine();
            sb.AppendLine("## Hai phe (cộng mọi trận)");
            sb.AppendLine("| Phe | Hạ | Gục | Sống TB mỗi lần (giây) | Giữ thôn giữa (giây) | Dồn mục tiêu TB lúc hạ | Hạ có từ 3 người dồn | Khinh công | Combo | Đổi mục tiêu | Che đồng đội | Rút về hồi máu | Kề trong 2 ô TB | Cách tâm phe TB (ô) |");
            sb.AppendLine("|---|---|---|---|---|---|---|---|---|---|---|---|---|---|");
            void Row(string name, IEnumerable<Side> ss)
            {
                var l = ss.ToList();
                int kills = l.Sum(s => s.Kills), fn = l.Sum(s => s.FocusN);
                sb.AppendLine($"| {name} | {kills} | {l.Sum(s => s.Deaths)} | {(l.Sum(s => s.Lives) > 0 ? (l.Sum(s => s.LifeSum) / l.Sum(s => s.Lives)).ToString("0", CultureInfo.InvariantCulture) : "-")} | {l.Sum(s => s.Hold):0} | {(fn > 0 ? (l.Sum(s => s.FocusSum) / fn).ToString("0.00", CultureInfo.InvariantCulture) : "-")} | {(fn > 0 ? (100.0 * l.Sum(s => s.Focus3) / fn).ToString("0", CultureInfo.InvariantCulture) + "%" : "-")} | {l.Sum(s => s.Leaps)} | {l.Sum(s => s.Combos)} | {l.Sum(s => s.Picks)} | {l.Sum(s => s.Peels)} | {l.Sum(s => s.Retreats)} | {(l.Sum(s => s.NearN) > 0 ? (l.Sum(s => s.NearSum) / l.Sum(s => s.NearN)).ToString("0.00", CultureInfo.InvariantCulture) : "-")} | {(l.Sum(s => s.NearN) > 0 ? (l.Sum(s => s.CenSum) / l.Sum(s => s.NearN)).ToString("0.0", CultureInfo.InvariantCulture) : "-")} |");
            }
            Row(TMT ? "Phe ta (người chơi + 15 bot)" : "Phe ta (người chơi + 19 bot)", all.Select(b => b.Ours));
            Row(TMT ? "Phe kia (16 bot)" : "Phe địch (25 bot)", all.Select(b => b.Theirs));
            sb.AppendLine();
            Console.Write(sb.ToString());
            if (outDir != null)
            {
                Directory.CreateDirectory(outDir); File.WriteAllText(Path.Combine(outDir, "bang.md"), sb.ToString());
                int j = 0; foreach (var b in all) { j++; if (b.Timeline != null) File.WriteAllText(Path.Combine(outDir, $"dien-bien-{j}.txt"), string.Join("\n", b.Timeline) + "\n"); }
            }
            return 0;
        }

        static readonly bool TMT = Environment.GetEnvironmentVariable("LK_CT_TMT") == "1";
        static double Dist(Actor a, double x, double y) => Math.Sqrt((a.X - x) * (a.X - x) + (a.Y - y) * (a.Y - y));

        static Battle One(string sect, string branch, double lvl, int seed, bool timeline)
        {
            var c = Chars.SimChar("Chiến binh thử", BotConfig.DefaultBot(), "tho"); c.Lvl = 30; c.Side = Environment.GetEnvironmentVariable("LK_CT_SIDE") == "lieu" ? Points.SIDE_LIEU : Points.SIDE_TONG;
            var g = new Game(c, seed); g.Refresh();
            if (!g.TestBoost(sect, branch)) { Console.Error.WriteLine($"không đổi được sang {sect}/{branch}"); return null; }
            c.Lvl = lvl; c.Pots["hp"][3] = 99; if (c.Pots["mp"] != null) c.Pots["mp"][3] = 99; c.Bot.AutoQuest = false; c.Bot.SideQuests = false; c.Bot.SectJobs = false; c.Bot.DvJobs = false;
            if (TMT)
            {
                // Thiên Môn Trận: cấp ít nhất 70, lúc 11:01 giờ Việt Nam, đủ phí, đứng cạnh Quách Quân Bằng
                c.Lvl = Math.Max(lvl, ThienMonTran.LVL); c.Epoch += ThienMonTran.SecToOpen(c.Epoch) * 1000 + 60e3; c.Money += TrangBiBo.Money(ThienMonTran.FEE_VANG);
                var qn = World.Npc(ThienMonTran.SIGNUP); g.Enter(qn.Map, new Pt(qn.X, qn.Y + 1)); g.Refresh(); g.Player.Hp = g.Player.St.HpMax;
                if (!g.TmtSignUp(ThienMonTran.SIGNUP)) { Console.Error.WriteLine("không vào được Thiên Môn Trận: " + g.TmtSignUpWhy(ThienMonTran.SIGNUP)); return null; }
            }
            else
            {
                g.Enter(World.HubOf(ChienTruong.MAP)); g.Refresh(); g.Player.Hp = g.Player.St.HpMax;
                if (!g.EnterBattle()) { Console.Error.WriteLine("không vào được chiến trường: " + g.BattleWhy()); return null; }
            }
            var bot = new LacKiem.Bot.Bot(g); bot.Start();
            var b = new Battle { Me = sect + "/" + c.Branch, Timeline = timeline ? new List<string>() : null };
            var mid = TMT ? ThienMonTran.MID : ChienTruong.MID; var bf = g.Bf; var campMine = g.BfCamp(bf.Side); var campFoe = g.BfCamp(bf.Foe);
            double ready = TMT ? ThienMonTran.READY : ChienTruong.READY, dur = ready + (TMT ? ThienMonTran.FIGHT : ChienTruong.FIGHT);
            var alive = new Dictionary<double, double>(); var hpPrev = new Dictionary<double, double>(); var st = new Dictionary<double, string>();
            double t = 0, next = 0; bool counted = false;
            List<Actor> Foes() => g.Mobs.Where(m => m.Kind == "bf").ToList();
            List<Actor> Ours() { var l = new List<Actor>(g.Allies); l.Add(g.Player); return l; }
            double Aim(Actor x) => AIM != null ? (double)AIM.Invoke(g, new object[] { x }) : x == g.Player ? (g.Order?.Target ?? 0) : x.Target;
            while (g.Bf != null && t < dur + 5)
            {
                if (!bot.On && !g.Dead) bot.Start();
                bot.Tick(DT); g.Tick(DT); t += DT; g.Events.Clear();
                if (g.Bf == null) break;
                var ours = Ours(); var foes = Foes();
                // Giữ thôn giữa
                int on = ours.Count(a => a.Hp > 0 && Dist(a, mid.X, mid.Y) < HOLD_R), fn = foes.Count(a => a.Hp > 0 && Dist(a, mid.X, mid.Y) < HOLD_R);
                if (g.Bf.Phase == "fight") { if (on > fn) b.Ours.Hold += DT; else if (fn > on) b.Theirs.Hold += DT; }
                // Độ tụ, mỗi giây một lần lúc giao chiến
                if (g.Bf.Phase == "fight" && (int)(t / 1.0) != (int)((t - DT) / 1.0))
                    foreach (var (list, side, camp) in new[] { (ours, b.Ours, campMine), (foes, b.Theirs, campFoe) })
                    {
                        var live = list.Where(a => a.Hp > 0 && a.State != "dead" && Dist(a, camp.X, camp.Y) >= ChienTruong.PEACE_R).ToList(); if (live.Count == 0) continue;
                        double cx = live.Average(a => a.X), cy = live.Average(a => a.Y);
                        foreach (var a in live) { side.NearSum += live.Count(o => o != a && Dist(a, o.X, o.Y) < 2); side.CenSum += Dist(a, cx, cy); side.NearN++; }
                    }
                foreach (var (list, side, other) in new[] { (ours, b.Ours, foes), (foes, b.Theirs, ours) })
                    foreach (var a in list)
                    {
                        hpPrev.TryGetValue(a.Id, out var hp0); st.TryGetValue(a.Id, out var s0);
                        if (a.State == "leap" && s0 != "leap") side.Leaps++;
                        if (!alive.ContainsKey(a.Id) && a.Hp > 0) alive[a.Id] = t;
                        if (a.Hp <= 0 && hp0 > 0)
                        {
                            // Gục: đếm người phe kia đang nhắm đúng người này
                            int focus = other.Count(o => o.Hp > 0 && Aim(o) == a.Id);
                            var killerSide = side == b.Ours ? b.Theirs : b.Ours; killerSide.Kills++; killerSide.FocusSum += focus; killerSide.FocusN++; if (focus >= 3) killerSide.Focus3++;
                            side.Deaths++; if (alive.TryGetValue(a.Id, out var at)) { side.LifeSum += t - at; side.Lives++; alive.Remove(a.Id); }
                            b.Timeline?.Add($"  {t,7:0.00}s   * {(side == b.Ours ? "ta" : "địch")} {a.Name} gục, {focus} người phe kia đang nhắm");
                        }
                        hpPrev[a.Id] = a.Hp; st[a.Id] = a.State;
                    }
                if (b.Timeline != null && t >= next)
                {
                    next += 10;
                    if (TMT && g.Bf.Tmt != null) b.Timeline.Add("           trận nhãn " + string.Join(", ", g.Bf.Tmt.Eye.Select(e => e == null ? "trống" : e == bf.Side ? "ta" : "địch")));
                    b.Timeline.Add($"  {t,7:0.0}s | điểm {g.Bf.PubMine:0}/{g.Bf.PubTheirs:0} | thôn giữa ta {on} địch {fn} | ta sống {ours.Count(a => a.Hp > 0)} (hậu doanh {ours.Count(a => a.Hp > 0 && Dist(a, campMine.X, campMine.Y) < ChienTruong.PEACE_R)}) địch sống {foes.Count(a => a.Hp > 0)}");
                }
                if (g.Bf == null) break;
                // Số đếm của bộ não, lấy lần cuối trước khi trận dọn
                if (MIND != null && !counted && t >= dur - 0.2)
                {
                    counted = true;
                    foreach (var (list, side) in new[] { (ours, b.Ours), (foes, b.Theirs) })
                        foreach (var a in list) { var m = MIND.Invoke(g, new object[] { a }); side.Combos += Get<int>(m, "Combos"); side.Picks += Get<int>(m, "Picks"); side.Peels += Get<int>(m, "Peels"); side.Retreats += Get<int>(m, "Retreats"); }
                }
                b.PubMine = g.Bf.PubMine; b.PubTheirs = g.Bf.PubTheirs; b.MyKills = g.Bf.MyKills; b.MyDeaths = g.Bf.MyDeaths; b.Pts = g.Bf.Pts;
            }
            b.End = Math.Max(0, t - ready);
            // Thiên Môn Trận: hết 40 phút là hòa; kết thúc sớm là một phe đủ 1.000 điểm, phe đang dẫn trước ở nhịp cuối đo được
            b.Result = TMT && t >= dur ? "hòa" : b.PubMine > b.PubTheirs ? "thắng" : b.PubMine < b.PubTheirs ? "thua" : "hòa";
            return b;
        }
    }
}
