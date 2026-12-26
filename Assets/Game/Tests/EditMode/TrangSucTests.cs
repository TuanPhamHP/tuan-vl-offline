// Trang sức đeo hông (docs/thiet-ke/thoi-trang.md mục 15, vòng T9): mẫu 119/120/121 dáng 1, 3, ba ô theo luật ngoại trang, ngăn trang sức của
// tủ áo theo collect/ornament.txt (Charm tổng 177.050 mỗi dáng), mua bằng điểm Phong Hoa, lưu, lấy ra, thu vào, Mị lực, hết hạn ở ô.
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class TrangSucTests
    {
        [SetUp] public void Nap() { if (!Jx2Items.LoadDefault() || !Jx2Items.ALL.Any(t => TrangSuc.IsSlot(t.Slot))) Assert.Ignore("chưa có Jx2Data sinh từ vòng T9"); }

        [Test]
        public void BangVaNgan()
        {
            foreach (var s in TrangSuc.SLOTS) { Assert.IsFalse(Items.SLOTS.Contains(s)); Assert.IsNotNull(Items.SLOT_NAME[s]); Assert.IsTrue(ThoiTrang.IsSlot(s)); }
            Assert.Greater(Jx2Items.ALL.Count(t => TrangSuc.IsSlot(t.Slot)), 600);
            foreach (var b in new[] { 1, 3 }) Assert.AreEqual(177050, TrangSuc.ORNS.Where(x => x.Body == b).Sum(x => x.Charm), "Charm tổng dáng " + b);
            foreach (var x in TrangSuc.ORNS) Assert.IsNotNull(Jx2Items.Get(x.T), x.T);
        }

        [Test]
        public void MuaLuuLayRaMiLuc()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 1); c.Lvl = 20; g.Refresh();
            var x = TrangSuc.ORNS.First(k => k.Body == 1 && k.Sell[0] > 0 && k.Sell[2] > 0 && k.Charm > 0);
            Assert.IsNotNull(g.TsBuyWhy(x.Idx, 0), "chưa có điểm Phong Hoa");
            c.Mats[TrangSuc.K_PTS] = x.Sell[2] + x.Sell[0];
            double m0 = ThoiTrang.Charm(c);
            var it = g.TsBuy(x.Idx, 0); Assert.IsNotNull(it);
            Assert.AreEqual(c.Epoch + 7 * ThoiTrang.DAY_MS, it.Exp.Value, 1); Assert.IsTrue(it.Bind == true); Assert.IsFalse(g.Sell(it), "không bán");
            Assert.AreEqual(m0, ThoiTrang.Charm(c), "món có hạn không cộng Mị lực");
            // Mặc vào ô của nó, không đổi chỉ số; hết hạn thì mất khỏi ô
            var st0 = Chars.CalcStats(c); g.Equip(it);
            Assert.AreSame(it, c.Equip[it.Slot]); Assert.AreEqual(st0.HpMax, Chars.CalcStats(c).HpMax);
            Assert.IsNotNull(g.TsBuy(x.Idx, 2));
            Assert.IsTrue(g.TsOwned(x.Idx)); Assert.AreEqual(m0 + x.Charm, ThoiTrang.Charm(c), "lưu vĩnh viễn cộng Mị lực");
            c.Money = TrangBiBo.Money(1000); Assert.IsNotNull(g.TsPop(x.Idx));
            c.Epoch += 31 * ThoiTrang.DAY_MS; for (int i = 0; i < 200; i++) g.Tick(0.05);
            Assert.IsNull(c.Equip[x.T.StartsWith("119") ? TrangSuc.DAU : x.T.StartsWith("120") ? TrangSuc.LUNG : TrangSuc.CHAN], "món hết hạn ở ô thì mất");
        }
    }
}
