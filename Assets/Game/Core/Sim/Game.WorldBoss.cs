// Boss thế giới (Data/WorldBoss.cs, docs/thiet-ke/boss-the-gioi.md; chủ dự án chốt 25/12/2026): mỗi ngày hai đợt 14 giờ 30 và 21 giờ 30
// theo giờ thật GMT+7 (c.Epoch), mỗi đợt 20 phút, chọn boss, chỗ ra và phái võ công theo hạt giống năm-tháng-ngày-giờ. Chỉ chạy khi WbOn
// (App bật; sim và test để tắt nên chuỗi ngẫu nhiên, mốc sim không đổi). Không lưu trạng thái đợt: đợt đã xong (bị hạ, chạy thoát) ghi khóa
// đợt ở c.Mats[WB_DONE] để mở lại game giữa đợt thì boss không ra lại. Lúc vắng mặt (chạy bù, Away) chỉ có tin báo, gom lại báo khi người
// chơi quay về, boss không có thân trên map và không có thưởng.
// Boss chỉ có thân (quái trong Mobs) khi người chơi đứng ở map của boss; rời map thì giữ máu đã mất, quay lại thì dựng lại. Chỉ số tuyệt đối
// của server thay số MkMob tính theo cấp. Khởi đầu phản công bị động (MobDef.Aggro 0) như server; bị đánh rồi thì bộ não WbBrain đánh như
// người chơi một phái: chọn mục tiêu theo sổ sát thương, đuổi theo, xoay vòng chiêu tấn công theo hồi chiêu, chiêu lan khi đông người, phát
// chiêu qua FoeResolve như đấu thủ lôi đài. Không về chỗ cũ (về chỗ thì hồi 25% máu mỗi giây, xóa công cả trận).
// Boss chết: đội ra đòn cuối nhận thưởng hạ boss; 50 Đại Chiến Bảo Hạp và một Rương Vàng Đại Chiến (quái làm vật) đứng 30 phút quanh xác.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    /// <summary>Một đợt boss thế giới đang chạy (không lưu)</summary>
    public sealed class WbState
    {
        /// <summary>Khóa đợt (WorldBoss.SlotKey), mốc bắt đầu và hết giờ (ms UTC theo c.Epoch)</summary>
        public double Key, Start, End;
        public WbBoss Boss; public int BossIdx, PosIdx;
        /// <summary>Chỗ ra (ô sim của map boss)</summary>
        public double X, Y;
        /// <summary>"live" đang ở map, "dead" đã bị hạ, "gone" đã chạy thoát</summary>
        public string Status = "live";
        /// <summary>Đợt bắt đầu lúc người chơi vắng mặt (chạy bù)</summary>
        public bool AwayStart;
        /// <summary>Sinh lực còn (giữ khi boss không có thân), id quái trên map hiện tại (0 là chưa có thân)</summary>
        public double Hp = WorldBoss.HP, ActorId;
        /// <summary>Sổ sát thương theo người đánh (khóa WbWho: "p" người chơi gộp thú gọi ra, "al:&lt;tên&gt;" đồng đội, "gh:&lt;tên&gt;" giang hồ)</summary>
        public readonly Dictionary<string, WbHit> Hits = new Dictionary<string, WbHit>();
        /// <summary>Id người đánh trúng gần nhất (đòn kết liễu khi không biết nguồn)</summary>
        public double LastSrc;
        /// <summary>Tên người ra đòn cuối và đội của người đó ("pl" đội người chơi, "gh:&lt;tên&gt;" người chơi ảo); null khi chưa bị hạ</summary>
        public string Killer, KillerTeam;
        /// <summary>Phái võ công của đợt (Skills.JOINABLE) và bộ chiêu tấn công ở cấp chiêu cao nhất đạt được ở cấp 90</summary>
        public string Sect; public List<SkillDef> Kit;
        /// <summary>Hồi chiêu từng chiêu, chiêu đang niệm, chỗ nhắm và người bị nhắm lúc bắt đầu niệm, giây ngập ngừng giữa hai chiêu, giây tới lần xét lại mục tiêu</summary>
        public JsMap<double> Cds = new JsMap<double>(); public SkillDef Pend; public double PendX, PendY, PendTgt, Think, Retarget;
        /// <summary>Hộp nhỏ và rương vàng quanh xác (vòng B4), giờ chúng biến mất (ms UTC)</summary>
        public readonly List<WbBox> Boxes = new List<WbBox>(); public double BoxEnd;
        /// <summary>Chỗ boss gục; hộp rải ở nhịp kế (boss gục giữa lúc đang duyệt Mobs thì không thêm quái vào Mobs được)</summary>
        public double DeadX, DeadY; public bool BoxPending;
        /// <summary>Rương vàng đang kênh và giây kênh còn lại</summary>
        public WbBox Chan; public double ChanLeft;
        /// <summary>
        /// Đám đông ảo của đợt (vòng B6, Game.WorldBoss.Crowd.cs): người theo thứ tự vào, tra theo hồ sơ giang hồ; giây đã chạy tính từ đầu đợt,
        /// RNG riêng theo hạt giống; giây boss gục; phần góp sát thương của đám đông còn nợ (âm là đòn thật của người hiện thân đã vượt phần
        /// góp); người của đám đông tranh rương vàng sớm nhất và giây bắt đầu kênh; đám đông đã tản đi
        /// </summary>
        public readonly List<WbFan> Fans = new List<WbFan>(); public readonly Dictionary<Game.GhLive, WbFan> FanOf = new Dictionary<Game.GhLive, WbFan>();
        public double Seed, FanT, DeadT, Bank; public Rng FanRng; public WbFan ChestBy; public double ChestAt = -1; public bool Spread, FansBoxed;
    }

    /// <summary>Một dòng sổ sát thương: tên người đánh, đội, tổng sát thương</summary>
    public sealed class WbHit { public string Name, Team; public double Dmg; }

    /// <summary>Một hộp quanh xác boss: chỗ (ô sim), rương vàng hay hộp nhỏ, đã bị lấy, id quái làm vật trên map hiện tại (0 là chưa dựng)</summary>
    public sealed class WbBox { public double X, Y, ActorId; public bool Big, Taken; }

    public partial class Game
    {
        /// <summary>Bật sự kiện boss thế giới (Runtime/App bật; sim, test để tắt)</summary>
        public bool WbOn;
        /// <summary>Đợt boss thế giới đang chạy hay vừa xong (còn hộp); null khi ngoài khung giờ hoặc sự kiện tắt</summary>
        public WbState Wb;
        /// <summary>Khóa c.Mats: khóa đợt (WorldBoss.SlotKey) của đợt gần nhất đã xong (bị hạ hay chạy thoát)</summary>
        public const string WB_DONE = "wb_xong";
        /// <summary>Đội của người chơi trong sổ sát thương (người chơi, đồng đội bot, thú gọi ra)</summary>
        public const string WB_TEAM = "pl";
        /// <summary>Boss ngập ngừng chừng này giây giữa hai chiêu (như đấu thủ lôi đài), xét lại mục tiêu mỗi chừng này giây, đuổi tối đa chừng này ô</summary>
        const double WB_THINK = 0.3, WB_RETARGET = 1, WB_CHASE = 30;
        /// <summary>Mục tiêu hiện tại được cộng chừng này phần sát thương khi so với người khác, để boss không đổi mục tiêu liên tục</summary>
        const double WB_STICK = 1.2;
        /// <summary>Tin xảy ra lúc vắng mặt, báo một lượt khi người chơi quay về</summary>
        readonly List<string> wbAwayNews = new List<string>();
        Rng wbRng;
        /// <summary>RNG riêng của boss thế giới (rải hộp, rút thưởng), không đụng chuỗi ngẫu nhiên của chiến đấu</summary>
        Rng WbRng => wbRng ?? (wbRng = new Rng(0xb055 + nid));

        /// <summary>Giây còn lại của đợt đang chạy (0 khi không có boss còn sống)</summary>
        public double WbLeft => Wb == null || Wb.Status != "live" ? 0 : Math.Max(0, (Wb.End - C.Epoch) / 1000);
        /// <summary>Quái này là thân boss thế giới đang đứng ở map</summary>
        public bool IsWb(Actor m) => Wb != null && m != null && Wb.ActorId != 0 && m.Id == Wb.ActorId;
        /// <summary>Quái này là hộp, rương quanh xác boss thế giới (quái làm vật)</summary>
        public bool WbIsBox(Actor m) => Wb != null && m?.Def != null && (m.Def == WorldBoss.BOX_MOB || m.Def == WorldBoss.BIG_MOB);
        bool WbOwns(double id) => Wb != null && Wb.ActorId != 0 && id == Wb.ActorId;
        /// <summary>Thân boss thế giới ở map hiện tại (kể cả vừa gục); null khi không có</summary>
        public Actor WbBody() { if (Wb == null || Wb.ActorId == 0) return null; foreach (var m in Mobs) if (m.Id == Wb.ActorId) return m; return null; }
        /// <summary>Người chơi đã gây sát thương lên boss của đợt này (điều kiện mở hộp, rương của server; thú gọi ra tính cho người chơi)</summary>
        public bool WbJoined => Wb != null && Wb.Hits.TryGetValue("p", out var h) && h.Dmg > 0;
        /// <summary>Tổng sát thương của một đội trong sổ (WB_TEAM là đội người chơi)</summary>
        public double WbTeamDmg(string team) { double s = 0; if (Wb != null) foreach (var kv in Wb.Hits) if (kv.Value.Team == team) s += kv.Value.Dmg; return s; }

        /// <summary>Mỗi nhịp khi WbOn: mở đợt mới đúng giờ, giữ thân boss theo map người chơi, chạy thoát khi hết 20 phút, giữ hộp quanh xác</summary>
        void TickWb(double dt)
        {
            var c = C;
            if (!Away && wbAwayNews.Count > 0) { foreach (var s in wbAwayNews) Log("Lúc bạn vắng mặt: " + s, "ht"); wbAwayNews.Clear(); }
            // Đám đông ảo đánh tới đúng giây hiện tại trước khi xét hết giờ, để đòn ở giây cuối vẫn kịp hạ boss
            if (Wb != null) WbCrowdTick();
            if (Wb != null && Wb.Status == "live" && c.Epoch >= Wb.End) WbEscape();
            int slot = WorldBoss.SlotAt(c.Epoch, out double start);
            // Hộp quanh xác sống 30 phút, có thể quá khung 20 phút của đợt: giữ đợt tới khi hộp hết
            if (Wb != null && (slot < 0 || start != Wb.Start) && !(Wb.Status == "dead" && c.Epoch < Wb.BoxEnd)) { WbCrowdSpread(Wb); WbClearBoxes(); Wb = null; }
            if (slot >= 0 && Wb == null)
            {
                double key = WorldBoss.SlotKey(Economy.DayOf(start), slot);
                // Đợt đã xong (mở lại game giữa đợt sau khi boss bị hạ hay chạy thoát) thì không ra lại
                if (c.Mats[WB_DONE] >= key) return;
                double seed = WorldBoss.Seed(start);
                var (bi, pi) = WorldBoss.Pick(seed);
                var b = WorldBoss.BOSSES[bi]; string sect = WorldBoss.SectOf(seed);
                Wb = new WbState { Key = key, Start = start, End = start + WorldBoss.LIFE * 1000, Boss = b, BossIdx = bi, PosIdx = pi, X = b.Pos[pi * 2], Y = b.Pos[pi * 2 + 1], AwayStart = Away, Sect = sect, Kit = WbKit(sect) };
                WbNews(WorldBoss.SayAppear(b, sect));
                if (!Away) Log(b.Info, "ht");
                WbCrowdInit(Wb, seed);
                Rev++;
            }
            var w = Wb; if (w == null) return;
            if (w.Status == "dead")
            {
                if (w.BoxPending) { w.BoxPending = false; WbMakeBoxes(w.DeadX, w.DeadY); }
                TickWbBoxes(dt); return;
            }
            if (w.Status != "live") return;
            var body = WbBody();
            if (w.ActorId != 0 && body == null) w.ActorId = 0;   // đổi map: Mobs đã dựng lại, thân cũ không còn
            if (body != null)
            {
                // Gục mà chưa qua ApplyDamage (bị gán máu 0 trực tiếp): kết đợt với người đánh gần nhất
                if (body.Hp <= 0) { if (body.State != "dead") WbDie(body, w.LastSrc); return; }
                // Vắng mặt (chạy bù) hay đang ở lôi đài, phó bản, chiến trường, Thử võ công: boss không có thân, giữ máu
                if (!WbCanShow()) { WbHide(body); return; }
                w.Hp = body.Hp;
                // Không về chỗ cũ: mốc nhà đi theo thân, người chơi gục thì thôi đuổi mà không hồi máu
                if (body.Returning == true) { body.Returning = false; body.Target = 0; body.Path.Clear(); }
                if (Dist(body.X, body.Y, body.Home.X, body.Home.Y) > 6) body.Home = new Pt(body.X, body.Y);
                return;
            }
            if (WbCanShow()) WbSpawn();
        }

        /// <summary>Boss, hộp có thân được không: người chơi có mặt ở map boss, không ở lôi đài, phó bản, chiến trường, Thử võ công</summary>
        bool WbCanShow() => !Away && Testing == null && Duel == null && Dungeon == null && Bf == null && Wb != null && Map.Def.Id == Wb.Boss.Map;

        /// <summary>Dựng thân boss ở chỗ ra với chỉ số tuyệt đối của server, máu còn lại của đợt</summary>
        Actor WbSpawn()
        {
            var w = Wb; var b = w.Boss;
            var at = PathFind.NearestFree(Map, new Pt(w.X, w.Y)) ?? new Pt(w.X, w.Y);
            var m = MkMob(b.Mob, WorldBoss.LVL, at.X, at.Y, false, false);
            var st = m.St;
            st.HpMax = WorldBoss.HP; st.PatkMin = st.MatkMin = WorldBoss.ATK_MIN; st.PatkMax = st.MatkMax = WorldBoss.ATK_MAX;
            st.Patk = st.Matk = (WorldBoss.ATK_MIN + WorldBoss.ATK_MAX) / 2;
            st.Pdef = st.Mdef = WorldBoss.DEF; st.PdefP = st.MdefP = WorldBoss.DEF_P; st.DodgeR = WorldBoss.DODGE; st.AccR = WorldBoss.ACC;
            m.Hp = Math.Max(1, Math.Min(w.Hp, st.HpMax));
            w.ActorId = m.Id; w.Pend = null; Rev++;
            return m;
        }

        /// <summary>Bỏ thân boss khỏi map (giữ máu ở đợt); lệnh đánh đang nhắm boss thì thôi</summary>
        void WbHide(Actor body)
        {
            if (body == null) return;
            Wb.Hp = Math.Max(1, body.Hp); Mobs.Remove(body); Wb.ActorId = 0; Wb.Pend = null;
            if (Order != null && Order.Target == body.Id) Order = null;
            Rev++;
        }

        /// <summary>Ai đánh: khóa trong sổ, tên, đội; null khi không rõ (môi trường, quái khác)</summary>
        string WbWho(double src, out string name, out string team)
        {
            name = null; team = null;
            if (src == Player.Id) { name = C.Name; team = WB_TEAM; return "p"; }
            // Thú gọi ra của người chơi tính vào người chơi
            foreach (var pet in Pets) if (pet.Id == src) { name = C.Name; team = WB_TEAM; return "p"; }
            foreach (var a in Allies) if (a.Id == src) { name = a.Name; team = WB_TEAM; return "al:" + a.Name; }
            var pc = PcOf(src); if (pc != null) { name = pc.Name; team = "gh:" + pc.Name; return team; }
            return null;
        }

        /// <summary>Ghi một đòn trúng thân boss vào sổ (ApplyDamage gọi sau khi trừ máu)</summary>
        void WbNote(Actor a, double v, double src)
        {
            var w = Wb; if (w == null || w.Status != "live") return;
            w.Hp = Math.Max(0, a.Hp); w.LastSrc = src;
            var k = WbWho(src, out string name, out string team); if (k == null) return;
            if (!w.Hits.TryGetValue(k, out var h)) w.Hits[k] = h = new WbHit { Name = name, Team = team };
            h.Dmg += v;
        }

        /// <summary>Boss bị hạ: không kinh nghiệm, không rơi đồ; ghi đợt đã xong, báo toàn server, thưởng đội ra đòn cuối, rải hộp quanh xác</summary>
        void WbDie(Actor a, double src)
        {
            var w = Wb; if (w == null || w.Status != "live") return;
            if (WbWho(src, out string name, out string team) == null) WbWho(w.LastSrc, out name, out team);
            WbFinish(a, name, team, (C.Epoch - w.Start) / 1000, true);
        }

        /// <summary>
        /// Kết đợt khi boss gục (đòn trên thân hay đòn của đám đông ảo, Game.WorldBoss.Crowd.cs): name, team là người ra đòn cuối; t là giây
        /// tính từ đầu đợt lúc gục. pending thì hộp rải ở nhịp kế (đang duyệt Mobs), không thì rải ngay
        /// </summary>
        void WbFinish(Actor a, string name, string team, double t, bool pending)
        {
            var w = Wb; if (w == null || w.Status != "live") return;
            if (a != null) { a.Hp = 0; a.State = "dead"; a.StateT = 0; a.Buffs = new List<Buff>(); a.Path = new List<Pt>(); a.Target = 0; }
            w.Pend = null;
            w.Status = "dead"; w.Hp = 0; w.Killer = name ?? "hào kiệt giang hồ"; w.KillerTeam = team; w.DeadT = t;
            C.Mats[WB_DONE] = Math.Max(C.Mats[WB_DONE], w.Key);
            WbNews(WorldBoss.SayKilled(w.Boss, w.Killer));
            // Thưởng hạ boss cho cả đội người ra đòn cuối (wb_KillAward qua gf_TeamOperateEX): đội người chơi thì người chơi nhận
            if (team == WB_TEAM && !Away) { WbKillAward(); HpWorldBoss(w.Boss.Id); }
            // Sát khí: đội người chơi hạ boss thì +1 như hạ boss (Game.SatKhi.cs)
            if (team == WB_TEAM) SkKill(true);
            // Túi Quà Võ Lâm (ksg_system_listener.lua _ksg_onActivityFinish_KillWorldBoss): người ra đòn cuối nhận 50 túi, cả khi là thú gọi ra
            if (team == WB_TEAM && !Away && name == C.Name) { TqGive(TuiQua.WB_KILL_N, "Tiêu diệt BOSS"); SktGive(SuKienThang.SRC_WB_KILL, "Tiêu diệt BOSS"); }
            w.DeadX = a?.X ?? w.X; w.DeadY = a?.Y ?? w.Y; w.BoxEnd = w.Start + (t + WorldBoss.BOX_LIFE) * 1000;
            if (pending) w.BoxPending = true; else WbMakeBoxes(w.DeadX, w.DeadY);
            WbCrowdKilled(w);
            Rev++;
        }

        /// <summary>Hết 20 phút mà boss còn sống: chạy thoát, không ai có thưởng</summary>
        void WbEscape()
        {
            var w = Wb; if (w == null || w.Status != "live") return;
            var body = WbBody(); if (body != null) WbHide(body);
            w.Status = "gone"; C.Mats[WB_DONE] = Math.Max(C.Mats[WB_DONE], w.Key);
            WbNews(WorldBoss.SayEscape(w.Boss));
            WbCrowdSay(WorldBoss.SAY_THOAT, "tg", 2); WbCrowdSpread(w);
            Rev++;
        }

        /// <summary>Tin hệ thống của boss thế giới (kênh Hệ thống); lúc vắng mặt thì gom lại</summary>
        void WbNews(string text)
        {
            if (Away) { wbAwayNews.Add(text); return; }
            Log(text, "ht");
        }

        /* ---------------- Vòng B3b: boss đánh bằng chiêu một phái ---------------- */

        /// <summary>
        /// Bộ chiêu tấn công của phái ở cấp boss: chiêu WorldBoss.IsAttack của mọi nhánh phái (gộp, không trùng), cấp chiêu cao nhất mà cấp 90
        /// luyện được (FoeSkillLv của đấu thủ lôi đài). Chiêu không ghi loại sát thương lấy loại của nhánh, để không theo phái người chơi
        /// </summary>
        public static List<SkillDef> WbKit(string sect)
        {
            var kit = new List<SkillDef>(); var seen = new HashSet<string>();
            var bs = Skills.BranchesOf(sect); var ids = new List<string>(); foreach (var br in bs) ids.Add(br.Id); if (ids.Count == 0) ids.Add(null);
            foreach (var br in ids)
                foreach (var s in Skills.Of(sect, br))
                {
                    if (!seen.Add(s.Id) || !WorldBoss.IsAttack(s)) continue;
                    var k = Skills.At(s, FoeSkillLv(s, WorldBoss.LVL));
                    if (k.Dmg == null) { k = k.CloneDef(); k.Dmg = Skills.DmgOf(sect, s.Branch); }
                    kit.Add(NpcSk(k));
                }
            return kit;
        }

        /// <summary>Người phe đánh boss: người chơi, đồng đội bot, người chơi ảo giang hồ hiện thân (đòn lan của boss trúng cả thú gọi ra)</summary>
        static bool WbFoeKind(Actor a) => a.Kind == "player" || a.Kind == "ally" || a.Kind == "pc";

        /// <summary>Khóa sổ sát thương của một người phe đánh boss (WbWho theo actor)</summary>
        string WbKey(Actor a) => a == Player ? "p" : a.Kind == "ally" ? "al:" + a.Name : a.Kind == "pc" ? "gh:" + a.Name : null;

        /// <summary>Mọi người phe đánh boss còn sống ở map (người chơi, đồng đội, người chơi ảo)</summary>
        IEnumerable<Actor> WbFoes()
        {
            if (Player.Hp > 0 && !Dead) yield return Player;
            foreach (var a in Allies) if (a.Hp > 0) yield return a;
            foreach (var a in Pcs) if (a.Hp > 0) yield return a;
        }

        /// <summary>Mục tiêu theo sổ sát thương: người còn sống trong WB_CHASE ô gây nhiều sát thương nhất, mục tiêu đang đánh được cộng WB_STICK</summary>
        Actor WbThreatTop(Actor m, Actor cur)
        {
            Actor best = null; double bd = 0;
            foreach (var a in WbFoes())
            {
                if (Hidden(a) || Dist(a.X, a.Y, m.X, m.Y) > WB_CHASE) continue;
                var k = WbKey(a); double th = k != null && Wb.Hits.TryGetValue(k, out var h) ? h.Dmg : 0;
                if (a == cur) th = Math.Max(th, 1) * WB_STICK;
                if (th > bd) { bd = th; best = a; }
            }
            return best;
        }

        /// <summary>Số người phe đánh boss đứng trong vùng của chiêu nếu nhắm mục tiêu t (chiêu quanh thân tính quanh boss, nổ vùng quanh mục tiêu)</summary>
        int WbCrowd(SkillDef sk, Actor m, Actor t)
        {
            double cx, cy, r;
            if (sk.Kind == "nova") { cx = m.X; cy = m.Y; r = sk.Radius; }
            else if (sk.Kind == "blast") { cx = t.X; cy = t.Y; r = sk.Radius; }
            else if (sk.Kind == "strike" && !sk.Single) { cx = m.X; cy = m.Y; r = sk.Radius + 0.7; }
            else return 1;
            int n = 0; foreach (var a in WbFoes()) if (Dist(a.X, a.Y, cx, cy) < r + a.R) n++;
            return n;
        }

        /// <summary>
        /// Chọn chiêu như người chơi xoay chiêu (bản gọn của PcPickVs của người chơi ảo PK): chiêu hồi xong, mạnh so với chiêu mạnh nhất, đánh
        /// tới được ngay hơn chiêu phải đuổi; chiêu lan cộng điểm theo số người đứng trong vùng; khống chế người chưa dính; lướt khi mục tiêu
        /// giãn ra; không có gì thì đòn thường (chiêu không hồi chiêu tầm xa nhất). Tất định, không gieo ngẫu nhiên
        /// </summary>
        SkillDef WbPick(Actor m, Actor t, double dist)
        {
            var w = Wb; SkillDef basic = null, best = null; double top = 0, bs = double.MinValue;
            foreach (var sk in w.Kit) { if (!Tr(sk.Cd)) { if (basic == null || sk.Range > basic.Range) basic = sk; continue; } if (w.Cds[sk.Id] <= 0) top = Math.Max(top, PvpDmg(sk)); }
            bool clear = ClearLine(m.X, m.Y, t.X, t.Y, 0.05), rooted = HasRoot(m);
            double Reach(SkillDef sk) => sk.Kind == "nova" ? sk.Radius * 0.8 : sk.Range + t.R * 0.6;
            foreach (var sk in w.Kit)
            {
                if (!Tr(sk.Cd) || w.Cds[sk.Id] > 0) continue;
                if (sk.Kind == "nova" && dist > sk.Radius + 1) continue;
                if (sk.Kind == "dash" && (rooted || dist > sk.Range + 1 || !clear)) continue;
                double sc = 0.5 + 0.5 * (top > 0 ? PvpDmg(sk) / top : 0);
                sc += dist <= Reach(sk) && clear ? 0.6 : -0.4;
                int n = WbCrowd(sk, m, t); if (n > 1) sc += 0.35 * (n - 1);
                if (Ctrl(sk.Debuff) && !t.Buffs.Exists(b => b.Id == sk.Id)) sc += 0.4;
                if (sk.Kind == "dash" && dist > 3) sc += 0.5;
                if (sk.Cd >= 20) sc += 0.2;
                if (sc > bs) { bs = sc; best = sk; }
            }
            if (basic != null && 0.3 + (dist <= Reach(basic) && clear ? 0.6 : -0.4) > bs) best = basic;
            return best;
        }

        /// <summary>
        /// Bộ não của boss mỗi nhịp (TickMob gọi): chưa ai đánh thì trả false để boss đứng yên như server; có mục tiêu thì niệm chiêu tới mốc
        /// phát (FoeResolve), ngập ngừng WB_THINK giây, xét lại mục tiêu theo sổ sát thương, đuổi tới tầm rồi ra chiêu WbPick chọn. Trả true là
        /// đã xử lý nhịp này
        /// </summary>
        bool WbBrain(Actor m, double dt)
        {
            var w = Wb; if (w == null || w.Kit == null || w.Kit.Count == 0) return false;
            CdTick(w.Cds, CastHold(m), dt);
            if (m.State == "cast")
            {
                var q = w.Pend;
                if (q != null && m.StateT >= m.CastDur * (q.Impact ?? 0.45))
                {
                    w.Pend = null;
                    // Người bị nhắm đã gục, đi mất thì chiêu vẫn phát vào chỗ đã nhắm, lấy người chơi làm mốc nếu còn sống
                    var tg = Actor(w.PendTgt); if (tg == null || tg.Hp <= 0 || !WbFoeKind(tg)) tg = Player.Hp > 0 && !Dead ? Player : null;
                    if (tg != null) FoeResolve(m, q, w.PendX, w.PendY, false, tg);
                }
                if (m.StateT < m.CastDur) return true;
                m.State = "idle"; m.StateT = 0; w.Think = WB_THINK;
            }
            if (w.Think > 0) w.Think -= dt;
            Actor t = Tr(m.Target) ? Actor(m.Target) : null;
            if (t != null && (t.Hp <= 0 || !WbFoeKind(t) || (t == Player && Dead))) t = null;
            w.Retarget -= dt;
            if (t == null || w.Retarget <= 0) { w.Retarget = WB_RETARGET; var nt = WbThreatTop(m, t); if (nt != null) t = nt; }
            // Không còn ai để đánh: về bị động như lúc mới ra
            if (t == null) { m.Target = 0; return false; }
            m.Target = t.Id;
            double dist = Dist(m.X, m.Y, t.X, t.Y);
            var sk = w.Think > 0 ? null : WbPick(m, t, dist);
            if (sk == null)
            {
                // Giữa hai chiêu: bám theo tới tầm đòn thường
                if (dist > 2 || !ClearLine(m.X, m.Y, t.X, t.Y, 0.05)) Chase(m, t.X, t.Y, 1.5, dt);
                else if (m.State == "move") { m.State = "idle"; m.StateT = 0; m.Path = new List<Pt>(); }
                return true;
            }
            bool nova = sk.Kind == "nova"; double reach = nova ? sk.Radius * 0.8 : sk.Range + t.R * 0.6;
            if (dist > reach || !ClearLine(m.X, m.Y, t.X, t.Y, 0.05)) { Chase(m, t.X, t.Y, Math.Max(1, (nova ? sk.Radius * 0.8 : sk.Range) * 0.85), dt); return true; }
            if (m.State == "move") m.State = "idle";
            m.Path = new List<Pt>(); m.Dir = JsMath.Atan2(t.Y - m.Y, t.X - m.X);
            if (Tr(sk.Cd)) w.Cds[sk.Id] = sk.Cd * (1 - m.St.Cdr);
            m.State = "cast"; m.StateT = 0; m.CastDur = CastDur(m, sk); m.Tele = 0; m.CastId = sk.Id;
            w.Pend = sk; w.PendX = t.X; w.PendY = t.Y; w.PendTgt = t.Id;
            if (sk.Cd >= 10) Log(m.Name + " tung " + sk.Name + ".", "bad");
            return true;
        }

        /// <summary>Đòn vùng của boss (FoeResolve gọi thay cho đòn một người): trúng mọi người phe đánh boss và thú gọi ra đứng trong vùng</summary>
        void WbStrike(Actor m, SkillDef sd, double x, double y, double r, double k)
        {
            foreach (var a in new List<Actor>(WbFoes())) if (a.Hp > 0 && JsMath.Hypot(a.X - x, a.Y - y) < r + a.R) Hit(m, a, k, sd);
            foreach (var a in Pets.ToArray()) if (a.Hp > 0 && JsMath.Hypot(a.X - x, a.Y - y) < r + a.R) Hit(m, a, k, sd);
        }

        /* ---------------- Vòng B4: hộp quanh xác, rương vàng ---------------- */

        /// <summary>Rải một Rương Vàng ở chỗ boss chết và 50 Đại Chiến Bảo Hạp, hộp thứ i trong vuông ±i × BOX_SPREAD ô (wb_boss_death.lua)</summary>
        void WbMakeBoxes(double x, double y)
        {
            var w = Wb; w.Boxes.Clear();
            var grid = Map.Def.Id == w.Boss.Map ? Map : GetMap(w.Boss.Map);
            Pt Free(double px, double py) => PathFind.NearestFree(grid, new Pt(px, py)) ?? new Pt(x, y);
            var big = Free(x, y); w.Boxes.Add(new WbBox { X = big.X, Y = big.Y, Big = true });
            var rng = WbRng;
            for (int i = 1; i <= WorldBoss.BOX_N; i++)
            {
                double r = i * WorldBoss.BOX_SPREAD; var at = Free(x + rng.Range(-r, r), y + rng.Range(-r, r));
                w.Boxes.Add(new WbBox { X = at.X, Y = at.Y });
            }
            TickWbBoxes(0);
        }

        /// <summary>Hộp quanh xác mỗi nhịp: hết 30 phút thì biến mất; dựng thân hộp khi người chơi ở map boss, giữ đầy máu; kênh rương vàng</summary>
        void TickWbBoxes(double dt)
        {
            var w = Wb;
            if (C.Epoch >= w.BoxEnd) { WbCancelChan(null); WbClearBoxes(); return; }
            bool show = WbCanShow();
            foreach (var b in w.Boxes)
            {
                Actor m = null; if (b.ActorId != 0) foreach (var o in Mobs) if (o.Id == b.ActorId) { m = o; break; }
                if (m == null) b.ActorId = 0;
                if (b.Taken || !show) { if (m != null) { Mobs.Remove(m); b.ActorId = 0; } continue; }
                if (m == null)
                {
                    m = MkMob(b.Big ? WorldBoss.BIG_MOB : WorldBoss.BOX_MOB, 1, b.X, b.Y, false, false); m.Dir = 0.6; b.ActorId = m.Id;
                }
                m.Hp = m.St.HpMax; m.Target = 0; m.Path.Clear();
            }
            TickWbChan(dt);
        }

        /// <summary>Bỏ mọi thân hộp khỏi map và quên các hộp</summary>
        void WbClearBoxes()
        {
            var w = Wb; if (w == null) return;
            foreach (var b in w.Boxes) if (b.ActorId != 0) Mobs.RemoveAll(o => o.Id == b.ActorId);
            w.Boxes.Clear();
        }

        /// <summary>Hộp ứng với quái làm vật có id này; null khi không phải</summary>
        public WbBox WbBoxOf(double actorId)
        {
            if (Wb == null || actorId == 0) return null;
            foreach (var b in Wb.Boxes) if (b.ActorId == actorId) return b;
            return null;
        }

        /// <summary>Hộp hay rương chưa bị lấy gần người chơi nhất trong WorldBoss.OPEN_R ô (cho giao diện, auto); null khi không có</summary>
        public Actor WbNearBox()
        {
            if (Wb == null || Wb.Status != "dead") return null;
            var p = Player; Actor best = null; double bd = WorldBoss.OPEN_R;
            foreach (var b in Wb.Boxes)
            {
                if (b.Taken || b.ActorId == 0) continue; double d = Dist(p.X, p.Y, b.X, b.Y);
                if (d <= bd) { foreach (var o in Mobs) if (o.Id == b.ActorId) { best = o; bd = d; break; } }
            }
            return best;
        }

        /// <summary>
        /// Vì sao chưa mở được hộp, rương (quái làm vật id); null là mở được. Điều kiện server (gf_CheckBaseCondition(79), GetToNpcDamageByName):
        /// cấp từ 79, đã vào phái, đã gây sát thương lên boss đợt này; hộp nhỏ mỗi đợt một hộp, rương vàng mỗi ngày một lần; phải đứng gần
        /// </summary>
        public string WbOpenWhy(double actorId)
        {
            var w = Wb; if (w == null || w.Status != "dead") return "Không có bảo rương boss thế giới ở đây.";
            var b = WbBoxOf(actorId); string name = b?.Big == true ? WorldBoss.BIG_MOB.Name : WorldBoss.BOX_MOB.Name;
            if (b == null || b.Taken) return "Động tác quá chậm, bảo rương đã bị người khác nhặt mất.";
            if (Dead) return "Đang trọng thương.";
            if (Away) return "Đang vắng mặt.";
            if (Dist(Player.X, Player.Y, b.X, b.Y) > WorldBoss.OPEN_R) return "Đứng gần " + name + " hơn mới mở được.";
            if (C.Lvl < WorldBoss.OPEN_LVL || C.Sect == "tanthu") return "Người chơi cấp " + Js.Grp(WorldBoss.OPEN_LVL) + " trở lên đã gia nhập hệ phái mới có thể tham gia hoạt động.";
            if (!WbJoined) return "Chỉ có người chơi tham gia tiêu diệt BOSS mới có thể mở bảo rương.";
            if (!b.Big && C.Mats[WorldBoss.K_BOX] == w.Key) return "Đã nhận phần thưởng " + name + " rồi, không thể nhận lại.";
            if (b.Big && C.Mats[WorldBoss.K_BIG] == Economy.DayOf(C.Epoch)) return "Mỗi ngày chỉ được nhận 1 lần phần thưởng " + name + ".";
            if (w.Chan != null) return "Đang mở " + WorldBoss.BIG_MOB.Name + ".";
            return null;
        }

        /// <summary>
        /// Mở hộp, rương (quái làm vật id): hộp nhỏ mở ngay (kinh nghiệm, một món theo bảng); rương vàng thì kênh WorldBoss.BIG_CHANNEL giây,
        /// người chơi bị định thân, chết thì hủy (wb_player_death.lua); kênh xong mà rương còn thì lấy được
        /// </summary>
        public bool WbOpen(double actorId)
        {
            var why = WbOpenWhy(actorId); if (why != null) { Log(why, "bad"); return false; }
            var w = Wb; var b = WbBoxOf(actorId); Stop();
            if (b.Big)
            {
                w.Chan = b; w.ChanLeft = WorldBoss.BIG_CHANNEL;
                AddBuff(Player, new Buff { Id = "wb_kenh", Name = "Mở " + WorldBoss.BIG_MOB.Name, T = WorldBoss.BIG_CHANNEL + 1, Dur = WorldBoss.BIG_CHANNEL + 1, Root = true, Good = true, Color = "#ffd27a" });
                Log("Đang mở " + WorldBoss.BIG_MOB.Name + ", giữ yên " + Js.Grp(WorldBoss.BIG_CHANNEL) + " giây.", "info");
                Rev++; return true;
            }
            b.Taken = true; C.Mats[WorldBoss.K_BOX] = w.Key; TickWbBoxes(0);
            WbSmallAward();
            Rev++; return true;
        }

        /// <summary>Kênh rương vàng mỗi nhịp: chết, vắng mặt hay rương bị lấy thì hủy; hết giờ kênh thì lấy rương</summary>
        void TickWbChan(double dt)
        {
            var w = Wb; if (w.Chan == null) return;
            if (Dead) { WbCancelChan("Trọng thương, việc mở " + WorldBoss.BIG_MOB.Name + " bị hủy."); return; }
            if (Away || w.Chan.Taken) { WbCancelChan("Động tác quá chậm, bảo rương đã bị người khác nhặt mất."); return; }
            w.ChanLeft -= dt; if (w.ChanLeft > 0) return;
            var b = w.Chan; WbCancelChan(null);
            b.Taken = true; C.Mats[WorldBoss.K_BIG] = Economy.DayOf(C.Epoch); TickWbBoxes(0);
            WbBigAward();
            Rev++;
        }

        void WbCancelChan(string why)
        {
            var w = Wb; if (w == null || w.Chan == null) return;
            w.Chan = null; w.ChanLeft = 0; Player.Buffs.RemoveAll(b => b.Id == "wb_kenh");
            if (why != null) Log(why, "bad");
            Rev++;
        }

        /* ---------------- Vòng B7: cho giao diện và auto ---------------- */

        /// <summary>
        /// Vì sao auto chưa đi đánh boss thế giới được; null là đi được: có đợt đang chạy hay còn hộp, không vắng mặt, không ở lôi đài, phó
        /// bản, chiến trường, Thử võ công, đại lao; cấp từ 79 và đã vào phái như điều kiện mở hộp của server
        /// </summary>
        public string WbAutoWhy()
        {
            var w = Wb; if (w == null || w.Status == "gone") return "Không có boss thế giới.";
            if (Away) return "Đang vắng mặt.";
            if (Testing != null || Duel != null || Dungeon != null || Bf != null || InArena) return "Đang bận việc khác.";
            if (PkJail > 0) return "Đang ngồi đại lao.";
            if (C.Lvl < WorldBoss.OPEN_LVL || C.Sect == "tanthu") return "Cấp " + Js.Grp(WorldBoss.OPEN_LVL) + " trở lên đã gia nhập môn phái mới tham gia được.";
            if (!CanTravel(w.Boss.Map)) return "Chưa tới được " + w.Boss.MapName + ".";
            return null;
        }

        /// <summary>Người chơi còn mở được hộp nhỏ của đợt này, rương vàng của hôm nay (đã gây sát thương lên boss)</summary>
        public bool WbCanBox => Wb != null && Wb.Status == "dead" && WbJoined && C.Mats[WorldBoss.K_BOX] != Wb.Key;
        public bool WbCanBig => Wb != null && Wb.Status == "dead" && WbJoined && C.Mats[WorldBoss.K_BIG] != Economy.DayOf(C.Epoch);

        /// <summary>
        /// Hộp hay rương người chơi nên tới mở (bỏ qua khoảng cách, cho auto và nút Tới bảo rương): hộp nhỏ còn lại trong WB_BOX_NEAR ô trước
        /// (mở ngay), rồi rương vàng, rồi hộp nhỏ gần nhất; null khi không còn gì mở được
        /// </summary>
        public WbBox WbWant()
        {
            var w = Wb; if (w == null || w.Status != "dead" || !WbJoined) return null;
            WbBox near = null; double nd = double.MaxValue; WbBox big = null;
            foreach (var b in w.Boxes)
            {
                if (b.Taken) continue;
                if (b.Big) { if (WbCanBig && w.Chan == null) big = b; continue; }
                if (!WbCanBox) continue;
                double d = Dist(Player.X, Player.Y, b.X, b.Y); if (d < nd) { nd = d; near = b; }
            }
            if (near != null && nd <= WB_BOX_NEAR) return near;
            return big ?? near;
        }
        /// <summary>Hộp nhỏ trong chừng này ô thì auto mở trước khi kênh rương vàng (mở hộp nhỏ không phải đứng kênh)</summary>
        const double WB_BOX_NEAR = 5;

        /// <summary>Hộp nhỏ còn lại, rương vàng còn không</summary>
        public int WbBoxesLeft(out bool big)
        {
            big = false; int n = 0; if (Wb == null) return 0;
            foreach (var b in Wb.Boxes) { if (b.Taken) continue; if (b.Big) big = true; else n++; }
            return n;
        }

        /// <summary>Hạng của người chơi trong sổ sát thương (1 là cao nhất, 0 là chưa đánh) và số người có tên trong sổ</summary>
        public int WbRank(out int total)
        {
            total = 0; if (Wb == null) return 0;
            double me = Wb.Hits.TryGetValue("p", out var h) ? h.Dmg : 0; int above = 0;
            foreach (var kv in Wb.Hits) { if (kv.Value.Dmg <= 0) continue; total++; if (kv.Key != "p" && kv.Value.Dmg > me) above++; }
            return me > 0 ? above + 1 : 0;
        }
        /// <summary>Sát thương người chơi (gộp thú gọi ra) đã gây lên boss của đợt</summary>
        public double WbMyDmg => Wb != null && Wb.Hits.TryGetValue("p", out var h) ? h.Dmg : 0;

        /* ---------------- Vòng B5: thưởng thật, bán món hàng ---------------- */

        /// <summary>Kinh nghiệm theo số JX2 quy sang thang game (WorldBoss.Xp: cùng phần trăm một cấp)</summary>
        double WbXp(double jx2) { double v = WorldBoss.Xp(jx2, C.Lvl, C.Rebirth); GainXp(v); return v; }

        /// <summary>Cất một dòng thưởng vào c.Mats (món khóa ở khóa "k_"), báo nhật ký; món có cờ News thì báo toàn server</summary>
        void WbGive(WbAward a, string from)
        {
            var k = Shops.MatKey(a.Goods, a.Locked); C.Mats[k] = Math.Max(0, C.Mats[k]) + a.N;
            var look = ItemLooks.Goods(a.Goods); string nm = look?.Name ?? a.Goods;
            Emit(new LootEvent { Kind = "item", Text = nm, N = a.N, Q = look?.Quality ?? 1 });
            Log(from + ": nhận " + Js.Grp(a.N) + " " + nm + (a.Locked ? " (khóa)" : "") + ".", "good");
            if (a.News) Log(WorldBoss.SayLucky(C.Name, from, nm, a.N), "ht");
        }

        /// <summary>Thưởng hạ boss (wb_KillAward): kinh nghiệm, 1 Thiên Văn Thạch, 20 Mảnh Mật Tịch; báo toàn server</summary>
        void WbKillAward()
        {
            double xp = WbXp(WorldBoss.JX2_KILL_XP);
            foreach (var a in WorldBoss.KILL) WbGive(new WbAward { Goods = a.Goods, N = a.N, Locked = a.Locked }, "Tiêu diệt BOSS");
            Log($"Chúc mừng [{C.Name}] đã tiêu diệt {Wb.Boss.Name}, nhận được {Js.Grp(xp)} kinh nghiệm, {ItemLooks.Goods(WorldBoss.MANH_MAT_TICH).Name}*20, {ItemLooks.Goods(VanSuc.THIEN_VAN).Name}*1.", "ht");
        }

        /// <summary>Đại Chiến Bảo Hạp (wb_SmallBoxAward): kinh nghiệm cộng một món theo bảng WorldBoss.SMALL</summary>
        void WbSmallAward()
        {
            double xp = WbXp(WorldBoss.JX2_SMALL_XP); Log(WorldBoss.BOX_MOB.Name + ": được " + Js.Grp(xp) + " kinh nghiệm.", "good");
            WbGive(WorldBoss.Roll(WorldBoss.SMALL, WbRng.Next()), WorldBoss.BOX_MOB.Name);
            // Túi Quà Võ Lâm (_ksg_onActivityFinish_OpenSmallBox_WorldBoss): 10 túi
            TqGive(TuiQua.WB_SMALL_N, WorldBoss.BOX_MOB.Name); SktGive(SuKienThang.SRC_WB_SMALL, WorldBoss.BOX_MOB.Name);
        }

        /// <summary>Rương Vàng Đại Chiến (wb_BigBoxAward): kinh nghiệm, 40 Mảnh Mật Tịch, cộng một món theo bảng WorldBoss.BIG</summary>
        void WbBigAward()
        {
            double xp = WbXp(WorldBoss.JX2_BIG_XP); Log(WorldBoss.BIG_MOB.Name + ": được " + Js.Grp(xp) + " kinh nghiệm.", "good");
            WbGive(WorldBoss.BIG_FIXED, WorldBoss.BIG_MOB.Name);
            WbGive(WorldBoss.Roll(WorldBoss.BIG, WbRng.Next()), WorldBoss.BIG_MOB.Name);
            // Thiên Cang Lệnh, Thiên Môn Kim Lệnh theo bảng Boss Năm Mới (Game.TrangBiBo.cs, docs/thiet-ke/trang-bi-su-mon-chien-truong.md vòng 5)
            TbbBossRoll(WorldBoss.BIG_MOB.Name);
            // Phiếu Đổi Mật Tịch Siêu Cấp 1% (Data/MatTichNguon.WB_PHIEU_P [Đ])
            MtWbRoll(WorldBoss.BIG_MOB.Name);
            // Vé Tiếu Y (docs/thiet-ke/thoi-trang.md mục 6, [Đ]): Đồng 30%, Bạc 5%
            TtVeRoll(WorldBoss.BIG_MOB.Name, ThoiTrang.VE_WB);
            // Túi Quà Võ Lâm (_ksg_onActivityFinish_OpenGoldBox_WorldBoss): 20 túi
            TqGive(TuiQua.WB_BIG_N, WorldBoss.BIG_MOB.Name); SktGive(SuKienThang.SRC_WB_BIG, WorldBoss.BIG_MOB.Name);
        }

        /// <summary>Số món id đang có (phần tự do cộng phần khóa)</summary>
        double GoodsAll(string id) => Math.Max(0, GoodsHave(id, false)) + Math.Max(0, GoodsHave(id, true));
        /// <summary>Tiền bán n món id cho tiệm (Đồng)</summary>
        public double SellGoodsValue(string id, double n) => GoodsSellPrice(id) * n;
        /// <summary>
        /// Giá bán một món cho tiệm: món thưởng boss thế giới (WorldBoss.SELL), món rơi Lan Hoa (LanHoa.SELL), Thiên Lý Truyền Âm Phù Chỉ (LatVat.SELL)
        /// hay nguyên liệu 1, 2, 3 của Sự kiện tháng (SuKienThang.MAT_SELL); 0 là không bán
        /// </summary>
        static double GoodsSellPrice(string id) => id == null ? 0 : WorldBoss.GOODS[id] != null ? WorldBoss.SELL[id] : LanHoa.GOODS[id] != null ? LanHoa.SELL[id] : MonThuong.SELL[id] > 0 ? MonThuong.SELL[id]
            : SuKienThang.IsMat(id) ? SuKienThang.MAT_SELL : LatVat.SELL[id];

        /// <summary>
        /// Vì sao chưa bán được n món id; null là bán được. Chỉ món thưởng boss thế giới, món rơi Lan Hoa chưa có công dụng (WorldBoss.GOODS,
        /// LanHoa.GOODS) và nguyên liệu của sự kiện tháng đang chạy bán cho tiệm
        /// </summary>
        public string SellGoodsWhy(string id, double n)
        {
            if (!(GoodsSellPrice(id) > 0)) return "Món này không bán cho tiệm.";
            // Nguyên liệu tháng khác chờ bị thu hồi ở lần xét sang tháng kế tiếp (SktExpire), không bán được để đổi ra tiền
            if (SuKienThang.IsMat(id) && SuKienThang.MonthOfItem(id) != SktMonthNow) return "Món của sự kiện tháng khác, không còn bán được.";
            if (n < 1 || n != Math.Floor(n)) return "Số lượng không hợp lệ.";
            if (GoodsAll(id) < n) return "Không đủ " + ItemLooks.Goods(id).Name + " để bán.";
            return null;
        }
        /// <summary>Bán n món id cho tiệm, món khóa bán trước; được WorldBoss.SELL × n Đồng. Bán được ở mọi nơi như bán trang bị (Game.Sell)</summary>
        public bool SellGoods(string id, double n)
        {
            if (SellGoodsWhy(id, n) != null) return false;
            var m = C.Mats; string lk = Shops.MatKey(id, true), fk = Shops.MatKey(id, false);
            double fromLock = Math.Min(n, Math.Max(0, m[lk])); m[lk] = m[lk] - fromLock; m[fk] = m[fk] - (n - fromLock);
            double v = SellGoodsValue(id, n); C.Money += v;
            Log("Bán " + Js.Grp(n) + " " + ItemLooks.Goods(id).Name + ", được " + Economy.Money(v) + ".", "good");
            Rev++; return true;
        }
    }
}
