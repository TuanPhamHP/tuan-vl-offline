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
            // Dòng cố định của mọi mẫu (cả đồ Tàng Kiếm, món thường) lấy đúng trị bảng chia 10 như engine, không nhân FIXED_K
            foreach (var t in Jx2Items.ALL)
            {
                foreach (var f in Jx2Attrs.FixedOf(t))
                {
                    var raw = Jx2Attrs.Line(f.Row, f.Lv, 0.5, t.Lvl, 1, true);
                    Assert.AreEqual(raw.Count, f.Live.Length, t.Id);
                    for (int i = 0; i < raw.Count; i++) Assert.AreEqual(raw[i].V, f.Live[i].V, 1e-9, t.Id + " dòng " + f.Row.Id);
                }
            }
        }

        /// <summary>Bể dòng ngẫu nhiên của loại món detail theo item_attr_match của server (khoảng "a;b"), như Jx2Attrs.Pool</summary>
        static bool InServerPool(AttrRow r, int detail) =>
            r.Match && r.RateSum > 0 && r.Src != 1 && (r.Only.Length == 0 || System.Array.IndexOf(r.Only, detail) >= 0) && System.Array.IndexOf(r.Not, detail) < 0;

        [Test]
        public void DongNgauNhienTheoServer()
        {
            // Bảng server ghi "a;b" là khoảng: "0;127" là mọi món (dòng chỉ có ở dạng cố định), "0;11" mọi vũ khí; dòng 133 chỉ đao, thương
            var r133 = Jx2Attrs.Get("133"); Assert.IsTrue(System.Array.IndexOf(r133.Only, 3) >= 0 && System.Array.IndexOf(r133.Only, 6) >= 0 && System.Array.IndexOf(r133.Not, 4) >= 0);
            Assert.AreEqual(128, Jx2Attrs.Get("246").Not.Length, "Sức mạnh 246 không xuất hiện trên mọi món 0..127");
            // Nhiều mẫu thường ở mọi ô, cấp 10 tới 99, phẩm 1 tới 4: số dòng bằng bậc phẩm (không vượt bể), dòng nằm trong bể server của loại món,
            // trị trong khoảng của cấp dòng (cấp 1 từ a/2, cấp n từ a + (n − 2)·b tới a + (n − 1)·b, chia 10), cấp dòng không quá cấp trần
            int n = 0;
            foreach (var slot in new[] { "weapon", "helm", "armor", "pants", "ring" })
                for (int lv = 10; lv <= 95; lv += 15)
                    foreach (var t in Jx2Items.Candidates(slot, lv, null, "nam", "daogia").Take(3))
                    {
                        int detail = int.Parse(t.Id.Split('_')[0]);
                        for (int q = 1; q <= 4; q++)
                            for (int s = 0; s < 6; s++)
                            {
                                var l = Jx2Attrs.Roll(t, t.Lvl, q, new Rng(s * 101 + q * 7 + lv));
                                Assert.LessOrEqual(Jx2Attrs.Lines(l).Count, q, t.Id);
                                foreach (var a in l)
                                {
                                    n++;
                                    if (a.J == null) { Assert.That(a.K == "leech" || a.K == "speed", a.K); continue; }
                                    var r = Jx2Attrs.Get(a.J); Assert.IsTrue(InServerPool(r, detail), t.Id + " dòng " + a.J + " ngoài bể server");
                                    Assert.LessOrEqual(a.L, Jx2Attrs.CapLevel(t.Lvl), t.Id);
                                    if (a.K.StartsWith("proc_")) continue;
                                    int ix = (int)(a.I ?? 0), lvl = (int)a.L; Assert.IsTrue(Jx2Attrs.MagicKey(r.Magics[ix], out _, out double mk));
                                    double div = Jx2Attrs.RAW_DIV * (Jx2Attrs.CURVE[a.K].Pct ? 100 : 1);
                                    double lo = Jx2Attrs.RawMin(r, lvl, ix) / div * System.Math.Abs(mk), hi = Jx2Attrs.RawMax(r, lvl, ix) / div * System.Math.Abs(mk);
                                    double v = System.Math.Abs(a.V), tol = Jx2Attrs.CURVE[a.K].Pct ? 1e-4 : 1;
                                    Assert.That(v, Is.InRange(System.Math.Min(lo, 1) - tol, hi + tol), t.Id + " " + a.K + " cấp " + lvl);
                                }
                            }
                    }
            Assert.Greater(n, 500);
            // Món có mã bộ ở phẩm cao (như đồ Tàng Kiếm ở đấu giá phẩm Thần binh) cũng không có dòng ngẫu nhiên: chỉ dòng cố định của mẫu
            foreach (var t in Jx2Items.ALL)
                if (t.Set != 0 && (t.Slot == "helm" || t.Slot == "weapon") && t.Lvl < 100)
                    Assert.AreEqual(0, Items.FromTpl(t, 77, "vodang", 4).Affix.Count, t.Id + " " + t.Name);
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
        public void LoHiemODauGia()
        {
            // Chủ dự án 16:40: món theo bộ giao dịch được thì có trên Chợ (lô đồ quý ở đấu giá, như đồ Tàng Kiếm), món khóa thì không
            var c = Chars.NewChar("Thiếu hiệp", new NewLook { Gender = "nam" }, BotConfig.DefaultBot(), Economy.SIM_EPOCH + 13 * 3600e3);
            c.Lvl = 85; c.Money = 1e10; var g = new Game(c, 3) { GhOn = true }; g.Enter(World.HOME);
            for (int k = 0; k < 20; k++) { g.Tick(0.05); g.Events.Clear(); }
            int bo = 0; double s0 = Game.AucSlotOf(c.Epoch);
            for (int s = 0; s < 12; s++)
            {
                c.Epoch = Game.AucStartMs(s0 + 1 + s) + 10000; for (int k = 0; k < 22; k++) { g.Tick(0.05); g.Events.Clear(); }
                foreach (var lot in g.AucLots())
                {
                    var t = lot.It?.T != null ? Jx2Items.Get(lot.It.T) : null; if (t == null || t.Set == 0) continue;
                    Assert.IsFalse(TrangBiBo.Locked(t), t.Id + " " + t.Name + " khóa mà lên Chợ");
                    if (!TrangBiBo.FixedOnly(t)) continue;
                    bo++; Assert.IsFalse(lot.It.Bind == true, t.Id); Assert.AreEqual(TrangBiBo.SetQ(t), lot.It.Q, 1e-9, t.Id); Assert.Greater(lot.Market, 0);
                }
            }
            Assert.Greater(bo, 0, "có lô món theo bộ giao dịch được");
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
