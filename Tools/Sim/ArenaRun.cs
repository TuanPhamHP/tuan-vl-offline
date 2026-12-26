// Đo trận lôi đài tự động: auto người chơi (Bot) đánh đấu thủ máy, đếm thắng thua nhưng chủ yếu là hành vi (chủ dự án 26/12/2026:
// "đừng chỉ test theo thống kê thắng thua, cần xem thời gian, số combo, hành vi bot"). Mọi số đo đọc từ state và sự kiện của Game
// như một người đứng xem (không móc vào bộ não đấu thủ), nên chạy được cả trên bản trước và sau khi sửa để so.
//
//   dotnet run -c Release --project Tools/Sim -- arena [số trận mỗi ô] [lọc phái đấu thủ] [số trận ghi diễn biến mỗi ô]
//   LK_ARENA_OUT=<thư mục> ghi bảng (bang.md) và diễn biến từng giây (dien-bien-*.txt)
//   LK_ARENA_ME=vodang:daogia,ngami:jx8  đổi danh sách nhân vật người chơi (mặc định 5 phái, nhánh đầu đánh được của mỗi phái)
//   LK_ARENA_BR=jx9  chỉ đánh với một nhánh đấu thủ
//   LK_PK_OFF=jx21,jx31  tắt kế đánh theo nhánh của các nhánh này ("all" là tắt hết), để so có và không có kế đánh
//   LK_ARENA_BUILDS=60,90  chỉ in bảng build đấu thủ (tiềm năng, chiêu, đồ, chỉ số) của mọi nhánh lên đài, theo hạng, ở các cấp này
//
// Định nghĩa (ghi lại ở docs/thiet-ke/loi-dai-ai.md mục Đo):
// - Combo: đấu thủ tung chiêu khống chế (choáng, trói, chậm) và chiêu đó dính lên người chơi, rồi tung tiếp chiêu có hồi chiêu khi người
//   chơi còn dính khống chế (cộng 0,8 giây ân hạn). Độ dài là số chiêu trong chuỗi; trúng trọn là mọi chiêu nối đều gây sát thương lên người
//   chơi trong 1,2 giây sau mốc phát (gán theo thời gian, gần đúng).
// - Né vùng: đấu thủ đứng trong vùng chiêu đang chạy của người chơi rồi ra khỏi vùng khi vùng còn chạy là né được; vùng tắt mà vẫn đứng
//   trong là không né. Chiêu quanh thân người chơi đang niệm phủ đấu thủ lúc bắt đầu niệm: ra khỏi bán kính trước mốc phát là né được.
// - Đúng khoảng cách: đấu thủ cận chiến cách người chơi tới 2,5 ô; đấu thủ đánh xa cách từ 3 tới 8 ô.
// - Hit & run: đấu thủ đánh xa dứt một chiêu rồi trong 2 giây tự lùi ra xa người chơi ít nhất 1,5 ô.
// - Bơm máu đúng lúc: uống khi máu dưới 55%. Chiêu hộ thân (tăng sức có khiên, giảm sát thương, phòng thủ) trong trận: đúng lúc khi máu dưới
//   60%, phí khi máu từ 90%.
// - Đứng yên: đấu thủ không ra đòn, không bị choáng, trói, không nhích quá 1 giây liền.
// - Đánh hụt ngoài tầm: chiêu đánh quanh thân, đánh trước mặt, lướt mà tới mốc phát người chơi ở ngoài tầm. Chiêu đạn, nhắm đất không gây
//   sát thương trong 1,2 giây sau mốc phát tính là hụt khác.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;

namespace LacKiem.Tools.SimRun
{
    public static class ArenaRun
    {
        const double DT = 0.05;

        /// <summary>Số đo một trận</summary>
        sealed class Fight
        {
            public string Me, Foe; public int Tier; public bool Win; public string Why;
            public double Len, FirstFoeHit = -1, FirstMyHit = -1, FoeHpEnd, MyHpEnd;
            public int Casts, Basics, Combos, ComboFull, ComboLen, DodgeOk, DodgeFail, LeapIn, LeapOut, HitRun, Pots, PotsOk, Guards, GuardsOk, GuardsWaste;
            public int Idle, MissRange, MissOther, Talk;
            public double InBand, Fought, MyCtrlT, FoeCtrlT, DmgFoe, DmgMe;
            public Dictionary<string, double> DmgBy = new Dictionary<string, double>();
            public Dictionary<string, int> Openers = new Dictionary<string, int>(), Closers = new Dictionary<string, int>(), TalkBy = new Dictionary<string, int>();
            public List<string> Timeline;
        }

        sealed class CastRec { public string Id; public SkillDef Sd; public double T0, Impact; public bool Ctrl, Landed, Hit, Checked, Missed; public double CtrlEnd; }

        public static int Run(string[] args)
        {
            var bl = Environment.GetEnvironmentVariable("LK_ARENA_BUILDS"); if (!string.IsNullOrEmpty(bl)) return Builds(bl);
            foreach (var b in (Environment.GetEnvironmentVariable("LK_PK_OFF") ?? "").Split(',')) if (b != "") PkPlans.OFF.Add(b);
            int per = args.Length > 1 && int.TryParse(args[1], out var pn) ? pn : 4;
            string only = args.Length > 2 && args[2] != "" && args[2] != "all" ? args[2] : null;
            int tlN = args.Length > 3 && int.TryParse(args[3], out var tn) ? tn : 1;
            string outDir = Environment.GetEnvironmentVariable("LK_ARENA_OUT");
            var me = (Environment.GetEnvironmentVariable("LK_ARENA_ME") ?? "vodang:daogia,ngami:jx8,duongmon:jx6,ngudoc:jx20,thieulam:jx2")
                .Split(',').Select(x => x.Split(':')).Select(x => (x[0], x.Length > 1 ? x[1] : null)).ToList();
            var all = new List<Fight>();
            var t0 = DateTime.Now;
            for (int tier = 0; tier < Arena.TIERS.Length; tier++)
                foreach (var foe in Arena.SECTS)
                {
                    if (only != null && foe != only) continue;
                    // Mỗi nhánh đấu thủ đánh đủ số trận như nhau (vòng 3: trước đây nhánh gieo ngẫu nhiên nên mỗi hạng gặp nhánh mạnh, yếu lệch nhau)
                    foreach (var fb in DuelProbe.Branches(foe))
                    {
                        var onlyBr = Environment.GetEnvironmentVariable("LK_ARENA_BR"); if (!string.IsNullOrEmpty(onlyBr) && fb != onlyBr) continue;
                        int k = 0;
                        foreach (var (ms, mb) in me)
                            for (int i = 0; i < per; i++, k++)
                            {
                                var f = One(ms, mb, foe, fb, tier, 1000 + i * 13 + ms.Length * 7, k < tlN);
                                if (f != null) all.Add(f);
                            }
                    }
                }
            var sb = new StringBuilder();
            sb.AppendLine($"Lôi đài tự động: {all.Count} trận, {(DateTime.Now - t0).TotalSeconds:0} giây chạy thật. Trần trận {Arena.TIME} giây.");
            sb.AppendLine();
            Table(sb, "Theo hạng", all.GroupBy(f => Arena.TIERS[f.Tier].Name));
            Table(sb, "Theo hạng và nhánh đấu thủ", all.GroupBy(f => Arena.TIERS[f.Tier].Name + " / " + f.Foe));
            Table(sb, "Theo nhân vật người chơi (mọi hạng)", all.GroupBy(f => f.Me));
            Combos(sb, all);
            if (Environment.GetEnvironmentVariable("LK_ARENA_DBG") == "1")
            {
                var d = new Dictionary<string, double>(); foreach (var f in all) foreach (var kv in f.DmgBy) d[kv.Key] = (d.TryGetValue(kv.Key, out var v) ? v : 0) + kv.Value;
                sb.AppendLine("## Sát thương theo chiêu (gán theo chiêu vừa tung, gần đúng)");
                foreach (var kv in d.Where(x => !x.Key.StartsWith("#")).OrderByDescending(x => x.Value).Take(30)) sb.AppendLine($"- {kv.Key}: {kv.Value:0} ({d["#" + kv.Key]:0} lần trúng, {kv.Value / d["#" + kv.Key]:0} mỗi lần)");
            }
            Console.Write(sb.ToString());
            if (outDir != null)
            {
                Directory.CreateDirectory(outDir);
                File.WriteAllText(Path.Combine(outDir, "bang.md"), sb.ToString());
                foreach (var f in all.Where(x => x.Timeline != null))
                    File.WriteAllText(Path.Combine(outDir, $"dien-bien-{f.Tier}-{f.Foe.Replace('/', '-')}-{f.Me.Replace('/', '-')}.txt"), string.Join("\n", f.Timeline) + "\n");
            }
            return 0;
        }

        /// <summary>Bảng build đấu thủ (Chars.BuildFighter) của mọi nhánh lên đài ở từng hạng: để soi và chép vào docs/thiet-ke/loi-dai-ai.md mục 9</summary>
        static int Builds(string lvls)
        {
            var sb = new StringBuilder(); var pn = new Dictionary<string, string> { ["coluc"] = "Sức", ["noinang"] = "Nội", ["thechat"] = "Gân", ["phanxa"] = "Thân", ["cambien"] = "Linh" };
            foreach (var ls in lvls.Split(','))
            {
                double lvl = double.Parse(ls, CultureInfo.InvariantCulture);
                sb.AppendLine($"## Cấp {lvl}"); sb.AppendLine("| Nhánh | Hạng | Tiềm năng | Chiêu (cấp) | Đồ | Sinh lực / nội lực | Ngoại / nội công | Ngoại / nội phòng |"); sb.AppendLine("|---|---|---|---|---|---|---|---|");
                foreach (var sect in Arena.SECTS)
                    foreach (var br in DuelProbe.Branches(sect))
                        for (int tier = 0; tier < FighterBuild.TIERS.Length; tier++)
                        {
                            var c = Chars.BuildFighter(new FighterSpec { Name = "Thử", Gender = sect == "ngami" ? "nu" : "nam", Sect = sect, Branch = br, Lvl = lvl, Tier = tier, Epoch = Economy.SIM_EPOCH, Seed = 7 });
                            var st = Chars.CalcStats(c);
                            string pot = string.Join(", ", Jx2Attrs.POT5.Where(k => c.Attr[k] > 0).OrderByDescending(k => c.Attr[k]).Select(k => pn[k] + " " + c.Attr[k]));
                            var sks = c.Skills.Where(kv => kv.Value > 0).Select(kv => (d: Skills.SKILL[kv.Key], lv: kv.Value)).Where(x => x.d != null && x.d.Kind != "passive").OrderByDescending(x => x.lv).ThenBy(x => x.d.Unlock);
                            string skl = string.Join(", ", sks.Select(x => x.d.Name + " " + x.lv));
                            var sm = new Dictionary<double, int>(); var other = new List<string>(); double plus = 0;
                            foreach (var sl in Items.SLOTS.Concat(KimXa.SLOTS).Concat(new[] { VanSuc.MU, VanSuc.AO, VanSuc.QUAN, VanSuc.TSUC, VanSuc.TSUC2 }).Distinct())
                            {
                                var it = c.Equip[sl]; if (it == null) continue; var tp = Jx2Items.Get(it.T);
                                if (tp != null && tp.Line == "sm") { sm[tp.LTier] = (sm.TryGetValue(tp.LTier, out var n) ? n : 0) + 1; plus = Math.Max(plus, it.Plus); }
                                else other.Add(Items.ItemName(it) + (it.Plus > 0 ? " +" + it.Plus : ""));
                            }
                            string eq = string.Join(", ", sm.Select(kv => $"bộ sư môn {kv.Key} ({kv.Value} món)")) + $" +{plus}" + (other.Count > 0 ? "; khác: " + string.Join(", ", other) : "");
                            sb.AppendLine($"| {sect}/{br} | {tier} | {pot} | {skl} | {eq} | {st.HpMax:0} / {st.MpMax:0} | {st.Patk:0} / {st.Matk:0} | {st.Pdef:0} / {st.Mdef:0} |");
                        }
            }
            Console.Write(sb.ToString());
            return 0;
        }

        static string N(double v, int d = 1) => double.IsNaN(v) ? "-" : v.ToString("F" + d, CultureInfo.InvariantCulture);
        static double Avg(IEnumerable<double> xs) { var l = xs.ToList(); return l.Count == 0 ? double.NaN : l.Average(); }

        static void Table(StringBuilder sb, string title, IEnumerable<IGrouping<string, Fight>> groups)
        {
            sb.AppendLine("## " + title);
            sb.AppendLine("| Nhóm | Trận | Thắng | Dài TB (min–max) | Trúng đầu (đấu thủ/người) | Chiêu/phút | Combo/trận | Dài combo | Trúng trọn | Né vùng | Khinh công (vào/ra) | Đúng tầm | Hit&run | Bình (đúng lúc) | Hộ thân (đúng/phí) | Đứng yên >1s | Hụt tầm/khác | Bị khống chế (giây, ng/đt) | Câu nói | Sát thương/giây (đt/ng) |");
            sb.AppendLine("|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|");
            foreach (var g in groups.OrderBy(x => x.Key))
            {
                var l = g.ToList(); int n = l.Count; double fought = l.Sum(f => f.Fought);
                int combos = l.Sum(f => f.Combos), dOk = l.Sum(f => f.DodgeOk), dAll = dOk + l.Sum(f => f.DodgeFail);
                sb.AppendLine($"| {g.Key} | {n} | {l.Count(f => f.Win)} | {N(Avg(l.Select(f => f.Len)), 0)} ({N(l.Min(f => f.Len), 0)}–{N(l.Max(f => f.Len), 0)}) | {N(Avg(l.Where(f => f.FirstFoeHit >= 0).Select(f => f.FirstFoeHit)))}/{N(Avg(l.Where(f => f.FirstMyHit >= 0).Select(f => f.FirstMyHit)))} | {N(l.Sum(f => f.Casts) / Math.Max(1, fought) * 60)} | {N(combos / (double)n, 2)} | {N(combos > 0 ? l.Sum(f => f.ComboLen) / (double)combos : double.NaN)} | {(combos > 0 ? N(100.0 * l.Sum(f => f.ComboFull) / combos, 0) + "%" : "-")} | {dOk}/{dAll} | {l.Sum(f => f.LeapIn)}/{l.Sum(f => f.LeapOut)} | {N(100 * l.Sum(f => f.InBand) / Math.Max(1e-9, fought), 0)}% | {l.Sum(f => f.HitRun)} | {l.Sum(f => f.Pots)} ({l.Sum(f => f.PotsOk)}) | {l.Sum(f => f.GuardsOk)}/{l.Sum(f => f.GuardsWaste)} trên {l.Sum(f => f.Guards)} | {l.Sum(f => f.Idle)} | {l.Sum(f => f.MissRange)}/{l.Sum(f => f.MissOther)} | {N(Avg(l.Select(f => f.MyCtrlT)))}/{N(Avg(l.Select(f => f.FoeCtrlT)))} | {l.Sum(f => f.Talk)} | {N(l.Sum(f => f.DmgFoe) / Math.Max(1e-9, fought), 0)}/{N(l.Sum(f => f.DmgMe) / Math.Max(1e-9, fought), 0)} |");
            }
            sb.AppendLine();
        }

        static void Combos(StringBuilder sb, List<Fight> all)
        {
            sb.AppendLine("## Chiêu mở và kết combo (mọi trận)");
            string Top(Func<Fight, Dictionary<string, int>> sel)
            {
                var d = new Dictionary<string, int>(); foreach (var f in all) foreach (var kv in sel(f)) d[kv.Key] = (d.TryGetValue(kv.Key, out var v) ? v : 0) + kv.Value;
                return string.Join(", ", d.OrderByDescending(x => x.Value).Take(12).Select(x => $"{x.Key} {x.Value}"));
            }
            sb.AppendLine("- Mở: " + Top(f => f.Openers));
            sb.AppendLine("- Kết: " + Top(f => f.Closers));
            sb.AppendLine("- Câu nói theo tình huống: " + Top(f => f.TalkBy));
            sb.AppendLine();
        }

        /// <summary>Nhánh của đấu thủ đang đấu (bản cũ: nhánh đầu của phái)</summary>
        static string FoeBranch(Game g) => DuelProbe.Branch(g);

        static bool Ctrl(Buff b) => b != null && !b.Good && (b.Stun == true || b.Root == true || (b.Slow ?? 0) > 0);
        static bool Guard(SkillDef sd) => sd?.Buff != null && ((sd.Buff.Shield ?? 0) > 0 || (sd.Buff.Dr ?? 0) > 0 || (sd.Buff.DefP ?? 0) > 0 || (sd.Buff.PShield ?? 0) > 0 || (sd.Buff.HalfDmg ?? 0) > 0 || sd.Buff.Block == true || (sd.Buff.Pdef ?? 0) > 0 || (sd.Buff.Mdef ?? 0) > 0);

        static Fight One(string mySect, string myBranch, string foeSect, string foeBranch, int tier, int seed, bool timeline)
        {
            var c = Chars.SimChar("Đấu sĩ", BotConfig.DefaultBot(), "tho"); c.Lvl = 30; c.Fame = 300; c.Side = Points.SIDE_TONG;
            if (int.TryParse(Environment.GetEnvironmentVariable("LK_ARENA_SEED"), out var fixSeed)) seed = fixSeed;
            var g = new Game(c, seed); g.Refresh();
            if (Environment.GetEnvironmentVariable("LK_ARENA_RAW") != "1" && !g.TestBoost(mySect, myBranch)) { Console.Error.WriteLine($"không đổi được sang {mySect}/{myBranch}"); return null; }
            // Hai bên mang bình như nhau: đấu thủ uống cùng bậc bình sinh lực người chơi mang (Game.StartDuel)
            if (Environment.GetEnvironmentVariable("LK_ARENA_NOPOT") != "1") { c.Pots["hp"][3] = 20; if (c.Pots["mp"] != null) c.Pots["mp"][3] = 20; }
            g.Refresh(); g.Player.Hp = g.Player.St.HpMax; g.Player.Mp = g.Player.St.MpMax;
            var bot = new LacKiem.Bot.Bot(g); bot.Start();
            if (!g.StartDuel(tier, foeSect, foeBranch)) { Console.Error.WriteLine("không thách đấu được: " + g.DuelWhy()); return null; }
            var d = g.Duel; double foeId = d.MobId; string foeName = d.Name;
            if (Environment.GetEnvironmentVariable("LK_ARENA_KIT") == "1")
            {
                string Fl(SkillDef s) => $"{s.Id} {s.Name} [{s.Kind} cd{s.Cd} cast{s.Cast} r{s.Range} R{s.Radius} coef{s.Coef:0.##} mp{s.Mp}{(s.Debuff != null ? " db" : "")}{(s.Toggle ? " toggle" : "")}{(s.Gather ? " gather" : "")}{(s.Wall.HasValue ? " wall" : "")}{(s.Trap ? " trap" : "")}{(s.Book ? " book" : "")}{(s.Swords.HasValue ? " swords" : "")}{(s.Ticks.HasValue ? " ticks" + s.Ticks : "")}{(s.Beats != null ? " beats" + s.Beats.Length : "")}{(s.Count.HasValue ? " n" + s.Count : "")}{(s.AttrK != null ? " attrK" : "")} unlock{s.Unlock}]";
                Console.Error.WriteLine("ĐẤU THỦ " + foeSect + "/" + FoeBranch(g) + ": " + string.Join("\n  ", (d.Kit ?? new List<SkillDef>()).Select(Fl)));
                Console.Error.WriteLine("NGƯỜI CHƠI: " + string.Join("\n  ", g.MySkills.Where(s => c.Skills[s.Id] > 0).Select(Fl)));
            }
            var f = new Fight { Me = mySect + "/" + (myBranch ?? c.Branch), Foe = foeSect + "/" + FoeBranch(g), Tier = tier, Timeline = timeline ? new List<string>() : null };
            bool ranged = (Skills.Branch(foeSect, FoeBranch(g))?.Role ?? "").Contains("xa");
            var casts = new List<CastRec>(); CastRec cur = null;
            double prevStateT = 0; string prevState = null; double fx0 = 0, fy0 = 0; bool started = false; double t = 0;
            double idleFor = 0; bool idleCounted = false;
            // Combo đang mở: hạn cuối, độ dài, chiêu mở, các chiêu nối
            double comboUntil = -1; var comboList = new List<CastRec>();
            // Né vùng: vùng của người chơi đang phủ đấu thủ
            var zoneIn = new Dictionary<double, bool>(); var zoneDone = new HashSet<double>();
            // Hit & run: chờ sau khi dứt chiêu
            double runFrom = -1, runX = 0, runY = 0;
            // Khinh công của đấu thủ (bản mới: trạng thái "leap")
            double leapD0 = -1;
            // Chiêu quanh thân người chơi đang niệm phủ đấu thủ
            double novaAt = -1; double novaR = 0; string myLast = null;
            var dmgToMe = new List<double>(); var tlEvents = new List<string>();
            int talkSeen = 0;
            void CloseCombo()
            {
                if (comboList.Count >= 2)
                {
                    f.Combos++; f.ComboLen += comboList.Count;
                    if (comboList.Skip(1).All(x => x.Hit)) f.ComboFull++;
                    Inc(f.Openers, comboList[0].Sd.Name); Inc(f.Closers, comboList[comboList.Count - 1].Sd.Name);
                }
                comboList.Clear(); comboUntil = -1;
            }
            for (int i = 0; i < (int)((Arena.TIME + Arena.READY + 5) / DT) && g.Duel != null; i++)
            {
                g.Tick(DT); if (Environment.GetEnvironmentVariable("LK_ARENA_IDLE") != "1") bot.Tick(DT); else g.Player.Hp = g.Player.St.HpMax;
                var foe = g.Mobs.Find(m => m.Id == foeId); var p = g.Player;
                if (g.Duel == null || foe == null) { g.Events.Clear(); break; }
                if (g.Duel.Wait > 0) { g.Events.Clear(); fx0 = foe.X; fy0 = foe.Y; prevState = foe.State; prevStateT = foe.StateT; continue; }
                if (!started && Environment.GetEnvironmentVariable("LK_ARENA_PROBE") is string probe)
                {
                    // Đo một đòn hai chiều bằng đúng Hit của Game (gọi qua phản chiếu): cùng chiêu, cùng hệ số, xem chênh do đâu
                    var hit = typeof(Game).GetMethod("Hit", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    var skAt = typeof(Game).GetMethod("SkillAt");
                    var sdP = (SkillDef)skAt.Invoke(g, new object[] { probe }); var sdF = d.Kit.Find(x => x.Id == probe) ?? sdP;
                    double run(Actor src, Actor dst, SkillDef sd) { double sum = 0; for (int k = 0; k < 400; k++) { dst.Hp = dst.St.HpMax; double h0 = dst.Hp; dst.Buffs.Clear(); hit.Invoke(g, new object[] { src, dst, sd.Coef, sd }); sum += h0 - dst.Hp; } g.Events.Clear(); return sum / 400; }
                    Console.Error.WriteLine($"PROBE {probe}: coefP {sdP.Coef:0.###} coefF {sdF.Coef:0.###} | ng→đt (chiêu ng) {run(p, foe, sdP):0} | đt→ng (chiêu đt) {run(foe, p, sdF):0} | đt→ng (chiêu ng) {run(foe, p, sdP):0} | ng→đt (chiêu đt) {run(p, foe, sdF):0}");
                    var a = p.St; var b = foe.St;
                    Console.Error.WriteLine($"  ng: Matk {a.Matk:0} [{a.MatkMin:0}-{a.MatkMax:0}] Patk {a.Patk:0} Mdef {a.Mdef:0} MdefP {a.MdefP:0.##} Pdef {a.Pdef:0} PdefP {a.PdefP:0.##} Crit {a.Crit:0.##} CritD {a.CritD:0.##} Dr {a.Dr:0.##} MArmor {a.MArmor:0} Hp {a.HpMax:0} Pts {(a.Pts == null ? "-" : string.Join(",", a.Pts.Select(x => x.ToString("0"))))} buffs {string.Join(",", p.Buffs.Select(x => x.Id))}");
                    Console.Error.WriteLine($"  đt: Matk {b.Matk:0} [{b.MatkMin:0}-{b.MatkMax:0}] Patk {b.Patk:0} Mdef {b.Mdef:0} MdefP {b.MdefP:0.##} Pdef {b.Pdef:0} PdefP {b.PdefP:0.##} Crit {b.Crit:0.##} CritD {b.CritD:0.##} Dr {b.Dr:0.##} MArmor {b.MArmor:0} Hp {b.HpMax:0} Pts {(b.Pts == null ? "-" : string.Join(",", b.Pts.Select(x => x.ToString("0"))))} buffs {string.Join(",", foe.Buffs.Select(x => x.Id))}");
                }
                if (!started) { started = true; }
                t = Arena.TIME - g.Duel.T;
                double dist = Math.Sqrt((foe.X - p.X) * (foe.X - p.X) + (foe.Y - p.Y) * (foe.Y - p.Y));
                f.Fought += DT;
                bool inBand = ranged ? dist >= 3 && dist <= 8 : dist <= 2.5; if (inBand) f.InBand += DT;
                if (p.Buffs.Exists(Ctrl)) f.MyCtrlT += DT;
                if (foe.Buffs.Exists(Ctrl)) f.FoeCtrlT += DT;
                // Sự kiện của nhịp này
                foreach (var e in g.Events)
                {
                    switch (e)
                    {
                        case DmgEvent de:
                            if (de.ToPlayer && de.Id == p.Id) { if (f.FirstFoeHit < 0) f.FirstFoeHit = t; dmgToMe.Add(t); f.DmgFoe += de.V; var k = "đt " + (casts.Count > 0 ? casts[casts.Count - 1].Sd.Name : "?") + (de.Dot == true ? " (độc)" : ""); f.DmgBy[k] = (f.DmgBy.TryGetValue(k, out var v0) ? v0 : 0) + de.V; f.DmgBy["#" + k] = (f.DmgBy.TryGetValue("#" + k, out var c0) ? c0 : 0) + 1; }
                            else if (de.Id == foeId) { if (f.FirstMyHit < 0) f.FirstMyHit = t; f.DmgMe += de.V; var k = "ng " + (myLast ?? "?") + (de.Dot == true ? " (độc)" : ""); f.DmgBy[k] = (f.DmgBy.TryGetValue(k, out var v0) ? v0 : 0) + de.V; f.DmgBy["#" + k] = (f.DmgBy.TryGetValue("#" + k, out var c0) ? c0 : 0) + 1; }
                            break;
                        case LogEvent le:
                            if (le.Text.StartsWith(foeName + " uống "))
                            {
                                f.Pots++; double hp = foe.Hp / foe.St.HpMax;
                                // Máu trước khi uống: phần hồi ngay đã cộng; ước bằng máu hiện tại trừ phần hồi gần nhất
                                if (lastHeal > 0) hp = Math.Max(0, (foe.Hp - lastHeal) / foe.St.HpMax);
                                if (hp < 0.55) f.PotsOk++;
                                tlEvents.Add($"uống bình lúc {N(hp * 100, 0)}% máu");
                            }
                            break;
                        case HealEvent he: if (Math.Abs(he.X - foe.X) < 1e-6 && Math.Abs(he.Y - foe.Y) < 1e-6) lastHeal = he.V; break;
                        case CastEvent ce:
                            myLast = ce.Skill != null ? Skills.SKILL[ce.Skill]?.Name ?? ce.Skill : null;
                            // Người chơi bắt đầu tung chiêu quanh thân phủ lên đấu thủ: ra khỏi bán kính trước mốc phát là né được
                            if (ce.Skill != null && Skills.SKILL[ce.Skill] is SkillDef ms && ms.Kind == "nova" && ms.Cd > 0 && dist < ms.Radius + foe.R)
                            { novaAt = t + p.CastDur * (ms.Impact ?? 0.45); novaR = ms.Radius; }
                            break;
                    }
                }
                lastHeal = 0;
                // Câu nói của đấu thủ (bản mới ghi vào DuelProbe)
                var talks = DuelProbe.Talks(g);
                for (; talkSeen < talks.Count; talkSeen++) { f.Talk++; Inc(f.TalkBy, talks[talkSeen].Sit); tlEvents.Add($"nói [{talks[talkSeen].Sit}] \"{talks[talkSeen].Text}\""); }
                // Ra đòn mới: trạng thái chuyển sang cast, hoặc cast lại từ đầu
                bool newCast = foe.State == "cast" && (prevState != "cast" || foe.StateT < prevStateT - 1e-9);
                if (newCast && foe.CastId != null)
                {
                    var sd = Skills.SKILL[foe.CastId];
                    if (sd != null)
                    {
                        bool isSkill = sd.Cd > 0;
                        if (isSkill) f.Casts++; else f.Basics++;
                        cur = new CastRec { Id = sd.Id, Sd = sd, T0 = t, Impact = t + foe.CastDur * (sd.Impact ?? 0.45), Ctrl = Ctrl(sd.Debuff) };
                        casts.Add(cur);
                        if (isSkill) tlEvents.Add($"tung {sd.Name}{(cur.Ctrl ? " (khống chế)" : "")} cách {N(dist)}");
                        if (Guard(sd) && sd.Kind == "buff") { f.Guards++; double hp = foe.Hp / foe.St.HpMax; if (hp < 0.6) f.GuardsOk++; else if (hp >= 0.9) f.GuardsWaste++; }
                        // Combo: chiêu có hồi chiêu tung khi người chơi còn dính khống chế (hay trong ân hạn)
                        if (isSkill && comboUntil >= 0 && t <= comboUntil && comboList.Count > 0) comboList.Add(cur);
                        else if (isSkill && comboUntil >= 0 && t > comboUntil) CloseCombo();
                    }
                }
                // Đánh giá các chiêu tới mốc: khống chế có dính không, có gây sát thương không, có ngoài tầm không
                foreach (var cr in casts)
                {
                    if (cr.Checked) continue;
                    if (!cr.Missed && t >= cr.Impact - 1e-9 && t < cr.Impact + DT * 1.5 && cr.Sd.Coef > 0)
                    {
                        string k = cr.Sd.Kind; double reach = k == "strike" ? (cr.Sd.Single ? cr.Sd.Range + 0.4 : cr.Sd.Radius + 0.7) + p.R : k == "nova" && cr.Sd.Ticks == null ? cr.Sd.Radius + p.R : k == "dash" ? cr.Sd.Radius + 1 + p.R : 1e9;
                        if (reach < 1e8 && dist > reach && cr.Sd.Rush != true) { cr.Missed = true; f.MissRange++; }
                    }
                    if (cr.Ctrl && !cr.Landed && t >= cr.Impact && t <= cr.Impact + 1.0)
                    {
                        var b = p.Buffs.Find(x => x.Id == cr.Id && Ctrl(x));
                        if (b != null)
                        {
                            cr.Landed = true; cr.CtrlEnd = t + (b.T ?? 0);
                            tlEvents.Add($"{cr.Sd.Name} dính ({(b.Stun == true ? "choáng" : b.Root == true ? "trói" : "chậm")} {N(b.T ?? 0)} giây)");
                            if (comboUntil < 0 || t > comboUntil) { CloseCombo(); comboList.Add(cr); }
                            comboUntil = Math.Max(comboUntil, cr.CtrlEnd + 0.8);
                        }
                    }
                    if (!cr.Hit && dmgToMe.Exists(x => x >= cr.Impact - 1e-9 && x <= cr.Impact + 1.2)) cr.Hit = true;
                    if (t > cr.Impact + 1.25)
                    {
                        cr.Checked = true;
                        if (cr.Sd.Coef > 0 && cr.Sd.Cd > 0 && !cr.Hit && !cr.Missed && (cr.Sd.Kind == "bolt" || cr.Sd.Kind == "blast")) f.MissOther++;
                    }
                }
                if (comboUntil >= 0 && t > comboUntil) CloseCombo();
                // Né vùng của người chơi
                foreach (var z in g.Zones)
                {
                    if (z.Owner != p.Id || z.T < 0 || z.T >= z.Dur || z.Follow.HasValue || z.Chase.HasValue || z.Wall || zoneDone.Contains(z.Id)) continue;
                    bool inside = Math.Sqrt((foe.X - z.X) * (foe.X - z.X) + (foe.Y - z.Y) * (foe.Y - z.Y)) < z.R + foe.R;
                    if (inside) zoneIn[z.Id] = true;
                    else if (zoneIn.ContainsKey(z.Id)) { f.DodgeOk++; zoneDone.Add(z.Id); zoneIn.Remove(z.Id); tlEvents.Add("ra khỏi vùng chiêu của người chơi"); }
                }
                foreach (var id in zoneIn.Keys.ToList()) if (!g.Zones.Exists(z => z.Id == id && z.T < z.Dur)) { f.DodgeFail++; zoneIn.Remove(id); zoneDone.Add(id); }
                // Chiêu quanh thân của người chơi đang niệm (đặt ở CastEvent phía trên)
                if (novaAt >= 0 && t >= novaAt) { if (dist >= novaR + foe.R) { f.DodgeOk++; tlEvents.Add("né chiêu quanh thân"); } else f.DodgeFail++; novaAt = -1; }
                // Hit & run
                if (ranged && prevState == "cast" && foe.State != "cast") { runFrom = t; runX = foe.X; runY = foe.Y; }
                if (runFrom >= 0)
                {
                    double ux = runX - p.X, uy = runY - p.Y, l = Math.Sqrt(ux * ux + uy * uy);
                    double away = l > 1e-6 ? ((foe.X - runX) * ux + (foe.Y - runY) * uy) / l : 0;
                    if (away >= 1.5) { f.HitRun++; runFrom = -1; tlEvents.Add("đánh xong lùi giãn khoảng cách"); }
                    else if (t - runFrom > 2 || foe.State == "cast") runFrom = -1;
                }
                // Khinh công
                if (foe.State == "leap" && prevState != "leap") leapD0 = dist;
                if (foe.State != "leap" && prevState == "leap" && leapD0 >= 0) { if (dist < leapD0 - 2) { f.LeapIn++; tlEvents.Add($"khinh công áp sát {N(leapD0)}→{N(dist)}"); } else if (dist > leapD0 + 2) { f.LeapOut++; tlEvents.Add($"khinh công thoát {N(leapD0)}→{N(dist)}"); } leapD0 = -1; }
                // Đứng yên quá 1 giây
                bool moved = Math.Abs(foe.X - fx0) > 0.01 || Math.Abs(foe.Y - fy0) > 0.01;
                bool held = foe.Buffs.Exists(b => !b.Good && (b.Stun == true || b.Root == true));
                if (!moved && foe.State != "cast" && foe.State != "leap" && !held) { idleFor += DT; if (idleFor > 1 && !idleCounted) { f.Idle++; idleCounted = true; } }
                else { idleFor = 0; idleCounted = false; }
                fx0 = foe.X; fy0 = foe.Y;
                // Diễn biến từng giây
                if (f.Timeline != null && (i % 20 == 0 || tlEvents.Count > 0))
                {
                    string st(Actor a) => a.State == "cast" && a.CastId != null ? "ra " + (Skills.SKILL[a.CastId]?.Name ?? a.CastId) : a.State;
                    string cc(Actor a) => string.Join("+", a.Buffs.Where(Ctrl).Select(b => b.Stun == true ? "choáng" : b.Root == true ? "trói" : "chậm")) + (Environment.GetEnvironmentVariable("LK_ARENA_BUFF") == "1" ? " [" + string.Join(",", a.Buffs.Where(b => b.Good).Select(b => b.Name ?? b.Id)) + "]" : "");
                    if (i % 20 == 0)
                        f.Timeline.Add($"{N(t, 1),6}s | ng ({N(p.X)},{N(p.Y)}) {N(100 * p.Hp / p.St.HpMax, 0)}% {st(p)} {cc(p)} | đt ({N(foe.X)},{N(foe.Y)}) {N(100 * foe.Hp / foe.St.HpMax, 0)}% nl {N(foe.Mp, 0)}/{N(foe.St.MpMax, 0)} {st(foe)} {cc(foe)} | cách {N(dist)}");
                    foreach (var ev in tlEvents) f.Timeline.Add($"{N(t, 2),7}s   * đấu thủ {ev}");
                }
                tlEvents.Clear();
                prevState = foe.State; prevStateT = foe.StateT;
                g.Events.Clear();
            }
            CloseCombo();
            var r = g.LastDuel; if (r == null) return null;
            f.Win = r.Win; f.Why = r.Why; f.Len = t;
            if (f.Timeline != null) f.Timeline.Insert(0, $"# {f.Me} đấu {f.Foe} ({Arena.TIERS[tier].Name}), {(f.Win ? "thắng" : "thua")} ({f.Why}) sau {N(t, 1)} giây");
            return f;
        }

        static double lastHeal;
        static void Inc(Dictionary<string, int> d, string k) => d[k] = (d.TryGetValue(k, out var v) ? v : 0) + 1;
    }
}
