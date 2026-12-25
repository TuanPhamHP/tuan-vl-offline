// Auto trong Kiếm Đãng Yến Vân (vòng A4, docs/thiet-ke/kiem-dang-yen-van.md): bước chuẩn bị thì đi tới NPC dẫn đường (đích DungeonGoal), đứng
// gần thì chờ BotConfig.DUNGEON_WAIT giây cho người chơi kịp tự bấm rồi mở ải; đang ở khu chết thì đứng chờ (auto không tự trả Thiên Kiêu Lệnh
// để quay lại trận [Đ]); lúc qua ải thì đứng chờ sang ải kế. Lúc chiến đấu thì đánh như trong phó bản khác (anchor là boss). Chỉ gọi lệnh
// công khai của Game. Sim không vào phó bản này.
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Bot
{
    public partial class Bot
    {
        /// <summary>Việc riêng của Kiếm Đãng mỗi lần nghĩ; true là nhịp này đã xử lý (không đánh, không đi)</summary>
        bool YvThink(double dt)
        {
            var g = G; var y = g.Dungeon?.Yv; if (y == null) return false;
            if (y.Phase == "prep")
            {
                if (g.YvOpenWhy() != null) { dunWait = 0; return false; }
                Set("Chờ mở ải " + Js.Num(g.Dungeon.Stage));
                if ((dunWait += dt) >= BotConfig.DUNGEON_WAIT) { dunWait = 0; g.YvOpen(); }
                return true;
            }
            dunWait = 0;
            if (y.Phase == "flip") { Set("Đã qua ải, chờ sang ải kế"); return true; }
            if (y.InDeath) { Set("Ở khu chết, chờ đội vượt ải"); return true; }
            return false;
        }
    }
}
