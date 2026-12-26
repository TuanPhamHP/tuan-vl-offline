using System;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Bảng Dung Luyện (docs/thiet-ke/dung-luyen.md mục 4; Data/DungLuyen.cs, Sim/Game.DungLuyen.cs) dựng theo cửa sổ "Dung luyện" của client:
    /// nền trời sao, lò đúc giữa (khung 0 khi chưa chọn, khung 1 lửa bùng khi đã chọn), bốn ô vị trí với cấp; thẻ vị trí có cấp, bậc, thanh kinh
    /// nghiệm, thuộc tính hiện tại và cấp kế, ba ô nguyên liệu (chạm là dung luyện), Luyện nhanh, hay ba vật liệu và Tăng bậc khi chạm trần bậc.
    /// Vị trí đang chọn, câu kết quả là state của giao diện. Chỉ đọc state, bấm là gọi lệnh của Game
    /// </summary>
    public sealed class DungLuyenPanel : GearPanelBase
    {
        public override string Id => "dungluyen";
        public override string Title => "Dung Luyện";
        public override bool InMenu => false;
        public override bool Themed => true;
        public override float Width => 900;

        static int sel; static string result; static bool resultBad;
        /// <summary>Bấm lần thứ nhất của Dung luyện (món đang hỏi) hay Luyện nhanh ("*"): hiện câu xác nhận của client, bấm lần nữa mới làm</summary>
        static string armed;
        /// <summary>Tờ ngang: phần chiều cao tờ dành cho thanh tiêu đề và lề, còn lại cho lò</summary>
        const float SHEET_CHROME = 96;
        public override void OnOpen(Game g) { base.OnOpen(g); result = null; armed = null; }

        /// <summary>DevShot ("dungluyen_*"): "dungluyen_moi" chưa đủ điều kiện; "dungluyen_dang" đã mở, Đầu cấp 7, Y phục chạm trần bậc 0, có nguyên liệu. Chỉ để chụp</summary>
        public static void DevSeed(Game g, string tag)
        {
            var c = g.C; result = null; sel = 0;
            for (int p = 0; p < DungLuyen.PARTS.Length; p++) { c.Mats.Delete(DungLuyen.LvlKey(p)); c.Mats.Delete(DungLuyen.RankKey(p)); c.Mats.Delete(DungLuyen.XpKey(p)); }
            if (tag == "dungluyen_moi") { g.Rev++; return; }
            if (c.Rebirth < DungLuyen.OPEN_REBIRTH) c.Rebirth = DungLuyen.OPEN_REBIRTH;
            if (c.Lvl < DungLuyen.OPEN_LVL) c.Lvl = DungLuyen.OPEN_LVL;
            c.Mats[DungLuyen.LvlKey(0)] = 7; c.Mats[DungLuyen.XpKey(0)] = 4200;
            c.Mats[DungLuyen.LvlKey(1)] = 10;
            c.Mats[DungLuyen.LvlKey(3)] = 3; c.Mats[DungLuyen.XpKey(3)] = 900;
            foreach (var (id, n, _) in DungLuyen.LD_FREE) c.Mats[Shops.MatKey(id, true)] = n * 40;
            if (tag == "dungluyen_bac") sel = 1;
            g.Refresh(); g.Rev++;
        }

        /// <summary>Nút búa đúc của client (铸造按钮.spr) mở bảng, đặt ở bảng Nhân vật cạnh nút Thương Hải Châu</summary>
        public static Button OpenBtn(PanelHost host, float size)
        {
            var b = new Button(() => host?.Open("dungluyen")) { text = "", tooltip = "Tính năng Dung Luyện" };
            b.style.backgroundColor = Color.clear; b.style.flexShrink = 0;
            b.style.borderLeftWidth = b.style.borderRightWidth = b.style.borderTopWidth = b.style.borderBottomWidth = 0;
            b.style.paddingLeft = b.style.paddingRight = b.style.paddingTop = b.style.paddingBottom = 0;
            b.style.marginLeft = 4; b.style.marginRight = b.style.marginTop = b.style.marginBottom = 0;
            b.style.width = b.style.height = size;
            var t = ItemArt.UiPiece("DungLuyen/bua"); if (t != null) { b.style.backgroundImage = t; b.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit; }
            return b;
        }

        static VisualElement El(bool pick = false) => new VisualElement { pickingMode = pick ? PickingMode.Position : PickingMode.Ignore };
        static void Pic(VisualElement e, Texture2D t) { if (t == null) return; e.style.backgroundImage = new StyleBackground(t); e.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit; }
        static Label Txt(string t, int size, string col, bool bold = false) { var l = Lbl(t, size, col, bold); l.style.whiteSpace = WhiteSpace.Normal; l.style.marginTop = 3; return l; }
        static Button Seal(string text, string icon, Action fn, bool ok)
        {
            var b = new Button(fn) { text = "" }; b.style.backgroundColor = Color.clear; b.style.borderLeftWidth = b.style.borderRightWidth = b.style.borderTopWidth = b.style.borderBottomWidth = 0;
            b.style.minWidth = 70; b.style.flexDirection = FlexDirection.Column; b.style.alignItems = Align.Center; b.style.paddingLeft = b.style.paddingRight = 2; b.style.opacity = ok ? 1 : 0.5f;
            var s = UiIcons.Seal(icon, 40); s.pickingMode = PickingMode.Ignore; b.Add(s);
            var l = Lbl(text, 12, "#f6ead0", true); l.pickingMode = PickingMode.Ignore; b.Add(l);
            return b;
        }
        void Say(string r, bool bad) { result = r; resultBad = bad; armed = null; Host.Refresh(); }
        void Ask(string key, string r) { result = r; resultBad = false; armed = key; Host.Refresh(); }

        public override void Render(Game g)
        {
            bool tall = Tall;
            // Tờ ngang thấp (điện thoại xoay ngang): lò co theo chiều cao tờ, bốn ô vị trí xếp dọc bên trái lò; cầm dọc thì ô vị trí ở trên
            float s = tall ? 260 : Sheet && Host.SheetH > 0 ? Mathf.Clamp(Host.SheetH - SHEET_CHROME, 180, 300) : 300;
            var root = El(); root.style.flexDirection = tall ? FlexDirection.Column : FlexDirection.Row; root.style.alignItems = Align.FlexStart;
            var left = El(); left.style.flexShrink = 0;
            if (tall) { left.style.alignItems = Align.Center; left.style.alignSelf = Align.Stretch; left.Add(Parts(g, true)); var fn = Furnace(g, s); fn.style.marginTop = 6; left.Add(fn); }
            else { left.style.flexDirection = FlexDirection.Row; left.style.alignItems = Align.FlexStart; left.Add(Parts(g, false)); var fn = Furnace(g, s); fn.style.marginLeft = 6; left.Add(fn); }
            root.Add(left);
            var card = Card(g); card.style.flexGrow = 1; card.style.flexShrink = 1;
            if (tall) { card.style.marginTop = 8; card.style.alignSelf = Align.Stretch; } else card.style.marginLeft = 12;
            root.Add(card);
            Body.Add(root);
        }

        /// <summary>Bốn ô vị trí: tên, cấp/cấp tối đa của bậc; ô đang chọn viền vàng, ô chưa mặc đồ chữ mờ</summary>
        VisualElement Parts(Game g, bool tall)
        {
            var row = tall ? Row(true) : El(); row.style.justifyContent = tall ? Justify.Center : Justify.FlexStart;
            for (int p = 0; p < DungLuyen.PARTS.Length; p++)
            {
                int pp = p; bool worn = g.C.Equip?[DungLuyen.SLOT[p]] != null;
                var b = Btn($"{DungLuyen.PARTS[p].Name} · {g.DlLvl(p)}/{g.DlCap(p)}", () => { sel = pp; result = null; armed = null; Host.Refresh(); }, sel == p ? "#4a3a1a" : "#1e1a14", 12);
                b.style.color = C(worn ? "#f6ead0" : "#9a8f7c"); b.style.marginRight = 4; b.style.marginBottom = 4; if (!tall) b.style.minWidth = 116;
                if (sel == p) Ui.Border(b, "#ffcf3f", 0.9f, 1);
                row.Add(b);
            }
            return row;
        }

        /// <summary>Lò đúc trên nền trời sao; giữa lò là tranh món đang mặc ở vị trí chọn</summary>
        VisualElement Furnace(Game g, float s)
        {
            var f = El(); f.style.width = f.style.height = s; f.style.flexShrink = 0; Radius(f, 6); f.style.overflow = Overflow.Hidden;
            f.style.backgroundColor = C("#0a1020"); Pic(f, ItemArt.UiPiece("DungLuyen/nen")); f.style.unityBackgroundScaleMode = ScaleMode.StretchToFill;
            var it = g.C.Equip?[DungLuyen.SLOT[sel]];
            var lo = El(); lo.style.position = Position.Absolute; lo.style.left = lo.style.top = 0; lo.style.width = lo.style.height = s;
            Pic(lo, ItemArt.UiPiece(it != null && g.DlOpen ? "DungLuyen/lo_1" : "DungLuyen/lo_0")); f.Add(lo);
            if (it != null)
            {
                float k = s * 0.16f; var ic = El(); ic.style.position = Position.Absolute; ic.style.left = s / 2 - k / 2; ic.style.top = s * 0.42f - k / 2; ic.style.width = ic.style.height = k;
                Pic(ic, ItemArt.Of(it, false)); f.Add(ic);
            }
            return f;
        }

        VisualElement Card(Game g)
        {
            var f = El(); f.style.backgroundColor = C("#14100c", 0.92f); Ui.Border(f, "#5a4326", 1, 1); Radius(f, 6);
            f.style.paddingLeft = f.style.paddingRight = 10; f.style.paddingTop = f.style.paddingBottom = 8;
            int p = sel, l = g.DlLvl(p), r = g.DlRank(p), cap = g.DlCap(p); var part = DungLuyen.PARTS[p];
            var head = Row(); head.style.alignItems = Align.Center;
            var nm = Lbl(part.Name, 16, "#ffcf3f", true); nm.style.flexGrow = 1; head.Add(nm);
            head.Add(Lbl($"Cấp {l}/{cap} · Bậc {r}", 13, "#e8dcc4", true));
            f.Add(head);
            var why = g.DlOpenWhy(); if (why != null) f.Add(Txt(why, 13, "#ff8a7a", true));
            // Thanh kinh nghiệm của cấp kế; chạm trần bậc thì đầy
            double need = l < 200 ? DungLuyen.ExpOf(p, l + 1) : 0, xp = g.DlXp(p);
            float pc = l >= cap ? 1 : need > 0 ? (float)Math.Min(1, xp / need) : 0;
            var bar = El(); bar.style.height = 10; bar.style.marginTop = 6; bar.style.backgroundColor = C("#0e1214"); Radius(bar, 3); bar.style.overflow = Overflow.Hidden;
            var fill = El(); fill.style.height = Length.Percent(100); fill.style.width = Length.Percent(pc * 100); fill.style.backgroundColor = C("#e0a63e"); bar.Add(fill); f.Add(bar);
            f.Add(Txt(l >= cap ? "Kinh nghiệm đã đầy, cần tăng bậc." : $"Kinh nghiệm {Fmt.Num(xp)}/{Fmt.Num(need)} · còn {Fmt.Num(g.DlNeed(p))} tới cấp {cap}", 12, GearUi.DIM));
            // Thuộc tính hiện tại và cấp kế; đỡ đòn, ngự thủ chưa có cơ chế
            if (g.C.Equip?[DungLuyen.SLOT[p]] == null) f.Add(Txt("Chưa mặc đồ ở vị trí này: thuộc tính dung luyện chưa có hiệu lực.", 12, "#ff8a7a"));
            void Attr(string m, double v, double nx)
            {
                bool live = DungLuyen.LiveMagic(m); string tail = live ? "" : " (chưa có tác dụng)";
                string nm = DungLuyen.AttrName(m);
                f.Add(Txt((l > 0 ? $"{nm} {Fmt.Num(v)}" : $"{nm}: Chưa") + tail, 13, live ? "#ffffff" : GearUi.DIM));
                if (l < 200) f.Add(Txt($"Cấp kế: {nm} {Fmt.Num(nx)}", 12, live ? "#8fe07a" : GearUi.DIM));
            }
            Attr(part.M1, DungLuyen.V1At(p, l), DungLuyen.V1At(p, l + 1));
            Attr(part.M2, DungLuyen.V2At(p, l), DungLuyen.V2At(p, l + 1));
            if (result != null) f.Add(Txt(result, 13, resultBad ? "#ff8a7a" : "#8fe07a", true));
            // Vùng dung luyện: ba ô nguyên liệu, chạm ô là dung luyện bằng món đó; ấn Luyện nhanh cho mọi vị trí
            var foot = Row(true); foot.style.alignItems = Align.FlexEnd; foot.style.marginTop = 8;
            if (l < cap)
            {
                foreach (var (id, x) in part.Feed[r])
                {
                    string mid = id; double h = g.GoodsHave(id, true) + g.GoodsHave(id, false);
                    var col = El(true); col.style.alignItems = Align.Center; col.style.width = 78; col.style.marginRight = 4;
                    var pic = Hud.SktPic(id, 44); Hud.SktCorner(pic, Hud.Short(h), h < 1); col.Add(pic);
                    var n1 = Lbl(ItemLooks.Goods(id)?.Name ?? id, 11, "#cfc3ae"); n1.style.whiteSpace = WhiteSpace.Normal; n1.style.unityTextAlign = TextAnchor.UpperCenter; col.Add(n1);
                    col.Add(Lbl($"+{Fmt.Num(x)} mỗi cái", 10, GearUi.DIM));
                    col.AddManipulator(new Clickable(() =>
                    {
                        var w = g.DlFeedWhy(p, mid); if (w != null) { Say(w, true); return; }
                        int l0 = g.DlLvl(p); double n = g.DlUseN(p, mid);
                        // Câu xác nhận của client (599d26c8.txt): bấm lần nữa vào cùng món mới dung luyện
                        if (armed != mid) { Ask(mid, $"Xác nhận tốn {Fmt.Num(n)} {ItemLooks.Goods(mid)?.Name} để dung luyện? Nếu sau khi dung luyện đạt đến cấp tối đa, kinh nghiệm dư ra sẽ biến mất. Chạm lần nữa để dung luyện."); return; }
                        if (g.DlFeed(p, mid)) Say($"Dùng {Fmt.Num(n)} {ItemLooks.Goods(mid)?.Name}" + (g.DlLvl(p) > l0 ? $", lên cấp {g.DlLvl(p)}." : "."), false);
                    }));
                    foot.Add(col);
                }
            }
            else if (r < DungLuyen.MAX_RANK)
            {
                foreach (var (id, n) in part.Up[r])
                {
                    double h = g.GoodsHave(id, true) + g.GoodsHave(id, false);
                    var col = El(); col.style.alignItems = Align.Center; col.style.width = 78; col.style.marginRight = 4;
                    var pic = Hud.SktPic(id, 44); Hud.SktCorner(pic, $"{Hud.Short(h)}/{Fmt.Num(n)}", h < n); col.Add(pic);
                    var n1 = Lbl(ItemLooks.Goods(id)?.Name ?? id, 11, "#cfc3ae"); n1.style.whiteSpace = WhiteSpace.Normal; n1.style.unityTextAlign = TextAnchor.UpperCenter; col.Add(n1);
                    foot.Add(col);
                }
            }
            else f.Add(Txt("Vị trí này đã đạt cấp tối đa.", 13, "#8fe07a", true));
            var sp = El(); sp.style.flexGrow = 1; foot.Add(sp);
            if (l >= cap && r < DungLuyen.MAX_RANK)
                foot.Add(Seal("Tăng bậc", "cuong_hoa", () =>
                {
                    var w = g.DlRankUpWhy(p); if (w != null) { Say(w, true); return; }
                    if (g.DlRankUp(p)) Say($"Tăng bậc xong: dung luyện tiếp tới cấp {g.DlCap(p)}.", false);
                }, g.DlRankUpWhy(p) == null));
            foot.Add(Seal(armed == "*" ? "Xác nhận" : "Luyện nhanh", "luyen_ky", () =>
            {
                var w = g.DlFeedAllWhy(); if (w != null) { Say(w, true); return; }
                // Bảng xác nhận lần hai của client: liệt kê nguyên liệu sẽ dùng, bấm lần nữa mới luyện
                if (armed != "*")
                {
                    var parts = new System.Collections.Generic.List<string>();
                    foreach (var (pp, id, n, _) in g.DlFeedAllPlan()) parts.Add($"{DungLuyen.PARTS[pp].Name}: {Fmt.Num(n)} {ItemLooks.Goods(id)?.Name}");
                    Ask("*", "Luyện nhanh sẽ dùng nguyên liệu trong túi, món khóa trước: " + string.Join("; ", parts) + ". Bấm Xác nhận để luyện."); return;
                }
                double used = g.DlFeedAll(); Say($"Luyện nhanh xong: đã dùng {Fmt.Num(used)} món nguyên liệu.", false);
            }, g.DlFeedAllWhy() == null));
            f.Add(foot);
            return f;
        }
    }
}
