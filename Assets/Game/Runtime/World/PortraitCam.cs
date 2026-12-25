using LacKiem.Core;
using LacKiem.Data;
using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Phần chụp chân dung dùng chung (tách từ Portrait3D): máy quay phối cảnh nhẹ trên layer <see cref="Portrait3D.LAYER"/> vẽ vào một
    /// RenderTexture riêng, khung hình theo chiều cao người. Portrait3D bật máy quay suốt lúc bảng Nhân vật mở; NpcPortrait chỉ bật một
    /// khung để chụp rồi tắt.
    /// </summary>
    public sealed class PortraitCam
    {
        public RenderTexture Rt { get; }
        public Camera Cam { get; }

        public PortraitCam(Transform parent, string name, int w, int h, Color bg)
        {
            Rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB)
            { name = name, useMipMap = true, autoGenerateMips = true, filterMode = FilterMode.Trilinear, antiAliasing = 1 };
            Rt.Create();
            var cgo = new GameObject("may-quay-" + name); cgo.transform.SetParent(parent, false);
            Cam = cgo.AddComponent<Camera>();
            Cam.orthographic = false;
            Cam.clearFlags = CameraClearFlags.SolidColor;
            Cam.backgroundColor = bg;
            Cam.cullingMask = 1 << Portrait3D.LAYER;
            Cam.targetTexture = Rt;
            Cam.allowHDR = false; Cam.allowMSAA = false;
            Cam.depth = -50;
            Cam.enabled = false;
        }

        /// <summary>
        /// Đặt máy quay nhìn từ trước (trục −z của gốc), hơi trên xuống pitch độ: khung cao bằng h × fill, tâm ở h × center tính từ chân
        /// (origin là chỗ đặt chân)
        /// </summary>
        public void Frame(Vector3 origin, float h, float fill, float center, float fov, float pitch)
        {
            float v = h * fill;
            float d = v * 0.5f / Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad);
            var rot = Quaternion.Euler(pitch, 0, 0);
            var target = origin + Vector3.up * (h * center);
            Cam.fieldOfView = fov;
            Cam.transform.SetPositionAndRotation(target + rot * new Vector3(0, 0, -d), rot);
            Cam.nearClipPlane = d * 0.3f; Cam.farClipPlane = d * 2;
        }

        public void Dispose()
        {
            if (Cam != null) Cam.targetTexture = null;
            if (Rt != null) { Rt.Release(); Object.Destroy(Rt); }
        }

        /// <summary>Đặt mọi con của t vào layer chân dung</summary>
        public static void SetLayer(Transform t)
        {
            foreach (var c in t.GetComponentsInChildren<Transform>(true)) c.gameObject.layer = Portrait3D.LAYER;
        }
    }

    /// <summary>
    /// Chân dung bán thân của NPC cho tấm hội thoại (npc.md mục 3.1): dựng model JX2 của NPC ở chỗ khuất, đứng thẳng trên layer chân dung,
    /// bật máy quay một khung để chụp vào RenderTexture, rồi hủy model và tắt máy quay. Model đang tải gói thì chờ (bên gọi hiện ấn dự
    /// phòng), máy không có model (Missing) hay NPC không dùng model JX2 thì không chụp. Chỉ đọc state (quy tắc 3).
    /// </summary>
    public sealed class NpcPortrait : MonoBehaviour
    {
        /// <summary>Chỗ đặt, khác chỗ của Portrait3D (2000, 2000) và đủ xa để máy quay của nhau không thấy</summary>
        static readonly Vector3 ORIGIN = new Vector3(2000, 2300, 0);
        const int RT_SIZE = 192;
        /// <summary>Khung bán thân: cao bằng phần này của người, tâm ở phần này tính từ chân; góc 3/4 (180 là nhìn thẳng máy quay)</summary>
        public float Fill = 0.46f, Center = 0.78f, Fov = 22, Pitch = 6, Yaw = 200;

        public enum State { None, Wait, Shot, Ready, Missing }
        public State Now { get; private set; } = State.None;
        public RenderTexture Rt => pc?.Rt;
        PortraitCam pc;
        string key, npc; float pct;
        GameObject model; int shotFrame;

        public static NpcPortrait Create(Transform parent)
        {
            var go = new GameObject("NpcPortrait"); go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(ORIGIN, Quaternion.identity);
            var p = go.AddComponent<NpcPortrait>();
            p.pc = new PortraitCam(go.transform, "chan-dung-npc", RT_SIZE, RT_SIZE, Iso.Hex("#2a1c14"));
            return p;
        }

        /// <summary>Bắt đầu chụp NPC này; NPC không có model JX2 thì Missing ngay</summary>
        public void Begin(NpcDef q)
        {
            Drop();
            npc = q?.Id;
            if (q == null || !Jx2Actor.Parse(q.Look?.Model, out key, out pct)) { Now = State.Missing; return; }
            Now = State.Wait; Tick();
        }

        /// <summary>Thôi chụp (đóng tấm): hủy model, tắt máy quay</summary>
        public void Stop() { Drop(); Now = State.None; npc = null; }

        void Drop()
        {
            if (model != null) { Destroy(model); model = null; }
            if (pc != null) pc.Cam.enabled = false;
        }

        /// <summary>Mỗi khung khi tấm mở: chờ gói model tải xong thì dựng và bật máy quay; khung sau tắt máy quay, hủy model</summary>
        public void Tick()
        {
            if (Now == State.Shot)
            {
                if (Time.frameCount <= shotFrame) return;
                Drop(); Now = State.Ready; return;
            }
            if (Now != State.Wait) return;
            var data = Jx2NpcKit.Get(key, out var st);
            if (st == Jx2NpcKit.State.Missing) { Now = State.Missing; return; }
            if (st == Jx2NpcKit.State.Loading || data == null) return;
            model = new GameObject("npc " + npc); model.transform.SetParent(transform, false);
            var j = Jx2Actor.Build(model, data, pct, "chân dung NPC " + npc);
            if (j == null) { Destroy(model); model = null; Now = State.Missing; return; }
            j.SetRim(Iso.Hex("#e8c46a"), 0.15f);
            // Đứng thẳng (không nghiêng như ngoài map), quay 3/4 về máy quay, tư thế đứng khung đầu
            model.transform.localPosition = Vector3.zero; model.transform.localRotation = Quaternion.AngleAxis(Yaw, Vector3.up);
            j.Animate(0.02f, "dung", 1, true);
            PortraitCam.SetLayer(model.transform);
            pc.Frame(transform.position, j.Height3, Fill, Center, Fov, Pitch);
            pc.Cam.enabled = true; shotFrame = Time.frameCount; Now = State.Shot;
        }

        void OnDestroy() { Drop(); pc?.Dispose(); }
    }
}
