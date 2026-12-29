using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Khung tròn mặc thử (docs/thiet-ke/thoi-trang.md mục 15, 15.7; ảnh mẫu của chủ dự án 29/12/2026; client: [PlayerExhibit] của ui/b63938da
    /// với hai nút z左转, y右转): đĩa tròn hoa văn mây dựng bằng UI Toolkit, chân dung 3D (Portrait3D của bảng Nhân vật) đứng giữa, hai nút
    /// mũi tên cong vàng xoay trái, xoay phải bên dưới; kéo ngang trong khung cũng xoay. Chân dung mặc đồ đang mặc, các món trong 5 ô và món
    /// đang chọn đặt vào ô của chúng (một món, cả bộ của hộp, túi); thú cưỡi đang xem thì hiện riêng con thú như mẫu (Portrait3D.TryMountAlone).
    /// Chỉ là hình (Portrait3D.TryLook, TryMount), không đổi đồ, ngựa đang dùng; đóng bảng thì trả về ngoại hình thật
    /// </summary>
    public sealed partial class TuAoPanel
    {
        Portrait3D Pv => App != null && App.View != null ? App.View.Portrait : null;
        /// <summary>DevShot: món chọn sẵn ở lần vẽ kế (soi thử áo)</summary>
        public static string DevSel;
        /// <summary>Đang thử (bật máy quay chân dung); null là tắt</summary>
        string tryT;
        /// <summary>Hàng đang xem ở lần dựng trước (đổi hàng thì đặt lại góc xoay chân dung)</summary>
        string tryKey;
        /// <summary>Nút xoay đang giữ: 1 xoay trái, −1 xoay phải, 0 không giữ</summary>
        int rotDir;
        /// <summary>Tốc xoay khi giữ nút (độ mỗi giây) và bước xoay ngay khi bấm</summary>
        const float ROT_SPEED = 150, ROT_STEP = 15;

        /// <summary>
        /// Khung tròn tâm (cx, cy) bán kính R trong khối host: đĩa hoa văn, ảnh chân dung (cao khoảng 3,85 R, chân chạm mép dưới khung như
        /// mẫu), lớp bắt kéo xoay phủ khung tròn, hai nút xoay dưới khung
        /// </summary>
        void Circle(Game g, VisualElement host, float cx, float cy, float R)
        {
            var disc = new VisualElement { pickingMode = PickingMode.Ignore };
            disc.style.position = Position.Absolute; disc.style.left = cx - R; disc.style.top = cy - R; disc.style.width = disc.style.height = R * 2;
            disc.generateVisualContent += ctx => DrawDisc(ctx.painter2D, disc.contentRect);
            host.Add(disc);
            var pv = Pv;
            if (pv == null) { NoTry(); var l = T("Chưa có chân dung 3D để thử.", 26, "#cfdcd8", false); Place(l, cx - R, cy - 12, R * 2, 24); l.style.unityTextAlign = TextAnchor.MiddleCenter; host.Add(l); return; }
            SetTry(g, pv);
            var img = new Image { image = pv.Rt, scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore };
            // Người đứng: ảnh cao 3,85 R, chân chạm mép dưới khung như mẫu; thú cưỡi (khung ôm cả con thú) thu vào nửa dưới đĩa như mẫu
            if (Portrait3D.TryMount != null) Place(img, cx - 1.1f * R, cy - 1.05f * R, 2.2f * R, 2.75f * R);
            else Place(img, cx - 1.55f * R, cy - 2.05f * R, 3.1f * R, 3.85f * R);
            host.Add(img);
            // Lớp bắt kéo phủ khung tròn (ảnh chân dung tràn ra ngoài khung, không bắt chuột để không che 5 ô, danh sách)
            var drag = Box(cx - R * 1.1f, cy - R * 1.25f, R * 2.2f, R * 2.45f, true);
            drag.RegisterCallback<PointerDownEvent>(e => { if (e.button == 0) { pv.Grab(); e.StopPropagation(); } });
            host.Add(drag);
            float s = R * 0.3f;
            host.Add(RotBtn(pv, "tuao_rot_l", 1, cx - 0.52f * R - s / 2, cy + 1.4f * R - s / 2, s, "Xoay trái"));
            host.Add(RotBtn(pv, "tuao_rot_r", -1, cx + 0.46f * R - s / 2, cy + 1.4f * R - s / 2, s, "Xoay phải"));
        }

        /// <summary>Nút xoay (tranh z左转_a, y右转_a của client, tô vàng như mẫu): bấm là xoay ngay một bước, giữ thì xoay tiếp</summary>
        VisualElement RotBtn(Portrait3D pv, string art, int dir, float x, float y, float s, string tip)
        {
            var b = Box(x, y, s, s, true); b.tooltip = tip;
            var tex = Jx2Win.Tex(art);
            var gold = new Color(1f, 0.86f, 0.5f, 1);
            if (tex != null) { b.style.backgroundImage = new StyleBackground(tex); b.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit; b.style.unityBackgroundImageTintColor = gold; }
            else { var l = T(dir > 0 ? "↶" : "↷", 60, "#f3d27a"); l.style.unityTextAlign = TextAnchor.MiddleCenter; Place(l, 0, 0, s, s); b.Add(l); }
            b.RegisterCallback<PointerDownEvent>(e =>
            {
                if (e.button != 0) return;
                rotDir = dir; pv.Yaw += dir * ROT_STEP; e.StopPropagation();
                if (tex != null) b.style.backgroundImage = new StyleBackground(Jx2Win.Tex(art + "_1") ?? tex);
            });
            b.RegisterCallback<PointerUpEvent>(_ => { rotDir = 0; if (tex != null) b.style.backgroundImage = new StyleBackground(tex); });
            b.RegisterCallback<PointerLeaveEvent>(_ => { if (tex != null) b.style.backgroundImage = new StyleBackground(tex); });
            return b;
        }

        /// <summary>
        /// Đĩa tròn như mẫu: nền xanh tối, quầng xanh bạc hà dâng từ đáy (nhiều vòng mờ tâm lệch xuống), hai vòng viền sáng, bốn cuộn mây
        /// ở bốn góc chéo trong vành
        /// </summary>
        static void DrawDisc(Painter2D p, Rect r)
        {
            var c = r.center; float R = Mathf.Min(r.width, r.height) / 2; if (R < 4) return;
            p.fillColor = Theme.Col("#2b4446"); p.BeginPath(); p.Arc(c, R, Angle.Degrees(0), Angle.Degrees(360)); p.ClosePath(); p.Fill();
            const int N = 16;
            for (int i = 0; i < N; i++)
            {
                float t = i / (float)(N - 1);
                p.fillColor = new Color(0.45f, 0.76f, 0.66f, 0.075f);
                p.BeginPath(); p.Arc(c + new Vector2(0, R * 0.42f * t), R * (0.97f - 0.52f * t), Angle.Degrees(0), Angle.Degrees(360)); p.ClosePath(); p.Fill();
            }
            p.lineWidth = Mathf.Max(1, R * 0.014f);
            p.strokeColor = Theme.Col("#78a89e", 0.75f); p.BeginPath(); p.Arc(c, R - p.lineWidth / 2, Angle.Degrees(0), Angle.Degrees(360)); p.ClosePath(); p.Stroke();
            p.lineWidth = Mathf.Max(1, R * 0.008f);
            p.strokeColor = Theme.Col("#a6d6c8", 0.35f); p.BeginPath(); p.Arc(c, R * 0.9f, Angle.Degrees(0), Angle.Degrees(360)); p.ClosePath(); p.Stroke();
            // Cuộn mây: đường xoắn ở 45°, 135°, 225°, 315° trong vành
            p.strokeColor = Theme.Col("#9fd0c2", 0.32f); p.lineWidth = Mathf.Max(1, R * 0.018f);
            for (int q = 0; q < 4; q++)
            {
                float a = (45 + 90 * q) * Mathf.Deg2Rad; var o = c + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * R * 0.78f;
                float dir = q % 2 == 0 ? 1 : -1;
                p.BeginPath();
                for (int k = 0; k <= 24; k++)
                {
                    float t = k / 24f, ang = a + dir * t * Mathf.PI * 3.2f, rr = R * 0.12f * (1 - t * 0.8f);
                    var pt = o + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * rr;
                    if (k == 0) p.MoveTo(pt); else p.LineTo(pt);
                }
                p.Stroke();
            }
        }

        /// <summary>
        /// Look thử: đồ đang mặc, rồi các món trong 5 ô, rồi món đang chọn đặt vào ô của chúng (luôn hiện ngoại trang); thẻ Uẩn Linh mặc ngoại
        /// trang phần đó mang uẩn linh đang chọn. Thú cưỡi: con đang chọn hay con cuối trong 5 ô; mục Thú cưỡi chưa chọn gì thì con ở ô thú cưỡi
        /// </summary>
        void SetTry(Game g, Portrait3D pv)
        {
            var c = g.C;
            var eq = new JsMap<Item>(); foreach (var kv in c.Equip) eq[kv.Key] = kv.Value;
            string mount = null; bool back = false;
            void Wear(Ent e, bool sel)
            {
                if (e.Tpls != null) foreach (var st in e.Tpls) if (st != null) { eq[st.Slot] = ThoiTrang.Preview(st); if (sel && st.Slot == TrangSuc.LUNG) back = true; }
                if (e.Mount != null) mount = e.Mount;
            }
            foreach (var k in cart) if (ents.TryGetValue(k, out var e)) Wear(e, false);
            if (cur != null && ents.TryGetValue(cur, out var s)) Wear(s, true);
            if (tab == T_UL && selUl > 0 && ThoiTrang.Ul(selUl) is UlDef u) { var ui = UlPreview(g, u); if (ui != null) eq[ui.Slot] = ui; }
            if (mount == null && cur == null && RailOf(tab) == M_TC && g.HasMount(c.Mount)) mount = c.Mount;
            Portrait3D.TryLook = Chars.LookOf(c.Sect, c.Gender, c.HairStyle, c.HairColor, c.Species, eq, true);
            Portrait3D.TryMount = mount; Portrait3D.TryMountAlone = mount != null;
            tryT = "";
            // Đổi món đang xem thì về góc mặc định; món có trang sức lưng thì quay lưng ra trước. Thú cưỡi do Portrait3D tự đặt góc khi đổi con
            string key = (mount ?? "") + "|" + (cur ?? "") + "|" + selUl;
            if (key != tryKey)
            {
                tryKey = key;
                pv.Show(true);   // bật trước khi đặt góc: lần bật đầu Portrait3D về góc mặc định
                if (mount == null) pv.Yaw = back ? pv.Yaw0 - 180 : pv.Yaw0;
            }
        }

        /// <summary>Thôi thử: tắt máy quay chân dung, bỏ Look và thú cưỡi thử</summary>
        void NoTry() { tryT = null; tryKey = null; rotDir = 0; Portrait3D.TryLook = null; Portrait3D.TryMount = null; Portrait3D.TryMountAlone = false; }

        public override void Frame(Game g)
        {
            var pv = Pv; if (pv == null) return;
            bool on = tryT != null && Portrait3D.TryLook != null;
            pv.Show(on);
            if (!on) return;
            if (rotDir != 0)
            {
                var p = Pointer.current;
                if (p == null || !p.press.isPressed) rotDir = 0; else pv.Yaw += rotDir * ROT_SPEED * Time.unscaledDeltaTime;
            }
            pv.Draw(g, Time.unscaledDeltaTime);
        }

        public override void OnClose()
        {
            base.OnClose();
            NoTry();
            Pv?.Show(false);
        }
    }
}
