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
    /// Hội thoại Liên Chi, Biện Kinh (docs/thiet-ke/giao-dien/su-kien-thang.md mục 2; luật ở Sim/Game.SuKienThang.cs): dòng đầu là câu của
    /// Liên Chi hay kết quả vừa bấm, khung tiến độ ba loại bánh luôn thấy, một khu đang chọn (Mở hộp, Đổi bánh, Dùng bánh, Quà mốc) và bốn ô ở dải
    /// đáy kèm số đỏ. Chỉ đọc state, bấm là gọi lệnh của Game; chữ ở Data/SuKienThangTalk.cs
    /// </summary>
    public sealed partial class Hud
    {
        /// <summary>Khu đang chọn (SuKienThangTalk.Z_*); −1 là chưa chọn (mở tấm thì chọn theo số đỏ, đang mở thì không tự nhảy)</summary>
        int sktZone = -1;

        void SktNpcBox(Game g, Action<string> Say, Action<string> Why)
        {
            var c = g.C; var mo = g.SktNow; var sh = npcSheet; bool doc = sh.Kind == NpcSheet.Mode.Doc, pc = sh.Kind == NpcSheet.Mode.Pc;
            sh.Tall = true;
            // Vai trò cạnh tên: "{sự kiện} · còn {n} ngày"
            var now = DateTimeOffset.FromUnixTimeMilliseconds((long)c.Epoch).ToOffset(TimeSpan.FromHours(Economy.TZ_OFFSET_H));
            int dim = DateTime.DaysInMonth(now.Year, now.Month), left = dim - now.Day;
            sh.SetRole(left <= 0 ? string.Format(SuKienThangTalk.ROLE_LAST, mo.Name) : string.Format(SuKienThangTalk.ROLE_DAYS, mo.Name, left));

            double Have(string id) => g.GoodsHave(id, true) + g.GoodsHave(id, false);
            bool lvlOk = c.Rebirth * 100 + c.Lvl >= SuKienThang.LVL;
            double box = Have(SuKienThang.HOP), m1 = Have(mo.Mat(1)), m2 = Have(mo.Mat(2)), m3 = Have(mo.Mat(3)), tdn = Have(SuKienThang.TDN);
            double cA = Have(mo.Cake(1)), cB = Have(mo.Cake(2)), cC = Have(mo.Cake(3)), uA = g.SktUsed(0), uB = g.SktUsed(1), uC = g.SktUsed(2);
            int gifts = g.SktGiftsWaiting();
            bool cOpen = uA >= SuKienThang.REQ_USE && uB >= SuKienThang.REQ_USE;
            double mkAB = lvlOk ? Math.Floor(Math.Min(Math.Min(m1 / SuKienThang.EX_M1, m2 / SuKienThang.EX_M2), tdn / SuKienThang.EX_TDN)) : 0;
            double mkC = lvlOk ? Math.Floor(Math.Min(Math.Min(cA, cB), m3 / SuKienThang.EX_M3)) : 0;
            double useNow = lvlOk ? Math.Min(cA, SuKienThang.MAX_AB - uA) + Math.Min(cB, SuKienThang.MAX_AB - uB) + (cOpen ? Math.Min(cC, SuKienThang.MAX_C - uC) : 0) : 0;
            var badge = new[] { (int)box, (int)(mkAB + mkC), (int)Math.Max(0, useNow), gifts };
            // Mở tấm: ô đầu tiên có số đỏ theo thứ tự Quà mốc, Mở hộp, Đổi bánh, Dùng bánh; không có thì Mở hộp
            if (sktZone < 0)
            {
                sktZone = SuKienThangTalk.Z_BOX;
                foreach (var z in new[] { SuKienThangTalk.Z_GIFT, SuKienThangTalk.Z_BOX, SuKienThangTalk.Z_MAKE, SuKienThangTalk.Z_USE }) if (badge[z] > 0) { sktZone = z; break; }
            }

            // Dòng đầu: kết quả vừa bấm (xanh, lý do đỏ), không thì câu của tháng; người chưa bắt đầu tháng này thấy câu giới thiệu trước
            if (!string.IsNullOrEmpty(npcSay)) sh.Info(npcSay, npcBad, npcBad ? null : "#8fe07a");
            else
            {
                bool fresh = uA + uB + uC + box + m1 + m2 + m3 + cA + cB + cC <= 0;
                if (fresh) sh.Info(SuKienThangTalk.INTRO);
                sh.Info(SuKienThangTalk.LIEN_CHI[g.SktMonthNow]);
            }

            sh.Add(SktProgress(g, mo, lvlOk, doc, sh.Narrow));
            switch (sktZone)
            {
                case SuKienThangTalk.Z_MAKE: sh.Add(SktMakeZone(g, mo, doc)); break;
                case SuKienThangTalk.Z_USE: sh.Add(SktUseZone(g, mo, lvlOk, doc)); break;
                case SuKienThangTalk.Z_GIFT: SktGiftZone(g, mo, doc); break;
                default: sh.Add(SktBoxZone(g, mo, doc)); break;
            }
            for (int z0 = 0; z0 < 4; z0++)
            {
                int z = z0; var zd = SuKienThangTalk.ZONES[z];
                sh.Svc(zd.Text, () => { sktZone = z; npcSay = null; npcBad = false; npcRev = -1; }, zd.Icon, on: z == sktZone, badge: badge[z], evenly: doc);
            }
        }


        /// <summary>Bấm một lệnh: thành công thì câu kết quả của lõi lên dòng đầu (xanh), không thì lý do (đỏ); dòng đầu khuất thì thêm toast</summary>
        void SktDo(Func<bool> act, Func<string> why, Game g)
        {
            if (act()) { npcSay = g.SktLastText; npcBad = false; } else { npcSay = why(); npcBad = true; }
            if (npcSheet.ScrollY > 20 && !string.IsNullOrEmpty(npcSay)) Toast(npcSay);
            npcRev = -1;
        }

        /* ---------- Phần tử dựng sẵn ---------- */

        /// <summary>Khung nền hàng (nen_hang) dùng cho khung tiến độ và các khu</summary>
        static VisualElement SktFrame()
        {
            var f = new VisualElement { pickingMode = PickingMode.Ignore };
            f.style.backgroundColor = C("#1d1510", 0.92f); Border(f, "#5a4326", 1); Radius(f, 6);
            f.style.paddingLeft = f.style.paddingRight = 14; f.style.paddingTop = f.style.paddingBottom = 10; f.style.marginLeft = f.style.marginRight = 6;
            return f;
        }
        /// <summary>Tranh món kèm viền màu phẩm; dim là xám tối (bánh C còn khóa, mốc đã qua)</summary>
        internal static VisualElement SktPic(string id, float size, bool dim = false, string border = null)
        {
            var look = ItemLooks.Goods(id);
            var o = new VisualElement { pickingMode = PickingMode.Ignore }; o.style.width = o.style.height = size; o.style.flexShrink = 0;
            o.style.backgroundColor = C("#0b0807"); Border(o, border ?? Theme.QHex(look?.Quality ?? 1), 1); Radius(o, 4);
            var tex = ItemArt.Goods(id, size <= 64); if (tex != null) { o.style.backgroundImage = new StyleBackground(tex); o.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit; }
            if (dim) o.style.unityBackgroundImageTintColor = new Color(0.35f, 0.35f, 0.35f, 1);
            return o;
        }
        /// <summary>Số nhỏ ở góc tranh (đang có/cần, số món); đỏ khi thiếu</summary>
        internal static void SktCorner(VisualElement pic, string t, bool lack = false)
        {
            var l = Ui.Lbl(t, 12, lack ? "#ff8a7a" : "#ffe6a8", true); l.style.position = Position.Absolute; l.style.right = 2; l.style.bottom = 0;
            l.style.unityTextOutlineWidth = 1; l.style.unityTextOutlineColor = Color.black; pic.Add(l);
        }
        internal static string Short(double v) => v >= 10000 ? Fmt.Num(Math.Floor(v / 1000)) + "k" : Fmt.Num(v);
        /// <summary>Nút trong khu: ấn 46 kèm chữ 13 bên dưới, vùng chạm 72 × 68 (dọc 60), không viền, không hộp; chưa đủ điều kiện thì mờ 45% nhưng chạm vẫn báo lý do</summary>
        static Button SktBtn(string text, string icon, Action fn, bool ok, float w = 72)
        {
            var b = new Button(fn) { text = "" }; b.style.backgroundColor = Color.clear; b.style.borderLeftWidth = b.style.borderRightWidth = b.style.borderTopWidth = b.style.borderBottomWidth = 0;
            b.style.width = w; b.style.minHeight = 68; b.style.flexDirection = FlexDirection.Column; b.style.alignItems = Align.Center; b.style.justifyContent = Justify.Center;
            b.style.marginLeft = b.style.marginRight = 2; b.style.paddingLeft = b.style.paddingRight = 0; b.style.opacity = ok ? 1 : 0.45f;
            var s = UiIcons.Seal(icon, 46); s.pickingMode = PickingMode.Ignore; b.Add(s);
            var l = Ui.Lbl(text, 13, "#f6ead0", true); l.pickingMode = PickingMode.Ignore; l.style.unityTextAlign = TextAnchor.UpperCenter; b.Add(l);
            return b;
        }
        static VisualElement Arrow() { var a = Ui.Lbl("→", 20, "#c9a24a", true); a.style.marginLeft = a.style.marginRight = 8; a.style.alignSelf = Align.Center; return a; }
        static VisualElement RowOf(bool wrap = false)
        {
            var r = new VisualElement { pickingMode = PickingMode.Ignore }; r.style.flexDirection = FlexDirection.Row; r.style.alignItems = Align.Center;
            if (wrap) r.style.flexWrap = Wrap.Wrap; return r;
        }
        static Label Note(string t, bool red = false, bool green = false)
        {
            var l = Ui.Lbl(t, 13, red ? "#ff8a7a" : green ? "#8fe07a" : "#cfc3ae"); l.style.whiteSpace = WhiteSpace.Normal; l.style.marginTop = 4; return l;
        }

        /* ---------- Khung tiến độ (mục 2.2) ---------- */

        VisualElement SktProgress(Game g, SktMonth mo, bool lvlOk, bool doc, bool narrow)
        {
            var f = SktFrame();
            var row = new VisualElement { pickingMode = PickingMode.Ignore }; row.style.flexDirection = doc ? FlexDirection.Column : FlexDirection.Row;
            bool cOpen = g.SktUsed(0) >= SuKienThang.REQ_USE && g.SktUsed(1) >= SuKienThang.REQ_USE;
            for (int k = 0; k < 3; k++)
            {
                double used = g.SktUsed(k), cap = SuKienThang.MaxUse(k); bool locked = k == 2 && !cOpen;
                var col = new VisualElement { pickingMode = PickingMode.Ignore }; col.style.flexGrow = 1; col.style.flexBasis = 0; col.style.minWidth = 0;
                if (!doc && k > 0) col.style.marginLeft = 18; if (doc && k > 0) col.style.marginTop = 8;
                var top = RowOf(); top.Add(SktPic(mo.Cake(k + 1), 44, locked));
                var nm = Ui.Lbl(mo.Items[3 + k].Name, 14, "#f6ead0", true); nm.style.marginLeft = 8; nm.style.flexShrink = 1; nm.style.flexGrow = 1; nm.style.overflow = Overflow.Hidden; top.Add(nm);
                top.Add(Ui.Lbl(narrow ? Fmt.Num(used) : $"{Fmt.Num(used)}/{Fmt.Num(cap)}", 14, "#ffe6a8", true));
                col.Add(top);
                // Thanh: dài bằng trần của loại bánh (SuKienThang.MaxUse), vạch trắng ở mốc (A, B: mốc quà GIFT_AT; C: mỗi mốc), qua mốc thì vạch xanh
                var bar = new VisualElement { pickingMode = PickingMode.Ignore }; bar.style.height = 9; bar.style.marginTop = 6; bar.style.backgroundColor = C("#0a0605"); Border(bar, "#5a4326", 1); Radius(bar, 3);
                var fill = new VisualElement { pickingMode = PickingMode.Ignore }; fill.style.position = Position.Absolute; fill.style.left = 0; fill.style.top = 0; fill.style.bottom = 0;
                fill.style.width = Length.Percent((float)(100 * Math.Min(1, used / cap))); fill.style.backgroundColor = C("#d9a23a"); Radius(fill, 3); bar.Add(fill);
                var marks = new List<double>();
                if (k < 2) { for (int i = 0; i < SuKienThang.GIFTS.Length; i++) if (SuKienThang.GiftKind(i) == k) marks.Add(SuKienThang.GIFT_AT[i]); }
                else foreach (var ms in SuKienThang.MILESTONES) if (!marks.Contains(ms.At)) marks.Add(ms.At);
                foreach (var at in marks)
                {
                    var v = new VisualElement { pickingMode = PickingMode.Ignore }; v.style.position = Position.Absolute; v.style.top = -2; v.style.bottom = -2; v.style.width = 2;
                    v.style.left = Length.Percent((float)(100 * at / cap)); v.style.backgroundColor = C(used >= at ? "#8fe07a" : "#ffffff"); bar.Add(v);
                }
                col.Add(bar);
                string small; bool green = false;
                if (k < 2)
                {
                    // Quà đầu tiên của loại này chưa nhận: đủ số thì báo nhận, chưa đủ thì báo mốc; nhận hết thì báo mốc cuối đã nhận
                    int q = -1, last = -1;
                    for (int i = 0; i < SuKienThang.GIFTS.Length; i++) if (SuKienThang.GiftKind(i) == k) { last = i; if (q < 0 && !g.SktGiftTaken(i)) q = i; }
                    if (q < 0) small = string.Format(SuKienThangTalk.BAR_GIFT_DONE, Fmt.Num(SuKienThang.GIFT_AT[last]));
                    else if (used < SuKienThang.GIFT_AT[q]) small = string.Format(SuKienThangTalk.BAR_GIFT_AT, Fmt.Num(SuKienThang.GIFT_AT[q]));
                    else { small = string.Format(SuKienThangTalk.BAR_GIFT_READY, Fmt.Num(SuKienThang.GIFT_AT[q])); green = true; }
                }
                else small = locked ? string.Format(SuKienThangTalk.BAR_C_LOCK, Fmt.Num(SuKienThang.REQ_USE)) : SuKienThangTalk.BAR_C_OPEN;
                var sl = Ui.Lbl(small, 12, green ? "#8fe07a" : "#bfb4a0"); sl.style.marginTop = 3; col.Add(sl);
                row.Add(col);
            }
            f.Add(row);
            var line = new VisualElement { pickingMode = PickingMode.Ignore }; line.style.height = 1; line.style.marginTop = 8; line.style.backgroundColor = C("#5a4326"); f.Add(line);
            var nx = Ui.Lbl(SktNextLine(g, mo, lvlOk, true), 14, "#ffe6a8"); nx.style.whiteSpace = WhiteSpace.Normal; nx.style.marginTop = 6; f.Add(nx);
            return f;
        }

        /// <summary>Câu việc tiếp theo (mục 2.2), chọn câu đầu tiên đúng; withPerson false bỏ câu chưa đủ cấp và câu có quà chờ (thẻ ở bảng Thế Giới)</summary>
        public static string SktNextLine(Game g, SktMonth mo, bool lvlOk, bool withPerson)
        {
            var c = g.C;
            if (withPerson && !lvlOk) return string.Format(SuKienThangTalk.NEXT_LVL, Fmt.Num(SuKienThang.LVL), Fmt.Num(c.Lvl));
            if (withPerson && g.SktGiftNext() >= 0) return SuKienThangTalk.NEXT_GIFT;
            double needA = Math.Max(0, SuKienThang.REQ_USE - g.SktUsed(0)), needB = Math.Max(0, SuKienThang.REQ_USE - g.SktUsed(1));
            string A = mo.Items[3].Name, B = mo.Items[4].Name, Cn = mo.Items[5].Name;
            if (needA > 0 && needB > 0) return string.Format(SuKienThangTalk.NEXT_LOCK_BOTH, Fmt.Num(needA), A, Fmt.Num(needB), B, Cn);
            if (needA > 0 || needB > 0) return string.Format(SuKienThangTalk.NEXT_LOCK_ONE, Fmt.Num(needA > 0 ? needA : needB), needA > 0 ? A : B, Cn);
            double uC = g.SktUsed(2);
            if (uC >= SuKienThang.MAX_C) return string.Format(SuKienThangTalk.NEXT_C_CAP, Fmt.Num(SuKienThang.MAX_C), Cn);
            var nx = g.SktNextMilestone();
            if (nx != null) return string.Format(SuKienThangTalk.NEXT_MILESTONE, Fmt.Num(nx.Value.At - uC), Cn, SktMilestoneText(nx.Value.At));
            return string.Format(SuKienThangTalk.NEXT_NO_MILESTONE, Cn);
        }

        /* ---------- Bốn khu (mục 2.3) ---------- */

        VisualElement SktBoxZone(Game g, SktMonth mo, bool doc)
        {
            var f = SktFrame(); double Have(string id) => g.GoodsHave(id, true) + g.GoodsHave(id, false);
            double box = Have(SuKienThang.HOP);
            var r = RowOf(true);
            var bp = SktPic(SuKienThang.HOP, 56); SktCorner(bp, Fmt.Num(box)); r.Add(bp); r.Add(Arrow());
            for (int i = 1; i <= 4; i++) { string id = i < 4 ? mo.Mat(i) : SuKienThang.TDN; var p = SktPic(id, 48); SktCorner(p, Short(Have(id))); p.style.marginRight = 6; r.Add(p); }
            var sp = new VisualElement { pickingMode = PickingMode.Ignore }; sp.style.flexGrow = 1; r.Add(sp);
            r.Add(SktBtn(SuKienThangTalk.BOX_OPEN1, "mo", () => SktDo(() => g.SktOpen(1) != null, () => $"Không có {ItemLooks.Goods(SuKienThang.HOP)?.Name} trong hành trang.", g), box >= 1));
            if (box >= 2) r.Add(SktBtn(string.Format(SuKienThangTalk.BOX_OPEN_ALL, Fmt.Num(box)), "mo_het", () => SktDo(() => g.SktOpen(box) != null, () => "", g), true));
            f.Add(r);
            if (box >= 1) f.Add(Note(string.Format(SuKienThangTalk.BOX_HAVE, Fmt.Num(Have(mo.Mat(1))), mo.Items[0].Name, Fmt.Num(Have(mo.Mat(2))), mo.Items[1].Name, Fmt.Num(Have(mo.Mat(3))), mo.Items[2].Name,
                Fmt.Num(Have(SuKienThang.TDN)), ItemLooks.Goods(SuKienThang.TDN)?.Name)));
            else
            {
                var e = RowOf(); var n = Note(SuKienThangTalk.BOX_EMPTY); n.style.flexShrink = 1; n.style.flexGrow = 1; e.Add(n);
                e.Add(SktBtn(SuKienThangTalk.BOX_WHERE, "di_toi", () => { QuestsPanel.Tab = QuestsPanel.T_SK; QuestsPanel.SubOf[QuestsPanel.T_SK] = QuestsPanel.SK_THANG; Panels?.Open("quests"); }, true, 84));
                f.Add(e);
            }
            return f;
        }

        VisualElement SktMakeZone(Game g, SktMonth mo, bool doc)
        {
            var f = SktFrame(); double Have(string id) => g.GoodsHave(id, true) + g.GoodsHave(id, false);
            bool lvlOk = g.C.Rebirth * 100 + g.C.Lvl >= SuKienThang.LVL;
            for (int row = 0; row < 2; row++)
            {
                bool c3 = row == 1;
                (string Id, double N)[] need = c3
                    ? new[] { (mo.Cake(1), 1.0), (mo.Cake(2), 1.0), (mo.Mat(3), SuKienThang.EX_M3) }
                    : new[] { (mo.Mat(1), SuKienThang.EX_M1), (mo.Mat(2), SuKienThang.EX_M2), (SuKienThang.TDN, SuKienThang.EX_TDN) };
                var r = RowOf(true); if (row > 0) r.style.marginTop = 10;
                foreach (var x in need) { var p = SktPic(x.Id, 48); double h = Have(x.Id); SktCorner(p, Short(h) + "/" + Fmt.Num(x.N), h < x.N); p.style.marginRight = 6; r.Add(p); }
                r.Add(Arrow());
                if (c3) r.Add(SktPic(mo.Cake(3), 48)); else { r.Add(SktPic(mo.Cake(1), 48)); var o = Ui.Lbl("/", 16, "#c9a24a", true); o.style.marginLeft = o.style.marginRight = 4; r.Add(o); r.Add(SktPic(mo.Cake(2), 48)); }
                var sp = new VisualElement { pickingMode = PickingMode.Ignore }; sp.style.flexGrow = 1; r.Add(sp);
                foreach (var n0 in SuKienThang.EX_TIMES)
                {
                    double n = n0;
                    r.Add(SktBtn(string.Format(SuKienThangTalk.MAKE_BTN, Fmt.Num(n)), "doi", () => SktDo(() => g.SktMake(c3, n), () => g.SktMakeWhy(c3, n), g), g.SktMakeWhy(c3, n) == null, doc ? 60 : 72));
                }
                f.Add(r);
                // Dòng dưới công thức
                string line; bool red = true;
                var lack = Array.Find(need, x => Have(x.Id) < x.N);
                if (!lvlOk) line = string.Format(SuKienThangTalk.MAKE_LVL, Fmt.Num(SuKienThang.LVL));
                else if (lack.Id != null) line = lack.Id == SuKienThang.TDN ? string.Format(SuKienThangTalk.MAKE_LACK_TDN, Fmt.Num(lack.N - Have(lack.Id)), ItemLooks.Goods(SuKienThang.TDN)?.Name)
                    : string.Format(SuKienThangTalk.MAKE_LACK, Fmt.Num(lack.N - Have(lack.Id)), ItemLooks.Goods(lack.Id)?.Name);
                else { line = c3 ? string.Format(SuKienThangTalk.MAKE_C, mo.Items[5].Name) : SuKienThangTalk.MAKE_AB; red = false; }
                f.Add(Note(line, red));
            }
            return f;
        }

        VisualElement SktUseZone(Game g, SktMonth mo, bool lvlOk, bool doc)
        {
            var f = SktFrame(); double Have(string id) => g.GoodsHave(id, true) + g.GoodsHave(id, false);
            var row = new VisualElement { pickingMode = PickingMode.Ignore }; row.style.flexDirection = doc ? FlexDirection.Column : FlexDirection.Row;
            bool cOpen = g.SktUsed(0) >= SuKienThang.REQ_USE && g.SktUsed(1) >= SuKienThang.REQ_USE;
            for (int k0 = 0; k0 < 3; k0++)
            {
                int k = k0; double have = Have(mo.Cake(k + 1)); bool locked = k == 2 && !cOpen;
                var col = new VisualElement { pickingMode = PickingMode.Ignore }; col.style.flexGrow = 1; col.style.flexBasis = 0; col.style.alignItems = doc ? Align.FlexStart : Align.Center;
                if (!doc && k > 0) col.style.marginLeft = 12; if (doc && k > 0) col.style.marginTop = 8;
                var head = new VisualElement { pickingMode = PickingMode.Ignore }; head.style.flexDirection = doc ? FlexDirection.Row : FlexDirection.Column; head.style.alignItems = Align.Center;
                head.Add(SktPic(mo.Cake(k + 1), 56, locked));
                var tt = new VisualElement { pickingMode = PickingMode.Ignore }; tt.style.alignItems = doc ? Align.FlexStart : Align.Center; if (doc) tt.style.marginLeft = 10;
                tt.Add(Ui.Lbl(mo.Items[3 + k].Name, 14, "#f6ead0", true)); tt.Add(Ui.Lbl(string.Format(SuKienThangTalk.USE_HAVE, Fmt.Num(have)), 13, "#ffe6a8"));
                head.Add(tt); col.Add(head);
                var btns = RowOf(); btns.style.marginTop = 4;
                string why = g.SktUseWhy(k);
                btns.Add(SktBtn(string.Format(SuKienThangTalk.USE_BTN, 1), "dung", () => SktDo(() => g.SktUse(k, 1) != null, () => g.SktUseWhy(k), g), why == null, doc ? 80 : 72));
                double mx = Math.Min(have, 100);
                if (mx > 1) btns.Add(SktBtn(string.Format(SuKienThangTalk.USE_BTN, Fmt.Num(mx)), "dung", () => SktDo(() => g.SktUse(k, mx) != null, () => g.SktUseWhy(k), g), why == null, doc ? 80 : 72));
                col.Add(btns);
                string red = !lvlOk ? string.Format(SuKienThangTalk.USE_LVL, Fmt.Num(SuKienThang.LVL))
                    : locked ? string.Format(SuKienThangTalk.USE_LOCK, Fmt.Num(SuKienThang.REQ_USE), mo.Items[3].Name, mo.Items[4].Name)
                    : g.SktUsed(k) >= SuKienThang.MaxUse(k) ? string.Format(SuKienThangTalk.USE_CAP, Fmt.Num(SuKienThang.MaxUse(k)))
                    : have <= 0 ? SuKienThangTalk.USE_NONE : null;
                if (red != null) { var n = Note(red, true); n.style.unityTextAlign = doc ? TextAnchor.UpperLeft : TextAnchor.UpperCenter; col.Add(n); }
                row.Add(col);
            }
            f.Add(row);
            return f;
        }

        void SktGiftZone(Game g, SktMonth mo, bool doc)
        {
            var sh = npcSheet;
            // Quà dùng đủ 2.000, 5.000, 8.000 bánh A, B: quà bằng tranh, dòng tình trạng, nút vàng Nhận quà / Đã nhận
            var top = SktFrame();
            for (int i0 = 0; i0 < SuKienThang.GIFTS.Length; i0++)
            {
                int i = i0, k = SuKienThang.GiftKind(i); double used = g.SktUsed(k), at = SuKienThang.GIFT_AT[i]; bool taken = g.SktGiftTaken(i), ready = g.SktGiftReady(i);
                var r = RowOf(true); if (i > 0) r.style.marginTop = 10;
                foreach (var a in SuKienThang.GIFTS[i]) { var p = SktAwardPic(a, 48); p.style.marginRight = 6; r.Add(p); }
                var mid = new VisualElement { pickingMode = PickingMode.Ignore }; mid.style.flexGrow = 1; mid.style.flexShrink = 1; mid.style.marginLeft = 8;
                string st = taken ? SuKienThangTalk.GIFT_DONE : ready ? string.Format(SuKienThangTalk.GIFT_READY, Fmt.Num(at), mo.Items[3 + k].Name)
                    : string.Format(SuKienThangTalk.GIFT_LACK, Fmt.Num(at), mo.Items[3 + k].Name, Fmt.Num(at - used));
                mid.Add(Note(st, false, ready)); r.Add(mid);
                var b = UiArt.Gold(taken ? SuKienThangTalk.GIFT_BTN_DONE : SuKienThangTalk.GIFT_BTN, () => SktDo(() => g.SktGift(i), () => g.SktGiftWhy(i), g), 40, 14);
                b.style.width = doc ? 160 : 250; b.style.opacity = ready ? 1 : 0.45f; r.Add(b);
                top.Add(r);
            }
            sh.Add(top);
            // Mốc bánh C: tám ô theo thứ tự, số bánh dưới ô; đã qua thì tối kèm dấu tích xanh, mốc kế tiếp viền sáng
            var bot = SktFrame();
            var hd = RowOf(); hd.Add(Ui.Lbl(string.Format(SuKienThangTalk.MILE_TITLE, mo.Items[5].Name), 14, "#f6ead0", true));
            var nt = Ui.Lbl(SuKienThangTalk.MILE_NOTE, 12, "#bfb4a0"); nt.style.marginLeft = 10; hd.Add(nt); bot.Add(hd);
            var grid = RowOf(true); grid.style.marginTop = 8; double uC = g.SktUsed(2); var nx = g.SktNextMilestone();
            foreach (var ms in SuKienThang.MILESTONES)
            {
                bool past = uC >= ms.At, next = nx != null && nx.Value.At == ms.At;
                var cell = new VisualElement { pickingMode = PickingMode.Ignore }; cell.style.alignItems = Align.Center; cell.style.width = Length.Percent(doc ? 25 : 12.5f); cell.style.marginBottom = 6;
                var p = SktAwardPic(ms.A, 48, past, next ? "#ffe6a8" : null);
                if (past) { var ck = Ui.Lbl("✓", 18, "#8fe07a", true); ck.style.position = Position.Absolute; ck.style.left = 2; ck.style.top = -2; p.Add(ck); }
                cell.Add(p); cell.Add(Ui.Lbl(Fmt.Num(ms.At), 12, past ? "#8fe07a" : "#cfc3ae")); grid.Add(cell);
            }
            bot.Add(grid); sh.Add(bot);
        }

        /// <summary>Tranh của một dòng thưởng: món (số ở góc), điểm Phong Hoa (icon diem_phong_hoa), danh vọng, điểm sư môn (ấn)</summary>
        static VisualElement SktAwardPic(SktAward a, float size, bool dim = false, string border = null)
        {
            if (a.Id != null) { var p = SktPic(a.Id, size, dim, border); if (a.N > 1) SktCorner(p, Short(a.N)); return p; }
            var o = new VisualElement { pickingMode = PickingMode.Ignore }; o.style.width = o.style.height = size; o.style.flexShrink = 0;
            o.style.backgroundColor = C("#0b0807"); Border(o, border ?? "#5a4326", 1); Radius(o, 4);
            if (a.Ph > 0) { var t = ItemArt.Get("diem_phong_hoa", size <= 64); if (t != null) { o.style.backgroundImage = new StyleBackground(t); o.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit; } SktCorner(o, Short(a.Ph)); }
            else if (a.Exp > 0) { var t = ItemArt.KinhNghiem(size <= 64); if (t != null) { o.style.backgroundImage = new StyleBackground(t); o.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit; } SktCorner(o, ExpShort(a.Exp)); }
            else if (a.Money > 0) { var s = UiIcons.Seal("qua", size - 10); s.pickingMode = PickingMode.Ignore; o.Add(s); SktCorner(o, Short(a.Money / Economy.DONG_PER_VANG) + "v"); }
            else { var s = UiIcons.Seal("qua", size - 10); s.pickingMode = PickingMode.Ignore; o.Add(s); SktCorner(o, Short(a.Fame + a.Sumon + a.Merit)); }
            if (dim) o.style.opacity = 0.5f;
            return o;
        }

        /// <summary>Số kinh nghiệm ở góc ô: từ một tỉ ghi "2,1 tỉ", từ một triệu ghi "100tr"</summary>
        static string ExpShort(double v) =>
            v >= 1e9 ? (Math.Floor(v / 1e8) / 10).ToString("0.#", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',') + " tỉ"
            : v >= 1e6 ? Fmt.Num(v / 1e6) + "tr" : Short(v);
        /// <summary>Chữ mọi dòng thưởng của một mốc bánh C (một mốc có thể có nhiều dòng cùng At), nối bằng dấu phẩy</summary>
        public static string SktMilestoneText(double at)
        {
            var p = new List<string>();
            foreach (var ms in SuKienThang.MILESTONES) if (ms.At == at) { var t = SktAwardText(ms.A); if (t != "") p.Add(t); }
            return string.Join(", ", p);
        }
        /// <summary>Chữ một dòng thưởng: số và tên món, hay số điểm</summary>
        public static string SktAwardText(SktAward a)
        {
            if (a.Id != null) return $"{Fmt.Num(a.N)} {ItemLooks.Goods(a.Id)?.Name}";
            if (a.Ph > 0) return $"{Fmt.Num(a.Ph)} điểm Phong Hoa";
            if (a.Exp > 0) return $"{Fmt.Num(a.Exp)} kinh nghiệm";
            if (a.Money > 0) return Economy.Money(a.Money);
            if (a.Fame > 0) return $"{Fmt.Num(a.Fame)} danh vọng";
            if (a.Sumon > 0) return $"{Fmt.Num(a.Sumon)} điểm sư môn";
            if (a.Merit > 0) return $"{Fmt.Num(a.Merit)} công trạng";
            if (a.Qi > 0) return $"{Fmt.Num(a.Qi)} chân khí";
            if (a.Ll > 0) return $"{Fmt.Num(a.Ll)} lịch luyện";
            if (a.Book) return "1 mật tịch siêu cấp lưu phái";
            return "";
        }
    }
}
