using UnityEditor;
using UnityEngine;

namespace LacKiem.EditorTools
{
    /// <summary>
    /// Thiết lập nhập tranh cây cỏ 2D (Assets/Game/Art/Nature2D, sinh bằng scripts/cay-2d.py): màu có alpha, có mipmap (máy quay lùi xa
    /// vẫn mịn), Clamp, giữ đúng cỡ, đọc được từ code để Flora2D cắt lưới sprite ôm sát hình (đỡ tô điểm ảnh trong suốt).
    /// </summary>
    public sealed class Nature2DImport : AssetPostprocessor
    {
        const string DIR = "Assets/Game/Art/Nature2D/";

        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(DIR)) return;
            var ti = (TextureImporter)assetImporter;
            ti.textureType = TextureImporterType.Default;
            ti.sRGBTexture = true;
            ti.alphaSource = TextureImporterAlphaSource.FromInput;
            ti.alphaIsTransparency = true;
            ti.mipmapEnabled = true;
            ti.filterMode = FilterMode.Bilinear;
            ti.wrapMode = TextureWrapMode.Clamp;
            ti.npotScale = TextureImporterNPOTScale.None;
            ti.maxTextureSize = 512;
            ti.isReadable = true;
            ti.textureCompression = TextureImporterCompression.Compressed;
        }
    }
}
