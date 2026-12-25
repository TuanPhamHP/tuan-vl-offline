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

        public const int T_BAN = 0, T_CO = 1, T_THU = 2, T_NGUA = 3, T_UL = 4;
        static readonly string[] TABS = { "Bán", "Đã có", "Thu thập", "Thú cưỡi", "Uẩn Linh" };
        /// <summary>Phối phương đã lưu chọn đính kèm khi lấy ra, theo ô ngoại trang (thẻ Đã có); 0 là không đính kèm</summary>
        readonly Dictionary<string, int> ulPick = new Dictionary<string, int>();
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
            var ch = Lbl($"Mị lực {Fmt.Num(charm)} · {ThoiTrang.CharmName(lv, nu)}" + (lv + 1 < ThoiTrang.CHARM_LV.Length ? $" (cấp sau {Fmt.Num(ThoiTrang.CHARM_LV[lv + 1].Pts)})" : ""), 13, "#f2c0e0");
            ch.style.marginLeft = 14; hd.Add(ch);
            Body.Add(hd);
            var tabs = Row(); tabs.style.marginBottom = 4;
            for (int i = 0; i < TABS.Length; i++) { int k = i; tabs.Add(GearUi.Tab(TABS[i], tab == i, () => { tab = k; sel = null; Msg = null; Note = null; Host.Refresh(); })); }
            Body.Add(tabs);
            if (tab != T_NGUA && tab != T_UL)
            {
                var pr = Row(); pr.style.marginBottom = 4;
                for (int i = 0; i < PARTS.Length; i++) { int k = i; pr.Add(GearUi.Tab(PARTS[i], part == i, () => { part = k; Host.Refresh(); })); }
                Body.Add(pr);
            }
            if (!Jx2Items.Loaded) { Body.Add(GearUi.Dim("Chưa tải được bảng đồ JX2, tủ áo tạm đóng.", 13)); AddMsg(); return; }

            var cols = Row(); cols.style.alignItems = Align.FlexStart;
            var list = GearUi.ScrollMax(440); list.style.flexGrow = 1; list.style.flexShrink = 1; list.style.minWidth = 0; list.style.marginRight = 10;
            int n = 0;
            if (tab == T_CO) UlChips(g, list);
            if (tab == T_UL) UlTab(g, list);
            else if (tab == T_BAN || tab == T_CO)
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
            else if (tab == T_NGUA)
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
                int ul = t != null && ulPick.TryGetValue(t.Slot, out var pk) ? pk : 0;
                var b = Btn(ul != 0 ? "Lấy ra, thêu" : $"Lấy ra {Fmt.Money(g.TtPopCost(idx))}", Act(() =>
                {
                    string w = g.TtPopWhy(idx) ?? (ul != 0 ? g.TtPopUlWhy(idx, ul) : null); var it = w == null ? g.TtPop(idx, ul) : null;
                    if (it == null) Fail(w ?? "Chưa lấy ra được."); else Note = $"Đã lấy {Items.ItemName(it)} ra túi đồ (hạn {Fmt.Num(ThoiTrang.POP_DAYS)} ngày).";
                }), "#2d3a22", 12);
                b.style.flexShrink = 0; r.Add(b);
            }
            string tid = x.T;
            r.RegisterCallback<ClickEvent>(e => { if (e.target is Button) return; sel = sel == tid ? null : tid; Host.Refresh(); });
            r.pickingMode = PickingMode.Position;
            return r;
        }

        /// <summary>Thẻ Đã có: hàng chọn phối phương uẩn linh đã lưu cho từng phần, áp khi bấm Lấy ra</summary>
        void UlChips(Game g, VisualElement list)
        {
            foreach (var s in ThoiTrang.SLOTS)
            {
                var r = Row(); r.style.flexWrap = Wrap.Wrap; r.style.marginBottom = 2;
                var hl = Lbl($"Thêu khi lấy {ThoiTrang.PartName(s).ToLowerInvariant()}:", 12, GearUi.DIM); hl.style.marginRight = 4; r.Add(hl);
                int cur = ulPick.TryGetValue(s, out var v) ? v : 0; string slot = s;
                r.Add(GearUi.Tab("Không", cur == 0, () => { ulPick[slot] = 0; Host.Refresh(); }));
                foreach (var u in ThoiTrang.ULS)
                {
                    if (u.Slot != s || !g.TtUlLearned(u.Idx)) continue; int id = u.Idx;
                    r.Add(GearUi.Tab($"{ThoiTrang.UlShort(u)} {Fmt.Num(u.Lvl)}", cur == id, () => { ulPick[slot] = id; Host.Refresh(); }));
                }
                list.Add(r);
            }
        }

        /// <summary>Thẻ Uẩn Linh: tiệm cấp 1 (Cổ Linh Thạch), ngăn uẩn linh đang giữ (thêu lên ngoại trang đang mặc, lưu phối phương), phối phương đã lưu</summary>
        void UlTab(Game g, VisualElement list)
        {
            var c = g.C;
            list.Add(Lbl($"Tiệm uẩn linh cấp 1 · Cổ Linh Thạch {Fmt.Num(g.CoLinhHave())}", 13, Theme.Cur.Ac, true));
            foreach (var t in ThoiTrang.UL_SHOP1)
            {
                var u = ThoiTrang.UlOfT(t); if (u == null || !ThoiTrang.UlLive(u)) continue;
                var r = UlRow(u, "");
                string tt = t;
                var b = Btn($"Đổi {Fmt.Num(ThoiTrang.UL1_CL)} Cổ Linh Thạch", Act(() => { if (g.TtUlBuy(tt)) Note = $"Đã đổi {u.Name}, cất ở ngăn Uẩn Linh."; else Fail(g.TtUlBuyWhy(tt) ?? "Chưa đổi được."); }), "#2d3a22", 12);
                b.style.flexShrink = 0; r.Add(b); list.Add(r);
            }
            var h2 = Lbl("Ngăn Uẩn Linh", 13, Theme.Cur.Ac, true); h2.style.marginTop = 8; list.Add(h2);
            int n = 0;
            foreach (var u in ThoiTrang.ULS)
            {
                double have = g.TtUlHave(u.Idx); if (have < 1) continue; n++;
                var r = UlRow(u, $" ×{Fmt.Num(have)}"); int id = u.Idx;
                var worn = c.Equip[u.Slot];
                if (worn != null)
                {
                    var b = Btn("Thêu lên " + ThoiTrang.PartName(u.Slot).ToLowerInvariant() + " đang mặc", Act(() => { var w = c.Equip[u.Slot]; if (g.TtUlAttach(w, id)) Note = $"Đã thêu lên {Items.ItemName(w)}."; else Fail(g.TtUlAttachWhy(w, id) ?? "Chưa thêu được."); }), "#2d3a22", 12);
                    b.style.flexShrink = 0; r.Add(b);
                }
                var lb = Btn("Lưu phối phương", Act(() => { if (g.TtUlLearn(id)) Note = "Đã lưu phối phương vào tủ."; else Fail(g.TtUlLearnWhy(id) ?? "Chưa lưu được."); }), "#3a3222", 12);
                lb.style.flexShrink = 0; r.Add(lb); list.Add(r);
            }
            if (n == 0) list.Add(GearUi.Dim("Ngăn trống. Đổi uẩn linh ở tiệm phía trên.", 12));
            var h3 = Lbl("Phối phương đã lưu", 13, Theme.Cur.Ac, true); h3.style.marginTop = 8; list.Add(h3);
            var names = new List<string>();
            foreach (var u in ThoiTrang.ULS) if (g.TtUlLearned(u.Idx)) names.Add($"{ThoiTrang.PartName(u.Slot)}: {ThoiTrang.UlShort(u)} {Fmt.Num(u.Lvl)}");
            var nl = Lbl(names.Count > 0 ? string.Join(" · ", names) : "Chưa có.", 12, GearUi.DIM); nl.style.whiteSpace = WhiteSpace.Normal; list.Add(nl);
        }

        VisualElement UlRow(UlDef u, string extra)
        {
            var r = Row(); r.style.alignItems = Align.Center; r.style.marginBottom = 3; r.style.paddingLeft = r.style.paddingRight = 4;
            var info = new VisualElement(); info.style.flexGrow = 1; info.style.flexShrink = 1; info.style.minWidth = 0;
            info.Add(Lbl($"{ThoiTrang.UlShort(u)} cấp {Fmt.Num(u.Lvl)} · {ThoiTrang.PartName(u.Slot)}{extra}", 14, "#f0e6d2", true));
            var eff = Jx2Attrs.Lines(ThoiTrang.UlEffect(u));
            var el = Lbl(eff.Count > 0 ? string.Join(", ", eff) : "chưa có tác dụng", 12, Theme.AFF); el.style.whiteSpace = WhiteSpace.Normal; info.Add(el);
            r.Add(info);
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
