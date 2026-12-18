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
    /// Nhân vật (p_char của panels.ts, giao-dien/trang-bi.md mục 2): lực chiến ở trên, 6 ô trang bị hai cột quanh khung chân dung
    /// (trái: vũ khí, nón, áo; phải: giày, ngọc bội, nhẫn), dưới là phái, cấp, loại vũ khí dùng được, kinh nghiệm, tổng chỉ số từ đồ,
    /// rồi tiềm năng, chỉ số, hành trình hai cột. Bấm ô trang bị thì thẻ đồ nổi trên bảng kèm nút Tháo ra.
    /// Màn hình rộng thì Túi đồ mở kèm bên phải (PanelHost).
    /// </summary>
    public sealed class CharPanel : GearPanelBase
    {
        public override string Id => "char";
        public override string Title => "Nhân vật";
        public override Key? Hotkey => Key.C;
        public override float Width => 540;
        public override string Companion => "bag";
        public override bool Themed => true;

        const float SLOT = 68;
        static readonly string[] LEFT = { "weapon", "helm", "armor" }, RIGHT = { "boots", "pendant", "ring" };

        string sel;
        /// <summary>Chân dung 3D (WorldView dựng một lần); null khi không có HeroKit thì vẽ bóng người</summary>
        Portrait3D Pv => App != null && App.View != null ? App.View.Portrait : null;

        public override void OnOpen(Game g) { base.OnOpen(g); Pv?.Show(true); }
        public override void OnClose() => Pv?.Show(false);
        public override void Frame(Game g) => Pv?.Draw(g, Time.unscaledDeltaTime);

        public override void Render(Game g)
        {
            var c = g.C; var s = g.Player.St; var sd = Skills.SECTS[c.Sect]; Theme.Use(c.Sect); var tone = Theme.Cur;
            if (sel != null && c.Equip[sel] == null) sel = null;
            var scroll = GearUi.ScrollMax(640);

            /* ---- Lực chiến ---- */
            var pw = GearUi.El(); pw.style.alignItems = Align.Center; pw.style.marginBottom = 6;
            var pn = Lbl(Fmt.Num(g.Power()), 32, Theme.TX1, true); pn.style.unityTextAlign = TextAnchor.MiddleCenter; pw.Add(pn);
            pw.Add(GearUi.Cap("Lực chiến", Theme.TX3, 11, 3));
            scroll.Add(pw);

            /* ---- 6 ô quanh chân dung ---- */
            var mid = Row(); mid.style.alignItems = Align.FlexStart; mid.style.justifyContent = Justify.SpaceBetween;
            mid.Add(SlotCol(g, LEFT));
            mid.Add(Portrait(c, sd, tone));
            mid.Add(SlotCol(g, RIGHT));
            scroll.Add(mid);

            /* ---- Phái, cấp, vũ khí dùng được ---- */
            var info = Row(true); info.style.justifyContent = Justify.SpaceBetween; info.style.marginTop = 8;
            info.Add(Lbl($"{sd?.Name ?? c.Sect} · cấp {Fmt.Num(c.Lvl)}" + (c.Lvl >= World.LEVEL_MAX ? " (tối đa)" : ""), 14, Theme.TX1, true));
            var wt = ""; var ts = Chars.WeaponTypesOf(c);
            for (int i = 0; i < ts.Count; i++) { var w = Equipment.WEAPON_TYPES[ts[i]]; wt += (i > 0 ? ", " : "") + (w != null ? w.Name.ToLowerInvariant() : ts[i]); }
            info.Add(Lbl("Vũ khí dùng được: " + wt, 12, Theme.TX3));
            scroll.Add(info);

            /* ---- Kinh nghiệm, trùng sinh ---- */
            double need = World.XpNeed(c.Lvl, c.Rebirth);
            var xr = Row(); xr.style.marginTop = 6;
            var xl = Lbl("Kinh nghiệm", 11, Theme.TX3); xl.style.width = 78; xr.Add(xl);
            xr.Add(GearUi.Bar(c.Lvl >= World.LEVEL_MAX ? 1 : (float)(need > 0 ? c.Xp / need : 0), Theme.Col(tone.Ac2), 5));
            var xv = Lbl(c.Lvl >= World.LEVEL_MAX ? "  đã đầy" : $"  {Fmt.Short(c.Xp)} / {Fmt.Short(need)}", 11, Theme.TX2); xv.style.flexShrink = 0; xr.Add(xv);
            scroll.Add(xr);
            var rb = Lbl($"Trùng sinh {Fmt.Num(c.Rebirth)} lần", 11, Theme.TX3); rb.style.marginTop = 2; scroll.Add(rb);

            /* ---- Tổng chỉ số từ đồ ---- */
            double atk = 0, def = 0, hp = 0;
            foreach (var k in Items.SLOTS)
            {
                var it = c.Equip[k]; if (!Chars.IsActive(c, it)) continue;
                atk += GearUi.BaseOf(it, "atk"); def += GearUi.BaseOf(it, "def"); hp += GearUi.BaseOf(it, "hp");
            }
            var boxes = Row(); boxes.style.marginTop = 8; boxes.style.alignItems = Align.Stretch;
            boxes.Add(StatBox("Công lực từ đồ", atk)); boxes.Add(StatBox("Phòng thủ từ đồ", def)); boxes.Add(StatBox("Sinh lực từ đồ", hp));
            scroll.Add(boxes);

            /* ---- Tiềm năng ---- */
            scroll.Add(GearUi.SecHead("Tiềm năng", c.AttrPts > 0 ? $"{Fmt.Num(c.AttrPts)} điểm chưa cộng" : "đã cộng hết", c.AttrPts > 0 ? Theme.OK : Theme.TX3));
            var ag = Grid2();
            foreach (var k in Attrs.ATTR_IDS) ag.Add(AttrCell(g, k, sd != null && Skills.MainOf(c.Sect, c.Branch) == k));
            scroll.Add(ag);

            /* ---- Chỉ số ---- */
            scroll.Add(GearUi.SecHead("Chỉ số"));
            var sg = Grid2();
            void KV2(string k, string v) => sg.Add(Pair(k, v));
            KV2("Ngoại công", Fmt.Num(s.Patk)); KV2("Nội công", Fmt.Num(s.Matk));
            KV2("Ngoại phòng", Fmt.Num(s.Pdef)); KV2("Nội phòng", Fmt.Num(s.Mdef));
            KV2("Sinh lực", Fmt.Num(s.HpMax)); KV2("Nội lực", Fmt.Num(s.MpMax));
            KV2("Chí mạng", GearUi.Pct(s.Crit)); KV2("Sát thương chí mạng", GearUi.Pct(s.CritD));
            KV2("Né quái cùng cấp", GearUi.Pct(Attrs.DodgeChance(s.DodgeR, Attrs.MobAcc(c.Lvl, false)))); KV2("Chính xác", Fmt.Num(s.AccR));
            KV2("Tốc đánh", "+" + GearUi.Pct(s.Haste)); KV2("Tốc chạy", "+" + GearUi.Pct(s.Speed / 4.3 - 1));
            KV2("Giảm hồi chiêu", GearUi.Pct(s.Cdr)); KV2("Kháng khống chế", GearUi.Pct(s.CcRes));
            KV2("Kháng ngũ hành", GearUi.Pct(s.Res != null ? s.Res["kim"] : 0)); KV2("Hồi phục nhận được", "+" + GearUi.Pct(s.HealIn));
            KV2("Lên tầng 2 và 3", $"{GearUi.Pct(s.Tier2)}, {GearUi.Pct(s.Tier3)}"); KV2("Rơi đồ thêm", "+" + GearUi.Pct(s.Drop));
            KV2("Hút máu", GearUi.Pct(s.Leech)); KV2("Hồi nội lực", Js.Fixed(s.MpRegen, 1).Replace('.', ',') + "/giây");
            KV2("Tiền", Fmt.Money(c.Money));
            scroll.Add(sg);

            /* ---- Hành trình ---- */
            scroll.Add(GearUi.SecHead("Hành trình"));
            var hg = Grid2();
            hg.Add(Pair("Đã chơi", Fmt.Dur(c.Stat.Time))); hg.Add(Pair("Trong đó auto", Fmt.Dur(c.Stat.BotTime)));
            hg.Add(Pair("Quái đã hạ", Fmt.Num(c.Stat.Kills))); hg.Add(Pair("Boss đã hạ", Fmt.Num(c.Stat.Bosses)));
            hg.Add(Pair("Trọng thương", Fmt.Num(c.Stat.Deaths)));
            scroll.Add(hg);

            Body.Add(scroll);
            AddMsg();

            /* ---- Thẻ đồ nổi khi bấm ô trang bị ---- */
            if (sel != null)
            {
                var it = c.Equip[sel]; var k = sel;
                var layer = GearUi.El(); Abs(layer, 0, 52, 0, null); layer.style.alignItems = Align.Center;
                layer.Add(GearUi.Card(g, it, "Đang mặc", false, false, null, null, 270,
                    GearUi.BtnDanger("Tháo ra", Act(() => Unequip(g, k))),
                    GearUi.BtnSub("Đóng thẻ", () => { sel = null; Msg = null; Note = null; Host.Refresh(); })));
                Body.Add(layer);
            }
        }

        VisualElement SlotCol(Game g, string[] keys)
        {
            var col = GearUi.El(); col.style.width = SLOT + 4; col.style.alignItems = Align.Center; col.style.flexShrink = 0;
            foreach (var k in keys)
            {
                var it = g.C.Equip[k]; var key = k;
                col.Add(GearUi.SlotCell(g, k, it, sel == k, () => { if (it == null) return; sel = sel == key ? null : key; Msg = null; Note = null; Host.Refresh(); }, SLOT));
                var l = Lbl(Items.SLOT_NAME[k], 11, it != null ? Theme.TX2 : Theme.TX4); l.style.unityTextAlign = TextAnchor.MiddleCenter; l.style.marginTop = 2; l.style.marginBottom = 8;
                col.Add(l);
            }
            return col;
        }

        /// <summary>
        /// Khung chân dung: chính nhân vật 3D (Portrait3D vẽ vào RenderTexture) trên quầng màu nhấn theo --aura, vòng sáng dưới chân,
        /// tên và phái ở trên. Kéo ngang trong khung để xoay; thả ra giữ nguyên góc, mở lại bảng thì về góc 3/4.
        /// Không có HeroKit thì vẽ bóng dáng người bằng Painter2D như cũ.
        /// </summary>
        VisualElement Portrait(LacKiem.Sim.Char c, SectDef sd, Theme.Tone tone)
        {
            var f = GearUi.El(); f.style.flexGrow = 1; f.style.flexShrink = 1; f.style.marginLeft = f.style.marginRight = 10;
            f.style.height = 3 * (SLOT + 24) - 8; GearUi.Bg(f, Theme.BG1, 0.9f); GearUi.Bd(f, Theme.Col(Theme.LINE)); Radius(f, 3);
            f.style.overflow = Overflow.Hidden;

            var glow = new Image { image = ItemArt.Glow, scaleMode = ScaleMode.StretchToFill, tintColor = Theme.Col(tone.Ac2, 0.12f + tone.Aura * 0.45f), pickingMode = PickingMode.Ignore };
            Abs(glow); glow.style.left = glow.style.right = Length.Percent(8); glow.style.top = Length.Percent(12); glow.style.bottom = Length.Percent(6);
            f.Add(glow);

            var pv = Pv;
            var fig = GearUi.El(); Abs(fig, 0, 0, 0, 0); fig.pickingMode = PickingMode.Ignore;
            Color body = Theme.Col(tone.Acd, 0.95f), line = Theme.Col(tone.Ac, 0.4f), ground = Theme.Col(tone.Ac, 0.3f);
            if (pv != null) fig.generateVisualContent += ctx => DrawGround(ctx.painter2D, fig.contentRect, ground);
            else fig.generateVisualContent += ctx => DrawFigure(ctx.painter2D, fig.contentRect, body, line, ground);
            fig.RegisterCallback<GeometryChangedEvent>(_ => fig.MarkDirtyRepaint());
            f.Add(fig);
            if (pv != null)
            {
                // Ảnh từ máy quay chân dung, giữ tỉ lệ; bấm xuống thì Portrait3D tự theo con trỏ tới khi thả
                var img = new Image { image = pv.Rt, scaleMode = ScaleMode.ScaleToFit };
                Abs(img, 0, 0, 0, 0);
                img.RegisterCallback<PointerDownEvent>(e => { if (e.button == 0) { pv.Grab(); e.StopPropagation(); } });
                f.Add(img);
            }

            var nm = Lbl(c.Name, 15, Theme.TX1, true); nm.style.unityTextAlign = TextAnchor.MiddleCenter; Abs(nm, 4, 8, 4, null); f.Add(nm);
            var sn = Lbl(sd?.Name ?? c.Sect, 11, tone.Ac); sn.style.unityTextAlign = TextAnchor.MiddleCenter; Abs(sn, 4, 28, 4, null); f.Add(sn);
            return f;
        }

        /// <summary>Vòng sáng dưới chân nhân vật 3D (chân ở khoảng 94% chiều cao khung của Portrait3D)</summary>
        static void DrawGround(Painter2D p, Rect r, Color ground)
        {
            float w = r.width, h = r.height; if (w < 10 || h < 10) return;
            p.strokeColor = ground; p.lineWidth = 1.5f;
            Poly(p, Ellipse(w / 2, 0.935f * h, Mathf.Min(w * 0.36f, 0.3f * h), 0.05f * h, 40)); p.Stroke();
        }

        /// <summary>Bóng dáng người đứng: đầu tròn, vai, tay, hai chân; vòng sáng dưới chân</summary>
        static void DrawFigure(Painter2D p, Rect r, Color fill, Color line, Color ground)
        {
            float w = r.width, h = r.height; if (w < 10 || h < 10) return;
            float u = h / 100f, cx = w / 2;
            // Vòng sáng dưới chân
            p.strokeColor = ground; p.lineWidth = 1.5f;
            Poly(p, Ellipse(cx, 86 * u, Mathf.Min(w * 0.36f, 30 * u), 5 * u, 40)); p.Stroke();
            // Thân
            var bodyPts = new[]
            {
                new Vector2(cx - 5 * u, 41 * u), new Vector2(cx + 5 * u, 41 * u), new Vector2(cx + 15 * u, 46 * u), new Vector2(cx + 18 * u, 64 * u),
                new Vector2(cx + 13 * u, 66 * u), new Vector2(cx + 11 * u, 53 * u), new Vector2(cx + 10 * u, 68 * u), new Vector2(cx + 9 * u, 85 * u),
                new Vector2(cx + 2.5f * u, 85 * u), new Vector2(cx, 70 * u), new Vector2(cx - 2.5f * u, 85 * u), new Vector2(cx - 9 * u, 85 * u),
                new Vector2(cx - 10 * u, 68 * u), new Vector2(cx - 11 * u, 53 * u), new Vector2(cx - 13 * u, 66 * u), new Vector2(cx - 18 * u, 64 * u),
                new Vector2(cx - 15 * u, 46 * u),
            };
            p.fillColor = fill; p.strokeColor = line; p.lineWidth = 1.2f;
            Poly(p, bodyPts); p.Fill(); Poly(p, bodyPts); p.Stroke();
            // Đầu
            var head = Ellipse(cx, 31 * u, 9.5f * u, 9.5f * u, 32);
            Poly(p, head); p.Fill(); Poly(p, head); p.Stroke();
        }

        static Vector2[] Ellipse(float cx, float cy, float rx, float ry, int n)
        {
            var pts = new Vector2[n];
            for (int i = 0; i < n; i++) { float a = i * Mathf.PI * 2 / n; pts[i] = new Vector2(cx + Mathf.Cos(a) * rx, cy + Mathf.Sin(a) * ry); }
            return pts;
        }

        static void Poly(Painter2D p, Vector2[] pts)
        {
            p.BeginPath(); p.MoveTo(pts[0]);
            for (int i = 1; i < pts.Length; i++) p.LineTo(pts[i]);
            p.ClosePath();
        }

        static VisualElement StatBox(string k, double v)
        {
            var b = GearUi.El(); b.style.flexGrow = 1; b.style.flexBasis = 0; b.style.marginRight = 6;
            GearUi.Bg(b, Theme.BG2); GearUi.Bd(b, Theme.Col(Theme.LINE)); Radius(b, 2);
            b.style.paddingLeft = b.style.paddingRight = 8; b.style.paddingTop = b.style.paddingBottom = 5;
            b.Add(Lbl(k, 11, Theme.TX3)); b.Add(Lbl(Fmt.Num(v), 18, Theme.TX1, true));
            return b;
        }

        /// <summary>Lưới hai cột: con rộng 49%, xuống dòng</summary>
        static VisualElement Grid2()
        {
            var r = Row(true); r.style.alignItems = Align.FlexStart; r.style.justifyContent = Justify.SpaceBetween; return r;
        }

        static VisualElement Pair(string k, string v)
        {
            var r = Row(); r.style.width = Length.Percent(49); r.style.justifyContent = Justify.SpaceBetween; r.style.marginBottom = 2;
            r.style.borderBottomWidth = 1; r.style.borderBottomColor = Theme.Col(Theme.LINE, 0.5f); r.style.paddingBottom = 1;
            var kl = Lbl(k, 12, Theme.TX3); kl.style.flexShrink = 1; r.Add(kl);
            var vl = Lbl(v, 12, Theme.TX1, true); vl.style.flexShrink = 0; vl.style.marginLeft = 4; r.Add(vl);
            return r;
        }

        void Unequip(Game g, string k)
        {
            var c = g.C; var it = c.Equip[k]; if (it == null) return;
            g.Unequip(k);
            if (c.Equip[k] != null) Fail(c.Bag.Count >= Chars.BAG_MAX ? "Túi đầy, không tháo được." : "Không tháo được món này.");
            else { if (sel == k) sel = null; Note = "Đã tháo " + Items.ItemName(it) + "."; }
        }

        /// <summary>Một ô tiềm năng: tên (tiềm năng chính của phái màu nhấn), giá trị, +1 +5 Hết; dòng mô tả nhỏ bên dưới</summary>
        VisualElement AttrCell(Game g, string k, bool main)
        {
            var c = g.C; var d = Attrs.ATTRS[k]; double pts = c.AttrPts;
            var cell = GearUi.El(); cell.style.width = Length.Percent(49); cell.style.marginBottom = 6;
            GearUi.Bg(cell, main ? Theme.BG2 : Theme.BG1, 0.9f); GearUi.Bd(cell, Theme.Col(main ? Theme.Cur.Ac : Theme.LINE, main ? 0.45f : 1)); Radius(cell, 2);
            cell.style.paddingLeft = cell.style.paddingRight = 6; cell.style.paddingTop = cell.style.paddingBottom = 4;
            var r = Row();
            var nl = Lbl(d.Name, 13, main ? Theme.Cur.Ac : Theme.TX1, true); nl.style.flexGrow = 1; nl.style.flexShrink = 1; r.Add(nl);
            var v = Lbl(Fmt.Num(c.Attr[k]), 14, Theme.TX1, true); v.style.marginRight = 4; r.Add(v);
            r.Add(GearUi.BtnMini("+1", Act(() => g.AddAttr(k, 1)), pts >= 1));
            r.Add(GearUi.BtnMini("+5", Act(() => g.AddAttr(k, 5)), pts >= 5));
            r.Add(GearUi.BtnMini("Hết", Act(() => g.AddAttr(k, g.C.AttrPts)), pts >= 1));
            cell.Add(r);
            var ds = Lbl((main ? "Chính của phái. " : "") + d.Desc + (string.IsNullOrEmpty(d.Old) ? "" : $". Trước đây gọi là {d.Old}"), 10, Theme.TX4); ds.style.marginTop = 1;
            cell.Add(ds);
            return cell;
        }
    }
}
