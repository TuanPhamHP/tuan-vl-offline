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
    /// Nhập ngựa gốc của client JX2 cho thú cưỡi (Core/Data/Mounts.cs). Kiểu hiển thị của ngựa (MountDef.Model, "马02"...) tra ở bảng hiển
    /// thị của client (settings db9b054f.txt: 装备显示类型, 模型, 贴图) ra lưới \image\player\&lt;mesh&gt; và vật liệu .mtl (texture ở
    /// \image\player\Texture\). Mọi lưới ngựa dùng chung khung Biped ngựa 43 xương; cây xương lấy theo RD_HORSE_001, tư thế gốc theo từng
    /// lưới. Động tác ở \image\player\RD_HORSE\&lt;tên&gt;.ani, tên trùng tên động tác người cưỡi (骑马枪奔跑, 杨家战定诀...); tên thử lấy từ
    /// catalog/player_anis.tsv và bảng JX2_ANI_HORSE. Clip nướng thành đường cong localPosition, localRotation từng xương như
    /// Jx2NpcImport. Kết quả ở Assets/Game/Art/Jx2/horse/ (không lên git) và <see cref="Jx2Anims.HORSE_ASSET"/>; đi chung gói động tác
    /// JX2 của bản web (BuildWeb.PackJx2). Menu LacKiem/JX2/Nhập ngựa; dòng lệnh -executeMethod LacKiem.EditorTools.Jx2HorseImport.Import.
    /// </summary>
    public static class Jx2HorseImport
    {
        const float UNIT = 0.01f;
        const string DIR = "\\image\\player\\", OUT = "Assets/Game/Art/Jx2/horse/";
        /// <summary>Lưới làm chuẩn cây xương và để nướng clip</summary>
        const string REF = "RD_HORSE_001.mesh";
        /// <summary>Tệp bảng hiển thị thú cưỡi của client đã bung (\settings\npcres\娇小女主角坐骑.txt; bốn dáng giống nhau trừ trang phục rước đuốc)</summary>
        const string TABLE = "db9b054f.txt";
        /// <summary>Nhánh bảng client theo thứ tự ưu tiên (docs/thiet-ke/thu-cuoi.md mục 12.1): shiina là gói riêng của bản offline, update_c
        /// là gói VN (có Mao Ngưu, Hổ, Lân Sư, Hoa sen mà shiina thiếu), settings là bản cũ</summary>
        static readonly string[] BRANCHES = { "shiina", "update_c", "settings" };
        /// <summary>Lưới có ít nhất phần này số xương thuộc cây ngựa chuẩn thì coi là khung ngựa; xương thừa (Bone_HL, Bone_HR của 马20) treo vào cha của nó</summary>
        const float SAME_FRAME = 0.9f;

        static Vector3 V(N.Vector3 v) => new Vector3(-v.X, v.Y, -v.Z);
        static Quaternion Q(N.Quaternion q) => new Quaternion(0, 1, 0, 0) * new Quaternion(q.X, q.Y, q.Z, q.W);

        [MenuItem("LacKiem/JX2/Nhập ngựa")]
        public static void Import()
        {
            string root = Jx2HeroImport.Root;
            if (!Directory.Exists(root)) { Debug.LogWarning("[JX2] Không thấy dữ liệu gốc ở " + root); return; }
            var t0 = DateTime.Now;
            try { Run(root); }
            catch (Exception e) { Debug.LogError("[JX2] Nhập ngựa lỗi: " + e); }
            finally { EditorUtility.ClearProgressBar(); }
            Debug.Log($"[JX2] Nhập ngựa xong sau {(DateTime.Now - t0).TotalSeconds:0} giây");
        }

        /// <summary>
        /// Bảng hiển thị: kiểu hiển thị → (lưới, vật liệu), ghép ba nhánh client (nhánh trước thắng). Nhận mọi kiểu có lưới: ngoài ngựa 马xx
        /// còn các thú khung ngựa không có thư mục động tác riêng (斑马, 白晓…, 女真战马; MountDef.Draw = Model, nhóm A1). Kiểu cần nhập lọc
        /// sau theo MountDef.Draw, lưới khác khung ngựa thì bỏ lúc dựng
        /// </summary>
        public static Dictionary<string, (string Mesh, string Mtl)> Table(string root)
        {
            var r = new Dictionary<string, (string, string)>();
            foreach (var pak in BRANCHES)
            {
                string f = Path.Combine(root, pak, TABLE);
                if (!File.Exists(f)) continue;
                foreach (var line in Jx2.Jx2.Gbk.GetString(File.ReadAllBytes(f)).Split('\n'))
                {
                    var c = line.TrimEnd('\r').Split('\t');
                    if (c.Length < 3 || c[0].Length == 0 || c[1].Trim().Length == 0 || r.ContainsKey(c[0].Trim())) continue;
                    r[c[0].Trim()] = (c[1].Trim(), c[2].Trim());
                }
            }
            return r;
        }

        static void Save(UnityEngine.Object o, string path)
        {
            if (File.Exists(path)) AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(o, path);
        }

        static string Ascii(string s)
        {
            var sb = new System.Text.StringBuilder();
            foreach (char ch in s.ToLowerInvariant()) sb.Append(ch < 128 && (char.IsLetterOrDigit(ch) || ch == '_' || ch == '-') ? ch : 'x');
            return sb.ToString();
        }

        static void Run(string root)
        {
            var store = new Jx2Store(root);
            Directory.CreateDirectory(OUT); Directory.CreateDirectory(OUT + "tex"); Directory.CreateDirectory(OUT + "anim");
            var table = Table(root);
            if (table.Count == 0) { Debug.LogWarning("[JX2] Không đọc được bảng hiển thị " + TABLE + ", bỏ nhập ngựa"); return; }

            // Kiểu hiển thị cần nhập: mọi kiểu mà bảng ngựa của lõi dùng
            var want = new List<string>();
            foreach (var m in LacKiem.Data.Mounts.ALL) if (!want.Contains(m.Draw)) want.Add(m.Draw);

            // Cây xương chuẩn từ lưới RD_HORSE_001
            byte[] refData = store.Read(DIR + REF) ?? throw new FileNotFoundException(REF);
            var refMesh = Jx2.Jx2.Mesh(refData);
            var parent = new Dictionary<string, string>();
            foreach (var b in refMesh.Bones) if (!string.IsNullOrEmpty(b.Name) && !parent.ContainsKey(b.Name)) parent[b.Name] = b.Parent;

            // Lưới theo tệp (nhiều kiểu hiển thị dùng chung một lưới, khác texture)
            var prefabOf = new Dictionary<string, GameObject>(StringComparer.OrdinalIgnoreCase);
            GameObject refGo = null; Dictionary<string, Transform> refBones = null; List<string> refOrder = null; Dictionary<string, (Vector3, Quaternion)> refLocal = null;
            var models = new List<string>(); var prefabs = new List<GameObject>(); var texs = new List<Texture2D>();
            var skipped = new List<string>();
            // Dựng lưới chuẩn trước để nướng clip trên khung của nó
            var order = new List<string> { REF };
            foreach (var st in want) if (table.TryGetValue(st, out var row) && !order.Exists(x => string.Equals(x, row.Mesh, StringComparison.OrdinalIgnoreCase))) order.Add(row.Mesh);
            int k = 0;
            foreach (var meshFile in order)
            {
                EditorUtility.DisplayProgressBar("JX2", "Dựng ngựa " + meshFile, 0.05f + 0.25f * k++ / order.Count);
                try
                {
                    byte[] md = store.Read(DIR + meshFile);
                    if (md == null) { skipped.Add(meshFile + " (thiếu lưới)"); continue; }
                    var m = Jx2.Jx2.Mesh(md);
                    // Khung ngựa: gần hết xương thuộc cây chuẩn; xương thừa (Bone_HL, Bone_HR của 马20) giữ cha theo lưới, không có động tác
                    int inRef = 0; foreach (var b in m.Bones) if (parent.ContainsKey(b.Name)) inRef++;
                    if (m.Bones.Length == 0 || inRef < SAME_FRAME * m.Bones.Length) { skipped.Add(meshFile + " (khung xương khác ngựa chuẩn)"); continue; }
                    var par = parent;
                    if (inRef < m.Bones.Length)
                    {
                        par = new Dictionary<string, string>(parent);
                        foreach (var b in m.Bones) if (!string.IsNullOrEmpty(b.Name) && !par.ContainsKey(b.Name)) par[b.Name] = b.Parent;
                    }
                    var (go, bones, ord, local) = Build(Path.GetFileNameWithoutExtension(meshFile), m, par);
                    string key = Ascii(Path.GetFileNameWithoutExtension(meshFile));
                    var pf = PrefabUtility.SaveAsPrefabAsset(go, OUT + key + ".prefab");
                    prefabOf[meshFile] = pf;
                    if (string.Equals(meshFile, REF, StringComparison.OrdinalIgnoreCase)) { refGo = go; refBones = bones; refOrder = ord; refLocal = local; }
                    else UnityEngine.Object.DestroyImmediate(go);
                }
                catch (Exception e) { skipped.Add(meshFile + " (" + e.Message + ")"); }
            }
            if (refGo == null) { Debug.LogError("[JX2] Không dựng được ngựa chuẩn " + REF); return; }

            // Texture theo kiểu hiển thị
            foreach (var st in want)
            {
                if (!table.TryGetValue(st, out var row) || !prefabOf.TryGetValue(row.Mesh, out var pf)) { skipped.Add(st + " (không có lưới)"); continue; }
                Texture2D tex = null;
                byte[] mtl = store.Read(DIR + row.Mtl);
                var names = mtl != null ? Jx2.Jx2.MtlTextures(mtl) : new List<string>();
                if (names.Count > 0) tex = ImportTex(store, names[0]);
                if (tex == null) skipped.Add(st + " (thiếu texture " + row.Mtl + ")");
                models.Add(st); prefabs.Add(pf); texs.Add(tex);
            }

            // Động tác: tên thử từ bảng động tác người chơi và bảng JX2_ANI_HORSE; chỉ lấy tệp có đủ xương ngựa
            var tryNames = new List<string>();
            string anis = Path.Combine(Path.GetDirectoryName(root.TrimEnd('/')), "catalog/player_anis.tsv");
            if (File.Exists(anis)) foreach (var line in File.ReadAllLines(anis)) { var c = line.Split('\t'); if (c.Length >= 2 && !tryNames.Contains(c[1])) tryNames.Add(c[1]); }
            foreach (var kv in LacKiem.Data.SkillsJx2.JX2_ANI_HORSE) foreach (var n in kv.Value) if (!tryNames.Contains(n)) tryNames.Add(n);
            var clipNames = new List<string>(); var clips = new List<AnimationClip>();
            for (int i = 0; i < tryNames.Count; i++)
            {
                string n = tryNames[i];
                byte[] ad = store.Read(DIR + "RD_HORSE\\" + n + ".ani");
                if (ad == null) continue;
                if (clips.Count % 8 == 0) EditorUtility.DisplayProgressBar("JX2", "Nướng động tác ngựa " + n, 0.3f + 0.65f * i / tryNames.Count);
                try
                {
                    var a = Jx2.Jx2.Ani(ad);
                    if (a.Bones.Length < refOrder.Count / 2 || a.Frames < 1) continue;
                    bool loop = n.Contains("站立") || n.Contains("行走") || n.Contains("奔跑") || n.Contains("循环");
                    string file = "h" + clips.Count.ToString("000");
                    var clip = Bake(a, file, loop, refGo.transform, refBones, refOrder, refLocal);
                    Save(clip, OUT + "anim/" + file + ".anim");
                    clipNames.Add(n); clips.Add(clip);
                }
                catch (Exception e) { Debug.LogWarning($"[JX2] Bỏ động tác ngựa {n}: {e.Message}"); }
            }
            UnityEngine.Object.DestroyImmediate(refGo);

            var set = AssetDatabase.LoadAssetAtPath<Jx2HorseSet>(Jx2Anims.HORSE_ASSET);
            bool fresh = set == null;
            if (fresh) set = ScriptableObject.CreateInstance<Jx2HorseSet>();
            set.Models = models.ToArray(); set.Prefabs = prefabs.ToArray(); set.Tex = texs.ToArray();
            set.Names = clipNames.ToArray(); set.Clips = clips.ToArray();
            if (fresh) AssetDatabase.CreateAsset(set, Jx2Anims.HORSE_ASSET); else EditorUtility.SetDirty(set);
            AssetDatabase.SaveAssets();
            Debug.Log($"[JX2] Ngựa: {models.Count} kiểu hiển thị, {prefabOf.Count} lưới, {clips.Count} động tác" + (skipped.Count > 0 ? "; bỏ: " + string.Join(", ", skipped) : ""));
        }

        /// <summary>Thư mục tìm texture theo tên tệp của mtl, lần lượt (\image\player\Texture\ là chỗ của hầu hết thú cưỡi)</summary>
        public static readonly string[] TEX_DIRS = { DIR + "Texture\\", DIR, DIR + "tex\\" };

        /// <summary>
        /// Chép TGA gốc vào dự án để Unity nhập (giữ cỡ gốc 256); đã có thì dùng lại. Texture nén UCL NRV2B (xianhe3.tga, xianhe4.tga: u32 2,
        /// u32 cỡ gốc) bung bằng Jx2.Unpack trước khi ghi
        /// </summary>
        static Texture2D ImportTex(Jx2Store store, string file)
        {
            string tp = OUT + "tex/" + Ascii(Path.GetFileNameWithoutExtension(file.Replace('\\', '/'))) + ".tga";
            if (!File.Exists(tp))
            {
                byte[] tga = null;
                foreach (var d in TEX_DIRS) if ((tga = store.Read(d + file)) != null) break;
                if (tga == null) { Debug.LogWarning("[JX2] Thiếu texture " + file); return null; }
                File.WriteAllBytes(tp, Jx2.Jx2.Unpack(tga));
                AssetDatabase.ImportAsset(tp, ImportAssetOptions.ForceSynchronousImport);
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(tp);
        }

        /// <summary>
        /// Dựng một con: gốc (Animator không avatar), cây xương chuẩn, tư thế gốc theo lưới này, con "mesh" mang SkinnedMeshRenderer không
        /// vật liệu (vật liệu toon dựng lúc chạy). Trả GameObject còn trong cảnh (bên gọi lưu prefab và hủy) cùng xương, thứ tự, tư thế gốc cục bộ.
        /// </summary>
        static (GameObject, Dictionary<string, Transform>, List<string>, Dictionary<string, (Vector3, Quaternion)>) Build(string name, KMesh m, Dictionary<string, string> parentOf)
        {
            var bind = new Dictionary<string, (Vector3 P, Quaternion R)>();
            var rigid = new Dictionary<string, N.Matrix4x4>();
            foreach (var b in m.Bones)
            {
                if (string.IsNullOrEmpty(b.Name) || bind.ContainsKey(b.Name)) continue;
                if (!N.Matrix4x4.Invert(b.Offset, out var w)) w = N.Matrix4x4.Identity;
                Jx2.Jx2.Rigid(w, out var p, out var q, out _, out _);
                bind[b.Name] = (V(p) * UNIT, Q(q));
                rigid[b.Name] = N.Matrix4x4.CreateFromQuaternion(q) * N.Matrix4x4.CreateTranslation(p);
            }
            var go = new GameObject(name);
            var bones = new Dictionary<string, Transform>();
            foreach (string n in bind.Keys) bones[n] = new GameObject(n).transform;
            foreach (var kv in bones)
            {
                Transform pt = parentOf.TryGetValue(kv.Key, out string pn) && pn != kv.Key && bones.TryGetValue(pn, out var t) ? t : go.transform;
                if (pt != go.transform && pt.IsChildOf(kv.Value)) pt = go.transform;
                kv.Value.SetParent(pt, false);
            }
            var order = new List<string>();
            void walk(Transform t) { foreach (Transform c in t) { if (bones.TryGetValue(c.name, out var bt) && bt == c) order.Add(c.name); walk(c); } }
            walk(go.transform);
            foreach (string n in order) bones[n].SetPositionAndRotation(bind[n].P, bind[n].R);
            var local = new Dictionary<string, (Vector3, Quaternion)>();
            foreach (string n in order) local[n] = (bones[n].localPosition, bones[n].localRotation);

            var mesh = BuildMesh(name, m, order, rigid);
            Save(mesh, OUT + Ascii(name) + ".asset");
            var child = new GameObject("mesh");
            child.transform.SetParent(go.transform, false);
            var smr = child.AddComponent<SkinnedMeshRenderer>();
            var bl = new Transform[order.Count];
            for (int i = 0; i < bl.Length; i++) bl[i] = bones[order[i]];
            smr.sharedMesh = mesh; smr.bones = bl; smr.sharedMaterials = new Material[mesh.subMeshCount];
            smr.rootBone = bones.TryGetValue("Bip01 Pelvis", out var hip) ? hip : bones[order[0]];
            smr.updateWhenOffscreen = true;
            go.AddComponent<Animator>().applyRootMotion = false;
            return (go, bones, order, local);
        }

        /// <summary>Lưới skin theo thứ tự xương order, bindpose = S(1/u)·F·nghịch đảo bản cứng·S(u) như Jx2NpcImport; submesh theo subset</summary>
        static Mesh BuildMesh(string name, KMesh m, List<string> order, Dictionary<string, N.Matrix4x4> rigid)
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
            for (int i = 0; i < order.Count; i++) at[order[i]] = i;
            var poses = new Matrix4x4[order.Count];
            var F = new N.Matrix4x4(-1, 0, 0, 0, 0, 1, 0, 0, 0, 0, -1, 0, 0, 0, 0, 1);
            for (int i = 0; i < poses.Length; i++)
            {
                if (!rigid.TryGetValue(order[i], out var rg) || !N.Matrix4x4.Invert(rg, out var ri)) ri = N.Matrix4x4.Identity;
                var B = N.Matrix4x4.CreateScale(1 / UNIT) * F * ri * N.Matrix4x4.CreateScale(UNIT);
                poses[i] = new Matrix4x4(new Vector4(B.M11, B.M12, B.M13, B.M14), new Vector4(B.M21, B.M22, B.M23, B.M24), new Vector4(B.M31, B.M32, B.M33, B.M34), new Vector4(B.M41, B.M42, B.M43, B.M44));
            }
            var w = new List<(int Bone, float W)>[nv];
            for (int i = 0; i < nv; i++) w[i] = new List<(int, float)>(4);
            foreach (var b in m.Bones)
            {
                if (string.IsNullOrEmpty(b.Name) || !at.TryGetValue(b.Name, out int bi)) continue;
                for (int i = 0; i < b.Index.Length; i++) if (b.Index[i] >= 0 && b.Index[i] < nv && b.Weight[i] > 0) w[b.Index[i]].Add((bi, b.Weight[i]));
            }
            var bw = new BoneWeight[nv];
            for (int i = 0; i < nv; i++)
            {
                var l = w[i];
                l.Sort((x, y) => y.W.CompareTo(x.W));
                float sum = 0;
                for (int j = 0; j < l.Count && j < 4; j++) sum += l[j].W;
                if (sum <= 0) { bw[i].weight0 = 1; continue; }
                if (l.Count > 0) { bw[i].boneIndex0 = l[0].Bone; bw[i].weight0 = l[0].W / sum; }
                if (l.Count > 1) { bw[i].boneIndex1 = l[1].Bone; bw[i].weight1 = l[1].W / sum; }
                if (l.Count > 2) { bw[i].boneIndex2 = l[2].Bone; bw[i].weight2 = l[2].W / sum; }
                if (l.Count > 3) { bw[i].boneIndex3 = l[3].Bone; bw[i].weight3 = l[3].W / sum; }
            }
            // Lưới gốc cuốn mặt ngược chiều Unity; mỗi subset một submesh (ngựa gốc thường hai subset cùng một texture)
            int subs = Math.Max(1, m.Subsets);
            var lists = new List<int>[subs];
            for (int s = 0; s < subs; s++) lists[s] = new List<int>();
            for (int f = 0; f * 3 + 2 < m.Tri.Length; f++)
            {
                int s = f < m.Subset.Length ? Mathf.Clamp(m.Subset[f], 0, subs - 1) : 0;
                int a = m.Tri[f * 3], b = m.Tri[f * 3 + 1], c = m.Tri[f * 3 + 2];
                if (a < 0 || b < 0 || c < 0 || a >= nv || b >= nv || c >= nv) continue;
                lists[s].Add(a); lists[s].Add(c); lists[s].Add(b);
            }
            while (subs > 1 && lists[subs - 1].Count == 0) subs--;
            mesh.subMeshCount = subs;
            for (int s = 0; s < subs; s++) mesh.SetTriangles(lists[s], s);
            if (m.Normal != null) mesh.normals = ns; else mesh.RecalculateNormals();
            mesh.boneWeights = bw; mesh.bindposes = poses;
            mesh.RecalculateBounds();
            return mesh;
        }

        static void Pose(KAni a, int f, Dictionary<string, Transform> bones, List<string> order, Dictionary<string, (Vector3 P, Quaternion R)> local)
        {
            var at = new Dictionary<string, int>();
            for (int i = 0; i < a.Bones.Length; i++) if (!at.ContainsKey(a.Bones[i])) at[a.Bones[i]] = i;
            foreach (string n in order)
            {
                if (at.TryGetValue(n, out int bi))
                {
                    Jx2.Jx2.Rigid(a.World[bi][f], out var p, out var r, out _, out _);
                    bones[n].SetPositionAndRotation(V(p) * UNIT, Q(r));
                }
                else bones[n].SetLocalPositionAndRotation(local[n].P, local[n].R);
            }
        }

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

        /// <summary>Clip generic: đường cong localPosition, localRotation của mọi xương có trong tệp ani, đường dẫn tính từ gốc ngựa</summary>
        static AnimationClip Bake(KAni a, string name, bool loop, Transform root, Dictionary<string, Transform> bones, List<string> order,
            Dictionary<string, (Vector3 P, Quaternion R)> local)
        {
            var anim = new List<string>();
            var inAni = new HashSet<string>(a.Bones);
            foreach (string n in order) if (inAni.Contains(n)) anim.Add(n);
            var cur = new AnimationCurve[anim.Count * 7];
            for (int i = 0; i < cur.Length; i++) cur[i] = new AnimationCurve();
            var last = new Quaternion[anim.Count];
            float dt = Mathf.Max(0.001f, a.FrameMs / 1000f);
            for (int f = 0; f < a.Frames; f++)
            {
                Pose(a, f, bones, order, local);
                float t = f * dt;
                for (int i = 0; i < anim.Count; i++)
                {
                    var tr = bones[anim[i]];
                    var p = tr.localPosition; var q = tr.localRotation;
                    if (f > 0 && Quaternion.Dot(last[i], q) < 0) q = new Quaternion(-q.x, -q.y, -q.z, -q.w);
                    last[i] = q;
                    cur[i * 7].AddKey(t, p.x); cur[i * 7 + 1].AddKey(t, p.y); cur[i * 7 + 2].AddKey(t, p.z);
                    cur[i * 7 + 3].AddKey(t, q.x); cur[i * 7 + 4].AddKey(t, q.y); cur[i * 7 + 5].AddKey(t, q.z); cur[i * 7 + 6].AddKey(t, q.w);
                }
            }
            var clip = new AnimationClip { name = name, frameRate = Mathf.Max(1, Mathf.Round(1f / dt)) };
            string[] props = { "m_LocalPosition.x", "m_LocalPosition.y", "m_LocalPosition.z", "m_LocalRotation.x", "m_LocalRotation.y", "m_LocalRotation.z", "m_LocalRotation.w" };
            for (int i = 0; i < anim.Count; i++)
            {
                string path = AnimationUtility.CalculateTransformPath(bones[anim[i]], root);
                for (int j = 0; j < 7; j++)
                {
                    var c = Thin(cur[i * 7 + j], 0.0015f);
                    for (int x = 0; x < c.length; x++) { AnimationUtility.SetKeyLeftTangentMode(c, x, AnimationUtility.TangentMode.Linear); AnimationUtility.SetKeyRightTangentMode(c, x, AnimationUtility.TangentMode.Linear); }
                    AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve(path, typeof(Transform), props[j]), c);
                }
            }
            clip.EnsureQuaternionContinuity();
            var st = AnimationUtility.GetAnimationClipSettings(clip);
            st.loopTime = loop; st.stopTime = Mathf.Max(dt, (a.Frames - 1) * dt);
            AnimationUtility.SetAnimationClipSettings(clip, st);
            return clip;
        }
    }
}
