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
    /// Khung bảng Tủ áo theo ảnh mẫu của chủ dự án (bảng "Tủ áo Thiên Biến Tiếu" của bản JX2 điện thoại, chủ dự án chốt 29/12/2026;
    /// docs/thiet-ke/giao-dien/thoi-trang.md). Cửa sổ xanh ngọc tự vẽ (Bare): tiêu đề giữa khung trên, nút đóng góc phải; cột trái là các nút
    /// hình thoi (Ngoại trang, Thú cưỡi như mẫu, rồi Trang sức, Uẩn Linh, Quyến rũ, Phong Hoa, Cổ Linh giữ các phần game đã có); hàng thẻ
    /// trên; bên trái giữa là khung tròn mặc thử có hai nút xoay; bên phải là danh sách nhóm thả xuống (thanh xanh có tam giác, chạm thì mở
    /// ra các món dạng dòng tối); dải dưới là 5 ô món đã chọn để mua, dòng tiêu hao, ba ô thời hạn, lời nhắc và nút xác nhận.
    /// Mọi số đo là điểm ảnh của ảnh mẫu (khung 1.681 × 1.115) nhân K theo cỡ màn; màn dọc xếp chồng theo chiều đứng.
    /// Chạm một món là mặc thử (chân dung mặc đồ đang mặc, các món trong 5 ô và món đang chọn), chạm đôi là cho vào hay bỏ khỏi 5 ô.
    /// Nút xác nhận mua cả 5 ô theo luật mua của từng món (5 ô trống thì mua món đang chọn); mặc thử chỉ là hình, không đổi đồ
    /// </summary>
    public sealed partial class TuAoPanel
    {
        /* =================== Mục, thẻ =================== */

        /// <summary>Mục ở cột trái: Ngoại trang, Thú cưỡi (như mẫu), Trang sức, Uẩn Linh, Quyến rũ, Phong Hoa, Cổ Linh</summary>
        public const int M_NT = 0, M_TC = 1, M_TS = 2, M_UL = 3, M_QR = 4, M_PH = 5, M_CL = 6;
        static readonly string[] RAIL = { "Ngoại trang", "Thú cưỡi", "Trang sức", "Uẩn Linh", "Quyến rũ", "Phong Hoa", "Cổ Linh" };
        /// <summary>Ấn của nút hình thoi (UiIcons, Resources/Ui/Icons)</summary>
        static readonly string[] RAIL_ICON = { "ngoai_trang", "len_ngua", "van_suc", "kham", "qua", "doi", "mua" };
        /// <summary>
        /// Các thẻ của từng mục theo thứ tự trên hàng thẻ. Tên thẻ theo [TypeInfo_*] của ini Tủ áo client JX2 (ui/b22321f7): Ngoại trang
        /// "Thời trang mới", "Tủ áo nhỏ", "Thu ngoại trang"; Thú cưỡi "Trà mã hộ thị", "Lễ thượng vãn lai"; Trang sức "Thất bảo tháp thụ",
        /// "Tiểu tiểu ngọc lâu"
        /// </summary>
        static readonly int[][] PAGES =
        {
            new[] { T_BAN, T_CO, T_THU }, new[] { T_TRA, T_NGUA }, new[] { T_TS, T_TS_CO }, new[] { T_UL }, new[] { T_QR }, new[] { T_PH }, new[] { T_CL },
        };
        static string PageName(int t) => t switch
        {
            T_BAN => "Thời trang mới", T_CO => "Tủ áo nhỏ", T_THU => "Thu ngoại trang", T_TRA => "Trà mã hộ thị", T_NGUA => "Lễ thượng vãn lai",
            T_TS => "Thất bảo tháp thụ", T_TS_CO => "Tiểu tiểu ngọc lâu", T_UL => "Uẩn Linh", T_QR => "Tiệm quyến rũ", T_PH => "Tiệm Phong Hoa", _ => "Tiệm Cổ Linh",
        };
        static int RailOf(int t) { for (int i = 0; i < PAGES.Length; i++) if (Array.IndexOf(PAGES[i], t) >= 0) return i; return 0; }

        /* =================== Món trong danh sách =================== */

        /// <summary>
        /// Một món của danh sách thả xuống: khóa (duy nhất trong thẻ), tên, nhóm, chữ phụ mờ bên phải dòng, "[Không bán]"; loại tiền (null là
        /// không mua được), giá theo hạn (3 số: 1 Tuần, 1 Tháng, Vĩnh cửu) hay một giá; hạn cố định (−1 là người chơi chọn ở ba ô); lý do chưa
        /// mua và lệnh mua theo hạn (trả tên món đã nhận, null là hỏng); mẫu mặc thử, thú cưỡi thử; icon cho 5 ô; thẻ xem trước (máy tính);
        /// Dev là mã DevShot chọn sẵn (mã món, id thú cưỡi, mã hàng JX2)
        /// </summary>
        sealed class Ent
        {
            public string Key, Name, Group, Sub, Dev;
            public bool NotSale;
            public string Cur;
            public double[] Cost;
            public int Mode = -1;
            public Func<int, string> Why;
            public Func<int, string> Buy;
            public IList<ItemTpl> Tpls;
            public string Mount;
            public Texture2D Icon; public double Q;
            /// <summary>
            /// Tranh lớn 120 px của món (ItemArt.Jx2IconOf), chỉ hỏi khi ô giỏ vẽ món: danh sách dựng Ent cho mọi ngoại trang của dáng (hàng
            /// trăm món), hỏi tranh lớn ngay lúc dựng thì bản web tải hết chúng dù chỉ 5 ô hiện icon. Null thì dùng Icon
            /// </summary>
            public Func<Texture2D> BigIcon;
            public Func<VisualElement> Card;
            public double Price(int m) => Cost == null || Cost.Length == 0 ? 0 : Cost[Mathf.Clamp(m, 0, Cost.Length - 1)];
        }

        /// <summary>Nhóm của danh sách: tên thanh, các món; Body là phần dựng riêng thay cho các dòng món (hàng chọn phối phương uẩn linh)</summary>
        sealed class Grp { public string Name; public readonly List<Ent> Items = new List<Ent>(); public Func<VisualElement> Body; }

        /// <summary>Loại tiền của dải dưới (tên hiển thị theo moneyType của ini: Điểm thưởng, Điểm Phong Hoa…); "" là không tốn gì</summary>
        const string CUR_TY = "Điểm thưởng", CUR_VANG = "Vàng", CUR_LS = "Linh thạch", CUR_QR = "Điểm quyến rũ", CUR_PH = "Điểm Phong Hoa", CUR_CL = "Cổ Linh Thạch", CUR_FREE = "";

        /// <summary>Số đang có theo loại tiền (tiền tính bằng vàng)</summary>
        static double Have(Game g, string cur) => cur switch
        {
            CUR_TY => g.TtPoints, CUR_VANG => Math.Floor(g.C.Money / TrangBiBo.Money(1)), CUR_LS => g.C.LsT, CUR_QR => Math.Floor(g.TqrUsable),
            CUR_PH => Math.Floor(g.TsPoints), CUR_CL => g.TclCoLinh, _ => 0,
        };

        /// <summary>Chữ nút xác nhận theo thẻ (Strings_* của ini: Mua, Lấy), Thu ở thẻ thu vào, Đổi ở các tiệm</summary>
        static string Confirm(int t) => t switch { T_CO or T_TS_CO => "Lấy", T_THU => "Thu", T_QR or T_PH or T_CL => "Đổi", _ => "Mua" };

        /// <summary>Khóa món đang chọn, 5 ô đã chọn để mua (khóa món), hạn đang chọn ở ba ô (mặc định 1 Tuần như mẫu)</summary>
        string cur; readonly List<string> cart = new List<string>(); int mode;
        /// <summary>Nhóm đang mở theo thẻ</summary>
        readonly Dictionary<int, HashSet<string>> open = new Dictionary<int, HashSet<string>>();
        HashSet<string> Open(int t) { if (!open.TryGetValue(t, out var s)) open[t] = s = new HashSet<string>(); return s; }
        /// <summary>Lần chạm trước (khóa, giờ) để nhận chạm đôi: bảng dựng lại sau mỗi lần chạm nên ClickEvent.clickCount không dùng được</summary>
        string lastTap; float lastTapT;
        const float DOUBLE_TAP = 0.45f;
        /// <summary>Món của thẻ đang dựng theo khóa</summary>
        readonly Dictionary<string, Ent> ents = new Dictionary<string, Ent>();

        /// <summary>DevShot: các mã cho vào 5 ô ở lần dựng kế (soi dải dưới có món đã chọn)</summary>
        public static string[] DevCart;

        /* =================== Số đo theo ảnh mẫu =================== */

        /// <summary>Khung mẫu 1.681 × 1.115 điểm ảnh; hộp nội dung đặt ở (193, 170) cỡ 1.465 × 925</summary>
        const float SW = 1681, SH = 1115, CX = 193, CY = 170, CW = 1465, CH = 925;
        /// <summary>Hệ số đổi điểm ảnh mẫu ra đơn vị bảng; màn dọc</summary>
        float K = 0.68f; bool port;
        float P(float px) => px * K;
        int F(float px) => Mathf.Max(port ? 13 : 11, Mathf.RoundToInt(px * K));
        /// <summary>Bề ngang màn dọc (đơn vị tờ)</summary>
        float portW = 520;

        public override bool Bare => true;
        public override bool Dense => true;
        public override bool SheetFill => true;
        public override bool RenderOnRev => true;
        /// <summary>Máy tính: khung đúng tỉ lệ mẫu, cỡ theo K</summary>
        public override float Width => port ? portW : SW * K;
        public override Vector2 SheetBox => port ? new Vector2(portW, 0) : new Vector2(SW * K, SH * K);

        /// <summary>K theo cỡ màn: máy tính tối đa 0,68 (khung 1.143 × 758), tờ ngang lấp khoảng 96% chiều cao tờ</summary>
        void PickK()
        {
            port = Sheet && Tall;
            if (port) { float rw = Host.RoomW; portW = rw > 0 ? Mathf.Min(rw, 600) : 520; K = 0.5f; return; }
            float k;
            if (!Sheet) { k = 0.68f; float rh = Host.RoomH, rw = Host.RoomW; if (rh > 0) k = Mathf.Min(k, rh / SH); if (rw > 0) k = Mathf.Min(k, rw / SW); }
            else { k = 0.5f; float sh = Host.SheetH, rw = Host.RoomW; if (sh > 0) k = Mathf.Min(k, sh * 0.96f / SH); if (rw > 0) k = Mathf.Min(k, rw / SW); }
            K = Mathf.Max(0.34f, k);
        }

        /* =================== Màu theo ảnh mẫu =================== */

        /// <summary>
        /// Nền khung, cột trái, hộp nội dung, viền khung; thanh nhóm (nền, sáng mép trên, kẻ dưới, chữ, tam giác); dòng món (nền, kẻ, viền
        /// chọn); viền danh sách; ô vuông; chữ; vàng cam Vĩnh cửu; thoi đang chọn và thường
        /// </summary>
        const string WIN = "#3e585b", RAIL_BG = "#26373a", BOX = "#425d60", EDGE = "#1b2a2d",
            BAR = "#3f8572", BAR_HI = "#6fb8a2", BAR_LO = "#264e45", BAR_TX = "#f2fbf6", TRI = "#f1c873",
            ROW = "#24363a", ROW_LN = "#182528", ROW_SEL = "#5ee6d2", LIST_BD = "#8cc2b4", LIST_BG = "#385355",
            CELL = "#22343a", TX = "#f4f1e8", ORANGE = "#f2b13f", DIA_ON = "#4f9d89", DIA_ON_BD = "#b2ecd8", DIA_OFF = "#203034", DIA_OFF_BD = "#557576",
            TAB_ON = "#5c9e88", TAB_ON_BD = "#a9e9d1", TAB_OFF = "#2a3b3f", TAB_OFF_BD = "#4f6a6c", RED = "#ff7a6a", GREEN = "#8ff0a8";

        /// <summary>Chữ viền đen như chữ trong ini của client (BorderColor 0,0,0)</summary>
        Label T(string t, float px, string col, bool bold = true)
        {
            var l = Lbl(t ?? "", F(px), col, bold);
            l.style.unityTextOutlineColor = Color.black; l.style.unityTextOutlineWidth = 0.16f;
            l.style.whiteSpace = WhiteSpace.NoWrap; l.style.overflow = Overflow.Hidden; l.style.textOverflow = TextOverflow.Ellipsis;
            l.style.paddingLeft = l.style.paddingRight = l.style.paddingTop = l.style.paddingBottom = 0;
            l.style.marginLeft = l.style.marginRight = l.style.marginTop = l.style.marginBottom = 0;
            return l;
        }

        static VisualElement Box(float x, float y, float w, float h, bool pick = false)
        {
            var e = new VisualElement { pickingMode = pick ? PickingMode.Position : PickingMode.Ignore };
            e.style.position = Position.Absolute; e.style.left = x; e.style.top = y; if (w > 0) e.style.width = w; if (h > 0) e.style.height = h;
            return e;
        }

        /* =================== Khung =================== */

        /// <summary>Dựng cả cửa sổ: tiêu đề, nút đóng, cột trái, hàng thẻ, hộp nội dung (khung tròn, danh sách, dải dưới)</summary>
        void Window(Game g, List<Grp> groups)
        {
            var root = new VisualElement { pickingMode = PickingMode.Position };
            root.style.backgroundColor = Theme.Col(WIN); Border(root, EDGE, 1, Mathf.Max(1, P(3))); Radius(root, P(10));
            if (port) { root.style.width = portW; root.style.flexGrow = 1; root.style.flexShrink = 1; root.style.minHeight = 0; }
            else { root.style.width = SW * K; root.style.height = SH * K; root.style.flexShrink = 0; }
            // Viền sáng mảnh phía trong như khung client
            var inner = Box(P(4), P(4), -1, -1); inner.style.right = P(4); inner.style.bottom = P(4); Border(inner, "#6d9a93", 0.35f, 1); Radius(inner, P(8)); root.Add(inner);

            if (port) PortBody(g, root, groups);
            else
            {
                root.Add(RailCol(g));
                var tabs = Tabs(); tabs.style.position = Position.Absolute; tabs.style.left = P(CX); tabs.style.top = P(85); root.Add(tabs);
                var box = Box(P(CX), P(CY), P(CW), P(CH));
                box.style.backgroundColor = Theme.Col(BOX); Border(box, "#2f4649", 1, 1); Radius(box, P(6));
                if (tab == T_UL) UlBody(g, box); else CatalogBody(g, box, groups);
                root.Add(box);
            }
            root.Add(TitleBar());
            var close = Jx2Win.ArtBtn("btn_close", "Đóng", () => Host.Close(), Mathf.Max(1.1f, P(54) / 24f));
            close.style.position = Position.Absolute; close.style.right = P(10); close.style.top = P(8); root.Add(close);
            Body.Add(root);
        }

        /// <summary>Tiêu đề giữa khung trên: thanh bo tròn xanh ngọc, hai hình thoi nhỏ ở hai đầu, chữ "Tủ áo Thiên Biến Tiếu"</summary>
        VisualElement TitleBar()
        {
            float w = port ? Mathf.Min(portW * 0.7f, 320) : P(600), h = port ? 34 : P(64);
            var t = new VisualElement { pickingMode = PickingMode.Ignore };
            t.style.position = Position.Absolute; t.style.top = port ? 2 : P(-2); t.style.left = Length.Percent(50); t.style.translate = new Translate(-w / 2, 0);
            t.style.width = w; t.style.height = h; t.style.alignItems = Align.Center; t.style.justifyContent = Justify.Center;
            t.style.backgroundColor = Theme.Col("#3d7d70"); Border(t, "#9fd8c6", 0.9f, Mathf.Max(1, P(2.5f))); Radius(t, h / 2);
            var hi = Box(h * 0.3f, 2, -1, h * 0.42f); hi.style.right = h * 0.3f; hi.style.backgroundColor = Theme.Col("#ffffff", 0.10f); Radius(hi, h / 3); t.Add(hi);
            for (int i = 0; i < 2; i++)
            {
                float s = h * 0.26f; var d = Box(i == 0 ? h * 0.28f : w - h * 0.28f - s, (h - s) / 2, s, s);
                d.style.rotate = new Rotate(45); Border(d, "#d6f4ea", 0.9f, Mathf.Max(1, P(2.5f))); t.Add(d);
            }
            var l = T("Tủ áo Thiên Biến Tiếu", port ? 34 : 36, "#f3fff8"); l.style.letterSpacing = port ? 0.5f : P(2); if (port) l.style.fontSize = 17;
            t.Add(l);
            return t;
        }

        /// <summary>Cột trái tối: nút hình thoi cho từng mục; hai nút đầu cỡ và chỗ như mẫu, năm nút sau nhỏ hơn để vừa khung</summary>
        VisualElement RailCol(Game g)
        {
            var col = Box(0, P(70), P(171), -1); col.style.bottom = P(3); col.style.left = P(3);
            col.style.backgroundColor = Theme.Col(RAIL_BG); col.style.borderBottomLeftRadius = P(8);
            int on = RailOf(tab);
            for (int i = 0; i < RAIL.Length; i++)
            {
                // Tâm thoi theo mẫu ở 140, 280 điểm ảnh tính từ mép trên khung; năm thoi sau từ 440, mỗi thoi cách 108
                bool big = i < 2; float cy = big ? 140 + 140 * i : 440 + 108 * (i - 2);
                col.Add(Diamond(i, on == i, big ? 110 : 80, P(85), P(cy - 70), big ? 27 : 23));
            }
            return col;
        }

        /// <summary>Nút hình thoi của mục i: thoi xoay 45 độ (đang chọn xanh sáng viền nhạt, thường tối), ấn ở giữa, tên dưới; diag là đường chéo (điểm ảnh mẫu)</summary>
        VisualElement Diamond(int i, bool on, float diag, float cx, float cy, float font)
        {
            float d = P(diag), s = d / 1.4142f;
            var b = new VisualElement { pickingMode = PickingMode.Position };
            b.style.position = Position.Absolute; b.style.left = cx - d / 2 - P(20); b.style.top = cy - d / 2; b.style.width = d + P(40); b.style.height = d + P(font + 14);
            b.style.alignItems = Align.Center;
            var dia = Box((d + P(40) - s) / 2, (d - s) / 2, s, s);
            dia.style.rotate = new Rotate(45); dia.style.backgroundColor = Theme.Col(on ? DIA_ON : DIA_OFF);
            Border(dia, on ? DIA_ON_BD : DIA_OFF_BD, 1, Mathf.Max(1, P(on ? 3 : 2))); Radius(dia, P(4));
            var dhi = Box(P(3), P(3), s * 0.5f, s * 0.5f); dhi.style.backgroundColor = Theme.Col("#ffffff", on ? 0.12f : 0.05f); dia.Add(dhi);
            b.Add(dia);
            var seal = UiIcons.Seal(RAIL_ICON[i], d * 0.56f); seal.style.position = Position.Absolute; seal.style.left = (d + P(40) - d * 0.56f) / 2; seal.style.top = d * 0.22f;
            if (!on) seal.style.unityBackgroundImageTintColor = new Color(0.62f, 0.7f, 0.7f, 1);
            b.Add(seal);
            var l = T(RAIL[i], font, on ? "#ffffff" : "#cfdcd8"); l.style.position = Position.Absolute; l.style.top = d * 0.86f; l.style.left = 0; l.style.right = 0;
            l.style.unityTextAlign = TextAnchor.MiddleCenter; b.Add(l);
            int k = i;
            b.RegisterCallback<ClickEvent>(_ => { if (RailOf(tab) == k) return; tab = PAGES[k][0]; NewTab(); Host.Refresh(); });
            return b;
        }

        /// <summary>Đổi thẻ: bỏ món đang chọn, 5 ô, lời nhắn; hạn về 1 Tuần</summary>
        void NewTab() { cur = null; cart.Clear(); mode = 0; ClearSel(); Msg = null; Note = null; lastTap = null; }

        /// <summary>Hàng thẻ trên: nút thẻ của khung client (分页按钮: khung 1 đang chọn, 0 thường; tô xanh theo mẫu), cỡ 208 × 62 điểm ảnh mẫu</summary>
        VisualElement Tabs()
        {
            var row = new VisualElement { pickingMode = PickingMode.Ignore }; row.style.flexDirection = FlexDirection.Row;
            foreach (var t in PAGES[RailOf(tab)])
            {
                bool on = t == tab; int k = t;
                var b = new VisualElement { pickingMode = PickingMode.Position };
                float h = port ? 34 : P(62);
                // Bề ngang tối thiểu như mẫu (208), chữ dài ("Lễ thượng vãn lai") thì nút giãn theo chữ
                if (port) { b.style.flexGrow = 1; b.style.flexBasis = 0; b.style.marginRight = 6; } else { b.style.minWidth = P(208); b.style.paddingLeft = b.style.paddingRight = P(20); b.style.marginRight = P(42); }
                b.style.height = h; b.style.alignItems = Align.Center; b.style.justifyContent = Justify.Center;
                var tex = Jx2Win.Tex(on ? "tuao_tab_2" : "tuao_tab_1");
                if (tex != null)
                {
                    b.style.backgroundImage = new StyleBackground(tex);
                    float q = tex.width / 83f; b.style.unitySliceLeft = b.style.unitySliceRight = Mathf.RoundToInt(8 * q); b.style.unitySliceTop = b.style.unitySliceBottom = Mathf.RoundToInt(8 * q);
                    b.style.unitySliceScale = Mathf.Max(0.5f, h / 34f) / q;
                    b.style.unityBackgroundImageTintColor = on ? new Color(0.78f, 1f, 0.86f, 1) : Color.white;
                }
                else { b.style.backgroundColor = Theme.Col(on ? TAB_ON : TAB_OFF); Border(b, on ? TAB_ON_BD : TAB_OFF_BD, 1, Mathf.Max(1, P(3))); Radius(b, P(4)); }
                var l = T(PageName(t), 31, on ? "#f6fff8" : "#e4ece8"); if (port) l.style.fontSize = 14; b.Add(l);
                b.RegisterCallback<ClickEvent>(_ => { if (tab == k) return; tab = k; NewTab(); Host.Refresh(); });
                row.Add(b);
            }
            return row;
        }

        /* =================== Hộp nội dung =================== */

        /// <summary>Hộp nội dung của thẻ danh mục: khung tròn mặc thử (trái), danh sách nhóm thả xuống (phải), dải dưới</summary>
        void CatalogBody(Game g, VisualElement box, List<Grp> groups)
        {
            // Khung mặc thử cắt theo vùng bên trái (binh khí bay dài không tràn sang mép khung, cột trái)
            var circ = Box(0, 0, P(695), P(715)); circ.style.overflow = Overflow.Hidden; Circle(g, circ, P(350), P(340), P(240)); box.Add(circ);
            var lb = Box(P(705), P(10), P(745), P(695)); lb.Add(ListBox(g, groups)); box.Add(lb);
            var line = Box(P(10), P(718), P(CW - 20), 1); line.style.backgroundColor = Theme.Col("#6d9a93", 0.35f); box.Add(line);
            box.Add(Strip(g));
        }

        /// <summary>Danh sách thả xuống: viền xanh nhạt, các thanh nhóm (tam giác ▼, chạm thì ▲ và mở ra các dòng món), cuộn dọc</summary>
        VisualElement ListBox(Game g, List<Grp> groups)
        {
            var wrap = new VisualElement { pickingMode = PickingMode.Position };
            wrap.style.position = Position.Absolute; wrap.style.left = wrap.style.top = wrap.style.right = wrap.style.bottom = 0;
            wrap.style.backgroundColor = Theme.Col(LIST_BG, 0.6f); Border(wrap, LIST_BD, 1, Mathf.Max(1, P(4))); Radius(wrap, P(3));
            var sc = Scroll(); sc.style.flexGrow = 1; sc.style.minHeight = 0;
            sc.verticalScrollerVisibility = ScrollerVisibility.Auto; sc.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            sc.contentContainer.style.paddingLeft = sc.contentContainer.style.paddingRight = P(6); sc.contentContainer.style.paddingTop = P(6);
            KeepScroll(sc, devJump);
            var op = Open(tab);
            if (groups.Count == 0) sc.Add(T(EmptyText(), 28, "#cfdcd8", false));
            foreach (var gr in groups)
            {
                bool isOpen = op.Contains(gr.Name);
                sc.Add(Bar(gr.Name, isOpen, () => { if (!op.Remove(gr.Name)) op.Add(gr.Name); Host.Refresh(); }));
                if (!isOpen) continue;
                if (gr.Body != null) { sc.Add(gr.Body()); continue; }
                foreach (var e in gr.Items) sc.Add(EntRow(g, e));
            }
            wrap.Add(sc);
            return wrap;
        }

        /// <summary>Chữ khi thẻ không có món nào</summary>
        string EmptyText() => tab switch
        {
            T_CO => "Tủ chưa lưu món nào.", T_TS_CO => "Ngăn trang sức chưa có món nào.", T_THU => "Hành trang không có ngoại trang vĩnh viễn.", T_NGUA => "Chưa có thú cưỡi.",
            _ => "Không có món ở phần này.",
        };

        /// <summary>Thanh nhóm: nền xanh, sáng mép trên, kẻ tối dưới, tam giác vàng (▼ đóng, ▲ mở), tên nhóm chữ trắng viền đen</summary>
        VisualElement Bar(string name, bool isOpen, Action toggle)
        {
            float h = port ? 40 : P(77);
            var b = new VisualElement { pickingMode = PickingMode.Position };
            b.style.height = h; b.style.flexShrink = 0; b.style.flexDirection = FlexDirection.Row; b.style.alignItems = Align.Center;
            b.style.backgroundColor = Theme.Col(BAR); b.style.marginBottom = P(5);
            b.style.borderTopWidth = Mathf.Max(1, P(2)); b.style.borderTopColor = Theme.Col(BAR_HI, 0.8f);
            b.style.borderBottomWidth = Mathf.Max(1, P(4)); b.style.borderBottomColor = Theme.Col(BAR_LO);
            if (isOpen) Border(b, "#7fe6cf", 0.85f, Mathf.Max(1, P(3)));
            var hi = Box(0, 0, -1, h * 0.42f); hi.style.right = 0; hi.style.backgroundColor = Theme.Col("#ffffff", 0.07f); b.Add(hi);
            float ts = port ? 14 : P(26);
            var tri = new VisualElement { pickingMode = PickingMode.Ignore }; tri.style.width = ts; tri.style.height = ts * 0.75f; tri.style.marginLeft = port ? 10 : P(22); tri.style.marginRight = port ? 10 : P(22); tri.style.flexShrink = 0;
            var tc = Theme.Col(TRI);
            tri.generateVisualContent += ctx =>
            {
                var r = tri.contentRect; var p = ctx.painter2D; p.fillColor = tc; p.strokeColor = new Color(0, 0, 0, 0.6f); p.lineWidth = 1;
                p.BeginPath();
                if (isOpen) { p.MoveTo(new Vector2(0, r.height)); p.LineTo(new Vector2(r.width, r.height)); p.LineTo(new Vector2(r.width / 2, 0)); }
                else { p.MoveTo(new Vector2(0, 0)); p.LineTo(new Vector2(r.width, 0)); p.LineTo(new Vector2(r.width / 2, r.height)); }
                p.ClosePath(); p.Fill(); p.Stroke();
            };
            b.Add(tri);
            var l = T(name, 31, BAR_TX); l.style.flexShrink = 1; l.style.minWidth = 0; if (port) l.style.fontSize = 15; b.Add(l);
            b.RegisterCallback<ClickEvent>(_ => toggle());
            return b;
        }

        /// <summary>
        /// Dòng món tối dưới thanh nhóm: tên (hậu tố "[Không bán]" như LOC_STR_COLLECTION_NOT_SALE của client), chữ phụ mờ bên phải; dòng
        /// đang chọn viền sáng, món đã cho vào 5 ô có dấu chấm xanh. Chạm là mặc thử, chạm đôi là cho vào hay bỏ khỏi 5 ô
        /// </summary>
        VisualElement EntRow(Game g, Ent e)
        {
            float h = port ? 40 : P(77);
            bool on = e.Key == cur, inCart = cart.Contains(e.Key);
            var r = new VisualElement { pickingMode = PickingMode.Position };
            r.style.height = h; r.style.flexShrink = 0; r.style.flexDirection = FlexDirection.Row; r.style.alignItems = Align.Center;
            r.style.backgroundColor = Theme.Col(ROW); r.style.borderBottomWidth = Mathf.Max(1, P(3)); r.style.borderBottomColor = Theme.Col(ROW_LN);
            r.style.paddingLeft = port ? 22 : P(68); r.style.paddingRight = port ? 8 : P(16);
            if (on) { Border(r, ROW_SEL, 1, Mathf.Max(1.5f, P(4))); selRow = r; }
            if (inCart)
            {
                var dot = Box(port ? 8 : P(30), (h - P(16)) / 2, P(16), P(16)); if (port) { dot.style.width = dot.style.height = 8; dot.style.top = (h - 8) / 2; }
                dot.style.backgroundColor = Theme.Col("#7ff0b8"); Radius(dot, 8); r.Add(dot);
            }
            var nm = T(e.Name + (e.NotSale ? "[Không bán]" : ""), 31, e.NotSale ? "#c9d2cf" : TX); nm.style.flexShrink = 1; nm.style.minWidth = 0; if (port) nm.style.fontSize = 15;
            r.Add(nm);
            if (!string.IsNullOrEmpty(e.Sub))
            {
                var sp = new VisualElement { pickingMode = PickingMode.Ignore }; sp.style.flexGrow = 1; sp.style.minWidth = P(10); r.Add(sp);
                var s = T(e.Sub, 24, "#a9c2bc", false); s.style.flexShrink = 0; if (port) s.style.fontSize = 12; r.Add(s);
            }
            string key = e.Key;
            r.RegisterCallback<ClickEvent>(_ => Tap(g, key));
            return r;
        }

        /// <summary>Chạm món: lần đầu chọn để mặc thử; chạm lại trong DOUBLE_TAP giây là cho vào hay bỏ khỏi 5 ô (nhấp đôi mua hoặc hủy)</summary>
        void Tap(Game g, string key)
        {
            bool dbl = lastTap == key && Time.unscaledTime - lastTapT < DOUBLE_TAP;
            lastTap = dbl ? null : key; lastTapT = Time.unscaledTime;
            Msg = null; Note = null; cur = key;
            if (dbl && ents.TryGetValue(key, out var e) && e.Cur == null && e.Buy != null) Use(e);   // thú cưỡi đang có: nhấp đôi là dùng
            else if (dbl) Toggle(key);
            Host.Refresh();
        }

        /// <summary>Cho món vào 5 ô hay bỏ ra: món không bán, đủ 5 ô, khác loại tiền với món đã chọn thì báo lý do</summary>
        void Toggle(string key)
        {
            if (cart.Remove(key)) return;
            if (!ents.TryGetValue(key, out var e)) return;
            if (e.Cur == null) { Fail(e.NotSale ? "Món này không bán." : "Món này không đổi được ở đây."); return; }
            if (cart.Count >= CART_N) { Fail("Năm ô đã đầy, nhấp đôi một món đã chọn để hủy."); return; }
            foreach (var k in cart) if (ents.TryGetValue(k, out var o) && (o.Cur != e.Cur || o.Mode != e.Mode)) { Fail("Năm ô đang giữ món trả bằng " + (o.Cur == CUR_FREE ? "cách khác" : o.Cur.ToLowerInvariant()) + ", mua xong rồi chọn tiếp."); return; }
            cart.Add(key);
        }
        const int CART_N = 5;

        /* =================== Dải dưới =================== */

        /// <summary>Hạn đang áp cho các món sẽ mua: hạn cố định của món (Vĩnh cửu ở tiệm, 1 Tháng khi lấy ra) hay hạn chọn ở ba ô</summary>
        int ModeFor(Ent e) => e != null && e.Mode >= 0 ? e.Mode : mode;

        /// <summary>Các món sẽ mua: 5 ô, hay món đang chọn khi 5 ô trống</summary>
        List<Ent> Buying()
        {
            var r = new List<Ent>();
            foreach (var k in cart) if (ents.TryGetValue(k, out var e)) r.Add(e);
            if (r.Count == 0 && cur != null && ents.TryGetValue(cur, out var s) && s.Cur != null) r.Add(s);
            return r;
        }

        /// <summary>
        /// Dải dưới như mẫu: 5 ô vuông (món đã chọn, chạm là mặc thử, chạm đôi là bỏ), "Tiêu hao", "giá / đang có", loại tiền; ba ô 1 Tuần,
        /// 1 Tháng, Vĩnh cửu (chữ vàng cam); lời nhắc "Nhấn chọn thử áo, nhấp đôi mua hoặc hủy" (lời nhắn đỏ, xanh thay khi có); nút xác nhận bạc
        /// </summary>
        VisualElement Strip(Game g)
        {
            var s = new VisualElement { pickingMode = PickingMode.Ignore };
            s.style.position = Position.Absolute; s.style.left = 0; s.style.top = P(715); s.style.width = P(CW); s.style.height = P(210);
            float cs = P(105);
            for (int i = 0; i < CART_N; i++) s.Add(CartCell(g, i, P(50 + 120 * i), P(20), cs));
            var buy = Buying(); string money = buy.Count > 0 ? buy[0].Cur : (cur != null && ents.TryGetValue(cur, out var ce) ? ce.Cur : null) ?? DefaultCur();
            double cost = 0; foreach (var e in buy) cost += e.Price(ModeFor(e));
            double have = Have(g, money);
            // "Tiêu hao", "giá / đang có", loại tiền trên một hàng dưới 5 ô (số lớn thì giãn, loại tiền co lại)
            var mr = Box(P(50), P(130), P(585), P(50)); mr.style.flexDirection = FlexDirection.Row; mr.style.alignItems = Align.Center;
            var a = T("Tiêu hao", 31, TX); a.style.width = P(150); a.style.flexShrink = 0; mr.Add(a);
            var n = T(money == CUR_FREE ? Fmt.Num(cost) : Fmt.Num(cost) + " / " + Fmt.Num(have), 31, cost > have && money != CUR_FREE ? RED : TX);
            n.style.flexShrink = 0; n.style.minWidth = P(185); n.style.unityTextAlign = TextAnchor.MiddleCenter; n.style.marginRight = P(18); mr.Add(n);
            var m = T(money ?? CUR_TY, 31, TX); m.style.flexShrink = 1; m.style.minWidth = 0; mr.Add(m);
            s.Add(mr);
            // Ba ô thời hạn: hạn cố định của món đang mua thì khóa ở ô đó
            var fixedE = buy.Count > 0 ? buy[0] : (cur != null && ents.TryGetValue(cur, out var fe) ? fe : null);
            int fixedM = fixedE != null && fixedE.Mode >= 0 ? fixedE.Mode : -1;
            bool modes = fixedM < 0 && ModesUsed();
            float[] bx = { 685, 978, 1271 };
            for (int i = 0; i < 3; i++)
            {
                bool chk = fixedM >= 0 ? fixedM == i : modes && mode == i;
                int k = i;
                s.Add(Check(chk, P(bx[i]), P(25), P(45), fixedM < 0 && modes, () => { mode = k; Msg = null; Note = null; Host.Refresh(); }));
                var lt = T(ThoiTrang.SELL_NAME[i], 31, i == 2 ? ORANGE : TX); Place(lt, P(bx[i] + 60), P(22), P(230), P(50));
                if (fixedM >= 0 && fixedM != i || fixedM < 0 && !modes) lt.style.opacity = 0.55f;
                s.Add(lt);
            }
            // Lời nhắc, lời nhắn
            string tip = TipText(g, buy), tcol = "#ffffff";
            if (!string.IsNullOrEmpty(Msg)) { tip = Msg; tcol = RED; } else if (!string.IsNullOrEmpty(Note)) { tip = Note; tcol = GREEN; }
            else if (tip == null) tip = tab == T_NGUA ? "Nhấn chọn xem thú, nhấp đôi dùng hoặc đổi" : (tab == T_TRA ? "Nhấn chọn xem thú" : tab == T_THU ? "Nhấn chọn xem món" : "Nhấn chọn thử áo")
                + ", nhấp đôi " + Confirm(tab).ToLowerInvariant() + " hoặc hủy";
            else tcol = RED;
            var tl = T(tip, 30, tcol); tl.style.whiteSpace = WhiteSpace.Normal; tl.style.textOverflow = TextOverflow.Clip;
            Place(tl, P(650), P(92), P(530), P(110)); tl.style.unityTextAlign = TextAnchor.MiddleLeft; s.Add(tl);
            s.Add(ConfirmBtn(g, buy, P(1190), P(120), P(260), P(70)));
            return s;
        }

        static void Place(VisualElement e, float x, float y, float w, float h)
        {
            e.style.position = Position.Absolute; e.style.left = x; e.style.top = y; if (w > 0) e.style.width = w; if (h > 0) e.style.height = h;
        }

        /// <summary>Loại tiền của thẻ khi chưa chọn gì</summary>
        string DefaultCur() => tab switch
        {
            T_CO or T_TS_CO => CUR_VANG, T_THU => CUR_FREE, T_TRA => CUR_LS, T_NGUA => CUR_QR, T_TS => CUR_PH, T_QR => CUR_QR, T_PH => CUR_PH, T_CL => CUR_CL, _ => CUR_TY,
        };
        /// <summary>Thẻ có chọn hạn ở ba ô (Thời trang mới, Thất bảo tháp thụ); thẻ khác ba ô chỉ cho thấy hạn cố định của món</summary>
        bool ModesUsed() => tab == T_BAN || tab == T_TS;

        /// <summary>Lý do đỏ của món đang chọn (không mua được ở hạn đang chọn); null là không có gì để báo</summary>
        string TipText(Game g, List<Ent> buy)
        {
            if (cur == null || !ents.TryGetValue(cur, out var e)) return null;
            if (e.NotSale) return null;
            if (e.Cur == null || e.Why == null) return null;
            return e.Why(ModeFor(e));
        }

        /// <summary>Một trong 5 ô: nền tối, icon món đã chọn trong viền phẩm chất; chạm là mặc thử, chạm đôi là bỏ</summary>
        VisualElement CartCell(Game g, int i, float x, float y, float s)
        {
            // Ô lõm: mép trên, trái tối, mép dưới, phải sáng nhẹ
            var c = Box(x, y, s, s, true); c.style.backgroundColor = Theme.Col(CELL);
            c.style.borderTopWidth = c.style.borderLeftWidth = Mathf.Max(1, P(3)); c.style.borderTopColor = c.style.borderLeftColor = Theme.Col("#152124");
            c.style.borderBottomWidth = c.style.borderRightWidth = Mathf.Max(1, P(2)); c.style.borderBottomColor = c.style.borderRightColor = Theme.Col("#5c7f7c", 0.5f);
            if (i >= cart.Count || !ents.TryGetValue(cart[i], out var e)) return c;
            Border(c, cart[i] == cur ? ROW_SEL : Theme.QHex(e.Q), 1, Mathf.Max(1, P(cart[i] == cur ? 4 : 2)));
            var icon = e.BigIcon != null ? e.BigIcon() : null; if (icon == null) icon = e.Icon;
            if (icon != null)
            {
                var im = new Image { image = icon, scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore };
                im.style.position = Position.Absolute; im.style.left = im.style.top = im.style.right = im.style.bottom = P(8); c.Add(im);
            }
            else { var l = T(e.Name, 20, TX, false); l.style.whiteSpace = WhiteSpace.Normal; l.style.unityTextAlign = TextAnchor.MiddleCenter; Place(l, 2, 2, s - 4, s - 4); c.Add(l); }
            string key = cart[i];
            c.tooltip = e.Name;
            c.RegisterCallback<ClickEvent>(_ => Tap(g, key));
            return c;
        }

        /// <summary>Ô đánh dấu hạn (d对勾_无有a của client: khung 0 trống, 1 có dấu); on false thì mờ, không bấm được</summary>
        VisualElement Check(bool chk, float x, float y, float s, bool on, Action fn)
        {
            var b = Box(x, y, s, s, on);
            var tex = Jx2Win.Tex(chk ? "tuao_check_1" : "tuao_check");
            if (tex != null) { b.style.backgroundImage = new StyleBackground(tex); b.style.unityBackgroundScaleMode = ScaleMode.StretchToFill; }
            else
            {
                b.style.backgroundColor = Theme.Col(chk ? "#8a2a2a" : "#1c2a2d"); Border(b, chk ? "#c45050" : "#5c7a78", 1, Mathf.Max(1, P(3)));
                if (chk) { var v = T("✓", 34, "#8ff0a8"); v.style.unityTextAlign = TextAnchor.MiddleCenter; Place(v, 0, 0, s, s); b.Add(v); }
            }
            if (!on) b.style.opacity = chk ? 0.85f : 0.5f;
            else b.RegisterCallback<ClickEvent>(_ => fn());
            return b;
        }

        /// <summary>Nút xác nhận bạc (Mua, Lấy, Thu, Đổi; Dùng khi chọn thú cưỡi đang có): mua các món sẽ mua theo hạn của từng món</summary>
        VisualElement ConfirmBtn(Game g, List<Ent> buy, float x, float y, float w, float h)
        {
            string label = Confirm(tab);
            Ent own = cart.Count == 0 && cur != null && ents.TryGetValue(cur, out var oe) && oe.Cur == null && oe.Buy != null ? oe : null;
            if (own != null) label = "Dùng";
            var b = Box(x, y, w, h, true);
            b.style.backgroundColor = Theme.Col("#9ea9ab"); Border(b, "#e9f0f0", 1, Mathf.Max(1, P(3))); Radius(b, P(6));
            b.style.alignItems = Align.Center; b.style.justifyContent = Justify.Center;
            var hi = Box(P(4), P(4), -1, h * 0.42f); hi.style.right = P(4); hi.style.backgroundColor = Theme.Col("#ffffff", 0.28f); Radius(hi, P(4)); b.Add(hi);
            var lo = Box(P(4), h * 0.62f, -1, -1); lo.style.right = P(4); lo.style.bottom = P(4); lo.style.backgroundColor = Theme.Col("#4f5d60", 0.35f); Radius(lo, P(4)); b.Add(lo);
            for (int i = 0; i < 2; i++)
            {
                var ch = T(i == 0 ? "‹" : "›", 40, "#e8eeee", false); Place(ch, i == 0 ? P(6) : w - P(26), 0, P(20), h); ch.style.unityTextAlign = TextAnchor.MiddleCenter; ch.style.opacity = 0.8f; b.Add(ch);
            }
            var l = T(label, 34, "#ffffff"); b.Add(l);
            bool can = own != null || buy.Count > 0;
            if (!can) b.style.opacity = 0.75f;
            b.RegisterCallback<ClickEvent>(_ => { Msg = null; Note = null; if (own != null) Use(own); else Commit(g, buy); Host.Refresh(); });
            return b;
        }

        /// <summary>Món không mua được nhưng có lệnh dùng (thú cưỡi đang có): đặt vào ô thú cưỡi</summary>
        void Use(Ent e) { var r = e.Buy(0); if (r == null) Fail(e.Why?.Invoke(0) ?? "Chưa dùng được."); else Note = r; }

        /// <summary>
        /// Mua các món: kiểm trước từng món ở hạn của nó và tổng giá so với số đang có, rồi mua lần lượt; món nào hỏng thì dừng, báo món đã
        /// mua và lý do. Mua xong thì 5 ô trống
        /// </summary>
        void Commit(Game g, List<Ent> buy)
        {
            if (buy.Count == 0) { Fail(cur != null && ents.TryGetValue(cur, out var ce) && ce.NotSale ? "Món này không bán." : "Chọn một món trước, nhấp đôi để cho vào ô mua."); return; }
            double cost = 0; foreach (var e in buy) cost += e.Price(ModeFor(e));
            string money = buy[0].Cur;
            if (money != CUR_FREE && cost > Have(g, money)) { Fail("Không đủ " + money.ToLowerInvariant() + ": cần " + Fmt.Num(cost) + ", đang có " + Fmt.Num(Have(g, money)) + "."); return; }
            foreach (var e in buy) { string w = e.Why?.Invoke(ModeFor(e)); if (w != null) { Fail(e.Name + ": " + w); return; } }
            var got = new List<string>();
            foreach (var e in buy)
            {
                string w = e.Why?.Invoke(ModeFor(e)); var r = w == null ? e.Buy(ModeFor(e)) : null;
                if (r == null) { Fail((got.Count > 0 ? "Đã nhận " + string.Join(", ", got) + ". " : "") + e.Name + ": " + (w ?? "chưa mua được.")); cart.Clear(); return; }
                got.Add(r);
            }
            cart.Clear();
            Note = (tab == T_THU ? "Đã thu " : tab == T_CO || tab == T_TS_CO ? "Đã lấy " : "Đã nhận ") + string.Join(", ", got) + ".";
        }

        /* =================== Màn dọc =================== */

        /// <summary>Màn dọc: hàng nút mục (thoi nhỏ) trên cùng, hàng thẻ, khung tròn, danh sách, dải dưới xếp chồng</summary>
        void PortBody(Game g, VisualElement root, List<Grp> groups)
        {
            root.style.paddingTop = 42; root.style.paddingLeft = root.style.paddingRight = 8; root.style.paddingBottom = 8;
            var rail = new VisualElement { pickingMode = PickingMode.Ignore }; rail.style.flexDirection = FlexDirection.Row; rail.style.flexWrap = Wrap.Wrap; rail.style.justifyContent = Justify.Center;
            rail.style.backgroundColor = Theme.Col(RAIL_BG); Radius(rail, 6); rail.style.paddingTop = rail.style.paddingBottom = 4; rail.style.marginBottom = 6;
            int on = RailOf(tab);
            for (int i = 0; i < RAIL.Length; i++)
            {
                var d = Diamond(i, on == i, 92, 0, 0, 26); d.style.position = Position.Relative; d.style.left = d.style.top = StyleKeyword.Auto; rail.Add(d);
            }
            root.Add(rail);
            var tabs = Tabs(); tabs.style.marginBottom = 6; root.Add(tabs);
            if (tab == T_UL)
            {
                var c = new VisualElement { pickingMode = PickingMode.Ignore }; c.style.height = 320; c.style.flexShrink = 0; c.style.overflow = Overflow.Hidden; Circle(g, c, portW / 2 - 8, 150, 110); root.Add(c);
                var l = Scroll(); l.style.flexGrow = 1; l.style.minHeight = 0; KeepScroll(l, devJump); UlTab(g, l); root.Add(l);
                root.Add(MatStrip(g)); AddMsgTo(root);
                return;
            }
            // Khung mặc thử cắt theo khối của nó: đầu không đè hàng thẻ, chân không đè danh sách
            var cc = new VisualElement { pickingMode = PickingMode.Ignore }; cc.style.height = 365; cc.style.flexShrink = 0; cc.style.overflow = Overflow.Hidden; Circle(g, cc, portW / 2 - 8, 170, 125); root.Add(cc);
            var lb = new VisualElement { pickingMode = PickingMode.Ignore }; lb.style.flexGrow = 1; lb.style.minHeight = 160; lb.style.position = Position.Relative; lb.Add(ListBox(g, groups)); root.Add(lb);
            // Dải dưới dựng theo số đo mẫu với K riêng cho bề ngang màn dọc
            float k0 = K; K = (portW - 16) / CW;
            var st = Strip(g); st.style.position = Position.Relative; st.style.top = StyleKeyword.Auto; st.style.flexShrink = 0; st.style.marginTop = 6; root.Add(st);
            K = k0;
        }

        /// <summary>Lời nhắn (đỏ, xanh) đặt vào khối e (thẻ Uẩn Linh không có dải mua)</summary>
        void AddMsgTo(VisualElement e)
        {
            if (!string.IsNullOrEmpty(Msg)) { var l = LblB(Msg, 14, RED); l.style.whiteSpace = WhiteSpace.Normal; l.style.marginTop = 4; e.Add(l); }
            if (!string.IsNullOrEmpty(Note)) { var l = Lbl(Note, 14, GREEN); l.style.whiteSpace = WhiteSpace.Normal; l.style.marginTop = 4; e.Add(l); }
        }

        /// <summary>
        /// Hộp nội dung của thẻ Uẩn Linh: khung tròn mặc thử (trái) như thẻ khác; bên phải danh sách cũ của thẻ (bộ lọc phần, sáu mục, các hàng
        /// có nút Khảm, Lưu, Phân giải, Đổi) trong khung viền như danh sách thả xuống; dải dưới là dải vật liệu uẩn linh và lời nhắn
        /// </summary>
        void UlBody(Game g, VisualElement box)
        {
            var circ = Box(0, 0, P(695), P(715)); circ.style.overflow = Overflow.Hidden; Circle(g, circ, P(350), P(340), P(240)); box.Add(circ);
            var lb = Box(P(705), P(10), P(745), P(695));
            var wrap = new VisualElement { pickingMode = PickingMode.Position };
            wrap.style.position = Position.Absolute; wrap.style.left = wrap.style.top = wrap.style.right = wrap.style.bottom = 0;
            wrap.style.backgroundColor = Theme.Col("#1b2a2d", 0.92f); Border(wrap, LIST_BD, 1, Mathf.Max(1, P(4))); Radius(wrap, P(3));
            var sc = Scroll(); sc.style.flexGrow = 1; sc.style.minHeight = 0; sc.contentContainer.style.paddingLeft = sc.contentContainer.style.paddingRight = 6;
            KeepScroll(sc, devJump);
            var pr = Row(); pr.style.marginBottom = 4; pr.style.flexWrap = Wrap.Wrap;
            for (int i = 0; i < PARTS.Length; i++) { int k = i; pr.Add(GearUi.Tab(PARTS[i], part == i, () => { part = k; Host.Refresh(); })); }
            sc.Add(pr);
            UlTab(g, sc);
            wrap.Add(sc); lb.Add(wrap); box.Add(lb);
            var line = Box(P(10), P(718), P(CW - 20), 1); line.style.backgroundColor = Theme.Col("#6d9a93", 0.35f); box.Add(line);
            // Dải vật liệu một hàng, cuộn ngang khi hẹp (11 ô không vừa bề ngang điện thoại)
            var strip = Box(P(30), P(728), P(CW - 60), P(190)); strip.style.flexDirection = FlexDirection.Row; strip.style.alignItems = Align.FlexStart;
            var hs = new ScrollView(ScrollViewMode.Horizontal); hs.style.flexGrow = 1; hs.style.flexShrink = 1; hs.style.minWidth = 0; hs.style.height = P(190);
            hs.verticalScrollerVisibility = ScrollerVisibility.Hidden; hs.horizontalScrollerVisibility = ScrollerVisibility.Auto;
            var ms = MatStrip(g); ms.style.flexWrap = Wrap.NoWrap; hs.Add(ms); strip.Add(hs);
            var info = new VisualElement { pickingMode = PickingMode.Ignore }; info.style.width = P(360); info.style.flexShrink = 0; info.style.paddingLeft = P(16);
            info.Add(T($"Điểm Tiếu Y {Fmt.Num(g.TtPoints)}", 28, "#ffe6a8"));
            AddMsgTo(info);
            strip.Add(info);
            box.Add(strip);
        }
    }
}
