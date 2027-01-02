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
    /// Hành trang dựng theo JX2 (chủ dự án 23/12/2026), dùng chung cho Túi đồ, Thủ khố và sạp: cửa sổ Hành trang (update_c/4b7593bb,
    /// 228 × 400, lưới 5 × 6 tại 12, 68). Ô theo thứ tự trang bị, dược phẩm (mỗi loại mỗi phẩm cấp một ô), món hàng (mỗi loại một ô), như
    /// Chars.BagUsed. Chủ dự án chốt 29/12/2026 theo hành trang JX2 bản điện thoại: bỏ cửa sổ Mở rộng hành trang bày cạnh, thay bằng cột
    /// ba tab túi dọc sát mép phải khung (túi 1 ô 0–29 là trang chính, túi 2 ô 30–59 là trang mở rộng thứ nhất, túi 3 ô 60–89 là trang mở
    /// rộng thứ hai mở bằng Shops.BAG_EXT_ITEM); túi chưa mở hiện khóa, chạm vào thì thấy lời nhắc cách mở. Tab đang chọn chỉ nhớ trong phiên.
    /// </summary>
    public static class Jx2Bag
    {
        /// <summary>Khung gốc FRAME_W × H; W là cả cửa sổ gồm cột tab túi (TAB_X, rộng TAB_W) sát mép phải khung</summary>
        public const float FRAME_W = 228, H = 400, TAB_X = 229, TAB_W = 31, W = TAB_X + TAB_W;
        const float GRID_X = 12, GRID_Y = 68, TAB_GAP = 4;
        public const int COLS = 5;
        /// <summary>Số hàng lưới của khung gốc và số hàng tối đa khi tính chiều cao cặp bảng Túi đồ, Nhân vật trên máy tính</summary>
        public const int ROWS = 6, ROWS_MAX = 12;
        /// <summary>Số hàng lưới mà một khung kéo cao (hệ số phóng k) cần để cao vừa roomH đơn vị panel: từ ROWS tới ROWS_MAX</summary>
        public static int Rows(float roomH, float k) =>
            roomH <= 0 ? ROWS : Math.Max(ROWS, Math.Min(ROWS_MAX, ROWS + (int)Math.Floor((roomH / k - H) / Jx2Win.PITCH)));
        /// <summary>Chiều cao khung Hành trang có rows hàng lưới (điểm ảnh gốc, chưa nhân hệ số phóng)</summary>
        public static float Height(int rows) => H + (rows - ROWS) * Jx2Win.PITCH;

        /// <summary>Một ô hành trang: món trang bị, hoặc dược phẩm (PotK, PotT), hoặc món hàng (Goods)</summary>
        public struct Slot { public Item It; public string PotK; public int PotT; public string Goods; }

        /// <summary>Tab túi đang chọn (0 là túi 1); giữ giữa hai lần dựng lại và giữa các bảng trong phiên, không lưu save</summary>
        public static int Tab;

        public static List<Slot> Slots(Game g)
        {
            var c = g.C; var r = new List<Slot>();
            foreach (var it in c.Bag) r.Add(new Slot { It = it });
            foreach (var k in Economy.POT_KINDS)
            {
                var row = c.Pots[k]; if (row == null) continue;
                for (int t = 0; t < row.Count && t < Economy.PotTiers(k); t++) if (row[t] > 0) r.Add(new Slot { PotK = k, PotT = t });
            }
            // Món hàng theo thứ tự của Chars.BagGoods (rương Thủ khố dùng chung danh sách này để biết món nào gửi được)
            foreach (var id in Chars.BagGoods(c)) r.Add(new Slot { Goods = id });
            return r;
        }

        /// <summary>
        /// Số tab túi: đủ túi cho sức chứa tối đa (năm túi, cả túi còn khóa); số ô nhiều hơn sức chứa tối đa (món xếp chồng tràn) thì thêm túi cho
        /// thấy hết
        /// </summary>
        public static int Tabs(int n) => Math.Max((Chars.BAG_BASE + Chars.BAG_EXT) / Chars.BAG_PAGE, (n + Chars.BAG_PAGE - 1) / Chars.BAG_PAGE);

        /// <summary>
        /// Một nút ở hàng nút trên của cửa sổ Hành trang: tranh JX2 (Art) hoặc ấn tiên hiệp (Icon, cho chức năng JX2 không có), vị trí x
        /// theo ini, chú thích, việc làm, bấm được không
        /// </summary>
        public struct Tool { public string Art, Icon; public float X; public string Tip; public Action Fn; public bool On; }

        /// <summary>
        /// Cửa sổ Hành trang: tiêu đề, nút đóng, hàng nút trên (nền ô nút ImgDitu ở 10, 40, 70, 100, 130), lưới 30 ô của túi đang chọn, cột
        /// tab túi bên phải, sức chứa, tiền vàng, bạc, đồng, ba dòng dưới (JX2 là Tiền Xu, Kim Phiếu, Ngân Phiếu; game là linh thạch, linh
        /// thạch khóa, tinh thiết). refresh dựng lại bảng khi đổi tab
        /// </summary>
        public static Jx2Win Main(Game g, float k, List<Slot> slots, Func<Slot, float, VisualElement> cell, Tool[] tools, Action close, Action refresh)
        {
            var c = g.C; var w = new Jx2Win("bag_frame", W, H, k, FRAME_W);
            w.Text("Hành trang", 25, 8, 146, 16, 16, Jx2Win.TITLE, TextAnchor.MiddleCenter);
            w.Btn("btn_close", 200, 5, "Đóng", close);
            foreach (var x in new float[] { 10, 40, 70, 100, 130 }) w.Img("btn_slot", x, 32);
            foreach (var t in tools)
                if (t.Icon != null) w.IconBtn(t.Icon, t.X - 1.5f, 35, 26, t.Tip, t.Fn, t.On); else w.Btn(t.Art, t.X, 34, t.Tip, t.Fn, t.On);
            int tabs = Tabs(slots.Count); if (Tab >= tabs) Tab = tabs - 1; if (Tab < 0) Tab = 0;
            int from = Tab * Chars.BAG_PAGE, end = from + Chars.BAG_PAGE;
            for (int i = from; i < end && i < slots.Count; i++) w.Cell(cell(slots[i], w.CellSize), i - from, GRID_X, GRID_Y, COLS);
            // Phần chưa mở (từ sức chứa tới sức chứa tối đa): phủ mờ các hàng đó, ghi cách mở; phần quá sức chứa tối đa phủ kín. Vùng phủ
            // bắt đầu từ hàng trọn đầu tiên, để hàng dở (số ô tràn sức chứa không chia hết cho 5) vẫn thấy món
            int cap = Math.Max(Chars.BagCap(c), slots.Count), max = Math.Max(Chars.BAG_BASE + Chars.BAG_EXT, slots.Count);
            string howTo = "Dùng " + ItemLooks.Goods(Shops.BAG_EXT_ITEM).Name + " (Ngự Các) để mở";
            void Cover(int a, int b, Color col, string text)
            {
                a = Math.Max(a, from); b = Math.Min(b, end); if (a >= b) return;
                int r0 = (a - from + COLS - 1) / COLS, r1 = (b - from + COLS - 1) / COLS; if (r0 >= r1) return;
                var lk = w.Box(GRID_X, GRID_Y + r0 * Jx2Win.PITCH, 205, (r1 - r0) * Jx2Win.PITCH); lk.style.backgroundColor = col;
                if (text == null) return;
                float my = GRID_Y + (r0 + r1) * Jx2Win.PITCH / 2;
                w.Img("btn_lock_box", GRID_X + 91, my - 34);
                w.Text("Túi " + (Tab + 1) + " chưa mở", 14, my - 4, 200, 14, 13, Jx2Win.TITLE, TextAnchor.MiddleCenter);
                w.Text(howTo, 14, my + 14, 200, 14, 11, Jx2Win.LABEL, TextAnchor.MiddleCenter);
            }
            Cover(cap, max, new Color(0, 0, 0, 0.55f), howTo);
            Cover(max, end, new Color(0.02f, 0.05f, 0.055f, 0.92f), null);
            // Cột tab túi dọc ngang tầm lưới, như hành trang JX2 bản điện thoại: túi đang chọn nền xanh lá sáng với tranh túi màu; túi khác
            // nền xám với tranh túi xám (khung nhấn của nút Mở rộng hành trang); túi còn khóa thêm ổ khóa
            float th = (ROWS * Jx2Win.PITCH - TAB_GAP * (tabs - 1)) / tabs;
            for (int t = 0; t < tabs; t++)
            {
                int tt = t; bool on = t == Tab, locked = t * Chars.BAG_PAGE >= cap;
                string tip = "Túi " + (t + 1) + (locked ? ": " + howTo : "");
                w.Tab(TAB_X, GRID_Y + t * (th + TAB_GAP), TAB_W, th, on, locked, on ? "btn_exbag" : "btn_exbag_1", (t + 1).ToString(), tip,
                    () => { if (Tab == tt) return; Tab = tt; refresh(); });
            }
            int used = Chars.BagUsed(c), capN = Chars.BagCap(c);
            w.Text($"{Fmt.Num(used)}/{Fmt.Num(capN)} ô", 30, 320, 70, 14, 14, used >= capN ? "#ff7a6a" : Jx2Win.WEIGHT);
            var m = Economy.SplitMoney(c.Money);
            w.Text(Fmt.Num(m.Vang), 110, 320, 34, 14, 14, Jx2Win.GOLD, TextAnchor.MiddleRight);
            w.Text(Fmt.Num(m.Bac), 164, 320, 20, 14, 14, Jx2Win.SILVER, TextAnchor.MiddleRight);
            w.Text(Fmt.Num(m.Dong), 190, 320, 24, 14, 14, Jx2Win.COPPER, TextAnchor.MiddleRight);
            w.Text("Linh thạch: " + Fmt.Num(c.LsT), 23, 340, 200, 12, 12, Jx2Win.LINE);
            w.Text("Linh thạch khóa: " + Fmt.Num(c.LsK), 23, 360, 200, 12, 12, Jx2Win.LINE);
            w.Text("Tinh thiết: " + Fmt.Num(c.Iron), 23, 380, 200, 12, 12, Jx2Win.LINE);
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
