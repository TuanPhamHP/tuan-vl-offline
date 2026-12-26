using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using LacKiem.Runtime.UI;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Kim Xà ở Ngũ Hành Tôn Giả (Sim/Game.KimXa.cs, docs/thiet-ke/kim-xa.md vòng 2): mỗi món Kim Xà đang mặc hay trong hành trang một dòng (cấp
    /// dưỡng thành, kinh nghiệm), nút nuôi bằng Thiết Tinh cấp 1, 2, 3 và bằng món Kim Xà khác trong hành trang. Chỉ đọc state, bấm là gọi lệnh của Game
    /// </summary>
    public sealed partial class Hud
    {
        void KxNpcBox(Game g, Action<string> Say, Action<string> Why)
        {
            var c = g.C;
            Say("Thiên địa khai, ngũ hành sinh, tùy theo phong ấn cổ đại mở khóa, dưỡng thành trang bị cuối cùng tái xuất thế gian.");
            Say("Dưỡng thành trang bị có thể thông qua việc thêm vào dưỡng thành trang bị không dùng đến hoặc Thiết Tinh để nâng cấp. Cấp sao càng cao thì kinh nghiệm cần để nâng cấp càng nhiều.");
            var list = new List<Item>();
            foreach (var s in KimXa.SLOTS) { var it = c.Equip[s]; if (it != null) list.Add(it); }
            foreach (var it in c.Bag) if (KimXa.Is(it)) list.Add(it);
            if (list.Count == 0) { Say("Chưa có trang bị dưỡng thành nào (áo choàng, huy chương, giày Kim Xà)."); return; }
            foreach (var it0 in list)
            {
                var it = it0; var p = KimXa.Piece(it.T); double lv = KimXa.FeedLv(it), max = KimXa.MaxLv(p);
                string st = lv >= max ? $"cấp {Fmt.Num(lv)}/{Fmt.Num(max)} (tối đa)" : $"cấp {Fmt.Num(lv)}/{Fmt.Num(max)}, kinh nghiệm {Fmt.Num(it.Fx ?? 0)}/{Fmt.Num(KimXa.NeedExp(p, lv))}";
                npcSheet.Task($"{Items.ItemName(it)} {Fmt.Num(p.Star)} sao: {st}.");
                if (lv >= max) continue;
                foreach (var f in KimXa.FOODS)
                {
                    double have = g.GoodsHave(f.Id, true) + g.GoodsHave(f.Id, false); if (have <= 0) continue;
                    string food = f.Id; double n = Math.Min(have, 10), one = KimXa.FoodExp(food);
                    foreach (var k in n > 1 ? new[] { 1.0, n } : new[] { 1.0 })
                    {
                        double kk = k;
                        npcSheet.Choice($"Nuôi bằng {Fmt.Num(kk)} {ItemLooks.Goods(food)?.Name} (+{Fmt.Num(one * kk)} kinh nghiệm)", () => { if (g.KxFeed(it, food, null, kk) < 0) { npcSay = g.KxFeedWhy(it, food, null, kk); npcBad = true; npcRev = -1; } },
                            why: g.KxFeedWhy(it, food, null, kk), pic: ItemArt.Goods(food, true));
                    }
                }
                foreach (var f0 in c.Bag)
                {
                    if (f0 == it || !KimXa.Is(f0)) continue; var fi = f0;
                    npcSheet.Choice($"Dùng {Items.ItemName(fi)} làm thức ăn (+{Fmt.Num(KimXa.ItemFoodExp(fi))} kinh nghiệm)", () => { if (g.KxFeed(it, null, fi) < 0) { npcSay = g.KxFeedWhy(it, null, fi); npcBad = true; npcRev = -1; } },
                        why: g.KxFeedWhy(it, null, fi), pic: ItemArt.Of(fi, true), q: fi.Q);
                }
            }
        }
    }
}
