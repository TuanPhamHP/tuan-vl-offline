// Vai trò, lệnh chỉ huy, nhịp trận và bot ở xa của trận Nhạn Môn Quan (docs/thiet-ke/chien-truong-bot.md mục C1, C3, C5; chủ dự án chốt
// 28/12/2026). C1: mỗi bot một vai theo hồ sơ giang hồ (tiên phong, thủ, hỗ trợ, du kích, nhặt điểm), vai đổi chỗ đứng khi chưa thấy địch,
// cách chấm điểm mục tiêu và ngưỡng rút. C3: mỗi phe có lệnh chỉ huy tính từ thế trận thật (dồn đánh tướng, giữ tướng, dồn lên, rút, gom
// quân, chiếm pháo, cuối trận), lệnh thành tín hiệu cho cả phe trong một khoảng thời gian; bot dậy ở hậu doanh chờ đủ nhóm rồi mới ra; sau một
// đợt dồn là lúc lặng. Kênh chiến trường (Game.ChienTruong.Talk.cs) đọc lệnh này để chỉ huy hô. C5: bot cách người chơi xa thì không tính
// từng đòn mà ra kết quả theo xác suất từ lực đánh. Không tốn RNG trừ phần đánh giản lược (Rng của trận, như đòn thật).
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /* ---------------- C1: vai trò ---------------- */

        /// <summary>Vai của bot chiến trường (theo Actor.Id); không có là bot không có hồ sơ giang hồ (đi theo slot như cũ)</summary>
        readonly Dictionary<double, int> bfRole = new Dictionary<double, int>();
        /// <summary>Hồ sơ giang hồ của bot chiến trường (BfSpawn ghi)</summary>
        readonly Dictionary<double, GhDef> bfGh = new Dictionary<double, GhDef>();
        /// <summary>Vai của bot chiến trường (BfAi.R_*); −1 khi không có vai</summary>
        public int BfRoleOf(Actor a) => a != null && bfRole.TryGetValue(a.Id, out var r) ? r : -1;

        /// <summary>
        /// Chia vai cho một phe theo hồ sơ (chủ dự án chốt 5 vai, bỏ treo máy): nhánh hỗ trợ (Bots.SUPPORT) làm hỗ trợ tới đủ phần của vai đó, rồi
        /// tiên phong là người hiếu chiến nhất, du kích là người vừa hiếu chiến vừa hài hước, nhặt điểm là người chăm cày nhất, còn lại thủ. Số người
        /// mỗi vai theo BfAi.ROLE_SHARE; thứ tự cố định theo hồ sơ nên không tốn RNG
        /// </summary>
        void BfAssignRoles(List<Actor> side)
        {
            var left = new List<(Actor a, GhDef d)>();
            foreach (var a in side) if (bfGh.TryGetValue(a.Id, out var d) && BfPs(a) != null) left.Add((a, d));
            int n = left.Count; if (n == 0) return;
            int Quota(int r) => (int)Math.Round(n * BfAi.ROLE_SHARE[r]);
            void take(int role, int need, Func<GhDef, double> score, Func<GhDef, bool> ok = null)
            {
                var c = left.FindAll(x => ok == null || ok(x.d));
                c.Sort((x, y) => { int k = score(y.d).CompareTo(score(x.d)); return k != 0 ? k : string.CompareOrdinal(x.d.Id, y.d.Id); });
                for (int i = 0; i < c.Count && i < need; i++) { bfRole[c[i].a.Id] = role; left.Remove(c[i]); }
            }
            take(BfAi.R_SUPPORT, Quota(BfAi.R_SUPPORT), d => d.Grind, d => Bots.SUPPORT.Contains(d.Branch));
            take(BfAi.R_VANGUARD, Quota(BfAi.R_VANGUARD), d => d.War);
            take(BfAi.R_ROGUE, Quota(BfAi.R_ROGUE), d => d.War * 0.5 + d.Fun * 0.5);
            take(BfAi.R_FARM, Quota(BfAi.R_FARM), d => d.Grind);
            foreach (var x in left) bfRole[x.a.Id] = BfAi.R_GUARD;
        }

        /* ---------------- C3: lệnh chỉ huy, nhịp trận ---------------- */

        /// <summary>Lệnh đang có của một phe: loại (BfAi.O_*), từ lúc nào, tới lúc nào, mục tiêu (id), số thứ tự (kênh chiến trường đọc để hô)</summary>
        public sealed class BfCmd
        {
            public string Kind; public double At = -1e9, Until = -1e9, Target; public int Seq;
            public double Lull = -1e9, Rally = -1e9, Fall = -1e9, Guard = -1e9, GuardT, Obj = -1e9, ObjT;
            public readonly Dictionary<string, double> Last = new Dictionary<string, double>();
            public double LastAny = -1e9;
            public readonly List<double> Down = new List<double>();
        }
        /// <summary>Lệnh của phe (mine: phe người chơi)</summary>
        public BfCmd BfCmdOf(bool mine) => Bf == null ? null : mine ? Bf.CmdMine : Bf.CmdFoe;
        double bfCmdT;

        /// <summary>
        /// Mỗi giây giao chiến: chỉ huy mỗi phe xem thế trận và ra lệnh (theo thứ tự ưu tiên, mỗi loại cách nhau BfAi.O_CD giây, hai lệnh cách nhau
        /// BfAi.O_GAP giây trừ lệnh gấp): tướng phe kia ra thì dồn đánh tướng; tướng phe mình bị áp sát thì giữ tướng; phe mình gục nhiều thì rút
        /// và gom quân; đông hơn rõ thì dồn lên; bị đè sát hậu doanh thì gom quân; pháo giữa chưa phải của mình thì chiếm pháo; kẻ địch liên trảm
        /// thì dồn nó; ba phút cuối thua thì dồn hết, thắng thì giữ
        /// </summary>
        void BfCommandTick(double dt)
        {
            var b = Bf; if (b.Tmt != null || b.Qhc != null || b.Phase != "fight") return;
            bfCmdT += dt; if (bfCmdT < 1) return; bfCmdT = 0;
            BfCommandSide(true); BfCommandSide(false);
        }

        void BfCommandSide(bool mine)
        {
            var b = Bf; var c = mine ? b.CmdMine : b.CmdFoe; var e = mine ? b.CmdFoe : b.CmdMine;
            string side = mine ? b.Side : b.Foe, foe = mine ? b.Foe : b.Side; double now = b.T;
            c.Down.RemoveAll(t => t < now - BfAi.O_RECENT); e.Down.RemoveAll(t => t < now - BfAi.O_RECENT);
            bool Can(string kind, bool urgent) => (!c.Last.TryGetValue(kind, out var at) || now - at >= BfAi.O_CD) && (urgent || now - c.LastAny >= BfAi.O_GAP);
            void Give(string kind, double dur, double target = 0, bool urgent = false)
            {
                c.Kind = kind; c.At = now; c.Target = target; c.Seq++; c.Last[kind] = now; c.LastAny = now;
                if (dur > 0) c.Until = now + dur;
            }
            bool waving = now < c.Until;
            // Đợt dồn vừa hết: lúc lặng
            if (!waving && c.Until > c.At && c.Until > now - 1 && c.Lull < c.Until) c.Lull = c.Until + BfAi.LULL;
            double left = BattleLeft, diff = mine ? b.PubMine - b.PubTheirs : b.PubTheirs - b.PubMine;
            var eg = BfGeneralOf(foe); var og = BfGeneralOf(side);
            if (left <= BfAi.O_LATE && Can("cuoi", true))
            {
                if (diff < 0) Give("cuoi_thua", left + 5, 0, true);
                else if (diff > 0) { Give("cuoi_thang", 0, 0, true); c.Fall = now + left + 5; }
                else Give("cuoi_hoa", left + 5, 0, true);
                c.Last["cuoi"] = now + 1e6;
                return;
            }
            if (eg != null && BfCanKill(mine, eg) && Can("danh_tuong", true)) { Give("danh_tuong", BfAi.WAVE_T, eg.Id, true); return; }
            if (og != null && Can("giu_tuong", false) && BfFoeNear(mine, og.X, og.Y, BfAi.GUARD_R) >= 2) { Give("giu_tuong", 0, og.Id); c.Guard = now + BfAi.GUARD_T; c.GuardT = og.Id; return; }
            int dm = c.Down.Count, df = e.Down.Count;
            if (dm >= BfAi.O_RUT_N && dm > 2 * df && Can("rut", false)) { Give("rut", 0); c.Until = now; c.Fall = now + BfAi.FALL_T; c.Rally = now + BfAi.RALLY_T; return; }
            bool push = BfFront(mine, out _, out _, out _, out int front);
            bool quiet = !push && front >= BfAi.HOLD_MIN && (mine ? b.QuietMine : b.QuietFoe) >= BfAi.QUIET_PUSH && now >= c.Lull;
            if ((push || quiet) && !waving && Can("day", false)) { Give("day", BfAi.WAVE_T); return; }
            if (BfFront(!mine, out _, out _, out _) && Can("bi_de", false)) { Give("bi_de", 0); c.Rally = now + BfAi.RALLY_T; return; }
            var cs = BfCannonSide(0);
            if (cs != side && front >= BfAi.HOLD_MIN && !waving && Can("phao", false))
            {
                foreach (var n in bfNpcs) if (n.K.Type == ChienTruongMuc.CANNON && n.Slot == 0 && n.A.Hp > 0) { Give("phao", 0, n.A.Id); c.Obj = now + BfAi.OBJ_T; c.ObjT = n.A.Id; return; }
            }
            // Kẻ địch đang liên trảm từ mốc đầu: dồn nó
            double best = 0; int bn = 0;
            foreach (var kv in b.Series)
            {
                if (kv.Value < ChienTruongTalk.STREAKS[0] || kv.Value <= bn) continue;
                var a = Actor(kv.Key); if (a == null || a.Hp <= 0) continue;
                bool isFoe = mine ? a.Kind == "bf" : a.Kind == "ally" || a == Player; if (!isFoe) continue;
                best = kv.Key; bn = kv.Value;
            }
            if (bn > 0 && Can("don", false)) { Give("don", BfAi.FOCUS_T, best); return; }
        }

        /// <summary>
        /// Cả phe dồn vào t có kịp hạ không: tổng lực đánh mỗi giây (BfFarDps) của bot phe đó nhân BfAi.TTK_SHARE (phần người thật sự đánh được) mà
        /// cần quá BfAi.TTK_MAX giây thì chỉ huy không ra lệnh dồn (Nguyên soái 150 triệu máu, phòng 70%)
        /// </summary>
        bool BfCanKill(bool mine, Actor t)
        {
            double dps = 0;
            if (mine) { foreach (var o in Allies) if (o.Hp > 0 && BfPs(o) != null) dps += BfFarDps(o, t); }
            else foreach (var o in bfFoes) if (o.Hp > 0 && BfPs(o) != null) dps += BfFarDps(o, t);
            return dps > 0 && t.Hp / (dps * BfAi.TTK_SHARE) <= BfAi.TTK_MAX;
        }

        /// <summary>Số người phe kia (mine: phe người chơi đếm bot phe địch) còn sống, ngoài hậu doanh, trong bán kính r quanh (x, y)</summary>
        int BfFoeNear(bool mine, double x, double y, double r)
        {
            int n = 0; void cnt(Actor o) { if (o.Hp > 0 && !(o == Player && Dead) && !BfSafe(o) && Dist(o.X, o.Y, x, y) < r) n++; }
            if (mine) foreach (var o in bfFoes) cnt(o); else { cnt(Player); foreach (var o in Allies) cnt(o); }
            return n;
        }

        /// <summary>Mục tiêu lệnh đang có của phe a (dồn đánh tướng, dồn kẻ liên trảm, chiếm pháo); 0 khi không có</summary>
        double BfOrderTarget(bool mine)
        {
            var c = BfCmdOf(mine); if (c == null) return 0; double now = Bf.T;
            if (now < c.Until && c.Target != 0 && (c.Kind == "danh_tuong" || c.Kind == "don")) return c.Target;
            return 0;
        }

        /// <summary>
        /// Gom quân khi hồi sinh (C3): bot vừa dậy ở hậu doanh đứng chờ tới khi đủ BfAi.GATHER_N người cùng phe đã hồi đầy trong hậu doanh, hay chờ
        /// quá BfAi.GATHER_MAX giây (lệnh gom quân của chỉ huy kéo dài tới BfAi.GATHER_RALLY), rồi ra cùng lúc. Trả true khi còn đang chờ
        /// </summary>
        bool BfGather(Actor a, bool mine, double dt)
        {
            if (!bfGather.TryGetValue(a.Id, out var w)) return false;
            if (!BfSafe(a)) { bfGather.Remove(a.Id); return false; }
            w += dt; bfGather[a.Id] = w;
            var c = BfCmdOf(mine); double max = c != null && Bf.T < c.Rally ? BfAi.GATHER_RALLY : BfAi.GATHER_MAX;
            int ready = 0;
            void cnt(Actor o) { if (o.Hp > 0 && !(o == Player && Dead) && BfSafe(o) && o.Hp >= o.St.HpMax * ChienTruong.BACK_AT) ready++; }
            if (mine) { cnt(Player); foreach (var o in Allies) cnt(o); } else foreach (var o in bfFoes) cnt(o);
            if (ready >= BfAi.GATHER_N || w >= max) { bfGather.Remove(a.Id); return false; }
            if (a.State == "move") { a.State = "idle"; a.Path = new List<Pt>(); }
            return true;
        }
        /// <summary>Bot đang chờ gom quân ở hậu doanh và số giây đã chờ (BfBrainLife thêm khi hồi sinh)</summary>
        readonly Dictionary<double, double> bfGather = new Dictionary<double, double>();
        /// <summary>Bot này đang chờ gom quân ở hậu doanh (bộ đo, test đọc)</summary>
        public bool BfGathering(Actor a) => a != null && bfGather.ContainsKey(a.Id);

        /* ---------------- C5: bot ở xa tính giản lược ---------------- */

        /// <summary>Bật tính giản lược cho bot ở xa người chơi (bộ đo tắt để so)</summary>
        public bool BfFarOn = true;
        /// <summary>Vùng của bot theo khoảng cách tới người chơi: 0 gần (bộ não đủ), 1 tầm trung (nghĩ thưa), 2 xa (giản lược)</summary>
        int BfZone(Actor a)
        {
            if (!BfFarOn || Bf.Tmt != null || Bf.Qhc != null) return 0;
            var p = Player; double d = Dist(a.X, a.Y, p.X, p.Y);
            return d <= BfAi.NEAR_R ? 0 : d <= BfAi.FAR_R ? 1 : 2;
        }
        /// <summary>Giờ (đồng hồ trận) mỗi bot ở xa được tính đòn kế tiếp</summary>
        readonly Dictionary<double, double> bfFarAt = new Dictionary<double, double>();

        /// <summary>
        /// Một nhịp của bot ở xa (C5): không chạy bộ não đánh. Mỗi BfAi.FAR_STEP giây tìm kẻ địch gần nhất trong tầm thấy (người phe kia ngoài
        /// hậu doanh, NPC, pháo không cùng phe); xa hơn BfAi.FAR_ENGAGE ô thì đuổi tới, trong tầm thì đứng lại và gây sát thương bằng lực đánh mỗi
        /// giây (BfFarDps) nhân BfAi.FAR_STEP, gieo trong BfAi.FAR_ROLL; kẻ địch gục thì tính điểm, liên trảm như đòn thật (ApplyDamage). Trả true khi
        /// đang đuổi hay đánh (người gọi không giữ chỗ)
        /// </summary>
        bool BfFarFight(Actor a, bool mine, double dt)
        {
            double now = Bf.T; var k0 = PkOf(a);
            if (bfFarAt.TryGetValue(a.Id, out var at) && now < at)
            {
                // Giữa hai lượt tính: đang đuổi thì đi tiếp tới kẻ địch, đang đánh thì đứng
                if (!bfFarHold.Contains(a.Id)) return false;
                var tg = k0 != null && k0.Target != 0 ? Actor(k0.Target) : null;
                if (tg != null && tg.Hp > 0 && Dist(a.X, a.Y, tg.X, tg.Y) > BfAi.FAR_ENGAGE) Chase(a, tg.X, tg.Y, BfAi.FAR_ENGAGE * 0.8, dt);
                return true;
            }
            bfFarAt[a.Id] = now + BfAi.FAR_STEP;
            Actor best = null; double bd = ChienTruong.SEE;
            void look(Actor o)
            {
                if (o == null || o.Hp <= 0 || (o == Player && Dead) || (BfPerson(o) && BfSafe(o)) || Hidden(o)) return;
                double d = Dist(a.X, a.Y, o.X, o.Y); if (d < bd) { bd = d; best = o; }
            }
            if (mine) foreach (var o in bfFoes) look(o); else { look(Player); foreach (var o in Allies) look(o); }
            foreach (var n in bfNpcs) if (n.Side != (mine ? Bf.Side : Bf.Foe) && n.K.Type != ChienTruongMuc.TOWER) look(n.A);
            if (best == null) { bfFarHold.Remove(a.Id); return false; }
            bfFarHold.Add(a.Id);
            var k = k0; if (k != null) k.Target = best.Id;
            // Thấy mà chưa tới tầm đánh: đuổi tới
            if (bd > BfAi.FAR_ENGAGE) { Chase(a, best.X, best.Y, BfAi.FAR_ENGAGE * 0.8, dt); return true; }
            if (a.State == "move") { a.State = "idle"; a.Path = new List<Pt>(); }
            a.Dir = JsMath.Atan2(best.Y - a.Y, best.X - a.X);
            double dmg = Js.Round(BfFarDps(a, best) * BfAi.FAR_STEP * (BfAi.FAR_ROLL[0] + (BfAi.FAR_ROLL[1] - BfAi.FAR_ROLL[0]) * Rng.Next()));
            if (dmg > 0) { ApplyDamage(best, dmg, false, a.Id, false); BfFarHits++; }
            return true;
        }
        readonly HashSet<double> bfFarHold = new HashSet<double>();
        /// <summary>Số lượt đánh giản lược đã tính (bộ đo, test đọc)</summary>
        public int BfFarHits { get; private set; }

        /// <summary>
        /// Lực đánh mỗi giây ước tính của bot a lên mục tiêu t: lực tay giữa (ngoại công, nội công cao hơn) nhân hệ số đòn trung bình của bộ chiêu
        /// (BfKitCoef), trừ phòng thủ, tỉ lệ phòng của mục tiêu như công thức đòn thật (Game.Hit), nhân BfAi.FAR_DPS đòn mỗi giây và hệ số PvP khi
        /// đánh người. [Đ] chỉnh theo bộ đo để số mạng mỗi phút ở xa gần bằng ở gần
        /// </summary>
        double BfFarDps(Actor a, Actor t)
        {
            var s = a.St; double atk = Math.Max((s.PatkMin + s.PatkMax) / 2, (s.MatkMin + s.MatkMax) / 2);
            bool noi = (s.MatkMin + s.MatkMax) > (s.PatkMin + s.PatkMax);
            double def = noi ? t.St.Mdef : t.St.Pdef, dp = Math.Min(0.95, noi ? t.St.MdefP : t.St.PdefP);
            double d = Math.Max(1, (atk * BfKitCoef(a) - def * (1 - dp)) * (1 - dp));
            if (BfPerson(t)) d *= ChienTruong.PVP_DMG;
            return d * BfAi.FAR_DPS;
        }

        /// <summary>Hệ số đòn trung bình của bộ chiêu đánh của bot (nhịp, số lần trúng gộp lại như BfFoePick); không có bộ chiêu thì 1. Tính một lần mỗi bot</summary>
        double BfKitCoef(Actor a)
        {
            if (bfCoef.TryGetValue(a.Id, out var c)) return c;
            var kit = BfPs(a)?.Kit; double sum = 0; int n = 0;
            if (kit != null)
                foreach (var sk in kit)
                {
                    if (sk.Kind == "buff" || sk.Kind == "heal" || sk.Kind == "passive" || sk.Kind == "summon" || !(sk.Coef > 0)) continue;
                    double co = sk.Coef; if (sk.Beats != null) { double k = 0; foreach (var b in sk.Beats) k += b.K; co *= k; } if (Tr(sk.Ticks)) co *= sk.Ticks.Value;
                    sum += co; n++;
                }
            c = n > 0 ? sum / n : 1; bfCoef[a.Id] = c; return c;
        }
        readonly Dictionary<double, double> bfCoef = new Dictionary<double, double>();
    }
}
