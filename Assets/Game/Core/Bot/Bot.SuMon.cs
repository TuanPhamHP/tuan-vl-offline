// Tự làm việc sư môn (nút Bắt đầu, Dừng ở dòng sư môn của bảng theo dõi, chủ dự án 27/12/2026), theo đúng kiểu tự làm truy nã quái (Bot.Hunt):
// về sứ giả môn phái nhận việc, đi làm (hạ quái, thu vật phẩm, đưa thư), trả việc rồi nhận việc tiếp, lặp tới khi hết lượt trong ngày hay
// gặp việc không làm được thì dừng hẳn auto kèm một dòng nhật ký nói lý do. Người chơi tự di chuyển, hay chết liên tiếp thì cũng dừng. Không
// chạy cùng truy nã quái (bật cái này thì tắt cái kia), không làm nhiệm vụ khác, không mặc, bán, phân giải đồ. Dùng lại luồng sư môn của auto chung
// (SectJob, Envoy, WatchSect); không lưu, tải lại game là tắt. Chỉ gọi lệnh công khai của Game (Game.SectTask.cs).
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Bot
{
    public partial class Bot
    {
        /// <summary>Đang tự làm việc sư môn (Bot.SuMon.cs); không bật cùng lúc với Hunt</summary>
        public bool SectRun { get; private set; }
        /// <summary>Đang ở chế độ một việc (tự làm truy nã quái, việc sư môn, một lượt truy nã sát thủ, tự trồng cây): chỉ làm việc đó, không đi boss thế giới, không đụng tới đồ</summary>
        bool Errand => Hunt || SectRun || KillerRun || PlantRun;

        const string SECT_MOVED = "Tự di chuyển nên dừng việc sư môn.";
        const string SECT_NO_SECT = "Chưa nhập môn nên chưa có việc sư môn.";
        static string SectDoneMsg() => "Hôm nay đã trả đủ " + Js.Grp(Economy.SUMON_DAILY) + " việc sư môn.";
        static string SectDeathsMsg() => "Chết " + Js.Grp(BotConfig.ANCHOR_DEATHS) + " lần liên tiếp khi làm việc sư môn, dừng việc sư môn.";
        /// <summary>Lý do của DropSect ("không tới được người nhận thư", "làm mãi không nhích") thành câu dừng</summary>
        static string SectStuckMsg(string why) => "Dừng việc sư môn: " + why + ".";

        /// <summary>Bắt đầu tự làm việc sư môn (bật auto nếu đang tắt, tắt tự làm truy nã quái); trả lý do không bắt đầu được, null là đã bắt đầu</summary>
        public string StartSect()
        {
            var g = G; if (g.Testing != null) return "Đang thử võ công.";
            if (!g.SectTaskOpen) return SECT_NO_SECT;
            if (g.SectTaskNow == null && g.SectTaskLeft <= 0) return SectDoneMsg();
            if (!On) Start();
            Hunt = false; PlantRun = false; SectRun = true; stWasOff = false; Paused = 0; deathsAt = new List<double>(); sectN = -1; sectT = 0;
            Set("Việc sư môn"); g.Log("Bắt đầu tự làm việc sư môn.", "bot"); return null;
        }
        /// <summary>Dừng tự làm việc sư môn và tắt auto; why là dòng nhật ký nói lý do</summary>
        public void StopSect(string why = null) { if (!SectRun) return; if (why != null) G.Log(why, "bot"); Stop(); }

        /// <summary>Hết lượt hay chưa nhập môn thì dừng; việc mãi không nhích thì dừng (WatchSect); trong thành thì gặp người, lên đường; ngoài bãi thì DoField theo SectRunGoal</summary>
        void ThinkSect(double dt)
        {
            var g = G;
            if (!g.SectTaskOpen) { StopSect(SECT_NO_SECT + " Dừng việc sư môn."); return; }
            if (g.SectTaskNow == null && g.SectTaskLeft <= 0) { StopSect(SectDoneMsg() + " Dừng việc sư môn."); return; }
            WatchSect(dt); if (!SectRun) return;
            if (g.Town && g.Duel == null) { SectTown(); return; }
            DoField(dt);
        }
        /// <summary>Trong thành: nhận, trả việc ở sứ giả, đưa thư (SectJob); việc hạ quái, thu vật phẩm thì thần hành tới bãi</summary>
        void SectTown()
        {
            var g = G; var t = g.SectTaskNow;
            var sj = SectJob(true); if (!SectRun) return;
            if (sj != null)
            {
                // Sứ giả không gieo được việc nào (không còn bãi, người nhận thư nào) thì dừng, không đứng hỏi mãi
                if (t == null) GoTalk(sj.Npc, sj.Label, () => { if (!g.AcceptSectTask()) StopSect("Sứ giả chưa giao được việc sư môn nào hợp sức, dừng việc sư môn."); });
                else GoTalk(sj.Npc, sj.Label, sj.Act);
                return;
            }
            if (t == null || g.SectTaskReady) { StopSect("Không thấy sứ giả môn phái nào tới được, dừng việc sư môn."); return; }
            var go = SectRunGoal(); if (go.Map == g.Map.Def.Id) { StopSect("Không thấy bãi quái của việc sư môn, dừng việc sư môn."); return; }
            Set("Lên đường: " + go.Label); if (!g.Travel(go.Map)) StopSect("Không thần hành được tới " + World.MAP[go.Map].Name + ", dừng việc sư môn.");
        }
        /// <summary>Bãi quái của việc đang làm (hạ quái, thu vật phẩm, không xét cấp như truy nã quái); việc khác thì ở lại map này (SectWhyTown đưa về thành)</summary>
        Goal SectRunGoal()
        {
            var g = G; var t = g.SectTaskNow;
            if (t != null && t.Kind != "talk" && t.N < t.Need && World.MAP[t.Map ?? ""] != null && World.MOBS[t.Mob ?? ""] != null)
                return new Goal { Map = t.Map, Mob = t.Mob, Label = "Sư môn: " + g.SectTaskLabel() };
            return new Goal { Map = g.Map.Def.Id, Label = "Việc sư môn" };
        }
        /// <summary>Lý do về thành của tự làm việc sư môn ("" là ở lại bãi): trả, nhận việc, đưa thư; không thấy sứ giả thì về thành gần nhất để SectTown báo dừng</summary>
        string SectWhyTown(out string town)
        {
            var g = G; var sj = SectJob(true); town = sj?.Map;
            if (!SectRun) return "";
            if (sj != null) return sj.Label.Substring(0, 1).ToLowerInvariant() + sj.Label.Substring(1);
            var t = g.SectTaskNow; if (t != null && !g.SectTaskReady) return "";
            town = World.HubOf(g.Map.Def.Id); return t == null ? "nhận việc sư môn" : "trả việc sư môn";
        }
    }
}
