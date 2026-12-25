using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Cửa nạp bộ thú cưỡi đặc biệt (<see cref="Jx2MountSet"/>, docs/thiet-ke/thu-cuoi.md mục 12) theo kiểu thú MountDef.Kind. Bản web:
    /// mỗi kiểu một AssetBundle <see cref="PackOf"/> trong StreamingAssets (BuildWeb.PackJx2Mounts, mỗi gói ≤ 20 MiB), tải lúc lần đầu
    /// cần, không cần coroutine như Jx2NpcKit; trong lúc tải hoặc khi không có gói thì Hero3D vẽ tạm bằng ngựa gần nhất (MountDef.Draw).
    /// Trong Editor đọc thẳng từ AssetDatabase. Kết quả nhập nằm ở <see cref="DIR"/> (không lên git).
    /// </summary>
    public static class Jx2Mounts
    {
        public const string DIR = "Assets/Game/Art/Jx2/mount/";
        public const string PACK = "jx2-thu-cuoi-";
        public enum State { Ready, Loading, Missing }

        /// <summary>Đường dẫn asset của bộ kiểu kind (khóa kiểu giữ nguyên chữ hoa thường của AniPath)</summary>
        public static string AssetOf(string kind) => DIR + kind + "/Jx2MountSet_" + kind + ".asset";
        /// <summary>Tên gói web của kiểu kind (chữ thường: tên tệp trên Cloudflare phân biệt hoa thường)</summary>
        public static string PackOf(string kind) => PACK + kind.ToLowerInvariant();

        static readonly Dictionary<string, Jx2MountSet> cache = new Dictionary<string, Jx2MountSet>();
        static readonly HashSet<string> loading = new HashSet<string>(), failed = new HashSet<string>();

        /// <summary>Bộ của kiểu kind; state cho biết đang tải (vẽ tạm) hay không có (vẽ bằng ngựa gần nhất mãi)</summary>
        public static Jx2MountSet Get(string kind, out State state)
        {
            state = State.Missing;
            if (string.IsNullOrEmpty(kind)) return null;
            if (cache.TryGetValue(kind, out var s)) { state = s != null ? State.Ready : State.Missing; return s; }
#if UNITY_EDITOR
            s = UnityEditor.AssetDatabase.LoadAssetAtPath<Jx2MountSet>(AssetOf(kind));
            cache[kind] = s;
            state = s != null ? State.Ready : State.Missing;
            return s;
#else
            if (failed.Contains(kind)) { cache[kind] = null; return null; }
            state = State.Loading;
            if (loading.Add(kind)) Fetch(kind);
            return null;
#endif
        }

        /// <summary>Tải gói của kiểu kind: xong thì nhớ bộ (lần Get sau lấy được), lỗi thì đánh dấu để khỏi tải lại</summary>
        static void Fetch(string kind)
        {
            string url = Application.streamingAssetsPath + "/" + PackOf(kind) + "?v=" + Application.buildGUID;
            var req = UnityWebRequestAssetBundle.GetAssetBundle(url);
            req.SendWebRequest().completed += _ =>
            {
                loading.Remove(kind);
                Jx2MountSet s = null;
                if (req.result == UnityWebRequest.Result.Success)
                {
                    var ab = DownloadHandlerAssetBundle.GetContent(req);
                    if (ab != null) s = ab.LoadAsset<Jx2MountSet>("Jx2MountSet_" + kind);
                }
                else Debug.LogWarning("[LacKiem] Không tải được gói thú cưỡi " + PackOf(kind) + ": " + req.error);
                if (s != null) cache[kind] = s; else failed.Add(kind);
                Debug.Log($"[LacKiem] Thú cưỡi {kind}: {(s != null ? s.Models.Length + " kiểu" : "không có")}");
                req.Dispose();
            };
        }
    }
}
