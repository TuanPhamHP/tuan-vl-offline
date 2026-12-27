// Auto ở Mật thất sư môn, Sát Thủ Đường và truy nã sát thủ (docs/thiet-ke/mat-that-sat-thu.md), cùng luật với Kiếm Đãng Yến Vân (Bot.YenVan.cs) và
// tự làm truy nã (Hunt):
//  - đứng cạnh Tiếp dẫn sư môn của phái mình với auto chỉ đánh và nhặt thì sau BotConfig.DUNGEON_WAIT giây tự vào: có tiến độ lưu thì đọc tiến
//    độ, không thì vào độ khó cao nhất được chọn mà đủ điều kiện (tốn một lệnh bài sư môn). Trong mật thất: chờ vài giây cho người chơi kịp bấm
//    rồi bắt đầu ải, đánh thủ vệ, cao thủ (đích DungeonGoal); gục thì hồi sinh, tức là thua (auto không tự trả Sư môn mật thất lệnh để tiếp ải
//    [Đ]); xong hay thua thì rời;
//  - đứng cạnh Nam nhân thần bí ở Trúc Ty động 2 lúc Sát Thủ Đường mở, đủ điều kiện thì vào; trong đường đánh boss, Kim bài sát thủ, đứng gần
//    rương thì mở, hết giờ thì rời;
//  - tự làm truy nã (nút Bắt đầu ở tab Truy nã): lúc Bộ đầu công bố danh sách sát thủ thì nhận và đi hạ sát thủ trước, xong về trả, rồi mới tới
//    truy nã thường.
// Chỉ gọi lệnh công khai của Game. Sim bật AutoQuest, không đứng cạnh các NPC này và không bật Hunt nên không làm các việc trên.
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

        /// <summary>Bộ đầu đang giao truy nã sát thủ cho người chơi (giờ, cấp, đã qua 5 phút từ lần nhận trước) và chưa nhận</summary>
        bool StOffer()
        {
            var g = G; var c = g.C;
            return g.StState == 0 && c.Lvl >= SatThu.LVL_MIN && SatThu.KillerOpen(c.Epoch) && (c.Mats[SatThu.K_AT] <= 0 || (c.Epoch - c.Mats[SatThu.K_AT]) / 1000 >= SatThu.COOLDOWN);
        }
        /// <summary>Tự làm truy nã trong thành: trả, nhận truy nã sát thủ trước truy nã thường; true là đã có việc</summary>
        bool StHuntTown()
        {
            var g = G;
            if (g.StState == 2) { GoTalk("bounty", "Trả truy nã sát thủ", () => g.StTurnIn()); return true; }
            if (StOffer()) { GoTalk("bounty", "Nhận truy nã sát thủ", () => g.StAccept()); return true; }
            if (g.StState == 1) { var sg = g.StGoal(); if (sg != null && sg.Value.Map != g.Map.Def.Id) { Set("Lên đường truy nã " + g.StKillerName); if (!g.Travel(sg.Value.Map)) g.StCancel(); return true; } }
            return false;
        }
        /// <summary>Đích của truy nã sát thủ đang làm (ô sát thủ đứng); null khi không truy</summary>
        Goal StHuntGoal()
        {
            var g = G; var sg = g.StGoal(); if (sg == null) return null;
            return new Goal { Map = sg.Value.Map, Pt = sg.Value.At, Mob = g.StKillerMob, Label = "Truy nã " + g.StKillerName };
        }
        /// <summary>Lý do về thành của việc truy nã sát thủ ("" là không cần)</summary>
        string StWhyTown() => G.StState == 2 ? "trả truy nã sát thủ" : StOffer() ? "nhận truy nã sát thủ" : "";
    }
}
