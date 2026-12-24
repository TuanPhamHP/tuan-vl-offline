using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Cửa nạp bộ động tác JX2 (Jx2HeroImport nướng ra hơn 400 clip). Bộ này không nằm trong Resources: bản web gói thành AssetBundle
    /// riêng trong StreamingAssets (Editor/BuildWeb.PackJx2), vì tệp data chính đã sát trần 25 MiB của Cloudflare. App gọi Load() một
    /// lần lúc khởi động, trước khi dựng nhân vật; trong Editor đọc thẳng từ AssetDatabase. Thiếu gói thì nhân vật chỉ có các động
    /// tác nằm sẵn trong kit.
    /// </summary>
    public static class Jx2Anims
    {
        public const string PACK = "jx2-dong-tac";
        /// <summary>Các dáng người đã nhập (khóa cũng là tên thư mục trong Assets/Game/Art/Jx2 và là HeroKit.Jx2Body)</summary>
        public static readonly string[] BODIES = { "nam_std", "nu_sex" };
        public static string AssetOf(string body) => "Assets/Game/Art/Jx2/" + body + "/Jx2AnimSet_" + body + ".asset";

        static AssetBundle pack;
        static readonly System.Collections.Generic.Dictionary<string, Jx2AnimSet> sets = new System.Collections.Generic.Dictionary<string, Jx2AnimSet>();

        public static IEnumerator Load()
        {
            if (Application.isEditor || pack != null) yield break;
            string url = Application.streamingAssetsPath + "/" + PACK + "?v=" + Application.buildGUID;
            using (var req = UnityWebRequestAssetBundle.GetAssetBundle(url))
            {
                yield return req.SendWebRequest();
                if (req.result != UnityWebRequest.Result.Success) { Debug.LogWarning("[LacKiem] Không tải được gói động tác JX2: " + req.error); yield break; }
                pack = DownloadHandlerAssetBundle.GetContent(req);
            }
            sets.Clear();
        }

        /// <summary>Bộ ngựa của thú cưỡi (Editor/Jx2/Jx2HorseImport.cs): đi chung gói này, tên asset trong gói là Jx2HorseSet</summary>
        public const string HORSE_ASSET = "Assets/Game/Art/Jx2/horse/Jx2HorseSet.asset";
        static Jx2HorseSet horse; static bool horseTried;

        /// <summary>Bộ ngựa JX2; chưa nhập hoặc gói chưa tải thì null (người chơi cưỡi ngựa vô hình, động tác người cưỡi vẫn đúng)</summary>
        public static Jx2HorseSet Horse()
        {
            if (horse != null || horseTried) return horse;
#if UNITY_EDITOR
            horse = UnityEditor.AssetDatabase.LoadAssetAtPath<Jx2HorseSet>(HORSE_ASSET);
#else
            if (pack == null) return null;
            horse = pack.LoadAsset<Jx2HorseSet>("Jx2HorseSet");
#endif
            horseTried = true;
            Debug.Log($"[LacKiem] Ngựa JX2: {(horse != null ? horse.Models.Length + " kiểu, " + horse.Clips.Length + " động tác" : "không có")}");
            return horse;
        }

        /// <summary>Bộ động tác của một dáng người; chưa có (chưa nhập, gói chưa tải) thì null</summary>
        public static Jx2AnimSet Get(string body)
        {
            if (string.IsNullOrEmpty(body)) return null;
            if (sets.TryGetValue(body, out var s)) return s;
#if UNITY_EDITOR
            s = UnityEditor.AssetDatabase.LoadAssetAtPath<Jx2AnimSet>(AssetOf(body));
#else
            s = pack != null ? pack.LoadAsset<Jx2AnimSet>("Jx2AnimSet_" + body) : null;
#endif
            sets[body] = s;
            Debug.Log($"[LacKiem] Động tác JX2 {body}: {(s != null ? s.Clips.Length + " clip" : "không có")}");
            return s;
        }

        /// <summary>Dáng có clip múa gốc (JX2 chỉ cho nữ vào Thúy Yên); dáng khác mượn clip múa của dáng này</summary>
        public const string DANCE_BODY = "nu_sex";
        static readonly System.Collections.Generic.Dictionary<string, (string[], AnimationClip[])> withDance = new System.Collections.Generic.Dictionary<string, (string[], AnimationClip[])>();

        /// <summary>
        /// Bộ động tác của dáng body cộng clip múa mượn của DANCE_BODY (chủ dự án 24/12/2026: nhân vật nam vào Thúy Yên Vũ Tiên chỉ múa
        /// một lần rồi đứng im vì dáng nam JX2 không có clip múa). Clip là Humanoid nên áp sang dáng khác được; chỉ mượn tên dáng body
        /// chưa có, lấy từ bảng động tác của các điệu múa (SkillsJx2.JX2_ANI, chiêu Dance không ngồi tấu)
        /// </summary>
        public static (string[] names, AnimationClip[] clips) GetWithDance(string body)
        {
            var s = Get(body);
            if (s == null || body == DANCE_BODY) return (s?.Names, s?.Clips);
            if (withDance.TryGetValue(body, out var r)) return r;
            var src = Get(DANCE_BODY);
            if (src == null) return (s.Names, s.Clips);
            var names = new System.Collections.Generic.List<string>(s.Names); var clips = new System.Collections.Generic.List<AnimationClip>(s.Clips);
            var have = new System.Collections.Generic.HashSet<string>(s.Names);
            foreach (var kv in LacKiem.Data.SkillsJx2.JX2_ANI)
            {
                var sd = LacKiem.Data.Skills.SKILL[kv.Key];
                if (sd == null || !sd.Dance || sd.Sit) continue;
                foreach (var n in kv.Value)
                {
                    if (have.Contains(n)) continue;
                    int i = System.Array.IndexOf(src.Names, n);
                    if (i < 0 || i >= src.Clips.Length || src.Clips[i] == null) continue;
                    names.Add(n); clips.Add(src.Clips[i]); have.Add(n);
                }
            }
            return withDance[body] = (names.ToArray(), clips.ToArray());
        }
    }
}
