// Giang hồ 100 bot, vòng 2 (docs/thiet-ke/giang-ho.md): bot đang online ở cùng map với người chơi hiện thân thành nhân vật thật (Kind "pc"),
// tối đa GhViewCap con. Trong thành đi dạo quanh mốc, ghé NPC; ở map luyện công đánh quái thật ở bãi gần mốc bằng chiêu của phái (phát
// chiêu qua AllyResolve như đồng đội, đạn và vùng mang Friendly nên chỉ trúng quái). Bot không vào đội, không chia kinh nghiệm hay đồ:
// quái do bot hạ không cho người chơi gì (PcKillMob). Tranh quái với người chơi thì bot nói trên kênh Lân cận. Không lưu: vào map là dựng lại.
using System;
using System.Collections.Generic;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Bot giang hồ đang hiện thân trên map này (Kind "pc")</summary>
        public List<Actor> Pcs = new List<Actor>();
        /// <summary>Số lần bot nhảy vào quái người chơi đang đánh trong phiên (đo nhịp cướp quái)</summary>
        public int GhKsTimes;
        /// <summary>Trần số bot hiện thân (Runtime đặt theo mức đồ họa: điện thoại 10, máy tính 24)</summary>
        public int GhViewCap = 24;

        sealed class PcState
        {
            public GhLive G; public Char C; public List<SkillDef> Kit; public JsMap<double> Cds = new JsMap<double>();
            public int CastN; public string CastId;
            public SkillDef Pend; public double PendX, PendY, PendT, Think, PotCd, MpPotCd, Quiet, Down, Idle;
            /// <summary>Mốc: chỗ dạo quanh (thành) hoặc tâm bãi (map luyện công)</summary>
            public double Ax, Ay;
            /// <summary>Ô kề đang bước sang khi đuổi mà kẹt góc nhìn (PcChase) và giây còn được bước</summary>
            public Pt SideTo; public double SideT;
            /// <summary>Câu vừa nói (bong bóng trên đầu) và giây còn hiện</summary>
            public string Bubble; public double BubbleT;
            /// <summary>
            /// PK (vòng 6): đang đánh người chơi; đang giao chiến với người chơi; bị người chơi đánh khi vô can (Luyện công, chưa gây sự); đã tự
            /// gây sự; vừa bị người chơi đánh; số bình đã uống trong lần giao chiến; chiêu đang niệm nhắm người chơi
            /// </summary>
            public bool Hostile, Engaged, Provoked, ByPlayer, PendVs; public int PvpPots;
            /// <summary>
            /// Bộ não PK (Game.GiangHo.PkAi.cs): xung kích đang lao (quãng còn lại, hướng, tốc độ); bước né đang chạy, giây còn được chạy, giây
            /// chờ trước lần né sau; chiêu đang nhắm mình (vật nhận diện), giây phản xạ còn lại, có chịu trận không; khoảng cách tới người chơi
            /// nhịp trước và tốc độ người chơi giãn ra
            /// </summary>
            public double RushLeft, Rx, Ry, RushV;
            public Pt DodgeTo; public double DodgeT, DodgeCd;
            public object Threat; public double React; public bool Stay;
            /// <summary>Giây đã chờ né mối nguy hiện tại mà chưa né được (bot giang hồ thôi chờ sau 0,5 giây, PcFight)</summary>
            public double ThreatT;
            public double PrevD, Run;
            /// <summary>Tay nghề PK cố định (0..1) cho người đánh không phải bot giang hồ (boss sư môn); âm là tính theo hồ sơ bot (PcKnack)</summary>
            public double Knack = -1;
            /// <summary>Cướp quái: giờ (đồng hồ giang hồ) cân nhắc lần tới, giờ hết thời gian chờ sau lần cướp trước</summary>
            public double KsAt, KsCdUntil;
            /// <summary>Vòng 8: đang hôi trái cây người chơi (luật kẻ hôi trái, Game.Plant.cs); đang ra thu cây của mình</summary>
            public Robber Rob; public GhTree Tree;
            /// <summary>
            /// PK vòng B (Game.GiangHo.DoSat.cs): bộ chiêu đánh quái và bộ chiêu PK đầy đủ của nhân vật dựng như người chơi (Kit trỏ tới một trong
            /// hai), hạng đồ (FighterBuild.TIERS), lực chiến lúc dựng
            /// </summary>
            public List<SkillDef> FarmKit, PkKit; public int Tier; public double Pow;
            /// <summary>
            /// Đồ sát: lúc cân nhắc gây sự lần sau; đang chạy trốn tới lúc nào, chạy về đâu; bot gọi mình tới đánh hội đồng; lúc vào giao chiến;
            /// lúc được nói câu kế. Lúc được gây sự lại, nuôi thù nằm ở DsMem theo bot (giữ qua lần hiện thân sau)
            /// </summary>
            public double DsAt, FleeUntil, FleeFar, FleeFarAt; public Pt FleeTo; public GhLive CalledBy; public double FightAt, TalkAt;
            /// <summary>Trí nhớ đồ sát của bot này (Game.DsMemOf)</summary>
            public DsMem Mem;
            /// <summary>
            /// Kịch bản hiện thân (Game.GiangHo.Script.cs, mục 14 của giang-ho.md): việc đang diễn ("vao" đi vào chỗ làm việc, "npc" đứng ở NPC,
            /// "dieutra", "cay", "treo", "tutap", "didung"; null là đi dạo, đánh quái như cũ); việc, nhiệm vụ, bước, hội ở tầng thế giới lúc dựng
            /// kịch bản (khác đi là dựng lại); điểm đích, điểm quay mặt về; giây còn lại của lượt đứng; lần nghĩ kế, lần quét quái kế (đồng hồ
            /// giang hồ); thời gian dồn khi ở xa và số nhịp đã bỏ; đã tới chỗ, có quay mặt
            /// </summary>
            public string Job, KAct; public GhQuest KQ; public int KStep; public GhMeet KMeet;
            public double Gx, Gy, Fx, Fy, JobT, NextAt, ScanAt, Lag; public int Far; public bool Arrive, Face;
            /// <summary>
            /// Dáng (WorldView đọc khi đứng yên): ngồi thiền, nói chuyện với NPC, động tác JX2 đang làm ("clip:采药"…) và giây còn làm; thú cưỡi
            /// đang cưỡi; cú khinh công đang bay và lúc được nhảy lại; đã vẫy chào người chơi
            /// </summary>
            public bool Sit, Talk, Waved; public string Emote, Ride; public double EmoteT, LeapAt; public LeapRun Leap;
            /// <summary>
            /// Đang đi ra cổng, xa phu để rời map (G4), bị mời đi nhường chỗ (không hủy lượt đi), giây còn được đi; cây đang chăm (việc trồng cây);
            /// đang bị quái đánh (lần nghĩ trước)
            /// </summary>
            public bool Leave, Evict, Hunted; public double LeaveT; public GhTree Care;
            /// <summary>Số chỗ đã điều tra ở bước nhiệm vụ đang làm</summary>
            public int Looks;
            /// <summary>Bot làm cùng bước nhiệm vụ với người chơi quyết giành vật, thủ lĩnh ở bước này (G2); vật đang đi giành</summary>
            public bool Grab; public QObj GrabObj;
        }
        /// <summary>Map của lần đồng bộ hiện thân trước: khác map đang đứng là vừa vào map, bot đã ở sẵn thì đứng sẵn ở chỗ làm việc</summary>
        string pcSyncMap;
        readonly Dictionary<double, PcState> pcs = new Dictionary<double, PcState>();
        /// <summary>Sát thương người chơi và bot gây lên từng con quái (để biết ai cướp quái của ai); chỉ ghi khi có bot hiện thân</summary>
        sealed class KsTally { public double Pl, Pc; public double PcId; }
        readonly Dictionary<double, KsTally> ks = new Dictionary<double, KsTally>();

        /// <summary>Bot hiện thân có id này; null nếu không phải</summary>
        Actor PcOf(double id) { if (Pcs.Count == 0) return null; foreach (var a in Pcs) if (a.Id == id) return a; return null; }
        /// <summary>Bong bóng chat trên đầu một bot hiện thân; null khi không có</summary>
        public string PcBubble(Actor a) => pcs.TryGetValue(a.Id, out var s) && s.BubbleT > 0 ? s.Bubble : null;
        /// <summary>Hồ sơ giang hồ của một bot hiện thân (tên, phái, tính cách)</summary>
        public GhDef PcDef(Actor a) => pcs.TryGetValue(a.Id, out var s) ? s.G.Def : OffDefOf(a);

        /// <summary>Bỏ mọi bot hiện thân (đổi map, vào lôi đài, phó bản, Thử võ công)</summary>
        void PcClear() { foreach (var a in Pcs) { PkForget(a); PkDrop(a); } Pcs.Clear(); pcs.Clear(); ks.Clear(); }

        /// <summary>
        /// Mỗi lần tầng thế giới cập nhật: bot online đang ở map này thì hiện thân (giữ con đang có trước, rồi theo thứ tự dàn), tới trần
        /// GhViewCap; bot thoát game, đổi việc, đi xa người chơi quá PC_FAR ô thì biến mất
        /// </summary>
        void PcSync()
        {
            long t0 = GhProfOn ? System.Diagnostics.Stopwatch.GetTimestamp() : 0;
            PcSync0();
            if (GhProfOn) { GhProf[1] += System.Diagnostics.Stopwatch.GetTimestamp() - t0; GhProfN[1]++; }
        }

        void PcSync0()
        {
            if (Duel != null || Dungeon != null || Testing != null || InArena || Bf != null) { if (Pcs.Count > 0) PcClear(); return; }
            var p = Player; string here = Map.Def.Id;
            // Lần đồng bộ đầu sau khi vào map: bot đã ở sẵn thì đứng sẵn ở chỗ làm việc; về sau bot mới tới vào qua cổng, xa phu (G4)
            bool fresh = pcSyncMap != here; pcSyncMap = here;
            for (int i = Pcs.Count - 1; i >= 0; i--)
            {
                var a = Pcs[i]; var s = pcs[a.Id];
                // Bot đang hôi trái cây người chơi không biến vì người chơi đứng xa (đang làm việc với cây của người chơi)
                bool stay = s.G.On && s.G.S.Map == here && !GhInParty(s.G), near = Dist(a.X, a.Y, p.X, p.Y) < GiangHo.PC_FAR || s.Rob != null;
                if (stay && near && (a.Hp > 0 || s.Down > 0) && i < GhViewCap) { if (s.Leave && !s.Evict) PcLeaveCancel(a, s); continue; }
                // Đổi việc, thoát game: đi tới cổng hay xa phu gần nhất rồi mới biến (G4); gục, đi xa, vào đội, quá trần thì biến tại chỗ như cũ
                if (!stay && near && a.Hp > 0 && !s.Hostile && !s.Engaged && s.Rob == null && !GhInParty(s.G) && i < GhViewCap && (s.Leave || PcLeaveStart(a, s))) continue;
                // Bot đi đường đã đi khuất (quá PC_FAR ô): coi như đã qua map, sang map phía bên kia
                if (stay && !near && s.Job == "didung" && s.G.Act == "didung") GhTripDone(s.G, s.G.To);
                PcRemove(a, s);
            }
            // Ưu tiên (mục 14): bot tương tác với người chơi hay làm cùng việc, cùng bãi; rồi bot làm việc có mục đích (sạp đứng trước trong cùng
            // mức, tối đa STALL_VIEW phần trần để còn chỗ cho người đi lại); rồi luyện công, treo máy; dạo thành sau cùng
            var cand = pcCand; cand.Clear();
            for (int i = 0; i < Gh.Count; i++)
            {
                var g = Gh[i];
                // Người của đám đông boss thế giới do WbCrowdSync dựng quanh boss (Game.WorldBoss.Crowd.cs)
                if (!g.On || g.S.Map != here || GhInParty(g) || WbHolds(g) || PcOfBot(g) != null || GhJobFar(g)) continue;
                cand.Add((g, PcPrio(g, null) * 2 + (g.Stall ? 1 : 0), i));
            }
            if (cand.Count == 0) return;
            cand.Sort((x, y) => x.k != y.k ? y.k.CompareTo(x.k) : x.i.CompareTo(y.i));
            int stalls = 0, stallCap = (int)Math.Ceiling(GhViewCap * GiangHo.STALL_VIEW), next = 0;
            foreach (var s in pcs.Values) if (s.G.Stall) stalls++;
            for (; next < cand.Count && Pcs.Count < GhViewCap; next++)
            {
                var g = cand[next].g;
                if (g.Stall && stalls >= stallCap) continue;
                int n0 = Pcs.Count; PcSpawn(g, null, fresh); if (Pcs.Count > n0 && g.Stall) stalls++;
            }
            // Đủ trần mà còn bot ưu tiên cao hơn người đang dạo vu vơ, luyện công: mời một người như vậy rời map qua cổng (mỗi lần đồng bộ một người)
            while (next < cand.Count && cand[next].g.Stall && stalls >= stallCap) next++;
            if (next < cand.Count && Pcs.Count >= GhViewCap) PcEvict(cand[next].k / 2);
        }

        /// <summary>Danh sách bot chờ hiện thân (dùng lại giữa các lần đồng bộ): bot, mức ưu tiên × 2 (+1 nếu bày sạp), thứ tự trong dàn</summary>
        readonly List<(GhLive g, int k, int i)> pcCand = new List<(GhLive, int, int)>();

        /// <summary>
        /// Mức ưu tiên hiện thân của bot (s: trạng thái hiện thân, null khi chưa hiện thân): PRIO_TALK khi đang hỏi mua đồ người chơi, đánh nhau
        /// với người chơi, hôi trái, làm cùng việc nhiệm vụ với người chơi, hay đánh quái ở bãi người chơi đang đứng; PRIO_JOB khi làm nhiệm vụ,
        /// trồng cây, đi đường hay bày sạp; PRIO_GRIND khi tụ tập, luyện công, treo máy ở map ngoài; PRIO_IDLE khi dạo thành, treo máy trong thành
        /// </summary>
        int PcPrio(GhLive g, PcState s)
        {
            if (s != null && (s.Hostile || s.Engaged || s.Rob != null)) return GiangHo.PRIO_TALK;
            if (Offer != null && Offer.Bot == g.Def.Id) return GiangHo.PRIO_TALK;
            if (g.Act == "nhiemvu" && g.Q != null && C.Quests != null && C.Quests.Has(g.Q.Def.Id)) return GiangHo.PRIO_TALK;
            bool town = Map.Def.Town == true;
            if (s != null && !town && (g.Act == "luyen" || g.Act == "treomay" || g.Act == "nhiemvu") && Dist(s.Ax, s.Ay, Player.X, Player.Y) < GiangHo.PC_ENGAGE + 4) return GiangHo.PRIO_TALK;
            if (g.Stall || g.Act == "nhiemvu" || g.Act == "trongcay" || g.Act == "didung") return GiangHo.PRIO_JOB;
            // Tụ tập đứng yên cả hội nên xếp sau người đi việc, trước người dạo vu vơ [Đ]; treo máy trong thành chỉ ngồi yên nên xếp cùng người
            // dạo thành (người đi lại làm thành phố sống động hơn)
            if (g.Act == "tutap") return GiangHo.PRIO_GRIND;
            return !town ? GiangHo.PRIO_GRIND : GiangHo.PRIO_IDLE;
        }

        /// <summary>
        /// Mời một bot ưu tiên thấp hơn than (chỉ người dạo thành, luyện công, treo máy, đang rảnh) rời map qua cổng (now: biến ngay); người ưu tiên thấp
        /// nhất, xa người chơi nhất đi trước. false là không có ai để mời
        /// </summary>
        bool PcEvict(int than, bool now = false, int maxPr = GiangHo.PRIO_GRIND)
        {
            Actor pick = null; PcState ps = null; int pp = int.MaxValue; double pd = -1;
            foreach (var a in Pcs)
            {
                var s = pcs[a.Id]; if (s.Leave || a.Hp <= 0 || s.Tree != null || s.G.Stall || WbHolds(s.G)) continue;
                int pr = PcPrio(s.G, s); if (pr > maxPr || pr >= than) continue;
                double d = Dist(a.X, a.Y, Player.X, Player.Y);
                if (pr < pp || pr == pp && d > pd) { pick = a; ps = s; pp = pr; pd = d; }
            }
            if (pick == null) return false;
            GhSendAway(ps.G);
            // now: bỏ ngay để có chỗ liền (kẻ hôi trái cần hiện thân ngay)
            if (!now && PcLeaveStart(pick, ps)) ps.Evict = true; else PcRemove(pick, ps);
            return true;
        }

        /// <summary>Bỏ một bot hiện thân khỏi map (đang ôm trái thì báo)</summary>
        void PcRemove(Actor a, PcState s)
        {
            if (s.Rob?.Carry != null) Log($"{s.G.Def.Name} đã ôm mất một trái.", "bad");
            PkForget(a); PkDrop(a); Pcs.Remove(a); pcs.Remove(a.Id); bfNmOf.Remove(a.Id); bfNmAt.Remove(a.Id);
        }

        /// <summary>
        /// Dựng nhân vật thật cho bot (như đồng đội: tiềm năng dồn vào tiềm năng chính, chiêu theo cấp, đồ JX2 hợp giới tính, nhánh) rồi đặt lên
        /// map. fresh: bot đã ở sẵn lúc người chơi vào map (đứng sẵn ở chỗ làm việc); không thì bot mới tới, hiện ra ở cổng hay xa phu gần người
        /// chơi rồi đi vào (G4; không có lối nào trong tầm thì xuất hiện ngoài khung nhìn như cũ). Bot đi đường luôn vào từ một lối
        /// </summary>
        void PcSpawn(GhLive g, Pt fixedAt = null, bool fresh = true)
        {
            var d = g.Def; double lv = Math.Max(1, Math.Floor(g.S.Lvl));
            // Người của đám đông boss thế giới hiện thân quanh boss (Game.WorldBoss.Crowd.cs)
            var at = fixedAt ?? WbSpotFor(g); Pt home = null; bool own = at == null && !g.Stall;
            if (at == null) at = g.Stall ? StallSpot(d) : PcSpot(lv, out _, out _);
            if (at == null) return;
            if (own && (!fresh || g.Act == "didung")) { var gt = PcGateIn(); if (gt != null) { home = at; at = new Pt(gt.X, gt.Y); } }
            double ax = (home ?? at).X, ay = (home ?? at).Y; if (!g.Stall) PcSpot(lv, out ax, out ay, home ?? at);
            // Bot đã bái sư là nhân vật đầy đủ như người chơi cùng cấp (đồ bộ sư môn, tiềm năng theo build, chiêu chủ lực luyện trước, mật tịch theo
            // hạng; Chars.BuildFighter như đấu thủ lôi đài, chủ dự án 26/12/2026); Tân Thủ giữ cách dựng cũ
            var kit = new List<SkillDef>(); int tier = GhTier(g); bool fighter = lv >= Skills.SECT_JOIN_LVL && !string.IsNullOrEmpty(d.Branch);
            var c = fighter ? GhFighter(g, lv, tier) : PcChar(d, lv, kit);
            if (fighter) kit = PcFarmKit(c);
            var st = Chars.CalcStats(c);
            var a = new Actor
            {
                Id = nid++, Kind = "pc", Name = d.Name, Lvl = lv, X = at.X, Y = at.Y, Px = at.X, Py = at.Y, Dir = GhNext() * 6.28, R = 0.3,
                Hp = st.HpMax, Mp = st.MpMax, St = st, Buffs = new List<Buff>(), State = "idle", StateT = 0, CastDur = 0, Path = new List<Pt>(), Target = 0, Look = Chars.LookOf(c),
            };
            if (g.Stall) a.Dir = 1.57;
            var ps = new PcState { G = g, C = c, Kit = kit, FarmKit = kit, Tier = tier, Ax = ax, Ay = ay, Idle = GhNext() * 6 };
            // Dàn nhịp nghĩ của các bot lệch nhau (nhẹ máy)
            ps.NextAt = ghClock + GhNextA() * GiangHo.PC_THINK_MAX; ps.ScanAt = ghClock + GhNextA() * GiangHo.PC_THINK_MIN;
            if (fighter)
            {
                // Bộ não PK chung gắn từ lúc hiện thân: yếu quyết của mật tịch theo hạng sửa chiêu, chỉ số (dòng kích hoạt của đồ đang mặc ở Game.ActorProcs.cs)
                var k = PkNew(a, c); PkJue(k, c, st, tier); a.Hp = st.HpMax; a.Mp = st.MpMax;
                ps.PkKit = PkKit(k, c, c.Sect, c.Branch, lv); ps.Pow = Chars.Power(st, lv, Skills.DmgOf(c.Sect, c.Branch));
                // Nga Mi buff đi kèm như người chơi (Game.ChienTruong.NgaMi.cs, 02/01/2027 mọi bot đủ hệ thống): theo cấp, hạng, trùng sinh của bot
                BfNmNew(a, tier, c.Rebirth); BfNmBuff(a);
            }
            Pcs.Add(a); pcs[a.Id] = ps;
            if (!own) return;
            // Kịch bản theo việc ở tầng thế giới: đã ở sẵn thì đứng luôn ở chỗ làm việc; vào từ cổng thì đi tới chỗ đó (việc không có chỗ riêng
            // thì đi tới chỗ dạo, bãi đã chọn)
            PcJobBuild(a, ps);
            // Map ngoài không có bãi nào trong tầm quanh người chơi (người chơi đứng ở cổng vào, map rộng): bot luyện công, treo máy loanh quanh khu
            // người chơi, cách 5 tới 14 ô, thay vì đứng ngoài khung nhìn (mục 14.9) [Đ]; bot Đồ sát vẫn ở xa như cũ (không đặt sát người chơi rồi
            // lao vào đánh ngay lúc người chơi vừa vào map)
            if (ps.Job == null && Map.Def.Town != true && g.Act != "didung" && BotPkMode(g.Def) != "dosat" && ps.Ax == (home ?? at).X && ps.Ay == (home ?? at).Y)
            {
                double an = GhNextA() * 6.283, rr = 5 + GhNextA() * 9;
                var q = PathFind.NearestFree(Map, new Pt(Player.X + JsMath.Cos(an) * rr, Player.Y + JsMath.Sin(an) * rr));
                // Đã ở sẵn lúc người chơi vào map thì đứng luôn ở đó; bot mới tới thì đi vào
                if (q != null) { ps.Ax = q.X; ps.Ay = q.Y; if (fresh && home == null) { a.X = a.Px = q.X; a.Y = a.Py = q.Y; } else home = q; }
            }
            if (home == null) { if (ps.Job != null && ps.Job != "didung") PcPlace(a, ps); }
            else if (ps.Job == null) PcGoJob(a, ps, "vao", home);
        }

        /// <summary>
        /// Hạng đồ của bot giang hồ (FighterBuild.TIERS) [Đ]: quỹ giang hồ đã nâng đồ hai bậc hay cường hóa từ 6 là hạng cao nhất (như người chơi
        /// chịu chơi), nâng một bậc là hạng giữa; hạng theo hồ sơ (DoSat.ProfileTier, chăm cày, hiếu chiến) cao hơn thì lấy hạng đó
        /// </summary>
        int GhTier(GhLive g)
        {
            var gs = g.S; double gear = gs?.Gear ?? 0, plus = gs?.Plus ?? 0;
            return Math.Max(gear >= 2 || plus >= 6 ? 2 : gear >= 1 ? 1 : 0, DoSat.ProfileTier(g.Def));
        }

        /// <summary>
        /// Nhân vật đầy đủ của bot (Chars.BuildFighter) ở cấp lv, hạng tier, trùng sinh riêng; cấp cường hóa quỹ giang hồ đã nâng (GhBot.Plus) cộng
        /// thêm trên mức của hạng, tối đa Items.PLUS_MAX (02/01/2027, trước đó chỉ giữ theo quỹ khi cao hơn nên bot hạng cao nhất được nâng mà không mạnh lên)
        /// </summary>
        Char GhFighter(GhLive g, double lv, int tier)
        {
            var d = g.Def;
            var c = Chars.BuildFighter(new FighterSpec { Name = d.Name, Gender = d.Female ? "nu" : "nam", Sect = d.Sect, Branch = d.Branch, Lvl = lv, Rebirth = g.S?.Rebirth ?? 0, Tier = tier, Epoch = C.Epoch, Seed = GiangHo.Mix(GiangHo.Hash(d.Id), (uint)lv) });
            double plus = g.S?.Plus ?? 0;
            // Trang sức không cường hóa được (chủ dự án chốt 29/12/2026, Items.IsJewel)
            if (plus > 0) foreach (var sl in Items.SLOTS) { var it = c.Equip[sl]; if (it != null && !Items.IsJewel(it)) it.Plus = Math.Min(Items.PLUS_MAX, it.Plus + plus); }
            return c;
        }

        /// <summary>Bộ chiêu đánh quái của nhân vật c như PcChar: bỏ bị động, gọi thú, hồi máu, tụ khí, trận, bẫy, tường; vũ đạo, cầm khúc không giữ người, tối đa 8 nhịp</summary>
        static List<SkillDef> PcFarmKit(Char c)
        {
            var kit = new List<SkillDef>(); var all = new List<SkillDef>(Skills.Of(c.Sect, c.Branch)); all.AddRange(Skills.BookOf(c.Sect, c.Branch));
            foreach (var s in all)
            {
                double sl = c.Skills[s.Id]; if (!(sl > 0)) continue;
                // Chiêu trấn phái (SkillDef.Sk) không dùng khi đánh quái: người chơi ảo giữ sát khí cho PK [Đ] (Game.SatKhi.cs)
                if (s.Kind == "passive" || s.Kind == "summon" || s.NeedPet || s.Kind == "heal" || s.Gather || s.Toggle || s.Trap || s.Wall.HasValue || s.Sk > 0) continue;
                var sd = Skills.At(s, sl);
                if (sd.Dance) { sd = sd.CloneDef(); sd.Dance = false; if (Tr(sd.Ticks)) sd.Ticks = Math.Min(sd.Ticks.Value, 8); }
                if (sd.Stealth.HasValue) continue;
                kit.Add(sd);
            }
            return kit;
        }

        /// <summary>
        /// Nhân vật thật của bot ở cấp lv: tiềm năng dồn vào tiềm năng chính, chiêu theo cấp, đồ JX2 hợp giới tính, nhánh (đồ gieo theo bot và
        /// cấp nên lần nào dựng cũng như nhau). kit khác null thì nhận các chiêu đánh bot dùng được (bỏ bị động, gọi thú, bẫy, tường, hồi máu);
        /// chiêu lướt, xung kích chỉ dùng khi PK (PcPickVs), đánh quái thì bỏ qua (PcPick)
        /// </summary>
        Char PcChar(GhDef d, double lv, List<SkillDef> kit)
        {
            var c = Chars.NewChar(d.Name, new NewLook { Gender = d.Female ? "nu" : "nam" }, BotConfig.DefaultBot(), C.Epoch);
            // Dưới cấp bái sư thì như người chơi thật: còn là Tân Thủ, đánh bằng chiêu Tân Thủ (chiêu phái JX2 mở từ cấp 10; trước đây bot cấp
            // thấp không có chiêu nào nên chỉ đứng nhìn, chủ dự án báo 23/12/2026)
            bool newbie = lv < Skills.SECT_JOIN_LVL;
            string sect = newbie ? "tanthu" : d.Sect, branch = newbie ? "" : d.Branch;
            c.Sect = sect; c.Branch = branch; c.Lvl = lv;
            c.Attr = Chars.EmptyAttr(); foreach (var kv in Skills.AttrSplit(null, sect, branch, Chars.TotalPotential(lv, 0))) c.Attr[kv.Key] = kv.Value;
            var sk = new JsMap<double>();
            foreach (var s in Skills.Of(sect, branch))
            {
                if (s.Unlock > lv) continue; double sl = FoeSkillLv(s, lv); sk[s.Id] = sl;
                if (kit == null || s.Kind == "passive" || s.Kind == "summon" || s.NeedPet || s.Kind == "heal" || s.Gather || s.Toggle || s.Trap || s.Wall.HasValue || s.Sk > 0) continue;
                var sd = Skills.At(s, sl);
                if (sd.Dance) { sd = sd.CloneDef(); sd.Dance = false; if (Tr(sd.Ticks)) sd.Ticks = Math.Min(sd.Ticks.Value, 8); }
                kit.Add(sd);
            }
            c.Skills = sk;
            var rng = new Rng(GiangHo.Mix(GiangHo.Hash(d.Id), (uint)lv));
            var wts = Chars.WeaponTypesOf(c); string gender = d.Female ? "nu" : "nam";
            // Quỹ giang hồ (sạp ủy thác) nâng phẩm chất, cường hóa đồ cho bot chăm cày, hiếu chiến (GhBot.Gear, Plus)
            var gs = GhById(d.Id)?.S; double q = Math.Min(3, GiangHo.PC_GEAR_Q + (gs?.Gear ?? 0)), plus = gs?.Plus ?? 0;
            // Bộ não đồ: dòng hợp nhánh nhất trong số lần gieo theo hạng (FighterTier.Hunt), bot hiếu chiến chọn theo PK, bot khác theo luyện công
            int tier = GhById(d.Id) is GhLive gl ? GhTier(gl) : 0, mode = d.War >= GiangHo.WAR_PVP ? GearBrain.PVP : GearBrain.PVE;
            foreach (var sl in Items.SLOTS)
            {
                var it = Items.MakeItem(rng, c.NextId++, sect, lv, q, sl, null, sl == "weapon" && wts.Count > 0 ? wts[0] : null);
                Items.ApplyJx2(it, gender, branch, true); GearBrain.Hunt(it, branch, mode, FighterBuild.TIERS[tier].Hunt); it.Plus = Items.IsJewel(it) ? 0 : plus; c.Equip[sl] = it;
            }
            // Dương Gia đã bái sư cưỡi chiến mã như người chơi (chiêu Horse 2 cần chiến mã)
            Chars.BotWarHorse(c, tier);
            return c;
        }

        /// <summary>
        /// Chỗ xuất hiện, cách người chơi PC_NEAR..PC_SPAWN ô (từ ngoài khung nhìn đi vào): ở thành thì quanh người chơi; ở map luyện công thì
        /// ở bãi hợp cấp gần người chơi nhất, không có thì quanh người chơi. ax, ay là mốc của bot
        /// </summary>
        /// <summary>Chỗ bày sạp: vòng quanh điểm vào thành, mỗi bot một góc và bán kính cố định (sạp tụ thành khu chợ như JX2)</summary>
        Pt StallSpot(GhDef d)
        {
            // Góc cố định theo bot (sạp tụ thành khu chợ); trùng chỗ sạp đang bày (gần hơn STALL_GAP ô) thì thử góc kế của chính bot đó
            var e = Map.Entry; Pt first = null;
            for (int k = 0; k < 8; k++)
            {
                double an = GiangHo.DayRoll(d, k, 41) * 6.28, r = 4 + GiangHo.DayRoll(d, k, 42) * 7;
                var at = PathFind.NearestFree(Map, new Pt(e.X + JsMath.Cos(an) * r, e.Y + JsMath.Sin(an) * r));
                if (at == null) continue;
                first ??= at; bool clash = false;
                foreach (var a in Pcs) if (pcs[a.Id].G.Stall && Dist(a.X, a.Y, at.X, at.Y) < GiangHo.STALL_GAP) { clash = true; break; }
                // Không ngồi đè lên chợ ủy thác
                if (!clash) foreach (var a in Offs) if (Dist(a.X, a.Y, at.X, at.Y) < GiangHo.OFF_STEP - 0.5) { clash = true; break; }
                if (!clash) return at;
            }
            return first;
        }

        /// <summary>
        /// Chỗ xuất hiện và mốc của bot (fixed: đã có chỗ xuất hiện, chỉ tính mốc). Ở thành: mốc là chỗ xuất hiện; ở map luyện công: tâm bãi
        /// gần người chơi, ưu tiên bãi hợp cấp
        /// </summary>
        Pt PcSpot(double lv, out double ax, out double ay, Pt fixedAt)
        {
            var p = Player; ax = fixedAt.X; ay = fixedAt.Y;
            if (Map.Def.Town == true || Map.Camps.Count == 0) return fixedAt;
            Camp best = null; double bd = double.MaxValue;
            foreach (var cp in Map.Camps)
            {
                double d = Dist(cp.X, cp.Y, p.X, p.Y); if (d > GiangHo.PC_FAR - 6) continue;
                double over = cp.Lvl - lv, k = d * GiangHo.CAMP_NEAR_K + (over > 3 ? over * 2 : over < -15 ? -over * 0.3 : 0) + GhNext() * 6;
                if (k < bd) { bd = k; best = cp; }
            }
            if (best != null) { ax = best.X; ay = best.Y; }
            return fixedAt;
        }

        Pt PcSpot(double lv, out double ax, out double ay)
        {
            var p = Player; ax = p.X; ay = p.Y;
            if (Map.Def.Town != true && Map.Camps.Count > 0)
            {
                // Bãi gần người chơi, ưu tiên bãi hợp cấp; bot yếu hơn quái vẫn có lúc vào (rồi chết, lên kênh than như người thật)
                Camp best = null; double bd = double.MaxValue;
                foreach (var cp in Map.Camps)
                {
                    double d = Dist(cp.X, cp.Y, p.X, p.Y); if (d > GiangHo.PC_FAR - 6) continue;
                    double over = cp.Lvl - lv, k = d * GiangHo.CAMP_NEAR_K + (over > 3 ? over * 2 : over < -15 ? -over * 0.3 : 0) + GhNext() * 6;
                    if (k < bd) { bd = k; best = cp; }
                }
                if (best != null)
                {
                    ax = best.X; ay = best.Y;
                    for (int i = 0; i < 8; i++)
                    {
                        double an = GhNext() * 6.28, r = best.R + 1 + GhNext() * 3;
                        var q = PathFind.NearestFree(Map, new Pt(best.X + JsMath.Cos(an) * r, best.Y + JsMath.Sin(an) * r));
                        // Phải đi tới được người chơi: map JX2 có nhiều khoảng trống nhỏ bị cây, đá bao kín, đặt vào đó là bot kẹt mãi
                        if (q != null && Dist(q.X, q.Y, p.X, p.Y) >= GiangHo.PC_NEAR * 0.6 && PathFind.FindPath(Map, q, new Pt(p.X, p.Y)).Count > 0) return q;
                    }
                }
            }
            for (int i = 0; i < 12; i++)
            {
                double an = GhNext() * 6.28, r = GiangHo.PC_NEAR + GhNext() * (GiangHo.PC_SPAWN - GiangHo.PC_NEAR);
                var q = PathFind.NearestFree(Map, new Pt(p.X + JsMath.Cos(an) * r, p.Y + JsMath.Sin(an) * r));
                if (q != null && PathFind.FindPath(Map, q, new Pt(p.X, p.Y)).Count > 0) { if (ax == p.X && ay == p.Y) { ax = q.X; ay = q.Y; } return q; }
            }
            return null;
        }

        /// <summary>Quái bot này đánh: con đang đánh nó, con nó đang đánh dở, rồi con gần mốc chưa ai đánh; bot hiếu chiến, cay cú có lúc cướp quái người chơi đang đánh</summary>
        Actor PcTarget(Actor a, PcState s)
        {
            // Người của đám đông boss thế giới chỉ đánh boss thế giới
            var wbt = WbPcTarget(s); if (wbt != null) { a.Target = wbt.Id; return wbt; }
            // Boss map ra mà đủ cấp, trong tầm thì kéo tới đánh (tranh boss với người chơi như người thật)
            // Treo máy (mục 14): chỉ đánh quái quanh mốc, không kéo đi đánh boss, không cướp quái
            bool treo = s.Job == "treo"; double eng = treo ? GiangHo.TREO_ENGAGE : GiangHo.PC_ENGAGE;
            var boss = treo ? null : PcBoss(a); if (boss != null) { a.Target = boss.Id; return boss; }
            Actor cur = Tr(a.Target) ? MobAlive(a.Target) : null;
            if (cur != null && AllyFoe(cur) && Dist(cur.X, cur.Y, s.Ax, s.Ay) < eng + 6) return cur;
            Actor best = null; double bd = double.MaxValue; var d = s.G.Def;
            // Cướp quái: bot rảnh chỉ cân nhắc KS_EVERY giây một lần, và cướp xong phải chờ KS_CD giây
            bool ks = false;
            if (!treo && ghClock >= s.KsAt) { s.KsAt = ghClock + GiangHo.KS_EVERY; ks = ghClock >= s.KsCdUntil && GhNext() < (d.War + d.Salty) * GiangHo.KS_P; }
            foreach (var m in Mobs)
            {
                if (m.Kind == "pc" || !AllyFoe(m) || m.Def.Boss == true && m.Lvl > a.Lvl + 5) continue;
                double dm = Dist(m.X, m.Y, a.X, a.Y), home = Dist(m.X, m.Y, s.Ax, s.Ay);
                if (m.Target == a.Id) { if (dm < bd - 100) { bd = dm - 100; best = m; } continue; }
                if (home > eng) continue;
                if (Tr(m.Target))
                {
                    // Quái người chơi hay bot khác đang đánh: chỉ bot hiếu chiến, cay cú mới nhảy vào (cướp quái); bot làm cùng bước nhiệm vụ đã
                    // quyết giành thì đánh cả thủ lĩnh nhiệm vụ người chơi đang đánh (G2)
                    bool chief = s.Grab && ChiefOf(m) != null && PcSameStep(s);
                    if (!chief && (m.Target != Player.Id || !ks)) continue;
                }
                if (dm < bd) { bd = dm; best = m; }
            }
            if (best != null) { a.Target = best.Id; if (best.Target == Player.Id) { s.KsCdUntil = ghClock + GiangHo.KS_CD; GhKsTimes++; } }
            return best;
        }

        /// <summary>Chọn chiêu như đồng đội nhưng gọn hơn: buff bản thân khi chưa có, còn lại chiêu đánh có điểm cao nhất theo hệ số × số quái trúng; hết thì đòn thường xa nhất</summary>
        SkillDef PcPick(Actor a, PcState s, Actor t, double dist)
        {
            SkillDef best = null, basic = null; double bestScore = 0; var ride = Mounts.RideOf(s.C);
            foreach (var sk in s.Kit)
            {
                if (!Tr(sk.Cd)) { if (basic == null || sk.Range > basic.Range) basic = sk; continue; }
                // chiêu trấn phái (SkillDef.Sk) chỉ bộ não PK dùng, theo sát khí của nó (Game.SatKhi.cs); luật chiêu theo ngựa như người chơi
                // lướt có sát thương dùng như auto của người chơi khi mục tiêu trong tầm, đường thẳng thoáng (Game.BotDash.cs)
                if (s.Cds[sk.Id] > 0 || a.Mp < sk.Mp || sk.Sk > 0 || Mounts.HorseRule(ride, sk) != null || !BotDashOk(a, sk, t, dist)) continue;
                if (sk.Kind == "buff") { if (sk.Buff != null && !a.Buffs.Exists(b => b.Id == sk.Id)) return sk; continue; }
                bool nova = sk.Kind == "nova"; double reach = nova ? sk.Radius : sk.Range + t.R;
                int hits = nova ? FoesNear(a.X, a.Y, sk.Radius) : sk.Kind == "blast" || (sk.Kind == "strike" && !sk.Single) || sk.Pierce == true ? FoesNear(t.X, t.Y, Math.Max(1.2, sk.Radius)) : 1;
                if (nova && hits == 0) continue;
                double co = sk.Coef; if (sk.Beats != null) { double k = 0; foreach (var b in sk.Beats) k += b.K; co *= k; } if (Tr(sk.Ticks)) co *= sk.Ticks.Value;
                double score = Math.Max(0.05, co) * Math.Min(5, Math.Max(1, hits)) * (dist <= reach ? 1.6 : 1) * (sk.Kind == "dash" && dist > 3 ? 1.3 : 1) + sk.Cd * 0.01;
                if (score > bestScore) { bestScore = score; best = sk; }
            }
            return best ?? basic;
        }

        void TickPcs(double dt)
        {
            if (Pcs.Count == 0) return;
            long t0 = GhProfOn ? System.Diagnostics.Stopwatch.GetTimestamp() : 0;
            TickPcs0(dt);
            if (GhProfOn) { GhProf[2] += System.Diagnostics.Stopwatch.GetTimestamp() - t0; GhProfN[2]++; }
        }

        void TickPcs0(double dt)
        {
            PkSync();
            pcTick.Clear(); pcTick.AddRange(Pcs);
            foreach (var a in pcTick)
            {
                if (!pcs.TryGetValue(a.Id, out var s)) continue;
                // Nhẹ máy (mục 14): bot cách người chơi quá PC_SPAWN ô đang đứng, đi mà không giao chiến thì cứ PC_FAR_EVERY nhịp mới xử lý một lần,
                // gộp thời gian của các nhịp đã bỏ
                double d = dt;
                if (!s.Hostile && !s.Engaged && s.Leap == null && s.Rob == null && a.Hp > 0 && (a.State == "idle" || a.State == "move") && Dist(a.X, a.Y, Player.X, Player.Y) > GiangHo.PC_SPAWN)
                {
                    s.Lag += dt; if (++s.Far < GiangHo.PC_FAR_EVERY) continue;
                    d = s.Lag;
                }
                s.Far = 0; s.Lag = 0;
                PcTick1(a, s, d);
            }
        }

        /// <summary>Danh sách chụp bot hiện thân cho vòng TickPcs (bot có thể biến giữa vòng), dùng lại mỗi nhịp</summary>
        readonly List<Actor> pcTick = new List<Actor>();

        /// <summary>Một nhịp của một bot hiện thân</summary>
        void PcTick1(Actor a, PcState s, double dt)
        {
                // Bot có bộ não PK chung đang giao chiến (Game.GiangHo.DoSat.cs): hồi chiêu, nghĩ, bình, khinh công do PkAlways lo như đấu thủ lôi đài
                var km = DsBrain(a, s);
                if (km == null) { CdTick(s.Cds, CastHold(a), dt); s.Think -= dt; s.PotCd -= dt; s.MpPotCd -= dt; }
                s.Quiet += dt; s.Idle -= dt; if (s.BubbleT > 0) s.BubbleT -= dt;
                // Gục: nằm một lúc rồi về thành hồi sinh (biến khỏi map), có khi lên kênh Thế giới than
                if (a.Hp <= 0)
                {
                    if (a.State != "dead")
                    {
                        a.State = "dead"; a.StateT = 0; a.Path = new List<Pt>(); a.Buffs = new List<Buff>(); s.Down = GiangHo.PC_DOWN; s.Pend = null;
                        s.Leap = null; s.Leave = false; PcPoseOff(s); s.Ride = null;
                        if (s.ByPlayer && (s.Hostile || s.Engaged)) PkKilled(s);
                        else if (GhNext() < 0.3 + s.G.Def.Salty * 0.4) GhSay(s.G, "tg", "cay");
                        PkStop(a, s);
                    }
                    s.Down -= dt;
                    if (s.Down <= 0) { GhActEnd(s.G); s.G.S.Map = World.HubOf(Map.Def.Id) ?? World.HOME; s.G.Act = "thanh"; s.G.Stall = false; PcRemove(a, s); }
                    return;
                }
                TickBuffs(a, dt); if (a.Hp <= 0) return;
                BfNmTick(a, dt);
                // Việc không tốn lượt của bộ não (kể cả lúc bị choáng): hồi chiêu, máu, nội lực, bình, quan sát người chơi, thú, khúc đàn, trận
                if (km != null) { PkAlways(a, km, s, Player, dt); PkPetsTick(km, Player, dt); PkSongTick(a, km, Player, dt); PkToggleTick(a, dt); if (a.Hp <= 0) return; }
                // Khinh công trên đường đi (kịch bản hiện thân): bay hết cú nhảy kể cả khi dính khống chế, như người chơi
                if (s.Leap != null) { PcLeapStep(a, s, dt); return; }
                if (HasStun(a)) { if (a.State == "cast") { a.State = "idle"; s.Pend = null; } return; }
                // Đang hôi trái cây người chơi: chỉ chạy theo luật kẻ hôi trái
                if (s.Rob != null) { PcRob(a, s, dt); return; }
                if (km != null) { PcPoseOff(s); s.Ride = null; DsTick(a, km, s, dt); return; }
                // Đang đi ra cổng, xa phu để rời map (G4)
                if (s.Leave) { PcLeaveTick(a, s, dt); return; }
                // Hồi ngoài trận và hồi tự nhiên không nhân hồi phục nội lực nhận được (Game.MpIn) [Đ]
                if (s.Quiet > 5) { a.Hp = Math.Min(a.St.HpMax, a.Hp + a.St.HpMax * Bots.OUT_REGEN * dt); a.Mp = Math.Min(a.St.MpMax, a.Mp + a.St.MpMax * Bots.OUT_REGEN * dt); }
                else a.Mp = Math.Min(a.St.MpMax, a.Mp + a.St.MpRegen * dt);
                bool pvp = s.Hostile || s.Engaged;
                // Thuốc JX2 theo cấp như người chơi (Game.Pots.cs BotSip); đang giao chiến với người chơi thì bộ PK, tối đa GiangHo.PK_POTS bình sinh lực
                if (a.Hp < a.St.HpMax * Bots.POT_AT && s.PotCd <= 0 && (!pvp || s.PvpPots < GiangHo.PK_POTS)) { s.PotCd = BotSip(a, "hp", pvp, s.C?.Branch); if (pvp) s.PvpPots++; }
                if (a.Mp < a.St.MpMax * Bots.MP_POT_AT && s.MpPotCd <= 0) s.MpPotCd = BotSip(a, "mp", pvp, s.C?.Branch);
                if (a.State == "cast")
                {
                    // Xung kích nhắm người chơi: lao tới trong lúc ra đòn, chạm người chơi thì ra đòn ngay (như RushStep của người chơi)
                    bool arrived = s.Pend != null && s.RushLeft > 0 && PcRushStep(a, s, dt);
                    if (s.Pend != null && (arrived || a.StateT >= a.CastDur * (s.Pend.Impact ?? 0.45)))
                    {
                        var q = s.Pend; s.Pend = null; s.RushLeft = 0;
                        // Chiêu nhắm người chơi (PK) đi đường của đấu thủ lôi đài: đạn, vùng Friendly = false trúng người chơi
                        if (s.PendVs) { s.PendVs = false; if (Player.Hp > 0) FoeResolve(a, q, s.PendX, s.PendY, true); } else AllyResolve(a, q, MobAlive(s.PendT), s.PendX, s.PendY);
                    }
                    // Đang đánh người chơi mà người chơi còn dính khống chế: nối chiêu nhanh (combo), không ngập ngừng như lúc thường
                    if (a.StateT < a.CastDur) return; a.State = "idle"; a.StateT = 0;
                    s.Think = s.Hostile && HeldLeft(Player) > 0.3 ? Bots.THINK * 0.3 : Bots.THINK * (0.8 + GhNext() * 0.8);
                }
                // PK: bot mà chế độ cho phép đánh người chơi (PkWants) thì lao vào; đang giao chiến thì đánh người chơi thay vì đánh quái. Bot dựng
                // như người chơi (có bộ não chung) chọn lúc gây sự, gọi đồng bọn (DsEngage); bot cũ đánh bằng PcFight như trước
                if (!s.Hostile && PkWants(a, s)) PkEngage(a, s);
                if (s.Hostile) { PcPoseOff(s); s.Ride = null; if (DsBrain(a, s) is PkMind k2) DsTick(a, k2, s, dt); else PcFight(a, s, dt); return; }
                // Boss thế giới đã gục: người của đám đông chạy tới hộp, dạo quanh xác
                if (WbPcTick(a, s, dt)) return;
                if (s.Tree != null && Map.Def.Town == true) { PcPoseOff(s); PcHarvest(a, s, dt); return; }
                // Kịch bản theo việc ở tầng thế giới (Game.GiangHo.Script.cs): đứng ở NPC, điều tra, chăm cây, treo máy, tụ tập, đi đường
                if (PcScript(a, s, dt)) return;
                // Quét quái lệch nhịp giữa các bot (nhẹ máy): giữa hai lần quét giữ mục tiêu đang đánh, chưa có mục tiêu thì đi dạo
                Actor t;
                if (Map.Def.Town == true) t = null;
                else if (ghClock < s.ScanAt && !Tr(a.Flash)) t = Tr(a.Target) ? MobAlive(a.Target) : null;
                else { t = PcTarget(a, s); s.ScanAt = ghClock + (t != null ? GiangHo.PC_SCAN_HOT : GiangHo.PC_THINK_MIN + GhNextA() * (GiangHo.PC_THINK_MAX - GiangHo.PC_THINK_MIN)); }
                if (t == null) { a.Target = 0; PcWander(a, s, dt); return; }
                // Đánh nhau thì xuống ngựa đi đường (ngựa thường, chiêu Horse 1 không ra được khi cưỡi); chiến mã Dương Gia là ngựa của nhân vật, vẫn cưỡi
                s.Quiet = 0; PcPoseOff(s); s.Ride = null;
                if (s.Think > 0) return;
                double dist = Dist(a.X, a.Y, t.X, t.Y);
                var sk = PcPick(a, s, t, dist); if (sk == null) { a.Target = 0; PcWander(a, s, dt); return; }
                bool nova = sk.Kind == "nova"; bool self = Skills.SelfCast(sk) && !nova;
                double reach = self ? 1e9 : nova ? sk.Radius * 0.8 : sk.Range + t.R * 0.6;
                if (!self && (dist > reach || !ClearLine(a.X, a.Y, t.X, t.Y, 0.05))) { PcChase(a, s, t, Math.Max(1, (nova ? sk.Radius * 0.8 : sk.Range) * 0.85), dt); return; }
                s.SideTo = null; a.Path = new List<Pt>(); a.Dir = JsMath.Atan2(t.Y - a.Y, t.X - a.X);
                if (Tr(sk.Cd)) s.Cds[sk.Id] = sk.Cd * (1 - a.St.Cdr);
                a.Mp = Math.Max(0, a.Mp - sk.Mp);
                a.State = "cast"; a.StateT = 0; a.CastDur = CastDur(a, sk); a.CastId = sk.Id;
                s.Pend = sk; s.PendT = t.Id; s.PendX = t.X; s.PendY = t.Y; s.CastN++; s.CastId = sk.Id;
                BotDashBegin(a, sk, t);
        }

        /// <summary>
        /// Đuổi mục tiêu để ra đòn; đứng sát mà đường thẳng bị góc ô chặn (chase coi là tới, cast báo xa) thì bước sang ô kề như lệnh đánh của
        /// người chơi (SideSpot), đi hết bước đó rồi mới đuổi tiếp. Trước 23/12/2026 bot Đồ sát có lúc đứng cạnh người chơi cả phút không ra đòn
        /// </summary>
        void PcChase(Actor a, PcState s, Actor t, double range, double dt)
        {
            if (s.SideTo != null)
            {
                s.SideT -= dt; if (!Step(a, s.SideTo.X, s.SideTo.Y, dt) || Dist(a.X, a.Y, s.SideTo.X, s.SideTo.Y) < 0.05 || s.SideT <= 0) s.SideTo = null;
                return;
            }
            double x0 = a.X, y0 = a.Y; Chase(a, t.X, t.Y, range, dt);
            if (a.X == x0 && a.Y == y0) { var nb = SideSpot(a, t.X, t.Y); if (nb != null && Step(a, nb.X, nb.Y, dt)) { s.SideTo = nb; s.SideT = 0.8; } }
        }

        /// <summary>Đi dạo: tới một điểm quanh mốc (trong thành có lúc ghé một NPC), đứng nghỉ một lúc rồi đi tiếp; bot máu buôn bán đứng yên lâu hơn</summary>
        void PcWander(Actor a, PcState s, double dt)
        {
            if (s.G.Stall) { if (a.State == "move") { a.State = "idle"; a.StateT = 0; } a.Path = new List<Pt>(); return; }
            if (a.Path.Count > 0)
            {
                Follow(a, dt);
                if (a.Path.Count > 0) { a.State = "move"; return; }
                a.State = "idle"; a.StateT = 0;
                // Tới NPC vừa ghé: quay mặt vào NPC, có lúc đứng nói chuyện (mục 14, G3)
                if (s.Face) { a.Dir = JsMath.Atan2(s.Fy - a.Y, s.Fx - a.X); s.Talk = GhNextA() < 0.6; s.Face = false; }
                return;
            }
            if (a.State == "move") { a.State = "idle"; a.StateT = 0; }
            if (s.Idle > 0) return;
            bool town = Map.Def.Town == true; var d = s.G.Def;
            PcPoseOff(s); s.Face = false;
            // Dạo thành có lúc trồng cây ở chỗ đang đứng rồi đứng cạnh một lúc (vòng 8)
            if (town && GhNext() < GiangHo.TREE_P && PcPlant(a, s)) { s.Idle = 5 + GhNext() * 8; return; }
            // Đứng nghỉ ngắn hơn trước (6..26 giây) để thành phố có người qua lại hơn (mục 14: chủ dự án chê bot không chạy loăng quăng) [Đ]
            s.Idle = (town ? GiangHo.TOWN_IDLE_MIN + GhNext() * (GiangHo.TOWN_IDLE_MAX - GiangHo.TOWN_IDLE_MIN) : 3 + GhNext() * 8) * (1 + d.Trade);
            // Đứng nghỉ trong thành: có lúc ngồi xuống (ngồi lâu hơn đứng)
            if (town && GhNextA() < GiangHo.SIT_P) { s.Sit = true; s.Idle *= 1.5; return; }
            double tx = s.Ax, ty = s.Ay;
            // Trong thành: có lúc ghé một NPC gần người chơi, có lúc đi về phía người chơi (khu đông người), còn lại dạo quanh mốc
            var npcs = town ? World.NpcsOf(Map.Def.Id) : null; double r0 = GhNext();
            if (npcs != null && npcs.Count > 0 && r0 < 0.35)
            {
                NpcDef n = null; double nd = double.MaxValue;
                for (int i = 0; i < 4; i++) { var c = npcs[(int)(GhNext() * npcs.Count)]; double cd = Dist(c.X, c.Y, Player.X, Player.Y); if (cd < nd) { nd = cd; n = c; } }
                tx = n.X + GhNext() * 2 - 1; ty = n.Y + GhNext() * 2 - 1; s.Face = true; s.Fx = n.X; s.Fy = n.Y;
            }
            else if (town && r0 < 0.6) { double an = GhNext() * 6.28, r = 3 + GhNext() * GiangHo.PC_ROAM; tx = Player.X + JsMath.Cos(an) * r; ty = Player.Y + JsMath.Sin(an) * r; }
            else { double an = GhNext() * 6.28, r = GhNext() * (town ? GiangHo.PC_ROAM : 4); tx += JsMath.Cos(an) * r; ty += JsMath.Sin(an) * r; }
            var q = PathFind.NearestFree(Map, new Pt(tx, ty)); if (q == null) return;
            var path = PathFind.FindPath(Map, new Pt(a.X, a.Y), q);
            if (path.Count > 0 && path.Count < 80) { a.Path = path; a.State = "move"; a.StateT = 0; }
        }

        /// <summary>Quái do bot hạ: chết, bãi sinh lại, boss tính giờ hồi như thường; người chơi không được kinh nghiệm, đồ</summary>
        void PcKillMob(Actor m, Actor by = null)
        {
            // Thủ lĩnh nhiệm vụ của người chơi do bot hạ: bị giành, hiện lại sau một lúc (G2, Game.GiangHo.Grab.cs)
            ChiefKilledByPc(m, by);
            m.State = "dead"; m.StateT = 0; m.Buffs = new List<Buff>(); m.Path = new List<Pt>();
            if (m.Camp.HasValue) respawn.Add(new RespawnAt { Camp = m.Camp.Value, At = C.Clock + Rng.Range(World.RESPAWN_MIN, World.RESPAWN_MAX) });
            if (m.Def.Boss == true) { bossId = 0; C.BossAt[m.Def.Id] = C.Clock + (Map.Def.Boss?.Respawn ?? 200); }
        }

        /// <summary>Ghi sát thương lên quái khi có bot hiện thân (người chơi và đồng đội tính chung một phía)</summary>
        void KsNote(Actor m, double v, double src)
        {
            if (!ks.TryGetValue(m.Id, out var t)) ks[m.Id] = t = new KsTally();
            if (PcOf(src) != null) { t.Pc += v; t.PcId = src; } else if (src == Player.Id || PartyMember(src) != null) t.Pl += v;
        }

        /// <summary>Quái chết: ai đánh nhiều hơn mà không được hạ thì phía kia là kẻ cướp quái; bot bị cướp có thể nói, bot cướp có thể xin lỗi hay cà khịa</summary>
        void KsDone(Actor m, double src)
        {
            if (!ks.TryGetValue(m.Id, out var t)) return; ks.Remove(m.Id);
            var who = PcOf(t.PcId); if (who == null || !pcs.TryGetValue(who.Id, out var s) || t.Pl <= 0 || t.Pc <= 0) return;
            bool pcKilled = PcOf(src) != null, d = pcKilled ? t.Pl > t.Pc : t.Pc > t.Pl;
            if (!d) return;
            double talk = pcKilled ? 0.35 + s.G.Def.Fun * 0.3 : 0.45 + s.G.Def.Salty * 0.5;
            if (GhNext() < talk) GhSay(s.G, "ln", pcKilled ? "ks_cuop" : "ks_bi", 0.6 + GhNext() * 1.5);
        }
    }
}
