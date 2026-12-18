using UnityEditor;
using UnityEngine;

namespace LacKiem.EditorTools
{
    /// <summary>
    /// Thiết lập nhập texture nền (Assets/Game/Art/Ground): lặp, mipmap, lọc ba tuyến, lọc dị hướng (nền chiếu 2:1 nên mẫu bị kéo dẹt);
    /// tệp đuôi "_n" là normal map (NormalGL), trần 512. Menu LacKiem/Nền/Nhập lại texture nền khi đổi thiết lập ở đây.
    /// </summary>
    public sealed class GroundImport : AssetPostprocessor
    {
        const string DIR = "Assets/Game/Art/Ground/";

        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(DIR)) return;
            var ti = (TextureImporter)assetImporter;
            bool normal = System.IO.Path.GetFileNameWithoutExtension(assetPath).EndsWith("_n");
            ti.textureType = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
            ti.sRGBTexture = !normal;
            ti.wrapMode = TextureWrapMode.Repeat;
            ti.mipmapEnabled = true;
            ti.filterMode = FilterMode.Trilinear;
            ti.anisoLevel = 4;
            ti.maxTextureSize = normal ? 512 : 1024;
            ti.textureCompression = TextureImporterCompression.Compressed;
            ti.alphaSource = TextureImporterAlphaSource.None;
        }

        [MenuItem("LacKiem/Nền/Nhập lại texture nền")]
        static void Reimport()
        {
            foreach (var g in AssetDatabase.FindAssets("t:Texture2D", new[] { DIR.TrimEnd('/') }))
                AssetDatabase.ImportAsset(AssetDatabase.GUIDToAssetPath(g), ImportAssetOptions.ForceUpdate);
        }
    }
}
