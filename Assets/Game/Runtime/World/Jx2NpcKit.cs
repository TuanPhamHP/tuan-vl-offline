using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Cửa nạp model NPC, quái JX2 (Editor/Jx2/Jx2NpcImport.cs dựng prefab ở <see cref="DIR"/>&lt;khóa&gt;/&lt;khóa&gt;.prefab). Không nằm trong
    /// Resources: bản web gói thành nhiều AssetBundle nhỏ "jx2-npc-&lt;n&gt;" trong StreamingAssets (Editor/BuildWeb.PackJx2Npc, mỗi gói dưới
    /// 25 MiB, chia theo map gốc đầu tiên dùng model) kèm tệp chỉ mục <see cref="INDEX"/> (khóa model → tên gói). App tải chỉ mục lúc khởi
    /// động (<see cref="Load"/>); gói nào tải khi lần đầu cần một model trong gói đó (vào map có quái, NPC đó), trong lúc tải
    /// <see cref="Get"/> báo Loading và Crowd3D vẽ chấm tròn. Trong Editor đọc thẳng prefab bằng AssetDatabase.
    /// </summary>
    public static class Jx2NpcKit
    {
        public const string DIR = "Assets/Game/Art/Jx2/npc/";
        public const string PACK = "jx2-npc-", INDEX = "jx2-npc-index.txt";
        public enum State { Ready, Loading, Missing }

        public static string PrefabPath(string key) => DIR + key + "/" + key + ".prefab";

        static Dictionary<string, string> index;
        static readonly Dictionary<string, AssetBundle> bundles = new Dictionary<string, AssetBundle>();
        static readonly HashSet<string> loading = new HashSet<string>(), failed = new HashSet<string>();
        static readonly Dictionary<string, Jx2ActorData> cache = new Dictionary<string, Jx2ActorData>();

        /// <summary>Tải chỉ mục gói (bản build); thiếu tệp thì mọi model JX2 coi như không có và NPC, quái dùng hình cũ</summary>
        public static IEnumerator Load()
        {
            if (Application.isEditor || index != null) yield break;
            index = new Dictionary<string, string>();
            string url = Application.streamingAssetsPath + "/" + INDEX + "?v=" + Application.buildGUID;
            using (var req = UnityWebRequest.Get(url))
            {
                yield return req.SendWebRequest();
                if (req.result != UnityWebRequest.Result.Success) { Debug.LogWarning("[LacKiem] Không tải được chỉ mục model NPC JX2: " + req.error); yield break; }
                foreach (var line in req.downloadHandler.text.Split('\n'))
                {
                    var c = line.Trim().Split('\t');
                    if (c.Length >= 2 && c[0].Length > 0) index[c[0]] = c[1];
                }
            }
            Debug.Log($"[LacKiem] Chỉ mục model NPC JX2: {index.Count} model");
        }

        /// <summary>Dữ liệu model theo khóa; state cho biết đang tải (vẽ tạm chấm tròn) hay không có (dùng hình cũ)</summary>
        public static Jx2ActorData Get(string key, out State state)
        {
            state = State.Missing;
            if (string.IsNullOrEmpty(key)) return null;
            if (cache.TryGetValue(key, out var d)) { state = d != null ? State.Ready : State.Missing; return d; }
#if UNITY_EDITOR
            var go = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath(key));
            d = go != null ? go.GetComponent<Jx2ActorData>() : null;
            cache[key] = d;
            state = d != null ? State.Ready : State.Missing;
            return d;
#else
            if (index == null || !index.TryGetValue(key, out var pack) || failed.Contains(pack)) { cache[key] = null; return null; }
            if (bundles.TryGetValue(pack, out var ab))
            {
                var go = ab.LoadAsset<GameObject>(key);
                d = go != null ? go.GetComponent<Jx2ActorData>() : null;
                cache[key] = d;
                state = d != null ? State.Ready : State.Missing;
                return d;
            }
            state = State.Loading;
            if (loading.Add(pack)) Fetch(pack);
            return null;
#endif
        }

        /// <summary>Tải một gói không cần coroutine: xong thì nhớ gói (lần Get sau lấy được model), lỗi thì đánh dấu để khỏi tải lại</summary>
        static void Fetch(string pack)
        {
            string url = Application.streamingAssetsPath + "/" + pack + "?v=" + Application.buildGUID;
            var req = UnityWebRequestAssetBundle.GetAssetBundle(url);
            req.SendWebRequest().completed += _ =>
            {
                loading.Remove(pack);
                if (req.result == UnityWebRequest.Result.Success)
                {
                    var ab = DownloadHandlerAssetBundle.GetContent(req);
                    if (ab != null) bundles[pack] = ab; else failed.Add(pack);
                }
                else { failed.Add(pack); Debug.LogWarning("[LacKiem] Không tải được gói model NPC JX2 " + pack + ": " + req.error); }
                req.Dispose();
            };
        }
    }
}
