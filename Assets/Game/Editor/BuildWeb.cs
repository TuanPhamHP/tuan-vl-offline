using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;

namespace LacKiem.EditorTools
{
    /// <summary>
    /// Build bản web (WebGL) ra Build/web/ để đẩy lên Cloudflare (docs/deploy-web.md). Menu LacKiem → Build → Web (WebGL);
    /// dòng lệnh (Editor phải đóng):
    /// unity -batchmode -quit -projectPath . -buildTarget WebGL -executeMethod LacKiem.EditorTools.BuildWeb.Build -logFile -
    /// Cài đặt Player của WebGL được ghi vào ProjectSettings mỗi lần build (nguồn duy nhất là hàm Configure).
    /// </summary>
    public static class BuildWeb
    {
        public const string OUT = "Build/web";
        /// <summary>Template tối giản toàn màn hình ở Assets/WebGLTemplates/LacKiem</summary>
        const string TEMPLATE = "PROJECT:LacKiem";
        /// <summary>Giới hạn mỗi tệp của Cloudflare Pages và Workers static assets</summary>
        const long LIMIT = 25L * 1024 * 1024;

        [MenuItem("LacKiem/Build/Web (WebGL)")]
        public static void Menu() => Run();

        /// <summary>Cho -executeMethod; lỗi thì thoát mã 1 khi chạy batchmode</summary>
        public static void Build()
        {
            bool ok = Run();
            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
        }

        [MenuItem("LacKiem/Build/Áp cài đặt texture WebGL")]
        public static void TexturesMenu() => WebTextures.ApplyAll();

        static bool Run()
        {
            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            if (scenes.Length == 0) { Debug.LogError("[LacKiem] Không có scene nào bật trong Build Settings."); return false; }
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL
                && !EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL, BuildTarget.WebGL))
            { Debug.LogError("[LacKiem] Không chuyển được sang WebGL (đã cài module WebGL chưa?)."); return false; }

            Configure();
            WebTextures.ApplyAll();
            if (!PackAll(BuildTarget.WebGL)) return false;

            // Xóa bản cũ: tên tệp là mã băm, không xóa thì tệp cũ bị đẩy lên cùng
            if (Directory.Exists(OUT)) Directory.Delete(OUT, true);
            // Tài nguyên thế giới cũ bản web không dùng: chuyển tạm ra khỏi Resources trong lúc BuildPlayer, trả về dù build lỗi (WebTam)
            if (!WebTam.Move()) return false;
            BuildReport report;
            try
            {
                report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = scenes, locationPathName = OUT, target = BuildTarget.WebGL, targetGroup = BuildTargetGroup.WebGL, options = BuildOptions.None,
                });
            }
            finally { WebTam.Restore("build xong"); }
            var sum = report.summary;
            if (sum.result != BuildResult.Succeeded) { Debug.LogError($"[LacKiem] Build WebGL thất bại: {sum.result}, {sum.totalErrors} lỗi."); return false; }

            string sa = Path.Combine(OUT, "StreamingAssets");
            if (!CopyJxMaps(sa)) return false;
            CopyJx2Items(sa);
            if (!SplitData()) return false;
            WriteHeaders();
            return Report(sum);
        }

        /// <summary>Nền tảng của các gói AssetBundle trong StreamingAssets (gói dựng cho WebGL không nạp được ở bản Android)</summary>
        internal static BuildTarget PackTarget = BuildTarget.WebGL;
        /// <summary>Gói vượt trần tệp của Cloudflare (chỉ xét bản web; gói trong APK không có trần này, texture Android cũng nặng hơn)</summary>
        static bool Over(long n, long limit) => PackTarget == BuildTarget.WebGL && n > limit;

        /// <summary>Dựng kit trong Resources và mọi gói StreamingAssets cho nền tảng target (BuildWeb, BuildAndroid gọi trước BuildPlayer)</summary>
        internal static bool PackAll(BuildTarget target)
        {
            PackTarget = target;
            return Kits() && PackItems() && PackTtg() && PackJx2() && PackCloset() && PackCoat() && PackJx2Fx() && PackJxMaps() && PackJx2Npc()
                && PackJx2Mounts() && PackTrangSuc();
        }

        /// <summary>
        /// Gói tranh vật phẩm (ItemArt.DIR) thành một AssetBundle WebGL trong Assets/StreamingAssets, để tranh nằm ngoài tệp data chính
        /// (tệp đó sát trần 25 MiB). Bản build chép StreamingAssets ra cạnh trang, ItemArt.Load tải lúc khởi động. Nén LZ4 theo khối
        /// (LZMA phải giải nén cả gói trên luồng chính của trình duyệt). Gói sinh lại mỗi lần build, không commit.
        /// </summary>
        static bool PackItems()
        {
            string dir = LacKiem.Runtime.UI.ItemArt.DIR.TrimEnd('/'), name = LacKiem.Runtime.UI.ItemArt.PACK;
            var files = Directory.GetFiles(dir, "*.png").Select(f => f.Replace('\\', '/')).OrderBy(f => f, StringComparer.Ordinal).ToArray();
            if (files.Length == 0) { Debug.LogError("[LacKiem] Không có tranh nào trong " + dir); return false; }
            // Tên thư mục phải khác tên gói: Unity đặt gói manifest theo tên thư mục ra
            const string TMP = "Temp/goi-tranh";
            if (Directory.Exists(TMP)) Directory.Delete(TMP, true);
            Directory.CreateDirectory(TMP);
            var man = BuildPipeline.BuildAssetBundles(TMP, new[] { new AssetBundleBuild { assetBundleName = name, assetNames = files } },
                BuildAssetBundleOptions.ChunkBasedCompression, PackTarget);
            string built = Path.Combine(TMP, name);
            if (man == null || !File.Exists(built)) { Debug.LogError("[LacKiem] Gói tranh vật phẩm thất bại."); return false; }
            const string SA = "Assets/StreamingAssets";
            Directory.CreateDirectory(SA);
            File.Copy(built, Path.Combine(SA, name), true);
            AssetDatabase.Refresh();
            long n = new FileInfo(built).Length;
            Debug.Log($"[LacKiem] Gói tranh vật phẩm: {files.Length} tranh, {n / 1048576.0:0.00} MiB → {SA}/{name}");
            if (Over(n, LIMIT)) { Debug.LogError("[LacKiem] Gói tranh vật phẩm quá 25 MiB."); return false; }
            return true;
        }

        /// <summary>
        /// Gói tranh Tiểu Thế Giới bản 2 (TtgArt.DIR: mọi *.png và *.json) thành nhiều AssetBundle theo nhóm TtgArt.GroupOf, tên tệp
        /// TtgArt.PackOf: gói chung (tranh, bo-tri.json, thoai.json), mỗi cỡ map một gói nền, mỗi khu một gói nền; TtgArt tải nhóm nào
        /// lúc cần và giải phóng khi rời tầng. Còn TtgArt.CO_CU thì gói thêm tranh bản 1 (TtgArt.DIR_CU, bỏ TtgArt.SPARE_CU) cho đảo cũ.
        /// Xóa gói tranh-ttg* cũ trong StreamingAssets trước khi chép. Ghi đè WebGL (trần cỡ, ASTC) đặt sẵn trong .meta của agent thiết kế.
        /// Gói nào quá 25 MiB thì dừng build. Chỉ đóng gói (đo cỡ): -executeMethod LacKiem.EditorTools.BuildWeb.PackTtgOnly
        /// </summary>
        public static void PackTtgOnly() { PackTtg(); }

        static bool PackTtg()
        {
            const string SA = "Assets/StreamingAssets";
            string dir = LacKiem.Runtime.UI.TtgArt.DIR.TrimEnd('/'), pre = LacKiem.Runtime.UI.TtgArt.PACK;
            if (Directory.Exists(SA)) foreach (var f in Directory.GetFiles(SA, pre + "*")) File.Delete(f);
            var groups = new SortedDictionary<string, List<string>>(StringComparer.Ordinal);
            foreach (var f in Directory.GetFiles(dir).Select(f => f.Replace('\\', '/')).Where(f => f.EndsWith(".png", StringComparison.Ordinal) || f.EndsWith(".json", StringComparison.Ordinal))
                .OrderBy(f => f, StringComparer.Ordinal))
            {
                string g = LacKiem.Runtime.UI.TtgArt.GroupOf(Path.GetFileNameWithoutExtension(f));
                if (!groups.TryGetValue(g, out var l)) groups[g] = l = new List<string>();
                l.Add(f);
            }
            if (!groups.ContainsKey(LacKiem.Runtime.UI.TtgArt.CHUNG)) { Debug.LogError("[LacKiem] Không có tranh nào trong " + dir); return false; }
            string cu = LacKiem.Runtime.UI.TtgArt.DIR_CU.TrimEnd('/');
            if (LacKiem.Runtime.UI.TtgArt.CO_CU && Directory.Exists(cu))
            {
                var spare = new HashSet<string>(LacKiem.Runtime.UI.TtgArt.SPARE_CU);
                groups[LacKiem.Runtime.UI.TtgArt.CU] = Directory.GetFiles(cu, "*.png").Select(f => f.Replace('\\', '/'))
                    .Where(f => !spare.Contains(Path.GetFileNameWithoutExtension(f))).OrderBy(f => f, StringComparer.Ordinal).ToList();
            }
            var builds = groups.Select(kv => new AssetBundleBuild { assetBundleName = LacKiem.Runtime.UI.TtgArt.PackOf(kv.Key), assetNames = kv.Value.ToArray() }).ToArray();
            const string TMP = "Temp/goi-ttg";
            if (Directory.Exists(TMP)) Directory.Delete(TMP, true);
            Directory.CreateDirectory(TMP);
            var man = BuildPipeline.BuildAssetBundles(TMP, builds, BuildAssetBundleOptions.ChunkBasedCompression, PackTarget);
            if (man == null) { Debug.LogError("[LacKiem] Gói tranh Tiểu Thế Giới thất bại."); return false; }
            Directory.CreateDirectory(SA);
            long total = 0, max = 0; string big = null; var sizes = new List<(long n, string line)>();
            foreach (var b in builds)
            {
                string built = Path.Combine(TMP, b.assetBundleName);
                if (!File.Exists(built)) { Debug.LogError("[LacKiem] Thiếu gói " + b.assetBundleName); return false; }
                File.Copy(built, Path.Combine(SA, b.assetBundleName), true);
                long n = new FileInfo(built).Length; total += n; if (n > max) { max = n; big = b.assetBundleName; }
                sizes.Add((n, $"\n  {n / 1048576.0,6:0.00} MiB  {b.assetBundleName} ({b.assetNames.Length} tệp)"));
            }
            AssetDatabase.Refresh();
            Debug.Log($"[LacKiem] Gói tranh Tiểu Thế Giới: {builds.Length} gói, tổng {total / 1048576.0:0.00} MiB, gói lớn nhất {max / 1048576.0:0.00} MiB ({big}) → {SA}"
                + string.Concat(sizes.OrderByDescending(x => x.n).Select(x => x.line)));
            if (Over(max, LIMIT)) { Debug.LogError("[LacKiem] Gói tranh Tiểu Thế Giới quá 25 MiB (" + big + ")."); return false; }
            return true;
        }

        /// <summary>
        /// Gói bộ động tác JX2 (Jx2Anims.ASSET cùng các clip nó trỏ tới) thành AssetBundle riêng trong StreamingAssets, cùng lý do và cùng
        /// kiểu nén như gói tranh vật phẩm. Máy không có bộ này (chưa chạy LacKiem/JX2/Nhập nhân vật nam) thì bỏ qua, build vẫn chạy.
        /// </summary>
        static bool PackCloset()
        {
            // Tủ đồ JX2 (Jx2Closet): mão, áo, hạ y của hai dáng và vũ khí cầm tay, gói riêng vì gói động tác đã gần trần 25 MiB
            string name = LacKiem.Runtime.Jx2Closet.PACK;
            var assets = LacKiem.Runtime.Jx2Anims.BODIES.Select(LacKiem.Runtime.Jx2Closet.AssetOf).Where(File.Exists).ToArray();
            const string SA = "Assets/StreamingAssets";
            if (assets.Length == 0) { Debug.Log("[LacKiem] Không có tủ đồ JX2, bỏ qua gói."); if (File.Exists(Path.Combine(SA, name))) File.Delete(Path.Combine(SA, name)); return true; }
            const string TMP = "Temp/goi-tu-do";
            if (Directory.Exists(TMP)) Directory.Delete(TMP, true);
            Directory.CreateDirectory(TMP);
            var man = BuildPipeline.BuildAssetBundles(TMP, new[] { new AssetBundleBuild { assetBundleName = name, assetNames = assets } },
                BuildAssetBundleOptions.ChunkBasedCompression, PackTarget);
            string built = Path.Combine(TMP, name);
            if (man == null || !File.Exists(built)) { Debug.LogError("[LacKiem] Gói tủ đồ JX2 thất bại."); return false; }
            Directory.CreateDirectory(SA);
            File.Copy(built, Path.Combine(SA, name), true);
            AssetDatabase.Refresh();
            long n = new FileInfo(built).Length;
            Debug.Log($"[LacKiem] Gói tủ đồ JX2: {n / 1048576.0:0.00} MiB → {SA}/{name}");
            if (Over(n, LIMIT)) { Debug.LogError("[LacKiem] Gói tủ đồ JX2 quá 25 MiB."); return false; }
            return true;
        }

        /// <summary>
        /// Gói tủ mảnh ngoại trang (Jx2Closet.PackTt, docs/thiet-ke/thoi-trang.md mục 10, 15): mỗi dáng hai gói jx2-tt-&lt;dáng&gt;-dau (nón)
        /// và jx2-tt-&lt;dáng&gt;-than (áo, quần), mỗi gói một tủ Jx2Wardrobe_&lt;dáng&gt;_tt_&lt;phần&gt; kéo theo lưới, texture ở thư mục tt/ của
        /// dáng (đợt 2: khoảng 1.630 món hai dáng, đủ lớp vật liệu; một gói mỗi dáng thì quá trần 25 MiB). Game tải gói của dáng người chơi, phần
        /// đang mặc, lúc lần đầu cần. Gói một tủ mỗi dáng của đợt 1 (jx2-tt-&lt;dáng&gt;) xóa khỏi StreamingAssets
        /// </summary>
        static bool PackCoat()
        {
            const string SA = "Assets/StreamingAssets", TMP = "Temp/goi-thoi-trang";
            var builds = new List<AssetBundleBuild>();
            foreach (var b in LacKiem.Runtime.Jx2Anims.BODIES)
            {
                string old = Path.Combine(SA, LacKiem.Runtime.Jx2Closet.PACK_TT + b);
                if (File.Exists(old)) File.Delete(old);
                foreach (var part in LacKiem.Runtime.Jx2Closet.TT_PARTS)
                {
                    string name = LacKiem.Runtime.Jx2Closet.PackTt(b, part), a = LacKiem.Runtime.Jx2Closet.AssetTtOf(b, part);
                    if (File.Exists(a)) builds.Add(new AssetBundleBuild { assetBundleName = name, assetNames = new[] { a } });
                    else { Debug.Log("[LacKiem] Không có tủ mảnh ngoại trang " + b + " " + part + ", bỏ qua gói."); if (File.Exists(Path.Combine(SA, name))) File.Delete(Path.Combine(SA, name)); }
                }
            }
            if (builds.Count == 0) return true;
            if (Directory.Exists(TMP)) Directory.Delete(TMP, true);
            Directory.CreateDirectory(TMP);
            var man = BuildPipeline.BuildAssetBundles(TMP, builds.ToArray(), BuildAssetBundleOptions.ChunkBasedCompression, PackTarget);
            if (man == null) { Debug.LogError("[LacKiem] Gói tủ mảnh ngoại trang thất bại."); return false; }
            Directory.CreateDirectory(SA);
            bool ok = true;
            foreach (var bb in builds)
            {
                string built = Path.Combine(TMP, bb.assetBundleName);
                if (!File.Exists(built)) { Debug.LogError("[LacKiem] Gói " + bb.assetBundleName + " thất bại."); ok = false; continue; }
                File.Copy(built, Path.Combine(SA, bb.assetBundleName), true);
                long n = new FileInfo(built).Length;
                Debug.Log($"[LacKiem] Gói tủ mảnh ngoại trang: {n / 1048576.0:0.00} MiB → {SA}/{bb.assetBundleName}");
                if (Over(n, LIMIT)) { Debug.LogError("[LacKiem] Gói " + bb.assetBundleName + " quá 25 MiB."); ok = false; }
            }
            AssetDatabase.Refresh();
            return ok;
        }

        static bool PackJx2()
        {
            string name = LacKiem.Runtime.Jx2Anims.PACK;
            // Bộ ngựa của thú cưỡi (Jx2HorseImport) đi chung gói này: model ngựa, texture và clip ngựa
            var assets = LacKiem.Runtime.Jx2Anims.BODIES.Select(LacKiem.Runtime.Jx2Anims.AssetOf).Append(LacKiem.Runtime.Jx2Anims.HORSE_ASSET).Where(File.Exists).ToArray();
            const string SA = "Assets/StreamingAssets";
            if (assets.Length == 0) { Debug.Log("[LacKiem] Không có bộ động tác JX2, bỏ qua gói."); if (File.Exists(Path.Combine(SA, name))) File.Delete(Path.Combine(SA, name)); return true; }
            const string TMP = "Temp/goi-jx2";
            if (Directory.Exists(TMP)) Directory.Delete(TMP, true);
            Directory.CreateDirectory(TMP);
            var man = BuildPipeline.BuildAssetBundles(TMP, new[] { new AssetBundleBuild { assetBundleName = name, assetNames = assets } },
                BuildAssetBundleOptions.ChunkBasedCompression, PackTarget);
            string built = Path.Combine(TMP, name);
            if (man == null || !File.Exists(built)) { Debug.LogError("[LacKiem] Gói động tác JX2 thất bại."); return false; }
            Directory.CreateDirectory(SA);
            File.Copy(built, Path.Combine(SA, name), true);
            AssetDatabase.Refresh();
            long n = new FileInfo(built).Length;
            Debug.Log($"[LacKiem] Gói động tác JX2: {n / 1048576.0:0.00} MiB → {SA}/{name}");
            if (Over(n, LIMIT)) { Debug.LogError("[LacKiem] Gói động tác JX2 quá 25 MiB."); return false; }
            return true;
        }

        /// <summary>
        /// Hình map JX2 (Jx2MapView): gói nhị phân do Tools/Jx2Gen/jx2world.py sinh ở Jx2Data/maps (ngoài Assets, Unity không nhập), chép
        /// sang Build/web/StreamingAssets/jxm sau khi build, chỉ các map có trong Jx2Maps.ALL. Mỗi tệp phải dưới 25 MiB (gói nền 8 × 8 vùng
        /// khoảng 2 MB, gói sprite khoảng 2 MB). Trước khi build xóa gói AssetBundle kiểu cũ (jxmap-*) còn sót trong Assets/StreamingAssets.
        /// </summary>
        static bool PackJxMaps()
        {
            const string SA = "Assets/StreamingAssets";
            bool any = false;
            if (Directory.Exists(SA)) foreach (var old in Directory.GetFiles(SA, "jxmap-*")) { File.Delete(old); any = true; }
            if (any) AssetDatabase.Refresh();
            if (!Directory.Exists(JX_SRC)) Debug.LogWarning("[LacKiem] Không có " + JX_SRC + ": bản web sẽ thiếu hình map JX2 (chạy Tools/Jx2Gen/jx2world.py art).");
            return true;
        }

        const string JX_SRC = "Jx2Data/maps";

        /// <summary>
        /// Chép bảng mẫu đồ JX2 và atlas icon (Tools/Jx2Gen/gen_items.py ra Jx2Data) vào StreamingAssets của bản build dưới tên
        /// Jx2Items.TSV, Jx2Items.ATLAS; ItemArt.LoadJx2 tải lúc khởi động. Máy chưa sinh bảng thì bản web dùng đồ lớp nền cũ
        /// </summary>
        internal static void CopyJx2Items(string dst)
        {
            string src = Path.Combine("Jx2Data", LacKiem.Data.Jx2Items.SRC_TSV), ico = Path.Combine("Jx2Data", LacKiem.Data.Jx2Items.SRC_ATLAS);
            if (!File.Exists(src) || !File.Exists(ico)) { Debug.LogWarning("[LacKiem] Không có Jx2Data/items.tsv hoặc atlas icon: bản web dùng đồ lớp nền cũ (chạy Tools/Jx2Gen/gen_items.py)."); return; }
            Directory.CreateDirectory(dst);
            File.Copy(src, Path.Combine(dst, LacKiem.Data.Jx2Items.TSV), true);
            File.Copy(ico, Path.Combine(dst, LacKiem.Data.Jx2Items.ATLAS), true);
            // Bảng dòng thuộc tính (Data/Jx2Attrs, đợt 7a) đi cùng bảng mẫu
            string attrs = Path.Combine("Jx2Data", LacKiem.Data.Jx2Attrs.SRC_TSV);
            if (File.Exists(attrs)) File.Copy(attrs, Path.Combine(dst, LacKiem.Data.Jx2Attrs.TSV), true);
            // Bảng bộ đồ (đợt 8)
            string suits = Path.Combine("Jx2Data", LacKiem.Data.Jx2Attrs.SRC_SUITS);
            if (File.Exists(suits)) File.Copy(suits, Path.Combine(dst, LacKiem.Data.Jx2Attrs.SUITS_TSV), true);
            else Debug.LogWarning("[LacKiem] Không có Jx2Data/attrs.tsv: đồ JX2 trên bản web không có dòng thuộc tính.");
            Debug.Log($"[LacKiem] Đồ JX2: chép bảng mẫu {new FileInfo(src).Length / 1024} KiB và atlas icon {new FileInfo(ico).Length / 1024} KiB.");
            // Tranh lớn 120 px (gen_items.py, 29/12/2026): mỗi ô atlas một tệp <số ô>.png, ItemArt tải đúng tranh đang hiện. Xóa thư mục
            // cũ trước để bản build không giữ tranh của số ô đã bỏ
            string bigSrc = Path.Combine("Jx2Data", LacKiem.Runtime.UI.ItemArt.SRC_BIG_DIR), bigDst = Path.Combine(dst, LacKiem.Runtime.UI.ItemArt.BIG_DIR);
            if (Directory.Exists(bigDst)) Directory.Delete(bigDst, true);
            if (Directory.Exists(bigSrc))
            {
                Directory.CreateDirectory(bigDst);
                long bigLen = 0; int bigN = 0;
                foreach (var f in Directory.GetFiles(bigSrc, "*.png")) { File.Copy(f, Path.Combine(bigDst, Path.GetFileName(f)), true); bigLen += new FileInfo(f).Length; bigN++; }
                Debug.Log($"[LacKiem] Đồ JX2: chép {bigN} tranh lớn, {bigLen / 1048576.0:0.0} MiB.");
            }
            else Debug.LogWarning("[LacKiem] Không có Jx2Data/" + LacKiem.Runtime.UI.ItemArt.SRC_BIG_DIR + ": bản web chỉ có icon đồ JX2 36 px (chạy Tools/Jx2Gen/gen_items.py).");
            // Mật Tịch JX2 (Tools/Jx2Gen/gen_books.py): hai bảng, atlas icon nhỏ, atlas bìa lớn (tải lúc mở tab Mật tịch)
            var mt = new (string src, string dst)[]
            {
                (LacKiem.Data.Jx2Books.SRC_TSV, LacKiem.Data.Jx2Books.TSV), (LacKiem.Data.Jx2Books.SRC_JUE, LacKiem.Data.Jx2Books.JUE_TSV),
                (LacKiem.Data.Jx2Books.SRC_ICONS, LacKiem.Data.Jx2Books.ICONS), (LacKiem.Data.Jx2Books.SRC_BIG, LacKiem.Data.Jx2Books.BIG),
                // Icon gốc JX2 của vật phẩm nhiệm vụ, Rương Đưa Thư (Tools/Jx2Gen/gen_goods.py)
                (LacKiem.Data.Jx2Goods.SRC_ICONS, LacKiem.Data.Jx2Goods.ICONS),
                // Icon Thương Hải Châu (Tools/Jx2Gen/gen_left_pearl.py), tải lần đầu mở bảng châu hay thấy viên châu
                (LacKiem.Data.ThuongHai.SRC_ICONS, LacKiem.Data.ThuongHai.ICONS),
            };
            foreach (var (a, b) in mt)
            {
                string f = Path.Combine("Jx2Data", a);
                if (File.Exists(f)) File.Copy(f, Path.Combine(dst, b), true); else Debug.LogWarning("[LacKiem] Không có Jx2Data/" + a + ": bản web thiếu Mật Tịch JX2 (chạy Tools/Jx2Gen/gen_books.py).");
            }
        }

        /// <summary>
        /// Chép gói map JX2 vào thư mục StreamingAssets sa (bản web: của bản build, sau BuildPlayer; bản Android: Assets/StreamingAssets, trước
        /// BuildPlayer); báo số tệp, tổng cỡ, tệp quá 25 MiB thì lỗi
        /// </summary>
        internal static bool CopyJxMaps(string sa)
        {
            if (!Directory.Exists(JX_SRC)) return true;
            string dst = Path.Combine(sa, LacKiem.Runtime.Jx2MapView.WEB_DIR);
            Directory.CreateDirectory(dst);
            var want = new HashSet<string>(LacKiem.Runtime.Jx2MapView.PackStems());
            int n = 0, miss = 0; long total = 0; bool ok = true;
            foreach (var f in Directory.GetFiles(JX_SRC, "jxm-*").OrderBy(x => x, StringComparer.Ordinal))
            {
                string name = Path.GetFileName(f), stem = name.Split('.')[0]; int cut = stem.IndexOf('-', 4); if (cut > 0) stem = stem.Substring(0, cut);
                if (!want.Contains(stem)) continue;
                long len = new FileInfo(f).Length; total += len; n++;
                if (len > LIMIT) { Debug.LogError("[LacKiem] Gói map " + name + " quá 25 MiB."); ok = false; }
                File.Copy(f, Path.Combine(dst, name), true);
            }
            foreach (var id in want) if (!File.Exists(Path.Combine(JX_SRC, id + ".json"))) miss++;
            Debug.Log($"[LacKiem] Map JX2: chép {n} tệp, {total / 1048576.0:0.0} MiB vào {dst}; {miss} map thiếu hình.");
            return ok;
        }

        /// <summary>
        /// Gói model NPC, quái gốc JX2 (Jx2NpcImport, Jx2NpcKit.DIR/&lt;khóa&gt;/&lt;khóa&gt;.prefab) thành nhiều AssetBundle nhỏ
        /// Jx2NpcKit.PACK&lt;n&gt; trong StreamingAssets, kèm chỉ mục Jx2NpcKit.INDEX (khóa → gói) để Jx2NpcKit tải gói khi cần. Model xếp theo
        /// map gốc đầu tiên dùng nó (cột "map đầu" của Tools/Jx2Gen/npc_models.tsv) nên vào một map thường chỉ tải một hai gói; mỗi gói
        /// tối đa NPC_PER_PACK model, gói nào quá 25 MiB thì dừng build. Texture dùng chung giữa model của hai gói bị chép vào cả hai.
        /// Máy chưa nhập thì bỏ qua. Chỉ đóng gói (đo cỡ): -executeMethod LacKiem.EditorTools.BuildWeb.PackJx2NpcOnly
        /// </summary>
        public static void PackJx2NpcOnly() { PackJx2Npc(); }
        /// <summary>Chỉ đóng gói bộ động tác JX2 kèm bộ ngựa (đo cỡ): -executeMethod LacKiem.EditorTools.BuildWeb.PackJx2Only</summary>
        public static void PackJx2Only() { PackJx2(); }
        const int NPC_PER_PACK = 24;

        static bool PackJx2Npc()
        {
            string pre = LacKiem.Runtime.Jx2NpcKit.PACK, idx = LacKiem.Runtime.Jx2NpcKit.INDEX;
            const string SA = "Assets/StreamingAssets";
            if (Directory.Exists(SA)) { foreach (var f in Directory.GetFiles(SA, pre + "*")) File.Delete(f); if (File.Exists(Path.Combine(SA, idx))) File.Delete(Path.Combine(SA, idx)); }
            string tsv = "Tools/Jx2Gen/npc_models.tsv";
            if (!Directory.Exists(LacKiem.Runtime.Jx2NpcKit.DIR) || !File.Exists(tsv)) { Debug.Log("[LacKiem] Không có model NPC JX2, bỏ qua gói."); return true; }
            // Thứ tự trong tsv đã xếp theo map gốc đầu tiên dùng model
            var keys = new List<string>();
            foreach (var line in File.ReadAllLines(tsv))
            {
                if (line.StartsWith("#", StringComparison.Ordinal)) continue;
                var c = line.Split('\t');
                if (c.Length > 0 && File.Exists(LacKiem.Runtime.Jx2NpcKit.PrefabPath(c[0]))) keys.Add(c[0]);
            }
            if (keys.Count == 0) return true;
            var builds = new List<AssetBundleBuild>(); var index = new StringBuilder();
            for (int k = 0; k * NPC_PER_PACK < keys.Count; k++)
            {
                string name = pre + k.ToString("00");
                var part = keys.Skip(k * NPC_PER_PACK).Take(NPC_PER_PACK).ToList();
                builds.Add(new AssetBundleBuild
                {
                    assetBundleName = name, assetNames = part.Select(LacKiem.Runtime.Jx2NpcKit.PrefabPath).ToArray(), addressableNames = part.ToArray(),
                });
                foreach (var key in part) index.Append(key).Append('\t').Append(name).Append('\n');
            }
            const string TMP = "Temp/goi-jx2npc";
            if (Directory.Exists(TMP)) Directory.Delete(TMP, true);
            Directory.CreateDirectory(TMP);
            var man = BuildPipeline.BuildAssetBundles(TMP, builds.ToArray(), BuildAssetBundleOptions.ChunkBasedCompression, PackTarget);
            if (man == null) { Debug.LogError("[LacKiem] Gói model NPC JX2 thất bại."); return false; }
            Directory.CreateDirectory(SA);
            long total = 0, max = 0;
            foreach (var b in builds)
            {
                string built = Path.Combine(TMP, b.assetBundleName);
                if (!File.Exists(built)) { Debug.LogError("[LacKiem] Thiếu gói " + b.assetBundleName); return false; }
                File.Copy(built, Path.Combine(SA, b.assetBundleName), true);
                long n = new FileInfo(built).Length; total += n; max = Math.Max(max, n);
            }
            File.WriteAllText(Path.Combine(SA, idx), index.ToString());
            AssetDatabase.Refresh();
            Debug.Log($"[LacKiem] Gói model NPC JX2: {keys.Count} model, {builds.Count} gói, tổng {total / 1048576.0:0.00} MiB, gói lớn nhất {max / 1048576.0:0.00} MiB");
            if (Over(max, LIMIT)) { Debug.LogError("[LacKiem] Có gói model NPC JX2 quá 25 MiB (giảm NPC_PER_PACK)."); return false; }
            return true;
        }

        /// <summary>
        /// Gói hiệu ứng chiêu gốc JX2 (Jx2FxImport): mỗi thư mục Assets/Game/Art/Jx2/fx/b&lt;n&gt; một AssetBundle jx2-fx-&lt;n&gt; trong
        /// StreamingAssets, Jx2FxView tải gói nào chiêu cần. Atlas, lưới dùng chung bị chép vào từng gói dùng nó. Máy chưa nhập thì bỏ qua.
        /// </summary>
        /// <summary>
        /// Gói thú cưỡi đặc biệt (Jx2MountImport, docs/thiet-ke/thu-cuoi.md mục 12): mỗi kiểu thú một AssetBundle Jx2Mounts.PackOf(kiểu)
        /// trong StreamingAssets chứa Jx2MountSet của kiểu đó (kéo theo prefab, lưới, texture, clip con thú và clip người cưỡi hai dáng),
        /// Hero3D tải gói của con đang cưỡi lúc cần. Mỗi gói phải ≤ MOUNT_LIMIT (20 MiB, chừa xa trần 25 MiB của Cloudflare). Máy chưa nhập
        /// thì bỏ qua. Chỉ đóng gói (đo cỡ): -executeMethod LacKiem.EditorTools.BuildWeb.PackJx2MountsOnly
        /// </summary>
        public static void PackJx2MountsOnly() { PackJx2Mounts(); }
        const long MOUNT_LIMIT = 20L << 20;

        static bool PackJx2Mounts()
        {
            string pre = LacKiem.Runtime.Jx2Mounts.PACK, dir = LacKiem.Runtime.Jx2Mounts.DIR;
            const string SA = "Assets/StreamingAssets";
            if (Directory.Exists(SA)) foreach (var f in Directory.GetFiles(SA, pre + "*")) File.Delete(f);
            if (!Directory.Exists(dir)) { Debug.Log("[LacKiem] Không có thú cưỡi đặc biệt JX2, bỏ qua gói."); return true; }
            var builds = new List<AssetBundleBuild>();
            foreach (var kind in LacKiem.Data.Mounts.ALL.Select(m => m.Kind).Where(k => !string.IsNullOrEmpty(k)).Distinct())
            {
                string a = LacKiem.Runtime.Jx2Mounts.AssetOf(kind);
                if (File.Exists(a)) builds.Add(new AssetBundleBuild { assetBundleName = LacKiem.Runtime.Jx2Mounts.PackOf(kind), assetNames = new[] { a } });
            }
            if (builds.Count == 0) return true;
            const string TMP = "Temp/goi-thu-cuoi";
            if (Directory.Exists(TMP)) Directory.Delete(TMP, true);
            Directory.CreateDirectory(TMP);
            var man = BuildPipeline.BuildAssetBundles(TMP, builds.ToArray(), BuildAssetBundleOptions.ChunkBasedCompression, PackTarget);
            if (man == null) { Debug.LogError("[LacKiem] Gói thú cưỡi đặc biệt thất bại."); return false; }
            Directory.CreateDirectory(SA);
            long total = 0, max = 0; string big = null; var sizes = new StringBuilder();
            foreach (var b in builds)
            {
                string built = Path.Combine(TMP, b.assetBundleName);
                if (!File.Exists(built)) { Debug.LogError("[LacKiem] Thiếu gói " + b.assetBundleName); return false; }
                File.Copy(built, Path.Combine(SA, b.assetBundleName), true);
                long n = new FileInfo(built).Length; total += n; if (n > max) { max = n; big = b.assetBundleName; }
                sizes.Append($"\n  {n / 1048576.0,6:0.00} MiB  {b.assetBundleName}");
            }
            AssetDatabase.Refresh();
            Debug.Log($"[LacKiem] Gói thú cưỡi đặc biệt: {builds.Count} gói, tổng {total / 1048576.0:0.00} MiB, gói lớn nhất {max / 1048576.0:0.00} MiB ({big})" + sizes);
            if (Over(max, MOUNT_LIMIT)) { Debug.LogError("[LacKiem] Có gói thú cưỡi đặc biệt quá 20 MiB (" + big + ")."); return false; }
            return true;
        }

        /// <summary>
        /// Gói hình trang sức đeo hông (Jx2TrangSucImport, docs/thiet-ke/thoi-trang.md mục 15 vòng T10): mỗi hiệu ứng ở TrangSucView.DIR một
        /// AssetBundle TrangSucView.PackOf(tên) trong StreamingAssets (kéo theo atlas, lưới của nó), TrangSucView tải gói của món đang đeo lúc
        /// cần, nên đeo một món chỉ tải vài trăm KiB. Gói nào quá 25 MiB thì dừng build; in tổng cỡ, gói lớn nhất. Máy chưa nhập thì bỏ qua.
        /// Chỉ đóng gói (đo cỡ): -executeMethod LacKiem.EditorTools.BuildWeb.PackTrangSucOnly
        /// </summary>
        public static void PackTrangSucOnly() { PackTrangSuc(); }

        static bool PackTrangSuc()
        {
            string dir = LacKiem.Runtime.TrangSucView.DIR, pre = LacKiem.Runtime.TrangSucView.PACK;
            const string SA = "Assets/StreamingAssets";
            if (Directory.Exists(SA)) foreach (var f in Directory.GetFiles(SA, pre + "*")) File.Delete(f);
            if (!Directory.Exists(dir)) { Debug.Log("[LacKiem] Không có hình trang sức JX2, bỏ qua gói."); return true; }
            var builds = new List<AssetBundleBuild>();
            foreach (var a in Directory.GetFiles(dir, "*.asset").Select(f => f.Replace('\\', '/')).OrderBy(f => f, StringComparer.Ordinal))
                builds.Add(new AssetBundleBuild { assetBundleName = LacKiem.Runtime.TrangSucView.PackOf(Path.GetFileNameWithoutExtension(a)), assetNames = new[] { a } });
            if (builds.Count == 0) return true;
            const string TMP = "Temp/goi-trang-suc";
            if (Directory.Exists(TMP)) Directory.Delete(TMP, true);
            Directory.CreateDirectory(TMP);
            var man = BuildPipeline.BuildAssetBundles(TMP, builds.ToArray(), BuildAssetBundleOptions.ChunkBasedCompression, PackTarget);
            if (man == null) { Debug.LogError("[LacKiem] Gói hình trang sức thất bại."); return false; }
            Directory.CreateDirectory(SA);
            long total = 0, max = 0; string big = null;
            foreach (var b in builds)
            {
                string built = Path.Combine(TMP, b.assetBundleName);
                if (!File.Exists(built)) { Debug.LogError("[LacKiem] Thiếu gói " + b.assetBundleName); return false; }
                File.Copy(built, Path.Combine(SA, b.assetBundleName), true);
                long n = new FileInfo(built).Length; total += n; if (n > max) { max = n; big = b.assetBundleName; }
            }
            AssetDatabase.Refresh();
            Debug.Log($"[LacKiem] Gói hình trang sức: {builds.Count} gói, tổng {total / 1048576.0:0.00} MiB, gói lớn nhất {max / 1048576.0:0.00} MiB ({big})");
            if (Over(max, LIMIT)) { Debug.LogError("[LacKiem] Có gói hình trang sức quá 25 MiB (" + big + ")."); return false; }
            return true;
        }

        /// <summary>Chỉ đóng gói hiệu ứng (đo cỡ, không build web): -executeMethod LacKiem.EditorTools.BuildWeb.PackJx2FxOnly</summary>
        public static void PackJx2FxOnly() { PackJx2Fx(); }

        static bool PackJx2Fx()
        {
            string dir = LacKiem.Runtime.Jx2FxView.DIR, pre = LacKiem.Runtime.Jx2FxView.PACK;
            const string SA = "Assets/StreamingAssets";
            if (Directory.Exists(SA)) foreach (var f in Directory.GetFiles(SA, pre + "*")) File.Delete(f);
            if (!Directory.Exists(dir)) { Debug.Log("[LacKiem] Không có hiệu ứng chiêu JX2, bỏ qua gói."); return true; }
            var builds = new System.Collections.Generic.List<AssetBundleBuild>();
            foreach (var d in Directory.GetDirectories(dir, "b*"))
            {
                string n = Path.GetFileName(d).Substring(1);
                var files = Directory.GetFiles(d, "*.asset").Select(f => f.Replace('\\', '/')).OrderBy(f => f, StringComparer.Ordinal).ToArray();
                if (files.Length > 0 && int.TryParse(n, out _)) builds.Add(new AssetBundleBuild { assetBundleName = pre + n, assetNames = files });
            }
            if (builds.Count == 0) return true;
            const string TMP = "Temp/goi-jx2fx";
            if (Directory.Exists(TMP)) Directory.Delete(TMP, true);
            Directory.CreateDirectory(TMP);
            var man = BuildPipeline.BuildAssetBundles(TMP, builds.ToArray(), BuildAssetBundleOptions.ChunkBasedCompression, PackTarget);
            if (man == null) { Debug.LogError("[LacKiem] Gói hiệu ứng chiêu JX2 thất bại."); return false; }
            Directory.CreateDirectory(SA);
            long total = 0, max = 0;
            foreach (var b in builds)
            {
                string built = Path.Combine(TMP, b.assetBundleName);
                if (!File.Exists(built)) { Debug.LogError("[LacKiem] Thiếu gói " + b.assetBundleName); return false; }
                File.Copy(built, Path.Combine(SA, b.assetBundleName), true);
                long n = new FileInfo(built).Length; total += n; max = Math.Max(max, n);
            }
            AssetDatabase.Refresh();
            Debug.Log($"[LacKiem] Gói hiệu ứng chiêu JX2: {builds.Count} gói, tổng {total / 1048576.0:0.00} MiB, gói lớn nhất {max / 1048576.0:0.00} MiB");
            if (Over(max, LIMIT)) { Debug.LogError("[LacKiem] Có gói hiệu ứng chiêu JX2 quá 25 MiB."); return false; }
            return true;
        }

        /// <summary>
        /// Dựng các kit trong Resources mà bản web dùng (thú, nhân vật, NPC) đồng bộ trước khi build. Các importer tự dựng kit qua
        /// EditorApplication.delayCall; Unity chạy nền với -quit chạy -executeMethod trước khi delayCall kịp chạy, nên bản build
        /// có thể thiếu kit hoặc mang kit cũ. In số mục trong mỗi kit; thiếu HeroKit hay ActorKit thì dừng build. NatureKit và bộ thử
        /// Elf (HeroKit_Thu_*) không dựng ở đây: bản web không mang chúng (WebTam), dựng lại bằng menu LacKiem/Cây cỏ 3D và TrialKitImport.
        /// </summary>
        public static bool Kits()
        {
            int beasts = AnimalImport.BuildNow();
            int hero = CharacterImport.BuildNow();
            var actors = ActorKitImport.BuildNow();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            // Kiểm qua đúng đường Resources mà runtime nạp
            var bk = Resources.Load<LacKiem.Runtime.BeastKit>(LacKiem.Runtime.BeastKit.PATH);
            var hk = Resources.Load<LacKiem.Runtime.HeroKit>(LacKiem.Runtime.HeroKit.PATH);
            Debug.Log($"[LacKiem] Kit trong Resources: BeastKit {beasts} thú (Resources.Load {(bk != null ? bk.Animals.Length + " thú" : "THIẾU")}), "
                + $"HeroKit {(hero < 0 ? "THIẾU thân" : hero + " clip")} (Resources.Load {(hk != null && hk.Body != null ? "có" : "THIẾU")}), "
                + string.Join(", ", actors.Select(a => $"{a.Name} {(a.Clips < 0 ? "THIẾU thân" : a.Clips + " clip")}")));
            // ActorKit dựng NPC không có model JX2, hình nhân gỗ của Thử võ công, đấu thủ Lôi đài, kẻ hôi trái (Crowd3D)
            bool ok = hero >= 0 && hk != null && hk.Body != null && actors.All(a => a.Clips >= 0);
            if (!ok) Debug.LogError("[LacKiem] Thiếu HeroKit hoặc ActorKit trong Resources, dừng build (nhân vật, NPC sẽ không có trong bản web).");
            if (beasts == 0) Debug.LogWarning("[LacKiem] BeastKit trống, quái thú sẽ là chấm tròn.");
            return ok;
        }

        /// <summary>Cài đặt Player cho WebGL</summary>
        public static void Configure()
        {
            var nt = NamedBuildTarget.WebGL;
            // Unity 6 cho tắt màn splash ở mọi giấy phép; logo splash nặng 2,7 MB trong tệp .data
            PlayerSettings.SplashScreen.show = false;
            PlayerSettings.SplashScreen.showUnityLogo = false;
            // Nén Brotli, có Decompression Fallback: máy chủ không gửi Content-Encoding thì loader tự giải nén bằng JS.
            // Đánh đổi: tệp đuôi .unityweb, loader nặng thêm bộ giải nén, không dùng WebAssembly streaming, mở game chậm hơn chút.
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Brotli;
            PlayerSettings.WebGL.decompressionFallback = true;
            // Tên tệp là mã băm: Cloudflare, trình duyệt lưu đệm lâu được, bản mới tự có tên mới
            PlayerSettings.WebGL.nameFilesAsHashes = true;
            // Trình duyệt lưu đệm tệp .data (IndexedDB) để mở lại nhanh, mất mạng vẫn mở được
            PlayerSettings.WebGL.dataCaching = true;
            PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;
            PlayerSettings.WebGL.template = TEMPLATE;
            PlayerSettings.WebGL.showDiagnostics = false;
            // Chỉ WebGL2 (OpenGLES3); không WebGPU
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.WebGL, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.WebGL, new[] { GraphicsDeviceType.OpenGLES3 });
            // Kích thước: bỏ phần engine không dùng, stripping Medium (link.xml giữ LacKiem.Core, Newtonsoft.Json), IL2CPP tối ưu cỡ
            PlayerSettings.stripEngineCode = true;
            PlayerSettings.SetManagedStrippingLevel(nt, ManagedStrippingLevel.Medium);
            PlayerSettings.SetIl2CppCodeGeneration(nt, Il2CppCodeGeneration.OptimizeSize);
            // Texture mặc định cho WebGL: ASTC (điện thoại); máy tính không có ASTC thì trình duyệt giải nén lúc nạp
            EditorUserBuildSettings.webGLBuildSubtarget = WebGLTextureSubtarget.ASTC;
            SetCodeOptimization("DiskSizeLTO", "DiskSize");
            // Bộ nhớ WebAssembly cho Safari iOS: bắt đầu đủ cho game (đo trên Chrome khoảng 200 MB sau khi vào map) để ít lần nới,
            // mỗi lần nới trên iPhone phải chép cả vùng nhớ và dễ hết RAM; trần 1 GB (2 GB mặc định quá tay với tab Safari).
            PlayerSettings.WebGL.initialMemorySize = 256;
            PlayerSettings.WebGL.maximumMemorySize = 1024;
            PlayerSettings.WebGL.memoryGrowthMode = WebGLMemoryGrowthMode.Geometric;
            PlayerSettings.WebGL.geometricMemoryGrowthStep = 0.2f;
            PlayerSettings.WebGL.memoryGeometricGrowthCap = 96;
            KeepInstancing();
        }

        /// <summary>Giữ mọi biến thể instancing của shader (Graphics Settings → Instancing Variants = Keep All). Mặc định Strip Unused
        /// bỏ biến thể INSTANCING_ON của shader không có vật liệu nào trong build bật instancing; NatureView tạo vật liệu
        /// LacKiemNature lúc chạy rồi vẽ Graphics.RenderMeshInstanced, nên bản build mất cây cỏ dù Editor vẫn thấy.</summary>
        static void KeepInstancing()
        {
            var gs = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/GraphicsSettings.asset").FirstOrDefault();
            if (gs == null) { Debug.LogWarning("[LacKiem] Không mở được GraphicsSettings để giữ biến thể instancing."); return; }
            var so = new SerializedObject(gs);
            var p = so.FindProperty("m_InstancingStripping");
            if (p == null) { Debug.LogWarning("[LacKiem] GraphicsSettings không có m_InstancingStripping."); return; }
            if (p.intValue != 2) { p.intValue = 2; so.ApplyModifiedPropertiesWithoutUndo(); AssetDatabase.SaveAssets(); }
            Debug.Log("[LacKiem] Instancing Variants: Keep All");
        }

        /// <summary>Code Optimization của WebGL (UnityEditor.WebGL.UserBuildSettings nằm trong module WebGL, gọi qua reflection để
        /// Editor vẫn biên dịch khi chưa cài module)</summary>
        static void SetCodeOptimization(params string[] names)
        {
            var t = AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("UnityEditor.WebGL.UserBuildSettings", false)).FirstOrDefault(x => x != null);
            var p = t?.GetProperty("codeOptimization", BindingFlags.Public | BindingFlags.Static);
            if (p == null || !p.PropertyType.IsEnum) { Debug.LogWarning("[LacKiem] Không thấy WebGL Code Optimization; đặt tay ở Build Profiles → Web."); return; }
            foreach (var n in names)
                if (Enum.IsDefined(p.PropertyType, n)) { p.SetValue(null, Enum.Parse(p.PropertyType, n)); Debug.Log($"[LacKiem] WebGL Code Optimization: {n}"); return; }
            Debug.LogWarning("[LacKiem] WebGL Code Optimization không có " + string.Join(", ", names));
        }

        /// <summary>Header cho Cloudflare (Pages và Workers static assets đều đọc _headers): Content-Encoding br và Content-Type đúng
        /// cho từng tệp nén, lưu đệm lâu cho Build/ (tên là mã băm), index.html, sw.js và manifest.webmanifest luôn hỏi lại</summary>
        public static void WriteHeaders()
        {
            var sb = new StringBuilder();
            sb.Append("# Sinh bởi Assets/Game/Editor/BuildWeb.cs, đừng sửa tay\n");
            sb.Append("/\n  Cache-Control: no-cache\n/index.html\n  Cache-Control: no-cache\n/sw.js\n  Cache-Control: no-cache\n");
            // PWA (docs/deploy-web.md mục 6): manifest luôn hỏi lại để đổi tên, icon có hiệu lực ngay; icon tên cố định nên lưu đệm một ngày
            sb.Append("/manifest.webmanifest\n  Content-Type: application/manifest+json\n  Cache-Control: no-cache\n");
            foreach (var icon in new[] { "icon-192.png", "icon-512.png", "icon-maskable-192.png", "icon-maskable-512.png", "apple-touch-icon.png" })
                sb.Append('/').Append(icon).Append("\n  Cache-Control: public, max-age=86400\n");
            sb.Append("/Build/*\n  Cache-Control: public, max-age=31536000, immutable\n");
            // gói map JX2: tên cố định qua các bản build (nội dung chỉ đổi khi sinh lại dữ liệu map), lưu đệm một ngày
            sb.Append("/StreamingAssets/jxm/*\n  Cache-Control: public, max-age=86400\n");
            // gói tranh Tiểu Thế Giới: URL có ?v=buildGUID nên bản mới không lấy nhầm đệm; vào lại khu lấy nền từ đệm trình duyệt
            sb.Append("/StreamingAssets/tranh-ttg*\n  Cache-Control: public, max-age=86400\n");
            // tranh đồ lớn 120 px (ItemArt): URL có ?v=buildGUID như tranh Tiểu Thế Giới, mở lại túi lấy tranh từ đệm trình duyệt
            sb.Append("/StreamingAssets/jx2-item-big/*\n  Cache-Control: public, max-age=86400\n");
            var dir = Path.Combine(OUT, "Build");
            if (Directory.Exists(dir))
                foreach (var f in Directory.GetFiles(dir).OrderBy(x => x, StringComparer.Ordinal))
                {
                    string name = Path.GetFileName(f), inner = name; bool br = false;
                    if (name.EndsWith(".br", StringComparison.Ordinal)) { br = true; inner = name.Substring(0, name.Length - 3); }
                    else if (name.EndsWith(".unityweb", StringComparison.Ordinal)) { br = PlayerSettings.WebGL.compressionFormat == WebGLCompressionFormat.Brotli; inner = name.Substring(0, name.Length - 9); }
                    else if (name.EndsWith(".gz", StringComparison.Ordinal)) continue;
                    sb.Append("/Build/").Append(name).Append('\n');
                    if (br) sb.Append("  Content-Encoding: br\n");
                    sb.Append("  Content-Type: ").Append(TypeOf(inner)).Append('\n');
                }
            File.WriteAllText(Path.Combine(OUT, "_headers"), sb.ToString(), new UTF8Encoding(false));
        }

        static string TypeOf(string name)
        {
            if (name.EndsWith(".wasm", StringComparison.Ordinal)) return "application/wasm";
            if (name.EndsWith(".js", StringComparison.Ordinal)) return "application/javascript";
            if (name.EndsWith(".json", StringComparison.Ordinal)) return "application/json";
            return "application/octet-stream";
        }

        /// <summary>Cỡ tối đa mỗi phần của tệp data trước khi nén lại (SplitData). Brotli không làm phần nén lớn hơn bản gốc quá vài byte,
        /// nên mỗi phần nén luôn dưới LIMIT với lề rộng, dù tranh, model trong Resources còn tăng tới đâu.</summary>
        const long PART = 20L * 1024 * 1024;
        const string DATA_EXT = ".data.unityweb";
        /// <summary>Dòng trong index.html của template mà SplitData thay bằng danh sách phần</summary>
        const string PARTS_MARK = "var lkParts = null;";

        /// <summary>
        /// Tách tệp data cho vừa trần 25 MiB mỗi tệp (docs/deploy-web.md mục 4). Tranh, model trong Resources nằm chung một tệp
        /// resources.assets bên trong tệp data, nên Progressive Asset Loading của Unity không chia nhỏ được. Tệp data nén lớn hơn PART thì
        /// giải nén bằng brotli đi kèm Unity, cắt thành các phần bằng nhau không quá PART, nén Brotli lại từng phần (song song, chất lượng 11)
        /// thành Build/&lt;tên&gt;.data.&lt;n&gt;.unityweb, giải nén thử để so từng byte, xóa tệp gốc, chép Brotli.js của Unity thành
        /// Build/brotli.js (giải nén khi máy chủ không gửi Content-Encoding, như lúc thử cục bộ), rồi ghi danh sách phần vào dòng lkParts
        /// của index.html. Template trả các phần nối lại khi loader tải dataUrl, nên loader, Data Caching, thanh tải chạy như tệp liền.
        /// </summary>
        static bool SplitData()
        {
            string dir = Path.Combine(OUT, "Build");
            var found = Directory.GetFiles(dir, "*" + DATA_EXT);
            if (found.Length == 0) { Debug.LogWarning("[LacKiem] Không có tệp *" + DATA_EXT + " (nén khác Brotli?), không tách tệp data."); return true; }
            if (found.Length > 1) { Debug.LogError("[LacKiem] Có nhiều tệp *" + DATA_EXT + " trong " + dir); return false; }
            string data = found[0], name = Path.GetFileName(data), stem = name.Substring(0, name.Length - DATA_EXT.Length);
            long size = new FileInfo(data).Length;
            if (size <= PART) { Debug.Log($"[LacKiem] Tệp data {size / 1048576.0:0.00} MiB, không cần tách."); return true; }
            string tools = Path.Combine(BuildPipeline.GetPlaybackEngineDirectory(BuildTarget.WebGL, BuildOptions.None), "BuildTools");
            bool win = Application.platform == RuntimePlatform.WindowsEditor;
            string bro = Path.Combine(tools, "Brotli", win ? "win_x86_64" : Application.platform == RuntimePlatform.OSXEditor ? "macos" : "linux_x86_64", win ? "brotli.exe" : "brotli");
            string js = Path.Combine(tools, "UnityLoader", "Brotli.js");
            if (!File.Exists(bro) || !File.Exists(js)) { Debug.LogError("[LacKiem] Không thấy brotli hoặc Brotli.js của Unity trong " + tools + ", không tách được tệp data."); return false; }
            string html = Path.Combine(OUT, "index.html"), page = File.ReadAllText(html);
            int mark = page.IndexOf(PARTS_MARK, StringComparison.Ordinal);
            if (mark < 0 || page.IndexOf(PARTS_MARK, mark + 1, StringComparison.Ordinal) >= 0 || !page.Contains("\"Build/" + name + "\""))
            { Debug.LogError("[LacKiem] index.html phải có đúng một dòng \"" + PARTS_MARK + "\" và dataUrl Build/" + name + " (template Assets/WebGLTemplates/LacKiem)."); return false; }

            const string TMP = "Temp/tach-data";
            if (Directory.Exists(TMP)) Directory.Delete(TMP, true);
            Directory.CreateDirectory(TMP);
            string raw = Path.Combine(TMP, "data");
            if (!Brotli(bro, "--decompress", data, raw)) return false;
            byte[] all = File.ReadAllBytes(raw);
            int n = (int)((all.Length + PART - 1) / PART), step = (all.Length + n - 1) / n;
            var outs = new string[n]; var lens = new int[n]; var procs = new System.Diagnostics.Process[n];
            for (int k = 0; k < n; k++)
            {
                lens[k] = Math.Min(step, all.Length - k * step);
                string seg = Path.Combine(TMP, "phan" + k);
                using (var f = File.Create(seg)) f.Write(all, k * step, lens[k]);
                outs[k] = Path.Combine(dir, $"{stem}.data.{k + 1}.unityweb");
                procs[k] = StartBrotli(bro, $"--quality 11 --force --input \"{seg}\" --output \"{outs[k]}\"");
            }
            bool ok = true;
            for (int k = 0; k < n; k++)
            {
                procs[k].WaitForExit();
                if (procs[k].ExitCode != 0) { Debug.LogError($"[LacKiem] brotli nén phần {k + 1} lỗi, mã {procs[k].ExitCode}."); ok = false; }
                procs[k].Dispose();
            }
            if (!ok) return false;
            // Giải nén thử từng phần, so từng byte với tệp data gốc
            for (int k = 0; k < n; k++)
            {
                string back = Path.Combine(TMP, "thu" + k);
                if (!Brotli(bro, "--decompress", outs[k], back)) return false;
                var b = File.ReadAllBytes(back);
                bool same = b.Length == lens[k];
                for (int i = 0; same && i < b.Length; i++) same = b[i] == all[k * step + i];
                if (!same) { Debug.LogError($"[LacKiem] Phần {k + 1} của tệp data giải nén ra không khớp bản gốc."); return false; }
            }
            File.Delete(data);
            File.Copy(js, Path.Combine(dir, "brotli.js"), true);
            var sb = new StringBuilder("var lkParts = {\"url\":\"Build/").Append(name).Append("\",\"br\":\"Build/brotli.js\",\"parts\":[");
            for (int k = 0; k < n; k++) sb.Append(k > 0 ? "," : "").Append("[\"Build/").Append(Path.GetFileName(outs[k])).Append("\",").Append(lens[k]).Append(']');
            sb.Append("]};");
            File.WriteAllText(html, page.Replace(PARTS_MARK, sb.ToString()), new UTF8Encoding(false));
            Directory.Delete(TMP, true);
            Debug.Log($"[LacKiem] Tách tệp data: {size / 1048576.0:0.00} MiB nén ({all.Length / 1048576.0:0.00} MiB gốc) thành {n} phần "
                + string.Join(", ", outs.Select(o => $"{new FileInfo(o).Length / 1048576.0:0.00} MiB")) + $" (mỗi phần tối đa {PART / 1048576} MiB trước khi nén).");
            return true;
        }

        static System.Diagnostics.Process StartBrotli(string exe, string args) =>
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(exe, args) { UseShellExecute = false, CreateNoWindow = true });

        static bool Brotli(string exe, string mode, string input, string output)
        {
            using var p = StartBrotli(exe, $"{mode} --force --input \"{input}\" --output \"{output}\"");
            p.WaitForExit();
            if (p.ExitCode == 0) return true;
            Debug.LogError($"[LacKiem] brotli {mode} {input} lỗi, mã {p.ExitCode}.");
            return false;
        }

        /// <summary>In cỡ từng tệp trong Build/web/Build; tệp nào của bản web (kể cả StreamingAssets) quá 25 MiB thì báo lỗi (Cloudflare không nhận)</summary>
        static bool Report(BuildSummary sum)
        {
            var dir = Path.Combine(OUT, "Build"); bool ok = true; long total = 0;
            var sb = new StringBuilder($"[LacKiem] Build WebGL xong sau {sum.totalTime.TotalMinutes:0.0} phút, ra {OUT}:\n");
            foreach (var f in Directory.GetFiles(dir).OrderByDescending(x => new FileInfo(x).Length))
            {
                long n = new FileInfo(f).Length; total += n;
                bool big = n > LIMIT; ok &= !big;
                sb.Append($"  {n / 1048576.0,8:0.00} MiB  {Path.GetFileName(f)}{(big ? "  ← QUÁ 25 MiB" : "")}\n");
            }
            sb.Append($"  Tổng {total / 1048576.0:0.00} MiB");
            // Các tệp còn lại (StreamingAssets: gói tranh, động tác, model NPC, map JX2, bảng đồ…) cũng phải dưới trần
            long top = 0; string topName = "";
            foreach (var f in Directory.GetFiles(OUT, "*", SearchOption.AllDirectories))
            {
                if (Path.GetDirectoryName(Path.GetFullPath(f)) == Path.GetFullPath(dir)) continue;
                long n = new FileInfo(f).Length;
                if (n > LIMIT) { ok = false; sb.Append($"\n  {n / 1048576.0,8:0.00} MiB  {Path.GetRelativePath(OUT, f)}  ← QUÁ 25 MiB"); }
                if (n > top) { top = n; topName = Path.GetRelativePath(OUT, f); }
            }
            sb.Append($"\n  Tệp lớn nhất ngoài Build/: {top / 1048576.0:0.00} MiB {topName}");
            if (ok) Debug.Log(sb.ToString());
            else Debug.LogError(sb + "\nCó tệp quá 25 MiB, Cloudflare Pages/Workers không nhận. Xem docs/deploy-web.md mục Tệp quá 25 MiB.");
            return ok;
        }
    }

    /// <summary>
    /// Ghi đè cài đặt nhập texture cho nền tảng WebGL: tối đa 1024, nén ASTC 6×6 (WebGL2 trên điện thoại có ASTC; iPhone từ A8,
    /// Android Adreno 4xx, Mali T6xx trở lên). Món đã có ghi đè WebGL riêng thì giữ nguyên. Áp cho texture mới lúc nhập
    /// (OnPreprocessTexture) và cho texture có sẵn khi build (ApplyAll).
    /// </summary>
    public sealed class WebTextures : AssetPostprocessor
    {
        const string PLATFORM = "WebGL";
        const int MAX = 1024;
        const TextureImporterFormat FORMAT = TextureImporterFormat.ASTC_6x6;

        void OnPreprocessTexture()
        {
            if (assetImporter is TextureImporter ti && ti.assetPath.StartsWith("Assets/", StringComparison.Ordinal)) Apply(ti);
        }

        /// <summary>Texture nền lặp trên mặt đất nhìn từ xa: 512 là đủ nét trên điện thoại, bớt khoảng 4,5 MB trong tệp .data</summary>
        const string GROUND = "Assets/Game/Art/Ground/";
        const int GROUND_MAX = 512;

        /// <summary>
        /// Tranh hàng cửa hàng linh thạch (docs/thiet-ke/giao-dien/vat-pham-linh-thach.md): gói web chỉ còn khoảng 1,4 MiB dưới trần 25 MiB,
        /// nên bản 512 px của món đang bán hạ xuống 256 (thẻ hiện khoảng 120 tới 200 px trên điện thoại), tranh chưa hiện cỡ lớn ở đâu
        /// (icon tiền, bìa mật tịch) xuống 128; bản _s vốn 128. Chỉ áp cho id có trong bảng hàng (ItemArt.GoodsWebMax), tranh đồ và
        /// dược phẩm cùng thư mục giữ nguyên.
        /// </summary>
        const string ITEMS = "Assets/Game/Art/Items/Pack/";

        /// <summary>
        /// Tranh của bảng Phúc Lợi (docs/thiet-ke/giao-dien/phuc-loi.md): bốn mảnh giao diện (huy hiệu mốc, dải lụa, nút vàng, ấn son) hiện
        /// không quá khoảng 120 px nên trần 256; icon kinh nghiệm 256, bản _s 128; icon HUD rương Phúc Lợi 128.
        /// </summary>
        const string PHUC_LOI_UI = "Assets/Game/Art/Ui/Resources/Ui/PhucLoi/", PHUC_LOI_HUD = "Assets/Game/Art/Icons/Resources/Icons/Hud/phuc_loi.png";
        const int PHUC_LOI_MAX = 256, SMALL_MAX = 128;
        const string THE_GIOI_HUD = "Assets/Game/Art/Icons/Resources/Icons/Hud/the_gioi.png";

        static int MaxFor(TextureImporter ti)
        {
            string path = ti.assetPath;
            if (path.StartsWith(GROUND, StringComparison.Ordinal)) return GROUND_MAX;
            // Normal map của thân và tóc nhân vật: ở góc máy quay isometric nhân vật chỉ cao vài chục tới hơn trăm điểm ảnh, 512 là đủ.
            // Hạ từ 1024 để gói web còn chỗ cho tranh trang bị bậc 1–7 (19/12/2026)
            if (path.StartsWith("Assets/Game/Art/Characters/Quaternius/", StringComparison.Ordinal) && path.EndsWith("_Normal.png", StringComparison.Ordinal)) return 512;
            // Nút vàng mây cuộn rộng 320 đơn vị ở hàng việc của tấm hội thoại NPC (npc.md mục 3.2): 256 thì mờ trên màn dpr 3 nên 512
            if (path == PHUC_LOI_UI + "nut_vang.png") return 512;
            if (path.StartsWith(PHUC_LOI_UI, StringComparison.Ordinal)) return PHUC_LOI_MAX;
            // Mảnh vàng của HUD (docs/thiet-ke/giao-dien/hud.md mục 2): khung, viền, đế hiện không quá khoảng 250 px trên điện thoại nên 256;
            // mây góc và thẻ phái hiện rộng hơn nên 512
            if (path.StartsWith("Assets/Game/Art/Ui/Resources/Ui/Hud/", StringComparison.Ordinal))
                return path.EndsWith("may_goc.png", StringComparison.Ordinal) || path.EndsWith("the_phai.png", StringComparison.Ordinal) ? 512 : PHUC_LOI_MAX;
            if (path == PHUC_LOI_HUD || path == "Assets/Game/Art/Icons/Resources/Icons/Hud/loi_dai.png") return SMALL_MAX;
            // Icon HUD Thế Giới (docs/thiet-ke/giao-dien/the-gioi.md mục 7) 128; tranh đầu ba hoạt động giữ trần chung 1024 (chủ dự án 25/12/2026)
            if (path == THE_GIOI_HUD) return SMALL_MAX;
            if (path.StartsWith(ITEMS, StringComparison.Ordinal))
            {
                string id = Path.GetFileNameWithoutExtension(path);
                if (id == "kinh_nghiem") return PHUC_LOI_MAX;
                if (id == "kinh_nghiem_s") return SMALL_MAX;
                bool small = id.EndsWith("_s", StringComparison.Ordinal);
                if (small) id = id.Substring(0, id.Length - 2);
                // Tranh trang bị lớp nền t<bậc>_<món> (92 món × 2 cỡ): bản thẻ 256, bản ô 128, như tranh món hàng, để vừa trần tệp data
                int gear = LacKiem.Runtime.UI.ItemArt.GearWebMax(id);
                if (gear > 0) return small ? SMALL_MAX : gear;
                int goods = LacKiem.Runtime.UI.ItemArt.GoodsWebMax(id);
                if (goods > 0) return goods;
                // Tranh đợt điểm và túi (docs/thiet-ke/giao-dien/diem-va-tui.md mục 8): túi, cuộn Yếu Quyết, bìa mật tịch phái hiện khoảng
                // 200 px ở màn mở túi nên 256; icon ba loại điểm, quân hiệu, hạt giống, trái rơi chỉ hiện tới 96 px nên 128
                foreach (var pre in new[] { "tui_yeu_quyet_", "tui_mat_tich_", "cuon_yeu_quyet_", "mt_" })
                    if (id.StartsWith(pre, StringComparison.Ordinal)) return small ? SMALL_MAX : 256;
                // Lôi đài (docs/thiet-ke/giao-dien/loi-dai.md mục 8): chân dung NPC và cột cờ trên thẻ chọn phe 256
                // Cây trồng (diem-va-tui.md mục 8): mầm và cây non 256, đại thụ (có trái, đã thu) 512
                if (id.StartsWith("cay_", StringComparison.Ordinal)) return id.EndsWith("_1", StringComparison.Ordinal) || id.EndsWith("_2", StringComparison.Ordinal) ? 256 : 512;
                // Sân đấu: mặt đài 2048, mép, khán đài và ba phông 1024, trống 256
                if (id == "mat_dai_16") return 2048;
                foreach (var pre in new[] { "mep_", "khan_dai", "phong_" })
                    if (id.StartsWith(pre, StringComparison.Ordinal)) return 1024;
                if (id == "trong_tran") return 256;
                foreach (var pre in new[] { "npc_", "cot_co_" })
                    if (id.StartsWith(pre, StringComparison.Ordinal)) return 256;
                // Icon nguyên khí, điểm luyện của Năng động (phuc-loi.md mục 6b) chỉ hiện trong ô quà tới 60 px nên cũng 128; điểm tích lũy
                // chiến trường của bảng Thế Giới (the-gioi.md mục 4) cũng chỉ hiện trong ô quà
                foreach (var pre in new[] { "danh_vong", "su_mon", "cong_trang", "quan_hieu_", "hat_", "trai_", "nguyen_khi", "diem_luyen", "diem_tich_luy" })
                    if (id.StartsWith(pre, StringComparison.Ordinal)) return SMALL_MAX;
            }
            return MAX;
        }

        /// <summary>Đặt ghi đè WebGL nếu chưa có (hoặc đang lớn hơn trần của thư mục); trả true khi đã đổi</summary>
        public static bool Apply(TextureImporter ti)
        {
            if (ti.assetPath.StartsWith(LacKiem.Runtime.UI.TtgArt.DIR, StringComparison.Ordinal)) return ApplyTtg(ti);
            var cur = ti.GetPlatformTextureSettings(PLATFORM);
            int max = MaxFor(ti);
            if (cur.overridden && cur.maxTextureSize <= max) return false;
            cur.overridden = true;
            cur.maxTextureSize = Math.Min(max, ti.maxTextureSize > 0 ? ti.maxTextureSize : max);
            cur.format = FORMAT;
            cur.compressionQuality = 50;
            ti.SetPlatformTextureSettings(cur);
            return true;
        }

        /// <summary>
        /// Tranh Tiểu Thế Giới bản 2 (Pack2, .meta do cong-cu/xuat-moi.py của agent thiết kế sinh với ASTC 8×8, tắt mipmap): giữ trần cỡ của gói
        /// xuất nhưng nén ASTC 6×6 như mọi texture web khác, vì 8×8 làm viền nâu đậm loang, vỡ khối khi màn khu phóng tranh 1,2 tới 2,3 lần và
        /// map zoom 2,4 lần (30/12/2026); mipmap theo TtgKeys.CoMipmap (đang tắt hẳn: tranh cỡ lẻ có mipmap không nén ASTC được trên WebGL, gói
        /// quá 25 MiB). Xuất lại gói tranh thì lần nhập sau tự đặt lại
        /// </summary>
        static bool ApplyTtg(TextureImporter ti)
        {
            bool doi = false;
            var cur = ti.GetPlatformTextureSettings(PLATFORM);
            if (!cur.overridden || cur.format != FORMAT || cur.maxTextureSize <= 0)
            {
                cur.overridden = true; cur.format = FORMAT; cur.compressionQuality = 50;
                if (cur.maxTextureSize <= 0) cur.maxTextureSize = MAX;
                ti.SetPlatformTextureSettings(cur); doi = true;
            }
            bool mip = LacKiem.Runtime.UI.TtgArt.CoMipmap(Path.GetFileNameWithoutExtension(ti.assetPath), ti.spritePivot.y < 0.01f);
            if (ti.mipmapEnabled != mip) { ti.mipmapEnabled = mip; doi = true; }
            return doi;
        }

        /// <summary>Quét mọi texture trong Assets, ghi đè WebGL rồi nhập lại món đã đổi (lần đầu lâu, các lần sau gần như không làm gì)</summary>
        public static void ApplyAll()
        {
            int n = 0;
            AssetDatabase.StartAssetEditing();
            try
            {
                foreach (var guid in AssetDatabase.FindAssets("t:Texture", new[] { "Assets" }))
                {
                    var ti = AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(guid)) as TextureImporter;
                    if (ti == null || !Apply(ti)) continue;
                    ti.SaveAndReimport(); n++;
                }
            }
            finally { AssetDatabase.StopAssetEditing(); }
            Debug.Log($"[LacKiem] Ghi đè texture WebGL (tối đa {MAX}, {FORMAT}): {n} texture mới đặt.");
        }
    }

    /// <summary>
    /// Tài nguyên thế giới cũ nằm trong Resources mà bản web không dùng (docs/deploy-web.md mục 4). Resources nào cũng vào tệp data dù
    /// có ai nạp hay không, nên BuildWeb chuyển tạm các mục này sang <see cref="DIR"/> (ngoài mọi Resources) ngay trước BuildPlayer rồi trả
    /// về trong finally, bằng AssetDatabase.MoveAsset để giữ guid và .meta. Ghi dấu <see cref="MARK"/> trước khi chuyển; Unity bị giết giữa
    /// build thì lần mở Editor sau ([InitializeOnLoad], qua delayCall) và đầu mỗi lần BuildWeb tự trả mọi mục còn ở DIR về chỗ cũ.
    /// Bản sao LacKiem-b còn được unity-bw.sh rsync lại Assets từ bản chính mỗi lần chạy.
    /// </summary>
    [InitializeOnLoad]
    public static class WebTam
    {
        /// <summary>Thư mục tạm, ngoài mọi Resources</summary>
        public const string DIR = "Assets/_WebTam";
        /// <summary>Dấu "đang tạm chuyển" (trong Library, không vào git): danh sách đường dẫn gốc đã chuyển</summary>
        const string MARK = "Library/LacKiemWebTam.txt";
        const string NATURE = "Assets/Game/Art/Nature/Resources/Nature/", CHARS = "Assets/Game/Art/Characters/Resources/Characters/";
        const string GROUND = "Assets/Game/Art/Ground/Resources/Ground/", NATURE2D = "Assets/Game/Art/Nature2D/Resources/";

        /// <summary>
        /// Mục bị loại khỏi bản web và lý do. Bản web chỉ có thế giới JX2 (World.JX2_ONLY): map JX2, thành JX2 và lôi đài đều dựng "bare"
        /// (WorldView.Build), không có cây cỏ 3D, cây cỏ 2D hay nền ve_*. Town2D giữ lại vì WorldView vẫn tham chiếu TownView (Tiểu Thế
        /// Giới bản 2 vẽ bằng UI Toolkit từ gói tranh riêng, không dùng Town2D nữa; chưa đo bỏ hẳn được không); nền thanh_* giữ cho lôi đài.
        /// </summary>
        static List<string> Items()
        {
            var r = new List<string>
            {
                // Model cây cỏ 3D: Nature/MegaKit, Ultimate, Terrain nằm ngoài Resources, chỉ vào build qua kit này
                NATURE + "NatureKit.asset",
                // Bộ thử Elf: Hero3D.KitFor chọn HeroKit_Jx2 trước (Jx2On mặc định bật, không có nút tắt), bản web không tới được
                CHARS + "HeroKit_Thu_Nam.asset", CHARS + "HeroKit_Thu_Nu.asset",
                // Cây cỏ 2D của map ngoài cũ (Flora2D) và cây "cay" của thành cũ (TownView.Tree)
                NATURE2D + "Nature2D",
            };
            // Nền vẽ tay của map ngoài cũ (GroundTable.L)
            if (Directory.Exists(GROUND)) r.AddRange(Directory.GetFiles(GROUND, "ve_*.png").Select(f => f.Replace('\\', '/')).OrderBy(f => f, StringComparer.Ordinal));
            return r.Where(p => File.Exists(p) || Directory.Exists(p)).ToList();
        }

        /// <summary>Chỗ cũ của một mục đang ở DIR, suy từ tên (không cần dấu); null khi không nhận ra</summary>
        static string SrcOf(string name)
        {
            if (name == "NatureKit.asset") return NATURE + name;
            if (name.StartsWith("HeroKit_Thu_", StringComparison.Ordinal) && name.EndsWith(".asset", StringComparison.Ordinal)) return CHARS + name;
            if (name == "Nature2D") return NATURE2D + name;
            if (name.StartsWith("ve_", StringComparison.Ordinal) && name.EndsWith(".png", StringComparison.Ordinal)) return GROUND + name;
            return null;
        }

        static WebTam()
        {
            // Chỉ kiểm tệp (lúc nạp miền, AssetDatabase có thể chưa sẵn sàng); việc chuyển về để delayCall và đầu BuildWeb làm
            bool mark = File.Exists(MARK), dir = Directory.Exists(DIR);
            if (!mark && !dir || BuildPipeline.isBuildingPlayer) return;
            if (!dir) { File.Delete(MARK); Debug.Log("[LacKiem] WebTam: bỏ dấu tạm chuyển cũ, thư mục " + DIR + " không còn (Assets đã được khôi phục)."); return; }
            Debug.LogWarning("[LacKiem] WebTam: còn mục tạm chuyển ở " + DIR + " (lần build web trước bị ngắt), sẽ trả về Resources.");
            EditorApplication.delayCall += () => { if (!BuildPipeline.isBuildingPlayer) Restore("lần build web trước bị ngắt"); };
        }

        /// <summary>Chuyển mọi mục ra DIR; lỗi giữa chừng thì trả về hết rồi báo false</summary>
        public static bool Move()
        {
            Restore("trước khi tạm chuyển");
            var items = Items();
            if (items.Count == 0) { Debug.Log("[LacKiem] WebTam: không có mục nào cần tạm chuyển."); return true; }
            Directory.CreateDirectory(Path.GetDirectoryName(MARK));
            File.WriteAllText(MARK, "# Mục BuildWeb đang tạm chuyển sang " + DIR + " (" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + ")\n" + string.Join("\n", items) + "\n");
            if (!AssetDatabase.IsValidFolder(DIR)) AssetDatabase.CreateFolder("Assets", DIR.Substring("Assets/".Length));
            foreach (var src in items)
            {
                string err = AssetDatabase.MoveAsset(src, DIR + "/" + Path.GetFileName(src));
                if (!string.IsNullOrEmpty(err))
                {
                    Debug.LogError("[LacKiem] WebTam: không chuyển được " + src + ": " + err);
                    Restore("chuyển lỗi");
                    return false;
                }
            }
            AssetDatabase.SaveAssets();
            Debug.Log($"[LacKiem] WebTam: tạm chuyển {items.Count} mục ra khỏi Resources cho bản web: NatureKit, HeroKit_Thu_Nam, HeroKit_Thu_Nu, "
                + $"thư mục Nature2D, {items.Count(p => Path.GetFileName(p).StartsWith("ve_", StringComparison.Ordinal))} tấm nền ve_*.");
            return true;
        }

        /// <summary>Trả mọi mục còn ở DIR về chỗ cũ, xóa DIR và dấu; gọi được nhiều lần (không có gì thì thôi)</summary>
        public static void Restore(string why)
        {
            bool mark = File.Exists(MARK), dir = AssetDatabase.IsValidFolder(DIR) || Directory.Exists(DIR);
            if (!mark && !dir) return;
            int n = 0, bad = 0;
            if (Directory.Exists(DIR))
            {
                foreach (var e in Directory.GetFileSystemEntries(DIR).Where(e => !e.EndsWith(".meta", StringComparison.Ordinal)).OrderBy(e => e, StringComparer.Ordinal))
                {
                    string name = Path.GetFileName(e), from = DIR + "/" + name, to = SrcOf(name);
                    if (to == null) { Debug.LogError("[LacKiem] WebTam: không biết chỗ cũ của " + from + ", để nguyên, chuyển tay."); bad++; continue; }
                    if (File.Exists(to) || Directory.Exists(to)) { Debug.LogError("[LacKiem] WebTam: " + to + " đã có, không trả " + from + " đè lên; xem tay."); bad++; continue; }
                    string err = AssetDatabase.MoveAsset(from, to);
                    if (string.IsNullOrEmpty(err)) n++;
                    else { Debug.LogError("[LacKiem] WebTam: không trả được " + from + " về " + to + ": " + err); bad++; }
                }
                if (bad == 0) AssetDatabase.DeleteAsset(DIR);
            }
            if (bad == 0 && File.Exists(MARK)) File.Delete(MARK);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            if (n > 0 || bad > 0) Debug.Log($"[LacKiem] WebTam ({why}): trả {n} mục về Resources" + (bad > 0 ? $", {bad} mục lỗi còn ở {DIR}" : "") + ".");
        }

        [MenuItem("LacKiem/Build/Trả tài nguyên tạm chuyển của bản web")]
        static void RestoreMenu() => Restore("menu");
    }
}
