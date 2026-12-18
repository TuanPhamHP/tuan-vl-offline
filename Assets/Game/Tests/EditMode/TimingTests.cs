// Port rút gọn của test/timing.ts và test/director.ts: mốc ra đòn mà Combat Director tính trước phải khớp ĐÚNG NHỊP sim thật
// (docs/thiet-ke/trinh-dien-chien-dau.md mục 4.4). Chạy sim, đọc mốc thật từng nhịp (đọc cả state riêng của Game bằng reflection,
// chỉ test mới được làm vậy), rồi so với dự đoán của Director ở nhịp ngay trước Impact, và nhịp phóng đạn Director suy ra.
using System.Collections.Generic;
using System.Reflection;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Present;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class TimingTests
    {
        static readonly FieldInfo PEND = typeof(Game).GetField("pend", BindingFlags.NonPublic | BindingFlags.Instance);
        static bool Fired(object pd) => pd != null && (bool)pd.GetType().GetField("Fired").GetValue(pd);
        static string SkillOf(object pd) => ((SkillDef)pd.GetType().GetField("Sd").GetValue(pd)).Id;

        /// <summary>Chạy n nhịp: drive ra lệnh như người chơi, Director nhận sự kiện như renderer, test so mốc thật với dự đoán</summary>
        static (int n, List<string> bad) Run(Game g, int n, System.Action drive)
        {
            var d = new Director(); var before = new Dictionary<string, double>(); var bad = new List<string>(); int seen = 0;
            object pend = PEND.GetValue(g); bool fired = Fired(pend);
            for (int i = 0; i < n; i++)
            {
                drive();
                g.Tick(Timing.DT);
                double now = Timing.TickOf(g.C.Clock); var evs = new List<GameEvent>(g.Events); g.Events.Clear();
                foreach (var e in evs) d.OnEvent(e, g, false);
                // Quan sát thưa như renderer: khi có sự kiện, hoặc mỗi 3 nhịp (khung vẽ khoảng 20 FPS)
                if (i % 3 == 0) d.Observe(g);
                var pd = PEND.GetValue(g); var p = g.Player;
                if (pd != null && Fired(pd) && !(pd == pend && fired))
                {
                    seen++; d.Tracks.TryGetValue(p.Id, out var tr); string k = tr != null ? p.Id + "@" + tr.Start : "";
                    if (tr == null || !before.TryGetValue(k, out var b) || b != now) bad.Add($"{SkillOf(pd)} nhịp {now}: dự đoán trước {(before.TryGetValue(k, out var b2) ? b2.ToString() : "không có")}");
                    if (tr?.Arch == "bolt") { d.Observe(g); if (tr.Impact != now) bad.Add($"{SkillOf(pd)}: phóng đạn {tr.Impact}, thật {now}"); }
                }
                pend = pd; fired = Fired(pd);
                foreach (var tr in d.Tracks.Values) before[tr.Actor + "@" + tr.Start] = tr.Impact;
                g.Player.Hp = g.Player.St.HpMax; g.Player.Mp = g.Player.St.MpMax;
            }
            return (seen, bad);
        }

        [Test]
        public void MocTrungCuaNguoiChoiKhopSim()
        {
            // Mọi chiêu chủ động của 6 phái trong chế độ Thử võ công (hình nhân đứng yên, không hồi chiêu)
            foreach (var sect in new[] { "tanthu", "thieulam", "vodang", "ngami", "duongmon", "ngudoc" })
            {
                var c = Chars.SimChar("Đo", BotConfig.DefaultBot()); var g = new Game(c, 7); g.StartTest(sect);
                var ss = g.MySkills.FindAll(s => s.Kind != "passive"); int k = 0;
                var (n, bad) = Run(g, 2400, () =>
                {
                    var p = g.Player; if (p.State == "cast" || g.Order != null) return;
                    var s = ss[k++ % ss.Count]; var t = g.Mobs.Find(m => m.Hp > 0); if (t == null) return;
                    if (Skills.SelfCast(s)) g.Use(s.Id); else g.Attack(t.Id, s.Id, false);
                });
                Assert.IsTrue(n >= ss.Count, $"{sect}: chỉ so được {n} đòn");
                Assert.IsEmpty(bad, $"{sect}: " + string.Join("; ", bad.GetRange(0, System.Math.Min(5, bad.Count))));
            }
        }

        [Test]
        public void QuaiDanhVaBanDanKhopSim()
        {
            // Đứng giữa bãi sói và cung thủ ở Hắc Phong Lĩnh, không đánh lại, để quái đánh gần và bắn đạn
            var c = Chars.SimChar("Bia", BotConfig.DefaultBot()); c.Lvl = 30; var g = new Game(c, 11);
            g.Enter("hacphong"); var camp = g.Map.Camps.Find(cp => World.MOBS[cp.Mob].Proj != null) ?? g.Map.Camps[0];
            g.Enter("hacphong", new Pt(camp.X, camp.Y));
            var d = new Director(); var before = new Dictionary<string, double>(); var tele = new Dictionary<string, double>(); int ok = 0; var bad = new List<string>();
            for (int i = 0; i < 3000; i++)
            {
                g.Tick(Timing.DT); double now = Timing.TickOf(g.C.Clock);
                var evs = new List<GameEvent>(g.Events); g.Events.Clear(); foreach (var e in evs) d.OnEvent(e, g, false);
                if (i % 3 == 0) d.Observe(g);
                foreach (var m in g.Mobs)
                {
                    if (m.State != "cast" || m.CastDur >= Timing.BOSS_CAST) continue;
                    double start = now - Js.Round(m.StateT / Timing.DT); string key = m.Id + "@" + start;
                    tele.TryGetValue(key, out var was); tele[key] = m.Tele ?? 0;
                    if (was == 1 && !(m.Tele > 0)) { ok++; if (!before.TryGetValue(key, out var b) || b != now) bad.Add($"{m.Name} nhịp {now}: dự đoán {(before.TryGetValue(key, out var b2) ? b2.ToString() : "không có")}"); }
                }
                foreach (var tr in d.Tracks.Values) before[tr.Actor + "@" + tr.Start] = tr.Impact;
                g.Player.Hp = g.Player.St.HpMax;
            }
            Assert.IsTrue(ok >= 20, $"quái chỉ ra đòn {ok} lần");
            Assert.IsEmpty(bad, string.Join("; ", bad.GetRange(0, System.Math.Min(5, bad.Count))));
        }

        [Test]
        public void CueSinhDungKhungVaTuoi()
        {
            // Một khung giật chứa nhiều nhịp: cue sinh với P nội suy theo vị trí nhịp trong khung, không bỏ cue nào khi tab hiện
            var c = Chars.SimChar("Khung", BotConfig.DefaultBot()); var g = new Game(c, 3); g.StartTest("vodang");
            var d = new Director(); var drops = new List<DropReason>(); d.OnDrop = (_, why) => drops.Add(why);
            var t = g.Mobs.Find(m => m.Hp > 0); g.Attack(t.Id, "dg_tichduong");
            int born = 0;
            for (int f = 0; f < 60; f++)
            {
                for (int s = 0; s < 3; s++) { g.Tick(Timing.DT); foreach (var e in g.Events) d.OnEvent(e, g, false); g.Events.Clear(); }
                foreach (var cue in d.Frame(g, 0.15, 1)) { born++; Assert.IsTrue(cue.PBirth >= d.Clock.Span.P0 - 1e-9 && cue.PBirth <= d.Clock.Span.P1 + 1e-9, "P lúc sinh ngoài khung"); }
            }
            Assert.IsTrue(born > 10, $"chỉ sinh {born} cue");
            Assert.IsFalse(drops.Contains(DropReason.Hidden) || drops.Contains(DropReason.Cut), "bỏ cue khi không ẩn, không gián đoạn");
            // Tab ẩn: không tạo cue
            int made = d.Stats.Made; g.Attack(t.Id, "dg_tichduong");
            for (int s = 0; s < 40; s++) { g.Tick(Timing.DT); foreach (var e in g.Events) d.OnEvent(e, g, true); g.Events.Clear(); }
            Assert.IsTrue(d.Stats.Drop[(int)DropReason.Hidden] > 0, "tab ẩn mà không bỏ cue nào");
        }
    }
}
