// Lớp hoạt động lôi đài của bộ não PK chung (docs/thiet-ke/loi-dai-ai.md mục 2, pk-ai.md mục 1; chủ dự án 26/12/2026: "bot pk lôi đài phải
// cực giỏi giống người pk"). Bộ não ở Game.Pk.Brain.cs (chọn chiêu, combo, giữ tầm, né, khinh công, bình); phần riêng của lôi đài ở đây:
// dựng bộ não lúc vào trận (tay nghề theo hạng ở Data/ArenaAi.cs, thân là DuelState, RNG quyết định là duelRng), đếm ngược, đối thủ luôn là
// người chơi, trash talk theo tình huống. Chỉ dùng lệnh, số như người chơi, ngẫu nhiên lấy từ duelRng và RNG câu nói riêng, không nhìn trước
// chuỗi ngẫu nhiên chiến đấu.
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
        /// <summary>Câu nói: lúc được nói câu kế, lúc được nói lại từng tình huống, các câu gần nhất</summary>
        double duelTalkAt; readonly Dictionary<string, double> duelSitAt = new Dictionary<string, double>(); readonly List<string> duelRecent = new List<string>();
        /// <summary>
        /// Bộ não PK chung của đấu thủ đang đấu (PkMind: cấp chiêu, RNG riêng cho lên tầng và hiệu ứng có xác suất, đồ nghề ngoài chiêu, khúc đàn,
        /// kế đánh theo nhánh, thân, tay nghề, quan sát người chơi; Game.Pk.*.cs)
        /// </summary>
        PkMind dm;

        /// <summary>Dựng bộ não lúc vào trận (StartDuel gọi sau khi có Duel và đấu thủ)</summary>
        void DuelBrainNew(Actor m)
        {
            var d = Duel; var ai = ArenaAi.TIERS[d.Tier];
            duelBrain = new PcState { Kit = FoeSkills(m), Cds = d.Cds, Knack = ai.Knack };
            duelTalkRng = new Rng(Js.ToInt32(C.Clock * 1000) ^ 0x51ab7a1); if (dm == null) dm = PkNew(m, d.Char); dm.Rng = new Rng(Js.ToInt32(C.Clock * 1000) ^ 0x2c9e33);
            PkBrainReset(dm, d, ai, duelRng, true, Player, (sit, sk, force) => FoeSay(sit, sk, force));
            dm.SeenPots = 0; duelTalkAt = 0; duelSitAt.Clear(); duelRecent.Clear();
            d.Stamina = ArenaAi.STAMINA;
            // Võ Tông lên đài với ô tụ khí đầy như người chơi vận sẵn trước khi lên đài (người chơi giữ ô khi đổi map) [Đ]
            dm.ChainT = 0; dm.ChainTier = 0; dm.LastLink = null; dm.Qi = PkQiMax(dm, duelBrain); dm.Chain = null; dm.ChainSeen.Clear();
        }

        /// <summary>
        /// Việc không tốn lượt của đấu thủ mỗi nhịp (TickDuel gọi, kể cả lúc đấu thủ bị choáng): bong bóng câu nói, đếm ngược, rồi phần chung
        /// của bộ não (PkAlways: hồi chiêu, nội lực, máu, thể lực, khinh công đang bay, quan sát người chơi, bình, câu nói)
        /// </summary>
        void FoeAlways(Actor m, double dt)
        {
            var d = Duel; var s = duelBrain; if (s == null) return;
            if (d.BubbleT > 0) { d.BubbleT -= dt; if (d.BubbleT <= 0) d.Bubble = null; }
            if (d.Wait > 0)
            {
                // Đếm ngược: nói câu vào trận
                if (d.Wait < Arena.READY - 0.8 && !duelSitAt.ContainsKey("vao")) FoeSay("vao", null, true);
                return;
            }
            PkAlways(m, dm, s, Player, dt);
        }

        /// <summary>Mỗi nhịp đấu thủ được hành động (TickMob gọi, không gọi khi đang choáng): đối thủ luôn là người chơi</summary>
        void FoeTick(Actor m, double dt)
        {
            var d = Duel; if (d.Wait > 0 || d.Over != null) return;
            if (duelBrain == null) DuelBrainNew(m);
            PkFight(m, dm, duelBrain, Player, dt);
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
