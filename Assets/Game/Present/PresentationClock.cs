// Port của src/gfx/combat/clock.ts. Presentation Clock (trinh-dien-chien-dau.md mục 3.3): đồng hồ của phần vẽ. P chỉ tiến khi có khung
// vẽ, ΔP = min(dt, 0,1) × ρ. Mỗi khung ghi đoạn S nó vẽ [s0, s1] ứng với đoạn P [p0, p1]; cue sinh trong khung lấy mốc P nội suy theo
// vị trí simT của nó trong đoạn, nên nhiều nhịp trong một khung giật vẫn lệch pha đúng. S tính bằng nhịp, P tính bằng giây.
using System;

namespace LacKiem.Present
{
    public struct FrameSpan { public double S0, S1, P0, P1; public int Seg; }

    public sealed class PresentationClock
    {
        /// <summary>P, giây, đơn điệu</summary>
        public double P;
        /// <summary>Số hiệu đoạn liên tục: tăng ngay lúc báo gián đoạn, để sự kiện tới sau đó (cùng khung) thuộc đoạn mới</summary>
        public int Seg;
        public FrameSpan Span;
        bool cutNext;

        /// <summary>Báo gián đoạn: sang đoạn mới, khung vẽ kế tiếp có ΔP = 0</summary>
        public void Cut() { Seg++; cutNext = true; }

        /// <summary>
        /// Gọi đầu mỗi khung vẽ. simNow: S đang vẽ (nhịp); rho: 1 khi chơi, 0 khi dừng; cut: khung này là gián đoạn.
        /// Khung gián đoạn có ΔP = 0 và đoạn S rỗng bắt đầu từ simNow.
        /// </summary>
        public FrameSpan Frame(double dtReal, double simNow, double rho, bool cut = false)
        {
            if (cut) Cut();
            if (cutNext) { cutNext = false; Span = new FrameSpan { S0 = simNow, S1 = simNow, P0 = P, P1 = P, Seg = Seg }; return Span; }
            double dp = Math.Min(dtReal, 0.1) * rho, s0 = Math.Min(Span.S1, simNow);
            Span = new FrameSpan { S0 = s0, S1 = simNow, P0 = P, P1 = P + dp, Seg = Seg };
            P += dp; return Span;
        }

        /// <summary>Mốc P ứng với simT nếu simT nằm trong đoạn (s0, s1] của khung này; đoạn rỗng thì là p1; ngoài đoạn thì null</summary>
        public double? At(double simT)
        {
            var s = Span;
            if (simT > s.S1) return null;
            if (s.S1 <= s.S0) return s.P1;
            if (simT <= s.S0) return null;
            return s.P0 + (simT - s.S0) / (s.S1 - s.S0) * (s.P1 - s.P0);
        }
    }
}
