using System.Collections.Generic;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;
using static LacKiem.Runtime.UI.GiftUi;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Phúc Lợi, mục Quà Online. Hình theo docs/thiet-ke/giao-dien/phuc-loi.md và mockup Art/_Example/phuc-loi/mockup (agent thiết kế,
    /// 19/12/2026); số thưởng và luật ở docs/thiet-ke/phuc-loi.md. Cột tab bên trái (Quà Online và hai tab "Sắp mở"), dòng giờ online,
    /// dải mốc có huy hiệu tranh đặt theo tỉ lệ phút, bốn thẻ có dải lụa tô màu cấp, hàng ô quà, nút vàng; mốc đã nhận thì thẻ tối đi,
    /// nút thành ô "Đã nhận lúc hh:mm" và có ấn son đè lên hàng ô quà. Màn dọc: tab thành hàng ngang, thẻ xếp 2 × 2.
    /// Chỉ đọc state và gọi Game.ClaimOnline, ClaimOnlineAll. Bảng không dựng lại theo g.Rev: Render dựng khung một lần, Frame so
    /// trạng thái rồi chỉ gán lại chữ, màu, độ mờ khi có thay đổi; quầng đập và ấn đóng cũng chạy trong Frame, không cấp phát.
    /// Huy hiệu, nút vàng, ấn son, ô quà, dải lụa dựng bằng hàm chung (Medal, GoldButton, SealOf, MakeCell, RibbonBg) để tab Năng động
    /// (WelfarePanel.NangDong.cs) dùng lại cùng hình; ô quà, nút vàng, cắt 9 mảnh ở GiftUi để bảng Thế Giới dùng chung. Hàng ô quà của
    /// mọi thẻ, khay đặt qua CellFit để luôn nằm gọn trong khung ở mọi cỡ màn.
    /// </summary>
    public sealed partial class WelfarePanel : GearPanelBase
    {
        public override string Id => "welfare";
        public override string Title => "Phúc Lợi";
        public override float Width => Tab == TAB_ND || Tab == TAB_TLT ? ND_W : 1080;
        public override bool Themed => true;
        public override bool SheetFill => true;
        public override bool Dense => true;
        public override bool RenderOnRev => false;
        /// <summary>Dạng tờ là cửa sổ gọn giữa màn (640 × 344 px CSS khi một đơn vị tờ là 0,8 px); màn dọc thì rộng theo màn</summary>
        public override Vector2 SheetBox => Tall ? new Vector2(0, Tab == TAB_ND || Tab == TAB_TLT ? ND_TH : S_TH) : new Vector2(S_W, S_H);

        const float S_W = 800, S_H = 430, S_TH = 690, H = 372;
        /// <summary>Khung máy tính dùng cùng bố cục, mọi số đo và cỡ chữ nhân hệ số này</summary>
        const float K_DESK = 1.25f;
        /// <summary>Số đo chính, đơn vị tờ: ô quà, huy hiệu mốc, nút, cột tab, dải lụa. Chữ nhỏ nhất 12 đơn vị (9,6 px CSS)</summary>
        const float CELL = 46, MEDAL = 72, BTN_H = 38, TAB_W = 108, RIB_W = 34, RIB_H = 74, SEAL = 76;
        /// <summary>Màu cấp của bốn mốc (lục, lam, tím, cam đỏ), cố định, không theo phái</summary>
        static readonly string[] TIER_COL = { "#53e08c", "#4fb2ff", "#bc72ff", "#ff7a45" };
        const string GOLD = Theme.BON, GOLD2 = "#c9953a", OFF = "#5a5a5a", WAIT = "#3a3a3a", SEAL_RED = "#d7261b", NEXT = "#7fdcff";
        /// <summary>Viền ô quà theo loại: kinh nghiệm, linh thạch khóa, linh thạch, hạt giống</summary>
        const string BD_XP = "#2f6a49", BD_LSK = "#4f7c9c", BD_LST = "#9c3f36", BD_SEED = "#8a7a3c";
        /// <summary>Cỡ gốc của tranh 9-slice dải lụa và phần giữ nguyên (px của tranh gốc), giãn dọc; nút vàng ở GiftUi</summary>
        const float RIB_SRC_W = 215, RIB_SRC_H = 544, RIB_TOP = 70, RIB_BOT = 90;
        /// <summary>Chu kỳ đập (giây): huy hiệu chờ nhận, huy hiệu mốc kế tiếp, nút nhận; thời gian ấn son đóng xuống</summary>
        const float T_READY = 1.2f, T_NEXT = 1.6f, T_BTN = 1.4f, T_STAMP = 0.15f;

        /// <summary>Huy hiệu mốc: quầng đập phía sau, tranh huy hiệu, số to và đơn vị nhỏ</summary>
        sealed class MedalEl { public VisualElement Root; public Image Art, Glow; public Label Num, Unit; }

        /// <summary>Các phần tử của một mốc mà Frame cập nhật</summary>
        sealed class Card
        {
            public VisualElement Box, Rib, Top, Cells, XpCell, Seal, Corner; public MedalEl M; public GoldBtn B; public CellFit Fit;
            public Label Xp, Desc;
            public int State = -1, At = -2; public bool Next; public double Left = -1, XpV = -1; public float Stamp = -1;
        }

        Card[] cards;
        VisualElement fill, tabDot;
        Label timeTxt; Button allBtn;
        float k = 1, lastT; int lastPhase = -1, lastReady = -1;
        string sect; double lastSecs = -1; float lastFill = -1;

        float U(float x) => x * k;
        int F(float x) => Mathf.RoundToInt(x * k);

        public override void Render(Game g)
        {
            var c = g.C; Theme.Use(c.Sect); sect = c.Sect;
            bool sheet = Sheet, tall = sheet && Tall; k = sheet ? 1 : K_DESK;
            int n = Welfare.ONLINE.Length; cards = new Card[n]; for (int i = 0; i < n; i++) cards[i] = new Card();
            lastSecs = -1; lastFill = -1; lastPhase = -1; lastReady = -1; lastT = Time.unscaledTime;

            var root = GearUi.El(); root.style.alignItems = Align.Stretch; root.style.flexDirection = tall ? FlexDirection.Column : FlexDirection.Row;
            if ((Tab == TAB_ND && !g.NdOpen) || (Tab == TAB_TLT && !g.TltOpen)) Tab = TAB_ONLINE;
            if (sheet) { root.style.flexGrow = 1; root.style.flexShrink = 1; root.style.minHeight = 0; } else root.style.height = Tab == TAB_ND || Tab == TAB_TLT ? ND_H : U(H);
            root.Add(TabBar(g, tall));
            // Tab Năng động, Tiêu Linh Thạch: khung riêng (WelfarePanel.NangDong.cs, WelfarePanel.TieuLt.cs), Frame của Quà Online thôi chạy
            if (Tab == TAB_ND) { cards = null; fill = null; tltMiles = null; root.Add(NdView(g, sheet, tall)); Body.Add(root); NdFrame(g); return; }
            if (Tab == TAB_TLT) { cards = null; fill = null; ndMiles = null; root.Add(TltView(g, sheet, tall)); Body.Add(root); TltFrame(g); return; }
            ndMiles = null; tltMiles = null;

            var main = GearUi.El(); main.style.flexGrow = 1; main.style.flexShrink = 1; main.style.flexBasis = 0; main.style.minWidth = 0; main.style.minHeight = 0;
            main.style.alignItems = Align.Stretch;
            // Dòng thông tin: giờ online hôm nay (số Oswald đều cột), nút "Nhận hết" khi có từ hai mốc chờ, lời nhắc đổi ngày bên phải
            var head = Row(); head.style.flexShrink = 0; head.style.height = U(24); head.style.marginBottom = U(2);
            var cap = Lbl("Hôm nay đã online:", F(14), Theme.TX2); cap.style.whiteSpace = WhiteSpace.NoWrap; head.Add(cap);
            timeTxt = Lbl("", F(18), "#ffffff", true); timeTxt.style.whiteSpace = WhiteSpace.NoWrap; timeTxt.style.marginLeft = U(6); head.Add(timeTxt);
            allBtn = UseDisp(new Button(ClaimAll) { text = "Nhận hết" });
            allBtn.style.fontSize = F(13); allBtn.style.height = U(22); allBtn.style.marginLeft = U(10); allBtn.style.marginRight = allBtn.style.marginTop = allBtn.style.marginBottom = 0;
            allBtn.style.paddingLeft = allBtn.style.paddingRight = U(10); allBtn.style.paddingTop = allBtn.style.paddingBottom = 0; allBtn.style.flexShrink = 0;
            allBtn.style.backgroundColor = Theme.Col("#e8b54a"); allBtn.style.color = Theme.Col("#2a1a05"); GearUi.Bd(allBtn, Theme.Col("#fff1c2")); Radius(allBtn, U(3));
            allBtn.style.unityTextAlign = TextAnchor.MiddleCenter; allBtn.style.display = DisplayStyle.None; UiIcons.Dress(allBtn, "qua", U(26)); head.Add(allBtn);
            var hint = Lbl(tall ? "Qua 0 giờ tính lại từ đầu." : "Ở trong game đủ giờ thì nhận quà. Qua 0 giờ tính lại từ đầu.", F(12), Theme.TX4);
            hint.style.flexGrow = 1; hint.style.flexShrink = 1; hint.style.flexBasis = 0; hint.style.unityTextAlign = TextAnchor.MiddleRight; hint.style.marginLeft = U(8);
            hint.style.whiteSpace = WhiteSpace.NoWrap; hint.style.overflow = Overflow.Hidden;
            head.Add(hint); main.Add(head);
            main.Add(Track());

            // Thẻ các mốc: một hàng bốn thẻ, màn dọc hai hàng hai thẻ
            int cols = tall ? 2 : n;
            for (int r = 0; r * cols < n; r++)
            {
                var row = GearUi.El(); row.style.flexDirection = FlexDirection.Row; row.style.alignItems = Align.Stretch;
                row.style.flexGrow = 1; row.style.flexShrink = 1; row.style.flexBasis = 0; row.style.minHeight = 0; row.style.marginTop = U(6);
                for (int x = 0; x < cols && r * cols + x < n; x++)
                {
                    var card = BuildCard(r * cols + x);
                    if (x > 0) card.style.marginLeft = U(6);
                    row.Add(card);
                }
                main.Add(row);
            }
            root.Add(main);
            Body.Add(root);
            Frame(g);
        }

        /* =================== Cột tab mục =================== */

        /// <summary>Tab đang mở: Quà Online, Năng động hay Tiêu Linh Thạch (giữ qua các lần mở bảng)</summary>
        public const int TAB_ONLINE = 0, TAB_ND = 1, TAB_TLT = 2;
        public static int Tab;
        VisualElement ndTabDot, tltTabDot;

        /// <summary>
        /// Tab các phúc lợi: cột đứng bên trái, màn dọc là hàng ngang trên cùng. Tab đang chọn nền vàng mờ, viền vàng sẫm, vạch sáng bên
        /// trái; chấm đỏ khi có quà chờ nhận. Quà Online, Năng động (mở từ cấp NangDong.OPEN_LVL), Tiêu Linh Thạch (thế chỗ ô "Sắp mở" cũ,
        /// mở từ cấp TieuLinhThach.OPEN_LVL); tab chưa tới cấp thì hiện ổ khóa và cấp mở, không bấm được.
        /// </summary>
        VisualElement TabBar(Game g, bool row)
        {
            var box = GearUi.El(); box.style.flexShrink = 0;
            if (row) { box.style.flexDirection = FlexDirection.Row; box.style.alignItems = Align.Center; box.style.marginBottom = U(6); }
            else { box.style.width = U(TAB_W); box.style.marginRight = U(8); box.style.paddingRight = U(8); box.style.borderRightWidth = 1; box.style.borderRightColor = Theme.Col(Theme.LINE); }
            for (int i = 0; i < 3; i++)
            {
                bool locked = (i == TAB_ND && !g.NdOpen) || (i == TAB_TLT && !g.TltOpen), on = !locked && i == Tab;
                var b = GearUi.El(); b.style.height = U(36); b.style.flexDirection = FlexDirection.Row; b.style.justifyContent = Justify.Center; b.style.alignItems = Align.Center;
                Radius(b, U(2));
                if (row) { b.style.flexGrow = 1; b.style.flexBasis = 0; if (i > 0) b.style.marginLeft = U(6); } else if (i > 0) b.style.marginTop = U(7);
                if (!locked)
                {
                    // GearUi.El và chữ bên trong không nhận chuột: tab phải bật pickingMode thì Clickable mới nhận được cú bấm
                    b.pickingMode = PickingMode.Position;
                    if (on)
                    {
                        b.style.backgroundColor = Theme.Col(GOLD, 0.14f); GearUi.Bd(b, Theme.Col(GOLD2));
                        var bar = GearUi.El(); Abs(bar, 0, U(6), null, U(6)); bar.style.width = U(3); bar.style.backgroundColor = Theme.Col(GOLD); b.Add(bar);
                    }
                    else { b.style.backgroundColor = Theme.Col("#0d191d"); GearUi.Bd(b, Theme.Col("#2c4048")); }
                    // "Tiêu Linh Thạch" dài hơn hai tên kia: chữ nhỏ hơn một bậc để vừa cột tab
                    var l = Lbl(i == TAB_ONLINE ? "Quà Online" : i == TAB_ND ? "Năng động" : "Tiêu Linh Thạch", F(i == TAB_TLT ? 13 : 15), on ? "#fff6d8" : Theme.TX2, true); l.style.whiteSpace = WhiteSpace.NoWrap; b.Add(l);
                    var dot = GearUi.El(); Abs(dot, null, U(4), U(5)); dot.style.width = dot.style.height = U(8); Radius(dot, U(4));
                    dot.style.backgroundColor = Theme.Col(Theme.NG); dot.style.display = DisplayStyle.None; b.Add(dot);
                    if (i == TAB_ONLINE) tabDot = dot; else if (i == TAB_ND) ndTabDot = dot; else tltTabDot = dot;
                    int k = i; b.AddManipulator(new Clickable(() => { if (Tab == k) return; Tab = k; Host.Refresh(); }));
                }
                else
                {
                    b.style.backgroundColor = Theme.Col("#0d191d"); GearUi.Bd(b, Theme.Col("#1f3036"));
                    var ic = new HudIcon("padlock"); ic.style.width = ic.style.height = U(13); ic.style.marginRight = U(5); ic.Paint(Theme.Col(Theme.TX4), Theme.Col(Theme.TX4)); b.Add(ic);
                    var l = Lbl(i == TAB_ND ? $"Năng động, cấp {Fmt.Num(NangDong.OPEN_LVL)}" : $"Tiêu Linh Thạch, cấp {Fmt.Num(TieuLinhThach.OPEN_LVL)}", F(i == TAB_TLT ? 12 : 13), Theme.TX4); l.style.whiteSpace = WhiteSpace.NoWrap; b.Add(l);
                }
                box.Add(b);
            }
            if (!row) { var note = Lbl("Phúc lợi khác sẽ mở ở các bản sau.", F(12), Theme.TX4); note.style.marginTop = U(8); box.Add(note); }
            return box;
        }

        /* =================== Dải mốc =================== */

        /// <summary>Vị trí của một số phút trên dải, từ 0 tới 1: dải chạy từ 0 tới mốc cuối, mốc cuối ở mép phải</summary>
        static float At(double minutes) => Mathf.Clamp01((float)(minutes / Welfare.ONLINE[Welfare.ONLINE.Length - 1].Minutes));

        /// <summary>Thanh ngang mảnh, phần đã chạy tô vàng có hạt thoi sáng ở đầu; huy hiệu tranh ở từng mốc ghi số phút to và chữ "phút" nhỏ</summary>
        VisualElement Track()
        {
            float d = U(MEDAL), barH = U(5);
            var box = GearUi.El(); box.style.height = d; box.style.flexShrink = 0; box.style.justifyContent = Justify.Center;
            box.style.paddingRight = d / 2 + U(2); box.style.paddingLeft = U(14);
            // Vùng trong: bề rộng của nó là 100% của dải, huy hiệu đặt theo phần trăm rồi lùi nửa bề rộng
            var lane = GearUi.El(); lane.style.height = d; lane.style.justifyContent = Justify.Center;
            var bar = GearUi.El(); bar.style.height = barH; GearUi.Bg(bar, "#0a1013"); GearUi.Bd(bar, Theme.Col("#24363c"));
            fill = GearUi.El(); Abs(fill, 0, 0, null, 0); fill.style.width = Length.Percent(0); fill.style.backgroundColor = Theme.Col(GOLD);
            var tip = GearUi.El(); tip.style.position = Position.Absolute; tip.style.width = tip.style.height = U(9); tip.style.right = -U(4.5f); tip.style.top = (barH - 2 - U(9)) / 2;
            tip.style.backgroundColor = Theme.Col("#fff6cf"); tip.style.rotate = new Rotate(new Angle(45, AngleUnit.Degree)); fill.Add(tip);
            bar.Add(fill); lane.Add(bar);
            for (int i = 0; i < cards.Length; i++)
            {
                var cd = cards[i]; var gift = Welfare.ONLINE[i];
                cd.M = Medal(Fmt.Num(gift.Minutes), "phút", d, F(21), F(12)); var m = cd.M.Root; m.style.position = Position.Absolute;
                m.style.left = Length.Percent(At(gift.Minutes) * 100); m.style.top = 0; m.style.translate = new Translate(Length.Percent(-50), 0);
                lane.Add(m);
            }
            box.Add(lane);
            return box;
        }

        /// <summary>
        /// Một huy hiệu mốc cỡ d: quầng đập phía sau (vàng khi chờ nhận, lam khi là mốc kế tiếp; PaintMedal tô), tranh huy hiệu (thiếu
        /// tranh thì vòng tròn viền vàng), số to và đơn vị nhỏ ở giữa. Khoảng cách trong tính theo d để huy hiệu cỡ nào cũng cùng tỉ lệ
        /// </summary>
        MedalEl Medal(string num, string unit, float d, int numSize, int unitSize)
        {
            var me = new MedalEl(); var art = Piece("moc_huy_hieu"); float q = d / MEDAL;
            var m = GearUi.El(); m.style.width = m.style.height = d; me.Root = m;
            me.Glow = new Image { image = ItemArt.Glow, scaleMode = ScaleMode.StretchToFill, pickingMode = PickingMode.Ignore };
            Abs(me.Glow, -q * 8, -q * 8, -q * 8, -q * 8); me.Glow.style.display = DisplayStyle.None; m.Add(me.Glow);
            me.Art = new Image { image = art, scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore }; Abs(me.Art, 0, 0, 0, 0);
            if (art == null) { Abs(me.Art, q * 10, q * 10, q * 10, q * 10); Radius(me.Art, d); GearUi.Bg(me.Art, "#12343a"); GearUi.Bd(me.Art, Theme.Col(GOLD2), 2); }
            m.Add(me.Art);
            var txt = GearUi.El(); Abs(txt, 0, 0, 0, 0); txt.style.alignItems = Align.Center; txt.style.justifyContent = Justify.Center;
            me.Num = Lbl(num, numSize, "#fff3c9", true); me.Num.style.unityTextAlign = TextAnchor.MiddleCenter; me.Num.style.whiteSpace = WhiteSpace.NoWrap;
            me.Num.style.textShadow = new TextShadow { offset = new Vector2(0, 1.5f), blurRadius = 1, color = Color.black };
            me.Unit = Lbl(unit, unitSize, "#e8d7a6"); me.Unit.style.unityTextAlign = TextAnchor.MiddleCenter; me.Unit.style.marginTop = -q * 9; me.Unit.style.marginBottom = -q * 2;
            txt.Add(me.Num); txt.Add(me.Unit); m.Add(txt);
            return me;
        }

        /// <summary>Tô huy hiệu theo trạng thái: mốc đã tới sáng, chưa tới phủ xám tối; quầng vàng khi chờ nhận, quầng lam khi là mốc kế tiếp</summary>
        static void PaintMedal(MedalEl me, bool reached, bool can, bool next)
        {
            me.Art.tintColor = reached ? Color.white : Theme.Col(OFF);
            me.Num.style.color = Theme.Col(reached ? "#fff3c9" : "#9aa7ab");
            me.Unit.style.color = Theme.Col(reached ? "#e8d7a6" : "#7f8c91");
            me.Glow.style.display = can || next ? DisplayStyle.Flex : DisplayStyle.None;
            me.Glow.tintColor = Theme.Col(can ? GOLD : NEXT);
        }

        /// <summary>Quầng huy hiệu đập: chờ nhận nhanh và đậm, mốc kế tiếp chậm và nhạt</summary>
        static void PulseMedal(MedalEl me, float now, bool can)
        {
            float w = Wave(now, can ? T_READY : T_NEXT), sc = 1 + 0.06f * (1 - w);
            me.Glow.style.opacity = can ? 0.4f + 0.6f * w : 0.3f + 0.5f * w; me.Glow.style.scale = new Scale(new Vector3(sc, sc, 1));
        }

        /* =================== Thẻ một mốc =================== */

        VisualElement BuildCard(int i)
        {
            var cd = cards[i]; var gift = Welfare.ONLINE[i]; string tc = TIER_COL[Mathf.Min(i, TIER_COL.Length - 1)];
            var t = GearUi.El(); t.style.flexGrow = 1; t.style.flexShrink = 1; t.style.flexBasis = 0; t.style.minWidth = 0;
            t.style.alignItems = Align.Stretch; t.style.backgroundColor = Theme.Col("#0c161a"); GearUi.Bd(t, Theme.Mix(Theme.LINE, tc, 0.45f)); Radius(t, U(2));
            t.style.paddingLeft = t.style.paddingRight = U(6); t.style.paddingBottom = U(6);
            cd.Box = t;
            // Góc ngoặc màu cấp ở góc dưới phải
            cd.Corner = GearUi.El(); Abs(cd.Corner, null, null, U(4), U(4)); cd.Corner.style.width = cd.Corner.style.height = U(14);
            cd.Corner.style.borderRightWidth = cd.Corner.style.borderBottomWidth = 1; cd.Corner.style.borderRightColor = cd.Corner.style.borderBottomColor = Theme.Col(tc, 0.6f); t.Add(cd.Corner);

            // Hàng trên: dải lụa ghi tên cấp hai dòng ở góc trên trái, mô tả điều kiện bên phải, vạch sáng màu cấp ở mép trên
            cd.Top = GearUi.El(); cd.Top.style.flexDirection = FlexDirection.Row; cd.Top.style.alignItems = Align.FlexStart; cd.Top.style.flexShrink = 0; cd.Top.style.height = U(RIB_H);
            var rib = GearUi.El(); rib.style.width = U(RIB_W); rib.style.height = U(RIB_H); rib.style.flexShrink = 0; rib.style.marginTop = -1; rib.style.alignItems = Align.Center;
            RibbonBg(rib, tc, U(RIB_W));
            var tier = Lbl("<line-height=78%>" + gift.Tier.Replace(' ', '\n'), F(gift.Tier.IndexOf(' ') > 4 ? 10.5f : 13), "#ffffff", true); tier.style.whiteSpace = WhiteSpace.NoWrap; tier.style.unityTextAlign = TextAnchor.UpperCenter; tier.style.marginTop = U(13);
            tier.style.textShadow = new TextShadow { offset = new Vector2(0, 1), blurRadius = 2, color = new Color(0, 0, 0, 0.9f) };
            rib.Add(tier); cd.Rib = rib; cd.Top.Add(rib);
            var right = GearUi.El(); right.style.flexGrow = 1; right.style.flexShrink = 1; right.style.flexBasis = 0; right.style.marginLeft = U(6); right.style.paddingTop = U(5);
            var line = GearUi.El(); line.style.height = 1; line.style.backgroundColor = Theme.Col(tc, 0.7f); line.style.marginBottom = U(3); right.Add(line);
            cd.Desc = Lbl($"Online đủ <color=#ffffff><b>{Fmt.Num(gift.Minutes)} phút</b></color> sẽ nhận quà", F(13), Theme.TX2); right.Add(cd.Desc);
            cd.Top.Add(right); t.Add(cd.Top);

            // Hàng ô quà căn giữa, tên loại dưới ô; ấn son nằm đè lên vùng này khi đã nhận. Vùng giãn hết phần còn lại của thẻ, CellFit
            // xếp ô vừa vùng đó (thẻ hẹp thì xuống hai hàng hay thu ô), không tràn sang thẻ bên cạnh
            var zone = GearUi.El(); zone.style.flexGrow = 1; zone.style.flexShrink = 1; zone.style.minHeight = 0; zone.style.justifyContent = Justify.Center; zone.style.alignItems = Align.Center;
            cd.Cells = Row(); cd.Cells.style.justifyContent = Justify.Center; cd.Cells.style.alignItems = Align.FlexStart; cd.Cells.style.flexShrink = 0;
            var fit = cd.Fit = new CellFit(zone, cd.Cells) { S = U(CELL), M = U(3), Mb = U(4), NumSize = F(13), Caps = true };
            var xc = Cell(ItemArt.KinhNghiem(true), "xp", "", "Kinh nghiệm", BD_XP, false); cd.XpCell = xc.Root; cd.Xp = xc.Num; fit.Add(xc, "Kinh nghiệm");
            if (gift.LsK > 0) fit.Add(Cell(ItemArt.LinhThachKhoa, null, Short(gift.LsK), "LT khóa", BD_LSK, false), "LT khóa");
            if (gift.LsT > 0) fit.Add(Cell(ItemArt.LinhThach, null, Short(gift.LsT), "Linh thạch", BD_LST, true), "Linh thạch");
            if (gift.Seed != null && gift.SeedN > 0) { string sn = ItemLooks.Goods(gift.Seed)?.Name ?? "Hạt giống"; fit.Add(Cell(ItemArt.Goods(gift.Seed, true), null, Short(gift.SeedN), sn, BD_SEED, false), sn); }
            // Hộp nguyên liệu sự kiện (Hộp Quà Sự Kiện của Sự kiện tháng)
            if (gift.Boxes > 0) { string bn = ItemLooks.Goods(SuKienThang.HOP)?.Name ?? "Hộp sự kiện"; fit.Add(Cell(ItemArt.Goods(SuKienThang.HOP, true), null, Short(gift.Boxes), bn, BD_SEED, false), bn); }
            zone.Add(cd.Cells);
            cd.Seal = SealOf(U(SEAL), F(16));
            zone.Add(cd.Seal);
            t.Add(zone);

            // Nút ở đáy thẻ
            int idx = i;
            cd.B = GoldButton(() => Claim(idx), U(BTN_H), F(15), F(13));
            t.Add(cd.B.Foot);
            return t;
        }

        /// <summary>Nền dải lụa rộng w: tranh thang xám cắt 9 mảnh theo chiều dọc, tô màu cấp; thiếu tranh thì khối màu bo đuôi</summary>
        void RibbonBg(VisualElement rib, string tc, float w)
        {
            var ribTex = Piece("dai_lua");
            if (ribTex != null) { Slice(rib, ribTex, RIB_SRC_W, RIB_SRC_H, RIB_TOP, RIB_BOT, 0, w); rib.style.unityBackgroundImageTintColor = Theme.Col(tc); }
            else { rib.style.backgroundColor = Theme.Col(tc); rib.style.borderBottomLeftRadius = rib.style.borderBottomRightRadius = U(8); }
        }

        /// <summary>Ấn son "Đã Nhận" cỡ sd đè giữa vùng cha, nghiêng −14°; ẩn cho tới khi mốc đã nhận</summary>
        VisualElement SealOf(float sd, int fontSize)
        {
            var seal = GearUi.El(); seal.style.position = Position.Absolute; seal.style.width = seal.style.height = sd; seal.style.left = Length.Percent(50); seal.style.top = Length.Percent(50);
            seal.style.translate = new Translate(Length.Percent(-50), Length.Percent(-50)); seal.style.rotate = new Rotate(new Angle(-14, AngleUnit.Degree));
            seal.style.alignItems = Align.Center; seal.style.justifyContent = Justify.Center; seal.style.display = DisplayStyle.None;
            var sealTex = Piece("an_son");
            if (sealTex != null) { seal.style.backgroundImage = new StyleBackground(sealTex); seal.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit; }
            else { Radius(seal, sd); GearUi.Bd(seal, Theme.Col(SEAL_RED), 3); }
            var sealTxt = Lbl("<line-height=76%>Đã\nNhận", fontSize, SEAL_RED, true); sealTxt.style.unityTextAlign = TextAnchor.MiddleCenter; sealTxt.style.marginTop = U(4); seal.Add(sealTxt);
            return seal;
        }

        /// <summary>
        /// Nút vàng cao bh: tranh nút vàng cắt 9 mảnh theo chiều ngang, chữ và màu theo trạng thái (PaintBtn); quầng vàng đập phía sau khi
        /// chờ nhận; ô tối có dấu tích thay nút khi đã nhận. Foot là khung ngoài để đặt vào thẻ
        /// </summary>
        GoldBtn GoldButton(System.Action click, float bh, int textSize, int doneSize) => GiftUi.GoldButton(click, bh, textSize, doneSize, k);

        /// <summary>Tô nút theo trạng thái: vàng sáng có quầng khi chờ nhận, phủ xám tối khi còn chờ; đã nhận thì thay bằng ô tối</summary>
        static void PaintBtn(GoldBtn b, bool can, bool done)
        {
            b.Btn.style.display = done ? DisplayStyle.None : DisplayStyle.Flex; b.Done.style.display = done ? DisplayStyle.Flex : DisplayStyle.None;
            b.Btn.SetEnabled(can); b.Btn.style.opacity = 1;
            b.Bg.style.unityBackgroundImageTintColor = can ? Color.white : Theme.Col(WAIT);
            if (!b.Art) b.Bg.style.backgroundColor = Theme.Col(can ? "#e8b54a" : "#1a2327");
            b.Glow.style.display = can ? DisplayStyle.Flex : DisplayStyle.None;
            b.Text.style.color = Theme.Col(can ? "#3a2306" : Theme.TX2);
            if (can) b.Text.text = "Nhận thưởng";
        }

        /// <summary>Ấn son đóng xuống: phóng từ 1,6 về 1 trong T_STAMP giây; xong thì stamp về −1</summary>
        static void StampStep(VisualElement seal, ref float stamp, float dt)
        {
            stamp += dt; float u = Mathf.Clamp01(stamp / T_STAMP), sc = Mathf.Lerp(1.6f, 1, u * u);
            seal.style.scale = new Scale(new Vector3(sc, sc, 1)); seal.style.opacity = Mathf.Lerp(0.3f, 1, u);
            if (u >= 1) stamp = -1;
        }

        /// <summary>Quầng đỏ mờ trong ô linh thạch (không khóa)</summary>
        static readonly Color GLOW_LST = new Color(1, 0.35f, 0.27f, 0.45f);

        /// <summary>Một ô quà của Quà Online (MakeCell với cỡ, viền, chữ của thẻ Quà Online; cỡ thật do CellFit đặt)</summary>
        CellEl Cell(Texture2D tex, string kind, string amount, string name, string bd, bool glow) =>
            MakeCell(tex, kind, amount, name, bd, glow ? GLOW_LST : (Color?)null, 1, U(CELL), F(13), F(12));

        /// <summary>
        /// Một ô quà cỡ s: ô vuông nền tối viền theo loại (dày bw), quầng mờ bên trong nếu có, tranh ở giữa, số lượng góc dưới phải chữ
        /// Oswald Bold viền đen, tên loại dưới ô. Thiếu tranh thì vẽ hình tạm theo kind hoặc ô màu
        /// </summary>
        CellEl MakeCell(Texture2D tex, string kind, string amount, string name, string bd, Color? glow, float bw, float s, int numSize, int capSize) =>
            GiftUi.MakeCell(tex, kind, amount, name, bd, glow, bw, s, numSize, capSize, k);

        /* =================== Lưới ô quà tự khớp khung =================== */

        /// <summary>Ô còn ít nhất phần này của cỡ gốc thì nhận cách xếp đó, không xuống thêm hàng; khay quà tab Ngày (cao theo nội dung) giữ một hàng tới FIT_ROW</summary>
        const float FIT_OK = 0.85f, FIT_ROW = 0.7f;
        /// <summary>Lưới có chữ dưới ô được giãn bước ô tới chừng này lần cỡ ô (cộng lề) khi vùng còn rộng, để tên ít phải xuống dòng</summary>
        const float FIT_SPREAD = 1.6f;
        /// <summary>Khoảng trống tối thiểu giữa chữ dưới hai ô cạnh nhau (đơn vị giao diện)</summary>
        const float CAP_GAP = 6;

        /// <summary>
        /// Lưới ô quà tự khớp vùng chứa (26/12/2026: hàng ô từng tràn khỏi thẻ, đè sang thẻ bên cạnh, chữ dưới ô đè lên nhau). Mỗi khi vùng
        /// chứa đổi cỡ, số ô đang hiện đổi hay vừa dựng ô mới, lưới thử từ một hàng trở đi và lấy cách xếp ít hàng nhất mà ô còn ít nhất Ok lần
        /// cỡ gốc (không cách nào đạt thì lấy cách cho ô to nhất), chia đều số ô mỗi hàng, rồi đặt cỡ ô, cỡ số và bề ngang lưới để flex-wrap
        /// xuống dòng đúng số cột. Lưới có chữ dưới ô giãn bước ô theo bề ngang còn dư (tới FIT_SPREAD lần cỡ ô); chữ dưới ô ngắt dòng bằng tay
        /// trong một bước trừ CAP_GAP, tối đa hai dòng, dài hơn thì cắt bằng dấu ba chấm, nên không đè chữ ô bên (ngắt bằng tay vì để Yoga tự
        /// gói thì tên vừa sát bề ngang có lúc đo một dòng mà vẽ hai dòng, mất dòng sau); số lượng dài hơn ô thì thu cỡ chữ cho vừa ô.
        /// Box phải có cỡ do khung quyết định (giãn theo thẻ), không do ô; FreeH là vùng cao theo nội dung, chỉ bề ngang bị giới hạn.
        /// </summary>
        sealed class CellFit
        {
            /// <summary>Vùng chứa để đo, lưới ô (hàng flex-wrap)</summary>
            public readonly VisualElement Box, Grid;
            /// <summary>Cỡ ô gốc, lề tối thiểu hai bên mỗi ô, lề dưới mỗi ô, dư thêm bề ngang lưới, tỉ lệ chấp nhận; cỡ số gốc; có chữ dưới ô; cao theo nội dung</summary>
            public float S, M, Mb, Slack = GRID_SLACK, Ok = FIT_OK; public int NumSize; public bool Caps, FreeH;

            sealed class Item { public CellEl C; public string Name; public bool KeepNum; public float W1 = -1; }
            readonly List<Item> items = new List<Item>();
            readonly List<Item> shown = new List<Item>();
            float lastW = -1, lastH = -1, lineH = -1, capTop; int lastN = -1;
            /// <summary>Có ô mới chưa qua lượt bố cục đầu tiên: chưa đo chữ được, chờ GeometryChanged của ô hay của lưới</summary>
            bool pending;

            public CellFit(VisualElement box, VisualElement grid)
            {
                Box = box; Grid = grid;
                Box.RegisterCallback<GeometryChangedEvent>(_ => Run(false));
                WaitLayout(Grid);
            }

            /// <summary>Bỏ hết ô (dựng lại hàng ô của mốc khác)</summary>
            public void Clear() { items.Clear(); Grid.Clear(); lastN = -1; pending = false; WaitLayout(Grid); }

            /// <summary>Thêm một ô vào lưới; name là tên đầy đủ dưới ô; keepNum giữ cỡ chữ số riêng của ô (ô nguyên khí "Chưa mở")</summary>
            public void Add(CellEl c, string name, bool keepNum = false)
            {
                items.Add(new Item { C = c, Name = name ?? "", KeepNum = keepNum }); Grid.Add(c.Root); lastN = -1; pending = true;
                WaitLayout(c.Root);
            }

            /// <summary>Lượt bố cục đầu tiên của phần tử thì xếp lại (một lần)</summary>
            void WaitLayout(VisualElement e)
            {
                EventCallback<GeometryChangedEvent> once = null;
                once = _ => { e.UnregisterCallback(once); if (pending || lastN < 0) { pending = false; Run(true); } };
                e.RegisterCallback(once);
            }

            /// <summary>Xếp lại; force bỏ qua so cỡ cũ (đổi số ô đang hiện)</summary>
            public void Run(bool force)
            {
                if (pending || Box.panel == null) return;
                var r = Box.contentRect; float W = r.width, H = FreeH ? float.PositiveInfinity : r.height;
                if (!(W > 1) || !(H > 1)) return;
                shown.Clear(); foreach (var it in items) if (it.C.Root.style.display != DisplayStyle.None) shown.Add(it);
                int n = shown.Count; if (n == 0) return;
                if (!force && n == lastN && Mathf.Abs(W - lastW) < 0.5f && (FreeH || Mathf.Abs(H - lastH) < 0.5f)) return;
                lastW = W; lastH = H; lastN = n;
                if (Caps) Measure();
                float best = -1; int cols = n;
                for (int c = n; c >= 1; c--)
                {
                    float s = SizeFor(c, W, H);
                    if (s >= S * Ok) { best = s; cols = c; break; }
                    if (s > best + 0.01f) { best = s; cols = c; }
                }
                // Chia đều các hàng: 10 ô tám cột thành hai hàng năm ô; ít cột hơn mà cùng số hàng thì ô không nhỏ đi
                int rows = (n + cols - 1) / cols, even = (n + rows - 1) / rows;
                if (even < cols) { float s2 = SizeFor(even, W, H); if (s2 >= best - 0.01f) { best = s2; cols = even; } }
                Apply(cols, Mathf.Max(8, Mathf.Floor(best)), W);
            }

            /// <summary>Dư bề ngang của lưới cols cột: mỗi ô làm tròn theo điểm ảnh lệch tới gần một đơn vị, thiếu thì ô cuối hàng bị đẩy xuống dòng</summary>
            float Slk(int cols) => Slack + cols;

            /// <summary>Bước ô (cỡ ô cộng hai lề): không chữ thì sát nhau; có chữ thì giãn theo bề ngang còn dư, tới FIT_SPREAD lần cỡ ô</summary>
            float Pitch(int cols, float s, float W) =>
                Caps ? Mathf.Max(s + 2 * M, Mathf.Min((W - Slk(cols)) / cols, s * FIT_SPREAD + 2 * M)) : s + 2 * M;

            /// <summary>Cỡ ô lớn nhất khi xếp cols cột: vừa bề ngang, và (vùng có trần cao) tổng các hàng ô cộng chữ dưới ô vừa chiều cao</summary>
            float SizeFor(int cols, float W, float H)
            {
                float s = Mathf.Min(S, (W - Slk(cols)) / cols - 2 * M);
                if (FreeH) return s;
                int rows = (shown.Count + cols - 1) / cols;
                // Chữ dưới ô xuống dòng nhiều hơn khi ô nhỏ đi: lặp vài lượt tới khi cỡ ô đứng yên
                for (int pass = 0; pass < 4; pass++)
                {
                    float sh = (H - (Caps ? CapSum(cols, Pitch(cols, s, W) - CAP_GAP) : 0)) / rows - Mb;
                    if (sh >= s - 0.25f) break;
                    s = sh;
                }
                return s;
            }

            /// <summary>Tổng chiều cao chữ dưới ô (dòng rộng tối đa w) của mọi hàng: mỗi hàng cao bằng tên nhiều dòng nhất trong hàng (một hay hai dòng)</summary>
            float CapSum(int cols, float w)
            {
                float sum = 0;
                for (int i = 0; i < shown.Count; i += cols)
                {
                    int lines = 0;
                    for (int j = i; j < i + cols && j < shown.Count; j++)
                        if (shown[j].C.Cap.style.display != DisplayStyle.None) lines = Mathf.Max(lines, shown[j].W1 >= 0 && shown[j].W1 <= w + 0.5f ? 1 : 2);
                    if (lines > 0) sum += lines * lineH + capTop;
                }
                return sum;
            }

            /// <summary>Đo một lần: chiều cao một dòng chữ dưới ô và bề ngang một dòng của từng tên</summary>
            void Measure()
            {
                foreach (var it in shown)
                {
                    var cap = it.C.Cap;
                    if (lineH < 0)
                    {
                        float lh = cap.MeasureTextSize("Ậg", 0, VisualElement.MeasureMode.Undefined, 0, VisualElement.MeasureMode.Undefined).y;
                        if (lh > 0) { lineH = lh; capTop = cap.resolvedStyle.marginTop; if (float.IsNaN(capTop)) capTop = 0; }
                    }
                    if (it.W1 < 0 && it.Name.Length > 0)
                    {
                        float w1 = cap.MeasureTextSize(it.Name, 0, VisualElement.MeasureMode.Undefined, 0, VisualElement.MeasureMode.Undefined).x;
                        if (w1 > 0) it.W1 = w1;
                    }
                }
                if (lineH < 0) lineH = NumSize * 1.4f;
            }

            void Apply(int cols, float s, float W)
            {
                float p = Pitch(cols, s, W), capW = p - 2, m = (p - s) / 2;
                Grid.style.flexWrap = Wrap.Wrap; Grid.style.justifyContent = Justify.Center; Grid.style.width = cols * p + Slk(cols);
                // Ô nhỏ đi thì số trên ô nhỏ theo (không dưới 10)
                int fs = Mathf.Clamp(Mathf.RoundToInt(NumSize * s / S + 1), Mathf.Min(10, NumSize), NumSize);
                foreach (var it in items)
                {
                    var c = it.C;
                    c.Root.style.width = s; c.Root.style.marginLeft = c.Root.style.marginRight = m; c.Root.style.marginBottom = Mb;
                    c.Frame.style.width = c.Frame.style.height = s;
                    if (!it.KeepNum) c.Num.style.fontSize = NumFit(c.Num, fs, s - 3);
                    if (!Caps || c.Cap.style.display == DisplayStyle.None) continue;
                    // Chữ dưới ô rộng một bước ô (chừa 1 mỗi bên), canh giữa ô; dòng đã ngắt sẵn nên không để Yoga tự gói
                    c.Cap.style.whiteSpace = WhiteSpace.NoWrap; c.Cap.style.width = capW; c.Cap.style.marginLeft = c.Cap.style.marginRight = (s - capW) / 2;
                    c.Cap.text = Wrap2(c.Cap, it, p - CAP_GAP);
                }
            }

            /// <summary>
            /// Ngắt tên thành tối đa hai dòng, mỗi dòng rộng không quá w: vừa một dòng thì giữ nguyên; không thì dòng đầu lấy nhiều từ nhất vừa
            /// w, phần còn lại xuống dòng hai; dòng nào vẫn dài (một từ quá dài, hay phần còn lại quá dài) thì cắt chữ cuối, thêm dấu ba chấm
            /// </summary>
            static string Wrap2(Label cap, Item it, float w)
            {
                string full = it.Name;
                if (it.W1 >= 0 && it.W1 <= w) return full;
                var words = full.Split(' ');
                string l1 = words[0]; int k = 1;
                while (k < words.Length && Width(cap, l1 + " " + words[k]) <= w) { l1 += " " + words[k]; k++; }
                if (Width(cap, l1) > w) l1 = Cut(cap, l1, w);
                if (k >= words.Length) return l1;
                string l2 = string.Join(" ", words, k, words.Length - k);
                if (Width(cap, l2) > w) l2 = Cut(cap, l2, w);
                return l1 + "\n" + l2;
            }

            /// <summary>Cắt bớt chữ cuối và thêm dấu ba chấm tới khi vừa bề ngang w</summary>
            static string Cut(Label cap, string t, float w)
            {
                for (int i = t.Length - 1; i > 0; i--) { string c = t.Substring(0, i).TrimEnd() + "…"; if (Width(cap, c) <= w) return c; }
                return "…";
            }

            /// <summary>Bề ngang một dòng chữ theo font, cỡ chữ đang dùng của nhãn</summary>
            static float Width(Label cap, string t) =>
                cap.MeasureTextSize(t, 0, VisualElement.MeasureMode.Undefined, 0, VisualElement.MeasureMode.Undefined).x;

            /// <summary>Cỡ chữ số lượng để số nằm trong bề ngang room của ô (số kinh nghiệm dài như "244.000" trên ô nhỏ); không dưới 9</summary>
            static int NumFit(Label num, int fs, float room)
            {
                string t = num.text; float f0 = num.resolvedStyle.fontSize;
                if (string.IsNullOrEmpty(t) || !(f0 > 0)) return fs;
                float w = num.MeasureTextSize(t, 0, VisualElement.MeasureMode.Undefined, 0, VisualElement.MeasureMode.Undefined).x * fs / f0;
                return w > room && w > 0 ? Mathf.Max(9, Mathf.FloorToInt(fs * room / w)) : fs;
            }

        }

        /// <summary>Bấm "Nhận thưởng": tắt nút ngay để không bấm hai lần; nhận được thì ấn son đóng xuống</summary>
        void Claim(int i)
        {
            var g = App != null ? App.G : null; if (g == null || cards == null) return;
            cards[i].B.Btn.SetEnabled(false);
            if (g.ClaimOnline(i)) { cards[i].Stamp = 0; Frame(g); }
        }

        void ClaimAll()
        {
            var g = App != null ? App.G : null; if (g == null || cards == null) return;
            allBtn.SetEnabled(false);
            for (int i = 0; i < cards.Length; i++) if (g.WelfareState(i) == Welfare.READY) cards[i].Stamp = 0;
            if (g.ClaimOnlineAll() > 0) Frame(g);
            allBtn.SetEnabled(true);
        }

        /* =================== Cập nhật mỗi khung =================== */

        /// <summary>Đồng hồ mm:ss (từ một giờ thì h:mm:ss), chữ số đều cột để không giật khi đếm</summary>
        static string Clock(double secs)
        {
            int s = (int)System.Math.Floor(System.Math.Max(0, secs)), h = s / 3600, m = s % 3600 / 60;
            return Ui.Mono(h > 0 ? $"{h}:{m:00}:{s % 60:00}" : $"{m:00}:{s % 60:00}");
        }

        /// <summary>Đập chậm theo chu kỳ T: trả 1 ở đỉnh, 0 ở đáy</summary>
        static float Wave(float t, float T) => 0.5f + 0.5f * Mathf.Cos(t / T * Mathf.PI * 2);

        public override void Frame(Game g)
        {
            if (Tab == TAB_ND) { NdFrame(g); return; }
            if (Tab == TAB_TLT) { TltFrame(g); return; }
            if (cards == null || fill == null) return;
            Dot(ndTabDot, g.NdReady() > 0); Dot(tltTabDot, g.TltReady() > 0);
            // Đổi phái thì màu nhấn đổi: dựng lại khung (hiếm khi xảy ra lúc bảng đang mở)
            if (g.C.Sect != sect) { Host.Refresh(); return; }
            float now = Time.unscaledTime, dt = Mathf.Clamp(now - lastT, 0, 0.1f); lastT = now;
            double secs = g.OnlineToday(), whole = System.Math.Floor(secs);
            if (whole != lastSecs) { lastSecs = whole; timeTxt.text = Clock(secs); }
            float f = Mathf.Round(At(secs / 60) * 1000) / 10;
            if (f != lastFill) { lastFill = f; fill.style.width = Length.Percent(f); }

            int next = -1, ready = 0;
            for (int i = 0; i < cards.Length; i++)
            {
                int st = g.WelfareState(i);
                if (st == Welfare.LOCKED && next < 0) next = i;
                if (st == Welfare.READY) ready++;
            }
            if (ready != lastReady)
            {
                lastReady = ready;
                tabDot.style.display = ready > 0 ? DisplayStyle.Flex : DisplayStyle.None;
                allBtn.style.display = ready >= 2 ? DisplayStyle.Flex : DisplayStyle.None;
            }
            // Quầng đập cập nhật 16 lần mỗi giây là đủ mượt; ấn son đang đóng thì chạy từng khung
            int phase = (int)(now * 16); bool beat = phase != lastPhase; lastPhase = phase;
            for (int i = 0; i < cards.Length; i++)
            {
                var cd = cards[i]; var gift = Welfare.ONLINE[i]; int st = g.WelfareState(i); bool nx = i == next;
                double left = st == Welfare.LOCKED ? System.Math.Ceiling(gift.Minutes * 60 - secs) : 0, xp = g.OnlineXp(i);
                if (xp != cd.XpV)
                {
                    cd.XpV = xp; cd.Xp.text = Short(xp);
                    // Cấp tối đa không có kinh nghiệm: ẩn ô, xếp lại hàng ô
                    cd.XpCell.style.display = xp > 0 ? DisplayStyle.Flex : DisplayStyle.None; cd.Fit.Run(true);
                }
                if (st != cd.State || nx != cd.Next)
                {
                    cd.State = st; cd.Next = nx; cd.Left = -1; cd.At = -2;
                    bool reached = st != Welfare.LOCKED, can = st == Welfare.READY, done = st == Welfare.CLAIMED;
                    PaintMedal(cd.M, reached, can, nx);
                    // Thẻ đã nhận: mọi thứ trừ ấn son tối đi, nhạt màu
                    float dim = done ? 0.5f : 1;
                    cd.Top.style.opacity = dim; cd.Cells.style.opacity = done ? 0.42f : 1; cd.Corner.style.opacity = dim;
                    cd.Box.style.backgroundColor = Theme.Col(done ? "#091013" : "#0c161a");
                    cd.Seal.style.display = done ? DisplayStyle.Flex : DisplayStyle.None;
                    if (!done || cd.Stamp < 0) { cd.Seal.style.scale = new Scale(Vector3.one); cd.Seal.style.opacity = 1; }
                    // Nút: vàng sáng khi chờ nhận, phủ xám tối khi còn chờ giờ; đã nhận thì thay bằng ô tối
                    PaintBtn(cd.B, can, done);
                    beat = true;
                }
                if (st == Welfare.LOCKED && left != cd.Left) { cd.Left = left; cd.B.Text.text = "Còn <color=#ffffff>" + Clock(left) + "</color>"; }
                if (st == Welfare.CLAIMED)
                {
                    int at = g.OnlineClaimedAt(i);
                    if (at != cd.At) { cd.At = at; cd.B.DoneText.text = at < 0 ? "Đã nhận" : $"Đã nhận lúc {at / 60:00}:{at % 60:00}"; }
                    if (cd.Stamp >= 0) StampStep(cd.Seal, ref cd.Stamp, dt);
                }
                else cd.Stamp = -1;
                if (beat)
                {
                    if (st == Welfare.READY) { PulseMedal(cd.M, now, true); cd.B.Glow.style.opacity = 0.35f + 0.65f * Wave(now, T_BTN); }
                    else if (nx) PulseMedal(cd.M, now, false);
                }
            }
        }
    }
}
