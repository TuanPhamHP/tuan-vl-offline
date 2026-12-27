// Auto với boss thế giới (vòng B7, docs/thiet-ke/boss-the-gioi.md mục 2, chủ dự án chốt 25/12/2026): auto đang bật và người chơi đủ điều kiện
// (Game.WbAutoWhy) thì tự thần hành tới map boss, đánh boss, boss gục thì mở hộp nhỏ rồi kênh rương vàng; xong việc thì quay lại chỗ đang luyện
// công (chế độ chỉ đánh và nhặt). Chết quá WB_DEATHS lần trong một đợt, hay người chơi tự rời map boss, thì thôi đợt đó. Chỉ gọi lệnh công khai
// của Game như người chơi. Sim không bật boss thế giới (Game.WbOn), nên phần này không chạy trong sim.
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Bot
{
    public partial class Bot
    {
        /// <summary>Map đang đứng trước khi đi đánh boss thế giới (chế độ chỉ đánh và nhặt quay lại đó); null là không cần quay lại</summary>
        string wbReturn;
        /// <summary>Khóa đợt auto thôi đi, khóa đợt đang theo, số lần chết trong đợt; đã tới map boss; vừa gục ở map boss (hồi sinh ở thành không tính là tự rời)</summary>
        double wbQuit = -1, wbKey = -1, wbBoxWait; int wbDeaths; bool wbArrived, wbRevive;
        /// <summary>Chết chừng này lần trong một đợt thì auto thôi đánh đợt đó</summary>
        const int WB_DEATHS = 3;
        /// <summary>Cách thân boss quá chừng này ô thì đi bộ tới trước khi đánh</summary>
        const double WB_WALK = 14;

        /// <summary>Đang đánh boss thế giới ở map boss (cái chết lúc này tính riêng)</summary>
        bool WbFighting => G.Wb != null && G.Wb.Key == wbKey && G.Wb.Key != wbQuit && G.Map.Def.Id == G.Wb.Boss.Map;

        void WbDied()
        {
            wbRevive = true;
            if (++wbDeaths >= WB_DEATHS) { wbQuit = wbKey; G.Log("Chết " + Js.Grp(WB_DEATHS) + " lần ở boss thế giới, auto thôi đánh đợt này.", "bot"); }
        }

        /// <summary>Mỗi lần nghĩ: có việc với boss thế giới thì làm và trả true; không thì quay lại chỗ cũ nếu cần</summary>
        bool WbHold(double dt)
        {
            var g = G; var w = g.Wb;
            if (w == null || Errand || w.Key == wbQuit || g.WbAutoWhy() != null) return WbBack();
            if (w.Key != wbKey) { wbKey = w.Key; wbDeaths = 0; wbArrived = false; wbRevive = false; }
            var p = g.Player; string here = g.Map.Def.Id;
            if (w.Status == "live")
            {
                if (here != w.Boss.Map)
                {
                    // Đã tới rồi mà giờ ở map khác không do gục: người chơi tự đi, thôi đợt này
                    if (wbArrived && !wbRevive) { wbQuit = w.Key; g.Log("Rời map boss thế giới, auto thôi đánh đợt này.", "bot"); return WbBack(); }
                    if (wbReturn == null && Simple) wbReturn = anchorMap ?? here;
                    Set("Boss thế giới: thần hành tới " + w.Boss.MapName);
                    if (!g.Travel(w.Boss.Map) && !g.Town) g.Travel(World.HubOf(here) ?? World.HOME);
                    return true;
                }
                wbArrived = true; wbRevive = false;
                var b = g.WbBody();
                if (b == null || b.Hp <= 0)
                {
                    Set("Boss thế giới: tìm " + w.Boss.Name);
                    if (p.Path.Count == 0 && Dist(p.X, p.Y, w.X, w.Y) > 3) g.MoveTo(w.X, w.Y);
                    return true;
                }
                if (CheckStuck(dt)) return true;
                if (Cfg.Dodge && Dodge()) return true;
                Set("Boss thế giới: đánh " + b.Name);
                if (Dist(b.X, b.Y, p.X, p.Y) > WB_WALK) { if (p.Path.Count == 0 || g.Order != null) g.MoveTo(b.X, b.Y); return true; }
                Fight(b, Attackers());
                return true;
            }
            // Boss đã gục: mở hộp nhỏ gần trước, rồi kênh rương vàng, rồi hộp nhỏ xa hơn
            if (here != w.Boss.Map) return WbBack();
            if (w.Chan != null) { Set("Đang mở " + WorldBoss.BIG_MOB.Name); return true; }
            var want = g.WbWant();
            // Boss gục giữa lúc duyệt Mobs thì hộp rải ở nhịp kế (Game.WbFinish): chờ một nhịp, đừng vội quay về
            if (want == null && w.Boxes.Count == 0 && g.WbJoined && (wbBoxWait += dt) < 2) { Set("Boss thế giới: chờ hộp rơi"); return true; }
            wbBoxWait = 0;
            if (want == null) return WbBack();
            string name = want.Big ? WorldBoss.BIG_MOB.Name : WorldBoss.BOX_MOB.Name;
            if (want.ActorId != 0 && Dist(want.X, want.Y, p.X, p.Y) <= WorldBoss.OPEN_R * 0.9) { Set("Mở " + name); g.WbOpen(want.ActorId); return true; }
            if (CheckStuck(dt)) return true;
            Set("Tới " + name); if (p.Path.Count == 0 || g.Order != null) g.MoveTo(want.X, want.Y);
            return true;
        }

        /// <summary>
        /// Xong việc với boss thế giới: chế độ chỉ đánh và nhặt quay lại map cũ (ThinkSimple đi tiếp từ thành theo backTo nếu thiếu tiền thần
        /// hành thẳng); trả true khi nhịp này đã ra lệnh đi
        /// </summary>
        bool WbBack()
        {
            if (wbReturn == null) return false;
            var g = G; var back = wbReturn; wbReturn = null;
            if (g.Map.Def.Id == back || !g.CanTravel(back)) return false;
            backTo = back; Set("Quay lại " + World.MAP[back].Name);
            if (!g.Travel(back) && !g.Town) g.Travel(World.HubOf(g.Map.Def.Id) ?? World.HOME);
            return true;
        }
    }
}
