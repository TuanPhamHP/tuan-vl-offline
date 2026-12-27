// Món chưa có lô 3, 4, 5 (docs/thiet-ke/mon-chua-co.md): Tam Thanh, Lục Thần (Data/UyThac.cs, Sim/Game.UyThac.cs), thuốc cấp 6, cấp 2 quy về bình,
// ba món ăn cấp 6 (Data/LatVat.cs), mảnh giày, phi phong Kim Xà, Rương Trấn Phái (Data/MonPhoBan.cs), Túi Đá Quý Cấp 7 (Data/Gem.cs); bảng thưởng
// nhắc tới các món này đều trao được món
using System;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class MonChuaCo3Tests
    {
        const double DT = 0.05;
        static Game Hero(double lvl = 80)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 3);
            Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = lvl; g.Refresh(); g.Events.Clear(); return g;
        }
        static void Give(Game g, string id, double n = 1, bool locked = true) => g.C.Mats[Shops.MatKey(id, locked)] = n;
        static double Have(Game g, string id) => g.GoodsHave(id, true) + g.GoodsHave(id, false);
        static void Run(Game g, double sec) { for (double t = 0; t < sec; t += DT) { g.Tick(DT); g.Events.Clear(); } }

        [Test]
        public void DuLieu()
        {
            // Tám viên Tam Thanh, Lục Thần: thẻ món, ô atlas 565 tới 570 (Tiểu dùng chung tranh viên thường), dòng công dụng
            Assert.AreEqual(8, UyThac.LOOKS.Count);
            foreach (var kv in UyThac.LOOKS)
            {
                Assert.AreSame(kv.Value, ItemLooks.Goods(kv.Key), kv.Key);
                int cell = Jx2Goods.Cell(kv.Value.Art); Assert.IsTrue(cell >= 565 && cell <= 570, kv.Key + ": ô " + cell);
                Assert.IsTrue(Shops.Usable(kv.Key), kv.Key); StringAssert.StartsWith("Dùng:", Shops.UseLine(kv.Key, false), kv.Key);
            }
            Assert.AreEqual(ItemLooks.Goods(UyThac.TT).Art, ItemLooks.Goods(UyThac.TT_TIEU).Art);
            // Ngự Các mục Bảo Đường: Cường 16, 12 xu, Tiên Đơn 32, 24 xu (× 2 linh thạch); viên thường, Tiểu không bán
            Assert.AreEqual(32, Shops.LsTOf(UyThac.TT2)); Assert.AreEqual(24, Shops.LsTOf(UyThac.LT2)); Assert.AreEqual(64, Shops.LsTOf(UyThac.TT3)); Assert.AreEqual(48, Shops.LsTOf(UyThac.LT3));
            Assert.AreEqual("Bảo Đường", Shops.NguCacTab(UyThac.TT3));
            Assert.IsFalse(Shops.NGU_CAC_GOODS.Contains(UyThac.TT) || Shops.NGU_CAC_GOODS.Contains(UyThac.LT_TIEU));
            // Mảnh Kim Xà ô 571 tới 574, món ăn 575 tới 577, Túi Đá Quý Cấp 7 ô 578; Rương Trấn Phái dùng chung tranh secr_001 ở ô 6
            foreach (var id in new[] { MonPhoBan.MANH_GIAY6, MonPhoBan.MANH_PP6, MonPhoBan.MANH_GIAY7, MonPhoBan.MANH_PP7 })
            {
                int cell = Jx2Goods.Cell(ItemLooks.Goods(id).Art); Assert.IsTrue(cell >= 571 && cell <= 574, id);
                Assert.AreEqual(3, MonPhoBan.KxSet(id).Length); Assert.IsTrue(MonPhoBan.KxSet(id).All(t => KimXa.Piece(t) != null), id);
            }
            Assert.AreEqual("jx2goods:6", ItemLooks.Goods(MonPhoBan.RUONG_TRAN_PHAI).Art);
            Assert.IsTrue(MonPhoBan.KxSet(MonPhoBan.MANH_GIAY6).All(t => KimXa.Piece(t).Slot == "foot" && KimXa.Piece(t).Star == 6));
            Assert.IsTrue(MonPhoBan.KxSet(MonPhoBan.MANH_PP7).All(t => KimXa.Piece(t).Slot == "cape" && KimXa.Piece(t).Star == 7));
            // Trần theo reputationlevellimit.txt
            Assert.AreEqual(500, UyThac.FameCap(10)); Assert.AreEqual(9000, UyThac.FameCap(31)); Assert.AreEqual(45000, UyThac.FameCap(80)); Assert.IsTrue(double.IsPositiveInfinity(UyThac.FameCap(81)));
            Assert.AreEqual(20000, UyThac.SumonCap(75)); Assert.IsTrue(double.IsPositiveInfinity(UyThac.SumonCap(76)));
        }

        [Test]
        public void TamThanhDoiDiemSuMon()
        {
            var g = Hero(60); var c = g.C; double s0 = g.Sumon.Pts;
            Give(g, UyThac.TT, 2); Give(g, UyThac.TT3, 1); Give(g, UyThac.TT_TIEU, 1, false);
            Assert.IsNull(g.UseGoodsWhy(UyThac.TT)); Assert.AreEqual(2, g.UseGoodsN(UyThac.TT, 5));
            Assert.IsTrue(g.UseGoods(UyThac.TT3)); Assert.IsTrue(g.UseGoods(UyThac.TT_TIEU));
            Assert.AreEqual(980, g.UtMin(0, 0), 1e-9); Assert.AreEqual(480, g.UtMin(0, 2), 1e-9); Assert.AreEqual(0, Have(g, UyThac.TT));
            Assert.IsNotNull(g.UseGoodsWhy(UyThac.TT), "hết viên");
            // Rời mạng 600 phút: Tiên Đơn trước (480 phút, 3 điểm mỗi 20 phút = 72), rồi 120 phút quỹ thường (6 điểm)
            Assert.AreEqual(78, g.UtOffline(600 * 60), 1e-9); Assert.AreEqual(s0 + 78, g.Sumon.Pts, 1e-9);
            Assert.AreEqual(0, g.UtMin(0, 2), 1e-9); Assert.AreEqual(860, g.UtMin(0, 0), 1e-9);
            // Phần lẻ dưới một điểm giữ lại: 10 phút quỹ thường là nửa điểm, thêm 10 phút nữa là đủ 1
            Assert.AreEqual(0, g.UtOffline(10 * 60), 1e-9); Assert.AreEqual(1, g.UtOffline(10 * 60), 1e-9);
            // Chạm trần 20.000 của cấp 60: chỉ tiêu phần phút đủ tới trần, phút còn lại giữ cho lần sau
            g.Sumon.Pts = UyThac.SumonCap(c.Lvl) - 5; double left = g.UtMin(0, 0);
            Assert.AreEqual(5, g.UtOffline(1000 * 60), 1e-9); Assert.AreEqual(left - 100, g.UtMin(0, 0), 1e-6);
            Assert.AreEqual(0, g.UtOffline(60 * 60), 1e-9); Assert.AreEqual(left - 100, g.UtMin(0, 0), 1e-6);
            // Lên cấp 76 thì không còn trần
            c.Lvl = 76; Assert.AreEqual(3, g.UtOffline(60 * 60), 1e-9);
            // Tân Thủ không đổi điểm sư môn, quỹ giữ nguyên
            var t = new Game(Chars.SimChar("Mới", BotConfig.DefaultBot()), 3); Assert.AreEqual("tanthu", t.C.Sect);
            Give(t, UyThac.TT, 1); Assert.IsTrue(t.UseGoods(UyThac.TT)); Assert.AreEqual(0, t.UtOffline(3600)); Assert.AreEqual(480, t.UtMin(0, 0), 1e-9);
        }

        [Test]
        public void LucThanDoiDanhVong()
        {
            var g = Hero(80); var c = g.C; c.Fame = 2999;
            Give(g, UyThac.LT2, 1); Give(g, UyThac.LT_TIEU, 3);
            StringAssert.Contains("không đủ 3.000", g.UseGoodsWhy(UyThac.LT2)); Assert.IsFalse(g.UseGoods(UyThac.LT2)); Assert.AreEqual(1, Have(g, UyThac.LT2));
            c.Fame = 3000;
            Assert.IsTrue(g.UseGoods(UyThac.LT2)); Assert.AreEqual(3, g.UseGoodsN(UyThac.LT_TIEU, 3));
            Assert.AreEqual(480, g.UtMin(1, 1), 1e-9); Assert.AreEqual(60, g.UtMin(1, 0), 1e-9);
            // Cường: 1 danh vọng mỗi 3 phút; 500 phút rời mạng là 160 từ Cường (480 phút) rồi 20 phút thường (3 điểm, dư một phần ba)
            Assert.AreEqual(163, g.UtOffline(500 * 60), 1e-9); Assert.AreEqual(3163, c.Fame, 1e-9);
            // Ngôi Sao thứ 16: 60 phút Tam Thanh, Lục Thần vào quỹ thường như Use_Award_NgoiSao_16
            Assert.AreEqual(60, NgoiSao.SAO16_TAM_THANH_MIN); Assert.AreEqual(60, NgoiSao.SAO16_LUC_THAN_MIN);
        }

        [Test]
        public void MonAnCap6()
        {
            var g = Hero(); var c = g.C; var s0 = Chars.CalcStats(c);
            int co = Array.IndexOf(Attrs.ATTR_IDS, "coluc"), nc = Array.IndexOf(Attrs.ATTR_IDS, "noinang"), gc = Array.IndexOf(Attrs.ATTR_IDS, "thechat");
            double gc0 = s0.Pot[gc];
            foreach (var id in LatVat.FOOD) { Give(g, id, 2); Assert.IsNull(g.UseGoodsWhy(id), id); Assert.IsTrue(g.UseGoods(id), id); }
            var s1 = Chars.CalcStats(c);
            Assert.AreEqual(s0.Pot[co] + 90, s1.Pot[co], 1e-9); Assert.AreEqual(s0.Pot[nc] + 90, s1.Pot[nc], 1e-9); Assert.AreEqual(gc0 + 80, s1.Pot[gc], 1e-9);
            Assert.Greater(s1.HpRegen, s0.HpRegen + 50, "600 sinh lực mỗi 10 giây"); Assert.Greater(s1.MpRegen, s0.MpRegen);
            // Sinh lực tối đa +1.000 của Tây Bắc Vọng cộng thêm vào phần do gân cốt
            var noTbv = Chars.CalcStats(c); c.Mats[LatVat.K_FOOD_END[2]] = 0; var off = Chars.CalcStats(c); c.Mats[LatVat.K_FOOD_END[2]] = c.Clock + LatVat.FOOD_DUR;
            Assert.Greater(noTbv.HpMax - off.HpMax, 1000 - 1e-9);
            Assert.AreEqual(3, g.Player.Buffs.Count(b => b.Id.StartsWith(LatVat.BUFF_PREFIX)));
            // Hết 300 giây thì mất hiệu lực
            Run(g, LatVat.FOOD_DUR + 1);
            var s2 = Chars.CalcStats(c); Assert.AreEqual(s0.Pot[co], s2.Pot[co], 1e-9); Assert.AreEqual(gc0, s2.Pot[gc], 1e-9);
            Assert.AreEqual(0, g.Player.Buffs.Count(b => b.Id.StartsWith(LatVat.BUFF_PREFIX)));
        }

        [Test]
        public void ManhKimXaTuiDaQuyRuongTranPhai()
        {
            var g = Hero(); var c = g.C;
            Give(g, MonPhoBan.MANH_GIAY6, 999); Assert.IsNotNull(g.UseGoodsWhy(MonPhoBan.MANH_GIAY6));
            Give(g, MonPhoBan.MANH_GIAY6, 1000); int bag0 = c.Bag.Count; Assert.IsTrue(g.UseGoods(MonPhoBan.MANH_GIAY6));
            Assert.AreEqual(bag0 + 1, c.Bag.Count); Assert.AreEqual(0, Have(g, MonPhoBan.MANH_GIAY6));
            var it = c.Bag[c.Bag.Count - 1]; CollectionAssert.Contains(MonPhoBan.GIAY6, it.T); Assert.AreEqual("foot", it.Slot); Assert.IsTrue(it.Bind);
            Give(g, MonPhoBan.MANH_PP7, 1000); Assert.IsTrue(g.UseGoods(MonPhoBan.MANH_PP7)); Assert.AreEqual(bag0 + 2, c.Bag.Count);
            CollectionAssert.Contains(MonPhoBan.PP7, c.Bag[c.Bag.Count - 1].T);
            // Túi Đá Quý Cấp 7: một viên cấp 7 khóa
            Give(g, Gem.Pouch(7), 3); Assert.IsNull(g.UseGoodsWhy(Gem.Pouch(7))); Assert.AreEqual(3, g.UseGoodsN(Gem.Pouch(7), 3));
            double lv7 = 0; for (int t = 1; t <= 4; t++) lv7 += g.GoodsHave(Gem.Key(t, 7), true); Assert.AreEqual(3, lv7);
            // Rương Trấn Phái: Tân Thủ không mở được; đã bái sư thì ra một trong mười bốn sách trấn phái
            var t0 = new Game(Chars.SimChar("Mới", BotConfig.DefaultBot()), 3); Give(t0, MonPhoBan.RUONG_TRAN_PHAI, 1);
            StringAssert.Contains("Chưa gia nhập môn phái", t0.UseGoodsWhy(MonPhoBan.RUONG_TRAN_PHAI));
            if (!Jx2Books.LoadDefault()) Assert.Ignore("chưa có Jx2Data/books.tsv");
            Give(g, MonPhoBan.RUONG_TRAN_PHAI, 5); int b0 = c.Books?.Count ?? 0;
            Assert.AreEqual(5, g.UseGoodsN(MonPhoBan.RUONG_TRAN_PHAI, 5)); Assert.AreEqual(b0 + 5, c.Books.Count);
            Assert.IsTrue(c.Books.Skip(b0).All(b => Game.IsTran(Jx2Books.Book(b.N))));
        }

        [Test]
        public void BangThuongTraoDuocMon()
        {
            // Boss Hoàng Kim: mọi dòng Tam Thanh, Lục Thần có Id món
            foreach (var r in HoangKimGen.A.Concat(HoangKimGen.B).Concat(HoangKimGen.KIM))
                if (r.Name.Contains("Tam Thanh") || r.Name.Contains("Lục Thần")) { Assert.IsNotNull(r.Item?.Id, r.Name); Assert.IsTrue(UyThac.IsGoods(r.Item.Id), r.Name); }
            // Sự kiện tháng: các dòng của lô này đã về bảng, tổng trọng số vẫn 100 và 101
            string[] mine = { "Tam Thanh", "Lục Thần", "Linh Chi", "Dao Trì", "Tuyết Sâm", "Bánh Bột", "Minh Nguyệt", "Tây Bắc" };
            Assert.IsFalse(SuKienThang.DROP1.Concat(SuKienThang.DROP2).Any(d => mine.Any(m => d.Name.Contains(m))));
            Assert.AreEqual(100, SuKienThang.AWARD1.Sum(a => a.W) + SuKienThang.DROP1.Sum(d => d.W), 1e-9);
            Assert.AreEqual(101, SuKienThang.AWARD2.Sum(a => a.W) + SuKienThang.DROP2.Sum(d => d.W), 1e-9);
            Assert.IsTrue(SuKienThang.AWARD2.Any(a => a.Pot == "hp:5,mp:5" && a.Jx2 == "1/0/30011"));
            Assert.AreEqual(5, SuKienThang.AWARD2.First(a => a.Id == LatVat.TAY_BAC_VONG).N);
            foreach (var a in SuKienThang.AWARD1.Concat(SuKienThang.AWARD2)) if (a.Id != null) Assert.IsNotNull(ItemLooks.Goods(a.Id), a.Id);
            // Túi Quà: mảnh giày, phi phong Kim Xà, Rương Trấn Phái, Túi Đá Quý Cấp 7 là món thật; tổng nRate giữ nguyên
            Assert.IsFalse(TuiQua.DROPPED.Any(d => d.Name.Contains("Mảnh") || d.Name == "Rương Trấn Phái" || d.Name == "Túi Đá Quý Cấp 7"));
            Assert.AreEqual(TuiQua.ITEM_TOTAL, TuiQua.ITEMS.Sum(x => x.W) + TuiQua.DROPPED.Sum(d => d.W), 1e-9);
            foreach (var x in TuiQua.ITEMS) if (x.Id != null) Assert.IsNotNull(ItemLooks.Goods(x.Id), x.Id);
            // Lá miễn phí Thương Hải: Thiên Môn Hồng, Lam Dược là 5 bình bậc 2
            var tm = ThuongHai.CARD_FREE_GOODS.Where(x => x.Name.StartsWith("Thiên Môn")).ToArray();
            Assert.AreEqual(2, tm.Length); Assert.IsTrue(tm.All(x => Game.CardHasGoods(x.Id) && MonPhoBan.PotSpec(x.Id).EndsWith(":1") && x.N == 5));
            Assert.AreEqual("hp:5", MonPhoBan.POTS["1,0,30009"]); Assert.AreEqual("mp:1", MonPhoBan.POTS["1,0,30004"]);
        }
    }
}
