using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using LacKiem.Runtime.UI;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Hội thoại Bát Quái vòng 4 (Sim/Game.BatQuai.Rut.cs; docs/thiet-ke/bat-quai.md mục 2.10, 2.11): ở Công Dã rút Linh thạch (Khảm) khỏi trang bị bằng
    /// Nguyên Thạch, lấy một hào khỏi trang bị Bát Quái bằng Thiên Cơ Toàn, hợp thành Linh thạch (Khảm) theo phối phương; Chủ tiệm tạp hóa bán Nguyên Thạch.
    /// Vật thêm vào dùng chung với hợp bộ (HudBatQuai.cs). Chỉ đọc state, bấm là gọi lệnh của Game
    /// </summary>
    public sealed partial class Hud
    {
        /// <summary>Thêm Thiên Cơ đồ khi lấy Linh thạch (Khảm) bằng Thiên Cơ Toàn (trạng thái giao diện, không vào save)</summary>
        bool bqKeep;
        /// <summary>Mỗi phần chỉ hiện chừng này nút, tránh tấm hội thoại quá dài</summary>
        const int BQ_LIST_MAX = 8;

        double BqHave(Game g, string id) => g.GoodsHave(id, true) + g.GoodsHave(id, false);

        /// <summary>Nguyên Thạch tự chọn cho từng dòng của món it: viên phẩm thấp nhất đang có mà cấp tối đa tới cấp dòng; null khi không dòng nào rút được</summary>
        string[] BqRutStones(Game g, Item it)
        {
            if (Game.BqRutNo(it) != null) return null;
            var r = new string[3]; bool any = false;
            for (int k = 1; k <= 3; k++)
            {
                var (row, lv, _) = Game.BqLineOf(it, k); if (row == null) continue;
                for (int q = 0; q < 3; q++)
                {
                    var id = BatQuai.RAW_ID[(k - 1) * 3 + q];
                    if (BatQuai.RawMax(id) >= lv && BqHave(g, id) >= 1) { r[k - 1] = id; any = true; break; }
                }
            }
            return any ? r : null;
        }

        partial void BqRound4Box(Game g, JsMap<double> add, Action<string> Say, Action<string> Why)
        {
            var sh = npcSheet; var c = g.C; double rate = BatQuai.TakeOutRate(BatQuai.Value(add));
            // Rút bằng Nguyên Thạch (TransformAttr): mỗi món trong hành trang có dòng rút được một nút, Nguyên Thạch tự chọn
            int shown = 0;
            foreach (var it in new List<Item>(c.Bag))
            {
                if (shown >= BQ_LIST_MAX) break;
                var st = BqRutStones(g, it); if (st == null) continue;
                shown++; var x = it; var s0 = st; var lines = new List<string>(); double fee = 0;
                for (int k = 1; k <= 3; k++)
                {
                    if (st[k - 1] == null) continue; var (row, lv, _) = Game.BqLineOf(it, k);
                    lines.Add($"dòng {k} {BatQuai.Text(Jx2Attrs.Get(Js.Num(row.Id)), lv, null)} cấp {lv} ({ItemLooks.Goods(st[k - 1]).Name})"); fee += BatQuai.RawFee(st[k - 1]);
                }
                sh.Choice($"Rút Linh thạch (Khảm) từ {Items.ItemName(it)}", () => BqDo(() => g.BqRut(x, s0, bqAdd), () => g.BqRutWhy(x, s0, bqAdd), g),
                    sub: string.Join("; ", lines) + $". Mỗi viên thành công {Fmt.Num(rate)}%, phí {Fmt.Money(fee)}; rút được dù một dòng thì trang bị mất.", why: g.BqRutWhy(it, st, add), pic: ItemArt.Of(it, true), q: it.Q);
            }
            Say(shown > 0 ? BatQuaiTalk.CD_RUT : BatQuaiTalk.CD_RUT_NONE);

            // Thiên Cơ Toàn: mỗi hào của món Bát Quái trong hành trang một nút; có Thiên Cơ đồ thì bật, tắt việc giữ trang bị
            if (BqHave(g, BatQuai.THIEN_CO_TOAN) >= 1)
            {
                if (BqHave(g, BatQuai.THIEN_CO_DO) >= 1)
                    sh.Choice(bqKeep ? "Đang dùng Thiên Cơ đồ: giữ lại trang bị" : "Dùng Thiên Cơ đồ để giữ lại trang bị", () => { bqKeep = !bqKeep; npcRev = -1; }, pic: ItemArt.Goods(BatQuai.THIEN_CO_DO, true), q: 3);
                else bqKeep = false;
                int n = 0;
                foreach (var it in new List<Item>(c.Bag))
                {
                    if (!BatQuai.IsBq(it) || BatQuai.InSuit(it)) continue;
                    for (int k = 1; k <= BatQuai.HaoN(it) && n < BQ_LIST_MAX; k++)
                    {
                        n++; var x = it; int k0 = k; var h = it.Hao[k - 1]; bool keep = bqKeep;
                        sh.Choice($"Lấy hào {k} khỏi {Items.ItemName(it)}", () => BqDo(() => g.BqDrill(x, k0, keep, bqAdd), () => g.BqDrillWhy(x, k0, keep, bqAdd), g),
                            sub: $"{(BatQuai.Yang(h.Lk) ? "Dương" : "Âm")} cấp {Fmt.Num(h.L)}, linh khí {Fmt.Num(h.Lk)}. Thành công {Fmt.Num(rate)}%, phí {Fmt.Money(BatQuai.RawFee(BatQuai.THIEN_CO_TOAN))}; " + (keep ? "trang bị trở về chưa khảm." : "trang bị mất."),
                            why: g.BqDrillWhy(it, k, keep, add), pic: ItemArt.Goods(BatQuai.THIEN_CO_TOAN, true), q: 4);
                    }
                }
                if (n == 0) Say(BatQuaiTalk.CD_DRILL_NONE);
            }

            // Tháo Linh thạch (Khảm) không mất (chủ dự án chốt 03/01/2027): mỗi hào của món linh khí đang mặc hay trong hành trang một nút, miễn phí
            {
                int n = 0; var items = new List<Item>(); foreach (var kv in c.Equip) if (kv.Value != null) items.Add(kv.Value); items.AddRange(c.Bag);
                foreach (var it in items)
                {
                    if (!BatQuai.Is(it) || BatQuai.HaoN(it) == 0 || BatQuai.InSuitLock(it)) continue;
                    for (int k = 1; k <= BatQuai.HaoN(it) && n < BQ_LIST_MAX; k++)
                    {
                        n++; var x = it; int k0 = k; var h = it.Hao[k - 1];
                        var st = Jx2Attrs.Get(h.J);
                        sh.Choice($"Tháo hào {k} khỏi {Items.ItemName(it)}", () => BqDo(() => g.BqUnset(x, k0), () => g.BqUnsetWhy(x, k0), g),
                            sub: $"{(BatQuai.Yang(h.Lk) ? "Dương" : "Âm")} {Fmt.Num(h.Lk)} {(st != null ? BatQuai.Text(st, (int)h.L, null) : "")} cấp {Fmt.Num(h.L)}. Miễn phí, không mất viên hay trang bị; viên về hành trang (khóa).",
                            why: g.BqUnsetWhy(it, k), pic: ItemArt.Of(it, true), q: it.Q);
                    }
                }
            }

            // Hợp thành Linh thạch (Khảm) (ComposeLingShi): công thức có tấm đang mang hay công thức không cần tấm, đủ viên thì một nút
            int made = 0;
            if (BatQuai.BagOwned(c.Mats).Count > 0)
                for (int k = 0; k < BatQuai.PF.Length && made < BQ_LIST_MAX; k++)
                {
                    var f = BatQuai.PF[k]; if (f.P > 0 && BqHave(g, BatQuai.PfKey(f.P)) < 1) continue;
                    if (g.BqPfStones(k) == null) continue;
                    made++; int k0 = k;
                    sh.Choice($"Hợp thành {BatQuai.PfMakeText(f)}", () => BqDo(() => g.BqMake(k0), () => g.BqMakeWhy(k0), g),
                        sub: BatQuai.PfText(f) + (f.P > 0 ? ". Tốn 1 tấm phối phương." : ". Công thức không cần phối phương."), why: g.BqMakeWhy(k), pic: f.P > 0 ? ItemArt.Goods(BatQuai.PfKey(f.P), true) : null, q: 3);
                }
            Say(made > 0 ? BatQuaiTalk.CD_MAKE : BatQuaiTalk.CD_MAKE_NONE);
        }

        /// <summary>Chủ tiệm tạp hóa: Thiên, Địa, Nhân Nguyên Thạch phẩm Hạ, Trung, Thượng (cửa hàng 35 của server; Game.BqNtBuy)</summary>
        void BqMerchantBox(Game g, string npcId, Action<string> Say)
        {
            var sh = npcSheet;
            foreach (var id in BatQuai.RAW_ID)
            {
                if (!BatQuai.IsNguyenThach(id)) continue; var i0 = id;
                sh.Choice($"Mua 1 {ItemLooks.Goods(id).Name} ({Fmt.Money(Game.BqNtPrice(id))})", () => BqDo(() => g.BqNtBuy(npcId, i0, 1), () => g.BqNtBuyWhy(npcId, i0, 1), g),
                    why: g.BqNtBuyWhy(npcId, id, 1), pic: ItemArt.Goods(id, true), q: ItemLooks.Goods(id).Quality);
            }
            Say(BatQuaiTalk.TH_NT);
        }
    }
}
