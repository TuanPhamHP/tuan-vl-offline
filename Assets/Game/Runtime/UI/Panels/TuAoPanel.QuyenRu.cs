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
    /// được; mỗi hàng có ô icon gốc JX2 (hộp, túi theo other.txt; thú cưỡi theo icon ngựa; trang sức theo icon món), mốc tổng Mị lực, giá
    /// điểm, nút Đổi (lý do đỏ khi chưa đổi được). Chạm hàng thì xem thử bên phải (mục 15.7): trang sức mặc thử như thẻ Trang sức, hộp
    /// ngoại trang và túi trang sức mặc cả bộ mở ra, thú cưỡi cưỡi thử. Chỉ bày hàng hợp giới tính, dáng của người chơi
    /// </summary>
    public sealed partial class TuAoPanel
    {
        void QrTab(Game g, VisualElement list)
        {
            var c = g.C;
            var hd = Lbl($"Điểm quyến rũ dùng được {Fmt.Num(System.Math.Floor(g.TqrUsable))}", 14, "#f2c0e0", true); hd.style.marginBottom = 4; list.Add(hd);
            list.Add(GearUi.Dim("Mị lực tổng tăng thêm bao nhiêu thì điểm dùng được tăng bấy nhiêu; đổi hàng chỉ trừ điểm dùng được, không giảm Mị lực. Chạm một hàng để xem thử.", 12));
            for (int i = 0; i < TiemQuyenRu.WARES.Length; i++)
            {
                var w = TiemQuyenRu.WARES[i]; if (!TiemQuyenRu.Fits(w, c)) continue;
                string k = TiemQuyenRu.Kind(w.Jx); bool on = qrSel == i;
                var r = Row(); r.style.alignItems = Align.Center; r.style.marginBottom = 3; r.style.paddingLeft = r.style.paddingRight = 4; SelBg(r, on);
                r.Add(QrPic(w.Jx, k, on));
                var info = new VisualElement(); info.style.flexGrow = 1; info.style.flexShrink = 1; info.style.minWidth = 0;
                string why = g.TqrWhy(i);
                info.Add(Lbl(w.Name, 14, why == null ? "#f0e6d2" : "#b8a88a", true));
                string kind = k == TiemQuyenRu.K_MOUNT ? "Thú cưỡi" : k == TiemQuyenRu.K_BOX ? "Hộp ngoại trang" : k == TiemQuyenRu.K_BAG ? "Túi trang sức" : "Trang sức đeo hông";
                info.Add(Lbl(kind + (w.Limit > 0 ? $" · Mị lực từ {Fmt.Num(w.Limit)}" : ""), 12, GearUi.DIM));
                if (why != null) { var wl = Lbl(why, 12, GearUi.RED); wl.style.whiteSpace = WhiteSpace.Normal; info.Add(wl); }
                r.Add(info);
                int idx = i;
                var b = Btn($"Đổi {Fmt.Num(w.Cost)}", Act(() => { string ww = g.TqrWhy(idx); if (ww != null || !g.TqrBuy(idx)) Fail(ww ?? "Chưa đổi được."); else Note = $"Đã đổi {w.Name}."; }),
                    why == null ? "#2d3a22" : "#3a2222", 12);
                b.style.flexShrink = 0; r.Add(b);
                r.RegisterCallback<ClickEvent>(e => { if (e.target is Button) return; if (qrSel == idx) ClearSel(); else QrPick(g, idx); Host.Refresh(); });
                r.pickingMode = PickingMode.Position;
                list.Add(r);
            }
        }

        /// <summary>Ô icon của hàng: hộp, túi theo tranh lớn của other.txt; thú cưỡi theo icon ngựa (viền bậc); trang sức theo icon món</summary>
        static VisualElement QrPic(string jx, string kind, bool on)
        {
            if (kind == TiemQuyenRu.K_MOUNT) { var md = Mounts.Get(TiemQuyenRu.MountOf(jx)); return Pic(md != null ? MountUi.Icon(md) : null, MountUi.Q(md), on, 40, md?.Name); }
            if (kind == TiemQuyenRu.K_ORN) return Pic(ItemArt.Of(new Item { T = TiemQuyenRu.OrnOf(jx) }, true), 3, on, 40);
            return Pic(TuAoArt.Ware(jx), 3, on, 40);
        }

        /// <summary>Chọn hàng thứ i để xem thử: trang sức theo mã món, thú cưỡi theo id, hộp, túi theo các món mở ra đúng dáng</summary>
        void QrPick(Game g, int i)
        {
            ClearSel(); qrSel = i;
            var w = TiemQuyenRu.WARES[i]; string k = TiemQuyenRu.Kind(w.Jx);
            if (k == TiemQuyenRu.K_ORN) sel = TiemQuyenRu.OrnOf(w.Jx);
            else if (k == TiemQuyenRu.K_MOUNT) selMount = TiemQuyenRu.MountOf(w.Jx);
            else { selSet = TiemQuyenRu.Contents(w.Jx, w.Name, ThoiTrang.BodyOf(g.C)); selSetName = w.Name; }
        }
    }
}
