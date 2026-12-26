// Cơ chế người chơi có mà người chơi ảo đang PK cũng phải có (bộ não chung PkMind, docs/thiet-ke/pk-ai.md mục 2): khúc đàn ngồi tấu của Nga
// Mi Tục Gia (như Game.Song.cs của người chơi: ngồi yên tấu Ticks × Every giây, mỗi nhịp đánh đối thủ trong bán kính, hiệu ứng có xác suất
// gieo từng nhịp, trừ nội lực theo nhịp, choáng hay hết nội lực thì dừng, trúng đòn có Skills.SONG_BREAK xác suất gãy khúc, chỉ Đoạn Thủy Tâm
// Pháp dừng khúc chủ động), trận bật tắt (Toggle: tăng sức giữ mãi, trừ nội lực mỗi giây), tàng hình hai bước (Stealth: lần đầu tàng hình,
// vô địch mấy giây, không tốn nội lực, hồi chiêu tính từ lúc tàng hình; lần sau ra đòn). Chỉ đúng số liệu chiêu của người chơi, RNG riêng của
// từng PkMind.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Người chơi ảo a đang tấu khúc</summary>
        public bool PkSinging(Actor a) => PkOf(a)?.Song != null;

        /// <summary>
        /// Bắt đầu tấu khúc sd (FoeResolve gọi khi chiêu Sit của người chơi ảo phát): vùng bám người (Zone.Chase) đánh đối thủ mỗi nhịp qua
        /// TickZones như vùng của địch, người chơi ảo đứng yên ở State "song" tới khi khúc xong hay dừng (PkSongTick)
        /// </summary>
        void PkSongStart(Actor m, PkMind k, SkillDef sd, double co)
        {
            PkSongStop(m, k);
            double dur = (sd.Ticks ?? 0) * (sd.Every ?? 1); if (!(dur > 0)) return;
            // Người chơi ảo phe người chơi (đồng đội ở chiến trường): vùng Friendly đánh kẻ địch trong Mobs
            var z = new Zone { Id = nid++, X = m.X, Y = m.Y, R = sd.Radius, T = 0, Dur = dur, Every = sd.Every ?? 1, Next = 0, Owner = m.Id, Skill = sd, Coef = co, Fx = sd.Fx, Color = sd.Color, Friendly = k.Ally, Chase = m.Id };
            Zones.Add(z);
            // Hiệu ứng lúc phát khúc mang id chiêu và người tung như chiêu khác của người chơi ảo (hình JX2 ở Jx2FxView)
            Emit(new FxEvent { Fx = sd.Fx, X = m.X, Y = m.Y, Dir = m.Dir, R = sd.Radius, Color = sd.Color, Skill = sd.Id, Src = m.Id });
            k.Song = sd; k.SongZone = z; k.SongBeat = 0; k.SongT = 0; k.SongDur = dur; k.SongOut = 0; k.SongLanded = false;
            m.State = "song"; m.StateT = 0; m.CastDur = dur; m.CastId = sd.Id; m.Path = new List<Pt>();
        }

        /// <summary>Dừng khúc đang tấu (Đoạn Thủy, choáng, hết nội lực, gãy khúc, hết khúc): bỏ vùng, đứng dậy</summary>
        void PkSongStop(Actor m, PkMind k)
        {
            if (k?.Song == null) return;
            if (k.SongZone != null) Zones.Remove(k.SongZone);
            k.Song = null; k.SongZone = null;
            if (m != null && m.State == "song") { m.State = "idle"; m.StateT = 0; }
        }

        /// <summary>
        /// Mỗi nhịp khi đang tấu (kể cả lúc bị choáng): tính giây đã tấu, trừ nội lực theo nhịp như người chơi, dừng khi choáng, hết nội lực,
        /// hết khúc; ghi đối thủ t đã dính khống chế của khúc chưa (ra chữ) và đã ở ngoài vùng khúc bao lâu
        /// </summary>
        void PkSongTick(Actor m, PkMind k, Actor t, double dt)
        {
            var sd = k.Song; if (sd == null) return;
            if (m.Hp <= 0 || HasStun(m) || m.State != "song") { PkSongStop(m, k); return; }
            k.SongT += dt; m.StateT = k.SongT;
            int n = (int)(sd.Ticks ?? 0); double ev = sd.Every ?? 1;
            while (k.SongBeat < n && k.SongT >= k.SongBeat * ev - 1e-9)
            {
                if (Tr(sd.Drain))
                {
                    double need = sd.Drain.Value * ev;
                    if (m.Mp < need) { PkSongStop(m, k); return; }
                    m.Mp -= need;
                }
                k.SongBeat++;
            }
            if (t != null)
            {
                // Ra chữ: khống chế cứng của khúc (choáng, ngủ, loạn, định thân) đã dính; chậm của Ô Dạ là hiệu ứng gốc mỗi nhịp, không tính
                if (!k.SongLanded && t.Buffs.Exists(b => !b.Good && b.Src == m.Id && (b.Stun == true || b.Root == true) && b.Id.StartsWith(sd.Id))) k.SongLanded = true;
                k.SongOut = Dist(m.X, m.Y, t.X, t.Y) > sd.Radius ? k.SongOut + dt : 0;
            }
            if (k.SongT >= k.SongDur - 1e-9) PkSongStop(m, k);
        }

        /// <summary>
        /// Nên dừng khúc đang tấu chưa theo cách dừng của bước kế đánh (PkMind.SongCut): "land" đối thủ đã dính khống chế của khúc (đã tấu ít
        /// nhất 1 giây cho hiệu ứng ăn), số giây đã tấu đủ, "end" tấu hết; đối thủ ở ngoài vùng khúc quá SONG_OUT giây thì dừng
        /// </summary>
        static bool PkSongWantCut(PkMind k)
        {
            if (k.Song == null) return false;
            if (k.SongOut >= PkPlans.SONG_OUT) return true;
            var c = k.SongCut ?? "end";
            if (c == "end") return false;
            if (c == "land") return k.SongLanded && k.SongT >= 1;
            return double.TryParse(c, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var s) && k.SongT >= s;
        }

        /* ---------------- Trận bật tắt ---------------- */

        /// <summary>Bật hay tắt trận sd trên m (FoeResolve gọi khi chiêu Toggle phát): đang bật thì tắt, chưa thì bật tăng sức giữ mãi, trừ nội lực</summary>
        void PkToggle(Actor m, SkillDef sd)
        {
            if (m.Buffs.Exists(b => b.Id == sd.Id)) { m.Buffs = m.Buffs.FindAll(b => b.Id != sd.Id); return; }
            if (sd.Buff == null) return;
            var nb = sd.Buff.Clone(); nb.Id = sd.Id; nb.Name = sd.Name; nb.T = double.PositiveInfinity; nb.Dur = sd.Buff.Dur; nb.Good = true; nb.Src = m.Id; nb.Color = sd.Color; nb.Drain = sd.Drain;
            AddBuff(m, nb);
        }

        /// <summary>Trừ nội lực của trận đang bật (như Game.Tick của người chơi); nội lực dưới TOGGLE_OFF hay không đủ thì tắt</summary>
        void PkToggleTick(Actor m, double dt)
        {
            for (int i = m.Buffs.Count - 1; i >= 0; i--)
            {
                var b = m.Buffs[i]; if (!Tr(b.Drain)) continue;
                m.Mp -= b.Drain.Value * dt;
                if (m.Mp <= 0 || m.Mp < m.St.MpMax * PkPlans.TOGGLE_OFF) { m.Mp = Math.Max(0, m.Mp); m.Buffs.RemoveAt(i); }
            }
        }

        /// <summary>Chiêu trận của kế đánh nên bật bây giờ (có trong bộ, chưa bật, đủ nội lực TOGGLE_ON); null là không</summary>
        SkillDef PkToggleWant(Actor m, PkMind k, PcState s, bool chain)
        {
            var id = k?.Plan?.Toggle; if (id == null || (!k.Plan.ToggleAlways && !chain)) return null;
            if (m.Buffs.Exists(b => b.Id == id) || m.Mp < m.St.MpMax * PkPlans.TOGGLE_ON) return null;
            foreach (var sk in s.Kit) if (sk.Id == id && s.Cds[sk.Id] <= 0) return sk;
            return null;
        }

        /* ---------------- Tàng hình hai bước ---------------- */

        /// <summary>Lần tung này của chiêu Stealth là lần đầu (tàng hình, vô địch; không tốn nội lực, hồi chiêu bắt đầu chạy)</summary>
        static bool PkStealthFirst(Actor m, SkillDef sk) => Tr(sk.Stealth) && !m.Buffs.Exists(b => b.Id == sk.Id + ":an");
        /// <summary>Chiêu sk của người chơi ảo m dùng được về hồi chiêu: đã hồi xong, hay là bước hai của chiêu tàng hình đang tàng hình (StealthSecond)</summary>
        static bool PkCdOk(Actor m, PcState s, SkillDef sk) => s.Cds[sk.Id] <= 0 || StealthSecond(m, sk);

        /// <summary>Lần đầu của chiêu Stealth như người chơi (Game.Cast): tàng hình Stealth giây, vô địch StealthInv giây</summary>
        void PkStealth(Actor m, SkillDef sd)
        {
            AddBuff(m, new Buff { Id = sd.Id + ":an", Name = "Tàng hình", T = sd.Stealth, Dur = sd.Stealth.Value, Good = true, Stealth = true, AtkDel = true, Color = sd.Color });
            if (Tr(sd.StealthInv)) AddBuff(m, new Buff { Id = sd.Id + ":vodich", Name = "Vô địch", T = sd.StealthInv, Dur = sd.StealthInv.Value, Good = true, Inv = true, AtkDel = true, Color = sd.Color });
            Emit(new CastEvent { Skill = sd.Id, X = m.X, Y = m.Y });
        }

        /// <summary>Ra đòn khi đang tàng hình thì hiện ra (Buff.AtkDel của người chơi)</summary>
        static void PkUnhide(Actor m) { if (m.Buffs.Exists(b => b.AtkDel == true)) m.Buffs = m.Buffs.FindAll(b => b.AtkDel != true); }
    }
}
