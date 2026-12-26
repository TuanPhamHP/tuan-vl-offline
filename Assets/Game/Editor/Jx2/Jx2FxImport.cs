using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using LacKiem.Runtime;
using UnityEditor;
using UnityEngine;

namespace LacKiem.EditorTools
{
    /// <summary>
    /// Nhập hiệu ứng chiêu gốc JX2 (tệp .3e đã giải bằng jx2-assets/tools/fx/fx3e.py, rồi Tools/Jx2Gen/gen_fx.py chuyển sang dạng gọn
    /// ở jx2-assets/fx_unity/): mỗi hiệu ứng thành một asset Jx2Fx trong Assets/Game/Art/Jx2/fx/b&lt;gói&gt;/, atlas PNG vào fx/tex/, lưới
    /// của phần tử loại 6 vào fx/mesh/, và bảng nối chiêu với hiệu ứng (Jx2FxTable) vào Resources. Thư mục Art/Jx2 và bảng không đưa
    /// lên git (tài nguyên Kingsoft/VNG). Chạy: python3 -I Tools/Jx2Gen/gen_fx.py rồi menu LacKiem/JX2/Nhập hiệu ứng chiêu.
    /// </summary>
    public static class Jx2FxImport
    {
        const string TABLE = "Assets/Game/Art/Characters/Resources/Characters/Jx2FxTable.asset";
        static readonly CultureInfo INV = CultureInfo.InvariantCulture;

        static string Src => Path.Combine(Path.GetDirectoryName(Jx2HeroImport.Root.TrimEnd('/')), "fx_unity");

        [MenuItem("LacKiem/JX2/Nhập hiệu ứng chiêu")]
        public static void Import()
        {
            if (!File.Exists(Path.Combine(Src, "table.tsv"))) { Debug.LogWarning("[JX2] Không thấy " + Src + "/table.tsv (chạy Tools/Jx2Gen/gen_fx.py trước)"); return; }
            try { Run(); }
            catch (Exception e) { Debug.LogError("[JX2] Nhập hiệu ứng lỗi: " + e); }
            finally { EditorUtility.ClearProgressBar(); }
        }

        static float F(string s) => float.Parse(s, INV);

        static void Run()
        {
            string dir = Jx2FxView.DIR;
            Directory.CreateDirectory(dir + "tex"); Directory.CreateDirectory(dir + "mesh");
            var files = Directory.GetFiles(Path.Combine(Src, "fx"), "*.fxt");
            Array.Sort(files, StringComparer.Ordinal);

            // 1. Chép atlas rồi nhập một lượt
            var texPath = CopyTextures(files, dir);

            // 2. Từng hiệu ứng. Xóa hiệu ứng của lần nhập trước: số hiệu fxNNNN và gói đổi khi bộ chiêu đổi (gen_fx.py sinh lại cả bộ),
            // tệp cũ còn lại thì gói hiệu ứng của bản web phình ra
            foreach (string old in Directory.GetDirectories(dir, "b*")) AssetDatabase.DeleteAsset(old.Replace('\\', '/'));
            var store = new LacKiem.Jx2.Jx2Store(Jx2HeroImport.Root);
            var meshes = new Dictionary<string, Mesh>();
            int n = 0, elems = 0, bundles = 0;
            for (int fi = 0; fi < files.Length; fi++)
            {
                if (fi % 25 == 0) EditorUtility.DisplayProgressBar("JX2", $"Hiệu ứng {fi}/{files.Length}", (float)fi / files.Length);
                var fx = Parse(files[fi], texPath, meshes, dir, out int bundle);
                if (fx == null) continue;
                string bd = dir + "b" + bundle + "/";
                Directory.CreateDirectory(bd);
                string path = bd + fx.name + ".asset";
                if (File.Exists(path)) AssetDatabase.DeleteAsset(path);
                AssetDatabase.CreateAsset(fx, path);
                n++; elems += fx.Elems.Length; bundles = Mathf.Max(bundles, bundle + 1);
            }

            // 3. Bảng nối
            var entries = new List<Jx2FxTable.Entry>();
            foreach (string line in File.ReadLines(Path.Combine(Src, "table.tsv")))
            {
                var c = line.Split('\t');
                if (c.Length < 6) continue;
                int.TryParse(c[4], NumberStyles.Integer, INV, out int pos);
                var en = new Jx2FxTable.Entry { Skill = c[0], Role = c[1], Fx = c[2], Delay = F(c[3]), Pos = pos, Bundle = int.Parse(c[5], INV) };
                // Cột 7..16 của vai đạn (gen_fx.py): id đạn, số viên, hình thế, thứ tự sinh, khung giữa hai viên, sống, tốc độ, độ cao, rơi, chờ
                if (c.Length >= 16)
                {
                    int I(int k) => int.TryParse(c[k], NumberStyles.Integer, INV, out int v) ? v : 0;
                    en.Mis = I(6); en.Num = I(7); en.Form = I(8); en.Order = I(9); en.Gap = I(10); en.Life = I(11); en.Speed = I(12); en.Height = I(13); en.ZSpeed = I(14); en.Wait = I(15);
                }
                entries.Add(en);
            }
            var table = AssetDatabase.LoadAssetAtPath<Jx2FxTable>(TABLE);
            bool fresh = table == null;
            if (fresh) table = ScriptableObject.CreateInstance<Jx2FxTable>();
            table.Entries = entries.ToArray(); table.Bundles = bundles;
            if (fresh) AssetDatabase.CreateAsset(table, TABLE); else EditorUtility.SetDirty(table);
            AssetDatabase.SaveAssets();
            Debug.Log($"[JX2] Hiệu ứng chiêu: {n} hiệu ứng, {elems} phần tử, {texPath.Count} atlas, {meshes.Count} lưới, {entries.Count} dòng nối, {bundles} gói");
        }

        /// <summary>
        /// Chép atlas của mọi phần tử trong các tệp .fxt vào dir/tex/ (bỏ qua tệp đã chép cùng cỡ) rồi đặt cài đặt nhập một lượt: không mipmap,
        /// kẹp mép, alpha trong suốt, tối đa 1024, giữ cỡ không lũy thừa 2. Trả đường dẫn nguồn → asset. Dùng chung với Jx2TrangSucImport
        /// </summary>
        internal static Dictionary<string, string> CopyTextures(string[] files, string dir)
        {
            var texPath = new Dictionary<string, string>();
            foreach (string f in files)
                foreach (string line in File.ReadLines(f))
                {
                    if (!line.StartsWith("el ", StringComparison.Ordinal)) continue;
                    var c = line.Split(' ');
                    string src = c[17];
                    if (texPath.ContainsKey(src) || !File.Exists(src)) continue;
                    string dst = dir + "tex/" + Path.GetFileName(src);
                    if (!File.Exists(dst) || new FileInfo(dst).Length != new FileInfo(src).Length) File.Copy(src, dst, true);
                    texPath[src] = dst;
                }
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            AssetDatabase.StartAssetEditing();
            try
            {
                foreach (string dst in texPath.Values)
                {
                    if (!(AssetImporter.GetAtPath(dst) is TextureImporter ti)) continue;
                    if (ti.mipmapEnabled || ti.wrapMode != TextureWrapMode.Clamp || !ti.alphaIsTransparency || ti.maxTextureSize != 1024 || ti.npotScale != TextureImporterNPOTScale.None)
                    {
                        ti.textureType = TextureImporterType.Default; ti.mipmapEnabled = false; ti.wrapMode = TextureWrapMode.Clamp;
                        ti.alphaIsTransparency = true; ti.maxTextureSize = 1024; ti.npotScale = TextureImporterNPOTScale.None;
                        ti.SaveAndReimport();
                    }
                }
            }
            finally { AssetDatabase.StopAssetEditing(); }
            return texPath;
        }

        /// <summary>
        /// Đọc một tệp .fxt (dòng "fx tên thời_lượng tự_xoay gói", "el …" mỗi phần tử, "tr …" các track) thành Jx2Fx chưa lưu; phần tử thiếu
        /// texture hay thiếu lưới bị bỏ. bundle là số ở cột thứ tư của dòng fx (0 khi không phải số). Dùng chung với Jx2TrangSucImport
        /// </summary>
        internal static Jx2Fx Parse(string file, Dictionary<string, string> texPath, Dictionary<string, Mesh> meshes, string dir, out int bundle)
        {
            Jx2Fx fx = null; var list = new List<Jx2Fx.Elem>(); Jx2Fx.Elem cur = null; bundle = 0;
            foreach (string line in File.ReadLines(file))
            {
                var c = line.Split(' ');
                if (c[0] == "fx")
                {
                    fx = ScriptableObject.CreateInstance<Jx2Fx>(); fx.name = c[1]; fx.Duration = Mathf.Max(1, F(c[2])); fx.Spin = F(c[3]);
                    int.TryParse(c[4], NumberStyles.Integer, INV, out bundle);
                }
                else if (c[0] == "el")
                {
                    cur = new Jx2Fx.Elem
                    {
                        Type = int.Parse(c[1], INV), Add = c[2] == "1", X2 = c[3] == "1", W = F(c[4]), H = F(c[5]), E = F(c[6]),
                        Segs = int.Parse(c[7], INV), Radial = c[8] == "1", Rings = int.Parse(c[9], INV), HasPivot = c[10] == "1",
                        Frames = int.Parse(c[11], INV), Cols = int.Parse(c[12], INV), Rows = int.Parse(c[13], INV), FrameMs = Mathf.Max(0.001f, F(c[14])),
                        FrameStart = int.Parse(c[15], INV), Bright = F(c[16]),
                        // Cột 20: cờ thử Z (gen_fx.py từ 26/12/2026); tệp cũ không có thì thử Z như phần lớn phần tử của engine
                        ZTest = c.Length <= 19 || c[19] == "1",
                    };
                    cur.Tex = texPath.TryGetValue(c[17], out string tp) ? AssetDatabase.LoadAssetAtPath<Texture2D>(tp) : null;
                    if (cur.Type == 6) cur.Mesh = MeshOf(c[18], meshes, dir);
                    list.Add(cur);
                }
                else if (c[0] == "tr" && cur != null) Track(cur, c);
            }
            if (fx == null) return null;
            list.RemoveAll(e => e.Tex == null || (e.Type == 6 && e.Mesh == null));
            fx.Elems = list.ToArray();
            return fx;
        }

        static void Track(Jx2Fx.Elem e, string[] c)
        {
            int n = int.Parse(c[2], INV);
            if (n <= 0) return;
            var t = new float[n];
            switch (c[1])
            {
                case "pos": case "scale": case "pivot":
                {
                    var v = new Vector3[n];
                    for (int i = 0; i < n; i++) { t[i] = F(c[3 + 4 * i]); v[i] = new Vector3(F(c[4 + 4 * i]), F(c[5 + 4 * i]), F(c[6 + 4 * i])); }
                    if (c[1] == "pos") { e.PosT = t; e.Pos = v; } else if (c[1] == "scale") { e.SclT = t; e.Scl = v; } else { e.PivT = t; e.Piv = v; }
                    break;
                }
                case "rot":
                {
                    var v = new float[n];
                    for (int i = 0; i < n; i++) { t[i] = F(c[3 + 2 * i]); v[i] = F(c[4 + 2 * i]); }
                    e.RotT = t; e.Rot = v;
                    break;
                }
                case "visible":
                {
                    var v = new bool[n];
                    for (int i = 0; i < n; i++) { t[i] = F(c[3 + 2 * i]); v[i] = F(c[4 + 2 * i]) > 0.5f; }
                    e.VisT = t; e.Vis = v;
                    break;
                }
                case "color":
                {
                    var v = new Color[n];
                    for (int i = 0; i < n; i++) { t[i] = F(c[3 + 5 * i]); v[i] = new Color(F(c[4 + 5 * i]) / 255f, F(c[5 + 5 * i]) / 255f, F(c[6 + 5 * i]) / 255f, F(c[7 + 5 * i]) / 255f); }
                    e.ColT = t; e.Col = v;
                    break;
                }
            }
        }

        /// <summary>Lưới KSword3D của phần tử loại 6: giữ đỉnh gốc (gốc hiệu ứng đã quay nửa vòng lúc phát), uv lật chiều đứng; vật liệu hai mặt nên không cần đảo chiều cuốn</summary>
        static Mesh MeshOf(string file, Dictionary<string, Mesh> cache, string dir)
        {
            if (file == "-" || !File.Exists(file)) return null;
            if (cache.TryGetValue(file, out var m)) return m;
            try
            {
                var k = LacKiem.Jx2.Jx2.Mesh(File.ReadAllBytes(file));
                int nv = k.Pos.Length;
                var v = new Vector3[nv]; var uv = new Vector2[nv];
                for (int i = 0; i < nv; i++)
                {
                    v[i] = new Vector3(k.Pos[i].X, k.Pos[i].Y, k.Pos[i].Z);
                    if (k.Uv != null) uv[i] = new Vector2(k.Uv[i].X, 1 - k.Uv[i].Y);
                }
                m = new Mesh { name = Path.GetFileNameWithoutExtension(file) };
                if (nv > 65000) m.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
                m.vertices = v; m.uv = uv; m.triangles = k.Tri; m.RecalculateBounds();
                string path = dir + "mesh/" + m.name + ".asset";
                if (File.Exists(path)) AssetDatabase.DeleteAsset(path);
                AssetDatabase.CreateAsset(m, path);
            }
            catch (Exception e) { Debug.LogWarning($"[JX2] Bỏ lưới hiệu ứng {Path.GetFileName(file)}: {e.Message}"); m = null; }
            cache[file] = m;
            return m;
        }
    }
}
