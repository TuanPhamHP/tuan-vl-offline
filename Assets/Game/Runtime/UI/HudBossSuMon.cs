using System;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using LacKiem.Runtime.UI;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Khung boss sư môn (Sim/Game.BossSuMon.cs): khung nhỏ giữa trên màn hình, dưới khung boss thế giới, chỉ hiện khi người chơi đứng ở đất
    /// môn phái có boss của đợt còn sống hay còn Túi cao thủ quanh xác. Lúc boss sống hiện tên, giờ còn lại của 30 phút, thanh máu, phái võ
    /// công; boss gục thì hiện người hạ, số túi còn, điều kiện mở (báo danh hôm nay, mỗi ngày một túi) và nút mở túi gần nhất hay chạy tới.
    /// Chỉ đọc state, bấm nút là gọi lệnh của Game.
    /// </summary>
    public sealed partial class Hud
    {
        VisualElement bsmBox, bsmRow; Label bsmTitle, bsmInfo, bsmMe; Bar bsmBar; string bsmKey;

        void BossSuMonFrame(Game g)
        {
            BsmLive l = null;
            if (g?.Bsm != null && g.Testing == null && g.Duel == null && g.Dungeon == null && g.Bf == null && Panels?.IsOpen != true)
                foreach (var x in g.Bsm.Bosses)
                    if (x.Boss.Map == g.Map.Def.Id && (x.Status == "live" || (x.Status == "dead" && x.Chests.Exists(t => !t.Taken)))) { l = x; break; }
            bool show = l != null;
            if (bsmBox == null)
            {
                if (!show) return;
                bool touch = Quality.Touch;
                bsmBox = Box(8, "#0c1014", 0.86f); Abs(bsmBox, null, null); bsmBox.pickingMode = PickingMode.Position;
                bsmBox.style.left = Length.Percent(50); bsmBox.style.translate = new Translate(Length.Percent(-50), 0); bsmBox.style.width = touch ? 400 : 340;
                bsmTitle = Lbl("", touch ? 16 : 14, "#9fd8ff", true); bsmBox.Add(bsmTitle);
                bsmInfo = Lbl("", touch ? 14 : 12, "#efe6d4"); bsmInfo.style.marginTop = 2; bsmBox.Add(bsmInfo);
                bsmBar = MkBar("#c8443a", touch ? 380 : 322, touch ? 14 : 12); bsmBar.Pct = true; bsmBar.El.style.marginTop = 4; bsmBox.Add(bsmBar.El);
                bsmMe = Lbl("", touch ? 14 : 12, "#9ff0a8"); bsmMe.style.marginTop = 3; bsmBox.Add(bsmMe);
                bsmRow = Row(true); bsmRow.style.justifyContent = Justify.Center; bsmRow.style.marginTop = 4; bsmRow.pickingMode = PickingMode.Position; bsmBox.Add(bsmRow);
                hud.Add(bsmBox);
            }
            if (!show) { if (bsmBox.style.display != DisplayStyle.None) bsmBox.style.display = DisplayStyle.None; bsmKey = null; return; }
            bsmBox.style.display = DisplayStyle.Flex;
            var hb = hud.worldBound; float top = 8;
            if (tgtBox.resolvedStyle.display == DisplayStyle.Flex && tgtBox.worldBound.height > 0) top = Mathf.Max(top, tgtBox.worldBound.yMax - hb.y + 6);
            if (iconGrid != null && iconGrid.worldBound.height > 0) top = Mathf.Max(top, iconGrid.worldBound.yMax - hb.y + 6);
            if (wbBox != null && wbBox.resolvedStyle.display == DisplayStyle.Flex && wbBox.worldBound.height > 0) top = Mathf.Max(top, wbBox.worldBound.yMax - hb.y + 6);
            if (!float.IsNaN(top)) bsmBox.style.top = top;
            var b = l.Boss; var p = g.Player;
            SetText(bsmTitle, "Boss sư môn · " + b.Title + " " + b.Name);
            string key;
            if (l.Status == "live")
            {
                int left = (int)Math.Ceiling(g.BsmLeft);
                var bs = Skills.BranchesOf(b.Sect).Find(x => x.Id == b.Branch);
                SetText(bsmInfo, $"{b.MapName} · còn {left / 60}:{left % 60:00} · võ công {Skills.SECTS[b.Sect]?.Name} {bs?.Name}");
                Actor body = null; foreach (var m in g.Mobs) if (m.Id == l.ActorId) { body = m; break; }
                bsmBar.El.style.display = DisplayStyle.Flex; bsmBar.Set(body?.Hp ?? l.Hp, b.Hp);
                SetText(bsmMe, g.BsmSigned ? (g.BsmChestToday ? "Hôm nay đã nhận Túi cao thủ." : "Đã báo danh: hạ boss rồi mở được một Túi cao thủ.") : "Chưa báo danh ở Đặc sứ Võ Lâm (Dương Châu), không mở được Túi cao thủ.");
                bsmMe.style.color = C(g.BsmSigned && !g.BsmChestToday ? "#9ff0a8" : "#cdbfa6");
                bool near = body != null && WbDist(body.X, body.Y, p) < 30;
                key = "live:" + near;
                if (key != bsmKey)
                {
                    bsmKey = key; bsmRow.Clear();
                    if (near) bsmRow.Add(UiArt.Gold("Đánh " + b.Name, () => { foreach (var m in g.Mobs) if (m.Id == l.ActorId) { g.Attack(m.Id); break; } }, 30, 13));
                }
            }
            else
            {
                int n = l.Chests.FindAll(t => !t.Taken).Count;
                SetText(bsmInfo, $"Đã bị {l.Killer} hạ · còn {Fmt.Num(n)} {b.ChestName}");
                bsmBar.El.style.display = DisplayStyle.None;
                var near = g.BsmNearChest(); string why = near != null ? g.BsmOpenWhy(near.Id) : null;
                WbBox want = null; double wd = double.MaxValue;
                foreach (var t in l.Chests) { if (t.Taken) continue; double d = WbDist(t.X, t.Y, p); if (d < wd) { wd = d; want = t; } }
                bool can = g.BsmSigned && !g.BsmChestToday && BossSuMon.Route(g.C.Branch) != 0;
                SetText(bsmMe, near != null ? (why ?? "Đứng cạnh " + b.ChestName + ", mở được.") : !g.BsmSigned ? BossSuMon.WHY_NO_SIGN : g.BsmChestToday ? BossSuMon.WHY_TODAY : "Còn " + b.ChestName + " quanh xác.");
                bsmMe.style.color = C(can ? "#9ff0a8" : "#cdbfa6");
                key = "dead:" + (near != null) + ":" + can;
                if (key != bsmKey)
                {
                    bsmKey = key; bsmRow.Clear();
                    if (can && near != null) bsmRow.Add(UiArt.Gold("Mở " + b.ChestName, () => { var x = g.BsmNearChest(); if (x != null) g.BsmOpen(x.Id); }, 30, 13));
                    else if (can && want != null) bsmRow.Add(UiArt.Gold("Tới " + b.ChestName, () => g.MoveTo(want.X, want.Y), 30, 13));
                }
            }
            bsmRow.style.display = bsmRow.childCount > 0 ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }
}
