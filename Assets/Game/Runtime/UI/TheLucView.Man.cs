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
    /// Tầng 3 của Tiểu Thế Giới bản 2, màn tính năng (docs/thiet-ke/giao-dien/tieu-the-gioi-2.md mục 8). TheLucView.cs mở màn bằng
    /// OpenMan(khu, thẻ), về màn khu bằng ManBack(); tệp này dựng nội dung trong manHost qua ba hàm:
    /// - ManOpen(g): gọi một lần khi màn mở, lúc manKhu, manThe đã đặt, manHost rỗng và đang hiện;
    /// - ManFrame(g, dt): gọi mỗi khung khi màn đang mở (tự dựng lại khi g.TlRev đổi hay sau một lệnh);
    /// - ManClose(): gọi trước khi TheLucView xóa manHost (rời màn, đổi sang màn khác, rời Tiểu Thế Giới).
    /// Khuôn chung: khung thiết kế 1710 × 842 phóng vừa màn (chiều dư dồn cho cảnh trong và bảng), thanh trên cao 76 có nút "‹ Khu", tên
    /// màn, nguyên khí, bản nguyên, ngày; cột thẻ rộng 148; cảnh trong 660 × 766; bảng 901 × 766 (đặt giữa phần còn lại). Màn dọc (điện
    /// thoại cầm đứng) xếp chồng trong khung rộng DOC_W: thanh trên, cảnh trong phủ hết bề ngang, hàng thẻ nằm ngang, bảng. Mỗi màn một tệp
    /// TheLucView.Man&lt;Khu&gt;.cs, dựng bằng thành phần của TtgUi (bảng tối màu cũ Panels.cs, Rooms.cs đã bỏ).
    /// </summary>
    public sealed partial class TheLucView
    {
        /* ---------------- Lựa chọn của các màn (giữ qua các lần dựng lại) ---------------- */

        /// <summary>Ô ruộng, linh thú, con nuôi đang chọn (−2 là chỗ trống để mua con non), món trong kho đang chọn</summary>
        double selPlot = -1, selDisc = -1, selBeast = -1; string selKey;
        /// <summary>Đan phương, hỏa hầu, dẫn dược, bậc chủ dược đang chọn ở Đan phòng</summary>
        string recipe = "hoi_khi_dan", fire = "van", extra; int grade;
        /// <summary>Ô, lò đang chọn và các món cống hiến ở Khí Phường; trang bị chọn làm vật phẩm mốc khi nâng Lõi</summary>
        string forgeSlot = "armor"; int forgeTier; readonly List<double> gifts = new List<double>(), mileGear = new List<double>();
        /// <summary>Luồng linh khí đang chọn ở Hóa sinh</summary>
        double candSel = -1;
        /// <summary>Hạt đang chọn ở thẻ Một ô (chạm chỉ chọn để đọc, nút Gieo hạt mới gieo) và ô của lựa chọn đó</summary>
        string sowSel; double sowPlot = -1;
        /// <summary>Bậc chờ đang chọn ở thẻ Một ô (chạm chỉ chọn, nút Hẹn thu mới đặt lệnh) và ô của lựa chọn đó</summary>
        int gradeSel = -1; double gradePlot = -1;
        /// <summary>Câu thoại ngay sau khi cho ăn (con, câu); dựng lại màn vẫn giữ tới khi chọn con khác</summary>
        double talkDisc = -1; string talkLine;

        /// <summary>Nhóm đan của một đan phương ở Đan phòng: tuvi (hồi nội lực, kinh nghiệm, chưa có công dụng), sinh, the, ngo</summary>
        static string GroupOf(TlRecipeDef r) => r.Use == "xp" || r.Use == "mp" || r.Use == null ? "tuvi" : r.Use == "pts" ? "ngo" : r.Stat == "hp" || r.Stat == "mp" || r.Stat == "hpReg" || r.Stat == "mpReg" ? "sinh" : "the";
        /// <summary>Tranh của một khóa kho: dược liệu, đan, hạt, sản vật, khoáng</summary>
        static Texture2D ArtOf(string key)
        {
            if (key == null) return null;
            if (key.StartsWith("hat_") || key.StartsWith("sv_") || key.StartsWith("kh_")) return TtgArt.Tex(key);
            var (id, _) = TL.Split(key);
            return TL.Crop(id) != null ? TtgArt.Tex("duoc_" + id) : TtgArt.Tex("dan_" + id);
        }
        /// <summary>Cả đàn theo chăm chỉ tăng dần (con lười, sắp lười đứng trước), cùng chăm chỉ thì theo thứ tự vào tổ</summary>
        static List<TlDisciple> Herd(TlState t)
        {
            var r = new List<TlDisciple>(t.Disciples); var at = new Dictionary<double, int>();
            for (int i = 0; i < r.Count; i++) at[r[i].Id] = i;
            r.Sort((a, b) => a.Loyal != b.Loyal ? a.Loyal.CompareTo(b.Loyal) : at[a.Id].CompareTo(at[b.Id]));
            return r;
        }
        static TlDisciple TlDiscOf(TlState t, double id) => t.Disciples.Find(x => x.Id == id);
        static string KindName(TlDisciple d) => TL.Kind(d.Kind)?.Name ?? "";

        /// <summary>Khung thiết kế (đã phóng), cột thẻ, cảnh trong (660 × 766, phóng theo chiều cao), bảng (901 × 766)</summary>
        VisualElement mFrame, mCol, mPic, mBody;
        Label mNk, mBn, mDay;
        int mRev = -1; bool mGeo; float mK = 1, mW = MAN_W, mH = MAN_H, mUiT;
        /// <summary>Màn dọc: khung rộng DOC_W xếp chồng (ManFit đặt)</summary>
        bool mDoc;
        /// <summary>
        /// Màn dọc: bề rộng khung (bảng 901 cộng lề), cao hàng thẻ nằm ngang, cảnh trong thấp nhất, bước giữa hai thẻ. Điện thoại cầm đứng
        /// (khoảng 816 × 1765 đơn vị HUD) phóng khoảng 0,9; cảnh trong phủ kín bề ngang khi đủ chỗ (tranh vuông cao 776)
        /// </summary>
        const float DOC_W = 909, DOC_TAB_H = 134, DOC_PIC_MIN = 360, DOC_TAB_STEP = 124;
        /// <summary>Thẻ đang mở, tên màn, khóa nút đang chờ bấm lần hai</summary>
        string mTab, mTitle, mConfirm;
        /// <summary>Lời báo ngắn trên đầu màn và thời gian còn hiện</summary>
        string mToastText; float mToastT; VisualElement mToast;
        /// <summary>Vị trí cuộn của từng vùng cuộn, giữ qua các lần dựng lại</summary>
        readonly Dictionary<string, float> mScroll = new Dictionary<string, float>();

        void ManOpen(Game g)
        {
            mConfirm = null; mTab = manThe; mRev = -1; mToastT = 0;
            if (!mGeo) { mGeo = true; hud.RegisterCallback<GeometryChangedEvent>(_ => { if (manKhu != null) mRev = -1; }); }
            ManBuild(g);
        }

        void ManFrame(Game g, float dt)
        {
            if (mToastT > 0 && (mToastT -= dt) <= 0 && mToast != null) mToast.style.display = DisplayStyle.None;
            // Đang giữ hạt ở Linh điền thì không dựng lại (mất ô hạt đang giữ con trỏ); thả tay xong mới dựng
            KeoCanh(g, dt);
            if (g.TlRev != mRev && !KeoGiu) { ManBuild(g); return; }
            if ((mUiT += dt) > 0.25f) { mUiT = 0; ManTopFrame(g.TL); }
        }

        void ManClose()
        {
            KeoHuy(); rvHost = rvLop = null;
            mFrame = mCol = mPic = mBody = mToast = null; mNk = mBn = mDay = null; mConfirm = null;
        }

        /// <summary>Mở sẵn một thẻ của màn đang mở (công cụ chụp DevShot): than, luyen, tiem, sinh, the, ngo, ds, hat…</summary>
        public void SetTab(string t) { mTab = t; mRev = -1; }

        /// <summary>Chọn sẵn một ô ruộng, linh thú, con nuôi, món trong kho hay một khu (công cụ chụp DevShot)</summary>
        public void Select(double plot = -1, double disc = -1, string key = null, double beast = -1, string zone = null)
        {
            selPlot = plot; selDisc = disc; selKey = key; selBeast = beast; mConfirm = null;
            if (plot >= 0) OpenRoom("plot"); else if (beast >= 0) OpenRoom("pen"); else if (zone != null) OpenRoom(zone); else if (disc >= 0 && manKhu != "to") OpenRoom("detu");
            // Màn mới: chọn sẵn thì mở thẻ chứa món đó (ô ruộng ở Một ô, linh thú ở Một con)
            if (plot >= 0) mTab = "mot"; else if (disc >= 0) mTab = "the";
            mRev = -1;
        }

        /* ---------------- Lệnh, lời báo ---------------- */

        /// <summary>Chạy một lệnh Tl*: không làm được thì báo lý do, làm được thì báo ok (nếu có); dựng lại màn</summary>
        void MDo(Func<string> fn, string ok = null) { var why = fn(); if (why != null) MSay(why); else if (ok != null) MSay(ok); mConfirm = null; mRev = -1; }
        /// <summary>Đổi lựa chọn trên màn rồi dựng lại</summary>
        void MPick(Action fn) { fn(); mRev = -1; }

        /// <summary>Lời báo ngắn giữa đầu màn, dưới thanh trên, hiện 2,6 giây</summary>
        void MSay(string text)
        {
            if (string.IsNullOrEmpty(text)) return;
            mToastText = text; mToastT = 2.6f; ManToast();
        }
        void ManToast()
        {
            if (mFrame == null) return;
            mToast?.RemoveFromHierarchy();
            if (mToastT <= 0 || mToastText == null) { mToast = null; return; }
            var b = new VisualElement { pickingMode = PickingMode.Ignore }; b.style.position = Position.Absolute; b.style.top = TOP_H + 14; b.style.left = Length.Percent(50);
            b.style.translate = new Translate(Length.Percent(-50), 0); b.style.maxWidth = Mathf.Min(1100, mW - 40);
            b.style.backgroundColor = C(NEN_BONG); Ui.Border(b, VIEN, 1, 4); Ui.Radius(b, 22); b.style.paddingLeft = b.style.paddingRight = 24; b.style.paddingTop = 8; b.style.paddingBottom = 10;
            var l = Chu(mToastText, 24, CHU, true); l.style.unityTextAlign = TextAnchor.MiddleCenter; b.Add(l);
            mToast = b; mFrame.Add(b);
        }

        /// <summary>Nút hỏi lại một lần (hủy mẻ, bán hết, luyện hóa cả túi): lần đầu đổi chữ thành "Chắc chứ?" và báo again, lần hai mới làm</summary>
        VisualElement MConfirm(string key, string icon, string label, string again, Func<string> fn, bool chinh = false, string khoa = null)
        {
            bool armed = mConfirm == key;
            return Nut(icon, armed ? "Chắc chứ?" : label, () =>
            {
                if (mConfirm != key) { mConfirm = key; MSay(again); mRev = -1; }
                else { mConfirm = null; MDo(fn); }
            }, MSay, chinh || armed, khoa);
        }

        /* ---------------- Khuôn ---------------- */

        /// <summary>
        /// Tính hệ số phóng và cỡ khung thiết kế từ cỡ HUD: phóng vừa 1710 × 842, phần dư của màn thành chiều rộng, cao thêm của khung. Màn dọc
        /// phóng vừa bề rộng DOC_W và chiều cao đủ cho thanh trên, cảnh trong thấp nhất, hàng thẻ, bảng
        /// </summary>
        void ManFit()
        {
            float w = hud.resolvedStyle.width, h = hud.resolvedStyle.height;
            if (float.IsNaN(w) || float.IsNaN(h) || w < 10 || h < 10) { w = MAN_W; h = MAN_H; }
            mDoc = IsDoc(w, h);
            mK = mDoc ? Mathf.Min(w / DOC_W, h / (TOP_H + DOC_PIC_MIN + DOC_TAB_H + PIC_H)) : Mathf.Min(w / MAN_W, h / MAN_H);
            mW = w / mK; mH = h / mK;
        }

        /// <summary>Dựng lại cả màn: khung, thanh trên, cột thẻ, cảnh trong, bảng; nội dung do hàm của từng màn đặt vào</summary>
        void ManBuild(Game g)
        {
            var t = g.TL; mRev = g.TlRev; mUiT = 0;
            if (t == null) return;
            manHost.Clear(); ManFit();
            mFrame = new VisualElement { pickingMode = PickingMode.Ignore }; At(mFrame, 0, 0, mW, mH);
            mFrame.style.transformOrigin = new TransformOrigin(0, 0); mFrame.style.scale = new Scale(new Vector2(mK, mK));
            mFrame.style.backgroundColor = C(GIAY); manHost.Add(mFrame);
            if (mDoc) ManKhungDoc(); else ManKhungNgang();
            mTitle = null;
            switch (manKhu)
            {
                case "loi": ManLoi(g, t); break;
                case "dan": ManDan(g, t); break;
                case "ruong": ManRuong(g, t); break;
                case "to": ManTo(g, t); break;
                case "suc": ManSuc(g, t); break;
                case "mo": ManMo(g, t); break;
                case "kho": ManKho(g, t); break;
                case "ben": ManBen(g, t); break;
                case "khi": ManKhi(g, t); break;
            }
            ManTop(t);
            ManToast();
        }

        /// <summary>Khung ngang: cột thẻ bên trái, cảnh trong 660 ở giữa, bảng ở phần còn lại</summary>
        void ManKhungNgang()
        {
            float bh = mH - TOP_H;
            // Cột thẻ: nền #ecd3a4, viền phải 5
            mCol = At(new VisualElement { pickingMode = PickingMode.Position }, 0, TOP_H, TAB_W, bh); mCol.style.backgroundColor = C(COT);
            mCol.style.borderRightWidth = 5; mCol.style.borderRightColor = C(VIEN); mFrame.Add(mCol);
            // Cảnh trong: khung 660 × 766 phóng theo chiều cao vùng cảnh, giữa theo chiều ngang, cắt phần thừa
            var pic = At(new VisualElement { pickingMode = PickingMode.Position }, TAB_W, TOP_H, PIC_W, bh); pic.style.overflow = Overflow.Hidden; pic.style.backgroundColor = C(NEN_CANH); mFrame.Add(pic);
            float s = bh / PIC_H; mPicS = s; mPicCw = PIC_W; rvHost = rvLop = null;
            mPic = At(new VisualElement { pickingMode = PickingMode.Ignore }, (PIC_W - PIC_W * s) / 2, 0, PIC_W, PIC_H);
            mPic.style.transformOrigin = new TransformOrigin(0, 0); mPic.style.scale = new Scale(new Vector2(s, s)); pic.Add(mPic);
            var div = At(new VisualElement { pickingMode = PickingMode.Ignore }, TAB_W + PIC_W - 5, TOP_H, 6, bh); div.style.backgroundColor = C(VIEN); mFrame.Add(div);
            // Bảng: phần còn lại, nội dung 901 × 766 giữa theo chiều ngang, theo chiều dọc lệnh lên trên (màn cao hơn mẫu thì phần dư dồn xuống đáy)
            float px = TAB_W + PIC_W + 1, pw = mW - px;
            var panel = At(new VisualElement { pickingMode = PickingMode.Position }, px, TOP_H, pw, bh); mFrame.Add(panel);
            mBody = At(new VisualElement { pickingMode = PickingMode.Ignore }, (pw - 901) / 2, (bh - PIC_H) * 0.3f, 901, PIC_H); panel.Add(mBody);
        }

        /// <summary>
        /// Khung dọc: cảnh trong cao tới 766, nhỏ đi khi thiếu chỗ nhưng không dưới DOC_PIC_MIN, phóng theo chiều cao và phủ kín bề ngang khi
        /// đủ cao (tranh cảnh vuông rộng 776, thừa thì lộ thêm hai bên tranh); dưới là hàng thẻ nằm ngang (mCol) rồi bảng 901 × 766 giữa bề
        /// ngang, phần dư dồn xuống đáy
        /// </summary>
        void ManKhungDoc()
        {
            float bodyH = mH - TOP_H - DOC_TAB_H;
            float picH = Mathf.Clamp(Mathf.Min(bodyH - PIC_H, PIC_H * mW / 770f), DOC_PIC_MIN, PIC_H * mW / 770f);
            var pic = At(new VisualElement { pickingMode = PickingMode.Position }, 0, TOP_H, mW, picH); pic.style.overflow = Overflow.Hidden; pic.style.backgroundColor = C(NEN_CANH); mFrame.Add(pic);
            float s = picH / PIC_H; mPicS = s; mPicCw = mW; rvHost = rvLop = null;
            mPic = At(new VisualElement { pickingMode = PickingMode.Ignore }, (mW - PIC_W * s) / 2, 0, PIC_W, PIC_H);
            mPic.style.transformOrigin = new TransformOrigin(0, 0); mPic.style.scale = new Scale(new Vector2(s, s)); pic.Add(mPic);
            // Hàng thẻ: nền #ecd3a4, viền trên, dưới nâu
            float ty = TOP_H + picH;
            mCol = At(new VisualElement { pickingMode = PickingMode.Position }, 0, ty, mW, DOC_TAB_H); mCol.style.backgroundColor = C(COT);
            mCol.style.borderTopWidth = 6; mCol.style.borderTopColor = C(VIEN); mCol.style.borderBottomWidth = 5; mCol.style.borderBottomColor = C(VIEN); mFrame.Add(mCol);
            float py = ty + DOC_TAB_H, ph = mH - py;
            var panel = At(new VisualElement { pickingMode = PickingMode.Position }, 0, py, mW, ph); mFrame.Add(panel);
            mBody = At(new VisualElement { pickingMode = PickingMode.Ignore }, (mW - 901) / 2, Mathf.Max(0, ph - PIC_H) * 0.2f, 901, PIC_H); panel.Add(mBody);
        }

        /// <summary>Thanh trên: nền gỗ, viền dưới nâu 5; nút "‹ Khu" về màn khu, tên màn chữ trắng 34; tiền và ngày ở góc phải</summary>
        void ManTop(TlState t)
        {
            var top = At(new VisualElement { pickingMode = PickingMode.Position }, 0, 0, mW, TOP_H); top.style.backgroundColor = C(GO);
            top.style.borderBottomWidth = 5; top.style.borderBottomColor = C(VIEN); mFrame.Add(top);
            top.Add(At(Pill(null, "‹ Khu", ManBack), 16, 14));
            // Màn dọc hẹp (909): tên 28 sát nút, khoảng giữa các viên 10, lề phải 14
            var tl = At(Chu(mTitle ?? "", mDoc ? 28 : 34, "#ffffff"), mDoc ? 136 : 150, mDoc ? 17 : 12); top.Add(tl);
            float gap = mDoc ? 10 : 30;
            var r = new VisualElement { pickingMode = PickingMode.Ignore }; r.style.flexDirection = FlexDirection.Row; Ui.Abs(r, null, 14, mDoc ? 14 : 22); top.Add(r);
            var nk = Pill("tien_nguyen_khi", ""); nk.style.marginRight = gap; r.Add(nk); mNk = nk.Q<Label>();
            var bn = Pill("tien_ban_nguyen", ""); bn.style.marginRight = gap; r.Add(bn); mBn = bn.Q<Label>();
            var dy = Pill(null, ""); r.Add(dy); mDay = dy.Q<Label>();
            ManTopFrame(t);
        }
        void ManTopFrame(TlState t)
        {
            if (t == null || mNk == null) return;
            mNk.text = Fmt.Num(Math.Floor(t.Lt)); mBn.text = Fmt.Num(Math.Floor(t.Uy)); mDay.text = $"Ngày {Fmt.Num(t.Day)}";
        }

        /// <summary>
        /// Cột thẻ của màn: (mã, hình, chữ, lý do khóa). Trả mã thẻ đang mở (thẻ đang chọn không có trong danh sách hay đang khóa thì lấy
        /// thẻ đầu). Chạm thẻ khác thì đổi thẻ, bỏ nút đang chờ bấm lần hai
        /// </summary>
        /// <summary>Chỉ cho công cụ chụp: mở thẻ id của màn đang hiện (như chạm thẻ)</summary>
        public void DevMTab(string id) => MPick(() => { mTab = id; mConfirm = null; });

        string ManTabs(params (string id, string icon, string label, string khoa)[] ts)
        {
            ts = Array.FindAll(ts, x => x.id != null);
            if (Array.FindIndex(ts, x => x.id == mTab && x.khoa == null && x.id != "ve") < 0) mTab = ts[0].id;
            for (int i = 0; i < ts.Length; i++)
            {
                var (id, icon, label, khoa) = ts[i]; var k = id;
                // Thẻ "ve" (Về ở Bến Hư Không) không phải thẻ nội dung: chạm là rời Tiểu Thế Giới
                Action fn = k == "ve" ? Hide : () => { if (mTab != k) MPick(() => { mTab = k; mConfirm = null; }); };
                mCol.Add(mDoc ? At(The(icon, label, id == mTab, fn, MSay, khoa), (mW - (ts.Length - 1) * DOC_TAB_STEP - NUT) / 2 + i * DOC_TAB_STEP, (DOC_TAB_H - 11 - NUT) / 2)
                    : At(The(icon, label, id == mTab, fn, MSay, khoa), 14, 18 + i * 130));
            }
            return mTab;
        }

        /// <summary>Thẻ Nâng cấp của màn khu (khuôn ManNangCap, luật cấp tòa ở docs/thiet-ke/tieu-the-gioi.md mục 11); tòa chưa mở thì khóa</summary>
        (string id, string icon, string label, string khoa) TheNang(Game g, string toa) =>
            ("nang", "nut_nang", "Nâng cấp", g.TlToaOpen(toa) ? null : $"{TL.Toa(toa)?.Name} chưa mở.");

        /// <summary>Tranh cảnh trong: cao 776 (lố 5 trên dưới), giữa theo chiều ngang khung 660, giữ tỷ lệ tranh</summary>
        void ManCanh(string name)
        {
            var tex = TtgArt.Tex(name); if (tex == null) return;
            float w = 776f * tex.width / Mathf.Max(1, tex.height);
            var e = Pic(tex, w, 776, ScaleMode.StretchToFill); At(e, (PIC_W - w) / 2, -5); mPic.Add(e);
        }

        /// <summary>Nhãn trạng thái ở đáy cảnh trong (giữa, cách đáy 20)</summary>
        void ManNhanCanh(string icon, string text)
        {
            var p = Pill(icon, text); p.style.position = Position.Absolute; p.style.top = 700; p.style.left = Length.Percent(50); p.style.translate = new Translate(Length.Percent(-50), 0);
            mPic.Add(p);
        }

        /// <summary>Đặt một phần tử vào bảng ở (x, y)</summary>
        T B<T>(T e, float x, float y, float w = -1, float h = -1) where T : VisualElement { mBody.Add(At(e, x, y, w, h)); return e; }
        /// <summary>Đặt một phần tử vào cảnh trong ở (x, y)</summary>
        T P<T>(T e, float x, float y, float w = -1, float h = -1) where T : VisualElement { mPic.Add(At(e, x, y, w, h)); return e; }

        /// <summary>Vùng cuộn dọc trong bảng ở (x, y, w, h), giữ vị trí cuộn theo key qua các lần dựng lại; trả phần chứa nội dung</summary>
        VisualElement MScroll(string key, float x, float y, float w, float h)
        {
            var sc = Ui.Scroll(); At(sc, x, y, w, h); sc.style.flexGrow = 0; mBody.Add(sc);
            var k = manKhu + ":" + key;
            if (mScroll.TryGetValue(k, out float off)) sc.schedule.Execute(() => sc.scrollOffset = new Vector2(0, off));
            sc.verticalScroller.valueChanged += v => mScroll[k] = v;
            return sc.contentContainer;
        }

        /// <summary>Hàng ô bọc dòng trong bề rộng w, khoảng cách gap</summary>
        static VisualElement Luoi(float w, float gap = 12)
        {
            var r = Hang(gap, true); r.style.width = w; r.style.alignItems = Align.FlexStart; return r;
        }
    }
}
