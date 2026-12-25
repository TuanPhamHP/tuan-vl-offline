// Khinh công (võ công căn bản JX2, chủ dự án 23/12/2026): mọi nhân vật nhảy tới một điểm trong tầm. Số liệu ở Skills.QG_*.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>
        /// Cú khinh công đang chạy: điểm đi, điểm đáp, giây đã qua; Move là mốc dừng (đứng yên QG_RISE giây rồi bay đều QG_SPEED ô mỗi giây),
        /// Land là mốc bắt đầu động tác hạ cánh, Dur là mốc rảnh tay (giây tính từ lúc bấm)
        /// </summary>
        public sealed class LeapRun { public double X0, Y0, X1, Y1, T, Move, Land, Dur; }
        /// <summary>Cú khinh công đang chạy (người chơi ở trạng thái "leap"); null là không nhảy. Renderer đọc để phát động tác bật nhảy, đáp đất</summary>
        public LeapRun Leap;
        /// <summary>Điểm khinh công bấm lúc đang ra đòn: chờ dứt đòn rồi nhảy (đo trong JX2: lệnh giữ suốt một chiêu dài 109 khung)</summary>
        Pt leapQ;
        /// <summary>Bước dò ô chặn dọc đường nhảy (ô)</summary>
        const double LEAP_STEP = 0.1;

        /// <summary>
        /// Thi triển khinh công được không (chủ dự án 23/12/2026: chỉ bị khóa bởi tê liệt, phong, và khi không thi triển được chiêu):
        /// 'stamina' (không ở kiểu Luyện công mà thể lực dưới Jx2Combat.QG_STAMINA) | 'horse' (đang cưỡi) | 'ok' | 'cd' (đang giãn cách) | 'lock' (choáng, ngủ, loạn, tê liệt: Buff.Stun; trói: Buff.Root; phong tỏa khinh công: Buff.NoQg) |
        /// 'busy' (chết, đang thần hành, đang nhảy, đang giữ tay chiêu bão kích SkillDef.Hold). Đo trong JX2: lệnh lúc đang bay hay trong
        /// giãn cách bị bỏ, không xếp hàng
        /// </summary>
        public string CanLeap()
        {
            var p = Player;
            if (Dead || p.State == "dead" || Channel != null || Leap != null || Holding) return "busy";
            foreach (var b in p.Buffs) if (b.Stun == true || b.Root == true || b.NoQg == true) return "lock";
            // Đang cưỡi thì không khinh công (chuỗi engine LOC_G_NPC_RIDE_1), server từ chối chứ không tự xuống ngựa
            if (Riding) return "horse";
            if (Tr(Cds[Skills.QG_ID])) return "cd";
            if (QgStamina() > 0 && StaminaNow < QgStamina()) return "stamina";
            return "ok";
        }

        /// <summary>
        /// Khinh công tới điểm (x, y): xa hơn QG_RANGE thì kéo về đúng tầm theo hướng đó; bấm ngay chỗ đứng thì nhảy hết tầm về hướng đang
        /// quay mặt. Nhảy theo đường thẳng, gặp ô chặn thì dừng ở chỗ trống cuối cùng trước nó. Đang ra đòn (kể cả niệm ấn: khinh công
        /// không ngắt chiêu, đo trong JX2) thì chờ dứt đòn rồi nhảy. Bỏ lệnh đánh, đường đi, chiêu xếp hàng, lượt lên ngựa; đang cưỡi thì
        /// không nhảy (CanLeap). Thời gian nhảy và giãn cách không theo tốc đánh, tốc chạy hay làm chậm.
        /// 'ok' | 'cd' | 'lock' | 'busy' | 'far' (ô chặn ngay trước mặt, không nhích được)
        /// </summary>
        public string LeapTo(double x, double y)
        {
            var r = CanLeap(); if (r != "ok") return r;
            var p = Player;
            Order = null; Queued = null; NpcGoal = null; trapGo = null; Gathering = false;
            if (p.State == "cast") { leapQ = new Pt(x, y); return "ok"; }
            return LeapNow(x, y);
        }

        string LeapNow(double x, double y)
        {
            // Đang tấu cầm khúc: người bị giữ tới hết khúc (luật JX2), không khinh công được
            if (Playing != null) return "busy";
            var p = Player; leapQ = null;
            double dx = x - p.X, dy = y - p.Y, d = JsMath.Hypot(dx, dy);
            if (!(d > 0.05)) { dx = JsMath.Cos(p.Dir); dy = JsMath.Sin(p.Dir); d = Skills.QG_RANGE; }
            else { dx /= d; dy /= d; d = Math.Min(d, Skills.QG_RANGE); }
            double go = 0; int n = (int)Math.Ceiling(d / LEAP_STEP - 1e-9); bool wall = false;
            for (int i = 1; i <= n; i++) { double s = Math.Min(d, i * LEAP_STEP); if (Blocked(p.X + dx * s, p.Y + dy * s)) { wall = true; break; } go = s; }
            if (go < LEAP_STEP) return "far";
            StopMeditate(null); Order = null; Queued = null; NpcGoal = null; trapGo = null; Gathering = false; sideTo = null;
            StopMount();
            p.Path = new List<Pt>(); p.Dir = JsMath.Atan2(dy, dx);
            double move = Skills.QG_RISE + go / Skills.QG_SPEED;
            Leap = new LeapRun
            {
                X0 = p.X, Y0 = p.Y, X1 = p.X + dx * go, Y1 = p.Y + dy * go, Move = move,
                Land = wall ? move : Math.Max(Skills.QG_RISE, move - Skills.QG_SLIDE),
                Dur = move + (wall ? Skills.QG_STIFF_WALL : go < Skills.QG_SHORT ? Skills.QG_STIFF_SHORT : Skills.QG_STIFF),
            };
            p.State = "leap"; p.StateT = 0;
            SpendStamina(QgStamina());
            Emit(new LeapEvent { X = p.X, Y = p.Y, Tx = Leap.X1, Ty = Leap.Y1 });
            return "ok";
        }

        /// <summary>
        /// Mỗi nhịp khi đang khinh công: đứng yên QG_RISE giây, bay đều theo đường thẳng tới mốc Move, đứng yên tới mốc Dur thì rảnh tay
        /// và bắt đầu giãn cách. Dính khống chế giữa chừng thì vẫn bay hết cú nhảy. True là còn đang nhảy (nhịp này không làm gì khác)
        /// </summary>
        bool LeapStep(Actor p, double dt)
        {
            var l = Leap;
            if (p.State != "leap") { Leap = null; return false; }
            l.T += dt;
            double k = l.Move > Skills.QG_RISE ? Math.Max(0, Math.Min(1, (l.T - Skills.QG_RISE) / (l.Move - Skills.QG_RISE))) : 1;
            double nx = l.X0 + (l.X1 - l.X0) * k, ny = l.Y0 + (l.Y1 - l.Y0) * k;
            p.Moved += JsMath.Hypot(nx - p.X, ny - p.Y); p.X = nx; p.Y = ny;
            if (l.T < l.Dur - 1e-9) return true;
            Leap = null; p.State = "idle"; p.StateT = 0; Cds[Skills.QG_ID] = Skills.QG_CD;
            return false;
        }

        /// <summary>Khinh công đã bấm lúc đang ra đòn: dứt đòn thì nhảy (true là đã nhảy); lúc đó không nhảy được nữa (bị khống chế) thì bỏ</summary>
        bool LeapQueued()
        {
            var q = leapQ; leapQ = null;
            return CanLeap() == "ok" && LeapNow(q.X, q.Y) == "ok";
        }
    }
}
