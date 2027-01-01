using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Runtime.UI;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Thông báo nhận danh hiệu mới, danh hiệu lên cấp (docs/thiet-ke/giao-dien/danh-hieu.md mục 5): dải giữa phía trên màn hình, tự tắt, không chặn
    /// thao tác, chạm vào thì mở bảng Danh hiệu ở đúng danh hiệu đó. Dòng đầu "Danh hiệu mới" hay "Danh hiệu lên cấp 2/5", giữa là tên trên nền khung,
    /// dưới là dòng tác dụng vừa nhận hay vừa tăng. Nhiều cái cùng lúc thì hiện lần lượt
    /// </summary>
    public sealed partial class Hud
    {
        /// <summary>Mỗi thông báo hiện bao lâu (giây), hàng chờ tối đa bao nhiêu cái (chạy bù có thể bắn dồn)</summary>
        const float DH_NOTE_T = 3.6f; const int DH_NOTE_MAX = 6;
        readonly Queue<DanhHieuEvent> dhQ = new Queue<DanhHieuEvent>();
        VisualElement dhBox; DhKhung dhFr; Label dhHead, dhLine; float dhT; int dhId;

        void DhNote(DanhHieuEvent e) { if (DanhHieu.Of(e.Id) != null && dhQ.Count < DH_NOTE_MAX) dhQ.Enqueue(e); }

        void DhNoteFrame(float dt)
        {
            if (dhT > 0 && (dhT -= dt) > 0) return;
            if (dhQ.Count == 0) { if (dhBox != null && dhBox.style.display != DisplayStyle.None) dhBox.style.display = DisplayStyle.None; return; }
            var e = dhQ.Dequeue(); var d = DanhHieu.Of(e.Id);
            if (dhBox == null)
            {
                dhBox = new VisualElement { pickingMode = PickingMode.Position }; Abs(dhBox, null, 64, null);
                dhBox.style.left = Length.Percent(50); dhBox.style.translate = new Translate(Length.Percent(-50), 0);
                dhBox.style.alignItems = Align.Center; dhBox.style.paddingLeft = dhBox.style.paddingRight = 28; dhBox.style.paddingTop = 8; dhBox.style.paddingBottom = 10;
                dhBox.style.backgroundColor = C("#0b0806", 0.78f); Radius(dhBox, 10);
                dhHead = Lbl("", 15, "#f2e6c8", true); dhBox.Add(dhHead);
                dhFr = new DhKhung(); dhFr.style.marginTop = 2; dhFr.style.marginBottom = 2; dhBox.Add(dhFr);
                dhLine = Lbl("", 14, "#f2f6f7", true); dhLine.style.whiteSpace = WhiteSpace.NoWrap; dhBox.Add(dhLine);
                dhBox.RegisterCallback<PointerDownEvent>(_ => { DanhHieuPanel.Want = dhId; dhT = 0; dhQ.Clear(); dhBox.style.display = DisplayStyle.None; Panels?.Open(DanhHieuPanel.ID); });
                top.Add(dhBox);
            }
            dhId = e.Id;
            dhHead.text = e.New ? "Danh hiệu mới" : $"Danh hiệu lên cấp {e.Lv}/{DanhHieu.MAX_LV}";
            dhFr.Set(e.Id, e.Lv, 26);
            const string G = "#6fe0a0";
            bool wear = e.Worn || app?.G != null && DanhHieu.Worn(app.G.C) == d;
            string stat = d.Stat.Substring(0, 1).ToLowerInvariant() + d.Stat.Substring(1);
            dhLine.text = e.New
                ? (wear ? $"Đã đeo. {d.Stat} <color={G}>+{DanhHieu.Val(d, true, e.Lv)}</color>" : $"Khi không đeo: {stat} <color={G}>+{DanhHieu.Val(d, false, e.Lv)}</color>")
                : $"{(wear ? "Khi đeo" : "Khi không đeo")}: {stat} {DanhHieu.Val(d, wear, e.From)} lên <color={G}>{DanhHieu.Val(d, wear, e.Lv)}</color>";
            dhBox.style.display = DisplayStyle.Flex; dhBox.BringToFront(); dhT = DH_NOTE_T;
        }
    }
}
