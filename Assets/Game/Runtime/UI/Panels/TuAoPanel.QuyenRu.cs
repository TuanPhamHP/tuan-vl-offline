using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Mục Quyến rũ của Tủ áo: Tiệm quyến rũ (equip_shop 3080, docs/thiet-ke/thoi-trang.md mục 15, vòng T5) trong danh sách thả xuống. Nhóm theo
    /// loại hàng (hộp ngoại trang, túi trang sức, thú cưỡi, trang sức đeo hông); mỗi món đổi bằng điểm quyến rũ dùng được, nhận vĩnh viễn nên ô
    /// Vĩnh cửu đánh dấu sẵn; mốc tổng Mị lực ghi ở chữ phụ. Chạm hàng thì mặc thử (mục 15.7): trang sức mặc thử, hộp và túi mặc cả bộ mở ra,
    /// thú cưỡi hiện riêng con thú. Chỉ bày hàng hợp giới tính, dáng của người chơi
    /// </summary>
    public sealed partial class TuAoPanel
    {
        static string QrKind(string k) => k == TiemQuyenRu.K_MOUNT ? "Thú cưỡi" : k == TiemQuyenRu.K_BOX ? "Hộp ngoại trang" : k == TiemQuyenRu.K_BAG ? "Túi trang sức" : "Trang sức đeo hông";

        /// <summary>Gắn đường đổi hàng i của Tiệm quyến rũ vào món e: điểm quyến rũ, vĩnh viễn</summary>
        void QrRoute(Game g, Ent e, int i)
        {
            var w = TiemQuyenRu.WARES[i]; int k = i;
            e.Cur = CUR_QR; e.Mode = 2; e.Cost = new[] { w.Cost };
            e.Why = _ => g.TqrWhy(k); e.Buy = _ => g.TqrBuy(k) ? w.Name : null;
            if (w.Limit > 0) e.Sub = (string.IsNullOrEmpty(e.Sub) ? "" : e.Sub + " · ") + "Mị lực từ " + Fmt.Num(w.Limit);
        }

        /// <summary>Tiệm quyến rũ: các nhóm theo loại hàng, theo thứ tự bày của server</summary>
        List<Grp> QrGroups(Game g)
        {
            var c = g.C; var gs = new List<Grp>(); var by = new Dictionary<string, Grp>(); int body = ThoiTrang.BodyOf(c);
            for (int i = 0; i < TiemQuyenRu.WARES.Length; i++)
            {
                var w = TiemQuyenRu.WARES[i]; if (!TiemQuyenRu.Fits(w, c)) continue;
                string k = TiemQuyenRu.Kind(w.Jx); Ent e;
                if (k == TiemQuyenRu.K_MOUNT)
                {
                    var d = Mounts.Get(TiemQuyenRu.MountOf(w.Jx)); if (d == null) continue;
                    e = MountEnt(g, "w" + i, d);
                }
                else if (k == TiemQuyenRu.K_ORN)
                {
                    var t = Jx2Items.Get(TiemQuyenRu.OrnOf(w.Jx)); if (t == null) continue;
                    e = TplEnt(g, "w" + i, t, null); e.Name = w.Name;
                }
                else
                {
                    var tpls = new List<ItemTpl>(); foreach (var t in TiemQuyenRu.Contents(w.Jx, w.Name, body)) { var x = Jx2Items.Get(t); if (x != null) tpls.Add(x); }
                    int idx = i, n = tpls.Count;
                    e = new Ent { Key = "w" + i, Name = w.Name, Dev = w.Jx, Tpls = tpls, Icon = TuAoArt.Ware(w.Jx), Q = 3, Sub = n > 0 ? Fmt.Num(n) + " món" : null, Card = () => WareCard(g, idx, n) };
                }
                e.Dev = w.Jx; QrRoute(g, e, i);
                GroupOf(gs, by, QrKind(k)).Items.Add(e);
            }
            return gs;
        }

        /// <summary>
        /// Thẻ xem trước của hộp ngoại trang, túi trang sức (hàng i, n món mở ra): tranh lớn gốc JX2 của món (cột "Hiện hình lớn" của
        /// other.txt, TuAoArt.Ware), loại, mốc Mị lực, giá điểm, số món, lời dẫn theo client, lý do chưa đổi được
        /// </summary>
        VisualElement WareCard(Game g, int i, int n)
        {
            var w = TiemQuyenRu.WARES[i]; string k = TiemQuyenRu.Kind(w.Jx);
            var card = GearUi.PicCard(TuAoArt.Ware(w.Jx), 3, "Xem trước", w.Name, Items.Q_NAME[3], 300, out var box);
            box.Add(GearUi.Line("Loại", QrKind(k)));
            if (w.Limit > 0) box.Add(GearUi.Line("Mị lực cần", "từ " + Fmt.Num(w.Limit)));
            box.Add(GearUi.Line("Giá", Fmt.Num(w.Cost) + " điểm quyến rũ"));
            box.Add(GearUi.Line("Mở ra", Fmt.Num(n) + " món"));
            string lore = k == TiemQuyenRu.K_BAG ? $"Mở nhận 1 bộ trang sức đeo hông {w.Name} tương ứng." : "Mở ngay khi đổi, nhận cả bộ ngoại trang đúng dáng.";
            var l = Lbl(lore, 12, Theme.LORE); l.style.whiteSpace = WhiteSpace.Normal; l.style.marginTop = 6; box.Add(l);
            string why = g.TqrWhy(i);
            if (why != null) { var wl = Lbl(why, 12, GearUi.RED); wl.style.whiteSpace = WhiteSpace.Normal; wl.style.marginTop = 4; box.Add(wl); }
            return card;
        }
    }
}
