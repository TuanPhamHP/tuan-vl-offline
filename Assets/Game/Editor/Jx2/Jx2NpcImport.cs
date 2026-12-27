using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using LacKiem.Jx2;
using LacKiem.Runtime;
using UnityEditor;
using UnityEngine;
using N = System.Numerics;

namespace LacKiem.EditorTools
{
    /// <summary>
    /// Nhập model NPC, quái gốc của client JX2 offline (chủ dự án chốt dùng toàn bộ tài nguyên, 21/12/2026). Danh sách model lấy từ
    /// Tools/Jx2Gen/npc_models.tsv do Tools/Jx2Gen/gen_npcs.py sinh cùng Core/Data/Jx2Npcs.cs (mọi quái trong NpcSort của các map gốc và
    /// mọi NPC trong bảng tìm đường của client). Mỗi model một thư mục Assets/Game/Art/Jx2/npc/&lt;khóa&gt;/: &lt;khóa&gt;.asset (lưới, các clip
    /// generic là asset con) và &lt;khóa&gt;.prefab (khung xương, SkinnedMeshRenderer không vật liệu, Animator không avatar, Jx2ActorData).
    /// Texture TGA gốc chép một lần vào Assets/Game/Art/Jx2/npc/tex/ (giữ cỡ gốc, model cùng texture dùng chung).
    /// Cách dựng khung, bindpose, đảo chiều cuốn mặt, quay nửa vòng giống Jx2HeroImport; khác ở chỗ khung xương giữ generic (Biped người,
    /// Bone01… của thú) và clip nướng thành đường cong localPosition, localRotation của từng xương từ ma trận thế giới của tệp ani.
    /// Vai động tác theo bảng hành động NPC của client (settings b531ab8c): đứng 站立01, đi 行走01, chạy 行走02, đánh 攻击00/攻击01,
    /// trúng đòn 被击01, chết 被击03; thiếu thì lấy động tác gần nhất. Menu LacKiem/JX2/Nhập NPC và quái; dòng lệnh
    /// -executeMethod LacKiem.EditorTools.Jx2NpcImport.Import [-jx2npc-keys k1,k2] [-jx2npc-maps 100,105] [-jx2npc-force].
    /// Model đã có prefab thì bỏ qua (trừ khi -jx2npc-force). Kết quả không lên git (Assets/Game/Art/Jx2/ đã gitignore). Lưới tĩnh không có xương
    /// (vật dựng) dựng với một xương gốc giả và clip đứng hằng số (BuildStatic).
    /// </summary>
    public static class Jx2NpcImport
    {
        const float UNIT = 0.01f;
        static string Tsv => Path.GetFullPath(Path.Combine(Application.dataPath, "../Tools/Jx2Gen/npc_models.tsv"));
        const string TEX = Jx2NpcKit.DIR + "tex/";

        /// <summary>Vai động tác (theo HeroMotion) → tên động tác gốc dạng hex GBK, xét lần lượt; sau đó thử tiền tố cùng loại</summary>
        static readonly (string Role, string[] Exact, string Prefix)[] ROLES =
        {
            ("dung", new[] { "d5bec1a23031", "d5bec1a23032" }, "d5bec1a2"),                     // 站立01, 站立02
            ("noi", new[] { "d5bec1a23032", "d5bec1a23031" }, "d5bec1a2"),                      // nói chuyện: 站立02 (động tác phụ của NPC)
            ("di", new[] { "d0d0d7df3031", "d0d0d7df3032" }, "d0d0d7df"),                       // 行走01
            ("chay", new[] { "d0d0d7df3032", "b1bcc5dc", "d0d0d7df3031" }, "d0d0d7df"),         // 行走02, 奔跑
            ("chem", new[] { "b9a5bbf73030", "b9a5bbf73031", "b9a5bbf73032" }, "b9a5bbf7"),     // 攻击00
            ("dam_1", new[] { "b9a5bbf73030", "b9a5bbf73031" }, "b9a5bbf7"),
            ("dam_2", new[] { "b9a5bbf73031", "b9a5bbf73030" }, "b9a5bbf7"),                    // 攻击01
            ("phong", new[] { "b9a5bbf73031", "b9a5bbf73032", "b9a5bbf73030" }, "b9a5bbf7"),
            ("trung_1", new[] { "b1bbbbf73031", "b1bbbbf73032" }, null),                        // 被击01
            ("trung_2", new[] { "b1bbbbf73032", "b1bbbbf73031" }, null),
            ("chet", new[] { "b1bbbbf73033", "cbc0cdf6" }, null),                               // 被击03, 死亡
        };
        static readonly HashSet<string> LOOP = new HashSet<string> { "dung", "noi", "di", "chay" };

        static Vector3 V(N.Vector3 v) => new Vector3(-v.X, v.Y, -v.Z);
        static Quaternion Q(N.Quaternion q) => new Quaternion(0, 1, 0, 0) * new Quaternion(q.X, q.Y, q.Z, q.W);

        sealed class Row { public string Key, Mesh, Ani, Mtl, First, Kind, Names; public string[] Tex; }

        [MenuItem("LacKiem/JX2/Nhập NPC và quái")]
        public static void Menu() => Run(Environment.GetCommandLineArgs());

        /// <summary>Cho -executeMethod (batchmode -quit)</summary>
        public static void Import() => Run(Environment.GetCommandLineArgs());

        static string Arg(string[] a, string k) { int i = Array.IndexOf(a, k); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }

        static void Run(string[] args)
        {
            string root = Jx2HeroImport.Root;
            if (!Directory.Exists(root)) { Debug.LogWarning("[JX2] Không thấy dữ liệu gốc ở " + root); return; }
            if (!File.Exists(Tsv)) { Debug.LogWarning("[JX2] Thiếu " + Tsv + " (chạy python3 -I Tools/Jx2Gen/gen_npcs.py)"); return; }
            var keys = Arg(args, "-jx2npc-keys")?.Split(','); var maps = Arg(args, "-jx2npc-maps")?.Split(',');
            bool force = Array.IndexOf(args, "-jx2npc-force") >= 0;
            var rows = new List<Row>();
            foreach (var line in File.ReadAllLines(Tsv))
            {
                if (line.StartsWith("#", StringComparison.Ordinal)) continue;
                var c = line.Split('\t');
                if (c.Length < 8) continue;
                var r = new Row { Key = c[0], Mesh = c[1], Ani = c[2], Mtl = c[3], Tex = c[4].Split(';'), First = c[5], Kind = c[6], Names = c[7] };
                if (keys != null && Array.IndexOf(keys, r.Key) < 0) continue;
                if (maps != null && Array.IndexOf(maps, r.First) < 0) continue;
                if (!force && File.Exists(Jx2NpcKit.PrefabPath(r.Key))) continue;
                rows.Add(r);
            }
            Debug.Log($"[JX2] Nhập {rows.Count} model NPC, quái");
            if (rows.Count == 0) return;
            var t0 = DateTime.Now;
            try
            {
                EditorUtility.DisplayProgressBar("JX2", "Đọc danh mục tệp", 0.02f);
                var store = new Jx2Store(root);
                // Chép texture trước rồi nhập một lượt (nhập từng tệp trong vòng lặp chậm hơn nhiều)
                Directory.CreateDirectory(TEX);
                int copied = 0;
                foreach (var r in rows) foreach (var t in r.Tex) if (!string.IsNullOrEmpty(t) && CopyTex(store, t)) copied++;
                if (copied > 0) AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
                int ok = 0, fail = 0;
                for (int i = 0; i < rows.Count; i++)
                {
                    var r = rows[i];
                    if (i % 5 == 0) EditorUtility.DisplayProgressBar("JX2", $"Dựng {r.Key} ({i}/{rows.Count})", (float)i / rows.Count);
                    try { if (Build(store, r)) ok++; else fail++; }
                    catch (Exception e) { fail++; Debug.LogWarning($"[JX2] Bỏ model {r.Key} ({r.Names}): {e.Message}"); }
                }
                AssetDatabase.SaveAssets();
                Debug.Log($"[JX2] Xong: {ok} model, lỗi {fail}, {copied} texture mới, {(DateTime.Now - t0).TotalSeconds:0} giây");
            }
            catch (Exception e) { Debug.LogError("[JX2] Nhập NPC lỗi: " + e); }
            finally { EditorUtility.ClearProgressBar(); }
        }

        /// <summary>Tên tệp texture trong dự án: thư mục gốc (đã bỏ \image\) nối tên tệp, chữ thường, chỉ ASCII</summary>
        static string TexPath(string src)
        {
            var parts = src.Replace('/', '\\').Trim('\\').Split('\\');
            var sb = new StringBuilder();
            for (int i = 1; i < parts.Length; i++)
            {
                string p = parts[i].ToLowerInvariant();
                if (i == parts.Length - 1) p = Path.GetFileNameWithoutExtension(p);
                if (p == "texture" || p == "tex") continue;
                if (sb.Length > 0) sb.Append('_');
                foreach (char ch in p) sb.Append(ch < 128 && (char.IsLetterOrDigit(ch) || ch == '_' || ch == '-') ? ch : 'x');
            }
            return TEX + sb + ".tga";
        }

        static bool CopyTex(Jx2Store store, string src)
        {
            string tp = TexPath(src);
            if (File.Exists(tp)) return false;
            byte[] d = store.Read(src);
            if (d == null) { Debug.LogWarning("[JX2] Thiếu texture " + src); return false; }
            // Texture nén UCL NRV2B (u32 2, u32 cỡ gốc) bung trước khi ghi, không thì Unity không đọc được TGA
            File.WriteAllBytes(tp, Jx2.Jx2.Unpack(d));
            return true;
        }

        static void Save(UnityEngine.Object o, string path)
        {
            if (File.Exists(path)) AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(o, path);
        }

        static bool Build(Jx2Store store, Row r)
        {
            byte[] md = store.Read(r.Mesh) ?? throw new FileNotFoundException(r.Mesh);
            var m = Jx2.Jx2.Mesh(md);
            // Lưới tĩnh không có xương (vật dựng: 圣火台 lò của Thông Thiên Đỉnh, 盛世火炬台 Hỏa Long Đỉnh, 天元法阵石柱 thạch trụ): dựng như model một xương
            if (m.Bones.Length == 0) return BuildStatic(r, m);
            byte[] ad = store.Read(r.Ani) ?? throw new FileNotFoundException(r.Ani);
            var anis = Jx2.Jx2.AniAll(ad);
            if (anis.Count == 0) throw new InvalidDataException("tệp ani không có động tác");

            // Khung xương: tư thế gốc của từng xương là bản cứng của nghịch đảo ma trận Offset
            var bind = new Dictionary<string, (Vector3 P, Quaternion R)>();
            var rigid = new Dictionary<string, N.Matrix4x4>();
            var parent = new Dictionary<string, string>();
            foreach (var b in m.Bones)
            {
                if (string.IsNullOrEmpty(b.Name) || bind.ContainsKey(b.Name)) continue;
                if (!N.Matrix4x4.Invert(b.Offset, out var w)) w = N.Matrix4x4.Identity;
                Jx2.Jx2.Rigid(w, out var p, out var q, out _, out _);
                bind[b.Name] = (V(p) * UNIT, Q(q)); parent[b.Name] = b.Parent;
                rigid[b.Name] = N.Matrix4x4.CreateFromQuaternion(q) * N.Matrix4x4.CreateTranslation(p);
            }
            var go = new GameObject(r.Key);
            try
            {
                var bones = new Dictionary<string, Transform>();
                foreach (string n in bind.Keys) bones[n] = new GameObject(n).transform;
                foreach (var kv in bones)
                {
                    // Cha không có trong lưới hoặc vòng cha con (dữ liệu hỏng) thì treo thẳng vào gốc
                    Transform pt = parent.TryGetValue(kv.Key, out string pn) && pn != kv.Key && bones.TryGetValue(pn, out var t) ? t : go.transform;
                    if (pt != go.transform && pt.IsChildOf(kv.Value)) pt = go.transform;
                    kv.Value.SetParent(pt, false);
                }
                var order = new List<string>();
                void walk(Transform t) { foreach (Transform c in t) { if (bones.ContainsKey(c.name) && bones[c.name] == c) order.Add(c.name); walk(c); } }
                walk(go.transform);
                foreach (string n in order) bones[n].SetPositionAndRotation(bind[n].P, bind[n].R);
                var bindLocal = new Dictionary<string, (Vector3, Quaternion)>();
                foreach (string n in order) bindLocal[n] = (bones[n].localPosition, bones[n].localRotation);

                string dir = Jx2NpcKit.DIR + r.Key + "/";
                Directory.CreateDirectory(dir);
                var mesh = BuildMesh(r.Key, m, order, rigid);
                Save(mesh, dir + r.Key + ".asset");

                var child = new GameObject("mesh");
                child.transform.SetParent(go.transform, false);
                var smr = child.AddComponent<SkinnedMeshRenderer>();
                var bl = new Transform[order.Count];
                for (int k = 0; k < bl.Length; k++) bl[k] = bones[order[k]];
                smr.sharedMesh = mesh; smr.bones = bl; smr.sharedMaterials = new Material[mesh.subMeshCount];
                smr.rootBone = bones[order[0]];
                go.AddComponent<Animator>().applyRootMotion = false;

                // Clip theo vai: mỗi động tác gốc nướng một lần, vai dùng chung clip
                var byKey = new Dictionary<string, KAni>();
                foreach (var a in anis) { string k = Hex(a.Name); if (!byKey.ContainsKey(k)) byKey[k] = a; }
                var baked = new Dictionary<KAni, AnimationClip>();
                var roles = new List<string>(); var clips = new List<AnimationClip>();
                foreach (var (role, exact, prefix) in ROLES)
                {
                    KAni a = null;
                    foreach (var x in exact) if (byKey.TryGetValue(x, out a)) break;
                    if (a == null && prefix != null) foreach (var kv in byKey) if (kv.Key.StartsWith(prefix, StringComparison.Ordinal)) { a = kv.Value; break; }
                    if (a == null) continue;
                    if (!baked.TryGetValue(a, out var clip))
                    {
                        clip = Bake(a, role + " " + Hex(a.Name), LOOP.Contains(role), go.transform, bones, order, bindLocal);
                        baked[a] = clip;
                        AssetDatabase.AddObjectToAsset(clip, mesh);
                    }
                    roles.Add(role); clips.Add(clip);
                }
                if (clips.Count == 0)
                {
                    // Tệp ani không có tên động tác quen: lấy động tác đầu làm dáng đứng
                    var clip = Bake(anis[0], "dung", true, go.transform, bones, order, bindLocal);
                    AssetDatabase.AddObjectToAsset(clip, mesh); roles.Add("dung"); clips.Add(clip);
                }

                // Đo chiều cao ở khung đầu của động tác đứng
                var idle = baked.Count > 0 ? FirstOf(byKey, ROLES[0]) ?? anis[0] : anis[0];
                Pose(idle, 0, bones, order, bindLocal);
                var tmp = new Mesh(); smr.BakeMesh(tmp, true);
                var bb = tmp.bounds; UnityEngine.Object.DestroyImmediate(tmp);

                var data = go.AddComponent<Jx2ActorData>();
                data.Roles = roles.ToArray(); data.Clips = clips.ToArray();
                data.Height = Mathf.Max(0.05f, bb.max.y); data.Length = Mathf.Max(0.05f, Mathf.Max(bb.size.z, bb.size.x * 0.6f));
                var texs = new Texture2D[mesh.subMeshCount];
                for (int k = 0; k < texs.Length; k++)
                {
                    string src = k < r.Tex.Length && r.Tex[k].Length > 0 ? r.Tex[k] : r.Tex.Length > 0 ? r.Tex[0] : "";
                    texs[k] = src.Length > 0 ? AssetDatabase.LoadAssetAtPath<Texture2D>(TexPath(src)) : null;
                }
                data.Tex = texs;
                AssetDatabase.SaveAssets();
                PrefabUtility.SaveAsPrefabAsset(go, Jx2NpcKit.PrefabPath(r.Key));
                return true;
            }
            finally { UnityEngine.Object.DestroyImmediate(go); }
        }

        /// <summary>
        /// Lưới tĩnh không có xương: một xương gốc giả ("goc", tư thế bản cứng đơn vị nên quay nửa vòng như mọi xương) giữ mọi đỉnh với trọng số 1
        /// (BuildMesh cho đỉnh không trọng số về xương 0), một clip đứng hằng số; prefab cùng dạng model có xương nên renderer, gói web dùng như cũ
        /// </summary>
        static bool BuildStatic(Row r, KMesh m)
        {
            var go = new GameObject(r.Key);
            try
            {
                var bone = new GameObject("goc").transform; bone.SetParent(go.transform, false);
                bone.SetPositionAndRotation(Vector3.zero, Q(N.Quaternion.Identity));
                var order = new List<string> { "goc" };
                string dir = Jx2NpcKit.DIR + r.Key + "/";
                Directory.CreateDirectory(dir);
                var mesh = BuildMesh(r.Key, m, order, new Dictionary<string, N.Matrix4x4> { ["goc"] = N.Matrix4x4.Identity });
                Save(mesh, dir + r.Key + ".asset");
                var child = new GameObject("mesh"); child.transform.SetParent(go.transform, false);
                var smr = child.AddComponent<SkinnedMeshRenderer>();
                smr.sharedMesh = mesh; smr.bones = new[] { bone }; smr.rootBone = bone; smr.sharedMaterials = new Material[mesh.subMeshCount];
                go.AddComponent<Animator>().applyRootMotion = false;
                // Clip đứng hằng số: xương gốc giữ nguyên tư thế
                var clip = new AnimationClip { name = "dung tĩnh", frameRate = 18 };
                string[] props = { "m_LocalPosition.x", "m_LocalPosition.y", "m_LocalPosition.z", "m_LocalRotation.x", "m_LocalRotation.y", "m_LocalRotation.z", "m_LocalRotation.w" };
                var lp = bone.localPosition; var lq = bone.localRotation;
                float[] val = { lp.x, lp.y, lp.z, lq.x, lq.y, lq.z, lq.w };
                for (int j = 0; j < 7; j++) AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("goc", typeof(Transform), props[j]), AnimationCurve.Constant(0, 1, val[j]));
                var st = AnimationUtility.GetAnimationClipSettings(clip); st.loopTime = true; st.stopTime = 1; AnimationUtility.SetAnimationClipSettings(clip, st);
                AssetDatabase.AddObjectToAsset(clip, mesh);
                var tmp = new Mesh(); smr.BakeMesh(tmp, true); var bb = tmp.bounds; UnityEngine.Object.DestroyImmediate(tmp);
                var data = go.AddComponent<Jx2ActorData>();
                data.Roles = new[] { "dung" }; data.Clips = new[] { clip };
                data.Height = Mathf.Max(0.05f, bb.max.y); data.Length = Mathf.Max(0.05f, Mathf.Max(bb.size.z, bb.size.x * 0.6f));
                var texs = new Texture2D[mesh.subMeshCount];
                for (int k = 0; k < texs.Length; k++)
                {
                    string src = k < r.Tex.Length && r.Tex[k].Length > 0 ? r.Tex[k] : r.Tex.Length > 0 ? r.Tex[0] : "";
                    texs[k] = src.Length > 0 ? AssetDatabase.LoadAssetAtPath<Texture2D>(TexPath(src)) : null;
                }
                data.Tex = texs;
                AssetDatabase.SaveAssets();
                PrefabUtility.SaveAsPrefabAsset(go, Jx2NpcKit.PrefabPath(r.Key));
                Debug.Log($"[JX2] {r.Key} ({r.Names}): lưới tĩnh, dựng một xương gốc, cao {data.Height:0.00}");
                return true;
            }
            finally { UnityEngine.Object.DestroyImmediate(go); }
        }

        static KAni FirstOf(Dictionary<string, KAni> byKey, (string Role, string[] Exact, string Prefix) role)
        {
            foreach (var x in role.Exact) if (byKey.TryGetValue(x, out var a)) return a;
            if (role.Prefix != null) foreach (var kv in byKey) if (kv.Key.StartsWith(role.Prefix, StringComparison.Ordinal)) return kv.Value;
            return null;
        }

        /// <summary>Tên động tác (đã giải mã bằng Jx2.Gbk) về hex của byte gốc, để so mà không phụ thuộc máy có bảng mã 936 không</summary>
        static string Hex(string name)
        {
            var b = Jx2.Jx2.Gbk.GetBytes(name ?? "");
            var sb = new StringBuilder(b.Length * 2);
            foreach (var x in b) sb.Append(x.ToString("x2"));
            return sb.ToString();
        }

        /// <summary>
        /// Lưới skin theo thứ tự xương order. Xương trong game là bản cứng của xương gốc nên bindpose = S(1/u)·F·nghịch đảo bản cứng·S(u)
        /// (công thức của Jx2HeroImport với một mảnh lưới: Offset·D rút gọn còn nghịch đảo bản cứng), F quay nửa vòng. Submesh theo subset.
        /// </summary>
        internal static Mesh BuildMesh(string name, KMesh m, List<string> order, Dictionary<string, N.Matrix4x4> rigid)
        {
            int nv = m.Pos.Length;
            var mesh = new Mesh { name = name };
            if (nv > 65000) mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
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
                if (!N.Matrix4x4.Invert(rigid[order[i]], out var ri)) ri = N.Matrix4x4.Identity;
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
                for (int k = 0; k < l.Count && k < 4; k++) sum += l[k].W;
                if (sum <= 0) { bw[i].weight0 = 1; continue; }
                if (l.Count > 0) { bw[i].boneIndex0 = l[0].Bone; bw[i].weight0 = l[0].W / sum; }
                if (l.Count > 1) { bw[i].boneIndex1 = l[1].Bone; bw[i].weight1 = l[1].W / sum; }
                if (l.Count > 2) { bw[i].boneIndex2 = l[2].Bone; bw[i].weight2 = l[2].W / sum; }
                if (l.Count > 3) { bw[i].boneIndex3 = l[3].Bone; bw[i].weight3 = l[3].W / sum; }
            }
            // Mặt theo subset (mỗi subset một vật liệu trong mtl); lưới gốc cuốn mặt ngược chiều Unity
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
            // Bỏ subset rỗng ở cuối cho đỡ vật liệu thừa
            while (subs > 1 && lists[subs - 1].Count == 0) subs--;
            mesh.subMeshCount = subs;
            for (int s = 0; s < subs; s++) mesh.SetTriangles(lists[s], s);
            if (m.Normal != null) mesh.normals = ns; else mesh.RecalculateNormals();
            mesh.boneWeights = bw; mesh.bindposes = poses;
            mesh.RecalculateBounds();
            return mesh;
        }

        /// <summary>Đặt khung xương theo khung f của động tác: xương có trong tệp ani lấy ma trận thế giới (bỏ tỉ lệ), xương khác giữ tư thế gốc</summary>
        internal static void Pose(KAni a, int f, Dictionary<string, Transform> bones, List<string> order, Dictionary<string, (Vector3 P, Quaternion R)> bindLocal)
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
                else bones[n].SetLocalPositionAndRotation(bindLocal[n].P, bindLocal[n].R);
            }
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

        /// <summary>Nướng một động tác thành clip generic: đường cong localPosition, localRotation của mọi xương có trong tệp ani</summary>
        internal static AnimationClip Bake(KAni a, string name, bool loop, Transform root, Dictionary<string, Transform> bones, List<string> order,
            Dictionary<string, (Vector3 P, Quaternion R)> bindLocal)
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
                Pose(a, f, bones, order, bindLocal);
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
                    var c = Thin(cur[i * 7 + j], j < 3 ? 0.002f : 0.0025f);
                    for (int k = 0; k < c.length; k++) { AnimationUtility.SetKeyLeftTangentMode(c, k, AnimationUtility.TangentMode.Linear); AnimationUtility.SetKeyRightTangentMode(c, k, AnimationUtility.TangentMode.Linear); }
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
