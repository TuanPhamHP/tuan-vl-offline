// Giang hồ 100 bot: bộ não PK của bot hiện thân (chủ dự án báo 24/12/2026 bot PK "rất ngố": không dùng chiêu áp sát, không kéo người chơi
// lại, không né chiêu). Chọn chiêu theo tình huống: người chơi chạy trốn thì khống chế, kéo về, lướt, xung kích; người chơi đang bị khống
// chế thì dồn chiêu lớn; chiêu đánh tới được ngay hơn chiêu phải đuổi. Chiêu nhắm đất đón đầu chỗ người chơi sẽ tới. Né vùng chiêu, chiêu
// quanh thân, chiêu nhắm đất người chơi đang niệm, xung kích và đạn đang bay tới; phản xạ và xác suất né theo tay nghề bot. Giữa hai chiêu
// vẫn bám theo người chơi. Phát chiêu qua FoeResolve (pk = true) như đấu thủ lôi đài; số liệu ở GiangHo.PK_REACT…
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        static readonly double[] DODGE_TURNS = { 0, 0.6, -0.6, 1.2, -1.2 };

        /// <summary>Tay nghề PK của bot (0..1): hiếu chiến, chăm cày, cấp cao thì phản xạ nhanh, né nhiều, đón đầu trúng</summary>
        static double PcKnack(GhLive g) => Math.Min(1, 0.25 + 0.45 * g.Def.War + 0.2 * g.Def.Grind + Math.Min(0.1, g.S.Lvl / 900));

        static double PcKnack(PcState s) => s.Knack >= 0 ? s.Knack : PcKnack(s.G);

        static bool Ctrl(Buff b) => b != null && (b.Stun == true || b.Root == true || Tr(b.Slow));

        /// <summary>Hệ số một lần tung (hệ số × tổng nhịp × số lần đánh của vùng) để so chiêu với nhau</summary>
        static double PvpDmg(SkillDef sk)
        {
            double co = sk.Coef; if (sk.Beats != null) { double k = 0; foreach (var b in sk.Beats) k += b.K; co *= k; } if (Tr(sk.Ticks)) co *= sk.Ticks.Value;
            return Math.Max(0, co);
        }

        /// <summary>Tầm ra đòn lên người chơi: chiêu quanh thân thì trong bán kính, tăng sức thì mọi chỗ</summary>
        double PvpReach(SkillDef sk) => PvpReach(sk, Player);
        /// <summary>Tầm ra đòn lên đối thủ t (người chơi, đồng đội, người chơi ảo khác)</summary>
        static double PvpReach(SkillDef sk, Actor t)
        {
            bool nova = sk.Kind == "nova"; if (Skills.SelfCast(sk) && !nova) return 1e9;
            return nova ? sk.Radius * 0.8 : sk.Range + t.R * 0.6;
        }

        /// <summary>Đòn thường của bot (chiêu không hồi chiêu tầm xa nhất)</summary>
        static SkillDef PcBasic(PcState s) { SkillDef b = null; foreach (var sk in s.Kit) if (!Tr(sk.Cd) && (b == null || sk.Range > b.Range)) b = sk; return b; }

        /// <summary>
        /// Chọn chiêu đánh người chơi như người chơi PK thật: tăng sức khi chưa có; chiêu đánh tới được ngay hơn chiêu phải đuổi, đòn thường
        /// trong tầm hơn chiêu ngoài tầm; người chơi chạy trốn (PcState.Run) thì ưu tiên khống chế, kéo về, lướt và xung kích áp sát; người chơi
        /// đang bị khống chế thì dồn chiêu lớn (hồi từ 20 giây); bot đánh xa bị áp sát thì khống chế để cắt đuôi. Lướt không sát thương, không
        /// khống chế chỉ dùng để áp sát; đang bị định thân thì không lướt
        /// </summary>
        SkillDef PcPickVs(Actor a, PcState s, double dist)
        {
            var p = Player; bool clear = ClearLine(a.X, a.Y, p.X, p.Y, 0.05), rooted = HasRoot(a), flee = s.Run > GiangHo.PK_FLEE_V;
            bool held = p.Buffs.Exists(b => !b.Good && Ctrl(b));
            // Bot giang hồ (có hồ sơ) nối combo như đấu thủ lôi đài (Game.Duel.Brain.cs): khống chế sắp tan thì nối khống chế, còn lâu thì dồn
            // chiêu sát thương kịp trúng; boss sư môn (không hồ sơ) giữ cách chọn cũ
            bool pro = s.G != null; double heldLeft = pro ? HeldLeft(p) : 0;
            var basic = PcBasic(s); double top = 0, far = basic != null ? PvpReach(basic) : 0; var ride = Mounts.RideOf(s.C);
            foreach (var sk in s.Kit)
            {
                // chiêu trấn phái (SkillDef.Sk) chỉ bộ não PK chung dùng, theo sát khí của nó (Game.SatKhi.cs); luật chiêu theo ngựa như người chơi
                if (!Tr(sk.Cd) || s.Cds[sk.Id] > 0 || a.Mp < sk.Mp || sk.Sk > 0 || Mounts.HorseRule(ride, sk) != null) continue;
                if (sk.Kind == "buff") { if (sk.Buff != null && !a.Buffs.Exists(b => b.Id == sk.Id)) return sk; continue; }
                top = Math.Max(top, PvpDmg(sk));
                if (sk.Kind != "dash") far = Math.Max(far, PvpReach(sk));
            }
            bool ranged = basic != null && basic.Range > 3;
            // Cần áp sát: bot đánh xa khi người chơi ra ngoài tầm mọi chiêu, bot cận chiến khi người chơi giãn quá RUSH_FROM ô
            bool gap = dist > (ranged ? far + 1 : Arena.RUSH_FROM);
            SkillDef best = null; double bs = double.MinValue;
            foreach (var sk in s.Kit)
            {
                if (!Tr(sk.Cd) || s.Cds[sk.Id] > 0 || a.Mp < sk.Mp || sk.Kind == "buff" || sk.Sk > 0) continue;
                bool dash = sk.Kind == "dash", ctrl = Ctrl(sk.Debuff) && !p.Buffs.Exists(b => b.Id == sk.Id);
                double dmg = PvpDmg(sk), reach = PvpReach(sk);
                if (sk.Kind == "nova" && dist > sk.Radius + 1) continue;
                if (dash && (rooted || sk.Range < GiangHo.PK_DASH_MIN || dist > sk.Range + 1 || !clear)) continue;
                if (dash && dmg <= 0 && !ctrl && !gap) continue;
                double sc = 0.5 + 0.5 * (top > 0 ? dmg / top : 0);
                sc += dist <= reach && clear ? 0.6 : -0.4 + 0.03 * Math.Min(10, reach);
                double hitAt = pro ? CastDur(a, sk) * (sk.Impact ?? 0.45) : 0;
                if (ctrl) sc += flee ? 1 : held ? (pro && heldLeft < hitAt + 0.15 ? 0.3 : -0.2) : 0.4;
                if (pro && !Ctrl(sk.Debuff) && sk.Coef > 0 && heldLeft > hitAt + 0.05) sc += sk.Cd >= 20 ? 0.5 : 0.3;
                if (ctrl && ranged && dist < Arena.KITE_NEAR + 1) sc += 0.4;
                if (sk.Pull && dist > 1.8) sc += flee ? 1.2 : 0.5;
                if (dash && gap) sc += flee ? 1.3 : 0.8;
                if (sk.Cd >= 20) sc += held ? 0.3 : -0.25;
                if (sk.Debuff != null && !ctrl && !p.Buffs.Exists(b => b.Id == sk.Id)) sc += 0.15;
                sc += GhNext() * 0.2;
                if (sc > bs) { bs = sc; best = sk; }
            }
            if (basic != null && 0.3 + (dist <= PvpReach(basic) && clear ? 0.6 : -0.4) + GhNext() * 0.2 > bs) best = basic;
            return best;
        }

        /// <summary>
        /// Bot đang đánh người chơi: né trước (PcDodge), giữa hai chiêu vẫn bám theo (PcPress), rồi ra chiêu PcPickVs chọn, đuổi tới tầm nếu
        /// cần. Chiêu nhắm đất đón đầu chỗ người chơi sẽ tới lúc chiêu nổ theo tay nghề; xung kích lao dần trong lúc ra đòn (PcRushStep).
        /// Người chơi chết, đi xa, vào chỗ cấm đánh thì thôi
        /// </summary>
        void PcFight(Actor a, PcState s, double dt)
        {
            var p = Player; double dist = Dist(a.X, a.Y, p.X, p.Y);
            if (!PkField || p.Hp <= 0 || Dead || dist > GiangHo.PK_DROP) { PkStop(a, s); return; }
            s.Quiet = 0; a.Target = p.Id;
            // Tốc độ người chơi giãn khoảng cách (ô mỗi giây), làm mượt qua vài nhịp
            if (s.PrevD > 0) s.Run = s.Run * 0.7 + (dist - s.PrevD) / dt * 0.3;
            s.PrevD = dist; s.DodgeCd -= dt;
            if (s.DodgeTo != null)
            {
                s.DodgeT -= dt;
                if (s.DodgeT > 0 && Dist(a.X, a.Y, s.DodgeTo.X, s.DodgeTo.Y) > 0.05 && Step(a, s.DodgeTo.X, s.DodgeTo.Y, dt)) return;
                s.DodgeTo = null; a.State = "idle"; a.StateT = 0;
            }
            var basic = PcBasic(s);
            if (PcDodge(a, s, basic != null && basic.Range > 3, dist, dt)) return;
            // Đã thấy chiêu sắp trúng và định né thì không ra đòn mới (ra đòn là kẹt trong động tác tới khi dứt); người chơi ra đòn liên tục
            // thì bot giang hồ chỉ chờ tối đa 0,5 giây rồi đánh tiếp, không đứng im cả trận (26/12/2026, cùng lỗi với đấu thủ lôi đài)
            bool wait = s.Threat != null && !s.Stay; s.ThreatT = wait ? s.ThreatT + dt : 0;
            if (s.Think > 0 || (wait && (s.G == null || s.ThreatT < 0.5))) { PcPress(a, s, basic, dist, dt); return; }
            var sk = PcPickVs(a, s, dist); if (sk == null) { PcPress(a, s, basic, dist, dt); return; }
            bool nova = sk.Kind == "nova"; bool self = Skills.SelfCast(sk) && !nova;
            if (!self && (dist > PvpReach(sk) || !ClearLine(a.X, a.Y, p.X, p.Y, 0.05))) { PcChase(a, s, p, Math.Max(1, (nova ? sk.Radius * 0.8 : sk.Range) * 0.85), dt); return; }
            s.SideTo = null; a.Path = new List<Pt>(); a.Dir = JsMath.Atan2(p.Y - a.Y, p.X - a.X);
            if (Tr(sk.Cd)) s.Cds[sk.Id] = sk.Cd * (1 - a.St.Cdr);
            a.Mp = Math.Max(0, a.Mp - sk.Mp);
            a.State = "cast"; a.StateT = 0; a.CastDur = CastDur(a, sk); a.CastId = sk.Id;
            double tx = p.X, ty = p.Y;
            if (sk.Kind == "blast")
            {
                // Đón đầu: người chơi đang chạy thì nhắm chỗ nó sẽ tới lúc chiêu nổ, không quá tầm chiêu (tay nghề càng cao càng đón trúng)
                double lead = a.CastDur * (sk.Impact ?? 0.45) * PcKnack(s) / dt;
                tx += (p.X - p.Px) * lead; ty += (p.Y - p.Py) * lead;
                double d = Dist(a.X, a.Y, tx, ty), max = sk.Range + 1;
                if (d > max) { tx = a.X + (tx - a.X) / d * max; ty = a.Y + (ty - a.Y) / d * max; }
            }
            s.Pend = sk; s.PendVs = true; s.PendT = p.Id; s.PendX = tx; s.PendY = ty; s.CastN++; s.CastId = sk.Id; s.RushLeft = 0;
            if (sk.Rush && dist > 1.05)
            {
                // Xung kích: lao tới cách người chơi 1 ô, không quá tầm chiêu, tới mốc Impact thì hết quãng
                double go = Math.Min(sk.Range, dist - 1);
                s.Rx = (p.X - a.X) / dist; s.Ry = (p.Y - a.Y) / dist; s.RushLeft = go; s.RushV = go / Math.Max(0.05, a.CastDur * (sk.Impact ?? 0.45));
            }
        }

        /// <summary>Giữa hai chiêu: người chơi ra ngoài tầm đòn thường thì đuổi theo, trong tầm thì đứng chờ ra đòn</summary>
        void PcPress(Actor a, PcState s, SkillDef basic, double dist, double dt)
        {
            var p = Player; double keep = Math.Max(1, (basic?.Range ?? 1.5) * 0.85);
            if (dist > keep + 0.3 || !ClearLine(a.X, a.Y, p.X, p.Y, 0.05)) PcChase(a, s, p, keep, dt);
            else if (a.State == "move") { a.State = "idle"; a.StateT = 0; a.Path = new List<Pt>(); }
        }

        /// <summary>Một nhịp xung kích của bot nhắm đối thủ t (mặc định người chơi): lao theo hướng đã định; true là tới nơi (hết quãng, chạm đối thủ hoặc vật cản)</summary>
        bool PcRushStep(Actor a, PcState s, double dt, Actor t = null)
        {
            double step = Math.Min(s.RushLeft, s.RushV * dt), nx = a.X + s.Rx * step, ny = a.Y + s.Ry * step;
            if (Blocked(nx, ny)) { s.RushLeft = 0; return true; }
            a.X = nx; a.Y = ny; s.RushLeft -= step;
            var p = t ?? Player; if (JsMath.Hypot(p.X - a.X, p.Y - a.Y) < p.R + Skills.RUSH_HIT) { s.RushLeft = 0; return true; }
            return s.RushLeft <= 1e-6;
        }

        /// <summary>
        /// Né chiêu của phía người chơi (người chơi, đồng đội, thú): vùng chiêu đang phủ hay sắp nổ lên chỗ mình, chiêu quanh thân hay chiêu
        /// nhắm đất người chơi đang niệm, đòn đánh quanh người có hồi chiêu khi đứng trước mặt, xung kích đang lao tới, đạn đang bay tới. Lấy mối
        /// nguy sắp trúng nhất trong PK_DODGE_LOOK giây; gặp mối nguy mới thì gieo né hay chịu trận theo tay nghề, phản xạ xong mới chạy: vùng
        /// tròn thì chạy thẳng ra, đường bay thì tránh sang ngang. Đạn người chơi đang niệm nhắm mình thì canh tới lúc phát mới tránh (đạn nhắm
        /// chỗ mình lúc phát); chiêu khóa mục tiêu khác (đòn đơn, chiêu vùng nhắm thẳng mình) không né được. Vùng bám quanh người chơi chỉ bot
        /// đánh xa mới lùi ra. Có chỗ né thì đặt bước né và trả true
        /// </summary>
        /// <remarks>
        /// vsFoes (người chơi ảo phe người chơi ở chiến trường): mối nguy là vùng, đạn của bot phe địch (Friendly = false) và chiêu quanh thân,
        /// chiêu nhắm đất bot phe địch đang niệm; không nhìn chiêu của người chơi
        /// </remarks>
        bool PcDodge(Actor a, PcState s, bool ranged, double dist, double dt, bool vsFoes = false)
        {
            if (HasRoot(a)) return false;
            var p = Player; object key = null; double when = GiangHo.PK_DODGE_LOOK, go = 0, ux = 0, uy = 0; bool hold = false;
            void circle(object k, double cx, double cy, double r, double t)
            {
                double dd = Dist(a.X, a.Y, cx, cy); if (dd >= r + a.R || t > when) return;
                key = k; when = t; hold = false; go = r + a.R + 0.4 - dd;
                if (dd > 0.05) { ux = (a.X - cx) / dd; uy = (a.Y - cy) / dd; } else { ux = -JsMath.Cos(a.Dir); uy = -JsMath.Sin(a.Dir); }
            }
            // Đường bay từ (x0, y0) theo (vx, vy) ô mỗi giây, nửa bề rộng w, dài len, chờ t0 giây mới đi; side là khoảng cách vuông góc có dấu
            void line(object k, double x0, double y0, double vx, double vy, double w, double len, double t0, bool wait)
            {
                double v = JsMath.Hypot(vx, vy); if (v < 1e-6) return;
                double dx = vx / v, dy = vy / v, rx = a.X - x0, ry = a.Y - y0, along = rx * dx + ry * dy, side = ry * dx - rx * dy, clear = w + a.R + 0.2;
                if (along < -a.R || along > len + a.R || Math.Abs(side) >= clear) return;
                double t = t0 + Math.Max(0, along - w) / v; if (t > when) return;
                double sg = side >= 0 ? 1 : -1;
                key = k; when = t; hold = wait; go = clear + 0.3 - Math.Abs(side); ux = -dy * sg; uy = dx * sg;
            }
            foreach (var z in Zones)
            {
                if (vsFoes ? z.Friendly || !IsBfFoe(z.Owner) : !z.Friendly || PcOf(z.Owner) != null) continue;
                if (z.T >= z.Dur || z.Wall || z.Trap || (!vsFoes && z.Chase.HasValue) || (z.Coef <= 0 && z.Skill?.Debuff == null)) continue;
                if (z.Follow.HasValue && !ranged) continue;
                circle(z, z.X, z.Y, z.R, Math.Max(0, -z.T));
            }
            if (vsFoes)
                foreach (var o in bfFoes)
                {
                    // Chiêu quanh thân, chiêu nhắm đất bot phe địch đang niệm phủ lên mình
                    if (o.Hp <= 0 || o.State != "cast" || !ally.TryGetValue(o.Id, out var os) || os.Pend == null) continue;
                    var od = os.Pend; double t = Math.Max(0, o.CastDur * (od.Impact ?? 0.45) - o.StateT);
                    if (od.Kind == "nova") circle(os, o.X, o.Y, od.Radius, t);
                    else if (od.Kind == "blast") circle(os, os.PendX, os.PendY, od.Radius, t);
                }
            else if (p.State == "cast" && pend != null && !pend.Fired && Tr(pend.Sd.Cd))
            {
                var sd = SkillAt(pend.Sd.Id); double t = Math.Max(0, p.CastDur * (sd.Impact ?? 0.45) - p.StateT);
                if (pend.RushLeft > 0 && !pend.Hop) line(pend, p.X, p.Y, pend.Rx * pend.RushV, pend.Ry * pend.RushV, sd.Radius, pend.RushLeft + Skills.RUSH_HIT + sd.Radius, 0, false);
                else if (sd.Kind == "nova") circle(pend, p.X, p.Y, sd.Radius, t);
                else if (sd.Kind == "blast" && pend.Target == 0) circle(pend, pend.X, pend.Y, sd.Radius, t);
                else if (sd.Kind == "strike" && !sd.Single)
                {
                    double da = JsMath.Atan2(a.Y - p.Y, a.X - p.X) - p.Dir; da = JsMath.Atan2(JsMath.Sin(da), JsMath.Cos(da));
                    if (Math.Abs(da) < (Tr(sd.Arc) ? sd.Arc.Value * Math.PI / 360 : 1.15)) circle(pend, p.X, p.Y, Tr(sd.Arc) ? sd.Radius : sd.Radius + 0.7, t);
                }
                else if (sd.Kind == "bolt" && pend.Target == a.Id)
                    line(pend, p.X, p.Y, a.X - p.X, a.Y - p.Y, sd.Radius * Skills.PROJ_HIT_K, sd.Range + 1.2, t + dist / Skills.ProjV(sd), t > 0.1);
            }
            foreach (var q in Projs)
            {
                if (vsFoes ? q.Friendly || !IsBfFoe(q.Owner) : !q.Friendly || PcOf(q.Owner) != null) continue;
                if (q.Left <= 0 || (q.Hit != null && q.Hit.Contains(a.Id))) continue;
                line(q, q.X, q.Y, q.Vx, q.Vy, q.R, q.Left, Math.Max(0, q.Delay), false);
            }
            if (key == null) { s.Threat = null; return false; }
            if (key != s.Threat)
            {
                // Đạn vừa phát từ chiêu đang canh thì giữ nguyên phản xạ và quyết định đã gieo
                bool chain = s.Threat is Pending op && key is Projectile nq && nq.Skill?.Id == op.Sd.Id;
                s.Threat = key;
                if (!chain) { double k = PcKnack(s); s.React = GiangHo.PK_REACT + (1 - k) * GiangHo.PK_REACT_K; s.Stay = GhNext() >= GiangHo.PK_DODGE_P * k; }
            }
            s.React -= dt;
            if (s.Stay || s.React > 0 || hold || s.DodgeCd > 0 || go > GiangHo.PK_DODGE_MAX) return false;
            // Thử hướng chính, rồi lệch hai bên; lấy hướng đầu tiên có ô trống gần đúng chỗ muốn tới và đường thông
            foreach (double turn in DODGE_TURNS)
            {
                double c = JsMath.Cos(turn), sn = JsMath.Sin(turn), vx = ux * c - uy * sn, vy = ux * sn + uy * c, r = go + 0.2, wx = a.X + vx * r, wy = a.Y + vy * r;
                var to = PathFind.NearestFree(Map, new Pt(wx, wy));
                if (to == null || Dist(to.X, to.Y, wx, wy) > 0.8 || !ClearLine(a.X, a.Y, to.X, to.Y)) continue;
                s.DodgeTo = to; s.DodgeT = r / Math.Max(0.5, SpeedOf(a)) + 0.25; s.DodgeCd = GiangHo.PK_DODGE_CD; s.Threat = null;
                s.SideTo = null; a.Path = new List<Pt>(); Step(a, to.X, to.Y, dt); return true;
            }
            s.DodgeCd = 0.4; return false;
        }

        /// <summary>Đòn của bot PK đẩy lùi (Push) hay kéo người chơi về sát mình (Pull) như PushPull của người chơi; đang khinh công thì không</summary>
        void FoeShove(Actor m, SkillDef sd)
        {
            var p = Player; if (p.Hp <= 0 || Leap != null) return;
            if (Tr(sd.Push)) Knock(p, p.X - m.X, p.Y - m.Y, sd.Push.Value);
            else if (sd.Pull) { double d = Dist(m.X, m.Y, p.X, p.Y); if (d > 1.05) Knock(p, m.X - p.X, m.Y - p.Y, d - 1); }
        }
    }
}
