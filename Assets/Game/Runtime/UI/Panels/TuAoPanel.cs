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
    public sealed partial class TuAoPanel : GearPanelBase
    {
        public override string Id => ThoiTrang.PANEL;
        public override string Title => "Tủ áo Thiên Biến Tiếu";
        public override bool InMenu => false;
        public override float Width => 940;

        public const int T_BAN = 0, T_CO = 1, T_THU = 2, T_NGUA = 3, T_UL = 4, T_QR = 5, T_TS = 6, T_CL = 7;
        static readonly string[] TABS = { "Bán", "Đã có", "Thu thập", "Thú cưỡi", "Uẩn Linh", "Quyến rũ", "Trang sức", "Cổ Linh" };
        /// <summary>Phối phương đã lưu chọn đính kèm khi lấy ra, theo ô ngoại trang (thẻ Đã có); 0 là không đính kèm</summary>
        readonly Dictionary<string, int> ulPick = new Dictionary<string, int>();
        static readonly string[] PARTS = { "Tất cả", "Nón", "Áo", "Quần" };
        int tab, part; string sel; Item preview; string previewT;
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
            base.OnOpen(g); if (Want >= 0) { tab = Want; Want = -1; } sel = null; preview = null; previewT = null; splitAsk = 0;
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
            for (int i = 0; i < TABS.Length; i++) { int k = i; tabs.Add(GearUi.Tab(TABS[i], tab == i, () => { tab = k; sel = null; Msg = null; Note = null; Host.Refresh(); })); }
            Body.Add(tabs);
            if (tab != T_NGUA && tab != T_QR && tab != T_TS && tab != T_CL)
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
            else if (tab == T_QR) QrTab(g, list);
            else if (tab == T_TS) TsTab(g, list);
            else if (tab == T_CL) ClTab(g, list);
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
            if (DevSel != null) { sel = DevSel; DevSel = null; }
            var st = sel != null ? Jx2Items.Get(sel) : null;
            if (st == null) tryT = null;
            if (st != null)
            {
                if (previewT != sel) { preview = ThoiTrang.Preview(st); previewT = sel; }
                var cur = c.Equip[st.Slot];
                cols.Add(TryOn(g, st));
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
            list.Add(MatStrip(g));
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

        /// <summary>Dải vật liệu uẩn linh và món trả đang có (khóa lẫn không khóa)</summary>
        VisualElement MatStrip(Game g)
        {
            var r = Row(); r.style.flexWrap = Wrap.Wrap; r.style.marginBottom = 4;
            foreach (var id in new[] { TrangBiBo.CO_LINH, ThoiTrang.CO_LINH_NGOC, ThoiTrang.KHAC_BAN, ThoiTrang.TH_KB1, ThoiTrang.TH_KB2, ThoiTrang.TH_KB3, ThoiTrang.TINH_HOA4, ThoiTrang.TINH_HOA5, ThoiTrang.TINH_HOA6, VanSuc.HUAN_CHUONG, TrangBiBo.MA_TINH })
            {
                var d = ItemLooks.Goods(id); if (d == null) continue;
                var l = Lbl($"{d.Name} {Fmt.Num(g.TtMatHave(id))}", 12, g.TtMatHave(id) > 0 ? "#f0e6d2" : GearUi.DIM); l.style.marginRight = 12; r.Add(l);
            }
            return r;
        }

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
            var names = new List<string>();
            foreach (var u in ThoiTrang.ULS) if (g.TtUlLearned(u.Idx) && (part == 0 || u.Slot == ThoiTrang.SLOTS[part - 1])) names.Add($"{ThoiTrang.PartName(u.Slot)}: {ThoiTrang.UlShort(u)} {Fmt.Num(u.Lvl)}");
            var nl = Lbl(names.Count > 0 ? string.Join(" · ", names) : "Chưa có.", 12, GearUi.DIM); nl.style.whiteSpace = WhiteSpace.Normal; list.Add(nl);
            list.Add(GearUi.Dim("Phối phương đã lưu đính kèm được mỗi lần lấy ngoại trang ra ở thẻ Đã có (cấp 4–6 trả thêm Huân chương anh hùng và Tinh Hoa cùng cấp, cấp 7–8 trả 100 vàng và 5 Huân chương).", 12));
        }

        /// <summary>Một dòng uẩn linh: tên nhóm, cấp, phần, chữ thêm; các hiệu ứng theo thang của game (ThoiTrang.UlEffect)</summary>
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
