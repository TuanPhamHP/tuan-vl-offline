using System.Collections.Generic;
using LacKiem.Data;
using UnityEngine;
using UnityEngine.Networking;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Trang sức đeo hông trên người (thời trang đợt 2 vòng T11, docs/thiet-ke/thoi-trang.md mục 15). Mỗi món ở ô ts_dau, ts_lung, ts_chan
    /// (Look.Gear.OrnDau, OrnLung, OrnChan) là một hay vài hiệu ứng .3e lặp mãi, gắn vào xương của thân JX2 theo bảng TrangSuc.HINH (SoltName,
    /// Trans của bảng client 4a4cb0bb). Humanoid3D.SyncOutfit dựng component này lần đầu người mặc trang sức, nên người chơi ngoài map và chân
    /// dung (kể cả thử áo trong Tủ áo) cùng có hình. Phần tử vẽ bằng Jx2FxView.BuildParts, PoseElems như hiệu ứng chiêu, giữ đúng hình gốc.
    ///
    /// Cách đọc 9 số Trans (kiểm bằng DevShot -lk-ts, so bốn cách) [Đ]: 3 số tỉ lệ S, 3 góc R tính bằng nửa vòng (π rad, xoay theo thứ tự
    /// Z rồi X rồi Y như Quaternion.Euler và D3DXMatrixRotationYawPitchRoll), 3 số dời T (cm). Gốc hiệu ứng đặt ở chỗ của xương nhưng xoay theo
    /// khung của người (trục Z hướng mặt, X bên phải, Y lên; chính là khung của model đã nhập), không theo khung của xương: chỉ cách này cho
    /// cánh Oanh Trần Vũ (R 0, 1, 0, T 0, 15, −5) xòe cân hai bên sau lưng, sáo Hàn Phong Tuyết, búp bê (T z −15) treo sau lưng, hai món vai
    /// (T x −6 và 6) đối xứng ra hai vai. Cả gốc nhân 0,01 vì thân JX2 dựng 0,01 đơn vị mỗi cm. Tấm billboard (phần tử loại 5) chỉ lấy vị trí
    /// qua gốc đó, cỡ giữ cỡ riêng của phần tử, không nhân tỉ lệ S [Đ]: bàn chân Siêu Phong có S = 50, 16, 16 với ba billboard 20–25 cm, nhân
    /// vào là quầng sáng 10 m. Hiệu ứng lặp theo độ dài ghi trong tệp .3e như hiệu ứng chiêu, nên hình nào có đoạn mờ hẳn (cánh Oanh Trần Vũ
    /// hiện 2,4 giây trong vòng 4,8 giây) thì giữ đúng nhịp đó. Vật liệu thử Z (_ZTest LessEqual) và xếp sau thân trong SortingGroup của người,
    /// để cánh sau lưng bị thân che đúng chỗ.
    ///
    /// Bản web: mỗi hiệu ứng một AssetBundle <see cref="PACK"/> + tên (BuildWeb.PackTrangSuc), tải lúc lần đầu cần; Editor đọc thẳng từ
    /// AssetDatabase. Không vẽ khi mức hiệu ứng là Thấp (FxLevel) [Đ], khi cả người bị ẩn (thú cưỡi HideNpc). Tab ẩn thì trình duyệt ngừng
    /// gọi khung nên hình cũng dừng; khung đầu sau đó kẹp thời gian. Chỉ đọc Look, không đổi state của Game.
    /// </summary>
    public sealed class TrangSucView : MonoBehaviour
    {
        public const string DIR = "Assets/Game/Art/Jx2/trangsuc/", PACK = "jx2-trang-suc-";
        /// <summary>Thứ tự trong SortingGroup của người: sau lưới thân (0) để thử Z với thân đã vẽ</summary>
        const int ORDER = 20;
        /// <summary>cm của bảng JX2 ra đơn vị của khung xương thân (thân JX2 dựng 0,01 đơn vị mỗi cm)</summary>
        const float UNIT = 0.01f;

        /* ---------- Nạp ---------- */

        static readonly Dictionary<string, Jx2Fx> cache = new Dictionary<string, Jx2Fx>();
        static readonly HashSet<string> loading = new HashSet<string>(), failed = new HashSet<string>();

        /// <summary>Tên gói web của hiệu ứng (chữ thường: tên tệp trên Cloudflare phân biệt hoa thường)</summary>
        public static string PackOf(string fx) => PACK + fx.ToLowerInvariant();
        public static string AssetOf(string fx) => DIR + fx + ".asset";

        /// <summary>Hiệu ứng tên fx; null khi đang tải (missing false) hoặc không có (missing true)</summary>
        public static Jx2Fx Get(string fx, out bool missing)
        {
            missing = false;
            if (string.IsNullOrEmpty(fx)) { missing = true; return null; }
            if (cache.TryGetValue(fx, out var f)) { missing = f == null; return f; }
#if UNITY_EDITOR
            f = UnityEditor.AssetDatabase.LoadAssetAtPath<Jx2Fx>(AssetOf(fx));
            cache[fx] = f; missing = f == null;
            return f;
#else
            if (failed.Contains(fx)) { missing = true; return null; }
            if (loading.Add(fx)) Fetch(fx);
            return null;
#endif
        }

        /// <summary>Tải gói của hiệu ứng fx: xong thì nhớ (lần Get sau lấy được), lỗi thì đánh dấu để khỏi tải lại</summary>
        static void Fetch(string fx)
        {
            string url = Application.streamingAssetsPath + "/" + PackOf(fx) + "?v=" + Application.buildGUID;
            var req = UnityWebRequestAssetBundle.GetAssetBundle(url);
            req.SendWebRequest().completed += _ =>
            {
                loading.Remove(fx);
                Jx2Fx f = null;
                if (req.result == UnityWebRequest.Result.Success)
                {
                    var ab = DownloadHandlerAssetBundle.GetContent(req);
                    if (ab != null) f = ab.LoadAsset<Jx2Fx>(fx);
                }
                else Debug.LogWarning("[LacKiem] Không tải được gói trang sức " + PackOf(fx) + ": " + req.error);
                if (f != null) cache[fx] = f; else failed.Add(fx);
                req.Dispose();
            };
        }

        /// <summary>Thời gian LateUpdate cộng dồn của mọi TrangSucView (mili giây) và số lần gọi có vẽ, để DevShot đo sơ bộ</summary>
        public static double CostMs;
        public static int CostFrames;

        /* ---------- Một người ---------- */

        sealed class Live
        {
            public Jx2Fx Fx; public Transform Root; public Jx2FxView.Part[] Parts; public Quaternion Rot;
            /// <summary>Tấm billboard đã chuyển ra làm con của người (tỉ lệ đều), không nằm dưới Root</summary>
            public List<Jx2FxView.Part> Free;
            /// <summary>Gốc là con của model (khung người), mỗi khung đặt lại theo chỗ xương Bone cộng dời Off</summary>
            public Transform Bone; public Vector3 Off;
            /// <summary>Thời điểm trong vòng lặp (ms, luôn dưới Duration) và góc tự xoay (độ), giữ nhỏ để float không mất chính xác khi đeo lâu</summary>
            public float T, Ang;
        }

        Humanoid3D body;
        readonly Dictionary<string, Transform> bones = new Dictionary<string, Transform>();
        string dau, lung, chan; bool set;
        /// <summary>DevShot: lớn hơn hoặc bằng 0 thì mọi hiệu ứng đứng ở đúng thời điểm này (ms) để ảnh chụp không rơi vào lúc hình đang mờ</summary>
        public static float FreezeMs = -1;
        readonly List<Live> lives = new List<Live>();
        readonly List<TsGan> wait = new List<TsGan>();
        Material matAdd, matAlpha;
        MaterialPropertyBlock mpb;
        Camera billCam; int billLayer = -1;
        bool shown = true; int level = FxLevel.CAO, levelAt = -1000;

        /// <summary>Gắn vào người h (gọi lần đầu người mặc trang sức); model là gốc lưới của h, có các xương Bip01</summary>
        public static TrangSucView Create(Humanoid3D h, Transform model)
        {
            var v = h.gameObject.AddComponent<TrangSucView>();
            v.body = h;
            foreach (var t in model.GetComponentsInChildren<Transform>(true)) if (!v.bones.ContainsKey(t.name)) v.bones[t.name] = t;
            return v;
        }

        /// <summary>Ba món đang đeo (mã món detail_particular, null là ô trống); đổi thì dựng lại, giống thì thôi</summary>
        public void Set(string d, string l, string c)
        {
            if (set && d == dau && l == lung && c == chan) return;
            set = true; dau = d; lung = l; chan = c;
            Clear();
            Want(d); Want(l); Want(c);
        }

        void Want(string id) { var h = TrangSuc.HinhOf(id); if (h != null) wait.AddRange(h); }

        /// <summary>Số hiệu ứng đang hiện (DevShot)</summary>
        public int Count => lives.Count;

        void Clear()
        {
            foreach (var lv in lives)
            {
                foreach (var p in lv.Parts) if (p.Own != null) Destroy(p.Own);
                if (lv.Free != null) foreach (var p in lv.Free) if (p.T != null) Destroy(p.T.gameObject);
                if (lv.Root != null) Destroy(lv.Root.gameObject);
            }
            lives.Clear(); wait.Clear();
        }

        bool Mats()
        {
            if (matAdd != null) return true;
            var sh = Resources.Load<Shader>("LacKiemJx2Fx") ?? Shader.Find("LacKiem/Jx2Fx");
            if (sh == null) return false;
            matAdd = new Material(sh) { name = "trang suc add" };
            matAdd.SetFloat("_Add", 1); matAdd.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.One); matAdd.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.One);
            matAlpha = new Material(sh) { name = "trang suc alpha" };
            matAlpha.SetFloat("_Add", 0); matAlpha.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha); matAlpha.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            foreach (var m in new[] { matAdd, matAlpha }) m.SetFloat("_ZTest", (float)UnityEngine.Rendering.CompareFunction.LessEqual);
            // Chân dung (nền trong suốt): phần cộng sáng ghi alpha để UI ghép ảnh còn thấy cánh, quầng ngoài thân người
            if (body != null && body.AlphaFx) matAdd.SetFloat("_AddA", 1);
            mpb = new MaterialPropertyBlock();
            return true;
        }

        /// <summary>Dựng các hiệu ứng đã tải xong; hiệu ứng không có (gói lỗi, xương lạ) thì bỏ</summary>
        void Spawn()
        {
            if (!Mats()) return;
            for (int i = wait.Count - 1; i >= 0; i--)
            {
                var g = wait[i];
                var fx = Get(g.Fx, out bool missing);
                if (fx == null) { if (missing) wait.RemoveAt(i); continue; }
                wait.RemoveAt(i);
                if (fx.Elems.Length == 0 || !bones.TryGetValue(g.Bone, out var bone) || bone == null) continue;
                var root = new GameObject("ts_" + g.Fx) { layer = bone.gameObject.layer }.transform;
                root.SetParent(body.Model, false);
                var lv = new Live
                {
                    Fx = fx, Root = root, Bone = bone, Off = new Vector3((float)g.T[0], (float)g.T[1], (float)g.T[2]) * UNIT,
                    Rot = Quaternion.Euler((float)g.R[0] * 180, (float)g.R[1] * 180, (float)g.R[2] * 180),
                };
                root.localPosition = body.Model.InverseTransformPoint(bone.position) + lv.Off;
                root.localRotation = lv.Rot;
                root.localScale = new Vector3((float)g.S[0], (float)g.S[1], (float)g.S[2]) * UNIT;
                lv.Parts = Jx2FxView.BuildParts(fx, root, matAdd, matAlpha);
                for (int k = 0; k < fx.Elems.Length; k++)
                    if (fx.Elems[k].Type == 5) { (lv.Free ??= new List<Jx2FxView.Part>()).Add(lv.Parts[k]); lv.Parts[k].T.SetParent(transform, false); }
                // Hai bên vai, hai chân dùng chung một hiệu ứng: lệch pha theo thứ tự để không nháy cùng nhịp như hai bản sao
                lv.T = fx.Duration > 0 ? lives.Count * 137f % fx.Duration : 0;
                lives.Add(lv);
            }
        }

        /// <summary>Hướng máy quay đang vẽ layer của người này (billboard quay theo); dò lại khi layer đổi hay máy quay tắt</summary>
        Quaternion Bill(int layer)
        {
            if (billCam == null || !billCam.isActiveAndEnabled || layer != billLayer)
            {
                billCam = null; billLayer = layer;
                foreach (var c in Camera.allCameras) if ((c.cullingMask & (1 << layer)) != 0) { billCam = c; break; }
            }
            return billCam != null ? billCam.transform.rotation : Quaternion.identity;
        }

        void LateUpdate()
        {
            if (body == null) return;
            if (Time.frameCount - levelAt > 30) { levelAt = Time.frameCount; level = FxLevel.Cur; }
            bool on = level != FxLevel.THAP && !body.BodyHidden;
            if (on && wait.Count > 0) Spawn();
            if (on != shown)
            {
                shown = on;
                foreach (var lv in lives)
                {
                    if (lv.Root != null) lv.Root.gameObject.SetActive(on);
                    if (lv.Free != null) foreach (var p in lv.Free) p.T.gameObject.SetActive(on);
                }
            }
            if (!on || lives.Count == 0) return;
            float t0 = Time.realtimeSinceStartup;
            // Khung đầu sau khi tab ẩn hiện lại có deltaTime rất lớn: kẹp lại, hình chạy tiếp như chưa dừng
            float dt = Mathf.Min(Time.deltaTime, 0.1f) * 1000;
            var bill = Bill(lives[0].Root.gameObject.layer);
            foreach (var lv in lives)
            {
                var fx = lv.Fx;
                lv.Root.localPosition = body.Model.InverseTransformPoint(lv.Bone.position) + lv.Off;
                lv.T = fx.Duration > 0 ? (lv.T + dt) % fx.Duration : 0;
                if (fx.Spin != 0)
                {
                    lv.Ang = (lv.Ang + fx.Spin * dt * 0.001f * Mathf.Rad2Deg) % 360f;
                    lv.Root.localRotation = lv.Rot * Quaternion.AngleAxis(lv.Ang, Vector3.up);
                }
                Jx2FxView.PoseElems(fx, lv.Parts, FreezeMs >= 0 ? Mathf.Min(FreezeMs, fx.Duration) : lv.T, mpb, ORDER, bill, lv.Root, UNIT);
            }
            CostMs += (Time.realtimeSinceStartup - t0) * 1000; CostFrames++;
        }

        void OnDestroy()
        {
            Clear();
            if (matAdd != null) Destroy(matAdd);
            if (matAlpha != null) Destroy(matAlpha);
        }
    }
}
