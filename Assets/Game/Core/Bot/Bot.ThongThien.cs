// Auto ở Hồn Đoạn Thông Thiên Đỉnh và Thái Hư Huyễn Cảnh (docs/thiet-ke/thong-thien-thai-hu.md mục 4), theo luật auto của Kiếm Đãng Yến Vân
// (Bot.YenVan.cs): đứng cạnh NPC báo danh với auto chỉ đánh và nhặt, đủ điều kiện thì chờ BotConfig.DUNGEON_WAIT giây cho người chơi kịp tự chọn
// rồi vào. Trong Thông Thiên Đỉnh: bước chuẩn bị thì mở Bảo Rương, lật lá miễn phí, rồi mở ải bằng hình thức thường; đang đánh thì đánh như phó
// bản khác (đích Game.DungeonGoal), né vùng chiêu báo trước; ở khu Ngô Nhân Đạo thì đứng chờ. Auto không trả Thông Thiên Lệnh (gian lận, lá trả
// phí, quay lại trận) và không trả phí lượt Thái Hư thay người chơi ngoài lượt đầu ngày [Đ]. Chỉ gọi lệnh công khai của Game; sim bật AutoQuest
// nên không đứng chờ ở NPC và không vào hai nơi này.
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Bot
{
    public partial class Bot
    {
        double ttdWait;
        /// <summary>Đứng cạnh Nhậm Doanh Doanh (Phượng Tường) hay Thần Du Chân Nhân ở Tuyền Châu: đủ điều kiện thì vào sau DUNGEON_WAIT giây</summary>
        bool TtdTownThink(double dt)
        {
            var g = G;
            bool ttd = g.Near(ThongThien.ROLE) && g.TtdWhy() == null;
            bool thu = !ttd && g.NearNpc(ThaiHu.NPC_IN) && g.ThuNextIsFirst && g.ThuWhy() == null;
            if (!ttd && !thu) { ttdWait = 0; return false; }
            Set("Chờ vào " + (ttd ? ThongThien.NAME : ThaiHu.NAME));
            if ((ttdWait += dt) >= BotConfig.DUNGEON_WAIT) { ttdWait = 0; if (ttd) g.EnterTtd(); else g.EnterThu(); }
            return true;
        }

        /// <summary>Việc riêng của Thông Thiên Đỉnh mỗi lần nghĩ; true là nhịp này đã xử lý</summary>
        bool TtdThink(double dt)
        {
            var g = G; var v = g.Dungeon?.Ttd; if (v == null) return false;
            if (v.Phase != "fight")
            {
                var ch = g.TtdNearChest();
                if (ch != null && g.TtdChestWhy() == null) { if ((ttdWait += dt) >= BotConfig.DUNGEON_WAIT) { ttdWait = 0; g.TtdChest(); } Set("Mở Bảo Rương"); return true; }
                if (v.CardsOpen && g.TtdFlipWhy(false) == null) { if ((ttdWait += dt) >= BotConfig.DUNGEON_WAIT) { ttdWait = 0; g.TtdFlip(false); } Set("Lật lá miễn phí"); return true; }
                if (v.Phase == "prep" && g.TtdOpenWhy(false) == null) { if ((ttdWait += dt) >= BotConfig.DUNGEON_WAIT) { ttdWait = 0; g.TtdOpen(false); } Set("Chờ mở ải " + Js.Grp(g.Dungeon.Stage)); return true; }
                ttdWait = 0;
                var goal = g.DungeonGoal();
                if (goal != null && v.Phase == "prep") { g.MoveTo(goal.X, goal.Y); Set("Tới Nhậm Doanh Doanh"); return true; }
                Set(v.Phase == "end" ? "Đã vượt Thông Thiên Đỉnh" : "Chờ mở ải"); return true;
            }
            ttdWait = 0;
            if (v.InDeath) { Set("Ở chỗ Ngô Nhân Đạo, chờ đội vượt ải"); return true; }
            if (g.Dead) return false;
            return Dodge();
        }
    }
}
