using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Tranh Tiểu Thế Giới của agent thiết kế (docs/thiet-ke/giao-dien/tieu-the-gioi.md mục 7): 171 tệp ở DIR, gói thành AssetBundle
    /// riêng (Editor/BuildWeb.PackTtg) nằm ngoài tệp data chính, tải lần đầu khi người chơi vào đảo (không chặn lúc khởi động như gói
    /// tranh đồ). Trong Editor đọc thẳng AssetDatabase. Lưu đệm cả kết quả thiếu; tải lỗi thì State là Failed, giao diện hiện nút thử lại.
    /// </summary>
    public static class TtgArt
    {
        /// <summary>Thư mục tranh trong dự án và tên tệp gói trong StreamingAssets (Editor/BuildWeb dùng chung)</summary>
        public const string DIR = "Assets/Game/Art/TieuTheGioi/Pack/", PACK = "tranh-ttg";
        /// <summary>Tranh dự trữ (mục 7: đã vẽ, code chưa có hệ thống dùng): không đóng gói</summary>
        public static readonly string[] SPARE = { "sen_thuc_khuya", "nam_nghi_nhieu", "thu_cuu_may_0", "thu_cuu_may_1", "thu_trau_li_0", "thu_trau_li_1", "sv_len_may", "sv_da_trau" };

        public enum State { Idle, Loading, Ready, Failed }
        static State state = Application.isEditor ? State.Ready : State.Idle;
        public static State Status => state;
        public static bool Ready => state == State.Ready;
        /// <summary>Lý do lần tải gần nhất thất bại (hiện cho người chơi)</summary>
        public static string Error { get; private set; }
        /// <summary>Phần đã tải (0..1) khi đang tải</summary>
        public static float Progress => req != null && !req.isDone ? req.downloadProgress : state == State.Ready ? 1 : 0;

        static readonly Dictionary<string, Texture2D> tex = new Dictionary<string, Texture2D>();
        static readonly Dictionary<string, Sprite> spr = new Dictionary<string, Sprite>();
        static AssetBundle pack;
        static UnityWebRequest req;

        /// <summary>Bắt đầu tải gói nếu chưa có (gọi lúc mở Tiểu Thế Giới); đang tải hay đã có thì thôi; lần trước lỗi thì tải lại</summary>
        public static void Fetch()
        {
            if (state == State.Ready || state == State.Loading) return;
            state = State.Loading; Error = null;
            string url = Application.streamingAssetsPath + "/" + PACK + "?v=" + Application.buildGUID;
            req = UnityWebRequestAssetBundle.GetAssetBundle(url);
            req.SendWebRequest().completed += _ =>
            {
                if (req.result == UnityWebRequest.Result.Success) pack = DownloadHandlerAssetBundle.GetContent(req);
                if (pack != null) { state = State.Ready; tex.Clear(); spr.Clear(); }
                else
                {
                    state = State.Failed; Error = req.error ?? "gói hỏng";
                    Debug.LogWarning("[LacKiem] Không tải được gói tranh Tiểu Thế Giới: " + Error);
                }
                req.Dispose(); req = null;
            };
        }

        /// <summary>Tranh theo tên tệp (không đuôi); thiếu hay gói chưa tải thì null</summary>
        public static Texture2D Tex(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            if (tex.TryGetValue(name, out var t)) return t;
#if UNITY_EDITOR
            t = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>(DIR + name + ".png");
#else
            if (pack == null) return null;
            t = pack.LoadAsset<Texture2D>(name);
#endif
            if (t == null) Debug.LogWarning("[LacKiem] Thiếu tranh Tiểu Thế Giới: " + name);
            tex[name] = t;
            return t;
        }

        /// <summary>Sprite theo tên tệp, giữ điểm neo và PPU đặt trong .meta (dựng đảo bằng SpriteRenderer)</summary>
        public static Sprite Sprite(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            if (spr.TryGetValue(name, out var s)) return s;
#if UNITY_EDITOR
            s = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(DIR + name + ".png");
#else
            if (pack == null) return null;
            s = pack.LoadAsset<Sprite>(name);
#endif
            if (s == null) Debug.LogWarning("[LacKiem] Thiếu sprite Tiểu Thế Giới: " + name);
            spr[name] = s;
            return s;
        }
    }
}
