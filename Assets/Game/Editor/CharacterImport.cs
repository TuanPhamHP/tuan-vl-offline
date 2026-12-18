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
    /// Tự đặt cài đặt nhập cho mọi FBX dưới Assets/Game/Art/Characters/ và dựng HeroKit cho Hero3D, để chủ dự án không phải bấm gì
    /// trong Inspector (theo hướng dẫn nhập của Quaternius cho Unity):
    /// - Model: Bake Axis Conversion.
    /// - Thân (Quaternius/Base, hero/hero.fbx) và động tác (thư mục Anims): Rig Humanoid, Avatar Create From This Model, tự ánh xạ xương.
    ///   Lưới thân bật Read/Write để Hero3D tô áo tạm theo xương.
    /// - Mảnh ghép (thư mục Hair: tóc, lông mày): Generic, không avatar, không động tác. Mảnh skin vào cùng bộ xương 65 xương với thân,
    ///   Hero3D gán lại xương theo tên vào bộ xương thân (xương đầu của tệp tóc thấp hơn thân 5 cm, gán theo tên thì tóc tự lên đúng đầu).
    /// - Clip: bỏ tiền tố "Armature|"; clip Mixamo (take "mixamo.com") lấy tên tệp; tên kết thúc _Loop hoặc _Idle thì Loop Time;
    ///   xoay, độ cao, vị trí ngang của gốc bake vào tư thế theo gốc ban đầu (clip không có root motion, Hero3D không dùng root motion).
    /// Cài đặt đặt trong OnPreprocess* (lần nhập đầu đúng ngay) và ghi lại vào .meta bằng Ensure, chạy sau mỗi lần biên dịch và sau mỗi
    /// lần nhập FBX ở đây. Sau đó dựng lại Resources/Characters/HeroKit.asset nếu nội dung đổi.
    /// </summary>
    public sealed class CharacterImport : AssetPostprocessor
    {
        const string ROOT = "Assets/Game/Art/Characters/";
        const string Q = ROOT + "Quaternius/";
        /// <summary>Model riêng (TRELLIS, gắn xương ở Mixamo; docs/thiet-ke/giao-dien/m1-mixamo.md). Có tệp này thì thay bộ Quaternius</summary>
        const string OWN = ROOT + "hero/hero.fbx";
        /// <summary>Hero3D nạp bằng Resources.Load(HeroKit.PATH)</summary>
        const string KIT = ROOT + "Resources/Characters/HeroKit.asset";
        /// <summary>Thư mục động tác; trùng tên clip thì thư mục đứng trước thắng</summary>
        static readonly string[] ANIMS = { ROOT + "hero/Anims", Q + "Anims" };

        /// <summary>Bộ Quaternius tạm: thân nam, tóc dài (bộ tóc không có búi cao, Hero3D thêm búi tạm), lông mày, da sáng</summary>
        const string Q_BODY = Q + "Base/Superhero_Male_FullBody.fbx";
        static readonly string[] Q_PARTS = { Q + "Hair/Hair_Long.fbx", Q + "Hair/Eyebrows_Regular.fbx" };
        /// <summary>Renderer → texture màu, màu nhân (tóc Quaternius là texture xám, cần nhuộm)</summary>
        static readonly (string Renderer, string Tex, string Tint)[] Q_SKINS =
        {
            ("SuperHero_Male", Q + "Textures/T_Superhero_Male_Ligh.png", "#ffffff"),
            ("Eyes", Q + "Textures/T_Eye_Brown.png", "#ffffff"),
            ("Hair_Long", Q + "Textures/T_Hair_2_BaseColor.png", "#2e2724"),
            ("Eyebrows_Regular", Q + "Textures/T_Hair_1_BaseColor.png", "#2e2724"),
        };

        public override uint GetVersion() => 1;

        enum Kind { None, Body, Part, Anim }

        static Kind KindOf(string path)
        {
            if (path == null || !path.StartsWith(ROOT, StringComparison.Ordinal) || !path.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase)) return Kind.None;
            // Thú (Generic) do AnimalImport lo
            if (path.StartsWith(AnimalImport.DIR, StringComparison.Ordinal)) return Kind.None;
            if (path.Contains("/Anims/")) return Kind.Anim;
            if (path.Contains("/Hair/")) return Kind.Part;
            return Kind.Body;
        }

        /* ---------- Cài đặt nhập ---------- */

        void OnPreprocessModel()
        {
            var k = KindOf(assetPath);
            if (k != Kind.None && assetImporter is ModelImporter mi) Apply(mi, k);
        }

        void OnPreprocessAnimation()
        {
            if (KindOf(assetPath) == Kind.Anim && assetImporter is ModelImporter mi) ApplyClips(mi, assetPath);
        }

        /// <summary>Đặt cài đặt Model và Rig; trả true nếu có gì đổi</summary>
        static bool Apply(ModelImporter mi, Kind k)
        {
            bool ch = false;
            void Set<T>(T cur, T want, Action<T> set) { if (!EqualityComparer<T>.Default.Equals(cur, want)) { set(want); ch = true; } }
            Set(mi.bakeAxisConversion, true, v => mi.bakeAxisConversion = v);
            if (k == Kind.Part)
            {
                Set(mi.animationType, ModelImporterAnimationType.Generic, v => mi.animationType = v);
                Set(mi.avatarSetup, ModelImporterAvatarSetup.NoAvatar, v => mi.avatarSetup = v);
                Set(mi.importAnimation, false, v => mi.importAnimation = v);
            }
            else
            {
                Set(mi.animationType, ModelImporterAnimationType.Human, v => mi.animationType = v);
                Set(mi.avatarSetup, ModelImporterAvatarSetup.CreateFromThisModel, v => mi.avatarSetup = v);
                Set(mi.autoGenerateAvatarMappingIfUnspecified, true, v => mi.autoGenerateAvatarMappingIfUnspecified = v);
                Set(mi.importAnimation, k == Kind.Anim, v => mi.importAnimation = v);
            }
            if (k == Kind.Body) Set(mi.isReadable, true, v => mi.isReadable = v);
            return ch;
        }

        /// <summary>Đặt tên, Loop Time và bake gốc cho mọi clip của tệp động tác; trả true nếu có gì đổi</summary>
        static bool ApplyClips(ModelImporter mi, string path)
        {
            var def = mi.defaultClipAnimations;
            if (def == null || def.Length == 0) return false;
            string file = Path.GetFileNameWithoutExtension(path);
            var want = new ModelImporterClipAnimation[def.Length];
            for (int i = 0; i < def.Length; i++)
            {
                var c = def[i];
                string n = string.IsNullOrEmpty(c.takeName) ? c.name : c.takeName;
                int bar = n.LastIndexOf('|'); if (bar >= 0) n = n.Substring(bar + 1);
                if (n == "mixamo.com" || (def.Length == 1 && path.StartsWith(ROOT + "hero/", StringComparison.Ordinal))) n = file;
                c.name = n;
                c.loopTime = n.EndsWith("_Loop", StringComparison.Ordinal) || n.EndsWith("_Idle", StringComparison.Ordinal);
                c.lockRootRotation = true; c.keepOriginalOrientation = true;
                c.lockRootHeightY = true; c.keepOriginalPositionY = true;
                c.lockRootPositionXZ = true; c.keepOriginalPositionXZ = true;
                want[i] = c;
            }
            var cur = mi.clipAnimations;
            if (cur != null && cur.Length == want.Length && cur.Zip(want, SameClip).All(x => x)) return false;
            mi.clipAnimations = want;
            return true;
        }

        static bool SameClip(ModelImporterClipAnimation a, ModelImporterClipAnimation b) =>
            a.name == b.name && a.takeName == b.takeName && a.loopTime == b.loopTime && a.firstFrame == b.firstFrame && a.lastFrame == b.lastFrame
            && a.lockRootRotation == b.lockRootRotation && a.keepOriginalOrientation == b.keepOriginalOrientation
            && a.lockRootHeightY == b.lockRootHeightY && a.keepOriginalPositionY == b.keepOriginalPositionY
            && a.lockRootPositionXZ == b.lockRootPositionXZ && a.keepOriginalPositionXZ == b.keepOriginalPositionXZ;

        /* ---------- Chạy sau biên dịch và sau khi nhập ---------- */

        static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom, bool didDomainReload)
        {
            if (Touches(imported) || Touches(deleted) || Touches(moved) || Touches(movedFrom)) Schedule();
        }

        static bool Touches(string[] paths)
        {
            foreach (var p in paths) if (KindOf(p) != Kind.None) return true;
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
                // Không nhập lại giữa Play Mode; làm khi quay về Edit Mode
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

        /// <summary>Cho BuildWeb: nhập, dựng kit đồng bộ (không qua delayCall); trả số clip, -1 khi kit không có thân</summary>
        internal static int BuildNow()
        {
            Ensure();
            BuildKit(false);
            var kit = AssetDatabase.LoadAssetAtPath<HeroKit>(KIT);
            return kit != null && kit.Body != null ? kit.Clips.Length : -1;
        }

        [MenuItem("LacKiem/Nhân vật 3D/Nhập lại và dựng HeroKit")]
        static void Menu()
        {
            Ensure();
            BuildKit(true);
        }

        /// <summary>Ghi cài đặt vào .meta và nhập lại những FBX chưa đúng cài đặt</summary>
        static void Ensure()
        {
            foreach (var guid in AssetDatabase.FindAssets("t:Model", new[] { ROOT.TrimEnd('/') }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid); var k = KindOf(path);
                if (k == Kind.None || !(AssetImporter.GetAtPath(path) is ModelImporter mi)) continue;
                bool ch = Apply(mi, k);
                if (k == Kind.Anim) ch |= ApplyClips(mi, path);
                if (ch) mi.SaveAndReimport();
            }
        }

        /* ---------- HeroKit ---------- */

        static void BuildKit(bool force)
        {
            bool own = AssetDatabase.LoadAssetAtPath<GameObject>(OWN) != null;
            var body = AssetDatabase.LoadAssetAtPath<GameObject>(own ? OWN : Q_BODY);
            if (body == null) return;
            var parts = own ? new GameObject[0] : Q_PARTS.Select(p => AssetDatabase.LoadAssetAtPath<GameObject>(p)).Where(x => x != null).ToArray();
            var skins = own ? new HeroKit.Skin[0] : Q_SKINS
                .Select(s => new HeroKit.Skin { Renderer = s.Renderer, Tex = AssetDatabase.LoadAssetAtPath<Texture2D>(s.Tex), Tint = Hex(s.Tint) })
                .Where(s => s.Tex != null).ToArray();
            var clips = new List<AnimationClip>(); var names = new HashSet<string>();
            foreach (var dir in ANIMS)
            {
                if (!AssetDatabase.IsValidFolder(dir)) continue;
                var paths = AssetDatabase.FindAssets("t:Model", new[] { dir }).Select(g => AssetDatabase.GUIDToAssetPath(g)).OrderBy(p => p, StringComparer.Ordinal);
                foreach (var p in paths)
                    foreach (var o in AssetDatabase.LoadAllAssetsAtPath(p))
                        if (o is AnimationClip c && !c.name.StartsWith("__preview__", StringComparison.Ordinal) && names.Add(c.name)) clips.Add(c);
            }
            string[] hide = own ? new string[0] : new[] { "Eyebrows" };
            string paint = own ? "" : "SuperHero_Male", bun = own ? "" : "Hair_Long";

            var kit = AssetDatabase.LoadAssetAtPath<HeroKit>(KIT);
            bool fresh = kit == null;
            if (!fresh && !force && kit.Body == body && kit.Parts.SequenceEqual(parts) && kit.Hide.SequenceEqual(hide) && kit.Paint == paint
                && kit.Bun == bun && kit.Clips.SequenceEqual(clips) && kit.Skins.Length == skins.Length
                && kit.Skins.Zip(skins, (a, b) => a.Renderer == b.Renderer && a.Tex == b.Tex && a.Tint == b.Tint).All(x => x)) return;
            if (fresh)
            {
                Folder(ROOT + "Resources"); Folder(ROOT + "Resources/Characters");
                kit = ScriptableObject.CreateInstance<HeroKit>();
            }
            kit.Body = body; kit.Parts = parts; kit.Hide = hide; kit.Paint = paint; kit.Bun = bun; kit.Skins = skins; kit.Clips = clips.ToArray();
            if (fresh) AssetDatabase.CreateAsset(kit, KIT); else EditorUtility.SetDirty(kit);
            AssetDatabase.SaveAssets();
            var an = body.GetComponentInChildren<Animator>(); var avatar = an != null ? an.avatar : null;
            Debug.Log($"[LacKiem] Đã dựng HeroKit: {(own ? "model riêng hero.fbx" : "thân Quaternius")}, {clips.Count} clip"
                + (avatar != null && avatar.isHuman ? "." : ". Cảnh báo: thân chưa có avatar Humanoid hợp lệ, xem Rig của " + AssetDatabase.GetAssetPath(body)));
        }

        static void Folder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            AssetDatabase.CreateFolder(Path.GetDirectoryName(path).Replace('\\', '/'), Path.GetFileName(path));
        }

        static Color Hex(string h) => ColorUtility.TryParseHtmlString(h, out var c) ? c : Color.white;
    }
}
