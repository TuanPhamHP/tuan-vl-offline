using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using UnityEngine.Rendering;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Con ngựa JX2 dưới người cưỡi (thú cưỡi, Core/Sim/Game.Mount.cs). Dựng từ một prefab của <see cref="Jx2HorseSet"/> làm con của
    /// gốc <see cref="Humanoid3D"/>, đặt đúng chỗ và cỡ của lưới người (cùng gốc tọa độ JX2: động tác người cưỡi của JX2 đã tính sẵn độ
    /// cao yên, nên không cần xương gắn yên). Clip generic phát bằng PlayableGraph như Humanoid3D, cùng thời gian hòa trộn và cùng luật
    /// phát lại từ đầu, nên khi Hero3D gọi Animate cùng tham số với người cưỡi thì hai bên giữ đúng nhịp. Vật liệu toon nhận màu viền,
    /// lóe trắng qua Humanoid3D.AddMat (giữ suốt đời người cưỡi, không hủy khi đổi ngựa: Hero3D giữ mỗi kiểu ngựa một con).
    /// </summary>
    public sealed class HorseRig
    {
        const float FADE = 0.15f;

        public GameObject Go { get; private set; }
        PlayableGraph graph;
        AnimationMixerPlayable mixer;
        readonly List<AnimationClipPlayable> inputs = new List<AnimationClipPlayable>();
        readonly Dictionary<string, int> index = new Dictionary<string, int>();
        float[] weights = new float[0];
        int cur = -1;
        float hold, owed;

        /// <summary>Tên động tác ngựa đang phát (soi lỗi)</summary>
        public string CurName;
        string[] names;
        /// <summary>Có động tác ngựa tên này không (tên gốc JX2, không tiền tố; thú cưỡi đặc biệt nhóm mới nhận cả bản tay không cùng hành động)</summary>
        public bool Has(string name) => name != null && (index.ContainsKey(name) || (Bare(name) is string b && index.ContainsKey(b)));
        public float Len(string name) => name != null && index.TryGetValue(name, out var i) ? (float)inputs[i].GetAnimationClip().length : 0;

        /// <summary>Dựng con ngựa kiểu hiển thị model dưới body; thiếu bộ ngựa, kiểu, shader thì trả null (người vẫn cưỡi ngựa vô hình)</summary>
        public static HorseRig Create(Humanoid3D body, Jx2HorseSet set, string model)
        {
            if (body == null || set == null || body.Model == null) return null;
            int k = System.Array.IndexOf(set.Models, model);
            // Kiểu chưa nhập (lưới khác khung, thiếu texture) thì lấy kiểu đầu có prefab
            if (k < 0 || k >= set.Prefabs.Length || set.Prefabs[k] == null) { k = -1; for (int i = 0; i < set.Prefabs.Length; i++) if (set.Prefabs[i] != null) { k = i; break; } }
            if (k < 0) return null;
            var tex = k < set.Tex.Length ? set.Tex[k] : null;
            // Kiểu chưa đọc được texture (mtl khác định dạng): mượn texture của kiểu khác cùng lưới
            if (tex == null) for (int i = 0; i < set.Prefabs.Length && i < set.Tex.Length; i++) if (set.Prefabs[i] == set.Prefabs[k] && set.Tex[i] != null) { tex = set.Tex[i]; break; }
            return Make(body, set.Prefabs[k], new[] { tex }, set.Names, set.Clips, "ngua " + model);
        }

        /// <summary>
        /// Dựng thú cưỡi đặc biệt (Jx2MountSet, docs/thiet-ke/thu-cuoi.md mục 12) dưới body: khung xương riêng của lưới, texture theo
        /// submesh, clip con thú của kiểu. Cùng gốc tọa độ JX2 với người cưỡi như ngựa chuẩn
        /// </summary>
        public static HorseRig Create(Humanoid3D body, Jx2MountSet.Model m)
        {
            if (body == null || m == null || m.Prefab == null || body.Model == null) return null;
            return Make(body, m.Prefab, m.Tex, m.Names, m.Clips, "thu cuoi " + m.Name);
        }

        /// <summary>Dựng con thú từ prefab: vật liệu toon theo submesh (texture thứ i, thiếu thì texture đầu), đồ thị động tác từ names, clips</summary>
        static HorseRig Make(Humanoid3D body, GameObject prefab, Texture2D[] texs, string[] names, AnimationClip[] clips, string label)
        {
            var shader = Resources.Load<Shader>("LacKiemToon") ?? Shader.Find("LacKiem/Toon");
            if (shader == null) return null;
            var r = new HorseRig();
            var go = Object.Instantiate(prefab, body.transform, false);
            go.name = label;
            // Cùng chỗ, cùng hướng, cùng cỡ với lưới người (Humanoid3D đặt lưới người lùi xuống cho chân chạm đất)
            go.transform.localPosition = body.Model.localPosition; go.transform.localRotation = body.Model.localRotation; go.transform.localScale = body.Model.localScale;
            r.Go = go;
            Texture2D first = null;
            if (texs != null) foreach (var t in texs) if (t != null) { first = t; break; }
            foreach (var smr in go.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                var mats = new Material[Mathf.Max(1, smr.sharedMesh != null ? smr.sharedMesh.subMeshCount : 1)];
                for (int i = 0; i < mats.Length; i++)
                {
                    var m = new Material(shader) { name = "toon ngựa" }; Quality.Toon(m);
                    var tex = texs != null && i < texs.Length && texs[i] != null ? texs[i] : first;
                    if (tex != null) m.SetTexture("_BaseMap", tex);
                    m.SetColor("_BaseColor", Color.white);
                    // Bờm, đuôi là dải lưới mỏng vẽ sợi bằng alpha của texture: cắt theo alpha, vẽ cả hai mặt
                    m.EnableKeyword("_ALPHATEST_ON"); m.SetFloat("_Cutoff", 0.5f); m.SetFloat("_Cull", 0);
                    mats[i] = m; body.AddMat(m);
                }
                smr.sharedMaterials = mats;
                smr.shadowCastingMode = ShadowCastingMode.Off; smr.receiveShadows = false;
                smr.lightProbeUsage = LightProbeUsage.Off; smr.reflectionProbeUsage = ReflectionProbeUsage.Off;
                smr.updateWhenOffscreen = true;
            }
            var an = go.GetComponentInChildren<Animator>();
            if (an != null && names != null && clips != null && clips.Length > 0) r.BuildGraph(an, names, clips);
            return r;
        }

        void BuildGraph(Animator an, string[] names, AnimationClip[] clips)
        {
            an.runtimeAnimatorController = null; an.applyRootMotion = false; an.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            graph = PlayableGraph.Create("ngua");
            graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
            var output = AnimationPlayableOutput.Create(graph, "ngua", an);
            int n = Mathf.Min(names.Length, clips.Length); this.names = names;
            mixer = AnimationMixerPlayable.Create(graph, n);
            for (int i = 0; i < n; i++)
            {
                if (clips[i] == null || index.ContainsKey(names[i])) { inputs.Add(AnimationClipPlayable.Create(graph, new AnimationClip())); continue; }
                var p = AnimationClipPlayable.Create(graph, clips[i]);
                graph.Connect(p, 0, mixer, i); mixer.SetInputWeight(i, 0);
                inputs.Add(p); index[names[i]] = i;
            }
            weights = new float[n];
            output.SetSourcePlayable(mixer);
            graph.Play();
        }

        /// <summary>Bật, tắt hình con ngựa (xuống ngựa thì ẩn, giữ đồ thị để lên lại không dựng lại)</summary>
        public void Show(bool on) { if (Go != null && Go.activeSelf != on) { Go.SetActive(on); if (on) Reset(); } }

        /// <summary>Giữ yên tư thế s giây (hit-stop cùng người cưỡi)</summary>
        public void Hold(float s) => hold = Mathf.Max(hold, s);

        void Reset()
        {
            hold = owed = 0; cur = -1;
            if (!graph.IsValid()) return;
            for (int i = 0; i < weights.Length; i++) { weights[i] = 0; mixer.SetInputWeight(i, 0); }
        }

        /// <summary>Phát động tác ngựa tên name (thiếu thì fallback), cùng tốc độ và cùng luật phát lại với Humanoid3D.Animate của người cưỡi</summary>
        public void Animate(float dt, string name, string fallback, float rate, bool restart)
        {
            if (!graph.IsValid() || Go == null || !Go.activeSelf) return;
            if (!index.TryGetValue(name ?? "", out int k) && !index.TryGetValue(Bare(name) ?? "", out k) && !index.TryGetValue(fallback ?? "", out k)) { if (index.Count == 0) return; k = cur >= 0 ? cur : 0; }
            if (restart || (k != cur && weights[k] < 0.01f)) { inputs[k].SetTime(0); inputs[k].SetDone(false); }
            cur = k; CurName = names != null && k < names.Length ? names[k] : null;
            inputs[k].SetSpeed(rate);
            float step = dt / FADE, sum = 0;
            for (int i = 0; i < weights.Length; i++) { weights[i] = Mathf.MoveTowards(weights[i], i == k ? 1 : 0, step); sum += weights[i]; }
            if (sum < 1e-4f) { weights[k] = 1; sum = 1; }
            for (int i = 0; i < weights.Length; i++) mixer.SetInputWeight(i, weights[i] / sum);
            if (hold > 0) { hold -= dt; owed += dt; graph.Evaluate(0); }
            else { graph.Evaluate(dt + owed); owed = 0; }
        }

        /// <summary>Loại vũ khí trong tên động tác cưỡi (骑马枪奔跑, 双持匕首骑马站立): thú cưỡi đặc biệt nhóm mới chỉ có bản tay không</summary>
        static readonly string[] ARMS = { "双手类法师", "单手类", "双手类", "双刀", "枪", "弓", "琴" };
        /// <summary>Tên động tác tay không cùng hành động (骑马枪奔跑 → 骑马空手奔跑, 骑马被击 → 骑马空手被击); không đổi được thì null</summary>
        public static string Bare(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            const string R = "骑马", D = "双持匕首骑马";
            if (name.StartsWith(D, System.StringComparison.Ordinal)) return R + "空手" + name.Substring(D.Length);
            if (!name.StartsWith(R, System.StringComparison.Ordinal)) return null;
            string rest = name.Substring(R.Length);
            foreach (var a in ARMS) if (rest.StartsWith(a, System.StringComparison.Ordinal)) return R + "空手" + rest.Substring(a.Length);
            return rest == "被击" ? R + "空手被击" : rest == "死亡" ? R + "空手死亡" : null;
        }

        public void Destroy()
        {
            if (graph.IsValid()) graph.Destroy();
            if (Go != null) Object.Destroy(Go);
            Go = null;
        }
    }
}
