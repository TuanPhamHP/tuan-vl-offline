using System;
using System.Collections.Generic;
using System.IO;
using LacKiem.Jx2;
using LacKiem.Runtime;
using UnityEditor;
using UnityEngine;
using N = System.Numerics;

namespace LacKiem.EditorTools
{
    /// <summary>
    /// Nhân vật chính lấy từ client JX2 offline (chủ dự án 21/12/2026): thân nam tiêu chuẩn ghép ba mảnh đầu, thân, chân của bộ đồ 000,
    /// động tác đọc từ tệp ani gốc rồi nướng thành clip Humanoid, để Humanoid3D, GearVisual và bảng CLIPS của Hero3D dùng như mọi kit khác.
    /// Dữ liệu gốc nằm ngoài repo (thư mục các gói .pak đã bung, mặc định ~/personal/jx2-assets/raw, đổi bằng EditorPrefs "lk-jx2-root").
    /// Kết quả ghi vào Assets/Game/Art/Jx2/ và Resources/Characters/HeroKit_Jx2_Nam.asset; cả hai không đưa lên git (tài nguyên của
    /// Kingsoft/VNG). Chạy bằng menu LacKiem/JX2/Nhập nhân vật nam; máy không có dữ liệu gốc thì không có kit và game dùng model cũ.
    /// </summary>
    public static class Jx2HeroImport
    {
        const string DIR = "\\image\\player\\";
        const string RES = "Assets/Game/Art/Characters/Resources/Characters/";
        /// <summary>Một dáng người: khóa (Jx2Anims.BODIES), thư mục động tác gốc, ba mảnh bộ đồ 000, hậu tố tên kit</summary>
        static readonly (string Key, string AniDir, string[] Parts, string Suffix)[] BODY_LIST =
        {
            ("nam_std", "MA_STD", new[] { "m2_hd_mod001", "m2_bd_mod001", "m2_le_mod001" }, "Nam"),
            ("nu_sex", "FM_SEX", new[] { "f2_hd_mod033", "f2_bd_mod017", "f2_le_mod017" }, "Nu"),
        };
        // Dáng đang nhập (Run đặt trước khi làm)
        static string OUT, KIT, ANI_DIR, BODY, WARDROBE_ASSET;
        static string[] PARTS;
        /// <summary>Đơn vị gốc là cm</summary>
        const float UNIT = 0.01f;

        /// <summary>Tên clip (theo bảng CLIPS của Hero3D), tên động tác trong tệp ani, tên đó dạng hex GBK (khóa tra, Jx2.AniKey), có lặp không</summary>
        static readonly (string Clip, string Ani, string Key, bool Loop)[] ANIS =
        {
            ("Idle_Loop", "空手普通站立", "bfd5cad6c6d5cda8d5bec1a2", true),
            ("Sword_Idle", "空手战斗站立", "bfd5cad6d5bdb6b7d5bec1a2", true),
            ("Idle_Talking_Loop", "空手普通站立", "bfd5cad6c6d5cda8d5bec1a2", true),
            ("Walk_Loop", "空手行走", "bfd5cad6d0d0d7df", true),
            ("Jog_Fwd_Loop", "空手奔跑", "bfd5cad6b1bcc5dc", true),
            ("Sprint_Loop", "空手奔跑", "bfd5cad6b1bcc5dc", true),
            ("Sword_Attack", "空手攻击02", "bfd5cad6b9a5bbf73032", false),
            ("Punch_Jab", "空手攻击00", "bfd5cad6b9a5bbf73030", false),
            ("Punch_Cross", "空手攻击01", "bfd5cad6b9a5bbf73031", false),
            ("Spell_Simple_Enter", "特效开启_空手", "ccd8d0a7bfaac6f45fbfd5cad6", false),
            ("Spell_Simple_Idle_Loop", "七宝神照心法", "c6dfb1a6c9f1d5d5d0c4b7a8", true),
            ("Spell_Simple_Shoot", "空手暴击", "bfd5cad6b1a9bbf7", false),
            ("Hit_Chest", "空手被击", "bfd5cad6b1bbbbf7", false),
            ("Hit_Head", "被击01", "b1bbbbf73031", false),
            ("Death01", "死亡", "cbc0cdf6", false),
            ("PickUp_Table", "鞠躬", "becfb9aa", false),
            ("JX_La_Han", "罗汉拳", "c2debabac8ad", false),
            ("JX_Ca_Diep", "迦叶腿", "e5c8d2b6cdc8", false),
            ("JX_Van_Thu", "文殊出云腿", "cec4cae2b3f6d4c6cdc8", false),
            ("JX_Vo_Anh", "无影脚", "ceded3b0bdc5", false),
            ("JX_Dai_Tu_Di", "大须弥掌", "b4f3d0ebc3d6d5c6", false),
            ("JX_Nhu_Lai", "如来神掌_动作组合1发掌", "c8e7c0b4c9f1d5c65fb6afd7f7d7e9bacf31b7a2d5c6", false),
            ("JX_Vi_Da", "通臂拳01", "cda8b1dbc8ad3031", false),
            ("JX_Long_Trao", "少林龙爪手", "c9d9c1d6c1fad7a6cad6", false),
        };

        /// <summary>Xương Humanoid và tên xương Biped tương ứng</summary>
        static readonly (string Human, string Bone)[] HUMAN =
        {
            ("Hips", "Bip01 Pelvis"), ("Spine", "Bip01 Spine"), ("Chest", "Bip01 Spine1"), ("UpperChest", "Bip01 Spine2"),
            ("Neck", "Bip01 Neck"), ("Head", "Bip01 Head"),
            ("LeftShoulder", "Bip01 L Clavicle"), ("LeftUpperArm", "Bip01 L UpperArm"), ("LeftLowerArm", "Bip01 L Forearm"), ("LeftHand", "Bip01 L Hand"),
            ("RightShoulder", "Bip01 R Clavicle"), ("RightUpperArm", "Bip01 R UpperArm"), ("RightLowerArm", "Bip01 R Forearm"), ("RightHand", "Bip01 R Hand"),
            ("LeftUpperLeg", "Bip01 L Thigh"), ("LeftLowerLeg", "Bip01 L Calf"), ("LeftFoot", "Bip01 L Foot"), ("LeftToes", "Bip01 L Toe0"),
            ("RightUpperLeg", "Bip01 R Thigh"), ("RightLowerLeg", "Bip01 R Calf"), ("RightFoot", "Bip01 R Foot"), ("RightToes", "Bip01 R Toe0"),
        };

        public static string Root => EditorPrefs.GetString("lk-jx2-root", Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "personal/jx2-assets/raw"));

        // Model gốc quay mặt về -Z; quay nửa vòng quanh trục đứng để mặt về +Z như mọi model khác trong game
        /// <summary>Ma trận gốc đầy đủ (có tỉ lệ) và bản cứng của từng xương ở tư thế gốc, đơn vị gốc, vector hàng</summary>
        static Dictionary<string, N.Matrix4x4> full, rigid;
        static List<string> boneOrder;

        static Vector3 V(N.Vector3 v) => new Vector3(-v.X, v.Y, -v.Z);
        static Quaternion Q(N.Quaternion q) => new Quaternion(0, 1, 0, 0) * new Quaternion(q.X, q.Y, q.Z, q.W);

        [MenuItem("LacKiem/JX2/Nhập nhân vật nam")]
        public static void Import()
        {
            if (!Directory.Exists(Root)) { Debug.LogWarning("[JX2] Không thấy dữ liệu gốc ở " + Root); return; }
            try
            {
                foreach (var b in BODY_LIST)
                {
                    BODY = b.Key; ANI_DIR = b.AniDir; PARTS = b.Parts;
                    Use(b);
                    Run();
                }
            }
            catch (Exception e) { Debug.LogError("[JX2] Nhập nhân vật lỗi: " + e); }
            finally { EditorUtility.ClearProgressBar(); }
        }

        static void Use((string Key, string AniDir, string[] Parts, string Suffix) b)
        {
            BODY = b.Key; ANI_DIR = b.AniDir; PARTS = b.Parts;
            OUT = "Assets/Game/Art/Jx2/" + b.Key + "/"; KIT = RES + "HeroKit_Jx2_" + b.Suffix + ".asset"; WARDROBE_ASSET = Jx2Closet.AssetOf(b.Key);
            // Tủ đồ kiểu cũ nằm trong Resources (kéo cả lưới, texture vào tệp data chính của bản web): bỏ
            string old = RES + "Jx2Wardrobe_" + b.Suffix + ".asset";
            if (File.Exists(old)) AssetDatabase.DeleteAsset(old);
        }

        /// <summary>
        /// Chỉ dựng lại tủ đồ (mão, áo, hạ y, vũ khí theo Jx2Data/wardrobe.tsv do Tools/Jx2Gen/gen_items.py sinh), không nướng lại động
        /// tác; cần đã chạy "Nhập nhân vật nam" một lần. Kit trong Resources bỏ trỏ tới tủ đồ, game nạp tủ đồ qua Jx2Closet.
        /// </summary>
        [MenuItem("LacKiem/JX2/Nhập tủ đồ")]
        public static void ImportWardrobe()
        {
            if (!Directory.Exists(Root)) { Debug.LogWarning("[JX2] Không thấy dữ liệu gốc ở " + Root); return; }
            try
            {
                armCache.Clear();
                foreach (var b in BODY_LIST)
                {
                    Use(b);
                    var store = new Jx2Store(Root);
                    var go = Skeleton(store, out _, out _, out _);
                    UnityEngine.Object.DestroyImmediate(go);
                    BuildWardrobe(store);
                    var kit = AssetDatabase.LoadAssetAtPath<HeroKit>(KIT);
                    if (kit != null) { kit.Wardrobe = null; EditorUtility.SetDirty(kit); }
                }
                AssetDatabase.SaveAssets();
            }
            catch (Exception e) { Debug.LogError("[JX2] Nhập tủ đồ lỗi: " + e); }
            finally { EditorUtility.ClearProgressBar(); }
        }

        /// <summary>
        /// Dựng tủ mảnh ngoại trang (docs/thiet-ke/thoi-trang.md mục 10, 15): dòng coat của Jx2Data/wardrobe.tsv, mỗi dáng hai tủ
        /// Jx2Closet.AssetTtOf(dáng, phần) ở thư mục tt/ của dáng (lưới, texture riêng để gói ngoại trang đứng một mình). Cần đã chạy "Nhập nhân vật
        /// nam" một lần. Chạy nền được: -executeMethod LacKiem.EditorTools.Jx2HeroImport.ImportCoat -quit
        /// </summary>
        [MenuItem("LacKiem/JX2/Nhập tủ ngoại trang")]
        public static void ImportCoat()
        {
            if (!Directory.Exists(Root)) { Debug.LogWarning("[JX2] Không thấy dữ liệu gốc ở " + Root); return; }
            try
            {
                foreach (var b in BODY_LIST)
                {
                    Use(b);
                    var store = new Jx2Store(Root);
                    var go = Skeleton(store, out _, out _, out _);
                    UnityEngine.Object.DestroyImmediate(go);
                    BuildWardrobe(store, true);
                }
                AssetDatabase.SaveAssets();
            }
            catch (Exception e) { Debug.LogError("[JX2] Nhập tủ ngoại trang lỗi: " + e); }
            finally { EditorUtility.ClearProgressBar(); }
        }

        /// <summary>
        /// Khung xương gộp của ba mảnh bộ đồ 000: đặt full, rigid, boneOrder (thứ tự xương chung của mọi lưới) và trả GameObject gốc có
        /// cây xương ở tư thế gốc
        /// </summary>
        static GameObject Skeleton(Jx2Store store, out List<KMesh> meshes, out Dictionary<string, Transform> bones, out Dictionary<string, (Vector3 P, Quaternion R)> bind)
        {
            meshes = new List<KMesh>();
            bind = new Dictionary<string, (Vector3 P, Quaternion R)>();
            var parent = new Dictionary<string, string>();
            // Mỗi mảnh liệt kê đủ 50 xương nhưng ma trận gốc chỉ đáng tin ở xương mảnh đó có đỉnh bám; lấy tư thế gốc của từng xương từ
            // mảnh có nhiều đỉnh bám nhất (lấy từ mảnh đầu làm ống chân, bàn chân lệch chỗ: mất chân)
            var bound = new Dictionary<string, int>();
            full = new Dictionary<string, N.Matrix4x4>(); rigid = new Dictionary<string, N.Matrix4x4>();
            foreach (string part in PARTS)
            {
                byte[] d = store.Read(DIR + part + ".mesh") ?? throw new FileNotFoundException(part + ".mesh");
                var m = Jx2.Jx2.Mesh(d);
                meshes.Add(m);
                foreach (var b in m.Bones)
                {
                    if (bound.TryGetValue(b.Name, out int had) && had >= b.Index.Length) continue;
                    if (!N.Matrix4x4.Invert(b.Offset, out var w)) continue;
                    Jx2.Jx2.Rigid(w, out var p, out var r, out _, out _);
                    bind[b.Name] = (V(p) * UNIT, Q(r)); parent[b.Name] = b.Parent; bound[b.Name] = b.Index.Length;
                    full[b.Name] = w; rigid[b.Name] = N.Matrix4x4.CreateFromQuaternion(r) * N.Matrix4x4.CreateTranslation(p);
                }
            }
            // Biped để đùi dưới Spine; Humanoid cần đùi là con cháu trực tiếp của hông, nên treo đùi vào Pelvis (động tác nướng từ ma trận thế giới)
            foreach (string leg in new[] { "Bip01 L Thigh", "Bip01 R Thigh" }) if (parent.ContainsKey(leg)) parent[leg] = "Bip01 Pelvis";

            var go = new GameObject("jx2_" + BODY);
            bones = new Dictionary<string, Transform>();
            foreach (string n in bind.Keys) bones[n] = new GameObject(n).transform;
            foreach (var kv in bones)
            {
                kv.Value.SetParent(parent.TryGetValue(kv.Key, out string pn) && bones.TryGetValue(pn, out var pt) ? pt : go.transform, false);
            }
            foreach (string n in Ordered(bones, go.transform)) bones[n].SetPositionAndRotation(bind[n].P, bind[n].R);
            boneOrder = Ordered(bones, go.transform);
            return go;
        }

        static void Run()
        {
            EditorUtility.DisplayProgressBar("JX2", "Đọc danh mục tệp", 0.05f);
            var store = new Jx2Store(Root);
            Directory.CreateDirectory(OUT);
            armCache.Clear();
            var go = Skeleton(store, out var meshes, out var bones, out var bind);
            string[] slotGo = { Jx2Wardrobe.HEAD, Jx2Wardrobe.BODY, Jx2Wardrobe.LEG };
            for (int i = 0; i < PARTS.Length; i++)
            {
                EditorUtility.DisplayProgressBar("JX2", "Dựng lưới " + PARTS[i], 0.1f + 0.1f * i);
                var mesh = BuildMesh(PARTS[i], meshes[i]);
                Save(mesh, OUT + PARTS[i] + ".mesh.asset");
                byte[] mtl = store.Read(DIR + PARTS[i] + "a.mtl");
                var names = mtl != null ? Jx2.Jx2.MtlTextures(mtl) : new List<string>();
                var tex = names.Count > 0 ? ImportTex(store, DIR + "Texture\\" + names[0]) : null;
                var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                var mat = new Material(shader) { name = slotGo[i] };
                if (tex != null) { mat.mainTexture = tex; if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", tex); }
                Save(mat, OUT + slotGo[i] + ".mat");
                var child = new GameObject(slotGo[i]);
                child.transform.SetParent(go.transform, false);
                var smr = child.AddComponent<SkinnedMeshRenderer>();
                var bl = new Transform[boneOrder.Count];
                for (int k = 0; k < bl.Length; k++) bl[k] = bones[boneOrder[k]];
                smr.sharedMesh = mesh; smr.bones = bl; smr.sharedMaterial = mat;
                smr.rootBone = bones.TryGetValue("Bip01 Pelvis", out var hip) ? hip : go.transform;
                smr.updateWhenOffscreen = true;
            }
            BuildWardrobe(store);

            // Avatar Humanoid từ tư thế gốc (tay dang ngang)
            var hd = new HumanDescription
            {
                upperArmTwist = 0.5f, lowerArmTwist = 0.5f, upperLegTwist = 0.5f, lowerLegTwist = 0.5f,
                armStretch = 0.05f, legStretch = 0.05f, feetSpacing = 0, hasTranslationDoF = false,
            };
            var hb = new List<HumanBone>();
            foreach (var (human, bone) in HUMAN)
                if (bones.ContainsKey(bone)) hb.Add(new HumanBone { humanName = human, boneName = bone, limit = new HumanLimit { useDefaultValues = true } });
            hd.human = hb.ToArray();
            var sk = new List<SkeletonBone> { new SkeletonBone { name = go.name, position = Vector3.zero, rotation = Quaternion.identity, scale = Vector3.one } };
            foreach (string n in Ordered(bones, go.transform))
                sk.Add(new SkeletonBone { name = n, position = bones[n].localPosition, rotation = bones[n].localRotation, scale = Vector3.one });
            hd.skeleton = sk.ToArray();
            var avatar = AvatarBuilder.BuildHumanAvatar(go, hd);
            avatar.name = "jx2_" + BODY + "_avatar";
            if (!avatar.isValid || !avatar.isHuman) { UnityEngine.Object.DestroyImmediate(go); throw new InvalidOperationException("Avatar Humanoid không hợp lệ (xem cảnh báo của Unity phía trên)"); }
            Save(avatar, OUT + "jx2_" + BODY + "_avatar.asset");
            var an = go.AddComponent<Animator>();
            an.avatar = avatar; an.applyRootMotion = false;

            // Động tác: đặt xương theo từng khung của tệp ani rồi đọc tư thế Humanoid
            var index = AniIndex(store);
            var clips = new List<AnimationClip>();
            var need = new HashSet<string>();
            foreach (var m in meshes) foreach (var b in m.Bones) if (b.Index.Length > 0) need.Add(b.Name);
            var order = Ordered(bones, go.transform);
            using (var hp = new HumanPoseHandler(avatar, go.transform))
            {
                for (int i = 0; i < ANIS.Length; i++)
                {
                    var (clipName, aniName, key, loop) = ANIS[i];
                    EditorUtility.DisplayProgressBar("JX2", "Nướng động tác " + clipName, 0.4f + 0.55f * i / ANIS.Length);
                    var a = Pick(index, key, need, bind);
                    if (a == null) { Debug.LogWarning($"[JX2] Thiếu động tác {aniName} cho {clipName}"); continue; }
                    var clip = Bake(a, clipName, loop, hp, bones, order, bind);
                    Save(clip, OUT + clipName + ".anim");
                    clips.Add(clip);
                }
            }
            // Toàn bộ động tác của dáng nam tiêu chuẩn (catalog/player_anis.tsv do tools sinh từ bảng chiêu và bảng hành động)
            var exNames = new List<string>(); var exClips = new List<AnimationClip>();
            string anis = Path.Combine(Path.GetDirectoryName(Root.TrimEnd('/')), "catalog/player_anis.tsv");
            if (File.Exists(anis))
            {
                Directory.CreateDirectory(OUT + "anim");
                var rows = new List<string[]>();
                foreach (string line in File.ReadAllLines(anis)) { var c = line.Split('\t'); if (c.Length >= 3 && c[0] == ANI_DIR) rows.Add(c); }
                using (var hp = new HumanPoseHandler(avatar, go.transform))
                {
                    for (int i = 0; i < rows.Count; i++)
                    {
                        if (i % 20 == 0) EditorUtility.DisplayProgressBar("JX2", $"Nướng động tác {i}/{rows.Count}", (float)i / rows.Count);
                        try
                        {
                            var a = Jx2.Jx2.Ani(File.ReadAllBytes(rows[i][2]));
                            bool loop = rows[i][1].Contains("站立") || rows[i][1].Contains("行走") || rows[i][1].Contains("奔跑") || rows[i][1].Contains("循环");
                            var clip = Bake(a, "jx" + i.ToString("000"), loop, hp, bones, order, bind);
                            Save(clip, OUT + "anim/jx" + i.ToString("000") + ".anim");
                            exNames.Add(rows[i][1]); exClips.Add(clip);
                        }
                        catch (Exception e) { Debug.LogWarning($"[JX2] Bỏ động tác {rows[i][1]}: {e.Message}"); }
                    }
                }
                Debug.Log($"[JX2] Động tác đầy đủ {BODY}: {exClips.Count}/{rows.Count}");
            }
            foreach (string n in order) bones[n].SetPositionAndRotation(bind[n].P, bind[n].R);

            var prefab = PrefabUtility.SaveAsPrefabAsset(go, OUT + "jx2_" + BODY + ".prefab");
            UnityEngine.Object.DestroyImmediate(go);

            var kit = AssetDatabase.LoadAssetAtPath<HeroKit>(KIT);
            bool fresh = kit == null;
            if (fresh) kit = ScriptableObject.CreateInstance<HeroKit>();
            kit.Body = prefab; kit.Parts = new GameObject[0]; kit.Hide = new string[0]; kit.Paint = ""; kit.Bun = ""; kit.Skins = new HeroKit.Skin[0];
            kit.SlimX = 1; kit.SlimZ = 1; kit.HeadK = 1; kit.ClothEase = 1; kit.FootIK = false; kit.Wardrobe = null; kit.Jx2Body = BODY;
            kit.Clips = clips.ToArray();
            var aset = AssetDatabase.LoadAssetAtPath<Jx2AnimSet>(Jx2Anims.AssetOf(BODY));
            bool newSet = aset == null;
            if (newSet) aset = ScriptableObject.CreateInstance<Jx2AnimSet>();
            aset.Names = exNames.ToArray(); aset.Clips = exClips.ToArray();
            if (newSet) AssetDatabase.CreateAsset(aset, Jx2Anims.AssetOf(BODY)); else EditorUtility.SetDirty(aset);
            if (fresh) AssetDatabase.CreateAsset(kit, KIT); else EditorUtility.SetDirty(kit);
            AssetDatabase.SaveAssets();
            Debug.Log($"[JX2] Đã nhập dáng {BODY}: {clips.Count}/{ANIS.Length} động tác, kit {KIT}");
        }

        /// <summary>Tên xương xếp cha trước con</summary>
        static List<string> Ordered(Dictionary<string, Transform> bones, Transform root)
        {
            var r = new List<string>();
            void walk(Transform t) { foreach (Transform c in t) { if (bones.ContainsKey(c.name)) r.Add(c.name); walk(c); } }
            walk(root);
            return r;
        }

        static void Save(UnityEngine.Object o, string path)
        {
            if (File.Exists(path)) AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(o, path);
        }

        /// <summary>
        /// Lưới skin theo thứ tự xương chung boneOrder. Xương trong game là bản cứng (không tỉ lệ) của xương gốc, nên bindpose của từng
        /// lưới = S(1/u)·F·Offset·D·S(u) với D = ma trận gốc đầy đủ nhân nghịch đảo bản cứng (phần tỉ lệ cố định của xương), F quay nửa vòng.
        /// split: mỗi tập mặt (subset, một lớp của mtl) thành một submesh (mảnh tủ đồ, thời trang vòng T2: mũ có tập mặt người và tập mũ,
        /// Humanoid3D.Wear gán texture từng lớp); không thì gộp một submesh như prefab thân
        /// </summary>
        static Mesh BuildMesh(string name, KMesh m, bool split = false)
        {
            int nv = m.Pos.Length;
            var mesh = new Mesh { name = name };
            var vs = new Vector3[nv]; var ns = new Vector3[nv]; var uv = new Vector2[nv];
            for (int i = 0; i < nv; i++)
            {
                vs[i] = V(m.Pos[i]) * UNIT;
                if (m.Normal != null) ns[i] = V(m.Normal[i]).normalized;
                if (m.Uv != null) uv[i] = new Vector2(m.Uv[i].X, 1 - m.Uv[i].Y);
            }
            mesh.vertices = vs; mesh.uv = uv;

            var at = new Dictionary<string, int>();
            for (int i = 0; i < boneOrder.Count; i++) at[boneOrder[i]] = i;
            var poses = new Matrix4x4[boneOrder.Count];
            for (int i = 0; i < poses.Length; i++) poses[i] = Matrix4x4.identity;
            var F = new N.Matrix4x4(-1, 0, 0, 0, 0, 1, 0, 0, 0, 0, -1, 0, 0, 0, 0, 1);
            var w = new List<(int Bone, float W)>[nv];
            for (int i = 0; i < nv; i++) w[i] = new List<(int, float)>(4);
            foreach (var b in m.Bones)
            {
                if (!at.TryGetValue(b.Name, out int bi) || !full.ContainsKey(b.Name) || !N.Matrix4x4.Invert(rigid[b.Name], out var ri)) continue;
                var B = N.Matrix4x4.CreateScale(1 / UNIT) * F * b.Offset * (full[b.Name] * ri) * N.Matrix4x4.CreateScale(UNIT);
                // vector hàng sang ma trận cột của Unity: chuyển vị
                poses[bi] = new Matrix4x4(new Vector4(B.M11, B.M12, B.M13, B.M14), new Vector4(B.M21, B.M22, B.M23, B.M24), new Vector4(B.M31, B.M32, B.M33, B.M34), new Vector4(B.M41, B.M42, B.M43, B.M44));
                for (int i = 0; i < b.Index.Length; i++) w[b.Index[i]].Add((bi, b.Weight[i]));
            }
            var bw = new BoneWeight[nv];
            for (int i = 0; i < nv; i++)
            {
                var l = w[i];
                l.Sort((x, y) => y.W.CompareTo(x.W));
                float sum = 0;
                for (int k = 0; k < l.Count && k < 4; k++) sum += l[k].W;
                if (sum <= 0) { bw[i].weight0 = 1; continue; }
                if (l.Count > 0) { bw[i].boneIndex0 = l[0].Bone; bw[i].weight0 = l[0].W / sum; }
                if (l.Count > 1) { bw[i].boneIndex1 = l[1].Bone; bw[i].weight1 = l[1].W / sum; }
                if (l.Count > 2) { bw[i].boneIndex2 = l[2].Bone; bw[i].weight2 = l[2].W / sum; }
                if (l.Count > 3) { bw[i].boneIndex3 = l[3].Bone; bw[i].weight3 = l[3].W / sum; }
            }
            // Lưới gốc cuốn mặt ngược chiều Unity
            var tri = (int[])m.Tri.Clone();
            for (int i = 0; i + 2 < tri.Length; i += 3) { int t = tri[i + 1]; tri[i + 1] = tri[i + 2]; tri[i + 2] = t; }
            int subs = split ? Math.Max(1, m.Subsets) : 1;
            if (subs == 1) mesh.triangles = tri;
            else
            {
                var lists = new List<int>[subs];
                for (int s = 0; s < subs; s++) lists[s] = new List<int>();
                for (int f = 0; f * 3 + 2 < tri.Length; f++)
                {
                    int s = f < m.Subset.Length ? Mathf.Clamp(m.Subset[f], 0, subs - 1) : 0;
                    lists[s].Add(tri[f * 3]); lists[s].Add(tri[f * 3 + 1]); lists[s].Add(tri[f * 3 + 2]);
                }
                // Tập rỗng ở cuối bỏ cho đỡ vật liệu thừa; tập rỗng ở giữa giữ để chỉ số submesh khớp lớp mtl
                while (subs > 1 && lists[subs - 1].Count == 0) subs--;
                mesh.subMeshCount = subs;
                for (int s = 0; s < subs; s++) mesh.SetTriangles(lists[s], s, false);
            }
            if (m.Normal != null) mesh.normals = ns; else mesh.RecalculateNormals();
            mesh.boneWeights = bw; mesh.bindposes = poses;
            mesh.RecalculateBounds();
            return mesh;
        }

        /// <summary>Chép tệp TGA gốc vào dự án để Unity nhập; đã có thì dùng lại</summary>
        static Texture2D ImportTex(Jx2Store store, string path, string outDir = null)
        {
            outDir = outDir ?? OUT;
            string tp = outDir + "tex/" + Path.GetFileNameWithoutExtension(path.Replace('\\', '/')).ToLowerInvariant() + ".tga";
            if (!File.Exists(tp))
            {
                byte[] tga = store.Read(path);
                if (tga == null) { Debug.LogWarning("[JX2] Thiếu texture " + path); return null; }
                Directory.CreateDirectory(outDir + "tex");
                File.WriteAllBytes(tp, tga);
                AssetDatabase.ImportAsset(tp, ImportAssetOptions.ForceSynchronousImport);
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(tp);
        }

        /// <summary>Lưới, texture của vũ khí cầm tay dùng chung hai dáng (Assets/Game/Art/Jx2/vukhi), dựng một lần mỗi lượt nhập</summary>
        const string ARM_OUT = "Assets/Game/Art/Jx2/vukhi/";
        static readonly Dictionary<string, (Mesh M, Texture2D T)> armCache = new Dictionary<string, (Mesh, Texture2D)>();

        /// <summary>
        /// Tủ đồ theo Jx2Data/wardrobe.tsv (Tools/Jx2Gen/gen_items.py): mảnh mão, áo, hạ y của dáng đang nhập (dòng đầu mỗi ô là mảnh gốc
        /// khi ô trống) và mọi vũ khí cầm tay mà bảng mẫu đồ dùng. Lưu ở WARDROBE_ASSET, ngoài Resources (bản web tải qua Jx2Closet).
        /// </summary>
        static Jx2Wardrobe BuildWardrobe(Jx2Store store, bool coat = false)
        {
            // coat: tủ mảnh ngoại trang (dòng coat, không vũ khí, không mảnh gốc), lưới và texture ở thư mục tt/ của dáng
            string kind = coat ? "coat" : "part", outDir = coat ? OUT + "tt/" : OUT, asset = coat ? null : WARDROBE_ASSET;
            string tsv = Path.Combine(Directory.GetCurrentDirectory(), "Jx2Data", "wardrobe.tsv");
            if (!File.Exists(tsv)) { Debug.LogWarning("[JX2] Thiếu " + tsv + " (chạy python3 -I Tools/Jx2Gen/gen_items.py), nhân vật chưa đổi được đồ"); return null; }
            var lists = new Dictionary<string, List<Jx2Wardrobe.Piece>> { { "head", new List<Jx2Wardrobe.Piece>() }, { "body", new List<Jx2Wardrobe.Piece>() }, { "leg", new List<Jx2Wardrobe.Piece>() } };
            var arms = new List<Jx2Wardrobe.Arm>();
            var meshCache = new Dictionary<string, Mesh>();
            Directory.CreateDirectory(outDir + "do");
            var lines = File.ReadAllLines(tsv);
            for (int li = 0; li < lines.Length; li++)
            {
                var c = lines[li].Split('\t');
                if (c.Length < 6 || c[0].StartsWith("#")) continue;
                if (li % 20 == 0) EditorUtility.DisplayProgressBar("JX2", $"Tủ đồ {BODY} {li}/{lines.Length}", (float)li / lines.Length);
                try
                {
                    if (c[0] == "weapon" && !coat)
                    {
                        var (lm, lt) = Arm(store, c[2], c[3]); var (rm, rt) = Arm(store, c[4], c[5]);
                        if (lm != null || rm != null) arms.Add(new Jx2Wardrobe.Arm { Name = c[1], L = lm, LTex = lt, R = rm, RTex = rt });
                        continue;
                    }
                    if (c[0] != kind || c[1] != ANI_DIR || !lists.TryGetValue(c[2], out var list)) continue;
                    string key = c[4].ToLowerInvariant();
                    if (!meshCache.TryGetValue(key, out var mesh))
                    {
                        byte[] d = store.Read(c[4]);
                        if (d == null) { Debug.LogWarning("[JX2] Thiếu lưới " + c[4]); continue; }
                        string mn = Path.GetFileNameWithoutExtension(c[4].Replace('\\', '/')).ToLowerInvariant();
                        mesh = BuildMesh(mn, Jx2.Jx2.Mesh(d), true);
                        Save(mesh, outDir + "do/" + mn + ".mesh.asset");
                        meshCache[key] = mesh;
                    }
                    var tex = ImportTex(store, c[5], outDir);
                    if (tex == null) continue;
                    // Cột 7 (vòng T2): texture từng lớp mtl theo thứ tự tập mặt, cách nhau ';', ô trống là lớp thiếu texture (lấy texture chính)
                    Texture2D[] texs = null;
                    if (c.Length > 6 && c[6].Length > 0)
                    {
                        var ls = c[6].Split(';');
                        texs = new Texture2D[Math.Min(ls.Length, Math.Max(1, mesh.subMeshCount))];
                        for (int k = 0; k < texs.Length; k++) texs[k] = ls[k].Length > 0 ? (string.Equals(ls[k], c[5], StringComparison.OrdinalIgnoreCase) ? tex : ImportTex(store, ls[k], outDir)) : null;
                    }
                    list.Add(new Jx2Wardrobe.Piece { Name = c[3], Mesh = mesh, Tex = tex, Texs = texs });
                }
                catch (Exception e) { Debug.LogWarning($"[JX2] Bỏ mảnh {c[1]} {c[3]}: {e.Message}"); }
            }
            if (coat)
            {
                // Tủ ngoại trang chia hai (thoi-trang.md mục 15, vòng T3): nón ở TT_DAU, áo và quần ở TT_THAN, mỗi tủ một gói web dưới 25 MiB;
                // tủ gộp một gói của đợt 1 bỏ đi
                string old = OUT + "tt/Jx2Wardrobe_" + BODY + "_tt.asset";
                if (File.Exists(old)) AssetDatabase.DeleteAsset(old);
                var empty = new List<Jx2Wardrobe.Piece>();
                Jx2Wardrobe last = null;
                foreach (var part in Jx2Closet.TT_PARTS)
                {
                    bool dau = part == Jx2Closet.TT_DAU;
                    last = SaveWardrobe(Jx2Closet.AssetTtOf(BODY, part), dau ? lists["head"] : empty, dau ? empty : lists["body"], dau ? empty : lists["leg"], new List<Jx2Wardrobe.Arm>(), "ngoại trang " + part);
                }
                return last;
            }
            return SaveWardrobe(asset, lists["head"], lists["body"], lists["leg"], arms, "đồ");
        }

        static Jx2Wardrobe SaveWardrobe(string asset, List<Jx2Wardrobe.Piece> head, List<Jx2Wardrobe.Piece> body, List<Jx2Wardrobe.Piece> leg, List<Jx2Wardrobe.Arm> arms, string what)
        {
            var wd = AssetDatabase.LoadAssetAtPath<Jx2Wardrobe>(asset);
            bool fresh = wd == null;
            if (fresh) wd = ScriptableObject.CreateInstance<Jx2Wardrobe>();
            wd.Head = head.ToArray(); wd.Body = body.ToArray(); wd.Leg = leg.ToArray(); wd.Weapons = arms.ToArray();
            if (fresh) AssetDatabase.CreateAsset(wd, asset); else EditorUtility.SetDirty(wd);
            Debug.Log($"[JX2] Tủ {what} {BODY}: đầu {wd.Head.Length}, thân {wd.Body.Length}, chân {wd.Leg.Length}, vũ khí {wd.Weapons.Length}");
            return wd;
        }

        /// <summary>Lưới tĩnh và texture đầu tiên của một tay vũ khí (đường dẫn lưới, mtl gốc); thiếu tệp thì (null, null)</summary>
        static (Mesh, Texture2D) Arm(Jx2Store store, string meshPath, string mtlPath)
        {
            if (string.IsNullOrEmpty(meshPath)) return (null, null);
            string key = meshPath.ToLowerInvariant() + "|" + (mtlPath ?? "").ToLowerInvariant();
            if (armCache.TryGetValue(key, out var hit)) return hit;
            (Mesh, Texture2D) r = (null, null);
            byte[] d = store.Read(meshPath);
            if (d != null)
            {
                Directory.CreateDirectory(ARM_OUT);
                string mn = Path.GetFileNameWithoutExtension(meshPath.Replace('\\', '/')).ToLowerInvariant();
                var mesh = BuildStatic(mn, Jx2.Jx2.Mesh(d));
                Save(mesh, ARM_OUT + mn + ".mesh.asset");
                Texture2D tex = null;
                byte[] mtl = string.IsNullOrEmpty(mtlPath) ? null : store.Read(mtlPath);
                if (mtl != null)
                {
                    var names = Jx2.Jx2.MtlTextures(mtl);
                    // Vũ khí bản 5v5, lv11..15 ghi texture dưới khóa *MAP_OPACITY thay vì *MAP_DIFFUSE
                    if (names.Count == 0) names = MtlKey(mtl, "*MAP_OPACITY");
                    string dir = mtlPath.Substring(0, Math.Max(0, mtlPath.LastIndexOf('\\')));
                    if (names.Count > 0)
                        foreach (string cand in new[] { dir + "\\Texture\\" + names[0], dir + "\\" + names[0], dir + "\\tex\\" + names[0] })
                            if (store.Read(cand) != null) { tex = ImportTex(store, cand, ARM_OUT); break; }
                }
                if (tex == null) Debug.LogWarning("[JX2] Vũ khí " + meshPath + " thiếu texture");
                r = (mesh, tex);
            }
            else Debug.LogWarning("[JX2] Thiếu lưới vũ khí " + meshPath);
            armCache[key] = r;
            return r;
        }

        /// <summary>Tên tệp texture ghi sau khóa key trong tệp mtl (tên ở byte thứ 20 sau khóa, như Jx2.MtlTextures)</summary>
        static List<string> MtlKey(byte[] d, string key)
        {
            var r = new List<string>(); byte[] k = System.Text.Encoding.ASCII.GetBytes(key);
            for (int i = 0; i + 40 <= d.Length; i++)
            {
                int j = 0; while (j < k.Length && d[i + j] == k[j]) j++;
                if (j < k.Length) continue;
                int e = i + 20; while (e < d.Length && e < i + 276 && d[e] != 0) e++;
                string p = Jx2.Jx2.Gbk.GetString(d, i + 20, e - i - 20);
                int c = Math.Max(p.LastIndexOf('\\'), p.LastIndexOf('/'));
                if (p.Length > 0) r.Add(c >= 0 ? p.Substring(c + 1) : p);
            }
            return r;
        }

        /// <summary>
        /// Lưới tĩnh (vũ khí) trong hệ tọa độ của khe gắn: xương Unity quay F·R so với xương gốc (Q ở trên) nên tọa độ cục bộ giữ nguyên,
        /// chỉ đổi đơn vị; mặt cuốn ngược chiều như BuildMesh
        /// </summary>
        static Mesh BuildStatic(string name, KMesh m)
        {
            int nv = m.Pos.Length;
            var mesh = new Mesh { name = name };
            var vs = new Vector3[nv]; var ns = new Vector3[nv]; var uv = new Vector2[nv];
            for (int i = 0; i < nv; i++)
            {
                vs[i] = new Vector3(m.Pos[i].X, m.Pos[i].Y, m.Pos[i].Z) * UNIT;
                if (m.Normal != null) ns[i] = new Vector3(m.Normal[i].X, m.Normal[i].Y, m.Normal[i].Z).normalized;
                if (m.Uv != null) uv[i] = new Vector2(m.Uv[i].X, 1 - m.Uv[i].Y);
            }
            mesh.vertices = vs; mesh.uv = uv;
            var tri = (int[])m.Tri.Clone();
            for (int i = 0; i + 2 < tri.Length; i += 3) { int t = tri[i + 1]; tri[i + 1] = tri[i + 2]; tri[i + 2] = t; }
            mesh.triangles = tri;
            if (m.Normal != null) mesh.normals = ns; else mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        /// <summary>Khóa tên động tác (Jx2.AniKey) sang danh sách tệp ani (tệp tự mang tên động tác; đường dẫn gốc của chúng chưa dò ra)</summary>
        static Dictionary<string, List<string>> AniIndex(Jx2Store store)
        {
            var r = new Dictionary<string, List<string>>();
            var head = new byte[64];
            foreach (string f in store.All)
            {
                if (!f.EndsWith(".bin", StringComparison.Ordinal)) continue;
                using (var fs = File.OpenRead(f)) { if (fs.Read(head, 0, 64) < 64) continue; }
                if (!Jx2.Jx2.IsAni(head)) continue;
                string n = Jx2.Jx2.AniKey(head);
                if (!r.TryGetValue(n, out var l)) r[n] = l = new List<string>();
                l.Add(f);
            }
            return r;
        }

        /// <summary>
        /// Cùng một tên động tác có bản cho từng dáng người (nam tiêu chuẩn, nam vạm vỡ, hai dáng nữ). Chọn bản có đủ xương của lưới và
        /// chiều dài xương ở khung đầu gần tư thế gốc nhất.
        /// </summary>
        static KAni Pick(Dictionary<string, List<string>> index, string name, HashSet<string> need, Dictionary<string, (Vector3 P, Quaternion R)> bind)
        {
            if (!index.TryGetValue(name, out var files)) return null;
            KAni best = null; float bestErr = float.MaxValue;
            foreach (string f in files)
            {
                KAni a;
                try { a = Jx2.Jx2.Ani(File.ReadAllBytes(f)); } catch { continue; }
                var at = new Dictionary<string, int>();
                for (int i = 0; i < a.Bones.Length; i++) at[a.Bones[i]] = i;
                bool all = true;
                foreach (string n in need) if (!at.ContainsKey(n)) { all = false; break; }
                if (!all || a.Frames < 1) continue;
                float err = 0; int cnt = 0;
                foreach (var (x, y) in new[] { ("Bip01 L Thigh", "Bip01 L Calf"), ("Bip01 L Calf", "Bip01 L Foot"), ("Bip01 L UpperArm", "Bip01 L Forearm"), ("Bip01 L Forearm", "Bip01 L Hand"), ("Bip01 Spine", "Bip01 Neck"), ("Bip01 Neck", "Bip01 Head") })
                {
                    if (!at.ContainsKey(x) || !at.ContainsKey(y) || !bind.ContainsKey(x) || !bind.ContainsKey(y)) continue;
                    float la = (a.World[at[x]][0].Translation - a.World[at[y]][0].Translation).Length() * UNIT;
                    err += Mathf.Abs(la - (bind[x].P - bind[y].P).magnitude); cnt++;
                }
                if (cnt == 0) continue;
                err /= cnt;
                if (err < bestErr) { bestErr = err; best = a; }
            }
            return best;
        }

        /// <summary>Bỏ các khóa mà nội suy thẳng giữa hai khóa giữ lại sai không quá eps (giảm cỡ clip; gói web có trần cỡ tệp)</summary>
        static AnimationCurve Thin(AnimationCurve c, float eps)
        {
            var k = c.keys;
            if (k.Length <= 2) return c;
            var keep = new List<Keyframe> { k[0] };
            int a = 0;
            for (int b = 2; b < k.Length; b++)
            {
                bool ok = true;
                for (int m = a + 1; m < b && ok; m++)
                {
                    float t = (k[m].time - k[a].time) / (k[b].time - k[a].time);
                    ok = Mathf.Abs(Mathf.Lerp(k[a].value, k[b].value, t) - k[m].value) <= eps;
                }
                if (!ok) { keep.Add(k[b - 1]); a = b - 1; }
            }
            keep.Add(k[k.Length - 1]);
            return new AnimationCurve(keep.ToArray());
        }

        static AnimationClip Bake(KAni a, string name, bool loop, HumanPoseHandler hp, Dictionary<string, Transform> bones, List<string> order,
            Dictionary<string, (Vector3 P, Quaternion R)> bind)
        {
            var at = new Dictionary<string, int>();
            for (int i = 0; i < a.Bones.Length; i++) at[a.Bones[i]] = i;
            // Chỉ nướng cơ thân, tay, chân; bỏ cơ ngón tay (tên thuộc tính ngón khác quy tắc và model này ngón gần như không động)
            const int MUSCLES = 55;
            var cur = new AnimationCurve[7 + MUSCLES];
            for (int i = 0; i < cur.Length; i++) cur[i] = new AnimationCurve();
            var pose = new HumanPose();
            Quaternion last = Quaternion.identity;
            float dt = Mathf.Max(0.001f, a.FrameMs / 1000f);
            for (int f = 0; f < a.Frames; f++)
            {
                foreach (string n in order)
                {
                    if (at.TryGetValue(n, out int bi))
                    {
                        Jx2.Jx2.Rigid(a.World[bi][f], out var p, out var r, out _, out _);
                        bones[n].SetPositionAndRotation(V(p) * UNIT, Q(r));
                    }
                }
                hp.GetHumanPose(ref pose);
                var q = pose.bodyRotation;
                if (f > 0 && Quaternion.Dot(last, q) < 0) q = new Quaternion(-q.x, -q.y, -q.z, -q.w);
                last = q;
                float t = f * dt;
                cur[0].AddKey(t, pose.bodyPosition.x); cur[1].AddKey(t, pose.bodyPosition.y); cur[2].AddKey(t, pose.bodyPosition.z);
                cur[3].AddKey(t, q.x); cur[4].AddKey(t, q.y); cur[5].AddKey(t, q.z); cur[6].AddKey(t, q.w);
                for (int m = 0; m < MUSCLES; m++) cur[7 + m].AddKey(t, pose.muscles[m]);
            }
            for (int i = 0; i < cur.Length; i++) cur[i] = Thin(cur[i], i < 3 ? 0.002f : i < 7 ? 0.001f : 0.008f);
            var clip = new AnimationClip { name = name, frameRate = Mathf.Round(1f / dt) };
            string[] rootNames = { "RootT.x", "RootT.y", "RootT.z", "RootQ.x", "RootQ.y", "RootQ.z", "RootQ.w" };
            for (int i = 0; i < cur.Length; i++)
            {
                string prop = i < 7 ? rootNames[i] : HumanTrait.MuscleName[i - 7];
                for (int k = 0; k < cur[i].length; k++) { AnimationUtility.SetKeyLeftTangentMode(cur[i], k, AnimationUtility.TangentMode.ClampedAuto); AnimationUtility.SetKeyRightTangentMode(cur[i], k, AnimationUtility.TangentMode.ClampedAuto); }
                AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("", typeof(Animator), prop), cur[i]);
            }
            var st = AnimationUtility.GetAnimationClipSettings(clip);
            st.loopTime = loop; st.stopTime = Mathf.Max(dt, (a.Frames - 1) * dt);
            // Giữ mọi chuyển động trong tư thế, không tách root motion (sim tự lo vị trí)
            st.loopBlendOrientation = true; st.loopBlendPositionY = true; st.loopBlendPositionXZ = true;
            st.keepOriginalOrientation = true; st.keepOriginalPositionY = true; st.keepOriginalPositionXZ = true;
            AnimationUtility.SetAnimationClipSettings(clip, st);
            return clip;
        }
    }
}
