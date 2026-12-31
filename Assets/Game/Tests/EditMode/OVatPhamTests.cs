// Hàng ô phím tắt vật phẩm (Data/OVatPham.cs, Sim/Game.OVatPham.cs; docs/thiet-ke/giao-dien/hud.md mục 8): gán, gỡ, đổi chỗ, dùng món từ ô qua
// lệnh công khai như Túi đồ (thuốc theo luật uống mới, có giãn cách khi PK), hết món thì ô mờ mà vẫn giữ gán, save bản 29 lên 30. Phím 1 tới 8,
// ô 1, ô 2 mặc định là thuốc nhanh sinh lực, nội lực như hai nút thuốc cũ (chủ dự án chốt 29/12/2026), save bản 30 lên 31.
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
    public class OVatPhamTests
    {
        const double NOW = 1767229200000;

        static Game NewG(string sect = "tanthu", string branch = "")
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Lvl = 40; c.Sect = sect; c.Branch = branch;
            return new Game(c, 1);
        }

        [Test]
        public void NhanVatMoiCoThuocNhanhO1O2()
        {
            var g = NewG();
            CollectionAssert.AreEqual(new[] { OVatPham.QUICK_HP, OVatPham.QUICK_MP, "", "", "", "", "", "" }, g.C.ItemBar);
            // Phím 1 tới 8 hàng số, không trùng phím tắt chiêu
            CollectionAssert.AreEqual(new[] { "1", "2", "3", "4", "5", "6", "7", "8" }, OVatPham.KEYS);
            foreach (var k in OVatPham.KEYS) CollectionAssert.DoesNotContain(Game.HOTKEYS, k);
        }

        /// <summary>Ô thuốc nhanh uống như hai nút thuốc cũ: tự chọn bình (dòng đúng nhu cầu rồi dòng cả hai), số lượng là Chars.PotQuick, lý do theo lời cũ</summary>
        [Test]
        public void ThuocNhanhNhuNutCu()
        {
            var g = NewG(); var p = g.Player; var c = g.C;
            Assert.AreEqual(Chars.PotQuick(c, "hp"), g.ObCount(0)); Assert.AreEqual(Chars.PotQuick(c, "mp"), g.ObCount(1));
            Assert.IsFalse(g.ObUse(0), "sinh lực đầy thì không uống"); Assert.AreEqual("Sinh lực đang đầy.", g.ObUseWhy(0));
            double n0 = c.Pots["hp"][0]; p.Hp = 1;
            var want = g.PotNext("hp"); Assert.AreEqual(want, g.ObQuickPot("hp"), "tranh ô là bình sẽ uống");
            Assert.IsTrue(g.ObUse(0)); Assert.AreEqual(n0 - 1, c.Pots["hp"][0]); Assert.IsTrue(p.Buffs.Any(b => b.Id == "thuoc-hp"));
            // Hết bình sinh lực thì uống bình cả hai như nút cũ
            c.Pots["hp"][0] = 0; c.Pots["hm"][1] = 2; p.Buffs.Clear(); p.Hp = 1;
            Assert.AreEqual(2, g.ObCount(0)); Assert.IsTrue(g.ObUse(0)); Assert.AreEqual(1, c.Pots["hm"][1]);
            // Hết sạch: ô giữ gán, số 0, báo hết thuốc
            c.Pots["hm"][1] = 0; p.Buffs.Clear(); p.Hp = 1;
            Assert.AreEqual(0, g.ObCount(0)); Assert.IsFalse(g.ObUse(0)); StringAssert.StartsWith("Hết thuốc sinh lực", g.ObUseWhy(0));
            Assert.AreEqual(OVatPham.QUICK_HP, g.ObKey(0)); Assert.AreEqual(("hp", 0), g.ObQuickPot("hp"));
            // Ô nội lực
            p.Mp = 0; Assert.IsTrue(g.ObUse(1)); Assert.IsTrue(p.Buffs.Any(b => b.Id == "thuoc-mp"));
            // Gỡ rồi gán lại được, chuyển sang ô khác được
            Assert.IsTrue(g.ObClear(0)); Assert.IsTrue(g.ObSet(4, OVatPham.QUICK_HP)); Assert.AreEqual(4, g.ObSlotOf(OVatPham.QUICK_HP));
        }

        [Test]
        public void GanGoDoiCho()
        {
            var g = NewG(); string hp = OVatPham.PotKey("hp", 0), mp = OVatPham.PotKey("mp", 0);
            double rev = g.Rev;
            Assert.IsNull(g.ObSetWhy(0, hp)); Assert.IsTrue(g.ObSet(0, hp)); Assert.AreEqual(hp, g.ObKey(0)); Assert.AreNotEqual(rev, g.Rev, "gán phải tăng Rev");
            Assert.IsTrue(g.ObSet(1, Economy.PILL)); Assert.AreEqual(Economy.PILL, g.ObKey(1));
            // Một món một ô: gán lại vào ô khác là chuyển chỗ
            Assert.IsTrue(g.ObSet(5, hp)); Assert.AreEqual("", g.ObKey(0)); Assert.AreEqual(hp, g.ObKey(5)); Assert.AreEqual(5, g.ObSlotOf(hp));
            // Ô đang có món khác thì bị thay
            Assert.IsTrue(g.ObSet(5, mp)); Assert.AreEqual(mp, g.ObKey(5)); Assert.AreEqual(-1, g.ObSlotOf(hp));
            Assert.IsTrue(g.ObSwap(1, 5)); Assert.AreEqual(mp, g.ObKey(1)); Assert.AreEqual(Economy.PILL, g.ObKey(5));
            Assert.IsFalse(g.ObSwap(2, 2)); Assert.IsFalse(g.ObSwap(-1, 2)); Assert.IsFalse(g.ObSwap(2, OVatPham.N));
            Assert.IsTrue(g.ObClear(1)); Assert.AreEqual("", g.ObKey(1)); Assert.IsFalse(g.ObClear(1), "ô đã trống");
            // Không gán được: ô ngoài hàng, khóa trống, món không có nút Dùng, bình không có trong bảng, món phải chọn thêm ở thẻ
            Assert.IsFalse(g.ObSet(OVatPham.N, mp)); Assert.IsFalse(g.ObSet(-1, mp));
            Assert.IsNotNull(g.ObSetWhy(0, "")); Assert.IsNotNull(g.ObSetWhy(0, null));
            Assert.IsNotNull(g.ObSetWhy(0, "khong_co_mon_nay")); Assert.IsNotNull(g.ObSetWhy(0, OVatPham.PotKey("hp", 9))); Assert.IsNotNull(g.ObSetWhy(0, "pot:xx:0"));
            Assert.IsNotNull(g.ObSetWhy(0, WeaponKf.TAY_TUY), "Tẩy Tủy chọn tiềm năng ở thẻ món");
            Assert.IsNotNull(g.ObSetWhy(0, Shops.BAG_EXT_ITEM));
            Assert.IsTrue(OVatPham.Bindable(OVatPham.PotKey("cc", 0)), "Cửu Chuyển gán được");
            Assert.IsTrue(OVatPham.Bindable(TuiQua.ID), "Túi Quà Võ Lâm gán được");
        }

        [Test]
        public void DungThuocTuOVaHetMon()
        {
            var g = NewG(); var p = g.Player; var c = g.C;
            c.Pots["hp"][0] = 2; g.ObSet(2, OVatPham.PotKey("hp", 0));
            Assert.AreEqual(2, g.ObCount(2));
            Assert.IsNotNull(g.ObUseWhy(2), "sinh lực đầy thì chưa uống"); Assert.IsFalse(g.ObUse(2)); Assert.AreEqual(2, c.Pots["hp"][0]);
            p.Hp = 1;
            Assert.IsTrue(g.ObUse(2)); Assert.AreEqual(1, c.Pots["hp"][0]); Assert.IsTrue(p.Buffs.Any(b => b.Id == "thuoc-hp"), "uống qua luật thuốc mới: hồi dần");
            Assert.IsTrue(g.ObUse(2)); Assert.AreEqual(0, c.Pots["hp"][0]);
            // Hết món: ô vẫn giữ gán, số 0, báo không còn
            Assert.AreEqual(OVatPham.PotKey("hp", 0), g.ObKey(2)); Assert.AreEqual(0, g.ObCount(2));
            StringAssert.StartsWith("Không còn Kim Sáng Tán", g.ObUseWhy(2)); Assert.IsFalse(g.ObUse(2));
            // Mua lại thì ô dùng tiếp được
            c.Pots["hp"][0] = 1; Assert.IsTrue(g.ObUse(2));
            // Ô trống
            Assert.IsNotNull(g.ObUseWhy(7)); Assert.IsFalse(g.ObUse(7));
        }

        [Test]
        public void ThuocTuOGianCachKhiPk()
        {
            // Tân Thủ không bật PK được: dùng nhân vật đã nhập môn như PotsTests
            var g = NewG("thieulam", "jx2"); var p = g.Player; var c = g.C;
            c.Pots["hp"][2] = 4; g.ObSet(0, OVatPham.PotKey("hp", 2));
            // Đánh quái: không giãn cách, uống liền được
            p.Hp = 1; Assert.IsTrue(g.ObUse(0)); p.Hp = 1; Assert.IsTrue(g.ObUse(0)); Assert.AreEqual(0, g.PotCdLeft("hp"));
            // Bật PK: bình cấp 3 đặt giãn cách 180 giây, ô báo đúng lý do của PotWhy
            g.SetPkMode("chien1"); Assert.IsTrue(g.PotPk);
            p.Hp = 1; Assert.IsTrue(g.ObUse(0)); Assert.AreEqual(180, g.PotCdLeft("hp"));
            p.Hp = 1; Assert.IsFalse(g.ObUse(0)); Assert.AreEqual(g.PotWhy("hp", 2), g.ObUseWhy(0)); StringAssert.Contains("giãn cách khi PK", g.ObUseWhy(0));
            Assert.AreEqual(1, c.Pots["hp"][2], "giãn cách thì không mất bình");
        }

        [Test]
        public void DungMonHangTuO()
        {
            var g = NewG(); var c = g.C;
            g.ObSet(1, Economy.PILL); Assert.AreEqual(0, g.ObCount(1));
            Assert.IsNotNull(g.ObUseWhy(1)); Assert.IsFalse(g.ObUse(1));
            c.Mats[Shops.MatKey(Economy.PILL, true)] = 1; c.Mats[Shops.MatKey(Economy.PILL, false)] = 1;
            Assert.AreEqual(2, g.ObCount(1), "gộp phần khóa và phần thường");
            Assert.IsNull(g.ObUseWhy(1)); Assert.IsTrue(g.ObUse(1));
            Assert.AreEqual(0, g.GoodsHave(Economy.PILL, true), "dùng viên khóa trước như Túi đồ"); Assert.AreEqual(1, g.GoodsHave(Economy.PILL, false));
            Assert.IsTrue(g.ObUse(1)); Assert.AreEqual(0, g.ObCount(1)); Assert.AreEqual(Economy.PILL, g.ObKey(1), "hết món vẫn giữ gán");
        }

        /// <summary>
        /// Ô giữ chiêu (chủ dự án chốt 31/12/2026, như F1 tới F8 của JX2): gán được chiêu chủ động đã học, không gán tâm pháp, đòn thường, chiêu lạ;
        /// ra chiêu do UI gọi App.UseSkillId nên ObUse trả false; quên chiêu thì ô mờ mà vẫn giữ gán; lưu, nạp lại giữ khóa chiêu
        /// </summary>
        [Test]
        public void GanChieuVaoO()
        {
            var g = NewG(); Assert.IsTrue(g.TestBoost("vodang")); var c = g.C;
            var act = g.MySkills.First(s => s.Kind != "passive" && s.Id != g.BasicId && g.Slottable(s.Id));
            string key = OVatPham.SkillKey(act.Id);
            Assert.IsTrue(OVatPham.IsSkill(key, out var sid)); Assert.AreEqual(act.Id, sid); Assert.IsTrue(OVatPham.Known(key));
            Assert.IsNull(g.ObSetWhy(2, key)); Assert.IsTrue(g.ObSet(2, key)); Assert.AreEqual(key, g.ObKey(2));
            Assert.AreEqual(1, g.ObCount(2)); Assert.AreEqual(act.Name, g.ObName(key)); Assert.IsNull(g.ObUseWhy(2));
            Assert.IsFalse(g.ObUse(2), "ra chiêu qua App.UseSkillId, không qua ObUse");
            // Đòn thường, tâm pháp, chiêu không có trong bảng
            StringAssert.Contains("đòn thường", g.ObSetWhy(3, OVatPham.SkillKey(g.BasicId)));
            var pas = g.MySkills.FirstOrDefault(s => s.Kind == "passive");
            if (pas != null) StringAssert.Contains("tâm pháp", g.ObSetWhy(3, OVatPham.SkillKey(pas.Id)));
            Assert.IsFalse(OVatPham.IsSkill("chieu:khong_co_chieu_nay", out _)); Assert.IsNotNull(g.ObSetWhy(3, "chieu:khong_co_chieu_nay"));
            // Lưu, nạp lại giữ khóa chiêu
            var d = SaveFile.Parse(SaveFile.Serialize(c), NOW); Assert.IsNotNull(d); Assert.AreEqual(key, d.ItemBar[2]);
            // Quên chiêu: ô mờ (đếm 0), bấm báo lý do, vẫn giữ gán
            c.Skills[act.Id] = 0;
            Assert.AreEqual(0, g.ObCount(2)); StringAssert.Contains(act.Name, g.ObUseWhy(2) ?? ""); Assert.AreEqual(key, g.ObKey(2));
        }

        [Test]
        public void LuuVaNapLai()
        {
            var g = NewG(); var c = g.C;
            g.ObSet(0, OVatPham.PotKey("mp", 1)); g.ObSet(7, Economy.PILL);
            var js = SaveFile.Serialize(c); StringAssert.Contains("\"itemBar\":[\"pot:mp:1\",\"nhanh:mp\",\"\",\"\",\"\",\"\",\"\",\"bach_cau_hoan\"]", js);
            var d = SaveFile.Parse(js, NOW);
            Assert.IsNotNull(d); CollectionAssert.AreEqual(c.ItemBar, d.ItemBar); Assert.AreEqual(js, SaveFile.Serialize(d));
        }

        /// <summary>
        /// Bản 29 lên 30 lên 31: save cũ chưa có hàng ô thì nạp lên với thuốc nhanh ở ô 1, ô 2, còn lại trống; hàng ô dị dạng thì dọn về tám ô, bỏ
        /// khóa lạ và khóa trùng
        /// </summary>
        [Test]
        public void Ban30SaveCuNapDuoc()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot());
            var j = JObject.Parse(Json.Stringify(c)); j["v"] = 29.0; j.Remove("itemBar");
            var d = SaveFile.Parse(Json.Stringify(j), NOW);
            Assert.IsNotNull(d, "nạp save bản 29"); Assert.AreEqual(Chars.SAVE_V, d.V);
            CollectionAssert.AreEqual(OVatPham.New(), d.ItemBar);
            var g = new Game(d, 1); Assert.IsTrue(g.ObSet(3, OVatPham.PotKey("hp", 0)));

            var k = JObject.Parse(Json.Stringify(d));
            k["itemBar"] = JArray.Parse("[\"pot:hp:0\", 5, \"khong_co\", \"pot:hp:0\", \"pot:hp:99\", \"bach_cau_hoan\", null, \"\", \"thua\", \"thua2\"]");
            var e = SaveFile.Parse(Json.Stringify(k), NOW);
            CollectionAssert.AreEqual(new[] { "pot:hp:0", "", "", "", "", "bach_cau_hoan", "", "" }, e.ItemBar);
            k["itemBar"] = "x"; var f = SaveFile.Parse(Json.Stringify(k), NOW);
            Assert.AreEqual(OVatPham.N, f.ItemBar.Count); Assert.IsTrue(f.ItemBar.All(x => x == ""));
            // Nhân vật thiếu hẳn hàng ô (dựng tay) thì Game tự dựng hàng ô mặc định
            d.ItemBar = null; var h = new Game(d, 1); Assert.AreEqual(OVatPham.QUICK_HP, h.ObKey(0)); Assert.AreEqual(OVatPham.N, d.ItemBar.Count);
        }

        /// <summary>
        /// Bản 30 lên 31: hàng ô chưa có thuốc nhanh thì đặt vào ô 1, ô 2 khi ô đó còn trống; người chơi đã đặt món khác vào ô đó hay đã có thuốc
        /// nhanh ở ô khác thì để nguyên
        /// </summary>
        [Test]
        public void Ban31DatThuocNhanhMacDinh()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot());
            var j = JObject.Parse(Json.Stringify(c)); j["v"] = 30.0;
            j["itemBar"] = JArray.Parse("[\"\", \"\", \"\", \"\", \"\", \"\", \"\", \"\"]");
            var d = SaveFile.Parse(Json.Stringify(j), NOW);
            Assert.AreEqual(Chars.SAVE_V, d.V); CollectionAssert.AreEqual(OVatPham.New(), d.ItemBar);
            j["itemBar"] = JArray.Parse("[\"bach_cau_hoan\", \"\", \"\", \"\", \"\", \"nhanh:mp\", \"\", \"pot:hp:0\"]");
            var e = SaveFile.Parse(Json.Stringify(j), NOW);
            CollectionAssert.AreEqual(new[] { "bach_cau_hoan", "", "", "", "", "nhanh:mp", "", "pot:hp:0" }, e.ItemBar);
            // Bản 31 đã gỡ thuốc nhanh thì nạp lại vẫn trống (chỉ đặt lúc nâng bản)
            var k = JObject.Parse(Json.Stringify(d)); k["itemBar"] = JArray.Parse("[\"\", \"\", \"\", \"\", \"\", \"\", \"\", \"\"]");
            Assert.IsTrue(SaveFile.Parse(Json.Stringify(k), NOW).ItemBar.All(x => x == ""));
        }
    }
}
