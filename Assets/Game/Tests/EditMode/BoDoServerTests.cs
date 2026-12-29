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
            Assert.AreEqual(1417, bo, "số món theo bộ khác (gen_items.py; 6 món Chiến Cuồng Nhậm Hiệp, Kiếm Tôn thêm 29/12/2026)");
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
            // Món có mã bộ ở phẩm cao (như đồ Tàng Kiếm ở đấu giá phẩm Thần binh) cũng không có dòng ngẫu nhiên: chỉ dòng cố định của mẫu; món dưỡng
            // thành có mã bộ (Thiên Hạ Vô Song…, docs/thiet-ke/duong-thanh.md) chỉ có dòng dưỡng thành
            foreach (var t in Jx2Items.ALL)
                if (t.Set != 0 && (t.Slot == "helm" || t.Slot == "weapon") && t.Lvl < 100)
                {
                    var it = Items.FromTpl(t, 77, "vodang", 4); var dt = KimXa.Dt(t.Id);
                    if (dt == null) Assert.AreEqual(0, it.Affix.Count, t.Id + " " + t.Name);
                    else Assert.IsTrue(it.Affix.All(a => KimXa.LineOf(dt, a.J) != null), t.Id + " " + t.Name);
                }
        }

        [Test]
        public void TiemNangNgauNhienChiDongNho()
        {
            // Chủ dự án 28/12/2026 tối: "đồ lẻ mà tăng điểm tiềm năng lớn thế". Dòng tiềm năng gieo ngẫu nhiên chỉ từ 94 tới 98 (Gân cốt, Sức mạnh,
            // Thân pháp, Linh hoạt, Nội công 20;30, cờ 0): ở cấp đồ 24 tối đa 11, 36 tối đa 14, 50 tối đa 17, từ 65 tối đa 20; dòng 245…, 13014…
            // (250;100) không gieo
            foreach (var id in new[] { "94", "95", "96", "97", "98" }) Assert.IsTrue(Jx2Attrs.Get(id).Match, id);
            foreach (var id in new[] { "13014", "13015", "13016", "13017", "13018", "1510", "14895", "245" })
                foreach (var d in new[] { 0, 2, 4, 100, 101, 102, 103 }) Assert.IsFalse(Jx2Attrs.Eligible(Jx2Attrs.Get(id), d), id + " trên loại " + d);
            var pot = new[] { "coluc", "noinang", "thechat", "phanxa", "cambien" };
            var want = new Dictionary<int, double> { [24] = 11, [36] = 14, [50] = 17, [70] = 20, [90] = 20 };
            foreach (var kv in want)
                foreach (var slot in new[] { "weapon", "helm", "armor", "pants", "ring" })
                    foreach (var t in Jx2Items.Candidates(slot, kv.Key, null, "nam", "daogia").Take(2))
                        for (int s = 0; s < 60; s++)
                            foreach (var a in Jx2Attrs.Roll(t, kv.Key, 4, new Rng(s * 13 + kv.Key)))
                            {
                                if (System.Array.IndexOf(pot, a.K) < 0) continue;
                                Assert.That(int.Parse(a.J), Is.InRange(94, 98), t.Id + " " + a.K + " dòng " + a.J);
                                Assert.LessOrEqual(a.V, kv.Value, t.Id + " cấp " + kv.Key);
                                var it = new Item { Id = 1, Slot = t.Slot, T = t.Id, Lvl = kv.Key, Q = 1, Affix = new List<Affix> { a } };
                                Assert.IsTrue(Jx2Attrs.RangeOf(a, t, kv.Key, out double lo, out double hi)); Assert.AreEqual(1, lo, 1e-9); Assert.AreEqual(kv.Value, hi, 1e-9);
                            }
            // Đơn vị: dòng server ghi điểm (Giảm độc sát /1) in số điểm, không thêm %
            var g82 = Jx2Attrs.Line(Jx2Attrs.Get("82"), 3, 1, 50, 1, true);
            StringAssert.DoesNotContain("%", Jx2Attrs.RowText(Jx2Attrs.Get("82"), 3, g82));
        }

        [Test]
        public void DoCuDoiLanHai()
        {
            // Hai món trong ảnh của chủ dự án (save đã qua lần đổi thứ nhất): Khinh Giáp trang cấp 24 Cực phẩm có Thân Pháp +9 (dòng 96), Dẻo Dai +50
            // (dòng 13014), Kháng ngũ hành (dòng 14895); Xích Đồng trụ cấp 36 Thần binh có độc sát, Sức Mạnh +1 (dòng 95), Linh Hoạt +53 (dòng 13018), giảm
            // nửa thọ thương 56% (dòng 1510). Nạp lại: dòng hợp lệ giữ, dòng ngoài bể thay bằng dòng của bể cùng cấp dòng; số dòng, cường hóa, khóa giữ
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Mats[Game.K_DONG_RAW] = 1;
            var quan = new Item { Id = 501, Slot = "pants", T = "101_6", Lvl = 24, Q = 3, Plus = 11, Bind = true, Dur = 100, DurMax = 100, PDef = 20, MDef = 20,
                Affix = new List<Affix> { new Affix { K = "phanxa", V = 9, J = "96", L = 4 }, new Affix { K = "thechat", V = 50, J = "13014", L = 4 }, new Affix { K = "res", V = 0.083, J = "14895", L = 1 } } };
            var ao = new Item { Id = 502, Slot = "armor", T = "100_10", Lvl = 36, Q = 4, Plus = 11, Dur = 100, DurMax = 100, PDef = 20, MDef = 20,
                Affix = new List<Affix> { new Affix { K = "coluc", V = 1, J = "95", L = 1 }, new Affix { K = "cambien", V = 53, J = "13018", L = 5 }, new Affix { K = "halfDmg", V = 0.56, J = "1510", L = 5 } } };
            c.Equip["pants"] = quan; c.Equip["armor"] = ao;
            new Game(c, 7);
            Assert.AreEqual(1, c.Mats[Game.K_DONG_RAW2], 1e-9);
            foreach (var (it, n) in new[] { (quan, 3), (ao, 3) })
            {
                Assert.AreEqual(n, Jx2Attrs.Lines(it.Affix).Count, it.T + " giữ số dòng");
                int detail = int.Parse(it.T.Split('_')[0]);
                foreach (var a in it.Affix) Assert.IsTrue(Jx2Attrs.Eligible(Jx2Attrs.Get(a.J), detail), it.T + " dòng " + a.J + " phải trong bể server");
                Assert.AreEqual(11, it.Plus, 1e-9);
            }
            Assert.IsTrue(quan.Affix.Exists(a => a.J == "96" && a.V == 9), "Thân Pháp +9 của dòng 96 giữ nguyên");
            Assert.IsTrue(ao.Affix.Exists(a => a.J == "95" && a.V == 1), "Sức Mạnh +1 của dòng 95 giữ nguyên");
            Assert.IsTrue(quan.Bind == true && ao.Bind != true, "khóa giữ như cũ");
            foreach (var a in quan.Affix.Concat(ao.Affix)) Assert.IsFalse((a.K == "thechat" || a.K == "cambien") && a.V > 14, a.K + " +" + a.V);
            TestContext.WriteLine("Khinh Giáp trang: " + string.Join("; ", Jx2Attrs.Lines(quan.Affix)) + " | " + string.Join("; ", Jx2Attrs.RangeTexts(quan)));
            TestContext.WriteLine("Xích Đồng trụ: " + string.Join("; ", Jx2Attrs.Lines(ao.Affix)) + " | " + string.Join("; ", Jx2Attrs.RangeTexts(ao)));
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
