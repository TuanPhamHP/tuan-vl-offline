// Văn Sức vòng E1 (docs/thiet-ke/van-suc.md mục 5, 11): khắc bản Linh Hoạt cấp 2, Hoàn Mỹ cấp 3, 4 mở có chọn như server
// (armory_box_nb.lua, armory_box_nb_lv4.lua): bộ (cấp 4), hệ, dòng 1, dòng 2 theo ô, dòng 3; món ra đúng mã dòng, cấp dòng; khắc bản khóa
// dùng trước và ra món khóa; túi đầy không trừ; UseGoods không còn mở ngẫu nhiên các khắc bản này.
using System.Collections.Generic;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class VanSucPlateTests
    {
        static Game NewGame()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot());
            var g = new Game(c, 1); Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = 90; c.Bag.Clear(); g.Refresh(); return g;
        }
        static VsPlate Plate(string id) { var p = VanSuc.PlateOf(id); Assert.IsNotNull(p, id); return p; }
        static void Give(Char c, string id, double n, bool locked = false) { var k = Shops.MatKey(id, locked); c.Mats[k] = c.Mats[k] + n; }
        static int[] Nos(VsPlate pl, int z) => VanSuc.PlateChoices(pl, z).Select(l => l.No).ToArray();
        static int[] Range(int a, int b) => Enumerable.Range(a, b - a + 1).ToArray();

        [Test]
        public void KhacBanChoChonDungNhuServer()
        {
            // g_tItem_NB: 5 Linh Hoạt cấp 2, 5 Hoàn Mỹ cấp 3, 5 Hoàn Mỹ cấp 4 cho chọn; 10 Khắc Bản Vỡ (g_tItem) mở ngẫu nhiên
            Assert.AreEqual(15, VanSuc.PLATES.Count(VanSuc.Choosable));
            foreach (var p in VanSuc.PLATES) Assert.AreEqual(p.Kind != "vo", VanSuc.Choosable(p), VanSuc.PlateId(p));
            // Dòng 2 của script theo ô, bỏ kèm độc sát (15), cổ độc (16); hai dòng kích hoạt của áo (23, 24) có tác dụng từ vòng F3, vô cụ (20),
            // phá địch (21) của trang sức từ khi game có điểm Phá Địch, Vô Cụ
            var dau = Range(1, 14).Concat(new[] { 17, 18, 19 }).ToArray();
            var ao = Range(1, 14).Concat(new[] { 17, 18, 23, 24 }).ToArray();
            var quan = Range(1, 14).Concat(new[] { 17, 18, 22 }).ToArray();
            var nhan = Range(1, 14).Concat(new[] { 17, 18, 20, 21 }).ToArray();
            foreach (var lvl in new[] { "lh2", "hm3", "hm4" })
            {
                CollectionAssert.AreEqual(dau, Nos(Plate("kb_" + lvl + "_dau"), 2), lvl + " đầu");
                CollectionAssert.AreEqual(ao, Nos(Plate("kb_" + lvl + "_ao"), 2), lvl + " áo");
                CollectionAssert.AreEqual(quan, Nos(Plate("kb_" + lvl + "_quan"), 2), lvl + " quần");
                CollectionAssert.AreEqual(nhan, Nos(Plate("kb_" + lvl + "_nhan"), 2), lvl + " nhẫn");
                CollectionAssert.AreEqual(nhan, Nos(Plate("kb_" + lvl + "_boi"), 2), lvl + " ngọc bội");
                CollectionAssert.AreEqual(Range(1, 9), Nos(Plate("kb_" + lvl + "_ao"), 1), "dòng 1 chín lựa chọn");
                CollectionAssert.AreEqual(new[] { 1 }, Nos(Plate("kb_" + lvl + "_ao"), 3), "dòng 3 một lựa chọn");
            }
            Assert.AreEqual(2, VanSuc.PlateHidden(Plate("kb_lh2_dau"), 2)); Assert.AreEqual(2, VanSuc.PlateHidden(Plate("kb_hm3_ao"), 2));
            Assert.AreEqual(0, VanSuc.PlateHidden(Plate("kb_hm4_ao"), 1));
            // Bộ chỉ ở cấp 4: 1 Long Văn (32340), 2 Phượng Văn (32341)
            var hm4 = Plate("kb_hm4_quan");
            CollectionAssert.AreEqual(new[] { 1, 2 }, VanSuc.PlateSuits(hm4));
            Assert.AreEqual(32340, VanSuc.PlateSuitId(hm4, 1)); Assert.AreEqual(32341, VanSuc.PlateSuitId(hm4, 2)); Assert.AreEqual(0, VanSuc.PlateSuitId(hm4, 3));
            Assert.AreEqual("Long Văn", VanSuc.Suit(VanSuc.PlateSuitId(hm4, 1)).Name);
            Assert.AreEqual(0, VanSuc.PlateSuits(Plate("kb_hm3_quan")).Length);
            Assert.AreEqual("114_28", VanSuc.PlatePiece(hm4, "thuy", 1).Id); Assert.AreEqual("114_33", VanSuc.PlatePiece(hm4, "thuy", 2).Id);
            Assert.IsNull(VanSuc.PlatePiece(hm4, "thuy", 0), "cấp 4 phải chọn bộ");
            Assert.AreEqual("113_17", VanSuc.PlatePiece(Plate("kb_lh2_ao"), "moc", 0).Id);
            // Chữ lựa chọn theo trị số đúng cấp dòng (Hoàn Mỹ cấp 2: tiềm năng 30 + 3·5 = 45, công mọi hệ 2 + 3·2 = 8)
            StringAssert.Contains("+45", VanSuc.ChoiceText(Plate("kb_lh2_ao"), VanSuc.LineAt(1, 1)));
            Assert.IsFalse(VanSuc.ChoiceText(Plate("kb_lh2_ao"), VanSuc.LineAt(2, 6)).Contains("ed_"), "không lộ khóa điểm");
            // Khắc Bản Vỡ không có lựa chọn
            Assert.AreEqual(0, VanSuc.PlateChoices(Plate("kb_vo1_dau"), 1).Count);
        }

        [Test]
        public void ChonHeDongRaDungMaDongCapDong()
        {
            var g = NewGame(); var c = g.C;
            foreach (var pl in VanSuc.PLATES.Where(VanSuc.Choosable))
            {
                string id = VanSuc.PlateId(pl); int tier = VanSuc.PlateTier(pl);
                int[] suits = VanSuc.PlateSuits(pl).Length > 0 ? VanSuc.PlateSuits(pl) : new[] { 0 };
                foreach (int su in suits)
                    for (int e = 0; e < Attrs.ELEMS.Length; e++)
                    {
                        var c2 = VanSuc.PlateChoices(pl, 2);
                        var pick = new VsPick { Suit = su, Ele = Attrs.ELEMS[e], L1 = 1 + (e * 2) % 9, L2 = c2[(e * 5 + su) % c2.Count].No, L3 = 1 };
                        c.Bag.Clear(); Give(c, id, 1);
                        Assert.IsNull(g.VsOpenPlateWhy(id, pick), id);
                        var prev = g.VsPlatePreview(id, pick); Assert.IsNotNull(prev); Assert.AreEqual(0, c.Bag.Count, "xem trước không ghi vào túi");
                        double rev = g.Rev; var it = g.VsOpenPlate(id, pick);
                        Assert.IsNotNull(it, id); Assert.Greater(g.Rev, rev); Assert.AreSame(it, c.Bag.Single());
                        Assert.AreEqual(0, g.VsHave(id), "trừ một khắc bản");
                        var pc = VanSuc.Piece(it.T);
                        Assert.AreEqual(pl.Detail, pc.Detail, id + " đúng ô"); Assert.AreEqual(pl.Lvl, pc.Lvl, id + " đúng cấp");
                        Assert.AreEqual(Attrs.ELEMS[e], pc.Elem, id + " đúng hệ"); Assert.AreEqual(VanSuc.PlateSuitId(pl, su), pc.Suit, id + " đúng bộ");
                        Assert.AreEqual(3, it.Q, "Hoàn Mỹ"); Assert.AreEqual(pl.Plus, it.Plus); Assert.IsNull(it.Bind, "khắc bản không khóa thì món không khóa");
                        Assert.AreEqual(prev.T, it.T); CollectionAssert.AreEqual(prev.Affix.Select(a => a.K + a.V), it.Affix.Select(a => a.K + a.V), "xem trước đúng món nhận");
                        // Mã dòng tMagicInfo[nhóm][lựa chọn][5][1 + cấp] và cấp dòng gốc + AttributeLevelAdd của Hoàn Mỹ, đúng thứ tự ba nhóm
                        var js = it.Affix.Select(a => a.J).Distinct().ToList();
                        CollectionAssert.AreEqual(new[] { 1, 2, 3 }.Select(z => VanSuc.LineAt(z, VanSuc.PickLine(pick, z)).Attr[tier - 1]), js, id + " mã dòng");
                        foreach (var a in it.Affix)
                        {
                            var l = VanSuc.LineOf(a.J);
                            Assert.AreEqual(l.Lv[tier - 1] + VanSuc.QUALITY_LV[3], a.L, id + " cấp dòng");
                        }
                    }
            }
            Assert.IsTrue(g.Events.Exists(e => e is LogEvent l && l.Text.StartsWith("Mở Khắc Bản Hoàn Mỹ Cấp 4") && l.Text.Contains("bộ ")), "nhật ký báo món và bộ");
            Assert.IsTrue(g.Events.Exists(e => e is LootEvent), "báo món nhận được");
        }

        [Test]
        public void LuaChonSaiBiTuChoi()
        {
            var g = NewGame(); var c = g.C;
            Give(c, "kb_lh2_dau", 1); Give(c, "kb_lh2_quan", 1); Give(c, "kb_hm4_ao", 1); Give(c, "kb_vo1_dau", 1);
            var ok = new VsPick { Ele = "kim", L1 = 2, L2 = 19, L3 = 1 };
            Assert.IsNull(g.VsOpenPlateWhy("kb_lh2_dau", ok), "tăng tất cả thuộc tính (19) chỉ có ở đầu");
            // Dòng 2 ngoài danh sách của ô: quần không có 19, đầu không có 22
            var bad = ok.Clone(); StringAssert.Contains("không có ở khắc bản", g.VsOpenPlateWhy("kb_lh2_quan", bad));
            bad.L2 = 22; Assert.IsNull(g.VsOpenPlateWhy("kb_lh2_quan", bad)); StringAssert.Contains("không có ở khắc bản", g.VsOpenPlateWhy("kb_lh2_dau", bad));
            // Dòng không còn hiệu ứng: server cho chọn, game từ chối và không có trong danh sách
            bad.L2 = 15; StringAssert.Contains("chưa có tác dụng", g.VsOpenPlateWhy("kb_lh2_dau", bad));
            Assert.IsFalse(VanSuc.PlateChoices(Plate("kb_lh2_dau"), 2).Any(l => l.No == 15 || l.No == 16));
            bad = ok.Clone(); bad.L1 = 10; StringAssert.Contains("Dòng thuộc tính 1", g.VsOpenPlateWhy("kb_lh2_dau", bad));
            bad = ok.Clone(); bad.L3 = 2; StringAssert.Contains("Dòng thuộc tính 3", g.VsOpenPlateWhy("kb_lh2_dau", bad));
            bad = ok.Clone(); bad.L2 = 0; StringAssert.Contains("Chọn dòng thuộc tính 2", g.VsOpenPlateWhy("kb_lh2_dau", bad));
            bad = ok.Clone(); bad.Ele = "gio"; StringAssert.Contains("ngũ hành", g.VsOpenPlateWhy("kb_lh2_dau", bad));
            bad = ok.Clone(); bad.Suit = 1; StringAssert.Contains("không có bộ", g.VsOpenPlateWhy("kb_lh2_dau", bad));
            // Cấp 4 phải chọn Long Văn hay Phượng Văn
            var p4 = new VsPick { Ele = "hoa", L1 = 3, L2 = 11, L3 = 1 };
            StringAssert.Contains("Long Văn hay Phượng Văn", g.VsOpenPlateWhy("kb_hm4_ao", p4));
            p4.Suit = 3; StringAssert.Contains("Long Văn hay Phượng Văn", g.VsOpenPlateWhy("kb_hm4_ao", p4));
            // Không trừ gì khi bị từ chối
            Assert.IsNull(g.VsOpenPlate("kb_hm4_ao", p4)); Assert.IsNull(g.VsOpenPlate("kb_lh2_dau", bad)); Assert.AreEqual(0, c.Bag.Count);
            Assert.AreEqual(1, g.VsHave("kb_hm4_ao")); Assert.AreEqual(1, g.VsHave("kb_lh2_dau"));
            // Khắc Bản Vỡ không mở ở thẻ này, khắc bản không có thì báo
            StringAssert.Contains("mở ngẫu nhiên", g.VsPlateWhy("kb_vo1_dau")); StringAssert.Contains("Không có", g.VsPlateWhy("kb_hm3_dau"));
            Assert.IsNotNull(g.VsPlateWhy("luu_kim")); Assert.IsNotNull(g.VsPlateWhy(null));
            // Mở ở bất cứ đâu: không cần đứng gần Lưu Thi Anh
            Assert.IsFalse(g.Near(VanSuc.ROLE)); Assert.IsNull(g.VsPlateWhy("kb_hm4_ao"));
        }

        [Test]
        public void Cap4RaDungBoDaChon()
        {
            var g = NewGame(); var c = g.C; Give(c, "kb_hm4_nhan", 2);
            var a = g.VsOpenPlate("kb_hm4_nhan", new VsPick { Suit = 1, Ele = "tho", L1 = 4, L2 = 12, L3 = 1 });
            var b = g.VsOpenPlate("kb_hm4_nhan", new VsPick { Suit = 2, Ele = "tho", L1 = 4, L2 = 12, L3 = 1 });
            Assert.AreEqual("115_30", a.T); Assert.AreEqual(32340, VanSuc.Piece(a.T).Suit, "Long Văn");
            Assert.AreEqual("115_35", b.T); Assert.AreEqual(32341, VanSuc.Piece(b.T).Suit, "Phượng Văn");
            CollectionAssert.AreEqual(a.Affix.Select(x => x.K + x.V), b.Affix.Select(x => x.K + x.V), "cùng dòng đã chọn");
        }

        [Test]
        public void KhacBanKhoaDungTruocRaMonKhoa()
        {
            var g = NewGame(); var c = g.C; Give(c, "kb_hm3_boi", 1, true); Give(c, "kb_hm3_boi", 1);
            var pick = new VsPick { Ele = "moc", L1 = 7, L2 = 18, L3 = 1 };
            Assert.IsTrue(g.VsPlateLocked("kb_hm3_boi")); Assert.AreEqual(true, g.VsPlatePreview("kb_hm3_boi", pick).Bind, "xem trước báo khóa");
            var a = g.VsOpenPlate("kb_hm3_boi", pick);
            Assert.AreEqual(true, a.Bind, "khắc bản khóa ra món khóa (nBind 4)");
            Assert.AreEqual(0, g.GoodsHave("kb_hm3_boi", true)); Assert.AreEqual(1, g.GoodsHave("kb_hm3_boi", false));
            Assert.IsFalse(g.VsPlateLocked("kb_hm3_boi")); Assert.IsNull(g.VsPlatePreview("kb_hm3_boi", pick).Bind);
            var b = g.VsOpenPlate("kb_hm3_boi", pick); Assert.IsNull(b.Bind);
            Assert.AreEqual(117, VanSuc.Piece(b.T).Detail); Assert.AreEqual(VanSuc.TSUC, b.Slot);
            Assert.IsTrue(g.Events.Exists(e => e is LogEvent l && l.Text.Contains("món bị khóa")));
            Assert.IsNull(g.VsOpenPlate("kb_hm3_boi", pick), "hết khắc bản"); StringAssert.Contains("Không có", g.VsOpenPlateWhy("kb_hm3_boi", pick));
        }

        [Test]
        public void TuiDayKhongTru()
        {
            var g = NewGame(); var c = g.C; Give(c, "kb_lh2_nhan", 2);
            while (!Chars.BagFull(c)) c.Bag.Add(Items.MakeItem(new Rng(c.Bag.Count), c.NextId++, c.Sect, 10, 0, "helm"));
            int n = c.Bag.Count; var pick = new VsPick { Ele = "kim", L1 = 1, L2 = 1, L3 = 1 };
            StringAssert.Contains("Hành trang đã đầy", g.VsPlateWhy("kb_lh2_nhan")); StringAssert.Contains("Hành trang đã đầy", g.VsOpenPlateWhy("kb_lh2_nhan", pick));
            Assert.IsNull(g.VsOpenPlate("kb_lh2_nhan", pick));
            Assert.AreEqual(2, g.GoodsHave("kb_lh2_nhan", false), "túi đầy thì không trừ khắc bản"); Assert.AreEqual(n, c.Bag.Count);
            c.Bag.RemoveAt(0); Assert.IsNotNull(g.VsOpenPlate("kb_lh2_nhan", pick)); Assert.AreEqual(1, g.GoodsHave("kb_lh2_nhan", false));
        }

        [Test]
        public void UseGoodsKhongConMoNgauNhien()
        {
            var g = NewGame(); var c = g.C;
            foreach (var pl in VanSuc.PLATES.Where(VanSuc.Choosable))
            {
                string id = VanSuc.PlateId(pl); c.Bag.Clear(); Give(c, id, 1);
                Assert.IsTrue(Shops.Usable(id), id + " vẫn có nút Dùng (mở bảng Văn Sức)");
                Assert.AreEqual(Game.VS_PICK_HINT, g.UseGoodsWhy(id), id);
                Assert.IsFalse(g.UseGoods(id), id); Assert.AreEqual(0, c.Bag.Count); Assert.AreEqual(1, g.VsHave(id), "không trừ khắc bản");
                Assert.IsNull(VanSuc.MakeFromPlate(pl, 1, new Rng(1)), id + " không rút ngẫu nhiên");
                StringAssert.Contains("tự chọn", Shops.UseLine(id, true));
                c.Mats[Shops.MatKey(id, false)] = 0;
            }
            // Khắc Bản Vỡ vẫn mở ngẫu nhiên bằng UseGoods
            Give(c, "kb_vo2_ao", 1); Assert.IsNull(g.UseGoodsWhy("kb_vo2_ao")); Assert.IsTrue(g.UseGoods("kb_vo2_ao"));
            Assert.AreEqual(113, VanSuc.Piece(c.Bag.Single().T).Detail); Assert.AreEqual(0, c.Bag.Single().Q);
            StringAssert.Contains("ngẫu nhiên", Shops.UseLine("kb_vo2_ao", true));
        }
    }
}
