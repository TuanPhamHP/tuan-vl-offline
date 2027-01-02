using LacKiem.Runtime.UI;
using System;
using System.Collections.Generic;
using System.Text;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;

namespace LacKiem.Runtime
{
    /// <summary>
    /// HUD tạm cho demo bằng UI Toolkit: một UIDocument, PanelSettings tạo lúc chạy. Lớp phủ chữ trên thế giới (tên, thanh máu,
    /// chữ nổi) nằm dưới HUD trong cùng cây. Chỉ đọc state và nghe sự kiện; nút bấm gọi lệnh của Game qua App.
    /// </summary>
    public sealed partial class Hud : MonoBehaviour
    {
        App app;
        /// <summary>Thanh menu và các bảng (túi đồ, nhân vật…); đăng ký bảng ở PanelRegistry.</summary>
        public PanelHost Panels { get; private set; }
        /// <summary>Tiểu Thế Giới (nút ở hàng icon trên)</summary>
        public TheLucView SonMon { get; private set; }
        /// <summary>Gốc cây giao diện của HUD (màn phủ kín như màn mở túi gắn vào đây)</summary>
        public VisualElement Root => root;
        /// <summary>
        /// Trong trận lôi đài: ẩn bảng nhiệm vụ, nhật ký và hàng icon menu (loi-dai.md mục 7); hết trận hiện lại. Hàng ô phím tắt vật phẩm vẫn
        /// hiện vì lôi đài cho uống thuốc (Arena.POTS bình sinh lực mỗi trận) và trên máy tính hai ô bình cũ đã nhập vào hàng này. Thanh tụ khí và
        /// thanh vận chiêu nằm trong khối nhật ký ở màn ngang nên được giữ hiện riêng (DuelKeep; chủ dự án báo 02/01/2027 mất thanh đếm tụ khí khi PK)
        /// </summary>
        public void DuelMode(bool on)
        {
            var v = on ? Visibility.Hidden : Visibility.Visible;
            // minimap cũng ẩn: map lôi đài chưa có hình thu nhỏ riêng
            foreach (var e in new[] { questBox, logWrap, iconGrid, mmFrame, colBox, menuTall, menuLand, menuGrid }) if (e != null) e.style.visibility = v;
            duelOn = on; DuelKeep();
        }
        bool duelOn;
        /// <summary>
        /// Trong trận lôi đài: thanh tụ khí, thanh vận chiêu hiện dù khối nhật ký chứa chúng bị ẩn (visibility của con đè của cha); hết trận trả về
        /// theo cha để Tiểu Thế Giới ẩn khối nhật ký thì ẩn theo. Gọi lại khi dựng thanh tụ khí giữa trận
        /// </summary>
        void DuelKeep()
        {
            foreach (var e in new[] { qiBar, castBox }) if (e != null) e.style.visibility = duelOn ? new StyleEnum<Visibility>(Visibility.Visible) : new StyleEnum<Visibility>(StyleKeyword.Null);
        }
        /// <summary>
        /// Mở Tiểu Thế Giới (TheLucView, lớp phủ kín màn): ẩn cụm chiêu, thuốc nhanh, minimap, bảng nhiệm vụ, nhật ký, hàng icon, khung người
        /// chơi và joystick (nhả ngón đang giữ); nhãn thế giới ngoài và hộp trọng thương mặc định không hiện (Tiểu Thế Giới có báo riêng)
        /// </summary>
        public void IslandMode(bool on)
        {
            Island = on; var v = on ? Visibility.Hidden : Visibility.Visible;
            foreach (var e in new[] { questBox, logWrap, iconGrid, mmFrame, colBox, cluster, quick, trBox, menuTall, menuGrid, meBox, stickBase, obBar }) if (e != null) e.style.visibility = v;
            if (on) StickUp();
            if (leapBtn?.El != null) leapBtn.El.style.visibility = v;
            if (!on) IslandPanel(false);
            deathShown = !g0Dead; // để Death dựng lại hộp theo trạng thái mới
        }
        /// <summary>Bảng cũ của Tiểu Thế Giới gọi khi mở, đóng: khung người chơi ẩn suốt lúc Tiểu Thế Giới mở, hiện lại khi rời</summary>
        public void IslandPanel(bool on)
        {
            if (meBox != null) meBox.style.visibility = Island ? Visibility.Hidden : Visibility.Visible;
        }
        public bool Island { get; private set; }
        bool g0Dead;
        /// <summary>Mép dưới của khung người chơi (đơn vị gốc HUD), để đặt nút nhỏ ngay bên dưới</summary>
        public Rect MeRect => meBox != null ? meBox.worldBound : default;
        UIDocument doc;
        /// <summary>Các lớp từ dưới lên (npc.md mục 3.3): chữ trên thế giới, HUD (cả bảng lớn), tấm hội thoại NPC, thông báo (toast, băng chữ)</summary>
        VisualElement root, overlay, hud, npcLayer, top;
        /// <summary>Tuyết rơi (UI.Snow), dưới cả lớp chữ trên thế giới</summary>
        Snow snow;
        float hudT;

        /// <summary>Đang gõ chữ trong ô nhập (ô tìm của bảng Bản đồ…): phím tắt, phím đi của game tạm tắt</summary>
        public bool Typing
        {
            get
            {
                var f = root?.focusController?.focusedElement as VisualElement;
                while (f != null && !(f is TextField)) f = f.parent;
                return f != null;
            }
        }

        /* ---------- Dựng cây giao diện ---------- */
        void Awake()
        {
            var ps = ScriptableObject.CreateInstance<PanelSettings>();
            ps.name = "lk-panel";
            ps.themeStyleSheet = ScriptableObject.CreateInstance<ThemeStyleSheet>();
            ps.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            ps.referenceResolution = Quality.UiRef;
            ps.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            ps.match = 0.5f;
            // Biểu cảm chat JX2 trong chữ (giang hồ 100 bot): sprite mặc định của PanelSettings
            Emo.Setup(ps);
            var go = new GameObject("UIDocument"); go.SetActive(false); go.transform.SetParent(transform, false);
            doc = go.AddComponent<UIDocument>(); doc.panelSettings = ps;
            go.SetActive(true);
            root = doc.rootVisualElement;
            root.pickingMode = PickingMode.Ignore;
            root.style.position = Position.Absolute; root.style.left = 0; root.style.top = 0; root.style.right = 0; root.style.bottom = 0;
            // Ngón tay đè trên giao diện: bảng, tấm NPC hoãn dựng lại theo g.Rev tới lúc nhấc tay (Ui.TouchHeld)
            Ui.TrackTouch(root);
            LoadFonts();
            // Tuyết rơi (UI.Snow): dưới cùng của cây, trên cảnh mà dưới chữ trên thế giới, HUD và mọi bảng; phủ cả màn như lớp chữ trên thế giới
            snow = new Snow(0); root.Add(snow);
            overlay = Layer("overlay"); hud = Layer("hud"); npcLayer = Layer("npc"); top = Layer("top");
            BuildHud();
        }

        /// <summary>Áp lại Cỡ giao diện (Quality.UiScale) cho HUD và các bảng ngay khi đổi trong Cài đặt</summary>
        public void ApplyUiScale() { if (doc != null && doc.panelSettings != null) doc.panelSettings.referenceResolution = Quality.UiRef; }

        void LoadFonts()
        {
            // Bộ font chung của cả game ở Ui (Oswald SemiBold cho nội dung, Oswald Bold cho tiêu đề, tên, nút, số), Font Asset chế độ Dynamic
            Ui.UseBody(root);
            root.style.color = C("#efe6d4"); root.style.fontSize = 15;
        }

        VisualElement Layer(string name)
        {
            var e = new VisualElement { name = name, pickingMode = PickingMode.Ignore };
            e.style.position = Position.Absolute; e.style.left = 0; e.style.top = 0; e.style.right = 0; e.style.bottom = 0;
            root.Add(e); return e;
        }

        static Color C(string h, float a = 1) => Iso.Hex(h, a);

        /// <summary>
        /// Chữ HUD to hơn và có viền tối như HUD kiếm hiệp trên điện thoại (chủ dự án so với VL2 ngày 18/12/2026: chữ cũ nhỏ, mảnh,
        /// khó đọc trên nền cỏ). Số cỡ chữ ở chỗ gọi Lbl là cỡ cũ, nhân FONT_K ở đây. Từ 19/12/2026 mọi chữ HUD có thêm bóng chữ nhẹ,
        /// mảnh lệch xuống phải như HUD VL2, nên viền mỏng lại.
        /// </summary>
        const float FONT_K = 1.4f, OUTLINE = 0.1f;
        static readonly TextShadow SHADOW = new TextShadow { offset = new Vector2(1, 1.2f), blurRadius = 1.5f, color = new Color(0, 0, 0, 0.8f) };

        Label Lbl(string t = "", int size = 15, string col = null, bool bold = false)
        {
            var l = new Label(t) { pickingMode = PickingMode.Ignore };
            l.style.fontSize = Mathf.Round(size * FONT_K); if (col != null) l.style.color = C(col);
            l.style.unityTextOutlineWidth = OUTLINE; l.style.unityTextOutlineColor = new Color(0, 0, 0, 0.9f);
            l.style.textShadow = SHADOW;
            l.style.marginLeft = l.style.marginRight = l.style.marginTop = l.style.marginBottom = 0;
            l.style.paddingLeft = l.style.paddingRight = l.style.paddingTop = l.style.paddingBottom = 0;
            if (bold) Ui.UseDisp(l);
            l.style.whiteSpace = WhiteSpace.Normal;
            return l;
        }

        static VisualElement Box(float pad = 10, string bg = "#140f0c", float a = 0.78f)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore };
            e.style.backgroundColor = C(bg, a);
            e.style.paddingLeft = e.style.paddingRight = pad; e.style.paddingTop = e.style.paddingBottom = pad * 0.7f;
            e.style.borderTopLeftRadius = e.style.borderTopRightRadius = e.style.borderBottomLeftRadius = e.style.borderBottomRightRadius = 6;
            Border(e, "#c9a24a", 0.45f);
            return e;
        }

        static void Border(VisualElement e, string col, float a)
        {
            e.style.borderLeftWidth = e.style.borderRightWidth = e.style.borderTopWidth = e.style.borderBottomWidth = 1;
            e.style.borderLeftColor = e.style.borderRightColor = e.style.borderTopColor = e.style.borderBottomColor = C(col, a);
        }

        static void Abs(VisualElement e, float? left = null, float? top = null, float? right = null, float? bottom = null)
        {
            e.style.position = Position.Absolute;
            if (left != null) e.style.left = left.Value; if (top != null) e.style.top = top.Value;
            if (right != null) e.style.right = right.Value; if (bottom != null) e.style.bottom = bottom.Value;
        }

        Button Btn(string text, Action fn, string bg = "#3a2a1a", int size = 14)
        {
            var b = Ui.UseDisp(new Button(fn) { text = text });
            b.style.fontSize = size; b.style.color = C("#f6ead0");
            b.style.backgroundColor = C(bg, 0.92f);
            b.style.paddingLeft = b.style.paddingRight = 10; b.style.paddingTop = b.style.paddingBottom = 5;
            b.style.marginLeft = b.style.marginRight = 3; b.style.marginTop = b.style.marginBottom = 3;
            b.style.borderTopLeftRadius = b.style.borderTopRightRadius = b.style.borderBottomLeftRadius = b.style.borderBottomRightRadius = 5;
            Border(b, "#c9a24a", 0.7f);
            b.style.unityTextAlign = TextAnchor.MiddleCenter; b.style.whiteSpace = WhiteSpace.Normal;
            return UiIcons.Dress(b);
        }

        /// <summary>Thanh có số; Pct thì hiện phần trăm (khung mục tiêu). Chỉ gán lại khi giá trị đổi.</summary>
        sealed class Bar
        {
            public VisualElement El, Fill; public Label Txt; public bool Pct; string last; double lv = double.NaN, lm;
            public void Set(double v, double m)
            {
                if (v == lv && m == lm) return; lv = v; lm = m;
                float k = m > 0 ? Mathf.Clamp01((float)(v / m)) : 0; Fill.style.width = Length.Percent(k * 100);
                var s = Pct ? Fmt.Num(Math.Ceiling(k * 100)) + "%" : $"{Fmt.Num(Math.Max(0, v))} / {Fmt.Num(m)}";
                if (s != last) { Txt.text = s; last = s; }
            }
        }

        Bar MkBar(string col, float w = 260, float h = 16)
        {
            var b = new Bar { El = new VisualElement { pickingMode = PickingMode.Ignore }, Fill = new VisualElement { pickingMode = PickingMode.Ignore } };
            b.El.style.width = w; b.El.style.height = h; b.El.style.backgroundColor = C("#000000", 0.55f); b.El.style.marginTop = 3;
            b.El.style.borderTopLeftRadius = b.El.style.borderTopRightRadius = b.El.style.borderBottomLeftRadius = b.El.style.borderBottomRightRadius = 3;
            b.Fill.style.height = Length.Percent(100); b.Fill.style.backgroundColor = C(col); b.Fill.style.width = 0;
            b.Fill.style.borderTopLeftRadius = b.Fill.style.borderBottomLeftRadius = 3;
            b.Txt = Lbl("", 12, "#ffffff", true); Abs(b.Txt, 0, 0, 0, 0); b.Txt.style.unityTextAlign = TextAnchor.MiddleCenter;
            b.El.Add(b.Fill); b.El.Add(b.Txt); return b;
        }

        // Các phần của HUD
        // (các phần còn lại của bố cục mới ở HudLayout.cs)
        Label meName, coin, botTxt, banner, bannerSub, toast, tgtName;
        Bar tgtBar;
        VisualElement track, logBox, tgtBox, deathBox, bannerBox, branchBox;
        /// <summary>Ô chuột vừa nạp chiêu bằng phím tắt: viền sáng trong chốc lát (HudLayout.UpdateCorners)</summary>
        readonly Dictionary<string, float> flashT = new Dictionary<string, float> { ["L"] = 0, ["R"] = 0 };
        float bannerT, toastT;

        void BuildHud()
        {
            // Bốn góc, nhật ký, cụm chiêu (HudLayout.cs)
            BuildCorners(); BuildCast(); BuildItemBar();

            // Băng chữ giữa màn hình (vào map, lên cấp) và lời nhắc: ở lớp trên cùng, nổi trên tấm hội thoại NPC
            bannerBox = new VisualElement { pickingMode = PickingMode.Ignore }; Abs(bannerBox, 0, 130, 0); bannerBox.style.alignItems = Align.Center;
            banner = Lbl("", 34, "#ffe6a8", true); bannerSub = Lbl("", 15, "#e8dcc8");
            bannerBox.Add(banner); bannerBox.Add(bannerSub); bannerBox.style.display = DisplayStyle.None; top.Add(bannerBox);
            toast = Lbl("", 15, "#fff2d8"); Abs(toast, 0, null, 0, 250); toast.style.unityTextAlign = TextAnchor.MiddleCenter; toast.style.display = DisplayStyle.None;
            top.Add(toast);

            // Bảng trọng thương (giữa màn hình)
            deathBox = Box(18, "#1a0c0a", 0.92f); Center(deathBox, 420); deathBox.style.display = DisplayStyle.None; deathBox.pickingMode = PickingMode.Position; hud.Add(deathBox);
            // Tấm hội thoại NPC trượt từ đáy (NpcSheet.cs), lớp riêng sau HUD
            npcSheet = new NpcSheet(npcLayer);
            npcSheet.Dismissed += () => { npcId = null; npcFace?.Stop(); shopView = null; sktZone = -1; GemReset(); };
            npcSheet.Relaid += () => { npcRev = -1; shopRev = -1; };
            npcSheet.Back += ShopBack;
            foreach (var v in new SheetShop[] { shopNpc, shopDoc, shopMer }) { v.Refresh = RenderShop; v.Say = ShopSay; }
            // Chọn nhánh miễn phí (save cũ của phái đã chia nhánh)
            branchBox = Box(18, "#0c1418", 0.94f); Center(branchBox, 560); branchBox.style.display = DisplayStyle.None; branchBox.pickingMode = PickingMode.Position; hud.Add(branchBox);
            // Joystick ảo cho màn cảm ứng (ẩn khi không phải .touch)
            BuildStick(); root.EnableInClassList("touch", Quality.Touch);
            // Mốc cuối của các phần HUD dựng sẵn: hộp dựng sau (boss, phó bản) chèn trước mốc này để luôn nằm dưới Tiểu Thế Giới và các bảng
            hudMark = new VisualElement { name = "hud-mark", pickingMode = PickingMode.Ignore }; hud.Add(hudMark);
        }

        VisualElement hudMark;
        /// <summary>Thêm một phần HUD dựng sau lúc đầu: luôn nằm dưới các bảng đang mở (to-doi.md mục 1), không đè lên khung bảng</summary>
        void HudAdd(VisualElement e) { int i = hudMark != null ? hud.IndexOf(hudMark) : -1; if (i >= 0) hud.Insert(i, e); else hud.Add(e); }

        static void Center(VisualElement e, float w)
        {
            Abs(e, null, null); e.style.left = Length.Percent(50); e.style.top = Length.Percent(42);
            e.style.width = w; e.style.translate = new Translate(Length.Percent(-50), Length.Percent(-50));
            e.style.maxHeight = Length.Percent(80); e.style.overflow = Overflow.Hidden;
        }

        /// <summary>Con trỏ đang nằm trên phần giao diện bấm được (để không coi là lệnh đi, đánh)</summary>
        public bool OverUi(Vector2 screen)
        {
            if (root?.panel == null) return false;
            var p = RuntimePanelUtils.ScreenToPanel(root.panel, new Vector2(screen.x, Screen.height - screen.y));
            return root.panel.Pick(p) != null;
        }

        /* ---------- Gắn với App ---------- */
        string sect, branch;
        public void Bind(App a)
        {
            app = a; sect = null; branch = null; branchKey = null; LogReset(); lastTrack = null;
            // Khu sơn môn Thế Lực: lớp phủ toàn màn hình nằm dưới các bảng (thêm trước PanelHost)
            SonMon?.Dispose(); SonMon = new TheLucView(a, hud);
            Panels = new PanelHost(a, hud); PanelRegistry.Register(Panels);
            // Ba cửa hàng (Thương nhân, Dược sư, cửa hàng trang bị NPC) mở thành quầy hàng trong tấm hội thoại (npc.md mục 3.7): mọi lời mở
            // bảng cũ (nút, phím tắt, DevShot) đi qua đây
            Panels.Redirect = (id, toggle) =>
            {
                if (ShopOf(id) == null) return false;
                if (toggle && shopView?.Id == id && npcSheet.Shown) DismissNpc(); else OpenShop(id);
                return true;
            };
            // Thanh menu chữ của PanelHost nhường chỗ cho hàng icon tròn ở góc trên phải (phím tắt giữ nguyên)
            Panels.ShowMenu(false); BuildMenu();
        }

        Vector2 rootSize;

        /// <summary>Cỡ "màn hình" giả khi HUD vẽ vào texture (DevShot -lk-hud chụp ở cỡ điện thoại trong Editor nền); 0 là màn hình thật</summary>
        public static Vector2Int FakeScreen;
        /// <summary>Vẽ HUD vào texture rt (nền trong suốt) thay vì màn hình; null là trả về màn hình</summary>
        public void RenderTo(RenderTexture rt)
        {
            var ps = doc.panelSettings; ps.targetTexture = rt; ps.clearColor = rt != null; ps.colorClearValue = new Color(0, 0, 0, 0);
            FakeScreen = rt != null ? new Vector2Int(rt.width, rt.height) : default; rootSize = Vector2.zero; FitRoot();
            if (snow != null) snow.Fake = FakeScreen;
        }

        /// <summary>Đặt lớp gốc bằng đúng màn hình quy ra đơn vị panel. Để tự co giãn thì lớp gốc cao 0,
        /// mọi thứ neo cạnh dưới bị đẩy lên trên mép màn hình và bảng giữa màn hình bị cắt nửa trên.</summary>
        void FitRoot()
        {
            if (root?.panel == null) return;
            bool fake = FakeScreen.x > 0; int sw = fake ? FakeScreen.x : Screen.width, sh = fake ? FakeScreen.y : Screen.height;
            var sa = fake ? new Rect(0, 0, sw, sh) : Screen.safeArea;
            var a = RuntimePanelUtils.ScreenToPanel(root.panel, Vector2.zero);
            var b = RuntimePanelUtils.ScreenToPanel(root.panel, new Vector2(sw, sh));
            var size = new Vector2(Mathf.Abs(b.x - a.x), Mathf.Abs(b.y - a.y));
            if ((size - rootSize).sqrMagnitude < 0.25f && sa == safe) return;
            rootSize = size;
            root.style.right = StyleKeyword.Auto; root.style.bottom = StyleKeyword.Auto;
            root.style.width = size.x; root.style.height = size.y;
            // Lề an toàn (tai thỏ, thanh điều hướng) cho lớp HUD; lớp chữ trên thế giới vẫn phủ cả màn
            safe = sa;
            float kx = size.x / Mathf.Max(1, sw), ky = size.y / Mathf.Max(1, sh);
            hud.style.left = safe.xMin * kx; hud.style.right = (sw - safe.xMax) * kx;
            hud.style.top = (sh - safe.yMax) * ky; hud.style.bottom = safe.yMin * ky;
            top.style.left = hud.style.left; top.style.right = hud.style.right; top.style.top = hud.style.top; top.style.bottom = hud.style.bottom;
            // Tấm NPC phủ cả màn và tự cộng lề an toàn vào lề nội dung (npc.md mục 3.5)
            npcPxK = ky; npcIns = new Vector4(safe.xMin * kx, (sh - safe.yMax) * ky, (sw - safe.xMax) * kx, safe.yMin * ky);
            // Nút chạm tối thiểu 56 điểm ảnh CSS (bản web) hoặc 56 dp (bản cài), quy ra đơn vị panel
            touchSize = Mathf.Max(58, TOUCH_MIN * Quality.Dpr * ky);
            ptK = Mathf.Max(0.05f, Quality.Dpr * ky);
            TouchLayout();
        }

        /* ---------- Màn cảm ứng ---------- */
        /// <summary>Cỡ nút chiêu khi chạm (điểm CSS hoặc dp): 48 như cụm chiêu của game kiếm hiệp trên điện thoại, nút đánh thường to hơn</summary>
        const float TOUCH_MIN = 48;
        Rect safe;
        /// <summary>Hướng joystick ảo, mỗi trục từ −1 tới 1 (x sang phải, y lên trên); (0, 0) khi không chạm</summary>
        public Vector2 Stick { get; private set; }
        VisualElement stickBase, stickKnob;
        int stickPtr = -1;
        /// <summary>Cỡ nút chạm tối thiểu quy ra đơn vị panel (FitRoot tính lại khi đổi cỡ màn hình)</summary>
        float touchSize = 117;
        /// <summary>Đơn vị panel của một điểm ảnh CSS (bản web) hay một dp (bản cài); FitRoot tính lại</summary>
        float ptK = 1.85f;
        /// <summary>Lề an toàn ở đáy màn (điểm CSS): bảng Trò Chuyện trừ phần này khỏi chiều cao bàn phím ảo</summary>
        public float SafeBottomCss => FakeScreen.x > 0 ? 0 : safe.yMin / Mathf.Max(0.1f, Quality.Dpr);
        /// <summary>Đường kính joystick và núm giữa theo cỡ nút chạm: 2,2 và 0,9 nhân 1,1 (to-doi.md mục 3b: 104 thành 114, núm 42 thành 46 điểm)</summary>
        const float STICK_D = 2.42f, STICK_K = 0.99f;

        /// <summary>Bật, tắt chế độ cảm ứng: lớp .touch trên gốc, joystick, nút chiêu và thuốc to hơn</summary>
        public void SetTouch(bool on)
        {
            Quality.Touch = on;
            root.EnableInClassList("touch", on);
            if (!on) StickUp();
            TouchLayout();
        }

        void TouchLayout()
        {
            bool on = Quality.Touch;
            if (stickBase == null) return;
            stickBase.style.display = on ? DisplayStyle.Flex : DisplayStyle.None;
            float d = STICK_D * touchSize, k = STICK_K * touchSize;
            stickBase.style.width = d; stickBase.style.height = d; Round(stickBase, d * 0.5f);
            stickKnob.style.width = k; stickKnob.style.height = k; Round(stickKnob, k * 0.5f);
            StickKnob(Stick);
            // Cỡ, chỗ các phần HUD theo cỡ nút chạm (HudLayout.cs)
            Layout();
        }

        static void Round(VisualElement e, float r) => e.style.borderTopLeftRadius = e.style.borderTopRightRadius = e.style.borderBottomLeftRadius = e.style.borderBottomRightRadius = r;

        void BuildStick()
        {
            stickBase = new VisualElement { name = "joystick", pickingMode = PickingMode.Position };
            Abs(stickBase, 24, null, null, 24);
            stickBase.style.backgroundColor = C("#140f0c", 0.35f); Border(stickBase, "#c9a24a", 0.5f);
            stickKnob = new VisualElement { pickingMode = PickingMode.Ignore };
            stickKnob.style.position = Position.Absolute; stickKnob.style.backgroundColor = C("#c9a24a", 0.55f);
            stickBase.Add(stickKnob); hud.Add(stickBase);
            stickBase.RegisterCallback<PointerDownEvent>(e =>
            {
                if (stickPtr >= 0) return;
                stickPtr = e.pointerId; stickBase.CapturePointer(e.pointerId); StickAt(e.localPosition); e.StopPropagation();
            });
            stickBase.RegisterCallback<PointerMoveEvent>(e => { if (e.pointerId == stickPtr) StickAt(e.localPosition); });
            stickBase.RegisterCallback<PointerUpEvent>(e => { if (e.pointerId == stickPtr) { stickBase.ReleasePointer(e.pointerId); StickUp(); } });
            stickBase.RegisterCallback<PointerCaptureOutEvent>(e => StickUp());
            stickBase.style.display = DisplayStyle.None;
        }

        void StickAt(Vector3 local)
        {
            float r = stickBase.resolvedStyle.width * 0.5f; if (r <= 1) return;
            var v = new Vector2(local.x - r, r - local.y) / r;
            if (v.sqrMagnitude > 1) v.Normalize();
            Stick = v; StickKnob(v);
        }

        void StickUp()
        {
            // Nhả cả pointer đang giữ joystick (mở tấm NPC giữa lúc đang kéo): ngón đó không còn lái nữa
            int p = stickPtr; stickPtr = -1; Stick = Vector2.zero; StickKnob(Vector2.zero);
            if (p >= 0 && stickBase != null && stickBase.HasPointerCapture(p)) stickBase.ReleasePointer(p);
        }

        void StickKnob(Vector2 v)
        {
            if (stickKnob == null) return;
            float d = STICK_D * touchSize, k = STICK_K * touchSize, r = d * 0.5f, m = r - k * 0.5f;
            stickKnob.style.left = r + v.x * m - k * 0.5f; stickKnob.style.top = r - v.y * m - k * 0.5f;
        }

        public void Frame(Game g, float dt, float al)
        {
            FitRoot();
            Panels?.Frame(g, Typing);
            SonMon?.Frame(g, dt);
            if (bannerT > 0 && (bannerT -= dt) <= 0) bannerBox.style.display = DisplayStyle.None;
            if (toastT > 0 && (toastT -= dt) <= 0) toast.style.display = DisplayStyle.None;
            DhNoteFrame(dt);
            Overlay(g, dt, al);
            NpcFrame(g);
            ChatFrame(g); DungeonFrame(g); BattleFrame(g); PartyFrame(g); WorldBossFrame(g); BossSuMonFrame(g); HoangKimFrame(g); PlaceBoxes(); MenuOutside(); PlaceBotTxt(); ChatIcoFrame();
            CastFrame(g, dt, al); ItemBarDrag(g);
            FrameFast(g, dt);
            hudT += dt; if (hudT < 0.1f) return; hudT = 0;
            UpdateHud(g);
            Emo.Sweep(root);
        }

        void UpdateHud(Game g)
        {
            var c = g.C;
            if (sect != c.Sect || branch != c.Branch) BuildSkills(g);
            UpdateCorners(g);
            Tracker(g);
            Death(g);
            BranchPrompt(g);
            // Đang vuốt quầy hàng, thẻ chi tiết hay lời NPC thì chờ nhấc tay mới dựng lại (Ui.TouchHeld)
            bool hold = Ui.TouchHeld;
            if (shopView != null && npcSheet.InShop) { if (shopRev != g.Rev && !hold) RenderShop(); }
            else if (npcId != null) { GemSayTick(); if (npcRev != g.Rev && !hold) RenderNpc(); }
            PotArt(g, "hp", qHp, ref potHpT); PotArt(g, "mp", qMp, ref potMpT); if (Quality.Touch) PotArt(g, "hm", qHm, ref potHmT);
            ItemBarRefresh(g);
        }

        /* ---------- Tranh dược phẩm trên nút thuốc nhanh ---------- */
        int potHpT = -1, potMpT = -1, potHmT = -1;

        /// <summary>
        /// Nút thuốc nhanh hiện tranh bình sẽ uống khi bấm (Game.PotNext: dòng đúng nhu cầu rồi dòng cả hai), không có thì bình cấp cao nhất
        /// đang mang của dòng đó hay dòng cả hai; viền màu cấp (duoc-pham-cua-hang.md mục 3). Hết thuốc thì giữ tranh cấp 1 (nút đã mờ đi).
        /// Chỉ đổi khi bình đổi.
        /// </summary>
        static void PotArt(Game g, string k, VisualElement slot, ref int last)
        {
            if (slot == null) return;
            var c = g.C; var (pk, t) = g.PotNext(k);
            if (pk == null && !TopPot(c, k, out pk, out t) && !TopPot(c, "hm", out pk, out t)) { pk = k; t = 0; }
            int key = Economy.PotKindIx(pk) * 10 + t;
            if (key == last) return;
            last = key;
            var tex = ItemArt.Pot(pk, t, true); var icon = slot.Q<HudIcon>();
            if (icon != null && tex != null) icon.Picture = tex;
            slot.style.borderLeftWidth = slot.style.borderRightWidth = slot.style.borderTopWidth = slot.style.borderBottomWidth = 1.5f;
            slot.style.borderLeftColor = slot.style.borderRightColor = slot.style.borderTopColor = slot.style.borderBottomColor = Theme.QCol(Economy.PotQ(pk, t), 0.85f);
        }

        /// <summary>Bình cấp cao nhất đang mang của dòng k; không có bình nào thì false</summary>
        static bool TopPot(Sim.Char c, string k, out string pk, out int t)
        {
            pk = null; t = -1; var row = c.Pots[k]; if (row == null) return false;
            for (int i = 0; i < row.Count; i++) if (row[i] > 0) { pk = k; t = i; }
            return t >= 0;
        }

        /* ---------- Bảng chọn chiêu cho ô chuột ---------- */
        VisualElement picker;
        /// <summary>Ô chuột đang mở bảng chọn ('L' | 'R'); null khi đóng</summary>
        public string PickSlot { get; private set; }
        /// <summary>Chiêu đang trỏ trong bảng chọn (để gán phím); null khi không trỏ chiêu nào</summary>
        public string PickHover { get; private set; }
        public bool PickerOpen => PickSlot != null;

        public void SlotFlash(string m) { flashT[m] = 0.4f; }

        void TogglePicker(string m) { if (PickSlot == m) ClosePicker(); else { PickSlot = m; RefreshPicker(); } }
        public void ClosePicker() { PickSlot = null; PickHover = null; if (picker != null) picker.style.display = DisplayStyle.None; }

        /// <summary>Dựng lại bảng chọn: chiêu chủ động đã học của bộ chiêu đang dùng, kèm phím đã gán</summary>
        public void RefreshPicker()
        {
            if (PickSlot == null) return; var g = app.G;
            if (picker == null)
            {
                picker = Box(10, "#0c1418", 0.95f); Abs(picker, null, null, null, 150); picker.style.left = Length.Percent(50); picker.style.translate = new Translate(Length.Percent(-50), 0);
                picker.style.width = 380; picker.style.maxHeight = Length.Percent(60); picker.pickingMode = PickingMode.Position;
                picker.RegisterCallback<PointerLeaveEvent>(_ => PickHover = null); HudAdd(picker);
            }
            picker.Clear(); picker.style.display = DisplayStyle.Flex;
            picker.Add(Lbl($"Chiêu cho {(PickSlot == "L" ? "chuột trái" : "chuột phải")}", 15, "#bfe8ff", true));
            picker.Add(Lbl(Quality.Touch ? "Chạm một chiêu để đặt vào ô." : "Bấm một chiêu để đặt vào ô. Di chuột lên một chiêu rồi bấm Q, W, E, R, A, S, D, F, Z, X, C để gán phím: phím đó nạp chiêu vào ô này (chiêu quanh thân thì vào ô chuột phải), bấm chuột mới phát động. Delete để xóa phím.", 12, "#bfb4a0"));
            // Lưới icon chiêu (như bảng chiêu VLTK2): ô đang đặt viền vàng, phím đã gán ở góc, tên chiêu hiện ở dòng dưới khi di chuột
            var list = El(); list.style.marginTop = 8; list.style.flexDirection = FlexDirection.Row; list.style.flexWrap = Wrap.Wrap; picker.Add(list);
            string cur = g.SlotSkill(PickSlot); int n = 0;
            SkillDef curDef = cur != null ? Skills.SKILL[cur] : null;
            var nameLbl = Lbl(curDef?.Name ?? "", 14, "#f6ead0", true); nameLbl.style.marginTop = 4; nameLbl.style.minHeight = 20;
            string Title(SkillDef d) => d == null ? "" : d.Name + (Skills.SelfCast(d) ? "  ·  dùng ngay" : "");
            nameLbl.text = Title(curDef);
            float cell = Quality.Touch ? 76 : 64;
            // Chiêu sư phụ dạy rồi chiêu mật tịch của cuốn đang mang (Game.BookSkills)
            var have = g.MySkills; have.AddRange(g.BookSkills); have.AddRange(g.KmSkills);
            foreach (var s in have)
            {
                if (!g.Slottable(s.Id)) continue; var id = s.Id; var def = s; n++;
                var k = g.KeyFor(id); var hk = k != null ? g.HotKeyOf(k) : null;
                var c = El(); c.pickingMode = PickingMode.Position; Size(c, cell, cell); Round(c, 10); c.style.marginRight = 8; c.style.marginBottom = 8;
                c.style.backgroundColor = C("#1a0e06"); Border(c, id == cur ? "#ffd75a" : "#6a5a3a", id == cur ? 1 : 0.8f);
                c.style.borderTopWidth = c.style.borderBottomWidth = c.style.borderLeftWidth = c.style.borderRightWidth = id == cur ? 3 : 1;
                var tex = IconArt.Skill(id);
                if (tex != null) { var im = El(); Abs(im, 2, 2, 2, 2); Round(im, 8); im.style.backgroundImage = new StyleBackground(tex); im.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit; c.Add(im); }
                else { var gl = Lbl(Initials(s.Name), Mathf.RoundToInt(cell * 0.32f), "#f6ead0", true); Abs(gl, 0, 0, 0, 0); gl.style.unityTextAlign = TextAnchor.MiddleCenter; c.Add(gl); }
                if (k != null)
                {
                    var kl = Lbl($"{k}{(hk != null && !Skills.SelfCast(s) ? (hk.M == "L" ? "←" : "→") : "")}", 12, "#ffd75a", true); Abs(kl, 2, 2);
                    kl.style.backgroundColor = C("#0c1418", 0.9f); kl.style.paddingLeft = kl.style.paddingRight = 4; Round(kl, 4); c.Add(kl);
                }
                c.RegisterCallback<PointerEnterEvent>(_ => { PickHover = id; nameLbl.text = Title(def); });
                c.RegisterCallback<PointerLeaveEvent>(_ => { if (PickHover == id) { PickHover = null; nameLbl.text = Title(curDef); } });
                c.RegisterCallback<PointerDownEvent>(e => { e.StopPropagation(); g.SetSlot(PickSlot, id); SlotFlash(PickSlot); ClosePicker(); });
                list.Add(c);
            }
            if (n > 0) picker.Add(nameLbl);
            if (n == 0) picker.Add(Lbl("Chưa học chiêu chủ động nào. Mở bảng Võ công (K) để học.", 13, "#ff9a7a"));
        }

        /* ---------- Bảng theo dõi nhiệm vụ (port tracker của hud.ts) ---------- */
        /// <summary>Số việc tối đa trên bảng theo dõi (không tính dòng chính tuyến chưa nhận); nhiều hơn thì gom vào một dòng mở sổ nhiệm vụ</summary>
        const int TRACK_MAX = 5;
        /// <summary>" ở Biện Kinh" khi NPC đứng ở thành khác thành đang đứng; cùng thành thì rỗng</summary>
        static string TownOf(Game g, string npc) { var n = World.Npc(npc); return n == null || n.Map == g.Map.Def.Id ? "" : " ở " + (World.MAP[n.Map]?.Name ?? n.Map); }
        readonly Dictionary<string, string> npcMarks = new Dictionary<string, string>(); double npcMarkRev = -1; string npcMarkMap;
        string lastTrack;
        readonly List<(string a, string t, bool ok, Action fn)> rows = new List<(string, string, bool, Action)>();

        void Tracker(Game g)
        {
            var c = g.C; rows.Clear();
            // Phó bản đang vượt (Tàng Kiếm): dòng đầu bảng, đếm Gia đinh, máu boss, giờ còn lại
            var dun = g.Dungeon;
            // Kiếm Đãng Yến Vân: dòng riêng (HudYenVan.cs), không dùng chữ của Tàng Kiếm
            if (dun != null && dun.Id == YenVan.ID) { rows.Add((YvTrackTitle(g, dun), YvTrackText(g, dun), dun.Done, null)); dun = null; }
            if (dun != null && dun.Id == VanKiemTrung.ID) { rows.Add((VktTrackTitle(dun), VktTrackText(g, dun), dun.Done, null)); dun = null; }
            if (dun != null && dun.Id == ThaiNhatThap.ID) { rows.Add((TntTrackTitle(dun), TntTrackText(g, dun), dun.Done, null)); dun = null; }
            if (dun != null && dun.Id == LuongSon.ID) { rows.Add((LsTrackTitle(dun), LsTrackText(g, dun), dun.Done, null)); dun = null; }
            if (dun != null && dun.Id == DiaHuyenCung.ID) { rows.Add((DhcTrackTitle(dun), DhcTrackText(g, dun), dun.Done, null)); dun = null; }
            // Mật thất sư môn, Sát Thủ Đường, truy nã sát thủ (HudMatThat.cs)
            if (dun != null && dun.Id == MatThat.ID) { rows.Add((MtTrackTitle(dun), MtTrackText(g, dun), false, null)); dun = null; }
            if (dun != null && dun.Id == SatThu.STD_ID) { rows.Add((SatThu.STD_NAME, StdTrackText(g, dun), false, null)); dun = null; }
            { var kr = StTrackRow(g); if (kr != null) rows.Add((kr.Value.T, kr.Value.D, kr.Value.Ok, kr.Value.Go)); }
            if (dun != null && dun.Id == ThongThien.ID) { rows.Add((TtdTrackTitle(dun), TtdTrackText(g, dun), dun.Done, null)); dun = null; }
            if (dun != null && dun.Id == ThaiHu.ID) { rows.Add((ThuTrackTitle(dun), ThuTrackText(g, dun), dun.Thu?.Done == true, null)); dun = null; }
            // Chuỗi Hỏa Phụng (HudHoaPhung.cs): bước đang làm
            { var ht = HpTrackTitle(g); if (ht != null) rows.Add((ht, HpTrackText(g), g.HpMet(), null)); }
            // Chuỗi Thế Lực Ba Phe 313–317 (HudBaPhe.cs): bước đang làm
            { var bt = BpTrackTitle(g); if (bt != null) rows.Add((bt, BpTrackText(g), g.BpMet(), null)); }
            // Trí Đoạt Kinh Thư (HudBaPheHd.cs): việc đang làm
            { var kt = KtTrackTitle(g); if (kt != null) { var go = KtTrackNpc(g); rows.Add((kt, KtTrackText(g), g.KtBooks >= BaPheHd.KT_BOOKS, go == null ? (Action)null : () => app.GoNpcAt(go))); } }
            // Quân Đoàn 21:15 (HudBaPheHd.cs): khi đang đứng và người chơi đã vào thế lực
            { var qt = QdTrackTitle(g); if (qt != null) rows.Add((qt, QdTrackText(g), false, () => app.GoQuanDoan())); }
            if (dun != null)
            {
                var left = $"{(int)dun.Left / 60}:{(int)dun.Left % 60:00}"; string dt;
                if (dun.Done) dt = g.CanNextStage ? $"Đã qua ải: sang ải {dun.Stage + 1} hoặc về thành ({Fmt.Num(Math.Ceiling(dun.Left))} giây)" : $"Đã qua ải, về thành sau {Fmt.Num(Math.Ceiling(dun.Left))} giây";
                else if (dun.BossUp) { var bm = g.Mobs.Find(m => m.Id == dun.BossId); dt = bm == null ? "Hạ trùm của ải" : $"Hạ {bm.Def.Name}: còn {Fmt.Num(Math.Ceiling(bm.Hp / bm.St.HpMax * 100))}% máu · {left}"; }
                else if (dun.Stage == 2) dt = dun.Ask != null ? "Trả lời Tổng quản nội viện" : $"Hạ Giáo đầu tìm Du Long kiếm: đã hạ {Fmt.Num(dun.GiaoDau)} · còn {left}";
                else if (dun.Stage == 3) dt = $"Hạ Lão bộc: {Fmt.Num(dun.LaoBoc)}/{Fmt.Num(TangKiem.LAOBOC_N)} (cứ {TangKiem.LAOBOC_PER} Gia đinh gọi một)" + (dun.Flower > 0 ? $" · giẫm hoa {Fmt.Num(dun.Flower)}/{TangKiem.FLOWER_RAGE}" : "") + $" · còn {left}";
                else if (dun.Stage == 4 && dun.ColorT != null)
                {
                    var sb4 = new StringBuilder("Phá lư hương:");
                    for (int ci = 0; ci < 3; ci++) sb4.Append($" {TangKiem.CENSER[ci]} {g.CenserLeft(ci)}/3" + (dun.ColorT[ci] > 0 ? $" ({(int)dun.ColorT[ci]}s)" : "") + (ci < 2 ? " ·" : ""));
                    dt = sb4 + $" · còn {left}";
                }
                else if (dun.Stage == 5 && dun.SwordIds != null)
                    dt = (dun.PullOrder.Count < 5 && dun.Guards == 0 ? $"Rút kiếm: {dun.PullOrder.Count}/5" : dun.Guards > 0 ? $"Hạ Bảo vệ ngũ hành: còn {dun.Guards}" + (dun.PullOrder.Count < 5 ? $" · đã rút {dun.PullOrder.Count}/5" : "")
                        : $"Cắm kiếm: {dun.Placed}/5 · thanh kế tiếp {TangKiem.ELEM_NAME[g.TkNextSword() < 0 ? 0 : g.TkNextSword()]} kiếm") + $" · còn {left}";
                else dt = $"Hạ Gia đinh: {Fmt.Num(Math.Min(dun.GiaDinh, TangKiem.ST1_KILLS))}/{Fmt.Num(TangKiem.ST1_KILLS)} · còn {left}";
                rows.Add(($"{TangKiem.TierName(dun.Lvl)} · {TangKiem.STAGE_NAME[dun.Stage]}", dt, dun.Done, null));
            }
            // Đưa thư hằng ngày: lá thư đang cầm, bấm là tới người nhận
            var dtTo = g.DuaThuTo();
            if (dtTo != null) rows.Add(($"Đưa thư · {Fmt.Num(g.DuaThuDone())}/{Fmt.Num(DuaThu.PER_DAY)} hôm nay", $"Gặp {Quests.NpcName(dtTo)}{TownOf(g, dtTo)}", false, () => app.GoNpcAt(dtTo)));
            var nx = g.NextMain(); var ids = g.ActiveQuests();
            if (nx == null && World.QuestsOff)
            {
                // Thế giới JX2 không có chính tuyến cũ: việc nhận được hợp cấp (chuỗi Tân thủ của Dã Tẩu…) hiện thành dòng bấm được, bấm là tới
                // người giao; không còn việc gì thì một dòng chỉ chỗ nhận truy nã, việc sư môn
                int offer = 0;
                foreach (var q in g.Available())
                {
                    if (offer >= 2 || c.Lvl - q.Lvl > 10) continue; offer++; var id = q.Id;
                    rows.Add(("Việc mới · " + q.Name, $"Gặp {Quests.NpcName(q.Giver)}{TownOf(g, q.Giver)} để nhận", false, () => app.GoQuest(id)));
                }
                // Việc kế của chuỗi còn chờ cấp: ghi cấp cần, để người chơi biết phải luyện thêm chứ không phải hết việc
                if (offer == 0 && ids.Count == 0)
                    foreach (var q in Quests.QUESTS)
                        if (c.Lvl < q.Lvl && !g.IsDone(q.Id) && g.AfterWait(q) == null && q.Line != "main" && World.QuestOpen(q))
                        { offer++; var id = q.Id; rows.Add(("Việc mới · " + q.Name, $"Cần cấp {Fmt.Num(q.Lvl)}: bấm Space cho auto luyện ở bãi quái gần thành", false, () => app.GoQuest(id))); break; }
                if (offer == 0 && ids.Count == 0) rows.Add(("Giang hồ", "Truy nã quái nhận ở Bộ đầu, việc sư môn ở Sứ giả môn phái", true, null));
            }
            else if (nx == null) rows.Add(("Sen tàn", "Đã xong cốt truyện chính", true, null));
            else if (!c.Quests.Has(nx.Id)) { var id = nx.Id; rows.Add((nx.Name, c.Lvl >= nx.Lvl ? $"Gặp {Quests.NpcName(nx.Giver)}{TownOf(g, nx.Giver)} để nhận" : $"Cần cấp {Fmt.Num(nx.Lvl)}", false, () => app.GoQuest(id))); }
            // Đang làm: chính tuyến trước, rồi cốt truyện, thế giới (Game.ActiveQuests). Bảng theo dõi chỉ hiện TRACK_MAX việc đầu.
            int more = 0;
            foreach (var id in ids)
            {
                if (rows.Count >= TRACK_MAX) { more++; continue; }
                var q = Quests.QUEST[id]; var s = g.Qstep(id); double n = c.Quests[id].N; bool ok = g.QuestReady(id);
                var txt = ok || s == null ? $"Về gặp {Quests.NpcName(Quests.ToOf(q))}{TownOf(g, Quests.ToOf(q))}" : s.Need > 1 ? $"{Quests.StepLabel(s)}: {Fmt.Num(n)}/{Fmt.Num(s.Need)}" : Quests.StepLabel(s);
                string tag = q.Line == "arc" ? "Cốt truyện · " : q.Line == "world" ? "Thế giới · " : "";
                rows.Add((tag + q.Name, txt, ok, () => app.GoQuest(id)));
            }
            if (more > 0) rows.Add(($"Còn {more} việc khác", "Mở sổ nhiệm vụ để xem", false, () => Panels?.Open("quests")));
            // Việc sư môn đang làm (nhiem-vu-v2.md mục 6): một dòng riêng dưới các nhiệm vụ, bấm là tới nơi
            var smt = g.SectTaskNow;
            if (smt != null)
            {
                bool ok = g.SectTaskReady; var w = g.SectTaskWhere();
                rows.Add(("Sư môn · " + g.SectTaskLabel(), ok ? $"Về gặp {Quests.NpcName(w?.Npc)}{TownOf(g, w?.Npc)} để trả" : smt.Need > 1 ? $"Tiến độ: {Fmt.Num(smt.N)}/{Fmt.Num(smt.Need)}" : "Đưa tận tay rồi về báo sứ giả", ok, () => app.GoSectTask()));
            }
            // Việc cá nhân Võ Lâm Sứ Giả đang làm (HudSuGia.cs): số con đã hạ, bấm là tới bãi hay về Sứ Giả nộp
            { var sr = SgTrackRow(g); if (sr != null) rows.Add((sr.Value.T, sr.Value.D, sr.Value.Ok, () => SgGo(g))); }
            var key = new StringBuilder();
            foreach (var r in rows) key.Append(r.a).Append('|').Append(r.t).Append('|').Append(r.ok).Append(';');
            var k = key.ToString(); if (k == lastTrack) return; lastTrack = k;
            QuestLineSet(rows.Count > 0 ? rows[0].a : "", rows.Count > 0 ? rows[0].t : "", rows.Count > 0 && rows[0].ok);
            track.Clear();
            foreach (var r in rows)
            {
                var fn = r.fn;
                var b = Btn("", () => fn?.Invoke(), "#000000", 13);
                // Hàng theo dõi của HUD mới (hud.md mục 3): không nền, không viền; tiêu đề vàng, dòng bước trắng ngà
                b.style.backgroundColor = Color.clear; Border(b, "#000000", 0); b.style.paddingLeft = 0; b.style.marginTop = 1; b.style.marginBottom = 2;
                b.style.flexDirection = FlexDirection.Column; b.style.alignItems = Align.FlexStart; b.style.marginLeft = b.style.marginRight = 0;
                var a = Lbl(r.a, 15, r.ok ? "#9ff0a8" : "#ffd75a", true); var t = Ui.UseBold(Lbl(r.t, 13, r.ok ? "#7ff0c8" : "#fff3d6"));
                a.style.whiteSpace = t.style.whiteSpace = WhiteSpace.Normal;
                b.Add(a); b.Add(t); track.Add(b);
            }
        }

        /* ---------- Trọng thương ---------- */
        bool deathShown;
        void Death(Game g)
        {
            // Trên đảo Tiểu Thế Giới hộp trọng thương do đảo tự hiện (Về ngay, Kệ nó); ở chiến trường tự dậy ở hậu doanh, không có nút
            bool dead = g.Dead && !Island && g.Bf == null; g0Dead = dead;
            if (dead == deathShown) return; deathShown = dead;
            deathBox.style.display = dead ? DisplayStyle.Flex : DisplayStyle.None;
            if (!dead) return;
            deathBox.Clear(); double cost = g.ReviveCost();
            deathBox.Add(Lbl("Trọng thương", 24, "#ff9a7a", true));
            deathBox.Add(Lbl(g.Dungeon != null ? $"Bại dưới tay {g.DeadBy}. Trong phó bản không mất kinh nghiệm, hồi sinh tại chỗ miễn phí." : $"Bại dưới tay {g.DeadBy}. Mất 3% kinh nghiệm đang có.", 14));
            var row = new VisualElement(); row.style.flexDirection = FlexDirection.Row; row.style.marginTop = 10; row.style.flexWrap = Wrap.Wrap;
            row.Add(Btn($"Về {World.MAP[World.HubOf(g.Map.Def.Id)]?.Name ?? "thành"}", () => g.Revive(false), "#3a2a1a"));
            var here = Btn($"Hồi sinh tại chỗ, {Fmt.Money(cost)}", () => g.Revive(true), "#3a1a1a"); here.SetEnabled(g.C.Money >= cost); row.Add(here);
            deathBox.Add(row);
            if (app.B.On) deathBox.Add(Lbl("Auto sẽ tự hồi sinh sau giây lát.", 13, "#bfb4a0"));
        }

        /* ---------- Chọn nhánh ---------- */
        string branchKey;
        /// <summary>Phái đã chia nhánh mà nhân vật chưa có nhánh (save cũ): bảng giữa màn hình chọn nhánh miễn phí</summary>
        void BranchPrompt(Game g)
        {
            var c = g.C; bool need = Skills.NeedBranch(c.Sect, c.Branch) && !g.Dead;
            string key = need ? c.Sect : "";
            if (key == branchKey) return; branchKey = key;
            branchBox.style.display = need ? DisplayStyle.Flex : DisplayStyle.None;
            if (!need) return;
            branchBox.Clear(); var sn = Skills.SECTS[c.Sect].Name;
            branchBox.Add(Lbl($"Chọn nhánh {sn}", 24, "#bfe8ff", true));
            branchBox.Add(Lbl($"{sn} đã chia nhánh, bộ võ công cũ không còn. Chọn một nhánh để học lại từ đầu, lần này miễn phí.", 14));
            foreach (var b in Skills.BranchesOf(c.Sect))
            {
                var bid = b.Id; var card = UiB.Card(); card.style.marginTop = 8;
                card.Add(Lbl($"{b.Name}  ·  {b.Weapon}  ·  {b.Role}", 16, "#ffe6a8", true));
                card.Add(Lbl(b.Desc, 13, "#e6dccb"));
                var r = new VisualElement(); r.style.flexDirection = FlexDirection.Row; r.style.marginTop = 6;
                r.Add(Btn($"Theo {b.Name}", () => { if (g.ChooseBranch(bid)) branchKey = null; }, "#1f3a4a")); card.Add(r);
                branchBox.Add(card);
            }
        }

        /* ---------- Hội thoại NPC: tấm trượt từ đáy (NpcSheet.cs, docs/thiet-ke/giao-dien/npc.md mục 3) ---------- */
        static string LineTag(QuestDef q) => q.Line == "arc" ? "[Cốt truyện] " : q.Line == "world" ? "[Thế giới] " : "";
        string npcId, npcSay; double npcRev = -1;
        /// <summary>npcSay là lý do không làm được (dòng đỏ), không phải lời NPC kể</summary>
        bool npcBad;
        NpcSheet npcSheet;
        /// <summary>Chân dung chụp từ model NPC (PortraitCam.cs); dựng lần đầu mở tấm</summary>
        NpcPortrait npcFace;
        /// <summary>Đơn vị panel trên một điểm ảnh màn hình, lề an toàn (trái, trên, phải, dưới) theo đơn vị panel; FitRoot đặt</summary>
        float npcPxK = 1; Vector4 npcIns;
        bool npcNear, npcWasNear, panelWas; float npcFarT;
        NpcPortrait.State faceShown = NpcPortrait.State.None; string faceIcon;
        /// <summary>Lời chào của chủ tiệm tạp hóa (lời rao lúc mở của NpcTalk.TAP_HOA, mẫu taphoa0): chọn một lần mỗi lần mở tấm, không lặp câu vừa hiện</summary>
        string npcRao; int raoLast = -1;
        /// <summary>Ngẫu nhiên của giao diện (không đụng bộ ngẫu nhiên của sim)</summary>
        static readonly System.Random uiRng = new System.Random();

        /// <summary>Bảng NPC đang mở (nhân vật chính 3D chuyển sang động tác nói chuyện)</summary>
        public bool NpcOpen => npcId != null;
        /// <summary>Id NPC đang mở bảng (null là không có), để NPC 3D đổi sang động tác nói chuyện</summary>
        public string NpcId => npcId;
        public void OpenNpc(string id)
        {
            // Xa phu không có việc nhiệm vụ gì thì mở thẳng bảng Thần hành (bản đồ)
            var g = app.G; var n = World.Npc(id);
            // Bàn đổi thưởng chiến trường tạm (không có NPC trên bản đồ): mở thẳng bảng đổi
            if (id == ChienTruong.AWARD_NPC || id == TrangBiBo.CL_SHOP || TrangBiBoDd.ItemShop(id)) { CloseNpc(); NpcShopPanel.NpcId = id; NpcShopPanel.Nm = false; Panels?.Open("shop-npc"); return; }
            if (n != null && n.Role == "xaphu" && g.NearNpc(id) && !g.TalkWaiting(id) && g.ChoicesAt(id).Count == 0 && g.Offers(id).Count == 0 && g.Given(id).Count == 0) { CloseNpc(); Panels?.Open("map"); return; }
            // Đang mở đúng NPC này (tới gần sau khi bấm Đi tới): không chạy lại hiệu ứng, giữ chiều cao tấm; đang ở quầy hàng của NPC đó
            // thì ở lại quầy, chỉ dựng lại
            bool keep = npcId == id && npcSheet.Shown;
            if (keep && shopView != null && npcSheet.InShop) { shopRev = -1; return; }
            shopView = null; npcSheet.ShowShop(false, false);
            // Bảng lớn nằm trên tấm (npc.md mục 3.3): nói chuyện với NPC thì đóng bảng đang mở
            if (Panels != null && Panels.IsOpen) Panels.Close();
            panelWas = false;
            npcId = id; npcSay = null; npcBad = false; npcRev = -1; sectDrop = false; sectPage = 0; if (!keep) { sktZone = -1; GemReset(); }
            StickUp();
            npcSheet.Fit(rootSize, npcPxK, npcIns);
            npcSheet.Open(n?.Name ?? id, n?.Hint, keep);
            npcNear = g.NearNpc(id);
            if (!keep)
            {
                npcWasNear = npcNear; npcFarT = 0; faceShown = NpcPortrait.State.None; faceIcon = null;
                npcRao = n?.Role == "merchant" ? NpcTalk.TAP_HOA.Open[raoLast = NpcTalk.Pick(NpcTalk.TAP_HOA.Open.Length, raoLast, uiRng.NextDouble())] : null;
                if (npcFace == null) npcFace = NpcPortrait.Create(transform);
                npcFace.Begin(n);
            }
            RenderNpc();
        }
        /// <summary>Đóng ngay, không hiệu ứng (mở bảng lớn từ tấm, đổi map, trọng thương)</summary>
        public void CloseNpc() { npcId = null; shopView = null; npcSheet?.Hide(); npcSheet?.ShowShop(false, false); npcFace?.Stop(); }
        /// <summary>Người chơi đóng (Esc): tấm trượt xuống, màn tối tan; đang ở quầy hàng có hội thoại thì Esc quay lại hội thoại trước</summary>
        public void DismissNpc()
        {
            if (npcId == null && shopView == null) return;
            if (shopView != null && npcSheet.CanBack) { ShopBack(); return; }
            npcSheet.Dismiss();
        }

        /* ---------- Quầy hàng trong tấm (NpcSheet.Shop.cs, npc.md mục 3.7) ---------- */
        readonly NpcShopPanel shopNpc = new NpcShopPanel();
        readonly DoctorPanel shopDoc = new DoctorPanel();
        readonly MerchantPanel shopMer = new MerchantPanel();
        /// <summary>Quầy đang mở trong tấm (null là đang ở hội thoại hay tấm đóng); g.Rev lúc dựng quầy lần trước</summary>
        SheetShop shopView; double shopRev = -1;
        /// <summary>Lời rao lúc mở quầy, câu theo tình huống đang thay lời rao và lúc hết (giờ thật), câu mở vừa hiện (không lặp)</summary>
        string raoBase, raoSay; float raoUntil; int raoShop = -1;

        SheetShop ShopOf(string id) => id == shopNpc.Id ? shopNpc : id == shopDoc.Id ? (SheetShop)shopDoc : id == shopMer.Id ? shopMer : null;

        /// <summary>
        /// Mở quầy hàng id trong tấm. NPC đứng bán: cửa hàng trang bị theo NpcShopPanel.NpcId; Dược sư, Thương nhân là NPC đang nói chuyện nếu
        /// đúng vai, không thì NPC vai đó trong map. Đang ở tấm hội thoại của NPC thì tấm cao lên thành quầy tại chỗ; không có NPC thì ẩn nút
        /// quay lại
        /// </summary>
        public void OpenShop(string id)
        {
            var g = app.G; var v = ShopOf(id); if (v == null || g == null) return;
            string nid = v.Role == null ? NpcShopPanel.NpcId : npcId != null && World.Npc(npcId)?.Role == v.Role ? npcId : World.NpcOfRole(g.Map.Def.Id, v.Role)?.Id;
            var n = nid != null ? World.Npc(nid) : null; if (n != null && n.Map != g.Map.Def.Id) n = null;
            if (Panels != null && Panels.IsOpen) Panels.Close();
            panelWas = false;
            bool inPlace = npcSheet.Shown && npcId != null && n != null && npcId == n.Id;
            shopView = v; v.Open(g); shopRev = -1;
            var talk = v.Talk(g); raoSay = null;
            raoBase = talk != null ? talk.Open[raoShop = NpcTalk.Pick(talk.Open.Length, raoShop, uiRng.NextDouble())] : null;
            StickUp();
            npcSheet.Fit(rootSize, npcPxK, npcIns);
            if (!inPlace)
            {
                npcId = n?.Id; npcSay = null; npcBad = false; npcRev = -1;
                npcSheet.Open(v.Title(g, n), v.Hint(g) ?? n?.Hint, false);
                npcNear = n != null && g.NearNpc(n.Id); npcWasNear = npcNear; npcFarT = 0; faceShown = NpcPortrait.State.None; faceIcon = null;
                if (npcFace == null) npcFace = NpcPortrait.Create(transform);
                npcFace.Begin(n);
            }
            npcSheet.ShowShop(true, n != null);
            // Tấm mở rồi mới vẽ chữ (Open đặt tên, vai trò kiểu hội thoại)
            RenderShop();
        }

        /// <summary>Dựng lại quầy: phần đầu (tên, vai trò, lời rao, túi tiền), quầy, thẻ chi tiết</summary>
        void RenderShop()
        {
            var g = app.G; var v = shopView; if (v == null || g == null) return;
            shopRev = g.Rev;
            var n = npcId != null ? World.Npc(npcId) : null;
            npcSheet.ShopHead(v.Title(g, n), v.Hint(g) ?? n?.Hint, raoSay ?? raoBase, Fmt.Money(g.C.Money));
            npcSheet.ShopIcon = v.Icon;
            npcSheet.ShopBegin();
            v.Render(g, npcSheet);
            // Thẻ giữ chỗ cuộn khi vẫn bày món cũ, đổi món (hay đổi quầy) thì về đầu
            npcSheet.ShopCard(v.Id + "|" + v.CardKey);
        }

        /// <summary>Câu theo tình huống (mua xong, thiếu tiền…) thay lời rao trong NpcTalk.SAY_S giây rồi trở lại</summary>
        void ShopSay(string t)
        {
            if (string.IsNullOrEmpty(t)) return;
            raoSay = t; raoUntil = Time.unscaledTime + (float)NpcTalk.SAY_S; npcSheet.SetRao(t);
        }

        /// <summary>Quay lại hội thoại của NPC đứng bán (nút quay lại, Esc); không có NPC thì đóng tấm</summary>
        void ShopBack()
        {
            if (npcId == null) { npcSheet.Dismiss(); return; }
            var n = World.Npc(npcId);
            shopView = null; npcSheet.ShowShop(false, false);
            npcSheet.Open(n?.Name ?? npcId, n?.Hint, true);
            npcRev = -1; RenderNpc();
        }

        /// <summary>
        /// Mỗi khung: hiệu ứng của tấm, chân dung, tự đóng (mở bảng lớn, trọng thương, đã đứng gần rồi đi xa quá NpcSheet.FAR_S giây).
        /// Tới gần NPC sau khi mở từ xa thì dựng lại nội dung.
        /// </summary>
        void NpcFrame(Game g)
        {
            bool pOpen = Panels != null && Panels.IsOpen;
            if (npcSheet.Visible)
            {
                if ((pOpen && !panelWas) || (npcId != null && g.Dead)) CloseNpc();
                else
                {
                    npcSheet.Fit(rootSize, npcPxK, npcIns);
                    npcSheet.Frame();
                    if (raoSay != null && Time.unscaledTime > raoUntil) { raoSay = null; npcSheet.SetRao(raoBase); }
                    if (npcId == null && shopView != null) FaceShow();
                    if (npcId != null)
                    {
                        npcFace?.Tick(); FaceShow();
                        bool near = g.NearNpc(npcId);
                        if (near && !npcNear) npcRev = -1;
                        npcNear = near;
                        if (near) { npcWasNear = true; npcFarT = 0; }
                        else if (npcWasNear && (npcFarT += Time.unscaledDeltaTime) > NpcSheet.FAR_S) DismissNpc();
                    }
                }
            }
            panelWas = pOpen;
        }

        /// <summary>Ảnh chụp xong thì hiện ảnh, chưa có (đang tải, máy không có model) thì ấn của nút đầu tiên</summary>
        void FaceShow()
        {
            var st = npcFace != null ? npcFace.Now : NpcPortrait.State.Missing;
            bool ready = st == NpcPortrait.State.Ready;
            string ic = ready ? null : (shopView != null ? npcSheet.ShopIcon : npcSheet.FirstIcon) ?? UiIcons.FALLBACK;
            if (st == faceShown && ic == faceIcon) return;
            faceShown = st; faceIcon = ic;
            npcSheet.ShowFace(ready ? npcFace.Rt : null, ic);
        }

        /// <summary>
        /// Dựng nội dung tấm theo bốn hàm bày của NpcSheet (npc.md mục 3.2): hàng việc (Task: lời kèm nút vàng), hàng lựa chọn (Choice),
        /// ô dịch vụ ở dải đáy (Svc), dòng tin (Say, Why). Điều kiện, lệnh, chữ trên nút giữ như hộp thoại cũ.
        /// </summary>
        void RenderNpc()
        {
            var g = app.G; var c = g.C; var n = World.Npc(npcId); if (n == null || n.Map != g.Map.Def.Id) { CloseNpc(); return; }
            npcRev = g.Rev; var sh = npcSheet; sh.Clear();
            var body = sh.Body;
            void Say(string t) => sh.Info(t);
            void Why(string t) => sh.Info(t, true);
            // Nâng đồ chiến trường ở NPC này (Game.CtUp): món trong hành trang hay món đang mặc; trả số món nâng được bày ra
            int CtUpBox(bool worn)
            {
                var nid = npcId; var list = new List<Item>();
                if (worn) { foreach (var kv in c.Equip) if (kv.Value != null) list.Add(kv.Value); } else list.AddRange(c.Bag);
                int k = 0;
                foreach (var it in list)
                {
                    // Công thức 35, 36 có hai cách trả: mỗi cách một nút
                    foreach (var p in g.CtPairsOf(it, nid))
                    {
                        k++; var item = it; var pp = p; var why = g.CtUpWhy(it, nid, pp); var to = Jx2Items.Get(p.To);
                        sh.Choice("Nâng " + Items.ItemName(it) + Items.PlusTag(it) + " thành " + (to?.Name ?? p.To),
                            () => { if (g.CtUp(item, nid, pp) == null) { npcSay = g.CtUpWhy(item, nid, pp) ?? npcSay; npcBad = true; npcRev = -1; } },
                            sub: "Cần " + g.CtCostText(p, it) + ".", why: why, pic: ItemArt.Of(it, true), q: it.Q);
                    }
                }
                return k;
            }
            if (!g.NearNpc(npcId))
            {
                var id = npcId; sh.Task("Đứng xa thế, gào khản cổ mất. Lại gần đây mà nói.").Gold("Đi tới", () => g.GoNpc(id));
            }
            else
            {
                // Liên Chi, Hoàn Nhan Hy Y, Nhạc Bất Quần tự in dòng kết quả (xanh) ở đầu hộp của mình (HudSuKien.cs, HudGem.cs, HudKinhMach.cs)
                if (!string.IsNullOrEmpty(npcSay) && n.Role != SuKienThang.ROLE && n.Role != Gem.ROLE && n.Role != KinhMach.ROLE) sh.Info(npcSay, npcBad);
                // Bước "gặp người" đang chờ NPC này
                if (g.TalkWaiting(npcId)) sh.Task(null).Gold("Kể lại sự việc", () => { npcSay = g.Talk(npcId); npcBad = false; npcRev = -1; });
                // Bước chọn đường của nhiệm vụ (Game.Choose, vòng A0 của nhiem-vu-jx2.md): lời NPC, mỗi lựa chọn một nút vàng; lựa chọn không chọn
                // được (khác phe đã theo) thì mờ, bấm báo lý do
                foreach (var cq in g.ChoicesAt(npcId))
                {
                    var cs = g.Qstep(cq); var row = sh.Task(cs.Say);
                    foreach (var o in cs.Opts)
                    {
                        string qid = cq, oid = o.Id, osay = o.Say;
                        row.Gold(o.Label, () => { if (g.Choose(qid, oid)) { npcSay = osay ?? ""; npcBad = false; } else { npcSay = g.ChooseWhy(qid, oid) ?? ""; npcBad = true; } npcRev = -1; }, g.ChooseWhy(qid, oid) == null);
                    }
                }
                // Đưa thư hằng ngày ở Dã Tẩu (Data/DuaThu.cs)
                if (DuaThu.IsGiver(npcId) && g.DuaThuOpen())
                {
                    var dtWhy = g.DuaThuWhy(npcId); var dtId = npcId;
                    if (dtWhy == null) sh.Task(null).Gold($"Nhận thư hằng ngày ({Fmt.Num(g.DuaThuDone() + 1)}/{Fmt.Num(DuaThu.PER_DAY)})", () => { g.DuaThuTake(dtId); npcRev = -1; });
                    else Why(dtWhy);
                }
                // Chuỗi việc Thương Hội ở Chủ thương hội bảy thành (Data/ThuongHoi.cs, HudSuGia.cs)
                if (ThuongHoi.IsNpc(npcId)) ThNpcBox(g, Say, Why);
                // Việc của mọi dòng (chính tuyến, cốt truyện, thế giới) mà NPC này giao: trả trước, rồi việc mới, rồi việc đang dở (mẫu
                // ngang-nhieuviec). Lời giao đi cùng hàng với nút của nó; vùng cuộn nên mọi việc mới đều có lời (hộp cũ chỉ đọc ba việc đầu)
                var given = g.Given(npcId);
                foreach (var q in given) { var qid = q.Id; if (g.QuestReady(qid)) sh.Task(q.Done).Gold($"Trả việc: {LineTag(q)}{q.Name}", () => g.TurnIn(qid)); }
                var offers = g.Offers(npcId);
                for (int i = 0; i < offers.Count; i++)
                {
                    var q = offers[i]; var qid = q.Id;
                    sh.Task(q.Text).Gold($"Nhận việc: {LineTag(q)}{q.Name} (cấp {Fmt.Num(q.Lvl)})", () => g.AcceptQuest(qid));
                }
                foreach (var q in given) if (!g.QuestReady(q.Id)) Say($"Đang làm: {q.Name}.");
                // Nhiệm vụ sư môn: sứ giả môn phái ở mỗi thành, và Sứ giả Tịch Phong sau khi đã nhập môn
                if (SectTasks.IsEnvoy(n) && (n.Role == SectTasks.ROLE || g.SectTaskOpen)) SectTaskBox(g);
                // Quầy chiến mã Dương Môn (cửa hàng 51 của Dương Bài Phong, game bày ở Sứ giả môn phái; docs/thiet-ke/thu-cuoi.md mục 4). Sứ giả
                // môn phái của thế giới JX2 mang vai "sect" (Jx2Npcs 门派传送人) nên xét mọi sứ giả, không chỉ vai "sumon"
                if (SectTasks.IsEnvoy(n) && c.Sect == "duonggia")
                    sh.Svc("Chiến mã Dương Môn", () => { CloseNpc(); ShopPanel.Only = Shops.DUONG_MA; Panels?.Open("shop-linh"); });
                // Báo danh Thiên Môn Trận ở Quách Quân Bằng (Game.ThienMonTran.cs, tmz_npc.lua tmz_single_join): điều kiện, khung giờ, phí 3 vàng
                if (npcId == ThienMonTran.SIGNUP)
                {
                    var tid = npcId; double mark = Math.Max(0, c.Mats[ThienMonTran.K_MARK]);
                    var tl = $"Thiên Môn Trận mở lúc 11:00 tới 13:00 và 16:00 tới 18:00, cấp {Fmt.Num(ThienMonTran.LVL)} trở lên, phí {Fmt.Num(ThienMonTran.FEE_VANG)} vàng. Hôm nay còn {g.TmtTurns()}/{ThienMonTran.DAILY} trận, điểm Thiên Môn {Fmt.Num(mark)}/{Fmt.Num(ThienMonTran.MARK_MAX)}.";
                    var tw = g.TmtSignUpWhy(npcId);
                    if (tw != null) { Say(tl); Why(tw); }
                    else sh.Task(tl).Gold("Báo danh Thiên Môn Trận", () => { CloseNpc(); g.TmtSignUp(tid); }).Gold("Vào trận cùng Nga Mi buff", () => { CloseNpc(); g.TmtSignUp(tid, true); });
                    int qcT = g.QcPick;
                    Say(qcT == 0 ? "Nhận thưởng trận tới: không dùng Quân Công Chương (chọn ở người báo danh chiến trường Biện Kinh)." : $"Nhận thưởng trận tới: dùng 1 {ItemLooks.Goods(LatVat.QC[qcT]).Name}, hết trận tự trừ.");
                }
                // Lôi đài nhiều người ở Chủ lôi đài Thành Đô, Tuyền Châu (Game.QuanHung.cs, 擂台老板.lua): Quần hùng chiến, Đội chiến theo giờ mở
                if (QuanHung.IsSignup(npcId))
                {
                    var lid = npcId;
                    foreach (bool team in new[] { false, true })
                    {
                        bool t0 = team; int r = g.QhcRound(team);
                        string tl = team
                            ? $"Đội chiến: đội từ {QuanHung.DC_MIN} người, mọi người cấp {Fmt.Num(QuanHung.DC_LVL)} đã vào phái, đội trưởng báo danh. Trận thứ 1 báo danh lúc {QuanHung.HoursText(true)}, miễn phí, mỗi ngày nhận thưởng một lần; trận thứ 2 sau đó nửa giờ, đội trưởng nộp {Fmt.Num(QuanHung.DC_FEE_2)} vàng, đội thắng nhận phần lớn tổng phí."
                            : $"Quần hùng chiến: mỗi đấu thủ tự mình làm chủ, người cuối cùng còn đứng thắng. Trận thứ 1 báo danh lúc {QuanHung.HoursText(false)}, miễn phí, cấp {Fmt.Num(QuanHung.LVL_1)} trở lên, mỗi ngày nhận thưởng một lần; trận thứ 2 sau đó nửa giờ, phí {Fmt.Num(QuanHung.FEE_2)} vàng, mỗi lần hạ người được {Fmt.Num(QuanHung.KILL_VANG_2)} vàng.";
                        var qw = g.QhcSignUpWhy(npcId, team);
                        if (qw != null) { Say(tl); Why(qw); }
                        else sh.Task(tl).Gold($"Báo danh {QuanHung.Name(team)} trận thứ {r}", () => { CloseNpc(); g.QhcSignUp(lid, t0); });
                    }
                }
                // Báo danh chiến trường ở Biện Kinh (ChienTruong.SIGNUP_*): chọn phe lần đầu theo phe của NPC, báo danh vào trận; đổi thưởng ở nút cửa hàng
                var camp = ChienTruong.CampOfNpc(npcId);
                if (camp != null)
                {
                    var bid = npcId;
                    if (string.IsNullOrEmpty(c.Side))
                        sh.Task($"Muốn ra trận Nhạn Môn Quan thì phải đứng về một phe. Đã gia nhập phe {Points.SideName(camp)} thì không đổi được nữa, có đứng giữa cũng bị cả hai bên đánh.")
                            .Gold("Gia nhập phe " + Points.SideName(camp), () => g.JoinSideAt(bid));
                    else if (c.Side != camp) Why(g.SignUpWhy(npcId));
                    else
                    {
                        var turns = $"Hôm nay còn {g.BattleTurns()}/{ChienTruong.DAILY} trận. Quân hàm {Points.RANKS[Chars.RankOf(c) - 1]}, điểm tích lũy {Fmt.Num(c.MeritSpend)}.";
                        var why = g.SignUpWhy(npcId);
                        if (why != null) { Say(turns); Why(why); } else sh.Task(turns).Gold("Báo danh vào trận", () => { CloseNpc(); g.SignUp(bid); })
                            .Gold("Vào trận cùng Nga Mi buff", () => { CloseNpc(); g.SignUp(bid, true); });
                        // Quân Công Chương chọn trước (Game.QcChoose, sign_up_npc.lua): hết trận tự trừ một cái, nhân công trạng, kinh nghiệm, Huân chương
                        int qcCur = g.QcPick;
                        Say(qcCur == 0 ? "Nhận thưởng trận tới: không dùng Quân Công Chương." : $"Nhận thưởng trận tới: dùng 1 {ItemLooks.Goods(LatVat.QC[qcCur]).Name}, hết trận tự trừ.");
                        for (int k = 0; k < LatVat.QC.Length; k++)
                        {
                            if (k == qcCur) continue;
                            int qk = k; string qid = LatVat.QC[k];
                            string qn = k == 0 ? "Không dùng Quân Công Chương" : $"{ItemLooks.Goods(qid).Name} (có {Fmt.Num(g.GoodsHave(qid, false) + g.GoodsHave(qid, true))})";
                            sh.Choice(qn, () => { g.QcChoose(qk); npcRev = -1; }, sub: k == 0 ? null : $"Công trạng ×{Fmt.Num(LatVat.QC_MERIT[k])}, kinh nghiệm ×{Js.Num(LatVat.QC_XP[k]).Replace('.', ',')}",
                                why: g.QcPickWhy(k), pic: k == 0 ? null : ItemArt.Goods(qid, true));
                        }

                        // Nâng Thương Ưng +14 đang mặc lên Lôi Hổ (cửa hàng 3038 của server)
                        CtUpBox(true);
                        // Hỏa Phụng Linh mỗi tuần theo quân hàm (Nguyên Soái 3, Tướng Quân 1)
                        if (TrangBiBo.HplOf(Chars.RankOf(c)) > 0)
                        {
                            var hw = g.HplWhy(npcId);
                            if (hw == null) sh.Task(null).Gold($"Nhận {Fmt.Num(TrangBiBo.HplOf(Chars.RankOf(c)))} Hỏa Phụng Linh tuần này", () => g.HplClaim(bid)); else Why(hw);
                        }
                        // Chiến Tượng Nguyên Soái 90 ngày (bản VN, NPC Dạ Thảo; Game.ChienTuongWhy, docs/thiet-ke/thu-cuoi.md mục 12.3): hiện khi đã là
                        // Nguyên Soái hay đã gần đủ điểm tích lũy
                        if (Chars.RankOf(c) >= Mounts.NEED_RANK || c.MeritSpend >= MountRules.CT_PTS / 2)
                        {
                            var cw = g.ChienTuongWhy(npcId);
                            var ct = sh.Task($"Chiến Tượng Nguyên Soái {Fmt.Num(MountRules.CT_DAYS)} ngày: {Fmt.Num(MountRules.CT_PTS)} điểm tích lũy và {Fmt.Num(MountRules.CtLsT)} linh thạch; cưỡi cần quân hàm Nguyên Soái, {Fmt.Num(Mounts.NEED_MERIT)} công trạng.");
                            if (cw == null) ct.Gold("Đổi Chiến Tượng", () => g.BuyChienTuong(bid)); else Why(cw);
                        }
                    }
                }
                // Học trò Thợ rèn Lưu (Tương Dương): nâng trang bị sư môn bộ 3 trong hành trang lên bộ 4 (Game.SumonUp)
                if (npcId == TrangBiBo.UP_NPC)
                {
                    Say($"Nón, áo, quần sư môn bộ 3 cường hóa +{Fmt.Num(TrangBiBo.UP_PLUS)} trở lên cần 4 Nữ Oa Tinh Thạch, 12 Hoàng Kim Đại Hồng Bao; ngọc bội cần 1 Nữ Oa, 15 hồng bao; vũ khí +{Fmt.Num(TrangBiBo.UP_PLUS)} cần 1 Nữ Oa, 20 hồng bao. Mỗi lần thêm {Fmt.Num(TrangBiBo.UP_VANG)} vàng, chắc chắn thành công, món bộ 4 bắt đầu từ +0.");
                    int shown = 0;
                    foreach (var it in new List<Item>(c.Bag))
                    {
                        if (TrangBiBo.Up34(it.T) == null) continue; shown++; var item = it; var why = g.SumonUpWhy(it);
                        sh.Choice("Nâng " + Items.ItemName(it) + Items.PlusTag(it), () => { if (g.SumonUp(item) == null) { npcSay = g.SumonUpWhy(item); npcBad = true; npcRev = -1; } },
                            why: why, pic: ItemArt.Of(it, true), q: it.Q);
                    }
                    if (shown == 0) Say("Trong hành trang chưa có trang bị sư môn bộ 3 nào nâng được. Cháu nhìn kỹ hai lần rồi.");
                    // Nâng đồ chiến trường (Tướng Quân, Nguyên Soái…) trong hành trang, chế Thiên Quái Thạch từ Phi Yên Thạch
                    if (CtUpBox(false) == 0) Say("Đồ Tướng Quân, Nguyên Soái chiến trường trong hành trang cũng nâng được ở đây.");
                    Say($"Chế Thiên Quái Thạch: 3 Phi Yên Thạch và {Fmt.Num(TrangBiBoCt.TQ_VANG)} vàng chắc chắn được; 1 Phi Yên Thạch và {Fmt.Num(TrangBiBoCt.TQ_VANG)} vàng được 30%. Đang có {Fmt.Num(c.Mats[TrangBiBoCt.PHI_YEN])} Phi Yên Thạch.");
                    var tq = ItemArt.Goods(TrangBiBoCt.THIEN_QUAI, true);
                    sh.Choice("Chế Thiên Quái Thạch (3 Phi Yên)", () => { if (!g.TqMake(true)) { npcSay = g.TqWhy(true); npcBad = true; npcRev = -1; } }, why: g.TqWhy(true), pic: tq);
                    sh.Choice("Thử chế (1 Phi Yên, 30%)", () => { if (g.TqWhy(false) != null) { npcSay = g.TqWhy(false); npcBad = true; npcRev = -1; } else g.TqMake(false); }, why: g.TqWhy(false), pic: tq);
                }
                // Thợ rèn Lưu: tách đồ Tàng Kiếm, vũ khí Bộ Phi Yên lấy Phi Yên Thạch (Game.PhiYen); Thiên Thạch linh thạch nâng món đang mặc lên +7
                if (npcId == Game.SMITH_LUU)
                {
                    // Cường hóa, định hồn Kim Xà (HudKimXa.cs, kim-xa.md mục 11)
                    KxEnhBox(g);
                    // Mọi món đang mặc có bảng cường hóa (vũ khí, nón, áo, hạ y, Kim Xà) dưới +7, mỗi món một dòng (chủ dự án 28/12/2026)
                    if (g.GoodsHave(MonPhoBan.TT_LINH_THACH, true) + g.GoodsHave(MonPhoBan.TT_LINH_THACH, false) > 0)
                        foreach (var sl in MonPhoBan.TT_LINH_SLOTS)
                        {
                            var w = c.Equip[sl]; if (w == null || w.Plus >= MonPhoBan.TT_LINH_PLUS) continue; var wi = w;
                            sh.Choice($"Dùng Thiên Thạch linh thạch nâng {Items.ItemName(w)} lên +{Fmt.Num(MonPhoBan.TT_LINH_PLUS)}", () => { if (!g.TtLinh(wi)) { npcSay = g.TtLinhWhy(wi); npcBad = true; npcRev = -1; } }, why: g.TtLinhWhy(w), pic: ItemArt.Of(w, true), q: w.Q);
                        }
                    foreach (var it in new List<Item>(c.Bag))
                    {
                        double py = TrangBiBoCt.PhiYenOf(it.T); if (py <= 0) continue; var item = it; var why = g.PhiYenWhy(it);
                        sh.Choice($"Tách {Items.ItemName(it)} lấy {Fmt.Num(py)} Phi Yên Thạch", () => { if (g.PhiYen(item) <= 0) { npcSay = g.PhiYenWhy(item); npcBad = true; npcRev = -1; } },
                            sub: "Tốn 1 Nữ Oa Tinh Thạch" + (TrangBiBoCt.PhiYenNeedHb(it.T) ? " và 1 Hoàng Kim Đại Hồng Bao." : "."), why: why, pic: ItemArt.Of(it, true), q: it.Q);
                    }
                }
                // Hỏa Phụng Tử: nâng Lôi Hổ đang mặc lên Hỏa Phụng, nâng vũ khí Hỏa Phụng; đổi vũ khí ở nút cửa hàng
                if (npcId == TrangBiBoCt.HPT_NPC && CtUpBox(true) == 0) Say("Mặc trang bị Lôi Hổ +7 (trang sức không cần) để nâng lên Hỏa Phụng; tỉ lệ 10%, trang sức 5%, trượt thì món giữ nguyên và được 1 Hỏa Phụng Tinh Hoa.");
                // Chuỗi Hỏa Phụng (HudHoaPhung.cs): nhận, trả việc ở Hỏa Phụng Tử, Đệ Tử Côn Lôn, Yêu Hồ; vào Vạn Linh Đài ở Yêu Hồ
                if (n.Role == HoaPhung.R_HPT || n.Role == HoaPhung.R_DTCL || n.Role == HoaPhung.R_YH) HpChainBox(g, n.Role, Say, Why);
                // Chuỗi Thế Lực Ba Phe 313–317 (HudBaPhe.cs): Bách Hiểu Sinh giao bước đầu, Tán Phổ Kham Bố, Lý Đức Dực, Lý Nguyên Trân ở Đại Lý phủ
                if (n.Role == BaPhe.R_BHS || n.Role == BaPhe.R_TPKB || n.Role == BaPhe.R_LDD || n.Role == BaPhe.R_LNT) BpChainBox(g, n.Role, Say, Why);
                // Liên Chi (Biện Kinh): Sự kiện tháng (HudSuKien.cs)
                if (n.Role == SuKienThang.ROLE) SktNpcBox(g, Say, Why);
                // Lễ quan (Tuyền Châu): đổi Võ Lâm Bảo Hạp, mở chìa khóa (HudNgoiSao.cs)
                if (n.Role == NgoiSao.ROLE) NsNpcBox(g, Say, Why);
                // Hoạt động cuối tuần An Bang Định Quốc (HudCuoiTuan.cs): Đại sứ nhận nguyên liệu quân dụng, Lễ quan đổi điểm công lao
                if (n.Role == CuoiTuan.ROLE) CtNpcBox(g, Say, Why);
                if (CuoiTuan.IsLeQuan(npcId)) CtLeQuanBox(g, Say, Why);
                // Thần Binh Các trưởng lão (Tương Dương): đổi Võ Lâm Hoàng Kim Lệnh lấy Sư Môn Hoàng Kim bộ 4 ở nút cửa hàng (Game.ChiaVang.cs)
                if (n.Role == ThanBinhCac.ROLE)
                {
                    Say(ThanBinhCac.SAY_INTRO); Say(ThanBinhCac.SAY_HELP);
                    if (string.IsNullOrEmpty(c.Branch) || c.Sect == "tanthu") Why(ThanBinhCac.SAY_NO_ROUTE);
                    else if (!ThanBinhCac.HasRoute(c.Branch)) Why(ThanBinhCac.SAY_NONE);
                    else Say($"{ThanBinhCac.SAY_PICK} Mỗi món cần {Fmt.Num(ThanBinhCac.HKL)} Võ Lâm Hoàng Kim Lệnh, {Fmt.Num(ThanBinhCac.NU_OA)} Nữ Oa Tinh Thạch, {Fmt.Num(ThanBinhCac.VANG)} vàng và {Fmt.Num(ThanBinhCac.SU_MON)} điểm sư môn. Đang có {Fmt.Num(g.GoodsHave(SuGia.HKL, true) + g.GoodsHave(SuGia.HKL, false))} lệnh, {Fmt.Num(g.NuOaHave())} Nữ Oa, {Fmt.Num(g.TbcSumon())} điểm sư môn.");
                }
                // Hoàn Nhan Hy Y (Tương Dương): đục lỗ, khảm, tháo, ghép đá quý (HudGem.cs)
                if (n.Role == Gem.ROLE) GemNpcBox(g, Say, Why);
                // Bát Quái (HudBatQuai.cs): Công Dã tặng Tụ Linh Đỉnh; Thần Du Chân Nhân kích hoạt món Bát Quái đang mặc
                if (n.Role == BatQuai.ROLE_CD) BqCongDaBox(g, Say, Why);
                // Thần Du Chân Nhân còn đưa vào Thái Hư Huyễn Cảnh, đổi Bát Quái bài, nhận việc trang sức Thái Hư (HudThaiHu.cs)
                if (n.Role == BatQuai.ROLE_TD) { ThuNpcRows(g, n, Say); BqThanDuBox(g, Say, Why); }
                if (n.Role == HoaPhung.R_YH) HpYhBox(g, Say, Why);
                // Hỏa Long Đỉnh: nâng vũ khí Hỏa Phụng cấp 1 đang mặc lên cấp 2 (công thức 39b, cửa hàng 3052)
                if (n.Role == HoaPhung.R_HLD) { Say(HoaPhung.SAY_HLD); if (CtUpBox(true) == 0) Say("Chưa mặc vũ khí Hỏa Phụng cấp 1 nào nâng được ở đây."); }
                // Ngũ Hành Tôn Giả (Thành Đô): dưỡng thành Kim Xà (HudKimXa.cs)
                if (npcId == Game.KX_NPC) KxNpcBox(g, Say, Why);
                // Hỏa Phụng Tử ở Vạn Linh Đài: thăng cấp vũ khí (39, 40) sau khi xong chuỗi, rời Vạn Linh Đài
                if (n.Role == HoaPhung.R_VLD)
                {
                    Say(HoaPhung.SAY_VLD);
                    if (!g.HpFinished) Say("Hoàn thành chuỗi nhiệm vụ Hỏa Phụng mới thăng cấp vũ khí ở đây được.");
                    else if (CtUpBox(true) == 0) Say("Mặc vũ khí Hỏa Phụng cấp 1 hay cấp 2 từ +7 trở lên để thăng cấp.");
                    sh.Choice("Rời khỏi Vạn Linh Đài", () => { CloseNpc(); g.LeaveVld(); }, icon: "thoat");
                }
                // Thợ rèn: Giám định phù cấp 7 cho Kích hoạt vũ khí cấp 76 (cửa hàng 11 của server, 0,85 vàng một tấm; Game.PhuBuy)
                if (n.Role == "smith")
                {
                    var sid = npcId; string each = Fmt.Money(TrangBiBo.Money(WeaponKf.PHU_VANG));
                    var phu = ItemArt.Goods(WeaponKf.PHU, true);
                    foreach (var q in new[] { 1.0, 10.0 })
                    {
                        double qq = q; var pw = g.PhuBuyWhy(sid, qq);
                        sh.Choice($"Mua {Fmt.Num(qq)} Giám định phù cấp 7 ({Fmt.Money(TrangBiBo.Money(WeaponKf.PHU_VANG) * qq)})", () => { if (!g.PhuBuy(sid, qq)) { npcSay = g.PhuBuyWhy(sid, qq); npcBad = true; npcRev = -1; } },
                            why: pw, pic: phu, q: 2);
                    }
                    Say($"Giám định phù cấp 7 ({each} một tấm) cùng Thiên thạch dùng để Kích hoạt vũ khí cấp 76 chưa giám định. Đang có {Fmt.Num(c.Mats[WeaponKf.PHU] + c.Mats[Shops.MatKey(WeaponKf.PHU, true)])} tấm.");
                }
                // Chủ tiệm tạp hóa: Thiên, Địa, Nhân Nguyên Thạch để rút Linh thạch (Khảm) (HudBatQuai.Rut.cs, cửa hàng 35 của server)
                if (n.Role == "merchant") BqMerchantBox(g, npcId, Say);
                // Sư phụ lưu phái (đất môn phái): ghép tàn quyển thượng, trung, hạ thành Mật tịch trấn phái (Game.TranGhep, Data/TranPhai.cs)
                var tm = TranPhai.Master(npcId);
                if (tm != null)
                {
                    var mid = npcId; var gw = g.TranGhepWhy(mid);
                    if (gw == TranPhai.SAY_NOT_MINE) Say(gw);
                    else
                    {
                        var pages = new List<string>();
                        for (int pi = 0; pi < 3; pi++) { var tk = BossSuMon.TanKey(tm.Route, pi); pages.Add(ItemLooks.Goods(tk).Name + " " + Fmt.Num(g.TanHave(tm.Route, pi))); }
                        Say(TranPhai.SAY_INTRO);
                        Say("Đang có " + string.Join(", ", pages) + ". " + TranPhai.SAY_FULL);
                        if (gw == null)
                            sh.Task($"Ghép lúc này ra {Jx2Books.Book(tm.Book)?.Name} với tỉ lệ {Fmt.Num(g.TranGhepChance(mid))}%; thất bại thì mất các trang đã đưa.")
                                .Gold("Đưa các trang sách cho sư phụ", () => { g.TranGhep(mid); npcRev = -1; });
                        else Why(gw);
                    }
                }
                // Đặc sứ Võ Lâm (Dương Châu): báo danh thí luyện boss sư môn (Game.BsmSign), giới thiệu bảy cao thủ, chỗ ra, giờ ra, cách nhận thưởng
                if (npcId == BossSuMon.NPC)
                {
                    if (g.BsmSigned) { Say(BossSuMon.SAY_INTRO); Say("Hôm nay đã báo danh. " + (g.BsmChestToday ? "Hôm nay đã nhận Túi cao thủ." : "Hạ được một vị cao thủ thì mở được một Túi cao thủ quanh chỗ người đó gục.")); }
                    else
                    {
                        var sw = g.BsmSignWhy();
                        sh.Task(BossSuMon.SAY_INTRO).Gold("Ta muốn báo danh tham gia thí luyện", () => { if (!g.BsmSign()) { npcSay = g.BsmSignWhy(); npcBad = true; npcRev = -1; } }, sw == null);
                        if (sw != null) Why(sw);
                    }
                    Say(BossSuMon.SAY_INFO);
                    var sb = new StringBuilder();
                    foreach (var bb in BossSuMon.BOSSES)
                    {
                        var lv = g.Bsm?.Bosses.Find(x => x.Boss == bb);
                        string st = lv == null ? "" : lv.Status == "live" ? " (đang ở đó)" : lv.Status == "dead" ? " (đã bị " + lv.Killer + " hạ)" : " (đã rời đi)";
                        sb.Append(sb.Length > 0 ? "; " : "").Append(bb.Title).Append(' ').Append(bb.Name).Append(" ở ").Append(bb.MapName).Append(st);
                    }
                    Say(sb + ".");
                    if (g.Bsm == null) { double nm = BossSuMon.DayMin(BossSuMon.NextStart(c.Epoch)); Say($"Đợt tới: {(int)(nm / 60):00}:{(int)(nm % 60):00}."); }
                    Say(BossSuMon.SAY_PRIZE);
                    // Mặt nạ Sát Thủ Đường (wulinmeng_teshi.lua, HudMatThat.cs)
                    StMaskBox(g, Say, Why);
                }
                // Cửa hàng trang bị JX2 của NPC (Data/Jx2Shops): vũ khí, y phục, trang sức; Sứ giả môn phái bán đồ sư môn của phái; NPC báo danh đổi thưởng chiến trường
                var shop = g.ShopOf(npcId);
                if (shop != null && Jx2Items.Loaded) { var sid = npcId; sh.Svc(shop.Id.StartsWith("sect:") ? "Cửa hàng sư môn" : shop.Id.StartsWith("mt:") ? "Đổi trang bị sư môn" : shop.Id.StartsWith("ct:") ? "Đổi thưởng chiến trường" : shop.Id.StartsWith("hp:") ? "Đổi vũ khí Hỏa Phụng" : shop.Id.StartsWith("tbc:") ? "Đổi trang bị Sư Môn Hoàng Kim bộ 4" : shop.Id.StartsWith("cc:") ? "Tiệm Chiến Cuồng" : shop.Id.StartsWith("tmt:") ? TrangBiBoDd.TMT_NAME : "Mua hàng", () => { NpcShopPanel.NpcId = sid; NpcShopPanel.Nm = false; OpenShop("shop-npc"); }); }
                // Sứ giả môn phái còn bán đồ sư môn Nga Mi Phật gia cho Nga Mi đi kèm (Game.NgaMi.cs, chủ dự án chốt 31/12/2026)
                if (g.NmShopOf(npcId) != null) { var sid = npcId; sh.Svc("Sư môn Nga Mi", () => { NpcShopPanel.NpcId = sid; NpcShopPanel.Nm = true; OpenShop("shop-npc"); }, "phai_ngami"); }
                switch (n.Role)
                {
                    case "sect":
                        if (c.Sect != "tanthu")
                        {
                            Say($"Đã là đệ tử {Skills.SECTS[c.Sect]?.Name}. Trốn học cũng vẫn là đệ tử {Skills.SECTS[c.Sect]?.Name}.");
                            // Tu Luyện Châu: đổi ở đây, dùng trong Túi đồ để chuyển phái (Data/ChuyenPhai.cs, chủ dự án chốt 02/01/2027)
                            var cost = new List<string>(); foreach (var (gid, gn) in ChuyenPhai.COST) cost.Add($"{Fmt.Num(gn)} {ItemLooks.Goods(gid).Name} (có {Fmt.Num(g.GoodsHave(gid, false) + g.GoodsHave(gid, true))})");
                            sh.Choice("Đổi " + ItemLooks.Goods(ChuyenPhai.TLC).Name, () => { if (g.CpBuy()) { npcSay = g.CpLastText; npcBad = false; } else { npcSay = g.CpBuyWhy(); npcBad = true; } npcRev = -1; },
                                sub: "Tốn " + string.Join(", ", cost) + $". Dùng trong Túi đồ để chuyển phái, nhánh; cần đã trùng sinh ít nhất {Fmt.Num(ChuyenPhai.REBIRTH_MIN)} lần.",
                                why: g.CpBuyWhy(), pic: ItemArt.Goods(ChuyenPhai.TLC, true), q: 4, icon: "doi");
                        }
                        else if (c.Lvl < Skills.SECT_JOIN_LVL) Say($"Tới cấp {Fmt.Num(Skills.SECT_JOIN_LVL)} mới bái sư được. Sư phụ nào cũng ngại dạy lại từ đầu.");
                        // Danh sách hệ phái chia trang SECT_PAGE mục (lưới hai cột ba hàng), nút trang trước, trang sau bằng icon JX2 (chủ dự án
                        // 24/12/2026: hơn 20 nhánh nhét một lúc thì không đọc được gì). Mỗi mục mang ấn phai_<id phái> (UiIcons.Get lùi về bai_su)
                        var opts = new List<(string label, Action act, string icon)>();
                        foreach (var s in Skills.JOINABLE)
                        {
                            var sid = s; if (!g.CanJoin(sid)) continue; var bs = Skills.OpenBranchesOf(sid);
                            if (bs.Count == 0) { opts.Add(($"Bái sư {Skills.SECTS[sid].Name}", () => g.JoinSect(sid), "phai_" + sid)); continue; }
                            foreach (var b in bs) { var bid = b.Id; opts.Add(($"Bái sư {Skills.SECTS[sid].Name}, nhánh {b.Name} ({b.Weapon}, {b.Role.ToLowerInvariant()})", () => g.JoinSect(sid, bid), "phai_" + sid)); }
                        }
                        if (opts.Count > 0)
                        {
                            int pages = (opts.Count + SECT_PAGE - 1) / SECT_PAGE; sectPage = Mathf.Clamp(sectPage, 0, pages - 1);
                            for (int i = sectPage * SECT_PAGE; i < Math.Min(opts.Count, (sectPage + 1) * SECT_PAGE); i++) { var o = opts[i]; sh.Choice(o.label, o.act, icon: o.icon); }
                            if (pages > 1) sh.Add(SectPager(pages));
                        }
                        break;
                    // Mật Tịch đợt MT4: Hành Cước Thương Nhân đổi lệnh bài lấy yếu quyết; chủ quầy yếu quyết của hệ phái mới
                    case HanhCuoc.ROLE:
                        Say(g.HourNow >= HanhCuoc.HOUR ? HanhCuocPanel.SAY : HanhCuocPanel.SAY_EARLY);
                        if (HanhCuoc.MAPS.Contains(g.Map.Def.Id)) sh.Svc("Đổi bí kiếp", () => { CloseNpc(); Panels?.Open(HanhCuoc.ROLE); });
                        else Say("Lão phu chỉ đổi bí kiếp ở Biện Kinh, Tương Dương, Thành Đô. Ở đây lão phu đang nghỉ mát.");
                        break;
                    case HanhCuoc.SHOP_ROLE:
                        Say("Yếu quyết bổn môn đây, cứ chọn. Đọc không hiểu là đúng rồi, ta cũng vậy.");
                        sh.Svc("Mua yếu quyết", () => { CloseNpc(); Panels?.Open(HanhCuoc.SHOP_ROLE); });
                        break;
                    // Mật tịch vòng M3: Nhà Sưu Tầm Mật Tịch ở Phụng Tường phủ (Data/MatTichNguon.cs)
                    case MatTichNguon.ROLE:
                        Say(MatTichNguon.SAY);
                        sh.Svc("Đổi mật tịch", () => { CloseNpc(); MatTichPanel.Scope = MatTichNguon.S_NST; Panels?.Open(MatTichNguon.ROLE); }, "doi");
                        break;
                    // Chân Võ Mật Tịch: Trác Thiên Hành ở Tương Dương tách Chân Quyển, đổi Tinh Hoa, thăng hoa, luyện tầng (Data/ChanVo.cs)
                    case ChanVoData.ROLE:
                        Say(ChanVoData.SAY);
                        sh.Svc("Chân Võ Mật Tịch", () => { CloseNpc(); Panels?.Open(ChanVoData.ROLE); }, "chan_vo");
                        // Giải Sát Thủ Lệnh ra Tàng Bảo Đồ hay Pháo hoa đưa tin (卓天行.lua Task_Confirm, HudMatThat.cs)
                        StLenhBox(g, Say, Why);
                        break;
                    case Folk.ROLE:
                        Say(Folk.NPC_SAY);
                        sh.Svc("Chơi trò dân gian", () => { CloseNpc(); Panels?.Open(Folk.ROLE); });
                        break;
                    // Kiếm Đãng Yến Vân (docs/thiet-ke/kiem-dang-yen-van.md vòng A3): Yến Vân Hoa Thánh Lạc Phi ở Thành Đô
                    case YenVan.ROLE:
                        Say(YenVan.NPC_SAY);
                        sh.Task($"Hôm nay đã vào {Fmt.Num(g.YenVanToday)}/{YenVan.DAY_MAX} lần. Đội hiện có {Fmt.Num(g.Allies.Count + 1)} người, {Fmt.Num(g.YvRoutes())} lưu phái.")
                            .Gold(g.Allies.Count == 0 ? "Gọi đội đủ lưu phái" : "Bổ sung đội đủ lưu phái", () => g.FormParty(Bots.PARTY_MAX - 1, YenVan.ROLE, c.Lvl >= YenVan.HERO_LVL ? (int)YenVan.HERO_LVL : 0));
                        foreach (int md in new[] { YenVan.NORMAL, YenVan.HERO })
                        {
                            int mode = md;
                            sh.Choice($"Bản {YenVan.ModeName(mode)} (cấp {Fmt.Num(YenVan.LvlOf(mode))})", () =>
                            {
                                var why = g.YenVanWhy(mode);
                                if (why != null) { Toast(why); return; }
                                CloseNpc(); g.EnterYenVan(mode);
                            }, icon: "pho_ban", enabled: c.Lvl >= YenVan.LvlOf(mode));
                        }
                        Say(YenVan.COND_SAY);
                        break;
                    // Thái Nhất Tháp (docs/thiet-ke/thai-nhat-thap.md, HudThaiNhatThap.cs): Tiên Phong ở bốn thành
                    case ThaiNhatThap.ROLE: TntNpcBox(g, n, body, Say); break;
                    // Mật thất sư môn, Sát Thủ Đường (docs/thiet-ke/mat-that-sat-thu.md, HudMatThat.cs): Tiếp dẫn sư môn, Nam nhân thần bí, Đường Minh Đức
                    case MatThat.ROLE: MtNpcBox(g, n, Say, Why); break;
                    case SatThu.ROLE_STD: StdNpcBox(g, n, Say, Why); break;
                    case SatThu.ROLE_DMD: DmdNpcBox(g, n, Say, Why); break;
                    // Lương Sơn (docs/thiet-ke/luong-son.md, HudLuongSon.cs): Thần Hành Thái Bảo Đới Tông ở ba thành
                    case LuongSon.ROLE: LsNpcBox(g, n, body, Say); break;
                    // Địa Huyền Cung (docs/thiet-ke/dia-huyen-cung.md, HudDiaHuyenCung.cs): Côn Lôn Phái Vân Hi Hòa ở Phượng Tường
                    case DiaHuyenCung.ROLE: DhcNpcBox(g, n, body, Say); break;
                    // Hồn Đoạn Thông Thiên Đỉnh (docs/thiet-ke/thong-thien-thai-hu.md, HudThongThien.cs): Thánh Nữ Nhậm Doanh Doanh ở Phượng Tường
                    case ThongThien.ROLE: TtdNpcBox(g, n, Say); break;
                    // Danh vọng ba phe (docs/thiet-ke/danh-vong.md, HudDanhVong.cs): Thiên Khải, Đạp Vân, Lâm Gia Thành ở Đại Lý phủ
                    case DanhVong.ROLE: DvNpcBox(g, n, Say); break;
                    // Nhiệm vụ hằng ngày Võ Lâm Sứ Giả (docs/thiet-ke/su-gia-thuong-hoi.md, HudSuGia.cs) ở bảy thành
                    case SuGia.ROLE: SgNpcBox(g, Say, Why); break;
                    // Tiên Thiên Thái Dịch Hỗn Nguyên Công (docs/thiet-ke/tiem-nang.md mục 6, HudThaiDich.cs): Trưởng lão Võ Lâm ở Biện Kinh
                    case ThaiDich.ROLE: TdNpcBox(g, Say, Why); break;
                    // Thế Lực Ba Phe (docs/thiet-ke/the-luc-ba-phe.md, HudBaPhe.cs): Đoạn Hòa Huyền, Cát Khâm Xích Ba, Lý Kế Tinh ở Đại Lý phủ
                    case BaPhe.ROLE: BpNpcBox(g, n, Say, Why); break;
                    // Hoạt động thế lực ngoài thành (HudBaPheHd.cs): người giao Trí Đoạt Kinh Thư, Người Truyền Đạo, người phát thưởng độ cống hiến ở ba bản đồ thế lực
                    case BaPheHd.R_KT: BpKtBox(g, n, Say, Why); break;
                    case BaPheHd.R_TD: BpTdBox(g, n, Say, Why); break;
                    case BaPheHd.R_GX: BpGxBox(g, n, Say, Why); break;
                    // Vạn Kiếm Trũng (docs/thiet-ke/van-kiem-trung.md): Hắc Tổng Quản Nhật Nguyệt Thần Giáo ở Phượng Tường
                    case VanKiemTrung.ROLE:
                        Say(VanKiemTrung.SAY_HTQ);
                        // Tiệm Tụ Bảo (đổi uẩn linh 3004–3012, menu equip_shop_talk.lua của Hắc Tổng Quản; docs/thiet-ke/thoi-trang.md mục 8): mở
                        // thẻ Uẩn Linh của Tủ áo ở mục Tụ Bảo
                        sh.Svc("Tụ Bảo", () => { CloseNpc(); TuAoPanel.Want = TuAoPanel.T_UL; TuAoPanel.WantSec = TuAoPanel.S_TB; TuAoPanel.WantLv = -1; Panels?.Open(ThoiTrang.PANEL); }, "doi");
                        sh.Task($"Đội hiện có {Fmt.Num(g.Allies.Count + 1)} người, {Fmt.Num(g.VktRoutes())} lưu phái; cần từ 5 người thuộc 5 lưu phái, ai cũng từ cấp {Fmt.Num(VanKiemTrungCards.ENTER_LVL)}. Tinh lực {Fmt.Num(g.TinhLucNow)}/{Fmt.Num(g.TinhLucMax)}, Thiên Kiêu Lệnh {Fmt.Num(g.TklHave())}.")
                            .Gold(g.Allies.Count == 0 ? "Gọi đội đủ lưu phái" : "Bổ sung đội đủ lưu phái", () => g.FormParty(Bots.PARTY_MAX - 1, VanKiemTrung.ROLE));
                        foreach (int md in new[] { VanKiemTrung.NORMAL, VanKiemTrung.THIEN_KIEU })
                        {
                            int mode = md;
                            string cost = mode == VanKiemTrung.THIEN_KIEU ? $"{Fmt.Num(VanKiemTrungCards.ENTER_TKL)} Thiên Kiêu Lệnh" : $"{Fmt.Num(VanKiemTrungCards.ENTER_ENERGY)} Tinh Lực";
                            sh.Choice($"Vượt ải {VanKiemTrung.ModeName(mode)} ({cost})", () =>
                            {
                                var why = g.VktWhy(mode);
                                if (why != null) { Toast(why); return; }
                                CloseNpc(); g.EnterVkt(mode);
                            }, icon: "pho_ban", enabled: c.Lvl >= VanKiemTrungCards.ENTER_LVL);
                        }
                        // Nhiệm vụ ngày, tuần (gtask 85-88): nhận rồi mới đếm; đủ số lần thì trả ở đây
                        for (int ti = 0; ti < VanKiemTrungCards.TASKS.Length; ti++)
                        {
                            int i = ti; var t = VanKiemTrungCards.TASKS[i];
                            if (g.VktTaskDone(i)) { Say($"{t.Task}: đã trả {(VanKiemTrungCards.TaskWeekly(i) ? "tuần này" : "hôm nay")}."); continue; }
                            if (!g.VktTaskHeld(i)) { if (g.VktTaskWhy(i) == null) sh.Task(null).Gold("Nhận: " + t.Task, () => g.VktTaskTake(i)); continue; }
                            if (g.VktTaskClaimWhy(i) == null) sh.Task(null).Gold("Trả: " + t.Task, () => g.VktTaskClaim(i));
                            else Say($"{t.Task}: {Fmt.Num(g.VktTaskN(i))}/{Fmt.Num(t.Times)} lần.");
                        }
                        break;
                    // Nhạc Bất Quần (Hoa Sơn): đột phá cảnh giới Kinh mạch, ghép Ngân Nhân, mở bảng huyệt (HudKinhMach.cs)
                    case KinhMach.ROLE:
                        KmNpcBox(g, Say, Why);
                        break;
                    case TangKiem.ROLE:
                        Say(TangKiem.NPC_SAY);
                        Say($"Hôm nay đã vượt ải {Fmt.Num(g.TangKiemToday)}/{TangKiem.DAILY_MAX} lượt. {TangKiem.FREE_DAILY} lượt đầu miễn phí, từ lượt thứ {TangKiem.FREE_DAILY + 1} mỗi lượt nộp một Anh Hùng Thiếp (đang có {Fmt.Num(g.TicketCount())}, bán ở Ngự Các).");
                        sh.Task(g.Allies.Count == 0 ? "Đi một mình thì cổng sơn trang cười cho. Gõ \"pt\" ở ô chat, hoặc bấm nút dưới để gọi đồng đạo." : null)
                            .Gold(g.Allies.Count == 0 ? "Gọi đội đủ hệ phái" : "Đổi đội đủ hệ phái", () => g.Chat("pt"));
                        if (g.CanClaimSeven) sh.Task(null).Gold("Nhận thưởng vượt ải 7 lượt", () => g.ClaimSeven());
                        // Đổi điểm tích lũy lấy Bội 5x, 7x của lưu phái (GS_EnterTaskTalk_6; chữ server)
                        {
                            var boiRow = sh.Task($"Điểm tích lũy của ngươi hiện là {Fmt.Num(g.TkScore)} điểm. Xin hỏi muốn đổi phần thưởng nào?");
                            foreach (var bac0 in new[] { 5, 7 })
                            {
                                int bac = bac0; var bt = g.TkBoiTpl(bac);
                                boiRow.Gold($"{bt?.Name ?? (bac == 5 ? "Trang phục cấp 50" : "Trang phục cấp 70")}: {Fmt.Num(TangKiem.BoiCost(bac))} điểm", () =>
                                {
                                    var why = g.TkBoiWhy(bac); if (why != null) { npcSay = why; npcBad = true; npcRev = -1; return; }
                                    g.TkBoi(bac);
                                }, g.TkBoiWhy(bac) == null);
                            }
                        }
                        // Bốn mức: mức cao hơn cấp người chơi thì mờ; bấm mức chưa đủ điều kiện thì báo lý do
                        foreach (var tv in TangKiem.TIERS)
                        {
                            double t = tv;
                            sh.Choice(TangKiem.TierName(t), () =>
                            {
                                var why = g.TangKiemWhy(t);
                                if (why != null) { Toast(why); return; }
                                CloseNpc(); g.EnterTangKiem(t);
                            }, icon: "pho_ban", enabled: c.Lvl >= t);
                        }
                        break;
                    case Arena.ROLE:
                        Say(ArenaText.NPC_LORE);
                        sh.Svc(ArenaText.MENU, () => { CloseNpc(); Panels?.Open("arena"); });
                        break;
                    // Văn Sức (docs/thiet-ke/van-suc.md vòng C): Thiên Công Xảo Thủ Lưu Thi Anh mở tiệm Chiết Xung Xã và bảng cường hóa, nâng phẩm chất
                    case VanSuc.ROLE:
                        Say(VanSuc.NPC_SAY);
                        // Tiệm Chiết Xung Xã là thẻ riêng của bảng Văn Sức (vòng F1); quầy vẫn trong Shops.ALL
                        sh.Svc("Chiết Xung Xã", () => { CloseNpc(); VanSucPanel.WantTab(VanSucPanel.T_SHOP); Panels?.Open(VanSuc.PANEL); });
                        // Bảng Văn Sức (VanSucPanel, vòng D): thẻ Cường hóa gọi g.VsEnhance, thẻ Nâng phẩm chất gọi g.VsQuality
                        sh.Svc("Cường hóa, nâng phẩm chất", () => { CloseNpc(); Panels?.Open(VanSuc.PANEL); });
                        break;
                    // Võ Lâm Minh trưởng lão Bách Hiểu Sinh: một lần nhận chỉ dẫn Văn Sức từ cấp 90
                    case VanSuc.GUIDE_ROLE:
                        var vsWhy = g.VsGuideTaken || c.Lvl < VanSuc.REQ_LVL ? g.VsGuideWhy() : null;
                        if (vsWhy != null) { Say(VanSuc.GUIDE_SAY); Why(vsWhy); }
                        else sh.Task(VanSuc.GUIDE_SAY).Gold("Nhận chỉ dẫn Văn Sức", () => { var w = g.VsGuideWhy(); if (w != null) Toast(w); else g.VsGuide(); npcRev = -1; });
                        break;
                    case "doctor":
                        Say($"Đang có {Fmt.Num(Chars.PotTotal(c, "hp"))} bình sinh lực, {Fmt.Num(Chars.PotTotal(c, "mp"))} bình nội lực.");
                        sh.Svc("Mua thuốc", () => OpenShop("shop-doctor"));
                        break;
                    case "merchant":
                        Say(npcRao);
                        sh.Svc("Bán đồ", () => OpenShop("shop-merchant"));
                        break;
                    case "box":
                        Say(c.Lvl < BoxRules.LVL ? $"Tới cấp {Fmt.Num(BoxRules.LVL)} mới thuê được rương. Giờ có gì đâu mà gửi." : $"Rương đang dùng {Fmt.Num(g.BoxUsed)}/{Fmt.Num(g.BoxCap)} ô, tiền gửi {Fmt.Money(c.BoxMoney)}.");
                        sh.Svc("Mở rương", () => { CloseNpc(); Panels?.Open("box"); });
                        break;
                    case "rebirth":
                    {
                        // Trùng sinh và ngoại trang chuyển sinh (docs/thiet-ke/thoi-trang.md mục 15, vòng T6; ksgvn lib_reborn.lua): chọn hướng tu
                        // luyện (lần đầu miễn phí, đổi hướng tầng × 100 Xu), mỗi lần trùng sinh nhận bộ ngoại trang tầng min(n, 10), nhận lại 100 × tầng vàng
                        var rk = Economy.RebirthCost(c.Rebirth);
                        sh.Task($"Trùng sinh lần {Fmt.Num(c.Rebirth + 1)}: cần cấp {Fmt.Num(Economy.RebirthLevel(c.Rebirth))}, {Fmt.Money(rk.Money)}, {Fmt.Num(rk.LsT)} linh thạch, {Fmt.Num(rk.Core)} Lõi Luân Hồi. Về cấp {Fmt.Num(Economy.REBIRTH_START)}, giữ võ công, đồ, tiền, nhận 1 Tu Luyện Châu.")
                            .Gold("Trùng sinh", () => { if (!g.Rebirth()) { npcSay = "Chưa đủ điều kiện trùng sinh."; npcBad = true; npcRev = -1; } }, g.CanRebirth());
                        int csT = g.CsTang, csR = g.CsRoute;
                        Say(csR == 0 ? "Chưa chọn hướng tu luyện. Chọn rồi thì mỗi lần trùng sinh nhận một bộ ngoại trang chuyển sinh theo hướng."
                            : $"Đang tu hướng {ChuyenSinhTrang.RouteName(csR)}" + (csT > 0 ? $", bộ ngoại trang tầng {Fmt.Num(csT)}." : ", trùng sinh lần đầu sẽ nhận bộ tầng 1."));
                        foreach (var rr in ChuyenSinhTrang.ROUTES)
                        {
                            int r1 = rr; string rw = g.CsRouteWhy(r1);
                            string sub = (csR != 0 && csT >= 1 && csR != r1 ? $"Đổi hướng: {Fmt.Num(ChuyenSinhTrang.ChangeLsT(csT))} linh thạch. " : "") + ChuyenSinhTrang.RouteInfo(r1);
                            sh.Choice(ChuyenSinhTrang.RouteName(r1), () => { if (!g.CsChooseRoute(r1)) { npcSay = g.CsRouteWhy(r1); npcBad = true; npcRev = -1; } }, sub, csR == r1 ? null : rw);
                        }
                        if (csT >= 1 && csR != 0)
                        {
                            string cw = g.CsReceiveWhy();
                            sh.Task($"Mất bộ ngoại trang chuyển sinh thì nhận lại bộ tầng {Fmt.Num(csT)}: {Fmt.Money(TrangBiBo.Money(ChuyenSinhTrang.ReceiveVang(csT)))}.")
                                .Gold("Nhận lại ngoại trang", () => { if (!g.CsReceive()) { npcSay = g.CsReceiveWhy(); npcBad = true; npcRev = -1; } }, cw == null);
                        }
                        break;
                    }
                    case "smith":
                        sh.Svc("Sửa, cường hóa, phân giải", () => { CloseNpc(); Panels?.Open("shop-smith"); });
                        // Tách Văn Sức cấp 1, 2 (vòng F2; server: mục "Trang bị tách" của Chủ tiệm vũ khí), hiện khi hành trang có Văn Sức
                        if (c.Bag.Exists(VanSuc.Is)) sh.Svc("Tách Văn Sức", () => { CloseNpc(); VanSucPanel.WantTab(VanSucPanel.T_TACH); Panels?.Open(VanSuc.PANEL); });
                        // Tách trang bị Linh Đồ lấy Linh Thiết (equip_recycle.txt nhóm 1 tới 5; HudBaPheHd.cs)
                        LdSmithBox(g);
                        sh.Svc("Sửa hết đồ đang mặc", () => g.RepairAll());
                        // Mạc Tam (Tương Dương): nâng trang sức Thái Hư (HudThaiHu.cs)
                        if (n.Name == ThaiHu.MO_TAM_NAME && n.Map == ThaiHu.MO_TAM_TOWN) ThuMoRows(g, Say);
                        break;
                    case "xaphu":
                        Say("Muốn đi đâu cứ nói. Ngựa nhớ đường, lão chỉ ngồi cho oai.");
                        sh.Svc("Thần hành, xem bản đồ", () => { CloseNpc(); Panels?.Open("map"); });
                        break;
                    case "bounty":
                        // Bộ đầu Biện Kinh nhận người mang điểm PK đầu thú (luật PK JX2, GiangHo.PK_JAIL_NPC)
                        if (n.Id == GiangHo.PK_JAIL_NPC && g.GhOn && (g.PkPts >= 1 || g.PkJail > 0))
                        {
                            if (g.PkJail > 0) Say($"Ngồi yên đó. Còn {Fmt.Num(System.Math.Ceiling(g.PkJail / 60))} phút nữa mới mãn hạn. Cơm trưa có rau, tối cũng rau đó.");
                            else sh.Task($"Ngươi mang {Fmt.Num(System.Math.Floor(g.PkPts))} điểm PK. Đầu thú thì ngồi đại lao {Fmt.Num(System.Math.Ceiling(g.PkPts) * GiangHo.PK_JAIL_S / 60)} phút, ra là sạch tội. Chiếu nằm tự mang.")
                                .Gold("Đầu thú, vào đại lao", () => { if (!g.PkSurrender()) Toast(g.PkSurrenderWhy() ?? "Chưa đầu thú được."); npcRev = -1; });
                        }
                        // Không giới hạn số lần mỗi ngày (26/12/2026); lần bội của BOUNTY_BIG phải hạ nhiều quái hơn, thưởng thêm bạc
                        var today = $"Hôm nay đã trả {Fmt.Num(g.BountyToday())} lần truy nã quái. Cứ {Fmt.Num(Economy.BOUNTY_BIG)} lần thì có một lệnh lớn, hạ nhiều quái hơn và thưởng thêm bạc.";
                        if (!c.Bounty.On)
                        {
                            if (g.BountyWhy() != null) { Say(today); Why(g.BountyWhy()); }
                            else sh.Task(today).Gold("Nhận truy nã quái", () => { if (!g.AcceptBounty()) Toast("Chưa có lệnh truy nã quái nào hợp sức ngươi."); });
                        }
                        else if (c.Bounty.N >= c.Bounty.Need) sh.Task(today).Gold("Trả truy nã quái", () => g.TurnInBounty());
                        else { Say(today); Say($"Đang truy nã quái {World.MOBS[c.Bounty.Mob]?.Name}: {Fmt.Num(c.Bounty.N)}/{Fmt.Num(c.Bounty.Need)}."); }
                        // Truy nã sát thủ (thứ Hai tới thứ Năm, 20 tới 24 giờ; HudMatThat.cs)
                        StKillerBox(g, Say, Why);
                        if (c.Bounty.On) { var br = g.BountyReward(); Say($"Thưởng truy nã quái: {Fmt.Num(br.Xp)} kinh nghiệm, {Fmt.Money(br.Money)}, {Fmt.Num(br.Iron)} tinh thiết, {Fmt.Num(br.LsK)} linh thạch khóa" + (br.LsT > 0 ? $", {Fmt.Num(br.LsT)} linh thạch" : "") + (br.Fame > 0 ? $", {Fmt.Num(br.Fame)} danh vọng" : "") + (br.TuVi > 0 ? $", {Fmt.Num(br.TuVi)} điểm luyện, {Fmt.Num(br.TieuY)} Điểm Tiếu Y, {Fmt.Num(br.Boxes)} {ItemLooks.Goods(SuKienThang.HOP)?.Name}" : "") + (br.Tq > 0 ? $", {Fmt.Num(br.Tq)} {ItemLooks.Goods(TuiQua.ID)?.Name}" : "") + "."); }
                        break;
                }
            }
        }

        /// <summary>Số hệ phái mỗi trang ở bảng bái sư của sứ giả môn phái (đầy lưới hai cột ba hàng, npc.md mục 3.2); trang đang xem</summary>
        const int SECT_PAGE = 6; int sectPage;
        /// <summary>
        /// Hàng chuyển trang của bảng bái sư (mức 3): nút trang trước, trang sau là ấn truoc, sau cỡ 40 trong vùng chạm 56 (npc.md mục 3.2),
        /// giữa là "Trang 1/4" cỡ 16; hết trang thì mờ 30%. Đơn vị tờ như tấm
        /// </summary>
        VisualElement SectPager(int pages)
        {
            var r = new VisualElement(); r.style.flexDirection = FlexDirection.Row; r.style.justifyContent = Justify.Center; r.style.alignItems = Align.Center; r.style.height = 56;
            VisualElement Arrow(string art, int step, string tip)
            {
                bool on = sectPage + step >= 0 && sectPage + step < pages;
                var hit = new VisualElement { pickingMode = on ? PickingMode.Position : PickingMode.Ignore, tooltip = tip };
                hit.style.width = hit.style.height = 56; hit.style.flexShrink = 0; hit.style.alignItems = Align.Center; hit.style.justifyContent = Justify.Center;
                hit.Add(UiIcons.Seal(art, 40));
                if (on) hit.AddManipulator(new Clickable(() => { sectPage += step; npcRev = -1; }));
                else hit.style.opacity = NpcSheet.Op(0.3f);
                return hit;
            }
            r.Add(Arrow("truoc", -1, "Trang trước"));
            var l = Ui.Lbl($"Trang {Fmt.Num(sectPage + 1)}/{Fmt.Num(pages)}", 16, "#efe6d4", true); l.style.marginLeft = l.style.marginRight = 18; r.Add(l);
            r.Add(Arrow("sau", 1, "Trang sau"));
            return r;
        }

        /// <summary>
        /// Phần việc sư môn trong tấm sứ giả: lời giao theo phái cùng hàng với nút trả, nút bỏ việc (bấm hai lần mới bỏ) đứng dưới nút
        /// chính; tiến độ, thưởng, chuỗi của vòng, số việc còn lại hôm nay và điểm sư môn là dòng tin
        /// </summary>
        void SectTaskBox(Game g)
        {
            var sh = npcSheet;
            if (!g.SectTaskOpen) { sh.Info("Việc sư môn chỉ giao cho đệ tử đã nhập môn. Tới cấp 10 thì bái sư đi, người ngoài mà sai vặt thì ta phải trả công."); return; }
            var s = g.Sumon; var t = g.SectTaskNow; double left = g.SectTaskLeft;
            if (t == null)
            {
                sectDrop = false;
                if (left > 0) sh.Task("Sư môn đang cần người. Nhận thì làm cho trọn, bỏ dở là chuỗi công của vòng tính lại từ đầu, còn ta tính lại lòng tin.").Gold("Nhận việc sư môn", () => g.AcceptSectTask());
                else sh.Info("Hôm nay làm hết việc của cả môn phái rồi, sư huynh sư đệ ngồi chơi cả lũ. Nghỉ đi, mai quay lại.");
            }
            else
            {
                var r = g.SectTaskReward(); string rw = $"{Fmt.Num(r.Xp)} kinh nghiệm, {Fmt.Money(r.Money)}, {Fmt.Num(r.Pts)} điểm sư môn" + (r.TuVi > 0 ? $", {Fmt.Num(r.TuVi)} điểm luyện" : "") + (r.LsT > 0 ? $", {Fmt.Num(r.LsT)} linh thạch" : "") + (r.Round ? " (đã gồm thưởng khép vòng)" : "");
                var row = sh.Task(g.SectTaskSay());
                if (g.SectTaskReady) row.Gold("Trả việc sư môn", () => g.TurnInSectTask());
                row.Drop(sectDrop ? "Bấm lần nữa để bỏ việc (chuỗi về 0)" : "Bỏ việc đang làm", () => { if (sectDrop) { sectDrop = false; g.AbandonSectTask(); } else { sectDrop = true; npcRev = -1; } });
                if (!g.SectTaskReady) sh.Info($"Đang làm: {g.SectTaskLabel()}" + (t.Need > 1 ? $", {Fmt.Num(t.N)}/{Fmt.Num(t.Need)}." : "."));
                sh.Info("Thưởng: " + rw + ".");
            }
            sh.Info($"Vòng này: {Fmt.Num(s.Streak)}/{Fmt.Num(Economy.SUMON_ROUND)} việc liên tiếp. Hôm nay còn {Fmt.Num(left)}/{Fmt.Num(Economy.SUMON_DAILY)} việc. Điểm sư môn: {Fmt.Num(s.Pts)}.");
        }
        bool sectDrop;

        /* ---------- Sự kiện ---------- */
        public void OnEvent(GameEvent e)
        {
            switch (e)
            {
                case LogEvent l: Line(l.Text, l.Tone ?? "info"); break;
                case LootEvent l when l.Kind == "item": Line($"Nhặt được {l.Text}.", "loot", Fmt.QColor(l.Q)); break;
                case MapEvent m: { var d = World.MAP[m.Id]; if (d != null) Show(d.Name, d.Town == true ? "" : $"Cấp {Fmt.Num(d.Min)} đến {Fmt.Num(d.Max)}"); CloseNpc(); break; }
                case LevelEvent l: Show($"Cấp {Fmt.Num(l.Lvl)}", "Thăng cấp"); break;
                case RebirthEvent r: Show($"Trùng sinh lần {Fmt.Num(r.N)}", "Đi lại con đường cũ bằng đôi chân mới"); break;
                case DanhHieuEvent dh: DhNote(dh); break;
                case BossEvent b: Line($"{b.Name} đã xuất hiện.", "bad"); break;
                // Tụ khí đầy: chỉ báo khi người chơi tự vận, auto không hiện chữ
                case QiEvent q when q.Full && app != null && !app.B.On: Toast("Tràng hạt đã sáng đủ, ra quyền thôi."); break;
                // Cỡ chữ nổi (chủ dự án 26/12 và 29/12/2026): độc 17, thường 21, chí mạng 28, hồi máu 19, né, kháng, chặn 26, tên tầng chiêu 18.
                // Hồi máu, né không mang id nên tìm mục tiêu theo vị trí
                // Né, Kháng, Chặn to hơn số sát thương (26), in đậm, đỏ, viền trắng (chủ dự án 29/12/2026)
                case ResistEvent r: Float(r.Id, r.X, r.Y, r.Block ? "Chặn" : "Kháng", ALERT_COL, ALERT_SIZE, ST_ALERT); break;
                case SkillUpEvent su: Float(su.Id, su.X, su.Y, su.Name, "#ffd75a", 18); break;
                // Số sát thương to thêm 2 điểm ảnh (độc 17, thường 21, chí mạng 28), chí mạng vàng tươi (chủ dự án 29/12/2026)
                case DmgEvent d: Float(d.Id, d.X, d.Y, Fmt.Dmg(d.V), d.ToPlayer ? "#ff7a66" : d.Dot == true ? "#b9e86e" : d.Crit ? "#ffee00" : "#fff6e2", d.Dot == true ? 17 : d.Crit ? 28 : 21); break;
                case HealEvent h: Float(double.NaN, h.X, h.Y, "+" + Fmt.Dmg(h.V), "#8fe89a", 19); break;
                // Kinh nghiệm thưởng (ăn sự kiện, trả nhiệm vụ, truy nã, đưa thư, sư môn): xanh lá, đậm, viền đen, nổi lên như số sát thương
                case XpEvent xe: Float(app?.G?.Player?.Id ?? double.NaN, xe.X, xe.Y, "Kinh nghiệm " + Fmt.Num(xe.V), "#7dff3c", XP_SIZE, ST_BOLD); break;
                case MissEvent m: Float(double.NaN, m.X, m.Y, "Né", ALERT_COL, ALERT_SIZE, ST_ALERT); break;
            }
        }

        void Show(string a, string b) { banner.text = a; bannerSub.text = b; bannerBox.style.display = DisplayStyle.Flex; bannerT = 2.2f; }

        // Lên trên cùng: bảng sát lề đưa lớp bảng lên trên HUD (PanelHost.Layout), lời nhắc vẫn phải nổi trên bảng
        public void Toast(string t) { toast.text = t; toast.style.display = DisplayStyle.Flex; toastT = 2.2f; toast.BringToFront(); }

        static readonly Dictionary<string, string> TONE = new Dictionary<string, string>
        { ["good"] = "#8fe89a", ["bad"] = "#ff8a7a", ["info"] = "#e8dcc8", ["bot"] = "#9fd0ff", ["quest"] = "#ffd977", ["chat"] = "#9ff0c4", ["chat-me"] = "#ffffff",
          // Kênh giang hồ 100 bot: Thế giới vàng, Rao bán lam, thông báo hệ thống cam
          ["tg"] = "#f3d27a", ["rb"] = "#8fd3ff", ["ht"] = "#ffa86b", ["ln"] = "#eee8dc", ["mat"] = "#f0a8f5",
          // Kênh chiến trường (Game.ChienTruong.Talk.cs): kênh chung của trận cam nhạt, kênh phe tím nhạt
          ["ct"] = "#ffc49a", ["phe"] = "#cdc4ff" };

        /* ---------- Lớp phủ chữ trên thế giới ---------- */
        // Tên trên đầu kiểu game kiếm hiệp trên điện thoại (chủ dự án so với VL2 ngày 18/12/2026): chữ đậm viền tối, thanh máu xanh ngay dưới
        // tên luôn hiện với người chơi và quái, máu dưới 30% thì vàng cam. Người chơi và bot giang hồ: tên theo màu chế độ PK (PkPanel.Col:
        // Luyện công xanh lá, Chiến đấu 1, 2, 3 vàng, tím, lam, Đồ sát đỏ, Tân Thủ trắng), thanh máu theo màu chế độ khi không Luyện công,
        // điểm PK từ GiangHo.PK_RED thì thanh máu đỏ (chủ dự án 24/12/2026)
        const string BAR_OK = "#3fd23a", BAR_LOW = "#f0a020", NAME_PC = "#f6f2e8", NAME_RED = "#ff5a4a";
        /// <summary>Đỉnh đầu khi ngồi thiền so với lúc đứng (ước lượng theo động tác 打坐, soi hình rồi chỉnh)</summary>
        const float SIT_HEAD = 0.62f;
        /// <summary>Màu thanh tọa thiền (vàng kim, khác thanh máu)</summary>
        const string BAR_MED = "#e8b838";
        /// <summary>Tên chủ sạp ủy thác (không online): xám nhạt</summary>
        const string NAME_OFF = "#c9c2b2";
        sealed class Tag { public VisualElement El; public Label Name; public VisualElement Bar, Fill, Med, MedFill; public Label MedTxt; public string LastName, LastMed; public DhKhung Dh; }
        /// <summary>
        /// Cỡ chữ nhãn tên trên đầu (người chơi, bot, NPC, quái): cỡ chữ HUD 13 nhân FONT_K, bớt 2 trên máy tính, 1 trên màn cảm ứng
        /// (chủ dự án 25/12/2026)
        /// </summary>
        static float TagFont => Mathf.Round(13 * FONT_K) - (Quality.Touch ? 1 : 2);
        /// <summary>Thanh máu dưới tên: cao và cách tên bao nhiêu điểm ảnh panel (chữ nổi tính chỗ đứng theo hai số này)</summary>
        const float TAG_BAR_H = 6, TAG_BAR_GAP = 2;
        /// <summary>Bề rộng thẻ tên (canh giữa theo điểm đặt): đủ cho khung danh hiệu rộng nhất ở cỡ DH_FS (167 điểm)</summary>
        const float TAG_W = 200;
        /// <summary>Danh hiệu trên đầu (docs/thiet-ke/giao-dien/danh-hieu.md mục 3): chữ cỡ DH_FS, đáy khung cách đỉnh chữ của tên DH_GAP điểm</summary>
        const float DH_FS = 14, DH_GAP = 3;
        readonly List<Tag> tags = new List<Tag>(); int tagN;

        /// <summary>
        /// Chữ nổi (sát thương, hồi máu, né, kháng, tên tầng chiêu). A là mục tiêu tìm được lúc nhận sự kiện; điểm xuất phát W và độ nâng
        /// Lift tính ở khung vẽ đầu tiên (Set) theo đúng chỗ nhãn tên của A, rồi bay lên, mờ dần như cũ
        /// </summary>
        sealed class Floater { public Label L; public Vector3 W; public float T; public Actor A; public double X, Y; public float Jit, Lift; public int Size; public bool Set; }
        readonly List<Floater> floats = new List<Floater>(); readonly Stack<Floater> spare = new Stack<Floater>();
        /// <summary>Hộp chữ nổi rộng bao nhiêu điểm ảnh panel (số chí mạng hàng triệu cỡ 26 vẫn lọt), canh giữa theo điểm xuất phát</summary>
        const float FLOAT_W = 160;
        /// <summary>
        /// Chữ nổi bắt đầu ngay trên tên mục tiêu (chủ dự án 26/12/2026, thay cho giữa người, "cách 3-5px"): đáy chữ số cách đỉnh chữ của tên
        /// FLOAT_GAP điểm ảnh panel. Đỉnh chữ của tên lấy ở NAME_TOP lần cỡ chữ trên đường chân chữ: chữ hoa, chữ có đuôi của Oswald cao 0,81,
        /// chữ thường có một dấu 0,84 đến 0,89; chữ có dấu chồng như "ỗ" vươn tới 1,01 nên khung đầu sát hơn chừng 2 điểm ảnh, rồi số bay lên
        /// ngay. Đo ảnh DevShot -lk-dmg: khung đầu trống chừng 4 điểm ảnh panel tới đỉnh chữ hoa (1600×900 là 3 đến 5 điểm ảnh màn hình)
        /// </summary>
        const float FLOAT_GAP = 3, NAME_TOP = 0.85f;

        /// <summary>Chữ Né, Kháng, Chặn: cỡ, màu (chủ dự án 29/12/2026: to hơn số sát thương, đỏ, đậm, viền trắng)</summary>
        const int ALERT_SIZE = 26; const string ALERT_COL = "#ff3030";
        /// <summary>Kiểu chữ nổi: thường (viền đen mảnh), cảnh báo (đậm, viền trắng dày), đậm (viền đen dày); cỡ chữ kinh nghiệm thưởng</summary>
        const int ST_PLAIN = 0, ST_ALERT = 1, ST_BOLD = 2, XP_SIZE = 24;

        void Float(double id, double x, double y, string text, string col, int size, int style = ST_PLAIN)
        {
            if (floats.Count > 80) return;
            var f = spare.Count > 0 ? spare.Pop() : new Floater { L = NewFloatLabel() };
            f.L.text = text; f.L.style.color = C(col); f.L.style.fontSize = size; f.L.style.display = DisplayStyle.Flex;
            // Nhãn dùng lại từ kho: chữ cảnh báo in đậm, viền trắng dày; chữ khác trả về viền đen mảnh như lúc tạo
            f.L.style.unityFontStyleAndWeight = style != ST_PLAIN ? FontStyle.Bold : FontStyle.Normal;
            f.L.style.unityTextOutlineColor = style == ST_ALERT ? Color.white : Color.black; f.L.style.unityTextOutlineWidth = style != ST_PLAIN ? 0.3f : 0.15f;
            f.A = app.G != null ? FloatTarget(app.G, id, x, y) : null; f.X = x; f.Y = y; f.Size = size; f.Set = false;
            f.Jit = UnityEngine.Random.Range(-0.15f, 0.15f); f.T = 0;
            floats.Add(f);
        }

        Label NewFloatLabel()
        {
            var l = Lbl("", 16, null, true); Abs(l, 0, 0); l.style.width = FLOAT_W; l.style.unityTextAlign = TextAnchor.MiddleCenter;
            l.style.unityTextOutlineColor = Color.black; l.style.unityTextOutlineWidth = 0.15f; l.style.whiteSpace = WhiteSpace.NoWrap;
            // Đặt theo đáy hộp chữ: top là đáy, chữ mọc lên trên
            l.style.translate = new Translate(0, Length.Percent(-100));
            overlay.Add(l); return l;
        }

        /// <summary>
        /// Mục tiêu của chữ nổi: theo id khi sự kiện có (sát thương, kháng, tầng chiêu), không thì người hay quái đứng gần (x, y) nhất trong
        /// 0,8 ô (hồi máu, né mang đúng tọa độ của mục tiêu lúc sim bắn sự kiện). Không thấy thì null
        /// </summary>
        static Actor FloatTarget(Game g, double id, double x, double y)
        {
            bool byId = !double.IsNaN(id); Actor best = null; double bd = 0.64;
            bool Pick(Actor a)
            {
                if (a == null) return false;
                if (byId) { if (a.Id == id) { best = a; return true; } return false; }
                double dx = a.X - x, dy = a.Y - y, d = dx * dx + dy * dy; if (d < bd) { bd = d; best = a; }
                return false;
            }
            if (Pick(g.Player)) return best;
            foreach (var a in g.Allies) if (Pick(a)) return best;
            foreach (var a in g.Mobs) if (Pick(a)) return best;
            foreach (var a in g.Pcs) if (Pick(a)) return best;
            foreach (var a in g.Pets) if (Pick(a)) return best;
            return best;
        }

        /// <summary>Độ cao điểm đặt nhãn tên (đáy nhãn) của a trên đầu, cùng công thức cho nhãn và chữ nổi: người chơi cưỡi thì nâng theo Hero3D.RIDE_HEAD</summary>
        float HeadZ(Game g, Actor a)
        {
            // Ngồi thiền (người chơi tọa thiền, người chơi ảo ngồi): đầu thấp còn chừng SIT_HEAD chiều cao lúc đứng, nhãn hạ theo cho khỏi lơ lửng
            if (a == g.Player) return app.View.HeroIs3D ? Crowd3D.Head(1f) * (g.Meditating && !g.Riding ? SIT_HEAD : 1) + (g.Riding ? Hero3D.RIDE_HEAD * Hero3D.HEIGHT_UP * Iso.UP : 0) : 0.9f * WorldView.SizeOf(a) + 0.08f;
            if (a.Kind == "ally" || a.Kind == "pc" || g.IsDuelFoe(a)) return app.View.HeroIs3D ? Crowd3D.Head(1f) * (a.Kind == "pc" && g.PcSitting(a) ? SIT_HEAD : 1) : app.View.MobHeadZ(a);
            return app.View.MobHeadZ(a);
        }

        /// <summary>Nhãn tên của a như Overlay dựng: 0 không có nhãn (thú nuôi), 1 chỉ tên, 2 tên và thanh máu</summary>
        static int TagKind(Game g, Actor a)
        {
            if (a == g.Player || a.Kind == "ally") return 2;
            if (a.Kind == "pet") return 0;
            if (a.Kind == "pc") return g.PcHostile(a) || a.Hp < a.St.HpMax || PkBar(g.PcPkMode(a), g.PcNewbie(a), g.PcPkPts(a)) != null ? 2 : 1;
            return g.WbIsBox(a) || g.BsmIsChest(a) || g.HkIsBox(a) || g.YvIsNpc(a) ? 1 : 2;
        }

        /// <summary>
        /// Điểm xuất phát của chữ nổi, tính một lần ở khung vẽ đầu: W là đáy nhãn tên của mục tiêu (cùng điểm PutTag dùng), Lift là khoảng
        /// từ đó lên tới đáy hộp chữ nổi, theo điểm ảnh panel. Khung dòng của font (Ui.LINE_UP, Ui.LINE_DOWN) cho biết đỉnh chữ của tên nằm
        /// dưới mép trên nhãn bao nhiêu và chân chữ số nằm trên đáy hộp chữ nổi bao nhiêu. Mục tiêu đã gục (nhãn vừa tắt) vẫn tính như còn
        /// nhãn để số cuối không tụt xuống; không có nhãn thì chữ số đứng ngay trên đầu
        /// </summary>
        void StartFloat(Game g, Floater f, float al)
        {
            f.Set = true; int kind; float z; double x = f.X, y = f.Y;
            if (f.A != null) { var p = WorldView.PosOf(f.A, al); x = p.x; y = p.y; z = HeadZ(g, f.A); kind = TagKind(g, f.A); }
            else { z = app.View.HeroIs3D ? Crowd3D.Head(1f) : 0.9f; kind = 2; }
            f.W = Iso.W(x, y, z) + new Vector3(f.Jit, 0, 0);
            float nameTop = 0;
            if (kind > 0) nameTop = (Ui.LINE_UP + Ui.LINE_DOWN) * TagFont + (kind == 2 ? TAG_BAR_H + TAG_BAR_GAP : 0) - (Ui.LINE_UP - NAME_TOP) * TagFont;
            // Có danh hiệu thì số bắt đầu trên đỉnh khung, không đè lên danh hiệu
            if (kind > 0 && f.A != null && g.TitleOf(f.A, out int dhId, out _)) nameTop += DhH(dhId) + DH_GAP;
            f.Lift = nameTop + FLOAT_GAP - Ui.LINE_DOWN * f.Size;
        }

        Tag GetTag()
        {
            if (tagN == tags.Count)
            {
                var t = new Tag { El = new VisualElement { pickingMode = PickingMode.Ignore } };
                Abs(t.El, 0, 0); t.El.style.width = TAG_W; t.El.style.alignItems = Align.Center;
                t.Name = Lbl("", 13, "#f0e6d0", true); t.Name.style.unityTextAlign = TextAnchor.MiddleCenter; t.Name.style.whiteSpace = WhiteSpace.NoWrap;
                t.Name.style.fontSize = TagFont;
                t.Name.style.unityTextOutlineWidth = 0.22f;
                t.Bar = new VisualElement { pickingMode = PickingMode.Ignore }; t.Bar.style.width = 66; t.Bar.style.height = TAG_BAR_H; t.Bar.style.backgroundColor = C("#000000", 0.7f); t.Bar.style.marginTop = TAG_BAR_GAP;
                t.Bar.style.borderLeftWidth = t.Bar.style.borderRightWidth = t.Bar.style.borderTopWidth = t.Bar.style.borderBottomWidth = 1;
                t.Bar.style.borderLeftColor = t.Bar.style.borderRightColor = t.Bar.style.borderTopColor = t.Bar.style.borderBottomColor = C("#000000", 0.85f);
                t.Fill = new VisualElement { pickingMode = PickingMode.Ignore }; t.Fill.style.height = Length.Percent(100); t.Fill.style.backgroundColor = C(BAR_OK);
                t.Bar.Add(t.Fill); t.El.Add(t.Name); t.El.Add(t.Bar); overlay.Add(t.El); tags.Add(t);
            }
            // Thẻ dùng lại giữa các nhân vật: ẩn thanh tọa thiền, khung danh hiệu của người trước
            var r = tags[tagN++]; r.El.style.display = DisplayStyle.Flex; if (r.Med != null) r.Med.style.display = DisplayStyle.None; if (r.Dh != null) r.Dh.style.display = DisplayStyle.None; return r;
        }

        void Place(VisualElement e, Vector3 world, float halfW)
        {
            var p = WorldToPanel(world);
            e.style.left = p.x - halfW; e.style.top = p.y;
        }

        /// <summary>
        /// Điểm thế giới ra tọa độ panel. HUD vẽ vào texture (DevShot, FakeScreen) thì lật trục y theo cỡ texture: CameraTransformWorldToPanel
        /// lật theo Screen.height, mà Editor nền có màn hình nhỏ hơn texture, nên nhãn tên, chữ nổi trong ảnh chụp từng lệch cả khối lên trên
        /// </summary>
        Vector2 WorldToPanel(Vector3 world)
        {
            var cam = app.View.Cam;
            if (FakeScreen.y <= 0) return RuntimePanelUtils.CameraTransformWorldToPanel(root.panel, world, cam);
            var s = cam.WorldToScreenPoint(world);
            return RuntimePanelUtils.ScreenToPanel(root.panel, new Vector2(s.x, FakeScreen.y - s.y));
        }

        /// <summary>barCol khác null thì thanh máu tô màu đó (chế độ PK), không đổi sang vàng cam khi máu thấp</summary>
        /// <summary>Nhãn tên trên đầu: chữ viền tối, không hộp nền (chủ dự án 25/12/2026 bỏ nền tối của tên bot giang hồ); thanh máu nếu bar</summary>
        Tag PutTag(Vector3 world, string name, string col, double hp, double max, bool bar, string barCol = null)
        {
            var t = GetTag();
            if (t.LastName != name) { t.Name.text = name; t.LastName = name; }
            t.Name.style.color = C(col);
            t.Bar.style.display = bar ? DisplayStyle.Flex : DisplayStyle.None;
            if (bar)
            {
                float k = Mathf.Clamp01((float)(hp / Math.Max(1, max)));
                t.Fill.style.width = Length.Percent(k * 100); t.Fill.style.backgroundColor = C(barCol ?? (k < 0.3f ? BAR_LOW : BAR_OK));
            }
            Place(t.El, world, TAG_W / 2);
            t.El.style.translate = new Translate(0, Length.Percent(-100));
            // Nhãn rơi vào sau cột menu hay bảng theo dõi nhiệm vụ thì ẩn: hai khối đó nền trong mờ, chữ phía sau hiện xuyên qua
            float px = t.El.style.left.value.value + TAG_W / 2, py = t.El.style.top.value.value;
            if (Behind(colBox, px, py) || Behind(questBox, px, py)) t.El.style.display = DisplayStyle.None;
            return t;
        }

        /// <summary>Cao của khung danh hiệu id trên đầu (điểm panel)</summary>
        static float DhH(int id) => (float)(DanhHieu.FRAMES[id].H * DH_FS / DanhHieu.FRAME_FS);

        /// <summary>
        /// Khung danh hiệu đang đeo của a ở đầu thẻ t, trên tên (docs/thiet-ke/giao-dien/danh-hieu.md mục 3). Hộp dòng của tên đã chừa khoảng
        /// (Ui.LINE_UP − NAME_TOP) lần cỡ chữ trên đỉnh chữ, nên lề dưới khung trừ phần đó. Khung chỉ đổi tranh, chữ khi danh hiệu, cấp đổi
        /// (DhKhung.Set). Trả độ cao khung cộng khoảng cách, 0 khi không đeo, để bảng hiệu, bong bóng nhấc lên theo
        /// </summary>
        float DhTag(Game g, Tag t, Actor a)
        {
            if (!g.TitleOf(a, out int id, out int lv)) return 0;
            if (t.Dh == null) { t.Dh = new DhKhung(); t.Dh.style.marginBottom = DH_GAP - (Ui.LINE_UP - NAME_TOP) * TagFont; t.El.Insert(0, t.Dh); }
            if (t.Dh.style.display != DisplayStyle.Flex) t.Dh.style.display = DisplayStyle.Flex;
            t.Dh.Set(id, lv, DH_FS);
            return DhH(id) + DH_GAP;
        }

        /// <summary>
        /// Thanh tọa thiền dưới thanh máu trong thẻ tên của nhân vật (chủ dự án 30/12/2026): thanh vàng rộng hơn thanh máu theo phần đã tích của
        /// cấp đang luyện (Game.MedProgress), dòng chữ thứ đang luyện và phần trăm bên dưới. Dựng lần đầu cần tới, thẻ dùng lại thì GetTag ẩn đi
        /// </summary>
        void MedTag(Tag t, string what, double k)
        {
            if (t.Med == null)
            {
                t.Med = new VisualElement { pickingMode = PickingMode.Ignore }; t.Med.style.alignItems = Align.Center; t.Med.style.marginTop = TAG_BAR_GAP + 1;
                var bar = new VisualElement { pickingMode = PickingMode.Ignore }; bar.style.width = 96; bar.style.height = TAG_BAR_H; bar.style.backgroundColor = C("#000000", 0.7f);
                bar.style.borderLeftWidth = bar.style.borderRightWidth = bar.style.borderTopWidth = bar.style.borderBottomWidth = 1;
                bar.style.borderLeftColor = bar.style.borderRightColor = bar.style.borderTopColor = bar.style.borderBottomColor = C("#5a4210", 0.95f);
                t.MedFill = new VisualElement { pickingMode = PickingMode.Ignore }; t.MedFill.style.height = Length.Percent(100); t.MedFill.style.backgroundColor = C(BAR_MED);
                bar.Add(t.MedFill); t.Med.Add(bar);
                t.MedTxt = Lbl("", 11, "#ffe9a8", true); t.MedTxt.style.unityTextAlign = TextAnchor.MiddleCenter; t.MedTxt.style.whiteSpace = WhiteSpace.NoWrap;
                t.MedTxt.style.fontSize = Mathf.Max(10, TagFont - 2); t.MedTxt.style.unityTextOutlineWidth = 0.22f; t.MedTxt.style.marginTop = 1;
                t.Med.Add(t.MedTxt); t.El.Add(t.Med);
            }
            t.Med.style.display = DisplayStyle.Flex;
            float f = Mathf.Clamp01((float)k); t.MedFill.style.width = Length.Percent(f * 100);
            string s = "Tọa thiền: " + what + " · " + Mathf.FloorToInt(f * 100) + "%";
            if (t.LastMed != s) { t.MedTxt.text = s; t.LastMed = s; }
        }

        /// <summary>Màu thanh máu theo PK: điểm PK từ PK_RED thì đỏ; Chiến đấu, Đồ sát thì màu chế độ; Luyện công, Tân Thủ thì null (xanh mặc định)</summary>
        static string PkBar(string mode, bool newbie, double pts) => pts >= GiangHo.PK_RED ? NAME_RED : newbie || mode == null || mode == "luyen" ? null : PkPanel.Col(mode);

        static bool Behind(VisualElement box, float x, float y)
        {
            if (box == null || box.resolvedStyle.display == DisplayStyle.None || box.resolvedStyle.visibility == Visibility.Hidden) return false;
            var r = box.worldBound; return x > r.xMin - 60 && x < r.xMax + 60 && y > r.yMin && y < r.yMax + 34;
        }

        /* ---------- Bong bóng chat trên đầu (kênh Lân cận, giang hồ 100 bot) ---------- */
        sealed class Bubble { public VisualElement El; public Label L; public string Last; }
        readonly List<Bubble> bubs = new List<Bubble>(); int bubN;
        readonly List<Bubble> signs = new List<Bubble>(); int signN;
        /// <summary>Cao của bảng hiệu sạp (điểm ảnh panel): bong bóng chat của chủ sạp đẩy lên chừng này để không đè bảng hiệu</summary>
        const float SIGN_H = 24;

        /// <summary>
        /// Bảng hiệu sạp trên đầu chủ sạp theo JX2 (ui/bf048072: dải quảng cáo ghép trái, giữa, phải, chữ vàng 255,255,120 viền đen): dải nền
        /// gỗ sẫm viền vàng nằm ngay trên nhãn tên. Ba mảnh tranh gốc (\Spr\第三版\b摆摊\) chưa có trong dữ liệu đã giải nên dựng bằng nền, viền
        /// </summary>
        void PutSign(Vector3 head, string text, float lift = 0)
        {
            if (signN == signs.Count)
            {
                var b = new Bubble { El = new VisualElement { pickingMode = PickingMode.Ignore } };
                Abs(b.El, 0, 0); b.El.style.backgroundColor = C("#2a1408", 0.93f);
                b.El.style.borderLeftWidth = b.El.style.borderRightWidth = b.El.style.borderTopWidth = b.El.style.borderBottomWidth = 1;
                b.El.style.borderLeftColor = b.El.style.borderRightColor = b.El.style.borderTopColor = b.El.style.borderBottomColor = C("#d8b25a");
                b.El.style.borderTopLeftRadius = b.El.style.borderTopRightRadius = b.El.style.borderBottomLeftRadius = b.El.style.borderBottomRightRadius = 3;
                b.El.style.paddingLeft = b.El.style.paddingRight = 8; b.El.style.paddingTop = b.El.style.paddingBottom = 1;
                b.L = Lbl("", 12, "#ffff78", true); b.L.style.whiteSpace = WhiteSpace.NoWrap; b.L.style.unityTextAlign = TextAnchor.MiddleCenter;
                b.L.style.unityTextOutlineColor = Color.black; b.L.style.unityTextOutlineWidth = 0.2f;
                b.El.Add(b.L); overlay.Add(b.El); signs.Add(b);
            }
            var r = signs[signN++]; r.El.style.display = DisplayStyle.Flex;
            if (r.Last != text) { r.Last = text; r.L.text = text; }
            Place(r.El, head, 0);
            // Ngay trên nhãn tên (một dòng chữ cộng thanh máu)
            r.El.style.translate = new Translate(Length.Percent(-50), Length.Percent(-100));
            r.El.style.top = r.El.style.top.value.value - 22 - lift;
        }

        /// <summary>Bong bóng chữ trên nhãn tên ở điểm thế giới head (chữ có biểu cảm JX2 qua Emo.Rich); dùng lại phần tử, không tạo mỗi khung</summary>
        void PutBubble(Vector3 head, string text, float lift = 0)
        {
            if (bubN == bubs.Count)
            {
                var b = new Bubble { El = new VisualElement { pickingMode = PickingMode.Ignore } };
                Abs(b.El, 0, 0); b.El.style.maxWidth = 230; b.El.style.backgroundColor = C("#0c0906", 0.72f);
                b.El.style.borderTopLeftRadius = b.El.style.borderTopRightRadius = b.El.style.borderBottomLeftRadius = b.El.style.borderBottomRightRadius = 7;
                b.El.style.paddingLeft = b.El.style.paddingRight = 7; b.El.style.paddingTop = b.El.style.paddingBottom = 3;
                b.L = Lbl("", 13, "#fbf5e8"); b.L.style.whiteSpace = WhiteSpace.Normal; b.L.style.unityTextAlign = TextAnchor.MiddleCenter;
                b.El.Add(b.L); overlay.Add(b.El); bubs.Add(b);
            }
            var r = bubs[bubN++]; r.El.style.display = DisplayStyle.Flex;
            if (r.Last != text) { r.Last = text; r.L.text = Emo.Rich(text); }
            Place(r.El, head, 0);
            // Nằm trên nhãn tên (khoảng một dòng chữ cộng thanh máu)
            r.El.style.translate = new Translate(Length.Percent(-50), Length.Percent(-100));
            r.El.style.top = r.El.style.top.value.value - 26 - lift;
        }

        void Overlay(Game g, float dt, float al)
        {
            if (root.panel == null || app.View.Cam == null) return;
            // Máy quay đang ở đảo Tiểu Thế Giới: nhãn tên, bảng hiệu sạp, bong bóng chat của map ngoài nằm ngoài khung, ẩn hết
            if (Island)
            {
                for (int i = 0; i < tags.Count; i++) if (tags[i].El.style.display != DisplayStyle.None) tags[i].El.style.display = DisplayStyle.None;
                for (int i = 0; i < signs.Count; i++) if (signs[i].El.style.display != DisplayStyle.None) signs[i].El.style.display = DisplayStyle.None;
                for (int i = 0; i < bubs.Count; i++) if (bubs[i].El.style.display != DisplayStyle.None) bubs[i].El.style.display = DisplayStyle.None;
                return;
            }
            tagN = 0;
            var p = g.Player; var pp = WorldView.PosOf(p, al);
            // Model 3D cao Hero3D.HEIGHT_UP đơn vị đứng; chấm tròn cũ thấp hơn nhiều
            float headZ = HeadZ(g, p);
            // Trạng thái xấu đang dính ghi sau tên: "VanA(Choáng, Chậm)" (Game.WithBad, chủ dự án 28/12/2026)
            var me = PutTag(Iso.W(pp.x, pp.y, headZ), Game.WithBad(p.Name, p), PkPanel.Col(g.PkMode, g.PkNewbie), p.Hp, p.St.HpMax, true, PkBar(g.PkMode, g.PkNewbie, g.PkPts));
            // Đang tọa thiền luyện mật tịch, tầng Chân Võ: thanh tiến độ dưới thanh máu
            if (g.MedProgress(out var medWhat, out var medK)) MedTag(me, medWhat, medK);
            float meDh = DhTag(g, me, p);
            bubN = 0; signN = 0;
            if (g.MyStallOn) PutSign(Iso.W(pp.x, pp.y, headZ), g.MyStallSign, meDh);
            if (g.MeBubble is string mb) PutBubble(Iso.W(pp.x, pp.y, headZ), mb, (g.MyStallOn ? SIGN_H : 0) + meDh);
            foreach (var a in g.Allies)
            {
                var ap = WorldView.PosOf(a, al); var aw = Iso.W(ap.x, ap.y, HeadZ(g, a));
                var allyTag = PutTag(aw, a.Hp > 0 ? Game.WithBad($"{a.Name} {Fmt.Num(a.Lvl)}", a) : $"{a.Name} (gục)", "#9ff0c4", Math.Max(0, a.Hp), a.St.HpMax, true);
                float aDh = DhTag(g, allyTag, a);
                // Đồng đội chiến trường vừa nói trên kênh chiến trường: bong bóng trên đầu
                if (g.BfBubble(a) is string ab) PutBubble(aw, ab, aDh);
            }
            // NPC phe người chơi ở chiến trường (lính, tướng, hỏa pháo): tên xanh như đồng đội, kèm cấp, thanh máu
            foreach (var a in g.BfNpcMine)
            {
                if (a.Hp <= 0) continue;
                var ap = WorldView.PosOf(a, al);
                PutTag(Iso.W(ap.x, ap.y, HeadZ(g, a)), $"{a.Name} {Fmt.Num(a.Lvl)}", "#9ff0c4", a.Hp, a.St.HpMax, true);
            }
            var cam = app.View.Cam; float half = cam.orthographicSize * cam.aspect + 1, halfH = cam.orthographicSize + 1; var cp = cam.transform.position;
            // Bot giang hồ hiện thân: tên theo màu chế độ PK như người chơi, nền tối; thanh máu hiện khi đã mất máu, đang đánh người chơi hay
            // không Luyện công
            foreach (var a in g.Pcs)
            {
                var ap = WorldView.PosOf(a, al); var w = Iso.W(ap.x, ap.y, HeadZ(g, a));
                if (Mathf.Abs(w.x - cp.x) > half || Mathf.Abs(w.y - cp.y) > halfH) continue;
                string pm = g.PcPkMode(a); bool nb = g.PcNewbie(a); string bc = PkBar(pm, nb, g.PcPkPts(a));
                var pcTag = PutTag(w, a.Hp > 0 ? Game.WithBad(a.Name, a) : $"{a.Name} (gục)", PkPanel.Col(pm, nb), Math.Max(0, a.Hp), a.St.HpMax, g.PcHostile(a) || a.Hp < a.St.HpMax || bc != null, bc);
                float pDh = DhTag(g, pcTag, a);
                var sg = g.PcSign(a); if (sg != null) PutSign(w, sg, pDh);
                if (g.PcBubble(a) is string b) PutBubble(w, b, (sg != null ? SIGN_H : 0) + pDh);
            }
            // Chủ sạp ủy thác: tên xám nhạt (không online), bảng hiệu như sạp thường; chỉ người đang có model (WorldView.OffDraw chọn)
            foreach (var a in g.Offs)
            {
                if (a.Look == null) continue;
                var w = Iso.W(a.X, a.Y, app.View.HeroIs3D ? Crowd3D.Head(1f) * 0.72f : app.View.MobHeadZ(a));
                if (Mathf.Abs(w.x - cp.x) > half || Mathf.Abs(w.y - cp.y) > halfH || !app.View.OffShown(a)) continue;
                PutTag(w, a.Name, NAME_OFF, 1, 1, false);
                var sg = g.PcSign(a); if (sg != null) PutSign(w, sg);
            }
            for (int i = bubN; i < bubs.Count; i++) if (bubs[i].El.style.display != DisplayStyle.None) bubs[i].El.style.display = DisplayStyle.None;
            for (int i = signN; i < signs.Count; i++) if (signs[i].El.style.display != DisplayStyle.None) signs[i].El.style.display = DisplayStyle.None;
            foreach (var m in g.Mobs)
            {
                // Bot giang hồ đang giao chiến nằm tạm trong Mobs: nhãn tên đã vẽ ở vòng bot phía trên
                if (m.Hp <= 0 || m.Kind == "pc") continue;
                var mp = WorldView.PosOf(m, al); var w = Iso.W(mp.x, mp.y, HeadZ(g, m));
                if (Mathf.Abs(w.x - cp.x) > half || Mathf.Abs(w.y - cp.y) > halfH) continue;
                bool boss = m.Def?.Boss == true, focus = g.Order != null && g.Order.Target == m.Id || app.View.Hover == m.Id || g.LockTarget == m.Id;
                // Hộp, rương quanh xác boss thế giới là vật: chỉ tên, không cấp, không thanh máu
                if (g.WbIsBox(m)) { PutTag(w, m.Name, m.Def == WorldBoss.BIG_MOB ? "#ffd75a" : "#f4efe2", 1, 1, false); continue; }
                if (g.BsmIsChest(m)) { PutTag(w, m.Name, "#9fd8ff", 1, 1, false); continue; }
                if (g.HkIsBox(m)) { PutTag(w, m.Name, m.Def == HoangKim.BIG_MOB ? "#ffd75a" : "#f4efe2", 1, 1, false); continue; }
                // NPC phe ta, vật trong Kiếm Đãng Yến Vân: chỉ tên
                if (g.YvIsNpc(m)) { PutTag(w, m.Name, "#9ff0c4", 1, 1, false); continue; }
                // Đấu thủ lôi đài: tên, thanh máu như người chơi ảo đang đánh mình (màu Đồ sát), bong bóng câu nói trên đầu
                if (g.IsDuelFoe(m)) { var foeTag = PutTag(w, Game.WithBad(m.Name, m), PkPanel.Col("dosat", false), m.Hp, m.St.HpMax, true); float dDh = DhTag(g, foeTag, m); if (g.DuelBubble(m) is string db) PutBubble(w, db, dDh); continue; }
                var mobTag = PutTag(w, Game.WithBad($"{m.Name} {Fmt.Num(m.Lvl)}", m), boss ? "#ffcf3d" : m.Elite == true ? "#ffb070" : focus ? "#fff2c0" : "#f4efe2", m.Hp, m.St.HpMax, true);
                // Người chơi ảo đánh trận (Quần Hùng, chiến trường) mang danh hiệu như người chơi
                float mDh = m.Kind == "bf" ? DhTag(g, mobTag, m) : 0;
                // Bot phe địch chiến trường vừa nói trên kênh chung: bong bóng trên đầu
                if (m.Kind == "bf" && g.BfBubble(m) is string fb) PutBubble(w, fb, mDh);
            }
            // NPC của map đang đứng; dấu ?, ! chỉ tính lại khi state đổi (g.Rev) hoặc sang map khác
            var here = World.NpcsOf(g.Map.Def.Id);
            if (here.Count > 0)
            {
                if (npcMarkRev != g.Rev || npcMarkMap != g.Map.Def.Id) { npcMarkRev = g.Rev; npcMarkMap = g.Map.Def.Id; npcMarks.Clear(); foreach (var q in here) npcMarks[q.Id] = g.NpcMark(q.Id); }
                foreach (var q in here)
                {
                    // Thành có vài chục NPC: người ngoài khung máy quay thì không dựng thẻ tên
                    var nw = Iso.W(q.X, q.Y, app.View.NpcHeadZ(q)); if (Mathf.Abs(nw.x - cp.x) > half || Mathf.Abs(nw.y - cp.y) > halfH) continue;
                    var mark = npcMarks.TryGetValue(q.Id, out var mk) ? mk : "";
                    PutTag(nw, string.IsNullOrEmpty(mark) ? q.Name : $"{mark}  {q.Name}", string.IsNullOrEmpty(mark) ? "#ffd977" : "#fff27a", 0, 1, false);
                }
            }
            foreach (var o in g.Qobjs) PutTag(Iso.W(o.X, o.Y, 0.75f), o.Name, "#ffe49a", 0, 1, false);
            // Cây trồng: tên cây trắng, tên chủ xanh nhạt, đồng hồ vàng (chín thì "Đã chín" màu xanh), xếp ba dòng trên ngọn
            var pl = g.C.Plants;
            if (pl != null)
                foreach (var tr in pl)
                {
                    if (tr.Map != g.Map.Def.Id) continue; int st = g.PlantStage(tr); if (st == 4) continue;
                    var top = Iso.W(tr.X, tr.Y, PlantView.TopOf(st)); if (Mathf.Abs(top.x - cp.x) > half || Mathf.Abs(top.y - cp.y) > halfH + 3) continue;
                    var pd = Plants.Of(tr.Kind); double left = g.PlantLeftSec(tr); int sec = Mathf.CeilToInt((float)left);
                    PutTag(top + new Vector3(0, 0.86f, 0), ItemLooks.GOODS_LOOKS[pd.Seed].Name, "#ffffff", 0, 1, false);
                    PutTag(top + new Vector3(0, 0.58f, 0), g.C.Name, "#cfe3ff", 0, 1, false);
                    PutTag(top + new Vector3(0, 0.30f, 0), st == 3 ? "Đã chín" : $"{sec / 60}:{sec % 60:00}", st == 3 ? Theme.OK : Theme.BON, 0, 1, false);
                }
            // Cây của bot giang hồ: cùng ba dòng, tên chủ màu tên người chơi khác
            foreach (var bt in g.GhTrees)
            {
                var tr = bt.P; if (tr.Map != g.Map.Def.Id) continue; int st = g.PlantStage(tr); if (st == 4) continue;
                var top = Iso.W(tr.X, tr.Y, PlantView.TopOf(st)); if (Mathf.Abs(top.x - cp.x) > half || Mathf.Abs(top.y - cp.y) > halfH + 3) continue;
                var pd = Plants.Of(tr.Kind); int sec = Mathf.CeilToInt((float)g.PlantLeftSec(tr));
                PutTag(top + new Vector3(0, 0.86f, 0), ItemLooks.GOODS_LOOKS[pd.Seed].Name, "#ffffff", 0, 1, false);
                PutTag(top + new Vector3(0, 0.58f, 0), bt.OwnerName, NAME_PC, 0, 1, false);
                PutTag(top + new Vector3(0, 0.30f, 0), st == 3 ? "Đã chín" : $"{sec / 60}:{sec % 60:00}", st == 3 ? Theme.OK : Theme.BON, 0, 1, false);
            }
            // Tên món rơi dưới con trỏ hoặc vừa chạm, màu phẩm chất (DropView gom lúc vẽ)
            var dv = app.View.Drops;
            if (dv != null) for (int i = 0; i < dv.TagCount; i++) PutTag(dv.TagPos(i), dv.TagName(i), dv.TagHex(i), 0, 1, false);
            for (int i = tagN; i < tags.Count; i++) if (tags[i].El.style.display != DisplayStyle.None) tags[i].El.style.display = DisplayStyle.None;

            // Chữ nổi: xuất phát ngay trên tên mục tiêu, bay lên, mờ dần
            for (int i = floats.Count - 1; i >= 0; i--)
            {
                var f = floats[i]; f.T += dt;
                if (f.T > 0.95f) { f.L.style.display = DisplayStyle.None; floats.RemoveAt(i); spare.Push(f); continue; }
                if (!f.Set) StartFloat(g, f, al);
                Place(f.L, f.W + new Vector3(0, f.T * 0.55f, 0), FLOAT_W * 0.5f);
                f.L.style.top = f.L.style.top.value.value - f.Lift;
                f.L.style.opacity = f.T < 0.6f ? 1 : 1 - (f.T - 0.6f) / 0.35f;
            }
        }
    }
}
