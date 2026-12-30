using System;
using System.Collections.Generic;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Quầy hàng của tấm hội thoại NPC (docs/thiet-ke/giao-dien/npc.md mục 3.7): cùng một tấm, chế độ thứ hai sau hội thoại. Phần đầu thêm
    /// lời rao dưới tên, túi tiền và nút quay lại; thân là quầy bên trái (hàng tab, vùng cuộn, hàng nút đáy) và thẻ chi tiết bên phải (cầm
    /// dọc: dưới quầy). Lớp này chỉ bày; lệnh mua, bán, điều kiện nằm ở các quầy con của SheetShop (NpcShopPanel, DoctorPanel, MerchantPanel).
    /// </summary>
    public sealed partial class NpcSheet
    {
        /* ---------- Số đo quầy hàng (đơn vị tờ, mục 3.7) ---------- */
        /// <summary>Cao quầy theo phần màn (ngang và màn hẹp, cầm dọc), máy tính cao cố định; máy tính rộng quầy</summary>
        const float SHOP_H = 0.92f, SHOP_H_DOC = 0.86f, SHOP_H_PC = 560, SHOP_W_PC = 1180;
        /// <summary>Thẻ chi tiết: rộng (thường, màn hẹp), tranh (thường, hẹp, dọc), trần vùng số liệu khi cầm dọc</summary>
        const float CARD_W = 316, CARD_W_HEP = 262, CARD_PIC = 88, CARD_PIC_HEP = 68, CARD_PIC_DOC = 72, CARD_LINES_DOC = 210;
        const float TAB_H = 44, WARE_H = 84, WARE_PIC = 56;
        /// <summary>Kệ thuốc: chiều cao ô bình, cỡ bình (thường, hẹp, dọc), ván kệ</summary>
        const float POT_CELL = 92, POT_CELL_HEP = 74, POT_PIC = 84, POT_PIC_HEP = 66, POT_PIC_DOC = 70, PLANK_H = 32;
        /// <summary>Túi đồ của tiệm tạp hóa: ô, bề rộng một cột; nút số lượng; nút bán hết</summary>
        const float BAG_PIC = 62, BAG_W = 74, QTY_W = 44, QTY_H = 40, SELL_W = 326, SELL_W_HEP = 272, SELL_H = 56;
        /// <summary>Phần đầu quầy hàng: chỗ chừa bên phải cho túi tiền và hai nút (thường, máy tính, dọc); chỗ túi tiền, nút quay lại</summary>
        const float SHOP_HEAD_R = 330, SHOP_HEAD_R_PC = 400, SHOP_HEAD_R_DOC = 120, PURSE_R = 122, PURSE_R_PC = 190, PURSE_R_HEP = 126, BACK_R = 62, BACK_R_PC = 126;

        VisualElement kho, kLeft, kTabs, kTop, kBar, card, cardHead, cardFoot;
        ScrollView kList, cardScroll;
        Label rao, purse;
        Button back;
        bool shop, canBack;
        Vector2 listKeep, cardKeep; bool keepShop;
        /// <summary>Thứ thẻ chi tiết đang bày (SheetShop.CardKey của lần dựng trước); đổi thì thẻ về đầu</summary>
        string cardFor;
        float shopHeadR, purseR, backR;

        /// <summary>Đang ở chế độ quầy hàng</summary>
        public bool InShop => shop;
        /// <summary>Có hội thoại để quay lại (quầy mở từ tấm của NPC, hay NPC bán đứng trong map)</summary>
        public bool CanBack => shop && canBack;
        /// <summary>Bấm nút quay lại hội thoại</summary>
        public event Action Back;

        float ShopH => Kind == Mode.Pc ? Mathf.Min(SHOP_H_PC, rootH - 24) : rootH * (Kind == Mode.Doc ? SHOP_H_DOC : SHOP_H);
        float CardW => Narrow ? CARD_W_HEP : CARD_W;
        float CardPic => Kind == Mode.Doc ? CARD_PIC_DOC : Narrow ? CARD_PIC_HEP : CARD_PIC;
        static readonly Color TAB_BG = C("#241612"), TAB_BD = C("#5a4326"), TAB_ON = C("#6e1512"), GOLD_BD = C("#e8c46a");

        void BuildShop()
        {
            rao = Lbl("", 14, "#f1dfb0"); rao.style.whiteSpace = WhiteSpace.NoWrap; rao.style.overflow = Overflow.Hidden; rao.style.textOverflow = TextOverflow.Ellipsis;
            rao.style.marginTop = 1; rao.style.display = DisplayStyle.None; titleBox.Add(rao);
            purse = Lbl("", 15, "#ffe6a8", true); purse.style.whiteSpace = WhiteSpace.NoWrap; purse.style.display = DisplayStyle.None;
            head.Add(purse);
            back = new Button(() => Back?.Invoke()) { name = "npc-back", text = "" }; Plain(back); Press(back);
            back.style.position = Position.Absolute; back.style.alignItems = Align.Center; back.style.justifyContent = Justify.Center;
            back.style.display = DisplayStyle.None; head.Add(back);

            kho = new VisualElement { name = "npc-kho", pickingMode = PickingMode.Ignore };
            kho.style.flexGrow = 1; kho.style.flexShrink = 1; kho.style.minHeight = 0; kho.style.flexDirection = FlexDirection.Row;
            kho.style.paddingTop = 6; kho.style.paddingBottom = 8; kho.style.display = DisplayStyle.None;
            sheet.Add(kho);

            kLeft = new VisualElement { pickingMode = PickingMode.Ignore }; kLeft.style.flexGrow = 1; kLeft.style.flexShrink = 1; kLeft.style.minWidth = 0; kLeft.style.minHeight = 0;
            kho.Add(kLeft);
            kTabs = new VisualElement { pickingMode = PickingMode.Ignore }; kTabs.style.flexDirection = FlexDirection.Row; kTabs.style.marginBottom = 8; kTabs.style.flexShrink = 0;
            kLeft.Add(kTabs);
            kTop = new VisualElement { pickingMode = PickingMode.Ignore }; kTop.style.flexShrink = 0; kLeft.Add(kTop);
            kList = ShopScroll(); kList.name = "npc-kho-list"; kLeft.Add(kList);
            kBar = new VisualElement { pickingMode = PickingMode.Ignore }; kBar.style.flexDirection = FlexDirection.Row; kBar.style.alignItems = Align.Center;
            kBar.style.flexShrink = 0; kBar.style.paddingTop = 6; kLeft.Add(kBar);

            card = new VisualElement { name = "npc-card", pickingMode = PickingMode.Position };
            RowBg(card); card.style.flexShrink = 0; card.style.paddingLeft = card.style.paddingRight = PAD; card.style.paddingTop = 12; card.style.paddingBottom = 6;
            kho.Add(card);
            cardHead = new VisualElement { pickingMode = PickingMode.Ignore }; cardHead.style.flexDirection = FlexDirection.Row; cardHead.style.alignItems = Align.Center; cardHead.style.flexShrink = 0;
            card.Add(cardHead);
            cardScroll = ShopScroll(); cardScroll.name = "npc-card-scroll"; cardScroll.style.marginTop = 8; card.Add(cardScroll);
            cardFoot = new VisualElement { pickingMode = PickingMode.Ignore }; cardFoot.style.flexShrink = 0; card.Add(cardFoot);
        }

        /// <summary>Vùng cuộn dọc của quầy, thẻ: thanh cuộn mảnh vàng nổi trên lề phải như vùng cuộn hội thoại</summary>
        static ScrollView ShopScroll()
        {
            var s = FixScroll(new ScrollView(ScrollViewMode.Vertical));
            s.style.flexGrow = 1; s.style.flexShrink = 1; s.style.minHeight = 0;
            s.verticalScrollerVisibility = ScrollerVisibility.Auto; s.touchScrollBehavior = ScrollView.TouchScrollBehavior.Clamped;
            var sc = s.verticalScroller; sc.style.width = 4; sc.style.marginLeft = 0; Abs(sc, null, 0, -8, 0);
            var track = sc.slider.Q("unity-tracker"); if (track != null) track.style.backgroundColor = Color.clear;
            var drag = sc.slider.Q("unity-dragger"); if (drag != null) drag.style.backgroundColor = C("#c9a24a", Op(0.7f));
            // Phần chứa nội dung giữ Position (Ui.FixScroll): để Ignore thì vuốt lên chữ của thẻ không cuộn được trên màn cảm ứng
            return s;
        }

        /// <summary>Bố cục quầy theo màn (gọi trong Fit): thẻ bên phải hay dưới quầy, chỗ túi tiền, nút quay lại, lề an toàn</summary>
        void ShopLayout(Mode kind, bool narrow)
        {
            bool doc = kind == Mode.Doc, pc = kind == Mode.Pc;
            float extra = padR - PAD;
            shopHeadR = (pc ? SHOP_HEAD_R_PC : doc ? SHOP_HEAD_R_DOC : SHOP_HEAD_R) + extra;
            purseR = (pc ? PURSE_R_PC : narrow ? PURSE_R_HEP : PURSE_R) + extra;
            backR = (pc ? BACK_R_PC : BACK_R) + extra;
            kho.style.flexDirection = doc ? FlexDirection.Column : FlexDirection.Row;
            kho.style.paddingLeft = padL; kho.style.paddingRight = padR;
            kLeft.style.marginRight = doc ? 0 : 10; kLeft.style.marginBottom = doc ? 10 : 0;
            card.style.width = doc ? new StyleLength(StyleKeyword.Auto) : new StyleLength(CardW);
            cardScroll.style.flexGrow = doc ? 0 : 1; cardScroll.style.maxHeight = doc ? new StyleLength(CARD_LINES_DOC) : new StyleLength(StyleKeyword.None);
            back.Clear();
            back.style.width = back.style.height = pc ? 40 : CLOSE_HIT; back.style.top = pc ? 18 : 12; back.style.right = backR;
            back.Add(UiIcons.Seal("truoc", pc ? 36 : CLOSE_SEAL));
            ShopHeadLayout();
        }

        /// <summary>Đổi giữa hội thoại và quầy hàng ngay trong tấm (tấm cao lên thành quầy, quay lại thì về chiều cao của lời)</summary>
        public void ShowShop(bool on, bool back)
        {
            canBack = back;
            if (on == shop) { ShopHeadLayout(); return; }
            shop = on;
            scroll.style.display = on ? DisplayStyle.None : DisplayStyle.Flex;
            svc.style.display = !on && svcOn ? DisplayStyle.Flex : DisplayStyle.None;
            kho.style.display = on ? DisplayStyle.Flex : DisplayStyle.None;
            if (!on) shrinkUntil = Time.unscaledTime + 0.4f;
            natLast = -1;
            ShopHeadLayout();
            if (on) { kList.scrollOffset = Vector2.zero; cardScroll.scrollOffset = Vector2.zero; cardFor = null; }
        }

        /// <summary>Phần đầu theo chế độ: quầy hàng có lời rao dưới tên, túi tiền, nút quay lại; cầm dọc bỏ vai trò, túi tiền nằm cùng dòng tên</summary>
        void ShopHeadLayout()
        {
            bool doc = Kind == Mode.Doc;
            rao.style.display = shop ? DisplayStyle.Flex : DisplayStyle.None;
            purse.style.display = shop ? DisplayStyle.Flex : DisplayStyle.None;
            back.style.display = shop && canBack ? DisplayStyle.Flex : DisplayStyle.None;
            head.style.alignItems = shop ? Align.FlexStart : Align.Center;
            // Cầm dọc: lời rao xuống tối đa hai dòng nên phần đầu cao theo chữ (tối thiểu HEAD_H)
            head.style.height = shop && doc ? new StyleLength(StyleKeyword.Auto) : new StyleLength(HEAD_H); head.style.minHeight = HEAD_H;
            head.style.paddingBottom = shop && doc ? 4 : 0;
            titleBox.style.paddingTop = shop ? (doc ? 2 : 4) : 0;
            rao.style.whiteSpace = doc ? WhiteSpace.Normal : WhiteSpace.NoWrap; rao.style.fontSize = doc ? 13 : 14;
            if (shop) role.style.display = doc || string.IsNullOrEmpty(role.text) ? DisplayStyle.None : DisplayStyle.Flex;
            // Túi tiền: cầm dọc nằm cuối dòng tên (đẩy sang phải), màn khác đặt sát hai nút bên phải
            if (doc && purse.parent != nameRow) { nameRow.Add(purse); }
            else if (!doc && purse.parent != head) { head.Insert(head.IndexOf(back), purse); }
            if (doc) { purse.style.position = Position.Relative; purse.style.right = StyleKeyword.Auto; purse.style.top = StyleKeyword.Auto; purse.style.marginLeft = 12; purse.style.flexGrow = 1; purse.style.unityTextAlign = TextAnchor.MiddleRight; purse.style.fontSize = 13; }
            else { purse.style.position = Position.Absolute; purse.style.marginLeft = 0; purse.style.flexGrow = 0; purse.style.right = purseR; purse.style.top = Narrow ? 15 : 27; purse.style.fontSize = Narrow ? 14 : 15; }
            // Chỗ chừa bên phải của phần đầu: quầy hàng chừa túi tiền và hai nút; hội thoại chừa nút đóng (Fit đã đặt)
            if (shop) head.style.paddingRight = shopHeadR;
            else head.style.paddingRight = padR + (Kind == Mode.Pc ? 150 : CLOSE_HIT);
        }

        /// <summary>Chữ phần đầu của quầy: tên (tên quầy hay NPC đứng bán), vai trò, lời rao, túi tiền</summary>
        public void ShopHead(string title, string hint, string raoText, string money)
        {
            name.text = title ?? ""; role.text = hint ?? ""; rao.text = raoText ?? ""; purse.text = money ?? "";
            ShopHeadLayout();
        }

        /// <summary>Đổi lời rao (câu theo tình huống thay lời rao rồi trở lại)</summary>
        public void SetRao(string t) { if (rao.text != (t ?? "")) rao.text = t ?? ""; }

        /// <summary>
        /// Bắt đầu dựng lại quầy: xóa tab, đầu quầy, vùng cuộn, hàng đáy, thẻ; nhớ vị trí cuộn của quầy và của thẻ (đặt lại ở khung sau).
        /// Dựng xong thì gọi ShopCard với thứ thẻ đang bày: khác lần trước thì thẻ về đầu
        /// </summary>
        public void ShopBegin()
        {
            listKeep = kList.scrollOffset; cardKeep = cardScroll.scrollOffset; keepShop = true;
            kTabs.Clear(); kTabs.style.display = DisplayStyle.None;
            kTop.Clear(); kList.contentContainer.Clear(); kBar.Clear(); kBar.style.display = DisplayStyle.None;
            cardHead.Clear(); cardScroll.contentContainer.Clear(); cardFoot.Clear();
        }

        /// <summary>
        /// Thứ thẻ chi tiết vừa dựng (id quầy cộng SheetShop.CardKey). Cùng thứ với lần dựng trước thì thẻ giữ chỗ cuộn (g.Rev đổi, mua xong,
        /// chọn số lượng trong thẻ), khác thì về đầu. Trước đây quầy tự chọn món đầu trong lúc dựng cũng tính là đổi món, nên lần dựng lại
        /// đầu tiên sau khi mở quầy (g.Rev đổi khi đang đánh quái) kéo thẻ đang đọc về đầu (chủ dự án 30/12/2026)
        /// </summary>
        public void ShopCard(string key)
        {
            key ??= "";
            if (key != cardFor) { cardFor = key; cardKeep = Vector2.zero; }
        }

        void ShopFrame()
        {
            if (!keepShop) return;
            keepShop = false; kList.scrollOffset = listKeep; cardScroll.scrollOffset = cardKeep;
        }

        /* ---------- Quầy bên trái ---------- */

        /// <summary>Hàng tab cao 44 (cửa hàng sư môn: Giang hồ tân thủ, Võ lâm cao thủ, Tuyệt thế cao thủ); tab đang mở đỏ viền vàng</summary>
        public void ShopTabs(IList<string> names, int sel, Action<int> pick)
        {
            if (names == null || names.Count < 2) return;
            kTabs.style.display = DisplayStyle.Flex;
            for (int i = 0; i < names.Count; i++)
            {
                int k = i; bool on = i == sel;
                var b = new Button(() => pick(k)) { text = "" }; Plain(b);
                b.style.flexGrow = 1; b.style.flexBasis = 0; b.style.minWidth = 0; b.style.height = TAB_H; b.style.marginRight = i < names.Count - 1 ? GAP : 0;
                b.style.paddingLeft = b.style.paddingRight = Narrow || Kind == Mode.Doc ? 6 : 16;
                b.style.backgroundColor = on ? TAB_ON : TAB_BG; Bd(b, on ? GOLD_BD : TAB_BD);
                b.style.alignItems = Align.Center; b.style.justifyContent = Justify.Center;
                var l = Lbl(names[i], Narrow || Kind == Mode.Doc ? 13 : 15, on ? "#ffe6a8" : "#cdbf9f", true); l.style.unityTextAlign = TextAnchor.MiddleCenter; b.Add(l);
                Press(b); kTabs.Add(b);
            }
        }

        static void Bd(VisualElement e, Color c, float w = 1)
        {
            e.style.borderLeftWidth = e.style.borderRightWidth = e.style.borderTopWidth = e.style.borderBottomWidth = w;
            e.style.borderLeftColor = e.style.borderRightColor = e.style.borderTopColor = e.style.borderBottomColor = c;
        }

        /// <summary>Dòng ở đầu quầy, đứng yên trên vùng cuộn (dòng hướng dẫn cũ, đứng xa NPC, "Túi đồ 18/60"); head là chữ vàng tiêu đề kệ</summary>
        public Label ShopTop(string t, string col = "#cfc3ae", int size = 13, bool head = false)
        {
            var l = Lbl(t, size, head ? "#e8c46a" : col, head); l.style.marginBottom = 4; l.style.paddingLeft = 4; kTop.Add(l); return l;
        }

        /// <summary>Phần tử tự dựng ở đầu quầy (hàng đứng xa kèm nút Đi tới)</summary>
        public void ShopTopAdd(VisualElement e) => kTop.Add(e);

        /// <summary>Nơi thêm hàng vào vùng cuộn của quầy</summary>
        public VisualElement ShopList => kList.contentContainer;

        /// <summary>Lưới thẻ hàng: ba cột (màn hẹp, cầm dọc hai cột), cách 6</summary>
        public VisualElement WareGrid()
        {
            var g = new VisualElement { pickingMode = PickingMode.Ignore };
            g.style.flexDirection = FlexDirection.Row; g.style.flexWrap = Wrap.Wrap; g.style.marginLeft = g.style.marginRight = -GAP / 2;
            ShopList.Add(g); return g;
        }

        /// <summary>
        /// Thẻ hàng (cửa hàng sư môn, quầy trang bị, đổi thưởng): tranh 56 viền màu phẩm chất, tên 14 đậm, các dòng nhỏ (giá vàng, thiếu thì đỏ;
        /// điều kiện); đang chọn viền vàng nền đỏ sẫm
        /// </summary>
        public Button WareCell(VisualElement grid, Texture2D pic, double q, string title, IList<(string Text, string Col)> lines, bool sel, Action click)
        {
            var cell = new VisualElement { pickingMode = PickingMode.Ignore };
            cell.style.width = Length.Percent(Narrow || Kind == Mode.Doc ? 50 : 100f / 3); cell.style.paddingLeft = cell.style.paddingRight = GAP / 2; cell.style.paddingBottom = GAP;
            grid.Add(cell);
            var b = new Button(click) { text = "" }; Plain(b);
            b.style.flexGrow = 1; b.style.minHeight = WARE_H; b.style.flexDirection = FlexDirection.Row; b.style.alignItems = Align.Center;
            b.style.paddingLeft = b.style.paddingRight = 8; b.style.paddingTop = b.style.paddingBottom = 6;
            b.style.backgroundColor = sel ? C("#32170f") : C("#211410"); Bd(b, sel ? GOLD_BD : C("#4d3822"));
            b.Add(Pic(pic, q, WARE_PIC, 0.9f, 9));
            var mid = new VisualElement { pickingMode = PickingMode.Ignore }; mid.style.flexGrow = 1; mid.style.flexShrink = 1; mid.style.minWidth = 0;
            mid.Add(Lbl(title, 14, "#f6ead0", true));
            if (lines != null) foreach (var (t, col) in lines) { var l = Lbl(t, 13, col ?? "#bfb4a0"); l.style.fontSize = 12.5f; mid.Add(l); }
            b.Add(mid);
            Press(b); cell.Add(b);
            return b;
        }

        /// <summary>Ô tranh món: viền màu phẩm chất, nền tối, tranh vừa khung (k phần cạnh); không có tranh thì để trống</summary>
        static VisualElement Pic(Texture2D pic, double q, float size, float k, float marginRight)
        {
            var o = new VisualElement { pickingMode = PickingMode.Ignore };
            o.style.width = o.style.height = size; o.style.flexShrink = 0; o.style.marginRight = marginRight;
            o.style.backgroundColor = C("#0b0807"); Bd(o, Theme.QCol(q));
            if (pic != null)
            {
                var im = new Image { image = pic, scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore };
                float inset = size * (1 - k) / 2; Abs(im, inset, inset, inset, inset); o.Add(im);
            }
            return o;
        }

        /// <summary>
        /// Một kệ thuốc: tiêu đề vàng, sáu bình đứng trên ván kệ đỏ viền vàng; giá in trên ván, vạch dưới giá màu phẩm cấp; bình đang chọn
        /// có khung vàng mờ. cells: tranh, phẩm cấp, giá, chọn, lệnh khi chạm
        /// </summary>
        public void Shelf(string title, IList<(Texture2D Pic, int Q, string Price, bool Sel, Action Click)> cells)
        {
            bool doc = Kind == Mode.Doc;
            var box = new VisualElement { pickingMode = PickingMode.Ignore }; box.style.marginBottom = 6;
            var h = Lbl(title, 14, "#e8c46a", true); h.style.paddingLeft = 4; h.style.marginBottom = 2; box.Add(h);
            var row = new VisualElement { pickingMode = PickingMode.Ignore }; row.style.flexDirection = FlexDirection.Row;
            float ch = Narrow ? POT_CELL_HEP : POT_CELL, ps = doc ? POT_PIC_DOC : Narrow ? POT_PIC_HEP : POT_PIC;
            foreach (var cl in cells)
            {
                var b = new Button(cl.Click) { text = "" }; Plain(b);
                b.style.flexGrow = 1; b.style.flexBasis = 0; b.style.height = ch; b.style.alignItems = Align.Center; b.style.justifyContent = Justify.FlexEnd;
                if (cl.Sel)
                {
                    var hi = new VisualElement { pickingMode = PickingMode.Ignore }; Abs(hi, 8, 2, 8, 0);
                    hi.style.backgroundColor = C("#e8c46a", Op(0.14f)); Bd(hi, GOLD_BD); hi.style.borderBottomWidth = 0; b.Add(hi);
                }
                var im = new VisualElement { pickingMode = PickingMode.Ignore }; im.style.width = im.style.height = ps; im.style.marginBottom = -5;
                if (cl.Pic != null) { im.style.backgroundImage = new StyleBackground(cl.Pic); im.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit; }
                b.Add(im); Press(b); row.Add(b);
            }
            box.Add(row);
            var plank = new VisualElement { pickingMode = PickingMode.Ignore }; plank.style.flexDirection = FlexDirection.Row; plank.style.height = PLANK_H;
            plank.style.backgroundColor = C("#5e1a14"); plank.style.borderTopWidth = 2; plank.style.borderTopColor = C("#c9a24a");
            plank.style.borderBottomWidth = 3; plank.style.borderBottomColor = C("#2c0b08");
            foreach (var cl in cells)
            {
                var p = Lbl(cl.Price, doc || Narrow ? 13 : 14, "#ffe6a8", true); p.style.flexGrow = 1; p.style.flexBasis = 0; p.style.minWidth = 0;
                p.style.unityTextAlign = TextAnchor.MiddleCenter; p.style.whiteSpace = WhiteSpace.NoWrap; p.style.height = 24;
                p.style.marginLeft = p.style.marginRight = doc ? 3 : Narrow ? 5 : 12; p.style.borderBottomWidth = 3; p.style.borderBottomColor = Theme.QCol(cl.Q);
                plank.Add(p);
            }
            box.Add(plank);
            ShopList.Add(box);
        }

        /// <summary>Lưới ô túi đồ của tiệm tạp hóa</summary>
        public VisualElement BagGrid()
        {
            var g = new VisualElement { pickingMode = PickingMode.Ignore }; g.style.flexDirection = FlexDirection.Row; g.style.flexWrap = Wrap.Wrap; g.style.paddingTop = 4;
            ShopList.Add(g); return g;
        }

        /// <summary>
        /// Ô món trong túi: tranh 62 viền màu phẩm chất, giá bán 12 dưới ô; mark 1 là chấm đồng xu (món sẽ đi theo nút bán hết), 2 là tam giác
        /// xanh (mạnh hơn đồ đang mặc); đang chọn viền sáng
        /// </summary>
        public Button BagCell(VisualElement grid, Texture2D pic, double q, string price, int mark, bool sel, Action click)
        {
            var b = new Button(click) { text = "" }; Plain(b);
            b.style.width = BAG_W; b.style.alignItems = Align.Center; b.style.marginBottom = 4;
            var o = Pic(pic, q, BAG_PIC, 0.9f, 0);
            if (sel) Bd(o, C("#ffe6a8"), 2);
            if (mark == 2) { var t = GearUi.Tri(true, 12, C("#8fe07a")); Abs(t, null, 3, 3); o.Add(t); }
            else if (mark == 1)
            {
                var d = new VisualElement { pickingMode = PickingMode.Ignore }; Abs(d, null, 3, 3); d.style.width = d.style.height = 12; Radius(d, 6);
                d.style.backgroundColor = C("#e8c46a"); Bd(d, C("#7a4a12"), 2); o.Add(d);
            }
            b.Add(o);
            var l = Lbl(price, 12, "#ffe6a8", true); l.style.whiteSpace = WhiteSpace.NoWrap; l.style.unityTextAlign = TextAnchor.UpperCenter; b.Add(l);
            Press(b); grid.Add(b);
            return b;
        }

        /// <summary>Hàng nút ở đáy quầy (lọc phẩm, bán hết): hiện hàng rồi thêm phần tử</summary>
        public void BarAdd(VisualElement e) { kBar.style.display = DisplayStyle.Flex; kBar.Add(e); }

        /// <summary>Nút lọc phẩm ở đáy tiệm tạp hóa: chữ màu phẩm chất, đang chọn viền màu phẩm</summary>
        public Button FilterBtn(string text, double q, bool on, Action fn)
        {
            var b = new Button(fn) { text = "" }; Plain(b);
            b.style.height = TAB_H; b.style.paddingLeft = b.style.paddingRight = Narrow ? 7 : 9; b.style.marginRight = 5; b.style.justifyContent = Justify.Center;
            b.style.backgroundColor = on ? C("#3a2016") : TAB_BG; Bd(b, on ? Theme.QCol(q) : TAB_BD);
            var l = Lbl(text, 13, Theme.QHex(q), true); l.style.whiteSpace = WhiteSpace.NoWrap; b.Add(l);
            Press(b); return b;
        }

        /// <summary>Nút vàng ở hàng đáy quầy (bán hết): rộng 326 (hẹp 272), cao 56, chữ 14 tối đa hai dòng</summary>
        public Button BarGold(string text, Action fn, bool ok, string icon)
        {
            var b = GoldBtn(text, fn, ok, icon, SELL_H, 14); b.style.width = Narrow ? SELL_W_HEP : SELL_W; b.style.marginLeft = StyleKeyword.Auto; b.style.flexShrink = 1;
            return b;
        }

        /// <summary>Nút vàng có ấn ở đầu trái (chữ chừa trái 54, phải 46, tối đa hai dòng); ok false thì mờ 55% nhưng vẫn bấm được</summary>
        Button GoldBtn(string text, Action fn, bool ok, string icon, float h, int size)
        {
            var b = UiArt.Gold(text, fn, h, size, true);
            b.style.marginLeft = b.style.marginRight = 0; b.style.marginTop = b.style.marginBottom = 0; b.style.minWidth = 0;
            b.style.paddingLeft = 54 * h / GOLD_H; b.style.paddingRight = 46 * h / GOLD_H;
            float s = 40 * h / GOLD_H; var seal = UiIcons.Seal(icon ?? UiIcons.For(text), s); seal.style.position = Position.Absolute; seal.style.left = 12 * h / GOLD_H; seal.style.top = (h - s) / 2;
            b.Add(seal);
            if (!ok) b.style.opacity = Op(0.55f);
            Press(b); return b;
        }

        /* ---------- Thẻ chi tiết ---------- */

        /// <summary>Đầu thẻ: tranh 88 (hẹp 68, dọc 72) viền màu phẩm chất, tên 19 (hẹp 17) màu phẩm chất, dòng phụ 13</summary>
        public void CardHead(Texture2D pic, double q, string title, string sub)
        {
            cardHead.Add(Pic(pic, q, CardPic, 0.92f, 12));
            var t = new VisualElement { pickingMode = PickingMode.Ignore }; t.style.flexGrow = 1; t.style.flexShrink = 1; t.style.minWidth = 0;
            t.Add(Lbl(title, Narrow ? 17 : 19, Theme.QHex(q), true));
            if (!string.IsNullOrEmpty(sub)) t.Add(Lbl(sub, 13, "#bfb4a0"));
            cardHead.Add(t);
        }

        /// <summary>Nơi thêm dòng số liệu của thẻ (cuộn trong thẻ, nút luôn thấy)</summary>
        public VisualElement CardLines => cardScroll.contentContainer;

        /// <summary>Dòng "nhãn … giá trị" của thẻ (nhãn trái, giá trị dồn phải, chữ 14)</summary>
        public void CardKV(string k, string v, string vcol = "#f6ead0")
        {
            var r = new VisualElement { pickingMode = PickingMode.Ignore }; r.style.flexDirection = FlexDirection.Row; r.style.justifyContent = Justify.SpaceBetween; r.style.marginBottom = 2;
            var kl = Lbl(k, 14, "#bfb4a0"); kl.style.flexShrink = 0; kl.style.marginRight = 10; r.Add(kl);
            var vl = Lbl(v, 14, vcol); vl.style.flexShrink = 1; vl.style.unityTextAlign = TextAnchor.UpperRight; r.Add(vl);
            CardLines.Add(r);
        }

        /// <summary>Dòng chữ của thẻ (lời dẫn, lý do đỏ, báo đã mua); foot: đặt ở chân thẻ trên nút (luôn thấy)</summary>
        public Label CardText(string t, string col, int size = 14, bool foot = false)
        {
            var l = Lbl(t, size, col); l.style.marginTop = 4;
            (foot ? cardFoot : CardLines).Add(l); return l;
        }

        /// <summary>Hàng "Mỗi lần mua" kèm nút số lượng 44 × 40 ở chân thẻ (quầy thuốc)</summary>
        public void CardQty(string label, int[] ns, int cur, Action<int> pick)
        {
            var r = new VisualElement { pickingMode = PickingMode.Ignore }; r.style.flexDirection = FlexDirection.Row; r.style.alignItems = Align.Center; r.style.marginTop = 6; r.style.marginBottom = 2;
            r.Add(Lbl(label, 13, "#bfb4a0"));
            var sp = new VisualElement { pickingMode = PickingMode.Ignore }; sp.style.flexGrow = 1; r.Add(sp);
            foreach (var n in ns)
            {
                int k = n; bool on = n == cur;
                var b = new Button(() => pick(k)) { text = "" }; Plain(b);
                b.style.width = QTY_W; b.style.height = QTY_H; b.style.marginLeft = GAP; b.style.alignItems = Align.Center; b.style.justifyContent = Justify.Center;
                b.style.backgroundColor = on ? TAB_ON : TAB_BG; Bd(b, on ? GOLD_BD : TAB_BD);
                b.Add(Lbl(Fmt.Num(n), 15, on ? "#ffe6a8" : "#cdbf9f", true));
                Press(b); r.Add(b);
            }
            cardFoot.Add(r);
        }

        /// <summary>Nút vàng ở đáy thẻ (Mua, Đổi, Bán): cao 64; không mua được thì mờ 55%, chạm vẫn báo lý do</summary>
        public Button CardGold(string text, Action fn, bool ok, string icon = null)
        {
            var b = GoldBtn(text, fn, ok, icon, GOLD_H, 15); b.style.marginTop = 6; b.style.marginLeft = b.style.marginRight = -2;
            cardFoot.Add(b); return b;
        }

        /// <summary>Ấn đặt vào vòng chân dung khi quầy mở mà không có NPC (ấn mua hay bán)</summary>
        public string ShopIcon { get; set; }
    }

    /// <summary>
    /// Một quầy hàng mở trong tấm hội thoại NPC (npc.md mục 3.7). Lớp con dựng nội dung quầy bằng các hàm bày của NpcSheet và giữ nguyên lệnh
    /// mua, bán, điều kiện của bảng cũ; Hud gọi Open lúc mở quầy, Render mỗi lần dữ liệu đổi hay sau một lệnh.
    /// </summary>
    public abstract class SheetShop
    {
        /// <summary>Mã bảng cũ (PanelHost chuyển lời mở bảng này sang tấm): "shop-npc", "shop-doctor", "shop-merchant"</summary>
        public abstract string Id { get; }
        /// <summary>Vai NPC đứng bán (tìm NPC trong map khi quầy được mở từ nơi khác); null là theo NpcShopPanel.NpcId</summary>
        public virtual string Role => null;
        /// <summary>Tên trên phần đầu: n là NPC đứng bán (null nếu không có)</summary>
        public abstract string Title(Game g, NpcDef n);
        /// <summary>Vai trò cạnh tên thay cho Hint của NPC; null là giữ Hint</summary>
        public virtual string Hint(Game g) => null;
        /// <summary>Lời rao của tiệm (NpcTalk); null là tiệm không có lời rao</summary>
        public virtual ShopTalk Talk(Game g) => null;
        /// <summary>Ấn của quầy (vòng chân dung khi không có NPC, nút chính)</summary>
        public virtual string Icon => "mua";
        /// <summary>Hud gắn: dựng lại quầy ngay; đổi lời rao bằng câu theo tình huống trong NpcTalk.SAY_S giây</summary>
        public Action Refresh; public Action<string> Say;
        protected string Msg, Note;
        /// <summary>Thứ thẻ chi tiết đang bày (món đang chọn); đổi thì thẻ cuộn về đầu, giữ nguyên thì thẻ giữ chỗ cuộn khi quầy dựng lại</summary>
        public abstract string CardKey { get; }

        public virtual void Open(Game g) { Msg = null; Note = null; }
        public abstract void Render(Game g, NpcSheet s);

        /// <summary>Chạy một lệnh của Game rồi dựng lại quầy</summary>
        protected Action Act(Action fn) => () => { Msg = null; Note = null; fn(); Refresh?.Invoke(); };
        protected void Fail(string why) { Msg = why; }
        /// <summary>Đổi món đang chọn: xóa câu báo cũ, dựng lại (thẻ về đầu khi CardKey đổi)</summary>
        protected void Pick(Action fn) { Msg = null; Note = null; fn(); Refresh?.Invoke(); }

        /// <summary>Câu báo của lệnh vừa chạy ở chân thẻ: lý do đỏ, đã mua, đã bán xanh</summary>
        protected void Msgs(NpcSheet s)
        {
            if (!string.IsNullOrEmpty(Msg)) s.CardText(Msg, "#ff8a7a", 13, true);
            if (!string.IsNullOrEmpty(Note)) s.CardText(Note, "#8fe07a", 13, true);
        }

        /// <summary>Đứng xa NPC: dòng đỏ ở đầu quầy kèm nút Đi tới (như bảng cũ); trả true khi đứng xa</summary>
        protected bool Far(NpcSheet s, bool near, string text, Action go)
        {
            if (near) return false;
            var r = new VisualElement { pickingMode = PickingMode.Ignore }; r.style.flexDirection = FlexDirection.Row; r.style.alignItems = Align.Center; r.style.flexWrap = Wrap.Wrap; r.style.marginBottom = 6;
            var l = Lbl(text, 13, "#ff8a7a"); l.style.marginRight = 8; r.Add(l);
            if (go != null) r.Add(Btn("Đi tới", go, "#3a2a1a", 13));
            s.ShopTopAdd(r);
            return true;
        }
    }
}
