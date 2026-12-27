// Vòng M7 của docs/thiet-ke/mat-tich-day-du.md (mục 12): "[Siêu] Mật Tịch Siêu Cấp 99" theo VNG (Data/MatTich99.cs) và Lương Sơn 10%.
using System;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class MatTich99Tests
    {
        [SetUp]
        public void Nap()
        {
            if (!Jx2Books.LoadDefault()) Assert.Ignore("chưa có Jx2Data/books.tsv, jue.tsv (chạy Tools/Jx2Gen/gen_books.py)");
        }

        static Game Real(string sect, string branch, double lvl = 99)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Sect = sect; c.Branch = branch; c.Lvl = lvl;
            var g = new Game(c, 5); g.Events.Clear(); return g;
        }
        static int Idx(string k) => Array.IndexOf(Attrs.ATTR_IDS, k);
        static Stats With(Game g, int n)
        {
            g.BookOff();
            if (n > 0) { var b = g.GainBook(n); Assert.IsTrue(g.BookEquip(b.Id), g.BookWhy(b)); b.Thanh = 10; }
            g.Refresh(); return Chars.CalcStats(g.C);
        }

        [Test]
        public void HaiMuoiHaiCuonTheoBiDien()
        {
            var l = Jx2Books.BOOKS.Where(b => b.Grp == MatTich99.GRP).ToList();
            Assert.AreEqual(22, l.Count);
            Assert.AreEqual(Jx2Books.BOOKS.Count, Jx2Books.BOOK.Count, "không trùng id sách");
            var r = new Rng(3);
            for (int i = 0; i < l.Count; i++)
            {
                var d = l[i]; var bd = Jx2Books.Book(MatTich99.ROWS[i].Bd);
                Assert.AreEqual(MatTich99.BookId(i), d.Id); Assert.AreEqual(99, d.Lvl, d.Name); Assert.AreEqual(bd.Route, d.Route, d.Name);
                StringAssert.StartsWith("[Siêu] Mật Tịch ", d.Name); Assert.AreEqual(bd.Icon, d.Icon, "icon Bí Điển cùng hệ phái"); Assert.AreEqual(bd.Big, d.Big);
                // Bốn dòng khởi điểm 22/1/22/22 (ngoại công) hay 1/22/22/22 (nội công) theo đúng chỗ dòng 1 của Bí Điển; 3 trang như Bí Điển
                var b = Jx2Books.Make(d, r, 1); var b0 = Jx2Books.Make(bd, r, 2);
                for (int k = 0; k < 4; k++) Assert.AreEqual(b0.S[k] == 1 ? 1 : 22, b.S[k], d.Name + " dòng " + (k + 1));
                Assert.AreEqual(3, b.Pg, d.Name);
                // Chiêu chủ động của Bí Điển (không có chiêu mới) và tâm pháp [Siêu] dải riêng
                Assert.AreEqual(2, d.Skills.Length); Assert.AreEqual(bd.Skills[0], d.Skills[0], d.Name);
                var tp = Skills.SKILL[MatTich99.TpId(i)]; Assert.IsNotNull(tp, d.Name);
                Assert.AreEqual("jx" + d.Skills[1], tp.Id); Assert.IsTrue(tp.Book); Assert.AreEqual(d.Branch, tp.Branch); Assert.AreEqual(99, tp.Unlock);
                Assert.AreEqual(10, Skills.MaxLv(tp)); Assert.IsTrue(MatTich99.IsTamPhap(tp.Id));
            }
            Assert.IsNull(Skills.SKILL["jx" + (MatTich99.TP0 + 22)], "dải tâm pháp chỉ 22 id");
        }

        [Test]
        public void ThanhMuoiCong150VaPhaDichVoCu100()
        {
            var g = Real("thieulam", "jx2"); var s0 = With(g, 0); var sb = With(g, 30045); var s1 = With(g, MatTich99.BookId(0));
            foreach (var k in Jx2Attrs.POT5) Assert.AreEqual(150, s1.Pot[Idx(k)] - s0.Pot[Idx(k)], 1e-9, k + ": thay dòng 10–100 của Bí Điển, không cộng hai lần");
            Assert.AreEqual(100, s1.PhaDich - s0.PhaDich, 1e-9); Assert.AreEqual(100, s1.VoCu - s0.VoCu, 1e-9);
            // Phần tâm pháp trung cấp (công lực +5%) giữ như Bí Điển: lực đánh chỉ khác phần tiềm năng thêm 50 mỗi loại, nên cao hơn Bí Điển
            Assert.Greater(s1.PatkMax, sb.PatkMax);
            var tp0 = Skills.At(Skills.SKILL[MatTich99.TpId(0)], 10).Passive; var bp0 = Skills.At(Skills.SKILL["jx30224"], 10).Passive;
            Assert.AreEqual(bp0["atkP"], tp0["atkP"], 1e-12); Assert.AreEqual(150, tp0["allPot5"], 1e-9);
            var c = g.C;
            Assert.AreEqual(10, c.Skills["jx30223"], "chiêu chủ động của Bí Điển"); Assert.AreEqual(10, c.Skills[MatTich99.TpId(0)]);
            Assert.AreEqual(0, c.Skills["jx30224"], "không giữ tâm pháp Bí Điển");
            Assert.AreEqual(MatTich99.BookId(0), g.BookOfSkillWorn("jx30223").Id, "thẻ chiêu đọc tâm pháp của cuốn đang mang");
            CollectionAssert.AreEqual(new[] { "jx30223", MatTich99.TpId(0) }, g.BookSkills.Select(x => x.Id).ToArray());
            // Thành 1: 60, 10, 10
            g.BookWorn.Thanh = 1; g.Refresh(); var s2 = Chars.CalcStats(c);
            foreach (var k in Jx2Attrs.POT5) Assert.AreEqual(60, s2.Pot[Idx(k)] - s0.Pot[Idx(k)], 1e-9, k);
            Assert.AreEqual(10, s2.PhaDich - s0.PhaDich, 1e-9); Assert.AreEqual(10, s2.VoCu - s0.VoCu, 1e-9);
            // Đỡ đòn, Bỏ qua đỡ đòn chỉ hiện
            var tp = Skills.SKILL[MatTich99.TpId(0)];
            CollectionAssert.AreEqual(MatTich99.NOCORE, tp.Lines); Assert.IsFalse(tp.LineOn[0] || tp.LineOn[1]); Assert.AreEqual(10, tp.LineVals[1][9], 1e-9);
            g.BookOff(); Assert.AreEqual(0, c.Skills[MatTich99.TpId(0)]); Assert.AreEqual(30045, g.BookOfSkillWorn("jx30223").Id);
        }

        [Test]
        public void CapDeo99VaTenBac()
        {
            var g = Real("vodang", "daogia", 98); var b = g.GainBook(MatTich99.BookId(8));
            StringAssert.Contains("Cần cấp 99", g.BookWhy(b)); g.C.Lvl = 99; Assert.IsNull(g.BookWhy(b));
            Assert.AreEqual("Mật Tịch Siêu Cấp 99", Jx2Books.TierName(MatTich99.GRP));
            Assert.Greater(Jx2Books.GrpRank(MatTich99.GRP), Jx2Books.GrpRank("bidien"));
        }

        [Test]
        public void AutoSimMangSieuTrenBiDien()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Bot.AutoQuest = true; c.Bot.AutoEquip = true;
            c.Sect = "thieulam"; c.Branch = "jx2"; c.Lvl = 98;
            var g = new Game(c, 7); var bot = new LacKiem.Bot.Bot(g); bot.Start();
            void Go(double s) { for (int i = 0; i < s / 0.05; i++) { g.Tick(0.05); bot.Tick(0.05); g.Events.Clear(); } }
            var bd = g.GainBook(30045); bd.Thanh = 9; var sx = g.GainBook(MatTich99.BookId(0));
            Go(2); Assert.AreEqual(bd.Id, c.BookOn, 1e-9, "chưa đủ cấp 99 thì giữ Bí Điển");
            c.Lvl = 99; g.Rev++; Go(8); Assert.AreEqual(sx.Id, c.BookOn, 1e-9, "bậc [Siêu] trên Bí Điển dù chưa có thành");
        }

        /// <summary>Nhân vật Thiếu Lâm Võ Tông cấp 99 đứng ở map</summary>
        static Game Hero(string map)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 9);
            Assert.IsTrue(g.TestBoost("thieulam", "votong")); c.Lvl = 99; g.Refresh(); g.Enter(map); g.Events.Clear(); return g;
        }

        [Test]
        public void DoiONhaSuuTam()
        {
            var g = Hero(MatTichNguon.NPC_MAP); var c = g.C;
            c.Mats[TrangBiBo.CANG] = 9; c.Mats[TrangBiBo.KIM] = 10;
            StringAssert.Contains("Thiên Cang Lệnh", g.MtTradeWhy("s99_lenh10"));
            c.Mats[TrangBiBo.CANG] = 10;
            var b = g.MtTrade("s99_lenh10"); Assert.AreEqual(MatTich99.GRP, Jx2Books.Book(b.N).Grp, "hệ phái ngẫu nhiên");
            Assert.AreEqual(0, g.MtGoods(TrangBiBo.CANG), 1e-9); Assert.AreEqual(0, g.MtGoods(TrangBiBo.KIM), 1e-9);
            c.Mats[MatTichNguon.MANH99] = 99;
            StringAssert.Contains("Mảnh Mật Tịch 99", g.MtTradeWhy("s99_manh100"));
            c.Mats[MatTichNguon.MANH99] = 100;
            Assert.AreEqual(MatTich99.BookId(1), g.MtTrade("s99_manh100").N, "[Siêu] Mật Tịch Tiềm Long Tịch Diệt đúng hệ phái");
            Assert.AreEqual(0, g.MtGoods(MatTichNguon.MANH99), 1e-9);
            Assert.IsNotNull(ItemLooks.Goods(MatTichNguon.MANH99)); StringAssert.Contains("Mật Tịch Siêu Cấp 99", Shops.UseLine(MatTichNguon.MANH99, true));
            Assert.IsNotNull(g.UseGoodsWhy(MatTichNguon.MANH99), "mảnh không dùng ở Túi đồ");
        }

        [Test]
        public void MuaManhOTuBaoTrai()
        {
            var g = Hero(DanhVong.NPC_MAP); var c = g.C; int f = MatTichNguon.MANH99_DV;
            Assert.AreEqual("Tụ Bảo Trai", DanhVong.FACTIONS[f].Name);
            c.Mats[DanhVong.Key(f)] = MatTichNguon.PopSieu - 1; c.Mats[VanSuc.HAO_HIEP] = 110;
            StringAssert.Contains("Vạn người ngưỡng mộ", g.MtTradeWhy("manh99_10"));
            c.Mats[DanhVong.Key(f)] = MatTichNguon.PopSieu;
            Assert.IsNull(g.MtTrade("manh99_10")); Assert.IsNull(g.MtTrade("manh99_1"));
            Assert.AreEqual(11, g.MtGoods(MatTichNguon.MANH99), 1e-9); Assert.AreEqual(0, g.MtGoods(VanSuc.HAO_HIEP), 1e-9);
            StringAssert.Contains("Hào Hiệp Lệnh", g.MtTradeWhy("manh99_1"));
            CollectionAssert.AreEqual(new[] { "dv_cao_2", "dv_sieu_2", "manh99_1", "manh99_10" }, MatTichNguon.TradesOf(MatTichNguon.ScopeDv(f)).Select(t => t.Id).ToArray());
            Assert.IsEmpty(MatTichNguon.TradesOf(MatTichNguon.ScopeDv(0)).Where(t => t.OutGoods != null), "chỉ Tụ Bảo Trai bán mảnh");
        }

        [Test]
        public void LuongSonTuiMuoiPhanTram()
        {
            Assert.AreEqual(0.10, MatTichNguon.LS_BAG_P, 1e-12);
            var r = new Rng(12345); int n = 200000, hit = 0;
            for (int i = 0; i < n; i++) if (MatTichNguon.LsBag(4, r.Next())) hit++;
            Assert.AreEqual(0.10, hit / (double)n, 0.003, "khoảng 10% mỗi lần hạ boss nhóm 4");
            for (int i = 0; i < 1000; i++) Assert.IsFalse(MatTichNguon.LsBag(3, r.Next()), "chỉ boss nhóm 4");
        }
    }
}
