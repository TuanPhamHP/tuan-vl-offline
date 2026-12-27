using System;
using System.Collections.Generic;
using System.Text;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;
using static LacKiem.Runtime.UI.GiftUi;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Màu và chữ viết tắt phái (docs/thiet-ke/giao-dien/to-doi.md mục 6), chỉnh sáng để đọc được trên nền tối cỡ 18. Dùng cho huy hiệu của
    /// bảng Tổ Đội và ô phái ở tab Tổ đội của bảng theo dõi. Phái ngoài bảng (Tân Thủ) lấy chữ đầu các tiếng và màu C1 của phái
    /// </summary>
    public static class PartyBadge
    {
        static readonly Dictionary<string, (string abbr, string hex)> TAB = new Dictionary<string, (string, string)>
        {
            ["thieulam"] = ("TL", "#c8782a"), ["vodang"] = ("VĐ", "#8d8a78"), ["ngami"] = ("NM", "#c4708c"), ["duongmon"] = ("ĐM", "#3d7d6e"), ["ngudoc"] = ("NĐ", "#7a4bb0"),
            ["caibang"] = ("CB", "#8a6a3c"), ["duonggia"] = ("DG", "#a8322a"), ["conlon"] = ("CL", "#7f98b8"), ["minhgiao"] = ("MG", "#c25a20"), ["thuyyen"] = ("TY", "#5fae7c"),
        };

        /// <summary>Hai chữ viết tắt của phái</summary>
        public static string Abbr(string sect)
        {
            if (sect != null && TAB.TryGetValue(sect, out var t)) return t.abbr;
            var name = Skills.SECTS[string.IsNullOrEmpty(sect) ? "tanthu" : sect]?.Name ?? "";
            var b = new StringBuilder(2);
            foreach (var w in name.Split(' ')) if (w.Length > 0 && b.Length < 2) b.Append(char.ToUpperInvariant(w[0]));
            return b.ToString();
        }

        /// <summary>Màu phái dạng #rrggbb</summary>
        public static string Hex(string sect) =>
            sect != null && TAB.TryGetValue(sect, out var t) ? t.hex : Skills.SECTS[string.IsNullOrEmpty(sect) ? "tanthu" : sect]?.C1 ?? "#8d8a78";

        /// <summary>Huy hiệu tròn cỡ s: đế de_icon (đĩa tối viền vàng), lõi màu phái phủ trong viền, chữ viết tắt cỡ font ở giữa</summary>
        public static VisualElement Make(string sect, float s, int font)
        {
            var b = GearUi.El(); b.style.width = b.style.height = s; b.style.flexShrink = 0; b.style.alignItems = Align.Center; b.style.justifyContent = Justify.Center;
            var tex = ItemArt.UiPiece("Hud/de_icon");
            if (tex != null) { var ring = new Image { image = tex, scaleMode = ScaleMode.StretchToFill, pickingMode = PickingMode.Ignore }; Abs(ring, 0, 0, 0, 0); b.Add(ring); }
            var core = GearUi.El(); float k = tex != null ? s * 0.075f : 0; Abs(core, k, k, k, k); Radius(core, s / 2);
            core.style.backgroundColor = Theme.Col(Hex(sect), 0.92f);
            if (tex == null) GearUi.Bd(core, Theme.Col(GOLD2), Mathf.Max(1, s * 0.05f));
            b.Add(core);
            var l = Lbl(Abbr(sect), font, "#fff8e8", true); l.style.unityTextAlign = TextAnchor.MiddleCenter; l.style.whiteSpace = WhiteSpace.NoWrap;
            l.style.textShadow = new TextShadow { offset = new Vector2(0, 1), blurRadius = 2, color = new Color(0, 0, 0, 0.85f) };
            b.Add(l);
            return b;
        }
    }

    /// <summary>
    /// Bảng Tổ Đội (docs/thiet-ke/giao-dien/to-doi.md mục 4, mockup Art/_Example/to-doi-pk/mockup/to-doi-*.jpg): ba tab Đội của tôi, Mời
    /// người, Lập nhanh. Khung, tab lớn, chân bảng, nút vàng theo bảng Thế Giới (QuestsPanel, GiftUi) ở ba cỡ 1180 × 692, 800 × 430,
    /// 470 × 900. Chỉ đọc state và gọi lệnh công khai của Game (KickAlly, InviteById, Disband, FormParty, SetPartyMode). Mở bằng
    /// <c>PartyPanel.Want = PartyPanel.T_QUICK; Panels.Open("party")</c>; không đặt Want thì mở tab Đội của tôi. Không dựng lại theo
    /// g.Rev mà so chữ ký đội (Sig); thanh máu, giây gục cập nhật mỗi khung không dựng lại; danh sách Mời người tự làm mới khi giang hồ đổi.
    /// </summary>
    public sealed class PartyPanel : GamePanel
    {
        public override string Id => "party";
        public override string Title => "Tổ Đội";
        public override bool InMenu => false;
        public override float Width => D_DESK.W;
        public override bool RenderOnRev => false;
        public override bool Themed => true;
        public override bool Bare => true;
        public override bool Dense => true;
        public override bool SheetFill => true;
        public override Vector2 SheetBox => Tall ? new Vector2(D_PORT.W, D_PORT.H) : new Vector2(D_LAND.W, D_LAND.H);

        /* =================== Số đo theo cỡ màn =================== */

        sealed class Dim
        {
            /// <summary>Khung; thanh tiêu đề; tab lớn (rộng; màn dọc là cao hàng tab); nút đóng; lề; chân bảng; nút vàng; nút phụ</summary>
            public float W, H, Head, TabW, TabRow, Close, Pad, Foot, BtnW, BtnH, AltW;
            /// <summary>Thẻ đồng đội: huy hiệu, khoảng cách, nút Kích, thanh máu; hàng Mời người, huy hiệu hàng, nút lọc, ô tìm; thẻ Lập nhanh; icon chưa có đội; nút chế độ</summary>
            public float Badge, Gap, KickH, Bar, RowH, RowBadge, Chip, SearchW, QCardH, Icon, ModeW, ModeH;
            public int QCols;
            /// <summary>Cỡ chữ: tiêu đề bảng, tab lớn, chữ thường, chữ phụ, tên, dòng phái, số người, huy hiệu, nút trong thẻ, nút lọc, tên thẻ Lập nhanh, dòng thẻ, tiêu đề trống, nút vàng, chân bảng, nút chế độ</summary>
            public int FTitle, FTab, FText, FSmall, FName, FSub, FHead, FBadge, FKick, FChip, FQName, FQSub, FEmpty, FBtn, FStatus, FMode;
        }
        static readonly Dim D_DESK = new Dim
        {
            W = 1180, H = 692, Head = 62, TabW = 190, TabRow = 0, Close = 34, Pad = 16, Foot = 76, BtnW = 182, BtnH = 40, AltW = 110,
            Badge = 58, Gap = 10, KickH = 32, Bar = 6, RowH = 56, RowBadge = 40, Chip = 32, SearchW = 210, QCardH = 118, Icon = 150, ModeW = 96, ModeH = 34, QCols = 3,
            FTitle = 27, FTab = 19, FText = 15, FSmall = 13, FName = 17, FSub = 13, FHead = 21, FBadge = 20, FKick = 15, FChip = 14, FQName = 22, FQSub = 14, FEmpty = 27, FBtn = 18, FStatus = 15, FMode = 15,
        };
        static readonly Dim D_LAND = new Dim
        {
            W = 800, H = 430, Head = 42, TabW = 132, TabRow = 0, Close = 28, Pad = 10, Foot = 52, BtnW = 132, BtnH = 34, AltW = 84,
            Badge = 30, Gap = 6, KickH = 22, Bar = 4, RowH = 42, RowBadge = 28, Chip = 26, SearchW = 120, QCardH = 72, Icon = 84, ModeW = 72, ModeH = 26, QCols = 3,
            FTitle = 20, FTab = 15, FText = 13, FSmall = 11, FName = 13, FSub = 11, FHead = 15, FBadge = 12, FKick = 12, FChip = 12, FQName = 15, FQSub = 11, FEmpty = 18, FBtn = 15, FStatus = 13, FMode = 13,
        };
        static readonly Dim D_PORT = new Dim
        {
            W = 470, H = 900, Head = 40, TabW = 0, TabRow = 46, Close = 28, Pad = 12, Foot = 100, BtnW = 170, BtnH = 40, AltW = 90,
            Badge = 42, Gap = 6, KickH = 44, Bar = 4, RowH = 58, RowBadge = 34, Chip = 32, SearchW = 130, QCardH = 98, Icon = 130, ModeW = 0, ModeH = 40, QCols = 1,
            FTitle = 20, FTab = 16, FText = 14, FSmall = 12, FName = 16, FSub = 13, FHead = 21, FBadge = 16, FKick = 15, FChip = 13, FQName = 20, FQSub = 14, FEmpty = 21, FBtn = 16, FStatus = 13, FMode = 17,
        };

        /// <summary>Màu như bảng Thế Giới: kẻ, nền thanh tiêu đề, nền và viền ô thường, nút vàng chờ; đỏ của nút Kích, Giải tán; xanh của "Phái mới"</summary>
        const string LINE = "#1f3036", HEAD_BG = "#0a1519", ROW_BG = "#0d191d", ROW_BD = "#1f3036", WAIT = "#3a3a3a";
        const string RED_BG = "#2a1212", RED_BD = "#7a2c24", RED_TX = "#ff9c86", RED_HOT = "#b8322a", NEW = "#5fd39a", DOWN = "#ff8a7a", GOLD_TX = "#3a2306";

        /* =================== Câu chữ (mục 5) =================== */

        const string S_FOLLOW = "Cả đội đi theo bạn, đánh quái quanh bạn.", S_HOLD = "Cả đội đứng canh tại chỗ, chỉ đánh quái tới gần.";
        const string S_SOLO_T = "Đội đang có đúng một người";
        const string S_SOLO = "Người đó là bạn. Đồ nhặt được khỏi chia, nhưng gục thì cũng khỏi ai kéo. Bấm Lập nhanh để chọn chỗ đi, bạn đồng hành tự xếp.";
        const string S_AWAY_T = "Phái này đi vắng cả rồi", S_AWAY = "Chọn phái khác, hoặc chờ họ ăn cơm xong.";
        const string S_QUICK_T = "Lập đội để đi đâu?", S_QUICK = "Người được xếp đều đủ cấp, ưu tiên phái đội chưa có.";
        const string S_QUICK_HAVE = "Đội đang có {0} người, bấm là gọi thêm cho đủ.", S_QUICK_NONE = "Bấm là có đội, khỏi đăng tin tuyển người.";

        /* =================== Tab, trạng thái nhớ trong phiên =================== */

        public const int T_TEAM = 0, T_INVITE = 1, T_QUICK = 2;
        /// <summary>Tab mở ở lần mở tới (đặt trước Panels.Open("party")); -1 là tab Đội của tôi</summary>
        public static int Want = -1;
        static readonly string[] TABS = { "Đội của tôi", "Mời người", "Lập nhanh" };
        static int tab;
        /// <summary>Đồng đội đang chờ bấm "Kích thật" (0 là không ai); chân bảng đang hỏi giải tán</summary>
        static double armId; static bool disbandArm;
        /// <summary>Lọc Mời người: -2 tất cả, -1 phái đội chưa có, từ 0 là phái thứ i của Skills.JOINABLE; chữ đang tìm</summary>
        static int filter = -2; static string query = "";
        /// <summary>Nơi đang chọn ở Lập nhanh (chỉ số trong QUICK)</summary>
        static int quickSel;

        Dim d; bool sheet, tall; double rev = -1; string sig;
        VisualElement root, invList; ScrollView mainSc; Vector2 keep; int keepFor = -1;
        float invNext; string invSig;
        readonly List<(Button b, int k)> chips = new List<(Button, int)>();
        /// <summary>Thẻ đồng đội đang hiện: actor (null là người chơi), thẻ, thanh máu, dòng máu, dòng gục; giá trị vừa vẽ để chỉ ghi style khi đổi</summary>
        sealed class Live { public Actor A; public bool Me; public VisualElement Card, Bar; public Label Hp, Down, Sub; public int Pct = -1, Sec = -1; public bool Dn; }
        readonly List<Live> lives = new List<Live>();
        /// <summary>Vùng nút Kích của từng thẻ: hàng thường, hàng hỏi lại (Thôi, Kích thật)</summary>
        readonly Dictionary<double, (VisualElement normal, VisualElement armed)> kickZones = new Dictionary<double, (VisualElement, VisualElement)>();
        VisualElement footNormal, footArmed;

        /* =================== Lập nhanh: các nơi (mục 4c) =================== */

        /// <summary>Một nơi lập đội: tên, tranh đầu (Resources/Ui/TheGioi), neo dọc, đích của FormParty (null là luyện công)</summary>
        sealed class Dest { public string Name, Art, Role; public float Anchor; }
        static readonly Dest[] QUICK =
        {
            new Dest { Name = "Luyện công", Art = "boss", Anchor = 14, Role = null },
            new Dest { Name = TangKiem.NAME, Art = "tang_kiem", Anchor = 38, Role = TangKiem.ROLE },
            new Dest { Name = VanKiemTrung.NAME, Art = "pb_" + VanKiemTrung.ID, Anchor = 16, Role = VanKiemTrung.ROLE },
            new Dest { Name = DiaHuyenCung.NAME, Art = "pb_" + DiaHuyenCung.ID, Anchor = 32, Role = DiaHuyenCung.ROLE },
            // Hồn Đoạn Thông Thiên Đỉnh: mượn tranh thẻ Vạn Kiếm Trũng (cùng khung mission, cùng Phượng Tường) tới khi có tranh riêng
            new Dest { Name = ThongThien.NAME, Art = "pb_" + VanKiemTrung.ID, Anchor = 16, Role = ThongThien.ROLE },
            new Dest { Name = ThaiNhatThap.NAME, Art = "pb_" + ThaiNhatThap.ID, Anchor = 8, Role = ThaiNhatThap.ROLE },
            new Dest { Name = LuongSon.NAME, Art = "pb_" + LuongSon.ID, Anchor = 22, Role = LuongSon.ROLE },
            new Dest { Name = YenVan.NAME, Art = "pb_" + YenVan.ID, Anchor = 13, Role = YenVan.ROLE },
        };

        /// <summary>Điều kiện đội của nơi i, đọc từ dữ liệu của từng phó bản</summary>
        static string DestCond(int i)
        {
            string role = QUICK[i].Role; int need = Game.PartyNeed(role);
            if (role == TangKiem.ROLE) return $"Đội từ {need} người, {TangKiem.MIN_SECTS} hệ phái, cấp {Fmt.Num(TangKiem.TIERS[0])} trở lên";
            if (role == VanKiemTrung.ROLE) return $"Đội từ {need} người, {Fmt.Num(VanKiemTrungCards.ENTER_ROUTES)} lưu phái, cấp {Fmt.Num(VanKiemTrungCards.ENTER_LVL)} trở lên";
            if (role == DiaHuyenCung.ROLE) return $"Đội từ {need} người, {DiaHuyenCung.ROUTES} lưu phái, cấp {Fmt.Num(DiaHuyenCung.LVL_MIN)} tới {Fmt.Num(DiaHuyenCung.LVL_MAX)}";
            if (role == ThaiNhatThap.ROLE) return $"Một mình cũng được, Anh Hùng từ {ThaiNhatThap.HERO_MIN}, cấp {Fmt.Num(ThaiNhatThap.ENTER_LVL)}";
            if (role == LuongSon.ROLE) return $"Đội từ {need} người, cấp {Fmt.Num(LuongSon.ENTER_LVL)} trở lên";
            if (role == ThongThien.ROLE) return $"Đội từ {need} người, {ThongThien.ROUTES} lưu phái, cấp {Fmt.Num(ThongThien.ENTER_LVL)} trở lên";
            if (role == YenVan.ROLE) return $"Đội từ {need} người, {YenVan.ROUTE_MIN} lưu phái, cấp {Fmt.Num(YenVan.NORMAL_LVL)} trở lên";
            return "Đi đâu cũng được, miễn là đông";
        }

        /// <summary>Lý do chưa chọn được nơi i theo cấp người chơi; null là chọn được</summary>
        static string DestLock(Game g, int i)
        {
            string role = QUICK[i].Role; double lv = g.C.Lvl, need = g.PartyLvlNeed(role), cap = Game.PartyLvlCap(role);
            if (lv < need) return $"Cần cấp {Fmt.Num(need)}, đang cấp {Fmt.Num(lv)}";
            if (lv > cap) return $"Chỉ nhận cấp {Fmt.Num(need)} tới {Fmt.Num(cap)}, đang cấp {Fmt.Num(lv)}";
            return null;
        }

        /* =================== Mở, khung =================== */

        public override void OnOpen(Game g)
        {
            tab = Want >= 0 && Want <= T_QUICK ? Want : T_TEAM; Want = -1;
            armId = 0; disbandArm = false; keep = Vector2.zero; keepFor = -1; rev = g.Rev; sig = Sig(g); invSig = null;
            // DevShot: cảnh đang hỏi kích, hỏi giải tán (DevSeed đặt trước khi mở)
            if (devArm != 0) { armId = devArm; devArm = 0; }
            if (devDisband) { disbandArm = true; devDisband = false; }
            if (quickSel < 0 || quickSel >= QUICK.Length || DestLock(g, quickSel) != null) quickSel = 0;
        }

        /// <summary>Chữ ký những gì bảng hiện: người trong đội, chế độ, cấp, phái, chiến trường; đổi thì dựng lại</summary>
        static string Sig(Game g)
        {
            var b = new StringBuilder();
            b.Append(g.PartyMode).Append('|').Append(g.C.Lvl).Append('|').Append(g.C.Sect).Append('|').Append(g.C.Branch).Append('|').Append(g.Bf != null ? 1 : 0).Append('|');
            foreach (var a in g.Allies) b.Append(a.Id).Append(',');
            return b.ToString();
        }

        public override void Frame(Game g)
        {
            if (tab == T_TEAM) LiveTick(g);
            if (tab == T_INVITE && invList != null && Time.unscaledTime >= invNext)
            {
                invNext = Time.unscaledTime + 1;
                var s = InvSig(g); if (s != invSig) FillInvite(g);
            }
            if (g.Rev == rev) return; rev = g.Rev;
            var ns = Sig(g); if (ns != sig) { sig = ns; Refresh(); }
        }

        /// <summary>Dựng lại bảng, giữ vị trí cuộn của vùng cuộn chính khi vẫn ở tab đó</summary>
        void Refresh() { if (mainSc != null && keepFor == tab) keep = mainSc.scrollOffset; Host.Refresh(); }

        public override void Render(Game g)
        {
            var c = g.C; Theme.Use(c.Sect); var tone = Theme.Of(c.Sect);
            sheet = Sheet; tall = sheet && Tall; d = !sheet ? D_DESK : tall ? D_PORT : D_LAND;
            if (keepFor != tab) { keep = Vector2.zero; keepFor = tab; }
            sig = Sig(g); rev = g.Rev; lives.Clear(); kickZones.Clear(); chips.Clear(); invList = null; mainSc = null; footNormal = footArmed = null;

            root = GearUi.El(); root.pickingMode = PickingMode.Position; root.style.alignItems = Align.Stretch;
            if (sheet) { root.style.flexGrow = 1; root.style.flexShrink = 1; root.style.minHeight = 0; } else root.style.height = d.H;
            root.style.backgroundColor = Theme.Col(Theme.BG0); Border(root, tone.Ac, 0.5f); Radius(root, 3);
            var glow = GearUi.El(); Abs(glow, -4, -4, -4, -4); Border(glow, tone.Ac2, 0.06f + tone.Aura * 0.25f, 3); Radius(glow, 6); root.Add(glow);
            // Bấm chỗ khác thì thôi kích (mục 4a): chạm ngoài hàng Thôi, Kích thật của thẻ đang hỏi
            root.RegisterCallback<PointerDownEvent>(e =>
            {
                if (armId == 0) return;
                var t = e.target as VisualElement;
                if (kickZones.TryGetValue(armId, out var z) && t != null && (t == z.armed || z.armed.Contains(t))) return;
                Arm(0);
            }, TrickleDown.TrickleDown);

            root.Add(Header(tone));
            var content = GearUi.El(); content.style.flexGrow = 1; content.style.flexShrink = 1; content.style.minHeight = 0; content.style.alignItems = Align.Stretch;
            root.Add(content);
            if (tab == T_INVITE) Invite(g, content); else if (tab == T_QUICK) Quick(g, content); else Team(g, content);

            var deco = GearUi.El(); Abs(deco, 0, 0, 0, 0); GearUi.Corners(deco, Theme.Col(tone.Ac, 0.9f), sheet ? 14 : 18, 2, 4); root.Add(deco);
            Body.Add(root);
            if (mainSc != null) UiB.Restore(mainSc, keep);
        }

        /// <summary>Thanh tiêu đề: tên bảng bên trái, ba tab giữa khung (màn dọc: hàng riêng bên dưới), nút đóng bên phải</summary>
        VisualElement Header(Theme.Tone tone)
        {
            var box = GearUi.El(); box.style.flexShrink = 0;
            var head = Row(); head.style.height = d.Head; head.style.paddingLeft = d.Pad + 10; head.style.paddingRight = d.Pad - 4;
            head.style.backgroundColor = Theme.Col(HEAD_BG); head.style.borderBottomWidth = 1; head.style.borderBottomColor = Theme.Col(LINE);
            head.style.borderTopLeftRadius = head.style.borderTopRightRadius = 3;
            var title = Lbl("Tổ Đội", d.FTitle, "#f3dfae", true); title.style.letterSpacing = 1; title.style.whiteSpace = WhiteSpace.NoWrap; title.style.flexGrow = 1; head.Add(title);
            if (!tall)
            {
                var tabs = Row(); Abs(tabs, 0, 0, 0, 0); tabs.style.justifyContent = Justify.Center; tabs.style.alignItems = Align.Stretch;
                for (int i = 0; i < TABS.Length; i++) tabs.Add(BigTab(i, d.TabW));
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
                for (int i = 0; i < TABS.Length; i++) { var t = BigTab(i, 0); t.style.flexGrow = 1; t.style.flexBasis = 0; tabs.Add(t); }
                box.Add(tabs);
            }
            return box;
        }

        /// <summary>Tab lớn như bảng Thế Giới: đang chọn thì nền vàng mờ, vạch vàng ở đáy</summary>
        VisualElement BigTab(int i, float w)
        {
            bool on = tab == i;
            var b = GearUi.El(); b.pickingMode = PickingMode.Position; b.style.justifyContent = Justify.Center; b.style.alignItems = Align.Center;
            if (w > 0) b.style.width = w;
            if (on)
            {
                b.style.backgroundColor = Theme.Col(GOLD, 0.10f);
                var bar = GearUi.El(); Abs(bar, 0, null, 0, 0); bar.style.height = 3; bar.style.backgroundColor = Theme.Col(GOLD); b.Add(bar);
            }
            var l = Lbl(TABS[i], d.FTab, on ? "#fff6d8" : Theme.TX3, true); l.style.whiteSpace = WhiteSpace.NoWrap; b.Add(l);
            int k = i; b.AddManipulator(new Clickable(() => Go(k)));
            return b;
        }

        /// <summary>Sang tab k (nút Mời thêm, Bổ sung đội, Lập nhanh…)</summary>
        void Go(int k) { if (tab == k) return; tab = k; armId = 0; disbandArm = false; Host.Refresh(); }

        /* =================== Phần tử chung =================== */

        /// <summary>Nút phẳng như mockup: nền, viền, chữ, cỡ chữ, cao</summary>
        static Button Flat(string text, Action fn, string bg, string bd, string fg, int size, float h)
        {
            var b = UseDisp(new Button(fn) { text = text });
            b.style.fontSize = size; b.style.color = Theme.Col(fg); b.style.backgroundColor = Theme.Col(bg); GearUi.Bd(b, Theme.Col(bd)); Radius(b, 2);
            b.style.height = h; b.style.flexShrink = 0;
            b.style.marginLeft = b.style.marginRight = b.style.marginTop = b.style.marginBottom = 0;
            b.style.paddingLeft = b.style.paddingRight = 8; b.style.paddingTop = b.style.paddingBottom = 0;
            b.style.unityTextAlign = TextAnchor.MiddleCenter; b.style.whiteSpace = WhiteSpace.NoWrap;
            return b;
        }

        /// <summary>Nút vàng của bảng Thế Giới (GiftUi.GoldButton), bấm được hay xám</summary>
        GoldBtn Gold(string text, Action fn, bool can)
        {
            var gb = GoldButton(() => { if (can) fn(); }, d.BtnH, d.FBtn, d.FStatus, 1);
            gb.Foot.style.width = d.BtnW; gb.Text.text = text;
            gb.Btn.SetEnabled(can); gb.Bg.style.unityBackgroundImageTintColor = can ? Color.white : Theme.Col(WAIT);
            if (!gb.Art) gb.Bg.style.backgroundColor = Theme.Col(can ? "#e8b54a" : "#1a2327");
            gb.Text.style.color = Theme.Col(can ? GOLD_TX : Theme.TX3);
            return gb;
        }

        /// <summary>Nút phụ ở chân bảng: viền vàng (Đội 5 người), đỏ (Giải tán) hay xám (Mời người, Thôi)</summary>
        Button Alt(string text, Action fn, string kind, bool can = true)
        {
            string bg = kind == "red" ? RED_BG : kind == "hot" ? RED_HOT : Theme.BG2, bd = kind == "gold" ? GOLD2 : kind == "red" ? RED_BD : kind == "hot" ? RED_HOT : Theme.TX4;
            string fg = kind == "gold" ? GOLD : kind == "red" ? RED_TX : Theme.TX1;
            var b = Flat(text, fn, bg, bd, fg, d.FStatus + 1, d.BtnH - 2); b.style.minWidth = d.AltW;
            if (!can) { b.SetEnabled(false); b.style.opacity = 0.45f; }
            return b;
        }

        /// <summary>
        /// Chân bảng đứng yên: câu bên trái và các nút bên phải (màn dọc: câu ở trên, nút ở dưới, nút vàng sát phải). tone 2 là chữ đỏ.
        /// Trả khung để bảng đặt hai trạng thái (thường, hỏi giải tán) chồng nhau
        /// </summary>
        VisualElement Foot(string status, int tone, params VisualElement[] btns)
        {
            var box = GearUi.El(); box.style.flexShrink = 0; box.style.height = d.Foot; box.style.borderTopWidth = 1; box.style.borderTopColor = Theme.Col(LINE);
            box.style.paddingLeft = tall ? d.Pad : d.Pad + 14; box.style.paddingRight = d.Pad + 8;
            var st = Lbl(status ?? "", d.FStatus, tone == 2 ? Theme.NG : Theme.TX2); if (tone == 2) UseBold(st);
            var row = Row(); row.style.flexShrink = 0;
            if (tall)
            {
                box.style.justifyContent = Justify.Center; st.style.marginBottom = 8; box.Add(st);
                row.style.justifyContent = Justify.SpaceBetween; box.Add(row);
            }
            else
            {
                box.style.flexDirection = FlexDirection.Row; box.style.alignItems = Align.Center;
                st.style.flexGrow = 1; st.style.flexShrink = 1; st.style.flexBasis = 0; st.style.marginRight = 10; box.Add(st); box.Add(row);
            }
            for (int i = 0; i < btns.Length; i++)
            {
                var e = btns[i]; if (e == null) continue;
                if (i > 0 && !tall) e.style.marginLeft = 10;
                row.Add(e);
            }
            return box;
        }

        /// <summary>Vùng cuộn dọc của thân bảng; minHeight 0 để co theo khung</summary>
        ScrollView Sc()
        {
            var s = Scroll(); s.style.minHeight = 0; s.style.flexBasis = 0; mainSc = s;
            return s;
        }

        static string SectLine(string sect, string branch, double lvl)
        {
            var sn = Skills.SECTS[string.IsNullOrEmpty(sect) ? "tanthu" : sect]?.Name ?? ""; var br = Skills.Branch(sect, branch)?.Name;
            return (string.IsNullOrEmpty(br) ? sn : sn + " " + br) + $", cấp {Fmt.Num(Math.Floor(lvl))}";
        }

        /* =================== Tab Đội của tôi (mục 4a) =================== */

        void Team(Game g, VisualElement content)
        {
            var busy = g.PartyBusy();
            if (g.Allies.Count == 0 || busy != null) { Solo(g, content, busy); return; }
            int n = g.Allies.Count + 1;
            var top = Row(); top.style.flexShrink = 0; top.style.paddingLeft = tall ? d.Pad : d.Pad + 14; top.style.paddingRight = tall ? d.Pad : d.Pad + 14;
            top.style.paddingTop = sheet ? 8 : 14; top.style.paddingBottom = sheet ? 6 : 10;
            var cnt = Lbl($"{n}/{Bots.PARTY_MAX} người", d.FHead, GOLD, true); cnt.style.whiteSpace = WhiteSpace.NoWrap; top.Add(cnt);
            var rt = Lbl($"{g.YvRoutes()} lưu phái", d.FText, Theme.TX2); rt.style.marginLeft = 10; rt.style.whiteSpace = WhiteSpace.NoWrap; top.Add(rt);
            var sp = GearUi.El(); sp.style.flexGrow = 1; top.Add(sp);
            if (!tall) top.Add(Modes(g));
            content.Add(top);
            if (tall)
            {
                var m = Modes(g); m.style.marginLeft = m.style.marginRight = d.Pad; m.style.marginBottom = 8; content.Add(m);
            }

            // Người chơi trước (đội trưởng), rồi đồng đội theo thứ tự vào đội, rồi ô trống
            var who = new List<Actor> { g.Player }; who.AddRange(g.Allies);
            int empty = Math.Max(0, Bots.PARTY_MAX - who.Count);
            if (tall)
            {
                var sc = Sc(); sc.style.paddingLeft = sc.style.paddingRight = d.Pad;
                for (int i = 0; i < who.Count; i++) sc.Add(MemberRow(g, who[i], i == 0));
                for (int i = 0; i < empty; i++) sc.Add(EmptySlot());
                content.Add(sc);
            }
            else
            {
                var grid = GearUi.El(); grid.style.flexGrow = 1; grid.style.flexShrink = 1; grid.style.minHeight = 0;
                grid.style.paddingLeft = grid.style.paddingRight = d.Pad + 14 - d.Gap / 2; grid.style.paddingBottom = sheet ? 6 : 12;
                for (int r = 0; r < 2; r++)
                {
                    var row = Row(); row.style.flexGrow = 1; row.style.flexBasis = 0; row.style.alignItems = Align.Stretch; row.style.minHeight = 0;
                    for (int col = 0; col < 4; col++)
                    {
                        int i = r * 4 + col;
                        var cell = i < who.Count ? MemberCard(g, who[i], i == 0) : EmptySlot();
                        cell.style.flexGrow = 1; cell.style.flexBasis = 0; cell.style.marginLeft = cell.style.marginRight = d.Gap / 2; cell.style.marginBottom = d.Gap;
                        row.Add(cell);
                    }
                    grid.Add(row);
                }
                content.Add(grid);
            }

            // Chân bảng: thường (câu theo chế độ, Giải tán, Bổ sung đội) và hỏi giải tán (Thôi, Giải tán)
            var stack = GearUi.El(); stack.style.flexShrink = 0;
            footNormal = Foot(g.PartyMode == "hold" ? S_HOLD : S_FOLLOW, 0, Alt("Giải tán", () => ArmDisband(true), "red"), Gold("Bổ sung đội", () => Go(T_QUICK), n < Bots.PARTY_MAX).Foot);
            footArmed = Foot($"Giải tán thật à? {n - 1} người đang nhìn bạn.", 2, Alt("Thôi", () => ArmDisband(false), "sub"), Alt("Giải tán", () => DoDisband(g), "hot"));
            stack.Add(footNormal); stack.Add(footArmed); ArmDisband(disbandArm);
            content.Add(stack);
            LiveTick(g);
        }

        /// <summary>Hai nút Đi theo | Đứng canh, nút đang chọn nền vàng; màn dọc chia đều bề ngang</summary>
        VisualElement Modes(Game g)
        {
            var r = Row(); r.style.flexShrink = 0;
            foreach (var (mode, text) in new[] { ("follow", "Đi theo"), ("hold", "Đứng canh") })
            {
                bool on = g.PartyMode == mode; string m = mode;
                var b = Flat(text, () => { if (g.PartyMode != m) { g.SetPartyMode(m); Refresh(); } }, on ? "#e8b54a" : Theme.BG2, on ? GOLD : Theme.TX4, on ? GOLD_TX : Theme.TX1, d.FMode, d.ModeH);
                if (tall) { b.style.flexGrow = 1; b.style.flexBasis = 0; } else b.style.minWidth = d.ModeW;
                if (mode == "hold") b.style.marginLeft = 6;
                r.Add(b);
            }
            return r;
        }

        /// <summary>Phái, nhánh của một người trong đội (người chơi hay đồng đội: nhân vật thật, dưới cấp bái sư là Tân Thủ)</summary>
        static (string sect, string branch) SectOf(Game g, Actor a, bool me)
        {
            if (me) return (g.C.Sect, g.C.Branch);
            var c = g.AllyChar(a); if (c != null) return (c.Sect, c.Branch);
            var b = g.AllyDef(a); return (b?.Sect, b?.Branch);
        }

        /// <summary>Nhãn "Đội trưởng" góc trên trái của thẻ người chơi</summary>
        VisualElement LeaderTag()
        {
            var t = Lbl("Đội trưởng", sheet ? 10 : 11, GOLD_TX, true); t.style.whiteSpace = WhiteSpace.NoWrap; Abs(t, 0, 0);
            t.style.backgroundColor = Theme.Col("#d9a440"); t.style.paddingLeft = t.style.paddingRight = 5; t.style.paddingTop = t.style.paddingBottom = 1;
            return t;
        }

        /// <summary>Thanh máu mảnh đỏ trên rãnh tối; trả phần đổ đầy</summary>
        VisualElement HpBar(VisualElement host, out VisualElement fill)
        {
            var track = GearUi.El(); track.style.height = d.Bar; track.style.flexShrink = 0; track.style.backgroundColor = Theme.Col("#3a1410"); track.style.alignSelf = Align.Stretch;
            fill = GearUi.El(); fill.style.height = Length.Percent(100); fill.style.backgroundColor = Theme.Col("#d84a3a"); track.Add(fill);
            host.Add(track); return track;
        }

        /// <summary>
        /// Vùng nút Kích của một đồng đội: hàng thường (Kích) và hàng hỏi lại (Thôi, Kích thật nền đỏ) chồng nhau, chỉ hiện một (mục 4a,
        /// kích hai bước ngay trong thẻ, không mở hộp thoại); stretch là nút giãn hết bề ngang thẻ
        /// </summary>
        VisualElement KickZone(Game g, Actor a, bool stretch)
        {
            var z = GearUi.El(); z.style.flexShrink = 0;
            var normal = Row(); normal.style.justifyContent = Justify.Center;
            var kb = Flat("Kích", () => Arm(a.Id), RED_BG, RED_BD, RED_TX, d.FKick, d.KickH);
            if (stretch) { kb.style.flexGrow = 1; } else kb.style.minWidth = d.KickH * 1.25f;
            normal.Add(kb);
            var armed = Row(); armed.pickingMode = PickingMode.Position; armed.style.justifyContent = Justify.Center;
            var no = Flat("Thôi", () => Arm(0), Theme.BG2, Theme.TX4, Theme.TX1, d.FKick, d.KickH);
            var yes = Flat("Kích thật", () => DoKick(g, a.Id), RED_HOT, RED_HOT, "#ffffff", d.FKick, d.KickH); yes.style.marginLeft = 6;
            if (stretch) { no.style.flexGrow = 1; no.style.flexBasis = 0; yes.style.flexGrow = 1; yes.style.flexBasis = 0; }
            armed.Add(no); armed.Add(yes);
            z.Add(normal); z.Add(armed);
            kickZones[a.Id] = (normal, armed);
            bool on = armId == a.Id;
            normal.style.display = on ? DisplayStyle.None : DisplayStyle.Flex; armed.style.display = on ? DisplayStyle.Flex : DisplayStyle.None;
            return z;
        }

        /// <summary>Thẻ người trong đội (máy tính, màn ngang): viền trên màu phái, huy hiệu, tên, phái nhánh cấp, thanh máu, máu %, nút Kích</summary>
        VisualElement MemberCard(Game g, Actor a, bool me)
        {
            var (sect, branch) = SectOf(g, a, me);
            var card = GearUi.El(); card.style.backgroundColor = Theme.Col(ROW_BG); GearUi.Bd(card, Theme.Col(ROW_BD));
            card.style.borderTopWidth = 3; card.style.borderTopColor = Theme.Col(PartyBadge.Hex(sect));
            card.style.alignItems = Align.Center; card.style.justifyContent = Justify.Center; card.style.overflow = Overflow.Hidden;
            float px = sheet ? 6 : 12; card.style.paddingLeft = card.style.paddingRight = px; card.style.paddingTop = sheet ? 4 : 10; card.style.paddingBottom = sheet ? 5 : 10;
            var badge = PartyBadge.Make(sect, d.Badge, d.FBadge); badge.style.marginBottom = sheet ? 2 : 6; card.Add(badge);
            var nm = Lbl(me ? g.C.Name : a.Name, d.FName, Theme.TX1, true); nm.style.whiteSpace = WhiteSpace.NoWrap; nm.style.overflow = Overflow.Hidden; nm.style.textOverflow = TextOverflow.Ellipsis;
            nm.style.maxWidth = Length.Percent(100); nm.style.unityTextAlign = TextAnchor.MiddleCenter; card.Add(nm);
            var sub = Lbl(SectLine(sect, branch, me ? g.C.Lvl : a.Lvl), d.FSub, Theme.TX3); sub.style.whiteSpace = WhiteSpace.NoWrap; sub.style.overflow = Overflow.Hidden;
            sub.style.textOverflow = TextOverflow.Ellipsis; sub.style.maxWidth = Length.Percent(100); sub.style.marginBottom = sheet ? 3 : 6; card.Add(sub);
            var lv = new Live { A = a, Me = me, Card = card, Sub = sub };
            var track = HpBar(card, out lv.Bar); track.style.marginLeft = track.style.marginRight = sheet ? 2 : 8;
            lv.Hp = Lbl("", d.FSmall, Theme.TX3); lv.Hp.style.marginTop = 3; lv.Hp.style.whiteSpace = WhiteSpace.NoWrap; if (sheet) lv.Hp.style.display = DisplayStyle.None; card.Add(lv.Hp);
            lv.Down = Lbl("", d.FSmall, DOWN); lv.Down.style.marginTop = 3; lv.Down.style.whiteSpace = WhiteSpace.NoWrap; lv.Down.style.display = DisplayStyle.None; card.Add(lv.Down);
            if (!me) { var kz = KickZone(g, a, true); kz.style.alignSelf = Align.Stretch; kz.style.marginTop = sheet ? 4 : 10; kz.style.marginLeft = kz.style.marginRight = sheet ? 0 : 6; card.Add(kz); }
            else { var pad = GearUi.El(); pad.style.height = d.KickH; pad.style.marginTop = sheet ? 4 : 10; card.Add(pad); card.Add(LeaderTag()); }
            lives.Add(lv);
            return card;
        }

        /// <summary>Hàng người trong đội (màn dọc): viền trái màu phái, huy hiệu, tên, phái nhánh cấp, dòng gục, thanh máu, nút Kích bên phải</summary>
        VisualElement MemberRow(Game g, Actor a, bool me)
        {
            var (sect, branch) = SectOf(g, a, me);
            var row = Row(); row.style.backgroundColor = Theme.Col(ROW_BG); GearUi.Bd(row, Theme.Col(ROW_BD)); row.style.borderLeftWidth = 3; row.style.borderLeftColor = Theme.Col(PartyBadge.Hex(sect));
            row.style.minHeight = d.RowH + 18; row.style.marginBottom = d.Gap; row.style.paddingLeft = 10; row.style.paddingRight = 8; row.style.paddingTop = 8; row.style.paddingBottom = 8;
            var badge = PartyBadge.Make(sect, d.Badge, d.FBadge); badge.style.marginRight = 12; row.Add(badge);
            var mid = GearUi.El(); mid.style.flexGrow = 1; mid.style.flexShrink = 1; mid.style.minWidth = 0;
            var nm = Lbl(me ? g.C.Name : a.Name, d.FName, Theme.TX1, true); nm.style.whiteSpace = WhiteSpace.NoWrap; nm.style.overflow = Overflow.Hidden; nm.style.textOverflow = TextOverflow.Ellipsis; mid.Add(nm);
            var sub = Lbl(SectLine(sect, branch, me ? g.C.Lvl : a.Lvl), d.FSub, Theme.TX3); sub.style.whiteSpace = WhiteSpace.NoWrap; sub.style.overflow = Overflow.Hidden; sub.style.textOverflow = TextOverflow.Ellipsis; mid.Add(sub);
            var lv = new Live { A = a, Me = me, Card = row, Sub = sub };
            lv.Down = Lbl("", d.FSub, DOWN); lv.Down.style.whiteSpace = WhiteSpace.NoWrap; lv.Down.style.display = DisplayStyle.None; mid.Add(lv.Down);
            var track = HpBar(mid, out lv.Bar); track.style.marginTop = 5; track.style.marginRight = 6;
            row.Add(mid);
            if (!me) { var kz = KickZone(g, a, false); kz.style.marginLeft = 6; row.Add(kz); }
            else row.Add(LeaderTag());
            lives.Add(lv);
            return row;
        }

        /// <summary>Ô trống viền đứt "+ Mời thêm": bấm sang tab Mời người</summary>
        VisualElement EmptySlot()
        {
            var e = GearUi.El(); e.pickingMode = PickingMode.Position;
            var dash = new Dashed { Col = Theme.Col(Theme.TX4, 0.9f) }; Abs(dash, 0, 0, 0, 0); e.Add(dash);
            var plus = Lbl("+", tall ? d.FName + 4 : d.FHead + 4, GOLD, true); plus.style.unityTextAlign = TextAnchor.MiddleCenter;
            var t = Lbl("Mời thêm", d.FName, Theme.TX1, true); t.style.whiteSpace = WhiteSpace.NoWrap;
            if (tall)
            {
                e.style.flexDirection = FlexDirection.Row; e.style.alignItems = Align.Center; e.style.height = d.RowH; e.style.marginBottom = d.Gap; e.style.paddingLeft = 24;
                plus.style.width = d.Badge; plus.style.marginRight = 12; e.Add(plus); e.Add(t);
            }
            else { e.style.alignItems = Align.Center; e.style.justifyContent = Justify.Center; e.Add(plus); e.Add(t); }
            e.AddManipulator(new Clickable(() => Go(T_INVITE)));
            return e;
        }

        /// <summary>Chưa có đội (hay đang ở chiến trường): icon to_doi, câu dẫn, nút Mời người và nút vàng Lập nhanh</summary>
        void Solo(Game g, VisualElement content, string busy)
        {
            var mid = GearUi.El(); mid.style.flexGrow = 1; mid.style.flexShrink = 1; mid.style.minHeight = 0; mid.style.alignItems = Align.Center; mid.style.justifyContent = Justify.Center;
            mid.style.paddingLeft = mid.style.paddingRight = d.Pad * 2;
            var icon = Resources.Load<Texture2D>("Icons/Hud/to_doi");
            if (icon != null) { var im = new Image { image = icon, scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore }; im.style.width = im.style.height = d.Icon; im.style.marginBottom = sheet ? 6 : 12; mid.Add(im); }
            var t = Lbl(busy ?? S_SOLO_T, d.FEmpty, "#f3d27a", true); t.style.unityTextAlign = TextAnchor.MiddleCenter; t.style.marginBottom = 8; mid.Add(t);
            if (busy == null) { var s = Lbl(S_SOLO, d.FText + 1, Theme.TX2); s.style.unityTextAlign = TextAnchor.MiddleCenter; s.style.maxWidth = tall ? 400 : 560; mid.Add(s); }
            content.Add(mid);
            bool can = busy == null;
            content.Add(Foot(busy ?? "Chưa có đội.", busy != null ? 2 : 0, Alt("Mời người", () => Go(T_INVITE), "sub", can), Gold("Lập nhanh", () => Go(T_QUICK), can).Foot));
        }

        /// <summary>Mỗi khung: thanh máu, máu %, dòng gục và độ mờ thẻ gục (chỉ ghi style khi số đổi)</summary>
        void LiveTick(Game g)
        {
            foreach (var lv in lives)
            {
                var a = lv.Me ? g.Player : lv.A; if (a == null || a.St == null) continue;
                int pct = a.St.HpMax > 0 ? Mathf.Clamp(Mathf.RoundToInt((float)(a.Hp / a.St.HpMax * 100)), 0, 100) : 0;
                bool dn = a.Hp <= 0; int sec = dn && !lv.Me ? Mathf.CeilToInt((float)g.AllyDownLeft(a)) : 0;
                if (pct != lv.Pct) { lv.Pct = pct; lv.Bar.style.width = Length.Percent(pct); if (lv.Hp != null) lv.Hp.text = $"Máu {pct}%"; }
                if (dn != lv.Dn || (dn && sec != lv.Sec))
                {
                    lv.Dn = dn; lv.Sec = sec;
                    lv.Card.style.opacity = dn ? 0.75f : 1;
                    if (lv.Down != null) { lv.Down.style.display = dn ? DisplayStyle.Flex : DisplayStyle.None; lv.Down.text = lv.Me ? "Gục" : $"Gục, {sec} giây nữa dậy"; }
                    if (lv.Hp != null && !sheet) lv.Hp.style.display = dn ? DisplayStyle.None : DisplayStyle.Flex;
                }
            }
        }

        /// <summary>Bấm Kích (id đồng đội) hay Thôi (0): đổi hàng nút tại chỗ, không dựng lại bảng</summary>
        void Arm(double id)
        {
            if (armId != 0 && kickZones.TryGetValue(armId, out var o)) { o.normal.style.display = DisplayStyle.Flex; o.armed.style.display = DisplayStyle.None; }
            armId = id;
            if (id != 0 && kickZones.TryGetValue(id, out var z)) { z.normal.style.display = DisplayStyle.None; z.armed.style.display = DisplayStyle.Flex; }
        }

        /// <summary>Chân bảng hỏi giải tán hay trở lại như thường</summary>
        void ArmDisband(bool on)
        {
            disbandArm = on;
            if (footNormal != null) footNormal.style.display = on ? DisplayStyle.None : DisplayStyle.Flex;
            if (footArmed != null) footArmed.style.display = on ? DisplayStyle.Flex : DisplayStyle.None;
        }

        void DoKick(Game g, double id) { Kick(g, id); Refresh(); }
        void DoDisband(Game g) { Disband(g); Refresh(); }

        /// <summary>Lệnh của các nút (dùng chung với DevSeed): kích, giải tán, mời, lập nhanh rồi về tab Đội của tôi</summary>
        static void Kick(Game g, double id) { g.KickAlly(id); armId = 0; }
        static void Disband(Game g) { g.Disband(); disbandArm = false; }
        static void Invite(Game g, string id) => g.InviteById(id);
        static void Form(Game g, int n) { g.FormParty(n, QUICK[quickSel].Role, 0); if (g.Allies.Count > 0) { tab = T_TEAM; armId = 0; disbandArm = false; } }

        /* =================== Tab Mời người (mục 4b) =================== */

        /// <summary>Một người mời được hay không: id (bot giang hồ hoặc Bots.ALL), tên, phái, nhánh, cấp, chỗ đang ở, thân thiện, mã lý do không mời được</summary>
        sealed class Cand { public string Id, Name, Sect, Branch, Where, Block; public double Lvl, Fr; public bool Pal, New, Gh; }

        /// <summary>Phái đã có trong đội (người chơi và đồng đội, như FormParty)</summary>
        static HashSet<string> TeamSects(Game g)
        {
            var h = new HashSet<string> { g.C.Sect }; foreach (var a in g.Allies) { var b = g.AllyDef(a); if (b != null) h.Add(b.Sect); }
            return h;
        }

        /// <summary>
        /// Danh sách Mời người theo lọc và ô tìm: giang hồ bật thì người đang online (người offline chỉ hiện khi gõ đúng tên), tắt thì cả dàn tổ
        /// đội. Xếp hảo hữu trước, rồi phái đội chưa có, rồi cấp gần người chơi
        /// </summary>
        static List<Cand> Cands(Game g)
        {
            var r = new List<Cand>(); var have = TeamSects(g); string q = (query ?? "").Trim(), fq = Search.Fold(q);
            bool Keep(string sect, string name, bool on)
            {
                if (!on && (fq.Length == 0 || Search.Fold(name) != fq)) return false;
                if (filter == -1 && have.Contains(sect)) return false;
                if (filter >= 0 && filter < Skills.JOINABLE.Length && sect != Skills.JOINABLE[filter]) return false;
                return q.Length == 0 || Search.Match(q, name);
            }
            if (g.GhPool)
            {
                foreach (var x in g.Gh)
                {
                    if (!Keep(x.Def.Sect, x.Def.Name, x.On)) continue;
                    string map = x.S.Map != null && World.MAP.Has(x.S.Map) ? World.MAP[x.S.Map].Name : null;
                    string where = !x.On ? "Không online." : x.Stall ? "Đang bày sạp." : g.GhPartyOf(x) != null || x.Act == "phoban" ? "Đang đi phó bản." : map != null ? $"Đang ở {map}." : "";
                    r.Add(new Cand { Id = x.Def.Id, Name = x.Def.Name, Sect = x.Def.Sect, Branch = x.Def.Branch, Lvl = Math.Floor(x.S.Lvl), Fr = Math.Round(x.S.Fr), Where = where, Pal = Game.IsPal(x), New = !have.Contains(x.Def.Sect), Gh = true, Block = g.InviteBlock(x.Def.Id) });
                }
            }
            else
                foreach (var b in Bots.ALL)
                {
                    if (!Keep(b.Sect, b.Name, true)) continue;
                    r.Add(new Cand { Id = b.Id, Name = b.Name, Sect = b.Sect, Branch = b.Branch, Lvl = g.BotLvl(b), Where = "", New = !have.Contains(b.Sect), Block = g.InviteBlock(b.Id) });
                }
            double me = g.C.Lvl;
            r.Sort((a, b) =>
            {
                if (a.Pal != b.Pal) return a.Pal ? -1 : 1;
                if (a.New != b.New) return a.New ? -1 : 1;
                int c = Math.Abs(a.Lvl - me).CompareTo(Math.Abs(b.Lvl - me)); if (c != 0) return c;
                return string.CompareOrdinal(a.Name, b.Name);
            });
            return r;
        }

        /// <summary>Nhãn ngắn của lý do không mời được (mục 4b), theo mã Game.InviteBlock</summary>
        static string BlockLabel(string code) =>
            code == "stall" ? "Đang bày sạp" : code == "busy" ? "Ở đội khác" : code == "in" ? "Đã vào đội" : code == "full" ? $"Đội đủ {Bots.PARTY_MAX}" : code == "off" ? "Không online" : "Không có";

        /// <summary>Chữ ký danh sách Mời người (online, sạp, đội bot, cấp của người trong giang hồ; đội của người chơi): đổi thì làm mới danh sách</summary>
        static string InvSig(Game g)
        {
            var b = new StringBuilder(); b.Append(g.Allies.Count).Append('|');
            foreach (var a in g.Allies) b.Append(a.Id).Append(',');
            if (g.GhPool) foreach (var x in g.Gh) b.Append(x.On ? 1 : 0).Append(x.Stall ? 1 : 0).Append(g.GhPartyOf(x) != null ? 1 : 0).Append(Math.Floor(x.S.Lvl)).Append(x.S.Map).Append(Game.IsPal(x) ? 1 : 0);
            return b.ToString();
        }

        void Invite(Game g, VisualElement content)
        {
            int n = g.Allies.Count + 1; var busy = g.PartyBusy();
            // Hàng lọc: ô tìm tên, Tất cả, Phái đội chưa có, mười phái (máy tính xuống dòng, điện thoại cuộn ngang một hàng)
            var bar = GearUi.El(); bar.style.flexShrink = 0; bar.style.paddingLeft = tall ? d.Pad : d.Pad + 14; bar.style.paddingRight = tall ? d.Pad : d.Pad + 14;
            bar.style.paddingTop = sheet ? 8 : 14; bar.style.paddingBottom = sheet ? 6 : 10;
            VisualElement chipRow;
            if (sheet)
            {
                var hs = new ScrollView(ScrollViewMode.Horizontal); hs.horizontalScrollerVisibility = ScrollerVisibility.Hidden; hs.verticalScrollerVisibility = ScrollerVisibility.Hidden;
                hs.style.flexShrink = 0; hs.style.height = d.Chip + 8; hs.style.overflow = Overflow.Hidden;
                // Theme rỗng: vùng nhìn không tự cắt, phần chứa bị ép bằng vùng nhìn (như Ui.FixScroll của cuộn dọc)
                var vp = hs.contentViewport; vp.style.flexGrow = 1; vp.style.overflow = Overflow.Hidden;
                var cc = hs.contentContainer; cc.style.flexDirection = FlexDirection.Row; cc.style.alignItems = Align.Center; cc.style.flexShrink = 0; cc.style.flexGrow = 0;
                chipRow = cc; bar.Add(hs);
            }
            else { chipRow = Row(true); bar.Add(chipRow); }
            chipRow.Add(SearchBox(g));
            AddChip(chipRow, "Tất cả", -2); AddChip(chipRow, "Phái đội chưa có", -1);
            for (int i = 0; i < Skills.JOINABLE.Length; i++) AddChip(chipRow, Skills.SECTS[Skills.JOINABLE[i]]?.Name ?? Skills.JOINABLE[i], i);
            PaintChips();
            content.Add(bar);

            var sc = Sc(); sc.style.paddingLeft = sc.style.paddingRight = tall ? d.Pad : d.Pad + 14;
            invList = GearUi.El(); sc.Add(invList); content.Add(sc);
            FillInvite(g);
            content.Add(Foot(busy ?? $"Đội đang có {n}/{Bots.PARTY_MAX} người, {g.YvRoutes()} lưu phái. Chỉ mời được người đang online và rảnh.", busy != null ? 2 : 0));
        }

        /// <summary>Ô tìm theo tên: gõ tới đâu lọc tới đó, chỉ làm mới danh sách (không dựng lại bảng nên không mất con trỏ)</summary>
        VisualElement SearchBox(Game g)
        {
            var f = new TextField { value = query ?? "" };
            f.textEdition.placeholder = "Tìm theo tên"; f.textEdition.hidePlaceholderOnFocus = true;
            f.textSelection.cursorColor = Theme.Col(GOLD); f.textSelection.selectionColor = Theme.Col(GOLD2, 0.45f);
            f.style.width = d.SearchW; f.style.height = d.Chip; f.style.flexShrink = 0; f.style.fontSize = d.FChip;
            f.style.marginLeft = 0; f.style.marginRight = 6; f.style.marginTop = f.style.marginBottom = 3;
            var input = f.Q(className: TextField.inputUssClassName);
            if (input != null)
            {
                input.style.backgroundColor = Theme.Col(Theme.BG1); input.style.color = Theme.Col(Theme.TX1); GearUi.Bd(input, Theme.Col(Theme.TX4, 0.8f)); Radius(input, 2);
                input.style.paddingLeft = 8; input.style.paddingRight = 4; input.style.paddingTop = input.style.paddingBottom = 0;
            }
            f.RegisterValueChangedCallback(e => { query = e.newValue ?? ""; if (App?.G != null) FillInvite(App.G); });
            return f;
        }

        /// <summary>Một nút lọc; k như biến filter</summary>
        void AddChip(VisualElement row, string text, int k)
        {
            var b = Flat(text, null, Theme.BG2, Theme.TX4, Theme.TX1, d.FChip, d.Chip);
            b.clicked += () => { if (filter == k) return; filter = k; PaintChips(); if (App?.G != null) FillInvite(App.G); };
            b.style.marginRight = 6; b.style.marginTop = b.style.marginBottom = 3;
            chips.Add((b, k)); row.Add(b);
        }

        /// <summary>Tô nút lọc: đang chọn nền vàng; "Phái đội chưa có" viền xanh</summary>
        void PaintChips()
        {
            foreach (var (b, k) in chips)
            {
                bool on = filter == k;
                b.style.backgroundColor = Theme.Col(on ? "#e8b54a" : k == -1 ? "#0f2219" : Theme.BG2);
                GearUi.Bd(b, Theme.Col(on ? GOLD : k == -1 ? NEW : Theme.TX4, on ? 1 : 0.8f));
                b.style.color = Theme.Col(on ? GOLD_TX : k == -1 ? NEW : Theme.TX1);
            }
        }

        /// <summary>Làm mới danh sách Mời người (không dựng lại bảng): mỗi người một hàng, lọc phái không ai thì câu "đi vắng"</summary>
        void FillInvite(Game g)
        {
            if (invList == null) return;
            invSig = InvSig(g); invNext = Time.unscaledTime + 1;
            invList.Clear();
            var list = Cands(g); bool busy = g.PartyBusy() != null;
            if (list.Count == 0)
            {
                var box = GearUi.El(); box.style.alignItems = Align.Center; box.style.paddingTop = sheet ? 24 : 48;
                string q = (query ?? "").Trim();
                if (q.Length > 0 && filter == -2) box.Add(Lbl($"Không thấy ai tên \"{q}\".", d.FText + 1, Theme.TX2));
                else
                {
                    var t = Lbl(S_AWAY_T, d.FEmpty - 4, "#f3d27a", true); t.style.marginBottom = 6; box.Add(t);
                    box.Add(Lbl(S_AWAY, d.FText + 1, Theme.TX2));
                }
                invList.Add(box); return;
            }
            foreach (var x in list) invList.Add(InvRow(g, x, busy));
        }

        /// <summary>Hàng một người: huy hiệu, tên, nhãn Hảo hữu, Phái mới, phái nhánh cấp và chỗ đang ở, thân thiện (máy tính), nút Mời hay lý do</summary>
        VisualElement InvRow(Game g, Cand x, bool busy)
        {
            bool can = x.Block == null && !busy;
            var row = Row(); row.style.minHeight = d.RowH; row.style.borderBottomWidth = 1; row.style.borderBottomColor = Theme.Col(LINE); row.style.paddingTop = row.style.paddingBottom = sheet ? 4 : 6;
            if (!can) row.style.opacity = 0.55f;
            var badge = PartyBadge.Make(x.Sect, d.RowBadge, Mathf.RoundToInt(d.RowBadge * 0.36f)); badge.style.marginRight = sheet ? 8 : 14; row.Add(badge);
            var mid = GearUi.El(); mid.style.flexGrow = 1; mid.style.flexShrink = 1; mid.style.minWidth = 0;
            var top = Row(); top.style.flexWrap = Wrap.NoWrap;
            var nm = Lbl(x.Name, d.FName, Theme.TX1, true); nm.style.whiteSpace = WhiteSpace.NoWrap; nm.style.overflow = Overflow.Hidden; nm.style.textOverflow = TextOverflow.Ellipsis; nm.style.flexShrink = 1; top.Add(nm);
            if (x.Pal) top.Add(Tag("Hảo hữu", GOLD, "#2a2210"));
            if (x.New && x.Block != "in") top.Add(Tag("Phái mới", NEW, "#0f2219"));
            mid.Add(top);
            var sub = Lbl(SectLine(x.Sect, x.Branch, x.Lvl) + "." + (x.Where.Length > 0 ? " " + x.Where : ""), d.FSmall + (tall ? 1 : 0), Theme.TX3);
            sub.style.whiteSpace = WhiteSpace.NoWrap; sub.style.overflow = Overflow.Hidden; sub.style.textOverflow = TextOverflow.Ellipsis; mid.Add(sub);
            row.Add(mid);
            if (!sheet && x.Gh) { var fr = Lbl($"Thân thiện {Fmt.Num(x.Fr)}", d.FSmall, Theme.TX3); fr.style.whiteSpace = WhiteSpace.NoWrap; fr.style.marginLeft = 10; fr.style.marginRight = 14; row.Add(fr); }
            float bw = sheet ? (tall ? 86 : 76) : 92, bh = sheet ? (tall ? 40 : 28) : 30;
            string id = x.Id;
            Button b;
            if (can) b = Flat("Mời", () => { Invite(g, id); Refresh(); }, "#2a2210", GOLD2, GOLD, d.FKick, bh);
            else { b = Flat(busy ? "Không được" : BlockLabel(x.Block), null, ROW_BG, LINE, Theme.TX4, Mathf.Max(11, d.FKick - 2), bh); b.SetEnabled(false); }
            b.style.width = bw; b.style.marginLeft = 6; row.Add(b);
            return row;
        }

        /// <summary>Nhãn nhỏ viền màu cạnh tên (Hảo hữu, Phái mới)</summary>
        VisualElement Tag(string text, string col, string bg)
        {
            var t = Lbl(text, sheet ? 10 : 11, col, true); t.style.whiteSpace = WhiteSpace.NoWrap; t.style.flexShrink = 0;
            t.style.backgroundColor = Theme.Col(bg); GearUi.Bd(t, Theme.Col(col, 0.8f)); Radius(t, 2);
            t.style.paddingLeft = t.style.paddingRight = 4; t.style.marginLeft = 6;
            return t;
        }

        /* =================== Tab Lập nhanh (mục 4c) =================== */

        static Texture2D shade;
        /// <summary>Lớp tối dần xuống đáy phủ lên tranh thẻ (USS không có gradient), như tranh đầu của bảng Thế Giới</summary>
        static Texture2D Shade
        {
            get
            {
                if (shade != null) return shade;
                const int N = 64;
                shade = new Texture2D(1, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave, name = "toi-dan-to-doi" };
                var px = new Color32[N];
                for (int y = 0; y < N; y++) { float u = 1 - (y + 0.5f) / N, a = Mathf.Clamp01((u - 0.2f) / 0.8f); px[y] = new Color32(3, 8, 10, (byte)(a * a * 0.92f * 255)); }
                shade.SetPixels32(px); shade.Apply(false, true);
                return shade;
            }
        }

        void Quick(Game g, VisualElement content)
        {
            int n = g.Allies.Count + 1; var busy = g.PartyBusy();
            if (quickSel < 0 || quickSel >= QUICK.Length || DestLock(g, quickSel) != null) quickSel = 0;
            var head = tall ? GearUi.El() : Row(); head.style.flexShrink = 0;
            head.style.paddingLeft = head.style.paddingRight = tall ? d.Pad : d.Pad + 14; head.style.paddingTop = sheet ? 8 : 14; head.style.paddingBottom = sheet ? 6 : 10;
            var t = Lbl(S_QUICK_T, d.FHead, GOLD, true); t.style.whiteSpace = WhiteSpace.NoWrap; head.Add(t);
            var s = Lbl(S_QUICK, d.FText, Theme.TX2); if (!tall) s.style.marginLeft = 14; head.Add(s);
            content.Add(head);

            var sc = Sc(); float side = tall ? d.Pad : d.Pad + 14; sc.style.paddingLeft = side - d.Gap / 2; sc.style.paddingRight = side - d.Gap / 2;
            for (int i = 0; i < QUICK.Length; i += d.QCols)
            {
                var row = Row(); row.style.alignItems = Align.Stretch;
                for (int col = 0; col < d.QCols; col++)
                {
                    int k = i + col;
                    var cell = k < QUICK.Length ? DestCard(g, k) : GearUi.El();
                    cell.style.flexGrow = 1; cell.style.flexBasis = 0; cell.style.height = d.QCardH; cell.style.marginLeft = cell.style.marginRight = d.Gap / 2; cell.style.marginBottom = d.Gap;
                    row.Add(cell);
                }
                sc.Add(row);
            }
            content.Add(sc);

            int need = Game.PartyNeed(QUICK[quickSel].Role); bool open = busy == null && DestLock(g, quickSel) == null;
            string st = busy ?? (g.Allies.Count > 0 ? string.Format(S_QUICK_HAVE, n) : S_QUICK_NONE);
            content.Add(Foot(st, busy != null ? 2 : 0,
                Alt($"Đội {need} người", () => { Form(g, need - 1); Refresh(); }, "gold", open && n < need),
                Gold($"Đủ {Bots.PARTY_MAX} người", () => { Form(g, Bots.PARTY_MAX - 1); Refresh(); }, open && n < Bots.PARTY_MAX).Foot));
        }

        /// <summary>Thẻ một nơi: tranh đầu phủ kín, lớp tối dần, tên và dòng điều kiện góc dưới trái; đang chọn viền vàng; chưa đủ cấp thì tranh xám, không chọn được</summary>
        VisualElement DestCard(Game g, int i)
        {
            var q = QUICK[i]; var lk = DestLock(g, i); bool on = quickSel == i && lk == null;
            var card = GearUi.El(); card.pickingMode = PickingMode.Position; card.style.overflow = Overflow.Hidden; card.style.backgroundColor = Theme.Col("#0b1316");
            GearUi.Bd(card, Theme.Col(on ? GOLD : ROW_BD), on ? 2 : 1);
            var tex = ItemArt.UiPiece("TheGioi/" + q.Art);
            if (tex != null)
            {
                card.style.backgroundImage = new StyleBackground(tex);
                card.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Cover);
                card.style.backgroundPositionX = new BackgroundPosition(BackgroundPositionKeyword.Center);
                card.style.backgroundPositionY = new BackgroundPosition(BackgroundPositionKeyword.Top, new Length(q.Anchor, LengthUnit.Percent));
                if (lk != null) card.style.unityBackgroundImageTintColor = new Color(0.42f, 0.42f, 0.42f, 1);
            }
            var sh = new Image { image = Shade, scaleMode = ScaleMode.StretchToFill, pickingMode = PickingMode.Ignore }; Abs(sh, 0, 0, 0, 0); card.Add(sh);
            var txt = GearUi.El(); Abs(txt, sheet ? 10 : 14, null, 8, sheet ? 5 : 8);
            var nm = Lbl(q.Name, d.FQName, lk != null ? "#c9c2b0" : "#fff3d6", true); nm.style.whiteSpace = WhiteSpace.NoWrap;
            nm.style.textShadow = new TextShadow { offset = new Vector2(0, 2), blurRadius = 4, color = new Color(0, 0, 0, 0.9f) }; txt.Add(nm);
            var sub = Lbl(lk ?? DestCond(i), d.FQSub, lk != null ? "#b9b2a2" : "#e6dccb"); sub.style.whiteSpace = WhiteSpace.NoWrap; sub.style.overflow = Overflow.Hidden; sub.style.textOverflow = TextOverflow.Ellipsis;
            sub.style.textShadow = new TextShadow { offset = new Vector2(0, 1), blurRadius = 3, color = new Color(0, 0, 0, 0.9f) }; txt.Add(sub);
            card.Add(txt);
            if (lk == null) { int k = i; card.AddManipulator(new Clickable(() => { if (quickSel == k) return; quickSel = k; Refresh(); })); }
            return card;
        }

        /* =================== Viền đứt =================== */

        /// <summary>Khung viền đứt (USS không có border-style dashed): vẽ bằng Painter2D theo cỡ phần tử</summary>
        sealed class Dashed : VisualElement
        {
            public Color Col = Color.gray; public float Dash = 5, Gap = 4, W = 1;
            public Dashed() { pickingMode = PickingMode.Ignore; generateVisualContent += Draw; }
            void Draw(MeshGenerationContext mgc)
            {
                float w = layout.width, h = layout.height; if (float.IsNaN(w) || w < 4 || h < 4) return;
                var p = mgc.painter2D; p.strokeColor = Col; p.lineWidth = W; float o = W / 2;
                p.BeginPath();
                Seg(p, o, o, w - o, o); Seg(p, w - o, o, w - o, h - o); Seg(p, w - o, h - o, o, h - o); Seg(p, o, h - o, o, o);
                p.Stroke();
            }
            void Seg(Painter2D p, float ax, float ay, float bx, float by)
            {
                float len = Mathf.Sqrt((bx - ax) * (bx - ax) + (by - ay) * (by - ay)); if (len < 1) return;
                float ux = (bx - ax) / len, uy = (by - ay) / len;
                for (float t = 0; t < len; t += Dash + Gap)
                {
                    float e = Mathf.Min(len, t + Dash);
                    p.MoveTo(new Vector2(ax + ux * t, ay + uy * t)); p.LineTo(new Vector2(ax + ux * e, ay + uy * e));
                }
            }
        }

        /* =================== DevShot =================== */

        /// <summary>
        /// DevShot (-lk-panel "party_&lt;cảnh&gt;"): dựng đội rồi trả id bảng. Cảnh: doi0 (chưa có đội), doi (đội 5, một người gục), doi8 (đủ 8,
        /// một người gục), kich (đội 5, đang hỏi Kích người thứ hai), thoi (hỏi rồi bấm Thôi), kichthat (hỏi rồi bấm Kích thật), giai (hỏi giải tán),
        /// giaitan (bấm Giải tán), moi (tab Mời người, đội 4), moiok (bấm Mời người đầu tiên mời được), moiphai (lọc Phái đội chưa có), lap0
        /// (Lập nhanh khi chưa có đội), lap0ok (từ 0 người bấm nút "Đội {n} người"), lap4 (Lập nhanh khi đội 4 người), lap4ok (từ 4 người bấm
        /// "Đủ 8 người"). Đội dựng bằng FormParty như lệnh pt. Chỉ để chụp
        /// </summary>
        public static string DevSeed(Game g, string tag)
        {
            string k = tag.Substring(tag.IndexOf('_') + 1);
            armId = 0; disbandArm = false; filter = -2; query = ""; quickSel = 0;
            if (g.Allies.Count > 0) g.Disband();
            int size = k == "doi0" || k == "lap0" || k == "lap0ok" || k == "giaitan" ? 1 : k == "doi8" ? Bots.PARTY_MAX : k.StartsWith("moi", StringComparison.Ordinal) || k.StartsWith("lap4", StringComparison.Ordinal) ? 4 : 5;
            if (size > 1 || k == "giaitan") g.FormParty(Math.Max(1, (k == "giaitan" ? 5 : size) - 1));
            if ((k == "doi" || k == "doi8") && g.Allies.Count > 2) g.Allies[2].Hp = 0;
            Want = k.StartsWith("moi", StringComparison.Ordinal) ? T_INVITE : k.StartsWith("lap", StringComparison.Ordinal) && !k.EndsWith("ok", StringComparison.Ordinal) ? T_QUICK : T_TEAM;
            var second = g.Allies.Count > 1 ? g.Allies[1].Id : 0;
            if (k == "kich") devArm = second;
            if (k == "kichthat" && second != 0) Kick(g, second);
            if (k == "giai") devDisband = true;
            if (k == "giaitan") Disband(g);
            if (k == "moiphai") filter = -1;
            if (k == "moiok") { var first = Cands(g).Find(x => x.Block == null); if (first != null) Invite(g, first.Id); }
            if (k == "lap0ok") Form(g, Game.PartyNeed(null) - 1);
            if (k == "lap4ok") Form(g, Bots.PARTY_MAX - 1);
            g.Rev++;
            return "party";
        }
        /// <summary>DevShot: trạng thái hỏi kích, hỏi giải tán của cảnh vừa dựng, áp ở OnOpen (OnOpen xóa trạng thái hỏi lại)</summary>
        static double devArm; static bool devDisband;
    }
}
