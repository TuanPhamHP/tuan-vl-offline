using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using UnityEngine.Rendering;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Nhân vật chính dựng 3D thật (docs/thiet-ke/giao-dien/nhan-vat-3d.md, mốc M1), đặt trong cảnh isometric 2:1 của Renderer 2D.
    /// Nạp bộ tài nguyên <see cref="HeroKit"/> từ Resources; thiếu thì <see cref="Create"/> trả null và WorldView giữ chấm tròn.
    /// Gốc model xoay theo <see cref="Iso.Tilt"/> để mặt đất trùng hình thoi, z theo <see cref="Iso.Depth"/> để ZWrite tự che đúng
    /// mà không che sprite vẽ sau; xếp với sprite, nhà bằng SortingGroup theo x + y như chấm tròn cũ.
    /// Động tác phát bằng Playables API (mixer tự hòa trộn, không cần AnimatorController); chọn clip ở <see cref="HeroMotion"/>.
    /// Chỉ đọc state của Game và nghe GameEvent (quy tắc 3).
    /// </summary>
    public sealed class Hero3D : MonoBehaviour
    {
        /// <summary>Chiều cao người trên màn hình, tính bằng đơn vị đứng của sim (1 đơn vị đứng = 0,6875 đơn vị Unity, do-hoa-2-5d.md mục 1)</summary>
        public const float HEIGHT_UP = 1.7f;
        /// <summary>Thời gian hòa trộn khi đổi động tác (giây)</summary>
        const float FADE = 0.15f;

        /// <summary>
        /// Bảng động tác: vai trò → tên clip, thử lần lượt từ trái sang (tên clip không kèm tiền tố "Armature|").
        /// Clip Quaternius Universal Animation Library; thêm clip Mixamo thì ghi tên tệp của nó vào đầu danh sách.
        /// Thiếu clip của vai nào thì vai đó rơi về "dung".
        /// </summary>
        public static readonly (string Role, string[] Names)[] CLIPS =
        {
            ("dung", new[] { "Idle_Loop" }),
            ("thu_the", new[] { "Sword_Idle" }),
            ("noi", new[] { "Idle_Talking_Loop" }),
            ("di", new[] { "Walk_Loop" }),
            ("chay", new[] { "Jog_Fwd_Loop" }),
            ("chay_nhanh", new[] { "Sprint_Loop" }),
            ("chem", new[] { "Sword_Attack" }),
            ("dam_1", new[] { "Punch_Jab" }),
            ("dam_2", new[] { "Punch_Cross" }),
            ("tu_khi", new[] { "Spell_Simple_Enter" }),
            ("phong", new[] { "Spell_Simple_Shoot" }),
            ("thu_chieu", new[] { "Spell_Simple_Exit" }),
            ("trung_1", new[] { "Hit_Chest" }),
            ("trung_2", new[] { "Hit_Head" }),
            ("chet", new[] { "Death01" }),
            ("nhat", new[] { "PickUp_Table" }),
        };

        /// <summary>Loại vũ khí đánh cận chiến bằng đòn chém (Sword_Attack); loại khác và tay không đánh quyền</summary>
        static readonly HashSet<string> MELEE = new HashSet<string> { "short_staff", "staff", "sword", "whisk", "gu_blade", "saber" };

        /// <summary>Màu áo vải mộc bậc 0 (concept 4-sau-bac-ao.png, người đầu tiên bên trái), sRGB</summary>
        static readonly Color SHIRT = Iso.Hex("#bbb0a6"), PANTS = Iso.Hex("#a09489"), BELT = Iso.Hex("#5a524e"),
            WRAP_ARM = Iso.Hex("#8e8681"), WRAP_LEG = Iso.Hex("#c4baae"), SHOE = Iso.Hex("#4a3f39");

        Transform model;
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
        readonly List<UnityEngine.Object> owned = new List<UnityEngine.Object>();
        HeroMotion motion;
        Hanfu hanfu;

        /// <summary>Chiều cao 3D của người sau khi phóng (đơn vị Unity)</summary>
        float height3;
        float yaw, spd, flashShown = -1;
        bool snap = true;
        int castSerial, hitSerial, lootSerial;
        bool castAttack;
        double lastFlash;
        string sect;
        /// <summary>Hit-stop: còn giữ tư thế bao lâu (giây thật) và phần thời gian clip nợ lại để bù khi hết giữ</summary>
        float hold, owed;

        /// <summary>Giữ yên tư thế s giây (hit-stop, FlyingWeapon gọi ở nhịp trúng); đồng hồ sim vẫn chạy, hết giữ thì clip bù phần đã nợ</summary>
        public void Hold(float s) => hold = Mathf.Max(hold, s);
        /// <summary>Xương bàn tay phải (binh khí bay bám theo); null khi model chưa Humanoid</summary>
        public Transform RightHand => animator != null && animator.isHuman ? animator.GetBoneTransform(HumanBodyBones.RightHand) : null;

        /// <summary>Dựng nhân vật từ HeroKit trong Resources; không có bộ tài nguyên hay shader thì trả null</summary>
        public static Hero3D Create(Transform parent)
        {
            var kit = Resources.Load<HeroKit>(HeroKit.PATH);
            if (kit == null || kit.Body == null) return null;
            var go = new GameObject("Hero3D");
            go.transform.SetParent(parent, false);
            var h = go.AddComponent<Hero3D>();
            if (h.Build(kit)) return h;
            Destroy(go);
            return null;
        }

        bool Build(HeroKit kit)
        {
            var shader = Resources.Load<Shader>("LacKiemToon") ?? Shader.Find("LacKiem/Toon");
            if (shader == null) { Debug.LogWarning("[LacKiem] Thiếu shader LacKiemToon, nhân vật chính giữ chấm tròn."); return false; }

            model = Instantiate(kit.Body, transform, false).transform;
            model.name = "body";
            model.localPosition = Vector3.zero; model.localRotation = Quaternion.identity; model.localScale = Vector3.one;

            foreach (var r in model.GetComponentsInChildren<Renderer>(true))
                if (Array.IndexOf(kit.Hide, r.gameObject.name) >= 0) r.gameObject.SetActive(false);

            var bones = new Dictionary<string, Transform>();
            foreach (var t in model.GetComponentsInChildren<Transform>(true)) if (!bones.ContainsKey(t.name)) bones[t.name] = t;
            foreach (var part in kit.Parts) if (part != null) Attach(part, bones);

            animator = model.GetComponentInChildren<Animator>();

            // Vật liệu: một bản toon cho mỗi vật liệu gốc, giữ texture màu (hoặc texture thay trong kit)
            foreach (var r in model.GetComponentsInChildren<Renderer>(false))
            {
                HeroKit.Skin skin = null;
                foreach (var s in kit.Skins) if (s != null && s.Renderer == r.gameObject.name) { skin = s; break; }
                var src = r.sharedMaterials; var dst = new Material[src.Length];
                for (int k = 0; k < src.Length; k++) dst[k] = MakeMat(shader, src[k], skin, r.gameObject.name);
                r.sharedMaterials = dst;
                r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false;
                r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off;
            }

            // Áo tạm bậc 0: tô màu đỉnh theo xương lúc dựng tư thế gốc
            if (!string.IsNullOrEmpty(kit.Paint) && animator != null && animator.isHuman)
                foreach (var smr in model.GetComponentsInChildren<SkinnedMeshRenderer>(false))
                    if (smr.gameObject.name == kit.Paint && Paint(smr, animator))
                        foreach (var m in smr.sharedMaterials) m.SetFloat("_Outfit", 1);

            // Cỡ: chân chạm gốc, cao HEIGHT_UP đơn vị đứng trên màn hình
            if (!Measure(out float h, out float foot)) { Debug.LogWarning("[LacKiem] Model nhân vật chính không có lưới."); return false; }
            if (!string.IsNullOrEmpty(kit.Bun) && animator != null && animator.isHuman) AddBun(kit.Bun, h / 1.8f);
            // Áo hanfu dựng bằng code (Hanfu.cs), dựng lúc còn tư thế gốc; tắt bằng Hanfu.Enabled = false
            hanfu = Hanfu.Create(model, animator, shader, kit.Paint);
            if (hanfu != null) mats.Add(hanfu.Mat);
            model.localPosition = new Vector3(0, -foot, 0);
            height3 = HEIGHT_UP * Iso.UP / Iso.UPRIGHT;
            transform.localScale = Vector3.one * (height3 / h);

            sorting = gameObject.AddComponent<SortingGroup>();
            if (animator == null) Debug.LogWarning("[LacKiem] Model nhân vật chính không có Animator, chỉ đứng yên.");
            else if (!animator.isHuman) Debug.LogWarning("[LacKiem] Model nhân vật chính chưa nhập dạng Humanoid (Rig → Humanoid), chỉ đứng yên.");
            else BuildGraph(kit.Clips);
            motion = new HeroMotion(r => roleLen.TryGetValue(r, out var l) ? l : 0);
            return true;
        }

        Material MakeMat(Shader shader, Material src, HeroKit.Skin skin, string owner)
        {
            var m = new Material(shader) { name = "toon " + (src != null ? src.name : owner) };
            Texture tex = skin?.Tex; Color tint = skin != null ? skin.Tint : Color.white;
            if (tex == null && src != null)
            {
                foreach (var p in new[] { "_BaseMap", "_MainTex", "_BaseColorMap" })
                    if (src.HasProperty(p) && src.GetTexture(p) != null) { tex = src.GetTexture(p); break; }
                if (tex == null)
                    foreach (var p in new[] { "_BaseColor", "_Color" })
                        if (src.HasProperty(p)) { tint = src.GetColor(p); break; }
            }
            if (tex != null) m.SetTexture("_BaseMap", tex);
            m.SetColor("_BaseColor", tint);
            mats.Add(m); owned.Add(m);
            return m;
        }

        /// <summary>
        /// Ghép mảnh (tóc, lông mày) vào bộ xương của thân: mảnh skin cùng bộ xương Quaternius nên gán lại xương theo tên là khớp
        /// tư thế gốc; mảnh gắn cứng vào một xương (MeshRenderer) thì chuyển sang xương cùng tên của thân, giữ vị trí tương đối.
        /// </summary>
        void Attach(GameObject part, Dictionary<string, Transform> bones)
        {
            var inst = Instantiate(part);
            foreach (var smr in inst.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                var bs = smr.bones; var nb = new Transform[bs.Length]; string miss = null;
                for (int i = 0; i < bs.Length; i++)
                {
                    if (bs[i] == null) continue;
                    if (!bones.TryGetValue(bs[i].name, out nb[i])) { miss = bs[i].name; break; }
                }
                if (miss != null) { Debug.LogWarning($"[LacKiem] Mảnh {part.name}: thân không có xương {miss}, bỏ qua."); continue; }
                smr.bones = nb;
                if (smr.rootBone != null && bones.TryGetValue(smr.rootBone.name, out var rb)) smr.rootBone = rb;
                smr.transform.SetParent(model, false);
            }
            foreach (var mr in inst.GetComponentsInChildren<MeshRenderer>(true))
            {
                var p = mr.transform.parent;
                while (p != null && !bones.ContainsKey(p.name)) p = p.parent;
                if (p == null) continue;
                var rel = p.worldToLocalMatrix * mr.transform.localToWorldMatrix;
                mr.transform.SetParent(bones[p.name], false);
                mr.transform.localPosition = rel.GetColumn(3); mr.transform.localRotation = rel.rotation; mr.transform.localScale = rel.lossyScale;
            }
            Destroy(inst);
        }

        /// <summary>Chiều cao và đáy của model ở tư thế gốc, theo hộp bao của lưới (đơn vị của model)</summary>
        bool Measure(out float h, out float foot)
        {
            bool any = false; var b = new Bounds();
            foreach (var r in model.GetComponentsInChildren<Renderer>(false))
            {
                Mesh m = r is SkinnedMeshRenderer s ? s.sharedMesh : r.TryGetComponent<MeshFilter>(out var mf) ? mf.sharedMesh : null;
                if (m == null) continue;
                var mb = m.bounds; var toModel = model.worldToLocalMatrix * r.transform.localToWorldMatrix;
                for (int i = 0; i < 8; i++)
                {
                    var c = mb.center + Vector3.Scale(mb.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                    var p = toModel.MultiplyPoint3x4(c);
                    if (!any) { b = new Bounds(p, Vector3.zero); any = true; } else b.Encapsulate(p);
                }
            }
            h = any ? Mathf.Max(0.01f, b.size.y) : 1; foot = any ? b.min.y : 0;
            return any;
        }

        /// <summary>
        /// Búi tóc tạm: khối cầu dẹt trên đỉnh, hơi lùi sau, gắn vào xương đầu, mượn vật liệu của tóc (bộ tóc Quaternius không có búi cao
        /// kiểu tiên hiệp). k là tỉ lệ cỡ người so với 1,8 đơn vị. Model riêng có tóc thật thì kit để trống Bun.
        /// </summary>
        void AddBun(string hairName, float k)
        {
            Renderer hair = null;
            foreach (var r in model.GetComponentsInChildren<Renderer>(false)) if (r.gameObject.name == hairName) { hair = r; break; }
            var head = animator.GetBoneTransform(HumanBodyBones.Head); var hips = animator.GetBoneTransform(HumanBodyBones.Hips);
            var la = animator.GetBoneTransform(HumanBodyBones.LeftUpperArm); var ra = animator.GetBoneTransform(HumanBodyBones.RightUpperArm);
            if (hair == null || head == null || hips == null || la == null || ra == null) return;
            var up = (head.position - hips.position).normalized;
            var right = ra.position - la.position; right = (right - up * Vector3.Dot(right, up)).normalized;
            var fwd = Vector3.Cross(right, up);
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = "bui-toc";
            Destroy(go.GetComponent<Collider>());
            var top = head.position + up * (Vector3.Dot(hair.bounds.max - head.position, up) - 0.012f * k);
            go.transform.SetPositionAndRotation(top - fwd * 0.035f * k, Quaternion.LookRotation(fwd, up));
            go.transform.localScale = new Vector3(0.085f, 0.07f, 0.085f) * k;
            go.transform.SetParent(head, true);
            var mr = go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = hair.sharedMaterials[0];
            mr.shadowCastingMode = ShadowCastingMode.Off; mr.receiveShadows = false;
        }

        /* ---------- Áo tạm bậc 0 ---------- */

        /// <summary>
        /// Tô áo vải mộc bậc 0 lên thân (đang chỉ mặc đồ lót) bằng màu đỉnh, chọn vùng theo xương có trọng số lớn nhất và vị trí đỉnh ở
        /// tư thế gốc: áo ngắn tay tới giữa đùi, cổ chữ V, đai lưng, quần túm, băng cổ tay, băng ống chân, giày. Không đổi hình khối;
        /// áo giao lĩnh thật (tay áo rộng, tà áo) làm ở việc sau. Lưới thân phải bật Read/Write (CharacterImport đã bật).
        /// </summary>
        bool Paint(SkinnedMeshRenderer smr, Animator an)
        {
            var src = smr.sharedMesh;
            if (src == null || !src.isReadable) { Debug.LogWarning("[LacKiem] Lưới thân chưa bật Read/Write, không tô áo được."); return false; }
            var bones = smr.bones; var bp = src.bindposes; var bw = src.boneWeights; var v = src.vertices;
            if (bw.Length != v.Length || bp.Length != bones.Length) return false;

            var human = new Dictionary<Transform, HumanBodyBones>();
            for (int h = 0; h < (int)HumanBodyBones.LastBone; h++)
            {
                var t = an.GetBoneTransform((HumanBodyBones)h);
                if (t != null && !human.ContainsKey(t)) human[t] = (HumanBodyBones)h;
            }
            // Vai của từng xương: xương không thuộc Humanoid (đầu ngón, xương phụ) lấy vai của xương cha gần nhất
            var role = new HumanBodyBones[bones.Length];
            for (int i = 0; i < bones.Length; i++)
            {
                role[i] = HumanBodyBones.LastBone;
                for (var t = bones[i]; t != null; t = t.parent) if (human.TryGetValue(t, out var hb)) { role[i] = hb; break; }
            }
            Vector3 P(HumanBodyBones hb)
            {
                var t = an.GetBoneTransform(hb); if (t == null) return Vector3.zero;
                int i = Array.IndexOf(bones, t);
                return i >= 0 ? bp[i].inverse.MultiplyPoint3x4(Vector3.zero) : smr.transform.InverseTransformPoint(t.position);
            }
            Vector3 hips = P(HumanBodyBones.Hips), spine = P(HumanBodyBones.Spine), neck = P(HumanBodyBones.Neck), head = P(HumanBodyBones.Head);
            Vector3 la = P(HumanBodyBones.LeftUpperArm), ra = P(HumanBodyBones.RightUpperArm);
            Vector3 le = P(HumanBodyBones.LeftLowerArm), re = P(HumanBodyBones.RightLowerArm), lh = P(HumanBodyBones.LeftHand), rh = P(HumanBodyBones.RightHand);
            Vector3 lk = P(HumanBodyBones.LeftLowerLeg), rk = P(HumanBodyBones.RightLowerLeg), lf = P(HumanBodyBones.LeftFoot), rf = P(HumanBodyBones.RightFoot);

            var up = (head - hips).normalized;
            var right = ra - la; right = (right - up * Vector3.Dot(right, up)).normalized;
            var fwd = Vector3.Cross(right, up);
            float H(Vector3 p) => Vector3.Dot(p, up);
            float hHips = H(hips), hSpine = H(spine), hNeck = H(neck), hKnee = (H(lk) + H(rk)) * 0.5f, hAnkle = (H(lf) + H(rf)) * 0.5f;
            float beltC = Mathf.Lerp(hHips, hSpine, 0.6f), beltHalf = Mathf.Max(0.012f * (hNeck - hAnkle), 0.3f * (hSpine - hHips));
            float hem = Mathf.Lerp(hKnee, hHips, 0.55f), vBottom = hNeck - 0.3f * (hNeck - hSpine);
            static float Along(Vector3 p, Vector3 a, Vector3 b) { var d = b - a; return Vector3.Dot(p - a, d) / Mathf.Max(1e-6f, d.sqrMagnitude); }

            Color32 none = new Color32(0, 0, 0, 0);
            Color32 C(Color c) { var l = c.linear; return new Color32((byte)(l.r * 255 + 0.5f), (byte)(l.g * 255 + 0.5f), (byte)(l.b * 255 + 0.5f), 255); }
            Color32 shirt = C(SHIRT), pants = C(PANTS), belt = C(BELT), wrapA = C(WRAP_ARM), wrapL = C(WRAP_LEG), shoe = C(SHOE);

            var col = new Color32[v.Length];
            for (int i = 0; i < v.Length; i++)
            {
                var w = bw[i]; int bi = w.boneIndex0; float wm = w.weight0;
                if (w.weight1 > wm) { bi = w.boneIndex1; wm = w.weight1; }
                if (w.weight2 > wm) { bi = w.boneIndex2; wm = w.weight2; }
                if (w.weight3 > wm) { bi = w.boneIndex3; }
                var p = v[i]; float hv = H(p); bool inBelt = Mathf.Abs(hv - beltC) < beltHalf;
                Color32 c = none;
                switch (bi >= 0 && bi < role.Length ? role[bi] : HumanBodyBones.LastBone)
                {
                    case HumanBodyBones.Hips: case HumanBodyBones.Spine: case HumanBodyBones.Chest: case HumanBodyBones.UpperChest:
                    case HumanBodyBones.LeftShoulder: case HumanBodyBones.RightShoulder:
                        c = inBelt ? belt : hv < hem ? pants : shirt;
                        // cổ áo chữ V ở mặt trước
                        if (!inBelt && hv > vBottom && Vector3.Dot(p - neck, fwd) > 0 && Mathf.Abs(Vector3.Dot(p - neck, right)) < (hv - vBottom) * 0.6f) c = none;
                        break;
                    case HumanBodyBones.LeftUpperLeg: case HumanBodyBones.RightUpperLeg:
                        c = inBelt ? belt : hv > hem ? shirt : pants; break;
                    case HumanBodyBones.LeftLowerLeg: case HumanBodyBones.RightLowerLeg:
                        c = (hKnee - hv) / Mathf.Max(1e-4f, hKnee - hAnkle) < 0.38f ? pants : wrapL; break;
                    case HumanBodyBones.LeftFoot: case HumanBodyBones.RightFoot: case HumanBodyBones.LeftToes: case HumanBodyBones.RightToes:
                        c = shoe; break;
                    case HumanBodyBones.LeftUpperArm: c = Along(p, la, le) < 0.55f ? shirt : none; break;
                    case HumanBodyBones.RightUpperArm: c = Along(p, ra, re) < 0.55f ? shirt : none; break;
                    case HumanBodyBones.LeftLowerArm: c = Along(p, le, lh) > 0.3f ? wrapA : none; break;
                    case HumanBodyBones.RightLowerArm: c = Along(p, re, rh) > 0.3f ? wrapA : none; break;
                }
                col[i] = c;
            }
            var mesh = Instantiate(src); mesh.name = src.name + " ao0"; mesh.colors32 = col;
            smr.sharedMesh = mesh; owned.Add(mesh);
            return true;
        }

        /* ---------- Động tác ---------- */

        static string Short(string n) { int k = n.LastIndexOf('|'); return k >= 0 ? n.Substring(k + 1) : n; }

        void BuildGraph(AnimationClip[] clips)
        {
            var byName = new Dictionary<string, AnimationClip>();
            foreach (var c in clips) if (c != null && !byName.ContainsKey(Short(c.name))) byName[Short(c.name)] = c;
            var list = new List<(string, AnimationClip)>();
            foreach (var (role, names) in CLIPS)
                foreach (var n in names) if (byName.TryGetValue(n, out var c)) { list.Add((role, c)); break; }
            if (list.Count == 0) { Debug.LogWarning("[LacKiem] HeroKit không có clip nào trong bảng CLIPS, nhân vật đứng yên."); return; }

            animator.runtimeAnimatorController = null;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            graph = PlayableGraph.Create("Hero3D");
            graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
            var output = AnimationPlayableOutput.Create(graph, "Hero3D", animator);
            mixer = AnimationMixerPlayable.Create(graph, list.Count);
            for (int i = 0; i < list.Count; i++)
            {
                var (role, clip) = list[i];
                var p = AnimationClipPlayable.Create(graph, clip);
                p.SetApplyFootIK(true);
                graph.Connect(p, 0, mixer, i);
                mixer.SetInputWeight(i, 0);
                inputs.Add(p); roleIndex[role] = i; roleLen[role] = clip.length;
            }
            weights = new float[list.Count];
            output.SetSourcePlayable(mixer);
            graph.Play();
            if (!roleIndex.ContainsKey("dung")) Debug.LogWarning("[LacKiem] Thiếu clip đứng (Idle_Loop).");
        }

        /// <summary>Đưa clip của vai lên, hòa trộn FADE giây; restart thì phát lại từ đầu</summary>
        void Animate(float dt, string role, float rate, bool restart)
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
            if (hold > 0) { hold -= dt; owed += dt; graph.Evaluate(0); }
            else { graph.Evaluate(dt + owed); owed = 0; }
        }

        /* ---------- Mỗi khung ---------- */

        /// <summary>Nghe sự kiện sim: ra đòn (đánh thường hay chiêu), nhặt đồ, đổi map</summary>
        public void OnEvent(GameEvent e)
        {
            switch (e)
            {
                case CastEvent c:
                    castSerial++;
                    var sd = c.Skill != null ? Skills.SKILL[c.Skill] : null;
                    castAttack = sd == null || sd.Cd <= 0;
                    break;
                case LootEvent _: lootSerial++; break;
                case MapEvent _: snap = true; break;
            }
        }

        /// <summary>Đặt và cho nhân vật cử động theo actor người chơi; pos là vị trí sim đã nội suy</summary>
        public void Draw(Game g, Actor a, Vector2 pos, float dt, bool talking)
        {
            var w = Iso.W(pos.x, pos.y); w.z = Iso.Depth(pos.x, pos.y);
            transform.position = w;
            float target = Iso.Yaw(a.Dir);
            yaw = snap ? target : Mathf.LerpAngle(yaw, target, 1 - Mathf.Exp(-dt * 14));
            transform.rotation = Iso.Tilt * Quaternion.AngleAxis(yaw, Vector3.up);
            sorting.sortingOrder = Iso.Order(pos.x, pos.y, 1);

            // Tốc độ thật của nhịp sim vừa qua, đổi ra chiều cao người mỗi giây
            double vx = (a.X - a.Px) / App.DT, vy = (a.Y - a.Py) / App.DT;
            float v = (float)Math.Sqrt(vx * vx + vy * vy) * Iso.GROUND / height3;
            spd = snap ? v : Mathf.Lerp(spd, v, 1 - Mathf.Exp(-dt * 10));

            if (g.C.Sect != sect)
            {
                sect = g.C.Sect; var tone = UI.Theme.Of(sect);
                var rim = Iso.Hex(tone.Ac2); float k = 0.25f + 0.6f * tone.Aura;
                foreach (var m in mats) { m.SetColor("_RimColor", rim); m.SetFloat("_RimStrength", k); }
            }

            double fl = a.Flash ?? 0;
            if (fl > lastFlash + 1e-6) hitSerial++;
            lastFlash = fl;
            float flash = fl > 0 ? 0.55f * Mathf.Clamp01((float)(fl / 0.12)) : 0;
            if (flash != flashShown) { flashShown = flash; foreach (var m in mats) m.SetFloat("_Flash", flash); }

            var weapon = g.C.Equip?["weapon"];
            var s = new HeroMotion.In
            {
                Dead = a.State == "dead" || a.Hp <= 0, Casting = a.State == "cast", Moving = a.State == "move",
                Attack = castAttack, Armed = weapon != null && (weapon.WeaponType == null || MELEE.Contains(weapon.WeaponType)),
                Talking = talking, Combat = g.CombatT < 4,
                CastSerial = castSerial, HitSerial = hitSerial, LootSerial = lootSerial, CastDur = a.CastDur, Speed = spd,
            };
            motion.Step(s, dt);
            Animate(dt, motion.Clip, motion.Rate, motion.Restart);
            hanfu?.Sync(a.Look, sect);
            snap = false;
        }

        void OnDestroy()
        {
            if (graph.IsValid()) graph.Destroy();
            foreach (var o in owned) if (o != null) Destroy(o);
        }
    }

    /// <summary>
    /// Chọn động tác của nhân vật chính từ trạng thái actor (đứng, đi, chạy, đánh, tung chiêu, trúng đòn, chết, nhặt đồ, nói chuyện).
    /// C# thuần, không MonoBehaviour, để test được; khi có LacKiem.Present (máy trạng thái động tác của Director) thì chuyển sang đó.
    /// Clip đòn có khung trúng trong HIT_AT thì phát hai tốc độ để khung trúng rơi vào nhịp trúng của sim (StrikeTiming, 45%).
    /// </summary>
    public sealed class HeroMotion
    {
        public struct In
        {
            public bool Dead, Casting, Moving, Attack, Armed, Talking, Combat;
            public int CastSerial, HitSerial, LootSerial;
            public double CastDur;
            /// <summary>Tốc độ di chuyển, chiều cao người mỗi giây</summary>
            public float Speed;
        }

        /// <summary>Tốc độ tự nhiên của clip đi, chạy, chạy nhanh (chiều cao người mỗi giây, ước từ chu kỳ bước; chỉnh khi soi chân trượt)</summary>
        public const float WALK_REF = 0.66f, JOG_REF = 1.66f, SPRINT_REF = 3.0f;
        /// <summary>Ngưỡng đổi đi sang chạy, chạy sang chạy nhanh</summary>
        public const float WALK_MAX = 1.0f, JOG_MAX = 2.4f;

        public string Clip { get; private set; } = "dung";
        public float Rate { get; private set; } = 1;
        /// <summary>Khung này bắt đầu một động tác một lần (phát lại từ đầu)</summary>
        public bool Restart { get; private set; }

        readonly Func<string, float> len;
        bool first = true, dead, shotCast, tail;
        int castSeen, hitSeen, lootSeen, punch, hitAlt;
        string shot, next;
        float shotLeft, nextDur, shotRate = 1;

        /// <param name="len">Độ dài clip của vai (giây), 0 là không có clip</param>
        public HeroMotion(Func<string, float> len) { this.len = len; }

        bool Has(string r) => len(r) > 0;
        static float Clamp(float v, float a, float b) => v < a ? a : v > b ? b : v;

        void Play(string role, float rate, bool restart = false) { Clip = role; Rate = rate; Restart |= restart; }

        /// <summary>
        /// Khung trúng của clip đòn, tính theo phần độ dài clip (ước bằng mắt, chỉnh khi soi trong Editor). Clip có mốc ở đây thì
        /// phát hai tốc độ: trước mốc co giãn cho khung trúng rơi đúng nhịp trúng của sim (45% thời gian ra đòn), sau mốc co giãn phần còn lại.
        /// </summary>
        public static readonly Dictionary<string, float> HIT_AT = new Dictionary<string, float>
        {
            ["chem"] = 0.42f, ["dam_1"] = 0.36f, ["dam_2"] = 0.4f, ["phong"] = 0.3f,
        };
        float shotT, shotImpact = -1, rateAfter = 1, nextImpact = -1;

        /// <param name="impact">Giây từ đầu clip tới nhịp trúng của sim; âm là không khớp mốc (co giãn đều)</param>
        bool Shot(string role, float dur, bool cast, float impact = -1)
        {
            if (!Has(role)) return false;
            dur = Math.Max(0.1f, dur);
            shot = role; shotCast = cast; shotLeft = dur; shotT = 0; shotImpact = -1;
            float l = len(role);
            if (impact > 0.02f && impact < dur && HIT_AT.TryGetValue(role, out var h))
            {
                shotImpact = impact;
                shotRate = Clamp(h * l / impact, 0.3f, 4f);
                rateAfter = Clamp((1 - h) * l / Math.Max(0.05f, dur - impact), 0.3f, 4f);
            }
            else shotRate = Clamp(l / dur, 0.5f, 3f);
            Play(role, shotRate, true);
            return true;
        }

        public void Step(in In s, float dt)
        {
            Restart = false;
            if (first) { first = false; castSeen = s.CastSerial; hitSeen = s.HitSerial; lootSeen = s.LootSerial; }
            if (s.Dead)
            {
                if (!dead) { dead = true; shot = next = null; Play("chet", 1, true); }
                return; // clip chết không lặp nên giữ khung cuối
            }
            dead = false;

            if (s.CastSerial != castSeen)
            {
                castSeen = s.CastSerial; next = null; tail = false;
                float dur = (float)Math.Max(0.15, s.CastDur), ti = (float)StrikeTiming.ImpactAt(s.CastDur);
                nextImpact = -1;
                if (s.Attack) Shot(s.Armed && Has("chem") ? "chem" : punch++ % 2 == 0 ? "dam_1" : "dam_2", dur, true, ti);
                else if (dur >= 0.7f && Has("tu_khi") && Has("phong")) { Shot("tu_khi", dur * 0.3f, true); next = "phong"; nextDur = dur * 0.7f; nextImpact = ti - dur * 0.3f; tail = true; }
                else tail = Shot("phong", dur, true, ti);
            }
            if (s.HitSerial != hitSeen)
            {
                hitSeen = s.HitSerial;
                if (shot == null && !s.Moving && !s.Casting) { var r = hitAlt++ % 2 == 0 ? "trung_1" : "trung_2"; Shot(r, len(r), false); }
            }
            if (s.LootSerial != lootSeen)
            {
                lootSeen = s.LootSerial;
                if (shot == null && !s.Moving && !s.Casting) Shot("nhat", len("nhat") / 1.3f, false);
            }

            if (shot != null)
            {
                shotLeft -= dt; shotT += dt;
                // Qua khung trúng thì đổi sang tốc độ của phần sau mốc
                if (shotImpact > 0 && shotT >= shotImpact) { shotImpact = -1; shotRate = rateAfter; }
                bool end = false;
                if (shotCast && !s.Casting) end = true;          // đòn xong hoặc bị cắt
                else if (!shotCast && s.Moving) end = true;      // trúng đòn, nhặt đồ mà bước đi thì bỏ
                else if (shotLeft <= 0)
                {
                    if (next != null) { var n = next; next = null; if (!Shot(n, nextDur, true, nextImpact)) end = true; }
                    else if (!shotCast) end = true;              // đòn chưa xong thì giữ khung cuối tới khi sim báo xong
                }
                if (end)
                {
                    bool wasCast = shotCast; shot = next = null;
                    if (wasCast && tail && !s.Moving && !s.Casting) Shot("thu_chieu", len("thu_chieu"), false);
                    tail = false;
                }
                if (shot != null) { Clip = shot; Rate = shotRate; return; }
            }

            if (s.Moving)
            {
                float v = Math.Max(s.Speed, 0.3f);
                if (v < WALK_MAX && Has("di")) Play("di", Clamp(v / WALK_REF, 0.6f, 1.6f));
                else if (v < JOG_MAX || !Has("chay_nhanh")) Play("chay", Clamp(v / JOG_REF, 0.6f, 1.7f));
                else Play("chay_nhanh", Clamp(v / SPRINT_REF, 0.7f, 1.5f));
                return;
            }
            if (s.Talking && Has("noi")) Play("noi", 1);
            else if (s.Combat && s.Armed && Has("thu_the")) Play("thu_the", 1);
            else Play("dung", 1);
        }
    }
}
