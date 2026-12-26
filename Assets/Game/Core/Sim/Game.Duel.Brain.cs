// Bộ não đấu thủ lôi đài (docs/thiet-ke/loi-dai-ai.md mục 2; chủ dự án 26/12/2026: "bot pk lôi đài phải cực giỏi giống người pk"). Dùng
// lại lõi bộ não PK giang hồ (Game.GiangHo.PkAi.cs: PcState, PcDodge, PcChase, PcRushStep, phát chiêu qua FoeResolve) rồi thêm phần riêng
// của lôi đài: combo đọc từ dữ liệu chiêu (khống chế dính rồi mới dồn), theo dõi hồi chiêu người chơi bằng quan sát, giữ dải tầm và đánh
// xong lùi (hit & run) cho phái đánh xa, khinh công áp sát hay thoát với đúng số của người chơi, bơm máu, nội lực, hộ thân đúng lúc, đi
// ngang giữa hai chiêu, trash talk theo tình huống. Tay nghề theo hạng ở Data/ArenaAi.cs. Chỉ dùng lệnh, số như người chơi, ngẫu nhiên
// lấy từ duelRng và RNG câu nói riêng, không nhìn trước chuỗi ngẫu nhiên chiến đấu.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    /// <summary>Một câu đấu thủ đã nói trong trận (đo, kiểm tra): giây đồng hồ game, tình huống (ArenaTalk.SAY), câu</summary>
    public class DuelTalk { public double T; public string Sit, Text; }

    public partial class Game
    {
        /// <summary>Bộ não PK của đấu thủ đang đấu (dùng chung kiểu trạng thái với bot giang hồ)</summary>
        PcState duelBrain;
        /// <summary>RNG riêng của câu nói đấu thủ, để không lệch chuỗi ngẫu nhiên của bộ não và chiến đấu</summary>
        Rng duelTalkRng;
        /// <summary>Lúc (C.Clock) đấu thủ thấy người chơi tung từng chiêu có hồi chiêu: tự tính lúc chiêu đó hồi xong</summary>
        readonly Dictionary<string, double> duelSeen = new Dictionary<string, double>();
        /// <summary>Lượt tung của người chơi đã thấy (so tham chiếu Pending), số bình người chơi đã uống lúc nhịp trước</summary>
        object duelSeenPend; int duelSeenPots;
        /// <summary>Người chơi đứng yên bao lâu, chỗ đứng nhịp trước</summary>
        double duelStill, duelPx, duelPy;
        /// <summary>Đấu thủ vừa thoát khống chế lúc nào; nhịp trước có đang dính không</summary>
        double duelFreeAt = -99; bool duelWasHeld;
        /// <summary>Chiêu khống chế vừa tung đang chờ xem có dính (tới hạn duelCtrlBy), và hạn cuối của chuỗi combo đang mở</summary>
        SkillDef duelCtrl; double duelCtrlBy, duelComboUntil = -1;
        /// <summary>Đích đi ngang, lùi giữ tầm đang theo; giây còn được đi; lúc được cân nhắc đi ngang lần sau</summary>
        Pt duelMoveTo; double duelMoveT, duelStrafeAt;
        /// <summary>Câu nói: lúc được nói câu kế, lúc được nói lại từng tình huống, các câu gần nhất</summary>
        double duelTalkAt; readonly Dictionary<string, double> duelSitAt = new Dictionary<string, double>(); readonly List<string> duelRecent = new List<string>();
        /// <summary>Né: chiêu vừa né (tên) và lúc kiểm xem có thật thoát không; máu đấu thủ lúc né</summary>
        string duelDodged; double duelDodgeAt = -1, duelDodgeHp;
        /// <summary>Người chơi đang chạy xa bao lâu; đấu thủ đang lui ra chờ bình, hồi chiêu tới lúc nào (khinh công thoát khi máu thấp)</summary>
        double duelRunT, duelResetUntil, duelEscapeAt;
        /// <summary>Giây đã chờ né một mối nguy mà chưa né được (quá THREAT_WAIT thì thôi chờ, đánh tiếp: người chơi ra đòn liên tục không làm đấu thủ đứng im)</summary>
        double duelThreatT;
        const double THREAT_WAIT = 0.5;
        /// <summary>
        /// Bộ não PK chung của đấu thủ đang đấu (PkMind: cấp chiêu, RNG riêng cho lên tầng và hiệu ứng có xác suất, đồ nghề ngoài chiêu, khúc đàn,
        /// kế đánh theo nhánh; Game.Pk.*.cs)
        /// </summary>
        PkMind dm;

        /// <summary>Đấu thủ đánh xa: đòn thường tầm quá 3 ô, hay nhánh ghi vai đánh xa mà bộ có chiêu tầm từ 5 ô</summary>
        bool DuelRanged(Actor m, PcState s)
        {
            var b = PcBasic(s); if (b != null && b.Range > 3) return true;
            var role = Skills.Branch(Duel.Sect, Duel.Branch)?.Role ?? "";
            if (!role.Contains("xa")) return false;
            // Chiêu đánh xa phải dùng được với nội lực tối đa của đấu thủ
            foreach (var sk in s.Kit) if (sk.Coef > 0 && sk.Kind != "dash" && sk.Range >= 5 && FoeMp(m, sk) <= Math.Max(1, m.St.MpMax)) return true;
            return false;
        }

        /// <summary>Nội lực một lần tung của đấu thủ, như MpCost của người chơi (phần trăm nội lực tối đa, giảm tiêu hao)</summary>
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
            bool def = Tr(b.Shield) || Tr(b.Dr) || Tr(b.DefP) || Tr(b.PShield) || Tr(b.HalfDmg) || b.Block == true || Tr(b.Pdef) || Tr(b.Mdef) || b.Inv == true;
            return def && sd.Cd > 0 && b.Dur < sd.Cd * 0.3;
        }

        /// <summary>Người chơi còn giữ chiêu lớn sẵn sàng (theo quan sát: chiêu lớn chưa thấy tung, hay đã hồi xong)</summary>
        bool DuelPlayerBigReady()
        {
            foreach (var s in MySkills)
            {
                if (s.Kind == "passive" || C.Skills[s.Id] <= 0 || !(s.Cd >= ArenaAi.BIG_CD) || s.Coef <= 0) continue;
                if (!duelSeen.TryGetValue(s.Id, out var at) || C.Clock >= at + s.Cd * (1 - Player.St.Cdr)) return true;
            }
            return false;
        }

        /// <summary>Dựng bộ não lúc vào trận (StartDuel gọi sau khi có Duel và đấu thủ)</summary>
        void DuelBrainNew(Actor m)
        {
            var d = Duel; var ai = ArenaAi.TIERS[d.Tier];
            duelBrain = new PcState { Kit = FoeSkills(m), Cds = d.Cds, Knack = ai.Knack };
            duelTalkRng = new Rng(Js.ToInt32(C.Clock * 1000) ^ 0x51ab7a1); if (dm == null) dm = PkNew(m, d.Char); dm.Rng = new Rng(Js.ToInt32(C.Clock * 1000) ^ 0x2c9e33);
            duelSeen.Clear(); duelSeenPend = pend; duelSeenPots = 0; duelStill = 0; duelPx = Player.X; duelPy = Player.Y;
            duelFreeAt = -99; duelWasHeld = false; duelCtrl = null; duelComboUntil = -1; duelMoveTo = null; duelStrafeAt = 0;
            duelTalkAt = 0; duelSitAt.Clear(); duelRecent.Clear(); duelDodged = null; duelDodgeAt = -1; duelRunT = 0; duelResetUntil = 0; duelThreatT = 0;
            d.Stamina = ArenaAi.STAMINA;
            // Võ Tông lên đài với ô tụ khí đầy như người chơi vận sẵn trước khi lên đài (người chơi giữ ô khi đổi map) [Đ]
            dm.ChainT = 0; dm.ChainTier = 0; dm.LastLink = null; dm.Qi = PkQiMax(dm, duelBrain); dm.Chain = null; dm.ChainSeen.Clear();
        }

        /* ---------------- Việc mỗi nhịp không tốn lượt (TickDuel gọi, kể cả lúc đấu thủ bị choáng) ---------------- */

        /// <summary>
        /// Hồi chiêu, nội lực, máu hồi dần, thể lực khinh công, cú khinh công đang bay, quan sát người chơi, bơm máu và nội lực, câu nói.
        /// Chạy cả lúc đấu thủ choáng (người chơi cũng hồi chiêu và uống được thuốc khi choáng)
        /// </summary>
        void FoeAlways(Actor m, double dt)
        {
            var d = Duel; var s = duelBrain; var p = Player; if (s == null) return;
            var ai = ArenaAi.TIERS[d.Tier];
            if (d.BubbleT > 0) { d.BubbleT -= dt; if (d.BubbleT <= 0) d.Bubble = null; }
            if (d.Wait > 0)
            {
                // Đếm ngược: nói câu vào trận
                if (d.Wait < Arena.READY - 0.8 && !duelSitAt.ContainsKey("vao")) FoeSay("vao", null, true);
                return;
            }
            CdTick(s.Cds, CastHold(m), dt);
            s.Think -= dt; d.FoePotCd -= dt; d.FoeMpCd -= dt; d.LeapCd -= dt; if (dm.ChainT > 0) dm.ChainT -= dt;
            d.Stamina = Math.Min(ArenaAi.STAMINA, d.Stamina + Jx2Combat.STAMINA_REGEN_FIGHT * dt);
            // Hồi máu, nội lực như người chơi (hồi gốc cộng phần trăm của bình đang hồi dần)
            m.Hp = Math.Min(m.St.HpMax, m.Hp + (m.St.HpRegen + m.St.HpMax * Mod(m, ModK.HpRegenP)) * dt);
            m.Mp = Math.Min(m.St.MpMax, m.Mp + (m.St.MpRegen + m.St.MpMax * Mod(m, ModK.MpRegenP)) * dt);
            if (d.Leap != null) FoeLeapStep(m, dt);
            // Quan sát người chơi: chiêu vừa tung, đứng yên, đang chạy xa
            if (pend != null && !ReferenceEquals(pend, duelSeenPend)) { duelSeenPend = pend; if (pend.Sd != null && pend.Sd.Cd > 0) duelSeen[pend.Sd.Id] = C.Clock; }
            if (pend == null) duelSeenPend = null;
            if (Math.Abs(p.X - duelPx) < 0.01 && Math.Abs(p.Y - duelPy) < 0.01 && p.State != "move" && p.State != "leap") duelStill += dt; else duelStill = 0;
            duelPx = p.X; duelPy = p.Y;
            double dist = Dist(m.X, m.Y, p.X, p.Y);
            if (s.PrevD > 0) s.Run = s.Run * 0.7 + (dist - s.PrevD) / dt * 0.3;
            s.PrevD = dist;
            duelRunT = s.Run > 2 && dist > 5 ? duelRunT + dt : 0;
            bool held = m.Buffs.Exists(b => !b.Good && (b.Stun == true || b.Root == true));
            if (duelWasHeld && !held) duelFreeAt = C.Clock;
            duelWasHeld = held;
            // Khống chế vừa tung có dính không: dính thì mở (hay nối dài) chuỗi combo
            if (duelCtrl != null)
            {
                bool hit = p.Buffs.Exists(b => b.Id == duelCtrl.Id && !b.Good && Ctrl(b));
                if (hit)
                {
                    bool open = duelComboUntil < C.Clock;
                    duelComboUntil = C.Clock + HeldLeft(p) + ArenaAi.COMBO_GRACE;
                    if (open) FoeSay("combo", duelCtrl.Name);
                    duelCtrl = null;
                }
                else if (C.Clock > duelCtrlBy) duelCtrl = null;
            }
            if (duelComboUntil >= 0 && C.Clock <= duelComboUntil && HeldLeft(p) > 0) duelComboUntil = Math.Max(duelComboUntil, C.Clock + HeldLeft(p) + ArenaAi.COMBO_GRACE);
            // Né được thật (không mất máu sau 1 giây) thì cà khịa
            if (duelDodgeAt >= 0 && C.Clock >= duelDodgeAt) { if (m.Hp >= duelDodgeHp - 1e-6 && duelDodged != null) FoeSay("ne", duelDodged); duelDodgeAt = -1; duelDodged = null; }
            // Người chơi uống bình
            if (d.Pots > duelSeenPots) { duelSeenPots = d.Pots; FoeSay("binh_ng"); }
            if (duelRunT > 1.5) FoeSay("chay");
            double hpF = m.Hp / m.St.HpMax, hpP = p.Hp / Math.Max(1, p.St.HpMax);
            if (hpF < 0.25) FoeSay("sap_thua");
            if (hpP < 0.25 && p.Hp > 0) FoeSay("sap_thang");
            if (d.T < 15 && hpF > hpP + 0.1) FoeSay("het_gio");
            FoePots(m, ai, dist);
        }

        /// <summary>
        /// Bơm máu như người chơi: cùng bậc bình người chơi mang, cùng số bình tối đa mỗi trận, cùng thời gian hồi bình, hồi ngay phần Now và
        /// hồi dần phần Hot như UsePot. Uống khi máu dưới ngưỡng của hạng; dưới ngưỡng cao hơn khi vừa thoát khống chế, đang dính khống
        /// chế, hay người chơi giữ chiêu lớn sẵn sàng ở gần. Bình cuối để dành tới khi máu thấp hơn. Nội lực dưới MP_POT_AT thì uống bình nội lực
        /// </summary>
        void FoePots(Actor m, ArenaSkill ai, double dist)
        {
            var d = Duel;
            if (d.FoePotT >= 0 && d.FoePots < Arena.POTS && d.FoePotCd <= 0)
            {
                double hp = m.Hp / m.St.HpMax;
                bool danger = C.Clock - duelFreeAt < 1.2 || HeldLeft(m) > 0 || (ai.Read && dist < 7 && DuelPlayerBigReady());
                double at = danger ? ai.PotHi : ai.PotAt; if (d.FoePots == Arena.POTS - 1) at -= 0.1;
                if (hp < at) { FoeDrink(m, "hp", d.FoePotT); d.FoePots++; FoeSay("binh_toi"); }
            }
            if (d.FoeMpT >= 0 && d.FoeMpCd <= 0 && m.St.MpMax > 0 && m.Mp < m.St.MpMax * ArenaAi.MP_POT_AT) FoeDrink(m, "mp", d.FoeMpT);
        }

        /// <summary>Đấu thủ uống một bình bậc t như UsePot của người chơi (không trừ bình trong túi người chơi)</summary>
        void FoeDrink(Actor m, string k, int t)
        {
            var d = Duel; bool hp = k == "hp"; var pd = Economy.POTS[k][t]; double max = hp ? m.St.HpMax : m.St.MpMax; var a = Economy.PotAmount(pd, max);
            if (hp) { double heal = Math.Min(max - m.Hp, a.Now); m.Hp += heal; d.FoePotCd = pd.Cd; Emit(new HealEvent { X = m.X, Y = m.Y, V = Js.Round(heal) }); Log(d.Name + " uống " + pd.Name + ".", "bad"); }
            else { m.Mp = Math.Min(max, m.Mp + a.Now); d.FoeMpCd = pd.Cd; }
            if (pd.Cleanse == true && m.Buffs.Exists(b => !b.Good)) m.Buffs = m.Buffs.FindAll(b => b.Good);
            if (Tr(a.Hot) || Tr(pd.Dr) || Tr(pd.Haste))
                AddBuff(m, new Buff { Id = "thuoc-" + k, Name = pd.Name, T = Economy.POT_HOT, Dur = Economy.POT_HOT, Good = true, HpRegenP = hp ? a.Hot / Economy.POT_HOT / max : (double?)null, MpRegenP = hp ? (double?)null : a.Hot / Economy.POT_HOT / max, Dr = pd.Dr, Haste = pd.Haste, Color = hp ? "#ff7a6a" : "#7ab8ff" });
        }

        /* ---------------- Khinh công của đấu thủ (đúng số Skills.QG_* của người chơi) ---------------- */

        /// <summary>Đấu thủ khinh công được không: như CanLeap của người chơi (giãn cách, thể lực, choáng, trói, phong khinh công, đang ra đòn)</summary>
        bool FoeCanLeap(Actor m)
        {
            var d = Duel; if (d.Leap != null || d.LeapCd > 0 || m.State == "cast" || d.Stamina < Jx2Combat.QG_STAMINA) return false;
            foreach (var b in m.Buffs) if (b.Stun == true || b.Root == true || b.NoQg == true) return false;
            return true;
        }

        /// <summary>Nhảy tới (x, y) như LeapNow của người chơi: tối đa QG_RANGE ô, dừng trước ô chặn; true là đã nhảy</summary>
        bool FoeLeapTo(Actor m, double x, double y)
        {
            if (!FoeCanLeap(m)) return false;
            var d = Duel; double dx = x - m.X, dy = y - m.Y, dd = JsMath.Hypot(dx, dy);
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
            var s = duelBrain; s.SideTo = null; s.DodgeTo = null; duelMoveTo = null;
            d.Stamina -= Jx2Combat.QG_STAMINA; d.Leaps++;
            return true;
        }

        /// <summary>Một nhịp khinh công: đứng QG_RISE giây, bay đều tới mốc Move, cứng người tới mốc Dur; dính khống chế vẫn bay hết cú</summary>
        void FoeLeapStep(Actor m, double dt)
        {
            var d = Duel; var l = d.Leap;
            l.T += dt; m.State = "leap";
            double k = l.Move > Skills.QG_RISE ? Math.Max(0, Math.Min(1, (l.T - Skills.QG_RISE) / (l.Move - Skills.QG_RISE))) : 1;
            m.X = l.X0 + (l.X1 - l.X0) * k; m.Y = l.Y0 + (l.Y1 - l.Y0) * k;
            if (l.T < l.Dur - 1e-9) return;
            d.Leap = null; m.State = "idle"; m.StateT = 0; d.LeapCd = Skills.QG_CD;
        }

        /// <summary>Điểm đáp có nằm trong vùng chiêu đang chạy của người chơi không (đừng nhảy vào giữa vùng)</summary>
        bool InMyZone(double x, double y)
        {
            foreach (var z in Zones) if (z.Owner == Player.Id && z.T < z.Dur && !z.Follow.HasValue && Dist(x, y, z.X, z.Y) < z.R + 0.4) return true;
            return false;
        }

        /// <summary>Vùng có khống chế (choáng, trói, chậm, ngủ) đáng sợ hơn vùng chỉ có sát thương</summary>
        static bool ZoneScary(Zone z) => z.Skill != null && (Ctrl(z.Skill.Debuff) || z.Skill.Debuff2 != null);

        /// <summary>Vùng chiêu gây sát thương của người chơi đang phủ chỗ (x, y) và còn chạy quá 0,8 giây; null là không có</summary>
        Zone HurtZoneAt(double x, double y, double pad = 0)
        {
            foreach (var z in Zones)
                if (z.Owner == Player.Id && z.T >= -0.3 && z.Dur - z.T > 0.8 && !z.Follow.HasValue && !z.Wall && !z.Trap && z.Coef > 0 && Dist(x, y, z.X, z.Y) < z.R + pad) return z;
            return null;
        }

        /// <summary>Đường thẳng từ đấu thủ tới người chơi đi xuyên vùng chiêu gây sát thương của người chơi (cận chiến đừng lao vào giữa vùng)</summary>
        bool PathThroughZone(Actor m, bool ranged = true)
        {
            var p = Player;
            foreach (var z in Zones)
            {
                if (z.Owner != p.Id || z.T < -0.3 || z.Dur - z.T <= 0.8 || z.Follow.HasValue || z.Wall || (z.Coef <= 0 && !z.Trap)) continue;
                // Cận chiến đi xuyên vùng sát thương thường (như FoeLeaveZone), chỉ tránh vùng có khống chế và bẫy
                if (!ranged && !z.Trap && !ZoneScary(z)) continue;
                double dx = p.X - m.X, dy = p.Y - m.Y, l2 = dx * dx + dy * dy; if (l2 < 1e-6) continue;
                double u = Math.Max(0, Math.Min(1, ((z.X - m.X) * dx + (z.Y - m.Y) * dy) / l2));
                if (Dist(m.X + dx * u, m.Y + dy * u, z.X, z.Y) < z.R + 0.3) return true;
            }
            return false;
        }

        /// <summary>
        /// Đang đứng trong vùng chiêu gây sát thương của người chơi (vùng còn chạy lâu): ra khỏi vùng theo hướng ra xa tâm, xa quá thì khinh
        /// công; người giỏi không đứng chịu từng nhịp vùng. true là đã đặt đường ra
        /// </summary>
        bool FoeLeaveZone(Actor m, ArenaSkill ai, double dt, bool ranged)
        {
            var z = HurtZoneAt(m.X, m.Y, m.R); if (z == null || HasRoot(m)) return false;
            // Vòng 4 (bộ não chung): cận chiến giỏi đứng trong vùng sát thương thường mà đánh tiếp (ra vào vùng mãi là mất hết lượt đánh, đo được
            // Võ Đang Tục Gia đi qua lại 14 giây không ra đòn); chỉ ra khi vùng có khống chế hay máu đã dưới nửa
            if (!ranged && !ZoneScary(z) && m.Hp > m.St.HpMax * 0.5) return false;
            double dd = Dist(m.X, m.Y, z.X, z.Y), ux = dd > 0.05 ? (m.X - z.X) / dd : JsMath.Cos(m.Dir + Math.PI), uy = dd > 0.05 ? (m.Y - z.Y) / dd : JsMath.Sin(m.Dir + Math.PI);
            foreach (double turn in DODGE_TURNS)
            {
                double c = JsMath.Cos(turn), sn = JsMath.Sin(turn), vx = ux * c - uy * sn, vy = ux * sn + uy * c, go = z.R + m.R + 0.6 - dd * Math.Cos(turn);
                var to = PathFind.NearestFree(Map, new Pt(z.X + vx * (z.R + m.R + 0.6), z.Y + vy * (z.R + m.R + 0.6)));
                if (to == null || HurtZoneAt(to.X, to.Y) != null) continue;
                if (go > 2.5 && duelRng.Next() < ai.Leap && FoeLeapTo(m, to.X, to.Y)) return true;
                if (!ClearLine(m.X, m.Y, to.X, to.Y)) continue;
                duelMoveTo = to; duelMoveT = 1.6; Step(m, to.X, to.Y, dt); return true;
            }
            return false;
        }

        /// <summary>Hướng thoát xa người chơi: thử lệch quanh hướng ngược người chơi, lấy chỗ đi xa được nhất, tránh vùng chiêu</summary>
        Pt FoeAway(Actor m, double reach)
        {
            var p = Player; double a0 = JsMath.Atan2(m.Y - p.Y, m.X - p.X); Pt best = null; double bs = -1;
            foreach (double turn in new[] { 0.0, 0.5, -0.5, 1.0, -1.0, 1.5, -1.5 })
            {
                double a = a0 + turn + duelRng.Range(-0.15, 0.15);
                var to = PathFind.NearestFree(Map, new Pt(m.X + JsMath.Cos(a) * reach, m.Y + JsMath.Sin(a) * reach));
                if (to == null || InMyZone(to.X, to.Y)) continue;
                double sc = Dist(to.X, to.Y, p.X, p.Y) - Math.Abs(turn) * 0.8;
                if (sc > bs) { bs = sc; best = to; }
            }
            return best;
        }

        /* ---------------- Chọn chiêu ---------------- */

        /// <summary>
        /// Chọn chiêu như người PK giỏi (docs/thiet-ke/loi-dai-ai.md mục 2.2): buff giữ lâu khi thiếu, hộ thân khi nguy, hồi máu khi máu thấp;
        /// chiêu đánh chấm điểm theo sát thương, tầm, mở combo bằng khống chế khi còn chiêu nối, dồn chiêu lớn khi khống chế đã dính và còn
        /// đủ lâu, để dành chiêu lớn khi chưa khống chế, chen chiêu nhanh khi người chơi vận chiêu dài, chiêu nhắm đất khi người chơi đứng
        /// yên, dồn lúc chiêu lớn của người chơi còn hồi, áp sát khi cần. Đòn thường so với chiêu tốt nhất. Trả null khi chưa có gì dùng được
        /// </summary>
        SkillDef DuelPick(Actor m, PcState s, ArenaSkill ai, double dist, bool ranged)
        {
            var p = Player; bool clear = ClearLine(m.X, m.Y, p.X, p.Y, 0.05), rooted = HasRoot(m), flee = s.Run > GiangHo.PK_FLEE_V;
            double heldLeft = HeldLeft(p), hp = m.Hp / m.St.HpMax;
            bool combo = duelComboUntil >= C.Clock, still = duelStill > ArenaAi.STILL;
            // Võ Tông: chuỗi tụ khí như auto của người chơi (Game.Duel.Kit.cs)
            var qp = PkQiPick(m, dm, s, p, dist); if (qp != null) return qp;
            var basic = PcBasic(s); double topRate = basic != null ? DuelRate(m, basic, still) : 0, far = basic != null ? PvpReach(basic) : 0;
            bool dmgReady = false, openerReady = false;
            foreach (var sk in s.Kit)
            {
                if (!Tr(sk.Cd) || s.Cds[sk.Id] > 0 || m.Mp < FoeMp(m, sk) || sk.Gather || sk.Trap || sk.Kind == "summon" || sk.Toggle || sk.Sit || !PkQiOk(dm, sk)) continue;
                if (sk.Kind == "buff")
                {
                    if (sk.Buff == null || m.Buffs.Exists(b => b.Id == sk.Id)) continue;
                    // Hộ thân để dành cho lúc nguy; buff giữ lâu bật ngay khi thiếu
                    if (!DuelGuard(sk) || hp < 0.6 || (p.State == "cast" && pend != null && !pend.Fired && pend.Sd != null && pend.Sd.Cd >= ArenaAi.BIG_CD && dist < 8)) return sk;
                    continue;
                }
                if (sk.Kind == "heal") { if (hp < 0.55) return sk; continue; }
                topRate = Math.Max(topRate, DuelRate(m, sk, still));
                if (sk.Kind != "dash") far = Math.Max(far, PvpReach(sk));
                if (sk.Coef > 0 && !Ctrl(sk.Debuff)) dmgReady = true;
                if (DuelOpener(m, sk)) openerReady = true;
            }
            bool gap = dist > (ranged ? far + 1 : Arena.RUSH_FROM);
            bool myLong = ai.Read && p.State == "cast" && p.CastDur >= ArenaAi.LONG_CAST && p.StateT < p.CastDur * 0.6;
            bool myBigDown = ai.Read && !DuelPlayerBigReady();
            SkillDef best = null; double bs = double.MinValue;
            foreach (var sk in s.Kit)
            {
                if (!Tr(sk.Cd) || s.Cds[sk.Id] > 0 || m.Mp < FoeMp(m, sk) || sk.Kind == "buff" || sk.Kind == "heal" || sk.Gather || !PkQiOk(dm, sk)) continue;
                // Bẫy: điểm riêng (đặt trên đường người chơi áp sát, đuổi theo)
                if (sk.Trap) { double ts = DuelTrapScore(m, s, sk, dist); if (ts > 0) { ts += duelRng.Next() * 0.2; if (ts > bs) { bs = ts; best = sk; } } continue; }
                // Gọi thú: khi chưa có thú (hết giờ, bị hạ) thì gọi trước, thú gánh đòn và cắn người chơi
                if (sk.Kind == "summon") { if (dm.Pets.Count == 0) { double ps = 1.3 + duelRng.Next() * 0.2; if (ps > bs) { bs = ps; best = sk; } } continue; }
                bool dash = sk.Kind == "dash", isCtrl = Ctrl(sk.Debuff), opener = DuelOpener(m, sk) && !p.Buffs.Exists(b => b.Id == sk.Id);
                double rate = DuelRate(m, sk, still), k = topRate > 0 ? Math.Min(1, rate / topRate) : 0, reach = PvpReach(sk), cast = CastDur(m, sk), hit = cast * (sk.Impact ?? 0.45);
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
                sc += duelRng.Next() * 0.2;
                if (sc > bs) { bs = sc; best = sk; }
            }
            if (basic != null && 0.4 + 0.9 * (topRate > 0 ? Math.Min(1, DuelRate(m, basic, still) / topRate) : 1) + (dist <= PvpReach(basic) && clear ? 0.6 : -0.4) + duelRng.Next() * 0.2 > bs) best = basic;
            return best;
        }

        /// <summary>
        /// Sát thương một lần tung chia giây ra đòn: hệ số × tổng nhịp × số mũi (đạn) × số lần đánh của vùng (vùng đứng yên chỉ tính tối đa 5
        /// nhịp vì người chơi đi ra, trừ khi người chơi đang đứng yên) chia thời gian ra đòn của đấu thủ
        /// </summary>
        double DuelRate(Actor m, SkillDef sk, bool still)
        {
            double v = sk.Coef; if (sk.Beats != null) { double k = 0; foreach (var b in sk.Beats) k += b.K; v *= k; }
            if (sk.Kind == "bolt") v *= sk.Count ?? 1;
            if (Tr(sk.Ticks)) v *= sk.Swords.HasValue ? sk.Ticks.Value * sk.Swords.Value : Math.Min(sk.Ticks.Value, still ? sk.Ticks.Value : 5);
            return Math.Max(0, v) / Math.Max(0.4, CastDur(m, sk));
        }

        /// <summary>
        /// Điểm chọn chiêu đặt bẫy: bẫy chưa đủ số, người chơi trong 2 tới 7 ô (đặt trên đường người chơi sẽ đi qua để áp sát hay đuổi theo),
        /// người chơi cận chiến hay đang lao vào thì cao hơn; âm là chưa nên đặt
        /// </summary>
        double DuelTrapScore(Actor m, PcState s, SkillDef sk, double dist)
        {
            int max = Math.Max(1, (int)Math.Round(sk.Count ?? 1)); if (PkTraps(m, sk.Id) >= max) return -1;
            if (dist < 1.5 || dist > 7) return -1;
            int all = 0; foreach (var z in Zones) if (z.Trap && z.Owner == m.Id) all++;
            return (all == 0 ? 2.0 : 1.4) + (PlayerReach() < 3.5 ? 0.3 : 0) + (s.Run < -0.5 ? 0.3 : 0);
        }

        /// <summary>Chiêu mở combo: có khống chế (choáng, trói, chậm) và ra đòn nhanh (tới 1,2 giây); chiêu vận dài có làm chậm không tính</summary>
        bool DuelOpener(Actor m, SkillDef sk) => Ctrl(sk.Debuff) && CastDur(m, sk) <= 1.2;

        /* ---------------- Ra đòn, di chuyển ---------------- */

        /// <summary>Bắt đầu ra đòn sk nhắm người chơi: hồi chiêu, nội lực, trạng thái như người chơi; đếm lượt cho renderer phát động tác</summary>
        void FoeCast(Actor m, PcState s, SkillDef sk, double dist, double dt)
        {
            var d = Duel; var p = Player;
            s.SideTo = null; duelMoveTo = null; m.Path = new List<Pt>();
            bool self = Skills.SelfCast(sk) && sk.Kind != "nova";
            if (!self || dist > 0.05) m.Dir = JsMath.Atan2(p.Y - m.Y, p.X - m.X);
            // Lần đầu của chiêu tàng hình hai bước: không tốn nội lực, không hồi chiêu như người chơi (Game.Cast)
            bool hide = PkStealthFirst(m, sk); dm.HideNext = hide;
            if (Tr(sk.Cd) && !hide) s.Cds[sk.Id] = sk.Cd * (1 - m.St.Cdr);
            if (!hide) m.Mp = Math.Max(0, m.Mp - FoeMp(m, sk));
            m.State = "cast"; m.StateT = 0; m.CastDur = CastDur(m, sk); m.Tele = 0; m.CastId = sk.Id;
            // Đang tàng hình mà ra đòn chiêu khác (không phải Tàn Ảnh Thích): hiện ra, chiêu tàng hình vào hồi chiêu như đã dùng hết [Đ] (bản người
            // chơi chưa tính hồi chiêu khi hiện ra kiểu này, đấu thủ không lợi dụng để tàng hình lại ngay)
            if (Hidden(m) && !Tr(sk.Stealth)) foreach (var k2 in s.Kit) if (Tr(k2.Stealth) && Tr(k2.Cd) && m.Buffs.Exists(b => b.Id == k2.Id + ":an")) s.Cds[k2.Id] = k2.Cd * (1 - m.St.Cdr);
            PkQiCast(dm, sk, m.CastDur); PkUnhide(m);
            PkPlanCast(dm, sk, C.Clock + m.CastDur * (sk.Impact ?? 0.45) + (sk.Kind == "bolt" ? dist / Skills.ProjV(sk) : 0) + 0.5);
            double tx = p.X, ty = p.Y;
            if (sk.Kind == "blast")
            {
                // Đón đầu chỗ người chơi sẽ tới lúc chiêu nổ, không quá tầm chiêu (tay nghề càng cao càng đón trúng)
                double lead = m.CastDur * (sk.Impact ?? 0.45) * s.Knack / dt;
                tx += (p.X - p.Px) * lead; ty += (p.Y - p.Py) * lead;
                double dd = Dist(m.X, m.Y, tx, ty), max = sk.Range + 1;
                if (dd > max) { tx = m.X + (tx - m.X) / dd * max; ty = m.Y + (ty - m.Y) / dd * max; }
            }
            // Lên tầng chiêu và hiệu ứng xấu có xác suất gieo một lần mỗi lần tung như người chơi (Game.Cast: SkillUp.P cộng Tier2, Tier3;
            // Debuff.Chance); trước 26/12/2026 hiệu ứng xấu có xác suất của đấu thủ luôn dính, còn tầng thì không bao giờ lên
            var fire = FoeRoll(m, sk);
            s.Pend = fire; s.PendVs = true; s.PendT = p.Id; s.PendX = tx; s.PendY = ty; s.CastN++; s.CastId = sk.Id; s.RushLeft = 0;
            d.CastN++; d.CastId = sk.Id; d.Pend = fire; d.PendX = tx; d.PendY = ty;
            if (sk.Rush && dist > 1.05)
            {
                double go = Math.Min(sk.Range, dist - 1);
                s.Rx = (p.X - m.X) / dist; s.Ry = (p.Y - m.Y) / dist; s.RushLeft = go; s.RushV = go / Math.Max(0.05, m.CastDur * (sk.Impact ?? 0.45));
            }
            if (Ctrl(fire.Debuff)) { duelCtrl = sk; duelCtrlBy = C.Clock + m.CastDur * (sk.Impact ?? 0.45) + (sk.Kind == "bolt" ? dist / Skills.ProjV(sk) : 0) + 0.4; }
            if (Tr(sk.Cd)) Log(m.Name + " tung " + sk.Name + ".", "bad");
        }

        /// <summary>
        /// Bản chiêu phát ở lần tung này: gieo lên tầng (tầng 3 trước rồi tầng 2) theo cấp chiêu và Tier2, Tier3 của đấu thủ, áp hệ số, hiệu
        /// ứng xấu, cộng thẳng, đẩy lùi của tầng (đòn nhiều nhịp chỉ nhịp cuối được nhân K của tầng); rồi gieo xác suất hiệu ứng xấu, trượt thì
        /// lần này không có hiệu ứng xấu
        /// </summary>
        SkillDef FoeRoll(Actor m, SkillDef sk)
        {
            var rng = dm.Rng; var u = sk;
            if (sk.Ups != null && sk.Ups.Length > 0)
            {
                double lv = dm.Lv.TryGetValue(sk.Id, out var l) ? l : 1;
                double c3 = sk.Ups.Length > 1 ? sk.Ups[1].At(lv) + m.St.Tier3 : 0, c2 = sk.Ups[0].At(lv) + m.St.Tier2;
                SkillUp up = c3 > 0 && rng.Chance(c3) ? sk.Ups[1] : c2 > 0 && rng.Chance(c2) ? sk.Ups[0] : null;
                if (up != null)
                {
                    u = sk.CloneDef(); double f = up.K;
                    if (!up.All && sk.Beats != null && sk.Beats.Length > 1) { double tot = 0; foreach (var b in sk.Beats) tot += b.K; double last = sk.Beats[sk.Beats.Length - 1].K; f = tot > 0 ? 1 + (up.K - 1) * last / tot : up.K; }
                    u.Coef = sk.Coef * f; u.Debuff = UpDebuff(sk.Debuff, up.Debuff);
                    if (up.Flat > 0) u.Flat = (u.Flat ?? 0) + up.Flat;
                    if (up.Push > 0) u.Push = Math.Max(u.Push ?? 0, up.Push);
                    if (up.MaxAtk) u.MaxAtk = true;
                    if (up.DefAdd > 0) u.DefAdd = (u.DefAdd ?? 0) + up.DefAdd;
                    if (up.WpnMul > 0 && Tr(u.WpnK)) u.WpnK = u.WpnK.Value * up.WpnMul;
                    if (up.AttrK != null) { var ak = new JsMap<double>(); if (u.AttrK != null) foreach (var e in u.AttrK) ak[e.Key] = e.Value; foreach (var e in up.AttrK) ak[e.Key] = (ak.TryGet(e.Key, out var o0) ? o0 : 0) + e.Value; u.AttrK = ak; }
                    if (up.Buff != null && u.Buff != null) u.Buff = UpBuff(u.Buff, up.Buff);
                }
            }
            if (Tr(u.Debuff?.Chance) && !rng.Chance(Math.Min(1, u.Debuff.Chance.Value))) { if (ReferenceEquals(u, sk)) u = sk.CloneDef(); u.Debuff = null; }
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
        /// Giữa hai chiêu: cận chiến bám theo người chơi trong tầm đòn thường (có lúc bước ngang); đánh xa giữ dải tầm: người chơi áp vào thì
        /// lùi chếch (hit & run), ra xa quá thì tiến lại, trong dải thì có lúc đi ngang vòng quanh người chơi thay vì đứng làm bia
        /// </summary>
        void FoeMove(Actor m, PcState s, ArenaSkill ai, double dist, bool ranged, double dt)
        {
            var p = Player; var basic = PcBasic(s);
            if (duelMoveTo != null)
            {
                duelMoveT -= dt;
                if (duelMoveT > 0 && Dist(m.X, m.Y, duelMoveTo.X, duelMoveTo.Y) > 0.08 && Step(m, duelMoveTo.X, duelMoveTo.Y, dt)) return;
                duelMoveTo = null; if (m.State == "move") { m.State = "idle"; m.StateT = 0; }
            }
            if (!ranged)
            {
                double keep = (dm?.Plan?.Keep ?? 0) > 0 ? dm.Plan.Keep : Math.Max(1, (basic?.Range ?? 1.5) * 0.85);
                if (dist > keep + 0.3 || !ClearLine(m.X, m.Y, p.X, p.Y, 0.05)) { PcChase(m, s, p, keep, dt); return; }
                // Trong tầm, đang nghĩ: có lúc bước ngang một đoạn ngắn quanh người chơi (khó bị đặt chiêu vùng trúng)
                if (C.Clock >= duelStrafeAt && s.Think > 0.35) { duelStrafeAt = C.Clock + ArenaAi.STRAFE_EVERY; if (duelRng.Next() < ai.Strafe * 0.5 && FoeStrafe(m, keep, 0.9)) return; }
                if (m.State == "move") { m.State = "idle"; m.StateT = 0; m.Path = new List<Pt>(); }
                return;
            }
            // Chỉ né tầm cận chiến của người chơi: người chơi cũng đánh xa thì lùi ra xa chẳng ích gì, đứng trong tầm mình mà đánh
            double reachP = PlayerReach(), near = reachP < 3.5 ? Math.Max(ArenaAi.NEAR_MIN, reachP + 1.5) : ArenaAi.NEAR_MIN, far = Math.Max(PcFar(s), FoeReachNow(m, s));
            if (far < near + 1) far = near + 1;
            // Vòng 3: chỉ lùi khi người chơi cận chiến đang áp vào (khoảng cách đang giảm) hay đã sát dưới 2 ô; đứng trong tầm mình thì đứng đánh
            if (dist < near && (dist < 2 || s.Run < -0.5))
            {
                // Bị áp sát: lùi chếch ra xa (đánh xong lùi, thả diều)
                var to = FoeAway(m, Math.Min(4, near - dist + 1.5));
                if (to != null) { duelMoveTo = to; duelMoveT = 1.6; Step(m, to.X, to.Y, dt); return; }
            }
            if (dist > far || !ClearLine(m.X, m.Y, p.X, p.Y, 0.05)) { PcChase(m, s, p, far * 0.9, dt); return; }
            if (C.Clock >= duelStrafeAt) { duelStrafeAt = C.Clock + ArenaAi.STRAFE_EVERY; if (duelRng.Next() < ai.Strafe && FoeStrafe(m, dist, ArenaAi.STRAFE_STEP)) return; }
            if (m.State == "move") { m.State = "idle"; m.StateT = 0; m.Path = new List<Pt>(); }
        }

        /// <summary>Tầm xa nhất trong các chiêu đánh của đấu thủ dùng được ngay hay sắp hồi xong (dưới 1 giây): đứng trong tầm đó thì khỏi tiến lại</summary>
        double FoeReachNow(Actor m, PcState s)
        {
            double r = 0;
            foreach (var sk in s.Kit) if (sk.Coef > 0 && sk.Kind != "dash" && s.Cds[sk.Id] < 1 && m.Mp >= FoeMp(m, sk)) r = Math.Max(r, PvpReach(sk));
            return Math.Min(ArenaAi.FAR_MAX, r * 0.95);
        }

        /// <summary>Tầm đòn thường của người chơi (chiêu không hồi chiêu xa nhất đã học), để đấu thủ đánh xa đứng ngoài tầm đó</summary>
        double PlayerReach()
        {
            double r = 1.5;
            foreach (var sk in MySkills) if (C.Skills[sk.Id] > 0 && !Tr(sk.Cd) && sk.Coef > 0 && sk.Kind != "passive") r = Math.Max(r, sk.Range);
            return Math.Min(r, 6);
        }

        /// <summary>Mép ngoài dải tầm của đấu thủ đánh xa: tầm của chiêu mạnh nhất (DuelPrefRange), tối đa FAR_MAX</summary>
        double PcFar(PcState s) { var m = Mobs.Find(x => x.Id == Duel.MobId); return Math.Min(ArenaAi.FAR_MAX, Math.Max(3.5, m != null ? DuelPrefRange(m, s) : 3.5)); }

        /// <summary>Tầm nên đứng: 90% tầm ra đòn của chiêu đánh có sát thương mỗi giây cao nhất bộ (kể cả chiêu quanh thân, trừ lướt)</summary>
        double DuelPrefRange(Actor m, PcState s)
        {
            SkillDef best = null; double br = -1;
            foreach (var sk in s.Kit) { if (sk.Coef <= 0 || sk.Kind == "dash" || sk.Kind == "buff" || sk.Kind == "heal") continue; double r = DuelRate(m, sk, false); if (r > br) { br = r; best = sk; } }
            return best == null ? 1.5 : PvpReach(best) * 0.9;
        }

        /// <summary>Đi ngang vòng quanh người chơi một đoạn step ô, giữ khoảng cách r; true là đã đặt đích</summary>
        bool FoeStrafe(Actor m, double r, double step)
        {
            var p = Player; double a0 = JsMath.Atan2(m.Y - p.Y, m.X - p.X), da = step / Math.Max(1, r) * (duelRng.Next() < 0.5 ? 1 : -1);
            for (int k = 0; k < 2; k++, da = -da)
            {
                var to = PathFind.NearestFree(Map, new Pt(p.X + JsMath.Cos(a0 + da) * r, p.Y + JsMath.Sin(a0 + da) * r));
                if (to == null || InMyZone(to.X, to.Y) || !ClearLine(m.X, m.Y, to.X, to.Y)) continue;
                duelMoveTo = to; duelMoveT = 1.4; m.Path = new List<Pt>(); return true;
            }
            return false;
        }

        /* ---------------- Mỗi nhịp đấu thủ được hành động (TickMob gọi, không gọi khi đang choáng) ---------------- */

        void FoeTick(Actor m, double dt)
        {
            var d = Duel; var p = Player; if (d.Wait > 0 || d.Over != null) return;
            if (duelBrain == null) DuelBrainNew(m);
            var s = duelBrain; var ai = ArenaAi.TIERS[d.Tier];
            if (d.Leap != null) return;
            // Đang ngồi tấu khúc đàn (bộ não chung, Game.Pk.Song.cs): người đứng yên tới hết khúc; kế đánh muốn đổi khúc (ra chữ, hết số giây
            // của bước, đối thủ ra ngoài vùng khúc) thì Đoạn Thủy Tâm Pháp dừng khúc như người chơi, chưa hồi thì tấu tiếp
            if (dm.Song != null)
            {
                m.Target = p.Id;
                if (PkSongWantCut(dm))
                {
                    var cut = s.Kit.Find(k => k.Id == PkPlans.SONG_CUT);
                    if (cut != null && s.Cds[cut.Id] <= 0 && m.Mp >= FoeMp(m, cut)) { PkSongStop(m, dm); FoeCast(m, s, cut, Dist(m.X, m.Y, p.X, p.Y), dt); }
                }
                return;
            }
            if (m.State == "cast")
            {
                // Xung kích lao dần, chạm người chơi thì phát sớm; tới mốc Impact thì phát chiêu như người chơi
                bool arrived = s.Pend != null && s.RushLeft > 0 && PcRushStep(m, s, dt);
                if (s.Pend != null && (arrived || m.StateT >= m.CastDur * (s.Pend.Impact ?? 0.45)))
                {
                    var q = s.Pend; s.Pend = null; d.Pend = null; s.RushLeft = 0;
                    // Chiêu nhắm người như người chơi nhắm quái (Resolve lấy chỗ mục tiêu lúc phát): vùng nổ ở chỗ người chơi đang đứng lúc phát
                    if (q.Gather) PkGatherHit(dm, s, q);
                    else if (dm.HideNext && Tr(q.Stealth)) { dm.HideNext = false; PkStealth(m, q); }
                    else if (p.Hp > 0) FoeResolve(m, q, q.Kind == "blast" && !q.Trap ? p.X : s.PendX, q.Kind == "blast" && !q.Trap ? p.Y : s.PendY, true);
                }
                if (m.StateT < m.CastDur) return;
                m.State = "idle"; m.StateT = 0;
                var done = Skills.SKILL[m.CastId ?? ""];
                bool basicHit = done == null || !Tr(done.Cd);
                // Đang nối combo thì nghĩ ngắn; đòn thường nối nhau như người giữ phím; chiêu thường nghĩ theo hạng, lệch ngẫu nhiên
                s.Think = duelComboUntil >= C.Clock || HeldLeft(p) > 0 ? ai.ComboGap * (0.8 + 0.4 * duelRng.Next())
                    : basicHit ? ai.BasicGap * (0.7 + 0.6 * duelRng.Next()) : ai.Think * (0.7 + 0.6 * duelRng.Next());
            }
            else if (s.Pend != null) { s.Pend = null; d.Pend = null; s.RushLeft = 0; }
            double dist = Dist(m.X, m.Y, p.X, p.Y);
            m.Target = p.Id;
            // Đang lui ra chờ bình (sau cú khinh công thoát lúc máu thấp): giữ khoảng cách như phái đánh xa, không đuổi theo
            // Đánh xa thật sự: chiêu mạnh nhất của bộ (theo sát thương mỗi giây) đánh tới từ 3,5 ô; bộ mạnh nhờ chiêu quanh thân (Cầm tấu khúc)
            // thì đứng gần như cận chiến dù đòn thường bắn xa
            // Kế đánh của nhánh có khoảng cách muốn giữ (Cầm ngồi tấu trong vùng khúc) thì đứng như cận chiến ở khoảng đó
            bool resetting = C.Clock < duelResetUntil && HeldLeft(p) <= 0, ranged = (DuelRanged(m, s) && DuelPrefRange(m, s) >= 3.5 && !((dm.Plan?.Keep ?? 0) > 0)) || resetting;
            if (s.DodgeTo != null)
            {
                s.DodgeT -= dt;
                if (s.DodgeT > 0 && Dist(m.X, m.Y, s.DodgeTo.X, s.DodgeTo.Y) > 0.05 && Step(m, s.DodgeTo.X, s.DodgeTo.Y, dt)) return;
                s.DodgeTo = null; m.State = "idle"; m.StateT = 0;
            }
            s.DodgeCd -= dt;
            var threat = s.Threat;
            if (PcDodge(m, s, ranged, dist, dt))
            {
                duelMoveTo = null; d.Dodges++;
                duelDodged = ThreatName(threat); duelDodgeAt = C.Clock + 1.2; duelDodgeHp = m.Hp;
                return;
            }
            if (FoeEscape(m, s, ai, dist, ranged)) return;
            // Đứng trong vùng chiêu của người chơi: ra trước đã (hạng thấp phản ứng chậm hơn: chỉ ra khi đã nghĩ xong)
            if ((s.Think <= 0 || ai.Read) && FoeLeaveZone(m, ai, dt, ranged)) { d.Dodges++; return; }
            // Thấy chiêu sắp trúng và định né thì chưa ra đòn mới, nhưng chỉ chờ tối đa THREAT_WAIT giây
            bool wait = s.Threat != null && !s.Stay; duelThreatT = wait ? duelThreatT + dt : 0;
            if (s.Think > 0 || (wait && duelThreatT < THREAT_WAIT)) { FoeMove(m, s, ai, dist, ranged, dt); return; }
            // Đánh xa bị người chơi cận chiến dính sát (dưới 1,8 ô, không đang khống chế được người chơi): lùi ra trước rồi mới đánh (thả diều),
            // trừ khi còn chiêu khống chế ra nhanh để cắt đuôi
            if (ranged && dist < 1.8 && PlayerReach() < 3.5 && HeldLeft(p) <= 0.3 && !resetting && !s.Kit.Exists(k => DuelOpener(m, k) && s.Cds[k.Id] <= 0 && m.Mp >= FoeMp(m, k)))
            { FoeMove(m, s, ai, dist, ranged, dt); if (m.State == "move") return; }
            // Đang tàng hình vô địch (Tàn Ảnh): không ra đòn (ra đòn là hiện ra), chỉ giữ chỗ chờ kế đánh gọi Tàn Ảnh Thích
            if (Hidden(m) && m.Buffs.Exists(b => b.Inv == true)) { FoeMove(m, s, ai, dist, ranged, dt); return; }
            // Kế đánh theo nhánh trước (Data/PkPlan.cs), không có bước nào làm được thì chấm điểm chiêu chung
            var sk = PkPlanPick(m, dm, s, p, dist, k => s.Cds[k.Id] <= 0 && m.Mp >= FoeMp(m, k) && PkQiOk(dm, k) && (k.Kind != "summon" || dm.Pets.Count == 0))
                ?? DuelPick(m, s, ai, dist, ranged);
            if (sk == null) { FoeMove(m, s, ai, dist, ranged, dt); return; }
            bool nova = sk.Kind == "nova", self = (Skills.SelfCast(sk) && !nova) || PkStealthFirst(m, sk);
            if (!self && (dist > PvpReach(sk) || !ClearLine(m.X, m.Y, p.X, p.Y, 0.05)))
            {
                if (resetting || (HeldLeft(p) <= 0 && PathThroughZone(m, ranged))) { FoeMove(m, s, ai, dist, ranged, dt); return; }
                if (FoeLeapIn(m, s, ai, dist, ranged, dt)) return;
                PcChase(m, s, p, Math.Max(1, (nova ? sk.Radius * 0.8 : sk.Range) * 0.85), dt); return;
            }
            FoeCast(m, s, sk, dist, dt);
        }

        /// <summary>Tên chiêu của mối nguy vừa né (vùng, chiêu đang niệm, đạn), để câu cà khịa nhắc đúng chiêu</summary>
        string ThreatName(object t)
        {
            if (t is Zone z) return z.Skill?.Name;
            if (t is Pending q) return q.Sd?.Name;
            if (t is Projectile pr) return pr.Skill?.Name;
            return pend?.Sd?.Name;
        }

        /// <summary>
        /// Thoát hiểm bằng khinh công: đấu thủ đánh xa bị áp sát dưới ESCAPE ô; hay máu thấp, bình đang hồi hay đã hết, người chơi ở gần mà
        /// không đang dính khống chế (ra xa chờ bình, hồi chiêu). true là đã nhảy
        /// </summary>
        bool FoeEscape(Actor m, PcState s, ArenaSkill ai, double dist, bool ranged)
        {
            if (!FoeCanLeap(m) || ai.Leap <= 0) return false;
            var d = Duel; var p = Player; double hp = m.Hp / m.St.HpMax;
            // Bị áp sát chỉ đáng thoát khi người chơi đánh cận chiến (người chơi đánh xa thì đứng gần hay xa cũng trúng như nhau)
            // Vòng 3 (26/12/2026, giảm thời gian chạy): chỉ thoát khi người chơi cận chiến đang áp sát thật (đang ra đòn hay đang lao vào) và
            // đấu thủ đã mất máu, mỗi ESCAPE_CD giây một lần; khinh công thoát liên tục làm đấu thủ mất lượt đánh mà người chơi đánh xa vẫn với tới
            bool rush = p.State == "cast" || s.Run < -1;
            bool close = ranged && dist < ArenaAi.ESCAPE && PlayerReach() < 3.5 && rush && hp < 0.8 && C.Clock >= duelEscapeAt;
            bool low = hp < 0.3 && dist < 4 && HeldLeft(p) <= 0 && (d.FoePots >= Arena.POTS || d.FoePotCd > 1.5) && C.Clock >= duelEscapeAt;
            if (!close && !low) return false;
            if (duelRng.Next() > ai.Leap * (low ? 0.6 : 0.5)) { d.LeapCd = 0.6; return false; }
            duelEscapeAt = C.Clock + ArenaAi.ESCAPE_CD;
            var to = FoeAway(m, Skills.QG_RANGE * 0.8); if (to == null) return false;
            if (!FoeLeapTo(m, to.X, to.Y)) return false;
            if (low) duelResetUntil = C.Clock + Math.Max(2.5, d.FoePotCd);
            FoeSay("thoat"); return true;
        }

        /// <summary>
        /// Áp sát bằng khinh công: cận chiến khi người chơi cách quá GAP_LEAP ô (hay đang chạy xa) mà không có chiêu lướt tới được; đánh xa
        /// không dùng. Đáp cách người chơi LAND_GAP ô, không đáp vào vùng chiêu của người chơi. true là đã nhảy
        /// </summary>
        bool FoeLeapIn(Actor m, PcState s, ArenaSkill ai, double dist, bool ranged, double dt)
        {
            if (ranged || !FoeCanLeap(m) || ai.Leap <= 0) return false;
            var p = Player; bool run = s.Run > 1;
            if (dist < ArenaAi.GAP_LEAP && !(run && dist > 3)) return false;
            foreach (var sk in s.Kit) if ((sk.Kind == "dash" || sk.Rush) && s.Cds[sk.Id] <= 0 && sk.Range >= dist - 1 && m.Mp >= FoeMp(m, sk)) return false;
            if (duelRng.Next() > ai.Leap) { Duel.LeapCd = 0.8; return false; }
            double go = Math.Min(Skills.QG_RANGE, dist - ArenaAi.LAND_GAP), ux = (p.X - m.X) / dist, uy = (p.Y - m.Y) / dist;
            // Người chơi đang chạy: đón đầu theo hướng chạy
            double lx = m.X + ux * go + (run ? (p.X - p.Px) / dt * 0.4 : 0), ly = m.Y + uy * go + (run ? (p.Y - p.Py) / dt * 0.4 : 0);
            if (InMyZone(lx, ly)) return false;
            if (!FoeLeapTo(m, lx, ly)) return false;
            FoeSay("khinh"); return true;
        }

        /* ---------------- Trash talk ---------------- */

        /// <summary>
        /// Đấu thủ nói một câu theo tình huống sit (ArenaTalk.SAY): hiện ở kênh Lân cận dưới tên đấu thủ và bong bóng trên đầu. Có hồi chung,
        /// hồi riêng mỗi tình huống, xác suất ArenaTalk.P (force: vào trận, thắng, thua luôn nói); không nói lại câu trong RECENT câu gần nhất
        /// </summary>
        void FoeSay(string sit, string skill = null, bool force = false)
        {
            var d = Duel; if (d == null || duelTalkRng == null || !ArenaTalk.SAY.TryGetValue(sit, out var pool)) return;
            double now = C.Clock;
            if (!force && (now < duelTalkAt || (duelSitAt.TryGetValue(sit, out var at) && now < at))) return;
            duelSitAt[sit] = now + ArenaTalk.SIT_GAP;
            if (!force && duelTalkRng.Next() >= ArenaTalk.P) return;
            var list = new List<string>(pool);
            if (sit == "vao" && ArenaTalk.VS.TryGetValue(C.Sect ?? "", out var vs)) list.AddRange(vs);
            string sect = Skills.SECTS[C.Sect]?.Name ?? "Tân Thủ";
            for (int tries = 0; tries < 10; tries++)
            {
                var tpl = list[(int)Math.Min(list.Count - 1, Math.Floor(duelTalkRng.Next() * list.Count))];
                var text = GiangHoTalk.Fill(GiangHoTalk.Expand(tpl, duelTalkRng.Next), k => k == "me" ? C.Name : k == "sect" ? sect : k == "skill" ? skill : null);
                if (text == null || duelRecent.Contains(text) || !GiangHoTalk.Clean(text)) continue;
                // Kiểu gõ theo đấu thủ (tên băm): người gõ đủ dấu, người viết tắt
                text = GiangHoTalk.Style(text, (int)(GiangHo.Hash(d.Name) % 3 == 0 ? 2u : 0u), duelTalkRng.Next);
                duelRecent.Add(text); while (duelRecent.Count > ArenaTalk.RECENT) duelRecent.RemoveAt(0);
                duelTalkAt = now + ArenaTalk.GAP * (0.8 + 0.4 * duelTalkRng.Next());
                Log(d.Name + ": " + text, "ln");
                d.Bubble = text; d.BubbleT = ArenaTalk.BUBBLE_S + text.Length * ArenaTalk.BUBBLE_PER_CHAR;
                d.Talks.Add(new DuelTalk { T = now, Sit = sit, Text = text });
                return;
            }
        }

        /// <summary>Bong bóng câu nói trên đầu đấu thủ (renderer, HUD); null khi không có</summary>
        public string DuelBubble(Actor a) => Duel != null && a.Id == Duel.MobId && Duel.BubbleT > 0 ? Duel.Bubble : null;
        /// <summary>Đấu thủ lôi đài đang đấu (renderer vẽ bằng model người chơi)</summary>
        public bool IsDuelFoe(Actor a) => Duel != null && a.Id == Duel.MobId;
    }
}
