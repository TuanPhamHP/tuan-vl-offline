// Trang sức đeo hông (docs/thiet-ke/thoi-trang.md mục 15, vòng T9): mẫu 119/120/121 dáng 1, 3, ba ô theo luật ngoại trang, ngăn trang sức của
// tủ áo theo collect/ornament.txt (Charm tổng 177.050 mỗi dáng), mua bằng điểm Phong Hoa, lưu, lấy ra, thu vào, Mị lực, hết hạn ở ô; hình gắn
// xương (vòng T10, T11: bảng TrangSuc.HINH, Look.Gear.OrnDau/OrnLung/OrnChan).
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
        public void HinhGanXuong()
        {
            // Vòng T10, T11: 587 món có hình .3e gắn xương (TrangSucHinhGen.cs); mọi món của ngăn trang sức trong tủ áo đều có hình
            Assert.GreaterOrEqual(TrangSuc.HINH.Count, 580);
            var bones = new[] { "Bip01 Spine2", "Bip01 Pelvis", "Bip01 L Clavicle", "Bip01 R Clavicle", "Bip01 L Foot", "Bip01 R Foot" };
            foreach (var kv in TrangSuc.HINH)
            {
                Assert.Greater(kv.Value.Length, 0, kv.Key);
                StringAssert.IsMatch(@"^1(19|20|21)_\d+$", kv.Key);
                foreach (var g in kv.Value)
                {
                    CollectionAssert.Contains(bones, g.Bone, kv.Key);
                    StringAssert.IsMatch("^ts_[0-9a-f]{10}$", g.Fx, kv.Key);
                    Assert.AreEqual(3, g.S.Length); Assert.AreEqual(3, g.R.Length); Assert.AreEqual(3, g.T.Length);
                }
            }
            foreach (var x in TrangSuc.ORNS) Assert.IsNotNull(TrangSuc.HinhOf(x.T), "món tủ áo " + x.T + " có hình");
            Assert.IsNull(TrangSuc.HinhOf(null)); Assert.IsNull(TrangSuc.HinhOf("108_1"));
            // Món đối xứng hai vai: dời x đổi dấu (−6 và 6), góc đầu bù nhau thành một nửa vòng (−0,17 và 1,17)
            var vai = TrangSuc.HinhOf("119_1");
            Assert.AreEqual(2, vai.Length); Assert.AreEqual(-vai[0].T[0], vai[1].T[0], 1e-9); Assert.AreEqual(1, vai[1].R[0] + vai[0].R[0], 1e-9);
            // Cánh Oanh Trần Vũ: gắn Spine2, quay nửa vòng quanh trục đứng
            var canh = TrangSuc.HinhOf("120_1")[0]; Assert.AreEqual("Bip01 Spine2", canh.Bone); Assert.AreEqual(1, canh.R[1], 1e-9);
        }

        [Test]
        public void LookCoTrangSuc()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 1); c.Lvl = 20; g.Refresh();
            Assert.IsNull(Chars.LookOf(c).Gear.OrnLung);
            var it = g.TtGive("120_1", null, true); Assert.IsNotNull(it);
            Assert.AreSame(it, c.Equip[TrangSuc.LUNG]);
            var lk = Chars.LookOf(c); Assert.AreEqual("120_1", lk.Gear.OrnLung); Assert.IsNull(lk.Gear.OrnDau); Assert.IsNull(lk.Gear.OrnChan);
            Assert.AreEqual("120_1", g.Player.Look.Gear.OrnLung, "mặc xong thì look của người chơi đổi theo");
            // Nút "Hiển thị ngoại trang" tắt thì trang sức cũng ẩn
            c.Mats[ThoiTrang.K_HIDE] = 1; Assert.IsNull(Chars.LookOf(c).Gear.OrnLung);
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
