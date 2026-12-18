// Port của src/gfx/combat/timing.ts. Bản sao mốc ra đòn của sim (docs/thiet-ke/trinh-dien-chien-dau.md, Q1). Sim là nguồn sự thật:
// đổi mốc trong Sim/Game.cs (TickPlayer gọi Resolve ở 45%, quái gọi MobStrike ở 50%) thì sửa ở đây, và TimingTests báo đỏ ngay.
// Mọi mốc tính bằng số nhịp nguyên (nhịp = DT giây), nên so được đúng nhịp, không sai số dấu phẩy động.
using LacKiem.Core;

namespace LacKiem.Present
{
    public static class Timing
    {
        public const double DT = 0.05;
        /// <summary>Phần của castDur tới mốc trúng: người chơi gọi Resolve ở 45%, quái gọi MobStrike ở 50%</summary>
        public const double IMPACT_PLAYER = 0.45, IMPACT_MOB = 0.5;
        /// <summary>castDur của đặc chiêu boss là 0,9 (đòn thường của quái 0,55): từ ngưỡng này là đặc chiêu, vùng đặt ngay lúc ra chiêu</summary>
        public const double BOSS_CAST = 0.85;
        /// <summary>Phần thời gian thi triển tới mốc phát của một chiêu người chơi (SkillDef.Impact, mặc định 0,45)</summary>
        public static double ImpactFrac(string skill) => (skill != null ? LacKiem.Data.Skills.SKILL[skill]?.Impact : null) ?? IMPACT_PLAYER;
        /// <summary>Số hiệu nhịp của một thời điểm sim (c.Clock là tổng các DT)</summary>
        public static double TickOf(double clock) => Js.Round(clock / DT);
        /// <summary>Số nhịp nữa tới nhịp đầu tiên t ≥ goal, cộng dồn DT y như sim cộng StateT, z.T; 0 nếu đã đạt</summary>
        public static int TicksUntil(double t, double goal) { int n = 0; while (t < goal) { t += DT; n++; } return n; }
        /// <summary>Số nhịp nữa tới khi bùa còn t giây hết: sim trừ DT mỗi nhịp, bùa hết ở nhịp t ≤ 0</summary>
        public static int TicksLeft(double t) { int n = 0; while (t > 0) { t -= DT; n++; } return n; }
    }
}
