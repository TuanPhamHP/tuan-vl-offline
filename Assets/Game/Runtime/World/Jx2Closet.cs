using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Cửa nạp tủ đồ JX2 (Jx2Wardrobe của từng dáng: mão, áo, hạ y, vũ khí cầm tay; Editor/Jx2/Jx2HeroImport "Nhập tủ đồ"). Tủ đồ không
    /// nằm trong Resources: bản web gói thành AssetBundle riêng PACK trong StreamingAssets (Editor/BuildWeb.PackCloset), vì tệp data
    /// chính sát trần. App gọi Load() một lần lúc khởi động, trước khi dựng nhân vật; trong Editor đọc thẳng từ AssetDatabase. Thiếu gói
    /// thì nhân vật mặc đồ gốc của prefab và tay không.
    /// </summary>
    public static class Jx2Closet
    {
        public const string PACK = "jx2-tu-do";
        public static string AssetOf(string body) => "Assets/Game/Art/Jx2/" + body + "/Jx2Wardrobe_" + body + ".asset";

        static AssetBundle pack;
        static readonly Dictionary<string, Jx2Wardrobe> sets = new Dictionary<string, Jx2Wardrobe>();

        public static IEnumerator Load()
        {
            if (Application.isEditor || pack != null) yield break;
            string url = Application.streamingAssetsPath + "/" + PACK + "?v=" + Application.buildGUID;
            using (var req = UnityWebRequestAssetBundle.GetAssetBundle(url))
            {
                yield return req.SendWebRequest();
                if (req.result != UnityWebRequest.Result.Success) { Debug.LogWarning("[LacKiem] Không tải được tủ đồ JX2: " + req.error); yield break; }
                pack = DownloadHandlerAssetBundle.GetContent(req);
            }
            sets.Clear();
        }

        /// <summary>Tủ đồ của một dáng người (HeroKit.Jx2Body); chưa nhập hoặc gói chưa tải thì null</summary>
        public static Jx2Wardrobe Get(string body)
        {
            if (string.IsNullOrEmpty(body)) return null;
            if (sets.TryGetValue(body, out var s)) return s;
#if UNITY_EDITOR
            s = UnityEditor.AssetDatabase.LoadAssetAtPath<Jx2Wardrobe>(AssetOf(body));
#else
            s = pack != null ? pack.LoadAsset<Jx2Wardrobe>("Jx2Wardrobe_" + body) : null;
#endif
            sets[body] = s;
            Debug.Log($"[LacKiem] Tủ đồ JX2 {body}: {(s != null ? $"đầu {s.Head.Length}, thân {s.Body.Length}, chân {s.Leg.Length}, vũ khí {s.Weapons.Length}" : "không có")}");
            return s;
        }
    }
}
