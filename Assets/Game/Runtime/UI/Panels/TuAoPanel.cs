using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Tủ áo Thiên Biến Tiếu (docs/thiet-ke/thoi-trang.md mục 6, 11; giao diện Collection của client JX2): bốn thẻ Bán (mua bằng Điểm Tiếu Y ba
    /// hạn), Đã có (món đã lưu, lấy ra hạn 30 ngày), Thu thập (thu ngoại trang vĩnh viễn trong túi vào tủ), Thú cưỡi (ngựa đang có, mị lực).
    /// Trên cùng là Điểm Tiếu Y và Mị lực. Chọn một món thì thẻ đồ xem trước ở bên phải. Mở từ món tủ áo trong Túi đồ
    /// </summary>
    public sealed class TuAoPanel : GearPanelBase
    {
        public override string Id => ThoiTrang.PANEL;
        public override string Title => "Tủ áo Thiên Biến Tiếu";
        public override bool InMenu => false;
        public override float Width => 940;

        public const int T_BAN = 0, T_CO = 1, T_THU = 2, T_NGUA = 3;
        static readonly string[] TABS = { "Bán", "Đã có", "Thu thập", "Thú cưỡi" };
        static readonly string[] PARTS = { "Tất cả", "Nón", "Áo", "Quần" };
        int tab, part; string sel; Item preview; string previewT;
        /// <summary>Thẻ mở sẵn ở lần mở bảng kế (bảng Nhân vật, DevShot)</summary>
        public static int Want = -1;

        public override void OnOpen(Game g) { base.OnOpen(g); if (Want >= 0) { tab = Want; Want = -1; } sel = null; preview = null; previewT = null; }

        public override void Render(Game g)
        {
            var c = g.C; int body = ThoiTrang.BodyOf(c); bool nu = body == 3;
            double charm = g.TtCharm; int lv = ThoiTrang.CharmLevel(charm);
            var hd = Row(true); hd.style.marginBottom = 6;
            hd.Add(Lbl($"Điểm Tiếu Y {Fmt.Num(g.TtPoints)}", 15, "#ffe6a8", true));
            var ch = Lbl($"   Mị lực {Fmt.Num(charm)} · {ThoiTrang.CharmName(lv, nu)}" + (lv + 1 < ThoiTrang.CHARM_LV.Length ? $" (cấp sau {Fmt.Num(ThoiTrang.CHARM_LV[lv + 1].Pts)})" : ""), 13, "#f2c0e0");
            hd.Add(ch);
            Body.Add(hd);
            var tabs = Row(); tabs.style.marginBottom = 4;
            for (int i = 0; i < TABS.Length; i++) { int k = i; tabs.Add(GearUi.Tab(TABS[i], tab == i, () => { tab = k; sel = null; Msg = null; Note = null; Host.Refresh(); })); }
            Body.Add(tabs);
            if (tab != T_NGUA)
            {
                var pr = Row(); pr.style.marginBottom = 4;
                for (int i = 0; i < PARTS.Length; i++) { int k = i; pr.Add(GearUi.Tab(PARTS[i], part == i, () => { part = k; Host.Refresh(); })); }
                Body.Add(pr);
            }
            if (!Jx2Items.Loaded) { Body.Add(GearUi.Dim("Chưa tải được bảng đồ JX2, tủ áo tạm đóng.", 13)); AddMsg(); return; }

            var cols = Row(); cols.style.alignItems = Align.FlexStart;
            var list = GearUi.ScrollMax(440); list.style.flexGrow = 1; list.style.flexShrink = 1; list.style.minWidth = 0; list.style.marginRight = 10;
            int n = 0;
            if (tab == T_BAN || tab == T_CO)
            {
                string grp = null;
                foreach (var x in ThoiTrang.COATS)
                {
                    if (x.Body != body || !PartOk(x.T)) continue;
                    bool owned = g.TtOwned(x.Idx);
                    if (tab == T_BAN ? !x.ForSale : !owned) continue;
                    if (x.Group != grp) { grp = x.Group; var gl = Lbl(grp, 13, Theme.Cur.Ac, true); gl.style.marginTop = 6; list.Add(gl); }
                    list.Add(CoatRow(g, x, owned)); n++;
                }
                if (n == 0) list.Add(GearUi.Dim(tab == T_BAN ? "Không có món bán ở phần này." : "Tủ chưa lưu món nào. Mua Vĩnh cửu ở thẻ Bán, dùng gói VIP ở Ngự Các hay thu ngoại trang vĩnh viễn ở thẻ Thu thập.", 13));
            }
            else if (tab == T_THU)
            {
                foreach (var it in c.Bag)
                {
                    if (!ThoiTrang.Is(it) || !PartOk(it.T)) continue;
                    list.Add(BagRow(g, it)); n++;
                }
                if (n == 0) list.Add(GearUi.Dim("Hành trang không có ngoại trang. Chỉ món vĩnh viễn (quà bái sư, tiệm phái) thu vào tủ được.", 13));
            }
            else
            {
                if (c.Mounts != null)
                    foreach (var id in c.Mounts)
                    {
                        var md = Mounts.Get(id); if (md == null) continue;
                        var r = Row(); r.style.marginBottom = 3;
                        r.Add(Lbl(md.Name, 14, "#f0e6d2", true));
                        var cm = Lbl($"  mị lực {Fmt.Num(ThoiTrang.MountCharm(id))}", 12, GearUi.DIM); r.Add(cm);
                        list.Add(r); n++;
                    }
                if (n == 0) list.Add(GearUi.Dim("Chưa có thú cưỡi.", 13));
                list.Add(GearUi.Dim("Thú cưỡi đang có tự tính vào mị lực; cưỡi, cất ngựa ở ô thú cưỡi của bảng Nhân vật.", 12));
            }
            cols.Add(list);
            var st = sel != null ? Jx2Items.Get(sel) : null;
            if (st != null)
            {
                if (previewT != sel) { preview = ThoiTrang.Preview(st); previewT = sel; }
                var cur = c.Equip[st.Slot];
                cols.Add(GearUi.Card(g, preview, "Xem trước", false, cur != null, cur, null, 300));
            }
            Body.Add(cols);
            AddMsg();
        }

        bool PartOk(string t)
        {
            if (part == 0) return true;
            var s = Jx2Items.Get(t)?.Slot;
            return s == ThoiTrang.SLOTS[part - 1];
        }

        VisualElement Icon(string t)
        {
            var tex = ItemArt.Of(new Item { T = t }, true);
            var ic = new VisualElement(); ic.style.width = ic.style.height = 36; ic.style.flexShrink = 0; ic.style.marginRight = 8;
            if (tex != null) ic.style.backgroundImage = tex;
            return ic;
        }

        VisualElement CoatRow(Game g, CoatDef x, bool owned)
        {
            var t = Jx2Items.Get(x.T); var r = Row(); r.style.alignItems = Align.Center; r.style.marginBottom = 3; r.style.paddingLeft = r.style.paddingRight = 4;
            if (sel == x.T) r.style.backgroundColor = new Color(1, 0.85f, 0.45f, 0.10f);
            r.Add(Icon(x.T));
            var info = new VisualElement(); info.style.flexGrow = 1; info.style.flexShrink = 1; info.style.minWidth = 0;
            info.Add(Lbl(t?.Name ?? x.T, 14, owned ? Theme.SETC : "#f0e6d2", true));
            string why = Chars.EquipWhy(g.C, new Item { T = x.T });
            info.Add(Lbl(ThoiTrang.PartName(t?.Slot) + (x.Charm > 0 ? $" · mị lực {Fmt.Num(x.Charm)}" : "") + (owned ? " · đã lưu" : "") + (why != null ? " · " + why : ""), 12, why != null ? GearUi.RED : GearUi.DIM));
            r.Add(info);
            int idx = x.Idx;
            if (tab == T_BAN)
                for (int m = 0; m < 3; m++)
                {
                    if (!(x.Sell[m] > 0) || (m == 2 && owned)) continue;
                    int mode = m;
                    var b = Btn($"{ThoiTrang.SELL_NAME[m]} {Fmt.Num(x.Sell[m])}", Act(() =>
                    {
                        string w = g.TtBuyWhy(idx, mode); var it = w == null ? g.TtBuy(idx, mode) : null;
                        if (it == null) Fail(w ?? "Chưa mua được."); else Note = $"Đã mua {Items.ItemName(it)}, cất vào túi đồ" + (mode == 2 ? ", món đã lưu vào tủ." : ".");
                    }), g.TtPoints >= x.Sell[m] ? "#2d3a22" : "#3a2222", 12);
                    b.style.flexShrink = 0; r.Add(b);
                }
            else
            {
                var b = Btn($"Lấy ra {Fmt.Money(g.TtPopCost(idx))}", Act(() =>
                {
                    string w = g.TtPopWhy(idx); var it = w == null ? g.TtPop(idx) : null;
                    if (it == null) Fail(w ?? "Chưa lấy ra được."); else Note = $"Đã lấy {Items.ItemName(it)} ra túi đồ (hạn {Fmt.Num(ThoiTrang.POP_DAYS)} ngày).";
                }), "#2d3a22", 12);
                b.style.flexShrink = 0; r.Add(b);
            }
            string tid = x.T;
            r.RegisterCallback<ClickEvent>(e => { if (e.target is Button) return; sel = sel == tid ? null : tid; Host.Refresh(); });
            r.pickingMode = PickingMode.Position;
            return r;
        }

        VisualElement BagRow(Game g, Item it)
        {
            var r = Row(); r.style.alignItems = Align.Center; r.style.marginBottom = 3; r.style.paddingLeft = r.style.paddingRight = 4;
            if (sel == it.T) r.style.backgroundColor = new Color(1, 0.85f, 0.45f, 0.10f);
            r.Add(Icon(it.T));
            var info = new VisualElement(); info.style.flexGrow = 1; info.style.flexShrink = 1; info.style.minWidth = 0;
            info.Add(Lbl(Items.ItemName(it), 14, "#f0e6d2", true));
            string why = g.TtStoreWhy(it);
            info.Add(Lbl(ThoiTrang.PartName(it.Slot) + " · " + ThoiTrang.ExpText(it, g.C.Epoch) + (why != null ? " · " + why : ""), 12, why != null ? GearUi.RED : GearUi.DIM));
            r.Add(info);
            var x = it;
            if (why == null)
            {
                var b = Btn("Thu vào", Act(() => { if (g.TtStore(x)) Note = $"Đã thu {Items.ItemName(x)} vào tủ."; else Fail(g.TtStoreWhy(x) ?? "Chưa thu được."); }), "#2d3a22", 12);
                b.style.flexShrink = 0; r.Add(b);
            }
            string tid = it.T;
            r.RegisterCallback<ClickEvent>(e => { if (e.target is Button) return; sel = sel == tid ? null : tid; Host.Refresh(); });
            r.pickingMode = PickingMode.Position;
            return r;
        }
    }
}
