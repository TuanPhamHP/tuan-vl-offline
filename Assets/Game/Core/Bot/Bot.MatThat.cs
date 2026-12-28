// Auto ở Mật thất sư môn, Sát Thủ Đường và truy nã sát thủ (docs/thiet-ke/mat-that-sat-thu.md), cùng luật với Kiếm Đãng Yến Vân (Bot.YenVan.cs):
//  - đứng cạnh Tiếp dẫn sư môn của phái mình với auto chỉ đánh và nhặt thì sau BotConfig.DUNGEON_WAIT giây tự vào: có tiến độ lưu thì đọc tiến
//    độ, không thì vào độ khó cao nhất được chọn mà đủ điều kiện (tốn một lệnh bài sư môn). Trong mật thất: chờ vài giây cho người chơi kịp bấm
//    rồi bắt đầu ải, đánh thủ vệ, cao thủ (đích DungeonGoal); gục thì hồi sinh, tức là thua (auto không tự trả Sư môn mật thất lệnh để tiếp ải
//    [Đ]); xong hay thua thì rời;
//  - đứng cạnh Nam nhân thần bí ở Trúc Ty động 2 lúc Sát Thủ Đường mở, đủ điều kiện thì vào; trong đường đánh boss, Kim bài sát thủ, đứng gần
//    rương thì mở, hết giờ thì rời;
//  - tự làm một lượt truy nã sát thủ (KillerRun): chỉ khi người chơi bấm nút riêng ở hàng sát thủ của tab Truy nã hay ở hội thoại Bộ đầu. Tự
//    làm truy nã quái (Hunt) không đụng tới sát thủ nữa (chủ dự án 28/12/2026: "tôi dùng auto truy nã nó cứ làm lộn xộn", vì hễ Bộ đầu công bố
//    là auto bỏ lệnh quái chạy đi bắt sát thủ, về trả rồi năm phút sau lại nhận sát thủ mới).
// Chỉ gọi lệnh công khai của Game. Sim bật AutoQuest, không đứng cạnh các NPC này và không bấm nút sát thủ nên không làm các việc trên.
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Bot
{
    public partial class Bot
    {
        double mtWait, stdWait;

        /// <summary>Đứng cạnh Tiếp dẫn sư môn của phái mình: đủ điều kiện thì chờ BotConfig.DUNGEON_WAIT giây rồi vào mật thất</summary>
        bool MtTownThink(double dt)
        {
            var g = G; var f = MatThat.Faction(g.C.Sect);
            if (g.Dungeon != null || f == null || !g.NearNpc(f.Npc)) { mtWait = 0; return false; }
            bool load = g.MtSaved.Diff > 0; int diff = load ? 0 : MtPickDiff();
            if (g.MtWhy(diff, load) != null) { mtWait = 0; return false; }
            Set("Chờ vào " + MatThat.NAME);
            if ((mtWait += dt) >= BotConfig.DUNGEON_WAIT) { mtWait = 0; if (load) g.MtLoad(); else g.EnterMatThat(diff); }
            return true;
        }
        /// <summary>Độ khó cao nhất được chọn theo cấp mà đủ điều kiện vào ải 1; không có thì độ khó 1</summary>
        int MtPickDiff()
        {
            var g = G; for (int d = MatThat.StartMax(g.C.Lvl); d >= 1; d--) if (g.MtStageWhy(d) == null) return d;
            return 1;
        }
        /// <summary>Việc riêng của mật thất mỗi lần nghĩ; true là nhịp này đã xử lý (không đánh, không đi)</summary>
        bool MtThink(double dt)
        {
            var g = G; var t = g.Dungeon?.Mt; if (t == null) return false;
            if (t.Phase == "prep" || t.Phase == "short")
            {
                var why = g.MtStartWhy();
                if (why != null) { Set("Mật thất: " + why); if ((dunWait += dt) >= BotConfig.DUNGEON_WAIT * 2) { dunWait = 0; g.MtLeave(); } return true; }
                Set($"Chờ bắt đầu {MatThat.DIFF_NAME[t.Diff]} ải {t.Stage}");
                if ((dunWait += dt) >= BotConfig.DUNGEON_WAIT) { dunWait = 0; g.MtStart(); }
                return true;
            }
            if (t.Phase == "end")
            {
                Set("Rời mật thất");
                if ((dunWait += dt) >= BotConfig.DUNGEON_WAIT) { dunWait = 0; g.MtLeave(); }
                return true;
            }
            dunWait = 0; return false;
        }

        /// <summary>Đứng cạnh Nam nhân thần bí lúc Sát Thủ Đường mở: đủ điều kiện thì chờ BotConfig.DUNGEON_WAIT giây rồi vào</summary>
        bool StdTownThink(double dt)
        {
            var g = G;
            if (g.Dungeon != null || !g.NearNpc(SatThu.NPC_STD) || g.StdWhy() != null) { stdWait = 0; return false; }
            Set("Chờ vào " + SatThu.STD_NAME);
            if ((stdWait += dt) >= BotConfig.DUNGEON_WAIT) { stdWait = 0; g.EnterStd(); }
            return true;
        }
        /// <summary>Việc riêng của Sát Thủ Đường: mở rương đứng gần, chờ sát thủ ra, hết giờ thì rời; true là nhịp này đã xử lý</summary>
        bool StdThink(double dt)
        {
            var g = G; var s = g.Dungeon?.Std; if (s == null) return false;
            if (g.Dead) return false;
            var ch = g.StdNearChest(); if (ch != null && g.StdOpenWhy(ch.Id) == null) { g.StdOpen(ch.Id); return true; }
            if (s.Phase == "end") { Set("Rời " + SatThu.STD_NAME); if ((dunWait += dt) >= BotConfig.DUNGEON_WAIT) { dunWait = 0; g.StdLeave(); } return true; }
            if (s.Phase == "ready") { Set("Chờ sát thủ xuất hiện"); dunWait = 0; return true; }
            dunWait = 0; return false;
        }

        /* ---------- Một lượt truy nã sát thủ (KillerRun) ---------- */
        /// <summary>
        /// Đang tự làm một lượt truy nã sát thủ (nút riêng, chủ dự án 28/12/2026): chưa nhận thì về Bộ đầu nhận, đi hạ sát thủ, về trả, rồi tự tắt
        /// cờ và làm tiếp việc trước đó (truy nã quái nếu Hunt đang bật, việc sư môn, auto thường). Bấm lúc auto đang tắt thì xong lượt cũng tắt
        /// auto. Người chơi tự di chuyển, chết liên tiếp, quá 30 phút hay Bộ đầu không giao được thì thôi lượt. Dữ liệu của bot, không lưu: tải
        /// lại game là tắt
        /// </summary>
        public bool KillerRun { get; private set; }
        /// <summary>Lúc bấm: auto đang tắt; map auto chỉ đánh và nhặt đang giữ (xong lượt thì quay lại); số lần trả sát thủ đã có; đã nhận việc trong lượt</summary>
        bool stWasOff, stTook; string stBack; double stDone0;
        /// <summary>Tới gần sát thủ chừng này ô thì đánh hắn: sát thủ truy nã đứng yên, không tự đánh trước (Game.StPassive)</summary>
        const double KILLER_R = 7;

        /// <summary>Bắt đầu một lượt truy nã sát thủ (bật auto nếu đang tắt); trả lý do không bắt đầu được, null là đã bắt đầu</summary>
        public string StartKiller()
        {
            var g = G; var c = g.C;
            if (g.Testing != null) return "Đang thử võ công.";
            if (KillerRun) return null;
            if (g.Dungeon != null) return "Đang ở trong phó bản, ra ngoài rồi hãy truy nã sát thủ.";
            if (g.Bf != null) return "Đang ở chiến trường.";
            if (g.StState == 0) { var w = g.StOfferWhy(); if (w != null) return w; }
            stWasOff = !On; stBack = On && Simple && !g.Town ? anchorMap ?? g.Map.Def.Id : null;
            stDone0 = c.Mats[SatThu.K_DONE]; stTook = g.StState >= 1;
            if (!On) Start();
            KillerRun = true; Paused = 0; deathsAt = new List<double>(); Set("Truy nã sát thủ"); g.Log("Auto đi một lượt truy nã sát thủ.", "bot"); return null;
        }
        /// <summary>Thôi lượt truy nã sát thủ, why là dòng nhật ký. Bấm lúc auto đang tắt thì tắt lại; không thì làm tiếp việc trước đó</summary>
        public void StopKiller(string why = null)
        {
            if (!KillerRun) return; var g = G; KillerRun = false;
            if (stWasOff) { if (why != null) g.Log(why, "bot"); Stop(); return; }
            if (why != null) g.Log(why + (Hunt ? " Làm tiếp truy nã quái." : SectRun ? " Làm tiếp việc sư môn." : " Auto làm tiếp việc cũ."), "bot");
            // Auto chỉ đánh và nhặt: quay lại map đang giữ lúc bấm, giữ mốc cũ (như WbBack của boss thế giới)
            var back = stBack; stBack = null;
            if (back != null && back != g.Map.Def.Id && g.CanTravel(back)) { backTo = back; reanchor = false; Set("Quay lại " + World.MAP[back].Name); if (!g.Travel(back) && !g.Town) g.Travel(World.HubOf(g.Map.Def.Id)); }
        }
        /// <summary>Trả xong hay việc hỏng thì thôi lượt; trong thành thì nhận, trả ở Bộ đầu, lên đường; ngoài bãi thì DoField theo KillerGoal</summary>
        void ThinkKiller(double dt)
        {
            var g = G; double st = g.StState;
            if (st >= 1) stTook = true;
            else if (stTook)
            {
                // Việc về 0 sau khi đã nhận: trả xong thì số lần xong tăng, không thì quá 30 phút (Game.TickSatThu) hay bị bỏ
                StopKiller(G.C.Mats[SatThu.K_DONE] > stDone0 ? "Xong một lượt truy nã sát thủ." : "Truy nã sát thủ không thành, thôi lượt này.");
                return;
            }
            else { var w = g.StOfferWhy(); if (w != null) { StopKiller("Thôi truy nã sát thủ: " + w); return; } }
            if (g.Town && g.Duel == null) { KillerTown(dt); return; }
            DoField(dt);
        }
        /// <summary>Trong thành: trả, nhận ở Bộ đầu thành này (không có thì thành gần nhất có Bộ đầu, GoTalk); đang truy thì thần hành tới map sát thủ</summary>
        void KillerTown(double dt)
        {
            var g = G; double st = g.StState;
            if (st == 2) { GoTalk("bounty", "Trả truy nã sát thủ", () => g.StTurnIn()); return; }
            if (st == 0) { GoTalk("bounty", "Nhận truy nã sát thủ", () => { if (!g.StAccept()) StopKiller("Bộ đầu chưa giao được truy nã sát thủ, thôi lượt này."); }); return; }
            var go = KillerGoal(); if (go.Map == g.Map.Def.Id) { DoField(dt); return; }
            Set("Lên đường: " + go.Label); if (!g.Travel(go.Map)) StopKiller("Không thần hành được tới " + World.MAP[go.Map]?.Name + ", thôi truy nã sát thủ.");
        }
        /// <summary>Đích của lượt sát thủ: map và ô sát thủ đứng (đã dựng thì theo hắn), quái là hắn; đã hạ hay chưa nhận thì ở lại map này (WhyTown đưa về thành)</summary>
        Goal KillerGoal()
        {
            var g = G; var sg = g.StGoal(); if (sg == null) return new Goal { Map = g.Map.Def.Id, Label = "Truy nã sát thủ" };
            return new Goal { Map = sg.Value.Map, Pt = sg.Value.At, Mob = g.StKillerMob, Label = "Truy nã " + g.StKillerName };
        }
        /// <summary>Lý do về thành của lượt sát thủ ("" là ở lại): đã hạ thì về trả, chưa nhận thì về nhận</summary>
        string KillerWhyTown() => G.StState == 2 ? "trả truy nã sát thủ" : G.StState == 0 ? "nhận truy nã sát thủ" : "";
        /// <summary>Sát thủ của lượt đang làm đứng gần (trong KILLER_R ô): đánh hắn dù hắn chưa đánh mình; null khi không có</summary>
        Actor KillerNear(Goal go)
        {
            var g = G; var p = g.Player; if (!KillerRun || string.IsNullOrEmpty(go.Mob) || go.Map != g.Map.Def.Id) return null;
            foreach (var m in g.Mobs) if (m.Hp > 0 && m.Def.Id == go.Mob && Dist(m.X, m.Y, p.X, p.Y) < KILLER_R) return m;
            return null;
        }
    }
}
