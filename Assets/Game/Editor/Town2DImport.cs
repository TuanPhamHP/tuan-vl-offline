using UnityEditor;
using UnityEngine;

namespace LacKiem.EditorTools
{
    /// <summary>
    /// Thiết lập nhập atlas tranh thành thị 2D (Assets/Game/Art/Town2D, sinh bằng scripts/thanh-2d.py): màu có alpha, Clamp, giữ đúng cỡ
    /// (tối đa 1024), có mipmap để máy quay lùi xa hàng ngói không nhấp nháy (các ô trong atlas cách nhau 2 điểm ảnh, đủ cho mức mip
    /// đầu). Là AssetPostprocessor như Nature2DImport nên bản build batch tự áp dụng lúc nhập, không cần gọi riêng trong BuildWeb.Kits.
    /// </summary>
    public sealed class Town2DImport : AssetPostprocessor
    {
        const string DIR = "Assets/Game/Art/Town2D/";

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
            ti.maxTextureSize = 1024;
            ti.isReadable = false;
            ti.textureCompression = TextureImporterCompression.CompressedHQ;
        }
    }
}
