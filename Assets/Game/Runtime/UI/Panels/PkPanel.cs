using System.Collections.Generic;
using System.Text;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Bảng Chiến Đấu (PK). Luật ở docs/thiet-ke/giang-ho.md mục 8, 8b; hình, chữ, cách bày theo docs/thiet-ke/giao-dien/chien-dau-pk.md và
    /// mockup Art/_Example/to-doi-pk/mockup/pk-*.jpg (khuôn bảng Thế Giới, ba cỡ). Từ trên xuống: năm thẻ chế độ trên một hàng (icon trên đế
    /// de_icon, tên theo màu chế độ, thẻ đang bật viền và nền ánh màu, nhãn "Đang bật"), rồi phần cuộn: khung mô tả chế độ đang bật kèm các
    /// chế độ đánh được, Điểm PK (mười vạch, ba mốc hậu quả), Quanh đây (người đánh được, nút Đánh), Cừu nhân (nút Xóa thù). Máy tính và màn
    /// ngang chia hai cột từ Điểm PK, màn dọc một cột. Chân bảng đứng yên: câu theo điểm PK kèm nút Tới Bộ đầu hay Mua Tiêu Kiếp Tán; bấm
    /// thẻ Đồ sát thì chân bảng đổi thành câu hỏi lại. Mở từ nút PK trên khung người chơi. Mọi số đọc từ GiangHo.PK_* và Game; bảng không
    /// dựng lại theo g.Rev mà so chữ ký (Sig) nửa giây một lần vì người quanh đây đổi liên tục, giữ vị trí cuộn khi dựng lại.
    /// Col là màu tên của từng chế độ (bảng của chủ dự án 24/12/2026), dùng chung cho tên trên đầu và nút PK.
    /// </summary>
    public sealed class PkPanel : GamePanel
    {
        public override string Id => "pk";
        public override string Title => "Chiến Đấu";
        public override bool InMenu => false;
        public override float Width => D_DESK.W;
        public override bool RenderOnRev => false;
        public override bool Themed => true;
        public override bool Bare => true;
        public override bool Dense => true;
        public override bool SheetFill => true;
        public override Vector2 SheetBox => Tall ? new Vector2(D_PORT.W, D_PORT.H) : new Vector2(D_LAND.W, D_LAND.H);

        /// <summary>Màu tên theo chế độ PK: Luyện công xanh lá, Chiến đấu 1 vàng, 2 tím, 3 lam, Đồ sát đỏ; Tân Thủ (chưa nhập phái) trắng</summary>
        public static string Col(string mode, bool newbie = false) => newbie ? "#f6f2e8" : mode switch
        {
            "chien1" => "#ffd75a", "chien2" => "#c98bff", "chien3" => "#5fb4ff", "dosat" => "#ff5a4a", _ => "#86ff5c",
        };

        /// <summary>Lời mô tả từng chế độ (mục 3 của tài liệu), theo thứ tự Game.PK_MODES; BAOHO thay cho Luyện công khi còn Tân Thủ</summary>
        static readonly string[] DESC =
        {
            "Chỉ đánh quái, không đánh được người chơi khác. Người Đồ sát hay cừu nhân ra tay trước thì được đánh trả, giang hồ gọi là tự vệ chính đáng.",
            "Phe vàng, có hiềm khích lâu đời với phe tím và phe lam, vì sao thì không ai nhớ. Hạ gục không tăng điểm PK.",
            "Phe tím, nhìn vàng ngứa mắt, nhìn lam cũng ngứa mắt. Hạ gục không tăng điểm PK.",
            "Phe lam, tự nhận là phe hiền nhất, hai phe kia không đồng ý. Hạ gục không tăng điểm PK.",
            "Đánh được mọi người, trừ Tân Thủ. Mỗi mạng thêm 1 điểm PK, và bớt một người chào bạn ngoài đường.",
        };
        const string BAOHO = "Đang được Bảo hộ Tân Thủ: không ai đánh được bạn, bạn cũng chưa đánh được ai. Vào phái rồi hãy tính chuyện ân oán.";
        /// <summary>
        /// Mốc hậu quả đầu tiên: từ 1 điểm PK đã chịu phạt. Lõi so thẳng với 1 (PkDeathLoss, PkSurrenderWhy) nên GiangHo không có hằng riêng;
        /// hai mốc sau là GiangHo.PK_RED, PK_EQUIP_FROM
        /// </summary>
        const double PK_FIRST = 1;

        /* =================== Số đo theo cỡ màn =================== */

        /// <summary>Số đo một cỡ màn: máy tính bằng đơn vị giao diện (px của mockup), điện thoại bằng đơn vị tờ</summary>
        sealed class Dim
        {
            /// <summary>Khung; thanh tiêu đề; nút đóng; lề; icon thẻ chế độ, cách giữa thẻ, cao thẻ; cách giữa hai cột; vạch điểm cao; ô số mốc; icon nhỏ trong hàng; icon "Đánh được"; chân bảng</summary>
            public float W, H, Head, Close, Pad, Icon, CardGap, CardH, ColGap, BarH, NumBox, Mini, Hit, Foot;
            /// <summary>Cỡ chữ: tiêu đề bảng, tên thẻ, nhãn "Đang bật", lời mô tả, tiêu đề mục, chữ phụ, tên trong hàng, nút</summary>
            public int FTitle, FName, FChip, FText, FSec, FSmall, FRow, FBtn;
        }
        static readonly Dim D_DESK = new Dim
        {
            W = 1180, H = 692, Head = 62, Close = 34, Pad = 22, Icon = 92, CardGap = 12, CardH = 146, ColGap = 30, BarH = 14, NumBox = 24, Mini = 32, Hit = 30, Foot = 66,
            FTitle = 27, FName = 19, FChip = 12, FText = 16, FSec = 20, FSmall = 14, FRow = 16, FBtn = 15,
        };
        static readonly Dim D_LAND = new Dim
        {
            W = 800, H = 430, Head = 42, Close = 28, Pad = 12, Icon = 54, CardGap = 8, CardH = 86, ColGap = 16, BarH = 10, NumBox = 18, Mini = 24, Hit = 22, Foot = 44,
            FTitle = 20, FName = 14, FChip = 10, FText = 13, FSec = 15, FSmall = 12, FRow = 13, FBtn = 13,
        };
        static readonly Dim D_PORT = new Dim
        {
            W = 470, H = 900, Head = 40, Close = 28, Pad = 12, Icon = 60, CardGap = 6, CardH = 100, ColGap = 0, BarH = 12, NumBox = 20, Mini = 26, Hit = 24, Foot = 52,
            FTitle = 20, FName = 14, FChip = 10, FText = 14, FSec = 16, FSmall = 12, FRow = 14, FBtn = 14,
        };

        /// <summary>Màu: kẻ, nền thanh tiêu đề, nền và viền thẻ thường, vàng tiêu đề mục, đỏ vạch điểm, đỏ nhạt số mốc, xanh chấm online</summary>
        const string LINE = "#1f3036", HEAD_BG = "#0a1519", CARD_BG = "#0d191d", CARD_BD = "#2c4048", SEC = "#e8c46a", BAR = "#d9443a", MARK = "#ff9c8a", ON = "#4fd68a";

        Dim d; bool sheet, tall;
        /// <summary>Đang hỏi lại trước khi bật Đồ sát (chân bảng đổi thành câu hỏi, nút Thôi và Bật Đồ sát)</summary>
        bool askDosat;
        string sig; float next;
        ScrollView sc; Vector2 keep;

        /// <summary>Chỉ cho DevShot (-lk-pk …:hoi): lần mở tới hiện sẵn câu hỏi lại trước khi bật Đồ sát</summary>
        public static bool DevAsk;

        public override void OnOpen(Game g) { askDosat = DevAsk; DevAsk = false; sc = null; keep = Vector2.zero; sig = Sig(g); next = Time.unscaledTime + 0.5f; }

        /// <summary>Chữ ký những gì bảng hiện: chế độ, điểm PK, giờ ngồi tù, chỗ đứng, cừu nhân (online, map), người đánh được quanh đây</summary>
        static string Sig(Game g)
        {
            var s = new StringBuilder();
            s.Append(g.PkMode).Append(g.PkNewbie ? 'n' : '-').Append(Mathf.FloorToInt((float)g.PkPts)).Append('|').Append(Mathf.CeilToInt((float)(g.PkJail / 60)))
                .Append(g.Town ? 't' : '-').Append(g.PkField ? 'f' : '-').Append('|');
            foreach (var id in g.PkFoes) { var b = g.GhById(id); s.Append(id).Append(b != null && b.On ? '+' : '-').Append(b?.S.Map).Append(Mathf.FloorToInt((float)(b?.S.Lvl ?? 0))).Append(','); }
            s.Append('|');
            foreach (var a in g.PkTargets()) s.Append(a.Id).Append(g.PcPkMode(a)).Append(g.PcHostile(a) ? 'h' : '-').Append(',');
            return s.ToString();
        }

        public override void Frame(Game g)
        {
            if (Time.unscaledTime < next) return; next = Time.unscaledTime + 0.5f;
            var s = Sig(g); if (s != sig) { sig = s; Host.Refresh(); }
        }

        /* =================== Khung =================== */

        public override void Render(Game g)
        {
            var c = g.C; Theme.Use(c.Sect); var tone = Theme.Of(c.Sect);
            sheet = Sheet; tall = sheet && Tall; d = !sheet ? D_DESK : tall ? D_PORT : D_LAND;
            sig = Sig(g);
            if (sc != null) keep = sc.scrollOffset;

            var root = GearUi.El(); root.pickingMode = PickingMode.Position; root.style.alignItems = Align.Stretch;
            if (sheet) { root.style.flexGrow = 1; root.style.flexShrink = 1; root.style.minHeight = 0; } else root.style.height = d.H;
            root.style.backgroundColor = Theme.Col(Theme.BG0); Border(root, tone.Ac, 0.5f); Radius(root, 3);
            var glow = GearUi.El(); Abs(glow, -4, -4, -4, -4); Border(glow, tone.Ac2, 0.06f + tone.Aura * 0.25f, 3); Radius(glow, 6); root.Add(glow);

            root.Add(Header());
            root.Add(Cards(g));
            sc = Scroll(); sc.style.minHeight = 0; sc.style.flexBasis = 0;
            var body = GearUi.El(); body.style.paddingLeft = body.style.paddingRight = d.Pad; body.style.paddingBottom = d.Pad * 0.6f;
            body.Add(DescBox(g));
            if (tall)
            {
                body.Add(PointsBox(g));
                var near = NearBox(g); near.style.marginTop = d.Pad; body.Add(near);
                body.Add(FoesBox(g));
            }
            else
            {
                var two = Row(); two.style.alignItems = Align.FlexStart;
                var left = PointsBox(g); left.style.flexGrow = 1; left.style.flexShrink = 1; left.style.flexBasis = 0; left.style.minWidth = 0; left.style.marginRight = d.ColGap;
                var right = GearUi.El(); right.style.flexGrow = 1; right.style.flexShrink = 1; right.style.flexBasis = 0; right.style.minWidth = 0;
                right.Add(NearBox(g)); right.Add(FoesBox(g));
                two.Add(left); two.Add(right);
                body.Add(two);
            }
            sc.Add(body);
            root.Add(sc);
            root.Add(Foot(g));
            UiB.Restore(sc, keep);

            // Bốn góc ngoặc màu nhấn, đè lên mép khung như bảng Thế Giới
            var deco = GearUi.El(); Abs(deco, 0, 0, 0, 0); GearUi.Corners(deco, Theme.Col(tone.Ac, 0.9f), sheet ? 14 : 18, 2, 4); root.Add(deco);
            Body.Add(root);
        }

        /// <summary>Thanh tiêu đề: tên bảng bên trái, nút đóng bên phải</summary>
        VisualElement Header()
        {
            var head = Row(); head.style.height = d.Head; head.style.flexShrink = 0; head.style.paddingLeft = d.Pad + 6; head.style.paddingRight = d.Pad - 6;
            head.style.backgroundColor = Theme.Col(HEAD_BG); head.style.borderBottomWidth = 1; head.style.borderBottomColor = Theme.Col(LINE);
            head.style.borderTopLeftRadius = head.style.borderTopRightRadius = 3;
            var title = Lbl("Chiến Đấu", d.FTitle, "#f3dfae", true); title.style.letterSpacing = 1; title.style.whiteSpace = WhiteSpace.NoWrap; title.style.flexGrow = 1; head.Add(title);
            var close = Btn("×", () => Host.Close(), Theme.BG2, sheet ? 20 : 22);
            close.style.width = close.style.height = d.Close; close.style.flexShrink = 0; close.style.color = Theme.Col(Theme.TX2);
            close.style.paddingLeft = close.style.paddingRight = close.style.paddingTop = close.style.paddingBottom = 0; close.style.marginLeft = close.style.marginRight = 0;
            GearUi.Bd(close, Theme.Col(Theme.TX4, 0.8f)); Radius(close, 2);
            head.Add(close);
            return head;
        }

        /* =================== Năm thẻ chế độ =================== */

        /// <summary>Icon chế độ trên đế de_icon (như nút PK trên HUD: đế 70, icon 62 lùi vào 4); dim là icon tối còn 72%</summary>
        static VisualElement ModeIcon(string mode, float s, bool dim)
        {
            var ring = GearUi.El(); ring.style.width = ring.style.height = s; ring.style.flexShrink = 0;
            var t = ItemArt.UiPiece("Hud/de_icon");
            if (t != null) { ring.style.backgroundImage = new StyleBackground(t); ring.style.unityBackgroundScaleMode = ScaleMode.StretchToFill; }
            var art = new HudIcon("pk_" + mode); float inset = s * 4f / 70f; Abs(art, inset, inset, inset, inset);
            art.Paint(Theme.Col(Col(mode)), Theme.Col("#fff3d6"));
            if (dim) { var k = new Color(0.72f, 0.72f, 0.72f, 1); ring.style.unityBackgroundImageTintColor = k; art.style.unityBackgroundImageTintColor = k; }
            ring.Add(art);
            return ring;
        }

        /// <summary>Hàng năm thẻ: bấm là đổi chế độ, riêng Đồ sát thì hỏi lại ở chân bảng; Tân Thủ thì bốn thẻ sau mờ, không bấm được</summary>
        VisualElement Cards(Game g)
        {
            var row = Row(); row.style.flexShrink = 0; row.style.alignItems = Align.Stretch;
            row.style.paddingLeft = row.style.paddingRight = d.Pad; row.style.paddingTop = d.Pad * (sheet ? 0.8f : 1); row.style.paddingBottom = d.Pad * 0.7f;
            bool nb = g.PkNewbie; string cur = g.PkMode;
            for (int i = 0; i < Game.PK_MODES.Length; i++)
            {
                string m = Game.PK_MODES[i]; bool on = m == cur, lockd = nb && i > 0;
                string col = i == 0 && nb ? Col(m, true) : Col(m);
                var card = GearUi.El(); card.style.flexGrow = 1; card.style.flexBasis = 0; card.style.minWidth = 0; card.style.height = d.CardH;
                card.style.alignItems = Align.Center; card.style.justifyContent = Justify.Center; Radius(card, 2);
                if (i > 0) card.style.marginLeft = d.CardGap;
                if (on) { card.style.backgroundColor = Theme.Mix(CARD_BG, col, 0.16f); GearUi.Bd(card, Theme.Col(col), sheet ? 1.5f : 2); }
                else { card.style.backgroundColor = Theme.Col(CARD_BG); GearUi.Bd(card, Theme.Col(CARD_BD)); }
                card.Add(ModeIcon(m, d.Icon, !on));
                var name = Lbl(i == 0 && nb ? "Bảo hộ" : Game.PkModeName(m), d.FName, col, true); name.style.whiteSpace = WhiteSpace.NoWrap; name.style.marginTop = sheet ? 3 : 8;
                card.Add(name);
                if (on)
                {
                    var chip = Lbl("Đang bật", d.FChip, "#0b1013", true); Abs(chip, 0, 0); chip.style.backgroundColor = Theme.Col(col);
                    chip.style.paddingLeft = chip.style.paddingRight = sheet ? 4 : 6; chip.style.paddingTop = chip.style.paddingBottom = 1; chip.style.whiteSpace = WhiteSpace.NoWrap;
                    card.Add(chip);
                }
                if (lockd) card.style.opacity = 0.4f;
                else
                {
                    card.pickingMode = PickingMode.Position; string k = m;
                    card.AddManipulator(new Clickable(() =>
                    {
                        if (k == "dosat" && g.PkMode != "dosat") { askDosat = true; Host.Refresh(); return; }
                        askDosat = false; g.SetPkMode(k); Host.Refresh();
                    }));
                }
                row.Add(card);
            }
            return row;
        }

        /* =================== Phần cuộn =================== */

        /// <summary>Khung mô tả chế độ đang bật: vạch trái màu chế độ; bên phải (màn dọc: bên dưới) "Đánh được" kèm icon các chế độ đánh được</summary>
        VisualElement DescBox(Game g)
        {
            bool nb = g.PkNewbie; string m = g.PkMode, col = Col(m, nb);
            var box = GearUi.El(); box.style.flexDirection = tall ? FlexDirection.Column : FlexDirection.Row; box.style.alignItems = tall ? Align.FlexStart : Align.Center;
            box.style.backgroundColor = Theme.Mix(Theme.BG0, col, 0.09f); box.style.borderLeftWidth = 3; box.style.borderLeftColor = Theme.Col(col);
            box.style.paddingLeft = d.Pad * (sheet ? 0.9f : 0.8f); box.style.paddingRight = d.Pad * 0.8f; box.style.paddingTop = box.style.paddingBottom = sheet ? 8 : 14;
            box.style.marginBottom = d.Pad * (sheet ? 0.8f : 1);
            var txt = Lbl(nb ? BAOHO : DESC[System.Array.IndexOf(Game.PK_MODES, m)], d.FText, Theme.TX1); txt.style.flexGrow = 1; txt.style.flexShrink = 1; txt.style.minWidth = 0;
            if (!tall) { txt.style.flexBasis = 0; txt.style.marginRight = d.Pad; }
            box.Add(txt);
            var hit = tall ? Row() : GearUi.El(); hit.style.flexShrink = 0; hit.style.alignItems = tall ? Align.Center : Align.FlexEnd;
            if (tall) hit.style.marginTop = 6;
            var cap = Lbl("Đánh được", d.FSmall, col, true); cap.style.whiteSpace = WhiteSpace.NoWrap; hit.Add(cap);
            var icons = Row(); if (tall) cap.style.marginRight = 8; else icons.style.marginTop = 4;
            int n = 0;
            if (!nb) foreach (var x in Game.PK_MODES) if (Game.PkMay(m, x)) { var ic = ModeIcon(x, d.Hit, false); if (n++ > 0) ic.style.marginLeft = 3; icons.Add(ic); }
            if (n == 0) icons.Add(Lbl("Chỉ quái", d.FSmall, Theme.TX1, true));
            hit.Add(icons);
            box.Add(hit);
            return box;
        }

        /// <summary>Đầu một mục: tiêu đề vàng bên trái, chữ phụ xám bên phải</summary>
        VisualElement SecHead(string title, string right)
        {
            var r = Row(); r.style.justifyContent = Justify.SpaceBetween; r.style.marginBottom = sheet ? 4 : 8;
            var t = Lbl(title, d.FSec, SEC, true); t.style.whiteSpace = WhiteSpace.NoWrap; r.Add(t);
            if (!string.IsNullOrEmpty(right)) { var s = Lbl(right, d.FSmall, Theme.TX3); s.style.marginLeft = 8; s.style.unityTextAlign = TextAnchor.MiddleRight; s.style.flexShrink = 1; r.Add(s); }
            return r;
        }

        /// <summary>Điểm PK {n}/{trần}: mười vạch (đã có điểm thì đỏ), số dưới vạch (mốc màu đỏ nhạt), ba dòng hậu quả sáng lên khi đã chạm mốc</summary>
        VisualElement PointsBox(Game g)
        {
            var box = GearUi.El();
            int max = Mathf.RoundToInt((float)GiangHo.PK_MAX); double pts = System.Math.Floor(g.PkPts);
            box.Add(SecHead($"Điểm PK {Fmt.Num(pts)}/{Fmt.Num(GiangHo.PK_MAX)}", pts < PK_FIRST ? "Tay còn sạch, ngủ ngon" : "Đồ sát hạ gục một người là thêm 1"));
            var bars = Row(); var nums = Row(); nums.style.marginTop = 3;
            for (int i = 1; i <= max; i++)
            {
                bool fill = i <= pts, mark = i == PK_FIRST || i == GiangHo.PK_RED || i == GiangHo.PK_EQUIP_FROM;
                var b = GearUi.El(); b.style.flexGrow = 1; b.style.flexBasis = 0; b.style.height = d.BarH; if (i > 1) b.style.marginLeft = sheet ? 3 : 4; Radius(b, 1);
                b.style.backgroundColor = Theme.Col(fill ? BAR : "#0d191d"); GearUi.Bd(b, Theme.Col(fill ? "#ff7a66" : "#2a3c44", fill ? 0.8f : 1));
                bars.Add(b);
                var n = Lbl(Fmt.Num(i), d.FSmall, mark ? MARK : Theme.TX3, true); n.style.flexGrow = 1; n.style.flexBasis = 0; n.style.unityTextAlign = TextAnchor.MiddleCenter;
                if (i > 1) n.style.marginLeft = sheet ? 3 : 4;
                nums.Add(n);
            }
            box.Add(bars); box.Add(nums);
            var steps = new (double at, string text)[]
            {
                (PK_FIRST, "Không luyện được mật tịch. Chết thì rơi đồ trong túi, mất thêm tiền và kinh nghiệm."),
                (GiangHo.PK_RED, "Thanh máu đỏ, lính canh không cho vào thành."),
                (GiangHo.PK_EQUIP_FROM, "Chết có thể rơi cả đồ đang mặc."),
            };
            for (int i = 0; i < steps.Length; i++)
            {
                bool hit = pts >= steps[i].at;
                var r = Row(); r.style.alignItems = Align.FlexStart; r.style.marginTop = i == 0 ? (sheet ? 8 : 12) : (sheet ? 4 : 6);
                var nb = GearUi.El(); nb.style.width = nb.style.height = d.NumBox; nb.style.flexShrink = 0; nb.style.alignItems = Align.Center; nb.style.justifyContent = Justify.Center;
                nb.style.backgroundColor = Theme.Col(hit ? "#b8352b" : "#0d191d"); GearUi.Bd(nb, Theme.Col(hit ? "#ff7a66" : Theme.TX4, hit ? 0.9f : 0.8f));
                nb.Add(Lbl(Fmt.Num(steps[i].at), d.FSmall, hit ? "#ffffff" : Theme.TX3, true));
                r.Add(nb);
                var t = Lbl(steps[i].text, d.FText, hit ? Theme.TX1 : Theme.TX2); t.style.flexGrow = 1; t.style.flexShrink = 1; t.style.minWidth = 0; t.style.marginLeft = sheet ? 8 : 12;
                t.style.marginTop = Mathf.Max(0, (d.NumBox - d.FText * 1.3f) / 2);
                r.Add(t);
                box.Add(r);
            }
            return box;
        }

        /// <summary>Một hàng danh sách: icon hay chấm bên trái, tên và dòng phụ, nút bên phải; kẻ mảnh phía trên</summary>
        VisualElement ListRow(VisualElement lead, string name, string nameCol, string sub, Button btn)
        {
            var r = Row(); r.style.borderTopWidth = 1; r.style.borderTopColor = Theme.Col(LINE); r.style.paddingTop = r.style.paddingBottom = sheet ? 4 : 7;
            if (lead != null) { lead.style.marginRight = sheet ? 8 : 12; r.Add(lead); }
            var col = GearUi.El(); col.style.flexGrow = 1; col.style.flexShrink = 1; col.style.minWidth = 0;
            var n = Lbl(name, d.FRow, nameCol, true); n.style.whiteSpace = WhiteSpace.NoWrap; n.style.overflow = Overflow.Hidden; n.style.textOverflow = TextOverflow.Ellipsis; col.Add(n);
            var s = Lbl(sub, d.FSmall, Theme.TX3); col.Add(s);
            r.Add(col);
            if (btn != null) { btn.style.flexShrink = 0; btn.style.marginLeft = 8; r.Add(btn); }
            return r;
        }

        /// <summary>Nút trong hàng danh sách (ấn icon tiên hiệp qua UiIcons.Dress như mọi nút)</summary>
        Button RowBtn(Button b) { b.style.height = sheet ? (tall ? 30 : 26) : 34; b.style.marginTop = b.style.marginBottom = 0; return b; }

        /// <summary>Quanh đây: người đánh được ở gần (icon và tên theo màu chế độ của họ, nút Đánh); trống thì câu theo chế độ</summary>
        VisualElement NearBox(Game g)
        {
            var box = GearUi.El(); var near = g.PkTargets();
            box.Add(SecHead("Quanh đây", near.Count > 0 ? $"{Fmt.Num(near.Count)} người đánh được" : null));
            if (near.Count == 0)
            {
                var e = GearUi.El(); Border(e, Theme.TX4, 0.6f); Radius(e, 2); e.style.paddingLeft = e.style.paddingRight = sheet ? 8 : 12; e.style.paddingTop = e.style.paddingBottom = sheet ? 6 : 10;
                e.Add(Lbl(g.PkMode == "luyen" ? "Đang Luyện công nên ai cũng là bạn, kể cả người không muốn." : "Không có ai đánh được. Chắc họ thấy bạn từ xa.", d.FText - 1, Theme.TX3));
                box.Add(e);
            }
            foreach (var a in near)
            {
                string mode = g.PcPkMode(a) ?? "luyen"; var def = g.PcDef(a);
                string sect = def != null ? Skills.SECTS[def.Sect]?.Name : null;
                // Người đang đánh mình (đánh trả được ở mọi chế độ) thì ghi thêm, giải thích vì sao đang Luyện công mà vẫn có tên ở đây
                string sub = (sect != null ? sect + " cấp " : "Cấp ") + Fmt.Num(System.Math.Floor(a.Lvl)) + ", " + Game.PkModeName(mode) + (g.PcHostile(a) ? ", đang đánh bạn" : "");
                var ic = new HudIcon("pk_" + mode); ic.style.width = ic.style.height = d.Mini; ic.style.flexShrink = 0; ic.Paint(Theme.Col(Col(mode)), Theme.Col("#fff3d6"));
                var id = a.Id;
                var btn = RowBtn(GearUi.BtnDanger("Đánh", () => { var why = g.PkAttack(id); if (why != null) App.Hud.Toast(why); else Host.Close(); }, d.FBtn));
                btn.style.backgroundColor = Theme.Col("#2a0f0c");
                box.Add(ListRow(ic, a.Name, Col(mode), sub, btn));
            }
            return box;
        }

        /// <summary>Cừu nhân ({n}): chấm xanh khi online, "{phái} cấp {n}. Đang ở {map}." hay "Offline.", nút Xóa thù; mới nhất lên đầu</summary>
        VisualElement FoesBox(Game g)
        {
            var box = GearUi.El(); box.style.marginTop = d.Pad * (sheet ? 0.8f : 1);
            var foes = new List<Game.GhLive>();
            for (int i = g.PkFoes.Count - 1; i >= 0; i--) { var b = g.GhById(g.PkFoes[i]); if (b != null) foes.Add(b); }
            box.Add(SecHead($"Cừu nhân ({Fmt.Num(foes.Count)})", "người đã giết bạn"));
            if (foes.Count == 0) { var e = Lbl("Chưa ai giết được bạn. Hoặc chưa ai muốn.", d.FText - 1, Theme.TX3); e.style.marginTop = 2; box.Add(e); }
            foreach (var b in foes)
            {
                string sect = Skills.SECTS[b.Def.Sect]?.Name ?? "";
                string map = b.S.Map != null && World.MAP.Has(b.S.Map) ? World.MAP[b.S.Map].Name : "";
                string sub = $"{sect} cấp {Fmt.Num(System.Math.Floor(b.S.Lvl))}. " + (b.On ? (map != "" ? $"Đang ở {map}." : "Đang online.") : "Offline.");
                float ds = sheet ? 8 : 10;
                var dot = GearUi.El(); dot.style.width = dot.style.height = ds; dot.style.flexShrink = 0; Radius(dot, ds / 2); dot.style.backgroundColor = Theme.Col(b.On ? ON : Theme.TX4);
                string id = b.Def.Id;
                var btn = RowBtn(GearUi.BtnSub("Xóa thù", () => { g.PkFoeRemove(id); Host.Refresh(); }, d.FBtn));
                box.Add(ListRow(dot, b.Def.Name, Theme.TX1, sub, btn));
            }
            return box;
        }

        /* =================== Chân bảng =================== */

        /// <summary>
        /// Chân bảng đứng yên. Đang hỏi Đồ sát: câu hỏi lại, nút Thôi và Bật Đồ sát (đỏ). Còn lại theo điểm PK: 0 điểm một câu; 1 tới 3 điểm
        /// (hay đang đứng trong thành) cách xóa điểm và nút Tới Bộ đầu; từ PK_RED điểm câu lính canh và nút Mua Tiêu Kiếp Tán (mở Ngự Các).
        /// Đang ngồi đại lao thì báo giờ còn lại, không nút
        /// </summary>
        VisualElement Foot(Game g)
        {
            var row = GearUi.El(); row.style.flexShrink = 0; row.style.minHeight = d.Foot; row.style.borderTopWidth = 1; row.style.borderTopColor = Theme.Col(LINE);
            row.style.paddingLeft = d.Pad; row.style.paddingRight = d.Pad + 6; row.style.paddingTop = row.style.paddingBottom = sheet ? 6 : 10;
            row.style.justifyContent = Justify.Center;
            double pts = System.Math.Floor(g.PkPts);
            string text; string tone = Theme.TX2; var btns = new List<Button>();
            if (askDosat)
            {
                text = "Bật Đồ sát? Mỗi mạng thêm 1 điểm PK, điểm không tự giảm."; tone = MARK;
                btns.Add(GearUi.BtnSub("Thôi", () => { askDosat = false; Host.Refresh(); }, d.FBtn));
                var on = GearUi.BtnDanger("Bật Đồ sát", () => { askDosat = false; g.SetPkMode("dosat"); Host.Refresh(); }, d.FBtn);
                on.style.backgroundColor = Theme.Col("#8a2219"); on.style.color = Theme.Col("#fff0e8"); GearUi.Bd(on, Theme.Col("#ff6a55"));
                btns.Add(on);
            }
            else if (g.PkJail > 0) text = $"Đang ngồi đại lao ở Biện Kinh: còn {Fmt.Num(System.Math.Ceiling(g.PkJail / 60))} phút, mãn hạn thì điểm PK về 0.";
            else if (pts < PK_FIRST) text = "Trong thành, phó bản, lôi đài không ai đánh được ai.";
            else if (pts < GiangHo.PK_RED || g.Town)
            {
                text = "Xóa điểm: đầu thú ở Bộ đầu Biện Kinh, hoặc uống Tiêu Kiếp Tán.";
                btns.Add(GearUi.BtnSub("Tới Bộ đầu", () => { Host.Close(); App.GoNpcAt(GiangHo.PK_JAIL_NPC); }, d.FBtn));
            }
            else
            {
                text = $"Từ {Fmt.Num(GiangHo.PK_RED)} điểm lính canh chặn cổng thành. Uống Tiêu Kiếp Tán, mỗi viên bớt 1 điểm.";
                btns.Add(GearUi.BtnSub("Mua Tiêu Kiếp Tán", () => { ShopPanel.Want = GiangHo.PK_PILL; Host.Open("shop-linh"); }, d.FBtn));
            }
            var st = Lbl(text, d.FText, tone); if (askDosat) UseBold(st);
            var bar = Row(); bar.style.flexShrink = 0;
            foreach (var b in btns) { b.style.height = sheet ? (tall ? 34 : 28) : 38; b.style.marginTop = b.style.marginBottom = 0; b.style.marginLeft = 10; bar.Add(b); }
            if (tall && btns.Count > 0)
            {
                // Màn dọc: câu trên, nút dưới (nút đầu sát lề trái)
                row.Add(st); bar.style.marginTop = 8; if (btns.Count > 0) btns[0].style.marginLeft = 4; row.Add(bar);
            }
            else
            {
                row.style.flexDirection = FlexDirection.Row; row.style.alignItems = Align.Center;
                st.style.flexGrow = 1; st.style.flexShrink = 1; st.style.flexBasis = 0; st.style.minWidth = 0; row.Add(st);
                row.Add(bar);
            }
            return row;
        }
    }
}
