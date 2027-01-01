using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;
using static LacKiem.Runtime.UI.GiftUi;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Phúc Lợi, tab Năng động. Hình theo docs/thiet-ke/giao-dien/phuc-loi.md mục 6b và mockup Art/_Example/phuc-loi/mockup/nang-dong.html
    /// (agent thiết kế, chủ dự án duyệt 24/12/2026); luật, việc, mốc ở docs/thiet-ke/phuc-loi.md mục 3, Data/NangDong.cs, lõi
    /// Sim/Game.NangDong.cs. Đầu khung là hai nút Ngày, Tuần và số điểm; dải mốc cách đều có huy hiệu. Tab Ngày có khay quà của mốc đang
    /// chọn (chạm huy hiệu để đổi) và 15 việc dạng thanh; tab Tuần có sáu thẻ dưới sáu huy hiệu, màn dọc thành sáu hàng nối bằng vạch dọc.
    /// Huy hiệu, nút vàng, ấn son, ô quà, dải lụa dùng chung hàm của Quà Online. Chỉ đọc state và gọi Game.NdClaim; bảng không dựng lại
    /// khi số đổi: NdFrame so trạng thái rồi gán lại chữ, màu (tiến độ việc bốn lần mỗi giây), chọn mốc chỉ dựng lại khay. Mốc đang chọn và
    /// vị trí cuộn giữ qua Host.Refresh(); mở lại bảng thì chọn lại từ đầu.
    /// </summary>
    public sealed partial class WelfarePanel
    {
        /// <summary>Đang xem tab con Tuần (giữ qua các lần mở bảng)</summary>
        public static bool NdWeek;
        /// <summary>DevShot: mốc chọn sẵn ở tab Ngày khi mở bảng (-1 là tự chọn như người chơi mở)</summary>
        public static int DevSel = -1;
        /// <summary>DevShot: mở sẵn thẻ nổi của ô rương đầu tiên (soi thẻ món hàng khi chạm ô)</summary>
        public static bool DevTip;

        /// <summary>Cửa sổ máy tính khi ở tab Năng động: bề rộng, chiều cao thân bảng (đơn vị giao diện, bằng px của mockup); chiều cao tờ màn dọc</summary>
        const float ND_W = 1180, ND_H = 594, ND_TH = 812;
        /// <summary>Màu cấp của năm mốc ngày và sáu mốc tuần, cố định, không theo phái</summary>
        static readonly string[] ND_DAY_COL = { "#53e08c", "#4fb2ff", "#bc72ff", "#ff7a45", "#ffc94d" };
        static readonly string[] ND_WEEK_COL = { "#b9b5cf", "#53e08c", "#4fb2ff", "#bc72ff", "#ff7a45", "#ffc94d" };
        /// <summary>Viền ô quà theo loại (rương, nguyên khí, danh vọng, sư môn, điểm luyện), chữ dưới ô rương, nền thẻ, vạch tiến độ việc</summary>
        const string BD_CHEST = "#c9953a", BD_NK = "#3d8f8a", BD_FAME = "#8a7a3c", BD_SUMON = "#6f6a8f", BD_TUVI = "#7a4fa8", CHEST_CAP = "#e6cd92";
        const string ND_BG = "#0c161a", ND_LINE = "#1d2c32", ND_BAR = "#2a3e45", ND_PROG = "#4fb2ff", ND_DONE_BG = "#12251c", ND_DONE_BD = "#24503a";
        /// <summary>Quầng vàng mờ trong ô rương</summary>
        static readonly Color GLOW_CHEST = new Color(1, 0.8f, 0.35f, 0.4f);

        /// <summary>Số đo của tab theo cỡ màn (bảng Số đo của mục 6b): máy tính bằng px của mockup 1600 × 900, điện thoại bằng đơn vị tờ</summary>
        sealed class NdDim
        {
            /// <summary>Huy hiệu, ô quà, khoảng giữa ô, khay quà, hàng việc, nút, ấn son, dải lụa (rộng, cao, lề trái), cột điểm của việc, nút Ngày/Tuần, khoảng giữa các khối</summary>
            public float Med, Cell, Gap, Tray, Row, BtnH, BtnW, Seal, RibW, RibH, RibL, PtsW, SegH, SegPad, Body, TaskGapX, TaskGapY;
            /// <summary>Cỡ chữ: số huy hiệu, đơn vị, số trên ô, chữ dưới ô, nút, ô đã nhận, tên việc, tiến độ, điểm việc, tiêu đề, chữ phụ, ấn son, số và chữ dải lụa, số điểm lớn, chữ thường, lời nhắc, nút Ngày/Tuần</summary>
            public int FMed, FUnit, FNum, FCap, FBtn, FDone, FTask, FProg, FPts, FTitle, FSmall, FSeal, FRibNum, FRibCap, FBig, FBase, FHint, FSeg;
        }
        static readonly NdDim ND_DESK = new NdDim
        {
            Med = 84, Cell = 60, Gap = 8, Tray = 104, Row = 36, BtnH = 46, BtnW = 186, Seal = 96, RibW = 42, RibH = 92, RibL = 14, PtsW = 40, SegH = 30, SegPad = 20, Body = 8, TaskGapX = 10, TaskGapY = 6,
            FMed = 23, FUnit = 12, FNum = 14, FCap = 12, FBtn = 17, FDone = 13, FTask = 13, FProg = 14, FPts = 14, FTitle = 15, FSmall = 12, FSeal = 19, FRibNum = 18, FRibCap = 12, FBig = 22, FBase = 14, FHint = 12, FSeg = 15,
        };
        static readonly NdDim ND_LAND = new NdDim
        {
            Med = 68, Cell = 46, Gap = 5, Tray = 78, Row = 31, BtnH = 36, BtnW = 122, Seal = 76, RibW = 36, RibH = 72, RibL = 7, PtsW = 36, SegH = 28, SegPad = 16, Body = 5, TaskGapX = 8, TaskGapY = 4,
            FMed = 18, FUnit = 12, FNum = 13, FCap = 12, FBtn = 15, FDone = 12, FTask = 13, FProg = 13, FPts = 13, FTitle = 15, FSmall = 12, FSeal = 15, FRibNum = 15, FRibCap = 12, FBig = 18, FBase = 13, FHint = 12, FSeg = 15,
        };
        static readonly NdDim ND_PORT = new NdDim
        {
            Med = 62, Cell = 46, Gap = 4, Tray = 78, Row = 32, BtnH = 36, BtnW = 108, Seal = 76, RibW = 36, RibH = 72, RibL = 7, PtsW = 36, SegH = 28, SegPad = 16, Body = 6, TaskGapX = 8, TaskGapY = 4,
            FMed = 17, FUnit = 12, FNum = 13, FCap = 12, FBtn = 15, FDone = 12, FTask = 13, FProg = 13, FPts = 13, FTitle = 15, FSmall = 12, FSeal = 15, FRibNum = 15, FRibCap = 12, FBig = 18, FBase = 13, FHint = 12, FSeg = 15,
        };

        /// <summary>Một huy hiệu trên dải mốc (màn dọc tab Tuần: đầu hàng) và dấu tích khi đã nhận</summary>
        sealed class NdMile { public MedalEl M; public VisualElement Tick; public int State = -2; public bool Next; }
        /// <summary>Khay quà của mốc đang chọn (tab Ngày) hay thẻ một mốc (tab Tuần): phần tử và trạng thái đã tô</summary>
        sealed class NdBox
        {
            public int I = -1; public bool Week;
            public VisualElement Box, Zone, Cells, Seal, Rib, Notch, XpCell, Conn; public Label RibNum, Xp; public GoldBtn B; public CellFit Fit;
            public int State = -2; public double Left = -1, XpV = -1; public float Stamp = -1;
        }
        /// <summary>Một việc hôm nay: thanh, tên, tiến độ hay dấu tích, ô điểm, vạch tiến độ</summary>
        sealed class NdRow { public NdTask T; public VisualElement Box, Bar, Check, PtsBox; public Label Name, Prog, Pts; public double Shown = -1; public int Done = -1; }

        NdDim nd; NdMile[] ndMiles; NdBox[] ndBoxes; NdBox ndTray; NdRow[] ndRows;
        VisualElement ndRoot, ndFill, ndTip, ndScrim, ndDotDay, ndDotWeek; Label ndPts, ndDoneTxt;
        double ndPtsShown = -1; int ndDoneShown = -1, ndSel = -1; float ndNext, ndLast, ndScrollY; bool ndTlNull;

        public override void OnOpen(Game g) { base.OnOpen(g); ndSel = DevSel; ndScrollY = 0; tltSel = TltDevSel; System.Array.Clear(tltPick, 0, tltPick.Length); tltScrollX[0] = tltScrollX[1] = -1; }

        VisualElement NdView(Game g, bool sheet, bool tall)
        {
            var d = nd = !sheet ? ND_DESK : tall ? ND_PORT : ND_LAND; bool week = NdWeek;
            var gifts = week ? NangDong.WEEK : NangDong.DAY; int n = gifts.Length;
            ndTlNull = g.TL == null; ndPtsShown = -1; ndDoneShown = -1; ndNext = 0; ndLast = Time.unscaledTime; lastPhase = -1;
            ndTip = ndScrim = null; ndFill = null; ndTray = null; ndBoxes = null; ndRows = null; ndDoneTxt = null;
            var main = GearUi.El(); main.style.flexGrow = 1; main.style.flexShrink = 1; main.style.flexBasis = 0; main.style.minWidth = 0; main.style.minHeight = 0;
            ndRoot = main;

            // Đầu khung: hai nút Ngày, Tuần liền nhau trong một viền vàng (chấm đỏ riêng từng nút), số điểm lớn, lời nhắc bên phải (màn dọc bỏ)
            var head = Row(); head.style.flexShrink = 0;
            var seg = Row(); seg.style.flexShrink = 0; GearUi.Bg(seg, "#0a1215"); GearUi.Bd(seg, Theme.Col(GOLD2));
            ndDotDay = NdSeg(seg, "Ngày", false); ndDotWeek = NdSeg(seg, "Tuần", true);
            head.Add(seg);
            var c1 = Lbl(week ? "Tuần này" : "Hôm nay", d.FBase, Theme.TX2); c1.style.whiteSpace = WhiteSpace.NoWrap; c1.style.marginLeft = d.Body + 4; head.Add(c1);
            ndPts = Lbl("", d.FBig, "#ffffff", true); ndPts.style.whiteSpace = WhiteSpace.NoWrap; ndPts.style.marginLeft = ndPts.style.marginRight = 5; head.Add(ndPts);
            var c2 = Lbl("điểm", d.FBase, Theme.TX2); c2.style.whiteSpace = WhiteSpace.NoWrap; head.Add(c2);
            if (!tall)
            {
                var hint = Lbl(week ? "Cộng dồn điểm mỗi ngày. Làm mới 0 giờ thứ Hai." : "Làm mới lúc 0 giờ. Quà chưa nhận sẽ mất.", d.FHint, "#93a3ab");
                hint.style.flexGrow = 1; hint.style.flexShrink = 1; hint.style.flexBasis = 0; hint.style.unityTextAlign = TextAnchor.MiddleRight; hint.style.marginLeft = 8;
                hint.style.whiteSpace = WhiteSpace.NoWrap; hint.style.overflow = Overflow.Hidden; head.Add(hint);
            }
            main.Add(head);

            // Mốc đang chọn của tab Ngày: lúc mở bảng là mốc chờ nhận đầu tiên, không có thì mốc kế tiếp, hết thì mốc cuối; giữ qua Host.Refresh()
            if (!week && (ndSel < 0 || ndSel >= n))
            {
                ndSel = -1;
                for (int i = 0; i < n && ndSel < 0; i++) if (g.NdState(false, i) == NangDong.READY) ndSel = i;
                for (int i = 0; i < n && ndSel < 0; i++) if (g.NdState(false, i) == NangDong.LOCKED) ndSel = i;
                if (ndSel < 0) ndSel = n - 1;
            }

            ndMiles = new NdMile[n];
            if (week && tall)
            {
                // Màn dọc tab Tuần: không có dải ngang, sáu hàng mỗi hàng một huy hiệu ở đầu, nối nhau bằng vạch dọc
                ndBoxes = new NdBox[n];
                var sc = NdScroll(); sc.style.marginTop = d.Body;
                for (int i = 0; i < n; i++) { var r = NdWeekCard(g, gifts[i], i, true); if (i > 0) r.style.marginTop = WEEK_ROW_GAP; sc.Add(r); }
                main.Add(sc);
                return main;
            }
            var track = NdTrack(gifts, week); track.style.marginTop = d.Body; main.Add(track);
            if (week)
            {
                // Sáu thẻ, mỗi thẻ thẳng dưới huy hiệu của nó, mũi nhọn chỉ lên
                ndBoxes = new NdBox[n];
                var row = GearUi.El(); row.style.flexDirection = FlexDirection.Row; row.style.alignItems = Align.Stretch; row.style.flexGrow = 1; row.style.flexShrink = 1; row.style.minHeight = 0;
                row.style.marginTop = d.Body + 6;
                for (int i = 0; i < n; i++) { var c = NdWeekCard(g, gifts[i], i, false); if (i > 0) c.style.marginLeft = d.Gap; row.Add(c); }
                main.Add(row);
                return main;
            }

            // Tab Ngày: khay quà của mốc đang chọn, rồi danh sách việc (chỉ danh sách cuộn)
            var tray = NdTrayEl(tall); tray.style.marginTop = d.Body + 6; main.Add(tray);
            NdFillTray(g, ndSel);
            var title = Row(); title.style.flexShrink = 0; title.style.marginTop = d.Body; title.style.alignItems = Align.FlexEnd;
            title.Add(Lbl("Việc hôm nay", d.FTitle, Theme.TX2, true));
            ndDoneTxt = Lbl("", d.FSmall, "#93a3ab"); ndDoneTxt.style.marginLeft = 10; ndDoneTxt.style.marginBottom = 1; title.Add(ndDoneTxt);
            main.Add(title);
            var list = NdScroll(); list.style.marginTop = d.Body - 2;
            int cols = !sheet ? 3 : tall ? 1 : 2; var tasks = NangDong.TASKS;
            ndRows = new NdRow[tasks.Length];
            for (int r0 = 0; r0 < tasks.Length; r0 += cols)
            {
                // Mỗi hàng chia đều cols cột, hàng cuối thiếu thì chèn ô trống để thanh giữ cùng bề rộng
                var line = Row(); line.style.alignItems = Align.Stretch; line.style.flexShrink = 0; if (r0 > 0) line.style.marginTop = d.TaskGapY;
                for (int x = 0; x < cols; x++)
                {
                    VisualElement el;
                    if (r0 + x < tasks.Length) { var r = ndRows[r0 + x] = new NdRow { T = tasks[r0 + x] }; el = NdTaskEl(g, r); }
                    else el = GearUi.El();
                    el.style.flexGrow = 1; el.style.flexShrink = 1; el.style.flexBasis = 0; el.style.minWidth = 0; if (x > 0) el.style.marginLeft = d.TaskGapX;
                    line.Add(el);
                }
                list.Add(line);
            }
            main.Add(list);
            return main;
        }

        /// <summary>Khoảng giữa sáu hàng của tab Tuần màn dọc (đơn vị tờ)</summary>
        const float WEEK_ROW_GAP = 6;
        /// <summary>Dư thêm cho bề rộng lưới ô quà: vừa khít thì sai số làm tròn đẩy ô cuối hàng xuống dòng</summary>
        const float GRID_SLACK = 2;

        /// <summary>Một nút của cặp Ngày, Tuần: đang chọn nền vàng chữ nâu sẫm; trả về chấm đỏ của nút</summary>
        VisualElement NdSeg(VisualElement seg, string text, bool wk)
        {
            var d = nd; bool on = wk == NdWeek;
            var b = GearUi.El(); b.pickingMode = PickingMode.Position; b.style.height = d.SegH; b.style.paddingLeft = b.style.paddingRight = d.SegPad; b.style.justifyContent = Justify.Center;
            if (on) b.style.backgroundColor = Theme.Col("#d9a447");
            var l = Lbl(text, d.FSeg, on ? "#2a1a05" : "#93a3ab", true); l.style.whiteSpace = WhiteSpace.NoWrap; l.style.unityTextAlign = TextAnchor.MiddleCenter; b.Add(l);
            var dot = GearUi.El(); Abs(dot, null, 4, 4); dot.style.width = dot.style.height = 8; Radius(dot, 4);
            dot.style.backgroundColor = Theme.Col(Theme.NG); dot.style.display = DisplayStyle.None; b.Add(dot);
            b.AddManipulator(new Clickable(() => { if (NdWeek == wk) return; NdWeek = wk; NdTipHide(); Host.Refresh(); }));
            seg.Add(b);
            return dot;
        }

        /// <summary>Cột cuộn dọc chiếm phần còn lại; vị trí cuộn ghi lại mỗi lần cuộn và đặt lại sau lượt bố cục đầu tiên khi bảng dựng lại</summary>
        ScrollView NdScroll()
        {
            var sc = new ScrollView(ScrollViewMode.Vertical); sc.style.flexGrow = 1; sc.style.flexShrink = 1; sc.style.minHeight = 0;
            sc.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            float keep = ndScrollY;
            if (keep > 0)
            {
                EventCallback<GeometryChangedEvent> once = null;
                once = e => { sc.UnregisterCallback(once); sc.scrollOffset = new Vector2(0, keep); };
                sc.RegisterCallback(once);
            }
            sc.verticalScroller.valueChanged += v => ndScrollY = v;
            return sc;
        }

        /* =================== Dải mốc =================== */

        /// <summary>Phần vàng của dải mốc cách đều (0..1): nội suy trong từng đoạn từ mốc trước (mép trái với 0 điểm) tới mốc sau; đủ mốc cuối thì đầy</summary>
        static float NdFillAt(NdGift[] gs, double pts)
        {
            int n = gs.Length; double a = 0, x = 0;
            for (int i = 0; i < n; i++)
            {
                double c = (i + 0.5) / n;
                if (pts < gs[i].At) return (float)(x + (c - x) * System.Math.Max(0, pts - a) / (gs[i].At - a));
                a = gs[i].At; x = c;
            }
            return 1;
        }

        /// <summary>Dải mốc: thanh mảnh hết bề ngang, phần vàng có hạt thoi ở đầu; huy hiệu cách đều, tâm huy hiệu thứ i ở (i + 0,5) / n</summary>
        VisualElement NdTrack(NdGift[] gifts, bool week)
        {
            var d = nd; int n = gifts.Length;
            var box = GearUi.El(); box.style.height = d.Med; box.style.flexShrink = 0;
            var bar = GearUi.El(); Abs(bar, 0, null, 0); bar.style.top = Length.Percent(50); bar.style.height = 6; bar.style.marginTop = -3;
            GearUi.Bg(bar, "#0a1013"); GearUi.Bd(bar, Theme.Col(ND_BAR));
            ndFill = GearUi.El(); Abs(ndFill, 0, 0, null, 0); ndFill.style.width = Length.Percent(0); ndFill.style.backgroundColor = Theme.Col(GOLD);
            var tip = GearUi.El(); tip.style.position = Position.Absolute; tip.style.width = tip.style.height = 9; tip.style.right = -4.5f; tip.style.top = -2.5f;
            tip.style.backgroundColor = Theme.Col("#fff6cf"); tip.style.rotate = new Rotate(new Angle(45, AngleUnit.Degree)); ndFill.Add(tip);
            bar.Add(ndFill); box.Add(bar);
            for (int i = 0; i < n; i++)
            {
                var mi = ndMiles[i] = NdMileEl(gifts[i], i, week); var m = mi.M.Root;
                m.style.position = Position.Absolute; m.style.top = 0; m.style.left = Length.Percent((i + 0.5f) / n * 100); m.style.translate = new Translate(Length.Percent(-50), 0);
                box.Add(m);
            }
            return box;
        }

        /// <summary>Huy hiệu một mốc ghi số điểm và chữ "điểm", dấu tích xanh nhỏ ở góc dưới phải khi đã nhận; tab Ngày chạm để chọn mốc</summary>
        NdMile NdMileEl(NdGift gift, int i, bool week)
        {
            var d = nd; var mi = new NdMile();
            mi.M = Medal(Fmt.Num(gift.At), "điểm", d.Med, d.FMed, d.FUnit);
            var m = mi.M.Root; float q = d.Med / 84, ts = 20 * q;
            mi.Tick = GearUi.El(); Abs(mi.Tick, null, null, 4 * q, 4 * q); mi.Tick.style.width = mi.Tick.style.height = ts; Radius(mi.Tick, ts / 2);
            GearUi.Bg(mi.Tick, "#143524"); GearUi.Bd(mi.Tick, Theme.Col(Theme.OK)); mi.Tick.style.alignItems = Align.Center; mi.Tick.style.justifyContent = Justify.Center;
            var ck = new HudIcon("check"); ck.style.width = ck.style.height = ts * 0.62f; ck.Paint(Theme.Col(Theme.OK), Theme.Col(Theme.OK)); mi.Tick.Add(ck);
            mi.Tick.style.display = DisplayStyle.None; m.Add(mi.Tick);
            if (!week) { m.pickingMode = PickingMode.Position; int k = i; m.AddManipulator(new Clickable(() => NdSelect(k))); }
            return mi;
        }

        /* =================== Khay quà (tab Ngày) =================== */

        /// <summary>
        /// Khay quà dưới dải mốc: dải lụa màu cấp ghi "Mốc / 70" ở góc trái, hàng ô quà căn giữa (ấn son đè lên khi đã nhận), nút bên phải;
        /// màn dọc thì nút xuống dòng, rộng hết khay. Mũi nhọn ở mép trên chỉ vào huy hiệu đang chọn. Nội dung theo mốc do NdFillTray đặt
        /// </summary>
        VisualElement NdTrayEl(bool tall) => TrayEl(tall, out ndTray, NdClaimAt);

        /// <summary>Khay quà dùng chung cho tab Ngày của Năng động và tab Tháng của Tiêu Linh Thạch: box là khay vừa dựng, claim chạy khi bấm nút</summary>
        VisualElement TrayEl(bool tall, out NdBox box, System.Action<NdBox> claim)
        {
            var d = nd; var bx = box = new NdBox();
            var t = Row(); t.style.flexShrink = 0; t.style.minHeight = d.Tray; t.style.alignItems = Align.Center;
            float padL = d.RibL + d.RibW + (tall ? 7 : d == ND_DESK ? 14 : 9);
            t.style.paddingLeft = padL; t.style.paddingRight = tall ? 8 : d == ND_DESK ? 16 : 10;
            t.style.paddingTop = tall ? 8 : d == ND_DESK ? 10 : 6; t.style.paddingBottom = tall ? 8 : d == ND_DESK ? 8 : 4;
            // Màn dọc: khay thành cột, hàng ô quà ở trên, nút rộng hết khay ở dưới
            if (tall) { t.style.flexDirection = FlexDirection.Column; t.style.alignItems = Align.Stretch; }
            bx.Box = t;
            bx.Notch = GearUi.El(); bx.Notch.style.position = Position.Absolute; bx.Notch.style.top = -8; bx.Notch.style.width = bx.Notch.style.height = 14;
            bx.Notch.style.translate = new Translate(-7, 0); bx.Notch.style.rotate = new Rotate(new Angle(45, AngleUnit.Degree));
            bx.Notch.style.borderTopWidth = bx.Notch.style.borderLeftWidth = 1; t.Add(bx.Notch);
            bx.Rib = GearUi.El(); Abs(bx.Rib, d.RibL, -1); bx.Rib.style.width = d.RibW; bx.Rib.style.height = d.RibH;
            bx.Rib.style.alignItems = Align.Center; bx.Rib.style.justifyContent = Justify.Center; bx.Rib.style.paddingBottom = d.RibH * 0.11f;
            var cap = Lbl("Mốc", d.FRibCap, "#ffffff", true); cap.style.unityTextAlign = TextAnchor.MiddleCenter;
            cap.style.textShadow = new TextShadow { offset = new Vector2(0, 1), blurRadius = 2, color = new Color(0, 0, 0, 0.9f) }; bx.Rib.Add(cap);
            bx.RibNum = Lbl("", d.FRibNum, "#ffffff", true); bx.RibNum.style.unityTextAlign = TextAnchor.MiddleCenter; bx.RibNum.style.marginTop = -2;
            bx.RibNum.style.textShadow = cap.style.textShadow; bx.Rib.Add(bx.RibNum);
            t.Add(bx.Rib);
            bx.Zone = GearUi.El(); bx.Zone.style.flexGrow = 1; bx.Zone.style.flexShrink = 1; bx.Zone.style.minWidth = 0; bx.Zone.style.alignItems = Align.Center; bx.Zone.style.justifyContent = Justify.Center;
            bx.Cells = Row(); bx.Cells.style.alignItems = Align.FlexStart; bx.Cells.style.justifyContent = Justify.Center; bx.Cells.style.flexShrink = 0;
            // Hàng ô vừa bề ngang vùng giữa dải lụa và nút; khay cao theo nội dung nên giữ một hàng tới khi ô còn FIT_ROW cỡ gốc rồi mới xuống hàng
            bx.Fit = new CellFit(bx.Zone, bx.Cells) { S = d.Cell, M = d.Gap / 2, Mb = 4, NumSize = d.FNum, Caps = true, FreeH = true, Ok = FIT_ROW };
            bx.Zone.Add(bx.Cells);
            bx.Seal = SealOf(d.Seal, d.FSeal); bx.Zone.Add(bx.Seal);
            t.Add(bx.Zone);
            bx.B = GoldButton(() => claim(bx), d.BtnH, d.FBtn, d.FDone);
            if (tall) bx.B.Foot.style.marginTop = 6;
            else { bx.B.Foot.style.width = d.BtnW; bx.B.Foot.style.marginLeft = d.Gap * 2; }
            t.Add(bx.B.Foot);
            return t;
        }

        /// <summary>Đặt khay theo mốc i: màu cấp của viền, nền, dải lụa, mũi nhọn; số mốc; dựng lại hàng ô quà; trạng thái tô lại ở NdFrame</summary>
        void NdFillTray(Game g, int i)
        {
            var bx = ndTray; var gift = NangDong.DAY[i]; string tc = ND_DAY_COL[Mathf.Min(i, ND_DAY_COL.Length - 1)];
            bx.I = i; bx.Week = false; bx.State = -2; bx.Left = -1; bx.XpV = -1; bx.Stamp = -1;
            var bg = Theme.Mix(ND_BG, tc, 0.1f);
            bx.Box.style.backgroundColor = bg; GearUi.Bd(bx.Box, Theme.Mix(Theme.LINE, tc, 0.45f));
            bx.Notch.style.backgroundColor = bg; bx.Notch.style.borderTopColor = bx.Notch.style.borderLeftColor = Theme.Col(tc);
            bx.Notch.style.left = Length.Percent((i + 0.5f) / NangDong.DAY.Length * 100);
            RibbonBg(bx.Rib, tc, nd.RibW); bx.RibNum.text = Fmt.Num(gift.At);
            bx.Seal.style.display = DisplayStyle.None;
            NdCells(g, bx, gift);
        }

        /* =================== Thẻ tuần =================== */

        /// <summary>
        /// Thẻ một mốc tuần: không dải lụa (số điểm đã ở huy hiệu), ô quà xếp lưới (thường hai cột) giữa thẻ, rương đứng đầu, nút ở đáy, mũi
        /// nhọn chỉ lên huy hiệu. Màn dọc là một hàng: huy hiệu ở đầu, vạch dọc nối lên huy hiệu hàng trên, ô quà hai hàng, nút bên phải.
        /// Vùng ô quà giãn hết chỗ còn lại, CellFit chọn số cột và cỡ ô để mọi ô nằm gọn trong thẻ
        /// </summary>
        VisualElement NdWeekCard(Game g, NdGift gift, int i, bool tall)
        {
            var d = nd; string tc = ND_WEEK_COL[Mathf.Min(i, ND_WEEK_COL.Length - 1)];
            var bx = ndBoxes[i] = new NdBox { I = i, Week = true };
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
                // Ô quà cách nhau gx; máy tính có chữ dưới ô nên các cột cách xa hơn
                float gx = desk ? 10 : 4;
                bx.Fit = new CellFit(bx.Zone, bx.Cells) { S = d.Cell, M = gx / 2, Mb = 4, NumSize = d.FNum, Caps = desk };
                NdCells(g, bx, gift);
                bx.Zone.Add(bx.Seal); w.Add(bx.Zone);
                bx.B = GoldButton(() => NdClaimAt(bx), d.BtnH, d.FBtn, d.FDone); bx.B.Foot.style.marginTop = 4; w.Add(bx.B.Foot);
            }
            else
            {
                float rowH = 2 * d.Cell + 4 + 8;
                w.style.flexDirection = FlexDirection.Row; w.style.alignItems = Align.Center; w.style.height = rowH; w.style.flexShrink = 0;
                w.style.paddingLeft = 7 + d.Med + 7; w.style.paddingRight = 8; w.style.paddingTop = w.style.paddingBottom = 4;
                w.style.borderLeftWidth = 2; w.style.borderLeftColor = Theme.Col(tc);
                if (i > 0)
                {
                    // Vạch dọc nối mép dưới huy hiệu hàng trên với mép trên huy hiệu hàng này: vàng khi đã đạt mốc này
                    bx.Conn = GearUi.El(); bx.Conn.style.position = Position.Absolute; bx.Conn.style.width = 4; bx.Conn.style.left = 7 + d.Med / 2 - 2;
                    bx.Conn.style.top = -(rowH / 2 + WEEK_ROW_GAP) + d.Med / 2 - 1; bx.Conn.style.height = rowH + WEEK_ROW_GAP - d.Med + 2; w.Add(bx.Conn);
                }
                var mi = ndMiles[i] = NdMileEl(gift, i, true); var m = mi.M.Root;
                m.style.position = Position.Absolute; m.style.left = 7; m.style.top = (rowH - 2 - d.Med) / 2; w.Add(m);
                // Vùng ô quà giãn giữa huy hiệu và nút, cao bằng hàng: lưới xếp đủ cột để mọi ô vừa hai hàng (ấn son nằm giữa vùng)
                bx.Zone.style.flexGrow = 1; bx.Zone.style.flexShrink = 1; bx.Zone.style.flexBasis = 0; bx.Zone.style.minWidth = 0; bx.Zone.style.alignSelf = Align.Stretch;
                bx.Zone.style.alignItems = Align.Center; bx.Zone.style.justifyContent = Justify.Center;
                bx.Fit = new CellFit(bx.Zone, bx.Cells) { S = d.Cell, M = 2, Mb = 4, NumSize = d.FNum, Caps = false };
                NdCells(g, bx, gift);
                bx.Zone.Add(bx.Seal); w.Add(bx.Zone);
                bx.B = GoldButton(() => NdClaimAt(bx), d.BtnH, d.FBtn - 2, d.FDone); bx.B.Foot.style.width = d.BtnW;
                bx.B.Foot.style.marginLeft = 6; bx.B.Foot.style.flexShrink = 0; w.Add(bx.B.Foot);
            }
            return w;
        }

        /* =================== Ô quà =================== */

        /// <summary>
        /// Hàng ô quà của một mốc theo thứ tự rương, món hàng khác, kinh nghiệm, LT khóa, linh thạch, nguyên khí, danh vọng, sư môn, điểm luyện; loại nào
        /// bằng 0 thì bỏ ô. Ô kinh nghiệm giữ lại để NdFrame đổi số khi lên cấp. Chưa mở Tiểu Thế Giới thì ô nguyên khí xám, ghi "Chưa mở".
        /// Cỡ ô, lề, có chữ dưới ô hay không theo bx.Fit; chữ dưới ô gói trong bước ô, tối đa hai dòng (CellFit). Chạm ô hiện thẻ nổi (NdTipShow)
        /// </summary>
        void NdCells(Game g, NdBox bx, NdGift gift)
        {
            var d = nd; var fit = bx.Fit; fit.Clear(); bx.XpCell = null; bx.Xp = null; bool nkOff = g.TL == null;
            CellEl add(Texture2D tex, double v, string name, string bd, Color? glow, string goods, bool chest, bool xp = false, bool off = false)
            {
                var c = MakeCell(tex, null, Short(v), name, bd, glow, chest ? 2 : 1, d.Cell, d.FNum, d.FCap);
                c.Root.style.marginLeft = c.Root.style.marginRight = fit.M; c.Root.style.marginBottom = fit.Mb;
                if (!fit.Caps) c.Cap.style.display = DisplayStyle.None;
                else c.Cap.style.color = Theme.Col(chest ? CHEST_CAP : "#93a3ab");
                var f = c.Frame; f.pickingMode = PickingMode.Position;
                f.AddManipulator(new Clickable(() => NdTipShow(f, goods, name, xp ? g.NdXp(gift) : v, off)));
                fit.Add(c, name, off);
                return c;
            }
            void chest(string id, double n)
            {
                if (!(n > 0)) return;
                var c = add(ItemArt.Goods(id, true), n, ItemLooks.Goods(id).Name, BD_CHEST, GLOW_CHEST, id, true);
                if (DevTip) { DevTip = false; var f = c.Frame; EventCallback<GeometryChangedEvent> once = null; once = e => { f.UnregisterCallback(once); NdTipShow(f, id, null, n, false); }; f.RegisterCallback(once); }
            }
            chest(NangDong.RUONG_TG, gift.RuongTg); chest(NangDong.RUONG_NC, gift.RuongNc);
            // Món hàng khác của mốc (Cổ Linh Thạch, hạt giống, Thiên Kiêu Lệnh: chủ dự án 26/12/2026)
            if (gift.Goods != null) foreach (var (id, n, _) in gift.Goods) add(ItemArt.Goods(id, true), n, ItemLooks.Goods(id).Name, BD_SEED, null, id, false);
            if (gift.XpPerLvl > 0 || gift.XpPct > 0) { var c = add(ItemArt.KinhNghiem(true), 0, "Kinh nghiệm", BD_XP, null, null, false, xp: true); bx.XpCell = c.Root; bx.Xp = c.Num; }
            if (gift.LsK > 0) add(ItemArt.LinhThachKhoa, gift.LsK, "LT khóa", BD_LSK, null, null, false);
            if (gift.LsT > 0) add(ItemArt.LinhThach, gift.LsT, "Linh thạch", BD_LST, GLOW_LST, null, false);
            if (gift.Nk > 0)
            {
                var c = add(ItemArt.NguyenKhi(true), gift.Nk, "Nguyên khí", BD_NK, null, null, false, off: nkOff);
                if (nkOff)
                {
                    c.Icon.style.opacity = 0.3f; if (c.Icon is Image im) im.tintColor = new Color(0.6f, 0.6f, 0.6f);
                    c.Num.text = "Chưa mở"; c.Num.style.fontSize = 11; c.Num.style.color = Theme.Col("#c3ced3"); UseBody(c.Num);
                    c.Num.style.left = 0; c.Num.style.right = 0; c.Num.style.bottom = 2; c.Num.style.unityTextAlign = TextAnchor.LowerCenter; c.Num.style.unityTextOutlineWidth = 0;
                }
            }
            if (gift.Fame > 0) add(ItemArt.DanhVong(true), gift.Fame, "Danh vọng", BD_FAME, null, null, false);
            if (gift.Sumon > 0) add(ItemArt.SuMon(true), gift.Sumon, "Sư môn", BD_SUMON, null, null, false);
            if (gift.TuVi > 0) add(ItemArt.DiemLuyen(true), gift.TuVi, "Điểm luyện", BD_TUVI, null, null, false);
            // Hộp nguyên liệu sự kiện, Điểm Tiếu Y (chủ dự án 27/12/2026); ô Tiếu Y mượn tranh Vé Tiếu Y Đồng
            if (gift.Boxes > 0) add(ItemArt.Goods(SuKienThang.HOP, true), gift.Boxes, ItemLooks.Goods(SuKienThang.HOP)?.Name ?? "Hộp sự kiện", BD_SEED, null, SuKienThang.HOP, false);
            if (gift.TieuY > 0) add(ItemArt.Goods(ThoiTrang.VE_DONG, true), gift.TieuY, "Điểm Tiếu Y", BD_SEED, null, null, false);
            // Túi Quà Võ Lâm (chủ dự án chốt 30/12/2026), chạm mở thẻ món
            if (gift.Tq > 0) add(ItemArt.Goods(TuiQua.ID, true), gift.Tq, ItemLooks.Goods(TuiQua.ID)?.Name ?? "Túi Quà Võ Lâm", BD_SEED, null, TuiQua.ID, false);
            bx.XpV = -1;
        }

        /// <summary>Thẻ nổi khi chạm ô quà: tên đầy đủ và số chính xác; ô rương hiện thẻ món hàng. Chạm chỗ khác thì đóng</summary>
        void NdTipShow(VisualElement at, string goods, string name, double v, bool locked)
        {
            var g = App != null ? App.G : null; var root = ndRoot; if (g == null || root == null) return;
            NdTipHide();
            ndScrim = GearUi.El(); Abs(ndScrim, 0, 0, 0, 0); ndScrim.pickingMode = PickingMode.Position; ndScrim.AddManipulator(new Clickable(NdTipHide)); root.Add(ndScrim);
            VisualElement tip;
            // Điện thoại: thẻ rộng hơn, tranh thấp đi một nửa để thẻ vừa chiều cao khung tờ
            if (goods != null && ItemLooks.Goods(goods) != null)
            {
                bool desk = nd == ND_DESK; GearUi.ArtScale = desk ? 1 : 0.5f;
                try { tip = GearUi.GoodsCard(g, goods, desk ? 250 : 240); } finally { GearUi.ArtScale = 1; }
            }
            else
            {
                tip = GearUi.El(); GearUi.Bg(tip, Theme.BG0, 0.97f); GearUi.Bd(tip, Theme.Col(GOLD2)); Radius(tip, 3);
                tip.style.paddingLeft = tip.style.paddingRight = 10; tip.style.paddingTop = tip.style.paddingBottom = 6;
                var r = Row(); r.Add(Lbl(name, nd.FBase, Theme.TX2)); var num = Lbl(Fmt.Num(v), nd.FBase + 2, "#ffffff", true); num.style.marginLeft = 8; r.Add(num); tip.Add(r);
                if (locked) tip.Add(Lbl("Chưa mở Tiểu Thế Giới nên chưa nhận được.", nd.FSmall, Theme.TX4));
            }
            NdTipPlace(at, tip);
        }

        /// <summary>Đặt thẻ nổi tip cạnh phần tử at trong khung ndRoot (tab Năng động và Tiêu Linh Thạch dùng chung); chạm thẻ thì đóng</summary>
        void NdTipPlace(VisualElement at, VisualElement tip)
        {
            var root = ndRoot;
            tip.style.position = Position.Absolute; tip.pickingMode = PickingMode.Position; tip.AddManipulator(new Clickable(NdTipHide));
            // Đặt sau lượt bố cục đầu tiên (cần cỡ thẻ): trên ô nếu đủ chỗ, không thì dưới ô; kẹp trong khung
            var wb = at.worldBound; var top = root.WorldToLocal(new Vector2(wb.center.x, wb.yMin)); var bot = root.WorldToLocal(new Vector2(wb.center.x, wb.yMax));
            tip.style.visibility = Visibility.Hidden; bool placed = false;
            tip.RegisterCallback<GeometryChangedEvent>(e =>
            {
                if (placed) return; placed = true;
                float tw = tip.layout.width, th = tip.layout.height, W = root.layout.width, H = root.layout.height;
                float x = Mathf.Clamp(top.x - tw / 2, 2, Mathf.Max(2, W - tw - 2)), y = top.y - th - 6;
                if (y < 2) y = Mathf.Min(bot.y + 6, H - th - 2);
                tip.style.left = x; tip.style.top = Mathf.Max(2, y); tip.style.visibility = Visibility.Visible;
            });
            root.Add(tip); ndTip = tip;
        }

        void NdTipHide()
        {
            ndTip?.RemoveFromHierarchy(); ndScrim?.RemoveFromHierarchy(); ndTip = ndScrim = null;
        }

        /* =================== Việc hôm nay =================== */

        /// <summary>
        /// Lý do chưa làm được việc (null là làm được): việc sư môn cần vào phái, Linh Điền cần mở Tiểu Thế Giới. Có lý do thì tên bỏ phần
        /// ngoặc của dữ liệu ("Thu hoạch Linh Điền (Tiểu Thế Giới)") rồi gắn lý do trong ngoặc
        /// </summary>
        static string NdTaskName(Game g, NdTask t, out bool off)
        {
            string why = t.NeedSect && !g.NdCan(t) ? "cần vào phái" : (t.Id == NangDong.LINH_DIEN || t.Id == NangDong.TTG) && g.TL == null ? "chưa mở Tiểu Thế Giới" : null;
            off = why != null;
            if (why == null) return t.Name;
            string nm = t.Name; int p = nm.LastIndexOf(" (", System.StringComparison.Ordinal);
            if (p > 0 && nm.EndsWith(")", System.StringComparison.Ordinal)) nm = nm.Substring(0, p);
            return nm + " (" + why + ")";
        }

        /// <summary>Thanh một việc: tên, tiến độ "3/5" (xong thì dấu tích), ô điểm vàng "+15", vạch tiến độ 3 đơn vị ở đáy; việc chưa làm được mờ 50%</summary>
        VisualElement NdTaskEl(Game g, NdRow r)
        {
            var d = nd; var t = r.T;
            var b = Row(); b.style.height = d.Row; b.style.paddingLeft = 10; b.style.paddingBottom = 3; GearUi.Bg(b, ND_BG); GearUi.Bd(b, Theme.Col(ND_LINE));
            r.Box = b;
            r.Name = Lbl(NdTaskName(g, t, out bool off), d.FTask, "#efe6d4"); r.Name.style.flexGrow = 1; r.Name.style.flexShrink = 1; r.Name.style.flexBasis = 0; r.Name.style.minWidth = 0;
            r.Name.style.whiteSpace = WhiteSpace.NoWrap; r.Name.style.overflow = Overflow.Hidden; r.Name.style.textOverflow = TextOverflow.Ellipsis; b.Add(r.Name);
            r.Prog = Lbl("", d.FProg, Theme.TX2, true); r.Prog.style.whiteSpace = WhiteSpace.NoWrap; r.Prog.style.marginLeft = 6; b.Add(r.Prog);
            var ck = new HudIcon("check"); ck.style.width = ck.style.height = d.FProg - 1; ck.style.marginLeft = 6; ck.style.marginRight = 2; ck.Paint(Theme.Col(Theme.OK), Theme.Col(Theme.OK));
            ck.style.display = DisplayStyle.None; r.Check = ck; b.Add(ck);
            r.PtsBox = GearUi.El(); r.PtsBox.style.alignSelf = Align.Stretch; r.PtsBox.style.marginBottom = -3; r.PtsBox.style.width = d.PtsW; r.PtsBox.style.marginLeft = 8;
            r.PtsBox.style.alignItems = Align.Center; r.PtsBox.style.justifyContent = Justify.Center; r.PtsBox.style.borderLeftWidth = 1; r.PtsBox.style.borderLeftColor = Theme.Col(ND_LINE);
            r.Pts = Lbl("+" + Fmt.Num(t.Pts), d.FPts, GOLD, true); r.Pts.style.unityTextAlign = TextAnchor.MiddleCenter; r.PtsBox.Add(r.Pts); b.Add(r.PtsBox);
            r.Bar = GearUi.El(); Abs(r.Bar, 0, null, null, 0); r.Bar.style.height = 3; r.Bar.style.width = Length.Percent(0); b.Add(r.Bar);
            if (off) b.style.opacity = 0.5f;
            return b;
        }

        /* =================== Chọn mốc, nhận thưởng =================== */

        void NdSelect(int i)
        {
            var g = App != null ? App.G : null; if (g == null || ndTray == null || i == ndSel) return;
            ndSel = i; NdTipHide(); NdFillTray(g, i); NdFrame(g);
        }

        /// <summary>Bấm "Nhận thưởng": tắt nút ngay để không bấm hai lần; nhận được thì ấn son đóng xuống, bảng không dựng lại</summary>
        void NdClaimAt(NdBox bx)
        {
            var g = App != null ? App.G : null; if (g == null || bx.I < 0) return;
            bx.B.Btn.SetEnabled(false);
            if (g.NdClaim(bx.Week, bx.I)) bx.Stamp = 0; else bx.State = -2;
            NdFrame(g);
        }

        /* =================== Cập nhật mỗi khung =================== */

        /// <summary>
        /// Mỗi khung khi đang ở tab Năng động: chấm đỏ của tab và hai nút Ngày, Tuần; số điểm và phần vàng của dải; huy hiệu, khay, thẻ theo
        /// trạng thái; quầng đập 16 lần mỗi giây, ấn son đang đóng thì từng khung; tiến độ việc bốn lần mỗi giây (quái, giờ online đổi không tăng Rev)
        /// </summary>
        void NdFrame(Game g)
        {
            if (ndMiles == null) return;
            // Đổi phái thì màu nhấn đổi, mở Tiểu Thế Giới thì ô nguyên khí, việc Linh Điền đổi: dựng lại khung (hiếm khi lúc bảng đang mở)
            if (g.C.Sect != sect || (g.TL == null) != ndTlNull) { Host.Refresh(); return; }
            float now = Time.unscaledTime, dt = Mathf.Clamp(now - ndLast, 0, 0.1f); ndLast = now;
            bool week = NdWeek; var gifts = week ? NangDong.WEEK : NangDong.DAY;
            int rd = 0, rw = 0;
            for (int i = 0; i < NangDong.DAY.Length; i++) if (g.NdState(false, i) == NangDong.READY) rd++;
            for (int i = 0; i < NangDong.WEEK.Length; i++) if (g.NdState(true, i) == NangDong.READY) rw++;
            Dot(ndDotDay, rd > 0); Dot(ndDotWeek, rw > 0); Dot(ndTabDot, rd + rw > 0); Dot(tabDot, g.WelfareReady() > 0); Dot(tltTabDot, g.TltReady() > 0);

            double pts = week ? g.NdWeekPoints() : g.NdPoints();
            if (pts != ndPtsShown)
            {
                ndPtsShown = pts; ndPts.text = Fmt.Num(pts);
                if (ndFill != null) ndFill.style.width = Length.Percent(Mathf.Round(NdFillAt(gifts, pts) * 1000) / 10);
            }
            int next = -1;
            for (int i = 0; i < gifts.Length && next < 0; i++) if (g.NdState(week, i) == NangDong.LOCKED) next = i;
            int phase = (int)(now * 16); bool beat = phase != lastPhase; lastPhase = phase;
            for (int i = 0; i < ndMiles.Length; i++)
            {
                var mi = ndMiles[i]; if (mi == null) continue;
                int st = g.NdState(week, i); bool nx = i == next;
                if (st != mi.State || nx != mi.Next)
                {
                    mi.State = st; mi.Next = nx; beat = true;
                    PaintMedal(mi.M, st != NangDong.LOCKED, st == NangDong.READY, nx);
                    mi.Tick.style.display = st == NangDong.CLAIMED ? DisplayStyle.Flex : DisplayStyle.None;
                }
                if (beat && (st == NangDong.READY || nx)) PulseMedal(mi.M, now, st == NangDong.READY);
            }
            if (ndTray != null) NdBoxFrame(g, ndTray, pts, dt, now, beat);
            if (ndBoxes != null) foreach (var bx in ndBoxes) NdBoxFrame(g, bx, pts, dt, now, beat);

            if (ndRows == null || now < ndNext) return;
            ndNext = now + 0.25f; int done = 0;
            foreach (var r in ndRows)
            {
                if (r == null) continue;
                double v = g.NdProgress(r.T.Id); bool ok = v >= r.T.Need; if (ok) done++;
                if (v != r.Shown)
                {
                    r.Shown = v; r.Prog.text = Fmt.Num(v) + "/" + Fmt.Num(r.T.Need);
                    r.Bar.style.width = Length.Percent(Mathf.Clamp01((float)(v / r.T.Need)) * 100);
                }
                if ((ok ? 1 : 0) != r.Done)
                {
                    // Xong: nền và viền xanh lục, dấu tích thay số, vạch đầy màu lục, ô điểm lục
                    r.Done = ok ? 1 : 0;
                    GearUi.Bg(r.Box, ok ? ND_DONE_BG : ND_BG); GearUi.Bd(r.Box, Theme.Col(ok ? ND_DONE_BD : ND_LINE));
                    r.Name.style.color = Theme.Col(ok ? "#b8d6c5" : "#efe6d4");
                    r.Prog.style.display = ok ? DisplayStyle.None : DisplayStyle.Flex; r.Check.style.display = ok ? DisplayStyle.Flex : DisplayStyle.None;
                    r.Bar.style.backgroundColor = Theme.Col(ok ? Theme.OK : ND_PROG);
                    r.Pts.style.color = Theme.Col(ok ? Theme.OK : GOLD); r.PtsBox.style.backgroundColor = Theme.Col(ok ? Theme.OK : GOLD, 0.08f);
                    r.PtsBox.style.borderLeftColor = Theme.Col(ok ? ND_DONE_BD : ND_LINE);
                }
            }
            if (done != ndDoneShown) { ndDoneShown = done; ndDoneTxt.text = $"Xong {done}/{ndRows.Length} việc"; }
        }

        static void Dot(VisualElement dot, bool on)
        {
            if (dot == null || (dot.style.display == DisplayStyle.Flex) == on) return;
            dot.style.display = on ? DisplayStyle.Flex : DisplayStyle.None;
        }

        /// <summary>Tô khay hay thẻ theo trạng thái mốc: ô quà tối, ấn son khi đã nhận; nút "Nhận thưởng", "Còn … điểm", "Đã nhận"; viền vàng khi chờ nhận (thẻ tuần)</summary>
        void NdBoxFrame(Game g, NdBox bx, double pts, float dt, float now, bool beat)
        {
            if (bx == null || bx.I < 0) return;
            var gift = (bx.Week ? NangDong.WEEK : NangDong.DAY)[bx.I]; int st = g.NdState(bx.Week, bx.I);
            if (bx.XpCell != null)
            {
                double xp = g.NdXp(gift);
                // Cấp tối đa không có kinh nghiệm: ẩn ô, xếp lại hàng ô
                if (xp != bx.XpV) { bx.XpV = xp; bx.Xp.text = Short(xp); bx.XpCell.style.display = xp > 0 ? DisplayStyle.Flex : DisplayStyle.None; bx.Fit?.Run(true); }
            }
            if (st != bx.State)
            {
                bx.State = st; bx.Left = -1;
                bool can = st == NangDong.READY, done = st == NangDong.CLAIMED;
                bx.Cells.style.opacity = done ? 0.4f : 1;
                bx.Seal.style.display = done ? DisplayStyle.Flex : DisplayStyle.None;
                if (!done || bx.Stamp < 0) { bx.Seal.style.scale = new Scale(Vector3.one); bx.Seal.style.opacity = 1; }
                PaintBtn(bx.B, can, done); bx.B.DoneText.text = "Đã nhận";
                if (bx.Week)
                {
                    string tc = ND_WEEK_COL[Mathf.Min(bx.I, ND_WEEK_COL.Length - 1)];
                    var bg = done ? Theme.Col("#091013") : Theme.Mix(ND_BG, tc, 0.08f);
                    bx.Box.style.backgroundColor = bg; if (bx.Notch != null) bx.Notch.style.backgroundColor = bg;
                    // Chờ nhận thì viền vàng; cạnh màu cấp (mép trên của thẻ, mép trái của hàng màn dọc) giữ nguyên
                    var side = can ? Theme.Col(GOLD) : Theme.Mix(Theme.LINE, tc, 0.4f);
                    bx.Box.style.borderRightColor = bx.Box.style.borderBottomColor = side;
                    if (bx.Notch != null) bx.Box.style.borderLeftColor = side; else bx.Box.style.borderTopColor = side;
                    if (bx.Conn != null) bx.Conn.style.backgroundColor = Theme.Col(pts >= gift.At ? GOLD2 : ND_BAR);
                }
            }
            if (st == NangDong.LOCKED)
            {
                double left = System.Math.Max(0, gift.At - pts);
                if (left != bx.Left) { bx.Left = left; bx.B.Text.text = "Còn <color=#ffffff>" + Fmt.Num(left) + "</color> điểm"; }
            }
            if (st == NangDong.CLAIMED) { if (bx.Stamp >= 0) StampStep(bx.Seal, ref bx.Stamp, dt); }
            else bx.Stamp = -1;
            if (beat && st == NangDong.READY) bx.B.Glow.style.opacity = 0.35f + 0.65f * Wave(now, T_BTN);
        }
    }
}
