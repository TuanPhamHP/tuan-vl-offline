using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>Nhân vật (p_char của panels.ts): 6 ô trang bị, lực chiến, cấp, kinh nghiệm, tiềm năng, chỉ số.</summary>
    public sealed class CharPanel : GearPanelBase
    {
        public override string Id => "char";
        public override string Title => "Nhân vật";
        public override Key? Hotkey => Key.C;
        public override float Width => 860;

        string sel;

        public override void Render(Game g)
        {
            var c = g.C; var s = g.Player.St; var sd = Skills.SECTS[c.Sect];
            if (sel != null && c.Equip[sel] == null) sel = null;
            var scroll = GearUi.ScrollMax(600);
            var cols = GearUi.Cols();

            /* ---- Cột trái: trang bị ---- */
            var left = new VisualElement(); left.style.width = 350; left.style.marginRight = 14;
            var pw = Row(); pw.style.marginBottom = 4;
            pw.Add(Lbl("Lực chiến  ", 15, GearUi.DIM)); pw.Add(Lbl(Fmt.Num(g.Power()), 24, "#ffe6a8", true));
            left.Add(pw);
            left.Add(Head("Trang bị"));
            foreach (var k in Items.SLOTS) left.Add(SlotRow(g, k));
            if (sel != null)
            {
                var it = c.Equip[sel]; var k = sel;
                left.Add(GearUi.Card(g, it, "Đang mặc", false, false, null, null, Btn("Tháo ra", Act(() => Unequip(g, k)), "#3a2020", 13)));
            }
            double atk = 0, def = 0, hp = 0;
            foreach (var k in Items.SLOTS)
            {
                var it = c.Equip[k]; if (!Chars.IsActive(c, it)) continue;
                atk += GearUi.BaseOf(it, "atk"); def += GearUi.BaseOf(it, "def"); hp += GearUi.BaseOf(it, "hp");
            }
            left.Add(Head("Từ trang bị"));
            left.Add(KV("Công lực", Fmt.Num(atk))); left.Add(KV("Phòng thủ", Fmt.Num(def))); left.Add(KV("Sinh lực", Fmt.Num(hp)));
            var wt = ""; var ts = Chars.WeaponTypesOf(c);
            for (int i = 0; i < ts.Count; i++) { var w = Equipment.WEAPON_TYPES[ts[i]]; wt += (i > 0 ? ", " : "") + (w != null ? w.Name.ToLowerInvariant() : ts[i]); }
            left.Add(GearUi.Dim("Vũ khí dùng được: " + wt));
            cols.Add(left);

            /* ---- Cột phải: thông tin, tiềm năng, chỉ số ---- */
            var right = new VisualElement(); right.style.flexGrow = 1; right.style.flexShrink = 1;
            right.Add(Head($"{c.Name}"));
            right.Add(KV("Phái", sd?.Name ?? c.Sect));
            right.Add(KV("Cấp", Fmt.Num(c.Lvl) + (c.Lvl >= World.LEVEL_MAX ? " (tối đa)" : "")));
            double need = World.XpNeed(c.Lvl, c.Rebirth);
            right.Add(KV("Kinh nghiệm", c.Lvl >= World.LEVEL_MAX ? "đã đầy" : $"{Fmt.Short(c.Xp)} / {Fmt.Short(need)}"));
            if (c.Lvl < World.LEVEL_MAX) { var m = Meter((float)(need > 0 ? c.Xp / need : 0), "#7ab8ff", 380, 6); m.style.marginBottom = 4; right.Add(m); }
            right.Add(KV("Trùng sinh", Fmt.Num(c.Rebirth) + " lần"));
            right.Add(KV("Tiền", Fmt.Money(c.Money)));

            var ah = Row(); ah.style.marginTop = 8; ah.style.marginBottom = 4;
            ah.Add(Lbl("Tiềm năng  ", 16, "#e8c46a", true));
            ah.Add(Lbl(c.AttrPts > 0 ? $"{Fmt.Num(c.AttrPts)} điểm chưa cộng" : "đã cộng hết", 13, c.AttrPts > 0 ? GearUi.UP : GearUi.DIM, true));
            right.Add(ah);
            foreach (var k in Attrs.ATTR_IDS) right.Add(AttrRow(g, k, sd != null && sd.Main == k));

            right.Add(Head("Chỉ số"));
            right.Add(KV("Ngoại công", Fmt.Num(s.Patk))); right.Add(KV("Nội công", Fmt.Num(s.Matk)));
            right.Add(KV("Ngoại phòng", Fmt.Num(s.Pdef))); right.Add(KV("Nội phòng", Fmt.Num(s.Mdef)));
            right.Add(KV("Sinh lực", Fmt.Num(s.HpMax))); right.Add(KV("Nội lực", Fmt.Num(s.MpMax)));
            right.Add(KV("Chí mạng", GearUi.Pct(s.Crit))); right.Add(KV("Sát thương chí mạng", GearUi.Pct(s.CritD)));
            right.Add(KV("Né quái cùng cấp", GearUi.Pct(Attrs.DodgeChance(s.DodgeR, Attrs.MobAcc(c.Lvl, false))))); right.Add(KV("Chính xác", Fmt.Num(s.AccR)));
            right.Add(KV("Tốc đánh", "+" + GearUi.Pct(s.Haste))); right.Add(KV("Tốc chạy", "+" + GearUi.Pct(s.Speed / 4.3 - 1)));
            right.Add(KV("Giảm hồi chiêu", GearUi.Pct(s.Cdr))); right.Add(KV("Kháng khống chế", GearUi.Pct(s.CcRes)));
            right.Add(KV("Kháng ngũ hành", GearUi.Pct(s.Res != null ? s.Res["kim"] : 0))); right.Add(KV("Hồi phục nhận được", "+" + GearUi.Pct(s.HealIn)));
            right.Add(KV("Lên tầng 2 và 3", $"{GearUi.Pct(s.Tier2)}, {GearUi.Pct(s.Tier3)}")); right.Add(KV("Rơi đồ thêm", "+" + GearUi.Pct(s.Drop)));
            right.Add(KV("Hút máu", GearUi.Pct(s.Leech))); right.Add(KV("Hồi nội lực", Js.Fixed(s.MpRegen, 1).Replace('.', ',') + "/giây"));

            right.Add(Head("Hành trình"));
            right.Add(KV("Đã chơi", Fmt.Dur(c.Stat.Time))); right.Add(KV("Trong đó auto", Fmt.Dur(c.Stat.BotTime)));
            right.Add(KV("Quái đã hạ", Fmt.Num(c.Stat.Kills))); right.Add(KV("Boss đã hạ", Fmt.Num(c.Stat.Bosses))); right.Add(KV("Trọng thương", Fmt.Num(c.Stat.Deaths)));
            cols.Add(right);

            scroll.Add(cols);
            Body.Add(scroll);
            AddMsg();
        }

        VisualElement SlotRow(Game g, string k)
        {
            var c = g.C; var it = c.Equip[k];
            var r = Row(); r.style.marginBottom = 3; r.style.justifyContent = Justify.SpaceBetween;
            var b = Btn("", () => { if (it == null) return; sel = sel == k ? null : k; Msg = null; Note = null; Host.Refresh(); }, sel == k ? "#4a3418" : "#1d1612", 12);
            b.style.flexGrow = 1; b.style.flexDirection = FlexDirection.Column; b.style.alignItems = Align.FlexStart; b.style.marginLeft = 0;
            if (it != null) b.style.borderLeftColor = b.style.borderRightColor = b.style.borderTopColor = b.style.borderBottomColor = Fmt.QColor(it.Q);
            var top = Row(); top.Add(Lbl(Items.SLOT_NAME[k] + "  ", 12, GearUi.DIM));
            if (it == null) top.Add(Lbl("trống", 13, "#8a8070"));
            else top.Add(GearUi.Lq(GearUi.NameOf(it), it.Q, 13, true));
            b.Add(top);
            if (it != null)
            {
                string why = Chars.InactiveWhy(c, it);
                string info = $"cấp {Fmt.Num(it.Lvl)}, độ bền {Fmt.Num(it.Dur)}/{Fmt.Num(it.DurMax)}";
                if (why == Chars.WHY_BROKEN) info += "  ⚠ đã hỏng";
                else if (why == Chars.WHY_WEAPON) info += "  ⚠ sai loại vũ khí";
                b.Add(Lbl(info, 11, why != null || it.Dur < it.DurMax * 0.2 ? GearUi.WARN : GearUi.DIM));
            }
            r.Add(b);
            if (it != null) r.Add(Btn("Tháo", Act(() => Unequip(g, k)), "#3a2020", 12));
            return r;
        }

        void Unequip(Game g, string k)
        {
            var c = g.C; var it = c.Equip[k]; if (it == null) return;
            g.Unequip(k);
            if (c.Equip[k] != null) Fail(c.Bag.Count >= Chars.BAG_MAX ? "Túi đầy, không tháo được." : "Không tháo được món này.");
            else { if (sel == k) sel = null; Note = "Đã tháo " + Items.ItemName(it) + "."; }
        }

        VisualElement AttrRow(Game g, string k, bool main)
        {
            var c = g.C; var d = Attrs.ATTRS[k];
            var r = Row(); r.style.marginBottom = 2; r.style.justifyContent = Justify.SpaceBetween;
            var info = new VisualElement { pickingMode = PickingMode.Ignore }; info.style.flexGrow = 1; info.style.flexShrink = 1;
            info.Add(Lbl(d.Name + (main ? "  (chính của phái)" : ""), 14, main ? "#ffe6a8" : GearUi.TX, true));
            info.Add(Lbl(d.Desc + (string.IsNullOrEmpty(d.Old) ? "" : $". Trước đây gọi là {d.Old}"), 11, GearUi.DIM));
            r.Add(info);
            var v = Lbl(Fmt.Num(c.Attr[k]), 15, "#ffe6a8", true); v.style.minWidth = 44; v.style.unityTextAlign = UnityEngine.TextAnchor.MiddleRight; v.style.marginRight = 6;
            r.Add(v);
            double pts = c.AttrPts;
            r.Add(GearUi.Disable(Btn("+1", Act(() => g.AddAttr(k, 1)), "#2d3a22", 12), pts >= 1));
            r.Add(GearUi.Disable(Btn("+5", Act(() => g.AddAttr(k, 5)), "#2d3a22", 12), pts >= 5));
            r.Add(GearUi.Disable(Btn("Hết", Act(() => g.AddAttr(k, g.C.AttrPts)), "#2d3a22", 12), pts >= 1));
            return r;
        }
    }
}
