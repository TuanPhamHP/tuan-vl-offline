// Lớp chiến thuật chiến trường của bộ não PK chung (docs/thiet-ke/pk-ai.md mục 5, vòng C; chủ dự án 26/12/2026: bot PK "thông minh" ở mọi
// hoạt động). Bot hai phe (đồng đội Kind "ally" và bot phe địch Kind "bf") là nhân vật đầy đủ như người chơi cùng cấp (Chars.BuildFighter),
// mỗi con một PkMind và một PcState của bộ não chung (Game.Pk.Brain.cs: kế đánh theo nhánh, combo, né, khinh công, bình); phe ta đánh qua
// AllyResolve, né đòn của phe địch; phe địch đánh qua FoeResolve, đòn vùng và đạn trúng cả người chơi lẫn đồng đội. Lớp này lo việc của đội:
// chọn mục tiêu (dồn người yếu, dồn cùng một người, che đồng đội máu thấp, không đuổi vào sát hậu doanh địch), giữ thôn giữa và đội hình khi
// chưa thấy địch, đông hơn rõ thì đẩy lên, rút về hậu doanh hồi máu. Số liệu ở Data/BfAi.cs.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Trạng thái bộ não chung của bot chiến trường (theo Actor.Id); AllyState vẫn giữ để renderer, đồng đội đọc lượt ra đòn</summary>
        readonly Dictionary<double, PcState> bfBrain = new Dictionary<double, PcState>();

        /// <summary>PcState của bộ não chung nếu a là bot chiến trường đã gắn bộ não; null nếu không</summary>
        PcState BfPs(Actor a) => Bf != null && bfBrain.Count > 0 && bfBrain.TryGetValue(a.Id, out var s) ? s : null;

        /// <summary>Hạng đồ của bot chiến trường như bot giang hồ hiện thân (GhTier); giang hồ tắt thì theo chăm cày của hồ sơ</summary>
        int BfTier(GhDef d) { var g = Gh.Count > 0 ? GhById(d.Id) : null; return g != null ? GhTier(g) : d.Grind >= DoSat.GRIND_TIER ? 1 : 0; }

        /// <summary>Tay nghề theo hồ sơ (như PcKnack của bot giang hồ: hiếu chiến, chăm cày, cấp)</summary>
        static double BfKnack(GhDef d, double lv) => Math.Min(1, 0.25 + 0.45 * d.War + 0.2 * d.Grind + Math.Min(0.1, lv / 900));

        /// <summary>
        /// Gắn bộ não chung cho bot chiến trường vừa dựng: PkMind (yếu quyết, dòng kích hoạt sửa chỉ số), PcState với bộ chiêu PK (phe ta bỏ gọi
        /// thú, bẫy vì thú, bẫy của người chơi ảo chỉ có bản đánh phe người chơi), tay nghề theo hồ sơ
        /// </summary>
        void BfBrainNew(Actor a, AllyState s, GhDef d, bool mine, int tier)
        {
            var c = s.C; var k = PkNew(a, c); PkJue(k, c, a.St, tier); PkProcsBuild(k, c); a.Hp = a.St.HpMax; a.Mp = a.St.MpMax;
            // Chiến trường cấm chiêu trấn phái (Game.SatKhi.cs, luật VNG chiến trường liên server)
            var kit = PkKit(k, c, c.Sect, c.Branch, a.Lvl, true);
            if (mine) kit.RemoveAll(x => x.Kind == "summon" || x.Trap);
            double kn = BfKnack(d, a.Lvl);
            var ps = new PcState { Kit = kit, Cds = s.Cds, Knack = kn };
            s.Kit = kit; bfBrain[a.Id] = ps;
            k.Dec = new Rng((uint)(a.Id * 15485863 + 0x6bf));
            BfBrainLife(a, mine);
        }

        /// <summary>Một lần sống mới (vào trận, hồi sinh ở hậu doanh): thân mới, bình đầy, quan sát lại từ đầu</summary>
        void BfBrainLife(Actor a, bool mine)
        {
            var k = PkOf(a); var ps = BfPs(a); if (k == null || ps == null) return;
            PkSongStop(a, k); PkPetsClear(k);
            int pt = Economy.PotDropTier(a.Lvl, false);
            var body = new PkBody { PotMax = BfAi.POTS, FoePotT = pt, FoeMpT = Economy.POTS["mp"] != null ? pt : -1 };
            double kn = ps.Knack; var ai = ArenaAi.TIERS[kn >= 0.8 ? 2 : kn >= 0.55 ? 1 : 0];
            PkBrainReset(k, body, ai, k.Dec, false, null, null, mine);
            k.Qi = PkQiMax(k, ps); k.ChainT = 0; k.Chain = null; k.ChainSeen.Clear(); k.PickAt = 0;
            ps.Pend = null; ps.DodgeTo = null; ps.Threat = null; ps.RushLeft = 0; ps.PrevD = 0; ps.Run = 0; ps.SideTo = null; ps.Think = 0;
        }

        /// <summary>Bot có bộ não đang gục chờ hồi sinh: hồi chiêu vẫn chạy như người chơi, khúc đàn, thú, mục tiêu bỏ</summary>
        void BfDeadTick(Actor a, AllyState s, double dt)
        {
            CdTick(s.Cds, null, dt);
            var k = PkOf(a); if (k == null) return;
            if (k.Song != null) PkSongStop(a, k);
            if (k.Pets.Count > 0) PkPetsClear(k);
            k.Target = 0;
        }

        /// <summary>Việc không tốn lượt của bộ não mỗi nhịp, kể cả lúc bị choáng: hồi chiêu, máu, nội lực, bình, khinh công đang bay, thú, khúc đàn, trận</summary>
        void BfUpkeep(Actor a, PcState ps, double dt)
        {
            var k = PkOf(a); if (k?.Body == null) return;
            var t = k.Target != 0 ? Actor(k.Target) : null; if (t != null && t.Hp <= 0) t = null;
            PkAlways(a, k, ps, t, dt); PkPetsTick(k, t, dt); PkSongTick(a, k, t, dt); PkToggleTick(a, dt);
        }

        /// <summary>
        /// Một nhịp hành động của bot chiến trường có bộ não (không gọi khi bị choáng): chuẩn bị thì đứng ở hậu doanh; máu thấp thì rút về hồi
        /// máu; chọn mục tiêu theo đội; không có thì giữ thôn giữa, đội hình; có thì đánh bằng bộ não chung. Đồng bộ lượt ra đòn sang AllyState
        /// cho renderer, cho bot phe kia quan sát
        /// </summary>
        void BfAct(Actor a, AllyState s, PcState ps, bool mine, double dt)
        {
            var k = PkOf(a); if (k?.Body == null) return;
            try
            {
                if (Bf.Phase != "fight") { BfAdvance(a, mine, dt); return; }
                if (k.Body.Leap != null) return;
                // Rút về hậu doanh: máu rất thấp, hay thấp mà hết bình (BfRetreat giữ tới khi hồi BACK_AT máu)
                bool was = s.Back;
                // Thiên Môn Trận không rút về hậu doanh (BfRetreat): gục không mất điểm, dậy rồi ra tiền tuyến đầy máu
                if (!s.Back && a.State != "cast" && k.Song == null && Bf.Tmt == null && Bf.Qhc == null)
                {
                    var d = k.Body; bool dry = d.FoePots >= d.PotMax || d.FoePotCd > 1.5; double hp = a.Hp / a.St.HpMax;
                    if (hp < BfAi.RETREAT_HP || (hp < BfAi.RETREAT_DRY && dry)) { s.Back = true; PkSongStop(a, k); }
                }
                bool back = BfRetreat(a, s, dt);
                if (!was && s.Back) k.Retreats++;
                if (back) { if (PkCanLeap(a, k) && !BfSafe(a)) BfLeapHome(a, k, ps); return; }
                var t = BfPick(a, mine, k);
                if (t == null) { k.Target = 0; a.Target = 0; BfHold(a, s, mine, dt); BfSpace(a, mine, dt); return; }
                PkFight(a, k, ps, t, dt); BfSpace(a, mine, dt);
            }
            finally
            {
                s.CastN = ps.CastN; s.CastId = ps.CastId; s.Pend = a.State == "cast" ? ps.Pend : null; s.PendX = ps.PendX; s.PendY = ps.PendY; s.PendT = ps.PendT;
            }
        }

        /// <summary>Rút về: khinh công về phía hậu doanh mình khi được (đúng số khinh công người chơi)</summary>
        void BfLeapHome(Actor a, PkMind k, PcState ps)
        {
            var cp = BfCamp(BfSideOf(a)); double dx = cp.X - a.X, dy = cp.Y - a.Y, d = JsMath.Hypot(dx, dy); if (d < ChienTruong.PEACE_R + 2) return;
            double go = Math.Min(Skills.QG_RANGE, d - ChienTruong.PEACE_R * 0.5);
            var to = PathFind.NearestFree(Map, new Pt(a.X + dx / d * go, a.Y + dy / d * go));
            if (to != null && PkLeapTo(a, k, ps, to.X, to.Y)) k.Escapes++;
        }

        /// <summary>Người phe x đang nhắm ai (bộ não chung: PkMind.Target; người chơi: lệnh đánh; đồng đội cũ: chiêu đang niệm)</summary>
        double BfAim(Actor x)
        {
            if (x == Player) return Order?.Target ?? 0;
            var k = PkOf(x); if (k != null && k.Target != 0) return k.Target;
            return x.Target;
        }

        /// <summary>
        /// Chọn mục tiêu theo đội (BfAi): dồn người yếu, dồn cùng một người với đồng đội, che đồng đội máu thấp (đánh kẻ đang đánh người đó), không
        /// đuổi vào sát hậu doanh địch; đang ra đòn hay chưa tới lượt cân nhắc lại thì giữ mục tiêu cũ. Chỉ chọn người trong tầm thấy, có đường nhìn,
        /// không đứng trong vùng hòa bình. Kẻ đã đủ người dồn thì bot chưa nhắm nó chọn kẻ khác (chia lửa, BfAi.SPREAD_*)
        /// </summary>
        Actor BfPick(Actor a, bool mine, PkMind k)
        {
            var cur = k.Target != 0 ? Actor(k.Target) : null;
            bool ok(Actor o) => o != null && o.Hp > 0 && (o != Player || !Dead) && !BfSafe(o) && !Hidden(o) && Dist(a.X, a.Y, o.X, o.Y) < ChienTruong.SEE * 1.3;
            if (ok(cur) && (a.State == "cast" || C.Clock < k.PickAt)) return cur;
            k.PickAt = C.Clock + BfAi.PICK;
            var best = BfBest(a, mine, cur, out bool bestPeel);
            if (best != null && best != cur) { if (bestPeel) k.Peels++; k.Picks++; }
            if (best != null) k.Target = best.Id;
            return best;
        }

        /// <summary>Chấm điểm mục tiêu theo đội cho người a (BfPick, auto người chơi qua BfTargetFor); chỉ đọc, không đổi gì</summary>
        Actor BfBest(Actor a, bool mine, Actor cur, out bool bestPeel)
        {
            var foes = new List<Actor>(); var mates = new List<Actor>();
            if (mine) { foes.AddRange(bfFoes); if (!Dead) mates.Add(Player); mates.AddRange(Allies); }
            else { if (!Dead) foes.Add(Player); foes.AddRange(Allies); mates.AddRange(bfFoes); }
            Actor best = null; double bs = double.MinValue; bestPeel = false;
            foreach (var o in foes)
            {
                // Kẻ đang tàng hình (Tàn Ảnh) thì không thấy, như người chơi không nhắm được
                if (o.Hp <= 0 || (o == Player && Dead) || BfSafe(o) || Hidden(o)) continue;
                double d = Dist(a.X, a.Y, o.X, o.Y); if (d >= ChienTruong.SEE || !ClearLine(a.X, a.Y, o.X, o.Y, 0.05)) continue;
                double hpF = o.Hp / Math.Max(1, o.St.HpMax);
                var oc = BfCamp(BfSideOf(o)); if (Dist(o.X, o.Y, oc.X, oc.Y) < ChienTruong.PEACE_R + BfAi.CAMP_GAP && hpF >= BfAi.CHASE_HP) continue;
                int focus = 0; bool peel = false; double aim = BfAim(o);
                foreach (var m in mates)
                {
                    if (m == a || m.Hp <= 0) continue;
                    if (BfAim(m) == o.Id) focus++;
                    if (m.Id == aim && m.Hp < m.St.HpMax * BfAi.PEEL_HP && Dist(m.X, m.Y, a.X, a.Y) < BfAi.PEEL_R) peel = true;
                }
                double sc = -d * BfAi.DIST_K + (1 - hpF) * BfAi.LOW_K + Math.Min(BfAi.FOCUS_MAX, focus) * BfAi.FOCUS_K + (peel ? BfAi.PEEL_K : 0) + (o == cur ? BfAi.STICK : 0);
                // Chia lửa: đã đủ người dồn kẻ này (theo máu còn) thì bot chưa nhắm nó trừ điểm theo số người thừa
                if (o != cur) { double over = focus - (BfAi.SPREAD_MIN + BfAi.SPREAD_HP * hpF); if (over > 0) sc -= over * BfAi.SPREAD_K; }
                if (sc > bs) { bs = sc; best = o; bestPeel = peel; }
            }
            return best;
        }

        /// <summary>
        /// Chưa thấy địch: giữ thôn giữa (mục tiêu trận) theo đội hình, mỗi người một chỗ quanh thôn, lệch về phía hậu doanh mình; phe mình đông
        /// hơn rõ ở thôn giữa thì đẩy lên hậu doanh địch (BfAdvance như cũ), không chạy trước tâm đội quá LEASH ô
        /// </summary>
        void BfHold(Actor a, AllyState s, bool mine, double dt)
        {
            int plan = BfHoldPlan(a, s.Slot, mine, out var to);
            // Chờ người sau tối đa BfAi.WAIT_MAX giây (chủ dự án báo bot đứng AFK 28/12/2026): quá thì đi tiếp tới chỗ của mình
            if (plan == HOLD_WAIT)
            {
                double w = (bfWait.TryGetValue(a.Id, out var w0) ? w0 : 0) + dt; bfWait[a.Id] = w;
                if (w > BfAi.WAIT_MAX) plan = BfHoldPlan(a, s.Slot, mine, out to, false);
            }
            else if (bfWait.Count > 0) bfWait.Remove(a.Id);
            if (plan == HOLD_WAIT) { if (a.State == "move") { a.State = "idle"; a.Path = new List<Pt>(); } return; }
            if (Dist(a.X, a.Y, to.X, to.Y) > 0.6) Chase(a, to.X, to.Y, 0.4, dt);
            else if (a.State == "move") { a.State = "idle"; a.Path = new List<Pt>(); }
        }

        const int HOLD_WAIT = 0, HOLD_GO = 1, HOLD_PUSH = 2;
        /// <summary>Số giây mỗi bot đã đứng chờ người sau (BfHold); quá BfAi.WAIT_MAX thì thôi chờ</summary>
        readonly Dictionary<double, double> bfWait = new Dictionary<double, double>();

        /// <summary>
        /// Đồng hồ yên ắng của mỗi phe trận Nhạn Môn Quan (chủ dự án báo bot hai phe đứng AFK giữa bản đồ 28/12/2026): không ai trong phe đang
        /// nhắm kẻ địch thì đếm lên, có người nhắm thì về 0; đủ BfAi.QUIET_PUSH giây thì phe đó đẩy lên (BfHoldPlan) dù chưa đông hơn rõ
        /// </summary>
        void BfQuietTick(double dt)
        {
            var b = Bf; if (b.Tmt != null || b.Qhc != null || b.Phase != "fight") { b.QuietMine = b.QuietFoe = 0; return; }
            bool em = false, ef = false;
            if (!Dead && Order != null) { var ot = MobAlive(Order.Target); em = ot != null && ot.Kind == "bf"; }
            if (!em) foreach (var a in Allies) if (a.Hp > 0 && BfAim(a) != 0) { em = true; break; }
            foreach (var a in bfFoes) if (a.Hp > 0 && BfAim(a) != 0) { ef = true; break; }
            b.QuietMine = em ? 0 : b.QuietMine + dt; b.QuietFoe = ef ? 0 : b.QuietFoe + dt;
        }

        /// <summary>
        /// Nhịp đi tuần (chủ dự án 28/12/2026: không bot nào đứng chết khi không có địch): mỗi BfAi.PATROL_T giây đổi một lần, cả đội cùng nhịp
        /// để hàng, vòng dịch chuyển cùng nhau mà không ai giẫm lên chỗ người bên cạnh; chỉ tính theo đồng hồ game nên không tốn RNG
        /// </summary>
        int BfPatrol(int slot) => (int)Math.Floor(C.Clock / BfAi.PATROL_T);
        /// <summary>Chỗ đi tuần quanh chỗ đứng to: lệch BfAi.PATROL_W ô theo một góc đổi mỗi nhịp đi tuần, mỗi slot một góc; ô lệch bị chặn thì giữ chỗ cũ</summary>
        Pt BfOrbit(Pt to, int slot)
        {
            if (to == null) return null;
            double th = BfPatrol(slot) * 2.1 + slot * 1.3;
            double x = to.X + JsMath.Cos(th) * BfAi.PATROL_W, y = to.Y + JsMath.Sin(th) * BfAi.PATROL_W;
            return Blocked(x, y) ? to : new Pt(x, y);
        }

        /// <summary>
        /// Thế trận ở tiền tuyến của một phe trận Nhạn Môn Quan (mine: phe người chơi), chỉ đọc: trả true khi phe đó đông hơn rõ thì đẩy lên hậu
        /// doanh phe kia (BfHoldPlan, kênh chiến trường dùng chung); cx, cy là tâm những người phe đó đã ra khỏi hậu doanh (chia trung bình khi từ
        /// hai người), n là số người đó
        /// </summary>
        bool BfFront(bool mine, out double cx, out double cy, out int n) => BfFront(mine, out cx, out cy, out n, out _);
        /// <summary>Như trên, front là số người phe đó đã tới hay qua thôn giữa</summary>
        bool BfFront(bool mine, out double cx, out double cy, out int n, out int front)
        {
            var mid = ChienTruong.MID; int ours = 0, theirs = 0; double sx = 0, sy = 0; int k = 0;
            var own = ChienTruong.CampOf(mine ? Bf.Side : Bf.Foe);
            double midD = Dist(mid.X, mid.Y, own.X, own.Y);
            // Đếm thế trận ở tiền tuyến: phe mình đã tới thôn giữa hay qua thôn (cách hậu doanh mình từ midD − HOLD_R ô), phe kia ở thôn giữa hay
            // đã sang nửa bên này; trước 27/12/2026 chỉ đếm trong HOLD_R ô quanh thôn nên vừa đẩy lên khỏi thôn là thôi đẩy, chạy qua chạy lại
            void count(Actor o, bool ourSide)
            {
                if (o.Hp <= 0 || (o == Player && Dead)) return;
                double d = Dist(o.X, o.Y, own.X, own.Y);
                if (ourSide ? d > midD - BfAi.HOLD_R && !BfSafe(o) : d < midD + BfAi.HOLD_R && !BfSafe(o)) { if (ourSide) ours++; else theirs++; }
                if (ourSide && !BfSafe(o)) { sx += o.X; sy += o.Y; k++; }
            }
            if (mine) { count(Player, true); foreach (var o in Allies) count(o, true); foreach (var o in bfFoes) count(o, false); }
            else { foreach (var o in bfFoes) count(o, true); count(Player, false); foreach (var o in Allies) count(o, false); }
            if (k > 1) { sx /= k; sy /= k; }
            cx = sx; cy = sy; n = k; front = ours;
            return ours >= BfAi.HOLD_MIN && ours >= theirs + BfAi.HOLD_PUSH;
        }

        /// <summary>Tâm những người phe kia (mine: phe người chơi tìm bot phe địch) còn sống, đứng ngoài hậu doanh; false khi không có ai. Chỉ đọc</summary>
        bool BfFoeCenter(bool mine, out double x, out double y)
        {
            double sx = 0, sy = 0; int k = 0;
            void add(Actor o) { if (o.Hp <= 0 || (o == Player && Dead) || BfSafe(o)) return; sx += o.X; sy += o.Y; k++; }
            if (mine) { foreach (var o in bfFoes) add(o); } else { add(Player); foreach (var o in Allies) add(o); }
            x = k > 0 ? sx / k : 0; y = k > 0 ? sy / k : 0; return k > 0;
        }

        /// <summary>Kế giữ thôn giữa của người a (chỗ thứ slot trên vòng quanh thôn): đứng chờ, đi tới chỗ to, hay đẩy lên hậu doanh địch; chỉ đọc</summary>
        int BfHoldPlan(Actor a, int slot, bool mine, out Pt to, bool leash = true)
        {
            to = null;
            // Thiên Môn Trận: mục tiêu là trận nhãn, Đại trận kỳ theo chỗ trong đội (Game.ThienMonTran.cs TmtGoal), không đẩy lên hậu doanh địch
            if (Bf.Tmt != null) { to = TmtGoal(a, mine, slot); return HOLD_GO; }
            // Lôi đài nhiều người: chưa thấy ai thì ra giữa đài
            if (Bf.Qhc != null) { double mc = Arena.RIM + Arena.DECK / 2; to = PathFind.NearestFree(Map, new Pt(mc, mc)) ?? new Pt(mc, mc); return Dist(a.X, a.Y, to.X, to.Y) < 4 ? HOLD_WAIT : HOLD_GO; }
            var mid = ChienTruong.MID;
            var own = ChienTruong.CampOf(mine ? Bf.Side : Bf.Foe); var foeCamp = ChienTruong.CampOf(mine ? Bf.Foe : Bf.Side);
            // Đẩy lên khi phe mình đông hơn rõ ở tiền tuyến. Phe đã yên ắng QUIET_PUSH giây mà ở thôn giữa trở lên có từ HOLD_MIN người thì đi tìm
            // địch (chủ dự án báo bot hai phe đứng AFK 28/12/2026): có người phe kia ngoài hậu doanh thì kéo tới chỗ đám đó đang đứng, không còn
            // ai ngoài hậu doanh thì đẩy lên sát hậu doanh như khi đông hơn. Mọi chỗ đứng đi tuần một vòng nhỏ (BfOrbit)
            bool push = BfFront(mine, out double cx, out double cy, out int n, out int front);
            bool quiet = !push && front >= BfAi.HOLD_MIN && (mine ? Bf.QuietMine : Bf.QuietFoe) >= BfAi.QUIET_PUSH;
            if (quiet && BfFoeCenter(mine, out double fx, out double fy))
            {
                if (leash && n > 1 && Dist(a.X, a.Y, fx, fy) < Dist(cx, cy, fx, fy) && Dist(a.X, a.Y, cx, cy) > BfAi.LEASH) return HOLD_WAIT;
                double sxv = fx - cx, syv = fy - cy, sl = Math.Max(1e-6, JsMath.Hypot(sxv, syv)); sxv /= sl; syv /= sl;
                int qs = slot < 0 ? 0 : slot;
                double qr = 2 + qs / BfAi.PUSH_COLS * BfAi.PUSH_GAP, qw = (qs % BfAi.PUSH_COLS - (BfAi.PUSH_COLS - 1) / 2.0) * BfAi.PUSH_GAP;
                to = BfOrbit(PathFind.NearestFree(Map, new Pt(fx - sxv * qr - syv * qw, fy - syv * qr + sxv * qw)) ?? new Pt(fx, fy), slot);
                return HOLD_PUSH;
            }
            push |= quiet;
            if (push)
            {
                // Giữ đội hình khi đẩy: cách tâm đội quá LEASH ô về phía hậu doanh địch thì đứng chờ
                if (leash && n > 1 && Dist(a.X, a.Y, foeCamp.X, foeCamp.Y) < Dist(cx, cy, foeCamp.X, foeCamp.Y) && Dist(a.X, a.Y, cx, cy) > BfAi.LEASH) return HOLD_WAIT;
                // Đẩy lên: dàn hàng ngang ngay ngoài dải sát hậu doanh địch (PEACE_R + CAMP_GAP + 1 ô), mỗi người một chỗ theo slot. Trước 27/12/2026
                // đẩy bằng BfAdvance: tới thôn giữa cách 3 ô thì không bao giờ tính là đã qua thôn, cả đội đứng kẹt ở mép thôn
                double ux = foeCamp.X - mid.X, uy = foeCamp.Y - mid.Y, ul = Math.Max(1e-6, JsMath.Hypot(ux, uy)); ux /= ul; uy /= ul;
                int ps0 = slot < 0 ? 0 : slot;
                double pr = ChienTruong.PEACE_R + BfAi.CAMP_GAP + 1 + ps0 / BfAi.PUSH_COLS * BfAi.PUSH_GAP, pw = (ps0 % BfAi.PUSH_COLS - (BfAi.PUSH_COLS - 1) / 2.0) * BfAi.PUSH_GAP;
                to = BfOrbit(PathFind.NearestFree(Map, new Pt(foeCamp.X - ux * pr - uy * pw, foeCamp.Y - uy * pr + ux * pw)) ?? new Pt(mid.X, mid.Y), slot);
                return HOLD_PUSH;
            }
            // Đi tới thôn giữa theo nhóm: chưa tới thôn mà đã đi trước tâm đội quá LEASH ô thì đứng chờ người sau, không tới thôn một mình
            if (leash && n > 1)
            {
                double da = Dist(a.X, a.Y, mid.X, mid.Y), dc = Dist(cx, cy, mid.X, mid.Y);
                if (da > BfAi.HOLD_R && da < dc - BfAi.LEASH) return HOLD_WAIT;
            }
            double bx = own.X - mid.X, by = own.Y - mid.Y, bl = Math.Max(1e-6, JsMath.Hypot(bx, by)); bx /= bl; by /= bl;
            // Chia nhóm theo mục tiêu (BfAi.ROLES): chặn đường sang hậu doanh địch, đánh vòng hai cánh; còn lại giữ thôn giữa. Người chơi (slot −1)
            // giữ thôn. Trục u từ tâm thôn sang hậu doanh địch, v vuông góc
            int role = slot < 0 ? BfAi.ROLE_HOLD : BfAi.ROLES[slot % BfAi.ROLES.Length];
            if (role != BfAi.ROLE_HOLD)
            {
                double vx = by, vy = -bx, f, w;
                if (role == BfAi.ROLE_BLOCK) { f = BfAi.BLOCK_D; w = (slot % 3 - 1) * BfAi.BLOCK_W; }
                else { f = BfAi.FLANK_F; w = (slot % 2 == 0 ? 1 : -1) * (BfAi.FLANK_W + slot / BfAi.ROLES.Length * 2); }
                var q = PathFind.NearestFree(Map, new Pt(mid.X - bx * f + vx * w, mid.Y - by * f + vy * w));
                if (q != null && Dist(q.X, q.Y, foeCamp.X, foeCamp.Y) > ChienTruong.PEACE_R + BfAi.CAMP_GAP + 2) { to = BfOrbit(q, slot); return HOLD_GO; }
            }
            // Chỗ đứng trên vòng quanh thôn giữa, phải nhìn thẳng được từ tâm thôn: thôn có nhà, tường; chỗ sau tường thì đường đi vòng rất xa,
            // nên thử lần lượt các góc kế tiếp, không có chỗ nào thì đứng ở tâm
            var c0 = PathFind.NearestFree(Map, new Pt(mid.X, mid.Y)) ?? new Pt(mid.X, mid.Y); to = c0;
            for (int j = 0; j < 8; j++)
            {
                double ang = (slot + j) * BfAi.HOLD_ANG + (mine ? 0 : Math.PI);
                double px = mid.X + bx * BfAi.HOLD_BACK + JsMath.Cos(ang) * BfAi.HOLD_RING, py = mid.Y + by * BfAi.HOLD_BACK + JsMath.Sin(ang) * BfAi.HOLD_RING;
                var p = PathFind.NearestFree(Map, new Pt(px, py));
                if (p != null && PathFind.ClearLine(Map, c0, p)) { to = p; break; }
            }
            to = BfOrbit(to, slot);
            return HOLD_GO;
        }

        /// <summary>
        /// Auto của người chơi ở chiến trường (Bot.ChienTruong.cs) hỏi lớp chiến thuật đội như bot phe ta, chỉ đọc: kẻ nên đánh (dồn người yếu,
        /// chia lửa, che đồng đội máu thấp; giữ mục tiêu đang đánh nếu vẫn hợp lệ) và chỗ nên đứng khi chưa thấy địch (null là đứng chờ người sau)
        /// </summary>
        public Actor BfTargetFor()
        {
            if (Bf == null || Dead || Bf.Phase != "fight") return null;
            var cur = Order != null ? MobAlive(Order.Target) : null;
            if (cur != null && (cur.Kind != "bf" || BfSafe(cur))) cur = null;
            return BfBest(Player, true, cur, out _);
        }

        /// <summary>Chỗ người chơi nên tới khi chưa thấy địch (xem BfTargetFor): quanh thôn giữa theo đội, đẩy lên thì tới ngoài vùng hòa bình địch</summary>
        public Pt BfHoldFor()
        {
            if (Bf == null || Dead || Bf.Phase != "fight") return null;
            int plan = BfHoldPlan(Player, -1, true, out var to);
            return plan == HOLD_WAIT ? null : to;
        }

        /// <summary>Giãn cách (BfAi.SEP_R): bot đang đứng yên mà có người cùng phe đứng sát thì bước ra xa người gần nhất, không đứng chồng lên nhau</summary>
        void BfSpace(Actor a, bool mine, double dt)
        {
            if (a.State != "idle" || a.Hp <= 0) return;
            Actor near = null; double nd = BfAi.SEP_R;
            void look(Actor o) { if (o == a || o.Hp <= 0) return; double d = Dist(a.X, a.Y, o.X, o.Y); if (d < nd) { nd = d; near = o; } }
            if (mine) { if (!Dead) look(Player); foreach (var o in Allies) look(o); } else foreach (var o in bfFoes) look(o);
            if (near == null) return;
            double dx = a.X - near.X, dy = a.Y - near.Y, l = JsMath.Hypot(dx, dy);
            if (l < 1e-6) { double an = a.Id * 2.39996; dx = JsMath.Cos(an); dy = JsMath.Sin(an); l = 1; }
            double r = BfAi.SEP_R - nd + 0.2, x = a.X + dx / l * r, y = a.Y + dy / l * r;
            if (!Blocked(x, y)) Step(a, x, y, dt);
        }

        /// <summary>Bỏ bộ não của mọi bot chiến trường (hết trận)</summary>
        void BfBrainClear()
        {
            foreach (var kv in bfBrain) { var a = Actor(kv.Key); if (a != null) PkDrop(a); else pkMinds.Remove(kv.Key); }
            bfBrain.Clear(); bfWait.Clear();
        }

        /// <summary>Bộ đo Tools/Sim đọc: bot chiến trường có bộ não chung không, nó đang nhắm ai</summary>
        public double BfAimOf(Actor a) => BfAim(a);
    }
}
