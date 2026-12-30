// Port của test/save.ts: migrate save bản 1 lên bản hiện tại, bản 7 lên bản 8, dữ liệu dị dạng, hai bản lưu chuẩn.
// Phần chạy thử 10 phút game với auto cần Game, Bot: để trong #if GAME_READY, bỏ Ignore khi ghép.
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Save;
using LacKiem.Sim;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using Char = LacKiem.Sim.Char;

namespace LacKiem.Tests
{
    public class SaveTests
    {
        /// <summary>Giờ máy giả lập truyền cho Parse (thay Date.now())</summary>
        const double NOW = 1767229200000;

        const string V1 = @"{
          v: 1, name: 'Cũ', sect: 'thieulam', lvl: 30, xp: 120, gold: 12345, iron: 40,
          attr: { sm: 60, nc: 4, gc: 50, ds: 4, tp: 4 }, attrPts: 3, skills: { tl1: 5, tl2: 3 }, skillPts: 1,
          equip: { weapon: { id: 1, slot: 'weapon', lvl: 28, q: 2, name: 'Huyền Thiết Côn', atk: 90, def: 0, hp: 0, affix: [{ k: 'sm', v: 12 }, { k: 'crit', v: 0.03 }], plus: 5 } },
          bag: [{ id: 2, slot: 'ring', lvl: 25, q: 1, name: 'Nhẫn', atk: 20, def: 0, hp: 0, affix: [{ k: 'tp', v: 6 }], plus: 0 }],
          hpPot: 20, mpPot: 10, map: 'hacphong', x: 20, y: 30, nextId: 3,
          quest: { idx: 5, on: true, n: 3 }, bounty: { on: false, map: '', mob: '', need: 0, n: 0, done: 4 }, bossAt: {},
          stat: { kills: 900, deaths: 2, time: 3600, bosses: 3, botTime: 3000 }, bot: { area: 'quest' }, botOn: true, seen: 0, clock: 3600
        }";

        static string V1Raw() => JObject.Parse(V1).ToString(Formatting.None);

        [Test]
        public void V1LenBanHienTai()
        {
            var c = SaveFile.Parse(V1Raw(), NOW);
            Assert.IsTrue(c != null, "parse trả về null");
            var js = SaveFile.Serialize(c);
            Assert.AreEqual(Chars.SAVE_V, c.V, "v");
            Assert.AreEqual(12345, c.Money, "tiền, mong 12345 Đồng");
            Assert.IsFalse(js.Contains("\"gold\""), "còn trường gold");
            Assert.IsTrue(c.Attr.Values().All(v => v == 0), "tiềm năng chưa về 0");
            Assert.AreEqual(Chars.TotalPotential(30, 0), c.AttrPts, "điểm tiềm năng");
            // Bản 19 xóa toàn bộ đồ cũ (dòng thuộc tính kiểu JX2): các bước đổi đồ ở bản 2 và 8 vẫn chạy qua mà không lỗi
            Assert.IsTrue(c.Equip.Count == 0 && c.Bag.Count == 0 && c.Box.Count == 0, "bản 19 phải xóa đồ cũ");
            Assert.IsTrue(c.LsK == 0 && c.Rebirth == 0 && c.Mats != null, "thiếu linh thạch, trùng sinh, vật phẩm");
            Assert.IsTrue(c.Bot != null && c.Bot.PickQ == 0 && c.Bot.AutoEquip, "chưa bù cấu hình auto");
            Assert.IsTrue(c.Gender == "nam" && c.HairStyle == 0 && Regex.IsMatch(c.HairColor, "^#[0-9a-f]{6}$"), $"ngoại hình {c.Gender} {c.HairStyle} {c.HairColor}");
            Assert.AreEqual("cao", c.Species, "loài, mong cáo");
            Assert.IsTrue(!js.Contains("\"hpPot\"") && c.Pots["hp"][2] == 20 && c.Pots["mp"][2] == 10, "thuốc, mong 20 và 10 bình phẩm Hiếm (cấp 30)");
            // idx 5 của bản 1 thành 6 vì chèn hồi bái sư; bản 6: sáu hồi đầu đã trả, hồi q6 (hạ Lang Vương, đã đủ số) xong mọi bước, chờ trả
            Assert.AreEqual("q1,q1b,q2,q2b,q3,q3b,q4,q4b,q5,q5b", string.Join(",", c.Qdone), "nhiệm vụ đã trả");
            Assert.IsTrue(c.Quests["q6"] != null && c.Quests["q6"].Step == 2 && !js.Contains("\"quest\""), "nhiệm vụ đang làm");
            Assert.AreEqual(NOW, c.Epoch, "đồng hồ giờ thật lấy từ tham số");
        }

        [Test]
        public void V1ChayThuVoiAuto()
        {
            var c = SaveFile.Parse(V1Raw(), NOW);
            // Chạy thử 10 phút game với auto
            var g = new Game(c, 7); var b = new LacKiem.Bot.Bot(g); b.Start();
            for (int i = 0; i < 12000; i++) { g.Tick(0.05); b.Tick(0.05); foreach (var e in g.Events) b.OnEvent(e); g.Events.Clear(); }
            Assert.IsTrue(c.Attr.Values().Any(v => v > 0), "auto chưa cộng lại tiềm năng");
            Assert.IsTrue(c.Stat.Kills > 900, "chạy thử không hạ được quái nào");
        }

        /* ---------- Bản 7 lên bản 8: loại vũ khí đọc từ tên món (docs/thiet-ke/trang-bi.md mục 12) ---------- */
        static Item Wpn(double id, string name, string weaponType = null) => new Item
        {
            Id = id, Slot = "weapon", Lvl = 30, Q = 2, Name = name, Atk = 90, Def = 0, Hp = 0, Affix = new List<Affix> { new Affix { K = "crit", V = 0.02 } }, Plus = 3, Dur = 80, DurMax = 120, WeaponType = weaponType,
        };
        static Item WithSlot(Item it, string slot) { it.Slot = slot; return it; }
        static Char V7(string sect, Item weapon, List<Item> bag)
        {
            var o = Chars.SimChar("Bản 7", BotConfig.DefaultBot()); o.V = 7; o.Sect = sect; o.Lvl = 30;
            o.Equip = new JsMap<Item> { ["weapon"] = weapon, ["ring"] = WithSlot(Wpn(99, "Hàn Tinh Nhẫn"), "ring") }; o.Bag = bag; return o;
        }
        /// <summary>JSON của món đồ, bỏ weaponType; null giữ là "null"</summary>
        static string Strip(Item it)
        {
            if (it == null) return "null";
            var o = JObject.Parse(Json.Stringify(it)); o.Remove("weaponType"); return o.ToString(Formatting.None);
        }
        static string StripTok(JToken t) => t is JObject ? Strip(Json.FromTree<Item>(t)) : t == null || t.Type == JTokenType.Null ? "null" : t.ToString(Formatting.None);

        [Test]
        public void V7LenV8()
        {
            var old7 = V7("vodang", Wpn(1, "U Minh Kiếm"), new List<Item> {
                Wpn(2, "Thô Đoản Côn"), Wpn(3, "Huyền Thiết Côn"), Wpn(4, "Thanh Phong Phất trần"), Wpn(5, "Thô Nỏ"), Wpn(6, "Hàn Tinh Cổ đao"),
                Wpn(7, "thanh phong kiếm"), Wpn(8, "Gậy Lạ"), Wpn(9, "Thô Côn", "claw"), WithSlot(Wpn(10, "Thô Khăn"), "helm"),
            });
            var raw7 = SaveFile.Serialize(old7); var m = SaveFile.Parse(raw7, NOW);
            Assert.IsTrue(m != null, "parse bản 7 trả về null");
            // Bước bản 8 gán loại vũ khí vẫn chạy qua, rồi bản 19 xóa toàn bộ đồ cũ (dòng thuộc tính kiểu JX2)
            Assert.AreEqual(Chars.SAVE_V, m.V, "bản 7 lên, mong bản hiện tại");
            Assert.IsTrue(m.Equip.Count == 0 && m.Bag.Count == 0, "bản 19 phải xóa đồ cũ");
            // Nạp lại bản 8 không đổi gì
            var again = SaveFile.Parse(SaveFile.Serialize(m), NOW);
            Assert.AreEqual(SaveFile.Serialize(m), SaveFile.Serialize(again), "nạp lại save bản 8 làm đổi dữ liệu");
            // Tên lạ ở Tân Thủ cũng để trống loại
            var tt = SaveFile.Parse(SaveFile.Serialize(V7("tanthu", Wpn(1, "Gậy Lạ"), new List<Item>())), NOW);
            Assert.IsTrue(tt != null && tt.Equip.Count == 0, "save Tân Thủ có vũ khí lạ vẫn nạp được");
        }

        /* ---------- Bản 7 dị dạng: migrate không được làm hỏng cả save ---------- */
        // parse trả null thì màn đầu coi ô lưu là trống và có thể ghi đè, nên mọi ca dưới đây phải nạp được và giữ đủ món
        static JObject WpnTok(double id, string name, string weaponType = null) => JObject.Parse(Json.Stringify(Wpn(id, name, weaponType)));
        static JObject RingTok(double id) { var o = WpnTok(id, "Thô Nhẫn"); o["slot"] = "ring"; return o; }
        static List<JToken> ListOf(JObject c)
        {
            var r = new List<JToken>();
            var eq = c["equip"]; if (eq is JObject eo) foreach (var p in eo.Properties()) r.Add(p.Value);
            if (c["bag"] is JArray a) r.AddRange(a);
            return r;
        }
        static void Odd(string label, string sect, JToken equip, JToken bag, Dictionary<double, string> want)
        {
            var o = JObject.Parse(SaveFile.Serialize(Chars.SimChar("Dị dạng", BotConfig.DefaultBot())));
            o["v"] = 7; o["sect"] = sect;
            if (equip == null) o.Remove("equip"); else o["equip"] = equip;
            if (bag == null) o.Remove("bag"); else o["bag"] = bag;
            var raw = o.ToString(Formatting.None); var r = SaveFile.Parse(raw, NOW);
            Assert.IsTrue(r != null, $"{label}: parse trả null");
            // Dữ liệu dị dạng phải đi qua bước bản 8 mà không lỗi; bản 19 xóa toàn bộ đồ cũ
            Assert.AreEqual(Chars.SAVE_V, r.V, $"{label}: v, mong bản hiện tại");
            Assert.IsTrue(r.Equip.Count == 0 && r.Bag.Count == 0, $"{label}: bản 19 phải xóa đồ cũ");
            Assert.AreEqual(SaveFile.Serialize(r), SaveFile.Serialize(SaveFile.Parse(SaveFile.Serialize(r), NOW)), $"{label}: nạp lại bản 8 làm đổi dữ liệu");
        }

        [Test]
        public void V7DiDang()
        {
            var w1 = WpnTok(1, "x"); w1.Remove("name");
            Odd("vũ khí không có name", "vodang", new JObject { ["weapon"] = w1, ["ring"] = RingTok(2) }, new JArray(), new Dictionary<double, string> { [1] = null, [2] = null });
            var w3 = WpnTok(3, "x"); w3["name"] = JValue.CreateNull();
            Odd("name = null", "vodang", new JObject(), new JArray(w3), new Dictionary<double, string> { [3] = null });
            var w4 = WpnTok(4, "x"); w4["name"] = 123;
            Odd("name là số", "vodang", new JObject(), new JArray(w4), new Dictionary<double, string> { [4] = null });
            Odd("phái lạ, tên lạ", "caibang", new JObject { ["weapon"] = WpnTok(5, "Gậy Lạ") }, new JArray(), new Dictionary<double, string> { [5] = null });
            Odd("phái lạ, tên đúng", "caibang", new JObject(), new JArray(WpnTok(6, "Thô Kiếm")), new Dictionary<double, string> { [6] = "sword" });
            Odd("tên lạ Gậy Lạ", "thieulam", new JObject(), new JArray(WpnTok(7, "Gậy Lạ")), new Dictionary<double, string> { [7] = null });
            Odd("đã có loại", "caibang", new JObject(), new JArray(WpnTok(8, "Gậy Lạ", "claw"), WpnTok(9, "Thô Côn", "sword")), new Dictionary<double, string> { [8] = "claw", [9] = "sword" });
            Odd("null trong túi, ô trang bị rỗng", "vodang", new JObject { ["weapon"] = JValue.CreateNull(), ["ring"] = RingTok(10) }, new JArray(JValue.CreateNull(), WpnTok(11, "Thô Côn")), new Dictionary<double, string> { [10] = null, [11] = "staff" });
            Odd("thiếu equip và bag", "vodang", null, null, new Dictionary<double, string>());
            Odd("bag không phải mảng", "vodang", new JObject(), new JObject { ["x"] = WpnTok(12, "Thô Kiếm") }, new Dictionary<double, string>());
        }

        [Test]
        public void HaiBanLuuChuan()
        {
            // Hai bản lưu chuẩn của scripts/bench.mjs vẫn nạp được; đồ cũ bị xóa ở bản 19
            foreach (var f in new[] { "s2.json", "s3.json" })
            {
                var fx = SaveFile.Parse(TestUtil.Fixture(f), NOW);
                Assert.IsTrue(fx != null && fx.V == Chars.SAVE_V && fx.Equip.Count == 0 && fx.Bag.Count == 0, $"{f}: nạp lỗi hoặc còn đồ cũ");
                Assert.IsTrue(fx.Hotbar?.Sets != null && fx.Hotbar.Sets.Count == Chars.BAR_SETS && fx.Hotbar.Sets.All(l => l.Count == Chars.BAR_SLOTS), $"{f}: thiếu bộ chiêu sau migrate bản 11");
            }
        }

        /// <summary>
        /// Ô quần (19/12/2026) không đổi cấu trúc Char: `equip` là bảng theo tên ô, bản lưu cũ không có khóa `pants` vẫn nạp được với ô
        /// quần trống và SAVE_V giữ 12; nhân vật mặc quần ghi ra rồi nạp lại còn nguyên món đó.
        /// </summary>
        [Test]
        public void OQuanKhongDoiBanLuu()
        {
            Assert.AreEqual(34, Chars.SAVE_V, "bản 34 là nhân vật Nga Mi buff đi kèm (Char.NgaMi); bản 33 cho ô bộ chiêu giữ vật phẩm, trang bị, thú cưỡi và hàng ô giữ trang bị, thú cưỡi; bản 32 ghi cuốn và tầng Chân Võ đang tọa thiền (Char.MedOn, MedCv); bản 31 đặt thuốc nhanh vào ô 1, ô 2 của hàng ô; bản 30 là hàng ô phím tắt vật phẩm (Char.ItemBar); bản 29 là Phúc Lợi mục Tiêu Linh Thạch (Char.Tlt); bản 28 là thuốc JX2 (ba dòng năm cấp, Cửu Chuyển; Char.Pots, BoxPots); bản 27 là rương Thủ khố cất vật phẩm xếp chồng và bình thuốc (Char.BoxMats, BoxPots); bản 26 là Chân Võ Mật Tịch (Book.Cv, Char.LichLuyen); bản 25 là thể lực; bản 24 là Thương Hải Châu; bản 23 là hồ sơ giang hồ 100 bot; bản 22 là chỉ số gốc JX2 riêng của món; bản 13 là khung điểm, bản 14 là cây trồng, bản 15 là Thiếu Lâm chia nhánh, bản 16 là thú cưỡi, bản 17 là chiêu JX2 thay chiêu làm tay, bản 18 là rương Thủ khố, bản 19 xóa đồ cũ khi đổi sang dòng thuộc tính JX2, bản 20 là Mật Tịch JX2, bản 21 đếm lượt Tàng Kiếm trong ngày; ô quần không tăng SAVE_V");
            foreach (var f in new[] { "s2.json", "s3.json" })
            {
                StringAssert.DoesNotContain("\"pants\"", TestUtil.Fixture(f), $"{f}: bản lưu chuẩn phải là bản chưa có ô quần");
                var c = SaveFile.Parse(TestUtil.Fixture(f), NOW);
                Assert.IsNotNull(c, $"{f}: nạp lỗi"); Assert.IsNull(c.Equip["pants"], $"{f}: ô quần phải trống"); Assert.IsFalse(c.Equip.Has("pants"));
                var g = new Game(c, 5); double hp0 = g.Player.St.HpMax; Assert.IsTrue(hp0 > 0);
                var it = Items.MakeItem(new Rng(6), c.NextId++, c.Sect, c.Lvl, 4, "pants"); it.Plus = 3; it.Dur = it.DurMax - 5;
                if (Chars.BagFull(c)) c.Bag.RemoveAt(c.Bag.Count - 1);
                c.Bag.Add(it); g.Equip(it);
                Assert.AreSame(it, c.Equip["pants"]); Assert.IsTrue(g.Player.St.HpMax > hp0, $"{f}: mặc quần không tăng sinh lực");
                var js = SaveFile.Serialize(c); StringAssert.Contains("\"pants\":{", js);
                var d = SaveFile.Parse(js, NOW); var p = d?.Equip["pants"];
                Assert.IsNotNull(p, $"{f}: nạp lại mất quần");
                Assert.IsTrue(p.Slot == "pants" && p.Name == it.Name && p.Def == it.Def && p.Hp == it.Hp && p.Q == 4 && p.Plus == 3 && p.Dur == it.Dur && p.Affix.Count == it.Affix.Count && p.WeaponType == null, $"{f}: quần nạp lại khác món đã ghi");
                Assert.AreEqual(js, SaveFile.Serialize(d), $"{f}: ghi lại lần hai khác lần đầu");
                Assert.AreEqual(Chars.CalcStats(c).HpMax, Chars.CalcStats(d).HpMax, 1e-9, $"{f}: chỉ số sau khi nạp lại");
            }
        }

        [Test]
        public void DuLieuHongTraNull()
        {
            Assert.IsNull(SaveFile.Parse(null, NOW));
            Assert.IsNull(SaveFile.Parse("", NOW));
            Assert.IsNull(SaveFile.Parse("{không phải json", NOW));
            Assert.IsNull(SaveFile.Parse("null", NOW));
            Assert.IsNull(SaveFile.Parse("[1,2]", NOW));
            Assert.IsNull(SaveFile.Parse("{\"lvl\":\"5\",\"sect\":\"vodang\",\"v\":8}", NOW), "lvl không phải số");
            Assert.IsNull(SaveFile.Parse("{\"lvl\":5,\"sect\":\"vodang\",\"v\":" + Js.Num(Chars.SAVE_V + 1) + "}", NOW), "bản mới hơn SAVE_V");
        }

        /// <summary>Bản 21: save bản 20 chưa có daily.tk thì nạp lên với số lượt Tàng Kiếm hôm nay bằng 0; ghi ra có trường tk</summary>
        [Test]
        public void Ban21DemLuotTangKiem()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Daily.Tk = 4;
            var js = SaveFile.Serialize(c); StringAssert.Contains("\"tk\":4", js);
            var old = js.Replace("\"v\":" + Js.Num(Chars.SAVE_V) + ",", "\"v\":20,").Replace(",\"tk\":4", "");
            StringAssert.DoesNotContain("\"tk\"", old);
            var r = SaveFile.Parse(old, NOW);
            Assert.IsNotNull(r, "nạp bản 20"); Assert.AreEqual(Chars.SAVE_V, r.V); Assert.AreEqual(0, r.Daily.Tk, "bản 20 lên 21: chưa vào lượt nào");
            Assert.AreEqual(4, SaveFile.Parse(js, NOW).Daily.Tk, "bản 21 giữ số lượt");
        }

        /// <summary>
        /// Bản 27 lên 28 (thuốc JX2, chủ dự án chốt 29/12/2026): bình cũ giữ số bình, bậc 0 tới 4 thành cấp 1 tới 5 cùng dòng, bậc 5 của sinh lực
        /// và nội lực cộng vào Cửu Chuyển; thêm dòng cả hai rỗng; làm cả hành trang lẫn rương Thủ khố; số dị dạng về 0
        /// </summary>
        [Test]
        public void Ban28DoiBinhThuoc()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot());
            var j = JObject.Parse(Json.Stringify(c)); j["v"] = 27.0;
            j["pots"] = JObject.Parse("{\"hp\":[10,2,3,4,5,6],\"mp\":[1,0,0,0,7,8]}");
            j["boxPots"] = JObject.Parse("{\"hp\":[0,0,0,0,0,999],\"mp\":[5,-3,\"x\",0,0,1]}");
            var d = SaveFile.Parse(Json.Stringify(j), NOW);
            Assert.IsNotNull(d); Assert.AreEqual(Chars.SAVE_V, d.V, "bản 27 nâng lên bản mới nhất");
            CollectionAssert.AreEqual(new double[] { 10, 2, 3, 4, 5 }, d.Pots["hp"]);
            CollectionAssert.AreEqual(new double[] { 1, 0, 0, 0, 7 }, d.Pots["mp"]);
            CollectionAssert.AreEqual(new double[] { 0, 0, 0, 0, 0 }, d.Pots["hm"]);
            CollectionAssert.AreEqual(new double[] { 14 }, d.Pots["cc"], "bậc 5 của hai loại thành Cửu Chuyển");
            CollectionAssert.AreEqual(new double[] { 0, 0, 0, 0, 0 }, d.BoxPots["hp"]);
            CollectionAssert.AreEqual(new double[] { 5, 0, 0, 0, 0 }, d.BoxPots["mp"]);
            CollectionAssert.AreEqual(new double[] { 0, 0, 0, 0, 0 }, d.BoxPots["hm"]);
            CollectionAssert.AreEqual(new double[] { 1000 }, d.BoxPots["cc"], "rương: bậc 5 thành Cửu Chuyển");
            // Bản 28 thiếu dòng hay dòng dị dạng thì đủ bốn dòng, đủ cấp
            var k = JObject.Parse(Json.Stringify(d)); k["pots"] = JObject.Parse("{\"hp\":[1],\"cc\":\"y\"}");
            var e = SaveFile.Parse(Json.Stringify(k), NOW);
            CollectionAssert.AreEqual(new double[] { 1, 0, 0, 0, 0 }, e.Pots["hp"]); Assert.AreEqual(5, e.Pots["mp"].Count); Assert.AreEqual(1, e.Pots["cc"].Count);
        }

        [Test]
        public void GhiRaJsonGiongBanWeb()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot());
            var js = SaveFile.Serialize(c);
            StringAssert.StartsWith("{\"v\":" + Js.Num(Chars.SAVE_V) + ",\"name\":\"Thử\",\"sect\":\"tanthu\",\"branch\":\"\",\"hairStyle\":0,", js);
            StringAssert.Contains("\"pots\":{\"hp\":[10,0,0,0,0],\"mp\":[6,0,0,0,0],\"hm\":[0,0,0,0,0],\"cc\":[0]}", js);
            StringAssert.Contains("\"epoch\":1767229200000", js);
            StringAssert.Contains("\"bot\":{\"map\":\"\",\"boss\":true,", js);
            var d = Json.DeepClone(c);
            Assert.AreEqual(js, SaveFile.Serialize(d), "DeepClone đổi dữ liệu");
            Assert.IsFalse(ReferenceEquals(c.Pots, d.Pots), "DeepClone còn dùng chung tham chiếu");
        }
    }
}
