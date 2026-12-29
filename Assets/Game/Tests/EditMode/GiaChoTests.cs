// Giá Chợ và cường hóa theo VNG (docs/thiet-ke/gia-cho-cuong-hoa.md, chủ dự án giao 28/12/2026): giá Chợ bằng giá VNG chia 10 (đồ Tàng Kiếm
// 300 tới 500 vàng), Thiên Thạch linh thạch cho mọi món có bảng cường hóa, auto không tự cường hóa, đồ bot
// bày bán hiếm khi từ +7, rất hiếm khi từ +10, không mua của bot rồi bán thương nhân có lãi; cường hóa thất bại về +0, định hồn giữ +7, +10,
// +16..+20 giữ cấp và có bảo hiểm số lần thất bại.
using System;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class GiaChoTests
    {
        bool jx2Was;
        [SetUp] public void Jx2() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;

        const double H = 3600e3, AT21 = Economy.SIM_EPOCH + 13 * H;
        static void Run(Game g, double secs) { for (int i = 0, n = (int)Math.Round(secs / 0.05); i < n; i++) { g.Tick(0.05); g.Events.Clear(); } }
        static double Vang(double dong) => dong / Economy.DONG_PER_VANG;

        static Game Smith()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 3);
            Assert.IsTrue(g.TestBoost("vodang", "daogia")); c.Lvl = 90; g.Refresh();
            var n = World.Npc("jx100_38"); Assert.IsNotNull(n);
            g.Enter(n.Map, new Pt(n.X + 1, n.Y)); g.Player.X = g.Player.Px = n.X + 1; g.Player.Y = g.Player.Py = n.Y;
            Assert.IsTrue(g.Near("smith"), "đứng cạnh Thợ rèn");
            c.Money = 1e13; c.Iron = 1e10; return g;
        }

        [Test]
        public void PhanBoCuongHoaDoBotBay()
        {
            var rng = new Rng(20261228); int n = 200000; var cnt = new int[GiaCho.PLUS_P.Length];
            for (int i = 0; i < n; i++) cnt[(int)GiaCho.RollPlus(rng.Next())]++;
            double ge(int p) { double s = 0; for (int k = p; k < cnt.Length; k++) s += cnt[k]; return s / n; }
            Assert.That(cnt[0] / (double)n, Is.InRange(0.68, 0.72), "70% không cường hóa");
            Assert.That(ge(7), Is.InRange(0.04, 0.06), "từ +7 khoảng 5%");
            Assert.That(ge(10), Is.InRange(0.003, 0.007), "từ +10 khoảng 0,5%");
            Assert.AreEqual(0, GiaCho.RollPlus(0)); Assert.AreEqual(13, GiaCho.RollPlus(0.9999999), "cao nhất +13");
        }

        [Test]
        public void DauGiaHiemDoCongCaoKhongLaiKhiBanThuongNhan()
        {
            var c = Chars.NewChar("Thiếu hiệp", new NewLook { Gender = "nam" }, BotConfig.DefaultBot(), AT21);
            bool jx2 = Jx2Items.LoadDefault();
            c.Lvl = 75; c.Money = 1e10; var g = new Game(c, 3) { GhOn = true }; g.Enter(World.HOME); Run(g, 1);
            double day = Economy.DayOf(AT21), first = day * GiangHo.AUC_PER_DAY; int gear = 0, hi7 = 0, hi10 = 0, bids = 0, dear = 0, dearBid = 0;
            for (double s = first; s < first + GiangHo.AUC_PER_DAY; s++)
            {
                g.C.Epoch = Game.AucStartMs(s) + (GiangHo.AUC_SLOT_S - 2) * 1000;
                foreach (var l in g.AucLots())
                {
                    if (l.Lead != null) bids++;
                    if (l.It == null) continue;
                    gear++; if (l.It.Plus >= 7) hi7++; if (l.It.Plus >= 10) hi10++;
                    // Lô đắt (từ 1.000 vàng, như Tàng Kiếm Hoàng Kim) cũng có bot trả giá nhờ sức mua theo giá lô
                    if (l.Market >= 1000 * Economy.DONG_PER_VANG) { dear++; if (l.Lead != null) dearBid++; }
                    Assert.LessOrEqual(l.It.Plus, 13);
                    // Bán lại cho thương nhân rẻ hơn hẳn giá mua ở chợ
                    Assert.Less(Items.SellPrice(l.It) * 10, l.Start, "giá thương nhân thu mua " + Game.AucName(l));
                }
            }
            Assert.Greater(gear, 500);
            Assert.Less(hi7 / (double)gear, 0.1, "đồ từ +7 hiếm (trước là một nửa số lô ở +7..+10)");
            Assert.Less(hi10 / (double)gear, 0.02, "đồ từ +10 rất hiếm");
            Assert.Greater(bids, 0, "bot vẫn ra giá được với giá VNG (sức mua đấu giá)");
            if (jx2) { Assert.Greater(dear, 0, "có lô từ 1.000 vàng"); Assert.Greater(dearBid / (double)dear, 0.5, "phần lớn lô đắt có bot trả giá"); }
            Assert.GreaterOrEqual(GiaCho.PurseLot(GiaCho.Vang(4500), 1), GiaCho.Vang(4500) * 1.4 - 1, "bot buôn bán chịu tới 1,4 lần giá lô");
        }

        [Test]
        public void GiaTangKiemTheoVng()
        {
            if (!Jx2Items.LoadDefault()) Assert.Ignore("chưa có Jx2Data/items.tsv");
            // Dương Định Quán (bộ Dương Uy, Tàng Kiếm 5x lưu phái 18) và Tử Kim mão (Tàng Kiếm vàng cấp 80)
            var dd = Jx2Items.Get("103_1851"); var hk = Jx2Items.Get("103_95");
            Assert.IsNotNull(dd); Assert.IsNotNull(hk);
            Assert.AreEqual(5, GiaCho.TkBac(dd.Set)); Assert.IsTrue(GiaCho.IsHk("103_95")); Assert.IsTrue(GiaCho.IsHk("103_97"));
            var a = Items.FromTpl(dd, 1, "vodang", TangKiem.TB_Q); var b = Items.FromTpl(hk, 2, "vodang", TangKiem.HK_Q);
            Assert.That(Vang(Game.MarketPrice(a)), Is.InRange(300, 500), "đồ Tàng Kiếm 3.000 tới 5.000 vàng VNG, chia 10");
            Assert.AreEqual(400, Vang(Game.MarketPrice(a)), 1e-6);
            // Tàng Kiếm Hoàng Kim: chủ dự án đặt 2.000 tới 6.000 vàng, vũ khí và quần ở đầu cao
            Assert.AreEqual(4500, Vang(Game.MarketPrice(b)), 1e-6, "Tử Kim mão");
            foreach (var hkt in new[] { "103_95", "100_95", "101_95", "102_38", "102_39", "102_40", "101_97" })
                Assert.That(Vang(Game.MarketPrice(Items.FromTpl(Jx2Items.Get(hkt), 8, "vodang", TangKiem.HK_Q))), Is.InRange(2000, 6000), hkt);
            Assert.AreEqual(5500, Vang(Game.MarketPrice(Items.FromTpl(Jx2Items.Get("101_95"), 8, "vodang", TangKiem.HK_Q))), 1e-6, "Ô kim phục ở đầu cao");
            double p0 = Game.MarketPrice(a); a.Plus = 7; Assert.AreEqual(p0 * 1.4, Game.MarketPrice(a), Economy.DONG_PER_VANG, "+7 đắt hơn 40%");
            a.Plus = 10; Assert.AreEqual(p0 * 2.5, Game.MarketPrice(a), Economy.DONG_PER_VANG);
            Assert.Less(Items.SellPrice(a) * 1000, Game.MarketPrice(a), "thương nhân thu mua rẻ hơn hẳn");
            // Chủ dự án đặt 17:05: bộ Lương Sơn (Cửu Châu, Long Đằng, Phụng Vũ) 2.000 tới 3.000, Thái Hư Huyễn 600, Cửu Thiên Huyền 1.000 tới 1.500;
            // không phụ thuộc phẩm cấp
            foreach (var (tpl, vang) in new[] { ("3_8932", 3000.0), ("4_8943", 3000.0), ("103_3060", 2600.0), ("100_3056", 2300.0), ("101_3060", 2000.0), ("102_3135", 2200.0), ("102_30", 600.0), ("102_130", 1200.0) })
                foreach (double q in new[] { 2.0, 4.0 })
                {
                    var t = Jx2Items.Get(tpl); Assert.IsNotNull(t, tpl);
                    var x = Items.FromTpl(t, 9, "vodang", q);
                    Assert.AreEqual(vang, Vang(Game.MarketPrice(x)), 1e-6, t.Name + " phẩm " + q);
                }
            // Đồ ngẫu nhiên phẩm 3 trở xuống giữ công thức cũ (VNG không có bậc này)
            var r = Items.MakeItem(new Rng(3), 3, "vodang", 60, 2, "helm");
            Assert.AreEqual(Items.SellPrice(r) * GiangHo.PRICE_K * 1.2, Game.MarketBase(r), 1e-6);
        }

        [Test]
        public void GiaMonTheoBo()
        {
            // Chủ dự án 21:05 ngày 28/12/2026: Bạch Kim Viêm Đế rẻ hơn đồ Tàng Kiếm; tra web, thiếu thì theo bậc (gia-cho-cuong-hoa.md mục 9)
            if (!Jx2Items.LoadDefault()) Assert.Ignore("chưa có Jx2Data/items.tsv");
            ItemTpl Of(double set, string slot) { var t = Jx2Items.ALL.Find(x => x.Set == set && x.Slot == slot); Assert.IsNotNull(t, set + " " + slot); return t; }
            double P(ItemTpl t, double q = 0) { var it = Items.FromTpl(t, 9, "vodang"); if (q > 0) it.Q = q; return Vang(Game.MarketPrice(it)); }
            double Hk(string slot) => P(Jx2Items.Get(slot == "helm" ? "103_95" : slot == "armor" ? "100_95" : "101_95"));
            // Tàng Kiếm thường theo đúng TkFloor: món thật của bộ Dương Uy (5x) và bộ 7x cùng lưu phái
            foreach (int bac in new[] { 5, 7 })
                foreach (var tk in TangKiem.TkPieces(18, bac, "nam"))
                    Assert.AreEqual(GiaCho.TkFloor(tk.Slot, tk.Lvl), Vang(Game.MarketPrice(Items.FromTpl(tk, 3, "vodang", TangKiem.TB_Q))), 1e-6, tk.Name);
            // Chuỗi Viêm Đế theo công thức VNG: Bạch Kim > Thiên Chi > Viêm Đế > Tàng Kiếm 7x; Bạch Kim đắt hơn Tàng Kiếm Hoàng Kim cùng ô, trong
            // khung 2.000 tới 12.000 vàng chủ dự án gửi
            foreach (var slot in new[] { "helm", "armor", "pants" })
            {
                double bk = P(Of(30035, slot)), vd = P(Of(80001, slot));
                Assert.That(bk, Is.InRange(2000, 12000), "Bạch Kim Viêm Đế " + slot);
                Assert.Greater(bk, Hk(slot), "Bạch Kim đắt hơn Tàng Kiếm Hoàng Kim " + slot);
                Assert.AreEqual(bk, P(Of(30037, slot)), 1e-6, "hai dáng cùng giá");
                if (slot != "pants") { double tc = P(Of(80065, slot)); Assert.Greater(bk, tc); Assert.Greater(tc, vd, "Thiên Chi đắt hơn Viêm Đế"); }
                Assert.Greater(vd, GiaCho.TkFloor(slot, 70) * 5, "Viêm Đế đắt hơn hẳn Tàng Kiếm 7x");
            }
            Assert.AreEqual(9700, P(Of(30035, "armor")), 1e-6, "Bạch Kim Viêm Đế Giáp (trước khoảng 196 vàng)");
            Assert.AreEqual(12000, P(Of(30016, "weapon")), 1e-6, "Đại Việt Yên");
            Assert.Greater(P(Of(30016, "weapon")), P(Of(30001, "weapon")), "Đại Việt Yên đắt hơn Việt Yên");
            Assert.Greater(P(Of(32062, "armor")), P(Of(31230, "armor")), "Vô Song Chiến Thần là bản nâng của Thiên Hạ Vô Song");
            Assert.AreEqual(1200, P(Of(88001, "ring")), 1e-6, "Hiên Viên Thần binh ngang Cửu Thiên Huyền");
            // Mọi món theo bộ giao dịch được: không rẻ hơn Tàng Kiếm thường cùng cấp, cùng ô; Cực phẩm cấp 70 trở lên không rẻ hơn Thái Hư; giá theo
            // bộ, không theo phẩm của món (món cũ trong save); bán thương nhân rẻ hơn hẳn
            int n = 0;
            foreach (var t in Jx2Items.ALL)
            {
                if (t.Line == null || TrangBiBo.NoTrade(t) || GiaCho.IsLs(t.Set)) continue;
                n++; double p = P(t);
                // Đồ sư môn tính riêng theo bộ, không áp luật sàn (chủ dự án duyệt 22:35)
                if (t.Line != "sm") Assert.GreaterOrEqual(p, GiaCho.TkFloor(t.Slot, t.Lvl) - 1e-6, t.Id + " " + t.Name);
                if (t.Line != "sm" && t.Lvl >= 70) Assert.GreaterOrEqual(p, GiaCho.TkFloor(t.Slot, 70) - 1e-6, t.Id + " " + t.Name);
                if (TrangBiBo.SetQ(t) >= 3 && t.Lvl >= 70) Assert.GreaterOrEqual(p, GiaCho.THAI_HU_GAME, t.Id + " " + t.Name);
                Assert.AreEqual(p, P(t, 2), 1e-6, "giá không theo phẩm của món " + t.Id);
                var it = Items.FromTpl(t, 9, "vodang"); Assert.Less(Items.SellPrice(it) * 1000, Game.MarketPrice(it), t.Id);
            }
            Assert.Greater(n, 300, "món theo bộ giao dịch được");
            // Bể lô hiếm ở đấu giá: mọi món từ Tàng Kiếm 7x trở lên khi cấp từ 70
            foreach (var br in new[] { "daogia", "votong" })
                foreach (int sex in new[] { 1, 2 })
                    foreach (var t in TrangBiBo.MarketPool(100, sex, br))
                        if (t.Lvl >= 70) Assert.GreaterOrEqual(P(t), GiaCho.TkFloor(t.Slot, 70) - 1e-6, t.Name);
            // Đồ sư môn (chủ dự án duyệt 22:35 ngày 28/12/2026): bộ 2 rẻ hơn Tàng Kiếm 5x cùng ô, giá tăng dần theo bộ 1..5 ở mọi ô
            foreach (var t in Jx2Items.ALL)
                if (t.Line == "sm" && t.LTier == 2) Assert.Less(P(t), GiaCho.TkFloor(t.Slot, 50), "sư môn bộ 2 rẻ hơn Tàng Kiếm 5x: " + t.Name);
            foreach (var slot in new[] { "weapon", "helm", "armor", "pants", "ring" })
            {
                double prev = 0;
                for (int b = 1; b <= 5; b++)
                {
                    var t = Jx2Items.ALL.Find(x => x.Line == "sm" && x.LTier == b && x.Slot == slot); if (t == null) continue;
                    double p = P(t); Assert.Greater(p, prev, "sư môn bộ " + b + " " + slot + " đắt hơn bộ trước"); prev = p;
                    foreach (var u in Jx2Items.ALL) if (u.Line == "sm" && u.LTier == b && u.Slot == slot) Assert.AreEqual(p, P(u), 1e-6, "cùng bộ cùng ô cùng giá: " + u.Name);
                }
            }
            Assert.AreEqual(3000, P(Jx2Items.ALL.Find(x => x.Line == "sm" && x.LTier == 4 && x.Slot == "weapon")), 1e-6, "sư môn bộ 4 vũ khí ngang Thần binh theo bộ cấp 70");
            // Mảnh Bạch Kim ở đấu giá: chủ dự án đặt 199 tới 599 vàng mỗi mảnh (1 linh thạch = 1 vàng)
            Assert.That(GiangHo.AUC_BK_LST * GiangHo.LT_BAC / Economy.BAC_PER_VANG, Is.InRange(199, 599));
        }

        [Test]
        public void KimXaTheoGiaTuiAutoKhongCuongHoa()
        {
            // Kim Xà theo giá Túi Trang Bị Kim Xà ở Ngự Các (150 xu = 300 linh thạch = 300 vàng), không chia 10
            if (KimXa.PIECES.Length > 0)
            {
                var kx = KimXa.Make(KimXa.PIECES[0], 1, new Rng(1));
                Assert.AreEqual(Shops.LsTOf(KimXa.BAG), Vang(Game.MarketPrice(kx)), 1e-6);
            }
            Assert.AreEqual(0, BotConfig.DefaultBot().EnhanceTo, "auto không tự cường hóa");
        }

        [Test]
        public void ThienThachLinhThachMoiMon()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 3);
            Assert.IsTrue(g.TestBoost("vodang", "daogia")); c.Lvl = 90; g.Refresh();
            var n = World.Npc(Game.SMITH_LUU); Assert.IsNotNull(n);
            g.Enter(n.Map, new Pt(n.X + 1, n.Y)); g.Player.X = g.Player.Px = n.X + 1; g.Player.Y = g.Player.Py = n.Y;
            c.Mats[Shops.MatKey(MonPhoBan.TT_LINH_THACH, false)] = 3;
            var helm = Items.MakeItem(new Rng(2), c.NextId++, c.Sect, 80, 2, "helm"); c.Bag.Add(helm);
            var ring = Items.MakeItem(new Rng(3), c.NextId++, c.Sect, 80, 2, "ring"); c.Bag.Add(ring);
            Assert.IsNull(g.TtLinhWhy(helm)); Assert.IsTrue(g.TtLinh(helm)); Assert.AreEqual(7, helm.Plus, "nón lên thẳng +7");
            Assert.IsNotNull(g.TtLinhWhy(helm), "đã +7");
            Assert.IsNotNull(g.TtLinhWhy(ring), "trang sức không có bảng cường hóa");
            Assert.AreEqual(2, c.Mats[Shops.MatKey(MonPhoBan.TT_LINH_THACH, false)], "tốn một viên");
        }

        [Test]
        public void CuongHoaThatBaiVeKhongDinhHonGiuCap()
        {
            var g = Smith(); var c = g.C;
            var it = Items.MakeItem(new Rng(5), c.NextId++, c.Sect, 80, 2, "helm"); c.Bag.Add(it);
            // Không định hồn: thất bại từ +1..+15 về +0
            bool f = false; for (int i = 0; i < 300 && !f; i++) { it.Plus = 8; if (g.Enhance(it) == "fail") { f = true; Assert.AreEqual(0, it.Plus); } }
            Assert.IsTrue(f);
            f = false; for (int i = 0; i < 300 && !f; i++) { it.Plus = 3; if (g.Enhance(it) == "fail") { f = true; Assert.AreEqual(0, it.Plus, "cấp thấp cũng về +0 như engine"); } }
            Assert.IsTrue(f);
            // Định hồn +7 ở Thợ rèn: tốn một viên, thất bại từ +7 trở lên về +7, dưới +7 vẫn về +0
            c.Mats[Shops.MatKey(TrangBiBoCt.DINH_HON, false)] = 1;
            Assert.IsNull(g.SoulWhy(it, false)); Assert.IsTrue(g.Soul(it, false)); Assert.IsTrue(KimXa.HasDh(it, KimXa.DH7));
            Assert.AreEqual(0, c.Mats[Shops.MatKey(TrangBiBoCt.DINH_HON, false)]); Assert.IsNotNull(g.SoulWhy(it, false), "đã định hồn");
            f = false; for (int i = 0; i < 300 && !f; i++) { it.Plus = 9; if (g.Enhance(it) == "fail") { f = true; Assert.AreEqual(7, it.Plus); } }
            Assert.IsTrue(f);
            f = false; for (int i = 0; i < 300 && !f; i++) { it.Plus = 5; if (g.Enhance(it) == "fail") { f = true; Assert.AreEqual(0, it.Plus); } }
            Assert.IsTrue(f);
            Assert.AreEqual(0, Items.FailTo(new Item { Slot = "helm", Dh = KimXa.DH10 }, 9), "Đại Định Hồn chỉ giữ từ +10");
            Assert.AreEqual(10, Items.FailTo(new Item { Slot = "helm", Dh = KimXa.DH10 }, 12));
        }

        [Test]
        public void TrangSucKhongCuongHoaDuoc()
        {
            // Chủ dự án chốt 29/12/2026 "Ẩn cường hóa trang sức đi": lệnh trả lý do, không trừ tiền, không đổi cấp; vũ khí, mão vẫn cường hóa
            var g = Smith(); var c = g.C;
            var ring = Items.MakeItem(new Rng(9), c.NextId++, c.Sect, 80, 2, "ring"); c.Bag.Add(ring); ring.Plus = 3;
            c.Mats[Shops.MatKey(TrangBiBoCt.DINH_HON, false)] = 1;
            double money = c.Money, iron = c.Iron;
            Assert.AreEqual(Items.JEWEL_NO_ENH, g.EnhanceWhy(ring)); Assert.AreEqual("Trang sức không cường hóa được.", g.EnhanceWhy(ring, true));
            Assert.AreEqual("no", g.Enhance(ring)); Assert.AreEqual("no", g.Enhance(ring, true));
            Assert.AreEqual(Items.JEWEL_NO_ENH, g.SafeWhy(ring)); Assert.AreEqual(Items.JEWEL_NO_ENH, g.SoulWhy(ring, false));
            Assert.IsFalse(g.Soul(ring, false)); Assert.AreEqual(1, c.Mats[Shops.MatKey(TrangBiBoCt.DINH_HON, false)], "không tốn viên định hồn");
            Assert.AreEqual(3, ring.Plus); Assert.AreEqual(money, c.Money); Assert.AreEqual(iron, c.Iron);
            Assert.AreEqual("", Items.PlusTag(ring), "tên trang sức không có +N");
            var helm = Items.MakeItem(new Rng(10), c.NextId++, c.Sect, 80, 2, "helm"); c.Bag.Add(helm);
            Assert.IsNull(g.EnhanceWhy(helm)); Assert.AreEqual("ok", g.Enhance(helm), "+0 lên +1 chắc chắn thành công");
            Assert.AreEqual(1, helm.Plus); Assert.AreEqual(" +1", Items.PlusTag(helm)); Assert.Less(c.Money, money);
        }

        [Test]
        public void TrenMuoiLamGiuCapVaBaoHiem()
        {
            var g = Smith(); var c = g.C;
            var w = Items.MakeItem(new Rng(7), c.NextId++, c.Sect, 80, 2, "weapon"); c.Bag.Add(w);
            var ring = Items.MakeItem(new Rng(8), c.NextId++, c.Sect, 80, 2, "ring"); c.Bag.Add(ring);
            ring.Plus = 15; Assert.AreEqual("no", g.Enhance(ring), "trang sức không cường hóa được");
            w.Plus = 15; int fails = 0; string r;
            while ((r = g.Enhance(w)) == "fail") { fails++; Assert.AreEqual(15, w.Plus, "thất bại giữ cấp"); Assert.AreEqual(fails, g.EnhPts(w)); }
            Assert.AreEqual("ok", r); Assert.AreEqual(16, w.Plus);
            Assert.LessOrEqual(fails, Items.ENH_PITY[0], "đủ 15 lần thất bại thì lần kế chắc chắn thành công");
            Assert.AreEqual(0, g.EnhPts(w), "lên cấp thì xóa điểm");
            w.Plus = 19; fails = 0; while (g.Enhance(w) == "fail") fails++;
            Assert.AreEqual(20, w.Plus); Assert.LessOrEqual(fails, Items.ENH_PITY[4]);
            Assert.AreEqual("no", g.Enhance(w), "tối đa +20");
        }
    }
}
