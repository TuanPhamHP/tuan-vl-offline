// Tinh lực (Data/TinhLuc.cs, Sim/Game.TinhLuc.cs; research/tinh-luc/tinh_luc.md)
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class TinhLucTests
    {
        [Test]
        public void TranTheoCap()
        {
            Assert.AreEqual(0, TinhLuc.Cap(69, 0), "dưới cấp 70 chưa có");
            Assert.AreEqual(60, TinhLuc.Cap(70, 0), "cấp 70 có tinh lực (chủ dự án chốt)");
            Assert.AreEqual(80, TinhLuc.Cap(80, 0)); Assert.AreEqual(120, TinhLuc.Cap(100, 0)); Assert.AreEqual(120, TinhLuc.Cap(125, 0), "kẹp 120");
            Assert.AreEqual(120, TinhLuc.Cap(40, 1), "đã trùng sinh như cấp 100");
        }

        [Test]
        public void HoiVaTieu()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 3); c.Lvl = 60; g.Events.Clear();
            Assert.AreEqual(0, g.TinhLucMax); Assert.AreEqual(0, g.TinhLucNow); Assert.IsNotNull(g.TinhLucWhy(15));
            c.Mats[TinhLuc.HOAN] = 1; Assert.IsNotNull(g.UseGoodsWhy(TinhLuc.HOAN), "chưa có trần thì không dùng được thuốc");
            // Lên cấp 80: có ngay đầy trần
            c.Lvl = 80; g.Tick(0.05); Assert.AreEqual(80, g.TinhLucNow);
            Assert.IsNotNull(g.UseGoodsWhy(TinhLuc.HOAN), "đang đầy");
            Assert.IsTrue(g.TinhLucUse(15)); Assert.AreEqual(65, g.TinhLucNow);
            // Mỗi 10 phút hồi 1 điểm, kể cả khi đồng hồ nhảy (rời game, chạy bù)
            c.Epoch += 9 * 60000; Assert.AreEqual(65, g.TinhLucNow);
            c.Epoch += 60000; Assert.AreEqual(66, g.TinhLucNow);
            c.Epoch += 25 * 600000 + 300000; Assert.AreEqual(80, g.TinhLucNow, "kẹp trần");
            // Thuốc: kẹp trần, phần vượt mất
            Assert.IsTrue(g.TinhLucUse(50)); Assert.AreEqual(30, g.TinhLucNow);
            Assert.IsNull(g.UseGoodsWhy(TinhLuc.HOAN)); Assert.IsTrue(g.UseGoods(TinhLuc.HOAN));
            Assert.AreEqual(80, g.TinhLucNow); Assert.AreEqual(0, c.Mats[TinhLuc.HOAN]);
            Assert.IsNotNull(g.TinhLucWhy(100)); Assert.IsFalse(g.TinhLucUse(100)); Assert.AreEqual(80, g.TinhLucNow);
            Assert.AreEqual(100, TinhLuc.Gain(TinhLuc.HOAN)); Assert.AreEqual(20, TinhLuc.Gain(TinhLuc.TIEU_HOAN));
        }
    }
}
