// Thời trang (docs/thiet-ke/thoi-trang.md): mẫu ngoại trang dáng 1, 3 có mảnh riêng, ba ô ngoài Items.SLOTS, đè hình nón, áo, quần trong
// LookOf và lùi về đồ thật khi tắt hiển thị, không đổi chỉ số, không bán, không phân giải, auto không mặc, id riêng, yêu cầu môn phái,
// lưu và nạp lại không đổi bản lưu.
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Save;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class ThoiTrangTests
    {
        [SetUp] public void Nap() { if (!Jx2Items.LoadDefault()) Assert.Ignore("chưa có Jx2Data/items.tsv (chạy Tools/Jx2Gen/gen_items.py)"); }

        static Game NewGame(double lvl = 20)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot());
            var g = new Game(c, 1); c.Lvl = lvl; g.Refresh(); return g;
        }
        /// <summary>Mẫu ngoại trang đầu tiên của ô s, dáng body, không yêu cầu phái, cấp yêu cầu 1</summary>
        static ItemTpl Tpl(string s, double body = 1) =>
            Jx2Items.ALL.First(t => t.Slot == s && t.Body == body && t.RSect == null && t.Lvl <= 1 && (t.Sex == 0 || t.Sex == (body == 3 ? 2 : 1)));

        [Test]
        public void BangMau()
        {
            var tt = Jx2Items.ALL.Where(t => ThoiTrang.IsSlot(t.Slot)).ToList();
            Assert.Greater(tt.Count, 900, "ngoại trang dáng 1, 3 có mảnh riêng");
            foreach (var s in ThoiTrang.SLOTS)
            {
                Assert.IsFalse(Items.SLOTS.Contains(s), s + " nằm ngoài Items.SLOTS");
                Assert.IsNotNull(Items.SLOT_NAME[s], s);
                foreach (var b in new[] { 1.0, 3.0 }) Assert.Greater(tt.Count(t => t.Slot == s && t.Body == b), 100, s + " dáng " + b);
            }
            foreach (var t in tt)
            {
                Assert.IsTrue(t.Body == 1 || t.Body == 3, t.Id);
                Assert.IsNotNull(t.Look, t.Id + " có mảnh riêng");
                Assert.AreEqual(t.Show, t.Look, t.Id + " không mượn mảnh");
                // vài mảnh nữ đặt tên 性感下装… thay vì 性感女…; gen_items.py đã lọc theo dáng của bảng bộ phận
                Assert.IsTrue(t.Look.StartsWith(t.Body == 1 ? "标准男" : "性感"), t.Id + " mảnh đúng dáng: " + t.Look);
                Assert.AreEqual(0, t.PDef); Assert.AreEqual(0, t.MDef); Assert.AreEqual(0, t.Set, t.Id + " không bộ"); Assert.IsNull(t.Line);
                Assert.IsTrue(string.IsNullOrEmpty(t.Fixed), t.Id + " không có dòng cố định");
                Assert.GreaterOrEqual(t.Icon, 0, t.Id);
                Assert.IsTrue(t.RSect == null || t.RSect == ThoiTrang.NOT_TANTHU || Skills.SECTS[t.RSect] != null, t.Id + " phái " + t.RSect);
            }
            // Quà bái sư Thiếu Lâm (faction_main_sl.lua) có ở dáng 1; áo phái Võ Đang ở tiệm có yêu cầu phái
            Assert.IsNotNull(Jx2Items.Get("109_73")); Assert.IsNotNull(Jx2Items.Get("108_73"));
            Assert.AreEqual("vodang", Jx2Items.Get("109_731")?.RSect);
        }

        [Test]
        public void MacDeHinhVaKhongDoiChiSo()
        {
            var g = NewGame(); var c = g.C;
            var before = Chars.CalcStats(c); double pw = Chars.CharPower(c); var base0 = Chars.LookOf(c).Gear;
            double nid = c.NextId;
            foreach (var s in ThoiTrang.SLOTS) { var it = ThoiTrang.Make(c, Tpl(s)); c.Bag.Add(it); g.Equip(it); Assert.AreSame(it, c.Equip[s], s); Assert.AreEqual(true, it.Bind); }
            Assert.AreEqual(nid, c.NextId, "ngoại trang không lấy c.NextId");
            Assert.GreaterOrEqual(c.Equip[ThoiTrang.AO].Id, ThoiTrang.ID0);
            var gear = Chars.LookOf(c).Gear;
            Assert.AreEqual(Tpl(ThoiTrang.MU).Look, gear.HelmLook); Assert.AreEqual(Tpl(ThoiTrang.AO).Look, gear.ArmorLook); Assert.AreEqual(Tpl(ThoiTrang.QUAN).Look, gear.PantsLook);
            Assert.AreEqual(base0.ArmorLook ?? "", gear.ArmorBase, "giữ mảnh đồ thật để renderer lùi về");
            Assert.AreEqual(Tpl(ThoiTrang.AO).Look, g.Player.Look.Gear.ArmorLook, "Equip gán lại hình");
            // Chỉ số giống hệt khi chỉ mặc ngoại trang trơn
            var after = Chars.CalcStats(c);
            Assert.AreEqual(before.HpMax, after.HpMax); Assert.AreEqual(before.Pdef, after.Pdef); Assert.AreEqual(before.Patk, after.Patk); Assert.AreEqual(before.Matk, after.Matk); Assert.AreEqual(pw, Chars.CharPower(c));
            // Tắt hiển thị: về hình đồ thật
            g.TtShow(false); Assert.IsFalse(g.TtShown);
            Assert.AreEqual(base0.ArmorLook, g.Player.Look.Gear.ArmorLook); Assert.AreEqual(base0.HelmLook, g.Player.Look.Gear.HelmLook);
            g.TtShow(true); Assert.AreEqual(Tpl(ThoiTrang.AO).Look, g.Player.Look.Gear.ArmorLook);
            Assert.AreEqual(0, c.Mats[ThoiTrang.K_HIDE], "bật lại thì xóa cờ");
            // Tháo ra về túi
            g.Unequip(ThoiTrang.AO); Assert.IsNull(c.Equip[ThoiTrang.AO]); Assert.AreEqual(base0.ArmorLook, g.Player.Look.Gear.ArmorLook);
        }

        [Test]
        public void KhongBanKhongPhanGiaiAutoKhongMac()
        {
            var g = NewGame(); var c = g.C;
            var it = ThoiTrang.Make(c, Tpl(ThoiTrang.AO)); c.Bag.Add(it); double money = c.Money;
            Assert.IsFalse(g.Sell(it)); Assert.IsFalse(g.Dismantle(it)); Assert.IsFalse(Items.CanDismantle(it));
            Assert.AreEqual(money, c.Money); Assert.IsTrue(c.Bag.Contains(it));
            Assert.IsTrue(ThoiTrang.Is(it)); Assert.IsFalse(KimXa.Is(it)); Assert.IsFalse(VanSuc.Is(it));
        }

        [Test]
        public void YeuCauMonPhaiVaGioiTinh()
        {
            var g = NewGame(); var c = g.C; Assert.AreEqual("tanthu", c.Sect);
            var vd = ThoiTrang.Make(c, Jx2Items.Get("109_731"));
            StringAssert.Contains("Võ Đang", Chars.EquipWhy(c, vd));
            var nu = ThoiTrang.Make(c, Tpl(ThoiTrang.AO, 3));
            Assert.IsNotNull(Chars.EquipWhy(c, nu), "nhân vật nam không mặc ngoại trang nữ");
            var nt = Jx2Items.ALL.FirstOrDefault(t => t.RSect == ThoiTrang.NOT_TANTHU && t.Body == 1);
            if (nt != null) Assert.AreEqual("Tân thủ không thể dùng.", ThoiTrang.SectWhy(c, nt));
        }

        [Test]
        public void LuuVaNapLai()
        {
            var g = NewGame(); var c = g.C;
            var js0 = SaveFile.Serialize(c);
            Assert.IsFalse(js0.Contains("\"exp\""), "món không hạn không ghi exp");
            var a = ThoiTrang.Make(c, Tpl(ThoiTrang.AO)); c.Bag.Add(a); g.Equip(a);
            var m = ThoiTrang.Make(c, Tpl(ThoiTrang.MU), c.Epoch + 7 * 86400e3); c.Bag.Add(m);
            g.TtShow(false);
            var js = SaveFile.Serialize(c); var d = SaveFile.Parse(js, c.Epoch);
            Assert.IsNotNull(d); var p = d.Equip[ThoiTrang.AO]; Assert.IsNotNull(p, "nạp lại mất ngoại trang");
            Assert.AreEqual(a.T, p.T); Assert.AreEqual(a.Id, p.Id); Assert.AreEqual(true, p.Bind); Assert.IsNull(p.Exp);
            var pm = d.Bag.First(x => x.T == m.T && ThoiTrang.Is(x)); Assert.AreEqual(m.Exp, pm.Exp);
            Assert.IsTrue(ThoiTrang.Hidden(d)); Assert.AreEqual(2, d.Mats[ThoiTrang.K_NID]);
            Assert.AreEqual(js, SaveFile.Serialize(d), "ghi lại lần hai khác lần đầu");
        }
    }
}
