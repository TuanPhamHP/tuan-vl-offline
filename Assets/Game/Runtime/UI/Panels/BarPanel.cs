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
    /// Từ 29/12/2026 (chủ dự án chốt) bên trái có ba tab "Chiêu đã học", "Vật phẩm", "Trang bị": ô của bộ giữ được cả vật phẩm dùng được
    /// (thuốc, thuốc nhanh, món có nút Dùng), trang bị và thú cưỡi (Game.SetBarItem); bấm ô đó trên cụm chiêu là dùng, mặc hay tháo (Game.BarUse).
    /// </summary>
    public sealed class BarPanel : GamePanel
    {
        public override string Id => "bar";
        public override string Title => "Bộ chiêu";
        public override bool InMenu => false;
        public override float Width => 900;

        const float CELL = 74;
        int pick = -1;
        /// <summary>Tab bên trái: 0 chiêu đã học, 1 vật phẩm, 2 trang bị (giữ khi mở lại bảng)</summary>
        int tab;
        static readonly string[] TABS = { "Chiêu đã học", "Vật phẩm", "Trang bị" };

        /// <summary>DevShot: tab mở sẵn lần mở bảng kế tiếp (−1 là giữ tab đang chọn)</summary>
        public static int DevTab = -1;

        public override void OnOpen(Game g) { pick = -1; if (DevTab >= 0) { tab = DevTab; DevTab = -1; } }

        public override void Render(Game g)
        {
            int set = g.BarSet;
            var wrap = Row(); wrap.style.alignItems = Align.FlexStart; Body.Add(wrap);

            // Trái: hàng tab rồi lưới chiêu chủ động đã học (trừ đòn thường, nó ở nút đánh chính), vật phẩm hay trang bị
            var left = new VisualElement { pickingMode = PickingMode.Ignore }; left.style.flexShrink = 0; left.style.marginRight = 14;
            var tabs = Row(); tabs.style.alignItems = Align.Center; tabs.style.flexWrap = Wrap.Wrap;
            for (int i = 0; i < TABS.Length; i++) { int k = i; tabs.Add(GearUi.Tab(TABS[i], i == tab, () => { tab = k; Host.Refresh(); })); }
            left.Add(tabs);
            var grid = new VisualElement { pickingMode = PickingMode.Ignore };
            grid.style.flexDirection = FlexDirection.Row; grid.style.flexWrap = Wrap.Wrap; grid.style.width = 5 * (CELL + 8) + 24; grid.style.marginTop = 4;
            grid.style.backgroundColor = C("#0e0a08", 0.75f); Radius(grid, 6); Border(grid, "#c9a24a", 0.45f);
            grid.style.paddingLeft = grid.style.paddingTop = 8; grid.style.paddingRight = grid.style.paddingBottom = 8;
            int n = 0; var basic = g.BasicId;
            if (tab == 0)
            {
                // Chiêu sư phụ dạy rồi chiêu mật tịch của cuốn đang mang (sơ cấp tới Bí Điển, chiêu chung như Tu La Công)
                var have = g.MySkills; have.AddRange(g.BookSkills); have.AddRange(g.KmSkills);
                foreach (var s in have)
                {
                    if (s.Kind == "passive" || s.Id == basic || !g.Slottable(s.Id)) continue;
                    int at = -1; for (int j = 0; j < Chars.BAR_SLOTS; j++) if (g.BarSkill(j, set) == s.Id) { at = j; break; }
                    var id = s.Id;
                    grid.Add(DragToBar(Cell(s, at >= 0 ? (at + 1).ToString() : null, false, () => Put(g, id)), OVatPham.SkillKey(id)));
                    n++;
                }
                // Khinh công (võ công căn bản, không nằm trong bảng chiêu): cài vào ô như chiêu khác (chủ dự án 02/01/2027)
                {
                    int at = -1; for (int j = 0; j < Chars.BAR_SLOTS; j++) if (g.BarSkill(j, set) == Skills.QG_ID) { at = j; break; }
                    grid.Add(Cell(QG_CELL, at >= 0 ? (at + 1).ToString() : null, false, () => Put(g, Skills.QG_ID)));
                }
                if (n == 0) grid.Add(UiB.Note("Chưa học chiêu chủ động nào. Mở bảng Võ công để học."));
            }
            else
            {
                foreach (var key in tab == 1 ? UseKeys(g) : WearKeys(g))
                {
                    int at = g.BarSlotOfItem(key, set); var k = key;
                    grid.Add(DragToBar(ItemCell(g, key, at >= 0 ? (at + 1).ToString() : null, false, () => PutItem(g, k)), key));
                    n++;
                }
                if (n == 0) grid.Add(UiB.Note(tab == 1 ? "Chưa có vật phẩm dùng được trong hành trang." : "Chưa có trang bị hay thú cưỡi nào."));
            }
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
                int k = j; var id = g.BarSkill(j, set); var s = id == Skills.QG_ID ? QG_CELL : id != null ? Skills.SKILL[id] : null; var ik = g.BarItem(j, set);
                System.Action tap = () =>
                {
                    if (pick == k) { if (!g.BarEmpty(k)) g.SetBarSlot(g.BarSet, k, null); pick = -1; } else pick = k;
                    Host.Refresh();
                };
                slots.Add(ik != null ? ItemCell(g, ik, (j + 1).ToString(), pick == j, tap) : Cell(s, (j + 1).ToString(), pick == j, tap, true));
            }
            right.Add(slots);
            right.Add(UiB.Note("Chạm một ô để chọn, rồi chạm một chiêu, vật phẩm hay trang bị bên trái để đặt vào ô đó. Chạm lại ô đang chọn để bỏ món khỏi ô. Mỗi bộ xếp riêng; đổi bộ ngay trên màn hình bằng hàng nút 1 tới 4 dưới cụm chiêu.", 12));
            right.Add(UiB.Note("Trên cụm chiêu, chạm ô vật phẩm là dùng. Chạm ô trang bị là mặc vào, món cùng chỗ đang mặc về hành trang; chạm ô của món đang mặc (chấm xanh) là tháo ra. Ô thú cưỡi đổi sang con đó, chạm lại để lên hay xuống ngựa. Món đã bán hay mất thì ô mờ, vẫn giữ chỗ cho tới khi bỏ.", 12, UiB.Dim));
            if (!Quality.Touch) right.Add(UiB.Note("Bàn phím: F1 tới F4 đổi bộ. Kéo chiêu, vật phẩm hay trang bị bên trái thả xuống hàng ô dưới khung chat để gán vào phím 1 tới 8.", 12, UiB.Dim));
            wrap.Add(right);
        }

        /// <summary>
        /// Máy tính: bấm xuống ô ở lưới bên trái rồi kéo thả lên hàng ô phím tắt dưới khung chat là gán vào hàng ô đó (HudItemBar); chạm nhả tại chỗ
        /// vẫn đặt vào ô của bộ đang xem như cũ
        /// </summary>
        VisualElement DragToBar(VisualElement cell, string key)
        {
            if (!Quality.Touch) cell.RegisterCallback<PointerDownEvent>(ev => { if (ev.button == 0) App?.Hud?.ItemDragArm(key); }, TrickleDown.TrickleDown);
            return cell;
        }

        /// <summary>Ô sẽ đặt món: ô đang chọn, chưa chọn thì ô trống đầu tiên của bộ đang xem; hết ô trống thì báo và trả −1</summary>
        int Target(Game g)
        {
            int set = g.BarSet, at = pick;
            if (at < 0) for (int j = 0; j < Chars.BAR_SLOTS; j++) if (g.BarEmpty(j, set)) { at = j; break; }
            if (at < 0) App.Hud.Toast("Bộ này đã đầy. Chọn một ô để thay.");
            return at;
        }

        /// <summary>Đặt chiêu vào ô đang chọn; chưa chọn thì vào ô trống đầu tiên của bộ đang xem (hết ô trống thì báo)</summary>
        void Put(Game g, string id)
        {
            int at = Target(g); if (at < 0) return;
            g.SetBarSlot(g.BarSet, at, id); pick = -1; Host.Refresh();
        }

        /// <summary>Đặt vật phẩm, trang bị, thú cưỡi (khóa ô OVatPham) vào ô đang chọn hay ô trống đầu tiên; không đặt được thì báo lý do của lõi</summary>
        void PutItem(Game g, string key)
        {
            int at = Target(g); if (at < 0) return;
            string why = g.SetBarItemWhy(g.BarSet, at, key);
            if (why != null || !g.SetBarItem(g.BarSet, at, key)) { App.Hud.Toast(why ?? "Chưa đặt được món này."); return; }
            pick = -1; Host.Refresh();
        }

        /// <summary>
        /// Vật phẩm đặt được: thuốc nhanh sinh lực, nội lực (tự chọn bình), các bình đang có theo dòng và cấp, rồi món hàng gán được (có nút Dùng
        /// ở Túi đồ, túi mở ra món) đang có, theo thứ tự hành trang
        /// </summary>
        static List<string> UseKeys(Game g)
        {
            var r = new List<string> { OVatPham.QUICK_HP, OVatPham.QUICK_MP }; var c = g.C;
            foreach (var k in Economy.POT_KINDS)
            {
                var row = c.Pots[k]; if (row == null) continue;
                for (int t = 0; t < row.Count && t < Economy.PotTiers(k); t++) if (row[t] > 0) r.Add(OVatPham.PotKey(k, t));
            }
            foreach (var id in Chars.BagGoods(c)) if (OVatPham.GoodsBindable(id) && g.ObHave(id) >= 1) r.Add(id);
            return r;
        }

        /// <summary>Trang bị đặt được: món đang mặc, món trong hành trang, rồi thú cưỡi đã có</summary>
        static List<string> WearKeys(Game g)
        {
            var r = new List<string>(); var c = g.C;
            if (c.Equip != null) foreach (var kv in c.Equip) if (kv.Value != null) r.Add(OVatPham.EquipKey(kv.Value.Id));
            if (c.Bag != null) foreach (var it in c.Bag) if (it != null && !string.IsNullOrEmpty(it.Slot)) r.Add(OVatPham.EquipKey(it.Id));
            foreach (var h in g.MountList) if (Mounts.Get(h) != null) r.Add(OVatPham.HorseKey(h));
            return r;
        }

        /// <summary>Ô vật phẩm, trang bị (ObUi.Cell: tranh, số lượng, chấm xanh khi đang mặc), nhãn số ô ở góc dưới trái, viền vàng khi đang chọn</summary>
        static VisualElement ItemCell(Game g, string key, string tag, bool on, System.Action fn)
        {
            var e = ObUi.Cell(g, key, fn, CELL); e.style.marginRight = 8; e.style.marginBottom = 8;
            if (on) GearUi.Bd(e, C("#ffe27a"), 3.5f);
            if (tag != null)
            {
                var n = Lbl(tag, 14, "#ffe15a", true); n.style.position = Position.Absolute; n.style.left = 4; n.style.bottom = 1; n.pickingMode = PickingMode.Ignore;
                n.style.unityTextOutlineWidth = 0.3f; n.style.unityTextOutlineColor = Color.black; e.Add(n);
            }
            return e;
        }

        /// <summary>Ô hình chiêu: tranh icon (thiếu thì ô màu có hai chữ đầu), nhãn số ở góc, viền vàng khi đang chọn; round thì ô tròn</summary>
        /// <summary>Ô Khinh công của lưới và của ô bộ chiêu: chỉ tên, id (icon Icons/Skills/khinhcong theo id); không phải chiêu trong bảng</summary>
        static readonly SkillDef QG_CELL = new SkillDef { Id = Skills.QG_ID, Name = Skills.QG_NAME, Color = "#8fd0ff" };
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
            // Chạm ô chiêu bên trái để đặt, chạm ô số bên phải để chọn hay bỏ (f02501ef xóa nhầm dòng này, ô chiêu không nhận chạm)
            e.RegisterCallback<PointerUpEvent>(ev => fn());
            return e;
        }
    }
}
