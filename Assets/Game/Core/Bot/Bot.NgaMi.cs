// Auto với Nga Mi buff (chủ dự án chốt 30/12/2026, docs/thiet-ke/buff-nga-mi.md): bật auto thì chỉ tự bấm nút Nga Mi Phật gia khi một chiêu
// tăng sức đã học còn thiếu hay sắp hết trên người; không tự mặc đồ, cộng tiềm năng, nâng chiêu cho Nga Mi. Chỉ gọi lệnh công khai của Game
// (Game.NgaMi.cs).
using LacKiem.Data;

namespace LacKiem.Bot
{
    public partial class Bot
    {
        /// <summary>Giây chờ tới lần xét nút Nga Mi kế tiếp</summary>
        double nmT;

        /// <summary>Mỗi NgaMi.AUTO_EVERY giây: cần buff (Game.NmNeedBuff) thì bấm nút như người chơi, không ghi nhật ký mỗi lần làm mới</summary>
        void NmThink(double dt)
        {
            nmT -= dt; if (nmT > 0) return; nmT = NgaMi.AUTO_EVERY;
            var g = G; if (g.NmNeedBuff()) g.NgaMiBuff(true);
        }
    }
}
