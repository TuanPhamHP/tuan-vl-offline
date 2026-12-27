using System;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using LacKiem.Runtime.UI;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Hội thoại Bát Quái (Sim/Game.BatQuai.cs; luật docs/thiet-ke/bat-quai.md): Công Dã (Tương Dương, Dương Châu, Đại Lý) tặng Tụ Linh Đỉnh và
    /// cho biết lượt trong đỉnh; Thần Du Chân Nhân (Biện Kinh, Thành Đô, Tuyền Châu) kích hoạt món Bát Quái đang mặc theo bảng vật tiêu của server.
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

        void BqThanDuBox(Game g, Action<string> Say, Action<string> Why)
        {
            var sh = npcSheet; var c = g.C;
            Say(BatQuaiTalk.TD_SAY);
            if (!KimXa.LvlOk(BatQuai.ACT_LVL, c.Lvl, c.Rebirth)) { Why($"Cấp {Fmt.Num(BatQuai.ACT_LVL)} trở lên mới kích hoạt được lực bát quái của trang bị."); return; }
            int shown = 0;
            foreach (var slot in BatQuai.PART_SLOT)
            {
                var it = c.Equip[slot]; if (!BatQuai.Is(it)) continue;
                shown++; string s0 = slot; int gua = BatQuai.Gua(it); string part = BatQuai.PART_NAME[BatQuai.PartOf(slot)];
                string sub;
                if (it.Kh == true) sub = $"Quẻ {BatQuai.GuaText(gua)} cấp {BatQuai.GuaLv(it)}, đã kích hoạt.";
                else if (gua < 0) sub = $"Chưa thành trang bị Bát Quái: linh khí {Fmt.Num(BatQuai.LkSum(it))}/{Fmt.Num(it.Lk ?? 0)}, {BatQuai.HaoN(it)}/{BatQuai.HAO} hào.";
                else
                {
                    var (n, extra, en) = BatQuai.ActCost(it.Lk ?? 0, gua);
                    sub = $"Quẻ {BatQuai.GuaText(gua)} cấp {BatQuai.GuaLv(it)}, linh khí {Fmt.Num(it.Lk ?? 0)}. Tốn " + (n <= 0 && extra == null ? "không gì (miễn phí)" : $"{Fmt.Num(n)} {ItemLooks.Goods(BatQuai.VONG[gua]).Name}" + (extra != null ? $" và {Fmt.Num(en)} {ItemLooks.Goods(extra).Name}" : "")) + ".";
                }
                sh.Choice($"Kích hoạt {part}: {Items.ItemName(it)}", () => BqDo(() => g.BqAct(s0), () => g.BqActWhy(s0), g), sub: sub, why: it.Kh == true ? null : g.BqActWhy(s0),
                    pic: ItemArt.Of(it, true), q: it.Q, enabled: it.Kh != true);
            }
            if (shown == 0) Say(BatQuaiTalk.TD_NONE);
        }
    }
}
