// Lớp hoạt động đồ sát của bộ não PK chung (docs/thiet-ke/pk-ai.md mục 4, vòng B; chủ dự án 26/12/2026: bot PK "thông minh" ở mọi hoạt
// động). Bot giang hồ đã bái sư là nhân vật đầy đủ như người chơi cùng cấp (Game.GiangHo.Pc.cs GhFighter) có PkMind từ lúc hiện thân; khi
// giao chiến với người chơi thì đánh bằng bộ não chung (Game.Pk.Brain.cs: kế đánh theo nhánh, combo, né, khinh công, bình như đấu thủ lôi
// đài), còn lớp này lo việc của đồ sát: chọn lúc gây sự theo thế trận (người chơi yếu, đang mất máu, đang mải đánh quái), gọi đồng bọn đánh
// hội đồng, rút lui khi bất lợi, chạy khi sắp chết, hồi máu rồi quay lại báo thù. Luật PK (chế độ, điểm PK, Tân Thủ, map) giữ như
// Game.GiangHo.Pk.cs. Chỉ nhìn những gì người chơi thật thấy: thanh máu, cấp, đồ, ai đang đánh ai. Số liệu ở Data/DoSat.cs.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>
        /// Trí nhớ đồ sát của một bot giang hồ trong phiên, giữ qua các lần hiện thân (bot biến khi người chơi đổi map, hồi sinh ở thành rồi quay
        /// lại): được gây sự lại từ lúc nào (vừa hạ người chơi, vừa phải chạy), đang nuôi thù sau khi phải chạy
        /// </summary>
        public sealed class DsMem { public double BackAt; public bool Grudge; }
        readonly Dictionary<string, DsMem> dsMem = new Dictionary<string, DsMem>();
        DsMem DsMemOf(PcState s)
        {
            if (s.Mem != null) return s.Mem;
            var id = s.G?.Def.Id ?? ""; if (!dsMem.TryGetValue(id, out var m)) dsMem[id] = m = new DsMem();
            return s.Mem = m;
        }

        /// <summary>Bộ não PK chung của bot đang giao chiến (dựng nếu chưa có); null là bot cũ (Tân Thủ, chưa dựng như người chơi) hay đang không giao chiến</summary>
        PkMind DsBrain(Actor a, PcState s)
        {
            if (!s.Hostile || s.G == null) return null;
            var k = PkOf(a); if (k?.Char == null) return null;
            if (k.Body == null) DsStart(a, k, s);
            return k;
        }

        /// <summary>Tay nghề PK của bot theo hồ sơ (ArenaAi.TIERS theo PcKnack: hiếu chiến, chăm cày, cấp)</summary>
        static ArenaSkill GhAi(PcState s) { double k = PcKnack(s); return ArenaAi.TIERS[k >= 0.8 ? 2 : k >= 0.55 ? 1 : 0]; }

        /// <summary>Bật bộ não lúc vào giao chiến: bộ chiêu PK, thân mới (bình theo cấp như người chơi mua, tối đa GiangHo.PK_POTS bình), tay nghề, RNG riêng</summary>
        void DsStart(Actor a, PkMind k, PcState s)
        {
            if (s.PkKit != null) s.Kit = s.PkKit;
            int pt = Economy.PotDropTier(a.Lvl, false);
            var body = new PkBody { PotMax = GiangHo.PK_POTS, FoePotT = pt, FoeMpT = Economy.POTS["mp"] != null ? pt : -1 };
            k.Dec ??= new Rng((uint)(a.Id * 104729 + 0x5ca1ab1e));
            PkBrainReset(k, body, GhAi(s), k.Dec, false, Player, (sit, sk, force) => DsSay(a, s, sit, sk));
            // Đòn đang ra nhắm quái thì bỏ (đổi sang đánh người); Võ Tông vào trận với ô khí như lúc đang cày (người chơi giữ ô khí)
            if (a.State == "cast" && !s.PendVs) { a.State = "idle"; a.StateT = 0; s.Pend = null; }
            k.Qi = PkQiMax(k, s); k.ChainT = 0; k.Chain = null; k.ChainSeen.Clear(); k.DmgIn = 0; k.DmgOut = 0;
            s.FightAt = C.Clock; s.FleeUntil = 0; s.FleeTo = null; DsMemOf(s).Grudge = false;
        }

        /// <summary>Tắt bộ não (thôi giao chiến, gục): dừng khúc đàn, thu thú, tắt trận bật tắt, về bộ chiêu đánh quái</summary>
        void DsStop(Actor a, PcState s)
        {
            if (s.FarmKit != null) s.Kit = s.FarmKit;
            s.FleeUntil = 0; s.FleeTo = null; s.CalledBy = null;
            var k = PkOf(a); if (k?.Body == null) return;
            PkSongStop(a, k); PkPetsClear(k);
            a.Buffs.RemoveAll(b => b.Good && Tr(b.Drain) && b.T is double t && double.IsPositiveInfinity(t));
            if (a.State == "leap" || a.State == "song") { a.State = "idle"; a.StateT = 0; }
            k.Body = null; k.Target = 0; k.Song = null;
        }

        /// <summary>Bot vào giao chiến với người chơi: vào Mobs, nói câu gây sự, báo người chơi; bot dựng như người chơi thì gọi đồng bọn (trừ khi chính nó được gọi tới)</summary>
        void PkEngage(Actor a, PcState s, bool called = false)
        {
            bool back = DsMemOf(s).Grudge;
            s.Hostile = true; s.Engaged = true; s.Provoked = true; s.PvpPots = 0; PkSync();
            if (GhChatK > 0 && (!called || GhNext() < 0.4)) GhSay(s.G, "ln", s.G.S.Fr <= GiangHo.PK_REVENGE_FR || back ? "pk_bao_thu" : "pk_gay", 0.3, null, true);
            // Bị đánh trước thì chế độ nào cũng đánh trả được (bot vào Mobs ở PkSync): báo tối đa PK_HINT_S giây một lần
            if (ghClock >= pkHintAt) { pkHintAt = ghClock + GiangHo.PK_HINT_S; Log($"{s.G.Def.Name} ({PkModeName(BotPkMode(s.G.Def))}) đang đánh bạn, đánh trả được.", "bad"); }
            var k = DsBrain(a, s); if (k == null) return;
            if (back) { k.Returns++; if (GhChatK > 0 && GhNext() < 0.5) GhSay(s.G, "ln", "ds_lai", 1.2, DoSatTalk.LAI); }
            if (!called) DsCall(a, s, k);
        }

        /// <summary>Đang là ban đêm theo luật đồ sát (DoSat.NIGHT_FROM tới trước NIGHT_TO giờ GMT+7 của đồng hồ giờ thật trong game)</summary>
        public bool DsNight { get { int h = Economy.HourOf(C.Epoch); return DoSat.NIGHT_FROM > DoSat.NIGHT_TO ? h >= DoSat.NIGHT_FROM || h < DoSat.NIGHT_TO : h >= DoSat.NIGHT_FROM && h < DoSat.NIGHT_TO; } }
        /// <summary>Số bot tối đa cùng đánh người chơi lúc này: ban đêm NIGHT_GANG, ban ngày GANG</summary>
        int DsGang => DsNight ? DoSat.NIGHT_GANG : DoSat.GANG;

        /// <summary>Thế trận đơn giản như người chơi ước bằng mắt: (sinh lực hiệu dụng × sát thương mỗi giây) của x, theo máu đang còn</summary>
        static double DsMight(Actor x, string dmg)
        {
            var st = x.St; if (st == null || x.Hp <= 0) return 0;
            double atk = dmg == "noi" ? st.Matk : st.Patk, def = (st.Pdef + st.Mdef) / 2;
            double dps = Math.Max(1, atk) * (1 + st.Crit * Math.Max(0, st.CritD - 1)) * (1 + st.Haste * 0.85);
            double ehp = x.Hp * (1 + def / (50 + 10 * x.Lvl)) / (1 - Math.Min(0.75, st.HalfDmg) * 0.5);
            return dps * ehp;
        }

        /// <summary>Kiểu sát thương chính của một người (người chơi, bot giang hồ, đồng đội) theo phái, nhánh</summary>
        string DsDmg(Actor x)
        {
            if (x == Player) return Skills.DmgOf(C.Sect, C.Branch);
            if (pcs.TryGetValue(x.Id, out var ps) && ps.C != null) return Skills.DmgOf(ps.C.Sect, ps.C.Branch);
            if (ally.TryGetValue(x.Id, out var al) && al.C != null) return Skills.DmgOf(al.C.Sect, al.C.Branch);
            return "ngoai";
        }

        /// <summary>Thế trận của bot a với người chơi: sức mình (cộng đồng bọn đang đánh cùng) chia sức người chơi cộng đồng đội trong 8 ô quanh người chơi</summary>
        double DsOdds(Actor a, IEnumerable<Actor> mates)
        {
            var p = Player; double mine = DsMight(a, DsDmg(a)), theirs = DsMight(p, DsDmg(p));
            if (mates != null) foreach (var o in mates) mine += DsMight(o, DsDmg(o));
            foreach (var o in Allies) if (o.Hp > 0 && Dist(o.X, o.Y, p.X, p.Y) < 8) theirs += DsMight(o, DsDmg(o));
            return mine / Math.Max(1, theirs);
        }

        /// <summary>Người chơi đang mải đánh quái: có quái đang nhắm người chơi trong 6 ô, hay lệnh đánh đang nhắm một con quái</summary>
        bool DsBusy()
        {
            var p = Player;
            foreach (var m in Mobs) if (m.Kind != "pc" && m.Hp > 0 && m.Target == p.Id && !IsPkPet(m) && Dist(m.X, m.Y, p.X, p.Y) < 6) return true;
            return Order != null && MobAlive(Order.Target) is Actor t && t.Kind != "pc";
        }

        /// <summary>
        /// Đồng bọn sẵn lòng tới giúp a đánh người chơi: bot giang hồ khác đang hiện thân, dựng như người chơi, chưa giao chiến, máu từ CALL_HP,
        /// trong CALL_R ô quanh a; chế độ PK cho phép đánh người chơi (Đồ sát, Chiến đấu hiếu chiến khác phe) hay đang thù người chơi. Đồng môn
        /// với a trước, rồi người gần; tối đa GANG − 1 người
        /// </summary>
        List<Actor> DsHelpers(Actor a, PcState s)
        {
            var l = new List<(Actor o, double sc)>(); var p = Player; string sect = s.G.Def.Sect;
            foreach (var o in Pcs)
            {
                if (o == a || o.Hp <= 0 || o.Hp < o.St.HpMax * DoSat.CALL_HP || !pcs.TryGetValue(o.Id, out var s2) || s2.Hostile || s2.G == null || s2.Rob != null || s2.G.Stall) continue;
                if (PkOf(o)?.Char == null || BotNewbie(s2.G) || C.Clock < DsMemOf(s2).BackAt) continue;
                double d = Dist(o.X, o.Y, a.X, a.Y); if (d > DoSat.CALL_R || Dist(o.X, o.Y, p.X, p.Y) > GiangHo.PK_SEEK + 6) continue;
                var def = s2.G.Def; string m = BotPkMode(def);
                bool may = m == "dosat" || (PkCamp(m) > 0 && def.War >= GiangHo.PK_CHIEN_WAR && PkMay(m, PkMode));
                bool hate = s2.G.S.Fr <= GiangHo.PK_REVENGE_FR && def.War >= GiangHo.PK_CHIEN_WAR * 0.8;
                if (!may && !hate) continue;
                l.Add((o, d - (def.Sect == sect ? 20 : 0)));
            }
            l.Sort((x, y) => x.sc.CompareTo(y.sc));
            int room = DsGang - 1 - DsBusyCount(a);
            var r = new List<Actor>(); foreach (var (o, _) in l) { if (r.Count >= room) break; r.Add(o); }
            return r;
        }

        /// <summary>Gọi đồng bọn đánh hội đồng: những người DsHelpers chọn vào giao chiến luôn, chạy tới; người chơi thấy trên nhật ký</summary>
        void DsCall(Actor a, PcState s, PkMind k)
        {
            var hs = DsHelpers(a, s); if (hs.Count == 0) return;
            var names = new List<string>(); bool kin = true;
            foreach (var o in hs) { var s2 = pcs[o.Id]; s2.CalledBy = s.G; PkEngage(o, s2, true); names.Add(o.Name); kin &= s2.G.Def.Sect == s.G.Def.Sect; }
            k.Calls++;
            Log($"{a.Name} gọi {string.Join(", ", names)} tới đánh hội đồng.", "bad");
            // Câu gọi trên kênh Lân cận: đồng môn thì gọi sư huynh; thù, ganh, cùng phái với người chơi thì câu theo quan hệ phái; đồng bọn đáp lời
            if (GhChatK > 0)
            {
                char rel = GiangHoThoai.Rel(s.G.Def.Sect, s.G.Def.Branch, C.Sect, C.Branch);
                var pool = kin && GhNext() < 0.6 ? DoSatTalk.GOI_DONGMON : DoSatTalk.GOI_REL.TryGetValue(rel, out var rp) && GhNext() < 0.6 ? rp : DoSatTalk.GOI;
                GhSay(s.G, "ln", "ds_goi", 0.2, DsFill(pool, string.Join(", ", names)));
                foreach (var o in hs) if (GhNext() < 0.4) GhSay(pcs[o.Id].G, "ln", "ds_toi", 1 + GhNext() * 2, DoSatTalk.TOI);
            }
        }

        /// <summary>Đồng bọn đang đánh người chơi cùng a (bot giang hồ khác đang giao chiến, còn sống, trong 12 ô quanh người chơi)</summary>
        List<Actor> DsMates(Actor a)
        {
            var l = new List<Actor>(); var p = Player;
            foreach (var o in Pcs) if (o != a && o.Hp > 0 && pcs.TryGetValue(o.Id, out var s2) && s2.Hostile && s2.FleeUntil <= C.Clock && Dist(o.X, o.Y, p.X, p.Y) < 12) l.Add(o);
            return l;
        }

        /// <summary>
        /// Số bot khác đang chiếm chỗ đánh người chơi: ban ngày là đồng bọn đang đánh (DsMates, bot đang chạy không tính); ban đêm mọi bot đang
        /// giao chiến với người chơi, kể cả bot đang chạy (luật đêm: chỉ một bot dây vào người chơi)
        /// </summary>
        int DsBusyCount(Actor a)
        {
            if (!DsNight) return DsMates(a).Count;
            int n = 0; foreach (var o in Pcs) if (o != a && o.Hp > 0 && pcs.TryGetValue(o.Id, out var s2) && s2.Hostile) n++;
            return n;
        }

        /// <summary>
        /// Bot dựng như người chơi có nên gây sự lúc này không (PkWants đã xét luật PK): máu đủ, đã qua lúc phải lui hồi máu, và thế trận đủ tốt
        /// theo hiếu chiến; người chơi mải đánh quái, mất máu, đồng bọn sẵn lòng tới giúp thì dễ gây sự hơn. revenge: đang thù hay vừa phải chạy
        /// </summary>
        bool DsWants(Actor a, PcState s, bool revenge)
        {
            if (C.Clock < s.DsAt) return false; s.DsAt = C.Clock + DoSat.LOOK;
            if (C.Clock < DsMemOf(s).BackAt || a.Hp < a.St.HpMax * DoSat.READY_HP || DsBusyCount(a) >= DsGang) return false;
            var p = Player; double score = DsOdds(a, null);
            if (DsBusy()) score *= DoSat.BUSY_K;
            double php = p.Hp / Math.Max(1, p.St.HpMax); score *= php < 0.5 ? DoSat.LOW_K : php < 0.75 ? DoSat.HURT_K : 1;
            score *= 1 + DoSat.HELP_K * DsHelpers(a, s).Count;
            double war = s.G.Def.War, thr = (revenge ? DoSat.THR_REVENGE : DoSat.THR) - DoSat.THR_WAR * war;
            return score >= thr;
        }

        /// <summary>
        /// Một nhịp của bot đồ sát đang giao chiến (không gọi khi bị choáng): người chơi chết, đi xa, vào chỗ cấm đánh thì thôi; đang chạy thì
        /// chạy tiếp; bất lợi hay sắp chết thì bắt đầu chạy; còn lại đánh bằng bộ não chung
        /// </summary>
        void DsTick(Actor a, PkMind k, PcState s, double dt)
        {
            var p = Player; double dist = Dist(a.X, a.Y, p.X, p.Y);
            // Người chơi gục: cả bọn đang đánh nghỉ SATED giây mới gây sự lại
            if (p.Hp <= 0 || Dead) { var mm = DsMemOf(s); mm.BackAt = Math.Max(mm.BackAt, C.Clock + DoSat.SATED); PkStop(a, s); return; }
            if (!PkField || dist > GiangHo.PK_DROP) { PkStop(a, s); return; }
            s.Quiet = 0; a.Target = p.Id;
            double fade = Math.Exp(-dt / DoSat.WIN); k.DmgIn *= fade; k.DmgOut *= fade;
            if (s.FleeUntil > C.Clock) { DsFlee(a, k, s, dt); return; }
            if (DsShouldFlee(a, k, s))
            {
                s.FleeUntil = C.Clock + DoSat.FLEE_T; s.FleeTo = null; k.Flees++; s.FleeFar = 0; s.FleeFarAt = C.Clock;
                // Câu bỏ chạy: câu riêng của phái hay câu chung, mỗi lần chạy một câu (không theo hồi câu nói trong lúc đánh)
                if (GhChatK > 0 && GhNext() < 0.6)
                    GhSay(s.G, "ln", "ds_chay", 0.1, DoSatTalk.CHAY_PHAI.TryGetValue(s.G.Def.Sect, out var cp) && GhNext() < 0.5 ? cp : DoSatTalk.CHAY);
                DsFlee(a, k, s, dt); return;
            }
            PkFight(a, k, s, p, dt);
        }

        /// <summary>
        /// Nên chạy chưa (chỉ khi không đang ra đòn, tấu khúc, khinh công, đã giao chiến FIGHT_MIN giây): sắp chết (máu thấp theo hiếu chiến,
        /// hết bình hay bình đang hồi, người chơi chưa sắp gục), hay bất lợi (máu dưới RETREAT_HP, không còn đồng bọn đánh cùng, mình gục trước
        /// người chơi rõ rệt theo nhịp mất máu hai bên)
        /// </summary>
        bool DsShouldFlee(Actor a, PkMind k, PcState s)
        {
            if (a.State == "cast" || k.Song != null || k.Body.Leap != null || C.Clock - s.FightAt < DoSat.FIGHT_MIN) return false;
            var p = Player; double hp = a.Hp / a.St.HpMax, php = p.Hp / Math.Max(1, p.St.HpMax), war = s.G.Def.War;
            var d = k.Body; bool dry = d.FoePots >= d.PotMax || d.FoePotCd > 1.5;
            if (hp < DoSat.FLEE_HP * (DoSat.FLEE_WAR0 - DoSat.FLEE_WAR * war) && dry && php > DoSat.FINISH) return true;
            if (hp >= DoSat.RETREAT_HP || DsMates(a).Count > 0) return false;
            double rin = k.DmgIn / DoSat.WIN, rout = k.DmgOut / DoSat.WIN;
            double tMe = a.Hp / Math.Max(1, rin), tHim = p.Hp / Math.Max(1, rout);
            return tMe < tHim * DoSat.LOSE_K;
        }

        /// <summary>
        /// Chạy trốn: khinh công ra xa người chơi khi được (đúng số khinh công người chơi), không thì chạy bộ ra xa; ra xa SAFE ô hay hết FLEE_T
        /// giây thì thôi giao chiến, nuôi thù, BACK giây sau (máu đã hồi ngoài trận) mới quay lại báo thù. Bình vẫn uống, thú vẫn cắn (PkAlways)
        /// </summary>
        void DsFlee(Actor a, PkMind k, PcState s, double dt)
        {
            var p = Player; if (k.Body.Leap != null) return;
            double dist = Dist(a.X, a.Y, p.X, p.Y);
            // Kẹt vách (chạy mãi không ra xa thêm, 28/12/2026): đã xa từ 0,7 SAFE mà STUCK_S giây không xa thêm thì coi như đã thoát
            if (dist > s.FleeFar + 0.3) { s.FleeFar = dist; s.FleeFarAt = C.Clock; }
            bool stuck = C.Clock - s.FleeFarAt >= DoSat.STUCK_S && dist >= DoSat.SAFE * 0.7;
            if (dist >= DoSat.SAFE || C.Clock >= s.FleeUntil || stuck)
            {
                bool safe = dist >= DoSat.SAFE * 0.7;
                if (safe) { k.Fled++; var mm = DsMemOf(s); mm.Grudge = true; mm.BackAt = C.Clock + DoSat.BACK; }
                s.FleeUntil = 0; PkStop(a, s); return;
            }
            if (a.State == "cast") return;
            if (PkCanLeap(a, k) && k.Ai.Leap > 0)
            {
                var to = PkAway(a, k, p, Skills.QG_RANGE * 0.9);
                if (to != null && Dist(to.X, to.Y, p.X, p.Y) > dist + 2 && PkLeapTo(a, k, s, to.X, to.Y)) { k.Escapes++; return; }
            }
            if (s.FleeTo == null || Dist(a.X, a.Y, s.FleeTo.X, s.FleeTo.Y) < 0.4) s.FleeTo = PkAway(a, k, p, 6);
            if (s.FleeTo == null || !Step(a, s.FleeTo.X, s.FleeTo.Y, dt)) s.FleeTo = PkAway(a, k, p, 4);
        }

        /// <summary>Điền chỗ trống riêng của câu đồ sát: {dong} tên đồng bọn, {pphai} phái người chơi</summary>
        string[] DsFill(string[] pool, string dong)
        {
            string ph = Skills.SECTS[C.Sect]?.Name ?? "Tân Thủ"; var r = new string[pool.Length];
            for (int i = 0; i < pool.Length; i++) r[i] = pool[i].Replace("{dong}", dong).Replace("{pphai}", ph);
            return r;
        }

        /// <summary>Câu nói trong lúc đánh của bot (kênh Lân cận): chỉ các tình huống hợp ngoài lôi đài (DoSat.TALK), mỗi bot một câu mỗi TALK_GAP giây</summary>
        void DsSay(Actor a, PcState s, string sit, string skill)
        {
            if (GhChatK <= 0 || s.G == null || C.Clock < s.TalkAt || Array.IndexOf(DoSat.TALK, sit) < 0 || !ArenaTalk.SAY.TryGetValue(sit, out var pool)) return;
            if (GhNext() >= DoSat.TALK_P + DoSat.TALK_FUN * s.G.Def.Fun) return;
            s.TalkAt = C.Clock + DoSat.TALK_GAP; GhSay(s.G, "ln", sit, 0.2, pool);
        }

        /// <summary>Bộ não PK của người chơi ảo a (bộ đo Tools/Sim đọc số đếm: combo, khinh công, chạy, gọi đồng bọn); null nếu không có</summary>
        public PkMind PkMindOf(Actor a) => PkOf(a);
        /// <summary>Bot giang hồ đang chạy trốn khỏi người chơi</summary>
        public bool PcFleeing(Actor a) => pcs.TryGetValue(a.Id, out var s) && s.FleeUntil > C.Clock;
        /// <summary>Bot giang hồ đang nuôi thù (vừa phải chạy, chờ quay lại báo thù)</summary>
        public bool PcGrudge(Actor a) => pcs.TryGetValue(a.Id, out var s) && DsMemOf(s).Grudge;
    }
}
