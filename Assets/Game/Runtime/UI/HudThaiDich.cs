using System;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using LacKiem.Runtime.UI;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Hội thoại Trưởng lão Võ Lâm ở Biện Kinh (Sim/Game.ThaiDich.cs, Data/ThaiDich.cs; docs/thiet-ke/tiem-nang.md mục 6): lời của server, số lần đã
    /// luyện trên số lần tối đa, tuần này đã luyện chưa, điều kiện của lần kế tiếp, nút luyện, nút đổi 1.000 Thái Dịch Hỗn Nguyên Công Đồ lấy 1 phổ.
    /// Chỉ đọc state, bấm là gọi lệnh của Game
    /// </summary>
    public sealed partial class Hud
    {
        void TdNpcBox(Game g, Action<string> Say, Action<string> Why)
        {
            var sh = npcSheet; var c = g.C; double n = g.TdN, xp = g.TdXp();
            if (c.Lvl < ThaiDich.LVL) { Say(ThaiDich.SAY_LOW); return; }
            Say(string.Format(ThaiDich.SAY_OPEN, Fmt.Num(xp), Fmt.Num(ThaiDich.MAX), Fmt.Num(n)));
            Say($"Đã luyện {Fmt.Num(n)}/{Fmt.Num(ThaiDich.MAX)} lần, đã nhận {Fmt.Num(g.TdPts())} điểm tiềm năng. Tuần này {(g.TdWeekDone() ? "đã luyện rồi" : "chưa luyện")}.");
            if (n < ThaiDich.MAX)
            {
                double pho = g.GoodsHave(ThaiDich.PHO, true) + g.GoodsHave(ThaiDich.PHO, false);
                string need = $"Lần thứ {Fmt.Num(n + 1)} cần {Fmt.Num(xp)} kinh nghiệm (đang có {Fmt.Num(c.Xp)})"
                    + (g.TdNeedPho() ? $" và 1 Thái Dịch Hỗn Nguyên Phổ (đang có {Fmt.Num(pho)})." : ", không cần phổ vì trưởng lão giúp lần đầu.");
                var why = g.TdWhy();
                sh.Task(need).Gold($"Luyện Tiên Thiên Thái Dịch Hỗn Nguyên Công (+{Fmt.Num(ThaiDich.PTS)} tiềm năng)", () =>
                {
                    var w = g.TdWhy(); if (w != null || !g.TdLuyen()) { npcSay = w ?? "Chưa luyện được lúc này."; npcBad = true; }
                    else { npcSay = ThaiDich.SAY_OK; npcBad = false; }
                    npcRev = -1;
                }, why == null);
                if (why != null) Why(why);
            }
            double doN = g.GoodsHave(ThaiDich.DO, true) + g.GoodsHave(ThaiDich.DO, false);
            sh.Task(ThaiDich.SAY_DOI + $" Đang có {Fmt.Num(doN)} tấm.").Gold("Đổi 1 Thái Dịch Hỗn Nguyên Phổ", () =>
            {
                var w = g.TdDoiWhy(); if (w != null || !g.TdDoi()) { npcSay = w ?? "Chưa đổi được lúc này."; npcBad = true; }
                else { npcSay = $"Đã đổi {Fmt.Num(ThaiDich.DOI_N)} Thái Dịch Hỗn Nguyên Công Đồ lấy 1 Thái Dịch Hỗn Nguyên Phổ."; npcBad = false; }
                npcRev = -1;
            }, g.TdDoiWhy() == null);
            Say($"Thái Dịch Hỗn Nguyên Công Đồ có ở bảng thưởng bánh Sự kiện tháng, hay mua Thái Dịch Đồ (hộp {Fmt.Num(ThaiDich.HOP_N)} tấm, rương {Fmt.Num(ThaiDich.RUONG_N)} tấm) ở Ngự Các mục Thông Thiên.");
        }
    }
}
