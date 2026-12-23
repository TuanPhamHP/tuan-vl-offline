using System;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using LacKiem.Runtime.UI;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Thanh nhập chat ở đáy khung chat, dựng theo thanh nhập của JX2 (update_c/0c294e41; tranh chat_input cắt từ l聊天输入框.spr, chủ dự án
    /// 23/12/2026: "HUD chat UX quá kém, học layout bên source offline"). Ô vuông bên trái và bong bóng mở hàng lệnh nhanh, ô gõ luôn hiện
    /// (Enter lúc không gõ ô nào thì đặt con trỏ vào, Enter gửi, Esc thôi), mặt cười mở bảng biểu cảm (ui/fb65a16c: 11 × 2 ô 20 × 20, lật
    /// trang), phím Enter vẽ trên thanh là nút gửi. Game.Chat hiểu lệnh tổ đội, "@tên" là nhắn riêng người chơi ảo, mã biểu cảm thành hình
    /// (Emo). Đang gõ thì phím tắt game tạm tắt (Hud.Typing). Người chơi ảo vừa hỏi mua thì báo (lastOffer).
    /// </summary>
    public sealed partial class Hud
    {
        VisualElement chatBar, chatChips, emoBox, emoGrid; TextField chatField; bool chatWant; int emoPage;
        /// <summary>Khung hình vừa gửi bằng Enter: cùng khung đó ChatFrame không đặt con trỏ lại vào ô gõ</summary>
        int chatSentFrame = -1;
        readonly VisualElement[] chatHits = new VisualElement[4];
        /// <summary>Lệnh hay dùng, bấm là gửi ngay (điện thoại gõ chữ khó): nhãn nút, câu lệnh; câu lệnh bắt đầu bằng @ là mở bảng có id đó</summary>
        static readonly (string label, string cmd)[] CHIPS = { ("Lập đội", "pt"), ("Đi Tàng Kiếm", "pt đi tàng kiếm"), ("Sang ải", "tiếp"), ("Rời ải", "ra"), ("Theo tôi", "theo tôi"), ("Giang hồ", "@online"), ("Bày sạp", "@mystall"), ("Giao dịch", "@trade"), ("PK", "@pk"), ("Hảo hữu", "@friends"), ("Xếp hạng", "@rank"), ("Lệnh", "giup") };
        /// <summary>Tranh ô gõ (điểm ảnh tranh): rộng, cao; viền trái (ô vuông chọn kênh) và viền phải (mặt cười, bong bóng, phím Enter) giữ nguyên khi giãn ngang</summary>
        const int BAR_W = 367, BAR_H = 24, BAR_L = 26, BAR_R = 62;
        /// <summary>Bảng biểu cảm theo ini JX2: 11 cột × 2 hàng ô 20, lề trái 9, lề trên 7, cách 4; tranh khung 284 × 58, cột lật trang ở x 275</summary>
        const int EMO_COLS = 11, EMO_ROWS = 2, EMO_CELL = 20, EMO_GAP = 4, EMO_X = 9, EMO_Y = 7, EMO_FW = 284, EMO_FH = 58;
        float chatS = 1.45f;
        static Sprite[] emoSprites;

        void ChatBuild()
        {
            if (chatBar != null || logWrap == null) return;
            // Hàng lệnh nhanh, ẩn sẵn: mở bằng ô vuông kênh hoặc bong bóng trên thanh nhập
            chatChips = new VisualElement(); chatChips.style.flexDirection = FlexDirection.Row; chatChips.style.flexWrap = Wrap.Wrap; chatChips.style.marginTop = 3;
            chatChips.style.display = DisplayStyle.None;
            foreach (var (label, cmd) in CHIPS)
            {
                var c = cmd;
                chatChips.Add(UiArt.Gold(label, () => { if (c.StartsWith("@")) Panels?.Open(c.Substring(1)); else app.G?.Chat(c); ChatPopups(false, false); }, 26, 12));
            }
            // Bảng biểu cảm, ẩn sẵn: mở bằng mặt cười
            emoBox = new VisualElement { pickingMode = PickingMode.Position }; emoBox.style.marginTop = 3; emoBox.style.display = DisplayStyle.None;
            var frame = Jx2Win.Tex("emo_frame");
            if (frame != null) { emoBox.style.backgroundImage = new StyleBackground(frame); emoBox.style.unityBackgroundScaleMode = ScaleMode.StretchToFill; }
            else { emoBox.style.backgroundColor = T(Theme.BG0, 0.9f); Round(emoBox, 4); }
            emoGrid = new VisualElement { pickingMode = PickingMode.Ignore }; emoGrid.style.position = Position.Absolute; emoGrid.style.left = 0; emoGrid.style.top = 0;
            emoGrid.style.right = 0; emoGrid.style.bottom = 0; emoBox.Add(emoGrid);
            emoBox.RegisterCallback<WheelEvent>(e => { EmoPage(e.delta.y < 0 ? -1 : 1); e.StopPropagation(); });

            // Thanh nhập: tranh ô gõ giãn ngang theo khung (cắt chín ô, hai đầu giữ nguyên), vùng bấm trùng các hình vẽ sẵn trên tranh
            chatBar = new VisualElement { pickingMode = PickingMode.Position }; chatBar.style.flexDirection = FlexDirection.Row; chatBar.style.alignItems = Align.Center;
            chatBar.style.marginTop = 3;
            var bar = Jx2Win.Tex("chat_input");
            if (bar != null)
            {
                chatBar.style.backgroundImage = new StyleBackground(bar); chatBar.style.unityBackgroundScaleMode = ScaleMode.StretchToFill;
                chatBar.style.unitySliceLeft = BAR_L; chatBar.style.unitySliceRight = BAR_R; chatBar.style.unitySliceTop = 0; chatBar.style.unitySliceBottom = 0;
            }
            else { chatBar.style.backgroundColor = T(Theme.BG0, 0.8f); Round(chatBar, 4); }
            chatHits[0] = Hit("Lệnh nhanh", () => ChatPopups(chatChips.style.display == DisplayStyle.None, false));
            chatField = new TextField { maxLength = 120 };
            chatField.textEdition.placeholder = "Chạm để chat (Enter)"; chatField.textEdition.hidePlaceholderOnFocus = true;
            chatField.style.flexGrow = 1; chatField.style.flexShrink = 1; chatField.style.minWidth = 0;
            chatField.style.marginLeft = chatField.style.marginRight = chatField.style.marginTop = chatField.style.marginBottom = 0;
            var input = chatField.Q(className: TextField.inputUssClassName);
            if (input != null)
            {
                input.style.backgroundColor = Color.clear; input.style.color = C("#fff3d6");
                input.style.borderLeftWidth = input.style.borderRightWidth = input.style.borderTopWidth = input.style.borderBottomWidth = 0;
                input.style.paddingLeft = 4; input.style.paddingTop = input.style.paddingBottom = 0;
            }
            chatField.RegisterCallback<KeyDownEvent>(e =>
            {
                if (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter) { ChatSend(); e.StopPropagation(); }
                else if (e.keyCode == KeyCode.Escape) { chatField.value = ""; ChatPopups(false, false); chatField.Blur(); e.StopPropagation(); }
            }, TrickleDown.TrickleDown);
            chatHits[1] = Hit("Biểu cảm", () => OpenChat(null, null, true));
            chatHits[2] = Hit("Lệnh nhanh", () => ChatPopups(chatChips.style.display == DisplayStyle.None, false));
            chatHits[3] = Hit("Mở khung chat (Enter)", () => OpenChat());
            // Ô gõ trên HUD chỉ để mở cửa sổ chat lớn, gõ chữ ở trong cửa sổ đó
            chatField.focusable = false; chatField.isReadOnly = true;
            chatField.RegisterCallback<PointerDownEvent>(e => { OpenChat(); e.StopPropagation(); }, TrickleDown.TrickleDown);
            chatBar.Add(chatHits[0]); chatBar.Add(chatField); chatBar.Add(chatHits[1]); chatBar.Add(chatHits[2]); chatBar.Add(chatHits[3]);
            logWrap.Add(chatChips); logWrap.Add(emoBox); logWrap.Add(chatBar);
            ChatLayout(chatS);
        }

        /// <summary>Vùng bấm trong suốt đặt lên hình vẽ sẵn của thanh nhập; rê chuột thì sáng nhẹ</summary>
        static VisualElement Hit(string tip, Action fn)
        {
            var h = new VisualElement { pickingMode = PickingMode.Position, tooltip = tip }; h.style.flexShrink = 0; h.style.alignSelf = Align.Stretch;
            h.RegisterCallback<PointerEnterEvent>(_ => h.style.backgroundColor = new Color(1, 1, 1, 0.12f));
            h.RegisterCallback<PointerLeaveEvent>(_ => h.style.backgroundColor = Color.clear);
            h.AddManipulator(new Clickable(fn));
            return h;
        }

        /// <summary>Cỡ thanh nhập, vùng bấm, bảng biểu cảm theo hệ số cs của khung chat (Layout gọi khi đổi cỡ màn)</summary>
        void ChatLayout(float s)
        {
            chatS = s; if (chatBar == null) return;
            chatBar.style.height = BAR_H * s; chatBar.style.unitySliceScale = s;
            // Ô vuông kênh 0–26; mặt cười, bong bóng, phím Enter chia đều phần viền phải 62
            chatHits[0].style.width = BAR_L * s; chatHits[1].style.width = 20 * s; chatHits[2].style.width = 21 * s; chatHits[3].style.width = 21 * s;
            chatField.style.fontSize = Fs(14);
            emoBox.style.width = EMO_FW * s; emoBox.style.height = EMO_FH * s;
            if (emoBox.style.display == DisplayStyle.Flex) EmoRender();
        }

        /// <summary>
        /// Mở cửa sổ chat lớn để gõ (ChatPanel; chủ dự án 23/12/2026: chạm khung chat là mở hẳn giao diện chat to, vào đó mới chat). "@tên " ở đầu
        /// t thì chuyển sang kênh Mật với người đó (bảng Hảo hữu, Sạp bấm Nhắn tin; chạm tin Mật để trả lời)
        /// </summary>
        public void ChatDraft(string t)
        {
            string to = null;
            if (t != null && t.StartsWith("@")) { to = t.Substring(1).Trim(); t = ""; }
            OpenChat(to, t);
        }

        /// <summary>Mở cửa sổ chat lớn; to khác null là nhắn riêng người đó, draft là chữ gõ sẵn, emo mở sẵn bảng biểu cảm</summary>
        public void OpenChat(string to = null, string draft = null, bool emo = false)
        {
            ChatPopups(false, false);
            if (to != null) LacKiem.Runtime.UI.ChatPanel.To = to;
            LacKiem.Runtime.UI.ChatPanel.Draft = draft; LacKiem.Runtime.UI.ChatPanel.WantEmo = emo;
            if (Panels != null && Panels.Shown("chat")) Panels.Refresh(); else Panels?.Open("chat");
        }

        void ChatSend()
        {
            if (chatField == null) return;
            var t = chatField.value; chatField.value = "";
            if (!string.IsNullOrWhiteSpace(t)) app.G?.Chat(t);
            ChatPopups(false, false); chatField.Blur(); chatSentFrame = Time.frameCount;
        }

        /// <summary>Mở, đóng hàng lệnh nhanh và bảng biểu cảm (mỗi lúc một cái)</summary>
        void ChatPopups(bool chips, bool emo)
        {
            if (chatChips == null) return;
            chatChips.style.display = chips ? DisplayStyle.Flex : DisplayStyle.None;
            emoBox.style.display = emo ? DisplayStyle.Flex : DisplayStyle.None;
            if (emo) EmoRender();
        }

        /// <summary>Đặt con trỏ vào ô gõ (Enter lúc không gõ ô nào, nút Chat cũ của bản trước)</summary>
        void ChatShow(bool on) { if (chatField == null) return; if (on) chatWant = true; else { ChatPopups(false, false); chatField.Blur(); } }

        /* ---------- Bảng biểu cảm ---------- */

        internal static Sprite[] EmoSprites()
        {
            if (emoSprites != null) return emoSprites;
            var tex = Resources.Load<Texture2D>("Ui/Jx2/emo");
            if (tex == null) return emoSprites = new Sprite[0];
            var all = Jx2Emo.ALL; emoSprites = new Sprite[all.Length];
            // Khung của Jx2Emo tính gốc dưới trái như tọa độ texture của Unity
            for (int i = 0; i < all.Length; i++) emoSprites[i] = Sprite.Create(tex, new Rect(all[i].X, all[i].Y, all[i].W, all[i].H), new Vector2(0.5f, 0.5f), 100);
            return emoSprites;
        }

        int EmoPages => Mathf.Max(1, (Jx2Emo.ALL.Length + EMO_COLS * EMO_ROWS - 1) / (EMO_COLS * EMO_ROWS));

        void EmoPage(int d) { emoPage = Mathf.Clamp(emoPage + d, 0, EmoPages - 1); EmoRender(); }

        void EmoRender()
        {
            if (emoGrid == null) return;
            emoGrid.Clear(); float s = chatS; var sp = EmoSprites(); var all = Jx2Emo.ALL; int per = EMO_COLS * EMO_ROWS;
            for (int k = 0; k < per; k++)
            {
                int i = emoPage * per + k; if (i >= all.Length) break;
                var def = all[i]; string code = def.Code;
                var b = new VisualElement { pickingMode = PickingMode.Position, tooltip = $"{def.Name} {code}" };
                b.style.position = Position.Absolute; b.style.left = (EMO_X + (k % EMO_COLS) * (EMO_CELL + EMO_GAP)) * s; b.style.top = (EMO_Y + (k / EMO_COLS) * (EMO_CELL + EMO_GAP)) * s;
                b.style.width = EMO_CELL * s; b.style.height = EMO_CELL * s;
                if (i < sp.Length && sp[i] != null) { b.style.backgroundImage = new StyleBackground(sp[i]); b.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit; }
                else b.Add(Lbl(code, 10, "#ffffff"));
                b.RegisterCallback<PointerEnterEvent>(_ => b.style.backgroundColor = new Color(0.4f, 0.4f, 0.8f, 0.4f));
                b.RegisterCallback<PointerLeaveEvent>(_ => b.style.backgroundColor = Color.clear);
                b.AddManipulator(new Clickable(() =>
                {
                    var v = chatField.value ?? ""; chatField.value = (v.Length > 0 && !v.EndsWith(" ") ? v + " " : v) + code + " ";
                    emoBox.style.display = DisplayStyle.None; chatWant = true;
                }));
                emoGrid.Add(b);
            }
            // Lật trang ở cột phải (x 275): nửa trên trang trước, nửa dưới trang sau; lăn chuột trên bảng cũng lật
            if (EmoPages > 1)
            {
                for (int d = -1; d <= 1; d += 2)
                {
                    int dd = d; var pg = new VisualElement { pickingMode = PickingMode.Position, tooltip = d < 0 ? "Trang trước" : "Trang sau" };
                    pg.style.position = Position.Absolute; pg.style.left = 273 * s; pg.style.width = 11 * s; pg.style.height = EMO_FH / 2f * s; pg.style.top = d < 0 ? 0 : EMO_FH / 2f * s;
                    pg.AddManipulator(new Clickable(() => EmoPage(dd))); emoGrid.Add(pg);
                }
                var pl = Outline(Lbl($"{emoPage + 1}/{EmoPages}", 10, "#cfe8c8")); pl.pickingMode = PickingMode.Ignore; pl.style.position = Position.Absolute;
                pl.style.right = 14 * s; pl.style.bottom = 1; emoGrid.Add(pl);
            }
        }

        object lastOffer; bool lastAgreed;

        /// <summary>Mỗi khung: Enter (lúc không gõ ô nào) đặt con trỏ vào ô gõ; người chơi ảo vừa hỏi mua thì báo, ngoài trận mà không có bảng nào mở thì mở bảng Giao dịch</summary>
        void ChatFrame(Game g)
        {
            ChatBuild(); if (chatBar == null || g == null) return;
            if (g.Offer != lastOffer)
            {
                lastOffer = g.Offer; lastAgreed = false;
                if (g.Offer != null && g.OfferItem() is LacKiem.Core.Item oi)
                {
                    Toast($"{g.OfferBotName()} muốn mua {Items.ItemName(oi)}");
                    if (Panels != null && !Panels.IsOpen && g.CombatT > 5) Panels.Open("trade");
                }
            }
            // Nhận lời qua chat ("ok") thì mở bảng Giao dịch có sẵn món, như bấm Bán trong cửa sổ chat
            if (g.Offer != null && g.Offer.Agreed && !lastAgreed) { lastAgreed = true; if (Panels != null && !Panels.Shown("trade")) Panels.Open("trade"); }
            var kb = Keyboard.current;
            if (kb != null && !Typing && Time.frameCount != chatSentFrame && (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame)) chatWant = true;
            if (chatWant) { chatWant = false; OpenChat(); }
        }
    }
}
