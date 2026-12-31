using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Tab lớn Tổ đội của bảng Thế Giới (chủ dự án 31/12/2026: bảng theo dõi ở màn ngoài ẩn hẳn, tab Tổ đội của nó chuyển vào đây, nội dung như
    /// HudParty): mỗi đồng đội một hàng (ô phái, tên, cấp, thanh máu), người gục thì mờ kèm giây còn lại tới lúc dậy; dưới là nút chế độ đội (Đi
    /// theo, Đứng canh) và Quản lý; chưa có đội thì một câu và nút Lập đội. Dựng lại khi đội đổi người hay đổi chế độ, mỗi khung chỉ cập nhật
    /// thanh máu và người gục. Chỉ đọc state đội của Game; đổi chế độ bằng lệnh công khai Game.SetPartyMode
    /// </summary>
    public sealed partial class QuestsPanel
    {
        sealed class TdRow { public Actor A; public VisualElement Row, Bar; public Label Name; public int Sec = -2; }
        readonly List<TdRow> tdRows = new List<TdRow>();
        string tdKey;

        /// <summary>Đồng đội đang hiện: chiến trường chỉ tổ đội chiến trường (Game.BfParty), ngoài ra đồng đội thường (như HudParty)</summary>
        static List<Actor> TdAllies(Game g) => g.Bf != null ? g.BfParty() : g.Allies;
        /// <summary>Khóa dựng lại: chế độ đội và id đồng đội theo thứ tự</summary>
        static string TdKeyOf(Game g)
        {
            var sb = new System.Text.StringBuilder(g.PartyMode ?? "");
            var al = TdAllies(g); if (al != null) foreach (var a in al) sb.Append(',').Append(a.Id);
            return sb.ToString();
        }
        /// <summary>Tên tab lớn: "Tổ đội n" khi có đội (n tính cả người chơi), như tab ở bảng theo dõi cũ</summary>
        static string TdTabName(Game g) { int n = TdAllies(g)?.Count ?? 0; return n > 0 ? $"Tổ đội {Fmt.Num(n + 1)}" : "Tổ đội"; }

        void ToDoi(Game g, VisualElement content)
        {
            tdRows.Clear(); tdKey = TdKeyOf(g);
            var al = TdAllies(g); int n = al?.Count ?? 0;
            var box = GearUi.El(); box.style.flexGrow = 1; box.style.flexShrink = 1; box.style.minHeight = 0;
            box.style.paddingLeft = box.style.paddingRight = d.Pad + 4; box.style.paddingTop = d.Pad; box.style.paddingBottom = d.Pad;
            var head = Lbl(n > 0 ? $"Tổ đội {Fmt.Num(n + 1)} người" : "Chưa có tổ đội", d.FDet, "#f3dfae", true); head.style.marginBottom = 8; head.style.flexShrink = 0; box.Add(head);
            if (n == 0)
            {
                var say = Lbl("Một mình một ngựa, không ai chia đồ, cũng không ai kéo dậy.", d.FText, Theme.TX2); say.style.whiteSpace = WhiteSpace.Normal; say.style.marginBottom = 12; box.Add(say);
                var mk = UiArt.Gold("Lập đội", () => ChatPanel.OpenParty(Host, PartyPanel.T_QUICK), d.BtnH, d.FBtn); mk.style.width = d.BtnW; mk.style.alignSelf = Align.FlexStart; box.Add(mk);
                content.Add(box); return;
            }
            var sc = Ui.Scroll(); sc.style.flexGrow = 1; sc.style.flexShrink = 1; sc.style.minHeight = 0; box.Add(sc);
            foreach (var a in al) { var r = TdMake(g, a); sc.Add(r.Row); tdRows.Add(r); }
            var btns = Row(); btns.style.marginTop = 10; btns.style.flexShrink = 0;
            bool hold = g.PartyMode == "hold";
            var mode = Btn(hold ? "Đứng canh" : "Đi theo", () => { g.SetPartyMode(g.PartyMode == "hold" ? "follow" : "hold"); Host.Refresh(); }, "#1c120c", d.FBtn);
            mode.style.height = d.BtnH; mode.style.flexGrow = 1; mode.style.flexBasis = 0; mode.style.marginLeft = 0; mode.style.marginRight = 8; btns.Add(mode);
            var mg = UiArt.Gold("Quản lý", () => ChatPanel.OpenParty(Host, PartyPanel.T_TEAM), d.BtnH, d.FBtn); mg.style.flexGrow = 1; mg.style.flexBasis = 0; btns.Add(mg);
            box.Add(btns);
            content.Add(box);
            TdFrame(g);
        }

        /// <summary>Một hàng đồng đội: ô chữ tắt phái trên nền màu phái, tên và thanh máu, cấp bên phải</summary>
        TdRow TdMake(Game g, Actor a)
        {
            string sect = g.AllyChar(a)?.Sect ?? g.AllyDef(a)?.Sect;
            var r = new TdRow { A = a, Row = Row() };
            var row = r.Row; row.style.minHeight = d.Row; row.style.flexShrink = 0; row.style.marginBottom = d.RowGap; row.style.paddingLeft = row.style.paddingRight = 10;
            row.style.backgroundColor = Theme.Col(ROW_BG); GearUi.Bd(row, Theme.Col(ROW_BD)); Radius(row, 2);
            float bs = sheet ? 26 : 32;
            var badge = GearUi.El(); badge.style.width = badge.style.height = bs; badge.style.flexShrink = 0; badge.style.backgroundColor = Theme.Col(PartyBadge.Hex(sect)); Radius(badge, 3);
            badge.style.alignItems = Align.Center; badge.style.justifyContent = Justify.Center;
            badge.Add(Lbl(PartyBadge.Abbr(sect), Mathf.RoundToInt(bs * 0.42f), "#ffffff", true)); row.Add(badge);
            var col = GearUi.El(); col.style.flexGrow = 1; col.style.flexShrink = 1; col.style.minWidth = 0; col.style.marginLeft = 10; col.style.marginRight = 10;
            r.Name = Lbl(a.Name, d.FName, "#8ff0d0", true); r.Name.style.whiteSpace = WhiteSpace.NoWrap; r.Name.style.overflow = Overflow.Hidden; r.Name.style.textOverflow = TextOverflow.Ellipsis; col.Add(r.Name);
            var track = GearUi.El(); track.style.height = 5; track.style.marginTop = 4; track.style.backgroundColor = Theme.Col("#3a1410"); Radius(track, 2);
            r.Bar = GearUi.El(); r.Bar.style.height = Length.Percent(100); r.Bar.style.backgroundColor = Theme.Col("#d84a3a"); Radius(r.Bar, 2); track.Add(r.Bar); col.Add(track);
            row.Add(col);
            var lv = Lbl("Cấp " + Fmt.Num(a.Lvl), d.FSmall, Theme.TX2); lv.style.flexShrink = 0; lv.style.whiteSpace = WhiteSpace.NoWrap; row.Add(lv);
            return r;
        }

        /// <summary>Mỗi khung khi đang xem tab Tổ đội: đội đổi người hay chế độ thì dựng lại; còn lại chỉ cập nhật thanh máu, người gục và giây còn lại</summary>
        void TdFrame(Game g)
        {
            if (Tab != T_TD || tdKey == null) return;
            if (TdKeyOf(g) != tdKey) { tdKey = null; Host.Refresh(); return; }
            foreach (var r in tdRows)
            {
                var a = r.A; float f = a.St.HpMax > 0 ? Mathf.Clamp01((float)(a.Hp / a.St.HpMax)) : 0;
                r.Bar.style.width = Length.Percent(f * 100);
                bool down = a.Hp <= 0; int sec = down ? Mathf.CeilToInt((float)g.AllyDownLeft(a)) : -1;
                if (sec == r.Sec) continue;
                r.Sec = sec; r.Row.style.opacity = down ? 0.55f : 1;
                r.Name.text = down ? $"Gục, {Fmt.Num(Math.Max(0, sec))} giây nữa dậy" : a.Name;
                r.Name.style.color = Theme.Col(down ? "#d8c8a8" : "#8ff0d0");
            }
        }
    }
}
