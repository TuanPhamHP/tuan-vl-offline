// Mọi món theo bộ theo server JX2 (docs/thiet-ke/trang-bi-su-mon-chien-truong.md mục 7): món có mã bộ đều thuộc một dòng, màu theo bảng bộ
// server, dòng cố định đúng trị bảng, không rơi ngẫu nhiên, khóa giao dịch theo cột giao dịch của bảng đồ, đồ cũ trong save sửa lúc nạp.
using System.Collections.Generic;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class BoDoServerTests
    {
        static readonly string[] EQUIP = { "weapon", "helm", "armor", "pants", "ring" };

        [Test]
        public void MoiBoDeuCoDong()
        {
            Assert.IsTrue(Jx2Items.Loaded);
            int bo = 0, trade = 0;
            foreach (var t in Jx2Items.ALL)
            {
                if (t.Trade >= 0) trade++;
                if (System.Array.IndexOf(EQUIP, t.Slot) < 0 || t.Set == 0) continue;
                // Món có mã bộ: thuộc một dòng, trừ đồ Tàng Kiếm (màu, nguồn riêng đã duyệt 26/12/2026)
                if (TangKiem.IsTkTpl(t)) { Assert.IsNull(t.Line, t.Id); continue; }
                Assert.IsNotNull(t.Line, t.Id + " " + t.Name);
                int q = TrangBiBo.SetQ(t); Assert.That(q >= 2 && q <= 4, t.Id + " phẩm " + q);
                if (t.Line == TrangBiBo.LINE_BO) { Assert.AreEqual(t.LTier, q, 1e-9, t.Id); bo++; }
            }
            Assert.AreEqual(1411, bo, "số món theo bộ khác (gen_items.py)");
            Assert.Greater(trade, 5000, "cột giao dịch đã nạp");
        }

        [Test]
        public void MauVaChiSoTheoServer()
        {
            // (mã mẫu, phẩm theo màu tên suit_attribute, cột giao dịch): Hạo Nguyệt Gold, Diệu Dương Gold, Chân Ma Fire, Hiên Viên Gold, Viêm Đế
            // Gold, Cửu Dương Purple, Tử Quang hộ giáp Green2, Thanh Độc Green2, Hằng Nga Nguyệt Vũ Đái Gold
            var want = new (string Id, int Q, double Trade)[]
            {
                ("100_32111", 4, 2), ("100_3128", 4, 2), ("0_30053", 4, 2), ("102_8801", 4, 0), ("100_8001", 4, 0),
                ("100_3032", 3, 2), ("100_2351", 2, 2), ("100_2500", 2, 2), ("102_42", 4, 2),
            };
            foreach (var (id, q, tr) in want)
            {
                var t = Jx2Items.Get(id); Assert.IsNotNull(t, id);
                Assert.AreEqual(TrangBiBo.LINE_BO, t.Line, id); Assert.AreEqual(q, TrangBiBo.SetQ(t), id + " " + t.Name);
                Assert.AreEqual(tr, t.Trade, 1e-9, id + " cột giao dịch");
                Assert.AreEqual(tr == 1 || tr == 2, TrangBiBo.Locked(t), id);
            }
            // Dòng cố định của mọi món theo bộ lấy đúng trị bảng chia 10 (như sư môn): Viêm Đế giáp 389:7 là sinh lực tối đa
            foreach (var t in Jx2Items.ALL)
            {
                if (!TrangBiBo.FixedOnly(t)) continue;
                foreach (var f in Jx2Attrs.FixedOf(t))
                {
                    var raw = Jx2Attrs.Line(f.Row, f.Lv, 0.5, t.Lvl, 1, true);
                    Assert.AreEqual(raw.Count, f.Live.Length, t.Id);
                    for (int i = 0; i < raw.Count; i++) Assert.AreEqual(raw[i].V, f.Live[i].V, 1e-9, t.Id + " dòng " + f.Row.Id);
                }
            }
        }

        [Test]
        public void KhongRoiNgauNhien()
        {
            // Không món có mã bộ nào vào danh sách đồ rơi, chợ, sạp, đấu giá của bot, Khí Phường (server không có bảng rơi nào cho chúng)
            foreach (var b in Skills.BRANCHES)
                foreach (var sex in new[] { "nam", "nu" })
                    foreach (var slot in Items.SLOTS)
                        for (int lv = 1; lv <= 125; lv += 4)
                            foreach (var t in Jx2Items.Candidates(slot, lv, null, sex, b.Id)) Assert.AreEqual(0, t.Set, t.Id + " " + t.Name + " " + b.Id + " " + lv);
            // Sạp bot sinh ngẫu nhiên (MakeItem rồi ApplyJx2) vẫn ra món JX2 ở mọi cấp và mọi ô
            for (int i = 0; i < 300; i++)
            {
                var it = Items.MakeItem(new Rng(500 + i), 8e6 + i, "vodang", 1 + i % 120, 1 + i % 3, Items.SLOTS[i % Items.SLOTS.Length]);
                Items.ApplyJx2(it, i % 2 == 0 ? "nam" : "nu", "daogia", true);
                Assert.IsNotNull(Jx2Items.Get(it.T), "món " + i + " cấp " + it.Lvl + " ô " + it.Slot);
                Assert.AreEqual(0, Jx2Items.Get(it.T).Set, it.T);
            }
        }

        [Test]
        public void SinhMonVaSaveCu()
        {
            // Món sinh từ mẫu: màu của bộ, không dòng ngẫu nhiên; khóa theo cột giao dịch
            var hn = Items.FromTpl(Jx2Items.Get("100_32111"), 1, "vodang");
            Assert.AreEqual(4, hn.Q, 1e-9); Assert.AreEqual(0, hn.Affix.Count); Assert.IsTrue(hn.Bind == true, "Hạo Nguyệt khóa giao dịch");
            var vd = Items.FromTpl(Jx2Items.Get("100_8001"), 2, "vodang");
            Assert.AreEqual(4, vd.Q, 1e-9); Assert.IsFalse(vd.Bind == true, "Viêm Đế giao dịch được");
            Assert.AreEqual("bộ " + (Jx2Attrs.SuitOf(Jx2Items.Get("100_8001"))?.Name ?? "Viêm Đế giáp"), TrangBiBo.LineName(Jx2Items.Get("100_8001")));
            // Save cũ: Tử Quang mua ở sạp bot phẩm Cực phẩm có ba dòng ngẫu nhiên, không khóa. Nạp lại: màu theo bộ, bỏ dòng ngẫu nhiên, khóa
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot());
            var old = Items.FromTpl(Jx2Items.Get("100_2351"), c.NextId++, c.Sect); old.Q = 3; old.Bind = null; old.Plus = 2;
            old.Affix = new List<Affix> { new Affix { K = "phanxa", V = 8, J = "247", L = 2 } };
            c.Bag.Add(old);
            new Game(c, 7);
            Assert.AreEqual(2, old.Q, 1e-9); Assert.AreEqual(0, old.Affix.Count); Assert.IsTrue(old.Bind == true); Assert.AreEqual(2, old.Plus, 1e-9);
        }
    }
}
