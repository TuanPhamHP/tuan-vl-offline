using System;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine.UIElements;
using LacKiem.Runtime.UI;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Khung Boss Hoàng Kim (Sim/Game.HoangKim.cs): khung nhỏ giữa trên màn hình như khung boss sư môn, chỉ hiện khi người chơi đứng ở map của đợt
    /// có boss còn sống hay còn rương. Lúc boss sống hiện tên, giờ còn lại, thanh máu; luôn hiện số Bảo rương, Đại Bảo Rương còn và giờ chờ mở
    /// tiếp (60 giây mỗi loại), nút mở rương gần nhất hay chạy tới rương mở được. Chỉ đọc state, bấm nút là gọi lệnh của Game.
    /// </summary>
    public sealed partial class Hud
    {
        VisualElement hkBox, hkRow; Label hkTitle, hkInfo, hkMe; Bar hkBar; string hkKey;

        void HoangKimFrame(Game g)
        {
            var w = g?.Hk;
            bool show = w != null && g.Testing == null && g.Duel == null && g.Dungeon == null && g.Bf == null && Panels?.IsOpen != true && g.Map.Def.Id == w.Map
                && (w.Live || g.HkBoxesLeft(true) + g.HkBoxesLeft(false) > 0);
            if (hkBox == null)
            {
                if (!show) return;
                bool touch = Quality.Touch;
                hkBox = Box(8, "#14100a", 0.86f); Abs(hkBox, null, null); hkBox.pickingMode = PickingMode.Position;
                hkBox.style.left = Length.Percent(50); hkBox.style.translate = new Translate(Length.Percent(-50), 0); hkBox.style.width = touch ? 400 : 340;
                hkTitle = Lbl("", touch ? 16 : 14, "#ffd75a", true); hkBox.Add(hkTitle);
                hkInfo = Lbl("", touch ? 14 : 12, "#efe6d4"); hkInfo.style.marginTop = 2; hkBox.Add(hkInfo);
                hkBar = MkBar("#c8443a", touch ? 380 : 322, touch ? 14 : 12); hkBar.Pct = true; hkBar.El.style.marginTop = 4; hkBox.Add(hkBar.El);
                hkMe = Lbl("", touch ? 14 : 12, "#9ff0a8"); hkMe.style.marginTop = 3; hkBox.Add(hkMe);
                hkRow = Row(true); hkRow.style.justifyContent = Justify.Center; hkRow.style.marginTop = 4; hkRow.pickingMode = PickingMode.Position; hkBox.Add(hkRow);
                HudAdd(hkBox);
            }
            if (!show) { if (hkBox.style.display != DisplayStyle.None) hkBox.style.display = DisplayStyle.None; hkKey = null; return; }
            hkBox.style.display = DisplayStyle.Flex;
            var p = g.Player; int na = g.HkBoxesLeft(false), nb = g.HkBoxesLeft(true);
            SetText(hkTitle, "Boss Đại Hoàng Kim · " + w.Boss.Name);
            if (w.Live)
            {
                int left = (int)Math.Ceiling(g.HkLeft);
                SetText(hkInfo, $"{HoangKim.MapName(w.Spot)} · còn {left / 60}:{left % 60:00}");
                var body = g.HkBody(); hkBar.El.style.display = DisplayStyle.Flex; hkBar.Set(body?.Hp ?? w.Hp, HoangKim.HP);
            }
            else
            {
                SetText(hkInfo, w.Status == "dead" ? $"Đã bị {w.Killer} hạ" : "Đã bỏ đi");
                hkBar.El.style.display = DisplayStyle.None;
            }
            // Rương: số còn, giờ chờ mở tiếp; chưa đủ cấp 80 đã vào phái thì báo lý do
            string lr = g.C.Lvl < HoangKim.MIN_LVL || g.C.Sect == "tanthu" ? $"Cấp {Fmt.Num(HoangKim.MIN_LVL)} đã vào phái mới mở được rương." : null;
            double ca = g.HkCd(false), cb = g.HkCd(true);
            string me = lr ?? (na + nb == 0 ? "Đánh tụt mỗi 20% sinh lực thì 40 Bảo rương rơi quanh chỗ ra."
                : $"Bảo rương {Fmt.Num(na)}{(ca > 0 ? $" (chờ {Math.Ceiling(ca)} giây)" : "")} · Đại Bảo Rương {Fmt.Num(nb)}{(cb > 0 ? $" (chờ {Math.Ceiling(cb)} giây)" : "")}");
            SetText(hkMe, me); hkMe.style.color = C(lr == null ? "#9ff0a8" : "#cdbfa6");
            var near = g.HkNearBox(); bool canNear = near != null && g.HkOpenWhy(near.Id) == null; var want = g.HkWant();
            var bd = w.Live ? g.HkBody() : null; bool nearBoss = bd != null && WbDist(bd.X, bd.Y, p) < 30;
            string key = (w.Live ? "l" : "d") + canNear + (want != null) + nearBoss;
            if (key != hkKey)
            {
                hkKey = key; hkRow.Clear();
                if (canNear) hkRow.Add(UiArt.Gold("Mở " + near.Name, () => { var x = g.HkNearBox(); if (x != null) g.HkOpen(x.Id); }, 30, 13));
                else if (want != null) hkRow.Add(UiArt.Gold("Tới " + (want.Big ? HoangKim.BIG_MOB.Name : HoangKim.BOX_MOB.Name), () => { var x = g.HkWant(); if (x != null) g.MoveTo(x.X, x.Y); }, 30, 13));
                else if (nearBoss) hkRow.Add(UiArt.Gold("Đánh " + w.Boss.Name, () => { var b = g.HkBody(); if (b != null) g.Attack(b.Id); }, 30, 13));
            }
            hkRow.style.display = hkRow.childCount > 0 ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }
}
