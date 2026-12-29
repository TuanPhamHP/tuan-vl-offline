// Auto của người chơi ở chiến trường (chủ dự án chốt 27/12/2026, thay luật 24/12 "chiến trường không cho auto"): ra trận như bot phe ta, dùng
// cùng lớp chiến thuật đội (docs/thiet-ke/pk-ai.md mục 5.5). Chọn kẻ đánh và chỗ đứng hỏi Game.BfTargetFor, Game.BfHoldFor (chỉ đọc); máu dưới
// BfAi.RETREAT_HP, hay dưới RETREAT_DRY mà hết bình sinh lực, thì về hậu doanh hồi tới ChienTruong.BACK_AT máu rồi mới ra lại. Chỉ gọi lệnh công
// khai của Game như người chơi. Sim không vào chiến trường, nên phần này không chạy trong sim.
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;

namespace LacKiem.Bot
{
    public partial class Bot
    {
        /// <summary>Đang rút về hậu doanh hồi máu; nhịp đặt lại đường đi tới chỗ đứng</summary>
        bool bfBack; double bfRepath;

        /// <summary>Một nhịp nghĩ của auto ở chiến trường</summary>
        void BfThink(double dt)
        {
            var g = G; var c = g.C; var p = g.Player; var f = Cfg;
            if (g.Dead) { bfBack = false; Set(g.Bf.Qhc != null ? "Lôi đài: đã gục, chờ đồng đội đánh nốt" : "Chiến trường: chờ dậy ở hậu doanh"); return; }
            bool qhc = g.Bf.Qhc != null;
            // Thiên Môn Trận: đang ở hậu doanh thì chờ hồi đủ máu, Game tự đưa ra tiền tuyến
            if (g.Bf.Tmt != null && g.Bf.Phase == "fight") { var c0 = g.BfCamp(g.Bf.Side); if (Dist(p.X, p.Y, c0.X, c0.Y) < ChienTruong.PEACE_R) { Set("Thiên Môn Trận: hồi phục ở hậu doanh"); return; } }
            if (g.Bf.Phase != "fight") { Set(qhc ? "Lôi đài: chờ khai chiến" : "Chiến trường: chờ khai chiến"); return; }
            double hp = p.Hp / p.St.HpMax; bool dry = Chars.PotQuick(c, "hp") == 0 || g.PotCdLeft("hp") > 0;
            Sip(f);
            var cp = g.BfCamp(g.Bf.Side); bool safe = Dist(p.X, p.Y, cp.X, cp.Y) < ChienTruong.PEACE_R; bool tmt = g.Bf.Tmt != null;
            // Rút về hồi máu: đang ra đòn thì ra nốt đòn. Thiên Môn Trận không rút (hậu doanh tách riêng, gục không mất điểm, dậy rồi ra tiền tuyến);
            // lôi đài nhiều người không có hậu doanh
            if (tmt || qhc) bfBack = false;
            else if (!bfBack && p.State != "cast" && (hp < BfAi.RETREAT_HP || (hp < BfAi.RETREAT_DRY && dry))) { bfBack = true; g.Log("Máu thấp, rút về hậu doanh hồi phục.", "bot"); }
            if (bfBack)
            {
                if (safe && p.Hp >= p.St.HpMax * ChienTruong.BACK_AT) bfBack = false;
                else
                {
                    Set("Chiến trường: về hậu doanh hồi phục");
                    if (safe) { if (p.Path.Count > 0 || g.Order != null) g.Stop(); return; }
                    bfRepath -= dt; if (g.Order != null || p.Path.Count == 0 || bfRepath <= 0) { g.MoveTo(cp.X, cp.Y); bfRepath = 1; }
                    return;
                }
            }
            if (g.Queued != null || (p.State == "cast" && p.StateT < p.CastDur * 0.5)) return;
            // Đang khóa một đối thủ (nút Khóa, phím Tab; Game.Lock.cs) thì đánh đúng người đó
            var t = g.Locked ?? g.BfTargetFor();
            if (t != null)
            {
                Set((qhc ? "Lôi đài: đánh " : "Chiến trường: đánh ") + t.Name);
                var at = g.Mobs.FindAll(m => m.Kind == "bf" && m.Hp > 0 && m.Target == p.Id);
                Fight(t, at); return;
            }
            var to = g.BfHoldFor();
            if (to == null) { Set("Chiến trường: chờ đồng đội"); if (p.Path.Count > 0) g.Stop(); return; }
            Set(qhc ? "Lôi đài: ra giữa đài tìm đối thủ" : tmt ? "Thiên Môn Trận: phá trận nhãn" : "Chiến trường: giữ thôn giữa");
            if (Dist(p.X, p.Y, to.X, to.Y) <= 0.8) { if (p.Path.Count > 0) g.Stop(); return; }
            bfRepath -= dt; if (g.Order != null || p.Path.Count == 0 || bfRepath <= 0) { g.MoveTo(to.X, to.Y); bfRepath = 1; }
        }
    }
}
