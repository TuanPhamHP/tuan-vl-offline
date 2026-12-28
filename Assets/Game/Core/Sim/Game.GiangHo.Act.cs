// Bot ảo thực hơn (chủ dự án chốt 28/12/2026, docs/thiet-ke/giang-ho.md mục 14), tầng thế giới: việc mới của bot. Làm nhiệm vụ theo chuỗi
// thật trong QuestsJx2 (người giao ở thành, map của từng bước), đi đường xuyên qua một map, trồng cây, treo máy, tụ tập quanh một mốc trong
// thành. Hiện thân của các việc này ở Game.GiangHo.Script.cs. Ngẫu nhiên đi qua GhNext (RNG giang hồ); sim tắt giang hồ nên mốc sim không đổi.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    /// <summary>Việc nhiệm vụ bot đang làm: việc, giai đoạn (−1 đi nhận ở người giao, 0..n−1 các bước, n đi trả), giây còn lại của giai đoạn</summary>
    public sealed class GhQuest { public QuestDef Def; public int Step; public double T; }

    /// <summary>
    /// Một hội tụ tập trong thành: thành, mốc (Key: "entry" là điểm vào thành, còn lại là id NPC), người trong hội, giờ tan và giờ nói câu kế
    /// (đồng hồ giang hồ)
    /// </summary>
    public sealed class GhMeet { public string Map, Key; public readonly List<Game.GhLive> Who = new List<Game.GhLive>(); public double Until, TalkAt; }

    public partial class Game
    {
        /// <summary>Các hội tụ tập đang có (chỉ trong phiên)</summary>
        public readonly List<GhMeet> GhMeets = new List<GhMeet>();
        /// <summary>
        /// Việc nhiệm vụ bot làm được (Quests.QUESTS: thế giới JX2 là các chuỗi QuestsJx2; người giao, người nhận, mọi map của bước đều đang mở);
        /// dựng một lần cho mỗi thế giới (World.JX2_ONLY)
        /// </summary>
        static List<QuestDef> ghQuestPool; static bool ghQuestPoolJx2;

        /// <summary>Tên việc của bot cho bảng Giang hồ, lệnh online</summary>
        public static string GhActName(GhLive g)
        {
            if (g.Stall) return "bày sạp";
            switch (g.Act)
            {
                case "thanh": return "dạo thành";
                case "phoban": return "đi phó bản";
                case "nhiemvu": return "làm nhiệm vụ";
                case "didung": return "đi đường";
                case "trongcay": return "trồng cây";
                case "treomay": return "treo máy";
                case "tutap": return "tụ tập";
            }
            return "luyện công";
        }

        /// <summary>
        /// Ép một bot online làm việc act ngay ("nhiemvu", "didung", "trongcay", "treomay", "tutap", "luyen", "thanh"); test và công cụ soi
        /// dùng, game không gọi. false là không bắt đầu được (thiếu nhiệm vụ hợp cấp, thiếu thành)
        /// </summary>
        public bool GhSetAct(GhLive g, string act)
        {
            if (g == null || !g.On) return false;
            GhMaps(); GhActEnd(g); g.Stall = false;
            if (act == "luyen" || act == "thanh")
            {
                var m = act == "luyen" ? GhFieldForA(g.S.Lvl) : ghTowns.Count > 0 ? ghTowns[0] : null;
                g.Act = act; g.S.Map = m?.Id ?? World.HOME; g.ActT = GiangHo.ACT_MIN * 60; return true;
            }
            return GhStartNew(g, act);
        }

        /// <summary>Chọn việc mới trong phần trước đây là luyện công: trọng số theo tính cách và kiểu lịch (GiangHo.ACT_*); còn lại luyện công</summary>
        string GhPickNew(GhLive g)
        {
            var d = g.Def; var k = GiangHo.ACT_KIND[Math.Max(0, Math.Min(GiangHo.ACT_KIND.Length - 1, d.Kind))];
            double x = GhNextA();
            if ((x -= GiangHo.ACT_NV * k[0]) < 0) return "nhiemvu";
            if ((x -= (GiangHo.ACT_TREO + GiangHo.ACT_TREO_GRIND * d.Grind) * k[1]) < 0) return "treomay";
            if ((x -= GiangHo.ACT_DIDUNG * k[2]) < 0) return "didung";
            if (g.S.Lvl >= 10 && (x -= GiangHo.ACT_CAY * k[3]) < 0) return "trongcay";
            if ((x -= (GiangHo.ACT_TUTAP + GiangHo.ACT_TUTAP_FUN * d.Fun) * k[4]) < 0) return "tutap";
            return "luyen";
        }

        /// <summary>Bắt đầu việc mới act cho bot (đặt Act, map, thời gian); false là không làm được, GhPickAct quay về luyện công</summary>
        bool GhStartNew(GhLive g, string act)
        {
            switch (act)
            {
                case "nhiemvu": return GhQuestStart(g);
                case "didung": return GhTripStart(g);
                case "tutap": return GhMeetJoin(g);
                case "trongcay":
                    {
                        // Đã có cây chưa thu thì về đúng thành có cây (mỗi bot một cây, G5)
                        var t = GhTreeOf(g.Def.Id)?.P.Map ?? GhTownPick(GiangHo.PICK_HERE_TOWN); if (t == null) return false;
                        g.Act = act; g.S.Map = t; g.ActT = GiangHo.CAY_MIN * 60 * (0.5 + GhNextA()); return true;
                    }
                case "treomay":
                    {
                        // Treo máy: phần lớn ở map luyện công hợp cấp (có lúc đúng map người chơi), có lúc ngồi yên trong thành
                        var here = Map?.Def; double lv = g.S.Lvl; string m;
                        if (GhNextA() < GiangHo.TREO_TOWN) m = GhTownPick(GiangHo.PICK_HERE_TOWN);
                        else
                        {
                            bool fieldHere = here != null && here.Town != true && World.Open(here.Id) && here.Min <= lv + 3 && lv <= here.Max + 8;
                            m = fieldHere && GhNextA() < GiangHo.TREO_HERE ? here.Id : GhFieldForA(lv)?.Id;
                        }
                        if (m == null) return false;
                        g.Act = act; g.S.Map = m; g.ActT = GiangHo.TREO_MIN * 60 * (0.5 + GhNextA()); return true;
                    }
            }
            return false;
        }

        /// <summary>Thành cho việc trong thành: người chơi đang ở thành thì phần here chọn đúng thành đó, còn lại một trong ba thành đầu</summary>
        string GhTownPick(double here)
        {
            GhMaps(); var m = Map?.Def;
            if (m != null && m.Town == true && World.Open(m.Id) && GhNextA() < here) return m.Id;
            return ghTowns.Count > 0 ? ghTowns[(int)(GhNextA() * Math.Min(ghTowns.Count, 3))].Id : null;
        }

        /// <summary>Bỏ việc cũ: rời hội tụ tập, thôi nhiệm vụ, quên map sẽ tới</summary>
        void GhActEnd(GhLive g)
        {
            if (g.Meet != null) { g.Meet.Who.Remove(g); g.Meet = null; }
            g.Q = null; g.To = null;
        }

        /* ---------------- Làm nhiệm vụ ---------------- */

        /// <summary>Việc bot làm được: người giao, người nhận đứng ở map đang mở, mọi bước có map đang mở (bước bái sư, chiến trường thì bỏ qua)</summary>
        static List<QuestDef> GhQuestPool()
        {
            if (ghQuestPool != null && ghQuestPoolJx2 == World.JX2_ONLY) return ghQuestPool;
            var r = new List<QuestDef>(); ghQuestPoolJx2 = World.JX2_ONLY;
            foreach (var q in Quests.QUESTS)
            {
                if (q?.Steps == null || !NpcOpen(q.Giver) || !NpcOpen(Quests.ToOf(q))) continue;
                bool ok = true;
                for (int i = 0; i < q.Steps.Count && ok; i++) { var s = q.Steps[i]; if (!StepSkip(s) && StepMap(s) == null) ok = false; }
                if (ok) r.Add(q);
            }
            return ghQuestPool = r;
        }

        static bool NpcOpen(string id) { var n = World.Npc(id); return n != null && World.Open(n.Map); }
        /// <summary>Bước bot bỏ qua: bái sư, chiến trường, bước có điều kiện chọn (không biết bot chọn gì)</summary>
        static bool StepSkip(QuestStep s) => s.Kind == "sect" || s.Kind == "battle" || !string.IsNullOrEmpty(s.If);
        /// <summary>Map làm một bước: gặp người, nộp, chọn thì map của NPC; bước khác thì map ghi trong bước (đang mở); null là không làm được</summary>
        static string StepMap(QuestStep s)
        {
            if (s.Kind == "talk" || s.Kind == "give" || s.Kind == "choose") { var n = World.Npc(s.Npc); return n != null && World.Open(n.Map) ? n.Map : null; }
            if (s.Kind == "level" && string.IsNullOrEmpty(s.Map)) return "";
            return !string.IsNullOrEmpty(s.Map) && World.Open(s.Map) ? s.Map : null;
        }

        /// <summary>
        /// Bắt đầu làm nhiệm vụ: người chơi đang làm việc nào bot đủ cấp thì NV_SAME_P phần chọn đúng việc đó, bắt đầu ở bước người chơi đang
        /// làm (làm cùng việc); không thì một việc ngẫu nhiên hợp cấp, hợp phái, bắt đầu từ lúc đi nhận
        /// </summary>
        bool GhQuestStart(GhLive g)
        {
            var pool = GhQuestPool(); if (pool.Count == 0) return false;
            double lv = Math.Floor(g.S.Lvl); QuestDef pick = null; int step = -1;
            if (C.Quests != null && GhNextA() < GiangHo.NV_SAME_P)
            {
                var same = new List<QuestDef>();
                foreach (var id in C.Quests.Keys()) { var q = Quests.QUEST[id]; if (q != null && pool.Contains(q) && GhQuestFits(g, q, true)) same.Add(q); }
                if (same.Count > 0) { pick = same[(int)(GhNextA() * same.Count)]; step = (int)Math.Min(pick.Steps.Count, Math.Max(0, C.Quests[pick.Id]?.Step ?? 0)); }
            }
            // Việc có bước ở map người chơi đang đứng: NV_HERE_P phần chọn việc như vậy, bắt đầu ở bước đó (người chơi gặp người làm nhiệm vụ)
            string here = Map?.Def.Id;
            if (pick == null && here != null && GhNextA() < GiangHo.NV_HERE_P)
            {
                var hs = pool.FindAll(q => GhQuestFits(g, q, true) && GhQuestStepAt(q, here) >= 0);
                // Ưu tiên việc mà bước ở map này làm gần chỗ người chơi đứng (bãi quái, chỗ của bước trong NV_NEAR ô), để quanh người chơi đông
                var nr = hs.FindAll(q => GhStepNearMe(q.Steps[GhQuestStepAt(q, here)]));
                if (nr.Count > 0) hs = nr;
                if (hs.Count > 0) { pick = hs[(int)(GhNextA() * hs.Count)]; step = GhQuestStepAt(pick, here); }
            }
            if (pick == null)
            {
                var fit = pool.FindAll(q => GhQuestFits(g, q, false)); if (fit.Count == 0) return false;
                pick = fit[(int)(GhNextA() * fit.Count)];
            }
            g.Act = "nhiemvu"; g.Q = new GhQuest { Def = pick }; g.ActT = 1e9;
            GhQuestEnter(g, step);
            return true;
        }

        /// <summary>Bước đầu tiên của việc q làm ở map (gặp người, nộp ở NPC đứng trong map đó; bước khác theo map của bước); −1 là không có</summary>
        static int GhQuestStepAt(QuestDef q, string map)
        {
            for (int i = 0; i < q.Steps.Count; i++) { var s = q.Steps[i]; if (!StepSkip(s) && StepMap(s) == map) return i; }
            return -1;
        }

        /// <summary>Bước s làm ở map người chơi đang đứng mà chỗ làm (bãi quái của bước, NPC, bãi `near`) cách người chơi không quá NV_NEAR ô</summary>
        bool GhStepNearMe(QuestStep s, double r = GiangHo.NV_NEAR)
        {
            if (Map == null || Player == null) return false;
            if (s.Kind == "talk" || s.Kind == "give" || s.Kind == "choose") { var n = World.Npc(s.Npc); return n != null && Dist(n.X, n.Y, Player.X, Player.Y) <= r; }
            string mob = s.Kind == "reach" || s.Kind == "interact" ? s.Near : s.Mob ?? s.Near;
            bool any = false;
            foreach (var cp in Map.Camps) if (cp.Mob == mob) { any = true; if (Dist(cp.X, cp.Y, Player.X, Player.Y) <= r) return true; }
            // Bước không gắn bãi nào của map (tới cổng vào, luyện cấp): coi như gần
            return !any;
        }

        /// <summary>
        /// Bot làm nhiệm vụ ở map này nhưng chỗ làm bước hiện tại (NPC, bãi quái) ở ngoài tầm hiện thân quanh người chơi (PC_FAR − 4 ô): không cho
        /// hiện thân (bot đang ở góc map khác), khỏi dựng rồi bỏ mỗi lần đồng bộ (mục 14.9)
        /// </summary>
        bool GhJobFar(GhLive g)
        {
            if (g.Act != "nhiemvu" || g.Q == null) return false;
            var npc = GhQuestNpc(g);
            if (npc != null) { var n = World.Npc(npc); return n != null && n.Map == Map.Def.Id && Dist(n.X, n.Y, Player.X, Player.Y) > GiangHo.PC_FAR - 4; }
            var st = GhQuestStep(g); return st != null && !GhStepNearMe(st, GiangHo.PC_FAR - 4);
        }

        /// <summary>Việc hợp với bot: hợp phái, cấp việc từ cấp bot − NV_LVL_UNDER tới cấp bot + NV_LVL_OVER (làm cùng người chơi thì nới trần dưới)</summary>
        static bool GhQuestFits(GhLive g, QuestDef q, bool loose)
        {
            double lv = Math.Floor(g.S.Lvl);
            if (!string.IsNullOrEmpty(q.Sect) && q.Sect != g.Def.Sect) return false;
            return q.Lvl <= lv + GiangHo.NV_LVL_OVER && q.Lvl >= lv - GiangHo.NV_LVL_UNDER * (loose ? 2 : 1);
        }

        /// <summary>NPC của giai đoạn đang làm (đi nhận: người giao; gặp người, nộp, chọn: NPC của bước; đi trả: người nhận); null là bước ngoài thành</summary>
        string GhQuestNpc(GhLive g)
        {
            var q = g.Q; if (q == null) return null;
            if (q.Step < 0) return q.Def.Giver;
            if (q.Step >= q.Def.Steps.Count) return Quests.ToOf(q.Def);
            var s = q.Def.Steps[q.Step];
            return s.Kind == "talk" || s.Kind == "give" || s.Kind == "choose" ? s.Npc : null;
        }

        /// <summary>Bước đang làm của bot (null khi đi nhận, đi trả)</summary>
        public static QuestStep GhQuestStep(GhLive g) => g.Q != null && g.Q.Step >= 0 && g.Q.Step < g.Q.Def.Steps.Count ? g.Q.Def.Steps[g.Q.Step] : null;

        /// <summary>
        /// Vào giai đoạn stage của việc: bỏ qua bước không làm được, đặt map (thành của NPC, map của bước) và thời gian theo kiểu bước. Qua giai
        /// đoạn trả thì NV_NEXT_P phần làm tiếp việc sau của chuỗi, không thì thôi làm nhiệm vụ (ActT = 0, lần cập nhật sau chọn việc khác)
        /// </summary>
        void GhQuestEnter(GhLive g, int stage)
        {
            var q = g.Q; var steps = q.Def.Steps;
            while (stage >= 0 && stage < steps.Count && StepSkip(steps[stage])) stage++;
            if (stage > steps.Count)
            {
                QuestDef next = null;
                if (GhNextA() < GiangHo.NV_NEXT_P) { var cs = GhQuestPool().FindAll(x => x.After == q.Def.Id && GhQuestFits(g, x, true)); if (cs.Count > 0) next = cs[(int)(GhNextA() * cs.Count)]; }
                if (next == null) { g.Q = null; g.ActT = 0; return; }
                q = g.Q = new GhQuest { Def = next }; steps = next.Steps; stage = -1;
            }
            q.Step = stage;
            var s = stage >= 0 && stage < steps.Count ? steps[stage] : null;
            string map; double a, b;
            if (s == null) { map = World.Npc(stage < 0 ? q.Def.Giver : Quests.ToOf(q.Def))?.Map; a = GiangHo.NV_TALK_MIN; b = GiangHo.NV_TALK_MAX; }
            else
            {
                map = StepMap(s);
                if (map == "") map = GhFieldForA(g.S.Lvl)?.Id;
                switch (s.Kind)
                {
                    case "talk": case "give": case "choose": a = GiangHo.NV_TALK_MIN; b = GiangHo.NV_TALK_MAX; break;
                    case "reach": case "interact": a = GiangHo.NV_LOOK_MIN; b = GiangHo.NV_LOOK_MAX; break;
                    case "elite": a = GiangHo.NV_BOSS_MIN; b = GiangHo.NV_BOSS_MAX; break;
                    case "level": a = GiangHo.NV_LVL_MIN; b = GiangHo.NV_LVL_MAX; break;
                    default: a = GiangHo.NV_KILL_MIN; b = GiangHo.NV_KILL_MAX; break;
                }
            }
            q.T = a + GhNextA() * (b - a);
            g.S.Map = map ?? World.HOME;
        }

        /// <summary>Mỗi lần tầng thế giới cập nhật: giai đoạn hết giờ thì sang giai đoạn sau</summary>
        void GhQuestTick(GhLive g, double dt)
        {
            g.Q.T -= dt;
            if (g.Q.T <= 0) GhQuestEnter(g, g.Q.Step + 1);
        }

        /* ---------------- Đi đường ---------------- */

        /// <summary>
        /// Đi đường: map người chơi đang đứng có từ hai lối ra (cổng, xa phu) thì DIDUNG_HERE phần đi xuyên qua đúng map đó, không thì qua một
        /// map luyện công hợp cấp; ở đó DIDUNG_MIN..MAX giây rồi sang việc khác
        /// </summary>
        bool GhTripStart(GhLive g)
        {
            var here = Map?.Def; string m = null;
            if (here != null && World.Open(here.Id) && Map.Def.Id == here.Id && GhExits(Map) >= 2 && GhNextA() < GiangHo.DIDUNG_HERE) m = here.Id;
            m ??= GhFieldForA(g.S.Lvl)?.Id; if (m == null) return false;
            g.Act = "didung"; g.S.Map = m; g.To = null; g.ActT = GiangHo.DIDUNG_MIN + GhNextA() * (GiangHo.DIDUNG_MAX - GiangHo.DIDUNG_MIN);
            return true;
        }

        /// <summary>Số lối ra của map: cổng chuyển map cộng Xa phu</summary>
        static int GhExits(MapRt m)
        {
            int n = m.Portals?.Length ?? 0;
            foreach (var npc in World.NpcsOf(m.Def.Id)) if (npc.Role == "xaphu") n++;
            return n;
        }

        /// <summary>Bot đi đường đã ra tới lối ra (hiện thân, Game.GiangHo.Script.cs): sang map phía bên kia, ở đó luyện công hay dạo thành</summary>
        void GhTripDone(GhLive g, string to)
        {
            GhMaps(); string here = Map.Def.Id;
            var dm = to != null && to != here && World.Open(to) ? World.MAP[to] : null;
            if (dm == null) { var t = ghTowns.Find(x => x.Id != here); dm = t ?? GhFieldForA(g.S.Lvl); }
            GhActEnd(g);
            g.Act = dm != null && dm.Town == true ? "thanh" : "luyen"; g.S.Map = dm?.Id ?? World.HOME; g.Stall = false;
            g.ActT = GiangHo.ACT_MIN * 60 * (0.5 + GhNextA());
        }

        /// <summary>Cho một bot đang ở map người chơi sang chỗ khác (nhường chỗ hiện thân cho bot ưu tiên cao hơn): luyện công ở map khác hay về thành</summary>
        void GhSendAway(GhLive g)
        {
            GhMaps(); string here = Map.Def.Id; GhActEnd(g); g.Stall = false;
            var f = GhFieldForA(g.S.Lvl);
            if (Map.Def.Town == true && f != null && f.Id != here) { g.Act = "luyen"; g.S.Map = f.Id; }
            else { var t = ghTowns.Find(x => x.Id != here); g.Act = "thanh"; g.S.Map = t?.Id ?? (here == World.HOME ? f?.Id : World.HOME); }
            g.ActT = GiangHo.ACT_MIN * 60 * (0.5 + GhNextA());
        }

        /// <summary>Như GhFieldFor nhưng rút ngẫu nhiên bằng GhNextA (không làm lệch chuỗi ngẫu nhiên cũ)</summary>
        MapDef GhFieldForA(double lvl)
        {
            GhMaps(); if (ghFieldMaps.Count == 0) return null;
            var fit = ghFieldMaps.FindAll(m => m.Min <= lvl + 2 && lvl <= m.Max + 5);
            if (fit.Count == 0) { MapDef best = null; double bd = double.MaxValue; foreach (var m in ghFieldMaps) { double dd = Math.Abs(m.Min - lvl); if (dd < bd) { bd = dd; best = m; } } return best; }
            return fit[(int)(GhNextA() * fit.Count)];
        }

        /// <summary>Như GhPick nhưng rút bằng GhNextA</summary>
        GhLive GhPickA(Func<GhLive, double> weight, GhLive not)
        {
            double sum = 0; var w = new double[Gh.Count];
            for (int i = 0; i < Gh.Count; i++) { var b = Gh[i]; w[i] = b.On && b != not ? Math.Max(0, weight(b)) : 0; sum += w[i]; }
            if (sum <= 0) return null;
            double x = GhNextA() * sum;
            for (int i = 0; i < Gh.Count; i++) { if (w[i] <= 0) continue; x -= w[i]; if (x <= 0) return Gh[i]; }
            return null;
        }

        /* ---------------- Tụ tập ---------------- */

        /// <summary>
        /// Tụ tập: vào hội đang có ở thành đã chọn (chưa đủ người, còn lâu mới tan), không có thì lập hội mới quanh một mốc (điểm vào thành, thợ
        /// rèn, tiền trang, xa phu, thủ khố) và rủ thêm bot rảnh cho đủ TUTAP_N_MIN..TUTAP_N_MAX người
        /// </summary>
        bool GhMeetJoin(GhLive g)
        {
            var town = GhTownPick(GiangHo.PICK_HERE_TOWN); if (town == null) return false;
            var m = GhMeets.Find(x => x.Map == town && x.Who.Count < GiangHo.TUTAP_N_MAX && x.Until > ghClock + 60);
            if (m == null)
            {
                var keys = new List<string> { "entry" };
                foreach (var n in World.NpcsOf(town)) if (n.Role == "smith" || n.Role == "xaphu" || n.Role == "box" || (n.Name ?? "").Contains("tiền trang")) keys.Add(n.Id);
                // Mỗi mốc một hội
                keys.RemoveAll(k => GhMeets.Exists(x => x.Map == town && x.Key == k));
                if (keys.Count == 0) return false;
                m = new GhMeet { Map = town, Key = keys[(int)(GhNextA() * keys.Count)], Until = ghClock + GiangHo.TUTAP_MIN * 60 * (0.5 + GhNextA()), TalkAt = ghClock + 8 + GhNextA() * 10 };
                GhMeets.Add(m);
                GhMeetAdd(g, m);
                int want = GiangHo.TUTAP_N_MIN + (int)(GhNextA() * (GiangHo.TUTAP_N_MAX - GiangHo.TUTAP_N_MIN + 1));
                while (m.Who.Count < want)
                {
                    var o = GhPickA(b => GhMeetFree(b) ? 0.2 + b.Def.Fun : 0, g); if (o == null) break;
                    GhMeetAdd(o, m);
                }
                return true;
            }
            GhMeetAdd(g, m);
            return true;
        }

        /// <summary>Bot rảnh để rủ đi tụ tập: online, đang dạo thành, luyện công hay treo máy, không bày sạp, không trong đội, chưa ở hội nào</summary>
        bool GhMeetFree(GhLive b) => b.On && b.Meet == null && !b.Stall && (b.Act == "thanh" || b.Act == "luyen" || b.Act == "treomay") && !GhInParty(b) && GhPartyOf(b) == null && !WbHolds(b) && !PcBusy(b);

        void GhMeetAdd(GhLive g, GhMeet m)
        {
            if (g.Meet != m) GhActEnd(g);
            g.Act = "tutap"; g.Stall = false; g.Meet = m; g.S.Map = m.Map; g.ActT = Math.Max(30, m.Until - ghClock);
            if (!m.Who.Contains(g)) m.Who.Add(g);
        }

        /// <summary>Mỗi lần tầng thế giới cập nhật: bỏ hội đã tan hay không còn ai</summary>
        void GhMeetStep()
        {
            for (int i = GhMeets.Count - 1; i >= 0; i--)
            {
                var m = GhMeets[i]; m.Who.RemoveAll(x => !x.On || x.Meet != m);
                if (m.Who.Count > 0 && m.Until > ghClock) continue;
                foreach (var x in m.Who) x.Meet = null;
                GhMeets.RemoveAt(i);
            }
        }
    }
}
