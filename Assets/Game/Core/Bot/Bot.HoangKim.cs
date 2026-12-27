// Auto với Boss Hoàng Kim (docs/thiet-ke/boss-hoang-kim.md mục Auto): cùng luật boss thế giới, Lan Hoa (Bot.WorldBoss.cs, Bot.LanHoa.cs). Auto đang
// bật và người chơi đủ điều kiện (Game.HkAutoWhy: cấp 80 đã vào phái như LSB_Check_LR) thì tự thần hành tới map của đợt, đánh boss; Bảo rương rải
// theo mốc sinh lực, Đại Bảo Rương lúc boss gục thì mở khi hết 60 giây chờ (như người chơi bấm rương, box_a.lua, box_b.lua). Boss gục hay bỏ đi
// mà hết rương mở được thì quay lại chỗ đang luyện (chế độ chỉ đánh và nhặt). Chết 3 lần trong một đợt hay người chơi tự rời map thì thôi đợt đó.
// Boss thế giới, Lan Hoa đứng trước trong Bot.Think. Lương Sơn Mật Bảo Rương, rương Thần Tài để người chơi tự mở ở Túi đồ như server.
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Bot
{
    public partial class Bot
    {
        string hkReturn;
        double hkQuit = -1, hkKey = -1; int hkDeaths; bool hkArrived, hkRevive;
        const int HK_DEATHS = 3;

        /// <summary>Đang ở trận Boss Hoàng Kim (cái chết lúc này tính riêng)</summary>
        bool HkFighting => G.Hk != null && G.Hk.Key == hkKey && G.Hk.Key != hkQuit && G.Map.Def.Id == G.Hk.Map;

        void HkDied()
        {
            hkRevive = true;
            if (++hkDeaths >= HK_DEATHS) { hkQuit = hkKey; G.Log("Chết " + Js.Grp(HK_DEATHS) + " lần ở " + HoangKim.TITLE + ", auto thôi đánh đợt này.", "bot"); }
        }

        /// <summary>Mỗi lần nghĩ: boss đang ra hay còn rương mở được thì tới đánh, mở rương, trả true; không thì quay lại chỗ cũ nếu cần</summary>
        bool HkHold(double dt)
        {
            var g = G; var w = g.Hk;
            if (w == null || Errand || w.Key == hkQuit || g.HkAutoWhy() != null) return HkBack();
            if (w.Key != hkKey) { hkKey = w.Key; hkDeaths = 0; hkArrived = false; hkRevive = false; }
            var p = g.Player; string here = g.Map.Def.Id;
            if (here != w.Map)
            {
                // Boss đã gục, bỏ đi lúc chưa tới: rương ở xa không đáng đi
                if (!w.Live) return HkBack();
                if (hkArrived && !hkRevive) { hkQuit = w.Key; g.Log("Rời map " + HoangKim.TITLE + ", auto thôi đánh đợt này.", "bot"); return HkBack(); }
                if (hkReturn == null && Simple) hkReturn = anchorMap ?? here;
                Set(HoangKim.TITLE + ": thần hành tới " + HoangKim.MapName(w.Spot));
                if (!g.Travel(w.Map) && !g.Town) g.Travel(World.HubOf(here) ?? World.HOME);
                return true;
            }
            hkArrived = true; hkRevive = false;
            // Rương gần, hết giờ chờ: mở trước (rương chỉ sống 3 phút)
            var want = g.HkWant();
            if (want != null && want.ActorId != 0 && Dist(want.X, want.Y, p.X, p.Y) <= HoangKim.OPEN_R * 0.9) { Set("Mở " + (want.Big ? HoangKim.BIG_MOB.Name : HoangKim.BOX_MOB.Name)); g.HkOpen(want.ActorId); return true; }
            if (w.Live)
            {
                var b = g.HkBody();
                if (b == null || b.Hp <= 0)
                {
                    Set(HoangKim.TITLE + ": tìm boss");
                    if (p.Path.Count == 0 && Dist(p.X, p.Y, w.X, w.Y) > 3) g.MoveTo(w.X, w.Y);
                    return true;
                }
                if (CheckStuck(dt)) return true;
                if (Cfg.Dodge && Dodge()) return true;
                // Bảo rương đang đợi ở gần chỗ ra (trong tầm đi bộ ngắn) thì ghé mở rồi đánh tiếp
                if (want != null && Dist(want.X, want.Y, p.X, p.Y) < 6) { Set("Tới " + HoangKim.BOX_MOB.Name); if (p.Path.Count == 0 || g.Order != null) g.MoveTo(want.X, want.Y); return true; }
                Set(HoangKim.TITLE + ": đánh " + b.Name);
                if (Dist(b.X, b.Y, p.X, p.Y) > WB_WALK) { if (p.Path.Count == 0 || g.Order != null) g.MoveTo(b.X, b.Y); return true; }
                Fight(b, Attackers());
                return true;
            }
            // Boss đã gục hay bỏ đi: còn rương hết giờ chờ thì tới mở, đang chờ 60 giây thì đứng đợi gần rương
            if (want != null) { if (CheckStuck(dt)) return true; Set("Tới " + (want.Big ? HoangKim.BIG_MOB.Name : HoangKim.BOX_MOB.Name)); if (p.Path.Count == 0 || g.Order != null) g.MoveTo(want.X, want.Y); return true; }
            if ((g.HkBoxesLeft(true) > 0 && g.HkCd(true) > 0) || (g.HkBoxesLeft(false) > 0 && g.HkCd(false) > 0)) { Set(HoangKim.TITLE + ": chờ mở rương tiếp"); return true; }
            return HkBack();
        }

        bool HkBack()
        {
            if (hkReturn == null) return false;
            var g = G; var back = hkReturn; hkReturn = null;
            if (g.Map.Def.Id == back || !g.CanTravel(back)) return false;
            backTo = back; Set("Quay lại " + World.MAP[back].Name);
            if (!g.Travel(back) && !g.Town) g.Travel(World.HubOf(g.Map.Def.Id) ?? World.HOME);
            return true;
        }
    }
}
