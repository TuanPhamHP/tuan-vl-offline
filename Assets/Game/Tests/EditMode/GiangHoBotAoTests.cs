// Bot ảo thực hơn (docs/thiet-ke/giang-ho.md mục 14, chủ dự án chốt 28/12/2026): việc mới ở tầng thế giới (làm nhiệm vụ theo chuỗi thật, đi
// đường, trồng cây, treo máy, tụ tập), kịch bản hiện thân (đứng ở NPC quay mặt, tụ tập thành vòng, chăm cây, ngồi treo máy), vào và rời map
// qua cổng hay xa phu (G4), ưu tiên hiện thân khi đủ trần.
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
    public class GiangHoBotAoTests
    {
        const double DT = 0.05, H = 3600e3, AT21 = Economy.SIM_EPOCH + 13 * H;

        static Game NewGame(double lvl = 40, double seed = 3)
        {
            var c = Chars.NewChar("Thiếu hiệp", new NewLook { Gender = "nam" }, BotConfig.DefaultBot(), AT21);
            c.Lvl = lvl; var g = new Game(c, seed); g.GhOn = true; g.GhChatK = 0; g.Tick(DT); g.Events.Clear(); return g;
        }

        static void Run(Game g, double secs, Action each = null)
        {
            for (int i = 0, n = (int)(secs / DT); i < n; i++) { each?.Invoke(); g.Tick(DT); g.Events.Clear(); g.Player.Hp = g.Player.St.HpMax; }
        }

        static string FieldFor(double lv)
        {
            foreach (var m in World.MAPS)
                if (World.Open(m.Id) && m.Town != true && m.Camps != null && m.Camps.Count > 0 && m.Min <= lv && lv <= m.Max) return m.Id;
            return null;
        }

        /// <summary>Chỉ giữ online những bot trong keep (bot khác nghỉ game rất lâu), để kịch bản đang thử không bị người khác chen</summary>
        static void Only(Game g, params Game.GhLive[] keep)
        {
            foreach (var b in g.Gh) if (!keep.Contains(b)) { b.On = false; b.S.Quit = g.C.Epoch + 1e12; }
            foreach (var b in keep) { b.On = true; b.S.Quit = 0; }
        }

        static Actor PcOf(Game g, Game.GhLive b) => g.Pcs.FirstOrDefault(a => g.PcBot(a) == b);

        static double AngleGap(double a, double b) { double d = Math.Abs(a - b) % (2 * Math.PI); return d > Math.PI ? 2 * Math.PI - d : d; }

        [Test]
        public void ViecMoiDuNamLoaiTheoKieuLich()
        {
            // Tầng thế giới chọn đủ năm việc mới; kiểu lịch treo máy chủ yếu treo máy
            var g = NewGame(); g.Enter(World.HOME);
            var seen = new HashSet<string>(); int k3 = 0, k3treo = 0;
            for (int i = 0; i < 20 * 3600; i++)
            {
                g.Tick(DT); g.Events.Clear();
                if (i % 100 != 0) continue;
                foreach (var b in g.Gh)
                {
                    if (!b.On || b.Act == null) continue; seen.Add(b.Act);
                    if (b.Def.Kind == 3 && b.Act != "phoban") { k3++; if (b.Act == "treomay") k3treo++; }
                }
            }
            foreach (var a in new[] { "nhiemvu", "didung", "trongcay", "treomay", "tutap", "luyen", "thanh" }) Assert.IsTrue(seen.Contains(a), "có bot " + a);
            Assert.Greater(k3, 0); Assert.Greater((double)k3treo / k3, 0.5, "kiểu lịch treo máy chủ yếu treo máy");
            Assert.AreEqual("làm nhiệm vụ", Game.GhActName(new Game.GhLive { Act = "nhiemvu" }));
        }

        /// <summary>Map của giai đoạn đang làm theo dữ liệu nhiệm vụ: đi nhận ở thành người giao, đi trả ở thành người nhận, bước theo map của bước</summary>
        static string StageMap(Game.GhLive b)
        {
            var q = b.Q; if (q.Step < 0) return World.Npc(q.Def.Giver).Map;
            if (q.Step >= q.Def.Steps.Count) return World.Npc(Quests.ToOf(q.Def)).Map;
            var s = q.Def.Steps[q.Step];
            if (s.Kind == "talk" || s.Kind == "give" || s.Kind == "choose") return World.Npc(s.Npc).Map;
            return string.IsNullOrEmpty(s.Map) ? null : s.Map;
        }

        [Test]
        public void NhiemVuTheoChuoiThat()
        {
            // Bot làm nhiệm vụ đi qua đúng các bước của một việc có thật; map của bot đổi theo bước (thành người giao, map của bước)
            var g = NewGame(); g.Enter(World.HOME); Run(g, 1);
            var b = g.Gh.First(x => x.On && x.S.Lvl >= 12 && x.S.Lvl <= 60);
            int stages = 0, starts = 0; var maps = new HashSet<string>(); (QuestDef, int) last = (null, -9);
            for (int i = 0; i < 20 * 3600 && stages < 6; i++)
            {
                // Bot có thể thoát game hay hết chuỗi giữa chừng: cho làm lại việc khác, vẫn kiểm từng bước
                if (!b.On || b.Act != "nhiemvu" || b.Q == null)
                {
                    b.On = true; b.S.Quit = 0; Assert.IsTrue(g.GhSetAct(b, "nhiemvu"), "có việc hợp cấp"); starts++;
                    Assert.AreSame(b.Q.Def, Quests.QUEST[b.Q.Def.Id], "việc lấy từ dữ liệu nhiệm vụ của game");
                }
                g.Tick(DT); g.Events.Clear();
                if (b.Q == null || b.Act != "nhiemvu") continue;
                var expect = StageMap(b);
                if (expect != null) Assert.AreEqual(expect, b.S.Map, $"map đúng bước {b.Q.Def.Id}/{b.Q.Step}");
                maps.Add(b.S.Map);
                if ((b.Q.Def, b.Q.Step) != last) { stages++; last = (b.Q.Def, b.Q.Step); }
            }
            Assert.GreaterOrEqual(stages, 6, "qua được nhiều bước");
        }

        [Test]
        public void LamNhiemVuDungQuayMatVaoNpc()
        {
            // Bước ở NPC: bot hiện thân tới đứng cạnh đúng NPC, quay mặt vào NPC, đứng nói chuyện
            var g = NewGame(); g.Enter(World.HOME); g.GhViewCap = 24;
            var q = Quests.QUESTS.First(x => World.Npc(x.Giver)?.Map == World.HOME && x.Lvl <= 40 && string.IsNullOrEmpty(x.Sect));
            var npc = World.Npc(q.Giver);
            var b = g.Gh.First(x => x.Def.Kind != 3); Only(g, b); b.S.Lvl = Math.Max(10, q.Lvl + 1);
            Run(g, 6, () => { b.Act = "nhiemvu"; b.Q ??= new GhQuest { Def = q, Step = -1 }; b.Q.T = 1e6; b.S.Map = World.HOME; b.ActT = 1e9; });
            Actor a = null; bool talk = false, faced = false;
            Run(g, 40, () =>
            {
                b.Q.T = 1e6; a = PcOf(g, b); if (a == null) return;
                if (g.PcTalking(a)) talk = true;
                if (a.State == "idle" && Dist(a, npc.X, npc.Y) < 3 && AngleGap(a.Dir, Math.Atan2(npc.Y - a.Y, npc.X - a.X)) < 0.3) faced = true;
            });
            Assert.IsNotNull(a, "bot hiện thân trong thành");
            Assert.AreEqual("npc", g.PcJob(a));
            Assert.Less(Dist(a, npc.X, npc.Y), 3, "đứng cạnh người giao");
            Assert.IsTrue(faced, "quay mặt vào NPC"); Assert.IsTrue(talk, "đứng nói chuyện với NPC");
        }

        static double Dist(Actor a, double x, double y) => Math.Sqrt((a.X - x) * (a.X - x) + (a.Y - y) * (a.Y - y));

        [Test]
        public void TuTapDungVongQuayVaoGiua()
        {
            // Tụ tập: 3 tới 6 bot đứng vòng quanh một mốc trong thành, quay vào giữa
            var g = NewGame(); g.Enter(World.HOME); g.GhViewCap = 24; Run(g, 1);
            var b = g.Gh.First(x => x.On && !x.Stall);
            GhMeet m = null;
            for (int t = 0; t < 30 && (m == null || m.Map != World.HOME); t++) { Assert.IsTrue(g.GhSetAct(b, "tutap")); m = b.Meet; }
            Assert.AreEqual(World.HOME, m.Map, "hội ở thành người chơi đang đứng");
            Assert.GreaterOrEqual(m.Who.Count, GiangHo.TUTAP_N_MIN); Assert.LessOrEqual(m.Who.Count, GiangHo.TUTAP_N_MAX);
            var who = m.Who.ToArray(); Only(g, who);
            Run(g, 45, () => { m.Until = g.GhClockNow + 600; foreach (var x in who) { x.Act = "tutap"; x.ActT = 600; } });
            var here = who.Select(x => PcOf(g, x)).Where(a => a != null && g.PcJob(a) == "tutap" && a.State == "idle").ToList();
            Assert.GreaterOrEqual(here.Count, GiangHo.TUTAP_N_MIN, "đủ người đứng thành vòng");
            double cx = here.Average(a => a.X), cy = here.Average(a => a.Y);
            foreach (var a in here)
            {
                Assert.Less(Dist(a, cx, cy), GiangHo.TUTAP_R + 1.6, "đứng sát vòng");
                Assert.Less(AngleGap(a.Dir, Math.Atan2(cy - a.Y, cx - a.X)), 1.2, "quay vào giữa");
            }
        }

        [Test]
        public void TrongCayRoiDungCham()
        {
            // Trồng cây: bot tới chỗ trồng một cây (giữ trần số cây mỗi thành), đứng cạnh cây và có lúc làm động tác chăm cây
            var g = NewGame(); g.Enter(World.HOME); g.GhViewCap = 24;
            var b = g.Gh.First(x => x.Def.Kind != 3); Only(g, b); b.S.Lvl = 35;
            bool care = false; Actor a = null;
            Run(g, 120, () =>
            {
                b.Act = "trongcay"; b.ActT = 1e9; b.S.Map = World.HOME; b.Stall = false;
                a = PcOf(g, b); if (a != null && g.PcClip(a) == Game.CLIP_HAI) care = true;
            });
            var tree = g.GhTrees.FirstOrDefault(t => t.Owner == b.Def.Id);
            Assert.IsNotNull(tree, "bot trồng được cây");
            Assert.LessOrEqual(g.GhTrees.Count(t => t.P.Done == 0), GiangHo.TREE_MAX);
            Assert.IsNotNull(a); Assert.Less(Dist(a, tree.P.X, tree.P.Y), 2.2, "đứng cạnh cây");
            Assert.IsTrue(care, "có lúc làm động tác chăm cây");
        }

        [Test]
        public void TreoMayNgoiTrongThanhDanhQuanhBaiNgoaiMap()
        {
            // Treo máy: trong thành ngồi yên; ở map ngoài chỉ đánh quanh một bãi, không chạy xa
            var g = NewGame(); g.Enter(World.HOME); g.GhViewCap = 24;
            var b = g.Gh.First(x => x.Def.Kind != 3); Only(g, b); b.S.Lvl = 40;
            bool sat = false;
            Run(g, 60, () => { b.Act = "treomay"; b.ActT = 1e9; b.S.Map = World.HOME; var a = PcOf(g, b); if (a != null && g.PcSitting(a)) sat = true; });
            Assert.IsTrue(sat, "treo máy trong thành thì ngồi");

            var g2 = NewGame(); g2.Enter(FieldFor(40)); g2.GhViewCap = 24;
            var b2 = g2.Gh.First(x => x.Def.Kind != 3); Only(g2, b2); b2.S.Lvl = 40;
            // Theo từng lần hiện thân (gục thì về thành, hiện lại ở chỗ khác): lần hiện thân lâu nhất phải đứng quanh một bãi
            var byId = new Dictionary<double, List<(double x, double y)>>();
            Run(g2, 90, () =>
            {
                b2.Act = "treomay"; b2.ActT = 1e9; b2.S.Map = g2.Map.Def.Id;
                var a = PcOf(g2, b2); if (a == null || a.Hp <= 0) return;
                Assert.AreEqual("treo", g2.PcJob(a));
                if (!byId.TryGetValue(a.Id, out var l)) byId[a.Id] = l = new List<(double, double)>(); l.Add((a.X, a.Y));
            });
            var pts = byId.Values.OrderByDescending(l => l.Count).FirstOrDefault() ?? new List<(double x, double y)>();
            Assert.Greater(pts.Count, 100, "bot treo máy hiện thân ở map ngoài");
            var rest = pts.Skip(pts.Count / 3).ToList(); double mx = rest.Average(p => p.x), my = rest.Average(p => p.y);
            Assert.Less(rest.Max(p => Math.Sqrt((p.x - mx) * (p.x - mx) + (p.y - my) * (p.y - my))), GiangHo.TREO_ENGAGE + 6, "không chạy xa khỏi bãi");
        }

        [Test]
        public void UuTienNguoiLamViecHonNguoiDaoVuVo()
        {
            // Đủ trần: bot làm việc có mục đích được hiện thân trước, một bot dạo vu vơ phải nhường chỗ
            var g = NewGame(); g.Enter(World.HOME); g.GhViewCap = 3;
            var idle = g.Gh.Where(x => x.Def.Kind != 3).Take(3).ToArray();
            var q = Quests.QUESTS.First(x => World.Npc(x.Giver)?.Map == World.HOME && x.Lvl <= 40 && string.IsNullOrEmpty(x.Sect));
            var job = g.Gh.Where(x => x.Def.Kind != 3).Skip(3).First();
            Only(g, idle);
            Run(g, 12, () => { foreach (var x in idle) { x.Act = "thanh"; x.Stall = false; x.S.Map = World.HOME; x.ActT = 1e9; } });
            Assert.AreEqual(3, g.Pcs.Count, "đủ trần người dạo thành");
            job.On = true; job.S.Quit = 0; job.S.Lvl = Math.Max(10, q.Lvl + 1);
            Run(g, 30, () =>
            {
                foreach (var x in idle) { if (x.Act == "thanh") x.ActT = 1e9; }
                job.Act = "nhiemvu"; job.Q ??= new GhQuest { Def = q, Step = -1 }; job.Q.T = 1e6; job.S.Map = World.HOME; job.ActT = 1e9;
            });
            Assert.IsNotNull(PcOf(g, job), "bot làm nhiệm vụ được hiện thân");
            Assert.LessOrEqual(g.Pcs.Count, 3, "vẫn giữ trần");
            Assert.IsTrue(idle.Any(x => x.S.Map != World.HOME), "một bot dạo vu vơ được mời sang chỗ khác");
        }
    }

    /// <summary>Vòng 2: giành vật nhiệm vụ, thủ lĩnh (G2), cây của bot sống lâu ở tầng thế giới (G5)</summary>
    public class GiangHoBotAo2Tests
    {
        const double DT = 0.05, H = 3600e3, AT21 = Economy.SIM_EPOCH + 13 * H;

        static Game NewGame()
        {
            var c = Chars.NewChar("Thiếu hiệp", new NewLook { Gender = "nam" }, BotConfig.DefaultBot(), AT21);
            c.Lvl = 40; var g = new Game(c, 3); g.GhOn = true; g.GhChatK = 1; g.Tick(DT); g.Events.Clear(); return g;
        }

        static List<LogEvent> Run(Game g, double secs, Action each = null)
        {
            var r = new List<LogEvent>();
            for (int i = 0, n = (int)(secs / DT); i < n; i++)
            {
                each?.Invoke(); g.Tick(DT);
                foreach (var e in g.Events) if (e is LogEvent l) r.Add(l);
                g.Events.Clear(); g.Player.Hp = g.Player.St.HpMax;
            }
            return r;
        }

        static void Only(Game g, params Game.GhLive[] keep)
        {
            foreach (var b in g.Gh) if (!keep.Contains(b)) { b.On = false; b.S.Quit = g.C.Epoch + 1e12; }
            foreach (var b in keep) { b.On = true; b.S.Quit = 0; }
        }

        static void Away(Game g, QObj o, double d)
        {
            var p = PathFind.NearestFree(g.Map, new Pt(o.X + d, o.Y)) ?? PathFind.NearestFree(g.Map, new Pt(o.X - d, o.Y));
            g.Player.X = p.X; g.Player.Y = p.Y; g.Player.Path = new List<Pt>();
        }

        static string FieldFor(double lv)
        {
            foreach (var m in World.MAPS)
                if (World.Open(m.Id) && m.Town != true && m.Camps != null && m.Camps.Count > 0 && m.Min <= lv && lv <= m.Max) return m.Id;
            return null;
        }

        [Test]
        public void GianhVatDieuTraRoiVatHienLai()
        {
            // Bot làm cùng bước với người chơi tới lấy mất vật điều tra: vật biến, người chơi không được tiến độ, có câu cà khịa; vài chục giây
            // sau vật hiện lại đúng chỗ; trong lúc chờ, auto của người chơi tới đứng ở chỗ vật rồi làm tiếp khi vật hiện lại
            var g = NewGame(); g.GhGrabP = 1; g.GhGrabSayP = 1;
            var q = Quests.QUEST["q1"]; int step = q.Steps.FindIndex(x => x.Kind == "interact");
            g.C.Quests["q1"] = new QState { Step = step, N = 0 }; g.Enter(q.Steps[step].Map); g.GhViewCap = 24;
            var obj = g.Qobjs.Find(o => o.Quest == "q1"); Assert.IsNotNull(obj, "có vật điều tra");
            var b = g.Gh.First(x => x.Def.Kind != 3); Only(g, b); b.S.Lvl = 20;
            b.Act = "nhiemvu"; b.Q = new GhQuest { Def = q, Step = step, T = 1e6 }; b.S.Map = g.Map.Def.Id; b.ActT = 1e9;
            bool grabbed = false; var logs = new List<LogEvent>();
            for (int i = 0; i < 20 * 90 && !grabbed; i++)
            {
                b.Q.Step = step; b.Q.T = 1e6; Away(g, obj, 14);
                logs.AddRange(Run(g, DT)); grabbed = !g.Qobjs.Contains(obj) && g.QuestGrabAt("q1") != null;
            }
            logs.AddRange(Run(g, 3));
            Assert.IsTrue(grabbed, "bot giành mất vật điều tra");
            Assert.AreEqual(step, g.C.Quests["q1"].Step); Assert.AreEqual(0, g.C.Quests["q1"].N, "người chơi không được tiến độ");
            Assert.IsTrue(logs.Exists(l => l.Tone == "ln" && l.Text.StartsWith(b.Def.Name)), "giành được thì cà khịa trên kênh Lân cận");
            // Bot thôi làm (thoát game); auto của người chơi chờ ở chỗ vật rồi điều tra khi vật hiện lại
            Only(g); var auto = new LacKiem.Bot.Bot(g); auto.Cfg.AutoQuest = true; auto.Start();
            double left = g.QuestGrabLeft("q1"); Assert.Greater(left, 0); Assert.LessOrEqual(left, GiangHo.GIANH_BACK_MAX);
            bool waited = false;
            for (int i = 0; i < 20 * 120 && g.C.Quests["q1"]?.Step == step; i++)
            {
                auto.Tick(DT); g.Tick(DT); g.Events.Clear(); g.Player.Hp = g.Player.St.HpMax;
                if (g.QuestGrabAt("q1") != null && Math.Abs(g.Player.X - obj.X) + Math.Abs(g.Player.Y - obj.Y) < 1.5) waited = true;
            }
            Assert.IsTrue(waited, "auto tới chỗ vật đứng chờ");
            Assert.AreNotEqual(step, g.C.Quests["q1"]?.Step ?? -1, "vật hiện lại thì auto làm tiếp, không kẹt");
        }

        [Test]
        public void GianhThuLinhRoiThuLinhHienLai()
        {
            // Bot làm cùng bước tới gần vật thủ lĩnh thì gọi thủ lĩnh ra, hạ được là giành: người chơi không được tiến độ, thủ lĩnh hiện lại sau
            var g = NewGame(); g.GhGrabP = 1;
            var q = Quests.QUEST["q4"]; int step = q.Steps.FindIndex(x => x.Kind == "elite");
            g.C.Quests["q4"] = new QState { Step = step, N = 0 }; g.Enter(q.Steps[step].Map); g.GhViewCap = 24;
            var obj = g.Qobjs.Find(o => o.Quest == "q4"); Assert.IsNotNull(obj, "có vật thủ lĩnh");
            var b = g.Gh.First(x => x.Def.Kind != 3); Only(g, b); b.S.Lvl = 45;
            b.Act = "nhiemvu"; b.Q = new GhQuest { Def = q, Step = step, T = 1e6 }; b.S.Map = g.Map.Def.Id; b.ActT = 1e9;
            bool grabbed = false; var logs = new List<LogEvent>();
            for (int i = 0; i < 20 * 120 && !grabbed; i++)
            {
                b.Q.Step = step; b.Q.T = 1e6; Away(g, obj, 16);
                logs.AddRange(Run(g, DT)); grabbed = !g.Qobjs.Contains(obj) && g.QuestGrabAt("q4") != null;
            }
            Assert.IsTrue(grabbed, "bot hạ thủ lĩnh trước người chơi");
            Assert.AreEqual(step, g.C.Quests["q4"].Step, "người chơi không được tiến độ");
            Assert.IsTrue(logs.Exists(l => l.Text.Contains("hạ trước")), "báo thủ lĩnh bị người khác hạ trước");
            Only(g); Run(g, GiangHo.GIANH_BACK_MAX + 2, () => Away(g, obj, 16));
            Assert.IsTrue(g.Qobjs.Contains(obj), "thủ lĩnh hiện lại");
            Assert.IsFalse(obj.Mob.HasValue && obj.Mob.Value != 0, "chờ người chơi tới gần mới gọi ra");
        }

        [Test]
        public void CayCuaBotSongLauKhiRoiMap()
        {
            // Cây bot trồng không mất khi người chơi rời map; chín ở thành người chơi không đứng thì chủ cây (online) ra thu; quay lại thành vẫn
            // thấy cây đang lớn
            var g = NewGame(); g.Enter(World.HOME); g.GhViewCap = 24;
            var b = g.Gh.First(x => x.Def.Kind != 3); Only(g, b); b.S.Lvl = 35;
            Run(g, 120, () => { if (g.GhTreeOf(b.Def.Id) == null) { b.Act = "trongcay"; b.ActT = 1e9; b.S.Map = World.HOME; b.Stall = false; } });
            var t = g.GhTreeOf(b.Def.Id); Assert.IsNotNull(t, "bot trồng được cây");
            g.Enter(FieldFor(40)); Run(g, 1);
            Assert.IsTrue(g.GhTrees.Contains(t) && t.P.Done == 0, "rời thành thì cây vẫn đang lớn ở tầng thế giới");
            g.Enter(World.HOME); Run(g, 1);
            Assert.IsTrue(g.GhTrees.Contains(t) && t.P.Done == 0, "quay lại thành vẫn thấy cây");
            g.Enter(FieldFor(40)); g.C.Epoch += Plants.Of(t.P.Kind).Grow * 1000;
            Run(g, GiangHo.TREE_OFF_MAX + 15, () => { b.On = true; b.S.Quit = 0; });
            Assert.Greater(t.P.Done, 0, "cây chín ở thành khác thì chủ cây ra thu");
        }
    }

    /// <summary>Vào, rời map qua cổng hay xa phu (G4) và đi đường xuyên map: cần map JX2 có cổng thật</summary>
    public class GiangHoCongTests
    {
        const double DT = 0.05, H = 3600e3, AT21 = Economy.SIM_EPOCH + 13 * H;
        bool jx2Was;
        [SetUp] public void Jx2() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;

        static void Run(Game g, double secs, Action each = null)
        {
            for (int i = 0, n = (int)(secs / DT); i < n; i++) { each?.Invoke(); g.Tick(DT); g.Events.Clear(); g.Player.Hp = g.Player.St.HpMax; }
        }

        /// <summary>Các lối ra vào của map: tâm cổng chuyển map và chỗ Xa phu</summary>
        static List<(double x, double y)> Gates(Game g)
        {
            var r = new List<(double, double)>();
            if (g.Map.Portals != null) foreach (var o in g.Map.Portals) r.Add((o.X, o.Y));
            foreach (var n in World.NpcsOf(g.Map.Def.Id)) if (n.Role == "xaphu") r.Add((n.X, n.Y));
            return r;
        }

        static double NearGate(Game g, double x, double y) => Gates(g).Min(p => Math.Sqrt((p.x - x) * (p.x - x) + (p.y - y) * (p.y - y)));

        static Game Town()
        {
            var c = Chars.NewChar("Thiếu hiệp", new NewLook { Gender = "nam" }, BotConfig.DefaultBot(), AT21);
            c.Lvl = 40; var g = new Game(c, 3); g.GhOn = true; g.GhChatK = 0; g.Enter(World.HOME); g.GhViewCap = 24; g.Tick(DT); g.Events.Clear();
            // Đứng giữa hai lối (Xa phu phía bắc và cổng sang Bắc Tuyền Châu ở Tuyền Châu) để cả hai lối đều trong tầm nhìn
            var gs = Gates(g).OrderBy(p => Math.Abs(p.x - g.Player.X) + Math.Abs(p.y - g.Player.Y)).Take(2).ToList();
            var mid = PathFind.NearestFree(g.Map, new Pt((gs[0].x + gs[1].x) / 2, (gs[0].y + gs[1].y) / 2));
            g.Player.X = mid.X; g.Player.Y = mid.Y; g.Player.Path = new List<Pt>();
            return g;
        }

        static void Only(Game g, params Game.GhLive[] keep)
        {
            foreach (var b in g.Gh) if (!keep.Contains(b)) { b.On = false; b.S.Quit = g.C.Epoch + 1e12; }
            foreach (var b in keep) { b.On = true; b.S.Quit = 0; }
        }

        [Test]
        public void DangDiDuongDaiCoLucCuoiNguaKhinhCong()
        {
            // Dáng đi đường (G3): bot từ cấp 20 đi đường dài có lúc cưỡi ngựa (con ngựa có thật trong Mounts), bot đi bộ có lúc khinh công
            // Thành JX2 rộng (Tuyền Châu), bot đi từ cổng, xa phu vào, đi tới NPC xa nên có nhiều đường dài
            var g = Town();
            bool ride = false, leap = false;
            Run(g, 900, () =>
            {
                foreach (var a in g.Pcs)
                {
                    var r = g.PcRide(a); if (r != null) { ride = true; Assert.IsNotNull(Mounts.Get(r)); }
                    if (g.PkLeapOf(a) != null && a.State == "leap") leap = true;
                }
            });
            Assert.IsTrue(ride, "có bot cưỡi ngựa khi đi đường dài"); Assert.IsTrue(leap, "có bot khinh công trên đường");
        }

        [Test]
        public void VaoQuaCongRoiDiRaCong()
        {
            var g = Town(); Assert.GreaterOrEqual(Gates(g).Count, 2, "thành JX2 có cổng và xa phu");
            var b = g.Gh.First(x => x.Def.Kind != 3 && x.S.Lvl >= 10); Only(g); Run(g, 6);
            // Bot mới tới (sau lần đồng bộ đầu) hiện ra ở cổng hay chỗ xa phu gần người chơi
            Only(g, b); Actor a = null; double born = 1e9;
            Run(g, 12, () =>
            {
                b.Act = "thanh"; b.Stall = false; b.S.Map = g.Map.Def.Id; b.ActT = 1e9;
                if (a == null) { a = g.Pcs.FirstOrDefault(p => g.PcBot(p) == b); if (a != null) born = NearGate(g, a.X, a.Y); }
            });
            Assert.IsNotNull(a, "bot hiện thân"); Assert.Less(born, 4, "hiện ra ở lối vào");
            // Đổi việc sang map khác: đi ra lối gần nhất rồi mới biến
            b.S.Map = "jx105"; b.Act = "luyen"; double lx = a.X, ly = a.Y; bool leaving = false;
            Run(g, 40, () =>
            {
                b.S.Map = "jx105"; b.ActT = 1e9;
                if (g.Pcs.Contains(a)) { lx = a.X; ly = a.Y; if (g.PcLeaving(a)) leaving = true; }
            });
            Assert.IsTrue(leaving, "đi ra lối chứ không biến tại chỗ");
            Assert.IsFalse(g.Pcs.Contains(a), "tới lối thì biến");
            Assert.Less(NearGate(g, lx, ly), 4, "biến ở cổng hay xa phu");
        }

        [Test]
        public void DiDuongVaoMotCongRaCongKhac()
        {
            var g = Town();
            var b = g.Gh.First(x => x.Def.Kind != 3 && x.S.Lvl >= 10); Only(g); Run(g, 6);
            Only(g, b); Actor a = null; double born = 1e9, lx = 0, ly = 0;
            Run(g, 90, () =>
            {
                if (a == null) { b.Act = "didung"; b.Stall = false; b.S.Map = g.Map.Def.Id; b.ActT = 1e9; }
                var p = g.Pcs.FirstOrDefault(x => g.PcBot(x) == b);
                if (a == null && p != null) { a = p; born = NearGate(g, a.X, a.Y); }
                if (p != null) { lx = p.X; ly = p.Y; }
            });
            Assert.IsNotNull(a, "bot đi đường hiện thân"); Assert.Less(born, 4, "vào từ một lối");
            Assert.IsFalse(g.Pcs.Contains(a), "đi qua rồi biến");
            Assert.Less(NearGate(g, lx, ly), 4, "ra ở một lối khác");
            Assert.AreNotEqual(g.Map.Def.Id, b.S.Map, "sang map khác");
        }
    }
}
