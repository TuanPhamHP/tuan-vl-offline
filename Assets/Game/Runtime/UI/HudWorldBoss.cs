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
    /// Khung boss thế giới (vòng B7, docs/thiet-ke/boss-the-gioi.md): khung nhỏ giữa trên màn hình, ngay dưới khung mục tiêu. Lúc boss còn sống
    /// hiện tên boss, map, giờ còn lại của 20 phút, phái võ công của đợt, số người đang đánh, thanh máu boss, sát thương và hạng của người chơi
    /// (dấu đã tham gia); nút Tới map boss khi đang ở map khác, Đánh boss khi đứng gần. Boss gục thì hiện người hạ, số hộp còn lại và nút mở
    /// hộp, rương gần nhất (hay chạy tới), giây kênh rương vàng. Ẩn ở lôi đài, phó bản, chiến trường, Thử võ công. Chỉ đọc state, bấm nút là
    /// gọi lệnh của Game; auto tự làm cùng các việc đó (Bot.WorldBoss.cs).
    /// </summary>
    public sealed partial class Hud
    {
        VisualElement wbBox, wbRow; Label wbTitle, wbInfo, wbMe; Bar wbBar; string wbKey;

        void WorldBossFrame(Game g)
        {
            var w = g?.Wb; bool bigLeft = false;
            bool onMap = w != null && g.Map.Def.Id == w.Boss.Map;
            // Tạm tới khi có thiết kế mới (chủ dự án 25/12/2026: khung vướng, không ẩn được): chỉ hiện cho người đủ điều kiện tham gia (cấp
            // WorldBoss.OPEN_LVL, đã vào phái) hay đang đứng ở map boss, và ẩn khi đang mở một bảng; tin boss ra vẫn có ở kênh Hệ thống
            bool can = !(g?.C.Lvl < WorldBoss.OPEN_LVL || g?.C.Sect == "tanthu");
            bool show = w != null && g.Testing == null && g.Duel == null && g.Dungeon == null && g.Bf == null && (can || onMap) && Panels?.IsOpen != true
                && (w.Status == "live" || (w.Status == "dead" && onMap && (g.WbBoxesLeft(out bigLeft) > 0 || bigLeft)));
            if (wbBox == null)
            {
                if (!show) return;
                bool touch = Quality.Touch;
                wbBox = Box(8, "#140c08", 0.86f); Abs(wbBox, null, null); wbBox.pickingMode = PickingMode.Position;
                wbBox.style.left = Length.Percent(50); wbBox.style.translate = new Translate(Length.Percent(-50), 0); wbBox.style.width = touch ? 400 : 340;
                wbTitle = Lbl("", touch ? 16 : 14, "#ffd75a", true); wbBox.Add(wbTitle);
                wbInfo = Lbl("", touch ? 14 : 12, "#efe6d4"); wbInfo.style.marginTop = 2; wbBox.Add(wbInfo);
                wbBar = MkBar("#c8443a", touch ? 380 : 322, touch ? 14 : 12); wbBar.Pct = true; wbBar.El.style.marginTop = 4; wbBox.Add(wbBar.El);
                wbMe = Lbl("", touch ? 14 : 12, "#9ff0a8"); wbMe.style.marginTop = 3; wbBox.Add(wbMe);
                wbRow = Row(true); wbRow.style.justifyContent = Justify.Center; wbRow.style.marginTop = 4; wbRow.pickingMode = PickingMode.Position; wbBox.Add(wbRow);
                hud.Add(wbBox);
            }
            if (!show) { if (wbBox.style.display != DisplayStyle.None) wbBox.style.display = DisplayStyle.None; wbKey = null; return; }
            wbBox.style.display = DisplayStyle.Flex;
            // Dưới khung mục tiêu và hàng icon góc trên phải (hai phần đó tự đặt chỗ theo cỡ màn ở HudLayout); ảnh chụp điện thoại ngang
            // 25/12/2026 cho thấy đặt ngay dưới khung mục tiêu thì che chữ hàng icon
            var hb = hud.worldBound; float top = 8;
            if (tgtBox.resolvedStyle.display == DisplayStyle.Flex && tgtBox.worldBound.height > 0) top = Mathf.Max(top, tgtBox.worldBound.yMax - hb.y + 6);
            if (iconGrid != null && iconGrid.worldBound.height > 0) top = Mathf.Max(top, iconGrid.worldBound.yMax - hb.y + 6);
            if (!float.IsNaN(top)) wbBox.style.top = top;
            SetText(wbTitle, "Boss thế giới · " + w.Boss.Name);
            var body = onMap ? g.WbBody() : null; var p = g.Player;
            string key;
            if (w.Status == "live")
            {
                int left = (int)Math.Ceiling(g.WbLeft);
                SetText(wbInfo, $"{w.Boss.MapName} · còn {left / 60}:{left % 60:00} · võ công {WorldBoss.SectName(w.Sect)} · {Fmt.Num(g.WbCrowdHere())} người đang đánh");
                wbBar.El.style.display = DisplayStyle.Flex; wbBar.Set(body?.Hp ?? w.Hp, WorldBoss.HP);
                int rank = g.WbRank(out int total); string why = g.WbAutoWhy();
                SetText(wbMe, rank > 0 ? $"Đã tham gia: {Fmt.Short(g.WbMyDmg)} sát thương, hạng {Fmt.Num(rank)}/{Fmt.Num(total)}"
                    : why != null && why.StartsWith("Cấp") ? why : "Chưa gây sát thương lên boss, chưa mở được bảo rương.");
                wbMe.style.color = C(rank > 0 ? "#9ff0a8" : "#cdbfa6");
                bool near = body != null && WbDist(body.X, body.Y, p) < 30;
                key = "live:" + onMap + ":" + near + ":" + (why == null);
                if (key != wbKey)
                {
                    wbKey = key; wbRow.Clear();
                    if (!onMap && why == null) wbRow.Add(UiArt.Gold("Tới " + w.Boss.MapName, () => g.Travel(w.Boss.Map), 30, 13));
                    if (near) wbRow.Add(UiArt.Gold("Đánh boss", () => { var b = g.WbBody(); if (b != null) g.Attack(b.Id); }, 30, 13));
                }
            }
            else
            {
                int n = g.WbBoxesLeft(out bigLeft);
                SetText(wbInfo, $"Đã bị {w.Killer} hạ · còn {Fmt.Num(n)} {WorldBoss.BOX_MOB.Name}" + (bigLeft ? ", " + WorldBoss.BIG_MOB.Name : ""));
                wbBar.El.style.display = DisplayStyle.None;
                var want = g.WbWant(); string name = want == null ? null : want.Big ? WorldBoss.BIG_MOB.Name : WorldBoss.BOX_MOB.Name;
                bool reach = want != null && want.ActorId != 0 && WbDist(want.X, want.Y, p) <= WorldBoss.OPEN_R;
                string me = w.Chan != null ? $"Đang mở {WorldBoss.BIG_MOB.Name}, giữ yên {Math.Ceiling(w.ChanLeft)} giây."
                    : want != null ? (reach ? "Đứng cạnh " + name + ", mở được." : "Còn " + name + " mở được.")
                    : !g.WbJoined ? "Chỉ người đã đánh boss mới mở được bảo rương." : "Đã nhận đủ phần bảo rương của đợt này.";
                SetText(wbMe, me); wbMe.style.color = C(want != null || w.Chan != null ? "#9ff0a8" : "#cdbfa6");
                key = "dead:" + (w.Chan != null) + ":" + (want == null ? "-" : want.Big + ":" + reach);
                if (key != wbKey)
                {
                    wbKey = key; wbRow.Clear();
                    if (w.Chan == null && want != null)
                    {
                        // Bấm lúc nào thì lấy hộp nên mở lúc đó (hộp vừa chọn có thể đã bị người khác lấy)
                        if (reach) wbRow.Add(UiArt.Gold("Mở " + name, () => { var x = g.WbWant(); if (x != null && x.ActorId != 0) g.WbOpen(x.ActorId); }, 30, 13));
                        else wbRow.Add(UiArt.Gold("Tới " + name, () => { var x = g.WbWant(); if (x != null) g.MoveTo(x.X, x.Y); }, 30, 13));
                    }
                }
            }
            wbRow.style.display = wbRow.childCount > 0 ? DisplayStyle.Flex : DisplayStyle.None;
        }

        static double WbDist(double x, double y, Actor b) => Math.Sqrt((x - b.X) * (x - b.X) + (y - b.Y) * (y - b.Y));
    }
}
