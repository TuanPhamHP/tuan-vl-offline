// Boss sư môn (Data/BossSuMon.cs, docs/thiet-ke/boss-su-mon.md; chủ dự án chốt 25/12/2026): mỗi ngày hai đợt 10 giờ và 22 giờ theo giờ thật
// GMT+7 (c.Epoch), mỗi đợt cả bảy boss cùng ra ở đất môn phái, sống 30 phút. Chỉ chạy khi BsmOn (App bật; sim, test để tắt nên chuỗi ngẫu
// nhiên, mốc sim không đổi). Không lưu trạng thái đợt: boss đã gục hay hết giờ ghi khóa đợt ở c.Mats[BossSuMon.KDone(id)] để mở lại game
// giữa đợt thì boss đó không ra lại. Lúc vắng mặt (chạy bù) boss không có thân, không có thưởng.
// Boss chỉ có thân (quái trong Mobs) khi người chơi đứng ở map của boss; rời map thì giữ máu đã mất. Chỉ số tuyệt đối của npcs.txt thay số
// MkMob tính theo cấp. Bộ não là bộ não PK của người chơi ảo (Game.GiangHo.PkAi.cs) với tay nghề cao nhất: bộ chiêu của phái boss (tăng sức,
// lướt, khống chế, chiêu lan), né chiêu, đón đầu, xung kích; thấy người chơi trong BossSuMon.AGGRO ô hay bị đánh thì đánh, người chơi gục hay
// ra xa BossSuMon.DROP ô thì về chỗ ra (không hồi máu). Boss gục: đội hạ boss nhận kinh nghiệm của mẫu và Túi tùy thân; 10 Túi cao thủ đứng
// 5 phút quanh xác, ai đã báo danh hôm nay ở Đặc sứ Võ Lâm thì mở được một túi mỗi ngày.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    /// <summary>Một đợt boss sư môn đang chạy (không lưu): khóa đợt, mốc bắt đầu, hết giờ (ms UTC), bảy boss</summary>
    public sealed class BsmState
    {
        public double Key, Start, End;
        public readonly List<BsmLive> Bosses = new List<BsmLive>();
    }

    /// <summary>
    /// Một boss của đợt: "live" còn ở map, "dead" đã gục (còn túi quanh xác), "gone" đã hết giờ hay đã xong từ trước; sinh lực còn (giữ khi
    /// không có thân), id quái trên map hiện tại (0 là chưa có thân); người hạ; Túi cao thủ quanh xác và giờ chúng biến mất (ms UTC)
    /// </summary>
    public sealed class BsmLive
    {
        public BsmBoss Boss; public string Status = "live"; public double Hp, ActorId;
        public string Killer;
        public readonly List<WbBox> Chests = new List<WbBox>(); public double ChestEnd, DeadX, DeadY; public bool ChestPending;
    }

    public partial class Game
    {
        /// <summary>Bật boss sư môn (Runtime/App bật; sim, test để tắt)</summary>
        public bool BsmOn;
        /// <summary>Đợt boss sư môn đang chạy hay vừa xong (còn túi quanh xác); null khi ngoài khung giờ hoặc sự kiện tắt</summary>
        public BsmState Bsm;
        /// <summary>Bộ não PK của từng boss đang có thân (theo id boss)</summary>
        readonly Dictionary<string, PcState> bsmBrain = new Dictionary<string, PcState>();
        /// <summary>Ngập ngừng sau mỗi chiêu (giây), như người chơi ảo PK (Bots.THINK) nhưng nhanh hơn vì tay nghề cao nhất</summary>
        const double BSM_THINK = 0.35;
        Rng bsmRng;
        /// <summary>RNG riêng của boss sư môn (rải túi, rút thưởng), không đụng chuỗi ngẫu nhiên của chiến đấu</summary>
        Rng BsmRng => bsmRng ?? (bsmRng = new Rng(0xb5a0 + nid));

        /// <summary>Giây còn lại của đợt đang chạy (0 khi ngoài khung)</summary>
        public double BsmLeft => Bsm == null ? 0 : Math.Max(0, (Bsm.End - C.Epoch) / 1000);
        /// <summary>Boss của đợt có thân là quái id; null khi không phải</summary>
        public BsmLive BsmOf(double actorId)
        {
            if (Bsm == null || actorId == 0) return null;
            foreach (var l in Bsm.Bosses) if (l.ActorId == actorId) return l;
            return null;
        }
        /// <summary>Quái này là thân một boss sư môn đang đứng ở map</summary>
        public bool IsBsm(Actor m) => Bsm != null && m != null && BsmOf(m.Id) != null;
        /// <summary>Quái này là Túi cao thủ quanh xác boss sư môn (quái làm vật)</summary>
        public bool BsmIsChest(Actor m) => Bsm != null && m?.Def?.Id != null && m.Def.Id.StartsWith("bsm_tui_", StringComparison.Ordinal);
        /// <summary>Đã báo danh hôm nay ở Đặc sứ Võ Lâm</summary>
        public bool BsmSigned => C.Mats[BossSuMon.K_SIGN] == Economy.DayOf(C.Epoch);
        /// <summary>Hôm nay đã mở Túi cao thủ</summary>
        public bool BsmChestToday => C.Mats[BossSuMon.K_CHEST] == Economy.DayOf(C.Epoch);

        /// <summary>Mỗi nhịp khi BsmOn: mở đợt đúng giờ, giữ thân boss theo map người chơi, boss biến mất khi hết 30 phút, giữ túi quanh xác</summary>
        void TickBsm(double dt)
        {
            var c = C;
            int slot = BossSuMon.SlotAt(c.Epoch, out double start);
            if (Bsm != null && c.Epoch >= Bsm.End) BsmTimeUp();
            if (Bsm != null && Bsm.Start != start && !BsmChestsLeft()) { BsmClear(); Bsm = null; }
            if (slot >= 0 && Bsm == null)
            {
                double key = BossSuMon.SlotKey(Economy.DayOf(start), slot);
                var st = new BsmState { Key = key, Start = start, End = start + BossSuMon.LIFE * 1000 };
                bool any = false;
                foreach (var b in BossSuMon.BOSSES)
                {
                    var l = new BsmLive { Boss = b, Hp = b.Hp };
                    if (c.Mats[BossSuMon.KDone(b.Id)] >= key) l.Status = "gone"; else any = true;
                    st.Bosses.Add(l);
                }
                Bsm = st;
                if (any && !Away) Log(BossSuMon.SAY_APPEAR, "ht");
                Rev++;
            }
            var w = Bsm; if (w == null) return;
            foreach (var l in w.Bosses)
            {
                if (l.Status == "dead") { if (l.ChestPending) { l.ChestPending = false; BsmMakeChests(l); } BsmTickChests(l); continue; }
                if (l.Status != "live") continue;
                var body = BsmBody(l);
                if (l.ActorId != 0 && body == null) { l.ActorId = 0; bsmBrain.Remove(l.Boss.Id); }   // đổi map: Mobs đã dựng lại
                if (body != null)
                {
                    if (body.Hp <= 0) { if (body.State != "dead") BsmDie(body, 0); continue; }
                    if (!BsmCanShow(l.Boss)) { BsmHide(l, body); continue; }
                    l.Hp = body.Hp;
                    continue;
                }
                if (BsmCanShow(l.Boss)) BsmSpawn(l);
            }
        }

        /// <summary>Boss, túi có thân được không: người chơi có mặt ở map của boss, không ở lôi đài, phó bản, chiến trường, Thử võ công</summary>
        bool BsmCanShow(BsmBoss b) => !Away && Testing == null && Duel == null && Dungeon == null && Bf == null && Map.Def.Id == b.Map;

        /// <summary>Thân của boss ở map hiện tại; null khi không có</summary>
        Actor BsmBody(BsmLive l) { if (l.ActorId == 0) return null; foreach (var m in Mobs) if (m.Id == l.ActorId) return m; return null; }

        /// <summary>Còn Túi cao thủ chưa hết giờ ở boss nào không</summary>
        bool BsmChestsLeft() { if (Bsm == null) return false; foreach (var l in Bsm.Bosses) if (l.Status == "dead" && C.Epoch < l.ChestEnd) return true; return false; }

        /// <summary>
        /// Bộ chiêu của boss: mọi chiêu chủ động của nhánh boss ở cấp chiêu cao nhất cấp BossSuMon.KIT_LVL luyện được, như người chơi ảo
        /// (PcChar: bỏ bị động, gọi thú, hồi máu, tụ khí, bật tắt, bẫy, tường; chiêu múa giữ tối đa 8 nhịp); chiêu không ghi loại sát thương lấy
        /// loại của nhánh
        /// </summary>
        public static List<SkillDef> BsmKit(BsmBoss b)
        {
            var kit = new List<SkillDef>();
            foreach (var s in Skills.Of(b.Sect, b.Branch))
            {
                if (s.Unlock > BossSuMon.KIT_LVL || s.Kind == "passive" || s.Kind == "summon" || s.Kind == "heal" || s.Gather || s.Toggle || s.Trap || s.Wall.HasValue) continue;
                var sd = Skills.At(s, FoeSkillLv(s, BossSuMon.KIT_LVL));
                if (sd.Dance || sd.Dmg == null) { sd = sd.CloneDef(); if (sd.Dance) { sd.Dance = false; if (Tr(sd.Ticks)) sd.Ticks = Math.Min(sd.Ticks.Value, 8); } if (sd.Dmg == null) sd.Dmg = Skills.DmgOf(b.Sect, b.Branch); }
                kit.Add(NpcSk(sd));
            }
            return kit;
        }

        /// <summary>Dựng thân boss ở chỗ ra với chỉ số tuyệt đối của npcs.txt, máu còn lại của đợt, bộ não PK mới</summary>
        Actor BsmSpawn(BsmLive l)
        {
            var b = l.Boss;
            var at = PathFind.NearestFree(Map, new Pt(b.X, b.Y)) ?? new Pt(b.X, b.Y);
            var m = MkMob(b.Mob, BossSuMon.LVL, at.X, at.Y, false, false);
            var st = m.St;
            st.HpMax = b.Hp; st.PatkMin = BossSuMon.PATK_MIN; st.PatkMax = BossSuMon.PATK_MAX; st.MatkMin = BossSuMon.MATK_MIN; st.MatkMax = b.MatkMax;
            st.Patk = (st.PatkMin + st.PatkMax) / 2; st.Matk = (st.MatkMin + st.MatkMax) / 2;
            st.Pdef = 0; st.PdefP = b.PdefP; st.Mdef = b.Mdef; st.MdefP = b.MdefP; st.DodgeR = BossSuMon.DODGE; st.AccR = BossSuMon.ACC;
            // Nội lực không cạn: bộ não PK xét a.Mp trước khi chọn chiêu
            st.MpMax = 1e9; m.Mp = st.MpMax;
            m.Hp = Math.Max(1, Math.Min(l.Hp, st.HpMax));
            l.ActorId = m.Id;
            bsmBrain[b.Id] = new PcState { Kit = BsmKit(b), Knack = BossSuMon.KNACK };
            Rev++; return m;
        }

        /// <summary>Bỏ thân boss khỏi map (giữ máu ở đợt); lệnh đánh đang nhắm boss thì thôi</summary>
        void BsmHide(BsmLive l, Actor body)
        {
            l.Hp = Math.Max(1, body.Hp); Mobs.Remove(body); l.ActorId = 0; bsmBrain.Remove(l.Boss.Id);
            if (Order != null && Order.Target == body.Id) Order = null;
            Rev++;
        }

        /// <summary>Hết 30 phút: boss còn sống biến mất (không ai có thưởng), ghi đợt đã xong cho từng boss</summary>
        void BsmTimeUp()
        {
            var w = Bsm; bool any = false;
            foreach (var l in w.Bosses)
            {
                if (l.Status != "live") continue;
                var body = BsmBody(l); if (body != null) BsmHide(l, body);
                l.Status = "gone"; C.Mats[BossSuMon.KDone(l.Boss.Id)] = Math.Max(C.Mats[BossSuMon.KDone(l.Boss.Id)], w.Key); any = true;
            }
            if (!any) return;
            if (!Away) Log(BossSuMon.SAY_GONE, "ht");
            Rev++;
        }

        /// <summary>Bỏ mọi thân boss, túi khỏi map</summary>
        void BsmClear()
        {
            if (Bsm == null) return;
            foreach (var l in Bsm.Bosses)
            {
                if (l.ActorId != 0) Mobs.RemoveAll(o => o.Id == l.ActorId);
                foreach (var t in l.Chests) if (t.ActorId != 0) Mobs.RemoveAll(o => o.Id == t.ActorId);
                l.ActorId = 0; l.Chests.Clear();
            }
            bsmBrain.Clear();
        }

        /// <summary>Đòn của người phía người chơi (người chơi, thú gọi ra, đồng đội bot)</summary>
        bool BsmOurs(double src)
        {
            if (src == Player.Id) return true;
            foreach (var pet in Pets) if (pet.Id == src) return true;
            foreach (var a in Allies) if (a.Id == src) return true;
            return false;
        }

        /// <summary>
        /// Boss gục (ApplyDamage gọi thay KillMob): ghi đợt đã xong, báo toàn server; đội người chơi hạ thì người chơi nhận kinh nghiệm của mẫu
        /// và Túi tùy thân (bảng rơi npcdroprate*.ini luôn ra đúng một túi); rải 10 Túi cao thủ ở nhịp kế (đang duyệt Mobs)
        /// </summary>
        void BsmDie(Actor a, double src)
        {
            var l = BsmOf(a.Id); if (l == null || l.Status != "live") return;
            var b = l.Boss;
            a.Hp = 0; a.State = "dead"; a.StateT = 0; a.Buffs = new List<Buff>(); a.Path = new List<Pt>(); a.Target = 0;
            bsmBrain.Remove(b.Id);
            l.Status = "dead"; l.Hp = 0; C.Mats[BossSuMon.KDone(b.Id)] = Math.Max(C.Mats[BossSuMon.KDone(b.Id)], Bsm.Key);
            bool ours = BsmOurs(src);
            l.Killer = ours ? C.Name : Actor(src)?.Name ?? "hào kiệt giang hồ";
            C.Stat.Kills++; C.Stat.Bosses++;
            if (ours) SkKill(true);
            if (ours && !Away)
            {
                double xp = WorldBoss.Xp(BossSuMon.KILL_XP, C.Lvl, C.Rebirth); GainXp(xp);
                var k = Shops.MatKey(b.Bag, false); C.Mats[k] = Math.Max(0, C.Mats[k]) + 1;
                var look = ItemLooks.Goods(b.Bag);
                Emit(new LootEvent { Kind = "item", Text = look?.Name ?? b.Bag, N = 1, Q = look?.Quality ?? 3 });
                Log("Đánh bại " + b.Name + ": được " + Js.Grp(xp) + " kinh nghiệm, 1 " + (look?.Name ?? b.Bag) + ".", "good");
            }
            Emit(new KillEvent { Mob = a.Def.Id, Name = a.Name, Boss = true, X = a.X, Y = a.Y, Xp = 0, Lvl = a.Lvl });
            if (!Away) Log(BossSuMon.SayKilled(l.Killer, b), "ht");
            l.DeadX = a.X; l.DeadY = a.Y; l.ChestEnd = C.Epoch + BossSuMon.CHEST_LIFE * 1000; l.ChestPending = true;
            Rev++;
        }

        /* ---------------- Bộ não PK ---------------- */

        /// <summary>
        /// Bộ não của boss mỗi nhịp (TickMob gọi): ra chiêu đang niệm tới mốc phát (FoeResolve, pk = true để có đẩy lùi, kéo về, đạn đầu sói);
        /// thấy người chơi trong AGGRO ô hay đã bị đánh (m.Target) thì đánh như người chơi ảo PK tay nghề cao nhất: né (PcDodge), giữa hai chiêu
        /// bám theo (PcPress), chọn chiêu theo tình huống (PcPickVs: tăng sức, khống chế người chạy trốn, dồn chiêu lớn khi người chơi bị khống chế,
        /// lướt áp sát), đón đầu chiêu nhắm đất, xung kích lao dần; người chơi gục, tàng hình hay ra xa DROP ô thì về chỗ ra. Trả true là đã xử lý
        /// nhịp này; false khi quái không phải boss sư môn
        /// </summary>
        bool BsmBrain(Actor m, double dt)
        {
            var l = BsmOf(m.Id); if (l == null || !bsmBrain.TryGetValue(l.Boss.Id, out var s)) return false;
            var p = Player;
            m.Mp = m.St.MpMax; m.Returning = false;
            CdTick(s.Cds, CastHold(m), dt); s.Think -= dt;
            if (m.State == "cast")
            {
                bool arrived = s.Pend != null && s.RushLeft > 0 && PcRushStep(m, s, dt);
                if (s.Pend != null && (arrived || m.StateT >= m.CastDur * (s.Pend.Impact ?? 0.45)))
                {
                    var q = s.Pend; s.Pend = null; s.RushLeft = 0;
                    if (p.Hp > 0 && !Dead) FoeResolve(m, q, s.PendX, s.PendY, true);
                }
                if (m.StateT < m.CastDur) return true;
                m.State = "idle"; m.StateT = 0; s.Think = BSM_THINK;
            }
            double dist = Dist(m.X, m.Y, p.X, p.Y);
            bool fight = p.Hp > 0 && !Dead && !Hidden(p) && dist <= (Tr(m.Target) ? BossSuMon.DROP : BossSuMon.AGGRO);
            if (!fight) { BsmCalm(m, s, dt); return true; }
            m.Target = p.Id;
            // Tốc độ người chơi giãn khoảng cách (ô mỗi giây), làm mượt qua vài nhịp
            if (s.PrevD > 0) s.Run = s.Run * 0.7 + (dist - s.PrevD) / dt * 0.3;
            s.PrevD = dist; s.DodgeCd -= dt;
            if (s.DodgeTo != null)
            {
                s.DodgeT -= dt;
                if (s.DodgeT > 0 && Dist(m.X, m.Y, s.DodgeTo.X, s.DodgeTo.Y) > 0.05 && Step(m, s.DodgeTo.X, s.DodgeTo.Y, dt)) return true;
                s.DodgeTo = null; m.State = "idle"; m.StateT = 0;
            }
            var basic = PcBasic(s);
            if (PcDodge(m, s, basic != null && basic.Range > 3, dist, dt)) return true;
            if (s.Think > 0 || (s.Threat != null && !s.Stay)) { PcPress(m, s, basic, dist, dt); return true; }
            var sk = PcPickVs(m, s, dist); if (sk == null) { PcPress(m, s, basic, dist, dt); return true; }
            bool nova = sk.Kind == "nova", self = Skills.SelfCast(sk) && !nova;
            if (!self && (dist > PvpReach(sk) || !ClearLine(m.X, m.Y, p.X, p.Y, 0.05))) { PcChase(m, s, p, Math.Max(1, (nova ? sk.Radius * 0.8 : sk.Range) * 0.85), dt); return true; }
            s.SideTo = null; m.Path = new List<Pt>(); m.Dir = JsMath.Atan2(p.Y - m.Y, p.X - m.X);
            if (Tr(sk.Cd)) s.Cds[sk.Id] = sk.Cd * (1 - m.St.Cdr);
            m.State = "cast"; m.StateT = 0; m.CastDur = CastDur(m, sk); m.CastId = sk.Id; m.Tele = 0;
            double tx = p.X, ty = p.Y;
            if (sk.Kind == "blast")
            {
                // Đón đầu: người chơi đang chạy thì nhắm chỗ nó sẽ tới lúc chiêu nổ, không quá tầm chiêu
                double lead = m.CastDur * (sk.Impact ?? 0.45) * s.Knack / dt;
                tx += (p.X - p.Px) * lead; ty += (p.Y - p.Py) * lead;
                double d = Dist(m.X, m.Y, tx, ty), max = sk.Range + 1;
                if (d > max) { tx = m.X + (tx - m.X) / d * max; ty = m.Y + (ty - m.Y) / d * max; }
            }
            s.Pend = sk; s.PendVs = true; s.PendT = p.Id; s.PendX = tx; s.PendY = ty; s.CastN++; s.CastId = sk.Id; s.RushLeft = 0;
            if (sk.Rush && dist > 1.05)
            {
                // Xung kích: lao tới cách người chơi 1 ô, không quá tầm chiêu, tới mốc Impact thì hết quãng
                double go = Math.Min(sk.Range, dist - 1);
                s.Rx = (p.X - m.X) / dist; s.Ry = (p.Y - m.Y) / dist; s.RushLeft = go; s.RushV = go / Math.Max(0.05, m.CastDur * (sk.Impact ?? 0.45));
            }
            if (sk.Cd >= 20) Log(m.Name + " tung " + sk.Name + ".", "bad");
            return true;
        }

        /// <summary>Không có ai để đánh: thôi giao chiến, đi về chỗ ra (không hồi máu như server: boss không có lệnh về chỗ cũ)</summary>
        void BsmCalm(Actor m, PcState s, double dt)
        {
            m.Target = 0; s.DodgeTo = null; s.Threat = null; s.RushLeft = 0; s.PrevD = 0; s.Run = 0; s.SideTo = null;
            var h = m.Home;
            if (Dist(m.X, m.Y, h.X, h.Y) > 1) Chase(m, h.X, h.Y, 0.5, dt);
            else if (m.State == "move") { m.State = "idle"; m.StateT = 0; m.Path = new List<Pt>(); }
        }

        /// <summary>Đòn vùng của boss (FoeResolve gọi thay cho đòn một người): trúng người chơi (đẩy lùi, kéo về như PK), đồng đội, thú gọi ra trong vùng</summary>
        void BsmStrike(Actor m, SkillDef sd, double x, double y, double r, double k, bool pk)
        {
            var p = Player;
            if (p.Hp > 0 && JsMath.Hypot(p.X - x, p.Y - y) < r + p.R) { Hit(m, p, k, sd); if (pk) FoeShove(m, sd); }
            foreach (var a in Allies.ToArray()) if (a.Hp > 0 && JsMath.Hypot(a.X - x, a.Y - y) < r + a.R) Hit(m, a, k, sd);
            foreach (var a in Pets.ToArray()) if (a.Hp > 0 && JsMath.Hypot(a.X - x, a.Y - y) < r + a.R) Hit(m, a, k, sd);
        }

        /* ---------------- Túi cao thủ quanh xác ---------------- */

        /// <summary>Rải 10 Túi cao thủ lệch ±CHEST_SPREAD ô mỗi trục quanh chỗ boss gục (faction_boss/&lt;boss&gt;.lua)</summary>
        void BsmMakeChests(BsmLive l)
        {
            l.Chests.Clear();
            var grid = Map.Def.Id == l.Boss.Map ? Map : GetMap(l.Boss.Map); var rng = BsmRng; double r = BossSuMon.CHEST_SPREAD;
            for (int i = 0; i < BossSuMon.CHEST_N; i++)
            {
                var at = PathFind.NearestFree(grid, new Pt(l.DeadX + rng.Range(-r, r), l.DeadY + rng.Range(-r, r))) ?? new Pt(l.DeadX, l.DeadY);
                l.Chests.Add(new WbBox { X = at.X, Y = at.Y });
            }
            BsmTickChests(l);
        }

        /// <summary>Túi quanh xác mỗi nhịp: hết 5 phút thì biến mất; dựng thân túi khi người chơi ở map của boss, giữ đầy máu</summary>
        void BsmTickChests(BsmLive l)
        {
            bool over = C.Epoch >= l.ChestEnd, show = !over && BsmCanShow(l.Boss);
            foreach (var t in l.Chests)
            {
                Actor m = null; if (t.ActorId != 0) foreach (var o in Mobs) if (o.Id == t.ActorId) { m = o; break; }
                if (m == null) t.ActorId = 0;
                if (t.Taken || !show) { if (m != null) { Mobs.Remove(m); t.ActorId = 0; } continue; }
                if (m == null) { m = MkMob(BossSuMon.ChestMob(l.Boss), 1, t.X, t.Y, false, false); m.Dir = 0.6; t.ActorId = m.Id; }
                m.Hp = m.St.HpMax; m.Target = 0; m.Path.Clear();
            }
            if (over && l.Chests.Count > 0) l.Chests.Clear();
        }

        /// <summary>Túi cao thủ ứng với quái làm vật id: túi và boss của nó; null khi không phải</summary>
        WbBox BsmChestOf(double actorId, out BsmLive owner)
        {
            owner = null; if (Bsm == null || actorId == 0) return null;
            foreach (var l in Bsm.Bosses) foreach (var t in l.Chests) if (t.ActorId == actorId) { owner = l; return t; }
            return null;
        }

        /// <summary>Túi cao thủ chưa bị lấy gần người chơi nhất trong BossSuMon.OPEN_R ô (cho giao diện); null khi không có</summary>
        public Actor BsmNearChest()
        {
            if (Bsm == null) return null;
            var p = Player; Actor best = null; double bd = BossSuMon.OPEN_R;
            foreach (var l in Bsm.Bosses)
                foreach (var t in l.Chests)
                {
                    if (t.Taken || t.ActorId == 0) continue; double d = Dist(p.X, p.Y, t.X, t.Y);
                    if (d <= bd) foreach (var o in Mobs) if (o.Id == t.ActorId) { best = o; bd = d; break; }
                }
            return best;
        }

        /// <summary>
        /// Vì sao chưa mở được Túi cao thủ (quái làm vật id); null là mở được. Điều kiện server (boss_baoxiang_*.lua): đã báo danh hôm nay, đã vào
        /// lưu phái, hôm nay chưa mở túi nào; phải đứng gần
        /// </summary>
        public string BsmOpenWhy(double actorId)
        {
            var t = BsmChestOf(actorId, out var l);
            if (t == null || t.Taken) return "Động tác quá chậm, túi quà đã bị người khác nhặt mất.";
            if (Dead) return "Đang trọng thương.";
            if (Away) return "Đang vắng mặt.";
            if (Dist(Player.X, Player.Y, t.X, t.Y) > BossSuMon.OPEN_R) return "Đứng gần " + l.Boss.ChestName + " hơn mới mở được.";
            if (!BsmSigned) return BossSuMon.WHY_NO_SIGN;
            if (BossSuMon.Route(C.Branch) == 0) return BossSuMon.WHY_NO_ROUTE;
            if (BsmChestToday) return BossSuMon.WHY_TODAY;
            return null;
        }

        /// <summary>Mở Túi cao thủ: túi biến mất, hôm nay không mở túi khác được; một dòng thưởng theo BossSuMon.CHEST của boss đó</summary>
        public bool BsmOpen(double actorId)
        {
            var why = BsmOpenWhy(actorId); if (why != null) { Log(why, "bad"); return false; }
            var t = BsmChestOf(actorId, out var l); Stop();
            t.Taken = true; C.Mats[BossSuMon.K_CHEST] = Economy.DayOf(C.Epoch); BsmTickChests(l);
            BsmAward(l.Boss, false);
            // Vé Tiếu Y (docs/thiet-ke/thoi-trang.md mục 6, [Đ]): Đồng 20%, Bạc 3%
            TtVeRoll(l.Boss.ChestName, ThoiTrang.VE_BSM);
            // Vật phẩm danh vọng +10 (docs/thiet-ke/danh-vong.md mục 2.4, [Đ])
            DvBsmRoll(l.Boss.ChestName);
            Log("Người chơi " + C.Name + " đánh bại " + l.Boss.Name + ", nhận được Túi tùy thân.", "ht");
            Rev++; return true;
        }

        /* ---------------- Túi tùy thân ---------------- */

        /// <summary>Vì sao chưa mở được Túi tùy thân id (Shops.Usable đã nhận); null là mở được: chỉ cần đã vào lưu phái, hành trang còn ô</summary>
        string BsmBagWhy(string id)
        {
            if (BossSuMon.Route(C.Branch) == 0) return BossSuMon.WHY_BAG_ROUTE;
            if (Chars.BagFull(C)) return "Hành trang đã đầy, chừa một ô để nhận quà.";
            return null;
        }
        /// <summary>Mở Túi tùy thân (đã trừ túi ở UseGoods): một dòng theo BossSuMon.BAG của boss chủ túi</summary>
        void BsmBagOpen(string id) { var b = BossSuMon.OfBag(id); if (b != null) BsmAward(b, true); }

        /* ---------------- Thưởng ---------------- */

        /// <summary>
        /// Một dòng thưởng của Túi cao thủ (bag = false) hay Túi tùy thân (bag = true) của boss b: trước hết gieo mật tịch trung cấp của phái
        /// boss (đều trong nhóm sách), còn lại theo bảng; kinh nghiệm JX2 của dòng quy đổi bằng WorldBoss.Xp. Đồ sư môn theo trọng số lưu phái
        /// của boss (không theo lưu phái người mở), vũ khí cấp 76 theo lưu phái người mở
        /// </summary>
        void BsmAward(BsmBoss b, bool bag)
        {
            var rng = BsmRng; string from = bag ? ItemLooks.Goods(b.Bag)?.Name ?? b.Bag : b.ChestName;
            if (rng.Next() * 1000 < (bag ? BossSuMon.BAG_BOOK : BossSuMon.CHEST_BOOK))
            {
                // Túi cao thủ: cuốn trung cấp đúng hệ phái người mở, mọi hệ phái có cuốn trung cấp (Data/MatTichNguon.BsmBook [Đ]); Túi tùy thân giữ
                // cuốn của phái boss như cũ
                double own = bag ? 0 : MatTichNguon.BsmBook(C.Branch);
                double id = own > 0 ? own : b.Books[(int)Math.Min(b.Books.Length - 1, Math.Floor(rng.Next() * b.Books.Length))];
                var bk = GainBook(id, false); Log(from + ": nhận được mật tịch " + (bk != null ? Jx2Books.Book(id)?.Name : Js.Grp(id)) + ".", "good");
                return;
            }
            var r = BossSuMon.Roll(bag ? BossSuMon.BAG : BossSuMon.CHEST, rng.Next());
            if (r.Xp > 0) { double xp = WorldBoss.Xp(r.Xp, C.Lvl, C.Rebirth); GainXp(xp); Log(from + ": nhận được " + Js.Grp(xp) + " kinh nghiệm.", "good"); }
            switch (r.Kind)
            {
                case BossSuMon.R_WEAPON:
                    {
                        // Hộp vũ khí cấp 76 chưa giám định theo lưu phái người mở, kích hoạt ở Túi đồ (Sim/Game.WeaponKf.cs); nhánh mới không có
                        var box = WeaponKf.BoxOf(BossSuMon.Weapon76(BossSuMon.Route(C.Branch), rng.Next())); if (box != null) BsmGiveGoods(box.Id, from);
                        break;
                    }
                case BossSuMon.R_PANTS: case BossSuMon.R_DECO:
                    BsmGiveTpl(BossSuMon.SuitId(r.Kind, BossSuMon.RouteRoll(b.RouteW, rng.Next()), C.Gender == "nu"), from); break;
                case BossSuMon.R_HEAD: BsmGiveTpl(BossSuMon.SuitId(r.Kind, BossSuMon.RouteRoll(b.HeadW, rng.Next()), C.Gender == "nu"), from); break;
                case BossSuMon.R_TAN0: case BossSuMon.R_TAN1: case BossSuMon.R_TAN2:
                    BsmGiveGoods(BossSuMon.TanKey(BossSuMon.RouteRoll(b.RouteW, rng.Next()), r.Kind == BossSuMon.R_TAN0 ? 0 : r.Kind == BossSuMon.R_TAN1 ? 1 : 2), from); break;
                case BossSuMon.R_SOTAY: BsmGiveGoods(BossSuMon.SO_TAY, from); break;
            }
        }

        /// <summary>Cho một món JX2 (mã game) vào hành trang, khóa như đồ thưởng; mã null (nhánh mới không có vũ khí cấp 76) thì thôi</summary>
        void BsmGiveTpl(string tid, string from)
        {
            var tp = tid == null ? null : Jx2Items.Get(tid); if (tp == null) return;
            var c = C; var it = Items.FromTpl(tp, c.NextId++, c.Sect); it.Bind = true; c.Bag.Add(it);
            Emit(new LootEvent { Kind = "item", Text = Items.ItemName(it), Q = it.Q });
            Log(from + ": nhận được " + Items.ItemName(it) + ".", "good");
        }

        /// <summary>Cho một món hàng vào c.Mats</summary>
        void BsmGiveGoods(string id, string from)
        {
            var k = Shops.MatKey(id, false); C.Mats[k] = Math.Max(0, C.Mats[k]) + 1;
            var look = ItemLooks.Goods(id);
            Emit(new LootEvent { Kind = "item", Text = look?.Name ?? id, N = 1, Q = look?.Quality ?? 3 });
            Log(from + ": nhận được 1 " + (look?.Name ?? id) + ".", "good");
        }

        /* ---------------- Báo danh ở Đặc sứ Võ Lâm ---------------- */

        /// <summary>
        /// Vì sao chưa báo danh được; null là được (get_boss_task_now): cấp từ 75, kỹ năng cấp 55 của lưu phái đủ cấp 7, trước 20 giờ; hôm nay đã
        /// báo danh thì nhắc giờ
        /// </summary>
        public string BsmSignWhy()
        {
            var c = C;
            if (c.Lvl < BossSuMon.SIGN_LVL) return BossSuMon.WHY_LVL;
            int route = BossSuMon.Route(c.Branch);
            if (!BossSuMon.SKILL55.TryGetValue(route, out var sk) || c.Skills[sk] < BossSuMon.SKILL55_LV) return BossSuMon.WHY_SKILL;
            if (BsmSigned) return BossSuMon.SAY_SIGNED;
            if (BossSuMon.DayMin(c.Epoch) >= BossSuMon.SIGN_END_MIN) return BossSuMon.WHY_LATE;
            return null;
        }
        /// <summary>Báo danh thí luyện sư môn hôm nay (task 88 = hôm nay, task 89 = 1)</summary>
        public bool BsmSign()
        {
            var why = BsmSignWhy(); if (why != null) { Log(why, BsmSigned ? "info" : "bad"); return false; }
            C.Mats[BossSuMon.K_SIGN] = Economy.DayOf(C.Epoch);
            Log(BossSuMon.SAY_SIGNED, "good"); Rev++; return true;
        }
    }
}
