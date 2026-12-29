using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Mục Phong Hoa của Tủ áo (docs/thiet-ke/thoi-trang.md mục 15.8, chủ dự án chốt 27/12/2026): hàng trả Phiếu Đổi Ngoại Trang kèm điểm
    /// Phong Hoa của Tiệm Phong Hoa 3071 và Tiệm Trang Sức Phong Hoa 3128 (Data/PhongHoa.WARES) trong danh sách thả xuống. Nhóm theo bộ của tủ
    /// áo, ngăn trang sức (ngoại trang, trang sức đeo hông), rồi "Túi ngoại trang", "Thú cưỡi". Dải dưới tính điểm Phong Hoa; số phiếu của hàng
    /// ghi ở chữ phụ, thiếu phiếu thì lý do đỏ. Món nhận vĩnh viễn nên ô Vĩnh cửu đánh dấu sẵn. Chạm hàng thì mặc thử như mục Quyến rũ
    /// </summary>
    public sealed partial class TuAoPanel
    {
        static string PhKind(string k) => k == PhongHoa.K_TT ? "Ngoại trang" : k == PhongHoa.K_MOUNT ? "Thú cưỡi" : k == PhongHoa.K_ORN ? "Trang sức đeo hông" : "Túi ngoại trang";

        /// <summary>Tên bộ của hàng: nhóm của tủ áo (ngoại trang), ngăn trang sức (trang sức); túi, thú cưỡi không chia bộ</summary>
        static string PhGroup(string jx, string k)
        {
            string t = PhongHoa.TOf(jx); if (t == null) return null;
            return k == PhongHoa.K_TT ? ThoiTrang.CoatOfT(t)?.Group : TrangSuc.OrnOfT(t)?.Group;
        }

        static string PhPrice(double phieu, double diem) => $"{Fmt.Num(phieu)} phiếu" + (diem > 0 ? $", {Fmt.Num(diem)} điểm Phong Hoa" : "");

        /// <summary>Gắn đường đổi hàng i của Tiệm Phong Hoa vào món e: điểm Phong Hoa ở dải dưới, phiếu ở chữ phụ, vĩnh viễn</summary>
        void PhRoute(Game g, Ent e, int i)
        {
            var w = PhongHoa.WARES[i]; int k = i;
            e.Cur = CUR_PH; e.Mode = 2; e.Cost = new[] { w.Diem };
            e.Why = _ => g.PhWhy(k); e.Buy = _ => { string nm = g.PhName(k); return g.PhBuy(k) ? nm : null; };
            e.Sub = Fmt.Num(w.Phieu) + " phiếu";
        }

        /// <summary>Tiệm Phong Hoa: ngoại trang, trang sức theo bộ; túi ngoại trang; thú cưỡi</summary>
        List<Grp> PhGroups(Game g)
        {
            var c = g.C; var gs = new List<Grp>(); var by = new Dictionary<string, Grp>(); int body = ThoiTrang.BodyOf(c);
            for (int i = 0; i < PhongHoa.WARES.Length; i++)
            {
                var w = PhongHoa.WARES[i]; if (!PhongHoa.Fits(w, c)) continue;
                string k = PhongHoa.Kind(w.Jx); Ent e;
                if (k == PhongHoa.K_MOUNT)
                {
                    var d = Mounts.Get(PhongHoa.MountOf(w.Jx)); if (d == null) continue;
                    e = MountEnt(g, "p" + i, d);
                }
                else if (k == PhongHoa.K_TT || k == PhongHoa.K_ORN)
                {
                    var t = Jx2Items.Get(PhongHoa.TOf(w.Jx)); if (t == null) continue;
                    e = TplEnt(g, "p" + i, t, null);
                }
                else
                {
                    var tpls = new List<ItemTpl>();
                    if (k == PhongHoa.K_BOX) foreach (var t in PhongHoa.Contents(w.Jx, body)) { var x = Jx2Items.Get(t); if (x != null) tpls.Add(x); }
                    int idx = i, n = tpls.Count;
                    e = new Ent { Key = "p" + i, Tpls = tpls, Icon = TuAoArt.Ware(w.Jx), Q = 3, Card = () => PhCard(g, idx, n) };
                }
                e.Name = g.PhName(i); e.Dev = w.Jx; PhRoute(g, e, i);
                string grp = k == PhongHoa.K_TT || k == PhongHoa.K_ORN ? PhGroup(w.Jx, k) ?? PhKind(k) : PhKind(k);
                GroupOf(gs, by, grp).Items.Add(e);
            }
            return gs;
        }

        /// <summary>
        /// Thẻ xem trước của túi ngoại trang (hàng i, n món mở ra), hay của túi máy chủ không mở được: tranh lớn gốc JX2, loại, giá phiếu và
        /// điểm, số món, lời dẫn của other.txt, lý do chưa đổi được
        /// </summary>
        VisualElement PhCard(Game g, int i, int n)
        {
            var w = PhongHoa.WARES[i];
            var card = GearUi.PicCard(TuAoArt.Ware(w.Jx), 3, "Xem trước", w.Name, Items.Q_NAME[3], 300, out var box);
            box.Add(GearUi.Line("Loại", "Túi ngoại trang"));
            box.Add(GearUi.Line("Giá", PhPrice(w.Phieu, w.Diem)));
            if (n > 0) box.Add(GearUi.Line("Mở ra", Fmt.Num(n) + " món"));
            string lore = PhongHoa.LoreOf(w.Jx);
            if (lore != null) { var l = Lbl(lore, 12, Theme.LORE); l.style.whiteSpace = WhiteSpace.Normal; l.style.marginTop = 6; box.Add(l); }
            if (n > 0) { var o = Lbl("Mở ngay khi đổi, nhận cả bộ ngoại trang đúng dáng.", 12, Theme.TX3); o.style.whiteSpace = WhiteSpace.Normal; o.style.marginTop = 4; box.Add(o); }
            string why = g.PhWhy(i);
            if (why != null) { var wl = Lbl(why, 12, GearUi.RED); wl.style.whiteSpace = WhiteSpace.Normal; wl.style.marginTop = 4; box.Add(wl); }
            return card;
        }
    }
}
