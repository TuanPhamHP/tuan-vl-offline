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
    /// Màn hình rộng thì Túi đồ mở kèm bên phải (PanelHost). Dạng tờ (điện thoại) là tab cạnh Túi đồ: chân dung lớn giữa hai cột
    /// ô to, lực chiến đè đáy chân dung; cột phải là tab phụ Tổng quan, Tiềm năng, Chỉ số, hoặc thẻ đồ khi chạm ô (RenderSheet).
    /// </summary>
    public sealed class CharPanel : GearPanelBase
    {
        public override string Id => "char";
        public override string Title => "Nhân vật";
        public override Key? Hotkey => Key.F3; // như VL2; C là phím tắt chiêu
        public override float Width => 540;
        public override string Companion => "bag";
        public override bool Themed => true;
        public override bool SheetFill => true;

        const float SLOT = 68;
        /// <summary>Dạng tờ (đơn vị tờ, 1,1 px CSS): ô trang bị 62 (68 px), cột phải, nút hành động</summary>
        const float S_SLOT = 62, S_SIDE = 300, S_ACT = 48;
        static readonly string[] SUBS = { "Tổng quan", "Tiềm năng", "Chỉ số" };
        /// <summary>Tab phụ đang chọn ở cột phải của tờ</summary>
        int sub;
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
            if (Sheet) { RenderSheet(g); return; }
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
            StatList(g, sg, 49);
            scroll.Add(sg);

            /* ---- Hành trình ---- */
            scroll.Add(GearUi.SecHead("Hành trình"));
            var hg = Grid2();
            Journey(g, hg, 49);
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

        /// <summary>Các dòng chỉ số; pct là bề rộng mỗi dòng (49 cho hai cột, 100 cho một cột)</summary>
        static void StatList(Game g, VisualElement sg, float pct)
        {
            var c = g.C; var s = g.Player.St;
            void KV2(string k, string v) { var r = Pair(k, v); r.style.width = Length.Percent(pct); sg.Add(r); }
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
        }

        /// <summary>Hành trình: thời gian chơi, quái, boss, trọng thương</summary>
        static void Journey(Game g, VisualElement hg, float pct)
        {
            var c = g.C;
            void P(string k, string v) { var r = Pair(k, v); r.style.width = Length.Percent(pct); hg.Add(r); }
            P("Đã chơi", Fmt.Dur(c.Stat.Time)); P("Trong đó auto", Fmt.Dur(c.Stat.BotTime));
            P("Quái đã hạ", Fmt.Num(c.Stat.Kills)); P("Boss đã hạ", Fmt.Num(c.Stat.Bosses));
            P("Trọng thương", Fmt.Num(c.Stat.Deaths));
        }

        /* =================== Dạng tờ (điện thoại) =================== */

        /// <summary>
        /// Hai khối lấp đầy tờ: giữa là 6 ô to hai bên chân dung 3D lớn (lực chiến đè đáy khung), phải là thẻ đồ khi chạm ô
        /// (nút Tháo ra, Đóng thẻ ghim ở đáy) hoặc tab phụ Tổng quan, Tiềm năng, Chỉ số cuộn riêng.
        /// </summary>
        void RenderSheet(Game g)
        {
            var c = g.C; var sd = Skills.SECTS[c.Sect]; var tone = Theme.Cur;
            var root = GearUi.Cols(); root.style.flexGrow = 1; root.style.flexShrink = 1; root.style.minHeight = 0; root.style.alignItems = Align.Stretch;

            /* ---- Giữa: ô trang bị quanh chân dung ---- */
            var mid = Row(); mid.style.flexGrow = 1; mid.style.flexShrink = 1; mid.style.alignItems = Align.Stretch;
            mid.Add(SheetSlots(g, LEFT));
            var pf = Portrait(c, sd, tone);
            pf.style.height = StyleKeyword.Auto; pf.style.alignSelf = Align.Stretch; pf.style.minWidth = 150; pf.style.marginLeft = pf.style.marginRight = 8;
            var pw = GearUi.El(); Abs(pw, 0, null, 0, 6); pw.style.alignItems = Align.Center;
            pw.Add(GearUi.Cap("Lực chiến", Theme.TX3, 12, 3));
            var pn = Lbl(Fmt.Num(g.Power()), 30, tone.Ac, true); pn.style.unityTextAlign = TextAnchor.MiddleCenter; pw.Add(pn);
            pf.Add(pw);
            mid.Add(pf);
            mid.Add(SheetSlots(g, RIGHT));
            root.Add(mid);

            /* ---- Phải: thẻ đồ hoặc tab phụ ---- */
            var right = GearUi.El(); right.style.width = S_SIDE; right.style.flexShrink = 0; right.style.marginLeft = 10;
            if (sel != null)
            {
                var it = c.Equip[sel]; var k = sel;
                var sc = Scroll(); sc.verticalScroller.style.width = 6;
                GearUi.ArtScale = 0.5f;
                try { sc.Add(GearUi.Card(g, it, "Đang mặc", false, false, null, null, S_SIDE - 14)); }
                finally { GearUi.ArtScale = 1; }
                right.Add(sc);
                var acts = Row(); acts.style.flexShrink = 0; acts.style.marginTop = 6;
                var off = GearUi.BtnDanger("Tháo ra", Act(() => Unequip(g, k)));
                var shut = GearUi.BtnSub("Đóng thẻ", () => { sel = null; Msg = null; Note = null; Host.Refresh(); });
                foreach (var b in new[] { off, shut }) { b.style.height = S_ACT; b.style.flexGrow = 1; b.style.flexBasis = 0; b.style.fontSize = 15; acts.Add(b); }
                right.Add(acts);
            }
            else
            {
                var tabs = Row(); tabs.style.flexShrink = 0; tabs.style.marginBottom = 6; tabs.style.borderBottomWidth = 1; tabs.style.borderBottomColor = Theme.Col(Theme.LINE);
                for (int i = 0; i < SUBS.Length; i++)
                {
                    int k = i;
                    var b = GearUi.Tab(SUBS[i], sub == i, () => { sub = k; Host.Refresh(); });
                    b.style.height = 42; b.style.fontSize = 15; b.style.flexGrow = 1; b.style.flexBasis = 0; b.style.marginRight = 0;
                    if (k == 1 && c.AttrPts > 0) b.text += " •";
                    tabs.Add(b);
                }
                right.Add(tabs);
                var sc = Scroll(); sc.verticalScroller.style.width = 6;
                if (sub == 0) Overview(g, sc);
                else if (sub == 1)
                {
                    var hd = Lbl(c.AttrPts > 0 ? $"{Fmt.Num(c.AttrPts)} điểm chưa cộng" : "Đã cộng hết điểm tiềm năng", 13, c.AttrPts > 0 ? Theme.OK : Theme.TX3, true);
                    hd.style.marginBottom = 6; sc.Add(hd);
                    foreach (var k in Attrs.ATTR_IDS)
                    {
                        var cell = AttrCell(g, k, sd != null && Skills.MainOf(c.Sect, c.Branch) == k);
                        cell.style.width = Length.Percent(100); sc.Add(cell);
                    }
                }
                else StatList(g, sc, 100);
                right.Add(sc);
            }
            root.Add(right);
            Body.Add(root);
            AddMsg();
        }

        /// <summary>Cột ba ô trang bị to, giãn đều theo chiều cao tờ, tên ô nhỏ bên dưới</summary>
        VisualElement SheetSlots(Game g, string[] keys)
        {
            var col = GearUi.El(); col.style.width = S_SLOT + 6; col.style.alignItems = Align.Center; col.style.flexShrink = 0;
            col.style.justifyContent = Justify.SpaceAround;
            foreach (var k in keys)
            {
                var it = g.C.Equip[k]; var key = k;
                var w = GearUi.El(); w.style.alignItems = Align.Center;
                w.Add(GearUi.SlotCell(g, k, it, sel == k, () => { if (it == null) return; sel = sel == key ? null : key; Msg = null; Note = null; Host.Refresh(); }, S_SLOT));
                var l = Lbl(Items.SLOT_NAME[k], 12, it != null ? Theme.TX2 : Theme.TX4); l.style.unityTextAlign = TextAnchor.MiddleCenter; l.style.marginTop = 2;
                w.Add(l);
                col.Add(w);
            }
            return col;
        }

        /// <summary>Tab Tổng quan: phái, cấp, vũ khí dùng được, kinh nghiệm, trùng sinh, tổng chỉ số từ đồ, hành trình</summary>
        static void Overview(Game g, VisualElement sc)
        {
            var c = g.C; var sd = Skills.SECTS[c.Sect]; var tone = Theme.Cur;
            sc.Add(Lbl($"{sd?.Name ?? c.Sect} · cấp {Fmt.Num(c.Lvl)}" + (c.Lvl >= World.LEVEL_MAX ? " (tối đa)" : ""), 16, Theme.TX1, true));
            var wt = ""; var ts = Chars.WeaponTypesOf(c);
            for (int i = 0; i < ts.Count; i++) { var w = Equipment.WEAPON_TYPES[ts[i]]; wt += (i > 0 ? ", " : "") + (w != null ? w.Name.ToLowerInvariant() : ts[i]); }
            var wl = Lbl("Vũ khí dùng được: " + wt, 13, Theme.TX3); wl.style.marginTop = 2; sc.Add(wl);
            double need = World.XpNeed(c.Lvl, c.Rebirth);
            var xr = Row(); xr.style.marginTop = 8;
            var xl = Lbl("Kinh nghiệm", 12, Theme.TX3); xl.style.width = 86; xl.style.flexShrink = 0; xr.Add(xl);
            xr.Add(GearUi.Bar(c.Lvl >= World.LEVEL_MAX ? 1 : (float)(need > 0 ? c.Xp / need : 0), Theme.Col(tone.Ac2), 6));
            sc.Add(xr);
            var xv = Lbl(c.Lvl >= World.LEVEL_MAX ? "Đã đầy" : $"{Fmt.Short(c.Xp)} / {Fmt.Short(need)}, trùng sinh {Fmt.Num(c.Rebirth)} lần", 12, Theme.TX2);
            xv.style.marginTop = 2; sc.Add(xv);
            double atk = 0, def = 0, hp = 0;
            foreach (var k in Items.SLOTS)
            {
                var it = c.Equip[k]; if (!Chars.IsActive(c, it)) continue;
                atk += GearUi.BaseOf(it, "atk"); def += GearUi.BaseOf(it, "def"); hp += GearUi.BaseOf(it, "hp");
            }
            var boxes = Row(); boxes.style.marginTop = 8; boxes.style.alignItems = Align.Stretch;
            boxes.Add(StatBox("Công lực từ đồ", atk)); boxes.Add(StatBox("Phòng thủ từ đồ", def)); boxes.Add(StatBox("Sinh lực từ đồ", hp));
            sc.Add(boxes);
            sc.Add(GearUi.SecHead("Hành trình"));
            Journey(g, sc, 100);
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
