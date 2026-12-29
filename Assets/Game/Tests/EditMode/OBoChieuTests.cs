// Ô vật phẩm, trang bị trong bộ chiêu (Sim/Game.OBoChieu.cs, chủ dự án chốt 29/12/2026, docs/thiet-ke/giao-dien/hud.md mục 10): đặt vật phẩm,
// trang bị, thú cưỡi vào 8 ô của bộ chiêu; bấm ô vật phẩm là dùng; bấm ô trang bị là mặc (thay món cùng ô trang bị) hay tháo; món mất thì ô
// mờ mà vẫn giữ gán; hàng ô vật phẩm bản máy tính cùng luật; save bản 32 lên 33.
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Save;
using LacKiem.Sim;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class OBoChieuTests
    {
        const double NOW = 1767229200000;

        static Game NewG(string sect = "tanthu", string branch = "")
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Lvl = 40; c.Sect = sect; c.Branch = branch;
            return new Game(c, 1);
        }

        /// <summary>Hai mão: A đang mặc, B trong hành trang</summary>
        static Game TwoHelms(out Item a, out Item b)
        {
            var g = NewG(); var c = g.C;
            var old = c.Equip["helm"]; if (old != null) c.Equip.Delete("helm");
            a = Items.MakeItem(new Rng(11), c.NextId++, "tanthu", 10, 1, "helm"); b = Items.MakeItem(new Rng(12), c.NextId++, "tanthu", 10, 2, "helm");
            c.Bag.Add(a); c.Bag.Add(b); g.Equip(a);
            Assert.AreSame(a, c.Equip["helm"]); Assert.IsFalse(c.Bag.Contains(a));
            return g;
        }

        [Test]
        public void DatVatPhamTrangBiVaoO()
        {
            var g = TwoHelms(out var a, out var b); var c = g.C;
            string hp = OVatPham.PotKey("hp", 0), ka = OVatPham.EquipKey(a.Id), kb = OVatPham.EquipKey(b.Id);
            Assert.IsTrue(OVatPham.IsEquip(ka, out var ida) && ida == a.Id); Assert.IsFalse(OVatPham.IsEquip("tb:", out _)); Assert.IsFalse(OVatPham.IsEquip("tb:x", out _));
            double rev = g.Rev;
            Assert.IsNull(g.SetBarItemWhy(0, 2, hp)); Assert.IsTrue(g.SetBarItem(0, 2, hp)); Assert.AreNotEqual(rev, g.Rev, "đặt món phải tăng Rev");
            Assert.AreEqual(hp, g.BarItem(2)); Assert.IsNull(g.BarSkill(2)); Assert.IsFalse(g.BarEmpty(2));
            Assert.AreEqual(OVatPham.BarKey(hp), c.Hotbar.Sets[0][2]);
            Assert.IsTrue(g.SetBarItem(0, 3, ka)); Assert.IsTrue(g.SetBarItem(0, 4, kb));
            // Một món một ô trong bộ; bộ khác xếp riêng
            Assert.IsTrue(g.SetBarItem(0, 5, hp)); Assert.IsNull(g.BarItem(2)); Assert.AreEqual(5, g.BarSlotOfItem(hp));
            Assert.IsTrue(g.SetBarItem(1, 0, hp)); Assert.AreEqual(hp, g.BarItem(0, 1)); Assert.AreEqual(hp, g.BarItem(5, 0));
            // Không đặt được: ô ngoài bộ, khóa lạ, món phải chọn ở thẻ, trang bị không có trong hành trang
            Assert.IsFalse(g.SetBarItem(0, Chars.BAR_SLOTS, hp)); Assert.IsFalse(g.SetBarItem(Chars.BAR_SETS, 0, hp));
            Assert.IsFalse(g.SetBarItem(0, 0, "khong_co")); Assert.IsFalse(g.SetBarItem(0, 0, WeaponKf.TAY_TUY));
            Assert.IsNotNull(g.SetBarItemWhy(0, 0, OVatPham.EquipKey(987654))); Assert.IsFalse(g.SetBarItem(0, 0, OVatPham.EquipKey(987654)));
            // Đặt chiêu đè lên ô vật phẩm và gỡ ô vật phẩm như gỡ chiêu
            g.SetBarSlot(0, 5, null); Assert.IsNull(g.BarItem(5)); Assert.IsTrue(g.BarEmpty(5));
            // Hàng ô vật phẩm bản máy tính cũng nhận trang bị
            Assert.IsNull(g.ObSetWhy(6, kb)); Assert.IsTrue(g.ObSet(6, kb)); Assert.AreEqual(kb, g.ObKey(6)); Assert.AreEqual(1, g.ObCount(6));
            Assert.AreEqual(Items.ItemName(b), g.ObName(kb));
        }

        [Test]
        public void HocChieuKhongDeLenOVatPham()
        {
            var g = NewG("thieulam", "jx2"); var c = g.C;
            var s = Skills.Of("thieulam", "jx2").First(x => x.Kind != "passive" && x.Id != g.BasicId && x.Book == false);
            for (int i = 0; i < Chars.BAR_SLOTS; i++) Assert.IsTrue(g.SetBarItem(0, i, OVatPham.PotKey(i < 4 ? "hp" : "mp", i % 4)));
            c.Skills[s.Id] = 1; g.BarFill();
            for (int i = 0; i < Chars.BAR_SLOTS; i++) Assert.IsNotNull(g.BarItem(i, 0), "ô vật phẩm bị chiêu chiếm");
            Assert.AreEqual(s.Id, g.BarSkill(0, 1), "chiêu mới vào ô trống đầu tiên của bộ sau");
            // Đặt chiêu vào ô vật phẩm thì thay món
            g.SetBarSlot(0, 3, s.Id); Assert.AreEqual(s.Id, g.BarSkill(3, 0)); Assert.IsNull(g.BarItem(3, 0));
        }

        [Test]
        public void BamOVatPhamLaDung()
        {
            var g = NewG(); var c = g.C; var p = g.Player;
            string hp = OVatPham.PotKey("hp", 0);
            c.Pots["hp"][0] = 2; Assert.IsTrue(g.SetBarItem(0, 1, hp)); Assert.AreEqual(2, g.BarItemCount(1));
            Assert.IsNotNull(g.BarUseWhy(1), "sinh lực đầy thì chưa uống"); Assert.IsFalse(g.BarUse(1));
            p.Hp = 1; Assert.IsNull(g.BarUseWhy(1)); Assert.IsTrue(g.BarUse(1)); Assert.AreEqual(1, c.Pots["hp"][0]);
            // Thuốc nhanh nội lực
            Assert.IsTrue(g.SetBarItem(0, 0, OVatPham.QUICK_MP)); p.Mp = 0; Assert.IsTrue(g.BarUse(0)); Assert.IsTrue(p.Buffs.Any(x => x.Id == "thuoc-mp"));
            // Món hàng: hết thì ô giữ gán, số 0
            Assert.IsTrue(g.SetBarItem(0, 2, Economy.PILL)); Assert.AreEqual(0, g.BarItemCount(2)); Assert.IsFalse(g.BarUse(2));
            Assert.AreEqual(OVatPham.BarKey(Economy.PILL), c.Hotbar.Sets[0][2]);
            // Ô chiêu, ô trống không phải ô vật phẩm
            Assert.IsFalse(g.BarUse(7)); Assert.IsNotNull(g.BarUseWhy(7));
        }

        [Test]
        public void BamOTrangBiChuyenThaoMac()
        {
            var g = TwoHelms(out var a, out var b); var c = g.C;
            string ka = OVatPham.EquipKey(a.Id), kb = OVatPham.EquipKey(b.Id);
            g.SetBarItem(0, 3, ka); g.SetBarItem(0, 4, kb);
            Assert.IsTrue(g.ObWorn(ka)); Assert.IsFalse(g.ObWorn(kb));
            // Đang mặc A, bấm ô B: mặc B, A về hành trang
            Assert.IsNull(g.BarUseWhy(4)); Assert.IsTrue(g.BarUse(4));
            Assert.AreSame(b, c.Equip["helm"]); Assert.IsTrue(c.Bag.Contains(a)); Assert.IsTrue(g.ObWorn(kb)); Assert.IsFalse(g.ObWorn(ka));
            // Bấm lại ô B: tháo B
            Assert.IsTrue(g.BarUse(4)); Assert.IsNull(c.Equip["helm"]); Assert.IsTrue(c.Bag.Contains(b)); Assert.IsFalse(g.ObWorn(kb));
            // Bấm ô A: mặc A lại; bấm lại thì tháo, bấm nữa thì mặc
            Assert.IsTrue(g.BarUse(3)); Assert.AreSame(a, c.Equip["helm"]);
            Assert.IsTrue(g.BarUse(3)); Assert.IsNull(c.Equip["helm"]);
            Assert.IsTrue(g.BarUse(3)); Assert.AreSame(a, c.Equip["helm"]);
            // Hàng ô vật phẩm bản máy tính: cùng luật
            Assert.IsTrue(g.ObSet(6, kb)); Assert.IsTrue(g.ObUse(6)); Assert.AreSame(b, c.Equip["helm"]); Assert.IsTrue(c.Bag.Contains(a));
            Assert.IsTrue(g.ObUse(6)); Assert.IsNull(c.Equip["helm"]);
            // Hành trang đầy thì không tháo được, báo một dòng
            Assert.IsTrue(g.BarUse(3)); Assert.AreSame(a, c.Equip["helm"]);
            while (!Chars.BagFull(c)) c.Bag.Add(new Item { Id = c.NextId++, Slot = "ring", Lvl = 1, Q = 0 });
            Assert.IsFalse(g.BarUse(3)); StringAssert.Contains("Hành trang đầy", g.BarUseWhy(3)); Assert.AreSame(a, c.Equip["helm"]);
        }

        [Test]
        public void TrangBiKhongMacDuocBaoLyDo()
        {
            var g = NewG("thieulam", "jx2"); var c = g.C;
            var fit = Chars.WeaponTypesOf(c);
            string wt = Equipment.WEAPON_TYPES.Keys().First(k => !fit.Contains(k));
            var w = new Item { Id = c.NextId++, Slot = "weapon", Lvl = 1, Q = 0, WeaponType = wt, Dur = 10, DurMax = 10 };
            c.Bag.Add(w); string kw = OVatPham.EquipKey(w.Id);
            Assert.IsTrue(g.SetBarItem(0, 0, kw), "đặt được cả món chưa mặc được");
            Assert.AreEqual(Chars.EquipWhy(c, w), g.BarUseWhy(0)); Assert.IsNotNull(g.BarUseWhy(0));
            Assert.IsFalse(g.BarUse(0)); Assert.IsTrue(c.Bag.Contains(w));
        }

        [Test]
        public void MonMatThiOMo()
        {
            var g = TwoHelms(out var a, out var b); var c = g.C;
            string kb = OVatPham.EquipKey(b.Id);
            g.SetBarItem(0, 4, kb); g.ObSet(5, kb); Assert.AreEqual(1, g.BarItemCount(4));
            // Bán hay phân giải: món rời hành trang, ô giữ gán, số 0, báo không còn
            c.Bag.Remove(b);
            Assert.AreEqual(kb, g.BarItem(4)); Assert.AreEqual(0, g.BarItemCount(4)); Assert.AreEqual(0, g.ObCount(5));
            Assert.IsFalse(g.BarUse(4)); StringAssert.Contains("không còn", g.BarUseWhy(4)); Assert.AreEqual("Trang bị đã mất", g.ObName(kb));
            Assert.IsFalse(g.ObWorn(kb));
            // Lưu, nạp lại vẫn giữ gán; gỡ được
            var back = SaveFile.Parse(SaveFile.Serialize(c), NOW); var g2 = new Game(back, 1);
            Assert.AreEqual(kb, g2.BarItem(4)); Assert.AreEqual(kb, g2.ObKey(5));
            g2.SetBarSlot(0, 4, null); Assert.IsNull(g2.BarItem(4)); Assert.IsTrue(g2.ObClear(5));
        }

        [Test]
        public void OThuCuoiDoiNguaLenXuong()
        {
            var c = Chars.SimChar("Mới", BotConfig.DefaultBot()); var g = new Game(c, 3);
            Assert.IsTrue(g.TestBoost("duonggia", "jx17")); Assert.AreEqual("ma10", c.Mount); Assert.IsTrue(g.Riding);
            c.Mounts.Add("ma23");
            string k10 = OVatPham.HorseKey("ma10"), k23 = OVatPham.HorseKey("ma23");
            Assert.IsTrue(g.SetBarItem(0, 0, k10)); Assert.IsTrue(g.SetBarItem(0, 1, k23)); Assert.IsFalse(g.SetBarItem(0, 2, OVatPham.HorseKey("ma24")), "ngựa chưa có");
            Assert.IsTrue(g.ObWorn(k10)); Assert.IsFalse(g.ObWorn(k23));
            // Bấm con khác: đổi ngựa, đang cưỡi thì cưỡi luôn con mới
            Assert.IsTrue(g.BarUse(1)); Assert.AreEqual("ma23", c.Mount); Assert.IsTrue(g.Riding); Assert.IsTrue(g.ObWorn(k23));
            // Bấm lại con đang ở ô thú cưỡi: xuống ngựa, bấm nữa thì bắt đầu lên
            Assert.IsTrue(g.BarUse(1)); Assert.IsFalse(g.Riding); Assert.IsFalse(g.ObWorn(k23));
            Assert.IsTrue(g.BarUse(1)); Assert.IsTrue(g.Mounting);
        }

        /// <summary>Bản 32 lên 33: bộ chiêu cũ giữ nguyên; phần tử dị dạng thành ô trống, ô vật phẩm giữ khóa lạ hay trùng thì trống</summary>
        [Test]
        public void Ban33SaveCuNapDuoc()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot());
            var j = JObject.Parse(Json.Stringify(c)); j["v"] = 32.0;
            j["hotbar"]["sets"][0] = JArray.Parse("[\"jx126\", \"jx131\", \"\", \"\", \"\", \"\", \"\", \"\"]");
            var d = SaveFile.Parse(Json.Stringify(j), NOW);
            Assert.IsNotNull(d, "nạp save bản 32"); Assert.AreEqual(Chars.SAVE_V, d.V);
            CollectionAssert.AreEqual(new[] { "jx126", "jx131", "", "", "", "", "", "" }, d.Hotbar.Sets[0]);
            Assert.AreEqual(Chars.BAR_SETS, d.Hotbar.Sets.Count);
            // Dữ liệu dị dạng
            j["hotbar"]["sets"][0] = JArray.Parse("[\"jx126\", 5, \"o:pot:hp:0\", \"o:khong_co\", \"o:pot:hp:0\", \"o:tb:12\", null, \"o:ngua:ma10\"]");
            var e = SaveFile.Parse(Json.Stringify(j), NOW);
            CollectionAssert.AreEqual(new[] { "jx126", "", "o:pot:hp:0", "", "", "o:tb:12", "", "o:ngua:ma10" }, e.Hotbar.Sets[0]);
            // Hàng ô vật phẩm giữ trang bị, thú cưỡi qua lưu, nạp
            var k = JObject.Parse(Json.Stringify(e)); k["itemBar"] = JArray.Parse("[\"nhanh:hp\", \"tb:12\", \"ngua:ma10\", \"ngua:khong_co\", \"\", \"\", \"\", \"\"]");
            var f = SaveFile.Parse(Json.Stringify(k), NOW);
            CollectionAssert.AreEqual(new[] { "nhanh:hp", "tb:12", "ngua:ma10", "", "", "", "", "" }, f.ItemBar);
            // Save của bản mới hơn thì bản này không nạp (bản cũ của game không đọc nhầm ô vật phẩm)
            k["v"] = Chars.SAVE_V + 1; Assert.IsNull(SaveFile.Parse(Json.Stringify(k), NOW));
        }
    }
}
