// Auto với boss Lan Hoa, Anh Tử (docs/thiet-ke/boss-lan-hoa.md mục 5): cùng luật boss thế giới (Bot.WorldBoss.cs). Auto đang bật và người chơi đủ
// điều kiện (Game.LhAutoWhy) thì tự thần hành tới Thiên Môn trận nội, đi tới chỗ boss, đánh con gần nhất rồi tới con kia; cả hai gục hay hết giờ
// thì quay lại chỗ đang luyện công
// (chế độ chỉ đánh và nhặt). Chết quá LH_DEATHS lần trong một đợt, hay người chơi tự rời map boss, thì thôi đợt đó. Boss thế giới đang ra thì
// làm boss thế giới trước (WbHold đứng trước trong Bot.Think). Chỉ gọi lệnh công khai của Game như người chơi. Sim không bật Lan Hoa (Game.LhOn).
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Bot
{
    public partial class Bot
    {
        /// <summary>Map đang đứng trước khi đi đánh Lan Hoa (chế độ chỉ đánh và nhặt quay lại đó); null là không cần quay lại</summary>
        string lhReturn;
        /// <summary>Khóa đợt auto thôi đi, khóa đợt đang theo, số lần chết trong đợt; đã tới map boss; vừa gục ở map boss</summary>
        double lhQuit = -1, lhKey = -1; int lhDeaths; bool lhArrived, lhRevive;
        /// <summary>Chết chừng này lần trong một đợt thì auto thôi đánh đợt đó (như boss thế giới)</summary>
        const int LH_DEATHS = 3;

        /// <summary>Đang đánh Lan Hoa ở map boss (cái chết lúc này tính riêng)</summary>
        bool LhFighting => G.Lh != null && G.Lh.Key == lhKey && G.Lh.Key != lhQuit && G.Map.Def.Id == LanHoaGen.MAP;

        void LhDied()
        {
            lhRevive = true;
            if (++lhDeaths >= LH_DEATHS) { lhQuit = lhKey; G.Log("Chết " + Js.Grp(LH_DEATHS) + " lần ở " + LanHoa.TITLE + ", auto thôi đánh đợt này.", "bot"); }
        }

        /// <summary>Mỗi lần nghĩ: còn con nào đang ra và đủ điều kiện thì tới đánh con gần nhất, trả true; không thì quay lại chỗ cũ nếu cần</summary>
        bool LhHold(double dt)
        {
            var g = G; var w = g.Lh;
            if (w == null || Errand || w.Key == lhQuit || g.LhAutoWhy() != null) return LhBack();
            if (w.Key != lhKey) { lhKey = w.Key; lhDeaths = 0; lhArrived = false; lhRevive = false; }
            var p = g.Player; string here = g.Map.Def.Id;
            if (here != LanHoaGen.MAP)
            {
                if (lhArrived && !lhRevive) { lhQuit = w.Key; g.Log("Rời map " + LanHoa.TITLE + ", auto thôi đánh đợt này.", "bot"); return LhBack(); }
                if (lhReturn == null && Simple) lhReturn = anchorMap ?? here;
                Set(LanHoa.TITLE + ": thần hành tới " + LanHoa.MapName);
                if (!g.Travel(LanHoaGen.MAP) && !g.Town) g.Travel(World.HubOf(here) ?? World.HOME);
                return true;
            }
            lhArrived = true; lhRevive = false;
            var b = g.LhNearest();
            if (b == null || b.Hp <= 0)
            {
                Set(LanHoa.TITLE + ": tìm boss");
                if (p.Path.Count == 0 && Dist(p.X, p.Y, w.X, w.Y) > 3) g.MoveTo(w.X, w.Y);
                return true;
            }
            if (CheckStuck(dt)) return true;
            if (Cfg.Dodge && Dodge()) return true;
            Set(LanHoa.TITLE + ": đánh " + b.Name);
            if (Dist(b.X, b.Y, p.X, p.Y) > WB_WALK) { if (p.Path.Count == 0 || g.Order != null) g.MoveTo(b.X, b.Y); return true; }
            Fight(b, Attackers());
            return true;
        }

        /// <summary>Xong việc với Lan Hoa: chế độ chỉ đánh và nhặt quay lại map cũ; trả true khi nhịp này đã ra lệnh đi</summary>
        bool LhBack()
        {
            if (lhReturn == null) return false;
            var g = G; var back = lhReturn; lhReturn = null;
            if (g.Map.Def.Id == back || !g.CanTravel(back)) return false;
            backTo = back; Set("Quay lại " + World.MAP[back].Name);
            if (!g.Travel(back) && !g.Town) g.Travel(World.HubOf(g.Map.Def.Id) ?? World.HOME);
            return true;
        }
    }
}
