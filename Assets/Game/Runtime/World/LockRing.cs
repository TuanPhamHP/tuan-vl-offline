using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Vòng dưới chân mục tiêu đang khóa (nút Khóa, phím Tab; Core/Sim/Game.Lock.cs, docs/thiet-ke/giao-dien/hud.md mục nút Khóa, chủ dự án chốt
    /// 29/12/2026): bốn cung lam ngọc viền tối cùng bốn mũi nhọn chỉ vào tâm xoay chậm trên mặt đất, dưới là quầng mềm nhịp nhẹ. Viền tối giữ
    /// vòng nổi trên cỏ sáng, lõi sáng giữ vòng nổi trên nền tối. Hình sinh bằng code, vẽ ở lớp mặt đất dưới chân quái (ngay dưới vòng mục
    /// tiêu đang đánh), nên không đè hiệu ứng chiêu. Chỉ đọc state, WorldView gọi mỗi khung
    /// </summary>
    public sealed class LockRing
    {
        readonly GameObject root; readonly Transform spin; readonly SpriteRenderer arcs, halo;
        static Sprite _arcs, _halo;
        /// <summary>Màu lam ngọc của vòng và quầng (khác vòng đỏ cam của mục tiêu đang đánh, vòng vàng nhạt của con dưới con trỏ)</summary>
        static readonly Color32 CORE = new Color32(70, 230, 255, 255), HOT = new Color32(225, 255, 255, 255), EDGE = new Color32(6, 18, 28, 255);
        /// <summary>Bán kính lõi cung (theo bán kính hình), nửa bề dày lõi, bề dày viền tối</summary>
        const float RC = 0.84f, HW = 0.06f, OW = 0.04f;
        /// <summary>Độ xoay (độ mỗi giây), nhịp quầng (rad mỗi giây)</summary>
        const float SPIN = 40f, BEAT = 4f;

        public LockRing(Transform parent)
        {
            root = new GameObject("lock-ring"); root.transform.SetParent(parent, false);
            halo = Shapes.NewSprite(root.transform, "halo", Halo, new Color(0.27f, 0.9f, 1f, 0.5f));
            spin = new GameObject("spin").transform; spin.SetParent(root.transform, false);
            arcs = Shapes.NewSprite(spin, "arcs", Arcs, Color.white);
            root.SetActive(false);
        }

        /// <summary>Đặt vòng ở chỗ (tọa độ sim) dưới chân mục tiêu cỡ size (WorldView.SizeOf), now là đồng hồ khung của renderer</summary>
        public void Draw(Vector2 pos, float size, float now)
        {
            if (!root.activeSelf) root.SetActive(true);
            var t = root.transform; t.position = Iso.W(pos.x, pos.y);
            // Hình 1 đơn vị đường kính, mặt đất chiếu 2:1 nên trục đứng màn hình ép một nửa; con xoay nằm trong khung đã ép nên xoay trên mặt đất.
            // Rộng hơn vòng đỏ cam của mục tiêu đang đánh để thò ra ngoài chân quái, quái đứng chen nhau vẫn thấy
            float k = 1.25f * size; t.localScale = new Vector3(k, k * 0.5f, 1);
            spin.localRotation = Quaternion.Euler(0, 0, -now * SPIN);
            float pu = 0.5f + 0.5f * Mathf.Sin(now * BEAT);
            halo.transform.localScale = Vector3.one * (1.02f + 0.08f * pu);
            halo.color = new Color(0.27f, 0.9f, 1f, 0.4f + 0.3f * pu);
            int o = Iso.Order(pos.x, pos.y, -2); halo.sortingOrder = o - 1; arcs.sortingOrder = o;
        }

        public void Hide() { if (root.activeSelf) root.SetActive(false); }

        /// <summary>Bốn cung cách nhau khe 20°, giữa mỗi khe một mũi nhọn chỉ vào tâm; lõi lam ngọc, đường giữa trắng, viền tối</summary>
        static Sprite Arcs => _arcs ? _arcs : _arcs = Make(256, (d, a) =>
        {
            // Cung: khoảng cách tới đường tròn lõi, khe ở góc bội 90°
            float seg = Mathf.Repeat(a, Mathf.PI / 2) / (Mathf.PI / 2), gap = Mathf.Abs(seg - 0.5f) * 2; // 1 ở giữa khe, 0 ở giữa cung
            float cut = Mathf.Clamp01((0.78f - gap) * d * 40), dr = Mathf.Abs(d - RC);
            float core = Mathf.Clamp01((HW - dr) * 256) * cut, line = Mathf.Clamp01((HW * 0.35f - dr) * 256) * cut;
            float edge = Mathf.Clamp01((HW + OW - dr) * 256) * Mathf.Clamp01((0.86f - gap) * d * 40);
            // Mũi nhọn ở giữa khe: đỉnh ở bán kính 0,62, đáy ở 0,76; tọa độ ngang tính theo cung tới giữa khe
            float ga = Mathf.Round(a / (Mathf.PI / 2)) * (Mathf.PI / 2), tw = Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, ga * Mathf.Rad2Deg)) * Mathf.Deg2Rad * d;
            float wide = (d - 0.62f) * 0.6f, tri = Mathf.Clamp01((wide - tw) * 256) * Mathf.Clamp01((0.76f - d) * 256) * (d > 0.62f ? 1 : 0);
            float triE = Mathf.Clamp01((wide + OW * 0.8f - tw) * 256) * Mathf.Clamp01((0.76f + OW * 0.8f - d) * 256) * Mathf.Clamp01((d - 0.6f) * 256);
            core = Mathf.Max(core, tri); edge = Mathf.Max(edge, triE);
            return (core, line, edge);
        });

        /// <summary>Quầng mềm quanh đường tròn lõi (màu do SpriteRenderer.color)</summary>
        static Sprite Halo => _halo ? _halo : _halo = Make(128, (d, a) => { float g = Mathf.Exp(-Mathf.Pow((d - RC) / 0.1f, 2)); return (0, 0, g * 0.8f); }, true);

        /// <summary>Sinh hình vuông n × n: hàm trả (độ phủ lõi, độ phủ đường giữa, độ phủ viền) theo bán kính chuẩn hóa d và góc a</summary>
        static Sprite Make(int n, System.Func<float, float, (float core, float line, float edge)> f, bool plain = false)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, name = "lk-lock-ring" };
            var px = new Color32[n * n];
            for (int j = 0; j < n; j++)
                for (int i = 0; i < n; i++)
                {
                    float x = (i + 0.5f) / n * 2 - 1, y = (j + 0.5f) / n * 2 - 1, d = Mathf.Sqrt(x * x + y * y), a = Mathf.Atan2(y, x);
                    if (a < 0) a += Mathf.PI * 2;
                    var (core, line, edge) = f(d, a);
                    if (plain) { px[j * n + i] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(edge) * 255)); continue; }
                    var c = Color32.Lerp(Color32.Lerp(EDGE, CORE, core), HOT, line);
                    c.a = (byte)(Mathf.Clamp01(Mathf.Max(core, edge * 0.8f)) * 255); px[j * n + i] = c;
                }
            t.SetPixels32(px); t.Apply(false, true);
            return Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n, 0, SpriteMeshType.FullRect);
        }
    }
}
