using System;
using System.Collections.Generic;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using LacKiem.Runtime.UI;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Tổ đội trong bảng theo dõi (docs/thiet-ke/giao-dien/to-doi.md mục 2, thay hàng thẻ nổi cũ đè lên thanh máu, mục tiêu, bảng nhiệm vụ).
    /// Tab "Tổ đội {n}": mỗi đồng đội một hàng (ô phái, tên, cấp, thanh máu mảnh), người gục thì mờ kèm giây còn lại tới lúc dậy; dưới cùng nút
    /// chế độ đội (Đi theo, Đứng canh) và nút vàng Quản lý. Chưa có đội thì một câu và nút Lập đội. Ở tab Nhiệm vụ, Truy nã và khi bảng thu gọn:
    /// dải ô phái kèm vạch máu, chạm là sang tab Tổ đội. Chỉ đọc state đội của Game; dựng lại khi đội đổi người, mỗi khung chỉ cập nhật máu.
    /// </summary>
    public sealed partial class Hud
    {
        VisualElement partyBody, partyStrip, partyList, partyEmpty, partyBtns; Button partyMode, partyEmptyBtn, partyManage;
        string partyKey, partyModeShown; int partyCount, partyTabN = -1;
        sealed class PartyRow { public VisualElement Row, Bar, Cell, CellBar; public Label Name, Lvl; public int Sec = -2; public string Nm; }
        readonly List<PartyRow> partyRows = new List<PartyRow>();
        /// <summary>Số đo theo điểm CSS (đặt ở PartyLayout theo hướng màn): hàng, ô phái, chữ</summary>
        float pRowH = 24, pBadge = 18, pName = 12, pCellW = 20;

        /// <summary>Màu và chữ tắt phái (to-doi.md mục 6; tạm giữ ở đây tới khi có PartyBadge của bảng Tổ Đội)</summary>
        static readonly Dictionary<string, (string tag, string hex)> SECT_TAG = new Dictionary<string, (string, string)>
        {
            ["thieulam"] = ("TL", "#c8782a"), ["vodang"] = ("VĐ", "#8d8a78"), ["ngami"] = ("NM", "#c4708c"), ["duongmon"] = ("ĐM", "#3d7d6e"), ["ngudoc"] = ("NĐ", "#7a4bb0"),
            ["caibang"] = ("CB", "#8a6a3c"), ["duonggia"] = ("DG", "#a8322a"), ["conlon"] = ("CL", "#7f98b8"), ["minhgiao"] = ("MG", "#c25a20"), ["thuyyen"] = ("TY", "#5fae7c"),
        };
        static (string tag, string hex) SectTag(string sect) => sect != null && SECT_TAG.TryGetValue(sect, out var v) ? v : ("TT", "#8a7a62");

        /// <summary>Dựng thân tab Tổ đội (vào questBody) và dải thu gọn (đặt ở đáy questBox); BuildCorners gọi một lần</summary>
        void BuildParty()
        {
            partyBody = El(); partyBody.style.display = DisplayStyle.None;
            partyList = El(); partyBody.Add(partyList);
            partyEmpty = El(); partyEmpty.style.alignItems = Align.FlexStart;
            var say = Ui.UseBold(Lbl("Một mình một ngựa, không ai chia đồ, cũng không ai kéo dậy.", 13, "#fff3d6")); say.style.whiteSpace = WhiteSpace.Normal; partyEmpty.Add(say);
            partyEmptyBtn = UiArt.Gold("Lập đội", () => OpenParty(2), 24, 12); partyEmptyBtn.style.marginTop = 4; partyEmpty.Add(partyEmptyBtn);
            partyBody.Add(partyEmpty);
            partyBtns = El(); partyBtns.style.flexDirection = FlexDirection.Row; partyBtns.style.alignItems = Align.Center; partyBtns.style.marginTop = 3;
            partyMode = Btn("Đi theo", () => PartyModeToggle(), "#1c120c", 12);
            partyMode.style.flexGrow = 1; partyMode.style.flexBasis = 0; partyMode.style.marginLeft = 0; partyMode.style.marginRight = 4; partyMode.style.paddingTop = partyMode.style.paddingBottom = 0;
            partyBtns.Add(partyMode);
            partyManage = UiArt.Gold("Quản lý", () => OpenParty(0), 24, 12); partyManage.style.flexGrow = 1; partyManage.style.flexBasis = 0; partyManage.style.marginLeft = partyManage.style.marginRight = 0;
            partyBtns.Add(partyManage);
            partyBody.Add(partyBtns);
            questBody.Add(partyBody);
            // Dải thu gọn: chạm là mở bảng ở tab Tổ đội
            partyStrip = El(true); partyStrip.style.flexDirection = FlexDirection.Row; partyStrip.style.flexWrap = Wrap.Wrap; partyStrip.style.display = DisplayStyle.None;
            partyStrip.AddManipulator(new Clickable(() => { questTab = 2; questOpen = true; QuestShow(); }));
        }

        /// <summary>Cỡ hàng, ô phái, chữ theo hướng màn (Layout gọi); đổi cỡ thì dựng lại hàng ở khung sau</summary>
        void PartyLayout(bool tall, bool touch)
        {
            if (partyBody == null) return;
            float k = touch ? 1 : 1.1f;
            pRowH = P(24 * k); pBadge = P(18 * k); pName = P(12 * k); pCellW = P(20 * k);
            float bh = P(24);
            foreach (var b in new[] { partyMode, partyManage, partyEmptyBtn }) { b.style.height = bh; b.style.minHeight = bh; b.style.fontSize = P(11.5f); }
            partyStrip.style.marginTop = P(3);
            partyKey = null;
        }

        /// <summary>Đổi chế độ đội Đi theo, Đứng canh bằng lệnh của Game (như gõ lệnh trong chat)</summary>
        void PartyModeToggle()
        {
            var g = app?.G; if (g == null) return;
            g.Chat(g.PartyMode == "follow" ? "đứng yên" : "theo tôi");
        }

        /// <summary>
        /// Mở bảng Tổ Đội ở tab cho trước (0 Đội của tôi, 1 Mời người, 2 Lập nhanh). Bảng chưa có trong bản này thì mở bảng Trò Chuyện, chỗ có
        /// lệnh nhanh Lập đội như trước
        /// </summary>
        void OpenParty(int tab)
        {
            if (Panels == null) return;
            if (!Panels.Has("party")) { OpenChat(); return; }
            var t = Type.GetType("LacKiem.Runtime.UI.PartyPanel");
            t?.GetField("Want", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)?.SetValue(null, tab);
            Panels.Open("party");
        }

        void PartyFrame(Game g)
        {
            if (partyBody == null) return;
            // Chiến trường: 19 bot phe mình không phải tổ đội, không hiện ở đây (bảng điểm chiến trường làm riêng)
            var al = g?.Bf != null ? null : g?.Allies;
            int n = al?.Count ?? 0;
            var key = new System.Text.StringBuilder();
            if (al != null) foreach (var a in al) key.Append(a.Id).Append(',');
            var k = key.ToString();
            if (k != partyKey)
            {
                partyKey = k; partyCount = n; partyList.Clear(); partyStrip.Clear(); partyRows.Clear();
                partyEmpty.style.display = n == 0 ? DisplayStyle.Flex : DisplayStyle.None;
                partyBtns.style.display = n > 0 ? DisplayStyle.Flex : DisplayStyle.None;
                if (al != null) foreach (var a in al) partyRows.Add(PartyMake(g, a));
                QuestShow();
            }
            if (n + 1 != partyTabN)
            {
                partyTabN = n + 1;
                var l = questTabs.Count > 2 ? questTabs[2].Q<Label>() : null; if (l != null) l.text = n > 0 ? $"Tổ đội {Fmt.Num(n + 1)}" : "Tổ đội";
            }
            if (al == null) return;
            if (g.PartyMode != partyModeShown) { partyModeShown = g.PartyMode; partyMode.text = g.PartyMode == "hold" ? "Đứng canh" : "Đi theo"; }
            for (int i = 0; i < al.Count && i < partyRows.Count; i++)
            {
                var a = al[i]; var r = partyRows[i];
                float f = a.St.HpMax > 0 ? Mathf.Clamp01((float)(a.Hp / a.St.HpMax)) : 0;
                r.Bar.style.width = Length.Percent(f * 100); r.CellBar.style.width = Length.Percent(f * 100);
                bool down = a.Hp <= 0;
                int sec = down ? Mathf.CeilToInt((float)g.AllyDownLeft(a)) : -1;
                if (sec != r.Sec || r.Nm != a.Name)
                {
                    r.Sec = sec; r.Nm = a.Name;
                    r.Row.style.opacity = down ? 0.55f : 1; r.Cell.style.opacity = down ? 0.45f : 1;
                    r.Name.text = down ? $"Gục, {Fmt.Num(Math.Max(0, sec))} giây nữa dậy" : a.Name;
                    r.Name.style.color = C(down ? "#d8c8a8" : "#8ff0d0");
                }
            }
        }

        /// <summary>Một hàng đồng đội ở tab Tổ đội và một ô ở dải thu gọn</summary>
        PartyRow PartyMake(Game g, LacKiem.Core.Actor a)
        {
            var c = g.AllyChar(a); var (tag, hex) = SectTag(c?.Sect ?? g.AllyDef(a)?.Sect);
            var r = new PartyRow { Row = El() };
            r.Row.style.flexDirection = FlexDirection.Row; r.Row.style.alignItems = Align.Center; r.Row.style.height = pRowH;
            var badge = El(); Size(badge, pBadge, pBadge); badge.style.flexShrink = 0; badge.style.backgroundColor = C(hex); Round(badge, P(3));
            badge.style.alignItems = Align.Center; badge.style.justifyContent = Justify.Center;
            var bt = Lbl(tag, 9, "#ffffff", true); bt.style.fontSize = pBadge * 0.5f; badge.Add(bt); r.Row.Add(badge);
            var col = El(); col.style.flexGrow = 1; col.style.flexShrink = 1; col.style.minWidth = 0; col.style.marginLeft = P(5); col.style.marginRight = P(4);
            r.Name = Lbl(a.Name, 12, "#8ff0d0", true); r.Name.style.fontSize = pName;
            r.Name.style.whiteSpace = WhiteSpace.NoWrap; r.Name.style.overflow = Overflow.Hidden; r.Name.style.textOverflow = TextOverflow.Ellipsis; col.Add(r.Name);
            var track = El(); track.style.height = P(3); track.style.marginTop = P(1); track.style.backgroundColor = C("#3a1410"); Round(track, P(1.5f));
            r.Bar = El(); r.Bar.style.height = Length.Percent(100); r.Bar.style.backgroundColor = C("#d84a3a"); Round(r.Bar, P(1.5f)); track.Add(r.Bar); col.Add(track);
            r.Row.Add(col);
            r.Lvl = Ui.UseDisp(Lbl(Fmt.Num(a.Lvl), 11, "#d8c8a8")); r.Lvl.style.fontSize = pName * 0.92f; r.Lvl.style.flexShrink = 0; r.Row.Add(r.Lvl);
            partyList.Add(r.Row);
            // Ô ở dải thu gọn: chữ tắt phái trên nền màu phái, vạch máu 3 bên dưới
            var cell = r.Cell = El(); cell.style.width = pCellW; cell.style.marginRight = P(3); cell.style.marginBottom = P(2);
            var cb = El(); cb.style.height = pCellW * 0.72f; cb.style.backgroundColor = C(hex); Round(cb, P(2)); cb.style.alignItems = Align.Center; cb.style.justifyContent = Justify.Center;
            var ct = Lbl(tag, 8, "#ffffff", true); ct.style.fontSize = pCellW * 0.42f; cb.Add(ct); cell.Add(cb);
            var ctr = El(); ctr.style.height = P(3); ctr.style.marginTop = P(1); ctr.style.backgroundColor = C("#3a1410");
            r.CellBar = El(); r.CellBar.style.height = Length.Percent(100); r.CellBar.style.backgroundColor = C("#d84a3a"); ctr.Add(r.CellBar); cell.Add(ctr);
            partyStrip.Add(cell);
            return r;
        }
    }
}
