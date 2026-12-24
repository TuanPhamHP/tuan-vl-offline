using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using UnityEngine.Rendering;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Một NPC hay quái dựng từ model gốc JX2 (<see cref="Jx2ActorData"/> trên prefab của Jx2NpcImport), dùng cho <see cref="Crowd3D"/>.
    /// Khung xương generic (Biped người, Bone01… của thú), clip generic phát bằng PlayableGraph theo vai của HeroMotion (đứng, đi, chạy,
    /// đánh, trúng đòn, chết). Vật liệu LacKiemToon dựng lúc chạy với texture gốc của từng submesh. Cỡ theo tỉ lệ % của bảng hiển thị JX2
    /// so với nhân vật chính (60%): nhân vật chính JX2 cao <see cref="HERO_H"/> mét được vẽ cao Hero3D.HEIGHT_UP đơn vị đứng, nên model
    /// khác cùng đơn vị nhân cùng hệ số rồi nhân tỉ lệ % / 60. Không đọc state của Game: bên gọi chọn động tác, hướng, màu.
    /// Gốc xoay <see cref="Iso.Tilt"/>, z theo <see cref="Iso.Depth"/>, xếp bằng SortingGroup (như Beast3D).
    /// </summary>
    public sealed class Jx2Actor : MonoBehaviour
    {
        /// <summary>Tiền tố Look.Model của model JX2 (Data.Jx2Npcs.MODEL): "jx2:&lt;khóa&gt;:&lt;tỉ lệ %&gt;"</summary>
        public const string PREFIX = "jx2:";
        /// <summary>Chiều cao thân nam tiêu chuẩn của nhân vật chính JX2 (m2_hd_mod001 cao 184,6 cm gốc) và tỉ lệ % của nó trong bảng hiển thị</summary>
        public const float HERO_H = 1.846f, HERO_PCT = 60f;
        const float FADE = 0.15f;

        static readonly Dictionary<string, (string Key, float Pct)> parsed = new Dictionary<string, (string, float)>();

        /// <summary>Look.Model là model JX2 thì tách khóa và tỉ lệ %; kết quả nhớ theo chuỗi nên không cấp phát mỗi khung</summary>
        public static bool Parse(string model, out string key, out float pct)
        {
            key = null; pct = HERO_PCT;
            if (model == null || !model.StartsWith(PREFIX, StringComparison.Ordinal)) return false;
            if (!parsed.TryGetValue(model, out var r))
            {
                var p = model.Split(':');
                r = (p.Length > 1 ? p[1] : null, p.Length > 2 && float.TryParse(p[2], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var f) && f > 0 ? f : HERO_PCT);
                parsed[model] = r;
            }
            key = r.Key; pct = r.Pct;
            return !string.IsNullOrEmpty(key);
        }

        Transform pivot, model;
        Animator animator;
        SortingGroup sorting;
        PlayableGraph graph;
        AnimationMixerPlayable mixer;
        readonly List<AnimationClipPlayable> inputs = new List<AnimationClipPlayable>();
        readonly Dictionary<string, int> roleIndex = new Dictionary<string, int>();
        readonly Dictionary<string, float> roleLen = new Dictionary<string, float>();
        float[] weights = new float[0];
        int cur = -1;
        readonly List<Material> mats = new List<Material>();
        float flashShown = -1, shimmerShown = -1, baseScale = 1, sizeNow = -1, h = 1.8f, len = 0.5f, pctNow = -1;

        /// <summary>Khóa pool (khóa model)</summary>
        public string Key { get; set; }
        /// <summary>Chiều cao, chiều dài thân 3D ở cỡ 1 (đơn vị Unity, trước khi nghiêng)</summary>
        public float Height3 { get; private set; }
        public float Len3 { get; private set; }
        public bool HasDeath => roleIndex.ContainsKey("chet");
        public float RoleLen(string r) => roleLen.TryGetValue(r, out var l) ? l : 0;
        /// <summary>Độ cao đặt nhãn tên (đơn vị Unity trên mặt đất)</summary>
        public float HeadZ(float size) => (Height3 * Iso.UPRIGHT + 0.2f * Len3) * size + 0.1f;

        /// <summary>Dựng model lên go với tỉ lệ % của bảng hiển thị; lỗi thì trả null (bên gọi hủy go)</summary>
        public static Jx2Actor Build(GameObject go, Jx2ActorData data, float pct, string who)
        {
            if (data == null) return null;
            var a = go.AddComponent<Jx2Actor>();
            if (a.Init(data, pct, who)) return a;
            Destroy(a);
            return null;
        }

        bool Init(Jx2ActorData data, float pct, string who)
        {
            var shader = Resources.Load<Shader>("LacKiemToon") ?? Shader.Find("LacKiem/Toon");
            if (shader == null) { Debug.LogWarning($"[LacKiem] Thiếu shader LacKiemToon, {who} giữ chấm tròn."); return false; }
            pivot = new GameObject("pivot").transform; pivot.SetParent(transform, false);
            model = Instantiate(data.gameObject, pivot, false).transform;
            model.name = "body";
            model.localPosition = Vector3.zero; model.localRotation = Quaternion.identity; model.localScale = Vector3.one;
            var copy = model.GetComponent<Jx2ActorData>(); if (copy != null) copy.enabled = false;

            foreach (var r in model.GetComponentsInChildren<Renderer>(true))
            {
                int n = r is SkinnedMeshRenderer s && s.sharedMesh != null ? s.sharedMesh.subMeshCount : Mathf.Max(1, r.sharedMaterials.Length);
                var dst = new Material[n];
                for (int k = 0; k < n; k++)
                {
                    var m = new Material(shader) { name = "toon jx2 " + data.name + " " + k }; Quality.Toon(m);
                    var tex = k < data.Tex.Length ? data.Tex[k] : data.Tex.Length > 0 ? data.Tex[0] : null;
                    if (tex != null) m.SetTexture("_BaseMap", tex);
                    m.SetColor("_BaseColor", Color.white);
                    mats.Add(m); dst[k] = m;
                }
                r.sharedMaterials = dst;
                r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false;
                r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off;
                // Hộp bao của lưới nằm theo không gian lưới nhưng Unity hiểu theo xương gốc (Bip01 xoay, lệch chỗ): hộp sai thì model bị cắt
                // khỏi khung hình khi vẫn đang ở trong; tính lại hộp theo xương mỗi khung (Crowd3D chỉ giữ model trong vùng máy quay)
                if (r is SkinnedMeshRenderer smr) smr.updateWhenOffscreen = true;
            }
            h = Mathf.Max(0.05f, data.Height); len = Mathf.Max(0.05f, data.Length);
            SetPct(pct);
            sorting = gameObject.AddComponent<SortingGroup>();
            animator = model.GetComponent<Animator>();
            if (animator == null) animator = model.gameObject.AddComponent<Animator>();
            BuildGraph(data);
            return true;
        }

        /// <summary>Đổi tỉ lệ % của bảng hiển thị (model lấy lại từ pool cho kiểu hiển thị khác cùng lưới)</summary>
        public void SetPct(float pct)
        {
            if (Mathf.Abs(pct - pctNow) < 1e-3f) return;
            pctNow = pct;
            float heroK = Hero3D.HEIGHT_UP * Iso.UP / Iso.UPRIGHT / HERO_H;
            baseScale = heroK * pct / HERO_PCT;
            Height3 = h * baseScale; Len3 = len * baseScale;
            sizeNow = -1; SetSize(1);
        }

        void BuildGraph(Jx2ActorData data)
        {
            int n = Mathf.Min(data.Roles.Length, data.Clips.Length);
            if (n == 0) return;
            animator.runtimeAnimatorController = null;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            graph = PlayableGraph.Create("jx2 " + data.name);
            graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
            var output = AnimationPlayableOutput.Create(graph, "jx2", animator);
            mixer = AnimationMixerPlayable.Create(graph, n);
            for (int i = 0; i < n; i++)
            {
                var c = data.Clips[i];
                var p = AnimationClipPlayable.Create(graph, c);
                graph.Connect(p, 0, mixer, i);
                mixer.SetInputWeight(i, 0);
                inputs.Add(p);
                if (!roleIndex.ContainsKey(data.Roles[i])) { roleIndex[data.Roles[i]] = i; roleLen[data.Roles[i]] = c != null ? c.length : 0; }
            }
            weights = new float[n];
            output.SetSourcePlayable(mixer);
            graph.Play();
        }

        /// <summary>Đưa clip của vai lên, hòa trộn FADE giây; vai không có clip thì về đứng</summary>
        public void Animate(float dt, string role, float rate, bool restart)
        {
            if (!graph.IsValid() || inputs.Count == 0) return;
            if (role == null || !roleIndex.TryGetValue(role, out int k)) k = roleIndex.TryGetValue("dung", out int d) ? d : 0;
            if (restart || (k != cur && weights[k] < 0.01f)) { inputs[k].SetTime(0); inputs[k].SetDone(false); }
            cur = k;
            inputs[k].SetSpeed(rate);
            float step = dt / FADE, sum = 0;
            for (int i = 0; i < weights.Length; i++) { weights[i] = Mathf.MoveTowards(weights[i], i == k ? 1 : 0, step); sum += weights[i]; }
            if (sum < 1e-4f) { weights[k] = 1; sum = 1; }
            for (int i = 0; i < weights.Length; i++) mixer.SetInputWeight(i, weights[i] / sum);
            graph.Evaluate(dt);
        }

        /// <summary>Có clip của vai này chưa (kể cả clip mượn)</summary>
        public bool HasRole(string role) => role != null && roleIndex.ContainsKey(role);

        /// <summary>
        /// Thêm vai còn thiếu bằng clip mượn của model khác cùng bộ xương Biped ("Bip01 …"): dân đảo Tiểu Thế Giới dùng model NPC chỉ có clip
        /// đứng và nói nên mượn clip đi. Vai đã có, clip null hay đồ thị chưa dựng thì thôi
        /// </summary>
        public void AddRole(string role, AnimationClip clip)
        {
            if (clip == null || role == null || !graph.IsValid() || roleIndex.ContainsKey(role)) return;
            int i = mixer.GetInputCount(); mixer.SetInputCount(i + 1);
            var p = AnimationClipPlayable.Create(graph, clip);
            graph.Connect(p, 0, mixer, i); mixer.SetInputWeight(i, 0);
            inputs.Add(p); roleIndex[role] = i; roleLen[role] = clip.length;
            System.Array.Resize(ref weights, i + 1);
        }

        public void ResetMotion()
        {
            Fall(0);
            if (!graph.IsValid()) return;
            for (int i = 0; i < weights.Length; i++) { weights[i] = 0; mixer.SetInputWeight(i, 0); }
            cur = -1;
        }

        /// <summary>Ngã nghiêng sang bên (0 đến 1) cho model thiếu clip chết</summary>
        public void Fall(float f)
        {
            float roll = f * 90;
            pivot.localPosition = new Vector3(0, 0.3f * len * Mathf.Sin(roll * Mathf.Deg2Rad), 0);
            pivot.localRotation = Quaternion.AngleAxis(roll, Vector3.forward);
        }

        public void Place(Vector2 pos, float yaw)
        {
            var w = Iso.W(pos.x, pos.y); w.z = Iso.Depth(pos.x, pos.y);
            transform.position = w;
            transform.rotation = Iso.Tilt * Quaternion.AngleAxis(yaw, Vector3.up);
            sorting.sortingOrder = Iso.Order(pos.x, pos.y, 1);
        }

        public void SetSize(float k)
        {
            if (Mathf.Abs(k - sizeNow) < 1e-4f) return;
            sizeNow = k; transform.localScale = Vector3.one * (baseScale * k);
        }

        public void SetRim(Color c, float k)
        {
            foreach (var m in mats) { m.SetColor("_RimColor", c); m.SetFloat("_RimStrength", k); }
        }

        public void SetFlash(float v)
        {
            if (v == flashShown) return;
            flashShown = v; foreach (var m in mats) m.SetFloat("_Flash", v);
        }

        /// <summary>Lấp lánh của boss, tinh anh (LacKiemToon _Shimmer; 0 tắt)</summary>
        public void SetShimmer(float v)
        {
            if (v == shimmerShown) return;
            shimmerShown = v; foreach (var m in mats) m.SetFloat("_Shimmer", v);
        }

        void OnDestroy()
        {
            if (graph.IsValid()) graph.Destroy();
            foreach (var m in mats) if (m != null) Destroy(m);
        }
    }
}
