using System.Collections.Generic;
using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Bảng chất liệu nền theo kiểu map (WorldView.BuildGroundTex và shader LacKiemGround đọc). Chỉ là dữ liệu hình, sửa thoải mái;
    /// sim không đổi. Tranh nền 2D vẽ tay "ve_<tên>" ở Assets/Game/Art/Ground/Resources/Ground, sinh từ SVG lặp liền mép bằng
    /// scripts/nen-svg.py (nguồn SVG ở Art/Ground/Svg~); L() tự thêm tiền tố "ve_". Tranh vẽ không có normal map ("_n"), nên mặt phẳng.
    /// Ảnh chụp CC0 cũ cất ở Art/Ground/Photo (ngoài Resources, không vào build).
    /// Bốn lớp: nền, đường (theo khoảng cách tới đường của MapGen), đá/sỏi (dưới đá, bia, mảng theo nhiễu, dải quanh nhà trong trấn),
    /// phụ (mảng theo nhiễu, dưới gốc cây). Chồng theo thứ tự nền, phụ, đá, đường.
    /// </summary>
    public static class GroundTable
    {
        public const string DIR = "Ground/";

        /// <summary>Một lớp: texture, cỡ lặp (ô sim mỗi lần lặp), màu nhân, độ nổi normal, độ uốn UV theo nhiễu (ô)</summary>
        public sealed class Layer
        {
            public string Tex; public float Size = 3.5f, Normal = 1, Warp = 0.5f; public Color Tint = Color.white;
        }

        public sealed class Theme
        {
            public Layer Base, Road, Stone, Extra;
            /// <summary>Khoảng cách tới đường (ô): trong RoadIn là đường hẳn, ngoài RoadOut là nền</summary>
            public float RoadIn = 0.5f, RoadOut = 1.7f;
            /// <summary>Ngưỡng nhiễu cho mảng đá, mảng phụ: càng nhỏ càng nhiều mảng (nhiễu MapGen dồn quanh 0,5; trên 0,75 gần như không có)</summary>
            public float StoneAt = 0.68f, ExtraAt = 0.58f;
            /// <summary>Cỡ mảng nhiễu (ô)</summary>
            public float Patch = 7;
            /// <summary>Phủ dưới ô có đá, bia (lớp đá) và dưới gốc cây, bụi (lớp phụ)</summary>
            public float StoneProp = 0.85f, ExtraProp = 0.6f;
            /// <summary>Trấn: dải lớp đá quanh nhà, bề rộng (ô); 0 là không có</summary>
            public float Apron;
            /// <summary>Nước nông, sâu; null thì theo màu nước của WorldView.THEMES</summary>
            public string WaterA, WaterB;
            /// <summary>Độ trộn theo vân (0 là mép trơn), loang sáng tối</summary>
            public float HBlend = 0.45f, Macro = 0.16f;
            /// <summary>Màu sương ngoài mép map (dải WorldView.SKIRT ngả dần về màu này, cũng là màu nền máy quay); null thì tự pha từ THEMES của WorldView</summary>
            public string Haze;

            public Layer this[int i] => i == 0 ? Base : i == 1 ? Road : i == 2 ? Stone : Extra;
        }

        static Layer L(string tex, float size, string tint = null, float normal = 1, float warp = 0.5f) =>
            new Layer { Tex = "ve_" + tex, Size = size, Tint = tint != null ? Iso.Hex(tint) : Color.white, Normal = normal, Warp = warp };

        /// <summary>Kind của prop tính là đá (lớp đá dưới chân); kind khác (cây, bụi) tính là gốc cây (lớp phụ)</summary>
        public static readonly HashSet<string> STONY = new HashSet<string> { "rock", "icerock", "grave" };

        /// <summary>Kiểu map → chất liệu. Kiểu không có trong bảng dùng "bamboo".</summary>
        public static readonly Dictionary<string, Theme> THEMES = new Dictionary<string, Theme>
        {
            // Lạc Hà Trấn: sân đất nện, đường lát đá tấm, dải đá cuội quanh nhà, mảng rêu
            ["town"] = new Theme
            {
                Base = L("duong", 4.5f, "#e8e0d4", 0.8f), Road = L("dalat", 3f, null, 1.2f, 0.08f),
                Stone = L("dacuoi", 3f, null, 1f, 0.1f), Extra = L("reu", 4f, "#c8d0b8"),
                RoadIn = 0.3f, RoadOut = 0.7f, Apron = 1.5f, StoneAt = 0.8f, ExtraAt = 0.66f, Patch = 6,
            },
            // Thanh Trúc Lâm: cỏ xanh, đường đất, sỏi, mảng đất rêu lá rụng
            ["bamboo"] = new Theme
            {
                // Cỏ: thảm lá vẽ theo hướng nhìn nên không uốn UV (warp 0), lặp mỗi 4 ô
                Base = L("co_a", 4f, null, 1f, 0f), Road = L("duong", 4f), Stone = L("soi", 2.5f), Extra = L("reu", 4f),
                // Mảng đất rêu lá rụng chỉ còn lác đác (ngưỡng cao) và dưới gốc cây, để cỏ là nền chính
                ExtraAt = 0.7f, StoneAt = 0.72f, ExtraProp = 0.45f,
            },
            // Hắc Phong Lĩnh: cỏ sẫm úa vàng, đường đất khô, sỏi, mảng đất trống
            ["ridge"] = new Theme
            {
                Base = L("co_b", 3.5f), Road = L("datkho", 4f), Stone = L("soi", 2.5f, "#e8e0d0"), Extra = L("dat", 4f, "#e0d0b8"),
                ExtraAt = 0.55f, StoneAt = 0.64f,
            },
            // Cổ Mộ Hoang: nền rêu đất xám, đường đất sẫm, đá cuội cũ quanh bia, mảng đất
            ["grave"] = new Theme
            {
                Base = L("reu", 4f, "#b8c0b0"), Road = L("duong", 4f, "#b0aaa0"), Stone = L("dacuoi", 3f, "#c0c0bc", 1, 0.3f), Extra = L("dat", 4f, "#b8b0a8"),
                ExtraAt = 0.54f, StoneAt = 0.66f,
                WaterA = "#2d444c", WaterB = "#14232a",
            },
            // Hàn Băng Cốc: tuyết, lối đi đất lẫn tuyết, sỏi lạnh, cỏ lộ qua tuyết
            ["snow"] = new Theme
            {
                Base = L("tuyet", 5f, null, 1.2f), Road = L("duong", 4f, "#d0d0d8"), Stone = L("soi", 2.5f, "#d8e0e8"), Extra = L("co_b", 3.5f, "#a8b8b0"),
                ExtraAt = 0.66f, StoneAt = 0.7f, HBlend = 0.3f,
                WaterA = "#6aa8c4", WaterB = "#2e5f7a",
            },
            // Huyết Liên Đàn: đất sẫm đỏ, đường đất khô ngả đỏ, sỏi, cỏ úa đỏ
            ["blood"] = new Theme
            {
                Base = L("dat", 4f, "#f0b0a0"), Road = L("datkho", 4f, "#e0a890"), Stone = L("soi", 2.5f, "#d8b8b0"), Extra = L("co_b", 3.5f, "#d89060"),
                ExtraAt = 0.56f, StoneAt = 0.68f,
                WaterA = "#6b1a20", WaterB = "#300a10",
            },
        };

        public static Theme Of(string theme) => theme != null && THEMES.TryGetValue(theme, out var t) ? t : THEMES["bamboo"];
    }
}
