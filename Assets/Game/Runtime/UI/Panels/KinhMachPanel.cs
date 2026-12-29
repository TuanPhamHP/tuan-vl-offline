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
    /// Bảng Kinh mạch dạng đồ thị (docs/thiet-ke/giao-dien/kinh-mach.md mục 2; Data/KinhMach.cs, Sim/Game.KinhMach.cs): bản đồ 66 huyệt trên nền sao
    /// của client theo ô lưới client (15 điểm ảnh, gốc 8, 32, khung 736 × 580), đường nối vuông góc vẽ bằng Painter2D, tâm là người ngồi thiền với
    /// sáu hạt cảnh giới; cột phải là trạng thái chân khí, bốn ấn mạch và thẻ chi tiết (huyệt, mạch, cảnh giới). Cầm dọc thì xếp chồng. Huyệt, mạch
    /// đang chọn, lần bấm Tẩy thứ nhất, câu kết quả là state của giao diện, không vào save. Chỉ đọc state, bấm là gọi lệnh của Game
    /// </summary>
    public sealed class KinhMachPanel : GearPanelBase
    {
        public override string Id => "kinhmach";
        public override string Title => "Kinh mạch";
        public override bool InMenu => false;
        public override bool Themed => true;
        public override float Width => 1180;

        /// <summary>Màu mạch Nhậm, Đốc, Đới, Xung (mục 2.3)</summary>
        static readonly string[] MACH_COL = { "#8fe39b", "#f0d264", "#ff8f86", "#7db8ff" };
        const float W0 = 736, H0 = 580, G = 15, BX = 8, BY = 32, CENTER_X = 243, CENTER_Y = 165, CENTER_S = 245;
        /// <summary>Phần tranh nền được hiện: bỏ dải tiêu đề client (0–31) và đáy trống; huyệt nằm trong 57–532</summary>
        const float VY0 = 40, VY1 = 552;
        /// <summary>Tờ ngang: phần chiều cao tờ dành cho thanh tiêu đề và lề, còn lại cho bản đồ</summary>
        const float SHEET_CHROME = 84;
        /// <summary>Cầm dọc xem một mạch (0..3) hay toàn đồ (−1); −2 là chưa chọn, lần vẽ đầu lấy mạch của huyệt đang chọn (giao-dien/kinh-mach.md mục 2.1)</summary>
        static int viewMach = -2;
        static int selNode, selMach = -1, armMach = -1, joke; static bool selRealm, picked; static string result; static bool resultBad;
        float k, nodeS;

        /// <summary>Đã chạy DevSeed (chỉ trong phiên DevShot): mở bảng, tờ dựng lại khi đo xong cỡ đều giữ lựa chọn của hạt</summary>
        static bool seeded;
        public override void OnOpen(Game g) { base.OnOpen(g); if (!seeded) { picked = false; armMach = -1; } result = null; }

        /// <summary>
        /// DevShot ("kinhmach_*"): dựng sẵn trạng thái rồi mở bảng. "kinhmach_moi" chưa có cảnh giới; "kinhmach_vt" Võ Tôn, Nhậm Mạch thông tới Bách Li tầng 3,
        /// Đốc Mạch mở Thân Trụ (khóa Huyền Khu, Chí Dương), đủ chân khí, chọn Khúc Cốt tầng 4; "kinhmach_tay" như vt, đang hỏi lại tẩy Nhậm Mạch;
        /// "kinhmach_canh" như vt, mở thẻ cảnh giới; "kinhmach_kn" như vt, chọn Bách Li. Chỉ để chụp, không lưu
        /// </summary>
        public static void DevSeed(Game g, string tag)
        {
            var c = g.C; picked = true; seeded = true; result = null; armMach = -1; selMach = -1; selRealm = false; selNode = 1;
            foreach (var n in KinhMach.NODES) c.Mats.Delete(KinhMach.NodeKey(n.Id));
            c.Mats[KinhMach.K_QI] = 0; c.Mats[KinhMach.K_REALM] = 0;
            if (tag == "kinhmach_moi") { selRealm = true; g.Rev++; return; }
            c.Mats[KinhMach.K_REALM] = 4;
            foreach (var id in new[] { 1, 5, 6, 7, 10, 12, 14, 18, 15, 66, 13 }) c.Mats[KinhMach.NodeKey(id)] = 3;
            c.Mats[KinhMach.NodeKey(2)] = 2; c.Mats[KinhMach.NodeKey(27)] = 1;
            c.Mats[KinhMach.K_QI] = Math.Max(0, KinhMach.MAX_QI[4] - g.KmDanTian() - 50000);
            c.Mats[Shops.MatKey(KinhMach.DONG_NHAN, false)] = 7; c.Mats[KinhMach.K_TU_LINH_S] = 300 * 60;
            selNode = 5;
            if (tag == "kinhmach_tay") { selMach = 0; armMach = 0; c.Mats[Shops.MatKey(KinhMach.DICH_CAN, false)] = 1; }
            if (tag == "kinhmach_canh") selRealm = true;
            // "kinhmach_kn": như vt, chọn Bách Li (kỹ năng Cấp Tốc tầng 3) để soi ấn kỹ năng huyệt
            if (tag == "kinhmach_kn") selNode = KinhMach.SK_CAP_TOC;
            g.Refresh(); g.Rev++;
        }

        /* ---------- Atlas icon huyệt (Resources/Ui/KinhMach/huyet.png, Tools/Jx2Gen/gen_kinhmach_art.py) ---------- */
        static Texture2D atlas; static readonly Dictionary<int, Texture2D> cells = new Dictionary<int, Texture2D>();
        /// <summary>Icon huyệt id: khung 0 xám (chưa mở), khung 1 màu mạch</summary>
        static Texture2D Cell(int id, bool on)
        {
            int i = (id - 1) * 2 + (on ? 1 : 0);
            if (cells.TryGetValue(i, out var t)) return t;
            atlas = atlas ? atlas : ItemArt.UiPiece("KinhMach/huyet"); if (atlas == null) return null;
            int x = i % 12 * 32, y = atlas.height - (i / 12 + 1) * 32;
            try { t = new Texture2D(32, 32, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp }; t.SetPixels(atlas.GetPixels(x, y, 32, 32)); t.Apply(false, true); }
            catch (Exception) { t = null; }
            cells[i] = t; return t;
        }
        static void Pic(VisualElement e, Texture2D t, bool gray = false)
        {
            if (t == null) return;
            e.style.backgroundImage = new StyleBackground(t); e.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit;
            if (gray) e.style.unityBackgroundImageTintColor = new Color(0.45f, 0.45f, 0.45f, 1);
        }
        static VisualElement El(bool pick = false) => new VisualElement { pickingMode = pick ? PickingMode.Position : PickingMode.Ignore };
        static Vector2 Center(KmNode n, float k) => new Vector2((BX + n.X * G + 15) * k, (BY + n.Y * G + 15) * k);
        /// <summary>Ấn kiểu kiếm hiệp: ấn icon và chữ nhỏ bên dưới; chưa đủ điều kiện thì mờ nhưng vẫn bấm được để nghe lý do</summary>
        static Button Seal(string text, string icon, Action fn, bool ok, string col = "#f6ead0")
        {
            var b = new Button(fn) { text = "" }; b.style.backgroundColor = Color.clear; b.style.borderLeftWidth = b.style.borderRightWidth = b.style.borderTopWidth = b.style.borderBottomWidth = 0;
            b.style.minWidth = 70; b.style.flexDirection = FlexDirection.Column; b.style.alignItems = Align.Center; b.style.paddingLeft = b.style.paddingRight = 2; b.style.opacity = ok ? 1 : 0.5f;
            var s = UiIcons.Seal(icon, 40); s.pickingMode = PickingMode.Ignore; b.Add(s);
            var l = Lbl(text, 12, col, true); l.pickingMode = PickingMode.Ignore; b.Add(l);
            return b;
        }
        void Sel(Action set) { set(); result = null; armMach = -1; Host.Refresh(); }

        public override void Render(Game g)
        {
            // Mở bảng: chọn huyệt đầu tiên mở được ngay, không có thì thẻ cảnh giới
            if (!picked)
            {
                picked = true; selNode = 0; selMach = -1; selRealm = false;
                foreach (var n in KinhMach.NODES) if (g.KmNodeWhy(n.Id) == null) { selNode = n.Id; break; }
                if (selNode == 0) selRealm = true;
            }
            bool sheet = Sheet, tall = Tall;
            float rightW = !sheet ? 330 : tall ? 0 : 300;
            float mapW = !sheet ? Width - rightW - 48 : tall ? 520 : 1040 - rightW - 40;
            // Cầm dọc: bản đồ không rộng quá chỗ trống của tờ (điện thoại hẹp hơn 550 đơn vị tờ)
            if (tall && Host.RoomW > 0) mapW = Mathf.Min(mapW, Host.RoomW - 24);
            k = mapW / W0;
            // Tờ ngang thấp (điện thoại xoay ngang): bản đồ co cho vừa chiều cao, cột phải lấy phần ngang dư
            if (sheet && !tall && Host.SheetH > 0)
            {
                float kh = (Host.SheetH - SHEET_CHROME) / (VY1 - VY0);
                if (kh < k) { k = Mathf.Max(0.55f, kh); rightW = Mathf.Min(420, rightW + mapW - W0 * k); }
            }
            nodeS = Mathf.Max(26, (!sheet ? 40 : tall ? 30 : 35) * Mathf.Min(1, k * 1.05f));
            var root = El(); root.style.flexDirection = tall ? FlexDirection.Column : FlexDirection.Row; root.style.alignItems = Align.FlexStart;
            if (tall)
            {
                // Cầm dọc: tab bốn mạch và Toàn đồ thay bốn ấn; xem một mạch thì bản đồ phóng to mạch đó, có tên huyệt, không có tâm
                if (viewMach == -2) viewMach = KinhMach.Node(selNode)?.Mach ?? 0;
                root.Add(Status(g)); root.Add(ViewTabs(g)); var m = viewMach >= 0 ? MachMap(g, viewMach, mapW) : Map(g); m.style.marginTop = 6; root.Add(m); var cd = Card(g); cd.style.marginTop = 6; cd.style.alignSelf = Align.Stretch; root.Add(cd);
            }
            else
            {
                root.Add(Map(g));
                var right = El(); right.style.width = rightW; right.style.flexShrink = 0; right.style.marginLeft = 12;
                right.Add(Status(g)); right.Add(MachRow(g)); var cd = Card(g); cd.style.marginTop = 6; right.Add(cd);
                root.Add(right);
            }
            Body.Add(root);
        }

        /* ---------- Trạng thái (mục 2.2) ---------- */
        VisualElement Status(Game g)
        {
            int r = g.KmRealm; var f = El(); f.style.alignSelf = Align.Stretch;
            var top = Row(); top.style.alignItems = Align.Center;
            var nm = Lbl(r < 1 ? KinhMachTalk.NO_REALM : KinhMach.REALM[r], 16, Hud.KM_REALM_COL[r], true); nm.style.flexGrow = 1; top.Add(nm);
            if (g.KmTuLinhMin >= 1) top.Add(Lbl(string.Format(KinhMachTalk.TU_LINH, Fmt.Num(Math.Floor(g.KmTuLinhMin))), 12, "#cfe4ff"));
            f.Add(top);
            double cap = Math.Max(1, g.KmCap), dt = g.KmDanTian(), qi = g.KmQi;
            float pd = (float)Math.Min(1, dt / cap), pq = (float)Math.Min(1 - pd, qi / cap);
            var bar = El(); bar.style.height = 10; bar.style.marginTop = 4; bar.style.flexDirection = FlexDirection.Row; bar.style.backgroundColor = C("#0e1214"); Radius(bar, 3); bar.style.overflow = Overflow.Hidden;
            var b1 = El(); b1.style.width = Length.Percent(pd * 100); b1.style.backgroundColor = C("#e0a63e"); bar.Add(b1);
            var b2 = El(); b2.style.width = Length.Percent(pq * 100); b2.style.backgroundColor = C("#4fa8ea"); bar.Add(b2);
            f.Add(bar);
            var nums = Lbl($"Đan Điền {Fmt.Num(dt)} · Khí Hải {Fmt.Num(qi)} · Còn chứa được {Fmt.Num(g.KmRoom)} · Trần {Fmt.Num(g.KmCap)}", 12, GearUi.DIM);
            nums.style.whiteSpace = WhiteSpace.Normal; nums.style.marginTop = 3; f.Add(nums);
            return f;
        }

        /// <summary>Bốn ấn mạch: tên và chân khí đã đổ; chạm mở thẻ mạch (chưa tẩy gì)</summary>
        VisualElement MachRow(Game g)
        {
            var row = Row(true); row.style.marginTop = 4;
            for (int i = 0; i < 4; i++)
            {
                int m = i; double dt = g.KmDanTian(m);
                var b = Btn(KinhMach.MACH[m] + (dt > 0 ? " · " + Fmt.Num(dt) : ""), () => Sel(() => { selMach = m; selNode = 0; selRealm = false; }), selMach == m ? "#4a3a1a" : "#1e1a14", 12);
                b.style.color = C(MACH_COL[m]); b.style.marginRight = 4; b.style.marginBottom = 4; row.Add(b);
            }
            return row;
        }

        /* ---------- Bản đồ (mục 2.3, 2.4) ---------- */
        VisualElement Map(Game g) => Map(g, -1, 0, VY0, W0, VY1 - VY0);
        /// <summary>
        /// Bản đồ trong khung cắt (cx, cy, cw, ch) theo điểm ảnh tranh client; mach ≥ 0 thì chỉ vẽ đường nối và huyệt của mạch đó, không có tâm.
        /// Tên huyệt hiện khi xem một mạch hay bản đồ rộng trên 1000 đơn vị (mục 2.1)
        /// </summary>
        VisualElement Map(Game g, int mach, float cx, float cy, float cw, float ch)
        {
            var view = El(); view.style.width = cw * k; view.style.height = ch * k; view.style.flexShrink = 0; view.style.overflow = Overflow.Hidden; Radius(view, 4);
            var map = El(); map.style.position = Position.Absolute; map.style.left = -cx * k; map.style.top = -cy * k; map.style.width = W0 * k; map.style.height = H0 * k;
            view.Add(map);
            map.style.backgroundColor = C("#0a1020"); Pic(map, ItemArt.UiPiece("KinhMach/nen")); map.style.unityBackgroundScaleMode = ScaleMode.StretchToFill;
            // Đường nối: một element dưới các huyệt; hai đầu đã mở thì sáng dày 3, còn lại dày 1,6 mờ 38%
            var lines = El(); lines.style.position = Position.Absolute; lines.style.left = lines.style.top = 0; lines.style.width = W0 * k; lines.style.height = H0 * k;
            float kk = k;
            lines.generateVisualContent += mgc =>
            {
                var p = mgc.painter2D; p.lineJoin = LineJoin.Round; p.lineCap = LineCap.Round;
                foreach (var cn in KinhMach.CONNS)
                {
                    var a = KinhMach.Node(cn.From); var b = KinhMach.Node(cn.To); if (a == null || b == null) continue;
                    if (mach >= 0 && (a.Mach != mach || b.Mach != mach)) continue;
                    bool lit = g.KmLevel(a.Id) > 0 && g.KmLevel(b.Id) > 0; var col = C(MACH_COL[a.Mach]); if (!lit) col.a = 0.38f;
                    p.strokeColor = col; p.lineWidth = (lit ? 3f : 1.6f) * Mathf.Max(0.8f, kk);
                    Vector2 A = Center(a, kk), B = Center(b, kk); float mx = (BX + cn.Mark * G + 15) * kk, my = (BY + cn.Mark * G + 15) * kk;
                    p.BeginPath(); p.MoveTo(A);
                    switch (cn.Kind)
                    {
                        case "ND": p.LineTo(new Vector2(B.x, A.y)); break;
                        case "DN": p.LineTo(new Vector2(A.x, B.y)); break;
                        case "NDN": p.LineTo(new Vector2(mx, A.y)); p.LineTo(new Vector2(mx, B.y)); break;
                        case "DND": p.LineTo(new Vector2(A.x, my)); p.LineTo(new Vector2(B.x, my)); break;
                    }
                    p.LineTo(B); p.Stroke();
                }
            };
            map.Add(lines);
            if (mach < 0) map.Add(CenterPiece(g));
            bool names = mach >= 0 || W0 * k > 1000;
            foreach (var n in KinhMach.NODES)
            {
                if (mach >= 0 && n.Mach != mach) continue;
                map.Add(NodeEl(g, n));
                if (!names) continue;
                var ct = Center(n, k); var nl = Lbl(n.Name, Mathf.RoundToInt(Mathf.Clamp(nodeS * 0.26f, 10, 13)), "#f6ead0");
                nl.style.position = Position.Absolute; nl.style.width = 90; nl.style.left = ct.x - 45; nl.style.top = ct.y + nodeS / 2 + 1;
                nl.style.unityTextAlign = TextAnchor.UpperCenter; nl.style.unityTextOutlineWidth = 1; nl.style.unityTextOutlineColor = Color.black; nl.pickingMode = PickingMode.Ignore;
                map.Add(nl);
            }
            return view;
        }

        /// <summary>Cầm dọc: bản đồ một mạch phóng theo khung bao các huyệt của mạch (chừa chỗ tên huyệt), rộng width, cao tối đa 620</summary>
        VisualElement MachMap(Game g, int mach, float width)
        {
            float x0 = float.MaxValue, y0 = float.MaxValue, x1 = float.MinValue, y1 = float.MinValue;
            foreach (var n in KinhMach.NODES) { if (n.Mach != mach) continue; var c = Center(n, 1); x0 = Mathf.Min(x0, c.x); y0 = Mathf.Min(y0, c.y); x1 = Mathf.Max(x1, c.x); y1 = Mathf.Max(y1, c.y); }
            x0 -= 34; y0 -= 30; x1 += 34; y1 += 44;
            float cw = x1 - x0, ch = y1 - y0;
            k = Mathf.Min(width / cw, 620 / ch); nodeS = Mathf.Clamp(30 * k, 34, 50);
            return Map(g, mach, x0, y0, cw, ch);
        }

        /// <summary>Cầm dọc: bốn tab mạch (tên, chân khí đã đổ) và Toàn đồ; chạm tab mạch thì xem mạch đó và mở thẻ mạch</summary>
        VisualElement ViewTabs(Game g)
        {
            var row = Row(true); row.style.marginTop = 4;
            for (int i = 0; i < 4; i++)
            {
                int m = i; double dt = g.KmDanTian(m);
                var b = Btn(KinhMach.MACH[m] + (dt > 0 ? " · " + Fmt.Num(dt) : ""), () => Sel(() => { viewMach = m; selMach = m; selNode = 0; selRealm = false; }), viewMach == m ? "#4a3a1a" : "#1e1a14", 12);
                b.style.color = C(MACH_COL[m]); b.style.marginRight = 4; b.style.marginBottom = 4; row.Add(b);
            }
            var all = Btn("Toàn đồ", () => Sel(() => { viewMach = -1; }), viewMach == -1 ? "#4a3a1a" : "#1e1a14", 12); all.style.marginBottom = 4; row.Add(all);
            return row;
        }

        /// <summary>Tâm bản đồ: người ngồi thiền (thien_1 tới Võ Tôn, xám khi chưa có cảnh giới; thien_2 cho Võ Hoàng, Võ Thánh), viền màu cảnh giới, sáu hạt</summary>
        VisualElement CenterPiece(Game g)
        {
            int r = g.KmRealm; float s = CENTER_S * k;
            var c = El(true); c.style.position = Position.Absolute; c.style.left = CENTER_X * k; c.style.top = CENTER_Y * k; c.style.width = c.style.height = s;
            var ring = El(); ring.style.position = Position.Absolute; ring.style.left = ring.style.top = s * 0.06f; ring.style.width = ring.style.height = s * 0.88f; Radius(ring, s * 0.44f);
            Ui.Border(ring, Hud.KM_REALM_COL[r], 0.7f, Mathf.Max(2, 3 * k)); ring.style.backgroundColor = C(Hud.KM_REALM_COL[r], 0.10f); c.Add(ring);
            var pic = El(); pic.style.position = Position.Absolute; pic.style.left = pic.style.top = s * 0.08f; pic.style.width = pic.style.height = s * 0.84f;
            Pic(pic, ItemArt.UiPiece(r >= 5 ? "KinhMach/thien_2" : "KinhMach/thien_1"), r < 1); c.Add(pic);
            for (int i = 1; i <= 6; i++)
            {
                double ang = (222 + 53 * (i - 1)) * Math.PI / 180; float rad = s * 0.5f, bs = Mathf.Max(10, 14 * k);
                var b = El(); b.style.position = Position.Absolute; b.style.width = b.style.height = bs; Radius(b, bs / 2);
                b.style.left = s / 2 + rad * (float)Math.Cos(ang) - bs / 2; b.style.top = s / 2 - rad * (float)Math.Sin(ang) - bs / 2;
                b.style.backgroundColor = C(Hud.KM_REALM_COL[i], i <= r ? 1f : 0.22f); if (i == r) Ui.Border(b, "#fff1c9", 1, 2);
                c.Add(b);
            }
            c.AddManipulator(new Clickable(() => Sel(() => { selRealm = true; selNode = 0; selMach = -1; })));
            return c;
        }

        /// <summary>Một huyệt: icon xám hay màu, vòng sáu cung (cung đã thông màu mạch, cung cảnh giới cho phép xám sáng, còn lại tối), số tầng, quầng và chấm lục khi mở được, × đỏ khi tương xung, viền kem khi chọn</summary>
        VisualElement NodeEl(Game g, KmNode n)
        {
            int l = g.KmLevel(n.Id), realm = g.KmRealm; var w = g.KmNodeWhyOf(n.Id); bool can = w.Kind == Game.KmWhyKind.None, sel = !selRealm && selMach < 0 && selNode == n.Id;
            float s = nodeS; var ct = Center(n, k);
            var e = El(true); e.style.position = Position.Absolute; e.style.left = ct.x - s / 2; e.style.top = ct.y - s / 2; e.style.width = e.style.height = s;
            var col = C(MACH_COL[n.Mach]);
            e.generateVisualContent += mgc =>
            {
                var p = mgc.painter2D; var o = new Vector2(s / 2, s / 2); float rr = s / 2 + 1;
                if (can) { var gl = col; gl.a = 0.28f; p.fillColor = gl; p.BeginPath(); p.Arc(o, s / 2 + 4, Angle.Degrees(0), Angle.Degrees(360)); p.Fill(); }
                p.lineWidth = 2.4f;
                for (int i = 0; i < KinhMach.MAX_LEVEL; i++)
                {
                    p.strokeColor = i < l ? col : realm > i ? new Color(0.62f, 0.62f, 0.62f, 0.8f) : new Color(0.2f, 0.2f, 0.22f, 0.9f);
                    float a0 = -90 + i * 60 + 4; p.BeginPath(); p.Arc(o, rr, Angle.Degrees(a0), Angle.Degrees(a0 + 52)); p.Stroke();
                }
                if (sel) { p.strokeColor = C("#fff1c9"); p.lineWidth = 2; p.BeginPath(); p.Arc(o, rr + 3, Angle.Degrees(0), Angle.Degrees(360)); p.Stroke(); }
            };
            var ic = El(); ic.style.position = Position.Absolute; ic.style.left = ic.style.top = s * 0.12f; ic.style.width = ic.style.height = s * 0.76f; Pic(ic, Cell(n.Id, l > 0)); e.Add(ic);
            if (l > 0) { var nl = Lbl(Fmt.Num(l), Mathf.RoundToInt(Mathf.Max(10, s * 0.3f)), can ? "#ffff66" : "#ffffff", true); nl.style.position = Position.Absolute; nl.style.right = -3; nl.style.bottom = -4; nl.style.unityTextOutlineWidth = 1; nl.style.unityTextOutlineColor = Color.black; e.Add(nl); }
            if (can) { var d = El(); d.style.position = Position.Absolute; d.style.right = -2; d.style.top = -2; d.style.width = d.style.height = 7; Radius(d, 4); d.style.backgroundColor = C("#7dff6a"); e.Add(d); }
            if (w.Kind == Game.KmWhyKind.Clash) { var x = Lbl("×", Mathf.RoundToInt(Mathf.Max(12, s * 0.4f)), "#ff4d4d", true); x.style.position = Position.Absolute; x.style.left = -3; x.style.top = -6; e.Add(x); }
            int id = n.Id; e.AddManipulator(new Clickable(() => Sel(() => { selNode = id; selMach = -1; selRealm = false; })));
            return e;
        }

        /* ---------- Thẻ chi tiết (mục 2.5) ---------- */
        VisualElement Card(Game g)
        {
            var f = El(); f.style.backgroundColor = C("#14100c", 0.92f); Ui.Border(f, "#5a4326", 1, 1); Radius(f, 6);
            f.style.paddingLeft = f.style.paddingRight = 10; f.style.paddingTop = f.style.paddingBottom = 8;
            if (selRealm) RealmCard(g, f); else if (selMach >= 0) MachCard(g, f, selMach); else if (KinhMach.Node(selNode) != null) NodeCard(g, f, KinhMach.Node(selNode)); else RealmCard(g, f);
            return f;
        }
        static Label Txt(string t, int size, string col, bool bold = false) { var l = Lbl(t, size, col, bold); l.style.whiteSpace = WhiteSpace.Normal; l.style.marginTop = 3; return l; }
        void ResultLine(VisualElement f) { if (result != null) f.Add(Txt(result, 13, resultBad ? "#ff8a7a" : "#8fe07a", true)); }

        void NodeCard(Game g, VisualElement f, KmNode n)
        {
            int l = g.KmLevel(n.Id); var w = g.KmNodeWhyOf(n.Id); var col = MACH_COL[n.Mach];
            var head = Row(); head.style.alignItems = Align.Center;
            var ic = El(); ic.style.width = ic.style.height = 40; ic.style.flexShrink = 0; Pic(ic, Cell(n.Id, l > 0)); head.Add(ic);
            var hc = El(); hc.style.marginLeft = 8; hc.Add(Lbl(n.Name, 16, col, true)); hc.Add(Lbl($"{KinhMach.MACH[n.Mach]} · tầng {l}/{KinhMach.MAX_LEVEL}", 12, GearUi.DIM)); head.Add(hc);
            f.Add(head);
            // Câu kết quả thay chỗ lời dẫn và câu nhắc; chọn lại huyệt thì hiện lại
            if (result != null) ResultLine(f);
            else
            {
                f.Add(Txt(n.Desc, 13, "#d8c08a"));
                if (l + 1 >= 4 && l < KinhMach.MAX_LEVEL) f.Add(Txt(KinhMachTalk.NODE_RISK, 12, GearUi.DIM));
            }
            if (KinhMach.IsRoot(n.Id)) f.Add(Txt(string.Format(KinhMachTalk.ROOT_NOTE, KinhMach.Node(KinhMach.LAST[n.Mach]).Name), 12, GearUi.DIM));
            foreach (var a in n.Attrs)
            {
                if (a.Skill > 0)
                {
                    // Kỹ năng huyệt cuối mạch (vòng 3a): chữ kỹ năng, ấn Dùng hay Bật/Tắt khi đã thông
                    f.Add(Txt(KinhMach.SkillText(n.Id, Math.Max(1, l)), 12, l > 0 ? "#ffffff" : GearUi.DIM));
                    if (l > 0 && n.Id != KinhMach.SK_NOI_HOA)
                    {
                        int sid = n.Id; double cd = g.KmSkillCd(sid); bool tog = sid == KinhMach.SK_CAP_TOC;
                        string cap = tog ? (g.KmCapTocOn ? "Tắt" : "Bật") : cd > 0 ? $"{Fmt.Num(Math.Ceiling(cd))} giây" : "Dùng";
                        var sr = Row(); sr.style.justifyContent = Justify.FlexEnd;
                        sr.Add(Seal(cap, "luyen_ky", () => { var w0 = g.KmSkillWhy(sid); if (w0 != null) { result = w0; resultBad = true; } else if (g.KmSkillUse(sid)) { result = KinhMach.SkillName(sid) + (tog ? (g.KmCapTocOn ? " đã bật." : " đã tắt.") : " đã dùng."); resultBad = false; } Host.Refresh(); }, g.KmSkillWhy(sid) == null));
                        f.Add(sr);
                    }
                    continue;
                }
                bool live = KinhMach.Live(a, Math.Max(1, FirstOn(a)), n.Id).Count > 0 || a.Magic == "state_npc_event_2_magic" && KinhMach.TrigLive(n.Id) || KinhMach.SpecialLive(a.Magic); string tail = live ? "" : " " + KinhMachTalk.NOT_LIVE;
                bool shown = false;
                if (l > 0 && a.V[l - 1] != 0) { f.Add(Txt($"Tầng {l}: {KinhMach.Text(a, l)}{tail}", 12, live ? "#ffffff" : GearUi.DIM)); shown = true; }
                if (l < KinhMach.MAX_LEVEL && a.V[l] != 0) { f.Add(Txt($"Tầng {l + 1}: {KinhMach.Text(a, l + 1)}{tail}", 12, live ? "#8fe07a" : GearUi.DIM)); shown = true; }
                if (!shown) { int fo = FirstOn(a); if (fo > 0) f.Add(Txt($"Tầng {fo}: {KinhMach.Text(a, fo)}{tail}", 12, GearUi.DIM)); }
            }
            // Lý do chưa mở bằng chữ đỏ; tên huyệt trong lý do bấm được, bản đồ chọn huyệt đó
            if (w.Kind != Game.KmWhyKind.None && w.Kind != Game.KmWhyKind.Full)
            {
                f.Add(Txt(g.KmWhyText(w), 13, "#ff8a7a"));
                if (w.Nodes != null)
                {
                    var jr = Row(true);
                    foreach (var pid in w.Nodes)
                    {
                        int pp = pid; var pn = KinhMach.Node(pp);
                        var jb = Btn("› " + pn.Name, () => Sel(() => { selNode = pp; selMach = -1; selRealm = false; }), "#2a1f14", 12); jb.style.color = C(MACH_COL[pn.Mach]); jb.style.marginRight = 4; jr.Add(jb);
                    }
                    f.Add(jr);
                }
            }
            if (l >= KinhMach.MAX_LEVEL) { f.Add(Txt(KinhMachTalk.NODE_FULL, 13, "#8fe07a")); return; }
            // Hàng đáy: chân khí cần, vật liệu đang có/cần, tỉ lệ, ấn Đả thông
            double q = n.Qi[l]; var (mid, mn) = KinhMach.MAT[l + 1]; double rate = g.KmNodeRate(n.Id);
            var foot = Row(); foot.style.alignItems = Align.Center; foot.style.marginTop = 6;
            var qc = Row(); qc.style.alignItems = Align.Center; qc.style.marginRight = 10;
            var qi = El(); qi.style.width = qi.style.height = 26; Pic(qi, ItemArt.UiPiece("KinhMach/chan_khi")); qc.Add(qi);
            qc.Add(Lbl(Fmt.Num(q), 13, g.KmQi < q ? "#ff8a7a" : "#e8dcc4", true)); foot.Add(qc);
            if (mid != null)
            {
                double h = g.GoodsHave(mid, true) + g.GoodsHave(mid, false);
                var mc = Row(); mc.style.alignItems = Align.Center; mc.style.marginRight = 10;
                var mi = El(); mi.style.width = mi.style.height = 26; Pic(mi, ItemArt.Goods(mid, true)); mc.Add(mi);
                mc.Add(Lbl($"{Fmt.Num(h)}/{Fmt.Num(mn)}", 13, h < mn ? "#ff8a7a" : "#e8dcc4", true)); foot.Add(mc);
            }
            if (rate < 100) foot.Add(Lbl($"{Fmt.Num(rate)}% thành", 12, "#ffcf3f", true));
            var sp = El(); sp.style.flexGrow = 1; foot.Add(sp);
            int id = n.Id;
            foot.Add(Seal(KinhMachTalk.BTN_NODE, "luyen_ky", () =>
            {
                // Hỏi lý do TRƯỚC khi bấm: null trước mà lệnh trả false là hụt (hụt xong hết chân khí thì lý do sau đã khác)
                var w0 = g.KmNodeWhy(id);
                if (w0 != null) { result = w0; resultBad = true; }
                else if (g.KmNodeUp(id)) { result = g.KmLastText; resultBad = false; }
                else { result = g.KmLastText + " " + KinhMachTalk.MISS_JOKE[joke++ % KinhMachTalk.MISS_JOKE.Length]; resultBad = true; }
                Host.Refresh();
            }, w.Kind == Game.KmWhyKind.None));
            f.Add(foot);
        }
        /// <summary>Tầng đầu tiên thuộc tính có trị (0 khi không có)</summary>
        static int FirstOn(KmAttr a) { for (int i = 0; i < a.V.Length; i++) if (a.V[i] != 0) return i + 1; return 0; }

        void MachCard(Game g, VisualElement f, int m)
        {
            int opened = 0, total = 0; foreach (var n in KinhMach.NODES) if (n.Mach == m) { total++; if (g.KmLevel(n.Id) > 0) opened++; }
            var last = KinhMach.Node(KinhMach.LAST[m]); double dt = g.KmDanTian(m);
            f.Add(Lbl(KinhMach.MACH[m], 16, MACH_COL[m], true));
            f.Add(Txt($"{opened}/{total} huyệt đã mở · chân khí đã đổ {Fmt.Num(dt)}", 12, "#e8dcc4"));
            ResultLine(f);
            if (armMach != m) f.Add(Txt(KinhMach.Node(KinhMach.ROOT[m]).Desc, 13, "#d8c08a"));
            f.Add(Txt($"Huyệt cuối {last.Name} tầng {g.KmLevel(last.Id)}/{KinhMach.MAX_LEVEL}", 12, "#e8dcc4"));
            foreach (var a in last.Attrs) if (a.Skill > 0) { int ll = g.KmLevel(last.Id); f.Add(Txt(KinhMach.SkillText(last.Id, Math.Max(1, ll)), 12, ll > 0 ? "#ffffff" : GearUi.DIM)); }
            if (armMach == m)
                f.Add(Txt(string.Format(KinhMachTalk.RESET_ASK, opened, Fmt.Num(dt), ItemLooks.Goods(KinhMach.DONG_NHAN)?.Name, ItemLooks.Goods(KinhMach.NGAN_NHAN)?.Name), 13, "#ff8a7a"));
            double h = g.GoodsHave(KinhMach.DICH_CAN, true) + g.GoodsHave(KinhMach.DICH_CAN, false);
            var foot = Row(); foot.style.alignItems = Align.Center; foot.style.marginTop = 6;
            var di = El(); di.style.width = di.style.height = 26; Pic(di, ItemArt.Goods(KinhMach.DICH_CAN, true)); foot.Add(di);
            foot.Add(Lbl($"{Fmt.Num(h)}/1", 13, h < 1 ? "#ff8a7a" : "#e8dcc4", true));
            var sp = El(); sp.style.flexGrow = 1; foot.Add(sp);
            bool arm = armMach == m;
            foot.Add(Seal(arm ? KinhMachTalk.BTN_RESET_ARM : KinhMachTalk.BTN_RESET, "dem_lai", () =>
            {
                var why = g.KmResetWhy(m);
                if (why != null) { result = why; resultBad = true; armMach = -1; }
                else if (armMach != m) { armMach = m; result = null; }
                else { armMach = -1; if (g.KmReset(m)) { result = g.KmLastText; resultBad = false; } else { result = g.KmResetWhy(m); resultBad = true; } }
                Host.Refresh();
            }, g.KmResetWhy(m) == null, arm ? "#ff8a7a" : "#f6ead0"));
            f.Add(foot);
        }

        void RealmCard(Game g, VisualElement f)
        {
            int r = g.KmRealm;
            f.Add(Lbl(r < 1 ? KinhMachTalk.NO_REALM : KinhMach.REALM[r], 16, Hud.KM_REALM_COL[r], true));
            for (int i = 1; i < KinhMach.REALM.Length; i++)
            {
                var row = Row(); row.style.alignItems = Align.Center; row.style.marginTop = 3; row.style.paddingLeft = row.style.paddingRight = 4;
                if (i == r) { row.style.backgroundColor = C("#4a3a1a", 0.6f); Radius(row, 3); }
                var b = El(); b.style.width = b.style.height = 10; Radius(b, 5); b.style.backgroundColor = C(Hud.KM_REALM_COL[i], i <= r ? 1 : 0.35f); row.Add(b);
                var nm = Lbl(KinhMach.REALM[i], 13, Hud.KM_REALM_COL[i], true); nm.style.width = 86; nm.style.marginLeft = 6; row.Add(nm);
                var t = Lbl($"chân khí {Fmt.Num(KinhMach.MAX_QI[i])} · tiềm năng {Fmt.Num(Attrs.TotalCap(KinhMach.ATTR_CAP[i], g.C.Rebirth))} · tầng {i}", 12, "#e8dcc4"); t.style.flexShrink = 1; row.Add(t);
                f.Add(row);
            }
            if (r < KinhMach.REALM.Length - 1)
            {
                var foot = Row(); foot.style.justifyContent = Justify.FlexEnd; foot.style.marginTop = 6;
                foot.Add(Seal(KinhMachTalk.BTN_GO, "di_toi", () => { Host.Close(); App?.GoNpcAt(KinhMach.NPC); }, true));
                f.Add(foot);
            }
        }
    }
}
