using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using LacKiem.Jx2;
using LacKiem.Runtime;
using UnityEditor;
using UnityEngine;
using N = System.Numerics;

namespace LacKiem.EditorTools
{
    /// <summary>
    /// Nhập thú cưỡi đặc biệt của client JX2 (docs/thiet-ke/thu-cuoi.md mục 12): mỗi kiểu thú (MountDef.Kind, thư mục động tác AniPath của
    /// bảng 特殊坐骑动作路径表) một <see cref="Jx2MountSet"/> ở <see cref="Jx2Mounts.AssetOf"/>. Kiểu hiển thị của từng thú (MountDef.Model)
    /// tra ở bảng hiển thị thú cưỡi ghép ba nhánh client (<see cref="Jx2HorseImport.Table"/>) ra lưới \image\player\&lt;mesh&gt; và mtl.
    /// Khung xương dựng riêng theo trường cha trong lưới như Jx2NpcImport (khung thú khác khung Biped ngựa, và vài lưới thú cũng đặt
    /// tên xương Bip01… nên không gộp thú với người vào một cây). Động tác con thú ở \image\player&lt;AniPath&gt;\&lt;tên&gt;.ani: nhóm cũ gộp cả
    /// xương người cưỡi trong một tệp, nướng lọc theo cây xương của lưới là đủ; lưới cùng khung dùng chung clip. Động tác người cưỡi ở
    /// \image\player\&lt;MA_STD|FM_SEX&gt;&lt;AniPath&gt;\&lt;tên&gt;.ani nướng thành clip Humanoid trên prefab người đã nhập (Jx2HeroImport), đã mang
    /// độ cao chỗ ngồi. Bắt đầu với động tác tay không (đứng, đi, chạy, bị đánh, chết); kiểu có thú không ẩn vũ khí lấy thêm đứng, đi,
    /// chạy theo từng loại vũ khí. Texture chép vào <see cref="TEX"/> (bung UCL nếu nén). Kết quả không lên git.
    /// Menu LacKiem/JX2/Nhập thú cưỡi đặc biệt; dòng lệnh -executeMethod LacKiem.EditorTools.Jx2MountImport.Import
    /// [-jx2mount-batch 0|1|2] [-jx2mount-kinds qilin,hu1] [-jx2mount-force] [-jx2mount-norider].
    /// </summary>
    public static class Jx2MountImport
    {
        const float UNIT = 0.01f;
        const string DIR = "\\image\\player\\";
        public const string TEX = Jx2Mounts.DIR + "tex/";

        /// <summary>
        /// Lượt nhập theo thứ tự ưu tiên (mục 12.2; web vẫn mỗi kiểu một gói): 0 phi kiếm, hổ báo, Kỳ Lân và các kiểu nhiều thú; 1 kiểu cũ ít
        /// thú (hươu, Cổ Dương, lạc đà, xe, Chiến Tượng…); 2 mèo, trâu Tân Sửu, kỳ thú, hổ VIP, phi kiếm mới. Kiểu không có trong danh sách
        /// rơi vào lượt 2
        /// </summary>
        public static readonly string[][] BATCH =
        {
            new[] { "yujian", "hu1", "qilin", "maoniu", "tuzi", "shizi", "lianhuazuo", "xianhe", "maolv", "caonima", "NianShou", "baizelingshou",
                    "shengdanmache", "jiuweihu", "jiuweihu01", "jiuweihu03" },
            new[] { "tuzi1", "tuzi2", "lu", "guyangshou", "luotuo", "baiyangxiaomie", "hu", "wolf", "Shengdanlu", "bixie", "xiang", "xueqiao1",
                    "xueqiao2", "xueqiao3", "xueqiao4", "feiyuan", "shihuangzuojia", "shihuangzhanche", "muniuliuma", "xiniu", "jinjiaheishan",
                    "xiongmao", "niu", "dujiaoshou" },
        };

        /// <summary>Động tác tay không của con thú và người cưỡi (mọi kiểu)</summary>
        static readonly string[] BARE = { "骑马空手站立", "骑马空手行走", "骑马空手奔跑", "骑马空手被击", "骑马被击", "骑马死亡", "骑马空手死亡", "骑马空手战斗站立" };
        /// <summary>Loại vũ khí của động tác cưỡi (HeroMotion.RSET): kiểu có thú không ẩn vũ khí lấy thêm đứng, đi, chạy của từng loại</summary>
        static readonly string[] ARMS = { "单手类", "双手类", "双手类法师", "双刀", "枪", "弓", "琴" };
        static readonly string[] ACTS = { "站立", "行走", "奔跑" };
        /// <summary>Dáng người của game và thư mục động tác JX2 tương ứng (Jx2HeroImport.BODY_LIST)</summary>
        static readonly (string Body, string Dir)[] BODIES = { ("nam_std", "MA_STD"), ("nu_sex", "FM_SEX") };

        static Vector3 V(N.Vector3 v) => new Vector3(-v.X, v.Y, -v.Z);
        static Quaternion Q(N.Quaternion q) => new Quaternion(0, 1, 0, 0) * new Quaternion(q.X, q.Y, q.Z, q.W);

        [MenuItem("LacKiem/JX2/Nhập thú cưỡi đặc biệt")]
        public static void Menu() => Run(Environment.GetCommandLineArgs());

        /// <summary>Cho -executeMethod (batchmode -quit)</summary>
        public static void Import() => Run(Environment.GetCommandLineArgs());

        static string Arg(string[] a, string k) { int i = Array.IndexOf(a, k); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }

        /// <summary>Lượt nhập của kiểu kind (0, 1, 2)</summary>
        public static int BatchOf(string kind)
        {
            for (int i = 0; i < BATCH.Length; i++) if (Array.IndexOf(BATCH[i], kind) >= 0) return i;
            return BATCH.Length;
        }

        /// <summary>Kiểu thú → các kiểu hiển thị (theo thứ tự bảng ngựa) và có thú nào không ẩn vũ khí</summary>
        public static Dictionary<string, (List<string> Models, bool Armed)> Kinds()
        {
            var r = new Dictionary<string, (List<string>, bool)>();
            foreach (var m in LacKiem.Data.Mounts.ALL)
            {
                if (string.IsNullOrEmpty(m.Kind)) continue;
                if (!r.TryGetValue(m.Kind, out var v)) v = (new List<string>(), false);
                if (!v.Item1.Contains(m.Model)) v.Item1.Add(m.Model);
                r[m.Kind] = (v.Item1, v.Item2 || !m.HideWeapon);
            }
            return r;
        }

        static void Run(string[] args)
        {
            string root = Jx2HeroImport.Root;
            if (!Directory.Exists(root)) { Debug.LogWarning("[JX2] Không thấy dữ liệu gốc ở " + root); return; }
            var only = Arg(args, "-jx2mount-kinds")?.Split(',');
            string bs = Arg(args, "-jx2mount-batch"); int batch = bs != null && int.TryParse(bs, out var bi) ? bi : -1;
            bool force = Array.IndexOf(args, "-jx2mount-force") >= 0, rider = Array.IndexOf(args, "-jx2mount-norider") < 0;
            var kinds = Kinds();
            var todo = new List<string>();
            foreach (var k in kinds.Keys)
            {
                if (only != null && Array.IndexOf(only, k) < 0) continue;
                if (only == null && batch >= 0 && BatchOf(k) != batch) continue;
                if (!force && File.Exists(Jx2Mounts.AssetOf(k))) continue;
                todo.Add(k);
            }
            Debug.Log($"[JX2] Nhập {todo.Count} kiểu thú cưỡi đặc biệt: {string.Join(", ", todo)}");
            if (todo.Count == 0) return;
            var t0 = DateTime.Now;
            try
            {
                EditorUtility.DisplayProgressBar("JX2", "Đọc danh mục tệp", 0.02f);
                var store = new Jx2Store(root);
                var table = Jx2HorseImport.Table(root);
                Directory.CreateDirectory(TEX);
                var riders = rider ? RiderRigs() : new List<RiderRig>();
                int ok = 0, fail = 0, models = 0;
                for (int i = 0; i < todo.Count; i++)
                {
                    var k = todo[i];
                    EditorUtility.DisplayProgressBar("JX2", $"Dựng thú cưỡi {k} ({i}/{todo.Count})", (float)i / todo.Count);
                    try { int n = BuildKind(store, table, k, kinds[k].Models, kinds[k].Armed, riders); if (n > 0) { ok++; models += n; } else fail++; }
                    catch (Exception e) { fail++; Debug.LogWarning($"[JX2] Bỏ kiểu thú cưỡi {k}: {e}"); }
                }
                foreach (var r in riders) UnityEngine.Object.DestroyImmediate(r.Go);
                AssetDatabase.SaveAssets();
                Debug.Log($"[JX2] Thú cưỡi đặc biệt xong: {ok} kiểu, {models} kiểu hiển thị, lỗi {fail}, {(DateTime.Now - t0).TotalSeconds:0} giây");
            }
            catch (Exception e) { Debug.LogError("[JX2] Nhập thú cưỡi lỗi: " + e); }
            finally { EditorUtility.ClearProgressBar(); }
        }

        static void Save(UnityEngine.Object o, string path)
        {
            if (File.Exists(path)) AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(o, path);
        }

        /// <summary>Khóa tệp ASCII của một kiểu hiển thị (tên gốc là chữ Hán): mã băm tên như tên tệp trong gói</summary>
        static string Key(string model) => "m" + Jx2.Jx2.Hash(model).ToString("x8");

        static string TexPath(string file)
        {
            var sb = new System.Text.StringBuilder();
            foreach (char ch in Path.GetFileNameWithoutExtension(file).ToLowerInvariant()) sb.Append(ch < 128 && (char.IsLetterOrDigit(ch) || ch == '_' || ch == '-') ? ch : 'x');
            return TEX + sb + "_" + Jx2.Jx2.Hash(file).ToString("x8").Substring(0, 4) + ".tga";
        }

        /// <summary>Chép texture theo tên tệp của mtl (tìm ở Jx2HorseImport.TEX_DIRS), bung UCL nếu nén; trả đường dẫn trong dự án, thiếu thì null</summary>
        static string CopyTex(Jx2Store store, string file)
        {
            string tp = TexPath(file);
            if (File.Exists(tp)) return tp;
            byte[] d = null;
            foreach (var dir in Jx2HorseImport.TEX_DIRS) if ((d = store.Read(dir + file)) != null) break;
            if (d == null) { Debug.LogWarning("[JX2] Thiếu texture thú cưỡi " + file); return null; }
            File.WriteAllBytes(tp, Jx2.Jx2.Unpack(d));
            return tp;
        }

        /// <summary>Đọc một tệp động tác (một clip; tệp gộp nhiều clip thì lấy clip đầu); thiếu hay hỏng thì null</summary>
        static KAni ReadAni(Jx2Store store, string path)
        {
            byte[] d = store.Read(path);
            if (d == null) return null;
            try { return Jx2.Jx2.Ani(d); }
            catch { try { var l = Jx2.Jx2.AniAll(d); return l.Count > 0 ? l[0] : null; } catch { return null; } }
        }

        /// <summary>Tên động tác cần cho một kiểu: tay không, cộng đứng, đi, chạy theo vũ khí nếu có thú không ẩn vũ khí</summary>
        static List<string> NamesFor(bool armed)
        {
            var r = new List<string>(BARE);
            if (!armed) return r;
            foreach (var a in ARMS) foreach (var act in ACTS) r.Add("骑马" + a + act);
            foreach (var act in ACTS) r.Add("双持匕首骑马" + act);
            r.Add("骑马枪被击"); r.Add("骑马弓被击");
            return r;
        }

        /// <summary>Dựng một kiểu thú: mọi kiểu hiển thị, clip con thú, clip người cưỡi; trả số kiểu hiển thị dựng được</summary>
        static int BuildKind(Jx2Store store, Dictionary<string, (string Mesh, string Mtl)> table, string kind, List<string> models, bool armed, List<RiderRig> riders)
        {
            string dir = Jx2Mounts.DIR + kind + "/";
            Directory.CreateDirectory(dir + "anim");
            var names = NamesFor(armed);
            var anis = new List<(string Name, KAni A)>();
            foreach (var n in names) { var a = ReadAni(store, DIR + kind + "\\" + n + ".ani"); if (a != null && a.Frames > 0) anis.Add((n, a)); }
            if (anis.Count == 0) { Debug.LogWarning($"[JX2] Kiểu thú cưỡi {kind} không có động tác ở {DIR}{kind}\\"); return 0; }

            // Texture của mọi kiểu hiển thị chép trước rồi nhập một lượt
            var mtlOf = new Dictionary<string, List<string>>();
            int copied = 0;
            foreach (var model in models)
            {
                if (!table.TryGetValue(model, out var row)) continue;
                byte[] mtl = store.Read(DIR + row.Mtl);
                // Texture theo vật liệu (tập mặt) của LTAM; không đọc được cấu trúc thì danh sách lớp như bộ nhập ngựa
                var tn = mtl != null ? Jx2.Jx2.MtlMaterials(mtl) ?? Jx2.Jx2.MtlTextures(mtl) : new List<string>();
                mtlOf[model] = tn;
                foreach (var t in tn) { if (t == null) continue; string tp = TexPath(t); if (!File.Exists(tp) && CopyTex(store, t) != null) copied++; }
            }
            if (copied > 0) AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            var outModels = new List<Jx2MountSet.Model>();
            // Clip theo khung (lưới cùng tên xương, cùng cha dùng chung clip)
            var clipsBySig = new Dictionary<string, (string[] Names, AnimationClip[] Clips)>();
            foreach (var model in models)
            {
                if (!table.TryGetValue(model, out var row)) { Debug.LogWarning($"[JX2] {kind}: kiểu {model} không có trong bảng hiển thị"); continue; }
                byte[] md = store.Read(DIR + row.Mesh);
                if (md == null) { Debug.LogWarning($"[JX2] {kind}: thiếu lưới {row.Mesh} của {model}"); continue; }
                var m = Jx2.Jx2.Mesh(md);
                if (m.Bones.Length == 0) { Debug.LogWarning($"[JX2] {kind}: lưới {row.Mesh} không có xương"); continue; }
                var go = Skeleton(m, out var bones, out var order, out var bindLocal, out var rigid, out string sig);
                try
                {
                    string key = Key(model);
                    var mesh = Jx2NpcImport.BuildMesh(key, m, order, rigid);
                    Save(mesh, dir + key + ".asset");
                    var child = new GameObject("mesh");
                    child.transform.SetParent(go.transform, false);
                    var smr = child.AddComponent<SkinnedMeshRenderer>();
                    var bl = new Transform[order.Count];
                    for (int i = 0; i < bl.Length; i++) bl[i] = bones[order[i]];
                    smr.sharedMesh = mesh; smr.bones = bl; smr.sharedMaterials = new Material[mesh.subMeshCount];
                    smr.rootBone = bones[order[0]]; smr.updateWhenOffscreen = true;
                    go.AddComponent<Animator>().applyRootMotion = false;

                    if (!clipsBySig.TryGetValue(sig, out var cl))
                    {
                        var cn = new List<string>(); var cc = new List<AnimationClip>();
                        var have = new HashSet<string>(order);
                        string tag = sig.Substring(0, 6);
                        foreach (var (n, a) in anis)
                        {
                            // Tệp phải có xương của lưới này (tệp gộp người cưỡi thì phần Bip01 của người tự bỏ vì cây không có)
                            int hit = 0; foreach (var b in a.Bones) if (have.Contains(b)) hit++;
                            if (hit < Math.Max(1, order.Count / 2)) continue;
                            bool loop = n.Contains("站立") || n.Contains("行走") || n.Contains("奔跑");
                            var clip = Jx2NpcImport.Bake(a, tag + "_" + cc.Count.ToString("00"), loop, go.transform, bones, order, bindLocal);
                            Save(clip, dir + "anim/" + tag + "_" + cc.Count.ToString("00") + ".anim");
                            cn.Add(n); cc.Add(clip);
                        }
                        clipsBySig[sig] = cl = (cn.ToArray(), cc.ToArray());
                    }
                    if (cl.Clips.Length == 0) { Debug.LogWarning($"[JX2] {kind}: {model} ({row.Mesh}) không động tác nào khớp xương"); continue; }

                    // Đỉnh con thú ở khung đầu của động tác đứng
                    var idle = anis.FirstOrDefault(x => x.Name == "骑马空手站立").A ?? anis[0].A;
                    Jx2NpcImport.Pose(idle, 0, bones, order, bindLocal);
                    var tmp = new Mesh(); smr.BakeMesh(tmp, true);
                    float top = tmp.bounds.max.y; UnityEngine.Object.DestroyImmediate(tmp);
                    foreach (string n in order) bones[n].SetLocalPositionAndRotation(bindLocal[n].P, bindLocal[n].R);

                    var tn = mtlOf.TryGetValue(model, out var l) ? l : new List<string>();
                    var texs = new Texture2D[Math.Max(1, mesh.subMeshCount)];
                    string firstT = tn.FirstOrDefault(x => x != null);
                    for (int i = 0; i < texs.Length; i++)
                    {
                        string t = i < tn.Count && tn[i] != null ? tn[i] : firstT;
                        texs[i] = t != null ? AssetDatabase.LoadAssetAtPath<Texture2D>(TexPath(t)) : null;
                    }
                    if (texs.All(x => x == null)) Debug.LogWarning($"[JX2] {kind}: {model} thiếu texture ({row.Mtl})");
                    var pf = PrefabUtility.SaveAsPrefabAsset(go, dir + key + ".prefab");
                    outModels.Add(new Jx2MountSet.Model { Name = model, Prefab = pf, Tex = texs, Names = cl.Names, Clips = cl.Clips, Top = top });
                }
                finally { UnityEngine.Object.DestroyImmediate(go); }
            }
            if (outModels.Count == 0) return 0;

            var outRiders = new List<Jx2MountSet.Rider>();
            foreach (var r in riders) { var rd = BakeRider(store, kind, names, r, dir); if (rd != null) outRiders.Add(rd); }

            var set = AssetDatabase.LoadAssetAtPath<Jx2MountSet>(Jx2Mounts.AssetOf(kind));
            bool fresh = set == null;
            if (fresh) set = ScriptableObject.CreateInstance<Jx2MountSet>();
            set.Kind = kind; set.Models = outModels.ToArray(); set.Riders = outRiders.ToArray();
            if (fresh) AssetDatabase.CreateAsset(set, Jx2Mounts.AssetOf(kind)); else EditorUtility.SetDirty(set);
            AssetDatabase.SaveAssets();
            Debug.Log($"[JX2] Thú cưỡi {kind}: {outModels.Count}/{models.Count} kiểu hiển thị, {clipsBySig.Values.Sum(x => x.Clips.Length)} clip thú, "
                + string.Join(", ", outRiders.Select(x => $"{x.Body} {x.Clips.Length} clip người cưỡi (nâng {x.Lift:0.00})")));
            return outModels.Count;
        }

        /// <summary>
        /// Khung xương của lưới thú: tư thế gốc của từng xương là bản cứng của nghịch đảo ma trận Offset, cha theo trường cha trong lưới (như
        /// Jx2NpcImport). sig là mã băm tên xương kèm cha (hai lưới cùng sig dùng chung clip)
        /// </summary>
        static GameObject Skeleton(KMesh m, out Dictionary<string, Transform> bones, out List<string> order, out Dictionary<string, (Vector3 P, Quaternion R)> bindLocal,
            out Dictionary<string, N.Matrix4x4> rigid, out string sig)
        {
            var bind = new Dictionary<string, (Vector3 P, Quaternion R)>();
            rigid = new Dictionary<string, N.Matrix4x4>();
            var parent = new Dictionary<string, string>();
            foreach (var b in m.Bones)
            {
                if (string.IsNullOrEmpty(b.Name) || bind.ContainsKey(b.Name)) continue;
                if (!N.Matrix4x4.Invert(b.Offset, out var w)) w = N.Matrix4x4.Identity;
                Jx2.Jx2.Rigid(w, out var p, out var q, out _, out _);
                bind[b.Name] = (V(p) * UNIT, Q(q)); parent[b.Name] = b.Parent;
                rigid[b.Name] = N.Matrix4x4.CreateFromQuaternion(q) * N.Matrix4x4.CreateTranslation(p);
            }
            var go = new GameObject("thu cuoi");
            var bs = new Dictionary<string, Transform>();
            foreach (string n in bind.Keys) bs[n] = new GameObject(n).transform;
            foreach (var kv in bs)
            {
                Transform pt = parent.TryGetValue(kv.Key, out string pn) && pn != kv.Key && bs.TryGetValue(pn, out var t) ? t : go.transform;
                if (pt != go.transform && pt.IsChildOf(kv.Value)) pt = go.transform;
                kv.Value.SetParent(pt, false);
            }
            var ord = new List<string>();
            void walk(Transform t) { foreach (Transform c in t) { if (bs.TryGetValue(c.name, out var bt) && bt == c) ord.Add(c.name); walk(c); } }
            walk(go.transform);
            foreach (string n in ord) bs[n].SetPositionAndRotation(bind[n].P, bind[n].R);
            var local = new Dictionary<string, (Vector3, Quaternion)>();
            foreach (string n in ord) local[n] = (bs[n].localPosition, bs[n].localRotation);
            var sb = new System.Text.StringBuilder();
            foreach (string n in ord) sb.Append(n).Append('<').Append(bs[n].parent != null ? bs[n].parent.name : "").Append('|');
            sig = Jx2.Jx2.Hash(sb.ToString()).ToString("x8");
            bones = bs; order = ord; bindLocal = local;
            return go;
        }

        /* ---------- Người cưỡi ---------- */

        /// <summary>Prefab người JX2 đã nhập của một dáng, dựng sẵn trong cảnh để nướng clip Humanoid</summary>
        sealed class RiderRig
        {
            public string Body, AniDir; public GameObject Go; public Avatar Avatar;
            public Dictionary<string, Transform> Bones; public List<string> Order;
            /// <summary>Hông ở khung đầu của 骑马空手站立 trên ngựa chuẩn (cm) và chiều cao người ở tư thế gốc (cm)</summary>
            public float SeatRef, Tall;
        }

        static List<RiderRig> RiderRigs()
        {
            var r = new List<RiderRig>();
            var store = new Jx2Store(Jx2HeroImport.Root);
            foreach (var (body, aniDir) in BODIES)
            {
                string path = "Assets/Game/Art/Jx2/" + body + "/jx2_" + body + ".prefab";
                var pf = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                var an0 = pf != null ? pf.GetComponent<Animator>() : null;
                if (an0 == null || an0.avatar == null || !an0.avatar.isHuman) { Debug.LogWarning("[JX2] Chưa nhập người JX2 " + path + ", bỏ động tác người cưỡi dáng " + body); continue; }
                var go = (GameObject)PrefabUtility.InstantiatePrefab(pf);
                PrefabUtility.UnpackPrefabInstance(go, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
                go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity); go.transform.localScale = Vector3.one;
                var bones = new Dictionary<string, Transform>();
                foreach (var t in go.GetComponentsInChildren<Transform>(true)) if (t != go.transform && !bones.ContainsKey(t.name)) bones[t.name] = t;
                var order = new List<string>();
                void walk(Transform t) { foreach (Transform c in t) { if (bones.TryGetValue(c.name, out var bt) && bt == c) order.Add(c.name); walk(c); } }
                walk(go.transform);
                float tall = 0;
                foreach (var smr in go.GetComponentsInChildren<SkinnedMeshRenderer>(true)) tall = Mathf.Max(tall, smr.bounds.max.y);
                var std = ReadAni(store, DIR + aniDir + "\\骑马空手站立.ani");
                r.Add(new RiderRig { Body = body, AniDir = aniDir, Go = go, Avatar = an0.avatar, Bones = bones, Order = order, SeatRef = Pelvis(std), Tall = tall / UNIT });
            }
            return r;
        }

        /// <summary>Độ cao hông Bip01 Pelvis ở khung đầu của động tác (cm, trục đứng của JX2 là y); không có thì NaN</summary>
        static float Pelvis(KAni a)
        {
            if (a == null) return float.NaN;
            int i = Array.IndexOf(a.Bones, "Bip01 Pelvis");
            return i >= 0 && a.Frames > 0 ? a.World[i][0].Translation.Y : float.NaN;
        }

        static Jx2MountSet.Rider BakeRider(Jx2Store store, string kind, List<string> names, RiderRig r, string dir)
        {
            string od = dir + "rider_" + r.Body + "/";
            var rn = new List<string>(); var rc = new List<AnimationClip>();
            float seat = float.NaN;
            using (var hp = new HumanPoseHandler(r.Avatar, r.Go.transform))
            {
                foreach (var n in names)
                {
                    var a = ReadAni(store, DIR + r.AniDir + "\\" + kind + "\\" + n + ".ani");
                    if (a == null || a.Frames < 1 || Array.IndexOf(a.Bones, "Bip01 Pelvis") < 0) continue;
                    if (n == "骑马空手站立") seat = Pelvis(a);
                    Directory.CreateDirectory(od);
                    bool loop = n.Contains("站立") || n.Contains("行走") || n.Contains("奔跑");
                    string file = "r" + rc.Count.ToString("00");
                    var clip = BakeHuman(a, file, loop, hp, r.Bones, r.Order);
                    Save(clip, od + file + ".anim");
                    rn.Add(n); rc.Add(clip);
                }
            }
            if (rc.Count == 0) return null;
            float lift = !float.IsNaN(seat) && !float.IsNaN(r.SeatRef) && r.Tall > 1 ? (seat - r.SeatRef) / r.Tall : 0;
            return new Jx2MountSet.Rider { Body = r.Body, Lift = lift, Names = rn.ToArray(), Clips = rc.ToArray() };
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

        /// <summary>
        /// Clip Humanoid của người cưỡi như Jx2HeroImport.Bake: đặt xương người theo ma trận thế giới của tệp ani (xương có trong khung
        /// người), đọc tư thế Humanoid mỗi khung; giữ mọi chuyển động trong tư thế (độ cao chỗ ngồi nằm ở RootT.y)
        /// </summary>
        static AnimationClip BakeHuman(KAni a, string name, bool loop, HumanPoseHandler hp, Dictionary<string, Transform> bones, List<string> order)
        {
            var at = new Dictionary<string, int>();
            for (int i = 0; i < a.Bones.Length; i++) if (!at.ContainsKey(a.Bones[i])) at[a.Bones[i]] = i;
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
                    if (!at.TryGetValue(n, out int bi)) continue;
                    Jx2.Jx2.Rigid(a.World[bi][f], out var p, out var r, out _, out _);
                    bones[n].SetPositionAndRotation(V(p) * UNIT, Q(r));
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
            st.loopBlendOrientation = true; st.loopBlendPositionY = true; st.loopBlendPositionXZ = true;
            st.keepOriginalOrientation = true; st.keepOriginalPositionY = true; st.keepOriginalPositionXZ = true;
            AnimationUtility.SetAnimationClipSettings(clip, st);
            return clip;
        }
    }
}
