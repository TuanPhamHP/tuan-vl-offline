using System;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using LacKiem.Runtime.UI;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Hộp thoại Võ Lâm Sứ Giả và Chủ thương hội (Sim/Game.SuGia.cs, Sim/Game.ThuongHoi.cs, docs/thiet-ke/su-gia-thuong-hoi.md mục 4) theo menu
    /// của server: Sứ Giả có nhận, nộp (thường hay dùng 2 Xu), hủy việc cá nhân và tổ đội, xem tình hình hôm nay; Chủ thương hội có nhận, trả,
    /// hủy việc, giới thiệu, xem số lần hôm nay. Chỉ đọc state, bấm nút là gọi lệnh
    /// </summary>
    public sealed partial class Hud
    {
        void SgNpcBox(Game g, Action<string> Say, Action<string> Why)
        {
            var sh = npcSheet;
            Say(SuGia.SAY);
            Say($"Hôm nay nhiệm vụ thường nhật cá nhân là {g.SgTaskName(false)}, nhiệm vụ thường nhật tổ đội là {g.SgTaskName(true)}.");
            foreach (bool tm in new[] { false, true })
            {
                bool team = tm; string k = team ? "tổ đội" : "cá nhân"; int s = g.SgState(team);
                string count = $"({Fmt.Num(g.SgCount(team))}/{Fmt.Num(g.SgMax(team))} hôm nay)";
                if (s == 0)
                {
                    var why = g.SgAcceptWhy(team);
                    if (why == null) sh.Task(team ? $"Việc tổ đội hôm nay: {g.SgTaskLabel(true)}. Đi một mình thì việc nhận cho riêng mình." : $"Việc cá nhân hôm nay: {g.SgTaskLabel(false)}. Mỗi con đúng loài có cơ hội xong việc.")
                        .Gold($"Nhận nhiệm vụ thường nhật {k} {count}", () => { g.SgAccept(team); npcRev = -1; });
                    else Why(why);
                    continue;
                }
                var row = sh.Task(s == 2 ? $"Nhiệm vụ thường nhật {k} đã xong, nộp để nhận thưởng." : $"Đang làm nhiệm vụ thường nhật {k}: {g.SgTaskLabel(team)}.");
                if (s == 2)
                {
                    row.Gold($"Nộp và nhận thưởng nhiệm vụ {k}", () => { if (!g.SgTurnIn(team, false)) { npcSay = g.SgTurnInWhy(team, false); npcBad = true; } npcRev = -1; });
                    row.Gold($"Dùng {Fmt.Num(SuGia.BONUS_XU)} Xu đổi phần thưởng", () => { if (!g.SgTurnIn(team, true)) { npcSay = g.SgTurnInWhy(team, true); npcBad = true; } npcRev = -1; }, g.SgTurnInWhy(team, true) == null);
                }
                row.Drop(sgDrop == (team ? 2 : 1) ? "Bấm lần nữa để hủy (mất lượt)" : $"Hủy nhiệm vụ thường nhật {k}", () =>
                {
                    int me = team ? 2 : 1;
                    if (sgDrop == me) { sgDrop = 0; g.SgCancel(team); } else sgDrop = me;
                    npcRev = -1;
                });
            }
            Say($"Thưởng mỗi lần nộp: {Fmt.Num(g.SgXp(false))} kinh nghiệm, một món ngẫu nhiên (Tiêu Kiếp tán, Đấu hồn, Thần Nông Đơn, Bát Nhã Chứng Thư, Ngự dụng bạch ngọc thạch hay 5 danh vọng) và 1 Võ Lâm Hoàng Kim Lệnh.");
            Say(SuGia.SAY_BONUS);
        }
        /// <summary>Nút hủy việc của Sứ Giả đang chờ bấm lần hai: 1 cá nhân, 2 tổ đội</summary>
        int sgDrop;

        void ThNpcBox(Game g, Action<string> Say, Action<string> Why)
        {
            var sh = npcSheet; int k = g.ThKind(); bool ready = g.ThReady();
            Say(k == 0 ? ThuongHoi.SAY : ThuongHoi.SAY_BUSY);
            if (k == 0)
            {
                var why = g.ThAcceptWhy();
                if (why == null) sh.Task("Vì triều đình cống hiến sức lực.").Gold($"Nhận việc Thương Hội ({Fmt.Num(g.ThDone() + 1)}/{Fmt.Num(ThuongHoi.PER_DAY)})", () => { g.ThAccept(); npcRev = -1; });
                else Why(why);
            }
            else
            {
                var row = sh.Task(ready ? "Nhiệm vụ đã hoàn thành!" : g.ThTaskText() + (k == ThuongHoi.KILL ? $" ({Fmt.Num(g.ThProg())}/{Fmt.Num(g.ThNeed())})" : ""));
                if (ready) row.Gold("Trả việc Thương Hội", () => { if (!g.ThTurnIn()) { npcSay = g.ThTurnInWhy(); npcBad = true; } npcRev = -1; });
                row.Drop(thDrop ? "Bấm lần nữa để hủy (trừ 5 danh vọng)" : "Hủy bỏ nhiệm vụ", () =>
                {
                    if (!thDrop) { thDrop = true; npcSay = ThuongHoi.SAY_CANCEL; npcBad = false; npcRev = -1; return; }
                    thDrop = false; if (!g.ThCancel()) { npcSay = g.ThCancelWhy(); npcBad = true; } npcRev = -1;
                });
            }
            var (money, fame) = g.ThReward();
            Say($"Thưởng mỗi lần trả: {Fmt.Money(money)}, danh vọng {(fame >= 0 ? "+" : "")}{Fmt.Num(fame)}. Hôm nay đã hoàn thành {Fmt.Num(g.ThDone())} lần nhiệm vụ, còn có thể nhận {Fmt.Num(Math.Max(0, ThuongHoi.PER_DAY - g.ThDone()))} lần.");
            sh.Svc("Giới thiệu tỉ mỉ nhiệm vụ thương hội", () => { npcSay = ThuongHoi.SAY_INTRO; npcBad = false; npcRev = -1; }, "nhiem_vu");
        }
        /// <summary>Nút hủy việc Thương Hội đang chờ bấm lần hai</summary>
        bool thDrop;
    }
}
