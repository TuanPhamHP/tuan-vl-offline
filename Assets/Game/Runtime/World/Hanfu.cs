using System;
using System.Collections.Generic;
using LacKiem.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Áo hanfu dựng bằng code, skin vào bộ xương thân Quaternius (docs/thiet-ke/giao-dien/nhan-vat-3d.md mục 2, 3).
    /// Một lưới, một vật liệu LacKiemToon hai mặt: thân áo giao lĩnh (cổ chữ V lệch, xẻ tà hai bên), tay áo, đai lưng, quần.
    /// Màu áo là màu đỉnh (_Outfit = 1), linh mạch là dải UV1 (x, y: tọa độ trong dải; z: cường độ; w: cờ thu thân).
    /// Xương lò xo (SpringChain) cho bốn vạt áo dưới đai và đoạn loe của tay áo, chạy ở LateUpdate sau khi Hero3D phát động tác.
    /// Dựng theo tư thế gốc chụp lúc tạo (Create), nên đổi bậc áo giữa trận vẫn dựng đúng. Chỉ đọc Look của người chơi (quy tắc 3).
    /// Bậc 0, 1: một lớp áo. Bậc 2, 3: thêm áo ngoài mở vạt, giáp tay da, linh hạch ở đai; bậc 2 có khăn quàng, bậc 3 có giáp vai
    /// và mạch dọc đường may. Bậc 4, 5 mới đổi độ dài, màu (chưa có giáp ngực, áo choàng, dải lụa).
    /// </summary>
    [DefaultExecutionOrder(1000)]
    public sealed class Hanfu : MonoBehaviour
    {
        /// <summary>Tắt thì Hero3D giữ áo tô màu cũ (đồ bó)</summary>
        public static bool Enabled = true;

        /// <summary>Soi trong Editor (Play mode, chọn model nhân vật): -1 theo áo đang mặc, 0–5 ép bậc áo</summary>
        [Range(-1, 5)] public int ForceTier = -1;

        /// <summary>Tham số hình một bậc áo; độ dài theo chân: 0 = khớp háng, 1 = gối, 2 = cổ chân; tay: 0 = vai, 1 = khuỷu, 2 = cổ tay</summary>
        sealed class Tier
        {
            public float Hem, Slit, Flare, Sleeve, Cuff, Glow, PantsEase;
            public string Robe, Trim, Belt, Pants, Low, Inner;
            // Áo ngoài (null: không có), khi đó Robe là áo trong; CoatHem đo theo chân như Hem
            public string Coat, CoatTrim; public float CoatHem;
            // Khăn quàng, giáp tay da, giáp vai (null: không có); Core: nửa chiều cao linh hạch ở đai, theo H0 (0: không có)
            public string Scarf, Bracer, Pauldron; public float Core;
            /// <summary>Linh mạch dọc đường may áo ngoài (sườn, sống lưng, mép xẻ tà)</summary>
            public bool Seams;
        }

        static readonly Tier[] TIERS =
        {
            // 0: áo vải mộc ngắn tay tới giữa đùi, quần túm, băng ống chân
            new Tier { Hem = 0.5f, Slit = 0.12f, Flare = 0.06f, Sleeve = 0.8f, Cuff = 0.006f, Glow = 0, PantsEase = 0.028f,
                Robe = "#bbb0a6", Trim = "#a39789", Belt = "#5a524e", Pants = "#a09489", Low = "#c4baae", Inner = "#bbb0a6" },
            // 1: giao lĩnh vải thô dài quá gối, tay áo rộng loe, linh mạch mờ ở cổ, gấu, cửa tay
            new Tier { Hem = 1.2f, Slit = 0.15f, Flare = 0.2f, Sleeve = 2.02f, Cuff = 0.072f, Glow = 0.55f, PantsEase = 0.02f,
                Robe = "#c6c7cb", Trim = "#76808e", Belt = "#3f434b", Pants = "#565b66", Low = "#4a4e57", Inner = "#e6e4de" },
            // 2: lãng khách: áo trong xám nhạt, áo ngoài chàm sẫm tay loe tới giữa cẳng tay, khăn quàng, giáp tay da, linh hạch nhỏ
            new Tier { Hem = 1.3f, Slit = 0.15f, Flare = 0.22f, Sleeve = 1.62f, Cuff = 0.094f, Glow = 0.75f, PantsEase = 0.016f,
                Robe = "#c3c6cc", Trim = "#8e96a3", Belt = "#4a3a2c", Pants = "#23252b", Low = "#2b2622", Inner = "#d9dade",
                Coat = "#353d52", CoatTrim = "#66718c", CoatHem = 1.55f, Scarf = "#4f6079", Bracer = "#3a2e26", Core = 0.024f },
            // 3: võ giả: áo trong chàm, áo ngoài xám bạc tay rộng loe tới cổ tay, giáp vai bạc ám, mạch dọc đường may
            new Tier { Hem = 1.45f, Slit = 0.15f, Flare = 0.26f, Sleeve = 2.0f, Cuff = 0.118f, Glow = 0.9f, PantsEase = 0.016f,
                Robe = "#2f3a52", Trim = "#8090ab", Belt = "#2c2f37", Pants = "#262932", Low = "#22252c", Inner = "#e6e4de",
                Coat = "#c8ccd3", CoatTrim = "#3c4760", CoatHem = 1.72f, Bracer = "#2e2f36", Pauldron = "#8d939c", Core = 0.03f, Seams = true },
            // 4, 5: giữ chỗ, mới đổi độ dài và màu
            new Tier { Hem = 1.7f, Slit = 0.15f, Flare = 0.26f, Sleeve = 2.02f, Cuff = 0.07f, Glow = 1f, PantsEase = 0.016f,
                Robe = "#2e3a55", Trim = "#9aa6bd", Belt = "#262a33", Pants = "#1f232c", Low = "#1f232c", Inner = "#cfd6e2" },
            new Tier { Hem = 1.9f, Slit = 0.15f, Flare = 0.32f, Sleeve = 2.1f, Cuff = 0.1f, Glow = 1.2f, PantsEase = 0.016f,
                Robe = "#eef0ea", Trim = "#5f9c86", Belt = "#3e6e62", Pants = "#dfe5df", Low = "#e8ece8", Inner = "#cfe6dc" },
        };

        const int NT = 48;          // số cột quanh thân
        const int NA = 36;          // số góc khi đo thân
        const int NP = 14;          // số cột quanh ống tay, ống quần

        public Material Mat { get; private set; }
        public int TierNow { get; private set; } = -1;

        Transform model, root;
        Animator an;
        SkinnedMeshRenderer bodySmr, smr;
        Mesh bodyMesh, mesh;
        Color32[] bodyCol0;
        Material[] bodyMats;
        readonly List<UnityEngine.Object> owned = new List<UnityEngine.Object>();
        readonly List<Transform> extra = new List<Transform>();
        string sect;
        Look look;

        // ---- Tư thế gốc (không gian model) ----
        readonly Dictionary<HumanBodyBones, Matrix4x4> rest = new Dictionary<HumanBodyBones, Matrix4x4>();
        Vector3 up, right, fwd, pHips, pNeck;
        float H0; // chiều cao người (đơn vị model)
        float hHips, hSpine, hNeck, hThighL, hKnee, hAnkle;
        float hMin, dh; int NH;
        float[,] rad;               // bán kính thân theo độ cao và góc quanh trục sống lưng (không gồm tay, đầu)
        readonly float[] armR = new float[24], legR = new float[24];
        /// <summary>
        /// Lát cắt chân thật theo từng bên (0 trái, 1 phải) và từng ô dọc chân: legC là độ lệch của trọng tâm lát cắt so với trục xương
        /// (không gian model), legRc là khoảng xa nhất từ trọng tâm đó. Chân không nằm giữa trục xương (bắp chân phình ra sau, đùi lệch
        /// ra ngoài), nên ống quần dựng quanh trục xương với bán kính legR to gần gấp đôi chân; ống quần dùng hai bảng này
        /// </summary>
        readonly Vector3[,] legC = new Vector3[2, 24]; readonly float[,] legRc = new float[2, 24];
        byte[] bodyRole;            // vai trò xương trội của từng đỉnh thân
        /// <summary>Hệ số độ rộng thừa của quần theo kit (HeroKit.ClothEase): 1 là số trong bảng TIERS</summary>
        float fit = 1;

        /// <summary>Tạo áo cho thân Quaternius; gọi lúc model còn ở tư thế gốc (trước khi Hero3D dựng PlayableGraph)</summary>
        public static Hanfu Create(Transform model, Animator an, Shader shader, string bodyName, float fit = 1)
        {
            if (!Enabled || an == null || !an.isHuman || shader == null || string.IsNullOrEmpty(bodyName)) return null;
            SkinnedMeshRenderer body = null;
            foreach (var s in model.GetComponentsInChildren<SkinnedMeshRenderer>(false)) if (s.gameObject.name == bodyName) { body = s; break; }
            if (body == null || body.sharedMesh == null || !body.sharedMesh.isReadable) return null;
            var h = model.gameObject.AddComponent<Hanfu>();
            h.fit = fit;
            if (h.Init(model, an, body, shader)) return h;
            Destroy(h);
            return null;
        }

        bool Init(Transform model, Animator an, SkinnedMeshRenderer body, Shader shader)
        {
            this.model = model; this.an = an; bodySmr = body; root = model.parent != null ? model.parent : model;
            for (int b = 0; b < (int)HumanBodyBones.LastBone; b++)
            {
                var t = an.GetBoneTransform((HumanBodyBones)b);
                if (t != null) rest[(HumanBodyBones)b] = model.worldToLocalMatrix * t.localToWorldMatrix;
            }
            foreach (var need in new[] { HumanBodyBones.Hips, HumanBodyBones.Spine, HumanBodyBones.Neck, HumanBodyBones.Head,
                HumanBodyBones.LeftUpperArm, HumanBodyBones.RightUpperArm, HumanBodyBones.LeftLowerArm, HumanBodyBones.RightLowerArm,
                HumanBodyBones.LeftHand, HumanBodyBones.RightHand, HumanBodyBones.LeftUpperLeg, HumanBodyBones.RightUpperLeg,
                HumanBodyBones.LeftLowerLeg, HumanBodyBones.RightLowerLeg, HumanBodyBones.LeftFoot, HumanBodyBones.RightFoot })
                if (!rest.ContainsKey(need)) return false;

            pHips = P(HumanBodyBones.Hips); pNeck = P(HumanBodyBones.Neck);
            up = (P(HumanBodyBones.Head) - pHips).normalized;
            right = P(HumanBodyBones.RightUpperArm) - P(HumanBodyBones.LeftUpperArm); right = (right - up * Vector3.Dot(right, up)).normalized;
            fwd = Vector3.Cross(right, up);
            hHips = H(pHips); hSpine = H(P(HumanBodyBones.Spine)); hNeck = H(pNeck);
            hThighL = (H(P(HumanBodyBones.LeftUpperLeg)) + H(P(HumanBodyBones.RightUpperLeg))) * 0.5f;
            hKnee = (H(P(HumanBodyBones.LeftLowerLeg)) + H(P(HumanBodyBones.RightLowerLeg))) * 0.5f;
            hAnkle = (H(P(HumanBodyBones.LeftFoot)) + H(P(HumanBodyBones.RightFoot))) * 0.5f;

            // Đo thân ở tư thế gốc: lưới đã skin, đổi sang không gian model
            var baked = new Mesh();
            bodySmr.BakeMesh(baked);
            var bv = baked.vertices; var toModel = model.worldToLocalMatrix * bodySmr.transform.localToWorldMatrix;
            for (int i = 0; i < bv.Length; i++) bv[i] = toModel.MultiplyPoint3x4(bv[i]);
            Destroy(baked);
            float top = float.MinValue, bot = float.MaxValue;
            foreach (var p in bv) { float hv = H(p); if (hv > top) top = hv; if (hv < bot) bot = hv; }
            H0 = Mathf.Max(0.1f, top - bot);
            Roles(bv.Length);
            Measure(bv);

            // Lưới thân riêng: thêm cờ thu thân (UV1.w), đổi màu áo lót theo bậc
            bodyMesh = Instantiate(bodySmr.sharedMesh); bodyMesh.name = bodySmr.sharedMesh.name + " hanfu";
            owned.Add(bodyMesh);
            bodyCol0 = bodyMesh.colors32;
            if (bodyCol0 == null || bodyCol0.Length != bv.Length) bodyCol0 = new Color32[bv.Length];
            bodySmr.sharedMesh = bodyMesh;
            bodyMats = bodySmr.sharedMaterials;

            Mat = new Material(shader) { name = "toon hanfu" }; Quality.Toon(Mat);
            Mat.SetFloat("_Outfit", 1); Mat.SetFloat("_Cull", 0); Mat.SetFloat("_Glow", 0);
            owned.Add(Mat);

            var go = new GameObject("hanfu");
            go.transform.SetParent(model, false);
            smr = go.AddComponent<SkinnedMeshRenderer>();
            smr.sharedMaterial = Mat;
            smr.shadowCastingMode = ShadowCastingMode.Off; smr.receiveShadows = false;
            smr.lightProbeUsage = LightProbeUsage.Off; smr.reflectionProbeUsage = ReflectionProbeUsage.Off;
            smr.updateWhenOffscreen = true;
            Build(0);
            return true;
        }

        Vector3 P(HumanBodyBones b) => rest[b].MultiplyPoint3x4(Vector3.zero);
        float H(Vector3 p) => Vector3.Dot(p, up);
        /// <summary>Điểm trên trục sống lưng (hông → cổ) ở độ cao h</summary>
        Vector3 Axis(float h)
        {
            float k = Mathf.Clamp((h - hHips) / Mathf.Max(1e-4f, hNeck - hHips), 0, 1);
            var a = Vector3.Lerp(pHips, pNeck, k);
            return a + up * (h - H(a));
        }

        /* ---------- Đo thân ---------- */

        const byte R_NONE = 0, R_TORSO = 1, R_ARM_U = 2, R_ARM_L = 3, R_LEG_U = 4, R_LEG_L = 5, R_OTHER = 6;

        void Roles(int n)
        {
            var m = bodySmr.sharedMesh; var bones = bodySmr.bones; var bw = m.boneWeights;
            var human = new Dictionary<Transform, HumanBodyBones>();
            for (int b = 0; b < (int)HumanBodyBones.LastBone; b++)
            {
                var t = an.GetBoneTransform((HumanBodyBones)b);
                if (t != null && !human.ContainsKey(t)) human[t] = (HumanBodyBones)b;
            }
            var role = new byte[bones.Length];
            for (int i = 0; i < bones.Length; i++)
            {
                role[i] = R_OTHER;
                for (var t = bones[i]; t != null; t = t.parent)
                    if (human.TryGetValue(t, out var hb)) { role[i] = RoleOf(hb); break; }
            }
            bodyRole = new byte[n];
            if (bw.Length != n) return;
            for (int i = 0; i < n; i++)
            {
                var w = bw[i]; int bi = w.boneIndex0; float wm = w.weight0;
                if (w.weight1 > wm) { bi = w.boneIndex1; wm = w.weight1; }
                if (w.weight2 > wm) { bi = w.boneIndex2; wm = w.weight2; }
                if (w.weight3 > wm) bi = w.boneIndex3;
                bodyRole[i] = bi >= 0 && bi < role.Length ? role[bi] : R_NONE;
            }
        }

        static byte RoleOf(HumanBodyBones b)
        {
            switch (b)
            {
                case HumanBodyBones.Hips: case HumanBodyBones.Spine: case HumanBodyBones.Chest: case HumanBodyBones.UpperChest:
                case HumanBodyBones.LeftShoulder: case HumanBodyBones.RightShoulder: return R_TORSO;
                case HumanBodyBones.LeftUpperArm: case HumanBodyBones.RightUpperArm: return R_ARM_U;
                case HumanBodyBones.LeftLowerArm: case HumanBodyBones.RightLowerArm: return R_ARM_L;
                case HumanBodyBones.LeftUpperLeg: case HumanBodyBones.RightUpperLeg: return R_LEG_U;
                case HumanBodyBones.LeftLowerLeg: case HumanBodyBones.RightLowerLeg: return R_LEG_L;
                default: return R_OTHER;
            }
        }

        void Measure(Vector3[] v)
        {
            hMin = hAnkle; dh = 0.02f * H0; NH = Mathf.Max(2, Mathf.CeilToInt((hNeck - hMin) / dh) + 2);
            rad = new float[NH, NA];
            Vector3 la = P(HumanBodyBones.LeftUpperArm), le = P(HumanBodyBones.LeftLowerArm), lh = P(HumanBodyBones.LeftHand);
            Vector3 ra = P(HumanBodyBones.RightUpperArm), re = P(HumanBodyBones.RightLowerArm), rh = P(HumanBodyBones.RightHand);
            Vector3 lt = P(HumanBodyBones.LeftUpperLeg), lk = P(HumanBodyBones.LeftLowerLeg), lf = P(HumanBodyBones.LeftFoot);
            Vector3 rt = P(HumanBodyBones.RightUpperLeg), rk = P(HumanBodyBones.RightLowerLeg), rf = P(HumanBodyBones.RightFoot);
            for (int i = 0; i < v.Length; i++)
            {
                byte r = bodyRole[i]; var p = v[i];
                if (r == R_TORSO || r == R_LEG_U || r == R_LEG_L)
                {
                    float hv = H(p); int j = Mathf.RoundToInt((hv - hMin) / dh);
                    if (j >= 0 && j < NH)
                    {
                        var d = p - Axis(hv); float x = Vector3.Dot(d, right), z = Vector3.Dot(d, fwd);
                        int a = Bin(Mathf.Atan2(x, z)); float rr = Mathf.Sqrt(x * x + z * z);
                        if (rr > rad[j, a]) rad[j, a] = rr;
                    }
                }
                if (r == R_ARM_U || r == R_ARM_L)
                {
                    bool left = Vector3.Dot(p - pHips, right) < 0;
                    Limb(p, left ? la : ra, left ? le : re, left ? lh : rh, armR);
                }
                if (r == R_LEG_U || r == R_LEG_L)
                {
                    bool left = Vector3.Dot(p - pHips, right) < 0;
                    Limb(p, left ? lt : rt, left ? lk : rk, left ? lf : rf, legR);
                }
            }
            // Lấp góc trống, nở một ô để áo không cắt giữa hai mẫu
            for (int j = 0; j < NH; j++)
            {
                for (int pass = 0; pass < NA; pass++)
                {
                    bool any = false;
                    for (int a = 0; a < NA; a++) if (rad[j, a] <= 0) { float l = rad[j, (a + NA - 1) % NA], r = rad[j, (a + 1) % NA]; rad[j, a] = Mathf.Max(l, r); any = true; }
                    if (!any) break;
                }
            }
            for (int j = 1; j < NH; j++) for (int a = 0; a < NA; a++) if (rad[j, a] <= 0) rad[j, a] = rad[j - 1, a];
            for (int j = NH - 2; j >= 0; j--) for (int a = 0; a < NA; a++) if (rad[j, a] <= 0) rad[j, a] = rad[j + 1, a];
            var tmp = new float[NA];
            for (int j = 0; j < NH; j++)
            {
                for (int a = 0; a < NA; a++) tmp[a] = Mathf.Max(rad[j, a], Mathf.Max(rad[j, (a + 1) % NA], rad[j, (a + NA - 1) % NA]));
                for (int a = 0; a < NA; a++) rad[j, a] = tmp[a];
            }
            Fill(armR, 0.04f * H0); Fill(legR, 0.06f * H0);
            LegFit(v, lt, lk, lf, rt, rk, rf);
        }

        /// <summary>Đo lát cắt chân thật vào legC, legRc: lượt một lấy trọng tâm từng ô, lượt hai lấy khoảng xa nhất từ trọng tâm</summary>
        void LegFit(Vector3[] v, Vector3 lt, Vector3 lk, Vector3 lf, Vector3 rt, Vector3 rk, Vector3 rf)
        {
            int n = legC.GetLength(1); var cnt = new int[2, n];
            int At(Vector3 p, int s, out Vector3 off)
            {
                Vector3 a = s == 0 ? lt : rt, b = s == 0 ? lk : rk, c = s == 0 ? lf : rf;
                float t1 = Seg(p, a, b, out float d1), t2 = Seg(p, b, c, out float d2); bool up = d1 <= d2;
                var q = up ? a + (b - a) * t1 : b + (c - b) * t2; off = p - q;
                return Mathf.Clamp(Mathf.RoundToInt((up ? t1 : 1 + t2) / 2 * (n - 1)), 0, n - 1);
            }
            for (int i = 0; i < v.Length; i++)
            {
                byte r = bodyRole[i]; if (r != R_LEG_U && r != R_LEG_L) continue;
                int s = Vector3.Dot(v[i] - pHips, right) < 0 ? 0 : 1; int k = At(v[i], s, out var off);
                legC[s, k] += off; cnt[s, k]++;
            }
            for (int s = 0; s < 2; s++)
            {
                for (int k = 0; k < n; k++) if (cnt[s, k] > 0) legC[s, k] /= cnt[s, k];
                // Ô không có đỉnh lấy theo ô gần nhất có đỉnh
                for (int k = 0; k < n; k++)
                {
                    if (cnt[s, k] > 0) continue;
                    for (int d = 1; d < n; d++)
                    {
                        int lo = k - d, hi = k + d;
                        if (lo >= 0 && cnt[s, lo] > 0) { legC[s, k] = legC[s, lo]; break; }
                        if (hi < n && cnt[s, hi] > 0) { legC[s, k] = legC[s, hi]; break; }
                    }
                }
                // Làm mượt tâm dọc chân để ống quần không gãy khúc giữa hai ô
                var sm = new Vector3[n];
                for (int k = 0; k < n; k++) sm[k] = (legC[s, Mathf.Max(0, k - 1)] + legC[s, k] * 2 + legC[s, Mathf.Min(n - 1, k + 1)]) * 0.25f;
                for (int k = 0; k < n; k++) legC[s, k] = sm[k];
            }
            for (int i = 0; i < v.Length; i++)
            {
                byte r = bodyRole[i]; if (r != R_LEG_U && r != R_LEG_L) continue;
                int s = Vector3.Dot(v[i] - pHips, right) < 0 ? 0 : 1; int k = At(v[i], s, out var off);
                float d = (off - legC[s, k]).magnitude; if (d > legRc[s, k]) legRc[s, k] = d;
            }
            for (int s = 0; s < 2; s++)
            {
                // Ô trống lấy theo ô bên cạnh, rồi mỗi ô lấy lớn nhất của nó và hai ô kề để ô thưa đỉnh không thắt ống quần
                var row = new float[n]; for (int k = 0; k < n; k++) row[k] = legRc[s, k];
                Fill(row, 0.04f * H0);
                for (int k = 0; k < n; k++) legRc[s, k] = Mathf.Max(row[k], Mathf.Max(row[Mathf.Max(0, k - 1)], row[Mathf.Min(n - 1, k + 1)]));
            }
        }

        /// <summary>Nội suy một bảng theo tham số chân 0..2 cho một bên</summary>
        static float LegAt(float[,] r, int side, float t)
        {
            int n = r.GetLength(1); float f = Mathf.Clamp(t, 0, 2) / 2 * (n - 1); int i = (int)f, k = Mathf.Min(i + 1, n - 1);
            return Mathf.Lerp(r[side, i], r[side, k], f - i);
        }
        static Vector3 LegAt(Vector3[,] r, int side, float t)
        {
            int n = r.GetLength(1); float f = Mathf.Clamp(t, 0, 2) / 2 * (n - 1); int i = (int)f, k = Mathf.Min(i + 1, n - 1);
            return Vector3.Lerp(r[side, i], r[side, k], f - i);
        }

        static int Bin(float ang) { int a = Mathf.RoundToInt((ang / (2 * Mathf.PI) + 1) * NA) % NA; return a < 0 ? a + NA : a; }

        /// <summary>Ghi khoảng cách tới trục chi (hai đoạn a→b→c, tham số 0..2) theo ô</summary>
        static void Limb(Vector3 p, Vector3 a, Vector3 b, Vector3 c, float[] r)
        {
            float t1 = Seg(p, a, b, out float d1), t2 = Seg(p, b, c, out float d2);
            float t = d1 <= d2 ? t1 : 1 + t2, d = Mathf.Min(d1, d2);
            int i = Mathf.Clamp(Mathf.RoundToInt(t / 2 * (r.Length - 1)), 0, r.Length - 1);
            if (d > r[i]) r[i] = d;
        }

        static float Seg(Vector3 p, Vector3 a, Vector3 b, out float d)
        {
            var ab = b - a; float t = Mathf.Clamp01(Vector3.Dot(p - a, ab) / Mathf.Max(1e-8f, ab.sqrMagnitude));
            d = (p - (a + ab * t)).magnitude; return t;
        }

        static void Fill(float[] r, float def)
        {
            float last = 0;
            for (int i = 0; i < r.Length; i++) if (r[i] > 0) last = r[i]; else r[i] = last;
            for (int i = r.Length - 1; i >= 0; i--) if (r[i] > 0) last = r[i]; else r[i] = last > 0 ? last : def;
            for (int i = 0; i < r.Length; i++) if (r[i] <= 0) r[i] = def;
        }

        static float LimbR(float[] r, float t) { float f = Mathf.Clamp(t, 0, 2) / 2 * (r.Length - 1); int i = (int)f; int k = Mathf.Min(i + 1, r.Length - 1); return Mathf.Lerp(r[i], r[k], f - i); }

        /// <summary>Bán kính thân đo được ở độ cao h, góc th (0 = trước, +π/2 = bên phải người mặc)</summary>
        float BodyR(float h, float th)
        {
            float fj = Mathf.Clamp((h - hMin) / dh, 0, NH - 1); int j = (int)fj, j2 = Mathf.Min(j + 1, NH - 1);
            float fa = (th / (2 * Mathf.PI) + 1) * NA; fa -= Mathf.Floor(fa / NA) * NA; int a = (int)fa % NA, a2 = (a + 1) % NA; float ka = fa - Mathf.Floor(fa);
            float r1 = Mathf.Lerp(rad[j, a], rad[j, a2], ka), r2 = Mathf.Lerp(rad[j2, a], rad[j2, a2], ka);
            return Mathf.Lerp(r1, r2, fj - j);
        }

        /// <summary>Độ cao theo tham số chân: 0 khớp háng, 1 gối, 2 cổ chân</summary>
        float LegH(float k) => k <= 1 ? Mathf.Lerp(hThighL, hKnee, k) : Mathf.Lerp(hKnee, hAnkle, k - 1);

        /* ---------- Dựng lưới ---------- */

        readonly List<Vector3> V = new List<Vector3>();
        readonly List<Color32> C = new List<Color32>();
        readonly List<Vector4> U = new List<Vector4>();
        readonly List<BoneWeight> W = new List<BoneWeight>();
        readonly List<int> T = new List<int>();
        readonly List<Transform> boneList = new List<Transform>();
        readonly List<Matrix4x4> bindList = new List<Matrix4x4>();
        readonly Dictionary<HumanBodyBones, int> boneIx = new Dictionary<HumanBodyBones, int>();
        readonly List<Spring> springs = new List<Spring>();
        readonly List<(HumanBodyBones a, HumanBodyBones b, float r)> caps = new List<(HumanBodyBones, HumanBodyBones, float)>();
        // trọng số tạm, gộp tối đa 4 xương
        readonly int[] wi = new int[8]; readonly float[] ww = new float[8]; int wn;

        int Bone(HumanBodyBones b)
        {
            if (boneIx.TryGetValue(b, out int i)) return i;
            if (!rest.ContainsKey(b))
                return b == HumanBodyBones.UpperChest ? Bone(HumanBodyBones.Chest) : b == HumanBodyBones.Chest ? Bone(HumanBodyBones.Spine) : Bone(HumanBodyBones.Hips);
            i = boneList.Count; boneList.Add(an.GetBoneTransform(b)); bindList.Add(rest[b].inverse); boneIx[b] = i;
            return i;
        }

        void WClear() => wn = 0;
        void WAdd(int bone, float w)
        {
            if (w <= 1e-4f) return;
            for (int k = 0; k < wn; k++) if (wi[k] == bone) { ww[k] += w; return; }
            if (wn < wi.Length) { wi[wn] = bone; ww[wn] = w; wn++; }
        }
        void WAdd(HumanBodyBones b, float w) { if (w > 1e-4f) WAdd(Bone(b), w); }
        BoneWeight WTake()
        {
            // giữ 4 trọng số lớn nhất rồi chuẩn hóa
            for (int a = 0; a < wn; a++) for (int b = a + 1; b < wn; b++) if (ww[b] > ww[a]) { (ww[a], ww[b]) = (ww[b], ww[a]); (wi[a], wi[b]) = (wi[b], wi[a]); }
            int n = Mathf.Min(4, wn); float s = 0; for (int k = 0; k < n; k++) s += ww[k];
            if (n == 0 || s <= 0) return new BoneWeight { boneIndex0 = Bone(HumanBodyBones.Hips), weight0 = 1 };
            var bw = new BoneWeight();
            bw.boneIndex0 = wi[0]; bw.weight0 = ww[0] / s;
            if (n > 1) { bw.boneIndex1 = wi[1]; bw.weight1 = ww[1] / s; }
            if (n > 2) { bw.boneIndex2 = wi[2]; bw.weight2 = ww[2] / s; }
            if (n > 3) { bw.boneIndex3 = wi[3]; bw.weight3 = ww[3] / s; }
            return bw;
        }

        int Vert(Vector3 p, Color32 c, Vector4 glow)
        {
            V.Add(p); C.Add(c); U.Add(glow); W.Add(WTake());
            return V.Count - 1;
        }

        /// <summary>Nối lưới các hàng đỉnh (mỗi hàng cùng số cột); ring thì nối cột cuối về cột đầu</summary>
        void Grid(int start, int rows, int cols, bool ring)
        {
            int cc = ring ? cols : cols - 1;
            for (int r = 0; r + 1 < rows; r++)
                for (int c = 0; c < cc; c++)
                {
                    int c2 = (c + 1) % cols;
                    int a = start + r * cols + c, b = start + r * cols + c2, d = start + (r + 1) * cols + c, e = start + (r + 1) * cols + c2;
                    T.Add(a); T.Add(d); T.Add(b); T.Add(b); T.Add(d); T.Add(e);
                }
        }

        /// <summary>Cột của mảnh vải: E 0 chia đều giữa hai mép, 1 lệch V radian từ mép A, 2 từ mép B; Kind 0 vải, 1 viền, 2 đường mạch</summary>
        struct PCol { public float V; public byte E, Kind; public float GlowY; }
        readonly List<PCol> pcols = new List<PCol>();

        /// <summary>
        /// Mảnh vải theo các hàng rows (độ cao) và góc từ thA(h) tới thB(h) (tăng dần). Mép eA, eB: 0 không, 1 dải viền màu trim
        /// có linh mạch gEdge, 2 đường mạch màu vải sáng gSeam (hẹp hơn). Hàng viền (Kind 1) sáng gRow. Mạch dọc lấy x theo độ cao.
        /// </summary>
        void Panel(Func<float, float> thA, Func<float, float> thB, byte eA, byte eB, float bA, Func<float, float, Vector3> pos,
            Action<float, float> weight, Color32 body, Color32 trim, float gRow, float gEdge, float gSeam, float hRef, float xs)
        {
            const float e = 0.004f;
            float wA = eA == 2 ? bA * 0.5f : bA, wB = eB == 2 ? bA * 0.5f : bA;
            float hm = rows[rows.Count / 2].H;
            int nMid = Mathf.Max(2, Mathf.CeilToInt((thB(hm) - thA(hm)) / (2 * Mathf.PI / NT)));
            pcols.Clear();
            if (eA > 0) { pcols.Add(new PCol { V = 0, E = 1, Kind = eA, GlowY = 1 }); pcols.Add(new PCol { V = wA, E = 1, Kind = eA, GlowY = 0 }); }
            for (int i = 0; i <= nMid; i++) pcols.Add(new PCol { V = i / (float)nMid });
            if (eB > 0) { pcols.Add(new PCol { V = wB, E = 2, Kind = eB, GlowY = 0 }); pcols.Add(new PCol { V = 0, E = 2, Kind = eB, GlowY = 1 }); }
            int st = V.Count;
            foreach (var row in rows)
            {
                float a = thA(row.H), b = thB(row.H);
                float a1 = a + (eA > 0 ? wA + e : 0), b1 = Mathf.Max(a1, b - (eB > 0 ? wB + e : 0));
                foreach (var c in pcols)
                {
                    float th = c.E == 1 ? a + c.V : c.E == 2 ? b - c.V : Mathf.Lerp(a1, b1, c.V);
                    weight(row.H, th);
                    var g = Vector4.zero;
                    if (row.Kind == 1) g = new Vector4(th * 2.3f, row.GlowV, gRow, 0);
                    else if (c.Kind > 0) g = new Vector4((hRef - row.H) * xs, c.GlowY, c.Kind == 1 ? gEdge : gSeam, 0);
                    Vert(pos(row.H, th), row.Kind == 1 || c.Kind == 1 ? trim : body, g);
                }
            }
            Grid(st, rows.Count, pcols.Count, false);
        }

        /// <summary>Bát diện mặt phẳng (mỗi mặt ba đỉnh riêng nên pháp tuyến phẳng), dùng trọng số đang đặt</summary>
        void Octa(Vector3 c, Vector3 ay, Vector3 ax, Vector3 az, Color32 col, Vector4 g)
        {
            for (int f = 0; f < 8; f++)
            {
                var py = c + ((f & 4) == 0 ? ay : -ay); var px = c + ((f & 1) == 0 ? ax : -ax); var pz = c + ((f & 2) == 0 ? az : -az);
                // mặt trước là mặt có Cross(p1 - p0, p2 - p0) hướng ra ngoài
                bool flip = Vector3.Dot(Vector3.Cross(px - py, pz - py), (py + px + pz) / 3 - c) < 0;
                int i0 = Vert(py, col, g), i1 = Vert(flip ? pz : px, col, g), i2 = Vert(flip ? px : pz, col, g);
                T.Add(i0); T.Add(i1); T.Add(i2);
            }
        }

        /// <summary>Các hàng của vòm giáp vai: k phần góc phủ, kind 0 kim loại, 1 viền mép, 2 rãnh linh mạch; gv tọa độ ngang dải; rs bán kính</summary>
        static readonly (float k, byte kind, float gv, float rs)[] PAULDRON =
        {
            (0, 0, 0, 1), (0.14f, 0, 0, 1), (0.28f, 0, 0, 1), (0.42f, 0, 0, 1), (0.55f, 0, 0, 1),
            (0.56f, 2, 0, 0.975f), (0.64f, 2, 1, 0.975f),
            (0.645f, 0, 0, 1.05f), (0.76f, 0, 0, 1.05f), (0.88f, 0, 0, 1.05f), (0.925f, 0, 0, 1.05f),
            (0.93f, 1, 0, 1.05f), (1, 1, 1, 1.03f),
        };

        static Color32 Dark(Color32 c, float k) => new Color32((byte)(c.r * k), (byte)(c.g * k), (byte)(c.b * k), 255);

        static Color32 Col(string hex) { var c = Iso.Hex(hex).linear; return new Color32((byte)(c.r * 255 + 0.5f), (byte)(c.g * 255 + 0.5f), (byte)(c.b * 255 + 0.5f), 255); }
        static float Smooth(float a, float b, float x) { float t = Mathf.Clamp01((x - a) / (b - a)); return t * t * (3 - 2 * t); }

        /// <summary>Một hàng của mảnh vải: độ cao (hay tham số dọc), màu, cờ dải linh mạch</summary>
        struct Row { public float H; public byte Kind; public float GlowV; } // Kind: 0 vải, 1 viền
        readonly List<Row> rows = new List<Row>();

        void Build(int tier)
        {
            tier = Mathf.Clamp(tier, 0, TIERS.Length - 1);
            var tp = TIERS[tier];
            Clear();
            Color32 robe = Col(tp.Robe), trim = Col(tp.Trim), belt = Col(tp.Belt), pants = Col(tp.Pants), low = Col(tp.Low);
            float band = 0.022f * H0, eps = 0.002f * H0, glow = tp.Glow;
            float margin = 0.012f * H0;
            float hWaist = Mathf.Lerp(hHips, hSpine, 0.6f);
            float hem = LegH(tp.Hem), hSlit = LegH(tp.Slit);
            float legMargin = tp.PantsEase * fit * H0 + 0.022f * H0;
            // Áo ngoài: tay áo, cửa tay theo màu áo ngoài; viền áo trong sáng nhẹ hơn; lò xo vạt theo lớp dài nhất
            bool coat = tp.Coat != null;
            Color32 coatC = coat ? Col(tp.Coat) : robe, coatT = coat ? Col(tp.CoatTrim) : trim;
            float coatOff = coat ? 0.009f * H0 : 0, gIn = coat ? glow * 0.5f : glow;
            float hemC = coat ? LegH(tp.CoatHem) : hem, hemS = Mathf.Min(hem, hemC);

            // ---- Thân trên: ống kín, cổ chữ V lệch phải (vạt trái đè vạt phải) ----
            float hTop = hNeck - 0.012f * H0, hV = hNeck - 0.34f * (hNeck - hSpine) - (tier == 0 ? 0 : 0.02f * H0);
            float thN = 70 * Mathf.Deg2Rad, thC = 14 * Mathf.Deg2Rad;
            float TopH(float th)
            {
                if (th <= -thN || th >= thN) return hTop;
                if (th < thC) { float k = (th + thN) / (thC + thN); return Mathf.Lerp(hTop, hV, Mathf.Pow(k, 1.3f)); }
                float k2 = (th - thC) / (thN - thC); return Mathf.Lerp(hV, hTop, Mathf.Pow(k2, 0.8f));
            }
            Vector3 TorsoP(float h, float th, float extra)
            {
                float r = BodyR(h, th) + margin + extra;
                return Axis(h) + (right * Mathf.Sin(th) + fwd * Mathf.Cos(th)) * r;
            }
            int nu = 9; int s0 = V.Count; int nrows = 0;
            for (int ri = 0; ri < nu + 3; ri++)
            {
                for (int c = 0; c < NT; c++)
                {
                    float th = -Mathf.PI + 2 * Mathf.PI * c / NT, top = TopH(th);
                    float h; Color32 col = robe; Vector4 g = new Vector4(0, 0, 0, 0);
                    float arc = th * 0.2f * H0 / (4 * band);
                    if (ri == 0) { h = top; col = trim; g = new Vector4(arc, 1, gIn, 0); }
                    else if (ri == 1) { h = top - band; col = trim; g = new Vector4(arc, 0, gIn, 0); }
                    else { float k = (ri - 2) / (float)nu; h = Mathf.Lerp(top - band - eps, hWaist - 0.01f * H0, k); }
                    TorsoW(h, th);
                    Vert(TorsoP(h, th, 0), col, g);
                }
                nrows++;
            }
            Grid(s0, nrows, NT, true);

            // ---- Vạt dưới: trước và sau, xẻ tà hai bên từ hSlit ----
            float hipR(float th)
            {
                float m = 0; for (float h = hThighL - 0.06f * H0; h <= hWaist; h += dh) m = Mathf.Max(m, BodyR(h, th)); return m;
            }
            var springIx = new int[4, 2];
            // xương lò xo vạt: FL, FR, BL, BR (trái/phải theo người mặc)
            float[] chainTh = { -0.7f, 0.7f, -Mathf.PI + 0.7f, Mathf.PI - 0.7f };
            float SkirtR(float h, float th)
            {
                float s = Mathf.Clamp01((hWaist - h) / Mathf.Max(1e-4f, hWaist - hem));
                float cone = hipR(th) + legMargin * 0.6f + tp.Flare * 0.17f * H0 * s * s;
                float meas = BodyR(h, th) + legMargin;
                return Mathf.Max(cone, meas);
            }
            Vector3 SkirtP(float h, float th, float extra) => Axis(h) + (right * Mathf.Sin(th) + fwd * Mathf.Cos(th)) * (SkirtR(h, th) + extra);
            bool chains = hemS < hSlit - 0.05f * H0;
            if (chains)
                for (int k = 0; k < 4; k++)
                {
                    float th = chainTh[k];
                    var j0 = SkirtP(hSlit, th, 0); var j1 = SkirtP(Mathf.Lerp(hSlit, hemS, 0.5f), th, 0); var tail = SkirtP(hemS, th, 0);
                    var s0b = AddSpring(HumanBodyBones.Hips, -1, j0, j1, 0.16f, 0.22f, 0.25f, 50, 0.012f * H0, false);
                    var s1b = AddSpring(HumanBodyBones.LastBone, s0b, j1, tail, 0.12f, 0.2f, 0.3f, 60, 0.014f * H0, false);
                    springIx[k, 0] = springs[s0b].BoneIndex; springIx[k, 1] = springs[s1b].BoneIndex;
                }
            void SkirtW(float h, float th, bool front)
            {
                WClear();
                float s = (hSlit - h) / Mathf.Max(1e-4f, hSlit - hemS);
                float b = chains ? Smooth(0, 0.3f, s) : 0;
                // trên chỗ xẻ: theo hông, ít theo đùi
                float side = Mathf.Sin(th);
                float thighK = 0.35f * Smooth(hWaist, hSlit, h);
                WAdd(HumanBodyBones.Hips, (1 - b) * (1 - thighK));
                WAdd(side < 0 ? HumanBodyBones.LeftUpperLeg : HumanBodyBones.RightUpperLeg, (1 - b) * thighK);
                if (b <= 0) return;
                float lr = Smooth(-0.45f, 0.45f, side);               // 0 trái, 1 phải
                int cl = front ? 0 : 2, cr = front ? 1 : 3;
                float j1 = Smooth(0.3f, 0.75f, s);
                WAdd(springIx[cl, 0], b * (1 - lr) * (1 - j1)); WAdd(springIx[cl, 1], b * (1 - lr) * j1);
                WAdd(springIx[cr, 0], b * lr * (1 - j1)); WAdd(springIx[cr, 1], b * lr * j1);
            }
            // có áo ngoài thì vạt sau áo trong bị che hết, bỏ
            for (int panel = 0; panel < (coat ? 1 : 2); panel++)
            {
                bool front = panel == 0; int cols = NT / 2 + 1; rows.Clear();
                int nl = Mathf.Max(4, Mathf.CeilToInt((hWaist - hem) / (0.035f * H0)));
                for (int i = 0; i <= nl; i++) rows.Add(new Row { H = Mathf.Lerp(hWaist + 0.02f * H0, hem + band + eps, i / (float)nl) });
                rows.Add(new Row { H = hem + band, Kind = 1, GlowV = 0 });
                rows.Add(new Row { H = hem, Kind = 1, GlowV = 1 });
                int st = V.Count;
                foreach (var row in rows)
                {
                    float gap = 0.13f * Smooth(hSlit, hSlit - 0.08f * H0, row.H);
                    for (int c = 0; c < cols; c++)
                    {
                        float f = c / (float)(cols - 1);
                        float th = front ? Mathf.Lerp(-Mathf.PI / 2 + gap, Mathf.PI / 2 - gap, f) : Mathf.Lerp(Mathf.PI / 2 + gap, 3 * Mathf.PI / 2 - gap, f);
                        if (th > Mathf.PI) th -= 2 * Mathf.PI;
                        SkirtW(row.H, th, front);
                        var g = row.Kind == 1 ? new Vector4(f * (cols - 1) * 0.5f, row.GlowV, gIn, 0) : Vector4.zero;
                        Vert(SkirtP(row.H, th, 0), row.Kind == 1 ? trim : robe, g);
                    }
                }
                Grid(st, rows.Count, cols, false);
            }

            // ---- Đai lưng bản to ----
            {
                float bw = 0.035f * H0; int st = V.Count; int nr = 0;
                for (int ri = 0; ri < 3; ri++, nr++)
                    for (int c = 0; c < NT; c++)
                    {
                        float th = -Mathf.PI + 2 * Mathf.PI * c / NT;
                        float h = hWaist + bw * (1 - ri);
                        float r = Mathf.Max(BodyR(hWaist + bw, th) + margin, SkirtR(hWaist - bw, th)) + 0.008f * H0 + coatOff + (ri == 1 ? 0.004f * H0 : 0);
                        TorsoW(h, th);
                        Vert(Axis(h) + (right * Mathf.Sin(th) + fwd * Mathf.Cos(th)) * r, belt, Vector4.zero);
                    }
                Grid(st, nr, NT, true);
                // hai dải đai buông trước bụng, theo vạt trước
                for (int k = 0; k < 2; k++)
                {
                    float th0 = -0.32f - 0.12f * k, len = (tier == 0 ? 0.13f : 0.2f) * H0 + 0.02f * k * H0;
                    int st2 = V.Count; int n2 = 5;
                    for (int ri = 0; ri <= n2; ri++)
                    {
                        float h = hWaist - bw * 0.5f - len * ri / n2;
                        for (int c = 0; c < 2; c++)
                        {
                            float th = th0 + (c == 0 ? -0.06f : 0.06f);
                            SkirtW(h, th, true);
                            Vert(SkirtP(Mathf.Max(h, hem), th, 0.01f * H0 + coatOff) + up * (h < hem ? h - hem : 0), belt, Vector4.zero);
                        }
                    }
                    Grid(st2, n2 + 1, 2, false);
                }
            }

            // ---- Áo ngoài (bậc 2, 3): mở vạt chữ V tới đai, dài hơn áo trong, mép vạt có linh mạch; Seams thêm mạch dọc đường may ----
            if (coat)
            {
                float hTopC = hTop + 0.004f * H0, gW = 0.3f, gTop = 0.95f, q = Mathf.PI / 2, xs = 1 / (4 * band);
                float bA = Mathf.Min(0.25f, 0.8f * band / Mathf.Max(1e-4f, BodyR(hWaist, q) + margin));
                float gS = tp.Seams ? glow : 0; byte seam = (byte)(tp.Seams ? 2 : 0);
                float Lapel(float h) => gW + (gTop - gW) * Mathf.Pow(Mathf.Clamp01((h - hWaist) / Mathf.Max(1e-4f, hTopC - hWaist)), 1.6f);
                Func<float, float, Vector3> tpos = (h, th) => TorsoP(h, th, coatOff);
                Action<float, float> tw = TorsoW;
                rows.Clear();
                rows.Add(new Row { H = hTopC, Kind = 1, GlowV = 1 });
                rows.Add(new Row { H = hTopC - band, Kind = 1, GlowV = 0 });
                for (int i = 0; i <= 9; i++) rows.Add(new Row { H = Mathf.Lerp(hTopC - band - eps, hWaist - 0.01f * H0, i / 9f) });
                if (!tp.Seams) Panel(h => Lapel(h), h => 4 * q - Lapel(h), 1, 1, bA, tpos, tw, coatC, coatT, glow, glow, gS, hTopC, xs);
                else
                {
                    Panel(h => Lapel(h), h => q, 1, 2, bA, tpos, tw, coatC, coatT, glow, glow, gS, hTopC, xs);
                    Panel(h => q, h => 2 * q, 2, 2, bA, tpos, tw, coatC, coatT, glow, glow, gS, hTopC, xs);
                    Panel(h => 2 * q, h => 3 * q, 2, 2, bA, tpos, tw, coatC, coatT, glow, glow, gS, hTopC, xs);
                    Panel(h => 3 * q, h => 4 * q - Lapel(h), 2, 1, bA, tpos, tw, coatC, coatT, glow, glow, gS, hTopC, xs);
                }
                // vạt dưới: hai vạt trước (mép trước có viền), vạt sau; xẻ tà hai bên như áo trong
                rows.Clear();
                int nl = Mathf.Max(5, Mathf.CeilToInt((hWaist - hemC) / (0.035f * H0)));
                for (int i = 0; i <= nl; i++) rows.Add(new Row { H = Mathf.Lerp(hWaist + 0.02f * H0, hemC + band + eps, i / (float)nl) });
                rows.Add(new Row { H = hemC + band, Kind = 1, GlowV = 0 });
                rows.Add(new Row { H = hemC, Kind = 1, GlowV = 1 });
                float Gap(float h) => 0.13f * Smooth(hSlit, hSlit - 0.08f * H0, h);
                float Front(float h) => gW + 0.12f * Mathf.Clamp01((hWaist - h) / Mathf.Max(1e-4f, hWaist - hemC));
                Func<float, float, Vector3> spos = (h, th) => SkirtP(h, th, coatOff);
                Action<float, float> fw = (h, th) => SkirtW(h, th, true), kw = (h, th) => SkirtW(h, th, false);
                Panel(h => -q + Gap(h), h => -Front(h), seam, 1, bA, spos, fw, coatC, coatT, glow, glow, gS, hTopC, xs);
                Panel(h => Front(h), h => q - Gap(h), 1, seam, bA, spos, fw, coatC, coatT, glow, glow, gS, hTopC, xs);
                if (!tp.Seams) Panel(h => q + Gap(h), h => 3 * q - Gap(h), 0, 0, bA, spos, kw, coatC, coatT, glow, glow, gS, hTopC, xs);
                else
                {
                    Panel(h => q + Gap(h), h => 2 * q, seam, 2, bA, spos, kw, coatC, coatT, glow, glow, gS, hTopC, xs);
                    Panel(h => 2 * q, h => 3 * q - Gap(h), 2, seam, bA, spos, kw, coatC, coatT, glow, glow, gS, hTopC, xs);
                }
            }

            // ---- Linh hạch: bát diện trước đai, sáng màu phái (UV1 y = 0,86 là vệt sáng đặc của Circuit) ----
            if (tp.Core > 0)
            {
                float bwl = 0.035f * H0, sy = tp.Core * H0, sx = sy * 0.58f, sz = sy * 0.42f;
                float rB = Mathf.Max(BodyR(hWaist + bwl, 0) + margin, SkirtR(hWaist - bwl, 0)) + 0.012f * H0 + coatOff;
                TorsoW(hWaist, 0);
                Octa(Axis(hWaist) + fwd * (rB + sz * 0.9f), up * sy, right * sx, fwd * sz, Col("#d6e4ee"), new Vector4(0, 0.86f, 1, 0));
            }

            // ---- Khăn quàng: vòng quấn cổ và một đầu buông sau lưng bên trái, ba xương lò xo ----
            if (tp.Scarf != null)
            {
                Color32 sc = Col(tp.Scarf), scD = Dark(sc, 0.75f);
                float hS0 = hNeck + 0.012f * H0, hS1 = hNeck - 0.075f * H0;
                int st = V.Count, nr = 7;
                for (int ri = 0; ri < nr; ri++)
                {
                    float k = ri / (float)(nr - 1), h = Mathf.Lerp(hS0, hS1, k);
                    for (int c = 0; c < NT; c++)
                    {
                        float th = -Mathf.PI + 2 * Mathf.PI * c / NT;
                        // ôm cổ ở mép trên, phồng giữa, gợn nếp quấn theo góc
                        float r = BodyR(Mathf.Min(h, hTop), th) * Mathf.Lerp(0.8f, 1, Smooth(0, 0.35f, k)) + margin + coatOff
                            + 0.006f * H0 + 0.022f * H0 * Mathf.Sin(Mathf.PI * k) + 0.004f * H0 * Mathf.Sin(th * 3 + k * 4);
                        TorsoW(h, th);
                        Vert(Axis(h) + (right * Mathf.Sin(th) + fwd * Mathf.Cos(th)) * r, sc, Vector4.zero);
                    }
                }
                Grid(st, nr, NT, true);
                float th0 = Mathf.PI + 0.35f, L = 0.42f * H0, hT0 = hNeck - 0.03f * H0;
                float wA = 0.038f * H0 / Mathf.Max(1e-4f, BodyR(hT0 - L * 0.5f, th0) + margin);
                Vector3 TailP(float u, float dth, float bulge)
                {
                    float h = hT0 - L * u, th = th0 + dth;
                    float r = Mathf.Max(BodyR(h, th) + margin, h < hWaist + 0.05f * H0 ? SkirtR(h, th) : 0) + coatOff + 0.02f * H0 + bulge;
                    return Axis(h) + (right * Mathf.Sin(th) + fwd * Mathf.Cos(th)) * r;
                }
                var pc = rest.ContainsKey(HumanBodyBones.UpperChest) ? HumanBodyBones.UpperChest : rest.ContainsKey(HumanBodyBones.Chest) ? HumanBodyBones.Chest : HumanBodyBones.Spine;
                int k0 = AddSpring(pc, -1, TailP(0.12f, 0, 0), TailP(0.45f, 0, 0), 0.1f, 0.2f, 0.35f, 40, 0.012f * H0, false);
                int k1 = AddSpring(HumanBodyBones.LastBone, k0, TailP(0.45f, 0, 0), TailP(0.75f, 0, 0), 0.09f, 0.2f, 0.4f, 45, 0.012f * H0, false);
                int k2 = AddSpring(HumanBodyBones.LastBone, k1, TailP(0.75f, 0, 0), TailP(1, 0, 0), 0.08f, 0.2f, 0.45f, 50, 0.012f * H0, false);
                int b0 = springs[k0].BoneIndex, b1 = springs[k1].BoneIndex, b2 = springs[k2].BoneIndex;
                st = V.Count; int n = 14;
                for (int ri = 0; ri <= n; ri++)
                {
                    float u = ri / (float)n, w = wA * Mathf.Lerp(1, 0.8f, u);
                    for (int c = 0; c < 3; c++)
                    {
                        float dth = (c - 1) * w;
                        TorsoW(hT0 - L * u, th0 + dth);
                        float b = Smooth(0.04f, 0.16f, u), s1 = Smooth(0.38f, 0.52f, u), s2 = Smooth(0.68f, 0.82f, u);
                        for (int j = 0; j < wn; j++) ww[j] *= 1 - b;
                        WAdd(b0, b * (1 - s1)); WAdd(b1, b * s1 * (1 - s2)); WAdd(b2, b * s2);
                        Vert(TailP(u, dth, c == 1 ? 0.005f * H0 : 0), u > 0.93f ? scD : sc, Vector4.zero);
                    }
                }
                Grid(st, n + 1, 3, false);
            }

            // ---- Tay áo ----
            for (int side = 0; side < 2; side++)
            {
                bool left = side == 0;
                var bU = left ? HumanBodyBones.LeftUpperArm : HumanBodyBones.RightUpperArm;
                var bL = left ? HumanBodyBones.LeftLowerArm : HumanBodyBones.RightLowerArm;
                var bH = left ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand;
                var bS = left ? HumanBodyBones.LeftShoulder : HumanBodyBones.RightShoulder;
                Vector3 a0 = P(bU), a1 = P(bL), a2 = P(bH);
                Vector3 At(float t) => t < 1 ? Vector3.LerpUnclamped(a0, a1, t) : Vector3.LerpUnclamped(a1, a2, t - 1);
                Vector3 Dir(float t) => Vector3.Slerp((a1 - a0).normalized, (a2 - a1).normalized, Smooth(0.85f, 1.15f, t));
                float tEnd = tp.Sleeve, tStart = -0.18f;
                float lenT = tEnd < 1 ? (a1 - a0).magnitude : (a2 - a1).magnitude;
                float bandT = band / Mathf.Max(1e-4f, lenT);
                float flareStart = tEnd > 1.3f ? 0.75f : tEnd - 0.4f;
                float Rad(float t)
                {
                    float r = LimbR(armR, Mathf.Max(0, t)) + margin + (t < 0.1f ? 0.01f * H0 : 0);
                    float cuff = Mathf.Max(r, tp.Cuff * H0 + r * 0.4f);
                    return Mathf.Lerp(r, cuff, Mathf.Pow(Smooth(flareStart, tEnd, t), 1.4f));
                }
                int sp = -1;
                if (tEnd > 1.3f)
                    sp = AddSpring(bL, -1, At(1.05f), At(tEnd), 0.1f, 0.25f, 0.5f, 28, tp.Cuff * H0 * 0.55f, true);
                rows.Clear();
                int nl = Mathf.Max(5, Mathf.CeilToInt((tEnd - tStart) / 0.12f));
                for (int i = 0; i <= nl; i++) rows.Add(new Row { H = Mathf.Lerp(tStart, tEnd - bandT - 0.01f, i / (float)nl) });
                rows.Add(new Row { H = tEnd - bandT, Kind = 1, GlowV = 0 });
                rows.Add(new Row { H = tEnd, Kind = 1, GlowV = 1 });
                int st = V.Count;
                foreach (var row in rows)
                {
                    float t = row.H; var d = Dir(t);
                    var refv = fwd - d * Vector3.Dot(fwd, d); refv.Normalize(); var sv = Vector3.Cross(refv, d);
                    float R = Rad(t); var ctr = At(t);
                    for (int c = 0; c < NP; c++)
                    {
                        float ph = 2 * Mathf.PI * c / NP;
                        WClear();
                        float wS = 1 - Smooth(-0.18f, 0.12f, t), wLow = Smooth(0.85f, 1.15f, t);
                        float wSp = sp >= 0 ? Smooth(1.15f, tEnd, t) * 0.85f : 0;
                        WAdd(bS, wS * 0.6f); WAdd(HumanBodyBones.UpperChest, wS * 0.4f);
                        WAdd(bU, (1 - wS) * (1 - wLow));
                        WAdd(bL, (1 - wS) * wLow * (1 - wSp));
                        if (sp >= 0) WAdd(springs[sp].BoneIndex, (1 - wS) * wLow * wSp);
                        var g = row.Kind == 1 ? new Vector4(c * 0.5f, row.GlowV, glow, 0) : Vector4.zero;
                        Vert(ctr + (refv * Mathf.Cos(ph) + sv * Mathf.Sin(ph)) * R, row.Kind == 1 ? coatT : coatC, g);
                    }
                }
                Grid(st, rows.Count, NP, true);
            }

            // ---- Giáp tay da: ống ôm cẳng tay, loe nhẹ ở đầu khuỷu, một vòng linh mạch giữa ----
            if (tp.Bracer != null)
            {
                Color32 lc = Col(tp.Bracer), lt = Dark(lc, 0.7f);
                for (int side = 0; side < 2; side++)
                {
                    bool left = side == 0;
                    var bL = left ? HumanBodyBones.LeftLowerArm : HumanBodyBones.RightLowerArm;
                    Vector3 a1 = P(bL), a2 = P(left ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand);
                    var d = (a2 - a1).normalized; float len = (a2 - a1).magnitude;
                    var refv = fwd - d * Vector3.Dot(fwd, d); refv.Normalize(); var sv = Vector3.Cross(refv, d);
                    float t0 = 0.28f, t1 = 0.94f, tm = 0.62f, e = 0.01f, bt = Mathf.Min(0.12f, 0.7f * band / Mathf.Max(1e-4f, len));
                    rows.Clear();
                    rows.Add(new Row { H = t0, Kind = 1 }); rows.Add(new Row { H = t0 + bt, Kind = 1 }); rows.Add(new Row { H = t0 + bt + e });
                    rows.Add(new Row { H = tm - bt * 0.5f - e }); rows.Add(new Row { H = tm - bt * 0.5f, Kind = 2, GlowV = 0 });
                    rows.Add(new Row { H = tm + bt * 0.5f, Kind = 2, GlowV = 1 }); rows.Add(new Row { H = tm + bt * 0.5f + e });
                    rows.Add(new Row { H = t1 - bt - e }); rows.Add(new Row { H = t1 - bt, Kind = 1 }); rows.Add(new Row { H = t1, Kind = 1 });
                    int st = V.Count;
                    WClear(); WAdd(bL, 1);
                    foreach (var row in rows)
                    {
                        float t = row.H, R = LimbR(armR, 1 + t) + 0.011f * H0 + 0.006f * H0 * Smooth(t0 + 0.15f, t0, t);
                        for (int c = 0; c < NP; c++)
                        {
                            float ph = 2 * Mathf.PI * c / NP;
                            var g = row.Kind == 2 ? new Vector4(c * 0.5f, row.GlowV, glow, 0) : Vector4.zero;
                            Vert(a1 + d * (len * t) + (refv * Mathf.Cos(ph) + sv * Mathf.Sin(ph)) * R, row.Kind == 1 ? lt : lc, g);
                        }
                    }
                    Grid(st, rows.Count, NP, true);
                }
            }

            // ---- Giáp vai: vòm kim loại ôm vai, hai lớp chồng nhau, rãnh linh mạch giữa hai lớp và viền mép sáng ----
            if (tp.Pauldron != null)
            {
                Color32 mc = Col(tp.Pauldron), mt = Dark(mc, 0.55f);
                const int NS = 24;
                for (int side = 0; side < 2; side++)
                {
                    bool left = side == 0;
                    var bU = left ? HumanBodyBones.LeftUpperArm : HumanBodyBones.RightUpperArm;
                    var bS = left ? HumanBodyBones.LeftShoulder : HumanBodyBones.RightShoulder;
                    if (!rest.ContainsKey(bS)) bS = HumanBodyBones.UpperChest;
                    var sideV = left ? -right : right;
                    var c0 = P(bU) + up * (0.004f * H0);
                    float R = LimbR(armR, 0.08f) + margin + 0.034f * H0;
                    var ax = (up * 0.78f + sideV * 0.62f).normalized;
                    var e1 = (sideV - ax * Vector3.Dot(sideV, ax)).normalized; // ra ngoài, xuống cánh tay
                    var e2 = Vector3.Cross(ax, e1);                             // để mặt ngoài là mặt trước
                    int st = V.Count;
                    foreach (var pr in PAULDRON)
                        for (int c = 0; c < NS; c++)
                        {
                            float ps = 2 * Mathf.PI * c / NS, cp = Mathf.Cos(ps);
                            // phía ngoài vai phủ sâu xuống cánh tay, phía cổ ngắn
                            float tmax = Mathf.Lerp(40, 92, 0.5f + 0.5f * cp) * Mathf.Deg2Rad, tt = tmax * pr.k;
                            var dir = ax * Mathf.Cos(tt) + (e1 * cp + e2 * Mathf.Sin(ps)) * Mathf.Sin(tt);
                            float o = Vector3.Dot(dir, e1);
                            var p = c0 + (dir + e1 * (0.18f * Mathf.Max(0, o))) * (R * pr.rs);
                            float wArm = 0.3f + 0.45f * Smooth(-0.2f, 0.9f, o);
                            WClear(); WAdd(bU, wArm); WAdd(bS, 1 - wArm);
                            var g = pr.kind > 0 ? new Vector4(c * 0.5f, pr.gv, pr.kind == 2 ? glow : glow * 0.6f, 0) : Vector4.zero;
                            Vert(p, pr.kind > 0 ? mt : mc, g);
                        }
                    Grid(st, PAULDRON.Length, NS, true);
                }
            }

            // ---- Quần túm ống ----
            for (int side = 0; side < 2; side++)
            {
                bool left = side == 0;
                var bT = left ? HumanBodyBones.LeftUpperLeg : HumanBodyBones.RightUpperLeg;
                var bC = left ? HumanBodyBones.LeftLowerLeg : HumanBodyBones.RightLowerLeg;
                var bF = left ? HumanBodyBones.LeftFoot : HumanBodyBones.RightFoot;
                Vector3 a0 = P(bT), a1 = P(bC), a2 = P(bF);
                Vector3 At(float t) => t < 1 ? Vector3.LerpUnclamped(a0, a1, t) : Vector3.LerpUnclamped(a1, a2, t - 1);
                Vector3 Dir(float t) => Vector3.Slerp((a1 - a0).normalized, (a2 - a1).normalized, Smooth(0.85f, 1.15f, t));
                int st = V.Count; int nl = 16; float tS = -0.2f, tE = 1.93f;
                for (int i = 0; i <= nl; i++)
                {
                    float t = Mathf.Lerp(tS, tE, i / (float)nl); var d = Dir(t);
                    var refv = fwd - d * Vector3.Dot(fwd, d); refv.Normalize(); var sv = Vector3.Cross(refv, d);
                    float ease = tp.PantsEase * fit * H0 * Mathf.Lerp(0.5f, 1, Smooth(0, 1.1f, t)) * (1 - Smooth(1.55f, 1.9f, t)) + 0.006f * H0;
                    // Ống quần bao lát cắt chân thật: tâm ở trọng tâm lát cắt, bán kính là khoảng xa nhất từ tâm đó (LegFit). Sát háng
                    // thì giữ ống quanh trục xương như cũ (đỉnh quần phải nằm gọn dưới áo và đai), chuyển dần sang ống ôm chân trong
                    // khoảng 0 tới 0,4 của đùi, là đoạn vạt áo che
                    float tt = Mathf.Max(0, t), wf = Smooth(0, 0.4f, t);
                    float R = Mathf.Lerp(LimbR(legR, tt), LegAt(legRc, side, tt), wf) + ease + (t < 0 ? 0.01f * H0 : 0);
                    var mid = At(t) + LegAt(legC, side, tt) * wf;
                    bool wrap = t > 1.4f;
                    // bậc 0: băng ống chân sọc; bậc khác: ống quần tối dần xuống cổ chân
                    var col = wrap ? (tier == 0 && i % 2 == 1 ? Col(tp.Pants) : low) : pants;
                    for (int c = 0; c < NP; c++)
                    {
                        float ph = 2 * Mathf.PI * c / NP;
                        WClear();
                        float wP = 1 - Smooth(-0.2f, 0.18f, t), wC = Smooth(0.85f, 1.15f, t);
                        WAdd(HumanBodyBones.Hips, wP); WAdd(bT, (1 - wP) * (1 - wC)); WAdd(bC, (1 - wP) * wC);
                        Vert(mid + (refv * Mathf.Cos(ph) + sv * Mathf.Sin(ph)) * R, col, Vector4.zero);
                    }
                }
                Grid(st, nl + 1, NP, true);
                caps.Add((bT, bC, LimbR(legR, 0.5f) + tp.PantsEase * fit * H0));
                caps.Add((bC, bF, LimbR(legR, 1.4f) + tp.PantsEase * fit * H0));
            }

            Commit();
            Body(tier);
            TierNow = tier;
            ApplyGlow();
        }

        /// <summary>Trọng số thân áo theo độ cao: hông → sống lưng → ngực → cổ, hai bên vai theo xương đòn</summary>
        void TorsoW(float h, float th)
        {
            WClear();
            HumanBodyBones pb = HumanBodyBones.Hips, nb = HumanBodyBones.Hips; float k = 0, prevH = float.MinValue; bool found = false;
            foreach (var b in SPINE)
            {
                if (!rest.ContainsKey(b)) continue;
                float hb = H(P(b));
                if (!found && h <= hb) { nb = b; k = prevH == float.MinValue ? 1 : (h - prevH) / Mathf.Max(1e-4f, hb - prevH); found = true; }
                if (!found) { pb = nb = b; prevH = hb; }
            }
            if (!found) k = 0;
            float sh = Smooth(0.45f, 0.95f, Mathf.Abs(Mathf.Sin(th))) * Smooth(hSpine + 0.5f * (hNeck - hSpine), hNeck, h) * 0.55f;
            var sb = Mathf.Sin(th) < 0 ? HumanBodyBones.LeftShoulder : HumanBodyBones.RightShoulder;
            if (!rest.ContainsKey(sb)) sh = 0;
            WAdd(pb, (1 - k) * (1 - sh)); WAdd(nb, k * (1 - sh)); if (sh > 0) WAdd(sb, sh);
        }
        static readonly HumanBodyBones[] SPINE = { HumanBodyBones.Hips, HumanBodyBones.Spine, HumanBodyBones.Chest, HumanBodyBones.UpperChest, HumanBodyBones.Neck };

        int AddSpring(HumanBodyBones parent, int parentSpring, Vector3 pos, Vector3 tail, float stiff, float drag, float grav, float maxDeg, float radius, bool hang)
        {
            Matrix4x4 pm; Transform pt;
            if (parentSpring >= 0) { pm = springs[parentSpring].Rest; pt = springs[parentSpring].Bone; }
            else { pm = rest[parent]; pt = an.GetBoneTransform(parent); }
            var dir = (tail - pos).normalized;
            var rot = Quaternion.LookRotation(dir, Mathf.Abs(Vector3.Dot(dir, fwd)) > 0.9f ? up : fwd);
            var m = Matrix4x4.TRS(pos, rot, Vector3.one);
            var local = pm.inverse * m;
            var go = new GameObject("lo-xo " + springs.Count);
            var t = go.transform; t.SetParent(pt, false);
            t.localPosition = local.GetColumn(3); t.localRotation = local.rotation; t.localScale = local.lossyScale;
            extra.Add(t);
            int bi = boneList.Count; boneList.Add(t); bindList.Add(m.inverse);
            var s = new Spring
            {
                Bone = t, Rest = m, BoneIndex = bi, TailLocal = Quaternion.Inverse(rot) * (tail - pos), LocalRot = t.localRotation,
                Stiff = stiff, Drag = drag, Grav = grav, MaxAng = maxDeg, Radius = radius, Hang = hang,
            };
            springs.Add(s);
            return springs.Count - 1;
        }

        void Clear()
        {
            V.Clear(); C.Clear(); U.Clear(); W.Clear(); T.Clear(); boneList.Clear(); bindList.Clear(); boneIx.Clear(); caps.Clear();
            springs.Clear();
            foreach (var t in extra) if (t != null) Destroy(t.gameObject);
            extra.Clear();
            first = true;
        }

        void Commit()
        {
            if (mesh == null) { mesh = new Mesh { name = "hanfu" }; mesh.indexFormat = IndexFormat.UInt32; owned.Add(mesh); }
            mesh.Clear();
            mesh.SetVertices(V); mesh.SetColors(C); mesh.SetUVs(1, U); mesh.SetTriangles(T, 0);
            // UV0 trắng: _BaseMap mặc định là texture trắng
            var uv0 = new List<Vector2>(V.Count); for (int i = 0; i < V.Count; i++) uv0.Add(Vector2.zero);
            mesh.SetUVs(0, uv0);
            mesh.boneWeights = W.ToArray();
            mesh.bindposes = bindList.ToArray();
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            smr.bones = boneList.ToArray();
            smr.rootBone = an.GetBoneTransform(HumanBodyBones.Hips);
            smr.sharedMesh = mesh;
            // Va chạm: capsule đùi, ống chân
            colA = new Transform[caps.Count]; colB = new Transform[caps.Count]; colR = new float[caps.Count];
            for (int i = 0; i < caps.Count; i++) { colA[i] = an.GetBoneTransform(caps[i].a); colB[i] = an.GetBoneTransform(caps[i].b); colR[i] = caps[i].r; }
        }

        /// <summary>Thân dưới áo: thu vào trong (shader, UV1.w) để da không xuyên áo; áo lót bậc 1+ màu trắng ngà</summary>
        void Body(int tier)
        {
            var tp = TIERS[tier];
            var col = (Color32[])bodyCol0.Clone();
            var flag = new List<Vector4>(col.Length);
            var inner = Col(tp.Inner);
            for (int i = 0; i < col.Length; i++)
            {
                byte r = bodyRole[i]; float f = 0;
                if (r == R_TORSO || r == R_LEG_U || r == R_LEG_L) f = 1;
                else if (r == R_ARM_U) f = tier == 0 ? 0.6f : 1;
                if (tier > 0 && r == R_TORSO && col[i].a < 128) col[i] = inner;
                flag.Add(new Vector4(0, 0, 0, f));
            }
            bodyMesh.colors32 = col;
            bodyMesh.SetUVs(1, flag);
            foreach (var m in bodyMats) if (m != null && m.HasProperty("_Outfit")) m.SetFloat("_Outfit", 1);
        }

        void ApplyGlow()
        {
            var tone = UI.Theme.Of(sect);
            var c = Iso.Hex(tone.Ac2);
            float k = TIERS[Mathf.Clamp(TierNow, 0, TIERS.Length - 1)].Glow * (0.4f + 0.6f * tone.Aura);
            Mat.SetColor("_GlowColor", c); Mat.SetFloat("_Glow", k * 2.2f);
        }

        /// <summary>Gọi mỗi khung từ Hero3D.Draw: đổi bậc áo khi Look đổi, đổi màu linh mạch khi đổi phái</summary>
        public void Sync(Look l, string sect)
        {
            float s = model.lossyScale.x;
            if (Mathf.Abs(s - shrinkScale) > 1e-5f)
            {
                shrinkScale = s;
                foreach (var m in bodyMats) if (m != null && m.HasProperty("_Shrink")) m.SetFloat("_Shrink", 0.014f * H0 * s);
            }
            if (!ReferenceEquals(l, look))
            {
                look = l;
                lookTier = Mathf.Clamp((int)(l?.Gear?.Armor != null && l.Gear.Armor.Length > 0 ? l.Gear.Armor[0] : 0), 0, TIERS.Length - 1);
            }
            int want = ForceTier >= 0 ? Mathf.Min(ForceTier, TIERS.Length - 1) : lookTier;
            if (want != TierNow) Build(want);
            if (sect != this.sect) { this.sect = sect; ApplyGlow(); }
        }
        float shrinkScale = -1; int lookTier;

        /* ---------- Xương lò xo ---------- */

        sealed class Spring
        {
            public Transform Bone; public Matrix4x4 Rest; public int BoneIndex;
            public Vector3 TailLocal; public Quaternion LocalRot;
            public float Stiff, Drag, Grav, MaxAng, Radius; public bool Hang;
            public Vector3 Cur, Prev;
        }

        Transform[] colA = new Transform[0], colB = new Transform[0]; float[] colR = new float[0];
        bool first = true; Vector3 lastRoot;

        void LateUpdate()
        {
            if (springs.Count == 0) return;
            float dt = Mathf.Clamp(Time.unscaledDeltaTime, 1f / 240, 1f / 30), k = dt * 60;
            float s = model.lossyScale.x;
            var g = -root.up;
            var rp = root.position;
            if (first || (rp - lastRoot).sqrMagnitude > 0.25f * H0 * H0 * s * s) Reset();
            lastRoot = rp;
            for (int i = 0; i < springs.Count; i++)
            {
                var sp = springs[i]; var t = sp.Bone;
                t.localRotation = sp.LocalRot;
                var o = t.position; var restTail = t.TransformPoint(sp.TailLocal); var rd = restTail - o; float len = rd.magnitude;
                if (len < 1e-6f) continue;
                var target = sp.Hang ? o + Vector3.Slerp(rd / len, g, 0.5f) * len : restTail;
                var next = sp.Cur + (sp.Cur - sp.Prev) * (1 - sp.Drag) + (target - sp.Cur) * (sp.Stiff * k) + g * (sp.Grav * len * 0.04f * k);
                // va chạm capsule chân
                for (int c = 0; c < colA.Length; c++)
                {
                    if (colA[c] == null || colB[c] == null) continue;
                    Vector3 a = colA[c].position, b = colB[c].position, ab = b - a;
                    float u = Mathf.Clamp01(Vector3.Dot(next - a, ab) / Mathf.Max(1e-8f, ab.sqrMagnitude));
                    var q = a + ab * u; var d = next - q; float rr = (colR[c] + sp.Radius) * s, dm = d.magnitude;
                    if (dm < rr) next = dm > 1e-6f ? q + d / dm * rr : next + (restTail - q).normalized * rr;
                }
                var nd = next - o; float nl = nd.magnitude;
                if (nl < 1e-6f) nd = rd; else nd /= nl;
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

        /* ---------- NPC, quái hình người (Crowd3D): bậc cố định, màu riêng ---------- */

        int tintTier = -1; Color tintRobe, tintTrim; Color32[] tintBuf;

        /// <summary>
        /// Thay Sync cho NPC, quái: dựng bậc tier (chỉ khi đổi), nhuộm màu thân áo thành robe, viền thành trim (thay đúng màu Robe, Trim
        /// của bậc trên lưới áo, giữ đai, quần), linh mạch màu glow nhân glowK. Gọi mỗi khung được (rẻ khi không đổi gì).
        /// </summary>
        public void SyncTint(int tier, Color robe, Color trim, Color glow, float glowK)
        {
            float s = model.lossyScale.x;
            if (Mathf.Abs(s - shrinkScale) > 1e-5f)
            {
                shrinkScale = s;
                foreach (var m in bodyMats) if (m != null && m.HasProperty("_Shrink")) m.SetFloat("_Shrink", 0.014f * H0 * s);
            }
            tier = Mathf.Clamp(tier, 0, TIERS.Length - 1);
            bool rebuilt = false;
            if (tier != TierNow) { Build(tier); rebuilt = true; look = null; }
            if (rebuilt || tier != tintTier || robe != tintRobe || trim != tintTrim)
            {
                tintTier = tier; tintRobe = robe; tintTrim = trim;
                var tp = TIERS[tier];
                Color32 r0 = Col(tp.Robe), t0 = Col(tp.Trim), r1 = Lin(robe), t1 = Lin(trim);
                if (tintBuf == null || tintBuf.Length != C.Count) tintBuf = new Color32[C.Count];
                for (int i = 0; i < C.Count; i++) { var c = C[i]; tintBuf[i] = Same(c, r0) ? r1 : Same(c, t0) ? t1 : c; }
                if (mesh != null && mesh.vertexCount == tintBuf.Length) mesh.colors32 = tintBuf;
                Mat.SetColor("_GlowColor", glow); Mat.SetFloat("_Glow", tp.Glow * glowK * 2.2f);
            }
        }

        static bool Same(Color32 a, Color32 b) => a.r == b.r && a.g == b.g && a.b == b.b;
        static Color32 Lin(Color c) { var l = c.linear; return new Color32((byte)(l.r * 255 + 0.5f), (byte)(l.g * 255 + 0.5f), (byte)(l.b * 255 + 0.5f), 255); }
    }
}
