// Kiếm Đãng Yến Vân vòng A14, A14b (docs/thiet-ke/kiem-dang-yen-van.md, docs/thiet-ke/van-suc.md mục 5): Thái Nhất Đồng Quyển, Thiết Quyển
// và tám phụ liệu là món hàng theo dữ liệu JX2, điểm Phong Hoa là điểm; tiệm Chiết Xung Xã đổi đúng giá equip_shop 3079 (quyển và phụ liệu
// đúng món, đúng số, không tốn linh thạch khóa), mở hàng theo danh vọng Chiết Xung Xã riêng (lần đầu chép từ danh vọng chung, tối đa 40.000),
// món khóa nộp trước món thường; lá lật bài Kiếm Đãng ra Huân chương anh hùng, Thiết Tinh cấp 2 như bảng CustomAward.
using System.Collections.Generic;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class YenVanShopTests
    {
        static Game NewGame()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot());
            var g = new Game(c, 1); Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = 90; c.Bag.Clear(); g.Refresh();
            var n = World.Npc(VanSuc.NPC); g.Enter(n.Map, new Pt(n.X, n.Y)); g.Player.X = n.X; g.Player.Y = n.Y + 1; g.Events.Clear();
            Assert.IsTrue(g.NearNpc(VanSuc.NPC));
            c.LsK = 1e7; return g;
        }
        static void Give(Char c, string id, double n, bool locked = false) { var k = Shops.MatKey(id, locked); c.Mats[k] = c.Mats[k] + n; }
        /// <summary>Cho đủ mọi phụ liệu và điểm Phong Hoa (n mỗi thứ)</summary>
        static void GiveSides(Char c, double n) { foreach (var id in VanSuc.SIDE_GOODS) Give(c, id, n); c.Mats[VanSuc.PHONG_HOA] = n; }
        static List<KeyValuePair<string, double>> Cart(params (string id, double n)[] lines) => lines.Select(x => new KeyValuePair<string, double>(x.id, x.n)).ToList();

        [Test]
        public void HaiQuyenTheoJx2()
        {
            // Id cố định (lá JD_free1, JD_IB1 của luồng lật bài dùng đúng hai id này), tên, lời dẫn nguyên cột "Thuyết minh" của other.txt
            Assert.AreEqual("thai_nhat_dong_quyen", VanSuc.DONG_QUYEN); Assert.AreEqual("thai_nhat_thiet_quyen", VanSuc.THIET_QUYEN);
            var dq = ItemLooks.Goods(VanSuc.DONG_QUYEN); var tq = ItemLooks.Goods(VanSuc.THIET_QUYEN);
            Assert.IsTrue(dq != null && dq.Name == "Thái Nhất Đồng Quyển" && dq.Desc.StartsWith("Vật Chiết Xung Xã đánh rơi khi tập kích Thiên Âm Giáo") && dq.Desc.EndsWith("Hoa Văn Cấp 1)."));
            Assert.IsTrue(tq != null && tq.Name == "Thái Nhất Thiết Quyển" && tq.Desc.EndsWith("Hoa Văn Cấp 2)."));
            // Icon gốc ô 42, 43 của atlas món hàng (nối sau món boss thế giới 31–41)
            Assert.AreEqual(42, Jx2Goods.Cell(dq.Art)); Assert.AreEqual(43, Jx2Goods.Cell(tq.Art));
            Assert.IsTrue(VanSuc.IsQuyen(VanSuc.DONG_QUYEN) && VanSuc.IsQuyen(VanSuc.THIET_QUYEN) && !VanSuc.IsQuyen(VanSuc.LUU_KIM));
            // Bản khóa theo quy ước k_, nằm trong danh sách món của Túi đồ
            Assert.AreEqual("k_thai_nhat_dong_quyen", Shops.MatKey(VanSuc.DONG_QUYEN, true));
            CollectionAssert.Contains(Shops.HELD, VanSuc.DONG_QUYEN); CollectionAssert.Contains(Shops.HELD, VanSuc.THIET_QUYEN);
            // Dòng công dụng, không dùng bằng nút Dùng
            StringAssert.Contains("Chiết Xung Xã", Shops.UseLine(VanSuc.DONG_QUYEN, false)); StringAssert.Contains("Linh Hoạt Cấp 2", Shops.UseLine(VanSuc.THIET_QUYEN, false));
            var g = NewGame(); Give(g.C, VanSuc.DONG_QUYEN, 1);
            StringAssert.Contains("tiệm Chiết Xung Xã", g.UseGoodsWhy(VanSuc.DONG_QUYEN)); Assert.IsFalse(g.UseGoods(VanSuc.DONG_QUYEN));
        }

        [Test]
        public void PhuLieuTheoJx2()
        {
            // Tám phụ liệu theo other.txt (tên, ô icon 44–51 theo thứ tự gen_goods.py), hai rương Sao chép ô 52, 53
            var want = new (string id, string name)[]
            {
                (VanSuc.HAO_HIEP, "Hào Hiệp Lệnh"), (VanSuc.HUAN_CHUONG, "Huân chương anh hùng"), (VanSuc.DH_HUYEN_THIET, "Đôn Hoàng Huyền Thiết"),
                (VanSuc.DH_HO_PHACH, "Đôn Hoàng Hổ Phách"), (VanSuc.DH_HUYEN_TINH, "Đôn Hoàng Huyền Tinh"), (VanSuc.DH_MA_NAO, "Đôn Hoàng Mã Não"),
                (VanSuc.THIET_TINH_2, "Thiết Tinh cấp 2"), (VanSuc.HIEP_NGHIA, "Hiệp Nghĩa Chi Chứng"),
            };
            CollectionAssert.AreEqual(want.Select(w => w.id), VanSuc.SIDE_GOODS);
            for (int i = 0; i < want.Length; i++)
            {
                var l = ItemLooks.Goods(want[i].id); Assert.IsNotNull(l, want[i].id);
                Assert.AreEqual(want[i].name, l.Name); Assert.AreEqual(44 + i, Jx2Goods.Cell(l.Art), want[i].id);
                Assert.IsTrue(VanSuc.IsSide(want[i].id)); CollectionAssert.Contains(Shops.HELD, want[i].id, "Túi đồ thấy phụ liệu");
                // Huân chương anh hùng dùng được (mở Cửa hàng Huân Chương Anh Hùng), dòng công dụng kể cả Chiết Xung Xã (HuanChuongShopTests)
                if (want[i].id == VanSuc.HUAN_CHUONG) StringAssert.Contains("Chiết Xung Xã", Shops.UseLine(want[i].id, false));
                else StringAssert.StartsWith("Phụ liệu tiệm Chiết Xung Xã", Shops.UseLine(want[i].id, false), want[i].id);
            }
            Assert.AreEqual(52, Jx2Goods.Cell(ItemLooks.Goods("bao_ruong_kd_ib").Art)); Assert.AreEqual("Bảo rương IB Kiếm Đãng Thường", ItemLooks.Goods("bao_ruong_kd_ib").Name);
            Assert.AreEqual(53, Jx2Goods.Cell(ItemLooks.Goods("bao_ruong_kd").Art)); Assert.AreEqual("Bảo rương Kiếm Đãng Thường", ItemLooks.Goods("bao_ruong_kd").Name);
            // Điểm Phong Hoa là điểm, không phải món: không có thẻ món, không vào Túi đồ, tên khi nộp là "điểm Phong Hoa"
            Assert.IsNull(ItemLooks.Goods(VanSuc.PHONG_HOA)); CollectionAssert.DoesNotContain(Shops.HELD, VanSuc.PHONG_HOA);
            Assert.AreEqual("điểm Phong Hoa", VanSuc.CostName(VanSuc.PHONG_HOA)); Assert.IsFalse(VanSuc.IsSide(VanSuc.PHONG_HOA));
            // Nguồn trong game theo CustomAward: Huân chương ở lá miễn phí, trả phí cả hai bản; Thiết Tinh cấp 2 ở lá miễn phí
            (double, double) Pct((string Name, string Id, double N, double Pct)[] t, string id) { double a = 0, b = 0; foreach (var x in t) if (x.Id == id) { if (x.N == 1) a += x.Pct; else b += x.Pct; } return (a, b); }
            Assert.AreEqual((12.0, 6.0), Pct(ThuongHai.CARD_FREE_GOODS, VanSuc.HUAN_CHUONG), "JD_free1");
            Assert.AreEqual((5.0, 2.0), Pct(ThuongHai.CARD_PAID_GOODS, VanSuc.HUAN_CHUONG), "JD_IB1");
            Assert.AreEqual((11.0, 5.0), Pct(YenVan.CARD_FREE_HERO_GOODS, VanSuc.HUAN_CHUONG), "YXJD_free1");
            Assert.AreEqual(2, Pct(ThuongHai.CARD_FREE_GOODS, VanSuc.THIET_TINH_2).Item1); Assert.AreEqual(2, Pct(YenVan.CARD_FREE_HERO_GOODS, VanSuc.THIET_TINH_2).Item1);
            StringAssert.Contains("Kiếm Đãng", VanSuc.SideFrom(VanSuc.HUAN_CHUONG)); StringAssert.Contains("chưa có nơi nhận", VanSuc.SideFrom(VanSuc.HAO_HIEP));
        }

        [Test]
        public void GiaTheoBang3079()
        {
            // equip_shop 3079 (bảng đổi 32455–32469): quyển và phụ liệu của từng món, theo ô Đầu, Áo, Quần, Nhẫn, Ngọc Bội
            var want = new (string id, string quyen, double qn, string side, double sn)[]
            {
                ("kb_vo1_dau", VanSuc.DONG_QUYEN, 1, VanSuc.HAO_HIEP, 5), ("kb_vo2_dau", VanSuc.THIET_QUYEN, 1, VanSuc.HAO_HIEP, 5), ("kb_lh2_dau", VanSuc.THIET_QUYEN, 120, VanSuc.HAO_HIEP, 320),
                ("kb_vo1_ao", VanSuc.DONG_QUYEN, 1, VanSuc.HUAN_CHUONG, 3), ("kb_vo2_ao", VanSuc.THIET_QUYEN, 1, VanSuc.DH_HUYEN_THIET, 1), ("kb_lh2_ao", VanSuc.THIET_QUYEN, 120, VanSuc.DH_HUYEN_THIET, 60),
                ("kb_vo1_quan", VanSuc.DONG_QUYEN, 1, VanSuc.THIET_TINH_2, 1), ("kb_vo2_quan", VanSuc.THIET_QUYEN, 1, VanSuc.DH_HUYEN_TINH, 1), ("kb_lh2_quan", VanSuc.THIET_QUYEN, 120, VanSuc.DH_HUYEN_TINH, 60),
                ("kb_vo1_nhan", VanSuc.DONG_QUYEN, 1, VanSuc.PHONG_HOA, 20), ("kb_vo2_nhan", VanSuc.THIET_QUYEN, 1, VanSuc.DH_HO_PHACH, 1), ("kb_lh2_nhan", VanSuc.THIET_QUYEN, 120, VanSuc.DH_HO_PHACH, 60),
                ("kb_vo1_boi", VanSuc.DONG_QUYEN, 1, VanSuc.HIEP_NGHIA, 50), ("kb_vo2_boi", VanSuc.THIET_QUYEN, 1, VanSuc.DH_MA_NAO, 1), ("kb_lh2_boi", VanSuc.THIET_QUYEN, 120, VanSuc.DH_MA_NAO, 60),
            };
            var s = Shops.Of(VanSuc.SHOP);
            CollectionAssert.AreEqual(want.Select(w => w.id), s.Goods.Select(d => d.Id));
            foreach (var w in want)
            {
                var d = Shops.Good(s, w.id); var side = VanSuc.ShopSide(w.id);
                Assert.AreEqual((w.side, w.sn), side, w.id);
                Assert.IsTrue(d.Cost != null && d.Cost.Length == 2 && d.Cost[0] == (w.quyen, w.qn) && d.Cost[1] == (w.side, w.sn), w.id + ": quyển và phụ liệu");
                Assert.AreEqual(0, d.Price, w.id + ": không tốn linh thạch khóa");
            }
            // Tráp Tầm Bảo (mốc 40.000, 2000 điểm Phong Hoa) không bày vì game chưa có ô trang sức lưng
            Assert.AreEqual(15, s.Goods.Length);
        }

        [Test]
        public void KhoaTheoDanhVongRieng()
        {
            var g = NewGame(); var c = g.C; Give(c, VanSuc.DONG_QUYEN, 5); Give(c, VanSuc.THIET_QUYEN, 500); GiveSides(c, 500);
            // Danh vọng chung cao không mở hàng; danh vọng Chiết Xung Xã mới mở
            c.Fame = 1e6; c.Mats[YenVan.K_FAME] = 0;
            StringAssert.Contains("danh vọng Chiết Xung Xã đạt 2.000 (Bộc lộ tài năng), đang có 0", g.BuyGoodsWhy(VanSuc.SHOP, Cart(("kb_vo1_ao", 1))));
            Assert.IsNull(g.BuyGoodsWhy(VanSuc.SHOP, Cart(("kb_vo1_dau", 1))), "mũ mở từ 0");
            c.Mats[YenVan.K_FAME] = 1999.5; Assert.IsNotNull(g.BuyGoodsWhy(VanSuc.SHOP, Cart(("kb_vo2_ao", 1))));
            c.Mats[YenVan.K_FAME] = 2000; Assert.IsNull(g.BuyGoodsWhy(VanSuc.SHOP, Cart(("kb_vo2_ao", 1))));
            c.Mats[YenVan.K_FAME] = 20000; Assert.IsNull(g.BuyGoodsWhy(VanSuc.SHOP, Cart(("kb_lh2_boi", 1))));
            Assert.AreEqual(20000, g.CxxFame);
        }

        [Test]
        public void ChepDanhVongChungLanDau()
        {
            // Save cũ chưa có khóa riêng: Game dựng từ save chép min(c.Fame, 40.000) một lần
            var c = Chars.SimChar("Cũ", BotConfig.DefaultBot()); c.Mats.Delete(YenVan.K_FAME); c.Mats.Delete(YenVan.K_FAME_INIT); c.Fame = 6500;
            var g = new Game(c, 1);
            Assert.AreEqual(6500, c.Mats[YenVan.K_FAME]); Assert.AreEqual(1, c.Mats[YenVan.K_FAME_INIT]); Assert.AreEqual(6500, g.CxxFame);
            // Danh vọng chung tăng sau đó không mở thêm hàng
            c.Fame = 30000; Assert.AreEqual(6500, g.CxxFame);
            // Danh vọng chung trên 40.000 chỉ chép 40.000 (mốc cao nhất)
            var c2 = Chars.SimChar("Cũ 2", BotConfig.DefaultBot()); c2.Mats.Delete(YenVan.K_FAME_INIT); c2.Fame = 75000;
            var g2 = new Game(c2, 1); Assert.AreEqual(40000, g2.CxxFame); Assert.AreEqual(VanSuc.FameStartMax, 40000);
            // Save đã chép rồi thì giữ nguyên, không chép lại
            var c3 = Chars.SimChar("Mới", BotConfig.DefaultBot()); c3.Mats[YenVan.K_FAME] = 123; c3.Mats[YenVan.K_FAME_INIT] = 1; c3.Fame = 9999;
            var g3 = new Game(c3, 1); Assert.AreEqual(123, g3.CxxFame);
            // Nhân vật mới (danh vọng 0) bắt đầu từ 0; danh vọng hỏng coi là 0
            var c4 = Chars.SimChar("Trắng", BotConfig.DefaultBot()); c4.Mats.Delete(YenVan.K_FAME_INIT); c4.Fame = double.NaN;
            var g4 = new Game(c4, 1); Assert.AreEqual(0, g4.CxxFame); Assert.AreEqual(1, c4.Mats[YenVan.K_FAME_INIT]);
        }

        [Test]
        public void MonKhoaNopTruoc()
        {
            var g = NewGame(); var c = g.C; double ls = c.LsK;
            Give(c, VanSuc.DONG_QUYEN, 1, true); Give(c, VanSuc.DONG_QUYEN, 5); Give(c, VanSuc.HAO_HIEP, 4, true); Give(c, VanSuc.HAO_HIEP, 20);
            Assert.IsTrue(g.BuyGoods(VanSuc.SHOP, "kb_vo1_dau", 2));
            Assert.AreEqual(0, g.GoodsHave(VanSuc.DONG_QUYEN, true), "quyển khóa nộp trước"); Assert.AreEqual(4, g.GoodsHave(VanSuc.DONG_QUYEN, false));
            Assert.AreEqual(0, g.GoodsHave(VanSuc.HAO_HIEP, true), "phụ liệu khóa nộp trước"); Assert.AreEqual(14, g.GoodsHave(VanSuc.HAO_HIEP, false));
            Assert.AreEqual(ls, c.LsK, "không tốn linh thạch khóa"); Assert.AreEqual(2, g.GoodsHave("kb_vo1_dau", true), "món mua ra bị khóa");
            // Thiết Quyển: 100 khóa, 50 thường; một Khắc Bản Linh Hoạt cấp 2 (Đầu) tốn 120 Thiết Quyển và 320 Hào Hiệp Lệnh
            Give(c, VanSuc.THIET_QUYEN, 100, true); Give(c, VanSuc.THIET_QUYEN, 50); Give(c, VanSuc.HAO_HIEP, 306);
            Assert.IsTrue(g.BuyGoods(VanSuc.SHOP, "kb_lh2_dau", 1));
            Assert.AreEqual(0, g.GoodsHave(VanSuc.THIET_QUYEN, true)); Assert.AreEqual(30, g.GoodsHave(VanSuc.THIET_QUYEN, false)); Assert.AreEqual(0, g.GoodsHave(VanSuc.HAO_HIEP, false));
            // Đủ quyển khóa thì không đụng quyển thường
            Give(c, VanSuc.THIET_QUYEN, 3, true); Give(c, VanSuc.HAO_HIEP, 10); Assert.IsTrue(g.BuyGoods(VanSuc.SHOP, "kb_vo2_dau", 2));
            Assert.AreEqual(1, g.GoodsHave(VanSuc.THIET_QUYEN, true)); Assert.AreEqual(30, g.GoodsHave(VanSuc.THIET_QUYEN, false));
            Assert.IsTrue(g.Events.OfType<LogEvent>().Any(e => e.Text.Contains("nộp 2 Thái Nhất Thiết Quyển, 10 Hào Hiệp Lệnh") && !e.Text.Contains("linh thạch khóa")), "nhật ký ghi quyển, phụ liệu đã nộp");
            // Điểm Phong Hoa: mục Nhẫn Vỡ cấp 1 trừ 20 điểm
            c.Mats[YenVan.K_FAME] = 12000; Give(c, VanSuc.DONG_QUYEN, 1); c.Mats[VanSuc.PHONG_HOA] = 25;
            Assert.IsTrue(g.BuyGoods(VanSuc.SHOP, "kb_vo1_nhan", 1)); Assert.AreEqual(5, c.Mats[VanSuc.PHONG_HOA]); Assert.AreEqual(0, c.Mats[Shops.LOCK + VanSuc.PHONG_HOA]);
        }

        [Test]
        public void ThieuQuyenHayPhuLieuKhongMua()
        {
            var g = NewGame(); var c = g.C; double ls = c.LsK;
            Assert.AreEqual("Không đủ Thái Nhất Đồng Quyển: cần 1, đang có 0.", g.BuyGoodsWhy(VanSuc.SHOP, Cart(("kb_vo1_dau", 1))));
            Assert.IsFalse(g.BuyGoods(VanSuc.SHOP, "kb_vo1_dau", 1)); Assert.AreEqual(ls, c.LsK); Assert.AreEqual(0, g.GoodsHave("kb_vo1_dau", true));
            // Đủ quyển mà thiếu phụ liệu: không mua, không trừ quyển
            Give(c, VanSuc.DONG_QUYEN, 3);
            Assert.AreEqual("Không đủ Hào Hiệp Lệnh: cần 5, đang có 0.", g.BuyGoodsWhy(VanSuc.SHOP, Cart(("kb_vo1_dau", 1))));
            Assert.IsFalse(g.BuyGoods(VanSuc.SHOP, "kb_vo1_dau", 1)); Assert.AreEqual(3, g.GoodsHave(VanSuc.DONG_QUYEN, false));
            c.Mats[YenVan.K_FAME] = 12000;
            Assert.AreEqual("Không đủ điểm Phong Hoa: cần 20, đang có 0.", g.BuyGoodsWhy(VanSuc.SHOP, Cart(("kb_vo1_nhan", 1))));
            // Giỏ cộng quyển của mọi dòng: 120 + 31 = 151 Thiết Quyển mà chỉ có 150 (khóa và thường cộng lại) thì chặn cả giỏ, không trừ gì
            Give(c, VanSuc.THIET_QUYEN, 100, true); Give(c, VanSuc.THIET_QUYEN, 50); Give(c, VanSuc.HAO_HIEP, 500);
            var cart = Cart(("kb_lh2_dau", 1), ("kb_vo2_dau", 31));
            Assert.AreEqual("Không đủ Thái Nhất Thiết Quyển: cần 151, đang có 150.", g.BuyGoodsWhy(VanSuc.SHOP, cart));
            Assert.IsFalse(g.BuyGoods(VanSuc.SHOP, cart));
            Assert.AreEqual(100, g.GoodsHave(VanSuc.THIET_QUYEN, true)); Assert.AreEqual(50, g.GoodsHave(VanSuc.THIET_QUYEN, false)); Assert.AreEqual(500, g.GoodsHave(VanSuc.HAO_HIEP, false));
            // Phụ liệu cũng cộng cả giỏ: 320 + 31 × 5 = 475 Hào Hiệp Lệnh
            Give(c, VanSuc.THIET_QUYEN, 1); Assert.IsNull(g.BuyGoodsWhy(VanSuc.SHOP, cart));
            c.Mats[VanSuc.HAO_HIEP] = 474; Assert.AreEqual("Không đủ Hào Hiệp Lệnh: cần 475, đang có 474.", g.BuyGoodsWhy(VanSuc.SHOP, cart));
        }
    }
}
