// Vòng TK1 (docs/thiet-ke/kiem-dang-yen-van.md mục 11): dữ liệu lật bài và rương của phó bản Vạn Kiếm Trũng theo server
// (settings/static_script/missions/cangjianshanzhuang/), cho phó bản riêng làm sau Kiếm Đãng Yến Vân. Kiểm tổng trọng số, cột khóa,
// món có id của game thì có thẻ món, giày có mẫu Kim Xà thì có trong bảng Kim Xà, hai món Thiết Tinh mới nhập.
using System.Linq;
using LacKiem.Data;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class VanKiemTrungCardsTests
    {
        [Test]
        public void NhipVaTongTrongSo()
        {
            Assert.AreEqual(8, VanKiemTrungCards.CARDS); Assert.AreEqual(1, VanKiemTrungCards.PAID_TKL); Assert.AreEqual(4, VanKiemTrungCards.CARD_STAGE);
            Assert.AreEqual(4, VanKiemTrungCards.YIN_PER_STAGE); Assert.AreEqual(1, VanKiemTrungCards.YIN_TKL); Assert.AreEqual(3, VanKiemTrungCards.BOX_STAGES);
            // Lá rút trên N_MAX_RAND_RATE 10000, hai bảng đều đủ 10000 nên lá nào cũng ra món; Rương Bạc tổng 100000, Rương Đồng mỗi ải 100
            Assert.AreEqual(VanKiemTrungCards.CARD_W, VanKiemTrungCards.Total(VanKiemTrungCards.FREE));
            Assert.AreEqual(VanKiemTrungCards.CARD_W, VanKiemTrungCards.Total(VanKiemTrungCards.PAID));
            Assert.AreEqual(VanKiemTrungCards.YIN_W, VanKiemTrungCards.Total(VanKiemTrungCards.YIN));
            Assert.AreEqual(0, VanKiemTrungCards.TONG[0].Length);
            for (int i = 1; i <= VanKiemTrungCards.BOX_STAGES; i++) Assert.AreEqual(VanKiemTrungCards.TONG_W, VanKiemTrungCards.Total(VanKiemTrungCards.TONG[i]), "Rương Đồng ải " + i);
            Assert.AreEqual(new[] { 27, 32, 32 }, new[] { VanKiemTrungCards.FREE.Length, VanKiemTrungCards.PAID.Length, VanKiemTrungCards.YIN.Length });
            CollectionAssert.AreEqual(new double[] { 0, 2000000, 2500000, 3000000, 3500000 }, VanKiemTrungCards.STAGE_XP);
        }

        [Test]
        public void MonTheoBangServer()
        {
            // Lá miễn phí: Thiết Tinh cấp 2 trọng số 550 (5,5%), khóa; không có Thương Hải Châu (khác JD_free1)
            var tt2 = VanKiemTrungCards.FREE.Single(x => x.P == 30534);
            Assert.IsTrue(tt2.Id == VanSuc.THIET_TINH_2 && tt2.W == 550 && tt2.Bind);
            foreach (var t in new[] { VanKiemTrungCards.FREE, VanKiemTrungCards.PAID, VanKiemTrungCards.YIN }) Assert.IsFalse(t.Any(x => x.D == 102), "không có châu");
            // Lá trả phí: Huân chương anh hùng 1, 2, 4, 10 cái, trọng số 1506, 500, 100, 123, khóa; món khác không khóa
            var hc = VanKiemTrungCards.PAID.Where(x => x.P == 30499).ToArray();
            CollectionAssert.AreEqual(new double[] { 1, 2, 4, 10 }, hc.Select(x => x.N)); CollectionAssert.AreEqual(new double[] { 1506, 500, 100, 123 }, hc.Select(x => x.W));
            Assert.IsTrue(hc.All(x => x.Bind && x.Id == VanSuc.HUAN_CHUONG));
            Assert.IsTrue(VanKiemTrungCards.PAID.Where(x => x.P != 30499).All(x => !x.Bind), "lá trả phí chỉ khóa Huân chương");
            // Lá miễn phí: khoáng và giày không khóa (cột bind trống), còn lại khóa
            foreach (var x in VanKiemTrungCards.FREE) Assert.AreEqual(!(x.P == 30536 || x.P == 30537 || x.G == 0), x.Bind, x.Name);
            // Rương Bạc: Huân chương 15060, 5000, 1000, 1230 (khóa), Thiên Môn Kim Lệnh báo toàn server
            CollectionAssert.AreEqual(new double[] { 15060, 5000, 1000, 1230 }, VanKiemTrungCards.YIN.Where(x => x.P == 30499).Select(x => x.W));
            Assert.IsTrue(VanKiemTrungCards.YIN.Single(x => x.P == 30370).Global);
            // Rương Đồng ải 1: Mảnh Tu Chân Yếu Quyết 10, Thiết Tinh cấp 1, 2, 3 là 40, 30, 20
            CollectionAssert.AreEqual(new double[] { 10, 40, 30, 20 }, VanKiemTrungCards.TONG[1].Select(x => x.W));
        }

        [Test]
        public void IdGameCoTheMon()
        {
            var all = VanKiemTrungCards.FREE.Concat(VanKiemTrungCards.PAID).Concat(VanKiemTrungCards.YIN).Concat(VanKiemTrungCards.TONG.SelectMany(t => t)).ToArray();
            foreach (var x in all)
            {
                if (x.Id != null) Assert.IsNotNull(ItemLooks.Goods(x.Id), x.Name + ": id " + x.Id + " không có thẻ món");
                if (x.Kx != null) Assert.IsNotNull(KimXa.Piece(x.Kx), x.Name + ": mẫu Kim Xà " + x.Kx);
                Assert.IsFalse(x.Id != null && x.Kx != null, x.Name + ": món hàng hay đồ Kim Xà, không cả hai");
            }
            // Cùng vật phẩm g, d, p thì cùng id game
            foreach (var grp in all.GroupBy(x => (x.G, x.D, x.P))) Assert.AreEqual(1, grp.Select(x => x.Id ?? "").Distinct().Count(), grp.First().Name);
            // Món game đã có: Tu Chân Yếu Quyết, Bạch Câu Hoàn, Đại Bạch Câu hoàn, Đại Nhân sâm, Huân chương, ba Thiết Tinh, Lôi Hổ Tinh Phách, Thiên Môn Kim Lệnh, hai Đại Hồng Bao trống, Băng Tinh Thạch, hai loại khoáng, Thiên Lý Truyền Âm Phù Chỉ, Tứ Linh Quy Nguyên Đơn, Bồi Nguyên Đơn (Kinh mạch); giày Kim Xà 1 sao
            var ids = all.Where(x => x.Id != null).Select(x => x.Id).Distinct().ToArray();
            CollectionAssert.AreEquivalent(new[] { Jx2Books.K_TU_CHAN, Economy.PILL, Economy.PILL_DAI, Jx2Books.K_SAM_DAI, VanSuc.HUAN_CHUONG, VanKiemTrungCards.TT1, VanSuc.THIET_TINH_2, VanKiemTrungCards.TT3, TrangBiBoCt.LHTP, TrangBiBo.KIM, TrangBiBo.HB_TRONG, TrangBiBoCt.BKHB_TRONG,
                "hat_bo_de_binh_dan", "hat_bo_de_vang", "hat_ho_lo", MonPhoBan.TUI_TIEN, MonPhoBan.BACH_CAU_TIEN, MonPhoBan.MANH_THIEN_MON, MonPhoBan.MANH_TU_CHAN,
                MonPhoBan.BANG_TINH, MonPhoBan.KHOANG_TTT, MonPhoBan.KHOANG_LLT, LatVat.PHU, KinhMach.TU_LINH, KinhMach.BOI_NGUYEN }, ids);

        }

        [Test]
        public void ThietTinhCap1Cap3()
        {
            var t1 = ItemLooks.Goods(VanKiemTrungCards.TT1); var t3 = ItemLooks.Goods(VanKiemTrungCards.TT3);
            Assert.IsTrue(t1 != null && t1.Name == "Thiết Tinh cấp 1" && Jx2Goods.Cell(t1.Art) == 54);
            Assert.IsTrue(t3 != null && t3.Name == "Thiết Tinh cấp 3" && Jx2Goods.Cell(t3.Art) == 55);
            CollectionAssert.Contains(Shops.HELD, VanKiemTrungCards.TT1); CollectionAssert.Contains(Shops.HELD, VanKiemTrungCards.TT3);
            // Chưa có công dụng trong game (dưỡng thành Kim Xà chưa làm)
            StringAssert.Contains("bản sau", Shops.UseLine(VanKiemTrungCards.TT1, false));
        }
    }
}
