using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Present;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using TL = LacKiem.Data.TheLuc;
using static LacKiem.Runtime.UI.TtgUi;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Linh điền, tranh cảnh trong (chủ dự án 30/12/2026, tieu-the-gioi-2.md mục 7): nền trong_linh_dien, trên đó các ô ruộng tách riêng xếp
    /// theo luống (luống 1 ở sau cùng, mỗi luống 6 ô, khe giữa hai luống), o_ruong là ô đã mở, o_ruong_khoa là ô khóa kèm cảnh mở, luật hiện ô
    /// như map (TtgBoTri.OHien). Cây theo giai đoạn (cay_mam, cay_&lt;cây&gt;_1, cay_&lt;cây&gt;_2, lớn dần theo tuổi), sâu bệnh (sau_benh), chín
    /// (bong bóng duoc_&lt;cây&gt;). Chạm ô (hay cây trên ô) là sang thẻ Một ô của ô đó, ô đang chọn nổi lên có viền vàng; thẻ Cả ruộng viền
    /// luống đang chọn. Giữ một hạt ở hàng Gieo (Một ô) hay khay hạt trên tranh (Cả ruộng) rồi kéo: hạt đi theo ngón tay, qua ô trống đã mở
    /// nào thì gieo ô đó bằng Game.TlSow như nút Gieo hạt (hạt trong kho trước, hết hạt thì mua một hạt bằng nguyên khí; không gieo được
    /// thì báo lý do và thôi gieo tới khi thả tay). Trong lúc giữ hạt màn không dựng lại, chỉ vẽ lại lớp ô.
    /// </summary>
    public sealed partial class TheLucView
    {
        /// <summary>Khe giữa hai luống (theo cạnh ô), phần ô vẽ trong chỗ của nó, độ ép dẹt theo phối cảnh tranh nền, nửa bề ngang ô lớn nhất, độ nổi ô chọn</summary>
        const float RV_GAP = 0.26f, RV_FILL = 0.95f, RV_SQ = 0.86f, RV_HW_MAX = 82, RV_NOI = 9;
        /// <summary>Tranh o_ruong 246 × 148: mặt trên cao 0,545 lần bề ngang, tâm mặt trên ở 69/148 chiều cao tính từ đỉnh tranh</summary>
        const float O_MAT = 0.545f, O_TAM = 69f / 148, O_TL = 148f / 246;
        /// <summary>Quãng kéo (đơn vị khung thiết kế) trước khi chạm hạt thành kéo hạt</summary>
        const float KEO_SLOP = 14;
        /// <summary>Màu viền ô đang nhắm khi kéo: gieo được, không gieo được</summary>
        const string DICH_OK = "#9be05a", DICH_KO = "#e5533c";

        /// <summary>Hệ số phóng của cảnh trong (ManBuild đặt): lớn hơn 1 là màn hẹp hơn khung thiết kế, tranh bị cắt hai bên</summary>
        float mPicS = 1;
        /// <summary>Lớp nhận chạm và lớp vẽ ô của tranh ruộng</summary>
        VisualElement rvHost, rvLop;
        /// <summary>Số ô hiện (mở và khóa), số luống hiện, nửa bề ngang, nửa bề cao mặt ô, tâm mặt ô 1</summary>
        int rvShown, rvNl; float rvHw, rvHh, rvOx, rvOy;
        /// <summary>Phần tranh bị cắt mỗi bên (đơn vị cảnh trong) khi màn hẹp hơn khung thiết kế</summary>
        float rvM;
        /// <summary>Khung cây đã vẽ (chạm vào cây cũng chọn ô), từ sau ra trước</summary>
        readonly List<(int k, Rect r)> rvCay = new List<(int, Rect)>();

        /// <summary>
        /// Kéo hạt đang làm: con trỏ (−1 là không giữ), ô hạt giữ con trỏ, cây, điểm bắt đầu, đã thành kéo, bỏ (cây chưa mở), số ô đã gieo, ô
        /// đang nhắm, lý do thôi gieo, lời đã báo, điểm trước (để nội suy khi kéo nhanh), hạt bay theo tay, các ô đã gieo trong lần kéo
        /// </summary>
        sealed class KeoHat
        {
            public int Id = -1; public VisualElement Chip, Bong; public string Crop, Stop, Said; public Vector2 From; public Vector2? Prev;
            public bool On, Bo; public int N, Last = -1;
            public readonly HashSet<int> Gieo = new HashSet<int>();
        }
        readonly KeoHat keo = new KeoHat();
        /// <summary>Đang giữ một hạt (chưa thả tay): màn không dựng lại để khỏi mất con trỏ</summary>
        bool KeoGiu => keo.Id >= 0;

        /* ---------------- Tranh ruộng ---------------- */

        /// <summary>Tranh cảnh trong của Linh điền: nền, lưới ô, cây; thẻ Cả ruộng thêm khay hạt ở trên</summary>
        void RuongCanh(Game g, TlState t, string tab)
        {
            ManCanh("trong_linh_dien");
            rvHost = P(new VisualElement { pickingMode = PickingMode.Position }, 0, 0, PIC_W, PIC_H);
            rvLop = new VisualElement { pickingMode = PickingMode.Ignore }; Ui.Abs(rvLop, 0, 0, 0, 0); rvHost.Add(rvLop);
            rvHost.RegisterCallback<ClickEvent>(e => { if (!KeoGiu && rvHost != null) RuongCham(g, rvHost.WorldToLocal(e.position)); });
            RuongHinh(t); RuongVe(g, t);
            if (tab == "ca") RuongKhay(g, t);
        }

        /// <summary>
        /// Hình học lưới: số ô hiện theo luật của map, cỡ ô vừa phần tranh còn thấy (trừ hai bên bị cắt khi màn hẹp) và trên nhãn đáy, lưới
        /// giữa ruộng của tranh nền. Ô (u, l): tâm mặt = (ox + (u − l')·hw, oy + (u + l')·hh), l' = l·(1 + khe)
        /// </summary>
        void RuongHinh(TlState t)
        {
            int mo = t.Plots.Count; rvShown = 0;
            for (int n = 1; n <= LUONG * LUONG_MAX; n++) if (TtgBoTri.OHien(n, mo) != TtgOHien.An) rvShown = n;
            rvNl = Math.Max(1, (rvShown + LUONG - 1) / LUONG);
            // Bề ngang lưới: tâm ô trải (5 + l'cuối) nửa ô theo mỗi trục, cộng nửa ô hai bên = (7 + l'cuối)·hw; bề cao tương tự theo hh
            float lsLast = (rvNl - 1) * (1 + RV_GAP), span = LUONG + 1 + lsLast, k = O_MAT * RV_SQ;
            rvM = mPicS > 1 ? PIC_W * (mPicS - 1) / (2 * mPicS) : 0;
            float x0 = rvM + 16, x1 = PIC_W - rvM - 16, y0 = 262, y1 = 684;
            rvHw = Mathf.Min(RV_HW_MAX, Mathf.Min((x1 - x0) / span, (y1 - y0) / (span * k + 0.15f)));
            rvHh = rvHw * k;
            float cx = PIC_W / 2f, cy = 468;
            rvOx = cx - (LUONG - 1 - lsLast) / 2 * rvHw; rvOy = cy - (LUONG - 1 + lsLast) / 2 * rvHh;
        }

        /// <summary>Tâm mặt trên của ô thứ k (0..59) trong lớp ô</summary>
        Vector2 OTam(int k)
        {
            int u = k % LUONG, l = k / LUONG; float lq = l * (1 + RV_GAP);
            return new Vector2(rvOx + (u - lq) * rvHw, rvOy + (u + lq) * rvHh);
        }

        /// <summary>Ô dưới điểm lp (tọa độ lớp ô): theo mặt thoi của ô; cay thì chạm vào cây (ô trước ưu tiên) cũng tính. −1 là không ô nào</summary>
        int RuongO(Vector2 lp, bool cay)
        {
            if (rvHw <= 0) return -1;
            float a = (lp.x - rvOx) / rvHw, b = (lp.y - rvOy) / rvHh;
            int u0 = Mathf.RoundToInt((a + b) / 2), l0 = Mathf.RoundToInt((b - a) / 2 / (1 + RV_GAP));
            for (int dl = -1; dl <= 1; dl++)
                for (int du = -1; du <= 1; du++)
                {
                    int u = u0 + du, l = l0 + dl; if (u < 0 || u >= LUONG || l < 0 || l >= rvNl) continue;
                    int k = l * LUONG + u; if (k >= rvShown) continue;
                    var c = OTam(k);
                    if (Mathf.Abs(lp.x - c.x) / rvHw + Mathf.Abs(lp.y - c.y) / rvHh <= 1.02f) return k;
                }
            if (cay) for (int i = rvCay.Count - 1; i >= 0; i--) if (rvCay[i].r.Contains(lp)) return rvCay[i].k;
            return -1;
        }

        /// <summary>Bốn đỉnh mặt thoi của ô tâm c, thu theo f</summary>
        Vector2[] Thoi(Vector2 c, float f)
        {
            float w = rvHw * f, h = rvHh * f;
            return new[] { new Vector2(c.x, c.y - h), new Vector2(c.x + w, c.y), new Vector2(c.x, c.y + h), new Vector2(c.x - w, c.y) };
        }

        /// <summary>Viền đa giác (thoi ô, hình bình hành luống) vẽ bằng Painter2D: nét ngoài màu ngoai dày w + 6 (nếu có), nét trong màu trong dày w</summary>
        static VisualElement Vien(Vector2[] pts, string trong, string ngoai, float w)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore }; Ui.Abs(e, 0, 0, 0, 0);
            Color ci = C(trong), co = ngoai != null ? C(ngoai) : Color.clear;
            e.generateVisualContent += mgc =>
            {
                var p = mgc.painter2D; p.lineJoin = LineJoin.Round;
                void Duong() { p.BeginPath(); p.MoveTo(pts[0]); for (int i = 1; i < pts.Length; i++) p.LineTo(pts[i]); p.ClosePath(); }
                if (ngoai != null) { p.strokeColor = co; p.lineWidth = w + 6; Duong(); p.Stroke(); }
                p.strokeColor = ci; p.lineWidth = w; Duong(); p.Stroke();
            };
            return e;
        }

        /// <summary>
        /// Vẽ lại lớp ô: đất (o_ruong, o_ruong_khoa mờ) từ sau ra trước, viền chọn (ô đang chọn ở Một ô nổi lên, luống đang chọn ở Cả ruộng),
        /// cây, dấu sâu bệnh và bong bóng chín, nhãn cảnh mở của phần khóa, viền ô đang nhắm khi kéo hạt
        /// </summary>
        void RuongVe(Game g, TlState t)
        {
            if (rvLop == null || t == null) return;
            rvLop.Clear(); rvCay.Clear();
            int mo = t.Plots.Count, sel = mTab == "mot" ? t.Plots.FindIndex(p => p.Id == selPlot) : -1;
            float tw = 2 * rvHw * RV_FILL, th = tw * O_TL * RV_SQ;
            // Thứ tự vẽ: tâm ô từ trên xuống
            var ord = new List<int>(rvShown); for (int k = 0; k < rvShown; k++) ord.Add(k);
            ord.Sort((a, b) => OTam(a).y.CompareTo(OTam(b).y));
            Vector2 Tam(int k) { var c = OTam(k); if (k == sel) c.y -= RV_NOI; return c; }
            foreach (int k in ord)
            {
                var c = Tam(k);
                var e = Pic(k < mo ? "o_ruong" : "o_ruong_khoa", tw, th, ScaleMode.StretchToFill); At(e, c.x - tw / 2, c.y - th * O_TAM);
                // Ô khóa: mở ở cảnh kế tiếp thì mờ nhẹ, cảnh xa hơn thì mờ hẳn
                if (k >= mo) e.style.opacity = CanhMoO(t, k + 1) == TL.RealmIdx(t.Lvl) + 1 ? 0.8f : 0.45f;
                rvLop.Add(e);
            }
            // Luống đang chọn ở Cả ruộng: hình bình hành ôm các ô đã hiện của luống
            if (mTab == "ca" && selLuong >= 0 && selLuong < rvNl)
            {
                int k0 = selLuong * LUONG, k1 = Math.Min(rvShown, k0 + LUONG) - 1;
                if (k1 >= k0)
                {
                    Vector2 a = OTam(k0), b = OTam(k1); float f = 1.04f;
                    rvLop.Add(Vien(new[] { new Vector2(a.x, a.y - rvHh * f), new Vector2(b.x + rvHw * f, b.y), new Vector2(b.x, b.y + rvHh * f), new Vector2(a.x - rvHw * f, a.y) }, VANH, VIEN, 4));
                }
            }
            if (sel >= 0) rvLop.Add(Vien(Thoi(Tam(sel), RV_FILL * 1.02f), VANH, VIEN, 5));
            // Cây theo giai đoạn: mầm cao 0,5 → 0,6 ô, đang lớn 0,74 → 0,94, chín 1,08 (theo bề ngang ô); dấu vẽ sau mọi cây
            var dau = new List<(int k, float x, float foot, float h, bool sau, bool chin, string crop)>();
            foreach (int k in ord)
            {
                if (k >= mo) continue;
                var p = t.Plots[k]; int st = CropStage(p); var cd = TL.Crop(p.Crop); if (st < 0 || cd == null) continue;
                var c = Tam(k); float foot = c.y + rvHh * 0.3f, r3 = (float)cd.Ripe / 3;
                float kh = st == 2 ? 1.08f : st == 1 ? 0.74f + 0.2f * Mathf.Clamp01(((float)p.Age - r3) / Mathf.Max(0.01f, 2 * r3)) : 0.5f + 0.1f * Mathf.Clamp01((float)p.Age / Mathf.Max(0.01f, r3));
                float h = 2 * rvHw * kh;
                var e = DatTranhVua(rvLop, st == 0 ? "cay_mam" : $"cay_{p.Crop}_{st}", c.x, foot, 2 * rvHw * 1.15f, h);
                if (e == null) continue;
                float ew = e.style.width.value.value, eh = e.style.height.value.value;
                rvCay.Add((k, new Rect(c.x - ew / 2, foot - eh, ew, eh)));
                if (p.State == "sick" || p.State == "ripe") dau.Add((k, c.x, foot, eh, p.State == "sick", p.State == "ripe", p.Crop));
            }
            foreach (var d in dau)
            {
                if (d.sau)
                {
                    float s = Mathf.Max(30, rvHw * 0.95f); rvLop.Add(At(Pic("sau_benh", s, s), d.x - s / 2, d.foot - d.h * 0.55f - s / 2));
                }
                if (d.chin)
                {
                    float bs = Mathf.Clamp(rvHw * 0.8f, 30, 54);
                    var bb = new VisualElement { pickingMode = PickingMode.Ignore }; At(bb, d.x - bs / 2, d.foot - d.h - bs * 0.75f, bs, bs);
                    bb.style.backgroundColor = C(NEN_CHON); Ui.Border(bb, VIEN, 1, 3); Ui.Radius(bb, bs / 2);
                    bb.style.alignItems = Align.Center; bb.style.justifyContent = Justify.Center; bb.Add(Pic("duoc_" + d.crop, bs * 0.74f, bs * 0.74f));
                    rvLop.Add(bb);
                }
            }
            RuongNhanKhoa(t);
            // Ô đang nhắm khi kéo hạt: xanh là gieo được (hay vừa gieo), đỏ là ô khóa hay đã thôi gieo; ô đang có cây thì không viền
            if (keo.On && keo.Last >= 0 && keo.Last < rvShown)
            {
                int k = keo.Last; bool khoa = k >= mo, trong = !khoa && t.Plots[k].State == "empty";
                string col = keo.Gieo.Contains(k) || (trong && keo.Stop == null) ? DICH_OK : khoa || keo.Stop != null ? DICH_KO : null;
                if (col != null) rvLop.Add(Vien(Thoi(Tam(k), RV_FILL), col, VIEN, 5));
            }
        }

        /// <summary>Cảnh của Lõi mở ô số n (1..60): chỉ số cảnh kế tiếp đầu tiên có đủ n ô, −1 là không có</summary>
        static int CanhMoO(TlState t, int n)
        {
            int ri = TL.RealmIdx(t.Lvl);
            for (int k = ri + 1; k < TL.REALMS.Length; k++) if (TL.REALMS[k].Plots >= n) return k;
            return -1;
        }
        /// <summary>Lý do ô số n chưa mở</summary>
        static string PlotKhoaWhy(TlState t, int n)
        {
            int k = CanhMoO(t, n);
            return k >= 0 ? $"Ô {n} mở khi Lõi tới cảnh {TL.REALMS[k].Name}." : "Ô này chưa mở.";
        }

        /// <summary>
        /// Nhãn "Mở ở cảnh …" trên phần ô khóa: mỗi cảnh một nhãn, đặt giữa một dải ô khóa liền nhau trong một luống của cảnh đó (dải dài
        /// trước). Cảnh gần xét trước; nhãn đè nhãn đã đặt thì thử dải khác, hết dải thì bỏ (chạm ô khóa vẫn báo cảnh mở). Nhãn không lố
        /// ra phần tranh bị cắt hai bên
        /// </summary>
        void RuongNhanKhoa(TlState t)
        {
            int mo = t.Plots.Count; var runs = new SortedDictionary<int, List<(int a, int b)>>();
            for (int l = 0; l < rvNl; l++)
            {
                int a = -1, r = -2;
                for (int u = 0; u <= LUONG; u++)
                {
                    int k = l * LUONG + u; int rk = u < LUONG && k < rvShown && k >= mo ? CanhMoO(t, k + 1) : -2;
                    if (rk == r) continue;
                    if (r >= 0 && a >= 0) { if (!runs.TryGetValue(r, out var ls)) runs[r] = ls = new List<(int, int)>(); ls.Add((a, k - 1)); }
                    r = rk; a = k;
                }
            }
            var dat = new List<Rect>();
            foreach (var kv in runs)
            {
                string text = $"Mở ở cảnh {TL.REALMS[kv.Key].Name}";
                float w = text.Length * 10.5f + 30, h = 34;
                var ls = kv.Value; ls.Sort((p, q) => (q.b - q.a).CompareTo(p.b - p.a));
                foreach (var (a, b) in ls)
                {
                    Vector2 c = (OTam(a) + OTam(b)) / 2;
                    c.x = Mathf.Clamp(c.x, rvM + 8 + w / 2, PIC_W - rvM - 8 - w / 2);
                    var rc = new Rect(c.x - w / 2, c.y - h / 2, w, h);
                    if (dat.Exists(d => d.Overlaps(rc))) continue;
                    dat.Add(rc);
                    var l = Chu(text, 19); l.style.backgroundColor = C(GIAY); Ui.Border(l, VIEN_THE, 1, 3); Ui.Radius(l, 16);
                    l.style.paddingLeft = l.style.paddingRight = 12; l.style.paddingTop = 2; l.style.paddingBottom = 4;
                    At(l, c.x, c.y); l.style.translate = new Translate(Length.Percent(-50), Length.Percent(-50)); rvLop.Add(l);
                    break;
                }
            }
        }

        /// <summary>Chạm tranh: ô đã mở thì sang thẻ Một ô của ô đó, ô khóa thì báo cảnh mở</summary>
        void RuongCham(Game g, Vector2 lp)
        {
            var t = g.TL; int k = RuongO(lp, true); if (t == null || k < 0) return;
            if (k >= t.Plots.Count) { MSay(PlotKhoaWhy(t, k + 1)); return; }
            var id = t.Plots[k].Id; MPick(() => { selPlot = id; selLuong = k / LUONG; mTab = "mot"; mConfirm = null; });
        }

        /// <summary>Khay hạt của thẻ Cả ruộng (trên trời của tranh): mọi loại hạt kèm số trong kho, hạt chưa mở thì mờ; giữ hạt rồi kéo xuống ô</summary>
        void RuongKhay(Game g, TlState t)
        {
            const float OS = 62, GAP = 8; int n = TL.CROPS.Length;
            float w = n * OS + (n - 1) * GAP + 28, x = (PIC_W - w) / 2;
            var box = P(Hop(), x, 12, w, 114);
            var l = Chu("Giữ hạt rồi kéo qua các ô trống để gieo", 19, CHU_H); l.style.unityTextAlign = TextAnchor.MiddleCenter; box.Add(At(l, 0, 6, w - 6));
            var row = At(Hang(GAP), 11, 38); box.Add(row);
            foreach (var cd in TL.CROPS)
            {
                var c = cd; bool open = c.MinLvl <= t.Lvl; double seeds = g.TlCount(TL.SeedKey(c.Id));
                var cell = O(TtgArt.Tex("hat_" + c.Id), open ? Fmt.Num(seeds) : null, false, !open, false, OS, OS, 46);
                KeoDat(cell, g, c.Id, () => MSay(!open ? $"{c.Name} mở khi Lõi tới {TL.CoreName(c.MinLvl)}."
                    : seeds >= 1 ? $"{c.Name}: còn {Fmt.Num(seeds)} hạt. Giữ hạt rồi kéo qua các ô trống để gieo."
                    : $"{c.Name}: hết hạt, kéo qua ô trống thì mỗi ô mua một hạt giá {Fmt.Num(c.Seed)} nguyên khí."));
                HangAdd(row, cell, GAP);
            }
        }

        /* ---------------- Kéo hạt ---------------- */

        /// <summary>Cho ô hạt kéo được: giữ rồi kéo quá KEO_SLOP là kéo hạt, thả mà chưa kéo là chạm (tap). Chuột chỉ nút trái</summary>
        void KeoDat(VisualElement chip, Game g, string crop, Action tap)
        {
            chip.RegisterCallback<PointerDownEvent>(e =>
            {
                if (e.pointerType == "mouse" && e.button != 0) return;
                // Lần giữ cũ chưa thả mà có lần nhấn mới (mất sự kiện thả) thì kết thúc lần cũ trước
                if (KeoGiu) { if (keo.Id == e.pointerId && keo.Chip == chip) return; KeoXong(g); }
                keo.Id = e.pointerId; keo.Chip = chip; keo.Crop = crop; keo.From = e.position; keo.On = keo.Bo = false;
                chip.CapturePointer(e.pointerId); e.StopPropagation();
            });
            chip.RegisterCallback<PointerMoveEvent>(e =>
            {
                if (e.pointerId != keo.Id || keo.Chip != chip || keo.Bo) return;
                if (!keo.On)
                {
                    if (mFrame == null || (mFrame.WorldToLocal(e.position) - mFrame.WorldToLocal(keo.From)).magnitude < KEO_SLOP) return;
                    KeoBatDau(g); if (!keo.On) return;
                }
                KeoToi(g, e.position);
            });
            chip.RegisterCallback<PointerUpEvent>(e =>
            {
                if (e.pointerId != keo.Id || keo.Chip != chip) return;
                bool daKeo = keo.On || keo.Bo; KeoXong(g); e.StopPropagation();
                if (!daKeo) tap?.Invoke();
            });
            chip.RegisterCallback<PointerCancelEvent>(e => { if (e.pointerId == keo.Id && keo.Chip == chip) KeoXong(g); });
            chip.RegisterCallback<PointerCaptureOutEvent>(e => { if (e.pointerId == keo.Id && keo.Chip == chip) KeoXong(g); });
        }

        /// <summary>Bắt đầu kéo: cây chưa mở thì báo lý do và bỏ lần giữ này; được thì hiện hạt bay theo tay</summary>
        void KeoBatDau(Game g)
        {
            var t = g.TL; var c = TL.Crop(keo.Crop);
            if (t == null || c == null || mFrame == null) { keo.Bo = true; return; }
            if (c.MinLvl > t.Lvl) { MSay($"{c.Name} mở khi Lõi tới {TL.CoreName(c.MinLvl)}."); keo.Bo = true; return; }
            keo.On = true; keo.N = 0; keo.Last = -1; keo.Stop = keo.Said = null; keo.Prev = null; keo.Gieo.Clear();
            keo.Bong = Pic("hat_" + c.Id, 96, 96); keo.Bong.style.position = Position.Absolute; mFrame.Add(keo.Bong);
        }

        /// <summary>Con trỏ tới pos (tọa độ panel): hạt đi theo, mọi ô trên đoạn từ điểm trước tới điểm này lần lượt được xét gieo</summary>
        void KeoToi(Game g, Vector2 pos)
        {
            if (mFrame != null && keo.Bong != null) { var f = mFrame.WorldToLocal(pos); At(keo.Bong, f.x - 48, f.y - 84); keo.Bong.BringToFront(); }
            if (rvHost == null || rvHw <= 0) return;
            var lp = rvHost.WorldToLocal(pos); var a = keo.Prev ?? lp; keo.Prev = lp;
            int steps = Mathf.Clamp(Mathf.CeilToInt((lp - a).magnitude / (rvHw * 0.4f)), 1, 200), last = keo.Last; bool doi = false;
            for (int i = 1; i <= steps; i++) doi |= KeoO(g, RuongO(Vector2.Lerp(a, lp, i / (float)steps), false));
            if (doi || keo.Last != last) RuongVe(g, g.TL);
        }

        /// <summary>Con trỏ vào ô k: ô khóa thì báo cảnh mở (mỗi lời một lần), ô trống đã mở thì gieo bằng TlSow; trả true khi vừa gieo</summary>
        bool KeoO(Game g, int k)
        {
            if (k == keo.Last) return false;
            keo.Last = k; var t = g.TL;
            if (k < 0 || t == null || keo.Stop != null) return false;
            if (k >= t.Plots.Count) { var w = PlotKhoaWhy(t, k + 1); if (keo.Said != w) { keo.Said = w; MSay(w); } return false; }
            var p = t.Plots[k]; if (p.State != "empty") return false;
            var why = g.TlSow(p.Id, keo.Crop);
            if (why != null) { keo.Stop = why; MSay(why); return false; }
            keo.N++; keo.Gieo.Add(k);
            var em = keo.Chip?.Q<Label>(); if (em != null) em.text = Fmt.Num(g.TlCount(TL.SeedKey(keo.Crop)));
            return true;
        }

        /// <summary>Thả tay (hay mất con trỏ): bỏ hạt bay, báo số ô đã gieo (kèm lý do thôi gieo nếu có), dựng lại màn</summary>
        void KeoXong(Game g)
        {
            if (keo.Id < 0) return;
            int id = keo.Id; var chip = keo.Chip; keo.Id = -1; keo.Chip = null;
            if (chip != null && chip.HasPointerCapture(id)) chip.ReleasePointer(id);
            keo.Bong?.RemoveFromHierarchy(); keo.Bong = null;
            if (!keo.On) return;
            keo.On = false; keo.Last = -1;
            var c = TL.Crop(keo.Crop);
            if (keo.N > 0) MSay($"Đã gieo {keo.N} ô {c?.Name}." + (keo.Stop != null ? " " + keo.Stop : ""));
            else if (keo.Stop == null && keo.Said == null) MSay("Kéo hạt qua các ô trống đã mở để gieo.");
            mRev = -1;
        }

        /// <summary>
        /// Gác mỗi khung khi đang giữ hạt: ô hạt đã rời cây giao diện, hay con trỏ không còn nhấn quá 0,3 giây mà không có sự kiện thả (mất
        /// focus giữa lúc kéo) thì coi như thả tay, để màn không đứng mãi không dựng lại. Lần kéo của DevShot (không có ô hạt) không gác
        /// </summary>
        void KeoCanh(Game g, float dt)
        {
            if (!KeoGiu || keo.Chip == null) { keoNha = 0; return; }
            var pt = UnityEngine.InputSystem.Pointer.current;
            bool nha = keo.Chip.panel == null || (pt != null && !pt.press.isPressed);
            keoNha = nha ? keoNha + dt : 0;
            if (keo.Chip.panel == null || keoNha > 0.3f) KeoXong(g);
        }
        float keoNha;

        /// <summary>Bỏ lần kéo đang dở (màn đóng)</summary>
        void KeoHuy()
        {
            keo.Id = -1; keo.Chip = null; keo.On = keo.Bo = false; keo.Last = -1;
            keo.Bong?.RemoveFromHierarchy(); keo.Bong = null;
        }

        /// <summary>
        /// Công cụ chụp DevShot: kéo hạt crop qua tâm các ô số tu..toi (1..60) theo đúng đường kéo tay (nội suy, xét từng ô đi qua) rồi thả;
        /// giu là còn giữ hạt trên ô cuối (ảnh thấy hạt bay và viền ô đang nhắm)
        /// </summary>
        public void DevKeo(string crop, int tu, int toi, bool giu = false)
        {
            var g = app.G; if (g?.TL == null || rvHost == null || mFrame == null) return;
            KeoHuy(); keo.Id = 9999; keo.Crop = crop; KeoBatDau(g);
            if (!keo.On) { keo.Id = -1; return; }
            for (int n = tu; n <= toi; n++) KeoToi(g, rvHost.LocalToWorld(OTam(n - 1)));
            Debug.Log($"[LK ttg] kéo hạt {crop} qua ô {tu} tới {toi}: gieo {keo.N} ô" + (keo.Stop != null ? $", thôi gieo: {keo.Stop}" : ""));
            if (!giu) KeoXong(g);
        }
    }
}
