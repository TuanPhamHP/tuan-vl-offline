using System;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using TL = LacKiem.Data.TheLuc;
using static LacKiem.Runtime.UI.TtgUi;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Màn Mỏ linh khoáng (tieu-the-gioi-2.md mục 8, mẫu 9): thẻ Hầm mỏ (bốn loại khoáng, số đang có trong kho vì khoáng đào về thẳng kho,
    /// loại chưa mở ghi cảnh mở; linh thú đang đào, con đang chọn, Đổi con sang Tổ Linh Thú, Khí Phường) và thẻ Nâng cấp.
    /// </summary>
    public sealed partial class TheLucView
    {
        /// <summary>Linh thú đào mỏ đang chọn ở thẻ Hầm mỏ</summary>
        double selMiner = -1;

        void ManMo(Game g, TlState t)
        {
            mTitle = "Mỏ linh khoáng";
            var tb = ManTabs(("ham", "nut_dao", "Hầm mỏ", null), TheNang(g, "mo"));
            ManCanh("trong_mo");
            if (tb == "nang") { ManNangCap(g, t, "mo"); return; }
            var miners = t.Disciples.FindAll(d => d.Job == "khai");
            if (miners.Find(d => d.Id == selMiner) == null) selMiner = miners.Count > 0 ? miners[0].Id : -1;
            var sm = miners.Find(d => d.Id == selMiner);
            // Con đang chọn đứng ở tầng trên của hầm
            if (sm != null)
            {
                var sh = P(new VisualElement { pickingMode = PickingMode.Ignore }, 310, 292, 70, 16); Ui.Radius(sh, 35); sh.style.backgroundColor = C("#3a2418", 0.3f);
                P(Hinh(sm.Loyal <= 0 ? $"linhthu_{KindOf(sm)}_luoi" : sm.Hurt > 0 ? $"linhthu_{KindOf(sm)}_dung" : $"linhthu_{KindOf(sm)}_lam", 90, 94), 300, 208);
            }
            double ores = 0; foreach (var o in TL.ORES) ores += t.Store[TL.OreKey(o.Id)];
            ManNhanCanh(null, $"Kho có {Fmt.Num(ores)} khoáng");
            B(Ten("Hầm mỏ"), 30, 18);
            if (t.Lvl < TL.MINE_LVL) { B(Ld($"Mỏ linh khoáng mở khi Lõi tới {TL.CoreName(TL.MINE_LVL)}."), 30, 74, 842); return; }
            for (int i = 0; i < TL.ORES.Length && i < 4; i++)
            {
                var o = TL.ORES[i]; bool open = o.MinLvl <= t.Lvl; var oo = o;
                var box = B(Hop(), 28, 74 + i * 108, 842, 98); box.pickingMode = PickingMode.Position; if (!open) box.style.opacity = 0.55f;
                box.Add(At(Hinh("kh_" + o.Id, 84, 76), 16, 8));
                box.Add(At(Chu(o.Name, 27), 120, 6)); box.Add(At(X(o.Alt), 320, 12));
                box.Add(At(Chu(open ? o.Lore : $"Mở ở cảnh {TL.REALMS[TL.RealmIdx(o.MinLvl)].Name}", 21, CHU_LD), 120, 50, 560));
                if (open) box.Add(At(Chu($"kho {Fmt.Num(t.Store[TL.OreKey(o.Id)])}", 26), 690, 26));
                box.RegisterCallback<ClickEvent>(_ => MSay($"{oo.Name} ({oo.Alt}): {oo.Lore}"));
            }
            B(H("Đang đào"), 30, 516);
            var row = B(Hang(12), 30, 554);
            foreach (var d in miners)
            {
                var id = d.Id; var o = O(TtgArt.Tex($"linhthu_{KindOf(d)}"), null, id == selMiner, false, d.Hurt > 0, 104, 104, 84);
                o.RegisterCallback<ClickEvent>(_ => MPick(() => selMiner = id)); HangAdd(row, o, 12);
                if (row.childCount >= 3) break;
            }
            var plus = O(null, null, false, true, false, 104, 104); plus.Add(Chu("+", 40)); plus.style.opacity = 0.6f;
            plus.RegisterCallback<ClickEvent>(_ => OpenMan("to", "ds")); HangAdd(row, plus, 12);
            float tx = 30 + Math.Min(4, miners.Count + 1) * 116 + 10;
            if (sm != null)
            {
                B(X($"{KindName(sm)}, thể lực {Fmt.Num(sm.Body)}"), tx, 562);
                B(X(sm.Hurt > 0 ? $"Bị thương {Fmt.Num(sm.Hurt)} ngày" : sm.Loyal <= 0 ? "Đang lười, chưa chịu đào" : $"Còn {Fmt.Num(Math.Max(1, TL.MINE_DAYS - sm.Trip))} ngày là về", sm.Hurt > 0 || sm.Loyal <= 0 ? DO : CHU_X), tx, 598);
            }
            else B(X("Mỏ đang vắng. Giao việc Đào mỏ cho một con ở Tổ Linh Thú.", CHU_X, true), tx, 562, 600 - tx);
            B(Chu($"Mỗi {TL.MINE_DAYS} ngày một chuyến, {TL.MINE_MIN} tới {TL.MINE_MAX} khoáng cộng thể lực ÷ {Fmt.Num(TL.MINE_DIV)}; loại thấp dễ ra hơn. Khoáng về thẳng kho.", 19, CHU_LD, true), 30, 676, 580);
            B(Nut(sm != null ? $"linhthu_{KindOf(sm)}" : "linhthu_gau", "Đổi con", () => { if (sm != null) selDisc = sm.Id; OpenMan("to", sm != null ? "the" : "ds"); }, MSay), 626, 600);
            B(Nut("nut_ren", "Khí Phường", () => OpenMan("khi"), MSay, true, g.TlToaOpen("khi") ? null : "Khí Phường chưa mở."), 752, 600);
        }
    }
}
