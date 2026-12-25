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
        public void HetHanThiMat()
        {
            var g = NewGame(); var c = g.C; var base0 = Chars.LookOf(c).Gear.ArmorLook;
            var a = ThoiTrang.Make(c, Tpl(ThoiTrang.AO), c.Epoch + 2000); c.Bag.Add(a); g.Equip(a);
            var m = ThoiTrang.Make(c, Tpl(ThoiTrang.MU), c.Epoch + 2000); c.Bag.Add(m);
            var q = ThoiTrang.Make(c, Tpl(ThoiTrang.QUAN)); c.Bag.Add(q);
            StringAssert.Contains("còn", ThoiTrang.ExpText(m, c.Epoch)); Assert.AreEqual("vĩnh viễn", ThoiTrang.ExpText(q, c.Epoch));
            for (int i = 0; i < 300; i++) g.Tick(0.05);
            Assert.IsNull(c.Equip[ThoiTrang.AO], "ngoại trang đang mặc hết hạn thì mất");
            Assert.IsFalse(c.Bag.Contains(m), "ngoại trang trong túi hết hạn thì mất");
            Assert.IsTrue(c.Bag.Contains(q), "món vĩnh viễn còn");
            Assert.AreEqual(base0, g.Player.Look.Gear.ArmorLook, "hết hạn thì về hình đồ thật"); Assert.IsNull(g.Player.Look.Gear.ArmorBase);
        }

        [Test]
        public void QuaBaiSuMacThangKhongChiemTui()
        {
            var g = NewGame(); var c = g.C; c.Sect = "vodang"; int bag = c.Bag.Count; double nid = c.NextId;
            typeof(Game).GetMethod("TtSectGift", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(g, new object[] { "vodang" });
            Assert.AreEqual("109_74", c.Equip[ThoiTrang.AO]?.T); Assert.AreEqual("108_74", c.Equip[ThoiTrang.MU]?.T);
            Assert.IsNull(c.Equip[ThoiTrang.AO].Exp, "quà bái sư vĩnh viễn"); Assert.AreEqual(bag, c.Bag.Count); Assert.AreEqual(nid, c.NextId);
            Assert.IsNull(ThoiTrang.SectGift("ngami", 1), "Nga Mi không có bản dáng nam");
            Assert.IsNotNull(ThoiTrang.SectGift("ngami", 3));
        }

        [Test]
        public void TuAoMuaLayRaThuVao()
        {
            var g = NewGame(); var c = g.C; c.Money = 1e9;
            Assert.IsTrue(g.TtLogin()); Assert.IsFalse(g.TtLogin(), "chỉ phát một lần");
            Assert.AreEqual(1, g.GoodsHave(ThoiTrang.BOX, true)); Assert.AreEqual(1, c.Mats[ThoiTrang.KeyUl(1)], "học sẵn Sơ chiến");
            // Vé Tiếu Y: Vàng 1.000, Bạc 100, Đồng 10
            c.Mats[Shops.MatKey(ThoiTrang.VE_VANG, false)] = 3; c.Mats[Shops.MatKey(ThoiTrang.VE_DONG, true)] = 1;
            Assert.IsTrue(g.UseGoods(ThoiTrang.VE_VANG)); Assert.IsTrue(g.UseGoods(ThoiTrang.VE_VANG)); Assert.IsTrue(g.UseGoods(ThoiTrang.VE_VANG)); Assert.IsTrue(g.UseGoods(ThoiTrang.VE_DONG));
            Assert.AreEqual(3010, g.TtPoints);
            var x = ThoiTrang.COATS.First(k => k.Body == 1 && k.Sell[0] > 0 && k.Sell[2] > 0 && k.Charm > 0);
            // 1 Tuần: hạn 7 ngày, không lưu
            var w = g.TtBuy(x.Idx, 0); Assert.IsNotNull(w); Assert.AreEqual(c.Epoch + 7 * ThoiTrang.DAY_MS, w.Exp.Value, 1); Assert.IsFalse(g.TtOwned(x.Idx));
            Assert.AreEqual(3010 - x.Sell[0], g.TtPoints);
            Assert.IsNotNull(g.TtStoreWhy(w), "món có hạn không lưu được");
            double charm0 = g.TtCharm;
            // Vĩnh cửu: lưu vào tủ, nhận bản 30 ngày
            var v = g.TtBuy(x.Idx, 2); Assert.IsNotNull(v); Assert.IsTrue(g.TtOwned(x.Idx)); Assert.AreEqual(c.Epoch + 30 * ThoiTrang.DAY_MS, v.Exp.Value, 1);
            Assert.AreEqual(charm0 + x.Charm, g.TtCharm, "món lưu trong tủ cộng mị lực");
            Assert.IsNotNull(g.TtBuyWhy(x.Idx, 2), "đã lưu thì không mua vĩnh cửu lần nữa");
            // Lấy ra không giới hạn lần, mỗi lần trả PopPrice vàng, hạn 30 ngày
            double money = c.Money; var p1 = g.TtPop(x.Idx); var p2 = g.TtPop(x.Idx);
            Assert.IsNotNull(p1); Assert.IsNotNull(p2); Assert.AreEqual(money - 2 * TrangBiBo.Money(x.Pop), c.Money, 1e-6); Assert.AreEqual(true, p1.Bind);
            // Thu vào: món vĩnh viễn có trong bảng tủ áo
            var y = ThoiTrang.COATS.First(k => k.Body == 1 && k.Idx != x.Idx && !g.TtOwned(k.Idx));
            var it = ThoiTrang.Make(c, Jx2Items.Get(y.T)); c.Bag.Add(it);
            Assert.IsTrue(g.TtStore(it)); Assert.IsTrue(g.TtOwned(y.Idx)); Assert.IsFalse(c.Bag.Contains(it));
            Assert.IsNotNull(g.TtStoreWhy(ThoiTrang.Make(c, Jx2Items.Get(y.T))), "đã thu rồi");
        }

        [Test]
        public void NguCacVaTiemPhai()
        {
            Assert.AreEqual(1200, Shops.LsTOf(ThoiTrang.VIP_AH)); Assert.AreEqual(400, Shops.LsTOf(ThoiTrang.KHIEM_VU)); Assert.AreEqual(200, Shops.LsTOf(ThoiTrang.HL_Y));
            Assert.AreEqual("Kỳ Trân Các", Shops.NguCacTab(ThoiTrang.VIP_TKH)); Assert.AreEqual("Tình Duyên", Shops.NguCacTab(ThoiTrang.HL_TS));
            foreach (var id in ThoiTrang.GOODS) { Assert.IsNotNull(ItemLooks.Goods(id), id); Assert.IsTrue(Shops.Usable(id), id); Assert.IsTrue(Shops.HELD.Contains(id), id); }
            Assert.IsFalse(Shops.NGU_CAC_GOODS.Contains(ThoiTrang.BOX), "tủ áo không bán"); Assert.IsFalse(Shops.NGU_CAC_GOODS.Contains(ThoiTrang.VE_VANG), "vé không bán ở Ngự Các");
            var g = NewGame(); var c = g.C;
            // Gói VIP: lưu ba món của bộ vào tủ
            c.Mats[Shops.MatKey(ThoiTrang.VIP_AH, false)] = 1; Assert.IsTrue(g.UseGoods(ThoiTrang.VIP_AH));
            foreach (var i in ThoiTrang.VipIdx(ThoiTrang.VIP_AH)) if (ThoiTrang.Coat(i, 1) != null) Assert.IsTrue(g.TtOwned(i), "idx " + i);
            // Khiêm Vũ: món dáng 1 hạn 30 ngày
            c.Mats[Shops.MatKey(ThoiTrang.KHIEM_VU, true)] = 1; Assert.IsTrue(g.UseGoods(ThoiTrang.KHIEM_VU));
            var kv = c.Bag.Last(ThoiTrang.Is); Assert.AreEqual("109_505", kv.T); Assert.AreEqual(c.Epoch + 30 * ThoiTrang.DAY_MS, kv.Exp.Value, 1);
            // NPC phái mới: Mai Bất Dung (Côn Lôn), Phương Thất Phật (Minh Giáo) bày nón, áo phái giá 1 vàng
            var s = g.ShopOf("jx509_yq"); Assert.IsNotNull(s); CollectionAssert.AreEquivalent(new[] { "108_530", "109_530" }, s.Wares.Select(x => x.T));
            Assert.AreEqual(TrangBiBo.Money(1), s.Wares[0].Price);
        }

        [Test]
        public void MiLucChinCap()
        {
            Assert.AreEqual(9, ThoiTrang.CHARM_LV.Length);
            Assert.AreEqual(0, ThoiTrang.CharmLevel(4999)); Assert.AreEqual(1, ThoiTrang.CharmLevel(5000)); Assert.AreEqual(8, ThoiTrang.CharmLevel(305000));
            Assert.AreEqual("Yểu Điệu Thục Nữ", ThoiTrang.CharmName(1, true)); Assert.AreEqual("Duy Ngã Độc Tôn", ThoiTrang.CharmName(8, false));
            Assert.Greater(ThoiTrang.COATS.Where(x => x.Body == 1).Sum(x => x.Charm), 10000, "Charm theo bảng client");
        }

        [Test]
        public void UanLinhQuyDoiVaThem()
        {
            // Quy đổi (tài liệu mục 9): trị bảng chia 10 nhân FIXED_K 0,6; Liệt Nham cấp 1 (dòng 264 cấp 2, +15) ra +9 Sức mạnh, Sơ chiến +1
            var ln = ThoiTrang.UlOfT("150_1"); Assert.AreEqual("tt_quan", ln.Slot); Assert.AreEqual(1, ln.Lvl);
            var e = ThoiTrang.UlEffect(ln); Assert.AreEqual(1, e.Count); Assert.AreEqual("coluc", e[0].K); Assert.AreEqual(9, e[0].V);
            var sc = ThoiTrang.UlEffect(ThoiTrang.Ul(1)); Assert.AreEqual("allPot5", sc[0].K); Assert.AreEqual(1, sc[0].V);
            var g = NewGame(); var c = g.C; c.Money = 1e9;
            var q = ThoiTrang.Make(c, Tpl(ThoiTrang.QUAN)); c.Bag.Add(q); g.Equip(q);
            double pot0 = Chars.CalcStats(c).Pot[System.Array.IndexOf(Attrs.ATTR_IDS, "coluc")];
            Assert.IsNotNull(g.TtUlBuyWhy("150_1"), "thiếu Cổ Linh Thạch");
            c.Mats[Shops.MatKey(TrangBiBo.CO_LINH, true)] = 80;
            Assert.IsTrue(g.TtUlBuy("150_1")); Assert.IsTrue(g.TtUlBuy("150_1")); Assert.AreEqual(2, g.TtUlHave(ln.Idx)); Assert.AreEqual(0, g.CoLinhHave());
            Assert.IsNotNull(g.TtUlAttachWhy(c.Equip[ThoiTrang.AO] ?? ThoiTrang.Make(c, Tpl(ThoiTrang.AO)), ln.Idx), "uẩn linh quần không thêu lên áo");
            Assert.IsTrue(g.TtUlAttach(q, ln.Idx)); Assert.AreEqual(ln.Idx, q.Ul); Assert.AreEqual(1, g.TtUlHave(ln.Idx));
            Assert.AreEqual(pot0 + 9, Chars.CalcStats(c).Pot[System.Array.IndexOf(Attrs.ATTR_IDS, "coluc")], 1e-9, "uẩn linh cộng tiềm năng như dòng đồ");
            // Lưu phối phương cấp 1: 10 vàng; lấy ngoại trang ra khỏi tủ kèm phối phương
            double m0 = c.Money; Assert.IsTrue(g.TtUlLearn(ln.Idx)); Assert.AreEqual(m0 - TrangBiBo.Money(10), c.Money, 1e-6); Assert.IsTrue(g.TtUlLearned(ln.Idx));
            var x = ThoiTrang.COATS.First(k => k.Body == 1 && Jx2Items.Get(k.T)?.Slot == ThoiTrang.QUAN); c.Mats[ThoiTrang.KeyCoat(x.Idx)] = 1;
            var p = g.TtPop(x.Idx, ln.Idx); Assert.IsNotNull(p); Assert.AreEqual(ln.Idx, p.Ul); Assert.AreEqual(9, p.Affix[0].V);
            // Lưu, nạp lại giữ uẩn linh
            var d = SaveFile.Parse(SaveFile.Serialize(c), c.Epoch); Assert.AreEqual(ln.Idx, d.Equip[ThoiTrang.QUAN].Ul); Assert.AreEqual(9, d.Equip[ThoiTrang.QUAN].Affix[0].V);
            // Uẩn linh cấp 2 trở lên cần Khắc bản để lưu phối phương (chưa có nguồn)
            var l2 = ThoiTrang.ULS.First(u => u.Lvl == 2); c.Mats[ThoiTrang.KeyUlN(l2.Idx)] = 1; StringAssert.Contains("Khắc bản", g.TtUlLearnWhy(l2.Idx));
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
