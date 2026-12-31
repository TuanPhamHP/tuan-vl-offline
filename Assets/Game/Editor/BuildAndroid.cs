using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;

namespace LacKiem.EditorTools
{
    /// <summary>
    /// Build bản cài Android (APK, ký bằng keystore debug của Unity) ra <see cref="OUT"/>. Menu LacKiem → Build → Android (APK); dòng lệnh
    /// (Editor phải đóng): unity -batchmode -nographics -quit -projectPath . -buildTarget Android -executeMethod LacKiem.EditorTools.BuildAndroid.Build
    /// Dựng ở bản sao riêng LacKiem-android (Tools/WebBuild/unity-android.sh), không dựng ở bản chính hay LacKiem-b: bước này đổi nền tảng
    /// đang mở sang Android, ghi cài đặt Player, Quality, URP và ghi đè texture Android vào .meta của mọi texture. Gói StreamingAssets dựng lại
    /// cho Android (BuildWeb.PackAll); map JX2 (khoảng 1,7 GB, chủ dự án chốt 31/12/2026 nhét hết vào APK để chơi offline) và bảng đồ JX2 chép
    /// vào Assets/StreamingAssets trước BuildPlayer để nằm trong APK
    /// </summary>
    public static class BuildAndroid
    {
        public const string OUT = "Builds/Android/game-release.apk";
        /// <summary>Tên gói khi dự án còn tên mặc định của Unity</summary>
        const string ID = "com.devstudio.game2d";
        const string SA = "Assets/StreamingAssets";

        [MenuItem("LacKiem/Build/Android (APK)")]
        public static void Menu() => Run();

        /// <summary>Cho -executeMethod; lỗi thì thoát mã 1 khi chạy batchmode</summary>
        public static void Build()
        {
            bool ok = false;
            try { ok = Run(); }
            catch (Exception e) { Debug.LogException(e); }
            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
        }

        static bool Run()
        {
            var t0 = DateTime.Now;
            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            if (scenes.Length == 0) { Debug.LogError("[LacKiem] Không có scene nào bật trong Build Settings."); return false; }
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android
                && !EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android))
            { Debug.LogError("[LacKiem] Không chuyển được sang Android (đã cài module Android Build Support chưa?)."); return false; }

            Configure();
            Graphics();
            AndroidTextures.ApplyAll();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            try
            {
                if (!BuildWeb.PackAll(BuildTarget.Android)) return false;
                // Map, bảng đồ JX2 nằm ngoài Assets (Jx2Data): bản web chép ra cạnh trang sau BuildPlayer, bản Android phải có trong APK
                string maps = Path.Combine(SA, LacKiem.Runtime.Jx2MapView.WEB_DIR);
                if (Directory.Exists(maps)) Directory.Delete(maps, true);
                if (!BuildWeb.CopyJxMaps(SA)) return false;
                BuildWeb.CopyJx2Items(SA);
                AssetDatabase.Refresh();

                Directory.CreateDirectory(Path.GetDirectoryName(OUT));
                if (File.Exists(OUT)) File.Delete(OUT);
                // Bản Android cũng chỉ có thế giới JX2 (World.JX2_ONLY) như bản web: tạm chuyển tài nguyên thế giới cũ ra khỏi Resources
                if (!WebTam.Move()) return false;
                BuildReport report;
                try
                {
                    report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                    {
                        scenes = scenes, locationPathName = OUT, target = BuildTarget.Android, targetGroup = BuildTargetGroup.Android, options = BuildOptions.None,
                    });
                }
                finally { WebTam.Restore("build Android xong"); }
                var sum = report.summary;
                if (sum.result != BuildResult.Succeeded) { Debug.LogError($"[LacKiem] Build Android thất bại: {sum.result}, {sum.totalErrors} lỗi."); return false; }
            }
            finally { BuildWeb.PackTarget = BuildTarget.WebGL; }
            string full = Path.GetFullPath(OUT);
            Debug.Log($"[LacKiem] Build Android xong sau {(DateTime.Now - t0).TotalMinutes:0.0} phút: {full}, {new FileInfo(full).Length / 1048576.0:0.0} MiB");
            return true;
        }

        /// <summary>Cài đặt Player cho Android</summary>
        static void Configure()
        {
            var nt = NamedBuildTarget.Android;
            PlayerSettings.SplashScreen.show = false;
            PlayerSettings.SplashScreen.showUnityLogo = false;
            // Android 8.0 trở lên (yêu cầu là 7.0, API 24, nhưng Unity 6000.7 chỉ còn hỗ trợ từ API 26), đích theo SDK mới nhất đã cài; IL2CPP,
            // chỉ ARM64 (máy đời mới, build nhanh hơn hai kiến trúc)
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.SetScriptingBackend(nt, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            // Vulkan trước, máy không có Vulkan thì OpenGLES3
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.Vulkan, GraphicsDeviceType.OpenGLES3 });
            string id = PlayerSettings.GetApplicationIdentifier(nt);
            if (string.IsNullOrEmpty(id) || id.StartsWith("com.DefaultCompany.", StringComparison.Ordinal) || id == "com.Company.ProductName")
            {
                PlayerSettings.SetApplicationIdentifier(nt, ID);
                Debug.Log($"[LacKiem] Tên gói Android: {id} → {ID}");
            }
            // APK cài thẳng: keystore debug của Unity, không tách OBB, không xuất AAB hay dự án Gradle
            PlayerSettings.Android.useCustomKeystore = false;
            PlayerSettings.Android.splitApplicationBinary = false;
            EditorUserBuildSettings.buildAppBundle = false;
            EditorUserBuildSettings.exportAsGoogleAndroidProject = false;
            EditorUserBuildSettings.androidBuildSubtarget = MobileTextureSubtarget.ASTC;
            // Giao diện có bố cục dọc và ngang (như bản web, không khóa xoay)
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = PlayerSettings.allowedAutorotateToPortraitUpsideDown = true;
            PlayerSettings.allowedAutorotateToLandscapeLeft = PlayerSettings.allowedAutorotateToLandscapeRight = true;
            // Stripping như bản web (link.xml giữ LacKiem.Core, LacKiem.Runtime, Newtonsoft.Json)
            PlayerSettings.stripEngineCode = true;
            PlayerSettings.SetManagedStrippingLevel(nt, ManagedStrippingLevel.Medium);
        }

        /// <summary>
        /// Mức Quality cao nhất làm mặc định của Android (bản web đang ở High); URP asset của mức đó bật HDR, MSAA ít nhất 2x để ánh sáng,
        /// bloom nét. Mọi mức dùng chung một URP asset nên chỉ sửa ở bản sao LacKiem-android. Sửa qua SerializedObject để thư mục Editor
        /// không phải tham chiếu assembly URP
        /// </summary>
        static void Graphics()
        {
            int top = QualitySettings.names.Length - 1;
            var qs = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/QualitySettings.asset").FirstOrDefault();
            if (qs != null)
            {
                var so = new SerializedObject(qs);
                var map = so.FindProperty("m_PerPlatformDefaultQuality");
                bool found = false;
                for (int i = 0; map != null && i < map.arraySize; i++)
                {
                    var e = map.GetArrayElementAtIndex(i);
                    if (e.FindPropertyRelative("first").stringValue != "Android") continue;
                    e.FindPropertyRelative("second").intValue = top; found = true;
                }
                if (found) { so.ApplyModifiedPropertiesWithoutUndo(); Debug.Log($"[LacKiem] Quality mặc định của Android: {QualitySettings.names[top]}"); }
                else Debug.LogWarning("[LacKiem] QualitySettings không có mục Android trong m_PerPlatformDefaultQuality.");
            }
            QualitySettings.SetQualityLevel(top, true);
            var rp = QualitySettings.GetRenderPipelineAssetAt(top) ?? GraphicsSettings.defaultRenderPipeline;
            if (rp == null) { Debug.LogWarning("[LacKiem] Không có URP asset để bật HDR, MSAA."); return; }
            var r = new SerializedObject(rp);
            var hdr = r.FindProperty("m_SupportsHDR"); var msaa = r.FindProperty("m_MSAA");
            if (hdr != null) hdr.boolValue = true;
            if (msaa != null && msaa.intValue < 2) msaa.intValue = 2;
            r.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(rp);
            Debug.Log($"[LacKiem] URP {rp.name}: HDR {(hdr != null && hdr.boolValue ? "bật" : "?")}, MSAA {(msaa != null ? msaa.intValue + "x" : "?")}");
        }
    }

    /// <summary>
    /// Ghi đè nhập texture cho Android: ASTC 4×4 cho giao diện, icon, tranh đồ, nhân vật, model JX2 và hiệu ứng (nét, không bệt màu), ASTC 6×6
    /// cho phần còn lại; giữ trần cỡ của texture (bản web hạ xuống 1024). Bỏ qua thư mục Editor, Plugins, texture đọc điểm ảnh lúc chạy
    /// (isReadable) và texture cố ý không nén. Chỉ chạy lúc BuildAndroid, ở bản sao LacKiem-android
    /// </summary>
    public static class AndroidTextures
    {
        const string PLATFORM = "Android";
        static readonly string[] SHARP = { "/Ui/", "/UI/", "/Icons/", "/Items/", "/Characters/", "/Jx2/", "/Fx/", "/fx/" };

        static bool Skip(TextureImporter ti)
        {
            string p = ti.assetPath;
            return !p.StartsWith("Assets/", StringComparison.Ordinal) || p.Contains("/Editor/") || p.Contains("/Plugins/") || ti.isReadable
                || ti.textureCompression == TextureImporterCompression.Uncompressed || p.EndsWith(".exr", StringComparison.OrdinalIgnoreCase) || p.EndsWith(".hdr", StringComparison.OrdinalIgnoreCase);
        }

        static TextureImporterFormat FormatFor(string path) => SHARP.Any(path.Contains) ? TextureImporterFormat.ASTC_4x4 : TextureImporterFormat.ASTC_6x6;

        /// <summary>Đặt ghi đè Android nếu chưa đúng; trả true khi đã đổi</summary>
        static bool Apply(TextureImporter ti)
        {
            if (Skip(ti)) return false;
            var cur = ti.GetPlatformTextureSettings(PLATFORM); var f = FormatFor(ti.assetPath);
            if (cur.overridden && cur.format == f && cur.maxTextureSize == ti.maxTextureSize) return false;
            cur.overridden = true; cur.format = f; cur.maxTextureSize = ti.maxTextureSize; cur.compressionQuality = 50;
            ti.SetPlatformTextureSettings(cur);
            return true;
        }

        /// <summary>Quét mọi texture trong Assets, ghi đè Android rồi nhập lại món đã đổi (lần đầu lâu vì nén ASTC lại toàn bộ)</summary>
        public static void ApplyAll()
        {
            int n = 0, sharp = 0;
            AssetDatabase.StartAssetEditing();
            try
            {
                foreach (var guid in AssetDatabase.FindAssets("t:Texture", new[] { "Assets" }))
                {
                    var ti = AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(guid)) as TextureImporter;
                    if (ti == null || !Apply(ti)) continue;
                    ti.SaveAndReimport(); n++;
                    if (FormatFor(ti.assetPath) == TextureImporterFormat.ASTC_4x4) sharp++;
                }
            }
            finally { AssetDatabase.StopAssetEditing(); }
            Debug.Log($"[LacKiem] Ghi đè texture Android: {n} texture mới đặt ({sharp} ASTC 4×4, {n - sharp} ASTC 6×6).");
        }
    }
}
