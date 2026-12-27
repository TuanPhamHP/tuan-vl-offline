using System;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using LacKiem.Runtime.UI;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Hội thoại Bát Quái (Sim/Game.BatQuai.cs; luật docs/thiet-ke/bat-quai.md): Công Dã (Tương Dương, Dương Châu, Đại Lý) tặng Tụ Linh Đỉnh và
    /// cho biết lượt trong đỉnh.
    /// Chỉ đọc state, bấm là gọi lệnh của Game; kết quả hiện ở dòng đầu (npcSay)
    /// </summary>
    public sealed partial class Hud
    {
        /// <summary>Bấm một lệnh Bát Quái: thành công thì câu kết quả của lõi lên dòng đầu, không thì lý do đỏ</summary>
        void BqDo(Func<bool> act, Func<string> why, Game g)
        {
            if (act()) { npcSay = g.BqLastText; npcBad = false; } else { npcSay = why(); npcBad = true; }
            npcRev = -1;
        }

        void BqCongDaBox(Game g, Action<string> Say, Action<string> Why)
        {
            var sh = npcSheet;
            Say(BatQuaiTalk.CD_SAY);
            if (!g.BqHasDinh)
            {
                var w = g.BqDinhGiveWhy();
                if (w == null) sh.Task(BatQuaiTalk.CD_DINH).Gold("Nhận Tụ Linh Đỉnh", () => BqDo(g.BqDinhGive, g.BqDinhGiveWhy, g));
                else Why(w);
            }
            else
            {
                var parts = new System.Collections.Generic.List<string>();
                for (int lv = 1; lv <= 7; lv++) if (g.BqLuot(lv) > 0) parts.Add($"cấp {lv}: {Fmt.Num(g.BqLuot(lv))}");
                Say("Tụ Linh Đỉnh của ngươi đang giữ lượt Hào Thạch " + (parts.Count > 0 ? string.Join(", ", parts) : "trống") + ". Mở Tụ Linh Đỉnh ở Túi đồ để lấy viên.");
            }
            Say(BatQuaiTalk.CD_LATER);
        }
    }
}
