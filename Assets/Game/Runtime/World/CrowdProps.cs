using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Mũ, râu và binh khí cầm tay của NPC, quái hình người (<see cref="Crowd3D"/>), dựng bằng code theo Look.Hat, Look.Beard, Look.Weapon.
    /// Mỗi người một vật liệu LacKiemToon hai mặt tô màu đỉnh (_Outfit = 1) và tối đa ba lưới cứng: một lưới gắn xương đầu (mũ cộng râu),
    /// một lưới mỗi bàn tay (binh khí; cung và vuốt trái ở tay trái). Lưới dùng chung giữa mọi người cùng kit, cùng kiểu, cùng màu
    /// (bảng <see cref="meshes"/>), nên lấy model từ pool ra chỉ đổi lưới chứ không dựng lại.
    /// Đo đầu (đỉnh sọ, bề ngang, bề dày, cằm) từ các đỉnh thân thuộc xương đầu ở tư thế gốc, nên phải tạo ngay sau Humanoid3D.Build,
    /// trước lần Animate đầu tiên. Thiếu xương hay lưới không đọc được thì phần đó bỏ qua, người vẫn hiện như cũ.
    /// </summary>
    public sealed class CrowdProps : MonoBehaviour
    {
        /// <summary>Giá trị Look.Hat có hình ("long" là dải mạt ngạch trên tóc xõa, "monk" là đầu trọc không mũ)</summary>
        public static readonly HashSet<string> HATS = new HashSet<string>
            { "band", "straw", "hood", "official", "topknot", "long", "mask", "crown", "helmet", "turban", "monk" };
        /// <summary>Giá trị Look.Weapon có hình</summary>
        public static readonly HashSet<string> WEAPONS = new HashSet<string>
            { "blade", "saber", "sword", "axe", "bow", "staff", "claw", "hammer", "spear", "pole", "dagger", "club", "fan" };
        /// <summary>Mũ che hết tóc: người đội dựng không tóc để tóc không đâm xuyên mũ</summary>
        public static bool HidesHair(string hat) => hat == "hood" || hat == "helmet" || hat == "turban" || hat == "monk";

        /// <summary>Số đo đầu theo khung (phải, lên, trước) gốc ở khớp xương đầu, đơn vị model</summary>
        sealed class Head
        {
            /// <summary>Nửa bề ngang, nửa bề dày sọ; tâm sọ; đỉnh sọ, cằm; mặt trước của mặt; đơn vị dọc (chiều cao mặt chia 2,6)</summary>
            public float Rx, Rz, Cx, Cz, Top, Chin, Front, Vu;
        }

        static readonly Dictionary<string, Head> heads = new Dictionary<string, Head>();
        static readonly HashSet<string> headMiss = new HashSet<string>();
        /// <summary>Lưới mũ, râu, binh khí dùng chung; khóa gồm kit, kiểu, màu. Giữ suốt phiên (mỗi lưới vài trăm đỉnh)</summary>
        static readonly Dictionary<string, Mesh> meshes = new Dictionary<string, Mesh>();
        static readonly List<Vector3> tmp = new List<Vector3>();

        Material mat;
        Head head;
        string kit;
        float hm; // chiều cao người, đơn vị model
        MeshFilter headMf, rMf, lMf;
        MeshRenderer headMr, rMr, lMr;
        Transform rT, lT;
        /// <summary>Xương bàn tay phải (tay kéo dây khi giương cung)</summary>
        Transform rHandB;
        Quaternion rSwing, rPole, lPole, lBow, rClaw, lClaw;
        string headKey, wpnKey;

        /// <summary>Gắn vào người vừa dựng (còn ở tư thế gốc). kitKey phân biệt thân nam, nữ. Lỗi thì trả null, người không có mũ, binh khí</summary>
        public static CrowdProps Create(Humanoid3D h, Shader shader, string kitKey)
        {
            if (h == null || shader == null || h.Model == null || h.Anim == null || !h.Anim.isHuman) return null;
            var p = h.gameObject.AddComponent<CrowdProps>();
            try { p.Init(h, shader, kitKey); }
            catch (Exception e) { Debug.LogWarning("[LacKiem] Không dựng được mũ, binh khí cho NPC, quái: " + e.Message); Destroy(p); return null; }
            return p;
        }

        void Init(Humanoid3D h, Shader shader, string kitKey)
        {
            kit = kitKey;
            var model = h.Model; var an = h.Anim;
            mat = new Material(shader) { name = "toon do-deo" }; Quality.Toon(mat);
            mat.SetFloat("_Outfit", 1); mat.SetFloat("_Cull", 0); mat.SetColor("_BaseColor", Color.white);
            h.AddMat(mat);

            Transform B(HumanBodyBones b) => an.GetBoneTransform(b);
            Vector3 L(Transform t) => model.InverseTransformPoint(t.position);
            Transform tHead = B(HumanBodyBones.Head), tHips = B(HumanBodyBones.Hips);
            Transform la = B(HumanBodyBones.LeftUpperArm), ra = B(HumanBodyBones.RightUpperArm);
            if (tHead == null || tHips == null || la == null || ra == null) return;
            var up = (L(tHead) - L(tHips)).normalized;
            var right = L(ra) - L(la); right = (right - up * Vector3.Dot(right, up)).normalized;
            var fwd = Vector3.Cross(right, up);

            // Đầu: neo ở khớp xương đầu, trục theo (phải, lên, trước) của thân
            head = Measure(kitKey, model, tHead, L(tHead), right, up, fwd);
            var lf = B(HumanBodyBones.LeftFoot);
            hm = head != null && lf != null ? Vector3.Dot(L(tHead) - L(lf), up) * 1.06f + head.Top : (L(tHead) - L(tHips)).magnitude * 2.5f;
            if (head != null)
            {
                var a = Anchor("mu", model, tHead, L(tHead), Quaternion.LookRotation(fwd, up));
                headMf = a.gameObject.AddComponent<MeshFilter>(); headMr = Rend(a.gameObject);
            }

            // Tay: neo ở lòng bàn tay; hướng cầm tính ở tư thế gốc (tay dang hay chếch), buông tay xuống thì lưỡi chĩa ra trước
            Hand(model, an, true, fwd, out rT, out rSwing, out rPole, out _, out rClaw);
            Hand(model, an, false, fwd, out lT, out _, out lPole, out lBow, out lClaw);
            rHandB = an.GetBoneTransform(HumanBodyBones.RightHand);
            if (rT != null) { rMf = rT.gameObject.AddComponent<MeshFilter>(); rMr = Rend(rT.gameObject); }
            if (lT != null) { lMf = lT.gameObject.AddComponent<MeshFilter>(); lMr = Rend(lT.gameObject); }
        }

        static Transform Anchor(string name, Transform model, Transform bone, Vector3 pos, Quaternion rot)
        {
            var t = new GameObject(name).transform;
            t.SetParent(model, false);
            t.localPosition = pos; t.localRotation = rot; t.localScale = Vector3.one;
            t.SetParent(bone, true);
            return t;
        }

        MeshRenderer Rend(GameObject go)
        {
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat; mr.enabled = false;
            mr.shadowCastingMode = ShadowCastingMode.Off; mr.receiveShadows = false;
            mr.lightProbeUsage = LightProbeUsage.Off; mr.reflectionProbeUsage = ReflectionProbeUsage.Off;
            return mr;
        }

        /// <summary>
        /// Neo bàn tay và các hướng cầm (xoay cục bộ của neo). d là hướng cẳng tay tới bàn tay ở tư thế gốc; khi buông tay d chỉ xuống đất.
        /// swing: đao kiếm, trục binh khí chếch ra trước và ngược d (buông tay thì mũi hơi ngẩng); pole: gậy, thương dựng ngược d;
        /// bow: cánh cung dọc theo d, lưng cung ra trước; claw: vuốt chĩa theo ngón tay.
        /// </summary>
        void Hand(Transform model, Animator an, bool rightSide, Vector3 fwd, out Transform anchor, out Quaternion swing, out Quaternion pole, out Quaternion bow, out Quaternion claw)
        {
            anchor = null; swing = pole = bow = claw = Quaternion.identity;
            var hand = an.GetBoneTransform(rightSide ? HumanBodyBones.RightHand : HumanBodyBones.LeftHand);
            var arm = an.GetBoneTransform(rightSide ? HumanBodyBones.RightLowerArm : HumanBodyBones.LeftLowerArm);
            if (hand == null || arm == null) return;
            Vector3 ph = model.InverseTransformPoint(hand.position), pa = model.InverseTransformPoint(arm.position);
            var d = ph - pa; float fore = d.magnitude;
            if (fore < 1e-5f) return;
            d /= fore;
            var mid = an.GetBoneTransform(rightSide ? HumanBodyBones.RightMiddleProximal : HumanBodyBones.LeftMiddleProximal);
            var grip = mid != null ? Vector3.Lerp(ph, model.InverseTransformPoint(mid.position), 0.8f) : ph + d * (0.28f * fore);
            var f = (fwd - d * Vector3.Dot(fwd, d)).normalized;
            var n = Vector3.Cross(f, d).normalized; if (!rightSide) n = -n;
            Quaternion Loc(Vector3 z, Vector3 y) => Quaternion.Inverse(hand.rotation) * (model.rotation * Quaternion.LookRotation(z, y));
            anchor = Anchor(rightSide ? "tay-phai" : "tay-trai", model, hand, grip, Quaternion.identity);
            var aSwing = (f * Mathf.Cos(25 * Mathf.Deg2Rad) - d * Mathf.Sin(25 * Mathf.Deg2Rad)).normalized;
            var aPole = (-d * Mathf.Cos(12 * Mathf.Deg2Rad) + f * Mathf.Sin(12 * Mathf.Deg2Rad)).normalized;
            swing = Loc(-n, aSwing);
            pole = Loc(-n, aPole);
            bow = Loc(Vector3.Cross(f, -d).normalized, -d);
            claw = Loc(-n, (d * 0.94f + f * 0.34f).normalized);
        }

        /// <summary>Đo đầu từ các đỉnh thân có xương trội thuộc xương đầu; kết quả dùng chung cho mọi người cùng kit</summary>
        static Head Measure(string kitKey, Transform model, Transform tHead, Vector3 origin, Vector3 right, Vector3 up, Vector3 fwd)
        {
            if (heads.TryGetValue(kitKey, out var hd)) return hd;
            if (headMiss.Contains(kitKey)) return null;
            SkinnedMeshRenderer body = null; int most = 0;
            foreach (var s in model.GetComponentsInChildren<SkinnedMeshRenderer>(false))
            {
                var nm = s.gameObject.name;
                if (s.sharedMesh == null || !s.sharedMesh.isReadable || nm.StartsWith("Hair_", StringComparison.Ordinal) || nm.StartsWith("Eye", StringComparison.Ordinal)) continue;
                if (s.sharedMesh.vertexCount > most) { most = s.sharedMesh.vertexCount; body = s; }
            }
            tmp.Clear();
            if (body != null)
            {
                var m = body.sharedMesh; var bones = body.bones; var bp = m.bindposes; var bw = m.boneWeights; var v = m.vertices;
                if (bw.Length == v.Length && bp.Length == bones.Length)
                {
                    var isHead = new bool[bones.Length]; var mx = new Matrix4x4[bones.Length]; var toModel = model.worldToLocalMatrix;
                    for (int i = 0; i < bones.Length; i++)
                    {
                        isHead[i] = bones[i] != null && bones[i].IsChildOf(tHead);
                        if (isHead[i]) mx[i] = toModel * bones[i].localToWorldMatrix * bp[i];
                    }
                    for (int i = 0; i < v.Length; i++)
                    {
                        var w = bw[i]; int bi = w.boneIndex0; float wm = w.weight0;
                        if (w.weight1 > wm) { bi = w.boneIndex1; wm = w.weight1; }
                        if (w.weight2 > wm) { bi = w.boneIndex2; wm = w.weight2; }
                        if (w.weight3 > wm) bi = w.boneIndex3;
                        if (bi < 0 || bi >= bones.Length || !isHead[bi]) continue;
                        var p = mx[bi].MultiplyPoint3x4(v[i]) - origin;
                        tmp.Add(new Vector3(Vector3.Dot(p, right), Vector3.Dot(p, up), Vector3.Dot(p, fwd)));
                    }
                }
            }
            if (tmp.Count < 12)
            {
                headMiss.Add(kitKey);
                Debug.LogWarning($"[LacKiem] Không đo được đầu của thân {kitKey} (lưới chưa bật Read/Write hoặc thiếu xương đầu): NPC, quái không có mũ, râu.");
                return null;
            }
            float x0 = float.MaxValue, x1 = float.MinValue, z0 = float.MaxValue, z1 = float.MinValue, top = float.MinValue;
            foreach (var p in tmp) { x0 = Mathf.Min(x0, p.x); x1 = Mathf.Max(x1, p.x); z0 = Mathf.Min(z0, p.z); z1 = Mathf.Max(z1, p.z); top = Mathf.Max(top, p.y); }
            float depth = Mathf.Max(1e-4f, z1 - z0), rx = Mathf.Max(1e-4f, (x1 - x0) * 0.5f);
            // Cằm: điểm thấp nhất trong phần tư phía trước của đầu (cổ thuộc xương cổ nên không lẫn vào)
            float chin = float.MaxValue;
            foreach (var p in tmp) if (p.z > z0 + 0.72f * depth) chin = Mathf.Min(chin, p.y);
            // Chặn theo tỉ lệ đầu người để số đo lạ (tai dài, cổ dính vào đầu) không làm mũ, râu lệch xa
            chin = Mathf.Clamp(chin, top - 3.4f * rx, top - 2.1f * rx);
            hd = new Head
            {
                Rx = rx, Rz = depth * 0.47f, Cx = (x0 + x1) * 0.5f, Cz = z0 + depth * 0.47f, Top = top, Chin = chin, Front = z0 + 0.88f * depth,
                Vu = (top - chin) / 2.6f,
            };
            heads[kitKey] = hd;
            tmp.Clear();
            return hd;
        }

        /* ---------- Đổi theo Look ---------- */

        /// <summary>
        /// Đặt mũ, râu, binh khí. hKey, wKey là khóa đã ghép sẵn (kiểu cộng màu, Crowd3D tính một lần cho mỗi loại quái, NPC); null là
        /// không có. Gọi lúc lấy model ra dùng; khóa không đổi thì không làm gì.
        /// </summary>
        public void Apply(string hKey, string hat, bool beard, string wKey, string weapon, Color c1, Color c2, Color c3, Color hair)
        {
            if (hKey != headKey)
            {
                headKey = hKey;
                Mesh m = null;
                if (hKey != null && head != null && headMf != null)
                {
                    string k = kit + "|" + hKey;
                    if (!meshes.TryGetValue(k, out m)) meshes[k] = m = HeadMesh(head, hat, beard, c1, c2, c3, hair, k);
                }
                if (headMf != null) { headMf.sharedMesh = m; headMr.enabled = m != null; }
            }
            if (wKey != wpnKey)
            {
                wpnKey = wKey;
                Mesh r = null, l = null; Quaternion rq = rSwing, lq = lPole;
                if (wKey != null && weapon != null)
                {
                    string k = kit + "|" + wKey;
                    if (!meshes.TryGetValue(k, out var w)) meshes[k] = w = WeaponMesh(weapon, hm, c2, c3, k);
                    switch (weapon)
                    {
                        case "bow": l = w; lq = lBow; break;
                        case "claw": r = w; l = w; rq = rClaw; lq = lClaw; break;
                        case "staff": case "spear": case "pole": r = w; rq = rPole; break;
                        default: r = w; rq = rSwing; break;
                    }
                }
                if (rMf != null) { rMf.sharedMesh = r; rMr.enabled = r != null; if (r != null) rT.localRotation = rq; }
                if (lMf != null) { lMf.sharedMesh = l; lMr.enabled = l != null; if (l != null) lT.localRotation = lq; }
            }
        }

        /* ---------- Giương cung ---------- */

        /// <summary>
        /// Mức giương cung (0 cung theo bàn tay trái như lúc dựng, 1 cung dựng đứng hướng theo mũi tên): giương lên trong 0,12 giây, hạ xuống
        /// trong 0,3 giây vì động tác bắn còn vươn tay một lúc sau khi đòn xong (ảnh soi 28/12/2026) [Đ]
        /// </summary>
        float bowAim;

        /// <summary>
        /// Giương cung lúc bắn như người chơi (Humanoid3D.AimBow; chủ dự án 28/12/2026: người chơi thật, người chơi ảo, NPC cầm cung đều như
        /// nhau). Cung dựng bằng code nằm dọc cẳng tay theo tư thế gốc, nên lúc tung đòn bắn (tay vươn ra trước) cung nằm ngang dọc theo tay.
        /// Lúc on xoay neo tay trái cho thân cung (trục Y của lưới) dựng theo chiều đứng của người, lưng cung (+X) chĩa theo hướng từ tay phải
        /// sang tay trái (hai tay sát nhau hay xếp theo chiều đứng thì theo hướng mặt), dây về phía người bắn. Gọi mỗi khung sau Animate [Đ]
        /// </summary>
        public void AimBow(bool on, float dt)
        {
            if (lT == null || lMf == null || lMf.sharedMesh == null || wpnKey == null || !wpnKey.StartsWith("bow", StringComparison.Ordinal)) { bowAim = 0; return; }
            bowAim = Mathf.MoveTowards(bowAim, on ? 1 : 0, dt / (on ? 0.12f : 0.3f));
            if (bowAim <= 0) { if (lT.localRotation != lBow) lT.localRotation = lBow; return; }
            var up = transform.up;
            Vector3 d = rHandB != null ? lT.position - rHandB.position : Vector3.zero;
            float min = 0.1f * hm * transform.lossyScale.y;
            if (d.sqrMagnitude < min * min || Mathf.Abs(Vector3.Dot(d.normalized, up)) > 0.7f) d = transform.forward;
            d.Normalize();
            var r = up - d * Vector3.Dot(up, d); if (r.sqrMagnitude < 1e-6f) r = transform.right;
            r.Normalize();
            var aim = Quaternion.LookRotation(Vector3.Cross(d, r), r);
            lT.rotation = Quaternion.Slerp(lT.parent.rotation * lBow, aim, bowAim);
        }

        /* ---------- Lưới mũ, râu ---------- */

        static readonly Color STRAW = Iso.Hex("#d9bd7a"), STRAW_DARK = Iso.Hex("#a8894e"), BLACK = Iso.Hex("#1d1c22"), GOLD = Iso.Hex("#eec44a"),
            STEEL = Iso.Hex("#b9c3cd"), IRON = Iso.Hex("#6f7480"), WOOD = Iso.Hex("#6b4a30"), DARK = Iso.Hex("#3b3330"), BONE = Iso.Hex("#ddd5bd"),
            RED = Iso.Hex("#b3302a");

        static Mesh HeadMesh(Head h, string hat, bool beard, Color c1, Color c2, Color c3, Color hair, string name)
        {
            var b = new MeshKit();
            // Trục xoay của mũ: tâm sọ; bán kính theo nửa bề ngang (x) và nửa bề dày (z) của sọ; y tính từ đỉnh sọ xuống theo đơn vị Vu
            b.Frame(new Vector3(h.Cx, h.Top, h.Cz), h.Rx, h.Vu, h.Rz);
            var inside = new Vector3(0, -1.2f, 0);
            switch (hat)
            {
                case "band": // khăn buộc trán, nút và hai đuôi khăn sau gáy
                    b.Lathe(new[] { 1.1f, 1.18f, 1.18f, 1.1f }, new[] { -1.02f, -0.94f, -0.7f, -0.62f }, 14, c3, inside);
                    b.Box(new Vector3(0, -0.82f, -1.22f), new Vector3(0.16f, 0.14f, 0.1f), Quaternion.identity, c3);
                    b.Box(new Vector3(-0.14f, -1.25f, -1.24f), new Vector3(0.07f, 0.34f, 0.03f), Quaternion.Euler(-12, 0, -14), Dim(c3, 0.85f));
                    b.Box(new Vector3(0.14f, -1.2f, -1.24f), new Vector3(0.07f, 0.3f, 0.03f), Quaternion.Euler(-12, 0, 14), Dim(c3, 0.85f));
                    break;
                case "long": // mạt ngạch: dải lụa mảnh ngang trán, một hạt ngọc giữa trán
                    b.Lathe(new[] { 1.1f, 1.13f, 1.1f }, new[] { -0.92f, -0.82f, -0.72f }, 14, c3, inside);
                    b.Box(new Vector3(0, -0.82f, 1.14f), new Vector3(0.09f, 0.09f, 0.05f), Quaternion.Euler(0, 0, 45), Color.Lerp(c3, Color.white, 0.45f));
                    break;
                case "straw": // nón lá chóp nhọn, vành rộng, viền sẫm
                    b.Lathe(new[] { 1.98f, 1.88f }, new[] { -0.64f, -0.6f }, 16, STRAW_DARK, new Vector3(0, -3, 0));
                    b.Lathe(new[] { 1.88f, 1.1f, 0.16f, 0.001f }, new[] { -0.6f, -0.08f, 0.52f, 0.58f }, 16, STRAW, new Vector3(0, -3, 0));
                    break;
                case "hood": // mũ trùm vải phủ sọ, gáy, hai má, hở mặt
                    b.Lathe(new[] { 0.001f, 0.62f, 1.05f, 1.22f }, new[] { 0.2f, 0.12f, -0.22f, -0.62f }, 14, Dim(c1, 0.82f), inside);
                    b.Lathe(new[] { 1.22f, 1.26f, 1.22f, 1.3f }, new[] { -0.62f, -1.3f, -2.1f, -2.95f }, 14, Dim(c1, 0.82f), inside, 150, 390);
                    b.Lathe(new[] { 1.24f, 1.3f }, new[] { -0.62f, -0.5f }, 14, Dim(c2, 0.9f), inside, 30, 150);
                    break;
                case "official": // mũ quan: chỏm thấp phía trước, khối cao phía sau, hai cánh chuồn ngang, miếng ngọc giữa trán
                    b.Lathe(new[] { 0.001f, 0.72f, 1.12f, 1.2f, 1.18f }, new[] { 0.3f, 0.24f, -0.08f, -0.6f, -0.78f }, 14, BLACK, inside);
                    b.Box(new Vector3(0, 0.38f, -0.42f), new Vector3(0.62f, 0.36f, 0.36f), Quaternion.identity, BLACK);
                    b.Box(new Vector3(-1.95f, -0.3f, -0.95f), new Vector3(0.95f, 0.1f, 0.03f), Quaternion.Euler(0, 0, 4), BLACK);
                    b.Box(new Vector3(1.95f, -0.3f, -0.95f), new Vector3(0.95f, 0.1f, 0.03f), Quaternion.Euler(0, 0, -4), BLACK);
                    b.Box(new Vector3(0, -0.5f, 1.2f), new Vector3(0.13f, 0.13f, 0.04f), Quaternion.identity, c3);
                    break;
                case "topknot": // búi tóc trên đỉnh, phát quan nhỏ và trâm cài ngang
                    b.Lathe(new[] { 0.56f, 0.62f, 0.48f, 0.001f }, new[] { -0.1f, 0.16f, 0.4f, 0.48f }, 10, hair, inside);
                    b.Lathe(new[] { 0.4f, 0.42f, 0.3f, 0.001f }, new[] { 0.3f, 0.7f, 0.8f, 0.8f }, 8, Color.Lerp(c3, STEEL, 0.35f), inside);
                    b.Box(new Vector3(0, 0.5f, 0), new Vector3(0.85f, 0.035f, 0.035f), Quaternion.identity, c3);
                    break;
                case "mask": // khăn che nửa mặt dưới, dây buộc quanh đầu
                    b.Lathe(new[] { 1.1f, 1.17f, 0.96f, 0.66f }, new[] { -1.3f, -1.75f, -2.35f, -2.72f }, 14, Dim(c2, 0.7f), inside, 10, 170);
                    b.Lathe(new[] { 1.1f, 1.12f, 1.1f }, new[] { -1.42f, -1.34f, -1.26f }, 14, Dim(c2, 0.55f), inside);
                    break;
                case "crown": // vương miện: vành vàng, sáu mũi nhọn, ngọc trước trán
                    b.Lathe(new[] { 1.06f, 1.14f, 1.16f, 1.08f }, new[] { -0.8f, -0.72f, -0.36f, -0.3f }, 14, GOLD, inside);
                    for (int i = 0; i < 6; i++)
                    {
                        float a = (i * 60 + 90) * Mathf.Deg2Rad; var p = new Vector3(Mathf.Cos(a) * 1.12f, -0.34f, Mathf.Sin(a) * 1.12f);
                        b.Cone(p, p + new Vector3(Mathf.Cos(a) * 0.06f, i == 0 ? 0.62f : 0.42f, Mathf.Sin(a) * 0.06f), 0.17f, 5, GOLD);
                    }
                    b.Box(new Vector3(0, -0.55f, 1.18f), new Vector3(0.12f, 0.12f, 0.05f), Quaternion.Euler(0, 0, 45), c3);
                    break;
                case "helmet": // mũ trụ lính: chỏm sắt, vành, che gáy, chóp và ngù đỏ
                    b.Lathe(new[] { 0.001f, 0.66f, 1.08f, 1.2f, 1.26f }, new[] { 0.3f, 0.2f, -0.14f, -0.62f, -0.84f }, 14, IRON, inside);
                    b.Lathe(new[] { 1.26f, 1.34f }, new[] { -0.84f, -0.9f }, 14, Color.Lerp(c3, STEEL, 0.5f), inside);
                    b.Lathe(new[] { 1.24f, 1.34f }, new[] { -0.84f, -2.0f }, 14, Dim(c1, 0.7f), inside, 160, 380);
                    b.Cone(new Vector3(0, 0.26f, 0), new Vector3(0, 0.78f, 0), 0.2f, 6, IRON);
                    b.Cone(new Vector3(0, 0.98f, 0), new Vector3(0, 0.58f, -0.1f), 0.3f, 6, RED);
                    break;
                case "turban": // khăn vấn: hai vòng vải quấn phồng quanh đầu
                    b.Lathe(new[] { 1.1f, 1.32f, 1.36f, 1.22f }, new[] { -0.95f, -0.8f, -0.45f, -0.2f }, 14, c1, inside);
                    b.Lathe(new[] { 1.22f, 1.18f, 0.8f, 0.001f }, new[] { -0.2f, 0.06f, 0.3f, 0.34f }, 14, Dim(c1, 0.88f), inside);
                    b.Box(new Vector3(0, -0.56f, 1.36f), new Vector3(0.11f, 0.11f, 0.05f), Quaternion.Euler(0, 0, 45), c3);
                    break;
            }
            if (beard)
            {
                // Râu dài kiểu kiếm hiệp: mảng râu ôm hàm từ ngang miệng, thuôn dần xuống một chòm trước ngực; ria hai bên mép
                float chin = (h.Chin - h.Top) / h.Vu, fz = (h.Front - h.Cz) / h.Rz;
                var bin = new Vector3(0, chin + 0.3f, 0);
                b.LatheOff(new[] { 0.93f, 0.9f, 0.5f, 0.24f, 0.03f }, new[] { chin + 0.6f, chin + 0.05f, chin - 0.45f, chin - 0.85f, chin - 1.15f },
                    new[] { 0, 0.06f, fz * 0.55f, fz * 0.8f, fz * 0.95f }, 10, hair, bin, 35, 145);
                b.Box(new Vector3(-0.2f, chin + 0.72f, fz + 0.12f), new Vector3(0.17f, 0.045f, 0.04f), Quaternion.Euler(0, 0, 16), hair);
                b.Box(new Vector3(0.2f, chin + 0.72f, fz + 0.12f), new Vector3(0.17f, 0.045f, 0.04f), Quaternion.Euler(0, 0, -16), hair);
            }
            return b.Build(name);
        }

        static Color Dim(Color c, float k) => new Color(c.r * k, c.g * k, c.b * k, 1);

        /* ---------- Lưới binh khí ---------- */

        /// <summary>Binh khí cầm tay: trục +Y (mũi ở +Y), lưỡi sắc phía +X, gốc ở chỗ nắm. h là chiều cao người (đơn vị model)</summary>
        static Mesh WeaponMesh(string kind, float h, Color c2, Color c3, string name)
        {
            var b = new MeshKit();
            b.Frame(Vector3.zero, h, h, h);
            var brass = Color.Lerp(c3, Iso.Hex("#9c8452"), 0.5f);
            switch (kind)
            {
                case "bow":
                {
                    // Cánh cung cong (lưng cung về +X), dây thẳng nối hai đầu
                    const int N = 8; float R = 0.31f / Mathf.Sin(50 * Mathf.Deg2Rad), sx = -R * (1 - Mathf.Cos(50 * Mathf.Deg2Rad));
                    Vector3 prev = Vector3.zero;
                    for (int i = 0; i <= N; i++)
                    {
                        float a = Mathf.Lerp(-50, 50, i / (float)N) * Mathf.Deg2Rad;
                        var p = new Vector3(R * (Mathf.Cos(a) - 1), R * Mathf.Sin(a), 0);
                        if (i > 0) b.Rod(prev, p, i == N / 2 || i == N / 2 + 1 ? 0.014f : 0.01f, 5, i == N / 2 || i == N / 2 + 1 ? DARK : WOOD);
                        prev = p;
                    }
                    b.Rod(new Vector3(sx, -0.31f, 0), new Vector3(sx, 0.31f, 0), 0.003f, 3, BONE);
                    break;
                }
                case "staff": // trượng: cán gỗ dài chạm đất, đầu trượng có ngọc
                    b.Rod(new Vector3(0, -0.42f, 0), new Vector3(0, 0.6f, 0), 0.011f, 6, WOOD);
                    b.Lathe(new[] { 0.001f, 0.03f, 0.036f, 0.022f, 0.001f }, new[] { 0.7f, 0.68f, 0.645f, 0.61f, 0.6f }, 8, c3, new Vector3(0, 0.65f, 0));
                    b.Lathe(new[] { 0.016f, 0.02f, 0.016f }, new[] { 0.57f, 0.585f, 0.6f }, 6, brass, new Vector3(0, 0.58f, 0));
                    break;
                case "pole": // gậy trơn dài, hai đầu bịt sắt
                    b.Rod(new Vector3(0, -0.42f, 0), new Vector3(0, 0.56f, 0), 0.012f, 6, WOOD);
                    b.Rod(new Vector3(0, 0.5f, 0), new Vector3(0, 0.57f, 0), 0.015f, 6, IRON);
                    b.Rod(new Vector3(0, -0.43f, 0), new Vector3(0, -0.37f, 0), 0.015f, 6, IRON);
                    break;
                case "spear": // thương: cán dài, mũi thép, ngù đỏ
                    b.Rod(new Vector3(0, -0.42f, 0), new Vector3(0, 0.6f, 0), 0.01f, 6, WOOD);
                    b.Prism(new[] { new Vector2(-0.022f, 0.6f), new Vector2(0.022f, 0.6f), new Vector2(0.014f, 0.7f), new Vector2(0, 0.76f), new Vector2(-0.014f, 0.7f) }, 0.007f, STEEL);
                    b.Cone(new Vector3(0, 0.6f, 0), new Vector3(0, 0.52f, 0), 0.028f, 6, RED);
                    break;
                case "axe": // rìu: cán gỗ, lưỡi bán nguyệt một bên, mép lưỡi sáng
                    b.Rod(new Vector3(0, -0.1f, 0), new Vector3(0, 0.4f, 0), 0.011f, 6, WOOD);
                    b.Prism(new[] { new Vector2(0.006f, 0.25f), new Vector2(0.1f, 0.2f), new Vector2(0.1f, 0.42f), new Vector2(0.006f, 0.37f) }, 0.009f, IRON);
                    b.Prism(new[] { new Vector2(0.1f, 0.2f), new Vector2(0.128f, 0.26f), new Vector2(0.136f, 0.31f), new Vector2(0.128f, 0.36f), new Vector2(0.1f, 0.42f) }, 0.006f, STEEL);
                    b.Box(new Vector3(-0.02f, 0.31f, 0), new Vector3(0.02f, 0.035f, 0.012f), Quaternion.identity, IRON);
                    break;
                case "hammer": // búa: cán gỗ, đầu búa sắt vuông, đai đồng
                    b.Rod(new Vector3(0, -0.08f, 0), new Vector3(0, 0.3f, 0), 0.012f, 6, WOOD);
                    b.Box(new Vector3(0, 0.33f, 0), new Vector3(0.075f, 0.045f, 0.045f), Quaternion.identity, IRON);
                    b.Box(new Vector3(0, 0.33f, 0), new Vector3(0.02f, 0.05f, 0.05f), Quaternion.identity, brass);
                    break;
                case "club": // côn gỗ ngắn, hai đầu bịt đồng
                    b.Rod(new Vector3(0, -0.08f, 0), new Vector3(0, 0.36f, 0), 0.014f, 6, WOOD);
                    b.Rod(new Vector3(0, 0.3f, 0), new Vector3(0, 0.37f, 0), 0.018f, 6, brass);
                    break;
                case "claw": // vuốt: ba móng cong nhẹ chĩa theo ngón tay
                    for (int i = -1; i <= 1; i++)
                        b.Cone(new Vector3(0.012f, 0.03f, i * 0.02f), new Vector3(0.03f, 0.15f, i * 0.03f), 0.014f, 4, BONE);
                    break;
                case "fan": // quạt xếp mở: nan gỗ, mặt quạt
                    b.Prism(new[] { new Vector2(0, 0), new Vector2(0.14f, 0.12f), new Vector2(0.09f, 0.2f), new Vector2(0, 0.23f), new Vector2(-0.09f, 0.2f), new Vector2(-0.14f, 0.12f) }, 0.003f, Color.Lerp(c3, Color.white, 0.4f));
                    b.Rod(new Vector3(0, -0.03f, 0), new Vector3(0, 0.06f, 0), 0.008f, 5, DARK);
                    break;
                case "dagger": // dao găm
                    Hilt(b, DARK, brass, 0.035f);
                    b.Prism(new[] { new Vector2(-0.014f, 0.06f), new Vector2(0.016f, 0.06f), new Vector2(0.014f, 0.2f), new Vector2(0, 0.25f), new Vector2(-0.01f, 0.2f) }, 0.006f, STEEL);
                    break;
                case "sword": // kiếm thẳng hai lưỡi, đốc chữ thập
                    Hilt(b, DARK, brass, 0.05f);
                    b.Prism(new[] { new Vector2(-0.017f, 0.07f), new Vector2(0.017f, 0.07f), new Vector2(0.015f, 0.44f), new Vector2(0, 0.5f), new Vector2(-0.015f, 0.44f) }, 0.006f, STEEL);
                    break;
                default: // đao (blade, saber): một lưỡi bản rộng, mũi vát, sống dày
                    Hilt(b, DARK, brass, 0.034f);
                    b.Prism(new[] { new Vector2(-0.014f, 0.07f), new Vector2(0.03f, 0.07f), new Vector2(0.05f, 0.34f), new Vector2(0.03f, 0.44f), new Vector2(-0.022f, 0.47f), new Vector2(-0.02f, 0.3f) }, 0.007f, STEEL);
                    break;
            }
            return b.Build(name);
        }

        /// <summary>Chuôi quấn, núm chuôi và đốc ngang (nửa bề ngang guard)</summary>
        static void Hilt(MeshKit b, Color grip, Color metal, float guard)
        {
            b.Rod(new Vector3(0, -0.07f, 0), new Vector3(0, 0.06f, 0), 0.01f, 6, grip);
            b.Rod(new Vector3(0, -0.085f, 0), new Vector3(0, -0.068f, 0), 0.014f, 6, metal);
            b.Box(new Vector3(0, 0.065f, 0), new Vector3(guard, 0.008f, 0.014f), Quaternion.identity, metal);
        }
    }

    /// <summary>
    /// Gom lưới cứng dựng bằng code cho đồ gắn ngoài (mũ, râu, binh khí của <see cref="CrowdProps"/>, đuôi và càng bọ cạp của Beast3D).
    /// Màu đỉnh tuyến tính, a = 1 (LacKiemToon _Outfit = 1 lấy màu đỉnh). Mỗi tam giác tự lật cho mặt trước quay ra xa điểm "trong" của khối,
    /// nên lượt viền (Cull Front) và độ tối mặt trong của shader luôn đúng chiều. Tọa độ nhập theo khung <see cref="Frame"/>.
    /// </summary>
    internal sealed class MeshKit
    {
        readonly List<Vector3> v = new List<Vector3>(); readonly List<Color32> c = new List<Color32>(); readonly List<int> t = new List<int>();
        Vector3 org, k = Vector3.one;

        /// <summary>Khung nhập: điểm (x, y, z) thành origin + (x·sx, y·sy, z·sz)</summary>
        public void Frame(Vector3 origin, float sx, float sy, float sz) { org = origin; k = new Vector3(sx, sy, sz); }

        Vector3 P(Vector3 p) => org + Vector3.Scale(p, k);
        static Color32 Lin(Color col) { var l = col.linear; return new Color32((byte)(Mathf.Clamp01(l.r) * 255 + 0.5f), (byte)(Mathf.Clamp01(l.g) * 255 + 0.5f), (byte)(Mathf.Clamp01(l.b) * 255 + 0.5f), 255); }
        int Add(Vector3 p, Color32 col) { v.Add(P(p)); c.Add(col); return v.Count - 1; }

        /// <summary>Tam giác với mặt trước quay ra xa điểm inside (tọa độ đã qua khung)</summary>
        void Tri(int a, int b, int d, Vector3 inside)
        {
            var n = Vector3.Cross(v[b] - v[a], v[d] - v[a]);
            if (Vector3.Dot(n, (v[a] + v[b] + v[d]) / 3 - inside) < 0) { int s = b; b = d; d = s; }
            t.Add(a); t.Add(b); t.Add(d);
        }

        /// <summary>Mặt tròn xoay quanh trục Y của khung: vòng i có bán kính r[i] ở độ cao y[i]; chỉ dựng cung từ a0 đến a1 độ (0 là +X, 90 là +Z)</summary>
        public void Lathe(float[] r, float[] y, int seg, Color col, Vector3 inside, float a0 = 0, float a1 = 360) => LatheOff(r, y, null, seg, col, inside, a0, a1);

        /// <summary>Như Lathe, thêm độ lệch tâm theo Z của từng vòng (zc)</summary>
        public void LatheOff(float[] r, float[] y, float[] zc, int seg, Color col, Vector3 inside, float a0 = 0, float a1 = 360)
        {
            bool full = a1 - a0 >= 359.9f; int cols = full ? seg : seg + 1, start = v.Count; var c32 = Lin(col); var ins = P(inside);
            for (int i = 0; i < r.Length; i++)
                for (int j = 0; j < cols; j++)
                {
                    float a = Mathf.Lerp(a0, a1, j / (float)seg) * Mathf.Deg2Rad;
                    Add(new Vector3(Mathf.Cos(a) * r[i], y[i], Mathf.Sin(a) * r[i] + (zc != null ? zc[i] : 0)), c32);
                }
            for (int i = 0; i + 1 < r.Length; i++)
                for (int j = 0; j < seg; j++)
                {
                    int p0 = start + i * cols + j, p1 = start + i * cols + (j + 1) % cols, q0 = p0 + cols, q1 = p1 + cols;
                    if (r[i] > 0.002f) Tri(p0, q0, p1, ins);
                    if (r[i + 1] > 0.002f) Tri(p1, q0, q1, ins);
                }
        }

        /// <summary>Hộp tâm ctr, nửa cạnh half, xoay q (trong khung, trước khi nhân tỉ lệ khung)</summary>
        public void Box(Vector3 ctr, Vector3 half, Quaternion q, Color col)
        {
            var c32 = Lin(col); var ins = P(ctr);
            for (int axis = 0; axis < 3; axis++)
                for (int side = -1; side <= 1; side += 2)
                {
                    Vector3 n = Vector3.zero, u = Vector3.zero, w = Vector3.zero;
                    n[axis] = side * half[axis]; u[(axis + 1) % 3] = half[(axis + 1) % 3]; w[(axis + 2) % 3] = half[(axis + 2) % 3];
                    int a = Add(ctr + q * (n - u - w), c32), b = Add(ctr + q * (n + u - w), c32), d = Add(ctr + q * (n + u + w), c32), e = Add(ctr + q * (n - u + w), c32);
                    Tri(a, b, d, ins); Tri(a, d, e, ins);
                }
        }

        /// <summary>Tấm đa giác lồi trong mặt XY, dày th về hai phía Z (lưỡi đao, kiếm, rìu)</summary>
        public void Prism(Vector2[] poly, float th, Color col)
        {
            var c32 = Lin(col); Vector2 m = Vector2.zero; foreach (var p in poly) m += p; m /= poly.Length;
            var ins = P(new Vector3(m.x, m.y, 0)); int n = poly.Length;
            for (int side = -1; side <= 1; side += 2)
            {
                int s = v.Count;
                foreach (var p in poly) Add(new Vector3(p.x, p.y, side * th), c32);
                for (int i = 1; i + 1 < n; i++) Tri(s, s + i, s + i + 1, ins);
            }
            for (int i = 0; i < n; i++)
            {
                Vector2 p = poly[i], q = poly[(i + 1) % n];
                int a = Add(new Vector3(p.x, p.y, -th), c32), b = Add(new Vector3(q.x, q.y, -th), c32), d = Add(new Vector3(q.x, q.y, th), c32), e = Add(new Vector3(p.x, p.y, th), c32);
                Tri(a, b, d, ins); Tri(a, d, e, ins);
            }
        }

        /// <summary>Nón đáy tròn bán kính r ở from, đỉnh ở to (r theo trục x của khung)</summary>
        public void Cone(Vector3 from, Vector3 to, float r, int seg, Color col) => Tube(from, to, r, 0, seg, col);

        /// <summary>Thanh tròn bán kính r từ from tới to, bịt hai đầu</summary>
        public void Rod(Vector3 from, Vector3 to, float r, int seg, Color col) => Tube(from, to, r, r, seg, col);

        void Tube(Vector3 from, Vector3 to, float r0, float r1, int seg, Color col)
        {
            var c32 = Lin(col); var ax = (to - from).normalized;
            var u = Vector3.Cross(ax, Mathf.Abs(ax.y) < 0.9f ? Vector3.up : Vector3.right).normalized; var w = Vector3.Cross(ax, u);
            var ins = P((from + to) * 0.5f); int s = v.Count;
            // Bán kính nhập theo đơn vị x của khung; khung không đều (mũ) thì chia lại cho các trục khác
            Vector3 R(Vector3 d, float r) => new Vector3(d.x * r, d.y * r * k.x / k.y, d.z * r * k.x / k.z);
            for (int j = 0; j < seg; j++)
            {
                float a = j * Mathf.PI * 2 / seg; var d = u * Mathf.Cos(a) + w * Mathf.Sin(a);
                Add(from + R(d, r0), c32); Add(to + R(d, r1), c32);
            }
            int c0 = Add(from, c32), c1 = Add(to, c32);
            for (int j = 0; j < seg; j++)
            {
                int a = s + j * 2, b = s + (j + 1) % seg * 2;
                Tri(a, a + 1, b, ins);
                if (r1 > 0) { Tri(b, a + 1, b + 1, ins); Tri(c1, a + 1, b + 1, ins); }
                Tri(c0, a, b, ins);
            }
        }

        public Mesh Build(string name)
        {
            if (v.Count == 0) return null;
            var m = new Mesh { name = name };
            m.SetVertices(v); m.SetColors(c); m.SetTriangles(t, 0); m.RecalculateNormals(); m.RecalculateBounds();
            return m;
        }
    }
}
