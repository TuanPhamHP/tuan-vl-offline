// Chỉ số chịu ảnh hưởng cường hóa (chủ dự án 29/12/2026, docs/thiet-ke/gia-cho-cuong-hoa.md): thẻ đồ in "hiện tại (gốc)", bảng Thợ rèn in mức
// tăng lên cấp kế tiếp; trang sức không cường hóa, không hiện +N. Số tính ở Items.Jx2At, EnhAt, EnhNextGain, PlusOf, PlusTag; test dựng món
// bằng tay nên không cần bảng mẫu Jx2Data.
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class CuongHoaChiSoTests
    {
        static Item Vk(double plus) => new Item { Id = 1, Slot = "weapon", T = "x", Lvl = 70, PMin = 140, PMax = 172, Plus = plus, Affix = new List<Affix>() };
        static Item Giap(double plus) => new Item { Id = 2, Slot = "armor", T = "y", Lvl = 70, PDef = 18, MDef = 18, Plus = plus, Affix = new List<Affix>() };

        [Test]
        public void VuKhi_GocVaHienTai_KhopCongThuc()
        {
            // Nhân dồn 1%, 1%, 3%, 4% của bốn cấp đầu, làm tròn xuống mỗi cấp: 140 ra 141, 142, 146, 151; 172 ra 173, 174, 179, 186
            var it = Vk(4); var now = Items.Jx2At(it, it.Plus); var o = Items.Jx2At(it, 0);
            Assert.AreEqual(140, o.PMin); Assert.AreEqual(172, o.PMax);
            Assert.AreEqual(151, now.PMin); Assert.AreEqual(186, now.PMax);
            // Jx2Of là Jx2At ở cấp đang có, hàm thuần không đổi món
            var j = Items.Jx2Of(it); Assert.AreEqual(now.PMin, j.PMin); Assert.AreEqual(now.PMax, j.PMax); Assert.AreEqual(4, it.Plus);
            var e = Items.EnhAt(it, 4); Assert.AreEqual(151, e.PMin); Assert.AreEqual(186, e.PMax); Assert.AreEqual(0, e.Atk);
        }

        [Test]
        public void Giap_CongThangDiem()
        {
            // Giáp cộng thẳng điểm phòng: 2 + 3 + 3 + 6 = 14 ở +4
            var it = Giap(4);
            Assert.AreEqual(18, Items.Jx2At(it, 0).PDef); Assert.AreEqual(32, Items.Jx2At(it, 4).PDef); Assert.AreEqual(32, Items.Jx2Of(it).MDef);
        }

        [Test]
        public void MucTangLenCapKe_Dung()
        {
            // Vũ khí +4 lên +5 nhân thêm 5%: 151 ra 158, 186 ra 195
            var d = Items.EnhNextGain(Vk(4)).Value;
            Assert.AreEqual(7, d.PMin); Assert.AreEqual(9, d.PMax); Assert.AreEqual(0, d.PDef);
            // Mức tăng bằng chênh giữa hai cấp kề nhau ở mọi cấp
            for (int p = 0; p < 20; p++)
            {
                var it = Vk(p); var g = Items.EnhNextGain(it).Value;
                Assert.AreEqual(Items.Jx2At(it, p + 1).PMax - Items.Jx2At(it, p).PMax, g.PMax);
            }
            // Giáp +4 lên +5 cộng 8 điểm mỗi loại phòng
            var a = Items.EnhNextGain(Giap(4)).Value; Assert.AreEqual(8, a.PDef); Assert.AreEqual(8, a.MDef); Assert.AreEqual(0, a.PMax);
            // Đã tối đa thì không có mức tăng: vũ khí +20, trang sức +15
            Assert.IsNull(Items.EnhNextGain(Vk(20)));
            Assert.IsNull(Items.EnhNextGain(new Item { Id = 3, Slot = "ring", Plus = 15, Affix = new List<Affix>() }));
        }

        [Test]
        public void DoLopNen_NhanPlusMul()
        {
            // Đồ lớp nền không có chỉ số JX2: công lực nhân PlusMul (vũ khí +3 là 1,05), làm tròn như thẻ đồ
            var it = new Item { Id = 4, Slot = "weapon", Atk = 100, Plus = 3, Affix = new List<Affix>() };
            Assert.AreEqual(100, Items.EnhAt(it, 0).Atk); Assert.AreEqual(105, Items.EnhAt(it, 3).Atk);
            Assert.AreEqual(Js.Round(100 * Items.PlusMul(4, true)) - 105, Items.EnhNextGain(it).Value.Atk);
            Assert.AreEqual(0, Items.EnhAt(it, 3).PMax);
        }

        [Test]
        public void TrangSuc_AnCapCuongHoa_VuKhiGiapNhuCu()
        {
            // Trang sức không cường hóa được (chủ dự án chốt 29/12/2026): +11 trong save giữ dữ liệu nhưng không hiện ở tên, không có mức tăng,
            // số gốc tính ở +0, giá Chợ như +0, bot bày bán luôn +0
            var ring = new Item { Id = 5, Slot = "ring", T = "r", Lvl = 70, Atk = 50, Hp = 100, Plus = 11, Affix = new List<Affix>() };
            var old = new Item { Id = 6, Slot = "pendant", Lvl = 40, Hp = 80, Plus = 6, Affix = new List<Affix>() };
            Assert.IsTrue(Items.IsJewel(ring)); Assert.IsTrue(Items.IsJewel(old), "ngọc bội cũ cũng là trang sức");
            Assert.AreEqual(0, Items.PlusOf(ring)); Assert.AreEqual("", Items.PlusTag(ring)); Assert.AreEqual("", Items.PlusTag(old));
            Assert.AreEqual(11, ring.Plus, "giữ dữ liệu trong save");
            Assert.IsNull(Items.EnhNextGain(ring)); Assert.IsNull(Items.EnhNextGain(new Item { Id = 7, Slot = "ring", Affix = new List<Affix>() }));
            Assert.AreEqual(Items.EnhAt(ring, 0).Atk, Items.EnhAt(ring, 11).Atk); Assert.AreEqual(100, Items.EnhAt(ring, 11).Hp);
            var r0 = new Item { Id = 5, Slot = "ring", T = "r", Lvl = 70, Atk = 50, Hp = 100, Plus = 0, Affix = new List<Affix>() };
            Assert.AreEqual(Game.MarketPrice(r0), Game.MarketPrice(ring), "giá Chợ trang sức không nhân hệ số cường hóa");
            Assert.AreEqual(0, LacKiem.Data.GiaCho.RollPlus(ring, 0.9999999), "bot không gieo +N cho trang sức");
            // Vũ khí, giáp như cũ
            var vk = Vk(4); var gp = Giap(4);
            Assert.IsFalse(Items.IsJewel(vk)); Assert.IsFalse(Items.IsJewel(gp));
            Assert.AreEqual(" +4", Items.PlusTag(vk)); Assert.AreEqual(4, Items.PlusOf(gp)); Assert.AreEqual("", Items.PlusTag(Vk(0)));
            Assert.IsNotNull(Items.EnhNextGain(vk)); Assert.AreEqual(32, Items.EnhAt(gp, gp.Plus).PDef);
            Assert.AreEqual(13, LacKiem.Data.GiaCho.RollPlus(vk, 0.9999999)); Assert.AreEqual(LacKiem.Data.GiaCho.RollPlus(0.5), LacKiem.Data.GiaCho.RollPlus(gp, 0.5));
            Assert.Greater(Game.MarketPrice(Vk(10)), Game.MarketPrice(Vk(0)), "vũ khí vẫn nhân hệ số cường hóa");
        }
    }
}
