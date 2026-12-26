// Đo đồ sát tự động (docs/thiet-ke/pk-ai.md mục 5): người chơi cấp 60 bật auto luyện công trên một map ngoài, quanh đó có bot giang hồ cùng
// cấp ở các chế độ PK; bot tự gây sự, gọi đồng bọn, rút, chạy, báo thù như trong game. Chủ dự án 26/12/2026: đừng chỉ nhìn tỉ lệ, xem thời
// gian sống, số hạ, số bị hạ, số lần chạy thoát, combo, khinh công, phối hợp. Số đo đọc từ state và sự kiện của Game như người đứng xem;
// số đếm của bộ não (combo, khinh công, chạy, gọi đồng bọn) đọc qua Game.PkMindOf nếu bản code có (gọi bằng reflection để chạy được cả trên
// bản trước khi làm bộ não đồ sát, để so).
//
//   dotnet run -c Release --project Tools/Sim -- dosat [số lượt mỗi nhân vật] [phút mỗi lượt] [số lượt ghi diễn biến mỗi nhân vật]
//   LK_DOSAT_OUT=<thư mục>  ghi bảng (bang.md) và diễn biến từng giây (dien-bien-*.txt)
//   LK_DOSAT_ME=vodang:daogia,ngami:jx8  nhân vật người chơi (mặc định 5 phái như ArenaRun)
//   LK_DOSAT_MODE=luyen|dosat  chế độ PK của người chơi (mặc định luyen: chỉ bot Đồ sát, bot đang thù tự gây sự)
//   LK_DOSAT_LVL=60  cấp người chơi và bot (bot lệch −4..+4)
//
// Định nghĩa:
// - Lượt giao chiến: một bot từ lúc vào giao chiến với người chơi (PcHostile) tới lúc thôi. Kết: bot gục, hạ được người chơi, chạy thoát
//   (thôi giao chiến khi đang chạy hay đang nuôi thù, còn sống), bỏ (người chơi đi xa, chết vì bot khác…).
// - Hội đồng: số bot cùng giao chiến với người chơi một lúc; giây có từ 2 bot.
// - Báo thù: bot đã chạy thoát rồi vào giao chiến lại trong cùng lượt.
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
    public static class DoSatRun
    {
        const double DT = 0.05;
        /// <summary>Giây nghỉ ở thành sau khi chết rồi mới quay lại bãi</summary>
        const double BACK_S = 30;
        /// <summary>Giây bot gục ở thành rồi mới quay lại bãi</summary>
        const double BOT_BACK = 180;
        /// <summary>
        /// Bộ đo ra lệnh đánh trả kẻ PK thay người chơi (LK_DOSAT_REACT=1). Từ 27/12/2026 auto của người chơi tự ưu tiên đánh trả bot đang PK mình
        /// nên mặc định tắt: auto tự xử như trong game
        /// </summary>
        static readonly bool React = Environment.GetEnvironmentVariable("LK_DOSAT_REACT") == "1";
        /// <summary>Giờ GMT+7 lúc bắt đầu mỗi lượt (LK_DOSAT_HOUR, mặc định giữ giờ của nhân vật thử); 23 tới 6 là khung đêm của DoSat</summary>
        static readonly int Hour = int.TryParse(Environment.GetEnvironmentVariable("LK_DOSAT_HOUR"), out var hh) ? hh : -1;
        /// <summary>Số bot tối đa đưa lên map (LK_DOSAT_N; 1 là đấu tay đôi với một bot Đồ sát)</summary>
        static readonly int MaxBots = int.TryParse(Environment.GetEnvironmentVariable("LK_DOSAT_N"), out var mb) ? mb : 12;

        sealed class Fight
        {
            public string Bot, Branch, Mode, End; public double Lvl, T0, T1, HpMin = 1, DmgOut, DmgIn; public int Gang = 1, Combos, Leaps, LeapIns, Escapes, Flees, Calls, Returns, Casts;
            public bool Called;
        }

        sealed class RunRec
        {
            public string Me; public int Seed; public double Len, Alive = -1, HpSum; public int Deaths, Kills, Samples, GangMax, Left, Reacts; public double Gang2T, Gang1T;
            public List<Fight> Fights = new List<Fight>(); public List<string> Timeline; public int Calls;
        }

        static readonly MethodInfo MIND = typeof(Game).GetMethod("PkMindOf"), FLEE = typeof(Game).GetMethod("PcFleeing"), GRUDGE = typeof(Game).GetMethod("PcGrudge");
        static T Get<T>(object o, string f) { if (o == null) return default; var fi = o.GetType().GetField(f); return fi == null ? default : (T)fi.GetValue(o); }

        public static int Run(string[] args)
        {
            int per = args.Length > 1 && int.TryParse(args[1], out var pn) ? pn : 3;
            double mins = args.Length > 2 && double.TryParse(args[2], NumberStyles.Float, CultureInfo.InvariantCulture, out var mn) ? mn : 10;
            int tlN = args.Length > 3 && int.TryParse(args[3], out var tn) ? tn : 1;
            string outDir = Environment.GetEnvironmentVariable("LK_DOSAT_OUT"), mode = Environment.GetEnvironmentVariable("LK_DOSAT_MODE") ?? "luyen";
            double lvl = double.TryParse(Environment.GetEnvironmentVariable("LK_DOSAT_LVL"), NumberStyles.Float, CultureInfo.InvariantCulture, out var lv) ? lv : 60;
            var me = (Environment.GetEnvironmentVariable("LK_DOSAT_ME") ?? "vodang:daogia,ngami:jx8,duongmon:jx6,ngudoc:jx20,thieulam:jx2")
                .Split(',').Select(x => x.Split(':')).Select(x => (x[0], x.Length > 1 ? x[1] : null)).ToList();
            var runs = new List<RunRec>(); var t0 = DateTime.Now;
            foreach (var (ms, mb) in me)
                for (int i = 0; i < per; i++)
                {
                    var r = One(ms, mb, lvl, mode, mins, 500 + i * 31 + ms.Length * 7, i < tlN);
                    if (r != null) runs.Add(r);
                }
            var sb = new StringBuilder();
            sb.AppendLine($"Đồ sát tự động: {runs.Count} lượt × {mins:0} phút, người chơi cấp {lvl:0} chế độ {mode}, {(Hour >= 0 ? "bắt đầu lúc " + Hour + " giờ, " : "")}{(React ? "bộ đo ra lệnh đánh trả, " : "auto tự đánh trả, ")}{(DateTime.Now - t0).TotalSeconds:0} giây chạy thật. Bộ não đồ sát: {(MIND != null ? "có" : "không (bản cũ)")}.");
            sb.AppendLine();
            sb.AppendLine("## Người chơi");
            sb.AppendLine("| Nhân vật | Lượt | Phút | Chết | Hạ bot | Sống tới lần chết đầu (phút) | Máu TB | Hội đồng tối đa | Giây có 1 bot / từ 2 bot | Lượt giao chiến | Gọi đồng bọn | Lọt map |");
            sb.AppendLine("|---|---|---|---|---|---|---|---|---|---|---|---|");
            foreach (var g in runs.GroupBy(r => r.Me).OrderBy(x => x.Key)) Row(sb, g.Key, g.ToList());
            Row(sb, "Tổng", runs);
            sb.AppendLine();
            var all = runs.SelectMany(r => r.Fights).ToList();
            sb.AppendLine("## Lượt giao chiến của bot");
            sb.AppendLine("| Nhóm | Lượt | Gục | Hạ người chơi | Chạy thoát | Bỏ | Dài TB (giây) | Máu thấp nhất TB | Hội đồng TB | Được gọi tới | Báo thù | Combo/lượt | Khinh công (vào/thoát/chạy) | Bắt đầu chạy | Chiêu/phút | Sát thương/giây (gây/nhận) |");
            sb.AppendLine("|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|");
            foreach (var g in all.GroupBy(f => f.Mode).OrderBy(x => x.Key)) FRow(sb, "chế độ " + g.Key, g.ToList());
            foreach (var g in all.GroupBy(f => f.Branch).OrderBy(x => x.Key)) FRow(sb, g.Key, g.ToList());
            FRow(sb, "Tổng", all);
            sb.AppendLine();
            Console.Write(sb.ToString());
            if (outDir != null)
            {
                Directory.CreateDirectory(outDir);
                File.WriteAllText(Path.Combine(outDir, "bang.md"), sb.ToString());
                foreach (var r in runs.Where(x => x.Timeline != null)) File.WriteAllText(Path.Combine(outDir, $"dien-bien-{r.Me.Replace('/', '-')}-{r.Seed}.txt"), string.Join("\n", r.Timeline) + "\n");
            }
            return 0;
        }

        static string N(double v, int d = 1) => double.IsNaN(v) ? "-" : v.ToString("F" + d, CultureInfo.InvariantCulture);

        static void Row(StringBuilder sb, string key, List<RunRec> l)
        {
            double mins = l.Sum(r => r.Len) / 60; var alive = l.Where(r => r.Alive >= 0).Select(r => r.Alive / 60).ToList();
            sb.AppendLine($"| {key} | {l.Count} | {N(mins, 0)} | {l.Sum(r => r.Deaths)} | {l.Sum(r => r.Kills)} | {(alive.Count > 0 ? N(alive.Average()) : "-")} ({l.Count(r => r.Alive < 0)} lượt không chết) | {N(100 * l.Sum(r => r.HpSum) / Math.Max(1, l.Sum(r => r.Samples)), 0)}% | {(l.Count > 0 ? l.Max(r => r.GangMax) : 0)} | {N(l.Sum(r => r.Gang1T), 0)} / {N(l.Sum(r => r.Gang2T), 0)} | {l.Sum(r => r.Fights.Count)} | {l.Sum(r => r.Calls)} | {l.Sum(r => r.Left)} |");
        }

        static void FRow(StringBuilder sb, string key, List<Fight> l)
        {
            int n = l.Count; if (n == 0) return; double len = l.Sum(f => f.T1 - f.T0);
            sb.AppendLine($"| {key} | {n} | {l.Count(f => f.End == "gục")} | {l.Count(f => f.End == "hạ người chơi")} | {l.Count(f => f.End == "chạy thoát")} | {l.Count(f => f.End == "bỏ")} | {N(len / n, 0)} | {N(100 * l.Average(f => f.HpMin), 0)}% | {N(l.Average(f => f.Gang), 2)} | {l.Count(f => f.Called)} | {l.Sum(f => f.Returns)} | {N(l.Sum(f => f.Combos) / (double)n, 2)} | {l.Sum(f => f.LeapIns)}/{l.Sum(f => f.Escapes)}/{l.Sum(f => f.Leaps)} | {l.Sum(f => f.Flees)} | {N(l.Sum(f => f.Casts) / Math.Max(1e-9, len) * 60)} | {N(l.Sum(f => f.DmgOut) / Math.Max(1e-9, len), 0)}/{N(l.Sum(f => f.DmgIn) / Math.Max(1e-9, len), 0)} |");
        }

        static string FieldFor(double lv)
        {
            foreach (var m in World.MAPS)
                if (World.Open(m.Id) && m.Town != true && m.Camps != null && m.Camps.Count > 0 && m.Min <= lv && lv <= m.Max) return m.Id;
            return null;
        }

        static RunRec One(string sect, string branch, double lvl, string mode, double mins, int seed, bool timeline)
        {
            var c = Chars.SimChar("Đồ sát thử", BotConfig.DefaultBot(), "tho"); c.Lvl = 30;
            if (Hour >= 0) c.Epoch += ((Hour - Economy.HourOf(c.Epoch) + 24) % 24) * 3600e3;
            var g = new Game(c, seed); g.GhOn = true; g.GhChatK = 1; g.Refresh();
            if (!g.TestBoost(sect, branch)) { Console.Error.WriteLine($"không đổi được sang {sect}/{branch}"); return null; }
            c.Lvl = lvl; c.Pots["hp"][3] = 60; if (c.Pots["mp"] != null) c.Pots["mp"][3] = 60;
            g.Refresh(); g.Player.Hp = g.Player.St.HpMax; g.Player.Mp = g.Player.St.MpMax;
            var field = FieldFor(lvl) ?? FieldFor(50); g.Enter(field); field = g.Map.Def.Id; c.Bot.Map = field; c.Bot.AutoQuest = false; c.Bot.SideQuests = false; c.Bot.SectJobs = false; c.Bot.DvJobs = false; g.GhViewCap = 30;
            // Đứng ở bãi hợp cấp xa cổng chuyển map nhất (bị đẩy lùi, né vào cổng là sang map khác, cắt ngang trận)
            Pt home = null; double homeSc = double.MinValue;
            foreach (var cp in g.Map.Camps)
            {
                double pd = 99; if (g.Map.Portals != null) foreach (var o in g.Map.Portals) pd = Math.Min(pd, Math.Sqrt((o.X - cp.X) * (o.X - cp.X) + (o.Y - cp.Y) * (o.Y - cp.Y)));
                double sc = Math.Min(pd, 30) - Math.Abs(cp.Lvl - lvl) * 0.5; if (sc > homeSc) { homeSc = sc; home = PathFind.NearestFree(g.Map, new Pt(cp.X, cp.Y)); }
            }
            if (home != null) { g.Player.X = g.Player.Px = home.X; g.Player.Y = g.Player.Py = home.Y; }
            g.Tick(DT); g.Events.Clear();
            if (mode != "luyen") g.SetPkMode(mode);
            // Bot cùng cấp: mọi bot Đồ sát, Chiến đấu hiếu chiến, vài bot Luyện công, đưa lên map người chơi, lệch cấp −4..+4
            var rng = new Rng((uint)seed * 2654435761u); var pick = new List<Game.GhLive>();
            // Thứ tự gieo theo lượt, để mỗi lượt gặp bot khác nhau (đo tay đôi đủ nhánh)
            foreach (var b in g.Gh.OrderBy(b => GiangHo.Hash(b.Def.Id + "#" + seed)))
            {
                string m = Game.BotPkMode(b.Def);
                // Ít bot (LK_DOSAT_N tới 3): chỉ bot Đồ sát, để đo đấu tay đôi, tay ba
                bool want = m == "dosat" || (MaxBots > 3 && ((m.StartsWith("chien") && b.Def.War >= GiangHo.PK_CHIEN_HUNT) || (m == "luyen" && pick.Count(x => Game.BotPkMode(x.Def) == "luyen") < 3 && rng.Next() < 0.2)));
                if (want && pick.Count < MaxBots) pick.Add(b);
            }
            foreach (var b in pick) { b.S.Lvl = lvl + Math.Round(rng.Range(-4, 4)); b.S.Fr = 0; b.S.Quit = 0; }
            var bot = new LacKiem.Bot.Bot(g); bot.Start();
            var r = new RunRec { Me = sect + "/" + (branch ?? c.Branch), Seed = seed, Timeline = timeline ? new List<string>() : null };
            r.Timeline?.Add($"# {r.Me} cấp {lvl:0}, chế độ {mode}, map {g.Map.Def.Name}; bot: " + string.Join(", ", pick.Select(b => $"{b.Def.Name} ({b.Def.Sect}/{b.Def.Branch}, {Game.BotPkMode(b.Def)}, hiếu chiến {b.Def.War:0.00}, cấp {b.S.Lvl:0})")));
            var open = new Dictionary<double, Fight>(); var done = new List<Fight>(); var fledOnce = new HashSet<string>(); var called = new HashSet<string>();
            var lastState = new Dictionary<double, string>(); var botGone = new Dictionary<string, double>();
            double deaths0 = c.Stat.Deaths; double t = 0, deadAt = -1e9; int ticks = (int)(mins * 60 / DT); double nextSec = 0;
            void Close(Fight f, object mind, string end)
            {
                f.T1 = t; f.End = end;
                if (mind != null)
                {
                    f.Combos += Get<int>(mind, "Combos"); f.LeapIns += Get<int>(mind, "LeapIns"); f.Escapes += Get<int>(mind, "Escapes");
                    f.Flees += Get<int>(mind, "Flees"); f.Casts += Get<int>(mind, "Casts"); f.Calls += Get<int>(mind, "Calls");
                }
                else { f.Combos = 0; f.LeapIns = 0; f.Escapes = 0; f.Flees = 0; f.Casts = Math.Max(0, f.Casts); f.Calls = 0; }
                done.Add(f);
            }
            for (int i = 0; i < ticks; i++)
            {
                foreach (var b in pick)
                {
                    b.On = true; b.S.Quit = 0; b.Stall = false; b.ActT = 1e12;
                    // Bot gục thì về thành hồi sinh: BOT_BACK giây sau mới quay lại bãi (như người thật), không đưa lại ngay
                    if (b.S.Map != field && !g.Pcs.Exists(x => g.PcBotId(x) == b.Def.Id))
                    {
                        if (!botGone.ContainsKey(b.Def.Id)) botGone[b.Def.Id] = t;
                        if (t - botGone[b.Def.Id] >= BOT_BACK || t < 1) { b.S.Map = field; b.Act = "luyen"; botGone.Remove(b.Def.Id); }
                    }
                }
                if (g.Map.Def.Id != field && !g.Dead)
                {
                    // Chết thì hồi sinh ở thành, nghỉ BACK_S giây rồi quay lại bãi như người thật; lọt sang map khác (cổng) thì đưa về bãi ngay.
                    // Các lượt đang đánh tính là bỏ
                    foreach (var kv in open.ToList()) { Close(kv.Value, null, "bỏ"); open.Remove(kv.Key); }
                    if (t - deadAt >= BACK_S || g.Map.Def.Town != true)
                    {
                        if (g.Map.Def.Town != true) { r.Left++; r.Timeline?.Add($"  {t,6:0.00}s   * người chơi lọt sang {g.Map.Def.Name}, đưa về bãi"); }
                        else r.Timeline?.Add($"  {t,6:0.00}s   * người chơi quay lại bãi");
                        g.Enter(field, home); bot.Start();
                    }
                }
                if (!bot.On && !g.Dead) bot.Start();
                bot.Tick(DT);
                // Người chơi đánh trả kẻ PK như người thật (auto chỉ tự đánh quái đang nhắm mình gần nhất, có thể mải đánh quái): có bot đang giao
                // chiến trong 10 ô mà lệnh đánh không nhắm bot nào thì nhắm bot gần nhất
                if (React && !g.Dead && g.Map.Def.Id == field && g.Player.State != "cast")
                {
                    Actor near = null; double nd = 10;
                    foreach (var a in g.Pcs) if (g.PcHostile(a) && a.Hp > 0) { double dd = Dist(a, g.Player); if (dd < nd) { nd = dd; near = a; } }
                    bool onPc = g.Order != null && g.Pcs.Exists(a => a.Id == g.Order.Target && g.PcHostile(a));
                    if (near != null && !onPc) { g.Attack(near.Id); r.Reacts++; }
                }
                g.Tick(DT); t += DT;
                foreach (var e in g.Events)
                {
                    if (e is DmgEvent de)
                    {
                        // Sát thương lên người chơi chia đều cho các bot đang giao chiến (ước); sát thương lên bot gán đúng bot
                        int nOpen = open.Count; if (de.ToPlayer && nOpen > 0) foreach (var f in open.Values) f.DmgOut += de.V / nOpen;
                        if (open.TryGetValue(de.Id, out var fb)) fb.DmgIn += de.V;
                    }
                    if (e is LogEvent le)
                    {
                        if (Environment.GetEnvironmentVariable("LK_DOSAT_DBG") == "1" && t < 30) Console.Error.WriteLine($"{t:0.00} log {le.Text}");
                        int gi = le.Text.IndexOf(" gọi "), ti = le.Text.IndexOf(" tới đánh hội đồng");
                        if (gi > 0 && ti > gi) { r.Calls++; foreach (var nm in le.Text.Substring(gi + 5, ti - gi - 5).Split(", ")) called.Add(nm); }
                        if (r.Timeline != null && (le.Text.Contains("hội đồng") || le.Text.Contains("đang đánh bạn") || le.Text.Contains("cừu nhân") || le.Text.Contains("trọng thương")))
                            r.Timeline.Add($"  {t,6:0.00}s   * {le.Text}");
                    }
                }
                g.Events.Clear();
                int hostile = 0;
                foreach (var a in g.Pcs.ToList())
                {
                    string id = g.PcBotId(a); bool h = g.PcHostile(a) && a.Hp > 0; if (h) hostile++;
                    var mind = MIND?.Invoke(g, new object[] { a });
                    lastState.TryGetValue(a.Id, out var st0); lastState[a.Id] = a.State;
                    if (h && !open.ContainsKey(a.Id) && !g.Dead && g.Player.Hp > 0)
                    {
                        var d = g.PcDef(a);
                        var f = new Fight { Bot = a.Name, Branch = d.Sect + "/" + d.Branch, Mode = Game.BotPkMode(d), Lvl = a.Lvl, T0 = t, T1 = -1, Called = called.Remove(a.Name), Returns = fledOnce.Contains(id) ? 1 : 0 };
                        f.Combos = -Get<int>(mind, "Combos"); f.LeapIns = -Get<int>(mind, "LeapIns"); f.Escapes = -Get<int>(mind, "Escapes"); f.Flees = -Get<int>(mind, "Flees"); f.Casts = -Get<int>(mind, "Casts"); f.Calls = -Get<int>(mind, "Calls");
                        open[a.Id] = f;
                        if (Environment.GetEnvironmentVariable("LK_DOSAT_DBG") == "1")
                        {
                            var pcsF = typeof(Game).GetField("pcs", BindingFlags.NonPublic | BindingFlags.Instance); var dict = pcsF.GetValue(g) as System.Collections.IDictionary; var ps = dict?[a.Id];
                            Console.Error.WriteLine($"{t:0.00} vào {a.Name}: Mem {ps?.GetType().GetField("Mem")?.GetValue(ps)} ByPlayer {ps?.GetType().GetField("ByPlayer")?.GetValue(ps)} Provoked {ps?.GetType().GetField("Provoked")?.GetValue(ps)} clock {g.C.Clock:0.00} dead {g.Dead}");
                        }
                        r.Timeline?.Add($"  {t,6:0.00}s   * {a.Name} ({f.Branch}, {f.Mode}{(f.Called ? ", được gọi tới" : "")}{(f.Returns > 0 ? ", quay lại báo thù" : "")}) vào giao chiến, cách {Dist(a, g.Player):0.0}, máu {100 * a.Hp / a.St.HpMax:0}%");
                    }
                    if (open.TryGetValue(a.Id, out var of))
                    {
                        of.HpMin = Math.Min(of.HpMin, Math.Max(0, a.Hp) / a.St.HpMax);
                        if (a.State == "leap" && st0 != "leap") of.Leaps++;
                        if (!h)
                        {
                            bool fled = (bool?)FLEE?.Invoke(g, new object[] { a }) == true || (bool?)GRUDGE?.Invoke(g, new object[] { a }) == true;
                            string end = a.Hp <= 0 ? "gục" : g.Dead ? "hạ người chơi" : fled ? "chạy thoát" : "bỏ";
                            Close(of, mind, end); open.Remove(a.Id);
                            if (end == "chạy thoát") fledOnce.Add(id);
                            if (end == "gục") r.Kills++;
                            r.Timeline?.Add($"  {t,6:0.00}s   * {a.Name} thôi giao chiến: {end}, máu {100 * Math.Max(0, a.Hp) / a.St.HpMax:0}%");
                        }
                    }
                }
                // Bot biến khỏi map giữa lượt (gục rồi về thành)
                foreach (var kv in open.ToList()) if (!g.Pcs.Exists(x => x.Id == kv.Key))
                {
                    if (Environment.GetEnvironmentVariable("LK_DOSAT_DBG") == "1") Console.Error.WriteLine($"{t:0.00} mất {kv.Value.Bot} id {kv.Key}; map {g.Map.Def.Id} (field {field}); Pcs {g.Pcs.Count}: {string.Join(",", g.Pcs.Select(x => x.Name + "#" + x.Id))}; dead {g.Dead}");
                    Close(kv.Value, null, "gục"); open.Remove(kv.Key); r.Kills++;
                }
                if (hostile >= 2 && Environment.GetEnvironmentVariable("LK_DOSAT_DBG") == "2")
                {
                    var pcsF = typeof(Game).GetField("pcs", BindingFlags.NonPublic | BindingFlags.Instance); var dict = pcsF.GetValue(g) as System.Collections.IDictionary;
                    string St(Actor a) { var ps = dict?[a.Id]; return $"by={ps?.GetType().GetField("ByPlayer")?.GetValue(ps)} prov={ps?.GetType().GetField("Provoked")?.GetValue(ps)} called={ps?.GetType().GetField("CalledBy")?.GetValue(ps) != null}"; }
                    Console.Error.WriteLine($"{r.Me} {t:0.00} hai bot: " + string.Join(" | ", g.Pcs.Where(a => g.PcHostile(a) && a.Hp > 0).Select(a => $"{a.Name} {a.State} chạy={(bool?)FLEE?.Invoke(g, new object[] { a })} {St(a)}")));
                }
                foreach (var f in open.Values) f.Gang = Math.Max(f.Gang, hostile);
                r.GangMax = Math.Max(r.GangMax, hostile); if (hostile >= 2) r.Gang2T += DT; else if (hostile == 1) r.Gang1T += DT;
                r.HpSum += Math.Max(0, g.Player.Hp) / g.Player.St.HpMax; r.Samples++;
                if (c.Stat.Deaths > deaths0 + r.Deaths)
                {
                    r.Deaths++; deadAt = t; if (r.Alive < 0) r.Alive = t; r.Timeline?.Add($"  {t,6:0.00}s   * người chơi gục ({hostile} bot đang đánh)");
                    foreach (var kv in open.ToList()) { Close(kv.Value, MIND?.Invoke(g, new object[] { g.Pcs.Find(x => x.Id == kv.Key) }), "hạ người chơi"); open.Remove(kv.Key); }
                }
                if (r.Timeline != null && t >= nextSec)
                {
                    nextSec += 1;
                    var hs = g.Pcs.Where(a => g.PcHostile(a)).ToList();
                    if (hs.Count > 0)
                        r.Timeline.Add($"  {t,6:0.0}s | ng {100 * g.Player.Hp / g.Player.St.HpMax:0}% {g.Player.State} | " + string.Join(" | ", hs.Select(a => $"{a.Name} {100 * a.Hp / a.St.HpMax:0}% {a.State}{((bool?)FLEE?.Invoke(g, new object[] { a }) == true ? " (chạy)" : "")} cách {Dist(a, g.Player):0.0}" + (a.State == "cast" && g.AllyCastN(a, out var cid) > 0 && cid != null && Skills.SKILL[cid] is SkillDef sk ? $" ra {sk.Name}" : ""))));
                }
            }
            foreach (var kv in open.ToList()) Close(kv.Value, MIND?.Invoke(g, new object[] { g.Pcs.Find(x => x.Id == kv.Key) }), "bỏ");
            r.Len = t; r.Fights = done;
            return r;
        }

        static double Dist(Actor a, Actor b) => Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y));
    }
}
