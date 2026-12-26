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
    /// Đá quý ở Hoàn Nhan Hy Y, Tương Dương (Sim/Game.Gem.cs, docs/thiet-ke/da-quy.md; menu imp_npc_gem.lua): mỗi món có lỗ đang mặc hay trong
    /// hành trang một dòng trạng thái lỗ, nút đục lỗ kế tiếp, nút khảm (lỗ trống đầu tiên, hay thay viên thấp nhất khi đã đầy), nút tháo; ghép
    /// đá 4 thành 1 theo loại, cấp. Chỉ đọc state, bấm là gọi lệnh của Game
    /// </summary>
    public sealed partial class Hud
    {
        void GemNpcBox(Game g, Action<string> Say, Action<string> Why)
        {
            var c = g.C;
            Say("Đá quý khảm lên trang bị đã đục lỗ, mỗi món tối đa ba lỗ. Đục lỗ tốn đủ bốn loại đá; khảm đè thì viên cũ mất, muốn giữ thì tháo trước.");
            var list = new List<Item>();
            foreach (var kv in c.Equip) if (Gem.Holeable(kv.Value)) list.Add(kv.Value);
            foreach (var it in c.Bag) if (Gem.Holeable(it)) list.Add(it);
            if (list.Count == 0) Say("Chưa có trang bị nào đục lỗ được (Chiến Cuồng, Hỏa Phụng, Thanh Long, Thương Ưng, Hào Hiệp, vũ khí trấn phái…).");
            // Đá đang có, cấp cao trước
            var owned = new List<GemDef>();
            foreach (var d in Gem.GEMS) if (g.GoodsHave(d.Key, true) + g.GoodsHave(d.Key, false) > 0) owned.Add(d);
            owned.Sort((a, b) => b.Lv != a.Lv ? b.Lv.CompareTo(a.Lv) : a.Type.CompareTo(b.Type));
            foreach (var it0 in list)
            {
                var it = it0; int part = Gem.PartOf(it.Slot);
                var st = new List<string>();
                for (int k = 1; k <= Gem.MAX_HOLE; k++) { double v = Game.GemAt(it, k); st.Add(v < Gem.HOLE_EMPTY ? "chưa đục" : v == Gem.HOLE_EMPTY ? "trống" : Gem.DefP(v)?.Name); }
                npcSheet.Task($"{Items.ItemName(it)} ({Gem.PART_NAME[part]}): {string.Join(", ", st)}.");
                int nk = Gem.Holes(it) + 1;
                if (nk <= Gem.MAX_HOLE)
                {
                    var (n, lv) = Gem.HoleCost(it, nk);
                    if (n > 0) npcSheet.Choice($"Đục lỗ thứ {nk}: {Fmt.Num(n)} viên cấp {lv} mỗi loại", () => { if (!g.GemHole(it)) { npcSay = g.GemHoleWhy(it); npcBad = true; npcRev = -1; } },
                        why: g.GemHoleWhy(it), pic: ItemArt.Of(it, true), q: it.Q);
                }
                // Khảm vào lỗ trống đầu tiên; đã đầy thì thay viên cấp thấp nhất bằng viên cấp cao hơn
                int empty = 0, low = 0; double lowLv = 99;
                for (int k = 1; k <= Gem.MAX_HOLE; k++)
                {
                    double v = Game.GemAt(it, k);
                    if (v == Gem.HOLE_EMPTY && empty == 0) empty = k;
                    if (v > Gem.HOLE_EMPTY && Gem.DefP(v).Lv < lowLv) { lowLv = Gem.DefP(v).Lv; low = k; }
                }
                int slot = empty > 0 ? empty : low; int shown = 0;
                if (slot > 0)
                    foreach (var d0 in owned)
                    {
                        var d = d0; if (empty == 0 && d.Lv <= lowLv) continue; if (++shown > 4) break; int kk = slot;
                        npcSheet.Choice($"{(empty > 0 ? "Khảm" : "Thay")} {d.Name} vào lỗ {kk}: {Gem.Text(d, part)}", () => { if (!g.GemInsert(it, kk, d.Key)) { npcSay = g.GemInsertWhy(it, kk, d.Key); npcBad = true; npcRev = -1; } },
                            why: g.GemInsertWhy(it, kk, d.Key), pic: ItemArt.Goods(d.Key, true));
                    }
                // Tháo
                for (int k0 = 1; k0 <= Gem.MAX_HOLE; k0++)
                {
                    int k = k0; var d = Gem.DefP(Game.GemAt(it, k)); if (d == null) continue;
                    npcSheet.Choice($"Tháo {d.Name} ở lỗ {k}: {Fmt.Num(d.Remove)} {ItemLooks.Goods(TrangBiBoCt.XU)?.Name}", () => { if (!g.GemRemove(it, k)) { npcSay = g.GemRemoveWhy(it, k); npcBad = true; npcRev = -1; } },
                        why: g.GemRemoveWhy(it, k), pic: ItemArt.Goods(d.Key, true));
                }
            }
            // Rương May Mắn Đá Quý: lượt thường, lượt loại hai (quay 1, quay 10)
            foreach (bool ib0 in new[] { false, true })
            {
                bool ib = ib0; double max = ib ? Gem.LUCKY_IB_MAX : Gem.LUCKY_FREE_MAX, left = max - g.GemLuckyToday(ib), cost = ib ? Gem.LUCKY_IB_COST : Gem.LUCKY_FREE_COST;
                foreach (var n0 in ib ? new[] { 1.0, 10.0 } : new[] { 1.0 })
                {
                    double n = n0;
                    npcSheet.Choice($"Rương May Mắn Đá Quý, {(ib ? "lượt loại hai" : "lượt thường")} ×{Fmt.Num(n)}: {Fmt.Num(cost * n)} {ItemLooks.Goods(VanSuc.HUAN_CHUONG)?.Name} (còn {Fmt.Num(Math.Max(0, left))}/{Fmt.Num(max)} hôm nay)",
                        () => { if (g.GemLucky(ib, n) == null) { npcSay = g.GemLuckyWhy(ib, n); npcBad = true; npcRev = -1; } }, why: g.GemLuckyWhy(ib, n), pic: ItemArt.Goods(Gem.Key(3, 6), true));
                }
            }
            // Ghép 4 viên thành 1, theo loại và cấp còn đủ đá
            for (int t0 = 1; t0 <= 4; t0++)
                for (int lv0 = 2; lv0 <= Gem.COMPOSE_MAX; lv0++)
                {
                    int t = t0, lv = lv0; var lo = Gem.Def(Gem.Key(t, lv - 1)); if (g.GoodsHave(lo.Key, true) + g.GoodsHave(lo.Key, false) < Gem.COMPOSE_NEED) continue;
                    var hi = Gem.Def(Gem.Key(t, lv)); double mx = Math.Max(1, g.GemComposeMax(t, lv));
                    foreach (var n0 in mx > 1 ? new[] { 1.0, mx } : new[] { 1.0 })
                    {
                        double n = n0;
                        npcSheet.Choice($"Ghép {Fmt.Num(n)} {hi.Name}: {Fmt.Num(Gem.COMPOSE_NEED * n)} {lo.Name}, {Economy.Money(TrangBiBo.Money(Gem.COMPOSE_GOLD[lv] * n))}", () => { if (!g.GemCompose(t, lv, n)) { npcSay = g.GemComposeWhy(t, lv, n); npcBad = true; npcRev = -1; } },
                            why: g.GemComposeWhy(t, lv, n), pic: ItemArt.Goods(hi.Key, true));
                    }
                }
        }
    }
}
