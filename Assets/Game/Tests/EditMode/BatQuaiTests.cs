// Linh Thạch Bát Quái vòng 1 tới 4 (Data/BatQuai*.cs, Sim/Game.BatQuai*.cs; docs/thiet-ke/bat-quai.md)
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
    public class BatQuaiTests
    {
        bool jx2Was;
        [SetUp] public void Jx2() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;

        static void Need() { if (!Jx2Items.LoadDefault()) Assert.Ignore("chưa có Jx2Data/items.tsv"); }
        static Game Hero(double lvl = 90)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 3);
            Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = lvl; g.Refresh(); return g;
        }
        static void Give(Game g, string id, double n = 1, bool locked = false) => g.C.Mats[Shops.MatKey(id, locked)] = n;
        static double Have(Game g, string id) => g.GoodsHave(id, true) + g.GoodsHave(id, false);
        static string St(int id, int part, int lv, double lk) => BatQuai.StoneKey(id, part, lv, lk);
        static void Stand(Game g, string npc) { var n = World.Npc(npc); Assert.IsNotNull(n, npc); g.Enter(n.Map, new Pt(n.X + 1, n.Y)); g.Player.X = g.Player.Px = n.X + 1; g.Player.Y = g.Player.Py = n.Y; }
        /// <summary>Phôi mua ở Ngự Các (linh thạch thường)</summary>
        static Item Phoi(Game g, string id)
        {
            g.C.LsT += 1000; int n0 = g.C.Bag.Count;
            Assert.IsTrue(g.BuyGoods(Shops.NGU_CAC, id, 1), g.BuyGoodsWhy(Shops.NGU_CAC, new[] { new KeyValuePair<string, double>(id, 1) }));
            Assert.AreEqual(n0 + 1, g.C.Bag.Count); return g.C.Bag[g.C.Bag.Count - 1];
        }
        /// <summary>Khảm ba viên (mã, cấp, linh khí) vào món ở ô của nó</summary>
        static void Kham(Game g, Item it, params (int Id, int Lv, double Lk)[] st)
        {
            int part = BatQuai.PartOf(it.Slot);
            foreach (var s in st) { var k = St(s.Id, part, s.Lv, s.Lk); Give(g, k); Assert.IsTrue(g.BqInsert(it, k), g.BqInsertWhy(it, k)); }
        }

        [Test]
        public void DuLieu()
        {
            Need();
            // 137 dòng lingshiattr, 64 quẻ kép như nghiên cứu mục 8; ô atlas 400 tới 432
            Assert.AreEqual(137, BatQuai.ROWS.Length);
            Assert.AreEqual(3, BatQuai.TWIN[BatQuai.KAN, BatQuai.KAN]); Assert.AreEqual(11, BatQuai.TWIN[BatQuai.LI, BatQuai.LI]);
            Assert.AreEqual(1, BatQuai.TWIN[BatQuai.QIAN, BatQuai.KAN]); Assert.AreEqual(50, BatQuai.TWIN[BatQuai.LI, BatQuai.XUN]);
            Assert.AreEqual(64, Enumerable.Range(0, 64).Select(i => BatQuai.TWIN[i / 8, i % 8]).Distinct().Count());
            // Trị số theo lingshipeifang.lua (trừ cấp tối thiểu): Sinh lực cấp 4 161–220; Ngoại công % (cấp tối thiểu 3) cấp 3 1–3, cấp 7 13–15;
            // hồi nội lực mỗi 10 giây (cố định, cấp tối thiểu 5) cấp 7 là 3
            var hp = Jx2Attrs.Get("11"); Assert.AreEqual((161.0, 220.0), BatQuai.Range(hp, 0, 4)); Assert.AreEqual((20.0, 40.0), BatQuai.Range(hp, 0, 1));
            var pa = Jx2Attrs.Get("368"); Assert.AreEqual((1.0, 3.0), BatQuai.Range(pa, 0, 3)); Assert.AreEqual((13.0, 15.0), BatQuai.Range(pa, 0, 7));
            Assert.AreEqual((3.0, 3.0), BatQuai.Range(Jx2Attrs.Get("340"), 0, 7));
            // Khoảng linh khí theo cấp: Sinh lực ở mũ cấp 4 là 14–17
            var r = BatQuai.Row(11, 0); Assert.AreEqual(14, r.LkMin[3]); Assert.AreEqual(17, r.LkMax[3]); Assert.IsFalse(BatQuai.Row(334, 0).Has(5));
            // Hiệu ứng có tác dụng: trị JX2 chia 100 với khóa phần trăm; Ngoại công lớn nhất vũ khí tính nửa vào Sát thương
            Assert.AreEqual(400, BatQuai.Live(hp, 7, 1).Single(a => a.K == "hp").V, 1e-9);
            Assert.AreEqual(0.15, BatQuai.Live(Jx2Attrs.Get("79"), 7, 1).Single(a => a.K == "hpP").V, 1e-9);
            Assert.AreEqual(25, BatQuai.Live(Jx2Attrs.Get("65"), 7, 1).Single(a => a.K == "dmg").V, 1e-9);
            Assert.AreEqual(0, BatQuai.Live(Jx2Attrs.Get("110"), 7, 1).Count, "Sức lực chưa có tác dụng");
            // Thẻ món: tên Âm, Dương theo chẵn lẻ, tranh theo bậc cấp
            Assert.AreEqual("Dương Hào Thạch cấp 7", ItemLooks.Goods(St(11, 0, 7, 27)).Name); Assert.AreEqual("jx2goods:405", ItemLooks.Goods(St(11, 0, 7, 27)).Art);
            Assert.AreEqual("Âm Hào Thạch cấp 3", ItemLooks.Goods(St(11, 0, 3, 8)).Name); Assert.AreEqual("jx2goods:400", ItemLooks.Goods(St(11, 0, 3, 8)).Art);
            Assert.IsNull(BatQuai.StoneOf(St(11, 2, 7, 27)), "Sinh lực không có ở vũ khí");
            Assert.AreEqual("jx2goods:406", ItemLooks.Goods(BatQuai.DINH).Art); Assert.AreEqual("jx2goods:432", ItemLooks.Goods("phoi_bq_7_15").Art);
            for (int q = 0; q < 8; q++) Assert.AreEqual("Vòng Thái Hư Bát Quái - " + BatQuai.GUA_NAME[q], ItemLooks.Goods(BatQuai.VONG[q]).Name);
        }

        [Test]
        public void QueTheoThuTuHao()
        {
            // Viên 1 là hào dưới cùng; lẻ Dương, chẵn Âm; tổng phải bằng giới hạn (engine 0x74ee24, 0x7c086a)
            Item It(params (double L, double Lk)[] h) => new Item { Slot = "helm", Lk = 120, Hao = h.Select(x => new HaoSlot { J = "11", L = x.L, Lk = x.Lk }).ToList() };
            Assert.AreEqual(BatQuai.LI, BatQuai.Gua(It((5, 41), (6, 40), (7, 39))), "Dương Âm Dương");
            Assert.AreEqual(BatQuai.XUN, BatQuai.Gua(It((5, 40), (6, 41), (7, 39))), "Âm Dương Dương");
            Assert.AreEqual(BatQuai.DUI, BatQuai.Gua(It((5, 41), (6, 39), (7, 40))), "Dương Dương Âm");
            Assert.AreEqual(BatQuai.KUN, BatQuai.Gua(It((5, 40), (6, 40), (7, 40))), "Âm Âm Âm");
            Assert.AreEqual(-1, BatQuai.Gua(It((5, 41), (6, 40), (7, 37))), "tổng 118 chưa đầy");
            Assert.AreEqual(-1, BatQuai.Gua(It((5, 60), (6, 60))), "thiếu hào");
            var odd = new Item { Slot = "helm", Lk = 99, Hao = new List<HaoSlot> { new HaoSlot { Lk = 33, L = 1 }, new HaoSlot { Lk = 33, L = 2 }, new HaoSlot { Lk = 33, L = 4 } } };
            Assert.AreEqual(BatQuai.QIAN, BatQuai.Gua(odd)); Assert.AreEqual(2, BatQuai.GuaLv(odd), "cấp quẻ = ⌊(1 + 2 + 4) / 3⌋");
            Assert.AreEqual(6, BatQuai.GuaLv(It((5, 41), (6, 40), (7, 39))));
            // Giới hạn chẵn chỉ ra Khôn, Ly, Tốn, Đoài
            for (int q = 0; q < 8; q++) { int yang = 0; for (int k = 0; k < 3; k++) if (BatQuai.GuaYang(q, k)) yang++; Assert.AreEqual(q == BatQuai.KUN || q == BatQuai.LI || q == BatQuai.XUN || q == BatQuai.DUI, yang % 2 == 0, BatQuai.GUA_NAME[q]); }
        }

        [Test]
        public void KhamDungRangBuoc()
        {
            Need();
            var g = Hero(); var c = g.C;
            var helm = Phoi(g, "phoi_bq_helm");
            Assert.AreEqual(120, helm.Lk); Assert.AreEqual(0, helm.Affix.Count); Assert.AreEqual("103_85", helm.T);
            // Món thường không khảm được; sai vị trí; viên không có
            var plain = c.Bag.FirstOrDefault(it => !BatQuai.Is(it)) ?? Items.FromTpl(Jx2Items.Get("103_85"), c.NextId++, c.Sect);
            if (!c.Bag.Contains(plain)) c.Bag.Add(plain);
            Give(g, St(11, 0, 7, 27)); StringAssert.Contains("trang bị linh khí", g.BqInsertWhy(plain, St(11, 0, 7, 27)));
            Give(g, St(11, 1, 7, 19)); StringAssert.Contains("Vị trí có thể: Y phục", g.BqInsertWhy(helm, St(11, 1, 7, 19)));
            StringAssert.Contains("Không có", g.BqInsertWhy(helm, St(39, 0, 7, 32)));
            // Khảm Sinh lực: cộng dòng vào Affix, phẩm chất theo số hào
            Assert.IsTrue(g.BqInsert(helm, St(11, 0, 7, 27)), g.BqInsertWhy(helm, St(11, 0, 7, 27)));
            Assert.AreEqual(0, Have(g, St(11, 0, 7, 27))); Assert.AreEqual(1, helm.Hao.Count); Assert.AreEqual(1, helm.Q);
            var hpA = helm.Affix.Single(a => a.K == "hp"); Assert.IsTrue(hpA.V >= 341 && hpA.V <= 400, "Sinh lực cấp 7: 341–400"); Assert.AreEqual("11", hpA.J);
            // Không khảm hai viên cùng thuộc tính
            Give(g, St(11, 0, 6, 20)); StringAssert.Contains("cùng thuộc tính", g.BqInsertWhy(helm, St(11, 0, 6, 20)));
            // Sau Sinh lực 27 và thương dược 32 còn 61 linh khí: viên Nội công 62 thì vượt
            Kham(g, helm, (39, 7, 32));
            Give(g, St(357, 0, 7, 61)); Give(g, St(361, 0, 7, 62));
            StringAssert.Contains("vượt linh khí", g.BqInsertWhy(helm, St(361, 0, 7, 62)));
            // Viên thứ ba Gân cốt đúng 61: đầy linh khí, quẻ Dương Âm Dương = Ly, cấp quẻ 7
            Assert.IsTrue(g.BqInsert(helm, St(357, 0, 7, 61)));
            Assert.AreEqual(BatQuai.LI, BatQuai.Gua(helm)); Assert.AreEqual(7, BatQuai.GuaLv(helm)); Assert.AreEqual(3, helm.Q);
            StringAssert.Contains("linh khí tràn đầy", g.BqLastText); StringAssert.Contains("quẻ Ly", g.BqLastText);
            StringAssert.Contains("đủ ba", g.BqInsertWhy(helm, St(361, 0, 7, 62)));
            // Mặc vào: sinh lực tăng đúng dòng Hào Thạch
            double hp0 = Chars.CalcStats(c).HpMax; g.Equip(helm); Assert.AreSame(helm, c.Equip["helm"]);
            Assert.Greater(Chars.CalcStats(c).HpMax, hp0);
            // Khảm vào món đang mặc vẫn được (chuột phải của JX2 ở mọi nơi), Hào Thạch đang mặc không bị bot bán, phân giải
            Assert.IsFalse(Items.CanDismantle(helm));
        }

        [Test]
        public void TuLinhDinh()
        {
            Need();
            var g = Hero(); var c = g.C;
            // Nguyên Thạch cộng lượt không cần đỉnh; lấy, đổi, nâng cần đỉnh
            Give(g, LatVat.Nt(3), 2, true); Assert.IsTrue(Shops.Usable(LatVat.Nt(3))); Assert.IsNull(g.UseGoodsWhy(LatVat.Nt(3)));
            Assert.AreEqual(2, g.UseGoodsN(LatVat.Nt(3), 2)); Assert.AreEqual(2, g.BqLuot(3)); Assert.AreEqual(0, Have(g, LatVat.Nt(3)));
            StringAssert.Contains("Tụ Linh Đỉnh", g.BqTakeWhy(3, 1));
            // Công Dã tặng đỉnh khi đứng gần, chỉ một cái
            StringAssert.Contains("Công Dã", g.BqDinhGiveWhy());
            Stand(g, "jx350_cdb"); Assert.IsTrue(g.BqDinhGive(), g.BqDinhGiveWhy()); Assert.IsTrue(g.BqHasDinh); Assert.AreEqual(1, g.GoodsHave(BatQuai.DINH, true));
            StringAssert.Contains("Đã có", g.BqDinhGiveWhy());
            // Lấy 2 viên cấp 3: mỗi viên đúng cấp, linh khí trong khoảng của dòng
            Assert.IsNotNull(g.BqTake(3, 2)); Assert.AreEqual(0, g.BqLuot(3));
            var got = BatQuai.BagOwned(c.Mats); Assert.AreEqual(2, got.Sum(k => Have(g, k)));
            foreach (var k in got) { var s = BatQuai.StoneOf(k); Assert.AreEqual(3, s.Lv); Assert.IsTrue(s.Lk >= s.Row.LkMin[2] && s.Lk <= s.Row.LkMax[2]); Assert.IsTrue(s.Row.MinLv <= 3); }
            StringAssert.Contains("không có Hào Thạch cấp 3", g.BqTakeWhy(3, 1));
            // Nâng 3, 3, 5, 5
            c.Mats[BatQuai.DinhKey(1)] = 7; Assert.IsTrue(g.BqUp(1, 2)); Assert.AreEqual(1, g.BqLuot(1)); Assert.AreEqual(2, g.BqLuot(2));
            Assert.IsNotNull(g.BqUpWhy(1, 1)); c.Mats[BatQuai.DinhKey(4)] = 5; Assert.IsTrue(g.BqUp(4, 1)); Assert.AreEqual(1, g.BqLuot(5)); Assert.IsNotNull(g.BqUpWhy(5, 1));
            // Đổi chỉ định: Sinh lực cấp 5 tốn 10 lượt cấp 5, Tốc độ xuất chiêu cấp 5 tốn 20 (jubaoping.lua); cấp 6 không đổi được
            c.Mats[BatQuai.DinhKey(5)] = 25;
            Assert.AreEqual(10, BatQuai.PickCost(BatQuai.Row(11, 0), 5)); Assert.AreEqual(20, BatQuai.PickCost(BatQuai.Row(371, 0), 5));
            Assert.IsTrue(g.BqPick(5, 0, 11), g.BqPickWhy(5, 0, 11)); Assert.AreEqual(15, g.BqLuot(5));
            Assert.IsTrue(BatQuai.BagOwned(c.Mats).Any(k => BatQuai.StoneOf(k).Id == 11 && BatQuai.StoneOf(k).Lv == 5 && BatQuai.StoneOf(k).Part == 0));
            StringAssert.Contains("không đủ", g.BqPickWhy(5, 0, 371)); StringAssert.Contains("cấp 1 tới 5", g.BqPickWhy(6, 0, 11));
            // Linh Thạch bao cấp 7 cộng 1 lượt cấp 7
            Give(g, BatQuai.BAO7); Assert.IsTrue(g.UseGoods(BatQuai.BAO7)); Assert.AreEqual(1, g.BqLuot(7));
        }

        [Test]
        public void KichHoatDungGia()
        {
            Need();
            // Bảng tBaguaNum, tWood: linh khí 120 Ly 9 Vòng + 5 Thần Mộc, Tốn 9 + 5 Tử Kim, Khôn, Đoài 10; 61–79 Chấn 2, Cấn 3, Càn 10; tới 60 Chấn 1, Càn miễn phí
            Assert.AreEqual((9.0, BatQuai.THAN_MOC, 5.0), BatQuai.ActCost(120, BatQuai.LI)); Assert.AreEqual((9.0, BatQuai.TU_KIM, 5.0), BatQuai.ActCost(120, BatQuai.XUN));
            Assert.AreEqual((10.0, (string)null, 0.0), BatQuai.ActCost(120, BatQuai.KUN)); Assert.AreEqual((2.0, (string)null, 0.0), BatQuai.ActCost(70, BatQuai.ZHEN));
            Assert.AreEqual((3.0, (string)null, 0.0), BatQuai.ActCost(79, BatQuai.GEN)); Assert.AreEqual((10.0, (string)null, 0.0), BatQuai.ActCost(61, BatQuai.QIAN));
            Assert.AreEqual((1.0, (string)null, 0.0), BatQuai.ActCost(60, BatQuai.XUN)); Assert.AreEqual((0.0, (string)null, 0.0), BatQuai.ActCost(60, BatQuai.QIAN));

            var g = Hero(); var c = g.C;
            var helm = Phoi(g, "phoi_bq_helm"); Kham(g, helm, (11, 7, 27), (39, 7, 32), (357, 7, 61));
            StringAssert.Contains("Thần Du Chân Nhân", g.BqActWhy("helm"));
            Stand(g, "jx200_tdcn"); if (c.Equip["helm"] != null) g.Unequip("helm");
            StringAssert.Contains("không mặc", g.BqActWhy("helm"), "món trong hành trang không kích hoạt được");
            g.Equip(helm);
            c.Lvl = 69; StringAssert.Contains("Cấp 70", g.BqActWhy("helm")); c.Lvl = 90;
            Give(g, BatQuai.VONG[BatQuai.LI], 9, true); Give(g, BatQuai.THAN_MOC, 4);
            StringAssert.Contains("Thần Mộc", g.BqActWhy("helm"));
            Give(g, BatQuai.THAN_MOC, 6);
            Assert.IsTrue(g.BqAct("helm"), g.BqActWhy("helm"));
            Assert.AreEqual(true, helm.Kh); Assert.AreEqual(0, Have(g, BatQuai.VONG[BatQuai.LI])); Assert.AreEqual(1, Have(g, BatQuai.THAN_MOC));
            StringAssert.Contains("đã kích hoạt", g.BqActWhy("helm"));
        }

        [Test]
        public void QueKepCongDong()
        {
            Need();
            var g = Hero(); var c = g.C; Stand(g, "jx200_tdcn");
            var helm = Phoi(g, "phoi_bq_helm"); Kham(g, helm, (11, 7, 27), (39, 7, 32), (357, 7, 61));
            var armor = Phoi(g, "phoi_bq_armor"); Kham(g, armor, (11, 7, 19), (340, 7, 50), (341, 7, 51));
            Assert.AreEqual(BatQuai.LI, BatQuai.Gua(armor)); Assert.AreEqual(7, BatQuai.GuaLv(armor));
            g.Equip(helm); g.Equip(armor);
            // Chưa kích hoạt: không góp quẻ kép [Đ]
            Assert.AreEqual(0, g.BqTwinOf(helm).Count);
            double hp0 = Chars.CalcStats(c).HpMax;
            Give(g, BatQuai.VONG[BatQuai.LI], 18, true); Give(g, BatQuai.THAN_MOC, 10);
            Assert.IsTrue(g.BqAct("helm")); Assert.AreEqual(0, g.BqTwinOf(helm).Count, "một món kích hoạt chưa thành cặp");
            Assert.AreEqual(hp0, Chars.CalcStats(c).HpMax, 1e-6);
            Assert.IsTrue(g.BqAct("armor"));
            // Ly với Ly: mỗi món một dòng Tăng Sinh lực (twin_diagram mã 11) cấp ⌊(7 + 7) / 2⌋ = 7, lăn giữa khoảng 341–400
            var tw = g.BqTwinOf(helm); Assert.AreEqual(1, tw.Count); Assert.AreEqual(11, tw[0].Id); Assert.AreEqual(7, tw[0].Lv);
            double one = tw[0].Live.Single(a => a.K == "hp").V; Assert.AreEqual(Js.Round(341 + 59 * 0.5), one, 1e-9);
            Assert.Greater(Chars.CalcStats(c).HpMax, hp0 + 1.5 * one, "hai dòng quẻ kép, mỗi món một dòng");
            // Cởi một món thì mất cặp (tính lại, không lưu)
            g.Unequip("armor"); Assert.AreEqual(0, g.BqTwinOf(helm).Count);
            Assert.AreEqual(BatQuai.TwinLv(7, 4), 5);
        }

        /* ---------- Vòng 3: bộ Bát Quái ---------- */
        /// <summary>Món Bát Quái đã kích hoạt dựng thẳng (phôi đổi giới hạn linh khí, hào đặt sẵn theo quẻ g, cấp lv): giới hạn lẻ cho quẻ lẻ</summary>
        static Item BqItem(Game g, string phoi, int gua, int lv)
        {
            var it = Phoi(g, phoi); bool odd = BatQuai.GuaOdd(gua); it.Lk = odd ? 119 : 120;
            var h = new List<HaoSlot>(); double left = it.Lk.Value;
            for (int k = 0; k < 3; k++)
            {
                bool y = BatQuai.GuaYang(gua, k); double lk = k < 2 ? (y ? 39 : 40) : left; left -= lk;
                h.Add(new HaoSlot { J = "11", P = BatQuai.PartOf(it.Slot), L = lv, Lk = lk });
            }
            it.Hao = h; it.Kh = true; Assert.AreEqual(gua, BatQuai.Gua(it), phoi); return it;
        }
        /// <summary>Bốn món của Tiềm Long (đầu Càn, áo Khôn, vũ khí Đoài, quần Khảm), mặc lên người</summary>
        static Item[] TiemLong(Game g, int lv, bool wear = true)
        {
            var s = BatQuai.Suit(81001);
            var r = new[] { BqItem(g, "phoi_bq_helm", s.Gua[0], lv), BqItem(g, "phoi_bq_armor", s.Gua[1], lv), BqItem(g, "phoi_bq_2_39", s.Gua[2], lv), BqItem(g, "phoi_bq_pants", s.Gua[3], lv) };
            if (wear) foreach (var it in r) { g.Equip(it); Assert.AreSame(it, g.C.Equip[it.Slot], it.Slot); }
            return r;
        }

        [Test]
        public void DuLieuBo()
        {
            Need();
            // 27 bộ của ba_gua_suit; Tiềm Long: đầu Càn, áo Khôn, vũ khí Đoài, quần Khảm, linh khí 80–120, Tăng Sinh lực 900–1800 / 2801–3000 (cấp 1 / 7)
            Assert.AreEqual(27, BatQuai.SUITS.Length);
            var tl = BatQuai.Suit(81001); Assert.AreEqual("Tiềm Long Bát Quái", tl.Name);
            CollectionAssert.AreEqual(new[] { BatQuai.QIAN, BatQuai.KUN, BatQuai.DUI, BatQuai.KAN }, tl.Gua); Assert.AreEqual(80, tl.LkMin); Assert.AreEqual(120, tl.LkMax);
            Assert.AreEqual((900.0, 1800.0), BatQuai.Range(Jx2Attrs.Get("475"), 0, 1)); Assert.AreEqual((2801.0, 3000.0), BatQuai.Range(Jx2Attrs.Get("475"), 0, 7));
            Assert.AreEqual("Chu Tước Bát Quái", BatQuai.Suit(81010).Name, "cloth.txt ghi P 8100");
            // Mọi bộ đều cần ít nhất một quẻ lẻ: phôi 120 (chẵn) một mình không hợp được bộ nào
            foreach (var s in BatQuai.SUITS) Assert.IsTrue(s.Gua.Any(BatQuai.GuaOdd), s.Name);
            // Giá trị (0x9fafe2): tổng kẹp trần lớn nhất; 20 Xích Thiết Tinh 7.000, thêm 1 Nguyệt Hoa 10.000
            var add = new JsMap<double>(); add[BatQuai.XICH_THIET] = 20; Assert.AreEqual(7000, BatQuai.Value(add));
            add[BatQuai.NGUYET_HOA] = 1; Assert.AreEqual(10000, BatQuai.Value(add)); add[BatQuai.XICH_THIET] = 2; Assert.AreEqual(1300, BatQuai.Value(add));
            // ba_gua_attr_active: giá trị 0 cho cấp 1–7, 1–1000 từ cấp 2, từ 10000 cấp 5–7
            Assert.AreEqual((1, 7), BatQuai.ActiveSpan(0)); Assert.AreEqual((2, 7), BatQuai.ActiveSpan(500)); Assert.AreEqual((5, 7), BatQuai.ActiveSpan(10000));
            // Khoảng cấp dòng bộ (0xa95b04): cận dưới theo giá trị, cận trên không quá trung bình cấp quẻ; giá trị quá cao thì không hợp được
            Assert.AreEqual((1, 4), BatQuai.SuitSpan(0, 4, 1)); Assert.AreEqual((5, 6), BatQuai.SuitSpan(10000, 6, 1)); Assert.AreEqual((0, 0), BatQuai.SuitSpan(10000, 4, 1));
            Assert.AreEqual((3, 3), BatQuai.SuitSpan(0, 2, 3), "cấp tối thiểu của dòng nâng cả hai cận");
            // ba_gua_suit_scatter: giá trị 0 mất 1, 2, 3 món 50, 30, 20%; từ 10000 không mất
            CollectionAssert.AreEqual(new double[] { 50, 30, 20 }, BatQuai.ScatterP(0)); CollectionAssert.AreEqual(new double[] { 0, 0, 0 }, BatQuai.ScatterP(10000));
            CollectionAssert.AreEqual(new double[] { 80, 0, 0 }, BatQuai.ScatterP(3500));
            Assert.AreEqual("jx2goods:433", ItemLooks.Goods(BatQuai.BAO_DIEN).Art); Assert.AreEqual("jx2goods:435", ItemLooks.Goods(BatQuai.XICH_THIET).Art);
            Assert.AreEqual("Nguyệt Hoa", ItemLooks.Goods(BatQuai.NGUYET_HOA).Name);
        }

        [Test]
        public void HopBo()
        {
            Need();
            var g = Hero(); var c = g.C; var tl = TiemLong(g, 4);
            StringAssert.Contains("Công Dã", g.BqComposeWhy(81001));
            Stand(g, "jx350_cdb");
            StringAssert.Contains("Thiếu", g.BqComposeWhy(81002), "Hỗn độn cần Khôn ở đầu");
            // Giá trị 10.000 cần trung bình cấp quẻ từ 5
            Give(g, BatQuai.XICH_THIET, 20); Give(g, BatQuai.NGUYET_HOA, 1);
            var add = new JsMap<double>(); add[BatQuai.XICH_THIET] = 20; add[BatQuai.NGUYET_HOA] = 1;
            StringAssert.Contains("trung bình cấp quẻ", g.BqComposeWhy(81001, add));
            add[BatQuai.NGUYET_HOA] = 2; StringAssert.Contains("Không đủ", g.BqComposeWhy(81001, add)); add[BatQuai.NGUYET_HOA] = 1;
            double hp0 = Chars.CalcStats(c).HpMax;
            Assert.IsTrue(g.BqCompose(81001), g.BqComposeWhy(81001));
            Assert.IsTrue(tl.All(it => it.Bs != null && it.Bs.S == 81001 && it.Bs.G == tl[0].Id));
            var h = tl[0].Bs.L.Single(); Assert.AreEqual("475", h.J); Assert.That(h.L, Is.InRange(1, 4), "giá trị 0: cấp 1 tới trung bình cấp quẻ");
            Assert.AreEqual(20, Have(g, BatQuai.XICH_THIET), "không đặt vật thêm vào thì không mất");
            Assert.Greater(Chars.CalcStats(c).HpMax, hp0 + 400, "mặc đủ bốn món thì dòng bộ có tác dụng");
            Assert.IsNotNull(g.BqComposeWhy(81001), "món đã vào bộ không hợp lần nữa");
            // Cởi một món thì bộ hết tác dụng; món đã hợp bộ không bán, không cường hóa
            g.Unequip("pants"); Assert.IsNull(Chars.BqSuitWorn(c)); Assert.AreEqual(hp0, Chars.CalcStats(c).HpMax, 1e-6);
            Assert.IsFalse(g.Sell(tl[3])); g.Equip(tl[3]); Assert.IsNotNull(Chars.BqSuitWorn(c));
            // Lưu, nạp lại giữ bộ
            var b2 = SaveFile.Parse(SaveFile.Serialize(c), 0); Assert.AreEqual(81001, b2.Equip["helm"].Bs.S); Assert.AreEqual(tl[0].Bs.A.Count, b2.Equip["helm"].Bs.A.Count);
            Assert.IsNotNull(Chars.BqSuitWorn(b2));
            // Giá trị 10.000 với bốn món cấp quẻ 6: mỗi dòng cấp 5 hoặc 6, trừ đủ vật thêm vào
            var g2 = Hero(); var tl2 = TiemLong(g2, 6); Stand(g2, "jx350_cdb"); Give(g2, BatQuai.XICH_THIET, 20); Give(g2, BatQuai.NGUYET_HOA, 1);
            Assert.IsTrue(g2.BqCompose(81001, add), g2.BqComposeWhy(81001, add));
            Assert.That(tl2[0].Bs.L[0].L, Is.InRange(5, 6)); Assert.AreEqual(0, Have(g2, BatQuai.XICH_THIET)); Assert.AreEqual(0, Have(g2, BatQuai.NGUYET_HOA));
        }

        [Test]
        public void TachBo()
        {
            Need();
            // Nạp 10.000 giá trị: không mất món, bốn món trở về món Bát Quái đã kích hoạt
            var g = Hero(); var c = g.C; var tl = TiemLong(g, 5); Stand(g, "jx350_cdb");
            Assert.IsTrue(g.BqCompose(81001), g.BqComposeWhy(81001));
            Give(g, BatQuai.XICH_THIET, 20); Give(g, BatQuai.NGUYET_HOA, 1);
            var add = new JsMap<double>(); add[BatQuai.XICH_THIET] = 20; add[BatQuai.NGUYET_HOA] = 1;
            Assert.IsTrue(g.BqDepose(tl[2], add), g.BqDeposeWhy(tl[2], add));
            Assert.IsTrue(tl.All(it => it.Bs == null && it.Kh == true && g.C.Equip[it.Slot] == it)); StringAssert.Contains("không mất", g.BqLastText);
            StringAssert.Contains("chưa hợp", g.BqDeposeWhy(tl[0]));
            // Không vật thêm vào (giá trị 0): mất 1 tới 3 món, món còn lại hết bộ
            for (int seed = 0; seed < 4; seed++)
            {
                var gx = Hero(); var t = TiemLong(gx, 5, seed % 2 == 0); Stand(gx, "jx350_cdb"); Assert.IsTrue(gx.BqCompose(81001), gx.BqComposeWhy(81001));
                Assert.IsTrue(gx.BqDepose(t[0]));
                var left = t.Where(it => gx.C.Bag.Contains(it) || gx.C.Equip[it.Slot] == it).ToList();
                Assert.That(left.Count, Is.InRange(1, 3)); Assert.IsTrue(left.All(it => it.Bs == null)); StringAssert.Contains("mất", gx.BqLastText);
            }
        }

        [Test]
        public void NguyetHoaBaoDien()
        {
            Need();
            var g = Hero(); var c = g.C; Stand(g, "jx350_cdb"); Assert.IsTrue(g.BqDinhGive());
            // 5 lượt Hào Thạch cấp 5 đổi 1 Nguyệt Hoa
            c.Mats[BatQuai.DinhKey(5)] = 9; StringAssert.Contains("Cần 10", g.BqMoonWhy(2));
            Assert.IsTrue(g.BqMoon(1), g.BqMoonWhy(1)); Assert.AreEqual(4, g.BqLuot(5)); Assert.AreEqual(1, Have(g, BatQuai.NGUYET_HOA));
            // Bảo Điển: Công Dã tặng một quyển
            Assert.IsTrue(g.BqBaoDienGive(), g.BqBaoDienWhy()); Assert.IsTrue(g.BqHasBaoDien); StringAssert.Contains("đã có", g.BqBaoDienWhy());
        }

        [Test]
        public void SaveCuKhongLoi()
        {
            Need();
            // Save cũ không có lk, hao, kh: món thường, đọc ghi không đổi
            var g = Hero(); var c = g.C;
            var raw = SaveFile.Serialize(c); var back = SaveFile.Parse(raw, 0);
            Assert.IsNotNull(back); Assert.IsTrue(back.Bag.All(it => it.Lk == null && it.Hao == null && it.Kh == null));
            StringAssert.DoesNotContain("\"hao\"", raw);
            // Món Bát Quái lưu đủ hào, cờ kích hoạt; nạp lại vẫn ra cùng quẻ
            var helm = Phoi(g, "phoi_bq_helm"); Kham(g, helm, (11, 7, 27), (39, 7, 32), (357, 7, 61)); helm.Kh = true;
            var b2 = SaveFile.Parse(SaveFile.Serialize(c), 0); var h2 = b2.Bag.Single(it => it.Id == helm.Id);
            Assert.AreEqual(120, h2.Lk); Assert.AreEqual(3, h2.Hao.Count); Assert.AreEqual(true, h2.Kh); Assert.AreEqual(BatQuai.LI, BatQuai.Gua(h2));
            Assert.AreEqual(helm.Hao[0].R, h2.Hao[0].R, 1e-12); Assert.AreEqual(helm.Affix.Count, h2.Affix.Count);
            Assert.AreEqual(SaveFile.Serialize(b2), SaveFile.Serialize(SaveFile.Parse(SaveFile.Serialize(b2), 0)));
        }
    }
}
