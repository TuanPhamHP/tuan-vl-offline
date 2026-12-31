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
    /// Chạm tiêu đề có mũi tên để thu khung về một dòng hay mở lại như bảng chiến trường (chủ dự án báo 31/12/2026: khung che giữa màn hình,
    /// không thu gọn được); nhớ lựa chọn trong PlayerPrefs, màn cảm ứng mặc định thu gọn [Đ].
    /// </summary>
    public sealed partial class Hud
    {
        VisualElement hkBox, hkRow; Label hkTitle, hkInfo, hkMe; Bar hkBar; string hkKey; HudIcon hkArrow;

        bool? hkOpen;
        const string PREF_HK = "lk_hk_open";
        /// <summary>Khung Boss Hoàng Kim đang mở đủ (false là thu về một dòng)</summary>
        bool HkOpenUi
        {
            get
            {
                if (hkOpen == null) { try { hkOpen = UnityEngine.PlayerPrefs.GetInt(PREF_HK, Quality.Touch ? 0 : 1) != 0; } catch (Exception) { hkOpen = !Quality.Touch; } }
                return hkOpen.Value;
            }
        }
        void HkToggle()
        {
            hkOpen = !HkOpenUi; hkKey = null;
            try { UnityEngine.PlayerPrefs.SetInt(PREF_HK, hkOpen.Value ? 1 : 0); UnityEngine.PlayerPrefs.Save(); } catch (Exception) { }
        }
        /// <summary>Áp trạng thái thu, mở cho khung: thu thì chỉ còn dòng tiêu đề ngắn short và mũi tên xuống, mở thì đủ các dòng và mũi tên lên</summary>
        void HkFold(string full, string shortLine)
        {
            bool open = HkOpenUi; bool touch = Quality.Touch;
            SetText(hkTitle, open ? full : shortLine);
            // Mở thì khung rộng cố định, tên boss dài xuống dòng thay vì tràn ra ngoài đè mũi tên; thu thì khung ôm vừa một dòng
            hkTitle.style.whiteSpace = open ? WhiteSpace.Normal : WhiteSpace.NoWrap;
            hkArrow.Kind = open ? "up" : "down";
            hkBox.style.width = open ? new StyleLength(touch ? 400 : 340) : new StyleLength(StyleKeyword.Auto);
            if (open) return;
            hkInfo.style.display = DisplayStyle.None; hkBar.El.style.display = DisplayStyle.None; hkMe.style.display = DisplayStyle.None; hkRow.style.display = DisplayStyle.None;
        }
        static string Mmss(int s) => $"{s / 60}:{s % 60:00}";
        /// <summary>Chỉ cho công cụ chụp: đặt khung thu (false) hay mở (true), không ghi lựa chọn</summary>
        public void DevHk(bool open) { hkOpen = open; hkKey = null; }

        void HoangKimFrame(Game g)
        {
            var w = g?.Hk;
            bool show = w != null && g.Testing == null && g.Duel == null && g.Dungeon == null && g.Bf == null && Panels?.IsOpen != true && g.Map.Def.Id == w.Map
                && (w.Live || g.HkBoxesLeft(true) + g.HkBoxesLeft(false) > 0);
            // Không có đợt Boss Hoàng Kim ở map này thì khung hiện hào kiệt, rương người chơi gọi bằng tín vật, Xuyên Vân Tiễn (Game.HoangKimGoi.cs)
            var hg = !show && g != null && g.Testing == null && g.Duel == null && g.Dungeon == null && g.Bf == null && Panels?.IsOpen != true ? g.HgHere() : null;
            if (hg != null) show = true;
            if (hkBox == null)
            {
                if (!show) return;
                bool touch = Quality.Touch;
                hkBox = Box(8, "#14100a", 0.86f); Abs(hkBox, null, null); hkBox.pickingMode = PickingMode.Position;
                hkBox.style.left = Length.Percent(50); hkBox.style.translate = new Translate(Length.Percent(-50), 0); hkBox.style.width = touch ? 400 : 340;
                // Tiêu đề chạm được (thu, mở) kèm mũi tên như bảng chiến trường
                var head = El(true); head.style.flexDirection = FlexDirection.Row; head.style.alignItems = Align.Center; head.pickingMode = PickingMode.Position;
                hkTitle = Lbl("", touch ? 16 : 14, "#ffd75a", true); hkTitle.style.flexGrow = 1; hkTitle.style.flexShrink = 1; hkTitle.style.minWidth = 0; hkTitle.style.whiteSpace = WhiteSpace.NoWrap; head.Add(hkTitle);
                hkArrow = new HudIcon("up"); hkArrow.style.width = 14; hkArrow.style.height = 14; hkArrow.style.flexShrink = 0; hkArrow.style.marginLeft = 6; hkArrow.Paint(C("#ffd75a"), C("#ffd75a")); head.Add(hkArrow);
                head.AddManipulator(new Clickable(HkToggle)); hkBox.Add(head);
                hkInfo = Lbl("", touch ? 14 : 12, "#efe6d4"); hkInfo.style.marginTop = 2; hkBox.Add(hkInfo);
                hkBar = MkBar("#c8443a", touch ? 380 : 322, touch ? 14 : 12); hkBar.Pct = true; hkBar.El.style.marginTop = 4; hkBox.Add(hkBar.El);
                hkMe = Lbl("", touch ? 14 : 12, "#9ff0a8"); hkMe.style.marginTop = 3; hkBox.Add(hkMe);
                hkRow = Row(true); hkRow.style.justifyContent = Justify.Center; hkRow.style.marginTop = 4; hkRow.pickingMode = PickingMode.Position; hkBox.Add(hkRow);
                HudAdd(hkBox);
            }
            if (!show) { if (hkBox.style.display != DisplayStyle.None) hkBox.style.display = DisplayStyle.None; hkKey = null; return; }
            hkBox.style.display = DisplayStyle.Flex;
            hkInfo.style.display = DisplayStyle.Flex; hkMe.style.display = DisplayStyle.Flex;
            if (hg != null) { HgFrame(g, hg); return; }
            var p = g.Player; int na = g.HkBoxesLeft(false), nb = g.HkBoxesLeft(true);
            string shortLine;
            if (w.Live)
            {
                int left = (int)Math.Ceiling(g.HkLeft);
                SetText(hkInfo, $"{HoangKim.MapName(w.Spot)} · còn {Mmss(left)}");
                var body = g.HkBody(); double hp = body?.Hp ?? w.Hp; hkBar.El.style.display = DisplayStyle.Flex; hkBar.Set(hp, HoangKim.HP);
                shortLine = $"Đại Hoàng Kim · {w.Boss.Name} {Math.Ceiling(hp / HoangKim.HP * 100)}% · {Mmss(left)}";
            }
            else
            {
                SetText(hkInfo, w.Status == "dead" ? $"Đã bị {w.Killer} hạ" : "Đã bỏ đi");
                hkBar.El.style.display = DisplayStyle.None;
                shortLine = $"Đại Hoàng Kim · còn {Fmt.Num(na + nb)} rương";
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
            HkFold("Boss Đại Hoàng Kim · " + w.Boss.Name, shortLine);
        }

        /// <summary>Khung hào kiệt Lương Sơn người chơi gọi ra: tên, giờ còn, thanh máu; hay rương của người gọi với nút mở, nút tới</summary>
        void HgFrame(Game g, HgSummon s)
        {
            var p = g.Player; int left = (int)Math.Ceiling(g.HgLeft(s));
            string full = s.Boss != null ? (s.Mid ? "Boss Trung · " : "Tiểu Boss · ") + s.Name : s.Name;
            if (s.Boss != null)
            {
                SetText(hkInfo, $"Còn {Mmss(left)}");
                hkBar.El.style.display = DisplayStyle.Flex; hkBar.Set(g.HgBody(s)?.Hp ?? s.Hp, g.HgHpMax(s));
                SetText(hkMe, "Hạ hào kiệt thì rương của các hạ rơi ngay chỗ đứng."); hkMe.style.color = C("#9ff0a8");
            }
            else
            {
                SetText(hkInfo, $"Còn {Mmss(left)}"); hkBar.El.style.display = DisplayStyle.None;
                var why = g.HgOpenWhy(s.ActorId); SetText(hkMe, why ?? "Mở được."); hkMe.style.color = C(why == null ? "#9ff0a8" : "#cdbfa6");
            }
            var near = g.HgNearBox(); bool canNear = near != null && g.HgOpenWhy(near.Id) == null;
            var bd = s.Boss != null ? g.HgBody(s) : null; bool nearBoss = bd != null && WbDist(bd.X, bd.Y, p) < 30;
            string key = "hg" + s.Name + canNear + nearBoss + (s.Boss == null);
            if (key != hkKey)
            {
                hkKey = key; hkRow.Clear();
                if (canNear) hkRow.Add(UiArt.Gold("Mở " + near.Name, () => { var x = g.HgNearBox(); if (x != null) g.HgOpen(x.Id); }, 30, 13));
                else if (s.Boss == null) hkRow.Add(UiArt.Gold("Tới " + s.Name, () => g.MoveTo(s.X, s.Y), 30, 13));
                else if (nearBoss) hkRow.Add(UiArt.Gold("Đánh " + s.Name, () => { var b = g.HgBody(s); if (b != null) g.Attack(b.Id); }, 30, 13));
            }
            hkRow.style.display = hkRow.childCount > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            HkFold(full, full + " · " + Mmss(left));
        }
    }
}
