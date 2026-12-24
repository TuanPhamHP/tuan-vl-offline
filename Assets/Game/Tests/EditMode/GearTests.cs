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
        static readonly Dictionary<string, string> ENTRY = new Dictionary<string, string> { ["tanthu"] = "short_staff", ["thieulam"] = "staff", ["vodang"] = "sword", ["ngami"] = "whisk", ["duongmon"] = "crossbow", ["ngudoc"] = "gu_blade", ["caibang"] = "staff", ["duonggia"] = "bow", ["conlon"] = "sword", ["minhgiao"] = "saber", ["thuyyen"] = "whisk" };
        static Item Copy(Item it) => Json.DeepClone(it);

        [Test]
        public void RegistryVaVuKhiNhapMon()
        {
            // Registry: 12 loại đã chốt cộng 9 loại của các hệ phái JX2, id snake_case, tên hiển thị không trùng
            var ids = Equipment.WEAPON_TYPES.Keys();
            Assert.AreEqual("short_staff,staff,sword,whisk,crossbow,gu_blade,claw,gauntlet,gu_nest,magnetic_needles,bow,saber,zen_staff,hidden_weapon,dagger,zither,brush,spear,twin_blades,lingzhi,flute", string.Join(",", ids), "registry");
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

            // Mặc được và có hiệu lực. Luật loại vũ khí bật từ 24/12/2026 (chủ dự án: mỗi phái chỉ đeo đúng vũ khí của phái)
            Assert.IsTrue(Equipment.WEAPON_TYPE_RULE, "luật loại vũ khí phải bật");
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Sect = "thieulam"; c.Lvl = 20;
            Assert.AreEqual("staff", string.Join(",", Chars.WeaponTypesOf(c)), "Thiếu Lâm chưa có nhánh");
            Item old = Items.MakeItem(rng, 2, "tanthu", 9, 3, "weapon"), own = Items.MakeItem(rng, 3, "thieulam", 12, 1, "weapon"), ring = Items.MakeItem(rng, 4, "thieulam", 12, 2, "ring");
            Assert.IsTrue(!Chars.CanEquip(c, old) && Chars.CanEquip(c, own) && Chars.CanEquip(c, ring), "Thiếu Lâm không đeo được Đoản Côn, đeo được Côn và nhẫn");
            StringAssert.StartsWith("Không thể đeo vũ khí này", Chars.EquipWhy(c, old));
            Assert.AreEqual("weapon", Chars.InactiveWhy(c, old), "luật bật mà Đoản Côn của Thiếu Lâm vẫn có hiệu lực");
            // Tân Thủ đeo được mọi loại
            var tt = Chars.SimChar("Tân", BotConfig.DefaultBot()); Assert.IsTrue(Chars.CanEquip(tt, old) && Chars.CanEquip(tt, own) && Chars.InactiveWhy(tt, own) == null);
            Assert.AreEqual("weapon", Chars.InactiveWhy(c, old, true), "luật bật mà Đoản Côn của Thiếu Lâm vẫn có hiệu lực");
            Assert.IsNull(Chars.InactiveWhy(c, own, true), "luật bật mà Côn của Thiếu Lâm mất hiệu lực");
            Assert.IsNull(Chars.InactiveWhy(c, ring, true), "luật loại vũ khí xét cả nhẫn");
            var untyped = Copy(old); untyped.WeaponType = null;
            Assert.IsNull(Chars.InactiveWhy(c, untyped, true), "vũ khí chưa có loại bị coi là sai loại");
            var broken = Copy(own); broken.Dur = 0;
            Assert.IsTrue(Chars.InactiveWhy(c, broken) == "broken" && Chars.InactiveWhy(c, broken, true) == "broken", "đồ hỏng chưa mất hiệu lực");
            Assert.IsTrue(!Chars.IsActive(c, broken) && Chars.IsActive(c, own) && !Chars.IsActive(c, null), "isActive sai");

            // Vũ khí sai loại còn nằm trên người thì không cộng gì và không tính là đang cầm vũ khí; vũ khí chưa có loại vẫn cộng
            c.Equip = new JsMap<Item>(); string none = Json.Stringify(Chars.CalcStats(c)); double p0 = Chars.CharPower(c);
            c.Equip = new JsMap<Item> { ["weapon"] = old };
            Assert.AreEqual(none, Json.Stringify(Chars.CalcStats(c)), "Đoản Côn sai loại vẫn cộng chỉ số"); Assert.IsFalse(Chars.Armed(c));
            c.Equip = new JsMap<Item> { ["weapon"] = untyped };
            Assert.IsTrue(Chars.CharPower(c) > p0, "vũ khí chưa có loại phải được cộng"); Assert.IsTrue(Chars.Armed(c));
            c.Equip = new JsMap<Item>();
        }

        [Test]
        public void LenhEquipNhanDoLopNen()
        {
            // Đồ lớp nền cũ: chạy khi chưa nạp bảng mẫu JX2 (nạp rồi thì Game thu mua hết đồ cũ lúc dựng), nạp lại sau khi xong
            Jx2Items.Unload();
            try
            {
                var rng = new Rng(11);
                var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Sect = "thieulam"; c.Lvl = 20;
                Item old = Items.MakeItem(rng, 2, "tanthu", 9, 3, "weapon"), own = Items.MakeItem(rng, 3, "thieulam", 12, 1, "weapon");
                // Lệnh equip của Game vẫn nhận đồ lớp nền như cũ
                c.Equip = new JsMap<Item>(); c.Bag = new List<Item> { old, own };
                var g = new Game(c, 3); g.Equip(own);
                Assert.IsTrue(c.Equip["weapon"] == own && c.Bag.Count == 1 && c.Bag[0] == old, "lệnh equip không nhận vũ khí của phái");
                g.Equip(old);
                Assert.IsTrue(c.Equip["weapon"] == own && c.Bag.Contains(old), "Thiếu Lâm đeo được Đoản Côn (sai loại vũ khí)");
            }
            finally { Jx2Items.LoadDefault(); }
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
                Assert.IsTrue(l.Desc.Length > 0 && (PotsTests.CodePoints(l.Desc) <= 120 || System.Array.IndexOf(LONG_DESC, key) >= 0), $"{key}: lời dẫn dài {PotsTests.CodePoints(l.Desc)} ký tự, tối đa 120");
                // Hai khóa chỉ được trùng tên khi dùng chung một dòng (vũ khí phái đầu tiên ở bậc 1 và 2)
                Assert.IsTrue(!named.ContainsKey(l.Name) || ReferenceEquals(named[l.Name], l), $"{key}: tên \"{l.Name}\" trùng với món khác"); named[l.Name] = l;
                // Tranh trùng khóa; dòng dùng chung (bốn vũ khí phái và Trảo ở bậc 1, 2) thì tranh là một khóa khác cũng trỏ vào chính dòng đó
                if (!string.IsNullOrEmpty(l.Art)) Assert.IsTrue(key == l.Art || ReferenceEquals(ItemLooks.BASE_LOOKS[l.Art], l), $"{key}: tranh {l.Art} khác khóa");
            }
            foreach (var k in new[] { "short_staff", "sword", "bow", "saber", "helm", "armor", "boots", "pendant", "ring" }) Assert.IsFalse(string.IsNullOrEmpty(ItemLooks.BASE_LOOKS["t1_" + k]?.Art), $"bộ Tân Thủ thiếu tranh t1_{k}");
            // Mọi loại vũ khí đang rơi và mọi ô đều có tên riêng ở cả 7 bậc (bảng hỏi vòng 1 và 2)
            var drops = Skills.SECTS.Values().SelectMany(d => d.EntryWeaponTypes).Distinct().ToList();
            for (int t = 1; t <= 7; t++) foreach (var k in drops.Concat(new[] { "helm", "armor", "pants", "boots", "pendant", "ring" })) Assert.IsTrue(ItemLooks.BASE_LOOKS.Has($"t{t}_{k}"), $"thiếu tên riêng t{t}_{k}");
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
            // Trảo có tên riêng từ 19/12/2026 (tranh-trang-bi.md mục 9): hiện tên riêng, tên lưu không đổi; loại chưa có tên riêng (Ổ Cổ) giữ tên lưu
            var claw = Copy(n1); claw.Lvl = 40; claw.WeaponType = "claw"; claw.Name = "Hàn Tinh Trảo";
            Assert.IsTrue(Items.ItemName(claw) == "Trảo Hổ Hóa Mèo" && claw.Name == "Hàn Tinh Trảo", "Trảo cấp 40 không hiện tên riêng bậc 5 hoặc bị sửa tên lưu");
            var nest = Copy(n1); nest.Lvl = 40; nest.WeaponType = "gu_nest"; nest.Name = "Hàn Tinh Ổ Cổ";
            Assert.AreEqual("Hàn Tinh Ổ Cổ", Items.ItemName(nest), "loại chưa có tên riêng (Ổ Cổ) không giữ tên lưu");
        }

        /* ---------- Tranh lớp nền bậc 1 đến 7 (docs/thiet-ke/giao-dien/tranh-trang-bi.md mục 2 và 9) ---------- */
        static readonly string[] LOOK_KINDS = { "short_staff", "staff", "sword", "whisk", "crossbow", "gu_blade", "bow", "saber", "claw", "gauntlet", "helm", "armor", "pants", "boots", "pendant", "ring" };
        /// <summary>Các tên 5 chữ chủ dự án đã duyệt ở bảng hỏi 16/12/2026; tên mới phải 2 đến 4 chữ (trang-bi.md mục 5.1)</summary>
        /// <summary>Lời dẫn dài quá 120 ký tự mà bên thiết kế đã giao (vo-tong.md mục 6.2, 138 ký tự); đã báo chủ dự án, chờ bản rút gọn</summary>
        static readonly string[] LONG_DESC = { "t7_gauntlet" };
        static readonly string[] FIVE_WORDS = { "Đá Cuội Tự Xưng Ngọc", "Nỏ Thổ Phỉ Sửa Lại", "Kiếm Gỗ Đào Trừ Tà", "Áo Chẽn Da Hơi Chật" };

        /// <summary>Thư mục tranh đồ trong repo: đi ngược từ thư mục chạy test tới khi thấy Assets/Game</summary>
        static string ItemsDir()
        {
            foreach (var start in new[] { TestContext.CurrentContext.TestDirectory, System.IO.Directory.GetCurrentDirectory() })
                for (var d = new System.IO.DirectoryInfo(start); d != null; d = d.Parent)
                {
                    string p = System.IO.Path.Combine(d.FullName, "Assets", "Game", "Art", "Items", "Pack");
                    if (System.IO.Directory.Exists(p)) return p;
                }
            return null;
        }

        [Test]
        public void DuTepTranhDo()
        {
            string dir = ItemsDir(); Assert.IsNotNull(dir, "không tìm thấy Assets/Game/Art/Items/Pack");
            var named = new Dictionary<string, ItemLook>();
            for (int t = 1; t <= 7; t++)
                foreach (var k in LOOK_KINDS)
                {
                    string key = $"t{t}_{k}"; var l = ItemLooks.BASE_LOOKS[key];
                    Assert.IsNotNull(l, $"thiếu dòng {key}");
                    Assert.IsFalse(string.IsNullOrEmpty(l.Art), $"{key}: chưa có tranh");
                    Assert.IsTrue(System.IO.File.Exists(System.IO.Path.Combine(dir, l.Art + ".png")), $"{key}: thiếu tệp {l.Art}.png");
                    Assert.IsTrue(System.IO.File.Exists(System.IO.Path.Combine(dir, l.Art + "_s.png")), $"{key}: thiếu tệp {l.Art}_s.png");
                    int words = Regex.Split(l.Name.Trim(), @"\s+").Length;
                    Assert.IsTrue(words >= 2 && (words <= 4 || System.Array.IndexOf(FIVE_WORDS, l.Name) >= 0), $"{key}: tên \"{l.Name}\" có {words} chữ, cần 2 đến 4");
                    // Lời dẫn tối đa 120 ký tự; dòng dài nhất đã duyệt là 119 (Đao Cho Thuê)
                    Assert.IsTrue(l.Desc.Length > 0 && (PotsTests.CodePoints(l.Desc) <= 120 || System.Array.IndexOf(LONG_DESC, key) >= 0), $"{key}: lời dẫn dài {PotsTests.CodePoints(l.Desc)} ký tự, tối đa 120");
                    Assert.IsTrue(!named.ContainsKey(l.Name) || ReferenceEquals(named[l.Name], l), $"{key}: tên \"{l.Name}\" trùng với món khác"); named[l.Name] = l;
                }
            Assert.AreEqual(7 * LOOK_KINDS.Length, ItemLooks.BASE_LOOKS.Keys().Count, "bảng có khóa ngoài 7 bậc × 15 món");
            // Bậc 1: bốn vũ khí phái và Trảo dùng chung dòng và tranh bậc 2; quần có ô từ 19/12/2026, Trảo vẫn là dữ liệu hiển thị, chưa rơi
            foreach (var k in new[] { "staff", "whisk", "crossbow", "gu_blade", "claw", "gauntlet" })
            {
                Assert.AreSame(ItemLooks.BASE_LOOKS["t2_" + k], ItemLooks.BASE_LOOKS["t1_" + k], $"t1_{k} phải dùng chung dòng bậc 2");
                Assert.AreEqual("t2_" + k, ItemLooks.BASE_LOOKS["t1_" + k].Art, $"t1_{k} phải dùng tranh bậc 2");
            }
            Assert.AreEqual("Cán Chổi Quét Chùa", ItemLooks.BASE_LOOKS["t1_staff"].Name, "tên vũ khí phái bậc 1 không được đổi");
            Assert.AreEqual(System.Array.IndexOf(Items.SLOTS, "armor") + 1, System.Array.IndexOf(Items.SLOTS, "pants"), "ô quần phải đứng ngay sau áo");
        }

        static readonly string[] PANTS_AFFIX = { "hpP", "defP", "coluc", "noinang", "thechat", "khihai", "phanxa", "cambien", "ychi", "mayman" };

        /// <summary>Ô quần (chủ dự án duyệt 19/12/2026): đứng ngay sau áo, chỉ số gốc nằm giữa nón và áo, bể dòng, tên riêng đủ 7 bậc</summary>
        [Test]
        public void OQuanChiSoVaBeDong()
        {
            // Sáu ô theo JX2 (22/12/2026): bỏ ô giày, ring và pendant là hai ô trang sức
            Assert.AreEqual("weapon,helm,armor,pants,ring,pendant", string.Join(",", Items.SLOTS), "thứ tự ô");
            Assert.AreEqual("Hạ y", Items.SLOT_NAME["pants"]); Assert.AreEqual("pants", Slots.Pants);
            // Chỉ số gốc: Def = round((4 + 1,8·l)·m), Hp = round((8 + 3,2·l)·m), m = (1 + 0,13·q) × gieo 0,94 đến 1,06; truyền ô thì không gọi Pick
            foreach (double lvl in new double[] { 1, 9, 30, 60, 125 }) for (int q = 0; q < 5; q++)
                {
                    var it = Items.MakeItem(new Rng(41), 1, "vodang", lvl, q, "pants");
                    double m = (1 + 0.13 * q) * new Rng(41).Range(0.94, 1.06);
                    Assert.AreEqual(Js.Round((4 + 1.8 * lvl) * m), it.Def, $"Def cấp {lvl} phẩm {q}"); Assert.AreEqual(Js.Round((8 + 3.2 * lvl) * m), it.Hp, $"Hp cấp {lvl} phẩm {q}");
                    Assert.AreEqual(0, it.Atk); Assert.IsNull(it.WeaponType); Assert.AreEqual(q, it.Affix.Count, "số dòng theo phẩm chất");
                    Item helm = Items.MakeItem(new Rng(41), 1, "vodang", lvl, q, "helm"), armor = Items.MakeItem(new Rng(41), 1, "vodang", lvl, q, "armor");
                    Assert.IsTrue(helm.Def <= it.Def && it.Def <= armor.Def && helm.Hp <= it.Hp && it.Hp <= armor.Hp, $"quần phải nằm giữa nón và áo (cấp {lvl})");
                    if (lvl >= 9) Assert.IsTrue(helm.Def < it.Def && it.Def < armor.Def && helm.Hp < it.Hp && it.Hp < armor.Hp, $"quần phải hơn nón, kém áo (cấp {lvl})");
                }
            // Bể dòng: sinh lực, phòng thủ và tám tiềm năng; không dòng nào khác
            var rng = new Rng(7); var seen = new HashSet<string>();
            for (int i = 0; i < 400; i++) foreach (var a in Items.MakeItem(rng, i, "ngami", 40, 4, "pants").Affix) seen.Add(a.K);
            Assert.AreEqual(string.Join(",", PANTS_AFFIX.OrderBy(x => x, System.StringComparer.Ordinal)), string.Join(",", seen.OrderBy(x => x, System.StringComparer.Ordinal)), "bể dòng của quần");
            // Tên riêng và tranh đủ 7 bậc; danh từ ghép cũ chỉ là dự phòng
            for (int t = 1; t <= 7; t++)
            {
                var it = Items.MakeItem(new Rng(t), 1, "tanthu", System.Math.Max(1, (t - 1) * 10), 0, "pants");
                Assert.AreEqual(ItemLooks.BASE_LOOKS[$"t{t}_pants"].Name, Items.ItemName(it), $"tên quần bậc {t}"); Assert.AreEqual(it.Name, Items.ItemName(it));
                Assert.IsFalse(string.IsNullOrEmpty(Items.ItemLook(it)?.Art), $"tranh quần bậc {t}");
            }
            // Ô gieo ngẫu nhiên có ra quần (Pick trong 7 ô)
            var r2 = new Rng(3); int pants = 0; for (int i = 0; i < 700; i++) if (Items.MakeItem(r2, i, "tanthu", 5, 0).Slot == "pants") pants++;
            Assert.IsTrue(pants > 60 && pants < 140, $"700 món gieo ô ra {pants} chiếc quần, chờ khoảng 100");
        }

        /// <summary>Mặc, tháo quần đổi chỉ số và ngoại hình; quần hỏng mất hiệu lực; auto tự mặc quần như mọi ô khác</summary>
        [Test]
        public void OQuanMacThaoVaAuto()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
            Assert.IsNull(c.Equip["pants"], "nhân vật mới chưa có quần");
            double hp0 = g.Player.St.HpMax, def0 = g.Player.St.Pdef, pw0 = g.Power();
            var it = Items.MakeItem(new Rng(2), c.NextId++, c.Sect, 9, 3, "pants"); it.Affix.Clear();
            Assert.IsTrue(Chars.CanEquip(c, it) && Chars.IsActive(c, it)); Assert.IsTrue(Chars.PowerWith(c, it) > pw0, "quần không làm tăng lực chiến");
            c.Bag.Add(it); g.Equip(it);
            Assert.AreSame(it, c.Equip["pants"]); Assert.IsFalse(c.Bag.Contains(it));
            Assert.AreEqual(hp0 + it.Hp, g.Player.St.HpMax, 1e-6, "sinh lực sau khi mặc quần"); Assert.IsTrue(g.Player.St.Pdef > def0, "phòng thủ sau khi mặc quần");
            Assert.IsNotNull(g.Player.Look.Gear?.Pants, "Look.Gear chưa có quần"); Assert.AreEqual(Items.GearTier(9), g.Player.Look.Gear.Pants[0]); Assert.AreEqual(3, g.Player.Look.Gear.Pants[1]);
            // Quần hỏng: mất hiệu lực như mọi món
            it.Dur = 0; Assert.AreEqual("broken", Chars.InactiveWhy(c, it)); Assert.AreEqual(hp0, Chars.CalcStats(c).HpMax, 1e-6, "quần hỏng vẫn cộng sinh lực"); it.Dur = it.DurMax;
            // Mặc món khác cùng ô thì món cũ về túi; tháo ra thì chỉ số về như cũ
            var it2 = Items.MakeItem(new Rng(3), c.NextId++, c.Sect, 9, 4, "pants"); c.Bag.Add(it2); g.Equip(it2);
            Assert.AreSame(it2, c.Equip["pants"]); Assert.IsTrue(c.Bag.Contains(it));
            g.Unequip("pants");
            Assert.IsNull(c.Equip["pants"]); Assert.IsTrue(c.Bag.Contains(it2)); Assert.AreEqual(hp0, g.Player.St.HpMax, 1e-6); Assert.AreEqual(def0, g.Player.St.Pdef, 1e-6); Assert.IsNull(g.Player.Look.Gear?.Pants);

            // Auto: trong túi có quần mạnh hơn (ô đang trống) thì tự mặc qua lệnh Equip, không cần cấu hình riêng cho ô quần
            var c3 = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g3 = new Game(c3, 5); var b = new LacKiem.Bot.Bot(g3); b.Start();
            var p3 = Items.MakeItem(new Rng(4), c3.NextId++, c3.Sect, 5, 3, "pants"); c3.Bag.Add(p3);
            for (int i = 0; i < 200 && c3.Equip["pants"] == null; i++) { g3.Tick(0.05); b.Tick(0.05); foreach (var e in g3.Events) b.OnEvent(e); g3.Events.Clear(); }
            Assert.AreSame(p3, c3.Equip["pants"], "auto không tự mặc quần");
        }

        /// <summary>Lệnh thử TestKitTiers: mỗi bậc một vũ khí và sáu ô (có quần), món nào cũng có tranh; không đụng RNG của trận đấu</summary>
        [Test]
        public void DoThuTheoBac()
        {
            // Đồ lớp nền cũ: chạy khi chưa nạp bảng mẫu JX2 (nạp rồi thì Game thu mua hết đồ cũ lúc dựng), nạp lại sau khi xong
            Jx2Items.Unload();
            try
            {
                var c = Chars.SimChar("Thử", LacKiem.Bot.BotConfig.DefaultBot()); var g = new Game(c, 5); var g2 = new Game(Chars.SimChar("Thử", LacKiem.Bot.BotConfig.DefaultBot()), 5);
                Assert.AreEqual(14, g.TestKitTiers(3, 7), "số món");
                foreach (int t in new[] { 3, 7 })
                    foreach (var s in Items.SLOTS)
                        Assert.AreEqual(1, c.Bag.Count(it => it.Slot == s && Items.LookTier(it.Lvl) == t && !string.IsNullOrEmpty(Items.ItemLook(it)?.Art)), $"bậc {t} ô {s}");
                Assert.AreEqual(g2.Rng.Next(), g.Rng.Next(), "lệnh thử làm lệch RNG của trận đấu");
            }
            finally { Jx2Items.LoadDefault(); }
        }

        /// <summary>Lệnh thử TestDrops: đủ năm phẩm chất, vũ khí và áo bậc 3 và 7, tiền, hai loại linh thạch, thuốc; nằm ngoài tầm tự nhặt</summary>
        [Test]
        public void DoRoiThu()
        {
            var c = Chars.SimChar("Thử", LacKiem.Bot.BotConfig.DefaultBot()); var g = new Game(c, 5); var g2 = new Game(Chars.SimChar("Thử", LacKiem.Bot.BotConfig.DefaultBot()), 5);
            int n = g.TestDrops(); Assert.AreEqual(n, g.Drops.Count, "số món rơi");
            for (int q = 0; q < 5; q++) Assert.IsTrue(g.Drops.Any(d => d.Item != null && d.Item.Q == q), $"thiếu phẩm chất {q}");
            foreach (int t in new[] { 3, 7 })
            {
                Assert.IsTrue(g.Drops.Any(d => d.Item != null && d.Item.Slot == "weapon" && Items.LookTier(d.Item.Lvl) == t), $"thiếu vũ khí bậc {t}");
                Assert.IsTrue(g.Drops.Any(d => d.Item != null && d.Item.Slot == "armor" && Items.LookTier(d.Item.Lvl) == t), $"thiếu áo bậc {t}");
                Assert.IsTrue(g.Drops.Any(d => d.Item != null && d.Item.Slot == "pants" && Items.LookTier(d.Item.Lvl) == t), $"thiếu quần bậc {t}");
            }
            Assert.IsTrue(g.Drops.Any(d => d.Money > 0) && g.Drops.Any(d => d.LsK > 0) && g.Drops.Any(d => d.LsT > 0) && g.Drops.Any(d => d.HpPot > 0) && g.Drops.Any(d => d.MpPot > 0), "thiếu tiền, linh thạch hoặc thuốc");
            foreach (var d in g.Drops) Assert.IsTrue(JsMath.Hypot(d.X - g.Player.X, d.Y - g.Player.Y) > 0.75, "món rơi nằm trong tầm tự nhặt");
            Assert.AreEqual(g2.Rng.Next(), g.Rng.Next(), "lệnh thử làm lệch RNG của trận đấu");
        }
    }
}
