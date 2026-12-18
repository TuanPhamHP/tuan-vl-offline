// Port của test/gear.ts: trang bị giai đoạn A (registry loại vũ khí, vũ khí nhập môn, mặc được, hiệu lực) và tên đồ lớp nền.
// Phần lệnh equip của Game để trong #if GAME_READY; phần kiểm tệp tranh chờ tranh của bản Unity.
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Save;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class GearTests
    {
        static readonly Dictionary<string, string> ENTRY = new Dictionary<string, string> { ["tanthu"] = "short_staff", ["thieulam"] = "staff", ["vodang"] = "sword", ["ngami"] = "whisk", ["duongmon"] = "crossbow", ["ngudoc"] = "gu_blade" };
        static Item Copy(Item it) => Json.DeepClone(it);

        [Test]
        public void RegistryVaVuKhiNhapMon()
        {
            // Registry: 9 loại đã chốt, id snake_case, tên hiển thị không trùng
            var ids = Equipment.WEAPON_TYPES.Keys();
            Assert.AreEqual("short_staff,staff,sword,whisk,crossbow,gu_blade,claw,gu_nest,magnetic_needles,bow,saber", string.Join(",", ids), "registry");
            foreach (var id in ids)
            {
                Assert.IsTrue(Regex.IsMatch(id, "^[a-z]+(_[a-z]+)*$"), $"id {id} không phải snake_case");
                Assert.IsTrue(Equipment.WEAPON_TYPES[id].Name.Length > 0, $"{id} thiếu tên");
            }
            Assert.AreEqual(ids.Count, ids.Select(i => Equipment.WEAPON_TYPES[i].Name).Distinct().Count(), "tên loại vũ khí bị trùng");

            // Vũ khí nhập môn của từng mục trong SECTS, kể cả Tân Thủ
            foreach (var kv in Skills.SECTS)
            {
                var sd = kv.Value;
                Assert.IsTrue(sd.EntryWeaponTypes.Count > 0, $"{kv.Key} chưa có vũ khí nhập môn");
                foreach (var w in sd.EntryWeaponTypes) Assert.IsTrue(Equipment.WEAPON_TYPES.Has(w), $"{kv.Key}: loại {w} không có trong registry");
                Assert.AreEqual(ENTRY[kv.Key], sd.EntryWeaponTypes[0], $"{kv.Key}: vũ khí nhập môn");
            }
            // Tân Thủ dùng được cả bốn loại của bộ Tân Thủ
            Assert.AreEqual("short_staff,sword,bow,saber", string.Join(",", Skills.SECTS["tanthu"].EntryWeaponTypes), "vũ khí nhập môn Tân Thủ");
        }

        [Test]
        public void SinhVuKhiVaHieuLuc()
        {
            // Vũ khí sinh mới mang loại nhập môn của phái được truyền vào, tên giữ như cũ; ô khác không có loại
            var rng = new Rng(11);
            foreach (var sect in Skills.SECTS.Keys()) foreach (var slot in Items.SLOTS)
                {
                    var it = Items.MakeItem(rng, 1, sect, 30, 2, slot);
                    if (slot == "weapon")
                    {
                        Assert.AreEqual(ENTRY[sect], it.WeaponType, $"{sect}: vũ khí sinh ra mang loại");
                        Assert.IsTrue(it.Name == Items.ItemName(it) && (Items.ItemLook(it) != null || it.Name.EndsWith(Equipment.WEAPON_TYPES[it.WeaponType].Name)), $"{sect}: tên vũ khí \"{it.Name}\" không theo bảng tên riêng hay tên trong WEAPON_TYPES");
                    }
                    else Assert.IsNull(it.WeaponType, $"{sect}: ô {slot} lại có weaponType");
                }
            // Thêm loại vũ khí không được ăn thêm số ngẫu nhiên: hai lần sinh cùng hạt giống ra cùng chuỗi
            var r1 = new Rng(5); var r2 = new Rng(5);
            Items.MakeItem(r1, 1, "vodang", 20, 3, "weapon"); Items.MakeItem(r2, 1, "vodang", 20, 3, "ring");
            Assert.AreEqual(r1.Next(), r2.Next(), "sinh vũ khí dùng số ngẫu nhiên khác các ô khác");
            // Tân Thủ: loại vũ khí gieo bằng RNG riêng trong bốn loại nhập môn; RNG chính không bị gọi thêm; phái một loại không gọi RNG riêng
            var main1 = new Rng(9); var main2 = new Rng(9); var wr = new Rng(4); var seen = new HashSet<string>();
            for (int i = 0; i < 200; i++)
            {
                var w = Items.MakeItem(main1, i, "tanthu", 5, 0, "weapon", wr); Items.MakeItem(main2, i, "tanthu", 5, 0, "weapon"); seen.Add(w.WeaponType);
                Assert.IsTrue(Skills.SECTS["tanthu"].EntryWeaponTypes.Contains(w.WeaponType), $"Tân Thủ rơi loại lạ {w.WeaponType}");
            }
            Assert.AreEqual("bow,saber,short_staff,sword", string.Join(",", seen.OrderBy(x => x, System.StringComparer.Ordinal)), "200 vũ khí Tân Thủ");
            Assert.AreEqual(main1.Next(), main2.Next(), "gieo loại vũ khí làm lệch RNG chính");
            var wr2 = new Rng(4); double before = new Rng(4).Next(); Items.MakeItem(new Rng(1), 1, "vodang", 5, 0, "weapon", wr2);
            Assert.AreEqual(before, wr2.Next(), "phái một loại vũ khí vẫn gọi RNG riêng");

            // Mặc được và có hiệu lực
            Assert.IsFalse(Equipment.WEAPON_TYPE_RULE, "giai đoạn A: luật loại vũ khí phải tắt (bật lên thì lập lại mốc sim, trang-bi.md 11.27)");
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Sect = "thieulam"; c.Lvl = 20;
            Assert.AreEqual("staff", string.Join(",", Chars.WeaponTypesOf(c)), "Thiếu Lâm chưa có nhánh");
            Item old = Items.MakeItem(rng, 2, "tanthu", 9, 3, "weapon"), own = Items.MakeItem(rng, 3, "thieulam", 12, 1, "weapon"), ring = Items.MakeItem(rng, 4, "thieulam", 12, 2, "ring");
            Assert.IsTrue(Chars.CanEquip(c, old) && Chars.CanEquip(c, own) && Chars.CanEquip(c, ring), "đồ lớp nền phải mặc được hết");
            Assert.IsNull(Chars.InactiveWhy(c, old), "luật tắt mà Đoản Côn của Thiếu Lâm vẫn mất hiệu lực");
            Assert.AreEqual("weapon", Chars.InactiveWhy(c, old, true), "luật bật mà Đoản Côn của Thiếu Lâm vẫn có hiệu lực");
            Assert.IsNull(Chars.InactiveWhy(c, own, true), "luật bật mà Côn của Thiếu Lâm mất hiệu lực");
            Assert.IsNull(Chars.InactiveWhy(c, ring, true), "luật loại vũ khí xét cả nhẫn");
            var untyped = Copy(old); untyped.WeaponType = null;
            Assert.IsNull(Chars.InactiveWhy(c, untyped, true), "vũ khí chưa có loại bị coi là sai loại");
            var broken = Copy(own); broken.Dur = 0;
            Assert.IsTrue(Chars.InactiveWhy(c, broken) == "broken" && Chars.InactiveWhy(c, broken, true) == "broken", "đồ hỏng chưa mất hiệu lực");
            Assert.IsTrue(!Chars.IsActive(c, broken) && Chars.IsActive(c, own) && !Chars.IsActive(c, null), "isActive sai");

            // Giai đoạn A không đổi chỉ số: vũ khí khác loại vẫn cộng đủ, loại vũ khí không ảnh hưởng gì tới calcStats
            c.Equip = new JsMap<Item> { ["weapon"] = old };
            string withType = Json.Stringify(Chars.CalcStats(c)); double p1 = Chars.CharPower(c);
            c.Equip = new JsMap<Item> { ["weapon"] = untyped };
            Assert.AreEqual(withType, Json.Stringify(Chars.CalcStats(c)), "có loại vũ khí làm đổi chỉ số");
            c.Equip = new JsMap<Item>();
            Assert.IsTrue(Chars.CharPower(c) < p1, "vũ khí Đoản Côn không còn được cộng vào lực chiến");
        }

        [Test]
        public void LenhEquipNhanDoLopNen()
        {
            var rng = new Rng(11);
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Sect = "thieulam"; c.Lvl = 20;
            Item old = Items.MakeItem(rng, 2, "tanthu", 9, 3, "weapon"), own = Items.MakeItem(rng, 3, "thieulam", 12, 1, "weapon");
            // Lệnh equip của Game vẫn nhận đồ lớp nền như cũ
            c.Equip = new JsMap<Item>(); c.Bag = new List<Item> { old, own };
            var g = new Game(c, 3); g.Equip(own);
            Assert.IsTrue(c.Equip["weapon"] == own && c.Bag.Count == 1 && c.Bag[0] == old, "lệnh equip không nhận vũ khí của phái");
            g.Equip(old);
            Assert.IsTrue(c.Equip["weapon"] == old && c.Bag.Contains(own), "lệnh equip không nhận Đoản Côn như trước");
        }

        /* ---------- Tên riêng, lời dẫn, tranh của đồ lớp nền (docs/thiet-ke/giao-dien/trang-bi.md mục 5, 6) ---------- */
        [Test]
        public void TenRiengDoLopNen()
        {
            // Bậc tranh và tên: 7 bậc mỗi bậc 10 cấp theo tên bậc; bậc áo 3D vẫn 5 bậc mỗi bậc 15 cấp
            Assert.AreEqual("1,1,2,2,3,6,7,7", string.Join(",", new double[] { 1, 9, 10, 19, 20, 59, 60, 125 }.Select(l => Js.Num(Items.LookTier(l)))), "lookTier");
            Assert.AreEqual("1,1,2,4,5,5", string.Join(",", new double[] { 1, 15, 16, 60, 61, 125 }.Select(l => Js.Num(Items.GearTier(l)))), "gearTier đổi");
            var named = new Dictionary<string, ItemLook>();
            foreach (var kv in ItemLooks.BASE_LOOKS)
            {
                var key = kv.Key; var l = kv.Value;
                int words = Regex.Split(l.Name.Trim(), @"\s+").Length;
                Assert.IsTrue(Regex.IsMatch(key, "^t[1-7]_[a-z_]+$"), $"khóa {key} sai dạng");
                Assert.IsTrue(words >= 2 && words <= 5, $"{key}: tên \"{l.Name}\" có {words} chữ, cần 2 đến 5");
                Assert.IsTrue(l.Desc.Length > 0 && PotsTests.CodePoints(l.Desc) <= 120, $"{key}: lời dẫn dài {PotsTests.CodePoints(l.Desc)} ký tự, tối đa 120");
                // Hai khóa chỉ được trùng tên khi dùng chung một dòng (vũ khí phái đầu tiên ở bậc 1 và 2)
                Assert.IsTrue(!named.ContainsKey(l.Name) || ReferenceEquals(named[l.Name], l), $"{key}: tên \"{l.Name}\" trùng với món khác"); named[l.Name] = l;
                if (!string.IsNullOrEmpty(l.Art)) Assert.AreEqual(key, l.Art, $"{key}: tranh khác khóa");
            }
            foreach (var k in new[] { "short_staff", "sword", "bow", "saber", "helm", "armor", "boots", "pendant", "ring" }) Assert.IsFalse(string.IsNullOrEmpty(ItemLooks.BASE_LOOKS["t1_" + k]?.Art), $"bộ Tân Thủ thiếu tranh t1_{k}");
            // Mọi loại vũ khí đang rơi và mọi ô đều có tên riêng ở cả 7 bậc (bảng hỏi vòng 1 và 2)
            var drops = Skills.SECTS.Values().SelectMany(d => d.EntryWeaponTypes).Distinct().ToList();
            for (int t = 1; t <= 7; t++) foreach (var k in drops.Concat(new[] { "helm", "armor", "boots", "pendant", "ring" })) Assert.IsTrue(ItemLooks.BASE_LOOKS.Has($"t{t}_{k}"), $"thiếu tên riêng t{t}_{k}");
            // Đồ sinh mới mang tên riêng nếu có dòng trong bảng, không thì giữ tên ghép; không đổi chỉ số hay số ngẫu nhiên
            Item n1 = Items.MakeItem(new Rng(3), 1, "tanthu", 5, 0, "weapon"), n2 = Items.MakeItem(new Rng(3), 1, "tanthu", 5, 0, "ring"), n3 = Items.MakeItem(new Rng(3), 1, "thieulam", 5, 0, "weapon"), n4 = Items.MakeItem(new Rng(3), 1, "tanthu", 20, 0, "helm");
            Assert.IsTrue(n1.Name == "Gậy Đuổi Gà" && Items.LookKey(n1) == "t1_short_staff", $"vũ khí Tân Thủ cấp 5 tên \"{n1.Name}\"");
            Assert.AreEqual("Nhẫn Đồng Hàng Chợ", n2.Name, "nhẫn cấp 5");
            Assert.IsTrue(n3.Name == "Cán Chổi Quét Chùa" && Items.LookKey(n3) == "t1_staff", $"côn Thiếu Lâm cấp 5 tên \"{n3.Name}\"");
            Assert.IsTrue(n4.Name == "Nón Bù Nhìn" && Items.LookKey(n4) == "t3_helm", $"nón cấp 20 (bậc 3) tên \"{n4.Name}\"");
            var n5 = Items.MakeItem(new Rng(3), 1, "tanthu", 12, 0, "weapon");
            Assert.IsTrue(Items.LookKey(n5) == "t2_short_staff" && n5.Name == "Gậy Chăn Vịt", $"vũ khí Tân Thủ cấp 12 tên \"{n5.Name}\", khóa {Items.LookKey(n5)}");
            // Đồ cũ trong save giữ tên lưu; tên hiển thị lấy theo bảng nếu có
            var legacy = Copy(n1); legacy.Name = "Thô Kiếm"; legacy.WeaponType = "sword";
            Assert.IsTrue(Items.ItemName(legacy) == "Kiếm Ghẻ" && legacy.Name == "Thô Kiếm", "đồ cũ không hiện tên riêng hoặc bị sửa tên lưu");
            var claw = Copy(n1); claw.Lvl = 40; claw.WeaponType = "claw"; claw.Name = "Hàn Tinh Trảo";
            Assert.AreEqual("Hàn Tinh Trảo", Items.ItemName(claw), "loại chưa có tên riêng (Trảo) không giữ tên lưu");
        }

        [Test, Ignore("chờ tranh đồ của bản Unity (bản web kiểm assets/items/<art>.webp và <art>_s.webp)")]
        public void DuTepTranhDo() { }
    }
}
