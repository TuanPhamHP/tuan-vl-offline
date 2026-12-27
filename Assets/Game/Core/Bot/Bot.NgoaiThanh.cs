// Auto gặp NPC đứng ngoài thành (docs/thiet-ke/nhiem-vu-jx2.md mục 12): các chuỗi JX2 có NPC ở map ngoài thành (Phạm Trọng Yêm ở Nam Thành
// Đô, Trần Phi Dương ở Kiếm Các Thục đạo…). Auto thần hành tới map của NPC như đi tới bãi quái (từ thành miễn phí), rồi đi bộ từ điểm vào
// tới NPC qua luồng đánh ngoài bãi (DoField: quái dọc đường đánh thì đi tiếp khi còn máu, như đi tới vật nhiệm vụ), đứng sát thì nói
// chuyện, nhận, trả việc bằng đúng lệnh công khai như trong thành (Talk, AcceptQuest, TurnIn, Choose).
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;

namespace LacKiem.Bot
{
    public partial class Bot
    {
        /// <summary>
        /// Đường từ điểm vào map (chỗ thần hành tới) tới NPC: Ok là đi tới được, Risk là cấp bãi quái cao nhất mà quái của nó thấy được
        /// người đi trên đường đó (quái chủ động, trong vòng bãi cộng tầm phát hiện của quái bãi). NPC trong thành: Ok, Risk 0
        /// </summary>
        sealed class NpcRoute { public bool Ok; public double Risk; }
        /// <summary>
        /// Đường tới NPC chỉ phụ thuộc dữ liệu tĩnh (bảng ô chặn, bãi quái của map), tính một lần cho mỗi NPC rồi giữ suốt phiên; một bảng
        /// cho thế giới JX2, một bảng cho thế giới cũ (World.JX2_ONLY đổi map mở được)
        /// </summary>
        static readonly Dictionary<string, NpcRoute>[] routes = { new Dictionary<string, NpcRoute>(), new Dictionary<string, NpcRoute>() };
        static readonly object routeLock = new object();
        /// <summary>
        /// Đi ngang bãi quái cao hơn cấp auto dám đánh quá chừng này cấp thì chưa tới NPC (chờ đủ sức), cùng ngưỡng với bãi của bước hạ quái
        /// (FitsNow: bãi không quá MaxLvl + 1): quái chủ động trên đường sẽ đuổi theo, đi ngang bãi nào cũng phải đánh được bãi đó [Đ]
        /// </summary>
        const double NPC_RISK_OVER = 1;
        /// <summary>Giây đi mãi không tới một NPC ngoài thành (đang ở map của NPC, kể cả lúc đánh quái dọc đường) thì bỏ NPC đó trong phiên</summary>
        const double FIELD_NPC_PATIENCE = 600;

        static NpcRoute RouteOf(NpcDef n)
        {
            var tab = routes[World.JX2_ONLY ? 1 : 0];
            lock (routeLock) { if (tab.TryGetValue(n.Id, out var have)) return have; }
            var r = new NpcRoute();
            // Trong thành không có bãi quái; giữ như trước (auto vẫn tới NPC thành bằng GoTalk, đi mãi không tới thì bỏ NPC đó)
            if (World.IsTown(n.Map)) r.Ok = true;
            else if (World.Open(n.Map) && World.MAP[n.Map] != null)
            {
                // Sinh lại map từ dữ liệu tĩnh (không đụng tới map Game đang giữ hay bảng map của Game), tìm đường từ điểm vào như lúc thần hành tới
                var m = MapGen.GenMap(World.MAP[n.Map]); var from = new Pt(m.Entry.X, m.Entry.Y);
                if (Dist(from.X, from.Y, n.X, n.Y) < NEAR_NPC) r.Ok = true;
                else
                {
                    var path = PathFind.FindPath(m, from, new Pt(n.X, n.Y)); var end = path.Count > 0 ? path[path.Count - 1] : null;
                    r.Ok = end != null && Dist(end.X, end.Y, n.X, n.Y) < NEAR_NPC;
                    if (r.Ok) r.Risk = RouteRisk(m, from, path);
                }
            }
            lock (routeLock) tab[n.Id] = r;
            return r;
        }
        /// <summary>Tầm "đứng sát NPC" của Game.NearNpc</summary>
        const double NEAR_NPC = 2.6;
        /// <summary>
        /// Cấp bãi cao nhất mà đường đi lọt vào tầm thấy của quái bãi: bãi có quái chủ động (MobDef.Aggro, Atk lớn hơn 0) mà một điểm trên
        /// đường (lấy mỗi ô một điểm) cách tâm bãi dưới bán kính bãi cộng quãng quái đi lang thang quanh chỗ sinh (MOB_WANDER) và tầm phát
        /// hiện của quái bãi (Aggro × World.AGGRO_K, Game.TickMob). Quái bị động (Hổ ở Thiếu Lâm) không đánh người đi ngang nên không tính
        /// </summary>
        const double MOB_WANDER = 2;
        static double RouteRisk(MapRt m, Pt from, List<Pt> path)
        {
            var pts = new List<Pt> { from }; var q = from;
            foreach (var s in path)
            {
                double d = Dist(q.X, q.Y, s.X, s.Y); int k = Math.Max(1, (int)Math.Ceiling(d));
                for (int i = 1; i <= k; i++) pts.Add(new Pt(q.X + (s.X - q.X) * i / k, q.Y + (s.Y - q.Y) * i / k));
                q = s;
            }
            double risk = 0;
            foreach (var cp in m.Camps)
            {
                var md = World.MOBS[cp.Mob]; if (md == null || md.Aggro <= 0 || md.Atk <= 0 || cp.Lvl <= risk) continue;
                double reach = cp.R + MOB_WANDER + md.Aggro * World.AGGRO_K;
                foreach (var p in pts) if (Dist(p.X, p.Y, cp.X, cp.Y) < reach) { risk = cp.Lvl; break; }
            }
            return risk;
        }
        /// <summary>Cấp bãi cao nhất mà quái thấy được người đứng ở cửa map (chỗ thần hành tới); tính một lần cho mỗi map</summary>
        static readonly Dictionary<string, double> entryRisk = new Dictionary<string, double>();
        static double EntryRisk(string map)
        {
            lock (routeLock) { if (entryRisk.TryGetValue(map, out var have)) return have; }
            double r = 0; var def = World.MAP[map];
            if (def != null && def.Town != true && def.Camps != null && def.Camps.Count > 0) { var m = MapGen.GenMap(def); r = RouteRisk(m, new Pt(m.Entry.X, m.Entry.Y), new List<Pt>()); }
            lock (routeLock) entryRisk[map] = r;
            return r;
        }
        /// <summary>
        /// Cửa map vừa sức: thủ lĩnh mà map không có bãi của khuôn hiện ra ở cửa map (Game.PlaceObj, CallElite), như Đầu lĩnh Sơn tặc ở cửa
        /// Long Hổ động 1 mà bãi Lưu Khấu của động cấp 59
        /// </summary>
        bool EntrySafe(string map) => EntryRisk(map) <= MaxLvl() + NPC_RISK_OVER;
        /// <summary>NPC đi tới được (map đang mở, có đường từ điểm vào tới chỗ NPC đứng); điều kiện dữ liệu, xét một lần (DataOk)</summary>
        static bool NpcReach(NpcDef n) => n != null && RouteOf(n).Ok;
        /// <summary>Đường tới NPC vừa sức lúc này (không đi ngang bãi quá cấp auto dám đánh); không vừa thì để sau, không bỏ việc</summary>
        bool NpcSafe(NpcDef n) => n == null || World.IsTown(n.Map) || RouteOf(n).Risk <= MaxLvl() + NPC_RISK_OVER;
        /// <summary>Đường tới mọi NPC của việc (người giao, người nhận trả, người cần gặp ở các bước) vừa sức lúc này</summary>
        bool NpcsFit(QuestDef q)
        {
            if (!NpcSafe(World.Npc(q.Giver)) || !NpcSafe(World.Npc(Quests.ToOf(q)))) return false;
            if (q.Steps != null) foreach (var s in q.Steps) if ((s.Kind == "talk" || s.Kind == "give" || s.Kind == "choose") && !NpcSafe(World.Npc(s.Npc))) return false;
            return true;
        }

        /// <summary>
        /// Việc gặp NPC mà TownQuest chọn lần gần nhất (kể cả khi NPC đứng ngoài thành). Ngoài bãi, khi quái đang đánh thì WhyTown không chạy,
        /// nên GoalOf đọc lại việc này để đi tiếp tới NPC thay vì quay sang đích khác
        /// </summary>
        TownTask tqLast;
        /// <summary>Việc gặp NPC vẫn còn đúng (chưa làm xong, chưa bỏ): trả việc thì việc còn chờ trả, gặp người thì bước đang chờ đúng NPC đó, nhận thì còn nhận được</summary>
        bool TaskValid(TownTask t)
        {
            var g = G; if (t?.Quest == null || questSkip.Contains(t.Quest) || npcBan.Contains(t.Npc) || MapBanned(t.Map)) return false;
            if (t.Kind == 0) return g.QuestReady(t.Quest) && Quests.ToOf(Quests.QUEST[t.Quest]) == t.Npc;
            if (t.Kind == 1) { var s = g.Qstep(t.Quest); return s != null && s.Npc == t.Npc && (s.Kind == "talk" || s.Kind == "give" || s.Kind == "choose"); }
            if (t.Kind == 2) return g.CanAccept(t.Quest);
            return false;
        }
        Goal npcGoal; double npcGoalAt = -1;
        /// <summary>
        /// Đích ngoài bãi khi NPC của việc gặp người đứng ngay map này (map ngoài thành): điểm là chỗ NPC đứng, đứng sát thì làm việc
        /// (FieldNpcAct). Null khi đang ở thành, hay việc ở map khác
        /// </summary>
        Goal NpcGoalHere()
        {
            var g = G; if (npcGoalAt == g.C.Clock && (npcGoal == null || npcGoal.Map == g.Map.Def.Id)) return npcGoal;
            Goal r = null; var t = tqLast;
            if (!g.Town && t != null && t.Map == g.Map.Def.Id && TaskValid(t))
            {
                var n = World.Npc(t.Npc);
                if (n != null) r = new Goal { Map = n.Map, Pt = new Pt(n.X, n.Y), Npc = n.Id, Act = t.Act, Label = t.Label, Quest = t.Quest };
            }
            npcGoal = r; npcGoalAt = g.C.Clock; return r;
        }
        string npcWalk; double npcWalkT;
        /// <summary>
        /// Đích là NPC ở map này: đứng sát thì làm việc (nói chuyện, nộp, chọn, nhận, trả) rồi thôi đích đó; chưa tới thì tính giờ, đi mãi quá
        /// FIELD_NPC_PATIENCE giây không tới thì bỏ NPC đó trong phiên (như GoTalk trong thành). true là nhịp này đã làm việc
        /// </summary>
        bool FieldNpcAct(Goal go, double dt)
        {
            var g = G; if (go?.Npc == null || go.Map != g.Map.Def.Id) { npcWalk = null; return false; }
            if (g.NearNpc(go.Npc))
            {
                npcWalk = null; tqLast = null; npcGoalAt = -1; qgAt = -1;
                if (g.Order != null || g.Player.Path.Count > 0) g.Stop();
                Set(go.Label); go.Act(); return true;
            }
            if (npcWalk != go.Npc) { npcWalk = go.Npc; npcWalkT = 0; }
            if ((npcWalkT += dt) > FIELD_NPC_PATIENCE)
            {
                npcWalk = null; tqLast = null; npcGoalAt = -1; npcBan.Add(go.Npc);
                g.Log("Auto không tới được " + (World.Npc(go.Npc)?.Name ?? go.Npc) + " ở " + g.Map.Def.Name + ", bỏ qua trong phiên này.", "bot");
            }
            return false;
        }
    }
}
