using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>Võ công: chiêu của phái, tầng hiện tại, số liệu, điểm võ công còn lại, học và lên tầng (p_skills của bản web)</summary>
    public sealed class SkillsPanel : GamePanel
    {
        public override string Id => "skills";
        public override string Title => "Võ công";
        public override Key? Hotkey => Key.K;
        public override float Width => 680;
        // Tự dựng lại khi điểm, cấp hoặc tầng chiêu đổi (xem Frame), không theo mọi lần g.Rev đổi để không mất chỗ cuộn
        public override bool RenderOnRev => false;

        ScrollView scroll; double rev = -1, sig = -1;

        static readonly Dictionary<string, string> PASSIVE = new Dictionary<string, string>
        {
            ["atkP"] = "công lực", ["hpP"] = "sinh lực", ["defP"] = "phòng thủ", ["crit"] = "chí mạng", ["critD"] = "sát thương chí mạng",
            ["haste"] = "tốc đánh", ["leech"] = "hút máu", ["mpRegen"] = "hồi nội lực", ["hpRegenP"] = "hồi máu mỗi giây", ["dotP"] = "sát thương độc",
        };

        public override void OnOpen(Game g) { scroll = null; rev = g.Rev; sig = Sig(g); }

        static double Sig(Game g)
        {
            var c = g.C; double s = c.SkillPts * 7919 + c.Lvl * 131 + c.Sect.GetHashCode() % 1000;
            foreach (var sd in Skills.SectSkills(c.Sect)) s += c.Skills[sd.Id] * (sd.Unlock + 3);
            return s;
        }

        public override void Frame(Game g)
        {
            if (g.Rev == rev) return; rev = g.Rev;
            double s = Sig(g); if (s != sig) { sig = s; Host.Refresh(); }
        }

        public override void Render(Game g)
        {
            var c = g.C; var keep = scroll?.scrollOffset ?? Vector2.zero;
            var head = Row(); head.style.justifyContent = Justify.SpaceBetween; head.style.marginBottom = 6;
            head.Add(Lbl(Skills.SECTS[c.Sect].Name, 16, "#e8c46a", true));
            head.Add(Lbl($"{Fmt.Num(c.SkillPts)} điểm võ công", 16, c.SkillPts > 0 ? UiB.Good : "#f6ead0", true));
            Body.Add(head);
            scroll = Scroll(); Body.Add(scroll);
            foreach (var s in Skills.SectSkills(c.Sect)) scroll.Add(Card(g, s));
            scroll.Add(UiB.Note("Mỗi tầng cần thêm 2 cấp nhân vật. Bật auto với tùy chọn \"Tự học võ công\" thì điểm được cộng tự động."));
            UiB.Restore(scroll, keep);
        }

        VisualElement Card(Game g, SkillDef s)
        {
            var c = g.C; double lv = c.Skills[s.Id], need = s.Unlock + lv * 2 - (lv > 0 ? 1 : 0);
            var card = UiB.Card(); card.style.flexDirection = FlexDirection.Row; card.style.alignItems = Align.Center;
            if (lv <= 0) card.style.opacity = 0.8f;

            var mid = new VisualElement { pickingMode = PickingMode.Ignore }; mid.style.flexGrow = 1; mid.style.flexShrink = 1; mid.style.marginRight = 8;
            var name = Row(); name.Add(Lbl(s.Name, 16, s.Color ?? "#f6ead0", true));
            var tier = Lbl(lv > 0 ? $"  tầng {Fmt.Num(lv)}/{Fmt.Num(Skills.SKILL_MAX)}" : "  chưa học", 13, lv > 0 ? "#ffe6a8" : UiB.Dim);
            name.Add(tier); mid.Add(name);
            mid.Add(Lbl(s.Desc, 13, "#e6dccb"));
            mid.Add(UiB.Note(Meta(s, lv)));
            card.Add(mid);

            var right = new VisualElement { pickingMode = PickingMode.Ignore }; right.style.alignItems = Align.Center; right.style.minWidth = 110;
            if (lv >= Skills.SKILL_MAX) right.Add(Lbl("Tối đa", 14, UiB.Gold, true));
            else
            {
                bool ok = g.CanLearn(s.Id);
                var b = UiB.On(Btn(lv > 0 ? "Lên tầng" : "Học", () => { if (g.Learn(s.Id)) { sig = -1; Host.Refresh(); } }, ok ? "#5a3a18" : "#3a2a1a"), ok);
                right.Add(b);
                if (!ok) right.Add(UiB.Note(c.Lvl < need ? $"Cần cấp {Fmt.Num(need)}" : "Hết điểm võ công", 12, UiB.Bad));
            }
            card.Add(right);
            return card;
        }

        /// <summary>Số liệu ngắn: hệ số công lực, hồi chiêu, nội lực; tâm pháp thì các dòng tăng theo tầng</summary>
        static string Meta(SkillDef s, double lv)
        {
            double l = Math.Max(1, lv);
            var parts = new List<string>();
            if (s.Passive != null)
            {
                foreach (var kv in s.Passive)
                {
                    string n = PASSIVE.TryGetValue(kv.Key, out var t) ? t : kv.Key;
                    parts.Add(kv.Key == "mpRegen" ? $"{n} +{(kv.Value * l).ToString("0.0").Replace('.', ',')}" : $"{n} +{UiB.Pct(kv.Value * l)}");
                }
                return string.Join(", ", parts);
            }
            if (s.Coef > 0)
            {
                double k = Skills.SkillCoef(s, l) * (s.Ticks ?? 1) * (s.Count.HasValue && s.Kind == "bolt" && s.Pierce != true ? s.Count.Value : 1);
                parts.Add($"{UiB.Pct(k)} công lực{(s.Kind == "summon" ? " mỗi cú cắn" : "")}");
            }
            if (s.Heal.HasValue && s.Heal.Value > 0) parts.Add(s.Kind == "bolt" ? $"hút {UiB.Pct(s.Heal.Value)} sát thương thành máu" : $"hồi máu {UiB.Pct(s.Heal.Value * (1 + 0.08 * (l - 1)))} công lực");
            if (s.Cd > 0) parts.Add($"hồi chiêu {s.Cd.ToString("0.#").Replace('.', ',')} giây");
            if (s.Mp > 0) parts.Add($"{Fmt.Num(s.Mp)} nội lực");
            if (s.Range > 0) parts.Add($"tầm {s.Range.ToString("0.#").Replace('.', ',')}");
            return string.Join(", ", parts);
        }
    }
}
