using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Tuyết rơi phủ màn hình (chủ dự án chốt 29/12/2026): hạt nhỏ, lác đác, phần lớn là chấm tròn mềm nhiều cỡ, một phần tám là bông tuyết
    /// sáu cánh rất nhỏ. Hạt rơi chéo nhẹ theo gió, lắc ngang hình sin, hạt to rơi nhanh và đậm hơn hạt nhỏ để có chiều sâu, ra khỏi màn thì
    /// quay vòng lên mép trên.
    /// Một VisualElement tự vẽ bằng lưới có màu theo đỉnh (generateVisualContent, không texture, không Painter2D): chấm là quạt hai vòng 12 đoạn,
    /// lõi đặc mờ dần ra mép nên mềm mà không cần khử răng cưa; cánh là hình nêm có sống đặc, hai mép trong suốt. Mảng hạt cố định MAX phần tử,
    /// mỗi khung chỉ tính lại vị trí rồi ghi lưới, không cấp phát. Chi phí ước: nhiều nhất khoảng 3.500 đỉnh, 12.200 chỉ số mỗi khung (100 hạt,
    /// bông tuyết có nhánh), dưới 0,1 ms CPU; lưới gộp lượt vẽ với giao diện, hạt chỉ vài điểm ảnh nên GPU gần như không tốn.
    /// Số hạt theo diện tích màn tính bằng điểm CSS (bản web) hay dp (bản cài): BASE hạt cho 1600 × 900, máy tính khoảng 60 tới 100, điện
    /// thoại xoay ngang khoảng 56; mức hiệu ứng Thấp (FxLevel) còn một nửa. Cỡ hạt 1,5 tới 4 điểm CSS nhân theo Cỡ giao diện (Quality.UiScale).
    /// Gắn ở ba gốc giao diện: HUD (dưới lớp chữ trên thế giới, nên nằm trên cảnh mà dưới tên, số sát thương, HUD và mọi bảng), màn chọn
    /// nhân vật (trên tranh nền, dưới tấm chọn và nút) và màn tạo nhân vật (dưới thẻ). Màn đầu là UIDocument riêng phủ kín HUD, nên chỉ lớp có
    /// Layer lớn nhất (cùng Layer thì lớp gắn sau) chạy và vẽ, lớp bị che thì xóa lưới và đứng yên. Tab ẩn (App.PageHidden) thì không cập nhật.
    /// Không chặn chạm, bấm (PickingMode.Ignore). Bật, tắt ở Cài đặt → Hiển thị (On, lưu ở PlayerPrefs theo máy, không đụng save).
    /// </summary>
    public sealed class Snow : VisualElement
    {
        const string KEY = "lk_snow";
        static int on = -1;
        /// <summary>Công tắc "Tuyết rơi" của Cài đặt, mặc định bật; lưu theo máy ở PlayerPrefs</summary>
        public static bool On
        {
            get { if (on < 0) on = PlayerPrefs.GetInt(KEY, 1) != 0 ? 1 : 0; return on == 1; }
            set { on = value ? 1 : 0; PlayerPrefs.SetInt(KEY, on); PlayerPrefs.Save(); }
        }

        /// <summary>Số hạt cho màn 1600 × 900 điểm CSS; hệ số diện tích là (diện tích / 1600 × 900) mũ AREA_POW, kẹp trong [AREA_MIN, AREA_MAX]</summary>
        const int BASE = 80, MAX = 100;
        const float AREA_POW = 0.35f, AREA_MIN = 0.7f, AREA_MAX = 1.25f;
        /// <summary>Hạt thứ i là bông tuyết sáu cánh khi i % STAR_EVERY == STAR_AT (một phần tám, giữ tỉ lệ khi số hạt đổi)</summary>
        const int STAR_EVERY = 8, STAR_AT = 3;
        /// <summary>Gió (điểm CSS mỗi giây, dương là sang phải): nền cộng hai sóng chậm để thỉnh thoảng có cơn gió</summary>
        const float WIND = 12, WIND_A = 8, WIND_B = 3;
        /// <summary>Lề quay vòng theo phần chiều rộng, chiều cao màn</summary>
        const float WRAP = 0.04f;
        const float TAU = 6.2831853f, ARM = 1.0471976f;
        /// <summary>Màu hạt: trắng ngả lam rất nhẹ</summary>
        const byte CR = 245, CG = 250, CB = 255;

        /// <summary>Số đoạn của chấm tròn; một chấm DOT_V đỉnh, DOT_I chỉ số (quạt lõi cộng vành mờ)</summary>
        const int SEG = 12, DOT_V = 1 + 2 * SEG, DOT_I = SEG * 3 + SEG * 6;
        /// <summary>Đỉnh, chỉ số của một hình nêm (cánh, nhánh)</summary>
        const int WEDGE_V = 4, WEDGE_I = 6;
        static readonly float[] COS = new float[SEG], SIN = new float[SEG];
        static Snow()
        {
            for (int k = 0; k < SEG; k++) { COS[k] = Mathf.Cos(k * TAU / SEG); SIN[k] = Mathf.Sin(k * TAU / SEG); }
        }

        struct Flake
        {
            /// <summary>Vị trí theo phần chiều rộng, chiều cao màn (0 tới 1, có lề)</summary>
            public float U, V;
            /// <summary>Độ gần (0 xa, 1 gần): cỡ, tốc độ, độ đậm, mức theo gió đều theo nó</summary>
            public float D;
            /// <summary>Tốc độ rơi (phần chiều cao màn mỗi giây), biên độ lắc (điểm CSS), tốc độ lắc (rad/s), pha lắc</summary>
            public float Vy, Sw, Wf, Ph;
            /// <summary>Đường kính (điểm CSS, trước khi nhân cỡ giao diện), độ đậm ở lõi</summary>
            public float Size, A;
            /// <summary>Bông tuyết sáu cánh: góc xoay, tốc độ xoay (rad/s)</summary>
            public bool Star; public float Rot, Rs;
        }

        readonly Flake[] f = new Flake[MAX];
        static readonly System.Random rng = new System.Random(2912);
        /// <summary>Các lớp tuyết đang gắn vào panel; chỉ lớp Top() chạy</summary>
        static readonly List<Snow> live = new List<Snow>();

        /// <summary>Thứ tự lớp: HUD 0, màn đầu (UIDocument sortingOrder 50) 50</summary>
        public readonly int Layer;
        /// <summary>Cỡ texture khi gốc giao diện vẽ vào texture (DevShot, RenderTo); (0, 0) là màn hình thật</summary>
        public Vector2Int Fake;

        int n; bool drawn, branches;
        /// <summary>Đơn vị panel cho một điểm CSS, cho một điểm ảnh thật; hệ số Cỡ giao diện; cỡ màn tính bằng điểm CSS</summary>
        float unit, pxUnit, uiK = 1, wCss = 1600;
        float lastW, lastH, cfgT, windA, windB;

        public Snow(int layer)
        {
            Layer = layer; name = "snow"; pickingMode = PickingMode.Ignore;
            Ui.Abs(this, 0, 0, 0, 0);
            generateVisualContent += Draw;
            for (int i = 0; i < MAX; i++) Spawn(i, true);
            RegisterCallback<AttachToPanelEvent>(_ => { if (!live.Contains(this)) live.Add(this); });
            RegisterCallback<DetachFromPanelEvent>(_ => live.Remove(this));
            // Mỗi lần panel cập nhật (mỗi khung); bộ hẹn giờ của UI Toolkit tự dừng khi phần tử rời panel
            schedule.Execute(Tick).Every(0);
        }

        /// <summary>Lớp nằm trên cùng trong các lớp đang gắn: Layer lớn nhất, cùng Layer thì lớp gắn sau</summary>
        static Snow Top()
        {
            Snow best = null;
            for (int i = live.Count - 1; i >= 0; i--)
            {
                var s = live[i];
                if (s.panel == null) { live.RemoveAt(i); continue; }
                if (best == null || s.Layer > best.Layer) best = s;
            }
            return best;
        }

        static float R(float a, float b) => a + (float)rng.NextDouble() * (b - a);

        /// <summary>Gieo lại hạt i; any thì rải khắp màn (lúc dựng), không thì đặt ngay trên mép trên</summary>
        void Spawn(int i, bool any)
        {
            ref var p = ref f[i];
            bool star = i % STAR_EVERY == STAR_AT;
            // Hạt xa (nhỏ, chậm, mờ) nhiều hơn hạt gần
            float d = star ? R(0.45f, 0.95f) : Mathf.Pow(R(0, 1), 1.25f);
            p.Star = star; p.D = d;
            p.U = R(-WRAP, 1 + WRAP);
            p.V = any ? R(-WRAP, 1) : R(-2 * WRAP, -WRAP * 0.5f);
            // Hạt gần qua hết chiều cao màn trong khoảng 11 giây, hạt xa khoảng 28 giây
            p.Vy = Mathf.Lerp(1f / 28, 1f / 11, d) * R(0.85f, 1.15f);
            p.Sw = Mathf.Lerp(4, 12, d) * R(0.7f, 1.2f);
            p.Wf = Mathf.Lerp(0.6f, 1.3f, d) * R(0.8f, 1.2f);
            p.Ph = R(0, TAU);
            p.Size = star ? R(6, 9) : Mathf.Lerp(1.5f, 4, d);
            p.A = star ? Mathf.Lerp(0.55f, 0.8f, d) : Mathf.Lerp(0.38f, 0.8f, d) * R(0.92f, 1);
            p.Rot = R(0, ARM); p.Rs = R(0.35f, 0.9f) * (rng.Next(2) == 0 ? -1 : 1);
        }

        /// <summary>Đọc lại cỡ màn, số hạt, cỡ giao diện: khi cỡ phần tử đổi và mỗi nửa giây (đổi mức hiệu ứng, Cỡ giao diện trong Cài đặt)</summary>
        void Config(float W, float H)
        {
            cfgT = 0.5f; lastW = W; lastH = H;
            bool fake = Fake.x > 0; int tw = fake ? Fake.x : Screen.width, th = fake ? Fake.y : Screen.height;
            float dpr = Mathf.Max(0.5f, Quality.Dpr);
            wCss = Mathf.Max(1, tw / dpr); float hCss = Mathf.Max(1, th / dpr);
            unit = H / hCss; pxUnit = H / Mathf.Max(1, th);
            float area = wCss * hCss / (1600f * 900f);
            int k = Mathf.RoundToInt(BASE * Mathf.Clamp(Mathf.Pow(area, AREA_POW), AREA_MIN, AREA_MAX));
            if (FxLevel.Cur == FxLevel.THAP) k = Mathf.RoundToInt(k * 0.5f);
            n = Mathf.Clamp(k, 0, MAX);
            uiK = Mathf.Clamp(Quality.UiScale / 0.8f, 0.8f, 1.5f);
            // Nhánh phụ trên cánh chỉ đọc được khi bông nhỏ nhất có bán kính từ 5 điểm ảnh thật (màn dpr cao); màn thường chỉ vẽ sáu cánh
            branches = 3 * uiK * dpr >= 5;
        }

        void Tick()
        {
            if (!On || panel == null || Top() != this)
            {
                if (drawn) { drawn = false; MarkDirtyRepaint(); }
                return;
            }
            // Tab ẩn mà trình duyệt vẫn chạy khung: đứng yên, không vẽ lại
            if (App.PageHidden()) return;
            var r = contentRect; float W = r.width, H = r.height;
            if (float.IsNaN(W) || float.IsNaN(H) || W < 8 || H < 8) return;
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            cfgT -= dt;
            if (cfgT <= 0 || W != lastW || H != lastH) Config(W, H);
            windA += 0.11f * dt; if (windA > TAU) windA -= TAU;
            windB += 0.37f * dt; if (windB > TAU) windB -= TAU;
            float wu = (WIND + WIND_A * Mathf.Sin(windA) + WIND_B * Mathf.Sin(windB + 1.3f)) * dt / wCss;
            for (int i = 0; i < n; i++)
            {
                ref var p = ref f[i];
                p.V += p.Vy * dt;
                p.U += wu * Mathf.Lerp(0.55f, 1, p.D);
                p.Ph += p.Wf * dt; if (p.Ph > TAU) p.Ph -= TAU;
                if (p.Star) { p.Rot += p.Rs * dt; if (p.Rot > ARM) p.Rot -= ARM; else if (p.Rot < 0) p.Rot += ARM; }
                if (p.V > 1 + WRAP) { Spawn(i, false); continue; }
                if (p.U > 1 + WRAP) p.U -= 1 + 2 * WRAP; else if (p.U < -WRAP) p.U += 1 + 2 * WRAP;
            }
            drawn = true; MarkDirtyRepaint();
        }

        void Draw(MeshGenerationContext m)
        {
            if (!drawn || n <= 0) return;
            var r = contentRect; float W = r.width, H = r.height;
            if (float.IsNaN(W) || float.IsNaN(H) || W < 8 || H < 8) return;
            int stars = n > STAR_AT ? (n - 1 - STAR_AT) / STAR_EVERY + 1 : 0, dots = n - stars;
            int sv = DOT_V + 6 * WEDGE_V + (branches ? 12 * WEDGE_V : 0), si = DOT_I + 6 * WEDGE_I + (branches ? 12 * WEDGE_I : 0);
            var mw = m.Allocate(dots * DOT_V + stars * sv, dots * DOT_I + stars * si);
            int b = 0;
            // Đơn vị panel cho một điểm CSS ở Cỡ giao diện hiện tại; sống cánh rộng ít nhất 0,9 điểm ảnh thật mỗi bên
            float k = unit * uiK, wMin = 0.9f * pxUnit;
            for (int i = 0; i < n; i++)
            {
                ref var p = ref f[i];
                float x = p.U * W + Mathf.Sin(p.Ph) * p.Sw * k, y = p.V * H;
                byte a = (byte)(p.A * 255);
                if (!p.Star)
                {
                    // Bán kính ngoài 0,64 đường kính: độ đậm còn một nửa ở khoảng 0,8 bán kính nên hạt trông đúng cỡ Size
                    Dot(mw, ref b, x, y, p.Size * 0.64f * k, a);
                    continue;
                }
                float R = p.Size * 0.5f * k, w = Mathf.Max(R * 0.18f, wMin);
                Dot(mw, ref b, x, y, R * 0.38f, a);
                var cTip = Col((byte)(a * 0.65f)); var cBase = Col(a);
                float ca = Mathf.Cos(p.Rot), sa = Mathf.Sin(p.Rot);
                for (int j = 0; j < 6; j++)
                {
                    float ax = ca, ay = sa;
                    Wedge(mw, ref b, x, y, ax, ay, R, w, cBase, cTip);
                    // Quay 60 độ sang cánh kế tiếp
                    ca = ax * 0.5f - ay * 0.8660254f; sa = ax * 0.8660254f + ay * 0.5f;
                    if (!branches) continue;
                    // Hai nhánh phụ ở 58% cánh, song song với hai cánh hai bên
                    float bx = x + ax * R * 0.58f, by = y + ay * R * 0.58f;
                    float px = ax * 0.5f + ay * 0.8660254f, py = -ax * 0.8660254f + ay * 0.5f;
                    var cb2 = Col((byte)(a * 0.85f)); var ct2 = Col((byte)(a * 0.4f));
                    Wedge(mw, ref b, bx, by, ca, sa, R * 0.34f, w * 0.75f, cb2, ct2);
                    Wedge(mw, ref b, bx, by, px, py, R * 0.34f, w * 0.75f, cb2, ct2);
                }
            }
        }

        static Color32 Col(byte a) => new Color32(CR, CG, CB, a);

        static void V(MeshWriteData mw, float x, float y, Color32 c) => mw.SetNextVertex(new Vertex { position = new Vector3(x, y, Vertex.nearZ), tint = c });

        static void T(MeshWriteData mw, int a, int b, int c) { mw.SetNextIndex((ushort)a); mw.SetNextIndex((ushort)b); mw.SetNextIndex((ushort)c); }

        /// <summary>Chấm tròn mềm bán kính r: lõi độ đậm a, vòng ở 0,55 bán kính 90%, mép ngoài trong suốt (tam giác theo chiều kim đồng hồ trên màn)</summary>
        static void Dot(MeshWriteData mw, ref int b, float x, float y, float r, byte a)
        {
            var c1 = Col((byte)(a * 0.9f)); var c2 = Col(0);
            V(mw, x, y, Col(a));
            float h = r * 0.55f;
            for (int k = 0; k < SEG; k++) V(mw, x + COS[k] * h, y + SIN[k] * h, c1);
            for (int k = 0; k < SEG; k++) V(mw, x + COS[k] * r, y + SIN[k] * r, c2);
            for (int k = 0; k < SEG; k++)
            {
                int k1 = (k + 1) % SEG, q = b + 1 + k, q1 = b + 1 + k1, o = q + SEG, o1 = q1 + SEG;
                T(mw, b, q, q1);
                T(mw, q, o, o1); T(mw, q, o1, q1);
            }
            b += DOT_V;
        }

        /// <summary>Hình nêm từ (x, y) theo hướng đơn vị (dx, dy), dài len, nửa bề rộng gốc w: sống đặc cBase tới cTip ở mũi, hai mép trong suốt</summary>
        static void Wedge(MeshWriteData mw, ref int b, float x, float y, float dx, float dy, float len, float w, Color32 cBase, Color32 cTip)
        {
            var c0 = Col(0);
            V(mw, x, y, cBase);
            V(mw, x + dx * len, y + dy * len, cTip);
            V(mw, x - dy * w, y + dx * w, c0);
            V(mw, x + dy * w, y - dx * w, c0);
            T(mw, b, b + 1, b + 2); T(mw, b, b + 3, b + 1);
            b += WEDGE_V;
        }
    }
}
