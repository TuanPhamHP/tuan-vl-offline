using System;
using LacKiem.Runtime.UI;
using UnityEngine;
using UnityEngine.UIElements;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Bảng giữa màn hình khi game chạy bù thời gian vắng mặt (ủy thác rời mạng, App.CatchUp; ủy thác luyện mật tịch, App.MedCatchUp): thanh
    /// tiến độ, dòng trạng thái, nút "Dừng ở đây"; xong thì đổi thành bảng tổng kết có nút "Chơi tiếp". Chỉ hiển thị; App gọi các hàm ở đây.
    /// </summary>
    public sealed partial class Hud
    {
        VisualElement catchBox, catchFill; Label catchTxt;

        void CatchBuild()
        {
            // Lúc chạy bù App không gọi Frame, nên tự đặt lớp gốc bằng cỡ màn hình; chưa đặt thì lớp gốc cao 0 và bảng giữa màn hình bị
            // cắt còn một dải mỏng ở mép trên, trông như game đứng (chủ dự án báo 29/12/2026)
            FitRoot();
            if (catchBox != null) { catchBox.Clear(); return; }
            catchBox = Box(18, "#0c1418", 0.95f); Center(catchBox, 520); catchBox.pickingMode = PickingMode.Position; hud.Add(catchBox);
        }

        public void CatchShow(Action stop, string title = "Đang chạy bù thời gian vắng mặt")
        {
            CatchBuild(); catchBox.style.display = DisplayStyle.Flex;
            catchBox.Add(Lbl(title, 20, "#bfe8ff", true));
            catchTxt = Lbl("", 14, "#efe6d4"); catchTxt.style.marginTop = 6; catchBox.Add(catchTxt);
            var bar = new VisualElement { pickingMode = PickingMode.Ignore }; bar.style.height = 12; bar.style.marginTop = 8; bar.style.backgroundColor = C("#000000", 0.55f); Round(bar, 6);
            catchFill = new VisualElement { pickingMode = PickingMode.Ignore }; catchFill.style.height = Length.Percent(100); catchFill.style.width = 0; catchFill.style.backgroundColor = C("#a77bf0"); Round(catchFill, 6);
            bar.Add(catchFill); catchBox.Add(bar);
            var b = Btn("Dừng ở đây", () => stop?.Invoke(), "#3a2a1a"); b.style.marginTop = 10; b.style.alignSelf = Align.FlexEnd; catchBox.Add(b);
        }

        public void CatchProgress(float k, string text)
        {
            if (catchFill == null) return;
            FitRoot();
            catchFill.style.width = Length.Percent(Mathf.Clamp01(k) * 100); if (catchTxt.text != text) catchTxt.text = text;
        }

        public void CatchDone(string title, (string, string)[] rows)
        {
            CatchBuild(); catchBox.style.display = DisplayStyle.Flex; catchFill = null;
            catchBox.Add(Lbl(title, 20, "#ffe6a8", true));
            foreach (var (a, v) in rows)
            {
                var r = new VisualElement { pickingMode = PickingMode.Ignore }; r.style.flexDirection = FlexDirection.Row; r.style.justifyContent = Justify.SpaceBetween; r.style.marginTop = 4;
                r.Add(Lbl(a, 14, "#c3ced3")); r.Add(Lbl(v, 14, "#f6ead0", true)); catchBox.Add(r);
            }
            var b = Btn("Chơi tiếp", () => catchBox.style.display = DisplayStyle.None, "#2d3a22"); b.style.marginTop = 12; b.style.alignSelf = Align.FlexEnd; catchBox.Add(b);
        }
    }
}
