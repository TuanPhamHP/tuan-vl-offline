using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;
using static LacKiem.Runtime.UI.GiftUi;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Phúc Lợi, tab Tiêu Linh Thạch (thiết kế ở docs/thiet-ke/phuc-loi.md mục 8 và giao-dien/phuc-loi.md mục 6c; luật, mốc ở
    /// Data/TieuLinhThach.cs, lõi Sim/Game.TieuLinhThach.cs). Dựng theo khuôn tab Năng động, không có tranh mới: đầu khung là hai nút Mỗi
    /// ngày, Tháng, số linh thạch đã tiêu, đồng hồ tới giờ làm mới và nút mở Ngự Các; dải mốc huy hiệu cách đều có phần vàng nội suy làm
    /// thanh tiến độ. Tab Mỗi ngày có sáu thẻ dưới sáu huy hiệu (màn dọc sáu hàng như tab Tuần); tab Tháng có khay quà của mốc đang chọn
    /// (chạm huy hiệu để đổi) và kệ thú cưỡi hiếm hai nhóm, chạm thú để xem thẻ và chọn. Chỉ đọc state và gọi Game.TltClaim; TltFrame so
    /// trạng thái rồi gán lại chữ, màu như NdFrame.
    /// </summary>
    public sealed partial class WelfarePanel
    {
        /// <summary>Đang xem tab con Tháng (giữ qua các lần mở bảng)</summary>
        public static bool TltMonth;
        /// <summary>DevShot: mốc tháng chọn sẵn khi mở bảng (-1 là tự chọn như người chơi mở)</summary>
        public static int TltDevSel = -1;

        /// <summary>
        /// Màu cấp mười mốc ngày (sáu màu tab Tuần của Năng động, hai mốc vạn thêm hồng đào, đỏ son, 5 vạn và 10 vạn tím hoa cà, lam băng), mười ba
        /// mốc tháng: hồng đào và đỏ son cho hai mốc thú cưỡi, ba mốc chục vạn tím hoa cà, lam băng, vàng kim nhạt, 150 và 300 vạn cam hổ phách, hồng sen
        /// </summary>
        static readonly string[] TLT_DAY_COL = { "#b9b5cf", "#53e08c", "#4fb2ff", "#bc72ff", "#ff7a45", "#ffc94d", "#ff6fb5", "#ff4d4d", "#d36bff", "#4de3ff" };
        static readonly string[] TLT_MONTH_COL = { "#b9b5cf", "#53e08c", "#4fb2ff", "#bc72ff", "#ff7a45", "#ffc94d", "#ff6fb5", "#ff4d4d", "#d36bff", "#4de3ff", "#ffe98a", "#ffa03a", "#ff3df0" };
        /// <summary>Viền ô thú cưỡi, chữ "Đã có" trên ô thú</summary>
        const string BD_MOUNT = "#c9953a", TLT_HAVE = "#9fb0b6";

        /// <summary>Một ô trên kệ thú cưỡi: con thú, mốc của nhóm, khung ô, dấu "Đã có"; trạng thái đã tô (0 chọn được, 1 đang chọn, 2 đã có)</summary>
        sealed class TltMountEl { public MountDef D; public int Mile; public VisualElement Cell, Have; public int State = -1; }

        NdMile[] tltMiles; NdBox[] tltBoxes; NdBox tltTray; TltMountEl[] tltShelf; VisualElement[] tltGroups;
        VisualElement tltFill, tltDotDay, tltDotMonth, tltConfirm; Label tltSpent, tltLeft, tltClock;
        double tltShown = -1; int tltSel = -1, tltClockSec = -1, tltGroupSel = -2; float tltLast, tltShelfNext;
        /// <summary>Thú đang chọn theo mốc tháng (chỉ số mốc), giữ qua Host.Refresh(); mở lại bảng thì bỏ</summary>
        readonly string[] tltPick = new string[TieuLinhThach.MONTH.Length];
        /// <summary>Hai mốc tháng có thú cưỡi hiếm (Kỳ Thú, Thần Thú) theo thứ tự trong bảng; từ 02/01/2027 không còn là hai mốc cuối</summary>
        static readonly int[] TLT_MOUNT_MILES = MountMiles();
        static int[] MountMiles() { var r = new System.Collections.Generic.List<int>(); for (int i = 0; i < TieuLinhThach.MONTH.Length; i++) if (TieuLinhThach.MONTH[i].Mounts != null) r.Add(i); return r.ToArray(); }
        /// <summary>Vùng cuộn ngang của dải mốc tab Tháng (mũi nhọn của khay theo chỗ cuộn); null ở tab Mỗi ngày</summary>
        ScrollView tltHs;

        VisualElement TltView(Game g, bool sheet, bool tall)
        {
            var d = nd = !sheet ? ND_DESK : tall ? ND_PORT : ND_LAND; bool month = TltMonth;
            var gifts = TieuLinhThach.Of(month); int n = gifts.Length;
            tltShown = -1; tltClockSec = -1; tltGroupSel = -2; tltLast = Time.unscaledTime; tltShelfNext = 0; lastPhase = -1;
            ndTip = ndScrim = null; tltFill = null; tltTray = null; tltBoxes = null; tltShelf = null; tltGroups = null; tltConfirm = null; tltHs = null;
            var main = GearUi.El(); main.style.flexGrow = 1; main.style.flexShrink = 1; main.style.flexBasis = 0; main.style.minWidth = 0; main.style.minHeight = 0;
            ndRoot = main;

            // Đầu khung: hai nút Mỗi ngày, Tháng; "Hôm nay đã tiêu 1.250" kèm icon linh thạch đỏ và dấu hỏi giải thích; đồng hồ làm mới và nút
            // Ngự Các bên phải (màn dọc xuống hàng thứ hai)
            var head = Row(); head.style.flexShrink = 0;
            var seg = Row(); seg.style.flexShrink = 0; GearUi.Bg(seg, "#0a1215"); GearUi.Bd(seg, Theme.Col(GOLD2));
            tltDotDay = TltSeg(seg, "Mỗi ngày", false); tltDotMonth = TltSeg(seg, "Tháng", true);
            head.Add(seg);
            var c1 = Lbl(month ? "Tháng này đã tiêu" : "Hôm nay đã tiêu", d.FBase, Theme.TX2); c1.style.whiteSpace = WhiteSpace.NoWrap; c1.style.marginLeft = d.Body + 4; head.Add(c1);
            tltSpent = Lbl("", d.FBig, "#ffffff", true); tltSpent.style.whiteSpace = WhiteSpace.NoWrap; tltSpent.style.marginLeft = 5; tltSpent.style.marginRight = 3; head.Add(tltSpent);
            var lt = new Image { image = ItemArt.LinhThach, scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore };
            lt.style.width = lt.style.height = d.FBig + 2; lt.style.flexShrink = 0; head.Add(lt);
            var help = GearUi.El(); help.pickingMode = PickingMode.Position; help.style.width = help.style.height = d.FBase + 6; help.style.marginLeft = 6; help.style.flexShrink = 0;
            Radius(help, (d.FBase + 6) / 2f); GearUi.Bd(help, Theme.Col(GOLD2)); help.style.alignItems = Align.Center; help.style.justifyContent = Justify.Center;
            var hq = Lbl("?", d.FSmall, GOLD, true); hq.style.unityTextAlign = TextAnchor.MiddleCenter; help.Add(hq);
            help.AddManipulator(new Clickable(() => TltHelp(help))); head.Add(help);
            var gap = GearUi.El(); gap.style.flexGrow = 1; gap.style.minWidth = 6; head.Add(gap);
            tltClock = Lbl("", d.FHint + 1, "#93a3ab"); tltClock.style.whiteSpace = WhiteSpace.NoWrap; tltClock.style.marginRight = 8;
            var shop = Btn("Ngự Các", TltOpenShop, "#3a2a1a", d.FSmall + 1); shop.style.flexShrink = 0; shop.style.marginTop = shop.style.marginBottom = 0;
            if (!tall) { head.Add(tltClock); head.Add(shop); main.Add(head); }
            else
            {
                main.Add(head);
                var r2 = Row(); r2.style.flexShrink = 0; r2.style.marginTop = d.Body; tltClock.style.flexGrow = 1; r2.Add(tltClock); r2.Add(shop); main.Add(r2);
            }

            // Mốc tháng đang chọn: lúc mở bảng là mốc chờ nhận đầu tiên, không có thì mốc kế tiếp, hết thì mốc cuối; giữ qua Host.Refresh()
            if (month && (tltSel < 0 || tltSel >= n))
            {
                tltSel = -1;
                for (int i = 0; i < n && tltSel < 0; i++) if (g.TltState(true, i) == TieuLinhThach.READY) tltSel = i;
                for (int i = 0; i < n && tltSel < 0; i++) if (g.TltState(true, i) == TieuLinhThach.LOCKED) tltSel = i;
                if (tltSel < 0) tltSel = n - 1;
            }

            tltMiles = new NdMile[n];
            if (!month && tall)
            {
                // Màn dọc tab Mỗi ngày: sáu hàng như tab Tuần màn dọc, huy hiệu đầu hàng, vạch dọc vàng nối các mốc đã đạt là thanh tiến độ
                tltBoxes = new NdBox[n];
                tltLeft = TltLeftEl(); main.Add(tltLeft);
                var sc = NdScroll(); sc.style.marginTop = d.Body;
                for (int i = 0; i < n; i++) { var r = TltCard(g, gifts[i], i, true); if (i > 0) r.style.marginTop = WEEK_ROW_GAP; sc.Add(r); }
                main.Add(sc);
                return main;
            }
            // Màn dọc tab Tháng: tám huy hiệu một khung nhìn nên thu nhỏ huy hiệu cho vừa bề ngang
            float med = month && tall ? Mathf.Min(d.Med, 50) : d.Med; int fMed = month && tall ? 13 : d.FMed;
            var track = TltTrack(gifts, month, med, fMed);
            tltLeft = TltLeftEl();
            if (!month)
            {
                // Tám thẻ ngày (chủ dự án 02/01/2027): mỗi thẻ rộng như khi có sáu thẻ, dải mốc và hàng thẻ cuộn ngang cùng nhau; dòng "Còn …"
                // lên trên dải mốc cho khỏi cuộn theo
                tltBoxes = new NdBox[n];
                var row = GearUi.El(); row.style.flexDirection = FlexDirection.Row; row.style.alignItems = Align.Stretch; row.style.flexGrow = 1; row.style.flexShrink = 1; row.style.minHeight = 0;
                row.style.marginTop = d.Body + 6;
                for (int i = 0; i < n; i++) { var c = TltCard(g, gifts[i], i, false); if (i > 0) c.style.marginLeft = d.Gap; row.Add(c); }
                var col = GearUi.El(); col.style.flexDirection = FlexDirection.Column; col.Add(track); col.Add(row);
                tltLeft.style.marginTop = d.Body; main.Add(tltLeft);
                var hs = TltHScroll(col, n, 6, TltFocus(g, false), false); hs.style.marginTop = 2; hs.style.flexGrow = 1; hs.style.flexShrink = 1; hs.style.minHeight = 0; main.Add(hs);
                return main;
            }
            // Tab Tháng: dải mốc cuộn ngang, mỗi huy hiệu một ô rộng như khi có tám mốc
            var ths = tltHs = TltHScroll(track, n, 8, tltSel, true); ths.style.marginTop = d.Body; ths.style.flexShrink = 0; main.Add(ths);
            main.Add(tltLeft);
            var tray = TrayEl(tall, out tltTray, TltClaimAt); tray.style.marginTop = d.Body + 6; main.Add(tray);
            tltTray.Week = true;
            TltFillTray(g, tltSel);
            main.Add(TltShelfEl(g, tall));
            return main;
        }

        /// <summary>Chỗ cuộn ngang của dải mốc tab Mỗi ngày (0), Tháng (1), giữ qua Host.Refresh(); -1 (mở lại bảng) là cuộn cho mốc đang cần vào giữa</summary>
        static readonly float[] tltScrollX = { -1, -1 };

        /// <summary>Mốc đang cần của tab: mốc chờ nhận đầu tiên, không có thì mốc chưa tới đầu tiên, hết thì mốc cuối</summary>
        int TltFocus(Game g, bool month)
        {
            int n = TieuLinhThach.Of(month).Length;
            for (int i = 0; i < n; i++) if (g.TltState(month, i) == TieuLinhThach.READY) return i;
            for (int i = 0; i < n; i++) if (g.TltState(month, i) == TieuLinhThach.LOCKED) return i;
            return n - 1;
        }

        /// <summary>
        /// Vùng cuộn ngang của dải mốc (tab Mỗi ngày gồm cả hàng thẻ): nội dung rộng bằng khung nhìn nhân n / per, nên mỗi mốc rộng như khi chỉ
        /// có per mốc; giữ chỗ cuộn qua Host.Refresh(), lần đầu mở bảng cuộn cho mốc focus vào giữa. Máy tính có thanh cuộn mảnh vàng như
        /// Ui.FixScroll, màn cảm ứng vuốt. Theme rỗng nên tự đặt style khung nhìn, phần chứa như Ui.FixScroll
        /// </summary>
        ScrollView TltHScroll(VisualElement content, int n, int per, int focus, bool month)
        {
            var hs = new ScrollView(ScrollViewMode.Horizontal); hs.style.overflow = Overflow.Hidden; hs.style.minWidth = 0;
            hs.verticalScrollerVisibility = ScrollerVisibility.Hidden;
            hs.horizontalScrollerVisibility = n > per && !Quality.Touch ? ScrollerVisibility.Auto : ScrollerVisibility.Hidden;
            var vp = hs.contentViewport; vp.style.flexGrow = 1; vp.style.flexShrink = 1; vp.style.overflow = Overflow.Hidden;
            var rc = vp.parent; if (rc != null) { rc.style.flexDirection = FlexDirection.Row; rc.style.flexGrow = 1; rc.style.flexShrink = 1; }
            // Tab Mỗi ngày (vùng cuộn giãn hết chiều cao): phần chứa co theo chiều cao khung nhìn để hàng thẻ và CellFit vừa chỗ như khi không cuộn;
            // tab Tháng cao theo dải mốc
            bool fill = !month;
            var cc = hs.contentContainer; cc.style.flexGrow = 1; cc.style.flexShrink = fill ? 1 : 0; cc.style.alignSelf = Align.FlexStart; cc.pickingMode = PickingMode.Position;
            if (fill) { cc.style.minHeight = 0; if (rc != null) rc.style.minHeight = 0; vp.style.minHeight = 0; content.style.flexShrink = 1; content.style.minHeight = 0; }
            content.style.flexGrow = 1; cc.Add(content);
            var sc = hs.horizontalScroller; sc.style.height = 6; sc.style.marginTop = 4; sc.style.flexShrink = 0;
            sc.lowButton.style.display = DisplayStyle.None; sc.highButton.style.display = DisplayStyle.None;
            var sl = sc.slider; sl.style.flexGrow = 1; sl.style.marginLeft = sl.style.marginRight = sl.style.marginTop = sl.style.marginBottom = 0;
            var drag = sl.Q("unity-drag-container"); if (drag != null) drag.style.flexGrow = 1;
            var tr = sl.Q("unity-tracker"); if (tr != null) { Abs(tr, 0, 0, 0, 0); tr.style.backgroundColor = Theme.Col("#000000", 0.35f); Radius(tr, 3); }
            var dr = sl.Q("unity-dragger");
            if (dr != null) { dr.style.position = Position.Absolute; dr.style.top = 0; dr.style.bottom = 0; dr.style.height = Length.Percent(100); dr.style.backgroundColor = Theme.Col("#c9a24a", 0.7f); Radius(dr, 3); }
            int k = month ? 1 : 0; float lastView = -1; bool placed = false;
            hs.RegisterCallback<GeometryChangedEvent>(_ =>
            {
                float view = vp.layout.width; if (float.IsNaN(view) || view <= 1 || Mathf.Abs(view - lastView) < 0.5f) return;
                lastView = view; float w = view * Mathf.Max(1f, (float)n / per); cc.style.width = w;
                if (placed) return; placed = true;
                float x = Mathf.Clamp(tltScrollX[k] >= 0 ? tltScrollX[k] : (focus + 0.5f) / n * w - view / 2, 0, Mathf.Max(0, w - view));
                // Đặt sau lần đo kế tiếp (phần chứa vừa đổi bề rộng), rồi mới ghi chỗ cuộn để lần đặt đầu không ghi đè chỗ cũ
                hs.schedule.Execute(() =>
                {
                    hs.scrollOffset = new Vector2(x, 0); if (month) TltNotch();
                    hs.horizontalScroller.valueChanged += v => { tltScrollX[k] = v; if (month) TltNotch(); };
                });
            });
            return hs;
        }

        /// <summary>Một nút của cặp Mỗi ngày, Tháng (cùng hình nút Ngày, Tuần của Năng động); trả về chấm đỏ của nút</summary>
        VisualElement TltSeg(VisualElement seg, string text, bool mo)
        {
            var d = nd; bool on = mo == TltMonth;
            var b = GearUi.El(); b.pickingMode = PickingMode.Position; b.style.height = d.SegH; b.style.paddingLeft = b.style.paddingRight = d.SegPad; b.style.justifyContent = Justify.Center;
            if (on) b.style.backgroundColor = Theme.Col("#d9a447");
            var l = Lbl(text, d.FSeg, on ? "#2a1a05" : "#93a3ab", true); l.style.whiteSpace = WhiteSpace.NoWrap; l.style.unityTextAlign = TextAnchor.MiddleCenter; b.Add(l);
            var dot = GearUi.El(); Abs(dot, null, 4, 4); dot.style.width = dot.style.height = 8; Radius(dot, 4);
            dot.style.backgroundColor = Theme.Col(Theme.NG); dot.style.display = DisplayStyle.None; b.Add(dot);
            b.AddManipulator(new Clickable(() => { if (TltMonth == mo) return; TltMonth = mo; NdTipHide(); Host.Refresh(); }));
            seg.Add(b);
            return dot;
        }

        /// <summary>Dòng nhỏ dưới dải mốc: "Còn 380 linh thạch tới mốc 1.000" hay "Đã đạt mọi mốc"</summary>
        Label TltLeftEl()
        {
            var l = Lbl("", nd.FSmall, "#93a3ab"); l.style.flexShrink = 0; l.style.unityTextAlign = TextAnchor.MiddleCenter; l.style.marginTop = 2; l.style.whiteSpace = WhiteSpace.NoWrap;
            return l;
        }

        /// <summary>Mở Ngự Các (quầy linh thạch thường) từ đầu khung</summary>
        void TltOpenShop() { NdTipHide(); ShopPanel.Only = null; Host.Open("shop-linh"); }

        /// <summary>Thẻ nổi giải thích cái gì được tính khi chạm dấu hỏi</summary>
        void TltHelp(VisualElement at)
        {
            var tip = GearUi.El(); GearUi.Bg(tip, Theme.BG0, 0.97f); GearUi.Bd(tip, Theme.Col(GOLD2)); Radius(tip, 3);
            tip.style.paddingLeft = tip.style.paddingRight = 10; tip.style.paddingTop = tip.style.paddingBottom = 7; tip.style.maxWidth = nd == ND_DESK ? 420 : 320;
            var a = Lbl("Ngự Các ghi sổ từng viên. Tiêu càng nhiều, Các chủ càng thấy áy náy mà biếu lại.", nd.FBase, Theme.LORE); a.style.whiteSpace = WhiteSpace.Normal; tip.Add(a);
            var b = Lbl("Chỉ tính linh thạch đỏ tiêu ở Ngự Các. Linh thạch khóa, trùng sinh, các dịch vụ khác và tiền cược không tính. Quà đã đạt mà chưa nhận sẽ tự vào hành trang lúc làm mới.", nd.FSmall, Theme.TX2);
            b.style.whiteSpace = WhiteSpace.Normal; b.style.marginTop = 4; tip.Add(b);
            TltTip(at, tip);
        }

        /// <summary>Mở thẻ nổi tip cạnh at, có lớp chắn để chạm chỗ khác thì đóng</summary>
        void TltTip(VisualElement at, VisualElement tip)
        {
            NdTipHide(); var root = ndRoot; if (root == null) return;
            ndScrim = GearUi.El(); Abs(ndScrim, 0, 0, 0, 0); ndScrim.pickingMode = PickingMode.Position; ndScrim.AddManipulator(new Clickable(NdTipHide)); root.Add(ndScrim);
            NdTipPlace(at, tip);
        }

        /* =================== Dải mốc =================== */

        /// <summary>Phần vàng của dải mốc cách đều (0..1), nội suy giữa hai mốc theo số đã tiêu như NdFillAt</summary>
        static float TltFillAt(TltGift[] gs, double v)
        {
            int n = gs.Length; double a = 0, x = 0;
            for (int i = 0; i < n; i++)
            {
                double c = (i + 0.5) / n;
                if (v < gs[i].At) return (float)(x + (c - x) * System.Math.Max(0, v - a) / (gs[i].At - a));
                a = gs[i].At; x = c;
            }
            return 1;
        }

        /// <summary>Dải mốc: thanh mảnh, phần vàng có hạt thoi; huy hiệu cỡ med cách đều ghi số mốc và icon linh thạch đỏ nhỏ; tab Tháng chạm để chọn mốc</summary>
        VisualElement TltTrack(TltGift[] gifts, bool month, float med, int fMed)
        {
            int n = gifts.Length;
            var box = GearUi.El(); box.style.height = med; box.style.flexShrink = 0;
            var bar = GearUi.El(); Abs(bar, 0, null, 0); bar.style.top = Length.Percent(50); bar.style.height = 6; bar.style.marginTop = -3;
            GearUi.Bg(bar, "#0a1013"); GearUi.Bd(bar, Theme.Col(ND_BAR));
            tltFill = GearUi.El(); Abs(tltFill, 0, 0, null, 0); tltFill.style.width = Length.Percent(0); tltFill.style.backgroundColor = Theme.Col(GOLD);
            var tip = GearUi.El(); tip.style.position = Position.Absolute; tip.style.width = tip.style.height = 9; tip.style.right = -4.5f; tip.style.top = -2.5f;
            tip.style.backgroundColor = Theme.Col("#fff6cf"); tip.style.rotate = new Rotate(new Angle(45, AngleUnit.Degree)); tltFill.Add(tip);
            bar.Add(tltFill); box.Add(bar);
            for (int i = 0; i < n; i++)
            {
                var mi = tltMiles[i] = TltMileEl(gifts[i], i, month, med, fMed); var m = mi.M.Root;
                m.style.position = Position.Absolute; m.style.top = 0; m.style.left = Length.Percent((i + 0.5f) / n * 100); m.style.translate = new Translate(Length.Percent(-50), 0);
                box.Add(m);
            }
            return box;
        }

        /// <summary>Huy hiệu một mốc: số mốc ("1 vạn" từ 10.000), icon linh thạch đỏ thay chữ đơn vị, dấu tích xanh khi đã nhận</summary>
        NdMile TltMileEl(TltGift gift, int i, bool month, float med, int fMed)
        {
            var d = nd; var mi = new NdMile();
            mi.M = Medal(TieuLinhThach.Short(gift.At), "", med, fMed, d.FUnit);
            var m = mi.M.Root; float q = med / 84, ts = 20 * q;
            mi.M.Unit.style.display = DisplayStyle.None;
            var ic = new Image { image = ItemArt.LinhThach, scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore };
            ic.style.width = ic.style.height = Mathf.Max(10, 16 * q); ic.style.marginTop = -2 * q; mi.M.Unit.parent.Add(ic);
            mi.Tick = GearUi.El(); Abs(mi.Tick, null, null, 4 * q, 4 * q); mi.Tick.style.width = mi.Tick.style.height = ts; Radius(mi.Tick, ts / 2);
            GearUi.Bg(mi.Tick, "#143524"); GearUi.Bd(mi.Tick, Theme.Col(Theme.OK)); mi.Tick.style.alignItems = Align.Center; mi.Tick.style.justifyContent = Justify.Center;
            var ck = new HudIcon("check"); ck.style.width = ck.style.height = ts * 0.62f; ck.Paint(Theme.Col(Theme.OK), Theme.Col(Theme.OK)); mi.Tick.Add(ck);
            mi.Tick.style.display = DisplayStyle.None; m.Add(mi.Tick);
            if (month) { m.pickingMode = PickingMode.Position; int k = i; m.AddManipulator(new Clickable(() => TltSelect(k))); }
            return mi;
        }

        /* =================== Thẻ mốc ngày, khay mốc tháng =================== */

        /// <summary>
        /// Thẻ một mốc ngày theo khuôn thẻ tuần của Năng động: ô quà xếp lưới giữa thẻ, nút ở đáy, mũi nhọn chỉ lên huy hiệu; màn dọc là một
        /// hàng có huy hiệu ở đầu, vạch dọc nối lên hàng trên, ô quà hai hàng, nút bên phải
        /// </summary>
        VisualElement TltCard(Game g, TltGift gift, int i, bool tall)
        {
            var d = nd; string tc = TLT_DAY_COL[Mathf.Min(i, TLT_DAY_COL.Length - 1)];
            var bx = tltBoxes[i] = new NdBox { I = i, Week = false };
            var w = GearUi.El(); bx.Box = w;
            GearUi.Bd(w, Theme.Mix(Theme.LINE, tc, 0.4f));
            bx.Zone = GearUi.El();
            bx.Cells = Row(true); bx.Cells.style.alignItems = Align.FlexStart;
            bx.Zone.Add(bx.Cells);
            bx.Seal = SealOf(d.Seal, d.FSeal);
            if (!tall)
            {
                w.style.flexGrow = 1; w.style.flexShrink = 1; w.style.flexBasis = 0; w.style.minWidth = 0; w.style.justifyContent = Justify.SpaceBetween;
                bool desk = d == ND_DESK;
                w.style.paddingTop = desk ? 12 : 9; w.style.paddingBottom = desk ? 10 : 4; w.style.paddingLeft = w.style.paddingRight = desk ? 7 : 2;
                w.style.borderTopWidth = 2; w.style.borderTopColor = Theme.Col(tc);
                bx.Zone.style.flexGrow = 1; bx.Zone.style.flexShrink = 1; bx.Zone.style.minHeight = 0; bx.Zone.style.alignItems = Align.Center; bx.Zone.style.justifyContent = Justify.Center;
                var notch = GearUi.El(); notch.style.position = Position.Absolute; notch.style.top = -9; notch.style.left = Length.Percent(50); notch.style.width = notch.style.height = 14;
                notch.style.translate = new Translate(-7, 0); notch.style.rotate = new Rotate(new Angle(45, AngleUnit.Degree));
                notch.style.borderTopWidth = notch.style.borderLeftWidth = 2; notch.style.borderTopColor = notch.style.borderLeftColor = Theme.Col(tc); bx.Notch = notch; w.Add(notch);
                float gx = desk ? 10 : 4;
                bx.Fit = new CellFit(bx.Zone, bx.Cells) { S = d.Cell, M = gx / 2, Mb = 4, NumSize = d.FNum, Caps = desk };
                TltCells(g, bx, gift, false);
                bx.Zone.Add(bx.Seal); w.Add(bx.Zone);
                bx.B = GoldButton(() => TltClaimAt(bx), d.BtnH, d.FBtn, d.FDone); bx.B.Foot.style.marginTop = 4; w.Add(bx.B.Foot);
            }
            else
            {
                float rowH = 2 * d.Cell + 4 + 8;
                w.style.flexDirection = FlexDirection.Row; w.style.alignItems = Align.Center; w.style.height = rowH; w.style.flexShrink = 0;
                w.style.paddingLeft = 7 + d.Med + 7; w.style.paddingRight = 8; w.style.paddingTop = w.style.paddingBottom = 4;
                w.style.borderLeftWidth = 2; w.style.borderLeftColor = Theme.Col(tc);
                if (i > 0)
                {
                    bx.Conn = GearUi.El(); bx.Conn.style.position = Position.Absolute; bx.Conn.style.width = 4; bx.Conn.style.left = 7 + d.Med / 2 - 2;
                    bx.Conn.style.top = -(rowH / 2 + WEEK_ROW_GAP) + d.Med / 2 - 1; bx.Conn.style.height = rowH + WEEK_ROW_GAP - d.Med + 2; w.Add(bx.Conn);
                }
                var mi = tltMiles[i] = TltMileEl(gift, i, false, d.Med, d.FMed); var m = mi.M.Root;
                m.style.position = Position.Absolute; m.style.left = 7; m.style.top = (rowH - 2 - d.Med) / 2; w.Add(m);
                bx.Zone.style.flexGrow = 1; bx.Zone.style.flexShrink = 1; bx.Zone.style.flexBasis = 0; bx.Zone.style.minWidth = 0; bx.Zone.style.alignSelf = Align.Stretch;
                bx.Zone.style.alignItems = Align.Center; bx.Zone.style.justifyContent = Justify.Center;
                bx.Fit = new CellFit(bx.Zone, bx.Cells) { S = d.Cell, M = 2, Mb = 4, NumSize = d.FNum, Caps = false };
                TltCells(g, bx, gift, false);
                bx.Zone.Add(bx.Seal); w.Add(bx.Zone);
                bx.B = GoldButton(() => TltClaimAt(bx), d.BtnH, d.FBtn - 2, d.FDone); bx.B.Foot.style.width = d.BtnW;
                bx.B.Foot.style.marginLeft = 6; bx.B.Foot.style.flexShrink = 0; w.Add(bx.B.Foot);
            }
            return w;
        }

        /// <summary>Đặt khay tháng theo mốc i: màu cấp, mũi nhọn chỉ vào huy hiệu, dải lụa "Mốc / 2 vạn", dựng lại hàng ô quà</summary>
        void TltFillTray(Game g, int i)
        {
            var bx = tltTray; var gift = TieuLinhThach.MONTH[i]; string tc = TLT_MONTH_COL[Mathf.Min(i, TLT_MONTH_COL.Length - 1)];
            bx.I = i; bx.Week = true; bx.State = -2; bx.Left = -1; bx.XpV = -1; bx.Stamp = -1;
            var bg = Theme.Mix(ND_BG, tc, 0.1f);
            bx.Box.style.backgroundColor = bg; GearUi.Bd(bx.Box, Theme.Mix(Theme.LINE, tc, 0.45f));
            bx.Notch.style.backgroundColor = bg; bx.Notch.style.borderTopColor = bx.Notch.style.borderLeftColor = Theme.Col(tc);
            TltNotch();
            RibbonBg(bx.Rib, tc, nd.RibW); bx.RibNum.text = TieuLinhThach.Short(gift.At);
            bx.RibNum.style.fontSize = gift.At >= 10000 ? nd.FRibNum - 4 : nd.FRibNum;
            bx.Seal.style.display = DisplayStyle.None;
            TltCells(g, bx, gift, true);
        }

        /// <summary>
        /// Mũi nhọn của khay tháng chỉ lên huy hiệu mốc đang chọn: tâm huy hiệu trong phần chứa dải mốc trừ chỗ cuộn (khay và vùng cuộn cùng bề
        /// ngang); huy hiệu đã cuộn khuất thì ẩn mũi nhọn. Chưa đo được thì đặt theo phần trăm như khi dải mốc không cuộn
        /// </summary>
        void TltNotch()
        {
            var bx = tltTray; if (bx?.Notch == null || bx.I < 0) return;
            int n = TieuLinhThach.MONTH.Length; float w = tltHs != null ? tltHs.contentContainer.layout.width : float.NaN;
            if (float.IsNaN(w) || w <= 1) { bx.Notch.style.display = DisplayStyle.Flex; bx.Notch.style.left = Length.Percent((bx.I + 0.5f) / n * 100); return; }
            float x = (bx.I + 0.5f) / n * w - tltHs.scrollOffset.x, view = tltHs.contentViewport.layout.width;
            bx.Notch.style.display = x < 8 || x > view - 8 ? DisplayStyle.None : DisplayStyle.Flex;
            bx.Notch.style.left = x;
        }

        /// <summary>
        /// Hàng ô quà một mốc: ô thú cưỡi hiếm đứng đầu (con đang chọn, chưa chọn thì dấu hỏi; đủ cả nhóm thì 1.000 Mảnh Thú Cưỡi), rồi các món
        /// theo thứ tự trong dữ liệu (món quý trước), kinh nghiệm, linh thạch khóa. Mọi món là bản khóa, góc ô có ổ khóa nhỏ. Chạm ô hiện thẻ
        /// </summary>
        void TltCells(Game g, NdBox bx, TltGift gift, bool month)
        {
            var d = nd; var fit = bx.Fit; fit.Clear(); bx.XpCell = null; bx.Xp = null;
            CellEl add(Texture2D tex, double v, string name, string bd, string goods, bool lk, System.Action<VisualElement> tap = null)
            {
                var c = MakeCell(tex, null, v > 0 ? Short(v) : "", name, bd, null, 1, d.Cell, d.FNum, d.FCap);
                c.Root.style.marginLeft = c.Root.style.marginRight = fit.M; c.Root.style.marginBottom = fit.Mb;
                if (!fit.Caps) c.Cap.style.display = DisplayStyle.None; else c.Cap.style.color = Theme.Col("#93a3ab");
                if (lk)
                {
                    var pl = new HudIcon("padlock"); pl.pickingMode = PickingMode.Ignore; Abs(pl, 2, 2); pl.style.width = pl.style.height = Mathf.Max(9, d.Cell * 0.2f);
                    pl.Paint(Theme.Col("#e8d7a6"), Theme.Col("#e8d7a6")); c.Frame.Add(pl);
                }
                var f = c.Frame; f.pickingMode = PickingMode.Position;
                f.AddManipulator(new Clickable(() => { if (tap != null) tap(f); else NdTipShow(f, goods, name, name == "Kinh nghiệm" ? g.TltXp(gift) : v, false); }));
                fit.Add(c, name);
                return c;
            }
            if (gift.Mounts != null)
            {
                int idx = System.Array.IndexOf(TieuLinhThach.MONTH, gift);
                string free = g.TltFirstFree(gift.Mounts), pick = idx >= 0 ? tltPick[idx] : null;
                if (free == null) add(ItemArt.Goods(LatVat.MANH_NGUA, true), TieuLinhThach.SHARDS, ItemLooks.Goods(LatVat.MANH_NGUA).Name, Theme.QHex(3), LatVat.MANH_NGUA, true);
                else
                {
                    var md = pick != null ? Mounts.Get(pick) : null;
                    var c = add(md != null ? MountUi.Icon(md) : null, 0, md != null ? md.Name : "Chọn " + gift.Group, BD_MOUNT, null, false,
                        f => { if (md != null) TltMountTip(f, md, idx); });
                    if (md == null)
                    {
                        var q = Lbl("?", d.FBig, GOLD, true); q.pickingMode = PickingMode.Ignore; Abs(q, 0, 0, 0, 0); q.style.unityTextAlign = TextAnchor.MiddleCenter; c.Frame.Add(q);
                    }
                }
            }
            if (gift.Goods != null) foreach (var (id, n) in gift.Goods) { var lk = ItemLooks.Goods(id); add(ItemArt.Goods(id, true), n, lk.Name, Theme.QHex(System.Math.Max(1, lk.Quality)), id, true); }
            if (gift.XpPerLvl > 0) { var c = add(ItemArt.KinhNghiem(true), 0, "Kinh nghiệm", BD_XP, null, false); bx.XpCell = c.Root; bx.Xp = c.Num; }
            if (gift.LsK > 0) add(ItemArt.LinhThachKhoa, gift.LsK, "LT khóa", BD_LSK, null, false);
            // Hộp Hên Xui của Sự kiện tháng, không khóa (chủ dự án 01/01/2027)
            if (gift.Boxes > 0) { var hl = ItemLooks.Goods(SuKienThang.HOP); add(ItemArt.Goods(SuKienThang.HOP, true), gift.Boxes, hl?.Name ?? "Hộp sự kiện", Theme.QHex(hl?.Quality ?? 3), SuKienThang.HOP, false); }
            // Điểm Phong Hoa của Tủ áo (icon diem_phong_hoa như dòng thưởng Sự kiện tháng)
            if (gift.Ph > 0) add(ItemArt.Get("diem_phong_hoa", true), gift.Ph, "Điểm Phong Hoa", Theme.QHex(3), null, false);
            // Tinh thiết: tranh tinh_thiet chỉ có trong gói tranh Tiểu Thế Giới tải riêng, gói chưa tải thì ô chỉ có số và tên
            if (gift.Iron > 0) add(TtgArt.Tex("tinh_thiet"), gift.Iron, "Tinh thiết", Theme.QHex(2), null, false);
            bx.XpV = -1;
        }

        /* =================== Kệ thú cưỡi hiếm =================== */

        /// <summary>
        /// Kệ thú dưới khay tháng: hai nhóm (Kỳ Thú mốc 2 vạn, Thần Thú mốc 5 vạn), mỗi nhóm một dòng tiêu đề và hàng icon thú (máy tính có tên
        /// dưới ô). Chạm icon thì hiện thẻ thú có nút chọn. Con đã có mờ đi, ghi "Đã có"; con đang chọn viền vàng; nhóm của mốc đang chọn sáng,
        /// nhóm kia mờ. Kệ cuộn dọc khi không đủ chỗ
        /// </summary>
        VisualElement TltShelfEl(Game g, bool tall)
        {
            var d = nd; bool desk = d == ND_DESK; float s = desk ? 56 : tall ? 44 : 42;
            var sc = NdScroll(); sc.style.marginTop = d.Body;
            var list = new System.Collections.Generic.List<TltMountEl>(); tltGroups = new VisualElement[TLT_MOUNT_MILES.Length];
            for (int gi = 0; gi < TLT_MOUNT_MILES.Length; gi++)
            {
                int mile = TLT_MOUNT_MILES[gi]; var gift = TieuLinhThach.MONTH[mile];
                var grp = GearUi.El(); grp.style.flexShrink = 0; if (gi > 0) grp.style.marginTop = d.Body + 2; tltGroups[gi] = grp;
                var hd = Row(); hd.style.flexShrink = 0;
                hd.Add(Lbl($"{gift.Group}, mốc {TieuLinhThach.Short(gift.At)}", d.FTitle, TLT_MONTH_COL[mile], true));
                var sub = Lbl(" · chọn một con, vĩnh viễn; có đủ cả nhóm thì đổi thành " + Fmt.Num(TieuLinhThach.SHARDS) + " Mảnh Thú Cưỡi", d.FSmall, "#93a3ab");
                sub.style.flexShrink = 1; sub.style.overflow = Overflow.Hidden; sub.style.whiteSpace = WhiteSpace.NoWrap; sub.style.textOverflow = TextOverflow.Ellipsis; sub.style.marginLeft = 4;
                if (!tall) hd.Add(sub);
                grp.Add(hd);
                var row = Row(true); row.style.marginTop = 3;
                foreach (var id in gift.Mounts)
                {
                    var md = Mounts.Get(id); if (md == null) continue;
                    var me = new TltMountEl { D = md, Mile = mile }; list.Add(me);
                    var col = GearUi.El(); col.style.width = desk ? s + 22 : s + 4; col.style.alignItems = Align.Center; col.style.marginRight = desk ? 2 : 3; col.style.marginBottom = 3;
                    var cell = GearUi.El(); cell.style.width = cell.style.height = s; Radius(cell, 3); cell.pickingMode = PickingMode.Position; me.Cell = cell;
                    GearUi.Bg(cell, "#0b1418");
                    var tex = MountUi.Icon(md);
                    if (tex != null) { var im = new Image { image = tex, scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore }; Abs(im, 3, 3, 3, 3); cell.Add(im); }
                    me.Have = Lbl("Đã có", 12, TLT_HAVE, true); me.Have.pickingMode = PickingMode.Ignore; Abs(me.Have, 0, null, 0, 0); me.Have.style.unityTextAlign = TextAnchor.LowerCenter;
                    me.Have.style.backgroundColor = new Color(0, 0, 0, 0.6f); me.Have.style.display = DisplayStyle.None; cell.Add(me.Have);
                    var e = me; cell.AddManipulator(new Clickable(() => TltMountTip(e.Cell, e.D, e.Mile)));
                    col.Add(cell);
                    if (desk) { var nm = Lbl(md.Name, 12, "#c3ced3"); nm.style.whiteSpace = WhiteSpace.Normal; nm.style.unityTextAlign = TextAnchor.UpperCenter; nm.style.marginTop = 2; nm.style.maxHeight = 30; nm.style.overflow = Overflow.Hidden; col.Add(nm); }
                    row.Add(col);
                }
                grp.Add(row); sc.Add(grp);
            }
            tltShelf = list.ToArray();
            return sc;
        }

        /// <summary>Thẻ thú cưỡi (MountUi.Card) cạnh ô vừa chạm; con chưa có và mốc chưa nhận thì có nút "Chọn con này"</summary>
        void TltMountTip(VisualElement at, MountDef md, int mile)
        {
            var g = App != null ? App.G : null; if (g == null || mile < 0) return;
            bool can = !g.TltHasMount(md.Id) && g.TltState(true, mile) != TieuLinhThach.CLAIMED;
            Button pick = null;
            if (can) pick = Btn(tltPick[mile] == md.Id ? "Đang chọn" : "Chọn con này", () => { tltPick[mile] = md.Id; NdTipHide(); if (tltSel != mile) TltSelect(mile); else TltFillTray(g, mile); TltFrame(g); }, "#3a2a1a", 14);
            bool desk = nd == ND_DESK; GearUi.ArtScale = desk ? 1 : 0.4f;
            VisualElement card;
            try { card = pick != null ? MountUi.Card(g, md, desk ? 260 : 240, null, pick) : MountUi.Card(g, md, desk ? 260 : 240, null); } finally { GearUi.ArtScale = 1; }
            TltTip(at, card);
        }

        /* =================== Chọn mốc, nhận thưởng =================== */

        void TltSelect(int i)
        {
            var g = App != null ? App.G : null; if (g == null || tltTray == null || i == tltSel) return;
            tltSel = i; NdTipHide(); TltFillTray(g, i); TltFrame(g);
        }

        /// <summary>Bấm "Nhận thưởng": mốc có thú thì hỏi lại một lần ("Nhận Hoa sen? Chọn rồi không đổi được."), rồi nhận; nhận được thì ấn son đóng xuống</summary>
        void TltClaimAt(NdBox bx)
        {
            var g = App != null ? App.G : null; if (g == null || bx.I < 0) return;
            bool month = bx.Week; var gift = TieuLinhThach.Of(month)[bx.I];
            string pick = month ? tltPick[bx.I] : null;
            if (gift.Mounts != null && g.TltFirstFree(gift.Mounts) != null)
            {
                var md = pick != null ? Mounts.Get(pick) : null; if (md == null || ndRoot == null) return;
                tltConfirm?.RemoveFromHierarchy();
                tltConfirm = ArenaPanel.Confirm("Nhận " + md.Name + "?", "Chọn rồi không đổi được.", "Nhận thưởng", "#6b4a12", "Thôi",
                    () => { tltConfirm?.RemoveFromHierarchy(); tltConfirm = null; TltDoClaim(g, bx, pick); },
                    () => { tltConfirm?.RemoveFromHierarchy(); tltConfirm = null; });
                ndRoot.Add(tltConfirm);
                return;
            }
            TltDoClaim(g, bx, null);
        }

        void TltDoClaim(Game g, NdBox bx, string pick)
        {
            bx.B.Btn.SetEnabled(false);
            if (g.TltClaim(bx.Week, bx.I, pick)) { if (bx.Week) TltFillTray(g, bx.I); bx.Stamp = 0; }
            bx.State = -2;
            TltFrame(g);
        }

        /* =================== Cập nhật mỗi khung =================== */

        /// <summary>
        /// Mỗi khung khi đang ở tab Tiêu Linh Thạch: chấm đỏ của ba tab và hai nút Mỗi ngày, Tháng; số đã tiêu, phần vàng của dải, dòng tới
        /// mốc; đồng hồ làm mới mỗi giây; huy hiệu, thẻ, khay theo trạng thái; kệ thú bốn lần mỗi giây
        /// </summary>
        void TltFrame(Game g)
        {
            if (tltMiles == null) return;
            if (g.C.Sect != sect) { Host.Refresh(); return; }
            float now = Time.unscaledTime, dt = Mathf.Clamp(now - tltLast, 0, 0.1f); tltLast = now;
            bool month = TltMonth; var gifts = TieuLinhThach.Of(month);
            int rd = g.TltReadyOf(false), rm = g.TltReadyOf(true);
            Dot(tltDotDay, rd > 0); Dot(tltDotMonth, rm > 0); Dot(tltTabDot, rd + rm > 0); Dot(ndTabDot, g.NdReady() > 0); Dot(tabDot, g.WelfareReady() > 0);

            double v = g.TltSpent(month);
            if (v != tltShown)
            {
                tltShown = v; tltSpent.text = Fmt.Num(v);
                if (tltFill != null) tltFill.style.width = Length.Percent(Mathf.Round(TltFillAt(gifts, v) * 1000) / 10);
                TltGift nx = null; foreach (var gf in gifts) if (v < gf.At) { nx = gf; break; }
                if (tltLeft != null) tltLeft.text = nx == null ? "Đã đạt mọi mốc" : "Còn <color=#ffffff>" + Fmt.Num(nx.At - v) + "</color> linh thạch tới mốc " + Fmt.Num(nx.At);
            }
            double secs = g.TltResetIn(month); int whole = (int)System.Math.Floor(secs);
            if (whole != tltClockSec)
            {
                tltClockSec = whole; int dd = whole / 86400, rest = whole % 86400;
                tltClock.text = "Làm mới sau " + (dd > 0 ? $"{dd} ngày " + Ui.Mono($"{rest / 3600:00}:{rest % 3600 / 60:00}") : Clock(rest));
            }
            int next = -1;
            for (int i = 0; i < gifts.Length && next < 0; i++) if (g.TltState(month, i) == TieuLinhThach.LOCKED) next = i;
            int phase = (int)(now * 16); bool beat = phase != lastPhase; lastPhase = phase;
            for (int i = 0; i < tltMiles.Length; i++)
            {
                var mi = tltMiles[i]; if (mi == null) continue;
                int st = g.TltState(month, i); bool nxt = i == next;
                if (st != mi.State || nxt != mi.Next)
                {
                    mi.State = st; mi.Next = nxt; beat = true;
                    PaintMedal(mi.M, st != TieuLinhThach.LOCKED, st == TieuLinhThach.READY, nxt);
                    mi.Tick.style.display = st == TieuLinhThach.CLAIMED ? DisplayStyle.Flex : DisplayStyle.None;
                }
                if (beat && (st == TieuLinhThach.READY || nxt)) PulseMedal(mi.M, now, st == TieuLinhThach.READY);
            }
            if (tltTray != null) TltBoxFrame(g, tltTray, v, dt, now, beat);
            if (tltBoxes != null) foreach (var bx in tltBoxes) TltBoxFrame(g, bx, v, dt, now, beat);
            if (tltShelf != null && (now >= tltShelfNext || tltGroupSel != tltSel)) { tltShelfNext = now + 0.25f; TltShelfFrame(g); }
        }

        /// <summary>Tô kệ thú: con đã có mờ và ghi "Đã có", con đang chọn của mốc viền vàng dày; nhóm của mốc đang chọn sáng, nhóm kia mờ</summary>
        void TltShelfFrame(Game g)
        {
            if (tltGroupSel != tltSel)
            {
                tltGroupSel = tltSel;
                for (int gi = 0; gi < tltGroups.Length; gi++) tltGroups[gi].style.opacity = tltSel == TLT_MOUNT_MILES[gi] ? 1 : 0.6f;
            }
            foreach (var me in tltShelf)
            {
                int st = g.TltHasMount(me.D.Id) ? 2 : tltPick[me.Mile] == me.D.Id ? 1 : 0;
                if (st == me.State) continue;
                me.State = st;
                me.Cell.style.opacity = st == 2 ? 0.45f : 1;
                me.Have.style.display = st == 2 ? DisplayStyle.Flex : DisplayStyle.None;
                GearUi.Bd(me.Cell, st == 1 ? Theme.Col(GOLD) : Theme.QCol(MountUi.Q(me.D), 0.7f), st == 1 ? 2 : 1);
                me.Cell.style.backgroundColor = st == 1 ? Theme.Mix("#0b1418", GOLD, 0.18f) : Theme.Col("#0b1418");
            }
        }

        /// <summary>
        /// Tô thẻ, khay theo trạng thái mốc như NdBoxFrame: ô quà tối và ấn son khi đã nhận; nút "Nhận thưởng", "Còn … linh thạch", "Đã nhận";
        /// mốc thú đủ tiền mà chưa chọn con thì nút tối, ghi "Chọn thú trước"; viền vàng khi chờ nhận (thẻ ngày)
        /// </summary>
        void TltBoxFrame(Game g, NdBox bx, double v, float dt, float now, bool beat)
        {
            if (bx == null || bx.I < 0) return;
            bool month = bx.Week; var gift = TieuLinhThach.Of(month)[bx.I]; int st = g.TltState(month, bx.I);
            bool needPick = st == TieuLinhThach.READY && gift.Mounts != null && g.TltFirstFree(gift.Mounts) != null && tltPick[bx.I] == null;
            int key = needPick ? 9 : st;
            if (bx.XpCell != null)
            {
                double xp = g.TltXp(gift);
                if (xp != bx.XpV) { bx.XpV = xp; bx.Xp.text = Short(xp); bx.XpCell.style.display = xp > 0 ? DisplayStyle.Flex : DisplayStyle.None; bx.Fit?.Run(true); }
            }
            if (key != bx.State)
            {
                bx.State = key; bx.Left = -1;
                bool can = st == TieuLinhThach.READY && !needPick, done = st == TieuLinhThach.CLAIMED;
                bx.Cells.style.opacity = done ? 0.4f : 1;
                bx.Seal.style.display = done ? DisplayStyle.Flex : DisplayStyle.None;
                if (!done || bx.Stamp < 0) { bx.Seal.style.scale = new Scale(Vector3.one); bx.Seal.style.opacity = 1; }
                PaintBtn(bx.B, can, done); bx.B.DoneText.text = "Đã nhận";
                if (needPick) bx.B.Text.text = "Chọn thú trước";
                if (!month)
                {
                    string tc = TLT_DAY_COL[Mathf.Min(bx.I, TLT_DAY_COL.Length - 1)];
                    var bg = done ? Theme.Col("#091013") : Theme.Mix(ND_BG, tc, 0.08f);
                    bx.Box.style.backgroundColor = bg; if (bx.Notch != null) bx.Notch.style.backgroundColor = bg;
                    var side = can ? Theme.Col(GOLD) : Theme.Mix(Theme.LINE, tc, 0.4f);
                    bx.Box.style.borderRightColor = bx.Box.style.borderBottomColor = side;
                    if (bx.Notch != null) bx.Box.style.borderLeftColor = side; else bx.Box.style.borderTopColor = side;
                }
            }
            if (!month && bx.Conn != null) bx.Conn.style.backgroundColor = Theme.Col(v >= gift.At ? GOLD2 : ND_BAR);
            if (st == TieuLinhThach.LOCKED)
            {
                // Còn từ một vạn thì bỏ chữ "linh thạch" cho vừa nút của thẻ hẹp (số năm chữ số tràn nút)
            double left = System.Math.Max(0, gift.At - v);
                if (left != bx.Left) { bx.Left = left; bx.B.Text.text = "Còn <color=#ffffff>" + Fmt.Num(left) + "</color>" + (left >= 10000 ? "" : " linh thạch"); }
            }
            if (st == TieuLinhThach.CLAIMED) { if (bx.Stamp >= 0) StampStep(bx.Seal, ref bx.Stamp, dt); }
            else bx.Stamp = -1;
            if (beat && st == TieuLinhThach.READY && !needPick) bx.B.Glow.style.opacity = 0.35f + 0.65f * Wave(now, T_BTN);
        }
    }
}
