using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Thẻ Quyến rũ của Tủ áo: Tiệm quyến rũ (equip_shop 3080, docs/thiet-ke/thoi-trang.md mục 15, vòng T5). Dòng đầu là điểm quyến rũ dùng
    /// được; mỗi hàng ghi mốc tổng Mị lực, giá điểm, nút Đổi (lý do đỏ khi chưa đổi được). Chỉ bày hàng hợp giới tính, dáng của người chơi
    /// </summary>
    public sealed partial class TuAoPanel
    {
        void QrTab(Game g, VisualElement list)
        {
            var c = g.C;
            var hd = Lbl($"Điểm quyến rũ dùng được {Fmt.Num(System.Math.Floor(g.TqrUsable))}", 14, "#f2c0e0", true); hd.style.marginBottom = 4; list.Add(hd);
            list.Add(GearUi.Dim("Mị lực tổng tăng thêm bao nhiêu thì điểm dùng được tăng bấy nhiêu; đổi hàng chỉ trừ điểm dùng được, không giảm Mị lực.", 12));
            for (int i = 0; i < TiemQuyenRu.WARES.Length; i++)
            {
                var w = TiemQuyenRu.WARES[i]; if (!TiemQuyenRu.Fits(w, c)) continue;
                var r = Row(); r.style.alignItems = Align.Center; r.style.marginBottom = 3; r.style.paddingLeft = r.style.paddingRight = 4;
                var info = new VisualElement(); info.style.flexGrow = 1; info.style.flexShrink = 1; info.style.minWidth = 0;
                string why = g.TqrWhy(i);
                info.Add(Lbl(w.Name, 14, why == null ? "#f0e6d2" : "#b8a88a", true));
                string kind = TiemQuyenRu.Kind(w.Jx) == TiemQuyenRu.K_MOUNT ? "Thú cưỡi" : TiemQuyenRu.Kind(w.Jx) == TiemQuyenRu.K_BOX ? "Hộp ngoại trang" : TiemQuyenRu.Kind(w.Jx) == TiemQuyenRu.K_BAG ? "Túi trang sức" : "Trang sức đeo hông";
                info.Add(Lbl(kind + (w.Limit > 0 ? $" · Mị lực từ {Fmt.Num(w.Limit)}" : "") + (why != null ? " · " + why : ""), 12, why != null ? GearUi.RED : GearUi.DIM));
                r.Add(info);
                int k = i;
                var b = Btn($"Đổi {Fmt.Num(w.Cost)}", Act(() => { string ww = g.TqrWhy(k); if (ww != null || !g.TqrBuy(k)) Fail(ww ?? "Chưa đổi được."); else Note = $"Đã đổi {w.Name}."; }),
                    why == null ? "#2d3a22" : "#3a2222", 12);
                b.style.flexShrink = 0; r.Add(b);
                list.Add(r);
            }
        }
    }
}
