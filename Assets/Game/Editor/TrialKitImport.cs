using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using LacKiem.Runtime;
using UnityEditor;
using UnityEngine;

namespace LacKiem.EditorTools
{
    /// <summary>
    /// Bộ model nhân vật chính thử nghiệm (chủ dự án 19/12/2026): thân Elf nam, nữ của gói Quaternius "Characters - Fantasy Races Kit"
    /// đặt ở Assets/Game/Art/Characters/Quaternius/Races/. Dựng Resources/Characters/HeroKit_Thu_Nam.asset và HeroKit_Thu_Nu.asset cùng
    /// kiểu HeroKit; model cũ và ba bộ kit cũ giữ nguyên. Hero3D.KitFor chọn bộ thử khi Hero3D.TrialOn bật và bộ thử có thân, không thì
    /// về bộ cũ, nên máy không có thư mục Races (thư mục này không đưa lên git, xem NGUON.txt ở đó) vẫn chạy như trước.
    /// Thân Elf dùng đúng bộ xương 65 xương của Universal Base Characters nên cài đặt nhập FBX do CharacterImport lo (Humanoid,
    /// Read/Write), động tác dùng chung. Tóc và sừng nằm sẵn trong tệp thân: sừng ẩn, tóc vàng nhuộm sẫm.
    /// Texture của bộ thử nhập tối đa 1024 để gói web không vượt trần 25 MiB mỗi tệp của Cloudflare.
    /// </summary>
    public sealed class TrialKitImport : AssetPostprocessor
    {
        const string ROOT = "Assets/Game/Art/Characters/";
        const string Q = ROOT + "Quaternius/";
        const string R = Q + "Races/";
        static readonly string[] ANIMS = { ROOT + "hero/Anims", Q + "Anims" };
        const string HAIR_TINT = "#3a302c";
        const int MAX_TEX = 1024;

        /// <summary>Một bộ: tệp asset, thân, tiền tố tên lưới (Elf_Male, Elf_Female), texture da, có búi tóc tạm hay không</summary>
        static readonly (string Kit, string Body, string Mesh, string Skin, bool Bun)[] KITS =
        {
            (ROOT + "Resources/Characters/HeroKit_Thu_Nam.asset", R + "Elf_Male.fbx", "Elf_Male", R + "Textures/T_Elf_Male_BaseColor_1.png", true),
            (ROOT + "Resources/Characters/HeroKit_Thu_Nu.asset", R + "Elf_Female.fbx", "Elf_Female", R + "Textures/T_Elf_Female_BaseColor_1.png", false),
        };
        const string HAIR_TEX = R + "Textures/T_FantasyHair_BaseColor_1.png", EYE_TEX = Q + "Textures/T_Eye_Brown.png";
        /// <summary>Sừng dùng chung một lưới tên Elf_Male_Horns ở cả hai tệp</summary>
        const string HORNS = "Elf_Male_Horns";

        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(R, StringComparison.Ordinal) || !(assetImporter is TextureImporter ti)) return;
            if (ti.maxTextureSize > MAX_TEX) ti.maxTextureSize = MAX_TEX;
        }

        static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom, bool didDomainReload)
        {
            if (Touches(imported) || Touches(deleted) || Touches(moved)) Schedule();
        }

        static bool Touches(string[] paths)
        {
            foreach (var p in paths)
                if (p.StartsWith(ROOT, StringComparison.Ordinal) && p.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        [InitializeOnLoadMethod]
        static void OnLoad() => Schedule();

        static bool pending;

        static void Schedule()
        {
            if (pending) return;
            pending = true;
            EditorApplication.delayCall += Run;
        }

        static void Run()
        {
            pending = false;
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorApplication.playModeStateChanged -= OnPlayMode;
                EditorApplication.playModeStateChanged += OnPlayMode;
                return;
            }
            BuildAll(false);
        }

        static void OnPlayMode(PlayModeStateChange s)
        {
            if (s != PlayModeStateChange.EnteredEditMode) return;
            EditorApplication.playModeStateChanged -= OnPlayMode;
            Schedule();
        }

        /// <summary>Cho BuildWeb và FxShotRun: dựng đồng bộ; trả số bộ thử có thân (0 khi máy không có thư mục Races)</summary>
        internal static int BuildNow()
        {
            BuildAll(false);
            return KITS.Count(k => { var kit = AssetDatabase.LoadAssetAtPath<HeroKit>(k.Kit); return kit != null && kit.Body != null; });
        }

        [MenuItem("LacKiem/Nhân vật 3D/Dựng lại bộ model thử nghiệm")]
        static void Menu() => BuildAll(true);

        static List<AnimationClip> Clips()
        {
            var clips = new List<AnimationClip>(); var names = new HashSet<string>();
            foreach (var dir in ANIMS)
            {
                if (!AssetDatabase.IsValidFolder(dir)) continue;
                var paths = AssetDatabase.FindAssets("t:Model", new[] { dir }).Select(g => AssetDatabase.GUIDToAssetPath(g)).OrderBy(p => p, StringComparer.Ordinal);
                foreach (var p in paths)
                    foreach (var o in AssetDatabase.LoadAllAssetsAtPath(p))
                        if (o is AnimationClip c && !c.name.StartsWith("__preview__", StringComparison.Ordinal) && names.Add(c.name)) clips.Add(c);
            }
            return clips;
        }

        static void BuildAll(bool force)
        {
            // Texture nhập trước khi có script này còn cỡ 2048: hạ xuống MAX_TEX
            if (AssetDatabase.IsValidFolder(R.TrimEnd('/')))
                foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { R.TrimEnd('/') }))
                {
                    var ti = AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(guid)) as TextureImporter;
                    if (ti != null && ti.maxTextureSize > MAX_TEX) { ti.maxTextureSize = MAX_TEX; ti.SaveAndReimport(); }
                }
            List<AnimationClip> clips = null; bool any = false;
            foreach (var k in KITS)
            {
                var body = AssetDatabase.LoadAssetAtPath<GameObject>(k.Body);
                var kit = AssetDatabase.LoadAssetAtPath<HeroKit>(k.Kit);
                // Không có thân (máy không có thư mục Races): để nguyên tệp kit nếu đã có, Hero3D tự về bộ cũ
                if (body == null) continue;
                clips = clips ?? Clips();
                var skins = new[]
                {
                    Skin(k.Mesh + "_Body", k.Skin, "#ffffff"), Skin(k.Mesh + "_Eyes", EYE_TEX, "#ffffff"), Skin(k.Mesh + "_Hair", HAIR_TEX, HAIR_TINT),
                }.Where(s => s.Tex != null).ToArray();
                string[] hide = { HORNS }; string paint = k.Mesh + "_Body", bun = k.Bun ? k.Mesh + "_Hair" : "";
                bool fresh = kit == null;
                if (!fresh && !force && kit.Body == body && kit.Parts.Length == 0 && kit.Hide.SequenceEqual(hide) && kit.Paint == paint && kit.Bun == bun
                    && kit.SlimX == 1 && kit.SlimZ == 1 && kit.HeadK == HEAD_K && kit.ClothEase == CLOTH_EASE && kit.Clips.SequenceEqual(clips) && kit.Skins.Length == skins.Length
                    && kit.Skins.Zip(skins, (a, b) => a.Renderer == b.Renderer && a.Tex == b.Tex && a.Tint == b.Tint).All(x => x)) continue;
                if (fresh)
                {
                    Folder(ROOT + "Resources"); Folder(ROOT + "Resources/Characters");
                    kit = ScriptableObject.CreateInstance<HeroKit>();
                }
                kit.Body = body; kit.Parts = new GameObject[0]; kit.Hide = hide; kit.Paint = paint; kit.Bun = bun; kit.Skins = skins; kit.Clips = clips.ToArray();
                // Thân Elf đã thon sẵn: không bóp ngang như thân Superhero, chỉ phóng đầu một chút cho dễ đọc ở cỡ nhỏ trong game
                kit.SlimX = 1; kit.SlimZ = 1; kit.HeadK = HEAD_K; kit.ClothEase = CLOTH_EASE;
                if (fresh) AssetDatabase.CreateAsset(kit, k.Kit); else EditorUtility.SetDirty(kit);
                any = true;
                Debug.Log($"[LacKiem] Đã dựng bộ model thử nghiệm {Path.GetFileNameWithoutExtension(k.Kit)}: {clips.Count} clip, {skins.Length} texture.");
            }
            if (any) AssetDatabase.SaveAssets();
        }

        /// <summary>Hệ số phóng đầu của bộ thử</summary>
        const float HEAD_K = 1.08f;
        /// <summary>Quần của bộ thử ôm theo chân thân mới (chủ dự án 19/12/2026: quần to đùng vì độ rộng chỉnh cho thân cũ bị bóp ngang)</summary>
        const float CLOTH_EASE = 0.3f;

        static HeroKit.Skin Skin(string renderer, string tex, string tint) =>
            new HeroKit.Skin { Renderer = renderer, Tex = AssetDatabase.LoadAssetAtPath<Texture2D>(tex), Tint = ColorUtility.TryParseHtmlString(tint, out var c) ? c : Color.white };

        static void Folder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            AssetDatabase.CreateFolder(Path.GetDirectoryName(path).Replace('\\', '/'), Path.GetFileName(path));
        }
    }
}
