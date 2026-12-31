// Cầm khúc ngồi tấu của Nga My Tục Gia (SkillDef.Sit, chủ dự án 23/12/2026: "thi triển chiêu sẽ ngồi gẩy đàn, gây damage, hiệu ứng, liên tục
// trong thời gian tung chiêu dài"). Tung khúc thì ngồi xuống Skills.SIT_IN giây (State "cast"), rồi ngồi tấu đủ Ticks × Every giây (State
// "song", không chia theo tốc đánh): mỗi nhịp đánh mọi kẻ địch trong bán kính, hiệu ứng xấu có xác suất gieo theo từng nhịp (pend đã bỏ
// nên Hit gieo procRng mỗi lần trúng). Luật JX2 (chủ dự án duyệt 24/12/2026): đã tấu thì người bị giữ tới hết khúc; lệnh đi, đánh, chiêu khác,
// khinh công, tọa thiền chờ tới khi khúc xong mới làm; chỉ Đoạn Thủy Tâm Pháp (Skills.SONG_CUT) dừng khúc ngay; choáng, hết nội lực thì
// khúc dừng; trúng đòn có Skills.SONG_BREAK xác suất gãy khúc (songRng). Trước đó bước đi là dừng khúc, Đoạn Thủy gần như thừa.
// Vùng của khúc (Zone bám người, tạo trong Resolve như vũ đạo) chỉ giữ số liệu và cho hình đọc; nhịp do SongTick đánh, TickZones bỏ qua.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Khúc đang tấu (số liệu đúng cấp lấy lúc bắt đầu tấu) và vùng bám người của nó; chỉ có nghĩa khi State là "song"</summary>
        SkillDef songSd; Zone songZone;
        /// <summary>Số nhịp đã tấu của khúc đang tấu</summary>
        int songBeat;

        /// <summary>
        /// Cầm khúc đang tấu (id chiêu), kể cả lúc đang ngồi xuống; null khi không tấu. Runtime đọc để phát động tác ngồi gẩy đàn, auto
        /// đọc để ngồi yên. Player.StateT, CastDur: lúc ngồi xuống là giây đã ngồi và SIT_IN; lúc tấu là giây đã tấu và độ dài cả khúc
        /// </summary>
        public string Playing
        {
            get
            {
                var p = Player;
                if (p.State == "song") return songSd?.Id;
                return p.State == "cast" && pend != null && pend.Sd.Sit ? pend.Sd.Id : null;
            }
        }
        /// <summary>Đang ngồi xuống, chưa tấu nhịp nào</summary>
        public bool SongSitting => Player.State == "cast" && pend != null && pend.Sd.Sit;

        /// <summary>
        /// Dừng khúc đang tấu, cả lúc đang ngồi xuống: đứng dậy, bỏ vùng của khúc. Nội lực, hồi chiêu đã trừ lúc tung giữ nguyên.
        /// Lệnh công khai: lệnh đi, đánh, tung chiêu tự gọi; auto gọi khi vắng quái. false khi không tấu
        /// </summary>
        public bool StopSong()
        {
            if (Playing == null) return false;
            var p = Player; p.State = "idle"; p.StateT = 0; if (pend != null && pend.Sd.Sit) pend = null;
            Zones.RemoveAll(z => z.Friendly && z.Owner == p.Id && z.Skill != null && z.Skill.Sit);
            songSd = null; songZone = null; Rev++;
            return true;
        }

        /// <summary>
        /// Mỗi nhịp khi đang tấu (Playing khác null), gọi ở đầu TickPlayer trước choáng, ra đòn, lệnh đánh. true là xong nhịp này (đang
        /// ngồi xuống hoặc đang tấu: người đứng yên); false là khúc vừa dừng và phần còn lại của TickPlayer chạy tiếp, để lệnh vừa ra (đi,
        /// đánh, chiêu xếp hàng) được làm ngay trong nhịp này
        /// </summary>
        bool SongTick(Actor p)
        {
            // Bị choáng hay đang chờ tung Đoạn Thủy: dừng khúc, đứng dậy. Lệnh khác (đi, đánh, chiêu khác, gặp NPC…) chờ tới khi khúc xong
            if (HasStun(p) || Queued == Skills.SONG_CUT) { StopSong(); return false; }
            if (p.State == "cast")
            {
                // Ngồi xuống: đủ SIT_IN giây thì phát khúc (vùng bám người, ngưng điệu khác, hiệu ứng lúc phát) và bắt đầu tấu
                if (p.StateT < Skills.SIT_IN - 1e-9) return true;
                var q = pend; q.Fired = true;
                Resolve(q);
                songSd = SkillAt(q.Sd.Id); songZone = Zones.Find(z => z.Friendly && z.Owner == p.Id && z.Skill != null && z.Skill.Sit);
                pend = null; p.State = "song"; p.StateT = 0; p.CastDur = (songSd.Ticks ?? 0) * (songSd.Every ?? 1); songBeat = 0; Rev++;
                if (songZone == null || !(p.CastDur > 0)) { StopSong(); return false; }
                // Vùng không tự tan trước khúc; khúc dừng thì StopSong bỏ vùng
                songZone.Dur = p.CastDur + 1;
            }
            // Tấu: nhịp k ở giây k × Every kể từ lúc bắt đầu tấu, đủ Ticks nhịp thì khúc xong
            int n = (int)(songSd.Ticks ?? 0); double ev = songSd.Every ?? 1;
            while (songBeat < n && p.StateT >= songBeat * ev - 1e-9)
            {
                // Nội lực trừ theo nhịp như vũ đạo; không đủ thì dừng
                if (Tr(songSd.Drain))
                {
                    double need = songSd.Drain.Value * ev;
                    if (p.Mp < need) { Log(songSd.Name + " dừng vì hết nội lực.", "info"); StopSong(); return true; }
                    p.Mp -= need;
                }
                songBeat++;
                var z = songZone; z.X = p.X; z.Y = p.Y;
                // Mỗi nhịp khúc là một kích, gieo lên tầng riêng (ZoneKich)
                var (ks, kc) = ZoneKich(z, p); ZoneHitAll(z, p, ks, kc);
                if (Dead) return true;
                // Dòng nhịp thứ hai (SkillDef.Stream: luồng cầm khí thẳng của Thiên Âm Trấn Hồn Khúc từ cấp 11), cứ StreamEvery giây một luồng
                if (songSd.Stream != null && SkillLv(songSd.Id) >= (songSd.StreamFrom ?? 1))
                {
                    double se = songSd.StreamEvery ?? 2;
                    if (Math.Floor(songBeat * ev / se + 1e-9) > Math.Floor((songBeat - 1) * ev / se + 1e-9)) SongStream(p);
                }
            }
            if (p.StateT < p.CastDur - 1e-9) return true;
            StopSong(); return false;
        }
        /// <summary>Một luồng cầm khí thẳng (SkillDef.Stream): xuyên thấu, hướng về kẻ địch gần nhất trong tầm (không có thì hướng mặt), số liệu chiêu con</summary>
        void SongStream(Actor p)
        {
            var s0 = Skills.SKILL[songSd.Stream]; if (s0 == null) return; var ss = Skills.At(s0, SkillLv(songSd.Id)); double rg = ss.Range > 0 ? ss.Range : 7;
            Actor t = null; double bd = rg; foreach (var m in Mobs) { if (m.Hp <= 0 || IsProp(m)) continue; double d = Dist(p.X, p.Y, m.X, m.Y); if (d < bd) { bd = d; t = m; } }
            double a = t != null ? JsMath.Atan2(t.Y - p.Y, t.X - p.X) : p.Dir;
            Emit(new CastEvent { Skill = songSd.Id, X = p.X, Y = p.Y });
            Projs.Add(new Projectile { Id = nid++, X = p.X, Y = p.Y, Vx = JsMath.Cos(a) * 13, Vy = JsMath.Sin(a) * 13, Left = rg, Owner = p.Id, Skill = ss, Coef = ss.Coef, Pierce = true, Hit = new List<double>(), Fx = songSd.Fx, Color = songSd.Color, Friendly = true, R = 0.6 * Skills.PROJ_HIT_K });
        }
    }
}
