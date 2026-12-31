using System;
using System.Collections;
using System.Collections.Generic;
using LacKiem.Data;
using UnityEngine;
using UnityEngine.Networking;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Hình của map tĩnh lấy từ JX2 (Jx2Maps): nền ghép sẵn từng vùng 512 × 512 px của map gốc (JPG, thu về Index.tile px) và sprite vật thể
    /// (nhà, cây, tường; PNG bảng 256 màu, đã cắt viền) đặt đúng điểm ảnh gốc. Ảnh gốc không xoay; lưới ô của game là lưới JX2 xoay 45 độ
    /// (Tools/Jx2Gen/jx2world.py), nên điểm ảnh (px, py) nằm ở (px / Ppu − OffY / 2, −py / Ppu − OffY / 4 − 0,5) trên màn hình, trùng Iso.W
    /// của ô tương ứng. Vật thể xếp trước sau với nhân vật theo Iso.Order của điểm sắp xếp gốc; vật không có điểm sắp xếp vẽ trên cùng.
    ///
    /// Dữ liệu là gói nhị phân tự đóng (không qua Unity import, không AssetBundle): jxm-&lt;id&gt;.json là chỉ mục, jxm-&lt;id&gt;-t&lt;bx&gt;_&lt;by&gt;.bin
    /// chứa nền của một khối 8 × 8 vùng, jxm-&lt;id&gt;-s&lt;k&gt;.bin chứa sprite (khoảng 2 MB mỗi gói). Gói: "JXP1", số mục, bảng (vị trí, độ dài).
    /// Chỉ nạp phần quanh máy quay: mỗi khung tính khung nhìn theo điểm ảnh gốc, tải gói cần (tối đa FETCH yêu cầu song song, giữ PACK_KEEP gói
    /// trong bộ nhớ), giải mã ảnh trong ngân sách DECODE ảnh mỗi khung, nhả ảnh ra xa khung nhìn quá FAR px. Map lớn (tới 1.500 vùng) vẫn
    /// chỉ giữ vài chục texture. Thư mục dữ liệu: Editor và bản máy tính đọc &lt;dự án&gt;/Jx2Data/maps (sinh bằng jx2world.py, không lên git);
    /// bản web đọc StreamingAssets/jxm (BuildWeb chép sang sau khi build).
    /// </summary>
    public sealed class Jx2MapView
    {
        public const string WEB_DIR = "jxm";
        const int TILE_ORDER = -31000, TOP_ORDER = 30000;
        /// <summary>Lề nạp quanh khung nhìn và khoảng nhả (px gốc)</summary>
        const float NEAR = 384, FAR = 1100;
        const int FETCH = 3, PACK_KEEP = 10, DECODE = 4, SPRITE_KEEP = 160;

        [Serializable] sealed class Index { public int id; public float ppu, offY; public int tile, region, nx, ny; public string[] tilePacks; public int[] tiles; public string[] sprPacks; public int[] sprites; public int[] objs; public string overview; }
        const int TS = 4, SS = 6, OS = 6;   // số nguyên mỗi bản ghi nền, sprite, vật thể trong Index

        static string dir;
        /// <summary>Thư mục (hoặc địa chỉ) chứa gói map</summary>
        public static string DataUrl
        {
            get
            {
                if (dir != null) return dir;
#if UNITY_WEBGL && !UNITY_EDITOR
                dir = Application.streamingAssetsPath + "/" + WEB_DIR;
#else
                // Bản Android: gói map nằm trong APK (Editor/BuildAndroid chép vào StreamingAssets trước khi build), đọc qua jar:file://
                if (Application.platform == RuntimePlatform.Android) return dir = Application.streamingAssetsPath + "/" + WEB_DIR;
                var p = System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath, "..", "Jx2Data", "maps"));
                if (!System.IO.Directory.Exists(p)) p = System.IO.Path.Combine(Application.streamingAssetsPath, WEB_DIR);
                dir = "file://" + p.Replace('\\', '/');
#endif
                return dir;
            }
        }

        /// <summary>Đang tải hoặc còn ảnh chờ giải mã trong khung nhìn (công cụ chụp đợi tới khi xong)</summary>
        public static bool Busy { get; private set; }

        Transform root;
        MonoBehaviour host;
        string cur;
        Index ix;
        int ver;
        readonly Dictionary<string, byte[]> packs = new Dictionary<string, byte[]>();
        readonly List<string> packAge = new List<string>();
        readonly HashSet<string> fetching = new HashSet<string>(), failed = new HashSet<string>();
        readonly Dictionary<int, SpriteRenderer> tileOn = new Dictionary<int, SpriteRenderer>();
        readonly Dictionary<int, SpriteRenderer> objOn = new Dictionary<int, SpriteRenderer>();
        sealed class Spr { public Texture2D Tex; public Sprite S; public int Refs; public float Last; }
        readonly Dictionary<int, Spr> sprs = new Dictionary<int, Spr>();
        readonly List<int> want = new List<int>(), drop = new List<int>();
        readonly Stack<SpriteRenderer> pool = new Stack<SpriteRenderer>();
        float tick;
        /// <summary>Tranh toàn map đã thu nhỏ (jxm-&lt;id&gt;-o.jpg) cho bảng Bản đồ và minimap; null khi chưa tải xong</summary>
        public Texture2D OverviewTex { get; private set; }

        public static bool Handles(string mapId) => Jx2Maps.Has(mapId);
        /// <summary>Tiền tố tên gói ("jxm-&lt;id gốc&gt;") của mọi map JX2 trong dữ liệu game (BuildWeb chỉ chép các gói này)</summary>
        public static List<string> PackStems() { var r = new List<string>(); foreach (var m in Jx2Maps.ALL.Values) r.Add("jxm-" + m.Jx); return r; }

        public void Clear()
        {
            ver++; cur = null; ix = null;
            if (OverviewTex) UnityEngine.Object.Destroy(OverviewTex);
            OverviewTex = null;
            foreach (var kv in tileOn) FreeTile(kv.Value);
            tileOn.Clear();
            objOn.Clear();
            foreach (var kv in sprs) { if (kv.Value.S) UnityEngine.Object.Destroy(kv.Value.S); if (kv.Value.Tex) UnityEngine.Object.Destroy(kv.Value.Tex); }
            sprs.Clear(); packs.Clear(); packAge.Clear(); fetching.Clear(); failed.Clear(); pool.Clear();
            root = null; Busy = false;
        }

        /// <summary>Dựng hình map id dưới mapRoot (WorldView hủy mapRoot khi đổi map; gọi Clear trước khi dựng map khác)</summary>
        public void Build(MonoBehaviour h, Transform mapRoot, string id)
        {
            Clear();
            cur = id; host = h;
            root = new GameObject("Jx2Map " + id).transform; root.SetParent(mapRoot, false);
            Busy = true;
            host.StartCoroutine(LoadIndex(id, ver));
        }

        IEnumerator LoadIndex(string id, int v)
        {
            int jx = Jx2Maps.ALL[id].Jx;
            using (var req = UnityWebRequest.Get(DataUrl + "/jxm-" + jx + ".json"))
            {
                yield return req.SendWebRequest();
                if (v != ver) yield break;
                if (req.result != UnityWebRequest.Result.Success) { Debug.LogWarning("[LacKiem] Thiếu hình map JX2 " + id + " (" + req.error + "). Chạy Tools/Jx2Gen/jx2world.py art."); Busy = false; yield break; }
                ix = JsonUtility.FromJson<Index>(req.downloadHandler.text);
            }
            if (string.IsNullOrEmpty(ix.overview)) yield break;
            using (var req = UnityWebRequest.Get(DataUrl + "/" + ix.overview))
            {
                yield return req.SendWebRequest();
                if (v != ver || req.result != UnityWebRequest.Result.Success) yield break;
                OverviewTex = Decode(req.downloadHandler.data, false);
            }
        }

        /// <summary>
        /// Đặt tạm tranh toàn map đúng chỗ ảnh gốc trên màn hình (At(0, 0) tới At(rộng, cao)), trên mọi thứ khác, để máy quay chụp tranh toàn
        /// map của WorldView.Overview chụp lại; trả GameObject để hủy sau khi chụp, null khi tranh chưa tải xong
        /// </summary>
        public GameObject OverviewStandIn()
        {
            if (OverviewTex == null || ix == null || root == null) return null;
            float wUnits = ix.nx * ix.region / ix.ppu;
            var sp = Sprite.Create(OverviewTex, new Rect(0, 0, OverviewTex.width, OverviewTex.height), new Vector2(0, 1), OverviewTex.width / wUnits, 0, SpriteMeshType.FullRect);
            var go = new GameObject("lk-overview-jx2"); go.transform.SetParent(root, false); go.transform.localPosition = At(0, 0);
            var r = go.AddComponent<SpriteRenderer>(); r.sprite = sp; r.sortingOrder = 32767;
            if (Shapes.SpriteMat) r.sharedMaterial = Shapes.SpriteMat;
            return go;
        }

        Vector3 At(float px, float py) => new Vector3(px / ix.ppu - ix.offY / 2, -py / ix.ppu - ix.offY / 4 - 0.5f, 0);

        /// <summary>Gọi mỗi khung sau khi đặt máy quay: nạp, giải mã, nhả theo khung nhìn</summary>
        public void Tick(Camera cam)
        {
            if (ix == null || root == null || cam == null) return;
            // khung nhìn theo điểm ảnh gốc của map
            var c = cam.transform.position; float hh = cam.orthographicSize, hw = hh * cam.aspect;
            float x0 = (c.x - hw + ix.offY / 2) * ix.ppu, x1 = (c.x + hw + ix.offY / 2) * ix.ppu;
            float y0 = (-(c.y + hh) - ix.offY / 4 - 0.5f) * ix.ppu, y1 = (-(c.y - hh) - ix.offY / 4 - 0.5f) * ix.ppu;
            float cx = (x0 + x1) / 2, cy = (y0 + y1) / 2;
            int budget = DECODE; bool busy = false;

            // ----- nền -----
            int R = ix.region;
            want.Clear();
            for (int i = 0; i < ix.tiles.Length / TS; i++)
            {
                float tx = ix.tiles[i * TS] * R, ty = ix.tiles[i * TS + 1] * R;
                bool near = tx + R > x0 - NEAR && tx < x1 + NEAR && ty + R > y0 - NEAR && ty < y1 + NEAR;
                bool far = tx + R < x0 - FAR || tx > x1 + FAR || ty + R < y0 - FAR || ty > y1 + FAR;
                if (tileOn.ContainsKey(i)) { if (far) drop.Add(i); }
                else if (near) want.Add(i);
            }
            foreach (var i in drop) { FreeTile(tileOn[i]); tileOn.Remove(i); }
            drop.Clear();
            // gần tâm khung nhìn trước
            want.Sort((a, b) => Dist2(a, cx, cy).CompareTo(Dist2(b, cx, cy)));
            foreach (var i in want)
            {
                var data = Entry(ix.tilePacks[ix.tiles[i * TS + 2]], ix.tiles[i * TS + 3]);
                if (data == null) { busy = true; continue; }
                if (budget <= 0) { busy = true; continue; }
                budget--;
                var tex = Decode(data, false);
                if (tex == null) continue;
                float side = (float)R / ix.ppu;
                // ảnh nền phủ dư nửa điểm ảnh mỗi cạnh để mép hai vùng không hở
                var sp = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0, 1), tex.width / (side + 1f / ix.ppu), 0, SpriteMeshType.FullRect);
                var r = Get("t"); r.sprite = sp; r.sortingOrder = TILE_ORDER; r.transform.localPosition = At(ix.tiles[i * TS] * R, ix.tiles[i * TS + 1] * R);
                tileOn[i] = r;
            }

            // ----- vật thể (kiểm khung mỗi 0,1 giây; giải mã theo ngân sách còn lại) -----
            tick -= Time.unscaledDeltaTime;
            if (tick <= 0 || budget > 0)
            {
                tick = 0.1f;
                int n = ix.objs.Length / OS;
                for (int k = 0; k < n; k++)
                {
                    int o = k * OS, s = ix.objs[o] * SS;
                    float ox = ix.objs[o + 1] + ix.sprites[s + 4], oy = ix.objs[o + 2] + ix.sprites[s + 5], w = ix.sprites[s], h = ix.sprites[s + 1];
                    bool on = objOn.ContainsKey(k);
                    if (on)
                    {
                        if (ox + w < x0 - FAR || ox > x1 + FAR || oy + h < y0 - FAR || oy > y1 + FAR) drop.Add(k);
                        continue;
                    }
                    if (ox + w < x0 - NEAR || ox > x1 + NEAR || oy + h < y0 - NEAR || oy > y1 + NEAR) continue;
                    var sp = SpriteOf(ix.objs[o], ref budget, ref busy);
                    if (sp == null) continue;
                    var r = Get("o"); r.sprite = sp.S; sp.Refs++;
                    r.sortingOrder = ix.objs[o + 5] != 0 ? TOP_ORDER : Iso.Order(ix.objs[o + 3] / 100.0, ix.objs[o + 4] / 100.0);
                    r.transform.localPosition = At(ox, oy);
                    objOn[k] = r;
                }
                foreach (var k in drop)
                {
                    var r = objOn[k]; objOn.Remove(k);
                    if (sprs.TryGetValue(ix.objs[k * OS], out var sp)) { sp.Refs--; sp.Last = Time.unscaledTime; }
                    r.sprite = null; r.gameObject.SetActive(false); pool.Push(r);
                }
                drop.Clear();
                TrimSprites();
            }
            Busy = busy || fetching.Count > 0 || (!string.IsNullOrEmpty(ix.overview) && OverviewTex == null);
        }

        float Dist2(int i, float cx, float cy)
        {
            float x = ix.tiles[i * TS] * ix.region + ix.region / 2 - cx, y = ix.tiles[i * TS + 1] * ix.region + ix.region / 2 - cy;
            return x * x + y * y;
        }

        Spr SpriteOf(int s, ref int budget, ref bool busy)
        {
            if (sprs.TryGetValue(s, out var have)) return have;
            var data = Entry(ix.sprPacks[ix.sprites[s * SS + 2]], ix.sprites[s * SS + 3]);
            if (data == null || budget <= 0) { busy = true; return null; }
            budget--;
            var tex = Decode(data, true);
            if (tex == null) { sprs[s] = null; return null; }
            var sp = new Spr { Tex = tex, S = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0, 1), ix.ppu * tex.width / Mathf.Max(1, ix.sprites[s * SS]), 0, SpriteMeshType.FullRect) };
            sprs[s] = sp;
            return sp;
        }

        /// <summary>Nhả sprite không còn vật nào dùng khi giữ quá SPRITE_KEEP, cũ nhất trước</summary>
        void TrimSprites()
        {
            if (sprs.Count <= SPRITE_KEEP) return;
            int over = sprs.Count - SPRITE_KEEP;
            var idle = new List<KeyValuePair<int, Spr>>();
            foreach (var kv in sprs) if (kv.Value == null || kv.Value.Refs <= 0) idle.Add(kv);
            idle.Sort((a, b) => (a.Value?.Last ?? 0).CompareTo(b.Value?.Last ?? 0));
            for (int i = 0; i < idle.Count && i < over; i++)
            {
                var v = idle[i].Value;
                if (v != null) { UnityEngine.Object.Destroy(v.S); UnityEngine.Object.Destroy(v.Tex); }
                sprs.Remove(idle[i].Key);
            }
        }

        static Texture2D Decode(byte[] data, bool alpha)
        {
            var tex = new Texture2D(2, 2, alpha ? TextureFormat.RGBA32 : TextureFormat.RGB24, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            if (!tex.LoadImage(data, true)) { UnityEngine.Object.Destroy(tex); return null; }
            tex.wrapMode = TextureWrapMode.Clamp; tex.filterMode = FilterMode.Bilinear;
            return tex;
        }

        SpriteRenderer Get(string name)
        {
            SpriteRenderer r;
            if (pool.Count > 0) { r = pool.Pop(); r.gameObject.SetActive(true); }
            else
            {
                var go = new GameObject(name); go.transform.SetParent(root, false);
                r = go.AddComponent<SpriteRenderer>();
                if (Shapes.SpriteMat) r.sharedMaterial = Shapes.SpriteMat;
            }
            return r;
        }

        void FreeTile(SpriteRenderer r)
        {
            if (!r) return;
            var sp = r.sprite;
            if (sp) { var t = sp.texture; UnityEngine.Object.Destroy(sp); if (t) UnityEngine.Object.Destroy(t); }
            r.sprite = null; r.gameObject.SetActive(false); pool.Push(r);
        }

        /// <summary>Byte của mục i trong gói name; gói chưa có thì xin tải và trả null</summary>
        byte[] Entry(string name, int i)
        {
            if (!packs.TryGetValue(name, out var b))
            {
                if (!fetching.Contains(name) && !failed.Contains(name) && fetching.Count < FETCH) { fetching.Add(name); host.StartCoroutine(Fetch(name, ver)); }
                return null;
            }
            int at = packAge.IndexOf(name); if (at >= 0 && at != packAge.Count - 1) { packAge.RemoveAt(at); packAge.Add(name); }
            if (b.Length < 8 || i >= BitConverter.ToInt32(b, 4)) return null;
            int off = BitConverter.ToInt32(b, 8 + 8 * i), len = BitConverter.ToInt32(b, 12 + 8 * i);
            if (off < 0 || len <= 0 || off + len > b.Length) return null;
            var r = new byte[len]; Buffer.BlockCopy(b, off, r, 0, len);
            return r;
        }

        IEnumerator Fetch(string name, int v)
        {
            using (var req = UnityWebRequest.Get(DataUrl + "/" + name))
            {
                yield return req.SendWebRequest();
                if (v != ver) yield break;
                fetching.Remove(name);
                var b = req.result == UnityWebRequest.Result.Success ? req.downloadHandler.data : null;
                if (b == null || b.Length < 8 || b[0] != 'J' || b[1] != 'X' || b[2] != 'P' || b[3] != '1')
                {
                    failed.Add(name); Debug.LogWarning("[LacKiem] Không tải được gói map " + name + ": " + req.error); yield break;
                }
                packs[name] = b; packAge.Add(name);
                while (packAge.Count > PACK_KEEP) { packs.Remove(packAge[0]); packAge.RemoveAt(0); }
            }
        }
    }
}
