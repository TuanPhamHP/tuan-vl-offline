using LacKiem.Sim;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using LacKiem.Runtime.UI;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Ô chat ra lệnh cho tổ đội bot (chủ dự án 22/12/2026: "pt đi tàng kiếm"…), nằm trên khung nhật ký, ẩn sẵn. Enter mở ô và gõ, Enter
    /// lần nữa gửi (Game.Chat hiểu lệnh), Esc đóng. Đang gõ thì phím tắt game tạm tắt (Hud.Typing). Bot trả lời trong nhật ký (kênh chat).
    /// </summary>
    public sealed partial class Hud
    {
        VisualElement chatBox, chatChips; TextField chatField; bool chatWant;
        /// <summary>Lệnh hay dùng, bấm là gửi ngay (điện thoại gõ chữ khó): nhãn nút, câu lệnh</summary>
        static readonly (string label, string cmd)[] CHIPS = { ("Lập đội", "pt"), ("Đi Tàng Kiếm", "pt đi tàng kiếm"), ("Sang ải", "tiếp"), ("Rời ải", "ra"), ("Theo tôi", "theo tôi"), ("Lệnh", "giup") };

        void ChatBuild()
        {
            if (chatBox != null || logWrap == null) return;
            chatField = new TextField { maxLength = 120 };
            chatField.textEdition.placeholder = "Gõ lệnh: pt đi tàng kiếm, mời nga mi, giải tán… (giup)"; chatField.textEdition.hidePlaceholderOnFocus = true;
            chatField.style.fontSize = 14;
            chatField.RegisterCallback<KeyDownEvent>(e =>
            {
                if (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter)
                {
                    var t = chatField.value; chatField.value = "";
                    if (!string.IsNullOrWhiteSpace(t)) app.G?.Chat(t);
                    ChatShow(false); e.StopPropagation();
                }
                else if (e.keyCode == KeyCode.Escape) { chatField.value = ""; ChatShow(false); e.StopPropagation(); }
            }, TrickleDown.TrickleDown);
            chatBox = UiArt.Field(chatField, "Chat", 34); chatBox.style.marginBottom = 4; chatBox.style.display = DisplayStyle.None;
            // Hàng lệnh nhanh dưới ô chat, hiện cùng ô chat
            chatChips = new VisualElement(); chatChips.style.flexDirection = FlexDirection.Row; chatChips.style.flexWrap = Wrap.Wrap; chatChips.style.marginBottom = 4;
            chatChips.style.display = DisplayStyle.None;
            foreach (var (label, cmd) in CHIPS) { var c = cmd; chatChips.Add(UiArt.Gold(label, () => { app.G?.Chat(c); ChatShow(false); }, 26, 12)); }
            logWrap.Insert(0, chatChips); logWrap.Insert(0, chatBox);
            // Nút Chat trên thanh nhật ký một dòng (bấm được trên điện thoại, nơi không có phím Enter): bấm lần nữa thì đóng
            if (logLine != null)
            {
                var btn = UiArt.Framed("Hud/khung_chan_dung", 34); btn.pickingMode = PickingMode.Position; btn.style.marginLeft = 4; btn.style.marginRight = 4;
                var tl = Lbl("Chat", 11, "#ffd75a", true); tl.pickingMode = PickingMode.Ignore; btn.Add(tl);
                btn.AddManipulator(new Clickable(() => ChatShow(chatBox.resolvedStyle.display == DisplayStyle.None)));
                logLine.Insert(Mathf.Max(0, logLine.childCount - 1), btn);
            }
        }

        void ChatShow(bool on)
        {
            if (chatBox == null) return;
            chatBox.style.display = on ? DisplayStyle.Flex : DisplayStyle.None; chatChips.style.display = chatBox.style.display;
            if (on) chatWant = true; else chatField.Blur();
        }

        /// <summary>Mỗi khung: Enter (lúc không gõ ô nào) mở ô chat; ô vừa hiện thì đặt con trỏ vào</summary>
        void ChatFrame(Game g)
        {
            ChatBuild(); if (chatBox == null || g == null) return;
            var kb = Keyboard.current;
            if (kb != null && !Typing && chatBox.resolvedStyle.display == DisplayStyle.None && (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame)) ChatShow(true);
            else if (chatWant && chatBox.resolvedStyle.display == DisplayStyle.Flex) { chatWant = false; chatField.Focus(); }
        }
    }
}
