using System.Collections.Generic;
using System.Runtime.InteropServices;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Cửa sổ chat lớn (chủ dự án 23/12/2026: khung chat nhỏ trên HUD khó dùng, chạm vào thì mở hẳn giao diện chat to như bản di động của VLTK2,
    /// vào đây mới chat). Bốn kênh Tổng hợp, Thế giới, Mật, Hệ thống (to-doi.md mục 3d, lọc như khung chat HUD), vùng tin nhắn chữ to nền tối,
    /// hàng nhập ở đáy: nút kênh (Chung, hay Mật với một người), ô nhập, biểu cảm JX2, Gửi. Chạm tin Mật là chuyển sang nhắn riêng người đó. Mở
    /// bằng chạm khung chat, ô gõ, Enter, icon chat trên HUD (Hud.OpenChat). Tin lấy từ nhật ký của Hud (Hud.ChatLines); có tin mới thì chỉ vẽ
    /// lại danh sách tin, không dựng lại ô nhập (giữ bàn phím điện thoại).
    /// Màn dọc (to-doi.md mục 3c): phủ kín màn, nền tối 98%, từ trên xuống tiêu đề và nút đóng, bốn tab ngang chia đều (tab Mật có số chưa đọc),
    /// vùng tin (lời hỏi mua ghim ở đầu, nút "Tin mới" khi đang đọc tin cũ), lệnh nhanh vuốt ngang, hàng nhập; mở bảng không tự bật bàn phím, bàn
    /// phím ảo mở thì hàng nhập đứng ngay trên bàn phím và lệnh nhanh ẩn. Máy tính và điện thoại xoay ngang giữ cách bày cũ; xoay máy lúc đang mở
    /// thì PanelHost dựng lại bảng theo cách mới, giữ tab và chữ đang gõ.
    /// </summary>
    public sealed class ChatPanel : GamePanel
    {
        public override string Id => "chat";
        public override string Title => "Trò chuyện";
        public override bool InMenu => false;
        public override float Width => 900;
        public override bool SheetFill => true;
        public override bool RenderOnRev => false;
        /// <summary>Màn dọc: bảng tự vẽ khung (tiêu đề, nút đóng) và phủ kín lớp HUD</summary>
        public override bool Bare => Tall;
        public override Vector2 SheetBox => Tall ? new Vector2(100000, 100000) : Vector2.zero;
        /// <summary>Người đang nhắn riêng (kênh Mật); null là kênh chung. Chữ gõ sẵn và mở sẵn bảng biểu cảm khi mở cửa sổ</summary>
        public static string To, Draft;
        public static bool WantEmo;
        static int tab;
        /// <summary>Tab đang chọn (Hud.TAB_ALL, TAB_WORLD, TAB_MAT, TAB_SYS); đặt trước khi mở để mở sẵn tab đó</summary>
        public static int Tab { get => tab; set => tab = Mathf.Clamp(value, 0, Hud.CHAT_TABS.Length - 1); }
        /// <summary>DevShot: giả lập bàn phím ảo cao chừng ấy điểm CSS (0 là không)</summary>
        public static float DevKb;
        const int SHOW = 140;
        const string BG = "#13262a", BG_TAB = "#1b3438", BG_ON = "#5fd3b3", LINE = "#3f7f74";
        /// <summary>Một điểm CSS bằng bao nhiêu đơn vị trong tờ (PanelHost.SHEET_PX)</summary>
        const float PX = 1 / PanelHost.SHEET_PX;
        ScrollView list; TextField field; Button chan, newBtn; VisualElement emo, offerBar, chips, inner; readonly List<Button> tabs = new List<Button>();
        readonly List<Label> tabBadges = new List<Label>();
        int shown = -1, badgeShown = -1; object offerShown; float kbShown = -1; bool tallBuilt;

        /// <summary>
        /// Lệnh nhanh dùng chung cho thanh chat HUD (màn ngang, máy tính) và bảng Trò Chuyện màn dọc (to-doi.md mục 3c): nhãn nút, câu lệnh.
        /// Câu lệnh bắt đầu bằng @ là mở bảng có id đó ("@party:2" là bảng Tổ Đội ở tab Lập nhanh); còn lại gửi như gõ chat (Game.Chat)
        /// </summary>
        public static readonly (string label, string cmd)[] CHIPS =
        {
            ("Lập đội", "@party:" + PartyPanel.T_QUICK), ("Theo tôi", "theo tôi"), ("Đi Tàng Kiếm", "pt đi tàng kiếm"), ("Sang ải", "tiếp"), ("Rời ải", "ra"), ("Giang hồ", "@online"),
            ("Bày sạp", "@mystall"), ("Giao dịch", "@trade"), ("PK", "@pk"), ("Hảo hữu", "@friends"), ("Xếp hạng", "@rank"), ("Lệnh", "giup"),
        };

        /// <summary>Chạy một lệnh nhanh; trả true khi lệnh mở bảng khác hay làm nhân vật di chuyển (bảng chat màn dọc đóng lại)</summary>
        public static bool RunChip(PanelHost host, Game g, string cmd)
        {
            if (cmd.StartsWith("@"))
            {
                string id = cmd.Substring(1); int k = id.IndexOf(':');
                if (k > 0 && id.Substring(0, k) == "party") { if (!OpenParty(host, int.Parse(id.Substring(k + 1)))) g?.Chat("pt"); return true; }
                host?.Open(id); return true;
            }
            g?.Chat(cmd);
            return cmd == "pt đi tàng kiếm" || cmd == "tiếp" || cmd == "ra";
        }

        /// <summary>Mở bảng Tổ Đội ở tab cho trước (PartyPanel.T_TEAM, T_INVITE, T_QUICK); không có bảng đó thì trả false</summary>
        public static bool OpenParty(PanelHost host, int tabIdx)
        {
            if (host == null || !host.Has("party")) return false;
            PartyPanel.Want = tabIdx; host.Open("party"); return true;
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern float LkKbInset();
        static float KbWeb() { try { return LkKbInset(); } catch (System.Exception) { return 0; } }
#else
        static float KbWeb() => 0;
#endif
        /// <summary>Phần bàn phím ảo che đáy lớp HUD (điểm CSS): bản web đọc visualViewport (bàn phím iOS không thu innerHeight), trừ lề an toàn dưới</summary>
        float KbInset() => Mathf.Max(0, (DevKb > 0 ? DevKb : KbWeb()) - (App?.Hud != null ? App.Hud.SafeBottomCss : 0));

        public override void OnOpen(Game g) { shown = -1; badgeShown = -1; kbShown = -1; }

        public override void Render(Game g)
        {
            // Dựng lại lúc xoay máy: giữ chữ đang gõ
            string keep = field?.value;
            tabs.Clear(); tabBadges.Clear(); newBtn = null; chips = null; inner = null;
            if (Tall) RenderTall(g); else RenderWide(g);
            PaintTabs(); Chan(); Lines();
            if (!string.IsNullOrEmpty(Draft)) field.value = Draft; else if (!string.IsNullOrEmpty(keep)) field.value = keep;
            Draft = null;
            // Màn dọc: mở bảng không tự bật bàn phím, chỉ bật khi chạm ô nhập (hay chạm tin Mật để trả lời)
            if (!Tall) Focus();
            kbShown = -1;
        }

        /// <summary>Máy tính, điện thoại xoay ngang: cột tab bên trái, vùng tin, lời hỏi mua, biểu cảm, hàng nhập như cũ</summary>
        void RenderWide(Game g)
        {
            tallBuilt = false;
            var root = new VisualElement(); root.style.flexGrow = 1; root.style.flexDirection = FlexDirection.Column;
            if (!Sheet) root.style.height = 520;
            var main = Row(); main.style.flexGrow = 1; main.style.flexShrink = 1; main.style.minHeight = 0; main.style.alignItems = Align.Stretch;
            // Cột tab bên trái
            var side = new VisualElement(); side.style.width = 124; side.style.flexShrink = 0; side.style.marginRight = 6;
            for (int i = 0; i < Hud.CHAT_TABS.Length; i++)
            {
                int k = i;
                var b = new Button(() => { tab = k; PaintTabs(); Lines(); }) { text = Hud.CHAT_TABS[i] };
                UseBold(b); Mid(b); b.style.fontSize = 15; b.style.height = 46; b.style.marginLeft = b.style.marginRight = 0; b.style.marginTop = 0; b.style.marginBottom = 4;
                b.style.borderLeftWidth = b.style.borderRightWidth = b.style.borderTopWidth = b.style.borderBottomWidth = 1;
                b.style.borderLeftColor = b.style.borderRightColor = b.style.borderTopColor = b.style.borderBottomColor = C(LINE);
                Radius(b, 4); tabs.Add(b); TabBadge(b, i, 4); side.Add(b);
            }
            main.Add(side);
            // Vùng tin nhắn
            list = new ScrollView(ScrollViewMode.Vertical); list.style.flexGrow = 1; list.style.flexShrink = 1; list.style.minHeight = 0;
            list.style.backgroundColor = C(BG); Radius(list, 4); list.style.paddingLeft = list.style.paddingRight = 10; list.style.paddingTop = list.style.paddingBottom = 6;
            // Theme rỗng: thiếu FixScroll thì phần nội dung bị ép bằng khung nhìn, nhiều tin là các dòng co lại vẽ đè lên nhau
            FixScroll(list);
            main.Add(list);
            root.Add(main);
            // Lời hỏi mua đang chờ (người chơi ảo nhắn hỏi mua đồ trong túi): Bán mở bảng Giao dịch, Không là từ chối; trả lời bằng chat cũng được
            offerBar = Row(); offerBar.style.marginTop = 6; offerBar.style.alignItems = Align.Center; offerBar.style.flexShrink = 0;
            offerBar.style.backgroundColor = C("#3a2448"); Radius(offerBar, 4); offerBar.style.paddingLeft = 10; offerBar.style.paddingRight = 4;
            offerBar.style.paddingTop = offerBar.style.paddingBottom = 4;
            root.Add(offerBar); OfferBar(g);
            root.Add(EmoGrid(34, 6));
            root.Add(InputBar(48, 124, 48, 110, 17, 14, false));
            Body.Add(root);
        }

        /// <summary>Màn dọc: phủ kín màn (to-doi.md mục 3c), số đo theo điểm CSS đổi sang đơn vị tờ</summary>
        void RenderTall(Game g)
        {
            tallBuilt = true;
            var root = new VisualElement(); root.style.flexGrow = 1; root.style.flexDirection = FlexDirection.Column;
            // Nền tối 98% như mẫu CSS; project Linear trộn màu tuyến tính nên quy đổi độ đục (như NpcSheet.Op), không thì cảnh phía sau lộ rõ
            root.style.backgroundColor = C("#0a1416", QualitySettings.activeColorSpace == ColorSpace.Linear ? 1 - Mathf.Pow(0.02f, 2.2f) : 0.98f);
            inner = root;
            // Tiêu đề và nút đóng (48)
            var head = Row(); head.style.height = 48 * PX; head.style.flexShrink = 0; head.style.alignItems = Align.Center;
            head.style.paddingLeft = 14 * PX; head.style.paddingRight = 6 * PX;
            var title = Lbl("Trò Chuyện", Mathf.RoundToInt(20 * PX), "#ffe6a8", true); title.style.flexGrow = 1; head.Add(title);
            var close = new Button(() => Host.Close()) { text = "×" }; Mid(close); UseDisp(close);
            close.style.width = close.style.height = 40 * PX; close.style.fontSize = 30 * PX; close.style.color = C("#e8e0cc");
            close.style.backgroundColor = Color.clear; close.style.borderLeftWidth = close.style.borderRightWidth = close.style.borderTopWidth = close.style.borderBottomWidth = 0; close.style.marginLeft = close.style.marginRight = 0;
            head.Add(close); root.Add(head);
            // Bốn tab ngang chia đều (44)
            var tr = Row(); tr.style.height = 44 * PX; tr.style.flexShrink = 0; tr.style.borderBottomWidth = 1; tr.style.borderBottomColor = C("#ffffff", 0.1f);
            for (int i = 0; i < Hud.CHAT_TABS.Length; i++)
            {
                int k = i;
                var b = new Button(() => { tab = k; PaintTabs(); Lines(); }) { text = Hud.CHAT_TABS[i] };
                UseBold(b); Mid(b); b.style.fontSize = 15 * PX; b.style.flexGrow = 1; b.style.flexBasis = 0; b.style.height = Length.Percent(100);
                b.style.marginLeft = b.style.marginRight = b.style.marginTop = b.style.marginBottom = 0;
                b.style.borderLeftWidth = b.style.borderRightWidth = b.style.borderTopWidth = 0; b.style.borderBottomWidth = 3 * PX; Radius(b, 0);
                tabs.Add(b); TabBadge(b, i, 6 * PX); tr.Add(b);
            }
            root.Add(tr);
            // Vùng tin: lời hỏi mua ghim ở đầu, tin mới ở đáy, nút Tin mới khi đang đọc tin cũ
            var area = new VisualElement(); area.style.flexGrow = 1; area.style.flexShrink = 1; area.style.minHeight = 0;
            offerBar = Row(); offerBar.style.alignItems = Align.Center; offerBar.style.flexShrink = 0;
            offerBar.style.backgroundColor = C("#3a2448"); offerBar.style.paddingLeft = 12 * PX; offerBar.style.paddingRight = 6 * PX;
            offerBar.style.paddingTop = offerBar.style.paddingBottom = 6 * PX;
            area.Add(offerBar);
            list = new ScrollView(ScrollViewMode.Vertical) { horizontalScrollerVisibility = ScrollerVisibility.Hidden };
            list.style.flexGrow = 1; list.style.flexShrink = 1; list.style.minHeight = 0;
            list.style.paddingLeft = list.style.paddingRight = 14 * PX; list.style.paddingTop = list.style.paddingBottom = 6 * PX;
            FixScroll(list); area.Add(list);
            newBtn = new Button(() => { list.scrollOffset = new Vector2(0, float.MaxValue); newBtn.style.display = DisplayStyle.None; }) { text = "Tin mới" };
            UseDisp(newBtn); Mid(newBtn); newBtn.style.position = Position.Absolute; newBtn.style.bottom = 8 * PX; newBtn.style.alignSelf = Align.Center;
            newBtn.style.left = Length.Percent(50); newBtn.style.translate = new Translate(Length.Percent(-50), 0);
            newBtn.style.height = 30 * PX; newBtn.style.fontSize = 14 * PX; newBtn.style.paddingLeft = newBtn.style.paddingRight = 16 * PX;
            newBtn.style.color = C("#0b1d1a"); newBtn.style.backgroundColor = C(BG_ON); Radius(newBtn, 15 * PX); newBtn.style.display = DisplayStyle.None;
            area.Add(newBtn);
            root.Add(area);
            OfferBar(g);
            root.Add(EmoGrid(40 * PX, 6 * PX));
            // Lệnh nhanh vuốt ngang (46)
            var cs = new ScrollView(ScrollViewMode.Horizontal) { horizontalScrollerVisibility = ScrollerVisibility.Hidden, verticalScrollerVisibility = ScrollerVisibility.Hidden };
            cs.style.height = 46 * PX; cs.style.flexShrink = 0; cs.contentContainer.style.flexDirection = FlexDirection.Row; cs.contentContainer.style.alignItems = Align.Center;
            cs.style.paddingLeft = 10 * PX;
            foreach (var (label, cmd) in CHIPS)
            {
                var c = cmd;
                var b = UiArt.Gold(label, () => { if (RunChip(Host, App.G, c)) { if (Host.Shown("chat")) Host.Close(); } }, 34 * PX, Mathf.RoundToInt(14 * PX));
                b.style.flexShrink = 0; b.style.marginRight = 6 * PX; cs.Add(b);
            }
            chips = cs; root.Add(cs);
            // Hàng nhập (58)
            var bar = InputBar(58 * PX, 76 * PX, 46 * PX, 76 * PX, 17 * PX, 15 * PX, true);
            bar.style.paddingLeft = bar.style.paddingRight = 10 * PX; bar.style.paddingTop = bar.style.paddingBottom = 8 * PX;
            root.Add(bar);
            Body.Add(root);
        }

        /// <summary>Số chưa đọc trên tab Mật (to-doi.md mục 3c), ẩn khi 0</summary>
        void TabBadge(Button b, int i, float off)
        {
            var l = Lbl("", 12, "#ffffff", true); l.style.position = Position.Absolute; l.style.top = off; l.style.right = off;
            l.style.backgroundColor = C("#e0201a"); Radius(l, 9); l.style.minWidth = 18; l.style.height = 18; l.style.fontSize = 12;
            l.style.unityTextAlign = TextAnchor.MiddleCenter; l.style.paddingLeft = l.style.paddingRight = 4; l.style.display = DisplayStyle.None;
            if (i == Hud.TAB_MAT) { b.Add(l); tabBadges.Add(l); }
        }

        /// <summary>Bảng biểu cảm (ẩn sẵn) cỡ ô s</summary>
        VisualElement EmoGrid(float s, float top)
        {
            emo = new VisualElement(); emo.style.flexDirection = FlexDirection.Row; emo.style.flexWrap = Wrap.Wrap; emo.style.marginTop = top; emo.style.flexShrink = 0;
            emo.style.backgroundColor = C(BG); Radius(emo, 4); emo.style.paddingLeft = emo.style.paddingTop = emo.style.paddingBottom = 4;
            emo.style.display = WantEmo ? DisplayStyle.Flex : DisplayStyle.None; WantEmo = false;
            var sp = Hud.EmoSprites(); var all = Jx2Emo.ALL;
            for (int i = 0; i < all.Length; i++)
            {
                string code = all[i].Code;
                var e = new VisualElement { pickingMode = PickingMode.Position, tooltip = $"{all[i].Name} {code}" };
                e.style.width = e.style.height = s; e.style.marginRight = e.style.marginBottom = 2;
                if (i < sp.Length && sp[i] != null) { e.style.backgroundImage = new StyleBackground(sp[i]); e.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit; }
                else e.Add(Lbl(code, 11, "#ffffff"));
                e.AddManipulator(new Clickable(() => { var v = field.value ?? ""; field.value = (v.Length > 0 && !v.EndsWith(" ") ? v + " " : v) + code + " "; emo.style.display = DisplayStyle.None; Focus(); }));
                emo.Add(e);
            }
            return emo;
        }

        /// <summary>Hàng nhập: nút kênh, ô nhập, biểu cảm, Gửi (cỡ theo cách bày); gold là nút Gửi vàng của màn dọc</summary>
        VisualElement InputBar(float h, float chanW, float emoW, float sendW, float fs, float chanFs, bool gold)
        {
            var bar = Row(); bar.style.marginTop = gold ? 0 : 6; bar.style.alignItems = Align.Stretch; bar.style.height = h; bar.style.flexShrink = 0;
            chan = new Button(() => { To = null; Chan(); Focus(); }) { text = "" };
            UseBold(chan); Mid(chan); chan.style.width = chanW; chan.style.fontSize = chanFs; chan.style.marginLeft = 0; chan.style.marginRight = 6; chan.style.backgroundColor = C("#24406a");
            chan.style.whiteSpace = WhiteSpace.NoWrap; chan.style.overflow = Overflow.Hidden; chan.style.textOverflow = TextOverflow.Ellipsis; Radius(chan, 4);
            bar.Add(chan);
            field = new TextField { maxLength = 120 }; field.style.flexGrow = 1; field.style.flexShrink = 1; field.style.minWidth = 0; field.style.marginLeft = field.style.marginRight = 0;
            field.style.marginTop = field.style.marginBottom = 0; field.style.fontSize = fs;
            field.textEdition.placeholder = "Nhập nội dung"; field.textEdition.hidePlaceholderOnFocus = true;
            var input = field.Q(className: TextField.inputUssClassName);
            if (input != null)
            {
                input.style.backgroundColor = C(BG); input.style.color = C("#fff3d6"); input.style.paddingLeft = 10;
                input.style.borderLeftWidth = input.style.borderRightWidth = input.style.borderTopWidth = input.style.borderBottomWidth = 1;
                input.style.borderLeftColor = input.style.borderRightColor = input.style.borderTopColor = input.style.borderBottomColor = C(LINE);
            }
            field.RegisterCallback<KeyDownEvent>(e =>
            {
                if (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter) { Send(); e.StopPropagation(); }
                else if (e.keyCode == KeyCode.Escape) { Host.Close(); e.StopPropagation(); }
            }, TrickleDown.TrickleDown);
            bar.Add(field);
            var sp = Hud.EmoSprites();
            var emoBtn = new Button(() => { emo.style.display = emo.style.display == DisplayStyle.None ? DisplayStyle.Flex : DisplayStyle.None; }) { text = "", tooltip = "Biểu cảm" };
            emoBtn.style.width = emoW; emoBtn.style.marginLeft = 6; emoBtn.style.marginRight = 0; emoBtn.style.backgroundColor = C(BG_TAB); Radius(emoBtn, 4);
            if (sp.Length > 0 && sp[0] != null) { var face = new VisualElement { pickingMode = PickingMode.Ignore }; face.style.backgroundImage = new StyleBackground(sp[0]); face.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit; face.style.flexGrow = 1; emoBtn.Add(face); }
            else emoBtn.text = ":)";
            bar.Add(emoBtn);
            Button send;
            if (gold) { send = UiArt.Gold("Gửi", Send, h - 16 * PX, Mathf.RoundToInt(fs)); send.style.alignSelf = Align.Center; send.style.minWidth = sendW; }
            else
            {
                send = new Button(Send) { text = "Gửi" };
                UseBold(send); Mid(send); send.style.fontSize = fs; send.style.color = C("#e8fff4"); send.style.backgroundColor = C("#2f8f7a"); Radius(send, 4);
            }
            send.style.width = sendW; send.style.marginLeft = 6; send.style.marginRight = 0;
            bar.Add(send);
            return bar;
        }

        public override void Frame(Game g)
        {
            if (App.Hud != null && App.Hud.LogVer != shown) Lines(AtEnd());
            if (g != null && g.Offer != offerShown) OfferBar(g);
            int n = App.Hud?.MatUnread ?? 0;
            if (n != badgeShown) { badgeShown = n; foreach (var l in tabBadges) { l.text = n > 9 ? "9+" : n.ToString(); l.style.display = n > 0 ? DisplayStyle.Flex : DisplayStyle.None; } }
            if (!tallBuilt || inner == null) return;
            // Bàn phím ảo mở: hàng nhập đứng ngay trên bàn phím, vùng tin co lại, lệnh nhanh ẩn
            float kb = KbInset();
            if (Mathf.Abs(kb - kbShown) > 0.5f)
            {
                kbShown = kb; inner.style.paddingBottom = kb * PX;
                if (chips != null) chips.style.display = kb > 0 ? DisplayStyle.None : DisplayStyle.Flex;
                if (AtEnd()) list.schedule.Execute(() => list.scrollOffset = new Vector2(0, float.MaxValue)).StartingIn(30);
            }
            if (newBtn != null && newBtn.style.display == DisplayStyle.Flex && AtEnd()) newBtn.style.display = DisplayStyle.None;
        }

        /// <summary>Dải lời hỏi mua: ai muốn mua món gì, giá bao nhiêu; Bán (mở bảng Giao dịch), Không. Chạm chữ là nhắn riêng người đó</summary>
        void OfferBar(Game g)
        {
            if (offerBar == null) return;
            offerShown = g?.Offer; offerBar.Clear();
            var it = g?.OfferItem();
            if (g?.Offer == null || it == null) { offerBar.style.display = DisplayStyle.None; return; }
            offerBar.style.display = DisplayStyle.Flex;
            string who = g.OfferBotName(); float k = tallBuilt ? PX : 1;
            var l = new Label($"<b>{who}</b> muốn mua <b>{Items.ItemName(it)}</b> giá <b>{Fmt.Money(g.Offer.Price)}</b>.") { enableRichText = true };
            l.style.flexGrow = 1; l.style.flexShrink = 1; l.style.fontSize = tallBuilt ? 14.5f * PX : 15; l.style.color = C("#ffe6ff"); l.style.whiteSpace = WhiteSpace.Normal; l.style.textShadow = Hud.GLOW;
            l.RegisterCallback<PointerUpEvent>(_ => { To = who; Chan(); Focus(); });
            offerBar.Add(l);
            Button B(string t, string bg, System.Action fn)
            {
                var b = new Button(fn) { text = t }; UseBold(b); Mid(b); b.style.fontSize = 15 * (tallBuilt ? PX * 0.95f : 1); b.style.height = 38 * (tallBuilt ? PX * 0.85f : 1); b.style.marginLeft = 4; b.style.marginRight = 0;
                b.style.paddingLeft = b.style.paddingRight = 12; b.style.flexShrink = 0; b.style.color = C("#fff3d6"); b.style.backgroundColor = C(bg); Radius(b, 4);
                return b;
            }
            // Bán: mở bảng Giao dịch có sẵn món để chốt hay mặc cả; Không: từ chối (chủ dự án 23/12/2026)
            offerBar.Add(B("Bán", "#2f8f7a", () => Host.Open("trade")));
            offerBar.Add(B("Không", "#7a3a2a", () => { g.TradeDecline(); OfferBar(g); }));
        }

        void PaintTabs()
        {
            for (int i = 0; i < tabs.Count; i++)
            {
                bool on = i == tab; var b = tabs[i];
                if (tallBuilt)
                {
                    // Màn dọc: tab đang chọn nền sáng nhẹ, chữ vàng, gạch chân vàng
                    b.style.backgroundColor = on ? C("#ffffff", 0.06f) : Color.clear; b.style.color = C(on ? "#ffd75a" : "#c8c2b4");
                    b.style.borderBottomColor = on ? C("#ffd75a") : Color.clear;
                }
                else { b.style.backgroundColor = C(on ? BG_ON : BG_TAB, on ? 0.9f : 1); b.style.color = C(on ? "#0b1d1a" : "#e6f2ee"); }
            }
        }

        /// <summary>Nút kênh: Chung, hay Mật với người đang nhắn (chạm để về kênh chung)</summary>
        void Chan()
        {
            if (chan == null) return;
            chan.text = To == null ? "Chung" : "Mật: " + To;
            chan.tooltip = To == null ? "Đang nói ở kênh chung" : "Đang nhắn riêng " + To + ". Chạm để về kênh chung";
            chan.style.backgroundColor = C(To == null ? "#24406a" : "#6a2468");
        }

        /// <summary>Đang xem tới cuối danh sách tin (hay danh sách chưa dựng xong): tin mới tới thì cuộn theo</summary>
        bool AtEnd()
        {
            if (list == null) return true;
            float max = list.contentContainer.layout.height - list.contentViewport.layout.height;
            return float.IsNaN(max) || max <= 0 || list.scrollOffset.y >= max - 8;
        }

        /// <summary>
        /// Vẽ lại danh sách tin của tab đang chọn; follow thì cuộn xuống tin mới nhất (mở bảng, đổi tab, đang ở cuối), không thì giữ chỗ người
        /// chơi đang cuộn lên đọc (màn dọc hiện nút Tin mới). Đang xem tab Mật thì xóa số chưa đọc
        /// </summary>
        void Lines(bool follow = true)
        {
            var hud = App.Hud; if (hud == null || list == null) return;
            float keepY = list.scrollOffset.y; bool fresh = hud.LogVer != shown && shown >= 0;
            shown = hud.LogVer; list.Clear();
            if (tab == Hud.TAB_MAT) hud.MatSeen();
            var lines = hud.ChatLines(tab, SHOW, tallBuilt);
            float fs = tallBuilt ? 14.5f * PX : 17;
            if (lines.Count == 0) list.Add(Lbl("Chưa có tin nào.", Mathf.RoundToInt(tallBuilt ? 14 * PX : 15), "#8fa8a2"));
            foreach (var (text, col, who) in lines)
            {
                var l = new Label(text) { enableRichText = true };
                l.style.fontSize = fs; l.style.color = col; l.style.whiteSpace = WhiteSpace.Normal; l.style.marginBottom = tallBuilt ? 6 * PX : 3; l.style.flexShrink = 0;
                l.style.unityTextOutlineColor = Color.black; l.style.unityTextOutlineWidth = 0.15f; l.style.textShadow = Hud.GLOW;
                UseBold(l);
                if (who != null)
                {
                    // Chạm tin Mật là nhắn riêng lại người đó
                    l.pickingMode = PickingMode.Position; l.tooltip = "Chạm để nhắn riêng " + who;
                    string w = who; l.RegisterCallback<PointerUpEvent>(_ => { To = w; Chan(); Focus(); });
                }
                else l.pickingMode = PickingMode.Ignore;
                list.Add(l);
            }
            if (newBtn != null && fresh && !follow) newBtn.style.display = DisplayStyle.Flex;
            list.schedule.Execute(() => list.scrollOffset = new Vector2(0, follow ? float.MaxValue : keepY)).StartingIn(30);
        }

        /// <summary>Chữ nút nằm giữa (nút mặc định của giao diện căn trên trái)</summary>
        static void Mid(Button b) { b.style.unityTextAlign = TextAnchor.MiddleCenter; b.style.paddingTop = b.style.paddingBottom = 0; }

        void Focus() { var f = field; if (f == null) return; f.schedule.Execute(() => { f.Focus(); int n = (f.value ?? "").Length; f.SelectRange(n, n); }).StartingIn(10); }

        /// <summary>Gửi: kênh Mật thì thêm "@tên " (Game.Chat hiểu là nhắn riêng); câu tự gõ "@tên …" thì giữ nguyên. Gửi xong không đóng bảng</summary>
        void Send()
        {
            var t = (field.value ?? "").Trim(); if (t.Length == 0) { Focus(); return; }
            var g = App.G; if (g == null) return;
            g.Chat(To != null && !t.StartsWith("@") ? "@" + To + " " + t : t);
            field.value = ""; emo.style.display = DisplayStyle.None; Focus();
        }
    }
}
