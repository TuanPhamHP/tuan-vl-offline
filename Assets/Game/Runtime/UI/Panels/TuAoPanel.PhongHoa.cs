using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Thẻ Phong Hoa của Tủ áo (docs/thiet-ke/thoi-trang.md mục 15.8, chủ dự án chốt 27/12/2026): hàng trả Phiếu Đổi Ngoại Trang kèm điểm
    /// Phong Hoa của Tiệm Phong Hoa 3071 và Tiệm Trang Sức Phong Hoa 3128 (Data/PhongHoa.WARES). Dòng đầu là điểm Phong Hoa và số phiếu; hàng
    /// chia bốn phần Ngoại trang, Túi ngoại trang, Thú cưỡi, Trang sức đeo hông, ngoại trang và trang sức chia tiếp theo bộ (nhóm của tủ áo,
    /// ngăn trang sức). Mỗi hàng có ô icon gốc JX2, giá phiếu và điểm, nút Đổi (lý do đỏ khi chưa đổi được). Chạm hàng thì xem thử như thẻ
    /// Quyến rũ (mục 15.7): ngoại trang, trang sức mặc thử, túi mặc cả bộ mở ra, Xe Tuần Lộc cưỡi thử. Hàng đang chọn dùng chung qrSel
    /// (đổi thẻ là ClearSel)
    /// </summary>
    public sealed partial class TuAoPanel
    {
        /// <summary>Bốn phần của thẻ theo thứ tự bày; túi máy chủ không mở được nằm chung phần túi</summary>
        static readonly string[][] PH_SECS =
        {
            new[] { PhongHoa.K_TT }, new[] { PhongHoa.K_BOX, PhongHoa.K_LOCK }, new[] { PhongHoa.K_MOUNT }, new[] { PhongHoa.K_ORN },
        };

        void PhTab(Game g, VisualElement list)
        {
            var c = g.C;
            var hd = Lbl($"Điểm Phong Hoa {Fmt.Num(System.Math.Floor(g.TsPoints))} · Phiếu Đổi Ngoại Trang {Fmt.Num(g.PhPhieu)}", 14, "#ffe6a8", true); hd.style.marginBottom = 2; list.Add(hd);
            list.Add(GearUi.Dim("Mỗi lần đổi nộp cả phiếu lẫn điểm Phong Hoa, món nhận vĩnh viễn và đã khóa; thu vào tủ áo thì cộng Mị lực. Chạm một hàng để xem thử.", 12));
            foreach (var sec in PH_SECS)
            {
                bool head = false; string grp = null;
                for (int i = 0; i < PhongHoa.WARES.Length; i++)
                {
                    var w = PhongHoa.WARES[i]; if (!PhongHoa.Fits(w, c)) continue;
                    string k = PhongHoa.Kind(w.Jx); if (System.Array.IndexOf(sec, k) < 0) continue;
                    if (!head) { head = true; var sl = Lbl(PhKind(k), 14, "#f0e6d2", true); sl.style.marginTop = 8; list.Add(sl); }
                    string gname = PhGroup(w.Jx, k);
                    if (gname != null && gname != grp) { grp = gname; var gl = Lbl(grp, 13, Theme.Cur.Ac, true); gl.style.marginTop = 4; list.Add(gl); }
                    list.Add(PhRow(g, i, k));
                }
            }
        }

        VisualElement PhRow(Game g, int i, string k)
        {
            var w = PhongHoa.WARES[i]; bool on = qrSel == i;
            var r = Row(); r.style.alignItems = Align.Center; r.style.marginBottom = 3; r.style.paddingLeft = r.style.paddingRight = 4; SelBg(r, on);
            r.Add(PhPic(w.Jx, k, on));
            var info = new VisualElement(); info.style.flexGrow = 1; info.style.flexShrink = 1; info.style.minWidth = 0;
            string why = g.PhWhy(i);
            info.Add(Lbl(g.PhName(i), 14, why == null ? "#f0e6d2" : "#b8a88a", true));
            info.Add(Lbl(PhSub(k, w.Jx) + PhPrice(w.Phieu, w.Diem), 12, GearUi.DIM));
            if (why != null) { var wl = Lbl(why, 12, GearUi.RED); wl.style.whiteSpace = WhiteSpace.Normal; info.Add(wl); }
            r.Add(info);
            int idx = i;
            var b = Btn("Đổi", Act(() => { string ww = g.PhWhy(idx); string nm = g.PhName(idx); if (ww != null || !g.PhBuy(idx)) Fail(ww ?? "Chưa đổi được."); else Note = $"Đã đổi {nm}."; }),
                why == null ? "#2d3a22" : "#3a2222", 12);
            b.style.flexShrink = 0; r.Add(b);
            r.RegisterCallback<ClickEvent>(e => { if (e.target is Button) return; if (qrSel == idx) ClearSel(); else PhPick(g, idx); Host.Refresh(); });
            r.pickingMode = PickingMode.Position;
            return r;
        }

        static string PhKind(string k) => k == PhongHoa.K_TT ? "Ngoại trang" : k == PhongHoa.K_MOUNT ? "Thú cưỡi" : k == PhongHoa.K_ORN ? "Trang sức đeo hông" : "Túi ngoại trang";

        /// <summary>Tên bộ của hàng: nhóm của tủ áo (ngoại trang), ngăn trang sức (trang sức); túi, thú cưỡi không chia bộ</summary>
        static string PhGroup(string jx, string k)
        {
            string t = PhongHoa.TOf(jx); if (t == null) return null;
            return k == PhongHoa.K_TT ? ThoiTrang.CoatOfT(t)?.Group : TrangSuc.OrnOfT(t)?.Group;
        }

        /// <summary>Dòng phụ của hàng: phần (nón, áo, quần, đầu vai, lưng, chân) và mị lực khi thu vào tủ; túi ghi số món mở ra</summary>
        static string PhSub(string k, string jx)
        {
            string t = PhongHoa.TOf(jx);
            if (k == PhongHoa.K_TT) { var x = ThoiTrang.CoatOfT(t); return ThoiTrang.PartName(Jx2Items.Get(t)?.Slot) + (x != null && x.Charm > 0 ? $" · mị lực {Fmt.Num(x.Charm)}" : "") + " · "; }
            if (k == PhongHoa.K_ORN) { var x = TrangSuc.OrnOfT(t); return ThoiTrang.PartName(Jx2Items.Get(t)?.Slot) + (x != null && x.Charm > 0 ? $" · mị lực {Fmt.Num(x.Charm)}" : "") + " · "; }
            return "";
        }

        static string PhPrice(double phieu, double diem) => $"{Fmt.Num(phieu)} phiếu" + (diem > 0 ? $", {Fmt.Num(diem)} điểm Phong Hoa" : "");

        /// <summary>Ô icon của hàng: thú cưỡi theo icon ngựa, ngoại trang và trang sức theo icon món, túi theo tranh lớn của other.txt</summary>
        static VisualElement PhPic(string jx, string kind, bool on)
        {
            if (kind == PhongHoa.K_MOUNT) { var md = Mounts.Get(PhongHoa.MountOf(jx)); return Pic(md != null ? MountUi.Icon(md) : null, MountUi.Q(md), on, 40, md?.Name); }
            if (kind == PhongHoa.K_TT || kind == PhongHoa.K_ORN) return Pic(ItemArt.Of(new Item { T = PhongHoa.TOf(jx) }, true), 3, on, 40);
            return Pic(TuAoArt.Ware(jx), 3, on, 40);
        }

        /// <summary>Chọn hàng thứ i để xem thử: ngoại trang, trang sức theo mã món, thú cưỡi theo id, túi theo các món mở ra đúng dáng</summary>
        void PhPick(Game g, int i)
        {
            ClearSel(); qrSel = i;
            var w = PhongHoa.WARES[i]; string k = PhongHoa.Kind(w.Jx);
            if (k == PhongHoa.K_TT || k == PhongHoa.K_ORN) sel = PhongHoa.TOf(w.Jx);
            else if (k == PhongHoa.K_MOUNT) selMount = PhongHoa.MountOf(w.Jx);
            else if (k == PhongHoa.K_BOX) { selSet = PhongHoa.Contents(w.Jx, ThoiTrang.BodyOf(g.C)); selSetName = w.Name; }
        }

        /// <summary>
        /// Thẻ xem trước của túi ngoại trang (hàng i, n món mở ra) khi chưa chạm món nào của bộ, hay của túi máy chủ không mở được: tranh lớn gốc
        /// JX2, loại, giá phiếu và điểm, số món, lời dẫn của other.txt, lý do chưa đổi được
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
            if (n > 0) { var hint = Lbl("Chạm một món dưới chân dung để xem thẻ món.", 11, Theme.TX4); hint.style.whiteSpace = WhiteSpace.Normal; hint.style.marginTop = 6; box.Add(hint); }
            return card;
        }
    }
}
