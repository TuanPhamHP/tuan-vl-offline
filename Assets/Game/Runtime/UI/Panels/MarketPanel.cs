using System;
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
    /// Bảng Chợ (icon Chợ trên HUD), dựng thành cửa sổ kiểu JX2 theo ảnh cửa sổ Đấu giá của VLTK2 chủ dự án đưa ngày 24/12/2026 (JX2
    /// offline không có cửa sổ này): khung lớn có thanh tiêu đề (dg_frame), bốn tab tranh tab khung lớn (tab_big), dòng thông tin, bảng có
    /// đầu cột, mỗi trang ROWS dòng, hàng nút đáy (Trước, Sau và nút việc của tab). Tab Mua là phiên đấu giá đang chạy (docs/thiet-ke/
    /// giang-ho.md mục 11c), Bán là bán cho đơn thu mua của sạp bot (mục 6; bán ở mọi nơi, không cần tới sạp, chủ dự án 30/12/2026), Đấu
    /// giá là lượt người chơi đã trả giá, Hòm là món thắng lúc túi đầy. Cột bên phải hiện thẻ món đang chọn như bảng Sạp hàng. Chỉ gọi lệnh
    /// công khai của Game.
    /// </summary>
    public sealed class MarketPanel : GearPanelBase
    {
        public override string Id => "market";
        public override string Title => "Chợ";
        public override bool InMenu => false;
        public override bool Bare => true;
        public override bool Dense => true;
        /// <summary>Cỡ khung (điểm ảnh tranh dg_frame), khoảng cách, bề rộng cột phải; bảng: đầu cột ở HEAD_Y, dòng đầu ở ROW_Y, mỗi dòng ROW</summary>
        const float WW = 600, WH = 453, GAP = 6, SIDE = 300, HEAD_Y = 88, ROW_Y = 112, ROW = 50, FOOT_Y0 = 422, TX = 8, TW = 584;
        /// <summary>
        /// Màn dọc: cửa sổ cao thêm extra dòng bảng (dải tranh lặp từ SPLIT_Y, thân tranh dg_frame là mảng màu đều dưới thanh tiêu đề), tối đa
        /// EXTRA_MAX, theo chiều cao tờ trừ phần thẻ món bên dưới; màn ngang extra = 0. Đặt ở đầu mỗi lần dựng
        /// </summary>
        const float SPLIT_Y = 200, TALL_SIDE = 260; const int ROWS0 = 6, EXTRA_MAX = 6;
        int extra;
        /// <summary>Số dòng mỗi trang và dòng của hàng nút đáy (điểm ảnh tranh), theo extra</summary>
        int ROWS => ROWS0 + extra;
        float FOOT_Y => FOOT_Y0 + extra * ROW;
        /// <summary>
        /// Hệ số cỡ tranh: máy tính 1,25, tờ màn ngang 1; tờ màn dọc co giãn cho cửa sổ vừa bề ngang tờ (điện thoại cầm đứng chỉ rộng khoảng 560
        /// đơn vị tờ, cửa sổ 600 bị cắt mất mép phải cùng nút đóng)
        /// </summary>
        float K => !Sheet ? 1.25f : Tall && Host.RoomW > 0 ? Mathf.Clamp((Host.RoomW - GAP * 2) / WW, 0.6f, 1.25f) : 1f;
        /// <summary>Màn dọc: cột thẻ món xuống dưới cửa sổ (hay nổi đè lên bảng khi đang chọn một dòng), rộng bằng bảng</summary>
        float SideW => Sheet && Tall ? TW * K : SIDE;
        public override float Width => Sheet && Tall ? WW * K + GAP * 2 : WW * K + SIDE + GAP * 3;
        /// <summary>Tờ màn ngang: cao vừa cửa sổ; màn dọc: cao theo nội dung (cửa sổ rồi thẻ món), quá màn thì cuộn</summary>
        public override Vector2 SheetBox => Tall ? new Vector2(Width, 0) : new Vector2(Width, WH * K + 40);

        public const int TAB_MUA = 0, TAB_BAN = 1, TAB_DAU = 2, TAB_HOM = 3;
        static readonly string[] TABS = { "Mua", "Bán", "Đấu giá", "Hòm" };
        static readonly string[] FILTERS = { "Quanh đây", "Món có", "Mọi nơi" };
        /// <summary>Tab đang mở; bảng khác đặt trước khi mở (Sạp hàng mở tab Bán)</summary>
        public static int Tab = TAB_MUA;
        /// <summary>Sạp được đưa lên đầu tab Bán (mở từ bảng Sạp hàng hay đi tới sạp xong); null là không có</summary>
        public static string Focus;
        /// <summary>Màu chữ: tiêu đề cột, tên người, chữ thường, chữ mờ, xanh dẫn giá, cam bị vượt</summary>
        const string HEADC = "#e9fff4", WHO = "#f0b860", TEXT = "#f6ead0", DIMC = "#c9bda6", GOOD = "#9ff0c4", WARNC = "#ffb27a";
        // Tab Bán mở ở lọc Mọi nơi vì bán được cho mọi sạp đang bày (30/12/2026)
        int filter = 2, pick = -1, page;
        float next; int sig;
        double aucSlot = -1; int aucSec = -1; Label clock;

        /// <summary>Một dòng của tab Bán: đơn thứ I của sạp bot</summary>
        struct Order { public Game.GhLive Bot; public Game.StallOrder O; public int I; public bool Here, Near; public double Dist, Owned; }

        /// <summary>DevShot ("market_dg_chon"): lần mở kế tiếp chọn sẵn dòng này</summary>
        public static int DevPick = -1;
        public override void OnOpen(Game g) { base.OnOpen(g); pick = DevPick; DevPick = -1; page = 0; next = Time.unscaledTime + 1; sig = Sig(g); }
        public override void OnClose() { Focus = null; }

        void Go(int tab) { Tab = tab; pick = -1; page = 0; Msg = null; Note = null; Host.Refresh(); }

        /* ---------------- Mỗi khung ---------------- */

        /// <summary>
        /// Tab Mua: đồng hồ đếm ngược đổi mỗi giây mà không dựng lại bảng, sang phiên mới thì dựng lại. Tab Bán: sạp mở, dọn, người chơi tới
        /// gần hay rời xa sạp không tăng g.Rev, nên mỗi giây so một mã gọn của các sạp đang bày, đổi thì dựng lại
        /// </summary>
        public override void Frame(Game g)
        {
            if (Tab == TAB_MUA && g.AucOn)
            {
                if (g.AucSlot != aucSlot) { pick = -1; Host.Refresh(); return; }
                int sec = (int)Math.Ceiling(g.AucLeft);
                if (sec != aucSec && clock != null) { aucSec = sec; clock.text = Clock(sec); clock.style.color = C(sec < 300 ? "#ff9c86" : GOOD); }
                return;
            }
            if (Tab != TAB_BAN || Time.unscaledTime < next) return;
            next = Time.unscaledTime + 1;
            int k = Sig(g); if (k != sig) { sig = k; Host.Refresh(); }
        }

        int Sig(Game g)
        {
            int h = 17;
            for (int i = 0; i < g.Gh.Count; i++)
            {
                var x = g.Gh[i]; if (!x.On || !x.Stall) continue;
                h = h * 31 + i * 3 + (x.S.Map != g.Map.Def.Id ? 0 : NearStall(g, x.Def.Id, out _) ? 1 : 2);
            }
            return h;
        }

        /// <summary>Đứng trong tầm mua bán của sạp không (như StallWhere của Game); d là khoảng cách tới chủ sạp, âm khi sạp không ở map này</summary>
        static bool NearStall(Game g, string botId, out double d)
        {
            var a = g.StallActor(botId); d = -1; if (a == null) return false;
            d = Vector2.Distance(new Vector2((float)a.X, (float)a.Y), new Vector2((float)g.Player.X, (float)g.Player.Y));
            return d <= GiangHo.STALL_R + 0.5f;
        }

        static string Clock(int sec) => $"{sec / 60:00}:{sec % 60:00}";

        /// <summary>Làm tròn lên bạc</summary>
        static double UpBac(double d) => Math.Ceiling(d / Economy.DONG_PER_BAC) * Economy.DONG_PER_BAC;

        /* ---------------- Dựng ---------------- */

        public override void Render(Game g)
        {
            clock = null; bool tall = Sheet && Tall;
            extra = tall && Host.SheetH > 0 ? Mathf.Clamp(Mathf.FloorToInt((Host.SheetH * 0.9f - TALL_SIDE - WH * K) / (ROW * K)), 0, EXTRA_MAX) : 0;
            var row = Row(); row.style.alignItems = tall ? Align.Center : Align.FlexStart;
            if (tall) row.style.flexDirection = FlexDirection.Column;
            var w = new Jx2Win("dg_frame", WW, WH, K, SPLIT_Y, ROW, extra);
            w.Text("Chợ", 0, 5, WW, 18, 13, Jx2Win.TITLE, TextAnchor.MiddleCenter);
            w.Btn("btn_close", WW - 28, 4, "Đóng", Host.Close);
            int box = g.AucOn ? g.AucBoxList.Count : 0;
            for (int i = 0; i < TABS.Length; i++)
            {
                int k = i; string name = i == TAB_HOM && box > 0 ? $"{TABS[i]} ({box})" : TABS[i];
                TabBtn(w, "tab_big", 12 + i * 80, 33, 76, 24, name, Tab == i, () => Go(k));
            }
            // Tiền mang theo ở góc phải dòng thông tin
            w.Text("Tiền " + Fmt.Money(g.C.Money), 330, 63, 262, 20, 12, "#ffe6a8", TextAnchor.MiddleRight);
            VisualElement side;
            if (Tab != TAB_BAN && !g.AucOn)
            {
                w.Text("Đấu giá cần giang hồ đang mở.", TX, 200, TW, 20, 12, DIMC, TextAnchor.MiddleCenter);
                side = SideBox(); side.Add(GearUi.Dim("Bật giang hồ trong Cài đặt để có người chơi ảo treo hàng.", 12));
            }
            else
            {
                if (Tab != TAB_BAN) g.AucSeen();
                side = Tab == TAB_MUA ? Mua(g, w) : Tab == TAB_BAN ? Ban(g, w) : Tab == TAB_DAU ? Dau(g, w) : Hom(g, w);
            }
            Footer(w);
            row.Add(w.Root);
            if (tall && pick >= 0) Overlay(w, side);
            else { if (tall) side.style.marginTop = GAP; else side.style.marginLeft = GAP; row.Add(side); }
            Body.Add(row);
        }

        /// <summary>
        /// Màn dọc: chạm một dòng thì thẻ món (dòng thuộc tính của đồ, giá, nút trả giá) nổi đè lên bảng, giữa đầu bảng và hàng nút đáy, thấy
        /// ngay không phải cuộn xuống dưới cửa sổ (chủ dự án 02/01/2027); nút ✕ đóng thẻ, bỏ chọn
        /// </summary>
        void Overlay(Jx2Win w, VisualElement side)
        {
            side.style.position = Position.Absolute; side.style.left = TX * K; side.style.top = HEAD_Y * K; side.style.width = TW * K;
            side.style.maxHeight = (FOOT_Y - HEAD_Y - 4) * K; side.style.overflow = Overflow.Hidden; side.style.paddingRight = 44;
            // Nền đặc hẳn: nền gần đặc của cột thẻ vẫn lộ chữ các dòng bảng phía sau (bản web trộn màu tuyến tính)
            side.style.backgroundColor = new Color(0.03f, 0.07f, 0.075f, 1);
            var x = new Button(() => { pick = -1; Msg = null; Note = null; Host.Refresh(); }) { text = "✕" };
            NoBox(x); x.style.position = Position.Absolute; x.style.right = 6; x.style.top = 6; x.style.width = x.style.height = 32; x.style.fontSize = 18;
            x.style.color = C("#e9fff4"); x.style.backgroundColor = C("#2f7a70", 0.95f); Radius(x, 16); x.style.unityTextAlign = TextAnchor.MiddleCenter;
            side.Add(x); w.Root.Add(side);
        }

        /// <summary>Nút tab tranh ba khung: khung 2 (sáng nhất) là tab đang chọn; chữ giữa nút</summary>
        void TabBtn(Jx2Win w, string art, float x, float y, float bw, float bh, string text, bool sel, Action fn)
        {
            Texture2D norm = Jx2Win.Tex(art), on = Jx2Win.Tex(art + "_1") ?? norm, over = Jx2Win.Tex(art + "_2") ?? norm, up = sel ? on : norm;
            var b = new Button(fn) { text = "" };
            NoBox(b);
            b.style.backgroundColor = up == null ? C(sel ? "#2f6a5e" : "#1d3b3a") : Color.clear;
            void Show(Texture2D t) { if (t != null) b.style.backgroundImage = new StyleBackground(t); }
            Show(up); b.style.unityBackgroundScaleMode = ScaleMode.StretchToFill;
            b.RegisterCallback<PointerEnterEvent>(_ => { if (!sel) Show(over); });
            b.RegisterCallback<PointerLeaveEvent>(_ => Show(up));
            var l = Txt(text, 12, sel ? "#ffe08a" : "#c6ffa6", true, TextAnchor.MiddleCenter);
            l.style.position = Position.Absolute; l.style.left = l.style.right = l.style.top = l.style.bottom = 0; b.Add(l);
            var e = w.Box(x, y, bw, bh, true); e.Add(b); b.style.width = Length.Percent(100); b.style.height = Length.Percent(100);
        }

        static void NoBox(VisualElement b)
        {
            b.style.borderLeftWidth = b.style.borderRightWidth = b.style.borderTopWidth = b.style.borderBottomWidth = 0;
            b.style.paddingLeft = b.style.paddingRight = b.style.paddingTop = b.style.paddingBottom = 0;
            b.style.marginLeft = b.style.marginRight = b.style.marginTop = b.style.marginBottom = 0;
        }

        /// <summary>Chữ viền đen trong bảng, cỡ theo tranh nhân K</summary>
        Label Txt(string t, float size, string col, bool bold = false, TextAnchor align = TextAnchor.MiddleLeft)
        {
            var l = new Label(t ?? "") { pickingMode = PickingMode.Ignore }; if (bold) UseBold(l);
            l.style.fontSize = Mathf.Max(9, size * K); l.style.color = C(col); l.style.unityTextAlign = align;
            l.style.unityTextOutlineColor = Color.black; l.style.unityTextOutlineWidth = 0.16f;
            l.style.whiteSpace = WhiteSpace.NoWrap; l.style.overflow = Overflow.Hidden; l.style.textOverflow = TextOverflow.Ellipsis;
            NoBox(l);
            return l;
        }

        /// <summary>Đầu bảng: dải xanh ngọc, tên cột căn giữa theo bề rộng (điểm ảnh tranh)</summary>
        void Header(Jx2Win w, (string name, float width)[] cols)
        {
            var h = w.Box(TX, HEAD_Y, TW, 22); h.style.flexDirection = FlexDirection.Row;
            h.style.backgroundColor = C("#2f7a70", 0.95f); Radius(h, 2 * K);
            Border(h, "#7fd8c4", 0.55f);
            foreach (var (name, width) in cols)
            {
                var l = Txt(name, 12, HEADC, true, TextAnchor.MiddleCenter); l.style.width = width * K; l.style.height = Length.Percent(100);
                h.Add(l);
            }
        }

        /// <summary>Một dòng bảng ở vị trí i của trang: nền nâu như mẫu, dòng đang chọn sáng hơn viền vàng; chạm cả dòng là chọn</summary>
        VisualElement RowBox(Jx2Win w, int i, bool sel, Action click)
        {
            var r = w.Box(TX, ROW_Y + i * ROW, TW, ROW - 3, true); r.style.flexDirection = FlexDirection.Row; r.style.alignItems = Align.Center;
            r.style.backgroundColor = sel ? C("#a3804f", 0.78f) : C("#6e5638", 0.62f); Radius(r, 2 * K);
            Border(r, sel ? "#ffd36b" : "#b08a4a", sel ? 0.9f : 0.35f);
            r.RegisterCallback<ClickEvent>(_ => click());
            return r;
        }

        /// <summary>Một ô của dòng: bề rộng cố định (điểm ảnh tranh), các dòng chữ xếp dọc</summary>
        VisualElement ColBox(VisualElement row, float width, Align align = Align.Center)
        {
            var c = new VisualElement { pickingMode = PickingMode.Ignore }; c.style.width = width * K; c.style.flexShrink = 0;
            c.style.justifyContent = Justify.Center; c.style.alignItems = align; c.style.paddingLeft = c.style.paddingRight = 3 * K;
            row.Add(c); return c;
        }

        /// <summary>Ô đầu của dòng: ô món và hai dòng chữ (tên, dòng phụ)</summary>
        void NameCol(VisualElement row, float width, VisualElement cell, string name, string nameCol, string sub)
        {
            var c = new VisualElement { pickingMode = PickingMode.Ignore }; c.style.width = width * K; c.style.flexShrink = 0;
            c.style.flexDirection = FlexDirection.Row; c.style.alignItems = Align.Center; c.style.paddingLeft = 4 * K;
            cell.style.marginRight = 6 * K; cell.style.marginBottom = 0; c.Add(cell);
            var t = new VisualElement { pickingMode = PickingMode.Ignore }; t.style.flexShrink = 1; t.style.minWidth = 0;
            t.Add(Txt(name, 12, nameCol, true)); t.Add(Txt(sub, 11, DIMC));
            c.Add(t); row.Add(c);
        }

        /// <summary>Chuyển trang: Trước, số trang, Sau ở giữa hàng đáy</summary>
        void Pager(Jx2Win w, int count)
        {
            int pages = Math.Max(1, (count + ROWS - 1) / ROWS); if (page >= pages) page = pages - 1;
            StallPanel.TextBtn(w, "btn_2", 232, FOOT_Y, 47, 21, "Trước", "Trang trước", () => { page--; pick = -1; Host.Refresh(); }, page > 0);
            w.Text($"{page + 1}/{pages}", 281, FOOT_Y, 36, 21, 12, TEXT, TextAnchor.MiddleCenter);
            StallPanel.TextBtn(w, "btn_2", 319, FOOT_Y, 47, 21, "Sau", "Trang sau", () => { page++; pick = -1; Host.Refresh(); }, page < pages - 1);
        }

        /// <summary>Dòng báo ở góc trái hàng đáy (lỗi đỏ, đã làm xanh)</summary>
        void Footer(Jx2Win w)
        {
            string m = Msg ?? Note; if (m == null) return;
            w.Text(m, 12, FOOT_Y, 216, 21, 11, Msg != null ? GearUi.RED : GearUi.UP);
        }

        /// <summary>Cột phải: nền tối viền xanh ngọc như bảng Sạp hàng</summary>
        VisualElement SideBox()
        {
            var col = new VisualElement(); col.style.width = SideW; col.style.flexShrink = 0;
            col.style.backgroundColor = new Color(0.03f, 0.07f, 0.075f, 0.94f); Radius(col, 4);
            col.style.borderLeftWidth = col.style.borderRightWidth = col.style.borderTopWidth = col.style.borderBottomWidth = 1;
            col.style.borderLeftColor = col.style.borderRightColor = col.style.borderTopColor = col.style.borderBottomColor = C("#3f7f74");
            col.style.paddingLeft = col.style.paddingRight = 10; col.style.paddingTop = col.style.paddingBottom = 8;
            // Màn dọc: thẻ món nằm dưới cửa sổ, cao theo nội dung (tờ cuộn chung)
            if (!(Sheet && Tall)) col.style.maxHeight = WH * K;
            return col;
        }

        /// <summary>
        /// Thẻ món trong cột phải: đồ so với đồ đang mặc, món hàng thì thẻ món hàng. Thẻ nằm trong vùng cuộn (thẻ dài như Tụ Linh Đỉnh) giữ
        /// chỗ cuộn khi bảng dựng lại theo g.Rev (Ui.Keep); chọn món khác, đổi tab thì về đầu
        /// </summary>
        void CardInto(VisualElement side, Game g, Item it, string goods)
        {
            float cw = SideW - 22;
            // Màn dọc: thẻ nổi trên bảng (Overlay), vùng cuộn thẻ vừa khoảng giữa đầu bảng và hàng nút đáy trừ tên, giá, nút trả giá
            var col = Ui.Keep(GearUi.ScrollMax(Sheet && Tall ? Mathf.Max(200, (FOOT_Y - HEAD_Y) * K - 170) : WH * K - 150), "market.card", Tab + "|" + pick + "|" + (it != null ? "i" + Js.Num(it.Id) : "g" + goods));
            side.Add(col);
            GearUi.ArtScale = 0.5f;
            try
            {
                if (it != null)
                {
                    var cur = g.C.Equip[Items.EquipSlot(g.C.Equip, it)]; double now = Chars.CharPower(g.C);
                    col.Add(GearUi.Card(g, it, cur != null ? "Món đấu giá" : "Ô đang trống", true, true, cur, Chars.PowerWith(g.C, it) - now, cw));
                    if (!Chars.CanEquip(g.C, it)) col.Add(Lbl("Bạn chưa mặc được món này.", 12, GearUi.RED));
                }
                else if (goods != null) col.Add(GearUi.GoodsCard(g, goods, cw));
            }
            finally { GearUi.ArtScale = 1f; }
        }

        Button SideBtn(string text, Action fn, string why, string bg = "#2d3a22")
        {
            var b = Btn(text, Act(fn), bg, 12); b.style.marginRight = 6; b.style.marginBottom = 4;
            if (why != null) b.tooltip = why;
            return GearUi.Disable(b, why == null);
        }

        /* ---------------- Tab Mua: phiên đấu giá đang chạy ---------------- */

        static string LeadShort(Game g, Game.AucLot l) =>
            l.Closed ? "Mua đứt" : l.Lead == null ? "Chưa ai" : l.Lead == Game.AUC_ME ? "Bạn dẫn" : g.GhById(l.Lead)?.Def.Name ?? "Có người";

        VisualElement Mua(Game g, Jx2Win w)
        {
            double s = g.AucSlot; aucSlot = s; aucSec = -1;
            w.Text($"Phiên {Game.AucHourMin(Game.AucStartMs(s))} tới {Game.AucHourMin(Game.AucStartMs(s + 1))}", 14, 63, 150, 20, 12, "#f3d27a");
            w.Text("Còn", 166, 63, 30, 20, 12, DIMC);
            int left = (int)Math.Ceiling(g.AucLeft);
            clock = w.Text(Clock(left), 196, 63, 60, 20, 13, left < 300 ? "#ff9c86" : GOOD);
            Header(w, new[] { ("Tên vật phẩm", 222f), ("Phẩm cấp", 76f), ("Người bán", 104f), ("Giá", 112f), ("Dẫn giá", 70f) });
            // Mỗi phiên GiangHo.AUC_LOTS lô (70 từ 28/12/2026): chia trang ROWS lô như các tab khác; pick là số thứ tự lô trong phiên
            var lots = g.AucLots(); if (pick >= lots.Length) pick = -1;
            Pager(w, lots.Length);
            double power = Chars.CharPower(g.C);
            for (int n = 0; n < ROWS; n++)
            {
                int i = page * ROWS + n; if (i >= lots.Length) break;
                var l = lots[i]; int k = i; bool sel = pick == i;
                var r = RowBox(w, n, sel, () => { pick = pick == k ? -1 : k; Msg = null; Note = null; Host.Refresh(); });
                var cell = l.It != null ? GearUi.Cell(g, l.It, sel, GearUi.Better(g.C, l.It, power), () => { }, 40 * K) : GearUi.GoodsCell(g, l.Goods, sel, () => { }, 40 * K, l.N);
                double q = l.It != null ? l.It.Q : ItemLooks.Goods(l.Goods)?.Quality ?? 0;
                NameCol(r, 222, cell, Game.AucName(l), l.It != null ? Theme.QHex(q) : TEXT, l.It != null ? $"Cấp {Fmt.Num(l.It.Lvl)}" : "Ngự Các");
                ColBox(r, 76).Add(Txt(Items.Q_NAME[Mathf.Clamp((int)q, 0, Items.Q_NAME.Length - 1)], 12, Theme.QHex(q), true, TextAnchor.MiddleCenter));
                ColBox(r, 104).Add(Txt(g.GhById(l.Seller)?.Def.Name ?? "Giang hồ", 12, WHO, true, TextAnchor.MiddleCenter));
                var pc = ColBox(r, 112, Align.FlexStart);
                pc.Add(Txt((l.Lead == null ? "Khởi điểm " : "Giá đấu ") + Fmt.Money(l.Price), 11, "#ffffff"));
                pc.Add(Txt("Giá chốt " + Fmt.Money(l.Buyout), 11, DIMC));
                ColBox(r, 70).Add(Txt(LeadShort(g, l), 11, l.Lead == Game.AUC_ME ? GOOD : l.Lead == null ? DIMC : WARNC, true, TextAnchor.MiddleCenter));
            }
            // Hàng đáy: Giá đấu (trả mức thấp nhất) và Giá chốt (mua đứt) cho món đang chọn, như hai nút của cửa sổ mẫu
            string bidWhy = pick < 0 ? "Chạm một món trước." : g.AucBidWhy(pick, g.AucMin(pick)), buyWhy = pick < 0 ? "Chạm một món trước." : g.AucBuyWhy(pick);
            int pi = pick;
            StallPanel.TextBtn(w, "btn_4", 452, FOOT_Y, 67, 21, "Giá đấu", bidWhy ?? "Trả mức thấp nhất", Act(() => Bid(g, pi, g.AucMin(pi))), bidWhy == null);
            StallPanel.TextBtn(w, "btn_4", 524, FOOT_Y, 67, 21, "Giá chốt", buyWhy ?? "Mua đứt", Act(() => Buy(g, pi)), buyWhy == null);
            if (Msg == null && Note == null) w.Text("Mỗi 15 phút một phiên, chốt đúng giờ.", 12, FOOT_Y, 216, 21, 11, DIMC);

            var side = SideBox();
            if (pick < 0)
            {
                side.Add(LblB("Đấu giá giang hồ", 15, "#ffd36b"));
                side.Add(GearUi.Dim($"Mỗi 15 phút một phiên mới, {Fmt.Num(GiangHo.AUC_LOTS)} món đấu cùng lúc và chốt đúng giờ, không gia hạn.", 12));
                side.Add(GearUi.Dim("Trả giá thì tiền bị giữ; có người trả cao hơn thì tiền về lại ngay. Thắng thì món vào túi, túi đầy thì vào Hòm.", 12));
                side.Add(GearUi.Dim("Chạm một món trong bảng để xem chi tiết và trả giá.", 12));
                return side;
            }
            var lot = lots[pick];
            side.Add(LblB(Game.AucName(lot), 14, lot.It != null ? Theme.QHex(lot.It.Q) : "#ffd36b"));
            CardInto(side, g, lot.It, lot.Goods);
            side.Add(Lbl($"Khởi điểm {Fmt.Money(lot.Start)}, giá chốt {Fmt.Money(lot.Buyout)}, {Fmt.Num(lot.Bids)} lượt", 12, GearUi.DIM));
            double min = g.AucMin(pick), basis = lot.Lead == null ? lot.Start : lot.Price;
            double up10 = Math.Max(min, UpBac(basis * 1.1)), up25 = Math.Max(min, UpBac(basis * 1.25));
            var br = Row(true); br.style.marginTop = 6;
            br.Add(SideBtn("Trả " + Fmt.Money(min), () => Bid(g, pi, min), g.AucBidWhy(pick, min)));
            if (up10 > min) br.Add(SideBtn("Trả " + Fmt.Money(up10), () => Bid(g, pi, up10), g.AucBidWhy(pick, up10)));
            if (up25 > up10) br.Add(SideBtn("Trả " + Fmt.Money(up25), () => Bid(g, pi, up25), g.AucBidWhy(pick, up25)));
            br.Add(SideBtn("Mua đứt " + Fmt.Money(lot.Buyout), () => Buy(g, pi), buyWhy, "#5a4020"));
            side.Add(br);
            if (bidWhy != null) side.Add(Lbl(bidWhy, 12, GearUi.WARN));
            return side;
        }

        void Bid(Game g, int i, double amt)
        {
            if (i < 0 || !g.AucBid(i, amt)) Fail(i < 0 ? "Chạm một món trước." : g.AucBidWhy(i, amt) ?? "Không trả giá được.");
            else Note = "Đã trả giá, tiền được giữ tới khi chốt.";
        }

        void Buy(Game g, int i)
        {
            if (i < 0 || !g.AucBuy(i)) Fail(i < 0 ? "Chạm một món trước." : g.AucBuyWhy(i) ?? "Không mua đứt được.");
            else { Note = "Đã mua đứt."; pick = -1; }
        }

        /* ---------------- Tab Bán: đơn thu mua của sạp bot ---------------- */

        List<Order> Orders(Game g)
        {
            string map = g.Map.Def.Id; var rows = new List<Order>();
            foreach (var x in g.Gh)
            {
                if (!x.On || !x.Stall) continue;
                bool here = x.S.Map == map; if (filter == 0 && !here) continue;
                var bs = g.StallBuys(x.Def.Id); if (bs == null) continue;
                double d = -1; bool near = here && NearStall(g, x.Def.Id, out d);
                for (int i = 0; i < bs.Count; i++)
                {
                    var o = bs[i]; if (o.Left <= 0) continue;
                    double owned = g.StallOwned(o.Goods); if (filter == 1 && owned < 1) continue;
                    rows.Add(new Order { Bot = x, O = o, I = i, Here = here, Near = near, Dist = d, Owned = owned });
                }
            }
            // Sạp được chỉ tới lên đầu, rồi sạp ở map này (gần trước), món bạn có, giá cao
            rows.Sort((a, b) =>
            {
                int c = (b.Bot.Def.Id == Focus).CompareTo(a.Bot.Def.Id == Focus); if (c != 0) return c;
                c = b.Here.CompareTo(a.Here); if (c != 0) return c;
                c = (b.Owned >= 1).CompareTo(a.Owned >= 1); if (c != 0) return c;
                if (a.Here && a.Dist != b.Dist) return a.Dist.CompareTo(b.Dist);
                c = b.O.Price.CompareTo(a.O.Price); if (c != 0) return c;
                return string.CompareOrdinal(a.Bot.Def.Id, b.Bot.Def.Id);
            });
            return rows;
        }

        static string GoodsName(string id) => id == "iron" ? "Tinh thiết" : ItemLooks.Goods(id)?.Name ?? id;

        string Where(Order r) => !r.Here ? (World.MAP.Has(r.Bot.S.Map ?? "") ? World.MAP[r.Bot.S.Map].Name : "Thành khác")
                                 : r.Near ? "Cạnh bạn" : r.Dist >= 0 ? $"{Fmt.Num(Math.Round(r.Dist))} ô" : "Quanh đây";

        VisualElement Ban(Game g, Jx2Win w)
        {
            for (int i = 0; i < FILTERS.Length; i++)
            {
                int k = i;
                TabBtn(w, "btn_4", 12 + i * 72, 62, 67, 21, FILTERS[i], filter == i, () => { filter = k; pick = -1; page = 0; Host.Refresh(); });
            }
            Header(w, new[] { ("Món cần mua", 222f), ("Còn cần", 76f), ("Người mua", 104f), ("Giá mỗi cái", 112f), ("Vị trí", 70f) });
            var rows = Orders(g); Pager(w, rows.Count);
            if (pick >= rows.Count) pick = -1;
            for (int n = 0; n < ROWS; n++)
            {
                int idx = page * ROWS + n; if (idx >= rows.Count) break;
                var o = rows[idx]; int k = idx; bool sel = pick == idx;
                var r = RowBox(w, n, sel, () => { pick = pick == k ? -1 : k; Msg = null; Note = null; Host.Refresh(); });
                VisualElement cell;
                if (o.O.Goods != "iron" && ItemLooks.Goods(o.O.Goods) != null) cell = GearUi.GoodsCell(g, o.O.Goods, sel, () => { }, 40 * K, o.Owned);
                else
                {
                    cell = new VisualElement { pickingMode = PickingMode.Ignore }; cell.style.width = cell.style.height = 40 * K; Radius(cell, 3);
                    cell.style.backgroundColor = C("#2a2722"); Border(cell, "#8a8478", 0.7f);
                    var tl = Txt("Tinh thiết", 9, "#d8d2c6", true, TextAnchor.MiddleCenter); tl.style.position = Position.Absolute;
                    tl.style.left = tl.style.right = tl.style.top = tl.style.bottom = 0; cell.Add(tl);
                }
                NameCol(r, 222, cell, GoodsName(o.O.Goods), TEXT, $"Bạn có {Fmt.Num(o.Owned)}");
                ColBox(r, 76).Add(Txt(Fmt.Num(o.O.Left), 12, TEXT, true, TextAnchor.MiddleCenter));
                ColBox(r, 104).Add(Txt(o.Bot.Def.Name, 12, WHO, true, TextAnchor.MiddleCenter));
                ColBox(r, 112).Add(Txt(Fmt.Money(o.O.Price), 12, "#ffffff", false, TextAnchor.MiddleCenter));
                ColBox(r, 70).Add(Txt(Where(o), 11, o.Near ? GOOD : o.Here ? TEXT : DIMC, false, TextAnchor.MiddleCenter));
            }
            if (rows.Count == 0)
                w.Text(filter == 0 ? "Quanh đây không sạp nào đang thu mua. Chọn \"Mọi nơi\" để xem sạp ở thành khác." :
                       filter == 1 ? "Không sạp nào đang thu món bạn có." : "Giang hồ chưa ai bày sạp thu mua.", TX, 200, TW, 20, 12, DIMC, TextAnchor.MiddleCenter);

            // Hàng đáy: Bán 1, Bán hết cho mọi đơn, ở đâu cũng bán được (chủ dự án 30/12/2026)
            var side = SideBox();
            if (pick < 0)
            {
                if (Msg == null && Note == null) w.Text("Bán được ở mọi nơi.", 12, FOOT_Y, 216, 21, 11, DIMC);
                side.Add(LblB("Bán cho sạp thu mua", 15, "#ffd36b"));
                side.Add(GearUi.Dim("Đơn thu mua của các sạp bot đang bày. Bán được ở mọi nơi, không cần tới sạp; bot hết tiền trong ví thì thôi thu.", 12));
                side.Add(GearUi.Dim("Chạm một đơn trong bảng để bán.", 12));
                return side;
            }
            var sel0 = rows[pick]; string botId = sel0.Bot.Def.Id; int oi = sel0.I;
            string why = g.StallSellWhy(botId, oi);
            StallPanel.TextBtn(w, "btn_4", 452, FOOT_Y, 67, 21, "Bán 1", why ?? "Bán một cái", Act(() => Sell(g, botId, oi, 1)), why == null);
            StallPanel.TextBtn(w, "btn_4", 524, FOOT_Y, 67, 21, "Bán hết", why ?? "Bán hết số đang có", Act(() => Sell(g, botId, oi, double.MaxValue)), why == null);
            side.Add(LblB(GoodsName(sel0.O.Goods), 14, "#ffd36b"));
            if (sel0.O.Goods != "iron") CardInto(side, g, null, sel0.O.Goods);
            side.Add(Lbl($"{sel0.Bot.Def.Name} trả {Fmt.Money(sel0.O.Price)} mỗi cái, còn cần {Fmt.Num(sel0.O.Left)}, bạn có {Fmt.Num(sel0.Owned)}.", 12, GearUi.DIM));
            if (why != null) side.Add(Lbl(why, 12, GearUi.WARN));
            return side;
        }

        void Sell(Game g, string botId, int i, double n)
        {
            double sold = g.StallSell(botId, i, n);
            if (sold < 1) Fail(g.StallSellWhy(botId, i) ?? "Không bán được."); else Note = $"Đã bán {Fmt.Num(sold)} cái.";
        }

        /* ---------------- Tab Đấu giá: lượt người chơi đã trả giá ---------------- */

        VisualElement Dau(Game g, Jx2Win w)
        {
            w.Text("Lượt trả giá gần đây, mỗi món một dòng", 14, 63, 300, 20, 12, "#f3d27a");
            Header(w, new[] { ("Tên vật phẩm", 222f), ("Phiên", 76f), ("Người bán", 104f), ("Bạn trả", 112f), ("Kết quả", 70f) });
            var list = new List<(AucBid b, Game.AucLot l)>(); var seen = new HashSet<string>();
            foreach (var b in g.AucMine())
            {
                if (!seen.Add(b.S + ":" + b.I)) continue;
                var l = g.AucLotOf(b); if (l != null) list.Add((b, l));
            }
            Pager(w, list.Count);
            if (pick >= list.Count) pick = -1;
            for (int n = 0; n < ROWS; n++)
            {
                int idx = page * ROWS + n; if (idx >= list.Count) break;
                var (b, l) = list[idx]; int k = idx; bool sel = pick == idx;
                var r = RowBox(w, n, sel, () => { pick = pick == k ? -1 : k; Host.Refresh(); });
                var cell = l.It != null ? GearUi.Cell(g, l.It, sel, false, () => { }, 40 * K) : GearUi.GoodsCell(g, l.Goods, sel, () => { }, 40 * K, l.N);
                NameCol(r, 222, cell, Game.AucName(l), l.It != null ? Theme.QHex(l.It.Q) : TEXT, l.It != null ? $"Cấp {Fmt.Num(l.It.Lvl)}" : "Ngự Các");
                ColBox(r, 76).Add(Txt(Game.AucHourMin(Game.AucStartMs(b.S)), 12, TEXT, false, TextAnchor.MiddleCenter));
                ColBox(r, 104).Add(Txt(g.GhById(l.Seller)?.Def.Name ?? "Giang hồ", 12, WHO, true, TextAnchor.MiddleCenter));
                ColBox(r, 112).Add(Txt(Fmt.Money(b.Amt), 12, "#ffffff", false, TextAnchor.MiddleCenter));
                string st = b.Done ? (b.Back ? "Thua" : b.Buy ? "Mua đứt" : "Thắng") : b.Back ? "Bị vượt" : "Đang dẫn";
                ColBox(r, 70).Add(Txt(st, 11, b.Back ? WARNC : GOOD, true, TextAnchor.MiddleCenter));
            }
            if (list.Count == 0) w.Text("Bạn chưa trả giá món nào.", TX, 200, TW, 20, 12, DIMC, TextAnchor.MiddleCenter);
            var side = SideBox();
            if (pick < 0)
            {
                side.Add(LblB("Lượt trả giá", 15, "#ffd36b"));
                side.Add(GearUi.Dim("Bị vượt giá hay thua thì tiền giữ đã về lại tiền mang theo. Lượt đã chốt giữ trong một ngày.", 12));
                return side;
            }
            var (pb, pl) = list[pick];
            side.Add(LblB(Game.AucName(pl), 14, pl.It != null ? Theme.QHex(pl.It.Q) : "#ffd36b"));
            CardInto(side, g, pl.It, pl.Goods);
            side.Add(Lbl($"Phiên {Game.AucHourMin(Game.AucStartMs(pb.S))}, bạn trả {Fmt.Money(pb.Amt)}.", 12, GearUi.DIM));
            return side;
        }

        /* ---------------- Tab Hòm: món thắng lúc túi đầy ---------------- */

        VisualElement Hom(Game g, Jx2Win w)
        {
            w.Text("Món thắng đấu giá lúc túi đầy, giữ mãi không mất", 14, 63, 310, 20, 12, "#f3d27a");
            Header(w, new[] { ("Tên vật phẩm", 222f), ("Phẩm cấp", 76f), ("Số lượng", 104f), ("", 112f), ("", 70f) });
            var box = g.AucBoxList; Pager(w, box.Count);
            if (pick >= box.Count) pick = -1;
            for (int n = 0; n < ROWS; n++)
            {
                int idx = page * ROWS + n; if (idx >= box.Count) break;
                var e = box[idx]; int k = idx; bool sel = pick == idx;
                var r = RowBox(w, n, sel, () => { pick = pick == k ? -1 : k; Msg = null; Note = null; Host.Refresh(); });
                var cell = e.It != null ? GearUi.Cell(g, e.It, sel, false, () => { }, 40 * K) : GearUi.GoodsCell(g, e.Goods, sel, () => { }, 40 * K, e.N);
                double q = e.It != null ? e.It.Q : ItemLooks.Goods(e.Goods)?.Quality ?? 0;
                string name = e.It != null ? Items.ItemName(e.It) + Items.PlusTag(e.It) : GoodsName(e.Goods);
                NameCol(r, 222, cell, name, e.It != null ? Theme.QHex(q) : TEXT, e.It != null ? $"Cấp {Fmt.Num(e.It.Lvl)}" : "Ngự Các");
                ColBox(r, 76).Add(Txt(Items.Q_NAME[Mathf.Clamp((int)q, 0, Items.Q_NAME.Length - 1)], 12, Theme.QHex(q), true, TextAnchor.MiddleCenter));
                ColBox(r, 104).Add(Txt(Fmt.Num(e.It != null ? 1 : e.N), 12, TEXT, false, TextAnchor.MiddleCenter));
            }
            if (box.Count == 0) w.Text("Hòm trống.", TX, 200, TW, 20, 12, DIMC, TextAnchor.MiddleCenter);
            string why = pick < 0 ? "Chạm một món trước." : g.AucTakeWhy(pick); int pi = pick;
            StallPanel.TextBtn(w, "btn_4", 524, FOOT_Y, 67, 21, "Lấy", why ?? "Lấy vào túi", Act(() =>
            {
                if (pi < 0 || !g.AucTake(pi)) Fail(pi < 0 ? "Chạm một món trước." : g.AucTakeWhy(pi) ?? "Không lấy được."); else { Note = "Đã lấy vào túi."; pick = -1; }
            }), why == null);
            var side = SideBox();
            if (pick < 0)
            {
                side.Add(LblB("Hòm đấu giá", 15, "#ffd36b"));
                side.Add(GearUi.Dim("Thắng đấu giá lúc túi đầy thì món nằm ở đây. Chạm một món rồi bấm Lấy khi túi còn chỗ.", 12));
                return side;
            }
            var pe = box[pick];
            CardInto(side, g, pe.It, pe.Goods);
            return side;
        }
    }
}
