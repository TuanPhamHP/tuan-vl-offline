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
    /// Chọn món thì thẻ đồ xem trước bên phải như ngoại trang
    /// </summary>
    public sealed partial class TuAoPanel
    {
        void TsTab(Game g, VisualElement list)
        {
            var c = g.C; int body = ThoiTrang.BodyOf(c);
            var hd = Lbl($"Điểm Phong Hoa {Fmt.Num(g.TsPoints)}", 14, "#ffe6a8", true); hd.style.marginBottom = 2; list.Add(hd);
            list.Add(GearUi.Dim("Trang sức đeo hông chỉ để trang trí, món vĩnh viễn trong ngăn cộng Mị lực. Hình trên người chưa có (chờ vòng hiệu ứng).", 12));
            string grp = null;
            foreach (var x in TrangSuc.ORNS)
            {
                if (x.Body != body) continue;
                if (x.Group != grp) { grp = x.Group; var gl = Lbl(grp, 13, Theme.Cur.Ac, true); gl.style.marginTop = 6; list.Add(gl); }
                var t = Jx2Items.Get(x.T); bool owned = g.TsOwned(x.Idx);
                var r = Row(); r.style.alignItems = Align.Center; r.style.marginBottom = 3; r.style.paddingLeft = r.style.paddingRight = 4;
                if (sel == x.T) r.style.backgroundColor = new Color(1, 0.85f, 0.45f, 0.10f);
                r.Add(Icon(x.T));
                var info = new VisualElement(); info.style.flexGrow = 1; info.style.flexShrink = 1; info.style.minWidth = 0;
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
    }
}
