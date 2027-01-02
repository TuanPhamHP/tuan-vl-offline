// Phúc Lợi, mục Tiêu Linh Thạch (docs/thiet-ke/phuc-loi.md mục 8, chủ dự án chốt 29/12/2026): bảng số, chỉ linh thạch thường tiêu ở
// Ngự Các mới đếm, một lần tiêu cộng cả hai bộ đếm, mốc đạt, nhận, nhận lại bị từ chối, qua ngày và qua tháng thì quà chưa nhận tự vào
// hành trang, chọn thú hiếm, đủ nhóm thì ra Mảnh Thú Cưỡi, save bản 28 nạp được.
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Save;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class TieuLinhThachTests
    {
        /// <summary>00:00 GMT+7 của một ngày (số ngày như Economy.DayOf); D30 là 30/12/2026, D31 là 31/12/2026, J01 là 1/1/2027</summary>
        static double DayStart(double day) => day * 86400e3 - Economy.TZ_OFFSET_H * 3600e3;
        const double D30 = 20817, D31 = 20818, J01 = 20819;

        static Game NewGame(double lvl = 30)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Lvl = lvl; c.Xp = 0; c.LsK = 0; c.LsT = 0; c.Epoch = DayStart(D30) + 3600e3;
            var g = new Game(c, 1); Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = lvl; c.Epoch = DayStart(D30) + 3600e3; return g;
        }

        /// <summary>Đặt đồng hồ nhân vật tới giờ h của ngày day rồi chạy một nhịp (Tick xét làm mới)</summary>
        static void GoTo(Game g, double day, double h = 1) { g.C.Epoch = DayStart(day) + h * 3600e3; g.Tick(0.05); }

        static double Locked(Game g, string id) => g.GoodsHave(id, true);

        [Test]
        public void BangSo()
        {
            CollectionAssert.AreEqual(new double[] { 50, 100, 500, 1000, 2000, 5000, 10000, 30000, 50000, 100000 }, TieuLinhThach.DAY.Select(x => x.At).ToArray(), "mốc ngày");
            CollectionAssert.AreEqual(new double[] { 100, 500, 1000, 2000, 5000, 10000, 20000, 50000, 150000, 300000, 900000, 1500000, 3000000 }, TieuLinhThach.MONTH.Select(x => x.At).ToArray(), "mốc tháng");
            CollectionAssert.AreEqual(new double[] { 4500, 7500, 15000, 22500, 37500, 60000, 60000, 60000, 0, 0 }, TieuLinhThach.DAY.Select(x => x.XpPerLvl).ToArray(), "kinh nghiệm mốc ngày nhân 15 so với thiết kế (chủ dự án chốt 29/12/2026)");
            CollectionAssert.AreEqual(new double[] { 10000, 20000, 30000, 50000, 80000, 120000, 200000, 300000, 0, 0, 0, 0, 0 }, TieuLinhThach.MONTH.Select(x => x.XpPerLvl).ToArray(), "kinh nghiệm mốc tháng nhân 10 so với thiết kế");
            // Linh thạch khóa mốc ngày nhân 1,5 so với thiết kế (cả ngày 1.000 thành 1.500); mốc tháng 10.000, 20.000, 50.000 thêm 1.000, 2.000,
            // 5.000 theo bảng chủ dự án chốt khoảng 14:15 ngày 29/12/2026
            CollectionAssert.AreEqual(new double[] { 75, 75, 300, 300, 300, 450, 0, 0, 0, 0 }, TieuLinhThach.DAY.Select(x => x.LsK).ToArray());
            CollectionAssert.AreEqual(new double[] { 150, 450, 450, 0, 750, 1000, 2000, 5000, 0, 0, 0, 0, 0 }, TieuLinhThach.MONTH.Select(x => x.LsK).ToArray());
            Assert.AreEqual(1500, TieuLinhThach.DAY.Sum(x => x.LsK)); Assert.AreEqual(9800, TieuLinhThach.MONTH.Sum(x => x.LsK));
            double N(TltGift[] gs, string id) => gs.Sum(x => x.Goods.Where(e => e.Id == id).Sum(e => e.N));
            Assert.AreEqual(3, N(TieuLinhThach.DAY, Welfare.SEED_NHO)); Assert.AreEqual(3, N(TieuLinhThach.DAY, Welfare.SEED_TRUNG));
            Assert.AreEqual(12, N(TieuLinhThach.DAY, ThuongHai.TKL)); Assert.AreEqual(10, N(TieuLinhThach.DAY, ThongThien.TTL));
            Assert.AreEqual(2, N(TieuLinhThach.DAY, LatVat.QC_DAI)); Assert.AreEqual(2, N(TieuLinhThach.DAY, LatVat.QC_HH));
            Assert.AreEqual(4, N(TieuLinhThach.MONTH, TrangBiBo.KIM)); Assert.AreEqual(5, N(TieuLinhThach.MONTH, TrangBiBo.CANG));
            Assert.AreEqual(2, N(TieuLinhThach.MONTH, LatVat.QC_HH)); Assert.AreEqual(9, N(TieuLinhThach.MONTH, LatVat.QC_DAI));
            // Các mốc chủ dự án chốt lại, đúng từng món và thứ tự
            (string, double)[] Gs(TltGift x) => x.Goods.Select(e => (e.Id, e.N)).ToArray();
            CollectionAssert.AreEqual(new[] { (ThuongHai.TKL, 5.0), (ThongThien.TTL, 5.0), (NangDong.SEED_LON, 2.0) }, Gs(TieuLinhThach.DAY[3]), "ngày 1.000");
            CollectionAssert.AreEqual(new[] { (LatVat.QC_DAI, 2.0), (ThuongHai.TKL, 5.0), (ThongThien.TTL, 5.0) }, Gs(TieuLinhThach.DAY[4]), "ngày 2.000");
            CollectionAssert.AreEqual(new[] { (LatVat.QC_HH, 2.0), (ThaiDich.DO, 50.0) }, Gs(TieuLinhThach.DAY[5]), "ngày 5.000 (50 Công Đồ thêm ngày 01/01/2027)");
            // Chủ dự án 01/01/2027: kinh nghiệm mốc ngày từ 500, mốc tháng từ 1.000 nhân 2
            CollectionAssert.AreEqual(new double[] { 1, 1, 2, 2, 2, 2, 4, 8, 1, 1 }, TieuLinhThach.DAY.Select(x => x.XpK).ToArray(), "hệ số kinh nghiệm mốc ngày");
            CollectionAssert.AreEqual(new double[] { 1, 1, 2, 2, 2, 2, 2, 2, 1, 1, 1, 1, 1 }, TieuLinhThach.MONTH.Select(x => x.XpK).ToArray(), "hệ số kinh nghiệm mốc tháng");
            // Chủ dự án 01/01/2027: Hộp Hên Xui của Sự kiện tháng ở mốc ngày và mốc tháng
            CollectionAssert.AreEqual(new double[] { 10, 20, 100, 200, 300, 500, 500, 500, 500, 500 }, TieuLinhThach.DAY.Select(x => x.Boxes).ToArray(), "hộp sự kiện mốc ngày");
            CollectionAssert.AreEqual(new double[] { 0, 0, 20, 40, 50, 200, 500, 700, 500, 500, 0, 500, 500 }, TieuLinhThach.MONTH.Select(x => x.Boxes).ToArray(), "hộp sự kiện mốc tháng");
            CollectionAssert.AreEqual(new[] { (TrangBiBo.KIM, 1.0), (LatVat.QC_DAI, 2.0), (ThuongHai.TKL, 5.0), (ThongThien.TTL, 5.0) }, Gs(TieuLinhThach.MONTH[5]), "tháng 10.000");
            CollectionAssert.AreEqual(new[] { (TrangBiBo.CANG, 1.0), (LatVat.QC_HH, 1.0), (LatVat.QC_DAI, 2.0), (TieuLinhThach.TNDD, 1.0) }, Gs(TieuLinhThach.MONTH[6]), "tháng 20.000");
            CollectionAssert.AreEqual(new[] { (TrangBiBo.CANG, 1.0), (LatVat.QC_HH, 1.0), (LatVat.QC_DAI, 2.0), (TieuLinhThach.DNDD, 1.0) }, Gs(TieuLinhThach.MONTH[7]), "tháng 50.000");
            // Chủ dự án 02/01/2027: mốc ngày 1 vạn, 3 vạn và mốc tháng 15 vạn, 30 vạn, 90 vạn nối cuối bảng
            string ns = MonPhoBan.NHAN_SAM_VO, td = TieuLinhThach.TGDD;
            // Chủ dự án 03/01/2027 bổ sung bốn mốc vạn ngày: Nhân Sâm (Vô) +1/+1/+1/+2, 3 vạn Tiểu Ngộ Đạo Đan, 5 vạn Đại Ngộ Đạo Đan, 10 vạn Túi Uẩn Linh cấp 7
            CollectionAssert.AreEqual(new[] { (ThaiDich.DO, 100.0), (ns, 1.0) }, Gs(TieuLinhThach.DAY[6]), "ngày 1 vạn");
            CollectionAssert.AreEqual(new[] { (ThaiDich.DO, 200.0), (ns, 2.0), (TieuLinhThach.TNDD, 1.0) }, Gs(TieuLinhThach.DAY[7]), "ngày 3 vạn");
            CollectionAssert.AreEqual(new[] { (ns, 2.0), (TieuLinhThach.DNDD, 1.0) }, Gs(TieuLinhThach.DAY[8]), "ngày 5 vạn");
            CollectionAssert.AreEqual(new[] { (ns, 4.0), (ThoiTrang.UlTc(7), 1.0) }, Gs(TieuLinhThach.DAY[9]), "ngày 10 vạn");
            // Cùng ngày bổ sung: Nhân Sâm (Vô) +2/+3/+3/+4/+5, 50 Phiếu Đổi Ngoại Trang mỗi mốc từ 15 vạn; 15 vạn thêm Túi Uẩn Linh cấp 6
            string pn = PhongHoa.PHIEU;
            CollectionAssert.AreEqual(new[] { (ns, 7.0), (TrangBiBo.KIM, 1.0), (TrangBiBo.CANG, 1.0), (td, 1.0), (ThoiTrang.UlTc(6), 1.0), (pn, 50.0) }, Gs(TieuLinhThach.MONTH[8]), "tháng 15 vạn");
            CollectionAssert.AreEqual(new[] { (ns, 13.0), (td, 2.0), (ThoiTrang.UlTc(6), 1.0), (pn, 50.0) }, Gs(TieuLinhThach.MONTH[9]), "tháng 30 vạn");
            CollectionAssert.AreEqual(new[] { (ns, 18.0), (td, 3.0), (ThoiTrang.UlTc(7), 1.0), (pn, 50.0) }, Gs(TieuLinhThach.MONTH[10]), "tháng 90 vạn");
            CollectionAssert.AreEqual(new double[] { 500, 500, 0, 500, 500 }, TieuLinhThach.MONTH.Skip(8).Select(x => x.Boxes).ToArray(), "hộp từ 15 vạn");
            CollectionAssert.AreEqual(new double[] { 15000, 30000, 90000, 0, 0 }, TieuLinhThach.MONTH.Skip(8).Select(x => x.Iron).ToArray(), "tinh thiết từ 15 vạn");
            Assert.IsTrue(TieuLinhThach.MONTH.Take(8).Concat(TieuLinhThach.DAY).All(x => x.Iron == 0), "mốc khác không có tinh thiết");
            Assert.AreEqual(("thien_ngo_dao_dan", 3), TheLuc.BagSplit(td), "đan 3 tiềm năng là Thiên Ngộ Đạo Đan Cực phẩm");
            Assert.AreEqual(3, TheLuc.Recipe("thien_ngo_dao_dan").Pts); Assert.IsTrue(TheLuc.Usable(td));
            // Ngộ Đạo Đan là món có sẵn: đan Tiểu Thế Giới trong túi, phẩm Cực phẩm, dùng điểm tiềm năng
            Assert.AreEqual(("tieu_ngo_dao_dan", 3), TheLuc.BagSplit(TieuLinhThach.TNDD)); Assert.AreEqual(("dai_ngo_dao_dan", 3), TheLuc.BagSplit(TieuLinhThach.DNDD));
            Assert.IsTrue(TheLuc.Usable(TieuLinhThach.TNDD) && TheLuc.Usable(TieuLinhThach.DNDD));
            Assert.IsTrue(TieuLinhThach.DAY.Take(8).All(x => x.Mounts == null && x.XpMin == 750000), "tối thiểu mốc ngày 50.000 nhân 15");
            Assert.IsTrue(TieuLinhThach.DAY.Skip(8).All(x => x.Mounts == null && x.XpPerLvl == 0 && x.XpMin == 0 && x.LsK == 0), "ngày 5 vạn, 10 vạn không kinh nghiệm theo cấp");
            Assert.IsTrue(TieuLinhThach.MONTH.Take(8).All(x => x.XpMin == 1000000), "tối thiểu mốc tháng 100.000 nhân 10");
            Assert.IsTrue(TieuLinhThach.MONTH.Skip(8).Take(3).All(x => x.XpPerLvl == 0 && x.LsK == 0 && x.Ph == 0 && x.Mounts == null), "ba mốc chục vạn không kinh nghiệm, linh thạch khóa, điểm Phong Hoa");
            Assert.IsTrue(TieuLinhThach.MONTH.Skip(11).All(x => x.XpPerLvl == 0 && x.LsK == 0 && x.Boxes == 500 && x.Ph == 500 && x.Mounts == null), "150 vạn, 300 vạn: món, 500 hộp, 500 điểm Phong Hoa");
            Assert.AreSame(TieuLinhThach.KY_THU, TieuLinhThach.MONTH[6].Mounts); Assert.AreSame(TieuLinhThach.THAN_THU, TieuLinhThach.MONTH[7].Mounts);
            Assert.AreEqual(2, TieuLinhThach.MONTH.Count(x => x.Mounts != null), "chỉ mốc 2 vạn, 5 vạn có thú");
            foreach (var id in TieuLinhThach.KY_THU.Concat(TieuLinhThach.THAN_THU)) Assert.IsNotNull(Mounts.Get(id), id);
            foreach (var gf in TieuLinhThach.DAY.Concat(TieuLinhThach.MONTH)) foreach (var (id, n) in gf.Goods) { Assert.IsNotNull(ItemLooks.Goods(id), id); Assert.IsTrue(n >= 1 && n == System.Math.Floor(n)); }
            Assert.AreEqual("2 vạn", TieuLinhThach.Short(20000)); Assert.AreEqual("5.000", TieuLinhThach.Short(5000)); Assert.AreEqual("90 vạn", TieuLinhThach.Short(900000));
        }

        [Test]
        public void MocNamVanVaTramVan()
        {
            // Chủ dự án 02/01/2027. Ngày 5 vạn, 10 vạn: 500 hộp, 1 và 2 Nhân Sâm (Vô), không kinh nghiệm, không linh thạch khóa
            var g = NewGame(30); var c = g.C; g.TltTestSpend(100000);
            double box = g.GoodsHave(SuKienThang.HOP, false), lv = c.Lvl, xp = c.Xp;
            Assert.IsTrue(g.TltClaim(false, 8)); Assert.IsTrue(g.TltClaim(false, 9));
            Assert.AreEqual(6, Locked(g, MonPhoBan.NHAN_SAM_VO)); Assert.AreEqual(box + 1000, g.GoodsHave(SuKienThang.HOP, false));
            Assert.AreEqual(1, g.GoodsHave(TieuLinhThach.DNDD, false), "Đại Ngộ Đạo Đan vào túi đúng khóa đan Tiểu Thế Giới");
            Assert.AreEqual(1, Locked(g, ThoiTrang.UlTc(7)), "Túi Uẩn Linh tự chọn cấp 7");
            Assert.IsTrue(c.Lvl == lv && c.Xp == xp && c.LsK == 0, "không kinh nghiệm, không linh thạch khóa");
            Assert.AreEqual(1L << 8 | 1L << 9, (long)c.Tlt.DayClaim, "bit 8, 9 nối cuối bảng");

            // Tháng 150 vạn, 300 vạn: Nhân Sâm (Vô), lệnh, hộp, Phiếu Đổi Ngoại Trang, điểm Phong Hoa, Thiên Ngộ Đạo Đan, Túi Linh thạch tự chọn cấp 8
            var h = NewGame(30); var d = h.C; h.TltTestSpend(3000000); double hb = h.GoodsHave(SuKienThang.HOP, false), ph = d.Mats[TrangSuc.K_PTS];
            Assert.IsTrue(h.TltClaim(true, 11)); Assert.IsTrue(h.TltClaim(true, 12));
            Assert.AreEqual(39, Locked(h, MonPhoBan.NHAN_SAM_VO)); Assert.AreEqual(2, Locked(h, TrangBiBo.KIM)); Assert.AreEqual(2, Locked(h, TrangBiBo.CANG));
            Assert.AreEqual(230, Locked(h, PhongHoa.PHIEU)); Assert.AreEqual(3, h.GoodsHave(TieuLinhThach.TGDD, false)); Assert.AreEqual(1, Locked(h, BatQuai.TC8));
            Assert.AreEqual(ph + 1000, d.Mats[TrangSuc.K_PTS], "điểm Phong Hoa"); Assert.AreEqual(hb + 1000, h.GoodsHave(SuKienThang.HOP, false));
            Assert.AreEqual(3L << 11, (long)d.Tlt.MonthClaim);
            Assert.AreEqual("150 vạn", TieuLinhThach.Short(1500000)); Assert.AreEqual("300 vạn", TieuLinhThach.Short(3000000));
        }

        [Test]
        public void MocVanVaChucVan()
        {
            // Mốc ngày 1 vạn gấp đôi kinh nghiệm mốc 5.000, 3 vạn gấp đôi 1 vạn, ở cả mức tối thiểu lẫn hệ số theo cấp
            var g = NewGame(30); var c = g.C;
            Assert.AreEqual(2 * g.TltXp(TieuLinhThach.DAY[5]), g.TltXp(TieuLinhThach.DAY[6])); Assert.AreEqual(2 * g.TltXp(TieuLinhThach.DAY[6]), g.TltXp(TieuLinhThach.DAY[7]));
            c.Lvl = 90; Assert.AreEqual(2 * g.TltXp(TieuLinhThach.DAY[5]), g.TltXp(TieuLinhThach.DAY[6])); Assert.AreEqual(4 * g.TltXp(TieuLinhThach.DAY[5]), g.TltXp(TieuLinhThach.DAY[7]));
            c.Lvl = 30;
            g.TltTestSpend(29999);
            Assert.AreEqual(TieuLinhThach.READY, g.TltState(false, 6)); Assert.AreEqual(TieuLinhThach.LOCKED, g.TltState(false, 7));
            g.TltTestSpend(1); double box = g.GoodsHave(SuKienThang.HOP, false);
            Assert.IsTrue(g.TltClaim(false, 6)); Assert.IsTrue(g.TltClaim(false, 7));
            Assert.AreEqual(300, Locked(g, ThaiDich.DO)); Assert.AreEqual(3, Locked(g, MonPhoBan.NHAN_SAM_VO)); Assert.AreEqual(box + 1000, g.GoodsHave(SuKienThang.HOP, false));
            Assert.AreEqual(1, g.GoodsHave(TieuLinhThach.TNDD, false), "Tiểu Ngộ Đạo Đan ở mốc 3 vạn");
            Assert.AreEqual(0, c.LsK, "hai mốc vạn không có linh thạch khóa");
            Assert.AreEqual(1L << 6 | 1L << 7, (long)c.Tlt.DayClaim, "bit 6, 7: bit của sáu mốc cũ giữ nguyên nghĩa");

            // Mốc tháng 15 vạn, 30 vạn, 90 vạn: Nhân Sâm (Vô), lệnh, Thiên Ngộ Đạo Đan, Túi Uẩn Linh tự chọn (bản khóa), không kinh nghiệm
            var h = NewGame(30); var d = h.C; h.TltTestSpend(900000);
            double lv = d.Lvl, xp = d.Xp, iron = d.Iron, hb = h.GoodsHave(SuKienThang.HOP, false);
            foreach (int i in new[] { 8, 9, 10 }) Assert.IsTrue(h.TltClaim(true, i), "mốc tháng " + i);
            Assert.AreEqual(38, Locked(h, MonPhoBan.NHAN_SAM_VO)); Assert.AreEqual(1, Locked(h, TrangBiBo.KIM)); Assert.AreEqual(1, Locked(h, TrangBiBo.CANG));
            Assert.AreEqual(6, h.GoodsHave(TieuLinhThach.TGDD, false), "Thiên Ngộ Đạo Đan vào túi đúng khóa đan Tiểu Thế Giới");
            Assert.AreEqual(2, Locked(h, ThoiTrang.UlTc(6))); Assert.AreEqual(1, Locked(h, ThoiTrang.UlTc(7)));
            Assert.AreEqual(150, Locked(h, PhongHoa.PHIEU)); Assert.AreEqual(iron + 135000, d.Iron, "tinh thiết 15.000 + 30.000 + 90.000");
            Assert.AreEqual(hb + 1000, h.GoodsHave(SuKienThang.HOP, false), "500 hộp ở 15 vạn và 30 vạn");
            Assert.IsTrue(d.Lvl == lv && d.Xp == xp, "ba mốc chục vạn không có kinh nghiệm");
            Assert.AreEqual(7L << 8, (long)d.Tlt.MonthClaim);
            Assert.IsTrue(h.Events.Any(e => e is LogEvent l && l.Text.Contains("Túi Uẩn Linh tự chọn cấp 7")), "nhật ký ghi tên túi");

            // Mở túi cấp 7: chọn một uẩn linh cấp 7 có tác dụng, vào ngăn Uẩn Linh của tủ áo; uẩn linh sai cấp bị từ chối
            string b7 = ThoiTrang.UlTc(7), b6 = ThoiTrang.UlTc(6);
            foreach (var slot in ThoiTrang.SLOTS) Assert.Greater(ThoiTrang.UlTcRows(7, slot).Count, 0, "cấp 7 có uẩn linh ở " + slot);
            var u7 = ThoiTrang.UlTcRows(7, ThoiTrang.AO)[0]; var u6 = ThoiTrang.UlTcRows(6, ThoiTrang.QUAN)[0];
            Assert.IsTrue(ThoiTrang.UlTcRows(7, ThoiTrang.AO).All(u => u.Lvl == 7 && u.Slot == ThoiTrang.AO && ThoiTrang.UlLive(u)));
            Assert.IsNotNull(h.TtUlTcWhy(b7, u6.Idx), "túi cấp 7 không cho uẩn linh cấp 6");
            Assert.IsTrue(h.TtUlTcOpen(b7, u7.Idx)); Assert.AreEqual(1, h.TtUlHave(u7.Idx)); Assert.AreEqual(0, h.GoodsHave(b7, true) + h.GoodsHave(b7, false));
            Assert.IsNotNull(h.TtUlTcWhy(b7, u7.Idx), "hết túi"); Assert.IsFalse(h.TtUlTcOpen(b7, u7.Idx)); Assert.AreEqual(1, h.TtUlHave(u7.Idx));
            Assert.IsTrue(h.TtUlTcOpen(b6, u6.Idx)); Assert.AreEqual(1, h.TtUlHave(u6.Idx));
            StringAssert.Contains("uẩn linh cấp 7", Shops.UseLine(b7, true));
        }

        [Test]
        public void ChiNguCacThuongMoiTinh()
        {
            var g = NewGame(); var c = g.C; c.LsT = 10000; c.LsK = 100000;
            string id = Welfare.SEED_NHO; double p = Shops.Good(Shops.Of(Shops.NGU_CAC), id).Price.Value;
            Assert.IsTrue(g.BuyGoods(Shops.NGU_CAC, id, 20));
            Assert.AreEqual(20 * p, g.TltSpent(false), "mua ở Ngự Các thường đếm vào ngày"); Assert.AreEqual(20 * p, g.TltSpent(true), "và vào tháng");
            Assert.IsTrue(g.BuyGoods(Shops.NGU_CAC_KHOA, id, 20));
            Assert.AreEqual(20 * p, g.TltSpent(false), "Ngự Các khóa không đếm");
            // Oẳn tù xì: thua cược linh thạch thường cũng không đếm
            double before = c.LsT; for (int i = 0; i < 40 && c.LsT >= before; i++) g.Rps("bua", 10, false);
            Assert.Less(c.LsT, 10000 - 20 * p + 1, "đã thua ít nhất một ván");
            Assert.AreEqual(20 * p, g.TltSpent(false), "tiền cược không đếm");
            // Dưới cấp mở không đếm
            var low = NewGame(5); low.C.LsT = 1000; Assert.IsTrue(low.BuyGoods(Shops.NGU_CAC, id, 5));
            Assert.AreEqual(0, low.TltSpent(false)); Assert.AreEqual(0, low.TltReady());
        }

        [Test]
        public void MocNhanVaNhanLai()
        {
            var g = NewGame(30); var c = g.C;
            g.TltTestSpend(500);
            CollectionAssert.AreEqual(new[] { 1, 1, 1, 0, 0, 0 }, Enumerable.Range(0, 6).Select(i => g.TltState(false, i)).ToArray(), "đạt ba mốc ngày đầu");
            Assert.AreEqual(TieuLinhThach.READY, g.TltState(true, 1)); Assert.AreEqual(TieuLinhThach.LOCKED, g.TltState(true, 2));
            Assert.AreEqual(5, g.TltReady(), "ba mốc ngày và hai mốc tháng chờ nhận");
            var gift = TieuLinhThach.DAY[2];
            Assert.AreEqual(750000 * 2, g.TltXp(gift), "15.000 × cấp 30 thấp hơn mức tối thiểu 750.000, mốc 500 nhân 2");
            Assert.AreEqual(750000, g.TltXp(TieuLinhThach.DAY[1]), "mốc 100 không nhân");
            double lv = c.Lvl, xp = c.Xp, box = g.GoodsHave(SuKienThang.HOP, false);
            Assert.IsTrue(g.TltClaim(false, 2));
            Assert.AreEqual(box + 100, g.GoodsHave(SuKienThang.HOP, false), "mốc ngày 500: 100 Hộp Hên Xui không khóa, không nhân ba");
            Assert.AreEqual(300, c.LsK); Assert.AreEqual(2, Locked(g, ThuongHai.TKL)); Assert.AreEqual(1, Locked(g, Jx2Books.K_TU_CHAN));
            Assert.AreEqual(0, g.GoodsHave(ThuongHai.TKL, false), "mọi món là bản khóa");
            Assert.IsTrue(c.Lvl > lv || c.Xp > xp, "có kinh nghiệm");
            Assert.AreEqual(TieuLinhThach.CLAIMED, g.TltState(false, 2));
            Assert.IsFalse(g.TltClaim(false, 2), "nhận lại bị từ chối"); Assert.AreEqual(300, c.LsK);
            Assert.IsFalse(g.TltClaim(false, 3), "chưa đạt mốc 1.000");
            Assert.AreEqual(2, g.TltClaimAll(false)); Assert.AreEqual(0, g.TltReadyOf(false));
            Assert.AreEqual(box + 130, g.GoodsHave(SuKienThang.HOP, false), "thêm 10 và 20 hộp của mốc ngày 50, 100");
            Assert.AreEqual(3, Locked(g, Welfare.SEED_NHO)); Assert.AreEqual(3, Locked(g, Welfare.SEED_TRUNG));
            // Cấp tối đa không có kinh nghiệm
            c.Lvl = World.LEVEL_MAX; Assert.AreEqual(0, g.TltXp(gift));
            c.Lvl = 70; Assert.AreEqual(15000 * 70 * 3 * 2, g.TltXp(gift), "cấp 60 tới 79 nhân 3, mốc 500 nhân 2");
        }

        [Test]
        public void QuaNgayQuaThangTuVaoHanhTrang()
        {
            var g = NewGame(30); var c = g.C;
            GoTo(g, D30); g.TltTestSpend(120);
            Assert.IsTrue(g.TltClaim(false, 0)); Assert.AreEqual(3, Locked(g, Welfare.SEED_NHO));
            double lsk = c.LsK;
            Assert.Greater(g.TltResetIn(false), 0); Assert.LessOrEqual(g.TltResetIn(false), 86400);
            g.Events.Clear(); GoTo(g, D31);
            Assert.AreEqual(3, Locked(g, Welfare.SEED_TRUNG), "mốc 100 chưa nhận tự vào hành trang khi qua ngày");
            Assert.AreEqual(3, Locked(g, Welfare.SEED_NHO), "mốc đã nhận không trao lại");
            Assert.AreEqual(lsk + 75, c.LsK);
            Assert.AreEqual(0, g.TltSpent(false), "bộ đếm ngày về 0"); Assert.AreEqual(120, g.TltSpent(true), "tháng chưa đổi thì giữ");
            Assert.AreEqual(TieuLinhThach.LOCKED, g.TltState(false, 0));
            Assert.IsTrue(g.Events.Any(e => e is LogEvent l && l.Text.Contains("chưa nhận đã tự vào hành trang")), "có dòng thông báo");
            Assert.AreEqual(TieuLinhThach.READY, g.TltState(true, 0), "mốc tháng 100 còn chờ");
            g.TltTestSpend(10); Assert.AreEqual(10, g.TltSpent(false)); Assert.AreEqual(130, g.TltSpent(true));
            Assert.LessOrEqual(g.TltResetIn(true), 86400, "31/12 còn dưới một ngày tới tháng sau");
            GoTo(g, J01);
            Assert.AreEqual(3 + 5, Locked(g, Welfare.SEED_NHO), "mốc tháng 100 tự vào hành trang khi qua ngày 1");
            Assert.AreEqual(0, g.TltSpent(true)); Assert.AreEqual(0, g.TltReady());
        }

        [Test]
        public void ChonThuVaManhThuCuoi()
        {
            var g = NewGame(30); g.TltTestSpend(20000);
            Assert.AreEqual(TieuLinhThach.READY, g.TltState(true, 6));
            Assert.IsNotNull(g.TltClaimWhy(true, 6, null), "phải chọn thú"); Assert.IsFalse(g.TltClaim(true, 6));
            Assert.IsFalse(g.TltClaim(true, 6, "ma30051"), "con của nhóm Thần Thú không chọn được ở mốc Kỳ Thú");
            Assert.AreEqual(6, g.TltClaimAll(true), "Nhận hết bỏ qua mốc cần chọn thú");
            Assert.IsTrue(g.TltClaim(true, 6, "ma223"));
            Assert.IsTrue(g.HasMount("ma223")); Assert.IsNull(g.MountExpire("ma223"), "vĩnh viễn");
            Assert.IsFalse(g.TltClaim(true, 6, "ma224"), "nhận lại bị từ chối");

            // Đủ cả nhóm Kỳ Thú thì mốc 2 vạn ra 1.000 Mảnh Thú Cưỡi khóa, không cần chọn
            var h = NewGame(30); foreach (var id in TieuLinhThach.KY_THU) h.GainMountTimed(id, 0);
            h.TltTestSpend(20000); Assert.IsNull(h.TltClaimWhy(true, 6, null));
            Assert.IsTrue(h.TltClaim(true, 6)); Assert.AreEqual(TieuLinhThach.SHARDS, Locked(h, LatVat.MANH_NGUA));

            // Long Mã có hạn 30 ngày chưa tính là có: chọn được, nhận xong thành vĩnh viễn
            var k = NewGame(30); k.GainMountTimed("ma30056", 30 * 86400);
            Assert.IsFalse(k.TltHasMount("ma30056")); k.TltTestSpend(50000);
            Assert.IsTrue(k.TltClaim(true, 7, "ma30056")); Assert.IsNull(k.MountExpire("ma30056")); Assert.IsTrue(k.TltHasMount("ma30056"));
            Assert.IsFalse(k.TltClaim(true, 7, "ma215"));

            // Qua tháng mà chưa chọn: tự lấy con đầu tiên chưa có của mỗi nhóm
            var m = NewGame(30); GoTo(m, D31); m.GainMountTimed(TieuLinhThach.KY_THU[0], 0); m.TltTestSpend(50000);
            GoTo(m, J01);
            Assert.IsTrue(m.TltHasMount(TieuLinhThach.KY_THU[1]), "Kỳ Thú: con đầu đã có nên lấy con thứ hai");
            Assert.IsTrue(m.TltHasMount(TieuLinhThach.THAN_THU[0]), "Thần Thú: con đầu tiên");
            Assert.AreEqual(1, Locked(m, TrangBiBo.KIM), "mọi mốc tháng tự vào hành trang"); Assert.AreEqual(2, Locked(m, TrangBiBo.CANG));
            // Mỗi loại Ngộ Đạo Đan một viên của mốc tháng 2 vạn, 5 vạn và một viên của mốc ngày 3 vạn, 5 vạn (bổ sung 03/01/2027), cùng tự vào hành trang
            Assert.AreEqual(2, m.GoodsHave(TieuLinhThach.TNDD, false)); Assert.AreEqual(2, m.GoodsHave(TieuLinhThach.DNDD, false));
        }

        [Test]
        public void MocChotLaiLuc1415()
        {
            // Mốc ngày 1.000, 2.000, 5.000 theo bảng chủ dự án chốt khoảng 14:15 ngày 29/12/2026
            var g = NewGame(30); var c = g.C; g.TltTestSpend(5000);
            foreach (int i in new[] { 3, 4, 5 }) Assert.IsTrue(g.TltClaim(false, i), "mốc ngày " + i);
            Assert.AreEqual(10, Locked(g, ThuongHai.TKL)); Assert.AreEqual(10, Locked(g, ThongThien.TTL)); Assert.AreEqual(2, Locked(g, NangDong.SEED_LON));
            Assert.AreEqual(2, Locked(g, LatVat.QC_DAI)); Assert.AreEqual(2, Locked(g, LatVat.QC_HH)); Assert.AreEqual(300 + 300 + 450, c.LsK);
            Assert.AreEqual(0, g.GoodsHave(ThuongHai.TKL, false) + g.GoodsHave(ThongThien.TTL, false) + g.GoodsHave(LatVat.QC_HH, false), "mọi món là bản khóa");

            // Mốc tháng 10.000, 20.000, 50.000: linh thạch khóa, lệnh, Quân Công, thú và Ngộ Đạo Đan
            var h = NewGame(30); var d = h.C; h.TltTestSpend(50000);
            Assert.IsTrue(h.TltClaim(true, 5)); Assert.AreEqual(1000, d.LsK);
            Assert.AreEqual(1, Locked(h, TrangBiBo.KIM)); Assert.AreEqual(2, Locked(h, LatVat.QC_DAI)); Assert.AreEqual(5, Locked(h, ThuongHai.TKL)); Assert.AreEqual(5, Locked(h, ThongThien.TTL));
            Assert.IsTrue(h.TltClaim(true, 6, TieuLinhThach.KY_THU[2])); Assert.AreEqual(3000, d.LsK);
            Assert.AreEqual(1, Locked(h, TrangBiBo.CANG)); Assert.AreEqual(1, Locked(h, LatVat.QC_HH)); Assert.AreEqual(4, Locked(h, LatVat.QC_DAI));
            Assert.AreEqual(1, h.GoodsHave(TieuLinhThach.TNDD, false), "Tiểu Ngộ Đạo Đan vào túi đúng khóa đan Tiểu Thế Giới");
            Assert.IsTrue(h.TltHasMount(TieuLinhThach.KY_THU[2]));
            Assert.IsTrue(h.TltClaim(true, 7, TieuLinhThach.THAN_THU[1])); Assert.AreEqual(8000, d.LsK);
            Assert.AreEqual(2, Locked(h, TrangBiBo.CANG)); Assert.AreEqual(2, Locked(h, LatVat.QC_HH)); Assert.AreEqual(6, Locked(h, LatVat.QC_DAI));
            Assert.AreEqual(1, h.GoodsHave(TieuLinhThach.DNDD, false)); Assert.IsTrue(h.TltHasMount(TieuLinhThach.THAN_THU[1]), "giữ thần thú");
            var bag = Chars.BagGoods(d); Assert.Contains(TieuLinhThach.TNDD, bag, "Túi đồ thấy Tiểu Ngộ Đạo Đan"); Assert.Contains(TieuLinhThach.DNDD, bag);
            Assert.IsTrue(h.Events.Any(e => e is LogEvent l && l.Text.Contains("Đại Ngộ Đạo Đan")), "nhật ký ghi tên đan");
        }

        [Test]
        public void SaveCuNapDuoc()
        {
            var g = NewGame(30); g.TltTestSpend(700); Assert.IsTrue(g.TltClaim(false, 0));
            string js = SaveFile.Serialize(g.C);
            var r = SaveFile.Parse(js, DayStart(D30)); Assert.IsNotNull(r);
            Assert.AreEqual(700, r.Tlt.DaySpent); Assert.AreEqual(700, r.Tlt.MonthSpent); Assert.AreEqual(1, r.Tlt.DayClaim, "giữ mốc đã nhận");
            // Bản 28 chưa có trường tlt: nạp được, hai bộ đếm từ 0
            var o = (Newtonsoft.Json.Linq.JObject)Json.ParseTree(js); o.Remove("tlt"); o["v"] = 28.0;
            var old = SaveFile.Parse(Json.Stringify(o), DayStart(D30));
            Assert.IsNotNull(old, "nạp bản 28"); Assert.AreEqual(Chars.SAVE_V, old.V); Assert.IsNotNull(old.Tlt);
            Assert.IsTrue(old.Tlt.DaySpent == 0 && old.Tlt.MonthSpent == 0 && old.Tlt.DayClaim == 0 && old.Tlt.MonthClaim == 0 && old.Tlt.Day == 0);
            var g2 = new Game(old, 1); g2.C.Epoch = DayStart(D30) + 3600e3; g2.Tick(0.05);
            Assert.AreEqual(0, g2.TltSpent(false)); Assert.AreEqual(0, g2.TltReady());
            // Dữ liệu dị dạng về 0, không làm hỏng save
            o["v"] = Chars.SAVE_V; o["tlt"] = "x"; Assert.AreEqual(0, SaveFile.Parse(Json.Stringify(o), DayStart(D30)).Tlt.DaySpent);
            o["tlt"] = new Newtonsoft.Json.Linq.JObject { ["daySpent"] = -5.0, ["dayClaim"] = 3.7 };
            var bad = SaveFile.Parse(Json.Stringify(o), DayStart(D30)); Assert.AreEqual(0, bad.Tlt.DaySpent); Assert.AreEqual(3, bad.Tlt.DayClaim);
        }
    }
}
