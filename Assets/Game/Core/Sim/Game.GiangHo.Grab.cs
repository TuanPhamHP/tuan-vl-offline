// Bot ảo thực hơn vòng 2 (docs/thiet-ke/giang-ho.md mục 14, G2; chủ dự án chốt 28/12/2026): người chơi ảo làm cùng bước nhiệm vụ với người
// chơi được giành vật nhiệm vụ và thủ lĩnh như tranh quái. Vật, thủ lĩnh bị giành biến đi rồi hiện lại sau GIANH_BACK_MIN..MAX giây (như quái
// mọc lại), nên người chơi và auto không bị kẹt; người chơi ảo giành không cho người chơi tiến độ. Bot tới gần vật thủ lĩnh thì gọi thủ lĩnh ra
// như người chơi (thủ lĩnh lao vào bot), hạ được là giành; người chơi hạ trước thì người chơi được tính như cũ.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Vật nhiệm vụ đang bị giành: vật (giữ nguyên chỗ, tên, bước) và lúc hiện lại (C.Clock)</summary>
        sealed class QGrab { public QObj O; public double Back; }
        readonly List<QGrab> qGrab = new List<QGrab>();
        /// <summary>Phần bot làm cùng bước với người chơi quyết giành (test đặt 1 để chắc chắn); mặc định GiangHo.GIANH_P</summary>
        public double GhGrabP = GiangHo.GIANH_P;
        /// <summary>Phần giành được thì cà khịa trên kênh Lân cận (test đặt 1 để chắc chắn); mặc định GiangHo.GIANH_SAY_P</summary>
        public double GhGrabSayP = GiangHo.GIANH_SAY_P;

        /// <summary>Vật của việc id đang bị giành (chờ hiện lại) ở chỗ nào; null là không có. Auto tới đó đứng chờ vật hiện lại</summary>
        public Pt QuestGrabAt(string id) { foreach (var g in qGrab) if (g.O.Quest == id) return new Pt(g.O.X, g.O.Y); return null; }
        /// <summary>Giây còn lại tới khi vật của việc id hiện lại; 0 là không có vật nào đang bị giành</summary>
        public double QuestGrabLeft(string id) { double l = 0; foreach (var g in qGrab) if (g.O.Quest == id) l = Math.Max(l, g.Back - C.Clock); return Math.Max(0, l); }

        /// <summary>Số vật của bước step việc id đang bị giành</summary>
        int QuestGrabbed(string id, double step) { int n = 0; foreach (var g in qGrab) if (g.O.Quest == id && g.O.Step == step) n++; return n; }

        /// <summary>Vật o bị giành: biến khỏi map, GIANH_BACK_MIN..MAX giây sau hiện lại đúng chỗ (thủ lĩnh thì gọi lại được)</summary>
        void QuestGrab(QObj o)
        {
            if (!Qobjs.Contains(o)) return;
            Qobjs = Qobjs.FindAll(x => x != o); o.Mob = null; o.T = 0;
            qGrab.Add(new QGrab { O = o, Back = C.Clock + GiangHo.GIANH_BACK_MIN + GhNextA() * (GiangHo.GIANH_BACK_MAX - GiangHo.GIANH_BACK_MIN) });
            Rev++;
        }

        /// <summary>Mỗi nhịp: vật tới giờ thì hiện lại nếu người chơi vẫn đang làm đúng bước đó ở map này; vật của bước đã qua thì bỏ</summary>
        void QuestGrabTick()
        {
            for (int i = qGrab.Count - 1; i >= 0; i--)
            {
                var g = qGrab[i]; var st = C.Quests[g.O.Quest]; var s = Qstep(g.O.Quest);
                if (st == null || st.Step != g.O.Step || s == null || s.Map != Map.Def.Id) { qGrab.RemoveAt(i); continue; }
                if (C.Clock < g.Back) continue;
                qGrab.RemoveAt(i); Qobjs = new List<QObj>(Qobjs) { g.O }; Rev++;
                if (Dist(g.O.X, g.O.Y, Player.X, Player.Y) < GiangHo.LN_R) Log((string.IsNullOrEmpty(g.O.Name) ? "Vật nhiệm vụ" : g.O.Name) + " đã hiện lại.", "quest");
            }
        }

        /// <summary>Quái m là thủ lĩnh nhiệm vụ của người chơi (vật thủ lĩnh đã gọi nó ra)</summary>
        QObj ChiefOf(Actor m) { if (Qobjs.Count == 0) return null; foreach (var o in Qobjs) if (o.Mob == m.Id) return o; return null; }

        /// <summary>Thủ lĩnh do người chơi ảo hạ (PcKillMob): người chơi không được tiến độ, vật thủ lĩnh biến rồi hiện lại sau một lúc</summary>
        void ChiefKilledByPc(Actor m, Actor by)
        {
            var o = ChiefOf(m); if (o == null) return;
            QuestGrab(o);
            Log($"{m.Name} đã bị {by?.Name ?? "người khác"} hạ trước.", "quest");
            if (by != null && pcs.TryGetValue(by.Id, out var s)) PcGrabSay(by, s);
        }

        /// <summary>Bot này đang làm đúng việc, đúng bước người chơi đang làm, và quyết giành (PcState.Grab)</summary>
        bool PcSameStep(PcState s)
        {
            var q = s.G.Q; if (s.G.Act != "nhiemvu" || q == null || C.Quests == null) return false;
            var st = C.Quests[q.Def.Id]; return st != null && st.Step == q.Step;
        }

        /// <summary>Vật nhiệm vụ của người chơi ứng với bước bot đang làm (cùng việc, cùng bước) ở map này; null là không có</summary>
        QObj PcGrabObj(PcState s)
        {
            if (!PcSameStep(s) || Qobjs.Count == 0) return null;
            var q = s.G.Q; QObj best = null; double bd = double.MaxValue;
            foreach (var o in Qobjs)
            {
                if (o.Quest != q.Def.Id || o.Step != q.Step || o.Kind == "defend") continue;
                double d = Dist(o.X, o.Y, Player.X, Player.Y); if (d < bd) { bd = d; best = o; }
            }
            return best;
        }

        void PcGrabSay(Actor a, PcState s)
        {
            if (GhChatK > 0 && GhNextA() < GhGrabSayP && Dist(a.X, a.Y, Player.X, Player.Y) < GiangHo.LN_R + 4) GhSay(s.G, "ln", "nv_gianh", 0.4 + GhNextA());
        }

        /// <summary>
        /// Kịch bản giành (job "gianh"): đi tới vật của người chơi. Vật tới nơi, điều tra: đứng tìm một lúc rồi lấy mất (vật biến, hiện lại sau);
        /// thủ lĩnh: tới gần thì gọi ra (lao vào bot), rồi đánh như đánh quái (PcTarget cho đánh thủ lĩnh dù nó đang nhắm người chơi). Vật đã mất
        /// (người chơi lấy trước, đã bị giành) thì thôi, sang bước sau sớm
        /// </summary>
        bool PcGrabTick(Actor a, PcState s, double dt, bool think)
        {
            var o = s.GrabObj;
            if (o == null || !Qobjs.Contains(o)) { s.GrabObj = null; s.Job = null; PcQuestHurry(s); return false; }
            if (o.Kind == "elite")
            {
                // Thủ lĩnh đã ra (ai gọi cũng được): để phần đánh quái lo, mốc là chỗ vật
                if (Tr(o.Mob)) { s.Ax = o.X; s.Ay = o.Y; a.Path = new List<Pt>(); return false; }
                if (Dist(a.X, a.Y, o.X, o.Y) < 8) { CallElite(o, a); s.Ax = o.X; s.Ay = o.Y; s.ScanAt = 0; a.Path = new List<Pt>(); return false; }
                PcMove(a, s, dt, think); return true;
            }
            if (PcMove(a, s, dt, think)) return true;
            if (!s.Arrive) { s.Arrive = true; s.JobT = 1 + GhNextA() * 1.5; PcEmote(a, s, CLIP_HAI, s.JobT + 0.5, o.X, o.Y); return true; }
            if ((s.JobT -= dt) > 0) return true;
            QuestGrab(o); s.GrabObj = null; s.Job = null; s.Emote = null;
            PcGrabSay(a, s); PcQuestHurry(s);
            return true;
        }
    }
}
