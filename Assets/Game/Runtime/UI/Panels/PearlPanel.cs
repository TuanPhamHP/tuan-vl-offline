using System;
using System.Collections.Generic;
using System.Globalization;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Thương Hải Châu (docs/thiet-ke/thuong-hai-chau.md) dựng theo cửa sổ JX2 (ini shiina/e1bf0ad9, 600 × 435): năm tab Tin tức, Giám định,
    /// Tôi Luyện, Tách, Giới thiệu; bảy ô châu trên nền vỏ sò theo tọa độ ini, danh sách 25 bộ. Tráp (ThuongHai.BAG_MAX ô) mở cạnh bên bằng
    /// khung Rương chứa đồ, hai trang 35 ô. JX2 đặt châu bằng chuột phải; ở đây chạm châu trong Tráp để chọn rồi chạm ô để đeo, chạm ô đang
    /// đeo để xem và tháo. Mọi thay đổi đi qua lệnh công khai của Game (Game.ThuongHai.cs).
    /// </summary>
    public sealed class PearlPanel : GearPanelBase
    {
        public override string Id => "pearl";
        public override string Title => "Thương Hải Châu";
        public override bool InMenu => false;
        public override bool Bare => true;
        public override bool Dense => true;
        const float W = 600, H = 435, BW = 232, BH = 391, GAP = 6;
        /// <summary>
        /// Hệ số phóng cửa sổ như Thủ khố (máy tính 1,3; dạng tờ 1,25); hai cửa sổ rộng 832 điểm ảnh gốc nên màn hẹp (điện thoại ngang) co
        /// theo bề ngang còn lại, không dưới 0,7
        /// </summary>
        float K
        {
            get
            {
                float k = Sheet ? 1.25f : 1.3f, room = Host?.RoomW ?? 0;
                if (room > 0) k = Mathf.Clamp((room - GAP * 3) / (W + BW), 0.7f, k);
                return k;
            }
        }
        float MinW => (W + BW) * K + GAP * 3;
        public override float Width => Mathf.Max(MinW, Host?.RoomW ?? 0);
        public override Vector2 SheetBox => new Vector2(Width, H * K + 40);

        static readonly string[] TABS = { "Tin tức", "Giám định", "Tôi Luyện", "Tách", "Giới thiệu" };
        static readonly float[] TAB_X = { 4, 82, 162, 240, 320 };
        /// <summary>Gốc của bảy ô châu: peral_main (2, 49) cộng peral_bkg_rightmain (50, 0); vị trí từng ô là peral_bkg_1..7 của ini</summary>
        const float SX = 52, SY = 49;
        static readonly Vector2[] SLOT_XY = { new Vector2(9, 24), new Vector2(82, 82), new Vector2(147, 132), new Vector2(224, 85), new Vector2(308, 131), new Vector2(374, 86), new Vector2(425, 34) };
        /// <summary>Màu chữ của ini: nút 225,225,0; dòng chính vàng, dòng phụ lam, chữ mờ</summary>
        const string BTN = "#e1e100", MAIN = "#ffe066", SUB = "#7fd4ff", GRAY = "#9aa3a8", GREEN = "#5dff7a";
        static readonly NumberFormatInfo VI = new NumberFormatInfo { NumberGroupSeparator = ".", NumberDecimalSeparator = "," };
        static string N(double v) => v.ToString("#,0.##", VI);

        int tab, page;
        /// <summary>Id châu đang chọn (trong Tráp hay ô); −1 là không chọn</summary>
        double sel = -1;
        /// <summary>Bộ đang xem trong danh sách (mã bộ), 0 là "Hiện tại"; cấp bậc bộ đang xem</summary>
        int suitId, suitLv = 1;
        /// <summary>Viên chưa giám định đang đặt vào ô giám định: cấp (0 là trống), có khóa; châu vừa giám định ra</summary>
        int unidLv; bool unidBind; double lastId = -1;
        /// <summary>Danh sách tách: châu trong Tráp, số viên chưa giám định theo khóa Mats</summary>
        readonly HashSet<double> pick = new HashSet<double>();
        readonly Dictionary<string, int> pickUnid = new Dictionary<string, int>();

        public override void OnOpen(Game g)
        {
            base.OnOpen(g); tab = 0; page = 0; sel = -1; suitId = 0; suitLv = 1; unidLv = 0; lastId = -1; pick.Clear(); pickUnid.Clear();
            ItemArt.PearlLoaded += Redraw;
            if (DevTag != null) { DevOpen(g, DevTag); DevTag = null; }
            if (wantId != null)
            {
                if (wantId == ThuongHai.DUST) tab = 2;
                else { var p = wantId.Substring(4).Split('_'); if (int.TryParse(p[0], out var lv)) { tab = 1; unidLv = lv; unidBind = p.Length > 1; } }
                wantId = null;
            }
        }
        public override void OnClose() { ItemArt.PearlLoaded -= Redraw; }
        void Redraw() => Host?.Refresh();
        static string wantId;
        /// <summary>Mở bảng từ thẻ món trong Hành trang: viên chưa giám định thì tab Giám định đặt sẵn viên đó, Bột Trân Châu thì tab Tôi Luyện</summary>
        public static void Want(string goodsId) => wantId = goodsId;

        Item ById(Game g, double id, out int slot)
        {
            slot = 0; if (id < 0) return null;
            foreach (var kv in g.C.Pearls) if (kv.Value != null && kv.Value.Id == id) { int.TryParse(kv.Key, out slot); return kv.Value; }
            foreach (var it in g.C.PearlBag) if (it.Id == id) return it;
            return null;
        }

        public override void Render(Game g)
        {
            g.C.Pearls ??= new JsMap<Item>(); g.C.PearlBag ??= new List<Item>();
            var row = Row(); row.style.alignItems = Align.FlexStart; row.style.justifyContent = Justify.SpaceBetween; row.style.width = Length.Percent(100);
            row.Add(MainWin(g).Root);
            var trap = TrapWin(g).Root; trap.style.marginLeft = GAP; row.Add(trap);
            Body.Add(row);
            string m = Msg ?? Note ?? g.PearlWhy();
            if (m != null)
            {
                var l = LblB(m, 14, Msg != null || (Note == null && g.PearlWhy() != null) ? GearUi.RED : GearUi.UP);
                l.style.backgroundColor = new Color(0.04f, 0.08f, 0.09f, 0.9f); l.style.paddingLeft = l.style.paddingRight = 8; l.style.paddingTop = l.style.paddingBottom = 3;
                l.style.marginTop = 4; l.style.alignSelf = Align.FlexStart; Body.Add(l);
            }
        }

        /* ---------------- dựng phần tử ---------------- */

        /// <summary>Nút bốn chữ của ini (4字按钮, chữ 225,225,0): khung 0 thường, khung 1 khi nhấn hay đang chọn</summary>
        Button Btn4(Jx2Win w, string text, float x, float y, float wd, float ht, Action fn, bool on = true, bool down = false)
        {
            var box = w.Box(x, y, wd, ht, true);
            var b = new Button(fn) { text = text };
            UseBold(b); b.style.fontSize = Mathf.Max(9, 12 * w.K); b.style.color = C(BTN); b.style.unityTextAlign = TextAnchor.MiddleCenter;
            b.style.unityTextOutlineColor = Color.black; b.style.unityTextOutlineWidth = 0.18f;
            Texture2D up = Jx2Win.Tex(down ? "lp_tab_1" : "lp_tab"), hi = Jx2Win.Tex("lp_tab_1");
            b.style.backgroundColor = up != null ? Color.clear : C("#1d3b5a");
            if (up != null) b.style.backgroundImage = up;
            b.style.unityBackgroundScaleMode = ScaleMode.StretchToFill;
            b.style.borderLeftWidth = b.style.borderRightWidth = b.style.borderTopWidth = b.style.borderBottomWidth = 0;
            b.style.paddingLeft = b.style.paddingRight = b.style.paddingTop = b.style.paddingBottom = 0;
            b.style.marginLeft = b.style.marginRight = b.style.marginTop = b.style.marginBottom = 0;
            b.style.width = Length.Percent(100); b.style.height = Length.Percent(100);
            if (hi != null && !down)
            {
                b.RegisterCallback<PointerEnterEvent>(_ => { if (b.enabledSelf) b.style.backgroundImage = hi; });
                b.RegisterCallback<PointerLeaveEvent>(_ => b.style.backgroundImage = up);
            }
            b.SetEnabled(on); if (!on) b.style.opacity = 0.45f;
            box.Add(b); return b;
        }

        /// <summary>Ô châu: icon atlas châu trong viền màu phẩm chất, +n số lần tôi luyện, viền sáng khi đang chọn</summary>
        Button PearlCell(Item it, float size, bool on, Action click)
        {
            var b = new Button(click) { text = "" };
            b.style.width = size; b.style.height = size;
            b.style.marginLeft = b.style.marginRight = b.style.marginTop = b.style.marginBottom = 0;
            b.style.paddingLeft = b.style.paddingRight = b.style.paddingTop = b.style.paddingBottom = 0;
            b.style.backgroundColor = new Color(0.03f, 0.07f, 0.12f, on ? 0.55f : 0.25f);
            var qc = Fmt.QColor(it?.Q ?? 0); var bc = on ? C("#fff3a0") : new Color(qc.r, qc.g, qc.b, 0.8f);
            b.style.borderLeftWidth = b.style.borderRightWidth = b.style.borderTopWidth = b.style.borderBottomWidth = on ? 2 : 1;
            b.style.borderLeftColor = b.style.borderRightColor = b.style.borderTopColor = b.style.borderBottomColor = bc;
            Radius(b, 3);
            var tex = it != null ? ItemArt.Pearl(it) : null;
            if (tex != null) { var ic = new VisualElement { pickingMode = PickingMode.Ignore }; Abs(ic, 1, 1, 1, 1); ic.style.backgroundImage = tex; ic.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit; b.Add(ic); }
            else if (it != null) { var n = Lbl("Cấp " + Fmt.Num(it.Lvl), 9, "#ffffff", true); n.style.unityTextAlign = TextAnchor.MiddleCenter; Abs(n, 0, 0, 0, 0); b.Add(n); }
            if (it != null && it.Plus > 0) { var p = Lbl("+" + Fmt.Num(it.Plus), Mathf.RoundToInt(Mathf.Max(9, size * 0.24f)), "#ffffff", true); p.style.unityTextOutlineColor = Color.black; p.style.unityTextOutlineWidth = 0.2f; Abs(p, null, null, 2, 0); b.Add(p); }
            if (it?.Bind == true) { var k = Lbl("Khóa", Mathf.RoundToInt(Mathf.Max(8, size * 0.18f)), "#ffb36b", true); Abs(k, 2, 0); b.Add(k); }
            return b;
        }

        /// <summary>Ô món xếp chồng (viên chưa giám định, Bột Trân Châu) có số lượng</summary>
        Button StackCell(string id, double n, float size, bool on, Action click)
        {
            var b = PearlCell(null, size, on, click);
            var look = ThuongHai.Look(id); var tex = look != null ? ItemArt.PearlCell(ThuongHai.ArtCell(look.Art)) : null;
            if (tex != null) { var ic = new VisualElement { pickingMode = PickingMode.Ignore }; Abs(ic, 1, 1, 1, 1); ic.style.backgroundImage = tex; ic.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit; b.Add(ic); }
            if (look != null) b.tooltip = look.Name;
            var c = Lbl(Fmt.Num(n), Mathf.RoundToInt(Mathf.Max(9, size * 0.26f)), "#ffffff", true); c.style.unityTextOutlineColor = Color.black; c.style.unityTextOutlineWidth = 0.2f; Abs(c, null, null, 2, 0); b.Add(c);
            if (id.EndsWith("_k")) { var k = Lbl("Khóa", Mathf.RoundToInt(Mathf.Max(8, size * 0.18f)), "#ffb36b", true); Abs(k, 2, 0); b.Add(k); }
            return b;
        }

        /// <summary>Khung chữ cuộn (WndRichText của ini) tại (x, y), chữ giàu màu theo thẻ &lt;color&gt;</summary>
        ScrollView RichBox(Jx2Win w, float x, float y, float wd, float ht, string text, int font = 12)
        {
            var box = w.Box(x, y, wd, ht, true);
            // ScrollView tự tạo phải qua Ui.FixScroll (theme rỗng ép nội dung bằng khung nhìn), chữ không co
            var sv = FixScroll(new ScrollView(ScrollViewMode.Vertical)); sv.style.width = Length.Percent(100); sv.style.height = Length.Percent(100);
            var l = new Label(text ?? "") { enableRichText = true }; UseBold(l); l.style.flexShrink = 0;
            l.style.fontSize = Mathf.Max(9, font * w.K); l.style.color = C("#e8f4ff"); l.style.whiteSpace = WhiteSpace.Normal;
            l.style.unityTextOutlineColor = Color.black; l.style.unityTextOutlineWidth = 0.12f;
            l.style.paddingLeft = l.style.paddingRight = 2; l.style.marginLeft = l.style.marginRight = 0;
            sv.Add(l); box.Add(sv); return sv;
        }

        /// <summary>Chữ giàu của client JX2 (&lt;color=green&gt;…&lt;color&gt;, &lt;enter/&gt;) sang thẻ của UI Toolkit</summary>
        static string Rich(string s)
        {
            var sb = new System.Text.StringBuilder(); bool open = false; int i = 0;
            while (i < s.Length)
            {
                if (s[i] == '<')
                {
                    int j = s.IndexOf('>', i); if (j < 0) { sb.Append(s, i, s.Length - i); break; }
                    string tag = s.Substring(i + 1, j - i - 1).Trim();
                    if (tag == "enter/") sb.Append('\n');
                    else if (tag == "color") { if (open) sb.Append("</color>"); open = false; }
                    else if (tag.StartsWith("color="))
                    {
                        string v = tag.Substring(6).ToLowerInvariant();
                        string hex = v == "green" ? GREEN : v == "yellow" ? MAIN : v == "red" ? "#ff6b6b" : v == "blue" ? SUB : v.StartsWith("#") ? v : "#ffffff";
                        if (open) sb.Append("</color>"); sb.Append("<color=" + hex + ">"); open = true;
                    }
                    i = j + 1; continue;
                }
                sb.Append(s[i]); i++;
            }
            if (open) sb.Append("</color>");
            return sb.ToString();
        }

        /// <summary>Thẻ chữ của một món châu: tên, loại, cấp, dòng chính, dòng phụ (kèm số lần tôi luyện trúng), số lần tôi luyện, lời dẫn</summary>
        static string PearlText(Item it)
        {
            var p = ThuongHai.Of(it); if (p == null) return "";
            var sb = new System.Text.StringBuilder();
            sb.Append("<color=" + Hex(Fmt.QColor(it.Q)) + "><b>" + ThuongHai.Title(p) + "</b></color>\n");
            sb.Append("<color=" + GRAY + ">Loại " + ThuongHai.CAT_NAME[p.Cat] + " · cấp " + p.Lv + (it.Bind == true ? " · đã khóa" : "") + "</color>\n");
            foreach (var l in ThuongHai.LinesOf(it))
            {
                string t = ThuongHai.Fill(l.Desc, N(l.V));
                if (l.Main) sb.Append("<color=" + MAIN + ">" + t + "</color>\n");
                else sb.Append("<color=" + SUB + ">" + t + (l.Hits > 0 ? " (tôi luyện +" + N(l.Hits) + ")" : "") + "</color>\n");
            }
            int max = ThuongHai.QuenchMax(p.Lv);
            sb.Append("<color=" + GRAY + ">" + (p.Lv < ThuongHai.QUENCH_MIN_LV ? "Cấp " + p.Lv + " không thể Tôi Luyện" : "Tôi Luyện " + N(it.Plus) + "/" + max + " lần") + "</color>");
            if (!string.IsNullOrEmpty(p.Desc)) sb.Append("\n<color=" + GRAY + ">" + p.Desc + "</color>");
            return sb.ToString();
        }
        static string Hex(Color c) => "#" + ColorUtility.ToHtmlStringRGB(c);

        /* ---------------- cửa sổ chính ---------------- */

        Jx2Win MainWin(Game g)
        {
            var w = new Jx2Win("lp_frame", W, H, K);
            w.Img("lp_big", 3, 26, 592, 400);
            w.Text("Thương Hải Châu", 120, 5, 380, 20, 14, Jx2Win.TITLE, TextAnchor.MiddleCenter);
            w.Btn("btn_help", 550, 4, "Giới thiệu", () => { tab = 4; Host.Refresh(); });
            w.Btn("btn_close", 573, 4, "Đóng", Host.Close);
            for (int i = 0; i < TABS.Length; i++) { int k = i; Btn4(w, TABS[i], TAB_X[i], 26, 80, 25, () => { tab = k; Msg = Note = null; Host.Refresh(); }, true, tab == i); }
            switch (tab)
            {
                case 0: InfoTab(g, w); break;
                case 1: IdentifyTab(g, w); break;
                case 2: QuenchTab(g, w); break;
                case 3: SplitTab(g, w); break;
                default: RichBox(w, 9, 59, 580, 368, Rich(INTRO), 12); break;
            }
            return w;
        }

        /// <summary>
        /// Bảy ô châu trên nền vỏ sò (dùng chung cho tab Tin tức và Tôi Luyện); need là loại châu bộ đang xem đòi ở từng ô, glowLv là cấp bộ
        /// đang kích hoạt để vẽ khung sáng quanh ô (0 là không vẽ)
        /// </summary>
        void Slots(Game g, Jx2Win w, Action<int, Item> click, int[] need, int glowLv = 0)
        {
            w.Img("lp_shell", SX - 2, SY + 4, 500, 200);
            for (int i = 0; i < ThuongHai.SLOTS; i++)
            {
                int k = i + 1; float x = SX + SLOT_XY[i].x, y = SY + SLOT_XY[i].y;
                w.Img("lp_slot", x, y, 47, 47);
                var it = g.C.Pearls[k.ToString()];
                var box = w.Box(x + 4, y + 4, 40, 40, true);
                var cell = PearlCell(it, 40 * w.K, it != null && it.Id == sel, () => click(k, it)); box.Add(cell);
                if (it != null) cell.tooltip = Items.ItemName(it);
                if (glowLv > 0 && it != null) Glow(w, x + 4, y + 4, glowLv);
                // Loại châu bộ đang xem đòi ở ô này (WndTextlight của ini): ô trống hiện tên loại, ô sai loại hiện đỏ dưới ô
                if (need != null)
                {
                    var p = ThuongHai.Of(it); string nm = ThuongHai.CAT_NAME[need[i]];
                    if (it == null) w.Text(nm, x, y, 47, 47, 12, BTN, TextAnchor.MiddleCenter);
                    else w.Text(nm, x - 4, y + 46, 55, 13, 11, p.Cat == need[i] ? GREEN : "#ff6b6b", TextAnchor.MiddleCenter);
                }
            }
        }

        /// <summary>Màu khung sáng theo cấp bộ 1–7 (ImageEffectPath của ini: 1–2 lục, 3–5 lam, 6 tím, 7 vàng); 22 khung chạy vòng</summary>
        static readonly string[] GLOW = { "", "luc", "luc", "lam", "lam", "lam", "tim", "vang" };
        const int GLOW_N = 22; const long GLOW_MS = 60;
        /// <summary>Khung sáng 128 × 128 của JX2 thu quanh ô 40 × 40 tại (x, y); máy chưa có tranh thì thôi</summary>
        static void Glow(Jx2Win w, float x, float y, int lv)
        {
            var frames = new Texture2D[GLOW_N]; string c = GLOW[Mathf.Clamp(lv, 1, 7)];
            for (int i = 0; i < GLOW_N; i++) frames[i] = Jx2Win.Tex("lp_glow_" + c + "_" + i);
            if (frames[0] == null) return;
            var e = w.Box(x - 6, y - 6, 52, 52); e.style.backgroundImage = frames[0]; e.style.unityBackgroundScaleMode = ScaleMode.StretchToFill;
            int k = 0; e.schedule.Execute(() => { k = (k + 1) % GLOW_N; if (frames[k] != null) e.style.backgroundImage = frames[k]; }).Every(GLOW_MS);
        }

        void InfoTab(Game g, Jx2Win w)
        {
            var on = ThuongHai.Suit(g.C.Pearls); var view = suitId == 0 ? on : ThuongHai.SuitAt(suitId, suitLv);
            if (suitId != 0 && view == null) { suitId = 0; view = on; }
            Slots(g, w, (k, it) => ClickSlot(g, k, it), view?.Perm, suitId == 0 && on != null ? on.Lv : 0);
            // "Hiện tại" (Nowleft) và danh sách 25 bộ (taozhuang1..25) bên trái
            w.Img("lp_inner", 45, 257, 90, 20);
            var now = Btn4(w, "Hiện tại", 45, 257, 90, 20, () => { suitId = 0; sel = -1; Host.Refresh(); }, true, suitId == 0);
            now.style.fontSize = Mathf.Max(9, 11 * w.K);
            w.Img("lp_inner", 45, 278, 90, 135);
            var list = w.Box(45, 281, 90, 128, true);
            var sv = FixScroll(new ScrollView(ScrollViewMode.Vertical)); sv.style.width = Length.Percent(100); sv.style.height = Length.Percent(100);
            foreach (var s in ThuongHai.SuitList())
            {
                int id = s.Id; bool cur = suitId == id, act = on != null && on.Id == id;
                var b = new Button(() => { suitId = id; suitLv = on != null && on.Id == id ? on.Lv : suitLv; sel = -1; Host.Refresh(); }) { text = s.Name };
                UseBold(b); b.style.fontSize = Mathf.Max(9, 11 * w.K); b.style.color = C(act ? GREEN : cur ? MAIN : "#d9e6ee");
                b.style.backgroundColor = cur ? new Color(1, 1, 1, 0.12f) : Color.clear; b.style.height = 17 * w.K; b.style.flexShrink = 0;
                b.style.borderLeftWidth = b.style.borderRightWidth = b.style.borderTopWidth = b.style.borderBottomWidth = 0;
                b.style.marginLeft = b.style.marginRight = b.style.marginTop = b.style.marginBottom = 0; b.style.paddingTop = b.style.paddingBottom = 0;
                b.style.unityTextAlign = TextAnchor.MiddleCenter;
                sv.Add(b);
            }
            list.Add(sv);
            // Khung chữ (peral_bkg_leftmain, peral_describe): châu đang chọn, hay bộ đang xem
            w.Img("lp_inner", 136, 257, 414, 157);
            var it = ById(g, sel, out int slot);
            if (it != null)
            {
                RichBox(w, 141, 262, 330, 148, PearlText(it));
                if (slot > 0) Btn4(w, "Tháo", 474, 262, 70, 22, Act(() => { if (g.UnequipPearl(slot)) { Note = "Đã tháo " + Items.ItemName(it) + " về Tráp."; } else Fail(g.UnequipPearlWhy(slot)); }));
                else
                {
                    Btn4(w, "Tách", 474, 262, 70, 22, Act(() => SplitOne(g, it)));
                    var t = w.Text("Chạm một ô để đeo", 474, 288, 74, 30, 10, GRAY, TextAnchor.UpperLeft); t.style.whiteSpace = WhiteSpace.Normal;
                }
                Btn4(w, "Bỏ chọn", 474, 386, 70, 22, () => { sel = -1; Host.Refresh(); });
                return;
            }
            RichBox(w, 141, 262, 330, 148, SuitText(g, view, on));
            if (suitId != 0)
            {
                Btn4(w, "Cấp −", 474, 262, 70, 22, () => { suitLv = Math.Max(1, suitLv - 1); Host.Refresh(); }, suitLv > 1);
                Btn4(w, "Cấp +", 474, 288, 70, 22, () => { suitLv = Math.Min(7, suitLv + 1); Host.Refresh(); }, suitLv < 7);
            }
        }

        /// <summary>Chữ của bộ: tên, cấp, bộ đang bật hay chưa, thứ tự loại theo ô, dòng chung và dòng riêng lưu phái của nhánh người chơi</summary>
        static string SuitText(Game g, LpSuit s, LpSuit on)
        {
            if (s == null)
                return "<color=" + GRAY + ">Chưa kích hoạt bộ nào. Đeo đủ 7 loại Thương Hải Châu đúng thứ tự yêu cầu của một bộ để kích hoạt thuộc tính bộ; cấp bộ bằng cấp Thương Hải Châu thấp nhất.\nChọn tên bộ bên trái để xem loại châu cần có ở từng ô.</color>";
            var sb = new System.Text.StringBuilder();
            bool act = on != null && on.Id == s.Id && on.Lv == s.Lv;
            sb.Append("<color=" + MAIN + "><b>Bộ " + s.Name + " cấp " + s.Lv + "</b></color>" + (act ? " <color=" + GREEN + ">(đang kích hoạt)</color>" : on != null && on.Id == s.Id ? " <color=" + GREEN + ">(đang kích hoạt cấp " + on.Lv + ")</color>" : "") + "\n");
            var names = new List<string>(); foreach (var c in s.Perm) names.Add(ThuongHai.CAT_NAME[c]);
            sb.Append("<color=" + GRAY + ">Ô 1 đến 7: " + string.Join(", ", names) + "</color>\n");
            foreach (var t in ThuongHai.SuitTexts(s, g.C.Branch))
            {
                string txt = t.HasV ? ThuongHai.Fill(t.Desc, N(t.V)) : t.Desc;
                if (t.HasV && !t.Desc.Contains("/1") && !t.Desc.Contains("/v1")) txt += " +" + N(t.V);
                sb.Append(t.Live ? "<color=" + (t.Route ? GREEN : SUB) + ">" + txt + "</color>\n" : "<color=" + GRAY + ">" + txt + " (chưa có tác dụng)</color>\n");
            }
            return sb.ToString().TrimEnd('\n');
        }

        /// <summary>Chạm ô châu ở tab Tin tức: đang chọn châu trong Tráp thì đeo vào ô (đổi chỗ nếu ô có châu); không thì chọn châu ở ô</summary>
        void ClickSlot(Game g, int k, Item it)
        {
            Msg = Note = null;
            var cur = ById(g, sel, out int from);
            if (cur != null && (from == 0 || (it == null && from != k)))
            {
                if (g.EquipPearl(cur.Id, k)) { Note = "Đã đeo " + Items.ItemName(cur) + " vào ô " + k + "."; sel = -1; }
                else Fail(g.EquipPearlWhy(cur.Id, k));
            }
            else sel = it != null && it.Id != sel ? it.Id : -1;
            Host.Refresh();
        }

        void SplitOne(Game g, Item it)
        {
            int n = ThuongHai.DustOf(ThuongHai.Of(it).Lv);
            if (g.SplitPearl(it.Id)) { Note = "Tách " + Items.ItemName(it) + " nhận " + n + " Bột Trân Châu."; sel = -1; if (lastId == it.Id) lastId = -1; pick.Remove(it.Id); }
            else Fail(g.SplitPearlWhy(it.Id));
        }

        /* ---------------- Giám định ---------------- */

        void IdentifyTab(Game g, Jx2Win w)
        {
            RichBox(w, 15, 65, 575, 70, Rich(ID_DESC), 12);
            // ô chờ giám định, mũi tên, ô kết quả (peral_identify_item)
            w.Img("lp_round", 205, 140, 60, 60);
            if (unidLv > 0 && !(g.UnidCount(unidLv, unidBind) > 0)) unidLv = 0;
            var ub = w.Box(215, 150, 40, 40, true);
            if (unidLv > 0) ub.Add(StackCell(ThuongHai.Unid(unidLv, unidBind), g.UnidCount(unidLv, unidBind), 40 * w.K, true, () => { unidLv = 0; Host.Refresh(); }));
            else w.Text("Chọn viên bên dưới", 175, 200, 120, 20, 11, GRAY, TextAnchor.MiddleCenter);
            w.Img("lp_arrow", 268, 155, 27, 11); w.Img("lp_arrow", 268, 168, 27, 11);
            w.Img("lp_slot", 310, 140, 55, 55);
            var res = ById(g, lastId, out _);
            var rb = w.Box(316, 146, 45, 45, true);
            if (res != null) rb.Add(PearlCell(res, 43 * w.K, false, () => { sel = res.Id; tab = 0; Host.Refresh(); }));
            else w.Text("Kết quả giám định", 300, 200, 90, 20, 11, GRAY, TextAnchor.MiddleCenter);
            // nút Giám định, Tách, số bột nhận được (peral_identify_area)
            string why = unidLv > 0 ? g.IdentifyPearlWhy(unidLv, unidBind) : "Chọn viên chưa giám định.";
            Btn4(w, "Giám định", 189, 218, 90, 22, Act(() =>
            {
                int before = g.C.PearlBag.Count;
                if (g.IdentifyPearl(unidLv, unidBind) && g.C.PearlBag.Count > before) { lastId = g.C.PearlBag[g.C.PearlBag.Count - 1].Id; Note = "Giám định nhận được " + Items.ItemName(g.C.PearlBag[g.C.PearlBag.Count - 1]) + "."; }
                else Fail(g.IdentifyPearlWhy(unidLv, unidBind) ?? "Không giám định được.");
            }), why == null);
            int dust = res != null ? ThuongHai.DustOf(ThuongHai.Of(res).Lv) : unidLv > 0 && ThuongHai.UnidSplit(unidLv) ? ThuongHai.DustOf(unidLv) : 0;
            Btn4(w, "Tách", 312, 218, 50, 22, Act(() =>
            {
                if (res != null) SplitOne(g, res);
                else if (g.SplitUnid(unidLv, unidBind)) Note = "Tách nhận " + dust + " Bột Trân Châu.";
                else Fail("Chỉ tách được viên chưa giám định cấp 1 đến 3.");
            }), dust > 0);
            if (dust > 0) w.Text("Tách nhận " + dust + " Bột Trân Châu", 368, 219, 180, 20, 12, BTN);
            // khung kết quả (peral_identify_bkg_right; tranh 底图2 không có trong dữ liệu nên dùng nền 底版3)
            w.Img("lp_base3", 16, 239, 570, 180);
            w.Text("Kết Quả Giám Định", 126, 243, 300, 20, 12, BTN, TextAnchor.MiddleCenter);
            w.Img("lp_inner", 156, 262, 250, 155);
            if (res != null) RichBox(w, 162, 266, 238, 148, PearlText(res));
            // viên chưa giám định đang có (khoảng trống bên trái khung kết quả): chạm để đặt vào ô chờ
            w.Text("Chưa giám định", 20, 262, 130, 16, 11, BTN, TextAnchor.MiddleCenter);
            int n = 0;
            for (int lv = 1; lv <= 7; lv++)
                foreach (var bind in new[] { false, true })
                {
                    double cnt = g.UnidCount(lv, bind); if (!(cnt > 0) || n >= 12) continue;
                    int L = lv; bool B = bind;
                    var box = w.Box(24 + n % 3 * 42, 282 + n / 3 * 42, 38, 38, true); n++;
                    box.Add(StackCell(ThuongHai.Unid(lv, bind), cnt, 38 * w.K, unidLv == lv && unidBind == bind, () => { unidLv = L; unidBind = B; lastId = -1; Host.Refresh(); }));
                }
            if (n == 0) { var t = w.Text("Không có viên nào.", 20, 282, 130, 30, 11, GRAY, TextAnchor.UpperCenter); t.style.whiteSpace = WhiteSpace.Normal; }
        }

        /* ---------------- Tôi Luyện ---------------- */

        void QuenchTab(Game g, Jx2Win w)
        {
            Slots(g, w, (k, it) => { Msg = Note = null; sel = it != null && it.Id != sel ? it.Id : -1; Host.Refresh(); }, null);
            var it = ById(g, sel, out _);
            w.Text("------Tôi Luyện------", 36, 263, 140, 15, 12, BTN, TextAnchor.MiddleCenter);
            w.Img("lp_cell", 79, 289, 45, 45);
            var eb = w.Box(80, 290, 43, 43, true);
            if (it != null) eb.Add(PearlCell(it, 43 * w.K, false, () => { sel = -1; Host.Refresh(); }));
            else { var t = w.Text("Chạm châu ở ô hay trong Tráp", 39, 334, 130, 28, 10, GRAY, TextAnchor.UpperCenter); t.style.whiteSpace = WhiteSpace.Normal; }
            string why = it != null ? g.QuenchPearlWhy(it.Id) : "Chọn châu để tôi luyện.";
            bool cost = it != null && ThuongHai.QuenchCost(it, out _, out _, out _);
            Btn4(w, "Tôi Luyện", 69, 366, 67, 22, Act(() =>
            {
                double h0 = SumHits(it);
                if (g.QuenchPearl(it.Id)) Note = "Tôi Luyện lần " + N(it.Plus) + (SumHits(it) > h0 ? " thành công." : " thất bại, thuộc tính phụ không giảm.");
                else Fail(g.QuenchPearlWhy(it.Id));
            }), why == null);
            if (cost)
            {
                ThuongHai.QuenchCost(it, out var vang, out var dust, out var rate);
                // ini đặt dòng tỷ lệ ở (207, 268) rộng 150, chữ game rộng hơn chữ client nên lùi trái cho khỏi chạm khung kết quả
                w.Text("Tỷ lệ thành công: " + N(rate * 100) + "%", 168, 268, 138, 20, 11, BTN);
                var money = w.Text(Fmt.Money(Economy.Vang(vang)), 226, 294, 120, 20, 12, g.C.Money >= Economy.Vang(vang) ? "#ffffff" : "#ff6b6b");
                money.enableRichText = true;
                w.Text("Tiêu hao:", 174, 334, 60, 20, 12, BTN);
                w.Img("lp_cell", 236, 326, 40, 40);
                var db = w.Box(238, 327, 36, 36, true); db.Add(StackCell(ThuongHai.DUST, dust, 36 * w.K, false, null));
                w.Text(N(g.C.Mats[ThuongHai.DUST]) + "/" + N(dust), 226, 368, 70, 16, 11, g.C.Mats[ThuongHai.DUST] >= dust ? GREEN : "#ff6b6b", TextAnchor.MiddleCenter);
            }
            else if (it != null) w.Text(why ?? "", 174, 290, 130, 40, 11, GRAY).style.whiteSpace = WhiteSpace.Normal;
            w.Text("-------Kết Quả Tôi Luyện-------", 309, 262, 240, 20, 12, BTN, TextAnchor.MiddleCenter);
            w.Img("lp_base3", 309, 277, 240, 125);
            if (it != null) RichBox(w, 314, 281, 232, 118, PearlText(it), 11);
        }
        // tổng số lần tôi luyện trúng của các dòng phụ (để báo thành công hay thất bại sau một lần tôi luyện)
        static double SumHits(Item it) { double s = 0; foreach (var l in ThuongHai.LinesOf(it)) if (!l.Main) s += l.Hits; return s; }

        /* ---------------- Tách ---------------- */

        void SplitTab(Game g, Jx2Win w)
        {
            w.Img("lp_base2", 2, 50, 597, 380);
            RichBox(w, 10, 60, 580, 56, Rich(SPLIT_DESC), 12);
            w.Text("------------------- Đặt Thương Hải Châu vào bên dưới -------------------", 0, 120, 600, 20, 12, BTN, TextAnchor.MiddleCenter);
            // dọn danh sách: châu không còn trong Tráp, viên chưa giám định đã hết
            pick.RemoveWhere(id => !g.C.PearlBag.Exists(x => x.Id == id));
            foreach (var key in new List<string>(pickUnid.Keys)) { int have = (int)g.C.Mats[key]; if (have <= 0) pickUnid.Remove(key); else if (pickUnid[key] > have) pickUnid[key] = have; }
            // ma trận 12 × 4 ô (Wnd_submit_area, submit_box1..48)
            var cells = new List<VisualElement>();
            foreach (var it in g.C.PearlBag) if (pick.Contains(it.Id)) { var x = it; cells.Add(PearlCell(it, 38 * w.K, false, () => { pick.Remove(x.Id); Host.Refresh(); })); }
            foreach (var kv in pickUnid) { string key = kv.Key; cells.Add(StackCell(key, kv.Value, 38 * w.K, false, () => { pickUnid.Remove(key); Host.Refresh(); })); }
            for (int i = 0; i < 48; i++)
            {
                float x = 50 + i % 12 * 40, y = 145 + i / 12 * 40;
                w.Img("lp_cell", x, y, 40, 40);
                if (i < cells.Count) w.Box(x + 1, y + 1, 38, 38, true).Add(cells[i]);
            }
            int total = 0;
            foreach (var it in g.C.PearlBag) if (pick.Contains(it.Id)) total += ThuongHai.DustOf(ThuongHai.Of(it).Lv);
            foreach (var kv in pickUnid) total += kv.Value * ThuongHai.DustOf(UnidLv(kv.Key));
            w.Text("Nhận " + N(total) + " Bột Trân Châu", 215, 309, 200, 20, 12, BTN, TextAnchor.MiddleCenter);
            w.Text("------------------- Chọn nhanh -------------------", 80, 325, 400, 20, 12, BTN, TextAnchor.MiddleCenter);
            float[] bx = { 0, 85, 170, 250, 335, 410, 495 };
            for (int lv = 1; lv <= 7; lv++) { int L = lv; Btn4(w, "Lv" + lv, 15 + bx[lv - 1], 346, 74, 22, () => { QuickPick(g, L); Host.Refresh(); }); }
            Btn4(w, "Tách nhanh", 204, 399, 90, 22, Act(() => SplitAll(g)), cells.Count > 0);
            Btn4(w, "Hủy bỏ", 332, 399, 90, 22, () => { pick.Clear(); pickUnid.Clear(); Host.Refresh(); }, cells.Count > 0);
            if (cells.Count == 0) w.Text("Chạm châu trong Tráp hay chọn nhanh theo cấp", 50, 225, 480, 20, 12, GRAY, TextAnchor.MiddleCenter);
        }
        static int UnidLv(string key) { var p = key.Substring(4).Split('_'); return int.TryParse(p[0], out var lv) ? lv : 0; }

        /// <summary>Chọn nhanh theo cấp: mọi châu cấp lv trong Tráp, cùng viên chưa giám định cấp lv nếu tách được (cấp 1–3), trong giới hạn 48 ô</summary>
        void QuickPick(Game g, int lv)
        {
            foreach (var it in g.C.PearlBag) { if (pick.Count + pickUnid.Count >= 48) return; if (ThuongHai.Of(it)?.Lv == lv) pick.Add(it.Id); }
            if (!ThuongHai.UnidSplit(lv)) return;
            foreach (var bind in new[] { false, true })
            {
                string key = ThuongHai.Unid(lv, bind); int have = (int)g.C.Mats[key];
                if (have > 0 && pick.Count + pickUnid.Count < 48) pickUnid[key] = have;
            }
        }

        void SplitAll(Game g)
        {
            int dust = 0, n = 0;
            foreach (var it in new List<Item>(g.C.PearlBag))
            {
                if (!pick.Contains(it.Id)) continue;
                int d = ThuongHai.DustOf(ThuongHai.Of(it).Lv);
                if (g.SplitPearl(it.Id)) { dust += d; n++; if (lastId == it.Id) lastId = -1; if (sel == it.Id) sel = -1; }
            }
            foreach (var kv in pickUnid)
            {
                int lv = UnidLv(kv.Key); bool bind = kv.Key.EndsWith("_k");
                for (int i = 0; i < kv.Value; i++) if (g.SplitUnid(lv, bind)) { dust += ThuongHai.DustOf(lv); n++; }
            }
            pick.Clear(); pickUnid.Clear();
            if (n > 0) Note = "Tách " + n + " viên, nhận " + N(dust) + " Bột Trân Châu."; else Fail("Không tách được viên nào.");
        }

        /* ---------------- Tráp ---------------- */

        Jx2Win TrapWin(Game g)
        {
            var c = g.C; var w = new Jx2Win("box_frame", BW, BH, K);
            w.Img("box_back", 6, 29, 220, 354);
            w.Text("Tráp", 43, 8, 112, 16, 16, Jx2Win.TITLE, TextAnchor.MiddleCenter);
            const int PAGE = 35; int pages = (ThuongHai.BAG_MAX + PAGE - 1) / PAGE; if (page >= pages) page = pages - 1;
            for (int i = 0; i < PAGE; i++)
            {
                int at = page * PAGE + i; if (at >= ThuongHai.BAG_MAX) break;
                if (at >= c.PearlBag.Count) continue;
                var it = c.PearlBag[at];
                var cell = PearlCell(it, w.CellSize, it.Id == sel || (tab == 3 && pick.Contains(it.Id)), () => ClickTrap(g, it));
                cell.tooltip = Items.ItemName(it);
                w.Cell(cell, i, 12, 34, 5);
            }
            // Bột Trân Châu, số ô đã dùng, lật trang
            w.Img("lp_cell", 12, 322, 26, 26);
            var tex = ItemArt.PearlCell(ThuongHai.CELL_DUST);
            if (tex != null) { var ic = w.Box(13, 323, 24, 24); ic.style.backgroundImage = tex; ic.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit; }
            w.Text("Bột Trân Châu " + Fmt.Num(c.Mats[ThuongHai.DUST]), 42, 327, 130, 14, 12, Jx2Win.LABEL);
            w.Text(Fmt.Num(c.PearlBag.Count) + "/" + ThuongHai.BAG_MAX, 160, 327, 60, 14, 12, c.PearlBag.Count >= ThuongHai.BAG_MAX ? "#ff6b6b" : Jx2Win.SILVER, TextAnchor.MiddleRight);
            w.Img("page_box", 27, 355, 39, 15);
            w.Btn("btn_prev", 13, 355, "Trang trước", () => { page--; Host.Refresh(); }, page > 0);
            w.Btn("btn_next", 42, 355, "Trang sau", () => { page++; Host.Refresh(); }, page + 1 < pages);
            w.Text(Fmt.Num(page + 1), 22, 356, 30, 12, 12, Jx2Win.SILVER, TextAnchor.MiddleCenter);
            w.Btn("btn_close", 207, 5, "Đóng", Host.Close);
            return w;
        }

        /// <summary>Chạm châu trong Tráp: tab Tách thì thêm, bỏ khỏi danh sách tách; tab khác thì chọn (bỏ chọn nếu chạm lại)</summary>
        void ClickTrap(Game g, Item it)
        {
            Msg = Note = null;
            if (tab == 3) { if (!pick.Remove(it.Id) && pick.Count + pickUnid.Count < 48) pick.Add(it.Id); }
            else { sel = sel == it.Id ? -1 : it.Id; if (tab != 0 && tab != 2) tab = 0; }
            Host.Refresh();
        }

        /// <summary>
        /// Nút mở bảng châu đặt trong bảng Nhân vật (btnLeftPearl của giao diện F3 JX2, tranh 官印按钮 ba khung): ấn vàng cỡ size, chữ nhỏ bên
        /// dưới; máy chưa có tranh JX2 thì nút chữ
        /// </summary>
        public static Button OpenBtn(PanelHost host, float size, bool caption)
        {
            Texture2D up = Jx2Win.Tex("btn_left_pearl"), down = Jx2Win.Tex("btn_left_pearl_1") ?? up, over = Jx2Win.Tex("btn_left_pearl_2") ?? up;
            var b = new Button(() => host?.Open("pearl")) { text = "", tooltip = "Thương Hải Châu" };
            b.style.backgroundColor = Color.clear; b.style.flexDirection = FlexDirection.Column; b.style.alignItems = Align.Center; b.style.flexShrink = 0;
            b.style.borderLeftWidth = b.style.borderRightWidth = b.style.borderTopWidth = b.style.borderBottomWidth = 0;
            b.style.paddingLeft = b.style.paddingRight = b.style.paddingTop = b.style.paddingBottom = 0;
            b.style.marginLeft = b.style.marginRight = b.style.marginTop = b.style.marginBottom = 0;
            var ic = new VisualElement { pickingMode = PickingMode.Ignore }; ic.style.width = ic.style.height = size;
            if (up != null)
            {
                ic.style.backgroundImage = up; ic.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit;
                b.RegisterCallback<PointerEnterEvent>(_ => ic.style.backgroundImage = over);
                b.RegisterCallback<PointerLeaveEvent>(_ => ic.style.backgroundImage = up);
                b.RegisterCallback<PointerDownEvent>(_ => ic.style.backgroundImage = down, TrickleDown.TrickleDown);
            }
            else { ic.style.backgroundColor = C("#3a2a1a"); Radius(ic, 4); }
            b.Add(ic);
            if (caption || up == null) { var l = Lbl("Thương Hải Châu", 10, "#f0d9a0", true); l.pickingMode = PickingMode.Ignore; l.style.unityTextAlign = TextAnchor.UpperCenter; l.style.marginTop = 1; b.Add(l); }
            return b;
        }

        /* ---------------- chụp soi (DevShot) ---------------- */
        /// <summary>Chỉ để chụp soi: tab, thao tác dựng sẵn khi mở bảng ("pearl", "pearl_bo", "pearl_id", "pearl_ql", "pearl_tach", "pearl_gt")</summary>
        public static string DevTag;
        /// <summary>
        /// Dựng cảnh chụp: cấp 100, đã vào phái; bảy châu cấp 5 ráp đúng một bộ (ô 4 cấp 3, nên bộ cấp 3), Tráp vài viên cấp 3–7 (RNG cố
        /// định), viên chưa giám định, Bột Trân Châu, tiền. Gọi qua lệnh công khai trừ phần nâng nhân vật
        /// </summary>
        public static void DevSeed(Game g, string tag)
        {
            var c = g.C; DevTag = tag;
            // dựng một lần cho cả loạt ảnh (Tráp không vượt BAG_MAX)
            if (c.Pearls != null && c.Pearls.Has("1")) return;
            if (c.Sect == "tanthu") { c.Sect = "vodang"; c.Branch = "daogia"; }
            c.Lvl = Math.Max(c.Lvl, 100); c.Pearls ??= new JsMap<Item>(); c.PearlBag ??= new List<Item>();
            var rng = new Rng(20261225);
            foreach (var s in ThuongHai.SuitList())
            {
                var hi = DevAssign(s.Perm, 5); var lo = DevAssign(s.Perm, 3); if (hi == null || lo == null) continue;
                for (int i = 0; i < 7; i++) { var it = ThuongHai.Make(i == 3 ? lo[i] : hi[i], c.NextId++, rng, false); c.PearlBag.Add(it); g.EquipPearl(it.Id, i + 1); }
                break;
            }
            foreach (var lv in new[] { 3, 4, 6, 7, 5 }) { var p = Array.Find(ThuongHai.PEARLS, x => x.Lv == lv && ThuongHai.MainLive(x) && x.Cat == 1 + (lv * 3) % 20); if (p != null) c.PearlBag.Add(ThuongHai.Make(p, c.NextId++, rng, lv == 7)); }
            c.Mats[ThuongHai.Unid(3, false)] += 4; c.Mats[ThuongHai.Unid(6, false)] += 1; c.Mats[ThuongHai.Unid(2, true)] += 3;
            c.Mats[ThuongHai.DUST] += 640; c.Money += Economy.Vang(500);
            g.Refresh(); g.Rev++;
        }
        static LpPearl[] DevAssign(int[] perm, int lv)
        {
            var pick = new LpPearl[perm.Length]; var used = new HashSet<int>();
            bool Go(int i)
            {
                if (i == perm.Length) return true;
                foreach (var p in ThuongHai.PEARLS)
                {
                    if (p.Cat != perm[i] || p.Lv != lv || !ThuongHai.MainLive(p) || used.Contains(p.Main)) continue;
                    pick[i] = p; used.Add(p.Main); if (Go(i + 1)) return true; used.Remove(p.Main);
                }
                return false;
            }
            return Go(0) ? pick : null;
        }
        void DevOpen(Game g, string tag)
        {
            var bag = g.C.PearlBag;
            switch (tag)
            {
                case "pearl_bo": suitId = 5; suitLv = 6; break;
                case "pearl_id": tab = 1; unidLv = 6; unidBind = false; if (g.IdentifyPearl(6, false)) lastId = bag[bag.Count - 1].Id; unidLv = 3; break;
                case "pearl_ql": tab = 2; sel = g.C.Pearls["2"]?.Id ?? -1; break;
                case "pearl_tach": tab = 3; QuickPick(g, 3); QuickPick(g, 2); break;
                case "pearl_gt": tab = 4; break;
                default: if (bag.Count > 0) sel = bag[bag.Count - 1].Id; break;
            }
        }

        /* ---------------- chữ gốc của client JX2 (ini shiina/e1bf0ad9) ---------------- */
        const string ID_DESC = "Giám định Thương Hải Châu:<enter/>1. Đặt Thương Hải Châu chưa giám định vào ô chờ giám định bên trái, nhấp chọn giám định để xem thông tin chi tiết.<enter/>2. Nếu không hài lòng với kết quả giám định, có thể chọn tách để nhận số Bột Trân Châu như ở khung bên phải.";
        const string SPLIT_DESC = "Tách Thương Hải Châu:<enter/>Tách là một tính năng rất tiện lợi. Đại hiệp có thể đặt Thương Hải Châu Lv1, 2, 3 chưa giám định hoặc đã nhận về túi vào ô tách, tách nhiều Thương Hải Châu cùng lúc.";
        /// <summary>Giới thiệu (peral_describenew); câu nguồn châu đổi theo game: lật bài sau mỗi ải Kiếm Đãng Yến Vân và trùm từ cấp 100</summary>
        const string INTRO = "<color=green>Nhận Thương Hải Châu<color><enter/>Vượt ải Kiếm Đãng Yến Vân có cơ hội lật thẻ nhận Thương Hải Châu chưa giám định; hạ trùm từ cấp 100 cũng có cơ hội nhận.<enter/> <enter/><color=green>Giám định Thương Hải Châu<color><enter/>Thương Hải Châu chưa giám định có thể đem giám định để nhận thuộc tính, gồm <color=yellow>thuộc tính chính, thuộc tính phụ. Thương Hải Châu cấp càng cao, nhận càng nhiều dòng thuộc tính phụ, Lv1 và Lv2 không nhận thuộc tính phụ.<color><enter/> <enter/><color=green>Tách Thương Hải Châu<color><enter/>Nếu không hài lòng với kết quả giám định, có thể tách Thương Hải Châu thành Bột Trân Châu. <color=yellow>Thương Hải Châu chưa giám định Lv1, 2, 3 và Thương Hải Châu đã giám định<color> có thể đem Tách Nhanh để nhận Bột Trân Châu.<enter/> <enter/><color=green>Tôi Luyện<color><enter/>Dùng Bột Trân Châu để tôi luyện Thương Hải Châu đã giám định. Tôi luyện sẽ tăng thuộc tính phụ cho Thương Hải Châu.<enter/>Tôi Luyện cần tốn Vàng, mỗi lần có xác suất thành công nhất định, thất bại sẽ không giảm thuộc tính phụ của Thương Hải Châu. Tôi Luyện càng nhiều lần, xác suất thành công càng cao. Khi số lần tôi luyện là bội số của 5, chắc chắn thành công. Được Tôi Luyện tối đa 20 lần, mỗi lần thao tác dù thành công hay thất bại cũng tính là 1 lần.<enter/>Có thể xem số lần Tôi Luyện trong phần thông tin đạo cụ. Thương Hải Châu Lv1 và Lv2 không thể Tôi Luyện.<enter/> <enter/><color=green>Bộ Trang Bị<color><enter/>Thương Hải Châu có thể dùng riêng biệt, mỗi khi trang bị đều kích hoạt thuộc tính chính và phụ của Thương Hải Châu. Không thể trang bị Thương Hải Châu cùng loại hoặc cùng thuộc tính chính.<enter/>Nếu muốn kích hoạt thuộc tính bộ trang bị, cần có đủ 7 loại Thương Hải Châu, bộ khác nhau cần loại Thương Hải Châu khác nhau. 7 loại Thương Hải Châu phải đặt theo đúng thứ tự yêu cầu của bộ trang bị mới có thể kích hoạt thuộc tính bộ.<enter/>Thuộc tính bộ trang bị chia thành Lv1 đến Lv7, có thể xem thông tin loại Thương Hải Châu cần có cho mỗi bộ trong giao diện chính.<enter/>Cấp bộ trang bị có thể kích hoạt tùy thuộc vào cấp Thương Hải Châu thấp nhất trong bộ trang bị hiện tại.<enter/>Thuộc tính bộ chia thành thuộc tính thông dụng và thuộc tính dành cho lưu phái. Trong đó, thuộc tính dành cho lưu phái chỉ xuất hiện trong bộ trang bị Lv6 và Lv7.<enter/> <enter/><color=green>Điều kiện<color><enter/>Cần đạt cấp 100 hoặc đã trùng sinh, và đã gia nhập môn phái. Chỉ hoán đổi Thương Hải Châu trong kiểu Luyện Công.";
    }
}
