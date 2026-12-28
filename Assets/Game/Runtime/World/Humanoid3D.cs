using LacKiem.Core;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using UnityEngine.Rendering;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Một người 3D dựng từ bộ tài nguyên <see cref="HeroKit"/> (thân Quaternius, tóc, lông mày, áo hanfu), dùng chung cho người chơi
    /// (<see cref="Hero3D"/>), NPC và quái hình người (<see cref="Crowd3D"/>). Giữ một thân, vật liệu toon riêng (texture dùng chung),
    /// PlayableGraph phát clip theo vai trong <see cref="Hero3D.CLIPS"/>, áo <see cref="Runtime.Hanfu"/>. Không đọc state của Game:
    /// bên gọi chọn động tác, hướng, màu. Gốc xoay <see cref="Iso.Tilt"/>, z theo <see cref="Iso.Depth"/>, xếp bằng SortingGroup.
    /// </summary>
    public sealed class Humanoid3D : MonoBehaviour
    {
        /// <summary>Thời gian hòa trộn khi đổi động tác (giây)</summary>
        const float FADE = 0.15f;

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
        readonly List<Material> hairMats = new List<Material>();
        /// <summary>Vật liệu của lưới thân (da lộ ở mặt, cổ, tay) và màu gốc của chúng, để nhuộm da (SetSkin)</summary>
        readonly List<Material> skinMats = new List<Material>();
        readonly List<Color> skinBase = new List<Color>();
        readonly List<UnityEngine.Object> owned = new List<UnityEngine.Object>();
        float flashShown = -1, baseScale = 1, sizeNow = -1;
        /// <summary>Hit-stop: còn giữ tư thế bao lâu (giây thật) và phần thời gian clip nợ lại để bù khi hết giữ</summary>
        float hold, owed;

        /// <summary>Áo hanfu; null khi tắt Hanfu.Enabled hoặc thân không đo được</summary>
        public Hanfu Hanfu { get; private set; }
        /// <summary>Hình nón, giày, ngọc bội, nhẫn theo Look.Gear; null khi thân không đo được</summary>
        public GearVisual Gear { get; private set; }
        /// <summary>Chiều cao 3D của người ở cỡ 1 (đơn vị Unity, trước khi nghiêng)</summary>
        public float Height3 { get; private set; }
        /// <summary>Khóa biến thể (kit, tóc) để Crowd3D gom pool</summary>
        public string Key { get; set; }
        /// <summary>Tên tóc đặc biệt: không gắn mảnh tóc nào (đầu trọc của nhà sư, đầu dưới mũ trùm)</summary>
        public const string NO_HAIR = "";
        /// <summary>Gốc model và Animator, để CrowdProps đo đầu, bàn tay rồi gắn mũ, râu, binh khí</summary>
        public Transform Model => model;
        public Animator Anim => animator;

        /// <summary>Giữ yên tư thế s giây (hit-stop); đồng hồ sim vẫn chạy, hết giữ thì clip bù phần đã nợ</summary>
        public void Hold(float s) => hold = Mathf.Max(hold, s);
        /// <summary>Xương bàn tay phải (binh khí bay bám theo); null khi model chưa Humanoid</summary>
        public Transform RightHand => animator != null && animator.isHuman ? animator.GetBoneTransform(HumanBodyBones.RightHand) : null;
        /// <summary>Độ dài clip của vai (giây), 0 là không có clip</summary>
        public float RoleLen(string r) => roleLen.TryGetValue(r, out var l) ? l : 0;

        /// <summary>
        /// Dựng người lên GameObject go (thêm component Humanoid3D). hair: tên mảnh tóc giữ lại (Hair_Long, Hair_Buns, Hair_SimpleParted);
        /// null hoặc kit không có mảnh đó thì giữ mọi mảnh tóc của kit. heightUp: chiều cao trên màn hình ở cỡ 1 (đơn vị đứng).
        /// who: tên dùng trong cảnh báo. Lỗi thì trả null (bên gọi hủy go).
        /// </summary>
        public static Humanoid3D Build(GameObject go, HeroKit kit, string hair, float heightUp, string who)
        {
            if (kit == null || kit.Body == null) return null;
            var h = go.AddComponent<Humanoid3D>();
            if (h.Init(kit, hair, heightUp, who)) return h;
            Destroy(h);
            return null;
        }

        bool Init(HeroKit kit, string hair, float heightUp, string who)
        {
            var shader = Resources.Load<Shader>("LacKiemToon") ?? Shader.Find("LacKiem/Toon");
            if (shader == null) { Debug.LogWarning($"[LacKiem] Thiếu shader LacKiemToon, {who} giữ chấm tròn."); return false; }
            toon = shader;

            model = Instantiate(kit.Body, transform, false).transform;
            model.name = "body";
            model.localPosition = Vector3.zero; model.localRotation = Quaternion.identity; model.localScale = Vector3.one;

            foreach (var r in model.GetComponentsInChildren<Renderer>(true))
                if (Array.IndexOf(kit.Hide, r.gameObject.name) >= 0) r.gameObject.SetActive(false);

            var bones = new Dictionary<string, Transform>();
            foreach (var t in model.GetComponentsInChildren<Transform>(true)) if (!bones.ContainsKey(t.name)) bones[t.name] = t;
            bool pick = false, bald = hair == NO_HAIR;
            if (hair != null) foreach (var part in kit.Parts) if (part != null && part.name == hair) { pick = true; break; }
            foreach (var part in kit.Parts)
            {
                if (part == null) continue;
                if ((pick || bald) && part.name.StartsWith("Hair_", StringComparison.Ordinal) && (bald || part.name != hair)) continue;
                Attach(part, bones);
            }

            animator = model.GetComponentInChildren<Animator>();

            // Vật liệu: một bản toon cho mỗi vật liệu gốc, giữ texture màu (hoặc texture thay trong kit)
            foreach (var r in model.GetComponentsInChildren<Renderer>(false))
            {
                HeroKit.Skin skin = null;
                foreach (var s in kit.Skins) if (s != null && s.Renderer == r.gameObject.name) { skin = s; break; }
                var src = r.sharedMaterials; var dst = new Material[src.Length];
                bool isHair = r.gameObject.name.StartsWith("Hair_", StringComparison.Ordinal) || r.gameObject.name.StartsWith("Eyebrows_", StringComparison.Ordinal);
                for (int k = 0; k < src.Length; k++) { dst[k] = MakeMat(shader, src[k], skin, r.gameObject.name); if (isHair) hairMats.Add(dst[k]); }
                r.sharedMaterials = dst;
                r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false;
                r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off;
            }

            // Tên lưới thân để tô áo, dựng hanfu: theo kit; kit ghi sai tên thì lấy lưới skin nhiều đỉnh nhất (không phải tóc)
            string bodyName = kit.Paint;
            if (!string.IsNullOrEmpty(bodyName) && !HasSmr(bodyName)) bodyName = Biggest();

            if (!string.IsNullOrEmpty(bodyName))
                foreach (var smr in model.GetComponentsInChildren<SkinnedMeshRenderer>(false))
                    if (smr.gameObject.name == bodyName)
                        foreach (var m in smr.sharedMaterials) if (m != null) { skinMats.Add(m); skinBase.Add(m.GetColor("_BaseColor")); }

            // Áo tạm bậc 0: tô màu đỉnh theo xương lúc dựng tư thế gốc
            if (!string.IsNullOrEmpty(bodyName) && animator != null && animator.isHuman)
                foreach (var smr in model.GetComponentsInChildren<SkinnedMeshRenderer>(false))
                    if (smr.gameObject.name == bodyName && Paint(smr, animator))
                        foreach (var m in smr.sharedMaterials) m.SetFloat("_Outfit", 1);

            // Cỡ: chân chạm gốc, cao heightUp đơn vị đứng trên màn hình
            if (!Measure(out float h, out float foot)) { Debug.LogWarning($"[LacKiem] Model của {who} không có lưới."); return false; }
            if (!string.IsNullOrEmpty(kit.Bun) && animator != null && animator.isHuman) AddBun(kit.Bun, h / 1.8f);
            // Áo hanfu dựng bằng code (Hanfu.cs), dựng lúc còn tư thế gốc; tắt bằng Hanfu.Enabled = false
            Hanfu = Hanfu.Create(model, animator, shader, bodyName, kit.ClothEase);
            if (Hanfu != null) mats.Add(Hanfu.Mat);
            // Nón, giày, ngọc bội, nhẫn (GearVisual.cs), đo lúc còn tư thế gốc; ẩn tới khi Look có món
            // Thân JX2 đổi đồ bằng mảnh lưới của tủ đồ, không đội thêm nón, giày, bao tay dựng bằng code
            if (kit.Wardrobe == null && string.IsNullOrEmpty(kit.Jx2Body)) Gear = GearVisual.Create(model, animator, shader, bodyName);
            if (Gear != null) mats.Add(Gear.Mat);
            model.localPosition = new Vector3(0, -foot, 0);
            // Thân hình thon lại (chủ dự án 18/12/2026: model gốc là dáng "siêu anh hùng", to ngang và cơ bắp quá so với nhân vật kiếm hiệp):
            // thu bề ngang và bề dày của cả model, giữ chiều cao; đầu phóng lại để không thành đầu nhỏ. Áo, nón, giày dựng dưới model
            // nên thu theo. Hoạt cảnh Humanoid không ghi tỉ lệ xương nên đặt một lần ở đây là đủ.
            model.localScale = new Vector3(kit.SlimX, 1, kit.SlimZ);
            var headBone = animator != null && animator.isHuman ? animator.GetBoneTransform(HumanBodyBones.Head) : null;
            if (headBone != null) headBone.localScale = Vector3.one * kit.HeadK;
            Height3 = heightUp * Iso.UP / Iso.UPRIGHT;
            baseScale = Height3 / h;
            transform.localScale = Vector3.one * baseScale;
            sizeNow = 1;

            sorting = gameObject.AddComponent<SortingGroup>();
            if (animator == null) Debug.LogWarning($"[LacKiem] Model của {who} không có Animator, chỉ đứng yên.");
            else if (!animator.isHuman) Debug.LogWarning($"[LacKiem] Model của {who} chưa nhập dạng Humanoid (Rig → Humanoid), chỉ đứng yên.");
            else { footIk = kit.FootIK; (extraNames, extraClips) = Jx2Anims.GetWithDance(kit.Jx2Body); BuildGraph(kit.Clips); }
            wardrobe = Jx2Closet.Get(kit.Jx2Body) ?? kit.Wardrobe; ttBody = kit.Jx2Body; ttDau = ttThan = null;
            return true;
        }

        bool HasSmr(string name)
        {
            foreach (var s in model.GetComponentsInChildren<SkinnedMeshRenderer>(false)) if (s.gameObject.name == name) return true;
            return false;
        }

        string Biggest()
        {
            SkinnedMeshRenderer best = null; int n = 0;
            foreach (var s in model.GetComponentsInChildren<SkinnedMeshRenderer>(false))
            {
                var nm = s.gameObject.name;
                if (s.sharedMesh == null || nm.StartsWith("Hair_", StringComparison.Ordinal) || nm.StartsWith("Eye", StringComparison.Ordinal)) continue;
                if (s.sharedMesh.vertexCount > n) { n = s.sharedMesh.vertexCount; best = s; }
            }
            return best != null ? best.gameObject.name : null;
        }

        Material MakeMat(Shader shader, Material src, HeroKit.Skin skin, string owner)
        {
            var m = new Material(shader) { name = "toon " + (src != null ? src.name : owner) }; Quality.Toon(m);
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
            Renderer hairR = null;
            foreach (var r in model.GetComponentsInChildren<Renderer>(false)) if (r.gameObject.name == hairName) { hairR = r; break; }
            var head = animator.GetBoneTransform(HumanBodyBones.Head); var hips = animator.GetBoneTransform(HumanBodyBones.Hips);
            var la = animator.GetBoneTransform(HumanBodyBones.LeftUpperArm); var ra = animator.GetBoneTransform(HumanBodyBones.RightUpperArm);
            if (hairR == null || head == null || hips == null || la == null || ra == null) return;
            var up = (head.position - hips.position).normalized;
            var right = ra.position - la.position; right = (right - up * Vector3.Dot(right, up)).normalized;
            var fwd = Vector3.Cross(right, up);
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = "bui-toc";
            Destroy(go.GetComponent<Collider>());
            var top = head.position + up * (Vector3.Dot(hairR.bounds.max - head.position, up) - 0.012f * k);
            go.transform.SetPositionAndRotation(top - fwd * 0.035f * k, Quaternion.LookRotation(fwd, up));
            go.transform.localScale = new Vector3(0.085f, 0.07f, 0.085f) * k;
            go.transform.SetParent(head, true);
            var mr = go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = hairR.sharedMaterials[0];
            mr.shadowCastingMode = ShadowCastingMode.Off; mr.receiveShadows = false;
        }

        /* ---------- Áo tạm bậc 0 ---------- */

        /// <summary>Màu áo vải mộc bậc 0 (concept 4-sau-bac-ao.png, người đầu tiên bên trái), sRGB</summary>
        static readonly Color SHIRT = Iso.Hex("#bbb0a6"), PANTS = Iso.Hex("#a09489"), BELT = Iso.Hex("#5a524e"),
            WRAP_ARM = Iso.Hex("#8e8681"), WRAP_LEG = Iso.Hex("#c4baae"), SHOE = Iso.Hex("#4a3f39");

        /// <summary>
        /// Tô áo vải mộc bậc 0 lên thân (đang chỉ mặc đồ lót) bằng màu đỉnh, chọn vùng theo xương có trọng số lớn nhất và vị trí đỉnh ở
        /// tư thế gốc: áo ngắn tay tới giữa đùi, cổ chữ V, đai lưng, quần túm, băng cổ tay, băng ống chân, giày. Không đổi hình khối;
        /// áo giao lĩnh thật (tay áo rộng, tà áo) làm ở Hanfu. Lưới thân phải bật Read/Write (CharacterImport đã bật).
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

        Jx2Wardrobe wardrobe;
        /// <summary>Hai tủ mảnh ngoại trang của dáng, nón và áo quần (Jx2Closet.GetTt, mỗi tủ tải lúc lần đầu mặc ngoại trang phần đó); null khi chưa có</summary>
        Jx2Wardrobe ttDau, ttThan; string ttBody;
        /// <summary>
        /// Mảnh cho một ô: tên look tìm ở tủ đồ thường rồi tủ ngoại trang; không có mà ô đang có ngoại trang đè (bas khác null) thì lùi về mảnh
        /// đồ thật bas (rỗng là mảnh gốc), không thì mảnh gốc như cũ (docs/thiet-ke/thoi-trang.md mục 3)
        /// </summary>
        Jx2Wardrobe.Piece Pick(Jx2Wardrobe.Piece[] list, string look, string bas)
        {
            var p = wardrobe.Get(look) ?? ttDau?.Get(look) ?? ttThan?.Get(look);
            if (p != null) return p;
            return wardrobe.Find(list, bas != null ? (bas.Length > 0 ? bas : null) : look);
        }
        Look outfitLook; string outfitKey;
        Shader toon;
        /// <summary>Vũ khí cầm tay JX2 ở hai khe S_HL, S_HR (dựng lần đầu cần tới)</summary>
        MeshFilter armL, armR;

        /// <summary>Đang cầm vũ khí JX2 thật trên tay (FlyingWeapon thì ẩn binh khí bay dựng bằng code)</summary>
        public bool HoldsWeapon { get; private set; }

        /// <summary>
        /// Thân JX2: đổi mảnh đầu, thân, chân theo mão, áo, hạ y đang mặc và gắn vũ khí cầm tay, theo tên mảnh hình của mẫu món
        /// (Look.Gear.HelmLook..., ItemTpl.Look). Ô trống hoặc mảnh không có trong tủ đồ thì mặc mảnh gốc; tay không thì không cầm gì.
        /// Kit khác không có tủ đồ thì bỏ qua.
        /// </summary>
        public void SyncOutfit(Look l)
        {
            if (wardrobe == null || model == null) return;
            var g = l?.Gear;
            // Trang sức đeo hông: hiệu ứng .3e gắn xương (TrangSucView, thời trang đợt 2 vòng T11), dựng lần đầu người mặc trang sức
            if (orn != null || (g != null && (g.OrnDau != null || g.OrnLung != null || g.OrnChan != null)))
            {
                if (orn == null) orn = TrangSucView.Create(this, model);
                orn.Set(g?.OrnDau, g?.OrnLung, g?.OrnChan);
            }
            // Đang mặc ngoại trang mà chưa có tủ mảnh ngoại trang phần đó: hỏi Jx2Closet (gói tải lúc cần); có tủ thì mặc lại
            if (ttBody != null && g != null)
            {
                if (ttDau == null && g.HelmBase != null)
                {
                    var w = Jx2Closet.GetTt(ttBody, Jx2Closet.TT_DAU);
                    if (w != null) { ttDau = w; outfitLook = null; outfitKey = null; }
                }
                if (ttThan == null && (g.ArmorBase != null || g.PantsBase != null))
                {
                    var w = Jx2Closet.GetTt(ttBody, Jx2Closet.TT_THAN);
                    if (w != null) { ttThan = w; outfitLook = null; outfitKey = null; }
                }
            }
            if (ReferenceEquals(l, outfitLook)) return;
            outfitLook = l;
            string key = g == null ? "" : g.HelmLook + "|" + g.ArmorLook + "|" + g.PantsLook + "|" + g.WeaponLook + "|" + g.Hand;
            if (key == outfitKey) return;
            outfitKey = key;
            Wear(Jx2Wardrobe.HEAD, Pick(wardrobe.Head, g?.HelmLook, g?.HelmBase)); Wear(Jx2Wardrobe.BODY, Pick(wardrobe.Body, g?.ArmorLook, g?.ArmorBase));
            Wear(Jx2Wardrobe.LEG, Pick(wardrobe.Leg, g?.PantsLook, g?.PantsBase));
            var arm = wardrobe.Weapon(g?.WeaponLook); double hand = g?.Hand ?? 0;
            // Tay cầm theo cột "Cầm trên tay" của bảng vũ khí JX2: 0 tay phải, 1 tay trái (cung, đàn), 2 hai tay (song đao, trảo)
            bool l1 = HoldArm(ref armL, Jx2Wardrobe.SOCKET_L, arm != null && hand >= 1 ? arm.L : null, arm?.LTex);
            bool r1 = HoldArm(ref armR, Jx2Wardrobe.SOCKET_R, arm != null && hand != 1 ? arm.R : null, arm?.RTex);
            HoldsWeapon = l1 || r1;
        }

        static readonly Color STEEL = new Color(0.72f, 0.74f, 0.78f);

        /* ---------- Giương cung ---------- */

        /// <summary>Thời gian giương cung lên và hạ cung về theo khe tay (giây); hạ chậm hơn vì động tác còn vươn tay một lúc sau khi đòn xong [Đ]</summary>
        const float BOW_FADE = 0.12f, BOW_FADE_OUT = 0.2f;
        /// <summary>Mức giương cung hiện tại (0 cung theo khe tay trái như JX2, 1 cung dựng đứng hướng theo mũi tên)</summary>
        float bowAim;
        /// <summary>Khe tay phải (tay kéo dây), tìm một lần khi cần</summary>
        Transform sockR; bool sockRTried;

        /// <summary>
        /// Giương cung lúc bắn (chủ dự án 28/12/2026: lúc ra chiêu cung trông như cây gậy dựng đứng). Khe S_HL của JX2 đứng yên so với bàn tay
        /// trái ở mọi động tác cung, Dương Gia của dáng nữ (soát 28/12/2026, lệch 0 độ so với tư thế gốc), còn động tác bắn gốc xoay bàn tay úp
        /// xuống, nên thân cung (trục x của lưới) nằm ngang theo bề ngang người, dây hướng lên: nhìn từ bên hông chỉ thấy cạnh cung. Lúc on (đang
        /// bắn) xoay cung quanh khe tay trái cho thân cung dựng theo chiều đứng của người, mặt cung chứa hướng từ tay kéo dây (S_HR) sang tay cầm
        /// cung (S_HL), dây về phía tay kéo; hòa trộn BOW_FADE giây với hướng theo khe. Gọi mỗi khung sau Animate; tay trái không cầm gì thì bỏ qua [Đ]
        /// </summary>
        public void AimBow(bool on, float dt)
        {
            if (armL == null) return;
            var t = armL.transform;
            bool want = on && armL.gameObject.activeSelf;
            bowAim = Mathf.MoveTowards(bowAim, want ? 1 : 0, dt / (want ? BOW_FADE : BOW_FADE_OUT));
            if (bowAim <= 0) { if (t.localRotation != Quaternion.identity) t.localRotation = Quaternion.identity; return; }
            if (!sockRTried)
            {
                sockRTried = true;
                foreach (var tr in model.GetComponentsInChildren<Transform>(true)) if (tr.name == Jx2Wardrobe.SOCKET_R) { sockR = tr; break; }
            }
            var sl = t.parent;
            // Hướng mũi tên: từ tay kéo dây sang tay cầm cung
            Vector3 d = sockR != null ? sl.position - sockR.position : Vector3.zero;
            float min = 0.12f * Height3 * transform.lossyScale.y / Mathf.Max(1e-4f, baseScale);
            var up = transform.up;
            // Hai tay sát nhau (chưa giương) hay xếp gần theo chiều đứng (không phải thế kéo dây) thì theo hướng mặt
            if (d.sqrMagnitude < min * min || Mathf.Abs(Vector3.Dot(d.normalized, up)) > 0.7f) d = transform.forward;
            d.Normalize();
            var r = up - d * Vector3.Dot(up, d);
            if (r.sqrMagnitude < 1e-6f) r = transform.right;
            r.Normalize();
            // Lưới cung: thân theo +x, dây ở phía +z; vật gắn khe có tỉ lệ z âm nên +z của lưới chỉ ngược trục forward: forward = d thì dây
            // về phía tay kéo, right = r thì thân cung dựng đứng
            var aim = Quaternion.LookRotation(d, Vector3.Cross(d, r));
            t.rotation = Quaternion.Slerp(sl.rotation, aim, bowAim);
        }

        /// <summary>Đặt lưới m (texture t) vào khe socket; m null thì ẩn. Trả true khi khe đang hiện vũ khí</summary>
        bool HoldArm(ref MeshFilter mf, string socket, Mesh m, Texture2D t)
        {
            if (mf == null)
            {
                if (m == null) return false;
                Transform s = null;
                foreach (var tr in model.GetComponentsInChildren<Transform>(true)) if (tr.name == socket) { s = tr; break; }
                if (s == null) return false;
                var go = new GameObject("jx_arm_" + socket) { layer = model.gameObject.layer };
                go.transform.SetParent(s, false);
                // Ma trận khe S_HL, S_HR của JX2 có định thức âm (trục z lật), bộ nhập chỉ giữ phần quay cứng (Jx2.Rigid) nên khe mất phép soi
                // gương. Thân skin không sao vì gương triệt tiêu giữa tư thế gốc và khung động tác, còn lưới tĩnh gắn thẳng vào khe thì lật theo
                // trục z: cung cầm ngược dây (chủ dự án báo 26/12/2026). Trả lại phép soi gương ở đây; Unity tự đảo mặt khi tỉ lệ âm
                go.transform.localScale = new Vector3(1, 1, -1);
                mf = go.AddComponent<MeshFilter>();
                var mr = go.AddComponent<MeshRenderer>();
                mr.sharedMaterial = MakeMat(toon, null, null, go.name);
                mr.shadowCastingMode = ShadowCastingMode.Off; mr.receiveShadows = false;
                mr.lightProbeUsage = LightProbeUsage.Off; mr.reflectionProbeUsage = ReflectionProbeUsage.Off;
            }
            mf.gameObject.SetActive(m != null);
            if (m == null) return false;
            mf.sharedMesh = m;
            var mat = mf.GetComponent<MeshRenderer>().sharedMaterial;
            // Vài vũ khí bậc cao thiếu texture trong dữ liệu đã bung: tô màu thép thay cho màu trắng
            mat.SetTexture("_BaseMap", t); mat.SetColor("_BaseColor", t != null ? Color.white : STEEL);
            return true;
        }

        /// <summary>
        /// Vật liệu đã dựng của mỗi renderer mảnh JX2 (đầu, thân, chân), theo thứ tự submesh: mảnh nhiều tập mặt (vòng T2 của thời trang)
        /// cần một vật liệu cho mỗi submesh; vật liệu thêm là bản sao vật liệu đầu, giữ lại để đổi đồ không phải dựng lại
        /// </summary>
        readonly Dictionary<SkinnedMeshRenderer, List<Material>> wearMats = new Dictionary<SkinnedMeshRenderer, List<Material>>();

        void Wear(string renderer, Jx2Wardrobe.Piece pc)
        {
            if (pc == null || pc.Mesh == null) return;
            foreach (var smr in model.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if (smr.gameObject.name != renderer) continue;
                smr.sharedMesh = pc.Mesh;
                if (!wearMats.TryGetValue(smr, out var pool)) wearMats[smr] = pool = new List<Material>(smr.sharedMaterials);
                pool.RemoveAll(m => m == null);
                if (pool.Count == 0) continue;
                int n = Math.Max(1, pc.Mesh.subMeshCount);
                while (pool.Count < n)
                {
                    var m = new Material(pool[0]) { name = pool[0].name + " " + pool.Count };
                    mats.Add(m); owned.Add(m); pool.Add(m);
                }
                var use = new Material[n];
                for (int k = 0; k < n; k++)
                {
                    use[k] = pool[k];
                    var t = pc.TexAt(k);
                    if (t != null) use[k].SetTexture("_BaseMap", t);
                }
                smr.sharedMaterials = use;
            }
        }

        /// <summary>Kéo bàn chân về đích IK ghi trong clip; clip nướng từ JX2 không có đường cong đích nên phải tắt (bật thì chân co hết về gốc)</summary>
        bool footIk = true;

        /// <summary>Tiền tố vai của động tác gốc JX2 (Jx2Anims.Get)</summary>
        public const string JX = "jx:";
        string[] extraNames; AnimationClip[] extraClips;

        /// <summary>Dáng JX2 của bộ đồ đang mặc (HeroKit.Jx2Body: nam_std, nu_sex); kit khác thì null</summary>
        public string Jx2BodyKey => ttBody;
        /// <summary>
        /// Ẩn, hiện vũ khí cầm tay bằng cách tắt renderer (thú cưỡi đặc biệt có HideWeapon của bảng 0f0d83de; docs/thiet-ke/thu-cuoi.md mục
        /// 12.1), không đổi đồ đang mặc; gọi mỗi khung sau SyncOutfit
        /// </summary>
        public void HideArms(bool hide)
        {
            foreach (var mf in new[] { armL, armR })
            {
                if (mf == null) continue;
                var r = mf.GetComponent<MeshRenderer>(); if (r != null && r.enabled == hide) r.enabled = !hide;
            }
        }
        Renderer[] bodyRs; bool bodyHidden;
        /// <summary>Trang sức đeo hông đang gắn (null khi người chưa từng mặc trang sức)</summary>
        TrangSucView orn;
        /// <summary>
        /// Người vẽ vào ảnh có nền trong suốt (chân dung bảng Nhân vật, Tủ áo): hiệu ứng trang sức đeo hông ghi thêm kênh alpha (shader Jx2Fx
        /// _AddA), để nền máy quay giữ trong suốt mà cánh, quầng ngoài thân vẫn hiện khi UI ghép ảnh
        /// </summary>
        public bool AlphaFx;
        /// <summary>Cả người đang bị ẩn (HideBody); trang sức gắn xương cũng ẩn theo</summary>
        public bool BodyHidden => bodyHidden;
        /// <summary>Ẩn, hiện cả người (thú cưỡi có HideNpc: Diều Bay); con thú cưỡi nằm ngoài lưới người nên vẫn hiện</summary>
        public void HideBody(bool hide)
        {
            if (hide == bodyHidden || model == null) return;
            bodyHidden = hide;
            if (hide || bodyRs == null) bodyRs = model.GetComponentsInChildren<Renderer>(true);
            foreach (var r in bodyRs) if (r != null) r.enabled = !hide;
        }
        /// <summary>
        /// Thêm clip vào đồ thị đang chạy, vai roles[i] (vai đã có thì bỏ): động tác người cưỡi theo thú cưỡi đặc biệt (Jx2MountSet.Rider,
        /// docs/thiet-ke/thu-cuoi.md mục 12) chỉ có sau khi gói của kiểu thú tải xong. Trả số clip đã thêm
        /// </summary>
        public int AddRoles(string[] roles, AnimationClip[] clips)
        {
            if (!graph.IsValid() || roles == null || clips == null) return 0;
            int n0 = inputs.Count, add = 0;
            for (int i = 0; i < roles.Length && i < clips.Length; i++) if (clips[i] != null && roles[i] != null && !roleIndex.ContainsKey(roles[i])) add++;
            if (add == 0) return 0;
            mixer.SetInputCount(n0 + add);
            var w = new float[n0 + add]; System.Array.Copy(weights, w, Mathf.Min(weights.Length, w.Length)); weights = w;
            int k = n0;
            for (int i = 0; i < roles.Length && i < clips.Length; i++)
            {
                if (clips[i] == null || roles[i] == null || roleIndex.ContainsKey(roles[i])) continue;
                var p = AnimationClipPlayable.Create(graph, clips[i]);
                p.SetApplyFootIK(footIk);
                graph.Connect(p, 0, mixer, k); mixer.SetInputWeight(k, 0);
                inputs.Add(p); roleIndex[roles[i]] = k; roleLen[roles[i]] = clips[i].length; k++;
            }
            return add;
        }

        void BuildGraph(AnimationClip[] clips)
        {
            var byName = new Dictionary<string, AnimationClip>();
            foreach (var c in clips) if (c != null && !byName.ContainsKey(Short(c.name))) byName[Short(c.name)] = c;
            var list = new List<(string, AnimationClip)>();
            foreach (var (role, names) in Hero3D.CLIPS)
                foreach (var n in names) if (byName.TryGetValue(n, out var c)) { list.Add((role, c)); break; }
            if (extraNames != null && extraClips != null)
                for (int i = 0; i < extraNames.Length && i < extraClips.Length; i++)
                    if (extraClips[i] != null) list.Add((JX + extraNames[i], extraClips[i]));
            if (list.Count == 0) { Debug.LogWarning("[LacKiem] HeroKit không có clip nào trong bảng CLIPS, nhân vật đứng yên."); return; }

            animator.runtimeAnimatorController = null;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            graph = PlayableGraph.Create(name);
            graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
            var output = AnimationPlayableOutput.Create(graph, name, animator);
            mixer = AnimationMixerPlayable.Create(graph, list.Count);
            for (int i = 0; i < list.Count; i++)
            {
                var (role, clip) = list[i];
                var p = AnimationClipPlayable.Create(graph, clip);
                p.SetApplyFootIK(footIk);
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
            if (hold > 0) { hold -= dt; owed += dt; graph.Evaluate(0); }
            else { graph.Evaluate(dt + owed); owed = 0; }
        }

        /// <summary>Lấy lại từ pool: bỏ hòa trộn cũ (khung sau vào thẳng động tác mới), bỏ hit-stop</summary>
        public void ResetMotion()
        {
            hold = owed = 0;
            if (!graph.IsValid()) return;
            for (int i = 0; i < weights.Length; i++) { weights[i] = 0; mixer.SetInputWeight(i, 0); }
            cur = -1; hold = owed = 0;
        }

        /* ---------- Đặt, màu ---------- */

        /// <summary>Đặt gốc ở điểm sim pos, quay yaw độ quanh trục đứng, xếp với sprite theo x + y</summary>
        public void Place(Vector2 pos, float yaw)
        {
            var w = Iso.W(pos.x, pos.y); w.z = Iso.Depth(pos.x, pos.y);
            transform.position = w;
            transform.rotation = Iso.Tilt * Quaternion.AngleAxis(yaw, Vector3.up);
            sorting.sortingOrder = Iso.Order(pos.x, pos.y, 1);
        }

        /// <summary>Phóng người theo cỡ k (1 là cao như lúc dựng)</summary>
        public void SetSize(float k)
        {
            if (Mathf.Abs(k - sizeNow) < 1e-4f) return;
            sizeNow = k; transform.localScale = Vector3.one * (baseScale * k);
        }

        public void SetRim(Color c, float k)
        {
            foreach (var m in mats) { m.SetColor("_RimColor", c); m.SetFloat("_RimStrength", k); }
        }

        /// <summary>Lóe trắng khi trúng đòn (0 đến 1); chỉ ghi vật liệu khi giá trị đổi</summary>
        public void SetFlash(float v)
        {
            if (v == flashShown) return;
            flashShown = v; foreach (var m in mats) m.SetFloat("_Flash", v);
        }

        float shimmerShown = -1;

        /// <summary>Lấp lánh của boss, tinh anh (LacKiemToon _Shimmer; 0 tắt); gồm cả áo hanfu, đồ đeo</summary>
        public void SetShimmer(float v)
        {
            if (v == shimmerShown) return;
            shimmerShown = v; foreach (var m in mats) m.SetFloat("_Shimmer", v);
        }

        /// <summary>Thêm vật liệu toon của đồ gắn ngoài (CrowdProps) để lóe trắng, viền sáng, lấp lánh chạy cùng thân; model hủy thì hủy theo</summary>
        public void AddMat(Material m)
        {
            if (m == null) return;
            mats.Add(m); owned.Add(m);
        }

        /// <summary>Nhuộm da: nhân màu gốc của vật liệu thân với tint (trắng là da thường). Vùng áo tô màu đỉnh không đổi</summary>
        public void SetSkin(Color tint)
        {
            tint.a = 1;
            for (int i = 0; i < skinMats.Count; i++) skinMats[i].SetColor("_BaseColor", skinBase[i] * tint);
        }

        /// <summary>Màu dải tối của mọi vật liệu (LacKiemToon _ShadeColor); hồn ma dùng màu lạnh, người thường dùng SHADE</summary>
        public static readonly Color SHADE = new Color(0.64f, 0.6f, 0.72f, 1);
        Color shadeShown = SHADE;

        public void SetShade(Color c)
        {
            if (c == shadeShown) return;
            shadeShown = c; foreach (var m in mats) m.SetColor("_ShadeColor", c);
        }

        /// <summary>Màu tóc, lông mày (nhân với texture xám của tóc Quaternius)</summary>
        public void SetHair(Color c)
        {
            foreach (var m in hairMats) m.SetColor("_BaseColor", c);
        }

        /// <summary>Đã đóng băng thành lưới tĩnh (Freeze): không gọi Animate nữa</summary>
        public bool Frozen { get; private set; }
        /// <summary>
        /// Đóng băng tư thế đang có (chủ sạp ủy thác ngồi bán như NPC cửa hàng, chủ dự án 24/12/2026: chợ ủy thác 36 người dựng đủ model như
        /// người chơi làm bản web tụt còn 16 khung/giây): mỗi SkinnedMeshRenderer đang hiện nướng thành lưới tĩnh (MeshRenderer cùng vật liệu,
        /// đặt dưới chính transform đó nên giữ đúng chỗ, đúng tỉ lệ), tắt skinning, tắt Hanfu, GearVisual. Animator và đồ thị động tác giữ
        /// nguyên (đồ thị chạy tay, không gọi Animate là không tính) để xương không về tư thế gốc, đồ gắn xương đứng yên chỗ cũ
        /// </summary>
        public void Freeze()
        {
            if (Frozen || model == null) return;
            Frozen = true;
            foreach (var smr in model.GetComponentsInChildren<SkinnedMeshRenderer>(false))
            {
                if (!smr.enabled || smr.sharedMesh == null) continue;
                var m = new Mesh { name = smr.sharedMesh.name + "_tinh" }; smr.BakeMesh(m); owned.Add(m);
                var go = new GameObject(smr.gameObject.name + "_tinh") { layer = smr.gameObject.layer };
                go.transform.SetParent(smr.transform, false);
                go.AddComponent<MeshFilter>().sharedMesh = m;
                var mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterials = smr.sharedMaterials;
                mr.shadowCastingMode = smr.shadowCastingMode; mr.receiveShadows = smr.receiveShadows;
                smr.enabled = false;
            }
            if (Hanfu != null) Hanfu.enabled = false;
            if (Gear != null) Gear.enabled = false;
        }

        void OnDestroy()
        {
            if (graph.IsValid()) graph.Destroy();
            foreach (var o in owned) if (o != null) Destroy(o);
        }
    }
}
