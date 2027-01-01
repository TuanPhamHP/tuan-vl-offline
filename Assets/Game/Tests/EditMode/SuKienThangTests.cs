// Sự kiện tháng (Data/SuKienThang.cs, Sim/Game.SuKienThang.cs; docs/thiet-ke/su-kien-thang.md)
using System;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class SuKienThangTests
    {
        bool jx2Was;
        [SetUp] public void Jx2() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;

        static double Ms(int y, int mo, int d) => new DateTimeOffset(y, mo, d, 12, 0, 0, TimeSpan.FromHours(7)).ToUnixTimeMilliseconds();
        static Game Hero(int month = 12)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 3);
            Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = 85; c.Epoch = Ms(2026, month, 15); g.Refresh(); return g;
        }
        static double Have(Game g, string id) => g.GoodsHave(id, true) + g.GoodsHave(id, false);
        static void Give(Game g, string id, double n) => g.C.Mats[Shops.MatKey(id, false)] = n;
        static void AtLienChi(Game g)
        {
            var n = World.Npc("jx200_lienchi"); Assert.IsNotNull(n, "Liên Chi ở Biện Kinh");
            g.Enter(n.Map, new Pt(n.X + 1, n.Y)); g.Player.X = g.Player.Px = n.X + 1; g.Player.Y = g.Player.Py = n.Y;
        }

        [Test]
        public void DuLieu()
        {
            // 12 tháng, 72 món, ô atlas 168 tới 239 theo thứ tự; tháng 12 là Giáng Sinh An Lành
            Assert.AreEqual(12, SuKienThang.MONTHS.Length); Assert.AreEqual(72, SuKienThang.MONTHS.Sum(m => m.Items.Length));
            CollectionAssert.AreEqual(Enumerable.Range(168, 72).ToArray(), SuKienThang.MONTHS.SelectMany(m => m.Items).Select(x => x.Cell).ToArray());
            Assert.AreEqual("Giáng Sinh An Lành", SuKienThang.Month(12).Name); Assert.AreEqual("skt_54", SuKienThang.Month(12).Cake(3));
            foreach (var kv in SuKienThang.LOOKS) { Assert.AreSame(kv.Value, ItemLooks.Goods(kv.Key), kv.Key); Assert.IsTrue(Shops.Usable(kv.Key), kv.Key); StringAssert.EndsWith(".", kv.Value.Desc, kv.Key); }
            // Phần giữ cộng phần bỏ ra đúng tổng nRate server: bảng 1 là 100, bảng 2 là 101
            Assert.AreEqual(100, SuKienThang.AWARD1.Sum(a => a.W) + SuKienThang.DROP1.Sum(d => d.W), 1e-9);
            // Bảng 1: danh vọng và điểm sư môn mỗi lần 6 (chủ dự án 28/12/2026). Chủ dự án 31/12/2026: sáu dòng kinh nghiệm JX2 thay bằng 16 dòng theo
            // phần trăm của cả bảng (tổng 36,4%), các dòng khác giữ tỉ lệ
            Assert.IsTrue(SuKienThang.AWARD1.Where(a => a.Fame > 0 || a.Sumon > 0).All(a => a.Fame + a.Sumon == 6));
            Assert.IsFalse(SuKienThang.AWARD1.Any(a => a.Xp > 0), "không còn kinh nghiệm JX2 quy đổi");
            double w1 = SuKienThang.AWARD1.Sum(a => a.W);
            double P1(Func<SktAward, bool> f) => SuKienThang.AWARD1.Where(f).Sum(a => a.W) / w1 * 100;
            Assert.AreEqual(3.1, P1(a => a.Pot == "mp:4"), 0.01, "Vạn Vật Quy Nguyên Đơn"); Assert.AreEqual(3.1, P1(a => a.Pot == "hp:4"), 0.01, "Hắc Ngọc Đoạn Tục Cao");
            Assert.AreEqual(3.1, P1(a => a.Pot == "hm:4"), 0.01, "Sinh Sinh Hóa Tán"); Assert.AreEqual(1.1, P1(a => a.Id == PotBags.CUU_CHUYEN), 0.01);
            Assert.AreEqual(6, P1(a => a.Id == Jx2Books.K_TU_CHAN), 0.01); Assert.AreEqual(3, P1(a => a.Id == WeaponKf.BAN_LONG), 0.01);
            Assert.AreEqual(2, P1(a => a.Id == TinhLuc.TIEU_HOAN), 0.01); Assert.AreEqual(0.5, P1(a => a.Id == BatQuai.TC_BAG[6]), 0.01);
            Assert.AreEqual(1, P1(a => a.Id == ThongThien.TTL), 0.01); Assert.AreEqual(1, P1(a => a.Id == ThuongHai.TKL), 0.01);
            Assert.AreEqual(6, P1(a => a.XpLv == 5000), 0.01); Assert.AreEqual(3, P1(a => a.XpLv == 7000), 0.01);
            Assert.AreEqual(1.5, P1(a => a.XpLv == 10000), 0.01); Assert.AreEqual(0.5, P1(a => a.XpLv == 20000), 0.01);
            Assert.AreEqual(0.5, P1(a => a.Id == LatVat.QC_VD), 0.01);
            Assert.AreEqual((2 + 1 * 36 / 36.4) / 98.9 * 100, P1(a => a.Id == LatVat.QC_HH), 1e-9, "Quân Công Huy Hoàng: dòng cũ 2 cộng dòng mới 1%");
            Assert.AreEqual(7 / 98.9 * 100, P1(a => a.Id == Economy.PILL), 1e-9, "Bạch Câu Hoàn giữ tỉ lệ cũ");
            Assert.AreEqual(101, SuKienThang.AWARD2.Sum(a => a.W) + SuKienThang.DROP2.Sum(d => d.W), 1e-9);
            foreach (var a in SuKienThang.AWARD1.Concat(SuKienThang.AWARD2).Concat(SuKienThang.MILESTONES.Select(m => m.A)).Concat(SuKienThang.GIFTS.SelectMany(x => x)))
            {
                if (a.Id != null) Assert.IsNotNull(ItemLooks.Goods(a.Id), a.Id);
                if (a.Pot != null) foreach (var part in a.Pot.Split(',')) { var kv = part.Split(':'); Assert.IsNotNull(Economy.POTS[kv[0]][int.Parse(kv[1])], a.Pot); }
            }
            // Kinh nghiệm dòng thưởng: 10 triệu JX2 bằng 2 × 500 × cấp (tỉ lệ Túi Quà); cấp tối đa thì 0
            Assert.AreEqual(1000 * 85, SuKienThang.Xp(10e6, 85), 1e-6); Assert.AreEqual(0, SuKienThang.Xp(20e6, World.LEVEL_MAX), 1e-9);
            // Kinh nghiệm cố định mỗi bánh (chủ dự án chốt 31/12/2026): dưới cấp 100 A, B 6.000 × cấp, C 12.000 × cấp; từ cấp 100 A, B 10.000 × cấp,
            // C 20.000 × cấp, nhân (1 + số lần trùng sinh / 100); cấp tối đa thì 0
            Assert.AreEqual(6000 * 85, SuKienThang.CakeXp(false, 85, 3), 1e-6, "dưới cấp 100 không tính trùng sinh");
            Assert.AreEqual(12000 * 99, SuKienThang.CakeXp(true, 99, 0), 1e-6);
            Assert.AreEqual(10000 * 100, SuKienThang.CakeXp(false, 100, 0), 1e-6);
            Assert.AreEqual(10000 * 110 * 1.05, SuKienThang.CakeXp(false, 110, 5), 1e-6);
            Assert.AreEqual(20000 * 120 * 2.5, SuKienThang.CakeXp(true, 120, 150), 1e-6, "trùng sinh vô hạn, 150 lần nhân 2,5");
            Assert.AreEqual(0, SuKienThang.CakeXp(true, World.LEVEL_MAX, 9), 1e-9);
            // Tiêu Dao Ngọc chỉ ở Ngự Các thường, 1 xu (2 linh thạch)
            Assert.AreEqual(2, Shops.ALL.First(s => s.Id == Shops.NGU_CAC).Goods.First(x => x.Id == SuKienThang.TDN).Price);
            Assert.IsFalse(Shops.ALL.First(s => s.Id == Shops.NGU_CAC_KHOA).Goods.Any(x => x.Id == SuKienThang.TDN));
        }

        [Test]
        public void HopDoiDungBanhVaSangThang()
        {
            var g = Hero(12); var c = g.C; var mo = g.SktNow; Assert.AreEqual(12, g.SktMonthNow);
            // Hộp: số server nhân 3; mở ra nguyên liệu của tháng (mỗi hộp 5 tới 20 cái) hay 2 tới 6 Ngọc Lười
            Assert.AreEqual(15, g.SktTestGive(5), 1e-9); Assert.AreEqual(15, Have(g, SuKienThang.HOP), 1e-9);
            Assert.IsNotNull(g.SktOpen(100)); Assert.AreEqual(0, Have(g, SuKienThang.HOP), 1e-9);
            double mats = Have(g, mo.Mat(1)) + Have(g, mo.Mat(2)) + Have(g, mo.Mat(3)) + Have(g, SuKienThang.TDN); Assert.That(mats, Is.InRange(15 * 2, 15 * 20));
            // Đổi ở Liên Chi: 3 + 3 nguyên liệu và 1 Tiêu Dao Ngọc mỗi bánh thường, bánh C 6 nguyên liệu 3 (server 10, 10, 20 Tiêu Dao Ngọc và 20;
            // chủ dự án hạ Tiêu Dao Ngọc 28/12/2026, nguyên liệu xuống 1/3 làm tròn xuống 01/01/2027), ra A hay B
            Assert.AreEqual(3, SuKienThang.EX_M1, 1e-9); Assert.AreEqual(3, SuKienThang.EX_M2, 1e-9); Assert.AreEqual(6, SuKienThang.EX_M3, 1e-9);
            StringAssert.Contains("Liên Chi", g.SktMakeWhy(false));
            AtLienChi(g);
            Give(g, mo.Mat(1), 300); Give(g, mo.Mat(2), 300); Give(g, mo.Mat(3), 100); Give(g, SuKienThang.TDN, 0);
            StringAssert.Contains(ItemLooks.Goods(SuKienThang.TDN).Name, g.SktMakeWhy(false)); Give(g, SuKienThang.TDN, 100);
            Assert.AreEqual(1, SuKienThang.EX_TDN, 1e-9);
            Assert.IsTrue(g.SktMake(false, 100)); Assert.AreEqual(100, Have(g, mo.Cake(1)) + Have(g, mo.Cake(2)), 1e-9);
            Assert.Greater(Have(g, mo.Cake(1)), 20); Assert.Greater(Have(g, mo.Cake(2)), 20);
            Assert.AreEqual(0, Have(g, mo.Mat(1)), 1e-9); Assert.AreEqual(0, Have(g, mo.Mat(2)), 1e-9); Assert.AreEqual(0, Have(g, SuKienThang.TDN), 1e-9);
            Assert.IsTrue(g.SktMake(true, 1)); Assert.AreEqual(1, Have(g, mo.Cake(3)), 1e-9); Assert.AreEqual(94, Have(g, mo.Mat(3)), 1e-9);
            // Bánh A: kinh nghiệm quy đổi, đếm số đã dùng; bánh C cần đủ 2.000 A và 2.000 B
            double xp0 = c.Xp, lv0 = c.Lvl; Assert.IsNotNull(g.SktUse(0, 1)); Assert.AreEqual(1, g.SktUsed(0), 1e-9); Assert.IsTrue(c.Lvl > lv0 || c.Xp > xp0);
            StringAssert.Contains("2.000", g.SktUseWhy(2) ?? "");
            c.Mats[SuKienThang.K_A] = 2000; c.Mats[SuKienThang.K_B] = 2000; c.Mats[SuKienThang.K_C] = 199;
            double ph = Math.Max(0, c.Mats[TrangSuc.K_PTS]); Assert.IsNotNull(g.SktUse(2, 1)); Assert.AreEqual(200, g.SktUsed(2), 1e-9);
            Assert.GreaterOrEqual(c.Mats[TrangSuc.K_PTS], ph + 2000, "mốc 200: 2.000 điểm Phong Hoa");
            // Chủ dự án 01/01/2027: quà 1.200 mỗi loại 1 tỉ kinh nghiệm, đứng đầu GIFTS; cờ đã lưu của quà 2.000 (bit 0) vẫn chỉ quà 2.000
            Assert.AreEqual(4, g.SktGiftsWaiting()); Assert.AreEqual(0, g.SktGiftNext());
            c.Mats[SuKienThang.K_GIFT] = 1; Assert.IsTrue(g.SktGiftTaken(2)); Assert.IsFalse(g.SktGiftTaken(0)); c.Mats[SuKienThang.K_GIFT] = 0;
            double xp12 = c.Xp, lv12 = c.Lvl; Assert.IsTrue(g.SktGift(0), g.SktGiftWhy(0)); Assert.IsTrue(c.Lvl > lv12 || c.Xp >= xp12 + 1e9 - 1);
            Assert.IsTrue(g.SktGift(1), g.SktGiftWhy(1)); Assert.IsTrue(g.SktGiftTaken(0) && g.SktGiftTaken(1)); Assert.AreEqual(2, g.SktGiftNext());
            // Quà dùng đủ 2.000 bánh A: mỗi tháng một lần
            // (chủ dự án đặt lại 28/12/2026): 500 danh vọng, 500 sư môn, 500 vàng, 3.000 Phong Hoa, 100 triệu kinh nghiệm, 10 Quân Công Huy Hoàng
            double fame = c.Fame, money = c.Money, hh = Have(g, LatVat.QC_HH), lvA = c.Lvl, xpA = c.Xp, td = Have(g, ThaiDich.DO);
            Assert.IsTrue(g.SktGift(2), g.SktGiftWhy(2)); Assert.AreEqual(fame + 500, c.Fame, 1e-6); StringAssert.Contains("đã nhận", g.SktGiftWhy(2));
            Assert.AreEqual(money + Economy.Vang(500), c.Money, 1e-6); Assert.AreEqual(hh + 10, Have(g, LatVat.QC_HH), 1e-9); Assert.IsTrue(c.Lvl > lvA || c.Xp > xpA + 1e6);
            // Quà 2.000 bánh B: 1 Thiên Môn Kim Lệnh, 1 Thiên Cang Lệnh, 100 triệu kinh nghiệm
            double kim = Have(g, TrangBiBo.KIM), cang = Have(g, TrangBiBo.CANG);
            Assert.IsTrue(g.SktGift(3), g.SktGiftWhy(3)); Assert.AreEqual(kim + 1, Have(g, TrangBiBo.KIM), 1e-9); Assert.AreEqual(cang + 1, Have(g, TrangBiBo.CANG), 1e-9);
            // Chủ dự án 31/12/2026: quà 2.000 mỗi loại thêm 100 Thái Dịch Hỗn Nguyên Công Đồ (đã nhận hai lần ở trên)
            Assert.AreEqual(td + 200, Have(g, ThaiDich.DO), 1e-9);
            // Quà 5.000 mỗi loại (nhận ở Liên Chi): 6 tỉ kinh nghiệm, 3 Quân Công Vinh Dự, 500 Thái Dịch Hỗn Nguyên Công Đồ
            Assert.AreEqual(-1, g.SktGiftNext()); StringAssert.Contains("5.000", g.SktGiftWhy(4) ?? "");
            c.Mats[SuKienThang.K_A] = 5000; Assert.AreEqual(4, g.SktGiftNext()); Assert.AreEqual(1, g.SktGiftsWaiting());
            double vd = Have(g, LatVat.QC_VD), td5 = Have(g, ThaiDich.DO);
            Assert.IsTrue(g.SktGift(4), g.SktGiftWhy(4)); Assert.AreEqual(vd + 3, Have(g, LatVat.QC_VD), 1e-9); Assert.AreEqual(td5 + 500, Have(g, ThaiDich.DO), 1e-9);
            Assert.IsFalse(g.SktGift(4)); Assert.IsTrue(g.SktGiftTaken(4)); Assert.IsFalse(g.SktGiftTaken(5));
            c.Mats[SuKienThang.K_B] = 5000; StringAssert.DoesNotContain("5.000", g.SktUseWhy(1) ?? "", "bánh B chưa chạm trần ở 5.000");
            Assert.IsTrue(g.SktGift(5), g.SktGiftWhy(5)); Assert.AreEqual(vd + 6, Have(g, LatVat.QC_VD), 1e-9); Assert.AreEqual(-1, g.SktGiftNext());
            // Chủ dự án 01/01/2027: trần bánh A, B 8.000 mỗi loại (bánh C giữ 5.000), quà 8.000 mỗi loại: 1 Lõi Luân Hồi, 15 Nhân Sâm (Vô), 50 Phiếu
            // Đổi Ngoại Trang
            Assert.AreEqual(8000, SuKienThang.MaxUse(0), 1e-9); Assert.AreEqual(8000, SuKienThang.MaxUse(1), 1e-9); Assert.AreEqual(5000, SuKienThang.MaxUse(2), 1e-9);
            StringAssert.Contains("8.000", g.SktGiftWhy(6) ?? "");
            c.Mats[SuKienThang.K_A] = SuKienThang.MAX_AB; c.Mats[SuKienThang.K_B] = SuKienThang.MAX_AB;
            StringAssert.Contains("8.000", g.SktUseWhy(0) ?? ""); StringAssert.Contains("8.000", g.SktUseWhy(1) ?? ""); Assert.AreEqual(2, g.SktGiftsWaiting());
            double loi = Have(g, "loi_luan_hoi"), sam = Have(g, MonPhoBan.NHAN_SAM_VO), phieu = Have(g, PhongHoa.PHIEU);
            Assert.IsTrue(g.SktGift(6), g.SktGiftWhy(6)); Assert.IsTrue(g.SktGift(7), g.SktGiftWhy(7)); Assert.AreEqual(-1, g.SktGiftNext());
            Assert.AreEqual(loi + 2, Have(g, "loi_luan_hoi"), 1e-9); Assert.AreEqual(loi + 2, c.Mats["loiLuanHoi"], 1e-9, "Lõi Luân Hồi vào đúng khóa trùng sinh đọc");
            Assert.AreEqual(sam + 30, Have(g, MonPhoBan.NHAN_SAM_VO), 1e-9); Assert.AreEqual(phieu + 100, Have(g, PhongHoa.PHIEU), 1e-9);
            // Mốc bánh C 2.000 (thêm 4 tỉ kinh nghiệm, 200 Thái Dịch Hỗn Nguyên Công Đồ cạnh 2 Thiên Môn Kim Lệnh) và 5.000 (12 tỉ kinh nghiệm, 3 Quân
            // Công Vinh Dự, 1.000 Thái Dịch Hỗn Nguyên Công Đồ), trao ở lần dùng đúng mốc
            Give(g, mo.Cake(3), 2); c.Mats[SuKienThang.K_C] = 1999; kim = Have(g, TrangBiBo.KIM); td5 = Have(g, ThaiDich.DO);
            Assert.IsNotNull(g.SktUse(2, 1)); Assert.GreaterOrEqual(Have(g, TrangBiBo.KIM), kim + 2); Assert.GreaterOrEqual(Have(g, ThaiDich.DO), td5 + 200);
            c.Mats[SuKienThang.K_C] = 4999; vd = Have(g, LatVat.QC_VD); td5 = Have(g, ThaiDich.DO);
            Assert.IsNotNull(g.SktUse(2, 1)); Assert.GreaterOrEqual(Have(g, LatVat.QC_VD), vd + 3); Assert.GreaterOrEqual(Have(g, ThaiDich.DO), td5 + 1000);
            Assert.AreEqual(SuKienThang.MAX_C, g.SktUsed(2), 1e-9); Assert.IsNull(g.SktNextMilestone());
            // Sang tháng 1: thu hồi món tháng 12 và hộp, đặt lại số đã dùng; tháng 1 là Vui Tết Đoàn Viên
            g.SktTestGive(1); c.Epoch = Ms(2027, 1, 2);
            Assert.IsTrue(g.SktExpire()); Assert.AreEqual(1, g.SktMonthNow); Assert.AreEqual("Vui Tết Đoàn Viên", g.SktNow.Name);
            Assert.AreEqual(0, Have(g, mo.Mat(1)) + Have(g, mo.Cake(1)) + Have(g, mo.Cake(3)) + Have(g, SuKienThang.HOP), 1e-9);
            Assert.AreEqual(0, g.SktUsed(0) + g.SktUsed(1) + g.SktUsed(2), 1e-9);
            // Dưới cấp 50 không tham gia (chủ dự án 26/12/2026 hạ từ 80 của server)
            c.Lvl = 45; Give(g, g.SktNow.Cake(1), 1); StringAssert.Contains("Cấp 50", g.SktUseWhy(0) ?? "");
        }

        /// <summary>
        /// Bán nguyên liệu (chủ dự án chốt 31/12/2026): nguyên liệu 1, 2, 3 bán cho tiệm 5 Bạc một cái, món khóa bán trước; hộp, Ngọc Lười, bánh không
        /// bán; nguyên liệu tháng khác không bán được; sang tháng phần chưa bán bị thu hồi, không bù tiền, còn Ngọc Lười giữ nguyên
        /// </summary>
        [Test]
        public void BanNguyenLieu()
        {
            var g = Hero(); g.SktExpire(); var mo = g.SktNow; var c = g.C;
            Assert.AreEqual(5 * 1024, SuKienThang.MAT_SELL, 1e-9);
            for (int i = 1; i <= 3; i++) Assert.IsTrue(SuKienThang.IsMat(mo.Mat(i)), mo.Mat(i));
            foreach (var id in new[] { SuKienThang.HOP, SuKienThang.TDN, mo.Cake(1), mo.Cake(2), mo.Cake(3) })
            { Assert.IsFalse(SuKienThang.IsMat(id), id); StringAssert.Contains("không bán", g.SellGoodsWhy(id, 1) ?? "", id); }
            Give(g, mo.Mat(1), 30); c.Mats[Shops.MatKey(mo.Mat(1), true)] = 10; double money = c.Money;
            Assert.IsTrue(g.SellGoods(mo.Mat(1), 25), g.SellGoodsWhy(mo.Mat(1), 25) ?? "");
            Assert.AreEqual(money + 25 * 5 * 1024, c.Money, 1e-6, "25 cái, 5 Bạc mỗi cái");
            Assert.AreEqual(0, g.GoodsHave(mo.Mat(1), true), 1e-9, "món khóa bán trước"); Assert.AreEqual(15, g.GoodsHave(mo.Mat(1), false), 1e-9);
            StringAssert.Contains("Không đủ", g.SellGoodsWhy(mo.Mat(1), 16) ?? "");
            Give(g, mo.Mat(3), 7); Assert.IsTrue(g.SellGoods(mo.Mat(3), 7)); Assert.AreEqual(0, Have(g, mo.Mat(3)), 1e-9);
            var other = SuKienThang.Month(mo.Month == 12 ? 1 : mo.Month + 1); Give(g, other.Mat(2), 5);
            StringAssert.Contains("tháng khác", g.SellGoodsWhy(other.Mat(2), 1) ?? "");
            // Sang tháng: nguyên liệu chưa bán bị thu hồi, tiền không đổi; Ngọc Lười không thuộc tháng nào nên còn nguyên
            Give(g, mo.Mat(2), 40); Give(g, SuKienThang.TDN, 9); money = c.Money; c.Epoch = Ms(2027, 1, 2);
            Assert.IsTrue(g.SktExpire());
            Assert.AreEqual(0, Have(g, mo.Mat(1)) + Have(g, mo.Mat(2)), 1e-9, "thu hồi phần chưa bán"); Assert.AreEqual(money, c.Money, 1e-9, "không bù tiền");
            Assert.AreEqual(9, Have(g, SuKienThang.TDN), 1e-9, "Ngọc Lười giữ qua tháng");
        }

        /// <summary>Dòng kinh nghiệm theo cấp của bảng 1 (chủ dự án 31/12/2026): cộng XpLv × cấp, cấp tối đa thì 0; dòng bình thuốc vào túi thuốc</summary>
        [Test]
        public void BangMotKinhNghiemTheoCap()
        {
            var give = typeof(Game).GetMethod("SktGiveAward", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var sumT = typeof(Game).GetNestedType("SktSum", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public);
            Assert.IsNotNull(give); Assert.IsNotNull(sumT);
            var g = Hero(); var c = g.C; double xp = c.Xp;
            give.Invoke(g, new[] { new SktAward { XpLv = 5000 }, Activator.CreateInstance(sumT, true), "thử" });
            Assert.AreEqual(xp + 5000 * 85, c.Xp, 1e-6, "5.000 × cấp 85");
            c.Lvl = World.LEVEL_MAX; c.Xp = 0; g.Refresh();
            give.Invoke(g, new[] { new SktAward { XpLv = 20000 }, Activator.CreateInstance(sumT, true), "thử" });
            Assert.AreEqual(0, c.Xp, 1e-9, "cấp tối đa không cộng");
            // Bình thuốc 1/0/11 (Vạn Vật Quy Nguyên Đơn, bình bậc 4 dòng mp) vào túi thuốc
            double pot = Chars.PotRowOf(c, "mp")[4];
            give.Invoke(g, new[] { new SktAward { Pot = "mp:4" }, Activator.CreateInstance(sumT, true), "thử" });
            Assert.AreEqual(pot + 1, Chars.PotRowOf(c, "mp")[4], 1e-9);
            Assert.AreEqual("Vạn Vật Quy Nguyên Đơn", Economy.Pot("mp", 4).Name);
            Assert.AreEqual("Hắc Ngọc Đoạn Tục Cao", Economy.Pot("hp", 4).Name); Assert.AreEqual("Sinh Sinh Hóa Tán", Economy.Pot("hm", 4).Name);
        }

        /// <summary>Hộp Hên Xui (chủ dự án 31/12/2026): nguyên liệu 1, 2 mỗi loại 39%, nguyên liệu 3 19%, mỗi lần 5 tới 20 cái; Ngọc Lười 3%, 2 tới 6 viên</summary>
        [Test]
        public void HopTiLeNgocLuoi()
        {
            Assert.AreEqual(1, SuKienThang.BOX_P.Sum(), 1e-9); Assert.AreEqual(4, SuKienThang.BOX_P.Length);
            StringAssert.Contains("39%", SuKienThang.UseLine(SuKienThang.HOP)); StringAssert.Contains("3%", SuKienThang.UseLine(SuKienThang.HOP));
            var g = Hero(); g.SktExpire(); var mo = g.SktNow; const double N = 4000; Give(g, SuKienThang.HOP, N);
            Assert.IsNotNull(g.SktOpen(N)); Assert.AreEqual(0, Have(g, SuKienThang.HOP), 1e-9);
            double m1 = Have(g, mo.Mat(1)), m2 = Have(g, mo.Mat(2)), m3 = Have(g, mo.Mat(3)), tdn = Have(g, SuKienThang.TDN);
            // Kỳ vọng: nguyên liệu 1, 2 mỗi loại 0,39 × 12,5 × N, nguyên liệu 3 0,19 × 12,5 × N, Ngọc Lười 0,03 × 4 × N
            Assert.That(m1, Is.InRange(0.35 * 12.5 * N, 0.43 * 12.5 * N)); Assert.That(m2, Is.InRange(0.35 * 12.5 * N, 0.43 * 12.5 * N));
            Assert.That(m3, Is.InRange(0.16 * 12.5 * N, 0.22 * 12.5 * N)); Assert.That(tdn, Is.InRange(0.02 * 4 * N, 0.04 * 4 * N));
            StringAssert.Contains(ItemLooks.Goods(SuKienThang.TDN).Name, g.SktLastText);
        }

        /// <summary>Túi đồ "Dùng N" (Game.UseGoodsN): mở 155 Hộp Hên Xui hay túi đá quý một lần, kết quả gộp một dòng nhật ký</summary>
        [Test]
        public void DungNhieuMotLan()
        {
            var g = Hero(); g.SktExpire(); Give(g, SuKienThang.HOP, 155); g.Events.Clear();
            Assert.AreEqual(155, g.UseGoodsN(SuKienThang.HOP, 200), 1e-9); Assert.AreEqual(0, Have(g, SuKienThang.HOP), 1e-9);
            StringAssert.StartsWith("Mở 155 " + ItemLooks.Goods(SuKienThang.HOP).Name, g.SktLastText);
            Assert.AreEqual(0, g.UseGoodsN(SuKienThang.HOP, 1), 1e-9);
            Give(g, Gem.Pouch(2), 7); g.Events.Clear();
            Assert.AreEqual(5, g.UseGoodsN(Gem.Pouch(2), 5), 1e-9); Assert.AreEqual(2, Have(g, Gem.Pouch(2)), 1e-9);
            StringAssert.StartsWith("Mở 5 " + ItemLooks.Goods(Gem.Pouch(2)).Name, g.GemLastText);
            double got = 0; for (int t = 1; t <= 4; t++) got += g.GoodsHave(Gem.Key(t, 2), true); Assert.AreEqual(5, got, 1e-9);
            // Món khác dùng lần lượt: dừng khi hết
            Give(g, Economy.PILL, 3); Assert.AreEqual(3, g.UseGoodsN(Economy.PILL, 10), 1e-9);
        }

        /// <summary>
        /// Túi Ngọc Lười (chủ dự án chốt 01/01/2027): 2.000 linh thạch chỉ ở Ngự Các thường, dùng nhận 1.000 Ngọc Lười; dùng nhiều một dòng nhật
        /// ký; túi khóa ra ngọc khóa; túi và ngọc không bị thu hồi khi sang tháng
        /// </summary>
        [Test]
        public void TuiNgocLuoi()
        {
            Assert.AreEqual(2000, Shops.ALL.First(s => s.Id == Shops.NGU_CAC).Goods.First(x => x.Id == SuKienThang.TUI_TDN).Price);
            Assert.IsFalse(Shops.ALL.First(s => s.Id == Shops.NGU_CAC_KHOA).Goods.Any(x => x.Id == SuKienThang.TUI_TDN), "không bán bằng linh thạch khóa");
            Assert.AreEqual("Túi Ngọc Lười", ItemLooks.Goods(SuKienThang.TUI_TDN).Name); Assert.IsTrue(Shops.Usable(SuKienThang.TUI_TDN));
            StringAssert.Contains("1.000", Shops.UseLine(SuKienThang.TUI_TDN, false));
            var g = Hero(); g.SktExpire(); Give(g, SuKienThang.TUI_TDN, 1);
            Assert.IsNull(g.UseGoodsWhy(SuKienThang.TUI_TDN)); Assert.IsTrue(g.UseGoods(SuKienThang.TUI_TDN));
            Assert.AreEqual(1000, g.GoodsHave(SuKienThang.TDN, false), 1e-9); Assert.AreEqual(0, Have(g, SuKienThang.TUI_TDN), 1e-9);
            StringAssert.Contains("hành trang", g.UseGoodsWhy(SuKienThang.TUI_TDN) ?? ""); Assert.IsFalse(g.UseGoods(SuKienThang.TUI_TDN));
            // Dùng nhiều: túi khóa trước, ra ngọc khóa; một dòng nhật ký
            Give(g, SuKienThang.TUI_TDN, 3); g.C.Mats[Shops.MatKey(SuKienThang.TUI_TDN, true)] = 2;
            Assert.AreEqual(4, g.UseGoodsN(SuKienThang.TUI_TDN, 4), 1e-9); Assert.AreEqual(1, Have(g, SuKienThang.TUI_TDN), 1e-9);
            Assert.AreEqual(2000, g.GoodsHave(SuKienThang.TDN, true), 1e-9); Assert.AreEqual(3000, g.GoodsHave(SuKienThang.TDN, false), 1e-9);
            StringAssert.StartsWith("Mở 4 Túi Ngọc Lười: được 4.000 Ngọc Lười", g.SktLastText);
            // Sang tháng: túi và Ngọc Lười còn nguyên
            g.C.Epoch = Ms(2027, 1, 15); Assert.IsTrue(g.SktExpire());
            Assert.AreEqual(1, Have(g, SuKienThang.TUI_TDN), 1e-9); Assert.AreEqual(5000, Have(g, SuKienThang.TDN), 1e-9);
        }

        /// <summary>Chữ theo thiết kế giao-dien/su-kien-thang.md: đủ 12 tháng ở mỗi bảng, không câu rỗng; tên món mới (mục 5); đủ icon riêng ở Items/Pack</summary>
        [Test]
        public void ChuVaIconTheoThietKe()
        {
            foreach (var t in new[] { SuKienThangTalk.LIEN_CHI, SuKienThangTalk.CARD, SuKienThangTalk.CARD_SMALL })
            {
                Assert.AreEqual(13, t.Length);
                for (int m = 1; m <= 12; m++) Assert.IsFalse(string.IsNullOrWhiteSpace(t[m]), "tháng " + m);
            }
            Assert.IsFalse(string.IsNullOrWhiteSpace(SuKienThangTalk.INTRO)); Assert.IsFalse(string.IsNullOrWhiteSpace(SuKienThangTalk.GUIDE));
            // Tên mới thay tên server; tháng 3 và tháng 10 trùng tên sự kiện nhưng khác câu và khác bánh
            Assert.AreEqual("Hộp Hên Xui", ItemLooks.Goods(SuKienThang.HOP).Name); Assert.AreEqual("Ngọc Lười", ItemLooks.Goods(SuKienThang.TDN).Name);
            Assert.AreEqual("Lá Dong Dỏng", SuKienThang.Month(1).Items[0].Name); Assert.AreEqual("Thông Minh Đột Xuất", SuKienThang.Month(12).Items[5].Name);
            Assert.AreEqual(SuKienThang.Month(3).Name, SuKienThang.Month(10).Name);
            Assert.AreNotEqual(SuKienThangTalk.LIEN_CHI[3], SuKienThangTalk.LIEN_CHI[10]); Assert.AreNotEqual(SuKienThang.Month(3).Cake(3), SuKienThang.Month(10).Cake(3));
            // Icon riêng: Art là khóa món, có tệp thẻ và ô ở Assets/Game/Art/Items/Pack
            var d = new System.IO.DirectoryInfo(System.IO.Directory.GetCurrentDirectory());
            while (d != null && !System.IO.Directory.Exists(System.IO.Path.Combine(d.FullName, "Assets", "Game", "Art", "Items", "Pack"))) d = d.Parent;
            if (d == null) Assert.Ignore("không thấy thư mục Assets");
            var pack = System.IO.Path.Combine(d.FullName, "Assets", "Game", "Art", "Items", "Pack");
            foreach (var kv in SuKienThang.LOOKS)
            {
                // Túi Ngọc Lười dùng icon gốc client (Bao Tiêu Dao Ngọc) trong atlas jx2goods, không có tranh vẽ riêng
                if (kv.Key == SuKienThang.TUI_TDN) { Assert.AreEqual("jx2goods:" + SuKienThang.TUI_TDN_CELL, kv.Value.Art); continue; }
                Assert.AreEqual(kv.Key, kv.Value.Art, kv.Key);
                Assert.IsTrue(System.IO.File.Exists(System.IO.Path.Combine(pack, kv.Key + ".png")) && System.IO.File.Exists(System.IO.Path.Combine(pack, kv.Key + "_s.png")), kv.Key);
            }
            Assert.IsTrue(System.IO.File.Exists(System.IO.Path.Combine(pack, "diem_phong_hoa_s.png")));
            // Tab Sự Kiện ở bảng Thế Giới: tranh nền từng tháng su_kien_01..12 kèm meta; mọi món trong bảng thưởng, mốc, quà đều có tên để hiện ô quà
            var ui = System.IO.Path.Combine(d.FullName, "Assets", "Game", "Art", "Ui", "Resources", "Ui", "TheGioi");
            for (int m = 1; m <= 12; m++)
            {
                var f = System.IO.Path.Combine(ui, $"su_kien_{m:00}.png");
                Assert.IsTrue(System.IO.File.Exists(f) && System.IO.File.Exists(f + ".meta"), "tranh tháng " + m);
            }
            foreach (var a in SuKienThang.AWARD1.Concat(SuKienThang.AWARD2).Concat(SuKienThang.MILESTONES.Select(x => x.A)).Concat(SuKienThang.GIFTS.SelectMany(x => x)))
                if (a.Id != null) Assert.IsNotNull(ItemLooks.Goods(a.Id)?.Name, a.Id);
            Assert.AreEqual(0.40f, SuKienThangTalk.BannerAnchor(10)); Assert.AreEqual(0.36f, SuKienThangTalk.BannerAnchor(3));
        }
    }
}
