using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Chân Võ Mật Tịch (Data/ChanVo.cs, Sim/Game.ChanVo.cs): bảng NPC Trác Thiên Hành ở Tương Dương, cũng mở từ khối Chân Võ ở tab Mật tịch.
    /// Bố cục theo docs/thiet-ke/giao-dien/mat-tich.md mục 3 (mẫu Art/_Example/mat-tich/mockup/mat-tich.html), bốn tab:
    /// Tám tầng (bảy ấn quanh tâm tầng 8 vẽ bằng Painter2D trên nền KinhMach/nen, tâm KinhMach/thien_1; thanh lịch luyện; cột chi tiết tầng đang
    /// chọn với ấn Tu luyện, Thôi luyện; chưa thăng hoa thì vòng mờ và ấn Thăng hoa), Kỷ Yếu (chép ra, danh sách Kỷ Yếu, chép vào), Tách sách
    /// (bấm hai lần; vẫn phải tới NPC; rời tab là bỏ lần bấm thứ nhất) và Tiệm Tinh Hoa. Khi đang tu luyện, Frame chỉ đổi số và bề rộng thanh
    /// mỗi khung, không dựng lại cả bảng (bảng dựng lại khi g.Rev đổi lúc gieo)
    /// </summary>
    public sealed class ChanVoPanel : GamePanel
    {
        public override string Id => ChanVoData.ROLE;
        public override string Title => MatTichTalk.TITLE_CV;
        public override bool InMenu => false;
        public override float Width => MtUi.DESK.W;
        public override bool Themed => true;
        public override bool Bare => true;
        public override bool Dense => true;
        public override bool SheetFill => true;
        public override Vector2 SheetBox => Tall ? new Vector2(MtUi.PORT.W, MtUi.PORT.H) : new Vector2(MtUi.LAND.W, MtUi.LAND.H);

        public const int T_TANG = 0, T_KY = 1, T_TACH = 2, T_TIEM = 3;
        /// <summary>Tab đang xem, tầng đang chọn (0–7; −1 là chọn theo trạng thái lúc mở): state của giao diện, không vào save</summary>
        static int tab, sel = -1;
        /// <summary>Cuốn đang chờ bấm lần hai để tách (hỏi lại một lần như server xác nhận hai lần); rời tab hay đóng bảng thì bỏ</summary>
        static double armed;
        /// <summary>DevShot: tab, tầng chọn sẵn khi mở bảng (−1 là không đặt)</summary>
        public static int DevTab = -1, DevSel = -1;

        MtDim d;
        Label llLbl, tvLbl, ptsLbl; VisualElement llFill, ptsFill;
        static ChanVoPanel live;
        /// <summary>Bảng đang dựng (DevShot bấm nút qua SetTab, TapSplit)</summary>
        internal static ChanVoPanel Live => live;
        /// <summary>DevShot: mở bảng với lần bấm Tách thứ nhất đã bấm ở cuốn tách được đầu tiên (cảnh "mt_cv-tach")</summary>
        static bool devArm;

        public override void OnOpen(Game g)
        {
            armed = 0; sel = DevSel >= 0 ? DevSel : -1;
            if (DevTab >= 0) tab = DevTab;
            if (devArm) { devArm = false; foreach (var b in g.CvSplitList()) if (g.CvSplitWhy(b.Id) == null) { armed = b.Id; break; } }
        }

        /// <summary>
        /// DevShot ("mt_cv", "mt_cv-luyen", "mt_cv-tam", "mt_cv-moi", "mt_cv-ky", "mt_cv-tach", "mt_cv-tiem"; tên theo ảnh của mẫu), gọi sau khi
        /// DevShot đã dựng Chân Quyển thăng hoa bốn tầng (CvSeed) và đứng cạnh Trác Thiên Hành: đặt tab, tầng chọn, trạng thái riêng. Chỉ để chụp
        /// </summary>
        public static void DevSeed(Game g, string tag)
        {
            var c = g.C; var wb = g.BookWorn; DevTab = T_TANG; DevSel = 3; devArm = false;
            c.Mats[ChanVoData.HON_THACH] = 2;
            if (tag == "mt_cv-luyen") { DevSel = 2; if (!g.CvTrain(3)) Debug.Log("[LK mt] không tu luyện được tầng 3: " + g.CvTrainWhy(3)); }
            else if (tag == "mt_cv-tam") DevSel = ChanVoData.TRAIN;
            else if (tag == "mt_cv-moi") { if (wb != null) wb.Cv = null; c.Mats[ChanVoData.QUAN_THONG] = 1; DevSel = -1; }
            else if (tag == "mt_cv-ky")
            {
                // Một Kỷ Yếu chép từ cuốn đang mang, rồi luyện lại vài tầng để hai hàng tám ấn khác nhau
                DevTab = T_KY; var cv = g.CvWorn; var keep = cv != null ? new List<double>(cv.L) : null;
                if (g.CvRecord() == null) Debug.Log("[LK mt] không chép được Kỷ Yếu: " + g.CvRecordWhy());
                cv = g.CvWorn; if (cv != null && keep != null) { cv.L[0] = keep[0]; cv.L[1] = keep[1]; cv.L[3] = keep[3]; }
                c.Mats[ChanVoData.THU_KY] = 1;
            }
            else if (tag == "mt_cv-tach")
            {
                DevTab = T_TACH; devArm = true;
                foreach (var (grp, lv, jue) in new[] { ("chan", 99, 0), ("cao", 99, 3), ("chan", 71, 0) })
                {
                    var bd = MatTichNguon.Of(grp, c.Branch); if (bd == null) continue;
                    var bk = g.GainBook(bd.Id, false); bk.Lvl = lv;
                    if (jue > 0) foreach (var jq in Jx2Books.JUES.FindAll(x => x.Branch == c.Branch)) { if (bk.Jue.Count >= jue || bk.Jue.Count >= bk.Pg) break; bk.Jue.Add(jq.Id); }
                }
            }
            else if (tag == "mt_cv-tiem") { DevTab = T_TIEM; c.Mats[ChanVoData.TINH_HOA] = 34; }
            g.Refresh(); g.Rev++;
        }

        /// <summary>Màu chữ theo bậc màu của tầng (Hoa Văn Linh Long): đá xám, đồng, bạc, vàng, dung nham</summary>
        internal static string GradeColor(int grade) => grade switch { 1 => "#d9a066", 2 => "#d8e2ea", 3 => "#ffd75a", 4 => "#ff7a4a", _ => Theme.TX4 };

        /* ---------- Lệnh (DevShot gọi các hàm này như bấm nút) ---------- */

        /// <summary>Đổi tab: rời tab Tách sách là bỏ lần bấm Tách thứ nhất</summary>
        internal void SetTab(int k) { if (tab == k) return; tab = k; armed = 0; Host?.Refresh(); }
        /// <summary>Bấm Tách cuốn uid: lần đầu chỉ hỏi lại, lần hai mới tách; không được thì báo lý do</summary>
        internal void TapSplit(Game g, double uid)
        {
            var w = g.CvSplitWhy(uid);
            if (w != null) { armed = 0; App?.Hud?.Toast(w); Host?.Refresh(); return; }
            if (armed != uid) { armed = uid; Host?.Refresh(); return; }
            armed = 0; g.CvSplit(uid); Host?.Refresh();
        }
        void Run(string why, Action go) { if (why != null) App.Hud.Toast(why); else go(); Host.Refresh(); }

        public override void Render(Game g)
        {
            var c = g.C; Theme.Use(c.Sect); live = this;
            bool sheet = Sheet, tall = sheet && Tall; d = MtUi.Pick(Host, sheet, tall);
            llLbl = tvLbl = ptsLbl = null; llFill = ptsFill = null;
            var root = MtUi.Root(d, sheet);
            var tabs = MtUi.Tabs(d, MatTichTalk.CV_TABS, tab, SetTab);
            root.Add(MtUi.Header(d, d.Small ? MatTichTalk.TITLE_CV_SHORT : MatTichTalk.TITLE_CV, tabs, null, () => Host.Close()));
            var inner = MtUi.El(); inner.style.flexGrow = 1; inner.style.flexShrink = 1; inner.style.minHeight = 0;
            inner.style.paddingLeft = inner.style.paddingRight = d.PadX; inner.style.paddingTop = d.PadT; inner.style.paddingBottom = d.PadB;
            root.Add(inner);
            if (tab == T_KY) KyTab(g, inner); else if (tab == T_TACH) SplitTab(g, inner); else if (tab == T_TIEM) ShopTab(g, inner); else LayerTab(g, inner);
            root.Add(MtUi.Corners());
            Body.Add(root);
            Frame(g);
        }

        public override void Frame(Game g)
        {
            var c = g.C;
            if (llLbl != null) llLbl.text = string.Format(MatTichTalk.LL, Fmt.Num(c.LichLuyen), Fmt.Num(ChanVoData.LL_MAX));
            if (tvLbl != null) tvLbl.text = string.Format(MatTichTalk.TV, Fmt.Num(Math.Floor(c.TuVi)));
            if (llFill != null) llFill.style.width = Length.Percent((float)Math.Min(1, c.LichLuyen / ChanVoData.LL_MAX) * 100);
            var cv = g.CvWorn; var a = g.CvAppWorn; int n = g.CvTraining;
            if (cv != null && a != null && n > 0)
            {
                double need = Math.Max(1, ChanVoData.Need(a, cv, n));
                if (ptsLbl != null) ptsLbl.text = string.Format(MatTichTalk.FEEDING, Fmt.Num(cv.Pts), Fmt.Num(need));
                if (ptsFill != null) ptsFill.style.width = Length.Percent((float)Math.Min(1, cv.Pts / need) * 100);
            }
        }

        /* =================== Tám tầng =================== */

        void LayerTab(Game g, VisualElement inner)
        {
            var c = g.C; var cv = g.CvWorn; var app = g.CvAppWorn;
            // Chưa thăng hoa: vòng mờ theo bảng tám tầng của hệ phái người chơi
            var show = app ?? ChanVoData.AppOfRoute(ChanVoData.RouteOf(c.Branch));
            if (sel < 0)
            {
                sel = g.CvTraining > 0 ? g.CvTraining - 1 : 0;
                if (cv != null && app != null && g.CvTraining <= 0) for (int i = 0; i < ChanVoData.TRAIN; i++) if (cv.L[i] < app.L[i].Hi) { sel = i; break; }
            }
            inner.style.flexDirection = d.Port ? FlexDirection.Column : FlexDirection.Row;
            var cot = MtUi.El(); cot.style.flexGrow = 1; cot.style.flexShrink = 1; cot.style.flexBasis = 0; cot.style.minWidth = 0; cot.style.minHeight = 0;
            if (d.Port) cot.style.marginBottom = d.Gap2; else cot.style.marginRight = d.Gap;
            inner.Add(cot);
            cot.Add(Ring(g, show, cv));
            var ll = LichLuyen(g); ll.style.marginTop = d.Gap2; cot.Add(ll);
            var ben = MtUi.Box(); ben.style.flexShrink = 0;
            if (d.Port) ben.style.height = d.BenH; else ben.style.width = d.BenW;
            inner.Add(ben);
            if (cv == null || app == null) AscendCol(g, ben, show);
            else if (sel >= ChanVoData.TRAIN) L8Col(g, ben, app, cv);
            else LayerCol(g, ben, app, cv, sel + 1);
        }

        /// <summary>
        /// Vòng tám tầng: nền KinhMach/nen, elip và tia nối (tầng tối đa có tia sáng vào tâm), bảy ấn đặt đều quanh tâm, tâm là tầng 8. Vị trí tính
        /// theo cỡ khung lúc dựng xong (GeometryChangedEvent) như mẫu: ấn s = min(84, 15% cao, 13% rộng), elip theo khung
        /// </summary>
        VisualElement Ring(Game g, CvApp a, ChanVo cv)
        {
            var box = MtUi.El(); box.style.flexGrow = 1; box.style.flexShrink = 1; box.style.minHeight = d.Port ? 300 : 0; box.style.overflow = Overflow.Hidden;
            box.style.backgroundColor = C("#04202b"); Border(box, "#2f5a63", 1);
            var nen = ItemArt.UiPiece("KinhMach/nen");
            if (nen != null)
            {
                var bg = MtUi.El(); Abs(bg, -34, -34, -34, -34); bg.style.backgroundImage = new StyleBackground(nen); bg.style.unityBackgroundScaleMode = ScaleMode.ScaleAndCrop; box.Add(bg);
                var dim = MtUi.El(); Abs(dim, 0, 0, 0, 0); dim.style.backgroundColor = C("#02101a", 0.5f); box.Add(dim);
            }
            if (a == null) return box;
            var lay = MtUi.El(); Abs(lay, 0, 0, 0, 0); box.Add(lay);
            if (cv == null) lay.style.opacity = 0.42f;
            var lv = cv != null ? cv.L : new List<double>(new double[ChanVoData.LAYERS]);
            int training = g.CvTraining;
            float lastW = -1, lastH = -1;
            box.RegisterCallback<GeometryChangedEvent>(ev =>
            {
                float W = ev.newRect.width, H = ev.newRect.height;
                if (W < 40 || H < 40 || (Mathf.Abs(W - lastW) < 1 && Mathf.Abs(H - lastH) < 1)) return;
                lastW = W; lastH = H; lay.Clear(); BuildRing(lay, a, lv, training, cv != null, W, H);
            });
            return box;
        }

        void BuildRing(VisualElement lay, CvApp a, IList<double> lv, int training, bool live, float W, float H)
        {
            // Cầm dọc nhãn hẹp, tên dài xuống ba dòng: chừa thêm chỗ dưới hai ấn đáy
            float s = Mathf.Min(84, H * 0.15f, W * 0.13f), cx = W / 2, cy = H / 2 - 6, ry = H / 2 - s / 2 - (d.Port ? 46 : 32);
            float rx = Mathf.Min(W / 2 - s / 2 - 62, ry * 1.75f), r = Mathf.Max(18, Mathf.Min(H * 0.19f, W * 0.16f, ry - s / 2 - 12));
            var pos = new Vector2[ChanVoData.TRAIN];
            for (int i = 0; i < ChanVoData.TRAIN; i++) { float ang = (-90 + i * 360f / ChanVoData.TRAIN) * Mathf.Deg2Rad; pos[i] = new Vector2(cx + rx * Mathf.Cos(ang), cy + ry * Mathf.Sin(ang)); }
            // Elip và tia nối
            var lines = MtUi.El(); Abs(lines, 0, 0, 0, 0);
            lines.generateVisualContent += mgc =>
            {
                var p = mgc.painter2D; p.lineJoin = LineJoin.Round; p.lineCap = LineCap.Round;
                p.strokeColor = C("#3c6d78", 0.7f); p.lineWidth = 1.4f; p.BeginPath();
                for (int k = 0; k <= 72; k++) { float t = k * Mathf.PI * 2 / 72; var q = new Vector2(cx + rx * Mathf.Cos(t), cy + ry * Mathf.Sin(t)); if (k == 0) p.MoveTo(q); else p.LineTo(q); }
                p.Stroke();
                for (int i = 0; i < ChanVoData.TRAIN; i++)
                {
                    bool mx = lv[i] >= a.L[i].Hi;
                    p.strokeColor = mx ? C(MtUi.Grade(4), 0.9f) : C("#3c6d78", 0.55f); p.lineWidth = mx ? 3 : 1.4f;
                    p.BeginPath(); p.MoveTo(new Vector2(cx, cy)); p.LineTo(pos[i]); p.Stroke();
                }
            };
            lay.Add(lines);
            // Tâm: tầng 8
            double v8 = lv[ChanVoData.TRAIN]; var ly8 = a.L[ChanVoData.TRAIN];
            string c8 = live && sel == ChanVoData.TRAIN ? "#fff3c4" : v8 > 0 ? MtUi.Grade(ChanVoData.Grade(ly8.Lo, ly8.Hi, v8)) : "#6d8a92";
            var ctr = MtUi.El(true); Abs(ctr, cx - r, cy - r); ctr.style.width = ctr.style.height = r * 2; Radius(ctr, r); Border(ctr, c8, 1, 2);
            ctr.style.backgroundColor = C("#0a2a36");
            var thien = ItemArt.UiPiece("KinhMach/thien_1");
            if (thien != null)
            {
                var pic = MtUi.El(); Abs(pic, 2, 2, 2, 2); Radius(pic, r - 2); pic.style.backgroundImage = new StyleBackground(thien); pic.style.unityBackgroundScaleMode = ScaleMode.ScaleAndCrop;
                if (v8 <= 0) pic.style.unityBackgroundImageTintColor = new Color(0.5f, 0.5f, 0.5f, 1);
                ctr.Add(pic);
            }
            var tag = MtUi.Txt(string.Format(MatTichTalk.L8_TAG, Fmt.Num(v8), ly8.Hi), 14, c8, true, false); tag.style.position = Position.Absolute; tag.style.bottom = -12;
            tag.style.alignSelf = Align.Center; tag.style.backgroundColor = C("#0a2a36"); Border(tag, c8, 1, 1.5f); Radius(tag, 3); tag.style.paddingLeft = tag.style.paddingRight = 12; tag.style.paddingTop = tag.style.paddingBottom = 1;
            ctr.style.alignItems = Align.Center; ctr.Add(tag);
            ctr.AddManipulator(new Clickable(() => { sel = ChanVoData.TRAIN; Host.Refresh(); }));
            lay.Add(ctr);
            // Bảy ấn
            for (int i = 0; i < ChanVoData.TRAIN; i++) lay.Add(SealEl(a, i, lv[i], pos[i], s, training == i + 1 && live, live));
        }

        /// <summary>
        /// Một ấn tầng: đĩa tối viền xám, vòng ngoài đầy dần theo cấp màu bậc, lục giác giữa, số tầng; nhãn tầng (tầng 1 bên phải ấn, sáu tầng kia
        /// dưới ấn) tên ngắn và cấp; đang chọn có viền sáng, đang tu luyện có vòng nét đứt xanh
        /// </summary>
        VisualElement SealEl(CvApp a, int i, double v, Vector2 at, float s, bool train, bool live)
        {
            var ly = a.L[i]; int gr = v > 0 ? ChanVoData.Grade(ly.Lo, ly.Hi, v) : 0; var col = C(MtUi.Grade(gr)); bool chosen = live && sel == i;
            float p = v > 0 ? Mathf.Max(0.04f, (float)((v - ly.Lo) / Math.Max(1, ly.Hi - ly.Lo))) : 0;
            var e = MtUi.El(true); Abs(e, at.x - s / 2, at.y - s / 2); e.style.width = e.style.height = s;
            e.generateVisualContent += mgc =>
            {
                var pt = mgc.painter2D; var o = new Vector2(s / 2, s / 2); float k = s / 100f, rr = 44 * k;
                pt.fillColor = C("#041a23", 0.92f); pt.BeginPath(); pt.Arc(o, rr, Angle.Degrees(0), Angle.Degrees(360)); pt.Fill();
                pt.lineWidth = 8 * k; pt.strokeColor = C("#24414a"); pt.BeginPath(); pt.Arc(o, rr, Angle.Degrees(0), Angle.Degrees(360)); pt.Stroke();
                if (p > 0) { pt.strokeColor = col; pt.BeginPath(); pt.Arc(o, rr, Angle.Degrees(-90), Angle.Degrees(-90 + 360 * Mathf.Min(1, p))); pt.Stroke(); }
                // Lục giác
                pt.BeginPath(); pt.MoveTo(new Vector2(50 * k, 14 * k)); pt.LineTo(new Vector2(81 * k, 32 * k)); pt.LineTo(new Vector2(81 * k, 68 * k));
                pt.LineTo(new Vector2(50 * k, 86 * k)); pt.LineTo(new Vector2(19 * k, 68 * k)); pt.LineTo(new Vector2(19 * k, 32 * k)); pt.ClosePath();
                if (gr > 0) { var f = col; f.a = 0.16f; pt.fillColor = f; pt.Fill(); }
                var sc = col; sc.a = 0.6f; pt.strokeColor = sc; pt.lineWidth = 1.5f * k; pt.Stroke();
                if (chosen)
                {
                    var gl = C("#ffe6a8", 0.35f); pt.strokeColor = gl; pt.lineWidth = 6; pt.BeginPath(); pt.Arc(o, s / 2 + 6, Angle.Degrees(0), Angle.Degrees(360)); pt.Stroke();
                    pt.strokeColor = C("#fff3c4"); pt.lineWidth = 2; pt.BeginPath(); pt.Arc(o, s / 2 + 6, Angle.Degrees(0), Angle.Degrees(360)); pt.Stroke();
                }
                if (train)
                {
                    pt.strokeColor = C(MtUi.GOOD); pt.lineWidth = 2;
                    for (int q = 0; q < 18; q++) { float a0 = q * 20; pt.BeginPath(); pt.Arc(o, s / 2 + 5, Angle.Degrees(a0), Angle.Degrees(a0 + 11)); pt.Stroke(); }
                }
            };
            var num = Lbl((i + 1).ToString(), Mathf.RoundToInt(s * 0.4f), MtUi.Grade(gr), true); Abs(num, 0, 0, 0, 0); num.style.unityTextAlign = TextAnchor.MiddleCenter;
            num.style.unityTextOutlineWidth = 1; num.style.unityTextOutlineColor = Color.black; num.pickingMode = PickingMode.Ignore; e.Add(num);
            // Nhãn: tầng 1 bên phải ấn, sáu tầng kia dưới ấn
            var nh = MtUi.El(); nh.style.position = Position.Absolute;
            float w = d.Port ? 104 : 170;
            if (i == 0) { nh.style.left = s + 9; nh.style.top = s / 2 - 17; nh.style.width = w; }
            else { nh.style.top = s + 7; nh.style.left = s / 2 - w / 2; nh.style.width = w; nh.style.alignItems = Align.Center; }
            var n1 = MtUi.Txt(ChanVoData.Label(ly), d.FRing, "#d5e2e6", true); n1.style.unityTextOutlineWidth = 1; n1.style.unityTextOutlineColor = new Color(0, 0, 0, 0.9f);
            var n2 = MtUi.Txt(v > 0 ? $"{Fmt.Num(v)}/{ly.Hi}" : MatTichTalk.NOT_YET, d.FRing, MtUi.Grade(gr), true); n2.style.unityTextOutlineWidth = 1; n2.style.unityTextOutlineColor = new Color(0, 0, 0, 0.9f);
            if (i != 0) { n1.style.unityTextAlign = TextAnchor.UpperCenter; n2.style.unityTextAlign = TextAnchor.UpperCenter; }
            nh.Add(n1); nh.Add(n2); e.Add(nh);
            int ii = i; e.AddManipulator(new Clickable(() => { sel = ii; Host.Refresh(); }));
            return e;
        }

        /// <summary>Thanh lịch luyện: lịch luyện hiện có trên trần, tu vi, thanh xanh, câu tỉ lệ đổi; ấn +10, +100, Đổi đầy, Hồn Thạch (khi có)</summary>
        VisualElement LichLuyen(Game g)
        {
            var c = g.C; var box = MtUi.Box(); box.style.flexDirection = FlexDirection.Row; box.style.alignItems = Align.Center; box.style.flexShrink = 0;
            box.style.paddingLeft = d.Small ? 10 : 14; box.style.paddingRight = d.Small ? 2 : 6; box.style.paddingTop = box.style.paddingBottom = d.Small ? 2 : 4;
            var l = MtUi.El(); l.style.flexGrow = 1; l.style.flexShrink = 1; l.style.minWidth = 0; l.style.marginRight = 6; box.Add(l);
            var h = Row(); h.style.justifyContent = Justify.SpaceBetween; h.style.alignItems = Align.FlexEnd; l.Add(h);
            llLbl = MtUi.Txt("", d.FLl, "#f6e7bf", true, false); h.Add(llLbl);
            tvLbl = MtUi.Txt("", 13, MtUi.DIM, false, false); tvLbl.style.marginLeft = 6; tvLbl.style.flexShrink = 0; h.Add(tvLbl);
            var bar = MtUi.Bar(l, (float)(c.LichLuyen / ChanVoData.LL_MAX), "#3f95e0", 12, out llFill); bar.style.marginTop = 7; bar.style.marginBottom = 5;
            l.Add(MtUi.Txt(string.Format(MatTichTalk.LL_RATE, Fmt.Num(ChanVoData.LL_RATE)), 13, MtUi.DIM, false, false));
            Button S(string icon, string cap, double n) => MtUi.Seal(d, icon, cap, () => Run(g.CvExchangeWhy(n), () => g.CvExchange(n)), g.CvExchangeWhy(n) == null, MtUi.TX, d.LlSeal, d.LlSealW);
            box.Add(S("them", "+10", 10)); box.Add(S("them", "+100", 100));
            box.Add(MtUi.Seal(d, "mo_het", MatTichTalk.BTN_FULL, () => Run(g.CvExchangeWhy(Math.Max(1, g.CvExchangeMax)), () => g.CvExchange(g.CvExchangeMax)), g.CvExchangeMax >= 1, MtUi.TX, d.LlSeal, d.LlSealW));
            double hon = g.MtGoods(ChanVoData.HON_THACH);
            if (hon > 0) box.Add(MtUi.Seal(d, "cuong_hoa", string.Format(MatTichTalk.BTN_HON, Fmt.Num(hon)), () => Run(g.UseGoodsWhy(ChanVoData.HON_THACH), () => g.UseGoods(ChanVoData.HON_THACH)), g.UseGoodsWhy(ChanVoData.HON_THACH) == null, MtUi.TX, d.LlSeal, d.LlSealW + 10));
            return box;
        }

        /// <summary>Khung cột chi tiết: vùng cuộn trên, chân bảng dưới; trả vùng cuộn và chân bảng</summary>
        (VisualElement Body, VisualElement Foot) Col(VisualElement ben)
        {
            var sc = MtUi.Scroller(); ben.Add(sc);
            var body = MtUi.El(); body.style.paddingLeft = body.style.paddingRight = d.Small ? 10 : 14; body.style.paddingTop = d.Small ? 7 : 12; body.style.paddingBottom = 6; sc.Add(body);
            var foot = Row(); foot.style.alignItems = Align.Center; foot.style.flexShrink = 0; foot.style.minHeight = d.Foot;
            foot.style.borderTopWidth = 1; foot.style.borderTopColor = C(MtUi.SUB); foot.style.paddingLeft = d.Small ? 10 : 16; foot.style.paddingRight = d.Small ? 6 : 10; foot.style.paddingTop = 5; foot.style.paddingBottom = 4;
            ben.Add(foot);
            return (body, foot);
        }
        VisualElement H4(string t, string col, string small)
        {
            var h = Row(); h.style.justifyContent = Justify.SpaceBetween; h.style.alignItems = Align.FlexEnd;
            h.Add(MtUi.Txt(t, d.FH4, col, true, false));
            if (small != null) { var s = MtUi.Txt(small, d.Small ? 13 : 14, MtUi.DIM, false, false); s.style.marginLeft = 8; h.Add(s); }
            return h;
        }
        static VisualElement FootText(VisualElement foot, string t, string col, int fs, bool bold = false)
        {
            var l = MtUi.Txt(t ?? "", fs, col, bold); l.style.flexGrow = 1; l.style.flexShrink = 1; l.style.minWidth = 0; l.style.marginRight = 8; foot.Add(l);
            return l;
        }
        void Unfit(Game g, VisualElement body)
        {
            if (g.CvWorn != null && !g.CvFits) { var w = MtUi.Txt("Chân Võ Bảo Điển đang trang bị không phù hợp với lưu phái của bạn! Tám tầng không có tác dụng tới khi về đúng hệ phái lúc thăng hoa.", d.FSm, Theme.NG, true); w.style.marginBottom = 6; body.Add(w); }
        }

        /// <summary>Cột chi tiết một tầng 1–7: thanh ba đoạn Đồng, Bạc, Vàng, cấp trên khoảng, tác dụng hiện tại và tối đa, giá mỗi lần, số lần trượt; ấn Tu luyện hay Thôi luyện</summary>
        void LayerCol(Game g, VisualElement ben, CvApp a, ChanVo cv, int n)
        {
            var ly = a.L[n - 1]; double v = cv.L[n - 1]; int gr = v > 0 ? ChanVoData.Grade(ly.Lo, ly.Hi, v) : 0; string col = MtUi.Grade(gr);
            bool mx = v >= ly.Hi, lu = g.CvTraining == n;
            var (body, foot) = Col(ben);
            Unfit(g, body);
            body.Add(H4(string.Format(MatTichTalk.LAYER, n), col, ChanVoData.GradeName(gr)));
            // Thanh ba đoạn: mỗi đoạn một phần ba khoảng cấp, màu đồng, bạc, vàng (tối đa thì dung nham cả ba)
            var dai = Row(); dai.style.height = 22; dai.style.marginTop = 7; dai.style.marginBottom = 4; body.Add(dai);
            for (int k = 1; k <= 3; k++)
            {
                float fr = v > 0 ? Mathf.Clamp01((float)((v - ly.Lo) * 3 / Math.Max(1, ly.Hi - ly.Lo)) - (k - 1)) : 0;
                var seg = MtUi.El(); seg.style.flexGrow = 1; seg.style.flexBasis = 0; seg.style.alignSelf = Align.Stretch; seg.style.backgroundColor = C("#16232a"); seg.style.overflow = Overflow.Hidden; if (k > 1) seg.style.marginLeft = 2;
                var fl = MtUi.El(); Abs(fl, 0, 0, null, 0); fl.style.width = Length.Percent(fr * 100); fl.style.backgroundColor = C(mx ? MtUi.Grade(4) : MtUi.Grade(k)); seg.Add(fl);
                dai.Add(seg);
            }
            var nh = Row(); nh.style.justifyContent = Justify.SpaceBetween; nh.style.marginBottom = 6; body.Add(nh);
            nh.Add(MtUi.Txt(ly.Lo.ToString(), 13, MtUi.DIM, false, false)); nh.Add(MtUi.Txt("Cấp " + Fmt.Num(v), 13, col, true, false)); nh.Add(MtUi.Txt(ly.Hi.ToString(), 13, MtUi.DIM, false, false));
            body.Add(MtUi.Sm(d, MatTichTalk.NOW, v > 0 ? ChanVoData.Text(ly, v) : MatTichTalk.NOT_YET, v > 0 ? MtUi.GOOD : MtUi.DIM));
            body.Add(MtUi.Sm(d, MatTichTalk.MAX, ChanVoData.Text(ly, ly.Hi)));
            if (!mx)
            {
                body.Add(MtUi.Sm(d, MatTichTalk.COST, string.Format(MatTichTalk.COST_LL, Fmt.Num(ly.Need))));
                body.Add(v > 0 ? MtUi.Sm(d, MatTichTalk.FAILS, string.Format(MatTichTalk.FAILS_N, Fmt.Num(cv.F[n - 1]), ChanVoData.Pity(ly.Lo, ly.Hi, v))) : MtUi.Sm(d, MatTichTalk.FIRST, MatTichTalk.FIRST_OK));
            }
            if (!ChanVoData.Live(ly)) { var nl = MtUi.Txt("Tầng này chưa có tác dụng trong bản này (game chưa có bảng chỉnh chiêu của engine hay chưa có chiêu).", d.FSm - 1, Theme.BON); nl.style.marginTop = 4; body.Add(nl); }
            if (lu)
            {
                var bar = MtUi.Bar(body, 0, "#5fbf48", 12, out ptsFill); bar.style.marginTop = 8; bar.style.marginBottom = 4;
                ptsLbl = MtUi.Txt("", 13, MtUi.DIM); body.Add(ptsLbl);
            }
            string why = mx || lu ? null : g.CvTrainWhy(n);
            if (mx) FootText(foot, MatTichTalk.LAYER_FULL, MtUi.GOOD, d.FFoot, true);
            else if (why != null) FootText(foot, why, MtUi.BAD, d.FFoot, true);
            else FootText(foot, v > 0 || lu ? MatTichTalk.TRAIN_NOTE : "", MtUi.DIM, d.FFoot);
            if (mx) return;
            if (lu) foot.Add(MtUi.Seal(d, "dung_lai", MatTichTalk.BTN_STOP, () => { g.CvTrain(0); Host.Refresh(); }, true));
            else foot.Add(MtUi.Seal(d, "luyen_ky", MatTichTalk.BTN_TRAIN, () => Run(g.CvTrainWhy(n), () => g.CvTrain(n)), why == null));
        }

        /// <summary>Cột chi tiết tầng 8: tác dụng hiện tại, khi đủ bảy tầng, câu tầng 8, số tầng đã tối đa</summary>
        void L8Col(Game g, VisualElement ben, CvApp a, ChanVo cv)
        {
            var ly = a.L[ChanVoData.TRAIN]; double v = cv.L[ChanVoData.TRAIN]; int gr = v > 0 ? ChanVoData.Grade(ly.Lo, ly.Hi, v) : 0;
            var (body, foot) = Col(ben);
            Unfit(g, body);
            body.Add(H4(string.Format(MatTichTalk.LAYER, ChanVoData.LAYERS), MtUi.Grade(gr), ChanVoData.GradeName(gr)));
            var s1 = MtUi.Sm(d, MatTichTalk.NOW, v > 0 ? ChanVoData.Text(ly, v) : MatTichTalk.NONE, v > 0 ? MtUi.GOOD : MtUi.DIM); s1.style.marginTop = 8; body.Add(s1);
            body.Add(MtUi.Sm(d, MatTichTalk.L8_ALL, ChanVoData.Text(ly, ly.Hi)));
            var dn = MtUi.Txt(MatTichTalk.L8_NOTE, d.FDan, MtUi.LORE); dn.style.marginTop = 10; body.Add(dn);
            if (!ChanVoData.Live(ly)) { var nl = MtUi.Txt("Tầng này chưa có tác dụng trong bản này (game chưa có bảng chỉnh chiêu của engine hay chưa có chiêu).", d.FSm - 1, Theme.BON); nl.style.marginTop = 4; body.Add(nl); }
            FootText(foot, string.Format(MatTichTalk.L8_COUNT, ChanVoData.MaxCount(a, cv), ChanVoData.TRAIN), MtUi.DIM, d.FFoot);
        }

        /// <summary>Cột thăng hoa khi cuốn đang mang chưa thăng hoa: thẻ cuốn, lời dẫn Quán Thông Quyển, hệ phái Chân Võ; Quán Thông Quyển có/cần và ấn Thăng hoa</summary>
        void AscendCol(Game g, VisualElement ben, CvApp show)
        {
            var b = g.BookWorn; var bd = b == null ? null : Jx2Books.Book(b.N);
            var (body, foot) = Col(ben);
            body.Add(H4(MatTichTalk.ASCEND, Theme.Q[4], null));
            var card = Card(bd != null ? ItemArt.BookIcon(bd) : null, bd != null ? SkillsPanel.TierColor(bd.Grp) : MtUi.CELL_BD, null, false, d.Small ? 44 : 52);
            card.Root.style.marginTop = 8; card.Root.style.marginBottom = 8; body.Add(card.Root);
            card.Text.Add(MtUi.Txt(bd?.Name ?? MatTichTalk.NO_BOOK, d.FCard - 2, bd != null ? SkillsPanel.TierColor(bd.Grp) : MtUi.DIM, true));
            if (bd != null) card.Text.Add(MtUi.Txt(string.Format(MatTichTalk.WORN, Fmt.Num(b.Lvl), Jx2Books.MAX_LV), d.FCardP, MtUi.CAP));
            var dl = MtUi.Txt(ItemLooks.Goods(ChanVoData.QUAN_THONG)?.Desc, d.FDan, MtUi.LORE); dl.style.marginBottom = 8; body.Add(dl);
            body.Add(MtUi.Sm(d, MatTichTalk.ASC_ROUTE, show?.Name ?? "—"));
            body.Add(MtUi.Sm(d, MatTichTalk.ASC_KEEP, MatTichTalk.ASC_KEEP_V));
            double qt = g.MtGoods(ChanVoData.QUAN_THONG); string why = g.CvAscendWhy();
            var ov = MtUi.Ov(d, ItemArt.Goods(ChanVoData.QUAN_THONG, true), ItemLooks.Goods(ChanVoData.QUAN_THONG)?.Name, $"{Fmt.Num(qt)}/1", qt < 1); ov.style.marginRight = 8; foot.Add(ov);
            FootText(foot, why, MtUi.BAD, d.FFoot - 1, true);
            foot.Add(MtUi.Seal(d, "cuong_hoa", MatTichTalk.ASCEND, () => Run(g.CvAscendWhy(), () => g.CvAscend()), why == null));
        }

        /* =================== Ba tab còn lại =================== */

        /// <summary>Thẻ một món: ô tranh viền màu q (số trên ô), cột chữ; bảng thêm ô, ấn vào bên phải</summary>
        (VisualElement Root, VisualElement Text) Card(Texture2D tex, string q, string num, bool bad, float size = 0)
        {
            var r = Row(); r.style.alignItems = Align.Center; r.style.borderLeftWidth = r.style.borderRightWidth = r.style.borderTopWidth = r.style.borderBottomWidth = 1;
            r.style.borderLeftColor = r.style.borderRightColor = r.style.borderTopColor = r.style.borderBottomColor = C(MtUi.LINE); r.style.backgroundColor = C("#0d191d");
            r.style.paddingLeft = r.style.paddingRight = d.CardPad + 2; r.style.paddingTop = r.style.paddingBottom = d.CardPad; r.style.flexShrink = 0;
            var cell = MtUi.Cell(tex, q, size > 0 ? size : d.Card, num, bad, d.FOvNum); cell.style.marginRight = d.Small ? 9 : 14; r.Add(cell);
            var t = MtUi.El(); t.style.flexGrow = 1; t.style.flexShrink = 1; t.style.minWidth = 0; t.style.marginRight = 8; r.Add(t);
            return (r, t);
        }
        (ScrollView Sc, VisualElement List) Trong(VisualElement parent)
        {
            var sc = MtUi.Scroller(); parent.Add(sc);
            var l = MtUi.El(); l.style.paddingLeft = l.style.paddingRight = d.Small ? 10 : 18; l.style.paddingTop = d.Small ? 8 : 14; l.style.paddingBottom = d.Small ? 8 : 14; sc.Add(l);
            return (sc, l);
        }
        void Gap(VisualElement e) => e.style.marginBottom = d.Small ? 6 : 10;

        /// <summary>Tab Kỷ Yếu: thẻ chép ra (Chân Võ Thủ Ký có/cần, tám ấn của cuốn đang mang), từng Kỷ Yếu (lời dẫn, tám ấn, ấn Chép vào), câu chép vào</summary>
        void KyTab(Game g, VisualElement inner)
        {
            var c = g.C; var box = MtUi.Box(); box.style.flexGrow = 1; inner.Add(box);
            var (_, list) = Trong(box);
            var b = g.BookWorn; var bd = b == null ? null : Jx2Books.Book(b.N); var cv = g.CvWorn; var app = g.CvAppWorn;
            double tk = g.MtGoods(ChanVoData.THU_KY); string rw = g.CvRecordWhy();
            var rec = Card(ItemArt.Goods(ChanVoData.THU_KY, false), "#4fb2ff", $"{Fmt.Num(tk)}/1", tk < 1); Gap(rec.Root); list.Add(rec.Root);
            rec.Text.Add(MtUi.Txt(MatTichTalk.RECORD_TITLE, d.FCard, "#4fb2ff", true));
            if (cv != null && bd != null) { rec.Text.Add(MtUi.Txt(string.Format(MatTichTalk.RECORD, bd.Name), d.FCardP, MtUi.CAP)); rec.Text.Add(MtUi.Tam8(app, cv.L, d.Small ? 22 : 26)); }
            if (rw != null) rec.Text.Add(MtUi.Txt(rw, d.FCardP, MtUi.BAD, true));
            rec.Root.Add(MtUi.Seal(d, "ke_lai", MatTichTalk.BTN_RECORD, () => Run(g.CvRecordWhy(), () => g.CvRecord()), rw == null));
            if (c.KyYeu != null)
                foreach (var k in c.KyYeu)
                {
                    double kid = k.Id; var ka = ChanVoData.App((int)k.Cv.App); string aw = g.CvApplyWhy(kid);
                    // Kỷ Yếu chưa có icon client riêng trong atlas: dùng icon Chân Võ Thủ Ký (món chép ra nó)
                    var kc = Card(ItemArt.Goods(ChanVoData.THU_KY, false), "#bc72ff", null, false); Gap(kc.Root); list.Add(kc.Root);
                    kc.Text.Add(MtUi.Txt(ChanVoData.KyName((int)k.Ky), d.FCard, "#bc72ff", true));
                    kc.Text.Add(MtUi.Txt(ChanVoData.KY_DESC, d.FCardP, MtUi.LORE));
                    kc.Text.Add(MtUi.Tam8(ka, k.Cv.L, d.Small ? 22 : 26));
                    if (aw != null) kc.Text.Add(MtUi.Txt(aw, d.FCardP - 1, MtUi.BAD));
                    kc.Root.Add(MtUi.Seal(d, "sau", MatTichTalk.BTN_APPLY, () => Run(g.CvApplyWhy(kid), () => g.CvApply(kid)), aw == null));
                }
            list.Add(MtUi.Txt(MatTichTalk.APPLY_NOTE, 13, MtUi.DIM));
        }

        /// <summary>Tab Tách sách: Chân Quyển trong hành trang (chưa cấp 99 thì mờ), ấn Tách bấm hai lần; chân là số Tinh Hoa mỗi bậc và Tinh Hoa đang có</summary>
        void SplitTab(Game g, VisualElement inner)
        {
            var box = MtUi.Box(); box.style.flexGrow = 1; inner.Add(box);
            var (_, list) = Trong(box);
            // Cuốn tách được (cấp 99) lên đầu, cấp cao trước; cuốn chưa cấp 99 xuống cuối và mờ
            var all = g.CvSplitList(); all.Sort((x, y) => x.Lvl != y.Lvl ? y.Lvl.CompareTo(x.Lvl) : x.Id.CompareTo(y.Id));
            if (all.Count == 0) list.Add(MtUi.Txt(MatTichTalk.SPLIT_NONE, d.FCardP, Theme.TX4));
            foreach (var x in all)
            {
                var xd = Jx2Books.Book(x.N); double uid = x.Id; string why = g.CvSplitWhy(uid); bool full = x.Lvl >= Jx2Books.MAX_LV, arm = armed == uid; int jue = x.Jue?.Count ?? 0;
                string q = SkillsPanel.TierColor(xd.Grp);
                var cd = Card(ItemArt.BookIcon(xd), q, null, false); Gap(cd.Root); list.Add(cd.Root);
                if (!full) cd.Root.style.opacity = 0.5f;
                cd.Text.Add(MtUi.Txt(xd.Name, d.FCard, q, true));
                cd.Text.Add(MtUi.Txt(full ? string.Format(MatTichTalk.SPLIT_OK, Fmt.Num(x.Lvl), Fmt.Num(ChanVoData.SplitOf(xd))) : string.Format(MatTichTalk.SPLIT_LOW, Fmt.Num(x.Lvl), Jx2Books.MAX_LV), d.FCardP, MtUi.CAP));
                if (arm) cd.Text.Add(MtUi.Txt(MatTichTalk.SPLIT_ASK, d.FCardP, MtUi.BAD, true));
                else
                {
                    if (x.Cv != null) cd.Text.Add(MtUi.Txt(MatTichTalk.SPLIT_LOSE_CV, d.FCardP, "#ffd35a"));
                    if (jue > 0) cd.Text.Add(MtUi.Txt(string.Format(MatTichTalk.SPLIT_LOSE_JUE, jue), d.FCardP, "#ffd35a"));
                    if (full && why != null) cd.Text.Add(MtUi.Txt(why, d.FCardP - 1, MtUi.BAD));
                }
                cd.Root.Add(MtUi.Seal(d, "phan_giai", arm ? MatTichTalk.BTN_SPLIT_ARM : MatTichTalk.BTN_SPLIT, () => TapSplit(g, uid), why == null, arm ? MtUi.BAD : MtUi.TX));
            }
            var foot = Row(); foot.style.alignItems = Align.Center; foot.style.flexShrink = 0; foot.style.minHeight = d.Foot; foot.style.borderTopWidth = 1; foot.style.borderTopColor = C(MtUi.SUB);
            foot.style.paddingLeft = d.Small ? 10 : 16; foot.style.paddingRight = d.Small ? 6 : 10; box.Add(foot);
            double S(string grp) => ChanVoData.SplitOf(new BookDef { Grp = grp });
            FootText(foot, string.Format(MatTichTalk.SPLIT_FOOT, Fmt.Num(S("chan")), Fmt.Num(S("cao")), Fmt.Num(S("sieu"))), MtUi.DIM, d.FFoot - 1);
            foot.Add(MtUi.Ov(d, ItemArt.Goods(ChanVoData.TINH_HOA, true), ItemLooks.Goods(ChanVoData.TINH_HOA)?.Name, Fmt.Num(g.MtGoods(ChanVoData.TINH_HOA)), false));
        }

        /// <summary>Tab Tiệm Tinh Hoa: mỗi món một thẻ (lời dẫn, đang có), Tinh Hoa có/cần và ấn Đổi</summary>
        void ShopTab(Game g, VisualElement inner)
        {
            var box = MtUi.Box(); box.style.flexGrow = 1; inner.Add(box);
            var (_, list) = Trong(box);
            double th = g.MtGoods(ChanVoData.TINH_HOA);
            foreach (var (id, cost) in Game.CV_SHOP)
            {
                var gid = id; var look = ItemLooks.Goods(id); string why = g.CvBuyWhy(id);
                var cd = Card(ItemArt.Goods(id, false), Theme.Q[4], null, false); Gap(cd.Root); list.Add(cd.Root);
                cd.Text.Add(MtUi.Txt(look?.Name ?? id, d.FCard, Theme.Q[4], true));
                if (!string.IsNullOrEmpty(look?.Desc)) cd.Text.Add(MtUi.Txt(look.Desc, d.FCardP, MtUi.LORE));
                cd.Text.Add(MtUi.Txt(string.Format(MatTichTalk.HAVE, Fmt.Num(g.MtGoods(id))), d.FCardP, MtUi.CAP));
                var ov = MtUi.Ov(d, ItemArt.Goods(ChanVoData.TINH_HOA, true), ItemLooks.Goods(ChanVoData.TINH_HOA)?.Name, $"{Fmt.Num(th)}/{Fmt.Num(cost)}", th < cost); ov.style.marginRight = 6; cd.Root.Add(ov);
                cd.Root.Add(MtUi.Seal(d, "doi", MatTichTalk.BTN_TRADE, () => Run(g.CvBuyWhy(gid), () => g.CvBuy(gid)), why == null));
            }
        }
    }
}
