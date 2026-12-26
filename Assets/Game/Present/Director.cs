// Port của src/gfx/combat/director.ts. Combat Director (docs/thiet-ke/trinh-dien-chien-dau.md, mục 2–5). Chỉ đọc state của Game và
// nghe GameEvent:
// - ActionTrack mỗi actor đang ra đòn: mốc bắt đầu đọc từ StateT, mốc trúng (hoặc phóng đạn) tính trước như sim;
// - đóng dấu sự kiện bằng nhịp sim lúc nhận, sinh CombatCue ở đúng khung vẽ chứa nhịp đó, mốc P nội suy theo đoạn của khung;
// - ưu tiên P0–P4, trần cue mỗi khung, lý do bỏ cue; tab ẩn thì không tạo cue, chỉ giữ sổ sách; gián đoạn thì dựng lại từ state.
// S tính bằng nhịp. Không tham chiếu UnityEngine: test chạy nó bằng dotnet.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using static LacKiem.Present.Timing;

namespace LacKiem.Present
{
    /// <summary>
    /// Kiểu đòn: kiểu chiêu của người chơi ('strike' | 'bolt' | 'nova' | 'blast' | 'dash' | 'buff' | 'heal' | 'summon'),
    /// hoặc 'mobMelee' | 'mobShot' | 'bossSlam' | 'bossCall' | 'petBite'
    /// </summary>
    public sealed class ActionTrack
    {
        public double Actor;
        /// <summary>'player' | 'mob' | 'pet'</summary>
        public string Who;
        public string Skill, Arch;
        /// <summary>Số hiệu nhịp bắt đầu</summary>
        public double Start, CastDur;
        /// <summary>Nhịp Impact (đòn trúng, phóng đạn, đặt vùng), tính lại như sim; còn chờ thì cập nhật mỗi lần quan sát</summary>
        public double Impact;
        /// <summary>Đã thấy bằng chứng Impact: sự kiện fx của chiêu, đạn mới, quái hết tele</summary>
        public bool ImpactSeen;
        /// <summary>'windup' | 'recovery'</summary>
        public string Phase = "windup";
        /// <summary>Bị choáng: giữ tư thế, Impact lùi tới lúc hết choáng</summary>
        public bool Frozen;
    }

    /// <summary>Lý do một cue không được sinh hoặc bị bỏ</summary>
    public enum DropReason { Hidden, Cut, Expired, Budget, Offscreen }

    public sealed class CombatCue
    {
        /// <summary>'windup' | 'impact' | 'release' | 'hit' | 'recover' | 'cancel' | 'info'</summary>
        public string Kind;
        /// <summary>Nhịp sim sinh ra cue: nhịp nhận sự kiện, hoặc nhịp bắt đầu, phóng đạn đọc từ state</summary>
        public double SimT;
        /// <summary>Đoạn liên tục lúc nhận</summary>
        public int Seg;
        /// <summary>P lúc sinh, gán đúng một lần</summary>
        public double? PBirth;
        public double Actor; public string Arch, Skill, Fx;
        public double X, Y, Dir; public double? R;
        /// <summary>Màu của sự kiện fx (màu chiêu, màu vùng, màu đạn)</summary>
        public string Color;
        /// <summary>Sự kiện dmg, heal: số; chí mạng, độc, trúng người chơi; Heavy: đòn trúng người chơi quá 15% máu</summary>
        public double? Val; public bool Crit, Dot, ToPlayer, Heavy;
        /// <summary>Cue windup: độ dài Wind-up dự kiến (giây), để tụ khí kéo dài đúng tới Impact</summary>
        public double? Dur;
        /// <summary>Độ nặng 0..2 và ưu tiên 0..4</summary>
        public int Power, Prio;
        /// <summary>Loại sự kiện sinh ra cue, hoặc 'state' khi suy từ state</summary>
        public string Src;
        /// <summary>Sinh muộn hơn đoạn chứa simT (lệnh tung chiêu giữa hai nhịp chỉ lộ ra ở nhịp sau)</summary>
        public bool Late;
    }

    public sealed class DirectorStats
    {
        public Dictionary<string, int> Recv = new Dictionary<string, int>();
        public int Made, Born, Late, MaxPending;
        public int[] Drop = new int[5];
        public int P0Made, P0Born; public double P0MaxAge;
    }

    public sealed class Director
    {
        static readonly Dictionary<string, double> LIFE = new Dictionary<string, double> { ["windup"] = 0.3, ["impact"] = 0.5, ["release"] = 0.25, ["hit"] = 0.35, ["recover"] = 0.3, ["cancel"] = 0.2, ["info"] = 1 };
        /// <summary>Trần cue mới mỗi khung theo mức ưu tiên (mục 10.2); P0 không giới hạn</summary>
        static readonly int[] CAP = { int.MaxValue, 12, 12, 8, 4 };
        /// <summary>Xa người chơi quá chừng này (ô) thì ngoài màn hình ở mọi mức zoom</summary>
        const double OFFSCREEN = 36;
        /// <summary>Đạn: quãng bay ban đầu cộng thêm như sim đặt lúc sinh đạn (người chơi, quái)</summary>
        const double PROJ_EXTRA_PLAYER = 1.2, PROJ_EXTRA_MOB = 2.5;

        public readonly PresentationClock Clock = new PresentationClock();
        public readonly Dictionary<double, ActionTrack> Tracks = new Dictionary<double, ActionTrack>();
        /// <summary>Vùng địch đang đếm ngược: nhịp nổ tính trước</summary>
        public readonly Dictionary<double, double> Booms = new Dictionary<double, double>();
        /// <summary>Cue sinh ở khung vừa vẽ; Recent giữ các cue còn trẻ hơn 1,5 s P cho lớp soi</summary>
        public List<CombatCue> Born = new List<CombatCue>(), Recent = new List<CombatCue>();
        /// <summary>S đang vẽ (nhịp) của khung vừa vẽ; Now: nhịp sim mới nhất lúc đó</summary>
        public double SimNow, Now;
        public readonly DirectorStats Stats = new DirectorStats();
        /// <summary>Gọi mỗi khi một cue bị bỏ (cho test)</summary>
        public Action<CombatCue, DropReason> OnDrop;

        List<CombatCue> pending = new List<CombatCue>();
        double seen = -1; readonly HashSet<double> projSeen = new HashSet<double>(), released = new HashSet<double>();
        bool quiet, hidden;
        /// <summary>Chiêu của sự kiện cast vừa nhận, chờ gán cho đòn mới của người chơi</summary>
        string castSkill;

        /* ---------- Sự kiện ---------- */
        /// <summary>Nhận một sự kiện sim ngay sau nhịp sinh ra nó. hidden: tab đang ẩn, không tạo cue, chỉ cập nhật sổ sách</summary>
        public void OnEvent(GameEvent e, Game g, bool hidden)
        {
            Stats.Recv[e.T] = (Stats.Recv.TryGetValue(e.T, out var n) ? n : 0) + 1; this.hidden = hidden;
            if (e is MapEvent) { Tracks.Clear(); Booms.Clear(); projSeen.Clear(); Cut(); return; }
            if (e is CastEvent ce0) castSkill = ce0.Skill;
            Observe(g);
            double now = TickOf(g.C.Clock); var p = g.Player;
            switch (e)
            {
                case CastEvent ce:
                    {
                        // Đòn đã quan sát trước sự kiện cast trong cùng nhịp thì gán chiêu lúc này
                        if (Tracks.TryGetValue(p.Id, out var tr) && tr.Skill == null)
                        {
                            tr.Skill = ce.Skill; tr.Arch = ArchOf(ce.Skill); castSkill = null; Predict(tr, p, now);
                            foreach (var c in pending) if (c.Kind == "windup" && c.Actor == p.Id && c.SimT == tr.Start) { c.Skill = ce.Skill; c.Arch = tr.Arch; c.Power = Power(ce.Skill); c.Dur = (tr.Impact - tr.Start) * DT; }
                        }
                        break;
                    }
                case FxEvent fe:
                    {
                        // Chiêu của đấu thủ, bot PK (FoeResolve gửi người tung trong Src): chỗ nổ của địch, không phải chiêu người chơi
                        if (fe.Skill != null && fe.Src != 0 && fe.Src != p.Id)
                            Cue(new CombatCue { Kind = "impact", SimT = now, X = fe.X, Y = fe.Y, Dir = fe.Dir, R = fe.R, Fx = fe.Fx, Color = fe.Color, Src = "fx", Actor = fe.Src, Arch = ArchOf(fe.Skill), Skill = fe.Skill, Power = Power(fe.Skill), Prio = 2 });
                        else if (fe.Skill != null)
                        {
                            Tracks.TryGetValue(p.Id, out var tr);
                            if (tr != null && tr.Skill == fe.Skill && !tr.ImpactSeen) { tr.ImpactSeen = true; tr.Impact = now; Recover(tr, p, now); }
                            Cue(new CombatCue { Kind = "impact", SimT = now, X = fe.X, Y = fe.Y, Dir = fe.Dir, R = fe.R, Fx = fe.Fx, Color = fe.Color, Src = "fx", Actor = p.Id, Arch = tr?.Arch ?? ArchOf(fe.Skill), Skill = fe.Skill, Power = Power(fe.Skill), Prio = 1 });
                        }
                        else if (fe.Fx == "claw" || fe.Fx == "spark")
                        {
                            // Chỗ nổ là chỗ của bên bị đánh: trùng vị trí người chơi là đòn trúng người chơi
                            bool onP = fe.X == p.X && fe.Y == p.Y, onPet = !onP && g.Pets.Exists(q => q.X == fe.X && q.Y == fe.Y);
                            Cue(new CombatCue { Kind = "hit", SimT = now, X = fe.X, Y = fe.Y, Dir = fe.Dir, R = fe.R, Fx = fe.Fx, Color = fe.Color, Src = "fx", Actor = 0, Power = 0, Prio = onP ? 2 : onPet ? 4 : 1 });
                        }
                        else Cue(new CombatCue { Kind = "impact", SimT = now, X = fe.X, Y = fe.Y, Dir = fe.Dir, R = fe.R, Fx = fe.Fx, Color = fe.Color, Src = "fx", Actor = 0, Power = 2, Prio = 2 }); // vùng của địch nổ
                        break;
                    }
                case DmgEvent de:
                    {
                        bool dot = de.Dot == true, crit = de.Crit && !de.ToPlayer && !dot, pet = g.Pets.Exists(q => q.Id == de.Id);
                        int pri = de.ToPlayer ? (dot ? 2 : 0) : crit ? 0 : dot ? 3 : pet ? 4 : 1;
                        bool heavy = de.ToPlayer && !dot && de.V > g.Player.St.HpMax * 0.15;
                        Cue(new CombatCue { Kind = "hit", SimT = now, X = de.X, Y = de.Y, Actor = de.Id, Power = crit ? 1 : 0, Prio = pri, Src = "dmg", Val = de.V, Crit = de.Crit, Dot = dot, ToPlayer = de.ToPlayer, Heavy = heavy });
                        break;
                    }
                case HealEvent he: Cue(new CombatCue { Kind = "info", SimT = now, X = he.X, Y = he.Y, Actor = p.Id, Power = 0, Prio = 1, Src = "heal", Val = he.V }); break;
                case MissEvent me: Cue(new CombatCue { Kind = "info", SimT = now, X = me.X, Y = me.Y, Actor = 0, Power = 0, Prio = 2, Src = "miss" }); break;
                case KillEvent ke: Cue(new CombatCue { Kind = "info", SimT = now, X = ke.X, Y = ke.Y, Actor = 0, Power = 1, Prio = 0, Src = "kill" }); break;
                case LevelEvent _: case RebirthEvent _: Cue(new CombatCue { Kind = "info", SimT = now, X = p.X, Y = p.Y, Actor = p.Id, Power = 2, Prio = 0, Src = e.T }); break;
            }
        }

        /// <summary>
        /// Gián đoạn (quay lại sau chạy nền, xong chạy bù, đổi map, khung trễ quá ngưỡng): bỏ cue chờ của đoạn cũ, trừ P0;
        /// khung kế tiếp có ΔP = 0, quan sát state lần kế tiếp không sinh cue cho đòn đã đang diễn (không phát lại chuyện cũ).
        /// </summary>
        public void Cut()
        {
            Clock.Cut(); var keep = new List<CombatCue>();
            foreach (var c in pending) if (c.Prio == 0) { c.Seg = Clock.Seg; keep.Add(c); } else Drop(c, DropReason.Cut);
            pending = keep; quiet = true; seen = -1;
        }

        /* ---------- Khung vẽ ---------- */
        /// <summary>
        /// Gọi đầu mỗi khung vẽ. al: phần nội suy của renderer (acc / DT); rho: 1 khi chơi, 0 khi dừng.
        /// Trả về các cue sinh trong khung này, mỗi cue có PBirth.
        /// </summary>
        public List<CombatCue> Frame(Game g, double dtReal, double al, double rho = 1)
        {
            hidden = false; Observe(g);
            // simNow = c.Clock − (1 − al) × DT. Kẹp al dưới 1 một chút: số nhịp lên tới hàng triệu thì k − 1e-11 làm tròn thành k
            double now = Now = TickOf(g.C.Clock), simNow = SimNow = now - (1 - Math.Min(1 - 1e-6, Math.Max(0, al)));
            var sp = Clock.Frame(dtReal, simNow, rho);
            Spawn(sp, g);
            foreach (var tr in Tracks.Values) tr.Phase = simNow >= tr.Impact && (tr.ImpactSeen || now > tr.Impact) ? "recovery" : "windup";
            double P = Clock.P; Recent.RemoveAll(c => P - c.PBirth.Value >= 1.5);
            return Born;
        }

        /// <summary>Sinh cue chờ có simT trong (s0, s1]; cue sau s1 chờ khung sau</summary>
        void Spawn(FrameSpan sp, Game g)
        {
            var used = new int[5]; var keep = new List<CombatCue>(); var p = g.Player; bool empty = sp.S1 <= sp.S0; Born = new List<CombatCue>();
            foreach (var c in pending)
            {
                if (c.SimT > sp.S1) { keep.Add(c); continue; }
                if (c.Prio == 0) { Birth(c, sp.P1); continue; } // P0 sinh với tuổi 0, không bỏ vì hết hạn hay ngân sách
                double? at = Clock.At(c.SimT); double pb;
                if (at == null) { pb = sp.P0; c.Late = true; } else pb = at.Value; // nhịp của cue đã vẽ ở khung trước
                if (!empty && sp.P1 - pb > LIFE[c.Kind]) { Drop(c, DropReason.Expired); continue; }
                if (JsMath.Hypot(c.X - p.X, c.Y - p.Y) > OFFSCREEN) { Drop(c, DropReason.Offscreen); continue; }
                if (++used[c.Prio] > CAP[c.Prio]) { Drop(c, DropReason.Budget); continue; }
                Birth(c, pb);
            }
            pending = keep;
        }
        void Birth(CombatCue c, double pb)
        {
            c.PBirth = pb; Born.Add(c); Recent.Add(c); Stats.Born++; if (c.Late) Stats.Late++;
            if (c.Prio == 0) { Stats.P0Born++; Stats.P0MaxAge = Math.Max(Stats.P0MaxAge, Clock.Span.P1 - pb); }
        }

        /* ---------- Cue ---------- */
        void Cue(CombatCue c)
        {
            Stats.Made++; c.Seg = Clock.Seg;
            if (hidden) { Drop(c, DropReason.Hidden); return; }
            if (c.Prio == 0) Stats.P0Made++;
            pending.Add(c); Stats.MaxPending = Math.Max(Stats.MaxPending, pending.Count);
        }
        void Drop(CombatCue c, DropReason why) { Stats.Drop[(int)why]++; OnDrop?.Invoke(c, why); }

        /* ---------- Quan sát state ---------- */
        /// <summary>
        /// Đọc state mỗi nhịp tối đa một lần (lần nhận sự kiện đầu tiên của nhịp, hoặc đầu khung vẽ).
        /// Mốc bắt đầu đọc từ StateT nên đúng nhịp dù quan sát thưa; mốc trúng tính trước nên không cần quan sát từng nhịp.
        /// </summary>
        public void Observe(Game g)
        {
            double now = TickOf(g.C.Clock); if (now == seen) return; seen = now;
            bool q = quiet; quiet = false;
            var live = new HashSet<double>();
            void look(Actor a)
            {
                if (a.State != "cast") return; live.Add(a.Id);
                double start = now - Js.Round(a.StateT / DT);
                if (!Tracks.TryGetValue(a.Id, out var tr) || tr.Start != start)
                {
                    if (tr != null) End(tr, a, now, q);
                    tr = Track(a, start); Tracks[a.Id] = tr; Predict(tr, a, now);
                    // Sau gián đoạn, đòn đã đang diễn là chuyện cũ, không phát cue; đòn bắt đầu đúng nhịp này là đòn mới
                    if (!q || start == now)
                        Cue(new CombatCue { Kind = "windup", SimT = start, Actor = a.Id, Arch = tr.Arch, Skill = tr.Skill, X = a.X, Y = a.Y, Dir = a.Dir, Power = tr.Arch == "bossSlam" || tr.Arch == "bossCall" ? 2 : tr.Skill != null ? Power(tr.Skill) : 0, Prio = PrioOf(tr, a, g), Src = "state", Dur = (tr.Impact - tr.Start) * DT });
                }
                Predict(tr, a, now);
            }
            look(g.Player); foreach (var m in g.Mobs) look(m); foreach (var m in g.Pets) look(m);
            var gone = new List<double>();
            foreach (var kv in Tracks) if (!live.Contains(kv.Key)) { End(kv.Value, ActorOf(g, kv.Key), now, q); gone.Add(kv.Key); }
            foreach (var id in gone) Tracks.Remove(id);
            Projs(g, now, q);
            // Vùng địch đang đếm ngược: nhịp nổ là nhịp đầu tiên z.T (cộng dồn DT) ≥ 0
            var zs = new HashSet<double>();
            foreach (var z in g.Zones) if (!z.Friendly && z.T < 0) { zs.Add(z.Id); Booms[z.Id] = now + TicksUntil(z.T, 0); }
            var old = new List<double>(); foreach (var id in Booms.Keys) if (!zs.Contains(id)) old.Add(id);
            foreach (var id in old) Booms.Remove(id);
        }
        static Actor ActorOf(Game g, double id) => g.Player.Id == id ? g.Player : g.Mobs.Find(m => m.Id == id) ?? g.Pets.Find(m => m.Id == id);

        ActionTrack Track(Actor a, double start)
        {
            string who = a.Kind == "player" ? "player" : a.Kind == "pet" ? "pet" : "mob", arch, skill = null;
            // Chiêu của người chơi lấy từ sự kiện cast (sự kiện tới sau nhịp sinh ra nó, nên đòn bắt đầu ở nhịp này hoặc nhịp trước)
            if (who == "player") { skill = castSkill; castSkill = null; arch = ArchOf(skill); }
            else if (who == "pet") arch = "petBite";
            else if (a.CastDur >= BOSS_CAST) arch = a.Def?.Special == "summon" ? "bossCall" : "bossSlam";
            else arch = !string.IsNullOrEmpty(a.Def?.Proj) ? "mobShot" : "mobMelee";
            // Cổ trùng cắn và đặc chiêu boss xảy ra ngay nhịp bắt đầu
            bool instant = arch == "petBite" || arch == "bossSlam" || arch == "bossCall";
            return new ActionTrack { Actor = a.Id, Who = who, Skill = skill, Arch = arch, Start = start, CastDur = a.CastDur, Impact = start, ImpactSeen = instant };
        }
        /// <summary>Tính lại nhịp Impact từ state hiện tại, như sim cộng StateT; choáng thì Impact lùi tới nhịp hết choáng</summary>
        static void Predict(ActionTrack tr, Actor a, double now)
        {
            tr.Frozen = a.Buffs.Exists(b => b.Stun == true);
            if (tr.ImpactSeen) return;
            if (tr.Who == "mob" && !(a.Tele.HasValue && a.Tele.Value != 0)) { tr.ImpactSeen = true; return; } // MobStrike đã chạy
            double k = tr.Who == "player" ? ImpactFrac(tr.Skill) : IMPACT_MOB;
            int n = TicksUntil(a.StateT, a.CastDur * k);
            if (tr.Frozen && tr.Who == "player") foreach (var b in a.Buffs) if (b.Stun == true) n = Math.Max(n, TicksLeft(b.T ?? 0));
            tr.Impact = now + n;
        }
        /// <summary>Đòn kết thúc (rời trạng thái ra đòn): chưa tới Impact là bị ngắt</summary>
        void End(ActionTrack tr, Actor a, double now, bool q)
        {
            if (q || tr.ImpactSeen || now > tr.Impact) return;
            Cue(new CombatCue { Kind = "cancel", SimT = now, Actor = tr.Actor, Arch = tr.Arch, Skill = tr.Skill, X = a?.X ?? 0, Y = a?.Y ?? 0, Dir = a?.Dir ?? 0, Power = 0, Prio = tr.Who == "player" ? 3 : 4, Src = "state" });
        }
        /// <summary>
        /// Đạn mới: nhịp sinh đạn suy từ quãng đã bay (sim đẩy đạn đi ngay trong nhịp sinh), đó là nhịp release của đòn.
        /// Đạn sinh và trúng ngay trong cùng một nhịp thì không bao giờ thấy; khi đó release vẫn đúng nhịp nhờ tính trước.
        /// </summary>
        void Projs(Game g, double now, bool q)
        {
            var ids = new HashSet<double>();
            foreach (var pr in g.Projs)
            {
                ids.Add(pr.Id); if (projSeen.Contains(pr.Id)) continue; projSeen.Add(pr.Id);
                double extra = pr.Friendly ? PROJ_EXTRA_PLAYER : PROJ_EXTRA_MOB;
                // Quãng bay ban đầu như sim đặt lúc sinh đạn: Range + extra, chiêu có Fly thì Range × Fly
                double L0 = pr.Skill?.Fly != null ? pr.Skill.Range * pr.Skill.Fly.Value : (pr.Skill != null ? pr.Skill.Range : g.Mobs.Find(m => m.Id == pr.Owner)?.Def?.Range ?? 0) + extra;
                double step = JsMath.Hypot(pr.Vx, pr.Vy) * DT, born = now - Math.Max(0, Js.Round((L0 - pr.Left) / step) - 1);
                Tracks.TryGetValue(pr.Owner, out var tr);
                // Đạn của nhịp sau động tác (Game.Tails) thuộc đòn trước: chỉ nhận đạn đúng chiêu của đòn đang ra
                bool mine = tr == null || tr.Who != "player" || tr.Skill == null || pr.Skill?.Id == tr.Skill;
                if (tr != null && mine && !tr.ImpactSeen && (tr.Arch == "bolt" || tr.Arch == "mobShot")) { tr.ImpactSeen = true; tr.Impact = born; if (tr.Who == "player" && (!q || born == now)) Recover(tr, g.Player, born); }
                // Nhiều đạn một đòn (bắn tỏa) chỉ một cue release
                if ((!q || born == now) && pr.Owner == g.Player.Id && !released.Contains(born))
                {
                    released.Add(born);
                    Cue(new CombatCue { Kind = "release", SimT = born, Actor = pr.Owner, Arch = "bolt", Skill = pr.Skill?.Id, X = g.Player.X, Y = g.Player.Y, Dir = JsMath.Atan2(pr.Vy, pr.Vx), Color = pr.Color, Power = pr.Skill != null ? Power(pr.Skill.Id) : 0, Prio = 3, Src = "state" });
                }
            }
            projSeen.RemoveWhere(id => !ids.Contains(id));
            released.RemoveWhere(t => t < now - 20);
        }
        /// <summary>Cue tàn khí (Recovery) của người chơi: một nhịp sau Impact, tại chỗ người chơi</summary>
        void Recover(ActionTrack tr, Actor a, double at)
        {
            Cue(new CombatCue { Kind = "recover", SimT = at + 1, Actor = a.Id, Arch = tr.Arch, Skill = tr.Skill, X = a.X, Y = a.Y, Dir = a.Dir, Power = tr.Skill != null ? Power(tr.Skill) : 0, Prio = 3, Src = "state" });
        }
        static int PrioOf(ActionTrack tr, Actor a, Game g) => tr.Who == "player" ? 3 : tr.Who == "pet" ? 4 : a.Target == g.Player.Id ? 2 : 4;

        /// <summary>Độ nặng của chiêu: đánh thường 0, chiêu hồi dưới 10 s là 1, chiêu lớn 2</summary>
        public static int Power(string id) { var s = id == null ? null : Skills.SKILL[id]; return s == null || s.Cd == 0 ? 0 : s.Cd < 10 ? 1 : 2; }
        public static string ArchOf(string id) => (id == null ? null : Skills.SKILL[id])?.Kind ?? "strike";
    }
}
