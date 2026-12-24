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
    /// Khung tổ đội (chủ dự án 22/12/2026): hàng thẻ đồng đội bot ở mép trên, cạnh thanh máu người chơi. Mỗi thẻ ghi tên, cấp, phái và thanh
    /// máu; gục thì thẻ mờ kèm giây còn lại tới lúc đứng dậy. Dựng lại khi đội đổi người, mỗi khung chỉ cập nhật thanh máu.
    /// </summary>
    public sealed partial class Hud
    {
        VisualElement partyBox; string partyKey;
        readonly List<(VisualElement card, VisualElement bar, Label name)> partyCards = new List<(VisualElement, VisualElement, Label)>();

        void PartyFrame(Game g)
        {
            if (partyBox == null)
            {
                partyBox = new VisualElement { pickingMode = PickingMode.Ignore }; Abs(partyBox, null, null);
                partyBox.style.left = Length.Percent(26); partyBox.style.top = 8; partyBox.style.flexDirection = FlexDirection.Row; partyBox.style.flexWrap = Wrap.Wrap;
                partyBox.style.maxWidth = Length.Percent(34);
                hud.Add(partyBox);
            }
            // Chiến trường: 19 bot phe mình không phải tổ đội, không hiện khung thẻ (bảng điểm chiến trường làm ở vòng 4)
            var al = g?.Bf != null ? null : g?.Allies;
            var key = new System.Text.StringBuilder();
            if (al != null) foreach (var a in al) key.Append(a.Id).Append(',');
            var k = key.ToString();
            if (k != partyKey)
            {
                partyKey = k; partyBox.Clear(); partyCards.Clear();
                partyBox.style.display = al == null || al.Count == 0 ? DisplayStyle.None : DisplayStyle.Flex;
                if (al != null)
                    foreach (var a in al)
                    {
                        var c = g.AllyChar(a);
                        var card = Box(4, "#120b07", 0.78f); card.style.width = 132; card.style.marginRight = 4; card.style.marginBottom = 4; card.pickingMode = PickingMode.Ignore;
                        Border(card, Skills.SECTS[c?.Sect ?? "tanthu"]?.C1 ?? "#c9a24a", 1);
                        var nm = Lbl("", 11, "#9ff0c4", true); nm.style.whiteSpace = WhiteSpace.NoWrap; nm.style.overflow = Overflow.Hidden; card.Add(nm);
                        var sect = Lbl($"{Skills.SECTS[c?.Sect ?? "tanthu"]?.Name} · {Fmt.Num(a.Lvl)}", 10, "#d8c8a8"); card.Add(sect);
                        var track = new VisualElement(); track.style.height = 5; track.style.marginTop = 2; track.style.backgroundColor = C("#3a1410"); Radius(track, 2);
                        var bar = new VisualElement(); bar.style.height = Length.Percent(100); bar.style.backgroundColor = C("#d84a3a"); Radius(bar, 2); track.Add(bar);
                        card.Add(track); partyBox.Add(card); partyCards.Add((card, bar, nm));
                    }
            }
            if (al == null) return;
            for (int i = 0; i < al.Count && i < partyCards.Count; i++)
            {
                var a = al[i]; var (card, bar, nm) = partyCards[i];
                float f = a.St.HpMax > 0 ? Mathf.Clamp01((float)(a.Hp / a.St.HpMax)) : 0;
                bar.style.width = Length.Percent(f * 100);
                bool down = a.Hp <= 0; card.style.opacity = down ? 0.5f : 1;
                double wait = down ? g.AllyDownLeft(a) : 0;
                nm.text = down ? $"{a.Name} (gục {Mathf.CeilToInt((float)wait)}s)" : a.Name;
            }
        }
    }
}
