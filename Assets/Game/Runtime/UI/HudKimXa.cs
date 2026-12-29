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
    /// Dưỡng thành ở Ngũ Hành Tôn Giả (Sim/Game.KimXa.cs, docs/thiet-ke/kim-xa.md vòng 2, 3, docs/thiet-ke/duong-thanh.md): mỗi món dưỡng thành đang
    /// mặc hay trong hành trang (Kim Xà, Hào Hiệp, Thiên Hạ Vô Song…; chỉ món nuôi được hay tinh luyện được) một dòng (cấp dưỡng thành, kinh nghiệm),
    /// nút tinh luyện, nút nuôi bằng Thiết Tinh cấp 1, 2, 3 và bằng món dưỡng thành khác trong hành trang; kết quả tinh luyện đang chờ thì chỉ hiện Thu
    /// hoạch, Hủy bỏ; ghép đá bằng Băng Tinh Thạch, đổi Bí Ngân bằng Huân chương. Chỉ đọc state, bấm là gọi lệnh của Game
    /// </summary>
    public sealed partial class Hud
    {
        void KxNpcBox(Game g, Action<string> Say, Action<string> Why)
        {
            var c = g.C;
            Say("Thiên địa khai, ngũ hành sinh, tùy theo phong ấn cổ đại mở khóa, dưỡng thành trang bị cuối cùng tái xuất thế gian.");
            Say("Dưỡng thành trang bị có thể thông qua việc thêm vào dưỡng thành trang bị không dùng đến hoặc Thiết Tinh để nâng cấp. Cấp sao càng cao thì kinh nghiệm cần để nâng cấp càng nhiều.");
            // Món dưỡng thành đang mặc rồi trong hành trang; món dừng ở cấp 1 mà không tinh luyện được (Linh Đồ, Ẩm Huyết…: bảng "Không kinh nghiệm")
            // không có gì để làm ở đây nên không liệt kê
            var list = new List<Item>();
            bool Works(Item it) { var p = KimXa.Dt(it?.T); return p != null && (KimXa.MaxLv(p) > 1 || KimXa.Refine(p) != null); }
            foreach (var s in KimXa.SLOTS) { var it = c.Equip[s]; if (Works(it)) list.Add(it); }
            foreach (var kv in c.Equip) if (!KimXa.IsSlot(kv.Key) && Works(kv.Value)) list.Add(kv.Value);
            foreach (var it in c.Bag) if (Works(it)) list.Add(it);
            // Kết quả tinh luyện đang chờ: so dòng ẩn cũ, mới rồi Thu hoạch hay Hủy bỏ (khung EquipEvolution của client)
            if (g.KxPendItem != null)
            {
                var pi = g.KxPendItem;
                npcSheet.Task($"Tinh luyện {Items.ItemName(pi)}. Thuộc tính cũ: {string.Join("; ", Jx2Attrs.Lines(pi.Hide ?? new List<Affix>()))}.");
                npcSheet.Task($"Thuộc tính mới: {string.Join("; ", Jx2Attrs.Lines(g.KxPendHide))}.");
                npcSheet.Choice("Thu hoạch: nhận trang bị thuộc tính mới", () => g.KxRefineTake(true), pic: ItemArt.Of(pi, true), q: pi.Q);
                npcSheet.Choice("Hủy bỏ: giữ thuộc tính cũ", () => g.KxRefineTake(false));
                return;
            }
            if (list.Count == 0) Say("Chưa có trang bị dưỡng thành nào nuôi được (áo choàng, huy chương, giày Kim Xà, Thiên Hạ Vô Song, Vô Song Chiến Thần…).");
            foreach (var it0 in list)
            {
                var it = it0; var p = KimXa.Dt(it.T); double lv = KimXa.FeedLv(it), max = KimXa.MaxLv(p);
                string st = lv >= max ? $"cấp {Fmt.Num(lv)}/{Fmt.Num(max)} (tối đa)" : $"cấp {Fmt.Num(lv)}/{Fmt.Num(max)}, kinh nghiệm {Fmt.Num(it.Fx ?? 0)}/{Fmt.Num(KimXa.NeedExp(p, lv))}";
                // Số sao chỉ có ở Kim Xà
                npcSheet.Task($"{Items.ItemName(it)}" + (KimXa.Is(it) && !KimXa.IsHaoHiep(p) ? $" {Fmt.Num(p.Star)} sao" : "") + $": {st}.");
                // Tinh luyện: rút lại mọi thuộc tính mở khóa, mất vật liệu và phí dù giữ hay hủy
                var ev = KimXa.Refine(p);
                if (ev != null && (it.Hide?.Count ?? 0) > 0)
                    npcSheet.Choice($"Tinh luyện: {Fmt.Num(ev.N)} {ItemLooks.Goods(ev.Mat)?.Name}, {Economy.Money(TrangBiBo.Money(ev.Money / 10000))}", () => { if (!g.KxRefine(it)) { npcSay = g.KxRefineWhy(it); npcBad = true; npcRev = -1; } },
                        why: g.KxRefineWhy(it), pic: ItemArt.Goods(ev.Mat, true));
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
                    if (f0 == it || !KimXa.IsDt(f0) || KimXa.ItemFoodExp(f0) <= 0) continue; var fi = f0;
                    npcSheet.Choice($"Dùng {Items.ItemName(fi)} làm thức ăn (+{Fmt.Num(KimXa.ItemFoodExp(fi))} kinh nghiệm)", () => { if (g.KxFeed(it, null, fi) < 0) { npcSay = g.KxFeedWhy(it, null, fi); npcBad = true; npcRev = -1; } },
                        why: g.KxFeedWhy(it, null, fi), pic: ItemArt.Of(fi, true), q: fi.Q);
                }
            }
            // Ghép bằng Băng Tinh Thạch (bingjingshi.lua): chỉ hiện công thức đã có đá cấp dưới
            for (int i0 = 0; i0 < KimXa.COMBINE.Length; i0++)
            {
                int i = i0; var r = KimXa.COMBINE[i]; if (g.GoodsHave(r.In, true) + g.GoodsHave(r.In, false) <= 0) continue;
                double mx = Math.Max(1, g.KxCombineMax(i));
                foreach (var n0 in mx > 1 ? new[] { 1.0, mx } : new[] { 1.0 })
                {
                    double n = n0;
                    npcSheet.Choice($"Ghép {Fmt.Num(n)} {ItemLooks.Goods(r.Out)?.Name}: {Fmt.Num(r.InN * n)} {ItemLooks.Goods(r.In)?.Name}, {Fmt.Num(r.Bang * n)} Băng Tinh Thạch", () => { if (!g.KxCombine(i, n)) { npcSay = g.KxCombineWhy(i, n); npcBad = true; npcRev = -1; } },
                        why: g.KxCombineWhy(i, n), pic: ItemArt.Goods(r.Out, true));
                }
            }
            // Bí Ngân Toản, Bí Ngân Chùy đổi bằng Huân chương anh hùng (cửa hàng 3029)
            foreach (var t0 in KimXa.HC_TOOLS)
            {
                var t = t0;
                npcSheet.Choice($"Đổi 1 {ItemLooks.Goods(t.Id)?.Name}: {Fmt.Num(t.Hc)} {ItemLooks.Goods(VanSuc.HUAN_CHUONG)?.Name}", () => { if (!g.KxTool(t.Id)) { npcSay = g.KxToolWhy(t.Id); npcBad = true; npcRev = -1; } },
                    why: g.KxToolWhy(t.Id), pic: ItemArt.Goods(t.Id, true));
            }
        }

        /// <summary>
        /// Cường hóa Kim Xà ở Thợ rèn Lưu (Sim/Game.KimXa.cs, kim-xa.md mục 11): mỗi món Kim Xà đang mặc hay trong hành trang một nút cường hóa (vật
        /// liệu, phí, tỉ lệ, thất bại về đâu) và nút định hồn +7, +10 khi có viên định hồn. Chỉ đọc state, bấm là gọi lệnh của Game
        /// </summary>
        void KxEnhBox(Game g)
        {
            var c = g.C; var list = new List<Item>();
            foreach (var s in KimXa.SLOTS) { var it = c.Equip[s]; if (it != null) list.Add(it); }
            foreach (var it in c.Bag) if (KimXa.Is(it)) list.Add(it);
            foreach (var it0 in list)
            {
                var it = it0;
                if (it.Plus < KimXa.EnhMax)
                {
                    var r = KimXa.ENH[(int)it.Plus]; double to = KimXa.EnhFailTo(it, it.Plus);
                    npcSheet.Choice($"Cường hóa {Items.ItemName(it)} lên +{Fmt.Num(it.Plus + 1)}", () => { if (g.KxEnhance(it) == "no") { npcSay = g.KxEnhWhy(it); npcBad = true; npcRev = -1; } },
                        sub: $"1 {ItemLooks.Goods(r.Mat)?.Name}, {Economy.Money(TrangBiBo.Money(KimXa.EnhFee(it.Plus) / 10000))}, tỉ lệ {Fmt.Num(r.Odd)}%" + (r.Odd < 100 ? $"; thất bại về +{Fmt.Num(to)}." : "."),
                        why: g.KxEnhWhy(it), pic: ItemArt.Of(it, true), q: it.Q);
                    // Cường hóa an toàn bằng Cường Hóa Quyển của cấp đích +12..+15 (Game.ChiaVang.cs): chỉ hiện khi đang mang quyển
                    var sq = g.SafeQuyen(it);
                    if (sq != null && g.GoodsHave(sq, true) + g.GoodsHave(sq, false) > 0)
                        npcSheet.Choice($"Cường hóa an toàn {Items.ItemName(it)} lên +{Fmt.Num(it.Plus + 1)}", () => { if (g.KxEnhance(it, true) == "no") { npcSay = g.KxEnhWhy(it, true); npcBad = true; npcRev = -1; } },
                            sub: $"Thêm 1 {ItemLooks.Goods(sq)?.Name}; thất bại giữ nguyên +{Fmt.Num(it.Plus)}.", why: g.KxEnhWhy(it, true), pic: ItemArt.Goods(sq, true), q: it.Q);
                }
                foreach (var big0 in new[] { false, true })
                {
                    bool big = big0; string gd = big ? MonPhoBan.DAI_DINH_HON : TrangBiBoCt.DINH_HON;
                    if (KimXa.HasDh(it, big ? KimXa.DH10 : KimXa.DH7) || g.GoodsHave(gd, true) + g.GoodsHave(gd, false) <= 0) continue;
                    npcSheet.Choice($"Định hồn {Items.ItemName(it)} (+{(big ? 10 : 7)}): 1 {ItemLooks.Goods(gd)?.Name}", () => { if (!g.KxSoul(it, big)) { npcSay = g.KxSoulWhy(it, big); npcBad = true; npcRev = -1; } },
                        why: g.KxSoulWhy(it, big), pic: ItemArt.Goods(gd, true));
                }
            }
        }
    }
}
