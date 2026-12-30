using System;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;

namespace LacKiem.Runtime.UI
{
    /// <summary>Bộ dựng giao diện dùng chung cho HUD và các bảng (khung, chữ, nút, hàng, lưới, thanh).</summary>
    public static class Ui
    {
        /// <summary>
        /// Bộ font của cả game (docs/thiet-ke/giao-dien/README.md, dòng token "Chữ"): Body là Oswald SemiBold cho nội dung, Bold và Disp
        /// cùng là Oswald Bold cho chữ đậm, tiêu đề, tên, nút, con số (chủ dự án chọn 19/12/2026, thay Phudu và Be Vietnam Pro).
        /// Lbl(bold: true) và mọi nút dùng Disp; câu dài cần đậm thì gọi LblB hoặc UseBold. Nạp một lần bằng LoadFonts.
        /// </summary>
        public static FontAsset Body, Bold, Disp;

        /// <summary>Ba tập ký tự của mỗi font (scripts/font-woff.py tách từ @fontsource): tập đầu là font chính, hai tập sau là font dự phòng theo đúng thứ tự này</summary>
        static readonly string[] FONT_SETS = { "latin", "vietnamese", "latin-ext" };
        /// <summary>Cỡ lấy mẫu, lề SDF và cạnh atlas dùng chung cho mọi tập, để nét và viền chữ của glyph lấy từ font dự phòng giống font chính</summary>
        const int FONT_PT = 72, FONT_PAD = 8, FONT_ATLAS = 1024;
        /// <summary>
        /// Khung dòng đặt chung cho cả ba font, tính theo cỡ chữ: bằng đúng khung dòng của Noto Sans trước đây (lên 1,069, xuống 0,293),
        /// nên mọi nhãn cao như cũ, đường chân chữ không đổi, và dấu chồng của chữ hoa (Ấ, Ễ, Ộ) có chỗ. Khung gốc của Be Vietnam Pro
        /// chỉ lên 1,0 trong khi dấu chồng vươn tới 1,26; của Phudu là 1,025 và 0,2.
        /// </summary>
        internal const float LINE_UP = 1.069f, LINE_DOWN = 0.293f;

        /// <summary>Nạp ba font từ Resources/Fonts, mỗi font một Font Asset động có hai font dự phòng. Gọi nhiều lần chỉ nạp một lần</summary>
        public static void LoadFonts()
        {
            if (Body != null && Disp != null) return;
            // Chủ dự án chọn Oswald cho cả game (19/12/2026): SemiBold cho nội dung, Bold cho chữ đậm, tiêu đề, tên, nút, con số
            var body = Family("Oswald-600"); var bold = Family("Oswald-700"); var disp = bold;
            Body = body[0]; Bold = bold[0] ?? Body; Disp = disp[0] ?? Bold;
            // Chữ đặt kiểu đậm (thẻ <b>, FontStyle.Bold) trong font nội dung lấy nét đậm thật của Oswald Bold thay vì tô dày giả.
            // Nối theo từng tập ký tự, để chữ có dấu tìm thấy ở font dự phòng cũng ra nét đậm thật, không lẫn hai kiểu trong một từ.
            for (int i = 0; i < FONT_SETS.Length; i++)
                if (body[i] != null && bold[i] != null && body[i].fontWeightTable != null && body[i].fontWeightTable.Length > 7) body[i].fontWeightTable[7].regularTypeface = bold[i];
            if (Body == null) Debug.LogWarning("[LacKiem] Không thấy font Oswald trong Resources/Fonts.");
        }

        /// <summary>
        /// Một font ghép từ ba tệp con: chữ tiếng Việt lấy chữ không dấu ở tập latin và chữ có dấu ở tập vietnamese ngay trong một từ.
        /// TextCore tìm glyph thiếu trong fallbackFontAssetTable của font chính và tự thêm vào atlas động của font dự phòng.
        /// Trả ba Font Asset theo thứ tự FONT_SETS (phần tử đầu là font chính; tệp thiếu thì null, tập sau lên làm font chính).
        /// </summary>
        static FontAsset[] Family(string name)
        {
            var all = new FontAsset[FONT_SETS.Length]; FontAsset first = null;
            for (int i = 0; i < FONT_SETS.Length; i++)
            {
                string set = FONT_SETS[i];
                var f = Resources.Load<Font>("Fonts/" + name + "-" + set);
                if (f == null) { Debug.LogWarning($"[LacKiem] Không thấy font Fonts/{name}-{set} trong Resources."); continue; }
                var fa = FontAsset.CreateFontAsset(f, FONT_PT, FONT_PAD, UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA, FONT_ATLAS, FONT_ATLAS, AtlasPopulationMode.Dynamic, true);
                if (fa == null) { Debug.LogWarning($"[LacKiem] Không tạo được Font Asset cho {name}-{set}."); continue; }
                fa.name = name + "-" + set; fa.hideFlags = HideFlags.HideAndDontSave;
                var fi = fa.faceInfo; float pt = fi.pointSize;
                fi.ascentLine = LINE_UP * pt; fi.descentLine = -LINE_DOWN * pt; fi.lineHeight = (LINE_UP + LINE_DOWN) * pt; fa.faceInfo = fi;
                all[i] = fa;
                if (first == null) { first = fa; first.fallbackFontAssetTable = new System.Collections.Generic.List<FontAsset>(); }
                else first.fallbackFontAssetTable.Add(fa);
            }
            if (all[0] == null) all[0] = first;
            return all;
        }

        /// <summary>Gán font chữ hiển thị (Oswald Bold) cho một phần tử: tiêu đề, tên, nút, con số</summary>
        public static T UseDisp<T>(T e) where T : VisualElement { if (Disp != null) e.style.unityFontDefinition = FontDefinition.FromSDFFont(Disp); return e; }
        /// <summary>Gán font nội dung đậm (Oswald Bold): câu dài cần đậm mà Phudu khó đọc</summary>
        public static T UseBold<T>(T e) where T : VisualElement { if (Bold != null) e.style.unityFontDefinition = FontDefinition.FromSDFFont(Bold); return e; }
        /// <summary>Gán font nội dung thường cho gốc của một cây giao diện</summary>
        public static void UseBody(VisualElement root) { LoadFonts(); if (Body != null) root.style.unityFontDefinition = FontDefinition.FromSDFFont(Body); }

        /// <summary>
        /// Số đều cột: Phudu không có chữ số đều bề rộng (số 1 hẹp hơn số 0), nên đồng hồ đếm mỗi giây sẽ giật. Bọc từng cụm chữ số
        /// trong thẻ mspace để mỗi chữ số chiếm cùng một ô; dấu hai chấm, dấu chấm giữ bề rộng tự nhiên. Chỉ dùng cho chữ đổi mỗi giây.
        /// </summary>
        public static string Mono(string s, float em = 0.56f)
        {
            var sb = new System.Text.StringBuilder(s.Length + 40); bool inNum = false;
            string open = "<mspace=" + em.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) + "em>";
            foreach (char ch in s)
            {
                bool d = ch >= '0' && ch <= '9';
                if (d && !inNum) sb.Append(open); else if (!d && inNum) sb.Append("</mspace>");
                inNum = d; sb.Append(ch);
            }
            if (inNum) sb.Append("</mspace>");
            return sb.ToString();
        }

        public static Color C(string h, float a = 1) => Iso.Hex(h, a);

        public static Label Lbl(string t = "", int size = 15, string col = null, bool bold = false)
        {
            var l = new Label(Emo.Coins(t)) { pickingMode = PickingMode.Ignore };
            l.style.fontSize = size; if (col != null) l.style.color = C(col);
            l.style.marginLeft = l.style.marginRight = l.style.marginTop = l.style.marginBottom = 0;
            l.style.paddingLeft = l.style.paddingRight = l.style.paddingTop = l.style.paddingBottom = 0;
            if (bold) UseDisp(l);
            l.style.whiteSpace = WhiteSpace.Normal;
            return l;
        }

        /// <summary>Chữ nội dung đậm (Oswald Bold) cho câu dài; chữ đậm ngắn (tên, số, tiêu đề) thì dùng Lbl với bold</summary>
        public static Label LblB(string t = "", int size = 15, string col = null) => UseBold(Lbl(t, size, col));

        public static VisualElement Box(float pad = 10, string bg = "#140f0c", float a = 0.78f)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore };
            e.style.backgroundColor = C(bg, a);
            e.style.paddingLeft = e.style.paddingRight = pad; e.style.paddingTop = e.style.paddingBottom = pad * 0.7f;
            Radius(e, 6); Border(e, "#c9a24a", 0.45f);
            return e;
        }

        public static void Radius(VisualElement e, float r) =>
            e.style.borderTopLeftRadius = e.style.borderTopRightRadius = e.style.borderBottomLeftRadius = e.style.borderBottomRightRadius = r;

        public static void Border(VisualElement e, string col, float a, float w = 1)
        {
            e.style.borderLeftWidth = e.style.borderRightWidth = e.style.borderTopWidth = e.style.borderBottomWidth = w;
            e.style.borderLeftColor = e.style.borderRightColor = e.style.borderTopColor = e.style.borderBottomColor = C(col, a);
        }

        public static void Abs(VisualElement e, float? left = null, float? top = null, float? right = null, float? bottom = null)
        {
            e.style.position = Position.Absolute;
            if (left != null) e.style.left = left.Value; if (top != null) e.style.top = top.Value;
            if (right != null) e.style.right = right.Value; if (bottom != null) e.style.bottom = bottom.Value;
        }

        public static Button Btn(string text, Action fn, string bg = "#3a2a1a", int size = 14)
        {
            var b = UseDisp(new Button(fn) { text = text });
            b.style.fontSize = size; b.style.color = C("#f6ead0");
            b.style.backgroundColor = C(bg, 0.92f);
            b.style.paddingLeft = b.style.paddingRight = 10; b.style.paddingTop = b.style.paddingBottom = 5;
            b.style.marginLeft = b.style.marginRight = 3; b.style.marginTop = b.style.marginBottom = 3;
            Radius(b, 5); Border(b, "#c9a24a", 0.7f);
            b.style.unityTextAlign = TextAnchor.MiddleCenter; b.style.whiteSpace = WhiteSpace.Normal;
            // Nút chữ có ấn icon tiên hiệp đầu trái (UiIcons, chủ dự án 22/12/2026)
            return UiIcons.Dress(b);
        }

        /// <summary>Hàng ngang, xuống dòng khi hết chỗ nếu wrap.</summary>
        public static VisualElement Row(bool wrap = false)
        {
            var r = new VisualElement { pickingMode = PickingMode.Ignore };
            r.style.flexDirection = FlexDirection.Row; r.style.alignItems = Align.Center;
            if (wrap) r.style.flexWrap = Wrap.Wrap;
            return r;
        }

        /// <summary>Cột cuộn được, dùng cho nội dung dài trong bảng.</summary>
        public static ScrollView Scroll()
        {
            var s = new ScrollView(ScrollViewMode.Vertical);
            s.style.flexGrow = 1; s.style.flexShrink = 1;
            return FixScroll(s);
        }

        /// <summary>
        /// PanelSettings dùng theme rỗng, nên ScrollView thiếu style nền của Unity: phần chứa nội dung bị ép bằng khung nhìn
        /// và mọi khối con co lại đè lên nhau. Đặt lại các style đó bằng tay, kèm thanh cuộn mảnh màu vàng.
        /// </summary>
        public static ScrollView FixScroll(ScrollView s)
        {
            s.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            s.style.overflow = Overflow.Hidden;
            var vp = s.contentViewport;
            vp.style.flexGrow = 1; vp.style.flexShrink = 1; vp.style.overflow = Overflow.Hidden;
            var row = vp.parent; // vùng nội dung cộng thanh cuộn dọc
            if (row != null) { row.style.flexDirection = FlexDirection.Row; row.style.flexGrow = 1; row.style.flexShrink = 1; }
            var cc = s.contentContainer;
            cc.style.flexShrink = 0; cc.style.flexGrow = 0;
            // Thanh cuộn dọc: bỏ hai nút mũi tên, rãnh tối, con trượt vàng
            var sc = s.verticalScroller;
            sc.style.width = 6; sc.style.marginLeft = 4; sc.style.flexShrink = 0;
            sc.lowButton.style.display = DisplayStyle.None; sc.highButton.style.display = DisplayStyle.None;
            var sl = sc.slider; sl.style.flexGrow = 1; sl.style.marginLeft = sl.style.marginRight = sl.style.marginTop = sl.style.marginBottom = 0;
            var drag = sl.Q("unity-drag-container"); if (drag != null) drag.style.flexGrow = 1;
            var track = sl.Q("unity-tracker");
            if (track != null) { Abs(track, 0, 0, 0, 0); track.style.backgroundColor = C("#000000", 0.35f); Radius(track, 3); }
            var dr = sl.Q("unity-dragger");
            if (dr != null) { dr.style.position = Position.Absolute; dr.style.left = 0; dr.style.right = 0; dr.style.width = Length.Percent(100); dr.style.backgroundColor = C("#c9a24a", 0.7f); Radius(dr, 3); }
            // Vuốt cuộn trên màn cảm ứng: ScrollView chỉ bắt đầu cuộn khi lần chạm đi qua contentContainer (PointerDown pha TrickleDown).
            // Phần chứa nội dung để Ignore thì chạm lên chữ (nhãn đều Ignore) rơi vào khung ngoài của ScrollView, vuốt không cuộn; con lăn
            // chuột vẫn cuộn vì WheelEvent bắt ở chính ScrollView (thẻ chi tiết của quầy hàng NPC từng bị, 30/12/2026). Đừng đặt Ignore
            s.contentContainer.pickingMode = PickingMode.Position;
            // Vùng cuộn giữ con trỏ khi đang vuốt: lần nhấc tay chỉ tới chính phần chứa nội dung (pha TrickleDown của gốc không thấy), nên
            // báo nhấc tay cho Ui.TouchHeld ở đây
            s.contentContainer.RegisterCallback<PointerUpEvent>(e => TouchSet(e.pointerId, false), TrickleDown.TrickleDown);
            s.contentContainer.RegisterCallback<PointerCancelEvent>(e => TouchSet(e.pointerId, false), TrickleDown.TrickleDown);
            return s;
        }

        /* ---------- Giữ vị trí cuộn qua lần dựng lại ---------- */

        static readonly LacKiem.Present.ScrollMemo scrollMemo = new LacKiem.Present.ScrollMemo();
        /// <summary>Tên đặt cho vùng cuộn đã gắn Keep (tiền tố cộng area), để DevShot tìm vùng cuộn mà vuốt thử</summary>
        public const string KEEP_NAME = "lk-keep:";
        /// <summary>Sau chừng này mili giây từ lúc gắn vào cây thì thôi cố cuộn về chỗ cũ (nội dung không cao lại đủ thì giữ chỗ hiện có)</summary>
        const long KEEP_SETTLE_MS = 600;

        /// <summary>
        /// Giữ vị trí cuộn của sv qua các lần bảng dựng lại (g.Rev đổi khi đang đánh quái, nhặt đồ, hết hiệu ứng; bấm một nút). area là khóa
        /// ổn định của chỗ cuộn, bắt đầu bằng id bảng ("bag.card", "char.card"…); subject là thứ đang xem trong chỗ đó (id món, khóa món
        /// hàng). Cùng subject với lần dựng trước thì cuộn về chỗ cũ, khác thì về đầu. Mở lại bảng thì về đầu (PanelHost gọi ForgetScroll).
        /// Gọi ngay sau khi tạo ScrollView, trước hay sau khi thêm vào cây đều được. Trả lại sv
        /// </summary>
        public static ScrollView Keep(ScrollView sv, string area, string subject = "")
        {
            sv.name = KEEP_NAME + area;
            int gen = scrollMemo.Begin(area, subject, out float want);
            bool settled = want <= 0.5f;
            sv.verticalScroller.valueChanged += v => { if (settled) scrollMemo.Save(area, gen, v); };
            if (settled) return sv;
            // Đặt ngay khi chưa đo: con trượt mới tạo có trần rất lớn nên nhận số, lần đo đầu chỉ kẹp lại nếu nội dung ngắn đi; khung đầu
            // tiên đã vẽ ở chỗ cũ, không nháy lên đầu rồi mới xuống
            sv.scrollOffset = new Vector2(sv.scrollOffset.x, want);
            EventCallback<GeometryChangedEvent> geo = null; EventCallback<PointerDownEvent> down = null; EventCallback<WheelEvent> wheel = null;
            void Done()
            {
                if (settled) return;
                settled = true;
                sv.contentContainer.UnregisterCallback(geo);
                sv.UnregisterCallback(down, TrickleDown.TrickleDown); sv.UnregisterCallback(wheel, TrickleDown.TrickleDown);
                scrollMemo.Save(area, gen, sv.scrollOffset.y);
            }
            // Nội dung cao dần qua vài lần đo (tranh tải sau): cuộn lại về chỗ cũ tới khi đủ cao, người chơi chạm hay lăn chuột, hay hết giờ
            geo = _ =>
            {
                float hi = sv.verticalScroller.highValue;
                if (float.IsNaN(hi) || hi > 1e8f) return;
                float y = Mathf.Min(want, Mathf.Max(0, hi));
                if (Mathf.Abs(sv.scrollOffset.y - y) > 0.5f) sv.scrollOffset = new Vector2(sv.scrollOffset.x, y);
                if (hi >= want - 0.5f) Done();
            };
            down = _ => Done(); wheel = _ => Done();
            sv.contentContainer.RegisterCallback(geo);
            sv.RegisterCallback(down, TrickleDown.TrickleDown); sv.RegisterCallback(wheel, TrickleDown.TrickleDown);
            sv.schedule.Execute(Done).StartingIn(KEEP_SETTLE_MS);
            return sv;
        }

        /// <summary>Quên chỗ cuộn của mọi vùng có khóa bắt đầu bằng prefix (bảng vừa mở lại)</summary>
        public static void ForgetScroll(string prefix) => scrollMemo.Forget(prefix);

        /* ---------- Ngón tay đang đè trên giao diện ---------- */

        static readonly bool[] touchDown = new bool[PointerId.maxPointers];
        static int touchN;
        /// <summary>Giờ thật lúc ngón tay gần nhất đè xuống</summary>
        static float touchAt;
        /// <summary>Đè quá chừng này giây thì thôi coi là đang vuốt (lần nhấc tay bị lọt mà máy không có Touchscreen để hỏi): bảng lại dựng theo g.Rev</summary>
        const float TOUCH_MAX_S = 6;

        /// <summary>
        /// Theo dõi ngón tay (cảm ứng, bút; không tính chuột) đè xuống và nhấc lên trên cây giao diện root (gốc UIDocument của HUD, gọi một
        /// lần), ở pha TrickleDown của gốc. Phần tử đang giữ con trỏ (vùng cuộn đang vuốt, nút đang bấm) nhận lần nhấc tay một mình, gốc
        /// không thấy: vùng cuộn qua FixScroll tự báo, còn lại TouchHeld hỏi Input System hay hết hạn TOUCH_MAX_S
        /// </summary>
        public static void TrackTouch(VisualElement root)
        {
            root.RegisterCallback<PointerDownEvent>(e => { if (e.pointerType != UnityEngine.UIElements.PointerType.mouse) TouchSet(e.pointerId, true); }, TrickleDown.TrickleDown);
            root.RegisterCallback<PointerUpEvent>(e => TouchSet(e.pointerId, false), TrickleDown.TrickleDown);
            root.RegisterCallback<PointerCancelEvent>(e => TouchSet(e.pointerId, false), TrickleDown.TrickleDown);
        }

        static void TouchSet(int id, bool on)
        {
            if (on) touchAt = Time.unscaledTime;
            if (id < 0 || id >= touchDown.Length || touchDown[id] == on) return;
            touchDown[id] = on; touchN += on ? 1 : -1;
        }

        static void TouchClear() { Array.Clear(touchDown, 0, touchDown.Length); touchN = 0; }

        /// <summary>
        /// Có ngón tay đang đè trên giao diện (đang vuốt thẻ, danh sách): bảng hoãn dựng lại theo g.Rev tới lúc nhấc tay, vì dựng lại thay
        /// vùng cuộn mới giữa lúc vuốt thì cử chỉ vuốt mất (vùng mới không nhận lần chạm đầu). Lần nhấc tay có thể không tới gốc (phần tử
        /// giữ con trỏ, nhấc ngoài mọi phần tử bắt chạm), nên máy có màn cảm ứng thì hỏi thêm Input System (không còn ngón nào đè thì xóa),
        /// và đè quá TOUCH_MAX_S giây cũng xóa, để bảng không bao giờ đứng im mãi
        /// </summary>
        public static bool TouchHeld
        {
            get
            {
                if (touchN <= 0) return false;
                if (Time.unscaledTime - touchAt > TOUCH_MAX_S) { TouchClear(); return false; }
                var ts = UnityEngine.InputSystem.Touchscreen.current;
                if (ts == null) return true;
                var all = ts.touches;
                for (int i = 0; i < all.Count; i++) if (all[i].press.isPressed) return true;
                TouchClear();
                return false;
            }
        }

        /// <summary>Dòng "nhãn: giá trị".</summary>
        public static VisualElement KV(string k, string v, string vcol = "#f6ead0")
        {
            var r = Row(); r.style.justifyContent = Justify.SpaceBetween; r.style.marginBottom = 2;
            r.Add(Lbl(k, 14, "#bfb4a0")); r.Add(Lbl(v, 14, vcol));
            return r;
        }

        /// <summary>Thanh tiến độ đơn giản, k từ 0 tới 1.</summary>
        public static VisualElement Meter(float k, string col, float w = 160, float h = 8)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore };
            e.style.width = w; e.style.height = h; e.style.backgroundColor = C("#000000", 0.55f); Radius(e, 3);
            var f = new VisualElement { pickingMode = PickingMode.Ignore };
            f.style.height = Length.Percent(100); f.style.width = Length.Percent(Mathf.Clamp01(k) * 100); f.style.backgroundColor = C(col); Radius(f, 3);
            e.Add(f); return e;
        }

        /// <summary>Tiêu đề nhóm trong bảng.</summary>
        public static Label Head(string t) { var l = Lbl(t, 16, "#e8c46a", true); l.style.marginTop = 8; l.style.marginBottom = 4; return l; }
    }
}
