using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Chân dung 3D trong bảng Nhân vật: một bản dựng <see cref="Humanoid3D"/> riêng (cùng HeroKit, cùng Look với người chơi) đứng thẳng
    /// ở chỗ khuất ngoài map, trên layer <see cref="LAYER"/>, có máy quay riêng vẽ vào RenderTexture <see cref="Rt"/> cho UI hiện.
    /// Áo hanfu, nón giày ngọc nhẫn theo Look như Hero3D; binh khí bay đứng yên cạnh vai (bản giản lược của FlyingWeapon).
    /// Chỉ bật (máy quay và người) khi bảng đang mở. Chỉ đọc state (quy tắc 3).
    /// </summary>
    public sealed class Portrait3D : MonoBehaviour
    {
        /// <summary>Layer riêng của chân dung; máy quay map bỏ layer này</summary>
        public const int LAYER = 30;
        /// <summary>Chỗ đặt, xa map (map chỉ trong khoảng ±130 đơn vị) mà float vẫn đủ mịn</summary>
        static readonly Vector3 ORIGIN = new Vector3(2000, 2000, 0);
        const int RT_W = 512, RT_H = 640;

        /// <summary>Thông số khung hình, chỉnh được trong Inspector lúc Play</summary>
        [Range(10, 40)] public float Fov = 22;
        /// <summary>Máy quay nhìn xuống (độ)</summary>
        [Range(-10, 30)] public float Pitch = 8;
        /// <summary>Chiều cao khung nhìn so với chiều cao người (chừa chỗ tên, phái ở trên)</summary>
        [Range(1, 2)] public float Fill = 1.38f;
        /// <summary>Tâm khung theo chiều cao người</summary>
        [Range(0.3f, 0.8f)] public float Center = 0.6f;
        /// <summary>Góc 3/4 mặc định (độ quanh trục đứng; 180 là nhìn thẳng máy quay)</summary>
        public float Yaw0 = 210;
        /// <summary>Độ xoay khi kéo hết bề ngang màn hình</summary>
        public float DragDeg = 800;

        public RenderTexture Rt { get; private set; }
        Humanoid3D body;
        Camera cam;
        float yaw, lastX;
        bool dragging, shown;
        string sect;
        Look look;

        // Binh khí bay giản lược
        Transform wpn; MeshFilter wpnMf; MeshRenderer wpnR; Material wpnMat; Mesh wpnMesh; string wpnKey;
        float now;

        /// <summary>Dựng chân dung; thiếu HeroKit hay shader thì trả null (bảng giữ bóng người vẽ tay)</summary>
        public static Portrait3D Create(Transform parent, string gender = null)
        {
            var (kit, hair) = Hero3D.KitFor(gender);
            if (kit == null || kit.Body == null) return null;
            var go = new GameObject("Portrait3D");
            go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(ORIGIN, Quaternion.identity);
            var bgo = new GameObject("than"); bgo.transform.SetParent(go.transform, false);
            var b = Humanoid3D.Build(bgo, kit, hair, Hero3D.HEIGHT_UP, "chân dung");
            if (b == null) { Destroy(go); return null; }
            var p = go.AddComponent<Portrait3D>();
            p.body = b;
            p.Init();
            go.SetActive(false);
            return p;
        }

        void Init()
        {
            Rt = new RenderTexture(RT_W, RT_H, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB)
            { name = "chan-dung", useMipMap = true, autoGenerateMips = true, filterMode = FilterMode.Trilinear, antiAliasing = 1 };
            Rt.Create();

            var cgo = new GameObject("may-quay-chan-dung"); cgo.transform.SetParent(transform, false);
            cam = cgo.AddComponent<Camera>();
            cam.orthographic = false;
            cam.clearFlags = CameraClearFlags.SolidColor;
            // Nền trong suốt để quầng của khung UI hiện ra; mất kênh alpha thì vẫn là màu nền khung
            var bg = UI.Theme.Col(UI.Theme.BG1); bg.a = 0; cam.backgroundColor = bg;
            cam.cullingMask = 1 << LAYER;
            cam.targetTexture = Rt;
            cam.allowHDR = false; cam.allowMSAA = false;
            cam.depth = -50;
            cam.enabled = false;

            var sh = Resources.Load<Shader>("LacKiemGlow") ?? Shader.Find("LacKiem/Glow");
            if (sh != null)
            {
                wpnMat = new Material(sh) { name = "binh-khi chan dung" }; wpnMat.SetFloat("_Cull", (float)CullMode.Off);
                wpn = new GameObject("binh-khi").transform; wpn.SetParent(transform, false);
                wpnMf = wpn.gameObject.AddComponent<MeshFilter>();
                wpnR = wpn.gameObject.AddComponent<MeshRenderer>(); wpnR.sharedMaterial = wpnMat;
                wpnR.shadowCastingMode = ShadowCastingMode.Off; wpnR.receiveShadows = false;
                wpnR.lightProbeUsage = LightProbeUsage.Off; wpnR.reflectionProbeUsage = ReflectionProbeUsage.Off;
                wpnR.enabled = false;
            }
            SetLayer();
            yaw = Yaw0;
        }

        /// <summary>Đặt mọi con vào layer chân dung (gọi sau khi dựng, và khi Look đổi phòng khi áo, đồ dựng thêm vật mới)</summary>
        void SetLayer()
        {
            foreach (var t in GetComponentsInChildren<Transform>(true)) t.gameObject.layer = LAYER;
        }

        /// <summary>Bật khi mở bảng (về góc 3/4), tắt khi đóng: tắt cả máy quay lẫn người để không tốn GPU, CPU</summary>
        public void Show(bool on)
        {
            if (on && !shown) { yaw = Yaw0; dragging = false; }
            shown = on;
            if (gameObject.activeSelf != on) gameObject.SetActive(on);
            cam.enabled = on;
        }

        /// <summary>Bắt đầu kéo xoay (UI gọi khi bấm xuống trong khung); thả nút là thôi, giữ nguyên góc đã xoay</summary>
        public void Grab()
        {
            var p = Pointer.current; if (p == null) return;
            dragging = true; lastX = p.position.ReadValue().x;
        }

        /// <summary>Mỗi khung khi bảng mở: xoay theo kéo, động tác đứng, đồng bộ áo, đồ, màu phái, binh khí</summary>
        public void Draw(Game g, float dt)
        {
            if (!shown || g == null) return;
            now += dt;
            if (dragging)
            {
                var p = Pointer.current;
                if (p == null || !p.press.isPressed) dragging = false;
                else
                {
                    float x = p.position.ReadValue().x;
                    yaw -= (x - lastX) / Mathf.Max(1, Screen.width) * DragDeg; lastX = x;
                }
            }
            body.transform.localRotation = Quaternion.AngleAxis(yaw, Vector3.up);

            if (g.C.Sect != sect)
            {
                sect = g.C.Sect; var tone = UI.Theme.Of(sect);
                body.SetRim(Iso.Hex(tone.Ac2), 0.25f + 0.6f * tone.Aura);
                wpnKey = null;
            }
            var a = g.Player;
            // Thân JX2 đứng theo tư thế của loại vũ khí đang cầm, để vũ khí cầm tay nằm đúng chỗ như ngoài thế giới (đổi vũ khí mới tra lại)
            string wt = g.C.Equip?["weapon"]?.WeaponType;
            if (standRole == null || wt != standWt) { standWt = wt; standRole = HeroMotion.StandRole(wt, body); }
            body.Animate(dt, standRole, 1, false);
            body.Hanfu?.Sync(a.Look, sect);
            body.Gear?.Sync(a.Look);
            body.SyncOutfit(a.Look);
            if (!ReferenceEquals(a.Look, look)) { look = a.Look; SetLayer(); }
            Weapon(g);
            Frame();
        }

        /// <summary>Máy quay phối cảnh nhẹ nhìn từ trước, hơi trên xuống, khung từ đầu tới chân</summary>
        void Frame()
        {
            float h = body.Height3, v = h * Fill;
            float d = v * 0.5f / Mathf.Tan(Fov * 0.5f * Mathf.Deg2Rad);
            var rot = Quaternion.Euler(Pitch, 0, 0);
            var target = transform.position + Vector3.up * (h * Center);
            cam.fieldOfView = Fov;
            cam.transform.SetPositionAndRotation(target + rot * new Vector3(0, 0, -d), rot);
            cam.nearClipPlane = d * 0.3f; cam.farClipPlane = d * 2;
        }

        string standWt, standRole;

        /// <summary>Binh khí bay cạnh vai phải như tư thế nghỉ của FlyingWeapon (không đòn, không vệt sáng); tay không thì ẩn</summary>
        void Weapon(Game g)
        {
            if (wpn == null) return;
            var weapon = g.C.Equip?["weapon"];
            // Bao Tay đeo trên tay (GearVisual), không bay; thân JX2 cầm vũ khí thật trên tay thì cũng không bay
            bool show = weapon != null && weapon.WeaponType != "gauntlet" && !body.HoldsWeapon;
            if (wpnR.enabled != show) wpnR.enabled = show;
            if (!show) return;
            float H = body.Height3;
            string wt = weapon.WeaponType;
            if (string.IsNullOrEmpty(wt)) { var es = Skills.SECTS[g.C.Sect]?.EntryWeaponTypes; wt = es != null && es.Count > 0 ? es[0] : "sword"; }
            string shape = wt == "saber" || wt == "short_staff" || wt == "bow" ? wt : "sword";
            int tier = (int)Items.GearTier(weapon.Lvl), q = (int)weapon.Q;
            string key = shape + tier + "|" + q + "|" + sect;
            if (key != wpnKey)
            {
                wpnKey = key;
                if (wpnMesh != null) Destroy(wpnMesh);
                wpnMesh = Shapes3.Weapon(shape, H * (1 + 0.06f * (tier - 1)));
                wpnMf.sharedMesh = wpnMesh;
                var tone = UI.Theme.Of(sect);
                float glowK = (0.25f + 0.9f * tone.Aura) * (0.55f + 0.14f * (tier - 1) + 0.08f * q);
                wpnMat.SetColor("_Glow", Iso.Hex(tone.Ac2)); wpnMat.SetFloat("_GlowK", glowK * 0.9f);
            }
            // Khung thân (gốc chân dung không xoay, không phóng): trước mặt, bên phải, lên
            var yq = body.transform.localRotation;
            Vector3 fwd = yq * Vector3.forward, right = yq * Vector3.right, up = Vector3.up;
            bool bow = shape == "bow";
            float bob = Mathf.Sin(now * 2.4f) * 0.014f * H;
            var rest = right * (bow ? 0.3f : 0.27f) * H + up * ((bow ? 0.47f : 0.42f) * H + bob) + fwd * (bow ? -0.04f : 0.05f) * H;
            var hand = body.RightHand;
            if (hand != null)
            {
                var hp = transform.InverseTransformPoint(hand.position) + right * 0.08f * H;
                hp.y = Mathf.Min(hp.y, 0.6f * H);
                rest = Vector3.Lerp(rest, hp + up * 0.06f * H, 0.35f);
            }
            wpn.localPosition = rest;
            wpn.localRotation = Quaternion.LookRotation(fwd, up) * Quaternion.Euler(-8 + Mathf.Sin(now * 1.7f) * 3, 0, bow ? 0 : -12);
        }

        void OnDestroy()
        {
            if (cam != null) cam.targetTexture = null;
            if (Rt != null) { Rt.Release(); Destroy(Rt); }
            if (wpnMesh != null) Destroy(wpnMesh);
            if (wpnMat != null) Destroy(wpnMat);
        }
    }
}
