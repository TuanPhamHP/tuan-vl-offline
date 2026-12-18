// Port của src/sim/game.ts, phần cuối: nhiệm vụ (docs/thiet-ke/nhiem-vu.md), truy nã.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /* ---------------- Nhiệm vụ (docs/thiet-ke/nhiem-vu.md) ---------------- */
        /** Bước đang làm của một nhiệm vụ; undefined khi chưa nhận hoặc đã xong mọi bước */
        public QuestStep Qstep(string id)
        {
            var s = C.Quests[id]; if (s == null) return null;
            var steps = Quests.QUEST[id].Steps; double i = s.Step;
            return i >= 0 && i < steps.Count && i == Math.Floor(i) ? steps[(int)i] : null;
        }
        /** Đã xong mọi bước, chờ về trả */
        public bool QuestReady(string id) { var s = C.Quests[id]; return s != null && s.Step >= Quests.QUEST[id].Steps.Count; }
        /** Hồi chính tuyến đầu tiên chưa trả (đang làm hoặc chưa nhận); undefined khi đã xong chương */
        public QuestDef NextMain() { foreach (var q in Quests.MAIN) if (!C.Qdone.Contains(q.Id)) return q; return null; }
        public bool CanAccept(string id)
        {
            var q = Quests.QUEST[id]; var c = C; if (q == null || c.Quests[id] != null || c.Qdone.Contains(id) || c.Lvl < q.Lvl) return false;
            return q.Line != "main" || NextMain() == q;
        }
        public bool NearNpc(string id) { var n = NpcById(id); return Town && n != null && Dist(n.X, n.Y, Player.X, Player.Y) < 2.6; }
        public bool AcceptQuest(string id)
        {
            var q = Quests.QUEST[id]; if (!CanAccept(id) || !NearNpc(q.Giver)) return false;
            C.Quests[id] = new QState { Step = 0, N = 0 }; Log("Nhận nhiệm vụ \"" + q.Name + "\".", "quest"); SkipDone(id);
            SyncQuest(); Emit(new QuestEvent()); Rev++; return true;
        }
        public bool TurnIn(string id)
        {
            var q = Quests.QUEST[id]; var c = C; if (q == null || !QuestReady(id) || !NearNpc(q.Giver)) return false;
            int mi = Quests.MAIN.IndexOf(q); double st0 = mi >= 0 ? Economy.StoneQuest(mi) : 1;
            int pt = Economy.PotDropTier(q.Lvl, false); c.Quests.Delete(id); c.Qdone.Add(id); c.Money += q.Gold; c.LsK += st0; c.Iron += q.Iron ?? 0; c.Pots["hp"][pt] += q.Pots ?? 0;
            Log("Hoàn thành \"" + q.Name + "\": " + Js.Num(q.Xp) + " kinh nghiệm, " + Js.Num(q.Gold) + " đồng, " + Js.Num(st0) + " linh thạch khóa, " + Js.Num(q.Iron ?? 0) + " tinh thiết, " + Js.Num(q.Pots ?? 0) + " " + Economy.POTS["hp"][pt].Name + ".", "quest");
            if (q.ItemQ.HasValue && c.Bag.Count < Chars.BAG_MAX) { var it = Items.MakeItem(Rng, c.NextId++, c.Sect, c.Lvl, q.ItemQ.Value, (mi + 1) % 2 != 0 ? "weapon" : "armor", wpnRng); c.Bag.Add(it); Emit(new LootEvent { Kind = "item", Text = Items.ItemName(it), Q = it.Q }); }
            GainXp(q.Xp); Emit(new QuestEvent()); Rev++; return true;
        }
        /** Gặp NPC cho các bước "gặp người" đang chờ NPC đó; trả về lời NPC nói, rỗng khi không có bước nào */
        public string Talk(string npc)
        {
            if (!NearNpc(npc)) return ""; string say = "";
            foreach (var id in C.Quests.Keys()) { var s = Qstep(id); if (s?.Kind != "talk" || s.Npc != npc) continue; say = s.Say ?? ""; if (say != "") Log(Quests.NpcName(npc) + ": \"" + say + "\"", "quest"); Advance(id); }
            return say;
        }
        /** Dấu trên đầu NPC: '?' có việc để trả hoặc đang cần gặp, '!' có việc mới */
        /// <summary>'?' | '!' | ''</summary>
        public string NpcMark(string npc)
        {
            var c = C;
            foreach (var id in c.Quests.Keys()) { var s = Qstep(id); if ((Quests.QUEST[id].Giver == npc && QuestReady(id)) || (s?.Kind == "talk" && s.Npc == npc) || (s?.Kind == "sect" && npc == "sugia")) return "?"; }
            foreach (var q in Quests.QUESTS) if (q.Giver == npc && CanAccept(q.Id)) return "!";
            if (NpcById(npc)?.Role == "bounty") return c.Bounty.On ? (c.Bounty.N >= c.Bounty.Need ? "?" : "") : c.Lvl >= 5 ? "!" : "";
            return "";
        }
        void Progress(string id)
        {
            var st = C.Quests[id]; var s = Qstep(id); if (st == null || s == null) return;
            st.N++; Emit(new QuestEvent()); Rev++; if (st.N >= s.Need) Advance(id);
        }
        void Advance(string id)
        {
            var st = C.Quests[id]; var q = Quests.QUEST[id]; var s = StepAt(q, st.Step); if (s == null) return;
            if (!string.IsNullOrEmpty(s.Say) && s.Kind != "talk") Log(s.Say, "quest");
            st.Step++; st.N = 0; SkipDone(id);
            if (st.Step >= q.Steps.Count) Log("Xong việc \"" + q.Name + "\", về gặp " + Quests.NpcName(q.Giver) + ".", "quest");
            SyncQuest(); Emit(new QuestEvent()); Rev++;
        }
        static QuestStep StepAt(QuestDef q, double i) => i >= 0 && i < q.Steps.Count && i == Math.Floor(i) ? q.Steps[(int)i] : null;
        /** Bỏ qua bước đã đạt sẵn: bái sư khi đã có phái */
        void SkipDone(string id) { var st = C.Quests[id]; var q = Quests.QUEST[id]; while (StepAt(q, st.Step)?.Kind == "sect" && C.Sect != "tanthu") st.Step++; }
        /** Sinh vật nhiệm vụ trên map hiện tại cho các bước đang làm, giữ vật đã có */
        void SyncQuest()
        {
            var c = C; var keep = new List<QObj>();
            foreach (var id in c.Quests.Keys())
            {
                var s = Qstep(id); var st = c.Quests[id]; if (s == null || s.Map != Map.Def.Id || !(s.Kind == "reach" || s.Kind == "interact" || s.Kind == "defend" || s.Kind == "elite")) continue;
                double want = s.Kind == "interact" ? s.Need - st.N : 1;
                var have = new List<QObj>();
                foreach (var o in Qobjs) if (o.Quest == id && o.Step == st.Step) { if (have.Count >= want) break; have.Add(o); }
                keep.AddRange(have); for (int i = have.Count; i < want; i++) keep.Add(PlaceObj(id, st.Step, s, i + st.N));
            }
            bool diff = keep.Count != Qobjs.Count;
            if (!diff) for (int i = 0; i < keep.Count; i++) if (keep[i] != Qobjs[i]) { diff = true; break; }
            if (diff) { Qobjs = keep; Rev++; }
            if (!keep.Exists(o => o.Kind == "defend")) wave = new List<double>();
        }
        /** Chỗ đặt vật: quanh bãi quái `near`, quanh hang boss, hoặc quanh cổng vào; luôn là ô đi tới được */
        QObj PlaceObj(string id, double step, QuestStep s, double i)
        {
            var m = Map; Pt bse = m.Entry; double r = 4;
            if (s.Near == "boss" && m.Boss != null) { bse = m.Boss; r = s.Kind == "reach" ? 6 : 2.5; }
            else if (!string.IsNullOrEmpty(s.Near)) { var cp = m.Camps.Find(x => x.Mob == s.Near); if (cp != null) { bse = new Pt(cp.X, cp.Y); r = cp.R + 2; } }
            double n = s.Kind == "interact" ? s.Need : 1, a = (i / n) * Math.PI * 2 + step * 1.3 + 0.7;
            var p = PathFind.NearestFree(m, new Pt(bse.X + JsMath.Cos(a) * r, bse.Y + JsMath.Sin(a) * r)) ?? bse;
            if (Dist(p.X, p.Y, bse.X, bse.Y) > 1 && PathFind.FindPath(m, bse, p).Count == 0) p = PathFind.NearestFree(m, bse) ?? bse;
            return new QObj { Id = nid++, Quest = id, Step = step, Kind = s.Kind, Name = s.Obj ?? "", X = p.X, Y = p.Y, T = 0 };
        }
        /** Tới nơi, điều tra: đứng sát vật một lúc là xong. Canh giữ: đứng trong vòng thì quái kéo tới từng đợt. Thủ lĩnh: tới gần thì hiện ra */
        void TickQuest(double dt)
        {
            if (Qobjs.Count == 0 || Dead) return; var p = Player;
            var list = Qobjs;
            for (int i = 0; i < list.Count; i++)
            {
                var o = list[i];
                double d = Dist(o.X, o.Y, p.X, p.Y);
                if (o.Kind == "defend") { TickDefend(o, d, dt); continue; }
                if (o.Kind == "elite") { if (!Tr(o.Mob) && d < 9) CallElite(o); continue; }
                if (d > (o.Kind == "reach" ? 2.2 : 1.5)) { o.T = 0; continue; }
                if ((o.T += dt) < (o.Kind == "reach" ? 0.3 : 1)) continue;
                Qobjs = Qobjs.FindAll(x => x != o); Rev++;
                if (o.Kind == "interact") Log("Đã điều tra " + o.Name + ".", "quest");
                Progress(o.Quest); return;
            }
        }
        /** Thủ lĩnh: tinh anh của bãi `near`, cao hơn bãi 2 cấp, mang tên riêng, lao vào người chơi ngay */
        void CallElite(QObj o)
        {
            var s = Qstep(o.Quest); if (string.IsNullOrEmpty(s?.Mob)) return;
            var camp = Map.Def.Camps.Find(x => x.Mob == s.Mob);
            double lvl = (camp != null ? camp.Lvl : C.Lvl) + 2; var m = MkMob(World.MOBS[s.Mob], lvl, o.X, o.Y, true);
            m.Name = o.Name; m.Look = ScaledLook(m.Look, (m.Look.Scale ?? 1) * 1.15); o.Mob = m.Id; Aggro(m, Player);
            Log(o.Name + " xuất hiện.", "quest"); Rev++;
        }
        void TickDefend(QObj o, double d, double dt)
        {
            var st = C.Quests[o.Quest]; var s = Qstep(o.Quest); if (st == null || string.IsNullOrEmpty(s?.Mob)) return;
            if (wave.Count > 0)
            {
                var left = Mobs.FindAll(m => m.Hp > 0 && wave.Contains(m.Id));
                if (left.Count > 0)
                {
                    // Quái của đợt mất dấu người chơi (kẹt địa hình, ra ngoài tầm) thì gọi lại mỗi 2 giây; cả đợt mất dấu quá 30 giây
                    // thì tan, coi như đẩy lui. Trước đây một con đứng yên ngoài tầm làm auto chờ mãi (sim 64 giờ, Ngũ Độc kẹt 25 giờ)
                    if (left.Exists(m => Tr(m.Target))) { waveIdle = 0; return; }
                    if ((waveIdle += dt) < 30) { if ((waveCall -= dt) <= 0) { waveCall = 2; foreach (var m in left) Aggro(m, Player); } return; }
                    Mobs = Mobs.FindAll(m => !left.Contains(m));
                }
                wave = new List<double>(); waveIdle = 0; Log("Đẩy lui đợt " + Js.Num(st.N + 1) + "/" + Js.Num(s.Need) + ".", "quest"); Progress(o.Quest); return;
            }
            if (d > 4) return;
            var def = World.MOBS[s.Mob]; var camp = Map.Def.Camps.Find(x => x.Mob == s.Mob); double lvl = camp != null ? camp.Lvl : C.Lvl, k = 3 + st.N;
            for (int i = 0; i < k; i++)
            {
                double a = (i / k) * Math.PI * 2 + st.N; var q = PathFind.NearestFree(Map, new Pt(o.X + JsMath.Cos(a) * 7, o.Y + JsMath.Sin(a) * 7));
                // Đợt cuối có một tinh anh dẫn đầu
                var m = MkMob(def, lvl, q?.X ?? o.X, q?.Y ?? o.Y, i == 0 && st.N == s.Need - 1); Aggro(m, Player); wave.Add(m.Id);
            }
            Log("Đợt " + Js.Num(st.N + 1) + "/" + Js.Num(s.Need) + ": " + def.Name + " kéo tới.", "quest");
        }
        public bool AcceptBounty()
        {
            var c = C; if (c.Bounty.On || !Near("bounty")) return false;
            MapDef m = null; for (int i = World.MAPS.Count - 1; i >= 0; i--) { var x = World.MAPS[i]; if (x.Town != true && c.Lvl >= x.Min) { m = x; break; } }
            m ??= World.MAPS[1];
            var cs = m.Camps.FindAll(x => x.Lvl <= c.Lvl + 1 && x.Lvl >= c.Lvl - 6);
            var cp = Rng.Pick(cs.Count > 0 ? cs : new List<CampDef> { m.Camps[c.Lvl < m.Camps[0].Lvl ? 0 : m.Camps.Count - 1] });
            // c.bounty = { ...c.bounty, on: true, map, mob, need, n: 0 }: sửa tại chỗ, cùng giá trị
            c.Bounty.On = true; c.Bounty.Map = m.Id; c.Bounty.Mob = cp.Mob; c.Bounty.Need = Rng.Int(20, 30); c.Bounty.N = 0;
            Log("Nhận truy nã: " + Js.Num(c.Bounty.Need) + " " + World.MOBS[cp.Mob].Name + ".", "quest"); Rev++; return true;
        }
        public BountyReward BountyReward() { double l = C.Lvl; return new BountyReward { Xp = Js.Round(World.MobXp(l) * 22), Money = 40 + l * 26, Iron = 3 + Math.Floor(l / 5), LsK = Economy.STONE_BOUNTY }; }
        public bool TurnInBounty()
        {
            var c = C; if (!c.Bounty.On || c.Bounty.N < c.Bounty.Need || !Near("bounty")) return false;
            var r = BountyReward(); c.Bounty.On = false; c.Bounty.Done = c.Bounty.Done + 1; c.Money += r.Money; c.Iron += r.Iron; c.LsK += r.LsK;
            Log("Nhận thưởng truy nã: " + Js.Num(r.Xp) + " kinh nghiệm, " + Js.Num(r.Money) + " đồng, " + Js.Num(r.Iron) + " tinh thiết, " + Js.Num(r.LsK) + " linh thạch khóa.", "quest");
            GainXp(r.Xp); Emit(new QuestEvent()); Rev++; return true;
        }
        public string Describe(Item it) => Items.Q_NAME[(int)it.Q] + " " + Items.ItemName(it);
        public double Power() => Chars.CharPower(C);
    }
}
