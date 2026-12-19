using System;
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
            if (!Kits()) return false;

            // Xóa bản cũ: tên tệp là mã băm, không xóa thì tệp cũ bị đẩy lên cùng
            if (Directory.Exists(OUT)) Directory.Delete(OUT, true);
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes, locationPathName = OUT, target = BuildTarget.WebGL, targetGroup = BuildTargetGroup.WebGL, options = BuildOptions.None,
            });
            var sum = report.summary;
            if (sum.result != BuildResult.Succeeded) { Debug.LogError($"[LacKiem] Build WebGL thất bại: {sum.result}, {sum.totalErrors} lỗi."); return false; }

            WriteHeaders();
            return Report(sum);
        }

        /// <summary>
        /// Dựng các kit trong Resources (cây cỏ, thú, nhân vật, NPC) đồng bộ trước khi build. Các importer tự dựng kit qua
        /// EditorApplication.delayCall; Unity chạy nền với -quit chạy -executeMethod trước khi delayCall kịp chạy, nên bản build
        /// có thể thiếu kit hoặc mang kit cũ. In số mục trong mỗi kit; thiếu NatureKit hay HeroKit thì dừng build.
        /// </summary>
        public static bool Kits()
        {
            int nature = NatureImport.BuildNow();
            int beasts = AnimalImport.BuildNow();
            int hero = CharacterImport.BuildNow();
            var actors = ActorKitImport.BuildNow();
            int trial = TrialKitImport.BuildNow();
            Debug.Log($"[LacKiem] Bộ model thử nghiệm: {trial} bộ có thân" + (trial == 0 ? " (máy này không có thư mục Quaternius/Races, nhân vật dùng model cũ)." : "."));
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            // Kiểm qua đúng đường Resources mà runtime nạp
            var nk = Resources.Load<LacKiem.Runtime.NatureKit>(LacKiem.Runtime.NatureKit.PATH);
            var bk = Resources.Load<LacKiem.Runtime.BeastKit>(LacKiem.Runtime.BeastKit.PATH);
            var hk = Resources.Load<LacKiem.Runtime.HeroKit>(LacKiem.Runtime.HeroKit.PATH);
            Debug.Log($"[LacKiem] Kit trong Resources: NatureKit {nature} model (Resources.Load {(nk != null ? nk.Models.Length + " model" : "THIẾU")}), "
                + $"BeastKit {beasts} thú (Resources.Load {(bk != null ? bk.Animals.Length + " thú" : "THIẾU")}), "
                + $"HeroKit {(hero < 0 ? "THIẾU thân" : hero + " clip")} (Resources.Load {(hk != null && hk.Body != null ? "có" : "THIẾU")}), "
                + string.Join(", ", actors.Select(a => $"{a.Name} {(a.Clips < 0 ? "THIẾU thân" : a.Clips + " clip")}")));
            bool ok = nature > 0 && nk != null && nk.Models.Length > 0 && hero >= 0 && hk != null && hk.Body != null;
            if (!ok) Debug.LogError("[LacKiem] Thiếu NatureKit hoặc HeroKit trong Resources, dừng build (cây cỏ, nhân vật sẽ không có trong bản web).");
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
        /// cho từng tệp nén, lưu đệm lâu cho Build/ (tên là mã băm), index.html và sw.js luôn hỏi lại</summary>
        public static void WriteHeaders()
        {
            var sb = new StringBuilder();
            sb.Append("# Sinh bởi Assets/Game/Editor/BuildWeb.cs, đừng sửa tay\n");
            sb.Append("/\n  Cache-Control: no-cache\n/index.html\n  Cache-Control: no-cache\n/sw.js\n  Cache-Control: no-cache\n");
            sb.Append("/Build/*\n  Cache-Control: public, max-age=31536000, immutable\n");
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

        /// <summary>In cỡ từng tệp trong Build/web/Build; tệp quá 25 MiB thì báo lỗi (Cloudflare không nhận)</summary>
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
        const string ITEMS = "Assets/Game/Art/Items/Resources/Items/";

        static int MaxFor(TextureImporter ti)
        {
            string path = ti.assetPath;
            if (path.StartsWith(GROUND, StringComparison.Ordinal)) return GROUND_MAX;
            if (path.StartsWith(ITEMS, StringComparison.Ordinal))
            {
                string id = Path.GetFileNameWithoutExtension(path);
                if (id.EndsWith("_s", StringComparison.Ordinal)) id = id.Substring(0, id.Length - 2);
                int goods = LacKiem.Runtime.UI.ItemArt.GoodsWebMax(id);
                if (goods > 0) return goods;
            }
            return MAX;
        }

        /// <summary>Đặt ghi đè WebGL nếu chưa có (hoặc đang lớn hơn trần của thư mục); trả true khi đã đổi</summary>
        public static bool Apply(TextureImporter ti)
        {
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
}
