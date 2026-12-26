using System;
using System.Collections.Generic;
using System.IO;
using LacKiem.Runtime;
using UnityEditor;
using UnityEngine;

namespace LacKiem.EditorTools
{
    /// <summary>
    /// Nhập hình trang sức đeo hông (thời trang đợt 2 vòng T10, docs/thiet-ke/thoi-trang.md mục 15): các hiệu ứng .3e mà món 119, 120, 121
    /// dùng, đã giải và hạ cỡ sprite bằng Tools/Jx2Gen/gen_trangsuc_fx.py ở jx2-assets/ts_unity/, tách khỏi bảng hiệu ứng chiêu (Jx2FxImport).
    /// Mỗi hiệu ứng một asset Jx2Fx ở TrangSucView.DIR (Assets/Game/Art/Jx2/trangsuc/&lt;tên&gt;.asset), atlas vào trangsuc/tex/, lưới của phần
    /// tử loại 6 vào trangsuc/mesh/; thư mục này không lên git (tài nguyên Kingsoft/VNG). Bảng món → chỗ gắn là TrangSuc.HINH (Core, lên git).
    /// Chạy: python3 -I Tools/Jx2Gen/gen_trangsuc_fx.py rồi menu LacKiem/JX2/Nhập trang sức đeo hông, hoặc
    /// -executeMethod LacKiem.EditorTools.Jx2TrangSucImport.Import (batchmode, -quit).
    /// </summary>
    public static class Jx2TrangSucImport
    {
        static string Src => Path.Combine(Path.GetDirectoryName(Jx2HeroImport.Root.TrimEnd('/')), "ts_unity");

        [MenuItem("LacKiem/JX2/Nhập trang sức đeo hông")]
        public static void Menu() => Import();

        public static void Import()
        {
            if (!Directory.Exists(Path.Combine(Src, "fx"))) { Debug.LogWarning("[JX2] Không thấy " + Src + "/fx (chạy Tools/Jx2Gen/gen_trangsuc_fx.py trước)"); return; }
            try { Run(); }
            catch (Exception e) { Debug.LogError("[JX2] Nhập trang sức lỗi: " + e); }
            finally { EditorUtility.ClearProgressBar(); }
        }

        static void Run()
        {
            string dir = TrangSucView.DIR;
            Directory.CreateDirectory(dir + "tex"); Directory.CreateDirectory(dir + "mesh");
            var files = Directory.GetFiles(Path.Combine(Src, "fx"), "*.fxt");
            Array.Sort(files, StringComparer.Ordinal);
            var texPath = Jx2FxImport.CopyTextures(files, dir);

            // Hiệu ứng của lần nhập trước không còn trong danh sách thì xóa (gói web không mang hình không ai dùng)
            var want = new HashSet<string>();
            foreach (string f in files) want.Add(Path.GetFileNameWithoutExtension(f));
            foreach (string old in Directory.GetFiles(dir, "*.asset"))
                if (!want.Contains(Path.GetFileNameWithoutExtension(old))) AssetDatabase.DeleteAsset(old.Replace('\\', '/'));

            var meshes = new Dictionary<string, Mesh>();
            int n = 0, elems = 0, empty = 0;
            for (int fi = 0; fi < files.Length; fi++)
            {
                if (fi % 25 == 0) EditorUtility.DisplayProgressBar("JX2", $"Trang sức {fi}/{files.Length}", (float)fi / files.Length);
                var fx = Jx2FxImport.Parse(files[fi], texPath, meshes, dir, out _);
                if (fx == null) continue;
                if (fx.Elems.Length == 0) empty++;
                string path = dir + fx.name + ".asset";
                if (File.Exists(path)) AssetDatabase.DeleteAsset(path);
                AssetDatabase.CreateAsset(fx, path);
                n++; elems += fx.Elems.Length;
            }
            AssetDatabase.SaveAssets();
            Debug.Log($"[JX2] Trang sức đeo hông: {n} hiệu ứng ({empty} không còn phần tử), {elems} phần tử, {texPath.Count} atlas, {meshes.Count} lưới");
        }
    }
}
