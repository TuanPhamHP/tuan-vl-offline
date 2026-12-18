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
    /// <summary>
    /// Võ công: chiêu của phái (hoặc của nhánh đang theo), cấp hiện tại, số liệu, học và lên cấp (p_skills của bản web).
    /// Bộ chiêu cũ lên tầng bằng điểm võ công; nhánh kiểu mới lên cấp chiêu bằng kinh nghiệm và tiền, chiêu chủ động có nút Dùng để thử.
    /// </summary>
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
            ["mpP"] = "nội lực tối đa",
        };

        public override void OnOpen(Game g) { scroll = null; rev = g.Rev; sig = Sig(g); }

        static double Sig(Game g)
        {
            var c = g.C; double s = c.SkillPts * 7919 + c.Lvl * 131 + c.Sect.GetHashCode() % 1000 + (c.Branch ?? "").GetHashCode() % 997;
            foreach (var sd in g.MySkills) s += c.Skills[sd.Id] * (sd.Unlock + 3) + (Skills.IsNew(sd) && g.CanLearn(sd.Id) ? sd.Unlock * 0.37 : 0);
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
            var br = Skills.Branch(c.Sect, c.Branch);
            head.Add(Lbl(Skills.SECTS[c.Sect].Name + (br != null ? $", {br.Name}" : ""), 16, "#e8c46a", true));
            if (br == null) head.Add(Lbl($"{Fmt.Num(c.SkillPts)} điểm võ công", 16, c.SkillPts > 0 ? UiB.Good : "#f6ead0", true));
            else head.Add(Lbl($"Kinh nghiệm đang tích {Fmt.Num(c.Xp)}, tiền {Fmt.Money(c.Money)}", 14, "#f6ead0"));
            Body.Add(head);
            scroll = Scroll(); Body.Add(scroll);
            if (Skills.NeedBranch(c.Sect, c.Branch)) scroll.Add(UiB.Note("Chưa chọn nhánh. Chọn nhánh ở bảng giữa màn hình để học võ công."));
            foreach (var s in g.MySkills) scroll.Add(Card(g, s));
            scroll.Add(UiB.Note(br != null
                ? "Học chiêu miễn phí khi đủ cấp mở. Mỗi cấp chiêu sau tốn kinh nghiệm đang tích (không làm tụt cấp) và tiền, cần thêm cấp nhân vật. Bật auto với tùy chọn \"Tự học võ công\" thì tự học và lên cấp."
                : "Mỗi tầng cần thêm 2 cấp nhân vật. Bật auto với tùy chọn \"Tự học võ công\" thì điểm được cộng tự động."));
            UiB.Restore(scroll, keep);
        }

        VisualElement Card(Game g, SkillDef s)
        {
            var c = g.C; double lv = c.Skills[s.Id], need = Skills.NeedLvl(s, lv + 1), max = Skills.MaxLv(s); bool nw = Skills.IsNew(s);
            var card = UiB.Card(); card.style.flexDirection = FlexDirection.Row; card.style.alignItems = Align.Center;
            if (lv <= 0) card.style.opacity = 0.8f;

            var mid = new VisualElement { pickingMode = PickingMode.Ignore }; mid.style.flexGrow = 1; mid.style.flexShrink = 1; mid.style.marginRight = 8;
            var name = Row(); name.Add(Lbl(s.Name, 16, s.Color ?? "#f6ead0", true));
            var tier = Lbl(lv > 0 ? $"  {(nw ? "cấp" : "tầng")} {Fmt.Num(lv)}/{Fmt.Num(max)}" : $"  chưa học, mở ở cấp {Fmt.Num(s.Unlock)}", 13, lv > 0 ? "#ffe6a8" : UiB.Dim);
            name.Add(tier); mid.Add(name);
            mid.Add(Lbl(s.Desc, 13, "#e6dccb"));
            mid.Add(UiB.Note(Meta(s, lv)));
            var hk = lv > 0 ? g.KeyFor(s.Id) : null; if (hk != null) mid.Add(UiB.Note($"Phím tắt {hk}", 12, "#ffd75a"));
            if (nw && !string.IsNullOrEmpty(s.Yq)) mid.Add(UiB.Note($"Yếu Quyết: {s.Yq}. Có tác dụng khi có Mật Tịch.", 12, UiB.Dim));
            card.Add(mid);

            var right = new VisualElement { pickingMode = PickingMode.Ignore }; right.style.alignItems = Align.Center; right.style.minWidth = 110;
            if (lv >= max) right.Add(Lbl("Tối đa", 14, UiB.Gold, true));
            else if (nw)
            {
                var why = g.LearnWhy(s.Id); var k = g.LearnCost(s.Id); bool ok = why == null;
                right.Add(UiB.On(Btn(lv > 0 ? "Lên cấp" : "Học", () => { if (g.Learn(s.Id)) { sig = -1; Host.Refresh(); } }, ok ? "#5a3a18" : "#3a2a1a"), ok));
                if (why == "lvl") right.Add(UiB.Note($"Cần cấp {Fmt.Num(need)}", 12, UiB.Bad));
                else if (lv > 0) right.Add(UiB.Note($"{Fmt.Num(k.Xp)} kinh nghiệm, {Fmt.Money(k.Money)}", 12, ok ? "#d8cfbe" : UiB.Bad));
            }
            else
            {
                bool ok = g.CanLearn(s.Id);
                var b = UiB.On(Btn(lv > 0 ? "Lên tầng" : "Học", () => { if (g.Learn(s.Id)) { sig = -1; Host.Refresh(); } }, ok ? "#5a3a18" : "#3a2a1a"), ok);
                right.Add(b);
                if (!ok) right.Add(UiB.Note(c.Lvl < need ? $"Cần cấp {Fmt.Num(need)}" : "Hết điểm võ công", 12, UiB.Bad));
            }
            // Thử chiêu: chiêu chủ động đã học tung được ngay từ đây
            if (nw && lv > 0 && s.Kind != "passive") { var id = s.Id; var u = Btn("Dùng", () => App.UseSkillId(id), "#1f3a4a", 13); u.style.marginTop = 4; right.Add(u); }
            card.Add(right);
            return card;
        }

        /// <summary>Số liệu ngắn ở cấp hiện tại (chưa học thì cấp 1): hệ số công lực, hồi chiêu, nội lực; tâm pháp thì các dòng tăng</summary>
        static string Meta(SkillDef s0, double lv)
        {
            double l = Math.Max(1, lv); bool nw = Skills.IsNew(s0); var s = Skills.At(s0, l); double pl = nw ? 1 : l;
            var parts = new List<string>();
            if (s.Passive != null)
            {
                foreach (var kv in s.Passive)
                {
                    string n = PASSIVE.TryGetValue(kv.Key, out var t) ? t : kv.Key;
                    parts.Add(kv.Key == "mpRegen" ? $"{n} +{(kv.Value * pl).ToString("0.0").Replace('.', ',')}" : $"{n} +{UiB.Pct(kv.Value * pl)}");
                }
                return parts.Count > 0 ? string.Join(", ", parts) : "Chưa có tác dụng trong bản này.";
            }
            if (s.Coef > 0)
            {
                double k = (nw ? s.Coef : Skills.SkillCoef(s, l)) * (s.Ticks ?? 1) * (s.Count.HasValue && s.Kind == "bolt" && s.Pierce != true ? s.Count.Value : 1);
                parts.Add($"{UiB.Pct(k)} công lực{(s.Kind == "summon" ? " mỗi cú cắn" : "")}");
            }
            if (s.Heal.HasValue && s.Heal.Value > 0) parts.Add(s.Kind == "bolt" ? $"hút {UiB.Pct(s.Heal.Value)} sát thương thành máu" : $"hồi máu {UiB.Pct(s.Heal.Value * (nw ? 1 : 1 + 0.08 * (l - 1)))} công lực");
            if (nw && s.Buff != null) parts.Add($"kéo dài {s.Buff.Dur.ToString("0.#").Replace('.', ',')} giây");
            if (nw && s.Debuff?.Slow != null) parts.Add($"làm chậm {UiB.Pct(s.Debuff.Slow.Value)}");
            if (s.Cd > 0) parts.Add($"hồi chiêu {s.Cd.ToString("0.#").Replace('.', ',')} giây");
            if (s.Mp > 0) parts.Add($"{Fmt.Num(s.Mp)} nội lực");
            if (s.Range > 0) parts.Add($"tầm {s.Range.ToString("0.#").Replace('.', ',')}");
            return string.Join(", ", parts);
        }
    }
}
