// Kế đánh theo nhánh của người chơi ảo đang PK (bộ não chung PkMind, docs/thiet-ke/pk-ai.md mục 3; dữ liệu ở Data/PkPlan.cs). Mỗi nhịp được
// chọn chiêu: đang theo chuỗi thì làm bước kế (đủ điều kiện, dùng được), bước có Land thì chờ khống chế dính mới đi tiếp (trượt thì bỏ chuỗi),
// bước chưa hồi xong thì chờ tối đa Wait giây; không có chuỗi thì mở chuỗi đầu tiên hợp đối thủ, hợp điều kiện. Không có bước nào làm được
// thì trả null để phần chấm điểm chiêu chung của bộ não lo (Game.Pk.Brain.cs PkPick).
using System;
using System.Globalization;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>
        /// Tầm đòn thường của đối thủ t (người chơi: chiêu không hồi chiêu xa nhất đã học; người chơi ảo: đòn thường của nhánh nó; đồng đội: đòn
        /// không hồi chiêu xa nhất trong bộ của nó)
        /// </summary>
        double PkReachOf(Actor t)
        {
            if (t == Player) return PlayerReach();
            var k = PkOf(t);
            if (k?.Char != null) { var b = Skills.Basic(k.Char.Sect, k.Char.Branch); return b == null ? 1.5 : Math.Min(6, Math.Max(1.5, b.Range)); }
            var kit = PkKitOf(t); if (kit == null) return 1.5;
            double r = 1.5; foreach (var sk in kit) if (!Tr(sk.Cd) && sk.Coef > 0 && sk.Kind != "passive") r = Math.Max(r, sk.Range);
            return Math.Min(r, 6);
        }

        /// <summary>Điều kiện của kế đánh (PkStep.If, PkChain.If): các mục cách bằng dấu phẩy, đều phải đúng</summary>
        bool PkIf(string cond, Actor m, PkMind k, PcState s, Actor t, double dist)
        {
            if (string.IsNullOrEmpty(cond)) return true;
            foreach (var raw in cond.Split(','))
            {
                var c = raw.Trim(); int i = c.IndexOf(':'); string key = i < 0 ? c : c.Substring(0, i);
                double v = i < 0 ? 0 : double.Parse(c.Substring(i + 1), CultureInfo.InvariantCulture);
                bool ok;
                switch (key)
                {
                    case "held": ok = HeldLeft(t) > 0.3; break;
                    case "free": ok = HeldLeft(t) <= 0; break;
                    case "near": ok = dist <= v; break;
                    case "far": ok = dist >= v; break;
                    case "melee": ok = PkReachOf(t) < 3.5; break;
                    case "ranged": ok = PkReachOf(t) >= 3.5; break;
                    case "low": ok = m.Hp < m.St.HpMax * v; break;
                    case "tlow": ok = t.Hp < t.St.HpMax * v; break;
                    case "thp": ok = t.Hp >= t.St.HpMax * v; break;
                    case "rush": ok = s.Run < -1; break;
                    case "casting": ok = t.State == "cast" && t.CastDur - t.StateT >= (v > 0 ? v : 0.8); break;
                    case "mp": ok = m.Mp >= m.St.MpMax * v; break;
                    // Đối thủ trong vùng khúc đàn sẵn sàng rộng nhất, cách mép vào trong ít nhất X ô (vùng khúc theo yếu quyết, không phải số cứng)
                    case "song": ok = dist <= PkSongReach(s) - v; break;
                    case "hidden": ok = Hidden(m); break;
                    case "noinv": ok = !m.Buffs.Exists(b => b.Inv == true); break;
                    default: ok = false; break;
                }
                if (!ok) return false;
            }
            return true;
        }

        /// <summary>
        /// Chiêu của bước (Id "a|b": chiêu đầu tiên có trong bộ mà usable cho dùng); null là chưa dùng được. Khúc đàn ngồi tấu chỉ lấy khi đối thủ
        /// đang trong vùng khúc (cách tâm dưới bán kính trừ SONG_IN), vì yếu quyết làm mỗi khúc rộng một khác
        /// </summary>
        static SkillDef PkStepSkill(PkStep st, PcState s, Func<SkillDef, bool> usable, double dist)
        {
            foreach (var id in st.Id.Split('|')) foreach (var sk in s.Kit) if (sk.Id == id && usable(sk) && (!sk.Sit || dist <= sk.Radius - PkPlans.SONG_IN)) return sk;
            return null;
        }

        /// <summary>Bán kính khúc đàn ngồi tấu rộng nhất đã hồi xong trong bộ (không có khúc nào hồi xong thì khúc rộng nhất); 0 là không có khúc</summary>
        static double PkSongReach(PcState s)
        {
            double r = 0, any = 0;
            foreach (var sk in s.Kit) { if (!sk.Sit) continue; any = Math.Max(any, sk.Radius); if (s.Cds[sk.Id] <= 0) r = Math.Max(r, sk.Radius); }
            return r > 0 ? r : any;
        }

        /// <summary>Giây hồi còn lại ngắn nhất của các chiêu của bước; vô cùng là không có trong bộ</summary>
        static double PkStepCd(PkStep st, PcState s)
        {
            double r = double.PositiveInfinity;
            foreach (var id in st.Id.Split('|')) foreach (var sk in s.Kit) if (sk.Id == id) r = Math.Min(r, Math.Max(0, s.Cds[sk.Id]));
            return r;
        }

        /// <summary>
        /// Chiêu theo kế đánh của nhánh; null là không có bước nào làm được lúc này. usable: chiêu dùng được ngay (hồi chiêu, nội lực, tụ khí do
        /// hoạt động xét). Trận của kế đánh (PkPlanDef.Toggle) bật trước khi mở chuỗi có Toggle, hay bật suốt nếu ToggleAlways
        /// </summary>
        SkillDef PkPlanPick(Actor m, PkMind k, PcState s, Actor t, double dist, Func<SkillDef, bool> usable)
        {
            var plan = k?.Plan; if (plan == null || t == null) return null;
            double now = C.Clock;
            var tg = PkToggleWant(m, k, s, false); if (tg != null) return tg;
            if (k.Chain != null && now - k.ChainAt > PkPlans.CHAIN_MAX) k.Chain = null;
            // Chờ khống chế của bước trước dính
            if (k.Chain != null && k.WaitLand != null)
            {
                string wl = k.WaitLand;
                if (t.Buffs.Exists(b => !b.Good && Ctrl(b) && b.Src == m.Id && b.Id.StartsWith(wl))) k.WaitLand = null;
                else if (now > k.LandBy) { k.Chain = null; k.WaitLand = null; }
                else return null;
            }
            for (int pass = 0; pass < 2; pass++)
            {
                if (k.Chain == null)
                {
                    if (pass > 0) return null;
                    bool melee = PkReachOf(t) < 3.5;
                    foreach (var ch in plan.Chains)
                    {
                        if (ch.Vs == "melee" && !melee || ch.Vs == "ranged" && melee) continue;
                        if (k.ChainSeen.TryGetValue(ch.Name, out var at) && now - at < ch.Every) continue;
                        if (!PkIf(ch.If, m, k, s, t, dist)) continue;
                        // Mở được: bước làm được đầu tiên (bỏ qua bước Opt chưa làm được) có chiêu dùng ngay
                        bool ok = false;
                        foreach (var st in ch.Steps) { if (PkStepSkill(st, s, usable, dist) != null && PkIf(st.If, m, k, s, t, dist)) { ok = true; break; } if (!st.Opt) break; }
                        if (!ok) continue;
                        k.Chain = ch; k.Step = 0; k.ChainAt = now; k.StepAt = now; k.Chains++; k.ChainSeen[ch.Name] = now; k.WaitLand = null;
                        if (ch.Toggle) { var tt = PkToggleWant(m, k, s, true); if (tt != null) return tt; }
                        break;
                    }
                    if (k.Chain == null) return null;
                }
                var steps = k.Chain.Steps;
                while (k.Step < steps.Length)
                {
                    var st = steps[k.Step]; bool cond = PkIf(st.If, m, k, s, t, dist); var sk = cond ? PkStepSkill(st, s, usable, dist) : null;
                    if (sk != null) return sk;
                    if (st.Opt || !cond) { k.Step++; continue; }
                    // Chưa hồi xong: chờ tối đa Wait giây (giữa lúc đó phần chấm điểm chung lấp chỗ trống)
                    double w = st.Wait >= 0 ? st.Wait : PkPlans.WAIT;
                    if (PkStepCd(st, s) <= w && now - k.StepAt < w + 1.5) return null;
                    k.Step = steps.Length;
                }
                k.ChainsDone++; k.Chain = null;
            }
            return null;
        }

        /// <summary>
        /// Người chơi ảo vừa ra đòn sk (gọi lúc bắt đầu ra đòn): là bước kế của chuỗi đang theo thì đi tiếp; bước có Land thì chờ khống chế dính
        /// tới hạn landBy; bước có Cut thì ghi cách dừng khúc đàn
        /// </summary>
        void PkPlanCast(PkMind k, SkillDef sk, double landBy)
        {
            if (k == null) return;
            k.SongCut = "end";
            var ch = k.Chain; if (ch == null || k.Step >= ch.Steps.Length) return;
            var st = ch.Steps[k.Step]; if (Array.IndexOf(st.Id.Split('|'), sk.Id) < 0) return;
            if (st.Land) { k.WaitLand = sk.Id; k.LandBy = landBy; }
            if (st.Cut != null) k.SongCut = st.Cut;
            k.Step++; k.StepAt = C.Clock;
        }
    }
}
