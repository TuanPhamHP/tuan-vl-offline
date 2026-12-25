// Lôi đài tỉ thí: đấu 1 chọi 1 với một đấu thủ máy (Core/Data/Arena.cs). Bản đầu: đấu ngay tại chỗ trong thành, đấu thủ là một quái
// hình người mang chỉ số của người chơi nhân hệ số mức; sân đấu riêng và đấu thủ dùng chiêu của phái làm ở đợt sau.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    /// <summary>Trận đang đấu (không lưu): mức, đấu thủ, giây còn lại; Over khác null là trận đã ngã ngũ, chờ kết toán ở đầu nhịp sau</summary>
    public class DuelState
    {
        public int Tier;
        public double MobId, T;
        /// <summary>Giây đếm ngược còn lại trước khi trận bắt đầu (Arena.READY); trong lúc này hai bên chưa đánh được nhau</summary>
        public double Wait;
        /// <summary>Phái, tên và biệt hiệu của đấu thủ (ArenaText.FIGHTERS)</summary>
        public string Sect, Name, Nick;
        /// <summary>Bộ chiêu của đấu thủ (đúng cấp chiêu), hồi chiêu từng chiêu, chiêu đang niệm và chỗ nhắm lúc bắt đầu niệm</summary>
        public List<SkillDef> Kit; public JsMap<double> Cds; public SkillDef Pend; public double PendX, PendY;
        /// <summary>Hồi lùi giữ tầm, đang lùi</summary>
        public double KiteCd; public bool Kiting;
        /// <summary>null | "win" | "ko" (hết máu) | "time" (hết giờ) | "quit" (bỏ cuộc) | "left" (rời chỗ đấu)</summary>
        public string Over;
        /// <summary>Số bình sinh lực mỗi bên đã uống trong trận (tối đa Arena.POTS); bậc bình và hồi bình của đấu thủ (−1 là không có)</summary>
        public int Pots, FoePots; public int FoePotT = -1; public double FoePotCd;
        /// <summary>Giây đấu thủ còn ngập ngừng trước khi ra chiêu kế (Arena.FOE_THINK sau mỗi chiêu)</summary>
        public double Think;
        /// <summary>Hồi né chiêu</summary>
        public double DodgeCd;
    }

    /// <summary>Kết quả trận vừa xong, để giao diện hiện bảng kết quả</summary>
    public class DuelResult
    {
        public bool Win, Counted;
        public string Why, Name, Nick, Sect;
        public int Tier;
        /// <summary>Chỉ số dòng lời kết quả trong ArenaText.RESULT[Why], gieo sẵn để bảng vẽ lại không đổi lời</summary>
        public int Line;
        /// <summary>Trận này là trận có thưởng cuối cùng trong ngày (được Arena.DAY_FAME danh vọng)</summary>
        public bool DayDone;
        public double Merit, Fame;
        /// <summary>Quân hàm mới đạt sau trận (tên), không lên bậc thì null</summary>
        public string Rank;
    }

    public partial class Game
    {
        public DuelState Duel;
        public DuelResult LastDuel;
        /// <summary>Đang đứng trên lôi đài (giữa các trận cũng vậy, tới khi LeaveArena)</summary>
        public bool InArena => Map.Def.Id == Arena.MAP;
        /// <summary>Phông của sân đấu đang dùng (chỉ số trong Arena.SCENES), theo mức của trận gần nhất</summary>
        public int ArenaScene { get; private set; }
        /// <summary>Chỗ đứng trước khi lên đài, để Rời đài trả về đúng chỗ (không lưu)</summary>
        string arenaFromMap; Pt arenaFromAt;

        /// <summary>Rời đài: về lại chỗ đứng trước khi lên đài (không nhớ thì về điểm tới của thành). Đang trong trận thì không rời được</summary>
        public bool LeaveArena()
        {
            if (!InArena || Duel != null) return false;
            string map = arenaFromMap ?? World.HOME; var at = arenaFromAt; arenaFromMap = null; arenaFromAt = null;
            Enter(map, at); Rev++; return true;
        }
        readonly Rng duelRng;

        /// <summary>Số trận tính thưởng còn lại hôm nay</summary>
        public double DuelLeft()
        {
            var m = C.Mats; double day = Economy.DayOf(C.Epoch);
            return Math.Max(0, Arena.DAY_FIGHTS - (m[Arena.K_DAY] == day ? m[Arena.K_N] : 0));
        }

        /// <summary>Chọn phe Tống hoặc Liêu, một lần duy nhất</summary>
        public bool ChooseSide(string side)
        {
            if (!string.IsNullOrEmpty(C.Side) || (side != Points.SIDE_TONG && side != Points.SIDE_LIEU)) return false;
            C.Side = side; Log("Đã gia nhập phe " + Points.SideName(side) + ".", "good"); Rev++; return true;
        }

        /// <summary>Vì sao chưa thách đấu được; null là được</summary>
        public string DuelWhy()
        {
            var c = C;
            if (Duel != null) return "Đang trong trận.";
            if (Testing != null) return "Đang thử võ công.";
            if (Dead) return "Đang trọng thương.";
            if (c.Lvl < Arena.MIN_LVL) return "Cần cấp " + Js.Num(Arena.MIN_LVL) + ".";
            if (c.Fame < Arena.MIN_FAME) return "Cần " + Js.Num(Arena.MIN_FAME) + " danh vọng.";
            if (string.IsNullOrEmpty(c.Side)) return "Chưa chọn phe.";
            if (!InArena && World.HubOf(Map.Def.Id) != Map.Def.Id) return "Chỉ thách đấu được khi đang ở trong thành.";
            return null;
        }

        /// <summary>
        /// Thách đấu mức tier (0..2): lên đài, hai bên đầy máu, đồng hồ Arena.TIME giây. foeSect để thử: ép phái của đấu thủ (một
        /// trong Arena.SECTS, kể cả phái chưa làm lại bộ chiêu); bỏ trống thì gieo trong các phái đã làm lại bộ chiêu.
        /// </summary>
        public bool StartDuel(int tier, string foeSect = null)
        {
            if (tier < 0 || tier >= Arena.TIERS.Length || DuelWhy() != null) return false;
            if (foeSect != null && Array.IndexOf(Arena.SECTS, foeSect) < 0) return false;
            var t = Arena.TIERS[tier];
            // Lên đài: nhớ chỗ cũ rồi sang map lôi đài; đã ở trên đài (Đấu tiếp) thì chỉ dọn sàn. Người chơi đứng nửa tây, đấu thủ nửa đông
            if (!InArena) { arenaFromMap = Map.Def.Id; arenaFromAt = new Pt(Player.X, Player.Y); Enter(Arena.MAP); }
            else { Mobs = new List<Actor>(); Projs = new List<Projectile>(); Zones = new List<Zone>(); }
            ArenaScene = Math.Min(tier, Arena.SCENES.Length - 1);
            double mid = Arena.RIM + Arena.DECK / 2; var p = Player;
            var mine = PathFind.NearestFree(Map, new Pt(mid - Arena.START, mid + Arena.START)); if (mine != null) { p.X = p.Px = mine.X; p.Y = p.Py = mine.Y; }
            p.Path = new List<Pt>(); p.Dir = -Math.PI / 4;
            var sects = Arena.ReadySects();
            string sect = foeSect ?? sects[(int)Math.Min(sects.Count - 1, Math.Floor(duelRng.Next() * sects.Count))];
            var def = World.MOBS["dauthu_" + sect];
            var at = PathFind.NearestFree(Map, new Pt(mid + Arena.START, mid - Arena.START)); if (at == null) return false;
            Stop(); Refresh(); p.Hp = p.St.HpMax; p.Mp = p.St.MpMax;
            var m = MkMob(def, C.Lvl, at.X, at.Y, false);
            var who = ArenaText.FIGHTERS[sect]; var f = who[(int)Math.Min(who.Length - 1, Math.Floor(duelRng.Next() * who.Length))]; m.Name = f.Name;
            // Chỉ số: bản sao đúng mọi chỉ số của người chơi (tốc đánh, chí mạng, kháng, giảm hồi chiêu…); công, thủ, máu, chính xác,
            // né nhân hệ số mức. Mức Kỳ Phùng Địch Thủ (hệ số 1) là đúng một bản sao của người chơi, không độn máu, không bớt công
            var st = CloneStats(p.St); double atk = Math.Max(st.Patk, st.Matk) * t.K;
            st.Patk = atk; st.Matk = atk; st.Pdef *= t.K; st.Mdef *= t.K; st.HpMax = Js.Round(st.HpMax * t.K); st.AccR *= t.K; st.DodgeR *= t.K;
            st.MpMax = 0; st.Leech = 0; m.St = st;
            m.Hp = st.HpMax; m.Home = new Pt(p.X, p.Y);
            Duel = new DuelState { Tier = tier, MobId = m.Id, T = Arena.TIME, Wait = Arena.READY, Sect = sect, Name = f.Name, Nick = f.Nick };
            LastDuel = null;
            // Khiên người chơi bật từ trước trận tính theo sát thương ngoài đài, bỏ đi cho công bằng; đấu thủ bật sẵn chiêu tăng sức
            // trong lúc đếm ngược như người chơi vẫn làm
            p.Buffs.RemoveAll(b => Tr(b.Shield));
            Duel.Cds = new JsMap<double>();
            // Bậc bình sinh lực tốt nhất người chơi đang mang; không mang bình thì đấu thủ cũng không có
            var hpRow = C.Pots["hp"]; if (hpRow != null) for (int i = 0; i < hpRow.Count; i++) if (hpRow[i] > 0) Duel.FoePotT = i;
            foreach (var bs in FoeSkills(m)) if (bs.Kind == "buff") { FoeResolve(m, bs, m.X, m.Y); if (Tr(bs.Cd)) Duel.Cds[bs.Id] = bs.Cd * (1 - m.St.Cdr); }
            Log("Lên đài: " + m.Name + " (mức " + t.Name + "). Hạ đối thủ trong " + Js.Num(Arena.TIME) + " giây.", "quest");
            NdAdd(NangDong.LOI_DAI);
            Emit(new QuestEvent()); Rev++; return true;
        }

        /// <summary>Bỏ cuộc: tính là thua</summary>
        public bool ForfeitDuel() { if (Duel == null || Duel.Over != null) return false; Duel.Over = "quit"; return true; }

        void TickDuel(double dt)
        {
            var d = Duel; var mob = Mobs.Find(x => x.Id == d.MobId);
            if (d.Over == null && d.Wait > 0)
            {
                // Đếm ngược: đồng hồ trận chưa chạy, đấu thủ đứng yên (TickMob bỏ qua), đòn đánh vào đấu thủ không tính (ApplyDamage)
                d.Wait -= dt; if (mob == null) d.Over = "left"; else if (d.Wait <= 0) Aggro(mob, Player);
            }
            else if (d.Over == null)
            {
                d.T -= dt;
                if (mob == null) d.Over = "left";
                else if (d.T <= 0) d.Over = "time";
                // Đấu thủ không bỏ về chỗ sinh giữa trận
                else
                {
                    // Chỗ "nhà" của đấu thủ đi theo người chơi, để nó không bỏ về chỗ sinh khi bị kéo đi xa trên đài rộng
                    mob.Home = new Pt(Player.X, Player.Y);
                    if (mob.Returning == true || !Tr(mob.Target)) { mob.Returning = false; Aggro(mob, Player); }
                }
            }
            if (d.Over != null) EndDuel(mob);
        }

        /* ---------------- Bộ não của đấu thủ: đánh như người chơi ---------------- */

        /// <summary>Cấp chiêu của đấu thủ ở cấp nhân vật lvl: cao nhất mà cấp đó luyện được (như người chơi luyện đều tay)</summary>
        static double FoeSkillLv(SkillDef s, double lvl)
        {
            double max = Skills.MaxLv(s), k = 1; while (k < max && Skills.NeedLvl(s, k + 1) <= lvl) k++;
            return k;
        }

        /// <summary>Bộ chiêu của đấu thủ: chiêu chủ động của nhánh đầu của phái mà cấp của nó đã mở, lấy số liệu đúng cấp chiêu</summary>
        List<SkillDef> FoeSkills(Actor m)
        {
            var d = Duel; if (d.Kit != null) return d.Kit;
            var bs = Skills.BranchesOf(d.Sect); string branch = bs.Count > 0 ? bs[0].Id : null; var kit = new List<SkillDef>();
            foreach (var s in Skills.Of(d.Sect, branch))
            {
                // Cùng nhánh với người chơi: người chơi có chiêu nào thì đấu thủ có chiêu đó, kể cả chiêu chưa tới cấp mở (nhân vật thử
                // nhanh có đủ mọi chiêu), để hai bên đúng là bản sao của nhau
                bool mine = C.Sect == d.Sect && C.Branch == branch && C.Skills[s.Id] > 0;
                if (s.Kind == "passive" || s.Kind == "summon" || (s.Unlock > m.Lvl && !mine)) continue;
                // Vận tụ khí và trận bật tắt là cơ chế riêng của người chơi; đấu thủ Võ Tông chưa có bộ não tụ khí (làm ở đợt sau)
                if (s.Gather || s.Toggle) continue;
                // Tường kiếm chỉ đẩy và đánh quái (WallTry), chưa có bản đánh người chơi
                if (s.Wall.HasValue) continue;
                // Cùng nhánh với người chơi thì chiêu không thấp hơn cấp người chơi đã luyện, để hai bên thật sự ngang nhau
                double lv = FoeSkillLv(s, m.Lvl); if (C.Sect == d.Sect && C.Branch == branch) lv = Math.Max(lv, C.Skills[s.Id]);
                kit.Add(Skills.At(s, lv));
            }
            return d.Kit = kit;
        }

        /// <summary>
        /// Chọn chiêu như một người chơi xoay chiêu: bật khiên trước khi vào trận và khi khiên hết; chiêu có hồi chiêu dài (mạnh) dùng
        /// ngay khi hồi xong; không có gì thì đòn thường. Chiêu lướt chỉ dùng khi còn xa. Trả null khi chưa có chiêu nào dùng được.
        /// </summary>
        SkillDef FoePick(Actor m, double dist)
        {
            var d = Duel; var p = Player; SkillDef best = null, basic = null; double bestScore = -1;
            bool ranged = m.Def.Range > 3;
            // Người chơi đang bị khống chế (choáng, trói, chậm): lúc dồn chiêu lớn
            bool held = p.Buffs.Exists(b => !b.Good && (b.Stun == true || b.Root == true || Tr(b.Slow)));
            foreach (var s in FoeSkills(m))
            {
                if (!Tr(s.Cd)) { if (basic == null) basic = s; continue; }
                if (d.Cds[s.Id] > 0) continue;
                if (s.Kind == "buff") { if (!m.Buffs.Exists(b => b.Id == s.Id)) return s; continue; }
                if (s.Kind == "heal") { if (m.Hp < m.St.HpMax * 0.6) return s; continue; }
                // Lướt: phái cận chiến lao vào ngay khi người chơi giãn ra; phái đánh xa chỉ lướt khi người chơi ở ngoài tầm mọi chiêu
                if (s.Kind == "dash") { if (dist > (ranged ? m.Def.Range + 4 : Arena.RUSH_FROM)) return s; continue; }
                if (s.Kind == "nova" && dist > s.Radius + 0.5) continue;
                // Điểm chọn chiêu, như một người xoay chiêu có tính toán: phủ hiệu ứng xấu trước, khống chế rồi mới dồn chiêu lớn
                double score = s.Cd; var db = s.Debuff;
                if (db != null && !p.Buffs.Exists(b => b.Id == s.Id))
                {
                    bool ctrl = db.Stun == true || db.Root == true || Tr(db.Slow);
                    score += ctrl ? (held ? 20 : 100) : 60;
                    // Phái đánh xa bị áp sát: ưu tiên chiêu khống chế để cắt đuôi rồi mới lùi
                    if (ctrl && ranged && dist < Arena.KITE_NEAR + 1) score += 50;
                }
                // Chiêu lớn (hồi từ 20 giây): để dành tới lúc người chơi đang bị khống chế
                if (s.Cd >= 20) score += held ? 80 : 0;
                if (score > bestScore) { bestScore = score; best = s; }
            }
            return best ?? basic;
        }

        /// <summary>
        /// Né chiêu: tìm hướng thoát khỏi vùng chiêu của người chơi đang phủ lên đấu thủ (vùng đứng yên, không phải kiếm bám theo hay
        /// tường), hoặc khỏi tầm chiêu quanh thân người chơi đang niệm. Có chỗ thoát thì đặt đường chạy và trả true.
        /// </summary>
        bool FoeDodge(Actor m)
        {
            var d = Duel; var p = Player; double need = 0, ux = 0, uy = 0;
            void consider(double cx, double cy, double r)
            {
                double dd = Dist(m.X, m.Y, cx, cy); if (dd >= r + 0.3) return;
                double go = r + 1 - dd; if (go <= need) return;
                need = go;
                if (dd > 0.05) { ux = (m.X - cx) / dd; uy = (m.Y - cy) / dd; } else { double a = Rng.Range(0, 2 * Math.PI); ux = JsMath.Cos(a); uy = JsMath.Sin(a); }
            }
            foreach (var z in Zones)
            {
                if (z.Owner != p.Id || z.Follow.HasValue || z.Chase.HasValue || z.Skill?.Wall.HasValue == true || z.T >= z.Dur) continue;
                consider(z.X, z.Y, z.R);
            }
            if (p.State == "cast" && pend != null && !pend.Fired && pend.Sd.Kind == "nova") consider(p.X, p.Y, pend.Sd.Radius);
            if (need <= 0) return false;
            d.DodgeCd = Arena.DODGE_CD;
            if (need > Arena.DODGE_MAX || !Rng.Chance(Arena.DODGE_P)) return false;
            // Thử hướng thẳng ra, rồi lệch hai bên, lấy hướng đầu tiên có chỗ trống và đường thông
            foreach (double turn in new[] { 0.0, 0.6, -0.6, 1.2, -1.2 })
            {
                double c = JsMath.Cos(turn), s = JsMath.Sin(turn), vx = ux * c - uy * s, vy = ux * s + uy * c;
                var to = PathFind.NearestFree(Map, new Pt(m.X + vx * (need + 0.4), m.Y + vy * (need + 0.4)));
                if (to == null || !ClearLine(m.X, m.Y, to.X, to.Y)) continue;
                m.Path = new List<Pt> { to }; d.Kiting = true; m.State = "move"; return true;
            }
            return false;
        }

        void FoeTick(Actor m, double dt)
        {
            var d = Duel; var p = Player; if (d.Wait > 0 || d.Over != null) return;
            if (d.Cds == null) d.Cds = new JsMap<double>();
            CdTick(d.Cds, CastHold(m), dt);
            d.KiteCd -= dt; d.FoePotCd -= dt;
            // Uống bình sinh lực như người chơi: cùng bậc bình người chơi mang, cùng số bình tối đa, cùng thời gian hồi bình
            if (d.FoePotT >= 0 && d.FoePots < Arena.POTS && d.FoePotCd <= 0 && m.Hp < m.St.HpMax * Arena.POT_AT)
            {
                var pd = Economy.POTS["hp"][d.FoePotT]; var a = Economy.PotAmount(pd, m.St.HpMax); double heal = Math.Min(m.St.HpMax - m.Hp, a.Now + a.Hot);
                m.Hp += heal; d.FoePots++; d.FoePotCd = pd.Cd; Emit(new HealEvent { X = m.X, Y = m.Y, V = Js.Round(heal) });
                Log(d.Name + " uống " + pd.Name + ".", "bad");
            }
            double dist = Dist(m.X, m.Y, p.X, p.Y);
            if (m.State == "cast")
            {
                var q = d.Pend;
                if (q != null && m.StateT >= m.CastDur * (q.Impact ?? 0.45)) { d.Pend = null; FoeResolve(m, q, d.PendX, d.PendY); }
                if (m.StateT < m.CastDur) return; m.State = "idle"; m.StateT = 0; d.Think = Arena.FOE_THINK;
            }
            // Đang lùi giữ tầm hoặc đang chạy né: đi cho hết đoạn (kể cả lúc đang ngập ngừng giữa hai chiêu)
            d.DodgeCd -= dt; if (d.Think > 0) d.Think -= dt;
            if (m.Path.Count > 0 && d.Kiting) { Follow(m, dt); if (m.Path.Count == 0) d.Kiting = false; else return; }
            // Né chiêu trước khi nghĩ tới chuyện đánh
            if (d.DodgeCd <= 0 && FoeDodge(m)) return;
            // Ngập ngừng một nhịp giữa hai chiêu như người bấm tay, không nối chiêu khít từng nhịp như máy
            if (d.Think > 0) return;
            var sk = FoePick(m, dist); if (sk == null) return;
            bool ranged = m.Def.Range > 3;
            // Phái đánh xa ngại bị áp sát: người chơi vào gần thì lùi giữ tầm; vừa khống chế được người chơi thì càng phải lùi ngay.
            // Chiêu khống chế đang sẵn mà người chơi chưa dính thì tung trước rồi mới lùi (FoePick đã cộng điểm cho nó).
            bool peel = sk.Debuff != null && (sk.Debuff.Stun == true || sk.Debuff.Root == true || Tr(sk.Debuff.Slow)) && !p.Buffs.Exists(b => b.Id == sk.Id);
            if (ranged && dist < Arena.KITE_NEAR && d.KiteCd <= 0 && !peel)
            {
                // Bị áp sát: lùi ra xa theo hướng ngược người chơi, lệch một góc ngẫu nhiên, tới ô trống gần đó
                double a = JsMath.Atan2(m.Y - p.Y, m.X - p.X) + Rng.Range(-0.7, 0.7);
                var to = PathFind.NearestFree(Map, new Pt(m.X + JsMath.Cos(a) * Arena.KITE_STEP, m.Y + JsMath.Sin(a) * Arena.KITE_STEP));
                d.KiteCd = Arena.KITE_CD;
                if (to != null && ClearLine(m.X, m.Y, to.X, to.Y)) { m.Path = new List<Pt> { to }; d.Kiting = true; m.State = "move"; return; }
            }
            // Chiêu quanh thân có sát thương (nova) phải áp sát tới trong bán kính mới tung
            bool nova = sk.Kind == "nova"; bool self = Skills.SelfCast(sk) && !nova; double reach = self ? 1e9 : nova ? sk.Radius * 0.8 : sk.Range + p.R * 0.6;
            if (!self && (dist > reach || !ClearLine(m.X, m.Y, p.X, p.Y, 0.05))) { Chase(m, p.X, p.Y, Math.Max(1, (nova ? sk.Radius * 0.8 : sk.Range) * 0.85), dt); return; }
            // Ra đòn: đặt hồi chiêu, vào trạng thái niệm; chiêu phát ở mốc Impact (hoặc 45% thời gian ra đòn) như người chơi
            if (m.State == "move") { m.State = "idle"; }
            m.Path = new List<Pt>(); m.Dir = JsMath.Atan2(p.Y - m.Y, p.X - m.X);
            // Tốc đánh và giảm hồi chiêu tính như người chơi (chỉ số của đấu thủ chép từ người chơi)
            if (Tr(sk.Cd)) d.Cds[sk.Id] = sk.Cd * (1 - m.St.Cdr);
            m.State = "cast"; m.StateT = 0; m.CastDur = CastDur(m, sk); m.Tele = 0; m.CastId = sk.Id;
            d.Pend = sk; d.PendX = p.X; d.PendY = p.Y;
            if (Tr(sk.Cd)) Log(m.Name + " tung " + sk.Name + ".", "bad");
        }

        /// <summary>
        /// Phát chiêu của đấu thủ: bản đối xứng của Resolve (chiêu của người chơi), mục tiêu là người chơi, đạn và vùng mang
        /// Friendly = false nên TickProj, TickZones tự xét trúng người chơi và Hit tự áp hiệu ứng xấu của chiêu. (tx, ty) là chỗ người
        /// chơi đứng lúc bắt đầu niệm với chiêu vùng (né được bằng cách rời chỗ), còn đạn nhắm chỗ người chơi lúc phát. pk: bot giang hồ đánh
        /// người chơi (Game.GiangHo.PkAi.cs) thì chiêu lướt tới không quá tầm chiêu, xung kích đã lao trong lúc ra đòn, lướt chỉ có hiệu ứng
        /// xấu vẫn dính, đầu sói bay theo sau, đòn đẩy lùi, kéo về tác động lên người chơi (FoeShove); đấu thủ lôi đài giữ như cũ
        /// </summary>
        /// <remarks>
        /// tgt: người bị nhắm thay cho người chơi (bot chiến trường nhắm đồng đội). Ở chiến trường đòn trúng mọi người phe người chơi trong
        /// vùng (người chơi, đồng đội), đẩy lùi chỉ tác động lên người chơi
        /// </remarks>
        void FoeResolve(Actor m, SkillDef sd, double tx, double ty, bool pk = false, Actor tgt = null)
        {
            // Chiêu kiểu cũ (phái chưa làm lại): hệ số theo tầng chiêu như Resolve
            var p = tgt ?? Player; double co = Skills.IsNew(sd) ? sd.Coef : Skills.SkillCoef(sd, FoeSkillLv(sd, m.Lvl));
            // Đòn nhiều nhịp của Võ Tông: đấu thủ dồn cả chuỗi nhịp vào một đòn, và chưa theo luật tụ khí, chuỗi liên chiêu (làm ở đợt sau)
            if (sd.Beats != null) { double k = 0; foreach (var b in sd.Beats) k += b.K; co *= k; }
            void fx(double x, double y, double r) => Emit(new FxEvent { Fx = sd.Fx, X = x, Y = y, Dir = m.Dir, R = r, Color = sd.Color });
            bool near(double x, double y, double r) => p.Hp > 0 && JsMath.Hypot(p.X - x, p.Y - y) < r + p.R;
            // Đánh người trong vùng: ngoài chiến trường chỉ người bị nhắm; ở chiến trường mọi người phe người chơi trong vùng
            void strike(double x, double y, double r, double k)
            {
                // Boss thế giới: đòn vùng trúng mọi người phe đánh boss trong vùng (Sim/Game.WorldBoss.cs)
                if (Wb != null && IsWb(m)) { WbStrike(m, sd, x, y, r, k); return; }
                // Boss sư môn: trúng người chơi, đồng đội, thú gọi ra trong vùng (Sim/Game.BossSuMon.cs)
                if (Bsm != null && IsBsm(m)) { BsmStrike(m, sd, x, y, r, k, pk); return; }
                if (Bf == null) { if (near(x, y, r)) { Hit(m, p, k, sd); if (pk) FoeShove(m, sd); } return; }
                var pl = Player; if (pl.Hp > 0 && JsMath.Hypot(pl.X - x, pl.Y - y) < r + pl.R) { Hit(m, pl, k, sd); if (pk) FoeShove(m, sd); }
                foreach (var o in Allies.ToArray()) if (o.Hp > 0 && JsMath.Hypot(o.X - x, o.Y - y) < r + o.R) Hit(m, o, k, sd);
            }
            Zone zone(double x, double y, double r, double delay, double dur, double every) =>
                new Zone { Id = nid++, X = x, Y = y, R = r, T = -delay, Dur = dur, Every = every, Next = delay > 0 ? 0 : 0.1, Owner = m.Id, Skill = sd, Coef = co, Fx = sd.Fx, Color = sd.Color, Friendly = false };
            switch (sd.Kind)
            {
                case "strike":
                    fx(m.X, m.Y, sd.Radius + 0.9);
                    // Đòn đơn của bot chiến trường chỉ trúng người bị nhắm
                    if ((Bf != null || (Wb != null && IsWb(m)) || IsBsm(m)) && sd.Single) { if (near(m.X, m.Y, sd.Range + 0.4)) Hit(m, p, co, sd); }
                    else strike(m.X, m.Y, sd.Single ? sd.Range + 0.4 : sd.Radius + 0.7, co);
                    break;
                case "nova":
                    fx(m.X, m.Y, sd.Radius);
                    if (Tr(sd.Ticks)) Zones.Add(zone(m.X, m.Y, sd.Radius, 0, sd.Ticks.Value * sd.Every.Value, sd.Every.Value));
                    else strike(m.X, m.Y, sd.Radius, co);
                    break;
                case "bolt":
                    {
                        double n = sd.Count ?? 1, b = JsMath.Atan2(p.Y - m.Y, p.X - m.X); m.Dir = b;
                        double fly = sd.Fly.HasValue ? sd.Range * sd.Fly.Value : sd.Range + 1.2;
                        for (int i = 0; i < n; i++)
                        {
                            double a = b + (n > 1 ? (i / (n - 1) - 0.5) * (sd.Spread ?? 0) : 0), v = 13;
                            Projs.Add(new Projectile { Id = nid++, X = m.X, Y = m.Y, Vx = JsMath.Cos(a) * v, Vy = JsMath.Sin(a) * v, Left = fly, Owner = m.Id, Skill = sd, Coef = co, Pierce = sd.Pierce == true, Hit = new List<double>(), Fx = sd.Fx, Color = sd.Color, Friendly = false, R = Math.Max(0.35, sd.Radius) * Skills.PROJ_HIT_K, Delay = (sd.Gap ?? 0) * i });
                        }
                        if (sd.Finish.HasValue)
                            Projs.Add(new Projectile { Id = nid++, X = m.X, Y = m.Y, Vx = JsMath.Cos(b) * 13, Vy = JsMath.Sin(b) * 13, Left = fly, Owner = m.Id, Skill = sd, Coef = co * sd.Finish.Value, Pierce = true, Hit = new List<double>(), Fx = sd.Fx, Color = sd.Color, Friendly = false, R = sd.Radius * 2 * Skills.PROJ_HIT_K, Delay = (sd.Gap ?? 0) * n });
                        break;
                    }
                case "blast":
                    fx(tx, ty, sd.Radius);
                    if (sd.Swords.HasValue)
                    {
                        // Triệu hồi kiếm: từng thanh bám theo người chơi (Follow), tới nơi lần lượt rồi đâm Ticks lần
                        int n = (int)sd.Swords.Value; double ev = sd.Every ?? 0.3;
                        for (int i = 0; i < n; i++) { var z = zone(p.X, p.Y, sd.Radius, Skills.SWORD_DELAY + i * Skills.SWORD_GAP, (sd.Ticks ?? 3) * ev, ev); z.Follow = p.Id; z.Next = 0.1; Zones.Add(z); }
                    }
                    else if (Tr(sd.Ticks)) Zones.Add(zone(tx, ty, sd.Radius, 0, sd.Ticks.Value * sd.Every.Value, sd.Every.Value));
                    else if (sd.Rays.HasValue)
                    {
                        // Nổ ở tâm rồi tỏa kiếm ra mọi hướng; đã ăn vụ nổ thì luồng kiếm đi qua không đánh lại
                        var hit = new List<double>(); if (near(tx, ty, sd.Radius)) { hit.Add(p.Id); Hit(m, p, co, sd); }
                        int n = (int)sd.Rays.Value;
                        for (int i = 0; i < n; i++)
                        {
                            double a = m.Dir + i * 2 * Math.PI / n;
                            Projs.Add(new Projectile { Id = nid++, X = tx, Y = ty, Vx = JsMath.Cos(a) * Skills.RAY_V, Vy = JsMath.Sin(a) * Skills.RAY_V, Left = sd.RayLen ?? 7, Owner = m.Id, Skill = sd, Coef = co, Pierce = true, Hit = new List<double>(hit), Fx = sd.Fx, Color = sd.Color, Friendly = false, R = Skills.RAY_R });
                        }
                    }
                    else strike(tx, ty, sd.Radius, co);
                    break;
                case "dash":
                    {
                        // Lướt tới cách người chơi 1 ô (bot PK: không quá tầm chiêu; xung kích thì đã lao tới trong lúc ra đòn)
                        if (!(pk && sd.Rush))
                        {
                            double dx = p.X - m.X, dy = p.Y - m.Y, l = JsMath.Hypot(dx, dy), go = l > 1 ? l - 1 : 0;
                            if (pk) go = Math.Min(go, sd.Range);
                            double k = l > 1e-6 ? go / l : 0, nx = m.X + dx * k, ny = m.Y + dy * k;
                            if (!Blocked(nx, ny)) { m.X = nx; m.Y = ny; }
                        }
                        if (pk && Tr(sd.Shot))
                        {
                            // Đầu sói của Bôn Lang Thương: đạn bay thẳng phía trước từ chỗ tới
                            double a = m.Dir;
                            Projs.Add(new Projectile { Id = nid++, X = m.X, Y = m.Y, Vx = JsMath.Cos(a) * Skills.SHOT_V, Vy = JsMath.Sin(a) * Skills.SHOT_V, Left = sd.Shot.Value, Owner = m.Id, Skill = sd, Coef = co, Pierce = true, Hit = new List<double>(), Fx = sd.Fx, Color = sd.Color, Friendly = false, R = sd.Radius * Skills.PROJ_HIT_K });
                            break;
                        }
                        fx(p.X, p.Y, sd.Radius);
                        if ((co > 0 || (pk && sd.Debuff != null)) && near(m.X, m.Y, sd.Radius + 1)) { Hit(m, p, co, sd); if (pk && p == Player) FoeShove(m, sd); }
                        break;
                    }
                case "buff":
                    {
                        fx(m.X, m.Y, 1); var b = sd.Buff; if (b == null) break; var nb = b.Clone();
                        nb.Id = sd.Id; nb.Name = sd.Name; nb.T = b.Dur; nb.Color = sd.Color;
                        // Khiên trên đài nhỏ theo cùng hệ số với sát thương đối kháng, không thì nó chặn gấp nhiều lần
                        nb.Shield = Tr(b.Shield) ? b.Shield.Value * Atk(m, DmgOf(sd)) * Arena.PVP_DMG : (double?)null; BuffAttr(nb, sd, m);
                        AddBuff(m, nb);
                        break;
                    }
                case "heal":
                    {
                        fx(m.X, m.Y, sd.Radius); double h = Js.Round(Atk(m, DmgOf(sd)) * (sd.Heal ?? 0) + m.St.HpMax * 0.08);
                        m.Hp = Math.Min(m.St.HpMax, m.Hp + h); Emit(new HealEvent { X = m.X, Y = m.Y, V = h });
                        if (near(m.X, m.Y, sd.Radius)) Hit(m, p, co, sd);
                        break;
                    }
            }
        }

        void EndDuel(Actor mob)
        {
            var d = Duel; var c = C; var p = Player; var t = Arena.TIERS[d.Tier]; bool win = d.Over == "win"; Duel = null;
            if (mob != null) Mobs.Remove(mob);
            Projs = new List<Projectile>(); Zones = new List<Zone>();
            p.Buffs.RemoveAll(b => !b.Good); if (!Dead) { p.Hp = p.St.HpMax; p.Mp = p.St.MpMax; }
            // Bộ đếm ngày
            var m = c.Mats; double day = Economy.DayOf(c.Epoch); if (m[Arena.K_DAY] != day) { m[Arena.K_DAY] = day; m[Arena.K_N] = 0; }
            bool counted = m[Arena.K_N] < Arena.DAY_FIGHTS;
            var lines = ArenaText.RESULT[d.Over == "left" ? "quit" : d.Over];
            var r = new DuelResult { Win = win, Why = d.Over, Name = d.Name, Nick = d.Nick, Sect = d.Sect, Tier = d.Tier, Counted = counted, Line = (int)Math.Min(lines.Length - 1, Math.Floor(duelRng.Next() * lines.Length)) };
            int rank0 = Points.TierAt(Points.RANK_MARKS, c.Merit);
            if (counted)
            {
                m[Arena.K_N] = m[Arena.K_N] + 1; r.Merit = win ? t.Merit : Arena.LOSE_MERIT; GainMerit(r.Merit);
                if (m[Arena.K_N] >= Arena.DAY_FIGHTS) { r.DayDone = true; r.Fame += Arena.DAY_FAME; GainFame(Arena.DAY_FAME); }
            }
            // Thua trận tính thưởng thì mất danh vọng, không xuống dưới 0, chiêu đã học không mất. Hết lượt tính thưởng thì các trận
            // sau là đánh cho vui: không được, không mất gì (chủ dự án chốt 20/12/2026)
            if (!win && counted) { double lost = Math.Min(c.Fame, Arena.LOSE_FAME); c.Fame -= lost; r.Fame -= lost; }
            int rank1 = Points.TierAt(Points.RANK_MARKS, c.Merit); if (rank1 > rank0) r.Rank = Points.RANKS[rank1];
            LastDuel = r;
            string why = d.Over == "time" ? "hết giờ" : d.Over == "quit" ? "bỏ cuộc" : d.Over == "left" ? "rời đài" : "bị hạ";
            Log(win ? "Thắng " + d.Name + ": được " + Js.Num(r.Merit) + " công trạng." + (counted ? "" : " Hôm nay đã hết trận tính thưởng.")
                    : "Thua " + d.Name + " (" + why + "): " + (counted ? "được " + Js.Num(r.Merit) + " công trạng, mất " + Js.Num(-r.Fame > 0 ? -r.Fame : 0) + " danh vọng." : "trận đánh cho vui, không mất gì."), win ? "good" : "bad");
            if (r.Rank != null) Log("Thăng quân hàm " + r.Rank + ".", "good");
            Emit(new QuestEvent()); Rev++;
        }
    }
}
