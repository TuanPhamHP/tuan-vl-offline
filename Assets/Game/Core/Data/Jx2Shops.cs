// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_shops.py
// Cửa hàng trang bị của NPC thành JX2 (buysell.txt, goods.txt; script NPC gọi Sale(số cửa hàng)). Giá theo Đồng: giá JX2 × 10,24
// (1 lượng JX2 = 1 Bạc). Hàng là mã mẫu món trong Data/Jx2Items; bảng mẫu chưa nạp thì giao diện không bày món đó.
using System.Collections.Generic;

namespace LacKiem.Data
{
    /// <summary>Một món bày bán: mã mẫu JX2 (Jx2Items) và giá theo Đồng</summary>
    public sealed class ShopWare { public string T; public double Price; public ShopWare(string t, double p) { T = t; Price = p; } }
    /// <summary>Một cửa hàng NPC: số cửa hàng trong buysell.txt của JX2, tên quầy, hàng theo thứ tự bày của JX2</summary>
    public sealed class NpcShop { public string Id, Name; public ShopWare[] Wares; }

    public static class Jx2Shops
    {
        /// <summary>Cửa hàng theo số cửa hàng JX2</summary>
        public static readonly Dictionary<string, NpcShop> SHOP = new Dictionary<string, NpcShop>
        {
            ["33"] = new NpcShop { Id = "33", Name = "Chủ tiệm vũ khí", Wares = new[] { new ShopWare("0_1", 82), new ShopWare("0_2", 3195), new ShopWare("0_3", 11756), new ShopWare("0_4", 28303), new ShopWare("2_14", 82), new ShopWare("2_15", 3031), new ShopWare("2_16", 11182), new ShopWare("2_17", 26870), new ShopWare("5_27", 82), new ShopWare("5_28", 3154), new ShopWare("5_29", 11633), new ShopWare("5_30", 28017), new ShopWare("1_40", 82), new ShopWare("1_41", 2990), new ShopWare("1_42", 11059), new ShopWare("1_43", 26583), new ShopWare("3_53", 11305), new ShopWare("3_54", 27156), new ShopWare("10_64", 11387), new ShopWare("10_65", 27443), new ShopWare("9_75", 11510), new ShopWare("9_76", 27730), new ShopWare("8_86", 11878), new ShopWare("8_87", 28590), new ShopWare("6_97", 11305), new ShopWare("6_98", 27156), new ShopWare("4_108", 11305), new ShopWare("4_109", 27156), new ShopWare("11_1", 2939), new ShopWare("11_2", 7076), new ShopWare("7_1", 2939), new ShopWare("7_2", 7076) } },
            ["34"] = new NpcShop { Id = "34", Name = "Chủ tiệm y phục nữ", Wares = new[] { new ShopWare("100_37", 82), new ShopWare("100_38", 2867), new ShopWare("100_39", 10568), new ShopWare("100_40", 12493), new ShopWare("100_41", 29655), new ShopWare("100_42", 31375), new ShopWare("103_37", 532), new ShopWare("103_38", 5571), new ShopWare("103_39", 16220), new ShopWare("103_40", 18719), new ShopWare("103_41", 29696), new ShopWare("103_42", 30065), new ShopWare("101_37", 778), new ShopWare("101_38", 9994), new ShopWare("101_39", 21955), new ShopWare("101_40", 24044), new ShopWare("101_41", 32645), new ShopWare("101_42", 33669) } },
            ["36"] = new NpcShop { Id = "36", Name = "Chủ tiệm vũ khí", Wares = new[] { new ShopWare("0_5", 37560), new ShopWare("0_6", 47596), new ShopWare("0_7", 65700), new ShopWare("0_8", 99369), new ShopWare("2_18", 35676), new ShopWare("2_19", 45220), new ShopWare("2_20", 62423), new ShopWare("2_21", 94372), new ShopWare("5_31", 37192), new ShopWare("5_32", 47104), new ShopWare("5_33", 65044), new ShopWare("5_34", 98386), new ShopWare("1_44", 35308), new ShopWare("1_45", 44728), new ShopWare("1_46", 61768), new ShopWare("1_47", 93389), new ShopWare("3_55", 36045), new ShopWare("3_56", 45711), new ShopWare("3_57", 63078), new ShopWare("3_58", 95396), new ShopWare("10_66", 36454), new ShopWare("10_67", 46162), new ShopWare("10_68", 63734), new ShopWare("10_69", 96379), new ShopWare("9_77", 36823), new ShopWare("9_78", 46653), new ShopWare("9_79", 64389), new ShopWare("9_80", 97362), new ShopWare("8_88", 37929), new ShopWare("8_89", 48087), new ShopWare("8_90", 66355), new ShopWare("8_91", 100352), new ShopWare("6_99", 36045), new ShopWare("6_100", 45711), new ShopWare("6_101", 63078), new ShopWare("6_102", 95396), new ShopWare("4_110", 36045), new ShopWare("4_111", 45711), new ShopWare("4_112", 63078), new ShopWare("4_113", 95396), new ShopWare("11_3", 9390), new ShopWare("11_4", 11899), new ShopWare("11_5", 16425), new ShopWare("11_8", 54968), new ShopWare("7_3", 9390), new ShopWare("7_4", 11899), new ShopWare("7_5", 16425), new ShopWare("7_6", 24842) } },
            ["37"] = new NpcShop { Id = "37", Name = "Chủ tiệm y phục nữ", Wares = new[] { new ShopWare("100_43", 40632), new ShopWare("100_44", 42844), new ShopWare("100_45", 62546), new ShopWare("100_46", 66355), new ShopWare("100_47", 114237), new ShopWare("100_48", 122307), new ShopWare("103_43", 42844), new ShopWare("103_44", 45670), new ShopWare("103_45", 69427), new ShopWare("103_46", 74179), new ShopWare("103_47", 125501), new ShopWare("103_48", 135250), new ShopWare("101_43", 50586), new ShopWare("101_44", 53002), new ShopWare("101_45", 84460), new ShopWare("101_46", 89334), new ShopWare("101_47", 155116), new ShopWare("101_48", 167731) } },
            ["39"] = new NpcShop { Id = "39", Name = "Chủ tiệm trang sức", Wares = new[] { new ShopWare("102_1", 16384), new ShopWare("102_6", 24576), new ShopWare("102_11", 32768), new ShopWare("102_16", 40960) } },
            ["40"] = new NpcShop { Id = "40", Name = "Chủ tiệm trang sức", Wares = new[] { new ShopWare("102_2", 49152), new ShopWare("102_7", 73728), new ShopWare("102_12", 98304), new ShopWare("102_17", 122880) } },
            ["42"] = new NpcShop { Id = "42", Name = "Chủ tiệm y phục nam", Wares = new[] { new ShopWare("100_1", 82), new ShopWare("100_2", 2867), new ShopWare("100_3", 10568), new ShopWare("100_4", 12493), new ShopWare("100_5", 29655), new ShopWare("100_6", 31375), new ShopWare("101_1", 778), new ShopWare("101_2", 9994), new ShopWare("101_3", 21955), new ShopWare("101_4", 24044), new ShopWare("101_5", 32645), new ShopWare("101_6", 33669), new ShopWare("103_1", 532), new ShopWare("103_2", 5571), new ShopWare("103_3", 16220), new ShopWare("103_4", 18719), new ShopWare("103_5", 29696), new ShopWare("103_6", 30065) } },
            ["43"] = new NpcShop { Id = "43", Name = "Chủ tiệm y phục nam", Wares = new[] { new ShopWare("100_7", 40632), new ShopWare("100_8", 42844), new ShopWare("100_9", 62546), new ShopWare("100_10", 66355), new ShopWare("100_11", 114237), new ShopWare("100_12", 122307), new ShopWare("101_7", 50586), new ShopWare("101_8", 53002), new ShopWare("101_9", 84460), new ShopWare("101_10", 89334), new ShopWare("101_11", 155116), new ShopWare("101_12", 167731), new ShopWare("103_7", 42844), new ShopWare("103_8", 45670), new ShopWare("103_9", 69427), new ShopWare("103_10", 74179), new ShopWare("103_11", 125501), new ShopWare("103_12", 135250) } },
        };

        /// <summary>NPC của game (id trong Jx2Maps.NPCS) → số cửa hàng</summary>
        public static readonly Dictionary<string, string> NPC = new Dictionary<string, string>
        {
            ["jx100_01"] = "33",
            ["jx100_04"] = "42",
            ["jx100_05"] = "34",
            ["jx100_06"] = "39",
            ["jx150_00"] = "36",
            ["jx150_03"] = "43",
            ["jx150_04"] = "37",
            ["jx150_05"] = "40",
            ["jx200_01"] = "33",
            ["jx200_04"] = "42",
            ["jx200_05"] = "34",
            ["jx200_06"] = "39",
            ["jx300_01"] = "33",
            ["jx300_04"] = "42",
            ["jx300_05"] = "34",
            ["jx300_06"] = "39",
            ["jx350_00"] = "36",
            ["jx350_03"] = "43",
            ["jx350_04"] = "37",
            ["jx350_05"] = "40",
            ["jx400_00"] = "33",
            ["jx400_03"] = "42",
            ["jx400_04"] = "34",
            ["jx400_05"] = "39",
            ["jx500_01"] = "36",
            ["jx500_02"] = "39",
            ["jx500_03"] = "43",
            ["jx500_04"] = "37",
        };

        /// <summary>Cửa hàng trang bị của một NPC; null là NPC không bán trang bị</summary>
        public static NpcShop Of(string npcId) => npcId != null && NPC.TryGetValue(npcId, out var s) ? SHOP[s] : null;
    }
}
