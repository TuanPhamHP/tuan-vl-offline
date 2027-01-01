// Bàn đổi điểm Thiên Môn Trận ở Quách Quân Bằng (docs/thiet-ke/trang-bi-su-mon-chien-truong.md mục 12, Data/TrangBiBoDd.cs): Tinh Khắc (tk0),
// Thiên Nghĩa (tn0) đổi thẳng bằng điểm tích lũy Thiên Môn Trận theo bảng tmz_head.lua, món ra +0, khóa; quầy hợp lưu phái, giới tính, dáng;
// vũ khí Minh Giáo có như phái khác; điểm mỗi trận theo thắng thua và loại Quân Công Chương (ThienMonTran.MarkOf).
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class TinhKhacThienNghiaTests
    {
        const string NPC = ThienMonTran.SIGNUP, K = ThienMonTran.K_MARK;

        static Game Make(string sect = "vodang", string branch = "daogia", string gender = "nam", bool near = true)
        {
            if (!Jx2Items.LoadDefault()) Assert.Ignore("chưa có Jx2Data/items.tsv");
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Gender = gender; var g = new Game(c, 7); g.StartTest(sect, branch);
            c.Mats[K] = 0; if (near) Near(g); g.Refresh(); g.Events.Clear(); return g;
        }
        static void Near(Game g) { var n = World.Npc(NPC); Assert.IsNotNull(n); g.Enter(n.Map, new Pt(n.X, n.Y)); g.Player.X = g.Player.Px = n.X; g.Player.Y = g.Player.Py = n.Y + 1; g.Events.Clear(); }
        static double Pts(string recipe, string group) => TrangBiBoCt.Mats(TrangBiBoDd.TMT_COSTS.Single(x => x.Recipe == recipe && x.Group == group)).Single().n;

        /// <summary>Giá theo tmz_head.lua (Tinh Khắc 1.600, vũ khí 2.600; Thiên Nghĩa 3.200, vũ khí 5.200; trang sức như nón), không tốn vàng; điểm mỗi trận, trần 20.000</summary>
        [Test]
        public void BangGiaVaDiem()
        {
            Assert.AreEqual(1600, Pts(TrangBiBoDd.TK0, "nón"), 1e-9); Assert.AreEqual(1600, Pts(TrangBiBoDd.TK0, "áo"), 1e-9); Assert.AreEqual(1600, Pts(TrangBiBoDd.TK0, "quần"), 1e-9);
            Assert.AreEqual(2600, Pts(TrangBiBoDd.TK0, "vũ khí"), 1e-9); Assert.AreEqual(1600, Pts(TrangBiBoDd.TK0, "trang sức"), 1e-9);
            Assert.AreEqual(3200, Pts(TrangBiBoDd.TN0, "nón"), 1e-9); Assert.AreEqual(5200, Pts(TrangBiBoDd.TN0, "vũ khí"), 1e-9); Assert.AreEqual(3200, Pts(TrangBiBoDd.TN0, "trang sức"), 1e-9);
            Assert.IsTrue(TrangBiBoDd.TMT_COSTS.All(x => x.Vang == 0 && x.NeedPlus == 0 && x.Rate == 100));
            // Mọi cặp có giá, có mẫu trong bảng đồ, 37 món mỗi bậc (nón, áo, quần hai dáng × Cửu Dương, Cửu Âm; 5 trang sức; 20 vũ khí)
            foreach (var rc in new[] { TrangBiBoDd.TK0, TrangBiBoDd.TN0 }) Assert.AreEqual(37, TrangBiBoDd.TMT_PAIRS.Count(s => s.StartsWith(rc + "|")));
            foreach (var s in TrangBiBoDd.TMT_PAIRS)
            {
                var f = s.Split('|'); var p = TrangBiBoCt.PairsOf("#" + f[0]).Single(x => x.To == f[3]);
                Assert.IsNotNull(TrangBiBoCt.CostOf(p), s);
                if (Jx2Items.LoadDefault()) { var tp = Jx2Items.Get(f[3]); Assert.IsNotNull(tp, s); Assert.AreEqual(f[0] == TrangBiBoDd.TK0 ? 80 : 85, tp.Lvl, 1e-9, s); }
            }
            CollectionAssert.AreEqual(new[] { 80.0, 160, 400, 800, 960 }, Enumerable.Range(0, 5).Select(q => ThienMonTran.MarkOf(true, q)));
            CollectionAssert.AreEqual(new[] { 50.0, 100, 225, 450, 600 }, Enumerable.Range(0, 5).Select(q => ThienMonTran.MarkOf(false, q)));
            Assert.AreEqual(20000, ThienMonTran.MARK_MAX, 1e-9);
        }

        /// <summary>Quầy ở Quách Quân Bằng: Võ Đang Đạo gia nam thấy nón, áo, quần dáng 1, năm trang sức, vũ khí Đạo gia của hai bậc; nữ thấy dáng 3; tiệm khác không bày</summary>
        [Test]
        public void QuayTheoPhaiGioiDang()
        {
            var g = Make(); Assert.IsTrue(Game.DdShopNpc(NPC)); Assert.IsFalse(TrangBiBoDd.ItemShop(NPC));
            var s = g.ShopOf(NPC); Assert.IsNotNull(s); Assert.AreEqual(TrangBiBoDd.TMT_NAME, s.Name);
            var want = new[] { "103_3033", "103_3036", "100_3033", "100_3036", "101_3033", "101_3036", "102_3121", "102_3124", "102_3127", "102_3130", "102_3133", "2_8885",
                "103_3034", "103_3037", "100_3034", "100_3037", "101_3034", "101_3037", "102_3122", "102_3125", "102_3128", "102_3131", "102_3134", "2_8888" };
            CollectionAssert.AreEquivalent(want, s.Wares.Select(w => w.T));
            Assert.IsTrue(s.Wares.All(w => w.Price == 0), "không tốn tiền");
            var nu = Make(gender: "nu").ShopOf(NPC);
            Assert.IsTrue(nu.Wares.Any(w => w.T == "103_3045")); Assert.IsTrue(nu.Wares.Any(w => w.T == "101_3049")); Assert.IsFalse(nu.Wares.Any(w => w.T == "103_3033"));
            // Nga My Phật gia: kiếm Từ Hàn Âm, không có Thuần Phong Kiếm của Đạo gia
            var ng = Make("ngami", "jx8").ShopOf(NPC); Assert.IsTrue(ng.Wares.Any(w => w.T == "2_8884")); Assert.IsFalse(ng.Wares.Any(w => w.T == "2_8885"));
            // Tiệm Diệu Dương không bày đồ Thiên Môn, công thức tk0 chỉ làm ở Quách Quân Bằng
            Assert.IsFalse(TrangBiBoDd.At(TrangBiBoDd.TK0, TrangBiBoDd.DD_SHOP, null)); Assert.IsTrue(TrangBiBoDd.At(TrangBiBoDd.TN0, NPC, null));
            Assert.IsFalse(g.ShopOf(TrangBiBoDd.DD_SHOP).Wares.Any(w => w.T == "103_3033"));
            Assert.AreEqual("Đổi thẳng", TrangBiBoDd.WayName(TrangBiBoDd.TK0));
        }

        /// <summary>Minh Giáo ba hệ phái có vũ khí Tinh Khắc, Thiên Nghĩa (server không có trong bảng ghép, chủ dự án cho đổi như phái khác)</summary>
        [Test]
        public void MinhGiaoCoVuKhi()
        {
            foreach (var (br, tk, tn) in new[] { ("jx25", "3_8893", "3_8895"), ("jx26", "9_8914", "9_8916"), ("jx27", "11_8923", "11_8925") })
            {
                var g = Make("minhgiao", br); var s = g.ShopOf(NPC);
                Assert.IsTrue(s.Wares.Any(w => w.T == tk), br); Assert.IsTrue(s.Wares.Any(w => w.T == tn), br);
                Assert.AreEqual(br, Jx2Items.Get(tk).Branch);
                g.C.Mats[K] = 5200; var it = g.BuyWare(NPC, tn); Assert.IsNotNull(it, g.BuyWareWhy(NPC, tn)); Assert.AreEqual(0, g.C.Mats[K], 1e-9);
            }
        }

        /// <summary>Đổi trừ đúng điểm, món vào túi +0, khóa; thiếu điểm, đứng xa, chưa vào phái thì không đổi được</summary>
        [Test]
        public void DoiTruDiem()
        {
            var g = Make(); var c = g.C;
            c.Mats[K] = 1599;
            Assert.AreEqual("Cần 1.600 điểm tích lũy Thiên Môn Trận.", g.BuyWareWhy(NPC, "103_3033"));
            var p = g.DdWays(NPC, "103_3033").Single(); Assert.AreEqual(TrangBiBoDd.TK0, p.Recipe); Assert.IsNull(g.DdWorn(p));
            StringAssert.Contains("1.600 điểm tích lũy Thiên Môn Trận", g.DdCostText(p)); Assert.AreEqual(1599, g.DdHave(K), 1e-9);
            c.Mats[K] = 1700; Assert.IsNull(g.DdWhy(NPC, p));
            var it = g.DdDo(NPC, p); Assert.IsNotNull(it);
            Assert.AreEqual("103_3033", it.T); Assert.IsTrue(it.Bind); Assert.AreEqual(0, it.Plus, 1e-9); Assert.IsTrue(c.Bag.Contains(it));
            Assert.AreEqual(100, c.Mats[K], 1e-9);
            // Vũ khí Thiên Nghĩa 5.200, không cần món Tinh Khắc
            c.Mats[K] = 5200; var wk = g.BuyWare(NPC, "2_8888"); Assert.IsNotNull(wk, g.BuyWareWhy(NPC, "2_8888"));
            Assert.AreEqual(0, c.Mats[K], 1e-9); Assert.IsTrue(wk.Bind); Assert.AreEqual(0, wk.Plus, 1e-9);
            // Đứng xa Quách Quân Bằng
            var far = Make(near: false); far.C.Mats[K] = 20000; StringAssert.StartsWith("Phải đứng gần", far.BuyWareWhy(NPC, "103_3033"));
            // Chưa vào phái (Tân Thủ) thì không có quầy
            var c3 = Chars.SimChar("Mới", BotConfig.DefaultBot()); var g3 = new Game(c3, 7); Assert.IsTrue(string.IsNullOrEmpty(c3.Branch)); Assert.IsNull(g3.ShopOf(NPC));
        }
    }
}
