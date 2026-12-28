using System;
using System.Collections.Generic;
using LacKiem.Present;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using TL = LacKiem.Data.TheLuc;
using static LacKiem.Runtime.UI.TtgUi;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Tầng 1 của Tiểu Thế Giới bản 2, map tổng (docs/thiet-ke/giao-dien/tieu-the-gioi-2.md mục 2, mục 4): khung 2688 × 1328 phóng phủ kín
    /// màn, nền là 6 mảnh map_&lt;cỡ&gt;_&lt;cột&gt;&lt;hàng&gt;, trên đó vật rời của map theo cỡ đảo (tòa theo dáng, Lõi theo cảnh), ô ruộng và
    /// cây. Kéo, chụm hai ngón, lăn chuột để zoom từ 1 tới 2,4 lần; nhích quá 8 đơn vị thì không tính là bấm. Bấm vùng hay nhãn của khu
    /// đã mở thì sang màn khu. Nhãn và vùng màu bật, tắt bằng nút Tên khu, nhớ trong cài đặt máy (PlayerPrefs, không vào save).
    /// </summary>
    public sealed partial class TheLucView
    {
        const float ZOOM_MAX = 2.4f, TAP_SLOP = 8, WHEEL_K = 1.15f, LBL_UP = 24;
        const string PREF_NHAN = "lk_ttg_nhan";

        VisualElement mapCam, mapVat, mapZones, mapLbls, nhanBtn, nhanKnob, mapTop;
        int mapCo; TtgMap mapDef;
        /// <summary>Mức zoom (1 tới 2,4) và tâm nhìn trên khung, giữ qua các lần vào lại map trong phiên</summary>
        float mapZ = 1; Vector2 mapC = new Vector2(-1, -1);
        float mapK0 = 1; Vector2 mapV;
        string mapSig, hoverKhu;
        bool nhan = true;
        readonly List<(Label l, TtgKhu k)> mapLabels = new List<(Label, TtgKhu)>();

        static TtgBoTri BoTri => TtgArt.BoTri;

        /// <summary>Tên khu theo id (bo-tri.json); chưa đọc được dữ liệu thì trả id</summary>
        static string KhuTen(string id) => BoTri?.KhuOf(id)?.Ten ?? id;

        /// <summary>Cảnh của Lõi (1 tới 12), chọn tranh Lõi</summary>
        static int Canh(TlState t) => TL.Canh(t.Lvl);

        /// <summary>Dáng của tòa theo cấp tòa (Game.TlToaDang: 1 ở cấp 1–4, 2 ở cấp 5–8, 3 ở cấp 9–12); vật không phải tòa có cấp thì 1</summary>
        static int DangOf(Game g, TtgVat v)
        {
            if (!v.Toa) return 1; var d = TL.ToaOfTranh(v.T);
            return d != null ? g.TlToaDang(d.Id) : 1;
        }

        /* ---------------- Dựng, gỡ ---------------- */

        void MapUp(Game g)
        {
            var bt = BoTri; var t = g.TL;
            mapCo = CoDao(t); mapDef = bt?.MapOf(mapCo);
            try { nhan = PlayerPrefs.GetInt(PREF_NHAN, 1) != 0; } catch { nhan = true; }
            float kw = bt != null ? (float)bt.KhungW : 2688, kh = bt != null ? (float)bt.KhungH : 1328;
            mapCam = new VisualElement { pickingMode = PickingMode.Ignore }; Ui.Abs(mapCam, 0, 0); mapCam.style.width = kw; mapCam.style.height = kh;
            mapCam.style.transformOrigin = new TransformOrigin(0, 0, 0); mapHost.Add(mapCam);
            // 6 mảnh nền, neo góc trái trên
            float tw = kw / 3, th = kh / 2;
            for (int y = 0; y < 2; y++)
                for (int x = 0; x < 3; x++)
                {
                    var e = Anh(TtgArt.Tex($"map_{mapCo}_{x}{y}")); Ui.Abs(e, x * tw, y * th); e.style.width = tw + 0.5f; e.style.height = th + 0.5f; mapCam.Add(e);
                }
            mapVat = new VisualElement { pickingMode = PickingMode.Ignore }; Ui.Abs(mapVat, 0, 0, 0, 0); mapCam.Add(mapVat);
            mapZones = new VisualElement { pickingMode = PickingMode.Ignore }; Ui.Abs(mapZones, 0, 0, 0, 0); mapZones.generateVisualContent += DrawZones; mapCam.Add(mapZones);
            mapLbls = new VisualElement { pickingMode = PickingMode.Ignore }; Ui.Abs(mapLbls, 0, 0, 0, 0); mapHost.Add(mapLbls);
            mapSig = null; MapVat(g);
            MapLabels(g);
            // Góc trái trên: nút ra game, tên; góc phải dưới: nút Tên khu
            var top = mapTop = Ui.Row(); Ui.Abs(top, 28, 24); top.pickingMode = PickingMode.Ignore; top.style.alignItems = Align.Center;
            top.Add(NutA("‹ Về", Exit));
            var ten = Giay(4, 20); ten.pickingMode = PickingMode.Position; ten.AddToClassList(CTL); ten.style.marginLeft = 16; ten.style.paddingLeft = ten.style.paddingRight = 24; ten.style.paddingTop = 2; ten.style.paddingBottom = 6;
            ten.Add(Chu("Tiểu Thế Giới", 40)); top.Add(ten); mapHost.Add(top);
            nhanBtn = NutA("Tên khu", ToggleNhan, icon: "nut_ten_khu"); Ui.Abs(nhanBtn, null, null, 28, 28);
            var sw = new VisualElement { pickingMode = PickingMode.Ignore }; sw.style.width = 58; sw.style.height = 32; sw.style.marginLeft = 12; Ui.Radius(sw, 16); Ui.Border(sw, VIEN, 1, 3);
            nhanKnob = new VisualElement { pickingMode = PickingMode.Ignore }; Ui.Abs(nhanKnob, 3, 3); nhanKnob.style.width = 20; nhanKnob.style.height = 20; Ui.Radius(nhanKnob, 10);
            nhanKnob.style.backgroundColor = C(VIEN); sw.Add(nhanKnob);
            nhanBtn.ElementAt(0).Add(sw); mapHost.Add(nhanBtn); NhanStyle();
            // Kéo, chụm, lăn chuột, bấm (đăng ký một lần trên mapHost)
            if (!mapInput) { mapInput = true; MapInput(); }
            mapHost.RegisterCallback<GeometryChangedEvent>(MapGeo);
            MapFit();
        }
        bool mapInput;

        void MapDown()
        {
            mapHost.UnregisterCallback<GeometryChangedEvent>(MapGeo);
            mapPtr.Clear(); mapLabels.Clear(); hoverKhu = null;
            mapCam = mapVat = mapZones = mapLbls = nhanBtn = nhanKnob = mapTop = null;
            ArtRelease(TtgArt.MapGroup(mapCo));
        }

        static VisualElement Anh(Texture2D t)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore };
            if (t != null) e.style.backgroundImage = new StyleBackground(t);
            return e;
        }

        /// <summary>Đặt tranh neo giữa đáy tại (x, y) của khung, rộng w (h tính theo tỉ lệ tranh); h0 &gt; 0 thì theo chiều cao; lat lật ngang</summary>
        static VisualElement DatTranh(VisualElement host, string name, double x, double y, double w, double h0 = 0, bool lat = false)
        {
            var tex = TtgArt.Tex(name); if (tex == null) return null;
            float ar = tex.height / (float)Math.Max(1, tex.width), ww = h0 > 0 ? (float)h0 / ar : (float)w, hh = h0 > 0 ? (float)h0 : ww * ar;
            var e = Anh(tex); Ui.Abs(e, (float)x - ww / 2, (float)y - hh); e.style.width = ww; e.style.height = hh;
            if (lat) e.style.scale = new Scale(new Vector3(-1, 1, 1));
            host.Add(e); return e;
        }

        /// <summary>Chữ ký trạng thái cần vẽ lại vật: cỡ, cảnh, dáng từng tòa, ô ruộng (số ô, trạng thái, cây, bậc lớn)</summary>
        static string PlotSig(Game g)
        {
            var t = g.TL; var sb = new System.Text.StringBuilder(); sb.Append(CoDao(t)).Append('|').Append(Canh(t)).Append('|');
            foreach (var d in TL.TOA) sb.Append(g.TlToaDang(d.Id));
            sb.Append('|');
            foreach (var p in t.Plots) sb.Append(p.State?[0] ?? '-').Append(CropStage(p)).Append(p.Crop ?? "").Append(',');
            return sb.ToString();
        }

        /// <summary>Bậc cây trên ô: -1 trống, 0 mầm (dưới một phần ba thời gian chín), 1 đang lớn, 2 chín</summary>
        static int CropStage(TlPlot p)
        {
            var cd = TL.Crop(p.Crop); if (cd == null || p.State == "empty") return -1;
            return p.State == "ripe" ? 2 : p.Age < cd.Ripe / 3.0 ? 0 : 1;
        }

        /// <summary>Vật rời của map: ô ruộng nằm sát nền, rồi tòa, Lõi, cây cảnh theo thứ tự mảng, cây ruộng chen theo chân</summary>
        void MapVat(Game g)
        {
            var t = g.TL; mapSig = PlotSig(g); mapVat.Clear();
            if (mapDef == null) return;
            int canh = Canh(t);
            var lop = PlotLayer(t, mapDef.Ruong, mapDef.Z, mapVat);
            var vat = TtgBoTri.VatTheoCo(mapDef.Vat, mapCo);
            DrawVat(mapVat, vat, lop, g, canh);
        }

        /// <summary>
        /// Ô ruộng (o_ruong mở, o_ruong_khoa luống khóa kế tiếp, xa hơn để trống) vẽ ngay vào host; trả danh sách cây ruộng (tên tranh, chân x, y,
        /// khung rộng, cao) để chen vào vật theo chân. Cây chín vẽ đủ khung 2,1 × 2,5 ô nhân z, đang lớn 36/46, mầm 26/46; sâu bệnh thêm icon
        /// </summary>
        static List<(string t, double x, double y, double w, double h)> PlotLayer(TlState t, TtgO[] ruong, double z, VisualElement host)
        {
            var lop = new List<(string, double, double, double, double)>();
            if (ruong == null) return lop;
            int mo = t.Plots.Count;
            foreach (var o in ruong)
            {
                var hien = TtgBoTri.OHien(o.N, mo); if (hien == TtgOHien.An) continue;
                DatTranh(host, hien == TtgOHien.Mo ? "o_ruong" : "o_ruong_khoa", o.X, o.Y, o.W);
                if (hien != TtgOHien.Mo || o.N - 1 >= t.Plots.Count) continue;
                var p = t.Plots[o.N - 1]; int st = CropStage(p); if (st < 0) continue;
                double k = st == 2 ? 1 : st == 1 ? 36 / 46.0 : 26 / 46.0, cw = 2.1 * 64 * z * k, ch = 2.5 * 64 * z * k;
                lop.Add((st == 0 ? "cay_mam" : $"cay_{p.Crop}_{st}", o.CayX, o.CayY, cw, ch));
                if (p.State == "sick") lop.Add(("sau_benh", o.CayX, o.CayY - ch * 0.55, 40 * z, 40 * z));
            }
            return lop;
        }

        /// <summary>
        /// Vẽ vật theo thứ tự mảng, chen cây ruộng vào theo chân y. tinh (nếu có) nhận mọi phần tử đã vẽ kèm chân y theo đúng thứ tự vẽ, để
        /// màn khu chen người vào sau; moi (nếu có) được gọi với từng vật và phần tử của nó (màn khu gắn chữ biển)
        /// </summary>
        static void DrawVat(VisualElement host, List<TtgVat> vat, List<(string t, double x, double y, double w, double h)> chen, Game g, int canh,
            List<(VisualElement e, double y)> tinh = null, Action<TtgVat, VisualElement> moi = null)
        {
            chen.Sort((a, b) => a.y.CompareTo(b.y));
            int ci = 0;
            for (int i = 0; i <= vat.Count; i++)
            {
                // Cây đứng trước vật i khi chân cây không thấp hơn mọi vật còn lại tính từ i (ChoChen từ cuối như xem-bo-tri.html)
                while (ci < chen.Count && (i == vat.Count || ChenTruoc(vat, i, chen[ci].y)))
                {
                    var c = chen[ci++]; var ce = DatTranhVua(host, c.t, c.x, c.y, c.w, c.h); if (ce != null) tinh?.Add((ce, c.y));
                }
                if (i == vat.Count) break;
                var v = vat[i]; int dang = DangOf(g, v);
                var e = v.LaLoi ? DatTranh(host, TtgBoTri.TenLoi(canh), v.X, v.Y, 0, v.H) : DatTranh(host, TtgBoTri.TenTep(v, dang, canh), v.X, v.Y, TtgBoTri.Rong(v, dang), 0, v.Lat);
                if (e == null) continue;
                tinh?.Add((e, v.Y)); moi?.Invoke(v, e);
            }
        }

        /// <summary>Cây (người) có chân y đứng trước vật i khi mọi vật từ i trở đi có chân lớn hơn y</summary>
        static bool ChenTruoc(List<TtgVat> vat, int i, double y)
        {
            for (int j = i; j < vat.Count; j++) if (vat[j].Y <= y) return false;
            return true;
        }

        /// <summary>Tranh vừa khung w × h (giữ tỉ lệ), neo giữa đáy</summary>
        static VisualElement DatTranhVua(VisualElement host, string name, double x, double y, double w, double h)
        {
            var tex = TtgArt.Tex(name); if (tex == null) return null;
            double s = Math.Min(w / Math.Max(1, tex.width), h / Math.Max(1, tex.height));
            return DatTranh(host, name, x, y, tex.width * s);
        }

        /* ---------------- Nhãn, vùng màu ---------------- */

        void MapLabels(Game g)
        {
            mapLabels.Clear(); mapLbls.Clear(); var bt = BoTri; if (bt == null) return;
            foreach (var k in bt.Khu)
            {
                if (k.MoTuCo > mapCo) continue;
                bool toa = k.Nut != null;
                var l = Nhan(k.Ten, toa); l.pickingMode = PickingMode.Position; l.userData = k.Id; l.style.position = Position.Absolute;
                l.style.translate = new Translate(Length.Percent(-50), Length.Percent(-50));
                l.RegisterCallback<PointerEnterEvent>(_ => { l.style.backgroundColor = C(CHON); l.style.color = C(CHU); });
                l.RegisterCallback<PointerLeaveEvent>(_ => { l.style.backgroundColor = C(toa ? VIEN : GIAY); l.style.color = C(toa ? GIAY : CHU); });
                mapLbls.Add(l); mapLabels.Add((l, k));
            }
            NhanStyle();
        }

        void ToggleNhan()
        {
            nhan = !nhan; try { PlayerPrefs.SetInt(PREF_NHAN, nhan ? 1 : 0); PlayerPrefs.Save(); } catch { }
            NhanStyle();
        }

        void NhanStyle()
        {
            if (mapLbls != null) mapLbls.style.display = nhan ? DisplayStyle.Flex : DisplayStyle.None;
            mapZones?.MarkDirtyRepaint();
            if (nhanKnob != null) { nhanKnob.style.left = nhan ? 29 : 3; nhanKnob.parent.style.backgroundColor = C(nhan ? "#8fc95f" : "#cbbd9d"); }
        }

        /// <summary>Vùng màu của khu (độ đục 0,26, viền 4 cùng màu) khi bật nhãn; khu đang trỏ chuột sáng lên như bản bấm thử</summary>
        void DrawZones(MeshGenerationContext mgc)
        {
            var bt = BoTri; if (bt == null) return; var p = mgc.painter2D;
            foreach (var k in bt.Khu)
            {
                if (k.MoTuCo > mapCo || k.Vung == null || k.Vung.Length < 3) continue;
                bool hov = k.Id == hoverKhu; if (!nhan && !hov) continue;
                var col = hov ? C("#fff3c4") : C(k.Mau); var edge = hov ? C("#fff8e0") : C(k.Mau);
                p.BeginPath(); p.MoveTo(new Vector2((float)k.Vung[0].X, (float)k.Vung[0].Y));
                for (int i = 1; i < k.Vung.Length; i++) p.LineTo(new Vector2((float)k.Vung[i].X, (float)k.Vung[i].Y));
                p.ClosePath();
                p.fillColor = new Color(col.r, col.g, col.b, hov ? 0.42f : 0.26f); p.Fill();
                p.strokeColor = edge; p.lineWidth = 4; p.lineJoin = LineJoin.Round; p.Stroke();
            }
        }

        /* ---------------- Kéo, zoom, bấm ---------------- */

        readonly Dictionary<int, Vector2> mapPtr = new Dictionary<int, Vector2>();
        float mapDi; Vector2 mapCu; float mapCuD; string mapDownKhu; bool mapMulti;

        void MapInput()
        {
            mapHost.RegisterCallback<PointerDownEvent>(e =>
            {
                if (tang != Tang.Map || Busy || mapCam == null || IsCtl(e.target as VisualElement)) return;
                if (mapPtr.Count == 0) { mapDi = 0; mapMulti = false; mapDownKhu = (e.target as VisualElement)?.userData as string; }
                else mapMulti = true;
                mapPtr[e.pointerId] = Local(e.position); mapHost.CapturePointer(e.pointerId);
                (mapCu, mapCuD) = MapTam();
            });
            mapHost.RegisterCallback<PointerMoveEvent>(e =>
            {
                if (tang != Tang.Map || mapCam == null) return;
                if (!mapPtr.ContainsKey(e.pointerId)) { if (e.pointerType == "mouse") Hover(Local(e.position)); return; }
                mapPtr[e.pointerId] = Local(e.position);
                var (c, d) = MapTam();
                mapDi += (c - mapCu).magnitude + Mathf.Abs(d - mapCuD);
                if (mapDi > TAP_SLOP)
                {
                    mapV += c - mapCu;
                    if (d > 0 && mapCuD > 0) ZoomAt(c, d / mapCuD); else MapApply();
                }
                mapCu = c; mapCuD = d;
            });
            void Up(int id)
            {
                if (!mapPtr.ContainsKey(id)) return;
                var at = mapPtr[id]; mapPtr.Remove(id);
                if (mapHost.HasPointerCapture(id)) mapHost.ReleasePointer(id);
                if (mapPtr.Count > 0) { (mapCu, mapCuD) = MapTam(); return; }
                if (tang != Tang.Map || Busy || mapDi > TAP_SLOP || mapMulti) return;
                var id2 = mapDownKhu ?? KhuAt(at);
                if (id2 != null) OpenKhu(id2);
            }
            mapHost.RegisterCallback<PointerUpEvent>(e => Up(e.pointerId));
            mapHost.RegisterCallback<PointerCancelEvent>(e => { mapPtr.Remove(e.pointerId); mapDi = TAP_SLOP + 1; });
            mapHost.RegisterCallback<PointerCaptureOutEvent>(e => { if (mapPtr.Remove(e.pointerId)) mapDi = TAP_SLOP + 1; });
            mapHost.RegisterCallback<PointerLeaveEvent>(e => { if (hoverKhu != null) { hoverKhu = null; mapZones?.MarkDirtyRepaint(); } });
            mapHost.RegisterCallback<WheelEvent>(e =>
            {
                if (tang != Tang.Map || Busy || mapCam == null) return;
                ZoomAt(Local(e.mousePosition), e.delta.y < 0 ? WHEEL_K : 1 / WHEEL_K); e.StopPropagation();
            });
        }

        Vector2 Local(Vector2 panelPos) => mapHost.WorldToLocal(panelPos);

        /// <summary>Phần tử nằm trong một nút điều khiển (lớp CTL) của tầng</summary>
        static bool IsCtl(VisualElement e)
        {
            for (; e != null; e = e.parent) if (e.ClassListContains(CTL)) return true;
            return false;
        }

        (Vector2 c, float d) MapTam()
        {
            Vector2 s = Vector2.zero; int n = 0; Vector2 a = default, b = default;
            foreach (var p in mapPtr.Values) { s += p; if (n == 0) a = p; else if (n == 1) b = p; n++; }
            return n == 0 ? (Vector2.zero, 0) : (s / n, n >= 2 ? (a - b).magnitude : 0);
        }

        /// <summary>Khu bấm được tại điểm (đơn vị mapHost): vùng của khu đã mở theo cỡ đảo</summary>
        string KhuAt(Vector2 local)
        {
            var bt = BoTri; if (bt == null) return null; float k = mapK0 * mapZ;
            return bt.KhuTai((local.x - mapV.x) / k, (local.y - mapV.y) / k, mapCo)?.Id;
        }

        void Hover(Vector2 local)
        {
            var h = KhuAt(local); if (h == hoverKhu) return;
            hoverKhu = h; mapZones?.MarkDirtyRepaint();
        }

        void ZoomAt(Vector2 at, float f)
        {
            float z = Mathf.Clamp(mapZ * f, 1, ZOOM_MAX), r = z / mapZ;
            mapV = at - (at - mapV) * r; mapZ = z; MapApply();
        }

        void MapGeo(GeometryChangedEvent e) => MapFit();

        /// <summary>Tính lại mức phủ màn theo cỡ màn, giữ tâm nhìn trên khung (lần đầu trong phiên là giữa khung)</summary>
        void MapFit()
        {
            var bt = BoTri; float w = mapHost.resolvedStyle.width, h = mapHost.resolvedStyle.height;
            if (float.IsNaN(w) || float.IsNaN(h) || w < 2 || h < 2 || bt == null) return;
            float kw = (float)bt.KhungW, kh = (float)bt.KhungH;
            Vector2 c = mapC.x >= 0 ? mapC : new Vector2(kw / 2, kh / 2);
            mapK0 = (float)bt.PhuMan(w, h); w0 = w; h0 = h; ctlK = CtlK; Phong(mapTop, ctlK, 0, 0); Phong(nhanBtn, ctlK, 100, 100);
            mapV = new Vector2(w / 2, h / 2) - c * (mapK0 * mapZ); MapApply();
        }
        float w0, h0, ctlK = 1;

        void MapApply()
        {
            if (mapCam == null || BoTri == null) return;
            float k = mapK0 * mapZ, kw = (float)BoTri.KhungW, kh = (float)BoTri.KhungH;
            mapV.x = (float)TtgBoTri.KepDich(mapV.x, kw * k, w0); mapV.y = (float)TtgBoTri.KepDich(mapV.y, kh * k, h0);
            mapCam.style.translate = new Translate(mapV.x, mapV.y); mapCam.style.scale = new Scale(new Vector3(k, k, 1));
            mapC = (new Vector2(w0 / 2, h0 / 2) - mapV) / k;
            // Nhãn giữ nguyên cỡ: đặt theo tọa độ màn của điểm nhãn; khu có màn tính năng nhích lên 24
            foreach (var (l, kd) in mapLabels)
            {
                l.style.left = mapV.x + (float)kd.Nhan.X * k; l.style.top = mapV.y + (float)kd.Nhan.Y * k - (kd.Nut != null ? LBL_UP * ctlK : 0);
                l.style.scale = new Scale(new Vector3(ctlK, ctlK, 1));
            }
        }

        /* ---------------- Mỗi khung ---------------- */

        float mapT;
        void MapFrame(Game g, float dt)
        {
            if ((mapT += dt) < 0.5f) return; mapT = 0;
            var t = g.TL;
            if (CoDao(t) != mapCo) { Chuyen("Tiểu Thế Giới", Tang.Map, null, null); return; }
            if (PlotSig(g) != mapSig) MapVat(g);
        }
    }
}
