using System;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using LacKiem.Runtime.UI;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Hội thoại hoạt động cuối tuần An Bang Định Quốc (Data/CuoiTuan.cs; luật ở Sim/Game.CuoiTuan.cs): Đại sứ hoạt động cuối tuần ở Biện Kinh, Tương
    /// Dương, Dương Châu nhận nguyên liệu quân dụng đổi điểm công lao (甄子丹.lua supply_armament); Lễ quan ở Biện Kinh, Thành Đô, Tuyền Châu đổi điểm
    /// lấy kinh nghiệm, danh vọng (大内总管.lua get_award). Chỉ đọc state, bấm là gọi lệnh của Game; thành công thì câu kết quả lên dòng đầu
    /// </summary>
    public sealed partial class Hud
    {
        void CtNpcBox(Game g, Action<string> Say, Action<string> Why)
        {
            var sh = npcSheet;
            sh.SetRole(CuoiTuan.SUB);
            Say(g.CtOpen ? CuoiTuan.NPC_SAY : CuoiTuan.NPC_SAY_OFF);
            Say($"Công lao hiện tại là {Fmt.Num(g.CtPoints)} điểm. Đang mang {Fmt.Num(g.CtMats())} nguyên liệu quân dụng; mỗi món nộp được {Fmt.Num(CuoiTuan.PT_PER_MAT)} điểm.");
            string why = g.CtSupplyWhy();
            sh.Choice("Giúp Đại Tống tìm quân bị", () =>
            {
                if (g.CtSupply() > 0) { npcSay = g.CtLastText; npcBad = false; } else { npcSay = g.CtSupplyWhy(); npcBad = true; }
                npcRev = -1;
            }, sub: "Nộp tất cả nguyên liệu quân dụng đang mang.", why: why, pic: ItemArt.Goods(CuoiTuan.QD[0], true), q: 1);
            if (g.CtOpen) Say($"Đủ {Fmt.Num(CuoiTuan.PT_EX)} điểm thì tới Lễ quan Biện Kinh, Thành Đô hoặc Tuyền Châu nhận phần thưởng tương ứng.");
        }

        void CtLeQuanBox(Game g, Action<string> Say, Action<string> Why)
        {
            var sh = npcSheet;
            if (!g.CtOpen && g.CtPoints <= 0) return;
            Say(CuoiTuan.LE_QUAN_SAY);
            double pts = g.CtPoints, xp = g.CtExXp(); string why = g.CtExWhy();
            Say($"Hiện ngươi có {Fmt.Num(pts)} điểm An Bang Định Quốc, hôm nay đã đổi {Fmt.Num(g.CtExToday)}/{Fmt.Num(CuoiTuan.EX_DAY)} lần.");
            bool full = pts >= CuoiTuan.PT_EX;
            sh.Choice(full ? $"Dùng {Fmt.Num(CuoiTuan.PT_EX)} điểm An Bang đổi kinh nghiệm và phần thưởng" : "Dùng điểm An Bang Định Quốc đổi kinh nghiệm", () =>
            {
                if (g.CtExchange()) { npcSay = g.CtLastText; npcBad = false; } else { npcSay = g.CtExWhy(); npcBad = true; }
                npcRev = -1;
            }, sub: full ? $"{Fmt.Num(xp)} kinh nghiệm và {Fmt.Num(CuoiTuan.FAME_MIN)} tới {Fmt.Num(CuoiTuan.FAME_MAX)} danh vọng."
                : $"{Fmt.Num(xp)} kinh nghiệm; đủ {Fmt.Num(CuoiTuan.PT_EX)} điểm mới có danh vọng. Lần đổi này cũng tính vào ba lần mỗi ngày.", why: why, pic: ItemArt.KinhNghiem(true), q: 2);
        }
    }
}
