// Port gọn của test/sim.ts và scripts/sim.mjs: cho bot chạy không giao diện để đo nhịp lên cấp và soi lỗi kẹt.
// Chủ dự án chốt 18/12/2026: không cần in giống hệt bản web, chỉ in gọn các mốc cho mỗi phái.
//
//   dotnet run -c Release --project Tools/Sim -- <giờ> [phái] [số dòng log]
//   dotnet run -c Release --project Tools/Sim -- 64          # 5 phái song song
//   dotnet run -c Release --project Tools/Sim -- 3 ngudoc 40 # một phái, in 40 dòng log cuối
//
// Không có phái (hoặc phái là "" hay "all"): mỗi phái trong JOINABLE chạy một tiến trình con song song (như scripts/sim.mjs),
// vì bảng map dùng chung giữa các Game có thể không an toàn khi nhiều luồng cùng ghi; in kết quả theo thứ tự JOINABLE.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;

namespace LacKiem.Tools.SimRun
{
    public static class Program
    {
        public static int Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            // Đo trận lôi đài tự động (ArenaRun.cs): dotnet run -c Release --project Tools/Sim -- arena [số trận mỗi ô] [phái đấu thủ] [số trận ghi diễn biến]
            // Đo đồ sát tự động (DoSatRun.cs): dotnet run -c Release --project Tools/Sim -- dosat [số lượt mỗi nhân vật] [phút mỗi lượt] [số lượt ghi diễn biến]
            // Đo chiến trường tự động (ChienTruongRun.cs): dotnet run -c Release --project Tools/Sim -- ct [số trận] [số trận ghi diễn biến]
            if (args.Length > 0 && args[0] == "ct") { LacKiem.Data.Jx2Items.LoadDefault(); LacKiem.Data.Jx2Books.LoadDefault(); return ChienTruongRun.Run(args); }
            if (args.Length > 0 && args[0] == "dosat") { LacKiem.Data.Jx2Items.LoadDefault(); LacKiem.Data.Jx2Books.LoadDefault(); return DoSatRun.Run(args); }
            if (args.Length > 0 && args[0] == "arena") { if (Environment.GetEnvironmentVariable("LK_JX2ITEMS") != "0") LacKiem.Data.Jx2Items.LoadDefault(); if (Environment.GetEnvironmentVariable("LK_JX2BOOKS") != "0") LacKiem.Data.Jx2Books.LoadDefault(); return ArenaRun.Run(args); }
            // Đồ JX2 (Jx2Data/items.tsv, Tools/Jx2Gen/gen_items.py) như trong game; LK_JX2ITEMS=0 chạy với đồ lớp nền cũ để so mốc
            if (Environment.GetEnvironmentVariable("LK_JX2ITEMS") != "0") LacKiem.Data.Jx2Items.LoadDefault();
            // LK_JX2ATTRS=0: đồ JX2 nhưng dòng thuộc tính theo luật cũ (không dòng cố định, dòng ngẫu nhiên kiểu cũ) để so mốc đợt 7a
            if (Environment.GetEnvironmentVariable("LK_JX2ATTRS") == "0") LacKiem.Data.Jx2Attrs.Unload();
            double hours = args.Length > 0 ? Js.ParseFloat(args[0]) : 2;
            if (double.IsNaN(hours)) hours = 2;
            string only = args.Length > 1 && args[1] != "" && args[1] != "all" ? args[1] : null;
            double ln = args.Length > 2 ? Js.ParseInt(args[2]) : 0;
            int logN = double.IsNaN(ln) ? 0 : (int)Math.Max(0, ln);
            if (only != null) { RunOne(hours, only, logN); return 0; }
            return RunAll(args, hours, logN);
        }

        /// <summary>Mỗi phái một tiến trình con chạy lại chính chương trình này với tham số phái; in theo thứ tự JOINABLE khi xong hết</summary>
        static int RunAll(string[] args, double hours, int logN)
        {
            string exe = Environment.ProcessPath;
            string dll = typeof(Program).Assembly.Location;
            bool viaDotnet = exe == null || System.IO.Path.GetFileNameWithoutExtension(exe) == "dotnet";
            var procs = new List<(string sect, Process p, StringBuilder o)>();
            foreach (var s in Skills.JOINABLE)
            {
                var psi = new ProcessStartInfo(viaDotnet ? "dotnet" : exe) { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false, StandardOutputEncoding = Encoding.UTF8 };
                if (viaDotnet) psi.ArgumentList.Add(dll);
                psi.ArgumentList.Add(Js.Num(hours)); psi.ArgumentList.Add(s); psi.ArgumentList.Add(logN.ToString());
                var o = new StringBuilder(); var p = new Process { StartInfo = psi };
                p.OutputDataReceived += (_, e) => { if (e.Data != null) lock (o) o.AppendLine(e.Data); };
                p.ErrorDataReceived += (_, e) => { if (e.Data != null) lock (o) o.AppendLine(e.Data); };
                p.Start(); p.BeginOutputReadLine(); p.BeginErrorReadLine();
                procs.Add((s, p, o));
            }
            int code = 0;
            foreach (var (s, p, o) in procs) { p.WaitForExit(); if (p.ExitCode != 0) code = 1; Console.Write(o.ToString()); }
            return code;
        }

        static void RunOne(double hours, string s, int logN)
        {
            // Bắt đầu là Tân Thủ, auto tự bái sư phái s khi đủ cấp
            var cfg = BotConfig.DefaultBot(); cfg.AutoSect = s;
            // LK_BRANCH=<id nhánh>: chọn nhánh khi bái sư (mặc định nhánh đầu của phái), để chạy thử từng hệ phái
            cfg.AutoBranch = Environment.GetEnvironmentVariable("LK_BRANCH") ?? "";
            // LK_SUMON=0: tắt việc sư môn của auto, để so mốc trước và sau khi có nhiệm vụ sư môn
            if (Environment.GetEnvironmentVariable("LK_SUMON") == "0") cfg.SectJobs = false;
            var sw = Stopwatch.StartNew();
            var g = new Game(Chars.SimChar("Test", cfg), 42); var b = new LacKiem.Bot.Bot(g); b.Start();
            string joined = ""; int qn = 0; var qt = new List<string>();
            var marks = new SortedDictionary<int, string>(); int stuck = 0, broke = 0; long lastKill = 0, maxIdle = 0;
            long idleAt = long.TryParse(Environment.GetEnvironmentVariable("LK_IDLE"), out var ia) ? ia : 0;
            var logs = new List<string>(); var deathBy = new Dictionary<string, int>();
            // Số lần tung từng chiêu (theo thứ tự tung lần đầu) và số nhịp đang cưỡi ngựa (thú cưỡi, Game.Mount.cs)
            var casts = new InsertionMap<string, int>(); long ride = 0;
            long n = (long)(hours * 72000);
            for (long i = 0; i < n; i++)
            {
                g.Tick(0.05); b.Tick(0.05);
                foreach (var e in g.Events)
                {
                    b.OnEvent(e);
                    switch (e)
                    {
                        case LevelEvent le: if (le.Lvl % 10 == 0) marks[(int)le.Lvl] = Js.Fixed(i / 72000.0, 2) + "h"; break;
                        case DeathEvent de: { string k = de.By + "@" + Js.Num(g.C.Lvl); deathBy[k] = (deathBy.TryGetValue(k, out var dn) ? dn : 0) + 1; break; }
                        case KillEvent _: lastKill = i; break;
                        case CastEvent ce: if (ce.Skill != null) casts[ce.Skill] = (casts.TryGet(ce.Skill, out var cn) ? cn : 0) + 1; break;
                        case SectEvent _: joined = "lv" + Js.Num(g.C.Lvl) + " " + Js.Fixed(i / 72000.0, 2) + "h"; break;
                        case LogEvent lg:
                            if (lg.Text.StartsWith("Bị kẹt", StringComparison.Ordinal)) stuck++;
                            if (lg.Text.Contains("đã hỏng")) broke++;
                            if (logN > 0) logs.Add(Js.Fixed(i / 1200.0, 1) + "m " + lg.Text);
                            break;
                    }
                }
                if (g.C.Qdone.Count != qn) { qn = g.C.Qdone.Count; qt.Add(g.C.Qdone[qn - 1] + " " + Js.Fixed(i / 72000.0, 2) + "h"); }
                g.Events.Clear(); long idle = i - lastKill; if (idle > maxIdle) maxIdle = idle; if (g.Riding) ride++;
                // LK_IDLE=<giây>: ghi lại lúc khoảng không hạ được quái vượt ngưỡng (soi chỗ auto đứng lâu)
                if (idleAt > 0 && idle == idleAt * 20) Console.Error.WriteLine(Js.Fixed(i / 1200.0, 1) + "m [nghỉ " + idleAt + "s] " + b.Status + " | máu " + Js.Fixed(g.Player.Hp, 0) + "/" + Js.Fixed(g.Player.St.HpMax, 0) + " | nội lực " + Js.Fixed(g.Player.Mp, 0) + "/" + Js.Fixed(g.Player.St.MpMax, 0));
                if (logN > 0 && logs.Count > logN * 4) logs.RemoveRange(0, logs.Count - logN);
            }
            var sb = new StringBuilder();
            if (logN > 0) foreach (var l in logs.Skip(Math.Max(0, logs.Count - logN))) sb.AppendLine(l);
            var c = g.C; int mainDone = c.Qdone.Count(id => Quests.QUEST[id].Line == "main");
            var lv = string.Join(" ", new[] { 10, 20, 30, 40, 50, 60 }.Select(l => "c" + l + "=" + (marks.TryGetValue(l, out var h) ? h : "-")));
            // Nhiệm vụ cốt truyện, thế giới đã trả (the-gioi-v2.md) ghi sau số hồi chính tuyến khi có
            int arcDone = c.Qdone.Count(id => Quests.QUEST[id].Line == "arc"), worldDone = c.Qdone.Count(id => Quests.QUEST[id].Line == "world");
            string side = arcDone + worldDone > 0 ? " cốt truyện " + arcDone + " thế giới " + worldDone : "";
            // Nhiệm vụ sư môn (nhiem-vu-v2.md mục 6): số việc đã trả, số vòng đã khép, điểm sư môn, số việc auto đã bỏ
            var sm = g.Sumon; string sumon = " | sư môn " + Js.Num(sm.Done) + " việc, " + Js.Num(sm.Rounds) + " vòng, " + Js.Num(sm.Pts) + " điểm" + (b.SectDropped > 0 ? ", bỏ " + b.SectDropped : ""); sumon += " | danh vọng " + Js.Num(c.Fame);
            sb.AppendLine(s.PadRight(9) + " nhập phái " + (joined == "" ? "CHƯA" : joined) + " | lv" + Js.Num(c.Lvl) + " q" + mainDone + side + sumon + " | " + lv);
            sb.AppendLine("   chết " + Js.Num(c.Stat.Deaths) + " boss " + Js.Num(c.Stat.Bosses) + " kills " + Js.Num(c.Stat.Kills)
                + " | kẹt " + stuck + ", hỏng " + broke + ", nghỉ lâu nhất " + Js.Fixed(maxIdle / 20.0, 0) + "s"
                + " | tiền " + Js.Num(c.Money) + " linh thạch " + Js.Num(c.LsK) + " sắt " + Js.Num(c.Iron)
                + " | " + sw.ElapsedMilliseconds + "ms | " + b.Status);
            sb.AppendLine("   " + (side == "" ? "chính tuyến " : "đã trả ") + string.Join(", ", qt));
            if (b.Skipped.Any()) sb.AppendLine("   auto bỏ qua " + string.Join(", ", b.Skipped));
            if (deathBy.Count > 0) sb.AppendLine("   chết bởi " + string.Join(", ", deathBy.Select(kv => kv.Key + "×" + kv.Value)));
            if (casts.Count > 0) sb.AppendLine("   số lần tung chiêu " + string.Join(", ", casts.Select(kv => kv.Key + "×" + kv.Value)));
            if (c.Mounts != null && c.Mounts.Count > 0) sb.AppendLine("   thú cưỡi " + string.Join(", ", c.Mounts) + " | đang dùng " + c.Mount + " | cưỡi " + Js.Fixed(ride * 100.0 / Math.Max(1, n), 1) + "% thời gian");
            Console.Write(sb.ToString());
        }
    }
}
