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
        /// <summary>
        /// Tủ mảnh ngoại trang (docs/thiet-ke/thoi-trang.md mục 10, 15): mảnh nón, áo, quần của món detail 108–110 chưa có ở tủ đồ thường.
        /// Mỗi dáng hai tủ, hai gói PackTt(dáng, phần): TT_DAU (nón) và TT_THAN (áo, quần), vì đợt 2 thêm 454 món và đủ lớp vật liệu thì một
        /// gói mỗi dáng quá trần 25 MiB; mỗi máy chỉ tải dáng của người chơi và chỉ phần đang mặc, lúc cần lần đầu (GetTt). Thiếu gói hay
        /// đang tải thì ngoại trang lùi về hình đồ thật
        /// </summary>
        public const string PACK_TT = "jx2-tt-";
        public const string TT_DAU = "dau", TT_THAN = "than";
        public static readonly string[] TT_PARTS = { TT_DAU, TT_THAN };
        public static string PackTt(string body, string part) => PACK_TT + body + "-" + part;
        public static string AssetTtOf(string body, string part) => "Assets/Game/Art/Jx2/" + body + "/tt/Jx2Wardrobe_" + body + "_tt_" + part + ".asset";

        static AssetBundle pack;
        static readonly Dictionary<string, Jx2Wardrobe> sets = new Dictionary<string, Jx2Wardrobe>(), setsTt = new Dictionary<string, Jx2Wardrobe>();
        static readonly Dictionary<string, UnityWebRequest> ttReq = new Dictionary<string, UnityWebRequest>();

        public static IEnumerator Load()
        {
            if (Application.isEditor) yield break;
            if (pack != null) yield break;
            string url = Application.streamingAssetsPath + "/" + PACK + "?v=" + Application.buildGUID;
            using (var req = UnityWebRequestAssetBundle.GetAssetBundle(url))
            {
                yield return req.SendWebRequest();
                if (req.result != UnityWebRequest.Result.Success) { Debug.LogWarning("[LacKiem] Không tải được tủ đồ JX2: " + req.error); yield break; }
                pack = DownloadHandlerAssetBundle.GetContent(req);
            }
            sets.Clear();
        }

        /// <summary>
        /// Tủ mảnh ngoại trang của một dáng, một phần (TT_DAU, TT_THAN). Bản web: lần gọi đầu bắt đầu tải gói đó và trả null; các lần sau trả
        /// null tới khi tải xong (Humanoid3D gọi mỗi khung khi đang mặc ngoại trang phần đó, có tủ thì mặc lại). Tải hỏng hay chưa nhập thì
        /// luôn null
        /// </summary>
        public static Jx2Wardrobe GetTt(string body, string part)
        {
            if (string.IsNullOrEmpty(body) || string.IsNullOrEmpty(part)) return null;
            string key = body + "-" + part;
            if (setsTt.TryGetValue(key, out var s)) return s;
#if UNITY_EDITOR
            s = UnityEditor.AssetDatabase.LoadAssetAtPath<Jx2Wardrobe>(AssetTtOf(body, part));
#else
            if (!ttReq.TryGetValue(key, out var req))
            {
                req = UnityWebRequestAssetBundle.GetAssetBundle(Application.streamingAssetsPath + "/" + PackTt(body, part) + "?v=" + Application.buildGUID);
                req.SendWebRequest(); ttReq[key] = req; return null;
            }
            if (!req.isDone) return null;
            AssetBundle b = null;
            if (req.result == UnityWebRequest.Result.Success) b = DownloadHandlerAssetBundle.GetContent(req);
            else Debug.LogWarning("[LacKiem] Không tải được tủ mảnh ngoại trang " + key + ": " + req.error);
            req.Dispose();
            s = b != null ? b.LoadAsset<Jx2Wardrobe>("Jx2Wardrobe_" + body + "_tt_" + part) : null;
#endif
            setsTt[key] = s;
            Debug.Log($"[LacKiem] Tủ mảnh ngoại trang {key}: {(s != null ? $"đầu {s.Head.Length}, thân {s.Body.Length}, chân {s.Leg.Length}" : "không có")}");
            return s;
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
