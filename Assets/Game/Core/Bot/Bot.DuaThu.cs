// Auto đưa thư hằng ngày cho Dã Tẩu (Data/DuaThu.cs, Sim/Game.DuaThu.cs, docs/thiet-ke/nhiem-vu-jx2.md mục 3; chủ dự án giao 29/12/2026), bật
// tắt bằng công tắc riêng BotCfg.LetterJobs: rảnh tay thì tới Dã Tẩu gần nhất (thành đang đứng trước) nhận thư (DuaThuTake), tới người nhận
// (thần hành sang thành khác khi cần) nói chuyện là giao (Talk, như nút "Kể lại sự việc"), lặp tới đủ DuaThu.PER_DAY lá trong ngày. Đang cầm
// thư thì đi giao trước, không chờ rảnh tay. Chỉ gọi lệnh công khai của Game.
//
// Hai chế độ:
// - Auto làm việc (BotCfg.AutoQuest, sim): việc đưa thư nằm trong chuỗi việc gặp người của WhyTown, DoTown, sau nhiệm vụ, việc sư môn, việc
//   hằng ngày của Sứ Giả và Thương Hội, trước truy nã quái [Đ]: thưởng mỗi lá nhỏ, mỗi lá xong nhanh, nên nhường việc có bộ đếm bỏ việc riêng.
//   Rảnh tay như việc sư môn: nhận thư mới khi đang ở thành, hay ngoài bãi mà không còn bước nhiệm vụ nào làm được.
// - Chỉ đánh và nhặt (mặc định trong game): DtHold rời chỗ đang đánh đi đưa thư rồi quay lại map cũ như boss thế giới. Xét sau boss thế giới,
//   Lan Hoa, Ngôi Sao, Hoàng Kim, lượt truy nã sát thủ [Đ]; không làm khi đang tự làm truy nã quái, việc sư môn, trong phó bản, chiến trường,
//   lôi đài, lúc thử võ công hay bị cấm vào thành vì điểm PK. Ngoài bãi thì đánh xong đám đang vây rồi mới đi. Đi bộ trong thành bằng MoveTo,
//   không qua GoNpc, để App không mở bảng nói chuyện mỗi lần tới NPC.
// Game chưa có lệnh bỏ thư, nên khác DAILY_GIVEUP của Bot.SuGia: không tới được người nhận, Dã Tẩu không giao được thư, hay làm mãi
// DT_PATIENCE giây không xong lá nào thì auto thôi đưa thư tới hết phiên (bật lại auto là thử lại), lá đang cầm để người chơi tự đưa [Đ].
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Bot
{
    public partial class Bot
    {
        /// <summary>Giây auto lo việc đưa thư mà không xong lá nào (không nhận được, không giao được) thì thôi trong phiên</summary>
        const double DT_PATIENCE = 600;
        /// <summary>Ngoài bãi bị vây liên tục quá chừng này giây mà máu còn trên BUSY_HP thì vẫn đi đưa thư, không chờ hết quái</summary>
        const double DT_BUSY = 20;
        /// <summary>Thôi đưa thư trong phiên này (DtQuit); Start đặt lại</summary>
        bool dtOff;
        /// <summary>Tiến độ lần trước (số lá đã đưa, người nhận đang cầm) và số giây không nhích; lần cuối auto lo việc đưa thư (c.Clock)</summary>
        double dtKey = -1, dtT, dtSeen = -1, dtBusy;
        /// <summary>Chế độ chỉ đánh và nhặt: map quay lại khi xong (null là chưa rời chỗ cũ); chỗ đứng cũ khi bắt đầu từ trong thành</summary>
        string dtReturn; Pt dtFrom;

        /// <summary>Auto được đưa thư: công tắc bật, chưa thôi trong phiên, đã mở việc đưa thư hằng ngày</summary>
        bool DtOn() => Cfg.LetterJobs && !dtOff && G.DuaThuOpen();
        string DtCount() => Js.Grp(G.DuaThuDone() + 1) + "/" + Js.Grp(DuaThu.PER_DAY);

        /// <summary>Dã Tẩu auto tới nhận thư: người ở thành gần nhất của map đang đứng, không có thì người đầu tiên còn tới được</summary>
        NpcDef DtGiver()
        {
            var g = G; string hub = World.HubOf(g.Map.Def.Id); NpcDef best = null;
            foreach (var id in DuaThu.GIVERS)
            {
                var n = World.Npc(id); if (n == null || npcBan.Contains(id) || !g.CanTravel(n.Map)) continue;
                if (n.Map == hub) return n;
                if (best == null) best = n;
            }
            return best;
        }

        /// <summary>
        /// Việc đưa thư cần gặp người: đang cầm thư thì giao (luôn làm), không thì nhận lá mới ở Dã Tẩu (chỉ khi `free` và hôm nay chưa đủ
        /// lá). Người nhận không tới được thì thôi trong phiên. Không có việc thì null
        /// </summary>
        TownTask DtJob(bool free)
        {
            if (!DtOn()) return null; var g = G; string to = g.DuaThuTo();
            if (to != null)
            {
                var n = World.Npc(to);
                if (n == null || !World.IsTown(n.Map) || !g.CanTravel(n.Map) || npcBan.Contains(n.Id)) { DtQuit("không tới được " + (n?.Name ?? to) + ", người nhận lá thư đang cầm"); return null; }
                string nid = n.Id; return new TownTask { Npc = nid, Map = n.Map, Label = "Đưa thư: gửi " + n.Name + " (" + DtCount() + ")", Act = () => g.Talk(nid) };
            }
            if (!free || g.DuaThuDone() >= DuaThu.PER_DAY) return null;
            var gv = DtGiver(); if (gv == null) return null;
            string gid = gv.Id;
            return new TownTask
            {
                Npc = gid, Map = gv.Map, Label = "Đưa thư: nhận thư ở Dã Tẩu (" + DtCount() + ")",
                Act = () => { if (!g.DuaThuTake(gid)) DtQuit("Dã Tẩu không giao được thư"); },
            };
        }
        /// <summary>Lý do về thành của việc đưa thư (WhyTown)</summary>
        string DtReason() { var to = G.DuaThuTo(); return to != null ? "đưa thư cho " + Quests.NpcName(to) : "nhận thư ở Dã Tẩu"; }

        /// <summary>Lâu không xong lá nào trong lúc auto lo việc đưa thư thì thôi trong phiên, để không đi đi lại lại mãi</summary>
        void WatchDt(double dt)
        {
            var g = G; if (!DtOn()) { dtKey = -1; dtT = 0; return; }
            double key = g.DuaThuDone() * 1000 + System.Array.IndexOf(DuaThu.TO, g.DuaThuTo()) + 1;
            if (key != dtKey) { dtKey = key; dtT = 0; return; }
            // Nhịp nghĩ trước auto không lo việc đưa thư (đang làm việc khác, chờ thần hành) thì không tính giờ
            if (g.C.Clock - dtSeen > 0.5) return;
            if ((dtT += dt) > DT_PATIENCE) DtQuit("làm mãi " + Js.Grp(DT_PATIENCE / 60) + " phút không xong lá thư nào");
        }
        void DtQuit(string why)
        {
            dtOff = true; dtKey = -1; dtT = 0;
            G.Log("Auto thôi đưa thư cho Dã Tẩu trong phiên này vì " + why + ".", "bot");
        }

        /// <summary>
        /// Chế độ chỉ đánh và nhặt: còn việc đưa thư thì rời chỗ đang đánh đi nhận, giao thư (true là nhịp này đã lo việc đó); hết việc thì
        /// quay lại map cũ (DtBack)
        /// </summary>
        bool DtHold(double dt)
        {
            var g = G;
            // Việc khác cầm lái (auto làm nhiệm vụ của sim, tự làm truy nã quái, việc sư môn, truy nã sát thủ): quên chỗ quay lại
            if (!Simple || Errand) { dtReturn = null; dtFrom = null; return false; }
            // Phó bản, lôi đài, thử võ công: tạm ngưng, xong thì làm tiếp
            if (g.Dungeon != null || g.Duel != null || g.Testing != null) return false;
            WatchDt(dt);
            var t = g.PkTownBan ? null : DtJob(true); if (t == null) return DtBack();
            var p = g.Player; string here = g.Map.Def.Id;
            if (dtReturn == null)
            {
                if (!g.Town)
                {
                    int at = Attackers().Count; dtBusy = at == 0 ? 0 : dtBusy + dt;
                    if (at > 0 && !(dtBusy > DT_BUSY && p.Hp > p.St.HpMax * BUSY_HP)) return false;
                    // Chưa có mốc ở map này (vừa bật auto, người chơi vừa tự đổi map): lấy chỗ đang đứng làm mốc để quay lại đúng chỗ
                    if (anchor == null || anchorMap != here) { anchor = new Pt(p.X, p.Y); anchorMap = here; }
                }
                dtReturn = anchorMap ?? here; dtFrom = g.Town ? new Pt(p.X, p.Y) : null; dtBusy = 0;
                g.Log("Auto đi đưa thư cho Dã Tẩu (hôm nay đã đưa " + Js.Grp(g.DuaThuDone()) + "/" + Js.Grp(DuaThu.PER_DAY) + " lá).", "bot");
            }
            DtGo(t);
            return true;
        }
        /// <summary>
        /// Tới NPC của việc đưa thư rồi làm việc đó: NPC ở thành khác thì thần hành tới; cùng thành thì đi bộ tới (MoveTo), đứng sát thì làm.
        /// Đi mãi NPC_PATIENCE giây không tới thì bỏ NPC đó trong phiên như GoTalk
        /// </summary>
        void DtGo(TownTask t)
        {
            var g = G; var c = g.C; var n = World.Npc(t.Npc); string here = g.Map.Def.Id; Set(t.Label); dtSeen = c.Clock;
            if (n.Map != here) { if (!g.Travel(n.Map) && !g.Town) g.Travel(World.HubOf(here) ?? World.HOME); return; }
            if (g.NearNpc(n.Id)) { npcTry = null; if (g.Player.Path.Count > 0 || g.Order != null) g.Stop(); t.Act(); return; }
            if (npcTry != n.Id || c.Clock - npcTryLast > 5) { npcTry = n.Id; npcTry0 = c.Clock; }
            npcTryLast = c.Clock;
            if (c.Clock - npcTry0 > NPC_PATIENCE) { npcTry = null; npcBan.Add(n.Id); g.Log("Auto không tới được " + n.Name + " ở " + g.Map.Def.Name + ", bỏ qua trong phiên này.", "bot"); return; }
            if (g.Player.Path.Count == 0) g.MoveTo(n.X, n.Y);
        }
        /// <summary>
        /// Xong việc đưa thư (hay tắt công tắc): quay lại map cũ, ThinkSimple đi tiếp theo backTo nếu thần hành thẳng không được; bắt đầu từ
        /// trong thành thì đi bộ về chỗ đứng cũ. true là nhịp này đã ra lệnh thần hành
        /// </summary>
        bool DtBack()
        {
            if (dtReturn == null) return false;
            var g = G; var p = g.Player; var back = dtReturn; var from = dtFrom; dtReturn = null; dtFrom = null; dtBusy = 0;
            if (g.Map.Def.Id == back) { if (from != null && Dist(from.X, from.Y, p.X, p.Y) > 2) g.MoveTo(from.X, from.Y); return false; }
            if (!g.CanTravel(back)) return false;
            backTo = back; Set("Quay lại " + World.MAP[back].Name);
            if (!g.Travel(back) && !g.Town) g.Travel(World.HubOf(g.Map.Def.Id) ?? World.HOME);
            return true;
        }
    }
}
