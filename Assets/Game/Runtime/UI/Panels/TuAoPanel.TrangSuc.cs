using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Thẻ Trang sức của Tủ áo (Tiểu Tiểu Ngọc Lâu của VNG; docs/thiet-ke/thoi-trang.md mục 15, vòng T9): món trang sức đeo hông đúng dáng theo
    /// nhóm của collect/ornament.txt, ba nút giá điểm Phong Hoa (1 Tuần, 1 Tháng, Vĩnh cửu), món đã có thì Lấy ra (30 ngày, PopPrice vàng).
    /// Chọn món thì chân dung bên phải mặc thử (hình trang sức gắn xương từ vòng T11) và thẻ đồ xem trước như ngoại trang
    /// </summary>
    public sealed partial class TuAoPanel
    {
        void TsTab(Game g, VisualElement list)
        {
            var c = g.C; int body = ThoiTrang.BodyOf(c);
            var hd = Lbl($"Điểm Phong Hoa {Fmt.Num(g.TsPoints)}", 14, "#ffe6a8", true); hd.style.marginBottom = 2; list.Add(hd);
            list.Add(GearUi.Dim("Trang sức đeo hông chỉ để trang trí, món vĩnh viễn trong ngăn cộng Mị lực.", 12));
            string grp = null;
            foreach (var x in TrangSuc.ORNS)
            {
                if (x.Body != body) continue;
                if (x.Group != grp) { grp = x.Group; var gl = Lbl(grp, 13, Theme.Cur.Ac, true); gl.style.marginTop = 6; list.Add(gl); }
                var t = Jx2Items.Get(x.T); bool owned = g.TsOwned(x.Idx);
                var r = Row(); r.style.alignItems = Align.Center; r.style.marginBottom = 3; r.style.paddingLeft = r.style.paddingRight = 4;
                // Chọn món thì cột thử trên chân dung và thẻ xem trước chiếm chỗ: tên giữ tối thiểu 120 điểm ảnh, nút giá xuống dòng khi hẹp
                r.style.flexWrap = Wrap.Wrap;
                if (sel == x.T) r.style.backgroundColor = new Color(1, 0.85f, 0.45f, 0.10f);
                r.Add(Icon(x.T));
                var info = new VisualElement(); info.style.flexGrow = 1; info.style.flexShrink = 1; info.style.minWidth = 120;
                info.Add(Lbl(t?.Name ?? x.T, 14, owned ? Theme.SETC : "#f0e6d2", true));
                info.Add(Lbl(ThoiTrang.PartName(t?.Slot) + (x.Charm > 0 ? $" · mị lực {Fmt.Num(x.Charm)}" : "") + (owned ? " · đã có" : ""), 12, GearUi.DIM));
                r.Add(info);
                var tt = x.T; info.RegisterCallback<ClickEvent>(_ => { sel = tt; Host.Refresh(); });
                int idx = x.Idx;
                if (owned)
                {
                    var b = Btn($"Lấy ra {Fmt.Money(g.TsPopCost(idx))}", Act(() => { string w = g.TsPopWhy(idx); var it = w == null ? g.TsPop(idx) : null; if (it == null) Fail(w ?? "Chưa lấy ra được."); else Note = $"Đã lấy {Items.ItemName(it)} ra túi đồ."; }), "#2d3a22", 12);
                    b.style.flexShrink = 0; r.Add(b);
                }
                for (int m = 0; m < 3; m++)
                {
                    if (!(x.Sell[m] > 0) || (m == 2 && owned)) continue;
                    int mode = m;
                    var b = Btn($"{ThoiTrang.SELL_NAME[m]} {Fmt.Num(x.Sell[m])}", Act(() =>
                    {
                        string w = g.TsBuyWhy(idx, mode); var it = w == null ? g.TsBuy(idx, mode) : null;
                        if (it == null) Fail(w ?? "Chưa mua được."); else Note = $"Đã mua {Items.ItemName(it)}, cất vào túi đồ" + (mode == 2 ? ", món đã lưu vào ngăn trang sức." : ".");
                    }), g.TsPoints >= x.Sell[m] ? "#2d3a22" : "#3a2222", 12);
                    b.style.flexShrink = 0; r.Add(b);
                }
                list.Add(r);
            }
        }

        /// <summary>Thẻ Cổ Linh: hàng ngoại trang phái của tiệm tạp hóa Cổ Linh Thạch 3001 (vòng T12), chọn món thì thử áo, xem trước như thẻ Bán</summary>
        void ClTab(Game g, VisualElement list)
        {
            var c = g.C; int body = ThoiTrang.BodyOf(c);
            var hd = Lbl($"Cổ Linh Thạch {Fmt.Num(g.TclCoLinh)}", 14, "#ffe6a8", true); hd.style.marginBottom = 2; list.Add(hd);
            list.Add(GearUi.Dim("Tiệm tạp hóa Cổ Linh Thạch: ngoại trang phái, mỗi món 10 Cổ Linh Thạch và 3 vàng, hạn 30 ngày.", 12));
            for (int i = 0; i < TiemCoLinh.WARES.Length; i++)
            {
                var w = TiemCoLinh.WARES[i]; if (w.Body != body) continue;
                var t = Jx2Items.Get(w.T); string why = g.TclWhy(i);
                var r = Row(); r.style.alignItems = Align.Center; r.style.marginBottom = 3; r.style.paddingLeft = r.style.paddingRight = 4;
                if (sel == w.T) r.style.backgroundColor = new Color(1, 0.85f, 0.45f, 0.10f);
                r.Add(Icon(w.T));
                var info = new VisualElement(); info.style.flexGrow = 1; info.style.flexShrink = 1; info.style.minWidth = 0;
                info.Add(Lbl(t?.Name ?? w.T, 14, "#f0e6d2", true));
                info.Add(Lbl(ThoiTrang.PartName(t?.Slot) + $" · {Fmt.Num(w.CoLinh)} Cổ Linh Thạch, {Fmt.Money(TrangBiBo.Money(w.Money / 10000))}" + (why != null ? " · " + why : ""), 12, why != null ? GearUi.RED : GearUi.DIM));
                r.Add(info);
                var tt = w.T; info.RegisterCallback<ClickEvent>(_ => { sel = tt; Host.Refresh(); });
                int k = i;
                var b = Btn("Đổi", Act(() => { string ww = g.TclWhy(k); var it = ww == null ? g.TclBuy(k) : null; if (it == null) Fail(ww ?? "Chưa đổi được."); else Note = $"Đã đổi {Items.ItemName(it)}, cất vào túi đồ."; }), why == null ? "#2d3a22" : "#3a2222", 12);
                b.style.flexShrink = 0; r.Add(b);
                list.Add(r);
            }
        }
    }
}
