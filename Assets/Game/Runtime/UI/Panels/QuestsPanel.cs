using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;
using static LacKiem.Runtime.UI.GiftUi;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Bảng Thế Giới (thay bảng Nhiệm vụ, giữ id "quests" và phím J). Hình, chữ, trạng thái theo docs/thiet-ke/giao-dien/the-gioi.md và
    /// mockup Art/_Example/the-gioi/mockup (chủ dự án duyệt 25/12/2026). Hai tab lớn ở thanh tiêu đề (Nhiệm vụ, Hoạt động), ba tab con ở
    /// cột trái (màn dọc: một hàng dưới tab lớn), thân cuộn, chân bảng đứng yên có câu tình trạng bên trái và nút vàng "Tới nơi" bên phải.
    /// Bảng tự vẽ khung (Bare) để tab lớn nằm trên thanh tiêu đề ở cả ba cỡ màn. Tab Nhiệm vụ ở QuestsPanel.NhiemVu.cs, tab Hoạt động ở
    /// QuestsPanel.HoatDong.cs. Ô quà, nút vàng dùng chung với Phúc Lợi (GiftUi). Chỉ đọc state, gọi lệnh công khai của Game và App.
    /// Bảng không dựng lại theo g.Rev mà so chữ ký tiến độ (Sig), giữ vị trí cuộn khi dựng lại; tab đang xem nhớ trong phiên (biến tĩnh).
    /// </summary>
    public sealed partial class QuestsPanel : GamePanel
    {
        public override string Id => "quests";
        public override string Title => "Thế Giới";
        public override Key? Hotkey => Key.J;
        public override float Width => D_DESK.W;
        public override bool RenderOnRev => false;
        public override bool Themed => true;
        public override bool Bare => true;
        public override bool Dense => true;
        public override bool SheetFill => true;
        public override Vector2 SheetBox => Tall ? new Vector2(D_PORT.W, D_PORT.H) : new Vector2(D_LAND.W, D_LAND.H);

        /* =================== Số đo theo cỡ màn (mục 1 của tài liệu) =================== */

        /// <summary>Số đo một cỡ màn: máy tính bằng đơn vị giao diện (px của mockup), điện thoại bằng đơn vị tờ</summary>
        sealed class Dim
        {
            /// <summary>
            /// Khung; thanh tiêu đề; tab lớn (rộng, màn dọc là cao hàng tab); nút đóng; cột tab con (0 là hàng ngang), tab con cao, cách; lề;
            /// cột danh sách việc; hàng việc cao, cách; chân bảng; nút vàng; nút phụ; tranh đầu; cột quà; ô quà hoạt động và khoảng cách; ô thưởng việc
            /// </summary>
            public float W, H, Head, TabW, TabRow, Close, SubW, SubH, SubGap, Pad, ListW, Row, RowGap, Foot, BtnW, BtnH, AltW, Banner, GiftW, Cell, CellGap, QCell;
            /// <summary>Cỡ chữ: tiêu đề bảng, tab lớn, tab con, tên việc, chữ phụ, số bên phải hàng, đầu chuỗi, tên chi tiết, người giao, lời, tiêu đề nhóm, số trên ô, chữ dưới ô, nút vàng, câu tình trạng, tiêu đề trạng thái trống</summary>
            public int FTitle, FTab, FSub, FName, FSmall, FRight, FArc, FDet, FGiver, FText, FSec, FNum, FCap, FBtn, FStatus, FEmpty;
        }
        static readonly Dim D_DESK = new Dim
        {
            W = 1180, H = 692, Head = 62, TabW = 190, TabRow = 0, Close = 34, SubW = 176, SubH = 48, SubGap = 10, Pad = 16, ListW = 341, Row = 55, RowGap = 7, Foot = 76,
            BtnW = 182, BtnH = 40, AltW = 110, Banner = 162, GiftW = 344, Cell = 46, CellGap = 7, QCell = 50,
            FTitle = 27, FTab = 19, FSub = 17, FName = 16, FSmall = 13, FRight = 16, FArc = 16, FDet = 25, FGiver = 13, FText = 16, FSec = 16, FNum = 13, FCap = 13, FBtn = 18, FStatus = 15, FEmpty = 27,
        };
        static readonly Dim D_LAND = new Dim
        {
            W = 800, H = 430, Head = 42, TabW = 132, TabRow = 0, Close = 28, SubW = 112, SubH = 40, SubGap = 9, Pad = 10, ListW = 236, Row = 46, RowGap = 5, Foot = 52,
            BtnW = 132, BtnH = 34, AltW = 84, Banner = 62, GiftW = 238, Cell = 33, CellGap = 4, QCell = 38,
            FTitle = 20, FTab = 15, FSub = 14, FName = 14, FSmall = 12, FRight = 14, FArc = 14, FDet = 19, FGiver = 12, FText = 14, FSec = 14, FNum = 12, FCap = 12, FBtn = 15, FStatus = 13, FEmpty = 18,
        };
        static readonly Dim D_PORT = new Dim
        {
            W = 470, H = 900, Head = 40, TabW = 0, TabRow = 46, Close = 28, SubW = 0, SubH = 40, SubGap = 6, Pad = 12, ListW = 0, Row = 50, RowGap = 6, Foot = 62,
            BtnW = 150, BtnH = 38, AltW = 90, Banner = 168, GiftW = 0, Cell = 46, CellGap = 7, QCell = 44,
            FTitle = 20, FTab = 16, FSub = 15, FName = 15, FSmall = 12, FRight = 15, FArc = 15, FDet = 21, FGiver = 12, FText = 14, FSec = 15, FNum = 13, FCap = 12, FBtn = 16, FStatus = 13, FEmpty = 21,
        };

        /// <summary>Màu: kẻ, nền thanh tiêu đề, nền và viền ô thường, nền tab con chưa chọn, chữ tên việc, vàng của chữ "Khóa", nút vàng chờ</summary>
        const string LINE = "#1f3036", HEAD_BG = "#0a1519", ROW_BG = "#0d191d", ROW_BD = "#1f3036", SUB_BD = "#2c4048", NAME = "#f0e6cf", LOCK = "#b5964f", WAIT = "#3a3a3a";
        /// <summary>Viền ô quà theo loại (mockup the-gioi): kinh nghiệm, linh thạch khóa, linh thạch, bình máu, sư môn, danh vọng, trang bị</summary>
        const string BD_XP = "#2f6a49", BD_LSK = "#4f7c9c", BD_LST = "#9c3f36", BD_POT = "#7a3b3b", BD_SUMON = "#6f6a8f", BD_FAME = "#8a7a3c", BD_GEAR = "#3d6aa8";
        /// <summary>Quầng đỏ mờ trong ô linh thạch (không khóa), như Phúc Lợi</summary>
        static readonly Color GLOW_LST = new Color(1, 0.35f, 0.27f, 0.45f);

        /* =================== Tab đang xem (nhớ trong phiên) =================== */

        /// <summary>Bốn tab lớn; Tổ đội (QuestsPanel.ToDoi.cs) thêm 31/12/2026 khi bảng theo dõi ở màn ngoài ẩn hẳn, không có tab con</summary>
        public const int T_NV = 0, T_HD = 1, T_SK = 2, T_TD = 3, TABS = 4;
        public const int S_CHINH = 0, S_PHU = 1, S_NGAY = 2;
        /// <summary>Tab lớn đang xem; tab con của từng tab lớn; việc đang chọn của từng tab con Nhiệm vụ. Lần đầu mở là Nhiệm vụ, Chính tuyến</summary>
        public static int Tab;
        public static readonly int[] SubOf = new int[TABS];
        static readonly string[] SelOf = new string[3];
        static readonly string[] NV_SUBS = { "Chính tuyến", "Phụ tuyến", "Hằng ngày" };
        /// <summary>Tab con Sự Kiện: Sự kiện tháng (QuestsPanel.SuKien.cs), Tụ Bảo Trai (QuestsPanel.TuBaoTrai.cs, chủ dự án 29/12/2026)</summary>
        static readonly string[] SK_SUBS = { "Sự kiện tháng", TuBaoTrai.NAME };
        public const int SK_THANG = 0, SK_TBT = 1;
        /// <summary>Tab con Hoạt động: ba hoạt động cũ, năm phó bản theo cấp vào, rồi các thẻ thêm sau (thứ tự khớp H_BOSS … H_YV, H_BSM, H_LH, H_NS, H_MT, H_STD, H_HK, H_TL, H_TTD, H_THU, H_CTU, H_TMT, H_QHC, H_DC)</summary>
        static readonly string[] HD_SUBS = { "Boss thế giới", "Tàng Kiếm", "Chiến trường", "Vạn Kiếm Trũng", "Địa Huyền Cung", "Thái Nhất Tháp", "Lương Sơn", "Kiếm Đãng", "Boss sư môn", "Lan Hoa, Anh Tử", "Ngôi Sao, Bảo Hạp", "Mật thất sư môn", "Sát Thủ Đường", "Hoàng Kim", "Thế Lực", "Thông Thiên Đỉnh", "Thái Hư", "Cuối tuần", "Thiên Môn Trận", "Quần hùng chiến", "Đội chiến" };

        Dim d; bool sheet, tall; double rev = -1, sig = -1;
        /// <summary>Khung ngoài: thẻ nổi khi chạm ô quà gắn vào đây</summary>
        VisualElement root, tip, scrim;
        /// <summary>Vùng cuộn danh sách, chi tiết và vị trí cuộn giữ lại khi dựng lại cùng tab con</summary>
        ScrollView listSc, detSc; Vector2 listKeep, detKeep; int keepFor = -1;
        /// <summary>Màn dọc: vừa chạm một việc, sau lần dựng tới cuộn tới phần chi tiết</summary>
        bool toDetail;

        public override void OnOpen(Game g) { rev = g.Rev; sig = Sig(g); autoSig = AutoSig(g); listSc = detSc = null; listKeep = detKeep = Vector2.zero; keepFor = -1; toDetail = false; }

        /// <summary>Trạng thái các nút Auto của danh sách Hằng ngày (truy nã quái, việc sư môn, truy nã sát thủ, đưa thư); auto tự dừng thì dựng lại cho nút đổi chữ</summary>
        int autoSig = -1;
        int AutoSig(Game g) { var b = App?.B; return b == null ? 0 : (b.Hunt ? 1 : 0) | (b.SectRun ? 2 : 0) | (b.KillerRun ? 4 : 0) | (g.C.Bot?.LetterJobs == true ? 8 : 0) | (b.PlantRun ? 16 : 0); }

        /// <summary>Chữ ký những gì bảng hiện: tiến độ nhiệm vụ, cấp, truy nã, sư môn, đưa thư; đổi thì dựng lại</summary>
        static double Sig(Game g)
        {
            var c = g.C; double s = c.Lvl * 7 + c.Qdone.Count * 1009 + c.Bounty.N * 13 + (c.Bounty.On ? 5 : 0) + c.Bounty.Done * 31 + c.Quests.Count * 100003 + g.BountyToday() * 53;
            foreach (var kv in c.Quests) s += (kv.Value.Step * 1000 + kv.Value.N) * (kv.Key.Length + 1);
            var sm = g.Sumon; s += (sm.Task.On ? 17 + sm.Task.N * 19 + sm.Task.Need * 23 : 0) + sm.Streak * 29 + sm.Today * 37 + sm.Done * 41 + (c.Sect == "tanthu" ? 0 : 43);
            s += g.DuaThuDone() * 59 + (g.DuaThuTo()?.Length ?? 0) * 61 + (g.DuaThuOpen() ? 67 : 0) + (g.Dead ? 71 : 0);
            // Truy nã sát thủ (dòng Hằng ngày): trạng thái lượt; số đồng đội (tên tab Tổ đội)
            s += g.StState * 73 + g.Allies.Count * 79;
            // Trồng cây (dòng Hằng ngày): số cây đang đứng, cây đã chín, số đã thu hôm nay
            foreach (var x in c.Plants) s += 83 + (g.PlantStage(x) == 3 ? 89 : 0);
            foreach (var pd in Plants.ALL) s += g.PlantHarvested(pd.Id) * 97;
            return s;
        }

        public override void Frame(Game g)
        {
            // Đồng hồ và trạng thái của tab Hoạt động, chấm đỏ của tab lớn Hoạt động: mỗi giây
            HdTick(g);
            // Tab Tổ đội: thanh máu, người gục mỗi khung; đội đổi người thì dựng lại
            TdFrame(g);
            int au = AutoSig(g); if (au != autoSig) { autoSig = au; Host.Refresh(); return; }
            if (g.Rev == rev) return; rev = g.Rev;
            double s = Sig(g); if (s != sig) { sig = s; Host.Refresh(); }
        }

        /* =================== Khung =================== */

        public override void Render(Game g)
        {
            var c = g.C; Theme.Use(c.Sect); var tone = Theme.Of(c.Sect); live = this;
            sheet = Sheet; tall = sheet && Tall; d = !sheet ? D_DESK : tall ? D_PORT : D_LAND;
            // Giữ vị trí cuộn khi dựng lại cùng tab con; đổi tab thì về đầu
            int at = Tab * 16 + SubOf[Tab];
            if (keepFor == at) { if (listSc != null) listKeep = listSc.scrollOffset; if (detSc != null) detKeep = detSc.scrollOffset; }
            else { listKeep = detKeep = Vector2.zero; keepFor = at; }
            listSc = detSc = null; tip = scrim = null; hdTag = footStatus = null;
            hdKey = HdKeyOf(g, null); hdSec = Math.Floor(c.Epoch / 1000);

            root = GearUi.El(); root.pickingMode = PickingMode.Position; root.style.alignItems = Align.Stretch;
            if (sheet) { root.style.flexGrow = 1; root.style.flexShrink = 1; root.style.minHeight = 0; } else root.style.height = d.H;
            root.style.backgroundColor = Theme.Col(Theme.BG0); Border(root, tone.Ac, 0.5f); Radius(root, 3);
            var glow = GearUi.El(); Abs(glow, -4, -4, -4, -4); Border(glow, tone.Ac2, 0.06f + tone.Aura * 0.25f, 3); Radius(glow, 6); root.Add(glow);

            root.Add(Header(g, tone));
            var main = GearUi.El(); main.style.flexGrow = 1; main.style.flexShrink = 1; main.style.minHeight = 0; main.style.alignItems = Align.Stretch;
            main.style.flexDirection = tall ? FlexDirection.Column : FlexDirection.Row;
            // Sự Kiện có hai tab con từ 29/12/2026 (Sự kiện tháng, Tụ Bảo Trai) nên cũng có cột tab con như hai tab lớn kia; Tổ đội không có tab con
            if (Tab != T_TD) main.Add(SubBar(g));
            var content = GearUi.El(); content.style.flexGrow = 1; content.style.flexShrink = 1; content.style.flexBasis = 0; content.style.minWidth = 0; content.style.minHeight = 0;
            content.style.alignItems = Align.Stretch;
            main.Add(content);
            root.Add(main);
            if (Tab == T_HD) HoatDong(g, content); else if (Tab == T_SK) { if (SubOf[T_SK] == SK_TBT) TbtCard(g, content); else SuKien(g, content); }
            else if (Tab == T_TD) ToDoi(g, content); else NhiemVu(g, content);

            // Bốn góc ngoặc màu nhấn, đè lên mép khung như các bảng theo token
            var deco = GearUi.El(); Abs(deco, 0, 0, 0, 0); GearUi.Corners(deco, Theme.Col(tone.Ac, 0.9f), sheet ? 14 : 18, 2, 4); root.Add(deco);
            Body.Add(root);
        }

        /// <summary>Thanh tiêu đề: tên bảng bên trái, bốn tab lớn giữa khung (màn dọc: hàng riêng bên dưới), nút đóng bên phải</summary>
        VisualElement Header(Game g, Theme.Tone tone)
        {
            var box = GearUi.El(); box.style.flexShrink = 0;
            var head = Row(); head.style.height = d.Head; head.style.paddingLeft = d.Pad + 10; head.style.paddingRight = d.Pad - 4;
            head.style.backgroundColor = Theme.Col(HEAD_BG); head.style.borderBottomWidth = 1; head.style.borderBottomColor = Theme.Col(LINE);
            Radius(head, 0); head.style.borderTopLeftRadius = head.style.borderTopRightRadius = 3;
            var title = Lbl("Thế Giới", d.FTitle, "#f3dfae", true); title.style.letterSpacing = 1; title.style.whiteSpace = WhiteSpace.NoWrap; title.style.flexGrow = 1; head.Add(title);
            if (!tall)
            {
                // Bốn tab lớn căn giữa khung, cao bằng thanh tiêu đề
                var tabs = Row(); Abs(tabs, 0, 0, 0, 0); tabs.style.justifyContent = Justify.Center; tabs.style.alignItems = Align.Stretch;
                for (int i = 0; i < TABS; i++) tabs.Add(BigTab(g, i, d.TabW));
                head.Add(tabs);
            }
            var close = Btn("×", () => Host.Close(), Theme.BG2, sheet ? 20 : 22);
            close.style.width = close.style.height = d.Close; close.style.flexShrink = 0; close.style.color = Theme.Col(Theme.TX2);
            close.style.paddingLeft = close.style.paddingRight = close.style.paddingTop = close.style.paddingBottom = 0; close.style.marginLeft = close.style.marginRight = 0;
            GearUi.Bd(close, Theme.Col(Theme.TX4, 0.8f)); Radius(close, 2);
            head.Add(close);
            box.Add(head);
            if (tall)
            {
                var tabs = Row(); tabs.style.height = d.TabRow; tabs.style.alignItems = Align.Stretch; tabs.style.borderBottomWidth = 1; tabs.style.borderBottomColor = Theme.Col(LINE);
                for (int i = 0; i < TABS; i++) { var t = BigTab(g, i, 0); t.style.flexGrow = 1; t.style.flexBasis = 0; tabs.Add(t); }
                box.Add(tabs);
            }
            return box;
        }

        /// <summary>Tab lớn: đang chọn thì nền vàng mờ, vạch vàng ở đáy; chấm đỏ nhô ở góc trên phải khi có tab con đang có chấm</summary>
        VisualElement BigTab(Game g, int i, float w)
        {
            bool on = Tab == i;
            var b = GearUi.El(); b.pickingMode = PickingMode.Position; b.style.justifyContent = Justify.Center; b.style.alignItems = Align.Center;
            if (w > 0) b.style.width = w;
            if (on)
            {
                b.style.backgroundColor = Theme.Col(GOLD, 0.10f);
                var bar = GearUi.El(); Abs(bar, 0, null, 0, 0); bar.style.height = 3; bar.style.backgroundColor = Theme.Col(GOLD); b.Add(bar);
            }
            var l = Lbl(i == T_NV ? "Nhiệm vụ" : i == T_HD ? "Hoạt động" : i == T_TD ? TdTabName(g) : SuKienThangTalk.TAB, d.FTab, on ? "#fff6d8" : Theme.TX3, true); l.style.whiteSpace = WhiteSpace.NoWrap; b.Add(l);
            if (i == T_NV ? NvDot(g) : i == T_HD ? HdDot(g) : i == T_SK && SkDot(g)) b.Add(Dot(8, 8));
            int k = i; b.AddManipulator(new Clickable(() => { if (Tab == k) return; Tab = k; Host.Refresh(); }));
            return b;
        }

        /// <summary>Chấm đỏ cỡ 8 đặt ở góc trên phải (top, right tính từ mép phần tử cha; âm là nhô ra ngoài)</summary>
        VisualElement Dot(float top, float right)
        {
            float s = sheet ? 7 : 8;
            var dot = GearUi.El(); Abs(dot, null, top, right); dot.style.width = dot.style.height = s; Radius(dot, s / 2); dot.style.backgroundColor = Theme.Col(Theme.NG);
            return dot;
        }

        /// <summary>
        /// Tab con: cột trái (máy tính, màn ngang) hay hàng dưới tab lớn (màn dọc). Đang chọn: nền vàng mờ, viền vàng, vạch sáng bên trái. Tab
        /// Hoạt động có tám tab con: màn ngang hạ cao và khoảng cách để cột vừa khung, màn dọc xếp bốn nút một hàng
        /// </summary>
        VisualElement SubBar(Game g)
        {
            var names = Tab == T_HD ? HD_SUBS : Tab == T_SK ? SK_SUBS : NV_SUBS;
            bool many = names.Length > 3; int per = tall && many ? 4 : names.Length;
            float sh = d.SubH, gap = d.SubGap; int fs = many && sheet ? d.FSub - (tall ? 1 : 2) : d.FSub;
            if (many && sheet) { sh = tall ? d.SubH - 4 : 34; gap = tall ? d.SubGap : 5; }
            // Cột tab con nhiều mục (máy tính, màn ngang): cuộn dọc thay vì thu nhỏ cho vừa khung; chữ và nút to gấp SUB_BIG lần cỡ cũ cho dễ bấm
            // (chủ dự án 28/12/2026), cột rộng theo cùng tỉ lệ để tên dài như "Ngôi Sao, Bảo Hạp" vẫn một dòng. Giữ vị trí cuộn khi bảng dựng lại
            bool scroll = many && !tall;
            if (scroll) { fs = Mathf.RoundToInt(fs * SUB_BIG); sh = Mathf.Round(fs * 2.1f); gap = sheet ? 6 : 8; if (subSc != null) subKeep[subScTab] = subSc.scrollOffset; }
            var box = GearUi.El(); box.style.flexShrink = 0;
            if (tall)
            {
                box.style.flexDirection = FlexDirection.Row; box.style.flexWrap = Wrap.Wrap; box.style.paddingLeft = box.style.paddingRight = d.Pad; box.style.paddingTop = d.Pad - 2; box.style.paddingBottom = 4;
                if (many) box.style.justifyContent = Justify.SpaceBetween;
            }
            else
            {
                // Màn ngang nhiều tab: lề cột hẹp lại để tên dài (Vạn Kiếm Trũng, Địa Huyền Cung) vừa nút
                box.style.width = scroll ? Mathf.Round(d.SubW * SUB_BIG) : d.SubW; box.style.paddingLeft = box.style.paddingRight = sheet && many ? 6 : d.Pad; box.style.paddingTop = sheet && many ? d.Pad - 2 : d.Pad + 2;
                box.style.borderRightWidth = 1; box.style.borderRightColor = Theme.Col(LINE);
            }
            VisualElement into = box, selB = null;
            if (scroll)
            {
                subSc = Ui.Scroll(); subScTab = Tab; subSc.style.minHeight = 0; box.style.paddingRight = 2; box.Add(subSc); into = subSc.contentContainer;
                into.style.paddingRight = sheet ? 6 : 10; into.style.paddingBottom = d.Pad;
            }
            for (int i = 0; i < names.Length; i++)
            {
                bool on = SubOf[Tab] == i;
                var b = GearUi.El(); b.pickingMode = PickingMode.Position; b.style.height = sh; b.style.justifyContent = Justify.Center; b.style.alignItems = Align.Center; Radius(b, 2);
                if (tall && many)
                {
                    // Bốn nút một hàng, chia đều bề ngang trừ ba khoảng cách; hàng sau cách hàng trên một khoảng
                    b.style.width = new Length((100f - 3f * 1.4f) / per, LengthUnit.Percent); if (i >= per) b.style.marginTop = gap;
                }
                else if (tall) { b.style.flexGrow = 1; b.style.flexBasis = 0; if (i > 0) b.style.marginLeft = d.SubGap; }
                else if (i > 0) b.style.marginTop = gap;
                if (on)
                {
                    b.style.backgroundColor = Theme.Col(GOLD, 0.14f); GearUi.Bd(b, Theme.Col(GOLD2));
                    var bar = GearUi.El(); Abs(bar, 0, 6, null, 6); bar.style.width = 3; bar.style.backgroundColor = Theme.Col(GOLD); b.Add(bar);
                }
                else { b.style.backgroundColor = Theme.Col(ROW_BG); GearUi.Bd(b, Theme.Col(SUB_BD)); }
                var l = Lbl(names[i], fs, on ? "#fff6d8" : Theme.TX2, true); l.style.whiteSpace = WhiteSpace.NoWrap; b.Add(l);
                if (Tab == T_NV ? SubDot(g, i) : Tab == T_SK ? SkSubDot(g, i) : HdSubDot(g, i)) b.Add(Dot(scroll ? 2 : -4, scroll ? 2 : -4));
                int k = i; b.AddManipulator(new Clickable(() => { if (SubOf[Tab] == k) return; SubOf[Tab] = k; Host.Refresh(); }));
                into.Add(b); if (on) selB = b;
            }
            if (scroll)
            {
                // Dựng lại thì về đúng chỗ đang cuộn; lần đầu mở mà tab đang chọn nằm dưới khung thì cuộn tới nó
                var sc = subSc; var keep = subKeep[Tab]; var sel = selB;
                sc.schedule.Execute(() => { if (keep != Vector2.zero) sc.scrollOffset = keep; else if (sel != null) sc.ScrollTo(sel); });
            }
            return box;
        }

        /// <summary>Cỡ chữ, cao nút và bề rộng cột tab con nhiều mục khi cuộn, so với cỡ cũ (chủ dự án 28/12/2026: "khoảng 1,5 lần")</summary>
        const float SUB_BIG = 1.5f;
        /// <summary>Cột tab con đang cuộn và vị trí cuộn của từng tab lớn, giữ qua các lần bảng dựng lại</summary>
        ScrollView subSc; int subScTab; readonly Vector2[] subKeep = new Vector2[4];

        /* =================== Chân bảng =================== */

        /// <summary>Nội dung chân bảng: câu tình trạng và giọng (0 thường, 1 xanh, 2 đỏ, 3 mờ), nút Tới nơi, nút phụ bên trái nó (Bỏ việc)</summary>
        sealed class Foot
        {
            public string Status; public int Tone; public bool CanGo; public Action Go; public string Alt; public Action AltFn;
        }

        static string ToneCol(int t) => t == 1 ? Theme.OK : t == 2 ? Theme.NG : t == 3 ? Theme.TX3 : Theme.TX2;

        /// <summary>Chân bảng đứng yên: câu tình trạng bên trái (xanh khi xong, đỏ khi không đi được), nút phụ, nút vàng "Tới nơi" (bấm thì đóng bảng rồi đi)</summary>
        VisualElement FootEl(Foot f)
        {
            var row = Row(); row.style.height = d.Foot; row.style.flexShrink = 0; row.style.borderTopWidth = 1; row.style.borderTopColor = Theme.Col(LINE);
            row.style.paddingLeft = tall ? d.Pad : d.Pad + 14; row.style.paddingRight = d.Pad + 8;
            var st = Lbl(f.Status ?? "", d.FStatus, ToneCol(f.Tone)); st.style.flexGrow = 1; st.style.flexShrink = 1; st.style.flexBasis = 0; st.style.marginRight = 10;
            if (f.Tone == 2) UseBold(st);
            row.Add(st); footStatus = st;
            if (f.Alt != null)
            {
                var alt = GearUi.BtnSub(f.Alt, () => f.AltFn?.Invoke(), d.FStatus); alt.style.height = d.BtnH - 4; alt.style.minWidth = d.AltW; alt.style.flexShrink = 0; alt.style.marginRight = 10;
                row.Add(alt);
            }
            var gb = GoldButton(() => { if (!f.CanGo || f.Go == null) return; Host.Close(); f.Go(); }, d.BtnH, d.FBtn, d.FStatus, 1);
            gb.Foot.style.width = d.BtnW; gb.Text.text = "Tới nơi";
            bool can = f.CanGo && f.Go != null;
            gb.Btn.SetEnabled(can); gb.Bg.style.unityBackgroundImageTintColor = can ? Color.white : Theme.Col(WAIT);
            if (!gb.Art) gb.Bg.style.backgroundColor = Theme.Col(can ? "#e8b54a" : "#1a2327");
            gb.Text.style.color = Theme.Col(can ? "#3a2306" : Theme.TX3);
            row.Add(gb.Foot);
            return row;
        }

        /* =================== Ô quà =================== */

        /// <summary>
        /// Một món thưởng hiện bằng ô tranh: tranh, tên dưới ô, số lượng (NoNum: không ghi số), viền, quầng, món hàng (thẻ món khi chạm), dòng thêm
        /// của thẻ nổi (phẩm chất của món trang bị)
        /// </summary>
        sealed class Gift
        {
            public Texture2D Tex; public string Name, Bd, Goods, Note, NoteCol, Head; public double N; public bool NoNum, Tint; public float Bw = 1; public Color? Glow;
            /// <summary>Món trang bị xem trước (món mẫu, không vào túi): chạm ô mở thẻ đồ, Head là dòng đầu thẻ</summary>
            public Item Gear;
        }

        static Gift GiftOf(Texture2D tex, string name, double n, string bd, Color? glow = null) => new Gift { Tex = tex, Name = name, N = n, Bd = bd, Glow = glow };

        /// <summary>
        /// Hàng ô quà cỡ s, xuống dòng khi hết chỗ; caps là có tên nhỏ dưới ô (tab Nhiệm vụ), tab Hoạt động không có. Chạm ô hiện thẻ nổi (tên,
        /// số chính xác, thẻ món hàng hay thẻ đồ), ô đang mở sáng viền. Ô nền tối ngả màu phẩm chất khi Tint
        /// </summary>
        VisualElement Cells(List<Gift> gifts, float s, bool caps = true)
        {
            var row = Row(true); row.style.alignItems = Align.FlexStart; row.style.marginLeft = -d.CellGap / 2;
            foreach (var gf in gifts)
            {
                var ce = MakeCell(gf.Tex, null, gf.NoNum || gf.N <= 1 ? "" : Short(gf.N), gf.Name, gf.Bd, gf.Glow, gf.Bw, s, d.FNum, d.FCap, 1);
                ce.Root.style.marginLeft = ce.Root.style.marginRight = d.CellGap / 2; ce.Root.style.marginBottom = 4;
                ce.Cap.style.color = Theme.Col("#93a3ab"); ce.Cap.style.width = s + d.CellGap; ce.Cap.style.marginLeft = ce.Cap.style.marginRight = -d.CellGap / 2;
                if (!caps) { ce.Cap.style.display = DisplayStyle.None; ce.Root.style.marginBottom = d.CellGap; }
                if (gf.Tint) ce.Frame.style.backgroundColor = Theme.Mix("#0d171b", gf.Bd, 0.2f);
                var f = ce.Frame; f.pickingMode = PickingMode.Position; f.userData = gf; var x = gf;
                f.AddManipulator(new Clickable(() => TipShow(f, x)));
                row.Add(ce.Root);
            }
            return row;
        }

        /// <summary>Thẻ nổi khi chạm ô quà: món hàng thì thẻ món chung (không kèm nút), còn lại tên và số chính xác. Chạm lại hay chạm chỗ khác thì đóng</summary>
        void TipShow(VisualElement at, Gift gf)
        {
            var g = App != null ? App.G : null; var host = root; if (g == null || host == null) return;
            bool same = tip != null && tip.userData == (object)gf; TipHide(); if (same) return;
            scrim = GearUi.El(); Abs(scrim, 0, 0, 0, 0); scrim.pickingMode = PickingMode.Position; scrim.AddManipulator(new Clickable(TipHide)); host.Add(scrim);
            VisualElement t;
            if (gf.Gear != null)
            {
                GearUi.ArtScale = sheet ? 0.5f : 1;
                try { t = GearUi.Card(g, gf.Gear, gf.Head ?? "Trang bị", false, false, null, null, sheet ? 240 : 280); } finally { GearUi.ArtScale = 1; }
            }
            else if (gf.Goods != null && ItemLooks.Goods(gf.Goods) != null)
            {
                GearUi.ArtScale = sheet ? 0.5f : 1;
                try { t = GearUi.GoodsCard(g, gf.Goods, sheet ? 240 : 250); } finally { GearUi.ArtScale = 1; }
            }
            else
            {
                t = GearUi.El(); GearUi.Bg(t, Theme.BG0, 0.97f); GearUi.Bd(t, Theme.Col(GOLD2)); Radius(t, 3);
                t.style.paddingLeft = t.style.paddingRight = 10; t.style.paddingTop = t.style.paddingBottom = 6;
                t.style.maxWidth = sheet ? 230 : 290;
                var r = Row(); r.Add(Lbl(gf.Name, d.FText, Theme.TX2));
                if (!gf.NoNum) { var num = Lbl(Fmt.Num(gf.N), d.FText + 2, "#ffffff", true); num.style.marginLeft = 8; r.Add(num); }
                t.Add(r);
                if (gf.Note != null) { var nl = Lbl(gf.Note, d.FSmall, gf.NoteCol ?? gf.Bd); nl.style.marginTop = 2; t.Add(nl); }
            }
            t.userData = gf;
            t.style.position = Position.Absolute; t.pickingMode = PickingMode.Position; t.AddManipulator(new Clickable(TipHide));
            // Ô đang mở sáng viền
            at.style.borderLeftColor = at.style.borderRightColor = at.style.borderTopColor = at.style.borderBottomColor = Theme.Col(GOLD);
            var lit = at; t.RegisterCallback<DetachFromPanelEvent>(_ => GearUi.Bd(lit, Theme.Col(gf.Bd), gf.Bw));
            // Đặt sau lượt bố cục đầu tiên (cần cỡ thẻ): trên ô nếu đủ chỗ, không thì dưới ô; kẹp trong khung
            var wb = at.worldBound; var top = host.WorldToLocal(new Vector2(wb.center.x, wb.yMin)); var bot = host.WorldToLocal(new Vector2(wb.center.x, wb.yMax));
            t.style.visibility = Visibility.Hidden; bool placed = false;
            t.RegisterCallback<GeometryChangedEvent>(e =>
            {
                if (placed) return; placed = true;
                float tw = t.layout.width, th = t.layout.height, W = host.layout.width, H = host.layout.height;
                float x = Mathf.Clamp(top.x - tw / 2, 2, Mathf.Max(2, W - tw - 2)), y = top.y - th - 6;
                if (y < 2) y = Mathf.Min(bot.y + 6, H - th - 2);
                t.style.left = x; t.style.top = Mathf.Max(2, y); t.style.visibility = Visibility.Visible;
            });
            host.Add(t); tip = t;
        }

        void TipHide() { tip?.RemoveFromHierarchy(); scrim?.RemoveFromHierarchy(); tip = scrim = null; }

        /* =================== Phần tử chung =================== */

        /// <summary>Vùng cuộn dọc của bảng (thanh cuộn mảnh vàng); minHeight 0 để co theo khung</summary>
        static ScrollView ScrollBox()
        {
            var s = Scroll(); s.style.minHeight = 0; s.style.flexBasis = 0;
            return s;
        }

        /// <summary>Đường kẻ ngang mảnh</summary>
        static VisualElement Hr(float my)
        {
            var e = GearUi.El(); e.style.height = 1; e.style.flexShrink = 0; e.style.backgroundColor = Theme.Col(LINE); e.style.marginTop = e.style.marginBottom = my;
            return e;
        }

        /* =================== DevShot =================== */

        /// <summary>
        /// DevShot (-lk-panel "thegioi_&lt;cảnh&gt;"): dựng sẵn tiến độ để chụp rồi trả id bảng. Cảnh tab Nhiệm vụ: chinh (chuỗi Tân thủ xong,
        /// chuỗi Ba bức thư làm được 6 hồi, đang làm Người Liêu bí ẩn), phu (Phụ tuyến trống), ngay (truy nã đủ số chờ trả), xong (đang xem việc
        /// đã xong). Cảnh tab Hoạt động (thoát Thử võ công để không vướng "đang bận"): boss (boss đang ra, đồng hồ nhân vật đặt 5 phút sau giờ
        /// ra đầu tiên của hôm nay), boss0 (chưa tới giờ: 3:12:08 trước giờ ra thứ hai), tk (Tàng Kiếm, đã vào 1 lượt), tk60 (thêm mức 60), ct
        /// (Chiến trường, phe Tống); hậu tố "_tip" mở sẵn thẻ nổi của ô món hàng đầu tiên (boss) hay ô trang bị đầu tiên (tk, ct); hậu tố "20"
        /// (boss20, tk20, ct20) đặt nhân vật cấp 20 (cảnh boss khác nâng tạm lên 90 nếu dưới cấp 79), cảnh Hoạt động sau đó trả lại cấp cũ. Cảnh Hoạt động tạm bỏ trạng thái Thử võ công lúc
        /// bảng mở (để không vướng "đang bận") và trả lại khi đóng bảng, để App không lưu nhân vật thử vào ô 9 của DevShot. Cảnh nhân vật mới:
        /// moi (cấp 1, Tân Thủ, đang làm việc Tân thủ đầu tiên, tab Chính tuyến), moingay (Hằng ngày), moict (Chiến trường); ngaydai (Hằng ngày,
        /// đang săn truy nã con quái có tên dài nhất, soi dòng phụ cắt bằng dấu ba chấm). Các cảnh này để cuối danh sách. Năm phó bản: vkt, dhc,
        /// tnt, tnth (bản Anh Hùng), ls, yv, yvh (bản Anh Hùng), nhân vật tạm lên cấp 99 (yvh: 100) để thấy được cả năm, trả lại cấp cũ ở cảnh
        /// sau như cảnh cấp 20. Cảnh bấm thử Tới nơi: go_bounty (truy nã đang săn), go_bountyok (đủ số), go_sect, go_letter, go_boss, go_tk, go_ct,
        /// go_vkt, go_dhc, go_tnt, go_ls, go_yv (DevShot bấm bằng DevPress). Thế Lực (QuestsPanel.TheLuc.cs, TlSeed): tl (đã vào Đại Lý, độ cống
        /// hiến tuần đủ mức thấp mà chưa lĩnh), tl0 (chưa vào thế lực), tlqd (như tl, đồng hồ nhân vật đặt 5 phút sau giờ Quân Đoàn ra); bấm thử
        /// bằng go_tl, go_tlqd. Chỉ để chụp.
        /// </summary>
        static double devLvl;
        static LacKiem.Sim.Char devTesting;
        /// <summary>Bảng vừa dựng (DevPress bấm nút của bảng này)</summary>
        static QuestsPanel live;

        /// <summary>Chân bảng của việc hay hoạt động đang chọn (như lần dựng gần nhất)</summary>
        Foot CurFoot(Game g)
        {
            if (Tab == T_TD) return null;
            if (Tab == T_HD || Tab == T_SK) { var st = Tab == T_SK ? SkCurSt(g) : HdState(g, Mathf.Clamp(SubOf[T_HD], 0, HD_SUBS.Length - 1)); return new Foot { Status = st.Status, Tone = st.Tone, CanGo = st.CanGo && !g.Dead, Go = st.Go }; }
            string key = SelOf[SubOf[T_NV]]; return key != null ? Detail(g, key)?.Foot : null;
        }

        /// <summary>
        /// DevShot ("thegioi_go_&lt;việc&gt;"): bấm "Tới nơi" của việc hay hoạt động đang chọn như người chơi (đóng bảng rồi đi); bấm lại được khi
        /// bảng đã đóng (lần đầu Thần hành, lần sau đi bộ tới nơi). Trả câu tình trạng lúc bấm, hay lý do nút xám, để ghi log
        /// </summary>
        public static string DevPress(Game g)
        {
            var p = live; if (p == null || p.App == null) return "chưa dựng bảng";
            // Luôn đóng bảng (trả lại Thử võ công nếu DevSeed tạm bỏ), để App không lưu nhân vật thử vào ô 9 khi bảng mở lâu; xét nút lúc tạm bỏ
            // Thử võ công như người chơi thường (không thì Boss, Chiến trường báo "đang bận"), xét xong trả lại ngay
            p.Host?.Close();
            var keep = g.Testing; g.Testing = null; Foot f;
            try { f = p.CurFoot(g); } finally { g.Testing = keep; }
            if (f == null) return "không có việc đang chọn";
            if (!f.CanGo || f.Go == null) return "nút xám: " + f.Status;
            f.Go(); return "bấm: " + f.Status;
        }

        /// <summary>DevShot: chỗ nhân vật đang đứng (map, ô), NPC và bãi quái gần nhất, để so với đích của nút Tới nơi</summary>
        public static string DevWhere(Game g)
        {
            var p = g.Player; string npc = "không có", camp = "không có"; double nd = 0, cd = 0, bn = 1e9, bc = 1e9;
            foreach (var n in World.NpcsOf(g.Map.Def.Id)) { double dd = Math.Sqrt((n.X - p.X) * (n.X - p.X) + (n.Y - p.Y) * (n.Y - p.Y)); if (dd < bn) { bn = nd = dd; npc = n.Name; } }
            if (g.Map.Camps != null) foreach (var cp in g.Map.Camps) { double dd = Math.Sqrt((cp.X - p.X) * (cp.X - p.X) + (cp.Y - p.Y) * (cp.Y - p.Y)); if (dd < bc) { bc = cd = dd; camp = World.MOBS[cp.Mob]?.Name ?? cp.Mob; } }
            return $"đứng ở {g.Map.Def.Id} ({g.Map.Def.Name}) ô {p.X:0.0},{p.Y:0.0}; NPC gần nhất {npc} cách {nd:0.0}; bãi gần nhất {camp} cách {cd:0.0}; còn {p.Path?.Count ?? 0} bước";
        }

        public override void OnClose()
        {
            // DevShot: trả lại trạng thái Thử võ công đã tạm bỏ (DevSeed), App thôi lưu định kỳ
            if (devTesting != null && App != null && App.G != null && App.G.Testing == null) App.G.Testing = devTesting;
            devTesting = null;
        }
        public static string DevSeed(Game g, string tag)
        {
            var c = g.C; string k = tag.Substring(tag.IndexOf('_') + 1);
            c.Quests.Clear(); c.Qdone.Clear();
            foreach (var q in QuestsJx2.QUESTS) if (q.Arc == QuestsJx2.ARC) c.Qdone.Add(q.Id);
            foreach (var id in new[] { "b1", "b2", "v1", "v2", "v3", "k1" }) if (Quests.QUEST[id] != null) c.Qdone.Add(id);
            if (Quests.QUEST["k2"] != null) c.Quests["k2"] = new QState { Step = 0, N = 0 };
            // Truy nã đủ số, chờ trả: quái và bãi lấy bãi đầu tiên có quái của map ngoài đầu tiên
            foreach (var kv in World.MAP)
            {
                var m = kv.Value; if (m.Town == true || m.Camps == null || m.Camps.Count == 0 || World.MOBS[m.Camps[0].Mob] == null || !World.Open(m.Id)) continue;
                c.Bounty.On = true; c.Bounty.Map = m.Id; c.Bounty.Mob = m.Camps[0].Mob; c.Bounty.Need = 24; c.Bounty.N = 24; break;
            }
            if (k.StartsWith("moi", StringComparison.Ordinal))
            {
                // Nhân vật mới: cấp 1 chưa vào phái, chưa xong việc nào, chưa nhận truy nã
                c.Lvl = 1; c.Sect = "tanthu"; c.Branch = ""; devLvl = 0; c.Qdone.Clear(); c.Quests.Clear(); c.Bounty.On = false;
                if (Quests.QUEST[QuestsJx2.FIRST] != null) c.Quests[QuestsJx2.FIRST] = new QState { Step = 0, N = 0 };
                k = k == "moingay" ? "ngay" : k == "moict" ? "ct" : "chinh";
            }
            // Bấm thử Tới nơi (DevShot "thegioi_go_<việc>"): ba việc hằng ngày (truy nã đang săn, truy nã đủ số, sư môn, đưa thư) và ba hoạt động
            string go = k.StartsWith("go_", StringComparison.Ordinal) ? k.Substring(3) : null;
            if (go != null)
            {
                // Đi thật tới bãi quái, NPC: trả cấp cũ, đầy máu, bất tử như cảnh boss của DevShot (WbSeed) để không gục dọc đường
                if (devLvl > 0) { c.Lvl = devLvl; devLvl = 0; }
                var pl = g.Player; if (pl.State == "dead") pl.State = "idle"; pl.Hp = pl.St.HpMax;
                if (!pl.Buffs.Exists(x => x.Id == "shot_vo_dich")) pl.Buffs.Add(new Buff { Id = "shot_vo_dich", Name = "Chụp", T = 1e6, Dur = 1e6, Inv = true, Good = true });
                if (go == "bounty") c.Bounty.N = 3;
                if (go == "bounty" || go == "bountyok" || go == "sect" || go == "letter") { SelOf[S_NGAY] = go == "bountyok" ? "bounty" : go; k = "ngay"; }
                else k = go;
            }
            if (k == "ngaydai")
            {
                // Truy nã đang săn con quái có tên dài nhất trong các bãi
                string best = null, bmap = null;
                foreach (var kv in World.MAP)
                {
                    var m = kv.Value; if (m.Camps == null || !World.Open(m.Id)) continue;
                    foreach (var cp in m.Camps) { var md = World.MOBS[cp.Mob]; if (md != null && (best == null || md.Name.Length > World.MOBS[best].Name.Length)) { best = cp.Mob; bmap = m.Id; } }
                }
                if (best != null) { c.Bounty.On = true; c.Bounty.Map = bmap; c.Bounty.Mob = best; c.Bounty.Need = 25; c.Bounty.N = 7; }
                k = "ngay";
            }
            showDone = k == "xong";
            bool tipOn = k.EndsWith("_tip", StringComparison.Ordinal); if (tipOn) k = k.Substring(0, k.Length - 4);
            bool lv20 = k.EndsWith("20", StringComparison.Ordinal) && !k.StartsWith("tk60", StringComparison.Ordinal); if (lv20) k = k.Substring(0, k.Length - 2);
            // Năm phó bản: tnth, yvh là bản Anh Hùng của Thái Nhất Tháp, Kiếm Đãng
            string pbk = k == "tnth" ? "tnt" : k == "yvh" ? "yv" : k;
            int pbi = pbk == "vkt" ? H_VKT : pbk == "dhc" ? H_DHC : pbk == "tnt" ? H_TNT : pbk == "ls" ? H_LS : pbk == "yv" ? H_YV : pbk == "ttd" ? H_TTD : pbk == "thu" ? H_THU : -1;
            bool hd = k.StartsWith("boss", StringComparison.Ordinal) || k.StartsWith("tk", StringComparison.Ordinal) || k == "ct" || k == "tmt" || k == "qhc" || k == "dc" || k == "bsm" || k == "lh" || k == "ns" || k == "hk" || k == "tl" || k == "tl0" || k == "tlqd" || k == "ctu" || pbi >= 0;
            if (k.StartsWith("sk", StringComparison.Ordinal)) { SkSeed(g, k); return "quests"; }
            if (k.StartsWith("tbt", StringComparison.Ordinal)) { TbtSeed(g, k); return "quests"; }
            Tab = hd ? T_HD : T_NV;
            SubOf[T_NV] = k == "phu" ? S_PHU : k == "ngay" ? S_NGAY : S_CHINH;
            SubOf[T_HD] = pbi >= 0 ? pbi : k.StartsWith("tk", StringComparison.Ordinal) ? H_TK : k == "ct" ? H_CT : k == "tmt" ? H_TMT : k == "qhc" ? H_QHC : k == "dc" ? H_DC : k == "bsm" ? H_BSM : k == "lh" ? H_LH : k == "ns" ? H_NS : k == "hk" ? H_HK : k.StartsWith("tl", StringComparison.Ordinal) ? H_TL : k == "ctu" ? H_CTU : H_BOSS;
            if (go == null) SelOf[S_CHINH] = SelOf[S_PHU] = SelOf[S_NGAY] = null;
            if (hd)
            {
                if (g.Testing != null) { devTesting = g.Testing; g.Testing = null; }
                if (lv20) { if (devLvl <= 0) devLvl = c.Lvl; c.Lvl = 20; } else if (devLvl > 0) { c.Lvl = devLvl; devLvl = 0; }
                // Cảnh boss đủ điều kiện: nhân vật thử dưới cấp mở hộp thì tạm nâng lên 90 như cảnh boss của DevShot (WbSeed)
                if (!lv20 && k.StartsWith("boss", StringComparison.Ordinal) && c.Lvl < WorldBoss.OPEN_LVL) { devLvl = c.Lvl; c.Lvl = 90; }
                double day = Economy.DayOf(c.Epoch);
                if (k == "boss") { c.Mats[Game.WB_DONE] = 0; c.Epoch = WorldBoss.SlotStart(day, 0) + 300e3; }
                if (k == "boss0") c.Epoch = WorldBoss.SlotStart(day, 1) - (3 * 3600 + 12 * 60 + 8) * 1000.0;
                TkTier = k == "tk60" ? 60 : 0; if (k.StartsWith("tk", StringComparison.Ordinal)) c.Daily.Tk = 1;
                if (k == "ct" && string.IsNullOrEmpty(c.Side)) c.Side = Points.SIDE_TONG;
                // Phó bản: tạm lên cấp 99 (Địa Huyền Cung nhận tới 99), bản Anh Hùng Kiếm Đãng cấp 100; nút bản đặt theo cảnh
                if (pbi >= 0) { if (devLvl <= 0) devLvl = c.Lvl; c.Lvl = k == "yvh" ? YenVan.HERO_LVL : DiaHuyenCung.LVL_MAX; }
                TntMode = k == "tnth" ? ThaiNhatThap.HERO : ThaiNhatThap.NORMAL; YvMode = k == "yvh" ? YenVan.HERO : YenVan.NORMAL;
                if (k.StartsWith("tl", StringComparison.Ordinal)) TlSeed(g, k);
                DevTip = tipOn ? (k.StartsWith("boss", StringComparison.Ordinal) || pbi >= 0 ? "goods" : "gear") : null;
            }
            g.Rev++;
            return "quests";
        }
    }
}
