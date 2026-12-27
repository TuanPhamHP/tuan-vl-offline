// Món lẻ của bảng thưởng (Data/MonThuong.cs, Sim/Game.MonThuong.cs), Đại Tụ Linh Hoàn, Tụ Linh Tiên Đơn (Data/KinhMach.cs) và các dòng bảng thưởng
// trước đây để trống dù game đã có món (docs/thiet-ke/mon-chua-co.md mục 3, 4, 5)
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class MonThuongTests
    {
        bool jx2Was;
        [SetUp] public void Jx2() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;

        static Game Hero()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 3);
            Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = 80; g.Refresh(); return g;
        }
        static void Give(Game g, string id, double n = 1) => g.C.Mats[Shops.MatKey(id, true)] = n;
        static double Have(Game g, string id) => g.GoodsHave(id, true) + g.GoodsHave(id, false);

        [Test]
        public void DuLieu()
        {
            // Thẻ món, ô atlas 545 tới 554, nút Dùng (trừ Mảnh Bạch Kim)
            foreach (var kv in MonThuong.LOOKS)
            {
                Assert.AreSame(kv.Value, ItemLooks.Goods(kv.Key), kv.Key); Assert.That(Jx2Goods.Cell(kv.Value.Art), Is.InRange(545, 564), kv.Key);
                Assert.AreEqual(kv.Key != MonThuong.MANH_BACH_KIM, Shops.Usable(kv.Key), kv.Key); Assert.IsNotNull(Shops.UseLine(kv.Key, false), kv.Key);
            }
            foreach (var id in new[] { KinhMach.TU_LINH_DAI, KinhMach.TU_LINH_TIEN })
            {
                Assert.IsTrue(KinhMach.IsGoods(id) && Shops.Usable(id), id); Assert.That(Jx2Goods.Cell(ItemLooks.Goods(id).Art), Is.InRange(545, 564), id);
            }
            // Bảng Hoàng Kim: mười món của lô này đều có id
            int[] codes = { 30307, 30312, 30313, 30314, 1017, 9997, 1051, 30346, 30459, 30460 };
            var rows = new[] { HoangKimGen.A, HoangKimGen.B, HoangKimGen.C, HoangKimGen.MBR, HoangKimGen.TANG, HoangKimGen.KIM, HoangKimGen.BACH_KIM, HoangKimGen.THAN_TAI }.SelectMany(t => t);
            int seen = 0;
            foreach (var r in rows)
                if (r.Item != null && r.Item.G == 2 && r.Item.D == 1 && codes.Contains(r.Item.P)) { seen++; Assert.IsNotNull(r.Item.Id, r.Name); Assert.IsNotNull(ItemLooks.Goods(r.Item.Id), r.Name); }
            Assert.AreEqual(codes.Length, seen);
            // Lá bài Kiếm Đãng, Thương Hải, Vạn Kiếm Trũng: Tứ Linh Quy Nguyên Đơn, Bồi Nguyên Đơn, Thiết Tinh 1 và 3, Bạch Câu Tiên Đơn đã có id
            string[] fixedNames = { "Tứ Linh Quy Nguyên Đơn", "Bồi Nguyên Đơn", "Thiết Tinh Cấp 1", "Thiết Tinh Cấp 3", "Bạch Câu Tiên đơn" };
            foreach (var t in new[] { ThuongHai.CARD_FREE_GOODS, ThuongHai.CARD_PAID_GOODS, YenVan.CARD_FREE_HERO_GOODS })
                foreach (var x in t) if (fixedNames.Contains(x.Name)) Assert.IsNotNull(x.Id, x.Name);
            foreach (var t in new[] { VanKiemTrungCards.FREE, VanKiemTrungCards.PAID }) foreach (var x in t) if (x.Name == "Tứ Linh Quy Nguyên Đơn" || x.Name == "Bồi Nguyên Đơn") Assert.IsNotNull(x.Id, x.Name);
            // Sự kiện tháng: bốn dòng bảng 1, hai dòng bảng 2 và mốc 1.600 mở lại; tổng trọng số vẫn như server
            Assert.IsTrue(SuKienThang.AWARD1.Any(a => a.Book) && SuKienThang.AWARD1.Any(a => a.Qi == 100) && SuKienThang.AWARD1.Any(a => a.Ll == 50) && SuKienThang.AWARD1.Any(a => a.Id == HoangKim.TANG));
            Assert.IsTrue(SuKienThang.AWARD2.Any(a => a.Id == HoangKim.TANG) && SuKienThang.AWARD2.Any(a => a.Id == HoangKim.THAN_TAI));
            Assert.IsFalse(SuKienThang.DROP1.Any(d => d.Name == "Tàng Rương" || d.Name == "100 chân khí") || SuKienThang.DROP2.Any(d => d.Name == "Thần Tài Bảo Rương"));
            Assert.IsTrue(SuKienThang.MILESTONES.Any(m => m.At == 1600 && m.A.Id == HoangKim.THAN_TAI && m.A.N == 3));
            Assert.AreEqual(100, SuKienThang.AWARD1.Sum(a => a.W) + SuKienThang.DROP1.Sum(d => d.W), 1e-9);
            // Ngôi Sao: Tụ Linh Tiên Đơn đổi 449 hộp, 249 Vật phẩm Xu
            Assert.IsTrue(NgoiSao.EXCHANGES.Any(e => e.Out == KinhMach.TU_LINH_TIEN && e.Boxes == 449 && e.Xu == 249));
        }

        [Test]
        public void DungTungMon()
        {
            var g = Hero(); var c = g.C;
            // Tiểu Bạch Câu Hoàn: 20 phút quỹ Bạch Câu
            c.Mats[Economy.OFFLINE_S] = 0; c.Mats[Economy.OFFLINE_DAI_S] = 0; c.Mats[Economy.OFFLINE_TIEN_S] = 0;
            Give(g, MonThuong.TIEU_BACH_CAU, 2); Assert.IsTrue(g.UseGoods(MonThuong.TIEU_BACH_CAU)); Assert.AreEqual(1200, g.OfflineLeft(), 1e-9); Assert.AreEqual(1, Have(g, MonThuong.TIEU_BACH_CAU), 1e-9);
            // Truyền Công Đơn gấp 3 Tiểu Truyền Công Đơn (300.000 và 100.000 kinh nghiệm JX2 quy đổi)
            double x0 = c.Xp; Give(g, MonThuong.TIEU_TRUYEN_CONG); Assert.IsTrue(g.UseGoods(MonThuong.TIEU_TRUYEN_CONG)); double a = c.Xp - x0;
            Assert.AreEqual(WorldBoss.Xp(100000, c.Lvl, c.Rebirth), a, 1e-6); Assert.Greater(a, 0);
            // Võ Lâm Báo Mới: 1 danh vọng
            double f0 = c.Fame; Give(g, MonThuong.VO_LAM_BAO_MOI); Assert.IsTrue(g.UseGoods(MonThuong.VO_LAM_BAO_MOI)); Assert.AreEqual(f0 + 1, c.Fame, 1e-9);
            // Quân Công Bài: 1.000 điểm tích lũy chiến trường
            double m0 = c.MeritSpend; Give(g, MonThuong.QUAN_CONG_BAI); Assert.IsTrue(g.UseGoods(MonThuong.QUAN_CONG_BAI)); Assert.AreEqual(m0 + 1000, c.MeritSpend, 1e-9);
            // Bao Tinh Thạch Thiên Thạch: 100 Thiên Thạch Tinh Thạch khóa
            double t0 = g.GoodsHave(TrangBiBoCt.TTTT, true); Give(g, MonThuong.BAO_TTTT); Assert.IsTrue(g.UseGoods(MonThuong.BAO_TTTT));
            Assert.AreEqual(t0 + 100, g.GoodsHave(TrangBiBoCt.TTTT, true), 1e-9);
            // Hết món thì không dùng được
            Assert.IsNotNull(g.UseGoodsWhy(MonThuong.BAO_TTTT)); Assert.IsFalse(g.UseGoods(MonThuong.BAO_TTTT));
        }

        [Test]
        public void SuMonLenhKy()
        {
            var g = Hero(); var c = g.C;
            double p1 = g.SectTaskReward().Pts; Assert.AreEqual(1, g.SmLenhKyMul);
            Give(g, MonThuong.SU_MON_LENH_KY, 2); Assert.IsTrue(g.UseGoods(MonThuong.SU_MON_LENH_KY));
            Assert.IsTrue(g.SmLenhKyToday); Assert.AreEqual(p1 * 3, g.SectTaskReward().Pts, 1e-9);
            // Mỗi ngày một lần; sang ngày khác thì hệ số về 1
            Assert.IsNotNull(g.UseGoodsWhy(MonThuong.SU_MON_LENH_KY)); Assert.AreEqual(1, Have(g, MonThuong.SU_MON_LENH_KY), 1e-9);
            c.Mats[MonThuong.K_LENH_KY_DAY] = Economy.DayOf(c.Epoch) - 1; Assert.AreEqual(p1, g.SectTaskReward().Pts, 1e-9);
            Assert.IsNull(g.UseGoodsWhy(MonThuong.SU_MON_LENH_KY));
            // Tân Thủ chưa bái sư không dùng được
            var t = new Game(Chars.SimChar("Mới", BotConfig.DefaultBot()), 4); Give(t, MonThuong.SU_MON_LENH_KY); Assert.IsNotNull(t.UseGoodsWhy(MonThuong.SU_MON_LENH_KY));
        }

        [Test]
        public void TuLinhBaQuy()
        {
            var g = Hero(); var c = g.C;
            c.Mats[KinhMach.K_REALM] = 1; c.Mats[KinhMach.K_QI] = 0;
            foreach (var p in KinhMach.TU_LINH_POOLS) c.Mats[p.Key] = 0;
            Give(g, KinhMach.TU_LINH_TIEN); Give(g, KinhMach.TU_LINH_DAI); Give(g, KinhMach.TU_LINH_HOAN);
            Assert.IsTrue(g.UseGoods(KinhMach.TU_LINH_TIEN)); Assert.IsTrue(g.UseGoods(KinhMach.TU_LINH_DAI)); Assert.IsTrue(g.UseGoods(KinhMach.TU_LINH_HOAN));
            Assert.AreEqual(3 * 480, g.KmTuLinhMin, 1e-9);
            // Ủy thác rời mạng (cần quỹ Bạch Câu): tiêu Tiên Đơn trước, mỗi phút 3 chân khí
            c.Mats[Economy.OFFLINE_S] = 3600; double q0 = g.KmQi;
            for (int i = 0; i < 60; i++) g.SpendOffline(1);
            Assert.AreEqual(q0 + 3, g.KmQi, 1e-9); Assert.AreEqual(480 * 60 - 60, c.Mats[KinhMach.TU_LINH_POOLS[0].Key], 1e-6);
            // Tiên Đơn hết thì sang Đại (mỗi phút 2)
            c.Mats[KinhMach.TU_LINH_POOLS[0].Key] = 0; q0 = g.KmQi;
            for (int i = 0; i < 60; i++) g.SpendOffline(1);
            Assert.AreEqual(q0 + 2, g.KmQi, 1e-9);
        }

        [Test]
        public void ManhBachKimChiBan()
        {
            var g = Hero(); var c = g.C;
            Give(g, MonThuong.MANH_BACH_KIM, 3);
            Assert.IsNotNull(g.UseGoodsWhy(MonThuong.MANH_BACH_KIM)); Assert.IsFalse(g.UseGoods(MonThuong.MANH_BACH_KIM)); Assert.AreEqual(3, Have(g, MonThuong.MANH_BACH_KIM), 1e-9);
            Assert.IsNull(g.SellGoodsWhy(MonThuong.MANH_BACH_KIM, 2)); double m0 = c.Money;
            Assert.IsTrue(g.SellGoods(MonThuong.MANH_BACH_KIM, 2)); Assert.AreEqual(m0 + 400, c.Money, 1e-9); Assert.AreEqual(1, Have(g, MonThuong.MANH_BACH_KIM), 1e-9);
        }
    }
}
