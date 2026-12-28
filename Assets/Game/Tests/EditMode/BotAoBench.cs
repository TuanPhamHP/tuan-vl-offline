// Bench "Bot ảo thực hơn" (docs/thiet-ke/giang-ho.md mục 14): đo thời gian xử lý bot giang hồ mỗi nhịp (GhStep, PcSync, TickPcs) khi đủ 24 bot
// hiện thân trong thành và ở map luyện công. Không chạy mặc định (Explicit); chạy bằng
// nice -n 19 dotnet test Tools/Tests --filter "FullyQualifiedName~BotAoBench" --logger "console;verbosity=detailed"
using System;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    [Explicit("Bench, chạy tay"), Category("Bench")]
    public class BotAoBench
    {
        const double H = 3600e3, AT21 = Economy.SIM_EPOCH + 13 * H;

        static Game NewGame(double lvl)
        {
            var c = Chars.NewChar("Thiếu hiệp", new NewLook { Gender = "nam" }, BotConfig.DefaultBot(), AT21);
            // Nạp sẵn các bảng câu (khởi tạo tĩnh lần đầu tốn vài chục ms, không tính vào số đo)
            System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(GiangHoThoaiGen).TypeHandle);
            System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(GiangHoThoai).TypeHandle);
            System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(GiangHoTalk).TypeHandle);
            c.Lvl = lvl; var g = new Game(c, 3); g.GhOn = true; g.GhChatK = 0; return g;
        }

        static string FieldFor(double lv)
        {
            foreach (var m in World.MAPS)
                if (World.Open(m.Id) && m.Town != true && m.Camps != null && m.Camps.Count > 0 && m.Min <= lv && lv <= m.Max) return m.Id;
            return null;
        }

        /// <summary>
        /// Chạy secs giây game, mỗi nhịp ghim mọi bot online về map người chơi với cùng một việc (luyện công ở map ngoài, dạo thành trong
        /// thành; cùng mức ưu tiên nên không có cảnh mời nhau đi), để luôn đủ trần 24 bot hiện thân như lúc đông người; pin = false thì để bot
        /// làm việc tự nhiên. In thời gian trung bình mỗi nhịp 0,05 giây của từng phần (micro giây) và số bot hiện thân trung bình
        /// </summary>
        static void Bench(string name, Game g, double warm, double secs, bool pin = true)
        {
            g.GhViewCap = 24; string here = g.Map.Def.Id, act = g.Map.Def.Town == true ? "thanh" : "luyen";
            void Pin() { if (pin) foreach (var b in g.Gh) if (b.On) { b.S.Map = here; b.Act = act; b.ActT = 1e9; b.Stall = false; } }
            for (int i = 0, n = (int)(warm / 0.05); i < n; i++) { Pin(); g.Tick(0.05); g.Events.Clear(); }
            g.GhProfOn = true; for (int k = 0; k < 3; k++) { g.GhProf[k] = 0; g.GhProfN[k] = 0; }
            long pcs = 0; int ticks = (int)(secs / 0.05);
            int gc0 = GC.CollectionCount(0); long al0 = GC.GetAllocatedBytesForCurrentThread();
            var sw = System.Diagnostics.Stopwatch.StartNew();
            for (int i = 0; i < ticks; i++) { Pin(); g.Tick(0.05); g.Events.Clear(); pcs += g.Pcs.Count; }
            sw.Stop();
            double us(long t) => t * 1e6 / System.Diagnostics.Stopwatch.Frequency / ticks;
            double step = us(g.GhProf[0] - g.GhProf[1]), sync = us(g.GhProf[1]), tick = us(g.GhProf[2]);
            TestContext.Progress.WriteLine($"[{name}] {ticks} nhịp, bot hiện thân trung bình {(double)pcs / ticks:0.0}: GhStep {step:0.0} µs, PcSync {sync:0.0} µs, " +
                $"TickPcs {tick:0.0} µs, cộng {step + sync + tick:0.0} µs mỗi nhịp; cả Game.Tick {sw.Elapsed.TotalMilliseconds * 1000 / ticks:0.0} µs mỗi nhịp; dọn rác {GC.CollectionCount(0) - gc0} lần, cấp phát {(GC.GetAllocatedBytesForCurrentThread() - al0) / ticks / 1024.0:0.0} KB mỗi nhịp");
        }

        [Test]
        public void TrongThanh()
        {
            var g = NewGame(40); g.Enter(World.HOME);
            Bench("thành", g, 30, 300);
        }

        /// <summary>Trong thành, bot làm việc tự nhiên (sạp, nhiệm vụ, tụ tập, trồng cây, treo máy, dạo thành, vào ra qua cổng)</summary>
        [Test]
        public void TrongThanhTuNhien()
        {
            var g = NewGame(40); g.Enter(World.HOME);
            Bench("thành, việc tự nhiên", g, 30, 300, false);
        }

        [Test]
        public void MapNgoai()
        {
            var g = NewGame(40); var f = FieldFor(40); Assert.IsNotNull(f); g.Enter(f);
            Bench("map ngoài", g, 30, 300);
        }
    }
}
