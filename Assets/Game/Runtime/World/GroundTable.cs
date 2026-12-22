using System.Collections.Generic;
using LacKiem.Core;
using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Bảng chất liệu nền theo kiểu map (WorldView.BuildGroundTex và shader LacKiemGround đọc). Chỉ là dữ liệu hình, sửa thoải mái;
    /// sim không đổi. Tranh nền 2D vẽ tay "ve_<tên>" ở Assets/Game/Art/Ground/Resources/Ground, sinh từ SVG lặp liền mép bằng
    /// scripts/nen-svg.py (nguồn SVG ở Art/Ground/Svg~); L() tự thêm tiền tố "ve_". Tranh vẽ không có normal map ("_n"), nên mặt phẳng.
    /// Ảnh chụp CC0 cũ cất ở Art/Ground/Photo (ngoài Resources, không vào build).
    /// Map có bộ hình riêng (MapDef.Skin: thôn, đầm lầy, quan ải...) tra theo Key(def): Skin trước, không có thì Theme.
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

        /// <summary>Lớp nền của thành vẽ tay: tranh "thanh_<tên>" (docs/thiet-ke/giao-dien/thanh-ve-tay.md), không uốn UV để mạch đá lát thẳng</summary>
        static Layer LT(string tex, float size, string tint = null) =>
            new Layer { Tex = "thanh_" + tex, Size = size, Tint = tint != null ? Iso.Hex(tint) : Color.white, Normal = 1, Warp = 0 };

        /// <summary>Kind của prop tính là đá (lớp đá dưới chân); kind khác (cây, bụi) tính là gốc cây (lớp phụ)</summary>
        public static readonly HashSet<string> STONY = new HashSet<string> { "rock", "icerock", "grave" };

        /// <summary>Kiểu map → chất liệu. Kiểu không có trong bảng dùng "bamboo".</summary>
        public static readonly Dictionary<string, Theme> THEMES = new Dictionary<string, Theme>
        {
            // Ba thành và nền quanh lôi đài (chủ dự án 20/12/2026: bỏ hết đường đất, lát đá cả thành như Lạc Hà Trấn): mọi lớp cùng
            // một tấm đá lát thanh_dalat của bộ nền vẽ tay. Bộ ve_* của map ngoài không đổi.
            ["town"] = new Theme
            {
                Base = LT("dalat", 6f), Road = LT("dalat", 6f), Stone = LT("dalat", 6f), Extra = LT("dalat", 6f),
                RoadIn = 0.3f, RoadOut = 0.7f, Apron = 1.5f, StoneAt = 0.8f, ExtraAt = 0.66f, Patch = 6,
            },
            // Lạc Hà Trấn (MapDef.Skin = "tran_lat", chủ dự án 20/12/2026: bỏ hết đường đất, lát đá cả trấn): mọi lớp cùng một tấm đá
            // lát, nên không còn dải đất quanh nhà hay mảng cỏ. Bộ tranh chưa có tấm gạch vuông, tạm dùng đá lát chữ nhật thanh_dalat.
            ["tran_lat"] = new Theme
            {
                Base = LT("dalat", 6f), Road = LT("dalat", 6f), Stone = LT("dalat", 6f), Extra = LT("dalat", 6f),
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

            /* ---------- Bộ hình của map ngoài đợt thế giới mở rộng (MapDef.Skin, the-gioi-v2.md mục 2) ---------- */
            // Thôn (Hạnh Hoa Thôn, Long Tuyền Thôn): cỏ xuân sáng, đường đất, sỏi, mảng ruộng mới cày có mạ non
            ["thon"] = new Theme
            {
                Base = L("co_thao", 4f, null, 1f, 0f), Road = L("duong", 4f, "#f4ead8"), Stone = L("soi", 2.5f, "#eee0c8"), Extra = L("luong", 4f, null, 1f, 0.12f),
                // Ruộng là mảng lớn theo nhiễu, không phủ dưới gốc cây; sỏi chỉ còn dưới chân đá
                ExtraAt = 0.62f, StoneAt = 0.78f, ExtraProp = 0.1f, Patch = 9,
                WaterA = "#58b4bc", WaterB = "#2a7890", Haze = "#3f6a34",
            },
            // Thôn hoang (Giang Tân Thôn): đất nứt xám nhạt, cỏ úa bạc màu từng mảng, đường đất xám, đá cuội cũ quanh bia
            ["thon_hoang"] = new Theme
            {
                Base = L("datkho", 4f, "#d4dcdc"), Road = L("duong", 4f, "#b8b4b0"), Stone = L("dacuoi", 3f, "#c8c8c4", 1, 0.3f), Extra = L("co_b", 3.5f, "#d0dcd8"),
                ExtraAt = 0.6f, StoneAt = 0.76f,
                WaterA = "#5c8088", WaterB = "#2c4a56", Haze = "#6a7470",
            },
            // Đầm lầy (Vân Mộng Trạch, Lương Sơn Bạc): bùn rêu ẩm có vũng nước, lối đi đất, sỏi rêu, mảng cỏ dày; nước xanh ngọc sẫm
            ["dam_lay"] = new Theme
            {
                Base = L("bun", 4f, null, 1f, 0.2f), Road = L("duong", 4f, "#d0c4a0"), Stone = L("soi", 2.5f, "#c8d8c0"), Extra = L("co_a", 4f, null, 1f, 0f),
                ExtraAt = 0.6f, StoneAt = 0.74f,
                WaterA = "#4fa090", WaterB = "#236260", Haze = "#2f4c3a",
            },
            // Núi đá (Kiếm Các, Nhị Long Sơn, Vũ Di Sơn): đất đá vàng son, mảng sỏi son, đường đất, mảng cỏ úa
            ["nui_da"] = new Theme
            {
                Base = L("datkho", 4f, "#f6e2c0"), Road = L("duong", 4f, "#f0dcc0"), Stone = L("soi", 2.5f, "#f0d4a8"), Extra = L("co_b", 3.5f, "#f0e8c0"),
                ExtraAt = 0.62f, StoneAt = 0.7f, StoneProp = 0.9f,
                WaterA = "#5a94a0", WaterB = "#2c5c70", Haze = "#7a6444",
            },
            // Quan ải (Nhạn Môn Quan, Kiếm Môn Quan): hoàng thổ nứt nẻ, đường đất nện, sỏi vàng, mảng cỏ khô
            ["bien_ai"] = new Theme
            {
                Base = L("hoangtho", 4f), Road = L("datkho", 4f, "#e8d0a8"), Stone = L("soi", 2.5f, "#ecdcb4"), Extra = L("co_b", 3.5f, "#f4e8a8"),
                ExtraAt = 0.64f, StoneAt = 0.8f,
                WaterA = "#6aa0a0", WaterB = "#356a70", Haze = "#8c7444",
            },
            // Thảo nguyên (Đại Thảo Nguyên): cỏ dài rạp theo gió ngả vàng, mảng cỏ vàng hơn (cùng tranh, màu nhân khác, cỡ lặp khác), rất ít sỏi
            ["thao_nguyen"] = new Theme
            {
                Base = L("co_thao", 4.5f, "#fbf0b8", 1f, 0f), Road = L("duong", 4f, "#f0e0c0"), Stone = L("soi", 2.5f, "#e8e0c8"), Extra = L("co_thao", 5.5f, "#f6d890", 1f, 0f),
                ExtraAt = 0.6f, StoneAt = 0.76f, ExtraProp = 0.2f, Patch = 10, Macro = 0.22f,
                WaterA = "#58a8c0", WaterB = "#2a6c90", Haze = "#5c8038",
            },
            // Bờ biển (Đông Hải Hải Tân): cát gợn sóng có vỏ sò, lối đi cát nện, sỏi trắng, mảng cỏ ven biển; nước xanh ngọc, ngoài map là biển
            ["bo_bien"] = new Theme
            {
                Base = L("cat", 4f, null, 1f, 0.15f), Road = L("datkho", 4f, "#f0e0c0"), Stone = L("soi", 2.5f, "#f4ecdc"), Extra = L("co_b", 3.5f, "#e0f0b0"),
                // Sỏi xám sẫm trên cát nhạt trông bẩn, nên gần như không có mảng sỏi theo nhiễu và dưới chân đá chỉ phủ nhẹ
                ExtraAt = 0.68f, StoneAt = 0.82f, StoneProp = 0.5f,
                WaterA = "#58d0c8", WaterB = "#1f94b0", Haze = "#4f9aa4",
            },
            // Quỷ thành (Phong Đô): nền đá xám xanh nứt vỡ, đường đá tấm sẫm, đá cuội lạnh, mảng rêu; nước tối, sương xanh đêm
            ["quy_thanh"] = new Theme
            {
                Base = L("daxam", 4f, null, 1f, 0.06f), Road = L("dalat", 3f, "#aab4c8", 1.2f, 0.08f), Stone = L("dacuoi", 3f, "#b4bccc", 1, 0.2f), Extra = L("reu", 4f, "#a8c0c0"),
                ExtraAt = 0.66f, StoneAt = 0.7f,
                WaterA = "#3f6c7a", WaterB = "#162c3c", Haze = "#232c3a",
            },
        };

        public static Theme Of(string theme) => theme != null && THEMES.TryGetValue(theme, out var t) ? t : THEMES["bamboo"];

        /// <summary>
        /// Khóa tra bảng hình của một map: bộ hình riêng (MapDef.Skin) khi bảng này có, không thì kiểu sinh map (MapDef.Theme). Mọi bảng
        /// hình theo kiểu map (nền ở đây, màu ở WorldView.THEMES, cây cỏ ở Flora2D) tra bằng khóa kiểu này; Skin lạ tự rơi về Theme.
        /// </summary>
        public static string Key(MapDef d) => d == null ? null : d.Skin != null && THEMES.ContainsKey(d.Skin) ? d.Skin : d.Theme;
    }
}
