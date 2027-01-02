// Lôi đài nhiều người: Quần hùng chiến (hỗn chiến đơn) và Đội chiến (hỗn chiến tổ đội), docs/thiet-ke/nhiem-vu-quan-hung-viec-nho.md mục 1; số ở
// Data/QuanHung.cs, theo script/missions/bw của server JX2 gốc. Dựng trên khung chiến trường (Game.ChienTruong*.cs) như Thiên Môn Trận: cùng
// BattleState (phần riêng ở QhcState), người chơi ảo giang hồ dựng như người chơi cùng tầm cấp (Kind "bf", nằm trong Mobs) và bộ não PK chung khi
// đánh người chơi, đội người chơi. Mỗi người chơi ảo một phe riêng (Đội chiến: mỗi đội một phe): người chơi ảo nhắm nhau thì đánh tay đôi bằng
// chiêu thật của bộ chiêu, sát thương tính bằng Hit như mọi đòn (QhcDuel), nhắm người chơi hay đồng đội thì để bộ não PK chung lo (BfAct).
// Gục là bị loại, không hồi sinh (multi_death.lua DelMSPlayer; Đội chiến nằm tới khi cả đội gục, team_game_timer.lua). Còn một người (một đội)
// đứng thì người đó (đội đó) thắng; hết 15 phút thì người (đội) hạ nhiều nhất trong số còn đứng thắng, không ai gục là hòa (GetMurderIndexTab,
// GetMurderCaptainIDTab). Thưởng PayAward lần đầu mỗi ngày; trận 2 thắng chia tổng phí vào trận. Trận không lưu.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Phần riêng của trận lôi đài nhiều người trong BattleState (null là trận chiến trường)</summary>
        public sealed class QhcState
        {
            /// <summary>Đội chiến (true) hay Quần hùng chiến; trận 1 (thưởng PayAward) hay 2 (nộp phí, chia tiền)</summary>
            public bool Team; public int Round;
            /// <summary>Phe (đội) của từng đấu thủ theo Actor.Id: người chơi và đồng đội là 0, mỗi người chơi ảo (Đội chiến: mỗi đội) một số từ 1</summary>
            public readonly Dictionary<double, int> Side = new Dictionary<double, int>();
            /// <summary>Số người mỗi đấu thủ đã hạ (TOTAL_KILL_NUM; người chơi ở BattleState.MyKills), số người mỗi đội đã hạ</summary>
            public readonly Dictionary<double, int> Kills = new Dictionary<double, int>();
            public readonly Dictionary<int, int> TeamKills = new Dictionary<int, int>();
            /// <summary>Đấu thủ đã bị loại theo thứ tự (DECEDEND_NUM là số phần tử)</summary>
            public readonly List<double> Out = new List<double>();
            /// <summary>Tên đấu thủ theo Actor.Id (người chơi ảo rời Mobs vẫn đọc được để ghi kết quả)</summary>
            public readonly Dictionary<double, string> Names = new Dictionary<double, string>();
            /// <summary>Số đấu thủ, số đội lúc khai chiến; tổng phí vào trận (vàng) của trận 2</summary>
            public int Total, Teams; public double Pool;
            /// <summary>Mục tiêu đang nhắm của từng người chơi ảo và lúc chọn lại</summary>
            public readonly Dictionary<double, double> Aim = new Dictionary<double, double>(), PickAt = new Dictionary<double, double>();
            /// <summary>null khi đang đánh; "win" | "lose" | "draw" | "out" (người chơi, đội người chơi bị loại) | "quit" (rời giữa trận) khi đã ngã ngũ, kết toán ở đầu nhịp sau</summary>
            public string Over;
            /// <summary>Số người (đội) cùng thắng khi hết giờ (chia tiền trận 2), hạng của người chơi lúc bị loại (số đấu thủ còn đứng cộng 1)</summary>
            public int Winners = 1, Place;
        }

        /// <summary>Đòn tay đôi đang ra của người chơi ảo nhắm người chơi ảo khác</summary>
        sealed class QhcCast { public SkillDef Sd; public double T; public bool Fired; }
        readonly Dictionary<double, QhcCast> qhcCast = new Dictionary<double, QhcCast>();
        /// <summary>Đội tạm rời khi vào Quần hùng chiến (mỗi người tự làm chủ), về lại sau trận</summary>
        readonly List<KeyValuePair<Actor, AllyState>> qhcStash = new List<KeyValuePair<Actor, AllyState>>();
        Rng qhcRng;

        /* ---------------- Báo danh ---------------- */

        /// <summary>Trận đang mở báo danh lúc này (1, 2; 0 là chưa tới giờ)</summary>
        public int QhcRound(bool team) => QuanHung.RoundAt(C.Epoch, team);

        /// <summary>Vì sao chưa vào được Quần hùng chiến (team false) hay Đội chiến (team true) lúc này; null là vào được (lời theo 擂台老板.lua)</summary>
        public string QhcWhy(bool team)
        {
            var c = C;
            if (Bf != null) return "Đang ở trong trận.";
            if (Testing != null || Duel != null || Dungeon != null || InArena) return "Đang bận việc khác.";
            if (Dead) return "Đang trọng thương.";
            int r = QhcRound(team);
            if (r == 0) return $"Lôi đài chưa mở. {QuanHung.Name(team)} trận thứ 1 báo danh lúc {QuanHung.HoursText(team)}, trận thứ 2 sau đó nửa giờ.";
            if (!team)
            {
                double lv = r == 1 ? QuanHung.LVL_1 : QuanHung.LVL_2;
                if (c.Lvl < lv || c.Sect == "tanthu") return $"Đẳng cấp tham gia Quần hùng chiến phải đạt cấp {Js.Grp(lv)} trở lên và là nhân vật đã gia nhập môn phái.";
                if (r == 2 && c.Money < TrangBiBo.Money(QuanHung.FEE_2)) return $"Tham gia trận thứ 2 Quần hùng chiến cần nộp {Js.Grp(QuanHung.FEE_2)} vàng phí báo danh. Ngươi không mang đủ tiền!";
                return null;
            }
            if (Allies.Count + 1 < QuanHung.DC_MIN) return $"Số người trong đội không đủ ({QuanHung.DC_MIN} người hoặc nhiều hơn), không thể tham gia thi đấu.";
            if (c.Lvl < QuanHung.DC_LVL || c.Sect == "tanthu") return $"Đội ngươi có tân thủ hoặc đấu thủ dưới cấp {Js.Grp(QuanHung.DC_LVL)}, không thể tham gia thi đấu!";
            foreach (var a in Allies)
            {
                var ac = ally.TryGetValue(a.Id, out var s) ? s.C : null;
                if (a.Lvl < QuanHung.DC_LVL || ac == null || ac.Sect == "tanthu") return $"Đội ngươi có tân thủ hoặc đấu thủ dưới cấp {Js.Grp(QuanHung.DC_LVL)}, không thể tham gia thi đấu!";
            }
            if (r == 2 && c.Money < TrangBiBo.Money(QuanHung.DC_FEE_2)) return $"Mỗi đội tham gia trận thứ 2 Đội chiến cần đội trưởng giao nộp {Js.Grp(QuanHung.DC_FEE_2)} vàng mới có thể vào đấu trường!";
            return null;
        }

        /// <summary>Vì sao chưa báo danh được ở Chủ lôi đài npcId: phải là Chủ lôi đài Thành Đô hay Tuyền Châu và đứng gần, rồi tới QhcWhy</summary>
        public string QhcSignUpWhy(string npcId, bool team)
        {
            if (!QuanHung.IsSignup(npcId)) return "Lôi đài ở đây không tổ chức Quần hùng chiến, Đội chiến.";
            if (!NearNpc(npcId)) return "Phải đứng gần " + (World.Npc(npcId)?.Name ?? "Chủ lôi đài") + ".";
            return QhcWhy(team);
        }
        /// <summary>Báo danh ở Chủ lôi đài rồi vào trận đang mở</summary>
        public bool QhcSignUp(string npcId, bool team) => QhcSignUpWhy(npcId, team) == null && EnterQhc(team);

        /// <summary>
        /// Vào trận đang mở: trận 2 nộp phí; Quần hùng chiến thì đội tạm rời, Đội chiến thì cả đội vào cùng; QuanHung.BOTS người chơi ảo (Đội chiến:
        /// DC_BOT_TEAMS đội, mỗi đội bằng số người của đội người chơi) cùng tầm cấp đứng rải quanh sàn đài
        /// </summary>
        public bool EnterQhc(bool team)
        {
            if (QhcWhy(team) != null) return false;
            var c = C; int round = QhcRound(team);
            double fee = round == 2 ? (team ? QuanHung.DC_FEE_2 : QuanHung.FEE_2) : 0;
            if (fee > 0) c.Money -= TrangBiBo.Money(fee);
            Stop(); qhcCast.Clear(); DuelResetCds();
            var q = new QhcState { Team = team, Round = round }; qhcStash.Clear();
            if (!team && Allies.Count > 0)
            {
                foreach (var a in Allies) qhcStash.Add(new KeyValuePair<Actor, AllyState>(a, ally[a.Id]));
                foreach (var a in Allies) ally.Remove(a.Id);
                Allies.Clear(); Log("Quần hùng chiến mỗi người tự làm chủ, đồng đội tạm rời đội, hết trận sẽ về lại.", "info");
            }
            Bf = new BattleState { Side = "qhc", Foe = "qhc", BackMap = Map.Def.Id, BackAt = new Pt(Player.X, Player.Y), Qhc = q };
            qhcRng = new Rng(0x9c3 + c.Clock * 11 + nid);
            Enter(QuanHung.MAP);
            // Chỗ đứng: vòng quanh tâm đài, mỗi đấu thủ (Đội chiến: mỗi đội) một góc
            int size = team ? Allies.Count + 1 : 1, groups = team ? QuanHung.DC_BOT_TEAMS + 1 : QuanHung.BOTS + 1;
            double mid = Arena.RIM + Arena.DECK / 2, ring = Arena.DECK * 0.38, a0 = qhcRng.Range(0, Math.PI * 2);
            Pt spot(int gi, int k)
            {
                double ang = a0 + gi * Math.PI * 2 / groups, r = ring - (k % 3) * 1.2, w = (k / 3 - (size - 1) / 6.0) * 1.2;
                double x = mid + JsMath.Cos(ang) * r - JsMath.Sin(ang) * w, y = mid + JsMath.Sin(ang) * r + JsMath.Cos(ang) * w;
                return PathFind.NearestFree(Map, new Pt(x, y)) ?? new Pt(mid, mid);
            }
            var p = Player; var at = spot(0, 0); p.X = p.Px = at.X; p.Y = p.Py = at.Y; p.Path = new List<Pt>();
            q.Side[p.Id] = 0; q.Names[p.Id] = c.Name;
            for (int i = 0; i < Allies.Count; i++) { var a = Allies[i]; var aa = spot(0, i + 1); a.X = a.Px = aa.X; a.Y = a.Py = aa.Y; a.Path = new List<Pt>(); q.Side[a.Id] = 0; q.Names[a.Id] = a.Name; }
            // Người chơi ảo giang hồ, mỗi trận một lượt xáo
            var pool = new List<GhDef>(GiangHo.ALL);
            for (int i = pool.Count - 1; i > 0; i--) { int j = (int)Math.Floor(qhcRng.Next() * (i + 1)); var t = pool[i]; pool[i] = pool[j]; pool[j] = t; }
            // Có thế giới giang hồ: bot mang cấp, trùng sinh riêng (chủ dự án chốt 02/01/2027), bot đủ cấp của trận và đang không bỏ game lên đài trước
            bfOwn = C.Gh?.Bots != null && C.Gh.Bots.Count > 0;
            if (bfOwn)
            {
                double lo = team || round == 1 ? QuanHung.DC_LVL : QuanHung.LVL_2;
                bool fit(GhDef d) { var r = GhRec(d); return r != null && Math.Floor(r.Lvl) >= lo && !(r.Quit > C.Epoch); }
                var first = pool.FindAll(fit); first.AddRange(pool.FindAll(d => !fit(d))); pool = first;
            }
            int n = 0;
            for (int gi = 1; gi < groups && pool.Count > 0; gi++)
                for (int k = 0; k < size; k++, n++) QhcSpawn(pool[n % pool.Count], gi, spot(gi, k));
            q.Total = 1 + Allies.Count + bfFoes.Count; q.Teams = groups;
            q.Pool = round == 2 ? (team ? QuanHung.DC_FEE_2 * groups : QuanHung.FEE_2 * q.Total) : 0;
            Log($"Vào {QuanHung.Name(team)} trận thứ {round}, {(team ? $"{groups} đội" : $"{q.Total} đấu thủ")} trên đài. Còn {Js.Grp(QuanHung.READY)} giây chuẩn bị.", "good");
            Rev++; return true;
        }

        /// <summary>Dựng một người chơi ảo đấu thủ (như BfSpawn phe địch): nhân vật đầy đủ cùng tầm cấp, bộ não PK chung, phe gi</summary>
        void QhcSpawn(GhDef d, int gi, Pt at)
        {
            var q = Bf.Qhc; double lo = q.Team || q.Round == 1 ? QuanHung.DC_LVL : QuanHung.LVL_2;
            // Cấp, trùng sinh riêng của bot khi có thế giới giang hồ (bfOwn), không dưới cấp của trận; không thì theo dải của người chơi
            var rec = bfOwn ? GhRec(d) : null;
            double lv = Math.Max(Math.Max(Skills.SECT_JOIN_LVL, lo), Math.Min(Bots.LVL_MAX, rec != null ? Math.Floor(rec.Lvl) : C.Lvl + Math.Round(qhcRng.Range(QuanHung.LV_LO, QuanHung.LV_HI))));
            double rb = rec?.Rebirth ?? C.Rebirth;
            var b = new BotDef { Id = "qhc_" + d.Id, Name = d.Name, Sect = d.Sect, Branch = d.Branch, Female = d.Female };
            int tier = BfTier(d); bool brain = !string.IsNullOrEmpty(d.Branch);
            List<SkillDef> kit; Char c;
            if (brain) { c = Chars.BuildFighter(new FighterSpec { Name = d.Name, Gender = d.Female ? "nu" : "nam", Sect = d.Sect, Branch = d.Branch, Lvl = lv, Rebirth = rb, Tier = tier, Epoch = C.Epoch, Seed = GiangHo.Mix(GiangHo.Hash(d.Id), (uint)lv), Arena = true }); kit = PcFarmKit(c); }
            else c = BotChar(b, lv, out kit);
            var st = Chars.CalcStats(c);
            var a = new Actor
            {
                Id = nid++, Kind = "bf", Name = d.Name, Lvl = lv, X = at.X, Y = at.Y, Px = at.X, Py = at.Y, Dir = 0, R = 0.3,
                Hp = st.HpMax, Mp = st.MpMax, St = st, Buffs = new List<Buff>(), State = "idle", StateT = 0, CastDur = 0, Path = new List<Pt>(), Target = 0, Look = Chars.LookOf(c),
            };
            ally[a.Id] = new AllyState { Def = b, C = c, Kit = kit, Slot = gi };
            a.Def = PkDef(c.Sect); bfFoes.Add(a); Mobs.Add(a);
            if (brain) BfBrainNew(a, ally[a.Id], d, false, tier);
            q.Side[a.Id] = gi; q.Names[a.Id] = d.Name;
        }

        /* ---------------- Trong trận ---------------- */

        /// <summary>Phe (đội) của đấu thủ id; −1 nếu không phải đấu thủ (quái, thú gọi ra, vùng vô chủ)</summary>
        int QhcSide(double id) { var q = Bf?.Qhc; if (q == null) return -1; if (id == Player.Id) return 0; return q.Side.TryGetValue(id, out var s) ? s : -1; }
        /// <summary>Đấu thủ còn đứng trên đài</summary>
        bool QhcAlive(Actor a) => a != null && a.Hp > 0 && !Bf.Qhc.Out.Contains(a.Id) && (a != Player || !Dead);
        /// <summary>Mọi đấu thủ còn đứng (người chơi, đồng đội, người chơi ảo)</summary>
        List<Actor> QhcFighters()
        {
            var l = new List<Actor>(); if (QhcAlive(Player)) l.Add(Player);
            foreach (var a in Allies) if (QhcAlive(a)) l.Add(a);
            foreach (var a in bfFoes) if (QhcAlive(a)) l.Add(a);
            return l;
        }
        /// <summary>Số đấu thủ còn đứng, số phe (đội) còn người đứng; để bảng theo dõi đọc</summary>
        public int QhcLeft(out int sides)
        {
            var seen = new HashSet<int>(); int n = 0;
            if (Bf?.Qhc != null) foreach (var a in QhcFighters()) { n++; seen.Add(QhcSide(a.Id)); }
            sides = seen.Count; return n;
        }
        /// <summary>Đấu thủ hạ nhiều người nhất lúc này (tên, số người); để bảng theo dõi đọc</summary>
        public string QhcTop(out int kills)
        {
            kills = 0; string who = null; var q = Bf?.Qhc; if (q == null) return null;
            if (Bf.MyKills > 0) { kills = Bf.MyKills; who = C.Name; }
            foreach (var kv in q.Kills) if (kv.Value > kills) { kills = kv.Value; who = q.Names.TryGetValue(kv.Key, out var nm) ? nm : "?"; }
            return who;
        }
        /// <summary>Số người đội người chơi đã hạ (Đội chiến)</summary>
        public int QhcTeamKills => Bf?.Qhc != null && Bf.Qhc.TeamKills.TryGetValue(0, out var k) ? k : 0;

        /// <summary>Một nhịp trận lôi đài nhiều người (gọi từ TickBattle): giai đoạn, kết toán khi đã ngã ngũ, hành động của người chơi ảo</summary>
        void TickQhc(double dt)
        {
            var b = Bf; var q = b.Qhc;
            if (q.Over != null) { QhcEnd(); return; }
            b.T += dt;
            if (b.Phase == "ready" && b.T >= QuanHung.READY) { b.Phase = "fight"; b.T = 0; Log($"{QuanHung.Name(q.Team)} chính thức bắt đầu, trong trận hiện là {(q.Team ? q.Teams + " đội" : q.Total + " người")}!", "good"); Rev++; }
            else if (b.Phase == "fight" && b.T >= QuanHung.FIGHT) { QhcTimeUp(); return; }
            TickBfFoes(dt);
        }

        /// <summary>
        /// Hành động của người chơi ảo trong trận lôi đài (TickBfFoes gọi, sau phần không tốn lượt): chuẩn bị thì đứng yên; chọn mục tiêu là đấu thủ
        /// phe khác gần nhất; nhắm người chơi ảo thì đánh tay đôi ở đây (trả true), nhắm người chơi hay đồng đội thì trả false để bộ não PK chung lo
        /// </summary>
        bool QhcAct(Actor a, AllyState s, PcState ps, double dt)
        {
            if (Bf.Phase != "fight") { if (a.State == "move") { a.State = "idle"; a.Path = new List<Pt>(); } return true; }
            // Đòn tay đôi đang ra thì ra nốt, kể cả khi mục tiêu đổi
            if (qhcCast.ContainsKey(a.Id)) { QhcDuel(a, s, ps, null, dt); return true; }
            // Đòn của bộ não PK chung (đánh người chơi, đồng đội) đang ra thì để BfAct ra nốt
            if (a.State == "cast") return false;
            var t = QhcPick(a);
            if (t == null)
            {
                double mid = Arena.RIM + Arena.DECK / 2;
                if (Dist(a.X, a.Y, mid, mid) > 4) Chase(a, mid, mid, 3, dt); else if (a.State == "move") { a.State = "idle"; a.Path = new List<Pt>(); }
                return true;
            }
            // Nhắm người chơi, đồng đội: trong tầm thấy thì bộ não PK chung lo, xa hơn thì đi tới gần
            if (QhcSide(t.Id) == 0)
            {
                if (Dist(a.X, a.Y, t.X, t.Y) < ChienTruong.SEE * 0.8) return false;
                Chase(a, t.X, t.Y, ChienTruong.SEE * 0.5, dt); return true;
            }
            QhcDuel(a, s, ps, t, dt); return true;
        }

        /// <summary>
        /// Chọn mục tiêu cho người chơi ảo a: đấu thủ phe khác còn đứng, gần nhất (giữ mục tiêu cũ PICK giây). Cùng lúc tối đa GANG người chơi ảo nhắm
        /// người chơi và đồng đội, trừ khi đứng sát trong NEAR ô [Đ]
        /// </summary>
        Actor QhcPick(Actor a)
        {
            var q = Bf.Qhc; int my = QhcSide(a.Id);
            Actor cur = q.Aim.TryGetValue(a.Id, out var cid) ? Actor(cid) : null;
            if (cur != null && (!QhcAlive(cur) || Hidden(cur) || QhcSide(cur.Id) == my)) cur = null;
            if (cur != null && q.PickAt.TryGetValue(a.Id, out var at) && C.Clock < at) return cur;
            int gang = 0;
            foreach (var kv in q.Aim) if (kv.Key != a.Id && QhcSide(kv.Value) == 0 && QhcAlive(Actor(kv.Key))) gang++;
            Actor best = null; double bs = double.MaxValue;
            void look(Actor o)
            {
                if (o == a || !QhcAlive(o) || Hidden(o)) return; int side = QhcSide(o.Id); if (side < 0 || side == my) return;
                double d = Dist(a.X, a.Y, o.X, o.Y);
                if (side == 0 && gang >= QuanHung.GANG && d > QuanHung.NEAR && QhcSide(cur?.Id ?? -1) != 0) return;
                double sc = d - (o == cur ? 2 : 0);
                if (sc < bs) { bs = sc; best = o; }
            }
            look(Player); foreach (var o in Allies) look(o); foreach (var o in bfFoes) look(o);
            if (best != null) q.Aim[a.Id] = best.Id; else q.Aim.Remove(a.Id);
            q.PickAt[a.Id] = C.Clock + QuanHung.PICK;
            return best;
        }

        /// <summary>Chiêu đánh tay đôi: chiêu đánh (cận chiến, vùng quanh mình, đạn, vùng nổ) sẵn sàng, đủ nội lực, hệ số lớn nhất; hết thì đòn thường</summary>
        SkillDef QhcSkill(Actor a, AllyState s, PcState ps)
        {
            var kit = ps?.Kit ?? s.Kit; SkillDef best = null, basic = null; double bs = 0;
            foreach (var sk in kit)
            {
                if (sk.Kind != "strike" && sk.Kind != "nova" && sk.Kind != "bolt" && sk.Kind != "blast") continue;
                if (sk.Trap || sk.Sit || sk.Toggle || sk.Swords.HasValue) continue;
                if (!Tr(sk.Cd)) { if (basic == null || sk.Range > basic.Range) basic = sk; continue; }
                if (s.Cds[sk.Id] > 0 || a.Mp < sk.Mp) continue;
                double co = QhcCoef(a, sk);
                if (co > bs) { bs = co; best = sk; }
            }
            return best ?? basic;
        }
        /// <summary>Hệ số một đòn tay đôi: hệ số chiêu (chiêu kiểu cũ theo tầng như FoeResolve), dồn cả chuỗi nhịp, mọi lần vùng gây sát thương, tối đa 3 luồng đạn [Đ]</summary>
        double QhcCoef(Actor a, SkillDef sd)
        {
            double co = Skills.IsNew(sd) ? sd.Coef : Skills.SkillCoef(sd, FoeSkillLv(sd, a.Lvl));
            if (sd.Beats != null) { double k = 0; foreach (var b in sd.Beats) k += b.K; co *= k; }
            if (Tr(sd.Ticks)) co *= sd.Ticks.Value;
            if (sd.Kind == "bolt" && (sd.Count ?? 1) > 1) co *= Math.Min(3, sd.Count.Value);
            return Math.Max(0, co);
        }

        /// <summary>Đánh tay đôi giữa hai người chơi ảo: đi tới tầm chiêu, ra đòn, tới mốc trúng thì Hit một lần (hiệu ứng ở chỗ người bị đánh)</summary>
        void QhcDuel(Actor a, AllyState s, PcState ps, Actor t, double dt)
        {
            if (qhcCast.TryGetValue(a.Id, out var cs))
            {
                if (a.State != "cast") { qhcCast.Remove(a.Id); return; }
                if (!cs.Fired && a.StateT >= a.CastDur * (cs.Sd.Impact ?? 0.45))
                {
                    cs.Fired = true; var tg = Actor(cs.T);
                    if (tg != null && QhcAlive(tg) && Dist(a.X, a.Y, tg.X, tg.Y) < QhcReach(cs.Sd, tg) + 1.5) QhcStrike(a, cs.Sd, tg);
                }
                if (a.StateT < a.CastDur) return;
                qhcCast.Remove(a.Id); a.State = "idle"; a.StateT = 0;
                return;
            }
            if (t == null || a.State == "leap") return;
            if (a.State == "cast") return;
            // Bộ não PK để trống mục tiêu, lần sau nhắm người chơi thì nó tự chọn lại (BfPick)
            var k = PkOf(a); if (k != null) k.Target = 0; a.Target = t.Id;
            var sk = QhcSkill(a, s, ps); if (sk == null) return;
            double dist = Dist(a.X, a.Y, t.X, t.Y), reach = QhcReach(sk, t);
            if (dist > reach || !ClearLine(a.X, a.Y, t.X, t.Y, 0.05)) { Chase(a, t.X, t.Y, Math.Max(0.8, reach * 0.85), dt); return; }
            a.Path = new List<Pt>(); a.Dir = JsMath.Atan2(t.Y - a.Y, t.X - a.X);
            if (Tr(sk.Cd)) s.Cds[sk.Id] = sk.Cd * (1 - a.St.Cdr);
            a.Mp = Math.Max(0, a.Mp - sk.Mp);
            a.State = "cast"; a.StateT = 0; a.CastDur = CastDur(a, sk); a.CastId = sk.Id;
            qhcCast[a.Id] = new QhcCast { Sd = sk, T = t.Id };
            s.CastN++; s.CastId = sk.Id; if (ps != null) { ps.CastN = s.CastN; ps.CastId = sk.Id; }
        }
        static double QhcReach(SkillDef sk, Actor t) => sk.Kind == "nova" ? Math.Max(1, sk.Radius * 0.8) : Math.Max(1, sk.Range + t.R * 0.6);

        /// <summary>Một đòn tay đôi trúng: hiệu ứng chiêu ở chỗ người bị đánh, sát thương tính bằng Hit như mọi đòn giữa người với người</summary>
        void QhcStrike(Actor a, SkillDef sd, Actor t)
        {
            Emit(new FxEvent { Fx = sd.Fx, X = t.X, Y = t.Y, Dir = a.Dir, R = Math.Max(1, sd.Radius), Color = sd.Color, Src = a.Id });
            Hit(a, t, QhcCoef(a, sd), sd);
        }

        /// <summary>
        /// Một đấu thủ gục (BfDown gọi, multi_death.lua, team_death.lua): bị loại, không hồi sinh; người hạ là đấu thủ phe khác thì cộng một người
        /// hạ (trận 2 Quần hùng chiến người chơi hạ được 1 vàng). Người chơi gục ở Quần hùng chiến là bị loại; Đội chiến thì bị loại khi cả đội gục.
        /// Còn một người (một đội) đứng thì ngã ngũ
        /// </summary>
        void QhcDown(Actor a, double src)
        {
            var b = Bf; var q = b.Qhc; if (q.Out.Contains(a.Id)) return;
            int vs = QhcSide(a.Id); if (vs < 0) return;
            q.Out.Add(a.Id);
            if (a.Kind == "bf") { a.State = "dead"; a.StateT = 0; a.Buffs = new List<Buff>(); a.Path = new List<Pt>(); if (ally.TryGetValue(a.Id, out var s0)) { s0.Down = double.PositiveInfinity; s0.Pend = null; } qhcCast.Remove(a.Id); }
            int ks = QhcSide(src); string killer = null;
            if (ks >= 0 && ks != vs)
            {
                q.TeamKills[ks] = (q.TeamKills.TryGetValue(ks, out var tk) ? tk : 0) + 1;
                if (src == Player.Id)
                {
                    b.MyKills++; killer = C.Name;
                    Emit(new KillEvent { Mob = "bf", Name = a.Name, X = a.X, Y = a.Y, Xp = 0, Lvl = a.Lvl });
                    if (!q.Team && q.Round == 2) { C.Money += TrangBiBo.Money(QuanHung.KILL_VANG_2); Log($"Hạ {a.Name}, nhận được {Js.Grp(QuanHung.KILL_VANG_2)} tiền vàng.", "good"); }
                }
                else { q.Kills[src] = (q.Kills.TryGetValue(src, out var kk) ? kk : 0) + 1; killer = q.Names.TryGetValue(src, out var nm) ? nm : null; }
            }
            // Thông báo trong trận như Msg2MSAll của server, chỉ khi dính tới người chơi hay đồng đội cho khỏi tràn nhật ký
            if (vs == 0 || ks == 0) Log(killer != null ? $"{killer} đã giết {a.Name}." + (ks == 0 && src == Player.Id ? $" Hiện đã đánh bại {b.MyKills} người." : "") : $"{a.Name} bị loại khỏi lôi đài.", vs == 0 ? "bad" : "good");
            int left = QhcLeft(out int sides); bool meUp = QhcAlive(Player), teamUp = meUp || Allies.Exists(QhcAlive);
            if (!q.Team) { if (!meUp) { q.Over = "out"; q.Place = left + 1; } else if (left == 1) q.Over = "win"; }
            else { if (!teamUp) { q.Over = "out"; q.Place = sides + 1; } else if (sides == 1) q.Over = "win"; }
            Rev++;
        }

        /// <summary>
        /// Hết giờ (hundred_timer.lua, team_game_timer.lua ReportBattleState): không ai gục thì hòa, mọi người nhận thưởng thua; có người gục thì người
        /// (đội) hạ nhiều nhất trong số còn đứng thắng, cùng số thì cùng thắng; người (đội) còn đứng khác nhận thưởng thua
        /// </summary>
        void QhcTimeUp()
        {
            var q = Bf.Qhc;
            if (q.Out.Count == 0) { q.Over = "draw"; return; }
            if (!q.Team)
            {
                var alive = QhcFighters(); int top = 0;
                foreach (var a in alive) top = Math.Max(top, a == Player ? Bf.MyKills : q.Kills.TryGetValue(a.Id, out var k) ? k : 0);
                int n = 0; bool me = false;
                foreach (var a in alive) if ((a == Player ? Bf.MyKills : q.Kills.TryGetValue(a.Id, out var k) ? k : 0) == top) { n++; if (a == Player) me = true; }
                q.Winners = Math.Max(1, n); q.Over = me ? "win" : "lose"; return;
            }
            var live = new HashSet<int>(); foreach (var a in QhcFighters()) live.Add(QhcSide(a.Id));
            int best = -1, m = 0;
            foreach (int sd in live) best = Math.Max(best, q.TeamKills.TryGetValue(sd, out var k) ? k : 0);
            foreach (int sd in live) if ((q.TeamKills.TryGetValue(sd, out var k) ? k : 0) == best) m++;
            q.Winners = Math.Max(1, m);
            q.Over = live.Contains(0) && (q.TeamKills.TryGetValue(0, out var mk) ? mk : 0) == best ? "win" : "lose";
        }

        /// <summary>
        /// Kết toán (đầu nhịp sau khi ngã ngũ): thưởng theo trận và kết quả, ghi kết quả, dọn trận, về lại chỗ báo danh. Quần hùng chiến trận 1: thắng
        /// PayAward(2), thua, bị loại hay hòa PayAward(1). Đội chiến trận 1: thắng PayAward(4), hết giờ còn đứng mà thua hay hòa PayAward(3), cả đội bị
        /// loại không có thưởng (server xóa đội khỏi trận trước lúc phát). Trận 2 không có PayAward: thắng nhận phần tổng phí, chia đều người (đội) cùng thắng
        /// </summary>
        void QhcEnd()
        {
            var b = Bf; var q = b.Qhc; var c = C; string res = q.Over;
            string name = QuanHung.Name(q.Team) + " trận thứ " + q.Round;
            string head = res == "win" ? "thắng" : res == "draw" ? "hòa, không ai thương vong" : res == "out" ? (q.Team ? "cả đội bị loại" : "bị loại") : res == "quit" ? "rời lôi đài giữa trận, không có thưởng" : "thua";
            int left = QhcLeft(out int sides);
            Log($"{name} kết thúc: {head}. Bạn hạ {b.MyKills} người" + (q.Team ? $", đội hạ {QhcTeamKills} người" : "") + (res == "out" && q.Place > 0 ? $", xếp thứ {q.Place}/{(q.Team ? q.Teams : q.Total)}" : "") + $", còn {(q.Team ? sides + " đội" : left + " người")} đứng trên đài.", res == "win" ? "good" : "info");
            if (res == "quit") { }
            else if (q.Round == 1)
            {
                if (!q.Team) QhcPay(res == "win" ? 2 : 1);
                else if (res == "win") QhcPay(4);
                else if (res != "out") QhcPay(3);
            }
            else if (res == "win" && q.Pool > 0)
            {
                double vang = Math.Floor(q.Pool * (q.Team ? QuanHung.DC_BONUS_RATE : QuanHung.BONUS_RATE) / Math.Max(1, q.Winners) * 100) / 100;
                c.Money += TrangBiBo.Money(vang); Log($"Theo quy tắc nhận được phần thưởng {Js.Grp(vang)} vàng.", "good");
            }
            BfClear(); Enter(b.BackMap, b.BackAt); if (Dead) { Player.State = "idle"; Player.Hp = Player.St.HpMax; }
            // Thời gian chờ chiêu, thuốc về 0 khi rời lôi đài (Game.Duel.cs DuelResetCds)
            DuelResetCds();
            Rev++;
        }

        /// <summary>Rời trận trước khi ngã ngũ (lệnh "ra", đổi map): rời lôi đài như OnLeave của server, không có thưởng</summary>
        public void LeaveQhc()
        {
            if (Bf?.Qhc == null) return; var q = Bf.Qhc;
            if (q.Over == null) q.Over = "quit";
            QhcEnd();
        }

        /// <summary>Đồng đội của người chơi trong trận (Đội chiến) cộng đội tạm rời (Quần hùng chiến), để BfClear trả về đội sau trận</summary>
        List<KeyValuePair<Actor, AllyState>> QhcParty()
        {
            var q = Bf?.Qhc; if (q == null) return null;
            var l = new List<KeyValuePair<Actor, AllyState>>(qhcStash); qhcStash.Clear();
            foreach (var a in Allies) if (ally.TryGetValue(a.Id, out var s)) l.Add(new KeyValuePair<Actor, AllyState>(a, s));
            return l;
        }
        /// <summary>Trả đội về sau trận: đầy máu, nội lực, đứng dậy; vào map kế thì PlaceAllies xếp quanh người chơi</summary>
        void QhcRestore(List<KeyValuePair<Actor, AllyState>> keep)
        {
            qhcCast.Clear();
            for (int i = 0; i < keep.Count; i++)
            {
                var a = keep[i].Key; var s = keep[i].Value;
                a.Hp = a.St.HpMax; a.Mp = a.St.MpMax; a.State = "idle"; a.StateT = 0; a.Buffs = new List<Buff>(); a.Path = new List<Pt>(); a.Target = 0;
                s.Down = 0; s.Pend = null; s.Back = false; s.Slot = Allies.Count;
                Allies.Add(a); ally[a.Id] = s;
            }
        }

        /// <summary>
        /// PayAward của server (bwhead.lua): 1, 2 Quần hùng chiến thua, thắng; 3, 4 Đội chiến thua, thắng. Mỗi loại chỉ lần nhận đầu trong ngày (giờ Việt
        /// Nam, c.Mats K_DAY, K_DC_DAY). Kinh nghiệm cộng đúng số server như các việc JX2; vật phẩm khóa; RNG riêng
        /// </summary>
        void QhcPay(int type)
        {
            var c = C; bool dc = type >= 3; string key = dc ? QuanHung.K_DC_DAY : QuanHung.K_DAY; double day = Economy.DayOf(c.Epoch);
            if (c.Mats[key] == day) { Log($"Bạn đã nhận phần thưởng {QuanHung.Name(dc)} hôm nay, không thể nhận nữa!", "info"); return; }
            c.Mats[key] = day;
            double xp = 0, fame = QuanHung.FAME, vang = 0; var got = new List<string>();
            void give(string id, double n)
            {
                var k = Shops.MatKey(id, true); c.Mats[k] = Math.Max(0, c.Mats[k]) + n; var gl = ItemLooks.Goods(id);
                got.Add($"{Js.Grp(n)} {gl?.Name ?? id}"); Emit(new LootEvent { Kind = "item", Text = gl?.Name ?? id, N = n, Q = gl?.Quality ?? 1 });
            }
            switch (type)
            {
                case 1: vang = QuanHung.VANG; xp = QuanHung.XP_LOSE; if (qhcRng.Chance(QuanHung.P_BN_LOSE)) give(QuanHung.BAT_NHA_NHO, 1); break;
                case 2: vang = QuanHung.VANG; xp = qhcRng.Chance(QuanHung.P_WIN_BIG) ? QuanHung.XP_WIN_BIG : QuanHung.XP_WIN; if (qhcRng.Chance(QuanHung.P_BN_WIN)) give(QuanHung.BAT_NHA_NHO, 1); break;
                case 3: xp = QuanHung.DC_XP_LOSE; if (qhcRng.Chance(QuanHung.DC_P_MAM_LOSE)) give(QuanHung.BAT_NHA, 1); break;
                default:
                    xp = QuanHung.DC_XP_WIN;
                    if (qhcRng.Chance(QuanHung.DC_P_BIG)) xp += QuanHung.DC_XP_BIG;
                    if (qhcRng.Chance(QuanHung.DC_P_TT)) give(QuanHung.THIEN_THACH, QuanHung.DC_TT_N);
                    if (qhcRng.Chance(QuanHung.DC_P_MAM_WIN)) give(QuanHung.BAT_NHA, 1);
                    if (qhcRng.Chance(QuanHung.DC_P_HUGE)) xp += QuanHung.DC_XP_HUGE;
                    break;
            }
            if (vang > 0) c.Money += TrangBiBo.Money(vang);
            GainFame(fame);
            Log($"Thưởng {QuanHung.Name(dc)}: {Js.Grp(xp)} kinh nghiệm, {Js.Grp(fame)} danh vọng" + (vang > 0 ? $", {Js.Grp(vang)} vàng" : "") + (got.Count > 0 ? ", " + string.Join(", ", got) : "") + ".", "good");
            GainXp(xp);
        }

        /// <summary>Đã nhận thưởng PayAward hôm nay chưa (thẻ Hoạt động, hội thoại đọc)</summary>
        public bool QhcPaidToday(bool team) => C.Mats[team ? QuanHung.K_DC_DAY : QuanHung.K_DAY] == Economy.DayOf(C.Epoch);
    }
}
