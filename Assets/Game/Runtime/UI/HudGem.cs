using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using LacKiem.Runtime.UI;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Hội thoại Hoàn Nhan Hy Y, Tương Dương (Sim/Game.Gem.cs; luật docs/thiet-ke/da-quy.md, cách bày docs/thiet-ke/giao-dien/da-quy.md mục 2):
    /// dòng đầu là câu NPC hay kết quả vừa bấm, một khu đang chọn và ba ô ở dải đáy (Khảm đá, Ghép đá, Rương May Mắn). Món, lỗ, viên, ô ghép
    /// đang chọn và lần bấm Thay thứ nhất chỉ là trạng thái giao diện, không vào save. Chỉ đọc state, bấm là gọi lệnh của Game
    /// </summary>
    public sealed partial class Hud
    {
        /// <summary>Khu đang chọn (GemTalk.Z_*); −1 là mở tấm, vào Khảm đá</summary>
        int gemZone = -1;
        /// <summary>Món, lỗ (1..3), viên đang chọn ở Khảm đá; đã bấm Thay lần một; ô ghép đang chọn (loại, cấp)</summary>
        Item gemItem; int gemHole; string gemPick; bool gemArm; int gemCellT, gemCellL;
        /// <summary>Lúc hiện câu kết quả (giây thật); quá 4 giây thì trả lại câu NPC (mục 2.5)</summary>
        float gemSayT;
        const float GEM_SAY_S = 4;

        /// <summary>Mở tấm Hoàn Nhan Hy Y hay đóng tấm: về Khảm đá, bỏ mọi lựa chọn</summary>
        void GemReset() { gemZone = -1; gemItem = null; gemHole = 0; gemPick = null; gemArm = false; gemCellT = gemCellL = 0; gemSayT = 0; }
        /// <summary>Hud.Update gọi mỗi khung: câu kết quả đã hiện quá 4 giây thì vẽ lại tấm với câu NPC</summary>
        void GemSayTick()
        {
            if (gemSayT > 0 && Time.realtimeSinceStartup - gemSayT > GEM_SAY_S) { gemSayT = 0; npcSay = null; npcBad = false; npcRev = -1; }
        }

        void GemNpcBox(Game g, Action<string> Say, Action<string> Why)
        {
            var c = g.C; var sh = npcSheet; bool doc = sh.Kind == NpcSheet.Mode.Doc;
            sh.Tall = true;
            var worn = new List<Item>(); var bag = new List<Item>();
            foreach (var kv in c.Equip) if (Gem.Holeable(kv.Value)) worn.Add(kv.Value);
            foreach (var it in c.Bag) if (Gem.Holeable(it)) bag.Add(it);
            bool anyGem = false; foreach (var d in Gem.GEMS) if (GemHave(g, d.Key) > 0) { anyGem = true; break; }
            // Số đỏ (mục 2.1): món còn lỗ trống khi có đá, ô ghép được ngay, lượt thường còn mở được hôm nay
            int holesFree = 0;
            if (anyGem) { foreach (var it in worn) if (GemEmptyHole(it) > 0) holesFree++; foreach (var it in bag) if (GemEmptyHole(it) > 0) holesFree++; }
            int canRen = 0; for (int t = 1; t <= 4; t++) for (int lv = 2; lv <= Gem.COMPOSE_MAX; lv++) if (g.GemComposeWhy(t, lv) == null) canRen++;
            int luckLeft = g.GemLuckyWhy(false) == null ? (int)Math.Max(0, Gem.LUCKY_FREE_MAX - g.GemLuckyToday(false)) : 0;
            var badge = new[] { holesFree, canRen, luckLeft };
            if (DevGem != null) { var tag = DevGem; DevGem = null; GemDevApply(tag, worn, bag); }
            if (gemZone < 0) gemZone = GemTalk.Z_KHAM;

            // Dòng đầu: kết quả vừa bấm (xanh, lý do đỏ), không thì câu NPC theo khu
            if (!string.IsNullOrEmpty(npcSay)) sh.Info(npcSay, npcBad, npcBad ? null : "#8fe07a");
            else sh.Info(gemZone == GemTalk.Z_GHEP ? GemTalk.SAY_REN : gemZone == GemTalk.Z_RUONG ? GemTalk.SAY_MO : worn.Count + bag.Count == 0 ? GemTalk.SAY_NONE : GemTalk.SAY_OPEN);

            switch (gemZone)
            {
                case GemTalk.Z_GHEP: sh.Add(GemGhep(g, doc)); break;
                case GemTalk.Z_RUONG: sh.Add(GemRuong(g, doc)); break;
                default: sh.Add(GemKham(g, worn, bag, doc)); break;
            }
            for (int z0 = 0; z0 < 3; z0++)
            {
                int z = z0; var zd = GemTalk.ZONES[z];
                sh.Svc(zd.Text, () => { gemZone = z; gemArm = false; npcSay = null; npcBad = false; gemSayT = 0; npcRev = -1; }, zd.Icon, on: z == gemZone, badge: badge[z], evenly: doc);
            }
        }

        /// <summary>Bấm một lệnh: thành công thì câu kết quả của lõi lên dòng đầu (xanh), không thì lý do (đỏ); dòng đầu khuất thì thêm toast</summary>
        void GemDo(Func<bool> act, Func<string> why, Game g)
        {
            gemArm = false;
            if (act()) { npcSay = g.GemLastText; npcBad = false; } else { npcSay = why(); npcBad = true; }
            gemSayT = string.IsNullOrEmpty(npcSay) ? 0 : Time.realtimeSinceStartup;
            if (npcSheet.ScrollY > 20 && !string.IsNullOrEmpty(npcSay)) Toast(npcSay);
            npcRev = -1;
        }
        /// <summary>Chọn món, lỗ, viên, ô: bỏ lần bấm Thay thứ nhất và câu kết quả, vẽ lại</summary>
        void GemSel(Action set) { set(); gemArm = false; npcSay = null; npcBad = false; gemSayT = 0; npcRev = -1; }

        static double GemHave(Game g, string key) => g.GoodsHave(key, true) + g.GoodsHave(key, false);
        /// <summary>Lỗ trống đầu tiên của món (1..3); 0 khi không có</summary>
        static int GemEmptyHole(Item it) { for (int k = 1; k <= Gem.MAX_HOLE; k++) if (Game.GemAt(it, k) == Gem.HOLE_EMPTY) return k; return 0; }
        /// <summary>Lỗ chọn sẵn khi chọn món: lỗ trống đầu tiên, không có thì lỗ đục kế tiếp, đủ ba viên thì lỗ 1</summary>
        static int GemDefaultHole(Item it) { int e = GemEmptyHole(it); if (e > 0) return e; int n = Gem.Holes(it) + 1; return n <= Gem.MAX_HOLE ? n : 1; }
        /// <summary>Tên chỉ số mà loại đá t cho ở ô part (tiêu đề cột): chữ hiệu ứng của viên cấp 1 bỏ phần trị số</summary>
        static string GemAttrName(int t, int part)
        {
            var d = Gem.Def(Gem.Key(t, 1)); if (d.Magic[part] == "state_poison_damage") return "Độc sát";
            var parts = Gem.Text(d, part).Split(new[] { ", " }, StringSplitOptions.None);
            for (int i = 0; i < parts.Length; i++) { var s = parts[i]; int j = Math.Max(s.LastIndexOf(" +", StringComparison.Ordinal), s.LastIndexOf(" -", StringComparison.Ordinal)); if (j > 0) parts[i] = s.Substring(0, j); }
            return string.Join(", ", parts);
        }

        /* ---------- Phần tử dựng sẵn ---------- */

        /// <summary>Khu nền hàng như hội thoại Liên Chi</summary>
        static VisualElement GemFrame(bool grow = false) { var f = SktFrame(); if (grow) { f.style.flexGrow = 1; f.style.flexShrink = 1; f.style.minWidth = 0; } return f; }
        /// <summary>Ô chọn được: nền vàng mờ và gạch vàng dưới khi đang chọn</summary>
        static VisualElement GemPickable(VisualElement e, bool on, Action fn)
        {
            e.pickingMode = PickingMode.Position; Radius(e, 4);
            if (on)
            {
                e.style.backgroundColor = C("#e2b65a", 0.16f);
                var bar = new VisualElement { pickingMode = PickingMode.Ignore }; bar.style.position = Position.Absolute; bar.style.left = 6; bar.style.right = 6; bar.style.bottom = 0; bar.style.height = 3;
                bar.style.backgroundColor = C("#e2b65a"); e.Add(bar);
            }
            e.AddManipulator(new Clickable(fn));
            return e;
        }
        /// <summary>Chấm trạng thái lỗ dưới ô món: chấm đặc màu loại đá, vòng vàng rỗng, vòng đứt nét mờ</summary>
        static VisualElement GemDot(double v)
        {
            var d = Gem.DefP(v);
            if (d != null) { var e = new VisualElement { pickingMode = PickingMode.Ignore }; e.style.width = e.style.height = 9; Radius(e, 5); e.style.backgroundColor = C(Theme.GEM[d.Type]); return e; }
            var r = GearUi.GemRing(10, v >= Gem.HOLE_EMPTY ? GearUi.GEM_GOLD : "#9a8f7c", v < Gem.HOLE_EMPTY, 1.5f); if (v < Gem.HOLE_EMPTY) r.style.opacity = 0.6f; return r;
        }
        /// <summary>Nút có số Vật phẩm Xu và icon xu dưới chữ (Tháo)</summary>
        static Button GemBtnXu(string text, string icon, double xu, Action fn, bool ok)
        {
            var b = SktBtn(text, icon, fn, ok);
            var r = RowOf(); r.style.justifyContent = Justify.Center;
            r.Add(Ui.Lbl(Fmt.Num(xu), 12, "#ffe6a8", true));
            var ic = new VisualElement { pickingMode = PickingMode.Ignore }; ic.style.width = ic.style.height = 14; ic.style.marginLeft = 2;
            var tex = ItemArt.Goods(TrangBiBoCt.XU, true); if (tex != null) { ic.style.backgroundImage = new StyleBackground(tex); ic.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit; }
            r.Add(ic); b.Add(r);
            return b;
        }
        static Label GemText(string t, int size = 14, string col = "#f6ead0") { var l = Ui.Lbl(t, size, col); l.style.whiteSpace = WhiteSpace.Normal; return l; }

        /* ---------- Khảm đá (mục 2.2) ---------- */

        VisualElement GemKham(Game g, List<Item> worn, List<Item> bag, bool doc)
        {
            if (worn.Count + bag.Count == 0)
            {
                var f0 = GemFrame(); f0.Add(GemText(GemTalk.NONE_SETS)); f0.Add(Note(GemTalk.NONE_NOTE)); return f0;
            }
            // Món đang chọn mà không còn (bán, cất, tháo) thì chọn lại: món đầu tiên có lỗ trống, không có thì món đầu danh sách
            if (gemItem == null || (!worn.Contains(gemItem) && !bag.Contains(gemItem)))
            {
                gemItem = null;
                foreach (var it in worn) if (gemItem == null && GemEmptyHole(it) > 0) gemItem = it;
                foreach (var it in bag) if (gemItem == null && GemEmptyHole(it) > 0) gemItem = it;
                gemItem ??= worn.Count > 0 ? worn[0] : bag[0];
                gemHole = GemDefaultHole(gemItem); gemArm = false;
            }
            if (gemHole < 1 || gemHole > Gem.MAX_HOLE) gemHole = GemDefaultHole(gemItem);
            var wrap = new VisualElement { pickingMode = PickingMode.Ignore }; wrap.style.flexDirection = doc ? FlexDirection.Column : FlexDirection.Row; wrap.style.alignItems = Align.FlexStart;

            // Khối 1: chọn món, hai nhóm Đang mặc, Hành trang
            var list = GemFrame(); if (!doc) { list.style.width = 232; list.style.flexShrink = 0; } else list.style.alignSelf = Align.Stretch;
            foreach (var (title, items) in new[] { (GemTalk.WORN, worn), (GemTalk.BAG, bag) })
            {
                if (items.Count == 0) continue;
                var h = Ui.Lbl(title, 13, "#c9a24a", true); h.style.marginTop = list.childCount > 0 ? 8 : 0; h.style.marginBottom = 4; list.Add(h);
                var grid = RowOf(true); grid.style.alignItems = Align.FlexStart;
                foreach (var it0 in items)
                {
                    var it = it0; var cell = new VisualElement(); cell.style.width = 64; cell.style.paddingTop = 4; cell.style.paddingBottom = 6; cell.style.alignItems = Align.Center; cell.style.marginRight = 4; cell.style.marginBottom = 4;
                    var pic = new VisualElement { pickingMode = PickingMode.Ignore }; pic.style.width = pic.style.height = 52; pic.style.backgroundColor = C("#0b0807"); Ui.Border(pic, Theme.QHex(it.Q), 1, it.Q >= 3 ? 2 : 1); Radius(pic, 4);
                    var tex = ItemArt.Of(it, true); if (tex != null) { pic.style.backgroundImage = new StyleBackground(tex); pic.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit; }
                    cell.Add(pic);
                    var dots = RowOf(); dots.style.marginTop = 4; dots.style.justifyContent = Justify.Center;
                    for (int k = 1; k <= Gem.MAX_HOLE; k++) { var dt = GemDot(Game.GemAt(it, k)); dt.style.marginLeft = dt.style.marginRight = 2; dots.Add(dt); }
                    cell.Add(dots);
                    grid.Add(GemPickable(cell, it == gemItem, () => GemSel(() => { gemItem = it; gemHole = GemDefaultHole(it); })));
                }
                list.Add(grid);
            }
            wrap.Add(list);

            var right = new VisualElement { pickingMode = PickingMode.Ignore }; right.style.flexGrow = 1; right.style.flexShrink = 1; right.style.minWidth = 0;
            if (doc) { right.style.alignSelf = Align.Stretch; right.style.marginTop = 8; }
            right.Add(GemHolesBlock(gemItem));
            var act = GemActBlock(g, gemItem, gemHole, doc); if (act != null) { act.style.marginTop = 8; right.Add(act); }
            wrap.Add(right);
            return wrap;
        }

        /// <summary>Khối 2: tên món, "{ô} · đã đục {n}/3 lỗ", ba thẻ lỗ bằng nhau</summary>
        VisualElement GemHolesBlock(Item it)
        {
            var f = GemFrame(); int part = Gem.PartOf(it.Slot), holes = Gem.Holes(it), next = holes + 1;
            var head = RowOf(); head.style.marginBottom = 8;
            var nm = Ui.Lbl(Items.ItemName(it), 15, Theme.QHex(it.Q), true); nm.style.flexGrow = 1; nm.style.flexShrink = 1; nm.style.overflow = Overflow.Hidden; head.Add(nm);
            var info = Ui.Lbl(string.Format(GemTalk.HOLES_HEAD, Gem.PART_NAME[part], holes) + (it.Bind == true ? GemTalk.HOLES_LOCK : ""), 13, "#cfc3ae"); info.style.flexShrink = 0; info.style.marginLeft = 8; head.Add(info);
            f.Add(head);
            var row = RowOf(); row.style.alignItems = Align.Stretch;
            for (int k0 = 1; k0 <= Gem.MAX_HOLE; k0++)
            {
                int k = k0; double v = Game.GemAt(it, k); var d = Gem.DefP(v);
                var card = new VisualElement(); card.style.flexGrow = 1; card.style.flexBasis = 0; card.style.minWidth = 0; card.style.alignItems = Align.Center;
                card.style.paddingTop = 8; card.style.paddingBottom = 10; card.style.paddingLeft = card.style.paddingRight = 4; if (k > 1) card.style.marginLeft = 6;
                Border(card, k == gemHole ? "#e2b65a" : "#3a2d1e", 1);
                VisualElement ring; string l1, l2 = null, c1 = "#f6ead0", c2 = "#bfb4a0"; float op = 1;
                if (d != null)
                {
                    var gc = C(Theme.GEM[d.Type]);
                    ring = GearUi.GemRing(52, Theme.GEM[d.Type], false, 2, new Color(gc.r, gc.g, gc.b, 0.18f));
                    var pic = new VisualElement { pickingMode = PickingMode.Ignore }; pic.style.position = Position.Absolute; pic.style.left = pic.style.top = 8; pic.style.width = pic.style.height = 36;
                    var tex = ItemArt.Goods(d.Key, true); if (tex != null) { pic.style.backgroundImage = new StyleBackground(tex); pic.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit; }
                    ring.Add(pic);
                    l1 = GemTalk.Short(d.Type, d.Lv); l2 = Gem.Text(d, part); c2 = Theme.GEM[d.Type];
                }
                else if (v >= Gem.HOLE_EMPTY) { ring = GearUi.GemRing(52, GearUi.GEM_GOLD, false); l1 = GemTalk.H_EMPTY; l2 = GemTalk.H_EMPTY_S; }
                else if (k == next && Gem.HoleCost(it, k).N > 0) { ring = GearUi.GemRing(52, "#bfb4a0", true); l1 = GemTalk.H_NEXT; l2 = GemTalk.H_NEXT_S; }
                else if (k > next && Gem.HoleCost(it, k).N > 0) { ring = GearUi.GemRing(52, "#8a8070", true); l1 = GemTalk.H_LATER; l2 = string.Format(GemTalk.H_LATER_S, next); op = 0.75f; }
                else { ring = GearUi.GemRing(52, "#6b6b6b", true); l1 = GemTalk.H_NEVER; c1 = "#8a8070"; op = 0.5f; }
                ring.style.opacity = op; card.Add(ring);
                var t1 = Ui.Lbl(l1, 13, c1, true); t1.style.marginTop = 6; t1.style.unityTextAlign = TextAnchor.UpperCenter; card.Add(t1);
                if (!string.IsNullOrEmpty(l2)) { var t2 = Ui.Lbl(l2, 12, c2); t2.style.whiteSpace = WhiteSpace.Normal; t2.style.unityTextAlign = TextAnchor.UpperCenter; t2.style.marginTop = 2; card.Add(t2); }
                row.Add(GemPickable(card, k == gemHole, () => GemSel(() => gemHole = k)));
            }
            f.Add(row);
            return f;
        }

        /// <summary>Khối 3: thao tác cho lỗ đang chọn; dòng kết quả trên cùng, nút ấn ở góc phải trên. null khi lỗ không đục được</summary>
        VisualElement GemActBlock(Game g, Item it, int k, bool doc)
        {
            int part = Gem.PartOf(it.Slot), next = Gem.Holes(it) + 1; double v = Game.GemAt(it, k);
            var f = GemFrame();
            var top = RowOf(); top.style.alignItems = Align.FlexStart;
            var txt = new VisualElement { pickingMode = PickingMode.Ignore }; txt.style.flexGrow = 1; txt.style.flexShrink = 1; txt.style.minWidth = 0; txt.style.paddingTop = 4;
            var btns = RowOf(); btns.style.flexShrink = 0; btns.style.marginLeft = 8;
            top.Add(txt); top.Add(btns); f.Add(top);
            if (v < Gem.HOLE_EMPTY)
            {
                if (k != next) { txt.Add(GemText(string.Format(GemTalk.LATER, next, k))); return f; }
                var (n, lv) = Gem.HoleCost(it, k); if (!(n > 0)) return null;
                // Đục lỗ: bốn icon "đang có/cần", loại thiếu thì số đỏ và câu thiếu
                var lack = new List<string>();
                for (int t = 1; t <= 4; t++) { double h = GemHave(g, Gem.Key(t, lv)); if (h < n) lack.Add($"{Fmt.Num(n - h)} {GemTalk.Short(t, lv)}"); }
                string line = string.Format(GemTalk.DUC_LINE, k) + " " + (lack.Count > 0 ? $"<color=#ff8a7a>{string.Format(GemTalk.DUC_LACK, string.Join(", ", lack))}</color>" : GemTalk.DUC_OK);
                txt.Add(GemText(line));
                var icons = RowOf(true); icons.style.marginTop = 8;
                for (int t = 1; t <= 4; t++)
                {
                    double h = GemHave(g, Gem.Key(t, lv));
                    var col = new VisualElement { pickingMode = PickingMode.Ignore }; col.style.alignItems = Align.Center; col.style.width = 76;
                    var pic = SktPic(Gem.Key(t, lv), 48); SktCorner(pic, $"{Short(h)}/{Fmt.Num(n)}", h < n); col.Add(pic);
                    var nl = Ui.Lbl(GemTalk.TYPE[t], 12, Theme.GEM[t]); nl.style.marginTop = 3; col.Add(nl);
                    icons.Add(col);
                }
                f.Add(icons);
                btns.Add(SktBtn(string.Format(GemTalk.DUC_BTN, k), "kham", () => GemDo(() => g.GemHole(it), () => g.GemHoleWhy(it), g), g.GemHoleWhy(it) == null, 84));
                return f;
            }
            // Khảm, thay, tháo: bốn cột theo loại đá, viên cấp cao trước; chọn sẵn viên cấp cao nhất
            var cur = Gem.DefP(v);
            if (gemPick != null && GemHave(g, gemPick) <= 0) gemPick = null;
            if (gemPick == null)
            {
                GemDef best = null;
                foreach (var d in Gem.GEMS) if (GemHave(g, d.Key) > 0 && (best == null || d.Lv > best.Lv)) best = d;
                gemPick = best?.Key;
            }
            var pd = gemPick != null ? Gem.Def(gemPick) : null;
            if (pd == null) txt.Add(GemText(GemTalk.NO_GEM, 14, "#ff8a7a"));
            else if (gemArm && cur != null) txt.Add(GemText(string.Format(GemTalk.KHAM_ARM, cur.Name), 14, "#ff8a7a"));
            else
            {
                txt.Add(GemText($"<b><color={Theme.GEM[pd.Type]}>{pd.Name}</color></b>: {Gem.Text(pd, part)}"));
                string sub = cur != null ? string.Format(GemTalk.KHAM_SWAP, GemTalk.Short(cur.Type, cur.Lv)) : it.Bind != true ? GemTalk.KHAM_LOCK : null;
                if (sub != null) txt.Add(Note(sub));
            }
            if (cur != null)
            {
                int kk = k;
                btns.Add(GemBtnXu(GemTalk.THAO_BTN, "bo", cur.Remove, () => GemDo(() => g.GemRemove(it, kk), () => g.GemRemoveWhy(it, kk), g), g.GemRemoveWhy(it, k) == null));
            }
            if (pd != null)
            {
                string key = pd.Key; int kk = k; bool ok = g.GemInsertWhy(it, k, key) == null;
                if (cur == null) btns.Add(SktBtn(GemTalk.KHAM_BTN, "kham", () => GemDo(() => g.GemInsert(it, kk, key), () => g.GemInsertWhy(it, kk, key), g), ok));
                else
                {
                    var b = SktBtn(gemArm ? GemTalk.THAY_ARM_BTN : GemTalk.THAY_BTN, "doi", () =>
                    {
                        if (!gemArm && g.GemInsertWhy(it, kk, key) == null) { gemArm = true; npcSay = null; gemSayT = 0; npcRev = -1; }
                        else GemDo(() => g.GemInsert(it, kk, key), () => g.GemInsertWhy(it, kk, key), g);
                    }, ok);
                    if (gemArm) foreach (var ch in b.Children()) if (ch is Label lb) lb.style.color = C("#ff8a7a");
                    btns.Add(b);
                }
            }
            if (pd == null) return f;
            var cols = RowOf(); cols.style.alignItems = Align.Stretch; cols.style.marginTop = 8; if (doc) cols.style.flexWrap = Wrap.Wrap;
            for (int t = 1; t <= 4; t++)
            {
                var col = new VisualElement { pickingMode = PickingMode.Ignore }; col.style.flexGrow = 1; col.style.flexBasis = doc ? Length.Percent(46) : 0; col.style.minWidth = 0;
                col.style.marginRight = 6; col.style.marginBottom = 6; col.style.paddingLeft = col.style.paddingRight = 6; col.style.paddingTop = 4; col.style.paddingBottom = 6;
                col.style.backgroundColor = C("#120d09", 0.8f); Radius(col, 4);
                var hd = Ui.Lbl(GemAttrName(t, part), 12, Theme.GEM[t], true); hd.style.whiteSpace = WhiteSpace.Normal; hd.style.marginBottom = 4; col.Add(hd);
                var grid = RowOf(true);
                for (int lv = Gem.COMPOSE_MAX; lv >= 1; lv--)
                {
                    var key = Gem.Key(t, lv); double h = GemHave(g, key); if (h <= 0) continue;
                    var cell = new VisualElement(); cell.style.paddingLeft = cell.style.paddingRight = 2; cell.style.paddingTop = 2; cell.style.paddingBottom = 5; cell.style.marginRight = 2;
                    var pic = SktPic(key, 42); SktCorner(pic, Short(h));
                    var lvl = Ui.Lbl(Fmt.Num(lv), 12, "#ffffff", true); lvl.style.position = Position.Absolute; lvl.style.left = 3; lvl.style.top = 0;
                    lvl.style.unityTextOutlineWidth = 1; lvl.style.unityTextOutlineColor = Color.black; pic.Add(lvl);
                    cell.Add(pic);
                    grid.Add(GemPickable(cell, key == gemPick, () => GemSel(() => gemPick = key)));
                }
                if (grid.childCount == 0) grid.Add(Ui.Lbl(GemTalk.KHAM_EMPTY_COL, 12, "#7d7364"));
                col.Add(grid); cols.Add(col);
            }
            f.Add(cols);
            return f;
        }

        /* ---------- Ghép đá (mục 2.3) ---------- */

        VisualElement GemGhep(Game g, bool doc)
        {
            // Chọn sẵn ô cấp cao nhất ghép được; không có thì Huyết Trích cấp 2
            if (gemCellT < 1)
            {
                gemCellT = 1; gemCellL = 2; bool found = false;
                for (int lv = Gem.COMPOSE_MAX; lv >= 2 && !found; lv--)
                    for (int t = 1; t <= 4; t++) if (g.GemComposeWhy(t, lv) == null) { gemCellT = t; gemCellL = lv; found = true; break; }
            }
            var wrap = new VisualElement { pickingMode = PickingMode.Ignore }; wrap.style.flexDirection = doc ? FlexDirection.Column : FlexDirection.Row; wrap.style.alignItems = Align.FlexStart;
            var tbl = GemFrame(); if (!doc) tbl.style.flexShrink = 0; else tbl.style.alignSelf = Align.Stretch;
            float cs = doc ? 40 : 44;
            for (int t0 = 1; t0 <= 4; t0++)
            {
                int t = t0; var row = RowOf(); row.style.marginBottom = 4;
                var nl = Ui.Lbl(GemTalk.TYPE[t], 13, Theme.GEM[t], true); nl.style.width = doc ? 74 : 92; nl.style.flexShrink = 0; row.Add(nl);
                for (int lv0 = 1; lv0 <= Gem.COMPOSE_MAX; lv0++)
                {
                    int lv = lv0; var key = Gem.Key(t, lv); double h = GemHave(g, key);
                    var cell = new VisualElement(); cell.style.paddingLeft = cell.style.paddingRight = 2; cell.style.paddingTop = 2; cell.style.paddingBottom = 5;
                    var pic = SktPic(key, cs, h <= 0); if (h > 0) SktCorner(pic, Short(h));
                    if (lv > 1 && g.GemComposeWhy(t, lv) == null)
                    {
                        var dot = new VisualElement { pickingMode = PickingMode.Ignore }; dot.style.position = Position.Absolute; dot.style.right = -2; dot.style.top = -2; dot.style.width = dot.style.height = 9;
                        Radius(dot, 5); dot.style.backgroundColor = C("#8fe07a"); pic.Add(dot);
                    }
                    cell.Add(pic);
                    row.Add(GemPickable(cell, t == gemCellT && lv == gemCellL, () => GemSel(() => { gemCellT = t; gemCellL = lv; })));
                }
                tbl.Add(row);
            }
            wrap.Add(tbl);

            var side = GemFrame(true); if (doc) { side.style.alignSelf = Align.Stretch; side.style.marginTop = 8; }
            int T = gemCellT, L = gemCellL;
            if (L <= 1) { side.Add(GemText(GemTalk.GHEP_LV1)); wrap.Add(side); return wrap; }
            var lo = Gem.Def(Gem.Key(T, L - 1)); var hi = Gem.Def(Gem.Key(T, L)); double have = GemHave(g, lo.Key), mx = g.GemComposeMax(T, L);
            var pr = RowOf();
            var p1 = SktPic(lo.Key, 52); SktCorner(p1, $"{Short(have)}/{Fmt.Num(Gem.COMPOSE_NEED)}", have < Gem.COMPOSE_NEED); pr.Add(p1); pr.Add(Arrow());
            var p2 = SktPic(hi.Key, 52); SktCorner(p2, "1"); pr.Add(p2);
            side.Add(pr);
            var hn = Ui.Lbl(hi.Name, 15, Theme.GEM[T], true); hn.style.marginTop = 6; side.Add(hn);
            string fee = Economy.Money(TrangBiBo.Money(Gem.COMPOSE_GOLD[L]));
            double miss = Gem.COMPOSE_NEED - have;
            if (miss > 0) side.Add(Note(string.Format(GemTalk.GHEP_LACK, Fmt.Num(miss), GemTalk.Short(T, L - 1)), true));
            else if (mx < 1) side.Add(Note(string.Format(GemTalk.GHEP_MONEY, fee), true));
            else side.Add(Note(string.Format(GemTalk.GHEP_FEE, fee)));
            var btns = RowOf(); btns.style.marginTop = 6;
            btns.Add(SktBtn(GemTalk.GHEP_ONE, "ren", () => GemDo(() => g.GemCompose(T, L, 1), () => g.GemComposeWhy(T, L, 1), g), g.GemComposeWhy(T, L, 1) == null));
            if (mx > 1) btns.Add(SktBtn(string.Format(GemTalk.GHEP_ALL, Fmt.Num(mx)), "mo_het", () => GemDo(() => g.GemCompose(T, L, mx), () => g.GemComposeWhy(T, L, mx), g), true, 84));
            side.Add(btns);
            wrap.Add(side);
            return wrap;
        }

        /* ---------- Rương May Mắn (mục 2.4) ---------- */

        VisualElement GemRuong(Game g, bool doc)
        {
            var f = GemFrame(); double hc = GemHave(g, VanSuc.HUAN_CHUONG);
            foreach (bool ib0 in new[] { false, true })
            {
                bool ib = ib0; double max = ib ? Gem.LUCKY_IB_MAX : Gem.LUCKY_FREE_MAX, left = Math.Max(0, max - g.GemLuckyToday(ib)), cost = ib ? Gem.LUCKY_IB_COST : Gem.LUCKY_FREE_COST;
                var row = new VisualElement { pickingMode = PickingMode.Ignore }; row.style.flexDirection = doc ? FlexDirection.Column : FlexDirection.Row; row.style.alignItems = doc ? Align.Stretch : Align.Center;
                if (ib) { row.style.marginTop = 10; row.style.paddingTop = 10; row.style.borderTopWidth = 1; row.style.borderTopColor = C("#5a4326"); }
                var info = RowOf(); info.style.flexGrow = 1; info.style.flexShrink = 1; info.style.minWidth = 0; info.style.alignItems = Align.FlexStart;
                info.Add(SktPic(Gem.Key(3, 3), 52, false, Theme.QHex(ib ? 3 : 2)));
                var col = new VisualElement { pickingMode = PickingMode.Ignore }; col.style.flexGrow = 1; col.style.flexShrink = 1; col.style.minWidth = 0; col.style.marginLeft = 10;
                col.Add(Ui.Lbl(ib ? GemTalk.LB_IB : GemTalk.LB_FREE, 15, "#f6ead0", true));
                var line = RowOf(true); line.style.marginTop = 2;
                line.Add(Ui.Lbl(string.Format(GemTalk.LB_LINE, Fmt.Num(left), Fmt.Num(max), Fmt.Num(cost)), 12, "#cfc3ae"));
                var ic = new VisualElement { pickingMode = PickingMode.Ignore }; ic.style.width = ic.style.height = 16; ic.style.marginLeft = 3; ic.style.marginRight = 4;
                var tex = ItemArt.Goods(VanSuc.HUAN_CHUONG, true); if (tex != null) { ic.style.backgroundImage = new StyleBackground(tex); ic.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit; }
                line.Add(ic); line.Add(Ui.Lbl(string.Format(GemTalk.LB_HAVE, Fmt.Num(hc)), 12, "#cfc3ae"));
                col.Add(line);
                // Tỉ lệ từng cấp tính từ trọng số lúc chạy (bốn loại như nhau nên chia theo cấp)
                var w = ib ? Gem.LUCKY_IB_W : Gem.LUCKY_FREE_W; double sum = 0; for (int lv = 1; lv <= 6; lv++) sum += w[lv];
                var rates = RowOf(true); rates.style.marginTop = 4;
                for (int lv = 1; lv <= 6; lv++)
                {
                    var rl = Ui.Lbl($"{string.Format(GemTalk.LB_RATE, lv)} <b>{GemPct(w[lv] / sum * 100)}%</b>", 12, "#e8dcc4"); rl.style.marginRight = 10; rates.Add(rl);
                }
                col.Add(rates);
                info.Add(col); row.Add(info);
                var btns = RowOf(); btns.style.flexShrink = 0; if (doc) { btns.style.justifyContent = Justify.FlexEnd; btns.style.marginTop = 4; } else btns.style.marginLeft = 8;
                foreach (var n0 in ib ? new[] { 1.0, 10.0 } : new[] { 1.0 })
                {
                    double n = n0;
                    btns.Add(SktBtn(string.Format(GemTalk.LB_BTN, Fmt.Num(n)), n > 1 ? "mo_het" : "mo", () => GemDo(() => g.GemLucky(ib, n) != null, () => g.GemLuckyWhy(ib, n), g), g.GemLuckyWhy(ib, n) == null));
                }
                row.Add(btns);
                f.Add(row);
            }
            return f;
        }
        /* ---------- DevShot ---------- */

        /// <summary>Cảnh DevShot chờ áp lần dựng hội thoại kế tiếp (GemDevSeed)</summary>
        public static string DevGem;
        static Item devHelm, devArmor;
        /// <summary>
        /// DevShot "gem_*": dựng sẵn mũ có lỗ đang mặc (lỗ 1 Hổ Phách 5, lỗ 2 trống, lỗ 3 chưa đục), một món có lỗ trong hành trang (áo, không mặc
        /// được thì quần, nhẫn, vũ khí; lỗ 1 trống; "gem_the" thì lỗ 1 Nguyệt Bạch 4, lỗ 2 trống, món lên đầu túi), một loạt đá, Huân chương, tiền; "gem_trong" thì chưa có món nào. Áp khu và lựa
        /// chọn ở GemDevApply. Chỉ để chụp, không lưu
        /// </summary>
        public static void GemDevSeed(Game g, string tag)
        {
            var c = g.C; DevGem = tag; if (tag == "gem_trong") return;
            if (!Jx2Items.Loaded) return;
            Item Make(string slot)
            {
                foreach (var k in Gem.HOLES.Keys)
                {
                    var t = Jx2Items.Get(k); if (t == null || t.Slot != slot || t.Lvl > c.Lvl) continue;
                    var it = Items.FromTpl(t, c.NextId++, c.Sect); if (Chars.CanEquip(c, it)) return it;
                }
                return null;
            }
            if (devHelm == null) { devHelm = Make("helm"); if (devHelm != null) { devHelm.Q = 3; c.Equip["helm"] = devHelm; } }
            if (devArmor == null) { devArmor = Make("armor") ?? Make("pants") ?? Make("ring") ?? Make("weapon"); if (devArmor != null) { devArmor.Q = 2; c.Bag.Insert(0, devArmor); } }
            if (devHelm != null) devHelm.Gem = new List<double> { Gem.Def(Gem.Key(3, 5)).P, Gem.HOLE_EMPTY, Gem.HOLE_NONE };
            if (devArmor != null) devArmor.Gem = new List<double> { Gem.HOLE_EMPTY, Gem.HOLE_NONE, Gem.HOLE_NONE };
            if (devArmor != null && tag == "gem_the") { devArmor.Gem[0] = Gem.Def(Gem.Key(2, 4)).P; devArmor.Gem[1] = Gem.HOLE_EMPTY; c.Bag.Remove(devArmor); c.Bag.Insert(0, devArmor); }
            void Set(int t, int lv, double n) => c.Mats[Shops.MatKey(Gem.Key(t, lv), false)] = n;
            for (int t = 1; t <= 4; t++) for (int lv = 1; lv <= 9; lv++) Set(t, lv, 0);
            Set(1, 1, 7); Set(1, 3, 6); Set(2, 2, 3); Set(2, 3, 2); Set(3, 4, 1); Set(4, 2, 9); Set(4, 1, 2);
            // Đục lỗ 2 của áo: "gem_duc" đủ cả bốn loại, "gem_thieu" thiếu hai loại
            if (devArmor != null && (tag == "gem_duc" || tag == "gem_thieu"))
            {
                var (n, lv) = Gem.HoleCost(devArmor, 2);
                for (int t = 1; t <= 4; t++) Set(t, lv, tag == "gem_thieu" && t % 2 == 0 ? Math.Max(0, n - 1 - t / 2) : n);
            }
            c.Mats[Shops.MatKey(VanSuc.HUAN_CHUONG, false)] = 37; c.Money = Math.Max(c.Money, 5e7);
            g.Refresh(); g.Rev++;
        }
        /// <summary>Áp cảnh DevShot vào khu và lựa chọn của hội thoại (sau khi OpenNpc đã đặt lại)</summary>
        void GemDevApply(string tag, List<Item> worn, List<Item> bag)
        {
            gemZone = tag == "gem_ghep" ? GemTalk.Z_GHEP : tag == "gem_ruong" ? GemTalk.Z_RUONG : GemTalk.Z_KHAM;
            if (tag == "gem_duc" || tag == "gem_thieu") { gemItem = devArmor; gemHole = 2; }
            else if (tag == "gem_thay") { gemItem = devHelm; gemHole = 1; gemPick = Gem.Key(1, 3); gemArm = true; }
            else if (tag == "gem_kham") { gemItem = devHelm; gemHole = 2; }
        }

        /// <summary>Phần trăm tối đa ba chữ số thập phân, dấu phẩy thập phân</summary>
        static string GemPct(double p) => Math.Round(p, 3).ToString("0.###", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',');
    }
}
