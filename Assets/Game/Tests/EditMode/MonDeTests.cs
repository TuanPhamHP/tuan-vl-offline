// Món dễ còn lại của bảng thưởng (docs/thiet-ke/mon-chua-co.md mục 15): Thần Nông Đơn về bảng 1 Sự kiện tháng, cường hóa cao cấp Văn Sức bằng
// Cổ Kim Thạch, Điểm Tinh Ngọc-Nhỏ (armory_advance.txt), Võ Lâm Bảo Điển đổi mật tịch (wulinbaodian.lua); bảng thưởng nhắc tới các món này đều
// trao được món
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class MonDeTests
    {
        /// <summary>Thiếu Lâm Võ Tông (hệ phái 4: sơ cấp Tiềm Long Mật tịch 3, Tiềm Long Tâm Pháp 4, trung cấp Tiềm Long Tịch Diệt Kinh 167)</summary>
        static Game Hero()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
            Assert.IsTrue(g.TestBoost("thieulam", "votong")); c.Lvl = 90; c.Bag.Clear(); g.Refresh(); g.Events.Clear(); return g;
        }
        static void Give(Game g, string id, double n, bool locked) => g.C.Mats[Shops.MatKey(id, locked)] = n;
        static double Have(Game g, string id) => g.GoodsHave(id, true) + g.GoodsHave(id, false);
        static Item Vs(Char c, string id, double q, double plus)
        {
            var p = VanSuc.Piece(id); Assert.IsNotNull(p, id);
            var it = VanSuc.MakeWith(p, q, c.NextId++, 1, 1, 1); it.Plus = plus; c.Bag.Add(it); return it;
        }

        [Test]
        public void DuLieuVaBangThuong()
        {
            // Hai món mới: thẻ món, icon client ở ô 600, 601, dòng công dụng
            Assert.AreEqual(2, MonDe.LOOKS.Count);
            foreach (var kv in MonDe.LOOKS)
            {
                Assert.AreSame(kv.Value, ItemLooks.Goods(kv.Key), kv.Key);
                int cell = Jx2Goods.Cell(kv.Value.Art); Assert.IsTrue(cell >= 600 && cell <= 619, kv.Key + ": ô " + cell);
                StringAssert.StartsWith("Dùng:", Shops.UseLine(kv.Key, false), kv.Key);
            }
            StringAssert.Contains("lên +10", Shops.UseLine(MonDe.CO_KIM, false), "Cổ Kim Thạch thôi báo công dụng sẽ mở ở bản sau");
            Assert.AreEqual(10, MonDe.AdvanceTo(MonDe.CO_KIM)); Assert.AreEqual(15, MonDe.AdvanceTo(MonDe.DIEM_TINH_NGOC)); Assert.AreEqual(0, MonDe.AdvanceTo(VanSuc.LUU_KIM));

            // Sự kiện tháng bảng 1: Thần Nông Đơn trọng số 5 (monthly_head.lua:271 là 3, chủ dự án tăng vật phẩm 28/12/2026), tổng vẫn 100
            Assert.IsTrue(SuKienThang.AWARD1.Any(a => a.Id == SuGia.THAN_NONG && a.W == 5));
            Assert.IsFalse(SuKienThang.DROP1.Any(d => d.Name == "Thần Nông Đơn"));
            Assert.AreEqual(100, SuKienThang.AWARD1.Sum(a => a.W) + SuKienThang.DROP1.Sum(d => d.W), 1e-9);
            // Túi Quà: Võ Lâm Bảo Điển nRate 0,01 như item_tuiqua_volam.lua:61, tổng món vẫn 21,222
            Assert.IsTrue(TuiQua.ITEMS.Any(x => x.Id == MonDe.BAO_DIEN && x.W == 0.01));
            Assert.IsFalse(TuiQua.DROPPED.Any(d => d.Name == "Võ Lâm Bảo Điển"));
            Assert.AreEqual(TuiQua.ITEM_TOTAL, TuiQua.ITEMS.Sum(x => x.W) + TuiQua.DROPPED.Sum(d => d.W), 1e-9);
            // Lá trả phí Thương Hải: Điểm Tinh Ngọc-Nhỏ có id và thẻ món, lá ra thì nhận được
            var dtn = ThuongHai.CARD_PAID_GOODS.Single(x => x.Name == "Điểm Tinh Ngọc-Nhỏ");
            Assert.AreEqual(MonDe.DIEM_TINH_NGOC, dtn.Id); Assert.IsTrue(Game.CardHasGoods(dtn.Id));
        }

        [Test]
        public void CuongHoaCaoCapVanSuc()
        {
            var g = Hero(); var c = g.C;
            var a = Vs(c, "113_17", 2, 3); var b = Vs(c, "113_16", 3, 12); g.Equip(b); Assert.AreSame(b, c.Equip[VanSuc.AO]);
            var w = new Item { Id = c.NextId++, Slot = "weapon", Lvl = 10, Q = 1, Name = "Kiếm thử", Affix = new System.Collections.Generic.List<Affix>() }; c.Bag.Add(w);

            // Chưa có đá thì không dùng được; dùng ở bất cứ đâu, không cần đứng gần Lưu Thi Anh
            StringAssert.StartsWith("Không có Cổ Kim Thạch", g.VsAdvanceWhy(a, MonDe.CO_KIM));
            Give(g, MonDe.CO_KIM, 1, true); Give(g, MonDe.CO_KIM, 1, false);
            Assert.AreEqual("Chỉ dùng được cho Văn Sức.", g.VsAdvanceWhy(w, MonDe.CO_KIM));
            StringAssert.Contains("chỉ nâng tới +10", g.VsAdvanceWhy(b, MonDe.CO_KIM), "món +12 không bị kéo xuống +10");
            Assert.IsNull(g.VsAdvanceWhy(a, MonDe.CO_KIM));

            // Cổ Kim Thạch: +3 lên thẳng +10, đá khóa dùng trước, phẩm chất và cờ khóa giữ nguyên
            var bind = a.Bind; Assert.IsTrue(g.VsAdvance(a, MonDe.CO_KIM));
            Assert.AreEqual(10, a.Plus); Assert.AreEqual(2, a.Q); Assert.AreEqual(bind, a.Bind);
            Assert.AreEqual(0, g.GoodsHave(MonDe.CO_KIM, true)); Assert.AreEqual(1, g.GoodsHave(MonDe.CO_KIM, false));
            Assert.IsTrue(g.Events.OfType<EnhanceEvent>().Any(e => e.Ok && e.Plus == 10));
            StringAssert.Contains("đã ở +10", g.VsAdvanceWhy(a, MonDe.CO_KIM));

            // Điểm Tinh Ngọc-Nhỏ: món đang mặc +12 lên +15, tính lại chỉ số; hết đá thì thôi
            Give(g, MonDe.DIEM_TINH_NGOC, 1, false);
            Assert.IsTrue(g.VsAdvance(b, MonDe.DIEM_TINH_NGOC)); Assert.AreEqual(15, b.Plus); Assert.AreEqual(3, b.Q);
            Assert.AreEqual(0, Have(g, MonDe.DIEM_TINH_NGOC));
            Assert.IsFalse(g.VsAdvance(a, MonDe.DIEM_TINH_NGOC));
            Give(g, MonDe.DIEM_TINH_NGOC, 1, false);
            StringAssert.Contains("đã ở +15", g.VsAdvanceWhy(b, MonDe.DIEM_TINH_NGOC));
            Assert.IsNull(g.VsAdvanceWhy(a, MonDe.DIEM_TINH_NGOC), "món +10 còn lên được +15");
            // Lưu Kim không phải đá cường hóa cao cấp
            Assert.AreEqual("Không phải đá cường hóa cao cấp Văn Sức.", g.VsAdvanceWhy(a, VanSuc.LUU_KIM));
        }

        [Test]
        public void VoLamBaoDien()
        {
            if (!Jx2Books.LoadDefault()) Assert.Ignore("chưa có Jx2Data/books.tsv, jue.tsv (chạy Tools/Jx2Gen/gen_books.py)");
            var g = Hero(); var c = g.C;
            StringAssert.Contains("không có 1 Võ Lâm Bảo Điển", g.BdWhy(MonDe.BD_NGU_HANH));
            Give(g, MonDe.BAO_DIEN, 1, true); Give(g, MonDe.BAO_DIEN, 1, false);

            // Lựa chọn 1: đủ 5 Ngũ Hành Mật tịch chưa khảm, không phải cuốn đang mang
            Assert.AreEqual(MonDe.NGU_HANH_TT, g.BdOut(MonDe.BD_NGU_HANH).Id);
            for (int i = 0; i < 5; i++) g.GainBook(MonDe.NGU_HANH, false);
            c.BookOn = c.Books.First(x => x.N == MonDe.NGU_HANH).Id;
            StringAssert.Contains("đang có 4", g.BdWhy(MonDe.BD_NGU_HANH));
            var hi = g.GainBook(MonDe.NGU_HANH, false); hi.Lvl = 30;
            Assert.IsNull(g.BdWhy(MonDe.BD_NGU_HANH));
            var got = g.BdTrade(MonDe.BD_NGU_HANH);
            Assert.IsNotNull(got); Assert.AreEqual(MonDe.NGU_HANH_TT, got.N); Assert.AreEqual(1, got.Lvl);
            Assert.AreEqual(1, c.Books.Count(x => x.N == MonDe.NGU_HANH), "cuốn đang mang ở lại");
            Assert.AreEqual(1, Have(g, MonDe.BAO_DIEN)); Assert.AreEqual(0, g.GoodsHave(MonDe.BAO_DIEN, true), "Bảo Điển khóa dùng trước");

            // Lựa chọn 3: một cuốn sơ cấp đúng hệ phái đổi cuốn trung cấp cùng hệ phái; cuốn hệ phái khác không nhận
            var outD = g.BdOut(MonDe.BD_SU_MON); Assert.AreEqual(MatTichNguon.Of("trung", c.Branch), outD); Assert.AreEqual(c.Branch, outD.Branch);
            int other = Jx2Books.BOOKS.First(x => x.Grp == "so" && x.Branch != null && x.Branch != c.Branch).Id;
            g.GainBook(other, false);
            StringAssert.StartsWith("Cần 1 cuốn ", g.BdWhy(MonDe.BD_SU_MON));
            int mine = MatTichNguon.SoPair(c.Branch).Last(); g.GainBook(mine, false);
            Assert.IsNull(g.BdWhy(MonDe.BD_SU_MON));
            got = g.BdTrade(MonDe.BD_SU_MON);
            Assert.AreEqual(outD.Id, got.N); Assert.IsFalse(c.Books.Any(x => x.N == mine)); Assert.IsTrue(c.Books.Any(x => x.N == other));
            Assert.AreEqual(0, Have(g, MonDe.BAO_DIEN));
            StringAssert.Contains("không có 1 Võ Lâm Bảo Điển", g.BdWhy(MonDe.BD_SU_MON));
            Assert.IsNull(g.BdTrade(MonDe.BD_SU_MON));

            // Tân Thủ chưa có lưu phái thì không đổi cuốn sư môn
            var t = new Game(Chars.SimChar("Tân", BotConfig.DefaultBot()), 3); Give(t, MonDe.BAO_DIEN, 1, false);
            Assert.AreEqual("Hay là thiếu hiệp vào lưu phái trước rồi đến đổi Mật tịch sư môn.", t.BdWhy(MonDe.BD_SU_MON));
            Assert.AreEqual("Không có lựa chọn này.", t.BdWhy(2));
        }
    }
}
