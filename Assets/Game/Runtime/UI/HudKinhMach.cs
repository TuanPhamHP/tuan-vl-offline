using System;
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
    /// Hội thoại Nhạc Bất Quần, Hoa Sơn (Sim/Game.KinhMach.cs; cách bày docs/thiet-ke/giao-dien/kinh-mach.md mục 3): câu NPC hay câu kết quả, khung
    /// đột phá (cảnh giới hiện tại › kế tiếp, được gì, điều kiện bằng thoi, vật phẩm đang có/cần, ấn Đột phá) và khung ghép Ngân Nhân cạnh nhau
    /// (cầm dọc thì xếp chồng), đáy tấm là ấn Bảng Kinh mạch. Mọi số đọc từ KinhMach. Chỉ đọc state, bấm là gọi lệnh của Game
    /// </summary>
    public sealed partial class Hud
    {
        /// <summary>Màu cảnh giới 0 (chưa có) tới 6 (giao-dien/kinh-mach.md mục 2.3)</summary>
        public static readonly string[] KM_REALM_COL = { "#93a3ab", "#6fd84a", "#3fcdb4", "#4f9dff", "#ff6a5e", "#ffcf3f", "#c77dff" };

        void KmNpcBox(Game g, Action<string> Say, Action<string> Why)
        {
            var c = g.C; var sh = npcSheet; bool doc = sh.Kind == NpcSheet.Mode.Doc;
            int r = g.KmRealm, nr = r + 1; bool top = nr > KinhMach.REALM.Length - 1;
            // Dòng đầu: kết quả vừa bấm (lục khi được, đỏ khi không), không thì câu mở tấm theo điều kiện thiếu đầu tiên (mục 1.2)
            if (!string.IsNullOrEmpty(npcSay)) sh.Info(npcSay, npcBad, npcBad ? null : "#8fe07a");
            else
            {
                string up = g.KmUpSay();
                sh.Info(r < 1 ? KinhMachTalk.SAY_NONE : top ? KinhMachTalk.SAY_TOP : up != null && up != KinhMachTalk.SAY_GIFT ? up : KinhMachTalk.SAY_OPEN);
            }
            var wrap = new VisualElement { pickingMode = PickingMode.Ignore }; wrap.style.flexDirection = doc ? FlexDirection.Column : FlexDirection.Row; wrap.style.alignItems = Align.Stretch;
            var up1 = KmUpFrame(g, r, nr, top); if (!doc) { up1.style.flexGrow = 1; up1.style.flexBasis = 0; }
            wrap.Add(up1);
            if (!top || g.GoodsHave(KinhMach.DONG_NHAN, true) + g.GoodsHave(KinhMach.DONG_NHAN, false) > 0)
            {
                var cf = KmCraftFrame(g); if (doc) cf.style.marginTop = 8; else { cf.style.flexGrow = 1; cf.style.flexBasis = 0; }
                wrap.Add(cf);
            }
            sh.Add(wrap);
            sh.Svc(KinhMachTalk.BTN_PANEL, () => { CloseNpc(); Panels?.Open("kinhmach"); }, "luyen_ky");
        }

        /// <summary>Hạt tròn màu cảnh giới</summary>
        static VisualElement KmBead(int r, float size = 14)
        {
            var b = new VisualElement { pickingMode = PickingMode.Ignore }; b.style.width = b.style.height = size; b.style.flexShrink = 0; Radius(b, size / 2);
            b.style.backgroundColor = C(KM_REALM_COL[Mathf.Clamp(r, 0, 6)]); Ui.Border(b, "#fff4d6", 0.5f, 1); return b;
        }
        /// <summary>Một dòng điều kiện: thoi lục đặc khi đủ, thoi đỏ rỗng khi thiếu</summary>
        static VisualElement KmCond(string text, bool ok)
        {
            var row = RowOf(); row.style.marginTop = 3;
            var d = Ui.Lbl(ok ? "◆" : "◇", 13, ok ? "#8fe07a" : "#ff8a7a", true); d.style.width = 18; row.Add(d);
            var t = Ui.Lbl(text, 13, ok ? "#e8dcc4" : "#ff8a7a"); t.style.whiteSpace = WhiteSpace.Normal; t.style.flexShrink = 1; row.Add(t);
            return row;
        }

        VisualElement KmUpFrame(Game g, int r, int nr, bool top)
        {
            var c = g.C; var f = SktFrame();
            var head = RowOf(); head.Add(KmBead(r));
            var cur = Ui.Lbl(r < 1 ? KinhMachTalk.NO_REALM : KinhMach.REALM[r], 15, KM_REALM_COL[r], true); cur.style.marginLeft = 6; head.Add(cur);
            if (!top) { head.Add(Arrow()); head.Add(KmBead(nr)); var nx = Ui.Lbl(KinhMach.REALM[nr], 15, KM_REALM_COL[nr], true); nx.style.marginLeft = 6; head.Add(nx); }
            f.Add(head);
            int show = top ? r : nr;
            f.Add(Note($"Trần chân khí {Fmt.Num(KinhMach.MAX_QI[show])} · trần mỗi tiềm năng {Fmt.Num(Attrs.TotalCap(KinhMach.ATTR_CAP[show], c.Rebirth))} · huyệt tới tầng {show}"));
            if (top) return f;
            if (nr > KinhMach.UpMax) { f.Add(Note($"Cảnh giới {KinhMach.REALM[nr]} chưa mở.")); return f; }
            // Điều kiện: cấp (ba cảnh giới đầu đã trùng sinh thì luôn đủ), trùng sinh, bốn huyệt cuối khi lên Võ Thánh, kinh nghiệm
            double needRb = KinhMach.UP_REBIRTH[nr];
            bool lvlOk = needRb > 0 ? c.Lvl >= KinhMach.UP_LVL[nr] : c.Rebirth >= 1 || c.Lvl >= KinhMach.UP_LVL[nr];
            f.Add(KmCond($"Cấp {Fmt.Num(KinhMach.UP_LVL[nr])}" + (needRb > 0 ? "" : " (đã trùng sinh thì đủ)") + $", đang cấp {Fmt.Num(c.Lvl)}", lvlOk));
            if (needRb > 0) f.Add(KmCond($"Trùng sinh {Fmt.Num(needRb)} lần, đang {Fmt.Num(c.Rebirth)} lần", c.Rebirth >= needRb));
            if (nr == KinhMach.REALM.Length - 1)
                foreach (var last in KinhMach.LAST) f.Add(KmCond($"{KinhMach.Node(last).Name} tầng {g.KmLevel(last)}/{KinhMach.SAINT_LAST}", g.KmLevel(last) >= KinhMach.SAINT_LAST));
            double xp = KinhMach.UpXp(nr, c.Lvl);
            if (xp > 0) f.Add(KmCond($"Kinh nghiệm {Fmt.Num(c.Xp)}/{Fmt.Num(xp)}", c.Xp >= xp));
            // Vật phẩm bằng tranh, số đang có/cần
            var items = RowOf(true); items.style.marginTop = 6;
            foreach (var (id, n) in KinhMach.UP_ITEMS[nr])
            {
                double h = g.GoodsHave(id, true) + g.GoodsHave(id, false);
                var col = new VisualElement { pickingMode = PickingMode.Ignore }; col.style.alignItems = Align.Center; col.style.width = 76;
                var pic = SktPic(id, 46); SktCorner(pic, $"{Short(h)}/{Fmt.Num(n)}", h < n); col.Add(pic);
                var nl = Ui.Lbl(ItemLooks.Goods(id)?.Name ?? id, 11, "#cfc3ae"); nl.style.whiteSpace = WhiteSpace.Normal; nl.style.unityTextAlign = TextAnchor.UpperCenter; nl.style.marginTop = 2; col.Add(nl);
                items.Add(col);
            }
            // Ấn Đột phá cùng hàng với vật phẩm, sát phải, để tờ ngang thấp không phải cuộn
            var foot = RowOf(); foot.style.alignItems = Align.FlexEnd; items.style.flexGrow = 1; items.style.flexShrink = 1; foot.Add(items); f.Add(foot);
            bool ok = g.KmUpWhy() == null;
            var b = SktBtn(KinhMachTalk.BTN_UP, "cuong_hoa", () =>
            {
                if (g.KmUp()) { npcSay = g.KmLastText; npcBad = false; }
                else { npcSay = g.KmUpSay() ?? g.KmUpWhy(); npcBad = true; }
                npcRev = -1;
            }, ok, 84);
            b.style.flexShrink = 0; foot.Add(b);
            return f;
        }

        VisualElement KmCraftFrame(Game g)
        {
            var f = SktFrame(); double have = g.GoodsHave(KinhMach.DONG_NHAN, true) + g.GoodsHave(KinhMach.DONG_NHAN, false), mx = g.KmCraftMax();
            var row = RowOf();
            var p1 = SktPic(KinhMach.DONG_NHAN, 46); SktCorner(p1, $"{Short(have)}/{Fmt.Num(KinhMach.CRAFT_DONG)}", have < KinhMach.CRAFT_DONG); row.Add(p1); row.Add(Arrow());
            var p2 = SktPic(KinhMach.NGAN_NHAN, 46); SktCorner(p2, "1"); row.Add(p2);
            var nm = Ui.Lbl(ItemLooks.Goods(KinhMach.NGAN_NHAN)?.Name, 14, "#f6ead0", true); nm.style.marginLeft = 10; nm.style.flexShrink = 1; row.Add(nm);
            f.Add(row);
            f.Add(Note(string.Format(KinhMachTalk.CRAFT_FEE, Economy.Money(TrangBiBo.Money(KinhMach.CRAFT_VANG)))));
            var btns = RowOf(); btns.style.marginTop = 4; btns.style.justifyContent = Justify.FlexEnd;
            void Craft(double n)
            {
                if (g.KmCraft(n)) { npcSay = g.KmLastText; npcBad = false; } else { npcSay = g.KmCraftSay(n) ?? g.KmCraftWhy(n); npcBad = true; }
                npcRev = -1;
            }
            btns.Add(SktBtn(KinhMachTalk.BTN_CRAFT_1, "ren", () => Craft(1), g.KmCraftWhy(1) == null));
            if (mx >= 2) { double n = mx; btns.Add(SktBtn(string.Format(KinhMachTalk.BTN_CRAFT_ALL, Fmt.Num(n)), "mo_het", () => Craft(n), true, 84)); }
            f.Add(btns);
            return f;
        }
    }
}
