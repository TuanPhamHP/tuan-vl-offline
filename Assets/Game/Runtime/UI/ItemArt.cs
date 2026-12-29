using System.Collections;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.Networking;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Bảng tra tranh đồ, dược phẩm và hàng cửa hàng linh thạch theo id tranh (thay artUrl của src/ui/art.ts). Tranh là PNG trong
    /// Assets/Game/Art/Items/Pack/, cắt bằng scripts/item-art.py: &lt;id&gt; 512 px cho thẻ, &lt;id&gt;_s 128 px cho ô.
    /// Thư mục này không nằm trong Resources: bản web gói nó thành AssetBundle riêng (Editor/BuildWeb.PackItems ghi vào
    /// StreamingAssets/&lt;PACK&gt;), vì tệp data chính đã sát trần 25 MiB của Cloudflare. App gọi Load() một lần lúc khởi động rồi mới
    /// dựng game; trong Editor tranh đọc thẳng từ AssetDatabase nên không cần gói.
    /// Nạp lần đầu khi cần rồi giữ trong cache (cả kết quả thiếu); thiếu tranh thì trả null, giao diện vẽ ô thường.
    /// Đây là cửa duy nhất nạp tranh đồ: bảng, HUD và hình đồ rơi (World/DropView) đều gọi qua lớp này.
    /// </summary>
    public static class ItemArt
    {
        /// <summary>Thư mục tranh trong dự án và tên tệp gói trong StreamingAssets (Editor/BuildWeb dùng chung)</summary>
        public const string DIR = "Assets/Game/Art/Items/Pack/", PACK = "tranh-do";

        static readonly Dictionary<string, Texture2D> cache = new Dictionary<string, Texture2D>();
        static AssetBundle pack;

        /// <summary>
        /// Tải gói tranh của bản build (một lần, lúc khởi động). Địa chỉ kèm buildGUID để mỗi bản build lấy đúng gói của nó, không
        /// dính bản trình duyệt đã lưu. Tải lỗi thì game vẫn chạy, ô đồ vẽ hình thường. Trong Editor không làm gì.
        /// </summary>
        public static IEnumerator Load()
        {
            if (Application.isEditor || pack != null) yield break;
            string url = Application.streamingAssetsPath + "/" + PACK + "?v=" + Application.buildGUID;
            using (var req = UnityWebRequestAssetBundle.GetAssetBundle(url))
            {
                yield return req.SendWebRequest();
                if (req.result != UnityWebRequest.Result.Success) { Debug.LogWarning("[LacKiem] Không tải được gói tranh đồ: " + req.error); yield break; }
                pack = DownloadHandlerAssetBundle.GetContent(req);
            }
            // Kết quả thiếu đã lưu trước khi có gói (nếu có) không còn đúng
            cache.Clear();
        }

        public static Texture2D Get(string artId, bool small)
        {
            if (string.IsNullOrEmpty(artId)) return null;
            string key = small ? artId + "_s" : artId;
            if (cache.TryGetValue(key, out var t)) return t;
#if UNITY_EDITOR
            t = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>(DIR + key + ".png");
#else
            t = pack != null ? pack.LoadAsset<Texture2D>(key) : null;
#endif
            cache[key] = t;
            return t;
        }

        /// <summary>Id tranh của món đồ: lớp nền tra theo LookKey (ô, loại vũ khí, bậc tranh)</summary>
        public static string IdOf(Item it) => it == null ? null : Items.ItemLook(it)?.Art;

        /// <summary>Icon của một mẫu JX2 (Khí Phường hiện các mẫu có thể ra); chưa nạp atlas thì null</summary>
        public static Texture2D Jx2IconOf(ItemTpl t) => t != null && atlas != null ? Jx2Icon(t.Icon) : null;

        /// <summary>Tranh món: món JX2 lấy icon của mẫu trong atlas (cùng một icon 36 px cho ô và thẻ); đồ lớp nền theo IdOf</summary>
        public static Texture2D Of(Item it, bool small)
        {
            // Thương Hải Châu: icon gốc JX2 theo loại, cấp trong atlas châu (Tools/Jx2Gen/gen_left_pearl.py)
            if (ThuongHai.Is(it)) return Pearl(it);
            var t = it != null ? Jx2Items.Get(it.T) : null;
            if (t != null && atlas != null) return Jx2Icon(t.Icon);
            return Get(IdOf(it), small);
        }

        /* ---------- Đồ JX2: bảng mẫu và atlas icon (Tools/Jx2Gen/gen_items.py) ---------- */
        static Texture2D atlas;
        static readonly Dictionary<int, Texture2D> jxIcons = new Dictionary<int, Texture2D>();

        /// <summary>
        /// Nạp bảng mẫu đồ JX2 và atlas icon trước khi dựng game. Bản web tải từ StreamingAssets (Editor/BuildWeb.CopyJx2Items chép
        /// sang, địa chỉ kèm buildGUID); Editor đọc thẳng Jx2Data của dự án. Thiếu bảng thì game chạy với đồ lớp nền cũ
        /// </summary>
        public static IEnumerator LoadJx2()
        {
            if (Jx2Items.Loaded && atlas != null) yield break;
            if (Application.platform != RuntimePlatform.WebGLPlayer) { LoadJx2Local(); yield break; }
            string bas = Application.streamingAssetsPath + "/", v = "?v=" + Application.buildGUID;
            // Bảng dòng thuộc tính trước bảng mẫu (dòng cố định của mẫu quy đổi theo bảng này)
            using (var req = UnityWebRequest.Get(bas + Jx2Attrs.TSV + v))
            {
                yield return req.SendWebRequest();
                if (req.result == UnityWebRequest.Result.Success) Jx2Attrs.Load(req.downloadHandler.text);
                else Debug.LogWarning("[LacKiem] Không tải được bảng dòng thuộc tính JX2: " + req.error);
            }
            using (var req = UnityWebRequest.Get(bas + Jx2Attrs.SUITS_TSV + v))
            {
                yield return req.SendWebRequest();
                if (req.result == UnityWebRequest.Result.Success) Jx2Attrs.LoadSuits(req.downloadHandler.text);
                else Debug.LogWarning("[LacKiem] Không tải được bảng bộ đồ JX2: " + req.error);
            }
            using (var req = UnityWebRequest.Get(bas + Jx2Items.TSV + v))
            {
                yield return req.SendWebRequest();
                if (req.result != UnityWebRequest.Result.Success) { Debug.LogWarning("[LacKiem] Không tải được bảng đồ JX2: " + req.error); yield break; }
                Jx2Items.Load(req.downloadHandler.text);
            }
            using (var req = UnityWebRequest.Get(bas + Jx2Items.ATLAS + v))
            {
                yield return req.SendWebRequest();
                if (req.result == UnityWebRequest.Result.Success) SetAtlas(req.downloadHandler.data);
                else Debug.LogWarning("[LacKiem] Không tải được icon đồ JX2: " + req.error);
            }
            // Mật Tịch JX2 (Data/Jx2Books.cs): hai bảng và atlas icon nhỏ; bìa lớn tải lúc mở tab Mật tịch (BookBig)
            string books = null, jues = null;
            using (var req = UnityWebRequest.Get(bas + Jx2Books.TSV + v)) { yield return req.SendWebRequest(); if (req.result == UnityWebRequest.Result.Success) books = req.downloadHandler.text; }
            using (var req = UnityWebRequest.Get(bas + Jx2Books.JUE_TSV + v)) { yield return req.SendWebRequest(); if (req.result == UnityWebRequest.Result.Success) jues = req.downloadHandler.text; }
            if (books != null && jues != null) Jx2Books.Load(books, jues); else Debug.LogWarning("[LacKiem] Không tải được bảng Mật Tịch JX2.");
            using (var req = UnityWebRequest.Get(bas + Jx2Books.ICONS + v))
            {
                yield return req.SendWebRequest();
                if (req.result == UnityWebRequest.Result.Success) mtIcons.Set(req.downloadHandler.data);
            }
            using (var req = UnityWebRequest.Get(bas + Jx2Goods.ICONS + v))
            {
                yield return req.SendWebRequest();
                if (req.result == UnityWebRequest.Result.Success) goodsIcons.Set(req.downloadHandler.data);
            }
        }

        /// <summary>Editor, bản máy tính: đọc bảng mẫu và atlas trong &lt;dự án&gt;/Jx2Data ngay (không chờ)</summary>
        public static void LoadJx2Local()
        {
            string dir = System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath, "..", "Jx2Data"));
            if (!Jx2Items.Loaded) Jx2Items.LoadFile(System.IO.Path.Combine(dir, Jx2Items.SRC_TSV));
            string ico = System.IO.Path.Combine(dir, Jx2Items.SRC_ATLAS);
            if (atlas == null && System.IO.File.Exists(ico)) SetAtlas(System.IO.File.ReadAllBytes(ico));
            if (!Jx2Books.Loaded) Jx2Books.LoadDir(dir);
            string mi = System.IO.Path.Combine(dir, Jx2Books.SRC_ICONS), mb = System.IO.Path.Combine(dir, Jx2Books.SRC_BIG);
            if (!mtIcons.Ready && System.IO.File.Exists(mi)) mtIcons.Set(System.IO.File.ReadAllBytes(mi));
            if (!mtBig.Ready && System.IO.File.Exists(mb)) mtBig.Set(System.IO.File.ReadAllBytes(mb));
            string gi = System.IO.Path.Combine(dir, Jx2Goods.SRC_ICONS);
            if (!goodsIcons.Ready && System.IO.File.Exists(gi)) goodsIcons.Set(System.IO.File.ReadAllBytes(gi));
            Debug.Log($"[LacKiem] Đồ JX2: {Jx2Items.ALL.Count} mẫu, atlas icon {(atlas != null ? atlas.width + "x" + atlas.height : "thiếu")}");
        }

        static void SetAtlas(byte[] png)
        {
            var t = new Texture2D(2, 2, TextureFormat.RGBA32, false) { name = "jx2-item-icons" };
            if (!t.LoadImage(png)) { Object.Destroy(t); return; }
            atlas = t; jxIcons.Clear();
        }

        /// <summary>Icon ô số i của atlas (ICON_COLS ô mỗi hàng, hàng 0 ở trên cùng ảnh), cắt một lần rồi giữ</summary>
        static Texture2D Jx2Icon(int i)
        {
            if (i < 0 || atlas == null) return null;
            if (jxIcons.TryGetValue(i, out var t)) return t;
            int n = Jx2Items.ICON, x = i % Jx2Items.ICON_COLS * n, y = atlas.height - (i / Jx2Items.ICON_COLS + 1) * n;
            if (y < 0) { jxIcons[i] = null; return null; }
            t = new Texture2D(n, n, TextureFormat.RGBA32, false) { name = "jx2-icon-" + i, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            t.SetPixels(atlas.GetPixels(x, y, n, n)); t.Apply(false, true);
            jxIcons[i] = t; return t;
        }

        /* ---------- Mật Tịch JX2: icon nhỏ (bìa sách, cuộn yếu quyết) và bìa lớn (Tools/Jx2Gen/gen_books.py) ---------- */

        /// <summary>Một atlas ô vuông n×n, cols ô mỗi hàng (hàng 0 ở trên cùng ảnh); cắt từng ô một lần rồi giữ</summary>
        sealed class Sheet
        {
            readonly int n, cols; readonly string name; Texture2D tex; readonly Dictionary<int, Texture2D> cut = new Dictionary<int, Texture2D>();
            public Sheet(int n, int cols, string name) { this.n = n; this.cols = cols; this.name = name; }
            public bool Ready => tex != null;
            public void Set(byte[] png)
            {
                var t = new Texture2D(2, 2, TextureFormat.RGBA32, false) { name = name };
                if (!t.LoadImage(png)) { Object.Destroy(t); return; }
                tex = t; cut.Clear();
            }
            public Texture2D Get(int i)
            {
                if (i < 0 || tex == null) return null;
                if (cut.TryGetValue(i, out var t)) return t;
                int x = i % cols * n, y = tex.height - (i / cols + 1) * n;
                if (y < 0) { cut[i] = null; return null; }
                t = new Texture2D(n, n, TextureFormat.RGBA32, false) { name = name + "-" + i, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
                t.SetPixels(tex.GetPixels(x, y, n, n)); t.Apply(false, true);
                cut[i] = t; return t;
            }
        }
        static readonly Sheet mtIcons = new Sheet(Jx2Books.ICON, Jx2Books.ICON_COLS, "jx2-mt-icons"), mtBig = new Sheet(Jx2Books.BIG_PX, Jx2Books.BIG_COLS, "jx2-mt-big");
        static readonly Sheet goodsIcons = new Sheet(Jx2Goods.ICON, Jx2Goods.COLS, "jx2-goods-icons");

        /* ---------- Thương Hải Châu: atlas icon (Tools/Jx2Gen/gen_left_pearl.py, khoảng 0,8 MB), nạp lần đầu cần ---------- */
        static readonly Sheet pearlIcons = new Sheet(ThuongHai.ICON, ThuongHai.ICON_COLS, "jx2-pearl-icons");
        static bool pearlAsked;
        /// <summary>Atlas châu đã nạp xong; bản web tải xong thì gọi PearlLoaded (bảng đang mở vẽ lại)</summary>
        public static bool PearlReady => pearlIcons.Ready;
        public static event System.Action PearlLoaded;
        /// <summary>Icon ô i của atlas châu (ThuongHai.Cell, CellUnid, CELL_DUST, CELL_BOX); atlas chưa có thì bắt đầu nạp và trả null</summary>
        public static Texture2D PearlCell(int i) { WantPearls(); return pearlIcons.Get(i); }
        /// <summary>Icon của món châu</summary>
        public static Texture2D Pearl(Item it) => PearlCell(ThuongHai.CellOf(it));
        /// <summary>Editor, bản máy tính đọc thẳng Jx2Data; bản web tải từ StreamingAssets (Editor/BuildWeb chép sang) một lần, lỗi thì thôi</summary>
        static void WantPearls()
        {
            if (pearlIcons.Ready || pearlAsked) return;
            pearlAsked = true;
            if (Application.platform != RuntimePlatform.WebGLPlayer)
            {
                string f = System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath, "..", "Jx2Data", ThuongHai.SRC_ICONS));
                if (System.IO.File.Exists(f)) pearlIcons.Set(System.IO.File.ReadAllBytes(f));
                return;
            }
            var req = UnityWebRequest.Get(Application.streamingAssetsPath + "/" + ThuongHai.ICONS + "?v=" + Application.buildGUID);
            req.SendWebRequest().completed += _ =>
            {
                if (req.result == UnityWebRequest.Result.Success) { pearlIcons.Set(req.downloadHandler.data); PearlLoaded?.Invoke(); }
                else Debug.LogWarning("[LacKiem] Không tải được icon Thương Hải Châu: " + req.error);
                req.Dispose();
            };
        }
        static bool bigAsked;

        /// <summary>Icon nhỏ 36×36 của một cuốn mật tịch</summary>
        public static Texture2D BookIcon(BookDef d) => d == null ? null : mtIcons.Get(d.Icon);
        /// <summary>Icon nhỏ của một yếu quyết</summary>
        public static Texture2D JueIcon(JueDef d) => d == null ? null : mtIcons.Get(d.Icon);
        /// <summary>Bìa lớn 120×120 của cuốn (tab Mật tịch); atlas bìa lớn chưa tải xong thì trả icon nhỏ</summary>
        public static Texture2D BookBig(BookDef d) => d == null ? null : mtBig.Get(d.Big) ?? mtIcons.Get(d.Icon);
        public static bool BigReady => mtBig.Ready;
        /// <summary>
        /// Bản web tải atlas bìa lớn (khoảng 3 MB) ở lần mở tab Mật tịch đầu tiên chứ không lúc khởi động; tải xong gọi done để vẽ lại
        /// </summary>
        public static void WantBig(MonoBehaviour host, System.Action done)
        {
            if (mtBig.Ready || bigAsked || host == null || Application.platform != RuntimePlatform.WebGLPlayer) return;
            bigAsked = true; host.StartCoroutine(LoadBig(done));
        }
        static IEnumerator LoadBig(System.Action done)
        {
            using (var req = UnityWebRequest.Get(Application.streamingAssetsPath + "/" + Jx2Books.BIG + "?v=" + Application.buildGUID))
            {
                yield return req.SendWebRequest();
                if (req.result == UnityWebRequest.Result.Success) { mtBig.Set(req.downloadHandler.data); done?.Invoke(); }
            }
        }

        /// <summary>Tranh dược phẩm (thuốc JX2, Economy.POTS): k là dòng "hp", "mp", "hm", "cc", t là cấp − 1; icon gốc client trong atlas jx2goods</summary>
        public static Texture2D Pot(string k, int t, bool small)
        {
            var d = Economy.Pot(k, t); if (d == null) return null;
            return Jx2Goods.Is(d.Art) ? goodsIcons.Get(Jx2Goods.Cell(d.Art)) : Get(d.Art, small);
        }

        /// <summary>Tranh món hàng cửa hàng linh thạch theo id tranh (ItemLooks.GOODS_LOOKS, bìa mật tịch); id lạ trả null</summary>
        public static Texture2D Goods(string id, bool small)
        {
            var d = ItemLooks.Goods(id);
            if (d != null && d.Art != null && d.Art.StartsWith("ngua:")) return MountUi.Icon(Mounts.Get(d.Art.Substring(5)));
            // Yếu quyết, mật tịch JX2: icon trong atlas Mật Tịch
            if (d != null && d.Art != null && d.Art.StartsWith("jx2jue:")) return JueIcon(Jx2Books.Jue(int.Parse(d.Art.Substring(7))));
            if (d != null && d.Art != null && d.Art.StartsWith("jx2book:")) return small ? BookIcon(Jx2Books.Book(int.Parse(d.Art.Substring(8)))) : BookBig(Jx2Books.Book(int.Parse(d.Art.Substring(8))));
            // Icon gốc JX2 của món chưa có tranh vẽ riêng (vật phẩm nhiệm vụ, Rương Đưa Thư; Tools/Jx2Gen/gen_goods.py)
            if (d != null && Jx2Goods.Is(d.Art)) return goodsIcons.Get(Jx2Goods.Cell(d.Art));
            // Thương Hải Châu chưa giám định, Bột Trân Châu: icon trong atlas châu
            if (d != null && ThuongHai.ArtCell(d.Art) >= 0) return PearlCell(ThuongHai.ArtCell(d.Art));
            // Đan Tiểu Thế Giới lấy ra túi: icon dan_* trong gói chung tranh-ttg (tải lần đầu khi cần, không kéo gói nền hay tranh bản 1)
            if (d != null && d.Art != null && d.Art.StartsWith("tlart:")) { TtgArt.Fetch(TtgArt.CHUNG); return TtgArt.IsReady(TtgArt.CHUNG) ? TtgArt.Tex("dan_" + d.Art.Substring(6)) : null; }
            return d != null ? Get(d.Art, small) : null;
        }

        /// <summary>
        /// Trần cỡ texture trên bản web của tranh món hàng (Editor/BuildWeb.WebTextures đọc): món đang bày ở cửa hàng 256, tranh chưa
        /// hiện cỡ lớn ở đâu (icon tiền, bìa mật tịch) 128; 0 là id này không phải tranh món hàng. Sau này bảng Mật Tịch hiện bìa cỡ lớn
        /// thì nâng trần của bìa ở đây.
        /// </summary>
        public static int GoodsWebMax(string id)
        {
            if (ItemLooks.Goods(id) == null) return 0;
            foreach (var s in Shops.ALL) if (Shops.Good(s, id) != null) return 256;
            return 128;
        }

        /// <summary>
        /// Trần cỡ texture trên bản web của tranh trang bị lớp nền (Editor/BuildWeb.WebTextures đọc): id dạng t&lt;bậc 1..7&gt;_&lt;món&gt; có
        /// dòng trong BASE_LOOKS thì 256 cho bản thẻ (bản _s do bên gọi đặt 128); 0 là id này không phải tranh trang bị lớp nền.
        /// </summary>
        public static int GearWebMax(string id) => id != null && id.Length > 3 && id[0] == 't' && id[1] >= '1' && id[1] <= '7' && id[2] == '_' && ItemLooks.BASE_LOOKS.Has(id) ? 256 : 0;

        /// <summary>Icon tiền cỡ 128 px cho dòng giá và số dư: linh thạch thường (linh_thach_s) và linh thạch khóa (linh_thach_khoa_s)</summary>
        public static Texture2D LinhThach => Get("linh_thach", true);
        public static Texture2D LinhThachKhoa => Get("linh_thach_khoa", true);
        /// <summary>Icon tiền theo mã tiền của cửa hàng (ShopDef.Cur): "lsK" là linh thạch khóa, còn lại là linh thạch thường</summary>
        /// <summary>Icon tiền của quầy; quầy trả bằng tiền ("money", chiến mã Dương Môn) không có tranh riêng nên null (ShopPanel vẽ chấm màu)</summary>
        public static Texture2D Coin(string cur) => cur == "lsK" ? LinhThachKhoa : cur == "money" ? null : LinhThach;

        /// <summary>Icon kinh nghiệm (bình ngọc lục có khói linh khí) cho ô thưởng: bản 512 px hoặc bản 128 px</summary>
        public static Texture2D KinhNghiem(bool small) => Get("kinh_nghiem", small);
        /// <summary>
        /// Icon bốn loại điểm thưởng của Năng động (giao-dien/phuc-loi.md mục 6b): nguyên khí (ba đồng xanh ngọc, vẽ lại cho gói tranh đồ
        /// vì tien_nguyen_khi nằm trong gói tranh đảo tải riêng), điểm luyện, danh vọng, điểm sư môn
        /// </summary>
        public static Texture2D NguyenKhi(bool small) => Get("nguyen_khi", small);
        public static Texture2D DiemLuyen(bool small) => Get("diem_luyen", small);
        public static Texture2D DanhVong(bool small) => Get("danh_vong", small);
        public static Texture2D SuMon(bool small) => Get("su_mon", small);
        /// <summary>Icon điểm tích lũy chiến trường (chồng quân bài đồng) cho ô quà của bảng Thế Giới (giao-dien/the-gioi.md mục 4)</summary>
        public static Texture2D DiemTichLuy(bool small) => Get("diem_tich_luy", small);

        static readonly Dictionary<string, Texture2D> uiCache = new Dictionary<string, Texture2D>();
        /// <summary>Mảnh giao diện tranh raster trong Resources/Ui/&lt;đường dẫn&gt; (Ui/PhucLoi/dai_lua…); thiếu thì null, bảng tự vẽ hình thay</summary>
        public static Texture2D UiPiece(string path)
        {
            if (!uiCache.TryGetValue(path, out var t)) { t = Resources.Load<Texture2D>("Ui/" + path); uiCache[path] = t; }
            return t;
        }

        static Texture2D glow;

        /// <summary>Quầng tròn mờ màu trắng (tô màu phẩm chất bằng tintColor), đặt sau tranh vì USS không có box-shadow, gradient</summary>
        public static Texture2D Glow
        {
            get
            {
                if (glow != null) return glow;
                const int N = 64;
                glow = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave, name = "quang" };
                var px = new Color32[N * N];
                for (int y = 0; y < N; y++)
                    for (int x = 0; x < N; x++)
                    {
                        float dx = (x + 0.5f) / N * 2 - 1, dy = (y + 0.5f) / N * 2 - 1;
                        float d = Mathf.Clamp01(Mathf.Sqrt(dx * dx + dy * dy));
                        float a = (1 - d) * (1 - d);
                        px[y * N + x] = new Color32(255, 255, 255, (byte)(a * 255));
                    }
                glow.SetPixels32(px); glow.Apply(false, true);
                return glow;
            }
        }
    }
}
