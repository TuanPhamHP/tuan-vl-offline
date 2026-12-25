// Bảng Nhân vật, khối Ngoại trang (docs/thiet-ke/thoi-trang.md mục 11): ba ô nón, áo, quần, nút Hiển thị ngoại trang. Chạm ô đang mặc thì
// mở thẻ đồ kèm Tháo ra như ô trang bị; ô trống thì nhắc nguồn nhận.
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    public sealed partial class CharPanel
    {
        /// <summary>Tên ngắn ba ô ngoại trang (JX2: Phục trang nón, áo khoác, Ngoại trang quần)</summary>
        static readonly string[] TT_SHORT = { "Nón", "Áo", "Quần" };

        VisualElement TtBlock(Game g, VsMode mode)
        {
            var c = g.C; bool desk = mode == VsMode.Desk, col = mode == VsMode.Col;
            float cell = desk ? 50 : col ? 28 : 40; int fs = desk ? 12 : col ? 10 : 11;
            var blk = GearUi.El(); blk.style.flexShrink = 0;
            if (!col)
            {
                GearUi.Bg(blk, Theme.BG1, 0.9f); GearUi.Bd(blk, Theme.Col(Theme.LINE)); Radius(blk, 3);
                blk.style.paddingLeft = blk.style.paddingRight = desk ? 8 : 6; blk.style.paddingTop = blk.style.paddingBottom = desk ? 6 : 4;
            }
            else blk.style.marginBottom = 2;

            int n = 0; foreach (var k in ThoiTrang.SLOTS) if (c.Equip[k] != null) n++;
            var hd = Row(); hd.style.flexShrink = 0; hd.style.marginBottom = desk ? 5 : 3;
            hd.Add(Lbl("Ngoại trang", fs + 1, Theme.Cur.Ac, true));
            var il = Lbl($"{n}/{ThoiTrang.SLOTS.Length}" + (n > 0 && !g.TtShown ? " · đang ẩn" : ""), fs - 1, Theme.TX3); il.style.marginLeft = 5; il.style.flexGrow = 1;
            il.style.flexShrink = 1; il.style.minWidth = 0; il.style.whiteSpace = WhiteSpace.NoWrap; il.style.overflow = Overflow.Hidden; hd.Add(il);
            blk.Add(hd);

            var cells = Row(); cells.style.flexShrink = 0; cells.style.alignItems = Align.FlexStart; cells.style.justifyContent = Justify.SpaceBetween;
            for (int i = 0; i < ThoiTrang.SLOTS.Length; i++)
            {
                var k = ThoiTrang.SLOTS[i]; var it = c.Equip[k];
                var w = GearUi.El(); w.style.alignItems = Align.Center; w.style.flexShrink = 0; w.style.width = desk ? cell + 14 : cell;
                w.Add(GearUi.SlotCell(g, k, it, sel == k, () =>
                {
                    Msg = null; Note = null;
                    if (it == null) Note = "Ô ngoại trang còn trống: nhận khi bái sư, mua ở Tủ áo Thiên Biến Tiếu, Ngự Các hay tiệm phái, rồi mặc vào. Ngoại trang chỉ đổi hình, không có thuộc tính.";
                    else sel = sel == k ? null : k;
                    Host.Refresh();
                }, cell, TT_SHORT[i], desk ? 10 : col ? 7 : 9));
                if (desk) { var l = Lbl(TT_SHORT[i], 10, it != null ? Theme.TX2 : Theme.TX4); l.style.unityTextAlign = TextAnchor.MiddleCenter; l.style.marginTop = 1; w.Add(l); }
                cells.Add(w);
            }
            // Nút Hiển thị ngoại trang (CheckButton của bảng nhân vật client JX2): bật là ngoại trang đè hình đồ thật
            bool on = g.TtShown;
            var tg = UiIcons.Tile("hien_thi", col ? "" : on ? "Đang hiện" : "Đang ẩn", () => { g.TtShow(!g.TtShown); Msg = null; Note = g.TtShown ? "Hiện ngoại trang trên người." : "Ẩn ngoại trang, hiện hình đồ thật."; Host.Refresh(); },
                desk ? 34 : col ? 22 : 28, "Hiển thị ngoại trang: " + (on ? "đang bật" : "đang tắt"));
            Radius(tg, 4); tg.style.flexShrink = 0;
            if (on) { GearUi.Bg(tg, Theme.BG3, 0.95f); GearUi.Bd(tg, Theme.Col(Theme.Cur.Ac, 0.8f)); } else GearUi.Bg(tg, Theme.BG0, 0.7f);
            cells.Add(tg);
            blk.Add(cells);
            return blk;
        }
    }
}
