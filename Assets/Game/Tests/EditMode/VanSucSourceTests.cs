// Văn Sức vòng C (docs/thiet-ke/van-suc.md mục 4, 5): khắc bản là món hàng mở ra đúng món, Lưu Kim và Thiên Văn Thạch ở Ngự Các, tiệm danh
// vọng Chiết Xung Xã ở Lưu Thi Anh, một lần nhận chỉ dẫn ở Bách Hiểu Sinh từ cấp 90, cường hóa theo armory_level.txt và nâng phẩm chất theo
// armory_quality.txt.
using System.Collections.Generic;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Save;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class VanSucSourceTests
    {
        static Game NewGame(double lvl = 90)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot());
            var g = new Game(c, 1); Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = lvl; c.Bag.Clear(); g.Refresh(); return g;
        }
        /// <summary>Đứng cạnh NPC id (Thần hành tới thành của NPC)</summary>
        static void Stand(Game g, string id)
        {
            var n = World.Npc(id); Assert.IsNotNull(n, id);
            g.Enter(n.Map, new Pt(n.X, n.Y)); g.Player.X = n.X; g.Player.Y = n.Y + 1; g.Events.Clear();
            Assert.IsTrue(g.NearNpc(id), "đứng cạnh " + id);
        }
        static VsPiece P(string id) { var p = VanSuc.Piece(id); Assert.IsNotNull(p, id); return p; }
        static VsPlate Plate(string id) { var p = VanSuc.PlateOf(id); Assert.IsNotNull(p, id); return p; }
        static double V(Item it, string k) => it.Affix.Where(a => a.K == k).Sum(a => a.V);
        static void Give(Char c, string id, double n, bool locked = false) { var k = Shops.MatKey(id, locked); c.Mats[k] = c.Mats[k] + n; }
        static List<KeyValuePair<string, double>> Cart(params string[] ids) => ids.Select(x => new KeyValuePair<string, double>(x, 1)).ToList();

        [Test]
        public void KhacBanLaMonHang()
        {
            Assert.AreEqual(25, VanSuc.PLATES.Length);
            var ids = new HashSet<string>();
            foreach (var p in VanSuc.PLATES)
            {
                string id = VanSuc.PlateId(p); Assert.IsTrue(ids.Add(id), id + " trùng");
                Assert.AreSame(p, VanSuc.PlateOf(id)); Assert.IsTrue(VanSuc.IsGoods(id)); Assert.IsTrue(Shops.Usable(id), id + " có nút Dùng");
                var look = ItemLooks.GOODS_LOOKS[id]; Assert.IsNotNull(look, id + " thiếu thẻ");
                Assert.AreEqual(p.Name, look.Name, "tên theo armory_head.lua"); Assert.AreEqual("Khắc bản", look.Kind);
                int cell = Jx2Goods.Cell(look.Art); Assert.IsTrue(cell >= 8 && cell <= 27, id + ": icon gốc JX2 nối sau ô của Túi Kim Xà");
                Assert.AreEqual(p.Q == 0 ? 1 : 3, look.Quality, id);
                StringAssert.StartsWith("Dùng: nhận 1 Văn Sức " + VanSuc.Q_NAME[p.Q] + " cấp " + p.Lvl, Shops.UseLine(id, true));
                CollectionAssert.Contains(Shops.HELD, id, "khắc bản hiện ở Túi đồ");
            }
            Assert.AreEqual("kb_vo1_dau", VanSuc.PlateId(VanSuc.PLATES[0])); Assert.AreEqual("Khắc Bản Vỡ Cấp 1 (Đầu)", ItemLooks.Goods("kb_vo1_dau").Name);
            // Linh Hoạt cấp 2 và Hoàn Mỹ cấp 3 dùng chung tranh 3级 của server
            Assert.AreEqual(ItemLooks.Goods("kb_lh2_ao").Art, ItemLooks.Goods("kb_hm3_ao").Art);
            StringAssert.Contains("bộ Long Văn hoặc Phượng Văn", Shops.UseLine("kb_hm4_dau", true));
            // Lưu Kim, Thiên Văn Thạch: tên, lời dẫn JX2 (plate_item.txt); dùng ở NPC nên không có nút Dùng
            Assert.AreEqual("Lưu Kim", ItemLooks.Goods(VanSuc.LUU_KIM).Name); Assert.AreEqual("Thiên Văn Thạch", ItemLooks.Goods(VanSuc.THIEN_VAN).Name);
            Assert.AreEqual("Một loại thuộc Kim thần kỳ, có thể dùng để cường hóa Văn Sức.", ItemLooks.Goods(VanSuc.LUU_KIM).Desc);
            Assert.AreEqual(28, Jx2Goods.Cell(ItemLooks.Goods(VanSuc.LUU_KIM).Art)); Assert.AreEqual(29, Jx2Goods.Cell(ItemLooks.Goods(VanSuc.THIEN_VAN).Art));
            Assert.IsFalse(Shops.Usable(VanSuc.LUU_KIM)); Assert.IsFalse(Shops.Usable(VanSuc.THIEN_VAN));
            Assert.IsFalse(VanSuc.IsGoods(KimXa.BAG)); Assert.IsNull(VanSuc.PlateOf("kb_vo9_dau"));
        }

        [Test]
        public void DungKhacBanRaDungOCapPhamChat()
        {
            var g = NewGame(); var c = g.C;
            foreach (var p in VanSuc.PLATES)
            {
                string id = VanSuc.PlateId(p); c.Bag.Clear(); Give(c, id, 1); double rev = g.Rev;
                // Khắc Bản Vỡ mở ngẫu nhiên bằng UseGoods; Linh Hoạt, Hoàn Mỹ mở có chọn (vòng E1, VanSucPlateTests)
                if (p.Kind == "vo") { Assert.IsNull(g.UseGoodsWhy(id), id); Assert.IsTrue(g.UseGoods(id), id); }
                else Assert.IsNotNull(g.VsOpenPlate(id, new VsPick { Suit = VanSuc.PlateSuits(p).Length > 0 ? 1 : 0, Ele = "kim", L1 = 1, L2 = 1, L3 = 1 }), id);
                Assert.AreEqual(0, g.GoodsHave(id, false), "trừ một khắc bản"); Assert.Greater(g.Rev, rev);
                Assert.AreEqual(1, c.Bag.Count); var it = c.Bag[0]; var pc = VanSuc.Piece(it.T);
                Assert.IsNotNull(pc, id + " ra Văn Sức");
                Assert.AreEqual(p.Detail, pc.Detail, id + " đúng ô"); Assert.AreEqual(p.Lvl, pc.Lvl, id + " đúng cấp");
                Assert.AreEqual(p.Kind == "vo" ? 0 : 3, it.Q, id + ": Vỡ ra phẩm chất Vỡ, Linh Hoạt và Hoàn Mỹ ra Hoàn Mỹ");
                Assert.IsNull(it.Bind, "khắc bản không khóa thì món không khóa"); Assert.AreEqual(0, it.Plus);
                Assert.IsTrue(it.Affix.All(a => a.L == 1 + it.Q), "cấp dòng theo phẩm chất");
                Assert.AreEqual(p.Lvl >= 4, pc.Suit != 0, id + ": cấp 4 thuộc bộ");
            }
            Assert.IsTrue(g.Events.Exists(e => e is LogEvent l && l.Text.StartsWith("Mở Khắc Bản")), "nhật ký báo mở khắc bản");
            // Khắc Bản Vỡ: hệ ngẫu nhiên đều nhau (khắc bản cấp 4 chọn bộ ở thẻ Mở khắc bản, VanSucPlateTests)
            var elems = new HashSet<string>();
            for (int i = 0; i < 40; i++)
            {
                c.Bag.Clear(); Give(c, "kb_vo1_dau", 1); Assert.IsTrue(g.UseGoods("kb_vo1_dau")); elems.Add(VanSuc.Piece(c.Bag[0].T).Elem);
            }
            Assert.GreaterOrEqual(elems.Count, 4, "hệ ngẫu nhiên: " + string.Join(",", elems));
            // Khắc bản khóa dùng trước, món ra bị khóa (armory_box.lua nBind 4); hết bản khóa thì dùng bản thường
            c.Bag.Clear(); Give(c, "kb_vo2_quan", 1, true); Give(c, "kb_vo2_quan", 1);
            Assert.IsTrue(g.UseGoods("kb_vo2_quan")); Assert.AreEqual(true, c.Bag[0].Bind);
            Assert.AreEqual(0, g.GoodsHave("kb_vo2_quan", true)); Assert.AreEqual(1, g.GoodsHave("kb_vo2_quan", false));
            Assert.IsTrue(g.UseGoods("kb_vo2_quan")); Assert.IsNull(c.Bag[1].Bind);
            Assert.IsFalse(g.UseGoods("kb_vo2_quan"), "hết khắc bản"); StringAssert.Contains("Không có", g.UseGoodsWhy("kb_vo2_quan"));
        }

        [Test]
        public void TuiDayKhongTruKhacBan()
        {
            var g = NewGame(); var c = g.C; Give(c, "kb_vo1_ao", 2);
            while (!Chars.BagFull(c)) c.Bag.Add(Items.MakeItem(new Rng(c.Bag.Count), c.NextId++, c.Sect, 10, 0, "helm"));
            int n = c.Bag.Count;
            StringAssert.Contains("Hành trang đã đầy", g.UseGoodsWhy("kb_vo1_ao"));
            Assert.IsFalse(g.UseGoods("kb_vo1_ao"));
            Assert.AreEqual(2, g.GoodsHave("kb_vo1_ao", false), "túi đầy thì không trừ khắc bản"); Assert.AreEqual(n, c.Bag.Count);
        }

        [Test]
        public void GiaNguCacVaNguyenLieu()
        {
            var nc = Shops.Of(Shops.NGU_CAC); var nk = Shops.Of(Shops.NGU_CAC_KHOA);
            Assert.AreEqual(160, Shops.Good(nc, VanSuc.LUU_KIM).Price, "Lưu Kim 80 xu × 2"); Assert.AreEqual(100, Shops.Good(nc, VanSuc.THIEN_VAN).Price, "Thiên Văn Thạch 50 xu × 2");
            Assert.AreEqual(960, Shops.Good(nk, VanSuc.LUU_KIM).Price); Assert.AreEqual(600, Shops.Good(nk, VanSuc.THIEN_VAN).Price, "khóa gấp 6 (chủ dự án chốt 31/12/2026)");
            Assert.AreEqual("Kỳ Trân Các", Shops.NguCacTab(VanSuc.LUU_KIM));
            var g = NewGame(); var c = g.C; c.LsT = 1000; c.LsK = 5000;
            Assert.IsTrue(g.BuyGoods(Shops.NGU_CAC, VanSuc.LUU_KIM, 2)); Assert.IsTrue(g.BuyGoods(Shops.NGU_CAC_KHOA, VanSuc.THIEN_VAN, 3));
            Assert.AreEqual(2, g.GoodsHave(VanSuc.LUU_KIM, false)); Assert.AreEqual(3, g.GoodsHave(VanSuc.THIEN_VAN, true));
            Assert.AreEqual(1000 - 320, c.LsT); Assert.AreEqual(5000 - 1800, c.LsK);
            Assert.AreEqual(2, g.VsHave(VanSuc.LUU_KIM)); Assert.AreEqual(3, g.VsHave(VanSuc.THIEN_VAN));
            StringAssert.Contains("Lưu Thi Anh", g.UseGoodsWhy(VanSuc.LUU_KIM)); Assert.IsFalse(g.UseGoods(VanSuc.LUU_KIM));
            Assert.AreEqual(2, g.GoodsHave(VanSuc.LUU_KIM, false), "không dùng được bằng nút Dùng");
        }

        [Test]
        public void ChietXungXaMocDanhVong()
        {
            var s = Shops.Of(VanSuc.SHOP);
            Assert.IsTrue(s != null && s.Name == "Chiết Xung Xã" && s.Cur == "lsK" && s.Locks && s.Npc == VanSuc.ROLE, "quầy NPC, linh thạch khóa, món khóa");
            Assert.AreEqual(15, s.Goods.Length);
            // Kiếm Đãng Yến Vân vòng A14, A14b: giá là Thái Nhất quyển và phụ liệu thật, không tốn linh thạch khóa (YenVanShopTests kiểm từng món)
            var want = new (string id, double price, double fame)[]
            {
                ("kb_vo1_dau", 0, 0), ("kb_vo2_dau", 0, 0), ("kb_lh2_dau", 0, 0),
                ("kb_vo1_ao", 0, 2000), ("kb_vo2_ao", 0, 2000), ("kb_lh2_ao", 0, 2000),
                ("kb_vo1_quan", 0, 6000), ("kb_vo2_quan", 0, 6000), ("kb_lh2_quan", 0, 6000),
                ("kb_vo1_nhan", 0, 12000), ("kb_vo2_nhan", 0, 12000), ("kb_lh2_nhan", 0, 12000),
                ("kb_vo1_boi", 0, 20000), ("kb_vo2_boi", 0, 20000), ("kb_lh2_boi", 0, 20000),
            };
            CollectionAssert.AreEqual(want.Select(w => w.id), s.Goods.Select(d => d.Id), "thứ tự equip_shop 3079");
            foreach (var w in want) { var d = Shops.Good(s, w.id); Assert.AreEqual(w.price, d.Price, w.id); Assert.AreEqual(w.fame, d.Fame, w.id); }
            Assert.AreEqual("Áo", Shops.TabOf(s, "kb_lh2_ao")); CollectionAssert.AreEqual(VanSuc.SHOP_TABS, Shops.TabsOf(s));
            Assert.AreEqual("Bộc lộ tài năng", VanSuc.FameName(2000)); Assert.AreEqual("Cựu phụ thịnh danh", VanSuc.FameName(20000));

            var g = NewGame(); var c = g.C; c.LsK = 1e6; c.Mats[YenVan.K_FAME] = 0;
            Give(c, VanSuc.DONG_QUYEN, 20); Give(c, VanSuc.THIET_QUYEN, 500);
            foreach (var sd in VanSuc.SIDE_GOODS) Give(c, sd, 500); c.Mats[VanSuc.PHONG_HOA] = 500;
            // Đứng xa Lưu Thi Anh thì không mua được
            StringAssert.Contains("Phải đứng gần Thiên Công Xảo Thủ Lưu Thi Anh", g.BuyGoodsWhy(VanSuc.SHOP, Cart("kb_vo1_dau")));
            Stand(g, VanSuc.NPC);
            // Mũ mở từ danh vọng 0; áo cần 2000 danh vọng Chiết Xung Xã
            Assert.IsTrue(g.BuyGoods(VanSuc.SHOP, "kb_vo1_dau", 2)); Assert.AreEqual(2, g.GoodsHave("kb_vo1_dau", true), "món mua ra bị khóa");
            Assert.AreEqual(1e6, c.LsK); Assert.AreEqual(18, g.GoodsHave(VanSuc.DONG_QUYEN, false)); Assert.AreEqual(490, g.GoodsHave(VanSuc.HAO_HIEP, false));
            var why = g.BuyGoodsWhy(VanSuc.SHOP, Cart("kb_vo1_ao"));
            StringAssert.Contains("mở bán khi danh vọng Chiết Xung Xã đạt 2.000 (Bộc lộ tài năng)", why); StringAssert.Contains("đang có 0", why);
            // Một dòng chưa đủ danh vọng chặn cả giỏ
            Assert.IsFalse(g.BuyGoods(VanSuc.SHOP, Cart("kb_vo2_dau", "kb_vo1_ao"))); Assert.AreEqual(0, g.GoodsHave("kb_vo2_dau", true));
            c.Mats[YenVan.K_FAME] = 2000; Assert.IsTrue(g.BuyGoods(VanSuc.SHOP, Cart("kb_vo2_dau", "kb_vo1_ao")));
            StringAssert.Contains("6.000", g.BuyGoodsWhy(VanSuc.SHOP, Cart("kb_vo1_quan")));
            c.Mats[YenVan.K_FAME] = 19999; StringAssert.Contains("20.000", g.BuyGoodsWhy(VanSuc.SHOP, Cart("kb_lh2_boi")));
            c.Mats[YenVan.K_FAME] = 20000; Assert.IsNull(g.BuyGoodsWhy(VanSuc.SHOP, Cart("kb_lh2_boi", "kb_vo1_nhan", "kb_vo1_quan")));
            // Danh vọng chung không mở hàng nữa
            c.Fame = 1e6; c.Mats[YenVan.K_FAME] = 0; StringAssert.Contains("2.000", g.BuyGoodsWhy(VanSuc.SHOP, Cart("kb_vo1_ao"))); c.Mats[YenVan.K_FAME] = 20000;
            // Tiệm không tốn linh thạch khóa, thiếu phụ liệu thì báo phụ liệu; Ngự Các không bày khắc bản
            c.LsK = 0; Assert.IsNull(g.BuyGoodsWhy(VanSuc.SHOP, Cart("kb_lh2_boi")));
            c.Mats[VanSuc.DH_MA_NAO] = 59; StringAssert.Contains("Không đủ Đôn Hoàng Mã Não", g.BuyGoodsWhy(VanSuc.SHOP, Cart("kb_lh2_boi")));
            Assert.IsNull(Shops.Good(Shops.Of(Shops.NGU_CAC), "kb_vo1_dau")); Assert.IsFalse(g.BuyGoods(Shops.NGU_CAC_KHOA, "kb_vo1_dau", 1));
            // Khắc bản mua ở tiệm (khóa) mở ra món khóa
            Assert.IsTrue(g.UseGoods("kb_vo1_ao")); Assert.AreEqual(true, c.Bag.Last().Bind);
        }

        [Test]
        public void ChiDanMotLanCanCap90()
        {
            var g = NewGame(89); var c = g.C;
            StringAssert.Contains("Tới cấp 90", g.VsGuideWhy()); Assert.IsFalse(g.VsGuide());
            c.Lvl = 90; g.Refresh();
            StringAssert.Contains("Phải đứng gần Võ Lâm Minh trưởng lão Bách Hiểu Sinh", g.VsGuideWhy(), "chưa ở Đại Lý phủ");
            Stand(g, VanSuc.GUIDE_NPC);
            Assert.IsNull(g.VsGuideWhy()); Assert.IsFalse(g.VsGuideTaken); double rev = g.Rev;
            Assert.IsTrue(g.VsGuide()); Assert.IsTrue(g.VsGuideTaken); Assert.Greater(g.Rev, rev);
            foreach (var id in new[] { "kb_vo1_dau", "kb_vo1_ao", "kb_vo1_quan", "kb_vo1_nhan", "kb_vo1_boi" })
            { Assert.AreEqual(1, g.GoodsHave(id, true), id + " khóa"); Assert.AreEqual(0, g.GoodsHave(id, false)); }
            Assert.AreEqual(3, g.GoodsHave(VanSuc.LUU_KIM, true)); Assert.AreEqual(1, c.Mats[VanSuc.K_GUIDE]);
            Assert.IsTrue(g.Events.Exists(e => e is LogEvent l && l.Text.Contains("chỉ dẫn Văn Sức")));
            // Chỉ một lần, kể cả sau khi lưu và nạp lại
            StringAssert.Contains("đã nhận", g.VsGuideWhy()); Assert.IsFalse(g.VsGuide()); Assert.AreEqual(3, g.GoodsHave(VanSuc.LUU_KIM, true));
            var d = SaveFile.Parse(SaveFile.Serialize(c), c.Epoch); Assert.IsNotNull(d); Assert.AreEqual(1, d.Mats[VanSuc.K_GUIDE]);
            // Khắc bản của chỉ dẫn mở ra món khóa
            Assert.IsTrue(g.UseGoods("kb_vo1_nhan")); Assert.AreEqual(true, c.Bag.Last().Bind); Assert.AreEqual(115, VanSuc.Piece(c.Bag.Last().T).Detail);
        }

        [Test]
        public void CuongHoa1Den3LuonThanhCongTangKhangDungHe()
        {
            var g = NewGame(); var c = g.C;
            var it = VanSuc.MakeWith(P("116_13"), 0, c.NextId++); c.Equip[VanSuc.MU] = it; g.Refresh();
            Assert.AreEqual(10, g.Player.St.EleDef[2], "cấp 1 hệ Thủy +0: thủ Thủy 10");
            Give(c, VanSuc.LUU_KIM, 3); Give(c, VanSuc.LUU_KIM, 1, true); Give(c, VanSuc.THIEN_VAN, 1);
            StringAssert.Contains("Phải đứng gần", g.VsEnhanceWhy(it, false)); Assert.AreEqual("no", g.VsEnhance(it, false));
            Stand(g, VanSuc.NPC);
            for (int i = 1; i <= 3; i++)
            {
                Assert.IsNull(g.VsEnhanceWhy(it, true)); Assert.AreEqual("ok", g.VsEnhance(it, true), "+" + i + " luôn thành công");
                Assert.AreEqual(i, it.Plus); Assert.AreEqual(VanSuc.Fastness(P("116_13"), i), g.Player.St.EleDef[2], "kháng đúng hệ tăng khi mặc");
                Assert.AreEqual(0, g.Player.St.EleDef[0], "hệ khác không đổi");
            }
            Assert.AreEqual(28, g.Player.St.EleDef[2]);
            Assert.AreEqual(0, g.GoodsHave(VanSuc.LUU_KIM, true), "Lưu Kim khóa dùng trước"); Assert.AreEqual(1, g.GoodsHave(VanSuc.LUU_KIM, false));
            Assert.AreEqual(1, g.VsHave(VanSuc.THIEN_VAN), "+1…+3 không cần đá nên không trừ"); Assert.IsNull(it.Bind, "nguyên liệu khóa không làm món khóa");
            Assert.IsTrue(g.Events.Exists(e => e is EnhanceEvent ev && ev.Ok && ev.Plus == 3));
            // +4 cần 2 Lưu Kim
            StringAssert.Contains("cần 2 Lưu Kim", g.VsEnhanceWhy(it, false));
            // Món trong hành trang cũng cường hóa được; món không phải Văn Sức thì không
            var bag = VanSuc.MakeWith(P("113_11"), 0, c.NextId++); c.Bag.Add(bag);
            Assert.AreEqual("ok", g.VsEnhance(bag, false)); Assert.AreEqual(1, bag.Plus);
            var helm = Items.MakeItem(new Rng(1), c.NextId++, c.Sect, 10, 0, "helm"); c.Bag.Add(helm);
            StringAssert.Contains("Chỉ cường hóa được Văn Sức", g.VsEnhanceWhy(helm, false));
            Assert.AreEqual("no", g.VsEnhance(VanSuc.MakeWith(P("113_11"), 0, c.NextId++), false), "món không ở trên người hay trong túi");
        }

        [Test]
        public void CuongHoa11KhongDuDaHongLaMatMon()
        {
            // Vòng F5: armory_level ghi NeedConfirm 1 và Fail_1_Item 0 ở +11…+15, LOC_IE2_AL_CONFIRM_INFO hỏi lại khi chưa đủ Thiên Văn Thạch,
            // cẩm nang VNG ghi hỏng ở các cấp đó mà không dùng đá là mất Văn Sức. Đá là tùy chọn, không bắt buộc
            for (int lv = 0; lv <= VanSuc.PlusMax; lv++) Assert.AreEqual(lv >= 11, VanSuc.ENHANCE[lv].Confirm, "+" + lv);
            Assert.IsTrue(Game.VsRisky(VanSuc.ENHANCE[11], false)); Assert.IsFalse(Game.VsRisky(VanSuc.ENHANCE[11], true), "dùng đá thì hỏng giữ cấp");
            Assert.IsFalse(Game.VsRisky(VanSuc.ENHANCE[10], false), "+10 hỏng không đá về +0, không mất món");
            var g = NewGame(); var c = g.C; Stand(g, VanSuc.NPC);
            var it = VanSuc.MakeWith(P("114_12"), 2, c.NextId++); it.Plus = 10; c.Bag.Add(it); Give(c, VanSuc.LUU_KIM, 5);
            // Chọn dùng đá mà không có đá thì báo; không chọn thì cho cường hóa
            StringAssert.Contains("Cần 1 Thiên Văn Thạch", g.VsEnhanceWhy(it, true)); Assert.AreEqual("no", g.VsEnhance(it, true));
            Assert.AreEqual(10, it.Plus); Assert.AreEqual(5, g.VsHave(VanSuc.LUU_KIM), "không cho thì không trừ");
            Assert.IsNull(g.VsEnhanceWhy(it, false));
            // Có đá mà chọn dùng thì hỏng giữ +10, đá bị trừ
            Give(c, VanSuc.THIEN_VAN, 1);
            var r = g.VsEnhance(it, true);
            Assert.AreEqual(0, g.VsHave(VanSuc.THIEN_VAN)); Assert.AreEqual(0, g.VsHave(VanSuc.LUU_KIM));
            Assert.AreEqual(r == "ok" ? 11 : 10, it.Plus); Assert.IsTrue(c.Bag.Contains(it));
            // Không dùng đá: thành công lên +11, hỏng thì món biến mất (cả khi đang mặc)
            bool lost = false;
            for (int i = 0; i < 300 && !lost; i++)
            {
                var x = VanSuc.MakeWith(P("113_12"), 2, c.NextId++); x.Plus = 10; c.Bag.Add(x); g.Equip(x); Give(c, VanSuc.LUU_KIM, 5);
                Assert.IsTrue(c.Equip[VanSuc.AO] == x);
                var rx = g.VsEnhance(x, false);
                if (rx == "ok") { Assert.AreEqual(11, x.Plus); continue; }
                Assert.AreEqual("fail", rx); lost = true;
                Assert.IsNull(c.Equip[VanSuc.AO], "món đang mặc mất khỏi ô"); Assert.IsFalse(c.Bag.Contains(x));
                Assert.IsTrue(g.Events.Exists(e => e is LogEvent l && l.Text.Contains("biến mất")));
            }
            Assert.IsTrue(lost, "phải gặp lần hỏng khi lên +11 không đá");
            // +15 là trần; +12 dùng đá cần 2 đá
            it.Plus = 15; StringAssert.Contains("+15", g.VsEnhanceWhy(it, true));
            it.Plus = 11; Give(c, VanSuc.LUU_KIM, 5); Give(c, VanSuc.THIEN_VAN, 1); StringAssert.Contains("2 Thiên Văn Thạch", g.VsEnhanceWhy(it, true));
            Assert.IsNull(g.VsEnhanceWhy(it, false), "không dùng đá vẫn cường hóa được");
        }

        [Test]
        public void HongCoDaGiuCapKhongDaLuiTheoBang()
        {
            var g = NewGame(); var c = g.C; Stand(g, VanSuc.NPC);
            var it = VanSuc.MakeWith(P("115_14"), 1, c.NextId++); c.Bag.Add(it);
            // Bảng: +7 hỏng không đá về +5, có đá giữ +6; +8 hỏng không đá về +0, có đá giữ +7
            Assert.AreEqual(5, VanSuc.ENHANCE[7].FailLv); Assert.AreEqual(6, VanSuc.ENHANCE[7].FailStoneLv);
            Assert.AreEqual(0, VanSuc.ENHANCE[8].FailLv); Assert.AreEqual(7, VanSuc.ENHANCE[8].FailStoneLv);
            foreach (var (from, stone, back) in new[] { (6, false, 5), (6, true, 6), (7, false, 0), (7, true, 7), (4, false, 3) })
            {
                bool failed = false;
                for (int i = 0; i < 300 && !failed; i++)
                {
                    it.Plus = from; Give(c, VanSuc.LUU_KIM, 3); Give(c, VanSuc.THIEN_VAN, 1);
                    double tv = g.VsHave(VanSuc.THIEN_VAN);
                    var r = g.VsEnhance(it, stone);
                    Assert.AreEqual(stone ? tv - 1 : tv, g.VsHave(VanSuc.THIEN_VAN), "đá chỉ trừ khi chọn dùng");
                    if (r == "ok") { Assert.AreEqual(from + 1, it.Plus); continue; }
                    Assert.AreEqual("fail", r); failed = true;
                    Assert.AreEqual(back, it.Plus, $"+{from} lên +{from + 1} hỏng {(stone ? "có" : "không")} đá");
                }
                Assert.IsTrue(failed, $"phải gặp lần hỏng khi lên +{from + 1}");
            }
            Assert.IsTrue(c.Bag.Contains(it), "hỏng không mất món");
        }

        [Test]
        public void NangPhamChatBaMonChacChan()
        {
            var g = NewGame(); var c = g.C;
            // Món chính đang mặc: dòng 1 sức mạnh + gân cốt (810), dòng 2 sát thương (789), dòng 3 cố định (800); phẩm chất Vỡ, cấp dòng 1
            var main = VanSuc.MakeWith(P("113_11"), 0, c.NextId++, 1, 11, 1); c.Equip[VanSuc.AO] = main; g.Refresh();
            Assert.AreEqual(23, V(main, "coluc")); Assert.AreEqual(15, V(main, "dmg")); int n0 = main.Affix.Count; double hp0 = g.Player.St.HpMax;
            var mats = new List<Item>();
            for (int i = 0; i < 3; i++) { var x = VanSuc.Make(P("113_1" + (2 + i)), 0, c.NextId++, new Rng(i + 1)); c.Bag.Add(x); mats.Add(x); }
            mats[1].Bind = true;
            Assert.AreEqual(34, Game.VsQualityRate(0, 1)); Assert.AreEqual(68, Game.VsQualityRate(0, 2)); Assert.AreEqual(100, Game.VsQualityRate(0, 3));
            StringAssert.Contains("Phải đứng gần", g.VsQualityWhy(main, mats));
            Stand(g, VanSuc.NPC);
            Assert.IsNull(g.VsQualityWhy(main, mats)); double rev = g.Rev;
            Assert.AreEqual("ok", g.VsQuality(main, mats), "ba món là chắc chắn");
            Assert.AreEqual(1, main.Q); Assert.IsTrue(main.Affix.All(a => a.L == 2), "mọi dòng lên một cấp");
            Assert.AreEqual(n0, main.Affix.Count, "loại dòng giữ nguyên");
            Assert.AreEqual(26, V(main, "coluc"), "(225 + 35)/10"); Assert.AreEqual(26, V(main, "thechat")); Assert.AreEqual(20, V(main, "dmg"), "(150 + 50)/10");
            Assert.IsTrue(mats.All(x => !c.Bag.Contains(x)), "nguyên liệu mất"); Assert.Greater(g.Rev, rev);
            Assert.AreEqual(true, main.Bind, "có nguyên liệu khóa thì món sau khi nâng bị khóa (lsy_tIntro[8])");
            Assert.Greater(g.Player.St.HpMax, hp0, "món đang mặc: chỉ số tính lại (sinh lực % của dòng 3 tăng)");
            Assert.AreSame(main, c.Equip[VanSuc.AO]);
        }

        [Test]
        public void NangPhamChatDieuKienVaHong()
        {
            var g = NewGame(); var c = g.C; Stand(g, VanSuc.NPC);
            var main = VanSuc.Make(P("116_16"), 1, c.NextId++, new Rng(3)); c.Bag.Add(main);
            Item Mat(string id, double q) { var x = VanSuc.Make(P(id), q, c.NextId++, new Rng(c.NextId)); c.Bag.Add(x); return x; }
            StringAssert.Contains("1 tới 3", g.VsQualityWhy(main, new List<Item>()));
            StringAssert.Contains("không cùng cấp", g.VsQualityWhy(main, new[] { Mat("116_11", 1) }), "khác cấp món");
            StringAssert.Contains("không cùng cấp", g.VsQualityWhy(main, new[] { Mat("113_16", 1) }), "khác ô");
            StringAssert.Contains("không cùng cấp", g.VsQualityWhy(main, new[] { Mat("116_17", 0) }), "khác phẩm chất");
            var ok1 = Mat("116_18", 1);
            StringAssert.Contains("một lần", g.VsQualityWhy(main, new[] { ok1, ok1 }));
            StringAssert.Contains("khác món chính", g.VsQualityWhy(main, new[] { main }));
            Assert.AreEqual("Nhiều nhất 3 món nguyên liệu.", g.VsQualityWhy(main, new[] { ok1, Mat("116_19", 1), Mat("116_20", 1), Mat("116_17", 1) }));
            // Nguyên liệu đang mặc thì không góp
            var worn = Mat("116_20", 1); c.Bag.Remove(worn); c.Equip[VanSuc.MU] = worn; StringAssert.Contains("hành trang", g.VsQualityWhy(main, new[] { worn }));
            var hm = VanSuc.Make(P("116_16"), 3, c.NextId++, new Rng(9)); c.Bag.Add(hm); StringAssert.Contains("đã là Hoàn Mỹ", g.VsQualityWhy(hm, new[] { ok1 }));
            // Một món 34%: gặp lần hỏng thì nguyên liệu vẫn mất, món chính giữ phẩm chất và dòng
            bool failed = false;
            for (int i = 0; i < 60 && !failed; i++)
            {
                var m = VanSuc.Make(P("116_16"), 0, c.NextId++, new Rng(100 + i)); c.Bag.Add(m); var sig = string.Join(";", m.Affix.Select(a => a.J + "=" + a.V));
                var x = Mat("116_19", 0); var r = g.VsQuality(m, new[] { x });
                Assert.IsFalse(c.Bag.Contains(x), "nguyên liệu mất dù thành hay hỏng");
                if (r == "fail") { failed = true; Assert.AreEqual(0, m.Q); Assert.AreEqual(sig, string.Join(";", m.Affix.Select(a => a.J + "=" + a.V))); }
                else Assert.AreEqual(1, m.Q);
                c.Bag.Remove(m);
            }
            Assert.IsTrue(failed, "34% phải có lần hỏng");
        }

        [Test]
        public void NpcLuuThiAnhVaBachHieuSinh()
        {
            var n = World.Npc(VanSuc.NPC); var b = World.Npc(VanSuc.GUIDE_NPC);
            Assert.IsTrue(n != null && n.Role == VanSuc.ROLE && n.Name == "Thiên Công Xảo Thủ Lưu Thi Anh" && n.Map == VanSuc.NPC_MAP && n.Look.Female == true);
            Assert.IsTrue(b != null && b.Role == VanSuc.GUIDE_ROLE && b.Name == "Võ Lâm Minh trưởng lão Bách Hiểu Sinh" && b.Map == VanSuc.NPC_MAP);
            Assert.AreEqual("jx400", VanSuc.NPC_MAP); Assert.IsTrue(World.IsTown(VanSuc.NPC_MAP), "Đại Lý phủ là thành");
            CollectionAssert.Contains(World.NpcsOf(VanSuc.NPC_MAP), n); CollectionAssert.Contains(World.NpcsOf(VanSuc.NPC_MAP), b);
            Assert.AreSame(n, World.NpcOfRole(VanSuc.NPC_MAP, VanSuc.ROLE));
            // Đứng trên ô đi được của Đại Lý phủ, không chung ô với NPC khác
            var m = Jx2Maps.ALL[VanSuc.NPC_MAP]; var blk = m.Block();
            foreach (var x in new[] { n, b })
            {
                Assert.AreEqual(0, blk[(int)x.Y * m.N + (int)x.X], x.Id + " đứng trên ô chặn");
                Assert.AreEqual(1, World.NpcsOf(VanSuc.NPC_MAP).Count(o => (int)o.X == (int)x.X && (int)o.Y == (int)x.Y), x.Id + " chung ô");
            }
            // Khuôn NPC JX2 (Jx2Npcs.NPC_BY_NAME) mang tên và vai của game
            Assert.AreEqual("Thiên Công Xảo Thủ Lưu Thi Anh", Jx2Npcs.NPC_BY_NAME["天工巧手刘诗英"].Name); Assert.AreEqual(VanSuc.ROLE, Jx2Npcs.NPC_BY_NAME["天工巧手刘诗英"].Role);
            Assert.AreEqual("Võ Lâm Minh trưởng lão Bách Hiểu Sinh", Jx2Npcs.NPC_BY_NAME["武林盟长老百晓生"].Name); Assert.AreEqual(VanSuc.GUIDE_ROLE, Jx2Npcs.NPC_BY_NAME["武林盟长老百晓生"].Role);
            StringAssert.StartsWith("Văn Sức làm từ Chỉ Vàng", VanSuc.NPC_SAY);
            // Đi bộ tới được từ điểm vào thành
            var g = NewGame(); g.Enter(VanSuc.NPC_MAP); g.Events.Clear();
            foreach (var x in new[] { n, b })
            {
                g.GoNpc(x.Id); for (int i = 0; i < 20 * 120 && !g.NearNpc(x.Id); i++) { g.Tick(0.05); g.Events.Clear(); }
                Assert.IsTrue(g.NearNpc(x.Id), "đi bộ tới " + x.Id);
            }
        }
    }
}
