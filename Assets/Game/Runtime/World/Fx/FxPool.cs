using System.Collections.Generic;
using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Một sprite hiệu ứng. Root đặt vị trí (và nén trục dọc 0,5 khi nằm trên đất), Rot quay và co giãn, R vẽ.
    /// Hình có hạn (Spawn) tự chạy theo thời gian: hiện sau Delay, mờ vào In giây, mờ ra Out giây cuối, cỡ đi từ S0 tới S1.
    /// Hình theo khung (FrameGet) chỉ sống một khung: code vẽ từ state đặt thẳng các trường rồi gọi Apply.
    /// </summary>
    public sealed class FxItem
    {
        internal GameObject Go; internal Transform Root, Rot; internal SpriteRenderer R;
        public float T, Life, Delay;
        public Vector3 Pos, Vel; public float Grav;
        /// <summary>Góc quay (độ) và tốc độ quay (độ/giây); nằm trên đất thì là góc trên mặt đất chưa nén</summary>
        public float Ang, Spin;
        /// <summary>Cỡ đầu, cuối (đơn vị thế giới theo chiều rộng sprite); Ax, Ay: hệ số ngang, dọc</summary>
        public float S0 = 1, S1 = 1, Ax = 1, Ay = 1;
        public Color C = Color.white;
        public float In = 0.04f, Out = 0.15f;
        public bool Ground; public int Order;
        internal bool Alive;

        internal void Apply(float k, float alpha)
        {
            Root.position = Pos; Root.localScale = Ground ? new Vector3(1, 0.5f, 1) : Vector3.one;
            Rot.localRotation = Quaternion.Euler(0, 0, Ang);
            float s = S0 + (S1 - S0) * k; Rot.localScale = new Vector3(s * Ax, s * Ay, 1);
            var c = C; c.a *= alpha; R.color = c; R.sortingOrder = Order;
        }
    }

    public sealed class FxPool
    {
        readonly Transform parent;
        readonly List<FxItem> live = new List<FxItem>(), free = new List<FxItem>(), frame = new List<FxItem>();
        int frameN;
        /// <summary>Trần hình có hạn cùng lúc; vượt thì bỏ hình cũ nhất</summary>
        public int Cap = 400;

        public FxPool(Transform parent) { this.parent = parent; }

        FxItem New()
        {
            var go = new GameObject("fx"); go.transform.SetParent(parent, false);
            var rot = new GameObject("r").transform; rot.SetParent(go.transform, false);
            var r = rot.gameObject.AddComponent<SpriteRenderer>();
            return new FxItem { Go = go, Root = go.transform, Rot = rot, R = r };
        }
        FxItem Take(Sprite s, Material m)
        {
            FxItem it;
            if (free.Count > 0) { it = free[free.Count - 1]; free.RemoveAt(free.Count - 1); } else it = New();
            it.R.sprite = s; it.R.sharedMaterial = m; it.Go.SetActive(true);
            it.T = 0; it.Delay = 0; it.Vel = Vector3.zero; it.Grav = 0; it.Ang = 0; it.Spin = 0; it.S0 = it.S1 = 1; it.Ax = it.Ay = 1;
            it.C = Color.white; it.In = 0.04f; it.Out = 0.15f; it.Ground = false; it.Order = 0; it.Alive = true;
            return it;
        }

        /// <summary>Hình có hạn: sống life giây kể từ lúc gọi (gồm cả Delay)</summary>
        public FxItem Spawn(Sprite s, Material m, Vector3 pos, float life)
        {
            if (live.Count >= Cap) { Kill(live[0]); live.RemoveAt(0); }
            var it = Take(s, m); it.Pos = pos; it.Life = life; live.Add(it);
            it.R.enabled = false; return it;
        }
        void Kill(FxItem it) { it.Alive = false; it.Go.SetActive(false); free.Add(it); }
        /// <summary>Cho hình có hạn tắt ngay ở khung sau (mờ ra Out giây nếu còn)</summary>
        public static void End(FxItem it, float fade = 0.08f) { if (it == null || !it.Alive) return; it.Life = Mathf.Min(it.Life, it.T + fade); it.Out = fade; }

        public void Update(float dt)
        {
            for (int i = live.Count - 1; i >= 0; i--)
            {
                var it = live[i]; it.T += dt;
                if (it.T >= it.Life) { Kill(it); live.RemoveAt(i); continue; }
                if (it.T < it.Delay) { it.R.enabled = false; continue; }
                float t = it.T - it.Delay, d = Mathf.Max(1e-3f, it.Life - it.Delay);
                it.Vel.y -= it.Grav * dt; it.Pos += it.Vel * dt; it.Ang += it.Spin * dt;
                float a = Mathf.Min(1, it.In > 0 ? t / it.In : 1) * Mathf.Min(1, it.Out > 0 ? (it.Life - it.T) / it.Out : 1);
                float k = 1 - (1 - t / d) * (1 - t / d); // chậm dần
                it.R.enabled = true; it.Apply(k, a);
            }
        }

        /* ---------- Hình theo khung: vẽ từ state mỗi khung ---------- */
        public void FrameBegin() { frameN = 0; }
        public FxItem FrameGet(Sprite s, Material m)
        {
            FxItem it;
            if (frameN < frame.Count) it = frame[frameN];
            else { it = New(); frame.Add(it); }
            frameN++;
            it.R.sprite = s; it.R.sharedMaterial = m; if (!it.Go.activeSelf) it.Go.SetActive(true); it.R.enabled = true;
            it.Ang = 0; it.S0 = it.S1 = 1; it.Ax = it.Ay = 1; it.C = Color.white; it.Ground = false; it.Order = 0;
            return it;
        }
        public static void Show(FxItem it) => it.Apply(0, 1);
        public void FrameEnd() { for (int i = frameN; i < frame.Count; i++) if (frame[i].Go.activeSelf) frame[i].Go.SetActive(false); }

        /// <summary>Đổi map: bỏ hết hình có hạn</summary>
        public void Clear() { foreach (var it in live) Kill(it); live.Clear(); }
    }

    /// <summary>
    /// Hạt dùng chung: mỗi loại (ô hạt, cộng sáng, nhóm trọng lực) một Particle System luôn chạy, không tự phát; hiệu ứng gọi Emit
    /// với vị trí, vận tốc, cỡ, màu, tuổi thọ riêng. Không tạo, hủy GameObject theo đòn. Hạt vẽ trên nhân vật (thứ tự vẽ cao).
    /// </summary>
    public sealed class FxParticles
    {
        readonly Transform parent;
        readonly Dictionary<string, ParticleSystem> sys = new Dictionary<string, ParticleSystem>();
        public const int ORDER = 29000;

        public FxParticles(Transform parent) { this.parent = parent; }

        ParticleSystem Get(string tex, int cols, int tile, bool add, float grav, bool stretch)
        {
            int g = grav < -0.05f ? 0 : grav > 0.05f ? (grav > 0.7f ? 3 : 2) : 1;
            string key = tex + "#" + tile + (add ? "+" : "") + g + (stretch ? "s" : "");
            if (sys.TryGetValue(key, out var ps) && ps) return ps;
            var go = new GameObject("fx-hat " + key); go.transform.SetParent(parent, false);
            ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.loop = true; main.playOnAwake = false; main.simulationSpace = ParticleSystemSimulationSpace.World; main.maxParticles = 2000;
            main.startSpeed = 0; main.startLifetime = 1; main.gravityModifier = g == 0 ? -0.15f : g == 1 ? 0 : g == 2 ? 0.25f : 0.9f;
            main.scalingMode = ParticleSystemScalingMode.Shape;
            var em = ps.emission; em.enabled = false;
            var sh = ps.shape; sh.enabled = false;
            var col = ps.colorOverLifetime; col.enabled = true;
            var gr = new Gradient(); gr.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) }, new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(1, 0.55f), new GradientAlphaKey(0, 1) });
            col.color = gr;
            var sz = ps.sizeOverLifetime; sz.enabled = true; sz.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, 1, 1, 0.35f));
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.renderMode = stretch ? ParticleSystemRenderMode.Stretch : ParticleSystemRenderMode.Billboard;
            if (stretch) { r.velocityScale = 0.06f; r.lengthScale = 1.5f; }
            r.sharedMaterial = FxKit.Particle(tex, cols, tile, add); r.sortingOrder = ORDER + (add ? 1 : 0);
            ps.Play();
            return sys[key] = ps;
        }

        /// <summary>Phát n hạt (n đã nhân theo mức hiệu ứng ở chỗ gọi). size theo đơn vị thế giới; vel đơn vị thế giới mỗi giây</summary>
        public void Emit(int tile, bool add, float grav, Vector3 pos, Vector3 vel, float size, Color c, float life, float rot = 0, bool stretch = false)
            => Emit("hat", 4, tile, add, grav, pos, vel, size, c, life, rot, stretch);
        /// <summary>Phát một hạt bằng texture bất kỳ (tên của FxKit.Tex, ô tile trong lưới cols × cols)</summary>
        public void Emit(string tex, int cols, int tile, bool add, float grav, Vector3 pos, Vector3 vel, float size, Color c, float life, float rot = 0, bool stretch = false)
        {
            var ps = Get(tex, cols, tile, add, grav, stretch);
            var p = new ParticleSystem.EmitParams { position = pos, velocity = vel, startSize = size, startColor = c, startLifetime = life, rotation = rot, applyShapeToPosition = false };
            ps.Emit(p, 1);
        }

        public void Clear() { foreach (var ps in sys.Values) if (ps) ps.Clear(); }
    }
}
