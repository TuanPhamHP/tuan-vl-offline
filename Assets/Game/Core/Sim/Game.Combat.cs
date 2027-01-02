// Port của src/sim/game.ts, phần giữa: võ công, đòn đánh, sát thương, hạ quái và thưởng, nhặt đồ, quái, cổ trùng, đạn, vùng.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /* ---------------- Võ công ---------------- */
        public double SkillLv(string id) => C.Skills[id] + TranBonus(id);
        /// <summary>
        /// 'ok' | 'cd' | 'mp' | 'lock' | 'qi' (thiếu ô tụ khí) | 'sk' (thiếu sát khí) | 'skban' (chỗ cấm chiêu trấn phái) | 'chain' (chưa tới tầng, cửa sổ nối chiêu chưa mở hoặc đã hết) |
        /// 'horse' | 'warhorse' | 'foot' | 'ride' (luật chiêu theo ngựa, Game.HorseRule: server từ chối, không tự lên, xuống ngựa)
        /// </summary>
        public string CanCast(string id)
        {
            // Kỹ năng huyệt Kinh mạch: điều kiện riêng (Game.KinhMach.Skill.cs)
            int kn = KinhMach.SkillNodeOf(id); if (kn > 0) return KmSkillLv(kn) < 1 ? "lock" : KmSkillWhy(kn) == null ? "ok" : KmSkillCd(kn) > 0 ? "cd" : "lock";
            var s0 = Skills.SKILL[id]; double lv = SkillLv(id); if (!Tr(lv) || !Skills.InUse(s0, C.Sect, C.Branch)) return "lock";
            var sd = Skills.At(s0, lv); if (sd.Kind == "passive") return "lock";
            // Đang trong vùng bám người của chiêu giữ tay (SkillDef.Hold, Bích Nguyệt bão kích): không tung chiêu nào khác tới khi vùng hết
            if (Holding) return "busy";
            // Bị phong chiêu (Buff.Silence): chỉ đánh thường được
            if (id != BasicId && !sd.BasicSub && Player.Buffs.Count > 0 && Player.Buffs.Exists(b => b.Silence == true)) return "silence";
            // Đang múa (vũ đạo Thúy Yên, chủ dự án: chiêu múa phải múa suốt thời gian chiêu): đi được nhưng không đánh thường, không ra chiêu
            // khác; điệu khác (múa điệu mới thì điệu cũ dừng) và chiêu ngưng điệu (Đoạn Vân Quyết) vẫn tung được
            if (!sd.Dance && !sd.DanceBuff && Dancing != null) return "busy";
            var hr = HorseRule(sd); if (hr != null) return hr;
            // Không cầm vũ khí hợp phái thì không thi triển được chiêu, chỉ đánh thường (chủ dự án 24/12/2026); Thử võ công thì bỏ qua
            if (Testing == null && id != BasicId && !Chars.Armed(C)) return "weapon";
            // Bước hai của chiêu tàng hình (Tàn Ảnh Thích khi đang tàng hình) không xét hồi chiêu: hồi chiêu đã tính từ lần tàng hình (StealthSecond)
            if (Tr(Cds[id]) && !StealthSecond(Player, sd)) return "cd";
            // Nổ cương thi (Thi Bộc Đại Pháp): chưa có thú gọi ra còn sống thì không tung
            if (sd.NeedPet && !Pets.Exists(x => x.Hp > 0)) return "pet";
            // Ô tụ khí cần theo số liệu đã chỉnh (dòng chỉnh chiêu của đồ bớt tụ khí tiêu hao: Vô Ảnh Cước bộ Chu Tước Vô Ngã, Game.GearMods.cs)
            if (!ChainOpen(sd)) return "chain"; if (Tr(sd.Qi) && Qi < (jueMods.ContainsKey(id) ? SkillAt(id).Qi ?? 0 : sd.Qi)) return "qi";
            // Chiêu trấn phái (SkillDef.Sk, Game.SatKhi.cs): chiến trường, lôi đài cấm; thiếu sát khí thì không tung. Thử võ công không tốn
            if (Tr(sd.Sk) && Testing == null) { if (SkBan) return "skban"; if (Sk < sd.Sk) return "sk"; }
            // Thử võ công không tốn nội lực, kể cả chiêu tốn hơn cả thanh nội lực (nội lực JX2, chủ dự án 23/12/2026)
            if (Testing == null && Player.Mp < MpCost(sd)) return "mp";
            // Tốn sinh lực (SkillDef.HpCost): còn chưa tới chừng đó thì không tung được
            if (Testing == null && Tr(sd.HpCost) && Player.Hp <= Player.St.HpMax * sd.HpCost.Value) return "hp";
            return "ok";
        }
        /// <summary>Nội lực một lần tung chiêu: giảm theo dòng Giảm tiêu hao nội lực của đồ và Buff cùng tên, tối đa giảm 60%</summary>
        // Giảm tiêu hao kẹp 60%; âm là tốn thêm (Huyễn Thần quyết cấp 4 +20%), tối đa gấp đôi
        double MpCost(SkillDef sd) => ((sd.Gather ? GatherMp() : sd.Mp) + (sd.MpP ?? 0) * Player.St.MpMax) * (1 - Math.Max(-1, Math.Min(0.6, Player.St.ManaCost + Mod(Player, ModK.ManaCost))));
        /// <summary>
        /// Tầm tung khi có mục tiêu: chiêu quanh thân (nova) chỉ trúng trong bán kính của nó, nên lệnh đánh phải đi vào trong bán kính đó
        /// (trước dùng tầm 7 ô, tung từ xa rồi đánh vào khoảng không)
        /// </summary>
        static double CastRange(SkillDef sd) => sd.Kind == "nova" ? Math.Min(sd.Range, Math.Max(1, sd.Radius)) : sd.Range;
        /** Thử tung chiêu ngay. 'far' nghĩa là phải lại gần hơn. */
        /// <summary>'ok' | 'cd' | 'mp' | 'lock' | 'far' | 'busy' | 'weapon' (không cầm vũ khí hợp phái)</summary>
        public string Cast(string id, Actor t = null)
        {
            var p = Player; if (p.State == "cast" || p.State == "leap" || p.State == "dead" || Channel != null) return "busy";
            // Đang tấu cầm khúc: chỉ Đoạn Thủy tung được (luật JX2, Game.Song.cs)
            if (Playing != null && id != Skills.SONG_CUT) return "busy";
            var r = CanCast(id); if (r != "ok") return r; var sd = SkillAt(id);
            // Chiêu hai bước (SkillDef.Stealth, Tàn Ảnh Quyết): lần đầu tàng hình, vô địch mấy giây đầu, không tốn nội lực; trả "hide" để lệnh
            // đánh giữ chiêu này cho lần bấm sau (đang tàng hình thì ra đòn như thường, Begin bỏ tàng hình theo AtkDel). Hồi chiêu tính từ lần tàng
            // hình như JX2 (chiêu 156 có skill_cast_interval 25 giây, đòn Tàn Ảnh Thích 330 không có; chủ dự án 26/12/2026): trước đó lần đầu
            // không vào hồi chiêu nên ra đòn chiêu khác để hiện ra rồi tàng hình lại ngay được, vô địch 10 giây mỗi 12 giây
            if (Tr(sd.Stealth) && !p.Buffs.Exists(b => b.Id == id + ":an"))
            {
                if (Tr(sd.Cd)) Cds[id] = sd.Cd * (1 - p.St.Cdr);
                AddBuff(p, new Buff { Id = id + ":an", Name = "Tàng hình", T = sd.Stealth, Dur = sd.Stealth.Value, Good = true, Stealth = true, AtkDel = true, Color = sd.Color });
                if (Tr(sd.StealthInv)) AddBuff(p, new Buff { Id = id + ":vodich", Name = "Vô địch", T = sd.StealthInv, Dur = sd.StealthInv.Value, Good = true, Inv = true, AtkDel = true, Color = sd.Color });
                foreach (var m in Mobs) if (m.Target == p.Id) m.Target = 0;
                Emit(new CastEvent { Skill = id, X = p.X, Y = p.Y }); return "hide";
            }
            bool needT = !Skills.SelfCast(sd);
            if (needT && t == null) return "far";
            if (t == null && sd.Kind == "bolt")
            {
                // Chiêu bắn tự tung (Kỳ Môn Thuẫn) không kèm mục tiêu: nhắm mục tiêu đang đánh, không thì kẻ địch gần nhất nhìn thấy
                // trong tầm, không có ai thì bắn theo hướng đang quay mặt
                var o = Order != null ? MobAlive(Order.Target) : null; double bd = sd.Range; Actor aim = null;
                if (o != null && Dist(p.X, p.Y, o.X, o.Y) - o.R * 0.6 <= bd && ClearLine(p.X, p.Y, o.X, o.Y, 0.05)) aim = o;
                else foreach (var m in Mobs)
                    {
                        if (m.Hp <= 0) continue; double d = Dist(p.X, p.Y, m.X, m.Y) - m.R * 0.6;
                        if (d < bd && ClearLine(p.X, p.Y, m.X, m.Y, 0.05)) { bd = d; aim = m; }
                    }
                if (aim != null) p.Dir = JsMath.Atan2(aim.Y - p.Y, aim.X - p.X);
                Begin(id, sd, 0, p.X + JsMath.Cos(p.Dir) * sd.Range, p.Y + JsMath.Sin(p.Dir) * sd.Range); return "ok";
            }
            if (t != null && sd.Kind != "buff" && sd.Kind != "heal" && sd.Kind != "summon" && !sd.Trap)
            {
                double d = Dist(p.X, p.Y, t.X, t.Y) - t.R * 0.6; if (d > CastRange(sd) || !ClearLine(p.X, p.Y, t.X, t.Y, 0.05)) return "far";
                p.Dir = JsMath.Atan2(t.Y - p.Y, t.X - p.X);
            }
            // Bẫy nhắm vào mục tiêu: chỉ đặt khi mục tiêu đã trong tầm đặt quanh người (lệnh đánh tự đuổi tới), bẫy nằm dưới mục tiêu
            if (t != null && sd.Trap)
            {
                if (Dist(p.X, p.Y, t.X, t.Y) - t.R * 0.6 > Skills.TrapReach(sd)) return "far";
                p.Dir = JsMath.Atan2(t.Y - p.Y, t.X - p.X);
            }
            Begin(id, sd, t?.Id ?? 0, t?.X ?? p.X, t?.Y ?? p.Y);
            if (t != null && sd.Trap) pend.Aim = true;
            return "ok";
        }
        /// <summary>Bắt đầu ra đòn: trừ nội lực, đặt hồi chiêu, vào trạng thái ra đòn (phần chung của Cast và CastAt)</summary>
        void Begin(string id, SkillDef sd, double target, double x, double y)
        {
            var p = Player;
            // Đang tấu cầm khúc mà ra đòn khác: khúc dừng trước (Game.Song.cs)
            if (Playing != null) StopSong();
            // Bước hai của chiêu tàng hình giữ hồi chiêu đang chạy từ lần tàng hình
            p.Mp = Math.Max(0, p.Mp - MpCost(sd)); if (Tr(sd.Cd) && !StealthSecond(p, sd)) Cds[id] = sd.Cd * (1 - p.St.Cdr);
            if (Testing == null && Tr(sd.HpCost)) p.Hp = Math.Max(1, p.Hp - p.St.HpMax * sd.HpCost.Value);
            // Trận kỳ: tung Phụ Kỳ Lệnh là đeo cờ; lập trận nào thì cờ đổi theo hệ trận đó
            if (flagDef != null) { if (id == flagDef.Id) flagOn = true; else if (flagDef.Flags.Has(id)) flagSkill = id; }
            // Tăng sức tan khi ra đòn (Buff.AtkDel, kể cả đòn thường) hay khi tung chiêu khác (Buff.CastDel, không tính đòn thường)
            if (p.Buffs.Count > 0)
            {
                bool basic = sd.BasicSub || id == BasicId;
                if (p.Buffs.Exists(b => b.Id != id && (b.AtkDel == true || (b.CastDel == true && !basic)))) { p.Buffs = p.Buffs.FindAll(b => b.Id == id || !(b.AtkDel == true || (b.CastDel == true && !basic))); Rev++; }
                // Giải trừ mọi hiệu ứng xấu lúc tung (SkillDef.Cleanse: Hỗn Độn Đấu Phách)
                if (sd.Cleanse && p.Buffs.Exists(b => !b.Good)) { p.Buffs = p.Buffs.FindAll(b => b.Good); Rev++; }
            }
            // Vận tụ khí theo nhịp của cấp chiêu, không theo tốc đánh
            p.State = "cast"; p.StateT = 0; p.CastDur = CastDur(p, sd); p.Path = new List<Pt>();
            if (!sd.Gather) Gathering = false;
            if (Tr(sd.Qi)) SpendQi(sd.Qi.Value);
            // Chiêu trấn phái: trừ sát khí, cộng điểm luyện cấp 6–10 (Game.SatKhi.cs)
            if (Tr(sd.Sk)) SkSpend(id, sd);
            // Cửa sổ nối chiêu tính từ lúc dứt động tác (CHAIN_WIN)
            ChainStart(sd, p.CastDur);
            pend = new Pending { Sd = Skills.SKILL[id], Beats = sd.Beats, Target = target, X = x, Y = y, Fired = false };
            // Mũi chệch hướng (SkillDef.Wobble: Liên Xạ Thuật): 1 tới 3 mũi trong lần tung lệch ngẫu nhiên trong ± Wobble độ, mũi khác bay thẳng
            // Quạt mũi (SkillDef.Fan, FanN: Liên Xạ Thuật 9 hướng như JX2): mỗi nhịp một mũi vào một hướng của quạt, thứ tự ngẫu nhiên, gieo bằng
            // cùng RNG riêng của mũi chệch
            if (Tr(sd.Fan) && sd.FanN > 1 && sd.Beats != null && sd.Beats.Length > 0)
            {
                int nb = sd.Beats.Length, fn = sd.FanN; var slot = new int[fn]; for (int j = 0; j < fn; j++) slot[j] = j;
                for (int j = fn - 1; j > 0; j--) { int r = (int)wobRng.Int(0, j); int t0 = slot[j]; slot[j] = slot[r]; slot[r] = t0; }
                pend.Dev = new double[nb];
                for (int j = 0; j < nb; j++) pend.Dev[j] = (slot[j % fn] / (double)(fn - 1) - 0.5) * sd.Fan.Value * Math.PI / 180;
            }
            else if (Tr(sd.Wobble) && sd.Beats != null && sd.Beats.Length > 0)
            {
                int nb = sd.Beats.Length, k = Math.Min(nb, (int)wobRng.Int(1, 3)); pend.Dev = new double[nb];
                for (int j = 0; j < k; j++)
                {
                    int at = (int)wobRng.Int(0, nb - 1); while (pend.Dev[at] != 0) at = (at + 1) % nb;
                    // lệch ít nhất 3 độ cho thấy được, tối đa Wobble độ, sang trái hay phải
                    double deg = wobRng.Range(Math.Min(3, sd.Wobble.Value), sd.Wobble.Value) * (wobRng.Chance(0.5) ? 1 : -1); pend.Dev[at] = deg * Math.PI / 180;
                }
            }
            // Tỉ lệ gây hiệu ứng nhân thêm Linh Thức của người tung (ProcP)
            if (Tr(sd.Debuff?.Chance)) pend.Proc = procRng.Chance(ProcP(p, sd.Debuff.Chance.Value));
            pend.ProcBase = pend.Proc;
            // Lên tầng chiêu (chiêu 1, chiêu 2 của JX2): xác suất theo cấp chiêu (SkillUp.P) cộng May Mắn; gieo tầng 3 trước rồi tầng 2,
            // xác suất 0 thì không gieo. Chiêu gieo tầng từng kích (Skills.UpPerHit) không gieo ở đây mà gieo ở mỗi nhịp (KichUp)
            if (sd.Ups != null && sd.Ups.Length > 0 && !Skills.UpPerHit(sd))
            {
                double ulv = SkillLv(id), c3 = sd.Ups.Length > 1 ? sd.Ups[1].At(ulv) + p.St.Tier3 : 0, c2 = sd.Ups[0].At(ulv) + p.St.Tier2;
                if (c3 > 0 && procRng.Chance(c3)) pend.Up = sd.Ups[1];
                else if (c2 > 0 && procRng.Chance(c2)) pend.Up = sd.Ups[0];
                if (pend.Up != null)
                {
                    var udb = UpDebuff(sd.Debuff, pend.Up.Debuff); pend.Proc = !Tr(udb?.Chance) || procRng.Chance(ProcP(p, udb.Chance.Value));
                    Emit(new SkillUpEvent { X = p.X, Y = p.Y, Id = p.Id, Skill = id, Name = pend.Up.Name });
                }
            }
            if (jueProcs.Count > 0) JueCast(id);
            if (sd.Rush)
            {
                // Xung kích: lao ngay từ đầu đòn, tới mốc Impact thì hết quãng. Có mục tiêu thì dừng cách nó 1 ô; nhắm hướng (CastAt)
                // thì lao hết tầm theo hướng đó
                double dx = x - p.X, dy = y - p.Y, d = JsMath.Hypot(dx, dy);
                if (!(d > 1e-6)) { dx = JsMath.Cos(p.Dir); dy = JsMath.Sin(p.Dir); d = 1; }
                double go = target != 0 ? Math.Min(sd.Range, Math.Max(0, d - 1)) : sd.Range;
                pend.Rx = dx / d; pend.Ry = dy / d; pend.RushLeft = go; pend.RushV = go / Math.Max(0.05, p.CastDur * (sd.Impact ?? 0.45));
                p.Dir = JsMath.Atan2(dy, dx);
            }
            if (Tr(sd.Hop))
            {
                // Lùi người (Xảo Chiến Quyết): lùi ngược hướng đang quay mặt, tới mốc Impact thì hết quãng, mặt vẫn hướng cũ
                pend.Rx = -JsMath.Cos(p.Dir); pend.Ry = -JsMath.Sin(p.Dir); pend.RushLeft = sd.Hop.Value; pend.Hop = true;
                pend.RushV = sd.Hop.Value / Math.Max(0.05, p.CastDur * (sd.Impact ?? 0.45));
            }
            // Cầm khúc ngồi tấu: ngồi xuống SIT_IN giây, không theo tốc đánh, bỏ lệnh đánh và chiêu xếp hàng đang có (còn lệnh thì khúc
            // dừng ngay); tới mốc thì SongTick phát khúc (Game.Song.cs)
            if (sd.Sit) { p.CastDur = Skills.SIT_IN; Order = null; Queued = null; NpcGoal = null; trapGo = null; }
            Emit(new CastEvent { Skill = id, X = p.X, Y = p.Y });
        }
        /// <summary>
        /// Tung chiêu vào một điểm trên đất (người chơi giữ nút chiêu rồi kéo để nhắm, chủ dự án chốt 18/12/2026): điểm xa hơn tầm thì
        /// kéo về đúng tầm, nhân vật quay mặt về điểm đó. Chiêu quanh thân thì như Cast. Bỏ lệnh đánh đang có. Auto không dùng lệnh này.
        /// 'ok' | 'cd' | 'mp' | 'lock' | 'busy'
        /// </summary>
        public string CastAt(string id, double x, double y, bool aim = true)
        {
            var p = Player; if (p.State == "cast" || p.State == "leap" || p.State == "dead" || Channel != null) return "busy";
            var r = CanCast(id); if (r != "ok") return r;
            // Kỹ năng huyệt Kinh mạch nhắm điểm (Thiểm Hiển): dịch chuyển về điểm đó
            int kn = KinhMach.SkillNodeOf(id); if (kn > 0) return KmSkillUse(kn, x, y) ? "ok" : "busy";
            var sd = SkillAt(id);
            if (sd.Trap) return TrapAt(id, sd, x, y);
            if (Skills.SelfCast(sd)) return Cast(id);
            // Đòn đơn (Phá Phong Thương, chủ dự án 23/12/2026): tự nhắm kẻ địch ở điểm nhắm, không có thì kẻ địch gần nhất trong tầm chiêu;
            // aim = false (tắt "Tự chọn mục tiêu trong tầm chiêu") thì chỉ nhắm kẻ địch ở điểm nhắm hay đứng trước mặt theo hướng nhắm
            if (sd.Kind == "strike" && sd.Single) { var t = SingleAim(sd, x, y, aim); if (t != null) return Cast(id, t); }
            double dx = x - p.X, dy = y - p.Y, d = JsMath.Hypot(dx, dy);
            if (!(d > 1e-6)) { dx = JsMath.Cos(p.Dir); dy = JsMath.Sin(p.Dir); d = 1; x = p.X + dx; y = p.Y + dy; }
            if (d > sd.Range) { x = p.X + dx / d * sd.Range; y = p.Y + dy / d * sd.Range; }
            p.Dir = JsMath.Atan2(dy, dx);
            Order = null; Queued = null; NpcGoal = null; trapGo = null;
            Begin(id, sd, 0, x, y); return "ok";
        }
        /// <summary>Phát các nhịp sau động tác tới mốc (Game.Tail): đòn nhiều nhịp theo Beat.At, đòn một nhịp theo Impact; hết nhịp thì bỏ</summary>
        void TickTails(double dt)
        {
            for (int i = 0; i < tails.Count; i++)
            {
                var tl = tails[i]; var q = tl.Q; tl.T += dt; var bs = q.Beats;
                if (bs != null) while (q.Beat < bs.Length && tl.T >= tl.Dur * bs[q.Beat].At) { q.Fired = true; q.K = bs[q.Beat].K; q.Beat++; Resolve(q); if (Dead) return; }
                else if (!q.Fired && tl.T >= tl.Dur * (q.Sd.Impact ?? 0.45)) { q.Fired = true; Resolve(q); if (Dead) return; }
            }
            tails.RemoveAll(tl => tl.Q.Beats != null ? tl.Q.Beat >= tl.Q.Beats.Length : tl.Q.Fired);
        }
        /// <summary>Có vùng bám người của chiêu giữ tay (SkillDef.Hold) đang còn: người chơi không tung được chiêu khác</summary>
        /// <summary>Vùng bám người còn chạy của chiêu dừng khi di chuyển (SkillDef.MoveStop: Tẩy Tủy Kinh, Đả Cẩu Côn Trận); null khi không có</summary>
        public Zone MoveHold { get { foreach (var z in Zones) if (z.Owner == Player.Id && Tr(z.Follow) && z.Skill?.MoveStop == true && z.T < z.Dur) return z; return null; } }
        public bool Holding { get { foreach (var z in Zones) if (z.Friendly && z.Owner == Player.Id && z.Skill != null && z.Skill.Hold && z.T <= z.Dur) return true; return false; } }
        /// <summary>Mục tiêu tự nhắm của đòn đơn: kẻ địch đứng ở điểm nhắm (trong 0,8 ô) nếu trong tầm, không thì kẻ địch gần người nhất trong tầm</summary>
        Actor SingleAim(SkillDef sd, double x, double y, bool any = true)
        {
            var p = Player; double rg = CastRange(sd), bd = double.MaxValue, bf = double.MaxValue; Actor at = null, near = null, front = null;
            double ax = x - p.X, ay = y - p.Y, al = JsMath.Hypot(ax, ay); if (!(al > 1e-6)) { ax = JsMath.Cos(p.Dir); ay = JsMath.Sin(p.Dir); al = 1; }
            foreach (var m in Mobs)
            {
                if (m.Hp <= 0 || IsProp(m)) continue; double d = Dist(p.X, p.Y, m.X, m.Y) - m.R * 0.6;
                if (d > rg || !ClearLine(p.X, p.Y, m.X, m.Y, 0.05)) continue;
                if (at == null && Dist(m.X, m.Y, x, y) < 0.8 + m.R) at = m;
                if (d < bd) { bd = d; near = m; }
                // Trước mặt: lệch hướng nhắm không quá FRONT_COS, lấy con gần nhất
                double mx = m.X - p.X, my = m.Y - p.Y, ml = JsMath.Hypot(mx, my);
                if (d < bf && (!(ml > 1e-6) || (mx * ax + my * ay) / (ml * al) >= FRONT_COS)) { bf = d; front = m; }
            }
            return at ?? (any ? near : front);
        }
        /// <summary>Đòn đơn tung theo hướng (tắt "Tự chọn mục tiêu trong tầm chiêu") trúng kẻ địch lệch hướng nhắm tới 30 độ [Đ]</summary>
        const double FRONT_COS = 0.866;

        /// <summary>Lệnh tung chiêu về một điểm đang chờ hết đòn (UseAt)</summary>
        sealed class AtQueue { public string Id; public double X, Y; public bool Aim; }
        AtQueue atQ;
        /// <summary>
        /// Tung chiêu về điểm (x, y) như CastAt; đang dở đòn thì xếp hàng, hết đòn mới tung (như Use), để bấm chiêu liền tay không mất lệnh.
        /// Cài đặt "Tự chọn mục tiêu trong tầm chiêu" tắt thì mọi chiêu tung theo hướng qua lệnh này (App.UseSkillId)
        /// </summary>
        public string UseAt(string id, double x, double y, bool aim = true)
        {
            var p = Player; if (Dead) return "dead";
            if (p.State == "cast" || p.State == "leap")
            {
                var r = CanCast(id); if (r != "ok") return r;
                atQ = new AtQueue { Id = id, X = x, Y = y, Aim = aim }; Queued = null; return "ok";
            }
            atQ = null; return CastAt(id, x, y, aim);
        }
        /// <summary>Hết đòn thì tung lệnh đang chờ của UseAt; true là đã tung</summary>
        bool AtQueued()
        {
            var q = atQ; atQ = null;
            return q != null && CastAt(q.Id, q.X, q.Y, q.Aim) == "ok";
        }
        /// <summary>
        /// Đặt bẫy ở một điểm (chủ dự án 22/12/2026): bẫy Đường Môn chỉ đặt được trong tầm TrapReach quanh người (1 ô, bẫy mật tịch 5 ô),
        /// nên điểm xa hơn thì nhân vật chạy tới, điểm vào tầm mới đặt (TrapStep). Điểm trong vật cản thì lấy ô trống gần nhất; không có
        /// đường tới thì 'far'. Bỏ lệnh đánh đang có
        /// </summary>
        string TrapAt(string id, SkillDef sd, double x, double y)
        {
            var p = Player; Order = null; Queued = null; NpcGoal = null; Gathering = false; trapGo = null;
            if (Blocked(x, y)) { var f = PathFind.NearestFree(Map, new Pt(x, y)); if (f == null) return "far"; x = f.X; y = f.Y; }
            if (Dist(p.X, p.Y, x, y) <= Skills.TrapReach(sd)) return TrapNow(id, x, y);
            var path = PathFind.FindPath(Map, new Pt(p.X, p.Y), new Pt(x, y)); if (path.Count == 0) return "far";
            p.Path = path; trapGo = new TrapGo { Id = id, X = x, Y = y };
            return "ok";
        }
        /// <summary>Đặt bẫy ngay vào điểm (x, y) đã trong tầm: quay mặt về điểm đó rồi ra đòn</summary>
        string TrapNow(string id, double x, double y)
        {
            var p = Player; if (p.State == "cast" || p.State == "leap" || p.State == "dead" || Channel != null) return "busy";
            var r = CanCast(id); if (r != "ok") return r; var sd = SkillAt(id);
            if (Dist(p.X, p.Y, x, y) > 1e-6) p.Dir = JsMath.Atan2(y - p.Y, x - p.X);
            Begin(id, sd, 0, x, y); pend.Aim = true; return "ok";
        }
        /// <summary>
        /// Mỗi nhịp khi đang chạy tới chỗ đặt bẫy: điểm vào tầm thì dừng và đặt (true là đã ra đòn); hết đường mà chưa tới (bị ngắt
        /// bởi chiêu khác) thì tìm đường lại, không có đường thì thôi. Chiêu đang hồi hay thiếu nội lực lúc tới nơi thì cũng thôi
        /// </summary>
        bool TrapStep(Actor p)
        {
            var q = trapGo; var s0 = Skills.SKILL[q.Id]; if (s0 == null) { trapGo = null; return false; }
            var sd = SkillAt(q.Id);
            if (Dist(p.X, p.Y, q.X, q.Y) <= Skills.TrapReach(sd))
            {
                trapGo = null; p.Path = new List<Pt>();
                return TrapNow(q.Id, q.X, q.Y) == "ok";
            }
            if (p.Path.Count == 0) { p.Path = PathFind.FindPath(Map, new Pt(p.X, p.Y), new Pt(q.X, q.Y)); if (p.Path.Count == 0) trapGo = null; }
            return false;
        }
        /// <summary>Bẫy đang chờ đặt ở xa (đang chạy tới chỗ đặt): id chiêu, null khi không có</summary>
        public string TrapGoing => trapGo?.Id;
        /// <summary>Chiêu đang niệm của người chơi (chưa phát); null khi không ra đòn hoặc đã phát</summary>
        public string Chanting => Player.State == "cast" && pend != null && !pend.Fired ? pend.Sd.Id : null;
        /// <summary>
        /// Ngắt niệm ấn (người chơi di chuyển lúc đang vận chiêu, chủ dự án chốt 18/12/2026): chỉ chiêu có niệm (SkillDef.Impact) và chưa
        /// phát. Ngắt vẫn tính như chiêu đã tung: nội lực đã trừ giữ nguyên, hồi chiêu bắt đầu trôi từ lúc ngắt, chỉ không ra đòn.
        /// Bỏ lệnh đánh và chiêu xếp hàng. Đòn thường không ngắt được. Auto không dùng lệnh này.
        /// </summary>
        public bool CancelCast()
        {
            var p = Player; if (p.State != "cast" || pend == null || !pend.Sd.Impact.HasValue || (pend.Fired && !pend.Sd.Gather) || pend.Beats != null) return false;
            p.State = "idle"; p.StateT = 0; pend = null; Order = null; Queued = null; Gathering = false; Rev++;
            return true;
        }
        /// <summary>
        /// Hệ số cộng thêm theo điểm tiềm năng thật của người ra đòn (SkillDef.AttrK mỗi nhát, DpsK độc mỗi giây; JX2 damage_factor_a..e,
        /// chủ dự án 22/12/2026): tổng hệ số mỗi điểm × điểm tiềm năng (Stats.Pts, đã cộng tiềm năng trên đồ)
        /// </summary>
        static double AttrBonus(Actor a, JsMap<double> k)
        {
            if (k == null || a?.St?.Pts == null) return 0;
            double s = 0;
            foreach (var kv in k) { int i = Array.IndexOf(Attrs.ATTR_IDS, kv.Key); if (i >= 0 && i < a.St.Pts.Length) s += kv.Value * a.St.Pts[i]; }
            return s;
        }
        /// <summary>
        /// Phần theo tiềm năng có trần của tăng sức (BuffK "&lt;trường&gt;.&lt;tiềm năng&gt;", trần "&lt;trường&gt;.cap"): hiệu ứng khi bị đánh
        /// "hurtslow", "hurtatkslow" (Phồn Hoa Mậu làm chậm thêm 0,06% mỗi điểm Linh hoạt, trần 80%), giảm sát thương nhận "dr" (Kiếm Thủ Không
        /// Minh 0,05% → 0,1% mỗi điểm Gân cốt, trần 10% → 50%)
        /// </summary>
        /// <summary>Bỏ phần lẻ dưới 1% của một tỉ lệ (phần): 0,456 thành 0,45</summary>
        static double Pct1(double v) => Math.Floor(v * 100 + 1e-6) / 100;
        static void HurtK(Buff nb, JsMap<double> k, string key, double v, Actor src)
        {
            int dot = key.IndexOf('.'); if (dot < 0) return; string f = key.Substring(0, dot), a = key.Substring(dot + 1);
            if (a == "cap" || Array.IndexOf(Attrs.ATTR_IDS, a) < 0) return;
            double add = v * PtsOf(src, a), cap = k.TryGet(f + ".cap", out var c) ? c : 1;
            if (f == "hurtslow") nb.HurtSlow = Math.Min(cap, (nb.HurtSlow ?? 0) + add);
            else if (f == "hurtatkslow") nb.HurtAtkSlow = Math.Min(cap, (nb.HurtAtkSlow ?? 0) + add);
            else if (f == "dr") nb.Dr = Math.Min(cap, (nb.Dr ?? 0) + add);
            // giới hạn sinh lực, tốc chạy theo tiềm năng có trần (Bất Diệt Tâm Pháp, Lưu Thủy Quyết: 0,05% mỗi điểm Gân cốt, trần 90%, 80%); trị
            // trạng thái JX2 là số phần trăm nguyên nên bỏ phần lẻ dưới 1% như mô tả chiêu
            else if (f == "hpmaxp") nb.HpMaxP = Pct1(Math.Min(cap, (nb.HpMaxP ?? 0) + add));
            else if (f == "speed") nb.Speed = Pct1(Math.Min(cap, (nb.Speed ?? 0) + add));
            // kháng khống chế theo tiềm năng có trần (Thái Ất Tiêu Diêu Công: kháng định thân, đánh lui 0,03% mỗi điểm Thân pháp)
            else if (f == "ccroot") nb.CcRoot = Math.Min(cap, (nb.CcRoot ?? 0) + add);
            else if (f == "ccknock") nb.CcKnock = Math.Min(cap, (nb.CcKnock ?? 0) + add);
            else if (f == "ccstun") nb.CcStun = Math.Min(cap, (nb.CcStun ?? 0) + add);
            else if (f == "ccslow") nb.CcSlow = Math.Min(cap, (nb.CcSlow ?? 0) + add);
        }
        /// <summary>
        /// Phòng tạm theo phần phòng do tiềm năng tạo ra (BuffK "mdefof.&lt;tiềm năng&gt;", "pdefof.&lt;tiềm năng&gt;"; Kim Cang Bất Hoại: JX2
        /// state_energy_i_defend_per_add, nội phòng cộng thêm 70% tới 250% phần nội phòng mà Nội công tạo ra, Jx2Combat.DefOf), làm tròn xuống.
        /// Từ 29/12/2026 Nội công thôi cho nội phòng (Gân cốt cho cả hai), nhưng phần cộng vẫn tính bằng Jx2Combat.DefOf của tiềm năng ghi
        /// trong khóa như JX2, để Kim Cang Bất Hoại của Thiền Tăng giữ sức [Đ]
        /// </summary>
        static void DefOfK(Buff nb, string key, double v, Actor src)
        {
            bool m = key.StartsWith("mdefof."), pd = key.StartsWith("pdefof."); if (!m && !pd) return;
            double d = Math.Floor(v * Jx2Combat.DefOf(PtsOf(src, key.Substring(7)))); if (!(d > 0)) return;
            if (m) nb.Mdef = (nb.Mdef ?? 0) + d; else nb.Pdef = (nb.Pdef ?? 0) + d;
        }
        /// <summary>
        /// Tăng sức có trị số theo thuộc tính của người tung (SkillDef.BuffK; Kim Chung Tráo: điểm phòng ngự ngoại công bằng 25% tới 70% Gân
        /// cốt): cộng vào Buff.Dmg, Pdef, Mdef, Acc của bản sao vừa tạo, làm tròn xuống như JX2. Người tung là người, đồng đội hay đấu thủ
        /// </summary>
        static void BuffAttr(Buff nb, SkillDef sd, Actor src)
        {
            if (sd?.BuffK == null || nb == null) return;
            foreach (var kv in sd.BuffK)
            {
                if (!Skills.SplitK(kv.Key, out int st, out int ai)) { HurtK(nb, sd.BuffK, kv.Key, kv.Value, src); DefOfK(nb, kv.Key, kv.Value, src); continue; }
                double raw = kv.Value * PtsOf(src, Attrs.ATTR_IDS[ai]), v = Skills.PctK(st) ? raw : Math.Floor(raw); if (!(v > 0)) continue;
                switch (st)
                {
                    // Tốc đánh, tốc xuất chiêu, lực đánh phần trăm: trị trạng thái JX2 là số phần trăm nguyên, bỏ phần lẻ như mô tả chiêu (Liên
                    // Hoa Tâm Kinh 30% + 0,05% × 312 Gân cốt là 45%, không phải 45,6%; chủ dự án báo 31/12/2026 buff khác mô tả)
                    case Skills.K_HASTE: nb.Haste = Pct1((nb.Haste ?? 0) + v); break;
                    case Skills.K_BURST: nb.Burst = Pct1((nb.Burst ?? 0) + v); break;
                    case Skills.K_MAXDMG: nb.MaxDmgP = (nb.MaxDmgP ?? 0) + v; break;
                    // lực đánh phần trăm theo tiềm năng có trần (Sát ý: 0,05% → 0,1% mỗi điểm Linh hoạt, trần 10% → 25%)
                    case Skills.K_ATKP: nb.AtkP = Pct1((nb.AtkP ?? 0) + (sd.BuffK.TryGet("atkp.cap", out var cap) ? Math.Min(cap, v) : v)); break;
                    case Skills.K_MPREGEN: nb.MpRegenP = (nb.MpRegenP ?? 0) + v; break;
                    case Skills.K_DMG: nb.Dmg = (nb.Dmg ?? 0) + v; break;
                    case Skills.K_PDEF: nb.Pdef = (nb.Pdef ?? 0) + v; break;
                    case Skills.K_MDEF: nb.Mdef = (nb.Mdef ?? 0) + v; break;
                    default: nb.Acc = (nb.Acc ?? 0) + v; break;
                }
            }
        }
        /** Loại đòn của chiêu: chiêu không ghi thì theo phái */
        string DmgOf(SkillDef sd) => sd?.Dmg ?? Skills.DmgOf(C.Sect, C.Branch);
        /** Công lực theo loại đòn (trung bình khoảng min–max), có tính bùa tăng công: hồi máu, khiên, độc theo lực đánh */
        double Atk(Actor a, string t) => ((t == "noi" ? a.St.Matk : a.St.Patk) + Mod(a, ModK.Dmg)) * (1 + Mod(a, ModK.AtkP));
        /// <summary>
        /// Lực đánh một đòn (JX2, đo trong game): số nguyên gieo đều trong [min, max − 1] của ngoại công hoặc nội công, nhân bùa tăng công.
        /// Chỗ nhân thẳng Patk, Matk (trùm cuồng bạo, đấu thủ lôi đài, thú nuôi) giãn cả khoảng theo cùng tỉ lệ
        /// </summary>
        /// <summary>Lực đánh mức tối đa (max − 1 như đầu trên của khoảng gieo), cộng tăng sức như AtkRoll; không gieo Rng</summary>
        double AtkTop(Actor a, string t)
        {
            double lo = t == "noi" ? a.St.MatkMin : a.St.PatkMin, hi = t == "noi" ? a.St.MatkMax : a.St.PatkMax, avg = t == "noi" ? a.St.Matk : a.St.Patk;
            if (!(hi > 0)) { lo = hi = avg; }
            hi *= 1 + MaxDmgP(a);
            double r = hi - lo >= 1 ? hi - 1 : lo, mid = (lo + hi) / 2;
            if (mid > 0 && Math.Abs(avg - mid) > 0.5) r *= avg / mid;
            return Math.Floor((r + Mod(a, ModK.Dmg)) * (1 + Mod(a, ModK.AtkP)));
        }
        /// <summary>
        /// Khoảng lực đánh một đòn của người chơi theo loại đòn của chiêu sd, đúng hai đầu của AtkRoll (min và max − 1, cộng bùa tăng công;
        /// chiêu lấy lực đánh tối đa thì hai đầu là AtkTop). Bảng Võ công nhân với phần trăm của chiêu để ghi sát thương tính sẵn
        /// </summary>
        public (double Lo, double Hi) AtkSpan(SkillDef sd)
        {
            var a = Player; string t = DmgOf(sd);
            if (sd?.MaxAtk == true) { double top = AtkTop(a, t); return (top, top); }
            double lo = t == "noi" ? a.St.MatkMin : a.St.PatkMin, hi = t == "noi" ? a.St.MatkMax : a.St.PatkMax, avg = t == "noi" ? a.St.Matk : a.St.Patk;
            if (!(hi > 0)) { lo = hi = avg; }
            hi *= 1 + MaxDmgP(a);
            double mid = (lo + hi) / 2, k = mid > 0 && Math.Abs(avg - mid) > 0.5 ? avg / mid : 1;
            double F(double r) => Math.Floor((r * k + Mod(a, ModK.Dmg)) * (1 + Mod(a, ModK.AtkP)));
            return (F(lo), F(hi - lo >= 1 ? hi - 1 : lo));
        }
        /// <summary>Tỉ lệ sát thương tối đa từ tăng sức (Buff.MaxDmgP), cộng dồn</summary>
        static double MaxDmgP(Actor a) { double s = 0; var bs = a.Buffs; for (int i = 0; i < bs.Count; i++) if (bs[i].MaxDmgP > 0) s += bs[i].MaxDmgP.Value; return s; }
        double AtkRoll(Actor a, string t)
        {
            double lo = t == "noi" ? a.St.MatkMin : a.St.PatkMin, hi = t == "noi" ? a.St.MatkMax : a.St.PatkMax, avg = t == "noi" ? a.St.Matk : a.St.Patk;
            if (!(hi > 0)) { lo = hi = avg; }
            hi *= 1 + MaxDmgP(a);
            double r = hi - lo >= 1 ? lo + Math.Floor(Rng.Next() * (hi - lo)) : lo, mid = (lo + hi) / 2;
            if (mid > 0 && Math.Abs(avg - mid) > 0.5) r *= avg / mid;
            return Math.Floor((r + Mod(a, ModK.Dmg)) * (1 + Mod(a, ModK.AtkP)));
        }
        /// <summary>
        /// Phần cộng thẳng vào trị số đòn của chiêu (JX2: (A..E)% mỗi điểm thuộc tính của người ra đòn, Z của chiêu, Z chỉ khi đánh NPC);
        /// chỉ chiêu của người chơi, đồng đội mang các số này
        /// </summary>
        /// <summary>Hệ số phần tiềm năng (KA) và phần cộng thẳng (KF) của nhịp đang đánh (Beat.KA, KF); ngoài đòn nhiều nhịp là 1</summary>
        double hitKA = 1, hitKF = 1;
        double HitFlat(Actor src, Actor dst, SkillDef sd)
        {
            // Đấu thủ lôi đài đánh như người chơi: có phần theo tiềm năng, vũ khí, cộng thẳng của chiêu (Game.Duel.cs chép Pts, công vũ khí)
            if (sd == null || (src.Kind == "mob" && !IsDuelFoe(src))) return 0;
            double f = sd.Flat ?? 0;
            if (dst.Kind == "mob" && (Duel == null || dst.Id != Duel.MobId)) f += sd.FlatNpc ?? 0;
            // phần theo công vũ khí (SkillDef.WpnK, JX2 F): trung bình ngoại công vũ khí, chiêu lấy lực đánh tối đa thì lấy mức tối đa
            double w = Tr(sd.WpnK) ? sd.WpnK.Value * (sd.MaxAtk ? src.St.WpnPMax : (src.St.WpnPMin + src.St.WpnPMax) / 2) : 0;
            return (AttrBonus(src, sd.AttrK) + w) * hitKA + f * hitKF;
        }
        /** Loại đòn và hệ của một đòn đánh, theo chiêu, theo quái, hoặc theo cổ trùng */
        void SrcInfo(Actor src, SkillDef sd, out string t, out string e)
        {
            if (sd != null) { t = DmgOf(sd); e = sd.Elem; return; }
            if (src.Def != null) { t = src.Def.Dmg ?? "ngoai"; e = src.Def.Elem; return; }
            t = Skills.DmgOf(C.Sect, C.Branch); e = "moc";
        }

        /// <summary>
        /// Một loạt đạn của chiêu bolt từ người chơi về phía (tx, ty): Count mũi tỏa Spread, cách nhau Gap giây, dải quét cuối Finish; beat là
        /// nhịp đang đánh (1, 2…), dùng cho Count không nguyên (rải mũi theo nhịp) và tường lệch làn (SkillDef.LaneStep)
        /// </summary>
        void FireBolts(Actor p, SkillDef sd, double co, double tx, double ty, double? push = null, double dev = 0, int beat = 0)
        {
            push = push ?? sd.Push;
            // dev: góc lệch của mũi này (SkillDef.Wobble), mũi chệch bay theo hướng lệch nên có thể trượt mục tiêu
            double n = sd.Count ?? 1, b = JsMath.Atan2(ty - p.Y, tx - p.X) + dev;
            // Count không nguyên: nhịp k bắn floor(k × Count) − floor((k − 1) × Count) mũi (Lưu Quang Tuyệt Ảnh Tiễn 18 → 36 mũi chia 9 nhịp); bảng
            // ghi 4 chữ số lẻ (21 / 9 = 2,3333) nên cộng 0,005 cho tròn đủ số mũi
            if (beat > 0 && Math.Abs(n - Math.Round(n)) > 1e-6) n = Math.Floor(beat * n + 0.005) - Math.Floor((beat - 1) * n + 0.005);
            // Quãng bay: Range + 1,2 ô; chiêu có Fly thì bay Fly lần tầm tung (Tích Dương bay gấp đôi tầm)
            double fly = sd.Fly.HasValue ? sd.Range * sd.Fly.Value : sd.Range + 1.2;
            // Tốc bay theo bảng đạn JX2 (SkillDef.Speed); tường mũi (SkillDef.Lane) xếp hàng ngang vuông góc hướng bắn, bay song song; tường rải
            // theo nhịp (LaneStep) lệch ngang theo nhịp để các nhịp liền nhau lấp kín tường làn cách LaneStep
            double v = Skills.ProjV(sd), lane = sd.Lane ?? 0, shift = 0;
            if (lane > 0 && sd.LaneStep > 0 && beat > 0)
            {
                int m = Math.Max(1, (int)Math.Round(lane / sd.LaneStep.Value));
                shift = ((beat - 1) % m - (m - 1) / 2.0) * sd.LaneStep.Value;
            }
            for (int i = 0; i < n; i++)
            {
                double a = lane > 0 ? b : b + (n > 1 ? (i / (n - 1) - 0.5) * (sd.Spread ?? 0) : 0), off = lane > 0 ? (n > 1 ? (i - (n - 1) / 2) * lane : 0) + shift : 0;
                Projs.Add(new Projectile { Id = nid++, X = p.X - JsMath.Sin(b) * off, Y = p.Y + JsMath.Cos(b) * off, Vx = JsMath.Cos(a) * v, Vy = JsMath.Sin(a) * v, Left = fly, Owner = p.Id, Skill = sd, Coef = co, Pierce = sd.Pierce == true || JuePierce(), Hit = new List<double>(), Fx = sd.Fx, Color = sd.Color, Friendly = true, R = sd.Radius * Skills.PROJ_HIT_K, Delay = (sd.Gap ?? 0) * i, Push = push.HasValue && i == (int)n - 1 ? push.Value : 0 });
            }
            // Dải lửa quét cuối: rộng gấp đôi, xuyên thấu, đi sau luồng cuối cùng
            if (sd.Finish.HasValue)
                Projs.Add(new Projectile { Id = nid++, X = p.X, Y = p.Y, Vx = JsMath.Cos(b) * v, Vy = JsMath.Sin(b) * v, Left = fly, Owner = p.Id, Skill = sd, Coef = co * sd.Finish.Value, Pierce = true, Hit = new List<double>(), Fx = sd.Fx, Color = sd.Color, Friendly = true, R = sd.Radius * 2 * Skills.PROJ_HIT_K, Delay = (sd.Gap ?? 0) * n + Skills.WAVE_WAIT, Wave = true });
        }

        /// <summary>Tăng sức của tầng chiêu (SkillUp.Buff): chép tăng sức gốc rồi đè các trường số tầng có ghi và thời gian</summary>
        static Buff UpBuff(Buff b, Buff up)
        {
            var r = b.Clone(); if (up.Dur > 0) r.Dur = up.Dur;
            r.AtkP = up.AtkP ?? r.AtkP; r.DefP = up.DefP ?? r.DefP; r.Dr = up.Dr ?? r.Dr; r.Haste = up.Haste ?? r.Haste; r.Burst = up.Burst ?? r.Burst; r.Crit = up.Crit ?? r.Crit;
            r.Dodge = up.Dodge ?? r.Dodge; r.Speed = up.Speed ?? r.Speed; r.Pdef = up.Pdef ?? r.Pdef; r.Mdef = up.Mdef ?? r.Mdef; r.Dmg = up.Dmg ?? r.Dmg;
            r.PShield = up.PShield ?? r.PShield; r.PShieldK = up.PShieldK ?? r.PShieldK; r.MdefP = up.MdefP ?? r.MdefP; r.Acc = up.Acc ?? r.Acc;
            r.AccP = up.AccP ?? r.AccP; r.Pen = up.Pen ?? r.Pen; r.PtPen = up.PtPen ?? r.PtPen; r.PdefP = up.PdefP ?? r.PdefP; r.Thorns = up.Thorns ?? r.Thorns; r.Immune = up.Immune ?? r.Immune;
            r.ChargeP = up.ChargeP ?? r.ChargeP; r.PdefR = up.PdefR ?? r.PdefR; r.MdefR = up.MdefR ?? r.MdefR;
            r.MpGuard = up.MpGuard ?? r.MpGuard; r.MpGuardK = up.MpGuardK ?? r.MpGuardK;
            // Kích hoạt của tầng cộng thêm vào kích hoạt của tăng sức (Huyễn Thần quyết tầng 2 đánh lui 5%, tầng 3 định thân 5%)
            if (up.Procs != null) { var ps = new List<ProcLine>(r.Procs ?? new ProcLine[0]); ps.AddRange(up.Procs); r.Procs = ps.ToArray(); }
            return r;
        }
        /// <summary>Hiệu ứng xấu của tầng chiêu: chép hiệu ứng gốc rồi đè các trường tầng có ghi (thời gian, choáng, định thân, chậm, tỉ lệ)</summary>
        static Buff UpDebuff(Buff db, Buff up)
        {
            if (up == null) return db;
            var r = db?.Clone() ?? new Buff { Good = false };
            if (up.Dur > 0) r.Dur = up.Dur;
            if (up.Stun.HasValue) r.Stun = up.Stun; if (up.Root.HasValue) r.Root = up.Root; if (up.NoQg.HasValue) r.NoQg = up.NoQg;
            if (up.Palsy.HasValue) r.Palsy = up.Palsy;
            if (up.Slow.HasValue) r.Slow = up.Slow; if (up.AtkSlow.HasValue) r.AtkSlow = up.AtkSlow;
            if (up.DefP.HasValue) r.DefP = up.DefP; if (up.AtkP.HasValue) r.AtkP = up.AtkP; if (up.Dr.HasValue) r.Dr = up.Dr;
            if (up.Dps.HasValue) r.Dps = up.Dps; if (up.Acc.HasValue) r.Acc = up.Acc; if (up.AccP.HasValue) r.AccP = up.AccP;
            if (up.MdefP.HasValue) r.MdefP = up.MdefP; if (up.PdefP.HasValue) r.PdefP = up.PdefP; if (up.NoElem.HasValue) r.NoElem = up.NoElem;
            // điểm phòng đúng loại của tầng (Thu Nguyệt Phú tầng 2, Tàn Vân Kiếm Canh tầng 2: −100 điểm)
            if (up.Pdef.HasValue) r.Pdef = up.Pdef; if (up.Mdef.HasValue) r.Mdef = up.Mdef;
            if (up.ArmorDec.HasValue) r.ArmorDec = up.ArmorDec; if (up.PdefR.HasValue) r.PdefR = up.PdefR; if (up.MdefR.HasValue) r.MdefR = up.MdefR;
            if (up.Chance.HasValue) r.Chance = up.Chance;
            return r;
        }

        /// <summary>Đòn ngoại công trúng người đang mang khiên triệt tiêu (Buff.PShield): trừ vào khiên trước, khiên hết thì tan</summary>
        double AbsorbP(Actor a, double d, bool noi)
        {
            foreach (var b in a.Buffs)
            {
                double? sh = noi ? b.MShield : b.PShield;
                if (!(sh > 0) || d <= 0) continue;
                double k = Math.Min(sh.Value, d); d -= k;
                if (noi) b.MShield -= k; else b.PShield -= k;
                // Khiên ngoại công riêng (Vô Tướng Thần Công) hết lượng thì tan; tăng sức có cả hai khiên (Vạn Tướng) còn các hiệu quả khác nên giữ
                if (!noi && b.PShield <= 0 && b.MShield == null) b.T = 0;
                Emit(new ResistEvent { X = a.X, Y = a.Y, Id = a.Id, Skill = b.Id, Block = true });
            }
            return d;
        }

        /// <summary>Điểm tiềm năng thật (đã cộng đồ) của một tiềm năng</summary>
        static double PtsOf(Actor a, string attr) { int k = Array.IndexOf(Attrs.ATTR_IDS, attr); return a.St.Pts != null && k >= 0 ? a.St.Pts[k] : 0; }

        void Resolve(Pending q)
        {
            // Phần tiềm năng, cộng thẳng riêng của nhịp này (Beat.KA, KF); trả về 1 khi xong để vùng, đạn, kích hoạt không mang theo
            var bsd = SkillAt(q.Sd.Id).Beats; var bt = bsd != null && q.Beat >= 1 && q.Beat <= bsd.Length ? bsd[q.Beat - 1] : null;
            hitKA = bt?.KA ?? 1; hitKF = bt?.KF ?? 1;
            try { ResolveBeat(q); } finally { hitKA = 1; hitKF = 1; }
        }
        /// <summary>
        /// Tăng sức kèm chiêu tấn công (SkillDef.Buff của chiêu không phải tăng sức, hồi máu: thế đứng Kỳ Môn Thuẫn, Cửu Vỹ Hoa Tiên Quyết; tầng
        /// như Ngự Kiếm Quyết tầng 2, Hồi Phong Kiếm Canh tầng 2, 3 bỏ qua phòng ngự) đặt lên người ra đòn a: thời gian nhân dòng bộ Thương Hải
        /// (ThuongHai.BuffTimeK), phần theo tiềm năng của a (BuffAttr), Thiên Hà, Tử Hà (SelfBuffK). Người chơi (ResolveBeat, nhịp đầu), đồng
        /// đội và người chơi ảo đánh quái (AllyResolve), đối thủ PK, đấu thủ lôi đài, bot chiến trường, boss dùng chiêu (FoeResolve) dùng chung,
        /// vì chiêu tác dụng như nhau mọi phe (chủ dự án chốt 28/12/2026; vòng V6 docs/thiet-ke/co-che-lech-29-12.md)
        /// </summary>
        void AtkBuff(Actor a, SkillDef sd)
        {
            if (sd.Buff == null || sd.Kind == "buff" || sd.Kind == "heal") return;
            var sb = sd.Buff.Clone(); sb.Id = sd.Id; sb.Name = sd.Name; sb.T = sd.Buff.Dur * ThuongHai.BuffTimeK(sd, a.St); sb.Color = sd.Color; BuffAttr(sb, sd, a);
            SelfBuffK(a, sb); AddBuff(a, sb);
        }
        void ResolveBeat(Pending q)
        {
            // Chiêu kiểu mới: số liệu đúng cấp lấy sẵn từ Skills.At, nên các hệ số "theo tầng" của chiêu cũ (lk) bằng 1
            var p = Player; double lv = SkillLv(q.Sd.Id); bool nw = Skills.IsNew(q.Sd); var sd = SkillAt(q.Sd.Id);
            // Hệ số nhịp: X% của chiêu chia 100 nhân K của nhịp; phần theo thuộc tính, cộng thẳng tính ở Hit (HitFlat)
            double co = (nw ? sd.Coef : Skills.SkillCoef(sd, lv)) * q.K * (1 + ChainDmg(sd)); var t = MobAlive(q.Target);
            // Chiêu gieo tầng từng kích (Skills.UpPerHit: Bích Hải của Nga My Tục Gia) mà nhiều nhịp: mỗi nhịp một kích, gieo tầng riêng, nhịp lên
            // tầng thì gieo lại hiệu ứng xấu theo hiệu ứng của tầng, nhịp không lên thì lấy lần gieo theo hiệu ứng gốc. Vùng theo nhịp gieo ở ZoneKich
            bool each = Skills.UpPerHit(sd) && !Tr(sd.Ticks);
            if (each)
            {
                q.Up = KichUp(sd, p); var udb = q.Up != null ? UpDebuff(sd.Debuff, q.Up.Debuff) : null;
                q.Proc = q.Up == null ? q.ProcBase : !Tr(udb?.Chance) || procRng.Chance(ProcP(p, udb.Chance.Value));
            }
            // Tầng chiêu đã lên ở lần tung này: JX2 chỉ thay thức cuối bằng thức mạnh hơn (chủ dự án duyệt 24/12/2026), nên K và hiệu ứng xấu
            // của tầng chỉ áp vào nhịp cuối; chiêu một nhịp và vùng theo nhịp (cầm khúc, vũ đạo thay cả khúc) thì áp như cũ
            bool upNow = q.Up != null && (each || q.Up.All || sd.Beats == null || sd.Beats.Length <= 1 || q.Beat >= sd.Beats.Length);
            // Hệ số trước tầng: luồng kiếm tỏa sau vụ nổ không nhân K của tầng (JX2 tầng chỉ thay thức nổ)
            double coBase = co;
            if (upNow)
            {
                sd = sd.CloneDef(); sd.Debuff = UpDebuff(sd.Debuff, q.Up.Debuff); co *= q.Up.K;
                // Nhịp tầng là đòn của chiêu con: gieo trúng trượt theo cột UseAR của chiêu con (SkillUp.UseAR), kể cả đạn, vùng của nhịp này
                sd.UseAR = q.Up.UseAR;
                // Tầng cộng thẳng sát thương mỗi nhát, đẩy lùi ở nhịp tầng (SkillUp.Flat, Push)
                if (q.Up.Flat > 0) sd.Flat = (sd.Flat ?? 0) + q.Up.Flat;
                if (q.Up.Push > 0) sd.Push = Math.Max(sd.Push ?? 0, q.Up.Push);
                // Tầng cộng phần tiềm năng, lấy lực đánh tối đa, phá phòng thêm; tầng của tăng sức đè trường của tăng sức; hiệu ứng riêng của tầng
                if (q.Up.AttrK != null) { var ak = new JsMap<double>(); if (sd.AttrK != null) foreach (var e in sd.AttrK) ak[e.Key] = e.Value; foreach (var e in q.Up.AttrK) ak[e.Key] = (ak.TryGet(e.Key, out var o0) ? o0 : 0) + e.Value; sd.AttrK = ak; }
                if (q.Up.MaxAtk) sd.MaxAtk = true;
                if (q.Up.DefAdd > 0) sd.DefAdd = (sd.DefAdd ?? 0) + q.Up.DefAdd;
                if (q.Up.WpnMul > 0 && Tr(sd.WpnK)) sd.WpnK = sd.WpnK.Value * q.Up.WpnMul;
                if (q.Up.Buff != null && sd.Buff != null) sd.Buff = UpBuff(sd.Buff, q.Up.Buff);
                // chiêu tấn công, lướt không có tăng sức kèm: tầng tự mang tăng sức lên người tung (Ngự Kiếm Quyết tầng 2 tỉ lệ phòng +100% 3 giây)
                else if (q.Up.Buff != null && sd.Kind != "buff" && sd.Kind != "heal") { sd.Buff = q.Up.Buff.Clone(); sd.Buff.Good = true; }
                if (q.Up.Extra != null) sd.Debuff2 = q.Up.Extra;
            }
            // Xác suất đánh lui của đòn (SkillDef.PushP: Thiên Hành Thương 40% → 100%), gieo một lần mỗi nhịp; vùng theo nhịp gieo ở ZoneTry
            if (Tr(sd.PushP) && (Tr(sd.Push) || sd.PushBeats != null) && !Tr(sd.Ticks) && !ccRng.Chance(Math.Min(1, sd.PushP.Value))) { sd = sd.CloneDef(); sd.Push = null; sd.PushBeats = null; }
            // Hiệu ứng xấu chỉ ở nhịp cuối (SkillDef.DebuffLast: Đạt Ma Võ Kinh thức 2 mới có choáng), kể cả hiệu ứng của tầng thay cả chiêu
            if (sd.DebuffLast && sd.Beats != null && sd.Beats.Length > 1 && q.Beat < sd.Beats.Length) { sd = sd.CloneDef(); sd.Debuff = null; }
            double lk(double k) => nw ? 1 : 1 + k * (lv - 1);
            double tx = t?.X ?? q.X, ty = t?.Y ?? q.Y;
            // Nhịp do Linh Điêu đánh: Điêu lao tới mục tiêu; Điêu chết thì nhịp này bỏ (chỉ còn đòn tiếng tiêu)
            if (sd.PetFrom.HasValue && q.Beat > sd.PetFrom.Value && !PetStrike(tx, ty, t)) return;
            // Đòn nhiều nhịp chỉ đẩy lùi, kéo về ở nhịp cuối, để kẻ địch không văng khỏi tầm từ nhịp đầu rồi hụt các nhịp sau
            pushNow = sd.Beats == null || q.Beat >= sd.Beats.Length;
            void fx(double x, double y, double r) => Emit(new FxEvent { Fx = sd.Fx, X = x, Y = y, Dir = p.Dir, R = r, Color = sd.Color, Skill = sd.Id });
            // Số mục tiêu tối đa mỗi nhịp (SkillDef.MaxHit): lấy N kẻ gần tâm nhất
            List<Actor> around(double x, double y, double r)
            {
                var l = Mobs.FindAll(m => m.Hp > 0 && JsMath.Hypot(m.X - x, m.Y - y) < r + m.R);
                int mh = (int)(sd.MaxHit ?? 0);
                if (mh > 0 && l.Count > mh) { l.Sort((a, b) => JsMath.Hypot(a.X - x, a.Y - y).CompareTo(JsMath.Hypot(b.X - x, b.Y - y))); l.RemoveRange(mh, l.Count - mh); }
                return l;
            }
            // Thế đứng kèm chiêu tấn công (Kỳ Môn Thuẫn: chậm chạy, tăng phòng thủ; Cửu Vỹ Hoa Tiên Quyết: miễn dịch lúc xuất chiêu),
            // đặt lên người ra đòn một lần ở nhịp đầu
            if (q.Beat <= 1) AtkBuff(p, sd);
            // Liên kết sinh lực tổ đội (SkillDef.LinkP: Đả Cẩu Côn Trận từ cấp 6), gắn một lần ở nhịp đầu
            if (Tr(sd.LinkP) && q.Beat <= 1)
            {
                double lr = sd.LinkR ?? 5, ld = sd.LinkDur ?? 10;
                Buff Lk() => new Buff { Id = sd.Id + ":lienket", Name = "Liên kết sinh lực", T = ld, Dur = ld, Good = true, Color = sd.Color, LinkP = sd.LinkP, LinkR = lr };
                AddBuff(p, Lk()); foreach (var al in Allies) if (al.Hp > 0 && Dist(al.X, al.Y, p.X, p.Y) <= lr) AddBuff(al, Lk());
            }
            switch (sd.Kind)
            {
                case "strike" when sd.Single:
                    {
                        // Một mục tiêu: nhích tới ở nhịp đầu (Lunge), đánh, rồi kéo về sát mình (Pull; boss không bị kéo)
                        if (t == null) { fx(p.X, p.Y, sd.Radius + 0.9); break; }
                        if (Tr(sd.Lunge) && q.Beat <= 1)
                        {
                            double d = Dist(p.X, p.Y, t.X, t.Y), go = Math.Min(sd.Lunge.Value, d - 1);
                            if (go > 0.05) { double nx = p.X + (t.X - p.X) / d * go, ny = p.Y + (t.Y - p.Y) / d * go; if (!Blocked(nx, ny)) { p.X = nx; p.Y = ny; } }
                        }
                        p.Dir = JsMath.Atan2(t.Y - p.Y, t.X - p.X);
                        fx(t.X, t.Y, sd.Radius + 0.9); Hit(p, t, co, sd);
                        if (Tr(sd.Push) && t.Hp > 0 && t.Def?.Boss != true) Knock(t, t.X - p.X, t.Y - p.Y, sd.Push.Value);
                        if (sd.Pull && t.Hp > 0)
                        {
                            if (t.Def?.Boss == true) Emit(new ResistEvent { X = t.X, Y = t.Y, Id = t.Id, Skill = sd.Id });
                            else { double d = Dist(p.X, p.Y, t.X, t.Y); if (d > 1.05) Knock(t, p.X - t.X, p.Y - t.Y, d - 1); }
                        }
                        break;
                    }
                case "strike" when Tr(sd.Arc):
                    {
                        // Hình quạt: góc mở Arc độ, tầm Radius
                        fx(p.X, p.Y, sd.Radius); double half = sd.Arc.Value * Math.PI / 360;
                        foreach (var m in around(p.X, p.Y, sd.Radius))
                        {
                            double da = JsMath.Atan2(m.Y - p.Y, m.X - p.X) - p.Dir; da = JsMath.Atan2(JsMath.Sin(da), JsMath.Cos(da));
                            if (m == t || Math.Abs(da) <= half) Hit(p, m, co, sd);
                        }
                        break;
                    }
                case "strike":
                    {
                        fx(p.X, p.Y, sd.Radius + 0.9);
                        foreach (var m in around(p.X, p.Y, sd.Radius + 0.7))
                        {
                            double da = JsMath.Atan2(m.Y - p.Y, m.X - p.X) - p.Dir; da = JsMath.Atan2(JsMath.Sin(da), JsMath.Cos(da));
                            if (m == t || Math.Abs(da) < 1.15) { Hit(p, m, co, sd); PushPull(p, m, sd); }
                        }
                        break;
                    }
                case "nova":
                    fx(p.X, p.Y, sd.Radius);
                    if (sd.Dance) StopDance();
                    if (Tr(sd.Ticks)) Zones.Add(new Zone { Id = nid++, X = p.X, Y = p.Y, R = sd.Radius, T = 0, Dur = sd.Ticks.Value * sd.Every.Value, Every = sd.Every.Value, Next = 0, Owner = p.Id, Skill = sd, Coef = co, Fx = sd.Fx, Color = sd.Color, Friendly = true, Follow = p.Id });
                    else foreach (var m in around(p.X, p.Y, sd.Radius)) { Hit(p, m, co, sd); PushPull(p, m, sd); }
                    if (Tr(sd.Heal)) HealPlayer(Atk(p, DmgOf(sd)) * sd.Heal.Value * lk(0.08));
                    break;
                case "bolt":
                    // Đẩy lùi theo từng nhịp (Cà Sa Phục Ma: PushBeats)
                    FireBolts(p, sd, co, tx, ty, sd.PushBeats != null && q.Beat >= 1 && q.Beat <= sd.PushBeats.Length ? sd.PushBeats[q.Beat - 1] : (double?)null,
                        q.Dev != null && q.Beat >= 1 && q.Beat <= q.Dev.Length ? q.Dev[q.Beat - 1] : 0, q.Beat);
                    // Kỳ Môn Thuẫn: còn thế đứng thì mỗi Volley giây bắn thêm một loạt (Game.Stance.cs)
                    if (Tr(sd.Volley) && q.Beat <= 1) StartVolley(sd, co);
                    break;
                case "blast" when sd.Trap:
                    PlaceTrap(p, sd, co, q.Aim, tx, ty);
                    break;
                case "blast":
                    // Nổ cương thi (SkillDef.NeedPet): vụ nổ ở con gần chỗ nhắm nhất, con đó mất; không còn con nào thì chiêu không có tác dụng
                    if (sd.NeedPet)
                    {
                        Actor pet = null; foreach (var x in Pets) if (x.Hp > 0 && (pet == null || Dist(x.X, x.Y, tx, ty) < Dist(pet.X, pet.Y, tx, ty))) pet = x;
                        if (pet == null) break;
                        tx = pet.X; ty = pet.Y; pet.Hp = 0; Pets.Remove(pet);
                    }
                    fx(tx, ty, sd.Radius);
                    if (sd.Swords.HasValue)
                    {
                        // Triệu hồi kiếm: mỗi thanh nhận một con quái quanh điểm nhắm, gần trước xa sau, hết quái thì quay vòng lại từ
                        // con gần nhất; không có quái thì cả loạt cắm xuống điểm nhắm. Mỗi thanh là một vùng bám theo con quái của nó,
                        // tới nơi sau SWORD_DELAY + i × SWORD_GAP giây rồi đâm Ticks lần
                        var near = around(tx, ty, sd.Seek ?? 6);
                        near.Sort((m1, m2) => { double d1 = Dist(m1.X, m1.Y, tx, ty), d2 = Dist(m2.X, m2.Y, tx, ty); return d1 != d2 ? d1.CompareTo(d2) : m1.Id.CompareTo(m2.Id); });
                        int n = (int)sd.Swords.Value; double ev = sd.Every ?? 0.3;
                        for (int i = 0; i < n; i++)
                        {
                            var m = near.Count > 0 ? near[i % near.Count] : null;
                            Zones.Add(new Zone { Id = nid++, X = m?.X ?? tx, Y = m?.Y ?? ty, R = sd.Radius, T = -(Skills.SWORD_DELAY + i * Skills.SWORD_GAP), Dur = (sd.Ticks ?? 3) * ev, Every = ev, Next = 0.1, Owner = p.Id, Skill = sd, Coef = co, Fx = sd.Fx, Color = sd.Color, Friendly = true, Chase = m?.Id });
                        }
                    }
                    else if (sd.Wall.HasValue)
                    {
                        // Tường kiếm: đặt ở điểm nhắm, chạy vuông góc hướng từ người chơi tới điểm đó; đứng Ticks × Every giây
                        double wx = tx - p.X, wy = ty - p.Y, wl = JsMath.Hypot(wx, wy);
                        if (!(wl > 1e-6)) { wx = JsMath.Cos(p.Dir); wy = JsMath.Sin(p.Dir); wl = 1; }
                        wx /= wl; wy /= wl;
                        Zones.Add(new Zone { Id = nid++, X = tx, Y = ty, R = sd.Wall.Value / 2, T = 0, Dur = (sd.Ticks ?? 6) * (sd.Every ?? 1), Every = Skills.WALL_STEP, Next = 0, Owner = p.Id, Skill = sd, Coef = co, Fx = sd.Fx, Color = sd.Color, Friendly = true, Wall = true, Wx = -wy, Wy = wx, Nx = wx, Ny = wy, HitAt = new Dictionary<double, double>() });
                    }
                    else if (Tr(sd.Ticks)) Zones.Add(new Zone { Id = nid++, X = tx, Y = ty, R = sd.Radius, T = 0, Dur = sd.Ticks.Value * sd.Every.Value, Every = sd.Every.Value, Next = 0.1, Owner = p.Id, Skill = sd, Coef = co, Fx = sd.Fx, Color = sd.Color, Friendly = true });
                    else if (sd.Rays.HasValue)
                    {
                        // Nổ ở tâm rồi tỏa kiếm: các luồng chia đều 360 độ, luồng đầu theo hướng mặt người chơi, bay RayLen ô tính từ
                        // tâm nổ, xuyên thấu. Quái đã ăn vụ nổ thì luồng kiếm đi qua không đánh lại, nên mỗi quái nhận tối đa một đòn
                        var hit = new List<double>();
                        foreach (var m in around(tx, ty, sd.Radius)) { hit.Add(m.Id); Hit(p, m, co, sd); }
                        int n = (int)sd.Rays.Value;
                        // Hệ số luồng riêng (RayK) tính trên hệ số trước tầng; mốc tỏa muộn hơn mốc nổ (RayAt)
                        double rco = Tr(sd.RayK) ? coBase * sd.RayK.Value : co, rdl = Tr(sd.RayAt) ? Math.Max(0, sd.RayAt.Value - (sd.Impact ?? 0.45)) * p.CastDur : 0;
                        for (int i = 0; i < n; i++)
                        {
                            double a = p.Dir + i * 2 * Math.PI / n;
                            Projs.Add(new Projectile { Id = nid++, X = tx, Y = ty, Vx = JsMath.Cos(a) * Skills.RAY_V, Vy = JsMath.Sin(a) * Skills.RAY_V, Left = sd.RayLen ?? 7, Owner = p.Id, Skill = sd, Coef = rco, Pierce = true, Hit = new List<double>(hit), Fx = sd.Fx, Color = sd.Color, Friendly = true, R = Skills.RAY_R, Delay = rdl });
                        }
                    }
                    else foreach (var m in around(tx, ty, sd.Radius))
                    {
                        Hit(p, m, co, sd);
                        // Đẩy lùi ra xa người ra đòn (Đại Tu Di Chưởng), kéo về sát người ra đòn (Tỏa Hầu Cầm Nã Thủ); boss không bị đẩy, kéo
                        PushPull(p, m, sd);
                    }
                    break;
                case "dash" when sd.Rush:
                    {
                        // Xung kích: đã lao tới trong lúc ra đòn (RushStep). Đòn theo sau: đạn bay thẳng phía trước (đầu sói của Bôn Lang
                        // Thương), hoặc đánh quanh chỗ tới
                        if (Tr(sd.Shot))
                        {
                            double a = p.Dir;
                            Projs.Add(new Projectile { Id = nid++, X = p.X, Y = p.Y, Vx = JsMath.Cos(a) * Skills.SHOT_V, Vy = JsMath.Sin(a) * Skills.SHOT_V, Left = sd.Shot.Value, Owner = p.Id, Skill = sd, Coef = co, Pierce = true, Max = (int)Math.Round(sd.Count ?? 0), Hit = new List<double>(), Fx = sd.Fx, Color = sd.Color, Friendly = true, R = sd.Radius * Skills.PROJ_HIT_K, Push = sd.Push ?? 0 });
                        }
                        else { fx(p.X, p.Y, sd.Radius); foreach (var m in around(p.X, p.Y, sd.Radius)) { Hit(p, m, co, sd); PushPull(p, m, sd); } }
                        break;
                    }
                case "dash":
                    {
                        // Có mục tiêu thì dừng cách nó 1 ô; nhắm một điểm trên đất (CastAt, không có mục tiêu) thì tới đúng điểm đó,
                        // điểm bị chặn thì tới ô trống gần nhất quanh đó
                        double d = JsMath.Hypot(tx - p.X, ty - p.Y), dd = Tr(d) ? d : 1, k = q.Target == 0 ? 1 : Math.Max(0, d - 1) / dd, npx = p.X + (tx - p.X) * k, npy = p.Y + (ty - p.Y) * k;
                        if (!Blocked(npx, npy)) { p.X = npx; p.Y = npy; }
                        else if (q.Target == 0) { var fr = PathFind.NearestFree(Map, new Pt(npx, npy)); if (fr != null && Dist(fr.X, fr.Y, npx, npy) < 2) { p.X = fr.X; p.Y = fr.Y; } }
                        // Lướt có sát thương hoặc hiệu ứng xấu (Mê Tung Thuấn Bộ: tới cạnh địch rồi định thân) thì đánh quanh điểm tới
                        fx(tx, ty, sd.Radius); if (co > 0 || sd.Debuff != null) foreach (var m in around(tx, ty, sd.Radius)) { Hit(p, m, co, sd); PushPull(p, m, sd); }
                        break;
                    }
                case "buff":
                    {
                        // Vận tụ khí: mỗi nhịp +1 ô
                        if (sd.Gather) { fx(p.X, p.Y, 1); GatherHit(sd); break; }
                        // Bật tắt: đang bật thì tung lần nữa là tắt
                        if (sd.Toggle && p.Buffs.Exists(x => x.Id == sd.Id)) { p.Buffs = p.Buffs.FindAll(x => x.Id != sd.Id); Rev++; break; }
                        if (sd.Dance) StopDance();
                        // Điệu cổ vũ (SkillDef.DanceBuff): ngưng điệu khác rồi múa, mỗi nhịp vùng gắn tăng sức (TickZones, DanceBuffTick)
                        if (sd.DanceBuff && Tr(sd.Ticks))
                        {
                            StopDance(); fx(p.X, p.Y, sd.Radius);
                            Zones.Add(new Zone { Id = nid++, X = p.X, Y = p.Y, R = sd.Radius, T = 0, Dur = sd.Ticks.Value * (sd.Every ?? 1), Every = sd.Every ?? 1, Next = 0, Owner = p.Id, Skill = sd, Coef = 0, Fx = sd.Fx, Color = sd.Color, Friendly = true, Follow = p.Id });
                            break;
                        }
                        fx(p.X, p.Y, sd.Toggle && sd.Radius > 0 ? sd.Radius : 1); var b = sd.Buff;
                        // Chiêu chỉ để ngưng điệu (Đoạn Thủy Tâm Pháp ngắt cầm khúc) không có tăng sức kèm theo
                        if (b == null) break;
                        var nb = b.Clone();
                        // kéo dài hỗ trợ tấn công, phòng thủ của người thi triển theo kiểu chiêu (Style1 của skills.txt), cả tăng sức tung lên đồng đội
                        nb.Id = sd.Id; nb.Name = sd.Name; nb.T = b.Dur * lk(0.03) * ThuongHai.BuffTimeK(sd, p.St); nb.Color = sd.Color;
                        // Trên lôi đài khiên nhỏ theo cùng hệ số với sát thương đối kháng (Arena.PVP_DMG)
                        nb.Shield = Tr(b.Shield) ? b.Shield.Value * Atk(p, DmgOf(sd)) * lk(0.1) * (Duel != null ? Arena.PVP_DMG : 1) : (double?)null;
                        nb.Dr = Tr(b.Dr) ? b.Dr.Value + (nw ? 0 : 0.012 * (lv - 1)) : (double?)null;
                        // Triệt tiêu ngoại công: lượng theo cấp chiêu cộng thêm theo Dẻo Dai (Gân cốt của JX2)
                        if (Tr(b.PShield)) nb.PShield = b.PShield.Value + PtsOf(p, "thechat") * (b.PShieldK ?? Skills.PSHIELD_PER_THECHAT);
                        BuffAttr(nb, sd, p); SelfBuffK(p, nb);
                        if (sd.Toggle) { nb.T = double.PositiveInfinity; nb.Drain = sd.Drain; }
                        AddBuff(p, nb);
                        // Tăng sức tung lên cả đồng đội gần (SkillDef.AllyR: Độ Nguyên Quyết)
                        if (Tr(sd.AllyR)) foreach (var al in Allies) if (al.Hp > 0 && Dist(al.X, al.Y, p.X, p.Y) <= sd.AllyR.Value) AddBuff(al, nb.Clone());
                        break;
                    }
                case "heal":
                    fx(p.X, p.Y, sd.Radius); HealPlayer(Tr(sd.HealP) ? p.St.HpMax * sd.HealP.Value : Atk(p, DmgOf(sd)) * sd.Heal.Value * lk(0.1) + p.St.HpMax * 0.08);
                    // Chiêu hồi máu không có sát thương (Coef 0, các chiêu hồi máu sinh từ JX2) thì không chạm quái, không kéo thù
                    if (co > 0) foreach (var m in around(p.X, p.Y, sd.Radius)) Hit(p, m, co, sd);
                    break;
                case "summon":
                    {
                        Pets = new List<Actor>(); fx(p.X, p.Y, 1.4);
                        for (int i = 0; i < sd.Count.Value; i++)
                        {
                            double a = i * 2.1 + p.Dir; var s = PathFind.NearestFree(Map, new Pt(p.X + JsMath.Cos(a), p.Y + JsMath.Sin(a)));
                            double sx = s?.X ?? p.X, sy = s?.Y ?? p.Y;
                            double pa = Atk(p, DmgOf(sd)) * co * (1 + p.St.DotP * 0.6); var st = CloneStats(p.St);
                            st.Patk = pa; st.Matk = pa; st.HpMax = p.St.HpMax * 0.3; st.Speed = 5; st.Leech = 0; st.Haste = 0; st.DodgeR = 300;
                            Pets.Add(new Actor { Id = nid++, Kind = "pet", Name = "Cổ trùng", Lvl = p.Lvl, X = sx, Y = sy, Px = sx, Py = sy, Dir = p.Dir, R = 0.22, Hp = st.HpMax, Mp = 0, St = st, Buffs = new List<Buff>(), State = "idle", StateT = 0, CastDur = 0, Path = new List<Pt>(), Target = 0, Look = new Look { Body = "worm", C1 = "#a6d85e", C2 = "#4c6f2a", C3 = "#f0f5b2", Scale = 1 }, AtkCd = 0, Moved = 0, Life = 25, Repath = 0 });
                        }
                        break;
                    }
            }
            // Tầng đánh lan quanh mục tiêu (SkillUp.SplashK: Tụ Lãm Càn Khôn 220% quanh mục tiêu, đẩy lùi theo tầng): mọi kẻ địch khác trong SplashR ô
            if (upNow && q.Up.SplashK > 0 && t != null)
                foreach (var m in around(t.X, t.Y, q.Up.SplashR > 0 ? q.Up.SplashR : 1.5))
                {
                    if (m == t) continue; Hit(p, m, coBase * q.Up.SplashK, sd);
                    if (q.Up.Push > 0 && m.Hp > 0 && m.Def?.Boss != true) Knock(m, m.X - t.X, m.Y - t.Y, q.Up.Push);
                }
        }
        /// <summary>Một nhịp xung kích (SkillDef.Rush): lao theo hướng đã định; true là tới nơi (hết quãng, đâm vào kẻ địch hoặc vật cản), ra đòn ngay</summary>
        bool RushStep(Actor p, double dt)
        {
            var q = pend; double step = Math.Min(q.RushLeft, q.RushV * dt), nx = p.X + q.Rx * step, ny = p.Y + q.Ry * step;
            if (Blocked(nx, ny)) { q.RushLeft = 0; return true; }
            p.X = nx; p.Y = ny; q.RushLeft -= step;
            if (!q.Hop) foreach (var m in Mobs) if (m.Hp > 0 && JsMath.Hypot(m.X - p.X, m.Y - p.Y) < m.R + Skills.RUSH_HIT) { q.RushLeft = 0; return true; }
            return q.RushLeft <= 1e-6;
        }
        /// <summary>
        /// Đặt bẫy (SkillDef.Trap). Nhắm điểm hoặc mục tiêu (aim) thì đặt đúng điểm (ax, ay), kéo về trong tầm TrapReach nếu mục tiêu đã
        /// chạy ra xa trong lúc ra đòn. Không nhắm, hoặc điểm nhắm bị chặn hay đã có bẫy, thì đặt cách người TRAP_NEAR ô: thử phía đang
        /// quay mặt trước, rồi lần lượt xoay 60 độ, bỏ chỗ bị chặn hoặc đã có bẫy; hết chỗ thì đặt dưới chân. Đủ số bẫy tối đa của chiêu
        /// thì bỏ bẫy cũ nhất
        /// </summary>
        /// <remarks>friendly false: bẫy của đấu thủ lôi đài (Game.Duel.Kit.cs) kích lên người chơi; trần số bẫy tính theo từng người đặt</remarks>
        void PlaceTrap(Actor p, SkillDef sd, double co, bool aim = false, double ax = 0, double ay = 0, bool friendly = true)
        {
            double tx = p.X, ty = p.Y; bool done = false;
            if (aim)
            {
                double dx = ax - p.X, dy = ay - p.Y, d = JsMath.Hypot(dx, dy), reach = Skills.TrapReach(sd);
                if (d > reach) { ax = p.X + dx / d * reach; ay = p.Y + dy / d * reach; }
                if (!Blocked(ax, ay) && !Zones.Exists(z => z.Trap && JsMath.Hypot(z.X - ax, z.Y - ay) < 0.7)) { tx = ax; ty = ay; done = true; }
            }
            for (int k = 0; k < 6 && !done; k++)
            {
                double a = p.Dir + k * Math.PI / 3, cx = p.X + JsMath.Cos(a) * Skills.TRAP_NEAR, cy = p.Y + JsMath.Sin(a) * Skills.TRAP_NEAR;
                if (Blocked(cx, cy) || Zones.Exists(z => z.Trap && JsMath.Hypot(z.X - cx, z.Y - cy) < 0.7)) continue;
                tx = cx; ty = cy; break;
            }
            var mine = Zones.FindAll(z => z.Trap && z.Skill.Id == sd.Id && z.Owner == p.Id);
            int max = Math.Max(1, (int)Math.Round(sd.Count ?? 1));
            for (int i = 0; i <= mine.Count - max; i++) Zones.Remove(mine[i]);
            Zones.Add(new Zone { Id = nid++, X = tx, Y = ty, R = sd.Radius, T = 0, Dur = Skills.TRAP_LIFE, Every = Skills.TRAP_STEP, Next = Skills.TRAP_ARM, Owner = p.Id, Skill = sd, Coef = co, Fx = sd.Fx, Color = sd.Color, Friendly = friendly, Trap = true });
        }
        /// <summary>Ngưng mọi điệu múa (SkillDef.Dance) của người chơi đang chạy</summary>
        void StopDance() { if (Zones.RemoveAll(z => z.Friendly && z.Skill != null && (z.Skill.Dance || z.Skill.DanceBuff)) > 0) Rev++; }
        /// <summary>Điệu múa đang múa (id chiêu), null khi không múa</summary>
        public string Dancing { get { foreach (var z in Zones) if (z.Friendly && z.Skill != null && (z.Skill.Dance || z.Skill.DanceBuff) && !z.Skill.Sit) return z.Skill.Id; return null; } }
        /// <summary>Số bẫy của chiêu này đang nằm chờ</summary>
        public int TrapsOf(string id) { int n = 0; foreach (var z in Zones) if (z.Trap && z.Skill.Id == id) n++; return n; }
        /// <summary>Bẫy với kẻ địch: có con chạm vào (trong bán kính bẫy) thì kích lên mọi con trong bán kính rồi tan; true là đã kích</summary>
        bool TrapTry(Zone z, Actor o)
        {
            // Bẫy của đấu thủ lôi đài: người chơi chạm vào thì kích lên người chơi rồi tan
            if (!z.Friendly)
            {
                var pl = Player; if (!(pl.Hp > 0) || JsMath.Hypot(pl.X - z.X, pl.Y - z.Y) >= z.R + pl.R) return false;
                Emit(new FxEvent { Fx = z.Fx, X = z.X, Y = z.Y, Dir = 0, R = z.R, Color = z.Color, Skill = z.Skill.Id, Src = o.Id });
                Hit(o, pl, z.Coef, z.Skill); return true;
            }
            var list = Mobs; bool touch = false;
            for (int i = 0; i < list.Count && !touch; i++) touch = list[i].Hp > 0 && JsMath.Hypot(list[i].X - z.X, list[i].Y - z.Y) < z.R + list[i].R;
            if (!touch) return false;
            Emit(new FxEvent { Fx = z.Fx, X = z.X, Y = z.Y, Dir = 0, R = z.R, Color = z.Color, Skill = z.Skill.Id });
            for (int i = 0; i < list.Count; i++) ZoneTry(z, o, list[i], z.Skill, z.Coef);
            return true;
        }
        void HealPlayer(double v) { var p = Player; v *= 1 + p.St.HealIn; double k = Math.Min(v, p.St.HpMax - p.Hp); if (k >= 1) { p.Hp += k; Emit(new HealEvent { X = p.X, Y = p.Y, V = Js.Round(k) }); } }
        void AddBuff(Actor a, Buff b)
        {
            // Miễn dịch trạng thái xấu (Buff.Immune): bỏ hiệu ứng xấu theo xác suất, 1 là miễn hẳn; chỉ gieo ccRng khi có miễn dịch
            if (!b.Good && b.Src != a.Id && ImmuneP(a) is double ip && ip > 0 && (ip >= 1 || ccRng.Chance(ip))) { Emit(new ResistEvent { X = a.X, Y = a.Y, Id = a.Id, Skill = b.Id }); return; }
            // Thời gian hiệu ứng xấu người khác gây: Tử Hà của người gây dài thêm, Thiên Hà của người mang ngắn đi (thọ thương là khựng theo khung, giữ nguyên)
            if (!b.Good && b.Src != a.Id && b.Id != HURT_ID) DebuffTimeK(a, b);
            // Tăng sức cùng chiêu của hai người tung khác nhau (nút Nga Mi buff, bot Nga Mi kiếm): giữ bản mạnh hơn (Game.NgaMi.cs KeepOldBuff)
            if (b.Good) for (int i = 0; i < a.Buffs.Count; i++) if (a.Buffs[i].Id == b.Id) { if (KeepOldBuff(a.Buffs[i], b)) return; break; }
            a.Buffs = a.Buffs.FindAll(x => x.Id != b.Id); a.Buffs.Add(b); if (a == Player) Rev++;
            // Tăng giới hạn sinh lực (Buff.HpMaxP) có tác dụng ngay, không chờ nhịp sau
            if (b.HpMaxP > 0 || a.HpBuffK != 1) HpBuffSync(a);
            // Bị chảy máu thì ấn đang chờ trên người (Buff.Wound: Hủ Thương ấn) tan và phát độc của nó
            if (b.Bleed == true && a.Buffs.Exists(x => x.Wound != null))
            {
                var seals = a.Buffs.FindAll(x => x.Wound != null); a.Buffs = a.Buffs.FindAll(x => x.Wound == null);
                foreach (var s in seals)
                {
                    var w = s.Wound.Clone(); w.T = w.Dur; AddBuff(a, w);
                    // ấn phát đòn theo phần sinh lực tối đa (Vẫn Thương ấn); boss nhận Skills.BOSS_HPP phần (0: không tác dụng lên boss)
                    if (w.HitHpPct > 0 && a.Hp > 0) ApplyDamage(a, a.St.HpMax * w.HitHpPct.Value * (a.Def?.Boss == true ? Skills.BOSS_HPP : 1), false, w.Src ?? 0, false);
                }
            }
        }
        /// <summary>Xác suất miễn dịch trạng thái xấu của một người (cộng các tăng sức có Immune, trần 1)</summary>
        static double ImmuneP(Actor a) { double s = 0; var bs = a.Buffs; for (int i = 0; i < bs.Count; i++) if (bs[i].Immune > 0) s += bs[i].Immune.Value; return Math.Min(1, s); }

        void Hit(Actor src, Actor dst, double coef, SkillDef sd = null)
        {
            if (dst.Hp <= 0) return;
            if (dst == Player && Qi > 0) QiBack();
            // Trúng hay trượt (docs/thiet-ke/chien-dau-jx2.md mục 3; thứ tự như hàm nhận đòn của engine SO2GameSvrD 0x5B4FD6–0x5B51F6, chủ dự án
            // chốt 30/12/2026). Mọi người đánh (người chơi, đồng đội, thú, đấu thủ lôi đài, người chơi ảo, bot chiến trường, quái) như nhau.
            // Thú, triệu hồi gieo bằng chỉ số của chủ (engine thay người đánh bằng chủ trước khi gieo); bẫy, vùng đã mang chủ sẵn
            var hs = HitOwner(src);
            // Người đánh đang tê liệt (Buff.Palsy): Jx2Combat.PALSY_LOSE phần đòn mất, không gây gì, không báo trượt; gieo palsyRng riêng, chỉ khi tê liệt
            if (hs.Buffs.Count > 0 && Palsied(hs) && palsyRng.Chance(Jx2Combat.PALSY_LOSE)) return;
            // Chiêu không gieo trúng trượt (SkillDef.UseAR false: cột UseAR = 0 của skills.txt, Toái Kim Tiễn) và mục tiêu đang ngủ thì đòn luôn
            // trúng, bỏ hẳn bước gieo (cả bùa né). Còn lại trúng theo chính xác / (chính xác + né), kẹp Jx2Combat.HIT_MIN–100% [Đ: engine tính
            // nấc theo chính xác / né, kẹp 95% hay 50%], cộng bùa né tạm thời của người bị đánh sau khi kẹp
            double miss = 0;
            if ((sd == null || sd.UseAR) && !Asleep(dst))
            {
                miss = Mod(dst, ModK.Dodge);
                // điểm né của người bị đánh cộng điểm né tạm thời (Buff.DodgePt: Tứ Linh Chiến Ý, Vô Song)
                double acc = (hs.St.AccR + Mod(hs, ModK.Acc)) * Math.Max(0, 1 + Mod(hs, ModK.AccP)), dg = Math.Max(0, dst.St.DodgeR + DodgePts(dst));
                miss += 1 - Math.Max(Jx2Combat.HIT_MIN, Math.Min(1, acc + dg > 0 ? acc / (acc + dg) : 1));
                // Bỏ qua né tránh đối phương (Stats.IgnDodge của đồ, tâm pháp; Buff.IgnDodge của tăng sức; SkillDef.IgnDodge của chiêu có yếu quyết):
                // gieo bằng dodgeRng riêng, trúng thì đòn này không thể trượt (cả bùa né); chỉ gieo khi có thể trượt và có xác suất
                if (miss > 0) { double ig = hs.St.IgnDodge + Mod(hs, ModK.IgnDodge) + (sd?.IgnDodge ?? 0); if (ig > 0 && dodgeRng.Chance(Math.Min(1, ig))) miss = 0; }
            }
            if (miss > 0 && Rng.Chance(Math.Min(Attrs.CAPS.Dodge, miss))) { Emit(new MissEvent { X = dst.X, Y = dst.Y }); if (dst.Kind == "mob") Aggro(dst, src); return; }
            SrcInfo(src, sd, out var t, out var e);
            // Huyễn Thần quyết cấp 1: mỗi đòn ngũ hành ngẫu nhiên (RNG riêng); cấp 3: một phần ngoại công tính như nội công (AtkTrans)
            double trans = 0, yin = 0;
            if (src.Buffs.Count > 0)
                foreach (var b in src.Buffs) { if (b.YinP > yin) yin = b.YinP.Value; if (b.RandElem > 0 && elemRng.Chance(Math.Min(1, b.RandElem.Value))) e = Attrs.ELEMS[(int)elemRng.Int(0, Attrs.ELEMS.Length - 1)]; if (b.AtkTrans > trans) trans = b.AtkTrans.Value; }
            // Bạo kích: phòng thủ bạo kích của người bị đánh trừ thẳng vào xác suất (engine SO2GameSvrD, mỗi điểm 1%)
            bool crit = Rng.Chance(Math.Min(Jx2Combat.CRIT_CAP, src.St.Crit + Mod(src, ModK.Crit) - dst.St.CritDef));
            // Trị số một đòn: lực đánh gieo trong [min, max − 1] × hệ số của nhịp (X% của chiêu) + phần theo thuộc tính, cộng thẳng của chiêu
            // Hệ số cộng thêm khi đánh quái (SkillDef.CoefNpc), cùng tỉ lệ nhịp với Coef của chiêu
            if (Tr(sd?.CoefNpc) && sd.Coef > 0 && dst.Kind == "mob" && (Duel == null || dst.Id != Duel.MobId)) coef += coef * sd.CoefNpc.Value / sd.Coef;
            double d = (sd?.MaxAtk == true ? AtkTop(src, t) : AtkRoll(src, t)) * coef + HitFlat(src, dst, sd);
            // Đòn bạo kích nhân CritD; giảm sát thương bạo kích của người bị đánh trừ vào phần cộng thêm, không dưới 0
            if (crit) d = Math.Floor(d * (dst.St.CritDRes > 0 ? 1 + Math.Max(0, src.St.CritD - 1 - dst.St.CritDRes) : src.St.CritD));
            // Phá Địch, Vô Cụ (engine, ngay sau bước bạo kích): × (1000 + Phá Địch − Vô Cụ) phần nghìn, kẹp Jx2Combat.DESTINY_LO–HI, ít nhất 1
            if (src.St.PhaDich > 0 || dst.St.VoCu > 0)
                d = Math.Max(1, Math.Floor(d * Math.Max(Jx2Combat.DESTINY_LO, Math.Min(Jx2Combat.DESTINY_HI, 1000 + src.St.PhaDich - dst.St.VoCu)) / 1000));
            // Đòn xung kích kế tiếp (Buff.ChargeP): đòn đầu tiên của chiêu xung kích mạnh thêm, rồi phần này mất
            if (sd?.Charge == true && src.Buffs.Count > 0) foreach (var b in src.Buffs) if (b.ChargeP > 0) { d *= 1 + b.ChargeP.Value; b.ChargeP = null; Rev++; break; }
            // Ngũ hành tương khắc (bảng JX2), rồi trừ kháng hệ của người bị đánh. Phá ngũ hành phòng ngự (Phá Ma Chú, Buff.NoElem): người bị
            // đánh coi như không thuộc tính, không tương khắc, không kháng
            if (!(dst.Buffs.Count > 0 && dst.Buffs.Exists(b => b.NoElem == true)))
            {
                // Xuyên kháng ngũ hành của Linh Thức (Stats.ResPen) trừ vào kháng hệ của người bị đánh, không hạ kháng xuống dưới 0 (kháng đã âm thì giữ)
                string de = dst.Def?.Elem ?? "vo"; double re = dst.St.Res[e]; if (src.St.ResPen > 0) re = Math.Max(Math.Min(re, 0), re - src.St.ResPen);
                double ef = Jx2Combat.Anti(e, de) * (1 - Math.Min(Attrs.CAPS.EleRes, re));
                // Huyễn Thần quyết cấp 2: một phần lực đánh tính tương khắc theo hệ âm (Buff.YinP)
                if (yin > 0) ef = ef * (1 - yin) + Jx2Combat.Anti("am", de) * yin;
                d *= ef;
            }
            // Điểm công, thủ ngũ hành (Văn Sức, docs/thiet-ke/van-suc.md mục 3, công thức VNG): Z = tổng mỗi hệ max(0, công người đánh − thủ
            // người bị đánh), sát thương nhân 1 + 0,5·Z/(Z + 100) (Z = 70 ra +20,59%); người không có điểm (quái) coi là 0. Người chơi cộng
            // trạng thái kích hoạt 2.23, 2.24 của Văn Sức đang có (VsEleAtk, VsEleDef, Game.VanSuc.cs)
            if (src.St.EleAtk != null) d *= VanSuc.EleMul(VsEleAtk(src), VsEleDef(dst));
            // Phòng thủ (đo trong JX2): floor((V − điểm × (1 − p)) × (1 − p) × k), k = 0,85 khi người bị đánh cao cấp hơn. Điểm ngoại phòng nhân
            // phần trăm riêng của ngoại (Buff.PdefP), nội phòng nhân phần trăm riêng của nội (Buff.MdefP), cả hai nhân phần trăm chung (Buff.DefP)
            double defK = 1 + Mod(dst, ModK.DefP);
            double def = (t == "noi" ? MdefPts(dst) : PdefPts(dst)) * defK;
            // phần ngoại công chuyển sang nội công: điểm phòng, tỷ lệ phòng pha theo tỉ lệ chuyển
            if (trans > 0 && t != "noi") def = def * (1 - trans) + MdefPts(dst) * defK * trans;
            // Phòng thủ khi máu thấp (Buff.LowHp, Phụ Kỳ Lệnh)
            if (dst.Buffs.Count > 0) def *= 1 + LowHpDef(dst, t);
            // Bỏ qua x% điểm phòng mỗi đòn (Buff.PtPen, Long Trảo Thủ 45% → 75%): [E] IgnorePointDefencePercent, chắc chắn, không đụng tỉ lệ phòng.
            // Người đánh người (PvpPerson cả hai bên): người đánh cao cấp hơn, từ cấp 80, người bị đánh từ cấp 75, bỏ thêm 3 × chênh cấp + 7 phần
            // trăm điểm phòng, tối đa 25%, cộng cùng phần trên như engine [E] (SO2GameSvrD 0x5c8f55–0x5c902c, Jx2Combat.LvlPtPen)
            bool pvpDef = PvpPerson(src) && PvpPerson(dst);
            double ptp = (src.Buffs.Count > 0 ? Mod(src, ModK.PtPen) : 0) + (pvpDef ? Jx2Combat.LvlPtPen(src.Lvl, dst.Lvl) : 0);
            if (ptp > 0) def *= 1 - Math.Min(1, ptp);
            // Điểm phòng hiệu lực không dưới 0 [E] (SO2GameSvrD, hàm tính sát thương 0x5c92a6–0x5c9354: max(0, điểm) sau phần bỏ qua điểm phòng):
            // điểm phòng bị trừ quá mức (Kim Tỏa Trận −360, dòng đồ pdefptdown, Tẩy Tủy Kinh, phòng thủ chung DefP âm) chỉ đưa về 0, không cộng sát thương
            if (def < 0) def = 0;
            // Người đánh người [E] (0x5c922c–0x5c9326, cả hai bên kiểu NPC 5 của người chơi): điểm phòng hiệu lực chặn tối đa 85% phần sát thương
            // trước phòng thủ (Jx2Combat.PVP_DEF_CAP), nên phòng chỉ đỡ được tối đa 85% một đòn PK. Engine chặn riêng ngoại, nội theo phần sát thương
            // từng loại; game pha điểm ngoại, nội theo tỉ lệ chuyển (Huyễn Thần quyết) nên chặn trên tổng [Đ]
            if (pvpDef && def > Jx2Combat.PVP_DEF_CAP * d) def = Jx2Combat.PVP_DEF_CAP * d;
            // Bỏ qua phòng ngự đối phương x% (dòng đồ JX2, Buff Pen của chiêu, yếu quyết): mỗi đòn có x xác suất bỏ qua hoàn toàn phòng ngự
            // của mục tiêu, điểm phòng và tỉ lệ phòng coi là 0, như engine (chủ dự án chốt 29/12/2026; trước nhân điểm phòng với 1 − x ở mọi đòn).
            // Xác suất tối đa Jx2Combat.PEN_MAX, gieo bằng penRng riêng; chiêu có SkillDef.Pen từ 1 luôn bỏ qua
            double pen = src.St.Pen + Mod(src, ModK.Pen) + (sd?.Pen ?? 0);
            // Miễn dịch phá phòng (state_ignore_ignore_defence): người bị đánh gieo riêng trước, trúng thì đòn này không bỏ qua phòng ngự
            if (pen > 0 && dst.St.IgnIgnDef > 0 && attrRng.Chance(Math.Min(1, dst.St.IgnIgnDef))) pen = 0;
            bool ignDef = pen > 0 && (sd?.Pen >= 1 || penRng.Chance(Math.Min(Jx2Combat.PEN_MAX, pen)));
            // tỉ lệ phòng của tăng sức (Buff.PdefR, MdefR: Xảo Chiến Quyết tầng 2 +100%) cộng vào tỉ lệ phòng của nhân vật, chung trần 95%.
            // Phần âm (Tu La Công −100% → −50%) chỉ hạ tỉ lệ phòng tới 0, không làm người mang nhận thêm sát thương (RateDown)
            double pR = RateDown(dst.St.PdefP, Mod(dst, ModK.PdefR)), mR = RateDown(dst.St.MdefP, Mod(dst, ModK.MdefR));
            double dp = Math.Min(0.95, t == "noi" ? mR : trans > 0 ? pR * (1 - trans) + mR * trans : pR);
            // Phá phòng (SkillDef.DefAdd): sát thương nhân thêm theo số phần trăm tỷ lệ phòng của mục tiêu
            if (Tr(sd?.DefAdd)) d *= 1 + sd.DefAdd.Value * dp * 100;
            // Đòn bỏ qua phòng ngự: không trừ điểm phòng, không giảm theo tỷ lệ phòng
            if (ignDef) { def = 0; dp = 0; }
            d = Math.Floor((d - def * (1 - dp)) * (1 - dp) * (dst.Lvl > src.Lvl ? Jx2Combat.LVL_K : 1));
            d = Math.Max(1, d);
            // Sát thương theo % sinh lực tối đa của mục tiêu chỉ khi đánh người (SkillDef.HpPct; quái nhận FlatNpc như JX2)
            if (Tr(sd?.HpPct) && (dst.Kind != "mob" || (Duel != null && dst.Id == Duel.MobId))) d += sd.HpPct.Value * dst.St.HpMax;
            d *= 1 - Math.Min(0.7, dst.St.Dr + Mod(dst, ModK.Dr));
            // Lôi đài: đòn giữa người chơi và đấu thủ nhân Arena.PVP_DMG, áp như nhau cho cả hai chiều; pvk là hệ số đó, độc của đòn dùng lại
            bool pvp = Duel != null && ((src == Player && dst.Id == Duel.MobId) || (dst == Player && src.Id == Duel.MobId)); double pvk = 1;
            if (pvp) d *= pvk = Arena.PVP_DMG;
            // PK với bot giang hồ: đòn giữa người chơi và bot nhân GiangHo.PK_DMG ở cả hai chiều
            else if (Pcs.Count > 0 && ((src == Player && dst.Kind == "pc") || (dst == Player && src.Kind == "pc"))) { pvp = true; d *= pvk = GiangHo.PK_DMG; }
            // Chiến trường: đòn giữa người với người (người chơi, đồng đội, bot địch) nhân ChienTruong.PVP_DMG (chien-truong.md mục 9)
            else if (Bf != null && BfPerson(src) && BfPerson(dst)) { pvp = true; d *= pvk = ChienTruong.PVP_DMG; }
            // Tăng sát thương lên quái (Thích Cốt Ấn của Minh Giáo, Stats.NpcP), không áp lên đấu thủ lôi đài; người chơi ảo (đồng đội, bot giang hồ,
            // bot chiến trường) cũng có như người chơi (02/01/2027), thú của bot thì không
            else if (dst.Kind == "mob" && (src == Player || (src.Kind == "ally" || src.Kind == "pc" || src.Kind == "bf") && !IsPkPet(src))) d *= 1 + src.St.NpcP;
            // Hộ giáp (Stats.PArmor, MArmor) trừ thẳng điểm ở đòn giữa người với người, sau phần xuyên giáp trên người bị đánh (Buff.ArmorDec)
            if (pvp) { double ar = (t == "noi" ? dst.St.MArmor : dst.St.PArmor) - Mod(dst, ModK.ArmorDec); if (ar > 0) d = Math.Max(1, d - ar); }
            // Xác suất giảm nửa sát thương nhận (dòng đồ JX2, Buff HalfDmg), trừ phần bỏ qua của người đánh (Stats.IgnHalf); chỉ gieo attrRng khi có xác suất
            double half = dst.St.HalfDmg + Mod(dst, ModK.HalfDmg) - src.St.IgnHalf;
            if (half > 0 && attrRng.Chance(Math.Min(0.75, half))) d *= 0.5;
            // Triệt tiêu sát thương ngoại công (Vô Tướng Thần Công, Buff.PShield), nội công (Vạn Tướng Thần Công, Buff.MShield): trừ thẳng
            if (dst.Buffs.Count > 0) d = AbsorbP(dst, d, t == "noi");
            // Chiêu đánh mục tiêu cao cấp hơn: phần sát thương chỉ có hiệu lực theo xác suất chênh cấp của JX2 (đòn vẫn trúng, không trừ máu)
            if (sd != null && src.Kind != "mob" && dst.Lvl > src.Lvl && !lvRng.Chance(Math.Max(0, 1 - Jx2Combat.LVL_PROB * (dst.Lvl - src.Lvl)))) d = 0;
            ApplyDamage(dst, d, crit, src.Id, false);
            // Bị đánh trúng: ngồi vận công (Buff.HurtDel: Bổ Kim, Bổ Thạch) tan; Triêm Y, Tứ Linh (Buff.KnockHurt) gieo đẩy lùi kẻ đánh
            if (dst.Buffs.Count > 0 && src != dst) HurtBuffs(src, dst, d);
            // Người chơi ảo đang PK ghi sát thương đã gây, đã nhận (đồ sát ước thế trận theo nhịp mất máu hai bên, Game.GiangHo.DoSat.cs)
            if (d > 0 && pkMinds.Count > 0) { if (PkOf(src) is PkMind ko && ko.Body != null) ko.DmgOut += d; if (PkOf(dst) is PkMind ki && ki.Body != null) ki.DmgIn += d; }
            if (d > 0 && dst.Hp > 0) Hurt(src, dst, sd);
            // Đang tấu cầm khúc mà trúng đòn: Skills.SONG_BREAK xác suất gãy khúc (luật JX2; RNG riêng songRng)
            if (dst == Player && d > 0 && Playing != null && songRng.Chance(Skills.SONG_BREAK)) { Log("Trúng đòn, khúc đàn bị ngắt.", "info"); StopSong(); }
            // Người chơi ảo đang tấu khúc trúng đòn cũng có SONG_BREAK xác suất gãy khúc (RNG riêng của nó)
            else if (d > 0 && pkMinds.Count > 0 && PkOf(dst) is PkMind ksg && ksg.Song != null && ksg.Rng.Chance(Skills.SONG_BREAK)) PkSongStop(dst, ksg);
            // Phản đòn: trả lại phần sát thương vừa nhận cho người đánh (không phản lại phản đòn: ApplyDamage không gọi Hit)
            double thorns = dst.St.Thorns + Mod(dst, ModK.Thorns);
            // Chiêu bỏ qua phản đòn (SkillDef.ThornsIgnore: Xả Thân Quyết, Ngọc Long Xuyên Nguyệt Quyết)
            if (Tr(sd?.ThornsIgnore)) thorns *= 1 - Math.Min(1, sd.ThornsIgnore.Value);
            if (thorns > 0 && d > 0 && src != dst && src.Hp > 0) ApplyDamage(src, d * Math.Min(0.8, thorns), false, dst.Id, false);
            // Trong trận lôi đài đồ không mòn (và không gọi wearRng, để chuỗi mòn đồ ngoài trận không đổi)
            if (Duel != null) { }
            // Vũ khí xét mòn nhiều nhất một lần mỗi Economy.WEAPON_WEAR_GAP giây (chủ dự án 26/12/2026: 3 giây, 100 độ bền chịu quá 8 giờ luyện công)
            else if (src == Player) { if (C.Clock - wpnWearAt >= Economy.WEAPON_WEAR_GAP) { wpnWearAt = C.Clock; Wear("weapon", Economy.REPAIR.WeaponWear); } }
            else if (dst == Player) { Wear(wearRng.Pick(WORN), Economy.REPAIR.ArmorWear); MountHit(); }
            if (src == Player)
            {
                if (Tr(src.St.Leech)) src.Hp = Math.Min(src.St.HpMax, src.Hp + d * src.St.Leech);
                if (src.St.ManaLeech > 0) GainMp(src, d * src.St.ManaLeech);
                if (Tr(sd?.Heal) && sd.Kind == "bolt") HealPlayer(d * sd.Heal.Value);
            }
            // Hiệu ứng xấu có xác suất: đòn đang ra gieo một lần mỗi lần tung (pend.Proc); đạn, vùng còn lại sau khi đòn đã dứt (hoặc khi
            // đang ra chiêu khác) thì gieo mỗi lần trúng bằng procRng (cầm khúc, vũ đạo, bẫy của JX2 gieo mỗi nhịp)
            // Người chơi ảo tấu khúc: hiệu ứng có xác suất gieo từng nhịp như khúc của người chơi (RNG riêng của nó)
            // Tỉ lệ gây hiệu ứng nhân thêm Linh Thức của người tung (ProcP), như nhau cho người chơi, người chơi ảo, đồng đội
            bool proc = !Tr(sd?.Debuff?.Chance) || (src != Player ? !(sd.Sit && PkOf(src) is PkMind kp) || kp.Rng.Chance(Math.Min(1, ProcP(src, sd.Debuff.Chance.Value)))
                : (pend != null && pend.Sd.Id == sd.Id ? pend.Proc : procRng.Chance(ProcP(src, sd.Debuff.Chance.Value))));
            if (sd?.Debuff != null && dst.Hp > 0 && proc) PutDebuff(src, dst, sd, sd.Debuff, sd.Id, pvk);
            // Hiệu ứng xấu thứ hai có xác suất riêng (SkillDef.Debuff2: ngủ của Tĩnh Dạ Tư, chảy máu của Phong Cổ), gieo mỗi lần trúng bằng ccRng
            if (sd?.Debuff2 != null && dst.Hp > 0 && (!Tr(sd.Debuff2.Chance) ? sd.Debuff2.Chance == null : ccRng.Chance(Math.Min(1, ProcP(src, sd.Debuff2.Chance.Value)))))
                PutDebuff(src, dst, sd, sd.Debuff2, sd.Id + "+", pvk);
            // Hiệu ứng kích hoạt (dòng đồ, châu, chiêu khai báo Procs): người chơi đánh trúng đối thủ, hoặc đối thủ đánh trúng người chơi; đối
            // thủ là quái, đấu thủ lôi đài, bot giang hồ khi PK, người phe địch ở chiến trường (chủ dự án chốt 25/12/2026: kích hoạt cả khi PK)
            if (procs.Count > 0 || (Player.Buffs.Count > 0 && Player.Buffs.Exists(b => b.Procs != null)))
            {
                if (src == Player && ProcFoe(dst)) GearProcs(dst, t, "hit");
                else if (dst == Player && ProcFoe(src)) GearProcs(src, t, "hurt");
            }
            // Dòng kích hoạt của đồ người chơi ảo, đồng đội, bot chiến trường, đấu thủ lôi đài mặc (chủ dự án chốt 29/12/2026: cơ chế như nhau
            // mọi phe; Game.ActorProcs.cs, RNG riêng từng người): nó đánh trúng ai hay bị ai đánh trúng, kể cả người chơi
            if (src != dst)
            {
                if (src != Player) ActorProcHit(src, dst, t, "hit");
                if (dst != Player && dst.Hp > 0) ActorProcHit(dst, src, t, "hurt");
            }
            // Dòng kích hoạt của Văn Sức (2.23 bị đánh trúng, 2.24 đánh trúng; special_state_config, RNG riêng): cùng luật đối thủ với dòng đồ
            // (ProcFoe), kích cả khi PK
            if (src == Player || dst == Player) VsTrigHit(src, dst);
            // Hiệu ứng "tấn công có tỷ lệ" của huyệt Kinh mạch đã mở (Game.KinhMach.Trig.cs, RNG riêng, chỉ gieo khi có huyệt)
            if (src == Player) KmTrigHit(src, dst, t);
            // Buff có hiệu ứng khi bị đánh (Túy Mộng Ngâm, Phồn Hoa Mậu): người chơi bị quái đánh trúng
            if (dst == Player && src.Kind == "mob" && !pvp && dst.Buffs.Count > 0) BuffHurt(src, t);
            // Hiệu ứng của yếu quyết đang khảm (Game.Jue.cs JueHits): người chơi, người chơi ảo đánh trúng hay bị đánh trúng, kể cả khi PK
            if (src != dst && (jueProcs.Count > 0 || pkMinds.Count > 0)) JueHits(src, dst, t, sd?.Id);
            if (src == Player && src.St.Spatter > 0 && !spattering && sd != null && ThuongHai.Spatters(sd.Id)) Spatter(src, dst, coef, sd);
        }
        /// <summary>
        /// Tỉ lệ phòng gốc r cộng phần của tăng sức m: phần âm (JX2 state_*_parmor_poi_dec của tăng sức, Tu La Công) không hạ tỉ lệ xuống dưới 0
        /// (gốc đã âm thì giữ gốc), vì engine ghi là "% giảm sát thương trực tiếp"
        /// </summary>
        static double RateDown(double r, double m) => m >= 0 ? r + m : Math.Max(Math.Min(r, 0), r + m);
        /// <summary>
        /// Điểm ngoại phòng, nội phòng của a trước phần trăm chung DefP: điểm cộng điểm của tăng sức (Buff.Pdef, Mdef), nhân phần trăm riêng
        /// (Buff.PdefP, MdefP; phần âm của dòng kích hoạt giảm phòng cộng dồn không hạ hệ số dưới 0). Không dưới 0 [E]: engine kẹp riêng điểm
        /// ngoại phòng, nội phòng ở 0 (SO2GameSvrD), nên điểm trừ quá mức (Buff.Pdef âm) không thành phòng âm
        /// </summary>
        double PdefPts(Actor a) => Math.Max(0, (a.St.Pdef + Mod(a, ModK.Pdef)) * Math.Max(0, 1 + Mod(a, ModK.PdefP)));
        double MdefPts(Actor a) => Math.Max(0, (a.St.Mdef + Mod(a, ModK.Mdef)) * Math.Max(0, 1 + Mod(a, ModK.MdefP)));
        /// <summary>Đối thủ của người chơi mà hiệu ứng kích hoạt gieo lên được: quái (cả đấu thủ lôi đài), bot giang hồ, người ở chiến trường</summary>
        static bool ProcFoe(Actor a) => a.Kind == "mob" || a.Kind == "pc" || a.Kind == "bf";
        /// <summary>
        /// "Người chơi" theo nghĩa của engine khi xét phòng thủ người đánh người (kiểu NPC 5, cờ 0x200 gán ở AddPlayer của SO2GameSvrD): người
        /// chơi, đồng đội, người chơi ảo giang hồ hiện thân, bot chiến trường và Quần Hùng, đấu thủ lôi đài. Thú, quái, boss, NPC chiến trường
        /// không tính [Đ]
        /// </summary>
        bool PvpPerson(Actor a) => a.Kind == "player" || a.Kind == "ally" || a.Kind == "pc" || a.Kind == "bf" || IsDuelFoe(a);
        /// <summary>Id tăng sức xấu của thọ thương (chặn hành động như choáng, không qua kháng khống chế)</summary>
        public const string HURT_ID = "hurt";
        /// <summary>RNG riêng của thọ thương (tạo lúc cần lần đầu theo đồng hồ nhân vật, tất định trong sim), không lệch chuỗi chiến đấu</summary>
        Rng hurtRng => hurtRngV ??= new Rng(Js.ToInt32(C.Clock * 1000) ^ 0x3c6ef372);
        Rng hurtRngV;
        /// <summary>RNG riêng của bỏ qua phòng ngự (tạo lúc cần lần đầu theo đồng hồ nhân vật, tất định trong sim), không lệch chuỗi chiến đấu</summary>
        Rng penRng => penRngV ??= new Rng(Js.ToInt32(C.Clock * 1000) ^ 0x2a9f1c47);
        Rng penRngV;
        /// <summary>RNG riêng của bỏ qua né tránh (tạo lúc cần lần đầu theo đồng hồ nhân vật, tất định trong sim), không lệch chuỗi chiến đấu</summary>
        Rng dodgeRng => dodgeRngV ??= new Rng(Js.ToInt32(C.Clock * 1000) ^ 0x6d2b79f5);
        Rng dodgeRngV;
        /// <summary>RNG riêng của tê liệt mất đòn (Jx2Combat.PALSY_LOSE; tạo lúc cần lần đầu theo đồng hồ nhân vật, tất định trong sim), không lệch chuỗi chiến đấu</summary>
        Rng palsyRng => palsyRngV ??= new Rng(Js.ToInt32(C.Clock * 1000) ^ 0x1b873593);
        Rng palsyRngV;
        /// <summary>
        /// Người đánh khi gieo trúng trượt (Game.Hit): thú của người chơi (Linh Điêu, Cổ trùng ở Pets) lấy người chơi, Cổ trùng của người chơi ảo,
        /// đấu thủ lấy người gọi nó, như engine SO2GameSvrD thay NPC thú, bẫy, triệu hồi bằng chủ trước khi gieo (0x5B4747–0x5B4823); bẫy, vùng,
        /// đạn đã mang chủ làm người đánh. Còn lại là chính src
        /// </summary>
        Actor HitOwner(Actor src)
        {
            if (src.Kind == "pet") return Player;
            if (pkPets.Count > 0 && pkPets.Contains(src.Id))
                foreach (var kv in pkMinds) if (kv.Value.Pets.Contains(src.Id)) return Actor(kv.Key) ?? src;
            return src;
        }
        /// <summary>Đang tê liệt (tăng sức xấu có Buff.Palsy)</summary>
        static bool Palsied(Actor a)
        {
            var bs = a.Buffs; for (int i = 0; i < bs.Count; i++) if (bs[i].Palsy == true && !bs[i].Good) return true;
            return false;
        }
        /// <summary>Đang ngủ: tăng sức xấu có Buff.Sleep còn khóa hành động (Stun; ngủ bị kháng thì Stun đã bỏ, không tính)</summary>
        static bool Asleep(Actor a)
        {
            var bs = a.Buffs; for (int i = 0; i < bs.Count; i++) if (bs[i].Sleep == true && bs[i].Stun == true && !bs[i].Good) return true;
            return false;
        }
        /// <summary>
        /// Thọ thương (engine SO2GameSvrD DoHurt, chủ dự án chốt làm theo server 25/12/2026): đòn của chiêu có cột Retrusive (đòn thường, chiêu
        /// trong Jx2Combat.Retrusive; quái đánh gần không có chiêu) có Jx2Combat.HURT_P xác suất (cộng phần tăng của chiêu và Stats.RetrRate
        /// của người đánh) làm người bị đánh
        /// khựng gốc × (1 + trì hoãn của chiêu − giảm thời gian trúng thương) khung: không đi, không ra chiêu, chiêu đang niệm của người chơi bị
        /// ngắt. Đang thọ thương, hay người chơi đang ở pha sau của chiêu (đòn đã ra), thì không. RNG riêng hurtRng
        /// </summary>
        void Hurt(Actor src, Actor dst, SkillDef sd)
        {
            if (!(dst.St.Recover > 0) || dst.Kind == "beast") return;
            if (sd != null ? !Jx2Combat.Retrusive(sd.Id) : src.Kind != "mob" || src.Def?.Proj != null) return;
            double rate = 0, delay = 0;
            if (sd != null && Jx2Combat.HURT_SKILL.TryGetValue(sd.Id, out var hs))
            {
                int lv = src == Player ? Math.Max(1, (int)C.Skills[sd.Id]) : 1;
                rate = hs.Rate / 100; delay = (hs.Lo + (hs.Hi - hs.Lo) * (Math.Min(hs.Max, lv) - 1) / Math.Max(1, hs.Max - 1)) / 100;
            }
            double k = 1 + delay - dst.St.FastRec - SkillFastRec(dst); if (k <= 0) return;
            for (int i = 0; i < dst.Buffs.Count; i++) if (dst.Buffs[i].Id == HURT_ID) return;
            if (dst == Player && Player.State == "cast" && pend != null && pend.Fired) return;
            if (!hurtRng.Chance(Math.Min(1, Jx2Combat.HURT_P + rate + src.St.RetrRate))) return;
            double t = dst.St.Recover * k / Jx2Combat.FPS;
            if (dst == Player && Player.State == "cast") { pend = null; Player.State = "idle"; Player.StateT = 0; }
            AddBuff(dst, new Buff { Id = HURT_ID, Name = "Thọ thương", T = t, Dur = t, Stun = true, Good = false, Src = src.Id });
        }
        /// <summary>Giảm thời gian trúng thương từ chiêu của người chơi (Jx2Combat.FAST_REC_SKILL): tăng sức đang mang, tâm pháp đã học</summary>
        double SkillFastRec(Actor a)
        {
            if (a != Player) return 0;
            double s = 0;
            foreach (var kv in Jx2Combat.FAST_REC_SKILL)
            {
                double lv = C.Skills[kv.Key]; var sd = Skills.SKILL[kv.Key]; if (!(lv > 0) || sd == null) continue;
                bool on = sd.Kind == "passive" ? Skills.InUse(sd, C.Sect, C.Branch) : a.Buffs.Exists(b => b.Id == kv.Key);
                double mx = sd.Max ?? 1; if (on) s += (kv.Value.Lo + (kv.Value.Hi - kv.Value.Lo) * (Math.Min(mx, lv) - 1) / Math.Max(1, mx - 1)) / 100;
            }
            return s;
        }
        /// <summary>Đang đánh lan của tấn công phạm vi (đòn lan không lan tiếp)</summary>
        bool spattering;
        /// <summary>
        /// Tấn công phạm vi (state_spatter, engine SO2GameSvrD): chiêu Type 0 của người có x (Stats.Spatter) nới vùng sát thương thêm
        /// Jx2Combat.SPATTER_R ô quanh mục tiêu; kẻ địch cách mục tiêu d ô (Manhattan, ít nhất 1) nhận 1 − d × (1 − x) phần sát thương của đòn
        /// (x là phần giữ lại mỗi ô, không phải xác suất; không gieo RNG)
        /// </summary>
        void Spatter(Actor src, Actor dst, double coef, SkillDef sd)
        {
            double x = Math.Min(1, src.St.Spatter); spattering = true;
            foreach (var m in Mobs.ToArray())
            {
                if (m == dst || m.Hp <= 0) continue;
                double dd = Math.Abs(m.X - dst.X) + Math.Abs(m.Y - dst.Y); if (dd > Jx2Combat.SPATTER_R + m.R) continue;
                double k = 1 - Math.Max(1, Math.Round(dd)) * (1 - x);
                if (k > 0) Hit(src, m, coef * k, sd);
            }
            spattering = false;
        }
        /// <summary>
        /// Gắn hiệu ứng xấu db của chiêu sd từ src lên dst với Id id: boss miễn choáng, định thân, ngủ, làm chậm còn 40%; độc mỗi giây tính theo
        /// lực đánh, tiềm năng (DpsK) và điểm cố định (DpsFlat) của người tung lúc gắn; hiệu ứng theo tiềm năng (DebuffK); ấn (Wound) tính
        /// sẵn độc của nó; kháng khống chế của dst
        /// </summary>
        /// <summary>
        /// Xác suất gây hiệu ứng xấu của chiêu sau Linh Thức của người tung (Stats.EffHit, docs/thiet-ke/tiem-nang.md mục 9): nhân 1 + EffHit, kẹp 1;
        /// người không có Linh Thức thì giữ nguyên số (chuỗi RNG không đổi)
        /// </summary>
        static double ProcP(Actor src, double p) => src?.St != null && src.St.EffHit > 0 ? Math.Min(1, p * (1 + src.St.EffHit)) : p;
        /// <summary>
        /// Hệ số thời gian hiệu ứng xấu src gắn lên dst: 1 + kéo dài của Linh Thức người tung − rút ngắn của Ý Chí người chịu (Stats.EffDur, CcDur;
        /// khắc nhau), không dưới Attrs.DUR_K_MIN
        /// </summary>
        static double DebuffDurK(Actor src, Actor dst)
        {
            double up = src?.St?.EffDur ?? 0, down = dst?.St?.CcDur ?? 0;
            return up == 0 && down == 0 ? 1 : Math.Max(Attrs.DUR_K_MIN, 1 + up - down);
        }
        void PutDebuff(Actor src, Actor dst, SkillDef sd, Buff db, string id, double pvk)
        {
            double lv = SkillLv(sd.Id); bool bossy = dst.Def?.Boss == true;
            if (bossy && src == Player && (db.Stun == true || db.Root == true)) Emit(new ResistEvent { X = dst.X, Y = dst.Y, Id = dst.Id, Skill = sd.Id });
            var nb = db.Clone();
            nb.Id = id; nb.Name = sd.Name; nb.T = db.Dur; nb.Src = src.Id; nb.Color = sd.Color; nb.Chance = null;
            // Linh Thức của người tung kéo dài, Ý Chí của người chịu rút ngắn thời gian hiệu ứng xấu (DebuffDurK); cả hai 0 thì giữ nguyên số
            double dk = DebuffDurK(src, dst); if (dk != 1) { nb.Dur = db.Dur * dk; nb.T = nb.Dur; }
            nb.Stun = bossy ? false : db.Stun; nb.Root = bossy ? false : db.Root; nb.Sleep = bossy ? false : db.Sleep; nb.Silence = bossy ? false : db.Silence;
            nb.Palsy = bossy ? false : db.Palsy;
            nb.Slow = bossy ? (db.Slow ?? 0) * 0.4 : db.Slow; nb.AtkSlow = bossy && Tr(db.AtkSlow) ? db.AtkSlow.Value * 0.4 : db.AtkSlow;
            bool npc = dst.Kind == "mob" && (Duel == null || dst.Id != Duel.MobId);
            nb.Dps = DotOf(src, sd, db, lv, pvk, npc); nb.Tick = 0.5;
            // Ấn chờ (Wound): hiệu ứng theo tiềm năng thuộc về ấn khi phát, ấn đang chờ thì không tự làm chậm, giảm phòng
            if (sd.DebuffK != null && db.Wound == null) DebuffAttr(nb, sd.DebuffK, src, bossy);
            if (db.Wound != null)
            {
                var w = db.Wound.Clone(); w.Id = sd.Id + ":thuong"; w.Name = sd.Name; w.T = w.Dur; w.Src = src.Id; w.Color = sd.Color; w.Good = false;
                if (sd.DebuffK != null) DebuffAttr(w, sd.DebuffK, src, bossy);
                w.Dps = DotOf(src, sd, db.Wound, lv, pvk, npc); w.Tick = 0.5; nb.Wound = w;
            }
            if (!bossy) CcResist(dst, nb, sd, src);
            // mất máu mỗi lần tự ra đòn theo lực đánh người tung lúc gắn (Thi Cổ 30% → 110%)
            if (Tr(nb.CastHurtAtk)) nb.CastHurtFlat = (nb.CastHurtFlat ?? 0) + Math.Floor(nb.CastHurtAtk.Value * Atk(src, DmgOf(sd)));
            // lưới nhốt quanh chỗ đứng lúc dính, độ bền cộng phần Sức mạnh của người đặt bẫy
            if (nb.Root == true && Tr(nb.Cage)) { nb.CageX = dst.X; nb.CageY = dst.Y; nb.CageHp = (nb.CageHp ?? 0) + (nb.CageHpK ?? 0) * PtsOf(src, "coluc"); nb.CageT = 0; }
            AddBuff(dst, nb);
        }
        /// <summary>
        /// Độc mỗi giây của hiệu ứng xấu db (phần theo lực đánh, theo tiềm năng của chiêu, điểm cố định; lên quái nhân thêm DpsNpcK); null khi
        /// db không có độc; pvk là hệ số đòn giữa người với người của đòn gây độc (lôi đài, PK, chiến trường), 1 khi đánh quái
        /// </summary>
        double? DotOf(Actor src, SkillDef sd, Buff db, double lv, double pvk, bool npc)
        {
            if (!Tr(db.Dps) && !Tr(db.DpsFlat)) return null;
            return ((db.Dps ?? 0) * Atk(src, DmgOf(sd)) + AttrBonus(src, sd.DpsK) + (db.DpsFlat ?? 0)) * (Skills.IsNew(sd) ? 1 : 1 + 0.1 * (lv - 1)) * (1 + src.St.DotP) * pvk
                * (npc ? 1 + (db.DpsNpcK ?? 0) : 1);
        }
        /// <summary>
        /// Hiệu ứng xấu theo tiềm năng của người tung (SkillDef.DebuffK): "&lt;trường&gt;.&lt;tiềm năng&gt;" cộng mỗi điểm tiềm năng, "&lt;trường&gt;.cap" kẹp
        /// trị tuyệt đối; boss nhận 40% phần làm chậm như hiệu ứng khác
        /// </summary>
        static void DebuffAttr(Buff nb, JsMap<double> k, Actor src, bool bossy)
        {
            if (src?.St?.Pts == null) return;
            foreach (var kv in k)
            {
                int dot = kv.Key.IndexOf('.'); if (dot < 0) continue;
                string f = kv.Key.Substring(0, dot), a = kv.Key.Substring(dot + 1); int i = Array.IndexOf(Attrs.ATTR_IDS, a);
                if (i < 0 || i >= src.St.Pts.Length) continue;
                double add = kv.Value * src.St.Pts[i] * (bossy && (f == "Slow" || f == "AtkSlow") ? 0.4 : 1);
                double cap = k.TryGet(f + ".cap", out var c) ? c : double.MaxValue;
                double Cl(double? cur) { double x = (cur ?? 0) + add; return Math.Sign(x) * Math.Min(Math.Abs(x), cap); }
                switch (f)
                {
                    case "DefP": nb.DefP = Cl(nb.DefP); break; case "AtkP": nb.AtkP = Cl(nb.AtkP); break; case "AccP": nb.AccP = Cl(nb.AccP); break;
                    // giảm phòng thủ trang bị theo tiềm năng đúng loại (state_*_parmor_per_dec: ngoại PdefP, nội MdefP; 29/12/2026)
                    case "PdefP": nb.PdefP = Cl(nb.PdefP); break; case "MdefP": nb.MdefP = Cl(nb.MdefP); break;
                    case "Acc": nb.Acc = Cl(nb.Acc); break; case "Slow": nb.Slow = Cl(nb.Slow); break; case "AtkSlow": nb.AtkSlow = Cl(nb.AtkSlow); break;
                    case "CastHurt": nb.CastHurt = Cl(nb.CastHurt); break; case "HitHpPct": nb.HitHpPct = Cl(nb.HitHpPct); break;
                }
            }
        }
        /** Mòn đồ: mất 1 độ bền với xác suất p; về 0 thì món đồ mất tác dụng */
        void Wear(string slot, double p)
        {
            var it = C.Equip[slot]; if (it == null || it.Dur <= 0 || !wearRng.Chance(p)) return;
            it.Dur--;
            if (it.Dur == 0) { Log(Items.ItemName(it) + " đã hỏng, mất hết tác dụng. Về thợ rèn sửa.", "bad"); Refresh(); }
            else if (it.Dur == Math.Floor(it.DurMax * 0.2)) Rev++;
        }
        void Aggro(Actor m, Actor src)
        {
            if (Tr(m.Target) || m.Returning == true) return;
            // Linh Điêu không bị đánh: quái bị Điêu đánh thì nhắm người chơi
            if (src.Kind == "pet" && src.Name == Skills.PET_NAME) src = Player;
            m.Target = src.Id;
            foreach (var o in Mobs) if (o != m && o.Camp.HasValue && o.Camp == m.Camp && !Tr(o.Target) && o.Hp > 0 && Dist(o.X, o.Y, m.X, m.Y) < 2.2) o.Target = src.Id;
        }

        bool linking;
        /// <summary>Chia sát thương v của a theo liên kết sinh lực lớn nhất a đang mang; trả phần a còn phải nhận</summary>
        double LinkShare(Actor a, double v, bool crit, double src, bool dot)
        {
            Buff lk = null; foreach (var b in a.Buffs) if (b.LinkP > 0 && b.T > 0 && (lk == null || b.LinkP > lk.LinkP)) lk = b;
            if (lk == null) return v;
            double r = lk.LinkR ?? 5; var to = new List<Actor>();
            if (a != Player && Player.Hp > 0 && Dist(Player.X, Player.Y, a.X, a.Y) <= r) to.Add(Player);
            foreach (var al in Allies) if (al != a && al.Hp > 0 && Dist(al.X, al.Y, a.X, a.Y) <= r) to.Add(al);
            if (to.Count == 0) return v;
            double share = v * Math.Min(1, lk.LinkP.Value), each = share / to.Count;
            linking = true; try { foreach (var x in to) ApplyDamage(x, each, crit, src, dot); } finally { linking = false; }
            return v - share;
        }
        /// <summary>
        /// Thời gian ra đòn của actor a với chiêu sd: đòn thường (hồi chiêu 0, đòn thường thay thế) chia 1 + tốc đánh (Stats.Haste: Thân pháp,
        /// Linh hoạt, state_attack_speed_add), chiêu khác chia 1 + tốc thi triển (Stats.Burst: state_burst_enhance_rate), kẹp chung trần; chiêu
        /// tụ khí và chiêu NoHaste không đổi. Chủ dự án chốt 24/12/2026: tiềm năng không ảnh hưởng tốc xuất chiêu ở mọi phái
        /// </summary>
        double CastDur(Actor a, SkillDef sd)
        {
            if (sd.Gather || sd.NoHaste) return sd.Cast;
            bool basic = sd.BasicSub || !(sd.Cd > 0);
            return sd.Cast / (1 + HasteNow(a, basic));
        }
        /// <summary>Tốc đánh (basic) hoặc tốc xuất chiêu đang có: chỉ số cộng buff đang chạy (Liên Hoa…), kẹp trần như CastDur; bảng Nhân vật đọc số này</summary>
        public double HasteNow(Actor a, bool basic) =>
            Math.Min(Attrs.CAPS.Haste, Math.Max(0, basic ? a.St.Haste + Mod(a, ModK.Haste) : a.St.Burst + Mod(a, ModK.Burst)));
        /// <summary>
        /// Chỉ số đang có của actor cho bảng Nhân vật: bản sao St cộng buff đang chạy theo đúng công thức combat (Atk, Hit, CastDur, tốc chạy):
        /// công cộng điểm rồi nhân phần trăm, phòng, chí mạng, chính xác, điểm né tạm thời, tốc đánh, tốc xuất chiêu, tốc chạy, giảm sát thương,
        /// hồi nội lực. Tỉ lệ né tạm thời (bùa né) cộng riêng vào tỉ lệ trượt, xem MissBuff
        /// </summary>
        public Stats StNow(Actor a)
        {
            var s = a.St.Clone();
            double dmg = Mod(a, ModK.Dmg), atk = 1 + Mod(a, ModK.AtkP), defP = 1 + Mod(a, ModK.DefP);
            double A(double v) => Math.Floor((v + dmg) * atk);
            s.PatkMin = A(s.PatkMin); s.PatkMax = A(s.PatkMax); s.MatkMin = A(s.MatkMin); s.MatkMax = A(s.MatkMax);
            s.Patk = (s.Patk + dmg) * atk; s.Matk = (s.Matk + dmg) * atk;
            // điểm phòng hiệu lực không dưới 0 như Hit
            s.Pdef = Math.Max(0, PdefPts(a) * defP); s.Mdef = Math.Max(0, MdefPts(a) * defP);
            s.Crit = Math.Min(Jx2Combat.CRIT_CAP, s.Crit + Mod(a, ModK.Crit));
            s.AccR = (s.AccR + Mod(a, ModK.Acc)) * Math.Max(0, 1 + Mod(a, ModK.AccP));
            s.DodgeR += DodgePts(a);
            s.Haste = HasteNow(a, true); s.Burst = HasteNow(a, false);
            s.Speed *= 1 + Mod(a, ModK.Speed);
            s.Dr = Math.Min(0.7, s.Dr + Mod(a, ModK.Dr));
            s.MpRegen += s.MpMax * MpIn(a, Mod(a, ModK.MpRegenP));
            return s;
        }
        /// <summary>Tỉ lệ trượt cộng thêm từ bùa né tạm thời đang chạy (Buff.Dodge), cộng thẳng vào tỉ lệ trượt như Hit</summary>
        public double MissBuff(Actor a) => Mod(a, ModK.Dodge);
        void ApplyDamage(Actor a, double v, bool crit, double src, bool dot)
        {
            if (a.Hp <= 0) return; var p = Player;
            // Hộp, rương quanh xác boss thế giới là vật, không nhận đòn
            if (Wb != null && WbIsBox(a)) return;
            // Túi cao thủ quanh xác boss sư môn cũng là vật
            if (Bsm != null && BsmIsChest(a)) return;
            // Bảo rương quanh Boss Hoàng Kim cũng là vật
            if (HkIsBox(a)) return;
            // Linh Điêu không bị đánh (chủ dự án 24/12/2026 theo bản 2009); đang vô địch (Buff.Inv) thì không nhận sát thương
            if (a.Kind == "pet" && a.Name == Skills.PET_NAME) return;
            if (a.Buffs.Count > 0 && a.Buffs.Exists(b => b.Inv == true)) return;
            // Kiếm Đãng Yến Vân: NPC phe ta, vật bấm không nhận đòn (vùng chiêu còn sót của người chơi khi ải mới dựng NPC dẫn đường); dấu Lôi
            // Hống làm đòn kế tiếp của Dạ Oanh mất thêm phần sinh lực tối đa (Game.YenVan.Script.cs)
            if (Dungeon?.Yv != null && Dungeon.Props.Contains(a.Id)) return;
            if (!dot && v > 0 && a.Buffs.Count > 0 && Dungeon?.Yv?.Run != null) v += YvMarkHit(a, src);
            // Lôi đài đang đếm ngược: chưa ai đánh được ai
            if (Duel != null && Duel.Wait > 0 && (a == p || a.Id == Duel.MobId)) return;
            // Chiến trường: lúc chuẩn bị chưa ai đánh được ai, đứng trong vùng hòa bình (hậu doanh) thì không bị đánh
            if (Bf != null && BfPerson(a) && (Bf.Phase != "fight" || BfSafe(a))) return;
            // NPC của trận (lính, tướng, hỏa pháo, Game.ChienTruong.Npc.cs) chỉ bị đánh lúc giao chiến
            if (Bf != null && a.Kind == "bfn" && Bf.Phase != "fight") return;
            if (Bf?.Tmt != null) TmtDmg(a, src, v);
            if (a.Returning == true) v *= 0.2;
            // Giảm độc (dòng đồ, Ý Chí) như nhau cho người chơi, đấu thủ, người chơi ảo, đồng đội (29/12/2026; trước chỉ người chơi và đấu thủ); quái để 0
            if (dot && a.St != null && a.St.DotRed > 0) v *= 1 - a.St.DotRed;
            if (a == p || src == p.Id) CombatT = 0;
            // Liên kết sinh lực (Buff.LinkP): người chơi hay đồng đội đang mang liên kết bị đánh thì phần đó chia đều cho đồng đội còn sống gần đó
            if (v > 0 && !linking && Allies.Count > 0 && (a == p || a.Kind == "ally") && a.Buffs.Count > 0) v = LinkShare(a, v, crit, src, dot);
            if (a == p || (Duel != null && a.Id == Duel.MobId)) foreach (var b in a.Buffs) if (Tr(b.Shield) && v > 0) { double k = Math.Min(b.Shield.Value, v); b.Shield -= k; v -= k; if (b.Shield <= 0) b.T = 0; }
            // Nội lực gánh sát thương (Vô Ngã Tâm Pháp, Buff.MpGuard): phần gánh trừ vào nội lực theo MpGuardK sát thương mỗi điểm. Đấu thủ lôi
            // đài cũng vậy (26/12/2026: trước đây chỉ người chơi, nên cùng Vô Ngã mà người chơi gánh tới 80% còn đấu thủ chịu đủ)
            if ((a == p || IsDuelFoe(a)) && v > 0 && a.Mp > 0)
            {
                bool guarded = false;
                foreach (var b in a.Buffs)
                {
                    if (!(b.MpGuard > 0) || !(b.MpGuardK > 0)) continue;
                    double pay = Math.Min(a.Mp, v * Math.Min(0.8, b.MpGuard.Value) / b.MpGuardK.Value);
                    a.Mp -= pay; v -= pay * b.MpGuardK.Value; guarded = true; break;
                }
                // Tâm pháp có nội lực gánh sát thương (Thiếu Lâm Tu Tâm Pháp, Stats.MpGuard) khi không có tăng sức gánh
                if (!guarded && a.St.MpGuard > 0 && a.St.MpGuardK > 0)
                {
                    double pay = Math.Min(a.Mp, v * Math.Min(0.8, a.St.MpGuard) / a.St.MpGuardK);
                    a.Mp -= pay; v -= pay * a.St.MpGuardK;
                }
            }
            v = Math.Max(v > 0 ? 1 : 0, v); a.Hp -= v; if (!dot) a.Flash = 0.12;
            // Ngủ (Buff.Sleep): bị đánh trúng thì tỉnh, độc không đánh thức
            if (!dot && v > 0 && a.Buffs.Count > 0 && a.Buffs.Exists(b => b.Sleep == true)) a.Buffs = a.Buffs.FindAll(b => b.Sleep != true);
            // Bot giang hồ hiện thân (Game.GiangHo.Pc.cs): không hiện số sát thương của người lạ; ghi ai đánh quái để biết ai cướp quái
            bool pcSide = Pcs.Count > 0 && ((a.Kind == "pc" && src != p.Id) || (a != p && PcOf(src) != null));
            // Chiến trường: chỉ hiện số của đòn người chơi đánh hay đòn trúng người chơi, 44 bot đánh nhau thì số tràn màn hình
            if (Bf != null && a != p && src != p.Id) pcSide = true;
            if (v > 0 && !pcSide) Emit(new DmgEvent { X = a.X, Y = a.Y, V = Js.Round(v), Crit = crit, ToPlayer = a.Kind != "mob" && a.Kind != "bf", Dot = dot, Id = a.Id });
            if (Pcs.Count > 0 && a.Kind == "mob" && v > 0) KsNote(a, v, src);
            // Boss thế giới (Sim/Game.WorldBoss.cs): sổ sát thương theo người đánh, gộp theo đội
            if (Wb != null && v > 0 && IsWb(a)) WbNote(a, v, src);
            // Người chơi (hay đồng đội) đánh bot giang hồ: bot vào giao chiến và đánh lại (PK). Độc còn ngấm sau trận (bot đã chạy, đã thôi giao
            // chiến) không tính là bị đánh trước [Đ]: trước đó độc làm bot vừa chạy thoát quay vào đánh lại ngay
            if (Pcs.Count > 0 && a.Kind == "pc" && v > 0 && !dot && (src == p.Id || PartyMember(src) != null)) PkHurt(a, src);
            if (a.Kind == "mob" && !Tr(a.Target)) { var s = Actor(src); if (s != null) Aggro(a, s); }
            else if (a.Kind == "mob" && Allies.Count > 0) AllyTaunt(a, Actor(src));
            if (a.Hp > 0) return;
            a.Hp = 0;
            // Cổ trùng của đấu thủ lôi đài gục: chỉ biến mất, không kinh nghiệm, không đồ (Game.Duel.Kit.cs)
            if (IsPkPet(a)) { a.State = "dead"; a.StateT = 0; a.Buffs = new List<Buff>(); a.Path = new List<Pt>(); return; }
            // Lôi đài: hết máu là thua hoặc thắng trận, không chết thật; kết toán ở đầu nhịp sau (TickDuel)
            if (Duel != null && (a == p || a.Id == Duel.MobId))
            {
                if (a == p) { p.Hp = 1; if (Duel.Over == null) Duel.Over = "ko"; }
                else { a.State = "dead"; a.StateT = 0; a.Buffs = new List<Buff>(); a.Path = new List<Pt>(); if (Duel.Over == null) Duel.Over = "win"; }
                return;
            }
            if (a == p)
            {
                p.State = "dead"; p.StateT = 0; p.Path = new List<Pt>(); p.Buffs = new List<Buff>(); Order = null; Queued = null; atQ = null; pend = null; Channel = null; Pets = new List<Actor>(); Gathering = false;
                // Trong phó bản và chiến trường chết không bị phạt (Tàng Kiếm, chiến trường JX2 đều SetDeathPunish(0))
                C.Stat.Deaths++; C.Daily.Deaths++; double lost = Dungeon != null || Bf != null ? 0 : Js.Round(C.Xp * 0.03 * PkLossK()); C.Xp -= lost;
                DeadBy = Actor(src)?.Name ?? "độc phát"; Emit(new DeathEvent { By = DeadBy }); Log("Bị " + DeadBy + " đánh bại.", "bad"); Rev++;
                if (Bf != null) { Bf.Down = ChienTruong.REVIVE; Bf.MyDeaths++; BfDown(a, src); }
                else if (GhOn) { PkDeathLoss(); var by = PcOf(src); if (by != null) PkKilledBy(by); GhReact("chet"); }
                // Quái đang đánh đồng đội bot thì đánh tiếp. Bot chiến trường, bot giang hồ đang PK nằm trong Mobs nhưng không phải quái, không về chỗ
                // (TickMob bỏ qua nên không ai gỡ cờ): trước 27/12/2026 bot chiến trường bị gắn Returning tới hết trận, chỉ nhận 20% sát thương; bot
                // giang hồ thì PkStop gỡ ngay nhịp sau, trừ lúc đang bị choáng (DsTick không chạy) thì giữ cờ tới khi hết choáng
                foreach (var m in Mobs) if (m.Kind != "bf" && m.Kind != "pc" && Tr(m.Target) && (Allies.Count == 0 || m.Target == p.Id)) { m.Target = 0; m.Returning = true; }
            }
            else if (Bf != null && (a.Kind == "bf" || a.Kind == "ally")) BfDown(a, src);
            else if (Bf != null && a.Kind == "bfn") BfNpcDown(a, src);
            else if (a.Kind == "mob")
            {
                // Boss thế giới: không kinh nghiệm, không rơi đồ, kết đợt ở Sim/Game.WorldBoss.cs (kể cả khi bot giang hồ ra đòn cuối)
                if (IsWb(a)) { WbDie(a, src); return; }
                // Boss sư môn: kinh nghiệm của mẫu, Túi tùy thân, Túi cao thủ quanh xác (Sim/Game.BossSuMon.cs)
                if (IsBsm(a)) { BsmDie(a, src); return; }
                // Boss Lan Hoa: kinh nghiệm của mẫu, 10 lượt rơi theo bảng server (Sim/Game.LanHoa.cs)
                if (IsLh(a)) { LhDie(a, src); return; }
                // Quái theo mẫu server của mật thất, Sát Thủ Đường, sát thủ: thưởng theo script ở nhịp sau, không kinh nghiệm, đồ rơi thường (Game.SatThu.cs)
                if (IsSt(a)) { StMobDie(a); return; }
                // Boss Hoàng Kim: thưởng C cho đội ra đòn cuối, 40 Đại Bảo Rương (Sim/Game.HoangKim.cs)
                if (IsHk(a)) { HkDie(a, src); return; }
                // Hào kiệt Lương Sơn do người chơi gọi: rương của người gọi (Sim/Game.HoangKimGoi.cs)
                if (IsHg(a)) { HgDie(a, src); return; }
                // Quái do bot giang hồ hạ: người chơi không được gì
                if (Pcs.Count > 0) { KsDone(a, src); var pk = PcOf(src); if (pk != null) { PcKillMob(a, pk); return; } }
                KillMob(a);
            }
        }

        /* ---------------- Hạ quái, thưởng ---------------- */
        void KillMob(Actor m)
        {
            var c = C; var d = m.Def; bool boss = d.Boss == true; m.State = "dead"; m.StateT = 0; m.Buffs = new List<Buff>(); m.Path = new List<Pt>();
            c.Stat.Kills++; if (boss) c.Stat.Bosses++; NdKill(m);
            // Người chơi cao hơn quái quá ngưỡng thì giảm kinh nghiệm (Data/XpJx2.cs GapK: ngưỡng 5 cấp, quái từ 70 ngưỡng 10)
            double f = XpJx2.GapK(c.Lvl, m.Lvl);
            bool elite = m.Elite == true;
            // Sát khí: boss, tinh anh +1 mỗi con, quái thường +1 mỗi 100 con (Game.SatKhi.cs)
            SkKill(boss || elite);
            // Lương Sơn tín vật rơi từ quái quanh Phượng Tường (Game.HoangKimGoi.cs)
            HgDrop(m);
            // XclK: Bồng Lai Lộ Thủy, Tiên Thủy (Tiên Thảo Lộ, Sim/Game.LanHoa.cs) đang có thì nhân thêm; không có là 1, số giữ nguyên
            double xp = Js.Round(World.MobXpKill(d, m.Lvl) * (elite ? 4 : 1) * f * (1 + Player.St.XpP) * XclK); GainXp(xp);
            // Giết địch hồi sinh lực, nội lực (dòng đồ JX2)
            var pl = Player;
            if (pl.Hp > 0 && pl.St.KillHp > 0) HealPlayer(pl.St.KillHp);
            if (pl.Hp > 0 && pl.St.KillMp > 0) GainMp(pl, pl.St.KillMp);
            Emit(new KillEvent { Mob = d.Id, Name = m.Name, Boss = boss, X = m.X, Y = m.Y, Xp = xp, Lvl = m.Lvl });
            if (m.Camp.HasValue) respawn.Add(new RespawnAt { Camp = m.Camp.Value, At = c.Clock + Rng.Range(World.RESPAWN_MIN, World.RESPAWN_MAX) });
            if (boss) { bossId = 0; c.BossAt[d.Id] = c.Clock + (Map.Def.Boss?.Respawn ?? 200); Log("Đã hạ " + m.Name + ".", "good"); if (GhOn) GhReact("boss", m.Name); }
            // Tàng Kiếm (chủ dự án 27/12/2026): quái, boss chỉ rơi thần binh, bộ Tàng Kiếm, Tàng Kiếm vàng, linh thạch. Không rơi đồ thường, tiền,
            // thuốc, tinh thiết, linh thạch khóa, mật tịch, Thương Hải Châu; quái có tỉ lệ rơi một món (Game.TkMobLoot), thưởng boss ở StageClear
            bool tkNoLoot = Dungeon != null && Dungeon.Id == "tangkiem";
            if (tkNoLoot) TkMobLoot(m);
            else
            {
                // Thương Hải Châu: trùm từ cấp ThuongHai.BOSS_LV có thể cho viên chưa giám định (RNG riêng, chỉ khi người chơi đủ điều kiện)
                if (boss) PearlBoss(m);
                // Đầu mục Thục Sơn, Tà Tiên Nhân rơi vật liệu Kích hoạt vũ khí cấp 76 (Sim/Game.WeaponKf.cs, RNG riêng)
                KfMobDrop(m);
                // Quái cấp 33–55 rơi mật tịch phổ thông cao theo bảng rơi của server (Sim/Game.MatTichNguon.cs, RNG riêng)
                MtMobDrop(m);
            }
            // Rơi đồ
            void put(Drop x)
            {
                double a = Rng.Range(0, 6.28), r = Rng.Range(0.2, boss ? 1.4 : 0.6); var q = PathFind.NearestFree(Map, new Pt(m.X + JsMath.Cos(a) * r, m.Y + JsMath.Sin(a) * r));
                x.Id = nid++; x.X = q?.X ?? m.X; x.Y = q?.Y ?? m.Y; x.T = Tr(x.LsK) || Tr(x.LsT) ? Economy.STONE_LIFE : 60;
                Drops.Add(x);
            }
            // Quái cứng hơn thì mỗi con rơi nhiều hơn (lk, MOB_HARD.loot), thu mỗi giờ giữ gần như cũ; boss giữ nguyên. Quái, boss không rơi thuốc
            // như bảng droprate của server (chủ dự án chốt 29/12/2026, docs/thiet-ke/kinh-te.md mục 3.1)
            var ps = Player.St; double gm = 1 + ps.GoldP + ps.LuckGold, lk = boss ? 1 : World.MobLootK(m.Lvl), g = (2.5 + m.Lvl * 1.25) * gm * lk;
            if (tkNoLoot) { }
            else if (boss)
            {
                for (int i = 0; i < 5; i++) put(new Drop { Money = Js.Round(g * Rng.Range(3, 5)) });
                put(new Drop { Iron = Js.Round(5 + m.Lvl * 0.5) }); put(new Drop { LsK = Rng.Int(Economy.STONE_DROP.BossMin, Economy.STONE_DROP.BossMax) });
            }
            else
            {
                if (Rng.Chance(elite ? 1 : 0.55)) put(new Drop { Money = Math.Max(1, Js.Round(g * Rng.Range(0.7, 1.3) * (elite ? 4 : 1))) });
                if (Rng.Chance((elite ? Economy.STONE_DROP.Elite : Economy.STONE_DROP.Mob) * (1 + ps.Stone) * lk * Economy.StoneRushK(c.Epoch))) put(new Drop { LsK = 1 });
                if (Rng.Chance(elite ? 0.8 : 0.05 * lk)) put(new Drop { Iron = Rng.Int(1, 2 + Math.Floor(m.Lvl / 12)) });
            }
            if (!tkNoLoot && boss && m.Lvl >= Economy.CORE_DROP.MinBossLvl && Rng.Chance(Economy.CORE_DROP.Rate * (1 + ps.Stone))) put(new Drop { Mat = "loiLuanHoi" });
            double n = tkNoLoot ? 0 : boss ? 3 : elite ? 1 : Rng.Chance(0.085 * (1 + ps.Drop) * lk) ? 1 : 0, luck = (boss ? 9 : elite ? 3.2 : 1) * (1 + ps.Qual);
            for (int i = 0; i < n; i++)
            {
                double id = c.NextId++, lvl = m.Lvl + Rng.Int(-1, 1), q = boss && i == 0 ? Math.Max(2, Items.RollQuality(Rng, luck)) : Items.RollQuality(Rng, luck);
                // Khoảng 1/5 món gieo theo Nga Mi Phật gia nữ khi đã có Nga Mi (Game.NgaMi.cs, RNG riêng); chưa có Nga Mi thì như cũ
                put(new Drop { Item = NmDropRoll() ? NmDropItem(id, lvl, q) : NewItem(Rng, id, c.Sect, lvl, q, null, wpnRng, BranchWeapon) });
            }
            if (Drops.Count > 80) Drops.RemoveRange(0, Drops.Count - 80);
            // Tiến độ nhiệm vụ
            // Thủ lĩnh của bước nhiệm vụ; bước hạ quái đếm mọi con đúng loại; bước thu vật phẩm tung xúc xắc bằng RNG riêng
            var chief = Qobjs.Find(o => o.Mob == m.Id);
            if (chief != null) { Qobjs = Qobjs.FindAll(o => o != chief); Log("Đã hạ " + m.Name + ".", "quest"); Progress(chief.Quest); }
            foreach (var id in c.Quests.Keys())
            {
                var s = Qstep(id); if (s == null || s.Mob != d.Id) continue;
                if (s.Kind == "kill") Progress(id);
                else if (s.Kind == "collect" && qrng.Chance(s.Rate ?? 1)) { Log("Nhặt được " + s.Item + " (" + Js.Grp(c.Quests[id].N + 1) + "/" + Js.Grp(s.Need) + ").", "quest"); Progress(id); }
            }
            // Chuỗi Hỏa Phụng (Sim/Game.HoaPhung.cs): đếm quái, rơi vật nhiệm vụ, Đông Trấn mộ Tướng quân, boss Vạn Linh Đài
            HpKill(m);
            // Chuỗi Thế Lực Ba Phe 313–317 (Sim/Game.BaPhe.cs): đếm Bộ tộc phản loạn, rơi Bích Ngọc Linh Lung
            BpKill(m);
            // Hoạt động cuối tuần An Bang Định Quốc (Sim/Game.CuoiTuan.cs): tối thứ 6, thứ 7 rơi nguyên liệu quân dụng, RNG riêng
            CtKill(m);
            if (c.Bounty.On && c.Bounty.Mob == d.Id && c.Bounty.N < c.Bounty.Need) { c.Bounty.N++; Emit(new QuestEvent()); if (c.Bounty.N >= c.Bounty.Need) Log("Đủ số truy nã quái, về gặp Bộ đầu nhận thưởng.", "quest"); }
            SectKill(d);
            // Việc cá nhân, tổ đội của Võ Lâm Sứ Giả (Game.SuGia.cs), việc hạ quái của Thương Hội (Game.ThuongHoi.cs)
            SgKill(d); ThKill(d);
        }
        /// <summary>Cộng kinh nghiệm cho người chơi; trả số đã cộng sau các hệ số (0 khi đã cấp tối đa)</summary>
        public double GainXp(double v)
        {
            var c = C;
            // Hệ số tạm thời (Đại Bạch Câu Hoàn lúc chạy bù, Game.Shop.cs); bằng 1 thì không đụng tới số, sim giữ nguyên từng byte
            if (XpMul != 1) v = Js.Round(v * XpMul);
            // Huyệt Quan Nguyên: kinh nghiệm nhận được tăng % (chưa có cảnh giới thì 0, số giữ nguyên)
            double kmXp = KinhMach.SumOf(c, KinhMach.M_EXP); if (kmXp > 0) v = Js.Round(v * (1 + kmXp / 100));
            // Nga Mi đi kèm nhận đúng số này dù nhân vật chính đã cấp tối đa (Game.NgaMi.cs)
            if (c.Lvl >= World.LEVEL_MAX) { c.Xp = 0; NmShare(v); return 0; }
            c.Xp += v;
            while (c.Lvl < World.LEVEL_MAX && c.Xp >= World.XpNeed(c.Lvl, c.Rebirth))
            {
                c.Xp -= World.XpNeed(c.Lvl, c.Rebirth); c.Lvl++; c.AttrPts += Attrs.PotAt(c.Lvl, c.Rebirth); c.SkillPts++; Refresh(); Player.Hp = Player.St.HpMax; Player.Mp = Player.St.MpMax;
                Emit(new LevelEvent { Lvl = c.Lvl }); Log("Thăng cấp " + Js.Grp(c.Lvl) + ".", "good");
                // Chiêu trấn phái đủ điểm luyện chờ cấp nhân vật thì lên cấp (Game.SatKhi.cs)
                SkPracticeCheck();
                if (GhOn) GhReact("lvl", null, c.Lvl);
                foreach (var s in MySkills) if (s.Unlock == c.Lvl) Log("Có thể học " + s.Name + ".", "good");
                GrantMounts(true);
                // Bước nhiệm vụ "luyện tới cấp" (thế giới JX2) qua ngay khi đủ cấp
                if (c.Quests.Count > 0) QuestLevel();
                // Nga Mi đã đầy thanh ở trần cấp (bằng cấp nhân vật chính) thì lên theo (Game.NgaMi.cs)
                NmCatchUp();
            }
            if (c.Lvl >= World.LEVEL_MAX) c.Xp = 0;
            // Mọi kinh nghiệm nhân vật chính nhận, Nga Mi đi kèm nhận đúng số đó (chủ dự án chốt 31/12/2026, Game.NgaMi.cs); cộng sau khi nhân vật
            // chính lên cấp để trần cấp của Nga Mi đã theo cấp mới
            NmShare(v);
            return v;
        }
        /// <summary>
        /// Kinh nghiệm thưởng (ăn sự kiện, trả nhiệm vụ, truy nã, đưa thư cho Dã Tẩu, việc sư môn): cộng như GainXp rồi báo XpEvent để HUD hiện
        /// "Kinh nghiệm N" nổi lên như số sát thương (chủ dự án 29/12/2026). Kinh nghiệm hạ quái không báo, để khỏi rối màn hình
        /// </summary>
        public double RewardXp(double v)
        {
            double g = GainXp(v);
            if (g >= 1 && Player != null) Emit(new XpEvent { X = Player.X, Y = Player.Y, V = Js.Round(g) });
            return g;
        }
        public void Refresh()
        {
            SyncBookSkills(); KmSyncSkills();
            // Giới hạn sinh lực theo tăng sức đang mang (Buff.HpMaxP) nhân ngay vào bộ chỉ số mới, để dựng lại chỉ số không cắt mất phần máu đó
            var p = Player; double k = p.Hp / p.St.HpMax; var st = Chars.CalcStats(C); double hk = HpBuffOf(p); if (hk != 1) st.HpMax *= hk;
            bool up = st.HpMax > p.St.HpMax; p.St = st; p.HpBuffK = hk; p.HpBuffSt = st; p.Lvl = C.Lvl;
            p.Hp = p.State == "dead" ? 0 : Math.Min(st.HpMax, up ? Math.Max(p.Hp, st.HpMax * k) : p.Hp); p.Mp = Math.Min(p.Mp, st.MpMax); Rev++;
            BuildProcs();
            // Yếu quyết đang khảm (đợt MT2): chỉnh số liệu chiêu, hiệu ứng kích, chỉ số thường trực
            BuildJue();
        }

        /* ---------------- Dòng đồ kích hoạt khi đánh trúng (đợt 7c) ---------------- */
        /// <summary>
        /// Hiệu ứng kích hoạt theo xác suất đang có: dòng đồ đang mặc (dòng ngẫu nhiên và dòng cố định của mẫu) và chiêu đang học có
        /// SkillDef.Procs; dựng lại khi đổi đồ, học chiêu (Refresh), vào map
        /// </summary>
        readonly List<ProcLine> procs = new List<ProcLine>();
        /// <summary>Chiêu trận kỳ đang học (SkillDef.Flags: Phụ Kỳ Lệnh); trận người chơi lập gần nhất; đã tung Phụ Kỳ Lệnh (đeo cờ) chưa</summary>
        SkillDef flagDef; string flagSkill; bool flagOn; double flagT;
        void BuildProcs()
        {
            procs.Clear(); var c = C;
            flagDef = null; foreach (var kv in c.Skills) { var fs = Skills.SKILL[kv.Key]; if (fs?.Flags != null && Skills.InUse(fs, c.Sect, c.Branch)) flagDef = fs; }
            CharProcs(c, procs);
        }
        /// <summary>
        /// Gieo từng hiệu ứng kích hoạt của người chơi lúc on ("hit" khi người chơi đánh trúng quái foe, "hurt" khi quái foe đánh trúng người
        /// chơi), bằng attrRng riêng, chỉ gieo khi có hiệu ứng. Hiệu ứng lên đối phương hoặc lên bản thân (Self). Buff mẫu của chiêu thì
        /// gắn bản sao; không thì dựng theo kiểu: độc sát, làm chậm, choáng, định thân, giảm phòng thủ, giảm công. Cùng Id không cộng dồn
        /// (AddBuff thay Buff cũ). Boss miễn choáng, định thân, làm chậm còn 40% như hiệu ứng của chiêu
        /// </summary>
        void GearProcs(Actor foe, string t, string on)
        {
            for (int i = 0; i < procs.Count; i++)
            {
                var pr = procs[i]; if (foe.Hp <= 0 || Player.Hp <= 0) return;
                if ((pr.On ?? "hit") != on || !attrRng.Chance(pr.Chance)) continue;
                ApplyProc(pr, foe, t);
            }
            // Kích hoạt gắn theo tăng sức đang còn (Buff.Procs: Huyễn Thần quyết); xác suất 0 thì không gieo
            var bs = Player.Buffs;
            for (int i = 0; i < bs.Count; i++)
            {
                var ps = bs[i].Procs; if (ps == null) continue;
                foreach (var pr in ps)
                {
                    if (foe.Hp <= 0 || Player.Hp <= 0) return;
                    if ((pr.On ?? "hit") != on || !(pr.Chance > 0) || !attrRng.Chance(pr.Chance)) continue;
                    ApplyProc(pr, foe, t);
                }
            }
        }
        /// <summary>
        /// Gắn một hiệu ứng kích hoạt (dòng đồ, chiêu khai báo Procs, yếu quyết) lên đối phương foe hoặc lên bản thân (Self). Buff mẫu thì
        /// gắn bản sao; không thì dựng theo kiểu: độc sát, làm chậm, chậm đòn, choáng, định thân, giảm phòng (chung, ngoại, nội theo tỉ lệ,
        /// phần trăm điểm hay điểm), giảm công, đẩy lùi. Boss miễn choáng, định thân, đẩy lùi; làm chậm còn 40%
        /// </summary>
        /// <remarks>owner: người mang hiệu ứng (null là người chơi; người khác mặc đồ dùng dòng kích hoạt của đồ nó mặc, Game.ActorProcs.cs)</remarks>
        void ApplyProc(ProcLine pr, Actor foe, string t, Actor owner = null)
        {
            owner ??= Player;
            // Dòng có giãn cách (hút của Kim Xà, ProcLine.Cd) và kiểu hút sinh lực, nội lực (Game.ActorProcs.cs)
            if (pr.Cd > 0 && !ProcReady(pr, owner)) return;
            var dst = pr.Self ? owner : foe; bool bossy = dst.Def?.Boss == true;
            if (pr.Kind == "lifesuck" || pr.Kind == "manasuck") { ProcSuck(pr, dst, owner); return; }
            if (pr.Buff != null)
            {
                var nb = pr.Buff.Clone(); nb.Id = "proc:" + pr.Id; nb.T = pr.Dur; nb.Dur = pr.Dur; nb.Src = owner.Id;
                if (bossy) { nb.Stun = false; nb.Root = false; nb.Palsy = null; if (Tr(nb.Slow)) nb.Slow *= 0.4; }
                AddBuff(dst, nb); return;
            }
            if (bossy && (pr.Kind == "stun" || pr.Kind == "root" || pr.Kind == "push")) return;
            if (pr.Kind == "push") { Knock(dst, dst.X - owner.X, dst.Y - owner.Y, pr.V); return; }
            var b = new Buff { Id = "gear:" + pr.Id, T = pr.Dur, Dur = pr.Dur, Src = owner.Id, Good = false };
            switch (pr.Kind)
            {
                case "poison": b.Name = "Độc sát"; b.Dps = Atk(owner, t ?? "ngoai") * pr.V + AttrBonus(owner, pr.K); b.Tick = 0.5; b.Color = "#7ad35a"; break;
                case "slow": b.Name = "Chậm"; b.Slow = bossy ? pr.V * 0.4 : pr.V; break;
                case "atkslow": b.Name = "Chậm đòn"; b.AtkSlow = bossy ? pr.V * 0.4 : pr.V; break;
                case "stun": b.Name = "Choáng"; b.Stun = true; b.T = b.Dur = pr.V; break;
                case "root": b.Name = "Định thân"; b.Root = true; b.T = b.Dur = pr.V; break;
                case "defdown": b.Name = "Giảm phòng thủ"; b.DefP = -pr.V; break;
                // Giảm phòng tách ngoại, nội (chủ dự án chốt 29/12/2026): tỉ lệ phòng, phần trăm điểm phòng, điểm phòng
                case "pdefrdown": b.Name = "Giảm ngoại phòng"; b.PdefR = -pr.V; break;
                case "mdefrdown": b.Name = "Giảm nội phòng"; b.MdefR = -pr.V; break;
                case "pdefdown": b.Name = "Giảm ngoại phòng"; b.PdefP = -pr.V; break;
                case "mdefdown": b.Name = "Giảm nội phòng"; b.MdefP = -pr.V; break;
                case "pdefptdown": b.Name = "Giảm ngoại phòng"; b.Pdef = -pr.V; break;
                case "mdefptdown": b.Name = "Giảm nội phòng"; b.Mdef = -pr.V; break;
                case "atkdown": b.Name = "Giảm sức chiến đấu"; b.AtkP = -pr.V; break;
                default: return;
            }
            AddBuff(dst, b);
        }

        void TickDrops(double dt)
        {
            if (Drops.Count == 0) return; var p = Player;
            foreach (var d in Drops) { d.T -= dt; if (!Dead && JsMath.Hypot(d.X - p.X, d.Y - p.Y) < 0.75) Pick(d); }
            Drops = Drops.FindAll(d => d.T > 0);
        }
        static readonly string[] POT_KINDS = { "hp", "mp" };
        void Pick(Drop d)
        {
            var c = C;
            if (d.Owner != null && !GhFruitPick(d)) return;
            if (d.Item != null)
            {
                if (d.Item.Q < PickQ) return;
                if (Chars.BagFull(c)) return;
                c.Bag.Add(d.Item); Emit(new LootEvent { Kind = "item", Text = Items.ItemName(d.Item), Q = d.Item.Q });
            }
            if (Tr(d.Money)) { c.Money += d.Money.Value; Emit(new LootEvent { Kind = "money", Text = "", N = d.Money, Q = 0 }); }
            if (Tr(d.LsK)) { c.LsK += d.LsK.Value; Emit(new LootEvent { Kind = "stone", Text = Js.Grp(d.LsK.Value) + " linh thạch khóa", N = d.LsK, Q = 3 }); }
            if (Tr(d.LsT)) { c.LsT += d.LsT.Value; Emit(new LootEvent { Kind = "stone", Text = Js.Grp(d.LsT.Value) + " linh thạch", N = d.LsT, Q = 4 }); }
            if (!string.IsNullOrEmpty(d.Mat)) { c.Mats[d.Mat] = c.Mats[d.Mat] + 1; Emit(new LootEvent { Kind = "mat", Text = Economy.MATS[d.Mat]?.Name ?? d.Mat, Q = 4 }); }
            if (Tr(d.Iron)) { c.Iron += d.Iron.Value; Emit(new LootEvent { Kind = "iron", Text = Js.Grp(d.Iron.Value) + " tinh thiết", Q = 0 }); }
            foreach (var k in POT_KINDS)
            {
                double? n = k == "hp" ? d.HpPot : d.MpPot; int t = (int)(d.PotT ?? 0); if (!Tr(n)) continue;
                var pd = Economy.Pot(k, t); if (pd == null) continue;
                Chars.PotRowOf(c, k)[t] += n.Value; Emit(new LootEvent { Kind = "pot", Text = pd.Name, Q = t });
            }
            d.T = 0; Rev++;
        }

        /* ---------------- Quái ---------------- */
        void TickMob(Actor m, double dt)
        {
            // Bot giang hồ đang giao chiến nằm tạm trong Mobs (Game.GiangHo.Pk.cs) nhưng do TickPcs điều khiển
            if (m.Kind == "pc" || m.Kind == "bf" || m.Kind == "bfn") return;
            if (Duel != null && Duel.Wait > 0 && m.Id == Duel.MobId) return;
            if (m.State == "dead") return;
            var p = Player; var d = m.Def; double dp = Dist(m.X, m.Y, p.X, p.Y);
            // Quái bãi phát hiện xa gấp World.AGGRO_K (chủ dự án 25/12/2026)
            double seeK = m.Camp.HasValue ? World.AGGRO_K : 1;
            // Xa quá thì đứng yên cho nhẹ máy; quái bãi có tầm phát hiện vượt 17 ô thì thức tới tầm đó
            if (!Tr(m.Target) && m.Returning != true && dp > Math.Max(17, d.Aggro * seeK + 2)) return;
            TickBuffs(m, dt); if (m.Hp <= 0) return;
            if (HasStun(m)) { if (m.State != "idle") { m.State = "idle"; m.StateT = 0; } return; }
            m.AtkCd -= dt * AtkRate(m);
            // Đấu thủ lôi đài có bộ não riêng: tung chiêu như người chơi (Game.Duel.cs)
            if (Duel != null && m.Id == Duel.MobId) { FoeTick(m, dt); return; }
            // Boss thế giới đã bị đánh: đánh bằng chiêu một phái như người chơi (Sim/Game.WorldBoss.cs); chưa ai đánh thì đứng như quái bị động
            if (Wb != null && IsWb(m) && WbBrain(m, dt)) return;
            // Boss sư môn: bộ chiêu của phái boss, bộ não PK của người chơi ảo (Sim/Game.BossSuMon.cs)
            if (Bsm != null && BsmBrain(m, dt)) return;
            var home = m.Home;
            // Đang về chỗ sinh: không hồi máu (chủ dự án 26/12/2026 bỏ luật quái, boss hồi đầy máu khi thôi đuổi; trùm phó bản vẫn hồi đầy khi
            // cả đội gục, Game.BossReset)
            if (m.Returning == true)
            {
                if (Dist(m.X, m.Y, home.X, home.Y) < 0.6) { m.Returning = false; m.Target = 0; m.Path = new List<Pt>(); m.State = "idle"; }
                else { double ox = m.X, oy = m.Y; Chase(m, home.X, home.Y, 0.3, dt); if (ox == m.X && oy == m.Y && m.StateT > 4) { m.X = home.X; m.Y = home.Y; } }
                return;
            }
            if (m.State == "cast")
            {
                if (Tr(m.Tele) && m.StateT >= m.CastDur * 0.5) { m.Tele = 0; MobStrike(m); }
                if (m.StateT < m.CastDur) return; m.State = "idle"; m.StateT = 0;
            }
            Actor t = Tr(m.Target) ? Actor(m.Target) : null;
            if (t != null && (t.Hp <= 0 || t.Kind == "mob" || Hidden(t))) { t = null; m.Target = 0; }
            if (t == null)
            {
                double reach = d.Aggro * seeK * (p.Lvl - m.Lvl > 8 ? 0.4 : 1) + (m.Elite == true ? 1 : 0);
                var spot = Allies.Count > 0 ? MobSpot(m, reach) : !Dead && !Hidden(p) && dp < reach && ClearLine(m.X, m.Y, p.X, p.Y, 0.05) ? p : null;
                if (spot != null) { Aggro(m, spot); t = spot; }
                else
                {
                    if (m.Path.Count > 0) { double sp = m.St.Speed; m.St.Speed = sp * 0.4; Follow(m, dt); m.St.Speed = sp; if (m.Path.Count == 0) { m.State = "idle"; m.StateT = 0; } }
                    else if (Rng.Chance(dt * 0.18)) { double qx = home.X + Rng.Range(-1.8, 1.8), qy = home.Y + Rng.Range(-1.8, 1.8); if (ClearLine(m.X, m.Y, qx, qy)) m.Path = new List<Pt> { new Pt(qx, qy) }; }
                    return;
                }
            }
            if (Dist(m.X, m.Y, home.X, home.Y) > (d.Boss == true ? World.LEASH_BOSS : m.Camp.HasValue ? World.CAMP_LEASH : World.LEASH)) { m.Returning = true; m.Target = 0; m.Path = new List<Pt>(); m.StateT = 0; return; }
            // Giãn bầy
            foreach (var o in Mobs)
                if (o != m && o.Hp > 0 && Tr(o.Target))
                {
                    double ox = m.X - o.X, oy = m.Y - o.Y, q = ox * ox + oy * oy, min = m.R + o.R + 0.12;
                    if (q < min * min && q > 0.0001) { double l = Math.Sqrt(q), k = (min - l) * 0.35; double nx = m.X + ox / l * k, ny = m.Y + oy / l * k; if (!Blocked(nx, ny)) { m.X = nx; m.Y = ny; } }
                }
            {
                double ox = m.X - t.X, oy = m.Y - t.Y, l = JsMath.Hypot(ox, oy), min = 0.55 + (m.R - 0.32);
                if (l < min) { double a = l > 0.01 ? JsMath.Atan2(oy, ox) : m.Id, nx = t.X + JsMath.Cos(a) * min, ny = t.Y + JsMath.Sin(a) * min; if (!Blocked(nx, ny)) { m.X += (nx - m.X) * 0.3; m.Y += (ny - m.Y) * 0.3; } }
            }
            if (d.Boss == true && !string.IsNullOrEmpty(d.Special) && !(m.Buffs.Count > 0 && m.Buffs.Exists(b => b.Silence == true))) { m.SpecialCd -= dt; if (m.SpecialCd <= 0) { m.SpecialCd = Rng.Range(6, 8.5); BossSpecial(m, t); return; } }
            double rg = d.Range + t.R * 0.5 + (m.R - 0.32);
            if (Dist(m.X, m.Y, t.X, t.Y) <= rg && ClearLine(m.X, m.Y, t.X, t.Y, 0.05))
            {
                if (m.State == "move") { m.State = "idle"; m.StateT = 0; }
                m.Path = new List<Pt>();
                m.Dir = JsMath.Atan2(t.Y - m.Y, t.X - m.X);
                // Tốc đánh theo cấp của quái (Data/MobScale, Stats.Haste đặt ở MkMob)
                if (m.AtkCd <= 0) { m.AtkCd = d.AtkCd * Rng.Range(0.9, 1.15) / (1 + Math.Max(0, m.St.Haste)); m.State = "cast"; m.StateT = 0; m.CastDur = 0.55; m.Tele = 1; m.CastId = null; CastHurtOn(m); }
            }
            else Chase(m, t.X, t.Y, rg * 0.9, dt);
        }
        /// <summary>
        /// Người mang Buff.CastHurt tự ra đòn (Nguyệt Thực Khúc, Thi Cổ): mất phần sinh lực tối đa đó cộng phần điểm CastHurtFlat của cùng hiệu
        /// ứng, không hạ dưới 1; thủ lĩnh bỏ qua như JX2
        /// </summary>
        void CastHurtOn(Actor m)
        {
            if (m.Buffs.Count == 0 || m.Def?.Boss == true) return; double k = 0, f = 0, src = 0;
            foreach (var b in m.Buffs) if (b.CastHurt > k) { k = b.CastHurt.Value; f = b.CastHurtFlat ?? 0; src = b.Src ?? 0; }
            if (k > 0) { double v = Math.Min(m.St.HpMax * k + f, m.Hp - 1); if (v > 0) ApplyDamage(m, v, false, src, true); }
        }
        /// <summary>Người đang tàng hình (Buff.Stealth): quái không thấy</summary>
        static bool Hidden(Actor a) => a.Buffs.Count > 0 && a.Buffs.Exists(b => b.Stealth == true);
        /// <summary>
        /// Lần tung này của chiêu tàng hình hai bước (SkillDef.Stealth) là bước hai: a đang tàng hình bằng chính chiêu đó, nên ra đòn (Tàn Ảnh
        /// Thích) mà không xét, không đặt lại hồi chiêu (hồi chiêu đã chạy từ lần tàng hình). Dùng cho cả người chơi và người chơi ảo
        /// </summary>
        static bool StealthSecond(Actor a, SkillDef sd) => sd != null && Tr(sd.Stealth) && a.Buffs.Count > 0 && a.Buffs.Exists(b => b.Id == sd.Id + ":an");
        void MobStrike(Actor m)
        {
            var d = m.Def; var t = Actor(m.Target); if (t == null || t.Hp <= 0) return;
            if (!string.IsNullOrEmpty(d.Proj))
            {
                // Boss bắn ba mũi; Lan Hoa bắn một mũi như chiêu tên của mẫu server (Data/LanHoa.RANGE)
                int n = d.Boss == true && !IsLh(m) ? 3 : 1; double b = JsMath.Atan2(t.Y - m.Y, t.X - m.X);
                for (int i = 0; i < n; i++) { double a = b + (n > 1 ? (i - 1) * 0.28 : 0); Projs.Add(new Projectile { Id = nid++, X = m.X, Y = m.Y, Vx = JsMath.Cos(a) * 7.5, Vy = JsMath.Sin(a) * 7.5, Left = d.Range + 2.5, Owner = m.Id, Coef = 1, Pierce = false, Hit = new List<double>(), Fx = d.Proj, Color = d.Look.C3, Friendly = false, R = 0.4 }); }
            }
            else if (Dist(m.X, m.Y, t.X, t.Y) < d.Range + 0.9) { Emit(new FxEvent { Fx = "claw", X = t.X, Y = t.Y, Dir = m.Dir, R = 0.6, Color = "#f3e6d0" }); Hit(m, t, 1); }
        }
        void Z(Actor m, double x, double y, double r, double delay, double coef, string fx, string color, double dur = 0, double every = 1)
        {
            Zones.Add(new Zone { Id = nid++, X = x, Y = y, R = r, T = -delay, Dur = dur, Every = every, Next = 0, Owner = m.Id, Coef = coef, Fx = fx, Color = color, Friendly = false });
        }
        void BossSpecial(Actor m, Actor t)
        {
            var k = m.Def.Special;
            m.State = "cast"; m.StateT = 0; m.CastDur = 0.9; m.Tele = 0; m.CastId = null;
            if (k == "slam") Z(m, m.X + JsMath.Cos(m.Dir) * 1.2, m.Y + JsMath.Sin(m.Dir) * 1.2, 2.8, 1.1, 2.3, "quake", "#ff8a4a");
            if (k == "summon")
            {
                // Gọi đàn em: sói ở Hắc Phong Lĩnh; boss của map khác (không có bãi sói) gọi quái của bãi đầu tiên trên map mình
                var c = Map.Def.Camps.Find(q => q.Mob == "soi") ?? Map.Def.Camps.Find(q => World.MOBS[q.Mob] != null);
                string sm = c?.Mob;
                if (sm != null && Mobs.FindAll(o => o.Def.Id == sm && !o.Camp.HasValue && o.Hp > 0).Count < 3)
                    for (int i = 0; i < 2; i++)
                    {
                        var s = PathFind.NearestFree(Map, new Pt(m.X + Rng.Range(-1.5, 1.5), m.Y + Rng.Range(-1.5, 1.5)));
                        var w = MkMob(World.MOBS[sm], c.Lvl + 5, s?.X ?? m.X, s?.Y ?? m.Y, false); w.Target = t.Id;
                    }
                Z(m, t.X, t.Y, 2, 1, 1.9, "quake", "#d94a3a");
            }
            if (k == "poison") for (int i = 0; i < 3; i++) Z(m, t.X + Rng.Range(-2.2, 2.2) * (i != 0 ? 1 : 0), t.Y + Rng.Range(-2.2, 2.2) * (i != 0 ? 1 : 0), 1.7, 1.1, 0.75, "swamp", "#9acb55", 4, 0.8);
            if (k == "frost") for (int i = 0; i < 4; i++) Z(m, t.X + Rng.Range(-3, 3) * (i != 0 ? 1 : 0), t.Y + Rng.Range(-3, 3) * (i != 0 ? 1 : 0), 1.7, 1 + i * 0.25, 2, "frost", "#bfe9ff");
            if (k == "blood")
            {
                double a0 = JsMath.Atan2(t.Y - m.Y, t.X - m.X);
                for (int i = 0; i < 5; i++) { double a = a0 + i * 1.2566; Z(m, m.X + JsMath.Cos(a) * 3, m.Y + JsMath.Sin(a) * 3, 1.8, 1.1 + i * 0.12, 2.1, "lotus", "#ff3d4a"); }
                if (m.Hp < m.St.HpMax * 0.5) m.Hp = Math.Min(m.St.HpMax, m.Hp + m.St.HpMax * 0.015);
            }
        }

        /* ---------------- Cổ trùng ---------------- */
        void TickPet(Actor a, double dt)
        {
            a.Life -= dt; a.AtkCd -= dt; var p = Player;
            Actor t = Tr(a.Target) ? MobAlive(a.Target) : null;
            if (t == null || Dist(p.X, p.Y, t.X, t.Y) > 9)
            {
                t = null;
                if (Order != null) { double o = Order.Target; foreach (var m in Mobs) if (m.Id == o && m.Hp > 0 && Dist(m.X, m.Y, p.X, p.Y) < 8) { t = m; break; } }
                if (t == null) { double b = 6.5; foreach (var m in Mobs) if (m.Hp > 0 && Tr(m.Target) && m.Returning != true) { double d = Dist(m.X, m.Y, p.X, p.Y); if (d < b) { b = d; t = m; } } }
                a.Target = t?.Id ?? 0;
            }
            if (a.State == "cast") { if (a.StateT < a.CastDur) return; a.State = "idle"; }
            if (t != null)
            {
                if (Dist(a.X, a.Y, t.X, t.Y) < 1 + t.R) { if (a.AtkCd <= 0) { a.AtkCd = 1; a.Dir = JsMath.Atan2(t.Y - a.Y, t.X - a.X); a.State = "cast"; a.StateT = 0; a.CastDur = 0.35; Hit(a, t, 1); if (Rng.Chance(0.2) && t.Hp > 0) t.Target = a.Id; } }
                else Chase(a, t.X, t.Y, 0.9 + t.R, dt);
            }
            else if (Dist(a.X, a.Y, p.X, p.Y) > 1.8) Chase(a, p.X, p.Y, 1.4, dt); else if (a.State == "move") a.State = "idle";
            if (Dist(a.X, a.Y, p.X, p.Y) > 12) { a.X = p.X; a.Y = p.Y; a.Path = new List<Pt>(); }
        }

        /* ---------------- Đạn, vùng ---------------- */
        /// <summary>Thân vòng xét trúng của một viên đạn với một actor; true là dừng vòng (break)</summary>
        bool ProjTry(Projectile q, Actor m)
        {
            // Đạn nổ khi chạm mà xuyên thấu (Toái Kim Tiễn kích Cung Pháp quyết; chủ dự án chốt 31/12/2026): không nổ ở con đầu mà bay hết quãng,
            // mọi kẻ địch cách đường bay trong Blast ô ăn một đòn đủ sức, bị đẩy lùi theo hướng bay; không xuyên thì chạm theo q.R rồi nổ như cũ
            bool wide = q.Pierce && q.Skill?.Blast > 0;
            if (m.Hp <= 0 || q.Hit.Contains(m.Id) || JsMath.Hypot(m.X - q.X, m.Y - q.Y) > (wide ? q.Skill.Blast.Value : q.R) + m.R) return false;
            // Đạn trúng đủ số kẻ địch tối đa (đầu sói của Bôn Lang Thương) thì thôi gây sát thương nhưng vẫn bay hết quãng cho thấy hình
            if (q.Max > 0 && q.Hit.Count >= q.Max) return false;
            // Đạn nổ khi chạm (SkillDef.Blast): nổ ngay tại mục tiêu, đánh và đẩy lùi cả vùng; đạn của người chơi hay người chơi ảo đều vậy
            if (q.Skill?.Blast > 0 && !q.Pierce) { ProjBlast(q, m.X, m.Y, m); q.Left = 0; return true; }
            // Toái Kim xuyên: con trúng đầu tiên hiện hình nổ, các con sau tóe sáng như tên xuyên thường
            bool boom = wide && q.Hit.Count == 0;
            q.Hit.Add(m.Id); var o = Actor(q.Owner);
            if (o != null)
            {
                Hit(o, m, q.Coef, q.Skill);
                Emit(new FxEvent { Fx = boom ? "toaikim_no" : "spark", X = m.X, Y = m.Y, Dir = JsMath.Atan2(q.Vy, q.Vx), R = boom ? q.Skill.Blast.Value : 0.5, Color = q.Color });
                if (q.Push > 0 && m.Hp > 0 && m.Def?.Boss != true) Knock(m, q.Vx, q.Vy, q.Push);
            }
            if (!q.Pierce) { q.Left = 0; return true; }
            return false;
        }
        /// <summary>
        /// Đạn nổ (SkillDef.Blast, Toái Kim Tiễn): mọi đối tượng còn sống của phe bị đạn đánh, trong Blast ô quanh (x, y), ăn đòn với hệ số của đạn và
        /// bị đẩy lùi q.Push ô ra xa tâm; mục tiêu ở tâm (center, hay đứng gần như trùng tâm) lùi theo hướng bay. Boss không bị đẩy. Chủ dự án
        /// 28/12/2026: cơ chế chiêu không phân biệt người chơi thật hay ảo, nên đạn phe người chơi (người chơi, đồng đội, người chơi ảo đánh quái)
        /// nổ vào Mobs, đạn phe địch (người chơi ảo PK, đấu thủ lôi đài, bot chiến trường phe địch) nổ vào đúng tập đối tượng TickProj xét cho nó
        /// </summary>
        void ProjBlast(Projectile q, double x, double y, Actor center)
        {
            var o = Actor(q.Owner); double r = q.Skill.Blast.Value;
            Emit(new FxEvent { Fx = "toaikim_no", X = x, Y = y, Dir = JsMath.Atan2(q.Vy, q.Vx), R = r, Color = q.Color });
            if (o == null) return;
            if (q.Friendly) { var list = Mobs; for (int i = 0; i < list.Count; i++) BlastHit(q, o, list[i], x, y, r, center); return; }
            BlastHit(q, o, Player, x, y, r, center);
            var pets = Pets; for (int i = 0; i < pets.Count; i++) BlastHit(q, o, pets[i], x, y, r, center);
            if (Bf != null) { var al = Allies; for (int i = 0; i < al.Count; i++) BlastHit(q, o, al[i], x, y, r, center); }
            else if (Wb != null && WbOwns(q.Owner))
            {
                var al = Allies; for (int i = 0; i < al.Count; i++) BlastHit(q, o, al[i], x, y, r, center);
                var pc = Pcs; for (int i = 0; i < pc.Count; i++) BlastHit(q, o, pc[i], x, y, r, center);
            }
        }
        void BlastHit(Projectile q, Actor o, Actor m, double x, double y, double r, Actor center)
        {
            if (m == null || m.Hp <= 0 || q.Hit.Contains(m.Id) || JsMath.Hypot(m.X - x, m.Y - y) > r + m.R) return;
            q.Hit.Add(m.Id); Hit(o, m, q.Coef, q.Skill);
            if (q.Push > 0 && m.Hp > 0 && m.Def?.Boss != true)
            {
                double dx = m.X - x, dy = m.Y - y; bool mid = m == center || JsMath.Hypot(dx, dy) < 0.05;
                Knock(m, mid ? q.Vx : dx, mid ? q.Vy : dy, q.Push);
            }
        }
        /// <summary>
        /// Đẩy lùi (SkillDef.Push, ra xa người ra đòn) hoặc kéo về (SkillDef.Pull, dừng cách người ra đòn 1 ô) một con quái vừa trúng
        /// đòn; boss không bị đẩy, kéo. Dùng chung cho đòn cận chiến, quanh thân, nổ vùng, lướt
        /// </summary>
        void PushPull(Actor p, Actor m, SkillDef sd)
        {
            if (!pushNow || m.Hp <= 0 || m.Def?.Boss == true) return;
            if (Tr(sd.Push)) Knock(m, m.X - p.X, m.Y - p.Y, sd.Push.Value);
            else if (sd.Pull) { double d = Dist(p.X, p.Y, m.X, m.Y); if (d > 1.05) Knock(m, p.X - m.X, p.Y - m.Y, d - 1); }
        }
        bool pushNow = true;
        /// <summary>Đẩy lùi: lùi theo hướng (dx, dy) tối đa dist ô, từng bước 0,25 ô, dừng trước ô chặn; bỏ đường đang đi</summary>
        /**
         * Kháng khống chế (chủ dự án 24/12/2026, chiêu JX2 "kháng choáng", "kháng đánh lui và định thân", "giảm ảnh hưởng làm chậm"):
         * kháng chung từ đồ (St.CcRes) cộng kháng riêng của tâm pháp (St.CcStun…) và tăng sức (Buff.CcStun…), trần Attrs.CAPS.CcRes;
         * choáng, định thân bị bỏ theo xác suất, làm chậm giảm theo phần CcSlow. Chỉ gieo ccRng khi có kháng
         */
        void CcResist(Actor dst, Buff nb, SkillDef sd, Actor src = null)
        {
            if (dst.St == null) return;
            double cap = Attrs.CAPS.CcRes; bool res = false;
            // Linh Thức của người tung (Stats.EffHit) khắc thẳng kháng khống chế: trừ vào phần kháng, không dưới 0; miễn hẳn của tăng sức giữ nguyên
            double pen = src?.St?.EffHit ?? 0;
            double Pen(double p) => pen > 0 && p < 1 ? Math.Max(0, p - pen) : p;
            // Kháng từ tăng sức đủ 100% là miễn hẳn, không qua trần kháng chung (Vô Tướng Thần Công cấp 5, 6; Tẩy Tủy Kinh cấp cao)
            if (nb.Stun == true)
            {
                double bs = Mod(dst, ModK.CcStun), p = Pen(bs >= 1 ? 1 : Math.Min(cap, dst.St.CcRes + dst.St.CcStun + bs));
                if (p > 0 && ccRng.Chance(p)) { nb.Stun = false; nb.Palsy = null; res = true; }
            }
            if (nb.Root == true)
            {
                double br = Mod(dst, ModK.CcRoot), p = Pen(br >= 1 ? 1 : Math.Min(cap, dst.St.CcRes + dst.St.CcRoot + br));
                if (p > 0 && ccRng.Chance(p)) { nb.Root = false; res = true; }
            }
            double bsl = Mod(dst, ModK.CcSlow), sl = Pen(bsl >= 1 ? 1 : Math.Min(cap, dst.St.CcSlow + bsl));
            if (sl > 0) { if (Tr(nb.Slow)) nb.Slow *= 1 - sl; if (Tr(nb.AtkSlow)) nb.AtkSlow *= 1 - sl; }
            if (res) Emit(new ResistEvent { X = dst.X, Y = dst.Y, Id = dst.Id, Skill = sd?.Id });
        }
        void Knock(Actor m, double dx, double dy, double dist)
        {
            double l = JsMath.Hypot(dx, dy); if (!(l > 1e-9)) return; dx /= l; dy /= l;
            // Kháng đánh lui (Kháng khống chế chung cộng CcKnock của tâm pháp, tăng sức)
            double kb = Mod(m, ModK.CcKnock), kr = m.St == null ? 0 : kb >= 1 ? 1 : Math.Min(Attrs.CAPS.CcRes, m.St.CcRes + m.St.CcKnock + kb);
            double im = ImmuneP(m); if (im > 0) kr = Math.Min(1, Math.Max(kr, im));
            if (kr > 0 && (kr >= 1 || ccRng.Chance(kr))) { Emit(new ResistEvent { X = m.X, Y = m.Y, Id = m.Id }); return; }
            int steps = (int)Math.Round(dist / 0.25);
            for (int i = 0; i < steps; i++)
            {
                double nx = m.X + dx * 0.25, ny = m.Y + dy * 0.25; if (Blocked(nx, ny)) break;
                m.X = nx; m.Y = ny;
            }
            m.Path = new List<Pt>();
        }
        /// <summary>
        /// Một lượt mũi con của đạn q (mao tiễn của Bá Vương Tường Phụng Tiễn): như JX2 (chiêu 556, đạn 159 hình thế vòng, chủ dự án chốt 26/12/2026)
        /// SubCount mũi có đạn thật tỏa đều quanh đạn mẹ, bay theo tốc, quãng của chiêu con, mỗi mũi trúng một kẻ địch theo số liệu chiêu con ở cấp
        /// chiêu gốc; phóng cả khi không có kẻ địch gần (trước: đánh thẳng SubCount kẻ địch gần đạn trong SubR ô, không có đạn)
        /// </summary>
        void SubShots(Projectile q)
        {
            var p = Player; var s0 = Skills.SKILL[q.Skill.SubSkill]; if (s0 == null || p.Hp <= 0) return;
            var ss = Skills.At(s0, SkillLv(q.Skill.Id)); int n = (int)q.Skill.SubCount.Value;
            double v = Skills.ProjV(ss), fly = ss.Fly.HasValue ? ss.Range * ss.Fly.Value : ss.Range + 1.2, a0 = JsMath.Atan2(q.Vy, q.Vx);
            for (int i = 0; i < n; i++)
            {
                double a = a0 + Math.PI * 2 * i / n;
                Projs.Add(new Projectile { Id = nid++, X = q.X, Y = q.Y, Vx = JsMath.Cos(a) * v, Vy = JsMath.Sin(a) * v, Left = fly, Owner = q.Owner, Skill = ss, Coef = ss.Coef, Pierce = false, Hit = new List<double>(), Fx = ss.Fx, Color = q.Color, Friendly = q.Friendly, R = ss.Radius * Skills.PROJ_HIT_K });
            }
        }
        void TickProj(double dt)
        {
            if (Projs.Count == 0) return; var p = Player;
            var projs = Projs;
            for (int pi = 0; pi < projs.Count; pi++)
            {
                var q = projs[pi];
                if (q.Delay > 0) { q.Delay -= dt; continue; }
                // Đạn phóng mũi con trên đường bay (SkillDef.SubSkill: mao tiễn của Bá Vương Tường Phụng Tiễn)
                if (q.Friendly && q.Skill?.SubSkill != null && q.Skill.SubCount > 0) { q.SubT -= dt; if (q.SubT <= 0) { q.SubT += q.Skill.SubEvery ?? 0.5; SubShots(q); } }
                // Bước con đủ nhỏ (tối đa 0,35 ô) để đạn nhanh theo bảng đạn JX2 (tới 45 ô mỗi giây) không bay xuyên quái hay vách; đạn 13 ô mỗi
                // giây vẫn 2 bước như cũ
                int sub = Math.Max(2, (int)Math.Ceiling(JsMath.Hypot(q.Vx, q.Vy) * dt / 0.35));
                for (int s = 0; s < sub && q.Left > 0; s++)
                {
                    // const list = q.friendly ? this.mobs : [p, ...this.pets]: chụp mảng trước khi đánh
                    if (q.Friendly) { var list = Mobs; for (int i = 0; i < list.Count; i++) if (ProjTry(q, list[i])) break; }
                    else if (Blocks(q, p)) { q.Left = 0; break; }
                    else
                    {
                        var pets = Pets; bool hit = ProjTry(q, p);
                        for (int i = 0; !hit && i < pets.Count; i++) hit = ProjTry(q, pets[i]);
                        // Chiến trường: đạn của bot phe địch trúng cả đồng đội của người chơi
                        if (Bf != null)
                        {
                            var al = Allies; for (int i = 0; !hit && i < al.Count; i++) hit = ProjTry(q, al[i]);
                            // NPC phe người chơi, hỏa pháo chưa ai chiếm (Game.ChienTruong.Npc.cs)
                            var nm = bfFoeHit; for (int i = 0; !hit && i < nm.Count; i++) hit = ProjTry(q, nm[i]);
                        }
                        // Đạn của boss thế giới trúng cả đồng đội và người chơi ảo giang hồ
                        else if (Wb != null && WbOwns(q.Owner)) { var al = Allies; for (int i = 0; !hit && i < al.Count; i++) hit = ProjTry(q, al[i]); var pc = Pcs; for (int i = 0; !hit && i < pc.Count; i++) hit = ProjTry(q, pc[i]); }
                    }
                    // Xét trúng trước rồi mới bay tiếp, để quái đứng sát vách vẫn ăn đòn
                    q.X += q.Vx * dt / sub; q.Y += q.Vy * dt / sub; q.Left -= JsMath.Hypot(q.Vx, q.Vy) * dt / sub;
                    double fi = Math.Floor(q.X), fj = Math.Floor(q.Y); int n = (int)Map.N;
                    // Đạn nổ khi chạm (SkillDef.Blast): chạm vật cản hay mép map cũng nổ tại chỗ, đạn phe nào cũng vậy
                    bool boom = q.Skill?.Blast > 0;
                    if (fi < 0 || fj < 0 || fi >= n || fj >= n) { if (boom) ProjBlast(q, q.X, q.Y, null); q.Left = 0; break; }
                    int k = (int)fj * n + (int)fi;
                    if (Map.Block[k] != 0 && Map.Water[k] == 0 && (q.Wall = (q.Wall ?? 0) + 1) > 1) { if (boom) ProjBlast(q, q.X, q.Y, null); q.Left = 0; break; }
                }
            }
            Projs = Projs.FindAll(q => q.Left > 0);
        }
        void TickZones(double dt)
        {
            if (Zones.Count == 0) return; var p = Player;
            var zones = Zones;
            for (int zi = 0; zi < zones.Count; zi++)
            {
                var z = zones[zi];
                double was = z.T; z.T += dt; if (Tr(z.Follow)) { z.X = p.X; z.Y = p.Y; }
                // Cầm khúc ngồi tấu: nhịp do SongTick đánh (Game.Song.cs); vùng chỉ bám người, khúc đã dừng (chết, bị ngắt) thì tan
                if (z.Friendly && z.Owner == p.Id && z.Skill != null && z.Skill.Sit) { if (Playing != z.Skill.Id) z.T = z.Dur + 1; continue; }
                if (z.Chase.HasValue) { var cm = MobAlive(z.Chase.Value) ?? (z.Friendly ? Allies.Find(x => x.Id == z.Chase.Value && x.Hp > 0) : null); if (cm != null) { z.X = cm.X; z.Y = cm.Y; } }
                if (z.T < 0) continue;
                // Sự kiện nổ không mang id chiêu là của vùng địch (Director coi là vùng địch nổ); vùng trễ của người chơi không phát
                if (was < 0 && !z.Friendly) Emit(new FxEvent { Fx = z.Fx, X = z.X, Y = z.Y, Dir = 0, R = z.R, Color = z.Color });
                z.Next -= dt; if (z.Next > 0) continue; z.Next += z.Every;
                var o = Actor(z.Owner); if (o == null || (o.Hp <= 0 && !z.Friendly)) { z.T = z.Dur + 1; continue; }
                // Điệu múa trừ nội lực theo nhịp của nó; không đủ nội lực thì dừng múa
                // Khúc đàn của người chơi ảo (vùng Chase) trừ nội lực theo nhịp ở PkSongTick, không trừ lần nữa ở đây
                if (z.Friendly && z.Skill != null && (z.Skill.Dance || z.Skill.DanceBuff) && Tr(z.Skill.Drain) && !z.Chase.HasValue)
                {
                    double need = z.Skill.Drain.Value * z.Every;
                    if (o.Mp < need) { z.T = z.Dur + 1; Log(z.Skill.Name + " dừng vì hết nội lực.", "info"); Rev++; continue; }
                    o.Mp -= need;
                }
                if (z.Trap) { if (TrapTry(z, o)) z.T = z.Dur + 1; }
                else if (z.Wall) { var list = Mobs; for (int i = 0; i < list.Count; i++) WallTry(z, o, list[i]); }
                else if (z.Friendly && z.Skill?.DanceBuff == true) DanceBuffTick(z, o);
                else if (z.Friendly) { var (ks, kc) = ZoneKich(z, o); ZoneHitAll(z, o, ks, kc); }
                else
                {
                    // Một nhịp là một kích: gieo tầng một lần cho cả nhịp (ZoneKich), mọi người trong vùng cùng nhận
                    var (ks, kc) = ZoneKich(z, o);
                    var pets = Pets; ZoneTry(z, o, p, ks, kc); for (int i = 0; i < pets.Count; i++) ZoneTry(z, o, pets[i], ks, kc);
                    if (Bf != null) { var al = Allies; for (int i = 0; i < al.Count; i++) ZoneTry(z, o, al[i], ks, kc); var nm = bfFoeHit; for (int i = 0; i < nm.Count; i++) ZoneTry(z, o, nm[i], ks, kc); }
                    // Vùng chiêu của boss thế giới trúng cả đồng đội và người chơi ảo giang hồ
                    else if (Wb != null && WbOwns(z.Owner)) { var al = Allies; for (int i = 0; i < al.Count; i++) ZoneTry(z, o, al[i], ks, kc); var pc = Pcs; for (int i = 0; i < pc.Count; i++) ZoneTry(z, o, pc[i], ks, kc); }
                    // Vùng chiêu boss Kiếm Đãng Yến Vân trúng cả đồng đội (Game.YenVan.Script.cs)
                    else if (Dungeon?.Yv != null) { var al = Allies; for (int i = 0; i < al.Count; i++) ZoneTry(z, o, al[i], ks, kc); }
                }
            }
            // Vùng bám người có đòn kết (Bích Nguyệt Phi Tinh Thương): hết hạn thì ném thương; vùng có đòn kết tại chỗ (Vạn Kiếm Hóa Vũ Trận)
            for (int zi = 0; zi < zones.Count; zi++)
            {
                var z = zones[zi]; if (!(z.T > z.Dur && z.Friendly && z.Owner == p.Id)) continue;
                if (Tr(z.Skill?.Throw)) ThrowEnd(z);
                if (z.Skill?.EndSkill != null && !z.Trap) EndBlast(z);
            }
            Zones = Zones.FindAll(z => z.T <= z.Dur);
        }
        /// <summary>
        /// Đòn kết tại tâm vùng khi vùng hết hạn (SkillDef.EndSkill: Linh Kiếm của Vạn Kiếm Hóa Vũ Trận): chiêu con ở cấp của chiêu gốc đánh mọi
        /// kẻ địch trong bán kính của nó (không có thì bán kính vùng); người chơi đã chết thì thôi
        /// </summary>
        void EndBlast(Zone z)
        {
            var p = Player; if (p.Hp <= 0) return; var es0 = Skills.SKILL[z.Skill.EndSkill]; if (es0 == null) return;
            var es = Skills.At(es0, SkillLv(z.Skill.Id)); double r = es.Radius > 0 ? es.Radius : z.R;
            Emit(new FxEvent { Fx = es.Fx ?? z.Skill.Fx, X = z.X, Y = z.Y, Dir = p.Dir, R = r, Color = z.Skill.Color, Skill = z.Skill.Id });
            foreach (var m in Mobs.FindAll(m => m.Hp > 0 && JsMath.Hypot(m.X - z.X, m.Y - z.Y) < r + m.R)) Hit(p, m, es.Coef, es);
        }
        /// <summary>Một nhịp điệu cổ vũ (SkillDef.DanceBuff): gắn tăng sức của chiêu cho người múa và đồng đội trong bán kính vùng</summary>
        void DanceBuffTick(Zone z, Actor o)
        {
            var sd = z.Skill; if (sd.Buff == null) return;
            Buff Mk() { var nb = sd.Buff.Clone(); nb.Id = sd.Id; nb.Name = sd.Name; nb.T = sd.Buff.Dur; nb.Color = sd.Color; BuffAttr(nb, sd, o); return nb; }
            AddBuff(o, Mk()); foreach (var al in Allies) if (al.Hp > 0 && Dist(al.X, al.Y, o.X, o.Y) <= z.R) AddBuff(al, Mk());
        }
        /// <summary>Đòn kết của vùng (SkillDef.Throw): ném thương vào kẻ địch gần nhất trong tầm chiêu; không có ai thì thôi. Người chơi đã chết thì không ném</summary>
        void ThrowEnd(Zone z)
        {
            var p = Player; var sd = z.Skill; if (p.Hp <= 0) return; Actor t = null; double bd = sd.Range;
            foreach (var m in Mobs) { if (m.Hp <= 0 || IsProp(m)) continue; double d = Dist(p.X, p.Y, m.X, m.Y) - m.R * 0.6; if (d < bd && ClearLine(p.X, p.Y, m.X, m.Y, 0.05)) { bd = d; t = m; } }
            if (t == null) return;
            double a = JsMath.Atan2(t.Y - p.Y, t.X - p.X); p.Dir = a;
            Emit(new CastEvent { Skill = sd.Id, X = p.X, Y = p.Y });
            Projs.Add(new Projectile { Id = nid++, X = p.X, Y = p.Y, Vx = JsMath.Cos(a) * Skills.ProjV(sd), Vy = JsMath.Sin(a) * Skills.ProjV(sd), Left = Dist(p.X, p.Y, t.X, t.Y) + 1, Owner = p.Id, Skill = sd, Coef = z.Coef * sd.Throw.Value, Hit = new List<double>(), Fx = sd.Fx, Color = sd.Color, Friendly = true, R = 0.5 * Skills.PROJ_HIT_K });
        }
        /// <summary>Tường kiếm với một con quái: trong dải tường thì đẩy ra về phía nó đang đứng và đánh (mỗi WALL_HIT giây một lần)</summary>
        void WallTry(Zone z, Actor o, Actor m)
        {
            if (m.Hp <= 0) return;
            double rx = m.X - z.X, ry = m.Y - z.Y, along = rx * z.Wx + ry * z.Wy, across = rx * z.Nx + ry * z.Ny, half = Skills.WALL_HALF + m.R;
            if (Math.Abs(along) > z.R + m.R || Math.Abs(across) > half) return;
            double side = across >= 0 ? 1 : -1, push = half + Skills.WALL_PUSH - Math.Abs(across), nx = m.X + z.Nx * side * push, ny = m.Y + z.Ny * side * push;
            if (!Blocked(nx, ny)) { m.X = nx; m.Y = ny; }
            if (!z.HitAt.TryGetValue(m.Id, out var at) || z.T - at >= Skills.WALL_HIT) { z.HitAt[m.Id] = z.T; Hit(o, m, z.Coef, z.Skill); }
        }
        /// <summary>
        /// Gieo lên tầng cho một kích của chiêu gieo tầng từng kích (Skills.UpPerHit, chủ dự án báo 31/12/2026: cầm khúc, Bích Hải của Nga My Tục
        /// Gia, vũ đạo của Thúy Yên Vũ Tiên sinh nhiều kích, kích nào cũng có xác suất lên tầng 2, 3): tầng 3 trước rồi tầng 2 theo cấp của bản chiêu
        /// (SkillDef.AtLv) cộng Tier2, Tier3 của người tung o, bằng kichRng; null là kích này ở tầng 1. Người chơi lên tầng thì hiện tên tầng như lúc tung
        /// </summary>
        SkillUp KichUp(SkillDef sd, Actor o)
        {
            var up = RollUp(sd, sd.AtLv > 0 ? sd.AtLv : 1, o.St, kichRng);
            if (up != null && o == Player) Emit(new SkillUpEvent { X = o.X, Y = o.Y, Id = o.Id, Skill = sd.Id, Name = up.Name });
            return up;
        }
        /// <summary>
        /// Bản chiêu và hệ số của nhịp vùng này: chiêu gieo tầng từng kích thì nhịp là một kích, lên tầng thì mang hệ số K, hiệu ứng xấu, cộng thẳng,
        /// cờ trúng trượt của tầng (UpDef một kích); chiêu khác giữ bản chiêu, hệ số của vùng (tầng đã gieo lúc tung)
        /// </summary>
        (SkillDef, double) ZoneKich(Zone z, Actor o)
        {
            var sd = z.Skill; if (!Skills.UpPerHit(sd)) return (sd, z.Coef);
            var up = KichUp(sd, o); return up == null ? (sd, z.Coef) : (UpDef(sd, up, true), z.Coef * up.K);
        }
        /// <summary>Một nhịp của vùng phe ta lên mọi kẻ địch; vùng của chiêu có MaxHit thì chỉ N kẻ gần tâm nhất (JX2 missle_damage_num)</summary>
        void ZoneHitAll(Zone z, Actor o, SkillDef sd, double co)
        {
            var list = Mobs; int mh = (int)(z.Skill?.MaxHit ?? 0);
            if (mh <= 0) { for (int i = 0; i < list.Count; i++) ZoneTry(z, o, list[i], sd, co); return; }
            var c = list.FindAll(m => m.Hp > 0 && JsMath.Hypot(m.X - z.X, m.Y - z.Y) < z.R + m.R);
            if (c.Count > mh) { c.Sort((a, b) => JsMath.Hypot(a.X - z.X, a.Y - z.Y).CompareTo(JsMath.Hypot(b.X - z.X, b.Y - z.Y))); c.RemoveRange(mh, c.Count - mh); }
            for (int i = 0; i < c.Count; i++) ZoneTry(z, o, c[i], sd, co);
        }
        /// <summary>Một kích của vùng z lên m: bản chiêu sd, hệ số co của nhịp này (ZoneKich; bẫy, vùng không gieo tầng từng kích là z.Skill, z.Coef)</summary>
        void ZoneTry(Zone z, Actor o, Actor m, SkillDef sd, double co)
        {
            if (!(m.Hp > 0 && JsMath.Hypot(m.X - z.X, m.Y - z.Y) < z.R + (z.Friendly ? m.R : 0))) return;
            // Cầm khúc, vũ đạo: báo kẻ địch tới lượt trúng để hình đặt hiệu ứng trúng lên nó (vùng theo nhịp không phát FxEvent). Cả khúc đàn của
            // người chơi ảo, bot chiến trường phe địch (chủ dự án 30/12/2026: Nga Mi đàn của bot lệch bản gốc); chỉ là sự kiện hình
            if (z.Skill != null && (z.Skill.Dance || z.Skill.Sit)) Emit(new ZoneHitEvent { Skill = z.Skill.Id, X = m.X, Y = m.Y, Id = m.Id });
            Hit(o, m, co, sd);
            // Vùng đẩy lùi (vũ đạo Mị Hoa): mỗi nhịp đẩy kẻ địch ra xa tâm vùng; boss không bị đẩy
            if (z.Friendly && !z.Trap && Tr(sd?.Push) && m.Hp > 0 && m.Def?.Boss != true && (!Tr(sd.PushP) || ccRng.Chance(Math.Min(1, sd.PushP.Value))))
                Knock(m, m.X - z.X, m.Y - z.Y, sd.Push.Value);
        }
    }
}
