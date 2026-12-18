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
    /// Nhập thú Quaternius (Assets/Game/Art/Characters/Quaternius/Animals/*.fbx) cho quái thú 3D (Beast3D, Crowd3D) và dựng BeastKit:
    /// - Model: Bake Axis Conversion, Rig Generic (không Humanoid), avatar tạo từ chính model, Read/Write bật (tô màu đỉnh, đặt nanh theo xương đầu).
    /// - Clip: bỏ tiền tố "...Armature|"; tên có idle, walk, run, gallop, trot, jog, swim, fly, crawl thì Loop Time.
    /// - BeastKit (Resources/Characters/BeastKit.asset): mỗi tệp một mục (tên tệp, model, mọi clip). Beast3D chọn clip theo từ khóa.
    /// Cài đặt đặt trong OnPreprocess* và ghi lại vào .meta bằng Ensure (sau biên dịch, sau khi nhập FBX ở đây, hoặc menu).
    /// CharacterImport bỏ qua thư mục này.
    /// </summary>
    public sealed class AnimalImport : AssetPostprocessor
    {
        public const string DIR = "Assets/Game/Art/Characters/Quaternius/Animals/";
        const string KIT = "Assets/Game/Art/Characters/Resources/Characters/BeastKit.asset";
        static readonly string[] LOOP = { "idle", "walk", "run", "gallop", "trot", "jog", "swim", "fly", "crawl" };

        public override uint GetVersion() => 1;

        static bool Is(string p) => p != null && p.StartsWith(DIR, StringComparison.Ordinal) && p.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase);

        void OnPreprocessModel()
        {
            if (Is(assetPath) && assetImporter is ModelImporter mi) Apply(mi);
        }

        void OnPreprocessAnimation()
        {
            if (Is(assetPath) && assetImporter is ModelImporter mi) ApplyClips(mi);
        }

        /// <summary>Cài đặt Model và Rig; trả true nếu có gì đổi</summary>
        static bool Apply(ModelImporter mi)
        {
            bool ch = false;
            void Set<T>(T cur, T want, Action<T> set) { if (!EqualityComparer<T>.Default.Equals(cur, want)) { set(want); ch = true; } }
            Set(mi.bakeAxisConversion, true, v => mi.bakeAxisConversion = v);
            Set(mi.animationType, ModelImporterAnimationType.Generic, v => mi.animationType = v);
            Set(mi.avatarSetup, ModelImporterAvatarSetup.CreateFromThisModel, v => mi.avatarSetup = v);
            Set(mi.importAnimation, true, v => mi.importAnimation = v);
            Set(mi.isReadable, true, v => mi.isReadable = v);
            return ch;
        }

        static string ClipName(string n)
        {
            int bar = n.LastIndexOf('|');
            return bar >= 0 ? n.Substring(bar + 1) : n;
        }

        /// <summary>Tên và Loop Time của mọi clip; trả true nếu có gì đổi</summary>
        static bool ApplyClips(ModelImporter mi)
        {
            var def = mi.defaultClipAnimations;
            if (def == null || def.Length == 0) return false;
            var want = new ModelImporterClipAnimation[def.Length];
            for (int i = 0; i < def.Length; i++)
            {
                var c = def[i];
                c.name = ClipName(string.IsNullOrEmpty(c.takeName) ? c.name : c.takeName);
                var low = c.name.ToLowerInvariant();
                c.loopTime = LOOP.Any(k => low.Contains(k)) && !low.Contains("jump");
                want[i] = c;
            }
            var cur = mi.clipAnimations;
            if (cur != null && cur.Length == want.Length
                && cur.Zip(want, (a, b) => a.name == b.name && a.takeName == b.takeName && a.loopTime == b.loopTime
                    && a.firstFrame == b.firstFrame && a.lastFrame == b.lastFrame).All(x => x)) return false;
            mi.clipAnimations = want;
            return true;
        }

        /* ---------- Chạy sau biên dịch và sau khi nhập ---------- */

        static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom, bool didDomainReload)
        {
            if (imported.Any(Is) || deleted.Any(Is) || moved.Any(Is) || movedFrom.Any(Is)) Schedule();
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
            Ensure();
            BuildKit(false);
        }

        static void OnPlayMode(PlayModeStateChange s)
        {
            if (s != PlayModeStateChange.EnteredEditMode) return;
            EditorApplication.playModeStateChanged -= OnPlayMode;
            Schedule();
        }

        /// <summary>Cho BuildWeb: nhập, dựng kit đồng bộ (không qua delayCall); trả số thú trong kit, 0 khi không có kit</summary>
        internal static int BuildNow()
        {
            Ensure();
            BuildKit(false);
            var kit = AssetDatabase.LoadAssetAtPath<BeastKit>(KIT);
            return kit != null && kit.Animals != null ? kit.Animals.Count(a => a != null && a.Model != null) : 0;
        }

        [MenuItem("LacKiem/Nhân vật 3D/Nhập lại thú và dựng BeastKit")]
        static void Menu()
        {
            Ensure();
            BuildKit(true);
        }

        static IEnumerable<string> Files()
        {
            if (!AssetDatabase.IsValidFolder(DIR.TrimEnd('/'))) return Enumerable.Empty<string>();
            return AssetDatabase.FindAssets("t:Model", new[] { DIR.TrimEnd('/') }).Select(AssetDatabase.GUIDToAssetPath).Where(Is)
                .Distinct().OrderBy(p => p, StringComparer.Ordinal);
        }

        /// <summary>Ghi cài đặt vào .meta và nhập lại những FBX chưa đúng cài đặt</summary>
        static void Ensure()
        {
            foreach (var path in Files())
            {
                if (!(AssetImporter.GetAtPath(path) is ModelImporter mi)) continue;
                bool ch = Apply(mi);
                ch |= ApplyClips(mi);
                if (ch) mi.SaveAndReimport();
            }
        }

        /* ---------- BeastKit ---------- */

        static void BuildKit(bool force)
        {
            var list = new List<BeastKit.Entry>();
            foreach (var path in Files())
            {
                var model = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (model == null) continue;
                var clips = AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>()
                    .Where(c => !c.name.StartsWith("__preview__", StringComparison.Ordinal)).OrderBy(c => c.name, StringComparer.Ordinal).ToArray();
                list.Add(new BeastKit.Entry { Name = Path.GetFileNameWithoutExtension(path), Model = model, Clips = clips });
            }
            if (list.Count == 0) return;

            var kit = AssetDatabase.LoadAssetAtPath<BeastKit>(KIT);
            bool fresh = kit == null;
            if (!fresh && !force && kit.Animals.Length == list.Count
                && kit.Animals.Zip(list, (a, b) => a != null && a.Name == b.Name && a.Model == b.Model && a.Clips.SequenceEqual(b.Clips)).All(x => x)) return;
            if (fresh)
            {
                Folder("Assets/Game/Art/Characters/Resources"); Folder("Assets/Game/Art/Characters/Resources/Characters");
                kit = ScriptableObject.CreateInstance<BeastKit>();
            }
            kit.Animals = list.ToArray();
            if (fresh) AssetDatabase.CreateAsset(kit, KIT); else EditorUtility.SetDirty(kit);
            AssetDatabase.SaveAssets();
            Debug.Log("[LacKiem] Đã dựng BeastKit: " + string.Join("; ", list.Select(e => e.Name + " (" + string.Join(", ", e.Clips.Select(c => c.name)) + ")")));
        }

        static void Folder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            AssetDatabase.CreateFolder(Path.GetDirectoryName(path).Replace('\\', '/'), Path.GetFileName(path));
        }
    }
}
