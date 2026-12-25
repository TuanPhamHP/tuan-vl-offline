// Đồ JX2 đợt 1 (trang duyệt "Duyệt đồ JX2" 22/12/2026): bảng mẫu Jx2Data/items.tsv (Tools/Jx2Gen/gen_items.py), sáu ô, hai ô trang
// sức, yêu cầu mặc theo mẫu, đồ cũ trong save đổi sang mẫu JX2. Bảng mẫu không lên git: máy chưa sinh bảng thì bỏ qua các test này.
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class Jx2ItemTests
    {
        [SetUp] public void Nap() { if (!Jx2Items.LoadDefault()) Assert.Ignore("chưa có Jx2Data/items.tsv (chạy Tools/Jx2Gen/gen_items.py)"); }
        // Giữ bảng đã nạp cho các test sau (NapDuLieuJx2): test nào gỡ bảng giữa chừng thì nạp lại
        [TearDown] public void Bo() => Jx2Items.LoadDefault();

        static Game Moi(string sect, string branch, string gender = "nam")
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Gender = gender; var g = new Game(c, 3);
            Assert.IsTrue(g.TestBoost(sect, branch)); g.Events.Clear(); return g;
        }

        [Test]
        public void BangMau()
        {
            Assert.Greater(Jx2Items.ALL.Count, 3000);
            foreach (var s in new[] { "weapon", "helm", "armor", "pants", "ring" }) Assert.IsTrue(Jx2Items.ALL.Any(t => t.Slot == s), "thiếu mẫu ô " + s);
            foreach (var t in Jx2Items.ALL)
            {
                Assert.IsFalse(string.IsNullOrEmpty(t.Name), t.Id); Assert.GreaterOrEqual(t.Lvl, 1, t.Id); Assert.GreaterOrEqual(t.Icon, 0, t.Id);
                Assert.IsTrue(t.K >= 0.7 && t.K <= 1.6, t.Id);
                if (t.Slot == "weapon") Assert.IsNotNull(Equipment.WEAPON_TYPES[t.WType], t.Id + " loại " + t.WType);
                Assert.IsTrue(t.Body == 0 || t.Body == 1 || t.Body == 3, t.Id + " dáng người chưa dựng");
            }
            var k = Jx2Items.Get("2_14"); Assert.AreEqual("Hiệp Thiếu kiếm", k.Name); Assert.AreEqual("sword", k.WType); Assert.AreEqual(1, k.Lvl);
        }

        [Test]
        public void SinhMonTheoNhanVat()
        {
            var g = Moi("vodang", "daogia"); var c = g.C;
            Assert.AreEqual("weapon,helm,armor,pants,ring,pendant", string.Join(",", Items.SLOTS));
            foreach (var sl in Items.SLOTS)
            {
                var it = c.Equip[sl]; Assert.IsNotNull(it, sl); var t = Jx2Items.Get(it.T);
                Assert.IsNotNull(t, "ô " + sl + " chưa gắn mẫu JX2");
                Assert.AreEqual(Items.ItemName(it), t.Name);
                Assert.LessOrEqual(t.Lvl, c.Lvl); Assert.IsTrue(t.Sex != 2, "nam mà ra đồ nữ: " + t.Name);
                Assert.IsTrue(t.Branch == null || t.Branch == "daogia", "đồ phái khác: " + t.Name);
                Assert.IsNull(Chars.EquipWhy(c, it), sl + ": " + Chars.EquipWhy(c, it));
                if (sl == "weapon") Assert.AreEqual("sword", it.WeaponType);
                if (sl == "pendant") Assert.AreEqual("ring", it.Slot, "ô trang sức thứ hai chứa món trang sức");
            }
        }

        [Test]
        public void HinhMonTrenNguoi()
        {
            // Mỗi mão, áo, hạ y, vũ khí (trừ Bao Tay, ám khí) đều có mảnh hình; mảnh của món nam là bộ phận dáng nam
            foreach (var t in Jx2Items.ALL)
            {
                if (t.Slot == "ring" || t.WType == "gauntlet" || t.WType == "hidden_weapon" || t.Show.Length == 0) continue;
                Assert.IsNotNull(t.Look, t.Id + " " + t.Name + " không có mảnh hình");
                if (t.Slot != "weapon") StringAssert.StartsWith(t.Show.Substring(0, 3), t.Look, t.Id + ": mảnh phải cùng dáng");
            }
            Assert.AreEqual(1, Jx2Items.ALL.First(t => t.WType == "bow").Hand, "cung cầm tay trái");
            Assert.AreEqual(2, Jx2Items.ALL.First(t => t.WType == "twin_blades").Hand, "song đao cầm hai tay");
            Assert.AreEqual(0, Jx2Items.ALL.First(t => t.WType == "sword").Hand, "kiếm cầm tay phải");
            // Look của người chơi mang tên mảnh của món đang mặc
            var g = Moi("vodang", "daogia"); var c = g.C; var gear = Chars.LookOf(c).Gear;
            Assert.AreEqual(Jx2Items.Get(c.Equip["armor"].T).Look, gear.ArmorLook);
            Assert.AreEqual(Jx2Items.Get(c.Equip["helm"].T).Look, gear.HelmLook);
            Assert.AreEqual(Jx2Items.Get(c.Equip["pants"].T).Look, gear.PantsLook);
            Assert.AreEqual(Jx2Items.Get(c.Equip["weapon"].T).Look, gear.WeaponLook);
        }

        [Test]
        public void YeuCauMacVaHaiOTrangSuc()
        {
            var g = Moi("thieulam", "jx2"); var c = g.C;
            // Mẫu nữ, mẫu cấp cao, mẫu phái khác thì không mặc được
            var nu = Jx2Items.ALL.First(t => t.Slot == "armor" && t.Sex == 2 && t.Lvl <= c.Lvl);
            var cao = Jx2Items.ALL.First(t => t.Slot == "helm" && t.Lvl > c.Lvl && t.Sex != 2);
            var khac = Jx2Items.ALL.First(t => t.Branch != null && t.Branch != c.Branch && t.Lvl <= c.Lvl && t.Sex != 2);
            Assert.AreEqual("Chỉ nữ mặc được.", Chars.EquipWhy(c, new Item { T = nu.Id }));
            StringAssert.StartsWith("Cần đạt cấp", Chars.EquipWhy(c, new Item { T = cao.Id }));
            StringAssert.StartsWith("Chỉ ", Chars.EquipWhy(c, new Item { T = khac.Id }));
            // Hai trang sức: món thứ hai vào ô còn trống, món thứ ba thay món yếu hơn
            c.Equip.Delete("ring"); c.Equip.Delete("pendant");
            var r = Jx2Items.ALL.First(t => t.Slot == "ring" && t.Lvl <= c.Lvl && t.Sex != 2 && t.Branch == null);
            Item Ts(double atk) { var it = new Item { Id = c.NextId++, Slot = "ring", T = r.Id, Lvl = r.Lvl, Atk = atk, Hp = 0, Affix = new System.Collections.Generic.List<Affix>(), Dur = 50, DurMax = 50 }; c.Bag.Add(it); return it; }
            Item a = Ts(10), b = Ts(20), d = Ts(30);
            g.Equip(a); g.Equip(b);
            Assert.AreSame(a, c.Equip["ring"]); Assert.AreSame(b, c.Equip["pendant"]);
            g.Equip(d);
            Assert.AreSame(d, c.Equip["ring"], "món yếu hơn (a) bị thay"); Assert.AreSame(b, c.Equip["pendant"]); Assert.IsTrue(c.Bag.Contains(a));
        }

        [Test]
        public void MuaDoCuaHangNpc()
        {
            // Chủ tiệm vũ khí Tuyền Châu (cửa hàng 33 của JX2): mua kiếm cấp 1, đồ trắng, giá theo Đồng (giá JX2 × 10,24)
            var shop = Jx2Shops.Of("jx100_01"); Assert.IsNotNull(shop); Assert.AreEqual("33", shop.Id);
            Assert.IsNull(Jx2Shops.Of("jx100_04")?.Wares.FirstOrDefault(w => Jx2Items.Get(w.T)?.Slot == "weapon"), "tiệm y phục không bán vũ khí");
            var g = Moi("vodang", "daogia"); var c = g.C; var n = World.Npc("jx100_01");
            var w0 = shop.Wares.First(w => Jx2Items.Get(w.T) != null);
            Assert.IsNotNull(g.BuyWareWhy("jx100_01", w0.T), "đứng xa mà vẫn mua được");
            g.Enter("jx100", new Pt(n.X, n.Y)); g.Player.X = n.X; g.Player.Y = n.Y + 1;
            c.Money = w0.Price - 1; Assert.AreEqual("Không đủ tiền.", g.BuyWareWhy("jx100_01", w0.T));
            c.Money = w0.Price + 100; c.Bag.Clear();
            var it = g.BuyWare("jx100_01", w0.T);
            Assert.IsNotNull(it); Assert.AreEqual(100, c.Money); Assert.AreEqual(1, c.Bag.Count);
            Assert.AreEqual(w0.T, it.T); Assert.AreEqual(0, it.Q); Assert.AreEqual(0, it.Affix.Count); Assert.AreEqual(Jx2Items.Get(w0.T).Lvl, it.Lvl);
            Assert.Greater(it.Atk, 0);
            Assert.IsNotNull(g.BuyWareWhy("jx100_01", "khong_co"), "món không bày phải bị chặn");
        }

        [Test]
        public void ThuMuaDoCuTrongSave()
        {
            // Save cũ: đồ lớp nền không có mã mẫu (kể cả giày, ngọc bội). Nạp lại thì thu mua hết, kể cả món đang mặc, trả tiền theo giá
            // thương nhân (chủ dự án chọn phương án thu mua ở trang "Duyệt đồ JX2" 22/12/2026)
            Jx2Items.Unload();
            var c = Chars.SimChar("Cũ", BotConfig.DefaultBot()); var g0 = new Game(c, 3); Assert.IsTrue(g0.TestBoost("vodang", "daogia"));
            c.Equip["boots"] = Items.MakeItem(new Rng(9), c.NextId++, "vodang", 30, 2, "boots");
            c.Bag.Add(Items.MakeItem(new Rng(9), c.NextId++, "vodang", 30, 1, "pendant"));
            var old = c.Bag.Concat(c.Equip.Values()).Where(x => x != null).ToList();
            Assert.Greater(old.Count, 5); Assert.IsTrue(old.All(x => x.T == null));
            double money = c.Money, worth = old.Sum(x => Items.SellPrice(x));
            Assert.IsTrue(Jx2Items.LoadDefault());
            // TestBoost cho chiêu trấn phái cấp tối đa; lúc nạp, cấp vượt 10 được hạ và trả tiền (Game.UltCap), để ngoài phép so tiền thu mua
            foreach (var m in TranPhai.MASTERS) if (c.Skills[m.Skill] > TranPhai.ULT_LEARN) c.Skills[m.Skill] = TranPhai.ULT_LEARN;
            var g = new Game(c, 3);
            Assert.AreEqual(0, c.Bag.Count, "túi còn đồ cũ"); Assert.IsTrue(c.Equip.Values().All(x => x == null || x.T != null), "còn mặc đồ cũ");
            // Đã vào phái mà không còn vũ khí: sư môn gửi một vũ khí JX2 của nhánh (Game.SectWeaponFix, luật vũ khí 24/12/2026)
            Assert.IsTrue(c.Equip["weapon"]?.T != null && Chars.Armed(c), "đã vào phái mà không có vũ khí hợp phái");
            Assert.AreEqual(money + worth, c.Money, "tiền thu mua phải bằng tổng giá thương nhân");
            // Nạp lại lần nữa không thu thêm gì
            var g2 = new Game(c, 3); Assert.AreEqual(money + worth, c.Money);
        }

        [Test]
        public void ChiSoJx2CuaMon()
        {
            // Chủ dự án 23/12/2026: vũ khí mang ngoại công, nội công min–max; mão, áo, hạ y mang ngoại phòng, nội phòng đúng bảng JX2
            // Vũ khí lớn (làm tròn xuống mỗi cấp cường hóa không ăn mất phần tăng như ở vũ khí cấp thấp)
            var w = Jx2Items.ALL.Find(t => t.Slot == "weapon" && t.PMax >= 300); Assert.IsNotNull(w, "bảng mẫu thiếu cột sát thương");
            Assert.Greater(w.PMax, w.PMin); Assert.Greater(w.MMax, 0);
            var kl = Jx2Items.ALL.Find(t => t.Name == "Kim Lũ Thường"); Assert.IsNotNull(kl);
            Assert.AreEqual(25, kl.PDef); Assert.AreEqual(25, kl.MDef);
            // Chỉ số gốc gieo trong [0,9; 1,1] × bảng khi sinh (đo trong JX2), lưu trên món
            var a = new Item { Id = 1, Slot = "armor", Lvl = 80, T = kl.Id, Plus = 0, Affix = new System.Collections.Generic.List<Affix>() };
            Items.RollJx2Base(a, kl); double d0 = Items.Jx2Of(a).PDef;
            Assert.That(d0, Is.InRange(22.0, 28.0)); Assert.That(Items.Jx2Of(a).MDef, Is.InRange(22.0, 28.0));
            // Giáp cường hóa cộng thẳng điểm phòng theo bảng JX2 (cộng dồn 13 cấp đầu là 77)
            a.Plus = 13; Assert.AreEqual(d0 + 77, Items.Jx2Of(a).PDef);
            var wi = new Item { Id = 2, Slot = "weapon", Lvl = w.Lvl, T = w.Id, Plus = 0, Affix = new System.Collections.Generic.List<Affix>() };
            Items.RollJx2Base(wi, w); var s = Items.Jx2Of(wi);
            Assert.That(s.PMin, Is.InRange(System.Math.Floor(w.PMin * 0.9), System.Math.Ceiling(w.PMin * 1.1))); Assert.That(s.PMax, Is.InRange(System.Math.Floor(w.PMax * 0.9), System.Math.Ceiling(w.PMax * 1.1)));
            Assert.AreEqual(0, s.PDef);
            // Cường hóa vũ khí nhân dồn từng cấp, làm tròn xuống mỗi cấp: +14 gấp khoảng 1,7 lần (đo: Vạn Nhẫn 1,61–1,71)
            wi.Plus = 14; Assert.That(Items.Jx2Of(wi).PMax / s.PMax, Is.InRange(1.65, 1.74));
        }
    }
}
