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
    /// Dựng bộ tài nguyên cho NPC, quái hình người 3D (Crowd3D): Resources/Characters/ActorKit_Nam.asset và ActorKit_Nu.asset, cùng kiểu
    /// HeroKit. Mỗi bộ có thân Quaternius (nam hoặc nữ), đủ ba kiểu tóc (Humanoid3D giữ lại một kiểu theo NPC), lông mày, texture da sáng,
    /// mọi clip như HeroKit. Cài đặt nhập FBX do CharacterImport lo; script này chỉ dựng lại hai tệp asset khi nội dung đổi
    /// (sau biên dịch, sau khi nhập FBX dưới Assets/Game/Art/Characters/, hoặc menu LacKiem/Nhân vật 3D).
    /// </summary>
    public sealed class ActorKitImport : AssetPostprocessor
    {
        const string ROOT = "Assets/Game/Art/Characters/";
        const string Q = ROOT + "Quaternius/";
        static readonly string[] ANIMS = { ROOT + "hero/Anims", Q + "Anims" };
        static readonly string[] HAIRS = { "Hair_Long", "Hair_Buns", "Hair_SimpleParted" };
        const string HAIR_TINT = "#2e2724";

        /// <summary>Một bộ: tệp asset, thân, tên lưới thân, lông mày, texture da</summary>
        static readonly (string Kit, string Body, string Mesh, string Brows, string BrowTex, string Skin)[] KITS =
        {
            (ROOT + "Resources/Characters/ActorKit_Nam.asset", Q + "Base/Superhero_Male_FullBody.fbx", "SuperHero_Male",
                "Eyebrows_Regular", "T_Hair_1_BaseColor.png", "T_Superhero_Male_Ligh.png"),
            (ROOT + "Resources/Characters/ActorKit_Nu.asset", Q + "Base/Superhero_Female_FullBody.fbx", "Superhero_Female",
                "Eyebrows_Female", "T_Hair_2_BaseColor.png", "T_Superhero_Female_Light_BaseColor.png"),
        };
        /// <summary>Texture của từng kiểu tóc (theo tệp .blend gốc của Quaternius)</summary>
        static readonly Dictionary<string, string> HAIR_TEX = new Dictionary<string, string>
        {
            ["Hair_Long"] = "T_Hair_2_BaseColor.png", ["Hair_Buns"] = "T_Hair_2_BaseColor.png", ["Hair_SimpleParted"] = "T_Hair_1_BaseColor.png",
        };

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

        /// <summary>Cho BuildWeb: dựng các bộ đồng bộ (không qua delayCall); trả tên bộ và số clip (-1 khi bộ không có thân)</summary>
        internal static (string Name, int Clips)[] BuildNow()
        {
            BuildAll(false);
            return KITS.Select(k =>
            {
                var kit = AssetDatabase.LoadAssetAtPath<HeroKit>(k.Kit);
                return (Path.GetFileNameWithoutExtension(k.Kit), kit != null && kit.Body != null ? kit.Clips.Length : -1);
            }).ToArray();
        }

        [MenuItem("LacKiem/Nhân vật 3D/Dựng lại bộ NPC, quái (ActorKit)")]
        static void Menu() => BuildAll(true);

        static void BuildAll(bool force)
        {
            var clips = Clips();
            bool any = false;
            foreach (var k in KITS) any |= Build(k, clips, force);
            if (any) AssetDatabase.SaveAssets();
        }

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

        static bool Build((string Kit, string Body, string Mesh, string Brows, string BrowTex, string Skin) k, List<AnimationClip> clips, bool force)
        {
            var body = AssetDatabase.LoadAssetAtPath<GameObject>(k.Body);
            if (body == null) return false;
            var partNames = HAIRS.Concat(new[] { k.Brows }).ToArray();
            var parts = partNames.Select(n => AssetDatabase.LoadAssetAtPath<GameObject>(Q + "Hair/" + n + ".fbx")).Where(x => x != null).ToArray();
            var skinDefs = new List<(string, string, string)> { (k.Mesh, k.Skin, "#ffffff"), ("Eyes", "T_Eye_Brown.png", "#ffffff"), (k.Brows, k.BrowTex, HAIR_TINT) };
            foreach (var h in HAIRS) skinDefs.Add((h, HAIR_TEX[h], HAIR_TINT));
            var skins = skinDefs
                .Select(s => new HeroKit.Skin { Renderer = s.Item1, Tex = AssetDatabase.LoadAssetAtPath<Texture2D>(Q + "Textures/" + s.Item2), Tint = Hex(s.Item3) })
                .Where(s => s.Tex != null).ToArray();
            string[] hide = { "Eyebrows" };

            var kit = AssetDatabase.LoadAssetAtPath<HeroKit>(k.Kit);
            bool fresh = kit == null;
            if (!fresh && !force && kit.Body == body && kit.Parts.SequenceEqual(parts) && kit.Hide.SequenceEqual(hide) && kit.Paint == k.Mesh
                && kit.Bun == "" && kit.Clips.SequenceEqual(clips) && kit.Skins.Length == skins.Length
                && kit.Skins.Zip(skins, (a, b) => a.Renderer == b.Renderer && a.Tex == b.Tex && a.Tint == b.Tint).All(x => x)) return false;
            if (fresh)
            {
                Folder(ROOT + "Resources"); Folder(ROOT + "Resources/Characters");
                kit = ScriptableObject.CreateInstance<HeroKit>();
            }
            kit.Body = body; kit.Parts = parts; kit.Hide = hide; kit.Paint = k.Mesh; kit.Bun = ""; kit.Skins = skins; kit.Clips = clips.ToArray();
            if (fresh) AssetDatabase.CreateAsset(kit, k.Kit); else EditorUtility.SetDirty(kit);
            Debug.Log($"[LacKiem] Đã dựng {Path.GetFileNameWithoutExtension(k.Kit)}: {parts.Length} mảnh, {clips.Count} clip.");
            return true;
        }

        static void Folder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            AssetDatabase.CreateFolder(Path.GetDirectoryName(path).Replace('\\', '/'), Path.GetFileName(path));
        }

        static Color Hex(string h) => ColorUtility.TryParseHtmlString(h, out var c) ? c : Color.white;
    }
}
