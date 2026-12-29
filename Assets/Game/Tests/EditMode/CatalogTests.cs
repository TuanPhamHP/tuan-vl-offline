// Port của test/catalog.ts: trang bị giai đoạn B1 (schema catalog, 15 bậc, khóa chỉ số, hàm kiểm dữ liệu).
// Catalog thật còn trống; catalog mẫu dưới đây chỉ có trong test. Catalog mẫu dựng bằng JObject vì các ca sai cần sai kiểu.
using System;
using System.Collections.Generic;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using Cat = LacKiem.Sim.Catalog;

namespace LacKiem.Tests
{
    public class CatalogTests
    {
        static JObject Piece(string slot, params (string, double)[] bs)
        {
            var baseStats = new JArray(); foreach (var (k, v) in bs) baseStats.Add(new JObject { ["k"] = k, ["v"] = v });
            return new JObject
            {
                ["id"] = "mau_" + slot, ["name"] = "Mẫu " + slot, ["slot"] = slot, ["equipmentTier"] = 3, ["requiredLevel"] = 25, ["equipmentScope"] = "universal", ["branch"] = null, ["set"] = "bo_mau",
                ["weaponType"] = null, ["baseStats"] = baseStats, ["affixPool"] = null, ["effects"] = new JArray(),
                ["desc"] = "Lời dẫn mẫu của ô " + slot + ", chỉ có trong test.", ["art"] = slot == "weapon" ? JValue.CreateNull() : new JValue("mau_" + slot), ["isActive"] = true,
            };
        }
        static JObject Sample()
        {
            var items = new JObject
            {
                ["mau_weapon"] = Piece("weapon", ("atk", 60)), ["mau_helm"] = Piece("helm", ("def", 20), ("hp", 40)), ["mau_armor"] = Piece("armor", ("def", 30), ("hp", 60)),
                ["mau_boots"] = Piece("boots", ("def", 15)), ["mau_pendant"] = Piece("pendant", ("hp", 90)), ["mau_ring"] = Piece("ring", ("atk", 20)),
            };
            var rest = JObject.Parse(@"{
              kiem_le: { id: 'kiem_le', name: 'Kiếm lẻ', slot: 'weapon', equipmentTier: 6, requiredLevel: 55, requiredAttr: { coluc: 120 }, equipmentScope: 'universal', branch: null, set: null, weaponType: 'sword', baseStats: [{ k: 'atk', v: 160 }], affixPool: null, effects: ['chi_mang'], desc: 'Kiếm lẻ mẫu, rèn xong thì thợ quên mất mình rèn cho ai.', art: 'kiem_le', isActive: true },
              nhan_le: { id: 'nhan_le', name: 'Nhẫn lẻ', slot: 'ring', equipmentTier: 11, requiredLevel: 101, equipmentScope: 'universal', branch: null, set: null, weaponType: null, baseStats: [], affixPool: 'be_nhan', effects: [], desc: 'Nhẫn lẻ mẫu, đeo vào thấy mình giàu hơn một chút.', art: 'nhan_le', isActive: true }
            }");
            foreach (var p in rest.Properties()) items[p.Name] = p.Value;
            var o = JObject.Parse(@"{
              sets: { bo_mau: { id: 'bo_mau', name: 'Bộ mẫu', equipmentScope: 'universal', branch: null, bonusRules: [{ pieces: 2, effects: ['sinh_luc'] }, { pieces: 4, effects: ['chi_mang', 'sinh_luc'] }, { pieces: 6, effects: ['cong_luc'] }], isActive: true } },
              effects: {
                chi_mang: { id: 'chi_mang', kind: 'stat', mods: [{ k: 'crit', v: 0.03 }] }, sinh_luc: { id: 'sinh_luc', kind: 'stat', mods: [{ k: 'hpP', v: 0.05 }, { k: 'thechat', v: 10 }] },
                cong_luc: { id: 'cong_luc', kind: 'stat', mods: [{ k: 'atk', v: 25 }, { k: 'atkP', v: 0.04 }] }
              },
              pools: { be_nhan: { atkP: 3, crit: 1, xpP: 1, goldP: 0 } }
            }");
            return new JObject { ["items"] = items, ["sets"] = o["sets"], ["effects"] = o["effects"], ["pools"] = o["pools"] };
        }

        [Test]
        public void CatalogThatVaMau()
        {
            /* ---------- Catalog thật: hợp lệ và còn trống tới B7 ---------- */
            var errs = Cat.CheckCatalog(Equipment.CATALOG);
            Assert.AreEqual(0, errs.Count, "catalog thật có lỗi: " + string.Join("; ", errs));
            Assert.IsTrue(Equipment.CATALOG.Items.Count == 0 && Equipment.CATALOG.Sets.Count == 0 && Equipment.CATALOG.Effects.Count == 0 && Equipment.CATALOG.Pools.Count == 0, "catalog thật đã có dữ liệu (chỉ nhập ở B7 sau khi duyệt)");
            /* ---------- Catalog mẫu hợp lệ: một bộ 6 vị trí, một vũ khí lẻ, một nhẫn có bể dòng ---------- */
            var e2 = Cat.CheckCatalog(Sample());
            Assert.AreEqual(0, e2.Count, "catalog mẫu hợp lệ mà bị báo lỗi: " + string.Join("; ", e2));
        }

        /* ---------- Mỗi ca sai phải bị bắt, đúng lỗi ---------- */
        static JObject R(JObject c, int i) => (JObject)c["sets"]["bo_mau"]["bonusRules"][i];
        static JObject P(JObject c) => (JObject)c["pools"]["be_nhan"];
        static JObject K(JObject c) => (JObject)c["items"]["kiem_le"];
        static JObject W(JObject c) => (JObject)c["items"]["mau_weapon"];
        static JObject It(JObject c, string id) => (JObject)c["items"][id];
        static readonly List<string> fails = new List<string>();
        static void Bad(string label, Action<JObject> mutate, string expect)
        {
            var c = Sample(); mutate(c);
            var errs = Cat.CheckCatalog(c);
            if (!errs.Any(x => x.Contains(expect))) fails.Add($"{label}: mong lỗi chứa \"{expect}\", có {Newtonsoft.Json.JsonConvert.SerializeObject(errs)}");
        }

        [Test]
        public void CacCaSai()
        {
            fails.Clear();
            // Thiếu trường
            Bad("thiếu name", c => K(c).Remove("name"), "thiếu trường name");
            Bad("thiếu desc", c => K(c).Remove("desc"), "thiếu trường desc");
            Bad("thiếu art", c => K(c).Remove("art"), "thiếu trường art");
            Bad("thiếu isActive của bộ", c => ((JObject)c["sets"]["bo_mau"]).Remove("isActive"), "thiếu trường isActive");
            Bad("thiếu mods", c => ((JObject)c["effects"]["chi_mang"]).Remove("mods"), "thiếu trường mods");
            // Thừa trường: các trường chưa được duyệt bị từ chối (D2, D10, D4)
            foreach (var f in new[] { "code", "equipmentType", "rebirthTier", "quality", "rarity", "sect" })
                Bad("thừa " + f, c => K(c)[f] = 1, "thừa trường " + f);
            Bad("thừa trường ở bộ", c => c["sets"]["bo_mau"]["code"] = "x", "thừa trường code");
            Bad("pieceCount đã bỏ (B1-1)", c => c["sets"]["bo_mau"]["pieceCount"] = 6, "thừa trường pieceCount");
            Bad("thưởng không có id (B1-2)", c => R(c, 0)["id"] = "bo_mau_2", "thừa trường id");
            Bad("thưởng không trỏ ngược về bộ (B1-2)", c => R(c, 0)["set"] = "bo_mau", "thừa trường set");
            Bad("thừa bảng bonuses", c => c["bonuses"] = new JObject(), "thừa bảng bonuses");
            Bad("thừa trường trong dòng chỉ số", c => K(c)["baseStats"][0] = JObject.Parse("{ k: 'atk', v: 1, unit: 'flat' }"), "thừa trường unit");
            // Sai kiểu
            Bad("requiredLevel là chuỗi", c => K(c)["requiredLevel"] = "55", "phải là số nguyên");
            Bad("equipmentTier lẻ", c => K(c)["equipmentTier"] = 2.5, "phải là số nguyên 1 đến 15");
            Bad("isActive là chuỗi", c => K(c)["isActive"] = "yes", "isActive phải là true hoặc false");
            Bad("baseStats không phải danh sách", c => K(c)["baseStats"] = JObject.Parse("{ k: 'atk', v: 1 }"), "baseStats: không phải danh sách");
            Bad("trị số NaN", c => c["effects"]["chi_mang"]["mods"][0]["v"] = null, "phải là số khác 0");
            Bad("trị số 0", c => K(c)["baseStats"][0]["v"] = 0, "phải là số khác 0");
            Bad("pieces lẻ", c => R(c, 0)["pieces"] = 2.5, "pieces 2.5");
            Bad("thiếu pieces", c => R(c, 0).Remove("pieces"), "thiếu trường pieces");
            Bad("bonusRules không phải danh sách", c => c["sets"]["bo_mau"]["bonusRules"] = JObject.Parse("{ pieces: 2, effects: ['sinh_luc'] }"), "bonusRules: không phải danh sách");
            Bad("thưởng không phải object", c => c["sets"]["bo_mau"]["bonusRules"][0] = "bo_mau_2", "bonusRules[0]: không phải object");
            Bad("effects không phải danh sách", c => K(c)["effects"] = "chi_mang", "effects: không phải danh sách");
            Bad("lời dẫn rỗng", c => K(c)["desc"] = "  ", "desc (lời dẫn) phải là chuỗi khác rỗng");
            Bad("lời dẫn không phải chuỗi", c => K(c)["desc"] = 12, "desc (lời dẫn) phải là chuỗi khác rỗng");
            Bad("lời dẫn quá 120 ký tự", c => K(c)["desc"] = string.Concat(Enumerable.Repeat("Gỉ ", 41)), "tối đa 120");
            Bad("art sai dạng", c => K(c)["art"] = "Kiếm Lẻ.webp", "phải là id tranh");
            Bad("art trống ở món không phải vũ khí của bộ", c => It(c, "mau_ring")["art"] = null, "phải là id tranh");
            Bad("vũ khí của bộ có tranh riêng", c => W(c)["art"] = "mau_weapon", "vũ khí của bộ phải có art = null");
            Bad("ngưỡng tiềm năng âm", c => K(c)["requiredAttr"] = JObject.Parse("{ coluc: -5 }"), "phải là số nguyên dương");
            // Sai khóa
            Bad("ô lạ", c => K(c)["slot"] = "belt", "ô \"belt\" không hợp lệ");
            Bad("loại vũ khí lạ", c => K(c)["weaponType"] = "lance", "cần weaponType có trong WEAPON_TYPES");
            Bad("baseStats dùng khóa dòng thuộc tính", c => K(c)["baseStats"] = JArray.Parse("[{ k: 'crit', v: 0.1 }]"), "khóa \"crit\" không được dùng ở đây");
            Bad("hiệu ứng dùng khóa chưa hỗ trợ cdr", c => c["effects"]["chi_mang"]["mods"] = JArray.Parse("[{ k: 'cdr', v: 0.1 }]"), "khóa \"cdr\" không được dùng ở đây");
            Bad("hiệu ứng dùng khóa chưa hỗ trợ ccRes", c => c["effects"]["chi_mang"]["mods"] = JArray.Parse("[{ k: 'ccRes', v: 0.1 }]"), "khóa \"ccRes\" không được dùng ở đây");
            Bad("hiệu ứng dùng khóa chưa hỗ trợ healIn", c => c["effects"]["chi_mang"]["mods"] = JArray.Parse("[{ k: 'healIn', v: 0.1 }]"), "khóa \"healIn\" không được dùng ở đây");
            Bad("tiềm năng lạ", c => K(c)["requiredAttr"] = JObject.Parse("{ str: 10 }"), "str không phải tiềm năng");
            Bad("bể dòng có dòng lạ", c => P(c)["xyz"] = 1, "\"xyz\" không phải dòng thuộc tính");
            Bad("bể dòng có khóa ngoài STAT_KEYS", c => P(c)["cdr"] = 1, "\"cdr\" không phải dòng thuộc tính");
            Bad("bể dòng có khóa chỉ số gốc", c => P(c)["atk"] = 1, "\"atk\" không phải dòng thuộc tính");
            Bad("dòng không dùng được ở ô", c => P(c)["speed"] = 1, "dòng speed trong bể be_nhan không dùng được ở ô ring");
            Bad("trọng số âm", c => P(c)["crit"] = -1, "trọng số -1 phải là số không âm");
            Bad("trọng số không phải số", c => P(c)["crit"] = "2", "trọng số \"2\" phải là số không âm");
            Bad("trọng số NaN", c => P(c)["crit"] = null, "trọng số null phải là số không âm");
            Bad("mọi trọng số bằng 0", c => c["pools"]["be_nhan"] = JObject.Parse("{ atkP: 0, crit: 0 }"), "cần ít nhất một trọng số dương");
            Bad("bể rỗng", c => c["pools"]["be_nhan"] = new JObject(), "bể rỗng");
            Bad("bể kiểu cũ (danh sách)", c => c["pools"]["be_nhan"] = JArray.Parse("['atkP', 'crit']"), "không phải object dòng thuộc tính đến trọng số");
            Bad("kind skill_modifier ở B", c => c["effects"]["chi_mang"]["kind"] = "skill_modifier", "chưa được hỗ trợ ở giai đoạn B");
            Bad("khóa chỉ số lặp", c => K(c)["baseStats"] = JArray.Parse("[{ k: 'atk', v: 1 }, { k: 'atk', v: 2 }]"), "khóa atk lặp lại");
            // Sai tham chiếu và sai luật
            Bad("id khác khóa", c => K(c)["id"] = "kiem_khac", "khác khóa kiem_le");
            Bad("cấp ngoài bậc", c => K(c)["requiredLevel"] = 61, "requiredLevel 61 không thuộc bậc T6");
            Bad("bậc 16", c => K(c)["equipmentTier"] = 16, "phải là số nguyên 1 đến 15");
            Bad("đồ nhánh ở B", c => { K(c)["equipmentScope"] = "branch_only"; K(c)["branch"] = "nhanh_x"; }, "đồ nhánh chưa có ở giai đoạn B");
            Bad("universal có nhánh", c => K(c)["branch"] = "nhanh_x", "branch = null");
            Bad("vũ khí ngoài bộ thiếu loại", c => K(c)["weaponType"] = null, "vũ khí ngoài bộ cần weaponType");
            Bad("vũ khí của bộ có loại cố định", c => W(c)["weaponType"] = "sword", "vũ khí của bộ nhận loại lúc sinh món");
            Bad("món không phải vũ khí có loại", c => It(c, "nhan_le")["weaponType"] = "sword", "không phải vũ khí");
            Bad("món trỏ tới bộ không có", c => K(c)["set"] = "bo_khong_co", "bộ \"bo_khong_co\" không có trong sets");
            Bad("hiệu ứng không có", c => K(c)["effects"] = JArray.Parse("['khong_co']"), "\"khong_co\" không có trong effects");
            Bad("bể dòng không có", c => It(c, "nhan_le")["affixPool"] = "be_khong_co", "bể dòng \"be_khong_co\" không có trong pools");
            Bad("bộ thiếu một vị trí", c => ((JObject)c["items"]).Remove("mau_boots"), "có 5 món, cần đúng 6");
            Bad("bộ hai nhẫn", c => It(c, "mau_boots")["slot"] = "ring", "ô ring có 2 món");
            // Ô quần (19/12/2026) chưa thuộc bộ: bộ vẫn đúng sáu vị trí, quần chỉ là món lẻ
            Bad("quần thay giày trong bộ", c => It(c, "mau_boots")["slot"] = "pants", "ô pants chưa thuộc bộ đồ");
            Bad("bộ bảy món có quần", c => { var p = (JObject)It(c, "mau_boots").DeepClone(); p["id"] = "mau_pants"; p["slot"] = "pants"; p["art"] = "mau_pants"; ((JObject)c["items"])["mau_pants"] = p; }, "có 7 món, cần đúng 6");
            Bad("mốc 7 món", c => R(c, 1)["pieces"] = 7, "pieces 7");
            Bad("mốc 1 món", c => R(c, 0)["pieces"] = 1, "pieces 1");
            Bad("hai thưởng cùng mốc", c => R(c, 1)["pieces"] = 2, "hai thưởng cùng mốc 2 món");
            Bad("thưởng không có hiệu ứng", c => R(c, 0)["effects"] = new JArray(), "danh sách rỗng");
            Bad("thưởng trỏ tới hiệu ứng không có", c => R(c, 2)["effects"] = JArray.Parse("['khong_co']"), "\"khong_co\" không có trong effects");
            Bad("thưởng lặp hiệu ứng", c => R(c, 1)["effects"] = JArray.Parse("['chi_mang', 'chi_mang']"), "chi_mang lặp lại");
            Bad("bộ đang dùng có món không dùng", c => It(c, "mau_ring")["isActive"] = false, "bộ đang dùng nhưng món mau_ring không dùng");
            Bad("bảng không phải object", c => c["items"] = new JArray(), "items: không phải bảng");
            Assert.IsEmpty(fails, string.Join("\n", fails));
        }

        [Test]
        public void MuoiLamBac()
        {
            /* ---------- 15 bậc: liền nhau từ 1 tới 125, mốc đúng như chốt ---------- */
            var T = Equipment.EQUIP_TIERS;
            Assert.IsTrue(T.Length == 15 && T[0].Min == 1 && T[14].Max == 125, "bảng bậc không phủ 1 đến 125");
            for (int i = 0; i < T.Length; i++) { Assert.IsTrue(T[i].Tier == i + 1 && T[i].Min <= T[i].Max, $"bậc {i + 1} sai"); if (i > 0) Assert.AreEqual(T[i - 1].Max + 1, T[i].Min, $"bậc {T[i].Tier} không nối liền bậc trước"); }
            var at = new (double, double?)[] { (1, 1), (10, 1), (11, 2), (20, 2), (60, 6), (61, 7), (100, 10), (101, 11), (105, 11), (106, 12), (120, 14), (121, 15), (125, 15), (0, null), (126, null), (-5, null), (10.5, null), (double.NaN, null), (double.PositiveInfinity, null) };
            foreach (var (lv, t) in at) Assert.AreEqual(t, Equipment.EquipmentTierOf(lv), $"cấp {Js.Num(lv)}");
        }

        [Test]
        public void KhoaChiSo()
        {
            /* ---------- Khóa chỉ số: đúng tập D7, đơn vị khớp AFFIX, cách cộng khớp đường tính thật của calcStats ---------- */
            var affixKeys = Items.AFFIX.Keys();
            var keys = Equipment.STAT_KEYS.Keys();
            Assert.AreEqual(string.Join(",", new[] { "atk", "def", "hp" }.Concat(affixKeys).OrderBy(x => x, StringComparer.Ordinal)), string.Join(",", keys.OrderBy(x => x, StringComparer.Ordinal)), "tập khóa chỉ số khác D7");
            foreach (var k in new[] { "cdr", "ccRes", "healIn", "dotP", "dotRed", "eleRes" }) Assert.IsFalse(Equipment.STAT_KEYS.Has(k), $"khóa {k} chưa được duyệt mà có trong STAT_KEYS");
            Assert.AreEqual("atk,def,hp", string.Join(",", Equipment.BASE_STAT_KEYS), "khóa chỉ số gốc khác atk, def, hp");
            foreach (var k in affixKeys) Assert.AreEqual(Items.AFFIX[k].Pct, Equipment.STAT_KEYS[k].Unit == "percent", $"đơn vị của {k} khác cờ pct trong AFFIX");
            // Linh Thức, Thân Ảnh (29/12/2026) chỉ có điểm tự phân, không có dòng đồ
            foreach (var k in Attrs.ATTR_IDS) if (Items.AFFIX.Has(k)) Assert.AreEqual("attr", Equipment.STAT_KEYS[k].Add, $"tiềm năng {k} không theo đường cộng attr");
            // Mỗi khóa đổi đúng chỉ số mà metadata nói: món có đúng một khóa đó, so với nhân vật không mặc gì
            var WATCH = new Dictionary<string, Func<Stats, double>>
            {
                ["atk"] = s => s.Patk, ["def"] = s => s.Pdef, ["hp"] = s => s.HpMax, ["atkP"] = s => s.Patk, ["hpP"] = s => s.HpMax, ["defP"] = s => s.Pdef, ["crit"] = s => s.Crit, ["haste"] = s => s.Haste, ["speed"] = s => s.Speed,
                ["critD"] = s => s.CritD, ["leech"] = s => s.Leech, ["xpP"] = s => s.XpP, ["goldP"] = s => s.GoldP, ["mpRegen"] = s => s.MpRegen,
                ["coluc"] = s => s.Patk, ["noinang"] = s => s.Matk, ["thechat"] = s => s.HpMax, ["khihai"] = s => s.MpMax, ["phanxa"] = s => s.DodgeR, ["cambien"] = s => s.AccR, ["ychi"] = s => s.CcRes, ["mayman"] = s => s.Drop,
            };
            var ch = Chars.SimChar("Khóa", BotConfig.DefaultBot()); ch.Sect = "thieulam"; ch.Lvl = 40;
            // Có điểm vào mọi tiềm năng để phần trăm cộng không bị làm tròn xuống mất (chỉ số JX2 làm tròn xuống)
            foreach (var a in Attrs.ATTR_IDS) ch.Attr[a] = 200;
            Item blank() => new Item { Id = 1, Slot = "ring", Lvl = 40, Q = 0, Name = "Thử", Atk = 0, Def = 0, Hp = 0, Affix = new List<Affix>(), Plus = 0, Dur = 100, DurMax = 100 };
            var s0 = Chars.CalcStats(ch, new JsMap<Item>());
            foreach (var k in keys)
            {
                var it = blank();
                if (Equipment.STAT_KEYS[k].Add == "base") { if (k == "atk") it.Atk = 50; else if (k == "def") it.Def = 50; else it.Hp = 50; }
                else it.Affix.Add(new Affix { K = k, V = Equipment.STAT_KEYS[k].Unit == "percent" ? 0.1 : 20 });
                var s1 = Chars.CalcStats(ch, new JsMap<Item> { ["ring"] = it }); var f = WATCH[k];
                Assert.IsTrue(f(s1) > f(s0), $"khóa {k} ({Equipment.STAT_KEYS[k].Add}) không làm tăng chỉ số");
            }
        }
    }
}
