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
    /// Cây cỏ, đá CC0 dưới Assets/Game/Art/Nature (MegaKit, Ultimate: FBX; Terrain: OBJ + MTL).
    /// Đặt cài đặt nhập cho mọi model ở đó (không rig, không animation, không Read/Write, Bake Axis Conversion, theo đơn vị tệp)
    /// và dựng NatureKit (Resources/Nature/NatureKit.asset): mỗi model là các lưới, ma trận, texture và màu từng submesh.
    /// Kit dựng lại sau khi nhập model dưới thư mục này, hoặc bằng menu LacKiem/Cây cỏ 3D.
    /// </summary>
    public sealed class NatureImport : AssetPostprocessor
    {
        const string ROOT = "Assets/Game/Art/Nature/";
        const string KIT = ROOT + "Resources/Nature/NatureKit.asset";

        /// <summary>Thư mục, đuôi tệp, lọc tên. Terrain chỉ lấy núi, vách đá, đá, tàn tích (gói có hơn 300 mảnh địa hình)</summary>
        static readonly (string Dir, string Ext, Func<string, bool> Keep)[] SOURCES =
        {
            ("MegaKit", ".fbx", n => true),
            ("Ultimate", ".fbx", n => !n.StartsWith("Cactus") && !n.StartsWith("Palm") && !n.StartsWith("Corn") && !n.StartsWith("Wheat") && n != "Lilypad"),
            ("Terrain", ".obj", n => n.StartsWith("Mountain_") || n.StartsWith("Hilly_Prop_Ruins_Pillar_") || n.StartsWith("Shared_Prop_Boulder_")
                || n.StartsWith("Cliff_Prop_Rock_") || n.StartsWith("Hilly_Prop_Rock_") || n.StartsWith("Hilly_Prop_Tree_") || n.StartsWith("Hilly_Prop_Bush_")),
        };

        public override int GetPostprocessOrder() => 10;

        void OnPreprocessModel()
        {
            if (!assetPath.StartsWith(ROOT, StringComparison.Ordinal)) return;
            if (assetImporter is ModelImporter mi) Apply(mi);
        }

        /// <summary>Cài đặt nhập cho model cây cỏ; true khi có đổi</summary>
        static bool Apply(ModelImporter mi)
        {
            bool ch = false;
            void Set<T>(T now, T want, Action<T> set) { if (!EqualityComparer<T>.Default.Equals(now, want)) { set(want); ch = true; } }
            Set(mi.animationType, ModelImporterAnimationType.None, v => mi.animationType = v);
            Set(mi.avatarSetup, ModelImporterAvatarSetup.NoAvatar, v => mi.avatarSetup = v);
            Set(mi.importAnimation, false, v => mi.importAnimation = v);
            Set(mi.isReadable, false, v => mi.isReadable = v);
            Set(mi.bakeAxisConversion, true, v => mi.bakeAxisConversion = v);
            Set(mi.useFileScale, true, v => mi.useFileScale = v);
            Set(mi.globalScale, 1f, v => mi.globalScale = v);
            Set(mi.importCameras, false, v => mi.importCameras = v);
            Set(mi.importLights, false, v => mi.importLights = v);
            Set(mi.importBlendShapes, false, v => mi.importBlendShapes = v);
            Set(mi.importVisibility, false, v => mi.importVisibility = v);
            Set(mi.addCollider, false, v => mi.addCollider = v);
            Set(mi.generateSecondaryUV, false, v => mi.generateSecondaryUV = v);
            Set(mi.importNormals, ModelImporterNormals.Import, v => mi.importNormals = v);
            Set(mi.meshCompression, ModelImporterMeshCompression.Off, v => mi.meshCompression = v);
            // Giữ vật liệu trong model để kit đọc texture, màu; texture tìm theo tên trong thư mục Textures gần nhất
            Set(mi.materialImportMode, ModelImporterMaterialImportMode.ImportViaMaterialDescription, v => mi.materialImportMode = v);
            Set(mi.materialLocation, ModelImporterMaterialLocation.InPrefab, v => mi.materialLocation = v);
            Set(mi.materialSearch, ModelImporterMaterialSearch.RecursiveUp, v => mi.materialSearch = v);
            return ch;
        }

        static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom, bool didDomainReload)
        {
            if (Touches(imported) || Touches(deleted) || Touches(moved)) Schedule();
        }

        static bool Touches(string[] paths)
        {
            foreach (var p in paths)
                if (p.StartsWith(ROOT, StringComparison.Ordinal) && (p.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase) || p.EndsWith(".obj", StringComparison.OrdinalIgnoreCase))) return true;
            return false;
        }

        [InitializeOnLoadMethod]
        static void OnLoad()
        {
            // Lần đầu (chưa có kit) thì dựng sau khi Editor rảnh
            if (!File.Exists(KIT)) Schedule();
        }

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
            Build(false);
        }

        static void OnPlayMode(PlayModeStateChange s)
        {
            if (s != PlayModeStateChange.EnteredEditMode) return;
            EditorApplication.playModeStateChanged -= OnPlayMode;
            Schedule();
        }

        /// <summary>Cho BuildWeb: dựng kit đồng bộ (không qua delayCall, vì Unity chạy nền với -quit thoát trước khi delayCall chạy);
        /// trả số model trong kit, 0 khi không có kit</summary>
        internal static int BuildNow()
        {
            Build(false);
            var kit = AssetDatabase.LoadAssetAtPath<NatureKit>(KIT);
            return kit != null && kit.Models != null ? kit.Models.Count(m => m != null && m.Parts.Length > 0) : 0;
        }

        [MenuItem("LacKiem/Cây cỏ 3D/Dựng lại NatureKit")]
        static void MenuBuild() => Build(true);

        [MenuItem("LacKiem/Cây cỏ 3D/Nhập lại mọi model và dựng NatureKit")]
        static void MenuReimport()
        {
            int n = 0;
            AssetDatabase.StartAssetEditing();
            try
            {
                foreach (var path in ModelPaths(true))
                {
                    if (!(AssetImporter.GetAtPath(path) is ModelImporter mi)) continue;
                    Apply(mi);
                    mi.SaveAndReimport(); n++;
                }
            }
            finally { AssetDatabase.StopAssetEditing(); }
            Debug.Log($"[LacKiem] Đã nhập lại {n} model cây cỏ.");
            Build(true);
        }

        /// <summary>Đường dẫn model; all = mọi model dưới ROOT (để nhập lại), không thì chỉ model đưa vào kit</summary>
        static IEnumerable<string> ModelPaths(bool all)
        {
            // Kit chỉ mang model mà NatureTable dùng tới (gói web sát trần 25 MiB); nhập lại thì vẫn lấy mọi tệp
            var used = all ? null : NatureTable.UsedModels();
            foreach (var (dir, ext, keep) in SOURCES)
            {
                string d = ROOT + dir;
                if (!Directory.Exists(d)) continue;
                foreach (var f in Directory.GetFiles(d, "*" + ext).OrderBy(x => x, StringComparer.Ordinal))
                {
                    var stem = Path.GetFileNameWithoutExtension(f);
                    if (all || (keep(stem) && used.Contains(dir + "/" + stem))) yield return f.Replace('\\', '/');
                }
            }
        }

        static void Build(bool force)
        {
            var models = new List<NatureKit.Model>();
            var mtl = new Dictionary<string, Color>();
            int skipped = 0;
            foreach (var path in ModelPaths(false))
            {
                var go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (go == null) { skipped++; continue; }
                var pack = Path.GetFileName(Path.GetDirectoryName(path));
                if (path.EndsWith(".obj", StringComparison.OrdinalIgnoreCase)) ReadMtl(Path.GetDirectoryName(path), mtl);
                var m = Describe(go, pack + "/" + Path.GetFileNameWithoutExtension(path), mtl, Path.GetDirectoryName(path).Replace('\\', '/'));
                if (m != null) models.Add(m);
            }
            if (models.Count == 0) { if (force) Debug.LogWarning("[LacKiem] Chưa có model cây cỏ nào được nhập dưới " + ROOT); return; }

            var kit = AssetDatabase.LoadAssetAtPath<NatureKit>(KIT);
            bool fresh = kit == null;
            string before = fresh ? "" : EditorJsonUtility.ToJson(kit);
            if (fresh)
            {
                Folder(ROOT + "Resources"); Folder(ROOT + "Resources/Nature");
                kit = ScriptableObject.CreateInstance<NatureKit>();
            }
            kit.Models = models.ToArray();
            if (!fresh && !force && EditorJsonUtility.ToJson(kit) == before) return;
            if (fresh) AssetDatabase.CreateAsset(kit, KIT); else EditorUtility.SetDirty(kit);
            AssetDatabase.SaveAssets();
            var groups = string.Join(", ", models.GroupBy(x => x.Group).OrderBy(g => g.Key).Select(g => g.Key + " " + g.Count()));
            Debug.Log($"[LacKiem] Đã dựng NatureKit: {models.Count} model ({groups})" + (skipped > 0 ? $", {skipped} tệp chưa nhập xong" : "") + ".");
        }

        /// <summary>Đọc model: mỗi MeshFilter một phần, vật liệu từng submesh ra texture, màu, cắt alpha</summary>
        static NatureKit.Model Describe(GameObject go, string name, Dictionary<string, Color> mtl, string dir)
        {
            var root = go.transform;
            var parts = new List<NatureKit.Part>();
            var box = new Bounds(); bool has = false;
            foreach (var mf in go.GetComponentsInChildren<MeshFilter>(true))
            {
                var mesh = mf.sharedMesh;
                if (mesh == null) continue;
                var mr = mf.GetComponent<MeshRenderer>();
                var M = root.worldToLocalMatrix * mf.transform.localToWorldMatrix;
                var src = mr != null ? mr.sharedMaterials : new Material[0];
                var subs = new NatureKit.Sub[mesh.subMeshCount];
                for (int i = 0; i < subs.Length; i++) subs[i] = SubOf(i < src.Length ? src[i] : null, mtl, dir);
                parts.Add(new NatureKit.Part { Mesh = mesh, M = M, Subs = subs });
                var b = mesh.bounds;
                for (int c = 0; c < 8; c++)
                {
                    var p = M.MultiplyPoint3x4(new Vector3((c & 1) == 0 ? b.min.x : b.max.x, (c & 2) == 0 ? b.min.y : b.max.y, (c & 4) == 0 ? b.min.z : b.max.z));
                    if (!has) { box = new Bounds(p, Vector3.zero); has = true; } else box.Encapsulate(p);
                }
            }
            if (parts.Count == 0) return null;
            return new NatureKit.Model { Name = name, Group = GroupOf(name), Parts = parts.ToArray(), Box = box };
        }

        static NatureKit.Sub SubOf(Material m, Dictionary<string, Color> mtl, string dir)
        {
            var s = new NatureKit.Sub();
            if (m == null) return s;
            Texture2D tex = null;
            foreach (var prop in new[] { "_BaseMap", "_MainTex", "_BaseColorMap" })
                if (tex == null && m.HasProperty(prop)) tex = m.GetTexture(prop) as Texture2D;
            // Không gắn được texture lúc nhập thì tìm theo tên vật liệu trong thư mục Textures cạnh model
            if (tex == null)
                foreach (var cand in new[] { m.name + "_C", m.name, m.name + "_Diffuse" })
                {
                    tex = AssetDatabase.LoadAssetAtPath<Texture2D>(dir + "/Textures/" + cand + ".png");
                    if (tex != null) break;
                }
            s.Tex = tex;
            var col = m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor") : m.HasProperty("_Color") ? m.GetColor("_Color") : Color.white;
            // OBJ: màu Kd trong MTL đáng tin hơn màu nhập
            if (mtl.TryGetValue(m.name, out var kd)) col = kd;
            col.a = 1; s.Color = col;
            if (tex != null && AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(tex)) is TextureImporter ti) s.Cutout = ti.DoesSourceTextureHaveAlpha();
            return s;
        }

        static readonly HashSet<string> mtlRead = new HashSet<string>();

        /// <summary>Đọc mọi tệp .mtl trong thư mục: tên vật liệu → màu Kd</summary>
        static void ReadMtl(string dir, Dictionary<string, Color> mtl)
        {
            if (!mtlRead.Add(dir)) return;
            foreach (var f in Directory.GetFiles(dir, "*.mtl"))
            {
                string cur = null;
                foreach (var raw in File.ReadAllLines(f))
                {
                    var line = raw.Trim();
                    if (line.StartsWith("newmtl ", StringComparison.Ordinal)) cur = line.Substring(7).Trim();
                    else if (cur != null && line.StartsWith("Kd ", StringComparison.Ordinal))
                    {
                        var p = line.Substring(3).Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                        if (p.Length >= 3 && float.TryParse(p[0], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var r)
                            && float.TryParse(p[1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var g)
                            && float.TryParse(p[2], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var b))
                            // Kd của gói này đã là màu sRGB (0,1333 0,5451 0,1333 là xanh rừng 34 139 34)
                            mtl[cur] = new Color(r, g, b);
                    }
                }
            }
        }

        static string GroupOf(string name)
        {
            var n = name.Substring(name.IndexOf('/') + 1);
            if (n.StartsWith("Mountain")) return "mountain";
            if (n.StartsWith("Cliff")) return "cliff";
            if (n.Contains("Ruins")) return "ruin";
            if (n.Contains("Dead")) return "dead";
            if (n.StartsWith("Twisted")) return "twisted";
            if (n.Contains("Pine")) return "pine";
            if (n.Contains("Tree") || n.StartsWith("Willow")) return "tree";
            if (n.Contains("Bush") || n.StartsWith("Fern") || n.StartsWith("Plant")) return "bush";
            if (n.Contains("Rock") || n.Contains("Pebble") || n.Contains("Boulder")) return "rock";
            if (n.StartsWith("Grass") || n.StartsWith("Clover")) return "grass";
            if (n.StartsWith("Flower") || n.StartsWith("Petal")) return "flower";
            if (n.StartsWith("Mushroom")) return "mushroom";
            return "other";
        }

        static void Folder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            AssetDatabase.CreateFolder(Path.GetDirectoryName(path).Replace('\\', '/'), Path.GetFileName(path));
        }
    }
}
