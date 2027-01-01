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
        /// <summary>Khe giữa hai luống (phần bề sâu một luống), phần ô vẽ trong chỗ của nó theo chiều dọc luống, độ nổi ô chọn</summary>
        const float RV_GAP = 0.26f, RV_FILL = 0.94f, RV_NOI = 9;
        /// <summary>
        /// Mảnh ruộng nâu của tranh nền trong_linh_dien (phần theo bề ngang, bề cao tranh; đo 30/12/2026): góc trái, trên, phải, dưới. Lưới ô
        /// nằm trong mảnh ruộng này, co về tâm theo RV_CO (và thêm nếu hai góc trái phải bị cắt), luống song song cạnh trái trên như luống đất
        /// của tranh (chủ dự án chê lưới cũ lệch và tràn ra cỏ)
        /// </summary>
        static readonly Vector2 RUONG_L = new Vector2(0.003f, 0.535f), RUONG_T = new Vector2(0.501f, 0.335f), RUONG_R = new Vector2(0.992f, 0.535f), RUONG_B = new Vector2(0.5f, 0.825f);
        const float RV_CO = 0.9f;
        /// <summary>Số luống ít nhất chia theo bề sâu mảnh ruộng: đầu game ô to, hiện quá RV_ROWS luống thì chia theo số luống đang hiện (tối đa 10)</summary>
        const int RV_ROWS = 6;
        /// <summary>Số luống chia bề sâu lúc này (RuongHinh đặt)</summary>
        int rvRows = RV_ROWS;
        /// <summary>Tranh o_ruong 246 × 148: mặt trên là hình thoi, góc trái và phải ở 69/148 chiều cao, đỉnh trên, dưới cách đó 0,2725 bề ngang</summary>
        const float O_W = 246, O_H = 148, O_CY = 69, O_HH = 0.2725f * 246;
        /// <summary>Quãng kéo (đơn vị khung thiết kế) trước khi chạm hạt thành kéo hạt</summary>
        const float KEO_SLOP = 14;
        /// <summary>Màu viền ô đang nhắm khi kéo: gieo được, không gieo được</summary>
        const string DICH_OK = "#9be05a", DICH_KO = "#e5533c";

        /// <summary>Hệ số phóng của cảnh trong (ManBuild đặt): lớn hơn 1 là màn hẹp hơn khung thiết kế, tranh bị cắt hai bên</summary>
        float mPicS = 1;
        /// <summary>Bề rộng khung chứa cảnh trong (đơn vị khung thiết kế): PIC_W ở màn ngang, cả bề ngang ở màn dọc</summary>
        float mPicCw = PIC_W;
        /// <summary>Lớp nhận chạm và lớp vẽ ô của tranh ruộng</summary>
        VisualElement rvHost, rvLop;
        /// <summary>Số ô hiện (mở và khóa), số luống hiện, nửa bề ngang, nửa bề cao trung bình của ô (cỡ cây, dấu theo đó)</summary>
        int rvShown, rvNl; float rvHw, rvHh;
        /// <summary>Bốn góc lưới ô trong cảnh trong (góc trái, trên, phải, dưới của mảnh ruộng đã co)</summary>
        Vector2 rvL, rvT, rvR, rvB;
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
        /// Hình học lưới: số ô hiện theo luật của map; lưới là mảnh ruộng nâu của tranh nền (RUONG_*) co về tâm theo RV_CO, co thêm nếu góc trái,
        /// phải lố ra phần tranh bị cắt hai bên khi màn hẹp. Ô k (luống l = k ÷ 6, vị trí u = k mod 6) là hình bình hành nội suy song tuyến
        /// trong lưới: u chạy dọc cạnh trái trên (từ góc trái về góc trên), luống 1 ở sau cùng (sát cạnh trái trên), rvRows luống theo bề sâu
        /// </summary>
        void RuongHinh(TlState t)
        {
            int mo = t.Plots.Count; rvShown = 0;
            for (int n = 1; n <= LUONG * LUONG_MAX; n++) if (TtgBoTri.OHien(n, mo) != TtgOHien.An) rvShown = n;
            rvNl = Math.Max(1, (rvShown + LUONG - 1) / LUONG); rvRows = Math.Max(RV_ROWS, rvNl);
            rvM = Mathf.Max(0, (PIC_W - mPicCw / mPicS) / 2);
            // Tranh nền đặt như ManCanh: cao 776, rộng theo tỉ lệ tranh, giữa khung, lên 5
            var tex = TtgArt.Tex("trong_linh_dien"); float bw = tex != null ? 776f * tex.width / Mathf.Max(1, tex.height) : 776, bx = (PIC_W - bw) / 2;
            Vector2 Sc(Vector2 n) => new Vector2(bx + n.x * bw, -5 + n.y * 776);
            Vector2 fl = Sc(RUONG_L), ft = Sc(RUONG_T), fr = Sc(RUONG_R), fb = Sc(RUONG_B), c = (fl + ft + fr + fb) / 4;
            float x0 = rvM + 14, x1 = PIC_W - rvM - 14;
            float f = Mathf.Min(RV_CO, Mathf.Min((c.x - x0) / Mathf.Max(1, c.x - fl.x), (x1 - c.x) / Mathf.Max(1, fr.x - c.x)));
            rvL = c + (fl - c) * f; rvT = c + (ft - c) * f; rvR = c + (fr - c) * f; rvB = c + (fb - c) * f;
            var g0 = OGoc(0, 1, 0); rvHw = (g0[2].x - g0[0].x) / 2; rvHh = (g0[3].y - g0[1].y) / 2;
        }

        /// <summary>Điểm (s, r) của lưới: s dọc luống (0 góc trái, 1 góc trên), r theo bề sâu (0 cạnh trái trên, 1 cạnh dưới phải)</summary>
        Vector2 RvQ(float s, float r) => Vector2.Lerp(Vector2.Lerp(rvL, rvT, s), Vector2.Lerp(rvB, rvR, s), r);

        /// <summary>Khoảng s, r của ô k (f là phần ô vẽ trong chỗ của nó theo chiều dọc luống)</summary>
        void OKhoang(int k, float f, out float s0, out float s1, out float r0, out float r1)
        {
            int u = k % LUONG, l = k / LUONG; float m = (1 - f) / 2, tot = rvRows + (rvRows - 1) * RV_GAP;
            s0 = (u + m) / LUONG; s1 = (u + 1 - m) / LUONG; r0 = l * (1 + RV_GAP) / tot; r1 = (l * (1 + RV_GAP) + 1) / tot;
        }

        /// <summary>Tâm mặt trên của ô thứ k (0..59) trong lớp ô</summary>
        Vector2 OTam(int k) { OKhoang(k, RV_FILL, out var s0, out var s1, out var r0, out var r1); return RvQ((s0 + s1) / 2, (r0 + r1) / 2); }

        /// <summary>Bốn góc mặt ô k (trái, trên, phải, dưới), phóng quanh tâm theo f, nâng lên lift (ô đang chọn nổi lên)</summary>
        Vector2[] OGoc(int k, float f, float lift)
        {
            OKhoang(k, RV_FILL, out var s0, out var s1, out var r0, out var r1);
            var g = new[] { RvQ(s0, r0), RvQ(s1, r0), RvQ(s1, r1), RvQ(s0, r1) };
            Vector2 c = (g[0] + g[1] + g[2] + g[3]) / 4;
            for (int i = 0; i < 4; i++) g[i] = c + (g[i] - c) * f - new Vector2(0, lift);
            return g;
        }

        /// <summary>Điểm p nằm trong tứ giác lồi q (bốn đỉnh theo một chiều)</summary>
        static bool TrongTuGiac(Vector2 p, Vector2[] q)
        {
            float sg = 0;
            for (int i = 0; i < 4; i++)
            {
                Vector2 a = q[i], b = q[(i + 1) % 4]; float cr = (b.x - a.x) * (p.y - a.y) - (b.y - a.y) * (p.x - a.x);
                if (cr == 0) continue; if (sg == 0) sg = Mathf.Sign(cr); else if (Mathf.Sign(cr) != sg) return false;
            }
            return true;
        }

        /// <summary>Ô dưới điểm lp (tọa độ lớp ô): theo mặt ô (ô trước ưu tiên); cay thì chạm vào cây (ô trước ưu tiên) cũng tính. −1 là không ô nào</summary>
        int RuongO(Vector2 lp, bool cay)
        {
            if (rvHw <= 0) return -1;
            int best = -1; float by = float.MinValue;
            for (int k = 0; k < rvShown; k++)
            {
                var c = OTam(k); if (Mathf.Abs(lp.x - c.x) > rvHw * 2.2f || Mathf.Abs(lp.y - c.y) > rvHh * 2.5f) continue;
                if (TrongTuGiac(lp, OGoc(k, 1.04f, 0)) && c.y > by) { by = c.y; best = k; }
            }
            if (best >= 0) return best;
            if (cay) for (int i = rvCay.Count - 1; i >= 0; i--) if (rvCay[i].r.Contains(lp)) return rvCay[i].k;
            return -1;
        }

        /// <summary>
        /// Tranh ô (o_ruong, o_ruong_khoa) kéo xiên vừa mặt ô g (trái, trên, phải, dưới): mặt thoi của tranh khớp bốn góc, phần thành đất dưới
        /// mặt theo cùng phép biến đổi; vẽ bằng lưới hai tam giác
        /// </summary>
        static VisualElement OTranh(string name, Vector2[] g, float alpha)
        {
            var tex = TtgArt.Tex(name);
            var e = new VisualElement { pickingMode = PickingMode.Ignore }; Ui.Abs(e, 0, 0, 0, 0);
            if (tex == null) return e;
            // Điểm (x, y) điểm ảnh của tranh → cảnh: theo hai cạnh mặt thoi (góc trái → góc trên, góc trái → góc dưới)
            Vector2 e1 = g[1] - g[0], e2 = g[3] - g[0];
            Vector2 M(float x, float y) { float a = x / (O_W / 2), b = (y - O_CY) / O_HH; return g[0] + e1 * ((a - b) / 2) + e2 * ((a + b) / 2); }
            var p = new[] { M(0, 0), M(O_W, 0), M(O_W, O_H), M(0, O_H) };
            var tint = new Color(1, 1, 1, alpha);
            e.generateVisualContent += mgc =>
            {
                var mesh = mgc.Allocate(4, 6, tex);
                mesh.SetAllVertices(new[]
                {
                    new Vertex { position = new Vector3(p[0].x, p[0].y, Vertex.nearZ), tint = tint, uv = new Vector2(0, 1) },
                    new Vertex { position = new Vector3(p[1].x, p[1].y, Vertex.nearZ), tint = tint, uv = new Vector2(1, 1) },
                    new Vertex { position = new Vector3(p[2].x, p[2].y, Vertex.nearZ), tint = tint, uv = new Vector2(1, 0) },
                    new Vertex { position = new Vector3(p[3].x, p[3].y, Vertex.nearZ), tint = tint, uv = new Vector2(0, 0) },
                });
                mesh.SetAllIndices(new ushort[] { 0, 1, 2, 0, 2, 3 });
            };
            return e;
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
            // Thứ tự vẽ: tâm ô từ trên xuống
            var ord = new List<int>(rvShown); for (int k = 0; k < rvShown; k++) ord.Add(k);
            ord.Sort((a, b) => OTam(a).y.CompareTo(OTam(b).y));
            Vector2 Tam(int k) { var c = OTam(k); if (k == sel) c.y -= RV_NOI; return c; }
            foreach (int k in ord)
            {
                // Ô khóa: mở ở cảnh kế tiếp thì mờ nhẹ, cảnh xa hơn thì mờ hẳn
                float a = k < mo ? 1 : CanhMoO(t, k + 1) == TL.RealmIdx(t.Lvl) + 1 ? 0.8f : 0.45f;
                rvLop.Add(OTranh(k < mo ? "o_ruong" : "o_ruong_khoa", OGoc(k, 1, k == sel ? RV_NOI : 0), a));
            }
            // Luống đang chọn ở Cả ruộng: hình bình hành ôm các ô đã hiện của luống
            if (mTab == "ca" && selLuong >= 0 && selLuong < rvNl)
            {
                int k0 = selLuong * LUONG, k1 = Math.Min(rvShown, k0 + LUONG) - 1;
                if (k1 >= k0)
                {
                    var ga = OGoc(k0, 1.06f, 0); var gb = OGoc(k1, 1.06f, 0);
                    rvLop.Add(Vien(new[] { ga[0], gb[1], gb[2], ga[3] }, VANH, VIEN, 4));
                }
            }
            if (sel >= 0) rvLop.Add(Vien(OGoc(sel, 1.02f, RV_NOI), VANH, VIEN, 5));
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
                if (col != null) rvLop.Add(Vien(OGoc(k, 1, k == sel ? RV_NOI : 0), col, VIEN, 5));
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
