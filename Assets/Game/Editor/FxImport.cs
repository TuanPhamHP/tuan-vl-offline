using UnityEditor;
using UnityEngine;

namespace LacKiem.EditorTools
{
    /// <summary>
    /// Thiết lập nhập texture hiệu ứng chiêu (Assets/Game/Art/Fx, docs/thiet-ke/giao-dien/hieu-ung-vo-dang.md mục 2.6): trắng xám có alpha,
    /// không mipmap (hiệu ứng luôn gần cỡ thật), Clamp; riêng mai_rua lặp (Repeat) để trải vảy dọc tường, khiên. Game cắt sprite và ô lưới
    /// lúc chạy (FxKit), nên nhập dạng texture thường. Menu LacKiem/Hiệu ứng/Nhập lại texture hiệu ứng khi đổi thiết lập ở đây.
    /// </summary>
    public sealed class FxImport : AssetPostprocessor
    {
        const string DIR = "Assets/Game/Art/Fx/";

        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(DIR)) return;
            var ti = (TextureImporter)assetImporter;
            ti.textureType = TextureImporterType.Default;
            ti.sRGBTexture = true;
            ti.alphaSource = TextureImporterAlphaSource.FromInput;
            ti.alphaIsTransparency = true;
            ti.mipmapEnabled = false;
            ti.filterMode = FilterMode.Bilinear;
            ti.wrapMode = System.IO.Path.GetFileNameWithoutExtension(assetPath) == "mai_rua" ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            ti.npotScale = TextureImporterNPOTScale.None;
            ti.maxTextureSize = 512;
            ti.textureCompression = TextureImporterCompression.Compressed;
        }

        [MenuItem("LacKiem/Hiệu ứng/Nhập lại texture hiệu ứng")]
        static void Reimport()
        {
            foreach (var g in AssetDatabase.FindAssets("t:Texture2D", new[] { DIR.TrimEnd('/') }))
                AssetDatabase.ImportAsset(AssetDatabase.GUIDToAssetPath(g), ImportAssetOptions.ForceUpdate);
        }
    }
}
