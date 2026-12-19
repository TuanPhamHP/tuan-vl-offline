using System.Collections.Generic;
using UnityEngine;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Bảng hình cây cỏ 3D theo kiểu map (NatureView đọc): Prop.Kind của MapGen ra danh sách model, cỏ hoa rắc thêm trên ô trống
    /// (chỉ là hình, không chặn đường, sim không đổi), núi làm phông ở hai mép xa. Chỉ là dữ liệu hình, sửa thoải mái.
    /// Chiều cao H theo đơn vị đứng (người chơi cao Hero3D.HEIGHT_UP = 1,7), nhân thêm Prop.S. Gió là độ lắc ngọn (đơn vị Unity).
    /// Model "@bamboo0".."@bamboo2" là bụi trúc dựng bằng code (BambooMesh), không cần NatureKit.
    /// </summary>
    public static class NatureTable
    {
        /// <summary>Một lựa chọn: model, cao, trọng số khi chọn, gió, màu nhân thêm</summary>
        public sealed class Pick
        {
            public string Model; public float H, W = 1, Wind; public Color Tint = Color.white;
        }

        /// <summary>Cỏ hoa rắc thêm: tỉ lệ ô trống có vật, danh sách model</summary>
        public sealed class Decor { public float Density; public Pick[] Picks; }

        const float TREE = 0.05f, BAMBOO = 0.07f, BUSH = 0.02f, GRASS = 0.025f;

        /// <summary>
        /// Cây cao che gần hết map (chủ dự án 18/12/2026), nên chỉ giữ TALL_KEEP phần vật cao của map (chọn tất định theo vị trí), phần
        /// còn lại vẽ thành vật thấp của kiểu map (LOW: bụi, đá). Chỉ là hình: ô vẫn bị chặn như mapgen, sim không đổi.
        /// </summary>
        public const float TALL_KEEP = 0.38f;
        public static readonly HashSet<string> TALL = new HashSet<string> { "bamboo", "pine", "deadtree", "snowpine", "maple" };
        public static readonly Dictionary<string, string> LOW = new Dictionary<string, string>
        { ["bamboo"] = "low", ["ridge"] = "bush", ["grave"] = "rock", ["snow"] = "icerock", ["blood"] = "rock" };

        static Pick P(string model, float h, float w = 1, float wind = 0, string tint = null) =>
            new Pick { Model = model, H = h, W = w, Wind = wind, Tint = tint != null ? Iso.Hex(tint) : Color.white };

        /// <summary>Nhiều model đánh số liền nhau: R("MegaKit/Pine_", 1, 5, ...) ra Pine_1..Pine_5, trọng số chia đều</summary>
        static Pick[] R(string prefix, int a, int b, float h, float w = 1, float wind = 0, string tint = null)
        {
            var r = new Pick[b - a + 1];
            for (int i = a; i <= b; i++) r[i - a] = P(prefix + i, h, w / r.Length, wind, tint);
            return r;
        }

        static Pick[] L(params object[] xs)
        {
            var r = new List<Pick>();
            foreach (var x in xs) { if (x is Pick p) r.Add(p); else if (x is Pick[] ps) r.AddRange(ps); }
            return r.ToArray();
        }

        /// <summary>Kiểu map → Prop.Kind → model. Kind không có trong bảng thì vẽ chấm tròn như cũ (cờ, cột đèn...)</summary>
        public static readonly Dictionary<string, Dictionary<string, Pick[]>> KINDS = new Dictionary<string, Dictionary<string, Pick[]>>
        {
            // Thanh Trúc Lâm: bụi trúc dựng bằng code, xen cây thường
            ["bamboo"] = new Dictionary<string, Pick[]>
            {
                ["bamboo"] = L(P("@bamboo0", 3.6f, 2.4f, BAMBOO), P("@bamboo1", 3.3f, 2.4f, BAMBOO), P("@bamboo2", 3.9f, 2.2f, BAMBOO),
                    R("MegaKit/CommonTree_", 1, 5, 4.2f, 1f, TREE)),
                ["rock"] = R("MegaKit/Rock_Medium_", 1, 3, 0.75f),
                ["bush"] = L(P("MegaKit/Bush_Common", 1.0f, 1, BUSH), P("MegaKit/Bush_Common_Flowers", 1.0f, 0.6f, BUSH), P("MegaKit/Fern_1", 0.8f, 0.6f, BUSH)),
                // Vật thấp thay cho bụi trúc bị thưa (LOW): bụi xanh, dương xỉ, đá; không dùng bụi hoa đỏ kẻo cả map lốm đốm đỏ
                ["low"] = L(P("MegaKit/Bush_Common", 0.9f, 1.2f, BUSH), P("MegaKit/Fern_1", 0.8f, 0.9f, BUSH), R("MegaKit/Rock_Medium_", 1, 3, 0.6f, 0.6f)),
            },
            // Hắc Phong Lĩnh: thông, cây chết, đá
            ["ridge"] = new Dictionary<string, Pick[]>
            {
                ["pine"] = R("MegaKit/Pine_", 1, 5, 4.4f, 1, TREE),
                ["rock"] = L(R("MegaKit/Rock_Medium_", 1, 3, 0.8f, 2), R("Terrain/Shared_Prop_Boulder_", 1, 6, 0.9f, 1)),
                ["deadtree"] = R("MegaKit/DeadTree_", 1, 5, 3.6f, 1, TREE * 0.5f),
                ["bush"] = L(P("MegaKit/Bush_Common", 0.9f, 1, BUSH, "#c8b47a")),
            },
            // Cổ Mộ Hoang: cây xoắn, cây chết, đá rêu, cột tàn tích làm bia
            ["grave"] = new Dictionary<string, Pick[]>
            {
                ["deadtree"] = L(R("MegaKit/TwistedTree_", 1, 5, 3.8f, 1.4f, TREE * 0.6f), R("MegaKit/DeadTree_", 1, 5, 3.4f, 1, TREE * 0.4f)),
                ["grave"] = L(R("Terrain/Hilly_Prop_Ruins_Pillar_", 1, 5, 1.3f, 2), R("Ultimate/Rock_Moss_", 1, 7, 0.7f, 1)),
                ["rock"] = R("Ultimate/Rock_Moss_", 1, 7, 0.8f),
            },
            // Hàn Băng Cốc: thông, cây phủ tuyết, đá tuyết
            ["snow"] = new Dictionary<string, Pick[]>
            {
                ["snowpine"] = L(R("Ultimate/PineTree_Snow_", 1, 5, 4.4f, 2, TREE), R("Ultimate/CommonTree_Snow_", 1, 5, 4.0f, 0.7f, TREE),
                    R("Ultimate/BirchTree_Snow_", 1, 5, 4.0f, 0.4f, TREE)),
                ["icerock"] = R("Ultimate/Rock_Snow_", 1, 7, 0.8f),
            },
            // Huyết Liên Đàn: cây thu lá đỏ, đá, tàn tích
            ["blood"] = new Dictionary<string, Pick[]>
            {
                ["maple"] = L(R("Ultimate/CommonTree_Autumn_", 1, 5, 4.2f, 2, TREE, "#ffb0a0"), R("Ultimate/BirchTree_Autumn_", 1, 5, 4.0f, 0.6f, TREE, "#ffb0a0"),
                    R("Ultimate/Willow_Autumn_", 1, 5, 4.0f, 0.4f, TREE, "#ffb0a0")),
                ["rock"] = L(R("MegaKit/Rock_Medium_", 1, 3, 0.8f, 2, 0, "#d8a8a0"), R("Terrain/Hilly_Prop_Ruins_Pillar_", 1, 5, 1.4f, 1)),
            },
            // Trấn: chỉ thay chậu cây, đá; nhà vẫn vẽ như cũ
            ["town"] = new Dictionary<string, Pick[]>
            {
                ["chau"] = L(P("MegaKit/Bush_Common_Flowers", 0.75f, 1, BUSH), P("MegaKit/Plant_1", 0.7f, 1, BUSH)),
                ["da"] = R("MegaKit/Rock_Medium_", 1, 3, 0.55f),
            },
        };

        /// <summary>Cỏ hoa, nấm rắc trên ô trống của map ngoài</summary>
        public static readonly Dictionary<string, Decor> DECOR = new Dictionary<string, Decor>
        {
            ["bamboo"] = new Decor
            {
                Density = 0.14f,
                Picks = L(P("MegaKit/Grass_Common_Short", 0.35f, 3, GRASS), P("MegaKit/Grass_Wispy_Short", 0.4f, 2, GRASS), P("MegaKit/Clover_1", 0.2f, 1),
                    P("MegaKit/Flower_3_Group", 0.35f, 0.6f, GRASS), P("MegaKit/Plant_1", 0.5f, 0.5f, BUSH), P("MegaKit/Pebble_Round_1", 0.12f, 0.5f)),
            },
            ["ridge"] = new Decor
            {
                Density = 0.12f,
                Picks = L(P("MegaKit/Grass_Wispy_Short", 0.4f, 3, GRASS, "#d8c070"), P("MegaKit/Grass_Wispy_Tall", 0.6f, 1.5f, GRASS, "#d0b468"),
                    R("MegaKit/Pebble_Square_", 1, 6, 0.12f, 1.5f)),
            },
            ["grave"] = new Decor
            {
                Density = 0.1f,
                Picks = L(P("MegaKit/Mushroom_Common", 0.3f, 1.5f), P("MegaKit/Mushroom_Laetiporus", 0.3f, 1), P("MegaKit/Grass_Wispy_Short", 0.4f, 3, GRASS, "#9aa880"),
                    R("MegaKit/Pebble_Round_", 1, 5, 0.12f, 1)),
            },
            ["snow"] = new Decor
            {
                Density = 0.05f,
                Picks = L(R("Ultimate/Bush_Snow_", 1, 2, 0.7f, 1, BUSH), P("Ultimate/TreeStump_Snow", 0.4f, 0.5f), P("Ultimate/WoodLog_Snow", 0.35f, 0.3f)),
            },
            ["blood"] = new Decor
            {
                Density = 0.1f,
                Picks = L(P("MegaKit/Grass_Common_Short", 0.35f, 3, GRASS, "#e0a080"), P("MegaKit/Flower_4_Group", 0.35f, 1, GRASS, "#ff9090"),
                    R("MegaKit/Pebble_Round_", 1, 5, 0.12f, 1)),
            },
        };

        /// <summary>Núi làm phông ở hai mép xa của map ngoài (ngoài vùng sim, không chặn đường); khoảng cách giữa hai núi theo ô</summary>
        public static float BACKDROP_STEP = 9;

        /// <summary>Vật trên dải nền ngoài mép map (NatureView.Skirt): kind cây ở hai mép xa, kind thấp ở hai mép gần, mật độ sát mép</summary>
        public sealed class SkirtDef { public string Tall, Low; public float Density = 0.2f; }
        public static readonly Dictionary<string, SkirtDef> SKIRT = new Dictionary<string, SkirtDef>
        {
            ["bamboo"] = new SkirtDef { Tall = "bamboo", Low = "bush" },
            ["ridge"] = new SkirtDef { Tall = "pine", Low = "bush" },
            ["grave"] = new SkirtDef { Tall = "deadtree", Low = "rock", Density = 0.16f },
            ["snow"] = new SkirtDef { Tall = "snowpine", Low = "icerock" },
            ["blood"] = new SkirtDef { Tall = "maple", Low = "rock" },
        };
        public static readonly Dictionary<string, Pick[]> BACKDROP = new Dictionary<string, Pick[]>
        {
            ["bamboo"] = R("Terrain/Mountain_", 1, 4, 10f, 1, 0, "#a8c090"),
            ["ridge"] = R("Terrain/Mountain_", 1, 4, 12f),
            ["grave"] = R("Terrain/Mountain_", 1, 4, 10f, 1, 0, "#8a948c"),
            ["snow"] = R("Terrain/Mountain_", 1, 4, 12f, 1, 0, "#e8f0ff"),
            ["blood"] = R("Terrain/Mountain_", 1, 4, 11f, 1, 0, "#b08078"),
        };

        /// <summary>
        /// Tên mọi model mà các bảng trên dùng tới. NatureImport chỉ đưa các model này vào NatureKit, để gói web không mang theo
        /// hơn trăm model không ai vẽ (tệp data sát trần 25 MiB của Cloudflare). Thêm model vào bảng thì kit tự có ở lần dựng sau.
        /// </summary>
        public static HashSet<string> UsedModels()
        {
            var r = new HashSet<string>();
            void add(Pick[] ps) { if (ps != null) foreach (var p in ps) if (p?.Model != null && !p.Model.StartsWith("@")) r.Add(p.Model); }
            foreach (var k in KINDS.Values) foreach (var ps in k.Values) add(ps);
            foreach (var d in DECOR.Values) add(d.Picks);
            foreach (var ps in BACKDROP.Values) add(ps);
            return r;
        }
    }
}
