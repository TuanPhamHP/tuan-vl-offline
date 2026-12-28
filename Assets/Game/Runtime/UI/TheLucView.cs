using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using TL = LacKiem.Data.TheLuc;
using static LacKiem.Runtime.UI.TtgUi;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Tiểu Thế Giới bản 2 (docs/thiet-ke/giao-dien/tieu-the-gioi-2.md): ba tầng vẽ bằng UI Toolkit phủ kín màn, mỗi lúc chỉ một tầng
    /// nằm trong bộ nhớ. Tầng 1 là map kéo, zoom (TheLucView.Map.cs), tầng 2 là màn khu có người, thú, thoại (TheLucView.Khu.cs,
    /// TheLucView.People.cs), tầng 3 là màn tính năng (TheLucView.Man.cs). Chuyển tầng thì mây che kín, gỡ tầng cũ, nạp tầng mới,
    /// mây tản (mục 2). Nhân vật chính không vào đảo: thân thật ở lại map ngoài, auto vẫn đánh; máy quay thế giới tắt khi đảo mở.
    /// Giữ tên lớp cũ để HUD, App, DevShot gọi như trước.
    /// </summary>
    public sealed partial class TheLucView
    {
        readonly App app;
        readonly VisualElement hud, layer, mapHost, khuHost, manHost, panelHost, picHost, loadBox, sayBox, warnBox, deadBox, retryRow;
        readonly Label sayLbl, loadLbl;
        float sayT;
        /// <summary>Đang ở trong Tiểu Thế Giới (lớp phủ đang hiện); App chặn phím, chạm của map ngoài</summary>
        public bool On { get; private set; }
        public bool IsOpen => On || loading;
        bool loading;
        /// <summary>Cảnh của bảng cũ đang mở (Panels.cs, Rooms.cs, bản tạm của màn tính năng): dien, dan, kho, detu, khi, plot, mine, pen, board, merchant</summary>
        string room;
        int shownRev = -1; string shownRoom;

        enum Tang { None, Map, Khu, Man }
        Tang tang;
        /// <summary>Khu đang xem ở tầng 2 (id khu trong bo-tri.json)</summary>
        string khuId;

        public TheLucView(App app, VisualElement hud)
        {
            this.app = app; this.hud = hud;
            layer = new VisualElement { pickingMode = PickingMode.Position }; Ui.Abs(layer, 0, 0, 0, 0); layer.style.display = DisplayStyle.None;
            layer.style.backgroundColor = C(NEN_TROI); layer.style.overflow = Overflow.Hidden;
            mapHost = TangHost(); khuHost = TangHost();
            // Tầng 3, màn tính năng (TheLucView.Man.cs): phủ kín màn, nằm dưới bảng cũ để bản tạm vẫn hiện bảng cũ lên trên
            manHost = TangHost(); manHost.style.backgroundColor = C(GIAY);
            // Bảng cũ (Panels.cs, Rooms.cs): tranh cảnh trong và bảng bên phải; agent B bỏ khi đủ màn mới
            picHost = new VisualElement { pickingMode = PickingMode.Position }; Ui.Abs(picHost, 0, 0, TtgUi.WIDE, 0); picHost.style.display = DisplayStyle.None; picHost.style.overflow = Overflow.Hidden; layer.Add(picHost);
            panelHost = new VisualElement { pickingMode = PickingMode.Ignore }; Ui.Abs(panelHost, 0, 0, 0, 0); layer.Add(panelHost);
            // Báo từ thân thật (mục 4 điểm 4 của kế hoạch): máu dưới 30% hiện chữ đỏ, gục thì hiện hộp
            warnBox = Giay(3, 16); warnBox.pickingMode = PickingMode.Ignore; warnBox.style.position = Position.Absolute; warnBox.style.top = 100;
            warnBox.style.left = Length.Percent(50); warnBox.style.translate = new Translate(Length.Percent(-50), 0); warnBox.style.display = DisplayStyle.None;
            warnBox.Add(ChuDai("Thân ngoài sắp gục", 23, BAO)); layer.Add(warnBox);
            deadBox = Giay(4, 22); deadBox.pickingMode = PickingMode.Position; deadBox.style.position = Position.Absolute; deadBox.style.left = Length.Percent(50); deadBox.style.top = Length.Percent(30);
            deadBox.style.translate = new Translate(Length.Percent(-50), 0); deadBox.style.width = 600; deadBox.style.display = DisplayStyle.None;
            deadBox.style.paddingLeft = deadBox.style.paddingRight = 28; deadBox.style.paddingTop = deadBox.style.paddingBottom = 22;
            deadBox.Add(ChuDai("Thân ngoài đã trọng thương", 32, BAO)); var dt0 = ChuDai("Ngươi vẫn đang ngắm Tiểu Thế Giới. Về ngay để hồi sinh, hay kệ nó cho auto lo.", 23); dt0.style.marginTop = 8; deadBox.Add(dt0);
            var dr = Ui.Row(); dr.style.marginTop = 18; dr.style.justifyContent = Justify.FlexEnd;
            var dk = NutA("Kệ nó", () => { deadBox.style.display = DisplayStyle.None; deadMuted = true; }); dk.style.marginRight = 16; dr.Add(dk);
            dr.Add(NutA("Về ngay", () => { deadBox.style.display = DisplayStyle.None; Exit(); }, vang: true));
            deadBox.Add(dr); layer.Add(deadBox);
            MayInit();
            // Màn chờ tải gói tranh chung (lần đầu mở trong phiên)
            loadBox = Giay(4, 22); loadBox.pickingMode = PickingMode.Position; loadBox.style.position = Position.Absolute; loadBox.style.left = Length.Percent(50); loadBox.style.top = Length.Percent(38);
            loadBox.style.translate = new Translate(Length.Percent(-50), 0); loadBox.style.width = 620; loadBox.style.display = DisplayStyle.None;
            loadBox.style.paddingLeft = loadBox.style.paddingRight = 28; loadBox.style.paddingTop = loadBox.style.paddingBottom = 22;
            loadLbl = ChuDai("", 24); loadBox.Add(loadLbl); retryRow = Ui.Row(); retryRow.style.marginTop = 14; retryRow.style.justifyContent = Justify.FlexEnd; loadBox.Add(retryRow);
            hud.Add(layer); hud.Add(loadBox);
            sayBox = Giay(3, 16); sayBox.pickingMode = PickingMode.Ignore; sayBox.style.position = Position.Absolute; sayBox.style.top = 100; sayBox.style.left = Length.Percent(50);
            sayBox.style.translate = new Translate(Length.Percent(-50), 0); sayBox.style.maxWidth = 1100; sayBox.style.display = DisplayStyle.None;
            sayLbl = ChuDai("", 23); sayBox.Add(sayLbl); hud.Add(sayBox);
        }
        bool deadMuted;

        VisualElement TangHost()
        {
            var e = new VisualElement { pickingMode = PickingMode.Position }; Ui.Abs(e, 0, 0, 0, 0); e.style.display = DisplayStyle.None; e.style.overflow = Overflow.Hidden;
            layer.Add(e); return e;
        }

        void Say(string t) { sayLbl.text = t; sayBox.style.display = DisplayStyle.Flex; sayT = 2.6f; sayBox.BringToFront(); }

        /// <summary>Chạy lệnh Tl*: không làm được thì báo lý do, làm được thì báo ok (nếu có); dựng lại bảng</summary>
        void Do(Func<string> fn, string ok = null) { var why = fn(); if (why != null) Say(why); else if (ok != null) Say(ok); shownRev = -1; }
        void Pick(Action fn) { fn(); shownRev = -1; }

        /* ---------------- Khuôn giấy, gỗ (thành phần ở TtgUi) ---------------- */

        // Tên riêng của tệp này tránh trùng tên thành phần TtgUi: các tệp Man*.cs cùng lớp dùng "using static TtgUi", tên thành viên của lớp
        // sẽ che tên của TtgUi
        const string NEN_TROI = "#96cdee", NEN_MAY = "#e2f0f6";

        /// <summary>Chữ xuống dòng (TtgUi.Chu cho xuống dòng)</summary>
        static Label ChuDai(string t, int size = 23, string col = CHU) => Chu(t, size, col, true);

        /// <summary>Hộp giấy viền nâu</summary>
        static VisualElement Giay(float edge = 3, float radius = 16)
        {
            var b = new VisualElement { pickingMode = PickingMode.Ignore };
            b.style.backgroundColor = C(GIAY); Ui.Border(b, VIEN, 1, edge); Ui.Radius(b, radius);
            b.style.paddingLeft = b.style.paddingRight = 20; b.style.paddingTop = 6; b.style.paddingBottom = 8;
            return b;
        }

        /// <summary>Nút chữ (TtgUi.NutChu) không để cú bấm lọt xuống map, màn khu phía dưới</summary>
        static VisualElement NutA(string text, Action fn, bool vang = false, string icon = null)
        {
            var b = NutChu(icon, text, fn, vang); b.AddToClassList(CTL); return b;
        }
        /// <summary>Lớp đánh dấu phần tử điều khiển trên tầng: bấm vào thì map không tính là bấm khu</summary>
        const string CTL = "ttg-ctl";

        /// <summary>
        /// Hệ số phóng nút, nhãn, bong bóng của map và màn khu theo khung thiết kế 1710 × 842 như màn tính năng (TtgUi.MAN_W, MAN_H): màn điện
        /// thoại ngang là 1, máy tính (cỡ giao diện 0,8) to lên cho khớp thanh trên của màn tính năng
        /// </summary>
        float CtlK { get { float w = layer.resolvedStyle.width, h = layer.resolvedStyle.height; return float.IsNaN(w) || float.IsNaN(h) || w < 10 || h < 10 ? 1 : Mathf.Min(w / MAN_W, h / MAN_H); } }
        /// <summary>Phóng phần tử k lần quanh điểm (ox %, oy %) của nó</summary>
        static void Phong(VisualElement e, float k, float ox, float oy)
        {
            if (e == null) return; e.style.transformOrigin = new TransformOrigin(Length.Percent(ox), Length.Percent(oy), 0); e.style.scale = new Scale(new Vector3(k, k, 1));
        }

        /* ---------------- Vào, rời Tiểu Thế Giới ---------------- */

        /// <summary>Mở Tiểu Thế Giới ở map; r khác son_mon là cảnh cũ (dien, dan, kho, detu, khi, plot, pen, mine, board, merchant) thì mở thẳng màn tính năng của nó; recruit là thẻ Hóa sinh của Tổ Linh Thú</summary>
        public void Show(string r = "son_mon", bool recruit = false)
        {
            var g = app.G; if (g == null) return;
            if (g.TL == null) { app.Hud.Toast(g.TlWhy()); return; }
            pending = r == "son_mon" ? null : r; pendingThe = recruit ? "hoa" : null;
            if (!On) Enter(g);
            else if (pending != null) { OpenRoom(pending); pending = null; }
        }
        string pending, pendingThe;
        public void Hide() => Exit();
        public void Toggle() { if (On || loading) Exit(); else Show(); }

        /// <summary>Phím Esc: màn tính năng về khu, khu về map, map ra game; đang chuyển tầng thì thôi</summary>
        public void Back()
        {
            if (!On) { Exit(); return; }
            if (intro != null) { CloseIntro(); return; }
            if (Busy) return;
            if (tang == Tang.Man) ManBack(); else if (tang == Tang.Khu) GoMap(); else Exit();
        }

        void Enter(Game g)
        {
            ArtFetch(null);
            if (!ArtReady(null)) { loading = true; loadBox.style.display = DisplayStyle.Flex; layer.style.display = DisplayStyle.None; return; }
            loading = false; loadBox.style.display = DisplayStyle.None;
            On = true; layer.style.display = DisplayStyle.Flex; deadMuted = false; tang = Tang.None;
            app.Hud.IslandMode(true);
            // Ba tầng phủ kín màn bằng nền đục: tắt máy quay thế giới để GPU khỏi vẽ map ngoài phía sau
            if (app.View.Cam != null) app.View.Cam.enabled = false;
            g.TlVisit();
            if (pending != null) { OpenRoom(pending); pending = null; }
            else Chuyen("Tiểu Thế Giới", Tang.Map, null, null);
            if (!g.TL.Seen) { g.TlSeen(); ShowIntro(g); }
        }

        void Exit()
        {
            loading = false; loadBox.style.display = DisplayStyle.None;
            if (!On) return;
            On = false; CloseIntro(); MayReset(); TangDown(); Close();
            layer.style.display = DisplayStyle.None; warnBox.style.display = deadBox.style.display = DisplayStyle.None;
            if (app.View.Cam != null) app.View.Cam.enabled = true;
            app.Hud.IslandMode(false);
        }

        /// <summary>Công cụ chụp DevShot: vào thẳng màn khu id</summary>
        public void DevKhu(string id) => OpenKhu(id);
        /// <summary>Công cụ chụp DevShot: về map</summary>
        public void DevMap() => GoMap();
        /// <summary>Công cụ chụp DevShot: đang đứng yên ở một tầng (mây đã tản)</summary>
        public bool DevIdle => On && mayPha == 0 && tang != Tang.None;

        /// <summary>Hủy lớp phủ (Hud dựng lại bảng khi đổi nhân vật)</summary>
        public void Dispose()
        {
            Exit(); layer.RemoveFromHierarchy(); loadBox.RemoveFromHierarchy(); sayBox.RemoveFromHierarchy();
        }

        void LoadFrame(Game g)
        {
            if (ArtReady(null)) { Enter(g); return; }
            var err = ArtError(null);
            if (err != null)
            {
                string s = "Không tải được tranh Tiểu Thế Giới (" + err + "). Kiểm tra mạng rồi thử lại.";
                if (loadLbl.text != s)
                {
                    loadLbl.text = s; retryRow.Clear();
                    var cl = NutA("Đóng", Exit); cl.style.marginRight = 16; retryRow.Add(cl);
                    retryRow.Add(NutA("Thử lại", () => { ArtFetch(null); retryRow.Clear(); }, vang: true));
                }
            }
            else { loadLbl.text = $"Đang mở lối vào Tiểu Thế Giới… {Mathf.RoundToInt(ArtProgress(null) * 100)}%"; if (retryRow.childCount > 0) retryRow.Clear(); }
        }

        /* ---------------- Gói tranh theo nhóm ---------------- */

        // Nhóm tranh của mỗi tầng (Phần 1 của kế hoạch, TtgArt): null là gói chung giữ suốt phiên, MapGroup(cỡ) là 6 mảnh nền map,
        // NenGroup(khu) là nền một khu; nhóm nền nhả ngay khi rời tầng của nó
        static void ArtFetch(string nhom) => TtgArt.Fetch(nhom ?? TtgArt.CHUNG);
        static bool ArtReady(string nhom) => TtgArt.IsReady(nhom ?? TtgArt.CHUNG);
        static float ArtProgress(string nhom) => TtgArt.ProgressOf(nhom ?? TtgArt.CHUNG);
        static string ArtError(string nhom) => TtgArt.StateOf(nhom ?? TtgArt.CHUNG) == TtgArt.State.Failed ? TtgArt.ErrorOf(nhom ?? TtgArt.CHUNG) ?? "mất mạng" : null;
        static void ArtRelease(string nhom) { if (nhom != null) TtgArt.Release(nhom); }

        /* ---------------- Chuyển tầng ---------------- */

        // Mây che (mục 2, bản bấm thử man-khu/index.html; Pack2 không có tranh mây nên là lớp phủ màu): đục dần 0,22 giây, gỡ tầng cũ và
        // nhả tranh của nó, nạp tranh tầng mới, đợi ít nhất 0,26 giây từ lúc bắt đầu và đợi gói xong, dựng tầng mới, tản 0,22 giây
        const float MAY_IN = 0.22f, MAY_MIN = 0.26f;
        VisualElement may, mayBtns; Label mayLbl;
        /// <summary>0 không chuyển, 1 đang che, 2 chờ gói, 3 đang tản</summary>
        int mayPha; float mayT, mayA;
        Tang mayDen; string mayKhu, mayThe, mayNhom, mayErr;
        bool Busy => mayPha == 1 || mayPha == 2;

        void MayInit()
        {
            may = new VisualElement { pickingMode = PickingMode.Position }; Ui.Abs(may, 0, 0, 0, 0); may.style.backgroundColor = C(NEN_MAY);
            may.style.alignItems = Align.Center; may.style.justifyContent = Justify.Center; may.style.display = DisplayStyle.None;
            mayLbl = ChuDai("", 38); mayLbl.style.unityTextAlign = TextAnchor.MiddleCenter; may.Add(mayLbl);
            mayBtns = Ui.Row(); mayBtns.style.marginTop = 20; may.Add(mayBtns);
            layer.Add(may);
        }

        void Chuyen(string chu, Tang den, string khu, string the)
        {
            if (Busy || !On) return;
            mayPha = 1; mayT = 0; mayDen = den; mayKhu = khu; mayThe = the; mayErr = null; mayNhom = null;
            mayLbl.text = chu; mayBtns.Clear(); may.style.display = DisplayStyle.Flex; may.BringToFront(); may.style.opacity = mayA;
        }

        void MayReset() { mayPha = 0; mayA = 0; may.style.display = DisplayStyle.None; mayBtns.Clear(); }

        void MayFrame(Game g, float dt)
        {
            if (mayPha == 0) return;
            mayT += dt;
            if (mayPha == 1)
            {
                mayA = Mathf.Min(1, mayA + dt / MAY_IN); may.style.opacity = mayA;
                if (mayA < 1) return;
                // Che kín: gỡ tầng cũ, nhả tranh của nó rồi mới nạp tranh tầng mới (mỗi lúc một tầng trong bộ nhớ)
                TangDown();
                mayNhom = mayDen == Tang.Map ? TtgArt.MapGroup(CoDao(g.TL)) : mayDen == Tang.Khu ? TtgArt.NenGroup(mayKhu) : null;
                if (mayNhom != null) ArtFetch(mayNhom);
                mayPha = 2;
            }
            if (mayPha == 2)
            {
                if (mayNhom != null && !ArtReady(mayNhom))
                {
                    var err = ArtError(mayNhom);
                    if (err != null && mayErr != err)
                    {
                        mayErr = err; mayLbl.text = "Chưa tải được tranh (" + err + "), thử lại nhé";
                        mayBtns.Clear(); var cl = NutA("Rời Tiểu Thế Giới", Exit); cl.style.marginRight = 16; mayBtns.Add(cl);
                        mayBtns.Add(NutA("Thử lại", () => { mayErr = null; mayBtns.Clear(); ArtFetch(mayNhom); }, vang: true));
                    }
                    return;
                }
                if (mayT < MAY_MIN) return;
                mayBtns.Clear(); TangUp(g); mayPha = 3;
            }
            if (mayPha == 3)
            {
                mayA = Mathf.Max(0, mayA - dt / MAY_IN); may.style.opacity = mayA;
                if (mayA <= 0) { mayPha = 0; may.style.display = DisplayStyle.None; }
            }
        }

        /// <summary>Gỡ tầng đang hiện, nhả tranh riêng của nó</summary>
        void TangDown()
        {
            switch (tang)
            {
                case Tang.Map: MapDown(); mapHost.Clear(); mapHost.style.display = DisplayStyle.None; break;
                case Tang.Khu: KhuDown(); khuHost.Clear(); khuHost.style.display = DisplayStyle.None; break;
                case Tang.Man: ManClose(); manHost.Clear(); manHost.style.display = DisplayStyle.None; manKhu = null; manThe = null; break;
            }
            tang = Tang.None;
        }

        void TangUp(Game g)
        {
            tang = mayDen;
            switch (tang)
            {
                case Tang.Map: mapHost.style.display = DisplayStyle.Flex; MapUp(g); break;
                case Tang.Khu: khuId = mayKhu; khuHost.style.display = DisplayStyle.Flex; KhuUp(g); break;
                case Tang.Man: manKhu = mayKhu; manThe = mayThe; khuId = mayKhu; manHost.style.display = DisplayStyle.Flex; ManOpen(g); break;
            }
        }

        /// <summary>Về map (nút "‹ Map" của màn khu)</summary>
        void GoMap() => Chuyen("Đang về map", Tang.Map, null, null);

        /// <summary>Vào màn khu (bấm khu hay nhãn trên map)</summary>
        void OpenKhu(string id) => Chuyen("Đang vào " + KhuTen(id), Tang.Khu, id, null);

        /// <summary>Cỡ đảo theo cảnh (TheLuc.IsleSize: cỡ 1 ở cảnh 1, cỡ 2 ở cảnh 2 tới 8, cỡ 3 ở cảnh 9 tới 12)</summary>
        static int CoDao(TlState t) => TL.IsleSize(t.Lvl);

        /* ---------------- Tầng 3: màn tính năng (dựng ở TheLucView.Man.cs) ---------------- */

        /// <summary>Khu của màn tính năng đang mở (id khu trong bo-tri.json: loi, dan, ruong, to, suc, mo, kho, ben, khi), null là chưa mở</summary>
        string manKhu;
        /// <summary>Thẻ mở sẵn khi vào màn (null là thẻ đầu); màn tự giữ thẻ đang chọn sau đó</summary>
        string manThe;
        public bool ManOn => manKhu != null;

        /// <summary>
        /// Mở màn tính năng của khu, thẻ the (mây che rồi mới dựng). Màn dựng trong manHost qua ManOpen, ManFrame, ManClose (TheLucView.Man.cs);
        /// đang mở màn khác thì đổi sang màn này
        /// </summary>
        public void OpenMan(string khu, string the = null)
        {
            var g = app.G; if (g?.TL == null || khu == null || !On) return;
            Chuyen(KhuTen(khu), Tang.Man, khu, the);
        }

        /// <summary>Rời màn tính năng về màn khu của nó (nút "‹ Tên khu" ở thanh trên, phím Esc)</summary>
        public void ManBack()
        {
            if (tang != Tang.Man || manKhu == null) return;
            Chuyen("Đang về " + KhuTen(manKhu), Tang.Khu, manKhu, null);
        }

        /// <summary>Tên cảnh cũ (dien, dan, kho, detu, khi, plot, pen, mine, board, merchant) ra khu và thẻ của màn tính năng</summary>
        static (string khu, string the) KhuOfRoom(string r) => r switch
        {
            "dien" => ("loi", null), "dan" => ("dan", null), "kho" => ("kho", null), "detu" => ("to", null), "khi" => ("khi", null),
            "plot" => ("ruong", null), "pen" => ("suc", null), "mine" => ("mo", null), "board" => ("ben", null), "merchant" => ("ben", "khach"), _ => (null, null),
        };
        void OpenRoom(string r)
        {
            var (k, th) = KhuOfRoom(r);
            if (k == null) return;
            if (pendingThe != null) { th = pendingThe; pendingThe = null; }
            // Đang ở đúng màn đó (chọn sẵn của DevShot, nút chuyển trong màn): giữ màn, chỉ đổi thẻ khi có
            if (tang == Tang.Man && manKhu == k && !Busy && (th == null || th == manThe)) return;
            OpenMan(k, th);
        }

        // Chỗ móc cho bảng cũ (Panels.cs, Rooms.cs) tới khi agent B bỏ hẳn: Panels.Open xóa đường đi của hóa thân cũ, Panels.Close bật lại
        // các phần HUD đảo cũ, MinePanel gọi GoRoom. Các phần tử này không gắn vào cây nên bật tắt không có tác dụng.
        readonly List<Vector2> path = new List<Vector2>(); string goal;
        readonly VisualElement money = new VisualElement(), notices = new VisualElement(), mini = new VisualElement(), dayLbl = new VisualElement(),
            topBtns = new VisualElement(), botBtns = new VisualElement(), actBtn = new VisualElement();
        void GoRoom(string r) => OpenRoom(r);

        /* ---------------- Màn mở đầu ---------------- */

        VisualElement intro;
        void ShowIntro(Game g)
        {
            CloseIntro();
            intro = new VisualElement { pickingMode = PickingMode.Position }; Ui.Abs(intro, 0, 0, 0, 0); intro.style.backgroundColor = C("#3a2414", 0.55f);
            intro.style.alignItems = Align.Center; intro.style.justifyContent = Justify.Center;
            var box = Giay(4, 22); box.style.width = 900; box.style.paddingLeft = box.style.paddingRight = 40; box.style.paddingTop = 30; box.style.paddingBottom = 30;
            box.Add(ChuDai("Thức hải khai mở", 52));
            var p1 = ChuDai("Vừa nhắm mắt định ngủ trưa, ngươi bỗng thấy cả một bầu trời sao trong đầu mình. Giữa biển mây có một hòn đảo nhỏ, một cục đá biết phát sáng, và hai người đang cãi nhau xem ai tưới cây.", 25); p1.style.marginTop = 14; box.Add(p1);
            var p2 = ChuDai("Từ nay ngươi có một thế giới của riêng mình. Nó hơi bừa.", 25, GO_DAM); p2.style.marginTop = 12; box.Add(p2);
            if (g.TL.Disciples.Count > 0 || g.TL.Day > 2) { var p3 = ChuDai(TL.OPEN_OLD, 23); p3.style.marginTop = 10; box.Add(p3); }
            var go = NutA("Bước vào Tiểu Thế Giới", CloseIntro, vang: true); go.style.marginTop = 24; go.style.alignSelf = Align.FlexEnd; box.Add(go);
            intro.Add(box); layer.Add(intro);
        }
        void CloseIntro() { intro?.RemoveFromHierarchy(); intro = null; }

        /* ---------------- Mỗi khung ---------------- */

        float uiT;
        public void Frame(Game g, float dt)
        {
            if (sayT > 0 && (sayT -= dt) <= 0) sayBox.style.display = DisplayStyle.None;
            if (loading) { LoadFrame(g); return; }
            if (!On) return;
            if (g.TL == null) { Exit(); return; }
            MayFrame(g, dt);
            if (!On) return;
            switch (tang)
            {
                case Tang.Map: MapFrame(g, dt); break;
                case Tang.Khu: KhuFrame(g, dt); break;
                case Tang.Man: ManFrame(g, dt); break;
            }
            if ((uiT += dt) > 0.25f) { uiT = 0; WarnFrame(g); }
        }

        /// <summary>Báo từ thân thật: dưới 30% máu hiện chữ, gục thì hiện hộp (tới khi hồi sinh, trừ khi chọn Kệ nó)</summary>
        void WarnFrame(Game g)
        {
            var pl = g.Player;
            warnBox.style.display = !g.Dead && pl.Hp < pl.St.HpMax * 0.3 ? DisplayStyle.Flex : DisplayStyle.None;
            if (g.Dead && !deadMuted && deadBox.style.display == DisplayStyle.None) { deadBox.style.display = DisplayStyle.Flex; deadBox.BringToFront(); }
            if (!g.Dead) { deadMuted = false; deadBox.style.display = DisplayStyle.None; }
            if (warnBox.style.display == DisplayStyle.Flex) warnBox.BringToFront();
        }
    }
}
