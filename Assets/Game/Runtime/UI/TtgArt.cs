using System.Collections.Generic;
using LacKiem.Present;
using UnityEngine;
using UnityEngine.Networking;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Tranh Tiểu Thế Giới bản 2 (docs/thiet-ke/giao-dien/tieu-the-gioi-2.md mục 10): 423 tệp ở DIR cùng bo-tri.json, thoai.json, chia thành
    /// nhiều AssetBundle theo nhóm (Editor/BuildWeb.PackTtg), nằm ngoài tệp data chính. Nhóm suy từ tên tệp (GroupOf):
    /// <list type="bullet">
    /// <item>CHUNG (gói PACK): mọi tranh trừ nền, cùng hai tệp JSON; tải lúc mở Tiểu Thế Giới hay lúc ItemArt cần icon đan, giữ suốt phiên;</item>
    /// <item>MapGroup(cỡ) (gói tranh-ttg-map-&lt;cỡ&gt;): 6 mảnh nền map_&lt;cỡ&gt;_*; tải khi vào tầng map, giải phóng khi rời;</item>
    /// <item>NenGroup(khu) (gói tranh-ttg-nen-&lt;khu&gt;): nen_&lt;khu&gt;_0, _1; tải khi vào khu, giải phóng khi ra khu.</item>
    /// </list>
    /// Nhóm nền nạp sẵn mọi texture bằng LoadAllAssetsAsync trước khi báo Ready, để lúc dựng màn không khựng vì trình duyệt giải nén.
    /// Release(nhóm) bỏ đệm và hủy cả texture (AssetBundle.Unload(true)): lớp giao diện phải gỡ phần tử đang trỏ tới texture trước khi gọi.
    /// Trong Editor đọc thẳng AssetDatabase, nhóm nào cũng Ready ngay; Release gọi Resources.UnloadAsset từng texture để đo gần đúng.
    ///
    /// Nhóm CU (tranh bản 1, DIR_CU) chỉ dùng cho đảo cũ TtgIsland trong thời gian chuyển tiếp; Phần 6 của kế hoạch đã bỏ đảo cũ và thư mục
    /// Pack/, CO_CU = false nên nhóm này không đóng gói, không tải. Fetch(), Ready, Status, Progress, Error không đối số giờ chỉ là CHUNG.
    /// </summary>
    public static class TtgArt
    {
        /// <summary>Thư mục tranh trong dự án và tên gói chung trong StreamingAssets (Editor/BuildWeb dùng chung)</summary>
        public const string DIR = "Assets/Game/Art/TieuTheGioi/Pack2/", PACK = "tranh-ttg";
        /// <summary>Tên nhóm: gói chung, tranh bản 1</summary>
        public const string CHUNG = "chung", CU = "cu";
        /// <summary>Còn tranh bản 1 (đảo cũ TtgIsland): đã bỏ ở Phần 6 của kế hoạch, tranh bản 1 không đóng gói, không tải nữa</summary>
        public static readonly bool CO_CU = false;
        /// <summary>Thư mục tranh bản 1 và tranh dự trữ của nó (không đóng gói)</summary>
        public const string DIR_CU = "Assets/Game/Art/TieuTheGioi/Pack/";
        public static readonly string[] SPARE_CU = { "sen_thuc_khuya", "nam_nghi_nhieu", "thu_cuu_may_0", "thu_cuu_may_1", "thu_trau_li_0", "thu_trau_li_1", "sv_len_may", "sv_da_trau" };

        /// <summary>Tranh bật mipmap khi nhập (Editor/BuildWeb.WebTextures dùng; luật ở Present/TtgKeys.CoMipmap)</summary>
        public static bool CoMipmap(string name, bool neoDay) => LacKiem.Present.TtgKeys.CoMipmap(name, neoDay);

        /// <summary>Nhóm nền map theo cỡ đảo (1..3)</summary>
        public static string MapGroup(int co) => "map" + co;
        /// <summary>Nhóm nền của một khu (id trong bo-tri.json)</summary>
        public static string NenGroup(string khu) => "nen_" + khu;

        /// <summary>Nhóm của một tệp theo tên (không đuôi): map_&lt;cỡ&gt;_* thuộc nền map, nen_&lt;khu&gt;_&lt;mảnh&gt; thuộc nền khu, còn lại thuộc gói chung</summary>
        public static string GroupOf(string name)
        {
            if (string.IsNullOrEmpty(name)) return CHUNG;
            if (name.Length > 5 && name.StartsWith("map_") && name[4] >= '1' && name[4] <= '9' && name[5] == '_') return "map" + name[4];
            if (name.StartsWith("nen_")) { int i = name.LastIndexOf('_'); if (i > 4) return name.Substring(0, i); }
            return CHUNG;
        }

        /// <summary>Tên tệp gói trong StreamingAssets của một nhóm</summary>
        public static string PackOf(string group)
        {
            if (group == CHUNG) return PACK;
            if (group == CU) return PACK + "-cu";
            if (group.StartsWith("map")) return PACK + "-map-" + group.Substring(3);
            if (group.StartsWith("nen_")) return PACK + "-nen-" + group.Substring(4);
            return PACK + "-" + group;
        }

        public enum State { Idle, Loading, Ready, Failed }

        sealed class Grp
        {
            public string Id;
            public State St;
            public AssetBundle Pack;
            public UnityWebRequest Req;
            public AssetBundleRequest Load;
            public string Error;
            public int Gen;
            public readonly Dictionary<string, Texture2D> Tex = new Dictionary<string, Texture2D>();
            public readonly Dictionary<string, Sprite> Spr = new Dictionary<string, Sprite>();
            public readonly Dictionary<string, string> Text = new Dictionary<string, string>();
            /// <summary>Nạp sẵn mọi texture trước khi báo Ready (nhóm nền)</summary>
            public bool Eager => Id != CHUNG && Id != CU;
        }

        static readonly Dictionary<string, Grp> grps = new Dictionary<string, Grp>();
        static Grp G(string id)
        {
            if (!grps.TryGetValue(id, out var g)) grps[id] = g = new Grp { Id = id, St = Application.isEditor ? State.Ready : State.Idle };
            return g;
        }

        // ---------- Trạng thái theo nhóm ----------

        /// <summary>Bắt đầu tải gói của nhóm nếu chưa có; đang tải hay đã có thì thôi; lần trước lỗi thì tải lại</summary>
        public static void Fetch(string group)
        {
            var g = G(group);
            if (g.St == State.Ready || g.St == State.Loading) return;
            g.St = State.Loading; g.Error = null;
            int gen = ++g.Gen;
            string url = Application.streamingAssetsPath + "/" + PackOf(group) + "?v=" + Application.buildGUID;
            var req = g.Req = UnityWebRequestAssetBundle.GetAssetBundle(url);
            req.SendWebRequest().completed += _ =>
            {
                AssetBundle pack = req.result == UnityWebRequest.Result.Success ? DownloadHandlerAssetBundle.GetContent(req) : null;
                string err = req.error;
                req.Dispose(); if (g.Req == req) g.Req = null;
                // Đã Release trong lúc tải: bỏ luôn gói vừa về
                if (gen != g.Gen) { if (pack != null) pack.Unload(true); return; }
                if (pack == null)
                {
                    g.St = State.Failed; g.Error = err ?? "gói hỏng";
                    Debug.LogWarning("[LacKiem] Không tải được gói tranh Tiểu Thế Giới " + PackOf(group) + ": " + g.Error);
                    return;
                }
                g.Pack = pack;
                if (!g.Eager) { g.St = State.Ready; return; }
                var load = g.Load = pack.LoadAllAssetsAsync<Texture2D>();
                load.completed += __ =>
                {
                    if (g.Load == load) g.Load = null;
                    if (gen != g.Gen) return;
                    foreach (var o in load.allAssets) if (o is Texture2D t) g.Tex[t.name] = t;
                    g.St = State.Ready;
                };
            };
        }

        /// <summary>Trạng thái tải của nhóm</summary>
        public static State StateOf(string group) => G(group).St;
        /// <summary>Gói của nhóm đã sẵn sàng (nhóm nền: mọi texture đã nạp)</summary>
        public static bool IsReady(string group) => G(group).St == State.Ready;
        /// <summary>Lý do lần tải gần nhất của nhóm thất bại (hiện cho người chơi)</summary>
        public static string ErrorOf(string group) => G(group).Error;
        /// <summary>Phần đã tải của nhóm (0..1); nhóm nền tính cả bước nạp texture</summary>
        public static float ProgressOf(string group)
        {
            var g = G(group);
            if (g.St == State.Ready) return 1;
            if (g.St != State.Loading) return 0;
            float k = g.Eager ? 0.85f : 1f;
            if (g.Req != null) return g.Req.downloadProgress * k;
            if (g.Load != null) return k + g.Load.progress * (1 - k);
            return k;
        }

        /// <summary>
        /// Giải phóng nhóm: bỏ mọi mục đệm của nhóm và hủy texture, sprite đã nạp (bản build: AssetBundle.Unload(true); Editor:
        /// Resources.UnloadAsset). Đang tải thì gói về sau bị bỏ luôn. Gỡ mọi phần tử giao diện đang dùng tranh của nhóm trước khi gọi.
        /// </summary>
        public static void Release(string group)
        {
            if (!grps.TryGetValue(group, out var g)) return;
            g.Gen++;
#if UNITY_EDITOR
            foreach (var t in g.Tex.Values) if (t != null) Resources.UnloadAsset(t);
#endif
            g.Tex.Clear(); g.Spr.Clear(); g.Text.Clear();
            if (g.Pack != null) { g.Pack.Unload(true); g.Pack = null; }
            g.Load = null; g.Error = null;
            if (g.Req != null) { g.Req.Abort(); g.Req = null; }
            g.St = Application.isEditor ? State.Ready : State.Idle;
        }

        // ---------- Trạng thái gộp cho code cũ (CHUNG cộng CU) ----------

        /// <summary>Tải gói chung (và gói tranh bản 1 khi còn CO_CU): dùng cho đảo cũ</summary>
        public static void Fetch() { Fetch(CHUNG); if (CO_CU) Fetch(CU); }
        /// <summary>Gói chung (và gói tranh bản 1) đã sẵn sàng</summary>
        public static bool Ready => IsReady(CHUNG) && (!CO_CU || IsReady(CU));
        /// <summary>Trạng thái gộp: lỗi nếu có gói lỗi, đang tải nếu có gói đang tải</summary>
        public static State Status
        {
            get
            {
                State a = StateOf(CHUNG), b = CO_CU ? StateOf(CU) : State.Ready;
                if (a == State.Failed || b == State.Failed) return State.Failed;
                if (a == State.Loading || b == State.Loading) return State.Loading;
                if (a == State.Ready && b == State.Ready) return State.Ready;
                return State.Idle;
            }
        }
        /// <summary>Lý do lỗi của lần tải gần nhất (gói chung trước)</summary>
        public static string Error => ErrorOf(CHUNG) ?? (CO_CU ? ErrorOf(CU) : null);
        /// <summary>Phần đã tải (0..1), trung bình hai gói</summary>
        public static float Progress => CO_CU ? (ProgressOf(CHUNG) + ProgressOf(CU)) / 2 : ProgressOf(CHUNG);

        // ---------- Đọc tranh, chữ ----------

        /// <summary>Tranh theo tên tệp (không đuôi), tìm trong nhóm của tên ở Pack2 rồi tới tranh bản 1; thiếu hay gói chưa tải thì null</summary>
        public static Texture2D Tex(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            var g = G(GroupOf(name));
            if (g.Tex.TryGetValue(name, out var t)) return t;
            if (CO_CU && grps.TryGetValue(CU, out var gc) && gc.Tex.TryGetValue(name, out t) && t != null) return t;
#if UNITY_EDITOR
            t = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>(DIR + name + ".png");
            if (t == null && CO_CU) { t = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>(DIR_CU + name + ".png"); if (t != null) { G(CU).Tex[name] = t; return t; } }
#else
            if (g.Pack == null) return null;
            t = g.Pack.LoadAsset<Texture2D>(name);
            if (t == null && CO_CU && grps.TryGetValue(CU, out gc) && gc.Pack != null) { t = gc.Pack.LoadAsset<Texture2D>(name); if (t != null) { gc.Tex[name] = t; return t; } }
#endif
            if (t == null) Debug.LogWarning("[LacKiem] Thiếu tranh Tiểu Thế Giới: " + name);
            g.Tex[name] = t;
            return t;
        }

        /// <summary>
        /// Sprite theo tên tệp, giữ điểm neo và PPU đặt trong .meta. Trong thời gian chuyển tiếp đọc tranh bản 1 trước (đảo cũ dựng bằng
        /// SpriteRenderer theo số đo của tranh cũ), không có mới tới Pack2
        /// </summary>
        public static Sprite Sprite(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            Sprite s;
            if (CO_CU)
            {
                var gc = G(CU);
                if (gc.Spr.TryGetValue(name, out s) && s != null) return s;
#if UNITY_EDITOR
                s = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(DIR_CU + name + ".png");
#else
                s = gc.Pack != null ? gc.Pack.LoadAsset<Sprite>(name) : null;
#endif
                if (s != null) { gc.Spr[name] = s; return s; }
            }
            var g = G(GroupOf(name));
            if (g.Spr.TryGetValue(name, out s)) return s;
#if UNITY_EDITOR
            s = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(DIR + name + ".png");
#else
            if (g.Pack == null) return null;
            s = g.Pack.LoadAsset<Sprite>(name);
#endif
            if (s == null) Debug.LogWarning("[LacKiem] Thiếu sprite Tiểu Thế Giới: " + name);
            g.Spr[name] = s;
            return s;
        }

        /// <summary>Nội dung một tệp JSON trong gói chung theo tên (không đuôi: "bo-tri", "thoai"); gói chưa tải hay thiếu thì null</summary>
        public static string Json(string name)
        {
            var g = G(CHUNG);
            if (g.Text.TryGetValue(name, out var s)) return s;
            TextAsset a;
#if UNITY_EDITOR
            a = UnityEditor.AssetDatabase.LoadAssetAtPath<TextAsset>(DIR + name + ".json");
#else
            if (g.Pack == null) return null;
            a = g.Pack.LoadAsset<TextAsset>(name);
#endif
            if (a == null) { Debug.LogWarning("[LacKiem] Thiếu tệp Tiểu Thế Giới: " + name + ".json"); return null; }
            g.Text[name] = s = a.text;
            return s;
        }

        static TtgBoTri boTri;
        static TtgThoai thoai;
        /// <summary>bo-tri.json đã đọc (đọc một lần, giữ suốt phiên); gói chung chưa tải thì null</summary>
        public static TtgBoTri BoTri => boTri ?? (Json("bo-tri") is string s ? boTri = TtgBoTri.Parse(s) : null);
        /// <summary>thoai.json đã đọc (đọc một lần, giữ suốt phiên); gói chung chưa tải thì null</summary>
        public static TtgThoai Thoai => thoai ?? (Json("thoai") is string s ? thoai = TtgThoai.Parse(s) : null);
    }
}
