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
    /// Bộ chiêu: xếp chiêu vào 8 ô của từng bộ trong cụm chiêu trên màn hình (chủ dự án chốt 18/12/2026 theo video game kiếm hiệp
    /// trên điện thoại). Bên trái là lưới hình các chiêu chủ động đã học; bên phải là hàng nút bộ 1 tới 4 và 8 ô của bộ đang xem.
    /// Chạm một ô để chọn (viền sáng), rồi chạm một chiêu để đặt vào ô đó; chưa chọn ô thì chiêu vào ô trống đầu tiên. Chạm lại ô
    /// đang chọn để bỏ chiêu khỏi ô. Bộ đang xem cũng là bộ đang dùng trên màn hình.
    /// </summary>
    public sealed class BarPanel : GamePanel
    {
        public override string Id => "bar";
        public override string Title => "Bộ chiêu";
        public override bool InMenu => false;
        public override float Width => 900;

        const float CELL = 74;
        int pick = -1;

        public override void OnOpen(Game g) { pick = -1; }

        public override void Render(Game g)
        {
            int set = g.BarSet;
            var wrap = Row(); wrap.style.alignItems = Align.FlexStart; Body.Add(wrap);

            // Trái: chiêu chủ động đã học (trừ đòn thường, nó ở nút đánh chính)
            var left = new VisualElement { pickingMode = PickingMode.Ignore }; left.style.flexShrink = 0; left.style.marginRight = 14;
            left.Add(Lbl("Chiêu đã học", 15, "#e8c46a", true));
            var grid = new VisualElement { pickingMode = PickingMode.Ignore };
            grid.style.flexDirection = FlexDirection.Row; grid.style.flexWrap = Wrap.Wrap; grid.style.width = 5 * (CELL + 8) + 24; grid.style.marginTop = 4;
            grid.style.backgroundColor = C("#0e0a08", 0.75f); Radius(grid, 6); Border(grid, "#c9a24a", 0.45f);
            grid.style.paddingLeft = grid.style.paddingTop = 8; grid.style.paddingRight = grid.style.paddingBottom = 8;
            int n = 0; var basic = g.BasicId;
            // Chiêu sư phụ dạy rồi chiêu mật tịch của cuốn đang mang (sơ cấp tới Bí Điển, chiêu chung như Tu La Công)
            var have = g.MySkills; have.AddRange(g.BookSkills); have.AddRange(g.KmSkills);
            foreach (var s in have)
            {
                if (s.Kind == "passive" || s.Id == basic || !g.Slottable(s.Id)) continue;
                int at = -1; for (int j = 0; j < Chars.BAR_SLOTS; j++) if (g.BarSkill(j, set) == s.Id) { at = j; break; }
                var id = s.Id;
                grid.Add(Cell(s, at >= 0 ? (at + 1).ToString() : null, false, () => Put(g, id)));
                n++;
            }
            if (n == 0) grid.Add(UiB.Note("Chưa học chiêu chủ động nào. Mở bảng Võ công để học."));
            left.Add(grid); wrap.Add(left);

            // Phải: nút bộ và 8 ô của bộ đang xem
            var right = new VisualElement { pickingMode = PickingMode.Ignore }; right.style.flexGrow = 1; right.style.flexShrink = 1;
            var pills = Row(); pills.style.alignItems = Align.Center; pills.style.marginBottom = 8;
            pills.Add(Lbl("Bộ  ", 15, "#e8c46a", true));
            for (int i = 0; i < Chars.BAR_SETS; i++) { int k = i; pills.Add(GearUi.Tab((i + 1).ToString(), i == set, () => { g.SetBar(k); pick = -1; Host.Refresh(); })); }
            right.Add(pills);
            var slots = new VisualElement { pickingMode = PickingMode.Ignore };
            slots.style.flexDirection = FlexDirection.Row; slots.style.flexWrap = Wrap.Wrap; slots.style.width = 4 * (CELL + 8) + 8;
            for (int j = 0; j < Chars.BAR_SLOTS; j++)
            {
                int k = j; var id = g.BarSkill(j, set); var s = id != null ? Skills.SKILL[id] : null;
                slots.Add(Cell(s, (j + 1).ToString(), pick == j, () =>
                {
                    if (pick == k) { if (g.BarSkill(k) != null) g.SetBarSlot(g.BarSet, k, null); pick = -1; } else pick = k;
                    Host.Refresh();
                }, true));
            }
            right.Add(slots);
            right.Add(UiB.Note("Chạm một ô để chọn, rồi chạm một chiêu bên trái để đặt vào ô đó. Chạm lại ô đang chọn để bỏ chiêu khỏi ô. Mỗi bộ xếp riêng; đổi bộ ngay trên màn hình bằng hàng nút 1 tới 4 dưới cụm chiêu.", 12));
            if (!Quality.Touch) right.Add(UiB.Note("Bàn phím: F1 tới F4 đổi bộ.", 12, UiB.Dim));
            wrap.Add(right);
        }

        /// <summary>Đặt chiêu vào ô đang chọn; chưa chọn thì vào ô trống đầu tiên của bộ đang xem (hết ô trống thì báo)</summary>
        void Put(Game g, string id)
        {
            int set = g.BarSet, at = pick;
            if (at < 0) for (int j = 0; j < Chars.BAR_SLOTS; j++) if (g.BarSkill(j, set) == null) { at = j; break; }
            if (at < 0) { App.Hud.Toast("Bộ này đã đầy. Chọn một ô để thay chiêu."); return; }
            g.SetBarSlot(set, at, id); pick = -1; Host.Refresh();
        }

        /// <summary>Ô hình chiêu: tranh icon (thiếu thì ô màu có hai chữ đầu), nhãn số ở góc, viền vàng khi đang chọn; round thì ô tròn</summary>
        static VisualElement Cell(SkillDef s, string tag, bool on, System.Action fn, bool round = false)
        {
            var e = new VisualElement { pickingMode = PickingMode.Position };
            e.style.width = CELL; e.style.height = CELL; e.style.marginRight = 8; e.style.marginBottom = 8; Radius(e, round ? CELL / 2 : 8);
            e.style.alignItems = Align.Center; e.style.justifyContent = Justify.Center;
            var tex = s != null ? IconArt.Skill(s.Id) : null;
            if (tex != null) { e.style.backgroundImage = new StyleBackground(tex); e.style.unityBackgroundScaleMode = ScaleMode.ScaleAndCrop; }
            else
            {
                e.style.backgroundColor = C(s?.Color ?? "#1c1612", s != null ? 0.45f : 0.9f);
                if (s != null) { var w = s.Name.Split(' '); e.Add(Lbl(w.Length > 1 ? $"{w[0][0]}{w[1][0]}" : s.Name.Substring(0, 1), 20, "#f6ead0", true)); }
            }
            Border(e, on ? "#ffe27a" : s != null ? (s.Color ?? "#c9a24a") : "#6a5a48", on ? 1f : 0.8f, on ? 3.5f : 1.5f);
            if (tag != null)
            {
                var n = Lbl(tag, s != null ? 14 : 20, s != null ? "#ffe15a" : "#8f8270", true);
                if (s != null) { n.style.position = Position.Absolute; n.style.right = round ? 12 : 4; n.style.bottom = 1; }
                n.style.unityTextOutlineWidth = 0.3f; n.style.unityTextOutlineColor = Color.black; e.Add(n);
            }
            e.RegisterCallback<PointerUpEvent>(ev => fn());
            return e;
        }
    }
}
