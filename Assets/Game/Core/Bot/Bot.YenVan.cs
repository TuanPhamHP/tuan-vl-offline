// Auto trong Kiếm Đãng Yến Vân (vòng A4, docs/thiet-ke/kiem-dang-yen-van.md): bước chuẩn bị thì đi tới NPC dẫn đường (đích DungeonGoal), đứng
// gần thì chờ BotConfig.DUNGEON_WAIT giây cho người chơi kịp tự bấm rồi mở ải; đang ở khu chết thì đứng chờ (auto không tự trả Thiên Kiêu Lệnh
// để quay lại trận [Đ]); lúc qua ải thì đứng chờ sang ải kế. Lúc chiến đấu (vòng A6 tới A10): đang nối Hắc Quan thì đứng yên, né vùng chiêu
// boss, mang dấu Lục Đạo thì tránh xa đồng đội, tới vật bấm cần thiết (Kim Bài khi Xử Quyết sắp đánh, Hắc Quan khi mang Thương Hỏa, Bát Vân
// Kiếm khi mang Bảo Luân, hoa hồng gần) rồi bấm; còn lại đánh như trong phó bản khác (anchor là boss, Hộ Tống lúc Dục Hỏa). Chỉ gọi lệnh công khai của Game. Sim không vào phó bản này.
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
            if (g.Dead) return false;
            if (g.YvChanneling) { Set("Nối Hắc Quan"); return true; }
            var pm = g.YvWantProp();
            if (pm != null && g.YvUseWhy(pm.Id) == null) { g.YvUse(pm.Id); return true; }
            if (pm != null && g.YvPropKind(pm.Id) == "kimbai") { g.MoveTo(pm.X, pm.Y); Set("Tới Kim Bài"); return true; }
            if (Dodge()) return true;
            var away = g.YvSpreadTo(); if (away != null) { g.MoveTo(away.X, away.Y); Set("Mang dấu Lục Đạo, tránh xa đồng đội"); return true; }
            if (pm != null) { g.MoveTo(pm.X, pm.Y); Set("Tới " + pm.Name); return true; }
            return false;
        }
    }
}
