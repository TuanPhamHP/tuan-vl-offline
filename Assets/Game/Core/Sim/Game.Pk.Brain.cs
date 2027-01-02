// Bộ não PK chung của người chơi ảo (docs/thiet-ke/pk-ai.md mục 1): quan sát đối thủ, chọn chiêu, ra đòn, giữ tầm, né và ra khỏi vùng, khinh
// công áp sát hay thoát, bơm máu, nội lực. Đối thủ là Actor bất kỳ (người chơi, đồng đội của người chơi, người chơi ảo khác), mỗi người chơi
// ảo giữ trạng thái riêng trong PkMind (thân trong PkBody, tay nghề trong ArenaSkill), nên nhiều người chơi ảo đánh cùng lúc được. Lớp hoạt
// động (lôi đài Game.Duel.Brain.cs, đồ sát Game.GiangHo.DoSat.cs, chiến trường) lo mục tiêu, luật trận, câu nói và gọi PkAlways, PkFight mỗi
// nhịp. Tách từ bộ não đấu thủ lôi đài ngày 26/12/2026 (vòng B): cùng luật, cùng số, cùng thứ tự gieo ngẫu nhiên, nên lôi đài không đổi.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Giây đã chờ né một mối nguy mà chưa né được (quá THREAT_WAIT thì thôi chờ, đánh tiếp: đối thủ ra đòn liên tục không làm người chơi ảo đứng im)</summary>
        const double THREAT_WAIT = 0.5;

        /// <summary>
        /// Đặt lại bộ não lúc vào trận: thân, tay nghề, RNG quyết định, câu nói, quan sát đối thủ t. arena: lớp lôi đài (vùng nguy là vùng của
        /// người chơi, ghi nhật ký mỗi lần tung chiêu)
        /// </summary>
        void PkBrainReset(PkMind k, PkBody body, ArenaSkill ai, Rng dec, bool arena, Actor t, Action<string, string, bool> say, bool ally = false)
        {
            k.Body = body; k.Ai = ai; k.Dec = dec; k.Arena = arena; k.Ally = ally; k.Say = say; k.Target = t?.Id ?? 0;
            k.Seen.Clear(); k.SeenKey = t == Player ? pend : null; k.SeenN = t != null && t != Player ? AllyCastN(t, out _) : 0;
            k.Still = 0; k.Tx = t?.X ?? 0; k.Ty = t?.Y ?? 0;
            k.FreeAt = -99; k.WasHeld = false; k.Ctrl = null; k.ComboUntil = -1; k.MoveTo = null; k.StrafeAt = 0;
            k.Dodged = null; k.DodgeAt = -1; k.RunT = 0; k.ResetUntil = 0; k.ThreatT = 0;
        }

        void PkSay(PkMind k, string sit, string skill = null, bool force = false) => k.Say?.Invoke(sit, skill, force);

        /// <summary>Đánh xa: đòn thường tầm quá 3 ô, hay nhánh ghi vai đánh xa mà bộ có chiêu tầm từ 5 ô</summary>
        bool PkRangedKit(Actor m, PkMind k, PcState s)
        {
            var b = PcBasic(s); if (b != null && b.Range > 3) return true;
            var role = (k.Char != null ? Skills.Branch(k.Char.Sect, k.Char.Branch)?.Role : null) ?? "";
            if (!role.Contains("xa")) return false;
            // Chiêu đánh xa phải dùng được với nội lực tối đa
            foreach (var sk in s.Kit) if (sk.Coef > 0 && sk.Kind != "dash" && sk.Range >= 5 && FoeMp(m, sk) <= Math.Max(1, m.St.MpMax)) return true;
            return false;
        }

        /// <summary>Nội lực một lần tung của người chơi ảo, như MpCost của người chơi (phần trăm nội lực tối đa, giảm tiêu hao)</summary>
        double FoeMp(Actor m, SkillDef sd) => ((sd.Gather ? Skills.QiMp((PkOf(m)?.Qi ?? 0) + 1) : sd.Mp) + (sd.MpP ?? 0) * m.St.MpMax) * (1 - Math.Max(-1, Math.Min(0.6, m.St.ManaCost + Mod(m, ModK.ManaCost))));

        /// <summary>Giây còn lại của khống chế trên người a (lớn nhất các hiệu ứng choáng, trói, chậm); 0 là không dính</summary>
        static double HeldLeft(Actor a) { double t = 0; foreach (var b in a.Buffs) if (!b.Good && Ctrl(b)) t = Math.Max(t, b.T ?? 0); return t; }

        /// <summary>
        /// Hộ thân để dành cho lúc nguy: tăng sức phòng thủ (khiên, giảm sát thương, tăng phòng, vô địch) ngắn so với hồi chiêu (dưới 30%
        /// hồi chiêu, kiểu bùa cứu mạng). Tăng sức phòng thủ dài như Vô Ngã Tâm Pháp thì giữ không đứt như người chơi giỏi vẫn làm
        /// </summary>
        static bool DuelGuard(SkillDef sd)
        {
            var b = sd.Buff; if (b == null) return false;
            // tăng tỉ lệ phòng (state_*_parmor_poi_add: Vô Trần Thần Công, từ 29/12/2026 vào Buff.PdefR, MdefR thay DefP) cũng là phòng thủ
            bool def = Tr(b.Shield) || Tr(b.Dr) || Tr(b.DefP) || Tr(b.PShield) || Tr(b.HalfDmg) || b.Block == true || Tr(b.Pdef) || Tr(b.Mdef) || b.Inv == true
                || b.PdefR > 0 || b.MdefR > 0;
            return def && sd.Cd > 0 && b.Dur < sd.Cd * 0.3;
        }

        /* ---------------- Đối thủ là Actor bất kỳ: bộ chiêu, chiêu đang niệm, tầm ---------------- */

        /// <summary>Bộ chiêu đối thủ t đang có (người chơi: chiêu đã học của nhánh; người chơi ảo, đồng đội: bộ của nó); null là không biết</summary>
        List<SkillDef> PkKitOf(Actor t)
        {
            if (t == Player) { var l = new List<SkillDef>(); foreach (var s in MySkills) if (C.Skills[s.Id] > 0) l.Add(s); return l; }
            if (pcs.TryGetValue(t.Id, out var ps)) return ps.Kit;
            if (ally.TryGetValue(t.Id, out var al)) return al.Kit;
            return null;
        }

        /// <summary>Chiêu đối thủ t đang niệm, chưa phát (người chơi: lượt pend; người chơi ảo, đồng đội: chiêu đang chờ phát); null là không niệm</summary>
        SkillDef PkCastOf(Actor t)
        {
            if (t.State != "cast") return null;
            if (t == Player) return pend != null && !pend.Fired ? pend.Sd : null;
            if (pcs.TryGetValue(t.Id, out var ps)) return ps.Pend;
            if (ally.TryGetValue(t.Id, out var al)) return al.Pend;
            return null;
        }

        /// <summary>Đối thủ còn giữ chiêu lớn sẵn sàng (theo quan sát: chiêu lớn chưa thấy tung, hay đã hồi xong); không biết bộ chiêu thì coi là không</summary>
        bool PkFoeBigReady(PkMind k, Actor t)
        {
            var kit = PkKitOf(t); if (kit == null) return false;
            foreach (var s in kit)
            {
                if (s.Kind == "passive" || !(s.Cd >= ArenaAi.BIG_CD) || s.Coef <= 0) continue;
                if (!k.Seen.TryGetValue(s.Id, out var at) || C.Clock >= at + s.Cd * (1 - t.St.Cdr)) return true;
            }
            return false;
        }

        /// <summary>
        /// Vùng z là của phía đối thủ (vùng nguy cho người chơi ảo): lôi đài là vùng người chơi tung; người chơi ảo phe người chơi (đồng đội ở
        /// chiến trường) sợ vùng của bot phe địch; còn lại là vùng phe người chơi (không phải của người chơi ảo giang hồ khác)
        /// </summary>
        bool PkFoeZone(PkMind k, Zone z) => k.Arena ? z.Owner == Player.Id : k.Ally ? !z.Friendly && !z.Trap && IsBfFoe(z.Owner) : z.Friendly && PcOf(z.Owner) == null;
        /// <summary>id là bot phe địch của trận chiến trường đang đánh</summary>
        bool IsBfFoe(double id) { if (Bf == null) return false; foreach (var o in bfFoes) if (o.Id == id) return true; return false; }

        /* ---------------- Việc mỗi nhịp không tốn lượt (lớp hoạt động gọi, kể cả lúc người chơi ảo bị choáng) ---------------- */

        /// <summary>
        /// Hồi chiêu, nội lực, máu hồi dần, thể lực khinh công, cú khinh công đang bay, quan sát đối thủ t, bơm máu và nội lực, câu nói. Chạy cả
        /// lúc bị choáng (người chơi cũng hồi chiêu và uống được thuốc khi choáng)
        /// </summary>
        void PkAlways(Actor m, PkMind k, PcState s, Actor t, double dt)
        {
            var d = k.Body; var ai = k.Ai;
            CdTick(s.Cds, CastHold(m), dt);
            s.Think -= dt; d.FoePotCd -= dt; d.FoeMpCd -= dt; d.LeapCd -= dt; if (k.ChainT > 0) k.ChainT -= dt;
            d.Stamina = Math.Min(ArenaAi.STAMINA, d.Stamina + Jx2Combat.STAMINA_REGEN_FIGHT * dt);
            // Hồi máu, nội lực như người chơi (hồi gốc cộng phần trăm của bùa hồi mỗi giây; phần nội lực của bùa nhân MpIn như TickPlayer)
            m.Hp = Math.Min(m.St.HpMax, m.Hp + (m.St.HpRegen + m.St.HpMax * Mod(m, ModK.HpRegenP)) * dt);
            m.Mp = Math.Min(m.St.MpMax, m.Mp + (m.St.MpRegen + m.St.MpMax * MpIn(m, Mod(m, ModK.MpRegenP))) * dt);
            if (d.Leap != null) PkLeapStep(m, k, dt);
            if (t == null) return;
            // Quan sát đối thủ: chiêu vừa tung, đứng yên, đang chạy xa
            if (t == Player)
            {
                if (pend != null && !ReferenceEquals(pend, k.SeenKey)) { k.SeenKey = pend; if (pend.Sd != null && pend.Sd.Cd > 0) k.Seen[pend.Sd.Id] = C.Clock; }
                if (pend == null) k.SeenKey = null;
            }
            else
            {
                int n = AllyCastN(t, out var cid);
                if (n != k.SeenN) { k.SeenN = n; var cs = cid != null ? Skills.SKILL[cid] : null; if (cs != null && cs.Cd > 0) k.Seen[cid] = C.Clock; }
            }
            if (Math.Abs(t.X - k.Tx) < 0.01 && Math.Abs(t.Y - k.Ty) < 0.01 && t.State != "move" && t.State != "leap") k.Still += dt; else k.Still = 0;
            k.Tx = t.X; k.Ty = t.Y;
            double dist = Dist(m.X, m.Y, t.X, t.Y);
            if (s.PrevD > 0) s.Run = s.Run * 0.7 + (dist - s.PrevD) / dt * 0.3;
            s.PrevD = dist;
            k.RunT = s.Run > 2 && dist > 5 ? k.RunT + dt : 0;
            bool held = m.Buffs.Exists(b => !b.Good && (b.Stun == true || b.Root == true));
            if (k.WasHeld && !held) k.FreeAt = C.Clock;
            k.WasHeld = held;
            // Khống chế vừa tung có dính không: dính thì mở (hay nối dài) chuỗi combo
            if (k.Ctrl != null)
            {
                var ctl = k.Ctrl; bool hit = t.Buffs.Exists(b => b.Id == ctl.Id && !b.Good && Ctrl(b));
                if (hit)
                {
                    bool open = k.ComboUntil < C.Clock;
                    k.ComboUntil = C.Clock + HeldLeft(t) + ArenaAi.COMBO_GRACE;
                    if (open) { k.Combos++; PkSay(k, "combo", ctl.Name); }
                    k.Ctrl = null;
                }
                else if (C.Clock > k.CtrlBy) k.Ctrl = null;
            }
            if (k.ComboUntil >= 0 && C.Clock <= k.ComboUntil && HeldLeft(t) > 0) k.ComboUntil = Math.Max(k.ComboUntil, C.Clock + HeldLeft(t) + ArenaAi.COMBO_GRACE);
            // Né được thật (không mất máu sau 1 giây) thì cà khịa
            if (k.DodgeAt >= 0 && C.Clock >= k.DodgeAt) { if (m.Hp >= k.DodgeHp - 1e-6 && k.Dodged != null) PkSay(k, "ne", k.Dodged); k.DodgeAt = -1; k.Dodged = null; }
            // Người chơi uống bình (lôi đài đếm bình người chơi)
            if (k.Arena && Duel != null && Duel.Pots > k.SeenPots) { k.SeenPots = Duel.Pots; PkSay(k, "binh_ng"); }
            if (k.RunT > 1.5) PkSay(k, "chay");
            double hpF = m.Hp / m.St.HpMax, hpP = t.Hp / Math.Max(1, t.St.HpMax);
            if (hpF < 0.25) PkSay(k, "sap_thua");
            if (hpP < 0.25 && t.Hp > 0) PkSay(k, "sap_thang");
            if (k.Arena && Duel != null && Duel.T < 15 && hpF > hpP + 0.1) PkSay(k, "het_gio");
            PkPots(m, k, t, dist);
        }

        /// <summary>
        /// Bơm máu như người chơi: cùng cấp bình người chơi mang, cùng số bình tối đa mỗi trận, hồi dần theo bộ PK và giãn cách khi PK như
        /// UsePot (Game.Pots.cs); không uống đè lúc hiệu ứng cũ còn chạy. Uống khi máu dưới ngưỡng của tay nghề; dưới ngưỡng cao hơn khi vừa thoát khống chế, đang dính khống
        /// chế, hay đối thủ giữ chiêu lớn sẵn sàng ở gần. Bình cuối để dành tới khi máu thấp hơn. Nội lực dưới MP_POT_AT thì uống bình nội lực
        /// </summary>
        void PkPots(Actor m, PkMind k, Actor t, double dist)
        {
            var d = k.Body; var ai = k.Ai;
            if (d.FoePotT >= 0 && d.FoePots < d.PotMax && d.FoePotCd <= 0)
            {
                double hp = m.Hp / m.St.HpMax;
                bool danger = C.Clock - k.FreeAt < 1.2 || HeldLeft(m) > 0 || (ai.Read && dist < 7 && PkFoeBigReady(k, t));
                double at = danger ? ai.PotHi : ai.PotAt; if (d.FoePots == d.PotMax - 1) at -= 0.1;
                if (hp < at) { PkDrink(m, k, "hp", d.FoePotT); d.FoePots++; PkSay(k, "binh_toi"); }
            }
            if (d.FoeMpT >= 0 && d.FoeMpCd <= 0 && m.St.MpMax > 0 && m.Mp < m.St.MpMax * ArenaAi.MP_POT_AT) PkDrink(m, k, "mp", d.FoeMpT);
        }

        /// <summary>
        /// Người chơi ảo uống một bình dòng k cấp t + 1 như UsePot của người chơi (không trừ bình trong túi người chơi): mọi trận của bộ não
        /// PK (lôi đài, đồ sát, chiến trường) là PK nên dùng bộ PK; giây chờ tới lần uống sau là giãn cách hay hết hiệu ứng, cái nào dài hơn
        /// </summary>
        void PkDrink(Actor m, PkMind km, string k, int t)
        {
            var d = km.Body; var pd = Economy.Pot(k, t); if (pd == null) return;
            double dur = DrinkOn(m, pd, k, true, Economy.MpPotK(km.Branch)), wait = Math.Max(pd.Cd, dur);
            if (k == "hp") { d.FoePotCd = wait; if (km.Arena) Log(m.Name + " uống " + pd.Name + ".", "bad"); }
            else d.FoeMpCd = wait;
        }

        /* ---------------- Khinh công (đúng số Skills.QG_* của người chơi) ---------------- */

        /// <summary>Khinh công được không: như CanLeap của người chơi (giãn cách, thể lực, choáng, trói, phong khinh công, đang ra đòn)</summary>
        bool PkCanLeap(Actor m, PkMind k)
        {
            var d = k.Body; if (d.Leap != null || d.LeapCd > 0 || m.State == "cast" || d.Stamina < Jx2Combat.QG_STAMINA) return false;
            foreach (var b in m.Buffs) if (b.Stun == true || b.Root == true || b.NoQg == true) return false;
            return true;
        }

        /// <summary>Nhảy tới (x, y) như LeapNow của người chơi: tối đa QG_RANGE ô, dừng trước ô chặn; true là đã nhảy</summary>
        bool PkLeapTo(Actor m, PkMind k, PcState s, double x, double y)
        {
            if (!PkCanLeap(m, k)) return false;
            var d = k.Body; double dx = x - m.X, dy = y - m.Y, dd = JsMath.Hypot(dx, dy);
            if (!(dd > 0.05)) return false;
            dx /= dd; dy /= dd; dd = Math.Min(dd, Skills.QG_RANGE);
            double go = 0; int n = (int)Math.Ceiling(dd / LEAP_STEP - 1e-9); bool wall = false;
            for (int i = 1; i <= n; i++) { double st = Math.Min(dd, i * LEAP_STEP); if (Blocked(m.X + dx * st, m.Y + dy * st)) { wall = true; break; } go = st; }
            if (go < 1.5) return false;
            double move = Skills.QG_RISE + go / Skills.QG_SPEED;
            d.Leap = new LeapRun
            {
                X0 = m.X, Y0 = m.Y, X1 = m.X + dx * go, Y1 = m.Y + dy * go, Move = move,
                Land = wall ? move : Math.Max(Skills.QG_RISE, move - Skills.QG_SLIDE),
                Dur = move + (wall ? Skills.QG_STIFF_WALL : go < Skills.QG_SHORT ? Skills.QG_STIFF_SHORT : Skills.QG_STIFF),
            };
            m.Path = new List<Pt>(); m.Dir = JsMath.Atan2(dy, dx); m.State = "leap"; m.StateT = 0;
            s.SideTo = null; s.DodgeTo = null; k.MoveTo = null;
            d.Stamina -= Jx2Combat.QG_STAMINA; d.Leaps++;
            return true;
        }

        /// <summary>Một nhịp khinh công: đứng QG_RISE giây, bay đều tới mốc Move, cứng người tới mốc Dur; dính khống chế vẫn bay hết cú</summary>
        void PkLeapStep(Actor m, PkMind k, double dt)
        {
            var d = k.Body; var l = d.Leap;
            l.T += dt; m.State = "leap";
            double f = l.Move > Skills.QG_RISE ? Math.Max(0, Math.Min(1, (l.T - Skills.QG_RISE) / (l.Move - Skills.QG_RISE))) : 1;
            m.X = l.X0 + (l.X1 - l.X0) * f; m.Y = l.Y0 + (l.Y1 - l.Y0) * f;
            if (l.T < l.Dur - 1e-9) return;
            d.Leap = null; m.State = "idle"; m.StateT = 0; d.LeapCd = Skills.QG_CD;
        }

        /// <summary>Cú khinh công đang bay của người chơi ảo a (renderer phát bật nhảy, bay, đáp đất); null là không nhảy</summary>
        public LeapRun PkLeapOf(Actor a) => PkOf(a)?.Body?.Leap ?? (a != null && pcs.TryGetValue(a.Id, out var ps) ? ps.Leap : null);

        /* ---------------- Vùng chiêu của phía đối thủ ---------------- */

        /// <summary>Điểm đáp có nằm trong vùng chiêu đang chạy của phía đối thủ không (đừng nhảy vào giữa vùng)</summary>
        bool PkInFoeZone(PkMind k, double x, double y)
        {
            foreach (var z in Zones) if (PkFoeZone(k, z) && z.T < z.Dur && !z.Follow.HasValue && Dist(x, y, z.X, z.Y) < z.R + 0.4) return true;
            return false;
        }

        /// <summary>Vùng có khống chế (choáng, trói, chậm, ngủ) đáng sợ hơn vùng chỉ có sát thương</summary>
        static bool ZoneScary(Zone z) => z.Skill != null && (Ctrl(z.Skill.Debuff) || z.Skill.Debuff2 != null);

        /// <summary>Vùng chiêu gây sát thương của phía đối thủ đang phủ chỗ (x, y) và còn chạy quá 0,8 giây; null là không có</summary>
        Zone PkHurtZoneAt(PkMind k, double x, double y, double pad = 0)
        {
            foreach (var z in Zones)
                if (PkFoeZone(k, z) && z.T >= -0.3 && z.Dur - z.T > 0.8 && !z.Follow.HasValue && !z.Wall && !z.Trap && z.Coef > 0 && Dist(x, y, z.X, z.Y) < z.R + pad) return z;
            return null;
        }

        /// <summary>Đường thẳng tới đối thủ t đi xuyên vùng chiêu gây sát thương của phía đối thủ (cận chiến đừng lao vào giữa vùng)</summary>
        bool PkPathThroughZone(Actor m, PkMind k, Actor t, bool ranged = true)
        {
            foreach (var z in Zones)
            {
                if (!PkFoeZone(k, z) || z.T < -0.3 || z.Dur - z.T <= 0.8 || z.Follow.HasValue || z.Wall || (z.Coef <= 0 && !z.Trap)) continue;
                // Cận chiến đi xuyên vùng sát thương thường (như PkLeaveZone), chỉ tránh vùng có khống chế và bẫy
                if (!ranged && !z.Trap && !ZoneScary(z)) continue;
                double dx = t.X - m.X, dy = t.Y - m.Y, l2 = dx * dx + dy * dy; if (l2 < 1e-6) continue;
                double u = Math.Max(0, Math.Min(1, ((z.X - m.X) * dx + (z.Y - m.Y) * dy) / l2));
                if (Dist(m.X + dx * u, m.Y + dy * u, z.X, z.Y) < z.R + 0.3) return true;
            }
            return false;
        }

        /// <summary>
        /// Đang đứng trong vùng chiêu gây sát thương của phía đối thủ (vùng còn chạy lâu): ra khỏi vùng theo hướng ra xa tâm, xa quá thì khinh
        /// công; người giỏi không đứng chịu từng nhịp vùng. true là đã đặt đường ra
        /// </summary>
        bool PkLeaveZone(Actor m, PkMind k, PcState s, double dt, bool ranged)
        {
            var z = PkHurtZoneAt(k, m.X, m.Y, m.R); if (z == null || HasRoot(m)) return false;
            // Vòng 4 (bộ não chung): cận chiến giỏi đứng trong vùng sát thương thường mà đánh tiếp (ra vào vùng mãi là mất hết lượt đánh, đo được
            // Võ Đang Tục Gia đi qua lại 14 giây không ra đòn); chỉ ra khi vùng có khống chế hay máu đã dưới nửa
            if (!ranged && !ZoneScary(z) && m.Hp > m.St.HpMax * 0.5) return false;
            // Ngoài lôi đài (bot giang hồ, chiến trường) phản xạ như bước né của bot giang hồ (PcDodge, GiangHo.PK_REACT, PK_DODGE_P): thấy vùng
            // mới thì gieo một lần ra hay chịu trận theo tay nghề, phản xạ xong mới ra. Lôi đài giữ như vòng 4
            if (!k.Arena)
            {
                double kn = PcKnack(s);
                if (!ReferenceEquals(k.ZoneSeen, z)) { k.ZoneSeen = z; k.ZoneAt = C.Clock; k.ZoneStay = k.Dec.Next() >= GiangHo.PK_DODGE_P * kn; }
                if (k.ZoneStay || C.Clock - k.ZoneAt < GiangHo.PK_REACT + (1 - kn) * GiangHo.PK_REACT_K) return false;
            }
            double dd = Dist(m.X, m.Y, z.X, z.Y), ux = dd > 0.05 ? (m.X - z.X) / dd : JsMath.Cos(m.Dir + Math.PI), uy = dd > 0.05 ? (m.Y - z.Y) / dd : JsMath.Sin(m.Dir + Math.PI);
            foreach (double turn in DODGE_TURNS)
            {
                double c = JsMath.Cos(turn), sn = JsMath.Sin(turn), vx = ux * c - uy * sn, vy = ux * sn + uy * c, go = z.R + m.R + 0.6 - dd * Math.Cos(turn);
                var to = PathFind.NearestFree(Map, new Pt(z.X + vx * (z.R + m.R + 0.6), z.Y + vy * (z.R + m.R + 0.6)));
                if (to == null || PkHurtZoneAt(k, to.X, to.Y) != null) continue;
                if (go > 2.5 && k.Dec.Next() < k.Ai.Leap && PkLeapTo(m, k, s, to.X, to.Y)) return true;
                if (!ClearLine(m.X, m.Y, to.X, to.Y)) continue;
                k.MoveTo = to; k.MoveT = 1.6; Step(m, to.X, to.Y, dt); return true;
            }
            return false;
        }

        /// <summary>Hướng thoát xa đối thủ t: thử lệch quanh hướng ngược đối thủ, lấy chỗ đi xa được nhất, tránh vùng chiêu</summary>
        Pt PkAway(Actor m, PkMind k, Actor t, double reach)
        {
            double a0 = JsMath.Atan2(m.Y - t.Y, m.X - t.X); Pt best = null; double bs = -1;
            foreach (double turn in new[] { 0.0, 0.5, -0.5, 1.0, -1.0, 1.5, -1.5 })
            {
                double a = a0 + turn + k.Dec.Range(-0.15, 0.15);
                var to = PathFind.NearestFree(Map, new Pt(m.X + JsMath.Cos(a) * reach, m.Y + JsMath.Sin(a) * reach));
                if (to == null || PkInFoeZone(k, to.X, to.Y)) continue;
                double sc = Dist(to.X, to.Y, t.X, t.Y) - Math.Abs(turn) * 0.8;
                if (sc > bs) { bs = sc; best = to; }
            }
            return best;
        }

        /* ---------------- Chọn chiêu ---------------- */

        /// <summary>
        /// Chọn chiêu như người PK giỏi (docs/thiet-ke/loi-dai-ai.md mục 2.2): buff giữ lâu khi thiếu, hộ thân khi nguy, hồi máu khi máu thấp;
        /// chiêu đánh chấm điểm theo sát thương, tầm, mở combo bằng khống chế khi còn chiêu nối, dồn chiêu lớn khi khống chế đã dính và còn
        /// đủ lâu, để dành chiêu lớn khi chưa khống chế, chen chiêu nhanh khi đối thủ vận chiêu dài, chiêu nhắm đất khi đối thủ đứng yên, dồn
        /// lúc chiêu lớn của đối thủ còn hồi, áp sát khi cần. Đòn thường so với chiêu tốt nhất. Trả null khi chưa có gì dùng được
        /// </summary>
        SkillDef PkPick(Actor m, PkMind km, PcState s, Actor p, double dist, bool ranged)
        {
            var ai = km.Ai; bool clear = ClearLine(m.X, m.Y, p.X, p.Y, 0.05), rooted = HasRoot(m), flee = s.Run > GiangHo.PK_FLEE_V;
            double heldLeft = HeldLeft(p), hp = m.Hp / m.St.HpMax;
            bool combo = km.ComboUntil >= C.Clock, still = km.Still > ArenaAi.STILL;
            // Võ Tông: chuỗi tụ khí như auto của người chơi (Game.Pk.Kit.cs)
            var qp = PkQiPick(m, km, s, p, dist); if (qp != null) return qp;
            var basic = PcBasic(s); double topRate = basic != null ? DuelRate(m, basic, still) : 0, far = basic != null ? PvpReach(basic, p) : 0;
            bool dmgReady = false, openerReady = false;
            var pc = PkCastOf(p);
            foreach (var sk in s.Kit)
            {
                if (!Tr(sk.Cd) || s.Cds[sk.Id] > 0 || m.Mp < FoeMp(m, sk) || sk.Gather || sk.Trap || sk.Kind == "summon" || sk.Toggle || sk.Sit || !PkQiOk(km, sk) || sk.NeedPet && km.Pets.Count == 0) continue;
                if (sk.Kind == "buff")
                {
                    if (sk.Buff == null || m.Buffs.Exists(b => b.Id == sk.Id)) continue;
                    // Hộ thân để dành cho lúc nguy; buff giữ lâu bật ngay khi thiếu
                    if (!DuelGuard(sk) || hp < 0.6 || (pc != null && pc.Cd >= ArenaAi.BIG_CD && dist < 8)) return sk;
                    continue;
                }
                if (sk.Kind == "heal") { if (hp < 0.55) return sk; continue; }
                topRate = Math.Max(topRate, DuelRate(m, sk, still));
                if (sk.Kind != "dash") far = Math.Max(far, PvpReach(sk, p));
                if (sk.Coef > 0 && !Ctrl(sk.Debuff)) dmgReady = true;
                if (DuelOpener(m, sk)) openerReady = true;
            }
            bool gap = dist > (ranged ? far + 1 : Arena.RUSH_FROM);
            bool myLong = ai.Read && p.State == "cast" && p.CastDur >= ArenaAi.LONG_CAST && p.StateT < p.CastDur * 0.6;
            bool myBigDown = ai.Read && !PkFoeBigReady(km, p);
            SkillDef best = null; double bs = double.MinValue;
            foreach (var sk in s.Kit)
            {
                if (!Tr(sk.Cd) || !PkCdOk(m, s, sk) || m.Mp < FoeMp(m, sk) || sk.Kind == "buff" || sk.Kind == "heal" || sk.Gather || !PkQiOk(km, sk)) continue;
                // Bẫy: điểm riêng (đặt trên đường đối thủ áp sát, đuổi theo)
                if (sk.Trap) { double ts = DuelTrapScore(m, s, sk, p, dist); if (ts > 0) { ts += km.Dec.Next() * 0.2; if (ts > bs) { bs = ts; best = sk; } } continue; }
                // Gọi thú: khi chưa có thú (hết giờ, bị hạ) thì gọi trước, thú gánh đòn và cắn đối thủ
                if (sk.Kind == "summon") { if (km.Pets.Count == 0) { double ps = 1.3 + km.Dec.Next() * 0.2; if (ps > bs) { bs = ps; best = sk; } } continue; }
                // Nổ cương thi (SkillDef.NeedPet): chưa có thú thì chưa dùng được
                if (sk.NeedPet && km.Pets.Count == 0) continue;
                bool dash = sk.Kind == "dash", isCtrl = Ctrl(sk.Debuff), opener = DuelOpener(m, sk) && !p.Buffs.Exists(b => b.Id == sk.Id);
                double rate = DuelRate(m, sk, still), k = topRate > 0 ? Math.Min(1, rate / topRate) : 0, reach = PvpReach(sk, p), cast = CastDur(m, sk), hit = cast * (sk.Impact ?? 0.45);
                if (sk.Kind == "nova" && dist > sk.Radius + 1) continue;
                if (dash && (rooted || sk.Range < GiangHo.PK_DASH_MIN || dist > sk.Range + 1 || !clear)) continue;
                if (dash && sk.Coef <= 0 && !opener && !gap) continue;
                bool big = sk.Cd >= ArenaAi.BIG_CD && sk.Coef > 0;
                // Sát thương theo giây ra đòn (người chơi giỏi xoay chiêu có lực mạnh nhất trên mỗi giây đứng ra đòn); chiêu có hồi chiêu cộng thêm
                // một chút so với đòn thường (phần theo tiềm năng, cộng thẳng, hiệu ứng của chiêu chưa tính trong hệ số)
                double sc = 0.4 + 0.9 * k + (sk.Coef > 0 ? 0.25 : 0);
                // Vòng 3: chiêu phải đi bộ tới tầm mới tung bị trừ nhiều hơn (mỗi ô phải đi trừ thêm), trừ khi lệch dưới 1 ô
                double walk = Math.Max(0, dist - reach);
                sc += dist <= reach && clear ? 0.6 : walk < 1 && clear ? 0.3 : -0.4 - 0.12 * Math.Min(8, walk) + 0.03 * Math.Min(10, reach);
                if (opener)
                {
                    // Mở combo bằng khống chế ra nhanh khi còn chiêu nối; nối khống chế khi cái cũ sắp tan, không chồng phí
                    if (heldLeft <= 0) sc += (dmgReady ? 0.8 : 0.3) + (flee ? 1 : 0);
                    else sc += heldLeft < hit + 0.15 ? 0.5 : -0.3;
                    if (ranged && dist < Arena.KITE_NEAR + 1) sc += 0.4;
                }
                else if (isCtrl && heldLeft <= 0) sc += flee ? 0.6 : 0.1;
                if (!opener && sk.Coef > 0)
                {
                    // Dồn khi đã khống chế: chiêu kịp trúng trước khi khống chế tan, chiêu mạnh nhất trước
                    if (heldLeft > hit + 0.05 || combo) sc += 0.4 + 0.7 * k;
                    else if (big && ai.Read && openerReady) sc -= 0.6;
                    if (big && myBigDown) sc += 0.3;
                }
                // Nội lực: chiêu đắt làm cạn dưới 20% khi chưa khống chế được thì cân nhắc
                if (m.St.MpMax > 0 && m.Mp - FoeMp(m, sk) < m.St.MpMax * 0.2 && heldLeft <= 0) sc -= 0.25;
                if (myLong && cast <= ArenaAi.FAST_CAST) sc += 0.4;
                if (still && (sk.Kind == "blast" || Tr(sk.Ticks))) sc += 0.3;
                if (sk.Pull && dist > 1.8) sc += flee ? 1.2 : 0.5;
                if (dash && gap) sc += flee ? 1.3 : 0.8;
                if (sk.Debuff != null && !isCtrl && !p.Buffs.Exists(b => b.Id == sk.Id)) sc += 0.15;
                sc += km.Dec.Next() * 0.2;
                if (sc > bs) { bs = sc; best = sk; }
            }
            if (basic != null && 0.4 + 0.9 * (topRate > 0 ? Math.Min(1, DuelRate(m, basic, still) / topRate) : 1) + (dist <= PvpReach(basic, p) && clear ? 0.6 : -0.4) + km.Dec.Next() * 0.2 > bs) best = basic;
            return best;
        }

        /// <summary>
        /// Sát thương một lần tung chia giây ra đòn: hệ số × tổng nhịp × số mũi (đạn) × số lần đánh của vùng (vùng đứng yên chỉ tính tối đa 5
        /// nhịp vì đối thủ đi ra, trừ khi đối thủ đang đứng yên) chia thời gian ra đòn
        /// </summary>
        double DuelRate(Actor m, SkillDef sk, bool still)
        {
            double v = sk.Coef; if (sk.Beats != null) { double k = 0; foreach (var b in sk.Beats) k += b.K; v *= k; }
            if (sk.Kind == "bolt") v *= sk.Count ?? 1;
            if (Tr(sk.Ticks)) v *= sk.Swords.HasValue ? sk.Ticks.Value * sk.Swords.Value : Math.Min(sk.Ticks.Value, still ? sk.Ticks.Value : 5);
            return Math.Max(0, v) / Math.Max(0.4, CastDur(m, sk));
        }

        /// <summary>
        /// Điểm chọn chiêu đặt bẫy: bẫy chưa đủ số, đối thủ trong 2 tới 7 ô (đặt trên đường đối thủ sẽ đi qua để áp sát hay đuổi theo), đối
        /// thủ cận chiến hay đang lao vào thì cao hơn; âm là chưa nên đặt
        /// </summary>
        double DuelTrapScore(Actor m, PcState s, SkillDef sk, Actor t, double dist)
        {
            int max = Math.Max(1, (int)Math.Round(sk.Count ?? 1)); if (PkTraps(m, sk.Id) >= max) return -1;
            if (dist < 1.5 || dist > 7) return -1;
            int all = 0; foreach (var z in Zones) if (z.Trap && z.Owner == m.Id) all++;
            return (all == 0 ? 2.0 : 1.4) + (PkReachOf(t) < 3.5 ? 0.3 : 0) + (s.Run < -0.5 ? 0.3 : 0);
        }

        /// <summary>Chiêu mở combo: có khống chế (choáng, trói, chậm) và ra đòn nhanh (tới 1,2 giây); chiêu vận dài có làm chậm không tính</summary>
        bool DuelOpener(Actor m, SkillDef sk) => Ctrl(sk.Debuff) && CastDur(m, sk) <= 1.2;

        /* ---------------- Ra đòn, di chuyển ---------------- */

        /// <summary>Bắt đầu ra đòn sk nhắm đối thủ p: hồi chiêu, nội lực, trạng thái như người chơi; đếm lượt cho renderer phát động tác</summary>
        void PkCast(Actor m, PkMind km, PcState s, Actor p, SkillDef sk, double dist, double dt)
        {
            var d = km.Body;
            s.SideTo = null; km.MoveTo = null; m.Path = new List<Pt>();
            bool self = Skills.SelfCast(sk) && sk.Kind != "nova";
            if (!self || dist > 0.05) m.Dir = JsMath.Atan2(p.Y - m.Y, p.X - m.X);
            // Chiêu tàng hình hai bước như người chơi (Game.Cast): lần đầu không tốn nội lực, hồi chiêu tính từ lần tàng hình; bước hai (Tàn Ảnh
            // Thích) giữ hồi chiêu đang chạy. Ra đòn chiêu khác lúc tàng hình thì hiện ra, hồi chiêu vẫn tính từ lần tàng hình
            bool hide = PkStealthFirst(m, sk), second = StealthSecond(m, sk); km.HideNext = hide;
            if (Tr(sk.Cd) && !second) s.Cds[sk.Id] = sk.Cd * (1 - m.St.Cdr);
            if (!hide) m.Mp = Math.Max(0, m.Mp - FoeMp(m, sk));
            m.State = "cast"; m.StateT = 0; m.CastDur = CastDur(m, sk); m.Tele = 0; m.CastId = sk.Id;
            PkQiCast(km, sk, m.CastDur); PkUnhide(m);
            // Hiệu ứng ra chiêu của yếu quyết đang khảm (buff bản thân, hồi ô tụ khí) như JueCast của người chơi (Game.Jue.cs)
            if (km.JueProcs.Count > 0) PkJueCast(m, km, s, sk.Id);
            PkPlanCast(km, sk, C.Clock + m.CastDur * (sk.Impact ?? 0.45) + (sk.Kind == "bolt" ? dist / Skills.ProjV(sk) : 0) + 0.5);
            double tx = p.X, ty = p.Y;
            if (sk.Kind == "blast")
            {
                // Đón đầu chỗ đối thủ sẽ tới lúc chiêu nổ, không quá tầm chiêu (tay nghề càng cao càng đón trúng)
                double lead = m.CastDur * (sk.Impact ?? 0.45) * PcKnack(s) / dt;
                tx += (p.X - p.Px) * lead; ty += (p.Y - p.Py) * lead;
                double dd = Dist(m.X, m.Y, tx, ty), max = sk.Range + 1;
                if (dd > max) { tx = m.X + (tx - m.X) / dd * max; ty = m.Y + (ty - m.Y) / dd * max; }
            }
            // Lên tầng chiêu và hiệu ứng xấu có xác suất gieo một lần mỗi lần tung như người chơi (Game.Cast: SkillUp.P cộng Tier2, Tier3;
            // Debuff.Chance); trước 26/12/2026 hiệu ứng xấu có xác suất của đấu thủ luôn dính, còn tầng thì không bao giờ lên
            var fire = FoeRoll(m, km, sk);
            s.Pend = fire; s.PendVs = true; s.PendT = p.Id; s.PendX = tx; s.PendY = ty; s.CastN++; s.CastId = sk.Id; s.RushLeft = 0;
            d.CastN++; d.CastId = sk.Id; d.Pend = fire; d.PendX = tx; d.PendY = ty; km.Casts++;
            if (sk.Rush && dist > 1.05)
            {
                double go = Math.Min(sk.Range, dist - 1);
                s.Rx = (p.X - m.X) / dist; s.Ry = (p.Y - m.Y) / dist; s.RushLeft = go; s.RushV = go / Math.Max(0.05, m.CastDur * (sk.Impact ?? 0.45));
            }
            if (Ctrl(fire.Debuff)) { km.Ctrl = sk; km.CtrlBy = C.Clock + m.CastDur * (sk.Impact ?? 0.45) + (sk.Kind == "bolt" ? dist / Skills.ProjV(sk) : 0) + 0.4; }
            if (km.Arena && Tr(sk.Cd)) Log(m.Name + " tung " + sk.Name + ".", "bad");
        }

        /// <summary>Gieo lên tầng của chiêu ở cấp lv: tầng 3 trước rồi tầng 2, xác suất của tầng cộng Tier2, Tier3; null là ở tầng 1</summary>
        public static SkillUp RollUp(SkillDef sk, double lv, Stats st, Rng rng)
        {
            if (sk.Ups == null || sk.Ups.Length == 0) return null;
            double c3 = sk.Ups.Length > 1 ? sk.Ups[1].At(lv) + st.Tier3 : 0, c2 = sk.Ups[0].At(lv) + st.Tier2;
            return c3 > 0 && rng.Chance(c3) ? sk.Ups[1] : c2 > 0 && rng.Chance(c2) ? sk.Ups[0] : null;
        }

        /// <summary>
        /// Bản chiêu đã lên tầng up: hệ số, hiệu ứng xấu, cộng thẳng, đẩy lùi của tầng (đòn nhiều nhịp chỉ nhịp cuối được nhân K của tầng). Dùng
        /// chung cho đối thủ PK (FoeRoll) và đồng đội AI (AllyCast). kich là bản của một kích lẻ (chiêu gieo tầng từng kích, Game.ZoneKich,
        /// KichShot): K nhân thẳng, cờ trúng trượt của tầng, người gọi tự nhân K vào hệ số của kích
        /// </summary>
        static SkillDef UpDef(SkillDef sk, SkillUp up, bool kich = false)
        {
            var u = sk.CloneDef(); double f = up.K;
            if (!kich && !up.All && sk.Beats != null && sk.Beats.Length > 1) { double tot = 0; foreach (var b in sk.Beats) tot += b.K; double last = sk.Beats[sk.Beats.Length - 1].K; f = tot > 0 ? 1 + (up.K - 1) * last / tot : up.K; }
            u.Coef = sk.Coef * f; u.Debuff = UpDebuff(sk.Debuff, up.Debuff);
            // Cờ gieo trúng trượt của chiêu con (SkillUp.UseAR) khi tầng thay cả lần tung; đòn nhiều nhịp chỉ nhịp cuối là chiêu con mà bản này gộp
            // cả loạt, nên giữ cờ của chiêu gốc [Đ]
            if (kich || up.All || sk.Beats == null || sk.Beats.Length <= 1) u.UseAR = up.UseAR;
            if (up.Flat > 0) u.Flat = (u.Flat ?? 0) + up.Flat;
            if (up.Push > 0) u.Push = Math.Max(u.Push ?? 0, up.Push);
            if (up.MaxAtk) u.MaxAtk = true;
            if (up.DefAdd > 0) u.DefAdd = (u.DefAdd ?? 0) + up.DefAdd;
            if (up.WpnMul > 0 && Tr(u.WpnK)) u.WpnK = u.WpnK.Value * up.WpnMul;
            if (up.AttrK != null) { var ak = new JsMap<double>(); if (u.AttrK != null) foreach (var e in u.AttrK) ak[e.Key] = e.Value; foreach (var e in up.AttrK) ak[e.Key] = (ak.TryGet(e.Key, out var o0) ? o0 : 0) + e.Value; u.AttrK = ak; }
            if (up.Buff != null && u.Buff != null) u.Buff = UpBuff(u.Buff, up.Buff);
            // chiêu tấn công không có tăng sức kèm: tầng tự mang tăng sức lên người tung như người chơi (Game.ResolveBeat: Ngự Kiếm Quyết tầng 2,
            // Hồi Phong Kiếm Canh tầng 2, 3 bỏ qua phòng ngự 10%, 20% trong 7 giây)
            else if (up.Buff != null && u.Kind != "buff" && u.Kind != "heal") { u.Buff = up.Buff.Clone(); u.Buff.Good = true; }
            return u;
        }

        /// <summary>
        /// Bản chiêu phát ở lần tung này: gieo lên tầng (tầng 3 trước rồi tầng 2) theo cấp chiêu và Tier2, Tier3, áp hệ số, hiệu ứng xấu, cộng
        /// thẳng, đẩy lùi của tầng (đòn nhiều nhịp chỉ nhịp cuối được nhân K của tầng); rồi gieo xác suất hiệu ứng xấu, trượt thì lần này không
        /// có hiệu ứng xấu
        /// </summary>
        SkillDef FoeRoll(Actor m, PkMind km, SkillDef sk)
        {
            var rng = km.Rng; var u = sk;
            // Chiêu gieo tầng từng kích (Skills.UpPerHit) gieo ở mỗi nhịp vùng, mỗi loạt đạn (ZoneKich, KichShot), không gieo lúc tung
            var up = Skills.UpPerHit(sk) ? null : RollUp(sk, km.Lv.TryGetValue(sk.Id, out var l) ? l : 1, m.St, rng);
            if (up != null) u = UpDef(sk, up);
            // Tỉ lệ gây hiệu ứng nhân thêm Linh Thức của người tung như người chơi (Game.ProcP)
            if (Tr(u.Debuff?.Chance) && !rng.Chance(Math.Min(1, ProcP(m, u.Debuff.Chance.Value)))) { if (ReferenceEquals(u, sk)) u = sk.CloneDef(); u.Debuff = null; }
            // Đòn nhiều nhịp: FoeResolve dồn mọi nhịp vào một đòn (hệ số × tổng K), nên phần theo tiềm năng, vũ khí, cộng thẳng cũng nhân tổng KA, KF
            // của các nhịp như người chơi đánh đủ từng nhịp (Hit cộng HitFlat mỗi nhịp)
            if (u.Beats != null && u.Beats.Length > 1)
            {
                double ka = 0, kf = 0; foreach (var b in u.Beats) { ka += b.KA; kf += b.KF; }
                if (ReferenceEquals(u, sk)) u = sk.CloneDef();
                if (u.AttrK != null) { var ak = new JsMap<double>(); foreach (var e in u.AttrK) ak[e.Key] = e.Value * ka; u.AttrK = ak; }
                if (Tr(u.WpnK)) u.WpnK = u.WpnK.Value * ka;
                if (Tr(u.Flat)) u.Flat = u.Flat.Value * kf;
            }
            return u;
        }

        /// <summary>
        /// Giữa hai chiêu: cận chiến bám theo đối thủ trong tầm đòn thường (có lúc bước ngang); đánh xa giữ dải tầm: đối thủ áp vào thì lùi
        /// chếch (hit & run), ra xa quá thì tiến lại, trong dải thì có lúc đi ngang vòng quanh đối thủ thay vì đứng làm bia
        /// </summary>
        void PkMove(Actor m, PkMind k, PcState s, Actor p, double dist, bool ranged, double dt)
        {
            var ai = k.Ai; var basic = PcBasic(s);
            if (k.MoveTo != null)
            {
                k.MoveT -= dt;
                if (k.MoveT > 0 && Dist(m.X, m.Y, k.MoveTo.X, k.MoveTo.Y) > 0.08 && Step(m, k.MoveTo.X, k.MoveTo.Y, dt)) return;
                k.MoveTo = null; if (m.State == "move") { m.State = "idle"; m.StateT = 0; }
            }
            if (!ranged)
            {
                double keep = (k.Plan?.Keep ?? 0) > 0 ? k.Plan.Keep : Math.Max(1, (basic?.Range ?? 1.5) * 0.85);
                if (dist > keep + 0.3 || !ClearLine(m.X, m.Y, p.X, p.Y, 0.05)) { PcChase(m, s, p, keep, dt); return; }
                // Trong tầm, đang nghĩ: có lúc bước ngang một đoạn ngắn quanh đối thủ (khó bị đặt chiêu vùng trúng)
                if (C.Clock >= k.StrafeAt && s.Think > 0.35) { k.StrafeAt = C.Clock + ArenaAi.STRAFE_EVERY; if (k.Dec.Next() < ai.Strafe * 0.5 && PkStrafe(m, k, p, keep, 0.9)) return; }
                if (m.State == "move") { m.State = "idle"; m.StateT = 0; m.Path = new List<Pt>(); }
                return;
            }
            // Chỉ né tầm cận chiến của đối thủ: đối thủ cũng đánh xa thì lùi ra xa chẳng ích gì, đứng trong tầm mình mà đánh
            double reachP = PkReachOf(p), near = reachP < 3.5 ? Math.Max(ArenaAi.NEAR_MIN, reachP + 1.5) : ArenaAi.NEAR_MIN, far = Math.Max(PkFar(m, s, p), PkReachNow(m, s, p));
            if (far < near + 1) far = near + 1;
            // Vòng 3: chỉ lùi khi đối thủ cận chiến đang áp vào (khoảng cách đang giảm) hay đã sát dưới 2 ô; đứng trong tầm mình thì đứng đánh
            if (dist < near && (dist < 2 || s.Run < -0.5))
            {
                // Bị áp sát: lùi chếch ra xa (đánh xong lùi, thả diều)
                var to = PkAway(m, k, p, Math.Min(4, near - dist + 1.5));
                if (to != null) { k.MoveTo = to; k.MoveT = 1.6; Step(m, to.X, to.Y, dt); return; }
            }
            if (dist > far || !ClearLine(m.X, m.Y, p.X, p.Y, 0.05)) { PcChase(m, s, p, far * 0.9, dt); return; }
            if (C.Clock >= k.StrafeAt) { k.StrafeAt = C.Clock + ArenaAi.STRAFE_EVERY; if (k.Dec.Next() < ai.Strafe && PkStrafe(m, k, p, dist, ArenaAi.STRAFE_STEP)) return; }
            if (m.State == "move") { m.State = "idle"; m.StateT = 0; m.Path = new List<Pt>(); }
        }

        /// <summary>Tầm xa nhất trong các chiêu đánh dùng được ngay hay sắp hồi xong (dưới 1 giây): đứng trong tầm đó thì khỏi tiến lại</summary>
        double PkReachNow(Actor m, PcState s, Actor p)
        {
            double r = 0;
            foreach (var sk in s.Kit) if (sk.Coef > 0 && sk.Kind != "dash" && s.Cds[sk.Id] < 1 && m.Mp >= FoeMp(m, sk)) r = Math.Max(r, PvpReach(sk, p));
            return Math.Min(ArenaAi.FAR_MAX, r * 0.95);
        }

        /// <summary>Tầm đòn thường của người chơi (chiêu không hồi chiêu xa nhất đã học), để người chơi ảo đánh xa đứng ngoài tầm đó</summary>
        double PlayerReach()
        {
            double r = 1.5;
            foreach (var sk in MySkills) if (C.Skills[sk.Id] > 0 && !Tr(sk.Cd) && sk.Coef > 0 && sk.Kind != "passive") r = Math.Max(r, sk.Range);
            return Math.Min(r, 6);
        }

        /// <summary>Mép ngoài dải tầm của người chơi ảo đánh xa: tầm của chiêu mạnh nhất (DuelPrefRange), tối đa FAR_MAX</summary>
        double PkFar(Actor m, PcState s, Actor p) => Math.Min(ArenaAi.FAR_MAX, Math.Max(3.5, m != null ? DuelPrefRange(m, s, p) : 3.5));

        /// <summary>Tầm nên đứng: 90% tầm ra đòn của chiêu đánh có sát thương mỗi giây cao nhất bộ (kể cả chiêu quanh thân, trừ lướt)</summary>
        double DuelPrefRange(Actor m, PcState s, Actor p)
        {
            SkillDef best = null; double br = -1;
            foreach (var sk in s.Kit) { if (sk.Coef <= 0 || sk.Kind == "dash" || sk.Kind == "buff" || sk.Kind == "heal") continue; double r = DuelRate(m, sk, false); if (r > br) { br = r; best = sk; } }
            return best == null ? 1.5 : PvpReach(best, p) * 0.9;
        }

        /// <summary>Đi ngang vòng quanh đối thủ một đoạn step ô, giữ khoảng cách r; true là đã đặt đích</summary>
        bool PkStrafe(Actor m, PkMind k, Actor p, double r, double step)
        {
            double a0 = JsMath.Atan2(m.Y - p.Y, m.X - p.X), da = step / Math.Max(1, r) * (k.Dec.Next() < 0.5 ? 1 : -1);
            for (int i = 0; i < 2; i++, da = -da)
            {
                var to = PathFind.NearestFree(Map, new Pt(p.X + JsMath.Cos(a0 + da) * r, p.Y + JsMath.Sin(a0 + da) * r));
                if (to == null || PkInFoeZone(k, to.X, to.Y) || !ClearLine(m.X, m.Y, to.X, to.Y)) continue;
                k.MoveTo = to; k.MoveT = 1.4; m.Path = new List<Pt>(); return true;
            }
            return false;
        }

        /* ---------------- Mỗi nhịp người chơi ảo được hành động (không gọi khi đang choáng) ---------------- */

        /// <summary>
        /// Một nhịp đánh đối thủ p: cú khinh công đang bay, khúc đàn đang tấu, đòn đang ra (tới mốc thì phát qua FoeResolve), né, thoát, ra khỏi
        /// vùng, rồi kế đánh theo nhánh trước (PkPlanPick), chấm điểm chiêu chung sau (PkPick); chiêu ngoài tầm thì đuổi, khinh công áp sát
        /// </summary>
        void PkFight(Actor m, PkMind k, PcState s, Actor p, double dt)
        {
            var d = k.Body; var ai = k.Ai;
            if (d.Leap != null) return;
            // Đang ngồi tấu khúc đàn (Game.Pk.Song.cs): người đứng yên tới hết khúc; kế đánh muốn đổi khúc (ra chữ, hết số giây của bước, đối thủ
            // ra ngoài vùng khúc) thì Đoạn Thủy Tâm Pháp dừng khúc như người chơi, chưa hồi thì tấu tiếp
            if (k.Song != null)
            {
                m.Target = p.Id;
                if (PkSongWantCut(k))
                {
                    var cut = s.Kit.Find(x => x.Id == PkPlans.SONG_CUT);
                    if (cut != null && s.Cds[cut.Id] <= 0 && m.Mp >= FoeMp(m, cut)) { PkSongStop(m, k); PkCast(m, k, s, p, cut, Dist(m.X, m.Y, p.X, p.Y), dt); }
                }
                return;
            }
            if (m.State == "cast")
            {
                // Xung kích lao dần, chạm đối thủ thì phát sớm; tới mốc Impact thì phát chiêu như người chơi
                bool arrived = s.Pend != null && s.RushLeft > 0 && PcRushStep(m, s, dt, p);
                if (s.Pend != null && (arrived || m.StateT >= m.CastDur * (s.Pend.Impact ?? 0.45)))
                {
                    var q = s.Pend; s.Pend = null; d.Pend = null; s.RushLeft = 0;
                    // Chiêu nhắm người như người chơi nhắm quái (Resolve lấy chỗ mục tiêu lúc phát): vùng nổ ở chỗ đối thủ đang đứng lúc phát
                    if (q.Gather) PkGatherHit(k, s, q);
                    else if (k.HideNext && Tr(q.Stealth)) { k.HideNext = false; PkStealth(m, q); }
                    else if (p.Hp > 0 && k.Ally) PkAllyResolve(m, k, q, p);
                    else if (p.Hp > 0) FoeResolve(m, q, q.Kind == "blast" && !q.Trap ? p.X : s.PendX, q.Kind == "blast" && !q.Trap ? p.Y : s.PendY, true, p == Player ? null : p);
                }
                if (m.StateT < m.CastDur) return;
                m.State = "idle"; m.StateT = 0;
                var done = Skills.SKILL[m.CastId ?? ""];
                bool basicHit = done == null || !Tr(done.Cd);
                // Đang nối combo thì nghĩ ngắn; đòn thường nối nhau như người giữ phím; chiêu thường nghĩ theo tay nghề, lệch ngẫu nhiên
                s.Think = k.ComboUntil >= C.Clock || HeldLeft(p) > 0 ? ai.ComboGap * (0.8 + 0.4 * k.Dec.Next())
                    : basicHit ? ai.BasicGap * (0.7 + 0.6 * k.Dec.Next()) : ai.Think * (0.7 + 0.6 * k.Dec.Next());
            }
            else if (s.Pend != null) { s.Pend = null; d.Pend = null; s.RushLeft = 0; }
            double dist = Dist(m.X, m.Y, p.X, p.Y);
            m.Target = p.Id; k.Target = p.Id;
            // Đang lui ra chờ bình (sau cú khinh công thoát lúc máu thấp): giữ khoảng cách như phái đánh xa, không đuổi theo
            // Đánh xa thật sự: chiêu mạnh nhất của bộ (theo sát thương mỗi giây) đánh tới từ 3,5 ô; bộ mạnh nhờ chiêu quanh thân (Cầm tấu khúc)
            // thì đứng gần như cận chiến dù đòn thường bắn xa
            // Kế đánh của nhánh có khoảng cách muốn giữ (Cầm ngồi tấu trong vùng khúc) thì đứng như cận chiến ở khoảng đó
            bool resetting = C.Clock < k.ResetUntil && HeldLeft(p) <= 0, ranged = (PkRangedKit(m, k, s) && DuelPrefRange(m, s, p) >= 3.5 && !((k.Plan?.Keep ?? 0) > 0)) || resetting;
            if (s.DodgeTo != null)
            {
                s.DodgeT -= dt;
                if (s.DodgeT > 0 && Dist(m.X, m.Y, s.DodgeTo.X, s.DodgeTo.Y) > 0.05 && Step(m, s.DodgeTo.X, s.DodgeTo.Y, dt)) return;
                s.DodgeTo = null; m.State = "idle"; m.StateT = 0;
            }
            s.DodgeCd -= dt;
            var threat = s.Threat;
            if (PcDodge(m, s, ranged, dist, dt, k.Ally))
            {
                k.MoveTo = null; d.Dodges++;
                k.Dodged = PkThreatName(threat); k.DodgeAt = C.Clock + 1.2; k.DodgeHp = m.Hp;
                return;
            }
            if (PkEscape(m, k, s, p, dist, ranged)) return;
            // Đứng trong vùng chiêu của phía đối thủ: ra trước đã (tay nghề thấp phản ứng chậm hơn: chỉ ra khi đã nghĩ xong)
            if ((s.Think <= 0 || ai.Read) && PkLeaveZone(m, k, s, dt, ranged)) { d.Dodges++; return; }
            // Thấy chiêu sắp trúng và định né thì chưa ra đòn mới, nhưng chỉ chờ tối đa THREAT_WAIT giây
            bool wait = s.Threat != null && !s.Stay; k.ThreatT = wait ? k.ThreatT + dt : 0;
            if (s.Think > 0 || (wait && k.ThreatT < THREAT_WAIT)) { PkMove(m, k, s, p, dist, ranged, dt); return; }
            // Đánh xa bị đối thủ cận chiến dính sát (dưới 1,8 ô, không đang khống chế được đối thủ): lùi ra trước rồi mới đánh (thả diều), trừ
            // khi còn chiêu khống chế ra nhanh để cắt đuôi
            if (ranged && dist < 1.8 && PkReachOf(p) < 3.5 && HeldLeft(p) <= 0.3 && !resetting && !s.Kit.Exists(x => DuelOpener(m, x) && s.Cds[x.Id] <= 0 && m.Mp >= FoeMp(m, x)))
            { PkMove(m, k, s, p, dist, ranged, dt); if (m.State == "move") return; }
            // Đang tàng hình vô địch (Tàn Ảnh): không ra đòn (ra đòn là hiện ra), chỉ giữ chỗ chờ kế đánh gọi Tàn Ảnh Thích
            if (Hidden(m) && m.Buffs.Exists(b => b.Inv == true)) { PkMove(m, k, s, p, dist, ranged, dt); return; }
            // Kế đánh theo nhánh trước (Data/PkPlan.cs), không có bước nào làm được thì chấm điểm chiêu chung
            var sk = PkPlanPick(m, k, s, p, dist, x => PkCdOk(m, s, x) && m.Mp >= FoeMp(m, x) && PkQiOk(k, x) && (x.Kind != "summon" || k.Pets.Count == 0) && (!x.NeedPet || k.Pets.Count > 0))
                ?? PkPick(m, k, s, p, dist, ranged);
            if (sk == null) { PkMove(m, k, s, p, dist, ranged, dt); return; }
            bool nova = sk.Kind == "nova", self = (Skills.SelfCast(sk) && !nova) || PkStealthFirst(m, sk);
            if (!self && (dist > PvpReach(sk, p) || !ClearLine(m.X, m.Y, p.X, p.Y, 0.05)))
            {
                if (resetting || (HeldLeft(p) <= 0 && PkPathThroughZone(m, k, p, ranged))) { PkMove(m, k, s, p, dist, ranged, dt); return; }
                if (PkLeapIn(m, k, s, p, dist, ranged, dt)) return;
                PcChase(m, s, p, Math.Max(1, (nova ? sk.Radius * 0.8 : sk.Range) * 0.85), dt); return;
            }
            PkCast(m, k, s, p, sk, dist, dt);
        }

        /// <summary>Tên chiêu của mối nguy vừa né (vùng, chiêu đang niệm, đạn), để câu cà khịa nhắc đúng chiêu</summary>
        string PkThreatName(object t)
        {
            if (t is Zone z) return z.Skill?.Name;
            if (t is Pending q) return q.Sd?.Name;
            if (t is Projectile pr) return pr.Skill?.Name;
            return pend?.Sd?.Name;
        }

        /// <summary>
        /// Thoát hiểm bằng khinh công: người chơi ảo đánh xa bị áp sát dưới ESCAPE ô; hay máu thấp, bình đang hồi hay đã hết, đối thủ ở gần mà
        /// không đang dính khống chế (ra xa chờ bình, hồi chiêu). true là đã nhảy
        /// </summary>
        bool PkEscape(Actor m, PkMind k, PcState s, Actor p, double dist, bool ranged)
        {
            var ai = k.Ai; if (!PkCanLeap(m, k) || ai.Leap <= 0) return false;
            var d = k.Body; double hp = m.Hp / m.St.HpMax;
            // Bị áp sát chỉ đáng thoát khi đối thủ đánh cận chiến (đối thủ đánh xa thì đứng gần hay xa cũng trúng như nhau)
            // Vòng 3 (26/12/2026, giảm thời gian chạy): chỉ thoát khi đối thủ cận chiến đang áp sát thật (đang ra đòn hay đang lao vào) và đã mất
            // máu, mỗi ESCAPE_CD giây một lần; khinh công thoát liên tục làm mất lượt đánh mà đối thủ đánh xa vẫn với tới
            bool rush = p.State == "cast" || s.Run < -1;
            bool close = ranged && dist < ArenaAi.ESCAPE && PkReachOf(p) < 3.5 && rush && hp < 0.8 && C.Clock >= k.EscapeAt;
            bool low = hp < 0.3 && dist < 4 && HeldLeft(p) <= 0 && (d.FoePots >= d.PotMax || d.FoePotCd > 1.5) && C.Clock >= k.EscapeAt;
            if (!close && !low) return false;
            if (k.Dec.Next() > ai.Leap * (low ? 0.6 : 0.5)) { d.LeapCd = 0.6; return false; }
            k.EscapeAt = C.Clock + ArenaAi.ESCAPE_CD;
            var to = PkAway(m, k, p, Skills.QG_RANGE * 0.8); if (to == null) return false;
            if (!PkLeapTo(m, k, s, to.X, to.Y)) return false;
            if (low) k.ResetUntil = C.Clock + Math.Max(2.5, d.FoePotCd);
            k.Escapes++; PkSay(k, "thoat"); return true;
        }

        /// <summary>
        /// Áp sát bằng khinh công: cận chiến khi đối thủ cách quá GAP_LEAP ô (hay đang chạy xa) mà không có chiêu lướt tới được; đánh xa không
        /// dùng. Đáp cách đối thủ LAND_GAP ô, không đáp vào vùng chiêu của phía đối thủ. true là đã nhảy
        /// </summary>
        bool PkLeapIn(Actor m, PkMind k, PcState s, Actor p, double dist, bool ranged, double dt)
        {
            var ai = k.Ai; if (ranged || !PkCanLeap(m, k) || ai.Leap <= 0) return false;
            bool run = s.Run > 1;
            if (dist < ArenaAi.GAP_LEAP && !(run && dist > 3)) return false;
            foreach (var sk in s.Kit) if ((sk.Kind == "dash" || sk.Rush) && s.Cds[sk.Id] <= 0 && sk.Range >= dist - 1 && m.Mp >= FoeMp(m, sk)) return false;
            if (k.Dec.Next() > ai.Leap) { k.Body.LeapCd = 0.8; return false; }
            double go = Math.Min(Skills.QG_RANGE, dist - ArenaAi.LAND_GAP), ux = (p.X - m.X) / dist, uy = (p.Y - m.Y) / dist;
            // Đối thủ đang chạy: đón đầu theo hướng chạy
            double lx = m.X + ux * go + (run ? (p.X - p.Px) / dt * 0.4 : 0), ly = m.Y + uy * go + (run ? (p.Y - p.Py) / dt * 0.4 : 0);
            if (PkInFoeZone(k, lx, ly)) return false;
            if (!PkLeapTo(m, k, s, lx, ly)) return false;
            k.LeapIns++; PkSay(k, "khinh"); return true;
        }

        /// <summary>
        /// Bộ chiêu PK của nhân vật c (đúng cấp chiêu đã học, yếu quyết của k áp vào): chiêu chủ động của nhánh và mật tịch sư môn. Bỏ bị động,
        /// tường kiếm; tụ khí, bẫy, gọi thú, trận bật tắt, khúc đàn ngồi tấu, tàng hình hai bước có bản của bộ não chung; vũ đạo không ngồi
        /// (Thúy Yên) như bot giang hồ: không giữ người, tối đa 8 nhịp
        /// </summary>
        // noSk: bỏ chiêu trấn phái (SkillDef.Sk) ở chỗ cấm trấn phái (lôi đài, chiến trường; Game.SatKhi.cs)
        List<SkillDef> PkKit(PkMind km, Char c, string sect, string branch, double lvl, bool noSk = false)
        {
            km?.Lv.Clear(); if (string.IsNullOrEmpty(branch)) { var bs = Skills.BranchesOf(sect); branch = bs.Count > 0 ? bs[0].Id : null; }
            var kit = new List<SkillDef>(); var all = new List<SkillDef>(Skills.Of(sect, branch)); all.AddRange(Skills.BookOf(sect, branch));
            foreach (var s in all)
            {
                double lv = c != null ? c.Skills[s.Id] : FoeSkillLv(s, lvl); if (!(lv > 0)) continue;
                if (s.Kind == "passive" || s.Wall.HasValue || (noSk && s.Sk > 0)) continue;
                var sd = Skills.At(s, lv); if (km != null) km.Lv[s.Id] = lv;
                // Yếu quyết khảm trên mật tịch sửa số liệu chiêu như SkillAt của người chơi (PkJue)
                if (km != null && km.JueMods.TryGetValue(s.Id, out var jm)) sd = JueApply(sd, jm);
                if (sd.Dance && !sd.Sit && sd.Kind != "buff") { sd = sd.CloneDef(); sd.Dance = false; if (Tr(sd.Ticks)) sd.Ticks = Math.Min(sd.Ticks.Value, 8); }
                kit.Add(sd);
            }
            return kit;
        }

        /// <summary>
        /// Phát chiêu của người chơi ảo phe người chơi (đồng đội ở chiến trường) nhắm kẻ địch t: khúc đàn ngồi tấu (vùng Friendly đánh kẻ địch),
        /// trận bật tắt qua bộ não chung; còn lại qua AllyResolve như đồng đội (đạn, vùng Friendly trúng Mobs)
        /// </summary>
        void PkAllyResolve(Actor m, PkMind k, SkillDef q, Actor t)
        {
            if (q.Sit && Tr(q.Ticks)) { PkSongStart(m, k, q, q.Coef); return; }
            if (q.Toggle) { PkToggle(m, q); return; }
            if (q.Kind == "buff" && q.Dance && q.Buff == null) { PkSongStop(m, k); return; }
            if (q.Kind == "summon" || q.Trap) return;
            // Lướt (AllyResolve của đồng đội không có): lướt tới cách kẻ địch 1 ô, không quá tầm chiêu (xung kích đã lao trong lúc ra đòn), rồi đánh
            if (q.Kind == "dash")
            {
                if (!q.Rush)
                {
                    double dx = t.X - m.X, dy = t.Y - m.Y, l = JsMath.Hypot(dx, dy), go = Math.Min(q.Range, l > 1 ? l - 1 : 0);
                    double f = l > 1e-6 ? go / l : 0, nx = m.X + dx * f, ny = m.Y + dy * f;
                    if (!Blocked(nx, ny)) { m.X = nx; m.Y = ny; }
                }
                Emit(new FxEvent { Fx = q.Fx, X = t.X, Y = t.Y, Dir = m.Dir, R = q.Radius, Color = q.Color, Skill = q.Id, Src = m.Id });
                if ((q.Coef > 0 || q.Debuff != null) && JsMath.Hypot(t.X - m.X, t.Y - m.Y) < q.Radius + 1 + t.R) Hit(m, t, q.Coef, q);
                return;
            }
            AllyResolve(m, q, t, t.X, t.Y);
        }
    }
}
