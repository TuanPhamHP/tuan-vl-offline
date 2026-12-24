using System.Collections.Generic;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Cửa sổ chat lớn (chủ dự án 23/12/2026: khung chat nhỏ trên HUD khó dùng, chạm vào thì mở hẳn giao diện chat to như bản di động của VLTK2,
    /// vào đây mới chat). Cột tab bên trái (Tổng hợp, Thế giới, Rao bán, Mật, Chiến đấu, Hệ thống, lọc như khung chat HUD), vùng tin nhắn chữ
    /// to nền tối ở giữa, hàng nhập ở đáy: nút kênh (Chung, hay Mật với một người), ô nhập, biểu cảm JX2, Gửi. Chạm tin Mật là chuyển sang nhắn
    /// riêng người đó. Mở bằng chạm khung chat, ô gõ, Enter trên HUD (Hud.OpenChat). Tin lấy từ nhật ký của Hud (Hud.ChatLines); có tin mới
    /// thì chỉ vẽ lại danh sách tin, không dựng lại ô nhập (giữ bàn phím điện thoại).
    /// </summary>
    public sealed class ChatPanel : GamePanel
    {
        public override string Id => "chat";
        public override string Title => "Trò chuyện";
        public override bool InMenu => false;
        public override float Width => 900;
        public override bool SheetFill => true;
        public override bool RenderOnRev => false;
        /// <summary>Người đang nhắn riêng (kênh Mật); null là kênh chung. Chữ gõ sẵn và mở sẵn bảng biểu cảm khi mở cửa sổ</summary>
        public static string To, Draft;
        public static bool WantEmo;
        static int tab;
        const int SHOW = 140;
        const string BG = "#13262a", BG_TAB = "#1b3438", BG_ON = "#5fd3b3", LINE = "#3f7f74";
        ScrollView list; TextField field; Button chan; VisualElement emo, offerBar; readonly List<Button> tabs = new List<Button>();
        int shown = -1; object offerShown;

        public override void OnOpen(Game g) { shown = -1; }

        public override void Render(Game g)
        {
            tabs.Clear();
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
                Radius(b, 4); tabs.Add(b); side.Add(b);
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
            // Bảng biểu cảm (ẩn sẵn)
            emo = new VisualElement(); emo.style.flexDirection = FlexDirection.Row; emo.style.flexWrap = Wrap.Wrap; emo.style.marginTop = 6;
            emo.style.backgroundColor = C(BG); Radius(emo, 4); emo.style.paddingLeft = emo.style.paddingTop = emo.style.paddingBottom = 4;
            emo.style.display = WantEmo ? DisplayStyle.Flex : DisplayStyle.None; WantEmo = false;
            var sp = Hud.EmoSprites(); var all = Jx2Emo.ALL;
            for (int i = 0; i < all.Length; i++)
            {
                string code = all[i].Code;
                var e = new VisualElement { pickingMode = PickingMode.Position, tooltip = $"{all[i].Name} {code}" };
                e.style.width = e.style.height = 34; e.style.marginRight = e.style.marginBottom = 2;
                if (i < sp.Length && sp[i] != null) { e.style.backgroundImage = new StyleBackground(sp[i]); e.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit; }
                else e.Add(Lbl(code, 11, "#ffffff"));
                e.AddManipulator(new Clickable(() => { var v = field.value ?? ""; field.value = (v.Length > 0 && !v.EndsWith(" ") ? v + " " : v) + code + " "; emo.style.display = DisplayStyle.None; Focus(); }));
                emo.Add(e);
            }
            root.Add(emo);
            // Hàng nhập: kênh, ô nhập, biểu cảm, Gửi
            var bar = Row(); bar.style.marginTop = 6; bar.style.alignItems = Align.Stretch; bar.style.height = 48; bar.style.flexShrink = 0;
            chan = new Button(() => { To = null; Chan(); Focus(); }) { text = "" };
            UseBold(chan); Mid(chan); chan.style.width = 124; chan.style.fontSize = 14; chan.style.marginLeft = 0; chan.style.marginRight = 6; chan.style.backgroundColor = C("#24406a");
            chan.style.whiteSpace = WhiteSpace.NoWrap; chan.style.overflow = Overflow.Hidden; chan.style.textOverflow = TextOverflow.Ellipsis; Radius(chan, 4);
            bar.Add(chan);
            field = new TextField { maxLength = 120 }; field.style.flexGrow = 1; field.style.flexShrink = 1; field.style.minWidth = 0; field.style.marginLeft = field.style.marginRight = 0;
            field.style.marginTop = field.style.marginBottom = 0; field.style.fontSize = 17;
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
            var emoBtn = new Button(() => { emo.style.display = emo.style.display == DisplayStyle.None ? DisplayStyle.Flex : DisplayStyle.None; }) { text = "", tooltip = "Biểu cảm" };
            emoBtn.style.width = 48; emoBtn.style.marginLeft = 6; emoBtn.style.marginRight = 0; emoBtn.style.backgroundColor = C(BG_TAB); Radius(emoBtn, 4);
            if (sp.Length > 0 && sp[0] != null) { var face = new VisualElement { pickingMode = PickingMode.Ignore }; face.style.backgroundImage = new StyleBackground(sp[0]); face.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit; face.style.flexGrow = 1; emoBtn.Add(face); }
            else emoBtn.text = ":)";
            bar.Add(emoBtn);
            var send = new Button(Send) { text = "Gửi" };
            UseBold(send); Mid(send); send.style.width = 110; send.style.fontSize = 17; send.style.marginLeft = 6; send.style.marginRight = 0; send.style.color = C("#e8fff4"); send.style.backgroundColor = C("#2f8f7a"); Radius(send, 4);
            bar.Add(send);
            root.Add(bar);
            Body.Add(root);
            PaintTabs(); Chan(); Lines();
            if (!string.IsNullOrEmpty(Draft)) field.value = Draft;
            Draft = null;
            Focus();
        }

        public override void Frame(Game g)
        {
            if (App.Hud != null && App.Hud.LogVer != shown) Lines(AtEnd());
            if (g != null && g.Offer != offerShown) OfferBar(g);
        }

        /// <summary>Dải lời hỏi mua: ai muốn mua món gì, giá bao nhiêu; Bán (mở bảng Giao dịch), Không. Chạm chữ là nhắn riêng người đó</summary>
        void OfferBar(Game g)
        {
            if (offerBar == null) return;
            offerShown = g?.Offer; offerBar.Clear();
            var it = g?.OfferItem();
            if (g?.Offer == null || it == null) { offerBar.style.display = DisplayStyle.None; return; }
            offerBar.style.display = DisplayStyle.Flex;
            string who = g.OfferBotName();
            var l = new Label($"<b>{who}</b> muốn mua <b>{Items.ItemName(it)}</b> giá <b>{Fmt.Money(g.Offer.Price)}</b>.") { enableRichText = true };
            l.style.flexGrow = 1; l.style.flexShrink = 1; l.style.fontSize = 15; l.style.color = C("#ffe6ff"); l.style.whiteSpace = WhiteSpace.Normal; l.style.textShadow = Hud.GLOW;
            l.RegisterCallback<PointerUpEvent>(_ => { To = who; Chan(); Focus(); });
            offerBar.Add(l);
            Button B(string t, string bg, System.Action fn)
            {
                var b = new Button(fn) { text = t }; UseBold(b); Mid(b); b.style.fontSize = 15; b.style.height = 38; b.style.marginLeft = 4; b.style.marginRight = 0;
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
                b.style.backgroundColor = C(on ? BG_ON : BG_TAB, on ? 0.9f : 1); b.style.color = C(on ? "#0b1d1a" : "#e6f2ee");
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
            float max = list.contentContainer.layout.height - list.contentViewport.layout.height;
            return float.IsNaN(max) || max <= 0 || list.scrollOffset.y >= max - 8;
        }

        /// <summary>
        /// Vẽ lại danh sách tin của tab đang chọn; follow thì cuộn xuống tin mới nhất (mở bảng, đổi tab, đang ở cuối), không thì giữ chỗ người
        /// chơi đang cuộn lên đọc
        /// </summary>
        void Lines(bool follow = true)
        {
            var hud = App.Hud; if (hud == null || list == null) return;
            float keepY = list.scrollOffset.y;
            shown = hud.LogVer; list.Clear();
            var lines = hud.ChatLines(tab, SHOW);
            if (lines.Count == 0) list.Add(Lbl("Chưa có tin nào.", 15, "#8fa8a2"));
            foreach (var (text, col, who) in lines)
            {
                var l = new Label(text) { enableRichText = true };
                l.style.fontSize = 17; l.style.color = col; l.style.whiteSpace = WhiteSpace.Normal; l.style.marginBottom = 3; l.style.flexShrink = 0;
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
            list.schedule.Execute(() => list.scrollOffset = new Vector2(0, follow ? float.MaxValue : keepY)).StartingIn(30);
        }

        /// <summary>Chữ nút nằm giữa (nút mặc định của giao diện căn trên trái)</summary>
        static void Mid(Button b) { b.style.unityTextAlign = TextAnchor.MiddleCenter; b.style.paddingTop = b.style.paddingBottom = 0; }

        void Focus() { var f = field; if (f == null) return; f.schedule.Execute(() => { f.Focus(); int n = (f.value ?? "").Length; f.SelectRange(n, n); }).StartingIn(10); }

        /// <summary>Gửi: kênh Mật thì thêm "@tên " (Game.Chat hiểu là nhắn riêng); câu tự gõ "@tên …" thì giữ nguyên</summary>
        void Send()
        {
            var t = (field.value ?? "").Trim(); if (t.Length == 0) { Focus(); return; }
            var g = App.G; if (g == null) return;
            g.Chat(To != null && !t.StartsWith("@") ? "@" + To + " " + t : t);
            field.value = ""; emo.style.display = DisplayStyle.None; Focus();
        }
    }
}
