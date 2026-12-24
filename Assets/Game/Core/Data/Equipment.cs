// Port của src/data/equipment.ts.
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public sealed class WeaponTypeDef
    {
        public string Name;
        /// <summary>Khóa hình binh khí của renderer (Look.weapon); null là chưa có hình</summary>
        public string Look;
    }

    public sealed class EquipTier { public double Tier, Min, Max; }

    // StatKey: 'atk' | 'def' | 'hp' | AffixId
    // StatUnit: 'flat' (số cộng thẳng) | 'percent' (phân số, 0,05 là 5%)
    // StatAdd, cách calcStats cộng khóa đó:
    //   base: chỉ số gốc của món (công lực, phòng thủ, sinh lực), nhân hệ số cường hóa;
    //   percentMul: cộng vào hệ số (1 + tổng) nhân với công lực, sinh lực hoặc phòng thủ;
    //   rating: đổi ra điểm bằng ratingOf rồi đi đường cong có trần;
    //   add: cộng thẳng vào chỉ số cùng tên;
    //   attr: điểm tiềm năng, cộng trước khi quy ra chỉ số.
    public sealed class StatKeyDef
    {
        /// <summary>StatUnit</summary>
        public string Unit;
        /// <summary>StatAdd</summary>
        public string Add;
    }

    /* ---------- Schema catalog (trang-bi.md mục 5) ---------- */
    public class StatMod
    {
        /// <summary>StatKey</summary>
        public string K;
        public double V;
    }

    /// <summary>Effect Registry: giai đoạn B chỉ có cộng chỉ số. Thêm kiểu mới là thêm nhánh union và đường xử lý trong code, dữ liệu không chứa logic</summary>
    public class EffectDef
    {
        public string Id;
        /// <summary>'stat'</summary>
        public string Kind;
        public List<StatMod> Mods;
    }

    // EquipmentScope: 'universal' | 'branch_only'
    public class ItemDef
    {
        public string Id;
        public string Name;
        /// <summary>Slot</summary>
        public string Slot;
        /// <summary>Bậc 1 đến 15; requiredLevel phải nằm trong khoảng cấp của bậc</summary>
        public double EquipmentTier;
        public double RequiredLevel;
        /// <summary>Ngưỡng tiềm năng (vo-cong.md mục 4); Partial&lt;Record&lt;AttrId, number&gt;&gt;</summary>
        public JsMap<double> RequiredAttr;
        /// <summary>Giai đoạn B chỉ có universal; branch_only cần bảng nhánh của giai đoạn C</summary>
        public string EquipmentScope;
        public string Branch;
        public string Set;
        /// <summary>Vũ khí ngoài bộ: loại vũ khí; vũ khí của bộ: null, gán loại lúc sinh món (D9); ô khác: null</summary>
        public string WeaponType;
        /// <summary>Chỉ số gốc ở phẩm Thường, khóa trong BASE_STAT_KEYS</summary>
        public List<StatMod> BaseStats;
        /// <summary>Id trong pools; null là bể dòng mặc định theo ô, như đồ ngẫu nhiên</summary>
        public string AffixPool;
        /// <summary>Id trong effects</summary>
        public List<string> Effects;
        /// <summary>Lời dẫn: một đến hai câu, tối đa 120 ký tự (docs/thiet-ke/giao-dien/trang-bi.md mục 5)</summary>
        public string Desc;
        /// <summary>Id tranh trong assets/items; vũ khí của bộ để null và dùng tranh lớp nền theo loại vũ khí của món</summary>
        public string Art;
        public bool IsActive;
    }

    /// <summary>Thưởng của bộ ở một mốc số món (2 đến 6); nằm trong bộ sở hữu nó, không có id hay tham chiếu ngược. Các mốc cộng dồn, chỉ đếm món còn hiệu lực</summary>
    public class SetBonusRule
    {
        public double Pieces;
        public List<string> Effects;
    }

    /// <summary>Bộ đồ: số món suy ra từ 6 ô trang bị (mỗi ô một vị trí, gồm vũ khí), không lưu trong bộ</summary>
    public class EquipmentSet
    {
        public string Id;
        public string Name;
        public string EquipmentScope;
        public string Branch;
        public List<SetBonusRule> BonusRules;
        public bool IsActive;
    }

    /// <summary>
    /// Catalog. AffixPool là Partial&lt;Record&lt;AffixId, number&gt;&gt;: dòng (AffixId) đến trọng số không âm, ít nhất một trọng số dương.
    /// Chỉ là dữ liệu cấu hình; cách bốc dòng theo trọng số làm ở B2 cùng hàm sinh món, B1 không có logic ngẫu nhiên hay rơi đồ.
    /// </summary>
    public class Catalog
    {
        public JsMap<ItemDef> Items;
        public JsMap<EquipmentSet> Sets;
        public JsMap<EffectDef> Effects;
        public JsMap<JsMap<double>> Pools;
    }

    /// <summary>
    /// Dữ liệu trang bị (docs/thiet-ke/trang-bi.md). Giai đoạn A: registry loại vũ khí. Giai đoạn B1: schema catalog,
    /// 15 bậc tiến trình, khóa chỉ số kèm đơn vị và cách cộng, registry catalog (để trống tới khi nội dung B6 được duyệt).
    /// Hàm kiểm dữ liệu ở src/sim/catalog.ts.
    /// </summary>
    public static class Equipment
    {
        /// <summary>
        /// Registry loại vũ khí. Id không đổi khi đổi tên hiển thị; loại của các nhánh chưa thiết kế thì chưa có ở đây.
        /// look: khóa hình binh khí của renderer (Look.weapon), vẽ theo món đang cầm; chưa có hình thì vẽ theo phái.
        /// </summary>
        public static readonly JsMap<WeaponTypeDef> WEAPON_TYPES = new JsMap<WeaponTypeDef>
        {
            ["short_staff"] = new WeaponTypeDef { Name = "Đoản Côn", Look = "club" },
            ["staff"] = new WeaponTypeDef { Name = "Côn", Look = "staff" },
            ["sword"] = new WeaponTypeDef { Name = "Kiếm", Look = "sword" },
            ["whisk"] = new WeaponTypeDef { Name = "Phất Trần", Look = "whisk" },
            ["crossbow"] = new WeaponTypeDef { Name = "Nỏ", Look = "xbow" },
            ["gu_blade"] = new WeaponTypeDef { Name = "Cổ Đao", Look = "sickle" },
            ["claw"] = new WeaponTypeDef { Name = "Trảo", Look = "claw" },
            // Bao Tay của Võ Tông (Thiếu Lâm): bọc kín ngón để đấm, khác Trảo có móng dài; đeo hai tay, không bay (vo-tong.md mục 6)
            ["gauntlet"] = new WeaponTypeDef { Name = "Bao Tay", Look = "gauntlet" },
            // Pháp cụ chứa và điều phối cổ trùng của Nano Cổ; vẫn chiếm ô vũ khí
            ["gu_nest"] = new WeaponTypeDef { Name = "Ổ Cổ" },
            // Kim châm điều khiển bằng từ trường của Từ Châm
            ["magnetic_needles"] = new WeaponTypeDef { Name = "Châm Từ Trường" },
            // Cung và đao của bộ Tân Thủ (docs/thiet-ke/giao-dien/trang-bi.md mục 6)
            ["bow"] = new WeaponTypeDef { Name = "Cung", Look = "bow" },
            ["saber"] = new WeaponTypeDef { Name = "Đao", Look = "blade" },
            // Loại vũ khí của các hệ phái JX2 (SkillsJx2.cs); hình binh khí tạm mượn hình gần nhất của renderer, chưa có thì để trống
            ["zen_staff"] = new WeaponTypeDef { Name = "Thiền Trượng", Look = "staff" },
            ["hidden_weapon"] = new WeaponTypeDef { Name = "Ám Khí" },
            ["dagger"] = new WeaponTypeDef { Name = "Chủy Thủ", Look = "sickle" },
            ["zither"] = new WeaponTypeDef { Name = "Cầm" },
            ["brush"] = new WeaponTypeDef { Name = "Bút" },
            ["spear"] = new WeaponTypeDef { Name = "Thương", Look = "staff" },
            ["twin_blades"] = new WeaponTypeDef { Name = "Song Đao", Look = "blade" },
            ["lingzhi"] = new WeaponTypeDef { Name = "Linh Chi" },
            ["flute"] = new WeaponTypeDef { Name = "Địch" },
        };

        /// <summary>
        /// Luật loại vũ khí trong hàm hiệu lực (trang-bi.md mục 3.2, điều kiện 5): vũ khí không hợp phái đang cầm thì không cộng gì và không
        /// thi triển được chiêu. Bật ngày 24/12/2026 theo chủ dự án ("mỗi phái sẽ chỉ được đeo đúng vũ khí của phái đó", Chars.WeaponFits);
        /// bái sư thì sư phụ trao vũ khí của nhánh và cầm luôn nếu vũ khí Tân Thủ đang cầm không hợp
        /// </summary>
        public const bool WEAPON_TYPE_RULE = true;

        /* ---------- Bậc tiến trình trang bị (trang-bi.md mục 3.3, chốt 16/12/2026) ---------- */
        /// <summary>15 bậc theo cấp yêu cầu: T1 đến T10 mỗi bậc 10 cấp, T11 đến T15 mỗi bậc 5 cấp</summary>
        public static readonly EquipTier[] EQUIP_TIERS =
        {
            new EquipTier { Tier = 1, Min = 1, Max = 10 }, new EquipTier { Tier = 2, Min = 11, Max = 20 }, new EquipTier { Tier = 3, Min = 21, Max = 30 }, new EquipTier { Tier = 4, Min = 31, Max = 40 }, new EquipTier { Tier = 5, Min = 41, Max = 50 },
            new EquipTier { Tier = 6, Min = 51, Max = 60 }, new EquipTier { Tier = 7, Min = 61, Max = 70 }, new EquipTier { Tier = 8, Min = 71, Max = 80 }, new EquipTier { Tier = 9, Min = 81, Max = 90 }, new EquipTier { Tier = 10, Min = 91, Max = 100 },
            new EquipTier { Tier = 11, Min = 101, Max = 105 }, new EquipTier { Tier = 12, Min = 106, Max = 110 }, new EquipTier { Tier = 13, Min = 111, Max = 115 }, new EquipTier { Tier = 14, Min = 116, Max = 120 }, new EquipTier { Tier = 15, Min = 121, Max = 125 },
        };

        /// <summary>Bậc tiến trình của một cấp yêu cầu; cấp không nguyên hoặc ngoài 1 đến 125 thì null</summary>
        public static double? EquipmentTierOf(double lvl)
        {
            // Number.isInteger: số hữu hạn và không có phần lẻ
            if (double.IsNaN(lvl) || double.IsInfinity(lvl) || Math.Floor(lvl) != lvl) return null;
            foreach (var t in EQUIP_TIERS) if (lvl >= t.Min && lvl <= t.Max) return t.Tier;
            return null;
        }

        /* ---------- Khóa chỉ số của đồ catalog (D7) ---------- */
        /// <summary>Mỗi khóa đúng một đơn vị và một cách cộng; đơn vị của dòng AFFIX phải khớp cờ pct trong AFFIX (test/catalog.ts kiểm)</summary>
        public static readonly JsMap<StatKeyDef> STAT_KEYS = new JsMap<StatKeyDef>
        {
            ["atk"] = SK("flat", "base"), ["def"] = SK("flat", "base"), ["hp"] = SK("flat", "base"),
            ["atkP"] = SK("percent", "percentMul"), ["hpP"] = SK("percent", "percentMul"), ["defP"] = SK("percent", "percentMul"),
            ["crit"] = SK("percent", "rating"), ["haste"] = SK("percent", "rating"), ["speed"] = SK("percent", "rating"),
            ["critD"] = SK("percent", "add"), ["leech"] = SK("percent", "add"), ["xpP"] = SK("percent", "add"), ["goldP"] = SK("percent", "add"),
            ["mpRegen"] = SK("flat", "add"),
            ["coluc"] = SK("flat", "attr"), ["noinang"] = SK("flat", "attr"), ["thechat"] = SK("flat", "attr"), ["khihai"] = SK("flat", "attr"),
            ["phanxa"] = SK("flat", "attr"), ["cambien"] = SK("flat", "attr"), ["ychi"] = SK("flat", "attr"), ["mayman"] = SK("flat", "attr"),
        };
        static StatKeyDef SK(string unit, string add) => new StatKeyDef { Unit = unit, Add = add };

        /// <summary>Khóa dùng được trong baseStats: chỉ số gốc của món ở phẩm Thường, nhân phẩm chất đúng một lần lúc sinh (D4)</summary>
        public static readonly string[] BASE_STAT_KEYS = { "atk", "def", "hp" };

        /// <summary>Catalog thật: để trống tới khi nội dung B6 được chủ dự án duyệt và nhập ở B7</summary>
        public static readonly Catalog CATALOG = new Catalog { Items = new JsMap<ItemDef>(), Sets = new JsMap<EquipmentSet>(), Effects = new JsMap<EffectDef>(), Pools = new JsMap<JsMap<double>>() };
    }
}
