using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Hành trang dựng theo JX2 (chủ dự án 23/12/2026), dùng chung cho Túi đồ và Thủ khố: cửa sổ Hành trang (update_c/4b7593bb, 228 × 400,
    /// lưới 5 × 6 tại 12, 68) và cửa sổ Mở rộng hành trang (update_c/0fd2045a, 223 × 310, lưới 5 × 6 tại 12, 34, lật trang ở đáy).
    /// Ô theo thứ tự trang bị, dược phẩm (mỗi loại mỗi phẩm cấp một ô), món hàng (mỗi loại một ô), như Chars.BagUsed; ô 0–29 ở trang
    /// chính, 30–59 ở trang mở rộng thứ nhất, 60–89 ở trang mở rộng thứ hai (mở bằng Shops.BAG_EXT_ITEM).
    /// </summary>
    public static class Jx2Bag
    {
        public const float W = 228, H = 400, EXT_W = 223, EXT_H = 310;
        const float GRID_X = 12, GRID_Y = 68, EXT_GRID_Y = 34;
        const int COLS = 5;

        /// <summary>Một ô hành trang: món trang bị, hoặc dược phẩm (PotK, PotT), hoặc món hàng (Goods)</summary>
        public struct Slot { public Item It; public string PotK; public int PotT; public string Goods; }

        /// <summary>Cửa sổ mở rộng đang mở và trang đang xem (0: mở rộng thứ nhất, 1: thứ hai); giữ giữa hai lần dựng lại</summary>
        public static bool ExtOpen;
        public static int ExtPage;

        public static List<Slot> Slots(Game g)
        {
            var c = g.C; var r = new List<Slot>();
            foreach (var it in c.Bag) r.Add(new Slot { It = it });
            foreach (var k in new[] { "hp", "mp" })
            {
                var row = c.Pots[k]; if (row == null) continue;
                for (int t = 0; t < row.Count && t < Economy.POT_TIERS; t++) if (row[t] > 0) r.Add(new Slot { PotK = k, PotT = t });
            }
            foreach (var id in Shops.HELD) if (g.GoodsHave(id, false) >= 1 || g.GoodsHave(id, true) >= 1) r.Add(new Slot { Goods = id });
            foreach (var id in Pouches.Owned(c.Mats)) r.Add(new Slot { Goods = id });
            foreach (var id in TheLuc.BagOwned(c.Mats)) r.Add(new Slot { Goods = id });
            // Thương Hải Châu chưa giám định, Bột Trân Châu (châu đã giám định nằm ở Tráp của bảng châu)
            foreach (var id in ThuongHai.BagOwned(c.Mats)) r.Add(new Slot { Goods = id });
            // Món thưởng boss thế giới game chưa có công dụng (Data/WorldBoss.GOODS)
            foreach (var id in WorldBoss.BagOwned(c.Mats)) r.Add(new Slot { Goods = id });
            return r;
        }

        /// <summary>Số trang mở rộng (1 hoặc 2 theo Chars.BagCap; nhiều ô hơn sức chứa thì thêm trang để vẫn thấy hết)</summary>
        public static int ExtPages(Game g, int n) => Math.Max(1, (Math.Max(Chars.BagCap(g.C), n) - Chars.BAG_PAGE + Chars.BAG_PAGE - 1) / Chars.BAG_PAGE);

        /// <summary>
        /// Một nút ở hàng nút trên của cửa sổ Hành trang: tranh JX2 (Art) hoặc ấn tiên hiệp (Icon, cho chức năng JX2 không có), vị trí x
        /// theo ini, chú thích, việc làm, bấm được không
        /// </summary>
        public struct Tool { public string Art, Icon; public float X; public string Tip; public Action Fn; public bool On; }

        /// <summary>
        /// Cửa sổ Hành trang: tiêu đề, nút đóng, hàng nút trên (nền ô nút ImgDitu ở 10, 40, 70, 100, 130), lưới 30 ô đầu, sức chứa, tiền
        /// vàng, bạc, đồng, ba dòng dưới (JX2 là Tiền Xu, Kim Phiếu, Ngân Phiếu; game là linh thạch, linh thạch khóa, tinh thiết)
        /// </summary>
        public static Jx2Win Main(Game g, float k, List<Slot> slots, Func<Slot, float, VisualElement> cell, Tool[] tools, Action close)
        {
            var c = g.C; var w = new Jx2Win("bag_frame", W, H, k);
            w.Text("Hành trang", 25, 8, 146, 16, 16, Jx2Win.TITLE, TextAnchor.MiddleCenter);
            w.Btn("btn_close", 200, 5, "Đóng", close);
            foreach (var x in new float[] { 10, 40, 70, 100, 130 }) w.Img("btn_slot", x, 32);
            foreach (var t in tools)
                if (t.Icon != null) w.IconBtn(t.Icon, t.X - 1.5f, 35, 26, t.Tip, t.Fn, t.On); else w.Btn(t.Art, t.X, 34, t.Tip, t.Fn, t.On);
            for (int i = 0; i < Chars.BAG_PAGE && i < slots.Count; i++) w.Cell(cell(slots[i], w.CellSize), i, GRID_X, GRID_Y, COLS);
            int used = Chars.BagUsed(c), cap = Chars.BagCap(c);
            w.Text($"{Fmt.Num(used)}/{Fmt.Num(cap)} ô", 30, 320, 70, 14, 14, used >= cap ? "#ff7a6a" : Jx2Win.WEIGHT);
            var m = Economy.SplitMoney(c.Money);
            w.Text(Fmt.Num(m.Vang), 110, 320, 34, 14, 14, Jx2Win.GOLD, TextAnchor.MiddleRight);
            w.Text(Fmt.Num(m.Bac), 164, 320, 20, 14, 14, Jx2Win.SILVER, TextAnchor.MiddleRight);
            w.Text(Fmt.Num(m.Dong), 190, 320, 24, 14, 14, Jx2Win.COPPER, TextAnchor.MiddleRight);
            w.Text("Linh thạch: " + Fmt.Num(c.LsT), 23, 340, 200, 12, 12, Jx2Win.LINE);
            w.Text("Linh thạch khóa: " + Fmt.Num(c.LsK), 23, 360, 200, 12, 12, Jx2Win.LINE);
            w.Text("Tinh thiết: " + Fmt.Num(c.Iron), 23, 380, 200, 12, 12, Jx2Win.LINE);
            return w;
        }

        /// <summary>Cửa sổ Mở rộng hành trang: lưới 30 ô của trang mở rộng đang xem, lật trang (153, 284), (195, 284), số trang (165, 284)</summary>
        public static Jx2Win Ext(Game g, float k, List<Slot> slots, Func<Slot, float, VisualElement> cell, Action refresh)
        {
            // Luôn có ít nhất hai trang mở rộng để thấy trang thứ hai (khóa thì phủ mờ, ghi cách mở)
            int pages = Math.Max(2, ExtPages(g, slots.Count)); if (ExtPage >= pages) ExtPage = pages - 1; if (ExtPage < 0) ExtPage = 0;
            var w = new Jx2Win("bagext_frame", EXT_W, EXT_H, k);
            w.Text("Mở rộng hành trang", 25, 8, 146, 16, 16, Jx2Win.TITLE, TextAnchor.MiddleCenter);
            w.Btn("btn_close", 200, 5, "Đóng", () => { ExtOpen = false; refresh(); });
            int from = Chars.BAG_PAGE * (1 + ExtPage);
            for (int i = from; i < from + Chars.BAG_PAGE && i < slots.Count; i++) w.Cell(cell(slots[i], w.CellSize), i - from, GRID_X, EXT_GRID_Y, COLS);
            // Trang mở rộng thứ hai chưa mở: phủ mờ lưới, ghi cách mở
            if (from >= Chars.BagCap(g.C) && from >= slots.Count)
            {
                var lk = w.Box(GRID_X, EXT_GRID_Y, 205, 246); lk.style.backgroundColor = new Color(0, 0, 0, 0.55f);
                w.Text("Dùng " + ItemLooks.Goods(Shops.BAG_EXT_ITEM).Name + " (Ngự Các) để mở trang này", 14, 150, 200, 14, 11, Jx2Win.LABEL, TextAnchor.MiddleCenter);
            }
            w.Btn("btn_prev", 153, 284, "Trang trước", () => { ExtPage--; refresh(); }, ExtPage > 0);
            w.Btn("btn_next", 195, 284, "Trang sau", () => { ExtPage++; refresh(); }, ExtPage + 1 < pages);
            w.Text(Fmt.Num(ExtPage + 1), 165, 284, 30, 12, 12, Jx2Win.SILVER, TextAnchor.MiddleCenter);
            return w;
        }

        /// <summary>Ô của một Slot dựng bằng ô có sẵn (GearUi.Cell, PotCell, GoodsCell)</summary>
        public static Button Cell(Game g, Slot s, float size, bool sel, bool better, Action click)
        {
            if (s.It != null) return GearUi.Cell(g, s.It, sel, better, click, size);
            if (s.PotK != null) return GearUi.PotCell(g, s.PotK, s.PotT, sel, click, size);
            return GearUi.GoodsCell(g, s.Goods, sel, click, size);
        }
    }
}
