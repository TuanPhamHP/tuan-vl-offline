// Bộ não đồ (docs/thiet-ke/bo-nao-do/3-thiet-ke.md, chủ dự án giao 29/12/2026): trọng số đủ 22 nhánh, cùng một món nhánh này đúng hệ nhánh
// kia lệch hệ, phân bố hạng của đồ rơi, giá Chợ theo hạng (×0,3, ×1, ×3), bot săn đồ chỉ đổi dòng của món.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class GearBrainTests
    {
        [Test]
        public void TrongSoDuMoiNhanh()
        {
            Assert.AreEqual(40, GearBrainData.COLS.Length);
            foreach (var b in Skills.BRANCHES) Assert.IsTrue(GearBrainData.W.ContainsKey(b.Id), "thiếu trọng số nhánh " + b.Id);
            Assert.IsTrue(GearBrainData.W.ContainsKey(""), "thiếu hàng Tân Thủ");
            foreach (var kv in GearBrainData.W)
                foreach (var row in kv.Value)
                {
                    Assert.AreEqual(GearBrainData.COLS.Length, row.Length, kv.Key);
                    foreach (var w in row) Assert.That(w, Is.InRange(0, 5), kv.Key);
                }
            // Khóa không có cột riêng quy về cột gần nghĩa
            Assert.AreEqual(GearBrain.Weight("jx18", GearBrain.PVP, "res1"), GearBrain.Weight("jx18", GearBrain.PVP, "res_hoa"));
            Assert.AreEqual(GearBrain.Weight("jx6", GearBrain.PVP, "defdown"), GearBrain.Weight("jx6", GearBrain.PVP, "proc_defdown"));
        }

        /// <summary>Món mẫu ô slot cấp lvl cho nhánh br, dòng ngẫu nhiên thay bằng các dòng đơn hiệu ứng có khóa keys ở trần</summary>
        static Item Made(string slot, double lvl, string br, params string[] keys) => Made(slot, lvl, br, -1, 1, keys);
        /// <summary>Như trên, dòng ở cấp dòng n (−1 là cấp trần), lần lăn roll</summary>
        static Item Made(string slot, double lvl, string br, int n, double roll, params string[] keys)
        {
            var t = Jx2Items.Pick(slot, lvl, null, "nam", br, 7);
            Assert.IsNotNull(t, "không có mẫu " + slot);
            var it = Items.FromTpl(t, 1000 + keys.Length, "vodang", 3);
            var rows = new List<AttrRow>(); var own = new List<string>();
            Jx2Attrs.RollPool(t, it.Lvl, 3, rows, own);
            it.Affix = new List<Affix>();
            foreach (var k in keys)
            {
                var r = rows.Find(x => Jx2Attrs.KeyOf(x) == k && x.Magics[1] == null);
                Assert.IsNotNull(r, "bể dòng " + slot + " không có " + k);
                it.Affix.AddRange(Jx2Attrs.Line(r, n < 0 ? Jx2Attrs.CapLevel(it.Lvl) : n, roll, it.Lvl, 1, true));
            }
            return it;
        }

        [Test]
        public void CungMotMonNhanhNayDungHeNhanhKiaLechHe()
        {
            // Trang sức Nội công, Nội lực %, hồi nội lực: hàng đúng hệ của Đạo Gia (khiên nội lực Vô Ngã), rác với Cung Kỵ
            var noi = Made("ring", 60, "daogia", "noinang", "mpP", "mpRegP");
            Assert.AreEqual(GearBrain.VIP, GearBrain.Rate(noi, "daogia", GearBrain.PVE).Grade, "Đạo Gia");
            Assert.AreEqual(GearBrain.RAC, GearBrain.Rate(noi, "jx18", GearBrain.PVE).Grade, "Cung Kỵ");
            // Sức mạnh, Thân pháp: hàng đúng hệ của Cung Kỵ, rác với Võ Tông (Sức mạnh, Thân pháp gần như vô dụng)
            var ngoai = Made("ring", 60, "jx18", "coluc", "phanxa");
            Assert.AreEqual(GearBrain.VIP, GearBrain.Rate(ngoai, "jx18", GearBrain.PVE).Grade, "Cung Kỵ");
            Assert.AreEqual(GearBrain.RAC, GearBrain.Rate(ngoai, "votong", GearBrain.PVE).Grade, "Võ Tông");
            // Nhánh hưởng lợi nhất của món nội công đánh nội công
            var b = GearBrain.BestOf(noi);
            Assert.AreEqual("noi", Skills.BRANCHES.Find(x => x.Id == b.Branch).Dmg, "nhánh hưởng lợi nhất " + b.Branch);
            Assert.AreEqual(GearBrain.VIP, b.Fit.Grade);
        }

        [Test]
        public void GiaChoTheoHang()
        {
            var vip = Made("ring", 60, "jx18", "coluc", "phanxa", "hpP");
            // Ba dòng phụ ở cấp dòng thấp, lăn thấp: không nhánh nào cần
            var rac = Made("ring", 60, "jx18", 2, 0, "staminaPt", "healIn", "dotRed");
            Assert.AreEqual(GearBrain.VIP, GearBrain.BestOf(vip).Fit.Grade);
            Assert.AreEqual(GearBrain.RAC, GearBrain.BestOf(rac).Fit.Grade, "nhánh hợp nhất " + GearBrain.BestOf(rac).Branch);
            double pv = Game.MarketBase(vip), pr = Game.MarketBase(rac);
            Assert.That(pv / pr, Is.GreaterThan(5), "đúng hệ đắt hơn lệch hệ nhiều lần: " + pv + " / " + pr);
            Assert.That(GearBrain.PriceK(vip), Is.InRange(2.4, 3.6));
            Assert.That(GearBrain.PriceK(rac), Is.InRange(0.24, 0.36));
        }

        [Test]
        public void PhanBoHangDoRoi()
        {
            // Gieo món ba dòng như đồ rơi, chấm theo nhánh hưởng lợi nhất; in phân bố để chỉnh ngưỡng (3-thiet-ke.md mục 2)
            var rng = new Rng(20261229); int[] n = new int[3]; int total = 0;
            var sum = new Dictionary<double, int[]>();
            foreach (double lvl in new double[] { 20, 40, 60, 80 })
            {
                var cnt = new int[3];
                for (int i = 0; i < 300; i++)
                {
                    var br = Skills.BRANCHES[(int)(rng.Next() * Skills.BRANCHES.Count)];
                    string slot = Items.SLOTS[(int)(rng.Next() * Items.SLOTS.Length)];
                    var it = Items.MakeItem(rng, 5000 + total, br.Sect, lvl, 3, slot, null, slot == "weapon" ? br.WeaponTypes?[0] : null);
                    Items.ApplyJx2(it, "nam", br.Id, true);
                    if (!GearBrain.HasLines(it)) continue;
                    int g = GearBrain.BestOf(it).Fit.Grade; n[g]++; cnt[g]++; total++;
                }
                sum[lvl] = cnt;
            }
            foreach (var kv in sum) TestContext.WriteLine("cấp " + kv.Key + ": lệch hệ " + kv.Value[0] + ", dùng tạm " + kv.Value[1] + ", đúng hệ " + kv.Value[2]);
            double vip = (double)n[2] / total, rac = (double)n[0] / total;
            TestContext.WriteLine("tổng " + total + ": lệch hệ " + (rac * 100).ToString("F1") + "%, đúng hệ " + (vip * 100).ToString("F1") + "%");
            Assert.That(total, Is.GreaterThan(800));
            Assert.That(vip, Is.InRange(0.03, 0.15), "đúng hệ là hàng hiếm");
            Assert.That(rac, Is.InRange(0.25, 0.55), "lệch hệ chiếm phần lớn");
        }

        [Test]
        public void SanDoChiDoiDongVaTotHon()
        {
            var t = Jx2Items.Pick("helm", 60, null, "nam", "jx18", 9);
            var it = Items.FromTpl(t, 4242, "duonggia", 3);
            var before = GearBrain.Rate(it, "jx18", GearBrain.PVP);
            double id = it.Id, lvl = it.Lvl, q = it.Q; string tpl = it.T;
            GearBrain.Hunt(it, "jx18", GearBrain.PVP, 8);
            var after = GearBrain.Rate(it, "jx18", GearBrain.PVP);
            Assert.That(after.Score, Is.GreaterThanOrEqualTo(before.Score - 0.5));
            Assert.AreEqual(id, it.Id); Assert.AreEqual(lvl, it.Lvl); Assert.AreEqual(q, it.Q); Assert.AreEqual(tpl, it.T);
            // Tất định: cùng món, cùng số lần ra cùng dòng
            var it2 = Items.FromTpl(t, 4242, "duonggia", 3); GearBrain.Hunt(it2, "jx18", GearBrain.PVP, 8);
            Assert.AreEqual(it.Affix.Count, it2.Affix.Count);
            for (int i = 0; i < it.Affix.Count; i++) { Assert.AreEqual(it.Affix[i].J, it2.Affix[i].J); Assert.AreEqual(it.Affix[i].V, it2.Affix[i].V); }
        }
    }
}
