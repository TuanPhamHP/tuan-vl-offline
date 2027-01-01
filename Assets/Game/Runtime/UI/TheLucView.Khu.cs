using System;
using System.Collections.Generic;
using LacKiem.Present;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.TtgUi;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Tầng 2 của Tiểu Thế Giới bản 2, màn khu (docs/thiet-ke/giao-dien/tieu-the-gioi-2.md mục 2 tới 7): khung 2688 × 1328 phóng phủ kín
    /// màn, không zoom, chỉ màn dọc kéo ngang được (KhuKeo). Nền nen_&lt;khu&gt;_0, _1 rộng 1344 mỗi mảnh, vật của khu theo cỡ đảo và đúng thứ tự mảng (tòa theo dáng,
    /// Lõi theo cảnh ở Điện Lõi, 60 ô ruộng ở Linh điền), người và thú chen theo chân (TheLucView.People.cs). Biển quảng cáo có câu to
    /// viết trong ô o_chu, cùng lớp với biển nên vật phía trước che được; bấm biển thì câu nhỏ hiện trong bong bóng. Góc trái trên là nút
    /// "‹ Map" và tên khu; khu có màn tính năng thì nút vàng góc phải dưới mở màn đó. Mưa chỉ vẽ ở tầng này.
    /// </summary>
    public sealed partial class TheLucView
    {
        VisualElement khuCam, khuVat, khuBub, khuRain, khuTop, khuMo; Label khuDo;
        TtgKhu khuDef; int khuCo; string khuSig;
        float khuK = 1; Vector2 khuV;
        /// <summary>Màn dọc: tâm nhìn ngang trên khung (đơn vị khung) khi kéo, âm là giữa khung; vào khu mới thì về giữa</summary>
        float khuCx = -1;
        /// <summary>Vật tĩnh của khu theo thứ tự vẽ, kèm chân y (người chen vào giữa)</summary>
        readonly List<(VisualElement e, double y)> khuTinh = new List<(VisualElement, double)>();
        readonly List<double> khuTinhY = new List<double>();
        /// <summary>Biển quảng cáo của khu: phần tử, chữ, câu, cỡ ô chữ</summary>
        readonly List<(VisualElement e, Label l, TtgQuangCao qc, float w, float h)> khuBien = new List<(VisualElement, Label, TtgQuangCao, float, float)>();
        bool khuChuXong;
        /// <summary>Công cụ chụp DevShot: ghi cách chia dòng, cỡ chữ của từng biển vào log</summary>
        public static bool DevLog;

        void KhuUp(Game g)
        {
            var bt = BoTri; var t = g.TL; khuDef = bt?.KhuOf(khuId); khuCo = CoDao(t);
            float kw = bt != null ? (float)bt.KhungW : 2688, kh = bt != null ? (float)bt.KhungH : 1328;
            khuCam = new VisualElement { pickingMode = PickingMode.Ignore }; Ui.Abs(khuCam, 0, 0); khuCam.style.width = kw; khuCam.style.height = kh;
            khuCam.style.transformOrigin = new TransformOrigin(0, 0, 0); khuHost.Add(khuCam);
            // Hai mảnh nền chồng nhau GHEP ở đường ghép giữa (TheLucView.Map.cs)
            for (int x = 0; x < 2; x++)
            {
                var e = Anh(TtgArt.Tex($"nen_{khuId}_{x}")); Ui.Abs(e, x * kw / 2 - x * GHEP, 0); e.style.width = kw / 2 + GHEP; e.style.height = kh; khuCam.Add(e);
            }
            khuVat = new VisualElement { pickingMode = PickingMode.Ignore }; Ui.Abs(khuVat, 0, 0, 0, 0); khuCam.Add(khuVat);
            // Mưa (mua, linh_vu) phủ cả màn, dưới nút; bong bóng lời nói không phóng theo khung để chữ giữ cỡ
            khuRain = new VisualElement { pickingMode = PickingMode.Ignore }; Ui.Abs(khuRain, 0, 0, 0, 0); khuRain.generateVisualContent += DrawRain; khuHost.Add(khuRain);
            khuBub = new VisualElement { pickingMode = PickingMode.Ignore }; Ui.Abs(khuBub, 0, 0, 0, 0); khuHost.Add(khuBub);
            // Thước đo chữ biển: Oswald 600, ẩn
            khuDo = Chu("", 100); khuDo.style.position = Position.Absolute; khuDo.style.visibility = Visibility.Hidden; khuDo.style.left = -5000; khuHost.Add(khuDo);
            khuSig = null; KhuVat(g);
            // Góc trái trên: về map, tên khu; góc phải dưới: nút vàng mở màn tính năng (mục 4 điểm 1 của kế hoạch: theo tài liệu)
            var top = khuTop = Ui.Row(); Ui.Abs(top, 28, 24); top.pickingMode = PickingMode.Ignore; top.style.alignItems = Align.Center;
            top.Add(NutA("‹ Map", GoMap));
            var ten = Giay(4, 20); ten.pickingMode = PickingMode.Position; ten.AddToClassList(CTL); ten.style.marginLeft = 16; ten.style.paddingLeft = ten.style.paddingRight = 22; ten.style.paddingTop = 3; ten.style.paddingBottom = 5;
            ten.Add(Chu(khuDef?.Ten ?? khuId, 34)); top.Add(ten); khuHost.Add(top);
            if (khuDef?.Nut != null)
            {
                var mo = khuMo = NutA(khuDef.Nut, () => OpenMan(khuId), vang: true); Ui.Abs(mo, null, null, 28, 28); khuHost.Add(mo);
            }
            khuHost.RegisterCallback<GeometryChangedEvent>(KhuGeo);
            if (!khuKeoOn) { khuKeoOn = true; KhuKeo(); }
            khuCx = -1; KhuFit();
            NguoiUp(g);
        }

        void KhuDown()
        {
            khuHost.UnregisterCallback<GeometryChangedEvent>(KhuGeo);
            NguoiDown();
            khuPtr = -1; khuCam = khuVat = khuBub = khuRain = khuTop = khuMo = null; khuDo = null; khuDef = null; khuTinh.Clear(); khuTinhY.Clear(); khuBien.Clear(); bienBong = null; bienBongCua = null;
            ArtRelease(TtgArt.NenGroup(khuId));
        }

        void KhuGeo(GeometryChangedEvent e) => KhuFit();

        /// <summary>
        /// Phóng khung phủ kín màn, đặt giữa (màn khác tỉ lệ 2,02 : 1 thì cắt đều hai bên). Màn dọc chỉ thấy khoảng một phần tư bề ngang khung
        /// nên cho kéo ngang (KhuKeo), giữ tâm nhìn khuCx qua các lần đổi cỡ màn
        /// </summary>
        void KhuFit()
        {
            var bt = BoTri; float w = khuHost.resolvedStyle.width, h = khuHost.resolvedStyle.height;
            if (khuCam == null || bt == null || float.IsNaN(w) || float.IsNaN(h) || w < 2 || h < 2) return;
            khuK = (float)bt.PhuMan(w, h);
            float cx = IsDoc(w, h) && khuCx >= 0 ? khuCx : (float)bt.KhungW / 2;
            khuV = new Vector2((float)TtgBoTri.KepDich(w / 2 - cx * khuK, bt.KhungW * khuK, w), (h - (float)bt.KhungH * khuK) / 2);
            khuCam.style.translate = new Translate(khuV.x, khuV.y); khuCam.style.scale = new Scale(new Vector3(khuK, khuK, 1));
            float k = CtlK; Phong(khuTop, k, 0, 0); Phong(khuMo, k, 100, 100);
            BienHit(); BienBongDat();
        }

        bool khuKeoOn; int khuPtr = -1; float khuDi, khuX0; bool khuKeo;
        /// <summary>
        /// Kéo ngang màn khu khi cầm dọc: chạm xuống chưa giữ con trỏ, quá TAP_SLOP mới giữ và kéo (chạm biển vẫn hiện câu nhỏ); nút của tầng
        /// (‹ Map, nút vàng) không kéo. Màn ngang giữ như thiết kế: không kéo
        /// </summary>
        void KhuKeo()
        {
            khuHost.RegisterCallback<PointerDownEvent>(e =>
            {
                if (tang != Tang.Khu || Busy || khuCam == null || khuPtr >= 0 || !IsDoc(khuHost.resolvedStyle.width, khuHost.resolvedStyle.height)) return;
                for (var p = e.target as VisualElement; p != null; p = p.parent) if (p == khuTop || p == khuMo) return;
                khuPtr = e.pointerId; khuDi = 0; khuKeo = false; khuX0 = khuHost.WorldToLocal(e.position).x;
            }, TrickleDown.TrickleDown);
            khuHost.RegisterCallback<PointerMoveEvent>(e =>
            {
                if (e.pointerId != khuPtr || khuCam == null || BoTri == null) return;
                float x = khuHost.WorldToLocal(e.position).x, dx = x - khuX0; khuX0 = x; khuDi += Mathf.Abs(dx);
                if (!khuKeo) { if (khuDi <= TAP_SLOP) return; khuKeo = true; khuHost.CapturePointer(khuPtr); }
                float w = khuHost.resolvedStyle.width;
                khuV.x = (float)TtgBoTri.KepDich(khuV.x + dx, BoTri.KhungW * khuK, w); khuCx = (w / 2 - khuV.x) / khuK;
                khuCam.style.translate = new Translate(khuV.x, khuV.y); BienBongDat();
            }, TrickleDown.TrickleDown);
            void Up(int id)
            {
                if (id != khuPtr) return;
                khuPtr = -1; if (khuHost.HasPointerCapture(id)) khuHost.ReleasePointer(id);
            }
            khuHost.RegisterCallback<PointerUpEvent>(e => { bool keo = khuKeo && e.pointerId == khuPtr; Up(e.pointerId); if (keo) e.StopPropagation(); }, TrickleDown.TrickleDown);
            khuHost.RegisterCallback<PointerCancelEvent>(e => Up(e.pointerId));
            khuHost.RegisterCallback<PointerCaptureOutEvent>(e => Up(e.pointerId));
        }

        /// <summary>Điểm của khung ra tọa độ màn (đơn vị khuHost)</summary>
        Vector2 KhuMan(double x, double y) => new Vector2(khuV.x + (float)x * khuK, khuV.y + (float)y * khuK);

        /// <summary>Vật của khu theo cỡ đảo, ô ruộng và cây (Linh điền), Lõi theo cảnh, biển có chữ; người chen lại sau khi dựng</summary>
        void KhuVat(Game g)
        {
            var t = g.TL; khuSig = PlotSig(g); khuVat.Clear(); khuTinh.Clear(); khuTinhY.Clear(); khuBien.Clear(); khuChuXong = false;
            bienBong?.RemoveFromHierarchy(); bienBong = null; bienBongCua = null;
            if (khuDef != null)
            {
                var lop = PlotLayer(t, khuDef.Ruong, khuDef.Z, khuVat);
                // Ô ruộng nằm sát nền: người luôn đứng trên
                foreach (var c in khuVat.Children()) khuTinh.Add((c, -1e9));
                DrawVat(khuVat, TtgBoTri.VatTheoCo(khuDef.Vat, khuCo), lop, g, Canh(t), khuTinh, BienMoi);
                foreach (var (_, y) in khuTinh) khuTinhY.Add(y);
            }
            NguoiChenLai();
        }

        /* ---------------- Biển quảng cáo ---------------- */

        /// <summary>Gắn chữ câu to vào biển có số quảng cáo: chữ là con của biển, nằm trong ô o_chu (tỉ lệ rộng, cao của tranh)</summary>
        void BienMoi(TtgVat v, VisualElement e)
        {
            var bt = BoTri; if (v.Qc <= 0 || bt == null || !bt.QuangCao.TryGetValue(v.Qc, out var qc) || !bt.OChu.TryGetValue(v.T, out var o)) return;
            float w = e.style.width.value.value, h = e.style.height.value.value;
            float bw = (float)(o.R - o.L) * w, bh = (float)(o.B - o.T) * h;
            var l = Chu("", 20); Ui.Abs(l, (float)o.L * w, (float)o.T * h); l.style.width = bw; l.style.height = bh;
            l.style.unityTextAlign = TextAnchor.MiddleCenter; l.style.whiteSpace = WhiteSpace.NoWrap; l.style.overflow = Overflow.Hidden;
            // Biển lật thì chữ lật lại cho đọc xuôi (ô chữ lật theo biển)
            if (v.Lat) { l.style.transformOrigin = new TransformOrigin(Length.Percent(50), Length.Percent(50), 0); l.style.scale = new Scale(new Vector3(-1, 1, 1)); }
            e.Add(l);
            // Bấm biển: câu nhỏ trong bong bóng; vùng bấm đệm cho đủ 44 điểm màn hình (BienHit)
            e.pickingMode = PickingMode.Position; e.AddToClassList(CTL);
            var hit = new VisualElement { pickingMode = PickingMode.Position, name = "hit" }; hit.style.position = Position.Absolute; e.Add(hit);
            e.RegisterCallback<ClickEvent>(ev => { ev.StopPropagation(); BienNoi(e, qc); });
            khuBien.Add((e, l, qc, bw, bh));
        }

        /// <summary>Vùng bấm của biển không nhỏ hơn 44 điểm màn hình mỗi chiều</summary>
        void BienHit()
        {
            float min = 44 / Math.Max(0.05f, khuK);
            foreach (var (e, _, _, _, _) in khuBien)
            {
                var hit = e.Q<VisualElement>("hit"); if (hit == null) continue;
                float w = e.style.width.value.value, h = e.style.height.value.value, hw = Math.Max(w, min), hh = Math.Max(h, min);
                hit.style.left = (w - hw) / 2; hit.style.top = (h - hh) / 2; hit.style.width = hw; hit.style.height = hh;
            }
        }

        /// <summary>
        /// Chia dòng chữ biển một lần khi thước đo đã có kiểu chữ (Oswald 600 cỡ 100): TtgBoTri.ChuBien chọn cách chia, không ngắt giữa chữ,
        /// cỡ to nhất vừa 94% rộng, 96% cao ô; rồi đo cả khối chữ thật ở cỡ 100 (giãn dòng của font) và thu cỡ theo tỉ lệ cho vừa ô. Cỡ chữ
        /// tỉ lệ thuận với khổ chữ nên chỉ cần đo một cỡ (kiểu chữ chỉ cập nhật sau mỗi lượt tính kiểu, không đổi cỡ để đo nhiều lần được)
        /// </summary>
        void BienChu()
        {
            if (khuChuXong || khuDo == null) return;
            if (khuBien.Count == 0) { khuChuXong = true; return; }
            if (khuDo.panel == null || Mathf.Abs(khuDo.resolvedStyle.fontSize - 100) > 0.5f) return;
            Vector2 Do(string s) => khuDo.MeasureTextSize(s, 0, VisualElement.MeasureMode.Undefined, 0, VisualElement.MeasureMode.Undefined);
            var one = Do("Đ"); if (float.IsNaN(one.y) || one.y < 10) return;
            foreach (var (_, l, qc, w, h) in khuBien)
            {
                var (dong, co) = TtgBoTri.ChuBien(qc.To, w, h, s => Do(s).x / 100.0);
                string text = string.Join("\n", dong); var sz = Do(text);
                double vua = 100 * Math.Min(w * TtgBoTri.CHU_RONG / Math.Max(1, sz.x), h * TtgBoTri.CHU_CAO / Math.Max(1, sz.y));
                l.text = text; l.style.fontSize = (int)Math.Max(8, Math.Floor(Math.Min(co, vua)));
                if (DevLog) Debug.Log($"[LK ttg] biển {qc.So} ở {khuId}: cỡ {l.style.fontSize.value.value}, ô {w:0}×{h:0}, chữ {sz.x * l.style.fontSize.value.value / 100:0}×{sz.y * l.style.fontSize.value.value / 100:0}, dòng: {string.Join(" | ", dong)}");
            }
            khuChuXong = true;
        }

        VisualElement bienBong, bienBongCua; float bienBongT;
        /// <summary>Câu nhỏ của biển trong bong bóng phía trên biển, giữ theo nhịp câu chốt</summary>
        void BienNoi(VisualElement e, TtgQuangCao qc)
        {
            bienBong?.RemoveFromHierarchy();
            bienBong = Bong(qc.Nho, 24); bienBong.style.position = Position.Absolute; bienBong.style.maxWidth = 460;
            bienBong.style.translate = new Translate(Length.Percent(-50), Length.Percent(-100)); Phong(bienBong, CtlK, 50, 100); khuBub.Add(bienBong);
            bienBongCua = e; bienBongT = (float)TtgThoai.ThoiGianCau(qc.Nho, true);
            BienBongDat();
        }
        /// <summary>Đặt bong bóng câu nhỏ trên biển đang nói theo vị trí khung hiện tại (sau khi kéo, đổi cỡ màn)</summary>
        void BienBongDat()
        {
            if (bienBong == null || bienBongCua == null) return; var e = bienBongCua;
            var p = KhuMan(e.style.left.value.value + e.style.width.value.value / 2, e.style.top.value.value);
            bienBong.style.left = KepBong(bienBong, p.x); bienBong.style.top = p.y - 16;
        }

        /* ---------------- Mưa ---------------- */

        float rainT;
        static bool Mua(TlState t) => t.Weather == "mua" || t.Weather == "linh_vu";

        /// <summary>Mưa: vệt ngắn chéo rơi đều, linh vũ ánh xanh; vị trí theo thời gian nên không giữ trạng thái từng hạt</summary>
        void DrawRain(MeshGenerationContext mgc)
        {
            var t = app.G?.TL; if (t == null || !Mua(t) || khuRain == null) return;
            float w = khuRain.resolvedStyle.width, h = khuRain.resolvedStyle.height; if (float.IsNaN(w) || w < 2) return;
            var p = mgc.painter2D; bool linh = t.Weather == "linh_vu";
            p.strokeColor = linh ? new Color(0.72f, 0.95f, 1f, 0.55f) : new Color(1, 1, 1, 0.5f); p.lineWidth = 2; p.lineCap = LineCap.Round;
            int n = Quality.Low ? 70 : 130; float len = 26, sp = 900, dx = -0.28f;
            p.BeginPath();
            for (int i = 0; i < n; i++)
            {
                // Mỗi hạt một cột, tốc độ, pha giả ngẫu nhiên theo chỉ số
                float r1 = Frac(i * 0.6180339f), r2 = Frac(i * 0.7548776f + 0.3f), r3 = Frac(i * 0.5698403f + 0.7f);
                float v = sp * (0.8f + 0.4f * r2), y = Frac(r3 + rainT * v / (h + len)) * (h + len) - len, x = r1 * (w + 200) + y * dx;
                p.MoveTo(new Vector2(x, y)); p.LineTo(new Vector2(x + len * dx, y + len));
            }
            p.Stroke();
        }
        static float Frac(float x) => x - Mathf.Floor(x);

        /* ---------------- Mỗi khung ---------------- */

        float khuT;
        void KhuFrame(Game g, float dt)
        {
            var t = g.TL;
            if (!khuChuXong) BienChu();
            if (Mua(t)) { rainT += dt; khuRain.MarkDirtyRepaint(); }
            if (bienBong != null && (bienBongT -= dt) <= 0) { bienBong.RemoveFromHierarchy(); bienBong = null; }
            else BienBongDat();
            NguoiFrame(g, dt);
            if ((khuT += dt) < 0.5f) return; khuT = 0;
            if (CoDao(t) != khuCo) { GoMap(); return; }
            if (PlotSig(g) != khuSig) KhuVat(g);
        }
    }
}
