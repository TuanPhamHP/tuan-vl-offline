using System;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using LacKiem.Runtime.UI;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Sự kiện tháng ở Liên Chi, Biện Kinh (Sim/Game.SuKienThang.cs, docs/thiet-ke/su-kien-thang.md; menu npc_lienchi.lua, monthly.lua): tên sự
    /// kiện của tháng, số bánh đã dùng và mốc kế tiếp, mở hộp, đổi bánh thường và bánh đặc biệt ×1, ×10, ×100, dùng bánh, nhận quà khi đủ 2.000.
    /// Chỉ đọc state, bấm là gọi lệnh của Game
    /// </summary>
    public sealed partial class Hud
    {
        void SktNpcBox(Game g, Action<string> Say, Action<string> Why)
        {
            var mo = g.SktNow;
            Say($"Sự kiện {mo.Name} đang diễn ra từ ngày 1 tới hết tháng {Fmt.Num(g.SktMonthNow)}. Tham gia phó bản và hoạt động để nhận Hộp Quà Sự Kiện, mở ra nguyên liệu rồi mang tới đây đổi bánh.");
            npcSheet.Task($"Đã dùng {Fmt.Num(g.SktUsed(0))}/{Fmt.Num(SuKienThang.MAX_USE)} {mo.Items[3].Name}, {Fmt.Num(g.SktUsed(1))}/{Fmt.Num(SuKienThang.MAX_USE)} {mo.Items[4].Name}, {Fmt.Num(g.SktUsed(2))}/{Fmt.Num(SuKienThang.MAX_USE)} {mo.Items[5].Name}.");
            var nx = g.SktNextMilestone();
            if (nx != null) npcSheet.Task($"Mốc kế tiếp: dùng {Fmt.Num(nx.Value.At)} {mo.Items[5].Name} nhận {SktAwardText(nx.Value.A)}.");
            // Mở hộp
            double box = g.SktHave(SuKienThang.HOP);
            if (box > 0)
            {
                npcSheet.Choice($"Mở 1 Hộp Quà Sự Kiện (còn {Fmt.Num(box)})", () => g.SktOpen(1), pic: ItemArt.Goods(SuKienThang.HOP, true));
                if (box > 1) npcSheet.Choice($"Mở hết {Fmt.Num(box)} Hộp Quà Sự Kiện", () => g.SktOpen(box), pic: ItemArt.Goods(SuKienThang.HOP, true));
            }
            // Đổi bánh thường, bánh đặc biệt ×1, ×10, ×100
            foreach (bool c3 in new[] { false, true })
                foreach (var n0 in SuKienThang.EX_TIMES)
                {
                    bool cake3 = c3; double n = n0;
                    string need = cake3 ? $"{Fmt.Num(n)} {mo.Items[3].Name}, {Fmt.Num(n)} {mo.Items[4].Name}, {Fmt.Num(SuKienThang.EX_M3 * n)} {mo.Items[2].Name}"
                        : $"{Fmt.Num(SuKienThang.EX_M1 * n)} {mo.Items[0].Name}, {Fmt.Num(SuKienThang.EX_M2 * n)} {mo.Items[1].Name}, {Fmt.Num(SuKienThang.EX_TDN * n)} Tiêu Dao Ngọc";
                    string label = cake3 ? $"Đổi {Fmt.Num(n)} {mo.Items[5].Name}" : $"Đổi {Fmt.Num(n)} {mo.Items[3].Name} hay {mo.Items[4].Name}";
                    npcSheet.Choice(label, () => { if (!g.SktMake(cake3, n)) { npcSay = g.SktMakeWhy(cake3, n); npcBad = true; npcRev = -1; } },
                        sub: need + ".", why: g.SktMakeWhy(cake3, n), pic: ItemArt.Goods(cake3 ? mo.Cake(3) : mo.Cake(1), true));
                }
            // Dùng bánh đang có
            for (int k0 = 0; k0 < 3; k0++)
            {
                int k = k0; double have = g.SktHave(mo.Cake(k + 1)); if (have <= 0) continue;
                foreach (var n0 in new[] { 1.0, Math.Min(have, 100) })
                {
                    double n = n0; if (n0 > 1 && have <= 1) continue;
                    npcSheet.Choice($"Dùng {Fmt.Num(n)} {mo.Items[3 + k].Name} (còn {Fmt.Num(have)})", () => { if (g.SktUse(k, n) == null) { npcSay = g.SktUseWhy(k); npcBad = true; npcRev = -1; } },
                        why: g.SktUseWhy(k), pic: ItemArt.Goods(mo.Cake(k + 1), true));
                }
            }
            // Quà dùng đủ 2.000 bánh A, B
            for (int i0 = 0; i0 < 2; i0++)
            {
                int i = i0; if (g.SktUsed(i) < SuKienThang.GIFT_REQ) continue;
                string items = string.Join(", ", Array.ConvertAll(SuKienThang.GIFTS[i], SktAwardText));
                npcSheet.Choice($"Nhận quà dùng đủ {Fmt.Num(SuKienThang.GIFT_REQ)} {mo.Items[3 + i].Name}: {items}", () => { if (!g.SktGift(i)) { npcSay = g.SktGiftWhy(i); npcBad = true; npcRev = -1; } },
                    why: g.SktGiftWhy(i));
            }
        }

        /// <summary>Chữ một dòng thưởng: số và tên món, hay số điểm</summary>
        static string SktAwardText(SktAward a)
        {
            if (a.Id != null) return $"{Fmt.Num(a.N)} {ItemLooks.Goods(a.Id)?.Name}";
            if (a.Ph > 0) return $"{Fmt.Num(a.Ph)} điểm Phong Hoa";
            if (a.Fame > 0) return $"{Fmt.Num(a.Fame)} danh vọng";
            if (a.Sumon > 0) return $"{Fmt.Num(a.Sumon)} điểm sư môn";
            if (a.Merit > 0) return $"{Fmt.Num(a.Merit)} công trạng";
            return "";
        }
    }
}
