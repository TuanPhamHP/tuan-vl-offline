using System;
using System.Collections.Generic;
using LacKiem.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Hình trang bị trên nhân vật 3D (docs/thiet-ke/giao-dien/trang-bi.md mục 4, nhan-vat-3d.md mục 2): nón, giày, ngọc bội, nhẫn.
    /// Mặc thì hiện, tháo thì mất; hình theo ô và gearTier (Look.Gear), viền và điểm nhấn màu phẩm chất (Theme.Q), thân món theo màu tranh.
    /// Một lưới skin vào xương thân Quaternius như Hanfu, một vật liệu LacKiemToon hai mặt, màu đỉnh (_Outfit = 1).
    /// Đo đầu, bàn chân, cổ chân, eo, ngón tay ở tư thế gốc lúc dựng; chỉ dựng lại lưới khi bộ (ô, bậc, phẩm chất) đổi.
    /// Đuôi khăn và ngọc bội lắc bằng xương lò xo riêng (LateUpdate sau Hero3D, như Hanfu). Áo do Hanfu lo, vũ khí do FlyingWeapon.
    /// </summary>
    [DefaultExecutionOrder(1001)]
    public sealed class GearVisual : MonoBehaviour
    {
        /* ---------- Màu theo tranh đồ (sRGB) ---------- */

        // Nón: bậc 1 khăn buộc trán vải kaki (t1_helm), bậc 2 khăn chàm (giữ chỗ), bậc 3+ phát quan kim loại (giữ chỗ)
        static readonly string[] HELM_CLOTH = { "#b49a6e", "#b49a6e", "#3e4a66", "#2c2f37", "#262a33", "#3e6e62" };
        static readonly string[] HELM_DARK = { "#8f7752", "#8f7752", "#2c3549", "#1d2026", "#1a1d24", "#2b4f46" };
        static readonly string[] CROWN = { "#8d939c", "#8d939c", "#8d939c", "#8d939c", "#c9a85a", "#e8ecef" };
        // Giày: bậc 1 hài vải nâu đế khâu tết, dây buộc trắng (t1_boots); bậc 2+ ủng cổ cao (giữ chỗ, màu theo bậc áo)
        static readonly string[] BOOT = { "#5a3d2b", "#5a3d2b", "#4a3a2c", "#2e2f36", "#3a4660", "#e8ece8" };
        static readonly string[] SOLE = { "#b59a72", "#b59a72", "#2b2622", "#1c1d22", "#1f232c", "#9aa6bd" };
        static readonly string[] STRAP = { "#e8e2d6", "#e8e2d6", "#8a7356", "#8d939c", "#c9a85a", "#5f9c86" };
        // Ngọc bội đá cuội (t1_pendant), nhẫn đồng (t1_ring)
        // Bao Tay (vo-tong.md mục 6.3, 6.4): thân, viền, giáp mu tay theo gearTier 1 tới 5 (tranh t2, t3, t4, t6, t7); linh mạch cam từ bậc 4
        static readonly string[] GA_BODY = { "#6b4a2e", "#6b4a2e", "#7a2e22", "#4d7fa8", "#2f8a6a", "#8c1f1c" };
        static readonly string[] GA_TRIM = { "#b9a27a", "#b9a27a", "#b0803c", "#eef2f5", "#d9b04a", "#e0b23e" };
        static readonly string[] GA_PLATE = { "#5c6068", "#5c6068", "#b0803c", "#c9d2da", "#d9b04a", "#e0b23e" };
        const string VEIN = "#ff9b3a";
        const string CORD = "#6b4a2e", BEAD = "#8a5a35", JADE = "#7d8f78", TASSEL = "#9a3a2e", BRONZE = "#8a6a3e";

        public Material Mat { get; private set; }

        Transform model;
        Animator an;
        SkinnedMeshRenderer smr;
        Mesh mesh;
        readonly List<UnityEngine.Object> owned = new List<UnityEngine.Object>();
        readonly List<Transform> extra = new List<Transform>();
        Look look;
        int built = -1;

        // ---- Tư thế gốc (không gian model) ----
        Vector3 up, right, fwd;
        float H0;
        // Đầu: tâm và bán kính vòng trán, đỉnh đầu
        Vector3 pHead, bandC; float bandRx, bandRz, hTop;
        // Chân [0 trái, 1 phải]: khung bàn chân, cổ chân
        readonly Foot[] feet = new Foot[2];
        // Eo: chỗ treo ngọc bội (bên trái, hơi ra trước), hướng ra ngoài
        Vector3 hangP, hangOut;
        // Nhẫn: tâm, trục ngón, bán kính ngón, hướng mu bàn tay
        Vector3 ringP, ringAx, ringTop; float ringR;

        // Tay [0 trái, 1 phải] cho Bao Tay: null khi thân thiếu xương cẳng tay hoặc bàn tay
        readonly Arm[] arms = new Arm[2];
        sealed class Arm
        {
            public Vector3 Elbow, Wrist, Ax, Top, Side, PalmC; public float Len, RMid, RWrist, PalmL, PalmW, PalmT;
            public int BLower, BHand;
            public readonly List<Seg> Segs = new List<Seg>();
            public readonly List<Vector3> Knuckles = new List<Vector3>();
        }
        struct Seg { public Vector3 A, B; public float R; public int Bone; }

        sealed class Foot
        {
            public Vector3 Ankle; public float F0, F1, Rc, HalfW, Y0, Fh, FToe, LegR, KneeH; public bool HasToe;
            public int BFoot, BToe, BLeg;
            public List<Vector3> Leg;
            public Vector3 LegA, LegB;
        }

        // ---- Xương của lưới trang bị ----
        const int B_HEAD = 0, B_HIPS = 1, B_FINGER = 2, B_SP_TAIL_L = 3, B_SP_TAIL_R = 4, B_SP_PEND = 5;
        readonly List<Transform> boneList = new List<Transform>();
        readonly List<Matrix4x4> bindList = new List<Matrix4x4>();
        readonly Dictionary<HumanBodyBones, Matrix4x4> rest = new Dictionary<HumanBodyBones, Matrix4x4>();

        // ---- Lưới đang dựng ----
        readonly List<Vector3> V = new List<Vector3>();
        readonly List<Color32> C = new List<Color32>();
        readonly List<Vector4> U = new List<Vector4>();
        readonly List<Vector2> U0 = new List<Vector2>();
        readonly List<BoneWeight> W = new List<BoneWeight>();
        readonly List<int> T = new List<int>();

        /// <summary>Dựng cho thân Quaternius; gọi lúc model còn ở tư thế gốc (trước PlayableGraph). Thiếu xương chính thì trả null</summary>
        public static GearVisual Create(Transform model, Animator an, Shader shader, string bodyName)
        {
            if (an == null || !an.isHuman || shader == null || string.IsNullOrEmpty(bodyName)) return null;
            SkinnedMeshRenderer body = null;
            foreach (var s in model.GetComponentsInChildren<SkinnedMeshRenderer>(false)) if (s.gameObject.name == bodyName) { body = s; break; }
            if (body == null || body.sharedMesh == null || !body.sharedMesh.isReadable) return null;
            var g = model.gameObject.AddComponent<GearVisual>();
            if (g.Init(model, an, body, shader)) return g;
            Destroy(g);
            return null;
        }

        Vector3 P(HumanBodyBones b) => rest[b].MultiplyPoint3x4(Vector3.zero);
        /// <summary>Nút khăn sau gáy (đai khăn thấp dần ra sau 0,014 H0)</summary>
        Vector3 Knot => bandC - fwd * (bandRz + 0.012f * H0) - up * 0.012f * H0;
        float H(Vector3 p) => Vector3.Dot(p, up);

        bool Init(Transform model, Animator an, SkinnedMeshRenderer body, Shader shader)
        {
            this.model = model; this.an = an;
            for (int b = 0; b < (int)HumanBodyBones.LastBone; b++)
            {
                var t = an.GetBoneTransform((HumanBodyBones)b);
                if (t != null) rest[(HumanBodyBones)b] = model.worldToLocalMatrix * t.localToWorldMatrix;
            }
            foreach (var need in new[] { HumanBodyBones.Hips, HumanBodyBones.Spine, HumanBodyBones.Head, HumanBodyBones.LeftUpperArm,
                HumanBodyBones.RightUpperArm, HumanBodyBones.RightLowerArm, HumanBodyBones.RightHand, HumanBodyBones.LeftLowerLeg,
                HumanBodyBones.RightLowerLeg, HumanBodyBones.LeftFoot, HumanBodyBones.RightFoot })
                if (!rest.ContainsKey(need)) return false;

            var pHips = P(HumanBodyBones.Hips); pHead = P(HumanBodyBones.Head);
            up = (pHead - pHips).normalized;
            right = P(HumanBodyBones.RightUpperArm) - P(HumanBodyBones.LeftUpperArm); right = (right - up * Vector3.Dot(right, up)).normalized;
            fwd = Vector3.Cross(right, up);

            // Đo: đỉnh theo vai trò xương trội, tóc tính vào đầu
            var human = new Dictionary<Transform, HumanBodyBones>();
            for (int b = 0; b < (int)HumanBodyBones.LastBone; b++)
            {
                var t = an.GetBoneTransform((HumanBodyBones)b);
                if (t != null && !human.ContainsKey(t)) human[t] = (HumanBodyBones)b;
            }
            var pts = new Dictionary<HumanBodyBones, List<Vector3>>();
            float top = float.MinValue, bot = float.MaxValue;
            foreach (var s in model.GetComponentsInChildren<SkinnedMeshRenderer>(false))
            {
                bool hair = s.gameObject.name.StartsWith("Hair_", StringComparison.Ordinal);
                if (s != body && !hair) continue;
                if (s.sharedMesh == null || !s.sharedMesh.isReadable) continue;
                var baked = new Mesh(); s.BakeMesh(baked);
                var bv = baked.vertices; Destroy(baked);
                var toModel = model.worldToLocalMatrix * s.transform.localToWorldMatrix;
                var bw = s.sharedMesh.boneWeights; var bones = s.bones;
                var role = new HumanBodyBones[bones.Length];
                for (int i = 0; i < bones.Length; i++)
                {
                    role[i] = HumanBodyBones.LastBone;
                    for (var t = bones[i]; t != null; t = t.parent) if (human.TryGetValue(t, out var hb)) { role[i] = hb; break; }
                }
                for (int i = 0; i < bv.Length; i++)
                {
                    var p = toModel.MultiplyPoint3x4(bv[i]);
                    var r = HumanBodyBones.Head;
                    if (!hair)
                    {
                        if (bw.Length != bv.Length) break;
                        var w = bw[i]; int bi = w.boneIndex0; float wm = w.weight0;
                        if (w.weight1 > wm) { bi = w.boneIndex1; wm = w.weight1; }
                        if (w.weight2 > wm) { bi = w.boneIndex2; wm = w.weight2; }
                        if (w.weight3 > wm) bi = w.boneIndex3;
                        r = bi >= 0 && bi < role.Length ? role[bi] : HumanBodyBones.LastBone;
                        float hv = H(p); if (hv > top) top = hv; if (hv < bot) bot = hv;
                    }
                    if (!pts.TryGetValue(r, out var list)) pts[r] = list = new List<Vector3>();
                    list.Add(p);
                }
            }
            // Tóc gắn cứng vào xương (MeshRenderer) cũng tính vào đầu
            foreach (var mf in model.GetComponentsInChildren<MeshFilter>(false))
            {
                if (!mf.gameObject.name.StartsWith("Hair_", StringComparison.Ordinal) || mf.sharedMesh == null || !mf.sharedMesh.isReadable) continue;
                var toModel = model.worldToLocalMatrix * mf.transform.localToWorldMatrix;
                if (!pts.TryGetValue(HumanBodyBones.Head, out var list)) pts[HumanBodyBones.Head] = list = new List<Vector3>();
                foreach (var v in mf.sharedMesh.vertices) list.Add(toModel.MultiplyPoint3x4(v));
            }
            if (top <= bot) return false;
            H0 = Mathf.Max(0.1f, top - bot);
            List<Vector3> Pts(HumanBodyBones r) => pts.TryGetValue(r, out var l) ? l : null;

            MeasureHead(Pts(HumanBodyBones.Head));
            var pSpine = P(HumanBodyBones.Spine);
            MeasureWaist(pHips, pSpine, Pts(HumanBodyBones.Hips), Pts(HumanBodyBones.Spine));

            // Xương: đầu, hông, ngón đeo nhẫn, ba lò xo (hai đuôi khăn, ngọc bội)
            AddBone(HumanBodyBones.Head); AddBone(HumanBodyBones.Hips);
            var fb = MeasureRing(Pts);
            AddBone(fb);
            var tailDir = new[] { (-up * 0.85f - fwd * 0.45f - right * 0.28f).normalized, (-up * 0.85f - fwd * 0.45f + right * 0.28f).normalized };
            var knot = Knot;
            for (int k = 0; k < 2; k++)
                AddSpring(HumanBodyBones.Head, knot, knot + tailDir[k] * 0.15f * H0, 0.1f, 0.18f, 0.45f, 55);
            // ngọc bội treo hơi chếch ra ngoài theo vạt áo loe
            AddSpring(HumanBodyBones.Hips, hangP, hangP + (-up + hangOut * 0.3f).normalized * 0.15f * H0, 0.08f, 0.16f, 0.5f, 40);

            for (int s = 0; s < 2; s++)
            {
                bool L = s == 0;
                var f = feet[s] = new Foot();
                var fbone = L ? HumanBodyBones.LeftFoot : HumanBodyBones.RightFoot;
                var tbone = L ? HumanBodyBones.LeftToes : HumanBodyBones.RightToes;
                var lbone = L ? HumanBodyBones.LeftLowerLeg : HumanBodyBones.RightLowerLeg;
                f.BFoot = AddBone(fbone); f.HasToe = rest.ContainsKey(tbone); f.BToe = f.HasToe ? AddBone(tbone) : f.BFoot; f.BLeg = AddBone(lbone);
                var fp = new List<Vector3>();
                if (Pts(fbone) != null) fp.AddRange(Pts(fbone));
                if (Pts(tbone) != null) fp.AddRange(Pts(tbone));
                MeasureFoot(f, P(fbone), f.HasToe ? P(tbone) : P(fbone) + fwd * 0.06f * H0, fp);
                f.LegA = P(lbone); f.LegB = P(fbone); f.Leg = Pts(lbone); f.KneeH = H(f.LegA);
                f.LegR = LegRadius(f, H(f.Ankle) + 0.02f * H0, 0.045f * H0);
            }

            for (int s = 0; s < 2; s++) arms[s] = MeasureArm(s == 0, Pts);

            Mat = new Material(shader) { name = "toon trang bi" }; Quality.Toon(Mat);
            Mat.SetFloat("_Outfit", 1); Mat.SetFloat("_Cull", 0);
            Mat.SetColor("_GlowColor", Color.white); Mat.SetFloat("_Glow", 1);
            Mat.SetFloat("_OutlineWidth", 0.0035f);
            owned.Add(Mat);

            var go = new GameObject("trang-bi");
            go.transform.SetParent(model, false);
            smr = go.AddComponent<SkinnedMeshRenderer>();
            smr.sharedMaterial = Mat;
            smr.shadowCastingMode = ShadowCastingMode.Off; smr.receiveShadows = false;
            smr.lightProbeUsage = LightProbeUsage.Off; smr.reflectionProbeUsage = ReflectionProbeUsage.Off;
            smr.updateWhenOffscreen = true;
            smr.bones = boneList.ToArray();
            smr.rootBone = an.GetBoneTransform(HumanBodyBones.Hips);
            smr.enabled = false;
            return true;
        }

        int AddBone(HumanBodyBones b)
        {
            var t = an.GetBoneTransform(b);
            int i = boneList.IndexOf(t);
            if (i >= 0) return i;
            boneList.Add(t); bindList.Add(rest[b].inverse);
            return boneList.Count - 1;
        }

        /* ---------- Đo ---------- */

        /// <summary>Vòng trán: cao 60% từ xương đầu tới đỉnh tóc, bán kính elip theo đỉnh đầu, tóc quanh độ cao đó</summary>
        void MeasureHead(List<Vector3> head)
        {
            float h0 = H(pHead); hTop = h0 + 0.13f * H0;
            if (head != null) { hTop = float.MinValue; foreach (var p in head) hTop = Mathf.Max(hTop, H(p)); }
            float hb = h0 + 0.6f * (hTop - h0), tol = 0.02f * H0;
            float r0 = float.MaxValue, r1 = float.MinValue, f0 = float.MaxValue, f1 = float.MinValue;
            if (head != null)
                foreach (var p in head)
                {
                    if (Mathf.Abs(H(p) - hb) > tol) continue;
                    var d = p - pHead; float r = Vector3.Dot(d, right), f = Vector3.Dot(d, fwd);
                    r0 = Mathf.Min(r0, r); r1 = Mathf.Max(r1, r); f0 = Mathf.Min(f0, f); f1 = Mathf.Max(f1, f);
                }
            if (r1 - r0 < 0.03f * H0 || f1 - f0 < 0.03f * H0) { r0 = f0 = -0.06f * H0; r1 = f1 = 0.06f * H0; }
            bandC = pHead + up * (hb - h0) + right * (r0 + r1) * 0.5f + fwd * (f0 + f1) * 0.5f;
            bandRx = (r1 - r0) * 0.5f; bandRz = (f1 - f0) * 0.5f;
        }

        /// <summary>Chỗ treo ngọc bội: ngang đai lưng (60% từ hông tới Spine), bên trái hơi ra trước, ngoài mép áo</summary>
        void MeasureWaist(Vector3 pHips, Vector3 pSpine, List<Vector3> a, List<Vector3> b)
        {
            float hb = Mathf.Lerp(H(pHips), H(pSpine), 0.6f), tol = 0.025f * H0;
            var axis = Vector3.Lerp(pHips, pSpine, 0.6f);
            hangOut = (-right * 0.8f + fwd * 0.6f).normalized;
            float ext = 0.1f * H0; bool any = false;
            void Scan(List<Vector3> l)
            {
                if (l == null) return;
                foreach (var p in l)
                {
                    if (Mathf.Abs(H(p) - hb) > tol) continue;
                    float e = Vector3.Dot(p - axis, hangOut);
                    if (!any || e > ext) { ext = e; any = true; }
                }
            }
            Scan(a); Scan(b);
            hangP = axis + up * (hb - H(axis)) + hangOut * (ext + 0.04f * H0) - up * 0.01f * H0;
        }

        /// <summary>Nhẫn ở đốt đầu ngón áp út (thiếu thì ngón giữa, ngón trỏ, rồi bàn tay); trả xương gắn nhẫn</summary>
        HumanBodyBones MeasureRing(Func<HumanBodyBones, List<Vector3>> pts)
        {
            var pairs = new[] { (HumanBodyBones.RightRingProximal, HumanBodyBones.RightRingIntermediate),
                (HumanBodyBones.RightMiddleProximal, HumanBodyBones.RightMiddleIntermediate),
                (HumanBodyBones.RightIndexProximal, HumanBodyBones.RightIndexIntermediate) };
            var hand = P(HumanBodyBones.RightHand);
            foreach (var (a, b) in pairs)
            {
                if (!rest.ContainsKey(a) || !rest.ContainsKey(b)) continue;
                Vector3 pa = P(a), pb = P(b); var d = pb - pa; float len = d.magnitude;
                if (len < 1e-4f) continue;
                ringAx = d / len; ringP = pa + d * 0.4f;
                ringR = 0.008f * H0;
                var l = pts(a);
                if (l != null)
                {
                    float m = 0; int n = 0;
                    foreach (var p in l)
                    {
                        var q = p - ringP; float along = Vector3.Dot(q, ringAx);
                        if (Mathf.Abs(along) > len * 0.25f) continue;
                        m = Mathf.Max(m, (q - ringAx * along).magnitude); n++;
                    }
                    if (n > 4) ringR = Mathf.Clamp(m, 0.004f * H0, 0.014f * H0);
                }
                ringTop = RingTop(hand);
                return a;
            }
            var arm = hand - P(HumanBodyBones.RightLowerArm);
            ringAx = arm.normalized; ringP = hand + ringAx * 0.06f * H0; ringR = 0.012f * H0;
            ringTop = RingTop(hand);
            return HumanBodyBones.RightHand;
        }

        /// <summary>Hướng mu bàn tay: vuông góc trục ngón, gần hướng lên của tư thế gốc (tư thế T: lòng bàn tay úp)</summary>
        Vector3 RingTop(Vector3 hand)
        {
            var t = up - ringAx * Vector3.Dot(up, ringAx);
            return t.sqrMagnitude > 1e-6f ? t.normalized : fwd;
        }

        /// <summary>
        /// Cẳng tay và bàn tay cho Bao Tay: trục khuỷu → cổ tay, mu bàn tay hướng lên (tư thế T), bán kính cẳng tay, khung lòng bàn tay,
        /// các đốt ngón (mỗi đốt một ống theo xương của nó). Thân không có xương ngón thì Segs trống, Bao Tay dựng một nắm bọc liền.
        /// </summary>
        Arm MeasureArm(bool L, Func<HumanBodyBones, List<Vector3>> pts)
        {
            var bl = L ? HumanBodyBones.LeftLowerArm : HumanBodyBones.RightLowerArm; var bh = L ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand;
            if (!rest.ContainsKey(bl) || !rest.ContainsKey(bh)) return null;
            var a = new Arm { Elbow = P(bl), Wrist = P(bh) };
            var d = a.Wrist - a.Elbow; a.Len = d.magnitude; if (a.Len < 1e-4f) return null;
            a.Ax = d / a.Len;
            var t = up - a.Ax * Vector3.Dot(up, a.Ax); a.Top = t.sqrMagnitude > 1e-6f ? t.normalized : fwd;
            a.Side = Vector3.Cross(a.Ax, a.Top).normalized;
            a.BLower = AddBone(bl); a.BHand = AddBone(bh);

            a.RMid = 0.03f * H0; a.RWrist = 0.022f * H0;
            var fl = pts(bl);
            if (fl != null)
            {
                float m0 = 0, m1 = 0; int n0 = 0, n1 = 0;
                foreach (var p in fl)
                {
                    var q = p - a.Elbow; float al = Vector3.Dot(q, a.Ax), k = al / a.Len, r = (q - a.Ax * al).magnitude;
                    if (k > 0.4f && k < 0.65f) { m0 = Mathf.Max(m0, r); n0++; }
                    else if (k > 0.8f && k < 1) { m1 = Mathf.Max(m1, r); n1++; }
                }
                if (n0 > 4) a.RMid = Mathf.Clamp(m0, 0.018f * H0, 0.045f * H0);
                if (n1 > 4) a.RWrist = Mathf.Clamp(m1, 0.014f * H0, 0.036f * H0);
            }

            // Lòng bàn tay: đỉnh theo xương bàn tay (đỉnh ngón đã về xương ngón)
            float a0 = 0, a1 = 0.05f * H0, s0 = -0.022f * H0, s1 = 0.022f * H0, t0 = -0.01f * H0, t1 = 0.01f * H0;
            var hl = pts(bh);
            if (hl != null && hl.Count > 10)
            {
                a0 = s0 = t0 = float.MaxValue; a1 = s1 = t1 = float.MinValue;
                foreach (var p in hl)
                {
                    var q = p - a.Wrist; float x = Vector3.Dot(q, a.Ax), y = Vector3.Dot(q, a.Side), z = Vector3.Dot(q, a.Top);
                    a0 = Mathf.Min(a0, x); a1 = Mathf.Max(a1, x); s0 = Mathf.Min(s0, y); s1 = Mathf.Max(s1, y); t0 = Mathf.Min(t0, z); t1 = Mathf.Max(t1, z);
                }
                a0 = Mathf.Max(a0, 0);
            }
            a.PalmL = Mathf.Clamp(a1 - a0, 0.03f * H0, 0.09f * H0); a.PalmW = Mathf.Clamp(s1 - s0, 0.03f * H0, 0.08f * H0); a.PalmT = Mathf.Clamp(t1 - t0, 0.014f * H0, 0.04f * H0);
            a.PalmC = a.Wrist + a.Ax * (a0 + a.PalmL * 0.5f) + a.Side * (s0 + s1) * 0.5f + a.Top * (t0 + t1) * 0.5f;

            int o = L ? 0 : (int)HumanBodyBones.RightThumbProximal - (int)HumanBodyBones.LeftThumbProximal;
            for (int f = 0; f < 5; f++)
            {
                var b0 = (HumanBodyBones)((int)HumanBodyBones.LeftThumbProximal + f * 3 + o);
                float fr = (ringR > 0 ? ringR : 0.008f * H0) * (f == 0 ? 1.35f : 1.2f) + 0.0015f * H0;
                Vector3 prev = default; bool has = false;
                for (int j = 0; j < 3; j++)
                {
                    var b = b0 + j; if (!rest.ContainsKey(b)) break;
                    var pa = P(b); Vector3 pb;
                    if (j < 2 && rest.ContainsKey(b + 1)) pb = P(b + 1);
                    else if (has) pb = pa + (pa - prev) * 0.8f;
                    else pb = pa + a.Ax * 0.02f * H0;
                    if (j == 0 && f > 0) a.Knuckles.Add(pa);
                    a.Segs.Add(new Seg { A = pa, B = pb, R = fr * (1 - 0.06f * j), Bone = AddBone(b) });
                    prev = pa; has = true;
                }
            }
            return a;
        }

        void MeasureFoot(Foot f, Vector3 ankle, Vector3 toe, List<Vector3> pts)
        {
            f.Ankle = ankle;
            float F0 = float.MaxValue, F1 = float.MinValue, R0 = float.MaxValue, R1 = float.MinValue, Y0 = float.MaxValue;
            foreach (var p in pts)
            {
                var d = p - ankle; float a = Vector3.Dot(d, fwd), r = Vector3.Dot(d, right), y = H(p);
                F0 = Mathf.Min(F0, a); F1 = Mathf.Max(F1, a); R0 = Mathf.Min(R0, r); R1 = Mathf.Max(R1, r); Y0 = Mathf.Min(Y0, y);
            }
            if (pts.Count < 10 || F1 - F0 < 0.05f * H0)
            {
                F0 = -0.035f * H0; F1 = Mathf.Max(0.1f * H0, Vector3.Dot(toe - ankle, fwd) + 0.04f * H0);
                R0 = -0.03f * H0; R1 = 0.03f * H0; Y0 = H(ankle) - 0.05f * H0;
            }
            f.F0 = F0; f.F1 = F1; f.Rc = (R0 + R1) * 0.5f; f.HalfW = (R1 - R0) * 0.5f; f.Y0 = Y0;
            f.Fh = Mathf.Max(0.02f * H0, H(ankle) - Y0);
            f.FToe = Vector3.Dot(toe - ankle, fwd);
        }

        /// <summary>Bán kính ống chân ở độ cao h (đo theo trục gối → cổ chân), không có đỉnh thì trả fallback</summary>
        float LegRadius(Foot f, float h, float fallback)
        {
            if (f.Leg == null) return fallback;
            var axis = LegAxis(f, h); float m = 0; int n = 0;
            foreach (var p in f.Leg)
            {
                if (Mathf.Abs(H(p) - h) > 0.012f * H0) continue;
                var d = p - axis; d -= up * Vector3.Dot(d, up);
                m = Mathf.Max(m, d.magnitude); n++;
            }
            return n > 4 ? m : fallback;
        }

        Vector3 LegAxis(Foot f, float h)
        {
            float k = Mathf.Clamp01((h - H(f.LegB)) / Mathf.Max(1e-4f, H(f.LegA) - H(f.LegB)));
            var a = Vector3.Lerp(f.LegB, f.LegA, k);
            return a + up * (h - H(a));
        }

        /* ---------- Đồng bộ theo Look ---------- */

        /// <summary>Gọi mỗi khung được: so tham chiếu Look, rồi so bộ (ô, bậc, phẩm chất); chỉ dựng lại lưới khi bộ đổi</summary>
        public void Sync(Look l)
        {
            if (ReferenceEquals(l, look)) return;
            look = l;
            var g = l?.Gear;
            int ht = Tier(g?.Helm), hq = Q(g?.Helm), bt = Tier(g?.Boots), bq = Q(g?.Boots);
            int pq = g?.Pendant != null ? Mathf.Clamp((int)g.Pendant.Value, 0, 4) : -1, rq = g?.Ring != null ? Mathf.Clamp((int)g.Ring.Value, 0, 4) : -1;
            int gt = Tier(g?.Hands), gq = Q(g?.Hands);
            int key = ((((((ht * 8 + hq) * 8 + bt) * 8 + bq) * 8 + pq + 1) * 8 + rq + 1) * 8 + gt) * 8 + gq;
            if (key == built) return;
            built = key;
            Build(ht, hq, bt, bq, pq, rq, gt, gq);
        }

        static int Tier(double[] v) => v != null && v.Length > 0 ? Mathf.Clamp((int)v[0], 1, 5) : 0;
        static int Q(double[] v) => v != null && v.Length > 1 ? Mathf.Clamp((int)v[1], 0, 4) : 0;

        void Build(int ht, int hq, int bt, int bq, int pq, int rq, int gt, int gq)
        {
            V.Clear(); C.Clear(); U.Clear(); U0.Clear(); W.Clear(); T.Clear();
            springs[0].On = springs[1].On = springs[2].On = false;
            if (ht > 0) Helm(ht, hq);
            if (bt > 0) for (int s = 0; s < 2; s++) Boot(feet[s], bt, bq);
            if (pq >= 0) Pendant(pq);
            if (rq >= 0) Ring(rq);
            if (gt > 0) for (int s = 0; s < 2; s++) if (arms[s] != null) Gauntlet(arms[s], gt, gq);
            smr.enabled = V.Count > 0;
            if (V.Count == 0) return;
            if (mesh == null) { mesh = new Mesh { name = "trang-bi" }; owned.Add(mesh); }
            mesh.Clear();
            mesh.SetVertices(V); mesh.SetColors(C); mesh.SetUVs(0, U0); mesh.SetUVs(1, U); mesh.SetTriangles(T, 0);
            mesh.boneWeights = W.ToArray();
            mesh.bindposes = bindList.ToArray();
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            smr.sharedMesh = null; smr.sharedMesh = mesh;
            first = true;
        }

        /* ---------- Từng món ---------- */

        /// <summary>
        /// Nón. Bậc 1, 2: khăn buộc trán (vải theo tranh, bậc 2 khăn chàm giữ chỗ), nút sau gáy, hai đuôi khăn lắc lò xo.
        /// Bậc 3+: phát quan giữ chỗ (đai mảnh, quan kim loại sau đỉnh đầu, trâm ngang, hạt màu phẩm chất). Mép đai màu phẩm chất.
        /// </summary>
        void Helm(int tier, int q)
        {
            var cloth = Col(HELM_CLOTH[tier]); var dark = Col(HELM_DARK[tier]); var trim = Mix(HELM_DARK[tier], q);
            var wHead = B1(B_HEAD);
            bool crown = tier >= 3;
            float bh = (crown ? 0.018f : 0.034f) * H0, e = 0.006f * H0, drop = 0.014f * H0;
            // Đai: 6 hàng (mép, mép, vải, vải, mép, mép), trước cao sau thấp
            float[] ys = { -0.5f, -0.36f, -0.36f, 0.36f, 0.36f, 0.5f }, bulge = { 0, 0.4f, 0.4f, 0.4f, 0.4f, 0 };
            const int N = 28; int start = V.Count;
            for (int row = 0; row < ys.Length; row++)
            {
                var col = row == 0 || row == 1 || row == 4 || row == 5 ? trim : cloth;
                for (int j = 0; j < N; j++)
                {
                    float th = j * Mathf.PI * 2 / N, s = Mathf.Sin(th), c = Mathf.Cos(th);
                    float ex = e + bulge[row] * 0.004f * H0;
                    var p = bandC + right * s * (bandRx + ex) + fwd * c * (bandRz + ex) + up * (ys[row] * bh - drop * (1 - c) * 0.5f);
                    Vx(p, col, wHead, 0);
                }
            }
            Grid(start, ys.Length, N, true);
            OrientAxis(TriFrom(start), bandC, up);

            if (!crown)
            {
                // Nút khăn sau gáy và hai đuôi khăn
                var knot = Knot;
                int t0 = T.Count;
                Blob(knot, right, up, fwd, new Vector3(0.02f, 0.017f, 0.012f) * H0, dark, wHead, 0, 10);
                Orient(t0, knot);
                for (int k = 0; k < 2; k++)
                {
                    var sp = springs[k]; sp.On = true;
                    var dir = (sp.TailRest - sp.PivotRest).normalized; float len = (sp.TailRest - sp.PivotRest).magnitude;
                    var side = Vector3.Cross(dir, fwd).normalized;
                    int rs = V.Count; const int R = 6;
                    for (int i = 0; i < R; i++)
                    {
                        float s = i / (float)(R - 1), w = Mathf.Lerp(0.026f, 0.014f, s) * H0;
                        // đuôi vải hơi xoắn theo chiều dài
                        var sd = Quaternion.AngleAxis(s * 25 * (k == 0 ? 1 : -1), dir) * side;
                        var p = knot + dir * len * s;
                        var wt = B2(B_HEAD, k == 0 ? B_SP_TAIL_L : B_SP_TAIL_R, Mathf.Clamp01(s * 1.6f));
                        var col = s > 0.86f ? trim : cloth;
                        Vx(p - sd * w * 0.5f, col, wt, 0); Vx(p + sd * w * 0.5f, col, wt, 0);
                    }
                    int ts = T.Count;
                    Grid(rs, R, 2, false);
                    Orient(ts, bandC);
                }
                if (tier == 2)
                {
                    // Khóa đồng giữa trán, hạt màu phẩm chất
                    var front = bandC + fwd * (bandRz + e + 0.004f * H0);
                    int tf = T.Count;
                    Blob(front, right, up, fwd, new Vector3(0.011f, 0.011f, 0.005f) * H0, Col(Theme(q)), wHead, 0.25f + 0.08f * q, 8);
                    Orient(tf, front - fwd * 0.01f * H0);
                }
                return;
            }

            // Phát quan: ống kim loại sau đỉnh đầu, nắp, trâm ngang, hạt phẩm chất ở mặt trước
            var metal = Col(CROWN[tier]);
            var hc = pHead + up * (hTop - H(pHead) - 0.022f * H0) + (bandC - pHead - up * Vector3.Dot(bandC - pHead, up)) - fwd * 0.02f * H0;
            float cr = 0.028f * H0, ch = 0.042f * H0;
            int cs = V.Count; const int M = 14;
            float[] hs = { 0, 0.85f, 1 }; float[] rk = { 1, 1.08f, 0.92f };
            for (int row = 0; row < hs.Length; row++)
                for (int j = 0; j < M; j++)
                {
                    float th = j * Mathf.PI * 2 / M;
                    Vx(hc + (right * Mathf.Sin(th) + fwd * Mathf.Cos(th)) * cr * rk[row] + up * ch * hs[row], row == 1 ? Mix(CROWN[tier], q) : metal, wHead, 0);
                }
            Grid(cs, hs.Length, M, true);
            int capC = Vx(hc + up * ch * 1.08f, metal, wHead, 0);
            Fan(cs + (hs.Length - 1) * M, M, capC);
            OrientAxis(TriFrom(cs), hc, up);
            // Trâm xuyên ngang
            int tp = T.Count;
            Tube(hc + up * ch * 0.6f - right * 0.065f * H0, hc + up * ch * 0.6f + right * 0.065f * H0, 0.0045f * H0, 0.0035f * H0, metal, wHead, 6);
            // Hạt phẩm chất
            var gem = hc + up * ch * 0.5f + fwd * cr * 1.05f;
            int tg = T.Count;
            Blob(gem, right, up, fwd, Vector3.one * 0.0085f * H0, Col(Theme(q)), wHead, 0.3f + 0.08f * q, 8);
            Orient(tg, gem);
        }

        /// <summary>
        /// Giày bọc bàn chân và cổ chân, đế dày. Bậc 1: hài vải nâu, đế tết màu cói, dây buộc trắng quanh cổ chân (tranh t1_boots).
        /// Bậc 2+: ủng cổ cao tới giữa ống chân (giữ chỗ, màu theo bậc). Viền miệng giày màu phẩm chất.
        /// </summary>
        void Boot(Foot f, int tier, int q)
        {
            var upper = Col(BOOT[tier]); var sole = Col(SOLE[tier]); var strap = Col(STRAP[tier]); var trim = Mix(BOOT[tier], q);
            float e = 0.008f * H0;
            float[] ts = { 0, 0.1f, 0.3f, 0.5f, 0.68f, 0.82f, 0.93f, 1 };
            float[] wp = { 0.55f, 0.85f, 0.95f, 1, 1, 0.92f, 0.72f, 0.3f };
            float[] tp = { 0.9f, 1.15f, 1.15f, 0.95f, 0.7f, 0.58f, 0.48f, 0.25f };
            const int N = 12;
            float ankleH = H(f.Ankle);
            // Thân giày
            int st = V.Count;
            for (int i = 0; i < ts.Length; i++)
            {
                float a = Mathf.Lerp(f.F0 - e, f.F1 + e, ts[i]), hw = (f.HalfW + e) * wp[i];
                float yb = f.Y0 + 0.004f * H0, yt = f.Y0 + tp[i] * (f.Fh + 0.25f * e);
                var bw = FootW(f, a, yt);
                for (int j = 0; j < N; j++)
                {
                    float ph = j * Mathf.PI * 2 / N, c = Mathf.Cos(ph), s = Mathf.Sin(ph);
                    float x = Mathf.Sign(c) * Mathf.Pow(Mathf.Abs(c), 0.55f), y = 0.5f + 0.5f * Mathf.Sign(s) * Mathf.Pow(Mathf.Abs(s), 0.55f);
                    float yy = Mathf.Lerp(yb, yt, y);
                    var p = f.Ankle + fwd * a + right * (f.Rc + x * hw) + up * (yy - ankleH);
                    // miệng giày (đỉnh vùng gót) màu phẩm chất
                    var col = i <= 2 && y > 0.93f ? trim : upper;
                    Vx(p, col, y > 0.6f ? bw : FootW(f, a, yy), 0);
                }
            }
            Grid(st, ts.Length, N, true);
            int c0 = Vx(f.Ankle + fwd * (f.F0 - e) + right * f.Rc + up * (f.Y0 + 0.4f * f.Fh - ankleH), upper, B1(f.BFoot), 0);
            int c1 = Vx(f.Ankle + fwd * (f.F1 + e) + right * f.Rc + up * (f.Y0 + 0.12f * f.Fh - ankleH), upper, B1(f.BToe), 0);
            FanRev(st, N, c0); Fan(st + (ts.Length - 1) * N, N, c1);
            var mid = f.Ankle + fwd * (f.F0 + f.F1) * 0.5f + right * f.Rc + up * (f.Y0 + 0.45f * f.Fh - ankleH);
            Orient(TriFrom(st), mid);

            // Đế: tấm dày quanh mép bàn chân
            int so = V.Count, t0 = T.Count;
            float yLo = f.Y0 - 0.012f * H0, yHi = f.Y0 + 0.008f * H0;
            for (int i = 0; i < ts.Length; i++)
            {
                float a = Mathf.Lerp(f.F0 - e * 1.4f, f.F1 + e * 1.4f, ts[i]), hw = (f.HalfW + e * 1.3f) * Mathf.Max(0.45f, wp[i]);
                for (int j = 0; j < N; j++)
                {
                    float ph = j * Mathf.PI * 2 / N, c = Mathf.Cos(ph), s = Mathf.Sin(ph);
                    float x = Mathf.Sign(c) * Mathf.Pow(Mathf.Abs(c), 0.3f), y = 0.5f + 0.5f * Mathf.Sign(s) * Mathf.Pow(Mathf.Abs(s), 0.3f);
                    var p = f.Ankle + fwd * a + right * (f.Rc + x * hw) + up * (Mathf.Lerp(yLo, yHi, y) - ankleH);
                    Vx(p, sole, FootW(f, a, f.Y0), 0);
                }
            }
            Grid(so, ts.Length, N, true);
            int s0 = Vx(f.Ankle + fwd * (f.F0 - e * 1.4f) + right * f.Rc + up * ((yLo + yHi) * 0.5f - ankleH), sole, B1(f.BFoot), 0);
            int s1 = Vx(f.Ankle + fwd * (f.F1 + e * 1.4f) + right * f.Rc + up * ((yLo + yHi) * 0.5f - ankleH), sole, B1(f.BToe), 0);
            FanRev(so, N, s0); Fan(so + (ts.Length - 1) * N, N, s1);
            Orient(t0, f.Ankle + fwd * (f.F0 + f.F1) * 0.5f + right * f.Rc + up * ((yLo + yHi) * 0.5f - ankleH));

            // Cổ giày: bậc 1 hai vòng dây buộc trắng ở cổ chân; bậc 2+ ống ủng tới giữa ống chân, viền miệng màu phẩm chất
            // ống quần Hanfu ôm sát cổ chân (nới 0,006 H0) nên dây buộc nới 0,014 H0 là nằm ngoài quần
            float pad = Mathf.Max(0.014f * H0, f.HalfW * 0.3f);
            if (tier == 1)
            {
                for (int k = 0; k < 2; k++)
                {
                    float h = f.Y0 + f.Fh * (0.95f + 0.3f * k);
                    float r = LegRadius(f, h, f.LegR) + pad * (1.05f - 0.15f * k);
                    Collar(f, h, h + 0.01f * H0, r, r, strap, strap);
                }
            }
            else
            {
                float h0 = f.Y0 + f.Fh * 0.9f, h1 = ankleH + 0.45f * (f.KneeH - ankleH);
                // ống ủng bọc ngoài ống quần (giữa ống chân quần nới tới 0,034 H0)
                float r0 = LegRadius(f, h0, f.LegR) + pad, r1 = LegRadius(f, h1, f.LegR * 1.3f) + 0.04f * H0;
                Collar(f, h0, h1, r0, r1, upper, trim);
                float hs = Mathf.Lerp(h0, h1, 0.35f), rs = Mathf.Lerp(r0, r1, 0.35f) + 0.003f * H0;
                Collar(f, hs, hs + 0.012f * H0, rs, rs, strap, strap);
            }
        }

        /// <summary>Ống quanh ống chân từ h0 tới h1; mép trên màu top. Gần cổ chân skin vào bàn chân một nửa để không xuyên khi gập</summary>
        void Collar(Foot f, float h0, float h1, float r0, float r1, Color32 body, Color32 top)
        {
            const int N = 14; int st = V.Count, t0 = T.Count;
            float ankleH = H(f.Ankle);
            float[] ks = { 0, 0.8f, 0.8f, 1 };
            for (int row = 0; row < ks.Length; row++)
            {
                float h = Mathf.Lerp(h0, h1, ks[row]), r = Mathf.Lerp(r0, r1, ks[row]);
                var ax = LegAxis(f, h);
                float wf = 0.5f * (1 - Mathf.Clamp01((h - ankleH) / (0.08f * H0)));
                var w = B2(f.BLeg, f.BFoot, wf);
                for (int j = 0; j < N; j++)
                {
                    float th = j * Mathf.PI * 2 / N;
                    Vx(ax + (right * Mathf.Sin(th) + fwd * Mathf.Cos(th)) * r, row >= 2 ? top : body, w, 0);
                }
            }
            Grid(st, ks.Length, N, true);
            OrientAxis(t0, LegAxis(f, h0), up);
        }

        /// <summary>Trọng số giày: trước khớp ngón theo xương ngón, miệng giày trên cổ chân kéo nhẹ theo ống chân</summary>
        BoneWeight FootW(Foot f, float along, float h)
        {
            float wt = f.HasToe ? Smooth(f.FToe - 0.015f * H0, f.FToe + 0.02f * H0, along) : 0;
            float wl = 0.4f * Smooth(H(f.Ankle) - 0.01f * H0, H(f.Ankle) + 0.025f * H0, h);
            return B3(f.BFoot, f.BToe, wt * (1 - wl), f.BLeg, wl);
        }

        /// <summary>Ngọc bội: dây nâu treo ở đai bên trái, hạt gỗ, đĩa đá cuội viền màu phẩm chất, tua đỏ; lắc theo lò xo</summary>
        void Pendant(int q)
        {
            var sp = springs[2]; sp.On = true;
            var dn = (sp.TailRest - sp.PivotRest).normalized; var o = hangOut; var sd = Vector3.Cross(dn, o).normalized;
            var wS = B1(B_SP_PEND);
            // Dây
            int t0 = T.Count;
            Tube(hangP, hangP + dn * 0.05f * H0, 0.0032f * H0, 0.0028f * H0, Col(CORD), B2(B_HIPS, B_SP_PEND, 0.6f), 5);
            // Hạt gỗ
            var bead = hangP + dn * 0.054f * H0;
            int tb = T.Count; Blob(bead, sd, -dn, o, Vector3.one * 0.008f * H0, Col(BEAD), wS, 0, 8); Orient(tb, bead);
            // Đĩa: viền phẩm chất phía sau, mặt đá phía trước
            var dc = hangP + dn * 0.088f * H0;
            int tr = T.Count; Blob(dc, sd, -dn, o, new Vector3(0.029f, 0.029f, 0.0045f) * H0, Mix(JADE, q), wS, 0.12f * q, 14); Orient(tr, dc);
            var df = dc + o * 0.0025f * H0;
            int tj = T.Count; Blob(df, sd, -dn, o, new Vector3(0.024f, 0.024f, 0.0065f) * H0, Col(JADE), wS, 0, 14); Orient(tj, df);
            // Tua đỏ
            Tube(dc + dn * 0.028f * H0, dc + dn * 0.07f * H0, 0.006f * H0, 0.011f * H0, Col(TASSEL), wS, 7);
        }

        /// <summary>Nhẫn đồng quanh đốt đầu ngón tay phải, hạt sáng màu phẩm chất trên mu ngón</summary>
        void Ring(int q)
        {
            var w = B1(B_FINGER);
            float R = ringR + 0.0022f * H0, r = 0.0024f * H0;
            var a = ringTop; var b = Vector3.Cross(ringAx, a).normalized;
            const int M = 12, K = 6; int st = V.Count, t0 = T.Count;
            var bronze = Col(BRONZE);
            for (int i = 0; i <= M; i++)
            {
                float u = i * Mathf.PI * 2 / M; var dir = a * Mathf.Cos(u) + b * Mathf.Sin(u);
                for (int j = 0; j < K; j++)
                {
                    float v = j * Mathf.PI * 2 / K;
                    Vx(ringP + dir * (R + r * Mathf.Cos(v)) + ringAx * r * Mathf.Sin(v), bronze, w, 0);
                }
            }
            Grid(st, M + 1, K, true);
            OrientTorus(t0, ringP, ringAx, R);
            var gem = ringP + a * (R + r * 0.8f);
            int tg = T.Count;
            Blob(gem, b, a, ringAx, new Vector3(0.0062f, 0.0048f, 0.0062f) * H0, Col(Theme(q)), w, 0.45f + 0.1f * q, 8);
            Orient(tg, gem);
        }

        /// <summary>
        /// Bao Tay trên một tay: hộ uyển bọc nửa cẳng tay (viền loe ở đầu khuỷu), vỏ lòng bàn tay, giáp mu tay có huy hiệu màu phẩm chất,
        /// đinh trên bốn đốt ngón, ống bọc từng đốt ngón theo xương ngón. Từ bậc 4 có linh mạch cam dọc mu tay tách ra từng ngón,
        /// bậc 5 thêm linh hạch sáng ở mu tay.
        /// </summary>
        void Gauntlet(Arm a, int tier, int q)
        {
            var body = Col(GA_BODY[tier]); var trim = Mix(GA_TRIM[tier], q); var plate = Col(GA_PLATE[tier]);
            float e = 0.004f * H0;
            // Hộ uyển: 6 hàng (viền loe, viền, thân, thân, viền, viền), đoạn cuối pha trọng số sang bàn tay
            float[] ks = { 0.45f, 0.5f, 0.5f, 0.93f, 0.93f, 1.04f }, ex = { 0.007f, 0.005f, 0, 0, 0.003f, 0.003f };
            const int N = 12; int st = V.Count, t0 = T.Count;
            for (int row = 0; row < ks.Length; row++)
            {
                float k = ks[row], r = Mathf.Lerp(a.RMid, a.RWrist, (k - 0.45f) / 0.55f) * 1.15f + e + ex[row] * H0;
                var col = row < 2 || row > 3 ? trim : body;
                var w = B2(a.BLower, a.BHand, Mathf.Clamp01((k - 0.9f) / 0.14f) * 0.6f);
                for (int j = 0; j < N; j++)
                {
                    float th = j * Mathf.PI * 2 / N;
                    Vx(a.Elbow + a.Ax * a.Len * k + (a.Top * Mathf.Cos(th) + a.Side * Mathf.Sin(th)) * r, col, w, 0);
                }
            }
            Grid(st, ks.Length, N, true);
            OrientSeg(t0, a.Elbow + a.Ax * a.Len * 0.4f, a.Wrist + a.Ax * a.Len * 0.05f);

            var wH = B1(a.BHand);
            float hl = a.PalmL * 0.5f + e, ht = a.PalmT * 0.6f + e, hw = a.PalmW * 0.5f + e;
            int tp = T.Count;
            Blob(a.PalmC, a.Ax, a.Top, a.Side, new Vector3(hl, ht, hw), body, wH, 0, 10); Orient(tp, a.PalmC);
            // Thân không có xương ngón: nắm bọc liền phía trước lòng bàn tay
            if (a.Segs.Count == 0)
            {
                var fc = a.PalmC + a.Ax * (hl + 0.012f * H0);
                int tf = T.Count; Blob(fc, a.Ax, a.Top, a.Side, new Vector3(0.03f * H0, ht * 1.15f, hw), body, wH, 0, 10); Orient(tf, fc);
            }

            // Giáp mu tay và huy hiệu
            var back = a.PalmC + a.Top * ht;
            int tb = T.Count;
            Blob(back, a.Ax, a.Top, a.Side, new Vector3(a.PalmL * 0.38f, 0.006f * H0, a.PalmW * 0.38f), plate, wH, 0, 8); Orient(tb, back - a.Top * 0.004f * H0);
            var gem = back + a.Top * 0.005f * H0; float gs = tier >= 5 ? 0.014f : 0.0105f;
            int tg = T.Count;
            Blob(gem, a.Ax, a.Top, a.Side, new Vector3(gs, 0.005f, gs) * H0, tier >= 5 ? Col(VEIN) : Col(Theme(q)), wH, tier >= 5 ? 0.9f : 0.3f + 0.08f * q, 8); Orient(tg, gem - a.Top * 0.003f * H0);

            // Đinh đốt ngón
            foreach (var kn in a.Knuckles)
            {
                var c = kn + a.Top * 0.007f * H0;
                int tk = T.Count; Blob(c, a.Ax, a.Top, a.Side, new Vector3(0.011f, 0.008f, 0.0095f) * H0, trim, wH, 0, 6); Orient(tk, kn);
            }
            // Ngón: mỗi đốt một ống theo xương của nó, khớp bọc cầu để gập ngón không hở
            foreach (var sg in a.Segs)
            {
                var w = B1(sg.Bone);
                Tube(sg.A, sg.B, sg.R, sg.R * 0.92f, body, w, 6);
                int tj = T.Count; Blob(sg.A, a.Ax, a.Top, a.Side, Vector3.one * sg.R * 1.06f, body, w, 0, 6); Orient(tj, sg.A);
            }

            if (tier < 4) return;
            // Linh mạch: một nét dọc mu tay từ cổ tay tới giáp, rồi tách ra từng đốt ngón
            float glow = tier >= 5 ? 0.8f : 0.35f; var vein = Col(VEIN);
            void Line(Vector3 p0, Vector3 p1)
            {
                var d = p1 - p0; float len = d.magnitude; if (len < 1e-5f) return; d /= len;
                var sd = Vector3.Cross(d, a.Top).normalized; var c = (p0 + p1) * 0.5f;
                int tl = T.Count; Blob(c, d, a.Top, sd, new Vector3(len * 0.5f, 0.0028f * H0, 0.0034f * H0), vein, wH, glow, 6); Orient(tl, c - a.Top * 0.002f * H0);
            }
            float lift = 0.0065f * H0;
            Line(a.Wrist + a.Top * (a.RWrist * 1.15f + e + lift * 0.5f) + a.Ax * 0.01f * H0, back + a.Top * lift - a.Ax * gs * H0);
            foreach (var kn in a.Knuckles) Line(back + a.Top * lift + a.Ax * gs * H0 * 0.6f, kn + a.Top * 0.014f * H0);
        }

        /* ---------- Lưới ---------- */

        int Vx(Vector3 p, Color32 c, BoneWeight w, float glow)
        {
            V.Add(p); C.Add(c); W.Add(w); U0.Add(Vector2.zero);
            // Hạt sáng: UV1 (0; 0,86) rơi vào dải mép của Circuit nên sáng đều, nhịp theo hơi thở, màu trắng của _GlowColor
            U.Add(glow > 0 ? new Vector4(0, 0.86f, glow, 0) : Vector4.zero);
            return V.Count - 1;
        }

        int TriFrom(int vStart)
        {
            // Tam giác đầu tiên dùng đỉnh ≥ vStart: các hàm dựng thêm tam giác ngay sau đỉnh nên tìm ngược từ cuối
            int i = T.Count;
            while (i >= 3 && T[i - 3] >= vStart && T[i - 2] >= vStart && T[i - 1] >= vStart) i -= 3;
            return i;
        }

        void Grid(int start, int rows, int cols, bool closed)
        {
            int cmax = closed ? cols : cols - 1;
            for (int r = 0; r < rows - 1; r++)
                for (int j = 0; j < cmax; j++)
                {
                    int j1 = (j + 1) % cols;
                    int a = start + r * cols + j, b = start + r * cols + j1, c = start + (r + 1) * cols + j, d = start + (r + 1) * cols + j1;
                    T.Add(a); T.Add(c); T.Add(b); T.Add(b); T.Add(c); T.Add(d);
                }
        }

        void Fan(int ring, int n, int center) { for (int j = 0; j < n; j++) { T.Add(ring + j); T.Add(ring + (j + 1) % n); T.Add(center); } }
        void FanRev(int ring, int n, int center) { for (int j = 0; j < n; j++) { T.Add(ring + (j + 1) % n); T.Add(ring + j); T.Add(center); } }

        /// <summary>Elipsoid quanh c theo ba trục (r.x theo ax, r.y theo ay, r.z theo az)</summary>
        void Blob(Vector3 c, Vector3 ax, Vector3 ay, Vector3 az, Vector3 r, Color32 col, BoneWeight w, float glow, int seg)
        {
            int rows = seg / 2 + 1, st = V.Count;
            for (int i = 0; i < rows; i++)
            {
                float lat = Mathf.Lerp(-Mathf.PI / 2, Mathf.PI / 2, i / (float)(rows - 1)), cl = Mathf.Cos(lat), sl = Mathf.Sin(lat);
                for (int j = 0; j < seg; j++)
                {
                    float lon = j * Mathf.PI * 2 / seg;
                    Vx(c + ax * (r.x * cl * Mathf.Cos(lon)) + az * (r.z * cl * Mathf.Sin(lon)) + ay * (r.y * sl), col, w, glow);
                }
            }
            Grid(st, rows, seg, true);
        }

        /// <summary>Ống côn từ a tới b, bán kính ra tới rb, kín hai đầu</summary>
        void Tube(Vector3 a, Vector3 b, float ra, float rb, Color32 col, BoneWeight w, int n)
        {
            var ax = b - a; float len = ax.magnitude; if (len < 1e-6f) return; ax /= len;
            var p = Vector3.Cross(ax, Mathf.Abs(Vector3.Dot(ax, fwd)) > 0.9f ? right : fwd).normalized; var q = Vector3.Cross(ax, p);
            int st = V.Count, t0 = T.Count;
            for (int row = 0; row < 2; row++)
                for (int j = 0; j < n; j++)
                {
                    float th = j * Mathf.PI * 2 / n;
                    Vx((row == 0 ? a : b) + (p * Mathf.Cos(th) + q * Mathf.Sin(th)) * (row == 0 ? ra : rb), col, w, 0);
                }
            Grid(st, 2, n, true);
            int ca = Vx(a, col, w, 0), cb = Vx(b, col, w, 0);
            FanRev(st, n, ca); Fan(st + n, n, cb);
            OrientSeg(t0, a, b);
        }

        /* ---------- Hướng mặt: pháp tuyến quay ra ngoài để toon và đường viền đúng ---------- */

        void Flip(int t, Vector3 inside)
        {
            Vector3 a = V[T[t]], b = V[T[t + 1]], c = V[T[t + 2]];
            var n = Vector3.Cross(b - a, c - a);
            if (Vector3.Dot(n, (a + b + c) / 3 - inside) < 0) { int k = T[t + 1]; T[t + 1] = T[t + 2]; T[t + 2] = k; }
        }

        void Orient(int t0, Vector3 center) { for (int t = t0; t < T.Count; t += 3) Flip(t, center); }

        void OrientAxis(int t0, Vector3 o, Vector3 axis)
        {
            for (int t = t0; t < T.Count; t += 3)
            {
                var m = (V[T[t]] + V[T[t + 1]] + V[T[t + 2]]) / 3;
                Flip(t, o + axis * Vector3.Dot(m - o, axis));
            }
        }

        void OrientSeg(int t0, Vector3 a, Vector3 b)
        {
            var d = b - a; float l2 = Mathf.Max(1e-12f, d.sqrMagnitude);
            for (int t = t0; t < T.Count; t += 3)
            {
                var m = (V[T[t]] + V[T[t + 1]] + V[T[t + 2]]) / 3;
                float k = Mathf.Clamp(Vector3.Dot(m - a, d) / l2, 0.02f, 0.98f);
                Flip(t, a + d * k);
            }
        }

        void OrientTorus(int t0, Vector3 c, Vector3 axis, float R)
        {
            for (int t = t0; t < T.Count; t += 3)
            {
                var m = (V[T[t]] + V[T[t + 1]] + V[T[t + 2]]) / 3;
                var d = m - c; d -= axis * Vector3.Dot(d, axis);
                Flip(t, c + (d.sqrMagnitude > 1e-12f ? d.normalized * R : Vector3.zero));
            }
        }

        /* ---------- Màu ---------- */

        static string Theme(int q) => UI.Theme.Q[Mathf.Clamp(q, 0, 4)];
        static Color32 Lin(Color c) { var l = c.linear; return new Color32((byte)(l.r * 255 + 0.5f), (byte)(l.g * 255 + 0.5f), (byte)(l.b * 255 + 0.5f), 255); }
        static Color32 Col(string hex) => Lin(Iso.Hex(hex));
        /// <summary>Viền: màu thân món pha màu phẩm chất (Thường chỉ ngả nhẹ, từ Tốt trở lên rõ màu)</summary>
        static Color32 Mix(string baseHex, int q) => Lin(Color.Lerp(Iso.Hex(baseHex), Iso.Hex(Theme(q)), q == 0 ? 0.35f : 0.8f));

        static float Smooth(float a, float b, float x) { float t = Mathf.Clamp01((x - a) / Mathf.Max(1e-6f, b - a)); return t * t * (3 - 2 * t); }
        static BoneWeight B1(int b) => new BoneWeight { boneIndex0 = b, weight0 = 1 };
        static BoneWeight B2(int a, int b, float wb)
        {
            if (a == b || wb <= 0.001f) return B1(a);
            if (wb >= 0.999f) return B1(b);
            return new BoneWeight { boneIndex0 = a, weight0 = 1 - wb, boneIndex1 = b, weight1 = wb };
        }
        static BoneWeight B3(int a, int b, float wb, int c, float wc)
        {
            if (b == a) wb = 0;
            float wa = Mathf.Max(0, 1 - wb - wc);
            if (wb <= 0.001f) return B2(a, c, wc);
            if (wc <= 0.001f) return B2(a, b, wb);
            return new BoneWeight { boneIndex0 = a, weight0 = wa, boneIndex1 = b, weight1 = wb, boneIndex2 = c, weight2 = wc };
        }

        /* ---------- Xương lò xo (đuôi khăn, ngọc bội) ---------- */

        sealed class Spring
        {
            public Transform Bone; public Quaternion LocalRot; public Vector3 TailLocal, PivotRest, TailRest;
            public float Stiff, Drag, Grav, MaxAng; public bool On;
            public Vector3 Cur, Prev;
        }
        readonly List<Spring> springs = new List<Spring>();
        bool first = true; Vector3 lastRoot;

        void AddSpring(HumanBodyBones parent, Vector3 pos, Vector3 tail, float stiff, float drag, float grav, float maxDeg)
        {
            var dir = (tail - pos).normalized;
            var rot = Quaternion.LookRotation(dir, Mathf.Abs(Vector3.Dot(dir, fwd)) > 0.9f ? up : fwd);
            var m = Matrix4x4.TRS(pos, rot, Vector3.one);
            var local = rest[parent].inverse * m;
            var go = new GameObject("lo-xo trang bi " + springs.Count);
            var t = go.transform; t.SetParent(an.GetBoneTransform(parent), false);
            t.localPosition = local.GetColumn(3); t.localRotation = local.rotation; t.localScale = local.lossyScale;
            extra.Add(t);
            boneList.Add(t); bindList.Add(m.inverse);
            springs.Add(new Spring
            {
                Bone = t, LocalRot = t.localRotation, TailLocal = Quaternion.Inverse(rot) * (tail - pos), PivotRest = pos, TailRest = tail,
                Stiff = stiff, Drag = drag, Grav = grav, MaxAng = maxDeg,
            });
        }

        void LateUpdate()
        {
            if (smr == null || !smr.enabled) return;
            float dt = Mathf.Clamp(Time.unscaledDeltaTime, 1f / 240, 1f / 30), k = dt * 60;
            var root = model.parent != null ? model.parent : model;
            var g = -root.up;
            var rp = root.position; float s = model.lossyScale.x;
            if (first || (rp - lastRoot).sqrMagnitude > 0.25f * H0 * H0 * s * s) Reset();
            lastRoot = rp;
            for (int i = 0; i < springs.Count; i++)
            {
                var sp = springs[i]; if (!sp.On) continue;
                var t = sp.Bone;
                t.localRotation = sp.LocalRot;
                var o = t.position; var restTail = t.TransformPoint(sp.TailLocal); var rd = restTail - o; float len = rd.magnitude;
                if (len < 1e-6f) continue;
                // treo: đích nằm giữa hướng gốc và hướng trọng lực
                var target = o + Vector3.Slerp(rd / len, g, 0.5f) * len;
                var next = sp.Cur + (sp.Cur - sp.Prev) * (1 - sp.Drag) + (target - sp.Cur) * (sp.Stiff * k) + g * (sp.Grav * len * 0.04f * k);
                var nd = next - o; float nl = nd.magnitude;
                if (nl < 1e-6f) nd = rd / len; else nd /= nl;
                float ang = Vector3.Angle(rd, nd);
                if (ang > sp.MaxAng) nd = Vector3.Slerp(rd / len, nd, sp.MaxAng / ang);
                next = o + nd * len;
                sp.Prev = sp.Cur; sp.Cur = next;
                t.rotation = Quaternion.FromToRotation(rd, nd) * t.rotation;
            }
        }

        void Reset()
        {
            first = false;
            foreach (var sp in springs) { sp.Bone.localRotation = sp.LocalRot; sp.Cur = sp.Prev = sp.Bone.TransformPoint(sp.TailLocal); }
        }

        void OnDestroy()
        {
            foreach (var t in extra) if (t != null) Destroy(t.gameObject);
            foreach (var o in owned) if (o != null) Destroy(o);
        }
    }
}
