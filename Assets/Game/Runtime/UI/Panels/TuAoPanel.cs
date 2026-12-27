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
    /// Tủ áo Thiên Biến Tiếu (docs/thiet-ke/thoi-trang.md mục 6, 11; giao diện Collection của client JX2): các thẻ Bán (mua bằng Điểm Tiếu Y ba
    /// hạn), Đã có (món đã lưu, lấy ra hạn 30 ngày), Thu thập (thu ngoại trang vĩnh viễn trong túi vào tủ), Thú cưỡi (ngựa đang có, mị lực),
    /// Uẩn Linh, Quyến rũ, Trang sức, Cổ Linh, Phong Hoa (đổi Phiếu Đổi Ngoại Trang kèm điểm Phong Hoa, mục 15.8). Trên cùng là Điểm Tiếu Y
    /// và Mị lực. Mỗi hàng có ô icon gốc JX2; chọn một hàng thì bên phải là chân dung mặc thử (ngoại trang, trang sức, cả bộ của hộp, túi,
    /// cưỡi thử thú; mục 15.7) và thẻ xem trước. Mở từ món tủ áo trong Túi đồ
    /// </summary>
    public sealed partial class TuAoPanel : GearPanelBase
    {
        public override string Id => ThoiTrang.PANEL;
        public override string Title => "Tủ áo Thiên Biến Tiếu";
        public override bool InMenu => false;
        /// <summary>Danh sách, chân dung xem thử (220) và thẻ xem trước (300) cạnh nhau: danh sách còn khoảng 450 cho tên và hai nút giá</summary>
        public override float Width => 1000;

        public const int T_BAN = 0, T_CO = 1, T_THU = 2, T_NGUA = 3, T_UL = 4, T_QR = 5, T_TS = 6, T_CL = 7, T_PH = 8;
        static readonly string[] TABS = { "Bán", "Đã có", "Thu thập", "Thú cưỡi", "Uẩn Linh", "Quyến rũ", "Trang sức", "Cổ Linh", "Phong Hoa" };
        /// <summary>Phối phương đã lưu chọn đính kèm khi lấy ra, theo ô ngoại trang (thẻ Đã có); 0 là không đính kèm</summary>
        readonly Dictionary<string, int> ulPick = new Dictionary<string, int>();
        static readonly string[] PARTS = { "Tất cả", "Nón", "Áo", "Quần" };
        int tab, part; string sel; Item preview; string previewT;
        /// <summary>Chọn ở các thẻ không phải món ngoại trang: thú cưỡi (thẻ Thú cưỡi, hàng ngựa của Quyến rũ), bộ món của hộp, túi (Quyến rũ: tên,
        /// mẫu từng món, món đang xem thẻ), uẩn linh (idx), hàng Quyến rũ hay Phong Hoa đang chọn (qrSel, đổi thẻ là xóa)</summary>
        string selMount, selSetName, selPiece, selGoods; List<string> selSet; int selUl, qrSel = -1;
        void ClearSel() { sel = null; selMount = null; selSet = null; selSetName = null; selPiece = null; selGoods = null; selUl = 0; qrSel = -1; }
        /// <summary>Thẻ mở sẵn ở lần mở bảng kế (bảng Nhân vật, DevShot)</summary>
        public static int Want = -1;
        /// <summary>Mục của thẻ Uẩn Linh: ngăn (uẩn linh đang giữ, phối phương), bốn loại tiệm đổi của server, tiệm vật liệu</summary>
        public const int S_NGAN = 0, S_TB = 1, S_TH = 2, S_TINH = 3, S_DV = 4, S_VL = 5;
        static readonly string[] SECS = { "Ngăn", "Tụ Bảo", "Thiên Huyễn", "Tinh Hoa", "Danh vọng", "Vật liệu" };
        static readonly string[] SEC_KIND = { null, "tb", "th", "tinh", "dv", "vl" };
        /// <summary>Mục, cấp mở sẵn của thẻ Uẩn Linh ở lần mở bảng kế (nút Mở của vật liệu uẩn linh ở Túi đồ)</summary>
        public static int WantSec = -1, WantLv = -1;
        int sec, ulLv; int splitAsk;

        public override void OnOpen(Game g)
        {
            base.OnOpen(g); if (Want >= 0) { tab = Want; Want = -1; } ClearSel(); preview = null; previewT = null; splitAsk = 0;
            if (WantSec >= 0) { sec = WantSec; WantSec = -1; ulLv = WantLv; WantLv = -1; part = 0; }
        }
        /// <summary>Mục, cấp của thẻ Uẩn Linh ứng với vật liệu id (nút Mở ở Túi đồ): Cổ Linh Ngọc mở Tụ Bảo cấp 2, Thiên Huyễn Khắc Bản và Tinh
        /// Hoa mở tiệm cùng cấp, Khắc bản mở tiệm vật liệu</summary>
        public static (int Sec, int Lv) SecOf(string id)
        {
            if (id == ThoiTrang.CO_LINH_NGOC) return (S_TB, 2);
            if (id == ThoiTrang.TH_KB1) return (S_TH, 1); if (id == ThoiTrang.TH_KB2) return (S_TH, 2); if (id == ThoiTrang.TH_KB3) return (S_TH, 3);
            if (id == ThoiTrang.TINH_HOA4) return (S_TINH, 4); if (id == ThoiTrang.TINH_HOA5) return (S_TINH, 5); if (id == ThoiTrang.TINH_HOA6) return (S_TINH, 6);
            return (S_VL, 0);
        }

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
            for (int i = 0; i < TABS.Length; i++) { int k = i; tabs.Add(GearUi.Tab(TABS[i], tab == i, () => { tab = k; ClearSel(); Msg = null; Note = null; Host.Refresh(); })); }
            Body.Add(tabs);
            if (tab != T_NGUA && tab != T_QR && tab != T_TS && tab != T_CL && tab != T_PH)
            {
                var pr = Row(); pr.style.marginBottom = 4;
                for (int i = 0; i < PARTS.Length; i++) { int k = i; pr.Add(GearUi.Tab(PARTS[i], part == i, () => { part = k; Host.Refresh(); })); }
                Body.Add(pr);
            }
            if (!Jx2Items.Loaded) { Body.Add(GearUi.Dim("Chưa tải được bảng đồ JX2, tủ áo tạm đóng.", 13)); AddMsg(); return; }
            bool dev = DevSel != null;
            if (dev) { DevPick(g, DevSel); DevSel = null; }
            // Thẻ Uẩn Linh: dải vật liệu chiếm cả bề ngang bảng trên cột danh sách (11 ô một hàng), danh sách bên dưới đủ chỗ
            if (tab == T_UL) Body.Add(MatStrip(g));

            var cols = Row(); cols.style.alignItems = Align.FlexStart;
            var list = GearUi.ScrollMax(440); list.style.flexGrow = 1; list.style.flexShrink = 1; list.style.minWidth = 0; list.style.marginRight = 10;
            KeepScroll(list, dev);
            int n = 0;
            if (tab == T_CO) UlChips(g, list);
            if (tab == T_UL) UlTab(g, list);
            else if (tab == T_QR) QrTab(g, list);
            else if (tab == T_TS) TsTab(g, list);
            else if (tab == T_CL) ClTab(g, list);
            else if (tab == T_PH) PhTab(g, list);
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
            else if (tab == T_NGUA) NguaTab(g, list);
            cols.Add(list);
            Preview(g, cols);
            Body.Add(cols);
            AddMsg();
        }

        /// <summary>
        /// Cột bên phải theo hàng đang chọn: thú cưỡi (cưỡi thử trên chân dung, thẻ ngựa), bộ món của hộp, túi ở Quyến rũ (mặc cả bộ, danh sách
        /// món dưới chân dung, thẻ món đang xem), uẩn linh (ngoại trang phần đó mang uẩn linh này: chân dung, thẻ đồ có dòng uẩn linh), hay một
        /// món ngoại trang, trang sức (mặc thử, thẻ đồ). Không chọn gì thì tắt chân dung
        /// </summary>
        void Preview(Game g, VisualElement cols)
        {
            var c = g.C;
            if ((tab == T_NGUA || tab == T_QR || tab == T_PH) && selMount != null && Mounts.Get(selMount) is MountDef md)
            {
                cols.Add(TryOn(g, null, md.Id, md.Name));
                cols.Add(MountUi.Card(g, md, 300, null));
                return;
            }
            if ((tab == T_QR || tab == T_PH) && selSet != null)
            {
                var tpls = new List<ItemTpl>(); foreach (var t in selSet) { var x = Jx2Items.Get(t); if (x != null) tpls.Add(x); }
                if (tpls.Count > 0)
                {
                    // Chưa chạm món nào của bộ thì thẻ bên phải là chính hộp, túi (tranh gốc JX2), chạm một món thì thẻ món đó
                    var pick = selPiece != null ? Jx2Items.Get(selPiece) : null;
                    cols.Add(TryOn(g, tpls, null, selSetName, SetList(tpls, pick)));
                    if (pick != null) { var cur = c.Equip[pick.Slot]; cols.Add(GearUi.Card(g, ThoiTrang.Preview(pick), "Xem trước", false, cur != null, cur, null, 300)); }
                    else if (qrSel >= 0) cols.Add(tab == T_PH ? PhCard(g, qrSel, tpls.Count) : WareCard(g, qrSel, tpls.Count));
                    return;
                }
            }
            // Túi ngoại trang máy chủ không mở được ở thẻ Phong Hoa: không có bộ để thử, thẻ bên phải là chính túi
            if (tab == T_PH && qrSel >= 0 && sel == null && selMount == null && selSet == null) { NoTry(); cols.Add(PhCard(g, qrSel, 0)); return; }
            // Uẩn Linh: chân dung mặc ngoại trang phần đó mang uẩn linh, thẻ bên phải là chính uẩn linh (tranh gốc JX2, tác dụng)
            if (tab == T_UL && selUl > 0 && ThoiTrang.Ul(selUl) is UlDef u)
            {
                var ui = UlPreview(g, u);
                if (ui != null) cols.Add(TryOn(g, new[] { Jx2Items.Get(ui.T) }, null, Items.ItemName(ui) + " · " + ThoiTrang.UlShort(u) + " " + Fmt.Num(u.Lvl)));
                else NoTry();
                cols.Add(UlCard(g, u, ui));
                return;
            }
            // Vật liệu ở mục Vật liệu của thẻ Uẩn Linh: thẻ món hàng như Túi đồ
            if (tab == T_UL && selGoods != null && ItemLooks.Goods(selGoods) != null) { NoTry(); cols.Add(GearUi.GoodsCard(g, selGoods, 300)); return; }
            var st = sel != null ? Jx2Items.Get(sel) : null;
            if (st == null) { NoTry(); return; }
            if (previewT != sel) { preview = ThoiTrang.Preview(st); previewT = sel; }
            var now = c.Equip[st.Slot];
            cols.Add(TryOn(g, new[] { st }, null, st.Name));
            cols.Add(GearUi.Card(g, preview, "Xem trước", false, now != null, now, null, 300));
        }

        /// <summary>
        /// Ngoại trang phần của uẩn linh u mang uẩn linh đó, để xem thử (không đổi đồ): món đang mặc ở phần đó (giữ dòng chuyển sinh gắn sẵn),
        /// chưa mặc thì món đầu đã lưu trong tủ, rồi món đầu đang bán đúng dáng; không có món nào thì null
        /// </summary>
        static Item UlPreview(Game g, UlDef u)
        {
            var c = g.C; int body = ThoiTrang.BodyOf(c); var w = c.Equip[u.Slot];
            ItemTpl st = w != null ? Jx2Items.Get(w.T) : null;
            if (st == null) foreach (var x in ThoiTrang.COATS) if (x.Body == body && g.TtOwned(x.Idx) && Jx2Items.Get(x.T)?.Slot == u.Slot) { st = Jx2Items.Get(x.T); break; }
            if (st == null) foreach (var x in ThoiTrang.COATS) if (x.Body == body && x.ForSale && Jx2Items.Get(x.T)?.Slot == u.Slot) { st = Jx2Items.Get(x.T); break; }
            if (st == null) return null;
            var it = ThoiTrang.Preview(st, w?.Exp);
            var a = w != null ? ChuyenSinhTrang.Base(w) : new List<Affix>(); a.AddRange(ThoiTrang.UlEffect(u)); it.Affix = a; it.Ul = u.Idx;
            return it;
        }

        /// <summary>DevShot chọn sẵn: mã thú cưỡi ở thẻ Thú cưỡi, mã hàng JX2 ở Quyến rũ, Phong Hoa, mã uẩn linh ở Uẩn Linh, mã món ở thẻ khác</summary>
        void DevPick(Game g, string id)
        {
            ClearSel();
            if (tab == T_NGUA) { selMount = id; return; }
            if (tab == T_UL) { selUl = ThoiTrang.UlOfT(id)?.Idx ?? 0; return; }
            if (tab == T_QR) { for (int i = 0; i < TiemQuyenRu.WARES.Length; i++) if (TiemQuyenRu.WARES[i].Jx == id && TiemQuyenRu.Fits(TiemQuyenRu.WARES[i], g.C)) { QrPick(g, i); return; } return; }
            if (tab == T_PH) { for (int i = 0; i < PhongHoa.WARES.Length; i++) if (PhongHoa.WARES[i].Jx == id && PhongHoa.Fits(PhongHoa.WARES[i], g.C)) { PhPick(g, i); return; } return; }
            sel = id;
        }

        /// <summary>Ô icon trong hàng: tranh trong viền màu phẩm chất q, nền sáng hơn khi đang chọn; không có tranh thì chữ tên rút gọn</summary>
        static VisualElement Pic(Texture2D tex, double q, bool on, float size = 40, string alt = null)
        {
            var b = GearUi.El(); b.style.width = b.style.height = size; b.style.flexShrink = 0; b.style.marginRight = 8; Radius(b, 3);
            b.style.backgroundColor = Theme.Mix(on ? Theme.BG3 : Theme.BG2, Theme.QHex(q), on ? 0.22f : 0.12f);
            GearUi.Bd(b, on ? Theme.Col(Theme.Cur.Ac) : Theme.QCol(q, 0.75f), on ? 2 : 1);
            if (tex != null)
            {
                var im = new Image { image = tex, scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore };
                im.style.position = Position.Absolute; im.style.left = im.style.top = im.style.right = im.style.bottom = 2; b.Add(im);
            }
            else if (alt != null) { var l = Lbl(alt, 9, Theme.QHex(q), true); l.style.unityTextAlign = TextAnchor.MiddleCenter; l.style.whiteSpace = WhiteSpace.Normal; Abs(l, 2, 2, 2, 2); b.Add(l); }
            return b;
        }

        /// <summary>Nền hàng đang chọn (vàng nhạt) như các hàng ngoại trang; ghi lại hàng đó để cuộn tới khi DevShot chọn sẵn</summary>
        void SelBg(VisualElement r, bool on) { if (on) { r.style.backgroundColor = new Color(1, 0.85f, 0.45f, 0.10f); selRow = r; } }
        VisualElement selRow;
        /// <summary>Vị trí cuộn của danh sách theo thẻ, mục: chạm một hàng thì bảng dựng lại mà danh sách không nhảy về đầu</summary>
        float listY; string listKey;

        /// <summary>
        /// Giữ vị trí cuộn của danh sách qua lần dựng lại (đổi thẻ, mục, bộ lọc phần thì về đầu); toTop là lần DevShot vừa chọn sẵn thì cuộn
        /// tới hàng đang chọn
        /// </summary>
        void KeepScroll(ScrollView list, bool toSel)
        {
            string key = tab + "|" + part + "|" + sec + "|" + ulLv;
            if (key != listKey) { listKey = key; listY = 0; }
            selRow = null; float y0 = listY; bool done = false;
            list.verticalScroller.valueChanged += v => listY = v;
            list.RegisterCallback<GeometryChangedEvent>(_ =>
            {
                if (done) return; done = true;
                if (toSel && selRow != null && list.contentContainer.Contains(selRow)) list.ScrollTo(selRow); else if (y0 > 0) list.scrollOffset = new Vector2(0, y0);
            });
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
            SelBg(r, sel == x.T);
            // Ba nút giá chiếm chỗ khi cột chân dung, thẻ xem trước đang mở: tên giữ tối thiểu 90 điểm ảnh (từng bị ép thành chữ dọc), nút thừa xuống dòng
            r.style.flexWrap = Wrap.Wrap;
            r.Add(Icon(x.T));
            var info = new VisualElement(); info.style.flexGrow = 1; info.style.flexShrink = 1; info.style.minWidth = 90;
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

        /// <summary>
        /// Thẻ Uẩn Linh (tài liệu mục 8, 11): dải vật liệu đang có; sáu mục Ngăn (uẩn linh đang giữ: khảm lên ngoại trang đang mặc, lưu phối phương,
        /// phân giải cấp 4–6 ra Tinh Hoa; phối phương đã lưu), Tụ Bảo (cấp 1–3), Thiên Huyễn (cấp 1–3), Tinh Hoa (cấp 4–6), Danh vọng (cấp 7,
        /// Tinh Hoa; khóa), Vật liệu (Khắc bản, Thiên Huyễn Khắc Bản). Bộ lọc phần ở trên dùng chung với thẻ khác
        /// </summary>
        void UlTab(Game g, VisualElement list)
        {
            var sr = Row(); sr.style.flexWrap = Wrap.Wrap; sr.style.marginBottom = 4;
            for (int i = 0; i < SECS.Length; i++) { int k = i; sr.Add(GearUi.Tab(SECS[i], sec == i, () => { sec = k; ulLv = -1; splitAsk = 0; Msg = null; Note = null; Host.Refresh(); })); }
            list.Add(sr);
            if (sec == S_NGAN) { UlBag(g, list); return; }
            string kind = SEC_KIND[sec];
            // Cấp của mục (Tụ Bảo, Thiên Huyễn 1–3; Tinh Hoa 4–6): chọn một cấp, mặc định cấp đầu
            var lvs = new List<int>();
            if (sec == S_TB || sec == S_TH || sec == S_TINH)
                foreach (var s in ThoiTrang.UL_SHOPS) if (s.Kind == kind) { int lv = ThoiTrang.UlShopLvl(s); if (lv > 0 && !lvs.Contains(lv)) lvs.Add(lv); }
            if (lvs.Count > 0)
            {
                if (!lvs.Contains(ulLv)) ulLv = lvs[0];
                var lr = Row(); lr.style.marginBottom = 4;
                foreach (var lv in lvs) { int k = lv; lr.Add(GearUi.Tab("Cấp " + Fmt.Num(lv), ulLv == lv, () => { ulLv = k; Host.Refresh(); })); }
                list.Add(lr);
            }
            int n = 0;
            foreach (var s in ThoiTrang.UL_SHOPS)
            {
                if (s.Kind != kind || (lvs.Count > 0 && ThoiTrang.UlShopLvl(s) != ulLv)) continue;
                var slot = ThoiTrang.UlShopSlot(s); if (slot != null && part != 0 && slot != ThoiTrang.SLOTS[part - 1]) continue;
                bool head = false;
                for (int i = 0; i < s.Wares.Length; i++)
                {
                    var u = ThoiTrang.UlOfWare(s.Wares[i]);
                    if (u != null && (!ThoiTrang.UlLive(u) || (part != 0 && u.Slot != ThoiTrang.SLOTS[part - 1]))) continue;
                    if (!head) { head = true; var hl = Lbl(s.Name, 13, Theme.Cur.Ac, true); hl.style.marginTop = 6; list.Add(hl); }
                    list.Add(WareRow(g, s, i, u)); n++;
                }
            }
            if (n == 0) list.Add(GearUi.Dim("Không có hàng ở phần này.", 12));
            if (sec == S_DV) list.Add(GearUi.Dim("Ba tiệm danh vọng (Thiên Hành Tiêu Cục bán uẩn linh nón, Lục Phiến Môn áo, Tụ Bảo Trai quần) bán uẩn linh cấp 7 và Tinh Hoa Uẩn Linh theo mức danh vọng phe. Đang có: "
                + DvNow(g)
                + ". Mở danh vọng ở Thiên Khải, Đạp Vân, Lâm Gia Thành (Đại Lý phủ).", 12));
            if (sec == S_TINH) list.Add(GearUi.Dim("Tinh Hoa Uẩn Linh có được khi phân giải uẩn linh cấp 4, 5, 6 ở mục Ngăn (đứng gần Chủ tiệm vũ khí) hay ở tiệm danh vọng.", 12));
        }

        /// <summary>
        /// Dải vật liệu uẩn linh và món trả đang có (khóa lẫn không khóa): mỗi món một ô icon gốc JX2 trong viền phẩm chất, số đang có ở góc,
        /// tên nhỏ dưới ô; món chưa có thì mờ
        /// </summary>
        VisualElement MatStrip(Game g)
        {
            var r = Row(); r.style.flexWrap = Wrap.Wrap; r.style.marginBottom = 4; r.style.alignItems = Align.FlexStart;
            foreach (var id in new[] { TrangBiBo.CO_LINH, ThoiTrang.CO_LINH_NGOC, ThoiTrang.KHAC_BAN, ThoiTrang.TH_KB1, ThoiTrang.TH_KB2, ThoiTrang.TH_KB3, ThoiTrang.TINH_HOA4, ThoiTrang.TINH_HOA5, ThoiTrang.TINH_HOA6, VanSuc.HUAN_CHUONG, TrangBiBo.MA_TINH })
            {
                var d = ItemLooks.Goods(id); if (d == null) continue;
                double have = g.TtMatHave(id);
                var w = GearUi.El(); w.style.width = MAT_W; w.style.alignItems = Align.Center; w.style.marginRight = 4; w.style.marginBottom = 4; w.tooltip = d.Name;
                var cell = GearUi.El(); cell.style.width = cell.style.height = 38; Radius(cell, 3);
                cell.style.backgroundColor = Theme.Mix(Theme.BG2, Theme.QHex(d.Quality), 0.12f); GearUi.Bd(cell, Theme.QCol(d.Quality, 0.7f));
                var art = GearUi.GoodsArt(id, true, 2); if (art != null) cell.Add(art);
                var cnt = Lbl(Fmt.Num(have), 11, Theme.TX1, true); Abs(cnt, null, null, 2, 0); cell.Add(cnt);
                if (have < 1) cell.style.opacity = 0.5f;
                w.Add(cell);
                // Tên gọn tối đa hai dòng (tên đủ "Thiên Huyễn Khắc Bản cấp 1" từng xuống ba dòng trên điện thoại); tên đủ ở tooltip
                var nm = Lbl(MatShort(d.Name), 10, have > 0 ? Theme.TX2 : Theme.TX4); nm.style.whiteSpace = WhiteSpace.Normal; nm.style.unityTextAlign = TextAnchor.UpperCenter; nm.style.marginTop = 1;
                nm.style.maxHeight = 32; nm.style.overflow = Overflow.Hidden;
                w.Add(nm);
                r.Add(w);
            }
            return r;
        }
        /// <summary>Bề rộng một ô của dải vật liệu (ô icon và tên hai dòng dưới)</summary>
        const float MAT_W = 74;
        /// <summary>
        /// Tên vật liệu dưới ô của dải: bỏ chữ đã rõ theo ngữ cảnh thẻ Uẩn Linh ("Thiên Huyễn Khắc Bản cấp 1" thành "Thiên Huyễn cấp 1", "Tinh Hoa
        /// Uẩn Linh Cấp 4" thành "Tinh Hoa cấp 4") để vừa hai dòng; "cấp" dính số bằng dấu cách không ngắt để số không rơi xuống dòng riêng
        /// </summary>
        static string MatShort(string name) => name.Replace("Khắc Bản ", "").Replace("Uẩn Linh ", "").Replace(" Cấp ", " cấp ").Replace(" cấp ", " cấp\u00A0");

        /// <summary>Danh vọng ba phe đang có (Game.DanhVong.cs): "Thiên Hành Tiêu Cục 2.000, Lục Phiến Môn chưa mở, …"</summary>
        static string DvNow(Game g)
        {
            var parts = new List<string>();
            for (int f = 0; f < DanhVong.FACTIONS.Length; f++) parts.Add(DanhVong.FACTIONS[f].Name + " " + (g.DvOpen(f) ? Fmt.Num(g.DvPoints(f)) : "chưa mở"));
            return string.Join(", ", parts);
        }
        /// <summary>Giá của mã đổi x nhân n: món trả, tiền, mốc danh vọng</summary>
        static string CostText(UlExDef x, int n = 1)
        {
            var p = new List<string>();
            foreach (var (jx, k) in x.Items) { var id = ThoiTrang.GoodsOfJx(jx); p.Add(Fmt.Num((double)k * n) + " " + (ItemLooks.Goods(id)?.Name ?? "món chưa có")); }
            if (x.Money > 0) p.Add(Fmt.Money(TrangBiBo.Money(x.Money / 10000) * n));
            if (x.Pop > 0) p.Add("danh vọng " + ThoiTrang.PopName(x.Pop) + " " + Fmt.Num(x.PopMin));
            return string.Join(", ", p);
        }

        /// <summary>Một hàng của tiệm: uẩn linh (tên, hiệu ứng) hay vật liệu (tên), giá, nút Đổi (vật liệu đổi được nhiều cái một lần thì thêm Đổi 10)</summary>
        VisualElement WareRow(Game g, UlShopDef s, int i, UlDef u)
        {
            var x = ThoiTrang.UlEx(s.Ex[i]); int shop = s.Id, idx = i;
            VisualElement r;
            if (u != null) r = UlRow(u, g.TtUlHave(u.Idx) >= 1 ? $" · đang giữ {Fmt.Num(g.TtUlHave(u.Idx))}" : "");
            else
            {
                r = Row(); r.style.alignItems = Align.Center; r.style.marginBottom = 3; r.style.paddingLeft = r.style.paddingRight = 4;
                var id = ThoiTrang.GoodsOfJx(s.Wares[i]); var art = GearUi.GoodsArt(id, true, 2);
                if (art != null) { var box = new VisualElement(); box.style.width = box.style.height = 36; box.style.flexShrink = 0; box.style.marginRight = 8; box.Add(art); r.Add(box); }
                var info = new VisualElement(); info.style.flexGrow = 1; info.style.flexShrink = 1; info.style.minWidth = 0;
                info.Add(Lbl((ItemLooks.Goods(id)?.Name ?? id) + (x.Bind ? " · khóa" : ""), 14, "#f0e6d2", true));
                r.Add(info);
                SelBg(r, selGoods == id);
                r.RegisterCallback<ClickEvent>(e => { if (e.target is Button) return; string k = selGoods == id ? null : id; ClearSel(); selGoods = k; Host.Refresh(); });
                r.pickingMode = PickingMode.Position;
            }
            var cost = Lbl(CostText(x), 12, GearUi.DIM); cost.style.marginRight = 6; cost.style.flexShrink = 1; cost.style.whiteSpace = WhiteSpace.Normal; cost.style.maxWidth = 220;
            r.Add(cost);
            string why = g.TtUlBuyWhy(shop, idx);
            Button Buy(int n) => Btn(n == 1 ? "Đổi" : "Đổi " + Fmt.Num(n), Act(() =>
            {
                string w = g.TtUlBuyWhy(shop, idx, n);
                if (w != null || !g.TtUlBuy(shop, idx, n)) { Fail(w ?? "Chưa đổi được."); return; }
                Note = u != null ? $"Đã đổi {u.Name}, cất ở ngăn Uẩn Linh của tủ." : "Đã đổi, cất vào hành trang.";
            }), why == null ? "#2d3a22" : "#3a2222", 12);
            var b1 = Buy(1); b1.style.flexShrink = 0; r.Add(b1);
            if (u == null && x.Batch >= 10) { var b10 = Buy(10); b10.style.flexShrink = 0; r.Add(b10); }
            return r;
        }

        /// <summary>Mục Ngăn: uẩn linh đang giữ (khảm lên ngoại trang đang mặc cùng phần, lưu phối phương, phân giải cấp 4–6), phối phương đã lưu</summary>
        void UlBag(Game g, VisualElement list)
        {
            var c = g.C; int n = 0;
            var h2 = Lbl("Ngăn Uẩn Linh", 13, Theme.Cur.Ac, true); h2.style.marginTop = 4; list.Add(h2);
            foreach (var u in ThoiTrang.ULS)
            {
                double have = g.TtUlHave(u.Idx); if (have < 1) continue;
                if (part != 0 && u.Slot != ThoiTrang.SLOTS[part - 1]) continue;
                n++;
                var r = UlRow(u, $" ×{Fmt.Num(have)}"); int id = u.Idx;
                var worn = c.Equip[u.Slot];
                if (worn != null)
                {
                    var b = Btn("Khảm lên " + ThoiTrang.PartName(u.Slot).ToLowerInvariant() + " đang mặc", Act(() => { var w = c.Equip[u.Slot]; if (g.TtUlAttach(w, id)) Note = $"Đã khảm lên {Items.ItemName(w)}" + (w.Ul != null ? ", uẩn linh cũ bị thay." : "."); else Fail(g.TtUlAttachWhy(w, id) ?? "Chưa khảm được."); }), "#2d3a22", 12);
                    b.style.flexShrink = 0; r.Add(b);
                }
                if (!g.TtUlLearned(id))
                {
                    var k = ThoiTrang.UlLearnCost(u.Lvl);
                    var lb = Btn("Lưu phối phương", Act(() => { if (g.TtUlLearn(id)) Note = "Đã lưu phối phương vào tủ."; else Fail(g.TtUlLearnWhy(id) ?? "Chưa lưu được."); }), g.TtUlLearnWhy(id) == null ? "#3a3222" : "#3a2222", 12);
                    lb.tooltip = $"{Fmt.Money(TrangBiBo.Money(k.Vang))}" + (k.KhacBan > 0 ? $", {Fmt.Num(k.KhacBan)} Khắc bản" : "");
                    lb.style.flexShrink = 0; r.Add(lb);
                }
                if (ThoiTrang.SplitGoods(u) != null)
                {
                    bool ask = splitAsk == id;
                    var sb = Btn(ask ? "Xác nhận phân giải" : "Phân giải ra Tinh Hoa", Act(() =>
                    {
                        string w = g.TtUlSplitWhy(id); if (w != null) { splitAsk = 0; Fail(w); return; }
                        if (!ask) { splitAsk = id; Note = $"Uẩn linh sẽ bị tiêu hủy, nhận 1 {ItemLooks.Goods(ThoiTrang.SplitGoods(u))?.Name}. Bấm lại để xác nhận."; return; }
                        splitAsk = 0; if (g.TtUlSplit(id)) Note = "Đã phân giải."; else Fail("Chưa phân giải được.");
                    }), ask ? "#5a3a18" : "#3a2a22", 12);
                    sb.style.flexShrink = 0; r.Add(sb);
                }
                list.Add(r);
                if (!g.TtUlLearned(id))
                {
                    var k = ThoiTrang.UlLearnCost(u.Lvl);
                    var cl = Lbl($"Lưu phối phương: {Fmt.Money(TrangBiBo.Money(k.Vang))}" + (k.KhacBan > 0 ? $", {Fmt.Num(k.KhacBan)} Khắc bản" : "") + ".", 11, GearUi.DIM); cl.style.marginLeft = 8; cl.style.marginBottom = 4; list.Add(cl);
                }
            }
            if (n == 0) list.Add(GearUi.Dim("Ngăn trống. Đổi uẩn linh ở mục Tụ Bảo, Thiên Huyễn hay Tinh Hoa.", 12));
            list.Add(GearUi.Dim("Mỗi món ngoại trang mang một uẩn linh, khảm mới thì thay uẩn linh cũ; uẩn linh đã khảm không gỡ ra được. Uẩn linh cấp 7 trở lên khảm thẳng thì hạn ngoại trang còn 60 ngày.", 12));
            var h3 = Lbl("Phối phương đã lưu", 13, Theme.Cur.Ac, true); h3.style.marginTop = 8; list.Add(h3);
            // Mỗi phối phương một ô nhỏ: icon, phần, tên nhóm, cấp; chạm để xem thử như hàng uẩn linh
            var chips = Row(); chips.style.flexWrap = Wrap.Wrap; chips.style.marginTop = 2;
            foreach (var u in ThoiTrang.ULS)
            {
                if (!g.TtUlLearned(u.Idx) || (part != 0 && u.Slot != ThoiTrang.SLOTS[part - 1])) continue;
                bool on = selUl == u.Idx; int id = u.Idx;
                var ch = Row(); ch.style.alignItems = Align.Center; ch.style.marginRight = 6; ch.style.marginBottom = 4; ch.style.paddingLeft = 2; ch.style.paddingRight = 8; Radius(ch, 3);
                GearUi.Bg(ch, Theme.BG1, 0.85f); GearUi.Bd(ch, on ? Theme.Col(Theme.Cur.Ac) : Theme.Col(Theme.LINE));
                ch.Add(Pic(TuAoArt.Ul(u), UlQ(u), on, 28, ThoiTrang.UlShort(u)));
                ch.Add(Lbl($"{ThoiTrang.PartName(u.Slot)}: {ThoiTrang.UlShort(u)} {Fmt.Num(u.Lvl)}", 12, Theme.TX2));
                ch.RegisterCallback<ClickEvent>(_ => { int k = selUl == id ? 0 : id; ClearSel(); selUl = k; Host.Refresh(); });
                ch.pickingMode = PickingMode.Position;
                chips.Add(ch);
            }
            if (chips.childCount > 0) list.Add(chips); else list.Add(GearUi.Dim("Chưa có.", 12));
            list.Add(GearUi.Dim("Phối phương đã lưu đính kèm được mỗi lần lấy ngoại trang ra ở thẻ Đã có (cấp 4–6 trả thêm Huân chương anh hùng và Tinh Hoa cùng cấp, cấp 7–8 trả 100 vàng và 5 Huân chương).", 12));
        }

        /// <summary>
        /// Một dòng uẩn linh: ô icon gốc JX2 (viền theo cấp), tên nhóm, cấp, phần, chữ thêm; các hiệu ứng theo thang của game (ThoiTrang.UlEffect).
        /// Chạm hàng (ngoài nút) thì bên phải xem thử ngoại trang phần đó mang uẩn linh này; nút xuống dòng khi hẹp
        /// </summary>
        VisualElement UlRow(UlDef u, string extra)
        {
            var r = Row(); r.style.alignItems = Align.Center; r.style.marginBottom = 3; r.style.paddingLeft = r.style.paddingRight = 4; r.style.flexWrap = Wrap.Wrap;
            bool on = selUl == u.Idx; SelBg(r, on);
            r.Add(Pic(TuAoArt.Ul(u), UlQ(u), on, 40, ThoiTrang.UlShort(u)));
            int id = u.Idx;
            r.RegisterCallback<ClickEvent>(e => { if (e.target is Button) return; int k = selUl == id ? 0 : id; ClearSel(); selUl = k; Host.Refresh(); });
            r.pickingMode = PickingMode.Position;
            var info = new VisualElement(); info.style.flexGrow = 1; info.style.flexShrink = 1; info.style.minWidth = 140;
            info.Add(Lbl($"{ThoiTrang.UlShort(u)} cấp {Fmt.Num(u.Lvl)} · {ThoiTrang.PartName(u.Slot)}{extra}", 14, "#f0e6d2", true));
            var eff = Jx2Attrs.Lines(ThoiTrang.UlEffect(u));
            var el = Lbl(eff.Count > 0 ? string.Join(", ", eff) : "chưa có tác dụng", 12, Theme.AFF); el.style.whiteSpace = WhiteSpace.Normal; info.Add(el);
            r.Add(info);
            return r;
        }
        /// <summary>
        /// Thẻ xem trước của uẩn linh u: tranh lớn gốc JX2 (icon lớn của cixiu.txt, TuAoArt.Ul) viền màu theo cấp, phần, cấp, tác dụng theo thang
        /// của game, đang giữ, phối phương; ui là ngoại trang đang xem thử trên chân dung (null khi phần đó chưa có món nào)
        /// </summary>
        VisualElement UlCard(Game g, UlDef u, Item ui)
        {
            double q = UlQ(u);
            var card = GearUi.PicCard(TuAoArt.Ul(u), q, "Xem trước", ThoiTrang.UlShort(u) + " cấp " + Fmt.Num(u.Lvl), Items.Q_NAME[(int)q], 300, out var box);
            box.Add(GearUi.Line("Loại", "Uẩn linh · " + ThoiTrang.PartName(u.Slot)));
            var eff = Jx2Attrs.Lines(ThoiTrang.UlEffect(u));
            var el = Lbl(eff.Count > 0 ? string.Join(", ", eff) : "Chưa có tác dụng.", 13, Theme.AFF); el.style.whiteSpace = WhiteSpace.Normal; el.style.marginTop = 2; el.style.marginBottom = 4; box.Add(el);
            double have = g.TtUlHave(u.Idx);
            box.Add(GearUi.Line("Đang giữ", have >= 1 ? Fmt.Num(have) : "chưa có"));
            box.Add(GearUi.Line("Phối phương", g.TtUlLearned(u.Idx) ? "đã lưu vào tủ" : "chưa lưu"));
            var l = Lbl(ui != null ? $"Chân dung mặc {Items.ItemName(ui)} mang uẩn linh này; uẩn linh chỉ thêm dòng thuộc tính, không đổi hình." : "Chưa có ngoại trang phần này để xem thử.", 12, Theme.LORE);
            l.style.whiteSpace = WhiteSpace.Normal; l.style.marginTop = 6; box.Add(l);
            return card;
        }
        /// <summary>Màu viền ô uẩn linh theo cấp món: 1–2 thường, 3–4 tốt, 5–6 hiếm, 7 cực phẩm, 8 trở lên thần binh</summary>
        static double UlQ(UlDef u) => u.Lvl >= 8 ? 4 : u.Lvl >= 7 ? 3 : u.Lvl >= 5 ? 2 : u.Lvl >= 3 ? 1 : 0;

        VisualElement BagRow(Game g, Item it)
        {
            var r = Row(); r.style.alignItems = Align.Center; r.style.marginBottom = 3; r.style.paddingLeft = r.style.paddingRight = 4;
            SelBg(r, sel == it.T);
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
